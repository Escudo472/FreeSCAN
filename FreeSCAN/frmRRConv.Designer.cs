using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmRRCon
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmRRCon() : base()
		{
			ActiveServ = initialActiveServ();
			// This call is required by the Windows Form Designer.
			InitializeComponent();
		}
		// Form overrides dispose to clean up the component list.
		[DebuggerNonUserCode()]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing)
			{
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
		public ToolStripStatusLabel _StatusBar_Panel1;
		public StatusStrip StatusBar;
		public Button cmdSaveHome;
		public Button cmdJumpHome;
		public Button cmdViewBrowse;
		public Button cmdAmerica;
		public Button cmdCanada;
		public Button cmdSignUp;
		public Button cmdImport;
		public TextBox txtSysName;
		public CheckedListBox lstGroup;
		public Button _cmdSiteChkAll_3;
		public Button _cmdSiteChkAll_2;
		public TabPage _tabImport_TabPage0;
		// Public WithEvents grdFreq As AxMSFlexGridLib.AxMSFlexGrid
		public CheckBox chkSkipDig;
		public CheckBox chkDescComm;
		public CheckBox chkCompress;
		public CheckBox chkDisp;
		public TabPage _tabImport_TabPage2;
		public TabControl tabImport;
		public ComboBox cmbCntAgency;
		public ComboBox cmbCounty;
		public ComboBox cmbProvAgency;
		public ComboBox cmbProvince;
		public Button cmdConnect;
		public ComboBox cmbCountry;
		public CheckBox chkSavepw;
		public TextBox txtpassword;
		public TextBox txtUserName;
		public Label _lblCnt_4;
		public Label _lblCnt_3;
		public Label _lblCnt_2;
		public Label _lblCnt_1;
		public Label _lblCnt_0;
		public Label Label2;
		public Label _Label1_6;
		public Label _Label1_5;
		public Label _Label1_4;
		public Label _Label1_3;
		public Label _Label1_2;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label1;
		public Microsoft.VisualBasic.Compatibility.VB6.ButtonArray cmdSiteChkAll;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblCnt;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			Label _Label1_0;
			Label Label4;
			Label Label7;
			Label Label8;
			RadioButton RadioButton4;
			ComboBox cmbQKCantFind;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRRCon));
			ToolTip1 = new ToolTip(components);
			chkSkipDig = new CheckBox();
			cmdSaveHome = new Button();
			cmdSaveHome.Click += new EventHandler(cmdSaveHome_Click);
			cmdJumpHome = new Button();
			cmdJumpHome.Click += new EventHandler(cmdJumpHome_Click);
			cmdAmerica = new Button();
			cmdAmerica.Click += new EventHandler(cmdAmerica_Click);
			cmdCanada = new Button();
			cmdCanada.Click += new EventHandler(cmdCanada_Click);
			chkMiscGroup = new CheckBox();
			chkMiscGroup.CheckedChanged += new EventHandler(chkMiscGroup_CheckedChanged);
			chkSkipMode = new CheckBox();
			chkGPSDefault = new CheckBox();
			StatusBar = new StatusStrip();
			_StatusBar_Panel1 = new ToolStripStatusLabel();
			_StatusBar_Panel1.Click += new EventHandler(_StatusBar_Panel1_Click);
			PictureBox1 = new PictureBox();
			cmdViewBrowse = new Button();
			cmdViewBrowse.Click += new EventHandler(cmdViewBrowse_Click);
			cmdSignUp = new Button();
			cmdSignUp.Click += new EventHandler(cmdSignUp_Click);
			cmdImport = new Button();
			cmdImport.Click += new EventHandler(cmdImport_Click);
			txtSysName = new TextBox();
			tabImport = new TabControl();
			_tabImport_TabPage0 = new TabPage();
			cmdChkNone = new Button();
			cmdChkNone.Click += new EventHandler(cmdChkNone_Click);
			cmdChkAll = new Button();
			cmdChkAll.Click += new EventHandler(cmdChkAll_Click);
			lstGroup = new CheckedListBox();
			_cmdSiteChkAll_3 = new Button();
			_cmdSiteChkAll_2 = new Button();
			TabPage10 = new TabPage();
			lstTag = new CheckedListBox();
			lstTag.KeyUp += new KeyEventHandler(lstTag_KeyUp);
			lstTag.MouseUp += new MouseEventHandler(lstTag_MouseUp);
			_tabImport_TabPage2 = new TabPage();
			cmdFindQK = new Button();
			cmdFindQK.Click += new EventHandler(cmdFindQK_Click);
			cmbQK = new ComboBox();
			radManQK = new RadioButton();
			radAutoQK = new RadioButton();
			cmbNumMisc = new ComboBox();
			cmbNumMisc.SelectedIndexChanged += new EventHandler(cmbNumMisc_SelectedIndexChanged);
			chkDescComm = new CheckBox();
			chkCompress = new CheckBox();
			chkDisp = new CheckBox();
			TabPage1 = new TabPage();
			txtLog = new TextBox();
			cmbCntAgency = new ComboBox();
			cmbCntAgency.SelectedIndexChanged += new EventHandler(cmbCntAgency_SelectedIndexChanged);
			cmbCounty = new ComboBox();
			cmbCounty.SelectedIndexChanged += new EventHandler(cmbCounty_SelectedIndexChanged);
			cmbProvAgency = new ComboBox();
			cmbProvAgency.SelectedIndexChanged += new EventHandler(cmbProvAgency_SelectedIndexChanged);
			cmbProvince = new ComboBox();
			cmbProvince.SelectedIndexChanged += new EventHandler(cmbProvince_SelectedIndexChanged);
			cmdConnect = new Button();
			cmdConnect.Click += new EventHandler(cmdConnect_Click);
			cmbCountry = new ComboBox();
			cmbCountry.SelectedIndexChanged += new EventHandler(cmbCountry_SelectedIndexChanged);
			chkSavepw = new CheckBox();
			chkSavepw.CheckStateChanged += new EventHandler(chkSavepw_CheckStateChanged);
			txtpassword = new TextBox();
			txtUserName = new TextBox();
			_lblCnt_4 = new Label();
			_lblCnt_3 = new Label();
			_lblCnt_2 = new Label();
			_lblCnt_1 = new Label();
			_lblCnt_0 = new Label();
			Label2 = new Label();
			_Label1_6 = new Label();
			_Label1_5 = new Label();
			_Label1_4 = new Label();
			_Label1_3 = new Label();
			_Label1_2 = new Label();
			_Label1_1 = new Label();
			Label1 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			cmdSiteChkAll = new Microsoft.VisualBasic.Compatibility.VB6.ButtonArray(components);
			cmdSiteChkAll.Click += new EventHandler(cmdSiteChkAll_Click);
			lblCnt = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			MenuStrip2 = new MenuStrip();
			HistoryToolStripMenuItem = new ToolStripMenuItem();
			H1 = new ToolStripMenuItem();
			H1.Click += new EventHandler(H1_Click);
			H2 = new ToolStripMenuItem();
			H2.Click += new EventHandler(H2_Click);
			H3 = new ToolStripMenuItem();
			H3.Click += new EventHandler(H3_Click);
			H4 = new ToolStripMenuItem();
			H4.Click += new EventHandler(H4_Click);
			H5 = new ToolStripMenuItem();
			H5.Click += new EventHandler(H5_Click);
			ClearAllHistoryToolStripMenuItem = new ToolStripMenuItem();
			ClearAllHistoryToolStripMenuItem.Click += new EventHandler(ClearAllHistoryToolStripMenuItem_Click);
			TabPage2 = new TabPage();
			lblGrpSel = new Label();
			cmdGroupChkNone = new Button();
			cmdGroupChkAll = new Button();
			Button1 = new Button();
			Button2 = new Button();
			CheckedListBox1 = new CheckedListBox();
			lstSite = new CheckedListBox();
			TabPage3 = new TabPage();
			chkCtlOnly = new CheckBox();
			Label3 = new Label();
			cmdFindFree = new Button();
			OptQK0 = new RadioButton();
			OptQK2 = new RadioButton();
			OptQK1 = new RadioButton();
			chkSkipENc = new CheckBox();
			chkConCh = new CheckBox();
			CheckBox1 = new CheckBox();
			CheckBox2 = new CheckBox();
			CheckBox3 = new CheckBox();
			CheckBox4 = new CheckBox();
			TabPage4 = new TabPage();
			TabPage5 = new TabPage();
			TextBox1 = new TextBox();
			TabPage6 = new TabPage();
			Label5 = new Label();
			Button3 = new Button();
			Button4 = new Button();
			Button5 = new Button();
			Button6 = new Button();
			CheckedListBox2 = new CheckedListBox();
			CheckedListBox3 = new CheckedListBox();
			TabPage7 = new TabPage();
			CheckBox5 = new CheckBox();
			Label6 = new Label();
			Button7 = new Button();
			ComboBox1 = new ComboBox();
			RadioButton1 = new RadioButton();
			RadioButton2 = new RadioButton();
			RadioButton3 = new RadioButton();
			CheckBox6 = new CheckBox();
			CheckBox7 = new CheckBox();
			CheckBox8 = new CheckBox();
			CheckBox9 = new CheckBox();
			CheckBox10 = new CheckBox();
			CheckBox11 = new CheckBox();
			TabPage8 = new TabPage();
			CheckedListBox4 = new CheckedListBox();
			TabPage9 = new TabPage();
			TextBox2 = new TextBox();
			_Label1_0 = new Label();
			Label4 = new Label();
			Label7 = new Label();
			Label8 = new Label();
			RadioButton4 = new RadioButton();
			cmbQKCantFind = new ComboBox();
			StatusBar.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)PictureBox1).BeginInit();
			tabImport.SuspendLayout();
			_tabImport_TabPage0.SuspendLayout();
			TabPage10.SuspendLayout();
			_tabImport_TabPage2.SuspendLayout();
			TabPage1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)Label1).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmdSiteChkAll).BeginInit();
			((System.ComponentModel.ISupportInitialize)lblCnt).BeginInit();
			MenuStrip2.SuspendLayout();
			TabPage2.SuspendLayout();
			TabPage3.SuspendLayout();
			TabPage4.SuspendLayout();
			TabPage5.SuspendLayout();
			TabPage6.SuspendLayout();
			TabPage7.SuspendLayout();
			TabPage8.SuspendLayout();
			TabPage9.SuspendLayout();
			SuspendLayout();
			// 
			// _Label1_0
			// 
			_Label1_0.BackColor = SystemColors.Control;
			_Label1_0.Cursor = Cursors.Default;
			_Label1_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_0.ForeColor = SystemColors.ControlText;
			_Label1_0.Location = new Point(23, 31);
			_Label1_0.Name = "_Label1_0";
			_Label1_0.RightToLeft = RightToLeft.No;
			_Label1_0.Size = new Size(35, 17);
			_Label1_0.TabIndex = 77;
			_Label1_0.Text = "Login";
			// 
			// Label4
			// 
			Label4.Location = new Point(3, 9);
			Label4.Name = "Label4";
			Label4.Size = new Size(516, 38);
			Label4.TabIndex = 0;
			Label4.Text = "You can use this feature to fine tune which channels you want downloaded. Putting" + " a checkmark next to a tag will cause channels with that tag to not be downloade" + "d. ";

			// 
			// Label7
			// 
			Label7.Location = new Point(3, 9);
			Label7.Name = "Label7";
			Label7.Size = new Size(516, 38);
			Label7.TabIndex = 0;
			Label7.Text = "You can use this feature to fine tune which channels you want downloaded. Putting" + " a checkmark next to a tag will cause channels with that tag to not be downloade" + "d. ";

			// 
			// Label8
			// 
			Label8.Location = new Point(3, 9);
			Label8.Name = "Label8";
			Label8.Size = new Size(516, 38);
			Label8.TabIndex = 3;
			Label8.Text = "You can use this feature to fine tune which channels you want downloaded. Putting" + " a checkmark next to a tag will cause channels with that tag to not be downloade" + "d. ";

			// 
			// RadioButton4
			// 
			RadioButton4.AutoSize = true;
			RadioButton4.Checked = true;
			RadioButton4.Location = new Point(401, 9);
			RadioButton4.Name = "RadioButton4";
			RadioButton4.Size = new Size(149, 18);
			RadioButton4.TabIndex = 39;
			RadioButton4.TabStop = true;
			RadioButton4.Text = "Don't assign a system QK";
			RadioButton4.UseVisualStyleBackColor = true;
			// 
			// cmbQKCantFind
			// 
			cmbQKCantFind.FormattingEnabled = true;
			cmbQKCantFind.Location = new Point(0, 0);
			cmbQKCantFind.Name = "cmbQKCantFind";
			cmbQKCantFind.Size = new Size(55, 21);
			cmbQKCantFind.TabIndex = 46;
			// 
			// chkSkipDig
			// 
			chkSkipDig.AutoSize = true;
			chkSkipDig.BackColor = Color.Transparent;
			chkSkipDig.Cursor = Cursors.Default;
			chkSkipDig.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSkipDig.ForeColor = SystemColors.ControlText;
			chkSkipDig.Location = new Point(16, 93);
			chkSkipDig.Name = "chkSkipDig";
			chkSkipDig.RightToLeft = RightToLeft.No;
			chkSkipDig.Size = new Size(176, 18);
			chkSkipDig.TabIndex = 36;
			chkSkipDig.Text = "Skip channels marked as &digital";
			ToolTip1.SetToolTip(chkSkipDig, "Selecting this to avoid channels incompatible with an analog-only scanner");
			chkSkipDig.UseVisualStyleBackColor = false;
			// 
			// cmdSaveHome
			// 
			cmdSaveHome.BackColor = SystemColors.Control;
			cmdSaveHome.Cursor = Cursors.Default;
			cmdSaveHome.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdSaveHome.ForeColor = SystemColors.ControlText;
			cmdSaveHome.Image = (Image)resources.GetObject("cmdSaveHome.Image");
			cmdSaveHome.Location = new Point(136, 145);
			cmdSaveHome.Name = "cmdSaveHome";
			cmdSaveHome.RightToLeft = RightToLeft.No;
			cmdSaveHome.Size = new Size(40, 37);
			cmdSaveHome.TabIndex = 39;
			cmdSaveHome.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdSaveHome, "Save present location as my home location");
			cmdSaveHome.UseVisualStyleBackColor = false;
			// 
			// cmdJumpHome
			// 
			cmdJumpHome.BackColor = SystemColors.Control;
			cmdJumpHome.Cursor = Cursors.Default;
			cmdJumpHome.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdJumpHome.ForeColor = SystemColors.ControlText;
			cmdJumpHome.Image = (Image)resources.GetObject("cmdJumpHome.Image");
			cmdJumpHome.Location = new Point(69, 144);
			cmdJumpHome.Name = "cmdJumpHome";
			cmdJumpHome.RightToLeft = RightToLeft.No;
			cmdJumpHome.Size = new Size(43, 37);
			cmdJumpHome.TabIndex = 38;
			cmdJumpHome.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdJumpHome, "Recall my home location");
			cmdJumpHome.UseVisualStyleBackColor = false;
			// 
			// cmdAmerica
			// 
			cmdAmerica.BackColor = SystemColors.Control;
			cmdAmerica.Cursor = Cursors.Default;
			cmdAmerica.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAmerica.ForeColor = SystemColors.ControlText;
			cmdAmerica.Image = (Image)resources.GetObject("cmdAmerica.Image");
			cmdAmerica.Location = new Point(18, 171);
			cmdAmerica.Name = "cmdAmerica";
			cmdAmerica.RightToLeft = RightToLeft.No;
			cmdAmerica.Size = new Size(45, 24);
			cmdAmerica.TabIndex = 35;
			cmdAmerica.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdAmerica, "Jump to US");
			cmdAmerica.UseVisualStyleBackColor = false;
			// 
			// cmdCanada
			// 
			cmdCanada.BackColor = SystemColors.Control;
			cmdCanada.Cursor = Cursors.Default;
			cmdCanada.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCanada.ForeColor = SystemColors.ControlText;
			cmdCanada.Image = (Image)resources.GetObject("cmdCanada.Image");
			cmdCanada.Location = new Point(18, 144);
			cmdCanada.Name = "cmdCanada";
			cmdCanada.RightToLeft = RightToLeft.No;
			cmdCanada.Size = new Size(45, 27);
			cmdCanada.TabIndex = 34;
			cmdCanada.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdCanada, "Jump to Canada");
			cmdCanada.UseVisualStyleBackColor = false;
			// 
			// chkMiscGroup
			// 
			chkMiscGroup.BackColor = Color.Transparent;
			chkMiscGroup.Cursor = Cursors.Default;
			chkMiscGroup.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkMiscGroup.ForeColor = SystemColors.ControlText;
			chkMiscGroup.Location = new Point(16, 143);
			chkMiscGroup.Name = "chkMiscGroup";
			chkMiscGroup.RightToLeft = RightToLeft.No;
			chkMiscGroup.Size = new Size(304, 37);
			chkMiscGroup.TabIndex = 37;
			chkMiscGroup.Text = "Place channels in a 'Misc.' group, if the group being imported has this many chan" + "nels or fewer:";
			ToolTip1.SetToolTip(chkMiscGroup, "Selecting this prevents having many groups that only have one or a few channels i" + "n them by putting them all into one Misc group");
			chkMiscGroup.UseVisualStyleBackColor = false;
			// 
			// chkSkipMode
			// 
			chkSkipMode.AutoSize = true;
			chkSkipMode.BackColor = Color.Transparent;
			chkSkipMode.Cursor = Cursors.Default;
			chkSkipMode.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSkipMode.ForeColor = SystemColors.ControlText;
			chkSkipMode.Location = new Point(16, 118);
			chkSkipMode.Name = "chkSkipMode";
			chkSkipMode.RightToLeft = RightToLeft.No;
			chkSkipMode.Size = new Size(287, 18);
			chkSkipMode.TabIndex = 44;
			chkSkipMode.Text = "Skip channels with incompatible modulation (eg TRBO)";
			ToolTip1.SetToolTip(chkSkipMode, "Selecting this to avoid channels incompatible with an analog-only scanner");
			chkSkipMode.UseVisualStyleBackColor = false;
			// 
			// chkGPSDefault
			// 
			chkGPSDefault.AutoSize = true;
			chkGPSDefault.BackColor = Color.Transparent;
			chkGPSDefault.Cursor = Cursors.Default;
			chkGPSDefault.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkGPSDefault.ForeColor = SystemColors.ControlText;
			chkGPSDefault.Location = new Point(390, 126);
			chkGPSDefault.Name = "chkGPSDefault";
			chkGPSDefault.RightToLeft = RightToLeft.No;
			chkGPSDefault.Size = new Size(154, 18);
			chkGPSDefault.TabIndex = 45;
			chkGPSDefault.Text = "Enable GPS use by default";
			ToolTip1.SetToolTip(chkGPSDefault, "Selecting this would set the \"GPS Enabled\" flag on all systems/groups to ON");
			chkGPSDefault.UseVisualStyleBackColor = false;
			// 
			// StatusBar
			// 
			StatusBar.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			StatusBar.Items.AddRange(new ToolStripItem[] { _StatusBar_Panel1 });
			StatusBar.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
			StatusBar.Location = new Point(0, 508);
			StatusBar.Name = "StatusBar";
			StatusBar.Size = new Size(611, 22);
			StatusBar.TabIndex = 12;
			// 
			// _StatusBar_Panel1
			// 
			_StatusBar_Panel1.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;

			_StatusBar_Panel1.BorderStyle = Border3DStyle.SunkenOuter;
			_StatusBar_Panel1.Margin = new Padding(0);
			_StatusBar_Panel1.Name = "_StatusBar_Panel1";
			_StatusBar_Panel1.Overflow = ToolStripItemOverflow.Never;
			_StatusBar_Panel1.Size = new Size(4, 22);
			_StatusBar_Panel1.Spring = true;
			_StatusBar_Panel1.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// PictureBox1
			// 
			PictureBox1.BorderStyle = BorderStyle.FixedSingle;
			PictureBox1.Image = (Image)resources.GetObject("PictureBox1.Image");
			PictureBox1.Location = new Point(349, 33);
			PictureBox1.Name = "PictureBox1";
			PictureBox1.Size = new Size(244, 61);
			PictureBox1.TabIndex = 76;
			PictureBox1.TabStop = false;
			// 
			// cmdViewBrowse
			// 
			cmdViewBrowse.BackColor = SystemColors.Control;
			cmdViewBrowse.Cursor = Cursors.Default;
			cmdViewBrowse.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdViewBrowse.ForeColor = SystemColors.ControlText;
			cmdViewBrowse.Location = new Point(362, 472);
			cmdViewBrowse.Name = "cmdViewBrowse";
			cmdViewBrowse.RightToLeft = RightToLeft.No;
			cmdViewBrowse.Size = new Size(121, 25);
			cmdViewBrowse.TabIndex = 37;
			cmdViewBrowse.Text = "View in &Browser...";
			cmdViewBrowse.UseVisualStyleBackColor = true;
			// 
			// cmdSignUp
			// 
			cmdSignUp.BackColor = SystemColors.Control;
			cmdSignUp.Cursor = Cursors.Default;
			cmdSignUp.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdSignUp.ForeColor = SystemColors.ControlText;
			cmdSignUp.Location = new Point(199, 73);
			cmdSignUp.Name = "cmdSignUp";
			cmdSignUp.RightToLeft = RightToLeft.No;
			cmdSignUp.Size = new Size(75, 21);
			cmdSignUp.TabIndex = 23;
			cmdSignUp.Text = "S&ign Up";
			cmdSignUp.UseVisualStyleBackColor = true;
			// 
			// cmdImport
			// 
			cmdImport.BackColor = SystemColors.Control;
			cmdImport.Cursor = Cursors.Default;
			cmdImport.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdImport.ForeColor = SystemColors.ControlText;
			cmdImport.Location = new Point(487, 472);
			cmdImport.Name = "cmdImport";
			cmdImport.RightToLeft = RightToLeft.No;
			cmdImport.Size = new Size(109, 25);
			cmdImport.TabIndex = 21;
			cmdImport.Text = "&Import";
			cmdImport.UseVisualStyleBackColor = true;
			// 
			// txtSysName
			// 
			txtSysName.AcceptsReturn = true;
			txtSysName.BackColor = SystemColors.Window;
			txtSysName.Cursor = Cursors.IBeam;
			txtSysName.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtSysName.ForeColor = SystemColors.WindowText;
			txtSysName.Location = new Point(19, 476);
			txtSysName.MaxLength = 16;
			txtSysName.Name = "txtSysName";
			txtSysName.RightToLeft = RightToLeft.No;
			txtSysName.Size = new Size(157, 20);
			txtSysName.TabIndex = 19;
			txtSysName.Text = "txtSysName";
			// 
			// tabImport
			// 
			tabImport.Controls.Add(_tabImport_TabPage0);
			tabImport.Controls.Add(TabPage10);
			tabImport.Controls.Add(_tabImport_TabPage2);
			tabImport.Controls.Add(TabPage1);
			tabImport.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			tabImport.ItemSize = new Size(42, 18);
			tabImport.Location = new Point(18, 203);
			tabImport.Name = "tabImport";
			tabImport.SelectedIndex = 0;
			tabImport.Size = new Size(577, 254);
			tabImport.TabIndex = 18;
			// 
			// _tabImport_TabPage0
			// 
			_tabImport_TabPage0.Controls.Add(cmdChkNone);
			_tabImport_TabPage0.Controls.Add(cmdChkAll);
			_tabImport_TabPage0.Controls.Add(lstGroup);
			_tabImport_TabPage0.Controls.Add(_cmdSiteChkAll_3);
			_tabImport_TabPage0.Controls.Add(_cmdSiteChkAll_2);
			_tabImport_TabPage0.Location = new Point(4, 22);
			_tabImport_TabPage0.Name = "_tabImport_TabPage0";
			_tabImport_TabPage0.Size = new Size(569, 228);
			_tabImport_TabPage0.TabIndex = 0;
			_tabImport_TabPage0.Text = "Groups";
			_tabImport_TabPage0.UseVisualStyleBackColor = true;
			// 
			// cmdChkNone
			// 
			cmdChkNone.Location = new Point(59, 190);
			cmdChkNone.Name = "cmdChkNone";
			cmdChkNone.Size = new Size(50, 22);
			cmdChkNone.TabIndex = 43;
			cmdChkNone.Text = "&None";
			cmdChkNone.UseVisualStyleBackColor = true;
			// 
			// cmdChkAll
			// 
			cmdChkAll.Location = new Point(3, 190);
			cmdChkAll.Name = "cmdChkAll";
			cmdChkAll.Size = new Size(50, 22);
			cmdChkAll.TabIndex = 42;
			cmdChkAll.Text = "&All";
			cmdChkAll.UseVisualStyleBackColor = true;
			// 
			// lstGroup
			// 
			lstGroup.BackColor = SystemColors.Window;
			lstGroup.CheckOnClick = true;
			lstGroup.Cursor = Cursors.Default;
			lstGroup.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lstGroup.ForeColor = SystemColors.WindowText;
			lstGroup.Location = new Point(3, 0);
			lstGroup.Name = "lstGroup";
			lstGroup.RightToLeft = RightToLeft.No;
			lstGroup.Size = new Size(549, 184);
			lstGroup.TabIndex = 24;
			// 
			// _cmdSiteChkAll_3
			// 
			_cmdSiteChkAll_3.BackColor = SystemColors.Control;
			_cmdSiteChkAll_3.Cursor = Cursors.Default;
			_cmdSiteChkAll_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdSiteChkAll_3.ForeColor = SystemColors.ControlText;
			cmdSiteChkAll.SetIndex(_cmdSiteChkAll_3, 3);
			_cmdSiteChkAll_3.Location = new Point(60, 296);
			_cmdSiteChkAll_3.Name = "_cmdSiteChkAll_3";
			_cmdSiteChkAll_3.RightToLeft = RightToLeft.No;
			_cmdSiteChkAll_3.Size = new Size(37, 17);
			_cmdSiteChkAll_3.TabIndex = 40;
			_cmdSiteChkAll_3.Text = "&None";
			_cmdSiteChkAll_3.UseVisualStyleBackColor = false;
			// 
			// _cmdSiteChkAll_2
			// 
			_cmdSiteChkAll_2.BackColor = SystemColors.Control;
			_cmdSiteChkAll_2.Cursor = Cursors.Default;
			_cmdSiteChkAll_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdSiteChkAll_2.ForeColor = SystemColors.ControlText;
			cmdSiteChkAll.SetIndex(_cmdSiteChkAll_2, 2);
			_cmdSiteChkAll_2.Location = new Point(16, 296);
			_cmdSiteChkAll_2.Name = "_cmdSiteChkAll_2";
			_cmdSiteChkAll_2.RightToLeft = RightToLeft.No;
			_cmdSiteChkAll_2.Size = new Size(37, 17);
			_cmdSiteChkAll_2.TabIndex = 41;
			_cmdSiteChkAll_2.Text = "A&ll";
			_cmdSiteChkAll_2.UseVisualStyleBackColor = false;
			// 
			// TabPage10
			// 
			TabPage10.Controls.Add(lstTag);
			TabPage10.Controls.Add(Label8);
			TabPage10.Location = new Point(4, 22);
			TabPage10.Name = "TabPage10";
			TabPage10.Size = new Size(569, 228);
			TabPage10.TabIndex = 4;
			TabPage10.Text = "My Skip Tags";
			TabPage10.UseVisualStyleBackColor = true;
			// 
			// lstTag
			// 
			lstTag.CheckOnClick = true;
			lstTag.FormattingEnabled = true;
			lstTag.Location = new Point(6, 50);
			lstTag.MultiColumn = true;
			lstTag.Name = "lstTag";
			lstTag.Size = new Size(546, 169);
			lstTag.TabIndex = 4;
			// 
			// _tabImport_TabPage2
			// 
			_tabImport_TabPage2.Controls.Add(chkGPSDefault);
			_tabImport_TabPage2.Controls.Add(chkSkipMode);
			_tabImport_TabPage2.Controls.Add(cmdFindQK);
			_tabImport_TabPage2.Controls.Add(cmbQK);
			_tabImport_TabPage2.Controls.Add(radManQK);
			_tabImport_TabPage2.Controls.Add(radAutoQK);
			_tabImport_TabPage2.Controls.Add(RadioButton4);
			_tabImport_TabPage2.Controls.Add(cmbNumMisc);
			_tabImport_TabPage2.Controls.Add(chkMiscGroup);
			_tabImport_TabPage2.Controls.Add(chkSkipDig);
			_tabImport_TabPage2.Controls.Add(chkDescComm);
			_tabImport_TabPage2.Controls.Add(chkCompress);
			_tabImport_TabPage2.Controls.Add(chkDisp);
			_tabImport_TabPage2.Location = new Point(4, 22);
			_tabImport_TabPage2.Name = "_tabImport_TabPage2";
			_tabImport_TabPage2.Size = new Size(569, 228);
			_tabImport_TabPage2.TabIndex = 2;
			_tabImport_TabPage2.Text = "Options";
			_tabImport_TabPage2.UseVisualStyleBackColor = true;
			// 
			// cmdFindQK
			// 
			cmdFindQK.BackColor = SystemColors.Control;
			cmdFindQK.Cursor = Cursors.Default;
			cmdFindQK.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdFindQK.ForeColor = SystemColors.ControlText;
			cmdFindQK.Location = new Point(486, 89);
			cmdFindQK.Name = "cmdFindQK";
			cmdFindQK.RightToLeft = RightToLeft.No;
			cmdFindQK.Size = new Size(60, 25);
			cmdFindQK.TabIndex = 43;
			cmdFindQK.Text = "&Find Free";
			cmdFindQK.UseVisualStyleBackColor = true;
			// 
			// cmbQK
			// 
			cmbQK.DropDownHeight = 200;
			cmbQK.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbQK.FormattingEnabled = true;
			cmbQK.IntegralHeight = false;
			cmbQK.Location = new Point(420, 91);
			cmbQK.Name = "cmbQK";
			cmbQK.Size = new Size(60, 22);
			cmbQK.TabIndex = 42;
			// 
			// radManQK
			// 
			radManQK.AutoSize = true;
			radManQK.Location = new Point(401, 67);
			radManQK.Name = "radManQK";
			radManQK.Size = new Size(100, 18);
			radManQK.TabIndex = 41;
			radManQK.Text = "Assign this QK:";
			radManQK.UseVisualStyleBackColor = true;
			// 
			// radAutoQK
			// 
			radAutoQK.Location = new Point(401, 26);
			radAutoQK.Name = "radAutoQK";
			radAutoQK.Size = new Size(153, 40);
			radAutoQK.TabIndex = 40;
			radAutoQK.Text = "Automatically find a free QK and assign it";
			radAutoQK.UseVisualStyleBackColor = true;
			// 
			// cmbNumMisc
			// 
			cmbNumMisc.DropDownHeight = 200;
			cmbNumMisc.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbNumMisc.FormattingEnabled = true;
			cmbNumMisc.IntegralHeight = false;
			cmbNumMisc.Location = new Point(35, 185);
			cmbNumMisc.Name = "cmbNumMisc";
			cmbNumMisc.Size = new Size(60, 22);
			cmbNumMisc.TabIndex = 38;
			// 
			// chkDescComm
			// 
			chkDescComm.AutoSize = true;
			chkDescComm.BackColor = Color.Transparent;
			chkDescComm.Cursor = Cursors.Default;
			chkDescComm.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkDescComm.ForeColor = SystemColors.ControlText;
			chkDescComm.Location = new Point(16, 68);
			chkDescComm.Name = "chkDescComm";
			chkDescComm.RightToLeft = RightToLeft.No;
			chkDescComm.Size = new Size(369, 18);
			chkDescComm.TabIndex = 33;
			chkDescComm.Text = "Store any channel name longer than 16 characters in the comment field";
			chkDescComm.UseVisualStyleBackColor = false;
			// 
			// chkCompress
			// 
			chkCompress.BackColor = Color.Transparent;
			chkCompress.Checked = true;
			chkCompress.CheckState = CheckState.Checked;
			chkCompress.Cursor = Cursors.Default;
			chkCompress.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkCompress.ForeColor = SystemColors.ControlText;
			chkCompress.Location = new Point(16, 35);
			chkCompress.Name = "chkCompress";
			chkCompress.RightToLeft = RightToLeft.No;
			chkCompress.Size = new Size(328, 35);
			chkCompress.TabIndex = 32;
			chkCompress.Text = "If a channel name exceeds 16 characters, try to compress and abbreviate it automa" + "tically";
			chkCompress.UseVisualStyleBackColor = false;
			// 
			// chkDisp
			// 
			chkDisp.BackColor = Color.Transparent;
			chkDisp.Checked = true;
			chkDisp.CheckState = CheckState.Checked;
			chkDisp.Cursor = Cursors.Default;
			chkDisp.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkDisp.ForeColor = SystemColors.ControlText;
			chkDisp.Location = new Point(16, 7);
			chkDisp.Name = "chkDisp";
			chkDisp.RightToLeft = RightToLeft.No;
			chkDisp.Size = new Size(328, 33);
			chkDisp.TabIndex = 31;
			chkDisp.Text = "If a display field is available (such as 2OPS44), use it in the channel name rath" + "er than the channel description";
			chkDisp.UseVisualStyleBackColor = false;
			// 
			// TabPage1
			// 
			TabPage1.Controls.Add(txtLog);
			TabPage1.Location = new Point(4, 22);
			TabPage1.Name = "TabPage1";
			TabPage1.Size = new Size(569, 228);
			TabPage1.TabIndex = 3;
			TabPage1.Text = "Log";
			TabPage1.UseVisualStyleBackColor = true;
			// 
			// txtLog
			// 
			txtLog.Location = new Point(1, 3);
			txtLog.Multiline = true;
			txtLog.Name = "txtLog";
			txtLog.ReadOnly = true;
			txtLog.ScrollBars = ScrollBars.Both;
			txtLog.Size = new Size(564, 222);
			txtLog.TabIndex = 0;
			// 
			// cmbCntAgency
			// 
			cmbCntAgency.BackColor = SystemColors.Window;
			cmbCntAgency.Cursor = Cursors.Default;
			cmbCntAgency.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbCntAgency.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCntAgency.ForeColor = SystemColors.WindowText;
			cmbCntAgency.Location = new Point(395, 173);
			cmbCntAgency.Name = "cmbCntAgency";
			cmbCntAgency.RightToLeft = RightToLeft.No;
			cmbCntAgency.Size = new Size(193, 22);
			cmbCntAgency.TabIndex = 16;
			// 
			// cmbCounty
			// 
			cmbCounty.BackColor = SystemColors.Window;
			cmbCounty.Cursor = Cursors.Default;
			cmbCounty.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbCounty.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCounty.ForeColor = SystemColors.WindowText;
			cmbCounty.Location = new Point(395, 117);
			cmbCounty.Name = "cmbCounty";
			cmbCounty.RightToLeft = RightToLeft.No;
			cmbCounty.Size = new Size(193, 22);
			cmbCounty.TabIndex = 15;
			// 
			// cmbProvAgency
			// 
			cmbProvAgency.BackColor = SystemColors.Window;
			cmbProvAgency.Cursor = Cursors.Default;
			cmbProvAgency.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbProvAgency.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbProvAgency.ForeColor = SystemColors.WindowText;
			cmbProvAgency.Location = new Point(187, 173);
			cmbProvAgency.Name = "cmbProvAgency";
			cmbProvAgency.RightToLeft = RightToLeft.No;
			cmbProvAgency.Size = new Size(197, 22);
			cmbProvAgency.TabIndex = 13;
			// 
			// cmbProvince
			// 
			cmbProvince.BackColor = SystemColors.Window;
			cmbProvince.Cursor = Cursors.Default;
			cmbProvince.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbProvince.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbProvince.ForeColor = SystemColors.WindowText;
			cmbProvince.Location = new Point(187, 117);
			cmbProvince.Name = "cmbProvince";
			cmbProvince.RightToLeft = RightToLeft.No;
			cmbProvince.Size = new Size(197, 22);
			cmbProvince.TabIndex = 10;
			// 
			// cmdConnect
			// 
			cmdConnect.BackColor = SystemColors.Control;
			cmdConnect.Cursor = Cursors.Default;
			cmdConnect.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdConnect.ForeColor = SystemColors.ControlText;
			cmdConnect.Location = new Point(199, 50);
			cmdConnect.Name = "cmdConnect";
			cmdConnect.RightToLeft = RightToLeft.No;
			cmdConnect.Size = new Size(75, 21);
			cmdConnect.TabIndex = 9;
			cmdConnect.Text = "&Connect";
			cmdConnect.UseVisualStyleBackColor = true;
			// 
			// cmbCountry
			// 
			cmbCountry.BackColor = SystemColors.Window;
			cmbCountry.Cursor = Cursors.Default;
			cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbCountry.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCountry.ForeColor = SystemColors.WindowText;
			cmbCountry.Location = new Point(19, 117);
			cmbCountry.Name = "cmbCountry";
			cmbCountry.RightToLeft = RightToLeft.No;
			cmbCountry.Size = new Size(157, 22);
			cmbCountry.TabIndex = 8;
			// 
			// chkSavepw
			// 
			chkSavepw.AutoSize = true;
			chkSavepw.BackColor = SystemColors.Control;
			chkSavepw.Cursor = Cursors.Default;
			chkSavepw.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSavepw.ForeColor = SystemColors.ControlText;
			chkSavepw.Location = new Point(23, 75);
			chkSavepw.Name = "chkSavepw";
			chkSavepw.RightToLeft = RightToLeft.No;
			chkSavepw.Size = new Size(94, 18);
			chkSavepw.TabIndex = 5;
			chkSavepw.Text = "&Remember me";
			chkSavepw.UseVisualStyleBackColor = false;
			// 
			// txtpassword
			// 
			txtpassword.AcceptsReturn = true;
			txtpassword.BackColor = SystemColors.Window;
			txtpassword.Cursor = Cursors.IBeam;
			txtpassword.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtpassword.ForeColor = SystemColors.WindowText;
			txtpassword.ImeMode = ImeMode.Disable;
			txtpassword.Location = new Point(113, 51);
			txtpassword.MaxLength = 60;
			txtpassword.Name = "txtpassword";
			txtpassword.PasswordChar = '*';
			txtpassword.RightToLeft = RightToLeft.No;
			txtpassword.Size = new Size(82, 20);
			txtpassword.TabIndex = 4;
			// 
			// txtUserName
			// 
			txtUserName.AcceptsReturn = true;
			txtUserName.BackColor = SystemColors.Window;
			txtUserName.Cursor = Cursors.IBeam;
			txtUserName.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtUserName.ForeColor = SystemColors.WindowText;
			txtUserName.Location = new Point(24, 51);
			txtUserName.MaxLength = 25;
			txtUserName.Name = "txtUserName";
			txtUserName.RightToLeft = RightToLeft.No;
			txtUserName.Size = new Size(82, 20);
			txtUserName.TabIndex = 3;
			// 
			// _lblCnt_4
			// 
			_lblCnt_4.AutoSize = true;
			_lblCnt_4.BackColor = SystemColors.Control;
			_lblCnt_4.Cursor = Cursors.Default;
			_lblCnt_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblCnt_4.ForeColor = SystemColors.ControlText;
			lblCnt.SetIndex(_lblCnt_4, 4);
			_lblCnt_4.Location = new Point(559, 157);
			_lblCnt_4.Name = "_lblCnt_4";
			_lblCnt_4.RightToLeft = RightToLeft.No;
			_lblCnt_4.Size = new Size(33, 14);
			_lblCnt_4.TabIndex = 30;
			_lblCnt_4.Text = "lblCnt";
			_lblCnt_4.TextAlign = ContentAlignment.TopRight;
			// 
			// _lblCnt_3
			// 
			_lblCnt_3.AutoSize = true;
			_lblCnt_3.BackColor = SystemColors.Control;
			_lblCnt_3.Cursor = Cursors.Default;
			_lblCnt_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblCnt_3.ForeColor = SystemColors.ControlText;
			lblCnt.SetIndex(_lblCnt_3, 3);
			_lblCnt_3.Location = new Point(355, 157);
			_lblCnt_3.Name = "_lblCnt_3";
			_lblCnt_3.RightToLeft = RightToLeft.No;
			_lblCnt_3.Size = new Size(33, 14);
			_lblCnt_3.TabIndex = 29;
			_lblCnt_3.Text = "lblCnt";
			_lblCnt_3.TextAlign = ContentAlignment.TopRight;
			// 
			// _lblCnt_2
			// 
			_lblCnt_2.AutoSize = true;
			_lblCnt_2.BackColor = SystemColors.Control;
			_lblCnt_2.Cursor = Cursors.Default;
			_lblCnt_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblCnt_2.ForeColor = SystemColors.ControlText;
			lblCnt.SetIndex(_lblCnt_2, 2);
			_lblCnt_2.Location = new Point(559, 101);
			_lblCnt_2.Name = "_lblCnt_2";
			_lblCnt_2.RightToLeft = RightToLeft.No;
			_lblCnt_2.Size = new Size(33, 14);
			_lblCnt_2.TabIndex = 28;
			_lblCnt_2.Text = "lblCnt";
			_lblCnt_2.TextAlign = ContentAlignment.TopRight;
			// 
			// _lblCnt_1
			// 
			_lblCnt_1.AutoSize = true;
			_lblCnt_1.BackColor = SystemColors.Control;
			_lblCnt_1.Cursor = Cursors.Default;
			_lblCnt_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblCnt_1.ForeColor = SystemColors.ControlText;
			lblCnt.SetIndex(_lblCnt_1, 1);
			_lblCnt_1.Location = new Point(355, 101);
			_lblCnt_1.Name = "_lblCnt_1";
			_lblCnt_1.RightToLeft = RightToLeft.No;
			_lblCnt_1.Size = new Size(33, 14);
			_lblCnt_1.TabIndex = 27;
			_lblCnt_1.Text = "lblCnt";
			_lblCnt_1.TextAlign = ContentAlignment.TopRight;
			// 
			// _lblCnt_0
			// 
			_lblCnt_0.AutoSize = true;
			_lblCnt_0.BackColor = SystemColors.Control;
			_lblCnt_0.Cursor = Cursors.Default;
			_lblCnt_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblCnt_0.ForeColor = SystemColors.ControlText;
			lblCnt.SetIndex(_lblCnt_0, 0);
			_lblCnt_0.Location = new Point(147, 101);
			_lblCnt_0.Name = "_lblCnt_0";
			_lblCnt_0.RightToLeft = RightToLeft.No;
			_lblCnt_0.Size = new Size(33, 14);
			_lblCnt_0.TabIndex = 26;
			_lblCnt_0.Text = "lblCnt";
			_lblCnt_0.TextAlign = ContentAlignment.TopRight;
			// 
			// Label2
			// 
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(19, 460);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(73, 13);
			Label2.TabIndex = 20;
			Label2.Text = "System Name";
			// 
			// _Label1_6
			// 
			_Label1_6.AutoSize = true;
			_Label1_6.BackColor = SystemColors.Control;
			_Label1_6.Cursor = Cursors.Default;
			_Label1_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_6.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_6, 6);
			_Label1_6.Location = new Point(395, 157);
			_Label1_6.Name = "_Label1_6";
			_Label1_6.RightToLeft = RightToLeft.No;
			_Label1_6.Size = new Size(92, 14);
			_Label1_6.TabIndex = 17;
			_Label1_6.Text = "County Agencies:";
			// 
			// _Label1_5
			// 
			_Label1_5.AutoSize = true;
			_Label1_5.BackColor = SystemColors.Control;
			_Label1_5.Cursor = Cursors.Default;
			_Label1_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_5.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_5, 5);
			_Label1_5.Location = new Point(395, 101);
			_Label1_5.Name = "_Label1_5";
			_Label1_5.RightToLeft = RightToLeft.No;
			_Label1_5.Size = new Size(44, 14);
			_Label1_5.TabIndex = 14;
			_Label1_5.Text = "County:";
			// 
			// _Label1_4
			// 
			_Label1_4.AutoSize = true;
			_Label1_4.BackColor = SystemColors.Control;
			_Label1_4.Cursor = Cursors.Default;
			_Label1_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_4.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_4, 4);
			_Label1_4.Location = new Point(187, 157);
			_Label1_4.Name = "_Label1_4";
			_Label1_4.RightToLeft = RightToLeft.No;
			_Label1_4.Size = new Size(132, 14);
			_Label1_4.TabIndex = 11;
			_Label1_4.Text = "Provincial/State Agencies:";
			// 
			// _Label1_3
			// 
			_Label1_3.AutoSize = true;
			_Label1_3.BackColor = SystemColors.Control;
			_Label1_3.Cursor = Cursors.Default;
			_Label1_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_3.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_3, 3);
			_Label1_3.Location = new Point(187, 101);
			_Label1_3.Name = "_Label1_3";
			_Label1_3.RightToLeft = RightToLeft.No;
			_Label1_3.Size = new Size(80, 14);
			_Label1_3.TabIndex = 7;
			_Label1_3.Text = "Province/State:";
			// 
			// _Label1_2
			// 
			_Label1_2.BackColor = SystemColors.Control;
			_Label1_2.Cursor = Cursors.Default;
			_Label1_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_2.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_2, 2);
			_Label1_2.Location = new Point(21, 98);
			_Label1_2.Name = "_Label1_2";
			_Label1_2.RightToLeft = RightToLeft.No;
			_Label1_2.Size = new Size(45, 17);
			_Label1_2.TabIndex = 6;
			_Label1_2.Text = "Country:";
			// 
			// _Label1_1
			// 
			_Label1_1.BackColor = SystemColors.Control;
			_Label1_1.Cursor = Cursors.Default;
			_Label1_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_1.ForeColor = SystemColors.ControlText;
			_Label1_1.Location = new Point(110, 31);
			_Label1_1.Name = "_Label1_1";
			_Label1_1.RightToLeft = RightToLeft.No;
			_Label1_1.Size = new Size(59, 17);
			_Label1_1.TabIndex = 78;
			_Label1_1.Text = "Password";
			// 
			// cmdSiteChkAll
			// 
			// 
			// MenuStrip2
			// 
			MenuStrip2.Items.AddRange(new ToolStripItem[] { HistoryToolStripMenuItem });
			MenuStrip2.Location = new Point(0, 0);
			MenuStrip2.Name = "MenuStrip2";
			MenuStrip2.Size = new Size(611, 24);
			MenuStrip2.TabIndex = 13;
			MenuStrip2.Text = "MenuStrip2";
			// 
			// HistoryToolStripMenuItem
			// 
			HistoryToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { H1, H2, H3, H4, H5, ClearAllHistoryToolStripMenuItem });
			HistoryToolStripMenuItem.Name = "HistoryToolStripMenuItem";
			HistoryToolStripMenuItem.Size = new Size(57, 20);
			HistoryToolStripMenuItem.Text = "&History";
			// 
			// H1
			// 
			H1.Name = "H1";
			H1.ShortcutKeys = Keys.Alt | Keys.D1;
			H1.Size = new Size(168, 22);
			H1.Text = "H1";
			H1.Visible = false;
			// 
			// H2
			// 
			H2.Name = "H2";
			H2.ShortcutKeys = Keys.Alt | Keys.D2;
			H2.Size = new Size(168, 22);
			H2.Text = "H2";
			H2.Visible = false;
			// 
			// H3
			// 
			H3.Name = "H3";
			H3.ShortcutKeys = Keys.Alt | Keys.D3;
			H3.Size = new Size(168, 22);
			H3.Text = "H3";
			H3.Visible = false;
			// 
			// H4
			// 
			H4.Name = "H4";
			H4.ShortcutKeys = Keys.Alt | Keys.D4;
			H4.Size = new Size(168, 22);
			H4.Text = "H4";
			H4.Visible = false;
			// 
			// H5
			// 
			H5.Name = "H5";
			H5.ShortcutKeys = Keys.Alt | Keys.D5;
			H5.Size = new Size(168, 22);
			H5.Text = "H5";
			H5.Visible = false;
			// 
			// ClearAllHistoryToolStripMenuItem
			// 
			ClearAllHistoryToolStripMenuItem.Name = "ClearAllHistoryToolStripMenuItem";
			ClearAllHistoryToolStripMenuItem.Size = new Size(168, 22);
			ClearAllHistoryToolStripMenuItem.Text = "Clear All History...";
			// 
			// TabPage2
			// 
			TabPage2.Controls.Add(lblGrpSel);
			TabPage2.Controls.Add(cmdGroupChkNone);
			TabPage2.Controls.Add(cmdGroupChkAll);
			TabPage2.Controls.Add(Button1);
			TabPage2.Controls.Add(Button2);
			TabPage2.Controls.Add(CheckedListBox1);
			TabPage2.Controls.Add(lstSite);
			TabPage2.Location = new Point(4, 22);
			TabPage2.Name = "TabPage2";
			TabPage2.Padding = new Padding(3);
			TabPage2.Size = new Size(560, 228);
			TabPage2.TabIndex = 0;
			TabPage2.Text = "Sites & Groups";
			TabPage2.UseVisualStyleBackColor = true;
			// 
			// lblGrpSel
			// 
			lblGrpSel.AutoSize = true;
			lblGrpSel.Location = new Point(281, 197);
			lblGrpSel.Name = "lblGrpSel";
			lblGrpSel.Size = new Size(139, 13);
			lblGrpSel.TabIndex = 32;
			lblGrpSel.Text = "0 out of 20 groups selected.";
			// 
			// cmdGroupChkNone
			// 
			cmdGroupChkNone.Location = new Point(502, 197);
			cmdGroupChkNone.Name = "cmdGroupChkNone";
			cmdGroupChkNone.Size = new Size(50, 22);
			cmdGroupChkNone.TabIndex = 31;
			cmdGroupChkNone.Text = "&None";
			cmdGroupChkNone.UseVisualStyleBackColor = true;
			// 
			// cmdGroupChkAll
			// 
			cmdGroupChkAll.Location = new Point(447, 197);
			cmdGroupChkAll.Name = "cmdGroupChkAll";
			cmdGroupChkAll.Size = new Size(50, 22);
			cmdGroupChkAll.TabIndex = 30;
			cmdGroupChkAll.Text = "&All";
			cmdGroupChkAll.UseVisualStyleBackColor = true;
			// 
			// Button1
			// 
			Button1.Location = new Point(209, 198);
			Button1.Name = "Button1";
			Button1.Size = new Size(50, 22);
			Button1.TabIndex = 28;
			Button1.Text = "&None";
			Button1.UseVisualStyleBackColor = true;
			// 
			// Button2
			// 
			Button2.Location = new Point(153, 198);
			Button2.Name = "Button2";
			Button2.Size = new Size(50, 22);
			Button2.TabIndex = 27;
			Button2.Text = "&All";
			Button2.UseVisualStyleBackColor = true;
			// 
			// CheckedListBox1
			// 
			CheckedListBox1.BackColor = SystemColors.Window;
			CheckedListBox1.Cursor = Cursors.Default;
			CheckedListBox1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckedListBox1.ForeColor = SystemColors.WindowText;
			CheckedListBox1.Location = new Point(277, 7);
			CheckedListBox1.Name = "CheckedListBox1";
			CheckedListBox1.RightToLeft = RightToLeft.No;
			CheckedListBox1.Size = new Size(258, 184);
			CheckedListBox1.TabIndex = 26;
			// 
			// lstSite
			// 
			lstSite.BackColor = SystemColors.Window;
			lstSite.Cursor = Cursors.Default;
			lstSite.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lstSite.ForeColor = SystemColors.WindowText;
			lstSite.Location = new Point(3, 6);
			lstSite.Name = "lstSite";
			lstSite.RightToLeft = RightToLeft.No;
			lstSite.Size = new Size(256, 184);
			lstSite.TabIndex = 25;
			// 
			// TabPage3
			// 
			TabPage3.Controls.Add(chkCtlOnly);
			TabPage3.Controls.Add(Label3);
			TabPage3.Controls.Add(cmdFindFree);
			TabPage3.Controls.Add(cmbQKCantFind);
			TabPage3.Controls.Add(OptQK0);
			TabPage3.Controls.Add(OptQK2);
			TabPage3.Controls.Add(OptQK1);
			TabPage3.Controls.Add(chkSkipENc);
			TabPage3.Controls.Add(chkConCh);
			TabPage3.Controls.Add(CheckBox1);
			TabPage3.Controls.Add(CheckBox2);
			TabPage3.Controls.Add(CheckBox3);
			TabPage3.Controls.Add(CheckBox4);
			TabPage3.Location = new Point(4, 22);
			TabPage3.Name = "TabPage3";
			TabPage3.Padding = new Padding(3);
			TabPage3.Size = new Size(560, 228);
			TabPage3.TabIndex = 2;
			TabPage3.Text = "Options";
			TabPage3.UseVisualStyleBackColor = true;
			// 
			// chkCtlOnly
			// 
			chkCtlOnly.BackColor = Color.Transparent;
			chkCtlOnly.Cursor = Cursors.Default;
			chkCtlOnly.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkCtlOnly.ForeColor = SystemColors.ControlText;
			chkCtlOnly.Location = new Point(3, 98);
			chkCtlOnly.Name = "chkCtlOnly";
			chkCtlOnly.RightToLeft = RightToLeft.No;
			chkCtlOnly.Size = new Size(202, 17);
			chkCtlOnly.TabIndex = 48;
			chkCtlOnly.Text = "Only download control channels";
			chkCtlOnly.UseVisualStyleBackColor = true;
			// 
			// Label3
			// 
			Label3.AutoSize = true;
			Label3.Location = new Point(302, 72);
			Label3.Name = "Label3";
			Label3.Size = new Size(81, 13);
			Label3.TabIndex = 2;
			Label3.Text = "Site Quickkeys:";
			// 
			// cmdFindFree
			// 
			cmdFindFree.Location = new Point(490, 84);
			cmdFindFree.Name = "cmdFindFree";
			cmdFindFree.Size = new Size(61, 22);
			cmdFindFree.TabIndex = 47;
			cmdFindFree.Text = "F&ind Free";
			cmdFindFree.UseVisualStyleBackColor = true;
			// 
			// OptQK0
			// 
			OptQK0.AutoSize = true;
			OptQK0.Location = new Point(305, 93);
			OptQK0.Name = "OptQK0";
			OptQK0.Size = new Size(136, 17);
			OptQK0.TabIndex = 45;
			OptQK0.TabStop = true;
			OptQK0.Text = "&Do not assign a site QK";
			OptQK0.UseVisualStyleBackColor = true;
			// 
			// OptQK2
			// 
			OptQK2.AutoSize = true;
			OptQK2.Location = new Point(305, 139);
			OptQK2.Name = "OptQK2";
			OptQK2.Size = new Size(214, 17);
			OptQK2.TabIndex = 44;
			OptQK2.TabStop = true;
			OptQK2.Text = "A&utomatically assign each site a free QK";
			OptQK2.UseVisualStyleBackColor = true;
			// 
			// OptQK1
			// 
			OptQK1.AutoSize = true;
			OptQK1.Location = new Point(305, 116);
			OptQK1.Name = "OptQK1";
			OptQK1.Size = new Size(185, 17);
			OptQK1.TabIndex = 43;
			OptQK1.TabStop = true;
			OptQK1.Text = "Assign &each site the following QK:";
			OptQK1.UseVisualStyleBackColor = true;
			// 
			// chkSkipENc
			// 
			chkSkipENc.AutoSize = true;
			chkSkipENc.Location = new Point(3, 144);
			chkSkipENc.Name = "chkSkipENc";
			chkSkipENc.Size = new Size(195, 17);
			chkSkipENc.TabIndex = 42;
			chkSkipENc.Text = "Skip channels marked as &encrypted";
			chkSkipENc.UseVisualStyleBackColor = true;
			// 
			// chkConCh
			// 
			chkConCh.AutoSize = true;
			chkConCh.Location = new Point(3, 75);
			chkConCh.Name = "chkConCh";
			chkConCh.Size = new Size(229, 17);
			chkConCh.TabIndex = 41;
			chkConCh.Text = "Enable control-chanel only mode by default";
			chkConCh.UseVisualStyleBackColor = true;
			// 
			// CheckBox1
			// 
			CheckBox1.BackColor = Color.Transparent;
			CheckBox1.Cursor = Cursors.Default;
			CheckBox1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckBox1.ForeColor = SystemColors.ControlText;
			CheckBox1.Location = new Point(3, 121);
			CheckBox1.Name = "CheckBox1";
			CheckBox1.RightToLeft = RightToLeft.No;
			CheckBox1.Size = new Size(176, 17);
			CheckBox1.TabIndex = 40;
			CheckBox1.Text = "Skip channels marked as &digital";
			CheckBox1.UseVisualStyleBackColor = true;
			// 
			// CheckBox2
			// 
			CheckBox2.BackColor = Color.Transparent;
			CheckBox2.Cursor = Cursors.Default;
			CheckBox2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckBox2.ForeColor = SystemColors.ControlText;
			CheckBox2.Location = new Point(3, 52);
			CheckBox2.Name = "CheckBox2";
			CheckBox2.RightToLeft = RightToLeft.No;
			CheckBox2.Size = new Size(380, 17);
			CheckBox2.TabIndex = 39;
			CheckBox2.Text = "Store any channel name longer than 16 characters in the comment field";
			CheckBox2.UseVisualStyleBackColor = true;
			// 
			// CheckBox3
			// 
			CheckBox3.BackColor = Color.Transparent;
			CheckBox3.Checked = true;
			CheckBox3.CheckState = CheckState.Checked;
			CheckBox3.Cursor = Cursors.Default;
			CheckBox3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckBox3.ForeColor = SystemColors.ControlText;
			CheckBox3.Location = new Point(3, 29);
			CheckBox3.Name = "CheckBox3";
			CheckBox3.RightToLeft = RightToLeft.No;
			CheckBox3.Size = new Size(467, 17);
			CheckBox3.TabIndex = 38;
			CheckBox3.Text = "If a channel name exceeds 16 characters, try to compress and abbreviate it automa" + "tically";
			CheckBox3.UseVisualStyleBackColor = true;
			// 
			// CheckBox4
			// 
			CheckBox4.BackColor = Color.Transparent;
			CheckBox4.Checked = true;
			CheckBox4.CheckState = CheckState.Checked;
			CheckBox4.Cursor = Cursors.Default;
			CheckBox4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckBox4.ForeColor = SystemColors.ControlText;
			CheckBox4.Location = new Point(3, 6);
			CheckBox4.Name = "CheckBox4";
			CheckBox4.RightToLeft = RightToLeft.No;
			CheckBox4.Size = new Size(530, 17);
			CheckBox4.TabIndex = 37;
			CheckBox4.Text = "If a display field is available (e.g. 2OPS44), use it in the channel name rather " + "than the channel description";
			CheckBox4.UseVisualStyleBackColor = true;
			// 
			// TabPage4
			// 
			TabPage4.Controls.Add(Label4);
			TabPage4.Location = new Point(4, 22);
			TabPage4.Name = "TabPage4";
			TabPage4.Size = new Size(560, 228);
			TabPage4.TabIndex = 4;
			TabPage4.Text = "My Skip Tags";
			TabPage4.UseVisualStyleBackColor = true;
			// 
			// TabPage5
			// 
			TabPage5.Controls.Add(TextBox1);
			TabPage5.Location = new Point(4, 22);
			TabPage5.Name = "TabPage5";
			TabPage5.Size = new Size(560, 228);
			TabPage5.TabIndex = 3;
			TabPage5.Text = "Log";
			TabPage5.UseVisualStyleBackColor = true;
			// 
			// TextBox1
			// 
			TextBox1.Location = new Point(3, 5);
			TextBox1.Multiline = true;
			TextBox1.Name = "TextBox1";
			TextBox1.ReadOnly = true;
			TextBox1.ScrollBars = ScrollBars.Both;
			TextBox1.Size = new Size(554, 223);
			TextBox1.TabIndex = 1;
			// 
			// TabPage6
			// 
			TabPage6.Controls.Add(Label5);
			TabPage6.Controls.Add(Button3);
			TabPage6.Controls.Add(Button4);
			TabPage6.Controls.Add(Button5);
			TabPage6.Controls.Add(Button6);
			TabPage6.Controls.Add(CheckedListBox2);
			TabPage6.Controls.Add(CheckedListBox3);
			TabPage6.Location = new Point(4, 22);
			TabPage6.Name = "TabPage6";
			TabPage6.Padding = new Padding(3);
			TabPage6.Size = new Size(560, 228);
			TabPage6.TabIndex = 0;
			TabPage6.Text = "Sites & Groups";
			TabPage6.UseVisualStyleBackColor = true;
			// 
			// Label5
			// 
			Label5.AutoSize = true;
			Label5.Location = new Point(281, 197);
			Label5.Name = "Label5";
			Label5.Size = new Size(139, 13);
			Label5.TabIndex = 32;
			Label5.Text = "0 out of 20 groups selected.";
			// 
			// Button3
			// 
			Button3.Location = new Point(502, 197);
			Button3.Name = "Button3";
			Button3.Size = new Size(50, 22);
			Button3.TabIndex = 31;
			Button3.Text = "&None";
			Button3.UseVisualStyleBackColor = true;
			// 
			// Button4
			// 
			Button4.Location = new Point(447, 197);
			Button4.Name = "Button4";
			Button4.Size = new Size(50, 22);
			Button4.TabIndex = 30;
			Button4.Text = "&All";
			Button4.UseVisualStyleBackColor = true;
			// 
			// Button5
			// 
			Button5.Location = new Point(209, 198);
			Button5.Name = "Button5";
			Button5.Size = new Size(50, 22);
			Button5.TabIndex = 28;
			Button5.Text = "&None";
			Button5.UseVisualStyleBackColor = true;
			// 
			// Button6
			// 
			Button6.Location = new Point(153, 198);
			Button6.Name = "Button6";
			Button6.Size = new Size(50, 22);
			Button6.TabIndex = 27;
			Button6.Text = "&All";
			Button6.UseVisualStyleBackColor = true;
			// 
			// CheckedListBox2
			// 
			CheckedListBox2.BackColor = SystemColors.Window;
			CheckedListBox2.Cursor = Cursors.Default;
			CheckedListBox2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckedListBox2.ForeColor = SystemColors.WindowText;
			CheckedListBox2.Location = new Point(277, 7);
			CheckedListBox2.Name = "CheckedListBox2";
			CheckedListBox2.RightToLeft = RightToLeft.No;
			CheckedListBox2.Size = new Size(258, 184);
			CheckedListBox2.TabIndex = 26;
			// 
			// CheckedListBox3
			// 
			CheckedListBox3.BackColor = SystemColors.Window;
			CheckedListBox3.Cursor = Cursors.Default;
			CheckedListBox3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckedListBox3.ForeColor = SystemColors.WindowText;
			CheckedListBox3.Location = new Point(3, 6);
			CheckedListBox3.Name = "CheckedListBox3";
			CheckedListBox3.RightToLeft = RightToLeft.No;
			CheckedListBox3.Size = new Size(256, 184);
			CheckedListBox3.TabIndex = 25;
			// 
			// TabPage7
			// 
			TabPage7.Controls.Add(CheckBox5);
			TabPage7.Controls.Add(Label6);
			TabPage7.Controls.Add(Button7);
			TabPage7.Controls.Add(ComboBox1);
			TabPage7.Controls.Add(RadioButton1);
			TabPage7.Controls.Add(RadioButton2);
			TabPage7.Controls.Add(RadioButton3);
			TabPage7.Controls.Add(CheckBox6);
			TabPage7.Controls.Add(CheckBox7);
			TabPage7.Controls.Add(CheckBox8);
			TabPage7.Controls.Add(CheckBox9);
			TabPage7.Controls.Add(CheckBox10);
			TabPage7.Controls.Add(CheckBox11);
			TabPage7.Location = new Point(4, 22);
			TabPage7.Name = "TabPage7";
			TabPage7.Padding = new Padding(3);
			TabPage7.Size = new Size(560, 228);
			TabPage7.TabIndex = 2;
			TabPage7.Text = "Options";
			TabPage7.UseVisualStyleBackColor = true;
			// 
			// CheckBox5
			// 
			CheckBox5.BackColor = Color.Transparent;
			CheckBox5.Cursor = Cursors.Default;
			CheckBox5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckBox5.ForeColor = SystemColors.ControlText;
			CheckBox5.Location = new Point(3, 98);
			CheckBox5.Name = "CheckBox5";
			CheckBox5.RightToLeft = RightToLeft.No;
			CheckBox5.Size = new Size(202, 17);
			CheckBox5.TabIndex = 48;
			CheckBox5.Text = "Only download control channels";
			CheckBox5.UseVisualStyleBackColor = true;
			// 
			// Label6
			// 
			Label6.AutoSize = true;
			Label6.Location = new Point(302, 72);
			Label6.Name = "Label6";
			Label6.Size = new Size(81, 13);
			Label6.TabIndex = 2;
			Label6.Text = "Site Quickkeys:";
			// 
			// Button7
			// 
			Button7.Location = new Point(490, 84);
			Button7.Name = "Button7";
			Button7.Size = new Size(61, 22);
			Button7.TabIndex = 47;
			Button7.Text = "F&ind Free";
			Button7.UseVisualStyleBackColor = true;
			// 
			// ComboBox1
			// 
			ComboBox1.FormattingEnabled = true;
			ComboBox1.Location = new Point(496, 112);
			ComboBox1.Name = "ComboBox1";
			ComboBox1.Size = new Size(55, 21);
			ComboBox1.TabIndex = 46;
			// 
			// RadioButton1
			// 
			RadioButton1.AutoSize = true;
			RadioButton1.Location = new Point(305, 93);
			RadioButton1.Name = "RadioButton1";
			RadioButton1.Size = new Size(136, 17);
			RadioButton1.TabIndex = 45;
			RadioButton1.TabStop = true;
			RadioButton1.Text = "&Do not assign a site QK";
			RadioButton1.UseVisualStyleBackColor = true;
			// 
			// RadioButton2
			// 
			RadioButton2.AutoSize = true;
			RadioButton2.Location = new Point(305, 139);
			RadioButton2.Name = "RadioButton2";
			RadioButton2.Size = new Size(214, 17);
			RadioButton2.TabIndex = 44;
			RadioButton2.TabStop = true;
			RadioButton2.Text = "A&utomatically assign each site a free QK";
			RadioButton2.UseVisualStyleBackColor = true;
			// 
			// RadioButton3
			// 
			RadioButton3.AutoSize = true;
			RadioButton3.Location = new Point(305, 116);
			RadioButton3.Name = "RadioButton3";
			RadioButton3.Size = new Size(185, 17);
			RadioButton3.TabIndex = 43;
			RadioButton3.TabStop = true;
			RadioButton3.Text = "Assign &each site the following QK:";
			RadioButton3.UseVisualStyleBackColor = true;
			// 
			// CheckBox6
			// 
			CheckBox6.AutoSize = true;
			CheckBox6.Location = new Point(3, 144);
			CheckBox6.Name = "CheckBox6";
			CheckBox6.Size = new Size(195, 17);
			CheckBox6.TabIndex = 42;
			CheckBox6.Text = "Skip channels marked as &encrypted";
			CheckBox6.UseVisualStyleBackColor = true;
			// 
			// CheckBox7
			// 
			CheckBox7.AutoSize = true;
			CheckBox7.Location = new Point(3, 75);
			CheckBox7.Name = "CheckBox7";
			CheckBox7.Size = new Size(229, 17);
			CheckBox7.TabIndex = 41;
			CheckBox7.Text = "Enable control-chanel only mode by default";
			CheckBox7.UseVisualStyleBackColor = true;
			// 
			// CheckBox8
			// 
			CheckBox8.BackColor = Color.Transparent;
			CheckBox8.Cursor = Cursors.Default;
			CheckBox8.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckBox8.ForeColor = SystemColors.ControlText;
			CheckBox8.Location = new Point(3, 121);
			CheckBox8.Name = "CheckBox8";
			CheckBox8.RightToLeft = RightToLeft.No;
			CheckBox8.Size = new Size(176, 17);
			CheckBox8.TabIndex = 40;
			CheckBox8.Text = "Skip channels marked as &digital";
			CheckBox8.UseVisualStyleBackColor = true;
			// 
			// CheckBox9
			// 
			CheckBox9.BackColor = Color.Transparent;
			CheckBox9.Cursor = Cursors.Default;
			CheckBox9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckBox9.ForeColor = SystemColors.ControlText;
			CheckBox9.Location = new Point(3, 52);
			CheckBox9.Name = "CheckBox9";
			CheckBox9.RightToLeft = RightToLeft.No;
			CheckBox9.Size = new Size(380, 17);
			CheckBox9.TabIndex = 39;
			CheckBox9.Text = "Store any channel name longer than 16 characters in the comment field";
			CheckBox9.UseVisualStyleBackColor = true;
			// 
			// CheckBox10
			// 
			CheckBox10.BackColor = Color.Transparent;
			CheckBox10.Checked = true;
			CheckBox10.CheckState = CheckState.Checked;
			CheckBox10.Cursor = Cursors.Default;
			CheckBox10.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckBox10.ForeColor = SystemColors.ControlText;
			CheckBox10.Location = new Point(3, 29);
			CheckBox10.Name = "CheckBox10";
			CheckBox10.RightToLeft = RightToLeft.No;
			CheckBox10.Size = new Size(467, 17);
			CheckBox10.TabIndex = 38;
			CheckBox10.Text = "If a channel name exceeds 16 characters, try to compress and abbreviate it automa" + "tically";
			CheckBox10.UseVisualStyleBackColor = true;
			// 
			// CheckBox11
			// 
			CheckBox11.BackColor = Color.Transparent;
			CheckBox11.Checked = true;
			CheckBox11.CheckState = CheckState.Checked;
			CheckBox11.Cursor = Cursors.Default;
			CheckBox11.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			CheckBox11.ForeColor = SystemColors.ControlText;
			CheckBox11.Location = new Point(3, 6);
			CheckBox11.Name = "CheckBox11";
			CheckBox11.RightToLeft = RightToLeft.No;
			CheckBox11.Size = new Size(530, 17);
			CheckBox11.TabIndex = 37;
			CheckBox11.Text = "If a display field is available (e.g. 2OPS44), use it in the channel name rather " + "than the channel description";
			CheckBox11.UseVisualStyleBackColor = true;
			// 
			// TabPage8
			// 
			TabPage8.Controls.Add(CheckedListBox4);
			TabPage8.Controls.Add(Label7);
			TabPage8.Location = new Point(4, 22);
			TabPage8.Name = "TabPage8";
			TabPage8.Size = new Size(560, 228);
			TabPage8.TabIndex = 4;
			TabPage8.Text = "My Skip Tags";
			TabPage8.UseVisualStyleBackColor = true;
			// 
			// CheckedListBox4
			// 
			CheckedListBox4.FormattingEnabled = true;
			CheckedListBox4.Location = new Point(6, 50);
			CheckedListBox4.MultiColumn = true;
			CheckedListBox4.Name = "CheckedListBox4";
			CheckedListBox4.Size = new Size(546, 154);
			CheckedListBox4.TabIndex = 2;
			// 
			// TabPage9
			// 
			TabPage9.Controls.Add(TextBox2);
			TabPage9.Location = new Point(4, 22);
			TabPage9.Name = "TabPage9";
			TabPage9.Size = new Size(560, 228);
			TabPage9.TabIndex = 3;
			TabPage9.Text = "Log";
			TabPage9.UseVisualStyleBackColor = true;
			// 
			// TextBox2
			// 
			TextBox2.Location = new Point(3, 5);
			TextBox2.Multiline = true;
			TextBox2.Name = "TextBox2";
			TextBox2.ReadOnly = true;
			TextBox2.ScrollBars = ScrollBars.Both;
			TextBox2.Size = new Size(554, 223);
			TextBox2.TabIndex = 1;
			// 
			// frmRRCon
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(611, 530);
			Controls.Add(cmdViewBrowse);
			Controls.Add(cmdImport);
			Controls.Add(StatusBar);
			Controls.Add(txtSysName);
			Controls.Add(PictureBox1);
			Controls.Add(Label2);
			Controls.Add(MenuStrip2);
			Controls.Add(tabImport);
			Controls.Add(cmdSaveHome);
			Controls.Add(cmdJumpHome);
			Controls.Add(chkSavepw);
			Controls.Add(_Label1_0);
			Controls.Add(cmdAmerica);
			Controls.Add(_Label1_1);
			Controls.Add(cmdCanada);
			Controls.Add(_Label1_2);
			Controls.Add(_Label1_3);
			Controls.Add(cmdSignUp);
			Controls.Add(_Label1_4);
			Controls.Add(_Label1_5);
			Controls.Add(_Label1_6);
			Controls.Add(_lblCnt_0);
			Controls.Add(cmbCntAgency);
			Controls.Add(_lblCnt_1);
			Controls.Add(cmbCounty);
			Controls.Add(_lblCnt_2);
			Controls.Add(cmbProvAgency);
			Controls.Add(_lblCnt_3);
			Controls.Add(cmbProvince);
			Controls.Add(_lblCnt_4);
			Controls.Add(cmdConnect);
			Controls.Add(txtUserName);
			Controls.Add(cmbCountry);
			Controls.Add(txtpassword);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 22);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmRRCon";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "RadioReference Import - Conventional System";
			StatusBar.ResumeLayout(false);
			StatusBar.PerformLayout();
			((System.ComponentModel.ISupportInitialize)PictureBox1).EndInit();
			tabImport.ResumeLayout(false);
			_tabImport_TabPage0.ResumeLayout(false);
			TabPage10.ResumeLayout(false);
			_tabImport_TabPage2.ResumeLayout(false);
			_tabImport_TabPage2.PerformLayout();
			TabPage1.ResumeLayout(false);
			TabPage1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)Label1).EndInit();
			((System.ComponentModel.ISupportInitialize)cmdSiteChkAll).EndInit();
			((System.ComponentModel.ISupportInitialize)lblCnt).EndInit();
			MenuStrip2.ResumeLayout(false);
			MenuStrip2.PerformLayout();
			TabPage2.ResumeLayout(false);
			TabPage2.PerformLayout();
			TabPage3.ResumeLayout(false);
			TabPage3.PerformLayout();
			TabPage4.ResumeLayout(false);
			TabPage5.ResumeLayout(false);
			TabPage5.PerformLayout();
			TabPage6.ResumeLayout(false);
			TabPage6.PerformLayout();
			TabPage7.ResumeLayout(false);
			TabPage7.PerformLayout();
			TabPage8.ResumeLayout(false);
			TabPage9.ResumeLayout(false);
			TabPage9.PerformLayout();
			Load += new EventHandler(frmRRCon_Load);
			ResumeLayout(false);
			PerformLayout();

		}
		internal PictureBox PictureBox1;
		public Label _Label1_1;
		internal Button cmdChkNone;
		internal Button cmdChkAll;
		internal MenuStrip MenuStrip2;
		internal ToolStripMenuItem HistoryToolStripMenuItem;
		internal ToolStripMenuItem H1;
		internal ToolStripMenuItem H2;
		internal ToolStripMenuItem H3;
		internal ToolStripMenuItem H4;
		internal ToolStripMenuItem H5;
		internal ToolStripMenuItem ClearAllHistoryToolStripMenuItem;
		internal TabPage TabPage1;
		internal TextBox txtLog;
		internal TabPage TabPage10;
		internal TabPage TabPage2;
		internal Label lblGrpSel;
		internal Button cmdGroupChkNone;
		internal Button cmdGroupChkAll;
		internal Button Button1;
		internal Button Button2;
		public CheckedListBox CheckedListBox1;
		public CheckedListBox lstSite;
		internal TabPage TabPage3;
		public CheckBox chkCtlOnly;
		internal Label Label3;
		internal Button cmdFindFree;
		internal RadioButton OptQK0;
		internal RadioButton OptQK2;
		internal RadioButton OptQK1;
		internal CheckBox chkSkipENc;
		internal CheckBox chkConCh;
		public CheckBox CheckBox1;
		public CheckBox CheckBox2;
		public CheckBox CheckBox3;
		public CheckBox CheckBox4;
		internal TabPage TabPage4;
		internal TabPage TabPage5;
		internal TextBox TextBox1;
		internal TabPage TabPage6;
		internal Label Label5;
		internal Button Button3;
		internal Button Button4;
		internal Button Button5;
		internal Button Button6;
		public CheckedListBox CheckedListBox2;
		public CheckedListBox CheckedListBox3;
		internal TabPage TabPage7;
		public CheckBox CheckBox5;
		internal Label Label6;
		internal Button Button7;
		internal ComboBox ComboBox1;
		internal RadioButton RadioButton1;
		internal RadioButton RadioButton2;
		internal RadioButton RadioButton3;
		internal CheckBox CheckBox6;
		internal CheckBox CheckBox7;
		public CheckBox CheckBox8;
		public CheckBox CheckBox9;
		public CheckBox CheckBox10;
		public CheckBox CheckBox11;
		internal TabPage TabPage8;
		internal CheckedListBox CheckedListBox4;
		internal TabPage TabPage9;
		internal TextBox TextBox2;
		internal CheckedListBox lstTag;
		internal ComboBox cmbNumMisc;
		public CheckBox chkMiscGroup;
		internal ComboBox cmbQK;
		internal RadioButton radManQK;
		internal RadioButton radAutoQK;
		public Button cmdFindQK;
		public CheckBox chkSkipMode;
		public CheckBox chkGPSDefault;
		#endregion
	}
}