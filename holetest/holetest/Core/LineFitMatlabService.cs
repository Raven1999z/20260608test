using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using holetest.Core.Models;

namespace holetest.Core
{
    public enum CenterFitAlgorithm
    {
        Maxmin,
        Bian,
        BianThreshold
    }

    public sealed class LineFitResult
    {
        public bool Success { get; set; }
        public string Message { get; set; }
        public double[] CenterPoint { get; set; }
        public double? XDeviation { get; set; }
        public double? YDeviation { get; set; }
        public double? ZDeviation { get; set; }
        public double[] TrueHoleCenter { get; set; }
    }

    /// <summary>
    /// 通过 x64 桥接进程调用 MATLAB 编译的 HoleLineFit.dll。
    /// </summary>
    public sealed class LineFitMatlabService : IDisposable
    {
        private readonly string _bridgeExePath;

        public LineFitMatlabService()
        {
            _bridgeExePath = ResolveBridgeExePath();
        }

        public bool IsAvailable => !string.IsNullOrEmpty(_bridgeExePath) && File.Exists(_bridgeExePath);

        private static string ResolveBridgeExePath()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string[] candidates =
            {
                Path.Combine(baseDir, "LineFitBridge.exe"),
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\LineFitBridge\bin\x64\Debug\LineFitBridge.exe")),
                Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\LineFitBridge\bin\x64\Release\LineFitBridge.exe"))
            };

            foreach (string candidate in candidates)
            {
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            return Path.Combine(baseDir, "LineFitBridge.exe");
        }

        public LineFitResult CalcCenter(double[,] data, CenterFitAlgorithm algorithm, LineFitConfig config)
        {
            return InvokeBridge(MapCenterAlgorithm(algorithm), data, config, null);
        }

        public LineFitResult CalcDeviation(double[,] data, double[] targetPoint, LineFitConfig config)
        {
            return InvokeBridge("deviation", data, config, targetPoint);
        }

        public LineFitResult CalcDeviationTrueOffset(double[,] data, double[] targetPoint, LineFitConfig config)
        {
            return InvokeBridge("deviation_true_offset", data, config, targetPoint);
        }

        private static string MapCenterAlgorithm(CenterFitAlgorithm algorithm)
        {
            switch (algorithm)
            {
                case CenterFitAlgorithm.Maxmin: return "maxmin";
                case CenterFitAlgorithm.Bian: return "bian";
                case CenterFitAlgorithm.BianThreshold: return "threshold";
                default: throw new ArgumentOutOfRangeException(nameof(algorithm));
            }
        }

