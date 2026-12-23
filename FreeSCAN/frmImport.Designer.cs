using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmImport
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmImport() : base()
		{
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
		public Button cmdClose;
		public ProgressBar barComplete;
		public Button cmdImportSys;
		public Button cmdImport;
		public Label _lblStat_3;
		public Label _lblStat_2;
		public Label _lblStat_1;
		public Label _lblStat_0;
		public Label Label6;
		public Label Label1;
		public Label Label5;
		public Label Label4;
		public Label Label3;
		public GroupBox Frame3;
		public Button cmdClearAll;
		public Button cmdSelectAll;
		public TreeView treeview;
		public GroupBox Frame2;
		public OpenFileDialog CommonDialogOpen;
		public Button cmdChooseFile;
		public Label Label2;
		public Label lblFileName;
		public Label label55;
		public GroupBox Frame1;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblStat;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmImport));
			ToolTip1 = new ToolTip(components);
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			Frame3 = new GroupBox();
			barComplete = new ProgressBar();
			cmdImportSys = new Button();
			cmdImportSys.Click += new EventHandler(cmdImportSys_Click);
			cmdImport = new Button();
			_lblStat_3 = new Label();
			_lblStat_2 = new Label();
			_lblStat_1 = new Label();
			_lblStat_0 = new Label();
			Label6 = new Label();
			Label1 = new Label();
			Label5 = new Label();
			Label4 = new Label();
			Label3 = new Label();
			Frame2 = new GroupBox();
			cmdClearAll = new Button();
			cmdClearAll.Click += new EventHandler(cmdClearAll_Click);
			cmdSelectAll = new Button();
			cmdSelectAll.Click += new EventHandler(cmdSelectAll_Click);
			treeview = new TreeView();
			treeview.AfterCheck += new TreeViewEventHandler(treeview_AfterCheck);
			Frame1 = new GroupBox();
			cmdChooseFile = new Button();
			cmdChooseFile.Click += new EventHandler(cmdChooseFile_Click);
			Label2 = new Label();
			lblFileName = new Label();
			label55 = new Label();
			CommonDialogOpen = new OpenFileDialog();
			lblStat = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			OpenFileDialog1 = new OpenFileDialog();
			Frame3.SuspendLayout();
			Frame2.SuspendLayout();
			Frame1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)lblStat).BeginInit();
			SuspendLayout();
			// 
			// cmdClose
			// 
			cmdClose.BackColor = SystemColors.Control;
			cmdClose.Cursor = Cursors.Default;
			cmdClose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClose.ForeColor = SystemColors.ControlText;
			cmdClose.Location = new Point(440, 464);
			cmdClose.Name = "cmdClose";
			cmdClose.RightToLeft = RightToLeft.No;
			cmdClose.Size = new Size(81, 25);
			cmdClose.TabIndex = 8;
			cmdClose.Text = "C&lose";
			cmdClose.UseVisualStyleBackColor = true;
			// 
			// Frame3
			// 
			Frame3.BackColor = SystemColors.Control;
			Frame3.Controls.Add(barComplete);
			Frame3.Controls.Add(cmdImportSys);
			Frame3.Controls.Add(cmdImport);
			Frame3.Controls.Add(_lblStat_3);
			Frame3.Controls.Add(_lblStat_2);
			Frame3.Controls.Add(_lblStat_1);
			Frame3.Controls.Add(_lblStat_0);
			Frame3.Controls.Add(Label6);
			Frame3.Controls.Add(Label1);
			Frame3.Controls.Add(Label5);
			Frame3.Controls.Add(Label4);
			Frame3.Controls.Add(Label3);
			Frame3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame3.ForeColor = SystemColors.ControlText;
			Frame3.Location = new Point(8, 360);
			Frame3.Name = "Frame3";
			Frame3.RightToLeft = RightToLeft.No;
			Frame3.Size = new Size(521, 89);
			Frame3.TabIndex = 6;
			Frame3.TabStop = false;
			Frame3.Text = "3. Import";
			// 
			// barComplete
			// 
			barComplete.Location = new Point(231, 40);
			barComplete.Name = "barComplete";
			barComplete.Size = new Size(121, 17);
			barComplete.TabIndex = 16;
			// 
			// cmdImportSys
			// 
			cmdImportSys.BackColor = SystemColors.Control;
			cmdImportSys.Cursor = Cursors.Default;
			cmdImportSys.Enabled = false;
			cmdImportSys.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdImportSys.ForeColor = SystemColors.ControlText;
			cmdImportSys.Location = new Point(432, 56);
			cmdImportSys.Name = "cmdImportSys";
			cmdImportSys.RightToLeft = RightToLeft.No;
			cmdImportSys.Size = new Size(81, 25);
			cmdImportSys.TabIndex = 11;
			cmdImportSys.Text = "&Start Import";
			cmdImportSys.UseVisualStyleBackColor = true;
			// 
			// cmdImport
			// 
			cmdImport.BackColor = SystemColors.Control;
			cmdImport.Cursor = Cursors.Default;
			cmdImport.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdImport.ForeColor = SystemColors.ControlText;
			cmdImport.Location = new Point(432, 96);
			cmdImport.Name = "cmdImport";
			cmdImport.RightToLeft = RightToLeft.No;
			cmdImport.Size = new Size(81, 25);
			cmdImport.TabIndex = 7;
			cmdImport.Text = "&Import";
			cmdImport.UseVisualStyleBackColor = true;
			// 
			// _lblStat_3
			// 
			_lblStat_3.AutoSize = true;
			_lblStat_3.BackColor = SystemColors.Control;
			_lblStat_3.Cursor = Cursors.Default;
			_lblStat_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblStat_3.ForeColor = SystemColors.ControlText;
			lblStat.SetIndex(_lblStat_3, 3);
			_lblStat_3.Location = new Point(128, 64);
			_lblStat_3.Name = "_lblStat_3";
			_lblStat_3.RightToLeft = RightToLeft.No;
			_lblStat_3.Size = new Size(13, 14);
			_lblStat_3.TabIndex = 22;
			_lblStat_3.Text = "0";
			// 
			// _lblStat_2
			// 
			_lblStat_2.AutoSize = true;
			_lblStat_2.BackColor = SystemColors.Control;
			_lblStat_2.Cursor = Cursors.Default;
			_lblStat_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblStat_2.ForeColor = SystemColors.ControlText;
			lblStat.SetIndex(_lblStat_2, 2);
			_lblStat_2.Location = new Point(128, 48);
			_lblStat_2.Name = "_lblStat_2";
			_lblStat_2.RightToLeft = RightToLeft.No;
			_lblStat_2.Size = new Size(13, 14);
			_lblStat_2.TabIndex = 21;
			_lblStat_2.Text = "0";
			// 
			// _lblStat_1
			// 
			_lblStat_1.AutoSize = true;
			_lblStat_1.BackColor = SystemColors.Control;
			_lblStat_1.Cursor = Cursors.Default;
			_lblStat_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblStat_1.ForeColor = SystemColors.ControlText;
			lblStat.SetIndex(_lblStat_1, 1);
			_lblStat_1.Location = new Point(128, 32);
			_lblStat_1.Name = "_lblStat_1";
			_lblStat_1.RightToLeft = RightToLeft.No;
			_lblStat_1.Size = new Size(13, 14);
			_lblStat_1.TabIndex = 20;
			_lblStat_1.Text = "0";
			// 
			// _lblStat_0
			// 
			_lblStat_0.AutoSize = true;
			_lblStat_0.BackColor = SystemColors.Control;
			_lblStat_0.Cursor = Cursors.Default;
			_lblStat_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblStat_0.ForeColor = SystemColors.ControlText;
			lblStat.SetIndex(_lblStat_0, 0);
			_lblStat_0.Location = new Point(128, 16);
			_lblStat_0.Name = "_lblStat_0";
			_lblStat_0.RightToLeft = RightToLeft.No;
			_lblStat_0.Size = new Size(13, 14);
			_lblStat_0.TabIndex = 19;
			_lblStat_0.Text = "0";
			// 
			// Label6
			// 
			Label6.AutoSize = true;
			Label6.BackColor = SystemColors.Control;
			Label6.Cursor = Cursors.Default;
			Label6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label6.ForeColor = SystemColors.ControlText;
			Label6.Location = new Point(264, 24);
			Label6.Name = "Label6";
			Label6.RightToLeft = RightToLeft.No;
			Label6.Size = new Size(64, 14);
			Label6.TabIndex = 18;
			Label6.Text = "% Complete";
			// 
			// Label1
			// 
			Label1.AutoSize = true;
			Label1.BackColor = SystemColors.Control;
			Label1.Cursor = Cursors.Default;
			Label1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.ForeColor = SystemColors.ControlText;
			Label1.Location = new Point(8, 64);
			Label1.Name = "Label1";
			Label1.RightToLeft = RightToLeft.No;
			Label1.Size = new Size(114, 14);
			Label1.TabIndex = 17;
			Label1.Text = "Trunking Frequencies:";
			// 
			// Label5
			// 
			Label5.AutoSize = true;
			Label5.BackColor = SystemColors.Control;
			Label5.Cursor = Cursors.Default;
			Label5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label5.ForeColor = SystemColors.ControlText;
			Label5.Location = new Point(67, 48);
			Label5.Name = "Label5";
			Label5.RightToLeft = RightToLeft.No;
			Label5.Size = new Size(55, 14);
			Label5.TabIndex = 15;
			Label5.Text = "Channels:";
			// 
			// Label4
			// 
			Label4.AutoSize = true;
			Label4.BackColor = SystemColors.Control;
			Label4.Cursor = Cursors.Default;
			Label4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label4.ForeColor = SystemColors.ControlText;
			Label4.Location = new Point(42, 32);
			Label4.Name = "Label4";
			Label4.RightToLeft = RightToLeft.No;
			Label4.Size = new Size(83, 14);
			Label4.TabIndex = 14;
			Label4.Text = "Sites && Groups:";
			// 
			// Label3
			// 
			Label3.AutoSize = true;
			Label3.BackColor = SystemColors.Control;
			Label3.Cursor = Cursors.Default;
			Label3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label3.ForeColor = SystemColors.ControlText;
			Label3.Location = new Point(72, 16);
			Label3.Name = "Label3";
			Label3.RightToLeft = RightToLeft.No;
			Label3.Size = new Size(52, 14);
			Label3.TabIndex = 13;
			Label3.Text = "Systems:";
			// 
			// Frame2
			// 
			Frame2.BackColor = SystemColors.Control;
			Frame2.Controls.Add(cmdClearAll);
			Frame2.Controls.Add(cmdSelectAll);
			Frame2.Controls.Add(treeview);
			Frame2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame2.ForeColor = SystemColors.ControlText;
			Frame2.Location = new Point(8, 96);
			Frame2.Name = "Frame2";
			Frame2.RightToLeft = RightToLeft.No;
			Frame2.Size = new Size(521, 257);
			Frame2.TabIndex = 4;
			Frame2.TabStop = false;
			Frame2.Text = "2. Choose which systems, sites && groups you want to import";
			// 
			// cmdClearAll
			// 
			cmdClearAll.BackColor = SystemColors.Control;
			cmdClearAll.Cursor = Cursors.Default;
			cmdClearAll.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClearAll.ForeColor = SystemColors.ControlText;
			cmdClearAll.Location = new Point(96, 224);
			cmdClearAll.Name = "cmdClearAll";
			cmdClearAll.RightToLeft = RightToLeft.No;
			cmdClearAll.Size = new Size(73, 25);
			cmdClearAll.TabIndex = 10;
			cmdClearAll.Text = "Cl&ear All";
			cmdClearAll.UseVisualStyleBackColor = true;
			// 
			// cmdSelectAll
			// 
			cmdSelectAll.BackColor = SystemColors.Control;
			cmdSelectAll.Cursor = Cursors.Default;
			cmdSelectAll.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdSelectAll.ForeColor = SystemColors.ControlText;
			cmdSelectAll.Location = new Point(8, 224);
			cmdSelectAll.Name = "cmdSelectAll";
			cmdSelectAll.RightToLeft = RightToLeft.No;
			cmdSelectAll.Size = new Size(73, 25);
			cmdSelectAll.TabIndex = 9;
			cmdSelectAll.Text = "Sele&ct  All";
			cmdSelectAll.UseVisualStyleBackColor = true;
			// 
			// treeview
			// 
			treeview.BorderStyle = BorderStyle.None;
			treeview.CheckBoxes = true;
			treeview.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			treeview.HideSelection = false;
			treeview.HotTracking = true;
			treeview.Indent = 59;
			treeview.LabelEdit = true;
			treeview.Location = new Point(8, 16);
			treeview.Name = "treeview";
			treeview.Size = new Size(505, 201);
			treeview.TabIndex = 12;
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(cmdChooseFile);
			Frame1.Controls.Add(Label2);
			Frame1.Controls.Add(lblFileName);
			Frame1.Controls.Add(label55);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(8, 8);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(521, 81);
			Frame1.TabIndex = 0;
			Frame1.TabStop = false;
			Frame1.Text = "1. Choose the file you wish to import";
			// 
			// cmdChooseFile
			// 
			cmdChooseFile.BackColor = SystemColors.Control;
			cmdChooseFile.Cursor = Cursors.Default;
			cmdChooseFile.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdChooseFile.ForeColor = SystemColors.ControlText;
			cmdChooseFile.Location = new Point(424, 48);
			cmdChooseFile.Name = "cmdChooseFile";
			cmdChooseFile.RightToLeft = RightToLeft.No;
			cmdChooseFile.Size = new Size(89, 25);
			cmdChooseFile.TabIndex = 3;
			cmdChooseFile.Text = "&Open...";
			cmdChooseFile.UseVisualStyleBackColor = true;
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(8, 56);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(298, 14);
			Label2.TabIndex = 5;
			Label2.Text = "Supported File Formats: FreeSCAN996 .03+, FreeSCAN .08+";
			// 
			// lblFileName
			// 
			lblFileName.AutoSize = true;
			lblFileName.BackColor = SystemColors.Control;
			lblFileName.Cursor = Cursors.Default;
			lblFileName.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblFileName.ForeColor = SystemColors.ControlText;
			lblFileName.Location = new Point(16, 32);
			lblFileName.Name = "lblFileName";
			lblFileName.RightToLeft = RightToLeft.No;
			lblFileName.Size = new Size(40, 14);
			lblFileName.TabIndex = 2;
			lblFileName.Text = "(None)";
			// 
			// label55
			// 
			label55.AutoSize = true;
			label55.BackColor = SystemColors.Control;
			label55.Cursor = Cursors.Default;
			label55.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			label55.ForeColor = SystemColors.ControlText;
			label55.Location = new Point(8, 16);
			label55.Name = "label55";
			label55.RightToLeft = RightToLeft.No;
			label55.Size = new Size(71, 14);
			label55.TabIndex = 1;
			label55.Text = "Selected File:";
			// 
			// CommonDialogOpen
			// 
			CommonDialogOpen.Title = "Open...";
			// 
			// OpenFileDialog1
			// 
			OpenFileDialog1.FileName = "OpenFileDialog1";
			// 
			// frmImport
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(538, 502);
			Controls.Add(cmdClose);
			Controls.Add(Frame3);
			Controls.Add(Frame2);
			Controls.Add(Frame1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 29);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmImport";
			RightToLeft = RightToLeft.No;
			Text = "Import";
			Frame3.ResumeLayout(false);
			Frame3.PerformLayout();
			Frame2.ResumeLayout(false);
			Frame1.ResumeLayout(false);
			Frame1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)lblStat).EndInit();
			Activated += new EventHandler(frmImport_Activated);
			Load += new EventHandler(frmImport_Load);
			FormClosing += new FormClosingEventHandler(frmImport_FormClosing);
			ResumeLayout(false);

		}
		internal OpenFileDialog OpenFileDialog1;
		#endregion
	}
}