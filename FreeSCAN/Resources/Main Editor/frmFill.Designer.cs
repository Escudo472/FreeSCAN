using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmFill
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmFill() : base()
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
		public Button cmdCancel;
		public Button cmdFill;
		public CheckBox chkNameNum;
		public CheckBox chkNameFreq;
		public TextBox txtName;
		public ComboBox cmbStepSize;
		public TextBox txtNumFreq;
		public RadioButton _optEnd_1;
		public TextBox txtEndFreq;
		public RadioButton _optEnd_0;
		public TextBox txtStartFreq;
		public Label _Label1_5;
		public Label _Line1_3;
		public Label _Label1_4;
		public Label _Line1_5;
		public Label _Line1_1;
		public Label _Line1_2;
		public Label _Line1_0;
		public Label _Label2_2;
		public Label _Label1_3;
		public Label _Label1_2;
		public Label _Label2_1;
		public Label _Label1_1;
		public Label _Label2_0;
		public Label _Label1_0;
		public GroupBox Frame1;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label1;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label2;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Line1;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optEnd;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFill));
			ToolTip1 = new ToolTip(components);
			cmdCancel = new Button();
			cmdCancel.Click += new EventHandler(cmdCancel_Click);
			cmdFill = new Button();
			cmdFill.Click += new EventHandler(cmdFill_Click);
			Frame1 = new GroupBox();
			chkNameNum = new CheckBox();
			chkNameFreq = new CheckBox();
			txtName = new TextBox();
			cmbStepSize = new ComboBox();
			txtNumFreq = new TextBox();
			txtNumFreq.GotFocus += new EventHandler(txtNumFreq_GotFocus);
			txtNumFreq.TextChanged += new EventHandler(txtNumFreq_TextChanged);
			_optEnd_1 = new RadioButton();
			txtEndFreq = new TextBox();
			txtEndFreq.GotFocus += new EventHandler(txtEndFreq_GotFocus);
			_optEnd_0 = new RadioButton();
			txtStartFreq = new TextBox();
			_Label1_5 = new Label();
			_Line1_3 = new Label();
			_Label1_4 = new Label();
			_Line1_5 = new Label();
			_Line1_1 = new Label();
			_Line1_2 = new Label();
			_Line1_0 = new Label();
			_Label2_2 = new Label();
			_Label1_3 = new Label();
			_Label1_2 = new Label();
			_Label2_1 = new Label();
			_Label1_1 = new Label();
			_Label2_0 = new Label();
			_Label1_0 = new Label();
			Label1 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Label2 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Line1 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			optEnd = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			Frame1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)Label1).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label2).BeginInit();
			((System.ComponentModel.ISupportInitialize)Line1).BeginInit();
			((System.ComponentModel.ISupportInitialize)optEnd).BeginInit();
			SuspendLayout();
			// 
			// cmdCancel
			// 
			cmdCancel.BackColor = SystemColors.Control;
			cmdCancel.Cursor = Cursors.Default;
			cmdCancel.DialogResult = DialogResult.Cancel;
			cmdCancel.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCancel.ForeColor = SystemColors.ControlText;
			cmdCancel.Location = new Point(312, 388);
			cmdCancel.Name = "cmdCancel";
			cmdCancel.RightToLeft = RightToLeft.No;
			cmdCancel.Size = new Size(77, 25);
			cmdCancel.TabIndex = 16;
			cmdCancel.Text = "&Close";
			cmdCancel.UseVisualStyleBackColor = true;
			// 
			// cmdFill
			// 
			cmdFill.BackColor = SystemColors.Control;
			cmdFill.Cursor = Cursors.Default;
			cmdFill.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdFill.ForeColor = SystemColors.ControlText;
			cmdFill.Location = new Point(224, 388);
			cmdFill.Name = "cmdFill";
			cmdFill.RightToLeft = RightToLeft.No;
			cmdFill.Size = new Size(77, 25);
			cmdFill.TabIndex = 15;
			cmdFill.Text = "&Fill";
			cmdFill.UseVisualStyleBackColor = true;
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(chkNameNum);
			Frame1.Controls.Add(chkNameFreq);
			Frame1.Controls.Add(txtName);
			Frame1.Controls.Add(cmbStepSize);
			Frame1.Controls.Add(txtNumFreq);
			Frame1.Controls.Add(_optEnd_1);
			Frame1.Controls.Add(txtEndFreq);
			Frame1.Controls.Add(_optEnd_0);
			Frame1.Controls.Add(txtStartFreq);
			Frame1.Controls.Add(_Label1_5);
			Frame1.Controls.Add(_Line1_3);
			Frame1.Controls.Add(_Label1_4);
			Frame1.Controls.Add(_Line1_5);
			Frame1.Controls.Add(_Line1_1);
			Frame1.Controls.Add(_Line1_2);
			Frame1.Controls.Add(_Line1_0);
			Frame1.Controls.Add(_Label2_2);
			Frame1.Controls.Add(_Label1_3);
			Frame1.Controls.Add(_Label1_2);
			Frame1.Controls.Add(_Label2_1);
			Frame1.Controls.Add(_Label1_1);
			Frame1.Controls.Add(_Label2_0);
			Frame1.Controls.Add(_Label1_0);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(7, 4);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(385, 373);
			Frame1.TabIndex = 0;
			Frame1.TabStop = false;
			Frame1.Text = "Select Fill Options";
			// 
			// chkNameNum
			// 
			chkNameNum.BackColor = SystemColors.Control;
			chkNameNum.Cursor = Cursors.Default;
			chkNameNum.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkNameNum.ForeColor = SystemColors.ControlText;
			chkNameNum.Location = new Point(208, 316);
			chkNameNum.Name = "chkNameNum";
			chkNameNum.RightToLeft = RightToLeft.No;
			chkNameNum.Size = new Size(145, 17);
			chkNameNum.TabIndex = 20;
			chkNameNum.Text = "Append C&hannel Number";
			chkNameNum.UseVisualStyleBackColor = false;
			// 
			// chkNameFreq
			// 
			chkNameFreq.BackColor = SystemColors.Control;
			chkNameFreq.Checked = true;
			chkNameFreq.CheckState = CheckState.Checked;
			chkNameFreq.Cursor = Cursors.Default;
			chkNameFreq.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkNameFreq.ForeColor = SystemColors.ControlText;
			chkNameFreq.Location = new Point(208, 300);
			chkNameFreq.Name = "chkNameFreq";
			chkNameFreq.RightToLeft = RightToLeft.No;
			chkNameFreq.Size = new Size(121, 17);
			chkNameFreq.TabIndex = 19;
			chkNameFreq.Text = "Append &Frequency";
			chkNameFreq.UseVisualStyleBackColor = false;
			// 
			// txtName
			// 
			txtName.AcceptsReturn = true;
			txtName.BackColor = SystemColors.Window;
			txtName.Cursor = Cursors.IBeam;
			txtName.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtName.ForeColor = SystemColors.WindowText;
			txtName.Location = new Point(84, 300);
			txtName.MaxLength = 16;
			txtName.Name = "txtName";
			txtName.RightToLeft = RightToLeft.No;
			txtName.Size = new Size(105, 20);
			txtName.TabIndex = 18;
			// 
			// cmbStepSize
			// 
			cmbStepSize.BackColor = SystemColors.Window;
			cmbStepSize.Cursor = Cursors.Default;
			cmbStepSize.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbStepSize.ForeColor = SystemColors.WindowText;
			cmbStepSize.Location = new Point(84, 104);
			cmbStepSize.Name = "cmbStepSize";
			cmbStepSize.RightToLeft = RightToLeft.No;
			cmbStepSize.Size = new Size(73, 22);
			cmbStepSize.TabIndex = 12;
			cmbStepSize.Text = "Combo1";
			// 
			// txtNumFreq
			// 
			txtNumFreq.AcceptsReturn = true;
			txtNumFreq.BackColor = SystemColors.Window;
			txtNumFreq.Cursor = Cursors.IBeam;
			txtNumFreq.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtNumFreq.ForeColor = SystemColors.WindowText;
			txtNumFreq.Location = new Point(84, 240);
			txtNumFreq.MaxLength = 4;
			txtNumFreq.Name = "txtNumFreq";
			txtNumFreq.RightToLeft = RightToLeft.No;
			txtNumFreq.Size = new Size(69, 20);
			txtNumFreq.TabIndex = 9;
			// 
			// _optEnd_1
			// 
			_optEnd_1.BackColor = SystemColors.Control;
			_optEnd_1.Cursor = Cursors.Default;
			_optEnd_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optEnd_1.ForeColor = SystemColors.ControlText;
			optEnd.SetIndex(_optEnd_1, 1);
			_optEnd_1.Location = new Point(48, 216);
			_optEnd_1.Name = "_optEnd_1";
			_optEnd_1.RightToLeft = RightToLeft.No;
			_optEnd_1.Size = new Size(218, 17);
			_optEnd_1.TabIndex = 8;
			_optEnd_1.TabStop = true;
			_optEnd_1.Text = "After creating This Many Frequencies:";
			_optEnd_1.UseVisualStyleBackColor = false;
			// 
			// txtEndFreq
			// 
			txtEndFreq.AcceptsReturn = true;
			txtEndFreq.BackColor = SystemColors.Window;
			txtEndFreq.Cursor = Cursors.IBeam;
			txtEndFreq.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtEndFreq.ForeColor = SystemColors.WindowText;
			txtEndFreq.Location = new Point(84, 188);
			txtEndFreq.MaxLength = 9;
			txtEndFreq.Name = "txtEndFreq";
			txtEndFreq.RightToLeft = RightToLeft.No;
			txtEndFreq.Size = new Size(69, 20);
			txtEndFreq.TabIndex = 6;
			// 
			// _optEnd_0
			// 
			_optEnd_0.BackColor = SystemColors.Control;
			_optEnd_0.Checked = true;
			_optEnd_0.Cursor = Cursors.Default;
			_optEnd_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optEnd_0.ForeColor = SystemColors.ControlText;
			optEnd.SetIndex(_optEnd_0, 0);
			_optEnd_0.Location = new Point(48, 168);
			_optEnd_0.Name = "_optEnd_0";
			_optEnd_0.RightToLeft = RightToLeft.No;
			_optEnd_0.Size = new Size(104, 17);
			_optEnd_0.TabIndex = 5;
			_optEnd_0.TabStop = true;
			_optEnd_0.Text = "This Frequency";
			_optEnd_0.UseVisualStyleBackColor = false;
			// 
			// txtStartFreq
			// 
			txtStartFreq.AcceptsReturn = true;
			txtStartFreq.BackColor = SystemColors.Window;
			txtStartFreq.Cursor = Cursors.IBeam;
			txtStartFreq.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtStartFreq.ForeColor = SystemColors.WindowText;
			txtStartFreq.Location = new Point(84, 44);
			txtStartFreq.MaxLength = 9;
			txtStartFreq.Name = "txtStartFreq";
			txtStartFreq.RightToLeft = RightToLeft.No;
			txtStartFreq.Size = new Size(69, 20);
			txtStartFreq.TabIndex = 2;
			// 
			// _Label1_5
			// 
			_Label1_5.AutoSize = true;
			_Label1_5.BackColor = SystemColors.Control;
			_Label1_5.Cursor = Cursors.Default;
			_Label1_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_5.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_5, 5);
			_Label1_5.Location = new Point(20, 300);
			_Label1_5.Name = "_Label1_5";
			_Label1_5.RightToLeft = RightToLeft.No;
			_Label1_5.Size = new Size(59, 14);
			_Label1_5.TabIndex = 17;
			_Label1_5.Text = "Alpha Tag:";
			// 
			// _Line1_3
			// 
			_Line1_3.BackColor = SystemColors.WindowText;
			Line1.SetIndex(_Line1_3, 3);
			_Line1_3.Location = new Point(8, 292);
			_Line1_3.Name = "_Line1_3";
			_Line1_3.Size = new Size(372, 1);
			_Line1_3.TabIndex = 21;
			// 
			// _Label1_4
			// 
			_Label1_4.AutoSize = true;
			_Label1_4.BackColor = SystemColors.Control;
			_Label1_4.Cursor = Cursors.Default;
			_Label1_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_4.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_4, 4);
			_Label1_4.Location = new Point(8, 280);
			_Label1_4.Name = "_Label1_4";
			_Label1_4.RightToLeft = RightToLeft.No;
			_Label1_4.Size = new Size(94, 14);
			_Label1_4.TabIndex = 14;
			_Label1_4.Text = "Additional Options";
			// 
			// _Line1_5
			// 
			_Line1_5.BackColor = SystemColors.WindowText;
			Line1.SetIndex(_Line1_5, 5);
			_Line1_5.Location = new Point(8, 160);
			_Line1_5.Name = "_Line1_5";
			_Line1_5.Size = new Size(372, 1);
			_Line1_5.TabIndex = 22;
			// 
			// _Line1_1
			// 
			_Line1_1.BackColor = SystemColors.WindowText;
			Line1.SetIndex(_Line1_1, 1);
			_Line1_1.Location = new Point(8, 96);
			_Line1_1.Name = "_Line1_1";
			_Line1_1.Size = new Size(372, 1);
			_Line1_1.TabIndex = 23;
			// 
			// _Line1_2
			// 
			_Line1_2.BackColor = SystemColors.WindowText;
			Line1.SetIndex(_Line1_2, 2);
			_Line1_2.Location = new Point(8, 32);
			_Line1_2.Name = "_Line1_2";
			_Line1_2.Size = new Size(252, 1);
			_Line1_2.TabIndex = 24;
			// 
			// _Line1_0
			// 
			_Line1_0.BackColor = SystemColors.WindowText;
			Line1.SetIndex(_Line1_0, 0);
			_Line1_0.Location = new Point(252, 32);
			_Line1_0.Name = "_Line1_0";
			_Line1_0.Size = new Size(124, 1);
			_Line1_0.TabIndex = 25;
			// 
			// _Label2_2
			// 
			_Label2_2.AutoSize = true;
			_Label2_2.BackColor = SystemColors.Control;
			_Label2_2.Cursor = Cursors.Default;
			_Label2_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label2_2.ForeColor = SystemColors.ControlText;
			Label2.SetIndex(_Label2_2, 2);
			_Label2_2.Location = new Point(160, 112);
			_Label2_2.Name = "_Label2_2";
			_Label2_2.RightToLeft = RightToLeft.No;
			_Label2_2.Size = new Size(26, 14);
			_Label2_2.TabIndex = 13;
			_Label2_2.Text = "Khz";
			// 
			// _Label1_3
			// 
			_Label1_3.AutoSize = true;
			_Label1_3.BackColor = SystemColors.Control;
			_Label1_3.Cursor = Cursors.Default;
			_Label1_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_3.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_3, 3);
			_Label1_3.Location = new Point(8, 84);
			_Label1_3.Name = "_Label1_3";
			_Label1_3.RightToLeft = RightToLeft.No;
			_Label1_3.Size = new Size(53, 14);
			_Label1_3.TabIndex = 11;
			_Label1_3.Text = "Step Size";
			// 
			// _Label1_2
			// 
			_Label1_2.AutoSize = true;
			_Label1_2.BackColor = SystemColors.Control;
			_Label1_2.Cursor = Cursors.Default;
			_Label1_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_2.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_2, 2);
			_Label1_2.Location = new Point(160, 244);
			_Label1_2.Name = "_Label1_2";
			_Label1_2.RightToLeft = RightToLeft.No;
			_Label1_2.Size = new Size(170, 14);
			_Label1_2.TabIndex = 10;
			_Label1_2.Text = "Number of Frequencies To Create";
			// 
			// _Label2_1
			// 
			_Label2_1.AutoSize = true;
			_Label2_1.BackColor = SystemColors.Control;
			_Label2_1.Cursor = Cursors.Default;
			_Label2_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label2_1.ForeColor = SystemColors.ControlText;
			Label2.SetIndex(_Label2_1, 1);
			_Label2_1.Location = new Point(160, 188);
			_Label2_1.Name = "_Label2_1";
			_Label2_1.RightToLeft = RightToLeft.No;
			_Label2_1.Size = new Size(27, 14);
			_Label2_1.TabIndex = 7;
			_Label2_1.Text = "Mhz";
			// 
			// _Label1_1
			// 
			_Label1_1.AutoSize = true;
			_Label1_1.BackColor = SystemColors.Control;
			_Label1_1.Cursor = Cursors.Default;
			_Label1_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_1.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_1, 1);
			_Label1_1.Location = new Point(8, 148);
			_Label1_1.Name = "_Label1_1";
			_Label1_1.RightToLeft = RightToLeft.No;
			_Label1_1.Size = new Size(39, 14);
			_Label1_1.TabIndex = 4;
			_Label1_1.Text = "End At";
			// 
			// _Label2_0
			// 
			_Label2_0.AutoSize = true;
			_Label2_0.BackColor = SystemColors.Control;
			_Label2_0.Cursor = Cursors.Default;
			_Label2_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label2_0.ForeColor = SystemColors.ControlText;
			Label2.SetIndex(_Label2_0, 0);
			_Label2_0.Location = new Point(160, 48);
			_Label2_0.Name = "_Label2_0";
			_Label2_0.RightToLeft = RightToLeft.No;
			_Label2_0.Size = new Size(27, 14);
			_Label2_0.TabIndex = 3;
			_Label2_0.Text = "Mhz";
			// 
			// _Label1_0
			// 
			_Label1_0.AutoSize = true;
			_Label1_0.BackColor = SystemColors.Control;
			_Label1_0.Cursor = Cursors.Default;
			_Label1_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_0.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_0, 0);
			_Label1_0.Location = new Point(8, 20);
			_Label1_0.Name = "_Label1_0";
			_Label1_0.RightToLeft = RightToLeft.No;
			_Label1_0.Size = new Size(113, 14);
			_Label1_0.TabIndex = 1;
			_Label1_0.Text = "Enter Start Frequency";
			// 
			// frmFill
			// 
			AcceptButton = cmdFill;
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			CancelButton = cmdCancel;
			ClientSize = new Size(402, 420);
			Controls.Add(cmdCancel);
			Controls.Add(cmdFill);
			Controls.Add(Frame1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 22);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmFill";
			RightToLeft = RightToLeft.No;
			Text = "Frequency Fill";
			Frame1.ResumeLayout(false);
			Frame1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)Label1).EndInit();
			((System.ComponentModel.ISupportInitialize)Label2).EndInit();
			((System.ComponentModel.ISupportInitialize)Line1).EndInit();
			((System.ComponentModel.ISupportInitialize)optEnd).EndInit();
			Load += new EventHandler(frmFill_Load);
			ResumeLayout(false);

		}
		#endregion
	}
}