namespace holetest
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabPageMeasurement = new System.Windows.Forms.TabPage();
            this.tabPageFitting = new System.Windows.Forms.TabPage();
            this.grpFitObjectData = new System.Windows.Forms.GroupBox();
            this.btnBrowseObjectData = new System.Windows.Forms.Button();
            this.txtFitObjectDataPath = new System.Windows.Forms.TextBox();
            this.lblFitObjectData = new System.Windows.Forms.Label();
            this.grpFitHoleData = new System.Windows.Forms.GroupBox();
            this.btnBrowseHoleData = new System.Windows.Forms.Button();
            this.txtFitHoleDataPath = new System.Windows.Forms.TextBox();
            this.lblFitHoleData = new System.Windows.Forms.Label();
            this.grpFitAlgorithm = new System.Windows.Forms.GroupBox();
            this.cmbCenterAlgorithm = new System.Windows.Forms.ComboBox();
            this.lblCenterAlgorithm = new System.Windows.Forms.Label();
            this.grpFitParams = new System.Windows.Forms.GroupBox();
            this.chkFitShowFigure = new System.Windows.Forms.CheckBox();
            this.chkFitUseHalfData = new System.Windows.Forms.CheckBox();
            this.numFitKStep = new System.Windows.Forms.NumericUpDown();
            this.lblFitKStep = new System.Windows.Forms.Label();
            this.numFitYTolerance = new System.Windows.Forms.NumericUpDown();
            this.lblFitYTolerance = new System.Windows.Forms.Label();
            this.numFitExtendStartK = new System.Windows.Forms.NumericUpDown();
            this.lblFitExtendStartK = new System.Windows.Forms.Label();
            this.numFitDeviationThreshold = new System.Windows.Forms.NumericUpDown();
            this.lblFitDeviationThreshold = new System.Windows.Forms.Label();
            this.numFitNPointsRight = new System.Windows.Forms.NumericUpDown();
            this.lblFitNPointsRight = new System.Windows.Forms.Label();
            this.numFitNPointsLeft = new System.Windows.Forms.NumericUpDown();
            this.lblFitNPointsLeft = new System.Windows.Forms.Label();
            this.numFitRoundDigits = new System.Windows.Forms.NumericUpDown();
            this.lblFitRoundDigits = new System.Windows.Forms.Label();
            this.numFitXSplit = new System.Windows.Forms.NumericUpDown();
            this.lblFitXSplit = new System.Windows.Forms.Label();
            this.numFitZFilterMin = new System.Windows.Forms.NumericUpDown();
            this.lblFitZFilterMin = new System.Windows.Forms.Label();
            this.grpFitActions = new System.Windows.Forms.GroupBox();
            this.btnCalcDeviation = new System.Windows.Forms.Button();
            this.btnCalcHoleCenter = new System.Windows.Forms.Button();
            this.btnCalcObjectCenter = new System.Windows.Forms.Button();
            this.grpFitResult = new System.Windows.Forms.GroupBox();
            this.lblFitZDevValue = new System.Windows.Forms.Label();
            this.lblFitYDevValue = new System.Windows.Forms.Label();
            this.lblFitXDevValue = new System.Windows.Forms.Label();
            this.lblFitHoleCenterValue = new System.Windows.Forms.Label();
            this.lblFitObjectCenterValue = new System.Windows.Forms.Label();
            this.lblFitZDev = new System.Windows.Forms.Label();
            this.lblFitYDev = new System.Windows.Forms.Label();
            this.lblFitXDev = new System.Windows.Forms.Label();
            this.lblFitHoleCenter = new System.Windows.Forms.Label();
            this.lblFitObjectCenter = new System.Windows.Forms.Label();
            this.lstFitLog = new System.Windows.Forms.ListBox();
            this.lblFitBridgeStatus = new System.Windows.Forms.Label();
            this.grpKeyence = new System.Windows.Forms.GroupBox();
            this.chkKeyenceUsb = new System.Windows.Forms.CheckBox();
            this.lblKeyencePort = new System.Windows.Forms.Label();
            this.txtKeyencePort = new System.Windows.Forms.TextBox();
            this.lblKeyenceIp = new System.Windows.Forms.Label();
            this.txtKeyenceIp = new System.Windows.Forms.TextBox();
            this.grpAcs = new System.Windows.Forms.GroupBox();
            this.chkAcsSimulator = new System.Windows.Forms.CheckBox();
            this.lblAcsPort = new System.Windows.Forms.Label();
            this.txtAcsPort = new System.Windows.Forms.TextBox();
            this.lblAcsIp = new System.Windows.Forms.Label();
            this.txtAcsIp = new System.Windows.Forms.TextBox();
            this.grpMove = new System.Windows.Forms.GroupBox();
            this.btnMoveZ = new System.Windows.Forms.Button();
            this.btnMoveY = new System.Windows.Forms.Button();
            this.btnMoveX = new System.Windows.Forms.Button();
            this.txtMoveZ = new System.Windows.Forms.TextBox();
            this.txtMoveY = new System.Windows.Forms.TextBox();
            this.txtMoveX = new System.Windows.Forms.TextBox();
            this.txtCurrentZ = new System.Windows.Forms.TextBox();
            this.txtCurrentY = new System.Windows.Forms.TextBox();
            this.txtCurrentX = new System.Windows.Forms.TextBox();
            this.lblMoveHdr = new System.Windows.Forms.Label();
            this.lblCurrentHdr = new System.Windows.Forms.Label();
            this.lblAxisMoveZ = new System.Windows.Forms.Label();
            this.lblAxisMoveY = new System.Windows.Forms.Label();
            this.lblAxisMoveX = new System.Windows.Forms.Label();
            this.btnSetPositionZero = new System.Windows.Forms.Button();
            this.grpScan = new System.Windows.Forms.GroupBox();
            this.lblKeyenceValid = new System.Windows.Forms.Label();
            this.lblKeyenceRaw = new System.Windows.Forms.Label();
            this.lblKeyenceMeasureUnit = new System.Windows.Forms.Label();
            this.lblKeyenceMeasureValue = new System.Windows.Forms.Label();
            this.lblKeyenceChannel = new System.Windows.Forms.Label();
            this.lblKeyenceLiveTitle = new System.Windows.Forms.Label();
            this.pnlMeasureSep = new System.Windows.Forms.Panel();
            this.txtStepZ = new System.Windows.Forms.TextBox();
            this.txtEndZ = new System.Windows.Forms.TextBox();
            this.txtStartZ = new System.Windows.Forms.TextBox();
            this.lblAxisZ = new System.Windows.Forms.Label();
            this.txtStepY = new System.Windows.Forms.TextBox();
            this.txtEndY = new System.Windows.Forms.TextBox();
            this.txtStartY = new System.Windows.Forms.TextBox();
            this.lblAxisY = new System.Windows.Forms.Label();
            this.txtStepX = new System.Windows.Forms.TextBox();
            this.txtEndX = new System.Windows.Forms.TextBox();
            this.txtStartX = new System.Windows.Forms.TextBox();
            this.lblAxisX = new System.Windows.Forms.Label();
            this.lblHdrStep = new System.Windows.Forms.Label();
            this.lblHdrEnd = new System.Windows.Forms.Label();
            this.lblHdrStart = new System.Windows.Forms.Label();
            this.grpControl = new System.Windows.Forms.GroupBox();
            this.chkObjectPoint = new System.Windows.Forms.CheckBox();
            this.chkEncodingHole = new System.Windows.Forms.CheckBox();
            this.lblScanDataType = new System.Windows.Forms.Label();
            this.numMotionTimeout = new System.Windows.Forms.NumericUpDown();
            this.lblMotionTimeout = new System.Windows.Forms.Label();
            this.numSettleDelay = new System.Windows.Forms.NumericUpDown();
            this.lblSettleDelay = new System.Windows.Forms.Label();
            this.numOutChannel = new System.Windows.Forms.NumericUpDown();
            this.lblOutChannel = new System.Windows.Forms.Label();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnStopScan = new System.Windows.Forms.Button();
            this.btnStartScan = new System.Windows.Forms.Button();
            this.btnMeasureOnce = new System.Windows.Forms.Button();
            this.btnDisconnect = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.lblPosition = new System.Windows.Forms.Label();
            this.lblState = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.dgvResults = new System.Windows.Forms.DataGridView();
            this.lstLog = new System.Windows.Forms.ListBox();
            this.tabMain.SuspendLayout();
            this.tabPageMeasurement.SuspendLayout();
            this.tabPageFitting.SuspendLayout();
            this.grpFitObjectData.SuspendLayout();
            this.grpFitHoleData.SuspendLayout();
            this.grpFitAlgorithm.SuspendLayout();
            this.grpFitParams.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFitKStep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitYTolerance)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitExtendStartK)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitDeviationThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitNPointsRight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitNPointsLeft)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitRoundDigits)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitXSplit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitZFilterMin)).BeginInit();
            this.grpFitActions.SuspendLayout();
            this.grpFitResult.SuspendLayout();
            this.grpKeyence.SuspendLayout();
            this.grpAcs.SuspendLayout();
            this.grpMove.SuspendLayout();
            this.grpScan.SuspendLayout();
            this.grpControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMotionTimeout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSettleDelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOutChannel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).BeginInit();
            this.SuspendLayout();
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabPageMeasurement);
            this.tabMain.Controls.Add(this.tabPageFitting);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 0);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(884, 752);
            this.tabMain.TabIndex = 0;
            // 
            // tabPageMeasurement
            // 
            this.tabPageMeasurement.Controls.Add(this.lstLog);
            this.tabPageMeasurement.Controls.Add(this.dgvResults);
            this.tabPageMeasurement.Controls.Add(this.lblStatus);
            this.tabPageMeasurement.Controls.Add(this.lblState);
            this.tabPageMeasurement.Controls.Add(this.lblPosition);
            this.tabPageMeasurement.Controls.Add(this.grpControl);
            this.tabPageMeasurement.Controls.Add(this.grpScan);
            this.tabPageMeasurement.Controls.Add(this.grpMove);
            this.tabPageMeasurement.Controls.Add(this.grpAcs);
            this.tabPageMeasurement.Controls.Add(this.grpKeyence);
            this.tabPageMeasurement.Controls.Add(this.btnSetPositionZero);
            this.tabPageMeasurement.Location = new System.Drawing.Point(4, 22);
            this.tabPageMeasurement.Name = "tabPageMeasurement";
            this.tabPageMeasurement.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageMeasurement.Size = new System.Drawing.Size(876, 726);
            this.tabPageMeasurement.TabIndex = 0;
            this.tabPageMeasurement.Text = "数据测量";
            this.tabPageMeasurement.UseVisualStyleBackColor = true;
            // 
            // tabPageFitting
            // 
            this.tabPageFitting.Controls.Add(this.lstFitLog);
            this.tabPageFitting.Controls.Add(this.lblFitBridgeStatus);
            this.tabPageFitting.Controls.Add(this.grpFitResult);
            this.tabPageFitting.Controls.Add(this.grpFitActions);
            this.tabPageFitting.Controls.Add(this.grpFitParams);
            this.tabPageFitting.Controls.Add(this.grpFitAlgorithm);
            this.tabPageFitting.Controls.Add(this.grpFitHoleData);
            this.tabPageFitting.Controls.Add(this.grpFitObjectData);
            this.tabPageFitting.Location = new System.Drawing.Point(4, 22);
            this.tabPageFitting.Name = "tabPageFitting";
            this.tabPageFitting.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageFitting.Size = new System.Drawing.Size(876, 726);
            this.tabPageFitting.TabIndex = 1;
            this.tabPageFitting.Text = "数据拟合";
            this.tabPageFitting.UseVisualStyleBackColor = true;
            // 
            // grpKeyence
            // 
            this.grpKeyence.Controls.Add(this.chkKeyenceUsb);
            this.grpKeyence.Controls.Add(this.lblKeyencePort);
            this.grpKeyence.Controls.Add(this.txtKeyencePort);
            this.grpKeyence.Controls.Add(this.lblKeyenceIp);
            this.grpKeyence.Controls.Add(this.txtKeyenceIp);
            this.grpKeyence.Location = new System.Drawing.Point(12, 12);
            this.grpKeyence.Name = "grpKeyence";
            this.grpKeyence.Size = new System.Drawing.Size(250, 110);
            this.grpKeyence.TabIndex = 0;
            this.grpKeyence.TabStop = false;
            this.grpKeyence.Text = "基恩士位移计";
            // 
            // chkKeyenceUsb
            // 
            this.chkKeyenceUsb.AutoSize = true;
            this.chkKeyenceUsb.Location = new System.Drawing.Point(15, 78);
            this.chkKeyenceUsb.Name = "chkKeyenceUsb";
            this.chkKeyenceUsb.Size = new System.Drawing.Size(66, 16);
            this.chkKeyenceUsb.TabIndex = 4;
            this.chkKeyenceUsb.Text = "USB连接";
            this.chkKeyenceUsb.UseVisualStyleBackColor = true;
            // 
            // lblKeyencePort
            // 
            this.lblKeyencePort.AutoSize = true;
            this.lblKeyencePort.Location = new System.Drawing.Point(13, 52);
            this.lblKeyencePort.Name = "lblKeyencePort";
            this.lblKeyencePort.Size = new System.Drawing.Size(35, 12);
            this.lblKeyencePort.TabIndex = 3;
            this.lblKeyencePort.Text = "端口:";
            // 
            // txtKeyencePort
            // 
            this.txtKeyencePort.Location = new System.Drawing.Point(70, 49);
            this.txtKeyencePort.Name = "txtKeyencePort";
            this.txtKeyencePort.Size = new System.Drawing.Size(160, 21);
            this.txtKeyencePort.TabIndex = 2;
            this.txtKeyencePort.Text = "24691";
            // 
            // lblKeyenceIp
            // 
            this.lblKeyenceIp.AutoSize = true;
            this.lblKeyenceIp.Location = new System.Drawing.Point(13, 25);
            this.lblKeyenceIp.Name = "lblKeyenceIp";
            this.lblKeyenceIp.Size = new System.Drawing.Size(47, 12);
            this.lblKeyenceIp.TabIndex = 1;
            this.lblKeyenceIp.Text = "IP地址:";
            // 
            // txtKeyenceIp
            // 
            this.txtKeyenceIp.Location = new System.Drawing.Point(70, 22);
            this.txtKeyenceIp.Name = "txtKeyenceIp";
            this.txtKeyenceIp.Size = new System.Drawing.Size(160, 21);
            this.txtKeyenceIp.TabIndex = 0;
            this.txtKeyenceIp.Text = "192.168.0.10";
            // 
            // grpAcs
            // 
            this.grpAcs.Controls.Add(this.chkAcsSimulator);
            this.grpAcs.Controls.Add(this.lblAcsPort);
            this.grpAcs.Controls.Add(this.txtAcsPort);
            this.grpAcs.Controls.Add(this.lblAcsIp);
            this.grpAcs.Controls.Add(this.txtAcsIp);
            this.grpAcs.Location = new System.Drawing.Point(268, 12);
            this.grpAcs.Name = "grpAcs";
            this.grpAcs.Size = new System.Drawing.Size(250, 110);
            this.grpAcs.TabIndex = 1;
            this.grpAcs.TabStop = false;
            this.grpAcs.Text = "ACS 三轴驱动";
            // 
            // chkAcsSimulator
            // 
            this.chkAcsSimulator.AutoSize = true;
            this.chkAcsSimulator.Location = new System.Drawing.Point(15, 78);
            this.chkAcsSimulator.Name = "chkAcsSimulator";
            this.chkAcsSimulator.Size = new System.Drawing.Size(84, 16);
            this.chkAcsSimulator.TabIndex = 4;
            this.chkAcsSimulator.Text = "仿真器模式";
            this.chkAcsSimulator.UseVisualStyleBackColor = true;
            // 
            // lblAcsPort
            // 
            this.lblAcsPort.AutoSize = true;
            this.lblAcsPort.Location = new System.Drawing.Point(13, 52);
            this.lblAcsPort.Name = "lblAcsPort";
            this.lblAcsPort.Size = new System.Drawing.Size(35, 12);
            this.lblAcsPort.TabIndex = 3;
            this.lblAcsPort.Text = "端口:";
            // 
            // txtAcsPort
            // 
            this.txtAcsPort.Location = new System.Drawing.Point(70, 49);
            this.txtAcsPort.Name = "txtAcsPort";
            this.txtAcsPort.Size = new System.Drawing.Size(160, 21);
            this.txtAcsPort.TabIndex = 2;
            this.txtAcsPort.Text = "701";
            // 
            // lblAcsIp
            // 
            this.lblAcsIp.AutoSize = true;
            this.lblAcsIp.Location = new System.Drawing.Point(13, 25);
            this.lblAcsIp.Name = "lblAcsIp";
            this.lblAcsIp.Size = new System.Drawing.Size(47, 12);
            this.lblAcsIp.TabIndex = 1;
            this.lblAcsIp.Text = "IP地址:";
            // 
            // txtAcsIp
            // 
            this.txtAcsIp.Location = new System.Drawing.Point(70, 22);
            this.txtAcsIp.Name = "txtAcsIp";
            this.txtAcsIp.Size = new System.Drawing.Size(160, 21);
            this.txtAcsIp.TabIndex = 0;
            this.txtAcsIp.Text = "10.0.0.100";
            // 
            // grpMove
            // 
            this.grpMove.Controls.Add(this.btnMoveZ);
            this.grpMove.Controls.Add(this.btnMoveY);
            this.grpMove.Controls.Add(this.btnMoveX);
            this.grpMove.Controls.Add(this.txtMoveZ);
            this.grpMove.Controls.Add(this.txtMoveY);
            this.grpMove.Controls.Add(this.txtMoveX);
            this.grpMove.Controls.Add(this.txtCurrentZ);
            this.grpMove.Controls.Add(this.txtCurrentY);
            this.grpMove.Controls.Add(this.txtCurrentX);
            this.grpMove.Controls.Add(this.lblMoveHdr);
            this.grpMove.Controls.Add(this.lblCurrentHdr);
            this.grpMove.Controls.Add(this.lblAxisMoveZ);
            this.grpMove.Controls.Add(this.lblAxisMoveY);
            this.grpMove.Controls.Add(this.lblAxisMoveX);
            this.grpMove.Location = new System.Drawing.Point(524, 12);
            this.grpMove.Name = "grpMove";
            this.grpMove.Size = new System.Drawing.Size(348, 110);
            this.grpMove.TabIndex = 2;
            this.grpMove.TabStop = false;
            this.grpMove.Text = "手动位移 (mm)";
            // 
            // btnMoveZ
            // 
            this.btnMoveZ.Enabled = false;
            this.btnMoveZ.Location = new System.Drawing.Point(279, 82);
            this.btnMoveZ.Name = "btnMoveZ";
            this.btnMoveZ.Size = new System.Drawing.Size(50, 23);
            this.btnMoveZ.TabIndex = 14;
            this.btnMoveZ.Text = "移动";
            this.btnMoveZ.UseVisualStyleBackColor = true;
            this.btnMoveZ.Click += new System.EventHandler(this.btnMoveZ_Click);
            // 
            // btnMoveY
            // 
            this.btnMoveY.Enabled = false;
            this.btnMoveY.Location = new System.Drawing.Point(279, 57);
            this.btnMoveY.Name = "btnMoveY";
            this.btnMoveY.Size = new System.Drawing.Size(50, 23);
            this.btnMoveY.TabIndex = 13;
            this.btnMoveY.Text = "移动";
            this.btnMoveY.UseVisualStyleBackColor = true;
            this.btnMoveY.Click += new System.EventHandler(this.btnMoveY_Click);
            // 
            // btnMoveX
            // 
            this.btnMoveX.Enabled = false;
            this.btnMoveX.Location = new System.Drawing.Point(279, 32);
            this.btnMoveX.Name = "btnMoveX";
            this.btnMoveX.Size = new System.Drawing.Size(50, 23);
            this.btnMoveX.TabIndex = 12;
            this.btnMoveX.Text = "移动";
            this.btnMoveX.UseVisualStyleBackColor = true;
            this.btnMoveX.Click += new System.EventHandler(this.btnMoveX_Click);
            // 
            // txtMoveZ
            // 
            this.txtMoveZ.Location = new System.Drawing.Point(204, 83);
            this.txtMoveZ.Name = "txtMoveZ";
            this.txtMoveZ.Size = new System.Drawing.Size(65, 21);
            this.txtMoveZ.TabIndex = 11;
            this.txtMoveZ.Text = "0";
            // 
            // txtMoveY
            // 
            this.txtMoveY.Location = new System.Drawing.Point(204, 58);
            this.txtMoveY.Name = "txtMoveY";
            this.txtMoveY.Size = new System.Drawing.Size(65, 21);
            this.txtMoveY.TabIndex = 10;
            this.txtMoveY.Text = "0";
            // 
            // txtMoveX
            // 
            this.txtMoveX.Location = new System.Drawing.Point(204, 33);
            this.txtMoveX.Name = "txtMoveX";
            this.txtMoveX.Size = new System.Drawing.Size(65, 21);
            this.txtMoveX.TabIndex = 9;
            this.txtMoveX.Text = "0";
            // 
            // txtCurrentZ
            // 
            this.txtCurrentZ.Location = new System.Drawing.Point(104, 83);
            this.txtCurrentZ.Name = "txtCurrentZ";
            this.txtCurrentZ.ReadOnly = true;
            this.txtCurrentZ.Size = new System.Drawing.Size(65, 21);
            this.txtCurrentZ.TabIndex = 8;
            this.txtCurrentZ.Text = "0";
            // 
            // txtCurrentY
            // 
            this.txtCurrentY.Location = new System.Drawing.Point(104, 58);
            this.txtCurrentY.Name = "txtCurrentY";
            this.txtCurrentY.ReadOnly = true;
            this.txtCurrentY.Size = new System.Drawing.Size(65, 21);
            this.txtCurrentY.TabIndex = 7;
            this.txtCurrentY.Text = "0";
            // 
            // txtCurrentX
            // 
            this.txtCurrentX.Location = new System.Drawing.Point(104, 33);
            this.txtCurrentX.Name = "txtCurrentX";
            this.txtCurrentX.ReadOnly = true;
            this.txtCurrentX.Size = new System.Drawing.Size(65, 21);
            this.txtCurrentX.TabIndex = 6;
            this.txtCurrentX.Text = "0";
            // 
            // lblMoveHdr
            // 
            this.lblMoveHdr.AutoSize = true;
            this.lblMoveHdr.Location = new System.Drawing.Point(214, 14);
            this.lblMoveHdr.Name = "lblMoveHdr";
            this.lblMoveHdr.Size = new System.Drawing.Size(41, 12);
            this.lblMoveHdr.TabIndex = 5;
            this.lblMoveHdr.Text = "目标值";
            // 
            // lblCurrentHdr
            // 
            this.lblCurrentHdr.AutoSize = true;
            this.lblCurrentHdr.Location = new System.Drawing.Point(104, 14);
            this.lblCurrentHdr.Name = "lblCurrentHdr";
            this.lblCurrentHdr.Size = new System.Drawing.Size(53, 12);
            this.lblCurrentHdr.TabIndex = 4;
            this.lblCurrentHdr.Text = "当前位置";
            // 
            // lblAxisMoveZ
            // 
            this.lblAxisMoveZ.AutoSize = true;
            this.lblAxisMoveZ.Location = new System.Drawing.Point(15, 86);
            this.lblAxisMoveZ.Name = "lblAxisMoveZ";
            this.lblAxisMoveZ.Size = new System.Drawing.Size(23, 12);
            this.lblAxisMoveZ.TabIndex = 3;
            this.lblAxisMoveZ.Text = "Z轴";
            // 
            // lblAxisMoveY
            // 
            this.lblAxisMoveY.AutoSize = true;
            this.lblAxisMoveY.Location = new System.Drawing.Point(15, 61);
            this.lblAxisMoveY.Name = "lblAxisMoveY";
            this.lblAxisMoveY.Size = new System.Drawing.Size(23, 12);
            this.lblAxisMoveY.TabIndex = 2;
            this.lblAxisMoveY.Text = "Y轴";
            // 
            // lblAxisMoveX
            // 
            this.lblAxisMoveX.AutoSize = true;
            this.lblAxisMoveX.Location = new System.Drawing.Point(15, 36);
            this.lblAxisMoveX.Name = "lblAxisMoveX";
            this.lblAxisMoveX.Size = new System.Drawing.Size(23, 12);
            this.lblAxisMoveX.TabIndex = 1;
            this.lblAxisMoveX.Text = "X轴";
            // 
            // btnSetPositionZero
            // 
            this.btnSetPositionZero.Enabled = false;
            this.btnSetPositionZero.Location = new System.Drawing.Point(220, 336);
            this.btnSetPositionZero.Name = "btnSetPositionZero";
            this.btnSetPositionZero.Size = new System.Drawing.Size(110, 25);
            this.btnSetPositionZero.TabIndex = 0;
            this.btnSetPositionZero.Text = "当前位置置0";
            this.btnSetPositionZero.UseVisualStyleBackColor = true;
            this.btnSetPositionZero.Click += new System.EventHandler(this.btnSetPositionZero_Click);
            // 
            // grpScan
            // 
            this.grpScan.Controls.Add(this.lblKeyenceValid);
            this.grpScan.Controls.Add(this.lblKeyenceRaw);
            this.grpScan.Controls.Add(this.lblKeyenceMeasureUnit);
            this.grpScan.Controls.Add(this.lblKeyenceMeasureValue);
            this.grpScan.Controls.Add(this.lblKeyenceChannel);
            this.grpScan.Controls.Add(this.lblKeyenceLiveTitle);
            this.grpScan.Controls.Add(this.pnlMeasureSep);
            this.grpScan.Controls.Add(this.txtStepZ);
            this.grpScan.Controls.Add(this.txtEndZ);
            this.grpScan.Controls.Add(this.txtStartZ);
            this.grpScan.Controls.Add(this.lblAxisZ);
            this.grpScan.Controls.Add(this.txtStepY);
            this.grpScan.Controls.Add(this.txtEndY);
            this.grpScan.Controls.Add(this.txtStartY);
            this.grpScan.Controls.Add(this.lblAxisY);
            this.grpScan.Controls.Add(this.txtStepX);
            this.grpScan.Controls.Add(this.txtEndX);
            this.grpScan.Controls.Add(this.txtStartX);
            this.grpScan.Controls.Add(this.lblAxisX);
            this.grpScan.Controls.Add(this.lblHdrStep);
            this.grpScan.Controls.Add(this.lblHdrEnd);
            this.grpScan.Controls.Add(this.lblHdrStart);
            this.grpScan.Location = new System.Drawing.Point(12, 128);
            this.grpScan.Name = "grpScan";
            this.grpScan.Size = new System.Drawing.Size(860, 105);
            this.grpScan.TabIndex = 3;
            this.grpScan.TabStop = false;
            this.grpScan.Text = "三轴扫描参数";
            // 
            // lblKeyenceValid
            // 
            this.lblKeyenceValid.AutoSize = true;
            this.lblKeyenceValid.Location = new System.Drawing.Point(620, 75);
            this.lblKeyenceValid.Name = "lblKeyenceValid";
            this.lblKeyenceValid.Size = new System.Drawing.Size(59, 12);
            this.lblKeyenceValid.TabIndex = 21;
            this.lblKeyenceValid.Text = "状态: ---";
            // 
            // lblKeyenceRaw
            // 
            this.lblKeyenceRaw.AutoSize = true;
            this.lblKeyenceRaw.Location = new System.Drawing.Point(440, 75);
            this.lblKeyenceRaw.Name = "lblKeyenceRaw";
            this.lblKeyenceRaw.Size = new System.Drawing.Size(71, 12);
            this.lblKeyenceRaw.TabIndex = 20;
            this.lblKeyenceRaw.Text = "原始值: ---";
            // 
            // lblKeyenceMeasureUnit
            // 
            this.lblKeyenceMeasureUnit.AutoSize = true;
            this.lblKeyenceMeasureUnit.Location = new System.Drawing.Point(590, 48);
            this.lblKeyenceMeasureUnit.Name = "lblKeyenceMeasureUnit";
            this.lblKeyenceMeasureUnit.Size = new System.Drawing.Size(17, 12);
            this.lblKeyenceMeasureUnit.TabIndex = 19;
            this.lblKeyenceMeasureUnit.Text = "mm";
            // 
            // lblKeyenceMeasureValue
            // 
            this.lblKeyenceMeasureValue.AutoSize = true;
            this.lblKeyenceMeasureValue.Font = new System.Drawing.Font("Consolas", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKeyenceMeasureValue.Location = new System.Drawing.Point(440, 40);
            this.lblKeyenceMeasureValue.Name = "lblKeyenceMeasureValue";
            this.lblKeyenceMeasureValue.Size = new System.Drawing.Size(46, 24);
            this.lblKeyenceMeasureValue.TabIndex = 18;
            this.lblKeyenceMeasureValue.Text = "---";
            // 
            // lblKeyenceChannel
            // 
            this.lblKeyenceChannel.AutoSize = true;
            this.lblKeyenceChannel.Location = new System.Drawing.Point(750, 22);
            this.lblKeyenceChannel.Name = "lblKeyenceChannel";
            this.lblKeyenceChannel.Size = new System.Drawing.Size(29, 12);
            this.lblKeyenceChannel.TabIndex = 17;
            this.lblKeyenceChannel.Text = "OUT1";
            // 
            // lblKeyenceLiveTitle
            // 
            this.lblKeyenceLiveTitle.AutoSize = true;
            this.lblKeyenceLiveTitle.Font = new System.Drawing.Font("宋体", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblKeyenceLiveTitle.Location = new System.Drawing.Point(440, 22);
            this.lblKeyenceLiveTitle.Name = "lblKeyenceLiveTitle";
            this.lblKeyenceLiveTitle.Size = new System.Drawing.Size(96, 12);
            this.lblKeyenceLiveTitle.TabIndex = 16;
            this.lblKeyenceLiveTitle.Text = "基恩士实时测量";
            // 
            // pnlMeasureSep
            // 
            this.pnlMeasureSep.BackColor = System.Drawing.SystemColors.ControlDark;
            this.pnlMeasureSep.Location = new System.Drawing.Point(420, 15);
            this.pnlMeasureSep.Name = "pnlMeasureSep";
            this.pnlMeasureSep.Size = new System.Drawing.Size(2, 80);
            this.pnlMeasureSep.TabIndex = 15;
            // 
            // txtStepZ
            // 
            this.txtStepZ.Location = new System.Drawing.Point(320, 72);
            this.txtStepZ.Name = "txtStepZ";
            this.txtStepZ.Size = new System.Drawing.Size(80, 21);
            this.txtStepZ.TabIndex = 14;
            this.txtStepZ.Text = "1";
            // 
            // txtEndZ
            // 
            this.txtEndZ.Location = new System.Drawing.Point(200, 72);
            this.txtEndZ.Name = "txtEndZ";
            this.txtEndZ.Size = new System.Drawing.Size(80, 21);
            this.txtEndZ.TabIndex = 13;
            this.txtEndZ.Text = "0";
            // 
            // txtStartZ
            // 
            this.txtStartZ.Location = new System.Drawing.Point(80, 72);
            this.txtStartZ.Name = "txtStartZ";
            this.txtStartZ.Size = new System.Drawing.Size(80, 21);
            this.txtStartZ.TabIndex = 12;
            this.txtStartZ.Text = "0";
            // 
            // lblAxisZ
            // 
            this.lblAxisZ.AutoSize = true;
            this.lblAxisZ.Location = new System.Drawing.Point(20, 75);
            this.lblAxisZ.Name = "lblAxisZ";
            this.lblAxisZ.Size = new System.Drawing.Size(23, 12);
            this.lblAxisZ.TabIndex = 11;
            this.lblAxisZ.Text = "Z轴";
            // 
            // txtStepY
            // 
            this.txtStepY.Location = new System.Drawing.Point(320, 47);
            this.txtStepY.Name = "txtStepY";
            this.txtStepY.Size = new System.Drawing.Size(80, 21);
            this.txtStepY.TabIndex = 10;
            this.txtStepY.Text = "1";
            // 
            // txtEndY
            // 
            this.txtEndY.Location = new System.Drawing.Point(200, 47);
            this.txtEndY.Name = "txtEndY";
            this.txtEndY.Size = new System.Drawing.Size(80, 21);
            this.txtEndY.TabIndex = 9;
            this.txtEndY.Text = "5";
            // 
            // txtStartY
            // 
            this.txtStartY.Location = new System.Drawing.Point(80, 47);
            this.txtStartY.Name = "txtStartY";
            this.txtStartY.Size = new System.Drawing.Size(80, 21);
            this.txtStartY.TabIndex = 8;
            this.txtStartY.Text = "0";
            // 
            // lblAxisY
            // 
            this.lblAxisY.AutoSize = true;
            this.lblAxisY.Location = new System.Drawing.Point(20, 50);
            this.lblAxisY.Name = "lblAxisY";
            this.lblAxisY.Size = new System.Drawing.Size(23, 12);
            this.lblAxisY.TabIndex = 7;
            this.lblAxisY.Text = "Y轴";
            // 
            // txtStepX
            // 
            this.txtStepX.Location = new System.Drawing.Point(320, 22);
            this.txtStepX.Name = "txtStepX";
            this.txtStepX.Size = new System.Drawing.Size(80, 21);
            this.txtStepX.TabIndex = 6;
            this.txtStepX.Text = "1";
            // 
            // txtEndX
            // 
            this.txtEndX.Location = new System.Drawing.Point(200, 22);
            this.txtEndX.Name = "txtEndX";
            this.txtEndX.Size = new System.Drawing.Size(80, 21);
            this.txtEndX.TabIndex = 5;
            this.txtEndX.Text = "5";
            // 
            // txtStartX
            // 
            this.txtStartX.Location = new System.Drawing.Point(80, 22);
            this.txtStartX.Name = "txtStartX";
            this.txtStartX.Size = new System.Drawing.Size(80, 21);
            this.txtStartX.TabIndex = 4;
            this.txtStartX.Text = "0";
            // 
            // lblAxisX
            // 
            this.lblAxisX.AutoSize = true;
            this.lblAxisX.Location = new System.Drawing.Point(20, 25);
            this.lblAxisX.Name = "lblAxisX";
            this.lblAxisX.Size = new System.Drawing.Size(23, 12);
            this.lblAxisX.TabIndex = 3;
            this.lblAxisX.Text = "X轴";
            // 
            // lblHdrStep
            // 
            this.lblHdrStep.AutoSize = true;
            this.lblHdrStep.Location = new System.Drawing.Point(340, 5);
            this.lblHdrStep.Name = "lblHdrStep";
            this.lblHdrStep.Size = new System.Drawing.Size(29, 12);
            this.lblHdrStep.TabIndex = 2;
            this.lblHdrStep.Text = "步进";
            // 
            // lblHdrEnd
            // 
            this.lblHdrEnd.AutoSize = true;
            this.lblHdrEnd.Location = new System.Drawing.Point(220, 5);
            this.lblHdrEnd.Name = "lblHdrEnd";
            this.lblHdrEnd.Size = new System.Drawing.Size(29, 12);
            this.lblHdrEnd.TabIndex = 1;
            this.lblHdrEnd.Text = "终点";
            // 
            // lblHdrStart
            // 
            this.lblHdrStart.AutoSize = true;
            this.lblHdrStart.Location = new System.Drawing.Point(100, 5);
            this.lblHdrStart.Name = "lblHdrStart";
            this.lblHdrStart.Size = new System.Drawing.Size(29, 12);
            this.lblHdrStart.TabIndex = 0;
            this.lblHdrStart.Text = "起点";
            // 
            // grpControl
            // 
            this.grpControl.Controls.Add(this.chkObjectPoint);
            this.grpControl.Controls.Add(this.chkEncodingHole);
            this.grpControl.Controls.Add(this.lblScanDataType);
            this.grpControl.Controls.Add(this.numMotionTimeout);
            this.grpControl.Controls.Add(this.lblMotionTimeout);
            this.grpControl.Controls.Add(this.numSettleDelay);
            this.grpControl.Controls.Add(this.lblSettleDelay);
            this.grpControl.Controls.Add(this.numOutChannel);
            this.grpControl.Controls.Add(this.lblOutChannel);
            this.grpControl.Controls.Add(this.btnExport);
            this.grpControl.Controls.Add(this.btnStopScan);
            this.grpControl.Controls.Add(this.btnStartScan);
            this.grpControl.Controls.Add(this.btnMeasureOnce);
            this.grpControl.Controls.Add(this.btnDisconnect);
            this.grpControl.Controls.Add(this.btnConnect);
            this.grpControl.Location = new System.Drawing.Point(12, 239);
            this.grpControl.Name = "grpControl";
            this.grpControl.Size = new System.Drawing.Size(860, 90);
            this.grpControl.TabIndex = 4;
            this.grpControl.TabStop = false;
            this.grpControl.Text = "控制";
            // 
            // chkObjectPoint
            // 
            this.chkObjectPoint.AutoSize = true;
            this.chkObjectPoint.Location = new System.Drawing.Point(384, 28);
            this.chkObjectPoint.Name = "chkObjectPoint";
            this.chkObjectPoint.Size = new System.Drawing.Size(48, 16);
            this.chkObjectPoint.TabIndex = 14;
            this.chkObjectPoint.Text = "物点";
            this.chkObjectPoint.UseVisualStyleBackColor = true;
            this.chkObjectPoint.CheckedChanged += new System.EventHandler(this.chkObjectPoint_CheckedChanged);
            // 
            // chkEncodingHole
            // 
            this.chkEncodingHole.AutoSize = true;
            this.chkEncodingHole.Checked = true;
            this.chkEncodingHole.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEncodingHole.Location = new System.Drawing.Point(304, 28);
            this.chkEncodingHole.Name = "chkEncodingHole";
            this.chkEncodingHole.Size = new System.Drawing.Size(60, 16);
            this.chkEncodingHole.TabIndex = 13;
            this.chkEncodingHole.Text = "编码孔";
            this.chkEncodingHole.UseVisualStyleBackColor = true;
            this.chkEncodingHole.CheckedChanged += new System.EventHandler(this.chkEncodingHole_CheckedChanged);
            // 
            // lblScanDataType
            // 
            this.lblScanDataType.AutoSize = true;
            this.lblScanDataType.Location = new System.Drawing.Point(229, 30);
            this.lblScanDataType.Name = "lblScanDataType";
            this.lblScanDataType.Size = new System.Drawing.Size(59, 12);
            this.lblScanDataType.TabIndex = 12;
            this.lblScanDataType.Text = "扫描类型:";
            // 
            // numMotionTimeout
            // 
            this.numMotionTimeout.Location = new System.Drawing.Point(758, 59);
            this.numMotionTimeout.Maximum = new decimal(new int[] {
            300000,
            0,
            0,
            0});
            this.numMotionTimeout.Minimum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numMotionTimeout.Name = "numMotionTimeout";
            this.numMotionTimeout.Size = new System.Drawing.Size(80, 21);
            this.numMotionTimeout.TabIndex = 11;
            this.numMotionTimeout.Value = new decimal(new int[] {
            30000,
            0,
            0,
            0});
            // 
            // lblMotionTimeout
            // 
            this.lblMotionTimeout.AutoSize = true;
            this.lblMotionTimeout.Location = new System.Drawing.Point(668, 61);
            this.lblMotionTimeout.Name = "lblMotionTimeout";
            this.lblMotionTimeout.Size = new System.Drawing.Size(83, 12);
            this.lblMotionTimeout.TabIndex = 10;
            this.lblMotionTimeout.Text = "运动超时(ms):";
            // 
            // numSettleDelay
            // 
            this.numSettleDelay.Location = new System.Drawing.Point(568, 59);
            this.numSettleDelay.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numSettleDelay.Name = "numSettleDelay";
            this.numSettleDelay.Size = new System.Drawing.Size(80, 21);
            this.numSettleDelay.TabIndex = 9;
            this.numSettleDelay.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // lblSettleDelay
            // 
            this.lblSettleDelay.AutoSize = true;
            this.lblSettleDelay.Location = new System.Drawing.Point(478, 61);
            this.lblSettleDelay.Name = "lblSettleDelay";
            this.lblSettleDelay.Size = new System.Drawing.Size(83, 12);
            this.lblSettleDelay.TabIndex = 8;
            this.lblSettleDelay.Text = "稳定延时(ms):";
            // 
            // numOutChannel
            // 
            this.numOutChannel.Location = new System.Drawing.Point(388, 59);
            this.numOutChannel.Maximum = new decimal(new int[] {
            7,
            0,
            0,
            0});
            this.numOutChannel.Name = "numOutChannel";
            this.numOutChannel.Size = new System.Drawing.Size(60, 21);
            this.numOutChannel.TabIndex = 7;
            // 
            // lblOutChannel
            // 
            this.lblOutChannel.AutoSize = true;
            this.lblOutChannel.Location = new System.Drawing.Point(308, 61);
            this.lblOutChannel.Name = "lblOutChannel";
            this.lblOutChannel.Size = new System.Drawing.Size(71, 12);
            this.lblOutChannel.TabIndex = 6;
            this.lblOutChannel.Text = "OUT通道(0):";
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(760, 22);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(80, 27);
            this.btnExport.TabIndex = 5;
            this.btnExport.Text = "导出CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // btnStopScan
            // 
            this.btnStopScan.Enabled = false;
            this.btnStopScan.Location = new System.Drawing.Point(660, 22);
            this.btnStopScan.Name = "btnStopScan";
            this.btnStopScan.Size = new System.Drawing.Size(80, 27);
            this.btnStopScan.TabIndex = 4;
            this.btnStopScan.Text = "停止扫描";
            this.btnStopScan.UseVisualStyleBackColor = true;
            this.btnStopScan.Click += new System.EventHandler(this.btnStopScan_Click);
            // 
            // btnStartScan
            // 
            this.btnStartScan.Location = new System.Drawing.Point(560, 22);
            this.btnStartScan.Name = "btnStartScan";
            this.btnStartScan.Size = new System.Drawing.Size(80, 27);
            this.btnStartScan.TabIndex = 3;
            this.btnStartScan.Text = "开始扫描";
            this.btnStartScan.UseVisualStyleBackColor = true;
            this.btnStartScan.Click += new System.EventHandler(this.btnStartScan_Click);
            // 
            // btnMeasureOnce
            // 
            this.btnMeasureOnce.Location = new System.Drawing.Point(460, 22);
            this.btnMeasureOnce.Name = "btnMeasureOnce";
            this.btnMeasureOnce.Size = new System.Drawing.Size(80, 27);
            this.btnMeasureOnce.TabIndex = 2;
            this.btnMeasureOnce.Text = "单点测量";
            this.btnMeasureOnce.UseVisualStyleBackColor = true;
            this.btnMeasureOnce.Click += new System.EventHandler(this.btnMeasureOnce_Click);
            // 
            // btnDisconnect
            // 
            this.btnDisconnect.Enabled = false;
            this.btnDisconnect.Location = new System.Drawing.Point(120, 22);
            this.btnDisconnect.Name = "btnDisconnect";
            this.btnDisconnect.Size = new System.Drawing.Size(80, 27);
            this.btnDisconnect.TabIndex = 1;
            this.btnDisconnect.Text = "断开";
            this.btnDisconnect.UseVisualStyleBackColor = true;
            this.btnDisconnect.Click += new System.EventHandler(this.btnDisconnect_Click);
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(20, 22);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(80, 27);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "连接";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // lblPosition
            // 
            this.lblPosition.AutoSize = true;
            this.lblPosition.Location = new System.Drawing.Point(12, 343);
            this.lblPosition.Name = "lblPosition";
            this.lblPosition.Size = new System.Drawing.Size(149, 12);
            this.lblPosition.TabIndex = 4;
            this.lblPosition.Text = "位置 X:---  Y:---  Z:---";
            // 
            // lblState
            // 
            this.lblState.AutoSize = true;
            this.lblState.Location = new System.Drawing.Point(443, 343);
            this.lblState.Name = "lblState";
            this.lblState.Size = new System.Drawing.Size(65, 12);
            this.lblState.TabIndex = 5;
            this.lblState.Text = "状态: Idle";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(714, 343);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(29, 12);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "就绪";
            // 
            // dgvResults
            // 
            this.dgvResults.AllowUserToAddRows = false;
            this.dgvResults.AllowUserToDeleteRows = false;
            this.dgvResults.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvResults.Location = new System.Drawing.Point(12, 367);
            this.dgvResults.Name = "dgvResults";
            this.dgvResults.ReadOnly = true;
            this.dgvResults.RowHeadersVisible = false;
            this.dgvResults.Size = new System.Drawing.Size(860, 264);
            this.dgvResults.TabIndex = 7;
            // 
            // lstLog
            // 
            this.lstLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstLog.FormattingEnabled = true;
            this.lstLog.ItemHeight = 12;
            this.lstLog.Location = new System.Drawing.Point(12, 637);
            this.lstLog.Name = "lstLog";
            this.lstLog.Size = new System.Drawing.Size(860, 100);
            this.lstLog.TabIndex = 8;
            // 
            // grpFitObjectData
            // 
            this.grpFitObjectData.Controls.Add(this.btnBrowseObjectData);
            this.grpFitObjectData.Controls.Add(this.txtFitObjectDataPath);
            this.grpFitObjectData.Controls.Add(this.lblFitObjectData);
            this.grpFitObjectData.Location = new System.Drawing.Point(12, 12);
            this.grpFitObjectData.Name = "grpFitObjectData";
            this.grpFitObjectData.Size = new System.Drawing.Size(850, 58);
            this.grpFitObjectData.TabIndex = 0;
            this.grpFitObjectData.TabStop = false;
            this.grpFitObjectData.Text = "物点数据";
            // 
            // lblFitObjectData
            // 
            this.lblFitObjectData.AutoSize = true;
            this.lblFitObjectData.Location = new System.Drawing.Point(12, 26);
            this.lblFitObjectData.Name = "lblFitObjectData";
            this.lblFitObjectData.Size = new System.Drawing.Size(53, 12);
            this.lblFitObjectData.TabIndex = 0;
            this.lblFitObjectData.Text = "数据文件";
            // 
            // txtFitObjectDataPath
            // 
            this.txtFitObjectDataPath.Location = new System.Drawing.Point(75, 23);
            this.txtFitObjectDataPath.Name = "txtFitObjectDataPath";
            this.txtFitObjectDataPath.Size = new System.Drawing.Size(660, 21);
            this.txtFitObjectDataPath.TabIndex = 1;
            // 
            // btnBrowseObjectData
            // 
            this.btnBrowseObjectData.Location = new System.Drawing.Point(750, 21);
            this.btnBrowseObjectData.Name = "btnBrowseObjectData";
            this.btnBrowseObjectData.Size = new System.Drawing.Size(85, 25);
            this.btnBrowseObjectData.TabIndex = 2;
            this.btnBrowseObjectData.Text = "浏览...";
            this.btnBrowseObjectData.UseVisualStyleBackColor = true;
            this.btnBrowseObjectData.Click += new System.EventHandler(this.btnBrowseObjectData_Click);
            // 
            // grpFitHoleData
            // 
            this.grpFitHoleData.Controls.Add(this.btnBrowseHoleData);
            this.grpFitHoleData.Controls.Add(this.txtFitHoleDataPath);
            this.grpFitHoleData.Controls.Add(this.lblFitHoleData);
            this.grpFitHoleData.Location = new System.Drawing.Point(12, 76);
            this.grpFitHoleData.Name = "grpFitHoleData";
            this.grpFitHoleData.Size = new System.Drawing.Size(850, 58);
            this.grpFitHoleData.TabIndex = 1;
            this.grpFitHoleData.TabStop = false;
            this.grpFitHoleData.Text = "编码孔数据";
            // 
            // lblFitHoleData
            // 
            this.lblFitHoleData.AutoSize = true;
            this.lblFitHoleData.Location = new System.Drawing.Point(12, 26);
            this.lblFitHoleData.Name = "lblFitHoleData";
            this.lblFitHoleData.Size = new System.Drawing.Size(53, 12);
            this.lblFitHoleData.TabIndex = 0;
            this.lblFitHoleData.Text = "数据文件";
            // 
            // txtFitHoleDataPath
            // 
            this.txtFitHoleDataPath.Location = new System.Drawing.Point(75, 23);
            this.txtFitHoleDataPath.Name = "txtFitHoleDataPath";
            this.txtFitHoleDataPath.Size = new System.Drawing.Size(660, 21);
            this.txtFitHoleDataPath.TabIndex = 1;
            // 
            // btnBrowseHoleData
            // 
            this.btnBrowseHoleData.Location = new System.Drawing.Point(750, 21);
            this.btnBrowseHoleData.Name = "btnBrowseHoleData";
            this.btnBrowseHoleData.Size = new System.Drawing.Size(85, 25);
            this.btnBrowseHoleData.TabIndex = 2;
            this.btnBrowseHoleData.Text = "浏览...";
            this.btnBrowseHoleData.UseVisualStyleBackColor = true;
            this.btnBrowseHoleData.Click += new System.EventHandler(this.btnBrowseHoleData_Click);
            // 
            // grpFitAlgorithm
            // 
            this.grpFitAlgorithm.Controls.Add(this.cmbCenterAlgorithm);
            this.grpFitAlgorithm.Controls.Add(this.lblCenterAlgorithm);
            this.grpFitAlgorithm.Location = new System.Drawing.Point(12, 140);
            this.grpFitAlgorithm.Name = "grpFitAlgorithm";
            this.grpFitAlgorithm.Size = new System.Drawing.Size(280, 58);
            this.grpFitAlgorithm.TabIndex = 2;
            this.grpFitAlgorithm.TabStop = false;
            this.grpFitAlgorithm.Text = "中心点算法";
            // 
            // lblCenterAlgorithm
            // 
            this.lblCenterAlgorithm.AutoSize = true;
            this.lblCenterAlgorithm.Location = new System.Drawing.Point(12, 26);
            this.lblCenterAlgorithm.Name = "lblCenterAlgorithm";
            this.lblCenterAlgorithm.Size = new System.Drawing.Size(53, 12);
            this.lblCenterAlgorithm.TabIndex = 0;
            this.lblCenterAlgorithm.Text = "算法选择";
            // 
            // cmbCenterAlgorithm
            // 
            this.cmbCenterAlgorithm.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCenterAlgorithm.FormattingEnabled = true;
            this.cmbCenterAlgorithm.Items.AddRange(new object[] {
            "MaxMin",
            "Bian",
            "Bian Threshold"});
            this.cmbCenterAlgorithm.Location = new System.Drawing.Point(75, 23);
            this.cmbCenterAlgorithm.Name = "cmbCenterAlgorithm";
            this.cmbCenterAlgorithm.Size = new System.Drawing.Size(190, 20);
            this.cmbCenterAlgorithm.TabIndex = 1;
            this.cmbCenterAlgorithm.SelectedIndexChanged += new System.EventHandler(this.cmbCenterAlgorithm_SelectedIndexChanged);
            // 
            // grpFitParams
            // 
            this.grpFitParams.Controls.Add(this.chkFitShowFigure);
            this.grpFitParams.Controls.Add(this.chkFitUseHalfData);
            this.grpFitParams.Controls.Add(this.numFitKStep);
            this.grpFitParams.Controls.Add(this.lblFitKStep);
            this.grpFitParams.Controls.Add(this.numFitYTolerance);
            this.grpFitParams.Controls.Add(this.lblFitYTolerance);
            this.grpFitParams.Controls.Add(this.numFitExtendStartK);
            this.grpFitParams.Controls.Add(this.lblFitExtendStartK);
            this.grpFitParams.Controls.Add(this.numFitDeviationThreshold);
            this.grpFitParams.Controls.Add(this.lblFitDeviationThreshold);
            this.grpFitParams.Controls.Add(this.numFitNPointsRight);
            this.grpFitParams.Controls.Add(this.lblFitNPointsRight);
            this.grpFitParams.Controls.Add(this.numFitNPointsLeft);
            this.grpFitParams.Controls.Add(this.lblFitNPointsLeft);
            this.grpFitParams.Controls.Add(this.numFitRoundDigits);
            this.grpFitParams.Controls.Add(this.lblFitRoundDigits);
            this.grpFitParams.Controls.Add(this.numFitXSplit);
            this.grpFitParams.Controls.Add(this.lblFitXSplit);
            this.grpFitParams.Controls.Add(this.numFitZFilterMin);
            this.grpFitParams.Controls.Add(this.lblFitZFilterMin);
            this.grpFitParams.Location = new System.Drawing.Point(300, 140);
            this.grpFitParams.Name = "grpFitParams";
            this.grpFitParams.Size = new System.Drawing.Size(562, 170);
            this.grpFitParams.TabIndex = 3;
            this.grpFitParams.TabStop = false;
            this.grpFitParams.Text = "算法参数";
            // 
            // lblFitZFilterMin
            // 
            this.lblFitZFilterMin.AutoSize = true;
            this.lblFitZFilterMin.Location = new System.Drawing.Point(12, 28);
            this.lblFitZFilterMin.Name = "lblFitZFilterMin";
            this.lblFitZFilterMin.Size = new System.Drawing.Size(59, 12);
            this.lblFitZFilterMin.TabIndex = 0;
            this.lblFitZFilterMin.Text = "zFilterMin";
            // 
            // numFitZFilterMin
            // 
            this.numFitZFilterMin.DecimalPlaces = 3;
            this.numFitZFilterMin.Increment = new decimal(new int[] { 1, 0, 0, 196608 });
            this.numFitZFilterMin.Location = new System.Drawing.Point(90, 24);
            this.numFitZFilterMin.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numFitZFilterMin.Minimum = new decimal(new int[] { 1000, 0, 0, -2147483648 });
            this.numFitZFilterMin.Name = "numFitZFilterMin";
            this.numFitZFilterMin.Size = new System.Drawing.Size(90, 21);
            this.numFitZFilterMin.TabIndex = 1;
            // 
            // lblFitXSplit
            // 
            this.lblFitXSplit.AutoSize = true;
            this.lblFitXSplit.Location = new System.Drawing.Point(200, 28);
            this.lblFitXSplit.Name = "lblFitXSplit";
            this.lblFitXSplit.Size = new System.Drawing.Size(89, 12);
            this.lblFitXSplit.TabIndex = 2;
            this.lblFitXSplit.Text = "X 分组阈值";
            // 
            // numFitXSplit
            // 
            this.numFitXSplit.DecimalPlaces = 3;
            this.numFitXSplit.Increment = new decimal(new int[] { 1, 0, 0, 196608 });
            this.numFitXSplit.Location = new System.Drawing.Point(300, 24);
            this.numFitXSplit.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numFitXSplit.Minimum = new decimal(new int[] { 1000, 0, 0, -2147483648 });
            this.numFitXSplit.Name = "numFitXSplit";
            this.numFitXSplit.Size = new System.Drawing.Size(90, 21);
            this.numFitXSplit.TabIndex = 3;
            // 
            // lblFitRoundDigits
            // 
            this.lblFitRoundDigits.AutoSize = true;
            this.lblFitRoundDigits.Location = new System.Drawing.Point(410, 28);
            this.lblFitRoundDigits.Name = "lblFitRoundDigits";
            this.lblFitRoundDigits.Size = new System.Drawing.Size(71, 12);
            this.lblFitRoundDigits.TabIndex = 4;
            this.lblFitRoundDigits.Text = "roundDigits";
            // 
            // numFitRoundDigits
            // 
            this.numFitRoundDigits.Location = new System.Drawing.Point(490, 24);
            this.numFitRoundDigits.Maximum = new decimal(new int[] { 6, 0, 0, 0 });
            this.numFitRoundDigits.Minimum = new decimal(new int[] { 1, 0, 0, -2147483648 });
            this.numFitRoundDigits.Name = "numFitRoundDigits";
            this.numFitRoundDigits.Size = new System.Drawing.Size(60, 21);
            this.numFitRoundDigits.TabIndex = 5;
            this.numFitRoundDigits.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // lblFitNPointsLeft
            // 
            this.lblFitNPointsLeft.AutoSize = true;
            this.lblFitNPointsLeft.Location = new System.Drawing.Point(12, 62);
            this.lblFitNPointsLeft.Name = "lblFitNPointsLeft";
            this.lblFitNPointsLeft.Size = new System.Drawing.Size(65, 12);
            this.lblFitNPointsLeft.TabIndex = 6;
            this.lblFitNPointsLeft.Text = "nPointsLeft";
            // 
            // numFitNPointsLeft
            // 
            this.numFitNPointsLeft.Location = new System.Drawing.Point(90, 58);
            this.numFitNPointsLeft.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numFitNPointsLeft.Name = "numFitNPointsLeft";
            this.numFitNPointsLeft.Size = new System.Drawing.Size(90, 21);
            this.numFitNPointsLeft.TabIndex = 7;
            this.numFitNPointsLeft.Value = new decimal(new int[] { 25, 0, 0, 0 });
            // 
            // lblFitNPointsRight
            // 
            this.lblFitNPointsRight.AutoSize = true;
            this.lblFitNPointsRight.Location = new System.Drawing.Point(200, 62);
            this.lblFitNPointsRight.Name = "lblFitNPointsRight";
            this.lblFitNPointsRight.Size = new System.Drawing.Size(71, 12);
            this.lblFitNPointsRight.TabIndex = 8;
            this.lblFitNPointsRight.Text = "nPointsRight";
            // 
            // numFitNPointsRight
            // 
            this.numFitNPointsRight.Location = new System.Drawing.Point(300, 58);
            this.numFitNPointsRight.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numFitNPointsRight.Name = "numFitNPointsRight";
            this.numFitNPointsRight.Size = new System.Drawing.Size(90, 21);
            this.numFitNPointsRight.TabIndex = 9;
            this.numFitNPointsRight.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblFitDeviationThreshold
            // 
            this.lblFitDeviationThreshold.AutoSize = true;
            this.lblFitDeviationThreshold.Location = new System.Drawing.Point(410, 62);
            this.lblFitDeviationThreshold.Name = "lblFitDeviationThreshold";
            this.lblFitDeviationThreshold.Size = new System.Drawing.Size(107, 12);
            this.lblFitDeviationThreshold.TabIndex = 10;
            this.lblFitDeviationThreshold.Text = "deviationThreshold";
            // 
            // numFitDeviationThreshold
            // 
            this.numFitDeviationThreshold.DecimalPlaces = 3;
            this.numFitDeviationThreshold.Increment = new decimal(new int[] { 1, 0, 0, 196608 });
            this.numFitDeviationThreshold.Location = new System.Drawing.Point(300, 92);
            this.numFitDeviationThreshold.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numFitDeviationThreshold.Name = "numFitDeviationThreshold";
            this.numFitDeviationThreshold.Size = new System.Drawing.Size(90, 21);
            this.numFitDeviationThreshold.TabIndex = 11;
            this.numFitDeviationThreshold.Value = new decimal(new int[] { 2, 0, 0, 131072 });
            // 
            // lblFitExtendStartK
            // 
            this.lblFitExtendStartK.AutoSize = true;
            this.lblFitExtendStartK.Location = new System.Drawing.Point(12, 96);
            this.lblFitExtendStartK.Name = "lblFitExtendStartK";
            this.lblFitExtendStartK.Size = new System.Drawing.Size(71, 12);
            this.lblFitExtendStartK.TabIndex = 12;
            this.lblFitExtendStartK.Text = "extendStartK";
            // 
            // numFitExtendStartK
            // 
            this.numFitExtendStartK.DecimalPlaces = 3;
            this.numFitExtendStartK.Location = new System.Drawing.Point(90, 92);
            this.numFitExtendStartK.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numFitExtendStartK.Name = "numFitExtendStartK";
            this.numFitExtendStartK.Size = new System.Drawing.Size(90, 21);
            this.numFitExtendStartK.TabIndex = 13;
            this.numFitExtendStartK.Value = new decimal(new int[] { 2, 0, 0, 0 });
            // 
            // lblFitYTolerance
            // 
            this.lblFitYTolerance.AutoSize = true;
            this.lblFitYTolerance.Location = new System.Drawing.Point(200, 96);
            this.lblFitYTolerance.Name = "lblFitYTolerance";
            this.lblFitYTolerance.Size = new System.Drawing.Size(65, 12);
            this.lblFitYTolerance.TabIndex = 14;
            this.lblFitYTolerance.Text = "yTolerance";
            // 
            // numFitYTolerance
            // 
            this.numFitYTolerance.DecimalPlaces = 4;
            this.numFitYTolerance.Increment = new decimal(new int[] { 1, 0, 0, 262144 });
            this.numFitYTolerance.Location = new System.Drawing.Point(490, 92);
            this.numFitYTolerance.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numFitYTolerance.Name = "numFitYTolerance";
            this.numFitYTolerance.Size = new System.Drawing.Size(60, 21);
            this.numFitYTolerance.TabIndex = 15;
            this.numFitYTolerance.Value = new decimal(new int[] { 1, 0, 0, 196608 });
            // 
            // lblFitKStep
            // 
            this.lblFitKStep.AutoSize = true;
            this.lblFitKStep.Location = new System.Drawing.Point(410, 96);
            this.lblFitKStep.Name = "lblFitKStep";
            this.lblFitKStep.Size = new System.Drawing.Size(35, 12);
            this.lblFitKStep.TabIndex = 16;
            this.lblFitKStep.Text = "kStep";
            // 
            // numFitKStep
            // 
            this.numFitKStep.DecimalPlaces = 5;
            this.numFitKStep.Increment = new decimal(new int[] { 1, 0, 0, 327680 });
            this.numFitKStep.Location = new System.Drawing.Point(90, 126);
            this.numFitKStep.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numFitKStep.Name = "numFitKStep";
            this.numFitKStep.Size = new System.Drawing.Size(90, 21);
            this.numFitKStep.TabIndex = 17;
            this.numFitKStep.Value = new decimal(new int[] { 1, 0, 0, 327680 });
            // 
            // chkFitUseHalfData
            // 
            this.chkFitUseHalfData.AutoSize = true;
            this.chkFitUseHalfData.Location = new System.Drawing.Point(200, 128);
            this.chkFitUseHalfData.Name = "chkFitUseHalfData";
            this.chkFitUseHalfData.Size = new System.Drawing.Size(96, 16);
            this.chkFitUseHalfData.TabIndex = 18;
            this.chkFitUseHalfData.Text = "useHalfData";
            this.chkFitUseHalfData.UseVisualStyleBackColor = true;
            // 
            // chkFitShowFigure
            // 
            this.chkFitShowFigure.AutoSize = true;
            this.chkFitShowFigure.Checked = true;
            this.chkFitShowFigure.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFitShowFigure.Location = new System.Drawing.Point(320, 128);
            this.chkFitShowFigure.Name = "chkFitShowFigure";
            this.chkFitShowFigure.Size = new System.Drawing.Size(90, 16);
            this.chkFitShowFigure.TabIndex = 19;
            this.chkFitShowFigure.Text = "showFigure";
            this.chkFitShowFigure.UseVisualStyleBackColor = true;
            // 
            // grpFitActions
            // 
            this.grpFitActions.Controls.Add(this.btnCalcDeviation);
            this.grpFitActions.Controls.Add(this.btnCalcHoleCenter);
            this.grpFitActions.Controls.Add(this.btnCalcObjectCenter);
            this.grpFitActions.Location = new System.Drawing.Point(12, 320);
            this.grpFitActions.Name = "grpFitActions";
            this.grpFitActions.Size = new System.Drawing.Size(850, 58);
            this.grpFitActions.TabIndex = 4;
            this.grpFitActions.TabStop = false;
            this.grpFitActions.Text = "拟合操作";
            // 
            // btnCalcObjectCenter
            // 
            this.btnCalcObjectCenter.Location = new System.Drawing.Point(15, 22);
            this.btnCalcObjectCenter.Name = "btnCalcObjectCenter";
            this.btnCalcObjectCenter.Size = new System.Drawing.Size(150, 25);
            this.btnCalcObjectCenter.TabIndex = 0;
            this.btnCalcObjectCenter.Text = "计算物点中心";
            this.btnCalcObjectCenter.UseVisualStyleBackColor = true;
            this.btnCalcObjectCenter.Click += new System.EventHandler(this.btnCalcObjectCenter_Click);
            // 
            // btnCalcHoleCenter
            // 
            this.btnCalcHoleCenter.Location = new System.Drawing.Point(180, 22);
            this.btnCalcHoleCenter.Name = "btnCalcHoleCenter";
            this.btnCalcHoleCenter.Size = new System.Drawing.Size(150, 25);
            this.btnCalcHoleCenter.TabIndex = 1;
            this.btnCalcHoleCenter.Text = "计算编码孔中心";
            this.btnCalcHoleCenter.UseVisualStyleBackColor = true;
            this.btnCalcHoleCenter.Click += new System.EventHandler(this.btnCalcHoleCenter_Click);
            // 
            // btnCalcDeviation
            // 
            this.btnCalcDeviation.Location = new System.Drawing.Point(345, 22);
            this.btnCalcDeviation.Name = "btnCalcDeviation";
            this.btnCalcDeviation.Size = new System.Drawing.Size(180, 25);
            this.btnCalcDeviation.TabIndex = 2;
            this.btnCalcDeviation.Text = "计算偏差(需物点中心)";
            this.btnCalcDeviation.UseVisualStyleBackColor = true;
            this.btnCalcDeviation.Click += new System.EventHandler(this.btnCalcDeviation_Click);
            // 
            // grpFitResult
            // 
            this.grpFitResult.Controls.Add(this.lblFitZDevValue);
            this.grpFitResult.Controls.Add(this.lblFitYDevValue);
            this.grpFitResult.Controls.Add(this.lblFitXDevValue);
            this.grpFitResult.Controls.Add(this.lblFitHoleCenterValue);
            this.grpFitResult.Controls.Add(this.lblFitObjectCenterValue);
            this.grpFitResult.Controls.Add(this.lblFitZDev);
            this.grpFitResult.Controls.Add(this.lblFitYDev);
            this.grpFitResult.Controls.Add(this.lblFitXDev);
            this.grpFitResult.Controls.Add(this.lblFitHoleCenter);
            this.grpFitResult.Controls.Add(this.lblFitObjectCenter);
            this.grpFitResult.Location = new System.Drawing.Point(12, 384);
            this.grpFitResult.Name = "grpFitResult";
            this.grpFitResult.Size = new System.Drawing.Size(850, 110);
            this.grpFitResult.TabIndex = 5;
            this.grpFitResult.TabStop = false;
            this.grpFitResult.Text = "拟合结果";
            // 
            // lblFitObjectCenter
            // 
            this.lblFitObjectCenter.AutoSize = true;
            this.lblFitObjectCenter.Location = new System.Drawing.Point(12, 28);
            this.lblFitObjectCenter.Name = "lblFitObjectCenter";
            this.lblFitObjectCenter.Size = new System.Drawing.Size(65, 12);
            this.lblFitObjectCenter.TabIndex = 0;
            this.lblFitObjectCenter.Text = "物点中心：";
            // 
            // lblFitHoleCenter
            // 
            this.lblFitHoleCenter.AutoSize = true;
            this.lblFitHoleCenter.Location = new System.Drawing.Point(12, 52);
            this.lblFitHoleCenter.Name = "lblFitHoleCenter";
            this.lblFitHoleCenter.Size = new System.Drawing.Size(77, 12);
            this.lblFitHoleCenter.TabIndex = 1;
            this.lblFitHoleCenter.Text = "编码孔中心：";
            // 
            // lblFitXDev
            // 
            this.lblFitXDev.AutoSize = true;
            this.lblFitXDev.Location = new System.Drawing.Point(12, 78);
            this.lblFitXDev.Name = "lblFitXDev";
            this.lblFitXDev.Size = new System.Drawing.Size(47, 12);
            this.lblFitXDev.TabIndex = 2;
            this.lblFitXDev.Text = "X偏差：";
            // 
            // lblFitYDev
            // 
            this.lblFitYDev.AutoSize = true;
            this.lblFitYDev.Location = new System.Drawing.Point(280, 78);
            this.lblFitYDev.Name = "lblFitYDev";
            this.lblFitYDev.Size = new System.Drawing.Size(47, 12);
            this.lblFitYDev.TabIndex = 3;
            this.lblFitYDev.Text = "Y偏差：";
            // 
            // lblFitZDev
            // 
            this.lblFitZDev.AutoSize = true;
            this.lblFitZDev.Location = new System.Drawing.Point(550, 78);
            this.lblFitZDev.Name = "lblFitZDev";
            this.lblFitZDev.Size = new System.Drawing.Size(47, 12);
            this.lblFitZDev.TabIndex = 4;
            this.lblFitZDev.Text = "Z偏差：";
            // 
            // lblFitObjectCenterValue
            // 
            this.lblFitObjectCenterValue.AutoSize = true;
            this.lblFitObjectCenterValue.Location = new System.Drawing.Point(95, 28);
            this.lblFitObjectCenterValue.Name = "lblFitObjectCenterValue";
            this.lblFitObjectCenterValue.Size = new System.Drawing.Size(17, 12);
            this.lblFitObjectCenterValue.TabIndex = 5;
            this.lblFitObjectCenterValue.Text = "--";
            // 
            // lblFitHoleCenterValue
            // 
            this.lblFitHoleCenterValue.AutoSize = true;
            this.lblFitHoleCenterValue.Location = new System.Drawing.Point(95, 52);
            this.lblFitHoleCenterValue.Name = "lblFitHoleCenterValue";
            this.lblFitHoleCenterValue.Size = new System.Drawing.Size(17, 12);
            this.lblFitHoleCenterValue.TabIndex = 6;
            this.lblFitHoleCenterValue.Text = "--";
            // 
            // lblFitXDevValue
            // 
            this.lblFitXDevValue.AutoSize = true;
            this.lblFitXDevValue.Location = new System.Drawing.Point(65, 78);
            this.lblFitXDevValue.Name = "lblFitXDevValue";
            this.lblFitXDevValue.Size = new System.Drawing.Size(17, 12);
            this.lblFitXDevValue.TabIndex = 7;
            this.lblFitXDevValue.Text = "--";
            // 
            // lblFitYDevValue
            // 
            this.lblFitYDevValue.AutoSize = true;
            this.lblFitYDevValue.Location = new System.Drawing.Point(333, 78);
            this.lblFitYDevValue.Name = "lblFitYDevValue";
            this.lblFitYDevValue.Size = new System.Drawing.Size(17, 12);
            this.lblFitYDevValue.TabIndex = 8;
            this.lblFitYDevValue.Text = "--";
            // 
            // lblFitZDevValue
            // 
            this.lblFitZDevValue.AutoSize = true;
            this.lblFitZDevValue.Location = new System.Drawing.Point(603, 78);
            this.lblFitZDevValue.Name = "lblFitZDevValue";
            this.lblFitZDevValue.Size = new System.Drawing.Size(17, 12);
            this.lblFitZDevValue.TabIndex = 9;
            this.lblFitZDevValue.Text = "--";
            // 
            // lblFitBridgeStatus
            // 
            this.lblFitBridgeStatus.AutoSize = true;
            this.lblFitBridgeStatus.Location = new System.Drawing.Point(12, 500);
            this.lblFitBridgeStatus.Name = "lblFitBridgeStatus";
            this.lblFitBridgeStatus.Size = new System.Drawing.Size(113, 12);
            this.lblFitBridgeStatus.TabIndex = 6;
            this.lblFitBridgeStatus.Text = "MATLAB桥接：检测中";
            // 
            // lstFitLog
            // 
            this.lstFitLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstFitLog.FormattingEnabled = true;
            this.lstFitLog.ItemHeight = 12;
            this.lstFitLog.Location = new System.Drawing.Point(12, 520);
            this.lstFitLog.Name = "lstFitLog";
            this.lstFitLog.Size = new System.Drawing.Size(850, 196);
            this.lstFitLog.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 752);
            this.Controls.Add(this.tabMain);
            this.MinimumSize = new System.Drawing.Size(900, 790);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "阵列编码孔测量系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabMain.ResumeLayout(false);
            this.tabPageMeasurement.ResumeLayout(false);
            this.tabPageMeasurement.PerformLayout();
            this.tabPageFitting.ResumeLayout(false);
            this.tabPageFitting.PerformLayout();
            this.grpFitObjectData.ResumeLayout(false);
            this.grpFitObjectData.PerformLayout();
            this.grpFitHoleData.ResumeLayout(false);
            this.grpFitHoleData.PerformLayout();
            this.grpFitAlgorithm.ResumeLayout(false);
            this.grpFitAlgorithm.PerformLayout();
            this.grpFitParams.ResumeLayout(false);
            this.grpFitParams.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFitKStep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitYTolerance)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitExtendStartK)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitDeviationThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitNPointsRight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitNPointsLeft)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitRoundDigits)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitXSplit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFitZFilterMin)).EndInit();
            this.grpFitActions.ResumeLayout(false);
            this.grpFitResult.ResumeLayout(false);
            this.grpFitResult.PerformLayout();
            this.grpKeyence.ResumeLayout(false);
            this.grpKeyence.PerformLayout();
            this.grpAcs.ResumeLayout(false);
            this.grpAcs.PerformLayout();
            this.grpMove.ResumeLayout(false);
            this.grpMove.PerformLayout();
            this.grpScan.ResumeLayout(false);
            this.grpScan.PerformLayout();
            this.grpControl.ResumeLayout(false);
            this.grpControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numMotionTimeout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSettleDelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numOutChannel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpKeyence;
        private System.Windows.Forms.CheckBox chkKeyenceUsb;
        private System.Windows.Forms.Label lblKeyencePort;
        private System.Windows.Forms.TextBox txtKeyencePort;
        private System.Windows.Forms.Label lblKeyenceIp;
        private System.Windows.Forms.TextBox txtKeyenceIp;
        private System.Windows.Forms.GroupBox grpAcs;
        private System.Windows.Forms.CheckBox chkAcsSimulator;
        private System.Windows.Forms.Label lblAcsPort;
        private System.Windows.Forms.TextBox txtAcsPort;
        private System.Windows.Forms.Label lblAcsIp;
        private System.Windows.Forms.TextBox txtAcsIp;
        private System.Windows.Forms.GroupBox grpMove;
        private System.Windows.Forms.Button btnMoveZ;
        private System.Windows.Forms.Button btnMoveY;
        private System.Windows.Forms.Button btnMoveX;
        private System.Windows.Forms.TextBox txtMoveZ;
        private System.Windows.Forms.TextBox txtMoveY;
        private System.Windows.Forms.TextBox txtMoveX;
        private System.Windows.Forms.TextBox txtCurrentZ;
        private System.Windows.Forms.TextBox txtCurrentY;
        private System.Windows.Forms.TextBox txtCurrentX;
        private System.Windows.Forms.Label lblMoveHdr;
        private System.Windows.Forms.Label lblCurrentHdr;
        private System.Windows.Forms.Label lblAxisMoveZ;
        private System.Windows.Forms.Label lblAxisMoveY;
        private System.Windows.Forms.Label lblAxisMoveX;
        private System.Windows.Forms.Button btnSetPositionZero;
        private System.Windows.Forms.GroupBox grpScan;
        private System.Windows.Forms.Label lblKeyenceValid;
        private System.Windows.Forms.Label lblKeyenceRaw;
        private System.Windows.Forms.Label lblKeyenceMeasureUnit;
        private System.Windows.Forms.Label lblKeyenceMeasureValue;
        private System.Windows.Forms.Label lblKeyenceChannel;
        private System.Windows.Forms.Label lblKeyenceLiveTitle;
        private System.Windows.Forms.Panel pnlMeasureSep;
        private System.Windows.Forms.TextBox txtStepZ;
        private System.Windows.Forms.TextBox txtEndZ;
        private System.Windows.Forms.TextBox txtStartZ;
        private System.Windows.Forms.Label lblAxisZ;
        private System.Windows.Forms.TextBox txtStepY;
        private System.Windows.Forms.TextBox txtEndY;
        private System.Windows.Forms.TextBox txtStartY;
        private System.Windows.Forms.Label lblAxisY;
        private System.Windows.Forms.TextBox txtStepX;
        private System.Windows.Forms.TextBox txtEndX;
        private System.Windows.Forms.TextBox txtStartX;
        private System.Windows.Forms.Label lblAxisX;
        private System.Windows.Forms.Label lblHdrStep;
        private System.Windows.Forms.Label lblHdrEnd;
        private System.Windows.Forms.Label lblHdrStart;
        private System.Windows.Forms.GroupBox grpControl;
        private System.Windows.Forms.CheckBox chkObjectPoint;
        private System.Windows.Forms.CheckBox chkEncodingHole;
        private System.Windows.Forms.Label lblScanDataType;
        private System.Windows.Forms.NumericUpDown numMotionTimeout;
        private System.Windows.Forms.Label lblMotionTimeout;
        private System.Windows.Forms.NumericUpDown numSettleDelay;
        private System.Windows.Forms.Label lblSettleDelay;
        private System.Windows.Forms.NumericUpDown numOutChannel;
        private System.Windows.Forms.Label lblOutChannel;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnStopScan;
        private System.Windows.Forms.Button btnStartScan;
        private System.Windows.Forms.Button btnMeasureOnce;
        private System.Windows.Forms.Button btnDisconnect;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Label lblPosition;
        private System.Windows.Forms.Label lblState;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.DataGridView dgvResults;
        private System.Windows.Forms.ListBox lstLog;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabPageMeasurement;
        private System.Windows.Forms.TabPage tabPageFitting;
        private System.Windows.Forms.GroupBox grpFitObjectData;
        private System.Windows.Forms.Button btnBrowseObjectData;
        private System.Windows.Forms.TextBox txtFitObjectDataPath;
        private System.Windows.Forms.Label lblFitObjectData;
        private System.Windows.Forms.GroupBox grpFitHoleData;
        private System.Windows.Forms.Button btnBrowseHoleData;
        private System.Windows.Forms.TextBox txtFitHoleDataPath;
        private System.Windows.Forms.Label lblFitHoleData;
        private System.Windows.Forms.GroupBox grpFitAlgorithm;
        private System.Windows.Forms.ComboBox cmbCenterAlgorithm;
        private System.Windows.Forms.Label lblCenterAlgorithm;
        private System.Windows.Forms.GroupBox grpFitParams;
        private System.Windows.Forms.CheckBox chkFitShowFigure;
        private System.Windows.Forms.CheckBox chkFitUseHalfData;
        private System.Windows.Forms.NumericUpDown numFitKStep;
        private System.Windows.Forms.Label lblFitKStep;
        private System.Windows.Forms.NumericUpDown numFitYTolerance;
        private System.Windows.Forms.Label lblFitYTolerance;
        private System.Windows.Forms.NumericUpDown numFitExtendStartK;
        private System.Windows.Forms.Label lblFitExtendStartK;
        private System.Windows.Forms.NumericUpDown numFitDeviationThreshold;
        private System.Windows.Forms.Label lblFitDeviationThreshold;
        private System.Windows.Forms.NumericUpDown numFitNPointsRight;
        private System.Windows.Forms.Label lblFitNPointsRight;
        private System.Windows.Forms.NumericUpDown numFitNPointsLeft;
        private System.Windows.Forms.Label lblFitNPointsLeft;
        private System.Windows.Forms.NumericUpDown numFitRoundDigits;
        private System.Windows.Forms.Label lblFitRoundDigits;
        private System.Windows.Forms.NumericUpDown numFitXSplit;
        private System.Windows.Forms.Label lblFitXSplit;
        private System.Windows.Forms.NumericUpDown numFitZFilterMin;
        private System.Windows.Forms.Label lblFitZFilterMin;
        private System.Windows.Forms.GroupBox grpFitActions;
        private System.Windows.Forms.Button btnCalcDeviation;
        private System.Windows.Forms.Button btnCalcHoleCenter;
        private System.Windows.Forms.Button btnCalcObjectCenter;
        private System.Windows.Forms.GroupBox grpFitResult;
        private System.Windows.Forms.Label lblFitZDevValue;
        private System.Windows.Forms.Label lblFitYDevValue;
        private System.Windows.Forms.Label lblFitXDevValue;
        private System.Windows.Forms.Label lblFitHoleCenterValue;
        private System.Windows.Forms.Label lblFitObjectCenterValue;
        private System.Windows.Forms.Label lblFitZDev;
        private System.Windows.Forms.Label lblFitYDev;
        private System.Windows.Forms.Label lblFitXDev;
        private System.Windows.Forms.Label lblFitHoleCenter;
        private System.Windows.Forms.Label lblFitObjectCenter;
        private System.Windows.Forms.ListBox lstFitLog;
        private System.Windows.Forms.Label lblFitBridgeStatus;
    }
}
