using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmCtlWin
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmCtlWin() : base()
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
		public ProgressBar prgSignal;
		public ProgressBar prgBat;
		public ProgressBar prgP25;
		public Label lblBat;
		public PictureBox picLowBatt;
		public PictureBox picLEDOff;
		public PictureBox PicLEDON;
		public PictureBox picUpArrow;
		public PictureBox picDownArrow;
		public PictureBox PicCC;
		public Button cmdLink;
		public Button cmdStopCom;
		public OpenFileDialog CommonDialogOpen;
		public FontDialog CommonDialogFont;
		public ColorDialog CommonDialogColor;
		public Label _lblDisp_7;
		public Label _lblDisp_6;
		public Label _lblDisp_0;
		public Label _lblCursor_2;
		public Label _lblCursor_1;
		public Label _lblCursor_0;
		public Label lblLO;
		public Label lblHold;
		public Label _lblDisp_5;
		public Label _lblDisp_4;
		public Label _lblDisp_2;
		public Label _lblDisp_1;
		public Label _lblDisp_3;
		public Label _lblDisp_8;
		public Label Shape1;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label1;
		public Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray PicKeyUp;
		public Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray imgKeyOld;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblCursor;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblDisp;
		public Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray mnuJServ;
		public Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray mnuJServMain;
		public Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray mnuWX;
		public Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray picKeyDown;
		public ToolStripMenuItem mnuEnableLog;
		public ToolStripMenuItem mnuEditViewLog;
		public ToolStripMenuItem mnuEditFont;
		public ToolStripMenuItem mnuEditFontColor;
		public ToolStripMenuItem mnuEditF;
		public ToolStripMenuItem mnuToolsNegDlyEnable;
		public ToolStripMenuItem mnuToolsNegDlyTime;
		public ToolStripMenuItem mnuToolsNegDelay;
		public ToolStripMenuItem mnuEditExit;
		public ToolStripMenuItem mnuEdit;
		public ToolStripMenuItem mnuJScan;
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
		public ToolStripMenuItem _mnuJServMain_0;
		public ToolStripMenuItem mnuJCust;
		public ToolStripMenuItem mnuJCC;
		public ToolStripMenuItem _mnuWX_0;
		public ToolStripMenuItem _mnuWX_1;
		public ToolStripMenuItem _mnuWX_2;
		public ToolStripMenuItem _mnuWX_3;
		public ToolStripMenuItem _mnuWX_4;
		public ToolStripMenuItem _mnuWX_5;
		public ToolStripMenuItem _mnuWX_6;
		public ToolStripMenuItem _mnuWX_7;
		public ToolStripMenuItem mnuJWX;
		public ToolStripMenuItem mnuJFTO;
		public ToolStripMenuItem mnuJump;
		public MenuStrip MainMenu1;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			Label _Label1_1;
			Label _Label1_0;
			Label _Label1_2;
			Label Label2;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCtlWin));
			BLO = new Button();
			BLO.Click += new EventHandler(BLO_Click);
			BMENU = new Button();
			BMENU.Click += new EventHandler(BMENU_Click);
			BGPS = new Button();
			BGPS.Click += new EventHandler(BGPS_Click);
			BWX = new Button();
			BWX.Click += new EventHandler(BWX_Click);
			BPRI = new Button();
			BPRI.Click += new EventHandler(BPRI_Click);
			BYES = new Button();
			BYES.Click += new EventHandler(BYES_Click);
			B0 = new Button();
			B0.Click += new EventHandler(B0_Click);
			BNO = new Button();
			BNO.Click += new EventHandler(BNO_Click);
			B9 = new Button();
			B9.Click += new EventHandler(B9_Click);
			B8 = new Button();
			B8.Click += new EventHandler(B8_Click);
			B7 = new Button();
			B7.Click += new EventHandler(B7_Click);
			B6 = new Button();
			B6.Click += new EventHandler(B6_Click);
			B5 = new Button();
			B5.Click += new EventHandler(B5_Click);
			B4 = new Button();
			B4.Click += new EventHandler(B4_Click);
			B3 = new Button();
			B3.Click += new EventHandler(B3_Click);
			B2 = new Button();
			B2.Click += new EventHandler(B2_Click);
			B1 = new Button();
			B1.Click += new EventHandler(B1_Click);
			chkTopMost = new CheckBox();
			chkTopMost.CheckedChanged += new EventHandler(chkTopMost_CheckedChanged);
			sldSql = new TrackBar();
			sldSql.Scroll += new EventHandler(sldSql_Scroll);
			sldVol = new TrackBar();
			sldVol.LostFocus += new EventHandler(sldVol_LostFocus);
			sldVol.MouseDown += new MouseEventHandler(sldVol_MouseDown);
			sldVol.MouseUp += new MouseEventHandler(sldVol_MouseUp);
			sldVol.Scroll += new EventHandler(sldVol_Scroll);
			_lblDisp_4 = new Label();
			prgSignal = new ProgressBar();
			sldOpacity = new TrackBar();
			sldOpacity.Scroll += new EventHandler(sldOpacity_Scroll);
			prgBat = new ProgressBar();
			_lblDisp_3 = new Label();
			prgP25 = new ProgressBar();
			_lblCursor_2 = new Label();
			lblBat = new Label();
			_lblDisp_1 = new Label();
			_lblDisp_2 = new Label();
			_lblDisp_8 = new Label();
			_lblDisp_5 = new Label();
			picLowBatt = new PictureBox();
			lblHold = new Label();
			lblLO = new Label();
			picLEDOff = new PictureBox();
			_lblCursor_0 = new Label();
			_lblCursor_1 = new Label();
			PicLEDON = new PictureBox();
			_lblDisp_0 = new Label();
			_lblDisp_6 = new Label();
			picUpArrow = new PictureBox();
			_lblDisp_7 = new Label();
			cmdStopCom = new Button();
			cmdStopCom.Click += new EventHandler(cmdStopCom_Click);
			picDownArrow = new PictureBox();
			cmdLink = new Button();
			cmdLink.Click += new EventHandler(cmdLink_Click);
			PicCC = new PictureBox();
			Shape1 = new Label();
			ToolTip1 = new ToolTip(components);
			CommonDialogOpen = new OpenFileDialog();
			CommonDialogFont = new FontDialog();
			CommonDialogColor = new ColorDialog();
			Label1 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			PicKeyUp = new Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray(components);
			imgKeyOld = new Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray(components);
			lblCursor = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			lblDisp = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			mnuJServ = new Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray(components);
			mnuJServ.Click += new EventHandler(mnuJServ_Click);
			_mnuJServ_1 = new ToolStripMenuItem();
			_mnuJServ_2 = new ToolStripMenuItem();
			_mnuJServ_3 = new ToolStripMenuItem();
			_mnuJServ_4 = new ToolStripMenuItem();
			_mnuJServ_5 = new ToolStripMenuItem();
			_mnuJServ_6 = new ToolStripMenuItem();
			_mnuJServ_7 = new ToolStripMenuItem();
			_mnuJServ_8 = new ToolStripMenuItem();
			_mnuJServ_9 = new ToolStripMenuItem();
			_mnuJServ_10 = new ToolStripMenuItem();
			_mnuJServ_11 = new ToolStripMenuItem();
			_mnuJServ_12 = new ToolStripMenuItem();
			_mnuJServ_13 = new ToolStripMenuItem();
			mnuJServMain = new Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray(components);
			_mnuJServMain_0 = new ToolStripMenuItem();
			mnuWX = new Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray(components);
			mnuWX.Click += new EventHandler(mnuWX_Click);
			_mnuWX_0 = new ToolStripMenuItem();
			_mnuWX_0.Click += new EventHandler(_mnuWX_0_Click);
			_mnuWX_1 = new ToolStripMenuItem();
			_mnuWX_2 = new ToolStripMenuItem();
			_mnuWX_3 = new ToolStripMenuItem();
			_mnuWX_4 = new ToolStripMenuItem();
			_mnuWX_5 = new ToolStripMenuItem();
			_mnuWX_6 = new ToolStripMenuItem();
			_mnuWX_7 = new ToolStripMenuItem();
			picKeyDown = new Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray(components);
			MainMenu1 = new MenuStrip();
			mnuEdit = new ToolStripMenuItem();
			JumpToFrequencyToolStripMenuItem = new ToolStripMenuItem();
			JumpToFrequencyToolStripMenuItem.Click += new EventHandler(JumpToFrequencyToolStripMenuItem_Click);
			SetupAudioRecordingToolStripMenuItem = new ToolStripMenuItem();
			SetupAudioRecordingToolStripMenuItem.Click += new EventHandler(SetupAudioRecordingToolStripMenuItem_Click);
			mnuEnableLog = new ToolStripMenuItem();
			mnuEnableLog.Click += new EventHandler(mnuEnableLog_Click);
			mnuEditViewLog = new ToolStripMenuItem();
			mnuEditViewLog.Click += new EventHandler(mnuEditViewLog_Click);
			mnuEditF = new ToolStripMenuItem();
			mnuEditFont = new ToolStripMenuItem();
			mnuEditFont.Click += new EventHandler(mnuEditFont_Click);
			mnuEditFontColor = new ToolStripMenuItem();
			mnuEditFontColor.Click += new EventHandler(mnuEditFontColor_Click);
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
			mnuJScan = new ToolStripMenuItem();
			mnuJScan.Click += new EventHandler(mnuJScan_Click);
			mnuJCust = new ToolStripMenuItem();
			mnuJCust.Click += new EventHandler(mnuJCust_Click);
			mnuJCC = new ToolStripMenuItem();
			mnuJCC.Click += new EventHandler(mnuJCC_Click);
			mnuJWX = new ToolStripMenuItem();
			mnuJFTO = new ToolStripMenuItem();
			mnuJFTO.Click += new EventHandler(mnuJFTO_Click);
			RemoteControlToolStripMenuItem = new ToolStripMenuItem();
			SetupToolStripMenuItem = new ToolStripMenuItem();
			SetupToolStripMenuItem.Click += new EventHandler(SetupToolStripMenuItem_Click);
			FontDialog1 = new FontDialog();
			OpenFileDialog1 = new OpenFileDialog();
			ColorDialog1 = new ColorDialog();
			BVOL = new Button();
			BVOL.Click += new EventHandler(BVOL_Click);
			BSQL = new Button();
			BSQL.Click += new EventHandler(BSQL_Click);
			BLEFT = new Button();
			BLEFT.Click += new EventHandler(BLEFT_Click);
			BFUNC = new Button();
			BFUNC.Click += new EventHandler(BFUNC_Click);
			BRIGHT = new Button();
			BRIGHT.Click += new EventHandler(BRIGHT_Click);
			BSCAN = new Button();
			BSCAN.Click += new EventHandler(BSCAN_Click);
			BHOLD = new Button();
			BHOLD.Click += new EventHandler(BHOLD_Click);
			BPWR = new Button();
			BPWR.Click += new EventHandler(BPWR_Click);
			PicRecord = new PictureBox();
			PicRecordOff = new PictureBox();
			lblNegDelay = new Label();
			_Label1_1 = new Label();
			_Label1_0 = new Label();
			_Label1_2 = new Label();
			Label2 = new Label();
			((System.ComponentModel.ISupportInitialize)sldSql).BeginInit();
			((System.ComponentModel.ISupportInitialize)sldVol).BeginInit();
			((System.ComponentModel.ISupportInitialize)sldOpacity).BeginInit();
			((System.ComponentModel.ISupportInitialize)picLowBatt).BeginInit();
			((System.ComponentModel.ISupportInitialize)picLEDOff).BeginInit();
			((System.ComponentModel.ISupportInitialize)PicLEDON).BeginInit();
			((System.ComponentModel.ISupportInitialize)picUpArrow).BeginInit();
			((System.ComponentModel.ISupportInitialize)picDownArrow).BeginInit();
			((System.ComponentModel.ISupportInitialize)PicCC).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label1).BeginInit();
			((System.ComponentModel.ISupportInitialize)PicKeyUp).BeginInit();
			((System.ComponentModel.ISupportInitialize)imgKeyOld).BeginInit();
			((System.ComponentModel.ISupportInitialize)lblCursor).BeginInit();
			((System.ComponentModel.ISupportInitialize)lblDisp).BeginInit();
			((System.ComponentModel.ISupportInitialize)mnuJServ).BeginInit();
			((System.ComponentModel.ISupportInitialize)mnuJServMain).BeginInit();
			((System.ComponentModel.ISupportInitialize)mnuWX).BeginInit();
			((System.ComponentModel.ISupportInitialize)picKeyDown).BeginInit();
			MainMenu1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)PicRecord).BeginInit();
			((System.ComponentModel.ISupportInitialize)PicRecordOff).BeginInit();
			SuspendLayout();
			// 
			// _Label1_1
			// 
			_Label1_1.AutoSize = true;
			_Label1_1.BackColor = Color.Transparent;
			_Label1_1.Cursor = Cursors.Default;
			_Label1_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_1.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_1, 1);
			_Label1_1.Location = new Point(586, 185);
			_Label1_1.Name = "_Label1_1";
			_Label1_1.RightToLeft = RightToLeft.No;
			_Label1_1.Size = new Size(71, 14);
			_Label1_1.TabIndex = 91;
			_Label1_1.Text = "Battery Level";
			// 
			// _Label1_0
			// 
			_Label1_0.AutoSize = true;
			_Label1_0.BackColor = Color.Transparent;
			_Label1_0.Cursor = Cursors.Default;
			_Label1_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_0.ForeColor = Color.Black;
			Label1.SetIndex(_Label1_0, 0);
			_Label1_0.Location = new Point(386, 185);
			_Label1_0.Name = "_Label1_0";
			_Label1_0.RightToLeft = RightToLeft.No;
			_Label1_0.Size = new Size(80, 14);
			_Label1_0.TabIndex = 90;
			_Label1_0.Text = "Signal Strength";
			// 
			// _Label1_2
			// 
			_Label1_2.AutoSize = true;
			_Label1_2.BackColor = Color.Transparent;
			_Label1_2.Cursor = Cursors.Default;
			_Label1_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_2.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_2, 2);
			_Label1_2.Location = new Point(493, 185);
			_Label1_2.Name = "_Label1_2";
			_Label1_2.RightToLeft = RightToLeft.No;
			_Label1_2.Size = new Size(67, 14);
			_Label1_2.TabIndex = 88;
			_Label1_2.Text = "P25 Err Rate";
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.BackColor = Color.Transparent;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(23, 172);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(44, 14);
			Label2.TabIndex = 92;
			Label2.Text = "Opacity";
			// 
			// BLO
			// 
			BLO.BackColor = Color.DarkGray;
			BLO.FlatStyle = FlatStyle.System;
			BLO.ForeColor = Color.DarkRed;
			BLO.Location = new Point(387, 140);
			BLO.Name = "BLO";
			BLO.Size = new Size(44, 21);
			BLO.TabIndex = 111;
			BLO.Text = "&L/O";
			BLO.UseVisualStyleBackColor = true;
			// 
			// BMENU
			// 
			BMENU.BackColor = Color.DarkGray;
			BMENU.FlatStyle = FlatStyle.System;
			BMENU.ForeColor = Color.Black;
			BMENU.Location = new Point(387, 115);
			BMENU.Name = "BMENU";
			BMENU.Size = new Size(44, 21);
			BMENU.TabIndex = 110;
			BMENU.Text = "&MENU";
			BMENU.UseVisualStyleBackColor = true;
			// 
			// BGPS
			// 
			BGPS.BackColor = Color.DarkGray;
			BGPS.FlatStyle = FlatStyle.System;
			BGPS.ForeColor = Color.Black;
			BGPS.Location = new Point(387, 90);
			BGPS.Name = "BGPS";
			BGPS.Size = new Size(44, 21);
			BGPS.TabIndex = 109;
			BGPS.Text = "&GPS";
			BGPS.UseVisualStyleBackColor = true;
			// 
			// BWX
			// 
			BWX.BackColor = Color.DarkGray;
			BWX.FlatStyle = FlatStyle.System;
			BWX.ForeColor = Color.Black;
			BWX.Location = new Point(387, 65);
			BWX.Name = "BWX";
			BWX.Size = new Size(44, 21);
			BWX.TabIndex = 108;
			BWX.Text = "&WX";
			BWX.UseVisualStyleBackColor = true;
			// 
			// BPRI
			// 
			BPRI.BackColor = Color.DarkGray;
			BPRI.FlatStyle = FlatStyle.System;
			BPRI.ForeColor = Color.Black;
			BPRI.Location = new Point(387, 40);
			BPRI.Name = "BPRI";
			BPRI.Size = new Size(44, 21);
			BPRI.TabIndex = 107;
			BPRI.Text = "&PRI";
			BPRI.UseVisualStyleBackColor = true;
			// 
			// BYES
			// 
			BYES.BackColor = Color.Silver;
			BYES.FlatStyle = FlatStyle.System;
			BYES.ForeColor = Color.Black;
			BYES.Location = new Point(527, 123);
			BYES.Name = "BYES";
			BYES.Size = new Size(35, 21);
			BYES.TabIndex = 106;
			BYES.Text = "&Yes";
			BYES.UseVisualStyleBackColor = true;
			// 
			// B0
			// 
			B0.BackColor = Color.Silver;
			B0.FlatStyle = FlatStyle.System;
			B0.ForeColor = Color.Black;
			B0.Location = new Point(484, 123);
			B0.Name = "B0";
			B0.Size = new Size(35, 21);
			B0.TabIndex = 105;
			B0.Text = "&0";
			B0.UseVisualStyleBackColor = true;
			// 
			// BNO
			// 
			BNO.BackColor = Color.Silver;
			BNO.FlatStyle = FlatStyle.System;
			BNO.ForeColor = Color.Black;
			BNO.Location = new Point(441, 123);
			BNO.Name = "BNO";
			BNO.Size = new Size(35, 21);
			BNO.TabIndex = 104;
			BNO.Text = "&. No";
			BNO.UseVisualStyleBackColor = true;
			// 
			// B9
			// 
			B9.BackColor = Color.Silver;
			B9.FlatStyle = FlatStyle.System;
			B9.ForeColor = Color.Black;
			B9.Location = new Point(527, 96);
			B9.Name = "B9";
			B9.Size = new Size(35, 21);
			B9.TabIndex = 103;
			B9.Text = "&9";
			B9.UseVisualStyleBackColor = true;
			// 
			// B8
			// 
			B8.BackColor = Color.Silver;
			B8.FlatStyle = FlatStyle.System;
			B8.ForeColor = Color.Black;
			B8.Location = new Point(484, 96);
			B8.Name = "B8";
			B8.Size = new Size(35, 21);
			B8.TabIndex = 102;
			B8.Text = "&8";
			B8.UseVisualStyleBackColor = true;
			// 
			// B7
			// 
			B7.BackColor = Color.Silver;
			B7.FlatStyle = FlatStyle.System;
			B7.ForeColor = Color.Black;
			B7.Location = new Point(441, 96);
			B7.Name = "B7";
			B7.Size = new Size(35, 21);
			B7.TabIndex = 101;
			B7.Text = "&7";
			B7.UseVisualStyleBackColor = true;
			// 
			// B6
			// 
			B6.BackColor = Color.Silver;
			B6.FlatStyle = FlatStyle.System;
			B6.ForeColor = Color.Black;
			B6.Location = new Point(527, 67);
			B6.Name = "B6";
			B6.Size = new Size(35, 21);
			B6.TabIndex = 100;
			B6.Text = "&6";
			B6.UseVisualStyleBackColor = true;
			// 
			// B5
			// 
			B5.BackColor = Color.Silver;
			B5.FlatStyle = FlatStyle.System;
			B5.ForeColor = Color.Black;
			B5.Location = new Point(484, 67);
			B5.Name = "B5";
			B5.Size = new Size(35, 21);
			B5.TabIndex = 99;
			B5.Text = "&5";
			B5.UseVisualStyleBackColor = true;
			// 
			// B4
			// 
			B4.BackColor = Color.Silver;
			B4.FlatStyle = FlatStyle.System;
			B4.ForeColor = Color.Black;
			B4.Location = new Point(441, 67);
			B4.Name = "B4";
			B4.Size = new Size(35, 21);
			B4.TabIndex = 98;
			B4.Text = "&4";
			B4.UseVisualStyleBackColor = true;
			// 
			// B3
			// 
			B3.BackColor = Color.Silver;
			B3.FlatStyle = FlatStyle.System;
			B3.ForeColor = Color.Black;
			B3.Location = new Point(527, 40);
			B3.Name = "B3";
			B3.Size = new Size(35, 21);
			B3.TabIndex = 97;
			B3.Text = "&3";
			B3.UseVisualStyleBackColor = true;
			// 
			// B2
			// 
			B2.BackColor = Color.Silver;
			B2.FlatStyle = FlatStyle.System;
			B2.ForeColor = Color.Black;
			B2.Location = new Point(484, 40);
			B2.Name = "B2";
			B2.Size = new Size(35, 21);
			B2.TabIndex = 96;
			B2.Text = "&2";
			B2.UseVisualStyleBackColor = true;
			// 
			// B1
			// 
			B1.BackColor = Color.Silver;
			B1.FlatStyle = FlatStyle.System;
			B1.ForeColor = Color.Black;
			B1.Location = new Point(441, 40);
			B1.Name = "B1";
			B1.Size = new Size(35, 21);
			B1.TabIndex = 95;
			B1.Text = "&1";
			B1.UseVisualStyleBackColor = true;
			// 
			// chkTopMost
			// 
			chkTopMost.AutoSize = true;
			chkTopMost.ForeColor = Color.Black;
			chkTopMost.Location = new Point(86, 169);
			chkTopMost.Name = "chkTopMost";
			chkTopMost.Size = new Size(43, 18);
			chkTopMost.TabIndex = 94;
			chkTopMost.Text = "&Top";
			chkTopMost.UseVisualStyleBackColor = true;
			// 
			// sldSql
			// 
			sldSql.Location = new Point(9, 49);
			sldSql.Maximum = 19;
			sldSql.Name = "sldSql";
			sldSql.Size = new Size(124, 45);
			sldSql.TabIndex = 93;
			sldSql.Value = 1;
			// 
			// sldVol
			// 
			sldVol.Location = new Point(11, 123);
			sldVol.Maximum = 29;
			sldVol.Name = "sldVol";
			sldVol.Size = new Size(124, 45);
			sldVol.TabIndex = 92;
			sldVol.Value = 1;
			// 
			// _lblDisp_4
			// 
			_lblDisp_4.AutoSize = true;
			_lblDisp_4.BackColor = Color.Black;
			_lblDisp_4.Cursor = Cursors.Default;
			_lblDisp_4.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_4.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_4, 4);
			_lblDisp_4.Location = new Point(163, 150);
			_lblDisp_4.Name = "_lblDisp_4";
			_lblDisp_4.RightToLeft = RightToLeft.No;
			_lblDisp_4.Size = new Size(47, 16);
			_lblDisp_4.TabIndex = 71;
			_lblDisp_4.Text = "LINE 4";
			// 
			// prgSignal
			// 
			prgSignal.Location = new Point(387, 204);
			prgSignal.MarqueeAnimationSpeed = 5;
			prgSignal.Maximum = 1025;
			prgSignal.Name = "prgSignal";
			prgSignal.Size = new Size(89, 21);
			prgSignal.TabIndex = 84;
			// 
			// sldOpacity
			// 
			sldOpacity.AutoSize = false;
			sldOpacity.Location = new Point(15, 189);
			sldOpacity.Minimum = 2;
			sldOpacity.Name = "sldOpacity";
			sldOpacity.Size = new Size(118, 49);
			sldOpacity.TabIndex = 89;
			sldOpacity.Value = 10;
			// 
			// prgBat
			// 
			prgBat.Location = new Point(583, 204);
			prgBat.Name = "prgBat";
			prgBat.Size = new Size(89, 21);
			prgBat.TabIndex = 85;
			// 
			// _lblDisp_3
			// 
			_lblDisp_3.AutoSize = true;
			_lblDisp_3.BackColor = Color.Black;
			_lblDisp_3.Cursor = Cursors.Default;
			_lblDisp_3.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_3.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_3, 3);
			_lblDisp_3.Location = new Point(163, 129);
			_lblDisp_3.Name = "_lblDisp_3";
			_lblDisp_3.RightToLeft = RightToLeft.No;
			_lblDisp_3.Size = new Size(47, 16);
			_lblDisp_3.TabIndex = 68;
			_lblDisp_3.Text = "LINE 3";
			// 
			// prgP25
			// 
			prgP25.Location = new Point(485, 204);
			prgP25.Maximum = 99;
			prgP25.Name = "prgP25";
			prgP25.Size = new Size(89, 21);
			prgP25.TabIndex = 86;
			// 
			// _lblCursor_2
			// 
			_lblCursor_2.BackColor = Color.Black;
			_lblCursor_2.Cursor = Cursors.Default;
			_lblCursor_2.Font = new Font("Georgia", 9.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
			_lblCursor_2.ForeColor = Color.FromArgb(255, 128, 0);
			lblCursor.SetIndex(_lblCursor_2, 2);
			_lblCursor_2.Location = new Point(165, 180);
			_lblCursor_2.Name = "_lblCursor_2";
			_lblCursor_2.RightToLeft = RightToLeft.No;
			_lblCursor_2.Size = new Size(153, 14);
			_lblCursor_2.TabIndex = 77;
			_lblCursor_2.Text = "-----------";
			_lblCursor_2.Visible = false;
			// 
			// lblBat
			// 
			lblBat.AutoSize = true;
			lblBat.BackColor = Color.Transparent;
			lblBat.Cursor = Cursors.Default;
			lblBat.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblBat.ForeColor = SystemColors.ControlText;
			lblBat.Location = new Point(606, 228);
			lblBat.Name = "lblBat";
			lblBat.RightToLeft = RightToLeft.No;
			lblBat.Size = new Size(39, 14);
			lblBat.TabIndex = 89;
			lblBat.Text = "0.00 V";
			// 
			// _lblDisp_1
			// 
			_lblDisp_1.AutoSize = true;
			_lblDisp_1.BackColor = Color.Black;
			_lblDisp_1.Cursor = Cursors.Default;
			_lblDisp_1.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_1.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_1, 1);
			_lblDisp_1.Location = new Point(163, 87);
			_lblDisp_1.Name = "_lblDisp_1";
			_lblDisp_1.RightToLeft = RightToLeft.No;
			_lblDisp_1.Size = new Size(47, 16);
			_lblDisp_1.TabIndex = 69;
			_lblDisp_1.Text = "LINE 1";
			// 
			// _lblDisp_2
			// 
			_lblDisp_2.AutoSize = true;
			_lblDisp_2.BackColor = Color.Black;
			_lblDisp_2.Cursor = Cursors.Default;
			_lblDisp_2.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_2.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_2, 2);
			_lblDisp_2.Location = new Point(163, 108);
			_lblDisp_2.Name = "_lblDisp_2";
			_lblDisp_2.RightToLeft = RightToLeft.No;
			_lblDisp_2.Size = new Size(47, 16);
			_lblDisp_2.TabIndex = 70;
			_lblDisp_2.Text = "LINE 2";
			// 
			// _lblDisp_8
			// 
			_lblDisp_8.AutoSize = true;
			_lblDisp_8.BackColor = Color.Black;
			_lblDisp_8.Cursor = Cursors.Default;
			_lblDisp_8.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_8.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_8, 8);
			_lblDisp_8.Location = new Point(163, 43);
			_lblDisp_8.Name = "_lblDisp_8";
			_lblDisp_8.RightToLeft = RightToLeft.No;
			_lblDisp_8.Size = new Size(45, 16);
			_lblDisp_8.TabIndex = 67;
			_lblDisp_8.Text = "LBL08";
			// 
			// _lblDisp_5
			// 
			_lblDisp_5.AutoSize = true;
			_lblDisp_5.BackColor = Color.Black;
			_lblDisp_5.Cursor = Cursors.Default;
			_lblDisp_5.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_5.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_5, 5);
			_lblDisp_5.Location = new Point(163, 171);
			_lblDisp_5.Name = "_lblDisp_5";
			_lblDisp_5.RightToLeft = RightToLeft.No;
			_lblDisp_5.Size = new Size(47, 16);
			_lblDisp_5.TabIndex = 72;
			_lblDisp_5.Text = "LINE 5";
			// 
			// picLowBatt
			// 
			picLowBatt.BackColor = Color.Black;
			picLowBatt.Cursor = Cursors.Default;
			picLowBatt.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picLowBatt.ForeColor = SystemColors.ControlText;
			picLowBatt.Image = (Image)resources.GetObject("picLowBatt.Image");
			picLowBatt.Location = new Point(307, 199);
			picLowBatt.Name = "picLowBatt";
			picLowBatt.RightToLeft = RightToLeft.No;
			picLowBatt.Size = new Size(40, 37);
			picLowBatt.SizeMode = PictureBoxSizeMode.AutoSize;
			picLowBatt.TabIndex = 66;
			picLowBatt.TabStop = false;
			picLowBatt.Visible = false;
			// 
			// lblHold
			// 
			lblHold.AutoSize = true;
			lblHold.BackColor = Color.Black;
			lblHold.Cursor = Cursors.Default;
			lblHold.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblHold.ForeColor = Color.FromArgb(0, 192, 0);
			lblHold.Location = new Point(166, 73);
			lblHold.Name = "lblHold";
			lblHold.RightToLeft = RightToLeft.No;
			lblHold.Size = new Size(35, 14);
			lblHold.TabIndex = 73;
			lblHold.Text = "HOLD";
			// 
			// lblLO
			// 
			lblLO.AutoSize = true;
			lblLO.BackColor = Color.Black;
			lblLO.Cursor = Cursors.Default;
			lblLO.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblLO.ForeColor = Color.Red;
			lblLO.Location = new Point(207, 73);
			lblLO.Name = "lblLO";
			lblLO.RightToLeft = RightToLeft.No;
			lblLO.Size = new Size(24, 14);
			lblLO.TabIndex = 74;
			lblLO.Text = "L/O";
			// 
			// picLEDOff
			// 
			picLEDOff.BackColor = Color.Black;
			picLEDOff.Cursor = Cursors.Default;
			picLEDOff.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picLEDOff.ForeColor = SystemColors.WindowText;
			picLEDOff.Image = (Image)resources.GetObject("picLEDOff.Image");
			picLEDOff.Location = new Point(295, 39);
			picLEDOff.Name = "picLEDOff";
			picLEDOff.RightToLeft = RightToLeft.No;
			picLEDOff.Size = new Size(70, 16);
			picLEDOff.SizeMode = PictureBoxSizeMode.AutoSize;
			picLEDOff.TabIndex = 65;
			picLEDOff.TabStop = false;
			// 
			// _lblCursor_0
			// 
			_lblCursor_0.BackColor = Color.Black;
			_lblCursor_0.Cursor = Cursors.Default;
			_lblCursor_0.Font = new Font("Arial", 9.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
			_lblCursor_0.ForeColor = Color.FromArgb(255, 128, 0);
			lblCursor.SetIndex(_lblCursor_0, 0);
			_lblCursor_0.Location = new Point(229, 168);
			_lblCursor_0.Name = "_lblCursor_0";
			_lblCursor_0.RightToLeft = RightToLeft.No;
			_lblCursor_0.Size = new Size(137, 22);
			_lblCursor_0.TabIndex = 75;
			_lblCursor_0.Text = "_____________________";
			_lblCursor_0.Visible = false;
			// 
			// _lblCursor_1
			// 
			_lblCursor_1.BackColor = Color.Black;
			_lblCursor_1.Cursor = Cursors.Default;
			_lblCursor_1.Font = new Font("Arial", 9.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
			_lblCursor_1.ForeColor = Color.FromArgb(255, 128, 0);
			lblCursor.SetIndex(_lblCursor_1, 1);
			_lblCursor_1.Location = new Point(245, 191);
			_lblCursor_1.Name = "_lblCursor_1";
			_lblCursor_1.RightToLeft = RightToLeft.No;
			_lblCursor_1.Size = new Size(153, 17);
			_lblCursor_1.TabIndex = 76;
			_lblCursor_1.Text = "___________";
			_lblCursor_1.Visible = false;
			// 
			// PicLEDON
			// 
			PicLEDON.BackColor = Color.Black;
			PicLEDON.Cursor = Cursors.Default;
			PicLEDON.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			PicLEDON.ForeColor = Color.Black;
			PicLEDON.Image = (Image)resources.GetObject("PicLEDON.Image");
			PicLEDON.Location = new Point(295, 39);
			PicLEDON.Name = "PicLEDON";
			PicLEDON.RightToLeft = RightToLeft.No;
			PicLEDON.Size = new Size(70, 16);
			PicLEDON.SizeMode = PictureBoxSizeMode.AutoSize;
			PicLEDON.TabIndex = 64;
			PicLEDON.TabStop = false;
			// 
			// _lblDisp_0
			// 
			_lblDisp_0.BackColor = Color.Black;
			_lblDisp_0.Cursor = Cursors.Default;
			_lblDisp_0.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_0.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_0, 0);
			_lblDisp_0.Location = new Point(153, 59);
			_lblDisp_0.Name = "_lblDisp_0";
			_lblDisp_0.RightToLeft = RightToLeft.No;
			_lblDisp_0.Size = new Size(204, 16);
			_lblDisp_0.TabIndex = 78;
			_lblDisp_0.Text = "Label3";
			_lblDisp_0.TextAlign = ContentAlignment.MiddleCenter;
			// 
			// _lblDisp_6
			// 
			_lblDisp_6.AutoSize = true;
			_lblDisp_6.BackColor = Color.Black;
			_lblDisp_6.Cursor = Cursors.Default;
			_lblDisp_6.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_6.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_6, 6);
			_lblDisp_6.Location = new Point(165, 218);
			_lblDisp_6.Name = "_lblDisp_6";
			_lblDisp_6.RightToLeft = RightToLeft.No;
			_lblDisp_6.Size = new Size(50, 16);
			_lblDisp_6.TabIndex = 79;
			_lblDisp_6.Text = "LBLID6";
			// 
			// picUpArrow
			// 
			picUpArrow.BackColor = Color.FromArgb(255, 128, 0);
			picUpArrow.Cursor = Cursors.Default;
			picUpArrow.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picUpArrow.ForeColor = SystemColors.WindowText;
			picUpArrow.Image = (Image)resources.GetObject("picUpArrow.Image");
			picUpArrow.Location = new Point(143, 107);
			picUpArrow.Name = "picUpArrow";
			picUpArrow.RightToLeft = RightToLeft.No;
			picUpArrow.Size = new Size(15, 19);
			picUpArrow.SizeMode = PictureBoxSizeMode.AutoSize;
			picUpArrow.TabIndex = 63;
			picUpArrow.TabStop = false;
			picUpArrow.Visible = false;
			// 
			// _lblDisp_7
			// 
			_lblDisp_7.AutoSize = true;
			_lblDisp_7.BackColor = Color.Black;
			_lblDisp_7.Cursor = Cursors.Default;
			_lblDisp_7.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_7.ForeColor = Color.FromArgb(0, 192, 0);
			lblDisp.SetIndex(_lblDisp_7, 7);
			_lblDisp_7.Location = new Point(271, 119);
			_lblDisp_7.Name = "_lblDisp_7";
			_lblDisp_7.RightToLeft = RightToLeft.No;
			_lblDisp_7.Size = new Size(79, 16);
			_lblDisp_7.TabIndex = 80;
			_lblDisp_7.Text = "LBLMOD 07";
			// 
			// cmdStopCom
			// 
			cmdStopCom.BackColor = SystemColors.Control;
			cmdStopCom.Cursor = Cursors.Default;
			cmdStopCom.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdStopCom.ForeColor = SystemColors.ControlText;
			cmdStopCom.Location = new Point(68, 237);
			cmdStopCom.Name = "cmdStopCom";
			cmdStopCom.RightToLeft = RightToLeft.No;
			cmdStopCom.Size = new Size(61, 25);
			cmdStopCom.TabIndex = 0;
			cmdStopCom.Text = "Link Off";
			cmdStopCom.UseVisualStyleBackColor = true;
			// 
			// picDownArrow
			// 
			picDownArrow.BackColor = Color.FromArgb(255, 128, 0);
			picDownArrow.Cursor = Cursors.Default;
			picDownArrow.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			picDownArrow.ForeColor = SystemColors.WindowText;
			picDownArrow.Image = (Image)resources.GetObject("picDownArrow.Image");
			picDownArrow.Location = new Point(143, 127);
			picDownArrow.Name = "picDownArrow";
			picDownArrow.RightToLeft = RightToLeft.No;
			picDownArrow.Size = new Size(15, 19);
			picDownArrow.SizeMode = PictureBoxSizeMode.AutoSize;
			picDownArrow.TabIndex = 62;
			picDownArrow.TabStop = false;
			picDownArrow.Visible = false;
			// 
			// cmdLink
			// 
			cmdLink.BackColor = SystemColors.Control;
			cmdLink.Cursor = Cursors.Default;
			cmdLink.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdLink.ForeColor = SystemColors.ControlText;
			cmdLink.Location = new Point(8, 237);
			cmdLink.Name = "cmdLink";
			cmdLink.RightToLeft = RightToLeft.No;
			cmdLink.Size = new Size(61, 25);
			cmdLink.TabIndex = 1;
			cmdLink.Text = "Link On";
			cmdLink.UseVisualStyleBackColor = true;
			// 
			// PicCC
			// 
			PicCC.BackColor = Color.FromArgb(255, 128, 0);
			PicCC.Cursor = Cursors.Default;
			PicCC.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			PicCC.ForeColor = SystemColors.ControlText;
			PicCC.Image = (Image)resources.GetObject("PicCC.Image");
			PicCC.Location = new Point(325, 161);
			PicCC.Name = "PicCC";
			PicCC.RightToLeft = RightToLeft.No;
			PicCC.Size = new Size(40, 37);
			PicCC.SizeMode = PictureBoxSizeMode.AutoSize;
			PicCC.TabIndex = 61;
			PicCC.TabStop = false;
			PicCC.Visible = false;
			// 
			// Shape1
			// 
			Shape1.BackColor = Color.Black;
			Shape1.BorderStyle = BorderStyle.FixedSingle;
			Shape1.Location = new Point(138, 33);
			Shape1.Name = "Shape1";
			Shape1.Size = new Size(236, 205);
			Shape1.TabIndex = 86;
			// 
			// mnuJServ
			// 
			// 
			// _mnuJServ_1
			// 
			mnuJServ.SetIndex(_mnuJServ_1, 1);
			_mnuJServ_1.Name = "_mnuJServ_1";
			_mnuJServ_1.ShortcutKeys = Keys.Control | Keys.P;
			_mnuJServ_1.Size = new Size(196, 22);
			_mnuJServ_1.Text = "Public Safety";
			// 
			// _mnuJServ_2
			// 
			mnuJServ.SetIndex(_mnuJServ_2, 2);
			_mnuJServ_2.Name = "_mnuJServ_2";
			_mnuJServ_2.ShortcutKeys = Keys.Control | Keys.N;
			_mnuJServ_2.Size = new Size(196, 22);
			_mnuJServ_2.Text = "News";
			// 
			// _mnuJServ_3
			// 
			mnuJServ.SetIndex(_mnuJServ_3, 3);
			_mnuJServ_3.Name = "_mnuJServ_3";
			_mnuJServ_3.ShortcutKeys = Keys.Control | Keys.H;
			_mnuJServ_3.Size = new Size(196, 22);
			_mnuJServ_3.Text = "Amateur Radio";
			// 
			// _mnuJServ_4
			// 
			mnuJServ.SetIndex(_mnuJServ_4, 4);
			_mnuJServ_4.Name = "_mnuJServ_4";
			_mnuJServ_4.ShortcutKeys = Keys.Control | Keys.M;
			_mnuJServ_4.Size = new Size(196, 22);
			_mnuJServ_4.Text = "Marine";
			// 
			// _mnuJServ_5
			// 
			mnuJServ.SetIndex(_mnuJServ_5, 5);
			_mnuJServ_5.Name = "_mnuJServ_5";
			_mnuJServ_5.ShortcutKeys = Keys.Control | Keys.R;
			_mnuJServ_5.Size = new Size(196, 22);
			_mnuJServ_5.Text = "Rail Road";
			// 
			// _mnuJServ_6
			// 
			mnuJServ.SetIndex(_mnuJServ_6, 6);
			_mnuJServ_6.Name = "_mnuJServ_6";
			_mnuJServ_6.ShortcutKeys = Keys.Control | Keys.A;
			_mnuJServ_6.Size = new Size(196, 22);
			_mnuJServ_6.Text = "Aircraft";
			// 
			// _mnuJServ_7
			// 
			mnuJServ.SetIndex(_mnuJServ_7, 7);
			_mnuJServ_7.Name = "_mnuJServ_7";
			_mnuJServ_7.ShortcutKeys = Keys.Control | Keys.C;
			_mnuJServ_7.Size = new Size(196, 22);
			_mnuJServ_7.Text = "CB Radio";
			// 
			// _mnuJServ_8
			// 
			mnuJServ.SetIndex(_mnuJServ_8, 8);
			_mnuJServ_8.Name = "_mnuJServ_8";
			_mnuJServ_8.ShortcutKeys = Keys.Control | Keys.F;
			_mnuJServ_8.Size = new Size(196, 22);
			_mnuJServ_8.Text = "FRS/GMRS";
			// 
			// _mnuJServ_9
			// 
			mnuJServ.SetIndex(_mnuJServ_9, 9);
			_mnuJServ_9.Name = "_mnuJServ_9";
			_mnuJServ_9.ShortcutKeys = Keys.Control | Keys.I;
			_mnuJServ_9.Size = new Size(196, 22);
			_mnuJServ_9.Text = "Racing";
			// 
			// _mnuJServ_10
			// 
			mnuJServ.SetIndex(_mnuJServ_10, 10);
			_mnuJServ_10.Name = "_mnuJServ_10";
			_mnuJServ_10.ShortcutKeys = Keys.Control | Keys.T;
			_mnuJServ_10.Size = new Size(196, 22);
			_mnuJServ_10.Text = "TV";
			// 
			// _mnuJServ_11
			// 
			mnuJServ.SetIndex(_mnuJServ_11, 11);
			_mnuJServ_11.Name = "_mnuJServ_11";
			_mnuJServ_11.ShortcutKeys = Keys.Control | Keys.B;
			_mnuJServ_11.Size = new Size(196, 22);
			_mnuJServ_11.Text = "Broadcast FM";
			// 
			// _mnuJServ_12
			// 
			mnuJServ.SetIndex(_mnuJServ_12, 12);
			_mnuJServ_12.Name = "_mnuJServ_12";
			_mnuJServ_12.ShortcutKeys = Keys.Control | Keys.S;
			_mnuJServ_12.Size = new Size(196, 22);
			_mnuJServ_12.Text = "Special";
			// 
			// _mnuJServ_13
			// 
			mnuJServ.SetIndex(_mnuJServ_13, 13);
			_mnuJServ_13.Name = "_mnuJServ_13";
			_mnuJServ_13.ShortcutKeys = Keys.Control | Keys.L;
			_mnuJServ_13.Size = new Size(196, 22);
			_mnuJServ_13.Text = "Military";
			// 
			// _mnuJServMain_0
			// 
			_mnuJServMain_0.DropDownItems.AddRange(new ToolStripItem[] { _mnuJServ_1, _mnuJServ_2, _mnuJServ_3, _mnuJServ_4, _mnuJServ_5, _mnuJServ_6, _mnuJServ_7, _mnuJServ_8, _mnuJServ_9, _mnuJServ_10, _mnuJServ_11, _mnuJServ_12, _mnuJServ_13 });
			mnuJServMain.SetIndex(_mnuJServMain_0, 0);
			_mnuJServMain_0.Name = "_mnuJServMain_0";
			_mnuJServMain_0.Size = new Size(173, 22);
			_mnuJServMain_0.Text = "&Service Scan";
			// 
			// mnuWX
			// 
			// 
			// _mnuWX_0
			// 
			mnuWX.SetIndex(_mnuWX_0, 0);
			_mnuWX_0.Name = "_mnuWX_0";
			_mnuWX_0.ShortcutKeys = Keys.F4;
			_mnuWX_0.Size = new Size(171, 22);
			_mnuWX_0.Text = "Normal Search";
			// 
			// _mnuWX_1
			// 
			mnuWX.SetIndex(_mnuWX_1, 1);
			_mnuWX_1.Name = "_mnuWX_1";
			_mnuWX_1.Size = new Size(171, 22);
			_mnuWX_1.Text = "Alert Only";
			// 
			// _mnuWX_2
			// 
			mnuWX.SetIndex(_mnuWX_2, 2);
			_mnuWX_2.Name = "_mnuWX_2";
			_mnuWX_2.Size = new Size(171, 22);
			_mnuWX_2.Text = "SAME 1";
			// 
			// _mnuWX_3
			// 
			mnuWX.SetIndex(_mnuWX_3, 3);
			_mnuWX_3.Name = "_mnuWX_3";
			_mnuWX_3.Size = new Size(171, 22);
			_mnuWX_3.Text = "SAME 2";
			// 
			// _mnuWX_4
			// 
			mnuWX.SetIndex(_mnuWX_4, 4);
			_mnuWX_4.Name = "_mnuWX_4";
			_mnuWX_4.Size = new Size(171, 22);
			_mnuWX_4.Text = "SAME 3";
			// 
			// _mnuWX_5
			// 
			mnuWX.SetIndex(_mnuWX_5, 5);
			_mnuWX_5.Name = "_mnuWX_5";
			_mnuWX_5.Size = new Size(171, 22);
			_mnuWX_5.Text = "SAME 4";
			// 
			// _mnuWX_6
			// 
			mnuWX.SetIndex(_mnuWX_6, 6);
			_mnuWX_6.Name = "_mnuWX_6";
			_mnuWX_6.Size = new Size(171, 22);
			_mnuWX_6.Text = "SAME 5";
			// 
			// _mnuWX_7
			// 
			mnuWX.SetIndex(_mnuWX_7, 7);
			_mnuWX_7.Name = "_mnuWX_7";
			_mnuWX_7.Size = new Size(171, 22);
			_mnuWX_7.Text = "FIPS Search";
			// 
			// MainMenu1
			// 
			MainMenu1.Items.AddRange(new ToolStripItem[] { mnuEdit, mnuJump, RemoteControlToolStripMenuItem });
			MainMenu1.Location = new Point(0, 0);
			MainMenu1.Name = "MainMenu1";
			MainMenu1.Size = new Size(684, 24);
			MainMenu1.TabIndex = 88;
			// 
			// mnuEdit
			// 
			mnuEdit.DropDownItems.AddRange(new ToolStripItem[] { JumpToFrequencyToolStripMenuItem, SetupAudioRecordingToolStripMenuItem, mnuEnableLog, mnuEditViewLog, mnuEditF, mnuToolsNegDelay, ShowHideMainWindowToolStripMenuItem, mnuEditExit });
			mnuEdit.Name = "mnuEdit";
			mnuEdit.Size = new Size(61, 20);
			mnuEdit.Text = "&Options";
			// 
			// JumpToFrequencyToolStripMenuItem
			// 
			JumpToFrequencyToolStripMenuItem.Name = "JumpToFrequencyToolStripMenuItem";
			JumpToFrequencyToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.J;
			JumpToFrequencyToolStripMenuItem.Size = new Size(225, 22);
			JumpToFrequencyToolStripMenuItem.Text = "Jump To Frequency...";
			// 
			// SetupAudioRecordingToolStripMenuItem
			// 
			SetupAudioRecordingToolStripMenuItem.Name = "SetupAudioRecordingToolStripMenuItem";
			SetupAudioRecordingToolStripMenuItem.Size = new Size(225, 22);
			SetupAudioRecordingToolStripMenuItem.Text = "Setup Audio Recording...";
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
			mnuEditFont.Size = new Size(150, 22);
			mnuEditFont.Text = "&Choose Font...";
			// 
			// mnuEditFontColor
			// 
			mnuEditFontColor.Name = "mnuEditFontColor";
			mnuEditFontColor.Size = new Size(150, 22);
			mnuEditFontColor.Text = "Font &Colour...";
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
			mnuToolsNegDlyEnable.ShortcutKeys = Keys.Control | Keys.F1;
			mnuToolsNegDlyEnable.Size = new Size(193, 22);
			mnuToolsNegDlyEnable.Text = "E&nabled";
			// 
			// mnuToolsNegDlyTime
			// 
			mnuToolsNegDlyTime.Name = "mnuToolsNegDlyTime";
			mnuToolsNegDlyTime.ShortcutKeys = Keys.Control | Keys.F2;
			mnuToolsNegDlyTime.Size = new Size(193, 22);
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
			mnuJump.DropDownItems.AddRange(new ToolStripItem[] { mnuJScan, _mnuJServMain_0, mnuJCust, mnuJCC, mnuJWX, mnuJFTO });
			mnuJump.Name = "mnuJump";
			mnuJump.Size = new Size(48, 20);
			mnuJump.Text = "&Jump";
			// 
			// mnuJScan
			// 
			mnuJScan.Name = "mnuJScan";
			mnuJScan.ShortcutKeys = Keys.F1;
			mnuJScan.Size = new Size(173, 22);
			mnuJScan.Text = "Scan Mode";
			// 
			// mnuJCust
			// 
			mnuJCust.Name = "mnuJCust";
			mnuJCust.ShortcutKeys = Keys.F2;
			mnuJCust.Size = new Size(173, 22);
			mnuJCust.Text = "Custom Search";
			// 
			// mnuJCC
			// 
			mnuJCC.Name = "mnuJCC";
			mnuJCC.ShortcutKeys = Keys.F3;
			mnuJCC.Size = new Size(173, 22);
			mnuJCC.Text = "Close Call Only";
			// 
			// mnuJWX
			// 
			mnuJWX.DropDownItems.AddRange(new ToolStripItem[] { _mnuWX_0, _mnuWX_1, _mnuWX_2, _mnuWX_3, _mnuWX_4, _mnuWX_5, _mnuWX_6, _mnuWX_7 });
			mnuJWX.Name = "mnuJWX";
			mnuJWX.Size = new Size(173, 22);
			mnuJWX.Text = "Weather";
			// 
			// mnuJFTO
			// 
			mnuJFTO.Name = "mnuJFTO";
			mnuJFTO.ShortcutKeys = Keys.F5;
			mnuJFTO.Size = new Size(173, 22);
			mnuJFTO.Text = "Fire Tone Out";
			// 
			// RemoteControlToolStripMenuItem
			// 
			RemoteControlToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { SetupToolStripMenuItem });
			RemoteControlToolStripMenuItem.Name = "RemoteControlToolStripMenuItem";
			RemoteControlToolStripMenuItem.Size = new Size(103, 20);
			RemoteControlToolStripMenuItem.Text = "&Remote Control";
			// 
			// SetupToolStripMenuItem
			// 
			SetupToolStripMenuItem.Name = "SetupToolStripMenuItem";
			SetupToolStripMenuItem.Size = new Size(113, 22);
			SetupToolStripMenuItem.Text = "Setup...";
			// 
			// OpenFileDialog1
			// 
			OpenFileDialog1.FileName = "OpenFileDialog1";
			// 
			// BVOL
			// 
			BVOL.BackColor = Color.Silver;
			BVOL.FlatStyle = FlatStyle.System;
			BVOL.ForeColor = Color.Black;
			BVOL.Location = new Point(54, 99);
			BVOL.Name = "BVOL";
			BVOL.Size = new Size(35, 21);
			BVOL.TabIndex = 112;
			BVOL.Text = "&Vol";
			BVOL.UseVisualStyleBackColor = true;
			// 
			// BSQL
			// 
			BSQL.BackColor = Color.Silver;
			BSQL.FlatStyle = FlatStyle.System;
			BSQL.ForeColor = Color.Black;
			BSQL.Location = new Point(54, 27);
			BSQL.Name = "BSQL";
			BSQL.Size = new Size(35, 21);
			BSQL.TabIndex = 113;
			BSQL.Text = "S&ql";
			BSQL.UseVisualStyleBackColor = true;
			// 
			// BLEFT
			// 
			BLEFT.BackColor = Color.Silver;
			BLEFT.FlatStyle = FlatStyle.System;
			BLEFT.ForeColor = Color.Black;
			BLEFT.Location = new Point(573, 100);
			BLEFT.Name = "BLEFT";
			BLEFT.Size = new Size(35, 21);
			BLEFT.TabIndex = 114;
			BLEFT.Text = "&<<";
			BLEFT.UseVisualStyleBackColor = true;
			// 
			// BFUNC
			// 
			BFUNC.BackColor = Color.Silver;
			BFUNC.FlatStyle = FlatStyle.System;
			BFUNC.ForeColor = Color.Black;
			BFUNC.Location = new Point(598, 125);
			BFUNC.Name = "BFUNC";
			BFUNC.Size = new Size(43, 21);
			BFUNC.TabIndex = 115;
			BFUNC.Text = "&Func";
			BFUNC.UseVisualStyleBackColor = true;
			// 
			// BRIGHT
			// 
			BRIGHT.BackColor = Color.Silver;
			BRIGHT.FlatStyle = FlatStyle.System;
			BRIGHT.ForeColor = Color.Black;
			BRIGHT.Location = new Point(632, 100);
			BRIGHT.Name = "BRIGHT";
			BRIGHT.Size = new Size(35, 21);
			BRIGHT.TabIndex = 116;
			BRIGHT.Text = ">&>";
			BRIGHT.UseVisualStyleBackColor = true;
			// 
			// BSCAN
			// 
			BSCAN.BackColor = Color.Silver;
			BSCAN.FlatStyle = FlatStyle.System;
			BSCAN.Font = new Font("Arial", 8.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
			BSCAN.ForeColor = Color.Black;
			BSCAN.Location = new Point(573, 43);
			BSCAN.Name = "BSCAN";
			BSCAN.Size = new Size(94, 21);
			BSCAN.TabIndex = 117;
			BSCAN.Text = "&Scan/Srch";
			BSCAN.UseVisualStyleBackColor = true;
			// 
			// BHOLD
			// 
			BHOLD.BackColor = Color.Silver;
			BHOLD.FlatStyle = FlatStyle.System;
			BHOLD.Font = new Font("Arial", 8.0f, FontStyle.Bold, GraphicsUnit.Point, 0);
			BHOLD.ForeColor = Color.Black;
			BHOLD.Location = new Point(573, 70);
			BHOLD.Name = "BHOLD";
			BHOLD.Size = new Size(94, 21);
			BHOLD.TabIndex = 118;
			BHOLD.Text = "&Hold/Resume";
			BHOLD.UseVisualStyleBackColor = true;
			// 
			// BPWR
			// 
			BPWR.BackColor = Color.Silver;
			BPWR.FlatStyle = FlatStyle.System;
			BPWR.ForeColor = Color.Black;
			BPWR.Location = new Point(441, 150);
			BPWR.Name = "BPWR";
			BPWR.Size = new Size(35, 21);
			BPWR.TabIndex = 119;
			BPWR.Text = "P&wr";
			BPWR.UseVisualStyleBackColor = true;
			// 
			// PicRecord
			// 
			PicRecord.BackColor = Color.Black;
			PicRecord.Cursor = Cursors.Default;
			PicRecord.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			PicRecord.ForeColor = Color.Black;
			PicRecord.Image = (Image)resources.GetObject("PicRecord.Image");
			PicRecord.Location = new Point(245, 39);
			PicRecord.Name = "PicRecord";
			PicRecord.RightToLeft = RightToLeft.No;
			PicRecord.Size = new Size(44, 16);
			PicRecord.SizeMode = PictureBoxSizeMode.AutoSize;
			PicRecord.TabIndex = 120;
			PicRecord.TabStop = false;
			PicRecord.Visible = false;
			// 
			// PicRecordOff
			// 
			PicRecordOff.BackColor = Color.Black;
			PicRecordOff.Cursor = Cursors.Default;
			PicRecordOff.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			PicRecordOff.ForeColor = Color.Black;
			PicRecordOff.Image = (Image)resources.GetObject("PicRecordOff.Image");
			PicRecordOff.Location = new Point(245, 39);
			PicRecordOff.Name = "PicRecordOff";
			PicRecordOff.RightToLeft = RightToLeft.No;
			PicRecordOff.Size = new Size(44, 16);
			PicRecordOff.SizeMode = PictureBoxSizeMode.AutoSize;
			PicRecordOff.TabIndex = 121;
			PicRecordOff.TabStop = false;
			PicRecordOff.Visible = false;
			// 
			// lblNegDelay
			// 
			lblNegDelay.AutoSize = true;
			lblNegDelay.BackColor = Color.Black;
			lblNegDelay.Cursor = Cursors.Default;
			lblNegDelay.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblNegDelay.ForeColor = Color.FromArgb(0, 192, 0);
			lblNegDelay.Location = new Point(342, 218);
			lblNegDelay.Name = "lblNegDelay";
			lblNegDelay.RightToLeft = RightToLeft.Yes;
			lblNegDelay.Size = new Size(29, 16);
			lblNegDelay.TabIndex = 122;
			lblNegDelay.Text = "120";
			lblNegDelay.TextAlign = ContentAlignment.TopRight;
			// 
			// frmCtlWin
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(684, 270);
			Controls.Add(lblNegDelay);
			Controls.Add(PicRecordOff);
			Controls.Add(PicRecord);
			Controls.Add(BPWR);
			Controls.Add(BHOLD);
			Controls.Add(BSCAN);
			Controls.Add(BRIGHT);
			Controls.Add(BFUNC);
			Controls.Add(BLEFT);
			Controls.Add(MainMenu1);
			Controls.Add(lblBat);
			Controls.Add(BVOL);
			Controls.Add(_Label1_2);
			Controls.Add(_Label1_1);
			Controls.Add(PicCC);
			Controls.Add(prgSignal);
			Controls.Add(cmdLink);
			Controls.Add(prgBat);
			Controls.Add(picDownArrow);
			Controls.Add(BSQL);
			Controls.Add(cmdStopCom);
			Controls.Add(_lblDisp_7);
			Controls.Add(prgP25);
			Controls.Add(picUpArrow);
			Controls.Add(_Label1_0);
			Controls.Add(_lblDisp_6);
			Controls.Add(BLO);
			Controls.Add(_lblDisp_0);
			Controls.Add(BMENU);
			Controls.Add(PicLEDON);
			Controls.Add(BGPS);
			Controls.Add(_lblCursor_1);
			Controls.Add(BWX);
			Controls.Add(_lblCursor_0);
			Controls.Add(BPRI);
			Controls.Add(picLEDOff);
			Controls.Add(BYES);
			Controls.Add(lblLO);
			Controls.Add(B0);
			Controls.Add(lblHold);
			Controls.Add(BNO);
			Controls.Add(picLowBatt);
			Controls.Add(B9);
			Controls.Add(_lblDisp_5);
			Controls.Add(B8);
			Controls.Add(_lblDisp_8);
			Controls.Add(B7);
			Controls.Add(_lblDisp_2);
			Controls.Add(B6);
			Controls.Add(_lblDisp_1);
			Controls.Add(B5);
			Controls.Add(_lblCursor_2);
			Controls.Add(B4);
			Controls.Add(_lblDisp_3);
			Controls.Add(B3);
			Controls.Add(sldOpacity);
			Controls.Add(B2);
			Controls.Add(_lblDisp_4);
			Controls.Add(B1);
			Controls.Add(sldVol);
			Controls.Add(Label2);
			Controls.Add(sldSql);
			Controls.Add(chkTopMost);
			Controls.Add(Shape1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			ForeColor = Color.FromArgb(181, 194, 182);
			Icon = (Icon)resources.GetObject("$this.Icon");
			KeyPreview = true;
			Location = new Point(11, 57);
			MainMenuStrip = MainMenu1;
			MaximizeBox = false;
			Name = "frmCtlWin";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterScreen;
			Text = "Virtual Scanner";
			((System.ComponentModel.ISupportInitialize)sldSql).EndInit();
			((System.ComponentModel.ISupportInitialize)sldVol).EndInit();
			((System.ComponentModel.ISupportInitialize)sldOpacity).EndInit();
			((System.ComponentModel.ISupportInitialize)picLowBatt).EndInit();
			((System.ComponentModel.ISupportInitialize)picLEDOff).EndInit();
			((System.ComponentModel.ISupportInitialize)PicLEDON).EndInit();
			((System.ComponentModel.ISupportInitialize)picUpArrow).EndInit();
			((System.ComponentModel.ISupportInitialize)picDownArrow).EndInit();
			((System.ComponentModel.ISupportInitialize)PicCC).EndInit();
			((System.ComponentModel.ISupportInitialize)Label1).EndInit();
			((System.ComponentModel.ISupportInitialize)PicKeyUp).EndInit();
			((System.ComponentModel.ISupportInitialize)imgKeyOld).EndInit();
			((System.ComponentModel.ISupportInitialize)lblCursor).EndInit();
			((System.ComponentModel.ISupportInitialize)lblDisp).EndInit();
			((System.ComponentModel.ISupportInitialize)mnuJServ).EndInit();
			((System.ComponentModel.ISupportInitialize)mnuJServMain).EndInit();
			((System.ComponentModel.ISupportInitialize)mnuWX).EndInit();
			((System.ComponentModel.ISupportInitialize)picKeyDown).EndInit();
			MainMenu1.ResumeLayout(false);
			MainMenu1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)PicRecord).EndInit();
			((System.ComponentModel.ISupportInitialize)PicRecordOff).EndInit();
			Activated += new EventHandler(frmCtlWin_Activated);
			Load += new EventHandler(frmCtlWin_Load);
			FormClosed += new FormClosedEventHandler(frmCtlWin_FormClosed);
			KeyPress += new KeyPressEventHandler(frmCtlWin_KeyPress);
			PreviewKeyDown += new PreviewKeyDownEventHandler(frmCtlWin_PreviewKeyDown);
			ResumeLayout(false);
			PerformLayout();

		}
		internal FontDialog FontDialog1;
		internal OpenFileDialog OpenFileDialog1;
		internal TrackBar sldSql;
		internal TrackBar sldVol;
		internal TrackBar sldOpacity;
		internal CheckBox chkTopMost;
		internal ColorDialog ColorDialog1;
		internal Button BLO;
		internal Button BMENU;
		internal Button BGPS;
		internal Button BWX;
		internal Button BPRI;
		internal Button BYES;
		internal Button B0;
		internal Button BNO;
		internal Button B9;
		internal Button B8;
		internal Button B7;
		internal Button B6;
		internal Button B5;
		internal Button B4;
		internal Button B3;
		internal Button B2;
		internal Button B1;
		internal Button BVOL;
		internal Button BSQL;
		internal Button BLEFT;
		internal Button BFUNC;
		internal Button BRIGHT;
		internal Button BSCAN;
		internal Button BHOLD;
		internal Button BPWR;
		internal ToolStripMenuItem ShowHideMainWindowToolStripMenuItem;
		internal ToolStripMenuItem JumpToFrequencyToolStripMenuItem;
		internal ToolStripMenuItem SetupAudioRecordingToolStripMenuItem;
		public PictureBox PicRecord;
		public PictureBox PicRecordOff;
		public Label lblNegDelay;
		internal ToolStripMenuItem RemoteControlToolStripMenuItem;
		internal ToolStripMenuItem SetupToolStripMenuItem;
		#endregion
	}
}