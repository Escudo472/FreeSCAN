using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmCtlMini
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmCtlMini() : base()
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
		public Button cmdNothing;
		public Label _lblDisp_4;
		public Label _lblDisp_2;
		public Label _lblDisp_1;
		public Label _lblDisp_3;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblDisp;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			var resources = new System.Resources.ResourceManager(typeof(frmCtlMini));
			components = new System.ComponentModel.Container();
			ToolTip1 = new ToolTip(components);
			cmdNothing = new Button();
			_lblDisp_4 = new Label();
			_lblDisp_2 = new Label();
			_lblDisp_1 = new Label();
			_lblDisp_3 = new Label();
			lblDisp = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			SuspendLayout();
			ToolTip1.Active = true;
			((System.ComponentModel.ISupportInitialize)lblDisp).BeginInit();
			StartPosition = FormStartPosition.Manual;
			FormBorderStyle = FormBorderStyle.SizableToolWindow;
			Text = "Mini Status";
			ClientSize = new Size(114, 86);
			Location = new Point(4, 22);
			ControlBox = false;
			MaximizeBox = false;
			MinimizeBox = false;
			ShowInTaskbar = false;
			Font = new Font("Arial", 8f, FontStyle.Regular, GraphicsUnit.Point, 0);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			Enabled = true;
			KeyPreview = false;
			Cursor = Cursors.Default;
			RightToLeft = RightToLeft.No;
			HelpButton = false;
			WindowState = FormWindowState.Normal;
			Name = "frmCtlMini";
			cmdNothing.TextAlign = ContentAlignment.MiddleCenter;
			cmdNothing.BackColor = SystemColors.Control;
			cmdNothing.Text = "Command1";
			cmdNothing.Size = new Size(13, 16);
			cmdNothing.Location = new Point(9, 117);
			cmdNothing.TabIndex = 4;
			cmdNothing.Visible = false;
			cmdNothing.Font = new Font("Arial", 8f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdNothing.CausesValidation = true;
			cmdNothing.Enabled = true;
			cmdNothing.ForeColor = SystemColors.ControlText;
			cmdNothing.Cursor = Cursors.Default;
			cmdNothing.RightToLeft = RightToLeft.No;
			cmdNothing.TabStop = true;
			cmdNothing.Name = "cmdNothing";
			_lblDisp_4.Text = "Label3";
			_lblDisp_4.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_4.ForeColor = Color.Black;
			_lblDisp_4.Size = new Size(32, 14);
			_lblDisp_4.Location = new Point(3, 54);
			_lblDisp_4.TabIndex = 3;
			_lblDisp_4.TextAlign = ContentAlignment.TopLeft;
			_lblDisp_4.BackColor = Color.Transparent;
			_lblDisp_4.Enabled = true;
			_lblDisp_4.Cursor = Cursors.Default;
			_lblDisp_4.RightToLeft = RightToLeft.No;
			_lblDisp_4.UseMnemonic = true;
			_lblDisp_4.Visible = true;
			_lblDisp_4.AutoSize = true;
			_lblDisp_4.BorderStyle = BorderStyle.None;
			_lblDisp_4.Name = "_lblDisp_4";
			_lblDisp_2.Text = "Label3";
			_lblDisp_2.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_2.ForeColor = Color.Black;
			_lblDisp_2.Size = new Size(32, 14);
			_lblDisp_2.Location = new Point(3, 24);
			_lblDisp_2.TabIndex = 2;
			_lblDisp_2.TextAlign = ContentAlignment.TopLeft;
			_lblDisp_2.BackColor = Color.Transparent;
			_lblDisp_2.Enabled = true;
			_lblDisp_2.Cursor = Cursors.Default;
			_lblDisp_2.RightToLeft = RightToLeft.No;
			_lblDisp_2.UseMnemonic = true;
			_lblDisp_2.Visible = true;
			_lblDisp_2.AutoSize = true;
			_lblDisp_2.BorderStyle = BorderStyle.None;
			_lblDisp_2.Name = "_lblDisp_2";
			_lblDisp_1.Text = "Label3";
			_lblDisp_1.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_1.ForeColor = Color.Black;
			_lblDisp_1.Size = new Size(32, 14);
			_lblDisp_1.Location = new Point(3, 6);
			_lblDisp_1.TabIndex = 1;
			_lblDisp_1.TextAlign = ContentAlignment.TopLeft;
			_lblDisp_1.BackColor = Color.Transparent;
			_lblDisp_1.Enabled = true;
			_lblDisp_1.Cursor = Cursors.Default;
			_lblDisp_1.RightToLeft = RightToLeft.No;
			_lblDisp_1.UseMnemonic = true;
			_lblDisp_1.Visible = true;
			_lblDisp_1.AutoSize = true;
			_lblDisp_1.BorderStyle = BorderStyle.None;
			_lblDisp_1.Name = "_lblDisp_1";
			_lblDisp_3.Text = "Label3";
			_lblDisp_3.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblDisp_3.ForeColor = Color.Black;
			_lblDisp_3.Size = new Size(32, 14);
			_lblDisp_3.Location = new Point(3, 39);
			_lblDisp_3.TabIndex = 0;
			_lblDisp_3.TextAlign = ContentAlignment.TopLeft;
			_lblDisp_3.BackColor = Color.Transparent;
			_lblDisp_3.Enabled = true;
			_lblDisp_3.Cursor = Cursors.Default;
			_lblDisp_3.RightToLeft = RightToLeft.No;
			_lblDisp_3.UseMnemonic = true;
			_lblDisp_3.Visible = true;
			_lblDisp_3.AutoSize = true;
			_lblDisp_3.BorderStyle = BorderStyle.None;
			_lblDisp_3.Name = "_lblDisp_3";
			Controls.Add(cmdNothing);
			Controls.Add(_lblDisp_4);
			Controls.Add(_lblDisp_2);
			Controls.Add(_lblDisp_1);
			Controls.Add(_lblDisp_3);
			lblDisp.SetIndex(_lblDisp_4, 4);
			lblDisp.SetIndex(_lblDisp_2, 2);
			lblDisp.SetIndex(_lblDisp_1, 1);
			lblDisp.SetIndex(_lblDisp_3, 3);
			((System.ComponentModel.ISupportInitialize)lblDisp).EndInit();
			Load += new EventHandler(frmCtlMini_Load);
			ResumeLayout(false);
			PerformLayout();
		}
		#endregion
	}
}