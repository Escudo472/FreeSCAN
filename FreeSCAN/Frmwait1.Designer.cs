using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmWaitXP
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmWaitXP() : base()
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
		public PictureBox Pic1;
		public PictureBox Pic0;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			var resources = new System.Resources.ResourceManager(typeof(frmWaitXP));
			components = new System.ComponentModel.Container();
			ToolTip1 = new ToolTip(components);
			Pic1 = new PictureBox();
			Pic0 = new PictureBox();
			SuspendLayout();
			ToolTip1.Active = true;
			BackColor = SystemColors.Window;
			FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Text = "Please wait...";
			ClientSize = new Size(194, 84);
			Location = new Point(3, 19);
			ForeColor = Color.White;
			MaximizeBox = false;
			MinimizeBox = false;
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.CenterScreen;
			Font = new Font("Arial", 8f, FontStyle.Regular, GraphicsUnit.Point, 0);
			AutoScaleMode = AutoScaleMode.Font;
			ControlBox = true;
			Enabled = true;
			KeyPreview = false;
			Cursor = Cursors.Default;
			RightToLeft = RightToLeft.No;
			HelpButton = false;
			WindowState = FormWindowState.Normal;
			Name = "frmWaitXP";
			Pic1.BackColor = Color.White;
			Pic1.ForeColor = Color.White;
			Pic1.Size = new Size(169, 97);
			Pic1.Location = new Point(0, 0);
			Pic1.Image = (Image)resources.GetObject("Pic1.Image");
			Pic1.TabIndex = 1;
			Pic1.Font = new Font("Arial", 8f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Pic1.Dock = DockStyle.None;
			Pic1.CausesValidation = true;
			Pic1.Enabled = true;
			Pic1.Cursor = Cursors.Default;
			Pic1.RightToLeft = RightToLeft.No;
			Pic1.TabStop = true;
			Pic1.Visible = true;
			Pic1.SizeMode = PictureBoxSizeMode.Normal;
			Pic1.BorderStyle = BorderStyle.None;
			Pic1.Name = "Pic1";
			Pic0.BackColor = Color.White;
			Pic0.ForeColor = Color.White;
			Pic0.Size = new Size(197, 89);
			Pic0.Location = new Point(0, 0);
			Pic0.Image = (Image)resources.GetObject("Pic0.Image");
			Pic0.TabIndex = 0;
			Pic0.Font = new Font("Arial", 8f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Pic0.Dock = DockStyle.None;
			Pic0.CausesValidation = true;
			Pic0.Enabled = true;
			Pic0.Cursor = Cursors.Default;
			Pic0.RightToLeft = RightToLeft.No;
			Pic0.TabStop = true;
			Pic0.Visible = true;
			Pic0.SizeMode = PictureBoxSizeMode.Normal;
			Pic0.BorderStyle = BorderStyle.None;
			Pic0.Name = "Pic0";
			Controls.Add(Pic1);
			Controls.Add(Pic0);
			ResumeLayout(false);
			PerformLayout();
		}
		#endregion
	}
}