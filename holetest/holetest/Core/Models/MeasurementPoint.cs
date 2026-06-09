using System;

namespace holetest.Core.Models
{
    /// <summary>单个测点记录，用于表格显示和 CSV 导出。</summary>
    public sealed class MeasurementPoint
    {
        public int Index { get; set; }
        public double X { get; set; }
        public double Y { get; set; }
        public double Z { get; set; }
        public double MeasuredValueMm { get; set; }
        public int RawValue { get; set; }       // 基恩士原始整数（0.01μm）
        public bool IsValid { get; set; }
        public string DataType { get; set; }    // 编码孔 / 物点，扫描时填入
        public DateTime Timestamp { get; set; }
        public string Message { get; set; }     // OK 或无效原因
    }
}
