using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmCtlSetup
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmCtlSetup() : base()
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
		public Timer Timer_Renamed;
		public Button cmdCancel;
		public Button cmdOpenControl;
		public Button cmdComSetup;
		public Label lblComSetting;
		public CheckBox chkHideMain;
		public Timer tmrNegDelay;
		public CheckBox chkLog;
		public RadioButton _optInterface_2;
		public RadioButton _optInterface_1;
		public RadioButton _optInterface_0;
		public GroupBox Frame1;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optInterface;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCtlSetup));
			chkReduceCPU = new CheckBox();
			chkHideMain = new CheckBox();
			Timer_Renamed = new Timer(components);
			Timer_Renamed.Tick += new EventHandler(Timer_Renamed_Tick);
			cmdCancel = new Button();
			cmdCancel.Click += new EventHandler(cmdCancel_Click);
			cmdOpenControl = new Button();
			cmdOpenControl.Click += new EventHandler(cmdOpenControl_Click);
			cmdComSetup = new Button();
			cmdComSetup.Click += new EventHandler(cmdComSetup_Click);
			lblComSetting = new Label();
			Frame1 = new GroupBox();
			chkSpeech = new CheckBox();
			chkLog = new CheckBox();
			_optInterface_2 = new RadioButton();
			_optInterface_1 = new RadioButton();
			_optInterface_0 = new RadioButton();
			cmdShowRec = new Button();
			cmdShowRec.Click += new EventHandler(cmdShowRec_Click);
			tmrNegDelay = new Timer(components);
			tmrNegDelay.Tick += new EventHandler(tmrNegDelay_Tick);
			optInterface = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			Frame1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)optInterface).BeginInit();
			SuspendLayout();
			// 
			// chkReduceCPU
			// 
			chkReduceCPU.AutoSize = true;
			chkReduceCPU.BackColor = SystemColors.Control;
			chkReduceCPU.Cursor = Cursors.Default;
			chkReduceCPU.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkReduceCPU.ForeColor = SystemColors.ControlText;
			chkReduceCPU.Location = new Point(10, 169);
			chkReduceCPU.Name = "chkReduceCPU";
			chkReduceCPU.RightToLeft = RightToLeft.No;
			chkReduceCPU.Size = new Size(96, 18);
			chkReduceCPU.TabIndex = 5;
			chkReduceCPU.Text = "Conserve CPU";
			chkReduceCPU.UseVisualStyleBackColor = false;
			// 
			// chkHideMain
			// 
			chkHideMain.AutoSize = true;
			chkHideMain.BackColor = SystemColors.Control;
			chkHideMain.Cursor = Cursors.Default;
			chkHideMain.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkHideMain.ForeColor = SystemColors.ControlText;
			chkHideMain.Location = new Point(10, 147);
			chkHideMain.Name = "chkHideMain";
			chkHideMain.RightToLeft = RightToLeft.No;
			chkHideMain.Size = new Size(158, 18);
			chkHideMain.TabIndex = 4;
			chkHideMain.Text = "Hide Main Program Window";
			chkHideMain.UseVisualStyleBackColor = false;
			// 
			// Timer_Renamed
			// 
			Timer_Renamed.Interval = 500;
			// 
			// cmdCancel
			// 
			cmdCancel.BackColor = SystemColors.Control;
			cmdCancel.Cursor = Cursors.Default;
			cmdCancel.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCancel.ForeColor = SystemColors.ControlText;
			cmdCancel.Location = new Point(208, 104);
			cmdCancel.Name = "cmdCancel";
			cmdCancel.RightToLeft = RightToLeft.No;
			cmdCancel.Size = new Size(126, 25);
			cmdCancel.TabIndex = 9;
			cmdCancel.Text = "&Close";
			cmdCancel.UseVisualStyleBackColor = true;
			// 
			// cmdOpenControl
			// 
			cmdOpenControl.BackColor = SystemColors.Control;
			cmdOpenControl.Cursor = Cursors.Default;
			cmdOpenControl.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdOpenControl.ForeColor = SystemColors.ControlText;
			cmdOpenControl.Location = new Point(208, 13);
			cmdOpenControl.Name = "cmdOpenControl";
			cmdOpenControl.RightToLeft = RightToLeft.No;
			cmdOpenControl.Size = new Size(126, 25);
			cmdOpenControl.TabIndex = 6;
			cmdOpenControl.Text = "&Start Virtual Control";
			cmdOpenControl.UseVisualStyleBackColor = true;
			// 
			// cmdComSetup
			// 
			cmdComSetup.BackColor = SystemColors.Control;
			cmdComSetup.Cursor = Cursors.Default;
			cmdComSetup.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdComSetup.ForeColor = SystemColors.ControlText;
			cmdComSetup.Location = new Point(208, 73);
			cmdComSetup.Name = "cmdComSetup";
			cmdComSetup.RightToLeft = RightToLeft.No;
			cmdComSetup.Size = new Size(126, 25);
			cmdComSetup.TabIndex = 8;
			cmdComSetup.Text = "C&OM Port Setup...";
			cmdComSetup.UseVisualStyleBackColor = true;
			// 
			// lblComSetting
			// 
			lblComSetting.AutoSize = true;
			lblComSetting.BackColor = SystemColors.Control;
			lblComSetting.Cursor = Cursors.Default;
			lblComSetting.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblComSetting.ForeColor = SystemColors.ControlText;
			lblComSetting.Location = new Point(10, 21);
			lblComSetting.Name = "lblComSetting";
			lblComSetting.RightToLeft = RightToLeft.No;
			lblComSetting.Size = new Size(116, 14);
			lblComSetting.TabIndex = 7;
			lblComSetting.Text = "COM: 1  SPEED: 57600";
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(chkSpeech);
			Frame1.Controls.Add(lblComSetting);
			Frame1.Controls.Add(chkReduceCPU);
			Frame1.Controls.Add(chkHideMain);
			Frame1.Controls.Add(chkLog);
			Frame1.Controls.Add(_optInterface_2);
			Frame1.Controls.Add(_optInterface_1);
			Frame1.Controls.Add(_optInterface_0);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(7, 6);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(195, 223);
			Frame1.TabIndex = 0;
			Frame1.TabStop = false;
			Frame1.Text = "Interface";
			// 
			// chkSpeech
			// 
			chkSpeech.AutoSize = true;
			chkSpeech.BackColor = SystemColors.Control;
			chkSpeech.Cursor = Cursors.Default;
			chkSpeech.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSpeech.ForeColor = SystemColors.ControlText;
			chkSpeech.Location = new Point(10, 193);
			chkSpeech.Name = "chkSpeech";
			chkSpeech.RightToLeft = RightToLeft.No;
			chkSpeech.Size = new Size(157, 18);
			chkSpeech.TabIndex = 9;
			chkSpeech.Text = "Speech synthesize ID Tags";
			chkSpeech.TextAlign = ContentAlignment.MiddleCenter;
			chkSpeech.UseVisualStyleBackColor = false;
			// 
			// chkLog
			// 
			chkLog.AutoSize = true;
			chkLog.BackColor = SystemColors.Control;
			chkLog.Checked = true;
			chkLog.CheckState = CheckState.Checked;
			chkLog.Cursor = Cursors.Default;
			chkLog.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkLog.ForeColor = SystemColors.ControlText;
			chkLog.Location = new Point(10, 126);
			chkLog.Name = "chkLog";
			chkLog.RightToLeft = RightToLeft.No;
			chkLog.Size = new Size(77, 18);
			chkLog.TabIndex = 3;
			chkLog.Text = "Lo&g all hits";
			chkLog.UseVisualStyleBackColor = false;
			// 
			// _optInterface_2
			// 
			_optInterface_2.BackColor = SystemColors.Control;
			_optInterface_2.Cursor = Cursors.Default;
			_optInterface_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optInterface_2.ForeColor = SystemColors.ControlText;
			optInterface.SetIndex(_optInterface_2, 2);
			_optInterface_2.Location = new Point(11, 79);
			_optInterface_2.Name = "_optInterface_2";
			_optInterface_2.RightToLeft = RightToLeft.No;
			_optInterface_2.Size = new Size(125, 17);
			_optInterface_2.TabIndex = 2;
			_optInterface_2.TabStop = true;
			_optInterface_2.Text = "&LCARS Interface";
			_optInterface_2.UseVisualStyleBackColor = false;
			// 
			// _optInterface_1
			// 
			_optInterface_1.BackColor = SystemColors.Control;
			_optInterface_1.Cursor = Cursors.Default;
			_optInterface_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optInterface_1.ForeColor = SystemColors.ControlText;
			optInterface.SetIndex(_optInterface_1, 1);
			_optInterface_1.Location = new Point(11, 40);
			_optInterface_1.Name = "_optInterface_1";
			_optInterface_1.RightToLeft = RightToLeft.No;
			_optInterface_1.Size = new Size(145, 17);
			_optInterface_1.TabIndex = 0;
			_optInterface_1.TabStop = true;
			_optInterface_1.Text = "&Windows-based interface";
			_optInterface_1.UseVisualStyleBackColor = false;
			// 
			// _optInterface_0
			// 
			_optInterface_0.BackColor = SystemColors.Control;
			_optInterface_0.Cursor = Cursors.Default;
			_optInterface_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optInterface_0.ForeColor = SystemColors.ControlText;
			optInterface.SetIndex(_optInterface_0, 0);
			_optInterface_0.Location = new Point(11, 60);
			_optInterface_0.Name = "_optInterface_0";
			_optInterface_0.RightToLeft = RightToLeft.No;
			_optInterface_0.Size = new Size(149, 17);
			_optInterface_0.TabIndex = 1;
			_optInterface_0.TabStop = true;
			_optInterface_0.Text = "&IPod / iSCAN";
			_optInterface_0.UseVisualStyleBackColor = false;
			// 
			// cmdShowRec
			// 
			cmdShowRec.BackColor = SystemColors.Control;
			cmdShowRec.Cursor = Cursors.Default;
			cmdShowRec.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdShowRec.ForeColor = SystemColors.ControlText;
			cmdShowRec.Location = new Point(208, 43);
			cmdShowRec.Name = "cmdShowRec";
			cmdShowRec.RightToLeft = RightToLeft.No;
			cmdShowRec.Size = new Size(126, 25);
			cmdShowRec.TabIndex = 7;
			cmdShowRec.Text = "Se&tup Recording...";
			cmdShowRec.UseVisualStyleBackColor = true;
			// 
			// tmrNegDelay
			// 
			tmrNegDelay.Interval = 200;
			// 
			// frmCtlSetup
			// 
			AcceptButton = cmdOpenControl;
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(352, 238);
			Controls.Add(cmdComSetup);
			Controls.Add(cmdShowRec);
			Controls.Add(cmdCancel);
			Controls.Add(cmdOpenControl);
			Controls.Add(Frame1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 22);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmCtlSetup";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Virtual Control";
			Frame1.ResumeLayout(false);
			Frame1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)optInterface).EndInit();
			KeyPress += new KeyPressEventHandler(frmCtlSetup_KeyPress);
			FormClosed += new FormClosedEventHandler(frmCtlSetup_FormClosed);
			Load += new EventHandler(frmCtlSetup_Load);
			ResumeLayout(false);

		}
		public CheckBox chkReduceCPU;
		public Button cmdShowRec;
		public CheckBox chkSpeech;
		#endregion
	}
}