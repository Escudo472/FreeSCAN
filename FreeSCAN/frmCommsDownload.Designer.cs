using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmCommsDownload
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmCommsDownload() : base()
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
		public Label _Label9_0;
		public Label Label6;
		public Label Label2;
		public Label _Label9_2;
		public Label lblSystemsFound;
		public Label lblGroupsFound;
		public Label lblChannelsFound;
		public Label lblErr;
		public PictureBox imgIOState;
		public Label lblOp;
		public GroupBox Frame1;
		public Button cmdClose;
		public Button cmdFlash;
		public CheckBox chkSysQK;
		public CheckBox chkDownloadCustomSettings;
		public CheckBox chkDownloadCustomSearch;
		public CheckBox chkResume;
		public CheckBox chkClearMemory;
		public Button cmdQueueSystems;
		public Button cmdClearAllSys;
		public Button cmdChkAllSys;
		public CheckedListBox lstSystems;
		public Label lblSystemsUpload;
		public GroupBox frame2;
		public PictureBox _imgIO_6;
		public PictureBox _imgIO_5;
		public PictureBox _imgIO_0;
		public PictureBox _imgIO_1;
		public PictureBox _imgIO_3;
		public PictureBox _imgIO_2;
		public PictureBox _imgIO_4;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label9;
		public Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray imgIO;
		public ToolStripMenuItem mnuScannerQKEdit;
		public ToolStripMenuItem mnuScannerCOMPort;
		public ToolStripMenuItem mnuAbort;
		public ToolStripMenuItem mnuCopyLog;
		public ToolStripMenuItem mnuScanner;
		public MenuStrip MainMenu1;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCommsDownload));
			ToolTip1 = new ToolTip(components);
			chkResume = new CheckBox();
			chkResume.CheckStateChanged += new EventHandler(chkResume_CheckStateChanged);
			Frame1 = new GroupBox();
			_Label9_0 = new Label();
			Label6 = new Label();
			Label2 = new Label();
			_Label9_2 = new Label();
			lblSystemsFound = new Label();
			lblGroupsFound = new Label();
			lblChannelsFound = new Label();
			lblErr = new Label();
			lblErr.Click += new EventHandler(lblErr_Click);
			imgIOState = new PictureBox();
			lblOp = new Label();
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			frame2 = new GroupBox();
			cmdSetupCom = new Button();
			cmdSetupCom.Click += new EventHandler(cmdSetupCom_Click);
			cmdFlash = new Button();
			cmdFlash.Click += new EventHandler(cmdFlash_Click);
			chkSysQK = new CheckBox();
			chkSysQK.CheckStateChanged += new EventHandler(chkSysQK_CheckStateChanged);
			chkDownloadCustomSettings = new CheckBox();
			chkDownloadCustomSettings.CheckStateChanged += new EventHandler(chkDownloadCustomSettings_CheckStateChanged);
			chkDownloadCustomSearch = new CheckBox();
			chkDownloadCustomSearch.CheckStateChanged += new EventHandler(chkDownloadCustomSearch_CheckStateChanged);
			chkClearMemory = new CheckBox();
			chkClearMemory.CheckStateChanged += new EventHandler(chkClearMemory_CheckStateChanged);
			cmdQueueSystems = new Button();
			cmdQueueSystems.Click += new EventHandler(cmdQueueSystems_Click);
			cmdClearAllSys = new Button();
			cmdClearAllSys.Click += new EventHandler(cmdClearAllSys_Click);
			cmdChkAllSys = new Button();
			cmdChkAllSys.Click += new EventHandler(cmdChkAllSys_Click);
			lstSystems = new CheckedListBox();
			lblSystemsUpload = new Label();
			_imgIO_6 = new PictureBox();
			_imgIO_5 = new PictureBox();
			_imgIO_0 = new PictureBox();
			_imgIO_1 = new PictureBox();
			_imgIO_3 = new PictureBox();
			_imgIO_2 = new PictureBox();
			_imgIO_4 = new PictureBox();
			Label9 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			imgIO = new Microsoft.VisualBasic.Compatibility.VB6.PictureBoxArray(components);
			MainMenu1 = new MenuStrip();
			mnuScanner = new ToolStripMenuItem();
			mnuScannerQKEdit = new ToolStripMenuItem();
			mnuScannerQKEdit.Click += new EventHandler(mnuScannerQKEdit_Click);
			AutoSortSystemListToolStripMenuItem = new ToolStripMenuItem();
			AutoSortSystemListToolStripMenuItem.Click += new EventHandler(AutoSortSystemListToolStripMenuItem_Click);
			mnuScannerCOMPort = new ToolStripMenuItem();
			mnuScannerCOMPort.Click += new EventHandler(mnuScannerCOMPort_Click);
			mnuAbort = new ToolStripMenuItem();
			mnuAbort.Click += new EventHandler(mnuAbort_Click);
			mnuCopyLog = new ToolStripMenuItem();
			mnuCopyLog.Click += new EventHandler(mnuCopyLog_Click);
			cmdAbortDownload = new Button();
			cmdAbortDownload.Click += new EventHandler(cmdAbortDownload_Click);
			Frame1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)imgIOState).BeginInit();
			frame2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)_imgIO_6).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_5).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_0).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_1).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_3).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_2).BeginInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_4).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label9).BeginInit();
			((System.ComponentModel.ISupportInitialize)imgIO).BeginInit();
			MainMenu1.SuspendLayout();
			SuspendLayout();
			// 
			// chkResume
			// 
			chkResume.BackColor = SystemColors.Control;
			chkResume.Checked = true;
			chkResume.CheckState = CheckState.Checked;
			chkResume.Cursor = Cursors.Default;
			chkResume.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkResume.ForeColor = SystemColors.ControlText;
			chkResume.Location = new Point(253, 46);
			chkResume.Name = "chkResume";
			chkResume.RightToLeft = RightToLeft.No;
			chkResume.Size = new Size(197, 17);
			chkResume.TabIndex = 2;
			chkResume.Text = "&Automatically resume scanning";
			ToolTip1.SetToolTip(chkResume, "Leave this unchecked if you want the scanner to be left in Hold mode");
			chkResume.UseVisualStyleBackColor = false;
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(_Label9_0);
			Frame1.Controls.Add(Label6);
			Frame1.Controls.Add(Label2);
			Frame1.Controls.Add(_Label9_2);
			Frame1.Controls.Add(lblSystemsFound);
			Frame1.Controls.Add(lblGroupsFound);
			Frame1.Controls.Add(lblChannelsFound);
			Frame1.Controls.Add(lblErr);
			Frame1.Controls.Add(imgIOState);
			Frame1.Controls.Add(lblOp);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(10, 270);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(468, 101);
			Frame1.TabIndex = 16;
			Frame1.TabStop = false;
			Frame1.Text = "Download Status";
			// 
			// _Label9_0
			// 
			_Label9_0.AutoSize = true;
			_Label9_0.BackColor = SystemColors.Control;
			_Label9_0.Cursor = Cursors.Default;
			_Label9_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label9_0.ForeColor = SystemColors.ControlText;
			Label9.SetIndex(_Label9_0, 0);
			_Label9_0.Location = new Point(36, 48);
			_Label9_0.Name = "_Label9_0";
			_Label9_0.RightToLeft = RightToLeft.No;
			_Label9_0.Size = new Size(52, 14);
			_Label9_0.TabIndex = 25;
			_Label9_0.Text = "Channels";
			// 
			// Label6
			// 
			Label6.AutoSize = true;
			Label6.BackColor = SystemColors.Control;
			Label6.Cursor = Cursors.Default;
			Label6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label6.ForeColor = SystemColors.ControlText;
			Label6.Location = new Point(36, 33);
			Label6.Name = "Label6";
			Label6.RightToLeft = RightToLeft.No;
			Label6.Size = new Size(43, 14);
			Label6.TabIndex = 24;
			Label6.Text = "Groups";
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(36, 18);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(49, 14);
			Label2.TabIndex = 23;
			Label2.Text = "Systems";
			// 
			// _Label9_2
			// 
			_Label9_2.AutoSize = true;
			_Label9_2.BackColor = SystemColors.Control;
			_Label9_2.Cursor = Cursors.Default;
			_Label9_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label9_2.ForeColor = SystemColors.ControlText;
			Label9.SetIndex(_Label9_2, 2);
			_Label9_2.Location = new Point(207, 21);
			_Label9_2.Name = "_Label9_2";
			_Label9_2.RightToLeft = RightToLeft.No;
			_Label9_2.Size = new Size(37, 14);
			_Label9_2.TabIndex = 22;
			_Label9_2.Text = "Errors";
			// 
			// lblSystemsFound
			// 
			lblSystemsFound.AutoSize = true;
			lblSystemsFound.BackColor = SystemColors.Control;
			lblSystemsFound.Cursor = Cursors.Default;
			lblSystemsFound.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSystemsFound.ForeColor = SystemColors.ControlText;
			lblSystemsFound.Location = new Point(93, 18);
			lblSystemsFound.Name = "lblSystemsFound";
			lblSystemsFound.RightToLeft = RightToLeft.No;
			lblSystemsFound.Size = new Size(13, 14);
			lblSystemsFound.TabIndex = 21;
			lblSystemsFound.Text = "0";
			// 
			// lblGroupsFound
			// 
			lblGroupsFound.AutoSize = true;
			lblGroupsFound.BackColor = SystemColors.Control;
			lblGroupsFound.Cursor = Cursors.Default;
			lblGroupsFound.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblGroupsFound.ForeColor = SystemColors.ControlText;
			lblGroupsFound.Location = new Point(93, 33);
			lblGroupsFound.Name = "lblGroupsFound";
			lblGroupsFound.RightToLeft = RightToLeft.No;
			lblGroupsFound.Size = new Size(13, 14);
			lblGroupsFound.TabIndex = 20;
			lblGroupsFound.Text = "0";
			// 
			// lblChannelsFound
			// 
			lblChannelsFound.AutoSize = true;
			lblChannelsFound.BackColor = SystemColors.Control;
			lblChannelsFound.Cursor = Cursors.Default;
			lblChannelsFound.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblChannelsFound.ForeColor = SystemColors.ControlText;
			lblChannelsFound.Location = new Point(93, 48);
			lblChannelsFound.Name = "lblChannelsFound";
			lblChannelsFound.RightToLeft = RightToLeft.No;
			lblChannelsFound.Size = new Size(13, 14);
			lblChannelsFound.TabIndex = 19;
			lblChannelsFound.Text = "0";
			// 
			// lblErr
			// 
			lblErr.AutoSize = true;
			lblErr.BackColor = SystemColors.Control;
			lblErr.Cursor = Cursors.Default;
			lblErr.Font = new Font("Arial", 8.25f, FontStyle.Underline, GraphicsUnit.Point, 0);
			lblErr.ForeColor = Color.Blue;
			lblErr.Location = new Point(261, 21);
			lblErr.Name = "lblErr";
			lblErr.RightToLeft = RightToLeft.No;
			lblErr.Size = new Size(13, 14);
			lblErr.TabIndex = 18;
			lblErr.Text = "0";
			// 
			// imgIOState
			// 
			imgIOState.BackColor = Color.Transparent;
			imgIOState.Cursor = Cursors.Default;
			imgIOState.Image = (Image)resources.GetObject("imgIOState.Image");
			imgIOState.Location = new Point(345, 18);
			imgIOState.Name = "imgIOState";
			imgIOState.Size = new Size(110, 67);
			imgIOState.TabIndex = 26;
			imgIOState.TabStop = false;
			// 
			// lblOp
			// 
			lblOp.AutoSize = true;
			lblOp.BackColor = SystemColors.Control;
			lblOp.Cursor = Cursors.Default;
			lblOp.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblOp.ForeColor = SystemColors.ControlText;
			lblOp.Location = new Point(9, 75);
			lblOp.Name = "lblOp";
			lblOp.RightToLeft = RightToLeft.No;
			lblOp.Size = new Size(76, 14);
			lblOp.TabIndex = 17;
			lblOp.Text = "Standing By....";
			// 
			// cmdClose
			// 
			cmdClose.BackColor = SystemColors.Control;
			cmdClose.Cursor = Cursors.Default;
			cmdClose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClose.ForeColor = SystemColors.ControlText;
			cmdClose.Location = new Point(370, 378);
			cmdClose.Name = "cmdClose";
			cmdClose.RightToLeft = RightToLeft.No;
			cmdClose.Size = new Size(105, 25);
			cmdClose.TabIndex = 13;
			cmdClose.Text = "Clo&se";
			cmdClose.UseVisualStyleBackColor = true;
			// 
			// frame2
			// 
			frame2.BackColor = SystemColors.Control;
			frame2.Controls.Add(cmdSetupCom);
			frame2.Controls.Add(cmdFlash);
			frame2.Controls.Add(chkSysQK);
			frame2.Controls.Add(chkDownloadCustomSettings);
			frame2.Controls.Add(chkDownloadCustomSearch);
			frame2.Controls.Add(chkResume);
			frame2.Controls.Add(chkClearMemory);
			frame2.Controls.Add(cmdQueueSystems);
			frame2.Controls.Add(cmdClearAllSys);
			frame2.Controls.Add(cmdChkAllSys);
			frame2.Controls.Add(lstSystems);
			frame2.Controls.Add(lblSystemsUpload);
			frame2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			frame2.ForeColor = SystemColors.ControlText;
			frame2.Location = new Point(10, 27);
			frame2.Name = "frame2";
			frame2.RightToLeft = RightToLeft.No;
			frame2.Size = new Size(468, 241);
			frame2.TabIndex = 12;
			frame2.TabStop = false;
			frame2.Text = "Download Settings";
			// 
			// cmdSetupCom
			// 
			cmdSetupCom.Location = new Point(254, 207);
			cmdSetupCom.Name = "cmdSetupCom";
			cmdSetupCom.Size = new Size(99, 25);
			cmdSetupCom.TabIndex = 20;
			cmdSetupCom.Text = "Setup COM Port";
			cmdSetupCom.UseVisualStyleBackColor = true;
			// 
			// cmdFlash
			// 
			cmdFlash.BackColor = SystemColors.Control;
			cmdFlash.Cursor = Cursors.Default;
			cmdFlash.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			cmdFlash.ForeColor = SystemColors.ControlText;
			cmdFlash.Location = new Point(360, 207);
			cmdFlash.Name = "cmdFlash";
			cmdFlash.RightToLeft = RightToLeft.No;
			cmdFlash.Size = new Size(105, 25);
			cmdFlash.TabIndex = 11;
			cmdFlash.Text = "S&tart Download";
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
			chkSysQK.Location = new Point(253, 64);
			chkSysQK.Name = "chkSysQK";
			chkSysQK.RightToLeft = RightToLeft.No;
			chkSysQK.Size = new Size(177, 17);
			chkSysQK.TabIndex = 3;
			chkSysQK.Text = "Get S&ystem Quick Key Status";
			chkSysQK.UseVisualStyleBackColor = false;
			// 
			// chkDownloadCustomSettings
			// 
			chkDownloadCustomSettings.BackColor = SystemColors.Control;
			chkDownloadCustomSettings.Checked = true;
			chkDownloadCustomSettings.CheckState = CheckState.Checked;
			chkDownloadCustomSettings.Cursor = Cursors.Default;
			chkDownloadCustomSettings.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkDownloadCustomSettings.ForeColor = SystemColors.ControlText;
			chkDownloadCustomSettings.Location = new Point(253, 103);
			chkDownloadCustomSettings.Name = "chkDownloadCustomSettings";
			chkDownloadCustomSettings.RightToLeft = RightToLeft.No;
			chkDownloadCustomSettings.Size = new Size(185, 17);
			chkDownloadCustomSettings.TabIndex = 5;
			chkDownloadCustomSettings.Text = "&Get Scanner settings";
			chkDownloadCustomSettings.UseVisualStyleBackColor = false;
			// 
			// chkDownloadCustomSearch
			// 
			chkDownloadCustomSearch.BackColor = SystemColors.Control;
			chkDownloadCustomSearch.Checked = true;
			chkDownloadCustomSearch.CheckState = CheckState.Checked;
			chkDownloadCustomSearch.Cursor = Cursors.Default;
			chkDownloadCustomSearch.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkDownloadCustomSearch.ForeColor = SystemColors.ControlText;
			chkDownloadCustomSearch.Location = new Point(253, 83);
			chkDownloadCustomSearch.Name = "chkDownloadCustomSearch";
			chkDownloadCustomSearch.RightToLeft = RightToLeft.No;
			chkDownloadCustomSearch.Size = new Size(157, 17);
			chkDownloadCustomSearch.TabIndex = 4;
			chkDownloadCustomSearch.Text = "Get Custom search ranges";
			chkDownloadCustomSearch.UseVisualStyleBackColor = false;
			// 
			// chkClearMemory
			// 
			chkClearMemory.BackColor = SystemColors.Control;
			chkClearMemory.Checked = true;
			chkClearMemory.CheckState = CheckState.Checked;
			chkClearMemory.Cursor = Cursors.Default;
			chkClearMemory.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			chkClearMemory.ForeColor = Color.FromArgb(192, 0, 0);
			chkClearMemory.Location = new Point(254, 16);
			chkClearMemory.Name = "chkClearMemory";
			chkClearMemory.RightToLeft = RightToLeft.No;
			chkClearMemory.Size = new Size(200, 32);
			chkClearMemory.TabIndex = 1;
			chkClearMemory.Text = "Erase all systems && settings in FreeSCAN first";
			chkClearMemory.UseVisualStyleBackColor = false;
			// 
			// cmdQueueSystems
			// 
			cmdQueueSystems.BackColor = SystemColors.Control;
			cmdQueueSystems.Cursor = Cursors.Default;
			cmdQueueSystems.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			cmdQueueSystems.ForeColor = SystemColors.ControlText;
			cmdQueueSystems.Location = new Point(16, 192);
			cmdQueueSystems.Name = "cmdQueueSystems";
			cmdQueueSystems.RightToLeft = RightToLeft.No;
			cmdQueueSystems.Size = new Size(117, 37);
			cmdQueueSystems.TabIndex = 8;
			cmdQueueSystems.Text = "&Queue System List";
			cmdQueueSystems.UseVisualStyleBackColor = true;
			// 
			// cmdClearAllSys
			// 
			cmdClearAllSys.BackColor = SystemColors.Control;
			cmdClearAllSys.Cursor = Cursors.Default;
			cmdClearAllSys.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClearAllSys.ForeColor = SystemColors.ControlText;
			cmdClearAllSys.Location = new Point(172, 192);
			cmdClearAllSys.Name = "cmdClearAllSys";
			cmdClearAllSys.RightToLeft = RightToLeft.No;
			cmdClearAllSys.Size = new Size(69, 20);
			cmdClearAllSys.TabIndex = 9;
			cmdClearAllSys.Text = "C&lear All";
			cmdClearAllSys.UseVisualStyleBackColor = true;
			// 
			// cmdChkAllSys
			// 
			cmdChkAllSys.BackColor = SystemColors.Control;
			cmdChkAllSys.Cursor = Cursors.Default;
			cmdChkAllSys.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdChkAllSys.ForeColor = SystemColors.ControlText;
			cmdChkAllSys.Location = new Point(172, 215);
			cmdChkAllSys.Name = "cmdChkAllSys";
			cmdChkAllSys.RightToLeft = RightToLeft.No;
			cmdChkAllSys.Size = new Size(69, 20);
			cmdChkAllSys.TabIndex = 10;
			cmdChkAllSys.Text = "&Check All";
			cmdChkAllSys.UseVisualStyleBackColor = true;
			// 
			// lstSystems
			// 
			lstSystems.BackColor = SystemColors.Window;
			lstSystems.CheckOnClick = true;
			lstSystems.Cursor = Cursors.Default;
			lstSystems.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lstSystems.ForeColor = SystemColors.WindowText;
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
			lblSystemsUpload.TabIndex = 14;
			lblSystemsUpload.Text = "Systems for download from scanner:";
			// 
			// _imgIO_6
			// 
			_imgIO_6.BackColor = Color.Transparent;
			_imgIO_6.Cursor = Cursors.Default;
			_imgIO_6.Image = (Image)resources.GetObject("_imgIO_6.Image");
			imgIO.SetIndex(_imgIO_6, 6);
			_imgIO_6.Location = new Point(730, 104);
			_imgIO_6.Name = "_imgIO_6";
			_imgIO_6.Size = new Size(110, 67);
			_imgIO_6.TabIndex = 17;
			_imgIO_6.TabStop = false;
			_imgIO_6.Visible = false;
			// 
			// _imgIO_5
			// 
			_imgIO_5.Cursor = Cursors.Default;
			_imgIO_5.Image = (Image)resources.GetObject("_imgIO_5.Image");
			imgIO.SetIndex(_imgIO_5, 5);
			_imgIO_5.Location = new Point(728, 32);
			_imgIO_5.Name = "_imgIO_5";
			_imgIO_5.Size = new Size(110, 67);
			_imgIO_5.TabIndex = 18;
			_imgIO_5.TabStop = false;
			_imgIO_5.Visible = false;
			// 
			// _imgIO_0
			// 
			_imgIO_0.Cursor = Cursors.Default;
			_imgIO_0.Image = (Image)resources.GetObject("_imgIO_0.Image");
			imgIO.SetIndex(_imgIO_0, 0);
			_imgIO_0.Location = new Point(596, 20);
			_imgIO_0.Name = "_imgIO_0";
			_imgIO_0.Size = new Size(110, 67);
			_imgIO_0.TabIndex = 19;
			_imgIO_0.TabStop = false;
			_imgIO_0.Visible = false;
			// 
			// _imgIO_1
			// 
			_imgIO_1.Cursor = Cursors.Default;
			_imgIO_1.Image = (Image)resources.GetObject("_imgIO_1.Image");
			imgIO.SetIndex(_imgIO_1, 1);
			_imgIO_1.Location = new Point(592, 96);
			_imgIO_1.Name = "_imgIO_1";
			_imgIO_1.Size = new Size(110, 67);
			_imgIO_1.TabIndex = 20;
			_imgIO_1.TabStop = false;
			_imgIO_1.Visible = false;
			// 
			// _imgIO_3
			// 
			_imgIO_3.Cursor = Cursors.Default;
			_imgIO_3.Image = (Image)resources.GetObject("_imgIO_3.Image");
			imgIO.SetIndex(_imgIO_3, 3);
			_imgIO_3.Location = new Point(596, 240);
			_imgIO_3.Name = "_imgIO_3";
			_imgIO_3.Size = new Size(110, 67);
			_imgIO_3.TabIndex = 21;
			_imgIO_3.TabStop = false;
			_imgIO_3.Visible = false;
			// 
			// _imgIO_2
			// 
			_imgIO_2.Cursor = Cursors.Default;
			_imgIO_2.Image = (Image)resources.GetObject("_imgIO_2.Image");
			imgIO.SetIndex(_imgIO_2, 2);
			_imgIO_2.Location = new Point(592, 172);
			_imgIO_2.Name = "_imgIO_2";
			_imgIO_2.Size = new Size(110, 67);
			_imgIO_2.TabIndex = 22;
			_imgIO_2.TabStop = false;
			_imgIO_2.Visible = false;
			// 
			// _imgIO_4
			// 
			_imgIO_4.Cursor = Cursors.Default;
			_imgIO_4.Image = (Image)resources.GetObject("_imgIO_4.Image");
			imgIO.SetIndex(_imgIO_4, 4);
			_imgIO_4.Location = new Point(596, 316);
			_imgIO_4.Name = "_imgIO_4";
			_imgIO_4.Size = new Size(110, 67);
			_imgIO_4.TabIndex = 23;
			_imgIO_4.TabStop = false;
			_imgIO_4.Visible = false;
			// 
			// MainMenu1
			// 
			MainMenu1.Items.AddRange(new ToolStripItem[] { mnuScanner });
			MainMenu1.Location = new Point(0, 0);
			MainMenu1.Name = "MainMenu1";
			MainMenu1.Size = new Size(501, 24);
			MainMenu1.TabIndex = 24;
			// 
			// mnuScanner
			// 
			mnuScanner.DropDownItems.AddRange(new ToolStripItem[] { mnuScannerQKEdit, AutoSortSystemListToolStripMenuItem, mnuScannerCOMPort, mnuAbort, mnuCopyLog });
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
			// AutoSortSystemListToolStripMenuItem
			// 
			AutoSortSystemListToolStripMenuItem.Name = "AutoSortSystemListToolStripMenuItem";
			AutoSortSystemListToolStripMenuItem.Size = new Size(264, 22);
			AutoSortSystemListToolStripMenuItem.Text = "Auto Sort System List";
			// 
			// mnuScannerCOMPort
			// 
			mnuScannerCOMPort.Name = "mnuScannerCOMPort";
			mnuScannerCOMPort.ShortcutKeys = Keys.F3;
			mnuScannerCOMPort.Size = new Size(264, 22);
			mnuScannerCOMPort.Text = "Setup COM Port....";
			// 
			// mnuAbort
			// 
			mnuAbort.Name = "mnuAbort";
			mnuAbort.ShortcutKeys = Keys.Control | Keys.A;
			mnuAbort.Size = new Size(264, 22);
			mnuAbort.Text = "A&bort Current Operation";
			// 
			// mnuCopyLog
			// 
			mnuCopyLog.Name = "mnuCopyLog";
			mnuCopyLog.Size = new Size(264, 22);
			mnuCopyLog.Text = "C&opy IO Log To Clipboard";
			// 
			// cmdAbortDownload
			// 
			cmdAbortDownload.BackColor = SystemColors.Control;
			cmdAbortDownload.Cursor = Cursors.Default;
			cmdAbortDownload.Enabled = false;
			cmdAbortDownload.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAbortDownload.ForeColor = SystemColors.ControlText;
			cmdAbortDownload.Location = new Point(258, 378);
			cmdAbortDownload.Name = "cmdAbortDownload";
			cmdAbortDownload.RightToLeft = RightToLeft.No;
			cmdAbortDownload.Size = new Size(105, 25);
			cmdAbortDownload.TabIndex = 25;
			cmdAbortDownload.Text = "Cance&l Download";
			cmdAbortDownload.UseVisualStyleBackColor = true;
			// 
			// frmCommsDownload
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(501, 424);
			Controls.Add(cmdAbortDownload);
			Controls.Add(_imgIO_6);
			Controls.Add(Frame1);
			Controls.Add(cmdClose);
			Controls.Add(frame2);
			Controls.Add(_imgIO_5);
			Controls.Add(_imgIO_0);
			Controls.Add(_imgIO_1);
			Controls.Add(_imgIO_3);
			Controls.Add(_imgIO_2);
			Controls.Add(_imgIO_4);
			Controls.Add(MainMenu1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			HelpButton = true;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(10, 56);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmCommsDownload";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "FreeSCAN - Read from scanner";
			Frame1.ResumeLayout(false);
			Frame1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)imgIOState).EndInit();
			frame2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)_imgIO_6).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_5).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_0).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_1).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_3).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_2).EndInit();
			((System.ComponentModel.ISupportInitialize)_imgIO_4).EndInit();
			((System.ComponentModel.ISupportInitialize)Label9).EndInit();
			((System.ComponentModel.ISupportInitialize)imgIO).EndInit();
			MainMenu1.ResumeLayout(false);
			MainMenu1.PerformLayout();
			Activated += new EventHandler(frmCommsDownload_Activated);
			Load += new EventHandler(frmCommsDownload_Load);
			FormClosed += new FormClosedEventHandler(frmCommsDownload_FormClosed);
			ResumeLayout(false);
			PerformLayout();

		}
		internal ToolStripMenuItem AutoSortSystemListToolStripMenuItem;
		internal Button cmdSetupCom;
		public Button cmdAbortDownload;
		#endregion
	}
}