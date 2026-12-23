using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmQKEdit
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmQKEdit() : base()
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
		public Button cmdReadScan;
		public Button cmdClose;
		public Button cmdReset;
		public Button cmdeNuke;
		public ProgressBar prgMem;
		public Label lblFreeSys;
		public Label lblMem;
		public Label Label2;
		public GroupBox Frame1;
		public CheckedListBox lstSystems;
		public Label Label1;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmQKEdit));
			ToolTip1 = new ToolTip(components);
			cmdReadScan = new Button();
			cmdReadScan.Click += new EventHandler(cmdReadScan_Click);
			Frame1 = new GroupBox();
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			cmdReset = new Button();
			cmdReset.Click += new EventHandler(cmdReset_Click);
			cmdeNuke = new Button();
			cmdeNuke.Click += new EventHandler(cmdeNuke_Click);
			prgMem = new ProgressBar();
			lblFreeSys = new Label();
			lblMem = new Label();
			Label2 = new Label();
			lstSystems = new CheckedListBox();
			Label1 = new Label();
			Frame1.SuspendLayout();
			SuspendLayout();
			// 
			// cmdReadScan
			// 
			cmdReadScan.BackColor = SystemColors.Control;
			cmdReadScan.Cursor = Cursors.Default;
			cmdReadScan.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdReadScan.ForeColor = SystemColors.ControlText;
			cmdReadScan.Location = new Point(248, 228);
			cmdReadScan.Name = "cmdReadScan";
			cmdReadScan.RightToLeft = RightToLeft.No;
			cmdReadScan.Size = new Size(145, 25);
			cmdReadScan.TabIndex = 9;
			cmdReadScan.Text = "&Read Scanner";
			cmdReadScan.UseVisualStyleBackColor = true;
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(cmdClose);
			Frame1.Controls.Add(cmdReset);
			Frame1.Controls.Add(cmdeNuke);
			Frame1.Controls.Add(prgMem);
			Frame1.Controls.Add(lblFreeSys);
			Frame1.Controls.Add(lblMem);
			Frame1.Controls.Add(Label2);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(16, 256);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(377, 161);
			Frame1.TabIndex = 2;
			Frame1.TabStop = false;
			Frame1.Text = "Scanner Memory";
			// 
			// cmdClose
			// 
			cmdClose.BackColor = SystemColors.Control;
			cmdClose.Cursor = Cursors.Default;
			cmdClose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClose.ForeColor = SystemColors.ControlText;
			cmdClose.Location = new Point(272, 124);
			cmdClose.Name = "cmdClose";
			cmdClose.RightToLeft = RightToLeft.No;
			cmdClose.Size = new Size(93, 25);
			cmdClose.TabIndex = 10;
			cmdClose.Text = "C&lose";
			cmdClose.UseVisualStyleBackColor = true;
			// 
			// cmdReset
			// 
			cmdReset.BackColor = SystemColors.Control;
			cmdReset.Cursor = Cursors.Default;
			cmdReset.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdReset.ForeColor = SystemColors.ControlText;
			cmdReset.Location = new Point(12, 124);
			cmdReset.Name = "cmdReset";
			cmdReset.RightToLeft = RightToLeft.No;
			cmdReset.Size = new Size(129, 25);
			cmdReset.TabIndex = 8;
			cmdReset.Text = "&Reset All Memory...";
			cmdReset.UseVisualStyleBackColor = true;
			// 
			// cmdeNuke
			// 
			cmdeNuke.BackColor = SystemColors.Control;
			cmdeNuke.Cursor = Cursors.Default;
			cmdeNuke.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdeNuke.ForeColor = SystemColors.ControlText;
			cmdeNuke.Location = new Point(12, 88);
			cmdeNuke.Name = "cmdeNuke";
			cmdeNuke.RightToLeft = RightToLeft.No;
			cmdeNuke.Size = new Size(129, 25);
			cmdeNuke.TabIndex = 7;
			cmdeNuke.Text = "&Nuke Selected Systems";
			cmdeNuke.UseVisualStyleBackColor = true;
			// 
			// prgMem
			// 
			prgMem.Location = new Point(24, 40);
			prgMem.Name = "prgMem";
			prgMem.Size = new Size(105, 17);
			prgMem.TabIndex = 4;
			// 
			// lblFreeSys
			// 
			lblFreeSys.AutoSize = true;
			lblFreeSys.BackColor = SystemColors.Control;
			lblFreeSys.Cursor = Cursors.Default;
			lblFreeSys.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblFreeSys.ForeColor = SystemColors.ControlText;
			lblFreeSys.Location = new Point(152, 40);
			lblFreeSys.Name = "lblFreeSys";
			lblFreeSys.RightToLeft = RightToLeft.No;
			lblFreeSys.Size = new Size(83, 14);
			lblFreeSys.TabIndex = 6;
			lblFreeSys.Text = "0 Free Systems";
			// 
			// lblMem
			// 
			lblMem.AutoSize = true;
			lblMem.BackColor = SystemColors.Control;
			lblMem.Cursor = Cursors.Default;
			lblMem.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblMem.ForeColor = SystemColors.ControlText;
			lblMem.Location = new Point(56, 56);
			lblMem.Name = "lblMem";
			lblMem.RightToLeft = RightToLeft.No;
			lblMem.Size = new Size(42, 14);
			lblMem.TabIndex = 5;
			lblMem.Text = "0% Full";
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(56, 24);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(45, 14);
			Label2.TabIndex = 3;
			Label2.Text = "Memory";
			// 
			// lstSystems
			// 
			lstSystems.BackColor = SystemColors.Window;
			lstSystems.Cursor = Cursors.Default;
			lstSystems.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lstSystems.ForeColor = SystemColors.WindowText;
			lstSystems.Location = new Point(16, 24);
			lstSystems.Name = "lstSystems";
			lstSystems.RightToLeft = RightToLeft.No;
			lstSystems.Size = new Size(377, 199);
			lstSystems.TabIndex = 0;
			// 
			// Label1
			// 
			Label1.AutoSize = true;
			Label1.BackColor = SystemColors.Control;
			Label1.Cursor = Cursors.Default;
			Label1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.ForeColor = SystemColors.ControlText;
			Label1.Location = new Point(16, 8);
			Label1.Name = "Label1";
			Label1.RightToLeft = RightToLeft.No;
			Label1.Size = new Size(138, 14);
			Label1.TabIndex = 1;
			Label1.Text = "Currently Loaded Systems:";
			// 
			// frmQKEdit
			// 
			AcceptButton = cmdReadScan;
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(409, 432);
			Controls.Add(cmdReadScan);
			Controls.Add(Frame1);
			Controls.Add(lstSystems);
			Controls.Add(Label1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 27);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmQKEdit";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterScreen;
			Text = "My Scanner Quick Editor";
			Frame1.ResumeLayout(false);
			Frame1.PerformLayout();
			ResumeLayout(false);
			PerformLayout();

		}
		#endregion
	}
}