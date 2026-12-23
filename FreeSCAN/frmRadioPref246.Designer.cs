using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmRadioPref246
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmRadioPref246() : base()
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
		public Button Command1;
		public Button cmdApply;
		public Microsoft.VisualBasic.Compatibility.VB6.GroupBoxArray Frame22;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label1;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label17;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label42;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label45;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label46;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label47;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Line1;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Line2;
		public Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray chkBSC;
		public Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray chkCCBand;
		public Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray chkPref;
		public Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray chkWX;
		public Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray cmbAGC;
		public Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray cmbSearchKey;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optAlertMode;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optBackLight1;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optCCMode;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optGPSDispMode;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optPriMode;
		public Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray txtBBS;
		public Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray txtWX;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			Label Label53;
			Label Label22;
			Label Label33;
			Label Label44;
			Label Label15;
			Label Label6;
			Label Label16;
			Label Label27;
			Label Label3;
			Label Label52;
			Label Label30;
			Label Label34;
			Label Label48;
			Label Label51;
			Label Label12;
			Label Label8;
			Label Label9;
			Label Label10;
			Label Label11;
			GroupBox GroupBox1;
			Label Label32;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRadioPref246));
			Label Label31;
			Label Label29;
			Label Label28;
			var DataGridViewCellStyle1 = new DataGridViewCellStyle();
			var DataGridViewCellStyle2 = new DataGridViewCellStyle();
			Label Label54;
			chkUnitID = new CheckBox();
			PriIntTime = new ComboBox();
			MaxPriChan = new ComboBox();
			cmbBatChg = new ComboBox();
			chkXTGlobalAtt = new CheckBox();
			optXTChanLog2 = new RadioButton();
			optXTChanLog1 = new RadioButton();
			optXTChanLog0 = new RadioButton();
			chkXTP25LP = new CheckBox();
			chkXTKeySafe = new CheckBox();
			chkXTKeyLock = new CheckBox();
			ToolTip1 = new ToolTip(components);
			chkAnalogAGC = new CheckBox();
			chkDigitalAGC = new CheckBox();
			chkCloseCallOverride = new CheckBox();
			chkCCHits = new CheckBox();
			optCCCodeSearch2 = new RadioButton();
			chkLCDFlip = new CheckBox();
			chkActChanDisp = new CheckBox();
			optMode1 = new RadioButton();
			optMode2 = new RadioButton();
			OptMode3 = new RadioButton();
			_optPriMode_1 = new RadioButton();
			_optPriMode_2 = new RadioButton();
			chkBatSave = new CheckBox();
			Command1 = new Button();
			Command1.Click += new EventHandler(Command1_Click);
			cmdApply = new Button();
			cmdApply.Click += new EventHandler(cmdApply_Click);
			Frame22 = new Microsoft.VisualBasic.Compatibility.VB6.GroupBoxArray(components);
			Label1 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Label17 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Label42 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Label45 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Label46 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Label47 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Line1 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Line2 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			chkBSC = new Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray(components);
			chkCCBand = new Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray(components);
			chkPref = new Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray(components);
			chkWX = new Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray(components);
			cmbAGC = new Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray(components);
			cmbSearchKey = new Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray(components);
			optAlertMode = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			optBackLight1 = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			optCCMode = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			optGPSDispMode = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			optPriMode = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			txtBBS = new Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(components);
			txtWX = new Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(components);
			_optDispMode_TabPage9 = new TabPage();
			_Frame22_1 = new GroupBox();
			cmbP25Wait = new ComboBox();
			cmbP25Wait.DropDownClosed += new EventHandler(cmbP25Wait_DropDownClosed);
			_Label1_5 = new Label();
			_Label1_9 = new Label();
			_Frame22_0 = new GroupBox();
			_cmbAGC_5 = new ComboBox();
			_cmbAGC_4 = new ComboBox();
			_cmbAGC_3 = new ComboBox();
			_cmbAGC_2 = new ComboBox();
			_cmbAGC_1 = new ComboBox();
			_cmbAGC_0 = new ComboBox();
			_Label1_4 = new Label();
			_Label1_3 = new Label();
			_Label1_2 = new Label();
			_Label1_1 = new Label();
			_Label1_0 = new Label();
			Frame16 = new GroupBox();
			Frame17 = new Panel();
			_optGPSDispMode_0 = new RadioButton();
			_optGPSDispMode_1 = new RadioButton();
			_optGPSDispMode_2 = new RadioButton();
			_optGPSDispMode_3 = new RadioButton();
			_optGPSDispMode_4 = new RadioButton();
			Label38 = new Label();
			chkGPSKM = new CheckBox();
			chkGPSTimeFormat = new CheckBox();
			chkGPSDMS = new CheckBox();
			cmbGPSTimeZone = new ComboBox();
			Label39 = new Label();
			_optDispMode_TabPage8 = new TabPage();
			grdToneOut = new DataGridView();
			txtTonName = new DataGridViewTextBoxColumn();
			txtTonFreq = new DataGridViewTextBoxColumn();
			txtTonLowLimit = new DataGridViewTextBoxColumn();
			txtToneHiLimit = new DataGridViewTextBoxColumn();
			cmbTonDelay = new DataGridViewComboBoxColumn();
			cmbTonMod = new DataGridViewComboBoxColumn();
			cmbTonAltTone = new DataGridViewComboBoxColumn();
			cmbTonAltToneLevel = new DataGridViewComboBoxColumn();
			cmbTonAlertColor = new DataGridViewComboBoxColumn();
			cmbAlertFlash = new DataGridViewComboBoxColumn();
			cmbToneAtt = new DataGridViewCheckBoxColumn();
			cmbTonAGC = new DataGridViewCheckBoxColumn();
			cmbTonRecOut = new DataGridViewCheckBoxColumn();
			_optDispMode_TabPage7 = new TabPage();
			Frame15 = new GroupBox();
			Frame20 = new GroupBox();
			cmdUSCodes = new Button();
			cmdUSCodes.Click += new EventHandler(cmdUSCodes_Click);
			cmdCanuckKodes = new Button();
			cmdCanuckKodes.Click += new EventHandler(cmdCanuckKodes_Click);
			cmdResetWX = new Button();
			_txtWX_44 = new TextBox();
			_txtWX_43 = new TextBox();
			_txtWX_42 = new TextBox();
			_txtWX_41 = new TextBox();
			_txtWX_40 = new TextBox();
			_txtWX_39 = new TextBox();
			_txtWX_38 = new TextBox();
			_txtWX_37 = new TextBox();
			_txtWX_36 = new TextBox();
			_txtWX_35 = new TextBox();
			_txtWX_34 = new TextBox();
			_txtWX_33 = new TextBox();
			_txtWX_32 = new TextBox();
			_txtWX_31 = new TextBox();
			_txtWX_30 = new TextBox();
			_txtWX_29 = new TextBox();
			_txtWX_28 = new TextBox();
			_txtWX_27 = new TextBox();
			_txtWX_26 = new TextBox();
			_txtWX_25 = new TextBox();
			_txtWX_24 = new TextBox();
			_txtWX_23 = new TextBox();
			_txtWX_22 = new TextBox();
			_txtWX_21 = new TextBox();
			_txtWX_20 = new TextBox();
			_txtWX_19 = new TextBox();
			_txtWX_18 = new TextBox();
			_txtWX_17 = new TextBox();
			_txtWX_16 = new TextBox();
			_txtWX_15 = new TextBox();
			_txtWX_14 = new TextBox();
			_txtWX_13 = new TextBox();
			_txtWX_12 = new TextBox();
			_txtWX_11 = new TextBox();
			_txtWX_10 = new TextBox();
			_txtWX_9 = new TextBox();
			_txtWX_8 = new TextBox();
			_txtWX_7 = new TextBox();
			_txtWX_6 = new TextBox();
			_txtWX_5 = new TextBox();
			_txtWX_4 = new TextBox();
			_txtWX_3 = new TextBox();
			_txtWX_2 = new TextBox();
			_txtWX_1 = new TextBox();
			_txtWX_0 = new TextBox();
			cmbWXDelay = new ComboBox();
			_chkWX_2 = new CheckBox();
			_chkWX_1 = new CheckBox();
			_chkWX_0 = new CheckBox();
			_Label47_4 = new Label();
			_Label47_3 = new Label();
			_Label47_2 = new Label();
			_Label47_1 = new Label();
			_Label47_0 = new Label();
			Label43 = new Label();
			Delay = new Label();
			_optDispMode_TabPage6 = new TabPage();
			Frame18 = new GroupBox();
			_chkBSC_6 = new CheckBox();
			_chkBSC_7 = new CheckBox();
			_txtBBS_19 = new TextBox();
			_chkBSC_8 = new CheckBox();
			_txtBBS_18 = new TextBox();
			_chkBSC_9 = new CheckBox();
			_txtBBS_17 = new TextBox();
			_chkBSC_10 = new CheckBox();
			_txtBBS_16 = new TextBox();
			_chkBSC_11 = new CheckBox();
			_txtBBS_15 = new TextBox();
			_chkBSC_12 = new CheckBox();
			_txtBBS_14 = new TextBox();
			_chkBSC_13 = new CheckBox();
			_txtBBS_13 = new TextBox();
			_chkBSC_14 = new CheckBox();
			_txtBBS_12 = new TextBox();
			_chkBSC_15 = new CheckBox();
			_txtBBS_11 = new TextBox();
			_txtBBS_10 = new TextBox();
			_txtBBS_9 = new TextBox();
			_txtBBS_8 = new TextBox();
			_txtBBS_7 = new TextBox();
			_txtBBS_6 = new TextBox();
			_txtBBS_5 = new TextBox();
			_txtBBS_4 = new TextBox();
			_txtBBS_3 = new TextBox();
			_txtBBS_2 = new TextBox();
			_txtBBS_1 = new TextBox();
			_txtBBS_0 = new TextBox();
			_Label42_9 = new Label();
			_Label42_8 = new Label();
			_Label42_7 = new Label();
			_Label42_6 = new Label();
			_Label42_5 = new Label();
			_Label42_4 = new Label();
			_Label42_3 = new Label();
			_Label42_2 = new Label();
			_Label42_1 = new Label();
			_Label42_0 = new Label();
			Label41 = new Label();
			Label40 = new Label();
			_optDispMode_TabPage5 = new TabPage();
			Frame14 = new GroupBox();
			_chkBSC_5 = new CheckBox();
			_chkBSC_0 = new CheckBox();
			_chkBSC_1 = new CheckBox();
			_chkBSC_2 = new CheckBox();
			_chkBSC_3 = new CheckBox();
			_chkBSC_4 = new CheckBox();
			cmbSSHold = new ComboBox();
			cmbSSModMode = new ComboBox();
			cmbSSStep = new ComboBox();
			chkCCTapeOut = new CheckBox();
			cmbMaxAutoStore = new ComboBox();
			chkSSRepeater = new CheckBox();
			chkSSDataSkip = new CheckBox();
			cmbSSAtt = new CheckBox();
			cmbSSDelay = new ComboBox();
			Label37 = new Label();
			Label2 = new Label();
			Label35 = new Label();
			Label36 = new Label();
			Label4 = new Label();
			Label7 = new Label();
			_optDispMode_TabPage4 = new TabPage();
			Frame8 = new GroupBox();
			cmbSSHoldTime = new ComboBox();
			cmbSSHoldTime.TextChanged += new EventHandler(cmbSSHoldTime_TextChanged);
			cmbSSHoldTime.Leave += new EventHandler(cmbSSHoldTime_Leave);
			cmbSSsystem = new ComboBox();
			cmbSSsystem.TextChanged += new EventHandler(cmbSSsystem_TextChanged);
			cmbSSsystem.SelectedIndexChanged += new EventHandler(cmbSSsystem_SelectedIndexChanged);
			cmbSSsystem.Leave += new EventHandler(cmbSSsystem_Leave);
			cmbSSsystem.Validating += new System.ComponentModel.CancelEventHandler(cmbSSsystem_Validating);
			cmbSSDelayTime = new ComboBox();
			cmbSSDelayTime.TextChanged += new EventHandler(cmbSSDelayTime_TextChanged);
			cmbSSDelayTime.Leave += new EventHandler(cmbSSDelayTime_Leave);
			Frame9 = new GroupBox();
			txtSSPNumTag = new TextBox();
			txtSSPNumTag.TextChanged += new EventHandler(txtSSPNumTag_TextChanged);
			cmbSSPP25Wait = new ComboBox();
			chkSSPDigitalAGC = new CheckBox();
			chkSSPDigitalAGC.CheckStateChanged += new EventHandler(chkSSPDigitalAGC_CheckStateChanged);
			chkSSPAnalogAGC = new CheckBox();
			chkSSPAnalogAGC.CheckStateChanged += new EventHandler(chkSSPAnalogAGC_CheckStateChanged);
			cmbSSStartupKey = new ComboBox();
			cmbSSStartupKey.TextChanged += new EventHandler(cmbSSStartupKey_TextChanged);
			cmbSSStartupKey.Leave += new EventHandler(cmbSSStartupKey_Leave);
			cmbSSQuickKey = new ComboBox();
			cmbSSQuickKey.TextChanged += new EventHandler(cmbSSQuickKey_TextChanged);
			cmbSSQuickKey.Leave += new EventHandler(cmbSSQuickKey_Leave);
			chkSSTapeOut = new CheckBox();
			chkSSTapeOut.CheckStateChanged += new EventHandler(chkSSTapeOut_CheckStateChanged);
			Label23 = new Label();
			Label18 = new Label();
			chkSSAtt = new CheckBox();
			chkSSAtt.CheckStateChanged += new EventHandler(chkSSAtt_CheckStateChanged);
			Label21 = new Label();
			chkSrchLO = new CheckBox();
			chkSrchLO.CheckStateChanged += new EventHandler(chkSrchLO_CheckStateChanged);
			Label20 = new Label();
			Frame3 = new GroupBox();
			_cmbSearchKey_5 = new ComboBox();
			_cmbSearchKey_4 = new ComboBox();
			_cmbSearchKey_3 = new ComboBox();
			_cmbSearchKey_2 = new ComboBox();
			_cmbSearchKey_1 = new ComboBox();
			_cmbSearchKey_0 = new ComboBox();
			_Label17_6 = new Label();
			_Label17_5 = new Label();
			_Label17_4 = new Label();
			_Label17_3 = new Label();
			_Label17_2 = new Label();
			_Label17_0 = new Label();
			_optDispMode_TabPage3 = new TabPage();
			GroupBox2 = new GroupBox();
			grdGIF = new DataGridView();
			DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
			cmdClearGIF = new Button();
			cmdClearGIF.Click += new EventHandler(cmdClearGIF_Click);
			Frame7 = new GroupBox();
			grdFreqLO = new DataGridView();
			grdFreqLO.CellContentClick += new DataGridViewCellEventHandler(grdFreqLO_CellContentClick);
			grdFreqLO.CellEndEdit += new DataGridViewCellEventHandler(grdFreqLO_CellEndEdit);
			txtFreqLO = new DataGridViewTextBoxColumn();
			cmdClearLOFreq = new Button();
			cmdClearLOFreq.Click += new EventHandler(cmdClearLOFreq_Click);
			cmdClearLOFreqDup = new Button();
			_optDispMode_TabPage2 = new TabPage();
			CheckBox1 = new CheckBox();
			CheckBox1.CheckedChanged += new EventHandler(CheckBox1_CheckedChanged);
			grdCust = new DataGridView();
			grdCustName = new DataGridViewTextBoxColumn();
			grdCustLowLimit = new DataGridViewTextBoxColumn();
			grdCustHiLimit = new DataGridViewTextBoxColumn();
			grdCustDelay = new DataGridViewComboBoxColumn();
			grdCustLO = new DataGridViewCheckBoxColumn();
			grdCustEnabled = new DataGridViewCheckBoxColumn();
			grdCustHoldTime = new DataGridViewComboBoxColumn();
			grdCustSS = new DataGridViewComboBoxColumn();
			grdCustAtt = new DataGridViewCheckBoxColumn();
			grdCustDataSkip = new DataGridViewCheckBoxColumn();
			grdCustCtlChn = new DataGridViewCheckBoxColumn();
			grdCustQK = new DataGridViewComboBoxColumn();
			grdCustStartupKey = new DataGridViewComboBoxColumn();
			grdCustModulation = new DataGridViewComboBoxColumn();
			grdCustNumTag = new DataGridViewTextBoxColumn();
			grdCustAGCA = new DataGridViewCheckBoxColumn();
			grdCustAGCD = new DataGridViewCheckBoxColumn();
			grdCustP25Wait = new DataGridViewComboBoxColumn();
			grdCustTapeOut = new DataGridViewCheckBoxColumn();
			cmdCSDefault = new Button();
			cmdCSDefault.Click += new EventHandler(cmdCSDefault_Click);
			_optDispMode_TabPage1 = new TabPage();
			Frame2 = new GroupBox();
			Frame12 = new GroupBox();
			optCCCodeSearch1 = new RadioButton();
			optCCCodeSearch0 = new RadioButton();
			chkCCAGCD = new CheckBox();
			chkCCAGCA = new CheckBox();
			cmbCCPauseTime = new ComboBox();
			cmbCCQuickKey = new ComboBox();
			Label26 = new Label();
			Frame11 = new GroupBox();
			cmbCCAltCol = new ComboBox();
			cmbCCAltPat = new ComboBox();
			sldCCVol = new TrackBar();
			_optAlertMode_0 = new RadioButton();
			_optAlertMode_1 = new RadioButton();
			_optAlertMode_2 = new RadioButton();
			_optAlertMode_3 = new RadioButton();
			cmbCloseCallAlertType = new ComboBox();
			Label49 = new Label();
			Label25 = new Label();
			Label24 = new Label();
			Label19 = new Label();
			Label5 = new Label();
			Frame10 = new GroupBox();
			_optCCMode_2 = new RadioButton();
			_optCCMode_1 = new RadioButton();
			_optCCMode_0 = new RadioButton();
			Frame4 = new GroupBox();
			_chkCCBand_6 = new CheckBox();
			_chkCCBand_5 = new CheckBox();
			_chkCCBand_4 = new CheckBox();
			_chkCCBand_3 = new CheckBox();
			_chkCCBand_2 = new CheckBox();
			_chkCCBand_1 = new CheckBox();
			_chkCCBand_0 = new CheckBox();
			Label50 = new Label();
			_optDispMode_TabPage0 = new TabPage();
			fraBackLight = new GroupBox();
			_optBackLight1_5 = new RadioButton();
			_optBackLight1_4 = new RadioButton();
			_optBackLight1_3 = new RadioButton();
			_optBackLight1_2 = new RadioButton();
			_optBackLight1_1 = new RadioButton();
			_optBackLight1_0 = new RadioButton();
			frmGeneral = new GroupBox();
			_optPriMode_0 = new RadioButton();
			sldKeyBeep = new TrackBar();
			Frame1 = new GroupBox();
			txtStartupMsg1 = new TextBox();
			txtStartUpMsg2 = new TextBox();
			txtStartUpMsg4 = new TextBox();
			txtStartUpMsg3 = new TextBox();
			cmdBlank = new Button();
			cmdBlank.Click += new EventHandler(cmdBlank_Click);
			Frame5 = new GroupBox();
			optBacklightWhite = new RadioButton();
			optBacklightYellow = new RadioButton();
			optBacklightMagenta = new RadioButton();
			optBacklightBlue = new RadioButton();
			optBacklightCyan = new RadioButton();
			optBacklightRed = new RadioButton();
			optBacklightGreen = new RadioButton();
			Frame6 = new GroupBox();
			Label14 = new Label();
			Label13 = new Label();
			sldLCDContrast = new TrackBar();
			Frame21 = new GroupBox();
			sldXTBright = new TrackBar();
			_optBackLight1_10 = new RadioButton();
			_optBackLight1_9 = new RadioButton();
			_optBackLight1_8 = new RadioButton();
			_optBackLight1_7 = new RadioButton();
			_optBackLight1_6 = new RadioButton();
			optDispMode = new TabControl();
			cmbState = new ComboBox();
			Label53 = new Label();
			Label22 = new Label();
			Label33 = new Label();
			Label44 = new Label();
			Label15 = new Label();
			Label6 = new Label();
			Label16 = new Label();
			Label27 = new Label();
			Label3 = new Label();
			Label52 = new Label();
			Label30 = new Label();
			Label34 = new Label();
			Label48 = new Label();
			Label51 = new Label();
			Label12 = new Label();
			Label8 = new Label();
			Label9 = new Label();
			Label10 = new Label();
			Label11 = new Label();
			GroupBox1 = new GroupBox();
			Label32 = new Label();
			Label31 = new Label();
			Label29 = new Label();
			Label28 = new Label();
			Label54 = new Label();
			GroupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)Frame22).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label1).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label17).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label42).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label45).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label46).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label47).BeginInit();
			((System.ComponentModel.ISupportInitialize)Line1).BeginInit();
			((System.ComponentModel.ISupportInitialize)Line2).BeginInit();
			((System.ComponentModel.ISupportInitialize)chkBSC).BeginInit();
			((System.ComponentModel.ISupportInitialize)chkCCBand).BeginInit();
			((System.ComponentModel.ISupportInitialize)chkPref).BeginInit();
			((System.ComponentModel.ISupportInitialize)chkWX).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmbAGC).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmbSearchKey).BeginInit();
			((System.ComponentModel.ISupportInitialize)optAlertMode).BeginInit();
			((System.ComponentModel.ISupportInitialize)optBackLight1).BeginInit();
			((System.ComponentModel.ISupportInitialize)optCCMode).BeginInit();
			((System.ComponentModel.ISupportInitialize)optGPSDispMode).BeginInit();
			((System.ComponentModel.ISupportInitialize)optPriMode).BeginInit();
			((System.ComponentModel.ISupportInitialize)txtBBS).BeginInit();
			((System.ComponentModel.ISupportInitialize)txtWX).BeginInit();
			_optDispMode_TabPage9.SuspendLayout();
			_Frame22_1.SuspendLayout();
			_Frame22_0.SuspendLayout();
			Frame16.SuspendLayout();
			Frame17.SuspendLayout();
			_optDispMode_TabPage8.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdToneOut).BeginInit();
			_optDispMode_TabPage7.SuspendLayout();
			Frame15.SuspendLayout();
			Frame20.SuspendLayout();
			_optDispMode_TabPage6.SuspendLayout();
			Frame18.SuspendLayout();
			_optDispMode_TabPage5.SuspendLayout();
			Frame14.SuspendLayout();
			_optDispMode_TabPage4.SuspendLayout();
			Frame8.SuspendLayout();
			Frame9.SuspendLayout();
			Frame3.SuspendLayout();
			_optDispMode_TabPage3.SuspendLayout();
			GroupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdGIF).BeginInit();
			Frame7.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdFreqLO).BeginInit();
			_optDispMode_TabPage2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdCust).BeginInit();
			_optDispMode_TabPage1.SuspendLayout();
			Frame2.SuspendLayout();
			Frame12.SuspendLayout();
			Frame11.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)sldCCVol).BeginInit();
			Frame10.SuspendLayout();
			Frame4.SuspendLayout();
			_optDispMode_TabPage0.SuspendLayout();
			fraBackLight.SuspendLayout();
			frmGeneral.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)sldKeyBeep).BeginInit();
			Frame1.SuspendLayout();
			Frame5.SuspendLayout();
			Frame6.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)sldLCDContrast).BeginInit();
			Frame21.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)sldXTBright).BeginInit();
			optDispMode.SuspendLayout();
			SuspendLayout();
			// 
			// Label53
			// 
			Label53.AutoSize = true;
			Label53.Location = new Point(4, 245);
			Label53.Name = "Label53";
			Label53.Size = new Size(239, 14);
			Label53.TabIndex = 133;
			Label53.Text = "Search keys 4-6 are valid for the BCD996T only.";
			// 
			// Label22
			// 
			Label22.AutoSize = true;
			Label22.BackColor = SystemColors.Control;
			Label22.Cursor = Cursors.Default;
			Label22.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label22.ForeColor = SystemColors.ControlText;
			Label22.Location = new Point(10, 103);
			Label22.Name = "Label22";
			Label22.RightToLeft = RightToLeft.No;
			Label22.Size = new Size(56, 14);
			Label22.TabIndex = 138;
			Label22.Text = "Quick Key";
			// 
			// Label33
			// 
			Label33.AutoSize = true;
			Label33.BackColor = SystemColors.Control;
			Label33.Cursor = Cursors.Default;
			Label33.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label33.ForeColor = SystemColors.ControlText;
			Label33.Location = new Point(125, 20);
			Label33.Name = "Label33";
			Label33.RightToLeft = RightToLeft.No;
			Label33.Size = new Size(64, 14);
			Label33.TabIndex = 139;
			Label33.Text = "Number Tag";
			ToolTip1.SetToolTip(Label33, "Enter 1-999 or NONE");
			// 
			// Label44
			// 
			Label44.AutoSize = true;
			Label44.BackColor = SystemColors.Control;
			Label44.Cursor = Cursors.Default;
			Label44.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label44.ForeColor = SystemColors.ControlText;
			Label44.Location = new Point(116, 47);
			Label44.Name = "Label44";
			Label44.RightToLeft = RightToLeft.No;
			Label44.Size = new Size(74, 14);
			Label44.TabIndex = 140;
			Label44.Text = "P25 Wait Time";
			// 
			// Label15
			// 
			Label15.AutoSize = true;
			Label15.BackColor = SystemColors.Control;
			Label15.Cursor = Cursors.Default;
			Label15.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label15.ForeColor = SystemColors.ControlText;
			Label15.Location = new Point(44, 115);
			Label15.Name = "Label15";
			Label15.RightToLeft = RightToLeft.No;
			Label15.Size = new Size(86, 14);
			Label15.TabIndex = 367;
			Label15.Text = "Handhelds Only:";
			// 
			// Label6
			// 
			Label6.AutoSize = true;
			Label6.BackColor = SystemColors.Control;
			Label6.Cursor = Cursors.Default;
			Label6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label6.ForeColor = SystemColors.ControlText;
			Label6.Location = new Point(48, 229);
			Label6.Name = "Label6";
			Label6.RightToLeft = RightToLeft.No;
			Label6.Size = new Size(98, 14);
			Label6.TabIndex = 374;
			Label6.Text = "XT Scanners Only:";
			// 
			// Label16
			// 
			Label16.AutoSize = true;
			Label16.BackColor = SystemColors.Control;
			Label16.Cursor = Cursors.Default;
			Label16.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label16.ForeColor = SystemColors.ControlText;
			Label16.Location = new Point(7, 283);
			Label16.Name = "Label16";
			Label16.RightToLeft = RightToLeft.No;
			Label16.Size = new Size(64, 14);
			Label16.TabIndex = 377;
			Label16.Text = "Light Colour";
			// 
			// Label27
			// 
			Label27.AutoSize = true;
			Label27.BackColor = SystemColors.Control;
			Label27.Cursor = Cursors.Default;
			Label27.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label27.ForeColor = SystemColors.ControlText;
			Label27.Location = new Point(8, 257);
			Label27.Name = "Label27";
			Label27.RightToLeft = RightToLeft.No;
			Label27.Size = new Size(59, 14);
			Label27.TabIndex = 378;
			Label27.Text = "Light Flash";
			// 
			// Label3
			// 
			Label3.BackColor = SystemColors.Control;
			Label3.Cursor = Cursors.Default;
			Label3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label3.ForeColor = SystemColors.ControlText;
			Label3.Location = new Point(8, 17);
			Label3.Name = "Label3";
			Label3.RightToLeft = RightToLeft.No;
			Label3.Size = new Size(73, 17);
			Label3.TabIndex = 152;
			Label3.Text = "CC Delay Time";
			// 
			// Label52
			// 
			Label52.AutoSize = true;
			Label52.BackColor = SystemColors.Control;
			Label52.Cursor = Cursors.Default;
			Label52.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label52.ForeColor = SystemColors.ControlText;
			Label52.Location = new Point(62, 159);
			Label52.Name = "Label52";
			Label52.RightToLeft = RightToLeft.No;
			Label52.Size = new Size(79, 14);
			Label52.TabIndex = 368;
			Label52.Text = "Digital XT Only:";
			// 
			// Label30
			// 
			Label30.AutoSize = true;
			Label30.BackColor = SystemColors.Control;
			Label30.Cursor = Cursors.Default;
			Label30.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label30.ForeColor = SystemColors.ControlText;
			Label30.Location = new Point(49, 92);
			Label30.Name = "Label30";
			Label30.RightToLeft = RightToLeft.No;
			Label30.Size = new Size(90, 14);
			Label30.TabIndex = 369;
			Label30.Text = "CC Code Search:";
			// 
			// Label34
			// 
			Label34.AutoSize = true;
			Label34.BackColor = SystemColors.Control;
			Label34.Cursor = Cursors.Default;
			Label34.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label34.ForeColor = SystemColors.ControlText;
			Label34.Location = new Point(103, 19);
			Label34.Name = "Label34";
			Label34.RightToLeft = RightToLeft.No;
			Label34.Size = new Size(108, 14);
			Label34.TabIndex = 368;
			Label34.Text = "Brightness (XT Only)";
			// 
			// Label48
			// 
			Label48.AutoSize = true;
			Label48.BackColor = SystemColors.Control;
			Label48.Cursor = Cursors.Default;
			Label48.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label48.ForeColor = SystemColors.ControlText;
			Label48.Location = new Point(108, 42);
			Label48.Name = "Label48";
			Label48.RightToLeft = RightToLeft.No;
			Label48.Size = new Size(29, 14);
			Label48.TabIndex = 369;
			Label48.Text = "Low";
			// 
			// Label51
			// 
			Label51.AutoSize = true;
			Label51.BackColor = SystemColors.Control;
			Label51.Cursor = Cursors.Default;
			Label51.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label51.ForeColor = SystemColors.ControlText;
			Label51.Location = new Point(185, 42);
			Label51.Name = "Label51";
			Label51.RightToLeft = RightToLeft.No;
			Label51.Size = new Size(28, 14);
			Label51.TabIndex = 370;
			Label51.Text = "High";
			// 
			// Label12
			// 
			Label12.AutoSize = true;
			Label12.BackColor = SystemColors.Control;
			Label12.Cursor = Cursors.Default;
			Label12.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label12.ForeColor = SystemColors.ControlText;
			Label12.Location = new Point(82, 26);
			Label12.Name = "Label12";
			Label12.RightToLeft = RightToLeft.No;
			Label12.Size = new Size(71, 14);
			Label12.TabIndex = 123;
			Label12.Text = "LCD Contrast";
			// 
			// Label8
			// 
			Label8.BackColor = SystemColors.Control;
			Label8.Cursor = Cursors.Default;
			Label8.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label8.ForeColor = SystemColors.ControlText;
			Label8.Location = new Point(60, 24);
			Label8.Name = "Label8";
			Label8.RightToLeft = RightToLeft.No;
			Label8.Size = new Size(89, 17);
			Label8.TabIndex = 117;
			Label8.Text = "Key Beep Level";
			// 
			// Label9
			// 
			Label9.BackColor = SystemColors.Control;
			Label9.Cursor = Cursors.Default;
			Label9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label9.ForeColor = SystemColors.ControlText;
			Label9.Location = new Point(12, 44);
			Label9.Name = "Label9";
			Label9.RightToLeft = RightToLeft.No;
			Label9.Size = new Size(31, 17);
			Label9.TabIndex = 118;
			Label9.Text = "Auto";
			// 
			// Label10
			// 
			Label10.AutoSize = true;
			Label10.BackColor = SystemColors.Control;
			Label10.Cursor = Cursors.Default;
			Label10.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label10.ForeColor = SystemColors.ControlText;
			Label10.Location = new Point(152, 40);
			Label10.Name = "Label10";
			Label10.RightToLeft = RightToLeft.No;
			Label10.Size = new Size(23, 14);
			Label10.TabIndex = 119;
			Label10.Text = "Off";
			// 
			// Label11
			// 
			Label11.BackColor = SystemColors.Control;
			Label11.Cursor = Cursors.Default;
			Label11.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label11.ForeColor = SystemColors.ControlText;
			Label11.Location = new Point(75, 66);
			Label11.Name = "Label11";
			Label11.RightToLeft = RightToLeft.No;
			Label11.Size = new Size(56, 17);
			Label11.TabIndex = 120;
			Label11.Text = "Medium";
			// 
			// GroupBox1
			// 
			GroupBox1.Controls.Add(chkUnitID);
			GroupBox1.Controls.Add(PriIntTime);
			GroupBox1.Controls.Add(Label32);
			GroupBox1.Controls.Add(MaxPriChan);
			GroupBox1.Controls.Add(Label31);
			GroupBox1.Controls.Add(cmbBatChg);
			GroupBox1.Controls.Add(Label29);
			GroupBox1.Controls.Add(chkXTGlobalAtt);
			GroupBox1.Controls.Add(Label28);
			GroupBox1.Controls.Add(optXTChanLog2);
			GroupBox1.Controls.Add(optXTChanLog1);
			GroupBox1.Controls.Add(optXTChanLog0);
			GroupBox1.Controls.Add(chkXTP25LP);
			GroupBox1.Controls.Add(chkXTKeySafe);
			GroupBox1.Controls.Add(chkXTKeyLock);
			GroupBox1.ForeColor = Color.Black;
			GroupBox1.Location = new Point(194, 134);
			GroupBox1.Name = "GroupBox1";
			GroupBox1.Size = new Size(302, 226);
			GroupBox1.TabIndex = 362;
			GroupBox1.TabStop = false;
			GroupBox1.Text = "XT Specific";
			// 
			// chkUnitID
			// 
			chkUnitID.AutoSize = true;
			chkUnitID.Location = new Point(7, 90);
			chkUnitID.Name = "chkUnitID";
			chkUnitID.Size = new Size(91, 18);
			chkUnitID.TabIndex = 139;
			chkUnitID.Text = "Enable Unit ID";
			chkUnitID.UseVisualStyleBackColor = true;
			// 
			// PriIntTime
			// 
			PriIntTime.DropDownStyle = ComboBoxStyle.DropDownList;
			PriIntTime.FormattingEnabled = true;
			PriIntTime.Location = new Point(210, 147);
			PriIntTime.Name = "PriIntTime";
			PriIntTime.Size = new Size(52, 22);
			PriIntTime.TabIndex = 138;
			// 
			// Label32
			// 
			Label32.AutoSize = true;
			Label32.BackColor = SystemColors.Control;
			Label32.Cursor = Cursors.Default;
			Label32.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label32.ForeColor = SystemColors.ControlText;
			Label32.Location = new Point(181, 130);
			Label32.Name = "Label32";
			Label32.RightToLeft = RightToLeft.No;
			Label32.Size = new Size(103, 14);
			Label32.TabIndex = 137;
			Label32.Text = "Priority Interval Time";
			// 
			// MaxPriChan
			// 
			MaxPriChan.DropDownStyle = ComboBoxStyle.DropDownList;
			MaxPriChan.FormattingEnabled = true;
			MaxPriChan.Location = new Point(210, 90);
			MaxPriChan.Name = "MaxPriChan";
			MaxPriChan.Size = new Size(52, 22);
			MaxPriChan.TabIndex = 136;
			ToolTip1.SetToolTip(MaxPriChan, resources.GetString("MaxPriChan.ToolTip"));
			// 
			// Label31
			// 
			Label31.AutoSize = true;
			Label31.BackColor = SystemColors.Control;
			Label31.Cursor = Cursors.Default;
			Label31.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label31.ForeColor = SystemColors.ControlText;
			Label31.Location = new Point(165, 72);
			Label31.Name = "Label31";
			Label31.RightToLeft = RightToLeft.No;
			Label31.Size = new Size(135, 14);
			Label31.TabIndex = 135;
			Label31.Text = "Maximum Priority Channels";
			// 
			// cmbBatChg
			// 
			cmbBatChg.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbBatChg.FormattingEnabled = true;
			cmbBatChg.Location = new Point(210, 32);
			cmbBatChg.Name = "cmbBatChg";
			cmbBatChg.Size = new Size(52, 22);
			cmbBatChg.TabIndex = 134;
			// 
			// Label29
			// 
			Label29.AutoSize = true;
			Label29.BackColor = SystemColors.Control;
			Label29.Cursor = Cursors.Default;
			Label29.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label29.ForeColor = SystemColors.ControlText;
			Label29.Location = new Point(178, 15);
			Label29.Name = "Label29";
			Label29.RightToLeft = RightToLeft.No;
			Label29.Size = new Size(105, 14);
			Label29.TabIndex = 133;
			Label29.Text = "Battery Charge Time";
			// 
			// chkXTGlobalAtt
			// 
			chkXTGlobalAtt.AutoSize = true;
			chkXTGlobalAtt.Location = new Point(7, 70);
			chkXTGlobalAtt.Name = "chkXTGlobalAtt";
			chkXTGlobalAtt.Size = new Size(135, 18);
			chkXTGlobalAtt.TabIndex = 132;
			chkXTGlobalAtt.Text = "Use &Global Attenuation";
			ToolTip1.SetToolTip(chkXTGlobalAtt, "Attenuate all signals by 20dB");
			chkXTGlobalAtt.UseVisualStyleBackColor = true;
			// 
			// Label28
			// 
			Label28.AutoSize = true;
			Label28.BackColor = SystemColors.Control;
			Label28.Cursor = Cursors.Default;
			Label28.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label28.ForeColor = SystemColors.ControlText;
			Label28.Location = new Point(6, 116);
			Label28.Name = "Label28";
			Label28.RightToLeft = RightToLeft.No;
			Label28.Size = new Size(72, 14);
			Label28.TabIndex = 131;
			Label28.Text = "C-Ch Logging";
			// 
			// optXTChanLog2
			// 
			optXTChanLog2.BackColor = SystemColors.Control;
			optXTChanLog2.Cursor = Cursors.Default;
			optXTChanLog2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optXTChanLog2.ForeColor = SystemColors.ControlText;
			optXTChanLog2.Location = new Point(6, 164);
			optXTChanLog2.Name = "optXTChanLog2";
			optXTChanLog2.RightToLeft = RightToLeft.No;
			optXTChanLog2.Size = new Size(86, 17);
			optXTChanLog2.TabIndex = 130;
			optXTChanLog2.TabStop = true;
			optXTChanLog2.Text = "Extended";
			ToolTip1.SetToolTip(optXTChanLog2, "When data stream output function is set to extend, the scanner will output the da" + "ta stream in the following format: <Msg Type>,<CC data>.,<decoded description>.");
			optXTChanLog2.UseVisualStyleBackColor = false;
			// 
			// optXTChanLog1
			// 
			optXTChanLog1.BackColor = SystemColors.Control;
			optXTChanLog1.Cursor = Cursors.Default;
			optXTChanLog1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optXTChanLog1.ForeColor = SystemColors.ControlText;
			optXTChanLog1.Location = new Point(6, 147);
			optXTChanLog1.Name = "optXTChanLog1";
			optXTChanLog1.RightToLeft = RightToLeft.No;
			optXTChanLog1.Size = new Size(86, 17);
			optXTChanLog1.TabIndex = 129;
			optXTChanLog1.TabStop = true;
			optXTChanLog1.Text = "On";
			ToolTip1.SetToolTip(optXTChanLog1, "When data stream output is set to on, the scanner will output the data stream in " + "the following format: <Msg Type>,<CC data>.");
			optXTChanLog1.UseVisualStyleBackColor = false;
			// 
			// optXTChanLog0
			// 
			optXTChanLog0.BackColor = SystemColors.Control;
			optXTChanLog0.Cursor = Cursors.Default;
			optXTChanLog0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optXTChanLog0.ForeColor = SystemColors.ControlText;
			optXTChanLog0.Location = new Point(6, 130);
			optXTChanLog0.Name = "optXTChanLog0";
			optXTChanLog0.RightToLeft = RightToLeft.No;
			optXTChanLog0.Size = new Size(86, 17);
			optXTChanLog0.TabIndex = 128;
			optXTChanLog0.TabStop = true;
			optXTChanLog0.Text = "Off";
			ToolTip1.SetToolTip(optXTChanLog0, "data stream is not outputted");
			optXTChanLog0.UseVisualStyleBackColor = false;
			// 
			// chkXTP25LP
			// 
			chkXTP25LP.AutoSize = true;
			chkXTP25LP.Location = new Point(7, 52);
			chkXTP25LP.Name = "chkXTP25LP";
			chkXTP25LP.Size = new Size(145, 18);
			chkXTP25LP.TabIndex = 127;
			chkXTP25LP.Text = "Use P25 Low-Pass Filter";
			ToolTip1.SetToolTip(chkXTP25LP, "Helps with P25 reception. Digital XT scanners only.");
			chkXTP25LP.UseVisualStyleBackColor = true;
			// 
			// chkXTKeySafe
			// 
			chkXTKeySafe.AutoSize = true;
			chkXTKeySafe.Location = new Point(7, 34);
			chkXTKeySafe.Name = "chkXTKeySafe";
			chkXTKeySafe.Size = new Size(71, 18);
			chkXTKeySafe.TabIndex = 126;
			chkXTKeySafe.Text = "Key Safe";
			ToolTip1.SetToolTip(chkXTKeySafe, "This mode helps keep novice users from accidentally changing parameters or modes." + "Some keys don't work in this mode. XT Scanners only.");
			chkXTKeySafe.UseVisualStyleBackColor = true;
			// 
			// chkXTKeyLock
			// 
			chkXTKeyLock.AutoSize = true;
			chkXTKeyLock.Location = new Point(7, 16);
			chkXTKeyLock.Name = "chkXTKeyLock";
			chkXTKeyLock.Size = new Size(71, 18);
			chkXTKeyLock.TabIndex = 125;
			chkXTKeyLock.Text = "Key Lock";
			ToolTip1.SetToolTip(chkXTKeyLock, "This feature disables the keypad and scroll to prevent any accidental input. Hand" + "held XT scanners only.");
			chkXTKeyLock.UseVisualStyleBackColor = true;
			// 
			// chkAnalogAGC
			// 
			chkAnalogAGC.BackColor = SystemColors.Control;
			chkAnalogAGC.Cursor = Cursors.Default;
			chkAnalogAGC.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkAnalogAGC.ForeColor = SystemColors.ControlText;
			chkAnalogAGC.Location = new Point(31, 155);
			chkAnalogAGC.Name = "chkAnalogAGC";
			chkAnalogAGC.RightToLeft = RightToLeft.No;
			chkAnalogAGC.Size = new Size(129, 17);
			chkAnalogAGC.TabIndex = 392;
			chkAnalogAGC.Text = "Enable A&nalog AGC";
			ToolTip1.SetToolTip(chkAnalogAGC, "Not applicable to XT scanners");
			chkAnalogAGC.UseVisualStyleBackColor = false;
			// 
			// chkDigitalAGC
			// 
			chkDigitalAGC.BackColor = SystemColors.Control;
			chkDigitalAGC.Cursor = Cursors.Default;
			chkDigitalAGC.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkDigitalAGC.ForeColor = SystemColors.ControlText;
			chkDigitalAGC.Location = new Point(31, 171);
			chkDigitalAGC.Name = "chkDigitalAGC";
			chkDigitalAGC.RightToLeft = RightToLeft.No;
			chkDigitalAGC.Size = new Size(121, 17);
			chkDigitalAGC.TabIndex = 393;
			chkDigitalAGC.Text = "Enable &Digital AGC";
			ToolTip1.SetToolTip(chkDigitalAGC, "Not applicable to XT scanners");
			chkDigitalAGC.UseVisualStyleBackColor = false;
			// 
			// chkCloseCallOverride
			// 
			chkCloseCallOverride.BackColor = SystemColors.Control;
			chkCloseCallOverride.Cursor = Cursors.Default;
			chkCloseCallOverride.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkCloseCallOverride.ForeColor = SystemColors.ControlText;
			chkCloseCallOverride.Location = new Point(16, 64);
			chkCloseCallOverride.Name = "chkCloseCallOverride";
			chkCloseCallOverride.RightToLeft = RightToLeft.No;
			chkCloseCallOverride.Size = new Size(97, 25);
			chkCloseCallOverride.TabIndex = 21;
			chkCloseCallOverride.Text = "O&verride Mode";
			ToolTip1.SetToolTip(chkCloseCallOverride, "Enable this to allow you to automatically tune into a discovered frequency by pus" + "hing any key");
			chkCloseCallOverride.UseVisualStyleBackColor = false;
			// 
			// chkCCHits
			// 
			chkCCHits.BackColor = SystemColors.Control;
			chkCCHits.Cursor = Cursors.Default;
			chkCCHits.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkCCHits.ForeColor = SystemColors.ControlText;
			chkCCHits.Location = new Point(7, 74);
			chkCCHits.Name = "chkCCHits";
			chkCCHits.RightToLeft = RightToLeft.No;
			chkCCHits.Size = new Size(166, 17);
			chkCCHits.TabIndex = 33;
			chkCCHits.Text = "Disable CC Hits with Scan";
			ToolTip1.SetToolTip(chkCCHits, "Hits With Scan scans recently captured Close Call frequencies for audio.");
			chkCCHits.UseVisualStyleBackColor = false;
			// 
			// optCCCodeSearch2
			// 
			optCCCodeSearch2.AutoSize = true;
			optCCCodeSearch2.Location = new Point(6, 124);
			optCCCodeSearch2.Name = "optCCCodeSearch2";
			optCCCodeSearch2.Size = new Size(68, 18);
			optCCCodeSearch2.TabIndex = 372;
			optCCCodeSearch2.TabStop = true;
			optCCCodeSearch2.Text = "P&25 NAC";
			ToolTip1.SetToolTip(optCCCodeSearch2, "Available for digital XT only.");
			optCCCodeSearch2.UseVisualStyleBackColor = true;
			// 
			// chkLCDFlip
			// 
			chkLCDFlip.BackColor = SystemColors.Control;
			chkLCDFlip.Cursor = Cursors.Default;
			chkLCDFlip.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkLCDFlip.ForeColor = SystemColors.ControlText;
			chkLCDFlip.Location = new Point(8, 144);
			chkLCDFlip.Name = "chkLCDFlip";
			chkLCDFlip.RightToLeft = RightToLeft.No;
			chkLCDFlip.Size = new Size(185, 17);
			chkLCDFlip.TabIndex = 47;
			chkLCDFlip.Text = "Flip Display Upside-Down";
			ToolTip1.SetToolTip(chkLCDFlip, "15/996 Only");
			chkLCDFlip.UseVisualStyleBackColor = false;
			// 
			// chkActChanDisp
			// 
			chkActChanDisp.BackColor = SystemColors.Control;
			chkActChanDisp.Cursor = Cursors.Default;
			chkActChanDisp.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkActChanDisp.ForeColor = SystemColors.ControlText;
			chkActChanDisp.Location = new Point(8, 128);
			chkActChanDisp.Name = "chkActChanDisp";
			chkActChanDisp.RightToLeft = RightToLeft.No;
			chkActChanDisp.Size = new Size(201, 17);
			chkActChanDisp.TabIndex = 46;
			chkActChanDisp.Text = "Enable Active Channel Display Mode";
			ToolTip1.SetToolTip(chkActChanDisp, "Clear this if you wish to have the active frequency displayed in a trunk system");
			chkActChanDisp.UseVisualStyleBackColor = false;
			// 
			// optMode1
			// 
			optMode1.BackColor = SystemColors.Control;
			optMode1.Cursor = Cursors.Default;
			optMode1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optMode1.ForeColor = SystemColors.ControlText;
			optMode1.Location = new Point(8, 75);
			optMode1.Name = "optMode1";
			optMode1.RightToLeft = RightToLeft.No;
			optMode1.Size = new Size(145, 17);
			optMode1.TabIndex = 43;
			optMode1.TabStop = true;
			optMode1.Text = "Mode 1 (Channel Data)";
			ToolTip1.SetToolTip(optMode1, "Mode1 indicates the channel data under the Channel Name.");
			optMode1.UseVisualStyleBackColor = false;
			// 
			// optMode2
			// 
			optMode2.BackColor = SystemColors.Control;
			optMode2.Cursor = Cursors.Default;
			optMode2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optMode2.ForeColor = SystemColors.ControlText;
			optMode2.Location = new Point(8, 92);
			optMode2.Name = "optMode2";
			optMode2.RightToLeft = RightToLeft.No;
			optMode2.Size = new Size(129, 17);
			optMode2.TabIndex = 44;
			optMode2.TabStop = true;
			optMode2.Text = "Mode 2 (Frequency)";
			ToolTip1.SetToolTip(optMode2, "Indicates the freq with conv systems and TGID number for trunked");
			optMode2.UseVisualStyleBackColor = false;
			// 
			// OptMode3
			// 
			OptMode3.BackColor = SystemColors.Control;
			OptMode3.Cursor = Cursors.Default;
			OptMode3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			OptMode3.ForeColor = SystemColors.ControlText;
			OptMode3.Location = new Point(8, 109);
			OptMode3.Name = "OptMode3";
			OptMode3.RightToLeft = RightToLeft.No;
			OptMode3.Size = new Size(191, 17);
			OptMode3.TabIndex = 376;
			OptMode3.TabStop = true;
			OptMode3.Text = "Mode 3 (XT Trunking Indicator)";
			ToolTip1.SetToolTip(OptMode3, " On XT scanners only, the scanner displays the TGID name on the second line and t" + "runking activity indicators under the second line.");
			OptMode3.UseVisualStyleBackColor = false;
			// 
			// _optPriMode_1
			// 
			_optPriMode_1.BackColor = SystemColors.Control;
			_optPriMode_1.Cursor = Cursors.Default;
			_optPriMode_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optPriMode_1.ForeColor = SystemColors.ControlText;
			_optPriMode_1.Location = new Point(7, 113);
			_optPriMode_1.Name = "_optPriMode_1";
			_optPriMode_1.RightToLeft = RightToLeft.No;
			_optPriMode_1.Size = new Size(86, 17);
			_optPriMode_1.TabIndex = 52;
			_optPriMode_1.TabStop = true;
			_optPriMode_1.Text = "Priority ON";
			ToolTip1.SetToolTip(_optPriMode_1, "You can set the scanner so it scans only the priority channels.");
			_optPriMode_1.UseVisualStyleBackColor = false;
			// 
			// _optPriMode_2
			// 
			_optPriMode_2.BackColor = SystemColors.Control;
			_optPriMode_2.Cursor = Cursors.Default;
			_optPriMode_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optPriMode_2.ForeColor = SystemColors.ControlText;
			_optPriMode_2.Location = new Point(7, 129);
			_optPriMode_2.Name = "_optPriMode_2";
			_optPriMode_2.RightToLeft = RightToLeft.No;
			_optPriMode_2.Size = new Size(86, 17);
			_optPriMode_2.TabIndex = 53;
			_optPriMode_2.TabStop = true;
			_optPriMode_2.Text = "Priority ON+";
			ToolTip1.SetToolTip(_optPriMode_2, "This works in Scan Mode or Scan Hold Mode when the setting of Priority Scan is Pl" + "us On. In this condition, the \"PRI\" icon blinks and the scanner scans only Prior" + "ity Channels.");

			_optPriMode_2.UseVisualStyleBackColor = false;
			// 
			// chkBatSave
			// 
			chkBatSave.AutoSize = true;
			chkBatSave.BackColor = SystemColors.Control;
			chkBatSave.Cursor = Cursors.Default;
			chkBatSave.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkBatSave.ForeColor = SystemColors.ControlText;
			chkBatSave.Location = new Point(5, 151);
			chkBatSave.Name = "chkBatSave";
			chkBatSave.RightToLeft = RightToLeft.No;
			chkBatSave.Size = new Size(170, 18);
			chkBatSave.TabIndex = 375;
			chkBatSave.Text = "Battery Sa&ve (Handheld Only)";
			ToolTip1.SetToolTip(chkBatSave, "This feature turns off RF power for 1 second and turns on it 300 ms to extend the" + " battery life. It works in scan hold mode of a conventional system or any search" + " hold mode.");

			chkBatSave.UseVisualStyleBackColor = false;
			// 
			// Command1
			// 
			Command1.BackColor = SystemColors.Control;
			Command1.Cursor = Cursors.Default;
			Command1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Command1.ForeColor = SystemColors.ControlText;
			Command1.Location = new Point(628, 408);
			Command1.Name = "Command1";
			Command1.RightToLeft = RightToLeft.No;
			Command1.Size = new Size(97, 25);
			Command1.TabIndex = 111;
			Command1.Text = "C&ancel";
			Command1.UseVisualStyleBackColor = true;
			// 
			// cmdApply
			// 
			cmdApply.BackColor = SystemColors.Control;
			cmdApply.Cursor = Cursors.Default;
			cmdApply.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdApply.ForeColor = SystemColors.ControlText;
			cmdApply.Location = new Point(525, 408);
			cmdApply.Name = "cmdApply";
			cmdApply.RightToLeft = RightToLeft.No;
			cmdApply.Size = new Size(97, 25);
			cmdApply.TabIndex = 112;
			cmdApply.Text = "&OK";
			cmdApply.UseVisualStyleBackColor = true;
			// 
			// _optDispMode_TabPage9
			// 
			_optDispMode_TabPage9.Controls.Add(_Frame22_1);
			_optDispMode_TabPage9.Controls.Add(_Frame22_0);
			_optDispMode_TabPage9.Controls.Add(Frame16);
			_optDispMode_TabPage9.Location = new Point(4, 22);
			_optDispMode_TabPage9.Name = "_optDispMode_TabPage9";
			_optDispMode_TabPage9.Size = new Size(723, 367);
			_optDispMode_TabPage9.TabIndex = 9;
			_optDispMode_TabPage9.Text = "Advanced";
			// 
			// _Frame22_1
			// 
			_Frame22_1.BackColor = SystemColors.Control;
			_Frame22_1.Controls.Add(cmbP25Wait);
			_Frame22_1.Controls.Add(_Label1_5);
			_Frame22_1.Controls.Add(_Label1_9);
			_Frame22_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Frame22_1.ForeColor = SystemColors.ControlText;
			_Frame22_1.Location = new Point(8, 213);
			_Frame22_1.Name = "_Frame22_1";
			_Frame22_1.RightToLeft = RightToLeft.No;
			_Frame22_1.Size = new Size(619, 145);
			_Frame22_1.TabIndex = 392;
			_Frame22_1.TabStop = false;
			_Frame22_1.Text = "P25 Wait Time";
			// 
			// cmbP25Wait
			// 
			cmbP25Wait.BackColor = SystemColors.Window;
			cmbP25Wait.Cursor = Cursors.Default;
			cmbP25Wait.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbP25Wait.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbP25Wait.ForeColor = SystemColors.WindowText;
			cmbP25Wait.Location = new Point(78, 108);
			cmbP25Wait.Name = "cmbP25Wait";
			cmbP25Wait.RightToLeft = RightToLeft.No;
			cmbP25Wait.Size = new Size(64, 22);
			cmbP25Wait.TabIndex = 395;
			// 
			// _Label1_5
			// 
			_Label1_5.AutoSize = true;
			_Label1_5.BackColor = SystemColors.Control;
			_Label1_5.Cursor = Cursors.Default;
			_Label1_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_5.ForeColor = SystemColors.ControlText;
			_Label1_5.Location = new Point(21, 113);
			_Label1_5.Name = "_Label1_5";
			_Label1_5.RightToLeft = RightToLeft.No;
			_Label1_5.Size = new Size(54, 14);
			_Label1_5.TabIndex = 394;
			_Label1_5.Text = "Time (ms)";
			// 
			// _Label1_9
			// 
			_Label1_9.BackColor = SystemColors.Control;
			_Label1_9.Cursor = Cursors.Default;
			_Label1_9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_9.ForeColor = SystemColors.ControlText;
			_Label1_9.Location = new Point(6, 21);
			_Label1_9.Name = "_Label1_9";
			_Label1_9.RightToLeft = RightToLeft.No;
			_Label1_9.Size = new Size(594, 89);
			_Label1_9.TabIndex = 393;
			_Label1_9.Text = resources.GetString("_Label1_9.Text");
			// 
			// _Frame22_0
			// 
			_Frame22_0.BackColor = SystemColors.Control;
			_Frame22_0.Controls.Add(chkDigitalAGC);
			_Frame22_0.Controls.Add(chkAnalogAGC);
			_Frame22_0.Controls.Add(_cmbAGC_5);
			_Frame22_0.Controls.Add(_cmbAGC_4);
			_Frame22_0.Controls.Add(_cmbAGC_3);
			_Frame22_0.Controls.Add(_cmbAGC_2);
			_Frame22_0.Controls.Add(_cmbAGC_1);
			_Frame22_0.Controls.Add(_cmbAGC_0);
			_Frame22_0.Controls.Add(_Label1_4);
			_Frame22_0.Controls.Add(_Label1_3);
			_Frame22_0.Controls.Add(_Label1_2);
			_Frame22_0.Controls.Add(_Label1_1);
			_Frame22_0.Controls.Add(_Label1_0);
			_Frame22_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Frame22_0.ForeColor = SystemColors.ControlText;
			_Frame22_0.Location = new Point(233, 11);
			_Frame22_0.Name = "_Frame22_0";
			_Frame22_0.RightToLeft = RightToLeft.No;
			_Frame22_0.Size = new Size(397, 193);
			_Frame22_0.TabIndex = 380;
			_Frame22_0.TabStop = false;
			_Frame22_0.Text = "AGC Control";
			// 
			// _cmbAGC_5
			// 
			_cmbAGC_5.BackColor = SystemColors.Window;
			_cmbAGC_5.Cursor = Cursors.Default;
			_cmbAGC_5.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbAGC_5.Enabled = false;
			_cmbAGC_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbAGC_5.ForeColor = SystemColors.WindowText;
			_cmbAGC_5.Location = new Point(186, 129);
			_cmbAGC_5.Name = "_cmbAGC_5";
			_cmbAGC_5.RightToLeft = RightToLeft.No;
			_cmbAGC_5.Size = new Size(52, 22);
			_cmbAGC_5.TabIndex = 391;
			// 
			// _cmbAGC_4
			// 
			_cmbAGC_4.BackColor = SystemColors.Window;
			_cmbAGC_4.Cursor = Cursors.Default;
			_cmbAGC_4.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbAGC_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbAGC_4.ForeColor = SystemColors.WindowText;
			_cmbAGC_4.Location = new Point(186, 102);
			_cmbAGC_4.Name = "_cmbAGC_4";
			_cmbAGC_4.RightToLeft = RightToLeft.No;
			_cmbAGC_4.Size = new Size(52, 22);
			_cmbAGC_4.TabIndex = 390;
			// 
			// _cmbAGC_3
			// 
			_cmbAGC_3.BackColor = SystemColors.Window;
			_cmbAGC_3.Cursor = Cursors.Default;
			_cmbAGC_3.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbAGC_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbAGC_3.ForeColor = SystemColors.WindowText;
			_cmbAGC_3.Location = new Point(186, 75);
			_cmbAGC_3.Name = "_cmbAGC_3";
			_cmbAGC_3.RightToLeft = RightToLeft.No;
			_cmbAGC_3.Size = new Size(52, 22);
			_cmbAGC_3.TabIndex = 389;
			// 
			// _cmbAGC_2
			// 
			_cmbAGC_2.BackColor = SystemColors.Window;
			_cmbAGC_2.Cursor = Cursors.Default;
			_cmbAGC_2.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbAGC_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbAGC_2.ForeColor = SystemColors.WindowText;
			_cmbAGC_2.Location = new Point(123, 129);
			_cmbAGC_2.Name = "_cmbAGC_2";
			_cmbAGC_2.RightToLeft = RightToLeft.No;
			_cmbAGC_2.Size = new Size(52, 22);
			_cmbAGC_2.TabIndex = 388;
			// 
			// _cmbAGC_1
			// 
			_cmbAGC_1.BackColor = SystemColors.Window;
			_cmbAGC_1.Cursor = Cursors.Default;
			_cmbAGC_1.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbAGC_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbAGC_1.ForeColor = SystemColors.WindowText;
			_cmbAGC_1.Location = new Point(123, 102);
			_cmbAGC_1.Name = "_cmbAGC_1";
			_cmbAGC_1.RightToLeft = RightToLeft.No;
			_cmbAGC_1.Size = new Size(52, 22);
			_cmbAGC_1.TabIndex = 387;
			// 
			// _cmbAGC_0
			// 
			_cmbAGC_0.BackColor = SystemColors.Window;
			_cmbAGC_0.Cursor = Cursors.Default;
			_cmbAGC_0.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbAGC_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbAGC_0.ForeColor = SystemColors.WindowText;
			_cmbAGC_0.Location = new Point(123, 75);
			_cmbAGC_0.Name = "_cmbAGC_0";
			_cmbAGC_0.RightToLeft = RightToLeft.No;
			_cmbAGC_0.Size = new Size(52, 22);
			_cmbAGC_0.TabIndex = 386;
			// 
			// _Label1_4
			// 
			_Label1_4.AutoSize = true;
			_Label1_4.BackColor = SystemColors.Control;
			_Label1_4.Cursor = Cursors.Default;
			_Label1_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_4.ForeColor = SystemColors.ControlText;
			_Label1_4.Location = new Point(33, 132);
			_Label1_4.Name = "_Label1_4";
			_Label1_4.RightToLeft = RightToLeft.No;
			_Label1_4.Size = new Size(82, 14);
			_Label1_4.TabIndex = 385;
			_Label1_4.Text = "Dynamic Range";
			// 
			// _Label1_3
			// 
			_Label1_3.AutoSize = true;
			_Label1_3.BackColor = SystemColors.Control;
			_Label1_3.Cursor = Cursors.Default;
			_Label1_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_3.ForeColor = SystemColors.ControlText;
			_Label1_3.Location = new Point(33, 102);
			_Label1_3.Name = "_Label1_3";
			_Label1_3.RightToLeft = RightToLeft.No;
			_Label1_3.Size = new Size(83, 14);
			_Label1_3.TabIndex = 384;
			_Label1_3.Text = "Reference Gain";
			// 
			// _Label1_2
			// 
			_Label1_2.AutoSize = true;
			_Label1_2.BackColor = SystemColors.Control;
			_Label1_2.Cursor = Cursors.Default;
			_Label1_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_2.ForeColor = SystemColors.ControlText;
			_Label1_2.Location = new Point(33, 72);
			_Label1_2.Name = "_Label1_2";
			_Label1_2.RightToLeft = RightToLeft.No;
			_Label1_2.Size = new Size(81, 14);
			_Label1_2.TabIndex = 383;
			_Label1_2.Text = "Response Time";
			// 
			// _Label1_1
			// 
			_Label1_1.AutoSize = true;
			_Label1_1.BackColor = SystemColors.Control;
			_Label1_1.Cursor = Cursors.Default;
			_Label1_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_1.ForeColor = SystemColors.ControlText;
			_Label1_1.Location = new Point(129, 57);
			_Label1_1.Name = "_Label1_1";
			_Label1_1.RightToLeft = RightToLeft.No;
			_Label1_1.Size = new Size(99, 14);
			_Label1_1.TabIndex = 382;
			_Label1_1.Text = "Analog          Digital";
			// 
			// _Label1_0
			// 
			_Label1_0.BackColor = SystemColors.Control;
			_Label1_0.Cursor = Cursors.Default;
			_Label1_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label1_0.ForeColor = SystemColors.ControlText;
			_Label1_0.Location = new Point(9, 21);
			_Label1_0.Name = "_Label1_0";
			_Label1_0.RightToLeft = RightToLeft.No;
			_Label1_0.Size = new Size(384, 31);
			_Label1_0.TabIndex = 381;
			_Label1_0.Text = "Applies to 396(X)T && 996 with rev 3.0 firmware only. Customizing these settings " + "allows more precise control of volume gain. If unsure, leave default.";
			// 
			// Frame16
			// 
			Frame16.BackColor = SystemColors.Control;
			Frame16.Controls.Add(Frame17);
			Frame16.Controls.Add(chkGPSKM);
			Frame16.Controls.Add(chkGPSTimeFormat);
			Frame16.Controls.Add(chkGPSDMS);
			Frame16.Controls.Add(cmbGPSTimeZone);
			Frame16.Controls.Add(Label39);
			Frame16.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame16.ForeColor = SystemColors.ControlText;
			Frame16.Location = new Point(7, 6);
			Frame16.Name = "Frame16";
			Frame16.RightToLeft = RightToLeft.No;
			Frame16.Size = new Size(217, 199);
			Frame16.TabIndex = 348;
			Frame16.TabStop = false;
			Frame16.Text = "GPS Settings";
			// 
			// Frame17
			// 
			Frame17.BackColor = SystemColors.Control;
			Frame17.Controls.Add(_optGPSDispMode_0);
			Frame17.Controls.Add(_optGPSDispMode_1);
			Frame17.Controls.Add(_optGPSDispMode_2);
			Frame17.Controls.Add(_optGPSDispMode_3);
			Frame17.Controls.Add(_optGPSDispMode_4);
			Frame17.Controls.Add(Label38);
			Frame17.Cursor = Cursors.Default;
			Frame17.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame17.ForeColor = SystemColors.ControlText;
			Frame17.Location = new Point(8, 16);
			Frame17.Name = "Frame17";
			Frame17.RightToLeft = RightToLeft.No;
			Frame17.Size = new Size(201, 71);
			Frame17.TabIndex = 353;
			Frame17.Text = "Display Mode";
			// 
			// _optGPSDispMode_0
			// 
			_optGPSDispMode_0.AutoSize = true;
			_optGPSDispMode_0.BackColor = SystemColors.Control;
			_optGPSDispMode_0.Cursor = Cursors.Default;
			_optGPSDispMode_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optGPSDispMode_0.ForeColor = SystemColors.ControlText;
			_optGPSDispMode_0.Location = new Point(8, 24);
			_optGPSDispMode_0.Name = "_optGPSDispMode_0";
			_optGPSDispMode_0.RightToLeft = RightToLeft.No;
			_optGPSDispMode_0.Size = new Size(44, 18);
			_optGPSDispMode_0.TabIndex = 358;
			_optGPSDispMode_0.TabStop = true;
			_optGPSDispMode_0.Text = "ETA";
			_optGPSDispMode_0.UseVisualStyleBackColor = false;
			// 
			// _optGPSDispMode_1
			// 
			_optGPSDispMode_1.AutoSize = true;
			_optGPSDispMode_1.BackColor = SystemColors.Control;
			_optGPSDispMode_1.Cursor = Cursors.Default;
			_optGPSDispMode_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optGPSDispMode_1.ForeColor = SystemColors.ControlText;
			_optGPSDispMode_1.Location = new Point(8, 40);
			_optGPSDispMode_1.Name = "_optGPSDispMode_1";
			_optGPSDispMode_1.RightToLeft = RightToLeft.No;
			_optGPSDispMode_1.Size = new Size(51, 18);
			_optGPSDispMode_1.TabIndex = 357;
			_optGPSDispMode_1.TabStop = true;
			_optGPSDispMode_1.Text = "Clock";
			_optGPSDispMode_1.UseVisualStyleBackColor = false;
			// 
			// _optGPSDispMode_2
			// 
			_optGPSDispMode_2.AutoSize = true;
			_optGPSDispMode_2.BackColor = SystemColors.Control;
			_optGPSDispMode_2.Cursor = Cursors.Default;
			_optGPSDispMode_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optGPSDispMode_2.ForeColor = SystemColors.ControlText;
			_optGPSDispMode_2.Location = new Point(64, 24);
			_optGPSDispMode_2.Name = "_optGPSDispMode_2";
			_optGPSDispMode_2.RightToLeft = RightToLeft.No;
			_optGPSDispMode_2.Size = new Size(68, 18);
			_optGPSDispMode_2.TabIndex = 356;
			_optGPSDispMode_2.TabStop = true;
			_optGPSDispMode_2.Text = "Elevation";
			_optGPSDispMode_2.UseVisualStyleBackColor = false;
			// 
			// _optGPSDispMode_3
			// 
			_optGPSDispMode_3.BackColor = SystemColors.Control;
			_optGPSDispMode_3.Cursor = Cursors.Default;
			_optGPSDispMode_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optGPSDispMode_3.ForeColor = SystemColors.ControlText;
			_optGPSDispMode_3.Location = new Point(64, 40);
			_optGPSDispMode_3.Name = "_optGPSDispMode_3";
			_optGPSDispMode_3.RightToLeft = RightToLeft.No;
			_optGPSDispMode_3.Size = new Size(57, 17);
			_optGPSDispMode_3.TabIndex = 355;
			_optGPSDispMode_3.TabStop = true;
			_optGPSDispMode_3.Text = "Speed";
			_optGPSDispMode_3.UseVisualStyleBackColor = false;
			// 
			// _optGPSDispMode_4
			// 
			_optGPSDispMode_4.AutoSize = true;
			_optGPSDispMode_4.BackColor = SystemColors.Control;
			_optGPSDispMode_4.Cursor = Cursors.Default;
			_optGPSDispMode_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optGPSDispMode_4.ForeColor = SystemColors.ControlText;
			_optGPSDispMode_4.Location = new Point(132, 24);
			_optGPSDispMode_4.Name = "_optGPSDispMode_4";
			_optGPSDispMode_4.RightToLeft = RightToLeft.No;
			_optGPSDispMode_4.Size = new Size(66, 18);
			_optGPSDispMode_4.TabIndex = 354;
			_optGPSDispMode_4.TabStop = true;
			_optGPSDispMode_4.Text = "Location";
			_optGPSDispMode_4.UseVisualStyleBackColor = false;
			// 
			// Label38
			// 
			Label38.BackColor = SystemColors.Control;
			Label38.Cursor = Cursors.Default;
			Label38.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label38.ForeColor = SystemColors.ControlText;
			Label38.Location = new Point(8, 8);
			Label38.Name = "Label38";
			Label38.RightToLeft = RightToLeft.No;
			Label38.Size = new Size(129, 17);
			Label38.TabIndex = 359;
			Label38.Text = "GPS Display Mode";
			// 
			// chkGPSKM
			// 
			chkGPSKM.BackColor = SystemColors.Control;
			chkGPSKM.Cursor = Cursors.Default;
			chkGPSKM.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkGPSKM.ForeColor = SystemColors.ControlText;
			chkGPSKM.Location = new Point(17, 93);
			chkGPSKM.Name = "chkGPSKM";
			chkGPSKM.RightToLeft = RightToLeft.No;
			chkGPSKM.Size = new Size(169, 17);
			chkGPSKM.TabIndex = 352;
			chkGPSKM.Text = "Use &metric measurements";
			chkGPSKM.UseVisualStyleBackColor = false;
			// 
			// chkGPSTimeFormat
			// 
			chkGPSTimeFormat.BackColor = SystemColors.Control;
			chkGPSTimeFormat.Cursor = Cursors.Default;
			chkGPSTimeFormat.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkGPSTimeFormat.ForeColor = SystemColors.ControlText;
			chkGPSTimeFormat.Location = new Point(17, 109);
			chkGPSTimeFormat.Name = "chkGPSTimeFormat";
			chkGPSTimeFormat.RightToLeft = RightToLeft.No;
			chkGPSTimeFormat.Size = new Size(177, 17);
			chkGPSTimeFormat.TabIndex = 351;
			chkGPSTimeFormat.Text = "&Use 24-hour time format";
			chkGPSTimeFormat.UseVisualStyleBackColor = false;
			// 
			// chkGPSDMS
			// 
			chkGPSDMS.BackColor = SystemColors.Control;
			chkGPSDMS.Cursor = Cursors.Default;
			chkGPSDMS.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkGPSDMS.ForeColor = SystemColors.ControlText;
			chkGPSDMS.Location = new Point(17, 125);
			chkGPSDMS.Name = "chkGPSDMS";
			chkGPSDMS.RightToLeft = RightToLeft.No;
			chkGPSDMS.Size = new Size(193, 17);
			chkGPSDMS.TabIndex = 350;
			chkGPSDMS.Text = "Use DMS format instead of Degree";
			chkGPSDMS.UseVisualStyleBackColor = false;
			// 
			// cmbGPSTimeZone
			// 
			cmbGPSTimeZone.BackColor = SystemColors.Window;
			cmbGPSTimeZone.Cursor = Cursors.Default;
			cmbGPSTimeZone.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbGPSTimeZone.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbGPSTimeZone.ForeColor = SystemColors.WindowText;
			cmbGPSTimeZone.Location = new Point(73, 165);
			cmbGPSTimeZone.Name = "cmbGPSTimeZone";
			cmbGPSTimeZone.RightToLeft = RightToLeft.No;
			cmbGPSTimeZone.Size = new Size(73, 22);
			cmbGPSTimeZone.TabIndex = 349;
			// 
			// Label39
			// 
			Label39.BackColor = SystemColors.Control;
			Label39.Cursor = Cursors.Default;
			Label39.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label39.ForeColor = SystemColors.ControlText;
			Label39.Location = new Point(9, 149);
			Label39.Name = "Label39";
			Label39.RightToLeft = RightToLeft.No;
			Label39.Size = new Size(193, 17);
			Label39.TabIndex = 360;
			Label39.Text = "Select your time zone relative to GMT:";
			// 
			// _optDispMode_TabPage8
			// 
			_optDispMode_TabPage8.Controls.Add(grdToneOut);
			_optDispMode_TabPage8.Location = new Point(4, 22);
			_optDispMode_TabPage8.Name = "_optDispMode_TabPage8";
			_optDispMode_TabPage8.Size = new Size(723, 367);
			_optDispMode_TabPage8.TabIndex = 8;
			_optDispMode_TabPage8.Text = "Fire Tone Out";
			// 
			// grdToneOut
			// 
			grdToneOut.AllowUserToAddRows = false;
			grdToneOut.AllowUserToDeleteRows = false;
			grdToneOut.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
			grdToneOut.BackgroundColor = SystemColors.ControlLight;
			grdToneOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdToneOut.Columns.AddRange(new DataGridViewColumn[] { txtTonName, txtTonFreq, txtTonLowLimit, txtToneHiLimit, cmbTonDelay, cmbTonMod, cmbTonAltTone, cmbTonAltToneLevel, cmbTonAlertColor, cmbAlertFlash, cmbToneAtt, cmbTonAGC, cmbTonRecOut });
			grdToneOut.Dock = DockStyle.Fill;
			grdToneOut.Location = new Point(0, 0);
			grdToneOut.Name = "grdToneOut";
			grdToneOut.RowHeadersVisible = false;
			grdToneOut.ScrollBars = ScrollBars.Horizontal;
			grdToneOut.Size = new Size(723, 367);
			grdToneOut.TabIndex = 425;
			// 
			// txtTonName
			// 
			txtTonName.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			txtTonName.HeaderText = "Name                       ";
			txtTonName.MaxInputLength = 16;
			txtTonName.Name = "txtTonName";
			txtTonName.Width = 79;
			// 
			// txtTonFreq
			// 
			txtTonFreq.HeaderText = "Frequency";
			txtTonFreq.Name = "txtTonFreq";
			txtTonFreq.Width = 84;
			// 
			// txtTonLowLimit
			// 
			txtTonLowLimit.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewCellStyle1.NullValue = null;
			txtTonLowLimit.DefaultCellStyle = DataGridViewCellStyle1;
			txtTonLowLimit.HeaderText = "Tone A";
			txtTonLowLimit.MaxInputLength = 9;
			txtTonLowLimit.Name = "txtTonLowLimit";
			txtTonLowLimit.SortMode = DataGridViewColumnSortMode.NotSortable;
			txtTonLowLimit.Width = 42;
			// 
			// txtToneHiLimit
			// 
			txtToneHiLimit.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			txtToneHiLimit.HeaderText = "Tone B";
			txtToneHiLimit.MaxInputLength = 9;
			txtToneHiLimit.Name = "txtToneHiLimit";
			txtToneHiLimit.SortMode = DataGridViewColumnSortMode.NotSortable;
			txtToneHiLimit.Width = 42;
			// 
			// cmbTonDelay
			// 
			cmbTonDelay.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			cmbTonDelay.HeaderText = "Delay";
			cmbTonDelay.Name = "cmbTonDelay";
			cmbTonDelay.ToolTipText = "Non XT selects 0-5 Only";
			cmbTonDelay.Width = 40;
			// 
			// cmbTonMod
			// 
			cmbTonMod.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			cmbTonMod.HeaderText = "Mod";
			cmbTonMod.Name = "cmbTonMod";
			cmbTonMod.Width = 33;
			// 
			// cmbTonAltTone
			// 
			cmbTonAltTone.HeaderText = "Alert Tone";
			cmbTonAltTone.Name = "cmbTonAltTone";
			cmbTonAltTone.Width = 56;
			// 
			// cmbTonAltToneLevel
			// 
			cmbTonAltToneLevel.HeaderText = "Alert Tone Lvl";
			cmbTonAltToneLevel.Name = "cmbTonAltToneLevel";
			cmbTonAltToneLevel.Width = 59;
			// 
			// cmbTonAlertColor
			// 
			cmbTonAlertColor.HeaderText = "Alert Color";
			cmbTonAlertColor.Name = "cmbTonAlertColor";
			cmbTonAlertColor.Width = 58;
			// 
			// cmbAlertFlash
			// 
			cmbAlertFlash.HeaderText = "Alert Flash";
			cmbAlertFlash.Name = "cmbAlertFlash";
			cmbAlertFlash.Width = 59;
			// 
			// cmbToneAtt
			// 
			cmbToneAtt.HeaderText = "Att";
			cmbToneAtt.Name = "cmbToneAtt";
			cmbToneAtt.Width = 27;
			// 
			// cmbTonAGC
			// 
			cmbTonAGC.HeaderText = "Analog AGC";
			cmbTonAGC.Name = "cmbTonAGC";
			cmbTonAGC.ToolTipText = "396XT Only";
			cmbTonAGC.Width = 65;
			// 
			// cmbTonRecOut
			// 
			cmbTonRecOut.HeaderText = "Rec Out";
			cmbTonRecOut.Name = "cmbTonRecOut";
			cmbTonRecOut.Width = 32;
			// 
			// _optDispMode_TabPage7
			// 
			_optDispMode_TabPage7.Controls.Add(Frame15);
			_optDispMode_TabPage7.Location = new Point(4, 22);
			_optDispMode_TabPage7.Name = "_optDispMode_TabPage7";
			_optDispMode_TabPage7.Size = new Size(723, 367);
			_optDispMode_TabPage7.TabIndex = 7;
			_optDispMode_TabPage7.Text = "WX Alert";
			// 
			// Frame15
			// 
			Frame15.BackColor = SystemColors.Control;
			Frame15.Controls.Add(Frame20);
			Frame15.Controls.Add(cmdResetWX);
			Frame15.Controls.Add(_txtWX_44);
			Frame15.Controls.Add(_txtWX_43);
			Frame15.Controls.Add(_txtWX_42);
			Frame15.Controls.Add(_txtWX_41);
			Frame15.Controls.Add(_txtWX_40);
			Frame15.Controls.Add(_txtWX_39);
			Frame15.Controls.Add(_txtWX_38);
			Frame15.Controls.Add(_txtWX_37);
			Frame15.Controls.Add(_txtWX_36);
			Frame15.Controls.Add(_txtWX_35);
			Frame15.Controls.Add(_txtWX_34);
			Frame15.Controls.Add(_txtWX_33);
			Frame15.Controls.Add(_txtWX_32);
			Frame15.Controls.Add(_txtWX_31);
			Frame15.Controls.Add(_txtWX_30);
			Frame15.Controls.Add(_txtWX_29);
			Frame15.Controls.Add(_txtWX_28);
			Frame15.Controls.Add(_txtWX_27);
			Frame15.Controls.Add(_txtWX_26);
			Frame15.Controls.Add(_txtWX_25);
			Frame15.Controls.Add(_txtWX_24);
			Frame15.Controls.Add(_txtWX_23);
			Frame15.Controls.Add(_txtWX_22);
			Frame15.Controls.Add(_txtWX_21);
			Frame15.Controls.Add(_txtWX_20);
			Frame15.Controls.Add(_txtWX_19);
			Frame15.Controls.Add(_txtWX_18);
			Frame15.Controls.Add(_txtWX_17);
			Frame15.Controls.Add(_txtWX_16);
			Frame15.Controls.Add(_txtWX_15);
			Frame15.Controls.Add(_txtWX_14);
			Frame15.Controls.Add(_txtWX_13);
			Frame15.Controls.Add(_txtWX_12);
			Frame15.Controls.Add(_txtWX_11);
			Frame15.Controls.Add(_txtWX_10);
			Frame15.Controls.Add(_txtWX_9);
			Frame15.Controls.Add(_txtWX_8);
			Frame15.Controls.Add(_txtWX_7);
			Frame15.Controls.Add(_txtWX_6);
			Frame15.Controls.Add(_txtWX_5);
			Frame15.Controls.Add(_txtWX_4);
			Frame15.Controls.Add(_txtWX_3);
			Frame15.Controls.Add(_txtWX_2);
			Frame15.Controls.Add(_txtWX_1);
			Frame15.Controls.Add(_txtWX_0);
			Frame15.Controls.Add(cmbWXDelay);
			Frame15.Controls.Add(_chkWX_2);
			Frame15.Controls.Add(_chkWX_1);
			Frame15.Controls.Add(_chkWX_0);
			Frame15.Controls.Add(_Label47_4);
			Frame15.Controls.Add(_Label47_3);
			Frame15.Controls.Add(_Label47_2);
			Frame15.Controls.Add(_Label47_1);
			Frame15.Controls.Add(_Label47_0);
			Frame15.Controls.Add(Label43);
			Frame15.Controls.Add(Delay);
			Frame15.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame15.ForeColor = SystemColors.ControlText;
			Frame15.Location = new Point(5, 6);
			Frame15.Name = "Frame15";
			Frame15.RightToLeft = RightToLeft.No;
			Frame15.Size = new Size(681, 329);
			Frame15.TabIndex = 189;
			Frame15.TabStop = false;
			Frame15.Text = "Specific Area Message Encoding";
			// 
			// Frame20
			// 
			Frame20.BackColor = SystemColors.Control;
			Frame20.Controls.Add(cmdUSCodes);
			Frame20.Controls.Add(cmdCanuckKodes);
			Frame20.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame20.ForeColor = SystemColors.ControlText;
			Frame20.Location = new Point(24, 248);
			Frame20.Name = "Frame20";
			Frame20.RightToLeft = RightToLeft.No;
			Frame20.Size = new Size(273, 73);
			Frame20.TabIndex = 340;
			Frame20.TabStop = false;
			Frame20.Text = "Internet Lookup";
			// 
			// cmdUSCodes
			// 
			cmdUSCodes.BackColor = SystemColors.Control;
			cmdUSCodes.Cursor = Cursors.Default;
			cmdUSCodes.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdUSCodes.ForeColor = SystemColors.ControlText;
			cmdUSCodes.Location = new Point(136, 24);
			cmdUSCodes.Name = "cmdUSCodes";
			cmdUSCodes.RightToLeft = RightToLeft.No;
			cmdUSCodes.Size = new Size(121, 25);
			cmdUSCodes.TabIndex = 342;
			cmdUSCodes.Text = "&U.S Codes...";
			cmdUSCodes.UseVisualStyleBackColor = true;
			// 
			// cmdCanuckKodes
			// 
			cmdCanuckKodes.BackColor = SystemColors.Control;
			cmdCanuckKodes.Cursor = Cursors.Default;
			cmdCanuckKodes.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCanuckKodes.ForeColor = SystemColors.ControlText;
			cmdCanuckKodes.Location = new Point(8, 24);
			cmdCanuckKodes.Name = "cmdCanuckKodes";
			cmdCanuckKodes.RightToLeft = RightToLeft.No;
			cmdCanuckKodes.Size = new Size(121, 25);
			cmdCanuckKodes.TabIndex = 341;
			cmdCanuckKodes.Text = "&Canadian Codes...";
			cmdCanuckKodes.UseVisualStyleBackColor = true;
			// 
			// cmdResetWX
			// 
			cmdResetWX.BackColor = SystemColors.Control;
			cmdResetWX.Cursor = Cursors.Default;
			cmdResetWX.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdResetWX.ForeColor = SystemColors.ControlText;
			cmdResetWX.Location = new Point(568, 288);
			cmdResetWX.Name = "cmdResetWX";
			cmdResetWX.RightToLeft = RightToLeft.No;
			cmdResetWX.Size = new Size(97, 25);
			cmdResetWX.TabIndex = 241;
			cmdResetWX.Text = "Reset To Default";
			cmdResetWX.UseVisualStyleBackColor = true;
			cmdResetWX.Visible = false;
			// 
			// _txtWX_44
			// 
			_txtWX_44.AcceptsReturn = true;
			_txtWX_44.BackColor = SystemColors.Window;
			_txtWX_44.Cursor = Cursors.IBeam;
			_txtWX_44.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_44.ForeColor = SystemColors.WindowText;
			_txtWX_44.Location = new Point(552, 216);
			_txtWX_44.MaxLength = 6;
			_txtWX_44.Name = "_txtWX_44";
			_txtWX_44.RightToLeft = RightToLeft.No;
			_txtWX_44.Size = new Size(57, 20);
			_txtWX_44.TabIndex = 239;
			_txtWX_44.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_43
			// 
			_txtWX_43.AcceptsReturn = true;
			_txtWX_43.BackColor = SystemColors.Window;
			_txtWX_43.Cursor = Cursors.IBeam;
			_txtWX_43.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_43.ForeColor = SystemColors.WindowText;
			_txtWX_43.Location = new Point(496, 216);
			_txtWX_43.MaxLength = 6;
			_txtWX_43.Name = "_txtWX_43";
			_txtWX_43.RightToLeft = RightToLeft.No;
			_txtWX_43.Size = new Size(57, 20);
			_txtWX_43.TabIndex = 238;
			_txtWX_43.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_42
			// 
			_txtWX_42.AcceptsReturn = true;
			_txtWX_42.BackColor = SystemColors.Window;
			_txtWX_42.Cursor = Cursors.IBeam;
			_txtWX_42.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_42.ForeColor = SystemColors.WindowText;
			_txtWX_42.Location = new Point(440, 216);
			_txtWX_42.MaxLength = 6;
			_txtWX_42.Name = "_txtWX_42";
			_txtWX_42.RightToLeft = RightToLeft.No;
			_txtWX_42.Size = new Size(57, 20);
			_txtWX_42.TabIndex = 237;
			_txtWX_42.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_41
			// 
			_txtWX_41.AcceptsReturn = true;
			_txtWX_41.BackColor = SystemColors.Window;
			_txtWX_41.Cursor = Cursors.IBeam;
			_txtWX_41.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_41.ForeColor = SystemColors.WindowText;
			_txtWX_41.Location = new Point(384, 216);
			_txtWX_41.MaxLength = 6;
			_txtWX_41.Name = "_txtWX_41";
			_txtWX_41.RightToLeft = RightToLeft.No;
			_txtWX_41.Size = new Size(57, 20);
			_txtWX_41.TabIndex = 236;
			_txtWX_41.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_40
			// 
			_txtWX_40.AcceptsReturn = true;
			_txtWX_40.BackColor = SystemColors.Window;
			_txtWX_40.Cursor = Cursors.IBeam;
			_txtWX_40.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_40.ForeColor = SystemColors.WindowText;
			_txtWX_40.Location = new Point(328, 216);
			_txtWX_40.MaxLength = 6;
			_txtWX_40.Name = "_txtWX_40";
			_txtWX_40.RightToLeft = RightToLeft.No;
			_txtWX_40.Size = new Size(57, 20);
			_txtWX_40.TabIndex = 235;
			_txtWX_40.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_39
			// 
			_txtWX_39.AcceptsReturn = true;
			_txtWX_39.BackColor = SystemColors.Window;
			_txtWX_39.Cursor = Cursors.IBeam;
			_txtWX_39.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_39.ForeColor = SystemColors.WindowText;
			_txtWX_39.Location = new Point(272, 216);
			_txtWX_39.MaxLength = 6;
			_txtWX_39.Name = "_txtWX_39";
			_txtWX_39.RightToLeft = RightToLeft.No;
			_txtWX_39.Size = new Size(57, 20);
			_txtWX_39.TabIndex = 234;
			_txtWX_39.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_38
			// 
			_txtWX_38.AcceptsReturn = true;
			_txtWX_38.BackColor = SystemColors.Window;
			_txtWX_38.Cursor = Cursors.IBeam;
			_txtWX_38.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_38.ForeColor = SystemColors.WindowText;
			_txtWX_38.Location = new Point(216, 216);
			_txtWX_38.MaxLength = 6;
			_txtWX_38.Name = "_txtWX_38";
			_txtWX_38.RightToLeft = RightToLeft.No;
			_txtWX_38.Size = new Size(57, 20);
			_txtWX_38.TabIndex = 233;
			_txtWX_38.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_37
			// 
			_txtWX_37.AcceptsReturn = true;
			_txtWX_37.BackColor = SystemColors.Window;
			_txtWX_37.Cursor = Cursors.IBeam;
			_txtWX_37.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_37.ForeColor = SystemColors.WindowText;
			_txtWX_37.Location = new Point(160, 216);
			_txtWX_37.MaxLength = 6;
			_txtWX_37.Name = "_txtWX_37";
			_txtWX_37.RightToLeft = RightToLeft.No;
			_txtWX_37.Size = new Size(57, 20);
			_txtWX_37.TabIndex = 232;
			_txtWX_37.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_36
			// 
			_txtWX_36.AcceptsReturn = true;
			_txtWX_36.BackColor = SystemColors.Window;
			_txtWX_36.Cursor = Cursors.IBeam;
			_txtWX_36.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_36.ForeColor = SystemColors.WindowText;
			_txtWX_36.Location = new Point(32, 216);
			_txtWX_36.MaxLength = 16;
			_txtWX_36.Name = "_txtWX_36";
			_txtWX_36.RightToLeft = RightToLeft.No;
			_txtWX_36.Size = new Size(121, 20);
			_txtWX_36.TabIndex = 231;
			// 
			// _txtWX_35
			// 
			_txtWX_35.AcceptsReturn = true;
			_txtWX_35.BackColor = SystemColors.Window;
			_txtWX_35.Cursor = Cursors.IBeam;
			_txtWX_35.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_35.ForeColor = SystemColors.WindowText;
			_txtWX_35.Location = new Point(552, 192);
			_txtWX_35.MaxLength = 6;
			_txtWX_35.Name = "_txtWX_35";
			_txtWX_35.RightToLeft = RightToLeft.No;
			_txtWX_35.Size = new Size(57, 20);
			_txtWX_35.TabIndex = 230;
			_txtWX_35.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_34
			// 
			_txtWX_34.AcceptsReturn = true;
			_txtWX_34.BackColor = SystemColors.Window;
			_txtWX_34.Cursor = Cursors.IBeam;
			_txtWX_34.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_34.ForeColor = SystemColors.WindowText;
			_txtWX_34.Location = new Point(496, 192);
			_txtWX_34.MaxLength = 6;
			_txtWX_34.Name = "_txtWX_34";
			_txtWX_34.RightToLeft = RightToLeft.No;
			_txtWX_34.Size = new Size(57, 20);
			_txtWX_34.TabIndex = 229;
			_txtWX_34.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_33
			// 
			_txtWX_33.AcceptsReturn = true;
			_txtWX_33.BackColor = SystemColors.Window;
			_txtWX_33.Cursor = Cursors.IBeam;
			_txtWX_33.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_33.ForeColor = SystemColors.WindowText;
			_txtWX_33.Location = new Point(440, 192);
			_txtWX_33.MaxLength = 6;
			_txtWX_33.Name = "_txtWX_33";
			_txtWX_33.RightToLeft = RightToLeft.No;
			_txtWX_33.Size = new Size(57, 20);
			_txtWX_33.TabIndex = 228;
			_txtWX_33.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_32
			// 
			_txtWX_32.AcceptsReturn = true;
			_txtWX_32.BackColor = SystemColors.Window;
			_txtWX_32.Cursor = Cursors.IBeam;
			_txtWX_32.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_32.ForeColor = SystemColors.WindowText;
			_txtWX_32.Location = new Point(384, 192);
			_txtWX_32.MaxLength = 6;
			_txtWX_32.Name = "_txtWX_32";
			_txtWX_32.RightToLeft = RightToLeft.No;
			_txtWX_32.Size = new Size(57, 20);
			_txtWX_32.TabIndex = 227;
			_txtWX_32.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_31
			// 
			_txtWX_31.AcceptsReturn = true;
			_txtWX_31.BackColor = SystemColors.Window;
			_txtWX_31.Cursor = Cursors.IBeam;
			_txtWX_31.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_31.ForeColor = SystemColors.WindowText;
			_txtWX_31.Location = new Point(328, 192);
			_txtWX_31.MaxLength = 6;
			_txtWX_31.Name = "_txtWX_31";
			_txtWX_31.RightToLeft = RightToLeft.No;
			_txtWX_31.Size = new Size(57, 20);
			_txtWX_31.TabIndex = 226;
			_txtWX_31.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_30
			// 
			_txtWX_30.AcceptsReturn = true;
			_txtWX_30.BackColor = SystemColors.Window;
			_txtWX_30.Cursor = Cursors.IBeam;
			_txtWX_30.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_30.ForeColor = SystemColors.WindowText;
			_txtWX_30.Location = new Point(272, 192);
			_txtWX_30.MaxLength = 6;
			_txtWX_30.Name = "_txtWX_30";
			_txtWX_30.RightToLeft = RightToLeft.No;
			_txtWX_30.Size = new Size(57, 20);
			_txtWX_30.TabIndex = 225;
			_txtWX_30.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_29
			// 
			_txtWX_29.AcceptsReturn = true;
			_txtWX_29.BackColor = SystemColors.Window;
			_txtWX_29.Cursor = Cursors.IBeam;
			_txtWX_29.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_29.ForeColor = SystemColors.WindowText;
			_txtWX_29.Location = new Point(216, 192);
			_txtWX_29.MaxLength = 6;
			_txtWX_29.Name = "_txtWX_29";
			_txtWX_29.RightToLeft = RightToLeft.No;
			_txtWX_29.Size = new Size(57, 20);
			_txtWX_29.TabIndex = 224;
			_txtWX_29.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_28
			// 
			_txtWX_28.AcceptsReturn = true;
			_txtWX_28.BackColor = SystemColors.Window;
			_txtWX_28.Cursor = Cursors.IBeam;
			_txtWX_28.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_28.ForeColor = SystemColors.WindowText;
			_txtWX_28.Location = new Point(160, 192);
			_txtWX_28.MaxLength = 6;
			_txtWX_28.Name = "_txtWX_28";
			_txtWX_28.RightToLeft = RightToLeft.No;
			_txtWX_28.Size = new Size(57, 20);
			_txtWX_28.TabIndex = 223;
			_txtWX_28.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_27
			// 
			_txtWX_27.AcceptsReturn = true;
			_txtWX_27.BackColor = SystemColors.Window;
			_txtWX_27.Cursor = Cursors.IBeam;
			_txtWX_27.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_27.ForeColor = SystemColors.WindowText;
			_txtWX_27.Location = new Point(32, 192);
			_txtWX_27.MaxLength = 16;
			_txtWX_27.Name = "_txtWX_27";
			_txtWX_27.RightToLeft = RightToLeft.No;
			_txtWX_27.Size = new Size(121, 20);
			_txtWX_27.TabIndex = 222;
			// 
			// _txtWX_26
			// 
			_txtWX_26.AcceptsReturn = true;
			_txtWX_26.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_26.Cursor = Cursors.IBeam;
			_txtWX_26.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_26.ForeColor = SystemColors.WindowText;
			_txtWX_26.Location = new Point(552, 168);
			_txtWX_26.MaxLength = 6;
			_txtWX_26.Name = "_txtWX_26";
			_txtWX_26.RightToLeft = RightToLeft.No;
			_txtWX_26.Size = new Size(57, 20);
			_txtWX_26.TabIndex = 221;
			_txtWX_26.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_25
			// 
			_txtWX_25.AcceptsReturn = true;
			_txtWX_25.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_25.Cursor = Cursors.IBeam;
			_txtWX_25.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_25.ForeColor = SystemColors.WindowText;
			_txtWX_25.Location = new Point(496, 168);
			_txtWX_25.MaxLength = 6;
			_txtWX_25.Name = "_txtWX_25";
			_txtWX_25.RightToLeft = RightToLeft.No;
			_txtWX_25.Size = new Size(57, 20);
			_txtWX_25.TabIndex = 220;
			_txtWX_25.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_24
			// 
			_txtWX_24.AcceptsReturn = true;
			_txtWX_24.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_24.Cursor = Cursors.IBeam;
			_txtWX_24.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_24.ForeColor = SystemColors.WindowText;
			_txtWX_24.Location = new Point(440, 168);
			_txtWX_24.MaxLength = 6;
			_txtWX_24.Name = "_txtWX_24";
			_txtWX_24.RightToLeft = RightToLeft.No;
			_txtWX_24.Size = new Size(57, 20);
			_txtWX_24.TabIndex = 219;
			_txtWX_24.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_23
			// 
			_txtWX_23.AcceptsReturn = true;
			_txtWX_23.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_23.Cursor = Cursors.IBeam;
			_txtWX_23.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_23.ForeColor = SystemColors.WindowText;
			_txtWX_23.Location = new Point(384, 168);
			_txtWX_23.MaxLength = 6;
			_txtWX_23.Name = "_txtWX_23";
			_txtWX_23.RightToLeft = RightToLeft.No;
			_txtWX_23.Size = new Size(57, 20);
			_txtWX_23.TabIndex = 218;
			_txtWX_23.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_22
			// 
			_txtWX_22.AcceptsReturn = true;
			_txtWX_22.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_22.Cursor = Cursors.IBeam;
			_txtWX_22.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_22.ForeColor = SystemColors.WindowText;
			_txtWX_22.Location = new Point(328, 168);
			_txtWX_22.MaxLength = 6;
			_txtWX_22.Name = "_txtWX_22";
			_txtWX_22.RightToLeft = RightToLeft.No;
			_txtWX_22.Size = new Size(57, 20);
			_txtWX_22.TabIndex = 217;
			_txtWX_22.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_21
			// 
			_txtWX_21.AcceptsReturn = true;
			_txtWX_21.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_21.Cursor = Cursors.IBeam;
			_txtWX_21.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_21.ForeColor = SystemColors.WindowText;
			_txtWX_21.Location = new Point(272, 168);
			_txtWX_21.MaxLength = 6;
			_txtWX_21.Name = "_txtWX_21";
			_txtWX_21.RightToLeft = RightToLeft.No;
			_txtWX_21.Size = new Size(57, 20);
			_txtWX_21.TabIndex = 216;
			_txtWX_21.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_20
			// 
			_txtWX_20.AcceptsReturn = true;
			_txtWX_20.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_20.Cursor = Cursors.IBeam;
			_txtWX_20.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_20.ForeColor = SystemColors.WindowText;
			_txtWX_20.Location = new Point(216, 168);
			_txtWX_20.MaxLength = 6;
			_txtWX_20.Name = "_txtWX_20";
			_txtWX_20.RightToLeft = RightToLeft.No;
			_txtWX_20.Size = new Size(57, 20);
			_txtWX_20.TabIndex = 215;
			_txtWX_20.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_19
			// 
			_txtWX_19.AcceptsReturn = true;
			_txtWX_19.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_19.Cursor = Cursors.IBeam;
			_txtWX_19.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_19.ForeColor = SystemColors.WindowText;
			_txtWX_19.Location = new Point(160, 168);
			_txtWX_19.MaxLength = 6;
			_txtWX_19.Name = "_txtWX_19";
			_txtWX_19.RightToLeft = RightToLeft.No;
			_txtWX_19.Size = new Size(57, 20);
			_txtWX_19.TabIndex = 214;
			_txtWX_19.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_18
			// 
			_txtWX_18.AcceptsReturn = true;
			_txtWX_18.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_18.Cursor = Cursors.IBeam;
			_txtWX_18.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_18.ForeColor = SystemColors.WindowText;
			_txtWX_18.Location = new Point(32, 168);
			_txtWX_18.MaxLength = 16;
			_txtWX_18.Name = "_txtWX_18";
			_txtWX_18.RightToLeft = RightToLeft.No;
			_txtWX_18.Size = new Size(121, 20);
			_txtWX_18.TabIndex = 213;
			// 
			// _txtWX_17
			// 
			_txtWX_17.AcceptsReturn = true;
			_txtWX_17.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_17.Cursor = Cursors.IBeam;
			_txtWX_17.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_17.ForeColor = SystemColors.WindowText;
			_txtWX_17.Location = new Point(552, 144);
			_txtWX_17.MaxLength = 6;
			_txtWX_17.Name = "_txtWX_17";
			_txtWX_17.RightToLeft = RightToLeft.No;
			_txtWX_17.Size = new Size(57, 20);
			_txtWX_17.TabIndex = 212;
			_txtWX_17.Text = "Text1";
			_txtWX_17.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_16
			// 
			_txtWX_16.AcceptsReturn = true;
			_txtWX_16.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_16.Cursor = Cursors.IBeam;
			_txtWX_16.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_16.ForeColor = SystemColors.WindowText;
			_txtWX_16.Location = new Point(496, 144);
			_txtWX_16.MaxLength = 6;
			_txtWX_16.Name = "_txtWX_16";
			_txtWX_16.RightToLeft = RightToLeft.No;
			_txtWX_16.Size = new Size(57, 20);
			_txtWX_16.TabIndex = 211;
			_txtWX_16.Text = "Text1";
			_txtWX_16.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_15
			// 
			_txtWX_15.AcceptsReturn = true;
			_txtWX_15.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_15.Cursor = Cursors.IBeam;
			_txtWX_15.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_15.ForeColor = SystemColors.WindowText;
			_txtWX_15.Location = new Point(440, 144);
			_txtWX_15.MaxLength = 6;
			_txtWX_15.Name = "_txtWX_15";
			_txtWX_15.RightToLeft = RightToLeft.No;
			_txtWX_15.Size = new Size(57, 20);
			_txtWX_15.TabIndex = 210;
			_txtWX_15.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_14
			// 
			_txtWX_14.AcceptsReturn = true;
			_txtWX_14.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_14.Cursor = Cursors.IBeam;
			_txtWX_14.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_14.ForeColor = SystemColors.WindowText;
			_txtWX_14.Location = new Point(384, 144);
			_txtWX_14.MaxLength = 6;
			_txtWX_14.Name = "_txtWX_14";
			_txtWX_14.RightToLeft = RightToLeft.No;
			_txtWX_14.Size = new Size(57, 20);
			_txtWX_14.TabIndex = 209;
			_txtWX_14.Text = "Text1";
			_txtWX_14.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_13
			// 
			_txtWX_13.AcceptsReturn = true;
			_txtWX_13.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_13.Cursor = Cursors.IBeam;
			_txtWX_13.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_13.ForeColor = SystemColors.WindowText;
			_txtWX_13.Location = new Point(328, 144);
			_txtWX_13.MaxLength = 6;
			_txtWX_13.Name = "_txtWX_13";
			_txtWX_13.RightToLeft = RightToLeft.No;
			_txtWX_13.Size = new Size(57, 20);
			_txtWX_13.TabIndex = 208;
			_txtWX_13.Text = "Text1";
			_txtWX_13.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_12
			// 
			_txtWX_12.AcceptsReturn = true;
			_txtWX_12.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_12.Cursor = Cursors.IBeam;
			_txtWX_12.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_12.ForeColor = SystemColors.WindowText;
			_txtWX_12.Location = new Point(272, 144);
			_txtWX_12.MaxLength = 6;
			_txtWX_12.Name = "_txtWX_12";
			_txtWX_12.RightToLeft = RightToLeft.No;
			_txtWX_12.Size = new Size(57, 20);
			_txtWX_12.TabIndex = 207;
			_txtWX_12.Text = "Text1";
			_txtWX_12.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_11
			// 
			_txtWX_11.AcceptsReturn = true;
			_txtWX_11.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_11.Cursor = Cursors.IBeam;
			_txtWX_11.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_11.ForeColor = SystemColors.WindowText;
			_txtWX_11.Location = new Point(216, 144);
			_txtWX_11.MaxLength = 6;
			_txtWX_11.Name = "_txtWX_11";
			_txtWX_11.RightToLeft = RightToLeft.No;
			_txtWX_11.Size = new Size(57, 20);
			_txtWX_11.TabIndex = 206;
			_txtWX_11.Text = "Text1";
			_txtWX_11.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_10
			// 
			_txtWX_10.AcceptsReturn = true;
			_txtWX_10.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_10.Cursor = Cursors.IBeam;
			_txtWX_10.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_10.ForeColor = SystemColors.WindowText;
			_txtWX_10.Location = new Point(160, 144);
			_txtWX_10.MaxLength = 6;
			_txtWX_10.Name = "_txtWX_10";
			_txtWX_10.RightToLeft = RightToLeft.No;
			_txtWX_10.Size = new Size(57, 20);
			_txtWX_10.TabIndex = 205;
			_txtWX_10.Text = "Text1";
			_txtWX_10.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_9
			// 
			_txtWX_9.AcceptsReturn = true;
			_txtWX_9.BackColor = Color.FromArgb(255, 255, 192);
			_txtWX_9.Cursor = Cursors.IBeam;
			_txtWX_9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_9.ForeColor = SystemColors.WindowText;
			_txtWX_9.Location = new Point(32, 144);
			_txtWX_9.MaxLength = 16;
			_txtWX_9.Name = "_txtWX_9";
			_txtWX_9.RightToLeft = RightToLeft.No;
			_txtWX_9.Size = new Size(121, 20);
			_txtWX_9.TabIndex = 204;
			_txtWX_9.Text = "Text1";
			// 
			// _txtWX_8
			// 
			_txtWX_8.AcceptsReturn = true;
			_txtWX_8.BackColor = SystemColors.Window;
			_txtWX_8.Cursor = Cursors.IBeam;
			_txtWX_8.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_8.ForeColor = SystemColors.WindowText;
			_txtWX_8.Location = new Point(552, 120);
			_txtWX_8.MaxLength = 6;
			_txtWX_8.Name = "_txtWX_8";
			_txtWX_8.RightToLeft = RightToLeft.No;
			_txtWX_8.Size = new Size(57, 20);
			_txtWX_8.TabIndex = 203;
			_txtWX_8.Text = "Text1";
			_txtWX_8.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_7
			// 
			_txtWX_7.AcceptsReturn = true;
			_txtWX_7.BackColor = SystemColors.Window;
			_txtWX_7.Cursor = Cursors.IBeam;
			_txtWX_7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_7.ForeColor = SystemColors.WindowText;
			_txtWX_7.Location = new Point(496, 120);
			_txtWX_7.MaxLength = 6;
			_txtWX_7.Name = "_txtWX_7";
			_txtWX_7.RightToLeft = RightToLeft.No;
			_txtWX_7.Size = new Size(57, 20);
			_txtWX_7.TabIndex = 202;
			_txtWX_7.Text = "Text1";
			_txtWX_7.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_6
			// 
			_txtWX_6.AcceptsReturn = true;
			_txtWX_6.BackColor = SystemColors.Window;
			_txtWX_6.Cursor = Cursors.IBeam;
			_txtWX_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_6.ForeColor = SystemColors.WindowText;
			_txtWX_6.Location = new Point(440, 120);
			_txtWX_6.MaxLength = 6;
			_txtWX_6.Name = "_txtWX_6";
			_txtWX_6.RightToLeft = RightToLeft.No;
			_txtWX_6.Size = new Size(57, 20);
			_txtWX_6.TabIndex = 201;
			_txtWX_6.Text = "Text1";
			_txtWX_6.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_5
			// 
			_txtWX_5.AcceptsReturn = true;
			_txtWX_5.BackColor = SystemColors.Window;
			_txtWX_5.Cursor = Cursors.IBeam;
			_txtWX_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_5.ForeColor = SystemColors.WindowText;
			_txtWX_5.Location = new Point(384, 120);
			_txtWX_5.MaxLength = 6;
			_txtWX_5.Name = "_txtWX_5";
			_txtWX_5.RightToLeft = RightToLeft.No;
			_txtWX_5.Size = new Size(57, 20);
			_txtWX_5.TabIndex = 200;
			_txtWX_5.Text = "Text1";
			_txtWX_5.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_4
			// 
			_txtWX_4.AcceptsReturn = true;
			_txtWX_4.BackColor = SystemColors.Window;
			_txtWX_4.Cursor = Cursors.IBeam;
			_txtWX_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_4.ForeColor = SystemColors.WindowText;
			_txtWX_4.Location = new Point(328, 120);
			_txtWX_4.MaxLength = 6;
			_txtWX_4.Name = "_txtWX_4";
			_txtWX_4.RightToLeft = RightToLeft.No;
			_txtWX_4.Size = new Size(57, 20);
			_txtWX_4.TabIndex = 199;
			_txtWX_4.Text = "Text1";
			_txtWX_4.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_3
			// 
			_txtWX_3.AcceptsReturn = true;
			_txtWX_3.BackColor = SystemColors.Window;
			_txtWX_3.Cursor = Cursors.IBeam;
			_txtWX_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_3.ForeColor = SystemColors.WindowText;
			_txtWX_3.Location = new Point(272, 120);
			_txtWX_3.MaxLength = 6;
			_txtWX_3.Name = "_txtWX_3";
			_txtWX_3.RightToLeft = RightToLeft.No;
			_txtWX_3.Size = new Size(57, 20);
			_txtWX_3.TabIndex = 198;
			_txtWX_3.Text = "Text1";
			_txtWX_3.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_2
			// 
			_txtWX_2.AcceptsReturn = true;
			_txtWX_2.BackColor = SystemColors.Window;
			_txtWX_2.Cursor = Cursors.IBeam;
			_txtWX_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_2.ForeColor = SystemColors.WindowText;
			_txtWX_2.Location = new Point(216, 120);
			_txtWX_2.MaxLength = 6;
			_txtWX_2.Name = "_txtWX_2";
			_txtWX_2.RightToLeft = RightToLeft.No;
			_txtWX_2.Size = new Size(57, 20);
			_txtWX_2.TabIndex = 197;
			_txtWX_2.Text = "Text1";
			_txtWX_2.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_1
			// 
			_txtWX_1.AcceptsReturn = true;
			_txtWX_1.BackColor = SystemColors.Window;
			_txtWX_1.Cursor = Cursors.IBeam;
			_txtWX_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_1.ForeColor = SystemColors.WindowText;
			_txtWX_1.Location = new Point(160, 120);
			_txtWX_1.MaxLength = 6;
			_txtWX_1.Name = "_txtWX_1";
			_txtWX_1.RightToLeft = RightToLeft.No;
			_txtWX_1.Size = new Size(57, 20);
			_txtWX_1.TabIndex = 196;
			_txtWX_1.TextAlign = HorizontalAlignment.Center;
			// 
			// _txtWX_0
			// 
			_txtWX_0.AcceptsReturn = true;
			_txtWX_0.BackColor = SystemColors.Window;
			_txtWX_0.Cursor = Cursors.IBeam;
			_txtWX_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtWX_0.ForeColor = SystemColors.WindowText;
			_txtWX_0.Location = new Point(32, 120);
			_txtWX_0.MaxLength = 16;
			_txtWX_0.Name = "_txtWX_0";
			_txtWX_0.RightToLeft = RightToLeft.No;
			_txtWX_0.Size = new Size(121, 20);
			_txtWX_0.TabIndex = 195;
			// 
			// cmbWXDelay
			// 
			cmbWXDelay.BackColor = SystemColors.Window;
			cmbWXDelay.Cursor = Cursors.Default;
			cmbWXDelay.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbWXDelay.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbWXDelay.ForeColor = SystemColors.WindowText;
			cmbWXDelay.Location = new Point(224, 48);
			cmbWXDelay.Name = "cmbWXDelay";
			cmbWXDelay.RightToLeft = RightToLeft.No;
			cmbWXDelay.Size = new Size(65, 22);
			cmbWXDelay.TabIndex = 193;
			// 
			// _chkWX_2
			// 
			_chkWX_2.BackColor = SystemColors.Control;
			_chkWX_2.Cursor = Cursors.Default;
			_chkWX_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkWX_2.ForeColor = SystemColors.ControlText;
			_chkWX_2.Location = new Point(24, 64);
			_chkWX_2.Name = "_chkWX_2";
			_chkWX_2.RightToLeft = RightToLeft.No;
			_chkWX_2.Size = new Size(161, 17);
			_chkWX_2.TabIndex = 192;
			_chkWX_2.Text = "&Record";
			_chkWX_2.UseVisualStyleBackColor = false;
			// 
			// _chkWX_1
			// 
			_chkWX_1.BackColor = SystemColors.Control;
			_chkWX_1.Cursor = Cursors.Default;
			_chkWX_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkWX_1.ForeColor = SystemColors.ControlText;
			_chkWX_1.Location = new Point(24, 48);
			_chkWX_1.Name = "_chkWX_1";
			_chkWX_1.RightToLeft = RightToLeft.No;
			_chkWX_1.Size = new Size(161, 17);
			_chkWX_1.TabIndex = 191;
			_chkWX_1.Text = "&Attenuater";
			_chkWX_1.UseVisualStyleBackColor = false;
			// 
			// _chkWX_0
			// 
			_chkWX_0.BackColor = SystemColors.Control;
			_chkWX_0.Cursor = Cursors.Default;
			_chkWX_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkWX_0.ForeColor = SystemColors.ControlText;
			_chkWX_0.Location = new Point(24, 32);
			_chkWX_0.Name = "_chkWX_0";
			_chkWX_0.RightToLeft = RightToLeft.No;
			_chkWX_0.Size = new Size(161, 17);
			_chkWX_0.TabIndex = 190;
			_chkWX_0.Text = "&Weather Alert Priority";
			_chkWX_0.UseVisualStyleBackColor = false;
			// 
			// _Label47_4
			// 
			_Label47_4.AutoSize = true;
			_Label47_4.BackColor = SystemColors.Control;
			_Label47_4.Cursor = Cursors.Default;
			_Label47_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label47_4.ForeColor = SystemColors.ControlText;
			_Label47_4.Location = new Point(16, 216);
			_Label47_4.Name = "_Label47_4";
			_Label47_4.RightToLeft = RightToLeft.No;
			_Label47_4.Size = new Size(13, 14);
			_Label47_4.TabIndex = 339;
			_Label47_4.Text = "5";
			// 
			// _Label47_3
			// 
			_Label47_3.AutoSize = true;
			_Label47_3.BackColor = SystemColors.Control;
			_Label47_3.Cursor = Cursors.Default;
			_Label47_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label47_3.ForeColor = SystemColors.ControlText;
			_Label47_3.Location = new Point(16, 192);
			_Label47_3.Name = "_Label47_3";
			_Label47_3.RightToLeft = RightToLeft.No;
			_Label47_3.Size = new Size(13, 14);
			_Label47_3.TabIndex = 338;
			_Label47_3.Text = "4";
			// 
			// _Label47_2
			// 
			_Label47_2.AutoSize = true;
			_Label47_2.BackColor = SystemColors.Control;
			_Label47_2.Cursor = Cursors.Default;
			_Label47_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label47_2.ForeColor = SystemColors.ControlText;
			_Label47_2.Location = new Point(16, 168);
			_Label47_2.Name = "_Label47_2";
			_Label47_2.RightToLeft = RightToLeft.No;
			_Label47_2.Size = new Size(13, 14);
			_Label47_2.TabIndex = 337;
			_Label47_2.Text = "3";
			// 
			// _Label47_1
			// 
			_Label47_1.AutoSize = true;
			_Label47_1.BackColor = SystemColors.Control;
			_Label47_1.Cursor = Cursors.Default;
			_Label47_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label47_1.ForeColor = SystemColors.ControlText;
			_Label47_1.Location = new Point(16, 144);
			_Label47_1.Name = "_Label47_1";
			_Label47_1.RightToLeft = RightToLeft.No;
			_Label47_1.Size = new Size(13, 14);
			_Label47_1.TabIndex = 336;
			_Label47_1.Text = "2";
			// 
			// _Label47_0
			// 
			_Label47_0.AutoSize = true;
			_Label47_0.BackColor = SystemColors.Control;
			_Label47_0.Cursor = Cursors.Default;
			_Label47_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label47_0.ForeColor = SystemColors.ControlText;
			_Label47_0.Location = new Point(16, 120);
			_Label47_0.Name = "_Label47_0";
			_Label47_0.RightToLeft = RightToLeft.No;
			_Label47_0.Size = new Size(13, 14);
			_Label47_0.TabIndex = 335;
			_Label47_0.Text = "1";
			// 
			// Label43
			// 
			Label43.AutoSize = true;
			Label43.BackColor = SystemColors.Control;
			Label43.Cursor = Cursors.Default;
			Label43.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label43.ForeColor = SystemColors.ControlText;
			Label43.Location = new Point(32, 104);
			Label43.Name = "Label43";
			Label43.RightToLeft = RightToLeft.No;
			Label43.Size = new Size(552, 14);
			Label43.TabIndex = 240;
			Label43.Text = "SAME Group Name                FIPS 1        FIPS 2         FIPS 3       FIPS 4  " + "    FIPS 5         FIPS 6        FIPS 7        FIPS 8";
			// 
			// Delay
			// 
			Delay.BackColor = SystemColors.Control;
			Delay.Cursor = Cursors.Default;
			Delay.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Delay.ForeColor = SystemColors.ControlText;
			Delay.Location = new Point(225, 30);
			Delay.Name = "Delay";
			Delay.RightToLeft = RightToLeft.No;
			Delay.Size = new Size(81, 17);
			Delay.TabIndex = 194;
			Delay.Text = "Delay (seconds):";
			// 
			// _optDispMode_TabPage6
			// 
			_optDispMode_TabPage6.BackColor = SystemColors.Control;
			_optDispMode_TabPage6.Controls.Add(Frame18);
			_optDispMode_TabPage6.Location = new Point(4, 22);
			_optDispMode_TabPage6.Name = "_optDispMode_TabPage6";
			_optDispMode_TabPage6.Size = new Size(723, 367);
			_optDispMode_TabPage6.TabIndex = 6;
			_optDispMode_TabPage6.Text = "BBS";
			// 
			// Frame18
			// 
			Frame18.BackColor = SystemColors.Control;
			Frame18.Controls.Add(_chkBSC_6);
			Frame18.Controls.Add(_chkBSC_7);
			Frame18.Controls.Add(_txtBBS_19);
			Frame18.Controls.Add(_chkBSC_8);
			Frame18.Controls.Add(_txtBBS_18);
			Frame18.Controls.Add(_chkBSC_9);
			Frame18.Controls.Add(_txtBBS_17);
			Frame18.Controls.Add(_chkBSC_10);
			Frame18.Controls.Add(_txtBBS_16);
			Frame18.Controls.Add(_chkBSC_11);
			Frame18.Controls.Add(_txtBBS_15);
			Frame18.Controls.Add(_chkBSC_12);
			Frame18.Controls.Add(_txtBBS_14);
			Frame18.Controls.Add(_chkBSC_13);
			Frame18.Controls.Add(_txtBBS_13);
			Frame18.Controls.Add(_chkBSC_14);
			Frame18.Controls.Add(_txtBBS_12);
			Frame18.Controls.Add(_chkBSC_15);
			Frame18.Controls.Add(_txtBBS_11);
			Frame18.Controls.Add(_txtBBS_10);
			Frame18.Controls.Add(_txtBBS_9);
			Frame18.Controls.Add(_txtBBS_8);
			Frame18.Controls.Add(_txtBBS_7);
			Frame18.Controls.Add(_txtBBS_6);
			Frame18.Controls.Add(_txtBBS_5);
			Frame18.Controls.Add(_txtBBS_4);
			Frame18.Controls.Add(_txtBBS_3);
			Frame18.Controls.Add(_txtBBS_2);
			Frame18.Controls.Add(_txtBBS_1);
			Frame18.Controls.Add(_txtBBS_0);
			Frame18.Controls.Add(_Label42_9);
			Frame18.Controls.Add(_Label42_8);
			Frame18.Controls.Add(_Label42_7);
			Frame18.Controls.Add(_Label42_6);
			Frame18.Controls.Add(_Label42_5);
			Frame18.Controls.Add(_Label42_4);
			Frame18.Controls.Add(_Label42_3);
			Frame18.Controls.Add(_Label42_2);
			Frame18.Controls.Add(_Label42_1);
			Frame18.Controls.Add(_Label42_0);
			Frame18.Controls.Add(Label41);
			Frame18.Controls.Add(Label40);
			Frame18.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame18.ForeColor = SystemColors.ControlText;
			Frame18.Location = new Point(7, 6);
			Frame18.Name = "Frame18";
			Frame18.RightToLeft = RightToLeft.No;
			Frame18.Size = new Size(707, 355);
			Frame18.TabIndex = 156;
			Frame18.TabStop = false;
			Frame18.Text = "Broadcast Screen";
			// 
			// _chkBSC_6
			// 
			_chkBSC_6.BackColor = SystemColors.Control;
			_chkBSC_6.Cursor = Cursors.Default;
			_chkBSC_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_6.ForeColor = SystemColors.ControlText;
			_chkBSC_6.Location = new Point(419, 65);
			_chkBSC_6.Name = "_chkBSC_6";
			_chkBSC_6.RightToLeft = RightToLeft.No;
			_chkBSC_6.Size = new Size(65, 17);
			_chkBSC_6.TabIndex = 56;
			_chkBSC_6.Text = "Enabled";
			_chkBSC_6.UseVisualStyleBackColor = false;
			// 
			// _chkBSC_7
			// 
			_chkBSC_7.BackColor = SystemColors.Control;
			_chkBSC_7.Cursor = Cursors.Default;
			_chkBSC_7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_7.ForeColor = SystemColors.ControlText;
			_chkBSC_7.Location = new Point(419, 89);
			_chkBSC_7.Name = "_chkBSC_7";
			_chkBSC_7.RightToLeft = RightToLeft.No;
			_chkBSC_7.Size = new Size(97, 17);
			_chkBSC_7.TabIndex = 59;
			_chkBSC_7.Text = "Enabled";
			_chkBSC_7.UseVisualStyleBackColor = false;
			// 
			// _txtBBS_19
			// 
			_txtBBS_19.AcceptsReturn = true;
			_txtBBS_19.BackColor = SystemColors.Window;
			_txtBBS_19.Cursor = Cursors.IBeam;
			_txtBBS_19.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_19.ForeColor = SystemColors.WindowText;
			_txtBBS_19.Location = new Point(352, 280);
			_txtBBS_19.MaxLength = 0;
			_txtBBS_19.Name = "_txtBBS_19";
			_txtBBS_19.RightToLeft = RightToLeft.No;
			_txtBBS_19.Size = new Size(57, 20);
			_txtBBS_19.TabIndex = 82;
			// 
			// _chkBSC_8
			// 
			_chkBSC_8.BackColor = SystemColors.Control;
			_chkBSC_8.Cursor = Cursors.Default;
			_chkBSC_8.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_8.ForeColor = SystemColors.ControlText;
			_chkBSC_8.Location = new Point(419, 113);
			_chkBSC_8.Name = "_chkBSC_8";
			_chkBSC_8.RightToLeft = RightToLeft.No;
			_chkBSC_8.Size = new Size(105, 17);
			_chkBSC_8.TabIndex = 62;
			_chkBSC_8.Text = "Enabled";
			_chkBSC_8.UseVisualStyleBackColor = false;
			// 
			// _txtBBS_18
			// 
			_txtBBS_18.AcceptsReturn = true;
			_txtBBS_18.BackColor = SystemColors.Window;
			_txtBBS_18.Cursor = Cursors.IBeam;
			_txtBBS_18.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_18.ForeColor = SystemColors.WindowText;
			_txtBBS_18.Location = new Point(256, 280);
			_txtBBS_18.MaxLength = 0;
			_txtBBS_18.Name = "_txtBBS_18";
			_txtBBS_18.RightToLeft = RightToLeft.No;
			_txtBBS_18.Size = new Size(57, 20);
			_txtBBS_18.TabIndex = 81;
			// 
			// _chkBSC_9
			// 
			_chkBSC_9.BackColor = SystemColors.Control;
			_chkBSC_9.Cursor = Cursors.Default;
			_chkBSC_9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_9.ForeColor = SystemColors.ControlText;
			_chkBSC_9.Location = new Point(419, 137);
			_chkBSC_9.Name = "_chkBSC_9";
			_chkBSC_9.RightToLeft = RightToLeft.No;
			_chkBSC_9.Size = new Size(129, 17);
			_chkBSC_9.TabIndex = 65;
			_chkBSC_9.Text = "Enabled";
			_chkBSC_9.UseVisualStyleBackColor = false;
			// 
			// _txtBBS_17
			// 
			_txtBBS_17.AcceptsReturn = true;
			_txtBBS_17.BackColor = SystemColors.Window;
			_txtBBS_17.Cursor = Cursors.IBeam;
			_txtBBS_17.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_17.ForeColor = SystemColors.WindowText;
			_txtBBS_17.Location = new Point(352, 256);
			_txtBBS_17.MaxLength = 0;
			_txtBBS_17.Name = "_txtBBS_17";
			_txtBBS_17.RightToLeft = RightToLeft.No;
			_txtBBS_17.Size = new Size(57, 20);
			_txtBBS_17.TabIndex = 79;
			// 
			// _chkBSC_10
			// 
			_chkBSC_10.BackColor = SystemColors.Control;
			_chkBSC_10.Cursor = Cursors.Default;
			_chkBSC_10.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_10.ForeColor = SystemColors.ControlText;
			_chkBSC_10.Location = new Point(419, 161);
			_chkBSC_10.Name = "_chkBSC_10";
			_chkBSC_10.RightToLeft = RightToLeft.No;
			_chkBSC_10.Size = new Size(129, 17);
			_chkBSC_10.TabIndex = 68;
			_chkBSC_10.Text = "Enabled";
			_chkBSC_10.UseVisualStyleBackColor = false;
			// 
			// _txtBBS_16
			// 
			_txtBBS_16.AcceptsReturn = true;
			_txtBBS_16.BackColor = SystemColors.Window;
			_txtBBS_16.Cursor = Cursors.IBeam;
			_txtBBS_16.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_16.ForeColor = SystemColors.WindowText;
			_txtBBS_16.Location = new Point(256, 256);
			_txtBBS_16.MaxLength = 0;
			_txtBBS_16.Name = "_txtBBS_16";
			_txtBBS_16.RightToLeft = RightToLeft.No;
			_txtBBS_16.Size = new Size(57, 20);
			_txtBBS_16.TabIndex = 78;
			// 
			// _chkBSC_11
			// 
			_chkBSC_11.BackColor = SystemColors.Control;
			_chkBSC_11.Cursor = Cursors.Default;
			_chkBSC_11.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_11.ForeColor = SystemColors.ControlText;
			_chkBSC_11.Location = new Point(419, 185);
			_chkBSC_11.Name = "_chkBSC_11";
			_chkBSC_11.RightToLeft = RightToLeft.No;
			_chkBSC_11.Size = new Size(129, 17);
			_chkBSC_11.TabIndex = 71;
			_chkBSC_11.Text = "Enabled";
			_chkBSC_11.UseVisualStyleBackColor = false;
			// 
			// _txtBBS_15
			// 
			_txtBBS_15.AcceptsReturn = true;
			_txtBBS_15.BackColor = SystemColors.Window;
			_txtBBS_15.Cursor = Cursors.IBeam;
			_txtBBS_15.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_15.ForeColor = SystemColors.WindowText;
			_txtBBS_15.Location = new Point(352, 232);
			_txtBBS_15.MaxLength = 0;
			_txtBBS_15.Name = "_txtBBS_15";
			_txtBBS_15.RightToLeft = RightToLeft.No;
			_txtBBS_15.Size = new Size(57, 20);
			_txtBBS_15.TabIndex = 76;
			// 
			// _chkBSC_12
			// 
			_chkBSC_12.BackColor = SystemColors.Control;
			_chkBSC_12.Cursor = Cursors.Default;
			_chkBSC_12.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_12.ForeColor = SystemColors.ControlText;
			_chkBSC_12.Location = new Point(419, 209);
			_chkBSC_12.Name = "_chkBSC_12";
			_chkBSC_12.RightToLeft = RightToLeft.No;
			_chkBSC_12.Size = new Size(129, 17);
			_chkBSC_12.TabIndex = 74;
			_chkBSC_12.Text = "Enabled";
			_chkBSC_12.UseVisualStyleBackColor = false;
			// 
			// _txtBBS_14
			// 
			_txtBBS_14.AcceptsReturn = true;
			_txtBBS_14.BackColor = SystemColors.Window;
			_txtBBS_14.Cursor = Cursors.IBeam;
			_txtBBS_14.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_14.ForeColor = SystemColors.WindowText;
			_txtBBS_14.Location = new Point(256, 232);
			_txtBBS_14.MaxLength = 0;
			_txtBBS_14.Name = "_txtBBS_14";
			_txtBBS_14.RightToLeft = RightToLeft.No;
			_txtBBS_14.Size = new Size(57, 20);
			_txtBBS_14.TabIndex = 75;
			// 
			// _chkBSC_13
			// 
			_chkBSC_13.BackColor = SystemColors.Control;
			_chkBSC_13.Cursor = Cursors.Default;
			_chkBSC_13.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_13.ForeColor = SystemColors.ControlText;
			_chkBSC_13.Location = new Point(419, 233);
			_chkBSC_13.Name = "_chkBSC_13";
			_chkBSC_13.RightToLeft = RightToLeft.No;
			_chkBSC_13.Size = new Size(129, 17);
			_chkBSC_13.TabIndex = 77;
			_chkBSC_13.Text = "Enabled";
			_chkBSC_13.UseVisualStyleBackColor = false;
			// 
			// _txtBBS_13
			// 
			_txtBBS_13.AcceptsReturn = true;
			_txtBBS_13.BackColor = SystemColors.Window;
			_txtBBS_13.Cursor = Cursors.IBeam;
			_txtBBS_13.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_13.ForeColor = SystemColors.WindowText;
			_txtBBS_13.Location = new Point(352, 208);
			_txtBBS_13.MaxLength = 0;
			_txtBBS_13.Name = "_txtBBS_13";
			_txtBBS_13.RightToLeft = RightToLeft.No;
			_txtBBS_13.Size = new Size(57, 20);
			_txtBBS_13.TabIndex = 73;
			// 
			// _chkBSC_14
			// 
			_chkBSC_14.BackColor = SystemColors.Control;
			_chkBSC_14.Cursor = Cursors.Default;
			_chkBSC_14.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_14.ForeColor = SystemColors.ControlText;
			_chkBSC_14.Location = new Point(419, 257);
			_chkBSC_14.Name = "_chkBSC_14";
			_chkBSC_14.RightToLeft = RightToLeft.No;
			_chkBSC_14.Size = new Size(129, 17);
			_chkBSC_14.TabIndex = 80;
			_chkBSC_14.Text = "Enabled";
			_chkBSC_14.UseVisualStyleBackColor = false;
			// 
			// _txtBBS_12
			// 
			_txtBBS_12.AcceptsReturn = true;
			_txtBBS_12.BackColor = SystemColors.Window;
			_txtBBS_12.Cursor = Cursors.IBeam;
			_txtBBS_12.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_12.ForeColor = SystemColors.WindowText;
			_txtBBS_12.Location = new Point(256, 208);
			_txtBBS_12.MaxLength = 0;
			_txtBBS_12.Name = "_txtBBS_12";
			_txtBBS_12.RightToLeft = RightToLeft.No;
			_txtBBS_12.Size = new Size(57, 20);
			_txtBBS_12.TabIndex = 72;
			// 
			// _chkBSC_15
			// 
			_chkBSC_15.BackColor = SystemColors.Control;
			_chkBSC_15.Cursor = Cursors.Default;
			_chkBSC_15.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_15.ForeColor = SystemColors.ControlText;
			_chkBSC_15.Location = new Point(419, 281);
			_chkBSC_15.Name = "_chkBSC_15";
			_chkBSC_15.RightToLeft = RightToLeft.No;
			_chkBSC_15.Size = new Size(129, 17);
			_chkBSC_15.TabIndex = 83;
			_chkBSC_15.Text = "Enabled";
			_chkBSC_15.UseVisualStyleBackColor = false;
			// 
			// _txtBBS_11
			// 
			_txtBBS_11.AcceptsReturn = true;
			_txtBBS_11.BackColor = SystemColors.Window;
			_txtBBS_11.Cursor = Cursors.IBeam;
			_txtBBS_11.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_11.ForeColor = SystemColors.WindowText;
			_txtBBS_11.Location = new Point(352, 184);
			_txtBBS_11.MaxLength = 0;
			_txtBBS_11.Name = "_txtBBS_11";
			_txtBBS_11.RightToLeft = RightToLeft.No;
			_txtBBS_11.Size = new Size(57, 20);
			_txtBBS_11.TabIndex = 70;
			// 
			// _txtBBS_10
			// 
			_txtBBS_10.AcceptsReturn = true;
			_txtBBS_10.BackColor = SystemColors.Window;
			_txtBBS_10.Cursor = Cursors.IBeam;
			_txtBBS_10.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_10.ForeColor = SystemColors.WindowText;
			_txtBBS_10.Location = new Point(256, 184);
			_txtBBS_10.MaxLength = 0;
			_txtBBS_10.Name = "_txtBBS_10";
			_txtBBS_10.RightToLeft = RightToLeft.No;
			_txtBBS_10.Size = new Size(57, 20);
			_txtBBS_10.TabIndex = 69;
			// 
			// _txtBBS_9
			// 
			_txtBBS_9.AcceptsReturn = true;
			_txtBBS_9.BackColor = SystemColors.Window;
			_txtBBS_9.Cursor = Cursors.IBeam;
			_txtBBS_9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_9.ForeColor = SystemColors.WindowText;
			_txtBBS_9.Location = new Point(352, 160);
			_txtBBS_9.MaxLength = 0;
			_txtBBS_9.Name = "_txtBBS_9";
			_txtBBS_9.RightToLeft = RightToLeft.No;
			_txtBBS_9.Size = new Size(57, 20);
			_txtBBS_9.TabIndex = 67;
			// 
			// _txtBBS_8
			// 
			_txtBBS_8.AcceptsReturn = true;
			_txtBBS_8.BackColor = SystemColors.Window;
			_txtBBS_8.Cursor = Cursors.IBeam;
			_txtBBS_8.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_8.ForeColor = SystemColors.WindowText;
			_txtBBS_8.Location = new Point(256, 160);
			_txtBBS_8.MaxLength = 0;
			_txtBBS_8.Name = "_txtBBS_8";
			_txtBBS_8.RightToLeft = RightToLeft.No;
			_txtBBS_8.Size = new Size(57, 20);
			_txtBBS_8.TabIndex = 66;
			// 
			// _txtBBS_7
			// 
			_txtBBS_7.AcceptsReturn = true;
			_txtBBS_7.BackColor = SystemColors.Window;
			_txtBBS_7.Cursor = Cursors.IBeam;
			_txtBBS_7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_7.ForeColor = SystemColors.WindowText;
			_txtBBS_7.Location = new Point(352, 136);
			_txtBBS_7.MaxLength = 0;
			_txtBBS_7.Name = "_txtBBS_7";
			_txtBBS_7.RightToLeft = RightToLeft.No;
			_txtBBS_7.Size = new Size(57, 20);
			_txtBBS_7.TabIndex = 64;
			// 
			// _txtBBS_6
			// 
			_txtBBS_6.AcceptsReturn = true;
			_txtBBS_6.BackColor = SystemColors.Window;
			_txtBBS_6.Cursor = Cursors.IBeam;
			_txtBBS_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_6.ForeColor = SystemColors.WindowText;
			_txtBBS_6.Location = new Point(256, 136);
			_txtBBS_6.MaxLength = 0;
			_txtBBS_6.Name = "_txtBBS_6";
			_txtBBS_6.RightToLeft = RightToLeft.No;
			_txtBBS_6.Size = new Size(57, 20);
			_txtBBS_6.TabIndex = 63;
			// 
			// _txtBBS_5
			// 
			_txtBBS_5.AcceptsReturn = true;
			_txtBBS_5.BackColor = SystemColors.Window;
			_txtBBS_5.Cursor = Cursors.IBeam;
			_txtBBS_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_5.ForeColor = SystemColors.WindowText;
			_txtBBS_5.Location = new Point(352, 112);
			_txtBBS_5.MaxLength = 0;
			_txtBBS_5.Name = "_txtBBS_5";
			_txtBBS_5.RightToLeft = RightToLeft.No;
			_txtBBS_5.Size = new Size(57, 20);
			_txtBBS_5.TabIndex = 61;
			// 
			// _txtBBS_4
			// 
			_txtBBS_4.AcceptsReturn = true;
			_txtBBS_4.BackColor = SystemColors.Window;
			_txtBBS_4.Cursor = Cursors.IBeam;
			_txtBBS_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_4.ForeColor = SystemColors.WindowText;
			_txtBBS_4.Location = new Point(256, 112);
			_txtBBS_4.MaxLength = 0;
			_txtBBS_4.Name = "_txtBBS_4";
			_txtBBS_4.RightToLeft = RightToLeft.No;
			_txtBBS_4.Size = new Size(57, 20);
			_txtBBS_4.TabIndex = 60;
			// 
			// _txtBBS_3
			// 
			_txtBBS_3.AcceptsReturn = true;
			_txtBBS_3.BackColor = SystemColors.Window;
			_txtBBS_3.Cursor = Cursors.IBeam;
			_txtBBS_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_3.ForeColor = SystemColors.WindowText;
			_txtBBS_3.Location = new Point(352, 88);
			_txtBBS_3.MaxLength = 0;
			_txtBBS_3.Name = "_txtBBS_3";
			_txtBBS_3.RightToLeft = RightToLeft.No;
			_txtBBS_3.Size = new Size(57, 20);
			_txtBBS_3.TabIndex = 58;
			// 
			// _txtBBS_2
			// 
			_txtBBS_2.AcceptsReturn = true;
			_txtBBS_2.BackColor = SystemColors.Window;
			_txtBBS_2.Cursor = Cursors.IBeam;
			_txtBBS_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_2.ForeColor = SystemColors.WindowText;
			_txtBBS_2.Location = new Point(256, 88);
			_txtBBS_2.MaxLength = 0;
			_txtBBS_2.Name = "_txtBBS_2";
			_txtBBS_2.RightToLeft = RightToLeft.No;
			_txtBBS_2.Size = new Size(57, 20);
			_txtBBS_2.TabIndex = 57;
			// 
			// _txtBBS_1
			// 
			_txtBBS_1.AcceptsReturn = true;
			_txtBBS_1.BackColor = SystemColors.Window;
			_txtBBS_1.Cursor = Cursors.IBeam;
			_txtBBS_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_1.ForeColor = SystemColors.WindowText;
			_txtBBS_1.Location = new Point(352, 64);
			_txtBBS_1.MaxLength = 0;
			_txtBBS_1.Name = "_txtBBS_1";
			_txtBBS_1.RightToLeft = RightToLeft.No;
			_txtBBS_1.Size = new Size(57, 20);
			_txtBBS_1.TabIndex = 55;
			// 
			// _txtBBS_0
			// 
			_txtBBS_0.AcceptsReturn = true;
			_txtBBS_0.BackColor = SystemColors.Window;
			_txtBBS_0.Cursor = Cursors.IBeam;
			_txtBBS_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_txtBBS_0.ForeColor = SystemColors.WindowText;
			_txtBBS_0.Location = new Point(256, 64);
			_txtBBS_0.MaxLength = 0;
			_txtBBS_0.Name = "_txtBBS_0";
			_txtBBS_0.RightToLeft = RightToLeft.No;
			_txtBBS_0.Size = new Size(57, 20);
			_txtBBS_0.TabIndex = 54;
			// 
			// _Label42_9
			// 
			_Label42_9.BackColor = SystemColors.Control;
			_Label42_9.Cursor = Cursors.Default;
			_Label42_9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label42_9.ForeColor = SystemColors.ControlText;
			_Label42_9.Location = new Point(208, 280);
			_Label42_9.Name = "_Label42_9";
			_Label42_9.RightToLeft = RightToLeft.No;
			_Label42_9.Size = new Size(47, 17);
			_Label42_9.TabIndex = 168;
			_Label42_9.Text = "Band 10";
			// 
			// _Label42_8
			// 
			_Label42_8.BackColor = SystemColors.Control;
			_Label42_8.Cursor = Cursors.Default;
			_Label42_8.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label42_8.ForeColor = SystemColors.ControlText;
			_Label42_8.Location = new Point(208, 256);
			_Label42_8.Name = "_Label42_8";
			_Label42_8.RightToLeft = RightToLeft.No;
			_Label42_8.Size = new Size(41, 17);
			_Label42_8.TabIndex = 167;
			_Label42_8.Text = "Band 9";
			// 
			// _Label42_7
			// 
			_Label42_7.BackColor = SystemColors.Control;
			_Label42_7.Cursor = Cursors.Default;
			_Label42_7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label42_7.ForeColor = SystemColors.ControlText;
			_Label42_7.Location = new Point(208, 232);
			_Label42_7.Name = "_Label42_7";
			_Label42_7.RightToLeft = RightToLeft.No;
			_Label42_7.Size = new Size(41, 17);
			_Label42_7.TabIndex = 166;
			_Label42_7.Text = "Band 8";
			// 
			// _Label42_6
			// 
			_Label42_6.BackColor = SystemColors.Control;
			_Label42_6.Cursor = Cursors.Default;
			_Label42_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label42_6.ForeColor = SystemColors.ControlText;
			_Label42_6.Location = new Point(208, 208);
			_Label42_6.Name = "_Label42_6";
			_Label42_6.RightToLeft = RightToLeft.No;
			_Label42_6.Size = new Size(41, 17);
			_Label42_6.TabIndex = 165;
			_Label42_6.Text = "Band 7";
			// 
			// _Label42_5
			// 
			_Label42_5.BackColor = SystemColors.Control;
			_Label42_5.Cursor = Cursors.Default;
			_Label42_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label42_5.ForeColor = SystemColors.ControlText;
			_Label42_5.Location = new Point(208, 184);
			_Label42_5.Name = "_Label42_5";
			_Label42_5.RightToLeft = RightToLeft.No;
			_Label42_5.Size = new Size(41, 17);
			_Label42_5.TabIndex = 164;
			_Label42_5.Text = "Band 6";
			// 
			// _Label42_4
			// 
			_Label42_4.BackColor = SystemColors.Control;
			_Label42_4.Cursor = Cursors.Default;
			_Label42_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label42_4.ForeColor = SystemColors.ControlText;
			_Label42_4.Location = new Point(208, 160);
			_Label42_4.Name = "_Label42_4";
			_Label42_4.RightToLeft = RightToLeft.No;
			_Label42_4.Size = new Size(41, 17);
			_Label42_4.TabIndex = 163;
			_Label42_4.Text = "Band 5";
			// 
			// _Label42_3
			// 
			_Label42_3.BackColor = SystemColors.Control;
			_Label42_3.Cursor = Cursors.Default;
			_Label42_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label42_3.ForeColor = SystemColors.ControlText;
			_Label42_3.Location = new Point(208, 136);
			_Label42_3.Name = "_Label42_3";
			_Label42_3.RightToLeft = RightToLeft.No;
			_Label42_3.Size = new Size(41, 17);
			_Label42_3.TabIndex = 162;
			_Label42_3.Text = "Band 4";
			// 
			// _Label42_2
			// 
			_Label42_2.BackColor = SystemColors.Control;
			_Label42_2.Cursor = Cursors.Default;
			_Label42_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label42_2.ForeColor = SystemColors.ControlText;
			_Label42_2.Location = new Point(208, 112);
			_Label42_2.Name = "_Label42_2";
			_Label42_2.RightToLeft = RightToLeft.No;
			_Label42_2.Size = new Size(41, 17);
			_Label42_2.TabIndex = 161;
			_Label42_2.Text = "Band 3";
			// 
			// _Label42_1
			// 
			_Label42_1.BackColor = SystemColors.Control;
			_Label42_1.Cursor = Cursors.Default;
			_Label42_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label42_1.ForeColor = SystemColors.ControlText;
			_Label42_1.Location = new Point(208, 88);
			_Label42_1.Name = "_Label42_1";
			_Label42_1.RightToLeft = RightToLeft.No;
			_Label42_1.Size = new Size(41, 17);
			_Label42_1.TabIndex = 160;
			_Label42_1.Text = "Band 2";
			// 
			// _Label42_0
			// 
			_Label42_0.BackColor = SystemColors.Control;
			_Label42_0.Cursor = Cursors.Default;
			_Label42_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label42_0.ForeColor = SystemColors.ControlText;
			_Label42_0.Location = new Point(208, 64);
			_Label42_0.Name = "_Label42_0";
			_Label42_0.RightToLeft = RightToLeft.No;
			_Label42_0.Size = new Size(41, 17);
			_Label42_0.TabIndex = 159;
			_Label42_0.Text = "Band 1";
			// 
			// Label41
			// 
			Label41.AutoSize = true;
			Label41.BackColor = SystemColors.Control;
			Label41.Cursor = Cursors.Default;
			Label41.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label41.ForeColor = SystemColors.ControlText;
			Label41.Location = new Point(256, 48);
			Label41.Name = "Label41";
			Label41.RightToLeft = RightToLeft.No;
			Label41.Size = new Size(161, 14);
			Label41.TabIndex = 158;
			Label41.Text = "Lower Limit               Upper Limit";
			// 
			// Label40
			// 
			Label40.BackColor = SystemColors.Control;
			Label40.Cursor = Cursors.Default;
			Label40.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label40.ForeColor = SystemColors.ControlText;
			Label40.Location = new Point(16, 16);
			Label40.Name = "Label40";
			Label40.RightToLeft = RightToLeft.No;
			Label40.Size = new Size(601, 33);
			Label40.TabIndex = 157;
			Label40.Text = "These frequency bands will be ignored for Close Call to avoid nuasance triggering" + " around paging towers or other sources of unwanted noise. Not supported on the B" + "C246T or SC230.";

			// 
			// _optDispMode_TabPage5
			// 
			_optDispMode_TabPage5.Controls.Add(Frame14);
			_optDispMode_TabPage5.Location = new Point(4, 22);
			_optDispMode_TabPage5.Name = "_optDispMode_TabPage5";
			_optDispMode_TabPage5.Size = new Size(723, 367);
			_optDispMode_TabPage5.TabIndex = 5;
			_optDispMode_TabPage5.Text = "Searching";
			// 
			// Frame14
			// 
			Frame14.BackColor = SystemColors.Control;
			Frame14.Controls.Add(_chkBSC_5);
			Frame14.Controls.Add(_chkBSC_0);
			Frame14.Controls.Add(_chkBSC_1);
			Frame14.Controls.Add(_chkBSC_2);
			Frame14.Controls.Add(_chkBSC_3);
			Frame14.Controls.Add(_chkBSC_4);
			Frame14.Controls.Add(cmbSSHold);
			Frame14.Controls.Add(cmbSSModMode);
			Frame14.Controls.Add(cmbSSStep);
			Frame14.Controls.Add(chkCCTapeOut);
			Frame14.Controls.Add(cmbMaxAutoStore);
			Frame14.Controls.Add(chkSSRepeater);
			Frame14.Controls.Add(chkSSDataSkip);
			Frame14.Controls.Add(cmbSSAtt);
			Frame14.Controls.Add(cmbSSDelay);
			Frame14.Controls.Add(Label37);
			Frame14.Controls.Add(Label2);
			Frame14.Controls.Add(Label35);
			Frame14.Controls.Add(Label36);
			Frame14.Controls.Add(Label4);
			Frame14.Controls.Add(Label7);
			Frame14.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame14.ForeColor = SystemColors.ControlText;
			Frame14.Location = new Point(7, 11);
			Frame14.Name = "Frame14";
			Frame14.RightToLeft = RightToLeft.No;
			Frame14.Size = new Size(673, 321);
			Frame14.TabIndex = 153;
			Frame14.TabStop = false;
			Frame14.Text = "Close Call && Searching Settings";
			// 
			// _chkBSC_5
			// 
			_chkBSC_5.BackColor = SystemColors.Control;
			_chkBSC_5.Checked = true;
			_chkBSC_5.CheckState = CheckState.Checked;
			_chkBSC_5.Cursor = Cursors.Default;
			_chkBSC_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_5.ForeColor = SystemColors.ControlText;
			_chkBSC_5.Location = new Point(32, 232);
			_chkBSC_5.Name = "_chkBSC_5";
			_chkBSC_5.RightToLeft = RightToLeft.No;
			_chkBSC_5.Size = new Size(241, 17);
			_chkBSC_5.TabIndex = 181;
			_chkBSC_5.Text = "Enterprise Hailing Frequency";
			_chkBSC_5.UseVisualStyleBackColor = false;
			_chkBSC_5.Visible = false;
			// 
			// _chkBSC_0
			// 
			_chkBSC_0.BackColor = SystemColors.Control;
			_chkBSC_0.Cursor = Cursors.Default;
			_chkBSC_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_0.ForeColor = SystemColors.ControlText;
			_chkBSC_0.Location = new Point(24, 160);
			_chkBSC_0.Name = "_chkBSC_0";
			_chkBSC_0.RightToLeft = RightToLeft.No;
			_chkBSC_0.Size = new Size(73, 17);
			_chkBSC_0.TabIndex = 180;
			_chkBSC_0.Text = "Pager";
			_chkBSC_0.UseVisualStyleBackColor = false;
			// 
			// _chkBSC_1
			// 
			_chkBSC_1.BackColor = SystemColors.Control;
			_chkBSC_1.Cursor = Cursors.Default;
			_chkBSC_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_1.ForeColor = SystemColors.ControlText;
			_chkBSC_1.Location = new Point(24, 176);
			_chkBSC_1.Name = "_chkBSC_1";
			_chkBSC_1.RightToLeft = RightToLeft.No;
			_chkBSC_1.Size = new Size(89, 17);
			_chkBSC_1.TabIndex = 179;
			_chkBSC_1.Text = "Broadcast FM";
			_chkBSC_1.UseVisualStyleBackColor = false;
			// 
			// _chkBSC_2
			// 
			_chkBSC_2.BackColor = SystemColors.Control;
			_chkBSC_2.Cursor = Cursors.Default;
			_chkBSC_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_2.ForeColor = SystemColors.ControlText;
			_chkBSC_2.Location = new Point(24, 192);
			_chkBSC_2.Name = "_chkBSC_2";
			_chkBSC_2.RightToLeft = RightToLeft.No;
			_chkBSC_2.Size = new Size(89, 17);
			_chkBSC_2.TabIndex = 178;
			_chkBSC_2.Text = "UHF TV";
			_chkBSC_2.UseVisualStyleBackColor = false;
			// 
			// _chkBSC_3
			// 
			_chkBSC_3.BackColor = SystemColors.Control;
			_chkBSC_3.Cursor = Cursors.Default;
			_chkBSC_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_3.ForeColor = SystemColors.ControlText;
			_chkBSC_3.Location = new Point(168, 160);
			_chkBSC_3.Name = "_chkBSC_3";
			_chkBSC_3.RightToLeft = RightToLeft.No;
			_chkBSC_3.Size = new Size(73, 17);
			_chkBSC_3.TabIndex = 177;
			_chkBSC_3.Text = "VHF TV";
			_chkBSC_3.UseVisualStyleBackColor = false;
			// 
			// _chkBSC_4
			// 
			_chkBSC_4.BackColor = SystemColors.Control;
			_chkBSC_4.Cursor = Cursors.Default;
			_chkBSC_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkBSC_4.ForeColor = SystemColors.ControlText;
			_chkBSC_4.Location = new Point(168, 176);
			_chkBSC_4.Name = "_chkBSC_4";
			_chkBSC_4.RightToLeft = RightToLeft.No;
			_chkBSC_4.Size = new Size(89, 17);
			_chkBSC_4.TabIndex = 176;
			_chkBSC_4.Text = "NOAA WX";
			_chkBSC_4.UseVisualStyleBackColor = false;
			// 
			// cmbSSHold
			// 
			cmbSSHold.BackColor = SystemColors.Window;
			cmbSSHold.Cursor = Cursors.Default;
			cmbSSHold.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSSHold.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSSHold.ForeColor = SystemColors.WindowText;
			cmbSSHold.Location = new Point(296, 59);
			cmbSSHold.Name = "cmbSSHold";
			cmbSSHold.RightToLeft = RightToLeft.No;
			cmbSSHold.Size = new Size(73, 22);
			cmbSSHold.TabIndex = 171;
			// 
			// cmbSSModMode
			// 
			cmbSSModMode.BackColor = SystemColors.Window;
			cmbSSModMode.Cursor = Cursors.Default;
			cmbSSModMode.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSSModMode.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSSModMode.ForeColor = SystemColors.WindowText;
			cmbSSModMode.Location = new Point(484, 28);
			cmbSSModMode.Name = "cmbSSModMode";
			cmbSSModMode.RightToLeft = RightToLeft.No;
			cmbSSModMode.Size = new Size(73, 22);
			cmbSSModMode.TabIndex = 170;
			// 
			// cmbSSStep
			// 
			cmbSSStep.BackColor = SystemColors.Window;
			cmbSSStep.Cursor = Cursors.Default;
			cmbSSStep.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSSStep.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSSStep.ForeColor = SystemColors.WindowText;
			cmbSSStep.Location = new Point(96, 60);
			cmbSSStep.Name = "cmbSSStep";
			cmbSSStep.RightToLeft = RightToLeft.No;
			cmbSSStep.Size = new Size(73, 22);
			cmbSSStep.TabIndex = 169;
			// 
			// chkCCTapeOut
			// 
			chkCCTapeOut.BackColor = SystemColors.Control;
			chkCCTapeOut.Cursor = Cursors.Default;
			chkCCTapeOut.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkCCTapeOut.ForeColor = SystemColors.ControlText;
			chkCCTapeOut.Location = new Point(168, 96);
			chkCCTapeOut.Name = "chkCCTapeOut";
			chkCCTapeOut.RightToLeft = RightToLeft.No;
			chkCCTapeOut.Size = new Size(89, 17);
			chkCCTapeOut.TabIndex = 89;
			chkCCTapeOut.Text = "Tape Out";
			chkCCTapeOut.UseVisualStyleBackColor = false;
			// 
			// cmbMaxAutoStore
			// 
			cmbMaxAutoStore.BackColor = SystemColors.Window;
			cmbMaxAutoStore.Cursor = Cursors.Default;
			cmbMaxAutoStore.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbMaxAutoStore.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbMaxAutoStore.ForeColor = SystemColors.WindowText;
			cmbMaxAutoStore.Location = new Point(296, 28);
			cmbMaxAutoStore.Name = "cmbMaxAutoStore";
			cmbMaxAutoStore.RightToLeft = RightToLeft.No;
			cmbMaxAutoStore.Size = new Size(73, 22);
			cmbMaxAutoStore.TabIndex = 85;
			// 
			// chkSSRepeater
			// 
			chkSSRepeater.BackColor = SystemColors.Control;
			chkSSRepeater.Cursor = Cursors.Default;
			chkSSRepeater.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSSRepeater.ForeColor = SystemColors.ControlText;
			chkSSRepeater.Location = new Point(24, 112);
			chkSSRepeater.Name = "chkSSRepeater";
			chkSSRepeater.RightToLeft = RightToLeft.No;
			chkSSRepeater.Size = new Size(89, 17);
			chkSSRepeater.TabIndex = 88;
			chkSSRepeater.Text = "Repeater Find";
			chkSSRepeater.UseVisualStyleBackColor = false;
			// 
			// chkSSDataSkip
			// 
			chkSSDataSkip.BackColor = SystemColors.Control;
			chkSSDataSkip.Cursor = Cursors.Default;
			chkSSDataSkip.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSSDataSkip.ForeColor = SystemColors.ControlText;
			chkSSDataSkip.Location = new Point(168, 112);
			chkSSDataSkip.Name = "chkSSDataSkip";
			chkSSDataSkip.RightToLeft = RightToLeft.No;
			chkSSDataSkip.Size = new Size(89, 17);
			chkSSDataSkip.TabIndex = 87;
			chkSSDataSkip.Text = "Data Skip";
			chkSSDataSkip.UseVisualStyleBackColor = false;
			// 
			// cmbSSAtt
			// 
			cmbSSAtt.BackColor = SystemColors.Control;
			cmbSSAtt.Cursor = Cursors.Default;
			cmbSSAtt.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSSAtt.ForeColor = SystemColors.ControlText;
			cmbSSAtt.Location = new Point(24, 96);
			cmbSSAtt.Name = "cmbSSAtt";
			cmbSSAtt.RightToLeft = RightToLeft.No;
			cmbSSAtt.Size = new Size(113, 17);
			cmbSSAtt.TabIndex = 86;
			cmbSSAtt.Text = "20dB Attenuation";
			cmbSSAtt.UseVisualStyleBackColor = false;
			// 
			// cmbSSDelay
			// 
			cmbSSDelay.BackColor = SystemColors.Window;
			cmbSSDelay.Cursor = Cursors.Default;
			cmbSSDelay.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSSDelay.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSSDelay.ForeColor = SystemColors.WindowText;
			cmbSSDelay.Location = new Point(96, 28);
			cmbSSDelay.Name = "cmbSSDelay";
			cmbSSDelay.RightToLeft = RightToLeft.No;
			cmbSSDelay.Size = new Size(73, 22);
			cmbSSDelay.TabIndex = 84;
			// 
			// Label37
			// 
			Label37.BackColor = SystemColors.Control;
			Label37.Cursor = Cursors.Default;
			Label37.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label37.ForeColor = SystemColors.ControlText;
			Label37.Location = new Point(16, 136);
			Label37.Name = "Label37";
			Label37.RightToLeft = RightToLeft.No;
			Label37.Size = new Size(553, 17);
			Label37.TabIndex = 175;
			Label37.Text = "Select which bands you want to screen out. Close Call will ignore these bands to " + "avoid nuisance triggering.";
			// 
			// Label2
			// 
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(228, 60);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(57, 17);
			Label2.TabIndex = 174;
			Label2.Text = "Hold Time";
			// 
			// Label35
			// 
			Label35.BackColor = SystemColors.Control;
			Label35.Cursor = Cursors.Default;
			Label35.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label35.ForeColor = SystemColors.ControlText;
			Label35.Location = new Point(416, 31);
			Label35.Name = "Label35";
			Label35.RightToLeft = RightToLeft.No;
			Label35.Size = new Size(61, 17);
			Label35.TabIndex = 173;
			Label35.Text = "Modulation";
			// 
			// Label36
			// 
			Label36.BackColor = SystemColors.Control;
			Label36.Cursor = Cursors.Default;
			Label36.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label36.ForeColor = SystemColors.ControlText;
			Label36.Location = new Point(16, 62);
			Label36.Name = "Label36";
			Label36.RightToLeft = RightToLeft.No;
			Label36.Size = new Size(73, 17);
			Label36.TabIndex = 172;
			Label36.Text = "Search Step";
			// 
			// Label4
			// 
			Label4.BackColor = SystemColors.Control;
			Label4.Cursor = Cursors.Default;
			Label4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label4.ForeColor = SystemColors.ControlText;
			Label4.Location = new Point(204, 32);
			Label4.Name = "Label4";
			Label4.RightToLeft = RightToLeft.No;
			Label4.Size = new Size(85, 17);
			Label4.TabIndex = 155;
			Label4.Text = "&Max Auto Store:";
			// 
			// Label7
			// 
			Label7.BackColor = SystemColors.Control;
			Label7.Cursor = Cursors.Default;
			Label7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label7.ForeColor = SystemColors.ControlText;
			Label7.Location = new Point(16, 32);
			Label7.Name = "Label7";
			Label7.RightToLeft = RightToLeft.No;
			Label7.Size = new Size(64, 17);
			Label7.TabIndex = 154;
			Label7.Text = "Delay Time";
			// 
			// _optDispMode_TabPage4
			// 
			_optDispMode_TabPage4.Controls.Add(Frame8);
			_optDispMode_TabPage4.Controls.Add(Frame3);
			_optDispMode_TabPage4.Location = new Point(4, 22);
			_optDispMode_TabPage4.Name = "_optDispMode_TabPage4";
			_optDispMode_TabPage4.Size = new Size(723, 367);
			_optDispMode_TabPage4.TabIndex = 4;
			_optDispMode_TabPage4.Text = "Service Search";
			// 
			// Frame8
			// 
			Frame8.BackColor = SystemColors.Control;
			Frame8.Controls.Add(cmbSSHoldTime);
			Frame8.Controls.Add(cmbSSsystem);
			Frame8.Controls.Add(cmbSSDelayTime);
			Frame8.Controls.Add(Frame9);
			Frame8.Controls.Add(cmbSSStartupKey);
			Frame8.Controls.Add(cmbSSQuickKey);
			Frame8.Controls.Add(chkSSTapeOut);
			Frame8.Controls.Add(Label23);
			Frame8.Controls.Add(Label18);
			Frame8.Controls.Add(Label22);
			Frame8.Controls.Add(chkSSAtt);
			Frame8.Controls.Add(Label21);
			Frame8.Controls.Add(chkSrchLO);
			Frame8.Controls.Add(Label20);
			Frame8.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame8.ForeColor = SystemColors.ControlText;
			Frame8.Location = new Point(283, 13);
			Frame8.Name = "Frame8";
			Frame8.RightToLeft = RightToLeft.No;
			Frame8.Size = new Size(369, 317);
			Frame8.TabIndex = 133;
			Frame8.TabStop = false;
			Frame8.Text = "Service Search Settings (changes are applied immediatley)";
			// 
			// cmbSSHoldTime
			// 
			cmbSSHoldTime.BackColor = SystemColors.Window;
			cmbSSHoldTime.Cursor = Cursors.Default;
			cmbSSHoldTime.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSSHoldTime.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSSHoldTime.ForeColor = SystemColors.WindowText;
			cmbSSHoldTime.Location = new Point(262, 76);
			cmbSSHoldTime.Name = "cmbSSHoldTime";
			cmbSSHoldTime.RightToLeft = RightToLeft.No;
			cmbSSHoldTime.Size = new Size(57, 22);
			cmbSSHoldTime.TabIndex = 98;
			// 
			// cmbSSsystem
			// 
			cmbSSsystem.BackColor = SystemColors.Window;
			cmbSSsystem.Cursor = Cursors.Default;
			cmbSSsystem.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSSsystem.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSSsystem.ForeColor = SystemColors.WindowText;
			cmbSSsystem.Location = new Point(16, 40);
			cmbSSsystem.Name = "cmbSSsystem";
			cmbSSsystem.RightToLeft = RightToLeft.No;
			cmbSSsystem.Size = new Size(153, 22);
			cmbSSsystem.TabIndex = 96;
			// 
			// cmbSSDelayTime
			// 
			cmbSSDelayTime.BackColor = SystemColors.Window;
			cmbSSDelayTime.Cursor = Cursors.Default;
			cmbSSDelayTime.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSSDelayTime.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSSDelayTime.ForeColor = SystemColors.WindowText;
			cmbSSDelayTime.Location = new Point(70, 76);
			cmbSSDelayTime.Name = "cmbSSDelayTime";
			cmbSSDelayTime.RightToLeft = RightToLeft.No;
			cmbSSDelayTime.Size = new Size(65, 22);
			cmbSSDelayTime.TabIndex = 97;
			// 
			// Frame9
			// 
			Frame9.BackColor = SystemColors.Control;
			Frame9.Controls.Add(txtSSPNumTag);
			Frame9.Controls.Add(cmbSSPP25Wait);
			Frame9.Controls.Add(Label44);
			Frame9.Controls.Add(Label33);
			Frame9.Controls.Add(chkSSPDigitalAGC);
			Frame9.Controls.Add(chkSSPAnalogAGC);
			Frame9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame9.ForeColor = SystemColors.ControlText;
			Frame9.Location = new Point(10, 176);
			Frame9.Name = "Frame9";
			Frame9.RightToLeft = RightToLeft.No;
			Frame9.Size = new Size(348, 125);
			Frame9.TabIndex = 135;
			Frame9.TabStop = false;
			Frame9.Text = "XT Options";
			// 
			// txtSSPNumTag
			// 
			txtSSPNumTag.AcceptsReturn = true;
			txtSSPNumTag.BackColor = SystemColors.Window;
			txtSSPNumTag.Cursor = Cursors.IBeam;
			txtSSPNumTag.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtSSPNumTag.ForeColor = SystemColors.WindowText;
			txtSSPNumTag.Location = new Point(193, 19);
			txtSSPNumTag.MaxLength = 0;
			txtSSPNumTag.Name = "txtSSPNumTag";
			txtSSPNumTag.RightToLeft = RightToLeft.No;
			txtSSPNumTag.Size = new Size(57, 20);
			txtSSPNumTag.TabIndex = 397;
			// 
			// cmbSSPP25Wait
			// 
			cmbSSPP25Wait.BackColor = SystemColors.Window;
			cmbSSPP25Wait.Cursor = Cursors.Default;
			cmbSSPP25Wait.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSSPP25Wait.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSSPP25Wait.ForeColor = SystemColors.WindowText;
			cmbSSPP25Wait.Location = new Point(194, 44);
			cmbSSPP25Wait.Name = "cmbSSPP25Wait";
			cmbSSPP25Wait.RightToLeft = RightToLeft.No;
			cmbSSPP25Wait.Size = new Size(57, 22);
			cmbSSPP25Wait.TabIndex = 396;
			// 
			// chkSSPDigitalAGC
			// 
			chkSSPDigitalAGC.AutoSize = true;
			chkSSPDigitalAGC.BackColor = SystemColors.Control;
			chkSSPDigitalAGC.Cursor = Cursors.Default;
			chkSSPDigitalAGC.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSSPDigitalAGC.ForeColor = SystemColors.ControlText;
			chkSSPDigitalAGC.Location = new Point(12, 43);
			chkSSPDigitalAGC.Name = "chkSSPDigitalAGC";
			chkSSPDigitalAGC.RightToLeft = RightToLeft.No;
			chkSSPDigitalAGC.Size = new Size(79, 18);
			chkSSPDigitalAGC.TabIndex = 104;
			chkSSPDigitalAGC.Text = "&Digital AGC";
			chkSSPDigitalAGC.UseVisualStyleBackColor = false;
			// 
			// chkSSPAnalogAGC
			// 
			chkSSPAnalogAGC.AutoSize = true;
			chkSSPAnalogAGC.BackColor = SystemColors.Control;
			chkSSPAnalogAGC.Cursor = Cursors.Default;
			chkSSPAnalogAGC.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSSPAnalogAGC.ForeColor = SystemColors.ControlText;
			chkSSPAnalogAGC.Location = new Point(12, 20);
			chkSSPAnalogAGC.Name = "chkSSPAnalogAGC";
			chkSSPAnalogAGC.RightToLeft = RightToLeft.No;
			chkSSPAnalogAGC.Size = new Size(85, 18);
			chkSSPAnalogAGC.TabIndex = 103;
			chkSSPAnalogAGC.Text = "&Analog AGC";
			chkSSPAnalogAGC.UseVisualStyleBackColor = false;
			// 
			// cmbSSStartupKey
			// 
			cmbSSStartupKey.BackColor = SystemColors.Window;
			cmbSSStartupKey.Cursor = Cursors.Default;
			cmbSSStartupKey.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSSStartupKey.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSSStartupKey.ForeColor = SystemColors.WindowText;
			cmbSSStartupKey.Location = new Point(262, 100);
			cmbSSStartupKey.Name = "cmbSSStartupKey";
			cmbSSStartupKey.RightToLeft = RightToLeft.No;
			cmbSSStartupKey.Size = new Size(57, 22);
			cmbSSStartupKey.TabIndex = 100;
			// 
			// cmbSSQuickKey
			// 
			cmbSSQuickKey.BackColor = SystemColors.Window;
			cmbSSQuickKey.Cursor = Cursors.Default;
			cmbSSQuickKey.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSSQuickKey.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSSQuickKey.ForeColor = SystemColors.WindowText;
			cmbSSQuickKey.Location = new Point(70, 100);
			cmbSSQuickKey.Name = "cmbSSQuickKey";
			cmbSSQuickKey.RightToLeft = RightToLeft.No;
			cmbSSQuickKey.Size = new Size(65, 22);
			cmbSSQuickKey.TabIndex = 99;
			// 
			// chkSSTapeOut
			// 
			chkSSTapeOut.BackColor = SystemColors.Control;
			chkSSTapeOut.Cursor = Cursors.Default;
			chkSSTapeOut.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSSTapeOut.ForeColor = SystemColors.ControlText;
			chkSSTapeOut.Location = new Point(205, 146);
			chkSSTapeOut.Name = "chkSSTapeOut";
			chkSSTapeOut.RightToLeft = RightToLeft.No;
			chkSSTapeOut.Size = new Size(121, 25);
			chkSSTapeOut.TabIndex = 103;
			chkSSTapeOut.Text = "&Enable Tape Out";
			chkSSTapeOut.UseVisualStyleBackColor = false;
			// 
			// Label23
			// 
			Label23.BackColor = SystemColors.Control;
			Label23.Cursor = Cursors.Default;
			Label23.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label23.ForeColor = SystemColors.ControlText;
			Label23.Location = new Point(195, 102);
			Label23.Name = "Label23";
			Label23.RightToLeft = RightToLeft.No;
			Label23.Size = new Size(65, 17);
			Label23.TabIndex = 139;
			Label23.Text = "Startup Key";
			// 
			// Label18
			// 
			Label18.BackColor = SystemColors.Control;
			Label18.Cursor = Cursors.Default;
			Label18.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label18.ForeColor = SystemColors.ControlText;
			Label18.Location = new Point(16, 24);
			Label18.Name = "Label18";
			Label18.RightToLeft = RightToLeft.No;
			Label18.Size = new Size(233, 17);
			Label18.TabIndex = 134;
			Label18.Text = "Choose Which Service Search To Set:";
			// 
			// chkSSAtt
			// 
			chkSSAtt.BackColor = SystemColors.Control;
			chkSSAtt.Cursor = Cursors.Default;
			chkSSAtt.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSSAtt.ForeColor = SystemColors.ControlText;
			chkSSAtt.Location = new Point(102, 146);
			chkSSAtt.Name = "chkSSAtt";
			chkSSAtt.RightToLeft = RightToLeft.No;
			chkSSAtt.Size = new Size(105, 25);
			chkSSAtt.TabIndex = 102;
			chkSSAtt.Text = "Atten&uation";
			chkSSAtt.UseVisualStyleBackColor = false;
			// 
			// Label21
			// 
			Label21.BackColor = SystemColors.Control;
			Label21.Cursor = Cursors.Default;
			Label21.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label21.ForeColor = SystemColors.ControlText;
			Label21.Location = new Point(203, 79);
			Label21.Name = "Label21";
			Label21.RightToLeft = RightToLeft.No;
			Label21.Size = new Size(54, 17);
			Label21.TabIndex = 137;
			Label21.Text = "Hold Time";
			// 
			// chkSrchLO
			// 
			chkSrchLO.BackColor = SystemColors.Control;
			chkSrchLO.Cursor = Cursors.Default;
			chkSrchLO.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSrchLO.ForeColor = Color.FromArgb(192, 0, 0);
			chkSrchLO.Location = new Point(13, 146);
			chkSrchLO.Name = "chkSrchLO";
			chkSrchLO.RightToLeft = RightToLeft.No;
			chkSrchLO.Size = new Size(97, 25);
			chkSrchLO.TabIndex = 101;
			chkSrchLO.Text = "Lockout";
			chkSrchLO.UseVisualStyleBackColor = false;
			// 
			// Label20
			// 
			Label20.AutoSize = true;
			Label20.BackColor = SystemColors.Control;
			Label20.Cursor = Cursors.Default;
			Label20.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label20.ForeColor = SystemColors.ControlText;
			Label20.Location = new Point(8, 80);
			Label20.Name = "Label20";
			Label20.RightToLeft = RightToLeft.No;
			Label20.Size = new Size(59, 14);
			Label20.TabIndex = 136;
			Label20.Text = "Delay Time";
			// 
			// Frame3
			// 
			Frame3.BackColor = SystemColors.Control;
			Frame3.Controls.Add(Label53);
			Frame3.Controls.Add(_cmbSearchKey_5);
			Frame3.Controls.Add(_cmbSearchKey_4);
			Frame3.Controls.Add(_cmbSearchKey_3);
			Frame3.Controls.Add(_cmbSearchKey_2);
			Frame3.Controls.Add(_cmbSearchKey_1);
			Frame3.Controls.Add(_cmbSearchKey_0);
			Frame3.Controls.Add(_Label17_6);
			Frame3.Controls.Add(_Label17_5);
			Frame3.Controls.Add(_Label17_4);
			Frame3.Controls.Add(_Label17_3);
			Frame3.Controls.Add(_Label17_2);
			Frame3.Controls.Add(_Label17_0);
			Frame3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame3.ForeColor = SystemColors.ControlText;
			Frame3.Location = new Point(14, 12);
			Frame3.Name = "Frame3";
			Frame3.RightToLeft = RightToLeft.No;
			Frame3.Size = new Size(249, 318);
			Frame3.TabIndex = 126;
			Frame3.TabStop = false;
			Frame3.Text = "Search Key Assignments";
			// 
			// _cmbSearchKey_5
			// 
			_cmbSearchKey_5.BackColor = SystemColors.Window;
			_cmbSearchKey_5.Cursor = Cursors.Default;
			_cmbSearchKey_5.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSearchKey_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSearchKey_5.ForeColor = SystemColors.WindowText;
			_cmbSearchKey_5.Location = new Point(96, 204);
			_cmbSearchKey_5.Name = "_cmbSearchKey_5";
			_cmbSearchKey_5.RightToLeft = RightToLeft.No;
			_cmbSearchKey_5.Size = new Size(137, 22);
			_cmbSearchKey_5.TabIndex = 95;
			// 
			// _cmbSearchKey_4
			// 
			_cmbSearchKey_4.BackColor = SystemColors.Window;
			_cmbSearchKey_4.Cursor = Cursors.Default;
			_cmbSearchKey_4.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSearchKey_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSearchKey_4.ForeColor = SystemColors.WindowText;
			_cmbSearchKey_4.Location = new Point(96, 171);
			_cmbSearchKey_4.Name = "_cmbSearchKey_4";
			_cmbSearchKey_4.RightToLeft = RightToLeft.No;
			_cmbSearchKey_4.Size = new Size(137, 22);
			_cmbSearchKey_4.TabIndex = 94;
			// 
			// _cmbSearchKey_3
			// 
			_cmbSearchKey_3.BackColor = SystemColors.Window;
			_cmbSearchKey_3.Cursor = Cursors.Default;
			_cmbSearchKey_3.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSearchKey_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSearchKey_3.ForeColor = SystemColors.WindowText;
			_cmbSearchKey_3.Location = new Point(96, 137);
			_cmbSearchKey_3.Name = "_cmbSearchKey_3";
			_cmbSearchKey_3.RightToLeft = RightToLeft.No;
			_cmbSearchKey_3.Size = new Size(137, 22);
			_cmbSearchKey_3.TabIndex = 93;
			// 
			// _cmbSearchKey_2
			// 
			_cmbSearchKey_2.BackColor = SystemColors.Window;
			_cmbSearchKey_2.Cursor = Cursors.Default;
			_cmbSearchKey_2.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSearchKey_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSearchKey_2.ForeColor = SystemColors.WindowText;
			_cmbSearchKey_2.Location = new Point(96, 104);
			_cmbSearchKey_2.Name = "_cmbSearchKey_2";
			_cmbSearchKey_2.RightToLeft = RightToLeft.No;
			_cmbSearchKey_2.Size = new Size(137, 22);
			_cmbSearchKey_2.TabIndex = 92;
			// 
			// _cmbSearchKey_1
			// 
			_cmbSearchKey_1.BackColor = SystemColors.Window;
			_cmbSearchKey_1.Cursor = Cursors.Default;
			_cmbSearchKey_1.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSearchKey_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSearchKey_1.ForeColor = SystemColors.WindowText;
			_cmbSearchKey_1.Location = new Point(96, 70);
			_cmbSearchKey_1.Name = "_cmbSearchKey_1";
			_cmbSearchKey_1.RightToLeft = RightToLeft.No;
			_cmbSearchKey_1.Size = new Size(137, 22);
			_cmbSearchKey_1.TabIndex = 91;
			// 
			// _cmbSearchKey_0
			// 
			_cmbSearchKey_0.BackColor = SystemColors.Window;
			_cmbSearchKey_0.Cursor = Cursors.Default;
			_cmbSearchKey_0.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSearchKey_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSearchKey_0.ForeColor = SystemColors.WindowText;
			_cmbSearchKey_0.Location = new Point(96, 36);
			_cmbSearchKey_0.Name = "_cmbSearchKey_0";
			_cmbSearchKey_0.RightToLeft = RightToLeft.No;
			_cmbSearchKey_0.Size = new Size(137, 22);
			_cmbSearchKey_0.TabIndex = 90;
			// 
			// _Label17_6
			// 
			_Label17_6.BackColor = SystemColors.Control;
			_Label17_6.Cursor = Cursors.Default;
			_Label17_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label17_6.ForeColor = SystemColors.ControlText;
			_Label17_6.Location = new Point(16, 74);
			_Label17_6.Name = "_Label17_6";
			_Label17_6.RightToLeft = RightToLeft.No;
			_Label17_6.Size = new Size(73, 17);
			_Label17_6.TabIndex = 132;
			_Label17_6.Text = "Search Key 2";
			// 
			// _Label17_5
			// 
			_Label17_5.BackColor = SystemColors.Control;
			_Label17_5.Cursor = Cursors.Default;
			_Label17_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label17_5.ForeColor = SystemColors.ControlText;
			_Label17_5.Location = new Point(16, 108);
			_Label17_5.Name = "_Label17_5";
			_Label17_5.RightToLeft = RightToLeft.No;
			_Label17_5.Size = new Size(73, 17);
			_Label17_5.TabIndex = 131;
			_Label17_5.Text = "Search Key 3";
			// 
			// _Label17_4
			// 
			_Label17_4.BackColor = SystemColors.Control;
			_Label17_4.Cursor = Cursors.Default;
			_Label17_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label17_4.ForeColor = SystemColors.ControlText;
			_Label17_4.Location = new Point(16, 141);
			_Label17_4.Name = "_Label17_4";
			_Label17_4.RightToLeft = RightToLeft.No;
			_Label17_4.Size = new Size(73, 17);
			_Label17_4.TabIndex = 130;
			_Label17_4.Text = "Search Key 4";
			// 
			// _Label17_3
			// 
			_Label17_3.BackColor = SystemColors.Control;
			_Label17_3.Cursor = Cursors.Default;
			_Label17_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label17_3.ForeColor = SystemColors.ControlText;
			_Label17_3.Location = new Point(16, 175);
			_Label17_3.Name = "_Label17_3";
			_Label17_3.RightToLeft = RightToLeft.No;
			_Label17_3.Size = new Size(73, 17);
			_Label17_3.TabIndex = 129;
			_Label17_3.Text = "Search Key 5";
			// 
			// _Label17_2
			// 
			_Label17_2.BackColor = SystemColors.Control;
			_Label17_2.Cursor = Cursors.Default;
			_Label17_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label17_2.ForeColor = SystemColors.ControlText;
			_Label17_2.Location = new Point(16, 208);
			_Label17_2.Name = "_Label17_2";
			_Label17_2.RightToLeft = RightToLeft.No;
			_Label17_2.Size = new Size(73, 17);
			_Label17_2.TabIndex = 128;
			_Label17_2.Text = "Search Key 6";
			// 
			// _Label17_0
			// 
			_Label17_0.BackColor = SystemColors.Control;
			_Label17_0.Cursor = Cursors.Default;
			_Label17_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label17_0.ForeColor = SystemColors.ControlText;
			_Label17_0.Location = new Point(16, 40);
			_Label17_0.Name = "_Label17_0";
			_Label17_0.RightToLeft = RightToLeft.No;
			_Label17_0.Size = new Size(73, 17);
			_Label17_0.TabIndex = 127;
			_Label17_0.Text = "Search Key 1";
			// 
			// _optDispMode_TabPage3
			// 
			_optDispMode_TabPage3.Controls.Add(GroupBox2);
			_optDispMode_TabPage3.Controls.Add(Frame7);
			_optDispMode_TabPage3.Location = new Point(4, 22);
			_optDispMode_TabPage3.Name = "_optDispMode_TabPage3";
			_optDispMode_TabPage3.Size = new Size(723, 367);
			_optDispMode_TabPage3.TabIndex = 3;
			_optDispMode_TabPage3.Text = "Frequencies";
			// 
			// GroupBox2
			// 
			GroupBox2.BackColor = SystemColors.Control;
			GroupBox2.Controls.Add(grdGIF);
			GroupBox2.Controls.Add(cmdClearGIF);
			GroupBox2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			GroupBox2.ForeColor = SystemColors.ControlText;
			GroupBox2.Location = new Point(352, 12);
			GroupBox2.Name = "GroupBox2";
			GroupBox2.RightToLeft = RightToLeft.No;
			GroupBox2.Size = new Size(328, 353);
			GroupBox2.TabIndex = 151;
			GroupBox2.TabStop = false;
			GroupBox2.Text = "Global IF Exchange (XT Scanners only)";
			// 
			// grdGIF
			// 
			grdGIF.BackgroundColor = SystemColors.ControlLight;
			grdGIF.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdGIF.Columns.AddRange(new DataGridViewColumn[] { DataGridViewTextBoxColumn1 });
			grdGIF.Location = new Point(11, 21);
			grdGIF.Name = "grdGIF";
			grdGIF.Size = new Size(194, 326);
			grdGIF.TabIndex = 109;
			// 
			// DataGridViewTextBoxColumn1
			// 
			DataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			DataGridViewTextBoxColumn1.HeaderText = "Frequency";
			DataGridViewTextBoxColumn1.MaxInputLength = 10;
			DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			// 
			// cmdClearGIF
			// 
			cmdClearGIF.BackColor = SystemColors.Control;
			cmdClearGIF.Cursor = Cursors.Default;
			cmdClearGIF.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClearGIF.ForeColor = SystemColors.ControlText;
			cmdClearGIF.Location = new Point(215, 22);
			cmdClearGIF.Name = "cmdClearGIF";
			cmdClearGIF.RightToLeft = RightToLeft.No;
			cmdClearGIF.Size = new Size(105, 25);
			cmdClearGIF.TabIndex = 108;
			cmdClearGIF.Text = "Clear &All...";
			cmdClearGIF.UseVisualStyleBackColor = true;
			// 
			// Frame7
			// 
			Frame7.BackColor = SystemColors.Control;
			Frame7.Controls.Add(grdFreqLO);
			Frame7.Controls.Add(cmdClearLOFreq);
			Frame7.Controls.Add(cmdClearLOFreqDup);
			Frame7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame7.ForeColor = SystemColors.ControlText;
			Frame7.Location = new Point(9, 12);
			Frame7.Name = "Frame7";
			Frame7.RightToLeft = RightToLeft.No;
			Frame7.Size = new Size(328, 353);
			Frame7.TabIndex = 150;
			Frame7.TabStop = false;
			Frame7.Text = "Global Frequency Lockouts";
			// 
			// grdFreqLO
			// 
			grdFreqLO.BackgroundColor = SystemColors.ControlLight;
			grdFreqLO.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdFreqLO.Columns.AddRange(new DataGridViewColumn[] { txtFreqLO });
			grdFreqLO.Location = new Point(11, 21);
			grdFreqLO.Name = "grdFreqLO";
			grdFreqLO.Size = new Size(194, 326);
			grdFreqLO.TabIndex = 109;
			// 
			// txtFreqLO
			// 
			txtFreqLO.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			txtFreqLO.HeaderText = "Frequency";
			txtFreqLO.MaxInputLength = 10;
			txtFreqLO.Name = "txtFreqLO";
			// 
			// cmdClearLOFreq
			// 
			cmdClearLOFreq.BackColor = SystemColors.Control;
			cmdClearLOFreq.Cursor = Cursors.Default;
			cmdClearLOFreq.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClearLOFreq.ForeColor = SystemColors.ControlText;
			cmdClearLOFreq.Location = new Point(215, 22);
			cmdClearLOFreq.Name = "cmdClearLOFreq";
			cmdClearLOFreq.RightToLeft = RightToLeft.No;
			cmdClearLOFreq.Size = new Size(105, 25);
			cmdClearLOFreq.TabIndex = 108;
			cmdClearLOFreq.Text = "Clea&r All...";
			cmdClearLOFreq.UseVisualStyleBackColor = true;
			// 
			// cmdClearLOFreqDup
			// 
			cmdClearLOFreqDup.BackColor = SystemColors.Control;
			cmdClearLOFreqDup.Cursor = Cursors.Default;
			cmdClearLOFreqDup.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdClearLOFreqDup.ForeColor = SystemColors.ControlText;
			cmdClearLOFreqDup.Location = new Point(215, 50);
			cmdClearLOFreqDup.Name = "cmdClearLOFreqDup";
			cmdClearLOFreqDup.RightToLeft = RightToLeft.No;
			cmdClearLOFreqDup.Size = new Size(105, 25);
			cmdClearLOFreqDup.TabIndex = 107;
			cmdClearLOFreqDup.Text = "C&lear Duplicate";
			cmdClearLOFreqDup.UseVisualStyleBackColor = true;
			cmdClearLOFreqDup.Visible = false;
			// 
			// _optDispMode_TabPage2
			// 
			_optDispMode_TabPage2.Controls.Add(CheckBox1);
			_optDispMode_TabPage2.Controls.Add(grdCust);
			_optDispMode_TabPage2.Controls.Add(cmdCSDefault);
			_optDispMode_TabPage2.Location = new Point(4, 22);
			_optDispMode_TabPage2.Name = "_optDispMode_TabPage2";
			_optDispMode_TabPage2.Size = new Size(723, 367);
			_optDispMode_TabPage2.TabIndex = 2;
			_optDispMode_TabPage2.Text = "Custom Search";
			// 
			// CheckBox1
			// 
			CheckBox1.AutoSize = true;
			CheckBox1.Location = new Point(10, 297);
			CheckBox1.Name = "CheckBox1";
			CheckBox1.Size = new Size(144, 18);
			CheckBox1.TabIndex = 149;
			CheckBox1.Text = "Show &advanced options";
			CheckBox1.UseVisualStyleBackColor = true;
			// 
			// grdCust
			// 
			grdCust.AllowUserToAddRows = false;
			grdCust.AllowUserToDeleteRows = false;
			grdCust.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.ColumnHeader;
			grdCust.BackgroundColor = SystemColors.ControlLight;
			grdCust.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdCust.Columns.AddRange(new DataGridViewColumn[] { grdCustName, grdCustLowLimit, grdCustHiLimit, grdCustDelay, grdCustLO, grdCustEnabled, grdCustHoldTime, grdCustSS, grdCustAtt, grdCustDataSkip, grdCustCtlChn, grdCustQK, grdCustStartupKey, grdCustModulation, grdCustNumTag, grdCustAGCA, grdCustAGCD, grdCustP25Wait, grdCustTapeOut });
			grdCust.Location = new Point(4, 6);
			grdCust.Name = "grdCust";
			grdCust.RowHeadersVisible = false;
			grdCust.Size = new Size(696, 275);
			grdCust.TabIndex = 148;
			// 
			// grdCustName
			// 
			grdCustName.HeaderText = "Name                       ";
			grdCustName.MaxInputLength = 16;
			grdCustName.Name = "grdCustName";
			grdCustName.Width = 79;
			// 
			// grdCustLowLimit
			// 
			grdCustLowLimit.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewCellStyle2.NullValue = null;
			grdCustLowLimit.DefaultCellStyle = DataGridViewCellStyle2;
			grdCustLowLimit.HeaderText = "Low Limit";
			grdCustLowLimit.MaxInputLength = 9;
			grdCustLowLimit.Name = "grdCustLowLimit";
			grdCustLowLimit.SortMode = DataGridViewColumnSortMode.NotSortable;
			grdCustLowLimit.Width = 53;
			// 
			// grdCustHiLimit
			// 
			grdCustHiLimit.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			grdCustHiLimit.HeaderText = "Hi Limit";
			grdCustHiLimit.MaxInputLength = 9;
			grdCustHiLimit.Name = "grdCustHiLimit";
			grdCustHiLimit.SortMode = DataGridViewColumnSortMode.NotSortable;
			grdCustHiLimit.Width = 42;
			// 
			// grdCustDelay
			// 
			grdCustDelay.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			grdCustDelay.HeaderText = "Delay";
			grdCustDelay.Name = "grdCustDelay";
			grdCustDelay.ToolTipText = "Non XT selects 0-5 Only";
			grdCustDelay.Width = 40;
			// 
			// grdCustLO
			// 
			grdCustLO.HeaderText = "Lockout";
			grdCustLO.Name = "grdCustLO";
			grdCustLO.Width = 51;
			// 
			// grdCustEnabled
			// 
			grdCustEnabled.HeaderText = "Enabled";
			grdCustEnabled.Name = "grdCustEnabled";
			grdCustEnabled.Width = 51;
			// 
			// grdCustHoldTime
			// 
			grdCustHoldTime.HeaderText = "Hold Time";
			grdCustHoldTime.Name = "grdCustHoldTime";
			grdCustHoldTime.Width = 53;
			// 
			// grdCustSS
			// 
			grdCustSS.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
			grdCustSS.DropDownWidth = 50;
			grdCustSS.HeaderText = "Step";
			grdCustSS.Name = "grdCustSS";
			grdCustSS.Width = 60;
			// 
			// grdCustAtt
			// 
			grdCustAtt.HeaderText = "Att";
			grdCustAtt.Name = "grdCustAtt";
			grdCustAtt.Width = 27;
			// 
			// grdCustDataSkip
			// 
			grdCustDataSkip.HeaderText = "Data Skip";
			grdCustDataSkip.Name = "grdCustDataSkip";
			grdCustDataSkip.Width = 52;
			// 
			// grdCustCtlChn
			// 
			grdCustCtlChn.HeaderText = "C-Chan";
			grdCustCtlChn.Name = "grdCustCtlChn";
			grdCustCtlChn.Width = 49;
			// 
			// grdCustQK
			// 
			grdCustQK.HeaderText = "Quick Key";
			grdCustQK.Name = "grdCustQK";
			grdCustQK.Width = 56;
			// 
			// grdCustStartupKey
			// 
			grdCustStartupKey.HeaderText = "Startup Key";
			grdCustStartupKey.Name = "grdCustStartupKey";
			grdCustStartupKey.Width = 63;
			// 
			// grdCustModulation
			// 
			grdCustModulation.HeaderText = "Modulation";
			grdCustModulation.Name = "grdCustModulation";
			grdCustModulation.Width = 64;
			// 
			// grdCustNumTag
			// 
			grdCustNumTag.HeaderText = "Num Tag";
			grdCustNumTag.MaxInputLength = 4;
			grdCustNumTag.Name = "grdCustNumTag";
			grdCustNumTag.Width = 68;
			// 
			// grdCustAGCA
			// 
			grdCustAGCA.HeaderText = "Analog AGC";
			grdCustAGCA.Name = "grdCustAGCA";
			grdCustAGCA.ToolTipText = "396XT Only";
			grdCustAGCA.Width = 65;
			// 
			// grdCustAGCD
			// 
			grdCustAGCD.HeaderText = "Digital AGC";
			grdCustAGCD.Name = "grdCustAGCD";
			grdCustAGCD.ToolTipText = "396XT Only";
			grdCustAGCD.Width = 60;
			// 
			// grdCustP25Wait
			// 
			grdCustP25Wait.HeaderText = "P25 Wait Time";
			grdCustP25Wait.Name = "grdCustP25Wait";
			grdCustP25Wait.ToolTipText = "396XT Only";
			grdCustP25Wait.Width = 72;
			// 
			// grdCustTapeOut
			// 
			grdCustTapeOut.HeaderText = "Rec Out";
			grdCustTapeOut.Name = "grdCustTapeOut";
			grdCustTapeOut.Width = 32;
			// 
			// cmdCSDefault
			// 
			cmdCSDefault.BackColor = SystemColors.Control;
			cmdCSDefault.Cursor = Cursors.Default;
			cmdCSDefault.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCSDefault.ForeColor = SystemColors.ControlText;
			cmdCSDefault.Location = new Point(616, 334);
			cmdCSDefault.Name = "cmdCSDefault";
			cmdCSDefault.RightToLeft = RightToLeft.No;
			cmdCSDefault.Size = new Size(81, 25);
			cmdCSDefault.TabIndex = 16;
			cmdCSDefault.Text = "&Reset...";
			cmdCSDefault.UseVisualStyleBackColor = true;
			// 
			// _optDispMode_TabPage1
			// 
			_optDispMode_TabPage1.Controls.Add(Frame2);
			_optDispMode_TabPage1.Location = new Point(4, 22);
			_optDispMode_TabPage1.Name = "_optDispMode_TabPage1";
			_optDispMode_TabPage1.Size = new Size(723, 367);
			_optDispMode_TabPage1.TabIndex = 1;
			_optDispMode_TabPage1.Text = "Close Call";
			// 
			// Frame2
			// 
			Frame2.BackColor = SystemColors.Control;
			Frame2.Controls.Add(Frame12);
			Frame2.Controls.Add(Frame11);
			Frame2.Controls.Add(Frame10);
			Frame2.Controls.Add(Frame4);
			Frame2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame2.ForeColor = SystemColors.ControlText;
			Frame2.Location = new Point(8, 6);
			Frame2.Name = "Frame2";
			Frame2.RightToLeft = RightToLeft.No;
			Frame2.Size = new Size(673, 337);
			Frame2.TabIndex = 115;
			Frame2.TabStop = false;
			Frame2.Text = "Settings";
			// 
			// Frame12
			// 
			Frame12.BackColor = SystemColors.Control;
			Frame12.Controls.Add(optCCCodeSearch2);
			Frame12.Controls.Add(optCCCodeSearch1);
			Frame12.Controls.Add(optCCCodeSearch0);
			Frame12.Controls.Add(Label30);
			Frame12.Controls.Add(Label52);
			Frame12.Controls.Add(chkCCAGCD);
			Frame12.Controls.Add(chkCCAGCA);
			Frame12.Controls.Add(cmbCCPauseTime);
			Frame12.Controls.Add(cmbCCQuickKey);
			Frame12.Controls.Add(chkCCHits);
			Frame12.Controls.Add(Label3);
			Frame12.Controls.Add(Label26);
			Frame12.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame12.ForeColor = SystemColors.ControlText;
			Frame12.Location = new Point(8, 120);
			Frame12.Name = "Frame12";
			Frame12.RightToLeft = RightToLeft.No;
			Frame12.Size = new Size(201, 212);
			Frame12.TabIndex = 146;
			Frame12.TabStop = false;
			Frame12.Text = "General";
			// 
			// optCCCodeSearch1
			// 
			optCCCodeSearch1.AutoSize = true;
			optCCCodeSearch1.Location = new Point(6, 106);
			optCCCodeSearch1.Name = "optCCCodeSearch1";
			optCCCodeSearch1.Size = new Size(83, 18);
			optCCCodeSearch1.TabIndex = 371;
			optCCCodeSearch1.TabStop = true;
			optCCCodeSearch1.Text = "C&TCSS/DCS";
			optCCCodeSearch1.UseVisualStyleBackColor = true;
			// 
			// optCCCodeSearch0
			// 
			optCCCodeSearch0.AutoSize = true;
			optCCCodeSearch0.Location = new Point(6, 141);
			optCCCodeSearch0.Name = "optCCCodeSearch0";
			optCCCodeSearch0.Size = new Size(41, 18);
			optCCCodeSearch0.TabIndex = 370;
			optCCCodeSearch0.TabStop = true;
			optCCCodeSearch0.Text = "&Off";
			optCCCodeSearch0.UseVisualStyleBackColor = true;
			// 
			// chkCCAGCD
			// 
			chkCCAGCD.AutoSize = true;
			chkCCAGCD.Location = new Point(6, 191);
			chkCCAGCD.Name = "chkCCAGCD";
			chkCCAGCD.Size = new Size(101, 18);
			chkCCAGCD.TabIndex = 154;
			chkCCAGCD.Text = "Use Digi&tal AGC";
			chkCCAGCD.UseVisualStyleBackColor = true;
			// 
			// chkCCAGCA
			// 
			chkCCAGCA.AutoSize = true;
			chkCCAGCA.Location = new Point(6, 172);
			chkCCAGCA.Name = "chkCCAGCA";
			chkCCAGCA.Size = new Size(106, 18);
			chkCCAGCA.TabIndex = 153;
			chkCCAGCA.Text = "Use Analo&g AGC";
			chkCCAGCA.UseVisualStyleBackColor = true;
			// 
			// cmbCCPauseTime
			// 
			cmbCCPauseTime.BackColor = SystemColors.Window;
			cmbCCPauseTime.Cursor = Cursors.Default;
			cmbCCPauseTime.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbCCPauseTime.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCCPauseTime.ForeColor = SystemColors.WindowText;
			cmbCCPauseTime.Location = new Point(96, 17);
			cmbCCPauseTime.Name = "cmbCCPauseTime";
			cmbCCPauseTime.RightToLeft = RightToLeft.No;
			cmbCCPauseTime.Size = new Size(58, 22);
			cmbCCPauseTime.TabIndex = 31;
			// 
			// cmbCCQuickKey
			// 
			cmbCCQuickKey.BackColor = SystemColors.Window;
			cmbCCQuickKey.Cursor = Cursors.Default;
			cmbCCQuickKey.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbCCQuickKey.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCCQuickKey.ForeColor = SystemColors.WindowText;
			cmbCCQuickKey.Location = new Point(96, 45);
			cmbCCQuickKey.Name = "cmbCCQuickKey";
			cmbCCQuickKey.RightToLeft = RightToLeft.No;
			cmbCCQuickKey.Size = new Size(58, 22);
			cmbCCQuickKey.TabIndex = 32;
			// 
			// Label26
			// 
			Label26.BackColor = SystemColors.Control;
			Label26.Cursor = Cursors.Default;
			Label26.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label26.ForeColor = SystemColors.ControlText;
			Label26.Location = new Point(8, 45);
			Label26.Name = "Label26";
			Label26.RightToLeft = RightToLeft.No;
			Label26.Size = new Size(73, 29);
			Label26.TabIndex = 151;
			Label26.Text = "CC Quick Key";
			// 
			// Frame11
			// 
			Frame11.BackColor = SystemColors.Control;
			Frame11.Controls.Add(Label27);
			Frame11.Controls.Add(Label16);
			Frame11.Controls.Add(cmbCCAltCol);
			Frame11.Controls.Add(cmbCCAltPat);
			Frame11.Controls.Add(Label6);
			Frame11.Controls.Add(sldCCVol);
			Frame11.Controls.Add(_optAlertMode_0);
			Frame11.Controls.Add(_optAlertMode_1);
			Frame11.Controls.Add(_optAlertMode_2);
			Frame11.Controls.Add(_optAlertMode_3);
			Frame11.Controls.Add(cmbCloseCallAlertType);
			Frame11.Controls.Add(Label49);
			Frame11.Controls.Add(Label15);
			Frame11.Controls.Add(Label25);
			Frame11.Controls.Add(Label24);
			Frame11.Controls.Add(Label19);
			Frame11.Controls.Add(Label5);
			Frame11.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame11.ForeColor = SystemColors.ControlText;
			Frame11.Location = new Point(216, 16);
			Frame11.Name = "Frame11";
			Frame11.RightToLeft = RightToLeft.No;
			Frame11.Size = new Size(197, 318);
			Frame11.TabIndex = 141;
			Frame11.TabStop = false;
			Frame11.Text = "Alert";
			// 
			// cmbCCAltCol
			// 
			cmbCCAltCol.BackColor = SystemColors.Window;
			cmbCCAltCol.Cursor = Cursors.Default;
			cmbCCAltCol.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbCCAltCol.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCCAltCol.ForeColor = SystemColors.WindowText;
			cmbCCAltCol.Location = new Point(76, 279);
			cmbCCAltCol.Name = "cmbCCAltCol";
			cmbCCAltCol.RightToLeft = RightToLeft.No;
			cmbCCAltCol.Size = new Size(81, 22);
			cmbCCAltCol.TabIndex = 376;
			// 
			// cmbCCAltPat
			// 
			cmbCCAltPat.BackColor = SystemColors.Window;
			cmbCCAltPat.Cursor = Cursors.Default;
			cmbCCAltPat.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbCCAltPat.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCCAltPat.ForeColor = SystemColors.WindowText;
			cmbCCAltPat.Location = new Point(76, 252);
			cmbCCAltPat.Name = "cmbCCAltPat";
			cmbCCAltPat.RightToLeft = RightToLeft.No;
			cmbCCAltPat.Size = new Size(81, 22);
			cmbCCAltPat.TabIndex = 375;
			// 
			// sldCCVol
			// 
			sldCCVol.Location = new Point(37, 62);
			sldCCVol.Maximum = 15;
			sldCCVol.Name = "sldCCVol";
			sldCCVol.Size = new Size(120, 45);
			sldCCVol.TabIndex = 373;
			// 
			// _optAlertMode_0
			// 
			_optAlertMode_0.BackColor = SystemColors.Control;
			_optAlertMode_0.Cursor = Cursors.Default;
			_optAlertMode_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optAlertMode_0.ForeColor = SystemColors.ControlText;
			_optAlertMode_0.Location = new Point(8, 152);
			_optAlertMode_0.Name = "_optAlertMode_0";
			_optAlertMode_0.RightToLeft = RightToLeft.No;
			_optAlertMode_0.Size = new Size(61, 21);
			_optAlertMode_0.TabIndex = 371;
			_optAlertMode_0.TabStop = true;
			_optAlertMode_0.Text = "None";
			_optAlertMode_0.UseVisualStyleBackColor = false;
			// 
			// _optAlertMode_1
			// 
			_optAlertMode_1.BackColor = SystemColors.Control;
			_optAlertMode_1.Cursor = Cursors.Default;
			_optAlertMode_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optAlertMode_1.ForeColor = SystemColors.ControlText;
			_optAlertMode_1.Location = new Point(8, 170);
			_optAlertMode_1.Name = "_optAlertMode_1";
			_optAlertMode_1.RightToLeft = RightToLeft.No;
			_optAlertMode_1.Size = new Size(50, 21);
			_optAlertMode_1.TabIndex = 370;
			_optAlertMode_1.TabStop = true;
			_optAlertMode_1.Text = "Tone";
			_optAlertMode_1.UseVisualStyleBackColor = false;
			// 
			// _optAlertMode_2
			// 
			_optAlertMode_2.BackColor = SystemColors.Control;
			_optAlertMode_2.Cursor = Cursors.Default;
			_optAlertMode_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optAlertMode_2.ForeColor = SystemColors.ControlText;
			_optAlertMode_2.Location = new Point(69, 153);
			_optAlertMode_2.Name = "_optAlertMode_2";
			_optAlertMode_2.RightToLeft = RightToLeft.No;
			_optAlertMode_2.Size = new Size(53, 21);
			_optAlertMode_2.TabIndex = 369;
			_optAlertMode_2.TabStop = true;
			_optAlertMode_2.Text = "Light";
			_optAlertMode_2.UseVisualStyleBackColor = false;
			// 
			// _optAlertMode_3
			// 
			_optAlertMode_3.BackColor = SystemColors.Control;
			_optAlertMode_3.Cursor = Cursors.Default;
			_optAlertMode_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optAlertMode_3.ForeColor = SystemColors.ControlText;
			_optAlertMode_3.Location = new Point(69, 170);
			_optAlertMode_3.Name = "_optAlertMode_3";
			_optAlertMode_3.RightToLeft = RightToLeft.No;
			_optAlertMode_3.Size = new Size(93, 21);
			_optAlertMode_3.TabIndex = 368;
			_optAlertMode_3.TabStop = true;
			_optAlertMode_3.Text = "Tone && Light";
			_optAlertMode_3.UseVisualStyleBackColor = false;
			// 
			// cmbCloseCallAlertType
			// 
			cmbCloseCallAlertType.BackColor = SystemColors.Window;
			cmbCloseCallAlertType.Cursor = Cursors.Default;
			cmbCloseCallAlertType.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbCloseCallAlertType.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCloseCallAlertType.ForeColor = SystemColors.WindowText;
			cmbCloseCallAlertType.Location = new Point(96, 16);
			cmbCloseCallAlertType.Name = "cmbCloseCallAlertType";
			cmbCloseCallAlertType.RightToLeft = RightToLeft.No;
			cmbCloseCallAlertType.Size = new Size(81, 22);
			cmbCloseCallAlertType.TabIndex = 29;
			// 
			// Label49
			// 
			Label49.AutoSize = true;
			Label49.BackColor = SystemColors.Control;
			Label49.Cursor = Cursors.Default;
			Label49.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label49.ForeColor = SystemColors.ControlText;
			Label49.Location = new Point(2, 134);
			Label49.Name = "Label49";
			Label49.RightToLeft = RightToLeft.No;
			Label49.Size = new Size(59, 14);
			Label49.TabIndex = 372;
			Label49.Text = "Alert Mode";
			// 
			// Label25
			// 
			Label25.AutoSize = true;
			Label25.BackColor = SystemColors.Control;
			Label25.Cursor = Cursors.Default;
			Label25.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label25.ForeColor = SystemColors.ControlText;
			Label25.Location = new Point(166, 68);
			Label25.Name = "Label25";
			Label25.RightToLeft = RightToLeft.No;
			Label25.Size = new Size(27, 14);
			Label25.TabIndex = 145;
			Label25.Text = "Max";
			// 
			// Label24
			// 
			Label24.BackColor = SystemColors.Control;
			Label24.Cursor = Cursors.Default;
			Label24.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label24.ForeColor = SystemColors.ControlText;
			Label24.Location = new Point(8, 70);
			Label24.Name = "Label24";
			Label24.RightToLeft = RightToLeft.No;
			Label24.Size = new Size(33, 17);
			Label24.TabIndex = 144;
			Label24.Text = "Auto";
			// 
			// Label19
			// 
			Label19.BackColor = SystemColors.Control;
			Label19.Cursor = Cursors.Default;
			Label19.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label19.ForeColor = SystemColors.ControlText;
			Label19.Location = new Point(63, 49);
			Label19.Name = "Label19";
			Label19.RightToLeft = RightToLeft.No;
			Label19.Size = new Size(75, 17);
			Label19.TabIndex = 143;
			Label19.Text = "Alert Volume";
			// 
			// Label5
			// 
			Label5.BackColor = SystemColors.Control;
			Label5.Cursor = Cursors.Default;
			Label5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label5.ForeColor = SystemColors.ControlText;
			Label5.Location = new Point(8, 16);
			Label5.Name = "Label5";
			Label5.RightToLeft = RightToLeft.No;
			Label5.Size = new Size(60, 32);
			Label5.TabIndex = 142;
			Label5.Text = "Alert Beep (0=OFF):";
			// 
			// Frame10
			// 
			Frame10.BackColor = SystemColors.Control;
			Frame10.Controls.Add(chkCloseCallOverride);
			Frame10.Controls.Add(_optCCMode_2);
			Frame10.Controls.Add(_optCCMode_1);
			Frame10.Controls.Add(_optCCMode_0);
			Frame10.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame10.ForeColor = SystemColors.ControlText;
			Frame10.Location = new Point(8, 16);
			Frame10.Name = "Frame10";
			Frame10.RightToLeft = RightToLeft.No;
			Frame10.Size = new Size(201, 97);
			Frame10.TabIndex = 140;
			Frame10.TabStop = false;
			Frame10.Text = "Mode";
			// 
			// _optCCMode_2
			// 
			_optCCMode_2.BackColor = SystemColors.Control;
			_optCCMode_2.Cursor = Cursors.Default;
			_optCCMode_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optCCMode_2.ForeColor = SystemColors.ControlText;
			_optCCMode_2.Location = new Point(16, 48);
			_optCCMode_2.Name = "_optCCMode_2";
			_optCCMode_2.RightToLeft = RightToLeft.No;
			_optCCMode_2.Size = new Size(127, 17);
			_optCCMode_2.TabIndex = 20;
			_optCCMode_2.TabStop = true;
			_optCCMode_2.Text = "On - Do not Disturb";
			_optCCMode_2.UseVisualStyleBackColor = false;
			// 
			// _optCCMode_1
			// 
			_optCCMode_1.BackColor = SystemColors.Control;
			_optCCMode_1.Cursor = Cursors.Default;
			_optCCMode_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optCCMode_1.ForeColor = SystemColors.ControlText;
			_optCCMode_1.Location = new Point(16, 32);
			_optCCMode_1.Name = "_optCCMode_1";
			_optCCMode_1.RightToLeft = RightToLeft.No;
			_optCCMode_1.Size = new Size(81, 17);
			_optCCMode_1.TabIndex = 19;
			_optCCMode_1.TabStop = true;
			_optCCMode_1.Text = "On - Priority";
			_optCCMode_1.UseVisualStyleBackColor = false;
			// 
			// _optCCMode_0
			// 
			_optCCMode_0.BackColor = SystemColors.Control;
			_optCCMode_0.Cursor = Cursors.Default;
			_optCCMode_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optCCMode_0.ForeColor = SystemColors.ControlText;
			_optCCMode_0.Location = new Point(16, 16);
			_optCCMode_0.Name = "_optCCMode_0";
			_optCCMode_0.RightToLeft = RightToLeft.No;
			_optCCMode_0.Size = new Size(49, 17);
			_optCCMode_0.TabIndex = 18;
			_optCCMode_0.TabStop = true;
			_optCCMode_0.Text = "Off";
			_optCCMode_0.UseVisualStyleBackColor = false;
			// 
			// Frame4
			// 
			Frame4.BackColor = SystemColors.Control;
			Frame4.Controls.Add(_chkCCBand_6);
			Frame4.Controls.Add(_chkCCBand_5);
			Frame4.Controls.Add(_chkCCBand_4);
			Frame4.Controls.Add(_chkCCBand_3);
			Frame4.Controls.Add(_chkCCBand_2);
			Frame4.Controls.Add(_chkCCBand_1);
			Frame4.Controls.Add(_chkCCBand_0);
			Frame4.Controls.Add(Label50);
			Frame4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame4.ForeColor = SystemColors.ControlText;
			Frame4.Location = new Point(420, 16);
			Frame4.Name = "Frame4";
			Frame4.RightToLeft = RightToLeft.No;
			Frame4.Size = new Size(245, 319);
			Frame4.TabIndex = 116;
			Frame4.TabStop = false;
			Frame4.Text = "Close Call Bands";
			// 
			// _chkCCBand_6
			// 
			_chkCCBand_6.BackColor = SystemColors.Control;
			_chkCCBand_6.Checked = true;
			_chkCCBand_6.CheckState = CheckState.Checked;
			_chkCCBand_6.Cursor = Cursors.Default;
			_chkCCBand_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkCCBand_6.ForeColor = SystemColors.ControlText;
			_chkCCBand_6.Location = new Point(12, 164);
			_chkCCBand_6.Name = "_chkCCBand_6";
			_chkCCBand_6.RightToLeft = RightToLeft.No;
			_chkCCBand_6.Size = new Size(201, 17);
			_chkCCBand_6.TabIndex = 27;
			_chkCCBand_6.Text = "800Mhz+      (764-1300Mhz)";
			_chkCCBand_6.UseVisualStyleBackColor = false;
			// 
			// _chkCCBand_5
			// 
			_chkCCBand_5.BackColor = SystemColors.Control;
			_chkCCBand_5.Checked = true;
			_chkCCBand_5.CheckState = CheckState.Checked;
			_chkCCBand_5.Cursor = Cursors.Default;
			_chkCCBand_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkCCBand_5.ForeColor = SystemColors.ControlText;
			_chkCCBand_5.Location = new Point(12, 141);
			_chkCCBand_5.Name = "_chkCCBand_5";
			_chkCCBand_5.RightToLeft = RightToLeft.No;
			_chkCCBand_5.Size = new Size(193, 17);
			_chkCCBand_5.TabIndex = 24;
			_chkCCBand_5.Text = "UHF             (320-512Mhz)";
			_chkCCBand_5.UseVisualStyleBackColor = false;
			// 
			// _chkCCBand_4
			// 
			_chkCCBand_4.BackColor = SystemColors.Control;
			_chkCCBand_4.Checked = true;
			_chkCCBand_4.CheckState = CheckState.Checked;
			_chkCCBand_4.Cursor = Cursors.Default;
			_chkCCBand_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkCCBand_4.ForeColor = SystemColors.ControlText;
			_chkCCBand_4.Location = new Point(12, 119);
			_chkCCBand_4.Name = "_chkCCBand_4";
			_chkCCBand_4.RightToLeft = RightToLeft.No;
			_chkCCBand_4.Size = new Size(197, 17);
			_chkCCBand_4.TabIndex = 26;
			_chkCCBand_4.Text = "VHF High 2  (225-319.95Mhz)";
			_chkCCBand_4.UseVisualStyleBackColor = false;
			// 
			// _chkCCBand_3
			// 
			_chkCCBand_3.BackColor = SystemColors.Control;
			_chkCCBand_3.Checked = true;
			_chkCCBand_3.CheckState = CheckState.Checked;
			_chkCCBand_3.Cursor = Cursors.Default;
			_chkCCBand_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkCCBand_3.ForeColor = SystemColors.ControlText;
			_chkCCBand_3.Location = new Point(12, 96);
			_chkCCBand_3.Name = "_chkCCBand_3";
			_chkCCBand_3.RightToLeft = RightToLeft.No;
			_chkCCBand_3.Size = new Size(213, 17);
			_chkCCBand_3.TabIndex = 23;
			_chkCCBand_3.Text = "VHF High 1  (137 - 224.98Mhz)";
			_chkCCBand_3.UseVisualStyleBackColor = false;
			// 
			// _chkCCBand_2
			// 
			_chkCCBand_2.BackColor = SystemColors.Control;
			_chkCCBand_2.Checked = true;
			_chkCCBand_2.CheckState = CheckState.Checked;
			_chkCCBand_2.Cursor = Cursors.Default;
			_chkCCBand_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkCCBand_2.ForeColor = SystemColors.ControlText;
			_chkCCBand_2.Location = new Point(12, 73);
			_chkCCBand_2.Name = "_chkCCBand_2";
			_chkCCBand_2.RightToLeft = RightToLeft.No;
			_chkCCBand_2.Size = new Size(205, 17);
			_chkCCBand_2.TabIndex = 28;
			_chkCCBand_2.Text = "Air                 (108-136.95Mhz)";
			_chkCCBand_2.UseVisualStyleBackColor = false;
			// 
			// _chkCCBand_1
			// 
			_chkCCBand_1.BackColor = SystemColors.Control;
			_chkCCBand_1.Checked = true;
			_chkCCBand_1.CheckState = CheckState.Checked;
			_chkCCBand_1.Cursor = Cursors.Default;
			_chkCCBand_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkCCBand_1.ForeColor = SystemColors.ControlText;
			_chkCCBand_1.Location = new Point(12, 51);
			_chkCCBand_1.Name = "_chkCCBand_1";
			_chkCCBand_1.RightToLeft = RightToLeft.No;
			_chkCCBand_1.Size = new Size(173, 17);
			_chkCCBand_1.TabIndex = 25;
			_chkCCBand_1.Text = "VHF Low 2   (54-107.9MHz)";
			_chkCCBand_1.UseVisualStyleBackColor = false;
			// 
			// _chkCCBand_0
			// 
			_chkCCBand_0.BackColor = SystemColors.Control;
			_chkCCBand_0.Checked = true;
			_chkCCBand_0.CheckState = CheckState.Checked;
			_chkCCBand_0.Cursor = Cursors.Default;
			_chkCCBand_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkCCBand_0.ForeColor = SystemColors.ControlText;
			_chkCCBand_0.Location = new Point(12, 28);
			_chkCCBand_0.Name = "_chkCCBand_0";
			_chkCCBand_0.RightToLeft = RightToLeft.No;
			_chkCCBand_0.Size = new Size(177, 17);
			_chkCCBand_0.TabIndex = 22;
			_chkCCBand_0.Text = "VHF Low      (25-53.98Mhz)";
			_chkCCBand_0.UseVisualStyleBackColor = false;
			// 
			// Label50
			// 
			Label50.BackColor = SystemColors.Control;
			Label50.Cursor = Cursors.Default;
			Label50.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label50.ForeColor = SystemColors.ControlText;
			Label50.Location = new Point(12, 196);
			Label50.Name = "Label50";
			Label50.RightToLeft = RightToLeft.No;
			Label50.Size = new Size(205, 57);
			Label50.TabIndex = 373;
			Label50.Text = "*VHF Low 2 and VHF High 2 are not applicable to to the BC246T and SC230.  VHF Hig" + "h 2 not available on BC346XT";
			// 
			// _optDispMode_TabPage0
			// 
			_optDispMode_TabPage0.Controls.Add(GroupBox1);
			_optDispMode_TabPage0.Controls.Add(fraBackLight);
			_optDispMode_TabPage0.Controls.Add(frmGeneral);
			_optDispMode_TabPage0.Controls.Add(Frame1);
			_optDispMode_TabPage0.Controls.Add(Frame5);
			_optDispMode_TabPage0.Controls.Add(Frame6);
			_optDispMode_TabPage0.Controls.Add(Frame21);
			_optDispMode_TabPage0.Location = new Point(4, 22);
			_optDispMode_TabPage0.Name = "_optDispMode_TabPage0";
			_optDispMode_TabPage0.Size = new Size(723, 367);
			_optDispMode_TabPage0.TabIndex = 0;
			_optDispMode_TabPage0.Text = "General";
			// 
			// fraBackLight
			// 
			fraBackLight.BackColor = SystemColors.Control;
			fraBackLight.Controls.Add(_optBackLight1_5);
			fraBackLight.Controls.Add(_optBackLight1_4);
			fraBackLight.Controls.Add(_optBackLight1_3);
			fraBackLight.Controls.Add(_optBackLight1_2);
			fraBackLight.Controls.Add(_optBackLight1_1);
			fraBackLight.Controls.Add(_optBackLight1_0);
			fraBackLight.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			fraBackLight.ForeColor = SystemColors.ControlText;
			fraBackLight.Location = new Point(6, 5);
			fraBackLight.Name = "fraBackLight";
			fraBackLight.RightToLeft = RightToLeft.No;
			fraBackLight.Size = new Size(137, 121);
			fraBackLight.TabIndex = 109;
			fraBackLight.TabStop = false;
			fraBackLight.Text = "Backlight Mode (Base)";
			// 
			// _optBackLight1_5
			// 
			_optBackLight1_5.BackColor = SystemColors.Control;
			_optBackLight1_5.Checked = true;
			_optBackLight1_5.Cursor = Cursors.Default;
			_optBackLight1_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optBackLight1_5.ForeColor = SystemColors.ControlText;
			_optBackLight1_5.Location = new Point(16, 96);
			_optBackLight1_5.Name = "_optBackLight1_5";
			_optBackLight1_5.RightToLeft = RightToLeft.No;
			_optBackLight1_5.Size = new Size(73, 17);
			_optBackLight1_5.TabIndex = 40;
			_optBackLight1_5.TabStop = true;
			_optBackLight1_5.Text = "- Polarity";
			_optBackLight1_5.UseVisualStyleBackColor = false;
			// 
			// _optBackLight1_4
			// 
			_optBackLight1_4.BackColor = SystemColors.Control;
			_optBackLight1_4.Cursor = Cursors.Default;
			_optBackLight1_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optBackLight1_4.ForeColor = SystemColors.ControlText;
			_optBackLight1_4.Location = new Point(16, 80);
			_optBackLight1_4.Name = "_optBackLight1_4";
			_optBackLight1_4.RightToLeft = RightToLeft.No;
			_optBackLight1_4.Size = new Size(73, 17);
			_optBackLight1_4.TabIndex = 39;
			_optBackLight1_4.TabStop = true;
			_optBackLight1_4.Text = "+ Polarity";
			_optBackLight1_4.UseVisualStyleBackColor = false;
			// 
			// _optBackLight1_3
			// 
			_optBackLight1_3.BackColor = SystemColors.Control;
			_optBackLight1_3.Cursor = Cursors.Default;
			_optBackLight1_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optBackLight1_3.ForeColor = SystemColors.ControlText;
			_optBackLight1_3.Location = new Point(16, 64);
			_optBackLight1_3.Name = "_optBackLight1_3";
			_optBackLight1_3.RightToLeft = RightToLeft.No;
			_optBackLight1_3.Size = new Size(73, 17);
			_optBackLight1_3.TabIndex = 38;
			_optBackLight1_3.TabStop = true;
			_optBackLight1_3.Text = "High";
			_optBackLight1_3.UseVisualStyleBackColor = false;
			// 
			// _optBackLight1_2
			// 
			_optBackLight1_2.BackColor = SystemColors.Control;
			_optBackLight1_2.Cursor = Cursors.Default;
			_optBackLight1_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optBackLight1_2.ForeColor = SystemColors.ControlText;
			_optBackLight1_2.Location = new Point(16, 48);
			_optBackLight1_2.Name = "_optBackLight1_2";
			_optBackLight1_2.RightToLeft = RightToLeft.No;
			_optBackLight1_2.Size = new Size(73, 17);
			_optBackLight1_2.TabIndex = 37;
			_optBackLight1_2.TabStop = true;
			_optBackLight1_2.Text = "Medium";
			_optBackLight1_2.UseVisualStyleBackColor = false;
			// 
			// _optBackLight1_1
			// 
			_optBackLight1_1.BackColor = SystemColors.Control;
			_optBackLight1_1.Cursor = Cursors.Default;
			_optBackLight1_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optBackLight1_1.ForeColor = SystemColors.ControlText;
			_optBackLight1_1.Location = new Point(16, 32);
			_optBackLight1_1.Name = "_optBackLight1_1";
			_optBackLight1_1.RightToLeft = RightToLeft.No;
			_optBackLight1_1.Size = new Size(73, 17);
			_optBackLight1_1.TabIndex = 36;
			_optBackLight1_1.TabStop = true;
			_optBackLight1_1.Text = "Low";
			_optBackLight1_1.UseVisualStyleBackColor = false;
			// 
			// _optBackLight1_0
			// 
			_optBackLight1_0.BackColor = SystemColors.Control;
			_optBackLight1_0.Cursor = Cursors.Default;
			_optBackLight1_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optBackLight1_0.ForeColor = SystemColors.ControlText;
			_optBackLight1_0.Location = new Point(16, 16);
			_optBackLight1_0.Name = "_optBackLight1_0";
			_optBackLight1_0.RightToLeft = RightToLeft.No;
			_optBackLight1_0.Size = new Size(73, 17);
			_optBackLight1_0.TabIndex = 35;
			_optBackLight1_0.TabStop = true;
			_optBackLight1_0.Text = "Off";
			_optBackLight1_0.UseVisualStyleBackColor = false;
			// 
			// frmGeneral
			// 
			frmGeneral.BackColor = SystemColors.Control;
			frmGeneral.Controls.Add(Label54);
			frmGeneral.Controls.Add(cmbState);
			frmGeneral.Controls.Add(chkBatSave);
			frmGeneral.Controls.Add(_optPriMode_2);
			frmGeneral.Controls.Add(_optPriMode_1);
			frmGeneral.Controls.Add(_optPriMode_0);
			frmGeneral.Controls.Add(Label11);
			frmGeneral.Controls.Add(Label10);
			frmGeneral.Controls.Add(Label9);
			frmGeneral.Controls.Add(Label8);
			frmGeneral.Controls.Add(sldKeyBeep);
			frmGeneral.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			frmGeneral.ForeColor = SystemColors.ControlText;
			frmGeneral.Location = new Point(8, 134);
			frmGeneral.Name = "frmGeneral";
			frmGeneral.RightToLeft = RightToLeft.No;
			frmGeneral.Size = new Size(180, 226);
			frmGeneral.TabIndex = 113;
			frmGeneral.TabStop = false;
			frmGeneral.Text = "General";
			// 
			// _optPriMode_0
			// 
			_optPriMode_0.BackColor = SystemColors.Control;
			_optPriMode_0.Cursor = Cursors.Default;
			_optPriMode_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optPriMode_0.ForeColor = SystemColors.ControlText;
			_optPriMode_0.Location = new Point(7, 97);
			_optPriMode_0.Name = "_optPriMode_0";
			_optPriMode_0.RightToLeft = RightToLeft.No;
			_optPriMode_0.Size = new Size(86, 17);
			_optPriMode_0.TabIndex = 51;
			_optPriMode_0.TabStop = true;
			_optPriMode_0.Text = "Priority OFF";
			_optPriMode_0.UseVisualStyleBackColor = false;
			// 
			// sldKeyBeep
			// 
			sldKeyBeep.Location = new Point(36, 33);
			sldKeyBeep.Maximum = 16;
			sldKeyBeep.Name = "sldKeyBeep";
			sldKeyBeep.Size = new Size(121, 45);
			sldKeyBeep.TabIndex = 121;
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(txtStartupMsg1);
			Frame1.Controls.Add(txtStartUpMsg2);
			Frame1.Controls.Add(txtStartUpMsg4);
			Frame1.Controls.Add(txtStartUpMsg3);
			Frame1.Controls.Add(cmdBlank);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(542, 5);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(177, 121);
			Frame1.TabIndex = 114;
			Frame1.TabStop = false;
			Frame1.Text = "Startup Message";
			// 
			// txtStartupMsg1
			// 
			txtStartupMsg1.AcceptsReturn = true;
			txtStartupMsg1.BackColor = SystemColors.Window;
			txtStartupMsg1.Cursor = Cursors.IBeam;
			txtStartupMsg1.Font = new Font("Courier New", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtStartupMsg1.ForeColor = SystemColors.WindowText;
			txtStartupMsg1.Location = new Point(12, 16);
			txtStartupMsg1.MaxLength = 16;
			txtStartupMsg1.Name = "txtStartupMsg1";
			txtStartupMsg1.RightToLeft = RightToLeft.No;
			txtStartupMsg1.Size = new Size(147, 20);
			txtStartupMsg1.TabIndex = 347;
			txtStartupMsg1.Text = "1234567890123456";
			// 
			// txtStartUpMsg2
			// 
			txtStartUpMsg2.AcceptsReturn = true;
			txtStartUpMsg2.BackColor = SystemColors.Window;
			txtStartUpMsg2.Cursor = Cursors.IBeam;
			txtStartUpMsg2.Font = new Font("Courier New", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtStartUpMsg2.ForeColor = SystemColors.WindowText;
			txtStartUpMsg2.Location = new Point(12, 36);
			txtStartUpMsg2.MaxLength = 16;
			txtStartUpMsg2.Name = "txtStartUpMsg2";
			txtStartUpMsg2.RightToLeft = RightToLeft.No;
			txtStartUpMsg2.Size = new Size(147, 20);
			txtStartUpMsg2.TabIndex = 346;
			// 
			// txtStartUpMsg4
			// 
			txtStartUpMsg4.AcceptsReturn = true;
			txtStartUpMsg4.BackColor = SystemColors.Window;
			txtStartUpMsg4.Cursor = Cursors.IBeam;
			txtStartUpMsg4.Font = new Font("Courier New", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtStartUpMsg4.ForeColor = SystemColors.WindowText;
			txtStartUpMsg4.Location = new Point(12, 76);
			txtStartUpMsg4.MaxLength = 16;
			txtStartUpMsg4.Name = "txtStartUpMsg4";
			txtStartUpMsg4.RightToLeft = RightToLeft.No;
			txtStartUpMsg4.Size = new Size(147, 20);
			txtStartUpMsg4.TabIndex = 345;
			// 
			// txtStartUpMsg3
			// 
			txtStartUpMsg3.AcceptsReturn = true;
			txtStartUpMsg3.BackColor = SystemColors.Window;
			txtStartUpMsg3.Cursor = Cursors.IBeam;
			txtStartUpMsg3.Font = new Font("Courier New", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtStartUpMsg3.ForeColor = SystemColors.WindowText;
			txtStartUpMsg3.Location = new Point(12, 56);
			txtStartUpMsg3.MaxLength = 16;
			txtStartUpMsg3.Name = "txtStartUpMsg3";
			txtStartUpMsg3.RightToLeft = RightToLeft.No;
			txtStartUpMsg3.Size = new Size(147, 20);
			txtStartUpMsg3.TabIndex = 344;
			// 
			// cmdBlank
			// 
			cmdBlank.BackColor = SystemColors.Control;
			cmdBlank.Cursor = Cursors.Default;
			cmdBlank.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdBlank.ForeColor = SystemColors.ControlText;
			cmdBlank.Location = new Point(50, 96);
			cmdBlank.Name = "cmdBlank";
			cmdBlank.RightToLeft = RightToLeft.No;
			cmdBlank.Size = new Size(73, 21);
			cmdBlank.TabIndex = 343;
			cmdBlank.Text = "B&lank";
			cmdBlank.UseVisualStyleBackColor = true;
			// 
			// Frame5
			// 
			Frame5.BackColor = SystemColors.Control;
			Frame5.Controls.Add(optBacklightWhite);
			Frame5.Controls.Add(optBacklightYellow);
			Frame5.Controls.Add(optBacklightMagenta);
			Frame5.Controls.Add(optBacklightBlue);
			Frame5.Controls.Add(optBacklightCyan);
			Frame5.Controls.Add(optBacklightRed);
			Frame5.Controls.Add(optBacklightGreen);
			Frame5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame5.ForeColor = SystemColors.ControlText;
			Frame5.Location = new Point(374, 5);
			Frame5.Name = "Frame5";
			Frame5.RightToLeft = RightToLeft.No;
			Frame5.Size = new Size(166, 121);
			Frame5.TabIndex = 121;
			Frame5.TabStop = false;
			Frame5.Text = "Backlight Colour (996/396XT)";
			// 
			// optBacklightWhite
			// 
			optBacklightWhite.BackColor = SystemColors.Control;
			optBacklightWhite.Cursor = Cursors.Default;
			optBacklightWhite.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optBacklightWhite.ForeColor = Color.Black;
			optBacklightWhite.Location = new Point(11, 62);
			optBacklightWhite.Name = "optBacklightWhite";
			optBacklightWhite.RightToLeft = RightToLeft.No;
			optBacklightWhite.Size = new Size(66, 25);
			optBacklightWhite.TabIndex = 47;
			optBacklightWhite.TabStop = true;
			optBacklightWhite.Text = "White";
			optBacklightWhite.UseVisualStyleBackColor = false;
			// 
			// optBacklightYellow
			// 
			optBacklightYellow.BackColor = SystemColors.Control;
			optBacklightYellow.Cursor = Cursors.Default;
			optBacklightYellow.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optBacklightYellow.ForeColor = Color.Gold;
			optBacklightYellow.Location = new Point(85, 68);
			optBacklightYellow.Name = "optBacklightYellow";
			optBacklightYellow.RightToLeft = RightToLeft.No;
			optBacklightYellow.Size = new Size(67, 25);
			optBacklightYellow.TabIndex = 46;
			optBacklightYellow.TabStop = true;
			optBacklightYellow.Text = "Yellow";
			optBacklightYellow.UseVisualStyleBackColor = false;
			// 
			// optBacklightMagenta
			// 
			optBacklightMagenta.BackColor = SystemColors.Control;
			optBacklightMagenta.Cursor = Cursors.Default;
			optBacklightMagenta.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optBacklightMagenta.ForeColor = Color.Magenta;
			optBacklightMagenta.Location = new Point(11, 85);
			optBacklightMagenta.Name = "optBacklightMagenta";
			optBacklightMagenta.RightToLeft = RightToLeft.No;
			optBacklightMagenta.Size = new Size(75, 25);
			optBacklightMagenta.TabIndex = 45;
			optBacklightMagenta.TabStop = true;
			optBacklightMagenta.Text = "Magenta";
			optBacklightMagenta.UseVisualStyleBackColor = false;
			// 
			// optBacklightBlue
			// 
			optBacklightBlue.BackColor = SystemColors.Control;
			optBacklightBlue.Cursor = Cursors.Default;
			optBacklightBlue.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optBacklightBlue.ForeColor = Color.FromArgb(0, 0, 192);
			optBacklightBlue.Location = new Point(85, 19);
			optBacklightBlue.Name = "optBacklightBlue";
			optBacklightBlue.RightToLeft = RightToLeft.No;
			optBacklightBlue.Size = new Size(52, 25);
			optBacklightBlue.TabIndex = 44;
			optBacklightBlue.TabStop = true;
			optBacklightBlue.Text = "Blue";
			optBacklightBlue.UseVisualStyleBackColor = false;
			// 
			// optBacklightCyan
			// 
			optBacklightCyan.BackColor = SystemColors.Control;
			optBacklightCyan.Cursor = Cursors.Default;
			optBacklightCyan.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optBacklightCyan.ForeColor = Color.Cyan;
			optBacklightCyan.Location = new Point(85, 44);
			optBacklightCyan.Name = "optBacklightCyan";
			optBacklightCyan.RightToLeft = RightToLeft.No;
			optBacklightCyan.Size = new Size(56, 25);
			optBacklightCyan.TabIndex = 43;
			optBacklightCyan.TabStop = true;
			optBacklightCyan.Text = "Cyan";
			optBacklightCyan.UseVisualStyleBackColor = false;
			// 
			// optBacklightRed
			// 
			optBacklightRed.BackColor = SystemColors.Control;
			optBacklightRed.Cursor = Cursors.Default;
			optBacklightRed.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optBacklightRed.ForeColor = Color.FromArgb(255, 128, 0);
			optBacklightRed.Location = new Point(11, 39);
			optBacklightRed.Name = "optBacklightRed";
			optBacklightRed.RightToLeft = RightToLeft.No;
			optBacklightRed.Size = new Size(55, 25);
			optBacklightRed.TabIndex = 42;
			optBacklightRed.TabStop = true;
			optBacklightRed.Text = "Red ";
			optBacklightRed.UseVisualStyleBackColor = false;
			// 
			// optBacklightGreen
			// 
			optBacklightGreen.BackColor = SystemColors.Control;
			optBacklightGreen.Cursor = Cursors.Default;
			optBacklightGreen.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optBacklightGreen.ForeColor = Color.FromArgb(0, 128, 0);
			optBacklightGreen.Location = new Point(11, 16);
			optBacklightGreen.Name = "optBacklightGreen";
			optBacklightGreen.RightToLeft = RightToLeft.No;
			optBacklightGreen.Size = new Size(58, 25);
			optBacklightGreen.TabIndex = 41;
			optBacklightGreen.TabStop = true;
			optBacklightGreen.Text = "Green";
			optBacklightGreen.UseVisualStyleBackColor = false;
			// 
			// Frame6
			// 
			Frame6.BackColor = SystemColors.Control;
			Frame6.Controls.Add(OptMode3);
			Frame6.Controls.Add(optMode2);
			Frame6.Controls.Add(optMode1);
			Frame6.Controls.Add(chkActChanDisp);
			Frame6.Controls.Add(chkLCDFlip);
			Frame6.Controls.Add(Label14);
			Frame6.Controls.Add(Label13);
			Frame6.Controls.Add(Label12);
			Frame6.Controls.Add(sldLCDContrast);
			Frame6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame6.ForeColor = SystemColors.ControlText;
			Frame6.Location = new Point(500, 134);
			Frame6.Name = "Frame6";
			Frame6.RightToLeft = RightToLeft.No;
			Frame6.Size = new Size(217, 226);
			Frame6.TabIndex = 122;
			Frame6.TabStop = false;
			Frame6.Text = "LCD";
			// 
			// Label14
			// 
			Label14.BackColor = SystemColors.Control;
			Label14.Cursor = Cursors.Default;
			Label14.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label14.ForeColor = SystemColors.ControlText;
			Label14.Location = new Point(178, 42);
			Label14.Name = "Label14";
			Label14.RightToLeft = RightToLeft.No;
			Label14.Size = new Size(34, 17);
			Label14.TabIndex = 125;
			Label14.Text = "High";
			// 
			// Label13
			// 
			Label13.BackColor = SystemColors.Control;
			Label13.Cursor = Cursors.Default;
			Label13.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label13.ForeColor = SystemColors.ControlText;
			Label13.Location = new Point(16, 44);
			Label13.Name = "Label13";
			Label13.RightToLeft = RightToLeft.No;
			Label13.Size = new Size(30, 17);
			Label13.TabIndex = 124;
			Label13.Text = "Low";
			// 
			// sldLCDContrast
			// 
			sldLCDContrast.Location = new Point(40, 33);
			sldLCDContrast.Maximum = 15;
			sldLCDContrast.Minimum = 1;
			sldLCDContrast.Name = "sldLCDContrast";
			sldLCDContrast.Size = new Size(147, 45);
			sldLCDContrast.TabIndex = 375;
			sldLCDContrast.Value = 1;
			// 
			// Frame21
			// 
			Frame21.BackColor = SystemColors.Control;
			Frame21.Controls.Add(Label51);
			Frame21.Controls.Add(Label48);
			Frame21.Controls.Add(Label34);
			Frame21.Controls.Add(sldXTBright);
			Frame21.Controls.Add(_optBackLight1_10);
			Frame21.Controls.Add(_optBackLight1_9);
			Frame21.Controls.Add(_optBackLight1_8);
			Frame21.Controls.Add(_optBackLight1_7);
			Frame21.Controls.Add(_optBackLight1_6);
			Frame21.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame21.ForeColor = SystemColors.ControlText;
			Frame21.Location = new Point(149, 5);
			Frame21.Name = "Frame21";
			Frame21.RightToLeft = RightToLeft.No;
			Frame21.Size = new Size(221, 121);
			Frame21.TabIndex = 361;
			Frame21.TabStop = false;
			Frame21.Text = "Backlight Mode (Handheld Only)";
			// 
			// sldXTBright
			// 
			sldXTBright.LargeChange = 1;
			sldXTBright.Location = new Point(133, 34);
			sldXTBright.Maximum = 3;
			sldXTBright.Minimum = 1;
			sldXTBright.Name = "sldXTBright";
			sldXTBright.Size = new Size(57, 45);
			sldXTBright.TabIndex = 367;
			sldXTBright.Value = 1;
			// 
			// _optBackLight1_10
			// 
			_optBackLight1_10.BackColor = SystemColors.Control;
			_optBackLight1_10.Cursor = Cursors.Default;
			_optBackLight1_10.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optBackLight1_10.ForeColor = SystemColors.ControlText;
			_optBackLight1_10.Location = new Point(12, 93);
			_optBackLight1_10.Name = "_optBackLight1_10";
			_optBackLight1_10.RightToLeft = RightToLeft.No;
			_optBackLight1_10.Size = new Size(73, 17);
			_optBackLight1_10.TabIndex = 366;
			_optBackLight1_10.TabStop = true;
			_optBackLight1_10.Text = "Squelch";
			_optBackLight1_10.UseVisualStyleBackColor = false;
			// 
			// _optBackLight1_9
			// 
			_optBackLight1_9.BackColor = SystemColors.Control;
			_optBackLight1_9.Cursor = Cursors.Default;
			_optBackLight1_9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optBackLight1_9.ForeColor = SystemColors.ControlText;
			_optBackLight1_9.Location = new Point(12, 74);
			_optBackLight1_9.Name = "_optBackLight1_9";
			_optBackLight1_9.RightToLeft = RightToLeft.No;
			_optBackLight1_9.Size = new Size(73, 17);
			_optBackLight1_9.TabIndex = 365;
			_optBackLight1_9.TabStop = true;
			_optBackLight1_9.Text = "Keypress";
			_optBackLight1_9.UseVisualStyleBackColor = false;
			// 
			// _optBackLight1_8
			// 
			_optBackLight1_8.BackColor = SystemColors.Control;
			_optBackLight1_8.Cursor = Cursors.Default;
			_optBackLight1_8.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optBackLight1_8.ForeColor = SystemColors.ControlText;
			_optBackLight1_8.Location = new Point(13, 55);
			_optBackLight1_8.Name = "_optBackLight1_8";
			_optBackLight1_8.RightToLeft = RightToLeft.No;
			_optBackLight1_8.Size = new Size(97, 17);
			_optBackLight1_8.TabIndex = 364;
			_optBackLight1_8.TabStop = true;
			_optBackLight1_8.Text = "30 Seconds";
			_optBackLight1_8.UseVisualStyleBackColor = false;
			// 
			// _optBackLight1_7
			// 
			_optBackLight1_7.BackColor = SystemColors.Control;
			_optBackLight1_7.Cursor = Cursors.Default;
			_optBackLight1_7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optBackLight1_7.ForeColor = SystemColors.ControlText;
			_optBackLight1_7.Location = new Point(12, 36);
			_optBackLight1_7.Name = "_optBackLight1_7";
			_optBackLight1_7.RightToLeft = RightToLeft.No;
			_optBackLight1_7.Size = new Size(89, 17);
			_optBackLight1_7.TabIndex = 363;
			_optBackLight1_7.TabStop = true;
			_optBackLight1_7.Text = "10 Seconds";
			_optBackLight1_7.UseVisualStyleBackColor = false;
			// 
			// _optBackLight1_6
			// 
			_optBackLight1_6.BackColor = SystemColors.Control;
			_optBackLight1_6.Cursor = Cursors.Default;
			_optBackLight1_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optBackLight1_6.ForeColor = SystemColors.ControlText;
			_optBackLight1_6.Location = new Point(12, 16);
			_optBackLight1_6.Name = "_optBackLight1_6";
			_optBackLight1_6.RightToLeft = RightToLeft.No;
			_optBackLight1_6.Size = new Size(73, 17);
			_optBackLight1_6.TabIndex = 362;
			_optBackLight1_6.TabStop = true;
			_optBackLight1_6.Text = "Infinite";
			_optBackLight1_6.UseVisualStyleBackColor = false;
			// 
			// optDispMode
			// 
			optDispMode.Controls.Add(_optDispMode_TabPage0);
			optDispMode.Controls.Add(_optDispMode_TabPage1);
			optDispMode.Controls.Add(_optDispMode_TabPage2);
			optDispMode.Controls.Add(_optDispMode_TabPage3);
			optDispMode.Controls.Add(_optDispMode_TabPage4);
			optDispMode.Controls.Add(_optDispMode_TabPage5);
			optDispMode.Controls.Add(_optDispMode_TabPage6);
			optDispMode.Controls.Add(_optDispMode_TabPage7);
			optDispMode.Controls.Add(_optDispMode_TabPage8);
			optDispMode.Controls.Add(_optDispMode_TabPage9);
			optDispMode.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optDispMode.ItemSize = new Size(42, 18);
			optDispMode.Location = new Point(3, 7);
			optDispMode.Name = "optDispMode";
			optDispMode.SelectedIndex = 1;
			optDispMode.Size = new Size(731, 393);
			optDispMode.TabIndex = 0;
			// 
			// cmbState
			// 
			cmbState.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbState.FormattingEnabled = true;
			cmbState.Location = new Point(8, 198);
			cmbState.MaxDropDownItems = 15;
			cmbState.Name = "cmbState";
			cmbState.Size = new Size(160, 22);
			cmbState.TabIndex = 376;
			// 
			// Label54
			// 
			Label54.BackColor = SystemColors.Control;
			Label54.Cursor = Cursors.Default;
			Label54.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label54.ForeColor = SystemColors.ControlText;
			Label54.Location = new Point(6, 176);
			Label54.Name = "Label54";
			Label54.RightToLeft = RightToLeft.No;
			Label54.Size = new Size(164, 17);
			Label54.TabIndex = 377;
			Label54.Text = "Default State (BCT15(X) Only)";
			// 
			// frmRadioPref246
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(736, 444);
			ControlBox = false;
			Controls.Add(Command1);
			Controls.Add(cmdApply);
			Controls.Add(optDispMode);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			HelpButton = true;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 29);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmRadioPref246";
			RightToLeft = RightToLeft.No;
			StartPosition = FormStartPosition.CenterParent;
			Text = "Set Scanner Options";
			GroupBox1.ResumeLayout(false);
			GroupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)Frame22).EndInit();
			((System.ComponentModel.ISupportInitialize)Label1).EndInit();
			((System.ComponentModel.ISupportInitialize)Label17).EndInit();
			((System.ComponentModel.ISupportInitialize)Label42).EndInit();
			((System.ComponentModel.ISupportInitialize)Label45).EndInit();
			((System.ComponentModel.ISupportInitialize)Label46).EndInit();
			((System.ComponentModel.ISupportInitialize)Label47).EndInit();
			((System.ComponentModel.ISupportInitialize)Line1).EndInit();
			((System.ComponentModel.ISupportInitialize)Line2).EndInit();
			((System.ComponentModel.ISupportInitialize)chkBSC).EndInit();
			((System.ComponentModel.ISupportInitialize)chkCCBand).EndInit();
			((System.ComponentModel.ISupportInitialize)chkPref).EndInit();
			((System.ComponentModel.ISupportInitialize)chkWX).EndInit();
			((System.ComponentModel.ISupportInitialize)cmbAGC).EndInit();
			((System.ComponentModel.ISupportInitialize)cmbSearchKey).EndInit();
			((System.ComponentModel.ISupportInitialize)optAlertMode).EndInit();
			((System.ComponentModel.ISupportInitialize)optBackLight1).EndInit();
			((System.ComponentModel.ISupportInitialize)optCCMode).EndInit();
			((System.ComponentModel.ISupportInitialize)optGPSDispMode).EndInit();
			((System.ComponentModel.ISupportInitialize)optPriMode).EndInit();
			((System.ComponentModel.ISupportInitialize)txtBBS).EndInit();
			((System.ComponentModel.ISupportInitialize)txtWX).EndInit();
			_optDispMode_TabPage9.ResumeLayout(false);
			_Frame22_1.ResumeLayout(false);
			_Frame22_1.PerformLayout();
			_Frame22_0.ResumeLayout(false);
			_Frame22_0.PerformLayout();
			Frame16.ResumeLayout(false);
			Frame17.ResumeLayout(false);
			Frame17.PerformLayout();
			_optDispMode_TabPage8.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)grdToneOut).EndInit();
			_optDispMode_TabPage7.ResumeLayout(false);
			Frame15.ResumeLayout(false);
			Frame15.PerformLayout();
			Frame20.ResumeLayout(false);
			_optDispMode_TabPage6.ResumeLayout(false);
			Frame18.ResumeLayout(false);
			Frame18.PerformLayout();
			_optDispMode_TabPage5.ResumeLayout(false);
			Frame14.ResumeLayout(false);
			_optDispMode_TabPage4.ResumeLayout(false);
			Frame8.ResumeLayout(false);
			Frame8.PerformLayout();
			Frame9.ResumeLayout(false);
			Frame9.PerformLayout();
			Frame3.ResumeLayout(false);
			Frame3.PerformLayout();
			_optDispMode_TabPage3.ResumeLayout(false);
			GroupBox2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)grdGIF).EndInit();
			Frame7.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)grdFreqLO).EndInit();
			_optDispMode_TabPage2.ResumeLayout(false);
			_optDispMode_TabPage2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)grdCust).EndInit();
			_optDispMode_TabPage1.ResumeLayout(false);
			Frame2.ResumeLayout(false);
			Frame12.ResumeLayout(false);
			Frame12.PerformLayout();
			Frame11.ResumeLayout(false);
			Frame11.PerformLayout();
			((System.ComponentModel.ISupportInitialize)sldCCVol).EndInit();
			Frame10.ResumeLayout(false);
			Frame4.ResumeLayout(false);
			_optDispMode_TabPage0.ResumeLayout(false);
			fraBackLight.ResumeLayout(false);
			frmGeneral.ResumeLayout(false);
			frmGeneral.PerformLayout();
			((System.ComponentModel.ISupportInitialize)sldKeyBeep).EndInit();
			Frame1.ResumeLayout(false);
			Frame1.PerformLayout();
			Frame5.ResumeLayout(false);
			Frame6.ResumeLayout(false);
			Frame6.PerformLayout();
			((System.ComponentModel.ISupportInitialize)sldLCDContrast).EndInit();
			Frame21.ResumeLayout(false);
			Frame21.PerformLayout();
			((System.ComponentModel.ISupportInitialize)sldXTBright).EndInit();
			optDispMode.ResumeLayout(false);
			Activated += new EventHandler(frmRadioPref246_Activated);
			Load += new EventHandler(frmRadioPref246_Load);
			ResumeLayout(false);

		}
		public TabPage _optDispMode_TabPage9;
		public GroupBox _Frame22_1;
		public ComboBox cmbP25Wait;
		public Label _Label1_5;
		public Label _Label1_9;
		public GroupBox _Frame22_0;
		public CheckBox chkDigitalAGC;
		public CheckBox chkAnalogAGC;
		public ComboBox _cmbAGC_5;
		public ComboBox _cmbAGC_4;
		public ComboBox _cmbAGC_3;
		public ComboBox _cmbAGC_2;
		public ComboBox _cmbAGC_1;
		public ComboBox _cmbAGC_0;
		public Label _Label1_4;
		public Label _Label1_3;
		public Label _Label1_2;
		public Label _Label1_1;
		public Label _Label1_0;
		public GroupBox Frame16;
		public Panel Frame17;
		public RadioButton _optGPSDispMode_0;
		public RadioButton _optGPSDispMode_1;
		public RadioButton _optGPSDispMode_2;
		public RadioButton _optGPSDispMode_3;
		public RadioButton _optGPSDispMode_4;
		public Label Label38;
		public CheckBox chkGPSKM;
		public CheckBox chkGPSTimeFormat;
		public CheckBox chkGPSDMS;
		public ComboBox cmbGPSTimeZone;
		public Label Label39;
		public TabPage _optDispMode_TabPage8;
		internal DataGridView grdToneOut;
		internal DataGridViewTextBoxColumn txtTonName;
		internal DataGridViewTextBoxColumn txtTonFreq;
		internal DataGridViewTextBoxColumn txtTonLowLimit;
		internal DataGridViewTextBoxColumn txtToneHiLimit;
		internal DataGridViewComboBoxColumn cmbTonDelay;
		internal DataGridViewComboBoxColumn cmbTonMod;
		internal DataGridViewComboBoxColumn cmbTonAltTone;
		internal DataGridViewComboBoxColumn cmbTonAltToneLevel;
		internal DataGridViewComboBoxColumn cmbTonAlertColor;
		internal DataGridViewComboBoxColumn cmbAlertFlash;
		internal DataGridViewCheckBoxColumn cmbToneAtt;
		internal DataGridViewCheckBoxColumn cmbTonAGC;
		internal DataGridViewCheckBoxColumn cmbTonRecOut;
		public TabPage _optDispMode_TabPage7;
		public GroupBox Frame15;
		public GroupBox Frame20;
		public Button cmdUSCodes;
		public Button cmdCanuckKodes;
		public Button cmdResetWX;
		public TextBox _txtWX_44;
		public TextBox _txtWX_43;
		public TextBox _txtWX_42;
		public TextBox _txtWX_41;
		public TextBox _txtWX_40;
		public TextBox _txtWX_39;
		public TextBox _txtWX_38;
		public TextBox _txtWX_37;
		public TextBox _txtWX_36;
		public TextBox _txtWX_35;
		public TextBox _txtWX_34;
		public TextBox _txtWX_33;
		public TextBox _txtWX_32;
		public TextBox _txtWX_31;
		public TextBox _txtWX_30;
		public TextBox _txtWX_29;
		public TextBox _txtWX_28;
		public TextBox _txtWX_27;
		public TextBox _txtWX_26;
		public TextBox _txtWX_25;
		public TextBox _txtWX_24;
		public TextBox _txtWX_23;
		public TextBox _txtWX_22;
		public TextBox _txtWX_21;
		public TextBox _txtWX_20;
		public TextBox _txtWX_19;
		public TextBox _txtWX_18;
		public TextBox _txtWX_17;
		public TextBox _txtWX_16;
		public TextBox _txtWX_15;
		public TextBox _txtWX_14;
		public TextBox _txtWX_13;
		public TextBox _txtWX_12;
		public TextBox _txtWX_11;
		public TextBox _txtWX_10;
		public TextBox _txtWX_9;
		public TextBox _txtWX_8;
		public TextBox _txtWX_7;
		public TextBox _txtWX_6;
		public TextBox _txtWX_5;
		public TextBox _txtWX_4;
		public TextBox _txtWX_3;
		public TextBox _txtWX_2;
		public TextBox _txtWX_1;
		public TextBox _txtWX_0;
		public ComboBox cmbWXDelay;
		public CheckBox _chkWX_2;
		public CheckBox _chkWX_1;
		public CheckBox _chkWX_0;
		public Label _Label47_4;
		public Label _Label47_3;
		public Label _Label47_2;
		public Label _Label47_1;
		public Label _Label47_0;
		public Label Label43;
		public Label Delay;
		public TabPage _optDispMode_TabPage6;
		public GroupBox Frame18;
		public CheckBox _chkBSC_6;
		public CheckBox _chkBSC_7;
		public TextBox _txtBBS_19;
		public CheckBox _chkBSC_8;
		public TextBox _txtBBS_18;
		public CheckBox _chkBSC_9;
		public TextBox _txtBBS_17;
		public CheckBox _chkBSC_10;
		public TextBox _txtBBS_16;
		public CheckBox _chkBSC_11;
		public TextBox _txtBBS_15;
		public CheckBox _chkBSC_12;
		public TextBox _txtBBS_14;
		public CheckBox _chkBSC_13;
		public TextBox _txtBBS_13;
		public CheckBox _chkBSC_14;
		public TextBox _txtBBS_12;
		public CheckBox _chkBSC_15;
		public TextBox _txtBBS_11;
		public TextBox _txtBBS_10;
		public TextBox _txtBBS_9;
		public TextBox _txtBBS_8;
		public TextBox _txtBBS_7;
		public TextBox _txtBBS_6;
		public TextBox _txtBBS_5;
		public TextBox _txtBBS_4;
		public TextBox _txtBBS_3;
		public TextBox _txtBBS_2;
		public TextBox _txtBBS_1;
		public TextBox _txtBBS_0;
		public Label _Label42_9;
		public Label _Label42_8;
		public Label _Label42_7;
		public Label _Label42_6;
		public Label _Label42_5;
		public Label _Label42_4;
		public Label _Label42_3;
		public Label _Label42_2;
		public Label _Label42_1;
		public Label _Label42_0;
		public Label Label41;
		public Label Label40;
		public TabPage _optDispMode_TabPage5;
		public GroupBox Frame14;
		public CheckBox _chkBSC_5;
		public CheckBox _chkBSC_0;
		public CheckBox _chkBSC_1;
		public CheckBox _chkBSC_2;
		public CheckBox _chkBSC_3;
		public CheckBox _chkBSC_4;
		public ComboBox cmbSSHold;
		public ComboBox cmbSSModMode;
		public ComboBox cmbSSStep;
		public CheckBox chkCCTapeOut;
		public ComboBox cmbMaxAutoStore;
		public CheckBox chkSSRepeater;
		public CheckBox chkSSDataSkip;
		public CheckBox cmbSSAtt;
		public ComboBox cmbSSDelay;
		public Label Label37;
		public Label Label2;
		public Label Label35;
		public Label Label36;
		public Label Label4;
		public Label Label7;
		public TabPage _optDispMode_TabPage4;
		public GroupBox Frame8;
		public ComboBox cmbSSHoldTime;
		public ComboBox cmbSSsystem;
		public ComboBox cmbSSDelayTime;
		public GroupBox Frame9;
		public TextBox txtSSPNumTag;
		public ComboBox cmbSSPP25Wait;
		public CheckBox chkSSPDigitalAGC;
		public CheckBox chkSSPAnalogAGC;
		public ComboBox cmbSSStartupKey;
		public ComboBox cmbSSQuickKey;
		public CheckBox chkSSTapeOut;
		public Label Label23;
		public Label Label18;
		public CheckBox chkSSAtt;
		public Label Label21;
		public CheckBox chkSrchLO;
		public Label Label20;
		public GroupBox Frame3;
		public ComboBox _cmbSearchKey_5;
		public ComboBox _cmbSearchKey_4;
		public ComboBox _cmbSearchKey_3;
		public ComboBox _cmbSearchKey_2;
		public ComboBox _cmbSearchKey_1;
		public ComboBox _cmbSearchKey_0;
		public Label _Label17_6;
		public Label _Label17_5;
		public Label _Label17_4;
		public Label _Label17_3;
		public Label _Label17_2;
		public Label _Label17_0;
		public TabPage _optDispMode_TabPage3;
		public GroupBox GroupBox2;
		internal DataGridView grdGIF;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;
		public Button cmdClearGIF;
		public GroupBox Frame7;
		internal DataGridView grdFreqLO;
		internal DataGridViewTextBoxColumn txtFreqLO;
		public Button cmdClearLOFreq;
		public Button cmdClearLOFreqDup;
		public TabPage _optDispMode_TabPage2;
		internal CheckBox CheckBox1;
		internal DataGridView grdCust;
		internal DataGridViewTextBoxColumn grdCustName;
		internal DataGridViewTextBoxColumn grdCustLowLimit;
		internal DataGridViewTextBoxColumn grdCustHiLimit;
		internal DataGridViewComboBoxColumn grdCustDelay;
		internal DataGridViewCheckBoxColumn grdCustLO;
		internal DataGridViewCheckBoxColumn grdCustEnabled;
		internal DataGridViewComboBoxColumn grdCustHoldTime;
		internal DataGridViewComboBoxColumn grdCustSS;
		internal DataGridViewCheckBoxColumn grdCustAtt;
		internal DataGridViewCheckBoxColumn grdCustDataSkip;
		internal DataGridViewCheckBoxColumn grdCustCtlChn;
		internal DataGridViewComboBoxColumn grdCustQK;
		internal DataGridViewComboBoxColumn grdCustStartupKey;
		internal DataGridViewComboBoxColumn grdCustModulation;
		internal DataGridViewTextBoxColumn grdCustNumTag;
		internal DataGridViewCheckBoxColumn grdCustAGCA;
		internal DataGridViewCheckBoxColumn grdCustAGCD;
		internal DataGridViewComboBoxColumn grdCustP25Wait;
		internal DataGridViewCheckBoxColumn grdCustTapeOut;
		public Button cmdCSDefault;
		public TabPage _optDispMode_TabPage1;
		public GroupBox Frame2;
		public GroupBox Frame12;
		internal RadioButton optCCCodeSearch2;
		internal RadioButton optCCCodeSearch1;
		internal RadioButton optCCCodeSearch0;
		internal CheckBox chkCCAGCD;
		internal CheckBox chkCCAGCA;
		public ComboBox cmbCCPauseTime;
		public ComboBox cmbCCQuickKey;
		public CheckBox chkCCHits;
		public Label Label26;
		public GroupBox Frame11;
		public ComboBox cmbCCAltCol;
		public ComboBox cmbCCAltPat;
		internal TrackBar sldCCVol;
		public RadioButton _optAlertMode_0;
		public RadioButton _optAlertMode_1;
		public RadioButton _optAlertMode_2;
		public RadioButton _optAlertMode_3;
		public ComboBox cmbCloseCallAlertType;
		public Label Label49;
		public Label Label25;
		public Label Label24;
		public Label Label19;
		public Label Label5;
		public GroupBox Frame10;
		public CheckBox chkCloseCallOverride;
		public RadioButton _optCCMode_2;
		public RadioButton _optCCMode_1;
		public RadioButton _optCCMode_0;
		public GroupBox Frame4;
		public CheckBox _chkCCBand_6;
		public CheckBox _chkCCBand_5;
		public CheckBox _chkCCBand_4;
		public CheckBox _chkCCBand_3;
		public CheckBox _chkCCBand_2;
		public CheckBox _chkCCBand_1;
		public CheckBox _chkCCBand_0;
		public Label Label50;
		public TabPage _optDispMode_TabPage0;
		internal CheckBox chkUnitID;
		internal ComboBox PriIntTime;
		internal ComboBox MaxPriChan;
		internal ComboBox cmbBatChg;
		internal CheckBox chkXTGlobalAtt;
		public RadioButton optXTChanLog2;
		public RadioButton optXTChanLog1;
		public RadioButton optXTChanLog0;
		internal CheckBox chkXTP25LP;
		internal CheckBox chkXTKeySafe;
		internal CheckBox chkXTKeyLock;
		public GroupBox fraBackLight;
		public RadioButton _optBackLight1_5;
		public RadioButton _optBackLight1_4;
		public RadioButton _optBackLight1_3;
		public RadioButton _optBackLight1_2;
		public RadioButton _optBackLight1_1;
		public RadioButton _optBackLight1_0;
		public GroupBox frmGeneral;
		public CheckBox chkBatSave;
		public RadioButton _optPriMode_2;
		public RadioButton _optPriMode_1;
		public RadioButton _optPriMode_0;
		internal TrackBar sldKeyBeep;
		public GroupBox Frame1;
		public TextBox txtStartupMsg1;
		public TextBox txtStartUpMsg2;
		public TextBox txtStartUpMsg4;
		public TextBox txtStartUpMsg3;
		public Button cmdBlank;
		public GroupBox Frame5;
		public RadioButton optBacklightWhite;
		public RadioButton optBacklightYellow;
		public RadioButton optBacklightMagenta;
		public RadioButton optBacklightBlue;
		public RadioButton optBacklightCyan;
		public RadioButton optBacklightRed;
		public RadioButton optBacklightGreen;
		public GroupBox Frame6;
		public RadioButton OptMode3;
		public RadioButton optMode2;
		public RadioButton optMode1;
		public CheckBox chkActChanDisp;
		public CheckBox chkLCDFlip;
		public Label Label14;
		public Label Label13;
		internal TrackBar sldLCDContrast;
		public GroupBox Frame21;
		internal TrackBar sldXTBright;
		public RadioButton _optBackLight1_10;
		public RadioButton _optBackLight1_9;
		public RadioButton _optBackLight1_8;
		public RadioButton _optBackLight1_7;
		public RadioButton _optBackLight1_6;
		public TabControl optDispMode;
		internal ComboBox cmbState;
		#endregion
	}
}