        private LineFitResult InvokeBridge(string operation, double[,] data, LineFitConfig config, double[] targetPoint)
        {
            if (!IsAvailable)
            {
                return new LineFitResult
                {
                    Success = false,
                    Message = "未找到 LineFitBridge.exe，请先编译 LineFitBridge 并复制到输出目录。"
                };
            }

            string tempDir = Path.Combine(Path.GetTempPath(), "holetest_linefit_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDir);

            try
            {
                string dataPath = Path.Combine(tempDir, "data.json");
                string configPath = Path.Combine(tempDir, "config.json");
                string outputPath = Path.Combine(tempDir, "result.json");

                File.WriteAllText(dataPath, SimpleJson.SerializeMatrix(data), Encoding.UTF8);
                File.WriteAllText(configPath, SimpleJson.SerializeConfig(config), Encoding.UTF8);

                StringBuilder args = new StringBuilder();
                args.Append(operation).Append(' ');
                args.Append('"').Append(dataPath).Append('"').Append(' ');
                args.Append('"').Append(configPath).Append('"').Append(' ');
                args.Append('"').Append(outputPath).Append('"');

                if (targetPoint != null)
                {
                    args.Append(' ');
                    args.Append(targetPoint[0].ToString(CultureInfo.InvariantCulture)).Append(' ');
                    args.Append(targetPoint[1].ToString(CultureInfo.InvariantCulture)).Append(' ');
                    args.Append(targetPoint[2].ToString(CultureInfo.InvariantCulture));
                }

                ProcessStartInfo startInfo = new ProcessStartInfo
                {
                    FileName = _bridgeExePath,
                    Arguments = args.ToString(),
                    UseShellExecute = true,
                    WorkingDirectory = Path.GetDirectoryName(_bridgeExePath) ?? AppDomain.CurrentDomain.BaseDirectory
                };

                int exitCode = -1;
                int waitTimeout = config.ShowFigure ? -1 : 300000;
                using (Process process = Process.Start(startInfo))
                {
                    if (process == null)
                    {
                        return new LineFitResult { Success = false, Message = "无法启动 LineFitBridge.exe" };
                    }

                    if (!process.WaitForExit(waitTimeout))
                    {
                        try
                        {
                            process.Kill();
                        }
                        catch
                        {
                        }

                        return new LineFitResult
                        {
                            Success = false,
                            Message = config.ShowFigure
                                ? "MATLAB 计算超时，请关闭图窗后重试"
                                : "LineFitBridge 计算超时"
                        };
                    }

                    try
                    {
                        exitCode = process.ExitCode;
                    }
                    catch
                    {
                        exitCode = -1;
                    }
                }

                if (!File.Exists(outputPath))
                {
                    return new LineFitResult { Success = false, Message = "桥接进程未生成结果文件，退出码: " + exitCode };
                }

                LineFitResult result = SimpleJson.ParseResult(File.ReadAllText(outputPath, Encoding.UTF8));
                if (!result.Success && string.IsNullOrWhiteSpace(result.Message))
                {
                    result.Message = "LineFitBridge 退出码: " + exitCode;
                }

                return result;
            }
            catch (Exception ex)
            {
                return new LineFitResult { Success = false, Message = ex.Message };
            }
            finally
            {
                try
                {
                    if (Directory.Exists(tempDir))
                    {
                        Directory.Delete(tempDir, true);
                    }
                }
                catch
                {
                }
            }
        }

        public void Dispose()
        {
        }
    }

    internal static class SimpleJson
    {
        public static string SerializeMatrix(double[,] data)
        {
            int rows = data.GetLength(0);
            int cols = data.GetLength(1);
            StringBuilder sb = new StringBuilder();
            sb.Append('[');
            for (int i = 0; i < rows; i++)
            {
                if (i > 0) sb.Append(',');
                sb.Append('[');
                for (int j = 0; j < cols; j++)
                {
                    if (j > 0) sb.Append(',');
                    sb.Append(data[i, j].ToString(CultureInfo.InvariantCulture));
                }
                sb.Append(']');
            }
            sb.Append(']');
            return sb.ToString();
        }

        public static string SerializeConfig(LineFitConfig config)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append('{');
            AppendField(sb, "invalidCol4Min", config.InvalidCol4Min, true);
            AppendField(sb, "invalidCol4Max", config.InvalidCol4Max);
            AppendField(sb, "useHalfData", config.UseHalfData);
            AppendField(sb, "roundDigits", config.RoundDigits);
            AppendField(sb, "showFigure", config.ShowFigure);
            AppendField(sb, "zFilterMin", config.ZFilterMin);
            AppendField(sb, "xSplitThreshold", config.XSplitThreshold);
            AppendField(sb, "nPointsLeft", config.NPointsLeft);
            AppendField(sb, "nPointsRight", config.NPointsRight);
            AppendField(sb, "deviationThreshold", config.DeviationThreshold);
            AppendField(sb, "extendFactor", config.ExtendFactor);
            AppendField(sb, "extendStartK", config.ExtendStartK);
            AppendField(sb, "yTolerance", config.YTolerance);
            AppendField(sb, "kStep", config.KStep);
            AppendField(sb, "axisYExtendAfterTarget", config.AxisYExtendAfterTarget);
            AppendField(sb, "trueHoleOffsetX", config.TrueHoleOffsetX);
            AppendField(sb, "trueHoleOffsetY", config.TrueHoleOffsetY);
            AppendField(sb, "trueHoleOffsetZ", config.TrueHoleOffsetZ);
            AppendField(sb, "trueHoleRotZDeg", config.TrueHoleRotZDeg);
            AppendField(sb, "trueHoleRotXDeg", config.TrueHoleRotXDeg);
            if (config.AxisLimits != null && config.AxisLimits.Length == 6)
            {
                sb.Append(",\"axisLimits\":[");
                for (int i = 0; i < config.AxisLimits.Length; i++)
                {
                    if (i > 0)
                    {
                        sb.Append(',');
                    }

                    sb.Append(config.AxisLimits[i].ToString(CultureInfo.InvariantCulture));
                }

                sb.Append(']');
            }

