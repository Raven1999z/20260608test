using System;
using System.Collections.Generic;
using System.Threading;
using holetest.Core.Models;
using holetest.Devices.Acs;
using holetest.Devices.Keyence;

namespace holetest.Core
{
    /// <summary>
    /// 测量系统核心控制器：协调 ACS 位移与基恩士测量，供主程序调用。
    /// 架构：Form1(UI/监控线程) → 本类(业务逻辑) → ClNavigatorDevice / AcsMotionController(硬件封装)
    /// </summary>
    public sealed class MeasurementSystemController : IDisposable
    {
        private readonly ClNavigatorDevice _keyence;
        private readonly AcsMotionController _acs;
        private readonly object _stateLock = new object();

        // 扫描在独立后台线程运行，通过 _scanCts 取消，停止时调用 HaltAll 中断运动
        private CancellationTokenSource _scanCts;
        private Thread _scanThread;
        private SystemState _state = SystemState.Idle;
        private string _statusMessage = "就绪";
        private bool _disposed;

        public MeasurementSystemController()
        {
            _keyence = new ClNavigatorDevice(0);
            _acs = new AcsMotionController();
        }

        public SystemConfig Config { get; } = new SystemConfig();

        public SystemState State
        {
            get { lock (_stateLock) { return _state; } }
            private set
            {
                lock (_stateLock)
                {
                    _state = value;
                }

                StateChanged?.Invoke(value);
            }
        }

        public string StatusMessage
        {
            get { lock (_stateLock) { return _statusMessage; } }
            private set
            {
                lock (_stateLock)
                {
                    _statusMessage = value;
                }

                StatusMessageChanged?.Invoke(value);
            }
        }

        public bool IsKeyenceConnected => _keyence.IsConnected;
        public bool IsAcsConnected => _acs.IsConnected;
        public bool IsReady => IsKeyenceConnected && IsAcsConnected && State != SystemState.Scanning;

        public event Action<SystemState> StateChanged;
        public event Action<string> StatusMessageChanged;
        public event Action<MeasurementPoint> PointMeasured;
        public event Action<IReadOnlyList<MeasurementPoint>> ScanCompleted;
        public event Action<string> ErrorOccurred;
        public event Action<AxisPosition> PositionUpdated;

        public void Initialize()
        {
            _acs.CleanupStaleConnections();
            StatusMessage = "系统已初始化";
        }

        /// <summary>
        /// 连接全部设备。顺序：基恩士 → ACS → 三轴使能。
        /// 调试提示：基恩士失败常见为 CL3_IF.dll 缺失(0x8007007E)或 IP/端口错误(错误码105)；
        /// ACS 失败常见为 UMD 未装、IP 不通或平台非 x86。
        /// </summary>
        public void ConnectAll()
        {
            if (State == SystemState.Scanning)
                throw new InvalidOperationException("扫描进行中，无法连接设备");

            State = SystemState.Connecting;
            StatusMessage = "正在连接设备...";

            try
            {
                ConnectKeyence();
                ConnectAcs();
                // 连接成功后自动使能 X(0)/Y(1)/Z(2)，断开时自动 Disable
                _acs.EnableXyz();

                State = SystemState.Ready;
                StatusMessage = "设备已连接，三轴已使能";
            }
            catch (Exception ex)
            {
                State = SystemState.Error;
                StatusMessage = ex.Message;
                ErrorOccurred?.Invoke(ex.Message);
                throw;
            }
        }

        public void DisconnectAll()
        {
            StopScan();

            _keyence.StopMeasurement();
            _keyence.Disconnect();
            _acs.HaltAll();
            _acs.DisableXyz();
            _acs.Disconnect();

            State = SystemState.Idle;
            StatusMessage = "设备已断开";
        }

        public ClMeasurementReading ReadCurrentMeasurement()
        {
            return _keyence.ReadMeasurement(Config.KeyenceOutChannel);
        }

        public AxisPosition GetCurrentPosition()
        {
            AxisPosition position = _acs.GetPosition();
            PositionUpdated?.Invoke(position);
            return position;
        }

        public MeasurementPoint MeasureAtCurrentPosition()
        {
            AxisPosition position = _acs.GetPosition();
            return MeasureAt(position.X, position.Y, position.Z, -1);
        }

        public void MoveToPosition(double x, double y, double z)
        {
            if (!IsAcsConnected)
                throw new InvalidOperationException("ACS 未连接");

            _acs.MoveTo(new AxisPosition { X = x, Y = y, Z = z }, Config.MotionTimeoutMs);
            PositionUpdated?.Invoke(_acs.GetPosition());
        }

