using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmParseTGID
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmParseTGID() : base()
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
		public Button cmdClear;
		public Button cmdEZGrab;
		public Button cmdClose;
		public RadioButton _optDelimit_4;
		public RadioButton _optDelimit_0;
		public RadioButton _optDelimit_1;
		public RadioButton _optDelimit_2;
		public RadioButton _optDelimit_3;
		public TextBox txtDelimit;
		public Label Label5;
		public GroupBox Frame1;
		public Button cmdImportToSys;
		public CheckBox chkKompress;
		public CheckBox chkNoChop;
		public CheckBox chkDelete;
		public CheckBox chkAutoField;
		public GroupBox Frame2;
		// Public WithEvents grdField As AxMSFlexGridLib.AxMSFlexGrid
		public Label _Label1_0;
		public Label Label2;
		public Label Label6;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label1;
		public Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray cmbField;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optDelimit;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmParseTGID));
			var DataGridViewCellStyle1 = new DataGridViewCellStyle();
			ToolTip1 = new ToolTip(components);
			cmdClear = new Button();
			cmdClear.Click += new EventHandler(cmdClear_Click);
			cmdEZGrab = new Button();
			cmdEZGrab.Click += new EventHandler(cmdEZGrab_Click);
			cmdClose = new Button();
			cmdClose.Click += new EventHandler(cmdClose_Click);
			Frame1 = new GroupBox();
			_optDelimit_4 = new RadioButton();
			_optDelimit_0 = new RadioButton();
			_optDelimit_1 = new RadioButton();
			_optDelimit_2 = new RadioButton();
			_optDelimit_3 = new RadioButton();
			txtDelimit = new TextBox();
			Label5 = new Label();
			cmdImportToSys = new Button();
			cmdImportToSys.Click += new EventHandler(cmdImportToSys_Click);
			Frame2 = new GroupBox();
			chkKompress = new CheckBox();
			chkNoChop = new CheckBox();
			chkDelete = new CheckBox();
			chkAutoField = new CheckBox();
			_Label1_0 = new Label();
			Label2 = new Label();
			Label6 = new Label();
			Label1 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			cmbField = new Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray(components);
			optDelimit = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			_cmbField_7 = new ComboBox();
			_cmbField_6 = new ComboBox();
			_cmbField_5 = new ComboBox();
			_cmbField_4 = new ComboBox();
			_cmbField_3 = new ComboBox();
			_cmbField_2 = new ComboBox();
			_cmbField_1 = new ComboBox();
			_cmbField_0 = new ComboBox();
			grdField = new DataGridView();
			grdField.CellContentClick += new DataGridViewCellEventHandler(DupeGrid_CellContentClick);
			DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
			Column1 = new DataGridViewTextBoxColumn();
			Column2 = new DataGridViewTextBoxColumn();
			Column3 = new DataGridViewTextBoxColumn();
			Column4 = new DataGridViewTextBoxColumn();
			Column5 = new DataGridViewTextBoxColumn();
			Column6 = new DataGridViewTextBoxColumn();
			Column7 = new DataGridViewTextBoxColumn();
			Frame1.SuspendLayout();
			Frame2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)Label1).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmbField).BeginInit();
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
			cmdClear.Location = new Point(232, 472);
			cmdClear.Name = "cmdClear";
			cmdClear.RightToLeft = RightToLeft.No;
			cmdClear.Size = new Size(97, 25);
			cmdClear.TabIndex = 31;
			cmdClear.Text = "&Clear All";
			cmdClear.UseVisualStyleBackColor = true;
			// 
			// cmdEZGrab
			// 
			cmdEZGrab.BackColor = SystemColors.Control;
			cmdEZGrab.Cursor = Cursors.Default;
			cmdEZGrab.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdEZGrab.ForeColor = SystemColors.ControlText;
			cmdEZGrab.Location = new Point(8, 470);
			cmdEZGrab.Name = "cmdEZGrab";
			cmdEZGrab.RightToLeft = RightToLeft.No;
			cmdEZGrab.Size = new Size(132, 25);
			cmdEZGrab.TabIndex = 26;
			cmdEZGrab.Text = "&1. Copy From Clipboard";
			cmdEZGrab.UseVisualStyleBackColor = true;
			// 
			// cmdClose
			// 
			cmdClose.BackColor = SystemColors.Control;
			cmdClose.Cursor = Cursors.Default;
			cmdClose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClose.ForeColor = SystemColors.ControlText;
			cmdClose.Location = new Point(8, 536);
			cmdClose.Name = "cmdClose";
			cmdClose.RightToLeft = RightToLeft.No;
			cmdClose.Size = new Size(133, 25);
			cmdClose.TabIndex = 25;
			cmdClose.Text = "3.           C&lose                ";
			cmdClose.UseVisualStyleBackColor = true;
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(_optDelimit_4);
			Frame1.Controls.Add(_optDelimit_0);
			Frame1.Controls.Add(_optDelimit_1);
			Frame1.Controls.Add(_optDelimit_2);
			Frame1.Controls.Add(_optDelimit_3);
			Frame1.Controls.Add(txtDelimit);
			Frame1.Controls.Add(Label5);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(368, 64);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(193, 155);
			Frame1.TabIndex = 13;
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
			_optDelimit_4.Location = new Point(16, 67);
			_optDelimit_4.Name = "_optDelimit_4";
			_optDelimit_4.RightToLeft = RightToLeft.No;
			_optDelimit_4.Size = new Size(117, 17);
			_optDelimit_4.TabIndex = 34;
			_optDelimit_4.TabStop = true;
			_optDelimit_4.Text = "Carriage Return";
			_optDelimit_4.UseVisualStyleBackColor = false;
			// 
			// _optDelimit_0
			// 
			_optDelimit_0.BackColor = SystemColors.Control;
			_optDelimit_0.Checked = true;
			_optDelimit_0.Cursor = Cursors.Default;
			_optDelimit_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optDelimit_0.ForeColor = SystemColors.ControlText;
			optDelimit.SetIndex(_optDelimit_0, 0);
			_optDelimit_0.Location = new Point(16, 16);
			_optDelimit_0.Name = "_optDelimit_0";
			_optDelimit_0.RightToLeft = RightToLeft.No;
			_optDelimit_0.Size = new Size(89, 17);
			_optDelimit_0.TabIndex = 18;
			_optDelimit_0.TabStop = true;
			_optDelimit_0.Text = "Auto/Tab*";
			_optDelimit_0.UseVisualStyleBackColor = false;
			// 
			// _optDelimit_1
			// 
			_optDelimit_1.BackColor = SystemColors.Control;
			_optDelimit_1.Cursor = Cursors.Default;
			_optDelimit_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optDelimit_1.ForeColor = SystemColors.ControlText;
			optDelimit.SetIndex(_optDelimit_1, 1);
			_optDelimit_1.Location = new Point(16, 33);
			_optDelimit_1.Name = "_optDelimit_1";
			_optDelimit_1.RightToLeft = RightToLeft.No;
			_optDelimit_1.Size = new Size(65, 17);
			_optDelimit_1.TabIndex = 17;
			_optDelimit_1.TabStop = true;
			_optDelimit_1.Text = "Comma";
			_optDelimit_1.UseVisualStyleBackColor = false;
			// 
			// _optDelimit_2
			// 
			_optDelimit_2.BackColor = SystemColors.Control;
			_optDelimit_2.Cursor = Cursors.Default;
			_optDelimit_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optDelimit_2.ForeColor = SystemColors.ControlText;
			optDelimit.SetIndex(_optDelimit_2, 2);
			_optDelimit_2.Location = new Point(16, 50);
			_optDelimit_2.Name = "_optDelimit_2";
			_optDelimit_2.RightToLeft = RightToLeft.No;
			_optDelimit_2.Size = new Size(57, 17);
			_optDelimit_2.TabIndex = 16;
			_optDelimit_2.TabStop = true;
			_optDelimit_2.Text = "Space";
			_optDelimit_2.UseVisualStyleBackColor = false;
			// 
			// _optDelimit_3
			// 
			_optDelimit_3.BackColor = SystemColors.Control;
			_optDelimit_3.Cursor = Cursors.Default;
			_optDelimit_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optDelimit_3.ForeColor = SystemColors.ControlText;
			optDelimit.SetIndex(_optDelimit_3, 3);
			_optDelimit_3.Location = new Point(16, 84);
			_optDelimit_3.Name = "_optDelimit_3";
			_optDelimit_3.RightToLeft = RightToLeft.No;
			_optDelimit_3.Size = new Size(65, 17);
			_optDelimit_3.TabIndex = 15;
			_optDelimit_3.TabStop = true;
			_optDelimit_3.Text = "Custom";
			_optDelimit_3.UseVisualStyleBackColor = false;
			// 
			// txtDelimit
			// 
			txtDelimit.AcceptsReturn = true;
			txtDelimit.BackColor = SystemColors.Window;
			txtDelimit.Cursor = Cursors.IBeam;
			txtDelimit.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtDelimit.ForeColor = SystemColors.WindowText;
			txtDelimit.Location = new Point(85, 84);
			txtDelimit.MaxLength = 8;
			txtDelimit.Name = "txtDelimit";
			txtDelimit.RightToLeft = RightToLeft.No;
			txtDelimit.Size = new Size(49, 20);
			txtDelimit.TabIndex = 14;
			txtDelimit.Text = " ";
			// 
			// Label5
			// 
			Label5.BackColor = SystemColors.Control;
			Label5.Cursor = Cursors.Default;
			Label5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label5.ForeColor = SystemColors.ControlText;
			Label5.Location = new Point(8, 112);
			Label5.Name = "Label5";
			Label5.RightToLeft = RightToLeft.No;
			Label5.Size = new Size(177, 39);
			Label5.TabIndex = 19;
			Label5.Text = "*Recommended for RadioReference.com with Firefox";
			// 
			// cmdImportToSys
			// 
			cmdImportToSys.BackColor = SystemColors.Control;
			cmdImportToSys.Cursor = Cursors.Default;
			cmdImportToSys.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdImportToSys.ForeColor = SystemColors.ControlText;
			cmdImportToSys.Location = new Point(8, 504);
			cmdImportToSys.Name = "cmdImportToSys";
			cmdImportToSys.RightToLeft = RightToLeft.No;
			cmdImportToSys.Size = new Size(132, 25);
			cmdImportToSys.TabIndex = 8;
			cmdImportToSys.Text = "&2. Import Into FreeSCAN";
			cmdImportToSys.UseVisualStyleBackColor = true;
			// 
			// Frame2
			// 
			Frame2.BackColor = SystemColors.Control;
			Frame2.Controls.Add(chkKompress);
			Frame2.Controls.Add(chkNoChop);
			Frame2.Controls.Add(chkDelete);
			Frame2.Controls.Add(chkAutoField);
			Frame2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame2.ForeColor = SystemColors.ControlText;
			Frame2.Location = new Point(12, 64);
			Frame2.Name = "Frame2";
			Frame2.RightToLeft = RightToLeft.No;
			Frame2.Size = new Size(345, 107);
			Frame2.TabIndex = 5;
			Frame2.TabStop = false;
			Frame2.Text = "Options";
			// 
			// chkKompress
			// 
			chkKompress.BackColor = SystemColors.Control;
			chkKompress.Checked = true;
			chkKompress.CheckState = CheckState.Checked;
			chkKompress.Cursor = Cursors.Default;
			chkKompress.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkKompress.ForeColor = SystemColors.ControlText;
			chkKompress.Location = new Point(8, 82);
			chkKompress.Name = "chkKompress";
			chkKompress.RightToLeft = RightToLeft.No;
			chkKompress.Size = new Size(313, 22);
			chkKompress.TabIndex = 33;
			chkKompress.Text = "Automatically &shrink and abbreviate long channel names";
			chkKompress.UseVisualStyleBackColor = false;
			// 
			// chkNoChop
			// 
			chkNoChop.BackColor = SystemColors.Control;
			chkNoChop.Cursor = Cursors.Default;
			chkNoChop.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkNoChop.ForeColor = SystemColors.ControlText;
			chkNoChop.Location = new Point(8, 60);
			chkNoChop.Name = "chkNoChop";
			chkNoChop.RightToLeft = RightToLeft.No;
			chkNoChop.Size = new Size(321, 22);
			chkNoChop.TabIndex = 32;
			chkNoChop.Text = "If a name is longer than 16 characters, keep the last part rather than the first";
			chkNoChop.UseVisualStyleBackColor = false;
			// 
			// chkDelete
			// 
			chkDelete.BackColor = SystemColors.Control;
			chkDelete.Checked = true;
			chkDelete.CheckState = CheckState.Checked;
			chkDelete.Cursor = Cursors.Default;
			chkDelete.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkDelete.ForeColor = SystemColors.ControlText;
			chkDelete.Location = new Point(8, 16);
			chkDelete.Name = "chkDelete";
			chkDelete.RightToLeft = RightToLeft.No;
			chkDelete.Size = new Size(281, 22);
			chkDelete.TabIndex = 7;
			chkDelete.Text = "Clear the &list every time I click on Copy From Clipboard";
			chkDelete.UseVisualStyleBackColor = false;
			// 
			// chkAutoField
			// 
			chkAutoField.BackColor = SystemColors.Control;
			chkAutoField.Checked = true;
			chkAutoField.CheckState = CheckState.Checked;
			chkAutoField.Cursor = Cursors.Default;
			chkAutoField.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkAutoField.ForeColor = SystemColors.ControlText;
			chkAutoField.Location = new Point(8, 38);
			chkAutoField.Name = "chkAutoField";
			chkAutoField.RightToLeft = RightToLeft.No;
			chkAutoField.Size = new Size(305, 22);
			chkAutoField.TabIndex = 6;
			chkAutoField.Text = "&Guess which columns are frequencies, description etc.";
			chkAutoField.UseVisualStyleBackColor = false;
			// 
			// _Label1_0
			// 
			_Label1_0.AutoSize = true;
			_Label1_0.BackColor = SystemColors.Control;
			_Label1_0.Cursor = Cursors.Default;
			_Label1_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_0.ForeColor = SystemColors.ControlText;
			Label1.SetIndex(_Label1_0, 0);
			_Label1_0.Location = new Point(16, 8);
			_Label1_0.Name = "_Label1_0";
			_Label1_0.RightToLeft = RightToLeft.No;
			_Label1_0.Size = new Size(400, 14);
			_Label1_0.TabIndex = 30;
			_Label1_0.Text = "EZ-Grab is designed to import frequencies from a web site quickly and painlessly." + "";
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(10, 204);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(155, 14);
			Label2.TabIndex = 29;
			Label2.Text = "This field should be treated as:";
			// 
			// Label6
			// 
			Label6.BackColor = SystemColors.Control;
			Label6.Cursor = Cursors.Default;
			Label6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label6.ForeColor = SystemColors.ControlText;
			Label6.Location = new Point(16, 24);
			Label6.Name = "Label6";
			Label6.RightToLeft = RightToLeft.No;
			Label6.Size = new Size(541, 46);
			Label6.TabIndex = 27;
			Label6.Text = resources.GetString("Label6.Text");
			// 
			// _cmbField_7
			// 
			_cmbField_7.BackColor = SystemColors.Window;
			_cmbField_7.Cursor = Cursors.Default;
			_cmbField_7.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbField_7.DropDownWidth = 120;
			_cmbField_7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbField_7.ForeColor = SystemColors.WindowText;
			_cmbField_7.Location = new Point(487, 222);
			_cmbField_7.Name = "_cmbField_7";
			_cmbField_7.RightToLeft = RightToLeft.No;
			_cmbField_7.Size = new Size(72, 22);
			_cmbField_7.TabIndex = 39;
			// 
			// _cmbField_6
			// 
			_cmbField_6.BackColor = SystemColors.Window;
			_cmbField_6.Cursor = Cursors.Default;
			_cmbField_6.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbField_6.DropDownWidth = 120;
			_cmbField_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbField_6.ForeColor = SystemColors.WindowText;
			_cmbField_6.Location = new Point(419, 222);
			_cmbField_6.Name = "_cmbField_6";
			_cmbField_6.RightToLeft = RightToLeft.No;
			_cmbField_6.Size = new Size(68, 22);
			_cmbField_6.TabIndex = 38;
			// 
			// _cmbField_5
			// 
			_cmbField_5.BackColor = SystemColors.Window;
			_cmbField_5.Cursor = Cursors.Default;
			_cmbField_5.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbField_5.DropDownWidth = 120;
			_cmbField_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbField_5.ForeColor = SystemColors.WindowText;
			_cmbField_5.Location = new Point(351, 222);
			_cmbField_5.Name = "_cmbField_5";
			_cmbField_5.RightToLeft = RightToLeft.No;
			_cmbField_5.Size = new Size(68, 22);
			_cmbField_5.TabIndex = 37;
			// 
			// _cmbField_4
			// 
			_cmbField_4.BackColor = SystemColors.Window;
			_cmbField_4.Cursor = Cursors.Default;
			_cmbField_4.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbField_4.DropDownWidth = 120;
			_cmbField_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbField_4.ForeColor = SystemColors.WindowText;
			_cmbField_4.Location = new Point(283, 222);
			_cmbField_4.Name = "_cmbField_4";
			_cmbField_4.RightToLeft = RightToLeft.No;
			_cmbField_4.Size = new Size(68, 22);
			_cmbField_4.TabIndex = 36;
			// 
			// _cmbField_3
			// 
			_cmbField_3.BackColor = SystemColors.Window;
			_cmbField_3.Cursor = Cursors.Default;
			_cmbField_3.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbField_3.DropDownWidth = 120;
			_cmbField_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbField_3.ForeColor = SystemColors.WindowText;
			_cmbField_3.Location = new Point(215, 222);
			_cmbField_3.Name = "_cmbField_3";
			_cmbField_3.RightToLeft = RightToLeft.No;
			_cmbField_3.Size = new Size(68, 22);
			_cmbField_3.TabIndex = 35;
			// 
			// _cmbField_2
			// 
			_cmbField_2.BackColor = SystemColors.Window;
			_cmbField_2.Cursor = Cursors.Default;
			_cmbField_2.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbField_2.DropDownWidth = 120;
			_cmbField_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbField_2.ForeColor = SystemColors.WindowText;
			_cmbField_2.Location = new Point(147, 222);
			_cmbField_2.Name = "_cmbField_2";
			_cmbField_2.RightToLeft = RightToLeft.No;
			_cmbField_2.Size = new Size(68, 22);
			_cmbField_2.TabIndex = 34;
			// 
			// _cmbField_1
			// 
			_cmbField_1.BackColor = SystemColors.Window;
			_cmbField_1.Cursor = Cursors.Default;
			_cmbField_1.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbField_1.DropDownWidth = 120;
			_cmbField_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbField_1.ForeColor = SystemColors.WindowText;
			_cmbField_1.Location = new Point(79, 222);
			_cmbField_1.Name = "_cmbField_1";
			_cmbField_1.RightToLeft = RightToLeft.No;
			_cmbField_1.Size = new Size(68, 22);
			_cmbField_1.TabIndex = 33;
			// 
			// _cmbField_0
			// 
			_cmbField_0.BackColor = SystemColors.Window;
			_cmbField_0.Cursor = Cursors.Default;
			_cmbField_0.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbField_0.DropDownWidth = 120;
			_cmbField_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbField_0.ForeColor = SystemColors.WindowText;
			_cmbField_0.Location = new Point(11, 222);
			_cmbField_0.Name = "_cmbField_0";
			_cmbField_0.RightToLeft = RightToLeft.No;
			_cmbField_0.Size = new Size(68, 22);
			_cmbField_0.TabIndex = 32;
			// 
			// grdField
			// 
			grdField.AccessibleDescription = "";
			grdField.AllowUserToAddRows = false;
			grdField.AllowUserToOrderColumns = true;
			grdField.AllowUserToResizeColumns = false;
			grdField.AllowUserToResizeRows = false;
			grdField.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			grdField.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
			grdField.BackgroundColor = SystemColors.MenuBar;
			grdField.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdField.Columns.AddRange(new DataGridViewColumn[] { DataGridViewTextBoxColumn1, Column1, Column2, Column3, Column4, Column5, Column6, Column7 });
			grdField.Location = new Point(12, 248);
			grdField.Name = "grdField";
			grdField.ReadOnly = true;
			grdField.RowHeadersVisible = false;
			grdField.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grdField.ShowCellErrors = false;
			grdField.ShowEditingIcon = false;
			grdField.ShowRowErrors = false;
			grdField.Size = new Size(548, 216);
			grdField.TabIndex = 40;
			// 
			// DataGridViewTextBoxColumn1
			// 
			DataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
			DataGridViewTextBoxColumn1.DefaultCellStyle = DataGridViewCellStyle1;
			DataGridViewTextBoxColumn1.HeaderText = "       1";
			DataGridViewTextBoxColumn1.MinimumWidth = 40;
			DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			DataGridViewTextBoxColumn1.ReadOnly = true;
			DataGridViewTextBoxColumn1.Resizable = DataGridViewTriState.False;
			DataGridViewTextBoxColumn1.ToolTipText = "1";
			DataGridViewTextBoxColumn1.Width = 68;
			// 
			// Column1
			// 
			Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			Column1.HeaderText = "       2";
			Column1.Name = "Column1";
			Column1.ReadOnly = true;
			Column1.Width = 68;
			// 
			// Column2
			// 
			Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			Column2.HeaderText = "       3";
			Column2.Name = "Column2";
			Column2.ReadOnly = true;
			Column2.Width = 68;
			// 
			// Column3
			// 
			Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			Column3.HeaderText = "       4";
			Column3.Name = "Column3";
			Column3.ReadOnly = true;
			Column3.Width = 68;
			// 
			// Column4
			// 
			Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			Column4.HeaderText = "       5";
			Column4.Name = "Column4";
			Column4.ReadOnly = true;
			Column4.Width = 68;
			// 
			// Column5
			// 
			Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			Column5.HeaderText = "       6";
			Column5.Name = "Column5";
			Column5.ReadOnly = true;
			Column5.Width = 68;
			// 
			// Column6
			// 
			Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			Column6.HeaderText = "       7";
			Column6.Name = "Column6";
			Column6.ReadOnly = true;
			Column6.Width = 68;
			// 
			// Column7
			// 
			Column7.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			Column7.HeaderText = "       8";
			Column7.Name = "Column7";
			Column7.ReadOnly = true;
			Column7.Width = 68;
			// 
			// frmParseTGID
			// 
			AcceptButton = cmdClose;
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(590, 569);
			Controls.Add(grdField);
			Controls.Add(_cmbField_7);
			Controls.Add(_cmbField_6);
			Controls.Add(_cmbField_5);
			Controls.Add(_cmbField_4);
			Controls.Add(_cmbField_3);
			Controls.Add(_cmbField_2);
			Controls.Add(_cmbField_1);
			Controls.Add(_cmbField_0);
			Controls.Add(cmdClear);
			Controls.Add(cmdEZGrab);
			Controls.Add(cmdClose);
			Controls.Add(Frame1);
			Controls.Add(cmdImportToSys);
			Controls.Add(Frame2);
			Controls.Add(_Label1_0);
			Controls.Add(Label2);
			Controls.Add(Label6);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(4, 23);
			Name = "frmParseTGID";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "EZ-Grab!";
			Frame1.ResumeLayout(false);
			Frame1.PerformLayout();
			Frame2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)Label1).EndInit();
			((System.ComponentModel.ISupportInitialize)cmbField).EndInit();
			((System.ComponentModel.ISupportInitialize)optDelimit).EndInit();
			((System.ComponentModel.ISupportInitialize)grdField).EndInit();
			Load += new EventHandler(frmParseTGID_Load);
			FormClosed += new FormClosedEventHandler(frmParseTGID_FormClosed);
			ResumeLayout(false);
			PerformLayout();

		}
		public ComboBox _cmbField_7;
		public ComboBox _cmbField_6;
		public ComboBox _cmbField_5;
		public ComboBox _cmbField_4;
		public ComboBox _cmbField_3;
		public ComboBox _cmbField_2;
		public ComboBox _cmbField_1;
		public ComboBox _cmbField_0;
		internal DataGridView grdField;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;
		internal DataGridViewTextBoxColumn Column1;
		internal DataGridViewTextBoxColumn Column2;
		internal DataGridViewTextBoxColumn Column3;
		internal DataGridViewTextBoxColumn Column4;
		internal DataGridViewTextBoxColumn Column5;
		internal DataGridViewTextBoxColumn Column6;
		internal DataGridViewTextBoxColumn Column7;
		#endregion
	}
}