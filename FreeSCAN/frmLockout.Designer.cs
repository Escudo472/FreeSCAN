using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmLockout
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmLockout() : base()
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
		public Button cmdNuke;
		public RadioButton _optMode_1;
		public RadioButton _optMode_0;
		public CheckBox ChkConf;
		public Button cmdUnlock;
		public Button cmdBulkClear;
		public Button cmdRefresh;
		public Label Label1;
		public GroupBox Frame1;
		// Public WithEvents grdLO As AxMSFlexGridLib.AxMSFlexGrid
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optMode;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLockout));
			ToolTip1 = new ToolTip(components);
			Frame1 = new GroupBox();
			cmdNuke = new Button();
			cmdNuke.Click += new EventHandler(cmdNuke_Click_1);
			_optMode_1 = new RadioButton();
			_optMode_0 = new RadioButton();
			ChkConf = new CheckBox();
			cmdUnlock = new Button();
			cmdUnlock.Click += new EventHandler(cmdUnlock_Click_1);
			cmdBulkClear = new Button();
			cmdBulkClear.Click += new EventHandler(cmdBulkClear_Click_1);
			cmdRefresh = new Button();
			cmdRefresh.Click += new EventHandler(cmdRefresh_Click_1);
			Label1 = new Label();
			optMode = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			grdLO = new DataGridView();
			grdLO.CellClick += new DataGridViewCellEventHandler(grdLO_CellClick);
			DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
			Frame1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)optMode).BeginInit();
			((System.ComponentModel.ISupportInitialize)grdLO).BeginInit();
			SuspendLayout();
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(cmdNuke);
			Frame1.Controls.Add(_optMode_1);
			Frame1.Controls.Add(_optMode_0);
			Frame1.Controls.Add(ChkConf);
			Frame1.Controls.Add(cmdUnlock);
			Frame1.Controls.Add(cmdBulkClear);
			Frame1.Controls.Add(cmdRefresh);
			Frame1.Controls.Add(Label1);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(9, 414);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(541, 100);
			Frame1.TabIndex = 8;
			Frame1.TabStop = false;
			// 
			// cmdNuke
			// 
			cmdNuke.BackColor = SystemColors.Control;
			cmdNuke.Cursor = Cursors.Default;
			cmdNuke.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdNuke.ForeColor = SystemColors.ControlText;
			cmdNuke.Location = new Point(429, 63);
			cmdNuke.Name = "cmdNuke";
			cmdNuke.RightToLeft = RightToLeft.No;
			cmdNuke.Size = new Size(105, 25);
			cmdNuke.TabIndex = 7;
			cmdNuke.Text = "&Delete Selected...";
			cmdNuke.UseVisualStyleBackColor = true;
			// 
			// _optMode_1
			// 
			_optMode_1.BackColor = SystemColors.Control;
			_optMode_1.Cursor = Cursors.Default;
			_optMode_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optMode_1.ForeColor = SystemColors.ControlText;
			optMode.SetIndex(_optMode_1, 1);
			_optMode_1.Location = new Point(22, 53);
			_optMode_1.Name = "_optMode_1";
			_optMode_1.RightToLeft = RightToLeft.No;
			_optMode_1.Size = new Size(129, 19);
			_optMode_1.TabIndex = 2;
			_optMode_1.TabStop = true;
			_optMode_1.Text = "&Trunked Systems";
			_optMode_1.UseVisualStyleBackColor = true;
			// 
			// _optMode_0
			// 
			_optMode_0.BackColor = SystemColors.Control;
			_optMode_0.Checked = true;
			_optMode_0.Cursor = Cursors.Default;
			_optMode_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optMode_0.ForeColor = SystemColors.ControlText;
			optMode.SetIndex(_optMode_0, 0);
			_optMode_0.Location = new Point(23, 33);
			_optMode_0.Name = "_optMode_0";
			_optMode_0.RightToLeft = RightToLeft.No;
			_optMode_0.Size = new Size(129, 17);
			_optMode_0.TabIndex = 1;
			_optMode_0.TabStop = true;
			_optMode_0.Text = "&Conventional Channels";
			_optMode_0.UseVisualStyleBackColor = true;
			// 
			// ChkConf
			// 
			ChkConf.BackColor = SystemColors.Control;
			ChkConf.Checked = true;
			ChkConf.CheckState = CheckState.Checked;
			ChkConf.Cursor = Cursors.Default;
			ChkConf.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			ChkConf.ForeColor = SystemColors.ControlText;
			ChkConf.Location = new Point(21, 76);
			ChkConf.Name = "ChkConf";
			ChkConf.RightToLeft = RightToLeft.No;
			ChkConf.Size = new Size(133, 17);
			ChkConf.TabIndex = 3;
			ChkConf.Text = "Delete &Confirmation";
			ChkConf.UseVisualStyleBackColor = true;
			// 
			// cmdUnlock
			// 
			cmdUnlock.BackColor = SystemColors.Control;
			cmdUnlock.Cursor = Cursors.Default;
			cmdUnlock.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdUnlock.ForeColor = SystemColors.ControlText;
			cmdUnlock.Location = new Point(429, 39);
			cmdUnlock.Name = "cmdUnlock";
			cmdUnlock.RightToLeft = RightToLeft.No;
			cmdUnlock.Size = new Size(105, 25);
			cmdUnlock.TabIndex = 6;
			cmdUnlock.Text = "&Unlock";
			cmdUnlock.UseVisualStyleBackColor = true;
			// 
			// cmdBulkClear
			// 
			cmdBulkClear.BackColor = SystemColors.Control;
			cmdBulkClear.Cursor = Cursors.Default;
			cmdBulkClear.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdBulkClear.ForeColor = SystemColors.ControlText;
			cmdBulkClear.Location = new Point(429, 15);
			cmdBulkClear.Name = "cmdBulkClear";
			cmdBulkClear.RightToLeft = RightToLeft.No;
			cmdBulkClear.Size = new Size(105, 25);
			cmdBulkClear.TabIndex = 5;
			cmdBulkClear.Text = "Unlock &All...";
			cmdBulkClear.UseVisualStyleBackColor = true;
			// 
			// cmdRefresh
			// 
			cmdRefresh.BackColor = SystemColors.Control;
			cmdRefresh.Cursor = Cursors.Default;
			cmdRefresh.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdRefresh.ForeColor = SystemColors.ControlText;
			cmdRefresh.Location = new Point(325, 15);
			cmdRefresh.Name = "cmdRefresh";
			cmdRefresh.RightToLeft = RightToLeft.No;
			cmdRefresh.Size = new Size(105, 25);
			cmdRefresh.TabIndex = 4;
			cmdRefresh.Text = "&Refresh";
			cmdRefresh.UseVisualStyleBackColor = true;
			// 
			// Label1
			// 
			Label1.BackColor = SystemColors.Control;
			Label1.Cursor = Cursors.Default;
			Label1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.ForeColor = SystemColors.ControlText;
			Label1.Location = new Point(14, 16);
			Label1.Name = "Label1";
			Label1.RightToLeft = RightToLeft.No;
			Label1.Size = new Size(181, 17);
			Label1.TabIndex = 9;
			Label1.Text = "Search Mode:";
			// 
			// grdLO
			// 
			grdLO.AccessibleDescription = "";
			grdLO.AllowUserToAddRows = false;
			grdLO.AllowUserToOrderColumns = true;
			grdLO.AllowUserToResizeColumns = false;
			grdLO.AllowUserToResizeRows = false;
			grdLO.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			grdLO.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
			grdLO.BackgroundColor = SystemColors.MenuBar;
			grdLO.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdLO.Columns.AddRange(new DataGridViewColumn[] { DataGridViewTextBoxColumn1, DataGridViewTextBoxColumn2, DataGridViewTextBoxColumn3, DataGridViewTextBoxColumn4, DataGridViewTextBoxColumn8, DataGridViewTextBoxColumn9 });
			grdLO.Location = new Point(11, 10);
			grdLO.Name = "grdLO";
			grdLO.ReadOnly = true;
			grdLO.RowHeadersVisible = false;
			grdLO.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grdLO.ShowCellErrors = false;
			grdLO.ShowCellToolTips = false;
			grdLO.ShowEditingIcon = false;
			grdLO.ShowRowErrors = false;
			grdLO.Size = new Size(536, 404);
			grdLO.TabIndex = 9;
			// 
			// DataGridViewTextBoxColumn1
			// 
			DataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn1.HeaderText = "";
			DataGridViewTextBoxColumn1.MinimumWidth = 40;
			DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			DataGridViewTextBoxColumn1.ReadOnly = true;
			DataGridViewTextBoxColumn1.SortMode = DataGridViewColumnSortMode.NotSortable;
			DataGridViewTextBoxColumn1.Width = 40;
			// 
			// DataGridViewTextBoxColumn2
			// 
			DataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			DataGridViewTextBoxColumn2.HeaderText = "Systen";
			DataGridViewTextBoxColumn2.MinimumWidth = 150;
			DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
			DataGridViewTextBoxColumn2.ReadOnly = true;
			DataGridViewTextBoxColumn2.SortMode = DataGridViewColumnSortMode.NotSortable;
			DataGridViewTextBoxColumn2.Width = 150;
			// 
			// DataGridViewTextBoxColumn3
			// 
			DataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			DataGridViewTextBoxColumn3.HeaderText = "Group";
			DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
			DataGridViewTextBoxColumn3.ReadOnly = true;
			DataGridViewTextBoxColumn3.SortMode = DataGridViewColumnSortMode.NotSortable;
			DataGridViewTextBoxColumn3.Width = 43;
			// 
			// DataGridViewTextBoxColumn4
			// 
			DataGridViewTextBoxColumn4.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn4.HeaderText = "Tag";
			DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
			DataGridViewTextBoxColumn4.ReadOnly = true;
			DataGridViewTextBoxColumn4.SortMode = DataGridViewColumnSortMode.NotSortable;
			DataGridViewTextBoxColumn4.Width = 30;
			// 
			// DataGridViewTextBoxColumn8
			// 
			DataGridViewTextBoxColumn8.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn8.HeaderText = "Channel";
			DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
			DataGridViewTextBoxColumn8.ReadOnly = true;
			DataGridViewTextBoxColumn8.SortMode = DataGridViewColumnSortMode.NotSortable;
			DataGridViewTextBoxColumn8.Width = 52;
			// 
			// DataGridViewTextBoxColumn9
			// 
			DataGridViewTextBoxColumn9.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			DataGridViewTextBoxColumn9.HeaderText = "L/O";
			DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
			DataGridViewTextBoxColumn9.ReadOnly = true;
			DataGridViewTextBoxColumn9.Resizable = DataGridViewTriState.False;
			DataGridViewTextBoxColumn9.SortMode = DataGridViewColumnSortMode.NotSortable;
			// 
			// frmLockout
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(560, 522);
			Controls.Add(grdLO);
			Controls.Add(Frame1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(4, 30);
			Name = "frmLockout";
			RightToLeft = RightToLeft.No;
			Text = "Channel Lockout Manager";
			Frame1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)optMode).EndInit();
			((System.ComponentModel.ISupportInitialize)grdLO).EndInit();
			ResumeLayout(false);

		}
		internal DataGridView grdLO;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn2;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn3;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn4;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn8;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn9;
		#endregion
	}
}