using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

namespace holetest.Core
{
    /// <summary>
    /// 将测量 CSV/TXT 转为 MATLAB 算法所需的 N×4 矩阵 [X, Y, Z, MeasuredValue]。
    /// </summary>
    public static class LineFitCsvLoader
    {
        public static double[,] LoadScanData(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("文件路径不能为空");
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException("找不到数据文件", filePath);
            }

            string extension = Path.GetExtension(filePath).ToLowerInvariant();
            return extension == ".csv"
                ? LoadFromCsv(filePath)
                : LoadFromText(filePath);
        }

        private static double[,] LoadFromCsv(string filePath)
        {
            List<double[]> rows = new List<double[]>();
            bool headerSkipped = false;

            foreach (string rawLine in File.ReadLines(filePath))
            {
                string line = rawLine.Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                string[] parts = line.Split(',');
                if (!headerSkipped)
                {
                    headerSkipped = true;
                    if (parts.Length >= 5 && !IsNumeric(parts[0]))
                    {
                        continue;
                    }
                }

                if (parts.Length < 5)
                {
                    throw new InvalidDataException("CSV 列数不足，需要至少 Index,X,Y,Z,MeasuredValueMm");
                }

                rows.Add(new[]
                {
                    ParseDouble(parts[1]),
                    ParseDouble(parts[2]),
                    ParseDouble(parts[3]),
                    ParseDouble(parts[4])
                });
            }

            return ToMatrix(rows);
        }

        private static double[,] LoadFromText(string filePath)
        {
            List<double[]> rows = new List<double[]>();

            foreach (string rawLine in File.ReadLines(filePath))
            {
                string line = rawLine.Trim();
                if (line.Length == 0)
                {
                    continue;
                }

                string[] parts = line.Split(new[] { '\t', ' ', ',' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length < 4)
                {
                    throw new InvalidDataException("TXT 列数不足，需要 4 列: X Y Z MeasuredValue");
                }

                rows.Add(new[]
                {
                    ParseDouble(parts[0]),
                    ParseDouble(parts[1]),
                    ParseDouble(parts[2]),
                    ParseDouble(parts[3])
                });
            }

            return ToMatrix(rows);
        }

        private static double[,] ToMatrix(List<double[]> rows)
        {
            if (rows.Count == 0)
            {
                throw new InvalidDataException("文件中没有有效数据行");
            }

            double[,] matrix = new double[rows.Count, 4];
            for (int i = 0; i < rows.Count; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    matrix[i, j] = rows[i][j];
                }
            }

            return matrix;
        }

        private static bool IsNumeric(string value)
        {
            return double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out _)
                || double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out _);
        }

        private static double ParseDouble(string value)
        {
            if (double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
            {
                return result;
            }

            if (double.TryParse(value, NumberStyles.Float, CultureInfo.CurrentCulture, out result))
            {
                return result;
            }

            throw new FormatException("无法解析数值: " + value);
        }
    }
}
