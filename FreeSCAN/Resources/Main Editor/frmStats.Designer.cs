using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmStats
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmStats() : base()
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
		public Button cmdClose;
		public Label _lblMaxChannels_1;
		public Label _lblMaxGroups_1;
		public Label _lblMaxSites_1;
		public Label _lblMaxSystem_1;
		public Label _lblMaxChannels_0;
		public Label _lblMaxGroups_0;
		public Label _lblMaxSites_0;
		public Label _lblMaxSystem_0;
		public Label Line1;
		public Label lblUsedChannels;
		public Label lblUsedGroups;
		public Label lblSitesUsed;
		public Label lblSysUsed;
		public Label _Label1_4;
		public Label _Channels_2;
		public Label _Label1_1;
		public Label _Label1_0;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Channels;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label1;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblMaxChannels;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblMaxGroups;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblMaxSites;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray lblMaxSystem;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmStats));
			ToolTip1 = new ToolTip(components);
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			_lblMaxChannels_1 = new Label();
			_lblMaxGroups_1 = new Label();
			_lblMaxSites_1 = new Label();
			_lblMaxSystem_1 = new Label();
			_lblMaxChannels_0 = new Label();
			_lblMaxGroups_0 = new Label();
			_lblMaxSites_0 = new Label();
			_lblMaxSystem_0 = new Label();
			Line1 = new Label();
			lblUsedChannels = new Label();
			lblUsedGroups = new Label();
			lblSitesUsed = new Label();
			lblSysUsed = new Label();
			_Label1_4 = new Label();
			_Channels_2 = new Label();
			_Label1_1 = new Label();
			_Label1_0 = new Label();
			Channels = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Label1 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			lblMaxChannels = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			lblMaxGroups = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			lblMaxSites = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			lblMaxSystem = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			cmbModel = new ComboBox();
			cmbModel.SelectedIndexChanged += new EventHandler(cmbModel_SelectedIndexChanged);
			Label2 = new Label();
			((System.ComponentModel.ISupportInitialize)Channels).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label1).BeginInit();
			((System.ComponentModel.ISupportInitialize)lblMaxChannels).BeginInit();
			((System.ComponentModel.ISupportInitialize)lblMaxGroups).BeginInit();
			((System.ComponentModel.ISupportInitialize)lblMaxSites).BeginInit();
			((System.ComponentModel.ISupportInitialize)lblMaxSystem).BeginInit();
			SuspendLayout();
			// 
			// cmdClose
			// 
			cmdClose.BackColor = SystemColors.Control;
			cmdClose.Cursor = Cursors.Default;
			cmdClose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClose.ForeColor = SystemColors.ControlText;
			cmdClose.Location = new Point(271, 137);
			cmdClose.Name = "cmdClose";
			cmdClose.RightToLeft = RightToLeft.No;
			cmdClose.Size = new Size(89, 25);
			cmdClose.TabIndex = 0;
			cmdClose.Text = "&Close";
			cmdClose.UseVisualStyleBackColor = false;
			// 
			// _lblMaxChannels_1
			// 
			_lblMaxChannels_1.AutoSize = true;
			_lblMaxChannels_1.BackColor = SystemColors.Control;
			_lblMaxChannels_1.Cursor = Cursors.Default;
			_lblMaxChannels_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblMaxChannels_1.ForeColor = SystemColors.ControlText;
			lblMaxChannels.SetIndex(_lblMaxChannels_1, 1);
			_lblMaxChannels_1.Location = new Point(244, 104);
			_lblMaxChannels_1.Name = "_lblMaxChannels_1";
			_lblMaxChannels_1.RightToLeft = RightToLeft.No;
			_lblMaxChannels_1.Size = new Size(82, 14);
			_lblMaxChannels_1.TabIndex = 20;
			_lblMaxChannels_1.Text = "lblMaxChannels";
			// 
			// _lblMaxGroups_1
			// 
			_lblMaxGroups_1.AutoSize = true;
			_lblMaxGroups_1.BackColor = SystemColors.Control;
			_lblMaxGroups_1.Cursor = Cursors.Default;
			_lblMaxGroups_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblMaxGroups_1.ForeColor = SystemColors.ControlText;
			lblMaxGroups.SetIndex(_lblMaxGroups_1, 1);
			_lblMaxGroups_1.Location = new Point(244, 80);
			_lblMaxGroups_1.Name = "_lblMaxGroups_1";
			_lblMaxGroups_1.RightToLeft = RightToLeft.No;
			_lblMaxGroups_1.Size = new Size(73, 14);
			_lblMaxGroups_1.TabIndex = 18;
			_lblMaxGroups_1.Text = "lblMaxGroups";
			// 
			// _lblMaxSites_1
			// 
			_lblMaxSites_1.AutoSize = true;
			_lblMaxSites_1.BackColor = SystemColors.Control;
			_lblMaxSites_1.Cursor = Cursors.Default;
			_lblMaxSites_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblMaxSites_1.ForeColor = SystemColors.ControlText;
			lblMaxSites.SetIndex(_lblMaxSites_1, 1);
			_lblMaxSites_1.Location = new Point(244, 56);
			_lblMaxSites_1.Name = "_lblMaxSites_1";
			_lblMaxSites_1.RightToLeft = RightToLeft.No;
			_lblMaxSites_1.Size = new Size(61, 14);
			_lblMaxSites_1.TabIndex = 16;
			_lblMaxSites_1.Text = "lblMaxSites";
			// 
			// _lblMaxSystem_1
			// 
			_lblMaxSystem_1.AutoSize = true;
			_lblMaxSystem_1.BackColor = SystemColors.Control;
			_lblMaxSystem_1.Cursor = Cursors.Default;
			_lblMaxSystem_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblMaxSystem_1.ForeColor = SystemColors.ControlText;
			lblMaxSystem.SetIndex(_lblMaxSystem_1, 1);
			_lblMaxSystem_1.Location = new Point(244, 32);
			_lblMaxSystem_1.Name = "_lblMaxSystem_1";
			_lblMaxSystem_1.RightToLeft = RightToLeft.No;
			_lblMaxSystem_1.Size = new Size(73, 14);
			_lblMaxSystem_1.TabIndex = 14;
			_lblMaxSystem_1.Text = "lblMaxSystem";
			// 
			// _lblMaxChannels_0
			// 
			_lblMaxChannels_0.AutoSize = true;
			_lblMaxChannels_0.BackColor = SystemColors.Control;
			_lblMaxChannels_0.Cursor = Cursors.Default;
			_lblMaxChannels_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblMaxChannels_0.ForeColor = SystemColors.ControlText;
			lblMaxChannels.SetIndex(_lblMaxChannels_0, 0);
			_lblMaxChannels_0.Location = new Point(140, 104);
			_lblMaxChannels_0.Name = "_lblMaxChannels_0";
			_lblMaxChannels_0.RightToLeft = RightToLeft.No;
			_lblMaxChannels_0.Size = new Size(82, 14);
			_lblMaxChannels_0.TabIndex = 13;
			_lblMaxChannels_0.Text = "lblMaxChannels";
			// 
			// _lblMaxGroups_0
			// 
			_lblMaxGroups_0.AutoSize = true;
			_lblMaxGroups_0.BackColor = SystemColors.Control;
			_lblMaxGroups_0.Cursor = Cursors.Default;
			_lblMaxGroups_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblMaxGroups_0.ForeColor = SystemColors.ControlText;
			lblMaxGroups.SetIndex(_lblMaxGroups_0, 0);
			_lblMaxGroups_0.Location = new Point(140, 80);
			_lblMaxGroups_0.Name = "_lblMaxGroups_0";
			_lblMaxGroups_0.RightToLeft = RightToLeft.No;
			_lblMaxGroups_0.Size = new Size(73, 14);
			_lblMaxGroups_0.TabIndex = 12;
			_lblMaxGroups_0.Text = "lblMaxGroups";
			// 
			// _lblMaxSites_0
			// 
			_lblMaxSites_0.AutoSize = true;
			_lblMaxSites_0.BackColor = SystemColors.Control;
			_lblMaxSites_0.Cursor = Cursors.Default;
			_lblMaxSites_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblMaxSites_0.ForeColor = SystemColors.ControlText;
			lblMaxSites.SetIndex(_lblMaxSites_0, 0);
			_lblMaxSites_0.Location = new Point(140, 56);
			_lblMaxSites_0.Name = "_lblMaxSites_0";
			_lblMaxSites_0.RightToLeft = RightToLeft.No;
			_lblMaxSites_0.Size = new Size(61, 14);
			_lblMaxSites_0.TabIndex = 11;
			_lblMaxSites_0.Text = "lblMaxSites";
			// 
			// _lblMaxSystem_0
			// 
			_lblMaxSystem_0.AutoSize = true;
			_lblMaxSystem_0.BackColor = SystemColors.Control;
			_lblMaxSystem_0.Cursor = Cursors.Default;
			_lblMaxSystem_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_lblMaxSystem_0.ForeColor = SystemColors.ControlText;
			lblMaxSystem.SetIndex(_lblMaxSystem_0, 0);
			_lblMaxSystem_0.Location = new Point(140, 32);
			_lblMaxSystem_0.Name = "_lblMaxSystem_0";
			_lblMaxSystem_0.RightToLeft = RightToLeft.No;
			_lblMaxSystem_0.Size = new Size(73, 14);
			_lblMaxSystem_0.TabIndex = 10;
			_lblMaxSystem_0.Text = "lblMaxSystem";
			// 
			// Line1
			// 
			Line1.BackColor = SystemColors.WindowText;
			Line1.Location = new Point(68, 29);
			Line1.Name = "Line1";
			Line1.Size = new Size(269, 1);
			Line1.TabIndex = 34;
			// 
			// lblUsedChannels
			// 
			lblUsedChannels.AutoSize = true;
			lblUsedChannels.BackColor = SystemColors.Control;
			lblUsedChannels.Cursor = Cursors.Default;
			lblUsedChannels.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblUsedChannels.ForeColor = SystemColors.ControlText;
			lblUsedChannels.Location = new Point(68, 104);
			lblUsedChannels.Name = "lblUsedChannels";
			lblUsedChannels.RightToLeft = RightToLeft.No;
			lblUsedChannels.Size = new Size(61, 14);
			lblUsedChannels.TabIndex = 9;
			lblUsedChannels.Text = "Compiling...";
			// 
			// lblUsedGroups
			// 
			lblUsedGroups.AutoSize = true;
			lblUsedGroups.BackColor = SystemColors.Control;
			lblUsedGroups.Cursor = Cursors.Default;
			lblUsedGroups.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblUsedGroups.ForeColor = SystemColors.ControlText;
			lblUsedGroups.Location = new Point(68, 80);
			lblUsedGroups.Name = "lblUsedGroups";
			lblUsedGroups.RightToLeft = RightToLeft.No;
			lblUsedGroups.Size = new Size(61, 14);
			lblUsedGroups.TabIndex = 8;
			lblUsedGroups.Text = "Compiling...";
			// 
			// lblSitesUsed
			// 
			lblSitesUsed.AutoSize = true;
			lblSitesUsed.BackColor = SystemColors.Control;
			lblSitesUsed.Cursor = Cursors.Default;
			lblSitesUsed.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSitesUsed.ForeColor = SystemColors.ControlText;
			lblSitesUsed.Location = new Point(68, 56);
			lblSitesUsed.Name = "lblSitesUsed";
			lblSitesUsed.RightToLeft = RightToLeft.No;
			lblSitesUsed.Size = new Size(61, 14);
			lblSitesUsed.TabIndex = 7;
			lblSitesUsed.Text = "Compiling...";
			// 
			// lblSysUsed
			// 
			lblSysUsed.AutoSize = true;
			lblSysUsed.BackColor = SystemColors.Control;
			lblSysUsed.Cursor = Cursors.Default;
			lblSysUsed.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSysUsed.ForeColor = SystemColors.ControlText;
			lblSysUsed.Location = new Point(68, 32);
			lblSysUsed.Name = "lblSysUsed";
			lblSysUsed.RightToLeft = RightToLeft.No;
			lblSysUsed.Size = new Size(61, 14);
			lblSysUsed.TabIndex = 6;
			lblSysUsed.Text = "Compiling...";
			// 
			// _Label1_4
			// 
			_Label1_4.AutoSize = true;
			_Label1_4.BackColor = SystemColors.Control;
			_Label1_4.Cursor = Cursors.Default;
			_Label1_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_4.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_4, 4);
			_Label1_4.Location = new Point(20, 80);
			_Label1_4.Name = "_Label1_4";
			_Label1_4.RightToLeft = RightToLeft.No;
			_Label1_4.Size = new Size(46, 14);
			_Label1_4.TabIndex = 4;
			_Label1_4.Text = "Groups:";
			// 
			// _Channels_2
			// 
			_Channels_2.AutoSize = true;
			_Channels_2.BackColor = SystemColors.Control;
			_Channels_2.Cursor = Cursors.Default;
			_Channels_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Channels_2.ForeColor = SystemColors.ControlText;
			Channels.SetIndex(_Channels_2, 2);
			_Channels_2.Location = new Point(10, 104);
			_Channels_2.Name = "_Channels_2";
			_Channels_2.RightToLeft = RightToLeft.No;
			_Channels_2.Size = new Size(55, 14);
			_Channels_2.TabIndex = 3;
			_Channels_2.Text = "Channels:";
			// 
			// _Label1_1
			// 
			_Label1_1.AutoSize = true;
			_Label1_1.BackColor = SystemColors.Control;
			_Label1_1.Cursor = Cursors.Default;
			_Label1_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_1.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_1, 1);
			_Label1_1.Location = new Point(31, 56);
			_Label1_1.Name = "_Label1_1";
			_Label1_1.RightToLeft = RightToLeft.No;
			_Label1_1.Size = new Size(34, 14);
			_Label1_1.TabIndex = 2;
			_Label1_1.Text = "Sites:";
			// 
			// _Label1_0
			// 
			_Label1_0.AutoSize = true;
			_Label1_0.BackColor = SystemColors.Control;
			_Label1_0.Cursor = Cursors.Default;
			_Label1_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_0.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_0, 0);
			_Label1_0.Location = new Point(15, 32);
			_Label1_0.Name = "_Label1_0";
			_Label1_0.RightToLeft = RightToLeft.No;
			_Label1_0.Size = new Size(52, 14);
			_Label1_0.TabIndex = 1;
			_Label1_0.Text = "Systems:";
			// 
			// cmbModel
			// 
			cmbModel.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbModel.FormattingEnabled = true;
			cmbModel.Location = new Point(239, 5);
			cmbModel.Name = "cmbModel";
			cmbModel.Size = new Size(100, 22);
			cmbModel.TabIndex = 35;
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.Location = new Point(68, 9);
			Label2.Name = "Label2";
			Label2.Size = new Size(167, 14);
			Label2.TabIndex = 36;
			Label2.Text = "Used             FreeSCAN Capacity";
			// 
			// frmStats
			// 
			AcceptButton = cmdClose;
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(375, 172);
			Controls.Add(Label2);
			Controls.Add(cmbModel);
			Controls.Add(cmdClose);
			Controls.Add(_lblMaxChannels_1);
			Controls.Add(_lblMaxGroups_1);
			Controls.Add(_lblMaxSites_1);
			Controls.Add(_lblMaxSystem_1);
			Controls.Add(_lblMaxChannels_0);
			Controls.Add(_lblMaxGroups_0);
			Controls.Add(_lblMaxSites_0);
			Controls.Add(_lblMaxSystem_0);
			Controls.Add(Line1);
			Controls.Add(lblUsedChannels);
			Controls.Add(lblUsedGroups);
			Controls.Add(lblSitesUsed);
			Controls.Add(lblSysUsed);
			Controls.Add(_Label1_4);
			Controls.Add(_Channels_2);
			Controls.Add(_Label1_1);
			Controls.Add(_Label1_0);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 32);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmStats";
			RightToLeft = RightToLeft.No;
			Text = "Statistics";
			((System.ComponentModel.ISupportInitialize)Channels).EndInit();
			((System.ComponentModel.ISupportInitialize)Label1).EndInit();
			((System.ComponentModel.ISupportInitialize)lblMaxChannels).EndInit();
			((System.ComponentModel.ISupportInitialize)lblMaxGroups).EndInit();
			((System.ComponentModel.ISupportInitialize)lblMaxSites).EndInit();
			((System.ComponentModel.ISupportInitialize)lblMaxSystem).EndInit();
			Load += new EventHandler(frmStats_Load);
			ResumeLayout(false);
			PerformLayout();

		}
		internal ComboBox cmbModel;
		internal Label Label2;
		#endregion
	}
}