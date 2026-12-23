using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmSplash
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmSplash() : base()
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
		public Timer Timer1;
		public Label slogan;
		public Panel Picture1;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSplash));
			ToolTip1 = new ToolTip(components);
			Picture1 = new Panel();
			Picture1.Click += new EventHandler(Picture1_Click);
			slogan = new Label();
			Timer1 = new Timer(components);
			Timer1.Tick += new EventHandler(Timer1_Tick);
			Picture1.SuspendLayout();
			SuspendLayout();
			// 
			// Picture1
			// 
			Picture1.BackColor = SystemColors.Control;
			Picture1.BackgroundImage = (Image)resources.GetObject("Picture1.BackgroundImage");
			Picture1.BorderStyle = BorderStyle.Fixed3D;
			Picture1.Controls.Add(slogan);
			Picture1.Cursor = Cursors.Default;
			Picture1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Picture1.ForeColor = SystemColors.ControlText;
			Picture1.Location = new Point(0, 0);
			Picture1.Name = "Picture1";
			Picture1.RightToLeft = RightToLeft.No;
			Picture1.Size = new Size(604, 304);
			Picture1.TabIndex = 0;
			Picture1.TabStop = true;
			// 
			// slogan
			// 
			slogan.BackColor = Color.Transparent;
			slogan.Cursor = Cursors.Default;
			slogan.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			slogan.ForeColor = Color.Black;
			slogan.Location = new Point(7, 97);
			slogan.Name = "slogan";
			slogan.RightToLeft = RightToLeft.No;
			slogan.Size = new Size(197, 67);
			slogan.TabIndex = 1;
			slogan.Text = "\"From My Parent's Base To Yours!\"";
			// 
			// Timer1
			// 
			Timer1.Enabled = true;
			Timer1.Interval = 1600;
			// 
			// frmSplash
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Window;
			ClientSize = new Size(602, 302);
			ControlBox = false;
			Controls.Add(Picture1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			KeyPreview = true;
			Location = new Point(17, 94);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmSplash";
			RightToLeft = RightToLeft.No;
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.CenterScreen;
			Picture1.ResumeLayout(false);
			KeyPress += new KeyPressEventHandler(frmSplash_KeyPress);
			Load += new EventHandler(frmSplash_Load);
			LostFocus += new EventHandler(frmSplash_LostFocus);
			ResumeLayout(false);

		}
		#endregion
	}
}