using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmPrintWait
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmPrintWait() : base()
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
		public Button cmdAbort;
		public Label lblPage;
		public Label Label1;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			var resources = new System.Resources.ResourceManager(typeof(frmPrintWait));
			components = new System.ComponentModel.Container();
			ToolTip1 = new ToolTip(components);
			cmdAbort = new Button();
			cmdAbort.Click += new EventHandler(cmdAbort_Click);
			lblPage = new Label();
			Label1 = new Label();
			SuspendLayout();
			ToolTip1.Active = true;
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Text = "Please Wait...";
			ClientSize = new Size(174, 74);
			Location = new Point(3, 22);
			Icon = (Icon)resources.GetObject("frmPrintWait.Icon");
			MaximizeBox = false;
			MinimizeBox = false;
			StartPosition = FormStartPosition.WindowsDefaultLocation;
			Font = new Font("Arial", 8f, FontStyle.Regular, GraphicsUnit.Point, 0);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ControlBox = true;
			Enabled = true;
			KeyPreview = false;
			Cursor = Cursors.Default;
			RightToLeft = RightToLeft.No;
			ShowInTaskbar = true;
			HelpButton = false;
			WindowState = FormWindowState.Normal;
			Name = "frmPrintWait";
			cmdAbort.TextAlign = ContentAlignment.MiddleCenter;
			cmdAbort.Text = "A&bort";
			cmdAbort.Size = new Size(69, 21);
			cmdAbort.Location = new Point(96, 40);
			cmdAbort.TabIndex = 2;
			cmdAbort.Font = new Font("Arial", 8f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAbort.BackColor = SystemColors.Control;
			cmdAbort.CausesValidation = true;
			cmdAbort.Enabled = true;
			cmdAbort.ForeColor = SystemColors.ControlText;
			cmdAbort.Cursor = Cursors.Default;
			cmdAbort.RightToLeft = RightToLeft.No;
			cmdAbort.TabStop = true;
			cmdAbort.Name = "cmdAbort";
			lblPage.Text = "lblPage";
			lblPage.Size = new Size(35, 13);
			lblPage.Location = new Point(84, 12);
			lblPage.TabIndex = 1;
			lblPage.Font = new Font("Arial", 8f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblPage.TextAlign = ContentAlignment.TopLeft;
			lblPage.BackColor = SystemColors.Control;
			lblPage.Enabled = true;
			lblPage.ForeColor = SystemColors.ControlText;
			lblPage.Cursor = Cursors.Default;
			lblPage.RightToLeft = RightToLeft.No;
			lblPage.UseMnemonic = true;
			lblPage.Visible = true;
			lblPage.AutoSize = true;
			lblPage.BorderStyle = BorderStyle.None;
			lblPage.Name = "lblPage";
			Label1.Text = "Printing Page:";
			Label1.Size = new Size(97, 17);
			Label1.Location = new Point(12, 12);
			Label1.TabIndex = 0;
			Label1.Font = new Font("Arial", 8f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.TextAlign = ContentAlignment.TopLeft;
			Label1.BackColor = SystemColors.Control;
			Label1.Enabled = true;
			Label1.ForeColor = SystemColors.ControlText;
			Label1.Cursor = Cursors.Default;
			Label1.RightToLeft = RightToLeft.No;
			Label1.UseMnemonic = true;
			Label1.Visible = true;
			Label1.AutoSize = false;
			Label1.BorderStyle = BorderStyle.None;
			Label1.Name = "Label1";
			Controls.Add(cmdAbort);
			Controls.Add(lblPage);
			Controls.Add(Label1);
			ResumeLayout(false);
			PerformLayout();
		}
		#endregion
	}
}