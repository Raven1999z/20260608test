namespace holetest.Core.Models
{
    /// <summary>系统状态机，驱动界面按钮启用/禁用和基恩士轮询逻辑。</summary>
    public enum SystemState
    {
        Idle,       // 未连接
        Connecting, // 正在连接设备
        Ready,      // 已连接，可测量/扫描
        Scanning,   // 扫描中（基恩士 200ms 轮询暂停）
        Stopping,   // 正在停止扫描
        Error       // 出错，查看日志和 StatusMessage
    }
}
