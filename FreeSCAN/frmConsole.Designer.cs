using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmConsole
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmConsole() : base()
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
		public ListBox lstErr;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmConsole));
			ToolTip1 = new ToolTip(components);
			lstErr = new ListBox();
			SuspendLayout();
			// 
			// lstErr
			// 
			lstErr.BackColor = SystemColors.Window;
			lstErr.CausesValidation = false;
			lstErr.Cursor = Cursors.Default;
			lstErr.Dock = DockStyle.Fill;
			lstErr.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lstErr.ForeColor = SystemColors.WindowText;
			lstErr.IntegralHeight = false;
			lstErr.ItemHeight = 14;
			lstErr.Location = new Point(0, 0);
			lstErr.Name = "lstErr";
			lstErr.RightToLeft = RightToLeft.No;
			lstErr.Size = new Size(336, 194);
			lstErr.TabIndex = 0;
			lstErr.TabStop = false;
			// 
			// frmConsole
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(336, 194);
			Controls.Add(lstErr);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(4, 25);
			Name = "frmConsole";
			RightToLeft = RightToLeft.No;
			Text = "Comm Log";
			ResumeLayout(false);

		}
		#endregion
	}
}