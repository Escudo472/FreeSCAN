using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmViewInvalids
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmViewInvalids() : base()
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

		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var DataGridViewCellStyle1 = new DataGridViewCellStyle();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmViewInvalids));
			ToolTip1 = new ToolTip(components);
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			grdChan = new DataGridView();
			DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
			Column1 = new DataGridViewTextBoxColumn();
			Column2 = new DataGridViewTextBoxColumn();
			Column3 = new DataGridViewTextBoxColumn();
			((System.ComponentModel.ISupportInitialize)grdChan).BeginInit();
			SuspendLayout();
			// 
			// cmdClose
			// 
			cmdClose.BackColor = SystemColors.Control;
			cmdClose.Cursor = Cursors.Default;
			cmdClose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClose.ForeColor = SystemColors.ControlText;
			cmdClose.Location = new Point(402, 354);
			cmdClose.Name = "cmdClose";
			cmdClose.RightToLeft = RightToLeft.No;
			cmdClose.Size = new Size(97, 28);
			cmdClose.TabIndex = 1;
			cmdClose.Text = "&Close";
			cmdClose.UseVisualStyleBackColor = false;
			// 
			// grdChan
			// 
			grdChan.AccessibleDescription = "";
			grdChan.AllowUserToAddRows = false;
			grdChan.AllowUserToOrderColumns = true;
			grdChan.AllowUserToResizeColumns = false;
			grdChan.AllowUserToResizeRows = false;
			grdChan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			grdChan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
			grdChan.BackgroundColor = SystemColors.MenuBar;
			grdChan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdChan.Columns.AddRange(new DataGridViewColumn[] { DataGridViewTextBoxColumn1, Column1, Column2, Column3 });
			grdChan.Location = new Point(2, 3);
			grdChan.Name = "grdChan";
			grdChan.ReadOnly = true;
			grdChan.RowHeadersVisible = false;
			grdChan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grdChan.ShowCellErrors = false;
			grdChan.ShowCellToolTips = false;
			grdChan.ShowEditingIcon = false;
			grdChan.ShowRowErrors = false;
			grdChan.Size = new Size(500, 344);
			grdChan.TabIndex = 42;
			// 
			// DataGridViewTextBoxColumn1
			// 
			DataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
			DataGridViewTextBoxColumn1.DefaultCellStyle = DataGridViewCellStyle1;
			DataGridViewTextBoxColumn1.HeaderText = "System";
			DataGridViewTextBoxColumn1.MinimumWidth = 40;
			DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			DataGridViewTextBoxColumn1.ReadOnly = true;
			DataGridViewTextBoxColumn1.Resizable = DataGridViewTriState.False;
			DataGridViewTextBoxColumn1.Width = 68;
			// 
			// Column1
			// 
			Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			Column1.HeaderText = "Group";
			Column1.Name = "Column1";
			Column1.ReadOnly = true;
			Column1.Width = 62;
			// 
			// Column2
			// 
			Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			Column2.HeaderText = "Display";
			Column2.Name = "Column2";
			Column2.ReadOnly = true;
			Column2.Width = 67;
			// 
			// Column3
			// 
			Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			Column3.HeaderText = "Freq/TGID";
			Column3.Name = "Column3";
			Column3.ReadOnly = true;
			// 
			// frmViewInvalids
			// 
			AcceptButton = cmdClose;
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(506, 394);
			Controls.Add(grdChan);
			Controls.Add(cmdClose);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 24);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmViewInvalids";
			RightToLeft = RightToLeft.No;
			Text = "Invalid Channels";
			((System.ComponentModel.ISupportInitialize)grdChan).EndInit();
			ResumeLayout(false);

		}
		internal DataGridView grdChan;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;
		internal DataGridViewTextBoxColumn Column1;
		internal DataGridViewTextBoxColumn Column2;
		internal DataGridViewTextBoxColumn Column3;
		#endregion
	}
}