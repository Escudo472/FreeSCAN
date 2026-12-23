using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmAbout
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmAbout() : base()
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
		public TextBox Text1;
		public Button cmdOK;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAbout));
			ToolTip1 = new ToolTip(components);
			Text1 = new TextBox();
			cmdOK = new Button();
			cmdOK.Click += new EventHandler(cmdOK_Click);
			Picture1 = new Panel();
			slogan = new Label();
			Picture1.SuspendLayout();
			SuspendLayout();
			// 
			// Text1
			// 
			Text1.AcceptsReturn = true;
			Text1.BackColor = SystemColors.Window;
			Text1.Cursor = Cursors.IBeam;
			Text1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Text1.ForeColor = SystemColors.WindowText;
			Text1.Location = new Point(22, 318);
			Text1.MaxLength = 0;
			Text1.Multiline = true;
			Text1.Name = "Text1";
			Text1.ReadOnly = true;
			Text1.RightToLeft = RightToLeft.No;
			Text1.ScrollBars = ScrollBars.Vertical;
			Text1.Size = new Size(511, 97);
			Text1.TabIndex = 2;
			Text1.Text = "Text1";
			// 
			// cmdOK
			// 
			cmdOK.BackColor = SystemColors.Control;
			cmdOK.Cursor = Cursors.Default;
			cmdOK.DialogResult = DialogResult.Cancel;
			cmdOK.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdOK.ForeColor = SystemColors.ControlText;
			cmdOK.Location = new Point(539, 320);
			cmdOK.Name = "cmdOK";
			cmdOK.RightToLeft = RightToLeft.No;
			cmdOK.Size = new Size(84, 23);
			cmdOK.TabIndex = 0;
			cmdOK.Text = "OK";
			cmdOK.UseVisualStyleBackColor = true;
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
			Picture1.Location = new Point(22, 11);
			Picture1.Name = "Picture1";
			Picture1.RightToLeft = RightToLeft.No;
			Picture1.Size = new Size(604, 304);
			Picture1.TabIndex = 3;
			Picture1.TabStop = true;
			// 
			// slogan
			// 
			slogan.BackColor = Color.Transparent;
			slogan.Cursor = Cursors.Default;
			slogan.Font = new Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			slogan.ForeColor = Color.Black;
			slogan.Location = new Point(3, 89);
			slogan.Name = "slogan";
			slogan.RightToLeft = RightToLeft.No;
			slogan.Size = new Size(197, 67);
			slogan.TabIndex = 2;
			slogan.Text = "\"From My Parent's Base To Yours!\"";
			// 
			// frmAbout
			// 
			AcceptButton = cmdOK;
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			CancelButton = cmdOK;
			ClientSize = new Size(664, 426);
			Controls.Add(Picture1);
			Controls.Add(Text1);
			Controls.Add(cmdOK);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(156, 129);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmAbout";
			RightToLeft = RightToLeft.No;
			ShowInTaskbar = false;
			StartPosition = FormStartPosition.CenterParent;
			Text = "About FreeSCAN";
			Picture1.ResumeLayout(false);
			Load += new EventHandler(frmAbout_Load);
			ResumeLayout(false);
			PerformLayout();

		}
		public Panel Picture1;
		public Label slogan;
		#endregion
	}
}