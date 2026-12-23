using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	public partial class frmDupeN_N : Form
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
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmDupeN_N));
			_Frame1 = new GroupBox();
			_cmdJump = new Button();
			_cmdJump.Click += new EventHandler(cmdJump_Click_1);
			_cmdNuke = new Button();
			_cmdNuke.Click += new EventHandler(cmdNuke_Click_1);
			_cmdCLose = new Button();
			_cmdCLose.Click += new EventHandler(cmdCLose_Click1);
			_ChkConf = new CheckBox();
			_cmdRefresh = new Button();
			_cmdRefresh.Click += new EventHandler(cmdRefresh_Click_1);
			_chkPL = new CheckBox();
			_chkPL.CheckedChanged += new EventHandler(chkPL_CheckedChanged);
			DupeGrid = new DataGridView();
			DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
			_Frame1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)DupeGrid).BeginInit();
			SuspendLayout();
			// 
			// Frame1
			// 
			_Frame1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
			_Frame1.BackColor = SystemColors.Control;
			_Frame1.Controls.Add(_cmdJump);
			_Frame1.Controls.Add(_cmdNuke);
			_Frame1.Controls.Add(_cmdCLose);
			_Frame1.Controls.Add(_ChkConf);
			_Frame1.Controls.Add(_cmdRefresh);
			_Frame1.Controls.Add(_chkPL);
			_Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Frame1.ForeColor = SystemColors.ControlText;
			_Frame1.Location = new Point(8, 482);
			_Frame1.Name = "_Frame1";
			_Frame1.RightToLeft = RightToLeft.No;
			_Frame1.Size = new Size(538, 88);
			_Frame1.TabIndex = 2;
			_Frame1.TabStop = false;
			// 
			// cmdJump
			// 
			_cmdJump.BackColor = SystemColors.Control;
			_cmdJump.Cursor = Cursors.Default;
			_cmdJump.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJump.ForeColor = SystemColors.ControlText;
			_cmdJump.Location = new Point(6, 21);
			_cmdJump.Name = "_cmdJump";
			_cmdJump.RightToLeft = RightToLeft.No;
			_cmdJump.Size = new Size(105, 25);
			_cmdJump.TabIndex = 8;
			_cmdJump.Text = "&Jump To";
			_cmdJump.UseVisualStyleBackColor = true;
			// 
			// cmdNuke
			// 
			_cmdNuke.BackColor = SystemColors.Control;
			_cmdNuke.Cursor = Cursors.Default;
			_cmdNuke.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdNuke.ForeColor = SystemColors.ControlText;
			_cmdNuke.Location = new Point(6, 54);
			_cmdNuke.Name = "_cmdNuke";
			_cmdNuke.RightToLeft = RightToLeft.No;
			_cmdNuke.Size = new Size(105, 25);
			_cmdNuke.TabIndex = 7;
			_cmdNuke.Text = "&Delete Selected...";
			_cmdNuke.UseVisualStyleBackColor = true;
			// 
			// cmdCLose
			// 
			_cmdCLose.BackColor = SystemColors.Control;
			_cmdCLose.Cursor = Cursors.Default;
			_cmdCLose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdCLose.ForeColor = SystemColors.ControlText;
			_cmdCLose.Location = new Point(426, 56);
			_cmdCLose.Name = "_cmdCLose";
			_cmdCLose.RightToLeft = RightToLeft.No;
			_cmdCLose.Size = new Size(105, 25);
			_cmdCLose.TabIndex = 6;
			_cmdCLose.Text = "C&lose";
			_cmdCLose.UseVisualStyleBackColor = true;
			// 
			// ChkConf
			// 
			_ChkConf.BackColor = SystemColors.Control;
			_ChkConf.Checked = true;
			_ChkConf.CheckState = CheckState.Checked;
			_ChkConf.Cursor = Cursors.Default;
			_ChkConf.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_ChkConf.ForeColor = SystemColors.ControlText;
			_ChkConf.Location = new Point(231, 39);
			_ChkConf.Name = "_ChkConf";
			_ChkConf.RightToLeft = RightToLeft.No;
			_ChkConf.Size = new Size(133, 17);
			_ChkConf.TabIndex = 5;
			_ChkConf.Text = "Delete &Confirmation";
			_ChkConf.UseVisualStyleBackColor = false;
			// 
			// cmdRefresh
			// 
			_cmdRefresh.BackColor = SystemColors.Control;
			_cmdRefresh.Cursor = Cursors.Default;
			_cmdRefresh.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdRefresh.ForeColor = SystemColors.ControlText;
			_cmdRefresh.Location = new Point(118, 21);
			_cmdRefresh.Name = "_cmdRefresh";
			_cmdRefresh.RightToLeft = RightToLeft.No;
			_cmdRefresh.Size = new Size(105, 25);
			_cmdRefresh.TabIndex = 4;
			_cmdRefresh.Text = "&Refresh";
			_cmdRefresh.UseVisualStyleBackColor = true;
			// 
			// chkPL
			// 
			_chkPL.BackColor = SystemColors.Control;
			_chkPL.Cursor = Cursors.Default;
			_chkPL.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkPL.ForeColor = SystemColors.ControlText;
			_chkPL.Location = new Point(231, 18);
			_chkPL.Name = "_chkPL";
			_chkPL.RightToLeft = RightToLeft.No;
			_chkPL.Size = new Size(225, 21);
			_chkPL.TabIndex = 3;
			_chkPL.Text = "D&on't count channels with unique PL tones";
			_chkPL.UseVisualStyleBackColor = false;
			// 
			// DupeGrid
			// 
			DupeGrid.AccessibleDescription = "";
			DupeGrid.AllowUserToAddRows = false;
			DupeGrid.AllowUserToOrderColumns = true;
			DupeGrid.AllowUserToResizeColumns = false;
			DupeGrid.AllowUserToResizeRows = false;
			DupeGrid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			DupeGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
			DupeGrid.BackgroundColor = SystemColors.MenuBar;
			DupeGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			DupeGrid.Columns.AddRange(new DataGridViewColumn[] { DataGridViewTextBoxColumn1, DataGridViewTextBoxColumn2, DataGridViewTextBoxColumn3, DataGridViewTextBoxColumn4, DataGridViewTextBoxColumn8, DataGridViewTextBoxColumn9 });
			DupeGrid.Location = new Point(10, 12);
			DupeGrid.Name = "DupeGrid";
			DupeGrid.ReadOnly = true;
			DupeGrid.RowHeadersVisible = false;
			DupeGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			DupeGrid.ShowCellErrors = false;
			DupeGrid.ShowCellToolTips = false;
			DupeGrid.ShowEditingIcon = false;
			DupeGrid.ShowRowErrors = false;
			DupeGrid.Size = new Size(534, 459);
			DupeGrid.TabIndex = 3;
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
			DataGridViewTextBoxColumn2.HeaderText = "Tag";
			DataGridViewTextBoxColumn2.MinimumWidth = 150;
			DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
			DataGridViewTextBoxColumn2.ReadOnly = true;
			DataGridViewTextBoxColumn2.SortMode = DataGridViewColumnSortMode.NotSortable;
			DataGridViewTextBoxColumn2.Width = 150;
			// 
			// DataGridViewTextBoxColumn3
			// 
			DataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			DataGridViewTextBoxColumn3.HeaderText = "Freq/TGID";
			DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
			DataGridViewTextBoxColumn3.ReadOnly = true;
			DataGridViewTextBoxColumn3.SortMode = DataGridViewColumnSortMode.NotSortable;
			DataGridViewTextBoxColumn3.Width = 65;
			// 
			// DataGridViewTextBoxColumn4
			// 
			DataGridViewTextBoxColumn4.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn4.HeaderText = "Tone";
			DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
			DataGridViewTextBoxColumn4.ReadOnly = true;
			DataGridViewTextBoxColumn4.SortMode = DataGridViewColumnSortMode.NotSortable;
			DataGridViewTextBoxColumn4.Width = 38;
			// 
			// DataGridViewTextBoxColumn8
			// 
			DataGridViewTextBoxColumn8.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn8.HeaderText = "System";
			DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
			DataGridViewTextBoxColumn8.ReadOnly = true;
			DataGridViewTextBoxColumn8.SortMode = DataGridViewColumnSortMode.NotSortable;
			DataGridViewTextBoxColumn8.Width = 47;
			// 
			// DataGridViewTextBoxColumn9
			// 
			DataGridViewTextBoxColumn9.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			DataGridViewTextBoxColumn9.HeaderText = "Group";
			DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
			DataGridViewTextBoxColumn9.ReadOnly = true;
			DataGridViewTextBoxColumn9.Resizable = DataGridViewTriState.False;
			DataGridViewTextBoxColumn9.SortMode = DataGridViewColumnSortMode.NotSortable;
			// 
			// frmDupeN_N
			// 
			AutoScaleDimensions = new SizeF(6.0f, 13.0f);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(553, 578);
			Controls.Add(DupeGrid);
			Controls.Add(_Frame1);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "frmDupeN_N";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Duplicate Channel Finder";
			_Frame1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)DupeGrid).EndInit();
			ResumeLayout(false);

		}
		private GroupBox _Frame1;

		public virtual GroupBox Frame1
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _Frame1;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_Frame1 = value;
			}
		}
		private Button _cmdJump;

		public virtual Button cmdJump
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _cmdJump;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (_cmdJump != null)
				{
					_cmdJump.Click -= cmdJump_Click_1;
				}

				_cmdJump = value;
				if (_cmdJump != null)
				{
					_cmdJump.Click += cmdJump_Click_1;
				}
			}
		}
		private Button _cmdNuke;

		public virtual Button cmdNuke
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _cmdNuke;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (_cmdNuke != null)
				{
					_cmdNuke.Click -= cmdNuke_Click_1;
				}

				_cmdNuke = value;
				if (_cmdNuke != null)
				{
					_cmdNuke.Click += cmdNuke_Click_1;
				}
			}
		}
		private Button _cmdCLose;

		public virtual Button cmdCLose
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _cmdCLose;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (_cmdCLose != null)
				{
					_cmdCLose.Click -= cmdCLose_Click1;
				}

				_cmdCLose = value;
				if (_cmdCLose != null)
				{
					_cmdCLose.Click += cmdCLose_Click1;
				}
			}
		}
		private CheckBox _ChkConf;

		public virtual CheckBox ChkConf
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _ChkConf;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_ChkConf = value;
			}
		}
		private Button _cmdRefresh;

		public virtual Button cmdRefresh
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _cmdRefresh;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (_cmdRefresh != null)
				{
					_cmdRefresh.Click -= cmdRefresh_Click_1;
				}

				_cmdRefresh = value;
				if (_cmdRefresh != null)
				{
					_cmdRefresh.Click += cmdRefresh_Click_1;
				}
			}
		}
		private CheckBox _chkPL;

		public virtual CheckBox chkPL
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _chkPL;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				if (_chkPL != null)
				{
					_chkPL.CheckedChanged -= chkPL_CheckedChanged;
				}

				_chkPL = value;
				if (_chkPL != null)
				{
					_chkPL.CheckedChanged += chkPL_CheckedChanged;
				}
			}
		}
		private Button _cmdAutoNuke;

		public virtual Button cmdAutoNuke
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			get
			{
				return _cmdAutoNuke;
			}

			[MethodImpl(MethodImplOptions.Synchronized)]
			set
			{
				_cmdAutoNuke = value;
			}
		}
		internal DataGridView DupeGrid;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn2;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn3;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn4;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn8;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn9;
	}
}