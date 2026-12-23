using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	public partial class frmFSSetup : Form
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
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFSSetup));
			cmdOK = new Button();
			cmdOK.Click += new EventHandler(cmdOK_Click);
			cmdCancel = new Button();
			cmdCancel.Click += new EventHandler(cmdCancel_Click);
			GroupBox3 = new GroupBox();
			radBias1 = new RadioButton();
			radBias2 = new RadioButton();
			_chkForceCCO = new CheckBox();
			_chkBlind = new CheckBox();
			_chkAltColor = new CheckBox();
			cmdClearFile = new Button();
			cmdClearFile.Click += new EventHandler(cmdClearFile_Click);
			_chkWarnInvalidFreq = new CheckBox();
			_chkUpdateStartup = new CheckBox();
			_chkUpdateStartup.CheckedChanged += new EventHandler(_chkPref_2_CheckedChanged);
			_chkSplash = new CheckBox();
			_chkDelWarn = new CheckBox();
			GroupBox3.SuspendLayout();
			SuspendLayout();
			// 
			// cmdOK
			// 
			cmdOK.Location = new Point(354, 223);
			cmdOK.Name = "cmdOK";
			cmdOK.Size = new Size(99, 24);
			cmdOK.TabIndex = 0;
			cmdOK.Text = "&OK";
			cmdOK.UseVisualStyleBackColor = true;
			// 
			// cmdCancel
			// 
			cmdCancel.Location = new Point(459, 223);
			cmdCancel.Name = "cmdCancel";
			cmdCancel.Size = new Size(99, 24);
			cmdCancel.TabIndex = 1;
			cmdCancel.Text = "&Cancel";
			cmdCancel.UseVisualStyleBackColor = true;
			// 
			// GroupBox3
			// 
			GroupBox3.Controls.Add(radBias1);
			GroupBox3.Controls.Add(radBias2);
			GroupBox3.Location = new Point(12, 122);
			GroupBox3.Name = "GroupBox3";
			GroupBox3.Size = new Size(155, 86);
			GroupBox3.TabIndex = 393;
			GroupBox3.TabStop = false;
			GroupBox3.Text = "Bias";
			// 
			// radBias1
			// 
			radBias1.AutoSize = true;
			radBias1.Location = new Point(17, 19);
			radBias1.Name = "radBias1";
			radBias1.Size = new Size(114, 17);
			radBias1.TabIndex = 1;
			radBias1.TabStop = true;
			radBias1.Text = "Use American Bias";
			radBias1.UseVisualStyleBackColor = true;
			// 
			// radBias2
			// 
			radBias2.AutoSize = true;
			radBias2.Location = new Point(17, 43);
			radBias2.Name = "radBias2";
			radBias2.Size = new Size(115, 17);
			radBias2.TabIndex = 0;
			radBias2.TabStop = true;
			radBias2.Text = "Use Canadian Bias";
			radBias2.UseVisualStyleBackColor = true;
			// 
			// chkForceCCO
			// 
			_chkForceCCO.BackColor = SystemColors.Control;
			_chkForceCCO.Cursor = Cursors.Default;
			_chkForceCCO.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkForceCCO.ForeColor = SystemColors.ControlText;
			_chkForceCCO.Location = new Point(263, 32);
			_chkForceCCO.Name = "_chkForceCCO";
			_chkForceCCO.RightToLeft = RightToLeft.No;
			_chkForceCCO.Size = new Size(315, 50);
			_chkForceCCO.TabIndex = 392;
			_chkForceCCO.Text = "Force Control Channel Output mode to off (recommended for reliable operation)";
			_chkForceCCO.UseVisualStyleBackColor = false;
			// 
			// chkBlind
			// 
			_chkBlind.AutoSize = true;
			_chkBlind.BackColor = SystemColors.Control;
			_chkBlind.Cursor = Cursors.Default;
			_chkBlind.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBlind.ForeColor = SystemColors.ControlText;
			_chkBlind.Location = new Point(262, 9);
			_chkBlind.Name = "_chkBlind";
			_chkBlind.RightToLeft = RightToLeft.No;
			_chkBlind.Size = new Size(138, 18);
			_chkBlind.TabIndex = 391;
			_chkBlind.Text = "Use blind &friendly mode";
			_chkBlind.UseVisualStyleBackColor = false;
			// 
			// chkAltColor
			// 
			_chkAltColor.BackColor = SystemColors.Control;
			_chkAltColor.Cursor = Cursors.Default;
			_chkAltColor.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkAltColor.ForeColor = SystemColors.ControlText;
			_chkAltColor.Location = new Point(263, 88);
			_chkAltColor.Name = "_chkAltColor";
			_chkAltColor.RightToLeft = RightToLeft.No;
			_chkAltColor.Size = new Size(189, 28);
			_chkAltColor.TabIndex = 390;
			_chkAltColor.Text = "Alternate backcolor in grid editors";
			_chkAltColor.UseVisualStyleBackColor = false;
			// 
			// cmdClearFile
			// 
			cmdClearFile.Location = new Point(263, 135);
			cmdClearFile.Name = "cmdClearFile";
			cmdClearFile.Size = new Size(119, 47);
			cmdClearFile.TabIndex = 389;
			cmdClearFile.Text = "&Clear recently used file list";
			cmdClearFile.UseVisualStyleBackColor = true;
			// 
			// chkWarnInvalidFreq
			// 
			_chkWarnInvalidFreq.BackColor = SystemColors.Control;
			_chkWarnInvalidFreq.Cursor = Cursors.Default;
			_chkWarnInvalidFreq.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkWarnInvalidFreq.ForeColor = SystemColors.ControlText;
			_chkWarnInvalidFreq.Location = new Point(12, 62);
			_chkWarnInvalidFreq.Name = "_chkWarnInvalidFreq";
			_chkWarnInvalidFreq.RightToLeft = RightToLeft.No;
			_chkWarnInvalidFreq.Size = new Size(245, 20);
			_chkWarnInvalidFreq.TabIndex = 385;
			_chkWarnInvalidFreq.Text = "&Warn me about entering invalid frequencies";
			_chkWarnInvalidFreq.UseVisualStyleBackColor = false;
			// 
			// chkUpdateStartup
			// 
			_chkUpdateStartup.BackColor = SystemColors.Control;
			_chkUpdateStartup.Cursor = Cursors.Default;
			_chkUpdateStartup.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkUpdateStartup.ForeColor = SystemColors.ControlText;
			_chkUpdateStartup.Location = new Point(12, 5);
			_chkUpdateStartup.Name = "_chkUpdateStartup";
			_chkUpdateStartup.RightToLeft = RightToLeft.No;
			_chkUpdateStartup.Size = new Size(189, 26);
			_chkUpdateStartup.TabIndex = 386;
			_chkUpdateStartup.Text = "&Check for update on startup";
			_chkUpdateStartup.UseVisualStyleBackColor = false;
			// 
			// chkSplash
			// 
			_chkSplash.BackColor = SystemColors.Control;
			_chkSplash.Cursor = Cursors.Default;
			_chkSplash.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkSplash.ForeColor = SystemColors.ControlText;
			_chkSplash.Location = new Point(12, 37);
			_chkSplash.Name = "_chkSplash";
			_chkSplash.RightToLeft = RightToLeft.No;
			_chkSplash.Size = new Size(189, 19);
			_chkSplash.TabIndex = 387;
			_chkSplash.Text = "S&how splash screen on startup";
			_chkSplash.UseVisualStyleBackColor = false;
			// 
			// chkDelWarn
			// 
			_chkDelWarn.BackColor = SystemColors.Control;
			_chkDelWarn.Cursor = Cursors.Default;
			_chkDelWarn.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkDelWarn.ForeColor = SystemColors.ControlText;
			_chkDelWarn.Location = new Point(12, 88);
			_chkDelWarn.Name = "_chkDelWarn";
			_chkDelWarn.RightToLeft = RightToLeft.No;
			_chkDelWarn.Size = new Size(193, 28);
			_chkDelWarn.TabIndex = 388;
			_chkDelWarn.Text = "Warn me before I &delete something";
			_chkDelWarn.UseVisualStyleBackColor = false;
			// 
			// frmFSSetup
			// 
			AcceptButton = cmdOK;
			AutoScaleDimensions = new SizeF(6.0f, 13.0f);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(577, 257);
			Controls.Add(GroupBox3);
			Controls.Add(_chkForceCCO);
			Controls.Add(_chkBlind);
			Controls.Add(_chkAltColor);
			Controls.Add(cmdClearFile);
			Controls.Add(_chkWarnInvalidFreq);
			Controls.Add(_chkUpdateStartup);
			Controls.Add(_chkSplash);
			Controls.Add(_chkDelWarn);
			Controls.Add(cmdCancel);
			Controls.Add(cmdOK);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "frmFSSetup";
			Text = "Set FreeSCAN Preferences";
			GroupBox3.ResumeLayout(false);
			GroupBox3.PerformLayout();
			ResumeLayout(false);
			PerformLayout();

		}
		internal Button cmdOK;
		internal Button cmdCancel;
		internal GroupBox GroupBox3;
		internal RadioButton radBias1;
		internal RadioButton radBias2;
		private CheckBox _chkForceCCO;

		public virtual CheckBox chkForceCCO
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _chkForceCCO;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkForceCCO = value;
			}
		}
		private CheckBox _chkBlind;

		public virtual CheckBox chkBlind
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _chkBlind;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkBlind = value;
			}
		}
		private CheckBox _chkAltColor;

		public virtual CheckBox chkAltColor
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _chkAltColor;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkAltColor = value;
			}
		}
		internal Button cmdClearFile;
		private CheckBox _chkWarnInvalidFreq;

		public virtual CheckBox chkWarnInvalidFreq
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _chkWarnInvalidFreq;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkWarnInvalidFreq = value;
			}
		}
		private CheckBox _chkUpdateStartup;

		public virtual CheckBox chkUpdateStartup
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _chkUpdateStartup;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (_chkUpdateStartup != null)
				{
					_chkUpdateStartup.CheckedChanged -= _chkPref_2_CheckedChanged;
				}

				_chkUpdateStartup = value;
				if (_chkUpdateStartup != null)
				{
					_chkUpdateStartup.CheckedChanged += _chkPref_2_CheckedChanged;
				}
			}
		}
		private CheckBox _chkSplash;

		public virtual CheckBox chkSplash
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _chkSplash;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkSplash = value;
			}
		}
		private CheckBox _chkDelWarn;

		public virtual CheckBox chkDelWarn
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _chkDelWarn;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_chkDelWarn = value;
			}
		}
	}
}