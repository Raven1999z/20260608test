using System;
using System.Drawing;
using System.Globalization;
using System.Threading;
using System.Windows.Forms;
using holetest.Core;
using holetest.Core.Models;

namespace holetest
{
    public partial class Form1
    {
        private readonly LineFitMatlabService _lineFitService = new LineFitMatlabService();
        private double[] _objectCenterPoint;
        private double[] _holeCenterPoint;
        private string _lastExportedCsvPath;

        private GroupBox grpTrueHoleOffset;
        private NumericUpDown numTrueHoleOffsetX;
        private NumericUpDown numTrueHoleOffsetY;
        private NumericUpDown numTrueHoleOffsetZ;
        private NumericUpDown numTrueHoleRotZ;
        private NumericUpDown numTrueHoleRotX;
        private Button btnCalcDeviationTrueOffset;
        private Label lblFitTrueHoleCenterValue;
        private Label lblFitXDevTrueValue;
        private Label lblFitYDevTrueValue;
        private Label lblFitZDevTrueValue;

        private void InitializeFittingTab()
        {
            InitializeTrueHoleOffsetUi();

            if (cmbCenterAlgorithm.Items.Count > 0)
            {
                cmbCenterAlgorithm.SelectedIndex = 0;
            }

            ApplyAlgorithmDefaults();
            if (_lineFitService.IsAvailable)
            {
                lblFitBridgeStatus.Text = "MATLAB桥接：已就绪";
                AppendFitLog("拟合模块已就绪");
            }
            else
            {
                lblFitBridgeStatus.Text = "MATLAB桥接：未找到 LineFitBridge.exe，请重新生成整个解决方案";
                AppendFitLog("拟合模块不可用：请先在 VS 中生成 LineFitBridge(x64)，再生成 holetest(x86)");
            }
        }

        private void cmbCenterAlgorithm_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyAlgorithmDefaults();
        }

        private void ApplyAlgorithmDefaults()
        {
            LineFitConfig config = GetDefaultConfigForSelectedAlgorithm();
            numFitZFilterMin.Value = ClampDecimal(config.ZFilterMin, numFitZFilterMin);
            numFitXSplit.Value = ClampDecimal(config.XSplitThreshold, numFitXSplit);
            numFitRoundDigits.Value = config.RoundDigits;
            numFitNPointsLeft.Value = config.NPointsLeft;
            numFitNPointsRight.Value = config.NPointsRight;
            numFitDeviationThreshold.Value = ClampDecimal(config.DeviationThreshold, numFitDeviationThreshold);
            numFitExtendStartK.Value = ClampDecimal(config.ExtendStartK, numFitExtendStartK);
            numFitYTolerance.Value = ClampDecimal(config.YTolerance, numFitYTolerance);
            numFitKStep.Value = ClampDecimal(config.KStep, numFitKStep);
            chkFitUseHalfData.Checked = config.UseHalfData;
            chkFitShowFigure.Checked = config.ShowFigure;
        }

        private LineFitConfig GetDefaultConfigForSelectedAlgorithm()
        {
            switch (GetSelectedCenterAlgorithm())
            {
                case CenterFitAlgorithm.Bian:
                    return LineFitConfig.ForBian();
                case CenterFitAlgorithm.BianThreshold:
                    return LineFitConfig.ForBianThreshold();
                default:
                    return LineFitConfig.ForMaxmin();
            }
        }

        private CenterFitAlgorithm GetSelectedCenterAlgorithm()
        {
            switch (cmbCenterAlgorithm.SelectedIndex)
            {
                case 1: return CenterFitAlgorithm.Bian;
                case 2: return CenterFitAlgorithm.BianThreshold;
                default: return CenterFitAlgorithm.Maxmin;
            }
        }

