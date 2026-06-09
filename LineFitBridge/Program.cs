using System;
using System.Globalization;
using System.IO;
using HoleLineFit;
using MathWorks.MATLAB.NET.Arrays;

namespace LineFitBridge
{
    internal static class Program
    {
        private static int Main(string[] args)
        {
            if (args.Length < 4)
            {
                return 1;
            }

            string operation = args[0].ToLowerInvariant();
            string dataPath = args[1];
            string configPath = args[2];
            string outputPath = args[3];

            try
            {
                double[,] data = JsonHelper.ReadMatrix(File.ReadAllText(dataPath));
                ConfigData config = JsonHelper.ReadConfig(File.ReadAllText(configPath));
                using (LineFitCalculator calculator = new LineFitCalculator())
                using (MWNumericArray mwData = new MWNumericArray(data))
                using (MWStructArray mwConfig = config.ToMwStruct())
                {
                    string resultJson;
                    switch (operation)
                    {
                        case "maxmin":
                            resultJson = RunCenter(calculator.calcCenterMaxmin(mwData, mwConfig));
                            break;
                        case "bian":
                            resultJson = RunCenter(calculator.calcCenterBian(mwData, mwConfig));
                            break;
                        case "threshold":
                            resultJson = RunCenter(calculator.calcCenterBianThreshold(mwData, mwConfig));
                            break;
                        case "deviation":
                        case "deviation_true_offset":
                            if (args.Length < 7)
                            {
                                throw new InvalidOperationException("偏差计算需要 targetPoint 三个坐标参数");
                            }

                            double[] target = new[]
                            {
                                double.Parse(args[4], CultureInfo.InvariantCulture),
                                double.Parse(args[5], CultureInfo.InvariantCulture),
                                double.Parse(args[6], CultureInfo.InvariantCulture)
                            };
                            using (MWNumericArray mwTarget = new MWNumericArray(target))
                            {
                                if (operation == "deviation_true_offset")
                                {
                                    MWArray[] outputs = calculator.calcDeviationBianTrueOffset(4, mwData, mwTarget, mwConfig);
                                    resultJson = RunTrueOffsetDeviation(outputs);
                                }
                                else
                                {
                                    MWArray[] outputs = calculator.calcDeviationBian(3, mwData, mwTarget, mwConfig);
                                    resultJson = RunDeviation(outputs);
                                }
                            }
                            break;
                        default:
                            throw new InvalidOperationException("未知操作: " + operation);
                    }

                    File.WriteAllText(outputPath, resultJson);
                }

                return 0;
            }
            catch (Exception ex)
            {
                File.WriteAllText(outputPath, "{\"success\":false,\"message\":\"" + JsonHelper.Escape(ex.Message) + "\"}");
                return 2;
            }
        }

        private static string RunCenter(MWArray output)
        {
            double[,] center = (double[,])((MWNumericArray)output).ToArray();
            return "{\"success\":true,\"centerPoint\":[" +
                   center[0, 0].ToString(CultureInfo.InvariantCulture) + "," +
                   center[0, 1].ToString(CultureInfo.InvariantCulture) + "," +
                   center[0, 2].ToString(CultureInfo.InvariantCulture) + "]}";
        }

        private static string RunDeviation(MWArray[] outputs)
        {
            double x = ReadScalar(outputs[0]);
            double y = ReadScalar(outputs[1]);
            double z = ReadScalar(outputs[2]);
            return "{\"success\":true,\"xDeviation\":" + x.ToString(CultureInfo.InvariantCulture) +
                   ",\"yDeviation\":" + y.ToString(CultureInfo.InvariantCulture) +
                   ",\"zDeviation\":" + z.ToString(CultureInfo.InvariantCulture) + "}";
        }

