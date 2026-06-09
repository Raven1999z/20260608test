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
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 752);
            this.Controls.Add(this.lstLog);
            this.Controls.Add(this.dgvResults);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblState);
            this.Controls.Add(this.lblPosition);
            this.Controls.Add(this.grpControl);
            this.Controls.Add(this.grpScan);
            this.Controls.Add(this.grpMove);
            this.Controls.Add(this.grpAcs);
            this.Controls.Add(this.grpKeyence);
            this.Controls.Add(this.btnSetPositionZero);
            this.MinimumSize = new System.Drawing.Size(900, 790);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "阵列编码孔测量系统";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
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
    }
}