        private LineFitConfig BuildLineFitConfigFromUi()
        {
            LineFitConfig config = GetDefaultConfigForSelectedAlgorithm();
            config.ZFilterMin = (double)numFitZFilterMin.Value;
            config.XSplitThreshold = (double)numFitXSplit.Value;
            config.RoundDigits = (int)numFitRoundDigits.Value;
            config.NPointsLeft = (int)numFitNPointsLeft.Value;
            config.NPointsRight = (int)numFitNPointsRight.Value;
            config.DeviationThreshold = (double)numFitDeviationThreshold.Value;
            config.ExtendStartK = (double)numFitExtendStartK.Value;
            config.YTolerance = (double)numFitYTolerance.Value;
            config.KStep = (double)numFitKStep.Value;
            config.UseHalfData = chkFitUseHalfData.Checked;
            config.ShowFigure = chkFitShowFigure.Checked;
            return config;
        }

        private void btnBrowseObjectData_Click(object sender, EventArgs e)
        {
            BrowseFitDataFile(txtFitObjectDataPath);
        }

        private void btnBrowseHoleData_Click(object sender, EventArgs e)
        {
            BrowseFitDataFile(txtFitHoleDataPath);
        }

        private void BrowseFitDataFile(TextBox target)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "数据文件|*.csv;*.txt|CSV 文件|*.csv|文本文件|*.txt|所有文件|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    target.Text = dialog.FileName;
                }
            }
        }

        private void btnCalcObjectCenter_Click(object sender, EventArgs e)
        {
            RunCenterFit(txtFitObjectDataPath.Text, true);
        }

        private void btnCalcHoleCenter_Click(object sender, EventArgs e)
        {
            RunCenterFit(txtFitHoleDataPath.Text, false);
        }

        private void InitializeTrueHoleOffsetUi()
        {
            LineFitConfig defaults = LineFitConfig.ForDeviationTrueOffset();

            grpTrueHoleOffset = new GroupBox
            {
                Text = "真孔偏置 Δ_design（相对可测沟槽）",
                Location = new Point(12, 316),
                Size = new Size(850, 58)
            };

            AddTrueHoleOffsetField(grpTrueHoleOffset, "ΔX", 12, 24, out numTrueHoleOffsetX, defaults.TrueHoleOffsetX, 5, -100, 100);
            AddTrueHoleOffsetField(grpTrueHoleOffset, "ΔY", 178, 24, out numTrueHoleOffsetY, defaults.TrueHoleOffsetY, 5, -1000, 1000);
            AddTrueHoleOffsetField(grpTrueHoleOffset, "ΔZ", 344, 24, out numTrueHoleOffsetZ, defaults.TrueHoleOffsetZ, 5, -100, 100);
            AddTrueHoleOffsetField(grpTrueHoleOffset, "绕Z(°)", 510, 24, out numTrueHoleRotZ, defaults.TrueHoleRotZDeg, 3, -180, 180);
            AddTrueHoleOffsetField(grpTrueHoleOffset, "绕X(°)", 676, 24, out numTrueHoleRotX, defaults.TrueHoleRotXDeg, 3, -180, 180);

            tabPageFitting.Controls.Add(grpTrueHoleOffset);
            grpTrueHoleOffset.BringToFront();

            btnCalcDeviationTrueOffset = new Button
            {
                Text = "计算偏差（真孔偏置）",
                Location = new Point(540, 22),
                Size = new Size(180, 25)
            };
            btnCalcDeviationTrueOffset.Click += btnCalcDeviationTrueOffset_Click;
            grpFitActions.Controls.Add(btnCalcDeviationTrueOffset);

            grpFitActions.Location = new Point(12, 380);
            grpFitResult.Location = new Point(12, 444);
            grpFitResult.Size = new Size(850, 132);

            lblFitXDev.Text = "沟槽X偏差：";
            lblFitYDev.Text = "沟槽Y偏差：";
            lblFitZDev.Text = "沟槽Z偏差：";

            Label lblTrueCenter = new Label
            {
                AutoSize = true,
                Location = new Point(430, 52),
                Text = "真孔中心(推算)："
            };
            lblFitTrueHoleCenterValue = new Label
            {
                AutoSize = true,
                Location = new Point(530, 52),
                Text = "--"
            };

            Label lblXDevTrue = new Label { AutoSize = true, Location = new Point(12, 104), Text = "真孔X偏差：" };
            Label lblYDevTrue = new Label { AutoSize = true, Location = new Point(280, 104), Text = "真孔Y偏差：" };
            Label lblZDevTrue = new Label { AutoSize = true, Location = new Point(550, 104), Text = "真孔Z偏差：" };
            lblFitXDevTrueValue = new Label { AutoSize = true, Location = new Point(95, 104), Text = "--" };
            lblFitYDevTrueValue = new Label { AutoSize = true, Location = new Point(363, 104), Text = "--" };
            lblFitZDevTrueValue = new Label { AutoSize = true, Location = new Point(633, 104), Text = "--" };

            grpFitResult.Controls.Add(lblTrueCenter);
            grpFitResult.Controls.Add(lblFitTrueHoleCenterValue);
            grpFitResult.Controls.Add(lblXDevTrue);
            grpFitResult.Controls.Add(lblYDevTrue);
            grpFitResult.Controls.Add(lblZDevTrue);
            grpFitResult.Controls.Add(lblFitXDevTrueValue);
            grpFitResult.Controls.Add(lblFitYDevTrueValue);
            grpFitResult.Controls.Add(lblFitZDevTrueValue);

            lblFitBridgeStatus.Location = new Point(12, 584);
            lstFitLog.Location = new Point(12, 604);
            lstFitLog.Size = new Size(850, 112);
        }

        private static void AddTrueHoleOffsetField(Control parent, string labelText, int x, int y,
            out NumericUpDown numeric, double defaultValue, int decimalPlaces, decimal min, decimal max)
        {
            Label label = new Label
            {
                AutoSize = true,
                Location = new Point(x, y + 4),
                Text = labelText
            };
            numeric = new NumericUpDown
            {
                DecimalPlaces = decimalPlaces,
                Location = new Point(x + 52, y),
                Size = new Size(90, 21),
                Minimum = min,
                Maximum = max,
                Value = ClampDecimal((double)defaultValue, min, max)
            };
            parent.Controls.Add(label);
            parent.Controls.Add(numeric);
        }

        private static decimal ClampDecimal(double value, decimal min, decimal max)
        {
            decimal decimalValue = (decimal)value;
            if (decimalValue < min) return min;
            if (decimalValue > max) return max;
            return decimalValue;
        }

        private void btnCalcDeviation_Click(object sender, EventArgs e)
        {
            if (_objectCenterPoint == null)
            {
                MessageBox.Show(this, "请先计算物点中心。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFitHoleDataPath.Text))
            {
                MessageBox.Show(this, "请选择编码孔数据文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string holeDataPath = txtFitHoleDataPath.Text;
            LineFitConfig uiConfig = BuildLineFitConfigFromUi();
            double[] targetPoint = _objectCenterPoint;

            Thread worker = new Thread(() =>
            {
                try
                {
                    double[,] data = LineFitCsvLoader.LoadScanData(holeDataPath);
                    LineFitConfig deviaConfig = LineFitConfig.ForDeviation();
                    deviaConfig.ZFilterMin = uiConfig.ZFilterMin;
                    deviaConfig.XSplitThreshold = uiConfig.XSplitThreshold;
                    deviaConfig.RoundDigits = uiConfig.RoundDigits;
                    deviaConfig.UseHalfData = uiConfig.UseHalfData;
                    deviaConfig.ShowFigure = uiConfig.ShowFigure;

                    LineFitResult result = _lineFitService.CalcDeviation(data, targetPoint, deviaConfig);
                    BeginInvoke(new Action(() => OnDeviationCalculated(result)));
                }
                catch (Exception ex)
                {
                    BeginInvoke(new Action(() =>
                    {
                        AppendFitLog("偏差计算失败: " + ex.Message);
                        MessageBox.Show(this, ex.Message, "偏差计算失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                }
            });
            worker.IsBackground = true;
            worker.Start();
            AppendFitLog("正在计算偏差，MATLAB 图窗将弹出，查看完毕后请关闭图窗以完成计算");
        }

        private void btnCalcDeviationTrueOffset_Click(object sender, EventArgs e)
        {
            if (_objectCenterPoint == null)
            {
                MessageBox.Show(this, "请先计算物点中心。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFitHoleDataPath.Text))
            {
                MessageBox.Show(this, "请选择编码孔（可测沟槽）数据文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string holeDataPath = txtFitHoleDataPath.Text;
            LineFitConfig uiConfig = BuildLineFitConfigFromUi();
            double[] targetPoint = _objectCenterPoint;

            Thread worker = new Thread(() =>
            {
                try
                {
                    double[,] data = LineFitCsvLoader.LoadScanData(holeDataPath);
                    LineFitConfig deviaConfig = BuildTrueOffsetDeviationConfig(uiConfig);

                    LineFitResult result = _lineFitService.CalcDeviationTrueOffset(data, targetPoint, deviaConfig);
                    BeginInvoke(new Action(() => OnTrueOffsetDeviationCalculated(result)));
                }
                catch (Exception ex)
                {
                    BeginInvoke(new Action(() =>
                    {
                        AppendFitLog("真孔偏置偏差计算失败: " + ex.Message);
                        MessageBox.Show(this, ex.Message, "真孔偏置偏差计算失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                }
            });
            worker.IsBackground = true;
            worker.Start();
            AppendFitLog("正在计算真孔偏置偏差，MATLAB 图窗将弹出，查看完毕后请关闭图窗以完成计算");
        }

        private LineFitConfig BuildTrueOffsetDeviationConfig(LineFitConfig uiConfig)
        {
            LineFitConfig deviaConfig = LineFitConfig.ForDeviationTrueOffset();
            deviaConfig.ZFilterMin = uiConfig.ZFilterMin;
            deviaConfig.XSplitThreshold = uiConfig.XSplitThreshold;
            deviaConfig.RoundDigits = uiConfig.RoundDigits;
            deviaConfig.UseHalfData = uiConfig.UseHalfData;
            deviaConfig.ShowFigure = uiConfig.ShowFigure;
            deviaConfig.TrueHoleOffsetX = (double)numTrueHoleOffsetX.Value;
            deviaConfig.TrueHoleOffsetY = (double)numTrueHoleOffsetY.Value;
            deviaConfig.TrueHoleOffsetZ = (double)numTrueHoleOffsetZ.Value;
            deviaConfig.TrueHoleRotZDeg = (double)numTrueHoleRotZ.Value;
            deviaConfig.TrueHoleRotXDeg = (double)numTrueHoleRotX.Value;
            return deviaConfig;
        }

        private void RunCenterFit(string filePath, bool isObjectPoint)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                MessageBox.Show(this, "请先选择数据文件。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string label = isObjectPoint ? "物点" : "编码孔";
            CenterFitAlgorithm algorithm = GetSelectedCenterAlgorithm();
            LineFitConfig config = BuildLineFitConfigFromUi();

            Thread worker = new Thread(() =>
            {
                try
                {
                    double[,] data = LineFitCsvLoader.LoadScanData(filePath);
                    LineFitResult result = _lineFitService.CalcCenter(data, algorithm, config);

                    BeginInvoke(new Action(() => OnCenterCalculated(result, isObjectPoint, label)));
                }
                catch (Exception ex)
                {
                    BeginInvoke(new Action(() =>
                    {
                        AppendFitLog(label + "中心计算失败: " + ex.Message);
                        MessageBox.Show(this, ex.Message, label + "中心计算失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }));
                }
            });
            worker.IsBackground = true;
            worker.Start();
            AppendFitLog("正在计算" + label + "中心，MATLAB 图窗将弹出，查看完毕后请关闭图窗以完成计算");
        }

        private void OnCenterCalculated(LineFitResult result, bool isObjectPoint, string label)
        {
            if (!result.Success)
            {
                AppendFitLog(label + "中心计算失败: " + result.Message);
                MessageBox.Show(this, result.Message ?? "未知错误", label + "中心计算失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string centerText = FormatPoint(result.CenterPoint);
            if (isObjectPoint)
            {
                _objectCenterPoint = result.CenterPoint;
                lblFitObjectCenterValue.Text = centerText;
            }
            else
            {
                _holeCenterPoint = result.CenterPoint;
                lblFitHoleCenterValue.Text = centerText;
            }

            AppendFitLog(label + "中心: " + centerText);
        }

        private void OnDeviationCalculated(LineFitResult result)
        {
            if (!result.Success)
            {
                AppendFitLog("偏差计算失败: " + result.Message);
                MessageBox.Show(this, result.Message ?? "未知错误", "偏差计算失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblFitXDevValue.Text = result.XDeviation?.ToString("F6", CultureInfo.InvariantCulture) ?? "--";
            lblFitYDevValue.Text = result.YDeviation?.ToString("F6", CultureInfo.InvariantCulture) ?? "--";
            lblFitZDevValue.Text = result.ZDeviation?.ToString("F6", CultureInfo.InvariantCulture) ?? "--";
            AppendFitLog(string.Format(CultureInfo.InvariantCulture,
                "沟槽偏差: X={0:F6}, Y={1:F6}, Z={2:F6}",
                result.XDeviation, result.YDeviation, result.ZDeviation));
        }

        private void OnTrueOffsetDeviationCalculated(LineFitResult result)
        {
            if (!result.Success)
            {
                AppendFitLog("真孔偏置偏差计算失败: " + result.Message);
                MessageBox.Show(this, result.Message ?? "未知错误", "真孔偏置偏差计算失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (result.TrueHoleCenter != null && result.TrueHoleCenter.Length >= 3)
            {
                lblFitTrueHoleCenterValue.Text = FormatPoint(result.TrueHoleCenter);
            }

            lblFitXDevTrueValue.Text = result.XDeviation?.ToString("F6", CultureInfo.InvariantCulture) ?? "--";
            lblFitYDevTrueValue.Text = result.YDeviation?.ToString("F6", CultureInfo.InvariantCulture) ?? "--";
            lblFitZDevTrueValue.Text = result.ZDeviation?.ToString("F6", CultureInfo.InvariantCulture) ?? "--";
            AppendFitLog(string.Format(CultureInfo.InvariantCulture,
                "真孔偏置偏差: X={0:F6}, Y={1:F6}, Z={2:F6} | Δ=({3:F3},{4:F3},{5:F3}) Rz={6:F3} Rx={7:F3}",
                result.XDeviation, result.YDeviation, result.ZDeviation,
                numTrueHoleOffsetX.Value, numTrueHoleOffsetY.Value, numTrueHoleOffsetZ.Value,
                numTrueHoleRotZ.Value, numTrueHoleRotX.Value));
        }

        private static string FormatPoint(double[] point)
        {
            if (point == null || point.Length < 3)
            {
                return "--";
            }

            return string.Format(CultureInfo.InvariantCulture, "({0:F4}, {1:F4}, {2:F4})", point[0], point[1], point[2]);
        }

        private void AppendFitLog(string message)
        {
            lstFitLog.Items.Add("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + message);
            lstFitLog.TopIndex = lstFitLog.Items.Count - 1;
        }

        private static decimal ClampDecimal(double value, NumericUpDown control)
        {
            decimal decimalValue = (decimal)value;
            if (decimalValue < control.Minimum) return control.Minimum;
            if (decimalValue > control.Maximum) return control.Maximum;
            return decimalValue;
        }

        private void RememberExportedCsv(string filePath)
        {
            _lastExportedCsvPath = filePath;
        }
    }
}
