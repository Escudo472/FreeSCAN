using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmSysQK
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmSysQK() : base()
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
		public Button cmdAutoSel;
		public ListBox lstQK;
		public Button cmdOK;
		public Button cmdAllOff;
		public Button cmdAllOn;
		public CheckBox _chkQK_16;
		public CheckBox _chkQK_6;
		public CheckBox _chkQK_86;
		public CheckBox _chkQK_96;
		public CheckBox _chkQK_95;
		public CheckBox _chkQK_94;
		public CheckBox _chkQK_85;
		public CheckBox _chkQK_84;
		public CheckBox _chkQK_76;
		public CheckBox _chkQK_75;
		public CheckBox _chkQK_74;
		public CheckBox _chkQK_66;
		public CheckBox _chkQK_65;
		public CheckBox _chkQK_64;
		public CheckBox _chkQK_56;
		public CheckBox _chkQK_55;
		public CheckBox _chkQK_54;
		public CheckBox _chkQK_46;
		public CheckBox _chkQK_45;
		public CheckBox _chkQK_44;
		public CheckBox _chkQK_36;
		public CheckBox _chkQK_35;
		public CheckBox _chkQK_34;
		public CheckBox _chkQK_26;
		public CheckBox _chkQK_25;
		public CheckBox _chkQK_24;
		public CheckBox _chkQK_15;
		public CheckBox _chkQK_14;
		public CheckBox _chkQK_5;
		public CheckBox _chkQK_4;
		public CheckBox _chkQK_97;
		public CheckBox _chkQK_87;
		public CheckBox _chkQK_77;
		public CheckBox _chkQK_67;
		public CheckBox _chkQK_57;
		public CheckBox _chkQK_47;
		public CheckBox _chkQK_37;
		public CheckBox _chkQK_27;
		public CheckBox _chkQK_99;
		public CheckBox _chkQK_98;
		public CheckBox _chkQK_93;
		public CheckBox _chkQK_92;
		public CheckBox _chkQK_91;
		public CheckBox _chkQK_90;
		public CheckBox _chkQK_89;
		public CheckBox _chkQK_88;
		public CheckBox _chkQK_83;
		public CheckBox _chkQK_82;
		public CheckBox _chkQK_81;
		public CheckBox _chkQK_80;
		public CheckBox _chkQK_79;
		public CheckBox _chkQK_78;
		public CheckBox _chkQK_73;
		public CheckBox _chkQK_72;
		public CheckBox _chkQK_71;
		public CheckBox _chkQK_70;
		public CheckBox _chkQK_69;
		public CheckBox _chkQK_68;
		public CheckBox _chkQK_63;
		public CheckBox _chkQK_62;
		public CheckBox _chkQK_61;
		public CheckBox _chkQK_60;
		public CheckBox _chkQK_59;
		public CheckBox _chkQK_58;
		public CheckBox _chkQK_53;
		public CheckBox _chkQK_52;
		public CheckBox _chkQK_51;
		public CheckBox _chkQK_50;
		public CheckBox _chkQK_49;
		public CheckBox _chkQK_48;
		public CheckBox _chkQK_43;
		public CheckBox _chkQK_42;
		public CheckBox _chkQK_41;
		public CheckBox _chkQK_40;
		public CheckBox _chkQK_39;
		public CheckBox _chkQK_38;
		public CheckBox _chkQK_33;
		public CheckBox _chkQK_32;
		public CheckBox _chkQK_31;
		public CheckBox _chkQK_30;
		public CheckBox _chkQK_29;
		public CheckBox _chkQK_28;
		public CheckBox _chkQK_23;
		public CheckBox _chkQK_22;
		public CheckBox _chkQK_21;
		public CheckBox _chkQK_20;
		public CheckBox _chkQK_19;
		public CheckBox _chkQK_18;
		public CheckBox _chkQK_17;
		public CheckBox _chkQK_13;
		public CheckBox _chkQK_12;
		public CheckBox _chkQK_11;
		public CheckBox _chkQK_10;
		public CheckBox _chkQK_9;
		public CheckBox _chkQK_8;
		public CheckBox _chkQK_7;
		public CheckBox _chkQK_3;
		public CheckBox _chkQK_2;
		public CheckBox _chkQK_1;
		public CheckBox _chkQK_0;
		public Button cmdCancel;
		public Label lblQK;
		public Label Label3;
		public Label Label1;
		public Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray chkQK;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmSysQK));
			ToolTip1 = new ToolTip(components);
			cmdAutoSel = new Button();
			cmdAutoSel.Click += new EventHandler(cmdAutoSel_Click);
			lstQK = new ListBox();
			cmdOK = new Button();
			cmdOK.Click += new EventHandler(cmdOK_Click);
			cmdAllOff = new Button();
			cmdAllOff.Click += new EventHandler(cmdAllOff_Click);
			cmdAllOn = new Button();
			cmdAllOn.Click += new EventHandler(cmdAllOn_Click);
			_chkQK_16 = new CheckBox();
			_chkQK_6 = new CheckBox();
			_chkQK_86 = new CheckBox();
			_chkQK_96 = new CheckBox();
			_chkQK_95 = new CheckBox();
			_chkQK_94 = new CheckBox();
			_chkQK_85 = new CheckBox();
			_chkQK_84 = new CheckBox();
			_chkQK_76 = new CheckBox();
			_chkQK_75 = new CheckBox();
			_chkQK_74 = new CheckBox();
			_chkQK_66 = new CheckBox();
			_chkQK_65 = new CheckBox();
			_chkQK_64 = new CheckBox();
			_chkQK_56 = new CheckBox();
			_chkQK_55 = new CheckBox();
			_chkQK_54 = new CheckBox();
			_chkQK_46 = new CheckBox();
			_chkQK_45 = new CheckBox();
			_chkQK_44 = new CheckBox();
			_chkQK_36 = new CheckBox();
			_chkQK_35 = new CheckBox();
			_chkQK_34 = new CheckBox();
			_chkQK_26 = new CheckBox();
			_chkQK_25 = new CheckBox();
			_chkQK_24 = new CheckBox();
			_chkQK_15 = new CheckBox();
			_chkQK_14 = new CheckBox();
			_chkQK_5 = new CheckBox();
			_chkQK_4 = new CheckBox();
			_chkQK_97 = new CheckBox();
			_chkQK_87 = new CheckBox();
			_chkQK_77 = new CheckBox();
			_chkQK_67 = new CheckBox();
			_chkQK_57 = new CheckBox();
			_chkQK_47 = new CheckBox();
			_chkQK_37 = new CheckBox();
			_chkQK_27 = new CheckBox();
			_chkQK_99 = new CheckBox();
			_chkQK_98 = new CheckBox();
			_chkQK_93 = new CheckBox();
			_chkQK_92 = new CheckBox();
			_chkQK_91 = new CheckBox();
			_chkQK_90 = new CheckBox();
			_chkQK_89 = new CheckBox();
			_chkQK_88 = new CheckBox();
			_chkQK_83 = new CheckBox();
			_chkQK_82 = new CheckBox();
			_chkQK_81 = new CheckBox();
			_chkQK_80 = new CheckBox();
			_chkQK_79 = new CheckBox();
			_chkQK_78 = new CheckBox();
			_chkQK_73 = new CheckBox();
			_chkQK_72 = new CheckBox();
			_chkQK_71 = new CheckBox();
			_chkQK_70 = new CheckBox();
			_chkQK_69 = new CheckBox();
			_chkQK_68 = new CheckBox();
			_chkQK_63 = new CheckBox();
			_chkQK_62 = new CheckBox();
			_chkQK_61 = new CheckBox();
			_chkQK_60 = new CheckBox();
			_chkQK_59 = new CheckBox();
			_chkQK_58 = new CheckBox();
			_chkQK_53 = new CheckBox();
			_chkQK_52 = new CheckBox();
			_chkQK_51 = new CheckBox();
			_chkQK_50 = new CheckBox();
			_chkQK_49 = new CheckBox();
			_chkQK_48 = new CheckBox();
			_chkQK_43 = new CheckBox();
			_chkQK_42 = new CheckBox();
			_chkQK_41 = new CheckBox();
			_chkQK_40 = new CheckBox();
			_chkQK_39 = new CheckBox();
			_chkQK_38 = new CheckBox();
			_chkQK_33 = new CheckBox();
			_chkQK_32 = new CheckBox();
			_chkQK_31 = new CheckBox();
			_chkQK_30 = new CheckBox();
			_chkQK_29 = new CheckBox();
			_chkQK_28 = new CheckBox();
			_chkQK_23 = new CheckBox();
			_chkQK_22 = new CheckBox();
			_chkQK_21 = new CheckBox();
			_chkQK_20 = new CheckBox();
			_chkQK_19 = new CheckBox();
			_chkQK_18 = new CheckBox();
			_chkQK_17 = new CheckBox();
			_chkQK_13 = new CheckBox();
			_chkQK_12 = new CheckBox();
			_chkQK_11 = new CheckBox();
			_chkQK_10 = new CheckBox();
			_chkQK_9 = new CheckBox();
			_chkQK_8 = new CheckBox();
			_chkQK_7 = new CheckBox();
			_chkQK_3 = new CheckBox();
			_chkQK_2 = new CheckBox();
			_chkQK_1 = new CheckBox();
			_chkQK_0 = new CheckBox();
			cmdCancel = new Button();
			cmdCancel.Click += new EventHandler(cmdCancel_Click);
			lblQK = new Label();
			Label3 = new Label();
			Label1 = new Label();
			chkQK = new Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray(components);
			chkQK.MouseMove += new MouseEventHandler(chkQK_MouseMove);
			((System.ComponentModel.ISupportInitialize)chkQK).BeginInit();
			SuspendLayout();
			// 
			// cmdAutoSel
			// 
			cmdAutoSel.BackColor = SystemColors.Control;
			cmdAutoSel.Cursor = Cursors.Default;
			cmdAutoSel.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAutoSel.ForeColor = SystemColors.ControlText;
			cmdAutoSel.Location = new Point(208, 412);
			cmdAutoSel.Name = "cmdAutoSel";
			cmdAutoSel.RightToLeft = RightToLeft.No;
			cmdAutoSel.Size = new Size(93, 25);
			cmdAutoSel.TabIndex = 108;
			cmdAutoSel.Text = "&Auto Select";
			cmdAutoSel.UseVisualStyleBackColor = true;
			// 
			// lstQK
			// 
			lstQK.BackColor = SystemColors.Window;
			lstQK.Cursor = Cursors.Default;
			lstQK.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lstQK.ForeColor = SystemColors.WindowText;
			lstQK.ItemHeight = 14;
			lstQK.Location = new Point(475, 72);
			lstQK.Name = "lstQK";
			lstQK.RightToLeft = RightToLeft.No;
			lstQK.Size = new Size(185, 298);
			lstQK.Sorted = true;
			lstQK.TabIndex = 107;
			// 
			// cmdOK
			// 
			cmdOK.BackColor = SystemColors.Control;
			cmdOK.Cursor = Cursors.Default;
			cmdOK.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdOK.ForeColor = SystemColors.ControlText;
			cmdOK.Location = new Point(548, 412);
			cmdOK.Name = "cmdOK";
			cmdOK.RightToLeft = RightToLeft.No;
			cmdOK.Size = new Size(85, 25);
			cmdOK.TabIndex = 104;
			cmdOK.Text = "O&K";
			cmdOK.UseVisualStyleBackColor = true;
			// 
			// cmdAllOff
			// 
			cmdAllOff.BackColor = SystemColors.Control;
			cmdAllOff.Cursor = Cursors.Default;
			cmdAllOff.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAllOff.ForeColor = SystemColors.ControlText;
			cmdAllOff.Location = new Point(108, 412);
			cmdAllOff.Name = "cmdAllOff";
			cmdAllOff.RightToLeft = RightToLeft.No;
			cmdAllOff.Size = new Size(93, 25);
			cmdAllOff.TabIndex = 103;
			cmdAllOff.Text = "All &Off";
			cmdAllOff.UseVisualStyleBackColor = true;
			// 
			// cmdAllOn
			// 
			cmdAllOn.BackColor = SystemColors.Control;
			cmdAllOn.Cursor = Cursors.Default;
			cmdAllOn.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAllOn.ForeColor = SystemColors.ControlText;
			cmdAllOn.Location = new Point(8, 412);
			cmdAllOn.Name = "cmdAllOn";
			cmdAllOn.RightToLeft = RightToLeft.No;
			cmdAllOn.Size = new Size(93, 25);
			cmdAllOn.TabIndex = 102;
			cmdAllOn.Text = "&All On";
			cmdAllOn.UseVisualStyleBackColor = true;
			// 
			// _chkQK_16
			// 
			_chkQK_16.AutoSize = true;
			_chkQK_16.BackColor = SystemColors.Control;
			_chkQK_16.Cursor = Cursors.Default;
			_chkQK_16.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_16.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_16, 16);
			_chkQK_16.Location = new Point(294, 91);
			_chkQK_16.Name = "_chkQK_16";
			_chkQK_16.RightToLeft = RightToLeft.No;
			_chkQK_16.Size = new Size(32, 18);
			_chkQK_16.TabIndex = 101;
			_chkQK_16.Text = "1";
			_chkQK_16.UseVisualStyleBackColor = false;
			// 
			// _chkQK_6
			// 
			_chkQK_6.AutoSize = true;
			_chkQK_6.BackColor = SystemColors.Control;
			_chkQK_6.Cursor = Cursors.Default;
			_chkQK_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_6.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_6, 6);
			_chkQK_6.Location = new Point(294, 57);
			_chkQK_6.Name = "_chkQK_6";
			_chkQK_6.RightToLeft = RightToLeft.No;
			_chkQK_6.Size = new Size(32, 18);
			_chkQK_6.TabIndex = 100;
			_chkQK_6.Text = "1";
			_chkQK_6.UseVisualStyleBackColor = false;
			// 
			// _chkQK_86
			// 
			_chkQK_86.AutoSize = true;
			_chkQK_86.BackColor = SystemColors.Control;
			_chkQK_86.Cursor = Cursors.Default;
			_chkQK_86.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_86.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_86, 86);
			_chkQK_86.Location = new Point(294, 331);
			_chkQK_86.Name = "_chkQK_86";
			_chkQK_86.RightToLeft = RightToLeft.No;
			_chkQK_86.Size = new Size(32, 18);
			_chkQK_86.TabIndex = 99;
			_chkQK_86.Text = "1";
			_chkQK_86.UseVisualStyleBackColor = false;
			// 
			// _chkQK_96
			// 
			_chkQK_96.AutoSize = true;
			_chkQK_96.BackColor = SystemColors.Control;
			_chkQK_96.Cursor = Cursors.Default;
			_chkQK_96.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_96.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_96, 96);
			_chkQK_96.Location = new Point(294, 365);
			_chkQK_96.Name = "_chkQK_96";
			_chkQK_96.RightToLeft = RightToLeft.No;
			_chkQK_96.Size = new Size(32, 18);
			_chkQK_96.TabIndex = 98;
			_chkQK_96.Text = "1";
			_chkQK_96.UseVisualStyleBackColor = false;
			// 
			// _chkQK_95
			// 
			_chkQK_95.AutoSize = true;
			_chkQK_95.BackColor = SystemColors.Control;
			_chkQK_95.Cursor = Cursors.Default;
			_chkQK_95.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_95.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_95, 95);
			_chkQK_95.Location = new Point(248, 365);
			_chkQK_95.Name = "_chkQK_95";
			_chkQK_95.RightToLeft = RightToLeft.No;
			_chkQK_95.Size = new Size(32, 18);
			_chkQK_95.TabIndex = 97;
			_chkQK_95.Text = "1";
			_chkQK_95.UseVisualStyleBackColor = false;
			// 
			// _chkQK_94
			// 
			_chkQK_94.AutoSize = true;
			_chkQK_94.BackColor = SystemColors.Control;
			_chkQK_94.Cursor = Cursors.Default;
			_chkQK_94.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_94.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_94, 94);
			_chkQK_94.Location = new Point(202, 365);
			_chkQK_94.Name = "_chkQK_94";
			_chkQK_94.RightToLeft = RightToLeft.No;
			_chkQK_94.Size = new Size(32, 18);
			_chkQK_94.TabIndex = 96;
			_chkQK_94.Text = "1";
			_chkQK_94.UseVisualStyleBackColor = false;
			// 
			// _chkQK_85
			// 
			_chkQK_85.AutoSize = true;
			_chkQK_85.BackColor = SystemColors.Control;
			_chkQK_85.Cursor = Cursors.Default;
			_chkQK_85.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_85.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_85, 85);
			_chkQK_85.Location = new Point(248, 331);
			_chkQK_85.Name = "_chkQK_85";
			_chkQK_85.RightToLeft = RightToLeft.No;
			_chkQK_85.Size = new Size(32, 18);
			_chkQK_85.TabIndex = 95;
			_chkQK_85.Text = "1";
			_chkQK_85.UseVisualStyleBackColor = false;
			// 
			// _chkQK_84
			// 
			_chkQK_84.AutoSize = true;
			_chkQK_84.BackColor = SystemColors.Control;
			_chkQK_84.Cursor = Cursors.Default;
			_chkQK_84.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_84.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_84, 84);
			_chkQK_84.Location = new Point(202, 331);
			_chkQK_84.Name = "_chkQK_84";
			_chkQK_84.RightToLeft = RightToLeft.No;
			_chkQK_84.Size = new Size(32, 18);
			_chkQK_84.TabIndex = 94;
			_chkQK_84.Text = "1";
			_chkQK_84.UseVisualStyleBackColor = false;
			// 
			// _chkQK_76
			// 
			_chkQK_76.AutoSize = true;
			_chkQK_76.BackColor = SystemColors.Control;
			_chkQK_76.Cursor = Cursors.Default;
			_chkQK_76.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_76.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_76, 76);
			_chkQK_76.Location = new Point(294, 296);
			_chkQK_76.Name = "_chkQK_76";
			_chkQK_76.RightToLeft = RightToLeft.No;
			_chkQK_76.Size = new Size(32, 18);
			_chkQK_76.TabIndex = 93;
			_chkQK_76.Text = "1";
			_chkQK_76.UseVisualStyleBackColor = false;
			// 
			// _chkQK_75
			// 
			_chkQK_75.AutoSize = true;
			_chkQK_75.BackColor = SystemColors.Control;
			_chkQK_75.Cursor = Cursors.Default;
			_chkQK_75.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_75.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_75, 75);
			_chkQK_75.Location = new Point(248, 296);
			_chkQK_75.Name = "_chkQK_75";
			_chkQK_75.RightToLeft = RightToLeft.No;
			_chkQK_75.Size = new Size(32, 18);
			_chkQK_75.TabIndex = 92;
			_chkQK_75.Text = "1";
			_chkQK_75.UseVisualStyleBackColor = false;
			// 
			// _chkQK_74
			// 
			_chkQK_74.AutoSize = true;
			_chkQK_74.BackColor = SystemColors.Control;
			_chkQK_74.Cursor = Cursors.Default;
			_chkQK_74.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_74.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_74, 74);
			_chkQK_74.Location = new Point(202, 296);
			_chkQK_74.Name = "_chkQK_74";
			_chkQK_74.RightToLeft = RightToLeft.No;
			_chkQK_74.Size = new Size(32, 18);
			_chkQK_74.TabIndex = 91;
			_chkQK_74.Text = "1";
			_chkQK_74.UseVisualStyleBackColor = false;
			// 
			// _chkQK_66
			// 
			_chkQK_66.AutoSize = true;
			_chkQK_66.BackColor = SystemColors.Control;
			_chkQK_66.Cursor = Cursors.Default;
			_chkQK_66.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_66.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_66, 66);
			_chkQK_66.Location = new Point(294, 262);
			_chkQK_66.Name = "_chkQK_66";
			_chkQK_66.RightToLeft = RightToLeft.No;
			_chkQK_66.Size = new Size(32, 18);
			_chkQK_66.TabIndex = 90;
			_chkQK_66.Text = "1";
			_chkQK_66.UseVisualStyleBackColor = false;
			// 
			// _chkQK_65
			// 
			_chkQK_65.AutoSize = true;
			_chkQK_65.BackColor = SystemColors.Control;
			_chkQK_65.Cursor = Cursors.Default;
			_chkQK_65.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_65.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_65, 65);
			_chkQK_65.Location = new Point(248, 262);
			_chkQK_65.Name = "_chkQK_65";
			_chkQK_65.RightToLeft = RightToLeft.No;
			_chkQK_65.Size = new Size(32, 18);
			_chkQK_65.TabIndex = 89;
			_chkQK_65.Text = "1";
			_chkQK_65.UseVisualStyleBackColor = false;
			// 
			// _chkQK_64
			// 
			_chkQK_64.AutoSize = true;
			_chkQK_64.BackColor = SystemColors.Control;
			_chkQK_64.Cursor = Cursors.Default;
			_chkQK_64.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_64.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_64, 64);
			_chkQK_64.Location = new Point(202, 262);
			_chkQK_64.Name = "_chkQK_64";
			_chkQK_64.RightToLeft = RightToLeft.No;
			_chkQK_64.Size = new Size(32, 18);
			_chkQK_64.TabIndex = 88;
			_chkQK_64.Text = "1";
			_chkQK_64.UseVisualStyleBackColor = false;
			// 
			// _chkQK_56
			// 
			_chkQK_56.AutoSize = true;
			_chkQK_56.BackColor = SystemColors.Control;
			_chkQK_56.Cursor = Cursors.Default;
			_chkQK_56.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_56.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_56, 56);
			_chkQK_56.Location = new Point(294, 228);
			_chkQK_56.Name = "_chkQK_56";
			_chkQK_56.RightToLeft = RightToLeft.No;
			_chkQK_56.Size = new Size(32, 18);
			_chkQK_56.TabIndex = 87;
			_chkQK_56.Text = "1";
			_chkQK_56.UseVisualStyleBackColor = false;
			// 
			// _chkQK_55
			// 
			_chkQK_55.AutoSize = true;
			_chkQK_55.BackColor = SystemColors.Control;
			_chkQK_55.Cursor = Cursors.Default;
			_chkQK_55.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_55.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_55, 55);
			_chkQK_55.Location = new Point(248, 228);
			_chkQK_55.Name = "_chkQK_55";
			_chkQK_55.RightToLeft = RightToLeft.No;
			_chkQK_55.Size = new Size(32, 18);
			_chkQK_55.TabIndex = 86;
			_chkQK_55.Text = "1";
			_chkQK_55.UseVisualStyleBackColor = false;
			// 
			// _chkQK_54
			// 
			_chkQK_54.AutoSize = true;
			_chkQK_54.BackColor = SystemColors.Control;
			_chkQK_54.Cursor = Cursors.Default;
			_chkQK_54.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_54.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_54, 54);
			_chkQK_54.Location = new Point(202, 228);
			_chkQK_54.Name = "_chkQK_54";
			_chkQK_54.RightToLeft = RightToLeft.No;
			_chkQK_54.Size = new Size(32, 18);
			_chkQK_54.TabIndex = 85;
			_chkQK_54.Text = "1";
			_chkQK_54.UseVisualStyleBackColor = false;
			// 
			// _chkQK_46
			// 
			_chkQK_46.AutoSize = true;
			_chkQK_46.BackColor = SystemColors.Control;
			_chkQK_46.Cursor = Cursors.Default;
			_chkQK_46.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_46.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_46, 46);
			_chkQK_46.Location = new Point(294, 194);
			_chkQK_46.Name = "_chkQK_46";
			_chkQK_46.RightToLeft = RightToLeft.No;
			_chkQK_46.Size = new Size(32, 18);
			_chkQK_46.TabIndex = 84;
			_chkQK_46.Text = "1";
			_chkQK_46.UseVisualStyleBackColor = false;
			// 
			// _chkQK_45
			// 
			_chkQK_45.AutoSize = true;
			_chkQK_45.BackColor = SystemColors.Control;
			_chkQK_45.Cursor = Cursors.Default;
			_chkQK_45.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_45.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_45, 45);
			_chkQK_45.Location = new Point(248, 194);
			_chkQK_45.Name = "_chkQK_45";
			_chkQK_45.RightToLeft = RightToLeft.No;
			_chkQK_45.Size = new Size(32, 18);
			_chkQK_45.TabIndex = 83;
			_chkQK_45.Text = "1";
			_chkQK_45.UseVisualStyleBackColor = false;
			// 
			// _chkQK_44
			// 
			_chkQK_44.AutoSize = true;
			_chkQK_44.BackColor = SystemColors.Control;
			_chkQK_44.Cursor = Cursors.Default;
			_chkQK_44.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_44.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_44, 44);
			_chkQK_44.Location = new Point(202, 194);
			_chkQK_44.Name = "_chkQK_44";
			_chkQK_44.RightToLeft = RightToLeft.No;
			_chkQK_44.Size = new Size(32, 18);
			_chkQK_44.TabIndex = 82;
			_chkQK_44.Text = "1";
			_chkQK_44.UseVisualStyleBackColor = false;
			// 
			// _chkQK_36
			// 
			_chkQK_36.AutoSize = true;
			_chkQK_36.BackColor = SystemColors.Control;
			_chkQK_36.Cursor = Cursors.Default;
			_chkQK_36.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_36.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_36, 36);
			_chkQK_36.Location = new Point(294, 160);
			_chkQK_36.Name = "_chkQK_36";
			_chkQK_36.RightToLeft = RightToLeft.No;
			_chkQK_36.Size = new Size(32, 18);
			_chkQK_36.TabIndex = 81;
			_chkQK_36.Text = "1";
			_chkQK_36.UseVisualStyleBackColor = false;
			// 
			// _chkQK_35
			// 
			_chkQK_35.AutoSize = true;
			_chkQK_35.BackColor = SystemColors.Control;
			_chkQK_35.Cursor = Cursors.Default;
			_chkQK_35.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_35.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_35, 35);
			_chkQK_35.Location = new Point(248, 160);
			_chkQK_35.Name = "_chkQK_35";
			_chkQK_35.RightToLeft = RightToLeft.No;
			_chkQK_35.Size = new Size(32, 18);
			_chkQK_35.TabIndex = 80;
			_chkQK_35.Text = "1";
			_chkQK_35.UseVisualStyleBackColor = false;
			// 
			// _chkQK_34
			// 
			_chkQK_34.AutoSize = true;
			_chkQK_34.BackColor = SystemColors.Control;
			_chkQK_34.Cursor = Cursors.Default;
			_chkQK_34.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_34.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_34, 34);
			_chkQK_34.Location = new Point(202, 160);
			_chkQK_34.Name = "_chkQK_34";
			_chkQK_34.RightToLeft = RightToLeft.No;
			_chkQK_34.Size = new Size(32, 18);
			_chkQK_34.TabIndex = 79;
			_chkQK_34.Text = "1";
			_chkQK_34.UseVisualStyleBackColor = false;
			// 
			// _chkQK_26
			// 
			_chkQK_26.AutoSize = true;
			_chkQK_26.BackColor = SystemColors.Control;
			_chkQK_26.Cursor = Cursors.Default;
			_chkQK_26.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_26.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_26, 26);
			_chkQK_26.Location = new Point(294, 125);
			_chkQK_26.Name = "_chkQK_26";
			_chkQK_26.RightToLeft = RightToLeft.No;
			_chkQK_26.Size = new Size(32, 18);
			_chkQK_26.TabIndex = 78;
			_chkQK_26.Text = "1";
			_chkQK_26.UseVisualStyleBackColor = false;
			// 
			// _chkQK_25
			// 
			_chkQK_25.AutoSize = true;
			_chkQK_25.BackColor = SystemColors.Control;
			_chkQK_25.Cursor = Cursors.Default;
			_chkQK_25.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_25.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_25, 25);
			_chkQK_25.Location = new Point(248, 125);
			_chkQK_25.Name = "_chkQK_25";
			_chkQK_25.RightToLeft = RightToLeft.No;
			_chkQK_25.Size = new Size(32, 18);
			_chkQK_25.TabIndex = 77;
			_chkQK_25.Text = "1";
			_chkQK_25.UseVisualStyleBackColor = false;
			// 
			// _chkQK_24
			// 
			_chkQK_24.AutoSize = true;
			_chkQK_24.BackColor = SystemColors.Control;
			_chkQK_24.Cursor = Cursors.Default;
			_chkQK_24.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_24.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_24, 24);
			_chkQK_24.Location = new Point(202, 125);
			_chkQK_24.Name = "_chkQK_24";
			_chkQK_24.RightToLeft = RightToLeft.No;
			_chkQK_24.Size = new Size(32, 18);
			_chkQK_24.TabIndex = 76;
			_chkQK_24.Text = "1";
			_chkQK_24.UseVisualStyleBackColor = false;
			// 
			// _chkQK_15
			// 
			_chkQK_15.AutoSize = true;
			_chkQK_15.BackColor = SystemColors.Control;
			_chkQK_15.Cursor = Cursors.Default;
			_chkQK_15.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_15.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_15, 15);
			_chkQK_15.Location = new Point(248, 91);
			_chkQK_15.Name = "_chkQK_15";
			_chkQK_15.RightToLeft = RightToLeft.No;
			_chkQK_15.Size = new Size(32, 18);
			_chkQK_15.TabIndex = 75;
			_chkQK_15.Text = "1";
			_chkQK_15.UseVisualStyleBackColor = false;
			// 
			// _chkQK_14
			// 
			_chkQK_14.AutoSize = true;
			_chkQK_14.BackColor = SystemColors.Control;
			_chkQK_14.Cursor = Cursors.Default;
			_chkQK_14.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_14.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_14, 14);
			_chkQK_14.Location = new Point(202, 91);
			_chkQK_14.Name = "_chkQK_14";
			_chkQK_14.RightToLeft = RightToLeft.No;
			_chkQK_14.Size = new Size(32, 18);
			_chkQK_14.TabIndex = 74;
			_chkQK_14.Text = "1";
			_chkQK_14.UseVisualStyleBackColor = false;
			// 
			// _chkQK_5
			// 
			_chkQK_5.AutoSize = true;
			_chkQK_5.BackColor = SystemColors.Control;
			_chkQK_5.Cursor = Cursors.Default;
			_chkQK_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_5.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_5, 5);
			_chkQK_5.Location = new Point(248, 57);
			_chkQK_5.Name = "_chkQK_5";
			_chkQK_5.RightToLeft = RightToLeft.No;
			_chkQK_5.Size = new Size(32, 18);
			_chkQK_5.TabIndex = 73;
			_chkQK_5.Text = "1";
			_chkQK_5.UseVisualStyleBackColor = false;
			// 
			// _chkQK_4
			// 
			_chkQK_4.AutoSize = true;
			_chkQK_4.BackColor = SystemColors.Control;
			_chkQK_4.Cursor = Cursors.Default;
			_chkQK_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_4.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_4, 4);
			_chkQK_4.Location = new Point(202, 57);
			_chkQK_4.Name = "_chkQK_4";
			_chkQK_4.RightToLeft = RightToLeft.No;
			_chkQK_4.Size = new Size(32, 18);
			_chkQK_4.TabIndex = 72;
			_chkQK_4.Text = "1";
			_chkQK_4.UseVisualStyleBackColor = false;
			// 
			// _chkQK_97
			// 
			_chkQK_97.AutoSize = true;
			_chkQK_97.BackColor = SystemColors.Control;
			_chkQK_97.Cursor = Cursors.Default;
			_chkQK_97.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_97.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_97, 97);
			_chkQK_97.Location = new Point(340, 365);
			_chkQK_97.Name = "_chkQK_97";
			_chkQK_97.RightToLeft = RightToLeft.No;
			_chkQK_97.Size = new Size(32, 18);
			_chkQK_97.TabIndex = 71;
			_chkQK_97.Text = "1";
			_chkQK_97.UseVisualStyleBackColor = false;
			// 
			// _chkQK_87
			// 
			_chkQK_87.AutoSize = true;
			_chkQK_87.BackColor = SystemColors.Control;
			_chkQK_87.Cursor = Cursors.Default;
			_chkQK_87.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_87.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_87, 87);
			_chkQK_87.Location = new Point(340, 331);
			_chkQK_87.Name = "_chkQK_87";
			_chkQK_87.RightToLeft = RightToLeft.No;
			_chkQK_87.Size = new Size(32, 18);
			_chkQK_87.TabIndex = 70;
			_chkQK_87.Text = "1";
			_chkQK_87.UseVisualStyleBackColor = false;
			// 
			// _chkQK_77
			// 
			_chkQK_77.AutoSize = true;
			_chkQK_77.BackColor = SystemColors.Control;
			_chkQK_77.Cursor = Cursors.Default;
			_chkQK_77.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_77.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_77, 77);
			_chkQK_77.Location = new Point(340, 296);
			_chkQK_77.Name = "_chkQK_77";
			_chkQK_77.RightToLeft = RightToLeft.No;
			_chkQK_77.Size = new Size(32, 18);
			_chkQK_77.TabIndex = 69;
			_chkQK_77.Text = "1";
			_chkQK_77.UseVisualStyleBackColor = false;
			// 
			// _chkQK_67
			// 
			_chkQK_67.AutoSize = true;
			_chkQK_67.BackColor = SystemColors.Control;
			_chkQK_67.Cursor = Cursors.Default;
			_chkQK_67.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_67.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_67, 67);
			_chkQK_67.Location = new Point(340, 262);
			_chkQK_67.Name = "_chkQK_67";
			_chkQK_67.RightToLeft = RightToLeft.No;
			_chkQK_67.Size = new Size(32, 18);
			_chkQK_67.TabIndex = 68;
			_chkQK_67.Text = "1";
			_chkQK_67.UseVisualStyleBackColor = false;
			// 
			// _chkQK_57
			// 
			_chkQK_57.AutoSize = true;
			_chkQK_57.BackColor = SystemColors.Control;
			_chkQK_57.Cursor = Cursors.Default;
			_chkQK_57.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_57.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_57, 57);
			_chkQK_57.Location = new Point(340, 228);
			_chkQK_57.Name = "_chkQK_57";
			_chkQK_57.RightToLeft = RightToLeft.No;
			_chkQK_57.Size = new Size(32, 18);
			_chkQK_57.TabIndex = 67;
			_chkQK_57.Text = "1";
			_chkQK_57.UseVisualStyleBackColor = false;
			// 
			// _chkQK_47
			// 
			_chkQK_47.AutoSize = true;
			_chkQK_47.BackColor = SystemColors.Control;
			_chkQK_47.Cursor = Cursors.Default;
			_chkQK_47.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_47.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_47, 47);
			_chkQK_47.Location = new Point(340, 194);
			_chkQK_47.Name = "_chkQK_47";
			_chkQK_47.RightToLeft = RightToLeft.No;
			_chkQK_47.Size = new Size(32, 18);
			_chkQK_47.TabIndex = 66;
			_chkQK_47.Text = "1";
			_chkQK_47.UseVisualStyleBackColor = false;
			// 
			// _chkQK_37
			// 
			_chkQK_37.AutoSize = true;
			_chkQK_37.BackColor = SystemColors.Control;
			_chkQK_37.Cursor = Cursors.Default;
			_chkQK_37.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_37.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_37, 37);
			_chkQK_37.Location = new Point(340, 160);
			_chkQK_37.Name = "_chkQK_37";
			_chkQK_37.RightToLeft = RightToLeft.No;
			_chkQK_37.Size = new Size(32, 18);
			_chkQK_37.TabIndex = 65;
			_chkQK_37.Text = "1";
			_chkQK_37.UseVisualStyleBackColor = false;
			// 
			// _chkQK_27
			// 
			_chkQK_27.AutoSize = true;
			_chkQK_27.BackColor = SystemColors.Control;
			_chkQK_27.Cursor = Cursors.Default;
			_chkQK_27.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_27.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_27, 27);
			_chkQK_27.Location = new Point(340, 125);
			_chkQK_27.Name = "_chkQK_27";
			_chkQK_27.RightToLeft = RightToLeft.No;
			_chkQK_27.Size = new Size(32, 18);
			_chkQK_27.TabIndex = 64;
			_chkQK_27.Text = "1";
			_chkQK_27.UseVisualStyleBackColor = false;
			// 
			// _chkQK_99
			// 
			_chkQK_99.AutoSize = true;
			_chkQK_99.BackColor = SystemColors.Control;
			_chkQK_99.Cursor = Cursors.Default;
			_chkQK_99.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_99.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_99, 99);
			_chkQK_99.Location = new Point(432, 365);
			_chkQK_99.Name = "_chkQK_99";
			_chkQK_99.RightToLeft = RightToLeft.No;
			_chkQK_99.Size = new Size(32, 18);
			_chkQK_99.TabIndex = 63;
			_chkQK_99.Text = "1";
			_chkQK_99.UseVisualStyleBackColor = false;
			// 
			// _chkQK_98
			// 
			_chkQK_98.AutoSize = true;
			_chkQK_98.BackColor = SystemColors.Control;
			_chkQK_98.Cursor = Cursors.Default;
			_chkQK_98.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_98.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_98, 98);
			_chkQK_98.Location = new Point(386, 365);
			_chkQK_98.Name = "_chkQK_98";
			_chkQK_98.RightToLeft = RightToLeft.No;
			_chkQK_98.Size = new Size(32, 18);
			_chkQK_98.TabIndex = 62;
			_chkQK_98.Text = "1";
			_chkQK_98.UseVisualStyleBackColor = false;
			// 
			// _chkQK_93
			// 
			_chkQK_93.AutoSize = true;
			_chkQK_93.BackColor = SystemColors.Control;
			_chkQK_93.Cursor = Cursors.Default;
			_chkQK_93.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_93.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_93, 93);
			_chkQK_93.Location = new Point(156, 365);
			_chkQK_93.Name = "_chkQK_93";
			_chkQK_93.RightToLeft = RightToLeft.No;
			_chkQK_93.Size = new Size(32, 18);
			_chkQK_93.TabIndex = 61;
			_chkQK_93.Text = "1";
			_chkQK_93.UseVisualStyleBackColor = false;
			// 
			// _chkQK_92
			// 
			_chkQK_92.AutoSize = true;
			_chkQK_92.BackColor = SystemColors.Control;
			_chkQK_92.Cursor = Cursors.Default;
			_chkQK_92.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_92.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_92, 92);
			_chkQK_92.Location = new Point(110, 365);
			_chkQK_92.Name = "_chkQK_92";
			_chkQK_92.RightToLeft = RightToLeft.No;
			_chkQK_92.Size = new Size(32, 18);
			_chkQK_92.TabIndex = 60;
			_chkQK_92.Text = "1";
			_chkQK_92.UseVisualStyleBackColor = false;
			// 
			// _chkQK_91
			// 
			_chkQK_91.AutoSize = true;
			_chkQK_91.BackColor = SystemColors.Control;
			_chkQK_91.Cursor = Cursors.Default;
			_chkQK_91.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_91.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_91, 91);
			_chkQK_91.Location = new Point(64, 365);
			_chkQK_91.Name = "_chkQK_91";
			_chkQK_91.RightToLeft = RightToLeft.No;
			_chkQK_91.Size = new Size(32, 18);
			_chkQK_91.TabIndex = 59;
			_chkQK_91.Text = "1";
			_chkQK_91.UseVisualStyleBackColor = false;
			// 
			// _chkQK_90
			// 
			_chkQK_90.AutoSize = true;
			_chkQK_90.BackColor = SystemColors.Control;
			_chkQK_90.Cursor = Cursors.Default;
			_chkQK_90.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_90.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_90, 90);
			_chkQK_90.Location = new Point(18, 365);
			_chkQK_90.Name = "_chkQK_90";
			_chkQK_90.RightToLeft = RightToLeft.No;
			_chkQK_90.Size = new Size(32, 18);
			_chkQK_90.TabIndex = 58;
			_chkQK_90.Text = "1";
			_chkQK_90.UseVisualStyleBackColor = false;
			// 
			// _chkQK_89
			// 
			_chkQK_89.AutoSize = true;
			_chkQK_89.BackColor = SystemColors.Control;
			_chkQK_89.Cursor = Cursors.Default;
			_chkQK_89.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_89.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_89, 89);
			_chkQK_89.Location = new Point(432, 330);
			_chkQK_89.Name = "_chkQK_89";
			_chkQK_89.RightToLeft = RightToLeft.No;
			_chkQK_89.Size = new Size(32, 18);
			_chkQK_89.TabIndex = 57;
			_chkQK_89.Text = "1";
			_chkQK_89.UseVisualStyleBackColor = false;
			// 
			// _chkQK_88
			// 
			_chkQK_88.AutoSize = true;
			_chkQK_88.BackColor = SystemColors.Control;
			_chkQK_88.Cursor = Cursors.Default;
			_chkQK_88.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_88.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_88, 88);
			_chkQK_88.Location = new Point(386, 331);
			_chkQK_88.Name = "_chkQK_88";
			_chkQK_88.RightToLeft = RightToLeft.No;
			_chkQK_88.Size = new Size(32, 18);
			_chkQK_88.TabIndex = 56;
			_chkQK_88.Text = "1";
			_chkQK_88.UseVisualStyleBackColor = false;
			// 
			// _chkQK_83
			// 
			_chkQK_83.AutoSize = true;
			_chkQK_83.BackColor = SystemColors.Control;
			_chkQK_83.Cursor = Cursors.Default;
			_chkQK_83.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_83.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_83, 83);
			_chkQK_83.Location = new Point(156, 331);
			_chkQK_83.Name = "_chkQK_83";
			_chkQK_83.RightToLeft = RightToLeft.No;
			_chkQK_83.Size = new Size(32, 18);
			_chkQK_83.TabIndex = 55;
			_chkQK_83.Text = "1";
			_chkQK_83.UseVisualStyleBackColor = false;
			// 
			// _chkQK_82
			// 
			_chkQK_82.AutoSize = true;
			_chkQK_82.BackColor = SystemColors.Control;
			_chkQK_82.Cursor = Cursors.Default;
			_chkQK_82.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_82.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_82, 82);
			_chkQK_82.Location = new Point(110, 331);
			_chkQK_82.Name = "_chkQK_82";
			_chkQK_82.RightToLeft = RightToLeft.No;
			_chkQK_82.Size = new Size(32, 18);
			_chkQK_82.TabIndex = 54;
			_chkQK_82.Text = "1";
			_chkQK_82.UseVisualStyleBackColor = false;
			// 
			// _chkQK_81
			// 
			_chkQK_81.AutoSize = true;
			_chkQK_81.BackColor = SystemColors.Control;
			_chkQK_81.Cursor = Cursors.Default;
			_chkQK_81.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_81.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_81, 81);
			_chkQK_81.Location = new Point(64, 331);
			_chkQK_81.Name = "_chkQK_81";
			_chkQK_81.RightToLeft = RightToLeft.No;
			_chkQK_81.Size = new Size(32, 18);
			_chkQK_81.TabIndex = 53;
			_chkQK_81.Text = "1";
			_chkQK_81.UseVisualStyleBackColor = false;
			// 
			// _chkQK_80
			// 
			_chkQK_80.AutoSize = true;
			_chkQK_80.BackColor = SystemColors.Control;
			_chkQK_80.Cursor = Cursors.Default;
			_chkQK_80.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_80.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_80, 80);
			_chkQK_80.Location = new Point(18, 331);
			_chkQK_80.Name = "_chkQK_80";
			_chkQK_80.RightToLeft = RightToLeft.No;
			_chkQK_80.Size = new Size(32, 18);
			_chkQK_80.TabIndex = 52;
			_chkQK_80.Text = "1";
			_chkQK_80.UseVisualStyleBackColor = false;
			// 
			// _chkQK_79
			// 
			_chkQK_79.AutoSize = true;
			_chkQK_79.BackColor = SystemColors.Control;
			_chkQK_79.Cursor = Cursors.Default;
			_chkQK_79.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_79.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_79, 79);
			_chkQK_79.Location = new Point(432, 295);
			_chkQK_79.Name = "_chkQK_79";
			_chkQK_79.RightToLeft = RightToLeft.No;
			_chkQK_79.Size = new Size(32, 18);
			_chkQK_79.TabIndex = 51;
			_chkQK_79.Text = "1";
			_chkQK_79.UseVisualStyleBackColor = false;
			// 
			// _chkQK_78
			// 
			_chkQK_78.AutoSize = true;
			_chkQK_78.BackColor = SystemColors.Control;
			_chkQK_78.Cursor = Cursors.Default;
			_chkQK_78.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_78.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_78, 78);
			_chkQK_78.Location = new Point(386, 296);
			_chkQK_78.Name = "_chkQK_78";
			_chkQK_78.RightToLeft = RightToLeft.No;
			_chkQK_78.Size = new Size(32, 18);
			_chkQK_78.TabIndex = 50;
			_chkQK_78.Text = "1";
			_chkQK_78.UseVisualStyleBackColor = false;
			// 
			// _chkQK_73
			// 
			_chkQK_73.AutoSize = true;
			_chkQK_73.BackColor = SystemColors.Control;
			_chkQK_73.Cursor = Cursors.Default;
			_chkQK_73.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_73.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_73, 73);
			_chkQK_73.Location = new Point(156, 296);
			_chkQK_73.Name = "_chkQK_73";
			_chkQK_73.RightToLeft = RightToLeft.No;
			_chkQK_73.Size = new Size(32, 18);
			_chkQK_73.TabIndex = 49;
			_chkQK_73.Text = "1";
			_chkQK_73.UseVisualStyleBackColor = false;
			// 
			// _chkQK_72
			// 
			_chkQK_72.AutoSize = true;
			_chkQK_72.BackColor = SystemColors.Control;
			_chkQK_72.Cursor = Cursors.Default;
			_chkQK_72.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_72.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_72, 72);
			_chkQK_72.Location = new Point(110, 296);
			_chkQK_72.Name = "_chkQK_72";
			_chkQK_72.RightToLeft = RightToLeft.No;
			_chkQK_72.Size = new Size(32, 18);
			_chkQK_72.TabIndex = 48;
			_chkQK_72.Text = "1";
			_chkQK_72.UseVisualStyleBackColor = false;
			// 
			// _chkQK_71
			// 
			_chkQK_71.AutoSize = true;
			_chkQK_71.BackColor = SystemColors.Control;
			_chkQK_71.Cursor = Cursors.Default;
			_chkQK_71.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_71.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_71, 71);
			_chkQK_71.Location = new Point(64, 296);
			_chkQK_71.Name = "_chkQK_71";
			_chkQK_71.RightToLeft = RightToLeft.No;
			_chkQK_71.Size = new Size(32, 18);
			_chkQK_71.TabIndex = 47;
			_chkQK_71.Text = "1";
			_chkQK_71.UseVisualStyleBackColor = false;
			// 
			// _chkQK_70
			// 
			_chkQK_70.AutoSize = true;
			_chkQK_70.BackColor = SystemColors.Control;
			_chkQK_70.Cursor = Cursors.Default;
			_chkQK_70.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_70.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_70, 70);
			_chkQK_70.Location = new Point(18, 296);
			_chkQK_70.Name = "_chkQK_70";
			_chkQK_70.RightToLeft = RightToLeft.No;
			_chkQK_70.Size = new Size(32, 18);
			_chkQK_70.TabIndex = 46;
			_chkQK_70.Text = "1";
			_chkQK_70.UseVisualStyleBackColor = false;
			// 
			// _chkQK_69
			// 
			_chkQK_69.AutoSize = true;
			_chkQK_69.BackColor = SystemColors.Control;
			_chkQK_69.Cursor = Cursors.Default;
			_chkQK_69.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_69.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_69, 69);
			_chkQK_69.Location = new Point(432, 261);
			_chkQK_69.Name = "_chkQK_69";
			_chkQK_69.RightToLeft = RightToLeft.No;
			_chkQK_69.Size = new Size(32, 18);
			_chkQK_69.TabIndex = 45;
			_chkQK_69.Text = "1";
			_chkQK_69.UseVisualStyleBackColor = false;
			// 
			// _chkQK_68
			// 
			_chkQK_68.AutoSize = true;
			_chkQK_68.BackColor = SystemColors.Control;
			_chkQK_68.Cursor = Cursors.Default;
			_chkQK_68.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_68.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_68, 68);
			_chkQK_68.Location = new Point(386, 262);
			_chkQK_68.Name = "_chkQK_68";
			_chkQK_68.RightToLeft = RightToLeft.No;
			_chkQK_68.Size = new Size(32, 18);
			_chkQK_68.TabIndex = 44;
			_chkQK_68.Text = "1";
			_chkQK_68.UseVisualStyleBackColor = false;
			// 
			// _chkQK_63
			// 
			_chkQK_63.AutoSize = true;
			_chkQK_63.BackColor = SystemColors.Control;
			_chkQK_63.Cursor = Cursors.Default;
			_chkQK_63.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_63.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_63, 63);
			_chkQK_63.Location = new Point(156, 262);
			_chkQK_63.Name = "_chkQK_63";
			_chkQK_63.RightToLeft = RightToLeft.No;
			_chkQK_63.Size = new Size(32, 18);
			_chkQK_63.TabIndex = 43;
			_chkQK_63.Text = "1";
			_chkQK_63.UseVisualStyleBackColor = false;
			// 
			// _chkQK_62
			// 
			_chkQK_62.AutoSize = true;
			_chkQK_62.BackColor = SystemColors.Control;
			_chkQK_62.Cursor = Cursors.Default;
			_chkQK_62.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_62.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_62, 62);
			_chkQK_62.Location = new Point(110, 262);
			_chkQK_62.Name = "_chkQK_62";
			_chkQK_62.RightToLeft = RightToLeft.No;
			_chkQK_62.Size = new Size(32, 18);
			_chkQK_62.TabIndex = 42;
			_chkQK_62.Text = "1";
			_chkQK_62.UseVisualStyleBackColor = false;
			// 
			// _chkQK_61
			// 
			_chkQK_61.AutoSize = true;
			_chkQK_61.BackColor = SystemColors.Control;
			_chkQK_61.Cursor = Cursors.Default;
			_chkQK_61.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_61.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_61, 61);
			_chkQK_61.Location = new Point(64, 262);
			_chkQK_61.Name = "_chkQK_61";
			_chkQK_61.RightToLeft = RightToLeft.No;
			_chkQK_61.Size = new Size(32, 18);
			_chkQK_61.TabIndex = 41;
			_chkQK_61.Text = "1";
			_chkQK_61.UseVisualStyleBackColor = false;
			// 
			// _chkQK_60
			// 
			_chkQK_60.AutoSize = true;
			_chkQK_60.BackColor = SystemColors.Control;
			_chkQK_60.Cursor = Cursors.Default;
			_chkQK_60.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_60.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_60, 60);
			_chkQK_60.Location = new Point(18, 262);
			_chkQK_60.Name = "_chkQK_60";
			_chkQK_60.RightToLeft = RightToLeft.No;
			_chkQK_60.Size = new Size(32, 18);
			_chkQK_60.TabIndex = 40;
			_chkQK_60.Text = "1";
			_chkQK_60.UseVisualStyleBackColor = false;
			// 
			// _chkQK_59
			// 
			_chkQK_59.AutoSize = true;
			_chkQK_59.BackColor = SystemColors.Control;
			_chkQK_59.Cursor = Cursors.Default;
			_chkQK_59.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_59.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_59, 59);
			_chkQK_59.Location = new Point(432, 227);
			_chkQK_59.Name = "_chkQK_59";
			_chkQK_59.RightToLeft = RightToLeft.No;
			_chkQK_59.Size = new Size(32, 18);
			_chkQK_59.TabIndex = 39;
			_chkQK_59.Text = "1";
			_chkQK_59.UseVisualStyleBackColor = false;
			// 
			// _chkQK_58
			// 
			_chkQK_58.AutoSize = true;
			_chkQK_58.BackColor = SystemColors.Control;
			_chkQK_58.Cursor = Cursors.Default;
			_chkQK_58.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_58.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_58, 58);
			_chkQK_58.Location = new Point(386, 228);
			_chkQK_58.Name = "_chkQK_58";
			_chkQK_58.RightToLeft = RightToLeft.No;
			_chkQK_58.Size = new Size(32, 18);
			_chkQK_58.TabIndex = 38;
			_chkQK_58.Text = "1";
			_chkQK_58.UseVisualStyleBackColor = false;
			// 
			// _chkQK_53
			// 
			_chkQK_53.AutoSize = true;
			_chkQK_53.BackColor = SystemColors.Control;
			_chkQK_53.Cursor = Cursors.Default;
			_chkQK_53.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_53.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_53, 53);
			_chkQK_53.Location = new Point(156, 228);
			_chkQK_53.Name = "_chkQK_53";
			_chkQK_53.RightToLeft = RightToLeft.No;
			_chkQK_53.Size = new Size(32, 18);
			_chkQK_53.TabIndex = 37;
			_chkQK_53.Text = "1";
			_chkQK_53.UseVisualStyleBackColor = false;
			// 
			// _chkQK_52
			// 
			_chkQK_52.AutoSize = true;
			_chkQK_52.BackColor = SystemColors.Control;
			_chkQK_52.Cursor = Cursors.Default;
			_chkQK_52.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_52.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_52, 52);
			_chkQK_52.Location = new Point(110, 228);
			_chkQK_52.Name = "_chkQK_52";
			_chkQK_52.RightToLeft = RightToLeft.No;
			_chkQK_52.Size = new Size(32, 18);
			_chkQK_52.TabIndex = 36;
			_chkQK_52.Text = "1";
			_chkQK_52.UseVisualStyleBackColor = false;
			// 
			// _chkQK_51
			// 
			_chkQK_51.AutoSize = true;
			_chkQK_51.BackColor = SystemColors.Control;
			_chkQK_51.Cursor = Cursors.Default;
			_chkQK_51.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_51.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_51, 51);
			_chkQK_51.Location = new Point(64, 228);
			_chkQK_51.Name = "_chkQK_51";
			_chkQK_51.RightToLeft = RightToLeft.No;
			_chkQK_51.Size = new Size(32, 18);
			_chkQK_51.TabIndex = 35;
			_chkQK_51.Text = "1";
			_chkQK_51.UseVisualStyleBackColor = false;
			// 
			// _chkQK_50
			// 
			_chkQK_50.AutoSize = true;
			_chkQK_50.BackColor = SystemColors.Control;
			_chkQK_50.Cursor = Cursors.Default;
			_chkQK_50.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_50.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_50, 50);
			_chkQK_50.Location = new Point(18, 228);
			_chkQK_50.Name = "_chkQK_50";
			_chkQK_50.RightToLeft = RightToLeft.No;
			_chkQK_50.Size = new Size(32, 18);
			_chkQK_50.TabIndex = 34;
			_chkQK_50.Text = "1";
			_chkQK_50.UseVisualStyleBackColor = false;
			// 
			// _chkQK_49
			// 
			_chkQK_49.AutoSize = true;
			_chkQK_49.BackColor = SystemColors.Control;
			_chkQK_49.Cursor = Cursors.Default;
			_chkQK_49.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_49.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_49, 49);
			_chkQK_49.Location = new Point(432, 193);
			_chkQK_49.Name = "_chkQK_49";
			_chkQK_49.RightToLeft = RightToLeft.No;
			_chkQK_49.Size = new Size(32, 18);
			_chkQK_49.TabIndex = 33;
			_chkQK_49.Text = "1";
			_chkQK_49.UseVisualStyleBackColor = false;
			// 
			// _chkQK_48
			// 
			_chkQK_48.AutoSize = true;
			_chkQK_48.BackColor = SystemColors.Control;
			_chkQK_48.Cursor = Cursors.Default;
			_chkQK_48.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_48.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_48, 48);
			_chkQK_48.Location = new Point(386, 194);
			_chkQK_48.Name = "_chkQK_48";
			_chkQK_48.RightToLeft = RightToLeft.No;
			_chkQK_48.Size = new Size(32, 18);
			_chkQK_48.TabIndex = 32;
			_chkQK_48.Text = "1";
			_chkQK_48.UseVisualStyleBackColor = false;
			// 
			// _chkQK_43
			// 
			_chkQK_43.AutoSize = true;
			_chkQK_43.BackColor = SystemColors.Control;
			_chkQK_43.Cursor = Cursors.Default;
			_chkQK_43.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_43.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_43, 43);
			_chkQK_43.Location = new Point(156, 194);
			_chkQK_43.Name = "_chkQK_43";
			_chkQK_43.RightToLeft = RightToLeft.No;
			_chkQK_43.Size = new Size(32, 18);
			_chkQK_43.TabIndex = 31;
			_chkQK_43.Text = "1";
			_chkQK_43.UseVisualStyleBackColor = false;
			// 
			// _chkQK_42
			// 
			_chkQK_42.AutoSize = true;
			_chkQK_42.BackColor = SystemColors.Control;
			_chkQK_42.Cursor = Cursors.Default;
			_chkQK_42.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_42.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_42, 42);
			_chkQK_42.Location = new Point(110, 194);
			_chkQK_42.Name = "_chkQK_42";
			_chkQK_42.RightToLeft = RightToLeft.No;
			_chkQK_42.Size = new Size(32, 18);
			_chkQK_42.TabIndex = 30;
			_chkQK_42.Text = "1";
			_chkQK_42.UseVisualStyleBackColor = false;
			// 
			// _chkQK_41
			// 
			_chkQK_41.AutoSize = true;
			_chkQK_41.BackColor = SystemColors.Control;
			_chkQK_41.Cursor = Cursors.Default;
			_chkQK_41.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_41.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_41, 41);
			_chkQK_41.Location = new Point(64, 194);
			_chkQK_41.Name = "_chkQK_41";
			_chkQK_41.RightToLeft = RightToLeft.No;
			_chkQK_41.Size = new Size(32, 18);
			_chkQK_41.TabIndex = 29;
			_chkQK_41.Text = "1";
			_chkQK_41.UseVisualStyleBackColor = false;
			// 
			// _chkQK_40
			// 
			_chkQK_40.AutoSize = true;
			_chkQK_40.BackColor = SystemColors.Control;
			_chkQK_40.Cursor = Cursors.Default;
			_chkQK_40.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_40.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_40, 40);
			_chkQK_40.Location = new Point(18, 194);
			_chkQK_40.Name = "_chkQK_40";
			_chkQK_40.RightToLeft = RightToLeft.No;
			_chkQK_40.Size = new Size(32, 18);
			_chkQK_40.TabIndex = 28;
			_chkQK_40.Text = "1";
			_chkQK_40.UseVisualStyleBackColor = false;
			// 
			// _chkQK_39
			// 
			_chkQK_39.AutoSize = true;
			_chkQK_39.BackColor = SystemColors.Control;
			_chkQK_39.Cursor = Cursors.Default;
			_chkQK_39.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_39.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_39, 39);
			_chkQK_39.Location = new Point(432, 160);
			_chkQK_39.Name = "_chkQK_39";
			_chkQK_39.RightToLeft = RightToLeft.No;
			_chkQK_39.Size = new Size(32, 18);
			_chkQK_39.TabIndex = 27;
			_chkQK_39.Text = "1";
			_chkQK_39.UseVisualStyleBackColor = false;
			// 
			// _chkQK_38
			// 
			_chkQK_38.AutoSize = true;
			_chkQK_38.BackColor = SystemColors.Control;
			_chkQK_38.Cursor = Cursors.Default;
			_chkQK_38.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_38.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_38, 38);
			_chkQK_38.Location = new Point(386, 160);
			_chkQK_38.Name = "_chkQK_38";
			_chkQK_38.RightToLeft = RightToLeft.No;
			_chkQK_38.Size = new Size(32, 18);
			_chkQK_38.TabIndex = 26;
			_chkQK_38.Text = "1";
			_chkQK_38.UseVisualStyleBackColor = false;
			// 
			// _chkQK_33
			// 
			_chkQK_33.AutoSize = true;
			_chkQK_33.BackColor = SystemColors.Control;
			_chkQK_33.Cursor = Cursors.Default;
			_chkQK_33.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_33.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_33, 33);
			_chkQK_33.Location = new Point(156, 160);
			_chkQK_33.Name = "_chkQK_33";
			_chkQK_33.RightToLeft = RightToLeft.No;
			_chkQK_33.Size = new Size(32, 18);
			_chkQK_33.TabIndex = 25;
			_chkQK_33.Text = "1";
			_chkQK_33.UseVisualStyleBackColor = false;
			// 
			// _chkQK_32
			// 
			_chkQK_32.AutoSize = true;
			_chkQK_32.BackColor = SystemColors.Control;
			_chkQK_32.Cursor = Cursors.Default;
			_chkQK_32.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_32.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_32, 32);
			_chkQK_32.Location = new Point(110, 160);
			_chkQK_32.Name = "_chkQK_32";
			_chkQK_32.RightToLeft = RightToLeft.No;
			_chkQK_32.Size = new Size(32, 18);
			_chkQK_32.TabIndex = 24;
			_chkQK_32.Text = "1";
			_chkQK_32.UseVisualStyleBackColor = false;
			// 
			// _chkQK_31
			// 
			_chkQK_31.AutoSize = true;
			_chkQK_31.BackColor = SystemColors.Control;
			_chkQK_31.Cursor = Cursors.Default;
			_chkQK_31.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_31.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_31, 31);
			_chkQK_31.Location = new Point(64, 160);
			_chkQK_31.Name = "_chkQK_31";
			_chkQK_31.RightToLeft = RightToLeft.No;
			_chkQK_31.Size = new Size(32, 18);
			_chkQK_31.TabIndex = 23;
			_chkQK_31.Text = "1";
			_chkQK_31.UseVisualStyleBackColor = false;
			// 
			// _chkQK_30
			// 
			_chkQK_30.AutoSize = true;
			_chkQK_30.BackColor = SystemColors.Control;
			_chkQK_30.Cursor = Cursors.Default;
			_chkQK_30.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_30.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_30, 30);
			_chkQK_30.Location = new Point(18, 160);
			_chkQK_30.Name = "_chkQK_30";
			_chkQK_30.RightToLeft = RightToLeft.No;
			_chkQK_30.Size = new Size(32, 18);
			_chkQK_30.TabIndex = 22;
			_chkQK_30.Text = "1";
			_chkQK_30.UseVisualStyleBackColor = false;
			// 
			// _chkQK_29
			// 
			_chkQK_29.AutoSize = true;
			_chkQK_29.BackColor = SystemColors.Control;
			_chkQK_29.Cursor = Cursors.Default;
			_chkQK_29.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_29.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_29, 29);
			_chkQK_29.Location = new Point(432, 124);
			_chkQK_29.Name = "_chkQK_29";
			_chkQK_29.RightToLeft = RightToLeft.No;
			_chkQK_29.Size = new Size(32, 18);
			_chkQK_29.TabIndex = 21;
			_chkQK_29.Text = "1";
			_chkQK_29.UseVisualStyleBackColor = false;
			// 
			// _chkQK_28
			// 
			_chkQK_28.AutoSize = true;
			_chkQK_28.BackColor = SystemColors.Control;
			_chkQK_28.Cursor = Cursors.Default;
			_chkQK_28.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_28.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_28, 28);
			_chkQK_28.Location = new Point(386, 125);
			_chkQK_28.Name = "_chkQK_28";
			_chkQK_28.RightToLeft = RightToLeft.No;
			_chkQK_28.Size = new Size(32, 18);
			_chkQK_28.TabIndex = 20;
			_chkQK_28.Text = "1";
			_chkQK_28.UseVisualStyleBackColor = false;
			// 
			// _chkQK_23
			// 
			_chkQK_23.AutoSize = true;
			_chkQK_23.BackColor = SystemColors.Control;
			_chkQK_23.Cursor = Cursors.Default;
			_chkQK_23.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_23.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_23, 23);
			_chkQK_23.Location = new Point(156, 125);
			_chkQK_23.Name = "_chkQK_23";
			_chkQK_23.RightToLeft = RightToLeft.No;
			_chkQK_23.Size = new Size(32, 18);
			_chkQK_23.TabIndex = 19;
			_chkQK_23.Text = "1";
			_chkQK_23.UseVisualStyleBackColor = false;
			// 
			// _chkQK_22
			// 
			_chkQK_22.AutoSize = true;
			_chkQK_22.BackColor = SystemColors.Control;
			_chkQK_22.Cursor = Cursors.Default;
			_chkQK_22.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_22.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_22, 22);
			_chkQK_22.Location = new Point(110, 125);
			_chkQK_22.Name = "_chkQK_22";
			_chkQK_22.RightToLeft = RightToLeft.No;
			_chkQK_22.Size = new Size(32, 18);
			_chkQK_22.TabIndex = 18;
			_chkQK_22.Text = "1";
			_chkQK_22.UseVisualStyleBackColor = false;
			// 
			// _chkQK_21
			// 
			_chkQK_21.AutoSize = true;
			_chkQK_21.BackColor = SystemColors.Control;
			_chkQK_21.Cursor = Cursors.Default;
			_chkQK_21.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_21.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_21, 21);
			_chkQK_21.Location = new Point(64, 125);
			_chkQK_21.Name = "_chkQK_21";
			_chkQK_21.RightToLeft = RightToLeft.No;
			_chkQK_21.Size = new Size(32, 18);
			_chkQK_21.TabIndex = 17;
			_chkQK_21.Text = "1";
			_chkQK_21.UseVisualStyleBackColor = false;
			// 
			// _chkQK_20
			// 
			_chkQK_20.AutoSize = true;
			_chkQK_20.BackColor = SystemColors.Control;
			_chkQK_20.Cursor = Cursors.Default;
			_chkQK_20.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_20.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_20, 20);
			_chkQK_20.Location = new Point(18, 125);
			_chkQK_20.Name = "_chkQK_20";
			_chkQK_20.RightToLeft = RightToLeft.No;
			_chkQK_20.Size = new Size(32, 18);
			_chkQK_20.TabIndex = 16;
			_chkQK_20.Text = "1";
			_chkQK_20.UseVisualStyleBackColor = false;
			// 
			// _chkQK_19
			// 
			_chkQK_19.AutoSize = true;
			_chkQK_19.BackColor = SystemColors.Control;
			_chkQK_19.Cursor = Cursors.Default;
			_chkQK_19.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_19.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_19, 19);
			_chkQK_19.Location = new Point(432, 90);
			_chkQK_19.Name = "_chkQK_19";
			_chkQK_19.RightToLeft = RightToLeft.No;
			_chkQK_19.Size = new Size(32, 18);
			_chkQK_19.TabIndex = 15;
			_chkQK_19.Text = "1";
			_chkQK_19.UseVisualStyleBackColor = false;
			// 
			// _chkQK_18
			// 
			_chkQK_18.AutoSize = true;
			_chkQK_18.BackColor = SystemColors.Control;
			_chkQK_18.Cursor = Cursors.Default;
			_chkQK_18.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_18.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_18, 18);
			_chkQK_18.Location = new Point(386, 90);
			_chkQK_18.Name = "_chkQK_18";
			_chkQK_18.RightToLeft = RightToLeft.No;
			_chkQK_18.Size = new Size(32, 18);
			_chkQK_18.TabIndex = 14;
			_chkQK_18.Text = "1";
			_chkQK_18.UseVisualStyleBackColor = false;
			// 
			// _chkQK_17
			// 
			_chkQK_17.AutoSize = true;
			_chkQK_17.BackColor = SystemColors.Control;
			_chkQK_17.Cursor = Cursors.Default;
			_chkQK_17.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_17.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_17, 17);
			_chkQK_17.Location = new Point(340, 91);
			_chkQK_17.Name = "_chkQK_17";
			_chkQK_17.RightToLeft = RightToLeft.No;
			_chkQK_17.Size = new Size(32, 18);
			_chkQK_17.TabIndex = 13;
			_chkQK_17.Text = "1";
			_chkQK_17.UseVisualStyleBackColor = false;
			// 
			// _chkQK_13
			// 
			_chkQK_13.AutoSize = true;
			_chkQK_13.BackColor = SystemColors.Control;
			_chkQK_13.Cursor = Cursors.Default;
			_chkQK_13.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_13.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_13, 13);
			_chkQK_13.Location = new Point(156, 91);
			_chkQK_13.Name = "_chkQK_13";
			_chkQK_13.RightToLeft = RightToLeft.No;
			_chkQK_13.Size = new Size(32, 18);
			_chkQK_13.TabIndex = 12;
			_chkQK_13.Text = "1";
			_chkQK_13.UseVisualStyleBackColor = false;
			// 
			// _chkQK_12
			// 
			_chkQK_12.AutoSize = true;
			_chkQK_12.BackColor = SystemColors.Control;
			_chkQK_12.Cursor = Cursors.Default;
			_chkQK_12.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_12.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_12, 12);
			_chkQK_12.Location = new Point(110, 91);
			_chkQK_12.Name = "_chkQK_12";
			_chkQK_12.RightToLeft = RightToLeft.No;
			_chkQK_12.Size = new Size(32, 18);
			_chkQK_12.TabIndex = 11;
			_chkQK_12.Text = "1";
			_chkQK_12.UseVisualStyleBackColor = false;
			// 
			// _chkQK_11
			// 
			_chkQK_11.AutoSize = true;
			_chkQK_11.BackColor = SystemColors.Control;
			_chkQK_11.Cursor = Cursors.Default;
			_chkQK_11.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_11.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_11, 11);
			_chkQK_11.Location = new Point(64, 91);
			_chkQK_11.Name = "_chkQK_11";
			_chkQK_11.RightToLeft = RightToLeft.No;
			_chkQK_11.Size = new Size(32, 18);
			_chkQK_11.TabIndex = 10;
			_chkQK_11.Text = "1";
			_chkQK_11.UseVisualStyleBackColor = false;
			// 
			// _chkQK_10
			// 
			_chkQK_10.AutoSize = true;
			_chkQK_10.BackColor = SystemColors.Control;
			_chkQK_10.Cursor = Cursors.Default;
			_chkQK_10.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_10.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_10, 10);
			_chkQK_10.Location = new Point(18, 91);
			_chkQK_10.Name = "_chkQK_10";
			_chkQK_10.RightToLeft = RightToLeft.No;
			_chkQK_10.Size = new Size(32, 18);
			_chkQK_10.TabIndex = 9;
			_chkQK_10.Text = "1";
			_chkQK_10.UseVisualStyleBackColor = false;
			// 
			// _chkQK_9
			// 
			_chkQK_9.AutoSize = true;
			_chkQK_9.BackColor = SystemColors.Control;
			_chkQK_9.Cursor = Cursors.Default;
			_chkQK_9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_9.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_9, 9);
			_chkQK_9.Location = new Point(432, 57);
			_chkQK_9.Name = "_chkQK_9";
			_chkQK_9.RightToLeft = RightToLeft.No;
			_chkQK_9.Size = new Size(32, 18);
			_chkQK_9.TabIndex = 8;
			_chkQK_9.Text = "1";
			_chkQK_9.UseVisualStyleBackColor = false;
			// 
			// _chkQK_8
			// 
			_chkQK_8.AutoSize = true;
			_chkQK_8.BackColor = SystemColors.Control;
			_chkQK_8.Cursor = Cursors.Default;
			_chkQK_8.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_8.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_8, 8);
			_chkQK_8.Location = new Point(386, 57);
			_chkQK_8.Name = "_chkQK_8";
			_chkQK_8.RightToLeft = RightToLeft.No;
			_chkQK_8.Size = new Size(32, 18);
			_chkQK_8.TabIndex = 7;
			_chkQK_8.Text = "1";
			_chkQK_8.UseVisualStyleBackColor = false;
			// 
			// _chkQK_7
			// 
			_chkQK_7.AutoSize = true;
			_chkQK_7.BackColor = SystemColors.Control;
			_chkQK_7.Cursor = Cursors.Default;
			_chkQK_7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_7.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_7, 7);
			_chkQK_7.Location = new Point(340, 57);
			_chkQK_7.Name = "_chkQK_7";
			_chkQK_7.RightToLeft = RightToLeft.No;
			_chkQK_7.Size = new Size(32, 18);
			_chkQK_7.TabIndex = 6;
			_chkQK_7.Text = "1";
			_chkQK_7.UseVisualStyleBackColor = false;
			// 
			// _chkQK_3
			// 
			_chkQK_3.AutoSize = true;
			_chkQK_3.BackColor = SystemColors.Control;
			_chkQK_3.Cursor = Cursors.Default;
			_chkQK_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_3.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_3, 3);
			_chkQK_3.Location = new Point(156, 57);
			_chkQK_3.Name = "_chkQK_3";
			_chkQK_3.RightToLeft = RightToLeft.No;
			_chkQK_3.Size = new Size(32, 18);
			_chkQK_3.TabIndex = 5;
			_chkQK_3.Text = "1";
			_chkQK_3.UseVisualStyleBackColor = false;
			// 
			// _chkQK_2
			// 
			_chkQK_2.AutoSize = true;
			_chkQK_2.BackColor = SystemColors.Control;
			_chkQK_2.Cursor = Cursors.Default;
			_chkQK_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_2.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_2, 2);
			_chkQK_2.Location = new Point(110, 57);
			_chkQK_2.Name = "_chkQK_2";
			_chkQK_2.RightToLeft = RightToLeft.No;
			_chkQK_2.Size = new Size(32, 18);
			_chkQK_2.TabIndex = 4;
			_chkQK_2.Text = "1";
			_chkQK_2.UseVisualStyleBackColor = false;
			// 
			// _chkQK_1
			// 
			_chkQK_1.AutoSize = true;
			_chkQK_1.BackColor = SystemColors.Control;
			_chkQK_1.Cursor = Cursors.Default;
			_chkQK_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_1.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_1, 1);
			_chkQK_1.Location = new Point(64, 57);
			_chkQK_1.Name = "_chkQK_1";
			_chkQK_1.RightToLeft = RightToLeft.No;
			_chkQK_1.Size = new Size(32, 18);
			_chkQK_1.TabIndex = 3;
			_chkQK_1.Text = "1";
			_chkQK_1.UseVisualStyleBackColor = false;
			// 
			// _chkQK_0
			// 
			_chkQK_0.AutoSize = true;
			_chkQK_0.BackColor = SystemColors.Control;
			_chkQK_0.Cursor = Cursors.Default;
			_chkQK_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQK_0.ForeColor = SystemColors.ControlText;
			chkQK.SetIndex(_chkQK_0, 0);
			_chkQK_0.Location = new Point(18, 57);
			_chkQK_0.Name = "_chkQK_0";
			_chkQK_0.RightToLeft = RightToLeft.No;
			_chkQK_0.Size = new Size(32, 18);
			_chkQK_0.TabIndex = 2;
			_chkQK_0.Text = "1";
			_chkQK_0.UseVisualStyleBackColor = false;
			// 
			// cmdCancel
			// 
			cmdCancel.BackColor = SystemColors.Control;
			cmdCancel.Cursor = Cursors.Default;
			cmdCancel.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCancel.ForeColor = SystemColors.ControlText;
			cmdCancel.Location = new Point(456, 412);
			cmdCancel.Name = "cmdCancel";
			cmdCancel.RightToLeft = RightToLeft.No;
			cmdCancel.Size = new Size(85, 25);
			cmdCancel.TabIndex = 0;
			cmdCancel.Text = "Ca&ncel";
			cmdCancel.UseVisualStyleBackColor = true;
			// 
			// lblQK
			// 
			lblQK.BackColor = SystemColors.Control;
			lblQK.Cursor = Cursors.Default;
			lblQK.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblQK.ForeColor = SystemColors.ControlText;
			lblQK.Location = new Point(603, 51);
			lblQK.Name = "lblQK";
			lblQK.RightToLeft = RightToLeft.No;
			lblQK.Size = new Size(25, 17);
			lblQK.TabIndex = 106;
			lblQK.Text = "0";
			// 
			// Label3
			// 
			Label3.BackColor = SystemColors.Control;
			Label3.Cursor = Cursors.Default;
			Label3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label3.ForeColor = SystemColors.ControlText;
			Label3.Location = new Point(475, 51);
			Label3.Name = "Label3";
			Label3.RightToLeft = RightToLeft.No;
			Label3.Size = new Size(121, 17);
			Label3.TabIndex = 105;
			Label3.Text = "Systems assigned to QK:";
			// 
			// Label1
			// 
			Label1.BackColor = SystemColors.Control;
			Label1.Cursor = Cursors.Default;
			Label1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.ForeColor = SystemColors.ControlText;
			Label1.Location = new Point(4, 8);
			Label1.Name = "Label1";
			Label1.RightToLeft = RightToLeft.No;
			Label1.Size = new Size(654, 37);
			Label1.TabIndex = 1;
			Label1.Text = resources.GetString("Label1.Text");
			// 
			// chkQK
			// 
			// 
			// frmSysQK
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(670, 451);
			Controls.Add(cmdAutoSel);
			Controls.Add(lstQK);
			Controls.Add(cmdOK);
			Controls.Add(cmdAllOff);
			Controls.Add(cmdAllOn);
			Controls.Add(_chkQK_16);
			Controls.Add(_chkQK_6);
			Controls.Add(_chkQK_86);
			Controls.Add(_chkQK_96);
			Controls.Add(_chkQK_95);
			Controls.Add(_chkQK_94);
			Controls.Add(_chkQK_85);
			Controls.Add(_chkQK_84);
			Controls.Add(_chkQK_76);
			Controls.Add(_chkQK_75);
			Controls.Add(_chkQK_74);
			Controls.Add(_chkQK_66);
			Controls.Add(_chkQK_65);
			Controls.Add(_chkQK_64);
			Controls.Add(_chkQK_56);
			Controls.Add(_chkQK_55);
			Controls.Add(_chkQK_54);
			Controls.Add(_chkQK_46);
			Controls.Add(_chkQK_45);
			Controls.Add(_chkQK_44);
			Controls.Add(_chkQK_36);
			Controls.Add(_chkQK_35);
			Controls.Add(_chkQK_34);
			Controls.Add(_chkQK_26);
			Controls.Add(_chkQK_25);
			Controls.Add(_chkQK_24);
			Controls.Add(_chkQK_15);
			Controls.Add(_chkQK_14);
			Controls.Add(_chkQK_5);
			Controls.Add(_chkQK_4);
			Controls.Add(_chkQK_97);
			Controls.Add(_chkQK_87);
			Controls.Add(_chkQK_77);
			Controls.Add(_chkQK_67);
			Controls.Add(_chkQK_57);
			Controls.Add(_chkQK_47);
			Controls.Add(_chkQK_37);
			Controls.Add(_chkQK_27);
			Controls.Add(_chkQK_99);
			Controls.Add(_chkQK_98);
			Controls.Add(_chkQK_93);
			Controls.Add(_chkQK_92);
			Controls.Add(_chkQK_91);
			Controls.Add(_chkQK_90);
			Controls.Add(_chkQK_89);
			Controls.Add(_chkQK_88);
			Controls.Add(_chkQK_83);
			Controls.Add(_chkQK_82);
			Controls.Add(_chkQK_81);
			Controls.Add(_chkQK_80);
			Controls.Add(_chkQK_79);
			Controls.Add(_chkQK_78);
			Controls.Add(_chkQK_73);
			Controls.Add(_chkQK_72);
			Controls.Add(_chkQK_71);
			Controls.Add(_chkQK_70);
			Controls.Add(_chkQK_69);
			Controls.Add(_chkQK_68);
			Controls.Add(_chkQK_63);
			Controls.Add(_chkQK_62);
			Controls.Add(_chkQK_61);
			Controls.Add(_chkQK_60);
			Controls.Add(_chkQK_59);
			Controls.Add(_chkQK_58);
			Controls.Add(_chkQK_53);
			Controls.Add(_chkQK_52);
			Controls.Add(_chkQK_51);
			Controls.Add(_chkQK_50);
			Controls.Add(_chkQK_49);
			Controls.Add(_chkQK_48);
			Controls.Add(_chkQK_43);
			Controls.Add(_chkQK_42);
			Controls.Add(_chkQK_41);
			Controls.Add(_chkQK_40);
			Controls.Add(_chkQK_39);
			Controls.Add(_chkQK_38);
			Controls.Add(_chkQK_33);
			Controls.Add(_chkQK_32);
			Controls.Add(_chkQK_31);
			Controls.Add(_chkQK_30);
			Controls.Add(_chkQK_29);
			Controls.Add(_chkQK_28);
			Controls.Add(_chkQK_23);
			Controls.Add(_chkQK_22);
			Controls.Add(_chkQK_21);
			Controls.Add(_chkQK_20);
			Controls.Add(_chkQK_19);
			Controls.Add(_chkQK_18);
			Controls.Add(_chkQK_17);
			Controls.Add(_chkQK_13);
			Controls.Add(_chkQK_12);
			Controls.Add(_chkQK_11);
			Controls.Add(_chkQK_10);
			Controls.Add(_chkQK_9);
			Controls.Add(_chkQK_8);
			Controls.Add(_chkQK_7);
			Controls.Add(_chkQK_3);
			Controls.Add(_chkQK_2);
			Controls.Add(_chkQK_1);
			Controls.Add(_chkQK_0);
			Controls.Add(cmdCancel);
			Controls.Add(lblQK);
			Controls.Add(Label3);
			Controls.Add(Label1);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedSingle;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 29);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmSysQK";
			RightToLeft = RightToLeft.No;
			Text = "System Quick Key Editor";
			((System.ComponentModel.ISupportInitialize)chkQK).EndInit();
			ResumeLayout(false);
			PerformLayout();

		}
		#endregion
	}
}