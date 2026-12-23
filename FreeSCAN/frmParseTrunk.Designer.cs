using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmParseTrunk
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmParseTrunk() : base()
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
		public Button cmdClear;
		public CheckBox chkDelete;
		public Button cmdImportToSys;
		public RadioButton _optDelimit_4;
		public TextBox txtDelimit;
		public RadioButton _optDelimit_3;
		public RadioButton _optDelimit_2;
		public RadioButton _optDelimit_1;
		public RadioButton _optDelimit_0;
		public Label Label5;
		public GroupBox Frame1;
		public Button cmdClose;
		public Button cmdEZGrab;
		// Public WithEvents grdField As AxMSFlexGridLib.AxMSFlexGrid
		public Label Label6;
		public Label Label2;
		public Label _Label1_0;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label1;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optDelimit;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var DataGridViewCellStyle1 = new DataGridViewCellStyle();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmParseTrunk));
			ToolTip1 = new ToolTip(components);
			cmdClear = new Button();
			cmdClear.Click += new EventHandler(cmdClear_Click);
			chkDelete = new CheckBox();
			cmdImportToSys = new Button();
			cmdImportToSys.Click += new EventHandler(cmdImportToSys_Click);
			Frame1 = new GroupBox();
			_optDelimit_4 = new RadioButton();
			txtDelimit = new TextBox();
			_optDelimit_3 = new RadioButton();
			_optDelimit_2 = new RadioButton();
			_optDelimit_1 = new RadioButton();
			_optDelimit_0 = new RadioButton();
			Label5 = new Label();
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			cmdEZGrab = new Button();
			cmdEZGrab.Click += new EventHandler(cmdEZGrab_Click);
			Label6 = new Label();
			Label2 = new Label();
			_Label1_0 = new Label();
			Label1 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			optDelimit = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			grdField = new DataGridView();
			DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
			Column1 = new DataGridViewTextBoxColumn();
			Frame1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)Label1).BeginInit();
			((System.ComponentModel.ISupportInitialize)optDelimit).BeginInit();
			((System.ComponentModel.ISupportInitialize)grdField).BeginInit();
			SuspendLayout();
			// 
			// cmdClear
			// 
			cmdClear.BackColor = SystemColors.Control;
			cmdClear.Cursor = Cursors.Default;
			cmdClear.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClear.ForeColor = SystemColors.ControlText;
			cmdClear.Location = new Point(166, 248);
			cmdClear.Name = "cmdClear";
			cmdClear.RightToLeft = RightToLeft.No;
			cmdClear.Size = new Size(97, 25);
			cmdClear.TabIndex = 18;
			cmdClear.Text = "&Clear All";
			cmdClear.UseVisualStyleBackColor = true;
			// 
			// chkDelete
			// 
			chkDelete.BackColor = SystemColors.Control;
			chkDelete.Checked = true;
			chkDelete.CheckState = CheckState.Checked;
			chkDelete.Cursor = Cursors.Default;
			chkDelete.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkDelete.ForeColor = SystemColors.ControlText;
			chkDelete.Location = new Point(20, 69);
			chkDelete.Name = "chkDelete";
			chkDelete.RightToLeft = RightToLeft.No;
			chkDelete.Size = new Size(281, 17);
			chkDelete.TabIndex = 11;
			chkDelete.Text = "Clear the &list every time I click on Copy From Clipboard";
			chkDelete.UseVisualStyleBackColor = false;
			// 
			// cmdImportToSys
			// 
			cmdImportToSys.BackColor = SystemColors.Control;
			cmdImportToSys.Cursor = Cursors.Default;
			cmdImportToSys.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdImportToSys.ForeColor = SystemColors.ControlText;
			cmdImportToSys.Location = new Point(317, 425);
			cmdImportToSys.Name = "cmdImportToSys";
			cmdImportToSys.RightToLeft = RightToLeft.No;
			cmdImportToSys.Size = new Size(132, 25);
			cmdImportToSys.TabIndex = 9;
			cmdImportToSys.Text = "&2. Import Into FreeSCAN";
			cmdImportToSys.UseVisualStyleBackColor = true;
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(_optDelimit_4);
			Frame1.Controls.Add(txtDelimit);
			Frame1.Controls.Add(_optDelimit_3);
			Frame1.Controls.Add(_optDelimit_2);
			Frame1.Controls.Add(_optDelimit_1);
			Frame1.Controls.Add(_optDelimit_0);
			Frame1.Controls.Add(Label5);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(9, 90);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(322, 128);
			Frame1.TabIndex = 2;
			Frame1.TabStop = false;
			Frame1.Text = "Delimiter";
			// 
			// _optDelimit_4
			// 
			_optDelimit_4.BackColor = SystemColors.Control;
			_optDelimit_4.Cursor = Cursors.Default;
			_optDelimit_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optDelimit_4.ForeColor = SystemColors.ControlText;
			optDelimit.SetIndex(_optDelimit_4, 4);
			_optDelimit_4.Location = new Point(12, 73);
			_optDelimit_4.Name = "_optDelimit_4";
			_optDelimit_4.RightToLeft = RightToLeft.No;
			_optDelimit_4.Size = new Size(117, 17);
			_optDelimit_4.TabIndex = 19;
			_optDelimit_4.TabStop = true;
			_optDelimit_4.Text = "Carriage Return";
			_optDelimit_4.UseVisualStyleBackColor = false;
			// 
			// txtDelimit
			// 
			txtDelimit.AcceptsReturn = true;
			txtDelimit.BackColor = SystemColors.Window;
			txtDelimit.Cursor = Cursors.IBeam;
			txtDelimit.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtDelimit.ForeColor = SystemColors.WindowText;
			txtDelimit.Location = new Point(76, 92);
			txtDelimit.MaxLength = 9;
			txtDelimit.Name = "txtDelimit";
			txtDelimit.RightToLeft = RightToLeft.No;
			txtDelimit.Size = new Size(73, 20);
			txtDelimit.TabIndex = 7;
			txtDelimit.Text = " ";
			// 
			// _optDelimit_3
			// 
			_optDelimit_3.BackColor = SystemColors.Control;
			_optDelimit_3.Cursor = Cursors.Default;
			_optDelimit_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optDelimit_3.ForeColor = SystemColors.ControlText;
			optDelimit.SetIndex(_optDelimit_3, 3);
			_optDelimit_3.Location = new Point(12, 92);
			_optDelimit_3.Name = "_optDelimit_3";
			_optDelimit_3.RightToLeft = RightToLeft.No;
			_optDelimit_3.Size = new Size(65, 17);
			_optDelimit_3.TabIndex = 6;
			_optDelimit_3.TabStop = true;
			_optDelimit_3.Text = "Custom";
			_optDelimit_3.UseVisualStyleBackColor = false;
			// 
			// _optDelimit_2
			// 
			_optDelimit_2.BackColor = SystemColors.Control;
			_optDelimit_2.Cursor = Cursors.Default;
			_optDelimit_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optDelimit_2.ForeColor = SystemColors.ControlText;
			optDelimit.SetIndex(_optDelimit_2, 2);
			_optDelimit_2.Location = new Point(12, 54);
			_optDelimit_2.Name = "_optDelimit_2";
			_optDelimit_2.RightToLeft = RightToLeft.No;
			_optDelimit_2.Size = new Size(57, 17);
			_optDelimit_2.TabIndex = 5;
			_optDelimit_2.TabStop = true;
			_optDelimit_2.Text = "Space";
			_optDelimit_2.UseVisualStyleBackColor = false;
			// 
			// _optDelimit_1
			// 
			_optDelimit_1.BackColor = SystemColors.Control;
			_optDelimit_1.Cursor = Cursors.Default;
			_optDelimit_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optDelimit_1.ForeColor = SystemColors.ControlText;
			optDelimit.SetIndex(_optDelimit_1, 1);
			_optDelimit_1.Location = new Point(12, 35);
			_optDelimit_1.Name = "_optDelimit_1";
			_optDelimit_1.RightToLeft = RightToLeft.No;
			_optDelimit_1.Size = new Size(65, 17);
			_optDelimit_1.TabIndex = 4;
			_optDelimit_1.TabStop = true;
			_optDelimit_1.Text = "Comma";
			_optDelimit_1.UseVisualStyleBackColor = false;
			// 
			// _optDelimit_0
			// 
			_optDelimit_0.BackColor = SystemColors.Control;
			_optDelimit_0.Checked = true;
			_optDelimit_0.Cursor = Cursors.Default;
			_optDelimit_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optDelimit_0.ForeColor = SystemColors.ControlText;
			optDelimit.SetIndex(_optDelimit_0, 0);
			_optDelimit_0.Location = new Point(12, 16);
			_optDelimit_0.Name = "_optDelimit_0";
			_optDelimit_0.RightToLeft = RightToLeft.No;
			_optDelimit_0.Size = new Size(89, 17);
			_optDelimit_0.TabIndex = 3;
			_optDelimit_0.TabStop = true;
			_optDelimit_0.Text = "Auto/Tab*";
			_optDelimit_0.UseVisualStyleBackColor = false;
			// 
			// Label5
			// 
			Label5.BackColor = SystemColors.Control;
			Label5.Cursor = Cursors.Default;
			Label5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label5.ForeColor = SystemColors.ControlText;
			Label5.Location = new Point(172, 23);
			Label5.Name = "Label5";
			Label5.RightToLeft = RightToLeft.No;
			Label5.Size = new Size(118, 29);
			Label5.TabIndex = 8;
			Label5.Text = "*Recommended for RadioReference.com";
			// 
			// cmdClose
			// 
			cmdClose.BackColor = SystemColors.Control;
			cmdClose.Cursor = Cursors.Default;
			cmdClose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClose.ForeColor = SystemColors.ControlText;
			cmdClose.Location = new Point(317, 457);
			cmdClose.Name = "cmdClose";
			cmdClose.RightToLeft = RightToLeft.No;
			cmdClose.Size = new Size(132, 25);
			cmdClose.TabIndex = 1;
			cmdClose.Text = "3.           C&lose                ";
			cmdClose.UseVisualStyleBackColor = true;
			// 
			// cmdEZGrab
			// 
			cmdEZGrab.BackColor = SystemColors.Control;
			cmdEZGrab.Cursor = Cursors.Default;
			cmdEZGrab.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdEZGrab.ForeColor = SystemColors.ControlText;
			cmdEZGrab.Location = new Point(317, 393);
			cmdEZGrab.Name = "cmdEZGrab";
			cmdEZGrab.RightToLeft = RightToLeft.No;
			cmdEZGrab.Size = new Size(132, 25);
			cmdEZGrab.TabIndex = 0;
			cmdEZGrab.Text = "&1. Copy From Clipboard";
			cmdEZGrab.UseVisualStyleBackColor = true;
			// 
			// Label6
			// 
			Label6.BackColor = SystemColors.Control;
			Label6.Cursor = Cursors.Default;
			Label6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label6.ForeColor = SystemColors.ControlText;
			Label6.Location = new Point(16, 32);
			Label6.Name = "Label6";
			Label6.RightToLeft = RightToLeft.No;
			Label6.Size = new Size(409, 33);
			Label6.TabIndex = 17;
			Label6.Text = "To use it, neatly select a table from a website and copy to the clipboard. Then c" + "lick on Copy From Clip Board, then click on Import Into FreeSCAN.";
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(7, 225);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(116, 14);
			Label2.TabIndex = 16;
			Label2.Text = "Frequencies Detected:";
			// 
			// _Label1_0
			// 
			_Label1_0.AutoSize = true;
			_Label1_0.BackColor = SystemColors.Control;
			_Label1_0.Cursor = Cursors.Default;
			_Label1_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_0.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_0, 0);
			_Label1_0.Location = new Point(16, 16);
			_Label1_0.Name = "_Label1_0";
			_Label1_0.RightToLeft = RightToLeft.No;
			_Label1_0.Size = new Size(400, 14);
			_Label1_0.TabIndex = 15;
			_Label1_0.Text = "EZ-Grab is designed to import frequencies from a web site quickly and painlessly." + "";
			// 
			// grdField
			// 
			grdField.AccessibleDescription = "";
			grdField.AllowUserToAddRows = false;
			grdField.AllowUserToOrderColumns = true;
			grdField.AllowUserToResizeColumns = false;
			grdField.AllowUserToResizeRows = false;
			grdField.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
			grdField.BackgroundColor = SystemColors.MenuBar;
			grdField.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdField.Columns.AddRange(new DataGridViewColumn[] { DataGridViewTextBoxColumn1, Column1 });
			grdField.Location = new Point(8, 247);
			grdField.Name = "grdField";
			grdField.ReadOnly = true;
			grdField.RowHeadersVisible = false;
			grdField.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grdField.ShowCellErrors = false;
			grdField.ShowCellToolTips = false;
			grdField.ShowEditingIcon = false;
			grdField.ShowRowErrors = false;
			grdField.Size = new Size(149, 238);
			grdField.TabIndex = 41;
			// 
			// DataGridViewTextBoxColumn1
			// 
			DataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
			DataGridViewTextBoxColumn1.DefaultCellStyle = DataGridViewCellStyle1;
			DataGridViewTextBoxColumn1.HeaderText = "LCN";
			DataGridViewTextBoxColumn1.MinimumWidth = 40;
			DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			DataGridViewTextBoxColumn1.ReadOnly = true;
			DataGridViewTextBoxColumn1.Resizable = DataGridViewTriState.False;
			DataGridViewTextBoxColumn1.Width = 68;
			// 
			// Column1
			// 
			Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			Column1.HeaderText = "Freq";
			Column1.Name = "Column1";
			Column1.ReadOnly = true;
			Column1.Width = 68;
			// 
			// frmParseTrunk
			// 
			AcceptButton = cmdClose;
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(462, 489);
			Controls.Add(chkDelete);
			Controls.Add(grdField);
			Controls.Add(cmdClear);
			Controls.Add(cmdImportToSys);
			Controls.Add(Frame1);
			Controls.Add(cmdClose);
			Controls.Add(cmdEZGrab);
			Controls.Add(Label6);
			Controls.Add(Label2);
			Controls.Add(_Label1_0);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 29);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmParseTrunk";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "EZ-Grab";
			Frame1.ResumeLayout(false);
			Frame1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)Label1).EndInit();
			((System.ComponentModel.ISupportInitialize)optDelimit).EndInit();
			((System.ComponentModel.ISupportInitialize)grdField).EndInit();
			Load += new EventHandler(frmParseTrunk_Load);
			FormClosed += new FormClosedEventHandler(frmParseTrunk_FormClosed);
			ResumeLayout(false);
			PerformLayout();

		}
		internal DataGridView grdField;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;
		internal DataGridViewTextBoxColumn Column1;
		#endregion
	}
}