using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmFind
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmFind() : base()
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
		public Timer Timer1;
		public CheckBox chkCase;
		public RadioButton _optDirection_1;
		public RadioButton _optDirection_0;
		public GroupBox Frame1;
		public Button cmdCancelFind;
		public Button cmdFind;
		public TextBox txtSearchString;
		public Label Label1;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optDirection;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFind));
			ToolTip1 = new ToolTip(components);
			Timer1 = new Timer(components);
			Timer1.Tick += new EventHandler(Timer1_Tick);
			chkCase = new CheckBox();
			Frame1 = new GroupBox();
			_optDirection_1 = new RadioButton();
			_optDirection_0 = new RadioButton();
			cmdCancelFind = new Button();
			cmdCancelFind.Click += new EventHandler(cmdCancelFind_Click);
			cmdFind = new Button();
			cmdFind.Click += new EventHandler(cmdFind_Click);
			txtSearchString = new TextBox();
			txtSearchString.KeyPress += new KeyPressEventHandler(txtSearchString_KeyPress);
			Label1 = new Label();
			optDirection = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			Frame1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)optDirection).BeginInit();
			SuspendLayout();
			// 
			// Timer1
			// 
			Timer1.Enabled = true;
			Timer1.Interval = 500;
			// 
			// chkCase
			// 
			chkCase.BackColor = SystemColors.Control;
			chkCase.Cursor = Cursors.Default;
			chkCase.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkCase.ForeColor = SystemColors.ControlText;
			chkCase.Location = new Point(8, 72);
			chkCase.Name = "chkCase";
			chkCase.RightToLeft = RightToLeft.No;
			chkCase.Size = new Size(113, 17);
			chkCase.TabIndex = 7;
			chkCase.Text = "&Match Case";
			chkCase.UseVisualStyleBackColor = false;
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(_optDirection_1);
			Frame1.Controls.Add(_optDirection_0);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(184, 72);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(145, 57);
			Frame1.TabIndex = 4;
			Frame1.TabStop = false;
			Frame1.Text = "Direction";
			Frame1.Visible = false;
			// 
			// _optDirection_1
			// 
			_optDirection_1.BackColor = SystemColors.Control;
			_optDirection_1.Checked = true;
			_optDirection_1.Cursor = Cursors.Default;
			_optDirection_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optDirection_1.ForeColor = SystemColors.ControlText;
			optDirection.SetIndex(_optDirection_1, 1);
			_optDirection_1.Location = new Point(72, 24);
			_optDirection_1.Name = "_optDirection_1";
			_optDirection_1.RightToLeft = RightToLeft.No;
			_optDirection_1.Size = new Size(57, 17);
			_optDirection_1.TabIndex = 6;
			_optDirection_1.TabStop = true;
			_optDirection_1.Text = "&Down";
			_optDirection_1.UseVisualStyleBackColor = false;
			// 
			// _optDirection_0
			// 
			_optDirection_0.BackColor = SystemColors.Control;
			_optDirection_0.Cursor = Cursors.Default;
			_optDirection_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optDirection_0.ForeColor = SystemColors.ControlText;
			optDirection.SetIndex(_optDirection_0, 0);
			_optDirection_0.Location = new Point(16, 24);
			_optDirection_0.Name = "_optDirection_0";
			_optDirection_0.RightToLeft = RightToLeft.No;
			_optDirection_0.Size = new Size(41, 17);
			_optDirection_0.TabIndex = 5;
			_optDirection_0.TabStop = true;
			_optDirection_0.Text = "&Up";
			_optDirection_0.UseVisualStyleBackColor = false;
			// 
			// cmdCancelFind
			// 
			cmdCancelFind.BackColor = SystemColors.Control;
			cmdCancelFind.Cursor = Cursors.Default;
			cmdCancelFind.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCancelFind.ForeColor = SystemColors.ControlText;
			cmdCancelFind.Location = new Point(336, 48);
			cmdCancelFind.Name = "cmdCancelFind";
			cmdCancelFind.RightToLeft = RightToLeft.No;
			cmdCancelFind.Size = new Size(89, 25);
			cmdCancelFind.TabIndex = 3;
			cmdCancelFind.Text = "C&ancel";
			cmdCancelFind.UseVisualStyleBackColor = true;
			// 
			// cmdFind
			// 
			cmdFind.BackColor = SystemColors.Control;
			cmdFind.Cursor = Cursors.Default;
			cmdFind.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdFind.ForeColor = SystemColors.ControlText;
			cmdFind.Location = new Point(336, 16);
			cmdFind.Name = "cmdFind";
			cmdFind.RightToLeft = RightToLeft.No;
			cmdFind.Size = new Size(89, 25);
			cmdFind.TabIndex = 2;
			cmdFind.Text = "&Find Next";
			cmdFind.UseVisualStyleBackColor = true;
			// 
			// txtSearchString
			// 
			txtSearchString.AcceptsReturn = true;
			txtSearchString.BackColor = SystemColors.Window;
			txtSearchString.Cursor = Cursors.IBeam;
			txtSearchString.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtSearchString.ForeColor = SystemColors.WindowText;
			txtSearchString.Location = new Point(8, 48);
			txtSearchString.MaxLength = 255;
			txtSearchString.Name = "txtSearchString";
			txtSearchString.RightToLeft = RightToLeft.No;
			txtSearchString.Size = new Size(305, 19);
			txtSearchString.TabIndex = 1;
			// 
			// Label1
			// 
			Label1.BackColor = SystemColors.Control;
			Label1.Cursor = Cursors.Default;
			Label1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.ForeColor = SystemColors.ControlText;
			Label1.Location = new Point(8, 16);
			Label1.Name = "Label1";
			Label1.RightToLeft = RightToLeft.No;
			Label1.Size = new Size(307, 29);
			Label1.TabIndex = 0;
			Label1.Text = "Enter the string you are looking for: (Channel name, frequency, TGID name, TGID o" + "r comment)";
			// 
			// frmFind
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(442, 149);
			Controls.Add(chkCase);
			Controls.Add(Frame1);
			Controls.Add(cmdCancelFind);
			Controls.Add(cmdFind);
			Controls.Add(txtSearchString);
			Controls.Add(Label1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 29);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmFind";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Find";
			Frame1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)optDirection).EndInit();
			Activated += new EventHandler(frmFind_Activated);
			FormClosing += new FormClosingEventHandler(frmFind_FormClosing);
			ResumeLayout(false);

		}
		#endregion
	}
}