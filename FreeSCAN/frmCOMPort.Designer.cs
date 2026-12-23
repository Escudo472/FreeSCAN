using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmCOMPort
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmCOMPort() : base()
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
		public Button cmdAbortAuto;
		public Button cmdAutoDetect;
		public Button cmdRefresh;
		public ComboBox cmbPortSpeed;
		public ComboBox cmbCOMPort;
		public Button cmbApplyComPortSettings;
		public Label lblStat;
		public Label lblSpeed;
		public Label lblPort;
		public Label Label5;
		public Label Label4;
		public Label Line1;
		public Label Label3;
		public Label Label1;
		public Label Label2;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmCOMPort));
			ToolTip1 = new ToolTip(components);
			chkBeCareful = new CheckBox();
			cmdAbortAuto = new Button();
			cmdAbortAuto.Click += new EventHandler(cmdAbortAuto_Click);
			cmdAutoDetect = new Button();
			cmdAutoDetect.Click += new EventHandler(cmdAutoDetect_Click);
			cmdRefresh = new Button();
			cmdRefresh.Click += new EventHandler(cmdRefresh_Click);
			cmbPortSpeed = new ComboBox();
			cmbCOMPort = new ComboBox();
			cmbCOMPort.SelectedIndexChanged += new EventHandler(cmbCOMPort_SelectedIndexChanged);
			cmbApplyComPortSettings = new Button();
			cmbApplyComPortSettings.Click += new EventHandler(cmbApplyComPortSettings_Click);
			lblStat = new Label();
			lblSpeed = new Label();
			lblPort = new Label();
			Label5 = new Label();
			Label4 = new Label();
			Line1 = new Label();
			Label3 = new Label();
			Label1 = new Label();
			Label2 = new Label();
			cmdTest = new Button();
			cmdTest.Click += new EventHandler(cmdTest_Click);
			SuspendLayout();
			// 
			// chkBeCareful
			// 
			chkBeCareful.AccessibleDescription = "Careful download option";
			chkBeCareful.BackColor = SystemColors.Control;
			chkBeCareful.Cursor = Cursors.Default;
			chkBeCareful.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkBeCareful.ForeColor = SystemColors.ControlText;
			chkBeCareful.Location = new Point(184, 61);
			chkBeCareful.Name = "chkBeCareful";
			chkBeCareful.RightToLeft = RightToLeft.No;
			chkBeCareful.Size = new Size(145, 17);
			chkBeCareful.TabIndex = 16;
			chkBeCareful.Text = "Use careful IO";
			ToolTip1.SetToolTip(chkBeCareful, "This reduces errors on less then ideal serial ports. Use this if you get errors o" + "n download or upload. Clear this for max download speed. If unsure leave checked" + ".");

			chkBeCareful.UseVisualStyleBackColor = false;
			// 
			// cmdAbortAuto
			// 
			cmdAbortAuto.BackColor = SystemColors.Control;
			cmdAbortAuto.Cursor = Cursors.Default;
			cmdAbortAuto.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAbortAuto.ForeColor = SystemColors.ControlText;
			cmdAbortAuto.Location = new Point(8, 278);
			cmdAbortAuto.Name = "cmdAbortAuto";
			cmdAbortAuto.RightToLeft = RightToLeft.No;
			cmdAbortAuto.Size = new Size(85, 25);
			cmdAbortAuto.TabIndex = 13;
			cmdAbortAuto.Text = "&Abort Auto";
			cmdAbortAuto.UseVisualStyleBackColor = true;
			// 
			// cmdAutoDetect
			// 
			cmdAutoDetect.AccessibleDescription = "Setup for COM settings";
			cmdAutoDetect.BackColor = SystemColors.Control;
			cmdAutoDetect.Cursor = Cursors.Default;
			cmdAutoDetect.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAutoDetect.ForeColor = SystemColors.ControlText;
			cmdAutoDetect.Location = new Point(8, 246);
			cmdAutoDetect.Name = "cmdAutoDetect";
			cmdAutoDetect.RightToLeft = RightToLeft.No;
			cmdAutoDetect.Size = new Size(85, 25);
			cmdAutoDetect.TabIndex = 12;
			cmdAutoDetect.Text = "&Start Auto";
			cmdAutoDetect.UseVisualStyleBackColor = true;
			// 
			// cmdRefresh
			// 
			cmdRefresh.BackColor = SystemColors.Control;
			cmdRefresh.Cursor = Cursors.Default;
			cmdRefresh.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdRefresh.ForeColor = SystemColors.ControlText;
			cmdRefresh.Location = new Point(180, 17);
			cmdRefresh.Name = "cmdRefresh";
			cmdRefresh.RightToLeft = RightToLeft.No;
			cmdRefresh.Size = new Size(57, 21);
			cmdRefresh.TabIndex = 5;
			cmdRefresh.Text = "&Refresh";
			cmdRefresh.UseVisualStyleBackColor = true;
			// 
			// cmbPortSpeed
			// 
			cmbPortSpeed.BackColor = SystemColors.Window;
			cmbPortSpeed.Cursor = Cursors.Default;
			cmbPortSpeed.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbPortSpeed.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbPortSpeed.ForeColor = SystemColors.WindowText;
			cmbPortSpeed.Location = new Point(72, 56);
			cmbPortSpeed.Name = "cmbPortSpeed";
			cmbPortSpeed.RightToLeft = RightToLeft.No;
			cmbPortSpeed.Size = new Size(97, 22);
			cmbPortSpeed.TabIndex = 3;
			// 
			// cmbCOMPort
			// 
			cmbCOMPort.BackColor = SystemColors.Window;
			cmbCOMPort.Cursor = Cursors.Default;
			cmbCOMPort.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbCOMPort.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCOMPort.ForeColor = SystemColors.WindowText;
			cmbCOMPort.Location = new Point(72, 16);
			cmbCOMPort.Name = "cmbCOMPort";
			cmbCOMPort.RightToLeft = RightToLeft.No;
			cmbCOMPort.Size = new Size(97, 22);
			cmbCOMPort.TabIndex = 2;
			// 
			// cmbApplyComPortSettings
			// 
			cmbApplyComPortSettings.BackColor = SystemColors.Control;
			cmbApplyComPortSettings.Cursor = Cursors.Default;
			cmbApplyComPortSettings.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbApplyComPortSettings.ForeColor = SystemColors.ControlText;
			cmbApplyComPortSettings.Location = new Point(232, 308);
			cmbApplyComPortSettings.Name = "cmbApplyComPortSettings";
			cmbApplyComPortSettings.RightToLeft = RightToLeft.No;
			cmbApplyComPortSettings.Size = new Size(97, 25);
			cmbApplyComPortSettings.TabIndex = 1;
			cmbApplyComPortSettings.Text = "&Close";
			cmbApplyComPortSettings.UseVisualStyleBackColor = true;
			// 
			// lblStat
			// 
			lblStat.AutoSize = true;
			lblStat.BackColor = SystemColors.Control;
			lblStat.Cursor = Cursors.Default;
			lblStat.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblStat.ForeColor = SystemColors.ControlText;
			lblStat.Location = new Point(200, 218);
			lblStat.Name = "lblStat";
			lblStat.RightToLeft = RightToLeft.No;
			lblStat.Size = new Size(52, 14);
			lblStat.TabIndex = 11;
			lblStat.Text = "Fail at life";
			// 
			// lblSpeed
			// 
			lblSpeed.AutoSize = true;
			lblSpeed.BackColor = SystemColors.Control;
			lblSpeed.Cursor = Cursors.Default;
			lblSpeed.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSpeed.ForeColor = SystemColors.ControlText;
			lblSpeed.Location = new Point(140, 218);
			lblSpeed.Name = "lblSpeed";
			lblSpeed.RightToLeft = RightToLeft.No;
			lblSpeed.Size = new Size(42, 14);
			lblSpeed.TabIndex = 10;
			lblSpeed.Text = "115200";
			lblSpeed.TextAlign = ContentAlignment.TopCenter;
			// 
			// lblPort
			// 
			lblPort.AutoSize = true;
			lblPort.BackColor = SystemColors.Control;
			lblPort.Cursor = Cursors.Default;
			lblPort.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblPort.ForeColor = SystemColors.ControlText;
			lblPort.Location = new Point(96, 218);
			lblPort.Name = "lblPort";
			lblPort.RightToLeft = RightToLeft.No;
			lblPort.Size = new Size(13, 14);
			lblPort.TabIndex = 9;
			lblPort.Text = "0";
			lblPort.TextAlign = ContentAlignment.TopCenter;
			// 
			// Label5
			// 
			Label5.BackColor = SystemColors.Control;
			Label5.Cursor = Cursors.Default;
			Label5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label5.ForeColor = SystemColors.ControlText;
			Label5.Location = new Point(84, 202);
			Label5.Name = "Label5";
			Label5.RightToLeft = RightToLeft.No;
			Label5.Size = new Size(209, 13);
			Label5.TabIndex = 8;
			Label5.Text = "Port #          Speed         Status";
			// 
			// Label4
			// 
			Label4.BackColor = SystemColors.Control;
			Label4.Cursor = Cursors.Default;
			Label4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label4.ForeColor = SystemColors.ControlText;
			Label4.Location = new Point(8, 142);
			Label4.Name = "Label4";
			Label4.RightToLeft = RightToLeft.No;
			Label4.Size = new Size(321, 57);
			Label4.TabIndex = 7;
			Label4.Text = resources.GetString("Label4.Text");
			// 
			// Line1
			// 
			Line1.BackColor = SystemColors.WindowText;
			Line1.Location = new Point(8, 130);
			Line1.Name = "Line1";
			Line1.Size = new Size(320, 1);
			Line1.TabIndex = 15;
			// 
			// Label3
			// 
			Label3.AutoSize = true;
			Label3.BackColor = SystemColors.Control;
			Label3.Cursor = Cursors.Default;
			Label3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label3.ForeColor = SystemColors.ControlText;
			Label3.Location = new Point(8, 114);
			Label3.Name = "Label3";
			Label3.RightToLeft = RightToLeft.No;
			Label3.Size = new Size(74, 14);
			Label3.TabIndex = 6;
			Label3.Text = "Autodetection";
			// 
			// Label1
			// 
			Label1.BackColor = SystemColors.Control;
			Label1.Cursor = Cursors.Default;
			Label1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.ForeColor = SystemColors.ControlText;
			Label1.Location = new Point(24, 16);
			Label1.Name = "Label1";
			Label1.RightToLeft = RightToLeft.No;
			Label1.Size = new Size(41, 17);
			Label1.TabIndex = 4;
			Label1.Text = "Port #:";
			// 
			// Label2
			// 
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(24, 56);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(39, 17);
			Label2.TabIndex = 0;
			Label2.Text = "Port Speed:";
			// 
			// cmdTest
			// 
			cmdTest.BackColor = SystemColors.Control;
			cmdTest.Cursor = Cursors.Default;
			cmdTest.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdTest.ForeColor = SystemColors.ControlText;
			cmdTest.Location = new Point(256, 17);
			cmdTest.Name = "cmdTest";
			cmdTest.RightToLeft = RightToLeft.No;
			cmdTest.Size = new Size(57, 21);
			cmdTest.TabIndex = 17;
			cmdTest.Text = "&Test";
			cmdTest.UseVisualStyleBackColor = true;
			// 
			// frmCOMPort
			// 
			AccessibleDescription = "Control serial port settings";
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(338, 346);
			ControlBox = false;
			Controls.Add(cmdTest);
			Controls.Add(chkBeCareful);
			Controls.Add(cmdAbortAuto);
			Controls.Add(cmdAutoDetect);
			Controls.Add(cmdRefresh);
			Controls.Add(cmbPortSpeed);
			Controls.Add(cmbCOMPort);
			Controls.Add(cmbApplyComPortSettings);
			Controls.Add(lblStat);
			Controls.Add(lblSpeed);
			Controls.Add(lblPort);
			Controls.Add(Label5);
			Controls.Add(Label4);
			Controls.Add(Line1);
			Controls.Add(Label3);
			Controls.Add(Label1);
			Controls.Add(Label2);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 29);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmCOMPort";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "COM Port Settings";
			Load += new EventHandler(frmCOMPort_Load);
			ResumeLayout(false);
			PerformLayout();

		}
		public CheckBox chkBeCareful;
		public Button cmdTest;
		#endregion
	}
}