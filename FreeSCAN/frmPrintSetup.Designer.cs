using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmPrintSetup
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmPrintSetup() : base()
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
		public Button cmdCheckAll;
		public Button cmdClearAll;
		public Button cmdCheckSel;
		public Button cmdRedrawTree;
		public TreeView treeSystems;
		public GroupBox Frame1;
		public Button cmdPrint;
		public Button cmdPreview;
		public TabPage _SSTab1_TabPage0;
		public TabPage _SSTab1_TabPage1;
		public TabControl SSTab1;
		public FontDialog CommonDialogFont;
		public PrintDialog CommonDialogPrint;
		public Button cmdClose;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label4;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label9;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Line1;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Line2;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Line3;
		public Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray cmbRange;
		public Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray lstMargin;
		public Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray mnuConvSel;
		public Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray mnuTrunkSel;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optRange;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optSummary;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			Label Label1;
			Label Label2;
			Label Label5;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmPrintSetup));
			ToolTip1 = new ToolTip(components);
			cmdResetDefaykt = new Button();
			cmdResetDefaykt.Click += new EventHandler(cmdResetDefaykt_Click);
			cmdSaveDefaultLayout = new Button();
			cmdSaveDefaultLayout.Click += new EventHandler(cmdSaveDefaultLayout_Click);
			SSTab1 = new TabControl();
			_SSTab1_TabPage0 = new TabPage();
			Frame1 = new GroupBox();
			chkTrunk = new CheckBox();
			chkPrintSys = new CheckBox();
			chkPrintSummary = new CheckBox();
			chkPrintQKSummary = new CheckBox();
			cmdPrintHTML = new Button();
			cmdPrintHTML.Click += new EventHandler(cmdPrintHTML_Click);
			cmdPageSetup = new Button();
			cmdPageSetup.Click += new EventHandler(cmdPageSetup_Click);
			cmdPrint = new Button();
			cmdPrint.Click += new EventHandler(cmdPrint_Click);
			cmdPreview = new Button();
			cmdPreview.Click += new EventHandler(cmdPreview_Click);
			cmdCheckAll = new Button();
			cmdCheckAll.Click += new EventHandler(cmdCheckAll_Click);
			cmdClearAll = new Button();
			cmdClearAll.Click += new EventHandler(cmdClearAll_Click);
			cmdCheckSel = new Button();
			cmdRedrawTree = new Button();
			cmdRedrawTree.Click += new EventHandler(cmdRedrawTree_Click);
			treeSystems = new TreeView();
			treeSystems.AfterCheck += new TreeViewEventHandler(treeSystems_AfterCheck);
			_SSTab1_TabPage1 = new TabPage();
			Frame2 = new GroupBox();
			prerender = new WebBrowser();
			lstTGID = new CheckedListBox();
			lstConv = new CheckedListBox();
			cmdRecallDEfault = new Button();
			cmdRecallDEfault.Click += new EventHandler(cmdRecallDEfault_Click);
			cmdFontChoose = new Button();
			cmdFontChoose.Click += new EventHandler(cmdFontChoose_Click);
			CommonDialogFont = new FontDialog();
			CommonDialogPrint = new PrintDialog();
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			Label4 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Label9 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Line1 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Line2 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Line3 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			cmbRange = new Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray(components);
			lstMargin = new Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray(components);
			mnuConvSel = new Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray(components);
			mnuTrunkSel = new Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray(components);
			optRange = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			optSummary = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			FontDialog1 = new FontDialog();
			Label1 = new Label();
			Label2 = new Label();
			Label5 = new Label();
			SSTab1.SuspendLayout();
			_SSTab1_TabPage0.SuspendLayout();
			Frame1.SuspendLayout();
			_SSTab1_TabPage1.SuspendLayout();
			Frame2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)Label4).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label9).BeginInit();
			((System.ComponentModel.ISupportInitialize)Line1).BeginInit();
			((System.ComponentModel.ISupportInitialize)Line2).BeginInit();
			((System.ComponentModel.ISupportInitialize)Line3).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmbRange).BeginInit();
			((System.ComponentModel.ISupportInitialize)lstMargin).BeginInit();
			((System.ComponentModel.ISupportInitialize)mnuConvSel).BeginInit();
			((System.ComponentModel.ISupportInitialize)mnuTrunkSel).BeginInit();
			((System.ComponentModel.ISupportInitialize)optRange).BeginInit();
			((System.ComponentModel.ISupportInitialize)optSummary).BeginInit();
			SuspendLayout();
			// 
			// Label1
			// 
			Label1.AutoSize = true;
			Label1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.Location = new Point(10, 16);
			Label1.Name = "Label1";
			Label1.Size = new Size(179, 13);
			Label1.TabIndex = 61;
			Label1.Text = "Select which fields you want printed.";
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.Location = new Point(10, 37);
			Label2.Name = "Label2";
			Label2.Size = new Size(161, 13);
			Label2.TabIndex = 62;
			Label2.Text = "Conventional Channel Properties";
			// 
			// Label5
			// 
			Label5.AutoSize = true;
			Label5.Location = new Point(231, 37);
			Label5.Name = "Label5";
			Label5.Size = new Size(83, 13);
			Label5.TabIndex = 63;
			Label5.Text = "TGID Properties";
			// 
			// cmdResetDefaykt
			// 
			cmdResetDefaykt.BackColor = SystemColors.Control;
			cmdResetDefaykt.Cursor = Cursors.Default;
			cmdResetDefaykt.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdResetDefaykt.ForeColor = SystemColors.ControlText;
			cmdResetDefaykt.Location = new Point(466, 102);
			cmdResetDefaykt.Name = "cmdResetDefaykt";
			cmdResetDefaykt.RightToLeft = RightToLeft.No;
			cmdResetDefaykt.Size = new Size(102, 26);
			cmdResetDefaykt.TabIndex = 34;
			cmdResetDefaykt.Text = "&Set Automatically";
			ToolTip1.SetToolTip(cmdResetDefaykt, "Choosing this option will reset field & font selection.");
			cmdResetDefaykt.UseVisualStyleBackColor = true;
			// 
			// cmdSaveDefaultLayout
			// 
			cmdSaveDefaultLayout.BackColor = SystemColors.Control;
			cmdSaveDefaultLayout.Cursor = Cursors.Default;
			cmdSaveDefaultLayout.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdSaveDefaultLayout.ForeColor = SystemColors.ControlText;
			cmdSaveDefaultLayout.Location = new Point(466, 15);
			cmdSaveDefaultLayout.Name = "cmdSaveDefaultLayout";
			cmdSaveDefaultLayout.RightToLeft = RightToLeft.No;
			cmdSaveDefaultLayout.Size = new Size(101, 26);
			cmdSaveDefaultLayout.TabIndex = 36;
			cmdSaveDefaultLayout.Text = "Save as &Default";
			ToolTip1.SetToolTip(cmdSaveDefaultLayout, "Save as default. Next time you load FreeSCAN, the currently selected settings wil" + "l be used.");
			cmdSaveDefaultLayout.UseVisualStyleBackColor = true;
			// 
			// SSTab1
			// 
			SSTab1.Controls.Add(_SSTab1_TabPage0);
			SSTab1.Controls.Add(_SSTab1_TabPage1);
			SSTab1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			SSTab1.ItemSize = new Size(42, 18);
			SSTab1.Location = new Point(4, 7);
			SSTab1.Name = "SSTab1";
			SSTab1.SelectedIndex = 0;
			SSTab1.Size = new Size(593, 443);
			SSTab1.TabIndex = 1;
			// 
			// _SSTab1_TabPage0
			// 
			_SSTab1_TabPage0.Controls.Add(Frame1);
			_SSTab1_TabPage0.Location = new Point(4, 22);
			_SSTab1_TabPage0.Name = "_SSTab1_TabPage0";
			_SSTab1_TabPage0.Size = new Size(585, 417);
			_SSTab1_TabPage0.TabIndex = 0;
			_SSTab1_TabPage0.Text = "Print";
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(chkTrunk);
			Frame1.Controls.Add(chkPrintSys);
			Frame1.Controls.Add(chkPrintSummary);
			Frame1.Controls.Add(chkPrintQKSummary);
			Frame1.Controls.Add(cmdPrintHTML);
			Frame1.Controls.Add(cmdPageSetup);
			Frame1.Controls.Add(cmdPrint);
			Frame1.Controls.Add(cmdPreview);
			Frame1.Controls.Add(cmdCheckAll);
			Frame1.Controls.Add(cmdClearAll);
			Frame1.Controls.Add(cmdCheckSel);
			Frame1.Controls.Add(cmdRedrawTree);
			Frame1.Controls.Add(treeSystems);
			Frame1.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(3, 5);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(577, 398);
			Frame1.TabIndex = 2;
			Frame1.TabStop = false;
			Frame1.Text = "Select what you want to print";
			// 
			// chkTrunk
			// 
			chkTrunk.AutoSize = true;
			chkTrunk.Checked = true;
			chkTrunk.CheckState = CheckState.Checked;
			chkTrunk.Location = new Point(286, 205);
			chkTrunk.Name = "chkTrunk";
			chkTrunk.Size = new Size(132, 17);
			chkTrunk.TabIndex = 64;
			chkTrunk.Text = "Print trunk frequencies";
			chkTrunk.UseVisualStyleBackColor = true;
			chkTrunk.Visible = false;
			// 
			// chkPrintSys
			// 
			chkPrintSys.AutoSize = true;
			chkPrintSys.Checked = true;
			chkPrintSys.CheckState = CheckState.Checked;
			chkPrintSys.Location = new Point(257, 182);
			chkPrintSys.Name = "chkPrintSys";
			chkPrintSys.Size = new Size(176, 17);
			chkPrintSys.TabIndex = 63;
			chkPrintSys.Text = "Print detailed system information";
			chkPrintSys.UseVisualStyleBackColor = true;
			// 
			// chkPrintSummary
			// 
			chkPrintSummary.AutoSize = true;
			chkPrintSummary.Checked = true;
			chkPrintSummary.CheckState = CheckState.Checked;
			chkPrintSummary.Location = new Point(257, 163);
			chkPrintSummary.Name = "chkPrintSummary";
			chkPrintSummary.Size = new Size(131, 17);
			chkPrintSummary.TabIndex = 62;
			chkPrintSummary.Text = "Print detailed summary";
			chkPrintSummary.UseVisualStyleBackColor = true;
			// 
			// chkPrintQKSummary
			// 
			chkPrintQKSummary.AutoSize = true;
			chkPrintQKSummary.Location = new Point(257, 144);
			chkPrintQKSummary.Name = "chkPrintQKSummary";
			chkPrintQKSummary.Size = new Size(145, 17);
			chkPrintQKSummary.TabIndex = 61;
			chkPrintQKSummary.Text = "Print Quick Key Summary";
			chkPrintQKSummary.UseVisualStyleBackColor = true;
			// 
			// cmdPrintHTML
			// 
			cmdPrintHTML.BackColor = SystemColors.Control;
			cmdPrintHTML.Cursor = Cursors.Default;
			cmdPrintHTML.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdPrintHTML.ForeColor = SystemColors.ControlText;
			cmdPrintHTML.Location = new Point(451, 112);
			cmdPrintHTML.Name = "cmdPrintHTML";
			cmdPrintHTML.RightToLeft = RightToLeft.No;
			cmdPrintHTML.Size = new Size(118, 23);
			cmdPrintHTML.TabIndex = 60;
			cmdPrintHTML.Text = "Print to &HTML...";
			cmdPrintHTML.UseVisualStyleBackColor = true;
			// 
			// cmdPageSetup
			// 
			cmdPageSetup.BackColor = SystemColors.Control;
			cmdPageSetup.Cursor = Cursors.Default;
			cmdPageSetup.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdPageSetup.ForeColor = SystemColors.ControlText;
			cmdPageSetup.Location = new Point(450, 82);
			cmdPageSetup.Name = "cmdPageSetup";
			cmdPageSetup.RightToLeft = RightToLeft.No;
			cmdPageSetup.Size = new Size(118, 23);
			cmdPageSetup.TabIndex = 58;
			cmdPageSetup.Text = "Page Set&up...";
			cmdPageSetup.UseVisualStyleBackColor = true;
			// 
			// cmdPrint
			// 
			cmdPrint.BackColor = SystemColors.Control;
			cmdPrint.Cursor = Cursors.Default;
			cmdPrint.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			cmdPrint.ForeColor = SystemColors.ControlText;
			cmdPrint.Location = new Point(450, 20);
			cmdPrint.Name = "cmdPrint";
			cmdPrint.RightToLeft = RightToLeft.No;
			cmdPrint.Size = new Size(118, 23);
			cmdPrint.TabIndex = 19;
			cmdPrint.Text = "&Show Print Dialog";
			cmdPrint.UseVisualStyleBackColor = true;
			// 
			// cmdPreview
			// 
			cmdPreview.BackColor = SystemColors.Control;
			cmdPreview.Cursor = Cursors.Default;
			cmdPreview.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdPreview.ForeColor = SystemColors.ControlText;
			cmdPreview.Location = new Point(450, 50);
			cmdPreview.Name = "cmdPreview";
			cmdPreview.RightToLeft = RightToLeft.No;
			cmdPreview.Size = new Size(118, 23);
			cmdPreview.TabIndex = 18;
			cmdPreview.Text = "Pre&view...";
			cmdPreview.UseVisualStyleBackColor = true;
			// 
			// cmdCheckAll
			// 
			cmdCheckAll.BackColor = SystemColors.Control;
			cmdCheckAll.Cursor = Cursors.Default;
			cmdCheckAll.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCheckAll.ForeColor = SystemColors.ControlText;
			cmdCheckAll.Location = new Point(256, 22);
			cmdCheckAll.Name = "cmdCheckAll";
			cmdCheckAll.RightToLeft = RightToLeft.No;
			cmdCheckAll.Size = new Size(89, 23);
			cmdCheckAll.TabIndex = 7;
			cmdCheckAll.Text = "Select &All";
			cmdCheckAll.UseVisualStyleBackColor = true;
			// 
			// cmdClearAll
			// 
			cmdClearAll.BackColor = SystemColors.Control;
			cmdClearAll.Cursor = Cursors.Default;
			cmdClearAll.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClearAll.ForeColor = SystemColors.ControlText;
			cmdClearAll.Location = new Point(256, 52);
			cmdClearAll.Name = "cmdClearAll";
			cmdClearAll.RightToLeft = RightToLeft.No;
			cmdClearAll.Size = new Size(89, 23);
			cmdClearAll.TabIndex = 6;
			cmdClearAll.Text = "Select &None";
			cmdClearAll.UseVisualStyleBackColor = true;
			// 
			// cmdCheckSel
			// 
			cmdCheckSel.BackColor = SystemColors.Control;
			cmdCheckSel.Cursor = Cursors.Default;
			cmdCheckSel.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCheckSel.ForeColor = SystemColors.ControlText;
			cmdCheckSel.Location = new Point(256, 82);
			cmdCheckSel.Name = "cmdCheckSel";
			cmdCheckSel.RightToLeft = RightToLeft.No;
			cmdCheckSel.Size = new Size(89, 23);
			cmdCheckSel.TabIndex = 5;
			cmdCheckSel.Text = "Select &Current";
			cmdCheckSel.UseVisualStyleBackColor = true;
			cmdCheckSel.Visible = false;
			// 
			// cmdRedrawTree
			// 
			cmdRedrawTree.BackColor = SystemColors.Control;
			cmdRedrawTree.Cursor = Cursors.Default;
			cmdRedrawTree.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			cmdRedrawTree.ForeColor = SystemColors.ControlText;
			cmdRedrawTree.Location = new Point(256, 111);
			cmdRedrawTree.Name = "cmdRedrawTree";
			cmdRedrawTree.RightToLeft = RightToLeft.No;
			cmdRedrawTree.Size = new Size(89, 23);
			cmdRedrawTree.TabIndex = 3;
			cmdRedrawTree.Text = "&Refresh";
			cmdRedrawTree.UseVisualStyleBackColor = true;
			cmdRedrawTree.Visible = false;
			// 
			// treeSystems
			// 
			treeSystems.CheckBoxes = true;
			treeSystems.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			treeSystems.HideSelection = false;
			treeSystems.HotTracking = true;
			treeSystems.Indent = 21;
			treeSystems.Location = new Point(8, 15);
			treeSystems.Name = "treeSystems";
			treeSystems.Size = new Size(233, 369);
			treeSystems.TabIndex = 8;
			// 
			// _SSTab1_TabPage1
			// 
			_SSTab1_TabPage1.Controls.Add(Frame2);
			_SSTab1_TabPage1.Location = new Point(4, 22);
			_SSTab1_TabPage1.Name = "_SSTab1_TabPage1";
			_SSTab1_TabPage1.Size = new Size(585, 417);
			_SSTab1_TabPage1.TabIndex = 1;
			_SSTab1_TabPage1.Text = "Customize Layout";
			// 
			// Frame2
			// 
			Frame2.BackColor = SystemColors.Control;
			Frame2.Controls.Add(prerender);
			Frame2.Controls.Add(Label5);
			Frame2.Controls.Add(Label2);
			Frame2.Controls.Add(Label1);
			Frame2.Controls.Add(lstTGID);
			Frame2.Controls.Add(lstConv);
			Frame2.Controls.Add(cmdSaveDefaultLayout);
			Frame2.Controls.Add(cmdRecallDEfault);
			Frame2.Controls.Add(cmdResetDefaykt);
			Frame2.Controls.Add(cmdFontChoose);
			Frame2.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame2.ForeColor = SystemColors.ControlText;
			Frame2.Location = new Point(4, 5);
			Frame2.Name = "Frame2";
			Frame2.RightToLeft = RightToLeft.No;
			Frame2.Size = new Size(576, 387);
			Frame2.TabIndex = 30;
			Frame2.TabStop = false;
			Frame2.Text = "Layout Options";
			// 
			// prerender
			// 
			prerender.Location = new Point(496, 135);
			prerender.MinimumSize = new Size(20, 19);
			prerender.Name = "prerender";
			prerender.Size = new Size(44, 20);
			prerender.TabIndex = 0;
			prerender.Visible = false;
			// 
			// lstTGID
			// 
			lstTGID.FormattingEnabled = true;
			lstTGID.Location = new Point(232, 52);
			lstTGID.Name = "lstTGID";
			lstTGID.Size = new Size(187, 244);
			lstTGID.TabIndex = 60;
			lstTGID.ThreeDCheckBoxes = true;
			// 
			// lstConv
			// 
			lstConv.FormattingEnabled = true;
			lstConv.Location = new Point(10, 52);
			lstConv.Name = "lstConv";
			lstConv.Size = new Size(187, 244);
			lstConv.TabIndex = 59;
			lstConv.ThreeDCheckBoxes = true;
			// 
			// cmdRecallDEfault
			// 
			cmdRecallDEfault.BackColor = SystemColors.Control;
			cmdRecallDEfault.Cursor = Cursors.Default;
			cmdRecallDEfault.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdRecallDEfault.ForeColor = SystemColors.ControlText;
			cmdRecallDEfault.Location = new Point(466, 44);
			cmdRecallDEfault.Name = "cmdRecallDEfault";
			cmdRecallDEfault.RightToLeft = RightToLeft.No;
			cmdRecallDEfault.Size = new Size(100, 26);
			cmdRecallDEfault.TabIndex = 35;
			cmdRecallDEfault.Text = "Load Default";
			cmdRecallDEfault.UseVisualStyleBackColor = true;
			// 
			// cmdFontChoose
			// 
			cmdFontChoose.BackColor = SystemColors.Control;
			cmdFontChoose.Cursor = Cursors.Default;
			cmdFontChoose.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdFontChoose.ForeColor = SystemColors.ControlText;
			cmdFontChoose.Location = new Point(466, 73);
			cmdFontChoose.Name = "cmdFontChoose";
			cmdFontChoose.RightToLeft = RightToLeft.No;
			cmdFontChoose.Size = new Size(102, 26);
			cmdFontChoose.TabIndex = 33;
			cmdFontChoose.Text = "&Font...";
			cmdFontChoose.UseVisualStyleBackColor = true;
			// 
			// cmdClose
			// 
			cmdClose.BackColor = SystemColors.Control;
			cmdClose.Cursor = Cursors.Default;
			cmdClose.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClose.ForeColor = SystemColors.ControlText;
			cmdClose.Location = new Point(494, 455);
			cmdClose.Name = "cmdClose";
			cmdClose.RightToLeft = RightToLeft.No;
			cmdClose.Size = new Size(97, 26);
			cmdClose.TabIndex = 0;
			cmdClose.Text = "C&lose";
			cmdClose.UseVisualStyleBackColor = true;
			// 
			// frmPrintSetup
			// 
			AutoScaleDimensions = new SizeF(6.0f, 13.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(605, 487);
			Controls.Add(SSTab1);
			Controls.Add(cmdClose);
			Cursor = Cursors.Default;
			Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(10, 29);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmPrintSetup";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Print";
			SSTab1.ResumeLayout(false);
			_SSTab1_TabPage0.ResumeLayout(false);
			Frame1.ResumeLayout(false);
			Frame1.PerformLayout();
			_SSTab1_TabPage1.ResumeLayout(false);
			Frame2.ResumeLayout(false);
			Frame2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)Label4).EndInit();
			((System.ComponentModel.ISupportInitialize)Label9).EndInit();
			((System.ComponentModel.ISupportInitialize)Line1).EndInit();
			((System.ComponentModel.ISupportInitialize)Line2).EndInit();
			((System.ComponentModel.ISupportInitialize)Line3).EndInit();
			((System.ComponentModel.ISupportInitialize)cmbRange).EndInit();
			((System.ComponentModel.ISupportInitialize)lstMargin).EndInit();
			((System.ComponentModel.ISupportInitialize)mnuConvSel).EndInit();
			((System.ComponentModel.ISupportInitialize)mnuTrunkSel).EndInit();
			((System.ComponentModel.ISupportInitialize)optRange).EndInit();
			((System.ComponentModel.ISupportInitialize)optSummary).EndInit();
			Load += new EventHandler(frmPrintSetup_Load);
			FormClosed += new FormClosedEventHandler(frmPrintSetup_FormClosed);
			ResumeLayout(false);

		}
		internal FontDialog FontDialog1;
		internal WebBrowser prerender;
		public Button cmdPageSetup;
		public GroupBox Frame2;
		internal CheckedListBox lstTGID;
		internal CheckedListBox lstConv;
		public Button cmdSaveDefaultLayout;
		public Button cmdRecallDEfault;
		public Button cmdResetDefaykt;
		public Button cmdFontChoose;
		public Button cmdPrintHTML;
		internal CheckBox chkPrintSys;
		internal CheckBox chkPrintSummary;
		internal CheckBox chkPrintQKSummary;
		internal CheckBox chkTrunk;
		#endregion
	}
}