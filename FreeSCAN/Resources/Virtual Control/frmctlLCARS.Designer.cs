using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmCtlLCARS
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmCtlLCARS() : base()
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
		public PictureBox picCloseCallACt;
		public Timer Graphic;
		public PictureBox picAlertLED;
		public PictureBox picUpArrow;
		public PictureBox picDownArrow;
		public PictureBox picWX;
		public PictureBox picENC;
		public PictureBox PicOnline2;
		public PictureBox PicLO;
		public PictureBox picHOld;
		public PictureBox PicOnline1;
		public PictureBox picLowBatt;
		public PictureBox PicCC;
		public FontDialog CommonDialogFont;
		public ColorDialog CommonDialogColor;
		public Label _lblDisp_9;
		public PictureBox imgClearALl;
		public PictureBox _imgKey_46;
		public PictureBox _imgKey_45;
		public PictureBox _imgKey_44;
		public PictureBox _imgKey_43;
		public PictureBox _imgKey_42;
		public PictureBox _imgKey_41;
		public PictureBox _imgKey_40;
		public PictureBox _imgKey_39;
		public PictureBox _imgKey_38;
		public PictureBox _imgKey_37;
		public PictureBox _imgKey_36;
		public PictureBox _imgKey_27;
		public PictureBox _imgKey_26;
		public Label _shpSig_0;
		public PictureBox _imgKey_25;
		public PictureBox _imgKey_24;
		public PictureBox _imgKey_23;
		public PictureBox _imgKey_22;
		public PictureBox _imgKey_21;
		public PictureBox _imgKey_32;
		public PictureBox _imgKey_35;
		public Label _lblCursor_1;
		public Label _lblCursor_2;
		public Label _lblCursor_0;
		public Label _shpIndicate_4;
		public Label _shpIndicate_3;
		public Label _shpIndicate_2;
		public Label _shpIndicate_1;
		public Label _shpIndicate_0;
		public Label _lblDisp_7;
		public Label _lblDisp_6;
		public Label _lblDisp_0;
		public Label _lblDisp_5;
		public Label _lblDisp_4;
		public Label _lblDisp_2;
		public Label _lblDisp_1;
		public Label _lblDisp_3;
		public Label _lblDisp_8;
		public Label lblBat;
		public PictureBox _imgKey_34;
		public PictureBox _imgKey_33;
		public PictureBox _imgKey_31;
		public PictureBox _imgKey_30;
		public PictureBox _imgKey_29;
		public PictureBox _imgKey_16;
		public PictureBox _imgKey_18;
		public PictureBox _imgKey_17;
		public PictureBox _imgKey_15;
		public PictureBox _imgKey_9;
		public PictureBox _imgKey_6;
		public PictureBox _imgKey_3;
		public PictureBox _imgKey_0;
		public PictureBox _imgKey_8;
		public PictureBox _imgKey_5;
		public PictureBox _imgKey_2;
		public PictureBox _imgKey_14;
		public PictureBox _imgKey_7;
		public PictureBox _imgKey_4;
		public PictureBox _imgKey_1;
		public PictureBox _imgKey_13;
		public PictureBox _imgKey_12;
		public PictureBox _imgKey_11;
		public PictureBox _imgKey_10;
		public PictureBox _imgKey_20;
		public PictureBox _imgKey_28;
		public PictureBox _imgKey_19;
		public Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray imgKey;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblCursor;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblDisp;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray shpIndicate;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray shpSig;
		public ToolStripMenuItem mnuEnableLog;
		public ToolStripMenuItem mnuEditViewLog;
		public ToolStripMenuItem mnuEditFont;
		public ToolStripMenuItem mnuEditFontColor;
		public ToolStripMenuItem mnuEditF;
		public ToolStripMenuItem mnuEditJump;
		public ToolStripMenuItem mnuToolsNegDlyEnable;
		public ToolStripMenuItem mnuToolsNegDlyTime;
		public ToolStripMenuItem mnuToolsNegDelay;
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
			Label Label1;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCtlLCARS));
			ToolTip1 = new ToolTip(components);
			_imgKey_25 = new PictureBox();
			_imgKey_24 = new PictureBox();
			_imgKey_23 = new PictureBox();
			_imgKey_22 = new PictureBox();
			_imgKey_21 = new PictureBox();
			_imgKey_32 = new PictureBox();
			_imgKey_35 = new PictureBox();
			_imgKey_34 = new PictureBox();
			_imgKey_33 = new PictureBox();
			_imgKey_33.Click += new EventHandler(_imgKey_33_Click);
			_imgKey_31 = new PictureBox();
			_imgKey_30 = new PictureBox();
			_imgKey_29 = new PictureBox();
			_imgKey_16 = new PictureBox();
			_imgKey_18 = new PictureBox();
			_imgKey_17 = new PictureBox();
			_imgKey_15 = new PictureBox();
			_imgKey_9 = new PictureBox();
			_imgKey_6 = new PictureBox();
			_imgKey_3 = new PictureBox();
			_imgKey_0 = new PictureBox();
			_imgKey_8 = new PictureBox();
			_imgKey_5 = new PictureBox();
			_imgKey_2 = new PictureBox();
			_imgKey_14 = new PictureBox();
			_imgKey_7 = new PictureBox();
			_imgKey_4 = new PictureBox();
			_imgKey_1 = new PictureBox();
			_imgKey_13 = new PictureBox();
			_imgKey_12 = new PictureBox();
			_imgKey_11 = new PictureBox();
			_imgKey_10 = new PictureBox();
			_imgKey_20 = new PictureBox();
			_imgKey_28 = new PictureBox();
			_imgKey_19 = new PictureBox();
			picCloseCallACt = new PictureBox();
			Graphic = new Timer(components);
			picAlertLED = new PictureBox();
			picUpArrow = new PictureBox();
			picDownArrow = new PictureBox();
			picWX = new PictureBox();
			picENC = new PictureBox();
			PicOnline2 = new PictureBox();
			PicLO = new PictureBox();
			picHOld = new PictureBox();
			PicOnline1 = new PictureBox();
			picLowBatt = new PictureBox();
			PicCC = new PictureBox();
			CommonDialogFont = new FontDialog();
			CommonDialogColor = new ColorDialog();
			_lblDisp_9 = new Label();
			imgClearALl = new PictureBox();
			imgClearALl.Click += new EventHandler(imgClearALl_Click);
			_imgKey_46 = new PictureBox();
			_imgKey_45 = new PictureBox();
			_imgKey_44 = new PictureBox();
			_imgKey_43 = new PictureBox();
			_imgKey_42 = new PictureBox();
			_imgKey_41 = new PictureBox();
			_imgKey_40 = new PictureBox();
			_imgKey_39 = new PictureBox();
			_imgKey_38 = new PictureBox();
			_imgKey_37 = new PictureBox();
			_imgKey_36 = new PictureBox();
			_imgKey_27 = new PictureBox();
			_imgKey_26 = new PictureBox();
			_shpSig_0 = new Label();
			_lblCursor_1 = new Label();
			_lblCursor_2 = new Label();
			_lblCursor_0 = new Label();
			_shpIndicate_4 = new Label();
			_shpIndicate_3 = new Label();
			_shpIndicate_2 = new Label();
			_shpIndicate_1 = new Label();
			_shpIndicate_0 = new Label();
			_lblDisp_7 = new Label();
			_lblDisp_6 = new Label();
			_lblDisp_0 = new Label();
			_lblDisp_5 = new Label();
			_lblDisp_4 = new Label();
			_lblDisp_2 = new Label();
			_lblDisp_1 = new Label();
			_lblDisp_3 = new Label();
			_lblDisp_8 = new Label();
			lblBat = new Label();
			imgKey = new Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray(components);
			imgKey.Click += new EventHandler(imgKey_Click);
			imgKey.MouseDown += new MouseEventHandler(imgKey_MouseDown);
			imgKey.MouseUp += new MouseEventHandler(imgKey_MouseUp);
			lblCursor = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			lblDisp = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			shpIndicate = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			shpSig = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			MainMenu1 = new MenuStrip();
			mnuEdit = new ToolStripMenuItem();
			mnuEnableLog = new ToolStripMenuItem();
			mnuEnableLog.Click += new EventHandler(mnuEnableLog_Click);
			mnuEditViewLog = new ToolStripMenuItem();
			mnuEditViewLog.Click += new EventHandler(mnuEditViewLog_Click);
			mnuEditF = new ToolStripMenuItem();
			mnuEditFont = new ToolStripMenuItem();
			mnuEditFont.Click += new EventHandler(mnuEditFont_Click);
			mnuEditFontColor = new ToolStripMenuItem();
			mnuEditFontColor.Click += new EventHandler(mnuEditFontColor_Click);
			mnuEditJump = new ToolStripMenuItem();
			mnuEditJump.Click += new EventHandler(mnuEditJump_Click);
			mnuToolsNegDelay = new ToolStripMenuItem();
			mnuToolsNegDlyEnable = new ToolStripMenuItem();
			mnuToolsNegDlyEnable.Click += new EventHandler(mnuToolsNegDlyEnable_Click);
			mnuToolsNegDlyTime = new ToolStripMenuItem();
			mnuToolsNegDlyTime.Click += new EventHandler(mnuToolsNegDlyTime_Click);
			ShowHideMainWindowToolStripMenuItem = new ToolStripMenuItem();
			ShowHideMainWindowToolStripMenuItem.Click += new EventHandler(ShowHideMainWindowToolStripMenuItem_Click);
			mnuEditExit = new ToolStripMenuItem();
			mnuEditExit.Click += new EventHandler(mnuEditExit_Click);
			mnuJump = new ToolStripMenuItem();
			ToolStripMenuItem1 = new ToolStripMenuItem();
			ToolStripMenuItem1.Click += new EventHandler(ToolStripMenuItem1_Click);
			mnuJScan = new ToolStripMenuItem();
			mnuJScan.Click += new EventHandler(mnuJScan_Click);
			_mnuJServMain_0 = new ToolStripMenuItem();
			_mnuJServ_1 = new ToolStripMenuItem();
			_mnuJServ_1.Click += new EventHandler(_mnuJServ_1_Click);
			_mnuJServ_2 = new ToolStripMenuItem();
			_mnuJServ_2.Click += new EventHandler(_mnuJServ_2_Click);
			_mnuJServ_3 = new ToolStripMenuItem();
			_mnuJServ_3.Click += new EventHandler(_mnuJServ_3_Click);
			_mnuJServ_4 = new ToolStripMenuItem();
			_mnuJServ_4.Click += new EventHandler(_mnuJServ_4_Click);
			_mnuJServ_5 = new ToolStripMenuItem();
			_mnuJServ_5.Click += new EventHandler(_mnuJServ_5_Click);
			_mnuJServ_6 = new ToolStripMenuItem();
			_mnuJServ_6.Click += new EventHandler(_mnuJServ_6_Click);
			_mnuJServ_7 = new ToolStripMenuItem();
			_mnuJServ_7.Click += new EventHandler(_mnuJServ_7_Click);
			_mnuJServ_8 = new ToolStripMenuItem();
			_mnuJServ_8.Click += new EventHandler(_mnuJServ_8_Click);
			_mnuJServ_9 = new ToolStripMenuItem();
			_mnuJServ_9.Click += new EventHandler(_mnuJServ_9_Click);
			_mnuJServ_10 = new ToolStripMenuItem();
			_mnuJServ_10.Click += new EventHandler(_mnuJServ_10_Click);
			_mnuJServ_11 = new ToolStripMenuItem();
			_mnuJServ_11.Click += new EventHandler(_mnuJServ_11_Click);
			_mnuJServ_12 = new ToolStripMenuItem();
			_mnuJServ_12.Click += new EventHandler(_mnuJServ_12_Click);
			_mnuJServ_13 = new ToolStripMenuItem();
			_mnuJServ_13.Click += new EventHandler(_mnuJServ_13_Click);
			mnuJCust = new ToolStripMenuItem();
			mnuJCust.Click += new EventHandler(mnuJCust_Click);
			mnuJCC = new ToolStripMenuItem();
			mnuJCC.Click += new EventHandler(mnuJCC_Click);
			mnuJWX = new ToolStripMenuItem();
			_mnuWX_0 = new ToolStripMenuItem();
			_mnuWX_0.Click += new EventHandler(_mnuWX_0_Click);
			_mnuWX_1 = new ToolStripMenuItem();
			_mnuWX_1.Click += new EventHandler(_mnuWX_1_Click);
			_mnuWX_2 = new ToolStripMenuItem();
			_mnuWX_2.Click += new EventHandler(_mnuWX_2_Click);
			_mnuWX_3 = new ToolStripMenuItem();
			_mnuWX_3.Click += new EventHandler(_mnuWX_3_Click);
			_mnuWX_4 = new ToolStripMenuItem();
			_mnuWX_4.Click += new EventHandler(_mnuWX_4_Click);
			_mnuWX_5 = new ToolStripMenuItem();
			_mnuWX_5.Click += new EventHandler(_mnuWX_5_Click);
			_mnuWX_6 = new ToolStripMenuItem();
			_mnuWX_6.Click += new EventHandler(_mnuWX_6_Click);
			_mnuWX_7 = new ToolStripMenuItem();
			_mnuWX_7.Click += new EventHandler(_mnuWX_7_Click);
			mnuJFTO = new ToolStripMenuItem();
			mnuJFTO.Click += new EventHandler(mnuJFTO_Click);
			FontDialog1 = new FontDialog();
			sldOpacity = new TrackBar();
			sldOpacity.Scroll += new EventHandler(sldOpacity_Scroll);
			chkTopMost = new CheckBox();
			chkTopMost.CheckedChanged += new EventHandler(chkTopMost_CheckedChanged);
			ColorDialog1 = new ColorDialog();
			SetupAudioRecordingToolStripMenuItem = new ToolStripMenuItem();
			SetupAudioRecordingToolStripMenuItem.Click += new EventHandler(SetupAudioRecordingToolStripMenuItem_Click);
			Label1 = new Label();
			((System.ComponentModel.ISupportInitialize)_imgKey_25).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_24).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_23).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_22).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_21).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_32).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_35).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_34).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_33).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_31).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_30).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_29).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_16).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_18).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_17).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_15).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_9).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_6).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_3).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_0).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_8).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_5).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_2).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_14).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_7).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_4).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_1).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_13).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_12).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_11).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_10).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_20).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_28).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_19).BeginInit();
			((System.ComponentModel.ISupportInitialize)picCloseCallACt).BeginInit();
			((System.ComponentModel.ISupportInitialize)picAlertLED).BeginInit();
			((System.ComponentModel.ISupportInitialize)picUpArrow).BeginInit();
			((System.ComponentModel.ISupportInitialize)picDownArrow).BeginInit();
			((System.ComponentModel.ISupportInitialize)picWX).BeginInit();
			((System.ComponentModel.ISupportInitialize)picENC).BeginInit();
			((System.ComponentModel.ISupportInitialize)PicOnline2).BeginInit();
			((System.ComponentModel.ISupportInitialize)PicLO).BeginInit();
			((System.ComponentModel.ISupportInitialize)picHOld).BeginInit();
			((System.ComponentModel.ISupportInitialize)PicOnline1).BeginInit();
			((System.ComponentModel.ISupportInitialize)picLowBatt).BeginInit();
			((System.ComponentModel.ISupportInitialize)PicCC).BeginInit();
			((System.ComponentModel.ISupportInitialize)imgClearALl).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_46).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_45).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_44).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_43).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_42).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_41).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_40).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_39).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_38).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_37).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_36).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_27).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_26).BeginInit();
			((System.ComponentModel.ISupportInitialize)imgKey).BeginInit();
			((System.ComponentModel.ISupportInitialize)lblCursor).BeginInit();
			((System.ComponentModel.ISupportInitialize)lblDisp).BeginInit();
			((System.ComponentModel.ISupportInitialize)shpIndicate).BeginInit();
			((System.ComponentModel.ISupportInitialize)shpSig).BeginInit();
			MainMenu1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)sldOpacity).BeginInit();
			SuspendLayout();
			// 
			// Label1
			// 
			Label1.AutoSize = true;
			Label1.BackColor = Color.Transparent;
			Label1.Cursor = Cursors.Default;
			Label1.Font = new Font("Arial", 9.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
			Label1.ForeColor = Color.FromArgb(255, 128, 0);
			Label1.Location = new Point(589, 61);
			Label1.Name = "Label1";
			Label1.RightToLeft = RightToLeft.No;
			Label1.Size = new Size(50, 15);
			Label1.TabIndex = 85;
			Label1.Text = "Opacity";
			// 
			// _imgKey_25
			// 
			_imgKey_25.BackColor = Color.Transparent;
			_imgKey_25.Cursor = Cursors.Default;
			_imgKey_25.ErrorImage = null;
			imgKey.SetIndex(_imgKey_25, 25);
			_imgKey_25.Location = new Point(662, 233);
			_imgKey_25.Name = "_imgKey_25";
			_imgKey_25.Size = new Size(22, 39);
			_imgKey_25.TabIndex = 41;
			_imgKey_25.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_25, "Attempt link with scanner");
			// 
			// _imgKey_24
			// 
			_imgKey_24.BackColor = Color.Transparent;
			_imgKey_24.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_24, 24);
			_imgKey_24.Location = new Point(508, 385);
			_imgKey_24.Name = "_imgKey_24";
			_imgKey_24.Size = new Size(15, 21);
			_imgKey_24.TabIndex = 42;
			_imgKey_24.TabStop = false;
			_imgKey_24.Tag = "+Sql";
			ToolTip1.SetToolTip(_imgKey_24, "Increase squelch");
			// 
			// _imgKey_23
			// 
			_imgKey_23.BackColor = Color.Transparent;
			_imgKey_23.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_23, 23);
			_imgKey_23.Location = new Point(393, 385);
			_imgKey_23.Name = "_imgKey_23";
			_imgKey_23.Size = new Size(15, 21);
			_imgKey_23.TabIndex = 43;
			_imgKey_23.TabStop = false;
			_imgKey_23.Tag = "-Sql";
			ToolTip1.SetToolTip(_imgKey_23, "Decrease Squelch");
			// 
			// _imgKey_22
			// 
			_imgKey_22.BackColor = Color.Transparent;
			_imgKey_22.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_22, 22);
			_imgKey_22.Location = new Point(392, 341);
			_imgKey_22.Name = "_imgKey_22";
			_imgKey_22.Size = new Size(15, 21);
			_imgKey_22.TabIndex = 44;
			_imgKey_22.TabStop = false;
			_imgKey_22.Tag = "-Vol";
			ToolTip1.SetToolTip(_imgKey_22, "Decrease volume");
			// 
			// _imgKey_21
			// 
			_imgKey_21.BackColor = Color.Transparent;
			_imgKey_21.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_21, 21);
			_imgKey_21.Location = new Point(508, 342);
			_imgKey_21.Name = "_imgKey_21";
			_imgKey_21.Size = new Size(15, 21);
			_imgKey_21.TabIndex = 45;
			_imgKey_21.TabStop = false;
			_imgKey_21.Tag = "+Vol";
			ToolTip1.SetToolTip(_imgKey_21, "Increase volume");
			// 
			// _imgKey_32
			// 
			_imgKey_32.BackColor = Color.Transparent;
			_imgKey_32.Cursor = Cursors.Default;
			_imgKey_32.ErrorImage = null;
			imgKey.SetIndex(_imgKey_32, 32);
			_imgKey_32.Location = new Point(686, 238);
			_imgKey_32.Name = "_imgKey_32";
			_imgKey_32.Size = new Size(44, 42);
			_imgKey_32.TabIndex = 46;
			_imgKey_32.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_32, "Hold");
			// 
			// _imgKey_35
			// 
			_imgKey_35.BackColor = Color.Transparent;
			_imgKey_35.Cursor = Cursors.Default;
			_imgKey_35.ErrorImage = null;
			imgKey.SetIndex(_imgKey_35, 35);
			_imgKey_35.Location = new Point(542, 353);
			_imgKey_35.Name = "_imgKey_35";
			_imgKey_35.Size = new Size(80, 53);
			_imgKey_35.TabIndex = 47;
			_imgKey_35.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_35, "Power Off (Hand Held Only)");
			// 
			// _imgKey_34
			// 
			_imgKey_34.BackColor = Color.Transparent;
			_imgKey_34.Cursor = Cursors.Default;
			_imgKey_34.ErrorImage = null;
			imgKey.SetIndex(_imgKey_34, 34);
			_imgKey_34.Location = new Point(686, 308);
			_imgKey_34.Name = "_imgKey_34";
			_imgKey_34.Size = new Size(46, 41);
			_imgKey_34.TabIndex = 53;
			_imgKey_34.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_34, "Jump To Frequency");
			// 
			// _imgKey_33
			// 
			_imgKey_33.BackColor = Color.Transparent;
			_imgKey_33.Cursor = Cursors.Default;
			_imgKey_33.ErrorImage = null;
			imgKey.SetIndex(_imgKey_33, 33);
			_imgKey_33.Location = new Point(614, 308);
			_imgKey_33.Name = "_imgKey_33";
			_imgKey_33.Size = new Size(44, 56);
			_imgKey_33.TabIndex = 54;
			_imgKey_33.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_33, "Backlight (Hand Held Only)");
			// 
			// _imgKey_31
			// 
			_imgKey_31.BackColor = Color.Transparent;
			_imgKey_31.Cursor = Cursors.Default;
			_imgKey_31.ErrorImage = null;
			imgKey.SetIndex(_imgKey_31, 31);
			_imgKey_31.Location = new Point(602, 223);
			_imgKey_31.Name = "_imgKey_31";
			_imgKey_31.Size = new Size(57, 56);
			_imgKey_31.TabIndex = 55;
			_imgKey_31.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_31, "Scan");
			// 
			// _imgKey_30
			// 
			_imgKey_30.BackColor = Color.Transparent;
			_imgKey_30.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_30, 30);
			_imgKey_30.Location = new Point(695, 58);
			_imgKey_30.Name = "_imgKey_30";
			_imgKey_30.Size = new Size(62, 23);
			_imgKey_30.TabIndex = 56;
			_imgKey_30.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_30, "Attempt link with scanner");
			// 
			// _imgKey_29
			// 
			_imgKey_29.BackColor = Color.Transparent;
			_imgKey_29.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_29, 29);
			_imgKey_29.Location = new Point(695, 31);
			_imgKey_29.Name = "_imgKey_29";
			_imgKey_29.Size = new Size(62, 23);
			_imgKey_29.TabIndex = 57;
			_imgKey_29.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_29, "Stop communicating with scanner");
			// 
			// _imgKey_16
			// 
			_imgKey_16.BackColor = Color.Transparent;
			_imgKey_16.Cursor = Cursors.Default;
			_imgKey_16.ErrorImage = null;
			imgKey.SetIndex(_imgKey_16, 16);
			_imgKey_16.Location = new Point(692, 281);
			_imgKey_16.Name = "_imgKey_16";
			_imgKey_16.Size = new Size(53, 23);
			_imgKey_16.TabIndex = 58;
			_imgKey_16.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_16, "Scrol Right");
			// 
			// _imgKey_18
			// 
			_imgKey_18.BackColor = Color.Transparent;
			_imgKey_18.Cursor = Cursors.Default;
			_imgKey_18.ErrorImage = null;
			imgKey.SetIndex(_imgKey_18, 18);
			_imgKey_18.Location = new Point(599, 284);
			_imgKey_18.Name = "_imgKey_18";
			_imgKey_18.Size = new Size(53, 21);
			_imgKey_18.TabIndex = 59;
			_imgKey_18.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_18, "Scroll Left");
			// 
			// _imgKey_17
			// 
			_imgKey_17.BackColor = Color.Transparent;
			_imgKey_17.Cursor = Cursors.Default;
			_imgKey_17.ErrorImage = null;
			imgKey.SetIndex(_imgKey_17, 17);
			_imgKey_17.Location = new Point(653, 281);
			_imgKey_17.Name = "_imgKey_17";
			_imgKey_17.Size = new Size(38, 26);
			_imgKey_17.TabIndex = 60;
			_imgKey_17.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_17, "Push Selector");
			// 
			// _imgKey_15
			// 
			_imgKey_15.BackColor = Color.Transparent;
			_imgKey_15.Cursor = Cursors.Default;
			_imgKey_15.ErrorImage = null;
			imgKey.SetIndex(_imgKey_15, 15);
			_imgKey_15.Location = new Point(251, 115);
			_imgKey_15.Name = "_imgKey_15";
			_imgKey_15.Size = new Size(47, 23);
			_imgKey_15.TabIndex = 61;
			_imgKey_15.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_15, "E yes");
			// 
			// _imgKey_9
			// 
			_imgKey_9.BackColor = Color.Transparent;
			_imgKey_9.Cursor = Cursors.Default;
			_imgKey_9.ErrorImage = null;
			imgKey.SetIndex(_imgKey_9, 9);
			_imgKey_9.Location = new Point(251, 85);
			_imgKey_9.Name = "_imgKey_9";
			_imgKey_9.Size = new Size(47, 23);
			_imgKey_9.TabIndex = 62;
			_imgKey_9.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_9, "9");
			// 
			// _imgKey_6
			// 
			_imgKey_6.BackColor = Color.Transparent;
			_imgKey_6.Cursor = Cursors.Default;
			_imgKey_6.ErrorImage = null;
			imgKey.SetIndex(_imgKey_6, 6);
			_imgKey_6.Location = new Point(251, 58);
			_imgKey_6.Name = "_imgKey_6";
			_imgKey_6.Size = new Size(47, 23);
			_imgKey_6.TabIndex = 63;
			_imgKey_6.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_6, "6");
			// 
			// _imgKey_3
			// 
			_imgKey_3.BackColor = Color.Transparent;
			_imgKey_3.Cursor = Cursors.Default;
			_imgKey_3.ErrorImage = null;
			imgKey.SetIndex(_imgKey_3, 3);
			_imgKey_3.Location = new Point(251, 31);
			_imgKey_3.Name = "_imgKey_3";
			_imgKey_3.Size = new Size(47, 23);
			_imgKey_3.TabIndex = 64;
			_imgKey_3.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_3, "3");
			// 
			// _imgKey_0
			// 
			_imgKey_0.BackColor = Color.Transparent;
			_imgKey_0.Cursor = Cursors.Default;
			_imgKey_0.ErrorImage = null;
			imgKey.SetIndex(_imgKey_0, 0);
			_imgKey_0.Location = new Point(200, 115);
			_imgKey_0.Name = "_imgKey_0";
			_imgKey_0.Size = new Size(47, 23);
			_imgKey_0.TabIndex = 65;
			_imgKey_0.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_0, "0");
			// 
			// _imgKey_8
			// 
			_imgKey_8.BackColor = Color.Transparent;
			_imgKey_8.Cursor = Cursors.Default;
			_imgKey_8.ErrorImage = null;
			imgKey.SetIndex(_imgKey_8, 8);
			_imgKey_8.Location = new Point(200, 85);
			_imgKey_8.Name = "_imgKey_8";
			_imgKey_8.Size = new Size(47, 23);
			_imgKey_8.TabIndex = 66;
			_imgKey_8.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_8, "8");
			// 
			// _imgKey_5
			// 
			_imgKey_5.BackColor = Color.Transparent;
			_imgKey_5.Cursor = Cursors.Default;
			_imgKey_5.ErrorImage = null;
			imgKey.SetIndex(_imgKey_5, 5);
			_imgKey_5.Location = new Point(200, 58);
			_imgKey_5.Name = "_imgKey_5";
			_imgKey_5.Size = new Size(47, 23);
			_imgKey_5.TabIndex = 67;
			_imgKey_5.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_5, "5");
			// 
			// _imgKey_2
			// 
			_imgKey_2.BackColor = Color.Transparent;
			_imgKey_2.Cursor = Cursors.Default;
			_imgKey_2.ErrorImage = null;
			imgKey.SetIndex(_imgKey_2, 2);
			_imgKey_2.InitialImage = null;
			_imgKey_2.Location = new Point(200, 31);
			_imgKey_2.Name = "_imgKey_2";
			_imgKey_2.Size = new Size(47, 23);
			_imgKey_2.TabIndex = 68;
			_imgKey_2.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_2, "2");
			// 
			// _imgKey_14
			// 
			_imgKey_14.BackColor = Color.Transparent;
			_imgKey_14.Cursor = Cursors.Default;
			_imgKey_14.ErrorImage = null;
			imgKey.SetIndex(_imgKey_14, 14);
			_imgKey_14.Location = new Point(149, 115);
			_imgKey_14.Name = "_imgKey_14";
			_imgKey_14.Size = new Size(50, 23);
			_imgKey_14.TabIndex = 69;
			_imgKey_14.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_14, ".No");
			// 
			// _imgKey_7
			// 
			_imgKey_7.BackColor = Color.Transparent;
			_imgKey_7.Cursor = Cursors.Default;
			_imgKey_7.ErrorImage = null;
			imgKey.SetIndex(_imgKey_7, 7);
			_imgKey_7.Location = new Point(152, 85);
			_imgKey_7.Name = "_imgKey_7";
			_imgKey_7.Size = new Size(47, 23);
			_imgKey_7.TabIndex = 70;
			_imgKey_7.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_7, "7");
			// 
			// _imgKey_4
			// 
			_imgKey_4.BackColor = Color.Transparent;
			_imgKey_4.Cursor = Cursors.Default;
			_imgKey_4.ErrorImage = null;
			imgKey.SetIndex(_imgKey_4, 4);
			_imgKey_4.Location = new Point(152, 58);
			_imgKey_4.Name = "_imgKey_4";
			_imgKey_4.Size = new Size(47, 23);
			_imgKey_4.TabIndex = 71;
			_imgKey_4.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_4, "4");
			// 
			// _imgKey_1
			// 
			_imgKey_1.BackColor = Color.Transparent;
			_imgKey_1.Cursor = Cursors.Default;
			_imgKey_1.ErrorImage = null;
			imgKey.SetIndex(_imgKey_1, 1);
			_imgKey_1.Location = new Point(152, 31);
			_imgKey_1.Name = "_imgKey_1";
			_imgKey_1.Size = new Size(47, 23);
			_imgKey_1.TabIndex = 72;
			_imgKey_1.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_1, "1");
			// 
			// _imgKey_13
			// 
			_imgKey_13.BackColor = Color.Transparent;
			_imgKey_13.Cursor = Cursors.Default;
			_imgKey_13.ErrorImage = null;
			imgKey.SetIndex(_imgKey_13, 13);
			_imgKey_13.Location = new Point(83, 115);
			_imgKey_13.Name = "_imgKey_13";
			_imgKey_13.Size = new Size(62, 23);
			_imgKey_13.TabIndex = 73;
			_imgKey_13.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_13, "Power");
			// 
			// _imgKey_12
			// 
			_imgKey_12.BackColor = Color.Transparent;
			_imgKey_12.Cursor = Cursors.Default;
			_imgKey_12.ErrorImage = null;
			imgKey.SetIndex(_imgKey_12, 12);
			_imgKey_12.Location = new Point(83, 85);
			_imgKey_12.Name = "_imgKey_12";
			_imgKey_12.Size = new Size(62, 23);
			_imgKey_12.TabIndex = 74;
			_imgKey_12.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_12, "Lock Out");
			// 
			// _imgKey_11
			// 
			_imgKey_11.BackColor = Color.Transparent;
			_imgKey_11.Cursor = Cursors.Default;
			_imgKey_11.ErrorImage = null;
			imgKey.SetIndex(_imgKey_11, 11);
			_imgKey_11.Location = new Point(83, 58);
			_imgKey_11.Name = "_imgKey_11";
			_imgKey_11.Size = new Size(62, 23);
			_imgKey_11.TabIndex = 75;
			_imgKey_11.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_11, "Scan");
			// 
			// _imgKey_10
			// 
			_imgKey_10.BackColor = Color.Transparent;
			_imgKey_10.Cursor = Cursors.Default;
			_imgKey_10.ErrorImage = null;
			imgKey.SetIndex(_imgKey_10, 10);
			_imgKey_10.Location = new Point(86, 28);
			_imgKey_10.Name = "_imgKey_10";
			_imgKey_10.Size = new Size(62, 26);
			_imgKey_10.TabIndex = 76;
			_imgKey_10.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_10, "Hold");
			// 
			// _imgKey_20
			// 
			_imgKey_20.BackColor = Color.Transparent;
			_imgKey_20.Cursor = Cursors.Default;
			_imgKey_20.ErrorImage = null;
			imgKey.SetIndex(_imgKey_20, 20);
			_imgKey_20.Location = new Point(302, 85);
			_imgKey_20.Name = "_imgKey_20";
			_imgKey_20.Size = new Size(59, 23);
			_imgKey_20.TabIndex = 77;
			_imgKey_20.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_20, "Hold Function Key");
			// 
			// _imgKey_28
			// 
			_imgKey_28.BackColor = Color.Transparent;
			_imgKey_28.Cursor = Cursors.Default;
			_imgKey_28.ErrorImage = null;
			imgKey.SetIndex(_imgKey_28, 28);
			_imgKey_28.Location = new Point(302, 58);
			_imgKey_28.Name = "_imgKey_28";
			_imgKey_28.Size = new Size(59, 23);
			_imgKey_28.TabIndex = 78;
			_imgKey_28.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_28, "Function");
			// 
			// _imgKey_19
			// 
			_imgKey_19.BackColor = Color.Transparent;
			_imgKey_19.Cursor = Cursors.Default;
			_imgKey_19.ErrorImage = null;
			imgKey.SetIndex(_imgKey_19, 19);
			_imgKey_19.Location = new Point(302, 31);
			_imgKey_19.Name = "_imgKey_19";
			_imgKey_19.Size = new Size(59, 23);
			_imgKey_19.TabIndex = 79;
			_imgKey_19.TabStop = false;
			ToolTip1.SetToolTip(_imgKey_19, "Menu");
			// 
			// picCloseCallACt
			// 
			picCloseCallACt.BackColor = SystemColors.Control;
			picCloseCallACt.Cursor = Cursors.Default;
			picCloseCallACt.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picCloseCallACt.ForeColor = SystemColors.ControlText;
			picCloseCallACt.Image = (Image)resources.GetObject("picCloseCallACt.Image");
			picCloseCallACt.Location = new Point(222, 161);
			picCloseCallACt.Name = "picCloseCallACt";
			picCloseCallACt.RightToLeft = RightToLeft.No;
			picCloseCallACt.Size = new Size(186, 16);
			picCloseCallACt.SizeMode = PictureBoxSizeMode.AutoSize;
			picCloseCallACt.TabIndex = 24;
			picCloseCallACt.TabStop = false;
			picCloseCallACt.Visible = false;
			// 
			// Graphic
			// 
			Graphic.Interval = 30;
			// 
			// picAlertLED
			// 
			picAlertLED.BackColor = SystemColors.Control;
			picAlertLED.Cursor = Cursors.Default;
			picAlertLED.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picAlertLED.ForeColor = SystemColors.ControlText;
			picAlertLED.Image = (Image)resources.GetObject("picAlertLED.Image");
			picAlertLED.Location = new Point(408, 162);
			picAlertLED.Name = "picAlertLED";
			picAlertLED.RightToLeft = RightToLeft.No;
			picAlertLED.Size = new Size(103, 16);
			picAlertLED.SizeMode = PictureBoxSizeMode.AutoSize;
			picAlertLED.TabIndex = 23;
			picAlertLED.TabStop = false;
			picAlertLED.Visible = false;
			// 
			// picUpArrow
			// 
			picUpArrow.BackColor = SystemColors.Window;
			picUpArrow.Cursor = Cursors.Default;
			picUpArrow.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picUpArrow.ForeColor = SystemColors.WindowText;
			picUpArrow.Image = (Image)resources.GetObject("picUpArrow.Image");
			picUpArrow.Location = new Point(77, 252);
			picUpArrow.Name = "picUpArrow";
			picUpArrow.RightToLeft = RightToLeft.No;
			picUpArrow.Size = new Size(15, 19);
			picUpArrow.SizeMode = PictureBoxSizeMode.AutoSize;
			picUpArrow.TabIndex = 10;
			picUpArrow.TabStop = false;
			picUpArrow.Visible = false;
			// 
			// picDownArrow
			// 
			picDownArrow.BackColor = SystemColors.Window;
			picDownArrow.Cursor = Cursors.Default;
			picDownArrow.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picDownArrow.ForeColor = SystemColors.WindowText;
			picDownArrow.Image = (Image)resources.GetObject("picDownArrow.Image");
			picDownArrow.Location = new Point(77, 272);
			picDownArrow.Name = "picDownArrow";
			picDownArrow.RightToLeft = RightToLeft.No;
			picDownArrow.Size = new Size(15, 19);
			picDownArrow.SizeMode = PictureBoxSizeMode.AutoSize;
			picDownArrow.TabIndex = 9;
			picDownArrow.TabStop = false;
			picDownArrow.Visible = false;
			// 
			// picWX
			// 
			picWX.BackColor = SystemColors.Window;
			picWX.Cursor = Cursors.Default;
			picWX.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picWX.ForeColor = Color.Black;
			picWX.Image = (Image)resources.GetObject("picWX.Image");
			picWX.Location = new Point(8, 33);
			picWX.Name = "picWX";
			picWX.RightToLeft = RightToLeft.No;
			picWX.Size = new Size(57, 42);
			picWX.SizeMode = PictureBoxSizeMode.AutoSize;
			picWX.TabIndex = 8;
			picWX.TabStop = false;
			// 
			// picENC
			// 
			picENC.BackColor = SystemColors.Window;
			picENC.Cursor = Cursors.Default;
			picENC.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picENC.ForeColor = Color.Black;
			picENC.Image = (Image)resources.GetObject("picENC.Image");
			picENC.Location = new Point(9, 316);
			picENC.Name = "picENC";
			picENC.RightToLeft = RightToLeft.No;
			picENC.Size = new Size(57, 90);
			picENC.SizeMode = PictureBoxSizeMode.AutoSize;
			picENC.TabIndex = 7;
			picENC.TabStop = false;
			// 
			// PicOnline2
			// 
			PicOnline2.BackColor = SystemColors.Window;
			PicOnline2.Cursor = Cursors.Default;
			PicOnline2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			PicOnline2.ForeColor = Color.Black;
			PicOnline2.Image = (Image)resources.GetObject("PicOnline2.Image");
			PicOnline2.Location = new Point(71, 161);
			PicOnline2.Name = "PicOnline2";
			PicOnline2.RightToLeft = RightToLeft.No;
			PicOnline2.Size = new Size(149, 17);
			PicOnline2.SizeMode = PictureBoxSizeMode.AutoSize;
			PicOnline2.TabIndex = 6;
			PicOnline2.TabStop = false;
			// 
			// PicLO
			// 
			PicLO.BackColor = SystemColors.Control;
			PicLO.Cursor = Cursors.Default;
			PicLO.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			PicLO.ForeColor = SystemColors.ControlText;
			PicLO.Image = (Image)resources.GetObject("PicLO.Image");
			PicLO.Location = new Point(666, 144);
			PicLO.Name = "PicLO";
			PicLO.RightToLeft = RightToLeft.No;
			PicLO.Size = new Size(98, 17);
			PicLO.SizeMode = PictureBoxSizeMode.AutoSize;
			PicLO.TabIndex = 4;
			PicLO.TabStop = false;
			// 
			// picHOld
			// 
			picHOld.BackColor = SystemColors.Control;
			picHOld.Cursor = Cursors.Default;
			picHOld.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picHOld.ForeColor = SystemColors.ControlText;
			picHOld.Image = (Image)resources.GetObject("picHOld.Image");
			picHOld.Location = new Point(514, 145);
			picHOld.Name = "picHOld";
			picHOld.RightToLeft = RightToLeft.No;
			picHOld.Size = new Size(151, 16);
			picHOld.SizeMode = PictureBoxSizeMode.AutoSize;
			picHOld.TabIndex = 3;
			picHOld.TabStop = false;
			// 
			// PicOnline1
			// 
			PicOnline1.BackColor = SystemColors.Window;
			PicOnline1.Cursor = Cursors.Default;
			PicOnline1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			PicOnline1.ForeColor = Color.Black;
			PicOnline1.Image = (Image)resources.GetObject("PicOnline1.Image");
			PicOnline1.Location = new Point(5, 161);
			PicOnline1.Name = "PicOnline1";
			PicOnline1.RightToLeft = RightToLeft.No;
			PicOnline1.Size = new Size(66, 154);
			PicOnline1.SizeMode = PictureBoxSizeMode.AutoSize;
			PicOnline1.TabIndex = 2;
			PicOnline1.TabStop = false;
			// 
			// picLowBatt
			// 
			picLowBatt.BackColor = SystemColors.Control;
			picLowBatt.Cursor = Cursors.Default;
			picLowBatt.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picLowBatt.ForeColor = SystemColors.ControlText;
			picLowBatt.Image = (Image)resources.GetObject("picLowBatt.Image");
			picLowBatt.Location = new Point(222, 144);
			picLowBatt.Name = "picLowBatt";
			picLowBatt.RightToLeft = RightToLeft.No;
			picLowBatt.Size = new Size(188, 18);
			picLowBatt.SizeMode = PictureBoxSizeMode.AutoSize;
			picLowBatt.TabIndex = 1;
			picLowBatt.TabStop = false;
			picLowBatt.Visible = false;
			// 
			// PicCC
			// 
			PicCC.BackColor = SystemColors.Control;
			PicCC.Cursor = Cursors.Default;
			PicCC.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			PicCC.ForeColor = SystemColors.ControlText;
			PicCC.Image = (Image)resources.GetObject("PicCC.Image");
			PicCC.Location = new Point(408, 145);
			PicCC.Name = "PicCC";
			PicCC.RightToLeft = RightToLeft.No;
			PicCC.Size = new Size(105, 17);
			PicCC.SizeMode = PictureBoxSizeMode.AutoSize;
			PicCC.TabIndex = 0;
			PicCC.TabStop = false;
			PicCC.Visible = false;
			// 
			// _lblDisp_9
			// 
			_lblDisp_9.Anchor = AnchorStyles.Left | AnchorStyles.Right;
			_lblDisp_9.AutoSize = true;
			_lblDisp_9.BackColor = Color.Transparent;
			_lblDisp_9.Cursor = Cursors.Default;
			_lblDisp_9.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_9.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_9, 9);
			_lblDisp_9.Location = new Point(477, 190);
			_lblDisp_9.Name = "_lblDisp_9";
			_lblDisp_9.Size = new Size(27, 16);
			_lblDisp_9.TabIndex = 25;
			_lblDisp_9.Text = "111";
			_lblDisp_9.TextAlign = ContentAlignment.MiddleRight;
			// 
			// imgClearALl
			// 
			imgClearALl.BackColor = Color.Transparent;
			imgClearALl.Cursor = Cursors.Default;
			imgClearALl.Location = new Point(582, 29);
			imgClearALl.Name = "imgClearALl";
			imgClearALl.Size = new Size(67, 25);
			imgClearALl.TabIndex = 26;
			imgClearALl.TabStop = false;
			// 
			// _imgKey_46
			// 
			_imgKey_46.BackColor = Color.Transparent;
			_imgKey_46.Cursor = Cursors.Default;
			_imgKey_46.ErrorImage = null;
			imgKey.SetIndex(_imgKey_46, 46);
			_imgKey_46.Location = new Point(657, 380);
			_imgKey_46.Name = "_imgKey_46";
			_imgKey_46.Size = new Size(30, 28);
			_imgKey_46.TabIndex = 27;
			_imgKey_46.TabStop = false;
			// 
			// _imgKey_45
			// 
			_imgKey_45.BackColor = Color.Transparent;
			_imgKey_45.Cursor = Cursors.Default;
			_imgKey_45.ErrorImage = null;
			imgKey.SetIndex(_imgKey_45, 45);
			_imgKey_45.Location = new Point(693, 371);
			_imgKey_45.Name = "_imgKey_45";
			_imgKey_45.Size = new Size(30, 28);
			_imgKey_45.TabIndex = 28;
			_imgKey_45.TabStop = false;
			// 
			// _imgKey_44
			// 
			_imgKey_44.BackColor = Color.Transparent;
			_imgKey_44.Cursor = Cursors.Default;
			_imgKey_44.ErrorImage = null;
			imgKey.SetIndex(_imgKey_44, 44);
			_imgKey_44.Location = new Point(723, 351);
			_imgKey_44.Name = "_imgKey_44";
			_imgKey_44.Size = new Size(43, 39);
			_imgKey_44.TabIndex = 29;
			_imgKey_44.TabStop = false;
			// 
			// _imgKey_43
			// 
			_imgKey_43.BackColor = Color.Transparent;
			_imgKey_43.Cursor = Cursors.Default;
			_imgKey_43.ErrorImage = null;
			imgKey.SetIndex(_imgKey_43, 43);
			_imgKey_43.Location = new Point(743, 312);
			_imgKey_43.Name = "_imgKey_43";
			_imgKey_43.Size = new Size(30, 54);
			_imgKey_43.TabIndex = 30;
			_imgKey_43.TabStop = false;
			// 
			// _imgKey_42
			// 
			_imgKey_42.BackColor = Color.Transparent;
			_imgKey_42.Cursor = Cursors.Default;
			_imgKey_42.ErrorImage = null;
			imgKey.SetIndex(_imgKey_42, 42);
			_imgKey_42.Location = new Point(750, 282);
			_imgKey_42.Name = "_imgKey_42";
			_imgKey_42.Size = new Size(30, 28);
			_imgKey_42.TabIndex = 31;
			_imgKey_42.TabStop = false;
			// 
			// _imgKey_41
			// 
			_imgKey_41.BackColor = Color.Transparent;
			_imgKey_41.Cursor = Cursors.Default;
			_imgKey_41.ErrorImage = null;
			imgKey.SetIndex(_imgKey_41, 41);
			_imgKey_41.Location = new Point(750, 251);
			_imgKey_41.Name = "_imgKey_41";
			_imgKey_41.Size = new Size(30, 26);
			_imgKey_41.TabIndex = 32;
			_imgKey_41.TabStop = false;
			// 
			// _imgKey_40
			// 
			_imgKey_40.BackColor = Color.Transparent;
			_imgKey_40.Cursor = Cursors.Default;
			_imgKey_40.ErrorImage = null;
			imgKey.SetIndex(_imgKey_40, 40);
			_imgKey_40.Location = new Point(734, 229);
			_imgKey_40.Name = "_imgKey_40";
			_imgKey_40.Size = new Size(29, 22);
			_imgKey_40.TabIndex = 33;
			_imgKey_40.TabStop = false;
			// 
			// _imgKey_39
			// 
			_imgKey_39.BackColor = Color.Transparent;
			_imgKey_39.Cursor = Cursors.Default;
			_imgKey_39.ErrorImage = null;
			imgKey.SetIndex(_imgKey_39, 39);
			_imgKey_39.Location = new Point(714, 207);
			_imgKey_39.Name = "_imgKey_39";
			_imgKey_39.Size = new Size(23, 24);
			_imgKey_39.TabIndex = 34;
			_imgKey_39.TabStop = false;
			// 
			// _imgKey_38
			// 
			_imgKey_38.BackColor = Color.Transparent;
			_imgKey_38.Cursor = Cursors.Default;
			_imgKey_38.ErrorImage = null;
			imgKey.SetIndex(_imgKey_38, 38);
			_imgKey_38.Location = new Point(688, 189);
			_imgKey_38.Name = "_imgKey_38";
			_imgKey_38.Size = new Size(26, 28);
			_imgKey_38.TabIndex = 35;
			_imgKey_38.TabStop = false;
			// 
			// _imgKey_37
			// 
			_imgKey_37.BackColor = Color.Transparent;
			_imgKey_37.Cursor = Cursors.Default;
			_imgKey_37.ErrorImage = null;
			imgKey.SetIndex(_imgKey_37, 37);
			_imgKey_37.Location = new Point(658, 186);
			_imgKey_37.Name = "_imgKey_37";
			_imgKey_37.Size = new Size(28, 28);
			_imgKey_37.TabIndex = 36;
			_imgKey_37.TabStop = false;
			// 
			// _imgKey_36
			// 
			_imgKey_36.BackColor = Color.Transparent;
			_imgKey_36.Cursor = Cursors.Default;
			imgKey.SetIndex(_imgKey_36, 36);
			_imgKey_36.InitialImage = null;
			_imgKey_36.Location = new Point(627, 194);
			_imgKey_36.Name = "_imgKey_36";
			_imgKey_36.Size = new Size(30, 28);
			_imgKey_36.TabIndex = 37;
			_imgKey_36.TabStop = false;
			// 
			// _imgKey_27
			// 
			_imgKey_27.BackColor = Color.Transparent;
			_imgKey_27.Cursor = Cursors.Default;
			_imgKey_27.ErrorImage = null;
			imgKey.SetIndex(_imgKey_27, 27);
			_imgKey_27.Location = new Point(567, 250);
			_imgKey_27.Name = "_imgKey_27";
			_imgKey_27.Size = new Size(30, 28);
			_imgKey_27.TabIndex = 38;
			_imgKey_27.TabStop = false;
			// 
			// _imgKey_26
			// 
			_imgKey_26.BackColor = Color.Transparent;
			_imgKey_26.Cursor = Cursors.Default;
			_imgKey_26.ErrorImage = null;
			imgKey.SetIndex(_imgKey_26, 26);
			_imgKey_26.Location = new Point(564, 282);
			_imgKey_26.Name = "_imgKey_26";
			_imgKey_26.Size = new Size(30, 28);
			_imgKey_26.TabIndex = 39;
			_imgKey_26.TabStop = false;
			// 
			// _shpSig_0
			// 
			_shpSig_0.BackColor = Color.Red;
			_shpSig_0.BorderStyle = BorderStyle.FixedSingle;
			_shpSig_0.ForeColor = Color.Black;
			shpSig.SetIndex(_shpSig_0, 0);
			_shpSig_0.Location = new Point(533, 101);
			_shpSig_0.Name = "_shpSig_0";
			_shpSig_0.Size = new Size(7, 11);
			_shpSig_0.TabIndex = 40;
			_shpSig_0.Text = "_shpSig_0";
			_shpSig_0.Visible = false;
			// 
			// _lblCursor_1
			// 
			_lblCursor_1.BackColor = Color.Transparent;
			_lblCursor_1.Cursor = Cursors.Default;
			_lblCursor_1.Font = new Font("Arial", 9.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
			_lblCursor_1.ForeColor = Color.FromArgb(255, 128, 0);
			lblCursor.SetIndex(_lblCursor_1, 1);
			_lblCursor_1.Location = new Point(105, 293);
			_lblCursor_1.Name = "_lblCursor_1";
			_lblCursor_1.RightToLeft = RightToLeft.No;
			_lblCursor_1.Size = new Size(153, 22);
			_lblCursor_1.TabIndex = 21;
			_lblCursor_1.Text = "___________";
			_lblCursor_1.Visible = false;
			// 
			// _lblCursor_2
			// 
			_lblCursor_2.BackColor = Color.Transparent;
			_lblCursor_2.Cursor = Cursors.Default;
			_lblCursor_2.Font = new Font("Georgia", 9.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
			_lblCursor_2.ForeColor = Color.FromArgb(255, 128, 0);
			lblCursor.SetIndex(_lblCursor_2, 2);
			_lblCursor_2.Location = new Point(105, 333);
			_lblCursor_2.Name = "_lblCursor_2";
			_lblCursor_2.RightToLeft = RightToLeft.No;
			_lblCursor_2.Size = new Size(153, 12);
			_lblCursor_2.TabIndex = 18;
			_lblCursor_2.Text = "-----------";
			_lblCursor_2.Visible = false;
			// 
			// _lblCursor_0
			// 
			_lblCursor_0.BackColor = Color.Transparent;
			_lblCursor_0.Cursor = Cursors.Default;
			_lblCursor_0.Font = new Font("Arial", 9.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
			_lblCursor_0.ForeColor = Color.FromArgb(255, 128, 0);
			lblCursor.SetIndex(_lblCursor_0, 0);
			_lblCursor_0.Location = new Point(105, 265);
			_lblCursor_0.Name = "_lblCursor_0";
			_lblCursor_0.RightToLeft = RightToLeft.No;
			_lblCursor_0.Size = new Size(137, 24);
			_lblCursor_0.TabIndex = 17;
			_lblCursor_0.Text = "_____________________";
			// 
			// _shpIndicate_4
			// 
			_shpIndicate_4.BackColor = Color.FromArgb(255, 153, 0);
			_shpIndicate_4.BorderStyle = BorderStyle.FixedSingle;
			shpIndicate.SetIndex(_shpIndicate_4, 4);
			_shpIndicate_4.Location = new Point(407, 387);
			_shpIndicate_4.Name = "_shpIndicate_4";
			_shpIndicate_4.Size = new Size(57, 16);
			_shpIndicate_4.TabIndex = 48;
			// 
			// _shpIndicate_3
			// 
			_shpIndicate_3.BackColor = Color.FromArgb(255, 153, 0);
			_shpIndicate_3.BorderStyle = BorderStyle.FixedSingle;
			shpIndicate.SetIndex(_shpIndicate_3, 3);
			_shpIndicate_3.Location = new Point(406, 344);
			_shpIndicate_3.Name = "_shpIndicate_3";
			_shpIndicate_3.Size = new Size(57, 16);
			_shpIndicate_3.TabIndex = 49;
			// 
			// _shpIndicate_2
			// 
			_shpIndicate_2.BackColor = Color.FromArgb(255, 153, 0);
			_shpIndicate_2.BorderStyle = BorderStyle.FixedSingle;
			shpIndicate.SetIndex(_shpIndicate_2, 2);
			_shpIndicate_2.Location = new Point(407, 298);
			_shpIndicate_2.Name = "_shpIndicate_2";
			_shpIndicate_2.Size = new Size(57, 16);
			_shpIndicate_2.TabIndex = 50;
			// 
			// _shpIndicate_1
			// 
			_shpIndicate_1.BackColor = Color.FromArgb(255, 153, 0);
			_shpIndicate_1.BorderStyle = BorderStyle.FixedSingle;
			shpIndicate.SetIndex(_shpIndicate_1, 1);
			_shpIndicate_1.Location = new Point(406, 255);
			_shpIndicate_1.Name = "_shpIndicate_1";
			_shpIndicate_1.Size = new Size(57, 16);
			_shpIndicate_1.TabIndex = 51;
			// 
			// _shpIndicate_0
			// 
			_shpIndicate_0.BackColor = Color.FromArgb(255, 153, 0);
			_shpIndicate_0.BorderStyle = BorderStyle.FixedSingle;
			shpIndicate.SetIndex(_shpIndicate_0, 0);
			_shpIndicate_0.Location = new Point(405, 210);
			_shpIndicate_0.Name = "_shpIndicate_0";
			_shpIndicate_0.Size = new Size(101, 16);
			_shpIndicate_0.TabIndex = 52;
			// 
			// _lblDisp_7
			// 
			_lblDisp_7.AutoSize = true;
			_lblDisp_7.BackColor = Color.Transparent;
			_lblDisp_7.Cursor = Cursors.Default;
			_lblDisp_7.FlatStyle = FlatStyle.Flat;
			_lblDisp_7.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_7.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_7, 7);
			_lblDisp_7.Location = new Point(265, 306);
			_lblDisp_7.Name = "_lblDisp_7";
			_lblDisp_7.RightToLeft = RightToLeft.No;
			_lblDisp_7.Size = new Size(79, 16);
			_lblDisp_7.TabIndex = 22;
			_lblDisp_7.Text = "LBLMOD 07";
			// 
			// _lblDisp_6
			// 
			_lblDisp_6.AutoSize = true;
			_lblDisp_6.BackColor = Color.Transparent;
			_lblDisp_6.Cursor = Cursors.Default;
			_lblDisp_6.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_6.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_6, 6);
			_lblDisp_6.Location = new Point(102, 379);
			_lblDisp_6.Name = "_lblDisp_6";
			_lblDisp_6.RightToLeft = RightToLeft.No;
			_lblDisp_6.Size = new Size(50, 16);
			_lblDisp_6.TabIndex = 20;
			_lblDisp_6.Text = "LBLID6";
			// 
			// _lblDisp_0
			// 
			_lblDisp_0.AutoSize = true;
			_lblDisp_0.BackColor = Color.Transparent;
			_lblDisp_0.Cursor = Cursors.Default;
			_lblDisp_0.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_0.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_0, 0);
			_lblDisp_0.Location = new Point(171, 210);
			_lblDisp_0.Name = "_lblDisp_0";
			_lblDisp_0.RightToLeft = RightToLeft.No;
			_lblDisp_0.Size = new Size(46, 16);
			_lblDisp_0.TabIndex = 19;
			_lblDisp_0.Text = "Label3";
			_lblDisp_0.TextAlign = ContentAlignment.TopCenter;
			// 
			// _lblDisp_5
			// 
			_lblDisp_5.AutoSize = true;
			_lblDisp_5.BackColor = Color.Transparent;
			_lblDisp_5.Cursor = Cursors.Default;
			_lblDisp_5.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_5.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_5, 5);
			_lblDisp_5.Location = new Point(102, 349);
			_lblDisp_5.Name = "_lblDisp_5";
			_lblDisp_5.RightToLeft = RightToLeft.No;
			_lblDisp_5.Size = new Size(46, 16);
			_lblDisp_5.TabIndex = 16;
			_lblDisp_5.Text = "Label3";
			// 
			// _lblDisp_4
			// 
			_lblDisp_4.AutoSize = true;
			_lblDisp_4.BackColor = Color.Transparent;
			_lblDisp_4.Cursor = Cursors.Default;
			_lblDisp_4.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_4.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_4, 4);
			_lblDisp_4.Location = new Point(102, 323);
			_lblDisp_4.Name = "_lblDisp_4";
			_lblDisp_4.RightToLeft = RightToLeft.No;
			_lblDisp_4.Size = new Size(46, 16);
			_lblDisp_4.TabIndex = 15;
			_lblDisp_4.Text = "Label3";
			// 
			// _lblDisp_2
			// 
			_lblDisp_2.AutoSize = true;
			_lblDisp_2.BackColor = Color.Transparent;
			_lblDisp_2.Cursor = Cursors.Default;
			_lblDisp_2.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_2.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_2, 2);
			_lblDisp_2.Location = new Point(102, 262);
			_lblDisp_2.Name = "_lblDisp_2";
			_lblDisp_2.RightToLeft = RightToLeft.No;
			_lblDisp_2.Size = new Size(46, 16);
			_lblDisp_2.TabIndex = 14;
			_lblDisp_2.Text = "Label3";
			// 
			// _lblDisp_1
			// 
			_lblDisp_1.AutoSize = true;
			_lblDisp_1.BackColor = Color.Transparent;
			_lblDisp_1.Cursor = Cursors.Default;
			_lblDisp_1.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_1.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_1, 1);
			_lblDisp_1.Location = new Point(102, 237);
			_lblDisp_1.Name = "_lblDisp_1";
			_lblDisp_1.RightToLeft = RightToLeft.No;
			_lblDisp_1.Size = new Size(46, 16);
			_lblDisp_1.TabIndex = 13;
			_lblDisp_1.Text = "Label3";
			// 
			// _lblDisp_3
			// 
			_lblDisp_3.AutoSize = true;
			_lblDisp_3.BackColor = Color.Transparent;
			_lblDisp_3.Cursor = Cursors.Default;
			_lblDisp_3.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_3.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_3, 3);
			_lblDisp_3.Location = new Point(103, 288);
			_lblDisp_3.Name = "_lblDisp_3";
			_lblDisp_3.RightToLeft = RightToLeft.No;
			_lblDisp_3.Size = new Size(46, 16);
			_lblDisp_3.TabIndex = 12;
			_lblDisp_3.Text = "Label3";
			// 
			// _lblDisp_8
			// 
			_lblDisp_8.AutoSize = true;
			_lblDisp_8.BackColor = Color.Transparent;
			_lblDisp_8.Cursor = Cursors.Default;
			_lblDisp_8.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_8.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_8, 8);
			_lblDisp_8.Location = new Point(102, 189);
			_lblDisp_8.Name = "_lblDisp_8";
			_lblDisp_8.RightToLeft = RightToLeft.No;
			_lblDisp_8.Size = new Size(45, 16);
			_lblDisp_8.TabIndex = 11;
			_lblDisp_8.Text = "LBL08";
			// 
			// lblBat
			// 
			lblBat.AutoSize = true;
			lblBat.BackColor = Color.Transparent;
			lblBat.Cursor = Cursors.Default;
			lblBat.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblBat.ForeColor = Color.FromArgb(255, 153, 0);
			lblBat.Location = new Point(471, 280);
			lblBat.Name = "lblBat";
			lblBat.RightToLeft = RightToLeft.No;
			lblBat.Size = new Size(39, 14);
			lblBat.TabIndex = 5;
			lblBat.Text = "0.00 V";
			lblBat.TextAlign = ContentAlignment.TopRight;
			// 
			// imgKey
			// 
			// 
			// MainMenu1
			// 
			MainMenu1.BackColor = SystemColors.ControlLight;
			MainMenu1.Items.AddRange(new ToolStripItem[] { mnuEdit, mnuJump });
			MainMenu1.Location = new Point(0, 0);
			MainMenu1.Name = "MainMenu1";
			MainMenu1.Size = new Size(794, 24);
			MainMenu1.TabIndex = 83;
			// 
			// mnuEdit
			// 
			mnuEdit.DropDownItems.AddRange(new ToolStripItem[] { mnuEnableLog, SetupAudioRecordingToolStripMenuItem, mnuEditViewLog, mnuEditF, mnuEditJump, mnuToolsNegDelay, ShowHideMainWindowToolStripMenuItem, mnuEditExit });
			mnuEdit.Name = "mnuEdit";
			mnuEdit.Size = new Size(48, 20);
			mnuEdit.Text = "&Tools";
			// 
			// mnuEnableLog
			// 
			mnuEnableLog.Name = "mnuEnableLog";
			mnuEnableLog.Size = new Size(225, 22);
			mnuEnableLog.Text = "E&nable Logging";
			// 
			// mnuEditViewLog
			// 
			mnuEditViewLog.Name = "mnuEditViewLog";
			mnuEditViewLog.ShortcutKeys = Keys.Control | Keys.L;
			mnuEditViewLog.Size = new Size(225, 22);
			mnuEditViewLog.Text = "O&pen Log Window...";
			// 
			// mnuEditF
			// 
			mnuEditF.DropDownItems.AddRange(new ToolStripItem[] { mnuEditFont, mnuEditFontColor });
			mnuEditF.Name = "mnuEditF";
			mnuEditF.Size = new Size(225, 22);
			mnuEditF.Text = "&Font";
			// 
			// mnuEditFont
			// 
			mnuEditFont.Name = "mnuEditFont";
			mnuEditFont.ShortcutKeys = Keys.Control | Keys.F;
			mnuEditFont.Size = new Size(190, 22);
			mnuEditFont.Text = "&Choose Font...";
			// 
			// mnuEditFontColor
			// 
			mnuEditFontColor.Name = "mnuEditFontColor";
			mnuEditFontColor.ShortcutKeys = Keys.Control | Keys.C;
			mnuEditFontColor.Size = new Size(190, 22);
			mnuEditFontColor.Text = "Font &Colour...";
			// 
			// mnuEditJump
			// 
			mnuEditJump.Name = "mnuEditJump";
			mnuEditJump.ShortcutKeys = Keys.Control | Keys.J;
			mnuEditJump.Size = new Size(225, 22);
			mnuEditJump.Text = "&Jump To Frequency...";
			// 
			// mnuToolsNegDelay
			// 
			mnuToolsNegDelay.DropDownItems.AddRange(new ToolStripItem[] { mnuToolsNegDlyEnable, mnuToolsNegDlyTime });
			mnuToolsNegDelay.Name = "mnuToolsNegDelay";
			mnuToolsNegDelay.Size = new Size(225, 22);
			mnuToolsNegDelay.Text = "Negati&ve Delay";
			// 
			// mnuToolsNegDlyEnable
			// 
			mnuToolsNegDlyEnable.Name = "mnuToolsNegDlyEnable";
			mnuToolsNegDlyEnable.ShortcutKeys = Keys.F2;
			mnuToolsNegDlyEnable.Size = new Size(166, 22);
			mnuToolsNegDlyEnable.Text = "E&nabled";
			// 
			// mnuToolsNegDlyTime
			// 
			mnuToolsNegDlyTime.Name = "mnuToolsNegDlyTime";
			mnuToolsNegDlyTime.ShortcutKeys = Keys.F3;
			mnuToolsNegDlyTime.Size = new Size(166, 22);
			mnuToolsNegDlyTime.Text = "Set Timeout...";
			// 
			// ShowHideMainWindowToolStripMenuItem
			// 
			ShowHideMainWindowToolStripMenuItem.Name = "ShowHideMainWindowToolStripMenuItem";
			ShowHideMainWindowToolStripMenuItem.Size = new Size(225, 22);
			ShowHideMainWindowToolStripMenuItem.Text = "Show/Hide Main Window";
			// 
			// mnuEditExit
			// 
			mnuEditExit.Name = "mnuEditExit";
			mnuEditExit.ShortcutKeys = Keys.Control | Keys.X;
			mnuEditExit.Size = new Size(225, 22);
			mnuEditExit.Text = "E&xit";
			// 
			// mnuJump
			// 
			mnuJump.DropDownItems.AddRange(new ToolStripItem[] { ToolStripMenuItem1, mnuJScan, _mnuJServMain_0, mnuJCust, mnuJCC, mnuJWX, mnuJFTO });
			mnuJump.Name = "mnuJump";
			mnuJump.Size = new Size(48, 20);
			mnuJump.Text = "&Jump";
			// 
			// ToolStripMenuItem1
			// 
			ToolStripMenuItem1.Name = "ToolStripMenuItem1";
			ToolStripMenuItem1.ShortcutKeys = Keys.Control | Keys.J;
			ToolStripMenuItem1.Size = new Size(225, 22);
			ToolStripMenuItem1.Text = "&Jump To Frequency...";
			// 
			// mnuJScan
			// 
			mnuJScan.Name = "mnuJScan";
			mnuJScan.ShortcutKeys = Keys.F1;
			mnuJScan.Size = new Size(225, 22);
			mnuJScan.Text = "Scan Mode";
			// 
			// _mnuJServMain_0
			// 
			_mnuJServMain_0.DropDownItems.AddRange(new ToolStripItem[] { _mnuJServ_1, _mnuJServ_2, _mnuJServ_3, _mnuJServ_4, _mnuJServ_5, _mnuJServ_6, _mnuJServ_7, _mnuJServ_8, _mnuJServ_9, _mnuJServ_10, _mnuJServ_11, _mnuJServ_12, _mnuJServ_13 });
			_mnuJServMain_0.Name = "_mnuJServMain_0";
			_mnuJServMain_0.Size = new Size(225, 22);
			_mnuJServMain_0.Text = "&Service Scan";
			// 
			// _mnuJServ_1
			// 
			_mnuJServ_1.Name = "_mnuJServ_1";
			_mnuJServ_1.ShortcutKeys = Keys.Control | Keys.P;
			_mnuJServ_1.Size = new Size(196, 22);
			_mnuJServ_1.Text = "Public Safety";
			// 
			// _mnuJServ_2
			// 
			_mnuJServ_2.Name = "_mnuJServ_2";
			_mnuJServ_2.ShortcutKeys = Keys.Control | Keys.N;
			_mnuJServ_2.Size = new Size(196, 22);
			_mnuJServ_2.Text = "News";
			// 
			// _mnuJServ_3
			// 
			_mnuJServ_3.Name = "_mnuJServ_3";
			_mnuJServ_3.ShortcutKeys = Keys.Control | Keys.H;
			_mnuJServ_3.Size = new Size(196, 22);
			_mnuJServ_3.Text = "Amateur Radio";
			// 
			// _mnuJServ_4
			// 
			_mnuJServ_4.Name = "_mnuJServ_4";
			_mnuJServ_4.ShortcutKeys = Keys.Control | Keys.M;
			_mnuJServ_4.Size = new Size(196, 22);
			_mnuJServ_4.Text = "Marine";
			// 
			// _mnuJServ_5
			// 
			_mnuJServ_5.Name = "_mnuJServ_5";
			_mnuJServ_5.ShortcutKeys = Keys.Control | Keys.R;
			_mnuJServ_5.Size = new Size(196, 22);
			_mnuJServ_5.Text = "Rail Road";
			// 
			// _mnuJServ_6
			// 
			_mnuJServ_6.Name = "_mnuJServ_6";
			_mnuJServ_6.ShortcutKeys = Keys.Control | Keys.A;
			_mnuJServ_6.Size = new Size(196, 22);
			_mnuJServ_6.Text = "Aircraft";
			// 
			// _mnuJServ_7
			// 
			_mnuJServ_7.Name = "_mnuJServ_7";
			_mnuJServ_7.ShortcutKeys = Keys.Control | Keys.C;
			_mnuJServ_7.Size = new Size(196, 22);
			_mnuJServ_7.Text = "CB Radio";
			// 
			// _mnuJServ_8
			// 
			_mnuJServ_8.Name = "_mnuJServ_8";
			_mnuJServ_8.ShortcutKeys = Keys.Control | Keys.F;
			_mnuJServ_8.Size = new Size(196, 22);
			_mnuJServ_8.Text = "FRS/GMRS";
			// 
			// _mnuJServ_9
			// 
			_mnuJServ_9.Name = "_mnuJServ_9";
			_mnuJServ_9.ShortcutKeys = Keys.Control | Keys.I;
			_mnuJServ_9.Size = new Size(196, 22);
			_mnuJServ_9.Text = "Racing";
			// 
			// _mnuJServ_10
			// 
			_mnuJServ_10.Name = "_mnuJServ_10";
			_mnuJServ_10.ShortcutKeys = Keys.Control | Keys.T;
			_mnuJServ_10.Size = new Size(196, 22);
			_mnuJServ_10.Text = "TV";
			// 
			// _mnuJServ_11
			// 
			_mnuJServ_11.Name = "_mnuJServ_11";
			_mnuJServ_11.ShortcutKeys = Keys.Control | Keys.B;
			_mnuJServ_11.Size = new Size(196, 22);
			_mnuJServ_11.Text = "Broadcast FM";
			// 
			// _mnuJServ_12
			// 
			_mnuJServ_12.Name = "_mnuJServ_12";
			_mnuJServ_12.ShortcutKeys = Keys.Control | Keys.S;
			_mnuJServ_12.Size = new Size(196, 22);
			_mnuJServ_12.Text = "Special";
			// 
			// _mnuJServ_13
			// 
			_mnuJServ_13.Name = "_mnuJServ_13";
			_mnuJServ_13.ShortcutKeys = Keys.Control | Keys.L;
			_mnuJServ_13.Size = new Size(196, 22);
			_mnuJServ_13.Text = "Military";
			// 
			// mnuJCust
			// 
			mnuJCust.Name = "mnuJCust";
			mnuJCust.ShortcutKeys = Keys.F2;
			mnuJCust.Size = new Size(225, 22);
			mnuJCust.Text = "Custom Search";
			// 
			// mnuJCC
			// 
			mnuJCC.Name = "mnuJCC";
			mnuJCC.ShortcutKeys = Keys.F3;
			mnuJCC.Size = new Size(225, 22);
			mnuJCC.Text = "Close Call Only";
			// 
			// mnuJWX
			// 
			mnuJWX.DropDownItems.AddRange(new ToolStripItem[] { _mnuWX_0, _mnuWX_1, _mnuWX_2, _mnuWX_3, _mnuWX_4, _mnuWX_5, _mnuWX_6, _mnuWX_7 });
			mnuJWX.Name = "mnuJWX";
			mnuJWX.Size = new Size(225, 22);
			mnuJWX.Text = "Weather";
			// 
			// _mnuWX_0
			// 
			_mnuWX_0.Name = "_mnuWX_0";
			_mnuWX_0.ShortcutKeys = Keys.F4;
			_mnuWX_0.Size = new Size(171, 22);
			_mnuWX_0.Text = "Normal Search";
			// 
			// _mnuWX_1
			// 
			_mnuWX_1.Name = "_mnuWX_1";
			_mnuWX_1.Size = new Size(171, 22);
			_mnuWX_1.Text = "Alert Only";
			// 
			// _mnuWX_2
			// 
			_mnuWX_2.Name = "_mnuWX_2";
			_mnuWX_2.Size = new Size(171, 22);
			_mnuWX_2.Text = "SAME 1";
			// 
			// _mnuWX_3
			// 
			_mnuWX_3.Name = "_mnuWX_3";
			_mnuWX_3.Size = new Size(171, 22);
			_mnuWX_3.Text = "SAME 2";
			// 
			// _mnuWX_4
			// 
			_mnuWX_4.Name = "_mnuWX_4";
			_mnuWX_4.Size = new Size(171, 22);
			_mnuWX_4.Text = "SAME 3";
			// 
			// _mnuWX_5
			// 
			_mnuWX_5.Name = "_mnuWX_5";
			_mnuWX_5.Size = new Size(171, 22);
			_mnuWX_5.Text = "SAME 4";
			// 
			// _mnuWX_6
			// 
			_mnuWX_6.Name = "_mnuWX_6";
			_mnuWX_6.Size = new Size(171, 22);
			_mnuWX_6.Text = "SAME 5";
			// 
			// _mnuWX_7
			// 
			_mnuWX_7.Name = "_mnuWX_7";
			_mnuWX_7.Size = new Size(171, 22);
			_mnuWX_7.Text = "FIPS Search";
			// 
			// mnuJFTO
			// 
			mnuJFTO.Name = "mnuJFTO";
			mnuJFTO.ShortcutKeys = Keys.F5;
			mnuJFTO.Size = new Size(225, 22);
			mnuJFTO.Text = "Fire Tone Out";
			// 
			// sldOpacity
			// 
			sldOpacity.Location = new Point(577, 74);
			sldOpacity.Minimum = 2;
			sldOpacity.Name = "sldOpacity";
			sldOpacity.Size = new Size(78, 45);
			sldOpacity.TabIndex = 84;
			sldOpacity.TickStyle = TickStyle.TopLeft;
			sldOpacity.Value = 10;
			// 
			// chkTopMost
			// 
			chkTopMost.AutoSize = true;
			chkTopMost.ForeColor = Color.FromArgb(255, 128, 0);
			chkTopMost.Location = new Point(585, 118);
			chkTopMost.Name = "chkTopMost";
			chkTopMost.Size = new Size(60, 18);
			chkTopMost.TabIndex = 86;
			chkTopMost.Text = "&On Top";
			chkTopMost.UseVisualStyleBackColor = true;
			// 
			// ColorDialog1
			// 
			ColorDialog1.AnyColor = true;
			// 
			// SetupAudioRecordingToolStripMenuItem
			// 
			SetupAudioRecordingToolStripMenuItem.Name = "SetupAudioRecordingToolStripMenuItem";
			SetupAudioRecordingToolStripMenuItem.Size = new Size(225, 22);
			SetupAudioRecordingToolStripMenuItem.Text = "Setup Audio Recording...";
			// 
			// frmCtlLCARS
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.Black;
			BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
			BackgroundImageLayout = ImageLayout.None;
			ClientSize = new Size(794, 421);
			Controls.Add(chkTopMost);
			Controls.Add(Label1);
			Controls.Add(sldOpacity);
			Controls.Add(_imgKey_19);
			Controls.Add(picCloseCallACt);
			Controls.Add(picAlertLED);
			Controls.Add(picUpArrow);
			Controls.Add(picDownArrow);
			Controls.Add(picWX);
			Controls.Add(picENC);
			Controls.Add(PicOnline2);
			Controls.Add(PicLO);
			Controls.Add(picHOld);
			Controls.Add(PicOnline1);
			Controls.Add(picLowBatt);
			Controls.Add(PicCC);
			Controls.Add(_lblDisp_9);
			Controls.Add(imgClearALl);
			Controls.Add(_imgKey_46);
			Controls.Add(_imgKey_45);
			Controls.Add(_imgKey_44);
			Controls.Add(_imgKey_43);
			Controls.Add(_imgKey_42);
			Controls.Add(_imgKey_41);
			Controls.Add(_imgKey_40);
			Controls.Add(_imgKey_39);
			Controls.Add(_imgKey_38);
			Controls.Add(_imgKey_37);
			Controls.Add(_imgKey_36);
			Controls.Add(_imgKey_27);
			Controls.Add(_imgKey_26);
			Controls.Add(_shpSig_0);
			Controls.Add(_imgKey_25);
			Controls.Add(_imgKey_24);
			Controls.Add(_imgKey_23);
			Controls.Add(_imgKey_22);
			Controls.Add(_imgKey_21);
			Controls.Add(_imgKey_32);
			Controls.Add(_imgKey_35);
			Controls.Add(_shpIndicate_4);
			Controls.Add(_shpIndicate_3);
			Controls.Add(_shpIndicate_2);
			Controls.Add(_shpIndicate_1);
			Controls.Add(_shpIndicate_0);
			Controls.Add(_lblDisp_7);
			Controls.Add(_lblDisp_6);
			Controls.Add(_lblDisp_0);
			Controls.Add(_lblDisp_5);
			Controls.Add(_lblDisp_4);
			Controls.Add(_lblDisp_2);
			Controls.Add(_lblDisp_1);
			Controls.Add(_lblDisp_3);
			Controls.Add(_lblDisp_8);
			Controls.Add(lblBat);
			Controls.Add(_imgKey_34);
			Controls.Add(_imgKey_33);
			Controls.Add(_imgKey_31);
			Controls.Add(_imgKey_30);
			Controls.Add(_imgKey_29);
			Controls.Add(_imgKey_16);
			Controls.Add(_imgKey_18);
			Controls.Add(_imgKey_17);
			Controls.Add(_imgKey_15);
			Controls.Add(_imgKey_9);
			Controls.Add(_imgKey_6);
			Controls.Add(_imgKey_3);
			Controls.Add(_imgKey_0);
			Controls.Add(_imgKey_8);
			Controls.Add(_imgKey_5);
			Controls.Add(_imgKey_2);
			Controls.Add(_imgKey_14);
			Controls.Add(_imgKey_7);
			Controls.Add(_imgKey_4);
			Controls.Add(_imgKey_1);
			Controls.Add(_imgKey_13);
			Controls.Add(_imgKey_12);
			Controls.Add(_imgKey_11);
			Controls.Add(_imgKey_10);
			Controls.Add(_imgKey_20);
			Controls.Add(_imgKey_28);
			Controls.Add(MainMenu1);
			Controls.Add(_lblCursor_0);
			Controls.Add(_lblCursor_2);
			Controls.Add(_lblCursor_1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			ForeColor = Color.FromArgb(181, 194, 182);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(11, 57);
			Name = "frmCtlLCARS";
			RightToLeft = RightToLeft.No;
			Text = "LCARS Control";
			((System.ComponentModel.ISupportInitialize)_imgKey_25).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_24).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_23).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_22).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_21).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_32).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_35).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_34).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_33).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_31).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_30).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_29).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_16).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_18).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_17).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_15).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_9).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_6).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_3).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_0).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_8).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_5).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_2).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_14).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_7).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_4).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_1).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_13).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_12).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_11).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_10).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_20).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_28).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_19).EndInit();
			((System.ComponentModel.ISupportInitialize)picCloseCallACt).EndInit();
			((System.ComponentModel.ISupportInitialize)picAlertLED).EndInit();
			((System.ComponentModel.ISupportInitialize)picUpArrow).EndInit();
			((System.ComponentModel.ISupportInitialize)picDownArrow).EndInit();
			((System.ComponentModel.ISupportInitialize)picWX).EndInit();
			((System.ComponentModel.ISupportInitialize)picENC).EndInit();
			((System.ComponentModel.ISupportInitialize)PicOnline2).EndInit();
			((System.ComponentModel.ISupportInitialize)PicLO).EndInit();
			((System.ComponentModel.ISupportInitialize)picHOld).EndInit();
			((System.ComponentModel.ISupportInitialize)PicOnline1).EndInit();
			((System.ComponentModel.ISupportInitialize)picLowBatt).EndInit();
			((System.ComponentModel.ISupportInitialize)PicCC).EndInit();
			((System.ComponentModel.ISupportInitialize)imgClearALl).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_46).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_45).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_44).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_43).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_42).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_41).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_40).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_39).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_38).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_37).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_36).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_27).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgKey_26).EndInit();
			((System.ComponentModel.ISupportInitialize)imgKey).EndInit();
			((System.ComponentModel.ISupportInitialize)lblCursor).EndInit();
			((System.ComponentModel.ISupportInitialize)lblDisp).EndInit();
			((System.ComponentModel.ISupportInitialize)shpIndicate).EndInit();
			((System.ComponentModel.ISupportInitialize)shpSig).EndInit();
			MainMenu1.ResumeLayout(false);
			MainMenu1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)sldOpacity).EndInit();
			Activated += new EventHandler(frmCtlLCARS_Activated);
			Load += new EventHandler(frmCtlLCARS_Load);
			FormClosed += new FormClosedEventHandler(frmCtlLCARS_FormClosed);
			ResumeLayout(false);
			PerformLayout();

		}
		internal FontDialog FontDialog1;
		public ToolStripMenuItem mnuJump;
		public ToolStripMenuItem ToolStripMenuItem1;
		public ToolStripMenuItem mnuJScan;
		public ToolStripMenuItem _mnuJServMain_0;
		public ToolStripMenuItem _mnuJServ_1;
		public ToolStripMenuItem _mnuJServ_2;
		public ToolStripMenuItem _mnuJServ_3;
		public ToolStripMenuItem _mnuJServ_4;
		public ToolStripMenuItem _mnuJServ_5;
		public ToolStripMenuItem _mnuJServ_6;
		public ToolStripMenuItem _mnuJServ_7;
		public ToolStripMenuItem _mnuJServ_8;
		public ToolStripMenuItem _mnuJServ_9;
		public ToolStripMenuItem _mnuJServ_10;
		public ToolStripMenuItem _mnuJServ_11;
		public ToolStripMenuItem _mnuJServ_12;
		public ToolStripMenuItem _mnuJServ_13;
		public ToolStripMenuItem mnuJCust;
		public ToolStripMenuItem mnuJCC;
		public ToolStripMenuItem mnuJWX;
		public ToolStripMenuItem _mnuWX_0;
		public ToolStripMenuItem _mnuWX_1;
		public ToolStripMenuItem _mnuWX_2;
		public ToolStripMenuItem _mnuWX_3;
		public ToolStripMenuItem _mnuWX_4;
		public ToolStripMenuItem _mnuWX_5;
		public ToolStripMenuItem _mnuWX_6;
		public ToolStripMenuItem _mnuWX_7;
		public ToolStripMenuItem mnuJFTO;
		internal TrackBar sldOpacity;
		internal CheckBox chkTopMost;
		internal ColorDialog ColorDialog1;
		internal ToolStripMenuItem ShowHideMainWindowToolStripMenuItem;
		internal ToolStripMenuItem SetupAudioRecordingToolStripMenuItem;
		#endregion
	}
}