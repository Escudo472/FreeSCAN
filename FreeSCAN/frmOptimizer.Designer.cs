using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmOptimizer
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmOptimizer() : base()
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
		public Button cmdRefresh;
		public Button cmdClose;
		public Button cmdViewBadChan;
		public Button cmdRemTGID;
		public Button cmdHoldTimeReset;
		public Button cmdAutoSort;
		public Button cmdOpenDup;
		public Label _shpStat_3;
		public Label _shpStat_2;
		public Label _shpStat_1;
		public Label _shpStat_0;
		public Label lblFreqSort;
		public Label lblTGID;
		public Label lblHoldTime;
		public Label lblDupFreq;
		public Label _Label3_3;
		public Label _Label2_3;
		public Label _Label3_2;
		public Label _Label2_2;
		public Label _Label2_1;
		public Label _Label2_0;
		public GroupBox Frame1;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label2;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label3;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray shpStat;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			Label _Label3_1;
			Label _Label3_0;
			Label Label4;
			Label Label1;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmOptimizer));
			ToolTip1 = new ToolTip(components);
			cmdRefresh = new Button();
			cmdRefresh.Click += new EventHandler(cmdRefresh_Click);
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			Frame1 = new GroupBox();
			Label5 = new Label();
			_Label3_2 = new Label();
			cmdViewBadChan = new Button();
			cmdViewBadChan.Click += new EventHandler(cmdViewBadChan_Click);
			cmdRemTGID = new Button();
			cmdRemTGID.Click += new EventHandler(cmdRemTGID_Click);
			cmdHoldTimeReset = new Button();
			cmdHoldTimeReset.Click += new EventHandler(cmdHoldTimeReset_Click);
			cmdAutoSort = new Button();
			cmdAutoSort.Click += new EventHandler(cmdAutoSort_Click);
			cmdOpenDup = new Button();
			cmdOpenDup.Click += new EventHandler(cmdOpenDup_Click);
			_shpStat_3 = new Label();
			_shpStat_2 = new Label();
			_shpStat_1 = new Label();
			_shpStat_0 = new Label();
			lblFreqSort = new Label();
			lblTGID = new Label();
			lblHoldTime = new Label();
			lblDupFreq = new Label();
			_Label3_3 = new Label();
			_Label2_3 = new Label();
			_Label2_2 = new Label();
			_Label2_1 = new Label();
			_Label2_0 = new Label();
			Label2 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Label3 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			shpStat = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			_Label3_1 = new Label();
			_Label3_0 = new Label();
			Label4 = new Label();
			Label1 = new Label();
			Frame1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)Label2).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label3).BeginInit();
			((System.ComponentModel.ISupportInitialize)shpStat).BeginInit();
			SuspendLayout();
			// 
			// _Label3_1
			// 
			_Label3_1.BackColor = SystemColors.Control;
			_Label3_1.Cursor = Cursors.Default;
			_Label3_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label3_1.ForeColor = SystemColors.ControlText;
			Label3.SetIndex(_Label3_1, 1);
			_Label3_1.Location = new Point(12, 189);
			_Label3_1.Name = "_Label3_1";
			_Label3_1.RightToLeft = RightToLeft.No;
			_Label3_1.Size = new Size(547, 28);
			_Label3_1.TabIndex = 6;
			_Label3_1.Text = "Sorting frequencies gives a speed boost to scanning conventional systems. Choosin" + "g this option will cause every conventional frequency in memory to be sorted.";
			// 
			// _Label3_0
			// 
			_Label3_0.BackColor = SystemColors.Control;
			_Label3_0.Cursor = Cursors.Default;
			_Label3_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label3_0.ForeColor = SystemColors.ControlText;
			Label3.SetIndex(_Label3_0, 0);
			_Label3_0.Location = new Point(12, 99);
			_Label3_0.Name = "_Label3_0";
			_Label3_0.RightToLeft = RightToLeft.No;
			_Label3_0.Size = new Size(550, 31);
			_Label3_0.TabIndex = 5;
			_Label3_0.Text = "Duplicate freqs slow down scanning by making the scanner scan the same thing twic" + "e. Shown are frequencies with identical PL Tones.";
			// 
			// Label4
			// 
			Label4.Location = new Point(12, 18);
			Label4.Name = "Label4";
			Label4.Size = new Size(547, 29);
			Label4.TabIndex = 26;
			Label4.Text = "The automatic scanner optimizer is like having a scanner expert carefully comb th" + "rough your configuration and make sure everything is tweaked to get peak perform" + "ance from your scanner. ";

			Label4.UseCompatibleTextRendering = true;
			// 
			// Label1
			// 
			Label1.Location = new Point(12, 47);
			Label1.Name = "Label1";
			Label1.Size = new Size(534, 33);
			Label1.TabIndex = 27;
			Label1.Text = "Running the optimizer can help increase scan speed and available scanner memory. " + "It is recommended that you save your file prior to making any changes, as change" + "s cannot be undone.";

			// 
			// cmdRefresh
			// 
			cmdRefresh.BackColor = SystemColors.Control;
			cmdRefresh.Cursor = Cursors.Default;
			cmdRefresh.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdRefresh.ForeColor = SystemColors.ControlText;
			cmdRefresh.Location = new Point(351, 483);
			cmdRefresh.Name = "cmdRefresh";
			cmdRefresh.RightToLeft = RightToLeft.No;
			cmdRefresh.Size = new Size(100, 25);
			cmdRefresh.TabIndex = 19;
			cmdRefresh.Text = "&Refresh";
			cmdRefresh.UseVisualStyleBackColor = true;
			// 
			// cmdClose
			// 
			cmdClose.BackColor = SystemColors.Control;
			cmdClose.Cursor = Cursors.Default;
			cmdClose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClose.ForeColor = SystemColors.ControlText;
			cmdClose.Location = new Point(462, 483);
			cmdClose.Name = "cmdClose";
			cmdClose.RightToLeft = RightToLeft.No;
			cmdClose.Size = new Size(100, 25);
			cmdClose.TabIndex = 18;
			cmdClose.Text = "&Close";
			cmdClose.UseVisualStyleBackColor = true;
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(Label5);
			Frame1.Controls.Add(Label1);
			Frame1.Controls.Add(Label4);
			Frame1.Controls.Add(_Label3_2);
			Frame1.Controls.Add(cmdViewBadChan);
			Frame1.Controls.Add(cmdRemTGID);
			Frame1.Controls.Add(cmdHoldTimeReset);
			Frame1.Controls.Add(cmdAutoSort);
			Frame1.Controls.Add(cmdOpenDup);
			Frame1.Controls.Add(_shpStat_3);
			Frame1.Controls.Add(_shpStat_2);
			Frame1.Controls.Add(_shpStat_1);
			Frame1.Controls.Add(_shpStat_0);
			Frame1.Controls.Add(lblFreqSort);
			Frame1.Controls.Add(lblTGID);
			Frame1.Controls.Add(lblHoldTime);
			Frame1.Controls.Add(lblDupFreq);
			Frame1.Controls.Add(_Label3_3);
			Frame1.Controls.Add(_Label2_3);
			Frame1.Controls.Add(_Label3_1);
			Frame1.Controls.Add(_Label3_0);
			Frame1.Controls.Add(_Label2_2);
			Frame1.Controls.Add(_Label2_1);
			Frame1.Controls.Add(_Label2_0);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(7, 7);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(569, 467);
			Frame1.TabIndex = 0;
			Frame1.TabStop = false;
			Frame1.Text = "Scanner Optimizer";
			// 
			// Label5
			// 
			Label5.Location = new Point(12, 310);
			Label5.Name = "Label5";
			Label5.Size = new Size(538, 33);
			Label5.TabIndex = 28;
			Label5.Text = "Choosing this option will change all conventional systems to 0 seconds and all tr" + "unked system to 2 seconds (maximum). These are the recommended settings.";
			// 
			// _Label3_2
			// 
			_Label3_2.BackColor = SystemColors.Control;
			_Label3_2.Cursor = Cursors.Default;
			_Label3_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label3_2.ForeColor = SystemColors.ControlText;
			Label3.SetIndex(_Label3_2, 2);
			_Label3_2.Location = new Point(12, 282);
			_Label3_2.Name = "_Label3_2";
			_Label3_2.RightToLeft = RightToLeft.No;
			_Label3_2.Size = new Size(547, 32);
			_Label3_2.TabIndex = 7;
			_Label3_2.Text = "Hold times cause a scanner to pause on a system or site for an excessive amount o" + "f time and missing calls on other systems.";
			// 
			// cmdViewBadChan
			// 
			cmdViewBadChan.BackColor = SystemColors.Control;
			cmdViewBadChan.Cursor = Cursors.Default;
			cmdViewBadChan.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdViewBadChan.ForeColor = SystemColors.ControlText;
			cmdViewBadChan.Location = new Point(342, 429);
			cmdViewBadChan.Name = "cmdViewBadChan";
			cmdViewBadChan.RightToLeft = RightToLeft.No;
			cmdViewBadChan.Size = new Size(100, 25);
			cmdViewBadChan.TabIndex = 20;
			cmdViewBadChan.Text = "&View...";
			cmdViewBadChan.UseVisualStyleBackColor = true;
			// 
			// cmdRemTGID
			// 
			cmdRemTGID.BackColor = SystemColors.Control;
			cmdRemTGID.Cursor = Cursors.Default;
			cmdRemTGID.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdRemTGID.ForeColor = SystemColors.ControlText;
			cmdRemTGID.Location = new Point(453, 429);
			cmdRemTGID.Name = "cmdRemTGID";
			cmdRemTGID.RightToLeft = RightToLeft.No;
			cmdRemTGID.Size = new Size(100, 25);
			cmdRemTGID.TabIndex = 16;
			cmdRemTGID.Text = "&Remove Invalids";
			cmdRemTGID.UseVisualStyleBackColor = true;
			// 
			// cmdHoldTimeReset
			// 
			cmdHoldTimeReset.BackColor = SystemColors.Control;
			cmdHoldTimeReset.Cursor = Cursors.Default;
			cmdHoldTimeReset.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdHoldTimeReset.ForeColor = SystemColors.ControlText;
			cmdHoldTimeReset.Location = new Point(453, 345);
			cmdHoldTimeReset.Name = "cmdHoldTimeReset";
			cmdHoldTimeReset.RightToLeft = RightToLeft.No;
			cmdHoldTimeReset.Size = new Size(100, 25);
			cmdHoldTimeReset.TabIndex = 14;
			cmdHoldTimeReset.Text = "Op&timize All";
			cmdHoldTimeReset.UseVisualStyleBackColor = true;
			// 
			// cmdAutoSort
			// 
			cmdAutoSort.BackColor = SystemColors.Control;
			cmdAutoSort.Cursor = Cursors.Default;
			cmdAutoSort.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAutoSort.ForeColor = SystemColors.ControlText;
			cmdAutoSort.Location = new Point(453, 219);
			cmdAutoSort.Name = "cmdAutoSort";
			cmdAutoSort.RightToLeft = RightToLeft.No;
			cmdAutoSort.Size = new Size(100, 25);
			cmdAutoSort.TabIndex = 12;
			cmdAutoSort.Text = "Auto &Sort Now";
			cmdAutoSort.UseVisualStyleBackColor = true;
			// 
			// cmdOpenDup
			// 
			cmdOpenDup.BackColor = SystemColors.Control;
			cmdOpenDup.Cursor = Cursors.Default;
			cmdOpenDup.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdOpenDup.ForeColor = SystemColors.ControlText;
			cmdOpenDup.Location = new Point(423, 141);
			cmdOpenDup.Name = "cmdOpenDup";
			cmdOpenDup.RightToLeft = RightToLeft.No;
			cmdOpenDup.Size = new Size(130, 25);
			cmdOpenDup.TabIndex = 10;
			cmdOpenDup.Text = "Open &Duplicate Finder...";
			cmdOpenDup.UseVisualStyleBackColor = true;
			// 
			// _shpStat_3
			// 
			_shpStat_3.BackColor = Color.Red;
			_shpStat_3.BorderStyle = BorderStyle.FixedSingle;
			_shpStat_3.ForeColor = Color.Black;
			shpStat.SetIndex(_shpStat_3, 3);
			_shpStat_3.Location = new Point(18, 425);
			_shpStat_3.Name = "_shpStat_3";
			_shpStat_3.Size = new Size(10, 10);
			_shpStat_3.TabIndex = 21;
			// 
			// _shpStat_2
			// 
			_shpStat_2.BackColor = Color.Red;
			_shpStat_2.BorderStyle = BorderStyle.FixedSingle;
			_shpStat_2.ForeColor = Color.Black;
			shpStat.SetIndex(_shpStat_2, 2);
			_shpStat_2.Location = new Point(17, 348);
			_shpStat_2.Name = "_shpStat_2";
			_shpStat_2.Size = new Size(10, 10);
			_shpStat_2.TabIndex = 22;
			// 
			// _shpStat_1
			// 
			_shpStat_1.BackColor = Color.Red;
			_shpStat_1.BorderStyle = BorderStyle.FixedSingle;
			_shpStat_1.ForeColor = Color.Black;
			shpStat.SetIndex(_shpStat_1, 1);
			_shpStat_1.Location = new Point(18, 227);
			_shpStat_1.Name = "_shpStat_1";
			_shpStat_1.Size = new Size(10, 10);
			_shpStat_1.TabIndex = 23;
			// 
			// _shpStat_0
			// 
			_shpStat_0.BackColor = Color.Red;
			_shpStat_0.BorderStyle = BorderStyle.FixedSingle;
			_shpStat_0.ForeColor = Color.Black;
			shpStat.SetIndex(_shpStat_0, 0);
			_shpStat_0.Location = new Point(18, 139);
			_shpStat_0.Name = "_shpStat_0";
			_shpStat_0.Size = new Size(10, 10);
			_shpStat_0.TabIndex = 24;
			// 
			// lblFreqSort
			// 
			lblFreqSort.AutoSize = true;
			lblFreqSort.BackColor = SystemColors.Control;
			lblFreqSort.Cursor = Cursors.Default;
			lblFreqSort.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblFreqSort.ForeColor = Color.Blue;
			lblFreqSort.Location = new Point(32, 225);
			lblFreqSort.Name = "lblFreqSort";
			lblFreqSort.RightToLeft = RightToLeft.No;
			lblFreqSort.Size = new Size(250, 14);
			lblFreqSort.TabIndex = 17;
			lblFreqSort.Text = "Frequencies are presently sorted at 0% efficiency";
			// 
			// lblTGID
			// 
			lblTGID.AutoSize = true;
			lblTGID.BackColor = SystemColors.Control;
			lblTGID.Cursor = Cursors.Default;
			lblTGID.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTGID.ForeColor = Color.Blue;
			lblTGID.Location = new Point(32, 424);
			lblTGID.Name = "lblTGID";
			lblTGID.RightToLeft = RightToLeft.No;
			lblTGID.Size = new Size(127, 14);
			lblTGID.TabIndex = 15;
			lblTGID.Text = "0 invalid channels found.";
			// 
			// lblHoldTime
			// 
			lblHoldTime.AutoSize = true;
			lblHoldTime.BackColor = SystemColors.Control;
			lblHoldTime.Cursor = Cursors.Default;
			lblHoldTime.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblHoldTime.ForeColor = Color.Blue;
			lblHoldTime.Location = new Point(31, 346);
			lblHoldTime.Name = "lblHoldTime";
			lblHoldTime.RightToLeft = RightToLeft.No;
			lblHoldTime.Size = new Size(177, 14);
			lblHoldTime.TabIndex = 13;
			lblHoldTime.Text = "0 inefficient systems && sites found.";
			// 
			// lblDupFreq
			// 
			lblDupFreq.AutoSize = true;
			lblDupFreq.BackColor = SystemColors.Control;
			lblDupFreq.Cursor = Cursors.Default;
			lblDupFreq.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblDupFreq.ForeColor = Color.Blue;
			lblDupFreq.Location = new Point(32, 137);
			lblDupFreq.Name = "lblDupFreq";
			lblDupFreq.RightToLeft = RightToLeft.No;
			lblDupFreq.Size = new Size(182, 14);
			lblDupFreq.TabIndex = 11;
			lblDupFreq.Text = "0 duplicate frequencies are present.";
			// 
			// _Label3_3
			// 
			_Label3_3.BackColor = SystemColors.Control;
			_Label3_3.Cursor = Cursors.Default;
			_Label3_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label3_3.ForeColor = SystemColors.ControlText;
			Label3.SetIndex(_Label3_3, 3);
			_Label3_3.Location = new Point(12, 390);
			_Label3_3.Name = "_Label3_3";
			_Label3_3.RightToLeft = RightToLeft.No;
			_Label3_3.Size = new Size(445, 34);
			_Label3_3.TabIndex = 9;
			_Label3_3.Text = "These waste scanner memory that could be put to better use. Activating this will " + "delete all zero, blank, and non numeric TGIDs and frequencies which the scanner " + "cannot process.";

			// 
			// _Label2_3
			// 
			_Label2_3.AutoSize = true;
			_Label2_3.BackColor = SystemColors.Control;
			_Label2_3.Cursor = Cursors.Default;
			_Label2_3.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			_Label2_3.ForeColor = SystemColors.ControlText;
			Label2.SetIndex(_Label2_3, 3);
			_Label2_3.Location = new Point(12, 375);
			_Label2_3.Name = "_Label2_3";
			_Label2_3.RightToLeft = RightToLeft.No;
			_Label2_3.Size = new Size(97, 14);
			_Label2_3.TabIndex = 8;
			_Label2_3.Text = "Invalid Channels";
			// 
			// _Label2_2
			// 
			_Label2_2.AutoSize = true;
			_Label2_2.BackColor = SystemColors.Control;
			_Label2_2.Cursor = Cursors.Default;
			_Label2_2.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			_Label2_2.ForeColor = SystemColors.ControlText;
			Label2.SetIndex(_Label2_2, 2);
			_Label2_2.Location = new Point(12, 265);
			_Label2_2.Name = "_Label2_2";
			_Label2_2.RightToLeft = RightToLeft.No;
			_Label2_2.Size = new Size(100, 14);
			_Label2_2.TabIndex = 4;
			_Label2_2.Text = "Long Hold Times";
			_Label2_2.TextAlign = ContentAlignment.TopCenter;
			// 
			// _Label2_1
			// 
			_Label2_1.AutoSize = true;
			_Label2_1.BackColor = SystemColors.Control;
			_Label2_1.Cursor = Cursors.Default;
			_Label2_1.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			_Label2_1.ForeColor = SystemColors.ControlText;
			Label2.SetIndex(_Label2_1, 1);
			_Label2_1.Location = new Point(12, 174);
			_Label2_1.Name = "_Label2_1";
			_Label2_1.RightToLeft = RightToLeft.No;
			_Label2_1.Size = new Size(108, 14);
			_Label2_1.TabIndex = 3;
			_Label2_1.Text = "Frequency Sorting";
			_Label2_1.TextAlign = ContentAlignment.TopCenter;
			// 
			// _Label2_0
			// 
			_Label2_0.AutoSize = true;
			_Label2_0.BackColor = SystemColors.Control;
			_Label2_0.Cursor = Cursors.Default;
			_Label2_0.Font = new Font("Arial", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			_Label2_0.ForeColor = SystemColors.ControlText;
			Label2.SetIndex(_Label2_0, 0);
			_Label2_0.Location = new Point(12, 84);
			_Label2_0.Name = "_Label2_0";
			_Label2_0.RightToLeft = RightToLeft.No;
			_Label2_0.Size = new Size(129, 14);
			_Label2_0.TabIndex = 2;
			_Label2_0.Text = "Duplicate Frequencies";
			_Label2_0.TextAlign = ContentAlignment.TopCenter;
			// 
			// frmOptimizer
			// 
			AcceptButton = cmdClose;
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(589, 517);
			Controls.Add(cmdRefresh);
			Controls.Add(cmdClose);
			Controls.Add(Frame1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(4, 28);
			Name = "frmOptimizer";
			RightToLeft = RightToLeft.No;
			Text = "Automatic Scanner Optimizer";
			Frame1.ResumeLayout(false);
			Frame1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)Label2).EndInit();
			((System.ComponentModel.ISupportInitialize)Label3).EndInit();
			((System.ComponentModel.ISupportInitialize)shpStat).EndInit();
			FormClosed += new FormClosedEventHandler(frmOptimizer_FormClosed);
			ResumeLayout(false);

		}
		internal Label Label5;
		#endregion
	}
}