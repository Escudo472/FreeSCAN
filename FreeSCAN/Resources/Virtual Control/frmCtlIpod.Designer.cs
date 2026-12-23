using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmCtlIpod
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmCtlIpod() : base()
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
		public PictureBox _picBatt_1;
		public PictureBox _picSigLvl_4;
		public PictureBox _picSigLvl_3;
		public PictureBox _picSigLvl_2;
		public PictureBox _picSigLvl_1;
		public PictureBox _picSigLvl_0;
		public PictureBox _picBatt_3;
		public PictureBox _picBatt_2;
		public PictureBox _picBatt_0;
		public Button cmdStopCom;
		public Button cmdLink;
		public Button cmdClose;
		public Timer DispTimer;
		public PictureBox picPause;
		public PictureBox picDownArrow;
		public PictureBox picUpArrow;
		public PictureBox picLowBatt;
		public PictureBox PicLEDON;
		public PictureBox PicCC;
		public PictureBox _imgKey_10;
		public Label _lblDisp_1;
		public PictureBox _imgKey_17;
		public PictureBox _imgKey_18;
		public PictureBox _imgKey_16;
		public PictureBox _imgKey_11;
		public PictureBox _imgKey_19;
		public Label _lblDisp_7;
		public Label _lblDisp_6;
		public Label _lblDisp_0;
		public Label lblLO;
		public Label _lblDisp_5;
		public Label _lblDisp_4;
		public Label _lblDisp_2;
		public Label _lblDisp_3;
		public Label _lblDisp_8;
		public Panel picIpod;
		public FontDialog CommonDialogFont;
		public ColorDialog CommonDialogColor;
		public Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray imgKey;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblDisp;
		public Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray mnuQK;
		public Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray picBatt;
		public Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray picSigLvl;
		public ToolStripMenuItem mnuEditJump;
		public ToolStripMenuItem _mnuQK_0;
		public ToolStripMenuItem _mnuQK_1;
		public ToolStripMenuItem _mnuQK_2;
		public ToolStripMenuItem _mnuQK_3;
		public ToolStripMenuItem _mnuQK_4;
		public ToolStripMenuItem _mnuQK_5;
		public ToolStripMenuItem _mnuQK_6;
		public ToolStripMenuItem _mnuQK_7;
		public ToolStripMenuItem _mnuQK_8;
		public ToolStripMenuItem _mnuQK_9;
		public ToolStripMenuItem mnuEditQK;
		public ToolStripMenuItem mnuEnableLog;
		public ToolStripMenuItem mnuViewLog;
		public ToolStripMenuItem mnuEditLO;
		public ToolStripMenuItem mnuEditEstLink;
		public ToolStripMenuItem mnuEditStopLink;
		public ToolStripMenuItem mnuEditFont;
		public ToolStripMenuItem mnuEditFontCOlour;
		public ToolStripMenuItem mnuEditF;
		public ToolStripMenuItem mnuEditExit;
		public ToolStripMenuItem mnuEdit;
		public MenuStrip MainMenu1;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCtlIpod));
			ToolTip1 = new ToolTip(components);
			_imgKey_10 = new PictureBox();
			_imgKey_11 = new PictureBox();
			_picBatt_1 = new PictureBox();
			_picSigLvl_4 = new PictureBox();
			_picSigLvl_3 = new PictureBox();
			_picSigLvl_2 = new PictureBox();
			_picSigLvl_1 = new PictureBox();
			_picSigLvl_0 = new PictureBox();
			_picBatt_3 = new PictureBox();
			_picBatt_2 = new PictureBox();
			_picBatt_0 = new PictureBox();
			cmdStopCom = new Button();
			cmdStopCom.Click += new EventHandler(cmdStopCom_Click);
			cmdLink = new Button();
			cmdLink.Click += new EventHandler(cmdLink_Click);
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			DispTimer = new Timer(components);
			picIpod = new Panel();
			mnuCon = new ContextMenuStrip(components);
			JumpToolStripMenuItem = new ToolStripMenuItem();
			JumpToolStripMenuItem.Click += new EventHandler(JumpToolStripMenuItem_Click);
			QuickKeyToolStripMenuItem = new ToolStripMenuItem();
			QK0 = new ToolStripMenuItem();
			QK0.Click += new EventHandler(QK0_Click);
			QK1 = new ToolStripMenuItem();
			QK1.Click += new EventHandler(QK1_Click);
			QK2 = new ToolStripMenuItem();
			QK2.Click += new EventHandler(QK2_Click);
			QK3 = new ToolStripMenuItem();
			QK3.Click += new EventHandler(QK3_Click);
			QK4 = new ToolStripMenuItem();
			QK4.Click += new EventHandler(QK4_Click);
			Qk5 = new ToolStripMenuItem();
			Qk5.Click += new EventHandler(Qk5_Click);
			QK6 = new ToolStripMenuItem();
			QK6.Click += new EventHandler(QK6_Click);
			QK7 = new ToolStripMenuItem();
			QK7.Click += new EventHandler(QK7_Click);
			QK8 = new ToolStripMenuItem();
			QK8.Click += new EventHandler(QK8_Click);
			QK9 = new ToolStripMenuItem();
			QK9.Click += new EventHandler(QK9_Click);
			EnableLoggingToolStripMenuItem = new ToolStripMenuItem();
			EnableLoggingToolStripMenuItem.Click += new EventHandler(EnableLoggingToolStripMenuItem_Click);
			OpenLogWindowToolStripMenuItem = new ToolStripMenuItem();
			OpenLogWindowToolStripMenuItem.Click += new EventHandler(OpenLogWindowToolStripMenuItem_Click);
			LockoutToolStripMenuItem = new ToolStripMenuItem();
			LockoutToolStripMenuItem.Click += new EventHandler(LockoutToolStripMenuItem_Click);
			EstablishLinkToolStripMenuItem = new ToolStripMenuItem();
			EstablishLinkToolStripMenuItem.Click += new EventHandler(EstablishLinkToolStripMenuItem_Click);
			DisableLinkToolStripMenuItem = new ToolStripMenuItem();
			DisableLinkToolStripMenuItem.Click += new EventHandler(DisableLinkToolStripMenuItem_Click);
			OpacityToolStripMenuItem = new ToolStripMenuItem();
			ToolStripMenuItem2 = new ToolStripMenuItem();
			ToolStripMenuItem2.Click += new EventHandler(ToolStripMenuItem2_Click);
			ToolStripMenuItem3 = new ToolStripMenuItem();
			ToolStripMenuItem3.Click += new EventHandler(ToolStripMenuItem3_Click);
			ToolStripMenuItem4 = new ToolStripMenuItem();
			ToolStripMenuItem4.Click += new EventHandler(ToolStripMenuItem4_Click);
			ToolStripMenuItem5 = new ToolStripMenuItem();
			ToolStripMenuItem5.Click += new EventHandler(ToolStripMenuItem5_Click);
			AlwaysOnTopToolStripMenuItem = new ToolStripMenuItem();
			AlwaysOnTopToolStripMenuItem.Click += new EventHandler(AlwaysOnTopToolStripMenuItem_Click);
			FontToolStripMenuItem = new ToolStripMenuItem();
			ChooseFontToolStripMenuItem = new ToolStripMenuItem();
			ChooseFontToolStripMenuItem.Click += new EventHandler(ChooseFontToolStripMenuItem_Click);
			FontColourToolStripMenuItem = new ToolStripMenuItem();
			FontColourToolStripMenuItem.Click += new EventHandler(FontColourToolStripMenuItem_Click);
			ExitToolStripMenuItem = new ToolStripMenuItem();
			picPause = new PictureBox();
			picDownArrow = new PictureBox();
			picUpArrow = new PictureBox();
			picLowBatt = new PictureBox();
			PicLEDON = new PictureBox();
			PicCC = new PictureBox();
			_lblDisp_1 = new Label();
			_imgKey_17 = new PictureBox();
			_imgKey_18 = new PictureBox();
			_imgKey_16 = new PictureBox();
			_imgKey_19 = new PictureBox();
			_lblDisp_7 = new Label();
			_lblDisp_6 = new Label();
			_lblDisp_0 = new Label();
			lblLO = new Label();
			_lblDisp_5 = new Label();
			_lblDisp_4 = new Label();
			_lblDisp_2 = new Label();
			_lblDisp_3 = new Label();
			_lblDisp_8 = new Label();
			CommonDialogFont = new FontDialog();
			CommonDialogColor = new ColorDialog();
			imgKey = new Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray(components);
			imgKey.Click += new EventHandler(imgKey_Click);
			imgKey.MouseDown += new MouseEventHandler(imgKey_MouseDown);
			imgKey.MouseUp += new MouseEventHandler(imgKey_MouseUp);
			lblDisp = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			mnuQK = new Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray(components);
			mnuQK.Click += new EventHandler(mnuQK_Click);
			_mnuQK_0 = new ToolStripMenuItem();
			_mnuQK_1 = new ToolStripMenuItem();
			_mnuQK_2 = new ToolStripMenuItem();
			_mnuQK_3 = new ToolStripMenuItem();
			_mnuQK_4 = new ToolStripMenuItem();
			_mnuQK_5 = new ToolStripMenuItem();
			_mnuQK_6 = new ToolStripMenuItem();
			_mnuQK_7 = new ToolStripMenuItem();
			_mnuQK_8 = new ToolStripMenuItem();
			_mnuQK_9 = new ToolStripMenuItem();
			picBatt = new Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray(components);
			picSigLvl = new Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray(components);
			MainMenu1 = new MenuStrip();
			MainMenu1.ItemClicked += new ToolStripItemClickedEventHandler(MainMenu1_ItemClicked);
			mnuEdit = new ToolStripMenuItem();
			mnuEditJump = new ToolStripMenuItem();
			mnuEditQK = new ToolStripMenuItem();
			mnuEnableLog = new ToolStripMenuItem();
			mnuViewLog = new ToolStripMenuItem();
			mnuEditLO = new ToolStripMenuItem();
			mnuEditEstLink = new ToolStripMenuItem();
			mnuEditStopLink = new ToolStripMenuItem();
			mnuEditF = new ToolStripMenuItem();
			mnuEditFont = new ToolStripMenuItem();
			mnuEditFontCOlour = new ToolStripMenuItem();
			mnuEditExit = new ToolStripMenuItem();
			mnuEditExit.Click += new EventHandler(mnuEditExit_Click);
			FontDialog1 = new FontDialog();
			SetupAudioRecordingToolStripMenuItem = new ToolStripMenuItem();
			SetupAudioRecordingToolStripMenuItem.Click += new EventHandler(SetupAudioRecordingToolStripMenuItem_Click);
			((System.ComponentModel.ISupportInitialize)_imgKey_10).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_11).BeginInit();
			((System.ComponentModel.ISupportInitialize)_picBatt_1).BeginInit();
			((System.ComponentModel.ISupportInitialize)_picSigLvl_4).BeginInit();
			((System.ComponentModel.ISupportInitialize)_picSigLvl_3).BeginInit();
			((System.ComponentModel.ISupportInitialize)_picSigLvl_2).BeginInit();
			((System.ComponentModel.ISupportInitialize)_picSigLvl_1).BeginInit();
			((System.ComponentModel.ISupportInitialize)_picSigLvl_0).BeginInit();
			((System.ComponentModel.ISupportInitialize)_picBatt_3).BeginInit();
			((System.ComponentModel.ISupportInitialize)_picBatt_2).BeginInit();
			((System.ComponentModel.ISupportInitialize)_picBatt_0).BeginInit();
			picIpod.SuspendLayout();
			mnuCon.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)picPause).BeginInit();
			((System.ComponentModel.ISupportInitialize)picDownArrow).BeginInit();
			((System.ComponentModel.ISupportInitialize)picUpArrow).BeginInit();
			((System.ComponentModel.ISupportInitialize)picLowBatt).BeginInit();
			((System.ComponentModel.ISupportInitialize)PicLEDON).BeginInit();
			((System.ComponentModel.ISupportInitialize)PicCC).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_17).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_18).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_16).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_19).BeginInit();
			((System.ComponentModel.ISupportInitialize)imgKey).BeginInit();
			((System.ComponentModel.ISupportInitialize)lblDisp).BeginInit();
			((System.ComponentModel.ISupportInitialize)mnuQK).BeginInit();
			((System.ComponentModel.ISupportInitialize)picBatt).BeginInit();
			((System.ComponentModel.ISupportInitialize)picSigLvl).BeginInit();
			MainMenu1.SuspendLayout();
			SuspendLayout();
			// 
			// _imgKey_10
			// 
			_imgKey_10.BackColor = Color.Transparent;
			_imgKey_10.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_10, 10);
			_imgKey_10.Location = new Point(164, 370);
			_imgKey_10.Name = "_imgKey_10";
			_imgKey_10.Size = new Size(35, 33);
			_imgKey_10.TabIndex = 29;
			_imgKey_10.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_10, "Hold");
			// 
			// _imgKey_11
			// 
			_imgKey_11.BackColor = Color.Transparent;
			_imgKey_11.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_11, 11);
			_imgKey_11.Location = new Point(128, 370);
			_imgKey_11.Name = "_imgKey_11";
			_imgKey_11.Size = new Size(34, 33);
			_imgKey_11.TabIndex = 33;
			_imgKey_11.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_11, "Scan");
			// 
			// _picBatt_1
			// 
			_picBatt_1.BackColor = SystemColors.Window;
			_picBatt_1.Cursor = Cursors.Default;
			_picBatt_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_picBatt_1.ForeColor = SystemColors.WindowText;
			_picBatt_1.Image = (Image)resources.GetObject("_picBatt_1.Image");
			picBatt.SetIndex(_picBatt_1, 1);
			_picBatt_1.Location = new Point(257, 33);
			_picBatt_1.Name = "_picBatt_1";
			_picBatt_1.RightToLeft = RightToLeft.No;
			_picBatt_1.Size = new Size(29, 17);
			_picBatt_1.SizeMode = PictureBoxSizeMode.AutoSize;
			_picBatt_1.TabIndex = 20;
			_picBatt_1.TabStop = false;
			// 
			// _picSigLvl_4
			// 
			_picSigLvl_4.BackColor = SystemColors.Window;
			_picSigLvl_4.Cursor = Cursors.Default;
			_picSigLvl_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_picSigLvl_4.ForeColor = SystemColors.WindowText;
			_picSigLvl_4.Image = (Image)resources.GetObject("_picSigLvl_4.Image");
			picSigLvl.SetIndex(_picSigLvl_4, 4);
			_picSigLvl_4.Location = new Point(85, 35);
			_picSigLvl_4.Name = "_picSigLvl_4";
			_picSigLvl_4.RightToLeft = RightToLeft.No;
			_picSigLvl_4.Size = new Size(24, 15);
			_picSigLvl_4.SizeMode = PictureBoxSizeMode.AutoSize;
			_picSigLvl_4.TabIndex = 27;
			_picSigLvl_4.TabStop = false;
			_picSigLvl_4.Visible = false;
			// 
			// _picSigLvl_3
			// 
			_picSigLvl_3.BackColor = SystemColors.Window;
			_picSigLvl_3.Cursor = Cursors.Default;
			_picSigLvl_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_picSigLvl_3.ForeColor = SystemColors.WindowText;
			_picSigLvl_3.Image = (Image)resources.GetObject("_picSigLvl_3.Image");
			picSigLvl.SetIndex(_picSigLvl_3, 3);
			_picSigLvl_3.Location = new Point(85, 35);
			_picSigLvl_3.Name = "_picSigLvl_3";
			_picSigLvl_3.RightToLeft = RightToLeft.No;
			_picSigLvl_3.Size = new Size(22, 15);
			_picSigLvl_3.SizeMode = PictureBoxSizeMode.AutoSize;
			_picSigLvl_3.TabIndex = 26;
			_picSigLvl_3.TabStop = false;
			// 
			// _picSigLvl_2
			// 
			_picSigLvl_2.BackColor = SystemColors.Window;
			_picSigLvl_2.Cursor = Cursors.Default;
			_picSigLvl_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_picSigLvl_2.ForeColor = SystemColors.WindowText;
			_picSigLvl_2.Image = (Image)resources.GetObject("_picSigLvl_2.Image");
			picSigLvl.SetIndex(_picSigLvl_2, 2);
			_picSigLvl_2.Location = new Point(85, 35);
			_picSigLvl_2.Name = "_picSigLvl_2";
			_picSigLvl_2.RightToLeft = RightToLeft.No;
			_picSigLvl_2.Size = new Size(22, 15);
			_picSigLvl_2.SizeMode = PictureBoxSizeMode.AutoSize;
			_picSigLvl_2.TabIndex = 25;
			_picSigLvl_2.TabStop = false;
			// 
			// _picSigLvl_1
			// 
			_picSigLvl_1.BackColor = SystemColors.Window;
			_picSigLvl_1.Cursor = Cursors.Default;
			_picSigLvl_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_picSigLvl_1.ForeColor = SystemColors.WindowText;
			_picSigLvl_1.Image = (Image)resources.GetObject("_picSigLvl_1.Image");
			picSigLvl.SetIndex(_picSigLvl_1, 1);
			_picSigLvl_1.Location = new Point(85, 35);
			_picSigLvl_1.Name = "_picSigLvl_1";
			_picSigLvl_1.RightToLeft = RightToLeft.No;
			_picSigLvl_1.Size = new Size(22, 15);
			_picSigLvl_1.SizeMode = PictureBoxSizeMode.AutoSize;
			_picSigLvl_1.TabIndex = 24;
			_picSigLvl_1.TabStop = false;
			// 
			// _picSigLvl_0
			// 
			_picSigLvl_0.BackColor = SystemColors.Window;
			_picSigLvl_0.Cursor = Cursors.Default;
			_picSigLvl_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_picSigLvl_0.ForeColor = SystemColors.WindowText;
			_picSigLvl_0.Image = (Image)resources.GetObject("_picSigLvl_0.Image");
			picSigLvl.SetIndex(_picSigLvl_0, 0);
			_picSigLvl_0.Location = new Point(85, 35);
			_picSigLvl_0.Name = "_picSigLvl_0";
			_picSigLvl_0.RightToLeft = RightToLeft.No;
			_picSigLvl_0.Size = new Size(22, 15);
			_picSigLvl_0.SizeMode = PictureBoxSizeMode.AutoSize;
			_picSigLvl_0.TabIndex = 23;
			_picSigLvl_0.TabStop = false;
			// 
			// _picBatt_3
			// 
			_picBatt_3.BackColor = SystemColors.Window;
			_picBatt_3.Cursor = Cursors.Default;
			_picBatt_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_picBatt_3.ForeColor = SystemColors.WindowText;
			_picBatt_3.Image = (Image)resources.GetObject("_picBatt_3.Image");
			picBatt.SetIndex(_picBatt_3, 3);
			_picBatt_3.Location = new Point(257, 33);
			_picBatt_3.Name = "_picBatt_3";
			_picBatt_3.RightToLeft = RightToLeft.No;
			_picBatt_3.Size = new Size(29, 17);
			_picBatt_3.SizeMode = PictureBoxSizeMode.AutoSize;
			_picBatt_3.TabIndex = 22;
			_picBatt_3.TabStop = false;
			// 
			// _picBatt_2
			// 
			_picBatt_2.BackColor = SystemColors.Window;
			_picBatt_2.Cursor = Cursors.Default;
			_picBatt_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_picBatt_2.ForeColor = SystemColors.WindowText;
			_picBatt_2.Image = (Image)resources.GetObject("_picBatt_2.Image");
			picBatt.SetIndex(_picBatt_2, 2);
			_picBatt_2.Location = new Point(257, 33);
			_picBatt_2.Name = "_picBatt_2";
			_picBatt_2.RightToLeft = RightToLeft.No;
			_picBatt_2.Size = new Size(29, 17);
			_picBatt_2.SizeMode = PictureBoxSizeMode.AutoSize;
			_picBatt_2.TabIndex = 21;
			_picBatt_2.TabStop = false;
			// 
			// _picBatt_0
			// 
			_picBatt_0.BackColor = SystemColors.Window;
			_picBatt_0.Cursor = Cursors.Default;
			_picBatt_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_picBatt_0.ForeColor = SystemColors.WindowText;
			_picBatt_0.Image = (Image)resources.GetObject("_picBatt_0.Image");
			picBatt.SetIndex(_picBatt_0, 0);
			_picBatt_0.Location = new Point(257, 33);
			_picBatt_0.Name = "_picBatt_0";
			_picBatt_0.RightToLeft = RightToLeft.No;
			_picBatt_0.Size = new Size(29, 17);
			_picBatt_0.SizeMode = PictureBoxSizeMode.AutoSize;
			_picBatt_0.TabIndex = 19;
			_picBatt_0.TabStop = false;
			// 
			// cmdStopCom
			// 
			cmdStopCom.BackColor = Color.FromArgb(181, 194, 182);
			cmdStopCom.Cursor = Cursors.Default;
			cmdStopCom.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdStopCom.ForeColor = SystemColors.ControlText;
			cmdStopCom.Location = new Point(348, 104);
			cmdStopCom.Name = "cmdStopCom";
			cmdStopCom.RightToLeft = RightToLeft.No;
			cmdStopCom.Size = new Size(69, 25);
			cmdStopCom.TabIndex = 15;
			cmdStopCom.Text = "&Stop";
			cmdStopCom.UseVisualStyleBackColor = true;
			cmdStopCom.Visible = false;
			// 
			// cmdLink
			// 
			cmdLink.BackColor = Color.FromArgb(181, 194, 182);
			cmdLink.Cursor = Cursors.Default;
			cmdLink.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdLink.ForeColor = SystemColors.ControlText;
			cmdLink.Location = new Point(424, 104);
			cmdLink.Name = "cmdLink";
			cmdLink.RightToLeft = RightToLeft.No;
			cmdLink.Size = new Size(69, 25);
			cmdLink.TabIndex = 14;
			cmdLink.Text = "Re&Link";
			cmdLink.UseVisualStyleBackColor = true;
			cmdLink.Visible = false;
			// 
			// cmdClose
			// 
			cmdClose.BackColor = Color.FromArgb(181, 194, 182);
			cmdClose.Cursor = Cursors.Default;
			cmdClose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClose.ForeColor = SystemColors.ControlText;
			cmdClose.Location = new Point(499, 104);
			cmdClose.Name = "cmdClose";
			cmdClose.RightToLeft = RightToLeft.No;
			cmdClose.Size = new Size(69, 25);
			cmdClose.TabIndex = 13;
			cmdClose.Text = "C&lose";
			cmdClose.UseVisualStyleBackColor = true;
			cmdClose.Visible = false;
			// 
			// DispTimer
			// 
			DispTimer.Enabled = true;
			DispTimer.Interval = 25;
			// 
			// picIpod
			// 
			picIpod.BackColor = SystemColors.Window;
			picIpod.BackgroundImage = (Image)resources.GetObject("picIpod.BackgroundImage");
			picIpod.ContextMenuStrip = mnuCon;
			picIpod.Controls.Add(picPause);
			picIpod.Controls.Add(picDownArrow);
			picIpod.Controls.Add(picUpArrow);
			picIpod.Controls.Add(picLowBatt);
			picIpod.Controls.Add(PicLEDON);
			picIpod.Controls.Add(PicCC);
			picIpod.Controls.Add(_imgKey_10);
			picIpod.Controls.Add(_lblDisp_1);
			picIpod.Controls.Add(_imgKey_17);
			picIpod.Controls.Add(_imgKey_18);
			picIpod.Controls.Add(_imgKey_16);
			picIpod.Controls.Add(_imgKey_11);
			picIpod.Controls.Add(_imgKey_19);
			picIpod.Controls.Add(_lblDisp_7);
			picIpod.Controls.Add(_lblDisp_6);
			picIpod.Controls.Add(_lblDisp_0);
			picIpod.Controls.Add(lblLO);
			picIpod.Controls.Add(_lblDisp_5);
			picIpod.Controls.Add(_lblDisp_4);
			picIpod.Controls.Add(_lblDisp_2);
			picIpod.Controls.Add(_lblDisp_3);
			picIpod.Controls.Add(_lblDisp_8);
			picIpod.Cursor = Cursors.Default;
			picIpod.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picIpod.ForeColor = SystemColors.WindowText;
			picIpod.Location = new Point(1, 0);
			picIpod.Name = "picIpod";
			picIpod.RightToLeft = RightToLeft.No;
			picIpod.Size = new Size(325, 440);
			picIpod.TabIndex = 0;
			picIpod.TabStop = true;
			// 
			// mnuCon
			// 
			mnuCon.Items.AddRange(new ToolStripItem[] { JumpToolStripMenuItem, SetupAudioRecordingToolStripMenuItem, QuickKeyToolStripMenuItem, EnableLoggingToolStripMenuItem, OpenLogWindowToolStripMenuItem, LockoutToolStripMenuItem, EstablishLinkToolStripMenuItem, DisableLinkToolStripMenuItem, OpacityToolStripMenuItem, AlwaysOnTopToolStripMenuItem, FontToolStripMenuItem, ExitToolStripMenuItem });
			mnuCon.Name = "mnuCon";
			mnuCon.Size = new Size(206, 290);
			// 
			// JumpToolStripMenuItem
			// 
			JumpToolStripMenuItem.Name = "JumpToolStripMenuItem";
			JumpToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.J;
			JumpToolStripMenuItem.Size = new Size(182, 22);
			JumpToolStripMenuItem.Text = "&Jump...";
			// 
			// QuickKeyToolStripMenuItem
			// 
			QuickKeyToolStripMenuItem.DisplayStyle = ToolStripItemDisplayStyle.Text;
			QuickKeyToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { QK0, QK1, QK2, QK3, QK4, Qk5, QK6, QK7, QK8, QK9 });
			QuickKeyToolStripMenuItem.Name = "QuickKeyToolStripMenuItem";
			QuickKeyToolStripMenuItem.Size = new Size(182, 22);
			QuickKeyToolStripMenuItem.Text = "Quick Key";
			// 
			// QK0
			// 
			QK0.Name = "QK0";
			QK0.Size = new Size(80, 22);
			QK0.Text = "0";
			// 
			// QK1
			// 
			QK1.Name = "QK1";
			QK1.Size = new Size(80, 22);
			QK1.Text = "1";
			// 
			// QK2
			// 
			QK2.Name = "QK2";
			QK2.Size = new Size(80, 22);
			QK2.Text = "2";
			// 
			// QK3
			// 
			QK3.Name = "QK3";
			QK3.Size = new Size(80, 22);
			QK3.Text = "3";
			// 
			// QK4
			// 
			QK4.Name = "QK4";
			QK4.Size = new Size(80, 22);
			QK4.Text = "4";
			// 
			// Qk5
			// 
			Qk5.Name = "Qk5";
			Qk5.Size = new Size(80, 22);
			Qk5.Text = "5";
			// 
			// QK6
			// 
			QK6.Name = "QK6";
			QK6.Size = new Size(80, 22);
			QK6.Text = "6";
			// 
			// QK7
			// 
			QK7.Name = "QK7";
			QK7.Size = new Size(80, 22);
			QK7.Text = "7";
			// 
			// QK8
			// 
			QK8.Name = "QK8";
			QK8.Size = new Size(80, 22);
			QK8.Text = "8";
			// 
			// QK9
			// 
			QK9.Name = "QK9";
			QK9.Size = new Size(80, 22);
			QK9.Text = "9";
			// 
			// EnableLoggingToolStripMenuItem
			// 
			EnableLoggingToolStripMenuItem.Name = "EnableLoggingToolStripMenuItem";
			EnableLoggingToolStripMenuItem.Size = new Size(182, 22);
			EnableLoggingToolStripMenuItem.Text = "&Enable Logging";
			// 
			// OpenLogWindowToolStripMenuItem
			// 
			OpenLogWindowToolStripMenuItem.Name = "OpenLogWindowToolStripMenuItem";
			OpenLogWindowToolStripMenuItem.Size = new Size(182, 22);
			OpenLogWindowToolStripMenuItem.Text = "Open Log Window...";
			// 
			// LockoutToolStripMenuItem
			// 
			LockoutToolStripMenuItem.Name = "LockoutToolStripMenuItem";
			LockoutToolStripMenuItem.Size = new Size(182, 22);
			LockoutToolStripMenuItem.Text = "Lockout";
			// 
			// EstablishLinkToolStripMenuItem
			// 
			EstablishLinkToolStripMenuItem.Name = "EstablishLinkToolStripMenuItem";
			EstablishLinkToolStripMenuItem.Size = new Size(182, 22);
			EstablishLinkToolStripMenuItem.Text = "Establish Link";
			// 
			// DisableLinkToolStripMenuItem
			// 
			DisableLinkToolStripMenuItem.Name = "DisableLinkToolStripMenuItem";
			DisableLinkToolStripMenuItem.Size = new Size(182, 22);
			DisableLinkToolStripMenuItem.Text = "Disable Link";
			// 
			// OpacityToolStripMenuItem
			// 
			OpacityToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ToolStripMenuItem2, ToolStripMenuItem3, ToolStripMenuItem4, ToolStripMenuItem5 });
			OpacityToolStripMenuItem.Name = "OpacityToolStripMenuItem";
			OpacityToolStripMenuItem.Size = new Size(182, 22);
			OpacityToolStripMenuItem.Text = "Opacity";
			// 
			// ToolStripMenuItem2
			// 
			ToolStripMenuItem2.Name = "ToolStripMenuItem2";
			ToolStripMenuItem2.ShortcutKeys = Keys.F1;
			ToolStripMenuItem2.Size = new Size(121, 22);
			ToolStripMenuItem2.Text = "100%";
			// 
			// ToolStripMenuItem3
			// 
			ToolStripMenuItem3.Name = "ToolStripMenuItem3";
			ToolStripMenuItem3.ShortcutKeys = Keys.F2;
			ToolStripMenuItem3.Size = new Size(121, 22);
			ToolStripMenuItem3.Text = "75%";
			// 
			// ToolStripMenuItem4
			// 
			ToolStripMenuItem4.Name = "ToolStripMenuItem4";
			ToolStripMenuItem4.ShortcutKeys = Keys.F3;
			ToolStripMenuItem4.Size = new Size(121, 22);
			ToolStripMenuItem4.Text = "50%";
			// 
			// ToolStripMenuItem5
			// 
			ToolStripMenuItem5.Name = "ToolStripMenuItem5";
			ToolStripMenuItem5.ShortcutKeys = Keys.F4;
			ToolStripMenuItem5.Size = new Size(121, 22);
			ToolStripMenuItem5.Text = "25%";
			// 
			// AlwaysOnTopToolStripMenuItem
			// 
			AlwaysOnTopToolStripMenuItem.Name = "AlwaysOnTopToolStripMenuItem";
			AlwaysOnTopToolStripMenuItem.Size = new Size(182, 22);
			AlwaysOnTopToolStripMenuItem.Text = "Always On Top";
			// 
			// FontToolStripMenuItem
			// 
			FontToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ChooseFontToolStripMenuItem, FontColourToolStripMenuItem });
			FontToolStripMenuItem.Name = "FontToolStripMenuItem";
			FontToolStripMenuItem.Size = new Size(182, 22);
			FontToolStripMenuItem.Text = "&Font";
			// 
			// ChooseFontToolStripMenuItem
			// 
			ChooseFontToolStripMenuItem.Name = "ChooseFontToolStripMenuItem";
			ChooseFontToolStripMenuItem.Size = new Size(150, 22);
			ChooseFontToolStripMenuItem.Text = "Choose Font...";
			// 
			// FontColourToolStripMenuItem
			// 
			FontColourToolStripMenuItem.Name = "FontColourToolStripMenuItem";
			FontColourToolStripMenuItem.Size = new Size(150, 22);
			FontColourToolStripMenuItem.Text = "Font Colour...";
			// 
			// ExitToolStripMenuItem
			// 
			ExitToolStripMenuItem.Name = "ExitToolStripMenuItem";
			ExitToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.X;
			ExitToolStripMenuItem.Size = new Size(182, 22);
			ExitToolStripMenuItem.Text = "E&xit";
			// 
			// picPause
			// 
			picPause.BackColor = SystemColors.Control;
			picPause.Cursor = Cursors.Default;
			picPause.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picPause.ForeColor = SystemColors.ControlText;
			picPause.Image = (Image)resources.GetObject("picPause.Image");
			picPause.Location = new Point(56, 35);
			picPause.Name = "picPause";
			picPause.RightToLeft = RightToLeft.No;
			picPause.Size = new Size(22, 15);
			picPause.SizeMode = PictureBoxSizeMode.AutoSize;
			picPause.TabIndex = 28;
			picPause.TabStop = false;
			// 
			// picDownArrow
			// 
			picDownArrow.BackColor = SystemColors.Window;
			picDownArrow.Cursor = Cursors.Default;
			picDownArrow.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picDownArrow.ForeColor = SystemColors.WindowText;
			picDownArrow.Image = (Image)resources.GetObject("picDownArrow.Image");
			picDownArrow.Location = new Point(233, 57);
			picDownArrow.Name = "picDownArrow";
			picDownArrow.RightToLeft = RightToLeft.No;
			picDownArrow.Size = new Size(13, 18);
			picDownArrow.SizeMode = PictureBoxSizeMode.AutoSize;
			picDownArrow.TabIndex = 17;
			picDownArrow.TabStop = false;
			picDownArrow.Visible = false;
			// 
			// picUpArrow
			// 
			picUpArrow.BackColor = SystemColors.Window;
			picUpArrow.Cursor = Cursors.Default;
			picUpArrow.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picUpArrow.ForeColor = SystemColors.WindowText;
			picUpArrow.Image = (Image)resources.GetObject("picUpArrow.Image");
			picUpArrow.Location = new Point(249, 57);
			picUpArrow.Name = "picUpArrow";
			picUpArrow.RightToLeft = RightToLeft.No;
			picUpArrow.Size = new Size(13, 18);
			picUpArrow.SizeMode = PictureBoxSizeMode.AutoSize;
			picUpArrow.TabIndex = 16;
			picUpArrow.TabStop = false;
			picUpArrow.Visible = false;
			// 
			// picLowBatt
			// 
			picLowBatt.BackColor = SystemColors.Control;
			picLowBatt.Cursor = Cursors.Default;
			picLowBatt.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picLowBatt.ForeColor = SystemColors.ControlText;
			picLowBatt.Image = (Image)resources.GetObject("picLowBatt.Image");
			picLowBatt.Location = new Point(253, 33);
			picLowBatt.Name = "picLowBatt";
			picLowBatt.RightToLeft = RightToLeft.No;
			picLowBatt.Size = new Size(29, 17);
			picLowBatt.SizeMode = PictureBoxSizeMode.AutoSize;
			picLowBatt.TabIndex = 3;
			picLowBatt.TabStop = false;
			picLowBatt.Visible = false;
			// 
			// PicLEDON
			// 
			PicLEDON.BackColor = SystemColors.Window;
			PicLEDON.Cursor = Cursors.Default;
			PicLEDON.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			PicLEDON.ForeColor = Color.Black;
			PicLEDON.Image = (Image)resources.GetObject("PicLEDON.Image");
			PicLEDON.Location = new Point(42, 35);
			PicLEDON.Name = "PicLEDON";
			PicLEDON.RightToLeft = RightToLeft.No;
			PicLEDON.Size = new Size(21, 15);
			PicLEDON.SizeMode = PictureBoxSizeMode.AutoSize;
			PicLEDON.TabIndex = 2;
			PicLEDON.TabStop = false;
			// 
			// PicCC
			// 
			PicCC.BackColor = SystemColors.Control;
			PicCC.Cursor = Cursors.Default;
			PicCC.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			PicCC.ForeColor = SystemColors.ControlText;
			PicCC.Image = (Image)resources.GetObject("PicCC.Image");
			PicCC.Location = new Point(251, 188);
			PicCC.Name = "PicCC";
			PicCC.RightToLeft = RightToLeft.No;
			PicCC.Size = new Size(29, 28);
			PicCC.SizeMode = PictureBoxSizeMode.AutoSize;
			PicCC.TabIndex = 1;
			PicCC.TabStop = false;
			PicCC.Visible = false;
			// 
			// _lblDisp_1
			// 
			_lblDisp_1.AutoSize = true;
			_lblDisp_1.BackColor = Color.Transparent;
			_lblDisp_1.Cursor = Cursors.Default;
			_lblDisp_1.ForeColor = Color.Black;
			lblDisp.SetIndex(_lblDisp_1, 1);
			_lblDisp_1.Location = new Point(46, 76);
			_lblDisp_1.Name = "_lblDisp_1";
			_lblDisp_1.RightToLeft = RightToLeft.No;
			_lblDisp_1.Size = new Size(39, 14);
			_lblDisp_1.TabIndex = 18;
			_lblDisp_1.Text = "Label3";
			_lblDisp_1.TextAlign = ContentAlignment.TopCenter;
			// 
			// _imgKey_17
			// 
			_imgKey_17.BackColor = Color.Transparent;
			_imgKey_17.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_17, 17);
			_imgKey_17.Location = new Point(130, 299);
			_imgKey_17.Name = "_imgKey_17";
			_imgKey_17.Size = new Size(65, 47);
			_imgKey_17.TabIndex = 30;
			_imgKey_17.TabStop = false;
			// 
			// _imgKey_18
			// 
			_imgKey_18.BackColor = Color.Transparent;
			_imgKey_18.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_18, 18);
			_imgKey_18.Location = new Point(80, 308);
			_imgKey_18.Name = "_imgKey_18";
			_imgKey_18.Size = new Size(39, 31);
			_imgKey_18.TabIndex = 31;
			_imgKey_18.TabStop = false;
			// 
			// _imgKey_16
			// 
			_imgKey_16.BackColor = Color.Transparent;
			_imgKey_16.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_16, 16);
			_imgKey_16.Location = new Point(206, 306);
			_imgKey_16.Name = "_imgKey_16";
			_imgKey_16.Size = new Size(39, 36);
			_imgKey_16.TabIndex = 32;
			_imgKey_16.TabStop = false;
			// 
			// _imgKey_19
			// 
			_imgKey_19.BackColor = Color.Transparent;
			_imgKey_19.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_19, 19);
			_imgKey_19.Location = new Point(132, 241);
			_imgKey_19.Name = "_imgKey_19";
			_imgKey_19.Size = new Size(55, 30);
			_imgKey_19.TabIndex = 34;
			_imgKey_19.TabStop = false;
			// 
			// _lblDisp_7
			// 
			_lblDisp_7.AutoSize = true;
			_lblDisp_7.BackColor = Color.Transparent;
			_lblDisp_7.Cursor = Cursors.Default;
			_lblDisp_7.ForeColor = Color.Black;
			lblDisp.SetIndex(_lblDisp_7, 7);
			_lblDisp_7.Location = new Point(46, 136);
			_lblDisp_7.Name = "_lblDisp_7";
			_lblDisp_7.RightToLeft = RightToLeft.No;
			_lblDisp_7.Size = new Size(64, 14);
			_lblDisp_7.TabIndex = 12;
			_lblDisp_7.Text = "LBLMOD 07";
			_lblDisp_7.TextAlign = ContentAlignment.TopCenter;
			// 
			// _lblDisp_6
			// 
			_lblDisp_6.AutoSize = true;
			_lblDisp_6.BackColor = Color.Transparent;
			_lblDisp_6.Cursor = Cursors.Default;
			_lblDisp_6.ForeColor = Color.Black;
			lblDisp.SetIndex(_lblDisp_6, 6);
			_lblDisp_6.Location = new Point(46, 196);
			_lblDisp_6.Name = "_lblDisp_6";
			_lblDisp_6.RightToLeft = RightToLeft.No;
			_lblDisp_6.Size = new Size(41, 14);
			_lblDisp_6.TabIndex = 11;
			_lblDisp_6.Text = "LBLID6";
			_lblDisp_6.TextAlign = ContentAlignment.TopCenter;
			// 
			// _lblDisp_0
			// 
			_lblDisp_0.AutoSize = true;
			_lblDisp_0.BackColor = Color.Transparent;
			_lblDisp_0.Cursor = Cursors.Default;
			_lblDisp_0.ForeColor = Color.Black;
			lblDisp.SetIndex(_lblDisp_0, 0);
			_lblDisp_0.Location = new Point(138, 52);
			_lblDisp_0.Name = "_lblDisp_0";
			_lblDisp_0.RightToLeft = RightToLeft.No;
			_lblDisp_0.Size = new Size(39, 14);
			_lblDisp_0.TabIndex = 10;
			_lblDisp_0.Text = "Label3";
			_lblDisp_0.TextAlign = ContentAlignment.TopCenter;
			// 
			// lblLO
			// 
			lblLO.AutoSize = true;
			lblLO.BackColor = Color.Transparent;
			lblLO.Cursor = Cursors.Default;
			lblLO.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblLO.ForeColor = Color.Red;
			lblLO.Location = new Point(112, 64);
			lblLO.Name = "lblLO";
			lblLO.RightToLeft = RightToLeft.No;
			lblLO.Size = new Size(24, 14);
			lblLO.TabIndex = 9;
			lblLO.Text = "L/O";
			// 
			// _lblDisp_5
			// 
			_lblDisp_5.AutoSize = true;
			_lblDisp_5.BackColor = Color.Transparent;
			_lblDisp_5.Cursor = Cursors.Default;
			_lblDisp_5.ForeColor = Color.Black;
			lblDisp.SetIndex(_lblDisp_5, 5);
			_lblDisp_5.Location = new Point(46, 176);
			_lblDisp_5.Name = "_lblDisp_5";
			_lblDisp_5.RightToLeft = RightToLeft.No;
			_lblDisp_5.Size = new Size(39, 14);
			_lblDisp_5.TabIndex = 8;
			_lblDisp_5.Text = "Label3";
			_lblDisp_5.TextAlign = ContentAlignment.TopCenter;
			// 
			// _lblDisp_4
			// 
			_lblDisp_4.AutoSize = true;
			_lblDisp_4.BackColor = Color.Transparent;
			_lblDisp_4.Cursor = Cursors.Default;
			_lblDisp_4.ForeColor = Color.Black;
			lblDisp.SetIndex(_lblDisp_4, 4);
			_lblDisp_4.Location = new Point(46, 156);
			_lblDisp_4.Name = "_lblDisp_4";
			_lblDisp_4.RightToLeft = RightToLeft.No;
			_lblDisp_4.Size = new Size(39, 14);
			_lblDisp_4.TabIndex = 7;
			_lblDisp_4.Text = "Label3";
			_lblDisp_4.TextAlign = ContentAlignment.TopCenter;
			// 
			// _lblDisp_2
			// 
			_lblDisp_2.AutoSize = true;
			_lblDisp_2.BackColor = Color.Transparent;
			_lblDisp_2.Cursor = Cursors.Default;
			_lblDisp_2.ForeColor = Color.Black;
			lblDisp.SetIndex(_lblDisp_2, 2);
			_lblDisp_2.Location = new Point(46, 96);
			_lblDisp_2.Name = "_lblDisp_2";
			_lblDisp_2.RightToLeft = RightToLeft.No;
			_lblDisp_2.Size = new Size(39, 14);
			_lblDisp_2.TabIndex = 6;
			_lblDisp_2.Text = "Label3";
			_lblDisp_2.TextAlign = ContentAlignment.TopCenter;
			// 
			// _lblDisp_3
			// 
			_lblDisp_3.AutoSize = true;
			_lblDisp_3.BackColor = Color.Transparent;
			_lblDisp_3.Cursor = Cursors.Default;
			_lblDisp_3.ForeColor = Color.Black;
			lblDisp.SetIndex(_lblDisp_3, 3);
			_lblDisp_3.Location = new Point(46, 116);
			_lblDisp_3.Name = "_lblDisp_3";
			_lblDisp_3.RightToLeft = RightToLeft.No;
			_lblDisp_3.Size = new Size(39, 14);
			_lblDisp_3.TabIndex = 5;
			_lblDisp_3.Text = "Label3";
			_lblDisp_3.TextAlign = ContentAlignment.TopCenter;
			// 
			// _lblDisp_8
			// 
			_lblDisp_8.AutoSize = true;
			_lblDisp_8.BackColor = Color.Transparent;
			_lblDisp_8.Cursor = Cursors.Default;
			_lblDisp_8.ForeColor = Color.Black;
			lblDisp.SetIndex(_lblDisp_8, 8);
			_lblDisp_8.Location = new Point(42, 50);
			_lblDisp_8.Name = "_lblDisp_8";
			_lblDisp_8.RightToLeft = RightToLeft.No;
			_lblDisp_8.Size = new Size(38, 14);
			_lblDisp_8.TabIndex = 4;
			_lblDisp_8.Text = "LBL08";
			// 
			// imgKey
			// 
			// 
			// mnuQK
			// 
			// 
			// _mnuQK_0
			// 
			mnuQK.SetIndex(_mnuQK_0, 0);
			_mnuQK_0.Name = "_mnuQK_0";
			_mnuQK_0.Size = new Size(80, 22);
			_mnuQK_0.Text = "0";
			// 
			// _mnuQK_1
			// 
			mnuQK.SetIndex(_mnuQK_1, 1);
			_mnuQK_1.Name = "_mnuQK_1";
			_mnuQK_1.Size = new Size(80, 22);
			_mnuQK_1.Text = "1";
			// 
			// _mnuQK_2
			// 
			mnuQK.SetIndex(_mnuQK_2, 2);
			_mnuQK_2.Name = "_mnuQK_2";
			_mnuQK_2.Size = new Size(80, 22);
			_mnuQK_2.Text = "2";
			// 
			// _mnuQK_3
			// 
			mnuQK.SetIndex(_mnuQK_3, 3);
			_mnuQK_3.Name = "_mnuQK_3";
			_mnuQK_3.Size = new Size(80, 22);
			_mnuQK_3.Text = "3";
			// 
			// _mnuQK_4
			// 
			mnuQK.SetIndex(_mnuQK_4, 4);
			_mnuQK_4.Name = "_mnuQK_4";
			_mnuQK_4.Size = new Size(80, 22);
			_mnuQK_4.Text = "4";
			// 
			// _mnuQK_5
			// 
			mnuQK.SetIndex(_mnuQK_5, 5);
			_mnuQK_5.Name = "_mnuQK_5";
			_mnuQK_5.Size = new Size(80, 22);
			_mnuQK_5.Text = "5";
			// 
			// _mnuQK_6
			// 
			mnuQK.SetIndex(_mnuQK_6, 6);
			_mnuQK_6.Name = "_mnuQK_6";
			_mnuQK_6.Size = new Size(80, 22);
			_mnuQK_6.Text = "6";
			// 
			// _mnuQK_7
			// 
			mnuQK.SetIndex(_mnuQK_7, 7);
			_mnuQK_7.Name = "_mnuQK_7";
			_mnuQK_7.Size = new Size(80, 22);
			_mnuQK_7.Text = "7";
			// 
			// _mnuQK_8
			// 
			mnuQK.SetIndex(_mnuQK_8, 8);
			_mnuQK_8.Name = "_mnuQK_8";
			_mnuQK_8.Size = new Size(80, 22);
			_mnuQK_8.Text = "8";
			// 
			// _mnuQK_9
			// 
			mnuQK.SetIndex(_mnuQK_9, 9);
			_mnuQK_9.Name = "_mnuQK_9";
			_mnuQK_9.Size = new Size(80, 22);
			_mnuQK_9.Text = "9";
			// 
			// MainMenu1
			// 
			MainMenu1.Items.AddRange(new ToolStripItem[] { mnuEdit });
			MainMenu1.LayoutStyle = ToolStripLayoutStyle.VerticalStackWithOverflow;
			MainMenu1.Location = new Point(0, 0);
			MainMenu1.Name = "MainMenu1";
			MainMenu1.Size = new Size(321, 206);
			MainMenu1.TabIndex = 28;
			// 
			// mnuEdit
			// 
			mnuEdit.DropDownItems.AddRange(new ToolStripItem[] { mnuEditJump, mnuEditQK, mnuEnableLog, mnuViewLog, mnuEditLO, mnuEditEstLink, mnuEditStopLink, mnuEditF, mnuEditExit });
			mnuEdit.Name = "mnuEdit";
			mnuEdit.Size = new Size(314, 19);
			mnuEdit.Text = "Edit";
			mnuEdit.Visible = false;
			// 
			// mnuEditJump
			// 
			mnuEditJump.Name = "mnuEditJump";
			mnuEditJump.ShortcutKeys = Keys.Control | Keys.J;
			mnuEditJump.Size = new Size(225, 22);
			mnuEditJump.Text = "&Jump To Frequency...";
			// 
			// mnuEditQK
			// 
			mnuEditQK.DropDownItems.AddRange(new ToolStripItem[] { _mnuQK_0, _mnuQK_1, _mnuQK_2, _mnuQK_3, _mnuQK_4, _mnuQK_5, _mnuQK_6, _mnuQK_7, _mnuQK_8, _mnuQK_9 });
			mnuEditQK.Name = "mnuEditQK";
			mnuEditQK.Size = new Size(225, 22);
			mnuEditQK.Text = "Quick &Key";
			// 
			// mnuEnableLog
			// 
			mnuEnableLog.Name = "mnuEnableLog";
			mnuEnableLog.Size = new Size(225, 22);
			mnuEnableLog.Text = "E&nable Logging";
			// 
			// mnuViewLog
			// 
			mnuViewLog.Name = "mnuViewLog";
			mnuViewLog.Size = new Size(225, 22);
			mnuViewLog.Text = "O&pen Log Window...";
			// 
			// mnuEditLO
			// 
			mnuEditLO.Name = "mnuEditLO";
			mnuEditLO.Size = new Size(225, 22);
			mnuEditLO.Text = "Lockou&t";
			// 
			// mnuEditEstLink
			// 
			mnuEditEstLink.Name = "mnuEditEstLink";
			mnuEditEstLink.Size = new Size(225, 22);
			mnuEditEstLink.Text = "&Establish Link";
			// 
			// mnuEditStopLink
			// 
			mnuEditStopLink.Name = "mnuEditStopLink";
			mnuEditStopLink.Size = new Size(225, 22);
			mnuEditStopLink.Text = "&Stop Link";
			// 
			// mnuEditF
			// 
			mnuEditF.DropDownItems.AddRange(new ToolStripItem[] { mnuEditFont, mnuEditFontCOlour });
			mnuEditF.Name = "mnuEditF";
			mnuEditF.Size = new Size(225, 22);
			mnuEditF.Text = "&Font";
			// 
			// mnuEditFont
			// 
			mnuEditFont.Name = "mnuEditFont";
			mnuEditFont.Size = new Size(150, 22);
			mnuEditFont.Text = "C&hoose Font...";
			// 
			// mnuEditFontCOlour
			// 
			mnuEditFontCOlour.Name = "mnuEditFontCOlour";
			mnuEditFontCOlour.Size = new Size(150, 22);
			mnuEditFontCOlour.Text = "Font &Colour...";
			// 
			// mnuEditExit
			// 
			mnuEditExit.Name = "mnuEditExit";
			mnuEditExit.Size = new Size(225, 22);
			mnuEditExit.Text = "E&xit";
			// 
			// SetupAudioRecordingToolStripMenuItem
			// 
			SetupAudioRecordingToolStripMenuItem.Name = "SetupAudioRecordingToolStripMenuItem";
			SetupAudioRecordingToolStripMenuItem.Size = new Size(205, 22);
			SetupAudioRecordingToolStripMenuItem.Text = "Setup Audio Recording...";
			// 
			// frmCtlIpod
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.White;
			ClientSize = new Size(321, 438);
			ContextMenuStrip = mnuCon;
			Controls.Add(_picBatt_1);
			Controls.Add(_picSigLvl_4);
			Controls.Add(_picSigLvl_3);
			Controls.Add(_picSigLvl_2);
			Controls.Add(_picSigLvl_1);
			Controls.Add(_picSigLvl_0);
			Controls.Add(_picBatt_3);
			Controls.Add(_picBatt_2);
			Controls.Add(_picBatt_0);
			Controls.Add(cmdStopCom);
			Controls.Add(cmdLink);
			Controls.Add(cmdClose);
			Controls.Add(picIpod);
			Controls.Add(MainMenu1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(11, 30);
			MainMenuStrip = MainMenu1;
			MaximumSize = new Size(337, 476);
			Name = "frmCtlIpod";
			RightToLeft = RightToLeft.No;
			Text = "FreeSCAN";
			((System.ComponentModel.ISupportInitialize)_imgKey_10).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_11).EndInit();
			((System.ComponentModel.ISupportInitialize)_picBatt_1).EndInit();
			((System.ComponentModel.ISupportInitialize)_picSigLvl_4).EndInit();
			((System.ComponentModel.ISupportInitialize)_picSigLvl_3).EndInit();
			((System.ComponentModel.ISupportInitialize)_picSigLvl_2).EndInit();
			((System.ComponentModel.ISupportInitialize)_picSigLvl_1).EndInit();
			((System.ComponentModel.ISupportInitialize)_picSigLvl_0).EndInit();
			((System.ComponentModel.ISupportInitialize)_picBatt_3).EndInit();
			((System.ComponentModel.ISupportInitialize)_picBatt_2).EndInit();
			((System.ComponentModel.ISupportInitialize)_picBatt_0).EndInit();
			picIpod.ResumeLayout(false);
			picIpod.PerformLayout();
			mnuCon.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)picPause).EndInit();
			((System.ComponentModel.ISupportInitialize)picDownArrow).EndInit();
			((System.ComponentModel.ISupportInitialize)picUpArrow).EndInit();
			((System.ComponentModel.ISupportInitialize)picLowBatt).EndInit();
			((System.ComponentModel.ISupportInitialize)PicLEDON).EndInit();
			((System.ComponentModel.ISupportInitialize)PicCC).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_17).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_18).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_16).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_19).EndInit();
			((System.ComponentModel.ISupportInitialize)imgKey).EndInit();
			((System.ComponentModel.ISupportInitialize)lblDisp).EndInit();
			((System.ComponentModel.ISupportInitialize)mnuQK).EndInit();
			((System.ComponentModel.ISupportInitialize)picBatt).EndInit();
			((System.ComponentModel.ISupportInitialize)picSigLvl).EndInit();
			MainMenu1.ResumeLayout(false);
			MainMenu1.PerformLayout();
			Load += new EventHandler(frmCtlIpod_Load);
			FormClosed += new FormClosedEventHandler(frmCtlIpod_FormClosed);
			ResumeLayout(false);
			PerformLayout();

		}
		internal FontDialog FontDialog1;
		internal ContextMenuStrip mnuCon;
		internal ToolStripMenuItem JumpToolStripMenuItem;
		internal ToolStripMenuItem QuickKeyToolStripMenuItem;
		internal ToolStripMenuItem QK0;
		internal ToolStripMenuItem QK1;
		internal ToolStripMenuItem QK2;
		internal ToolStripMenuItem QK3;
		internal ToolStripMenuItem QK4;
		internal ToolStripMenuItem Qk5;
		internal ToolStripMenuItem QK6;
		internal ToolStripMenuItem QK7;
		internal ToolStripMenuItem QK8;
		internal ToolStripMenuItem QK9;
		internal ToolStripMenuItem EnableLoggingToolStripMenuItem;
		internal ToolStripMenuItem OpenLogWindowToolStripMenuItem;
		internal ToolStripMenuItem LockoutToolStripMenuItem;
		internal ToolStripMenuItem EstablishLinkToolStripMenuItem;
		internal ToolStripMenuItem DisableLinkToolStripMenuItem;
		internal ToolStripMenuItem FontToolStripMenuItem;
		internal ToolStripMenuItem ChooseFontToolStripMenuItem;
		internal ToolStripMenuItem FontColourToolStripMenuItem;
		internal ToolStripMenuItem ExitToolStripMenuItem;
		internal ToolStripMenuItem OpacityToolStripMenuItem;
		internal ToolStripMenuItem ToolStripMenuItem2;
		internal ToolStripMenuItem ToolStripMenuItem3;
		internal ToolStripMenuItem ToolStripMenuItem4;
		internal ToolStripMenuItem ToolStripMenuItem5;
		internal ToolStripMenuItem AlwaysOnTopToolStripMenuItem;
		internal ToolStripMenuItem SetupAudioRecordingToolStripMenuItem;
		#endregion
	}
}