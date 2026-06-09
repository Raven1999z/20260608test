using System;
using System.Runtime.InteropServices;

namespace holetest.Devices.Keyence
{
    public enum ClConnectionType
    {
        None,
        Usb,
        Ethernet
    }

    public sealed class ClMeasurementReading
    {
        public int OutChannel { get; set; }
        public int RawValue { get; set; }
        public double ValueMm { get; set; }
        public CL3IF_VALUE_INFO ValueInfo { get; set; }
        public bool IsValid => ValueInfo == CL3IF_VALUE_INFO.CL3IF_VALUE_INFO_VALID;
    }

    /// <summary>
    /// 基恩士 CL 系列激光同轴位移计封装。
    /// 依赖：CL3_IF.dll（x86）须与 exe 同目录；P/Invoke 定义见 NativeMethods.cs。
    /// 常见错误码：0=成功, 105=连接失败, 106=超时, 0x8007007E=DLL未找到。
    /// </summary>
    public sealed class ClNavigatorDevice : IDisposable
    {
        private const int MeasurementBufferSize = 512000;
        // 基恩士返回值为 0.01μm 整数，换算为 mm
        private const double RawToMmScale = 0.00001;

        private readonly int _deviceId;
        private bool _disposed;

        public ClNavigatorDevice(int deviceId = 0)
        {
            if (deviceId < 0 || deviceId >= NativeMethods.CL3IF_MAX_DEVICE_COUNT)
                throw new ArgumentOutOfRangeException(nameof(deviceId));

            _deviceId = deviceId;
        }

        public ClConnectionType ConnectionType { get; private set; } = ClConnectionType.None;

        public bool IsConnected => ConnectionType != ClConnectionType.None;

        public static CL3IF_VERSION_INFO GetLibraryVersion()
        {
            return NativeMethods.CL3IF_GetVersion();
        }

        public void ConnectUsb(uint timeoutMs = 5000)
        {
            ThrowIfDisposed();
            Disconnect();

            int result = NativeMethods.CL3IF_OpenUsbCommunication(_deviceId, timeoutMs);
            EnsureSuccess(result, "USB 连接失败");
            ConnectionType = ClConnectionType.Usb;
        }

        public void ConnectEthernet(string ipAddress, ushort port, uint timeoutMs = 10000)
        {
            ThrowIfDisposed();
            if (string.IsNullOrWhiteSpace(ipAddress))
                throw new ArgumentException("IP 地址不能为空", nameof(ipAddress));

            Disconnect();

            CL3IF_ETHERNET_SETTING setting = new CL3IF_ETHERNET_SETTING
            {
                ipAddress = ParseIpAddress(ipAddress),
                portNo = port,
                reserved = new byte[2]
            };

            int result = NativeMethods.CL3IF_OpenEthernetCommunication(_deviceId, ref setting, timeoutMs);
            EnsureSuccess(result, "以太网连接失败");
            ConnectionType = ClConnectionType.Ethernet;
        }

        public void Disconnect()
        {
            if (!IsConnected)
                return;

            NativeMethods.CL3IF_CloseCommunication(_deviceId);
            ConnectionType = ClConnectionType.None;
        }

        public void StartMeasurement()
        {
            ThrowIfDisposed();
            EnsureConnected();
            EnsureSuccess(NativeMethods.CL3IF_MeasurementControl(_deviceId, true), "启动测量失败");
        }

        public void StopMeasurement()
        {
            if (!IsConnected)
                return;

            NativeMethods.CL3IF_MeasurementControl(_deviceId, false);
        }

        /// <summary>
        /// 读取指定 OUT 通道瞬时测量值。界面 200ms 刷新和扫描采点均调用此方法。
        /// valueInfo：0=有效, 2=无效, 3/4=超量程正/负。
        /// </summary>
        public ClMeasurementReading ReadMeasurement(int outChannel = 0)
        {
            ThrowIfDisposed();
            EnsureConnected();

            if (outChannel < 0 || outChannel >= NativeMethods.CL3IF_MAX_OUT_COUNT)
                throw new ArgumentOutOfRangeException(nameof(outChannel));

            byte[] buffer = new byte[MeasurementBufferSize];
            using (PinnedObject pin = new PinnedObject(buffer))
            {
                int result = NativeMethods.CL3IF_GetMeasurementData(_deviceId, pin.Pointer);
                EnsureSuccess(result, "读取测量值失败");

                // 缓冲区布局：CL3IF_ADD_INFO + OUT1..OUT8，需手动按偏移解析
                int readPosition = Marshal.SizeOf(typeof(CL3IF_ADD_INFO));
                int channelSize = Marshal.SizeOf(typeof(CL3IF_OUTMEASUREMENT_DATA));
                IntPtr channelPtr = pin.Pointer + readPosition + (channelSize * outChannel);
                CL3IF_OUTMEASUREMENT_DATA channelData =
                    (CL3IF_OUTMEASUREMENT_DATA)Marshal.PtrToStructure(channelPtr, typeof(CL3IF_OUTMEASUREMENT_DATA));

                return new ClMeasurementReading
                {
                    OutChannel = outChannel,
                    RawValue = channelData.measurementValue,
                    ValueMm = channelData.measurementValue * RawToMmScale,
                    ValueInfo = (CL3IF_VALUE_INFO)channelData.valueInfo
                };
            }
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            Disconnect();
            _disposed = true;
        }

        private void EnsureConnected()
        {
            if (!IsConnected)
                throw new InvalidOperationException("基恩士位移计未连接");
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(ClNavigatorDevice));
        }

        private static byte[] ParseIpAddress(string ipAddress)
        {
            string[] parts = ipAddress.Split('.');
            if (parts.Length != 4)
                throw new ArgumentException("IP 地址格式无效", nameof(ipAddress));

            byte[] bytes = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                if (!byte.TryParse(parts[i], out bytes[i]))
                    throw new ArgumentException("IP 地址格式无效", nameof(ipAddress));
            }

            return bytes;
        }

        private static void EnsureSuccess(int returnCode, string message)
        {
            if (returnCode != NativeMethods.CL3IF_RC_OK)
                throw new InvalidOperationException($"{message}，错误码: {returnCode}");
        }
    }
}
