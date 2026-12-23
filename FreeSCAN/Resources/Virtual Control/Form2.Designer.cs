using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	public partial class frmRecord : Form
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
			Label Label5;
			Label Label7;
			Label Label6;
			Label Label8;
			Label Label9;
			Label Label10;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRecord));
			Label Label11;
			_chkRecord = new CheckBox();
			GroupBox1 = new GroupBox();
			cmdRefresh = new Button();
			cmdRefresh.Click += new EventHandler(cmdRefresh_Click);
			prgRecLevel = new ProgressBar();
			cmbDevList = new ComboBox();
			cmbDevList.SelectedIndexChanged += new EventHandler(cmbDevList_SelectedIndexChanged);
			GroupBox2 = new GroupBox();
			trkHangTime = new TrackBar();
			chkSysDir = new CheckBox();
			txtMaxRecTime = new TextBox();
			cmdLoadFileName = new Button();
			cmdLoadFileName.Click += new EventHandler(cmdLoadFileName_Click);
			cmdResetFileName = new Button();
			cmdResetFileName.Click += new EventHandler(cmdResetFileName_Click);
			txtFileName = new TextBox();
			chkDayDir = new CheckBox();
			cmdChooseSaveDir = new Button();
			cmdChooseSaveDir.Click += new EventHandler(cmdChooseSaveDir_Click);
			txtDefaultDir = new TextBox();
			txtDefaultDir.DoubleClick += new EventHandler(txtDefaultDir_DoubleClick);
			cmdApply = new Button();
			cmdApply.Click += new EventHandler(cmdApply_Click);
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			cmdClose.VisibleChanged += new EventHandler(cmdClose_VisibleChanged);
			ChooseDir = new FolderBrowserDialog();
			Label1 = new Label();
			Label2 = new Label();
			Label3 = new Label();
			Label4 = new Label();
			Label5 = new Label();
			Label7 = new Label();
			Label6 = new Label();
			Label8 = new Label();
			Label9 = new Label();
			Label10 = new Label();
			Label11 = new Label();
			GroupBox1.SuspendLayout();
			GroupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)trkHangTime).BeginInit();
			SuspendLayout();
			// 
			// Label1
			// 
			Label1.AutoSize = true;
			Label1.Location = new Point(6, 27);
			Label1.Name = "Label1";
			Label1.Size = new Size(51, 13);
			Label1.TabIndex = 2;
			Label1.Text = "Save To:";
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.Location = new Point(134, 24);
			Label2.Name = "Label2";
			Label2.Size = new Size(68, 13);
			Label2.TabIndex = 4;
			Label2.Text = "Record From";
			// 
			// Label3
			// 
			Label3.AutoSize = true;
			Label3.Location = new Point(8, 99);
			Label3.Name = "Label3";
			Label3.Size = new Size(88, 13);
			Label3.TabIndex = 6;
			Label3.Text = "Setup File Name:";
			// 
			// Label4
			// 
			Label4.AutoSize = true;
			Label4.Location = new Point(8, 112);
			Label4.Name = "Label4";
			Label4.Size = new Size(367, 13);
			Label4.TabIndex = 8;
			Label4.Text = "Substitude the following: %system% %site% %name% %rssi% %chan% %nac%";
			// 
			// Label5
			// 
			Label5.AutoSize = true;
			Label5.Location = new Point(8, 125);
			Label5.Name = "Label5";
			Label5.Size = new Size(290, 13);
			Label5.TabIndex = 9;
			Label5.Text = "%date%  %time%  %hit% - Hit Number. Do not add extension.";
			// 
			// Label7
			// 
			Label7.AutoSize = true;
			Label7.Location = new Point(8, 186);
			Label7.Name = "Label7";
			Label7.Size = new Size(154, 13);
			Label7.TabIndex = 14;
			Label7.Text = "Max Recording Time (seconds)";
			// 
			// Label6
			// 
			Label6.AutoSize = true;
			Label6.Location = new Point(61, 229);
			Label6.Name = "Label6";
			Label6.Size = new Size(59, 13);
			Label6.TabIndex = 17;
			Label6.Text = "Hang Time";
			// 
			// Label8
			// 
			Label8.AutoSize = true;
			Label8.Location = new Point(9, 245);
			Label8.Name = "Label8";
			Label8.Size = new Size(32, 13);
			Label8.TabIndex = 18;
			Label8.Text = "Short";
			// 
			// Label9
			// 
			Label9.AutoSize = true;
			Label9.Location = new Point(137, 245);
			Label9.Name = "Label9";
			Label9.Size = new Size(31, 13);
			Label9.TabIndex = 19;
			Label9.Text = "Long";
			// 
			// Label10
			// 
			Label10.Location = new Point(190, 229);
			Label10.Name = "Label10";
			Label10.Size = new Size(322, 73);
			Label10.TabIndex = 20;
			Label10.Text = resources.GetString("Label10.Text");
			// 
			// Label11
			// 
			Label11.AutoSize = true;
			Label11.Location = new Point(366, 48);
			Label11.Name = "Label11";
			Label11.Size = new Size(60, 13);
			Label11.TabIndex = 18;
			Label11.Text = "Input Level";
			// 
			// chkRecord
			// 
			_chkRecord.AutoSize = true;
			_chkRecord.Location = new Point(9, 23);
			_chkRecord.Name = "_chkRecord";
			_chkRecord.Size = new Size(111, 17);
			_chkRecord.TabIndex = 0;
			_chkRecord.Text = "&Enable Recording";
			_chkRecord.UseVisualStyleBackColor = true;
			// 
			// GroupBox1
			// 
			GroupBox1.Controls.Add(cmdRefresh);
			GroupBox1.Controls.Add(Label11);
			GroupBox1.Controls.Add(prgRecLevel);
			GroupBox1.Controls.Add(Label2);
			GroupBox1.Controls.Add(cmbDevList);
			GroupBox1.Controls.Add(_chkRecord);
			GroupBox1.Location = new Point(12, 12);
			GroupBox1.Name = "GroupBox1";
			GroupBox1.Size = new Size(542, 83);
			GroupBox1.TabIndex = 3;
			GroupBox1.TabStop = false;
			GroupBox1.Text = "Basic";
			// 
			// cmdRefresh
			// 
			cmdRefresh.Font = new Font("Microsoft Sans Serif", 6.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdRefresh.Location = new Point(208, 43);
			cmdRefresh.Name = "cmdRefresh";
			cmdRefresh.Size = new Size(51, 23);
			cmdRefresh.TabIndex = 19;
			cmdRefresh.Text = "Refresh";
			cmdRefresh.UseVisualStyleBackColor = true;
			// 
			// prgRecLevel
			// 
			prgRecLevel.Location = new Point(432, 48);
			prgRecLevel.Name = "prgRecLevel";
			prgRecLevel.Size = new Size(104, 16);
			prgRecLevel.Style = ProgressBarStyle.Continuous;
			prgRecLevel.TabIndex = 5;
			prgRecLevel.Value = 50;
			// 
			// cmbDevList
			// 
			cmbDevList.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbDevList.FormattingEnabled = true;
			cmbDevList.Location = new Point(208, 21);
			cmbDevList.Name = "cmbDevList";
			cmbDevList.Size = new Size(328, 21);
			cmbDevList.TabIndex = 1;
			// 
			// GroupBox2
			// 
			GroupBox2.Controls.Add(Label10);
			GroupBox2.Controls.Add(Label9);
			GroupBox2.Controls.Add(Label8);
			GroupBox2.Controls.Add(Label6);
			GroupBox2.Controls.Add(trkHangTime);
			GroupBox2.Controls.Add(chkSysDir);
			GroupBox2.Controls.Add(txtMaxRecTime);
			GroupBox2.Controls.Add(Label7);
			GroupBox2.Controls.Add(cmdLoadFileName);
			GroupBox2.Controls.Add(cmdResetFileName);
			GroupBox2.Controls.Add(Label5);
			GroupBox2.Controls.Add(Label4);
			GroupBox2.Controls.Add(txtFileName);
			GroupBox2.Controls.Add(Label3);
			GroupBox2.Controls.Add(chkDayDir);
			GroupBox2.Controls.Add(cmdChooseSaveDir);
			GroupBox2.Controls.Add(txtDefaultDir);
			GroupBox2.Controls.Add(Label1);
			GroupBox2.Location = new Point(12, 101);
			GroupBox2.Name = "GroupBox2";
			GroupBox2.Size = new Size(542, 315);
			GroupBox2.TabIndex = 4;
			GroupBox2.TabStop = false;
			GroupBox2.Text = "Advanced Setup";
			// 
			// trkHangTime
			// 
			trkHangTime.AccessibleDescription = "How long recording is continued after squelch has closed";
			trkHangTime.LargeChange = 2;
			trkHangTime.Location = new Point(37, 245);
			trkHangTime.Name = "trkHangTime";
			trkHangTime.Size = new Size(104, 45);
			trkHangTime.TabIndex = 16;
			// 
			// chkSysDir
			// 
			chkSysDir.AutoSize = true;
			chkSysDir.Location = new Point(226, 69);
			chkSysDir.Name = "chkSysDir";
			chkSysDir.Size = new Size(189, 17);
			chkSysDir.TabIndex = 4;
			chkSysDir.Text = "&Give each system its own directory";
			chkSysDir.UseVisualStyleBackColor = true;
			// 
			// txtMaxRecTime
			// 
			txtMaxRecTime.Location = new Point(168, 186);
			txtMaxRecTime.MaxLength = 3;
			txtMaxRecTime.Name = "txtMaxRecTime";
			txtMaxRecTime.Size = new Size(38, 20);
			txtMaxRecTime.TabIndex = 15;
			txtMaxRecTime.Text = "999";
			// 
			// cmdLoadFileName
			// 
			cmdLoadFileName.Location = new Point(352, 179);
			cmdLoadFileName.Name = "cmdLoadFileName";
			cmdLoadFileName.Size = new Size(77, 20);
			cmdLoadFileName.TabIndex = 13;
			cmdLoadFileName.Text = "Rever&t";
			cmdLoadFileName.UseVisualStyleBackColor = true;
			// 
			// cmdResetFileName
			// 
			cmdResetFileName.Location = new Point(269, 179);
			cmdResetFileName.Name = "cmdResetFileName";
			cmdResetFileName.Size = new Size(77, 20);
			cmdResetFileName.TabIndex = 6;
			cmdResetFileName.Text = "&Reset";
			cmdResetFileName.UseVisualStyleBackColor = true;
			// 
			// txtFileName
			// 
			txtFileName.Location = new Point(11, 153);
			txtFileName.MaxLength = 255;
			txtFileName.Name = "txtFileName";
			txtFileName.Size = new Size(418, 20);
			txtFileName.TabIndex = 5;
			txtFileName.Text = "%hit% %time% %system% %chan% %name%";
			// 
			// chkDayDir
			// 
			chkDayDir.AutoSize = true;
			chkDayDir.Location = new Point(9, 69);
			chkDayDir.Name = "chkDayDir";
			chkDayDir.Size = new Size(211, 17);
			chkDayDir.TabIndex = 3;
			chkDayDir.Text = "C&reate a new subdirectory for each day";
			chkDayDir.UseVisualStyleBackColor = true;
			// 
			// cmdChooseSaveDir
			// 
			cmdChooseSaveDir.Location = new Point(435, 43);
			cmdChooseSaveDir.Name = "cmdChooseSaveDir";
			cmdChooseSaveDir.Size = new Size(77, 20);
			cmdChooseSaveDir.TabIndex = 2;
			cmdChooseSaveDir.Text = "Choose...";
			cmdChooseSaveDir.UseVisualStyleBackColor = true;
			// 
			// txtDefaultDir
			// 
			txtDefaultDir.Location = new Point(11, 43);
			txtDefaultDir.Name = "txtDefaultDir";
			txtDefaultDir.ReadOnly = true;
			txtDefaultDir.Size = new Size(418, 20);
			txtDefaultDir.TabIndex = 3;
			txtDefaultDir.TabStop = false;
			// 
			// cmdApply
			// 
			cmdApply.Location = new Point(400, 422);
			cmdApply.Name = "cmdApply";
			cmdApply.Size = new Size(77, 22);
			cmdApply.TabIndex = 16;
			cmdApply.Text = "&Apply";
			cmdApply.UseVisualStyleBackColor = true;
			// 
			// cmdClose
			// 
			cmdClose.Location = new Point(483, 422);
			cmdClose.Name = "cmdClose";
			cmdClose.Size = new Size(77, 22);
			cmdClose.TabIndex = 17;
			cmdClose.Text = "&Close";
			cmdClose.UseVisualStyleBackColor = true;
			// 
			// ChooseDir
			// 
			ChooseDir.Description = "Select a directory to which files will be saved.";
			// 
			// frmRecord
			// 
			AutoScaleDimensions = new SizeF(6.0f, 13.0f);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(563, 456);
			Controls.Add(cmdClose);
			Controls.Add(cmdApply);
			Controls.Add(GroupBox2);
			Controls.Add(GroupBox1);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Icon = (Icon)resources.GetObject("$this.Icon");
			MaximizeBox = false;
			Name = "frmRecord";
			Text = "Recording Control";
			GroupBox1.ResumeLayout(false);
			GroupBox1.PerformLayout();
			GroupBox2.ResumeLayout(false);
			GroupBox2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)trkHangTime).EndInit();
			Load += new EventHandler(frmRecord_Load);
			VisibleChanged += new EventHandler(frmRecord_VisibleChanged);
			ResumeLayout(false);

		}
		internal GroupBox GroupBox1;
		internal GroupBox GroupBox2;
		internal ComboBox cmbDevList;
		internal CheckBox chkDayDir;
		internal Button cmdChooseSaveDir;
		internal TextBox txtDefaultDir;
		internal Button cmdResetFileName;
		internal TextBox txtFileName;
		internal Button cmdLoadFileName;
		internal TextBox txtMaxRecTime;
		internal Button cmdApply;
		internal Button cmdClose;
		internal FolderBrowserDialog ChooseDir;
		internal CheckBox chkSysDir;
		internal TrackBar trkHangTime;
		internal ProgressBar prgRecLevel;
		private CheckBox _chkRecord;

		public virtual CheckBox chkRecord
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _chkRecord;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkRecord = value;
			}
		}
		internal Button cmdRefresh;
	}
}