        /// <summary>手动位移：只移动指定单轴，其它轴保持不动。</summary>
        public void MoveAxisTo(int axisIndex, double position)
        {
            if (!IsAcsConnected)
                throw new InvalidOperationException("ACS 未连接");

            _acs.MoveAxisAbsolute(axisIndex, position, Config.MotionTimeoutMs);
            PositionUpdated?.Invoke(_acs.GetPosition());
        }

        /// <summary>
        /// 将当前物理位置设为坐标原点（SetFPosition=0），电机不会移动。
        /// </summary>
        public void ZeroCurrentPosition()
        {
            if (!IsAcsConnected)
                throw new InvalidOperationException("ACS 未连接");

            _acs.SetXyzPositionZero();
            PositionUpdated?.Invoke(new AxisPosition { X = 0, Y = 0, Z = 0 });
            StatusMessage = "当前位置已置零";
        }

        /// <summary>
        /// 启动区域扫描。parameters.DataType 由界面传入（编码孔/物点），写入每个测点。
        /// 扫描期间 State=Scanning，界面监控线程应暂停基恩士 200ms 轮询。
        /// </summary>
        public void StartScan(ScanParameters parameters)
        {
            if (State == SystemState.Scanning)
                throw new InvalidOperationException("扫描已在进行中");

            if (!IsReady)
                throw new InvalidOperationException("设备未就绪，请先连接");

            ValidateScanParameters(parameters);

            _scanCts = new CancellationTokenSource();
            State = SystemState.Scanning;
            StatusMessage = "扫描已启动";

            // 后台线程执行 ScanWorker，不阻塞 UI
            _scanThread = new Thread(() => ScanWorker(parameters, _scanCts.Token))
            {
                IsBackground = true,
                Name = "MeasurementScanThread"
            };
            _scanThread.Start();
        }

        public void StopScan()
        {
            if (State != SystemState.Scanning)
                return;

            State = SystemState.Stopping;
            StatusMessage = "正在停止扫描...";

            _scanCts?.Cancel();
            _acs.HaltAll();

            if (_scanThread != null && _scanThread.IsAlive)
                _scanThread.Join(5000);

            _scanCts?.Dispose();
            _scanCts = null;
            _scanThread = null;

            State = SystemState.Ready;
            StatusMessage = "扫描已停止";
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            StopScan();
            DisconnectAll();
            _keyence.Dispose();
            _acs.Dispose();
            _disposed = true;
        }

        private void ConnectKeyence()
        {
            if (Config.KeyenceUseUsb)
                _keyence.ConnectUsb();
            else
                _keyence.ConnectEthernet(Config.KeyenceIp, Config.KeyencePort);

            _keyence.StartMeasurement();
        }

        private void ConnectAcs()
        {
            if (Config.AcsUseSimulator)
                _acs.ConnectSimulator();
            else
                _acs.ConnectTcp(Config.AcsIp, Config.AcsPort);
        }

