using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmRRTrn : Form
	{

		// Form overrides dispose to clean up the component list.
		[DebuggerNonUserCode()]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && components is not null)
				{
					components.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Required by the Windows Form Designer
		private System.ComponentModel.IContainer components;

		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.  
		// Do not modify it using the code editor.
		// <System.Diagnostics.DebuggerStepThrough()> _
		private void InitializeComponent()
		{
			Label _Label1_0;
			Label Label3;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRRTrn));
			GroupBox1 = new GroupBox();
			lblCaution = new Label();
			PictureBox1 = new PictureBox();
			lblLastUpdate = new Label();
			TabControl1 = new TabControl();
			TabPage1 = new TabPage();
			lblSiteSel = new Label();
			lblGrpSel = new Label();
			cmdGroupChkNone = new Button();
			cmdGroupChkNone.Click += new EventHandler(cmdGroupChkNone_Click);
			cmdGroupChkAll = new Button();
			cmdGroupChkAll.Click += new EventHandler(Button2_Click);
			cmdChkNone = new Button();
			cmdChkNone.Click += new EventHandler(cmdChkNone_Click);
			cmdSiteCHkAll = new Button();
			cmdSiteCHkAll.Click += new EventHandler(cmdSiteCHkAll_Click_2);
			lstGroup = new CheckedListBox();
			lstGroup.SelectedIndexChanged += new EventHandler(lstGroup_SelectedIndexChanged1);
			lstSite = new CheckedListBox();
			lstSite.MouseMove += new MouseEventHandler(lstSite_MouseMove);
			lstSite.SelectedIndexChanged += new EventHandler(lstSite_SelectedIndexChanged);
			lstSite.TextChanged += new EventHandler(lstSite_TextChanged);
			TabPage3 = new TabPage();
			chkGPSDefault = new CheckBox();
			chkCtlOnly = new CheckBox();
			Label1 = new Label();
			cmdFindFree = new Button();
			cmdFindFree.Click += new EventHandler(cmdFindFree_Click);
			cmbQK = new ComboBox();
			cmbQK.GotFocus += new EventHandler(cmbQK_GotFocus);
			OptQK0 = new RadioButton();
			OptQK2 = new RadioButton();
			OptQK1 = new RadioButton();
			chkSkipENc = new CheckBox();
			chkConCh = new CheckBox();
			chkSkipDig = new CheckBox();
			chkDescComm = new CheckBox();
			chkCompress = new CheckBox();
			chkDisp = new CheckBox();
			TabPage4 = new TabPage();
			lstTag = new CheckedListBox();
			lstTag.KeyUp += new KeyEventHandler(lstTag_KeyUp);
			lstTag.MouseUp += new MouseEventHandler(lstTag_MouseUp);
			lstTag.SelectedValueChanged += new EventHandler(lstTag_SelectedValueChanged);
			TabPage2 = new TabPage();
			txtLog = new TextBox();
			cmdViewBrowse = new Button();
			cmdViewBrowse.Click += new EventHandler(cmdViewBrowse_Click);
			cmdImport = new Button();
			cmdImport.Click += new EventHandler(cmdImport_Click);
			txtSysName = new TextBox();
			Label2 = new Label();
			cmdSaveHome = new Button();
			cmdSaveHome.Click += new EventHandler(cmdSaveHome_Click);
			cmdJumpHome = new Button();
			cmdJumpHome.Click += new EventHandler(cmdJumpHome_Click);
			cmdAmerica = new Button();
			cmdAmerica.Click += new EventHandler(cmdAmerica_Click1);
			cmdCanada = new Button();
			cmdCanada.Click += new EventHandler(cmdCanada_Click);
			cmdSignUp = new Button();
			cmdSignUp.Click += new EventHandler(cmdSignUp_Click);
			cmbCounty = new ComboBox();
			cmbCounty.SelectedIndexChanged += new EventHandler(cmbCounty_SelectedIndexChanged);
			cmbTrnSys = new ComboBox();
			cmbTrnSys.SelectedIndexChanged += new EventHandler(cmbTrnSys_SelectedIndexChanged);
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
			lblNumSys = new Label();
			_lblCnt_2 = new Label();
			_lblCnt_1 = new Label();
			_lblCnt_0 = new Label();
			_Label1_5 = new Label();
			_Label1_4 = new Label();
			_Label1_3 = new Label();
			_Label1_2 = new Label();
			_Label1_1 = new Label();
			StatusStrip1 = new StatusStrip();
			ToolStripStatusLabel1 = new ToolStripStatusLabel();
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
			_Label1_0 = new Label();
			Label3 = new Label();
			GroupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)PictureBox1).BeginInit();
			TabControl1.SuspendLayout();
			TabPage1.SuspendLayout();
			TabPage3.SuspendLayout();
			TabPage4.SuspendLayout();
			TabPage2.SuspendLayout();
			StatusStrip1.SuspendLayout();
			MenuStrip2.SuspendLayout();
			SuspendLayout();
			// 
			// _Label1_0
			// 
			_Label1_0.BackColor = SystemColors.Control;
			_Label1_0.Cursor = Cursors.Default;
			_Label1_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_0.ForeColor = SystemColors.ControlText;
			_Label1_0.Location = new Point(18, 10);
			_Label1_0.Name = "_Label1_0";
			_Label1_0.RightToLeft = RightToLeft.No;
			_Label1_0.Size = new Size(35, 17);
			_Label1_0.TabIndex = 41;
			_Label1_0.Text = "Login";
			// 
			// Label3
			// 
			Label3.Location = new Point(3, 9);
			Label3.Name = "Label3";
			Label3.Size = new Size(516, 38);
			Label3.TabIndex = 0;
			Label3.Text = "You can use this feature to fine tune which channels you want downloaded. Putting" + " a checkmark next to a tag will cause channels with that tag to not be downloade" + "d. ";

			// 
			// GroupBox1
			// 
			GroupBox1.AutoSize = true;
			GroupBox1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
			GroupBox1.Controls.Add(lblCaution);
			GroupBox1.Controls.Add(PictureBox1);
			GroupBox1.Controls.Add(lblLastUpdate);
			GroupBox1.Controls.Add(TabControl1);
			GroupBox1.Controls.Add(cmdViewBrowse);
			GroupBox1.Controls.Add(cmdImport);
			GroupBox1.Controls.Add(txtSysName);
			GroupBox1.Controls.Add(Label2);
			GroupBox1.Controls.Add(cmdSaveHome);
			GroupBox1.Controls.Add(cmdJumpHome);
			GroupBox1.Controls.Add(cmdAmerica);
			GroupBox1.Controls.Add(cmdCanada);
			GroupBox1.Controls.Add(cmdSignUp);
			GroupBox1.Controls.Add(cmbCounty);
			GroupBox1.Controls.Add(cmbTrnSys);
			GroupBox1.Controls.Add(cmbProvince);
			GroupBox1.Controls.Add(cmdConnect);
			GroupBox1.Controls.Add(cmbCountry);
			GroupBox1.Controls.Add(chkSavepw);
			GroupBox1.Controls.Add(txtpassword);
			GroupBox1.Controls.Add(txtUserName);
			GroupBox1.Controls.Add(lblNumSys);
			GroupBox1.Controls.Add(_lblCnt_2);
			GroupBox1.Controls.Add(_lblCnt_1);
			GroupBox1.Controls.Add(_lblCnt_0);
			GroupBox1.Controls.Add(_Label1_5);
			GroupBox1.Controls.Add(_Label1_4);
			GroupBox1.Controls.Add(_Label1_3);
			GroupBox1.Controls.Add(_Label1_2);
			GroupBox1.Controls.Add(_Label1_1);
			GroupBox1.Controls.Add(_Label1_0);
			GroupBox1.ForeColor = SystemColors.ControlText;
			GroupBox1.Location = new Point(4, 20);
			GroupBox1.Name = "GroupBox1";
			GroupBox1.Size = new Size(600, 511);
			GroupBox1.TabIndex = 0;
			GroupBox1.TabStop = false;
			// 
			// lblCaution
			// 
			lblCaution.AutoSize = true;
			lblCaution.BackColor = SystemColors.Control;
			lblCaution.Cursor = Cursors.Default;
			lblCaution.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			lblCaution.ForeColor = Color.Red;
			lblCaution.Location = new Point(298, 446);
			lblCaution.Name = "lblCaution";
			lblCaution.RightToLeft = RightToLeft.No;
			lblCaution.Size = new Size(280, 14);
			lblCaution.TabIndex = 81;
			lblCaution.Text = "CAUTION: Selected system may not be scannable.";
			lblCaution.Visible = false;
			// 
			// PictureBox1
			// 
			PictureBox1.BorderStyle = BorderStyle.FixedSingle;
			PictureBox1.Image = (Image)resources.GetObject("PictureBox1.Image");
			PictureBox1.Location = new Point(342, 9);
			PictureBox1.Name = "PictureBox1";
			PictureBox1.Size = new Size(244, 61);
			PictureBox1.TabIndex = 75;
			PictureBox1.TabStop = false;
			// 
			// lblLastUpdate
			// 
			lblLastUpdate.AutoSize = true;
			lblLastUpdate.Location = new Point(180, 177);
			lblLastUpdate.Name = "lblLastUpdate";
			lblLastUpdate.Size = new Size(74, 13);
			lblLastUpdate.TabIndex = 74;
			lblLastUpdate.Text = "Last Updated:";
			lblLastUpdate.Visible = false;
			// 
			// TabControl1
			// 
			TabControl1.Controls.Add(TabPage1);
			TabControl1.Controls.Add(TabPage3);
			TabControl1.Controls.Add(TabPage4);
			TabControl1.Controls.Add(TabPage2);
			TabControl1.Location = new Point(11, 191);
			TabControl1.Name = "TabControl1";
			TabControl1.SelectedIndex = 0;
			TabControl1.Size = new Size(568, 254);
			TabControl1.TabIndex = 73;
			// 
			// TabPage1
			// 
			TabPage1.Controls.Add(lblSiteSel);
			TabPage1.Controls.Add(lblGrpSel);
			TabPage1.Controls.Add(cmdGroupChkNone);
			TabPage1.Controls.Add(cmdGroupChkAll);
			TabPage1.Controls.Add(cmdChkNone);
			TabPage1.Controls.Add(cmdSiteCHkAll);
			TabPage1.Controls.Add(lstGroup);
			TabPage1.Controls.Add(lstSite);
			TabPage1.Location = new Point(4, 22);
			TabPage1.Name = "TabPage1";
			TabPage1.Padding = new Padding(3);
			TabPage1.Size = new Size(560, 228);
			TabPage1.TabIndex = 0;
			TabPage1.Text = "Sites & Groups";
			TabPage1.UseVisualStyleBackColor = true;
			// 
			// lblSiteSel
			// 
			lblSiteSel.AutoSize = true;
			lblSiteSel.Location = new Point(3, 197);
			lblSiteSel.Name = "lblSiteSel";
			lblSiteSel.Size = new Size(59, 13);
			lblSiteSel.TabIndex = 33;
			lblSiteSel.Text = "0 selected.";
			// 
			// lblGrpSel
			// 
			lblGrpSel.AutoSize = true;
			lblGrpSel.Location = new Point(274, 198);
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
			// cmdChkNone
			// 
			cmdChkNone.Location = new Point(209, 198);
			cmdChkNone.Name = "cmdChkNone";
			cmdChkNone.Size = new Size(50, 22);
			cmdChkNone.TabIndex = 28;
			cmdChkNone.Text = "&None";
			cmdChkNone.UseVisualStyleBackColor = true;
			// 
			// cmdSiteCHkAll
			// 
			cmdSiteCHkAll.Location = new Point(153, 198);
			cmdSiteCHkAll.Name = "cmdSiteCHkAll";
			cmdSiteCHkAll.Size = new Size(50, 22);
			cmdSiteCHkAll.TabIndex = 27;
			cmdSiteCHkAll.Text = "&All";
			cmdSiteCHkAll.UseVisualStyleBackColor = true;
			// 
			// lstGroup
			// 
			lstGroup.BackColor = SystemColors.Window;
			lstGroup.CheckOnClick = true;
			lstGroup.Cursor = Cursors.Default;
			lstGroup.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lstGroup.ForeColor = SystemColors.WindowText;
			lstGroup.Location = new Point(277, 7);
			lstGroup.Name = "lstGroup";
			lstGroup.RightToLeft = RightToLeft.No;
			lstGroup.Size = new Size(258, 184);
			lstGroup.TabIndex = 26;
			// 
			// lstSite
			// 
			lstSite.BackColor = SystemColors.Window;
			lstSite.CheckOnClick = true;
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
			TabPage3.Controls.Add(chkGPSDefault);
			TabPage3.Controls.Add(chkCtlOnly);
			TabPage3.Controls.Add(Label1);
			TabPage3.Controls.Add(cmdFindFree);
			TabPage3.Controls.Add(cmbQK);
			TabPage3.Controls.Add(OptQK0);
			TabPage3.Controls.Add(OptQK2);
			TabPage3.Controls.Add(OptQK1);
			TabPage3.Controls.Add(chkSkipENc);
			TabPage3.Controls.Add(chkConCh);
			TabPage3.Controls.Add(chkSkipDig);
			TabPage3.Controls.Add(chkDescComm);
			TabPage3.Controls.Add(chkCompress);
			TabPage3.Controls.Add(chkDisp);
			TabPage3.Location = new Point(4, 22);
			TabPage3.Name = "TabPage3";
			TabPage3.Padding = new Padding(3);
			TabPage3.Size = new Size(560, 228);
			TabPage3.TabIndex = 2;
			TabPage3.Text = "Options";
			TabPage3.UseVisualStyleBackColor = true;
			// 
			// chkGPSDefault
			// 
			chkGPSDefault.AutoSize = true;
			chkGPSDefault.BackColor = Color.Transparent;
			chkGPSDefault.Cursor = Cursors.Default;
			chkGPSDefault.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkGPSDefault.ForeColor = SystemColors.ControlText;
			chkGPSDefault.Location = new Point(2, 166);
			chkGPSDefault.Name = "chkGPSDefault";
			chkGPSDefault.RightToLeft = RightToLeft.No;
			chkGPSDefault.Size = new Size(154, 18);
			chkGPSDefault.TabIndex = 49;
			chkGPSDefault.Text = "Enable GPS use by default";
			chkGPSDefault.UseVisualStyleBackColor = false;
			// 
			// chkCtlOnly
			// 
			chkCtlOnly.BackColor = Color.Transparent;
			chkCtlOnly.Cursor = Cursors.Default;
			chkCtlOnly.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkCtlOnly.ForeColor = SystemColors.ControlText;
			chkCtlOnly.Location = new Point(2, 98);
			chkCtlOnly.Name = "chkCtlOnly";
			chkCtlOnly.RightToLeft = RightToLeft.No;
			chkCtlOnly.Size = new Size(202, 17);
			chkCtlOnly.TabIndex = 48;
			chkCtlOnly.Text = "Only download control channels";
			chkCtlOnly.UseVisualStyleBackColor = true;
			// 
			// Label1
			// 
			Label1.AutoSize = true;
			Label1.Location = new Point(302, 72);
			Label1.Name = "Label1";
			Label1.Size = new Size(81, 13);
			Label1.TabIndex = 2;
			Label1.Text = "Site Quickkeys:";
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
			// cmbQK
			// 
			cmbQK.FormattingEnabled = true;
			cmbQK.Location = new Point(496, 112);
			cmbQK.Name = "cmbQK";
			cmbQK.Size = new Size(55, 21);
			cmbQK.TabIndex = 46;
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
			chkSkipENc.Location = new Point(2, 144);
			chkSkipENc.Name = "chkSkipENc";
			chkSkipENc.Size = new Size(195, 17);
			chkSkipENc.TabIndex = 42;
			chkSkipENc.Text = "Skip channels marked as &encrypted";
			chkSkipENc.UseVisualStyleBackColor = true;
			// 
			// chkConCh
			// 
			chkConCh.AutoSize = true;
			chkConCh.Checked = true;
			chkConCh.CheckState = CheckState.Checked;
			chkConCh.Location = new Point(2, 75);
			chkConCh.Name = "chkConCh";
			chkConCh.Size = new Size(229, 17);
			chkConCh.TabIndex = 41;
			chkConCh.Text = "Enable control-chanel only mode by default";
			chkConCh.UseVisualStyleBackColor = true;
			// 
			// chkSkipDig
			// 
			chkSkipDig.BackColor = Color.Transparent;
			chkSkipDig.Cursor = Cursors.Default;
			chkSkipDig.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSkipDig.ForeColor = SystemColors.ControlText;
			chkSkipDig.Location = new Point(2, 121);
			chkSkipDig.Name = "chkSkipDig";
			chkSkipDig.RightToLeft = RightToLeft.No;
			chkSkipDig.Size = new Size(176, 17);
			chkSkipDig.TabIndex = 40;
			chkSkipDig.Text = "Skip channels marked as &digital";
			chkSkipDig.UseVisualStyleBackColor = true;
			// 
			// chkDescComm
			// 
			chkDescComm.BackColor = Color.Transparent;
			chkDescComm.Cursor = Cursors.Default;
			chkDescComm.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkDescComm.ForeColor = SystemColors.ControlText;
			chkDescComm.Location = new Point(2, 52);
			chkDescComm.Name = "chkDescComm";
			chkDescComm.RightToLeft = RightToLeft.No;
			chkDescComm.Size = new Size(380, 17);
			chkDescComm.TabIndex = 39;
			chkDescComm.Text = "Store any channel name longer than 16 characters in the comment field";
			chkDescComm.UseVisualStyleBackColor = true;
			// 
			// chkCompress
			// 
			chkCompress.BackColor = Color.Transparent;
			chkCompress.Checked = true;
			chkCompress.CheckState = CheckState.Checked;
			chkCompress.Cursor = Cursors.Default;
			chkCompress.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkCompress.ForeColor = SystemColors.ControlText;
			chkCompress.Location = new Point(2, 29);
			chkCompress.Name = "chkCompress";
			chkCompress.RightToLeft = RightToLeft.No;
			chkCompress.Size = new Size(467, 17);
			chkCompress.TabIndex = 38;
			chkCompress.Text = "If a channel name exceeds 16 characters, try to compress and abbreviate it automa" + "tically";
			chkCompress.UseVisualStyleBackColor = true;
			// 
			// chkDisp
			// 
			chkDisp.BackColor = Color.Transparent;
			chkDisp.Checked = true;
			chkDisp.CheckState = CheckState.Checked;
			chkDisp.Cursor = Cursors.Default;
			chkDisp.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkDisp.ForeColor = SystemColors.ControlText;
			chkDisp.Location = new Point(2, 6);
			chkDisp.Name = "chkDisp";
			chkDisp.RightToLeft = RightToLeft.No;
			chkDisp.Size = new Size(530, 17);
			chkDisp.TabIndex = 37;
			chkDisp.Text = "If a display field is available (e.g. 2OPS44), use it in the channel name rather " + "than the channel description";
			chkDisp.UseVisualStyleBackColor = true;
			// 
			// TabPage4
			// 
			TabPage4.Controls.Add(lstTag);
			TabPage4.Controls.Add(Label3);
			TabPage4.Location = new Point(4, 22);
			TabPage4.Name = "TabPage4";
			TabPage4.Size = new Size(560, 228);
			TabPage4.TabIndex = 4;
			TabPage4.Text = "My Skip Tags";
			TabPage4.UseVisualStyleBackColor = true;
			// 
			// lstTag
			// 
			lstTag.FormattingEnabled = true;
			lstTag.Location = new Point(6, 50);
			lstTag.MultiColumn = true;
			lstTag.Name = "lstTag";
			lstTag.Size = new Size(546, 154);
			lstTag.TabIndex = 2;
			// 
			// TabPage2
			// 
			TabPage2.Controls.Add(txtLog);
			TabPage2.Location = new Point(4, 22);
			TabPage2.Name = "TabPage2";
			TabPage2.Size = new Size(560, 228);
			TabPage2.TabIndex = 3;
			TabPage2.Text = "Log";
			TabPage2.UseVisualStyleBackColor = true;
			// 
			// txtLog
			// 
			txtLog.Location = new Point(3, 5);
			txtLog.Multiline = true;
			txtLog.Name = "txtLog";
			txtLog.ReadOnly = true;
			txtLog.ScrollBars = ScrollBars.Both;
			txtLog.Size = new Size(554, 223);
			txtLog.TabIndex = 1;
			// 
			// cmdViewBrowse
			// 
			cmdViewBrowse.BackColor = SystemColors.Control;
			cmdViewBrowse.Cursor = Cursors.Default;
			cmdViewBrowse.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdViewBrowse.ForeColor = SystemColors.ControlText;
			cmdViewBrowse.Location = new Point(336, 466);
			cmdViewBrowse.Name = "cmdViewBrowse";
			cmdViewBrowse.RightToLeft = RightToLeft.No;
			cmdViewBrowse.Size = new Size(121, 25);
			cmdViewBrowse.TabIndex = 72;
			cmdViewBrowse.Text = "View in &Browser...";
			cmdViewBrowse.UseVisualStyleBackColor = true;
			// 
			// cmdImport
			// 
			cmdImport.BackColor = SystemColors.Control;
			cmdImport.Cursor = Cursors.Default;
			cmdImport.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdImport.ForeColor = SystemColors.ControlText;
			cmdImport.Location = new Point(472, 466);
			cmdImport.Name = "cmdImport";
			cmdImport.RightToLeft = RightToLeft.No;
			cmdImport.Size = new Size(109, 25);
			cmdImport.TabIndex = 70;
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
			txtSysName.Location = new Point(15, 472);
			txtSysName.MaxLength = 16;
			txtSysName.Name = "txtSysName";
			txtSysName.RightToLeft = RightToLeft.No;
			txtSysName.Size = new Size(157, 20);
			txtSysName.TabIndex = 68;
			txtSysName.Text = "txtSysName";
			// 
			// Label2
			// 
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(13, 454);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(73, 13);
			Label2.TabIndex = 69;
			Label2.Text = "System Name";
			// 
			// cmdSaveHome
			// 
			cmdSaveHome.BackColor = SystemColors.Control;
			cmdSaveHome.Cursor = Cursors.Default;
			cmdSaveHome.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdSaveHome.ForeColor = SystemColors.ControlText;
			cmdSaveHome.Image = (Image)resources.GetObject("cmdSaveHome.Image");
			cmdSaveHome.Location = new Point(129, 124);
			cmdSaveHome.Name = "cmdSaveHome";
			cmdSaveHome.RightToLeft = RightToLeft.No;
			cmdSaveHome.Size = new Size(40, 37);
			cmdSaveHome.TabIndex = 66;
			cmdSaveHome.TextAlign = ContentAlignment.BottomCenter;
			cmdSaveHome.UseVisualStyleBackColor = false;
			// 
			// cmdJumpHome
			// 
			cmdJumpHome.BackColor = SystemColors.Control;
			cmdJumpHome.Cursor = Cursors.Default;
			cmdJumpHome.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdJumpHome.ForeColor = SystemColors.ControlText;
			cmdJumpHome.Image = (Image)resources.GetObject("cmdJumpHome.Image");
			cmdJumpHome.Location = new Point(62, 123);
			cmdJumpHome.Name = "cmdJumpHome";
			cmdJumpHome.RightToLeft = RightToLeft.No;
			cmdJumpHome.Size = new Size(43, 37);
			cmdJumpHome.TabIndex = 65;
			cmdJumpHome.TextAlign = ContentAlignment.BottomCenter;
			cmdJumpHome.UseVisualStyleBackColor = false;
			// 
			// cmdAmerica
			// 
			cmdAmerica.BackColor = SystemColors.Control;
			cmdAmerica.Cursor = Cursors.Default;
			cmdAmerica.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAmerica.ForeColor = SystemColors.ControlText;
			cmdAmerica.Image = (Image)resources.GetObject("cmdAmerica.Image");
			cmdAmerica.Location = new Point(11, 150);
			cmdAmerica.Name = "cmdAmerica";
			cmdAmerica.RightToLeft = RightToLeft.No;
			cmdAmerica.Size = new Size(45, 24);
			cmdAmerica.TabIndex = 64;
			cmdAmerica.TextAlign = ContentAlignment.BottomCenter;
			cmdAmerica.UseVisualStyleBackColor = false;
			// 
			// cmdCanada
			// 
			cmdCanada.BackColor = SystemColors.Control;
			cmdCanada.Cursor = Cursors.Default;
			cmdCanada.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCanada.ForeColor = SystemColors.ControlText;
			cmdCanada.Image = (Image)resources.GetObject("cmdCanada.Image");
			cmdCanada.Location = new Point(11, 123);
			cmdCanada.Name = "cmdCanada";
			cmdCanada.RightToLeft = RightToLeft.No;
			cmdCanada.Size = new Size(45, 27);
			cmdCanada.TabIndex = 63;
			cmdCanada.TextAlign = ContentAlignment.BottomCenter;
			cmdCanada.UseVisualStyleBackColor = false;
			// 
			// cmdSignUp
			// 
			cmdSignUp.BackColor = SystemColors.Control;
			cmdSignUp.Cursor = Cursors.Default;
			cmdSignUp.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdSignUp.ForeColor = SystemColors.ControlText;
			cmdSignUp.Location = new Point(191, 44);
			cmdSignUp.Name = "cmdSignUp";
			cmdSignUp.RightToLeft = RightToLeft.No;
			cmdSignUp.Size = new Size(78, 21);
			cmdSignUp.TabIndex = 57;
			cmdSignUp.Text = "S&ign Up";
			cmdSignUp.UseVisualStyleBackColor = true;
			// 
			// cmbCounty
			// 
			cmbCounty.BackColor = SystemColors.Window;
			cmbCounty.Cursor = Cursors.Default;
			cmbCounty.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbCounty.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCounty.ForeColor = SystemColors.WindowText;
			cmbCounty.Location = new Point(393, 96);
			cmbCounty.Name = "cmbCounty";
			cmbCounty.RightToLeft = RightToLeft.No;
			cmbCounty.Size = new Size(193, 22);
			cmbCounty.TabIndex = 54;
			// 
			// cmbTrnSys
			// 
			cmbTrnSys.BackColor = SystemColors.Window;
			cmbTrnSys.Cursor = Cursors.Default;
			cmbTrnSys.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnSys.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnSys.ForeColor = SystemColors.WindowText;
			cmbTrnSys.Location = new Point(181, 152);
			cmbTrnSys.Name = "cmbTrnSys";
			cmbTrnSys.RightToLeft = RightToLeft.No;
			cmbTrnSys.Size = new Size(405, 22);
			cmbTrnSys.TabIndex = 52;
			// 
			// cmbProvince
			// 
			cmbProvince.BackColor = SystemColors.Window;
			cmbProvince.Cursor = Cursors.Default;
			cmbProvince.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbProvince.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbProvince.ForeColor = SystemColors.WindowText;
			cmbProvince.Location = new Point(180, 96);
			cmbProvince.Name = "cmbProvince";
			cmbProvince.RightToLeft = RightToLeft.No;
			cmbProvince.Size = new Size(197, 22);
			cmbProvince.TabIndex = 50;
			// 
			// cmdConnect
			// 
			cmdConnect.BackColor = SystemColors.Control;
			cmdConnect.Cursor = Cursors.Default;
			cmdConnect.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdConnect.ForeColor = SystemColors.ControlText;
			cmdConnect.Location = new Point(191, 21);
			cmdConnect.Name = "cmdConnect";
			cmdConnect.RightToLeft = RightToLeft.No;
			cmdConnect.Size = new Size(77, 21);
			cmdConnect.TabIndex = 49;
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
			cmbCountry.Location = new Point(12, 96);
			cmbCountry.Name = "cmbCountry";
			cmbCountry.RightToLeft = RightToLeft.No;
			cmbCountry.Size = new Size(157, 22);
			cmbCountry.TabIndex = 48;
			// 
			// chkSavepw
			// 
			chkSavepw.AutoSize = true;
			chkSavepw.BackColor = SystemColors.Control;
			chkSavepw.Cursor = Cursors.Default;
			chkSavepw.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSavepw.ForeColor = SystemColors.ControlText;
			chkSavepw.Location = new Point(19, 46);
			chkSavepw.Name = "chkSavepw";
			chkSavepw.RightToLeft = RightToLeft.No;
			chkSavepw.Size = new Size(94, 18);
			chkSavepw.TabIndex = 45;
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
			txtpassword.Location = new Point(105, 23);
			txtpassword.MaxLength = 60;
			txtpassword.Name = "txtpassword";
			txtpassword.PasswordChar = '*';
			txtpassword.RightToLeft = RightToLeft.No;
			txtpassword.Size = new Size(82, 20);
			txtpassword.TabIndex = 44;
			// 
			// txtUserName
			// 
			txtUserName.AcceptsReturn = true;
			txtUserName.BackColor = SystemColors.Window;
			txtUserName.Cursor = Cursors.IBeam;
			txtUserName.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtUserName.ForeColor = SystemColors.WindowText;
			txtUserName.Location = new Point(19, 23);
			txtUserName.MaxLength = 25;
			txtUserName.Name = "txtUserName";
			txtUserName.RightToLeft = RightToLeft.No;
			txtUserName.Size = new Size(82, 20);
			txtUserName.TabIndex = 43;
			// 
			// lblNumSys
			// 
			lblNumSys.Anchor = AnchorStyles.Right;
			lblNumSys.BackColor = SystemColors.Control;
			lblNumSys.Cursor = Cursors.Default;
			lblNumSys.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblNumSys.ForeColor = SystemColors.ControlText;
			lblNumSys.Location = new Point(526, 134);
			lblNumSys.Name = "lblNumSys";
			lblNumSys.RightToLeft = RightToLeft.No;
			lblNumSys.Size = new Size(57, 14);
			lblNumSys.TabIndex = 61;
			lblNumSys.Text = "2";
			lblNumSys.TextAlign = ContentAlignment.MiddleRight;
			// 
			// _lblCnt_2
			// 
			_lblCnt_2.AutoSize = true;
			_lblCnt_2.BackColor = SystemColors.Control;
			_lblCnt_2.Cursor = Cursors.Default;
			_lblCnt_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblCnt_2.ForeColor = SystemColors.ControlText;
			_lblCnt_2.Location = new Point(552, 80);
			_lblCnt_2.Name = "_lblCnt_2";
			_lblCnt_2.RightToLeft = RightToLeft.No;
			_lblCnt_2.Size = new Size(33, 14);
			_lblCnt_2.TabIndex = 60;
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
			_lblCnt_1.Location = new Point(348, 80);
			_lblCnt_1.Name = "_lblCnt_1";
			_lblCnt_1.RightToLeft = RightToLeft.No;
			_lblCnt_1.Size = new Size(33, 14);
			_lblCnt_1.TabIndex = 59;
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
			_lblCnt_0.Location = new Point(140, 80);
			_lblCnt_0.Name = "_lblCnt_0";
			_lblCnt_0.RightToLeft = RightToLeft.No;
			_lblCnt_0.Size = new Size(33, 14);
			_lblCnt_0.TabIndex = 58;
			_lblCnt_0.Text = "lblCnt";
			_lblCnt_0.TextAlign = ContentAlignment.TopRight;
			// 
			// _Label1_5
			// 
			_Label1_5.AutoSize = true;
			_Label1_5.BackColor = SystemColors.Control;
			_Label1_5.Cursor = Cursors.Default;
			_Label1_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_5.ForeColor = SystemColors.ControlText;
			_Label1_5.Location = new Point(388, 80);
			_Label1_5.Name = "_Label1_5";
			_Label1_5.RightToLeft = RightToLeft.No;
			_Label1_5.Size = new Size(44, 14);
			_Label1_5.TabIndex = 53;
			_Label1_5.Text = "County:";
			// 
			// _Label1_4
			// 
			_Label1_4.AutoSize = true;
			_Label1_4.BackColor = SystemColors.Control;
			_Label1_4.Cursor = Cursors.Default;
			_Label1_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_4.ForeColor = SystemColors.ControlText;
			_Label1_4.Location = new Point(180, 136);
			_Label1_4.Name = "_Label1_4";
			_Label1_4.RightToLeft = RightToLeft.No;
			_Label1_4.Size = new Size(99, 14);
			_Label1_4.TabIndex = 51;
			_Label1_4.Text = "Available Systems:";
			// 
			// _Label1_3
			// 
			_Label1_3.AutoSize = true;
			_Label1_3.BackColor = SystemColors.Control;
			_Label1_3.Cursor = Cursors.Default;
			_Label1_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_3.ForeColor = SystemColors.ControlText;
			_Label1_3.Location = new Point(180, 80);
			_Label1_3.Name = "_Label1_3";
			_Label1_3.RightToLeft = RightToLeft.No;
			_Label1_3.Size = new Size(80, 14);
			_Label1_3.TabIndex = 47;
			_Label1_3.Text = "Province/State:";
			// 
			// _Label1_2
			// 
			_Label1_2.BackColor = SystemColors.Control;
			_Label1_2.Cursor = Cursors.Default;
			_Label1_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_2.ForeColor = SystemColors.ControlText;
			_Label1_2.Location = new Point(12, 80);
			_Label1_2.Name = "_Label1_2";
			_Label1_2.RightToLeft = RightToLeft.No;
			_Label1_2.Size = new Size(45, 17);
			_Label1_2.TabIndex = 46;
			_Label1_2.Text = "Country:";
			// 
			// _Label1_1
			// 
			_Label1_1.BackColor = SystemColors.Control;
			_Label1_1.Cursor = Cursors.Default;
			_Label1_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_1.ForeColor = SystemColors.ControlText;
			_Label1_1.Location = new Point(105, 10);
			_Label1_1.Name = "_Label1_1";
			_Label1_1.RightToLeft = RightToLeft.No;
			_Label1_1.Size = new Size(59, 17);
			_Label1_1.TabIndex = 42;
			_Label1_1.Text = "Password";
			// 
			// StatusStrip1
			// 
			StatusStrip1.Items.AddRange(new ToolStripItem[] { ToolStripStatusLabel1 });
			StatusStrip1.Location = new Point(0, 542);
			StatusStrip1.Name = "StatusStrip1";
			StatusStrip1.Size = new Size(612, 22);
			StatusStrip1.TabIndex = 1;
			// 
			// ToolStripStatusLabel1
			// 
			ToolStripStatusLabel1.Name = "ToolStripStatusLabel1";
			ToolStripStatusLabel1.Size = new Size(0, 17);
			// 
			// MenuStrip2
			// 
			MenuStrip2.Items.AddRange(new ToolStripItem[] { HistoryToolStripMenuItem });
			MenuStrip2.Location = new Point(0, 0);
			MenuStrip2.Name = "MenuStrip2";
			MenuStrip2.Size = new Size(612, 24);
			MenuStrip2.TabIndex = 14;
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
			// frmRRTrn
			// 
			AutoScaleDimensions = new SizeF(6.0f, 13.0f);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(612, 564);
			Controls.Add(MenuStrip2);
			Controls.Add(StatusStrip1);
			Controls.Add(GroupBox1);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Icon = (Icon)resources.GetObject("$this.Icon");
			MaximizeBox = false;
			Name = "frmRRTrn";
			SizeGripStyle = SizeGripStyle.Hide;
			StartPosition = FormStartPosition.CenterParent;
			Text = "RadioReference Import - Trunked System";
			GroupBox1.ResumeLayout(false);
			GroupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)PictureBox1).EndInit();
			TabControl1.ResumeLayout(false);
			TabPage1.ResumeLayout(false);
			TabPage1.PerformLayout();
			TabPage3.ResumeLayout(false);
			TabPage3.PerformLayout();
			TabPage4.ResumeLayout(false);
			TabPage2.ResumeLayout(false);
			TabPage2.PerformLayout();
			StatusStrip1.ResumeLayout(false);
			StatusStrip1.PerformLayout();
			MenuStrip2.ResumeLayout(false);
			MenuStrip2.PerformLayout();
			Load += new EventHandler(frmRRTrn_Load);
			ResumeLayout(false);
			PerformLayout();

		}
		internal GroupBox GroupBox1;
		public Button cmdSaveHome;
		public Button cmdJumpHome;
		public Button cmdAmerica;
		public Button cmdCanada;
		public Button cmdSignUp;
		public ComboBox cmbCounty;
		public ComboBox cmbTrnSys;
		public ComboBox cmbProvince;
		public Button cmdConnect;
		public ComboBox cmbCountry;
		public CheckBox chkSavepw;
		public TextBox txtpassword;
		public TextBox txtUserName;
		public Label lblNumSys;
		public Label _lblCnt_2;
		public Label _lblCnt_1;
		public Label _lblCnt_0;
		public Label _Label1_5;
		public Label _Label1_4;
		public Label _Label1_3;
		public Label _Label1_2;
		public Label _Label1_1;
		internal TabControl TabControl1;
		internal TabPage TabPage1;
		public Button cmdViewBrowse;
		public Button cmdImport;
		public TextBox txtSysName;
		public Label Label2;
		public CheckedListBox lstSite;
		internal TabPage TabPage3;
		public CheckBox chkSkipDig;
		public CheckBox chkDescComm;
		public CheckBox chkCompress;
		public CheckBox chkDisp;
		internal CheckBox chkSkipENc;
		internal CheckBox chkConCh;
		internal RadioButton OptQK0;
		internal RadioButton OptQK2;
		internal RadioButton OptQK1;
		internal Button cmdFindFree;
		internal ComboBox cmbQK;
		internal Button cmdChkNone;
		internal Button cmdSiteCHkAll;
		public CheckedListBox lstGroup;
		internal Button cmdGroupChkNone;
		internal Button cmdGroupChkAll;
		internal StatusStrip StatusStrip1;
		internal Label lblGrpSel;
		internal Label lblLastUpdate;
		internal Label Label1;
		internal PictureBox PictureBox1;
		internal ToolStripStatusLabel ToolStripStatusLabel1;
		public CheckBox chkCtlOnly;
		internal MenuStrip MenuStrip2;
		internal ToolStripMenuItem HistoryToolStripMenuItem;
		internal ToolStripMenuItem H1;
		internal ToolStripMenuItem H2;
		internal ToolStripMenuItem H3;
		internal ToolStripMenuItem H4;
		internal ToolStripMenuItem H5;
		internal ToolStripMenuItem ClearAllHistoryToolStripMenuItem;
		internal TabPage TabPage2;
		internal TextBox txtLog;
		internal TabPage TabPage4;
		internal CheckedListBox lstTag;
		internal Label lblSiteSel;
		public Label lblCaution;
		public CheckBox chkGPSDefault;
	}
}