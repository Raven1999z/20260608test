using System;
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

        private void InitializeFittingTab()
        {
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
                "偏差: X={0:F6}, Y={1:F6}, Z={2:F6}",
                result.XDeviation, result.YDeviation, result.ZDeviation));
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