        private static string RunTrueOffsetDeviation(MWArray[] outputs)
        {
            double x = ReadScalar(outputs[0]);
            double y = ReadScalar(outputs[1]);
            double z = ReadScalar(outputs[2]);
            double[,] trueCenter = (double[,])((MWNumericArray)outputs[3]).ToArray();
            return "{\"success\":true,\"xDeviation\":" + x.ToString(CultureInfo.InvariantCulture) +
                   ",\"yDeviation\":" + y.ToString(CultureInfo.InvariantCulture) +
                   ",\"zDeviation\":" + z.ToString(CultureInfo.InvariantCulture) +
                   ",\"trueHoleCenter\":[" +
                   trueCenter[0, 0].ToString(CultureInfo.InvariantCulture) + "," +
                   trueCenter[0, 1].ToString(CultureInfo.InvariantCulture) + "," +
                   trueCenter[0, 2].ToString(CultureInfo.InvariantCulture) + "]}";
        }

        private static double ReadScalar(MWArray value)
        {
            double[,] arr = (double[,])((MWNumericArray)value).ToArray();
            return arr[0, 0];
        }
    }

    internal sealed class ConfigData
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

        public MWStructArray ToMwStruct()
        {
            string[] fields =
            {
                "invalidCol4Min", "invalidCol4Max", "useHalfData", "roundDigits", "showFigure",
                "zFilterMin", "xSplitThreshold", "nPointsLeft", "nPointsRight",
                "deviationThreshold", "extendFactor", "extendStartK", "yTolerance", "kStep",
                "axisYExtendAfterTarget", "trueHoleOffsetX", "trueHoleOffsetY", "trueHoleOffsetZ",
                "trueHoleRotZDeg", "trueHoleRotXDeg", "axisLimits"
            };

            MWStructArray config = new MWStructArray(1, 1, fields);
            config["invalidCol4Min", 1] = new MWNumericArray(InvalidCol4Min);
            config["invalidCol4Max", 1] = new MWNumericArray(InvalidCol4Max);
            config["useHalfData", 1] = ToLogicalArray(UseHalfData);
            config["roundDigits", 1] = new MWNumericArray(RoundDigits);
            config["showFigure", 1] = ToLogicalArray(ShowFigure);
            config["zFilterMin", 1] = new MWNumericArray(ZFilterMin);
            config["xSplitThreshold", 1] = new MWNumericArray(XSplitThreshold);
            config["nPointsLeft", 1] = new MWNumericArray(NPointsLeft);
            config["nPointsRight", 1] = new MWNumericArray(NPointsRight);
            config["deviationThreshold", 1] = new MWNumericArray(DeviationThreshold);
            config["extendFactor", 1] = new MWNumericArray(ExtendFactor);
            config["extendStartK", 1] = new MWNumericArray(ExtendStartK);
            config["yTolerance", 1] = new MWNumericArray(YTolerance);
            config["kStep", 1] = new MWNumericArray(KStep);
            config["axisYExtendAfterTarget", 1] = new MWNumericArray(AxisYExtendAfterTarget);
            config["trueHoleOffsetX", 1] = new MWNumericArray(TrueHoleOffsetX);
            config["trueHoleOffsetY", 1] = new MWNumericArray(TrueHoleOffsetY);
            config["trueHoleOffsetZ", 1] = new MWNumericArray(TrueHoleOffsetZ);
            config["trueHoleRotZDeg", 1] = new MWNumericArray(TrueHoleRotZDeg);
            config["trueHoleRotXDeg", 1] = new MWNumericArray(TrueHoleRotXDeg);
            if (AxisLimits != null && AxisLimits.Length == 6)
            {
                config["axisLimits", 1] = new MWNumericArray(AxisLimits);
            }

            return config;
        }

