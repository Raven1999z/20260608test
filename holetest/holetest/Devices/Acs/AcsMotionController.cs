using System;
using System.Threading;
using ACS.SPiiPlusNET;

namespace holetest.Devices.Acs
{
    public enum AcsConnectionMode
    {
        None,
        Tcp,
        Simulator
    }

    public sealed class AxisPosition
    {
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
    }

    /// <summary>
    /// ACS SPiiPlus 三轴运动控制器封装。
    /// 依赖：ACS.SPiiPlusNET.dll + SPiiPlus UMD 驱动，项目须编译为 x86。
    /// 轴号与控制器配置一致，默认 X=0, Y=1, Z=2。
    /// </summary>
    public sealed class AcsMotionController : IDisposable
    {
        public const int AxisX = 0;
        public const int AxisY = 1;
        public const int AxisZ = 2;

        private readonly Api _api;
        private Axis[] _axisList;
        private bool _disposed;

        public AcsMotionController()
        {
            _api = new Api();
            _api.PHYSICALMOTIONEND += OnPhysicalMotionEnd;
        }

        public AcsConnectionMode ConnectionMode { get; private set; } = AcsConnectionMode.None;

        public bool IsConnected => ConnectionMode != AcsConnectionMode.None;

        public int TotalAxisCount { get; private set; }

        public event Action<int> MotionCompleted;

        /// <summary>
        /// 清理 UMD 残留连接（最多 10 路）。程序启动时调用，避免「连接数已满」。
        /// </summary>
        public void CleanupStaleConnections()
        {
            try
            {
                ACSC_CONNECTION_DESC[] connections = _api.GetConnectionsList();
                foreach (ACSC_CONNECTION_DESC connection in connections)
                {
                    string appName = connection.Application as string;
                    if (!string.Equals(appName, "ACS.Framework.exe", StringComparison.OrdinalIgnoreCase))
                        _api.TerminateConnection(connection);
                }
            }
            catch
            {
                // UMD 未安装或无可清理连接时忽略
            }
        }

        public void ConnectTcp(string ipAddress, int port)
        {
            ThrowIfDisposed();
            Disconnect();

            _api.OpenCommEthernetTCP(ipAddress, port);
            InitializeAxisList();
            ConnectionMode = AcsConnectionMode.Tcp;
        }

        public void ConnectSimulator()
        {
            ThrowIfDisposed();
            Disconnect();

            _api.OpenCommSimulator();
            InitializeAxisList();
            ConnectionMode = AcsConnectionMode.Simulator;
        }

        public void Disconnect()
        {
            if (!IsConnected)
                return;

            _api.CloseComm();
            ConnectionMode = AcsConnectionMode.None;
            TotalAxisCount = 0;
            _axisList = null;
        }

        public void EnableXyz()
        {
            EnsureConnected();
            _api.Enable((Axis)AxisX);
            _api.Enable((Axis)AxisY);
            _api.Enable((Axis)AxisZ);
        }

        public void DisableXyz()
        {
            if (!IsConnected)
                return;

            _api.Disable((Axis)AxisX);
            _api.Disable((Axis)AxisY);
            _api.Disable((Axis)AxisZ);
        }

        public void HaltAll()
        {
            if (!IsConnected || _axisList == null)
                return;

            _api.HaltM(_axisList);
        }

        public AxisPosition GetPosition()
        {
            EnsureConnected();

            return new AxisPosition
            {
                X = _api.GetFPosition((Axis)AxisX),
                Y = _api.GetFPosition((Axis)AxisY),
                Z = _api.GetFPosition((Axis)AxisZ)
            };
        }

        /// <summary>
        /// 反馈位置置零（SetFPosition），不改变电机物理位置，仅重定义坐标原点。
        /// </summary>
        public void SetXyzPositionZero()
        {
            EnsureConnected();

            _api.SetFPosition((Axis)AxisX, 0);
            _api.SetFPosition((Axis)AxisY, 0);
            _api.SetFPosition((Axis)AxisZ, 0);
        }

        /// <summary>三轴同时绝对定位（单点测量等场景使用）。</summary>
        public void MoveTo(AxisPosition target, int timeoutMs = 30000)
        {
            EnsureConnected();

            // 参数 0 表示绝对运动；三轴各发一条 ToPoint
            _api.ToPoint(0, (Axis)AxisX, target.X);
            _api.ToPoint(0, (Axis)AxisY, target.Y);
            _api.ToPoint(0, (Axis)AxisZ, target.Z);

            WaitUntilInPosition(timeoutMs);
        }

        /// <summary>单轴绝对定位，扫描和手动位移的核心方法。</summary>
        public void MoveAxisAbsolute(int axisIndex, double position, int timeoutMs = 30000)
        {
            EnsureConnected();
            _api.ToPoint(0, (Axis)axisIndex, position);
            WaitAxisInPosition(axisIndex, timeoutMs);
        }

        public bool IsAxisInPosition(int axisIndex)
        {
            MotorStates state = _api.GetMotorState((Axis)axisIndex);
            return (state & MotorStates.ACSC_MST_INPOS) != 0;
        }

        public bool IsAxisMoving(int axisIndex)
        {
            MotorStates state = _api.GetMotorState((Axis)axisIndex);
            return (state & MotorStates.ACSC_MST_MOVE) != 0;
        }

        public void WaitUntilInPosition(int timeoutMs)
        {
            WaitAxisInPosition(AxisX, timeoutMs);
            WaitAxisInPosition(AxisY, timeoutMs);
            WaitAxisInPosition(AxisZ, timeoutMs);
        }

        /// <summary>
        /// 轮询等待单轴到位。超时抛出异常，可在界面调大「运动超时(ms)」。
        /// 调试：若频繁超时，检查使能状态、限位、目标是否超行程。
        /// </summary>
        public void WaitAxisInPosition(int axisIndex, int timeoutMs)
        {
            DateTime deadline = DateTime.UtcNow.AddMilliseconds(timeoutMs);
            while (DateTime.UtcNow < deadline)
            {
                if (IsAxisInPosition(axisIndex) && !IsAxisMoving(axisIndex))
                    return;

                Thread.Sleep(20);
            }

            throw new TimeoutException($"轴 {axisIndex} 在 {timeoutMs} ms 内未到位");
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            Disconnect();
            _disposed = true;
        }

        private void InitializeAxisList()
        {
            string axisCountText = _api.Transaction("?SYSINFO(13)");
            TotalAxisCount = Convert.ToInt32(axisCountText.Trim());

            _axisList = new Axis[TotalAxisCount + 1];
            for (int i = 0; i < TotalAxisCount; i++)
                _axisList[i] = (Axis)i;

            // 多轴命令(HaltM等)要求数组末尾以 ACSC_NONE(-1) 结束
            _axisList[TotalAxisCount] = Axis.ACSC_NONE;
        }

        private void EnsureConnected()
        {
            if (!IsConnected)
                throw new InvalidOperationException("ACS 控制器未连接");
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(AcsMotionController));
        }

        private void OnPhysicalMotionEnd(AxisMasks axisMask)
        {
            int axisNo = GetAxisNumberFromMask(axisMask);
            MotionCompleted?.Invoke(axisNo);
        }

        private static int GetAxisNumberFromMask(AxisMasks axisMask)
        {
            int bit = 0x01;
            for (int i = 0; i < 64; i++)
            {
                if ((int)axisMask == bit)
                    return i;

                bit <<= 1;
            }

            return (int)axisMask;
        }
    }
}
