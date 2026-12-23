using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class Form1
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public Form1() : base()
		{
			// This call is required by the Windows Form Designer.
			InitializeComponent();
		}

		private bool _Dispose_fTerminateCalled = default;
		// Form overrides dispose to clean up the component list.
		[DebuggerNonUserCode()]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing)
			{
				if (!_Dispose_fTerminateCalled)
				{
					Form_Terminate_Renamed();
					_Dispose_fTerminateCalled = true;
				}
				if (components is not null)
				{
					components.Dispose();
				}
			}
			base.Dispose(Disposing);
		}
		// Required by the Windows Form Designer
		private System.ComponentModel.IContainer components;
		public ToolTip ToolTip1;
		public Label lblErr;
		public Label lblMemUsed;
		public Label lblChnSkip;
		public Label lblChannelsFound;
		public Label lblGroupsFound;
		public Label lblSystemsFound;
		public Label _Label9_2;
		public Label _Label9_1;
		public Label Label3;
		public Label lblOp;
		public Label Label2;
		public Label Label6;
		public Label _Label9_0;
		public PictureBox imgIOState;
		public Button cmdClose;
		public Button cmdFlash;
		public CheckBox chkSysQK;
		public CheckBox chkResume;
		public RadioButton _optWriteMode_0;
		public RadioButton _optWriteMode_1;
		public RadioButton _optWriteMode_2;
		public CheckBox chkGlobalLO;
		public CheckBox chkAnalog;
		public CheckBox chkUploadCustomSettings;
		public Button cmdClearAllSys;
		public Button cmdChkAllSys;
		public CheckedListBox lstSystems;
		public Label lblSystemsUpload;
		public GroupBox frame2;
		public Microsoft.VisualBasic.Compatibility.VB6.GroupBoxArray Frame3;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label9;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optWriteMode;
		public ToolStripMenuItem mnuScannerQKEdit;
		public ToolStripMenuItem mnuScannerCOMPort;
		public ToolStripMenuItem mnuAbort;
		public ToolStripMenuItem mnuCopyClipbaord;
		public ToolStripMenuItem mnuScanner;
		public MenuStrip MainMenu1;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			GroupBox _Frame3_0;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
			lblErr = new Label();
			lblErr.Click += new EventHandler(lblErr_Click);
			lblMemUsed = new Label();
			lblChnSkip = new Label();
			lblChannelsFound = new Label();
			lblGroupsFound = new Label();
			lblSystemsFound = new Label();
			_Label9_2 = new Label();
			_Label9_1 = new Label();
			Label3 = new Label();
			lblOp = new Label();
			Label2 = new Label();
			Label6 = new Label();
			_Label9_0 = new Label();
			imgIOState = new PictureBox();
			ToolTip1 = new ToolTip(components);
			chkResume = new CheckBox();
			chkResume.CheckStateChanged += new EventHandler(chkResume_CheckStateChanged);
			cmdChkChange = new Button();
			cmdChkChange.Click += new EventHandler(cmdChkChange_Click);
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			frame2 = new GroupBox();
			cmdSetupCom = new Button();
			cmdSetupCom.Click += new EventHandler(cmdSetupCom_Click);
			cmdFlash = new Button();
			cmdFlash.Click += new EventHandler(cmdFlash_Click);
			chkSysQK = new CheckBox();
			chkSysQK.CheckStateChanged += new EventHandler(chkSysQK_CheckStateChanged);
			_optWriteMode_0 = new RadioButton();
			_optWriteMode_1 = new RadioButton();
			_optWriteMode_2 = new RadioButton();
			chkGlobalLO = new CheckBox();
			chkGlobalLO.CheckStateChanged += new EventHandler(chkGlobalLO_CheckStateChanged);
			chkAnalog = new CheckBox();
			chkAnalog.CheckStateChanged += new EventHandler(chkAnalog_CheckStateChanged);
			chkUploadCustomSettings = new CheckBox();
			chkUploadCustomSettings.CheckStateChanged += new EventHandler(chkUploadCustomSettings_CheckStateChanged);
			cmdClearAllSys = new Button();
			cmdClearAllSys.Click += new EventHandler(cmdClearAllSys_Click);
			cmdChkAllSys = new Button();
			cmdChkAllSys.Click += new EventHandler(cmdChkAllSys_Click);
			lstSystems = new CheckedListBox();
			lblSystemsUpload = new Label();
			Frame3 = new Microsoft.VisualBasic.Compatibility.VB6.GroupBoxArray(components);
			Label9 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			optWriteMode = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			MainMenu1 = new MenuStrip();
			mnuScanner = new ToolStripMenuItem();
			mnuScannerQKEdit = new ToolStripMenuItem();
			mnuScannerQKEdit.Click += new EventHandler(mnuScannerQKEdit_Click);
			mnuScannerCOMPort = new ToolStripMenuItem();
			mnuScannerCOMPort.Click += new EventHandler(mnuScannerCOMPort_Click);
			mnuAbort = new ToolStripMenuItem();
			mnuAbort.Click += new EventHandler(mnuAbort_Click);
			mnuCopyClipbaord = new ToolStripMenuItem();
			mnuCopyClipbaord.Click += new EventHandler(mnuCopyClipbaord_Click);
			msc = new System.IO.Ports.SerialPort(components);
			_Frame3_0 = new GroupBox();
			_Frame3_0.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)imgIOState).BeginInit();
			frame2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)Frame3).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label9).BeginInit();
			((System.ComponentModel.ISupportInitialize)optWriteMode).BeginInit();
			MainMenu1.SuspendLayout();
			SuspendLayout();
			// 
			// _Frame3_0
			// 
			_Frame3_0.BackColor = SystemColors.Control;
			_Frame3_0.Controls.Add(lblErr);
			_Frame3_0.Controls.Add(lblMemUsed);
			_Frame3_0.Controls.Add(lblChnSkip);
			_Frame3_0.Controls.Add(lblChannelsFound);
			_Frame3_0.Controls.Add(lblGroupsFound);
			_Frame3_0.Controls.Add(lblSystemsFound);
			_Frame3_0.Controls.Add(_Label9_2);
			_Frame3_0.Controls.Add(_Label9_1);
			_Frame3_0.Controls.Add(Label3);
			_Frame3_0.Controls.Add(lblOp);
			_Frame3_0.Controls.Add(Label2);
			_Frame3_0.Controls.Add(Label6);
			_Frame3_0.Controls.Add(_Label9_0);
			_Frame3_0.Controls.Add(imgIOState);
			_Frame3_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Frame3_0.ForeColor = SystemColors.ControlText;
			Frame3.SetIndex(_Frame3_0, 0);
			_Frame3_0.Location = new Point(8, 268);
			_Frame3_0.Name = "_Frame3_0";
			_Frame3_0.RightToLeft = RightToLeft.No;
			_Frame3_0.Size = new Size(522, 98);
			_Frame3_0.TabIndex = 18;
			_Frame3_0.TabStop = false;
			_Frame3_0.Text = "Upload Status";
			// 
			// lblErr
			// 
			lblErr.AutoSize = true;
			lblErr.BackColor = SystemColors.Control;
			lblErr.Cursor = Cursors.Default;
			lblErr.Font = new Font("Arial", 8.25f, FontStyle.Underline, GraphicsUnit.Point, 0);
			lblErr.ForeColor = Color.Blue;
			lblErr.Location = new Point(321, 33);
			lblErr.Name = "lblErr";
			lblErr.RightToLeft = RightToLeft.No;
			lblErr.Size = new Size(13, 14);
			lblErr.TabIndex = 31;
			lblErr.Text = "0";
			// 
			// lblMemUsed
			// 
			lblMemUsed.AutoSize = true;
			lblMemUsed.BackColor = SystemColors.Control;
			lblMemUsed.Cursor = Cursors.Default;
			lblMemUsed.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblMemUsed.ForeColor = Color.Black;
			lblMemUsed.Location = new Point(321, 18);
			lblMemUsed.Name = "lblMemUsed";
			lblMemUsed.RightToLeft = RightToLeft.No;
			lblMemUsed.Size = new Size(13, 14);
			lblMemUsed.TabIndex = 30;
			lblMemUsed.Text = "0";
			// 
			// lblChnSkip
			// 
			lblChnSkip.AutoSize = true;
			lblChnSkip.BackColor = SystemColors.Control;
			lblChnSkip.Cursor = Cursors.Default;
			lblChnSkip.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblChnSkip.ForeColor = SystemColors.ControlText;
			lblChnSkip.Location = new Point(321, 48);
			lblChnSkip.Name = "lblChnSkip";
			lblChnSkip.RightToLeft = RightToLeft.No;
			lblChnSkip.Size = new Size(13, 14);
			lblChnSkip.TabIndex = 29;
			lblChnSkip.Text = "0";
			// 
			// lblChannelsFound
			// 
			lblChannelsFound.AutoSize = true;
			lblChannelsFound.BackColor = SystemColors.Control;
			lblChannelsFound.Cursor = Cursors.Default;
			lblChannelsFound.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblChannelsFound.ForeColor = SystemColors.ControlText;
			lblChannelsFound.Location = new Point(129, 48);
			lblChannelsFound.Name = "lblChannelsFound";
			lblChannelsFound.RightToLeft = RightToLeft.No;
			lblChannelsFound.Size = new Size(13, 14);
			lblChannelsFound.TabIndex = 28;
			lblChannelsFound.Text = "0";
			// 
			// lblGroupsFound
			// 
			lblGroupsFound.AutoSize = true;
			lblGroupsFound.BackColor = SystemColors.Control;
			lblGroupsFound.Cursor = Cursors.Default;
			lblGroupsFound.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblGroupsFound.ForeColor = SystemColors.ControlText;
			lblGroupsFound.Location = new Point(129, 33);
			lblGroupsFound.Name = "lblGroupsFound";
			lblGroupsFound.RightToLeft = RightToLeft.No;
			lblGroupsFound.Size = new Size(13, 14);
			lblGroupsFound.TabIndex = 27;
			lblGroupsFound.Text = "0";
			// 
			// lblSystemsFound
			// 
			lblSystemsFound.AutoSize = true;
			lblSystemsFound.BackColor = SystemColors.Control;
			lblSystemsFound.Cursor = Cursors.Default;
			lblSystemsFound.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSystemsFound.ForeColor = SystemColors.ControlText;
			lblSystemsFound.Location = new Point(129, 18);
			lblSystemsFound.Name = "lblSystemsFound";
			lblSystemsFound.RightToLeft = RightToLeft.No;
			lblSystemsFound.Size = new Size(13, 14);
			lblSystemsFound.TabIndex = 26;
			lblSystemsFound.Text = "0";
			// 
			// _Label9_2
			// 
			_Label9_2.AutoSize = true;
			_Label9_2.BackColor = SystemColors.Control;
			_Label9_2.Cursor = Cursors.Default;
			_Label9_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label9_2.ForeColor = SystemColors.ControlText;
			Label9.SetIndex(_Label9_2, 2);
			_Label9_2.Location = new Point(267, 33);
			_Label9_2.Name = "_Label9_2";
			_Label9_2.RightToLeft = RightToLeft.No;
			_Label9_2.Size = new Size(37, 14);
			_Label9_2.TabIndex = 25;
			_Label9_2.Text = "Errors";
			// 
			// _Label9_1
			// 
			_Label9_1.AutoSize = true;
			_Label9_1.BackColor = SystemColors.Control;
			_Label9_1.Cursor = Cursors.Default;
			_Label9_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label9_1.ForeColor = SystemColors.ControlText;
			Label9.SetIndex(_Label9_1, 1);
			_Label9_1.Location = new Point(267, 48);
			_Label9_1.Name = "_Label9_1";
			_Label9_1.RightToLeft = RightToLeft.No;
			_Label9_1.Size = new Size(45, 14);
			_Label9_1.TabIndex = 24;
			_Label9_1.Text = "Skipped";
			ToolTip1.SetToolTip(_Label9_1, "Channels will be skipped when they are 0Mhz, or are marked digital for an analog " + "radio");
			// 
			// Label3
			// 
			Label3.AutoSize = true;
			Label3.BackColor = SystemColors.Control;
			Label3.Cursor = Cursors.Default;
			Label3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label3.ForeColor = SystemColors.ControlText;
			Label3.Location = new Point(267, 18);
			Label3.Name = "Label3";
			Label3.RightToLeft = RightToLeft.No;
			Label3.Size = new Size(48, 14);
			Label3.TabIndex = 23;
			Label3.Text = "Mem Full";
			// 
			// lblOp
			// 
			lblOp.AutoSize = true;
			lblOp.BackColor = SystemColors.Control;
			lblOp.Cursor = Cursors.Default;
			lblOp.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblOp.ForeColor = SystemColors.ControlText;
			lblOp.Location = new Point(12, 72);
			lblOp.Name = "lblOp";
			lblOp.RightToLeft = RightToLeft.No;
			lblOp.Size = new Size(76, 14);
			lblOp.TabIndex = 22;
			lblOp.Text = "Standing By....";
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(72, 18);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(49, 14);
			Label2.TabIndex = 21;
			Label2.Text = "Systems";
			// 
			// Label6
			// 
			Label6.AutoSize = true;
			Label6.BackColor = SystemColors.Control;
			Label6.Cursor = Cursors.Default;
			Label6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label6.ForeColor = SystemColors.ControlText;
			Label6.Location = new Point(72, 33);
			Label6.Name = "Label6";
			Label6.RightToLeft = RightToLeft.No;
			Label6.Size = new Size(43, 14);
			Label6.TabIndex = 20;
			Label6.Text = "Groups";
			// 
			// _Label9_0
			// 
			_Label9_0.AutoSize = true;
			_Label9_0.BackColor = SystemColors.Control;
			_Label9_0.Cursor = Cursors.Default;
			_Label9_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label9_0.ForeColor = SystemColors.ControlText;
			Label9.SetIndex(_Label9_0, 0);
			_Label9_0.Location = new Point(72, 48);
			_Label9_0.Name = "_Label9_0";
			_Label9_0.RightToLeft = RightToLeft.No;
			_Label9_0.Size = new Size(52, 14);
			_Label9_0.TabIndex = 19;
			_Label9_0.Text = "Channels";
			// 
			// imgIOState
			// 
			imgIOState.BackColor = Color.Transparent;
			imgIOState.BackgroundImageLayout = ImageLayout.None;
			imgIOState.Cursor = Cursors.Default;
			imgIOState.Image = (Image)resources.GetObject("imgIOState.Image");
			imgIOState.Location = new Point(383, 18);
			imgIOState.Name = "imgIOState";
			imgIOState.Size = new Size(110, 67);
			imgIOState.TabIndex = 32;
			imgIOState.TabStop = false;
			// 
			// chkResume
			// 
			chkResume.BackColor = SystemColors.Control;
			chkResume.Checked = true;
			chkResume.CheckState = CheckState.Checked;
			chkResume.Cursor = Cursors.Default;
			chkResume.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkResume.ForeColor = SystemColors.ControlText;
			chkResume.Location = new Point(256, 161);
			chkResume.Name = "chkResume";
			chkResume.RightToLeft = RightToLeft.No;
			chkResume.Size = new Size(197, 17);
			chkResume.TabIndex = 14;
			chkResume.Text = "A&utomatically resume scanning";
			ToolTip1.SetToolTip(chkResume, "Leave this unchecked if you want the scanner to be left in Hold mode");
			chkResume.UseVisualStyleBackColor = true;
			// 
			// cmdChkChange
			// 
			cmdChkChange.BackColor = SystemColors.Control;
			cmdChkChange.Cursor = Cursors.Default;
			cmdChkChange.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdChkChange.ForeColor = SystemColors.ControlText;
			cmdChkChange.Location = new Point(168, 194);
			cmdChkChange.Name = "cmdChkChange";
			cmdChkChange.RightToLeft = RightToLeft.No;
			cmdChkChange.Size = new Size(65, 25);
			cmdChkChange.TabIndex = 18;
			cmdChkChange.Text = "A&uto";
			ToolTip1.SetToolTip(cmdChkChange, "Selects only systems that are newly created or changed");
			cmdChkChange.UseVisualStyleBackColor = true;
			// 
			// cmdClose
			// 
			cmdClose.BackColor = SystemColors.Control;
			cmdClose.Cursor = Cursors.Default;
			cmdClose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClose.ForeColor = SystemColors.ControlText;
			cmdClose.Location = new Point(419, 372);
			cmdClose.Name = "cmdClose";
			cmdClose.RightToLeft = RightToLeft.No;
			cmdClose.Size = new Size(105, 25);
			cmdClose.TabIndex = 9;
			cmdClose.Text = "Clo&se";
			cmdClose.UseVisualStyleBackColor = true;
			// 
			// frame2
			// 
			frame2.BackColor = SystemColors.Control;
			frame2.Controls.Add(cmdSetupCom);
			frame2.Controls.Add(cmdChkChange);
			frame2.Controls.Add(cmdFlash);
			frame2.Controls.Add(chkSysQK);
			frame2.Controls.Add(chkResume);
			frame2.Controls.Add(_optWriteMode_0);
			frame2.Controls.Add(_optWriteMode_1);
			frame2.Controls.Add(_optWriteMode_2);
			frame2.Controls.Add(chkGlobalLO);
			frame2.Controls.Add(chkAnalog);
			frame2.Controls.Add(chkUploadCustomSettings);
			frame2.Controls.Add(cmdClearAllSys);
			frame2.Controls.Add(cmdChkAllSys);
			frame2.Controls.Add(lstSystems);
			frame2.Controls.Add(lblSystemsUpload);
			frame2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			frame2.ForeColor = SystemColors.ControlText;
			frame2.Location = new Point(12, 27);
			frame2.Name = "frame2";
			frame2.RightToLeft = RightToLeft.No;
			frame2.Size = new Size(518, 241);
			frame2.TabIndex = 10;
			frame2.TabStop = false;
			frame2.Text = "Upload Settings";
			// 
			// cmdSetupCom
			// 
			cmdSetupCom.Location = new Point(256, 194);
			cmdSetupCom.Name = "cmdSetupCom";
			cmdSetupCom.Size = new Size(100, 25);
			cmdSetupCom.TabIndex = 19;
			cmdSetupCom.Text = "Setup COM Port";
			cmdSetupCom.UseVisualStyleBackColor = true;
			// 
			// cmdFlash
			// 
			cmdFlash.BackColor = SystemColors.Control;
			cmdFlash.Cursor = Cursors.Default;
			cmdFlash.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			cmdFlash.ForeColor = SystemColors.ControlText;
			cmdFlash.Location = new Point(407, 194);
			cmdFlash.Name = "cmdFlash";
			cmdFlash.RightToLeft = RightToLeft.No;
			cmdFlash.Size = new Size(105, 25);
			cmdFlash.TabIndex = 17;
			cmdFlash.Text = "Start Uploa&d";
			cmdFlash.UseVisualStyleBackColor = true;
			// 
			// chkSysQK
			// 
			chkSysQK.BackColor = SystemColors.Control;
			chkSysQK.Checked = true;
			chkSysQK.CheckState = CheckState.Checked;
			chkSysQK.Cursor = Cursors.Default;
			chkSysQK.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSysQK.ForeColor = SystemColors.ControlText;
			chkSysQK.Location = new Point(256, 144);
			chkSysQK.Name = "chkSysQK";
			chkSysQK.RightToLeft = RightToLeft.No;
			chkSysQK.Size = new Size(177, 17);
			chkSysQK.TabIndex = 16;
			chkSysQK.Text = "Send S&ystem Quick Key Status";
			chkSysQK.UseVisualStyleBackColor = true;
			// 
			// _optWriteMode_0
			// 
			_optWriteMode_0.BackColor = SystemColors.Control;
			_optWriteMode_0.Cursor = Cursors.Default;
			_optWriteMode_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optWriteMode_0.ForeColor = Color.Red;
			optWriteMode.SetIndex(_optWriteMode_0, 0);
			_optWriteMode_0.Location = new Point(256, 19);
			_optWriteMode_0.Name = "_optWriteMode_0";
			_optWriteMode_0.RightToLeft = RightToLeft.No;
			_optWriteMode_0.Size = new Size(177, 17);
			_optWriteMode_0.TabIndex = 1;
			_optWriteMode_0.TabStop = true;
			_optWriteMode_0.Text = "&Erase All Systems && Settings first";
			_optWriteMode_0.UseVisualStyleBackColor = false;
			// 
			// _optWriteMode_1
			// 
			_optWriteMode_1.BackColor = SystemColors.Control;
			_optWriteMode_1.Checked = true;
			_optWriteMode_1.Cursor = Cursors.Default;
			_optWriteMode_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optWriteMode_1.ForeColor = SystemColors.ControlText;
			optWriteMode.SetIndex(_optWriteMode_1, 1);
			_optWriteMode_1.Location = new Point(256, 33);
			_optWriteMode_1.Name = "_optWriteMode_1";
			_optWriteMode_1.RightToLeft = RightToLeft.No;
			_optWriteMode_1.Size = new Size(193, 39);
			_optWriteMode_1.TabIndex = 2;
			_optWriteMode_1.TabStop = true;
			_optWriteMode_1.Text = "&Replace any existing system by the same name, add remaining";
			_optWriteMode_1.UseVisualStyleBackColor = false;
			// 
			// _optWriteMode_2
			// 
			_optWriteMode_2.BackColor = SystemColors.Control;
			_optWriteMode_2.Cursor = Cursors.Default;
			_optWriteMode_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optWriteMode_2.ForeColor = SystemColors.ControlText;
			optWriteMode.SetIndex(_optWriteMode_2, 2);
			_optWriteMode_2.Location = new Point(256, 70);
			_optWriteMode_2.Name = "_optWriteMode_2";
			_optWriteMode_2.RightToLeft = RightToLeft.No;
			_optWriteMode_2.Size = new Size(177, 17);
			_optWriteMode_2.TabIndex = 3;
			_optWriteMode_2.TabStop = true;
			_optWriteMode_2.Text = "&Add only, do not overwrite";
			_optWriteMode_2.UseVisualStyleBackColor = false;
			// 
			// chkGlobalLO
			// 
			chkGlobalLO.BackColor = SystemColors.Control;
			chkGlobalLO.Checked = true;
			chkGlobalLO.CheckState = CheckState.Checked;
			chkGlobalLO.Cursor = Cursors.Default;
			chkGlobalLO.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkGlobalLO.ForeColor = SystemColors.ControlText;
			chkGlobalLO.Location = new Point(256, 127);
			chkGlobalLO.Name = "chkGlobalLO";
			chkGlobalLO.RightToLeft = RightToLeft.No;
			chkGlobalLO.Size = new Size(233, 17);
			chkGlobalLO.TabIndex = 6;
			chkGlobalLO.Text = "Send Global Frequency lockouts";
			chkGlobalLO.UseVisualStyleBackColor = true;
			// 
			// chkAnalog
			// 
			chkAnalog.AutoSize = true;
			chkAnalog.BackColor = SystemColors.Control;
			chkAnalog.Cursor = Cursors.Default;
			chkAnalog.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkAnalog.ForeColor = SystemColors.ControlText;
			chkAnalog.Location = new Point(256, 110);
			chkAnalog.Name = "chkAnalog";
			chkAnalog.RightToLeft = RightToLeft.No;
			chkAnalog.Size = new Size(259, 18);
			chkAnalog.TabIndex = 5;
			chkAnalog.Text = "Don't send &digital channels to an analog scanner";
			chkAnalog.UseVisualStyleBackColor = true;
			// 
			// chkUploadCustomSettings
			// 
			chkUploadCustomSettings.BackColor = SystemColors.Control;
			chkUploadCustomSettings.Checked = true;
			chkUploadCustomSettings.CheckState = CheckState.Checked;
			chkUploadCustomSettings.Cursor = Cursors.Default;
			chkUploadCustomSettings.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkUploadCustomSettings.ForeColor = SystemColors.ControlText;
			chkUploadCustomSettings.Location = new Point(256, 93);
			chkUploadCustomSettings.Name = "chkUploadCustomSettings";
			chkUploadCustomSettings.RightToLeft = RightToLeft.No;
			chkUploadCustomSettings.Size = new Size(233, 17);
			chkUploadCustomSettings.TabIndex = 4;
			chkUploadCustomSettings.Text = "&Send custom radio settings";
			chkUploadCustomSettings.UseVisualStyleBackColor = true;
			// 
			// cmdClearAllSys
			// 
			cmdClearAllSys.BackColor = SystemColors.Control;
			cmdClearAllSys.Cursor = Cursors.Default;
			cmdClearAllSys.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClearAllSys.ForeColor = SystemColors.ControlText;
			cmdClearAllSys.Location = new Point(92, 194);
			cmdClearAllSys.Name = "cmdClearAllSys";
			cmdClearAllSys.RightToLeft = RightToLeft.No;
			cmdClearAllSys.Size = new Size(65, 25);
			cmdClearAllSys.TabIndex = 8;
			cmdClearAllSys.Text = "&None";
			cmdClearAllSys.UseVisualStyleBackColor = true;
			// 
			// cmdChkAllSys
			// 
			cmdChkAllSys.BackColor = SystemColors.Control;
			cmdChkAllSys.Cursor = Cursors.Default;
			cmdChkAllSys.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdChkAllSys.ForeColor = SystemColors.ControlText;
			cmdChkAllSys.Location = new Point(16, 194);
			cmdChkAllSys.Name = "cmdChkAllSys";
			cmdChkAllSys.RightToLeft = RightToLeft.No;
			cmdChkAllSys.Size = new Size(65, 25);
			cmdChkAllSys.TabIndex = 7;
			cmdChkAllSys.Text = "A&ll";
			cmdChkAllSys.UseVisualStyleBackColor = true;
			// 
			// lstSystems
			// 
			lstSystems.BackColor = SystemColors.Window;
			lstSystems.CheckOnClick = true;
			lstSystems.Cursor = Cursors.Default;
			lstSystems.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lstSystems.ForeColor = SystemColors.WindowText;
			lstSystems.ImeMode = ImeMode.NoControl;
			lstSystems.Location = new Point(16, 33);
			lstSystems.Name = "lstSystems";
			lstSystems.RightToLeft = RightToLeft.No;
			lstSystems.Size = new Size(225, 154);
			lstSystems.TabIndex = 0;
			// 
			// lblSystemsUpload
			// 
			lblSystemsUpload.BackColor = SystemColors.Control;
			lblSystemsUpload.Cursor = Cursors.Default;
			lblSystemsUpload.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSystemsUpload.ForeColor = SystemColors.ControlText;
			lblSystemsUpload.Location = new Point(16, 16);
			lblSystemsUpload.Name = "lblSystemsUpload";
			lblSystemsUpload.RightToLeft = RightToLeft.No;
			lblSystemsUpload.Size = new Size(217, 17);
			lblSystemsUpload.TabIndex = 12;
			lblSystemsUpload.Text = "Systems to Upload:";
			// 
			// MainMenu1
			// 
			MainMenu1.Items.AddRange(new ToolStripItem[] { mnuScanner });
			MainMenu1.Location = new Point(0, 0);
			MainMenu1.Name = "MainMenu1";
			MainMenu1.Size = new Size(537, 24);
			MainMenu1.TabIndex = 20;
			// 
			// mnuScanner
			// 
			mnuScanner.DropDownItems.AddRange(new ToolStripItem[] { mnuScannerQKEdit, mnuScannerCOMPort, mnuAbort, mnuCopyClipbaord });
			mnuScanner.Name = "mnuScanner";
			mnuScanner.Size = new Size(121, 20);
			mnuScanner.Text = "&Things You Can Do";
			// 
			// mnuScannerQKEdit
			// 
			mnuScannerQKEdit.Name = "mnuScannerQKEdit";
			mnuScannerQKEdit.ShortcutKeys = Keys.F2;
			mnuScannerQKEdit.Size = new Size(264, 22);
			mnuScannerQKEdit.Text = "Open My Scanner Quick Editor...";
			// 
			// mnuScannerCOMPort
			// 
			mnuScannerCOMPort.Name = "mnuScannerCOMPort";
			mnuScannerCOMPort.ShortcutKeys = Keys.F3;
			mnuScannerCOMPort.Size = new Size(264, 22);
			mnuScannerCOMPort.Text = "Setup COM Port...";
			// 
			// mnuAbort
			// 
			mnuAbort.Name = "mnuAbort";
			mnuAbort.ShortcutKeys = Keys.Control | Keys.A;
			mnuAbort.Size = new Size(264, 22);
			mnuAbort.Text = "Abort &Current Operation";
			// 
			// mnuCopyClipbaord
			// 
			mnuCopyClipbaord.Name = "mnuCopyClipbaord";
			mnuCopyClipbaord.Size = new Size(264, 22);
			mnuCopyClipbaord.Text = "Copy &IO Log To Clipboard";
			// 
			// msc
			// 
			msc.BaudRate = 57600;
			msc.DiscardNull = true;
			msc.ParityReplace = 33;
			msc.ReadBufferSize = 512;
			msc.ReadTimeout = 4000;
			msc.ReceivedBytesThreshold = 3;
			msc.WriteBufferSize = 512;
			msc.WriteTimeout = 1000;
			// 
			// Form1
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(537, 405);
			Controls.Add(_Frame3_0);
			Controls.Add(cmdClose);
			Controls.Add(frame2);
			Controls.Add(MainMenu1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			HelpButton = true;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(10, 56);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "Form1";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Send To Scanner";
			_Frame3_0.ResumeLayout(false);
			_Frame3_0.PerformLayout();
			((System.ComponentModel.ISupportInitialize)imgIOState).EndInit();
			frame2.ResumeLayout(false);
			frame2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)Frame3).EndInit();
			((System.ComponentModel.ISupportInitialize)Label9).EndInit();
			((System.ComponentModel.ISupportInitialize)optWriteMode).EndInit();
			MainMenu1.ResumeLayout(false);
			MainMenu1.PerformLayout();
			Activated += new EventHandler(Form1_Activated);
			Load += new EventHandler(Form1_Load);
			FormClosed += new FormClosedEventHandler(Form1_FormClosed);
			ResumeLayout(false);
			PerformLayout();

		}
		public System.IO.Ports.SerialPort msc;
		public Button cmdChkChange;
		internal Button cmdSetupCom;
		#endregion
	}
}