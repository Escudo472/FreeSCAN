using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmGPS
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmGPS() : base()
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
		public ComboBox cmbRange;
		public ComboBox cmbLong;
		public ComboBox cmbLat;
		public TextBox txtLongDMS;
		public TextBox txtLatDMS;
		public Label Label3;
		public Label _Label4_0;
		public GroupBox Frame2;
		public Button cmdCancelGPS;
		public Button cmdApplyGPS;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label4;
		public Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray txtDMS;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			Label Label7;
			Label Label6;
			Label Label11;
			Label Label12;
			Label Label13;
			Label Label14;
			Label Label15;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGPS));
			ToolTip1 = new ToolTip(components);
			cmdShrink = new Button();
			cmdShrink.Click += new EventHandler(cmdShrink_Click);
			Frame2 = new GroupBox();
			Label2 = new Label();
			Label1 = new Label();
			txtGPS = new TextBox();
			cmdViewDMS = new Button();
			cmdViewDMS.Click += new EventHandler(cmdViewDMS_Click);
			cmbRange = new ComboBox();
			cmbLong = new ComboBox();
			cmbLat = new ComboBox();
			txtLongDMS = new TextBox();
			txtLatDMS = new TextBox();
			Label3 = new Label();
			_Label4_0 = new Label();
			MiniWeb = new WebBrowser();
			cmdCancelGPS = new Button();
			cmdCancelGPS.Click += new EventHandler(cmdCancelGPS_Click);
			cmdApplyGPS = new Button();
			cmdApplyGPS.Click += new EventHandler(cmdApplyGPS_Click);
			Label4 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			txtDMS = new Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(components);
			GroupBox1 = new GroupBox();
			lblGoogleAddress = new Label();
			lblZIPLat = new Label();
			lblZIPLong = new Label();
			cmdViewStreetTip = new Button();
			cmdImportStreet = new Button();
			cmdImportStreet.Click += new EventHandler(cmdImportStreet_Click);
			cmdViewStreet = new Button();
			cmdViewStreet.Click += new EventHandler(cmdViewStreet_Click);
			cmdLookUpStreet = new Button();
			cmdLookUpStreet.Click += new EventHandler(cmdLookUpStreet_Click);
			txtAdd0 = new TextBox();
			GroupBox2 = new GroupBox();
			lblDMSLat = new Label();
			lblDMSLong = new Label();
			txtLongDEC = new TextBox();
			txtLatDEC = new TextBox();
			cmdImportDec = new Button();
			cmdImportDec.Click += new EventHandler(cmdImportDec_Click);
			cmdViewDeg = new Button();
			cmdViewDeg.Click += new EventHandler(cmdViewDeg_Click);
			cmdConvertToDMS = new Button();
			cmdConvertToDMS.Click += new EventHandler(cmdConvertToDMS_Click);
			WebSee = new WebBrowser();
			TmrClose = new Timer(components);
			TmrClose.Tick += new EventHandler(Timer1_Tick);
			TmrOpen = new Timer(components);
			TmrOpen.Tick += new EventHandler(TmrOpen_Tick);
			Label7 = new Label();
			Label6 = new Label();
			Label11 = new Label();
			Label12 = new Label();
			Label13 = new Label();
			Label14 = new Label();
			Label15 = new Label();
			Frame2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)Label4).BeginInit();
			((System.ComponentModel.ISupportInitialize)txtDMS).BeginInit();
			GroupBox1.SuspendLayout();
			GroupBox2.SuspendLayout();
			SuspendLayout();
			// 
			// Label7
			// 
			Label7.AutoSize = true;
			Label7.BackColor = SystemColors.Control;
			Label7.Cursor = Cursors.Default;
			Label7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label7.ForeColor = SystemColors.ControlText;
			Label7.Location = new Point(9, 27);
			Label7.Name = "Label7";
			Label7.RightToLeft = RightToLeft.No;
			Label7.Size = new Size(167, 14);
			Label7.TabIndex = 21;
			Label7.Text = "Address, Zip Code, or Land mark";
			ToolTip1.SetToolTip(Label7, "Enter street address, description, or a zip or postal code");
			// 
			// Label6
			// 
			Label6.AutoSize = true;
			Label6.BackColor = SystemColors.Control;
			Label6.Cursor = Cursors.Default;
			Label6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label6.ForeColor = SystemColors.ControlText;
			Label6.Location = new Point(126, 207);
			Label6.Name = "Label6";
			Label6.RightToLeft = RightToLeft.No;
			Label6.Size = new Size(34, 14);
			Label6.TabIndex = 30;
			Label6.Text = "Long:";
			// 
			// Label11
			// 
			Label11.AutoSize = true;
			Label11.BackColor = SystemColors.Control;
			Label11.Cursor = Cursors.Default;
			Label11.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label11.ForeColor = SystemColors.ControlText;
			Label11.Location = new Point(126, 195);
			Label11.Name = "Label11";
			Label11.RightToLeft = RightToLeft.No;
			Label11.Size = new Size(25, 14);
			Label11.TabIndex = 29;
			Label11.Text = "Lat:";
			// 
			// Label12
			// 
			Label12.AutoSize = true;
			Label12.BackColor = SystemColors.Control;
			Label12.Cursor = Cursors.Default;
			Label12.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label12.ForeColor = SystemColors.ControlText;
			Label12.Location = new Point(120, 104);
			Label12.Name = "Label12";
			Label12.RightToLeft = RightToLeft.No;
			Label12.Size = new Size(34, 14);
			Label12.TabIndex = 30;
			Label12.Text = "Long:";
			// 
			// Label13
			// 
			Label13.AutoSize = true;
			Label13.BackColor = SystemColors.Control;
			Label13.Cursor = Cursors.Default;
			Label13.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label13.ForeColor = SystemColors.ControlText;
			Label13.Location = new Point(120, 88);
			Label13.Name = "Label13";
			Label13.RightToLeft = RightToLeft.No;
			Label13.Size = new Size(25, 14);
			Label13.TabIndex = 29;
			Label13.Text = "Lat:";
			// 
			// Label14
			// 
			Label14.AutoSize = true;
			Label14.BackColor = SystemColors.Control;
			Label14.Cursor = Cursors.Default;
			Label14.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label14.ForeColor = SystemColors.ControlText;
			Label14.Location = new Point(17, 56);
			Label14.Name = "Label14";
			Label14.RightToLeft = RightToLeft.No;
			Label14.Size = new Size(57, 14);
			Label14.TabIndex = 37;
			Label14.Text = "Longitude:";
			// 
			// Label15
			// 
			Label15.AutoSize = true;
			Label15.BackColor = SystemColors.Control;
			Label15.Cursor = Cursors.Default;
			Label15.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label15.ForeColor = SystemColors.ControlText;
			Label15.Location = new Point(29, 27);
			Label15.Name = "Label15";
			Label15.RightToLeft = RightToLeft.No;
			Label15.Size = new Size(48, 14);
			Label15.TabIndex = 36;
			Label15.Text = "Latitude:";
			// 
			// cmdShrink
			// 
			cmdShrink.Anchor = AnchorStyles.Top | AnchorStyles.Right;
			cmdShrink.Location = new Point(821, 226);
			cmdShrink.Name = "cmdShrink";
			cmdShrink.Size = new Size(17, 27);
			cmdShrink.TabIndex = 23;
			cmdShrink.Text = "<";
			ToolTip1.SetToolTip(cmdShrink, "Hide the map");
			cmdShrink.UseVisualStyleBackColor = true;
			cmdShrink.Visible = false;
			// 
			// Frame2
			// 
			Frame2.BackColor = SystemColors.Control;
			Frame2.Controls.Add(Label2);
			Frame2.Controls.Add(Label1);
			Frame2.Controls.Add(txtGPS);
			Frame2.Controls.Add(cmdViewDMS);
			Frame2.Controls.Add(cmbRange);
			Frame2.Controls.Add(cmbLong);
			Frame2.Controls.Add(cmbLat);
			Frame2.Controls.Add(txtLongDMS);
			Frame2.Controls.Add(txtLatDMS);
			Frame2.Controls.Add(Label3);
			Frame2.Controls.Add(_Label4_0);
			Frame2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame2.ForeColor = SystemColors.ControlText;
			Frame2.Location = new Point(8, 6);
			Frame2.Name = "Frame2";
			Frame2.RightToLeft = RightToLeft.No;
			Frame2.Size = new Size(318, 147);
			Frame2.TabIndex = 13;
			Frame2.TabStop = false;
			Frame2.Text = "Coordinates in Lat/Lon DEG format";
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(9, 59);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(235, 14);
			Label2.TabIndex = 21;
			Label2.Text = "Enter latitude, then longitude in decimal degrees";
			// 
			// Label1
			// 
			Label1.AutoSize = true;
			Label1.BackColor = SystemColors.Control;
			Label1.Cursor = Cursors.Default;
			Label1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.ForeColor = SystemColors.ControlText;
			Label1.Location = new Point(9, 73);
			Label1.Name = "Label1";
			Label1.RightToLeft = RightToLeft.No;
			Label1.Size = new Size(165, 14);
			Label1.TabIndex = 20;
			Label1.Text = "Example: 47.805776, -92.427979";
			// 
			// txtGPS
			// 
			txtGPS.Location = new Point(10, 35);
			txtGPS.MaxLength = 32;
			txtGPS.Name = "txtGPS";
			txtGPS.Size = new Size(277, 20);
			txtGPS.TabIndex = 19;
			// 
			// cmdViewDMS
			// 
			cmdViewDMS.BackColor = SystemColors.Control;
			cmdViewDMS.Cursor = Cursors.Default;
			cmdViewDMS.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdViewDMS.ForeColor = SystemColors.ControlText;
			cmdViewDMS.Location = new Point(6, 113);
			cmdViewDMS.Name = "cmdViewDMS";
			cmdViewDMS.RightToLeft = RightToLeft.No;
			cmdViewDMS.Size = new Size(113, 25);
			cmdViewDMS.TabIndex = 4;
			cmdViewDMS.Text = "&View in Google...";
			cmdViewDMS.UseVisualStyleBackColor = true;
			// 
			// cmbRange
			// 
			cmbRange.BackColor = SystemColors.Window;
			cmbRange.Cursor = Cursors.Default;
			cmbRange.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbRange.ForeColor = SystemColors.WindowText;
			cmbRange.Location = new Point(240, 114);
			cmbRange.Name = "cmbRange";
			cmbRange.RightToLeft = RightToLeft.No;
			cmbRange.Size = new Size(65, 22);
			cmbRange.TabIndex = 5;
			// 
			// cmbLong
			// 
			cmbLong.BackColor = SystemColors.Window;
			cmbLong.Cursor = Cursors.Default;
			cmbLong.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbLong.ForeColor = SystemColors.WindowText;
			cmbLong.Location = new Point(610, 83);
			cmbLong.Name = "cmbLong";
			cmbLong.RightToLeft = RightToLeft.No;
			cmbLong.Size = new Size(65, 22);
			cmbLong.TabIndex = 3;
			cmbLong.Visible = false;
			// 
			// cmbLat
			// 
			cmbLat.BackColor = SystemColors.Window;
			cmbLat.Cursor = Cursors.Default;
			cmbLat.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbLat.ForeColor = SystemColors.WindowText;
			cmbLat.Location = new Point(611, 35);
			cmbLat.MaxDropDownItems = 20;
			cmbLat.Name = "cmbLat";
			cmbLat.RightToLeft = RightToLeft.No;
			cmbLat.Size = new Size(64, 22);
			cmbLat.TabIndex = 1;
			cmbLat.Text = "Combo1";
			cmbLat.Visible = false;
			// 
			// txtLongDMS
			// 
			txtLongDMS.AcceptsReturn = true;
			txtLongDMS.BackColor = SystemColors.Window;
			txtLongDMS.Cursor = Cursors.IBeam;
			txtLongDMS.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtLongDMS.ForeColor = SystemColors.WindowText;
			txtDMS.SetIndex(txtLongDMS, 4);
			txtLongDMS.Location = new Point(434, 85);
			txtLongDMS.MaxLength = 10;
			txtLongDMS.Name = "txtLongDMS";
			txtLongDMS.RightToLeft = RightToLeft.No;
			txtLongDMS.Size = new Size(158, 20);
			txtLongDMS.TabIndex = 2;
			txtLongDMS.Visible = false;
			// 
			// txtLatDMS
			// 
			txtLatDMS.AcceptsReturn = true;
			txtLatDMS.BackColor = SystemColors.Window;
			txtLatDMS.Cursor = Cursors.IBeam;
			txtLatDMS.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtLatDMS.ForeColor = SystemColors.WindowText;
			txtDMS.SetIndex(txtLatDMS, 0);
			txtLatDMS.Location = new Point(434, 37);
			txtLatDMS.MaxLength = 9;
			txtLatDMS.Name = "txtLatDMS";
			txtLatDMS.RightToLeft = RightToLeft.No;
			txtLatDMS.Size = new Size(158, 20);
			txtLatDMS.TabIndex = 0;
			txtLatDMS.Visible = false;
			// 
			// Label3
			// 
			Label3.AutoSize = true;
			Label3.BackColor = SystemColors.Control;
			Label3.Cursor = Cursors.Default;
			Label3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label3.ForeColor = SystemColors.ControlText;
			Label3.Location = new Point(193, 117);
			Label3.Name = "Label3";
			Label3.RightToLeft = RightToLeft.No;
			Label3.Size = new Size(41, 14);
			Label3.TabIndex = 18;
			Label3.Text = "Range:";
			// 
			// _Label4_0
			// 
			_Label4_0.AutoSize = true;
			_Label4_0.BackColor = SystemColors.Control;
			_Label4_0.Cursor = Cursors.Default;
			_Label4_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label4_0.ForeColor = SystemColors.ControlText;
			Label4.SetIndex(_Label4_0, 0);
			_Label4_0.Location = new Point(431, 16);
			_Label4_0.Name = "_Label4_0";
			_Label4_0.RightToLeft = RightToLeft.No;
			_Label4_0.Size = new Size(69, 14);
			_Label4_0.TabIndex = 16;
			_Label4_0.Text = " DD.MMSSss";
			// 
			// MiniWeb
			// 
			MiniWeb.Location = new Point(8, 416);
			MiniWeb.MinimumSize = new Size(20, 20);
			MiniWeb.Name = "MiniWeb";
			MiniWeb.Size = new Size(110, 37);
			MiniWeb.TabIndex = 36;
			MiniWeb.TabStop = false;
			MiniWeb.Visible = false;
			MiniWeb.WebBrowserShortcutsEnabled = false;
			// 
			// cmdCancelGPS
			// 
			cmdCancelGPS.BackColor = SystemColors.Control;
			cmdCancelGPS.Cursor = Cursors.Default;
			cmdCancelGPS.DialogResult = DialogResult.Cancel;
			cmdCancelGPS.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCancelGPS.ForeColor = SystemColors.ControlText;
			cmdCancelGPS.Location = new Point(248, 415);
			cmdCancelGPS.Name = "cmdCancelGPS";
			cmdCancelGPS.RightToLeft = RightToLeft.No;
			cmdCancelGPS.Size = new Size(81, 25);
			cmdCancelGPS.TabIndex = 20;
			cmdCancelGPS.Text = "C&ancel";
			cmdCancelGPS.UseVisualStyleBackColor = true;
			// 
			// cmdApplyGPS
			// 
			cmdApplyGPS.BackColor = SystemColors.Control;
			cmdApplyGPS.Cursor = Cursors.Default;
			cmdApplyGPS.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdApplyGPS.ForeColor = SystemColors.ControlText;
			cmdApplyGPS.Location = new Point(164, 415);
			cmdApplyGPS.Name = "cmdApplyGPS";
			cmdApplyGPS.RightToLeft = RightToLeft.No;
			cmdApplyGPS.Size = new Size(81, 25);
			cmdApplyGPS.TabIndex = 21;
			cmdApplyGPS.Text = "&OK";
			cmdApplyGPS.UseVisualStyleBackColor = true;
			// 
			// GroupBox1
			// 
			GroupBox1.Controls.Add(lblGoogleAddress);
			GroupBox1.Controls.Add(lblZIPLat);
			GroupBox1.Controls.Add(lblZIPLong);
			GroupBox1.Controls.Add(cmdViewStreetTip);
			GroupBox1.Controls.Add(cmdImportStreet);
			GroupBox1.Controls.Add(cmdViewStreet);
			GroupBox1.Controls.Add(cmdLookUpStreet);
			GroupBox1.Controls.Add(Label6);
			GroupBox1.Controls.Add(Label11);
			GroupBox1.Controls.Add(txtAdd0);
			GroupBox1.Controls.Add(Label7);
			GroupBox1.ForeColor = SystemColors.WindowText;
			GroupBox1.Location = new Point(8, 158);
			GroupBox1.Name = "GroupBox1";
			GroupBox1.Size = new Size(318, 251);
			GroupBox1.TabIndex = 14;
			GroupBox1.TabStop = false;
			GroupBox1.Text = "Find Coordinates by Geocode(Google Lookup)";
			// 
			// lblGoogleAddress
			// 
			lblGoogleAddress.Location = new Point(9, 127);
			lblGoogleAddress.Name = "lblGoogleAddress";
			lblGoogleAddress.Size = new Size(296, 64);
			lblGoogleAddress.TabIndex = 39;
			lblGoogleAddress.Text = "(Address)";
			// 
			// lblZIPLat
			// 
			lblZIPLat.AutoSize = true;
			lblZIPLat.Location = new Point(163, 194);
			lblZIPLat.Name = "lblZIPLat";
			lblZIPLat.Size = new Size(46, 14);
			lblZIPLat.TabIndex = 38;
			lblZIPLat.Text = "0.00000";
			// 
			// lblZIPLong
			// 
			lblZIPLong.AutoSize = true;
			lblZIPLong.Location = new Point(162, 208);
			lblZIPLong.Name = "lblZIPLong";
			lblZIPLong.Size = new Size(46, 14);
			lblZIPLong.TabIndex = 37;
			lblZIPLong.Text = "0.00000";
			// 
			// cmdViewStreetTip
			// 
			cmdViewStreetTip.BackColor = SystemColors.Control;
			cmdViewStreetTip.Cursor = Cursors.Default;
			cmdViewStreetTip.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdViewStreetTip.ForeColor = SystemColors.ControlText;
			cmdViewStreetTip.Location = new Point(293, 8);
			cmdViewStreetTip.Name = "cmdViewStreetTip";
			cmdViewStreetTip.RightToLeft = RightToLeft.No;
			cmdViewStreetTip.Size = new Size(22, 20);
			cmdViewStreetTip.TabIndex = 6;
			cmdViewStreetTip.Text = "?";
			cmdViewStreetTip.UseVisualStyleBackColor = true;
			cmdViewStreetTip.Visible = false;
			// 
			// cmdImportStreet
			// 
			cmdImportStreet.BackColor = SystemColors.Control;
			cmdImportStreet.Cursor = Cursors.Default;
			cmdImportStreet.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdImportStreet.ForeColor = SystemColors.ControlText;
			cmdImportStreet.Location = new Point(226, 219);
			cmdImportStreet.Name = "cmdImportStreet";
			cmdImportStreet.RightToLeft = RightToLeft.No;
			cmdImportStreet.Size = new Size(81, 25);
			cmdImportStreet.TabIndex = 14;
			cmdImportStreet.Text = "Copy &To";
			cmdImportStreet.UseVisualStyleBackColor = true;
			// 
			// cmdViewStreet
			// 
			cmdViewStreet.BackColor = SystemColors.Control;
			cmdViewStreet.Cursor = Cursors.Default;
			cmdViewStreet.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdViewStreet.ForeColor = SystemColors.ControlText;
			cmdViewStreet.Location = new Point(12, 219);
			cmdViewStreet.Name = "cmdViewStreet";
			cmdViewStreet.RightToLeft = RightToLeft.No;
			cmdViewStreet.Size = new Size(113, 25);
			cmdViewStreet.TabIndex = 12;
			cmdViewStreet.Text = "V&iew in Google...";
			cmdViewStreet.UseVisualStyleBackColor = true;
			// 
			// cmdLookUpStreet
			// 
			cmdLookUpStreet.BackColor = SystemColors.Control;
			cmdLookUpStreet.Cursor = Cursors.Default;
			cmdLookUpStreet.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdLookUpStreet.ForeColor = SystemColors.ControlText;
			cmdLookUpStreet.Location = new Point(12, 194);
			cmdLookUpStreet.Name = "cmdLookUpStreet";
			cmdLookUpStreet.RightToLeft = RightToLeft.No;
			cmdLookUpStreet.Size = new Size(113, 25);
			cmdLookUpStreet.TabIndex = 13;
			cmdLookUpStreet.Text = "Google Look&up";
			cmdLookUpStreet.UseVisualStyleBackColor = true;
			// 
			// txtAdd0
			// 
			txtAdd0.AcceptsReturn = true;
			txtAdd0.BackColor = SystemColors.Window;
			txtAdd0.CausesValidation = false;
			txtAdd0.Cursor = Cursors.IBeam;
			txtAdd0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtAdd0.ForeColor = SystemColors.WindowText;
			txtAdd0.Location = new Point(9, 43);
			txtAdd0.MaxLength = 155;
			txtAdd0.Multiline = true;
			txtAdd0.Name = "txtAdd0";
			txtAdd0.RightToLeft = RightToLeft.No;
			txtAdd0.ShortcutsEnabled = false;
			txtAdd0.Size = new Size(298, 73);
			txtAdd0.TabIndex = 7;
			// 
			// GroupBox2
			// 
			GroupBox2.Controls.Add(lblDMSLat);
			GroupBox2.Controls.Add(lblDMSLong);
			GroupBox2.Controls.Add(txtLongDEC);
			GroupBox2.Controls.Add(txtLatDEC);
			GroupBox2.Controls.Add(Label14);
			GroupBox2.Controls.Add(Label15);
			GroupBox2.Controls.Add(cmdImportDec);
			GroupBox2.Controls.Add(cmdViewDeg);
			GroupBox2.Controls.Add(cmdConvertToDMS);
			GroupBox2.Controls.Add(Label12);
			GroupBox2.Controls.Add(Label13);
			GroupBox2.Enabled = false;
			GroupBox2.ForeColor = SystemColors.WindowText;
			GroupBox2.Location = new Point(365, 312);
			GroupBox2.Name = "GroupBox2";
			GroupBox2.Size = new Size(318, 145);
			GroupBox2.TabIndex = 15;
			GroupBox2.TabStop = false;
			GroupBox2.Text = "Find Coordinates by Lat/Long (Enter in Decimal)";
			GroupBox2.Visible = false;
			// 
			// lblDMSLat
			// 
			lblDMSLat.AutoSize = true;
			lblDMSLat.Location = new Point(152, 89);
			lblDMSLat.Name = "lblDMSLat";
			lblDMSLat.Size = new Size(46, 14);
			lblDMSLat.TabIndex = 40;
			lblDMSLat.Text = "0.00000";
			// 
			// lblDMSLong
			// 
			lblDMSLong.AutoSize = true;
			lblDMSLong.Location = new Point(152, 103);
			lblDMSLong.Name = "lblDMSLong";
			lblDMSLong.Size = new Size(46, 14);
			lblDMSLong.TabIndex = 39;
			lblDMSLong.Text = "0.00000";
			// 
			// txtLongDEC
			// 
			txtLongDEC.AcceptsReturn = true;
			txtLongDEC.BackColor = SystemColors.Window;
			txtLongDEC.Cursor = Cursors.IBeam;
			txtLongDEC.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtLongDEC.ForeColor = SystemColors.WindowText;
			txtLongDEC.Location = new Point(75, 53);
			txtLongDEC.MaxLength = 11;
			txtLongDEC.Name = "txtLongDEC";
			txtLongDEC.RightToLeft = RightToLeft.No;
			txtLongDEC.Size = new Size(158, 20);
			txtLongDEC.TabIndex = 16;
			// 
			// txtLatDEC
			// 
			txtLatDEC.AcceptsReturn = true;
			txtLatDEC.BackColor = SystemColors.Window;
			txtLatDEC.Cursor = Cursors.IBeam;
			txtLatDEC.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtLatDEC.ForeColor = SystemColors.WindowText;
			txtLatDEC.Location = new Point(76, 25);
			txtLatDEC.MaxLength = 11;
			txtLatDEC.Name = "txtLatDEC";
			txtLatDEC.RightToLeft = RightToLeft.No;
			txtLatDEC.Size = new Size(158, 20);
			txtLatDEC.TabIndex = 15;
			// 
			// cmdImportDec
			// 
			cmdImportDec.BackColor = SystemColors.Control;
			cmdImportDec.Cursor = Cursors.Default;
			cmdImportDec.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdImportDec.ForeColor = SystemColors.ControlText;
			cmdImportDec.Location = new Point(229, 115);
			cmdImportDec.Name = "cmdImportDec";
			cmdImportDec.RightToLeft = RightToLeft.No;
			cmdImportDec.Size = new Size(81, 25);
			cmdImportDec.TabIndex = 19;
			cmdImportDec.Text = "&Copy To";
			cmdImportDec.UseVisualStyleBackColor = true;
			// 
			// cmdViewDeg
			// 
			cmdViewDeg.BackColor = SystemColors.Control;
			cmdViewDeg.Cursor = Cursors.Default;
			cmdViewDeg.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdViewDeg.ForeColor = SystemColors.ControlText;
			cmdViewDeg.Location = new Point(6, 113);
			cmdViewDeg.Name = "cmdViewDeg";
			cmdViewDeg.RightToLeft = RightToLeft.No;
			cmdViewDeg.Size = new Size(113, 25);
			cmdViewDeg.TabIndex = 17;
			cmdViewDeg.Text = "Vie&w in Google...";
			cmdViewDeg.UseVisualStyleBackColor = true;
			// 
			// cmdConvertToDMS
			// 
			cmdConvertToDMS.BackColor = SystemColors.Control;
			cmdConvertToDMS.Cursor = Cursors.Default;
			cmdConvertToDMS.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdConvertToDMS.ForeColor = SystemColors.ControlText;
			cmdConvertToDMS.Location = new Point(6, 88);
			cmdConvertToDMS.Name = "cmdConvertToDMS";
			cmdConvertToDMS.RightToLeft = RightToLeft.No;
			cmdConvertToDMS.Size = new Size(113, 25);
			cmdConvertToDMS.TabIndex = 18;
			cmdConvertToDMS.Text = "Conv&ert to DMS";
			cmdConvertToDMS.UseVisualStyleBackColor = true;
			// 
			// WebSee
			// 
			WebSee.AllowWebBrowserDrop = false;
			WebSee.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			WebSee.Location = new Point(335, 12);
			WebSee.MinimumSize = new Size(20, 20);
			WebSee.Name = "WebSee";
			WebSee.ScriptErrorsSuppressed = true;
			WebSee.Size = new Size(480, 427);
			WebSee.TabIndex = 22;
			WebSee.TabStop = false;
			WebSee.Url = new Uri("http://10", UriKind.Absolute);
			WebSee.WebBrowserShortcutsEnabled = false;
			// 
			// TmrClose
			// 
			TmrClose.Interval = 10;
			// 
			// TmrOpen
			// 
			TmrOpen.Interval = 10;
			// 
			// frmGPS
			// 
			AcceptButton = cmdApplyGPS;
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			CancelButton = cmdCancelGPS;
			ClientSize = new Size(837, 451);
			ControlBox = false;
			Controls.Add(MiniWeb);
			Controls.Add(cmdShrink);
			Controls.Add(WebSee);
			Controls.Add(GroupBox2);
			Controls.Add(GroupBox1);
			Controls.Add(Frame2);
			Controls.Add(cmdCancelGPS);
			Controls.Add(cmdApplyGPS);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 22);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmGPS";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Location Settings";
			Frame2.ResumeLayout(false);
			Frame2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)Label4).EndInit();
			((System.ComponentModel.ISupportInitialize)txtDMS).EndInit();
			GroupBox1.ResumeLayout(false);
			GroupBox1.PerformLayout();
			GroupBox2.ResumeLayout(false);
			GroupBox2.PerformLayout();
			FormClosing += new FormClosingEventHandler(frmGPS_FormClosing);
			Load += new EventHandler(frmGPS_Load);
			VisibleChanged += new EventHandler(frmGPS_VisibleChanged);
			ResumeLayout(false);

		}
		internal GroupBox GroupBox1;
		public TextBox txtAdd0;
		public Button cmdViewDMS;
		public Button cmdImportStreet;
		public Button cmdViewStreet;
		public Button cmdLookUpStreet;
		internal GroupBox GroupBox2;
		public TextBox txtLongDEC;
		public TextBox txtLatDEC;
		public Button cmdImportDec;
		public Button cmdViewDeg;
		public Button cmdConvertToDMS;
		public Button cmdViewStreetTip;
		internal WebBrowser MiniWeb;
		internal Label lblZIPLat;
		internal Label lblZIPLong;
		internal Label lblGoogleAddress;
		internal Label lblDMSLat;
		internal Label lblDMSLong;
		internal WebBrowser WebSee;
		internal Button cmdShrink;
		internal Timer TmrClose;
		internal Timer TmrOpen;
		public Label Label2;
		public Label Label1;
		internal TextBox txtGPS;
		#endregion
	}
}