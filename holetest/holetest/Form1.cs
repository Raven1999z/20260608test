using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using holetest.Core;
using holetest.Core.Models;
using holetest.Devices.Acs;
using holetest.Devices.Keyence;

namespace holetest
{
    /// <summary>
    /// 主窗体：UI 交互 + 线程管理。
    /// 线程分工：
    ///   - UI 线程：按钮事件、BeginInvoke 刷新界面
    ///   - StatusMonitorThread：200ms 轮询 ACS 位置 + 基恩士读数（扫描时跳过基恩士）
    ///   - MeasurementScanThread：在 MeasurementSystemController 内执行扫描
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly MeasurementSystemController _system;
        private readonly List<MeasurementPoint> _results = new List<MeasurementPoint>();

        private Thread _monitorThread;
        private volatile bool _monitorRunning;
        // 防止编码孔/物点互斥勾选时事件递归触发
        private bool _updatingScanDataType;

        public Form1()
        {
            InitializeComponent();
            SetupResultsGrid();
            _system = new MeasurementSystemController();
            BindSystemEvents();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _system.Initialize();
            UpdateConnectionButtons();
            ResetKeyenceDisplay();
            InitializeFittingTab();
            AppendLog("测量系统已启动");
        }

        private void SetupResultsGrid()
        {
            dgvResults.Columns.Add("Index", "序号");
            dgvResults.Columns.Add("X", "X");
            dgvResults.Columns.Add("Y", "Y");
            dgvResults.Columns.Add("Z", "Z");
            dgvResults.Columns.Add("Value", "测量值(mm)");
            dgvResults.Columns.Add("DataType", "类型");
            dgvResults.Columns.Add("Valid", "有效性");
            dgvResults.Columns.Add("Time", "时间");
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            StopMonitorThread();
            _system.Dispose();
        }

        /// <summary>核心层事件回调均在 UI 线程执行（BeginInvoke）。</summary>
        private void BindSystemEvents()
        {
            _system.StateChanged += state => BeginInvoke(new Action(() => OnStateChanged(state)));
            _system.StatusMessageChanged += message => BeginInvoke(new Action(() => lblStatus.Text = message));
            _system.PointMeasured += point => BeginInvoke(new Action(() => OnPointMeasured(point)));
            _system.ScanCompleted += points => BeginInvoke(new Action(() => OnScanCompleted(points)));
            _system.ErrorOccurred += message => BeginInvoke(new Action(() => AppendLog("错误: " + message)));
            _system.PositionUpdated += position => BeginInvoke(new Action(() => OnPositionUpdated(position)));
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                ApplyConfigFromUi();
                _system.ConnectAll();
                StartMonitorThread();
                AppendLog("设备连接成功");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "连接失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                AppendLog("连接失败: " + ex.Message);
            }

