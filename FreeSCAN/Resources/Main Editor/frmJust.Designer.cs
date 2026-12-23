using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmJust
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmJust() : base()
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
		public Button cmdCancel;
		public RadioButton _optJustSel_3;
		public RadioButton _optJustSel_2;
		public RadioButton _optJustSel_1;
		public RadioButton _optJustSel_0;
		public GroupBox Frame2;
		public RadioButton _optJust_2;
		public RadioButton _optJust_1;
		public RadioButton _optJust_0;
		public GroupBox Frame1;
		public Button cmdOK;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optJust;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optJustSel;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmJust));
			ToolTip1 = new ToolTip(components);
			cmdCancel = new Button();
			cmdCancel.Click += new EventHandler(cmdCancel_Click);
			Frame2 = new GroupBox();
			_optJustSel_3 = new RadioButton();
			_optJustSel_2 = new RadioButton();
			_optJustSel_1 = new RadioButton();
			_optJustSel_0 = new RadioButton();
			Frame1 = new GroupBox();
			_optJust_2 = new RadioButton();
			_optJust_1 = new RadioButton();
			_optJust_0 = new RadioButton();
			cmdOK = new Button();
			cmdOK.Click += new EventHandler(cmdOK_Click);
			optJust = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			optJustSel = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			Frame2.SuspendLayout();
			Frame1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)optJust).BeginInit();
			((System.ComponentModel.ISupportInitialize)optJustSel).BeginInit();
			SuspendLayout();
			// 
			// cmdCancel
			// 
			cmdCancel.BackColor = SystemColors.Control;
			cmdCancel.Cursor = Cursors.Default;
			cmdCancel.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCancel.ForeColor = SystemColors.ControlText;
			cmdCancel.Location = new Point(8, 232);
			cmdCancel.Name = "cmdCancel";
			cmdCancel.RightToLeft = RightToLeft.No;
			cmdCancel.Size = new Size(85, 25);
			cmdCancel.TabIndex = 10;
			cmdCancel.Text = "&Cancel";
			cmdCancel.UseVisualStyleBackColor = true;
			// 
			// Frame2
			// 
			Frame2.BackColor = SystemColors.Control;
			Frame2.Controls.Add(_optJustSel_3);
			Frame2.Controls.Add(_optJustSel_2);
			Frame2.Controls.Add(_optJustSel_1);
			Frame2.Controls.Add(_optJustSel_0);
			Frame2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame2.ForeColor = SystemColors.ControlText;
			Frame2.Location = new Point(8, 112);
			Frame2.Name = "Frame2";
			Frame2.RightToLeft = RightToLeft.No;
			Frame2.Size = new Size(185, 101);
			Frame2.TabIndex = 5;
			Frame2.TabStop = false;
			Frame2.Text = "What To Justify";
			// 
			// _optJustSel_3
			// 
			_optJustSel_3.BackColor = SystemColors.Control;
			_optJustSel_3.Cursor = Cursors.Default;
			_optJustSel_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optJustSel_3.ForeColor = SystemColors.ControlText;
			optJustSel.SetIndex(_optJustSel_3, 3);
			_optJustSel_3.Location = new Point(12, 72);
			_optJustSel_3.Name = "_optJustSel_3";
			_optJustSel_3.RightToLeft = RightToLeft.No;
			_optJustSel_3.Size = new Size(145, 17);
			_optJustSel_3.TabIndex = 9;
			_optJustSel_3.TabStop = true;
			_optJustSel_3.Text = "&All Systems && Groups";
			_optJustSel_3.UseVisualStyleBackColor = false;
			// 
			// _optJustSel_2
			// 
			_optJustSel_2.BackColor = SystemColors.Control;
			_optJustSel_2.Cursor = Cursors.Default;
			_optJustSel_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optJustSel_2.ForeColor = SystemColors.ControlText;
			optJustSel.SetIndex(_optJustSel_2, 2);
			_optJustSel_2.Location = new Point(12, 50);
			_optJustSel_2.Name = "_optJustSel_2";
			_optJustSel_2.RightToLeft = RightToLeft.No;
			_optJustSel_2.Size = new Size(109, 18);
			_optJustSel_2.TabIndex = 8;
			_optJustSel_2.TabStop = true;
			_optJustSel_2.Text = "This S&ystem";
			_optJustSel_2.UseVisualStyleBackColor = false;
			// 
			// _optJustSel_1
			// 
			_optJustSel_1.BackColor = SystemColors.Control;
			_optJustSel_1.Checked = true;
			_optJustSel_1.Cursor = Cursors.Default;
			_optJustSel_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optJustSel_1.ForeColor = SystemColors.ControlText;
			optJustSel.SetIndex(_optJustSel_1, 1);
			_optJustSel_1.Location = new Point(12, 28);
			_optJustSel_1.Name = "_optJustSel_1";
			_optJustSel_1.RightToLeft = RightToLeft.No;
			_optJustSel_1.Size = new Size(109, 19);
			_optJustSel_1.TabIndex = 7;
			_optJustSel_1.TabStop = true;
			_optJustSel_1.Text = "&This Group";
			_optJustSel_1.UseVisualStyleBackColor = false;
			// 
			// _optJustSel_0
			// 
			_optJustSel_0.BackColor = SystemColors.Control;
			_optJustSel_0.Cursor = Cursors.Default;
			_optJustSel_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optJustSel_0.ForeColor = SystemColors.ControlText;
			optJustSel.SetIndex(_optJustSel_0, 0);
			_optJustSel_0.Location = new Point(32, 108);
			_optJustSel_0.Name = "_optJustSel_0";
			_optJustSel_0.RightToLeft = RightToLeft.No;
			_optJustSel_0.Size = new Size(109, 13);
			_optJustSel_0.TabIndex = 6;
			_optJustSel_0.TabStop = true;
			_optJustSel_0.Text = "&Selected Channels";
			_optJustSel_0.UseVisualStyleBackColor = false;
			_optJustSel_0.Visible = false;
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(_optJust_2);
			Frame1.Controls.Add(_optJust_1);
			Frame1.Controls.Add(_optJust_0);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(8, 4);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(185, 101);
			Frame1.TabIndex = 1;
			Frame1.TabStop = false;
			Frame1.Text = "Justify";
			// 
			// _optJust_2
			// 
			_optJust_2.BackColor = SystemColors.Control;
			_optJust_2.Cursor = Cursors.Default;
			_optJust_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optJust_2.ForeColor = SystemColors.ControlText;
			optJust.SetIndex(_optJust_2, 2);
			_optJust_2.Location = new Point(12, 68);
			_optJust_2.Name = "_optJust_2";
			_optJust_2.RightToLeft = RightToLeft.No;
			_optJust_2.Size = new Size(65, 17);
			_optJust_2.TabIndex = 4;
			_optJust_2.TabStop = true;
			_optJust_2.Text = "&Right";
			_optJust_2.UseVisualStyleBackColor = false;
			// 
			// _optJust_1
			// 
			_optJust_1.BackColor = SystemColors.Control;
			_optJust_1.Checked = true;
			_optJust_1.Cursor = Cursors.Default;
			_optJust_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optJust_1.ForeColor = SystemColors.ControlText;
			optJust.SetIndex(_optJust_1, 1);
			_optJust_1.Location = new Point(12, 46);
			_optJust_1.Name = "_optJust_1";
			_optJust_1.RightToLeft = RightToLeft.No;
			_optJust_1.Size = new Size(65, 17);
			_optJust_1.TabIndex = 3;
			_optJust_1.TabStop = true;
			_optJust_1.Text = "&Center";
			_optJust_1.UseVisualStyleBackColor = false;
			// 
			// _optJust_0
			// 
			_optJust_0.BackColor = SystemColors.Control;
			_optJust_0.Cursor = Cursors.Default;
			_optJust_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optJust_0.ForeColor = SystemColors.ControlText;
			optJust.SetIndex(_optJust_0, 0);
			_optJust_0.Location = new Point(12, 24);
			_optJust_0.Name = "_optJust_0";
			_optJust_0.RightToLeft = RightToLeft.No;
			_optJust_0.Size = new Size(65, 17);
			_optJust_0.TabIndex = 2;
			_optJust_0.TabStop = true;
			_optJust_0.Text = "&Left";
			_optJust_0.UseVisualStyleBackColor = false;
			// 
			// cmdOK
			// 
			cmdOK.BackColor = SystemColors.Control;
			cmdOK.Cursor = Cursors.Default;
			cmdOK.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdOK.ForeColor = SystemColors.ControlText;
			cmdOK.Location = new Point(112, 232);
			cmdOK.Name = "cmdOK";
			cmdOK.RightToLeft = RightToLeft.No;
			cmdOK.Size = new Size(81, 25);
			cmdOK.TabIndex = 0;
			cmdOK.Text = "&OK";
			cmdOK.UseVisualStyleBackColor = true;
			// 
			// frmJust
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(204, 269);
			Controls.Add(cmdCancel);
			Controls.Add(Frame2);
			Controls.Add(Frame1);
			Controls.Add(cmdOK);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(184, 250);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmJust";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Justify Channels";
			Frame2.ResumeLayout(false);
			Frame1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)optJust).EndInit();
			((System.ComponentModel.ISupportInitialize)optJustSel).EndInit();
			ResumeLayout(false);

		}
		#endregion
	}
}