            sb.Append('}');
            return sb.ToString();
        }

        private static void AppendField(StringBuilder sb, string name, double value, bool first = false)
        {
            if (!first) sb.Append(',');
            sb.Append('"').Append(name).Append("\":");
            sb.Append(value.ToString(CultureInfo.InvariantCulture));
        }

        private static void AppendField(StringBuilder sb, string name, int value, bool first = false)
        {
            if (!first) sb.Append(',');
            sb.Append('"').Append(name).Append("\":");
            sb.Append(value.ToString(CultureInfo.InvariantCulture));
        }

        private static void AppendField(StringBuilder sb, string name, bool value, bool first = false)
        {
            if (!first) sb.Append(',');
            sb.Append('"').Append(name).Append("\":");
            sb.Append(value ? "true" : "false");
        }

        public static LineFitResult ParseResult(string json)
        {
            LineFitResult result = new LineFitResult
            {
                Success = ReadBool(json, "success"),
                Message = ReadString(json, "message")
            };

            double[] center = ReadArray3(json, "centerPoint");
            if (center != null)
            {
                result.CenterPoint = center;
            }

            if (TryReadDouble(json, "xDeviation", out double x)) result.XDeviation = x;
            if (TryReadDouble(json, "yDeviation", out double y)) result.YDeviation = y;
            if (TryReadDouble(json, "zDeviation", out double z)) result.ZDeviation = z;

            double[] trueHoleCenter = ReadArray3(json, "trueHoleCenter");
            if (trueHoleCenter != null)
            {
                result.TrueHoleCenter = trueHoleCenter;
            }

            return result;
        }

        private static bool ReadBool(string json, string key)
        {
            string token = '"' + key + "\":";
            int idx = json.IndexOf(token, StringComparison.Ordinal);
            if (idx < 0) return false;
            return json.IndexOf("true", idx, StringComparison.OrdinalIgnoreCase) >= 0
                && json.IndexOf("true", idx, StringComparison.OrdinalIgnoreCase) < idx + token.Length + 8;
        }

        private static string ReadString(string json, string key)
        {
            string token = '"' + key + "\":\"";
            int start = json.IndexOf(token, StringComparison.Ordinal);
            if (start < 0) return null;
            start += token.Length;
            int end = json.IndexOf('"', start);
            return end < 0 ? null : json.Substring(start, end - start);
        }

        private static double[] ReadArray3(string json, string key)
        {
            string token = '"' + key + "\":";
            int idx = json.IndexOf(token, StringComparison.Ordinal);
            if (idx < 0) return null;
            int start = json.IndexOf('[', idx);
            int end = json.IndexOf(']', start);
            if (start < 0 || end < 0) return null;
            string body = json.Substring(start + 1, end - start - 1);
            string[] parts = body.Split(',');
            if (parts.Length < 3) return null;
            return new[]
            {
                double.Parse(parts[0], CultureInfo.InvariantCulture),
                double.Parse(parts[1], CultureInfo.InvariantCulture),
                double.Parse(parts[2], CultureInfo.InvariantCulture)
            };
        }

        private static bool TryReadDouble(string json, string key, out double value)
        {
            string token = '"' + key + "\":";
            int idx = json.IndexOf(token, StringComparison.Ordinal);
            if (idx < 0)
            {
                value = 0;
                return false;
            }

            int start = idx + token.Length;
            int end = start;
            while (end < json.Length && "0123456789.-eE+".IndexOf(json[end]) >= 0) end++;
            return double.TryParse(json.Substring(start, end - start), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
        }
    }
}