        private static MWNumericArray ToLogicalArray(bool value)
        {
            return new MWNumericArray(value ? 1.0 : 0.0);
        }
    }

    internal static class JsonHelper
    {
        public static double[,] ReadMatrix(string json)
        {
            string trimmed = json.Trim();
            if (!trimmed.StartsWith("[", StringComparison.Ordinal))
            {
                throw new InvalidDataException("数据 JSON 格式错误");
            }

            string[] rows = trimmed.Trim('[', ']').Split(new[] { "],[" }, StringSplitOptions.None);
            double[,] data = new double[rows.Length, 4];
            for (int i = 0; i < rows.Length; i++)
            {
                string row = rows[i].Trim('[', ']', ' ');
                string[] cols = row.Split(',');
                if (cols.Length < 4)
                {
                    throw new InvalidDataException("每行需要 4 列数据");
                }

                for (int j = 0; j < 4; j++)
                {
                    data[i, j] = double.Parse(cols[j], CultureInfo.InvariantCulture);
                }
            }

            return data;
        }

        public static ConfigData ReadConfig(string json)
        {
            ConfigData config = new ConfigData();
            config.InvalidCol4Min = ReadDouble(json, "invalidCol4Min", config.InvalidCol4Min);
            config.InvalidCol4Max = ReadDouble(json, "invalidCol4Max", config.InvalidCol4Max);
            config.UseHalfData = ReadBool(json, "useHalfData", config.UseHalfData);
            config.RoundDigits = (int)ReadDouble(json, "roundDigits", config.RoundDigits);
            config.ShowFigure = ReadBool(json, "showFigure", config.ShowFigure);
            config.ZFilterMin = ReadDouble(json, "zFilterMin", config.ZFilterMin);
            config.XSplitThreshold = ReadDouble(json, "xSplitThreshold", config.XSplitThreshold);
            config.NPointsLeft = (int)ReadDouble(json, "nPointsLeft", config.NPointsLeft);
            config.NPointsRight = (int)ReadDouble(json, "nPointsRight", config.NPointsRight);
            config.DeviationThreshold = ReadDouble(json, "deviationThreshold", config.DeviationThreshold);
            config.ExtendFactor = ReadDouble(json, "extendFactor", config.ExtendFactor);
            config.ExtendStartK = ReadDouble(json, "extendStartK", config.ExtendStartK);
            config.YTolerance = ReadDouble(json, "yTolerance", config.YTolerance);
            config.KStep = ReadDouble(json, "kStep", config.KStep);
            config.AxisYExtendAfterTarget = ReadDouble(json, "axisYExtendAfterTarget", config.AxisYExtendAfterTarget);
            config.TrueHoleOffsetX = ReadDouble(json, "trueHoleOffsetX", config.TrueHoleOffsetX);
            config.TrueHoleOffsetY = ReadDouble(json, "trueHoleOffsetY", config.TrueHoleOffsetY);
            config.TrueHoleOffsetZ = ReadDouble(json, "trueHoleOffsetZ", config.TrueHoleOffsetZ);
            config.TrueHoleRotZDeg = ReadDouble(json, "trueHoleRotZDeg", config.TrueHoleRotZDeg);
            config.TrueHoleRotXDeg = ReadDouble(json, "trueHoleRotXDeg", config.TrueHoleRotXDeg);
            config.AxisLimits = ReadDoubleArray(json, "axisLimits");
            return config;
        }

        private static double[] ReadDoubleArray(string json, string key)
        {
            string token = "\"" + key + "\":[";
            int idx = json.IndexOf(token, StringComparison.Ordinal);
            if (idx < 0)
            {
                return null;
            }

            int start = idx + token.Length;
            int end = json.IndexOf(']', start);
            if (end < 0)
            {
                return null;
            }

            string[] parts = json.Substring(start, end - start).Split(',');
            double[] values = new double[parts.Length];
            for (int i = 0; i < parts.Length; i++)
            {
                values[i] = double.Parse(parts[i].Trim(), CultureInfo.InvariantCulture);
            }

            return values;
        }

        private static double ReadDouble(string json, string key, double fallback)
        {
            string token = "\"" + key + "\":";
            int idx = json.IndexOf(token, StringComparison.Ordinal);
            if (idx < 0) return fallback;
            int start = idx + token.Length;
            int end = start;
            while (end < json.Length && "0123456789.-eE+".IndexOf(json[end]) >= 0) end++;
            double value;
            return double.TryParse(json.Substring(start, end - start), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
                ? value
                : fallback;
        }

        private static bool ReadBool(string json, string key, bool fallback)
        {
            string token = "\"" + key + "\":";
            int idx = json.IndexOf(token, StringComparison.Ordinal);
            if (idx < 0) return fallback;
            return json.IndexOf("true", idx, StringComparison.OrdinalIgnoreCase) > idx
                && json.IndexOf("true", idx, StringComparison.OrdinalIgnoreCase) < idx + token.Length + 6;
        }

        public static string Escape(string text)
        {
            return (text ?? string.Empty).Replace("\\", "\\\\").Replace("\"", "\\\"");
        }
    }
}