            UpdateConnectionButtons();
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            StopMonitorThread();
            _system.DisconnectAll();
            ResetKeyenceDisplay();
            UpdateConnectionButtons();
            AppendLog("设备已断开");
        }

        private void btnMoveX_Click(object sender, EventArgs e)
        {
            MoveSingleAxis(AcsMotionController.AxisX, txtMoveX, "X");
        }

        private void btnMoveY_Click(object sender, EventArgs e)
        {
            MoveSingleAxis(AcsMotionController.AxisY, txtMoveY, "Y");
        }

        private void btnMoveZ_Click(object sender, EventArgs e)
        {
            MoveSingleAxis(AcsMotionController.AxisZ, txtMoveZ, "Z");
        }

        /// <summary>手动位移：仅移动目标值对应单轴，当前位置列只读显示反馈值。</summary>
        private void MoveSingleAxis(int axisIndex, TextBox targetTextBox, string axisName)
        {
            try
            {
                double target = double.Parse(targetTextBox.Text, CultureInfo.InvariantCulture);
                ApplyConfigFromUi();
                _system.MoveAxisTo(axisIndex, target);
                AppendLog($"{axisName} 轴已移动到 {target:F3}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, $"{axisName} 轴移动失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSetPositionZero_Click(object sender, EventArgs e)
        {
            try
            {
                _system.ZeroCurrentPosition();
                OnPositionUpdated(new AxisPosition { X = 0, Y = 0, Z = 0 });
                AppendLog("XYZ 当前位置已置零");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "置零失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnMeasureOnce_Click(object sender, EventArgs e)
        {
            try
            {
                MeasurementPoint point = _system.MeasureAtCurrentPosition();
                _results.Add(point);
                OnPointMeasured(point);
                AppendLog(point.IsValid
                    ? $"单点测量: {point.MeasuredValueMm:F6} mm"
                    : $"单点测量无效: {point.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "测量失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnStartScan_Click(object sender, EventArgs e)
        {
            try
            {
                ScanParameters parameters = ReadScanParameters();
                parameters.DataType = GetSelectedScanDataType();
                _results.Clear();
                dgvResults.Rows.Clear();
                _system.StartScan(parameters);
                UpdateScanButtons(true);
                AppendLog($"开始区域扫描 [{parameters.DataType}]");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "启动扫描失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 编码孔/物点二选一，标记本次扫描数据类型，并影响导出文件名前缀(coding/obj)
        private void chkEncodingHole_CheckedChanged(object sender, EventArgs e)
        {
            if (_updatingScanDataType)
                return;

            if (chkEncodingHole.Checked)
            {
                _updatingScanDataType = true;
                chkObjectPoint.Checked = false;
                _updatingScanDataType = false;
            }
            else if (!chkObjectPoint.Checked)
            {
                _updatingScanDataType = true;
                chkEncodingHole.Checked = true;
                _updatingScanDataType = false;
            }
        }

        private void chkObjectPoint_CheckedChanged(object sender, EventArgs e)
        {
            if (_updatingScanDataType)
                return;

            if (chkObjectPoint.Checked)
            {
                _updatingScanDataType = true;
                chkEncodingHole.Checked = false;
                _updatingScanDataType = false;
            }
            else if (!chkEncodingHole.Checked)
            {
                _updatingScanDataType = true;
                chkObjectPoint.Checked = true;
                _updatingScanDataType = false;
            }
        }

        private string GetSelectedScanDataType()
        {
            if (chkEncodingHole.Checked)
                return "编码孔";

            if (chkObjectPoint.Checked)
                return "物点";

            throw new InvalidOperationException("请选择扫描类型：编码孔或物点");
        }

        /// <summary>导出默认文件名前缀：物点→obj，编码孔→coding。</summary>
        private string GetExportFilePrefix()
        {
            string dataType = null;
            foreach (MeasurementPoint point in _results)
            {
                if (!string.IsNullOrEmpty(point.DataType))
                {
                    dataType = point.DataType;
                    break;
                }
            }

            if (string.IsNullOrEmpty(dataType))
                dataType = GetSelectedScanDataType();

            return MapDataTypeToFilePrefix(dataType);
        }

        private static string MapDataTypeToFilePrefix(string dataType)
        {
            if (dataType == "物点")
                return "obj";

            if (dataType == "编码孔")
                return "coding";

            return "data";
        }

        private void btnStopScan_Click(object sender, EventArgs e)
        {
            _system.StopScan();
            UpdateScanButtons(false);
            AppendLog("扫描停止");
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (_results.Count == 0)
            {
                MessageBox.Show("没有可导出的数据", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                string prefix = GetExportFilePrefix();
                dialog.Filter = "CSV 文件|*.csv";
                dialog.FileName = $"{prefix}_measurement_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                File.WriteAllText(dialog.FileName, BuildCsv(_results), Encoding.UTF8);
                RememberExportedCsv(dialog.FileName);
                AppendLog("数据已导出: " + dialog.FileName);
            }
        }

        /// <summary>将界面参数同步到 SystemConfig，连接/运动/测量前调用。</summary>
        private void ApplyConfigFromUi()
        {
            _system.Config.KeyenceUseUsb = chkKeyenceUsb.Checked;
            _system.Config.KeyenceIp = txtKeyenceIp.Text.Trim();
            _system.Config.KeyencePort = ushort.Parse(txtKeyencePort.Text.Trim());
            _system.Config.AcsUseSimulator = chkAcsSimulator.Checked;
            _system.Config.AcsIp = txtAcsIp.Text.Trim();
            _system.Config.AcsPort = int.Parse(txtAcsPort.Text.Trim());
            _system.Config.KeyenceOutChannel = (int)numOutChannel.Value;
            _system.Config.SettleDelayMs = (int)numSettleDelay.Value;
            _system.Config.MotionTimeoutMs = (int)numMotionTimeout.Value;
            lblKeyenceChannel.Text = $"OUT{numOutChannel.Value + 1}";
        }

        private ScanParameters ReadScanParameters()
        {
            return new ScanParameters
            {
                StartX = double.Parse(txtStartX.Text, CultureInfo.InvariantCulture),
                EndX = double.Parse(txtEndX.Text, CultureInfo.InvariantCulture),
                StepX = double.Parse(txtStepX.Text, CultureInfo.InvariantCulture),
                StartY = double.Parse(txtStartY.Text, CultureInfo.InvariantCulture),
                EndY = double.Parse(txtEndY.Text, CultureInfo.InvariantCulture),
                StepY = double.Parse(txtStepY.Text, CultureInfo.InvariantCulture),
                StartZ = double.Parse(txtStartZ.Text, CultureInfo.InvariantCulture),
                EndZ = double.Parse(txtEndZ.Text, CultureInfo.InvariantCulture),
                StepZ = double.Parse(txtStepZ.Text, CultureInfo.InvariantCulture)
            };
        }

        /// <summary>连接成功后启动，断开时停止。周期 200ms。</summary>
        private void StartMonitorThread()
        {
            if (_monitorRunning)
                return;

            _monitorRunning = true;
            _monitorThread = new Thread(MonitorLoop)
            {
                IsBackground = true,
                Name = "StatusMonitorThread"
            };
            _monitorThread.Start();
        }

        private void StopMonitorThread()
        {
            _monitorRunning = false;
            if (_monitorThread != null && _monitorThread.IsAlive)
                _monitorThread.Join(1000);
            _monitorThread = null;
        }

        /// <summary>
        /// 后台监控循环。注意：基恩士读数与扫描线程互斥，扫描时不在此读基恩士，
        /// 改由每个测点完成后通过 PointMeasured 事件更新右侧实时显示。
        /// </summary>
        private void MonitorLoop()
        {
            while (_monitorRunning)
            {
                try
                {
                    if (_system.IsAcsConnected)
                    {
                        AxisPosition position = _system.GetCurrentPosition();
                        BeginInvoke(new Action(() => OnPositionUpdated(position)));
                    }

                    // 扫描时由扫描线程独立读数，避免与界面刷新并发访问基恩士 API
                    if (_system.IsKeyenceConnected && _system.State != SystemState.Scanning)
                    {
                        ClMeasurementReading reading = _system.ReadCurrentMeasurement();
                        BeginInvoke(new Action(() => OnKeyenceReadingUpdated(reading)));
                    }
                }
                catch
                {
                    // 监控线程不中断主流程
                }

                Thread.Sleep(200);
            }
        }

        /// <summary>扫描期间用测点真值刷新右侧基恩士显示区（非 200ms 轮询值）。</summary>
        private void UpdateKeyenceDisplayFromScanPoint(MeasurementPoint point)
        {
            lblKeyenceMeasureValue.Text = point.IsValid
                ? point.MeasuredValueMm.ToString("F6", CultureInfo.InvariantCulture)
                : "---";
            lblKeyenceRaw.Text = "原始值: " + (point.IsValid ? point.RawValue.ToString() : "---");
            lblKeyenceValid.Text = point.IsValid ? "状态: 有效(扫描)" : "状态: " + point.Message;
            lblKeyenceValid.ForeColor = point.IsValid
                ? System.Drawing.Color.Green
                : System.Drawing.Color.DarkOrange;
            lblKeyenceMeasureValue.ForeColor = point.IsValid
                ? System.Drawing.Color.DarkBlue
                : System.Drawing.Color.Gray;
        }

        private void OnKeyenceReadingUpdated(ClMeasurementReading reading)
        {
            lblKeyenceChannel.Text = $"OUT{reading.OutChannel + 1}";
            lblKeyenceMeasureValue.Text = reading.IsValid
                ? reading.ValueMm.ToString("F6", CultureInfo.InvariantCulture)
                : "---";
            lblKeyenceRaw.Text = $"原始值: {reading.RawValue}";
            lblKeyenceValid.Text = "状态: " + GetValueInfoText(reading.ValueInfo);
            lblKeyenceValid.ForeColor = reading.IsValid
                ? System.Drawing.Color.Green
                : System.Drawing.Color.DarkOrange;
            lblKeyenceMeasureValue.ForeColor = reading.IsValid
                ? System.Drawing.Color.DarkBlue
                : System.Drawing.Color.Gray;
        }

        private void ResetKeyenceDisplay()
        {
            lblKeyenceChannel.Text = "OUT1";
            lblKeyenceMeasureValue.Text = "---";
            lblKeyenceRaw.Text = "原始值: ---";
            lblKeyenceValid.Text = "状态: 未连接";
            lblKeyenceValid.ForeColor = System.Drawing.SystemColors.ControlText;
            lblKeyenceMeasureValue.ForeColor = System.Drawing.Color.Gray;
        }

        private static string GetValueInfoText(CL3IF_VALUE_INFO valueInfo)
        {
            switch (valueInfo)
            {
                case CL3IF_VALUE_INFO.CL3IF_VALUE_INFO_VALID:
                    return "有效";
                case CL3IF_VALUE_INFO.CL3IF_VALUE_INFO_JUDGMENTSTANDBY:
                    return "判定待机";
                case CL3IF_VALUE_INFO.CL3IF_VALUE_INFO_INVALID:
                    return "无效";
                case CL3IF_VALUE_INFO.CL3IF_VALUE_INFO_OVERDISPRANGE_P:
                    return "超出正量程";
                case CL3IF_VALUE_INFO.CL3IF_VALUE_INFO_OVERDISPRANGE_N:
                    return "超出负量程";
                default:
                    return valueInfo.ToString();
            }
        }

        private void OnStateChanged(SystemState state)
        {
            lblState.Text = "状态: " + state;
            UpdateConnectionButtons();
            UpdateScanButtons(state == SystemState.Scanning);
        }

        private void OnPositionUpdated(AxisPosition position)
        {
            lblPosition.Text = $"位置 X:{position.X:F3}  Y:{position.Y:F3}  Z:{position.Z:F3}";
            // 只更新「当前位置」列，不覆盖用户填写的「目标值」
            txtCurrentX.Text = position.X.ToString("F3", CultureInfo.InvariantCulture);
            txtCurrentY.Text = position.Y.ToString("F3", CultureInfo.InvariantCulture);
            txtCurrentZ.Text = position.Z.ToString("F3", CultureInfo.InvariantCulture);
        }

        private void OnPointMeasured(MeasurementPoint point)
        {
            if (point.Index >= 0 && point.Index >= _results.Count)
                _results.Add(point);

            if (!string.IsNullOrEmpty(point.DataType))
                UpdateKeyenceDisplayFromScanPoint(point);

            dgvResults.Rows.Add(
                point.Index,
                point.X.ToString("F3"),
                point.Y.ToString("F3"),
                point.Z.ToString("F3"),
                point.MeasuredValueMm.ToString("F6"),
                point.DataType ?? "",
                point.IsValid ? "有效" : "无效",
                point.Timestamp.ToString("HH:mm:ss"));
        }

        private void OnScanCompleted(IReadOnlyList<MeasurementPoint> points)
        {
            AppendLog($"扫描完成，共 {points.Count} 个点");
            UpdateScanButtons(false);
        }

        private void UpdateConnectionButtons()
        {
            bool connected = _system.IsKeyenceConnected && _system.IsAcsConnected;
            btnConnect.Enabled = !connected;
            btnDisconnect.Enabled = connected;
            bool acsConnected = _system.IsAcsConnected;
            btnMeasureOnce.Enabled = connected;
            btnMoveX.Enabled = acsConnected;
            btnMoveY.Enabled = acsConnected;
            btnMoveZ.Enabled = acsConnected;
            btnSetPositionZero.Enabled = acsConnected;
            btnStartScan.Enabled = connected && _system.State != SystemState.Scanning;
        }

        private void UpdateScanButtons(bool scanning)
        {
            btnStartScan.Enabled = !scanning && _system.IsAcsConnected && _system.IsKeyenceConnected;
            btnStopScan.Enabled = scanning;
            chkEncodingHole.Enabled = !scanning;
            chkObjectPoint.Enabled = !scanning;
        }

        private void AppendLog(string message)
        {
            lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {message}");
            lstLog.TopIndex = lstLog.Items.Count - 1;
        }

        private static string BuildCsv(IEnumerable<MeasurementPoint> points)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Index,X,Y,Z,MeasuredValueMm,DataType,IsValid,Timestamp,Message");
            foreach (MeasurementPoint point in points)
            {
                sb.Append(point.Index).Append(',')
                    .Append(point.X).Append(',')
                    .Append(point.Y).Append(',')
                    .Append(point.Z).Append(',')
                    .Append(point.MeasuredValueMm).Append(',')
                    .Append(point.DataType).Append(',')
                    .Append(point.IsValid).Append(',')
                    .Append(point.Timestamp.ToString("O")).Append(',')
                    .Append(point.Message)
                    .AppendLine();
            }

            return sb.ToString();
        }
    }
}
