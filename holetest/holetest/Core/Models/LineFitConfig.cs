namespace holetest.Core.Models
{
    /// <summary>
    /// 直线拟合算法参数，对应 MATLAB defaultLineFitConfig / mergeLineFitConfig。
    /// </summary>
    public sealed class LineFitConfig
    {
        public double InvalidCol4Min { get; set; } = -100;
        public double InvalidCol4Max { get; set; } = -99;
        public bool UseHalfData { get; set; }
        public int RoundDigits { get; set; } = -1;
        public bool ShowFigure { get; set; } = true;
        public double ZFilterMin { get; set; } = -0.6;
        public double XSplitThreshold { get; set; } = 1;
        public int NPointsLeft { get; set; } = 25;
        public int NPointsRight { get; set; } = 5;
        public double DeviationThreshold { get; set; } = 0.02;
        public double ExtendFactor { get; set; } = 1;
        public double ExtendStartK { get; set; } = 2;
        public double YTolerance { get; set; } = 0.001;
        public double KStep { get; set; } = 0.00001;
        public double[] AxisLimits { get; set; }
        public double AxisYExtendAfterTarget { get; set; } = 100;
        public double TrueHoleOffsetX { get; set; } = 0.2;
        public double TrueHoleOffsetY { get; set; } = 1.52;
        public double TrueHoleOffsetZ { get; set; } = 0.53;
        public double TrueHoleRotZDeg { get; set; } = -0.15;
        public double TrueHoleRotXDeg { get; set; } = 0.05;
        public double[] ViewAngles { get; set; } = { 33.77, 17.40 };

        public static LineFitConfig ForMaxmin()
        {
            return new LineFitConfig
            {
                ZFilterMin = -0.6,
                XSplitThreshold = 1,
                NPointsLeft = 25,
                NPointsRight = 5,
                RoundDigits = -1
            };
        }

        public static LineFitConfig ForBian()
        {
            return new LineFitConfig
            {
                ZFilterMin = -0.1,
                XSplitThreshold = 1,
                RoundDigits = 3,
                ExtendFactor = 1
            };
        }

        public static LineFitConfig ForBianThreshold()
        {
            return new LineFitConfig
            {
                ZFilterMin = -0.1,
                XSplitThreshold = 1,
                RoundDigits = 3,
                DeviationThreshold = 0.02,
                UseHalfData = false
            };
        }

        public static LineFitConfig ForDeviation()
        {
            return new LineFitConfig
            {
                ZFilterMin = -0.1,
                XSplitThreshold = 1,
                RoundDigits = 3,
                ExtendFactor = 6,
                ExtendStartK = 2,
                YTolerance = 0.001,
                KStep = 0.00001,
                AxisYExtendAfterTarget = 100
            };
        }

        public static LineFitConfig ForDeviationTrueOffset()
        {
            LineFitConfig config = ForDeviation();
            config.TrueHoleOffsetX = 0.2;
            config.TrueHoleOffsetY = 1.52;
            config.TrueHoleOffsetZ = 0.53;
            config.TrueHoleRotZDeg = -0.15;
            config.TrueHoleRotXDeg = 0.05;
            return config;
        }
    }
}