        /// <summary>
        /// 扫描主循环。运动策略（Y 优先）：
        ///   Z 定位（通常起点=终点，只动一次）→ 对每个 Y 只动 Y 轴 → 对每个 X 只动 X 轴 → 读基恩士
        /// 例：Y=0..5, X=0..5 → 每个 Y 行内 X 从 0 扫到 5，共 36 点。
        /// 注意：每轴单独 ToPoint，避免三轴同时指令导致未参与轴被误移动。
        /// </summary>
        private void ScanWorker(ScanParameters parameters, CancellationToken token)
        {
            List<MeasurementPoint> results = new List<MeasurementPoint>();
            int index = 0;

            try
            {
                // Z 起点=终点时视为固定高度，只扫描 XY 平面
                bool scanZRange = Math.Abs(parameters.EndZ - parameters.StartZ) > 1e-9;
                IEnumerable<double> zPositions = scanZRange
                    ? IterateAxis(parameters.StartZ, parameters.EndZ, parameters.StepZ)
                    : new[] { parameters.StartZ };

                foreach (double z in zPositions)
                {
                    if (token.IsCancellationRequested)
                        break;

                    if (scanZRange)
                    {
                        _acs.MoveAxisAbsolute(AcsMotionController.AxisZ, z, Config.MotionTimeoutMs);
                        NotifyPosition();
                    }
                    else if (index == 0)
                    {
                        // 首点之前将 Z 移到扫描高度（即使与当前相同也执行一次定位）
                        _acs.MoveAxisAbsolute(AcsMotionController.AxisZ, z, Config.MotionTimeoutMs);
                        NotifyPosition();
                    }

                    // 外循环：Y 轴（行）
                    foreach (double y in IterateAxis(parameters.StartY, parameters.EndY, parameters.StepY))
                    {
                        if (token.IsCancellationRequested)
                            break;

                        _acs.MoveAxisAbsolute(AcsMotionController.AxisY, y, Config.MotionTimeoutMs);
                        NotifyPosition();

                        // 内循环：X 轴（列），每换一行 Y 后 X 从起点重新开始
                        foreach (double x in IterateAxis(parameters.StartX, parameters.EndX, parameters.StepX))
                        {
                            if (token.IsCancellationRequested)
                                break;

                            _acs.MoveAxisAbsolute(AcsMotionController.AxisX, x, Config.MotionTimeoutMs);
                            NotifyPosition();

                            // 直接读硬件，不读界面显示；读数前等待稳定延时
                            MeasurementPoint point = CollectMeasurement(x, y, z, index++, parameters.DataType);
                            results.Add(point);
                            PointMeasured?.Invoke(point);

                            if (!point.IsValid)
                                StatusMessage = $"测点 {point.Index} 数据无效: {point.Message}";
                            else
                                StatusMessage = $"已完成测点 {point.Index} (Y:{y:F3}, X:{x:F3}, Z:{z:F3})";
                        }
                    }
                }

                if (!token.IsCancellationRequested)
                {
                    State = SystemState.Ready;
                    StatusMessage = $"扫描完成，共 {results.Count} 个点";
                    ScanCompleted?.Invoke(results);
                }
            }
            catch (Exception ex)
            {
                State = SystemState.Error;
                StatusMessage = ex.Message;
                ErrorOccurred?.Invoke(ex.Message);
            }
            finally
            {
                if (State == SystemState.Scanning)
                {
                    State = SystemState.Ready;
                    StatusMessage = "扫描结束";
                }
            }
        }

        private static IEnumerable<double> IterateAxis(double start, double end, double step)
        {
            double absStep = Math.Abs(step);
            int direction = end >= start ? 1 : -1;

            for (double value = start; ; value += absStep * direction)
            {
                if (direction > 0 && value > end + 1e-9)
                    yield break;

                if (direction < 0 && value < end - 1e-9)
                    yield break;

                yield return value;
            }
        }

        private void NotifyPosition()
        {
            PositionUpdated?.Invoke(_acs.GetPosition());
        }

        /// <summary>
        /// 在已到位坐标采集基恩士数据。SettleDelayMs 可在界面「稳定延时」调整，
        /// 现场振动大时可适当加大（如 200~500ms）。
        /// </summary>
        private MeasurementPoint CollectMeasurement(double x, double y, double z, int index, string dataType = null)
        {
            MeasurementPoint point = new MeasurementPoint
            {
                Index = index,
                X = x,
                Y = y,
                Z = z,
                DataType = dataType,
                Timestamp = DateTime.Now
            };

            try
            {
                Thread.Sleep(Config.SettleDelayMs);

                // OUT 通道由 Config.KeyenceOutChannel 指定，对应界面「OUT通道(0)」即 OUT1
                ClMeasurementReading reading = _keyence.ReadMeasurement(Config.KeyenceOutChannel);
                point.MeasuredValueMm = reading.ValueMm;
                point.RawValue = reading.RawValue;
                point.IsValid = reading.IsValid;
                point.Message = reading.IsValid ? "OK" : reading.ValueInfo.ToString();
            }
            catch (Exception ex)
            {
                point.IsValid = false;
                point.Message = ex.Message;
            }

            return point;
        }

        private MeasurementPoint MeasureAt(double x, double y, double z, int index)
        {
            _acs.MoveTo(new AxisPosition { X = x, Y = y, Z = z }, Config.MotionTimeoutMs);
            NotifyPosition();
            return CollectMeasurement(x, y, z, index);
        }

        private static void ValidateScanParameters(ScanParameters parameters)
        {
            if (parameters == null)
                throw new ArgumentNullException(nameof(parameters));

            if (parameters.StepX == 0 || parameters.StepY == 0 || parameters.StepZ == 0)
                throw new ArgumentException("步进值不能为 0");
        }
    }
}
