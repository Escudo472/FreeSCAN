using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	public partial class FreqJump : Form
	{

		// Form overrides dispose to clean up the component list.
		[DebuggerNonUserCode()]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && components is not null)
				{
					components.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Required by the Windows Form Designer
		private System.ComponentModel.IContainer components;

		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.  
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			Label Label1;
			Label Label2;
			Label Label3;
			Label Label4;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(FreqJump));
			txtFreq = new TextBox();
			txtFreq.KeyPress += new KeyPressEventHandler(txtFreq_KeyPress);
			txtFreq.TextChanged += new EventHandler(txtFreq_TextChanged);
			_cmbDelayTime = new ComboBox();
			_cmbModMode = new ComboBox();
			_chkDataSkip = new CheckBox();
			_chkAtt = new CheckBox();
			_cmbStep = new ComboBox();
			GroupBox1 = new GroupBox();
			RadioButton3 = new RadioButton();
			RadioButton3.CheckedChanged += new EventHandler(RadioButton3_CheckedChanged);
			RadioButton2 = new RadioButton();
			RadioButton2.CheckedChanged += new EventHandler(RadioButton2_CheckedChanged);
			RadioButton1 = new RadioButton();
			cmdJump = new Button();
			cmdJump.Click += new EventHandler(cmdJump_Click);
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			Label1 = new Label();
			Label2 = new Label();
			Label3 = new Label();
			Label4 = new Label();
			GroupBox1.SuspendLayout();
			SuspendLayout();
			// 
			// Label1
			// 
			Label1.AutoSize = true;
			Label1.Location = new Point(17, 9);
			Label1.Name = "Label1";
			Label1.Size = new Size(57, 13);
			Label1.TabIndex = 0;
			Label1.Text = "Frequency";
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.Location = new Point(144, 9);
			Label2.Name = "Label2";
			Label2.Size = new Size(29, 13);
			Label2.TabIndex = 1;
			Label2.Text = "Step";
			// 
			// Label3
			// 
			Label3.AutoSize = true;
			Label3.Location = new Point(243, 9);
			Label3.Name = "Label3";
			Label3.Size = new Size(59, 13);
			Label3.TabIndex = 2;
			Label3.Text = "Modulation";
			// 
			// Label4
			// 
			Label4.AutoSize = true;
			Label4.Location = new Point(343, 9);
			Label4.Name = "Label4";
			Label4.Size = new Size(34, 13);
			Label4.TabIndex = 174;
			Label4.Text = "Delay";
			// 
			// txtFreq
			// 
			txtFreq.Location = new Point(20, 25);
			txtFreq.MaxLength = 16;
			txtFreq.Name = "txtFreq";
			txtFreq.Size = new Size(101, 20);
			txtFreq.TabIndex = 0;
			// 
			// cmbDelayTime
			// 
			_cmbDelayTime.BackColor = SystemColors.Window;
			_cmbDelayTime.Cursor = Cursors.Default;
			_cmbDelayTime.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbDelayTime.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbDelayTime.ForeColor = SystemColors.WindowText;
			_cmbDelayTime.Location = new Point(345, 25);
			_cmbDelayTime.Name = "_cmbDelayTime";
			_cmbDelayTime.RightToLeft = RightToLeft.No;
			_cmbDelayTime.Size = new Size(65, 22);
			_cmbDelayTime.TabIndex = 3;
			// 
			// cmbModMode
			// 
			_cmbModMode.BackColor = SystemColors.Window;
			_cmbModMode.Cursor = Cursors.Default;
			_cmbModMode.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbModMode.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbModMode.ForeColor = SystemColors.WindowText;
			_cmbModMode.Location = new Point(246, 25);
			_cmbModMode.Name = "_cmbModMode";
			_cmbModMode.RightToLeft = RightToLeft.No;
			_cmbModMode.Size = new Size(73, 22);
			_cmbModMode.TabIndex = 2;
			// 
			// chkDataSkip
			// 
			_chkDataSkip.BackColor = SystemColors.Control;
			_chkDataSkip.Cursor = Cursors.Default;
			_chkDataSkip.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkDataSkip.ForeColor = SystemColors.ControlText;
			_chkDataSkip.Location = new Point(20, 74);
			_chkDataSkip.Name = "_chkDataSkip";
			_chkDataSkip.RightToLeft = RightToLeft.No;
			_chkDataSkip.Size = new Size(89, 17);
			_chkDataSkip.TabIndex = 5;
			_chkDataSkip.Text = "Data Skip";
			_chkDataSkip.UseVisualStyleBackColor = false;
			// 
			// chkAtt
			// 
			_chkAtt.BackColor = SystemColors.Control;
			_chkAtt.Cursor = Cursors.Default;
			_chkAtt.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkAtt.ForeColor = SystemColors.ControlText;
			_chkAtt.Location = new Point(20, 51);
			_chkAtt.Name = "_chkAtt";
			_chkAtt.RightToLeft = RightToLeft.No;
			_chkAtt.Size = new Size(113, 17);
			_chkAtt.TabIndex = 4;
			_chkAtt.Text = "20dB Attenuation";
			_chkAtt.UseVisualStyleBackColor = false;
			// 
			// cmbStep
			// 
			_cmbStep.BackColor = SystemColors.Window;
			_cmbStep.Cursor = Cursors.Default;
			_cmbStep.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbStep.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbStep.ForeColor = SystemColors.WindowText;
			_cmbStep.Location = new Point(147, 25);
			_cmbStep.Name = "_cmbStep";
			_cmbStep.RightToLeft = RightToLeft.No;
			_cmbStep.Size = new Size(73, 22);
			_cmbStep.TabIndex = 1;
			// 
			// GroupBox1
			// 
			GroupBox1.Controls.Add(RadioButton3);
			GroupBox1.Controls.Add(RadioButton2);
			GroupBox1.Controls.Add(RadioButton1);
			GroupBox1.Location = new Point(20, 97);
			GroupBox1.Name = "GroupBox1";
			GroupBox1.Size = new Size(323, 61);
			GroupBox1.TabIndex = 176;
			GroupBox1.TabStop = false;
			GroupBox1.Text = "Search Mode";
			// 
			// RadioButton3
			// 
			RadioButton3.AutoSize = true;
			RadioButton3.Location = new Point(150, 24);
			RadioButton3.Name = "RadioButton3";
			RadioButton3.Size = new Size(161, 17);
			RadioButton3.TabIndex = 8;
			RadioButton3.TabStop = true;
			RadioButton3.Text = "&P25 NAC Search (Digital XT)";
			RadioButton3.UseVisualStyleBackColor = true;
			// 
			// RadioButton2
			// 
			RadioButton2.AutoSize = true;
			RadioButton2.Location = new Point(57, 24);
			RadioButton2.Name = "RadioButton2";
			RadioButton2.Size = new Size(87, 17);
			RadioButton2.TabIndex = 7;
			RadioButton2.TabStop = true;
			RadioButton2.Text = "&CTCSS/DCS";
			RadioButton2.UseVisualStyleBackColor = true;
			// 
			// RadioButton1
			// 
			RadioButton1.AutoSize = true;
			RadioButton1.Location = new Point(12, 24);
			RadioButton1.Name = "RadioButton1";
			RadioButton1.Size = new Size(39, 17);
			RadioButton1.TabIndex = 6;
			RadioButton1.TabStop = true;
			RadioButton1.Text = "&Off";
			RadioButton1.UseVisualStyleBackColor = true;
			// 
			// cmdJump
			// 
			cmdJump.Location = new Point(288, 178);
			cmdJump.Name = "cmdJump";
			cmdJump.Size = new Size(87, 25);
			cmdJump.TabIndex = 9;
			cmdJump.Text = "&Jump To";
			cmdJump.UseVisualStyleBackColor = true;
			// 
			// cmdClose
			// 
			cmdClose.DialogResult = DialogResult.Cancel;
			cmdClose.Location = new Point(381, 178);
			cmdClose.Name = "cmdClose";
			cmdClose.Size = new Size(87, 25);
			cmdClose.TabIndex = 10;
			cmdClose.Text = "C&lose";
			cmdClose.UseVisualStyleBackColor = true;
			// 
			// FreqJump
			// 
			AutoScaleDimensions = new SizeF(6.0f, 13.0f);
			AutoScaleMode = AutoScaleMode.Font;
			CancelButton = cmdClose;
			ClientSize = new Size(478, 215);
			Controls.Add(cmdClose);
			Controls.Add(cmdJump);
			Controls.Add(GroupBox1);
			Controls.Add(_cmbStep);
			Controls.Add(Label4);
			Controls.Add(_cmbModMode);
			Controls.Add(_chkDataSkip);
			Controls.Add(_chkAtt);
			Controls.Add(_cmbDelayTime);
			Controls.Add(txtFreq);
			Controls.Add(Label3);
			Controls.Add(Label2);
			Controls.Add(Label1);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			MaximizeBox = false;
			Name = "FreqJump";
			Text = "Jump To Frequency";
			GroupBox1.ResumeLayout(false);
			GroupBox1.PerformLayout();
			Load += new EventHandler(FreqJump_Load);
			ResumeLayout(false);
			PerformLayout();

		}
		internal TextBox txtFreq;
		private ComboBox _cmbDelayTime;

		public virtual ComboBox cmbDelayTime
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _cmbDelayTime;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cmbDelayTime = value;
			}
		}
		private ComboBox _cmbModMode;

		public virtual ComboBox cmbModMode
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _cmbModMode;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cmbModMode = value;
			}
		}
		private CheckBox _chkDataSkip;

		public virtual CheckBox chkDataSkip
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _chkDataSkip;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkDataSkip = value;
			}
		}
		private CheckBox _chkAtt;

		public virtual CheckBox chkAtt
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _chkAtt;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkAtt = value;
			}
		}
		private ComboBox _cmbStep;

		public virtual ComboBox cmbStep
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _cmbStep;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cmbStep = value;
			}
		}
		internal GroupBox GroupBox1;
		internal RadioButton RadioButton3;
		internal RadioButton RadioButton2;
		internal RadioButton RadioButton1;
		internal Button cmdJump;
		internal Button cmdClose;
	}
}