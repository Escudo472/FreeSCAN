using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmNewSite
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmNewSite() : base()
		{
			// This call is required by the Windows Form Designer.
			InitializeComponent();
			Form_Initialize_Renamed();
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
		public ListBox cmbsystype;
		public TextBox txtSysName;
		public Button cmdCancel;
		public Button cmdSelectSysType;
		public Label Label2;
		public Label Label1;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmNewSite));
			ToolTip1 = new ToolTip(components);
			txtSysName = new TextBox();
			txtSysName.TextChanged += new EventHandler(txtSysName_TextChanged);
			Label1 = new Label();
			cmbsystype = new ListBox();
			cmbsystype.DoubleClick += new EventHandler(cmbsystype_DoubleClick);
			cmdCancel = new Button();
			cmdCancel.Click += new EventHandler(cmdCancel_Click);
			cmdSelectSysType = new Button();
			cmdSelectSysType.Click += new EventHandler(cmdSelectSysType_Click);
			Label2 = new Label();
			SuspendLayout();
			// 
			// txtSysName
			// 
			txtSysName.BackColor = SystemColors.Window;
			txtSysName.Cursor = Cursors.IBeam;
			txtSysName.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtSysName.ForeColor = SystemColors.WindowText;
			txtSysName.Location = new Point(6, 196);
			txtSysName.MaxLength = 16;
			txtSysName.Name = "txtSysName";
			txtSysName.RightToLeft = RightToLeft.No;
			txtSysName.Size = new Size(136, 20);
			txtSysName.TabIndex = 1;
			ToolTip1.SetToolTip(txtSysName, "Enter desired system name. Leaving this blank would result in a default system na" + "me.");
			// 
			// Label1
			// 
			Label1.BackColor = SystemColors.Control;
			Label1.Cursor = Cursors.Default;
			Label1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.ForeColor = SystemColors.ControlText;
			Label1.Location = new Point(6, 6);
			Label1.Name = "Label1";
			Label1.RightToLeft = RightToLeft.No;
			Label1.Size = new Size(121, 17);
			Label1.TabIndex = 4;
			Label1.Text = "Select System Type:";
			ToolTip1.SetToolTip(Label1, "Tip: Double click on sys type to quickly create the system");
			// 
			// cmbsystype
			// 
			cmbsystype.BackColor = SystemColors.Window;
			cmbsystype.Cursor = Cursors.Default;
			cmbsystype.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbsystype.ForeColor = SystemColors.WindowText;
			cmbsystype.ItemHeight = 14;
			cmbsystype.Location = new Point(6, 24);
			cmbsystype.Name = "cmbsystype";
			cmbsystype.RightToLeft = RightToLeft.No;
			cmbsystype.Size = new Size(343, 144);
			cmbsystype.TabIndex = 0;
			// 
			// cmdCancel
			// 
			cmdCancel.BackColor = SystemColors.Control;
			cmdCancel.Cursor = Cursors.Default;
			cmdCancel.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCancel.ForeColor = SystemColors.ControlText;
			cmdCancel.Location = new Point(192, 220);
			cmdCancel.Name = "cmdCancel";
			cmdCancel.RightToLeft = RightToLeft.No;
			cmdCancel.Size = new Size(97, 25);
			cmdCancel.TabIndex = 3;
			cmdCancel.Text = "Ca&ncel";
			cmdCancel.UseVisualStyleBackColor = true;
			// 
			// cmdSelectSysType
			// 
			cmdSelectSysType.BackColor = SystemColors.Control;
			cmdSelectSysType.Cursor = Cursors.Default;
			cmdSelectSysType.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdSelectSysType.ForeColor = SystemColors.ControlText;
			cmdSelectSysType.Location = new Point(66, 220);
			cmdSelectSysType.Name = "cmdSelectSysType";
			cmdSelectSysType.RightToLeft = RightToLeft.No;
			cmdSelectSysType.Size = new Size(97, 25);
			cmdSelectSysType.TabIndex = 2;
			cmdSelectSysType.Text = "&Create System";
			cmdSelectSysType.UseVisualStyleBackColor = true;
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(6, 178);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(102, 14);
			Label2.TabIndex = 5;
			Label2.Text = "New System Name:";
			// 
			// frmNewSite
			// 
			AcceptButton = cmdSelectSysType;
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(360, 257);
			ControlBox = false;
			Controls.Add(cmbsystype);
			Controls.Add(txtSysName);
			Controls.Add(cmdCancel);
			Controls.Add(cmdSelectSysType);
			Controls.Add(Label2);
			Controls.Add(Label1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 29);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmNewSite";
			RightToLeft = RightToLeft.No;
			Text = "New System";
			ResumeLayout(false);
			PerformLayout();

		}
		#endregion
	}
}