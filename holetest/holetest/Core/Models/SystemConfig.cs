namespace holetest.Core.Models
{
    /// <summary>设备连接与运动/测量参数，由 Form1.ApplyConfigFromUi 写入。</summary>
    public sealed class SystemConfig
    {
        // 基恩士连接
        public string KeyenceIp { get; set; } = "192.168.0.10";
        public ushort KeyencePort { get; set; } = 24691;
        public bool KeyenceUseUsb { get; set; }

        // ACS 连接
        public string AcsIp { get; set; } = "10.0.0.100";
        public int AcsPort { get; set; } = 701;
        public bool AcsUseSimulator { get; set; }

        public int KeyenceOutChannel { get; set; }  // 0=OUT1, 界面「OUT通道(0)」
        public int SettleDelayMs { get; set; } = 100;   // 到位后等待再读基恩士
        public int MotionTimeoutMs { get; set; } = 30000; // 单轴运动超时
    }
}
