namespace holetest.Core.Models
{
    /// <summary>三轴扫描区域参数，对应界面「三轴扫描参数」分组。</summary>
    public sealed class ScanParameters
    {
        public double StartX { get; set; }
        public double EndX { get; set; }
        public double StepX { get; set; } = 1.0;

        public double StartY { get; set; }
        public double EndY { get; set; }
        public double StepY { get; set; } = 1.0;

        public double StartZ { get; set; }
        public double EndZ { get; set; }
        public double StepZ { get; set; } = 1.0;

        /// <summary>扫描数据标记：「编码孔」或「物点」，写入每个测点及导出文件名。</summary>
        public string DataType { get; set; }
    }
}
