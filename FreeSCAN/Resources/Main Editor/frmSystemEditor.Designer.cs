using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class lblSiteNote
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public lblSiteNote() : base()
		{
			blnBusy = true;
			// This call is required by the Windows Form Designer.
			InitializeComponent();
			blnBusy = false;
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
		public Button cmdAutoCalcBP;
		public GroupBox Frame9;
		public CheckBox chkTrnGPSEnable;
		public Button cmdTrnSiteEditGPS;
		public Label lblTrnRange;
		public Label lblTrnLong;
		public Label lblTrnLat;
		public GroupBox Frame12;
		public TextBox txtTrunkSiteName;
		public ComboBox cmbSiteQK;
		public CheckBox chkTrnSiteLO;
		public ComboBox cmbTrnModMode;
		public CheckBox chkTrnSiteAtt;
		public CheckBox chkControlChanOnly;
		public ComboBox cmbTrnSiteType;
		public ComboBox cmbTrnSiteHoldTime;
		public ComboBox cmbTrnSiteStartupKey;
		public Button _cmdJustTrnSite_2;
		public Button _cmdJustTrnSite_1;
		public Button _cmdJustTrnSite_0;
		public Button _cmdFreeGQK_4;
		public ComboBox _cmbAPCO_2;
		public ComboBox _cmbAPCO_3;
		public TabPage _tabTrunkSite_TabPage0;
		public Button cmdEZGrabTrunk;
		public Button cmdDeleteTrunkFreq;
		public Button cmdNewTrunkFreq;
		public TabPage _tabTrunkSite_TabPage1;
		public Label _Label59_16;
		public TabPage _tabTrunkSite_TabPage2;
		public TabControl tabTrunkSite;
		public ComboBox _cmbSizeCode_7;
		public Button cmdSaveFleetMap;
		public ComboBox cmbFleetMap;
		public ComboBox _cmbSizeCode_6;
		public ComboBox _cmbSizeCode_5;
		public ComboBox _cmbSizeCode_4;
		public ComboBox _cmbSizeCode_3;
		public ComboBox _cmbSizeCode_2;
		public ComboBox _cmbSizeCode_1;
		public ComboBox _cmbSizeCode_0;
		public Label Label26;
		public Label Label31;
		public Label _Label28_2;
		public Label Label30;
		public Label Label29;
		public Label _Label28_13;
		public Label _Label28_12;
		public Label _Label28_11;
		public Label _Label28_10;
		public Label _Label28_9;
		public Label _Label28_1;
		public Label _Label28_0;
		public GroupBox frmFleetMap;
		public ComboBox _cmbAPCO_1;
		public ComboBox _cmbAPCO_0;
		public Button _cmdFreeGQK_2;
		public CheckBox chkDataSkip;
		public CheckBox chkSiteLockedOut;
		public Button _cmdJustCnvSys_0;
		public Button _cmdJustCnvSys_1;
		public Button _cmdJustCnvSys_2;
		public CheckBox _chkQGLCnv_1;
		public CheckBox _chkQGLCnv_2;
		public CheckBox _chkQGLCnv_3;
		public CheckBox _chkQGLCnv_4;
		public CheckBox _chkQGLCnv_5;
		public CheckBox _chkQGLCnv_6;
		public CheckBox _chkQGLCnv_7;
		public CheckBox _chkQGLCnv_8;
		public CheckBox _chkQGLCnv_9;
		public CheckBox _chkQGLCnv_10;
		public RadioButton _optConvTapeOut_2;
		public RadioButton _optConvTapeOut_1;
		public RadioButton _optConvTapeOut_0;
		public GroupBox Frame13;
		public ComboBox cmbConvStartupKey;
		public ComboBox cmbConvDelayTime;
		public ComboBox cmbConvHoldTime;
		public Button cmdSysGPS;
		public CheckBox chkSysGPSEnable;
		public Label _Label27_2;
		public Label _Label59_18;
		public Label _Label59_17;
		public Label lblSysLong;
		public Label lblSysLat;
		public Label lblSysRange;
		public GroupBox Frame3;
		public ComboBox cmbQuickKey;
		public TextBox txtSiteName;
		public Label _Label28_25;
		public Label _Label28_35;
		public Label _Label28_34;
		public Label _Label28_24;
		public GroupBox _frmSiteOptConv_0;
		public ComboBox cmbTrnSysType;
		public Button _cmdJustTrnSys_0;
		public Button _cmdJustTrnSys_1;
		public Button _cmdJustTrnSys_2;
		public CheckBox _chkQGLTrn_10;
		public CheckBox _chkQGLTrn_9;
		public CheckBox _chkQGLTrn_8;
		public CheckBox _chkQGLTrn_7;
		public CheckBox _chkQGLTrn_6;
		public CheckBox _chkQGLTrn_5;
		public CheckBox _chkQGLTrn_4;
		public CheckBox _chkQGLTrn_3;
		public CheckBox _chkQGLTrn_2;
		public CheckBox _chkQGLTrn_1;
		public RadioButton _optTrnRecord_2;
		public RadioButton _optTrnRecord_1;
		public RadioButton _optTrnRecord_0;
		public GroupBox Frame14;
		public RadioButton optIDSearch;
		public RadioButton optIDScan;
		public GroupBox Frame6;
		public ComboBox cmbTrunkSysDelay;
		public TextBox txtTrunkSysName;
		public Button cmdEditFleetMap;
		public RadioButton optEDACSIDDec;
		public RadioButton optEDACSIDAFS;
		public GroupBox Frame8;
		public CheckBox chkMotDigEndCode;
		public ComboBox cmbTrnEmergAlertLevel;
		public ComboBox cmbTrnEmergAlertType;
		public CheckBox chkMotStatusBit;
		public CheckBox chkUseMotEndCode;
		public CheckBox chkICall;
		public Label _Label28_23;
		public Label _Label28_22;
		public GroupBox Frame7;
		public Label lblTGIDStat;
		public Label _Label28_21;
		public GroupBox frmTrunkSys;
		public Button _cmdJustTGIDChan_2;
		public Button _cmdJustTGIDChan_1;
		public Button _cmdJustTGIDChan_0;
		public Button cmdMoveDownTGID;
		public Button cmdMoveUpTGID;
		public Button cmdNewTGID;
		public Button cmdDelTGID;
		public Button cmdEZGrabTGID;
		public Button _cmdFreeGQK_1;
		public Button _cmdJustTGID_2;
		public Button _cmdJustTGID_1;
		public Button _cmdJustTGID_0;
		public ComboBox cmbTGIDGroupQuickkey;
		public TextBox txtTGIDGroupName;
		public CheckBox chkTGIDGroupLockout;
		public Label _Label28_26;
		public GroupBox frmGroupTrunk;
		public Button cmdDeleteConvChan;
		public Button cmdNewConvChannel;
		public Button cmdConvChanMoveUp;
		public Button cmdConvChannelMoveDown;
		public Button cmdConvGrab;
		public Button _cmdJust_0;
		public Button _cmdJust_1;
		public Button _cmdJust_2;
		public Button cmdCnvPicPick;
		public CheckBox chkCnvPic;
		public Button _cmdFreeGQK_0;
		public Button _cmdJustCnvGrp_2;
		public Button _cmdJustCnvGrp_1;
		public Button _cmdJustCnvGrp_0;
		public ComboBox cmbConvGroupQuickKey;
		public TextBox txtConvGroupName;
		public CheckBox chkConvGroupLockout;
		public Label _Label28_37;
		public Label _Label28_41;
		public GroupBox frmGroupConv;
		public ToolStripStatusLabel _StatusBar_Panel1;
		public ToolStripStatusLabel _StatusBar_Panel2;
		public StatusStrip StatusBar;
		public TreeView treeSystems;
		// Public CommonDialogOpen As System.Windows.Forms.OpenFileDialog
		// Public CommonDialogSave As System.Windows.Forms.SaveFileDialog
		// Public CommonDialogColor As System.Windows.Forms.ColorDialog
		public PictureBox imgNull;
		public PictureBox imgLock;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label27;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label28;
		public Microsoft.VisualBasic.Compatibility.VB6.LabelArray Label59;
		public Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray Sep7;
		public Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray chkQGLCnv;
		public Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray chkQGLTrn;
		public Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray cmbAPCO;
		public Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray cmbSizeCode;
		public Microsoft.VisualBasic.Compatibility.VB6.ButtonArray cmdFreeGQK;
		public Microsoft.VisualBasic.Compatibility.VB6.ButtonArray cmdJust;
		public Microsoft.VisualBasic.Compatibility.VB6.ButtonArray cmdJustCnvGrp;
		public Microsoft.VisualBasic.Compatibility.VB6.ButtonArray cmdJustCnvSys;
		public Microsoft.VisualBasic.Compatibility.VB6.ButtonArray cmdJustTGID;
		public Microsoft.VisualBasic.Compatibility.VB6.ButtonArray cmdJustTGIDChan;
		public Microsoft.VisualBasic.Compatibility.VB6.ButtonArray cmdJustTrnSite;
		public Microsoft.VisualBasic.Compatibility.VB6.ButtonArray cmdJustTrnSys;
		public Microsoft.VisualBasic.Compatibility.VB6.ButtonArray cmdToolBar;
		public Microsoft.VisualBasic.Compatibility.VB6.GroupBoxArray frmSiteOptConv;
		public Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray mnuFavArray;
		public Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray mnuLastFile;
		public Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray mnuPopSel;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optConvTapeOut;
		public Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray optTrnRecord;
		public Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray txtAPCOBP;
		public Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray txtAPCOBPStep;
		public ToolStripMenuItem mnuFileNew;
		public ToolStripMenuItem mnuFileOpen;
		public ToolStripMenuItem mnuFileSave;
		public ToolStripMenuItem mnuFileSaveAs;
		public ToolStripMenuItem mnuImportFreeSCAN;
		public ToolStripMenuItem mnuImportMEM;
		public ToolStripMenuItem mnuImportUASD;
		public ToolStripMenuItem mnuImportRadRefConv;
		public ToolStripMenuItem mnuImportRadRefTrunk;
		public ToolStripMenuItem mnuImport;
		public ToolStripMenuItem mnuExportSngSys;
		public ToolStripMenuItem mnuExportAllSys;
		public ToolStripMenuItem mnuExport;
		public ToolStripMenuItem mnuShowStat;
		public ToolStripSeparator Sep11;
		public ToolStripMenuItem mnuFilePrint;
		public ToolStripSeparator Sep12;
		public ToolStripMenuItem _mnuLastFile_0;
		public ToolStripMenuItem _mnuLastFile_1;
		public ToolStripMenuItem _mnuLastFile_2;
		public ToolStripMenuItem _mnuLastFile_3;
		public ToolStripSeparator mnuSep2;
		public ToolStripMenuItem mnuExitSaveChanges;
		public ToolStripMenuItem mnuFile;
		public ToolStripMenuItem mnuDeleteSystem;
		public ToolStripSeparator _Sep7_0;
		public ToolStripMenuItem mnuCutChannel;
		public ToolStripMenuItem mnuCopyChannel;
		public ToolStripMenuItem mnuPasteChannel;
		public ToolStripSeparator sep3;
		public ToolStripMenuItem mnuEditJustChan;
		public ToolStripMenuItem mnuSortByNameAscending;
		public ToolStripMenuItem mnuSortByNameDescending;
		public ToolStripMenuItem mnuSortByName;
		public ToolStripMenuItem mnuSortByFreqAscending;
		public ToolStripMenuItem mnuSortByFreqDescending;
		public ToolStripMenuItem mnuSortByFreq;
		public ToolStripMenuItem mnuSort;
		public ToolStripSeparator mnuSep3;
		public ToolStripMenuItem mnuFind;
		public ToolStripMenuItem mnuProgramming;
		public ToolStripMenuItem mnuEditSysQK;
		public ToolStripMenuItem mnuEditFreqFill;
		public ToolStripMenuItem mnuToolsAutoOpt;
		public ToolStripMenuItem mnuFindDupSystem;
		public ToolStripMenuItem mnuFindDupGlobal;
		public ToolStripMenuItem mnuFindDupGlobalTGID;
		public ToolStripMenuItem mnuDupFind;
		public ToolStripMenuItem mnuToolsChanLockout;
		public ToolStripSeparator mnuToolsScanner;
		public ToolStripMenuItem mnuLockoutAll;
		public ToolStripMenuItem mnuUnlockAll;
		public ToolStripMenuItem mnuTools;
		public ToolStripMenuItem mnuToolsUL;
		public ToolStripMenuItem mnuToolsDL;
		public ToolStripMenuItem mnuToolsControl;
		public ToolStripMenuItem mnuToolsSetup;
		public ToolStripMenuItem mnuScanner;
		public ToolStripMenuItem mnuHighlightSite;
		public ToolStripMenuItem mnuGroupHighlight;
		public ToolStripMenuItem mnuHighlight;
		public ToolStripMenuItem mnuQuickDrawOff;
		public ToolStripMenuItem mnuQuickDrawOn;
		public ToolStripMenuItem mnuQuickDrawAUto;
		public ToolStripMenuItem mnuUseQuickDraw;
		public ToolStripMenuItem mnuShowSysType;
		public ToolStripMenuItem mnuShowQK;
		public ToolStripMenuItem mnuTreeSort;
		public ToolStripMenuItem mnuTree;
		public ToolStripMenuItem mnuFavAdd;
		public ToolStripMenuItem mnuFavOrg;
		public ToolStripSeparator mnuFavSep;
		public ToolStripMenuItem _mnuFavArray_0;
		public ToolStripMenuItem mnuFav;
		public ToolStripMenuItem mnuHelpOnline;
		public ToolStripMenuItem mnuAbout;
		public ToolStripMenuItem mnuCheckUpdate;
		public ToolStripMenuItem mnHelp;
		public MenuStrip MainMenu1;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.

		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			Label _Label28_17;
			Label _Label28_18;
			Label _Label28_6;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(lblSiteNote));
			Label _Label28_5;
			Label _Label28_4;
			Label _Label28_3;
			Label _Label28_38;
			Label _Label28_36;
			Label _Label28_19;
			GroupBox GroupBox1;
			Label Label15;
			Label Label4;
			Label Label16;
			Label Label2;
			GroupBox GroupBox2;
			Label Label6;
			Label Label3;
			Label Label5;
			Label Label13;
			Label Label1;
			Label Label14;
			var DataGridViewCellStyle1 = new DataGridViewCellStyle();
			var DataGridViewCellStyle2 = new DataGridViewCellStyle();
			var DataGridViewCellStyle3 = new DataGridViewCellStyle();
			var DataGridViewCellStyle4 = new DataGridViewCellStyle();
			var DataGridViewCellStyle5 = new DataGridViewCellStyle();
			txtP25NacSearch = new TextBox();
			txtP25NacSearch.KeyPress += new KeyPressEventHandler(txtP25NacSearch_KeyPress);
			txtP25NacSearch.LostFocus += new EventHandler(txtP25NacSearch_LostFocus);
			chkTrnPriScan = new CheckBox();
			chkTrnPriScan.CheckStateChanged += new EventHandler(chkTrnPriScan_CheckStateChanged);
			chkTrnSysProtect = new CheckBox();
			chkTrnSysProtect.CheckStateChanged += new EventHandler(chkTrnSysProtect_CheckStateChanged);
			cmbTrnAltCol = new ComboBox();
			cmbTrnAltCol.SelectedIndexChanged += new EventHandler(cmbTrnAltCol_SelectedIndexChanged);
			cmbTrnAltPat = new ComboBox();
			cmbTrnAltPat.SelectedIndexChanged += new EventHandler(cmbTrnAltPat_SelectedIndexChanged);
			txtTrnNumTag = new TextBox();
			txtTrnNumTag.LostFocus += new EventHandler(txtTrnNumTag_LostFocus);
			chkTrnAGCD = new CheckBox();
			chkTrnAGCD.CheckStateChanged += new EventHandler(chkTrnAGCD_CheckStateChanged);
			chkTrnAGCA = new CheckBox();
			chkTrnAGCA.CheckStateChanged += new EventHandler(chkTrnAGCA_CheckStateChanged);
			cmbCnvP25Wait = new ComboBox();
			cmbCnvP25Wait.SelectedIndexChanged += new EventHandler(cmbCnvP25Wait_SelectedIndexChanged);
			txtCnvNumTag = new TextBox();
			txtCnvNumTag.LostFocus += new EventHandler(txtCnvNumTag_LostFocus);
			chkCnvAGCD = new CheckBox();
			chkCnvAGCD.CheckStateChanged += new EventHandler(chkCnvAGCD_CheckStateChanged);
			chkCnvAGCA = new CheckBox();
			chkCnvAGCA.CheckStateChanged += new EventHandler(chkCnvAGCA_CheckStateChanged);
			lblSiteNote1 = new Label();
			ToolTip1 = new ToolTip(components);
			cmdAutoCalcBP = new Button();
			cmdAutoCalcBP.Click += new EventHandler(cmdAutoCalcBP_Click);
			_cmdJustTrnSite_2 = new Button();
			_cmdJustTrnSite_1 = new Button();
			_cmdJustTrnSite_0 = new Button();
			_cmdJustCnvSys_0 = new Button();
			_cmdJustCnvSys_1 = new Button();
			_cmdJustCnvSys_2 = new Button();
			cmbConvDelayTime = new ComboBox();
			cmbConvDelayTime.SelectedIndexChanged += new EventHandler(cmbConvDelayTime_SelectedIndexChanged);
			cmbConvHoldTime = new ComboBox();
			cmbConvHoldTime.SelectedIndexChanged += new EventHandler(cmbConvHoldTime_SelectedIndexChanged);
			chkMotDigEndCode = new CheckBox();
			chkMotDigEndCode.CheckStateChanged += new EventHandler(chkMotDigEndCode_CheckStateChanged);
			cmdMoveDownTGID = new Button();
			cmdMoveDownTGID.Click += new EventHandler(cmdMoveDownTGID_Click);
			cmdMoveUpTGID = new Button();
			cmdMoveUpTGID.Click += new EventHandler(cmdMoveUpTGID_Click);
			cmdNewTGID = new Button();
			cmdNewTGID.Click += new EventHandler(cmdNewTGID_Click);
			cmdDelTGID = new Button();
			cmdDelTGID.Click += new EventHandler(cmdDelTGID_Click);
			cmdDeleteConvChan = new Button();
			cmdDeleteConvChan.Click += new EventHandler(cmdDeleteConvChan_Click);
			cmdNewConvChannel = new Button();
			cmdNewConvChannel.Click += new EventHandler(cmdNewConvChannel_Click);
			cmdConvChanMoveUp = new Button();
			cmdConvChanMoveUp.Click += new EventHandler(cmdConvChanMoveUp_Click);
			cmdConvChannelMoveDown = new Button();
			cmdConvChannelMoveDown.Click += new EventHandler(cmdConvChannelMoveDown_Click);
			chkCnvPic = new CheckBox();
			chkCnvSysProtect = new CheckBox();
			chkCnvSysProtect.CheckStateChanged += new EventHandler(chkCnvSysProtect_CheckStateChanged);
			cmbTrnSiteHoldTime = new ComboBox();
			cmbTrnSiteHoldTime.SelectedIndexChanged += new EventHandler(cmbTrnSiteHoldTime_SelectedIndexChanged);
			cmbTrnSysQK = new ComboBox();
			cmbTrnSysQK.SelectedIndexChanged += new EventHandler(cmbTrnSysQK_SelectedIndexChanged);
			cmbTrunkSysDelay = new ComboBox();
			cmbTrunkSysDelay.SelectedIndexChanged += new EventHandler(cmbTrunkSysDelay_SelectedIndexChanged);
			cmbConvState = new ComboBox();
			cmbConvState.SelectedIndexChanged += new EventHandler(cmbConvState_SelectedIndexChanged);
			cmbConvStartupKey = new ComboBox();
			cmbConvStartupKey.SelectedIndexChanged += new EventHandler(cmbConvStartupKey_SelectedIndexChanged);
			cmbQuickKey = new ComboBox();
			cmbQuickKey.SelectedIndexChanged += new EventHandler(cmbQuickKey_SelectedIndexChanged);
			_cmdJustTGID_2 = new Button();
			_cmdJustTGID_1 = new Button();
			_cmdJustTGID_0 = new Button();
			_cmdJustTGIDChan_2 = new Button();
			cmbTGIDGroupQuickkey = new ComboBox();
			cmbTGIDGroupQuickkey.SelectedIndexChanged += new EventHandler(cmbTGIDGroupQuickkey_SelectedIndexChanged);
			_cmdJustTGIDChan_1 = new Button();
			_cmdJustTGIDChan_0 = new Button();
			chkSimpleView = new CheckBox();
			chkSimpleView.CheckedChanged += new EventHandler(chkSimpleView_CheckedChanged);
			_cmdJustCnvGrp_2 = new Button();
			_cmdJustCnvGrp_1 = new Button();
			_cmdJustCnvGrp_0 = new Button();
			cmbConvGroupQuickKey = new ComboBox();
			cmbConvGroupQuickKey.SelectedIndexChanged += new EventHandler(cmbConvGroupQuickKey_SelectedIndexChanged);
			_cmdJust_0 = new Button();
			_cmdJust_1 = new Button();
			_cmdJust_2 = new Button();
			tabTrunkSite = new TabControl();
			tabTrunkSite.SelectedIndexChanged += new EventHandler(tabTrunkSite_SelectedIndexChanged);
			_tabTrunkSite_TabPage0 = new TabPage();
			cmbSiteState = new ComboBox();
			cmbSiteState.SelectedIndexChanged += new EventHandler(cmbSiteState_SelectedIndexChanged);
			cmbTrnP25Wait = new ComboBox();
			cmbTrnP25Wait.SelectedIndexChanged += new EventHandler(cmbTrnP25Wait_SelectedIndexChanged);
			Frame9 = new GroupBox();
			grdReband = new DataGridView();
			grdReband.CellValueChanged += new DataGridViewCellEventHandler(grdReband_CellValueChanged);
			grdReband_LowFreq = new DataGridViewTextBoxColumn();
			grdReband_UpperFreq = new DataGridViewTextBoxColumn();
			grdReband_Step = new DataGridViewComboBoxColumn();
			grdReband_Offset = new DataGridViewTextBoxColumn();
			Frame12 = new GroupBox();
			chkTrnGPSEnable = new CheckBox();
			chkTrnGPSEnable.CheckStateChanged += new EventHandler(chkTrnGPSEnable_CheckStateChanged);
			cmdTrnSiteEditGPS = new Button();
			cmdTrnSiteEditGPS.Click += new EventHandler(cmdTrnSiteEditGPS_Click);
			lblTrnRange = new Label();
			lblTrnLong = new Label();
			lblTrnLat = new Label();
			txtTrunkSiteName = new TextBox();
			txtTrunkSiteName.TextChanged += new EventHandler(txtTrunkSiteName_TextChanged);
			cmbSiteQK = new ComboBox();
			cmbSiteQK.SelectedIndexChanged += new EventHandler(cmbSiteQK_SelectedIndexChanged);
			chkTrnSiteLO = new CheckBox();
			chkTrnSiteLO.CheckStateChanged += new EventHandler(chkTrnSiteLO_CheckStateChanged);
			cmbTrnModMode = new ComboBox();
			cmbTrnModMode.SelectedIndexChanged += new EventHandler(cmbTrnModMode_SelectedIndexChanged);
			chkTrnSiteAtt = new CheckBox();
			chkTrnSiteAtt.CheckStateChanged += new EventHandler(chkTrnSiteAtt_CheckStateChanged);
			chkControlChanOnly = new CheckBox();
			chkControlChanOnly.CheckStateChanged += new EventHandler(chkControlChanOnly_CheckStateChanged);
			cmbTrnSiteType = new ComboBox();
			cmbTrnSiteType.SelectedIndexChanged += new EventHandler(cmbTrnSiteType_SelectedIndexChanged);
			cmbTrnSiteStartupKey = new ComboBox();
			cmbTrnSiteStartupKey.SelectedIndexChanged += new EventHandler(cmbTrnSiteStartupKey_SelectedIndexChanged);
			_cmdFreeGQK_4 = new Button();
			_cmbAPCO_2 = new ComboBox();
			_cmbAPCO_3 = new ComboBox();
			_tabTrunkSite_TabPage1 = new TabPage();
			grdTrunkFreq = new DataGridView();
			grdTrunkFreq.CellEndEdit += new DataGridViewCellEventHandler(grdTrunkFreq_CellEndEdit);
			grdTrunkFreq.UserDeletedRow += new DataGridViewRowEventHandler(grdTrunkFreq_UserDeletedRow);
			grdTrunkFreq.CellContentClick += new DataGridViewCellEventHandler(grdTrunkFreq_CellContentClick);
			grdTrunkFreq.Click += new EventHandler(grdTrunkFreq_Click);
			grdTrunkFreq_Freq = new DataGridViewTextBoxColumn();
			grdTrunkFreq_LCN = new DataGridViewTextBoxColumn();
			grdTrunkFreq_LO = new DataGridViewCheckBoxColumn();
			grdTrunkFreq_VolOffset = new DataGridViewComboBoxColumn();
			grdTrunkFreq_NumTag = new DataGridViewTextBoxColumn();
			cmdEZGrabTrunk = new Button();
			cmdEZGrabTrunk.Click += new EventHandler(cmdEZGrabTrunk_Click);
			cmdDeleteTrunkFreq = new Button();
			cmdDeleteTrunkFreq.Click += new EventHandler(cmdDeleteTrunkFreq_Click);
			cmdNewTrunkFreq = new Button();
			cmdNewTrunkFreq.Click += new EventHandler(cmdNewTrunkFreq_Click);
			_tabTrunkSite_TabPage2 = new TabPage();
			grdAPCO = new DataGridView();
			grdAPCO.CellEndEdit += new DataGridViewCellEventHandler(grdAPCO_CellEndEdit);
			grdAPCO_Num = new DataGridViewTextBoxColumn();
			grdAPCOFreq = new DataGridViewTextBoxColumn();
			grdAPCO_Step = new DataGridViewTextBoxColumn();
			_Label59_16 = new Label();
			frmTrunkSys = new GroupBox();
			cmbTrnSysType = new ComboBox();
			cmbTrnSysType.TextChanged += new EventHandler(cmbTrnSysType_TextChanged);
			cmbTrnSysType.SelectedIndexChanged += new EventHandler(cmbTrnSysType_SelectedIndexChanged);
			_cmdJustTrnSys_0 = new Button();
			_cmdJustTrnSys_1 = new Button();
			_cmdJustTrnSys_2 = new Button();
			_chkQGLTrn_10 = new CheckBox();
			_chkQGLTrn_9 = new CheckBox();
			_chkQGLTrn_8 = new CheckBox();
			_chkQGLTrn_7 = new CheckBox();
			_chkQGLTrn_6 = new CheckBox();
			_chkQGLTrn_5 = new CheckBox();
			_chkQGLTrn_4 = new CheckBox();
			_chkQGLTrn_3 = new CheckBox();
			_chkQGLTrn_2 = new CheckBox();
			_chkQGLTrn_1 = new CheckBox();
			Frame14 = new GroupBox();
			_optTrnRecord_2 = new RadioButton();
			_optTrnRecord_1 = new RadioButton();
			_optTrnRecord_0 = new RadioButton();
			Frame6 = new GroupBox();
			optIDSearch = new RadioButton();
			optIDSearch.CheckedChanged += new EventHandler(optIDSearch_CheckedChanged);
			optIDScan = new RadioButton();
			optIDScan.CheckedChanged += new EventHandler(optIDScan_CheckedChanged);
			txtTrunkSysName = new TextBox();
			txtTrunkSysName.TextChanged += new EventHandler(txtTrunkSysName_TextChanged);
			cmdEditFleetMap = new Button();
			cmdEditFleetMap.Click += new EventHandler(cmdEditFleetMap_Click);
			Frame8 = new GroupBox();
			optEDACSIDDec = new RadioButton();
			optEDACSIDDec.CheckedChanged += new EventHandler(optEDACSIDDec_CheckedChanged);
			optEDACSIDAFS = new RadioButton();
			optEDACSIDAFS.CheckedChanged += new EventHandler(optEDACSIDAFS_CheckedChanged);
			Frame7 = new GroupBox();
			cmbTrnEmergAlertLevel = new ComboBox();
			cmbTrnEmergAlertLevel.SelectedIndexChanged += new EventHandler(cmbTrnEmergAlertLevel_SelectedIndexChanged);
			cmbTrnEmergAlertType = new ComboBox();
			cmbTrnEmergAlertType.SelectedIndexChanged += new EventHandler(cmbTrnEmergAlertType_SelectedIndexChanged);
			chkMotStatusBit = new CheckBox();
			chkMotStatusBit.CheckStateChanged += new EventHandler(chkMotStatusBit_CheckStateChanged);
			chkUseMotEndCode = new CheckBox();
			chkUseMotEndCode.CheckStateChanged += new EventHandler(chkUseMotEndCode_CheckStateChanged);
			chkICall = new CheckBox();
			chkICall.CheckStateChanged += new EventHandler(chkICall_CheckStateChanged);
			_Label28_23 = new Label();
			_Label28_22 = new Label();
			lblTGIDStat = new Label();
			_Label28_21 = new Label();
			_frmSiteOptConv_0 = new GroupBox();
			_cmbAPCO_1 = new ComboBox();
			_cmbAPCO_0 = new ComboBox();
			_cmdFreeGQK_2 = new Button();
			chkDataSkip = new CheckBox();
			chkDataSkip.CheckStateChanged += new EventHandler(chkDataSkip_CheckStateChanged);
			chkSiteLockedOut = new CheckBox();
			chkSiteLockedOut.CheckStateChanged += new EventHandler(chkSiteLockedOut_CheckStateChanged);
			_chkQGLCnv_1 = new CheckBox();
			_chkQGLCnv_2 = new CheckBox();
			_chkQGLCnv_3 = new CheckBox();
			_chkQGLCnv_4 = new CheckBox();
			_chkQGLCnv_5 = new CheckBox();
			_chkQGLCnv_6 = new CheckBox();
			_chkQGLCnv_7 = new CheckBox();
			_chkQGLCnv_8 = new CheckBox();
			_chkQGLCnv_9 = new CheckBox();
			_chkQGLCnv_10 = new CheckBox();
			Frame13 = new GroupBox();
			_optConvTapeOut_2 = new RadioButton();
			_optConvTapeOut_1 = new RadioButton();
			_optConvTapeOut_0 = new RadioButton();
			Frame3 = new GroupBox();
			cmdSysGPS = new Button();
			cmdSysGPS.Click += new EventHandler(cmdSysGPS_Click);
			chkSysGPSEnable = new CheckBox();
			chkSysGPSEnable.CheckStateChanged += new EventHandler(chkSysGPSEnable_CheckStateChanged);
			_Label27_2 = new Label();
			_Label59_18 = new Label();
			_Label59_17 = new Label();
			lblSysLong = new Label();
			lblSysLat = new Label();
			lblSysRange = new Label();
			txtSiteName = new TextBox();
			txtSiteName.TextChanged += new EventHandler(txtSiteName_TextChanged);
			_Label28_25 = new Label();
			_Label28_35 = new Label();
			_Label28_34 = new Label();
			_Label28_24 = new Label();
			frmFleetMap = new GroupBox();
			_cmbSizeCode_7 = new ComboBox();
			cmdSaveFleetMap = new Button();
			cmdSaveFleetMap.Click += new EventHandler(cmdSaveFleetMap_Click);
			cmbFleetMap = new ComboBox();
			_cmbSizeCode_6 = new ComboBox();
			_cmbSizeCode_5 = new ComboBox();
			_cmbSizeCode_4 = new ComboBox();
			_cmbSizeCode_3 = new ComboBox();
			_cmbSizeCode_2 = new ComboBox();
			_cmbSizeCode_1 = new ComboBox();
			_cmbSizeCode_0 = new ComboBox();
			Label26 = new Label();
			Label31 = new Label();
			_Label28_2 = new Label();
			Label30 = new Label();
			Label29 = new Label();
			_Label28_13 = new Label();
			_Label28_12 = new Label();
			_Label28_11 = new Label();
			_Label28_10 = new Label();
			_Label28_9 = new Label();
			_Label28_1 = new Label();
			_Label28_0 = new Label();
			frmGroupTrunk = new GroupBox();
			_cmdFreeGQK_1 = new Button();
			GroupBox3 = new GroupBox();
			cmdTGIDGpsEdit = new Button();
			cmdTGIDGpsEdit.Click += new EventHandler(cmdTGIDGpsEdit_Click);
			chkTGIDGpsEnabled = new CheckBox();
			chkTGIDGpsEnabled.CheckedChanged += new EventHandler(chkTGIDGpsEnabled_CheckedChanged);
			Label7 = new Label();
			Label8 = new Label();
			Label9 = new Label();
			lblTGIDLong = new Label();
			lblTGIDLat = new Label();
			lblTGIDRange = new Label();
			chkTGIDSimpleView = new CheckBox();
			chkTGIDSimpleView.Click += new EventHandler(chkTGIDSimpleView_Click);
			grdTGID = new DataGridView();
			grdTGID.CellClick += new DataGridViewCellEventHandler(grdTGID_CellClick);
			grdTGID.Click += new EventHandler(grdTGID_Click);
			grdTGID.CurrentCellChanged += new EventHandler(grdTGID_CurrentCellChanged);
			grdTGID.CellValueChanged += new DataGridViewCellEventHandler(grdTGID_CellValueChanged);
			txtTGID = new DataGridViewTextBoxColumn();
			colTGID = new DataGridViewTextBoxColumn();
			colLO = new DataGridViewCheckBoxColumn();
			colTGIDPri = new DataGridViewCheckBoxColumn();
			cmbTGIDAlertTone = new DataGridViewComboBoxColumn();
			cmbTGIDAlertLevel = new DataGridViewComboBoxColumn();
			grdTGID_AltColor = new DataGridViewComboBoxColumn();
			grdTGID_AltPat = new DataGridViewComboBoxColumn();
			grdTGID_VolOffset = new DataGridViewComboBoxColumn();
			cmbTGIDAudioType = new DataGridViewComboBoxColumn();
			grdTGID_NumTag = new DataGridViewTextBoxColumn();
			colTapeOut = new DataGridViewCheckBoxColumn();
			txtTGIDComment = new DataGridViewTextBoxColumn();
			txtTGIDGroupName = new TextBox();
			txtTGIDGroupName.TextChanged += new EventHandler(txtTGIDGroupName_TextChanged);
			chkTGIDGroupLockout = new CheckBox();
			chkTGIDGroupLockout.CheckStateChanged += new EventHandler(chkTGIDGroupLockout_CheckStateChanged);
			_Label28_26 = new Label();
			cmdEZGrabTGID = new Button();
			cmdEZGrabTGID.Click += new EventHandler(cmdEZGrabTGID_Click);
			frmGroupConv = new GroupBox();
			GroupBox4 = new GroupBox();
			cmdCnvGrpGPSEdit = new Button();
			cmdCnvGrpGPSEdit.Click += new EventHandler(cmdCnvGrpGPSEdit_Click);
			chkCnvGrpGPS = new CheckBox();
			chkCnvGrpGPS.CheckedChanged += new EventHandler(chkCnvGrpGPS_CheckedChanged);
			Label10 = new Label();
			Label11 = new Label();
			Label12 = new Label();
			lblCnvGrpLong = new Label();
			lblCnvGrpLat = new Label();
			lblCnvGrpRange = new Label();
			_cmdFreeGQK_0 = new Button();
			grdConvChan = new DataGridView();
			grdConvChan.CellClick += new DataGridViewCellEventHandler(grdConvChan_CellClick);
			grdConvChan.CellValueChanged += new DataGridViewCellEventHandler(grdConvChan_CellValueChanged);
			grdConvChan_Display = new DataGridViewTextBoxColumn();
			grdConvChan_Freq = new DataGridViewTextBoxColumn();
			grdConvChan_LO = new DataGridViewCheckBoxColumn();
			grdConvChan_Tone = new DataGridViewComboBoxColumn();
			grdConvChan_ToneLO = new DataGridViewCheckBoxColumn();
			grdConvChan_Att = new DataGridViewCheckBoxColumn();
			grdConvChan_Pri = new DataGridViewCheckBoxColumn();
			grdConvChan_Step = new DataGridViewComboBoxColumn();
			grdCOnvChan_MOD = new DataGridViewComboBoxColumn();
			grdConvChan_NAC = new DataGridViewTextBoxColumn();
			grdConvChan_AudioType = new DataGridViewComboBoxColumn();
			grdConvChan_AltTone = new DataGridViewComboBoxColumn();
			grdConvChan_AltLevel = new DataGridViewComboBoxColumn();
			grdConvChan_AltColor = new DataGridViewComboBoxColumn();
			grdConvChan_AltPattern = new DataGridViewComboBoxColumn();
			grdConvChan_VolOffset = new DataGridViewComboBoxColumn();
			grdConvChan_NumTag = new DataGridViewTextBoxColumn();
			grdConvChan_RecOut = new DataGridViewCheckBoxColumn();
			grdConvChan_Comment = new DataGridViewTextBoxColumn();
			txtConvGroupName = new TextBox();
			txtConvGroupName.TextChanged += new EventHandler(txtConvGroupName_TextChanged);
			txtConvGroupName.Leave += new EventHandler(txtConvGroupName_Leave);
			chkConvGroupLockout = new CheckBox();
			chkConvGroupLockout.CheckStateChanged += new EventHandler(chkConvGroupLockout_CheckStateChanged);
			_Label28_37 = new Label();
			cmdConvGrab = new Button();
			cmdConvGrab.Click += new EventHandler(cmdConvGrab_Click);
			cmdCnvPicPick = new Button();
			_Label28_41 = new Label();
			StatusBar = new StatusStrip();
			_StatusBar_Panel1 = new ToolStripStatusLabel();
			_StatusBar_Panel2 = new ToolStripStatusLabel();
			treeSystems = new TreeView();
			treeSystems.AfterLabelEdit += new NodeLabelEditEventHandler(treeSystems_AfterLabelEdit);
			treeSystems.AfterSelect += new TreeViewEventHandler(treeSystems_AfterSelect);
			treeSystems.DragDrop += new DragEventHandler(treeSystems_DragDrop);
			treeSystems.DragEnter += new DragEventHandler(treeSystems_DragEnter);
			treeSystems.ItemDrag += new ItemDragEventHandler(treeSystems_ItemDrag);
			treeSystems.MouseClick += new MouseEventHandler(treeSystems_MouseClick);
			treeSystems.MouseDown += new MouseEventHandler(treeSystems_MouseDown);
			mnuPopUpCon = new ContextMenuStrip(components);
			mnuPopUpCon.Closed += new ToolStripDropDownClosedEventHandler(mnuPopUpCon_Closed);
			mnuPopUpCon_ObjName = new ToolStripMenuItem();
			mnuPopUpCon_Sep1 = new ToolStripSeparator();
			mnuPopUpCon_NewSys = new ToolStripMenuItem();
			mnuPopUpCon_NewSite = new ToolStripMenuItem();
			mnuPopUpCon_NewGroup = new ToolStripMenuItem();
			mnuPopUpCon_Sep2 = new ToolStripSeparator();
			mnuPopUpCon_Cut = new ToolStripMenuItem();
			mnuPopUpCon_Cut.Click += new EventHandler(mnuPopUpCon_Cut_Click);
			mnuPopUpCon_Copy = new ToolStripMenuItem();
			mnuPopUpCon_Copy.Click += new EventHandler(mnuPopUpCon_Copy_Click);
			mnuPopUpCon_Paste = new ToolStripMenuItem();
			mnuPopUpCon_Paste.Click += new EventHandler(mnuPopUpCon_Paste_Click);
			mnuPopUpCon_Delete = new ToolStripMenuItem();
			mnuPopUpCon_Delete.Click += new EventHandler(mnuPopUpCon_Delete_Click);
			imgNull = new PictureBox();
			imgLock = new PictureBox();
			Label27 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Label28 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Label59 = new Microsoft.VisualBasic.Compatibility.VB6.LabelArray(components);
			Sep7 = new Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray(components);
			chkQGLCnv = new Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray(components);
			chkQGLCnv.CheckStateChanged += new EventHandler(chkQGLCnv_CheckStateChanged);
			chkQGLTrn = new Microsoft.VisualBasic.Compatibility.VB6.CheckBoxArray(components);
			chkQGLTrn.CheckStateChanged += new EventHandler(chkQGLTrn_CheckStateChanged);
			cmbAPCO = new Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray(components);
			cmbAPCO.SelectedIndexChanged += new EventHandler(cmbAPCO_SelectedIndexChanged);
			cmbSizeCode = new Microsoft.VisualBasic.Compatibility.VB6.ComboBoxArray(components);
			cmdFreeGQK = new Microsoft.VisualBasic.Compatibility.VB6.ButtonArray(components);
			cmdFreeGQK.Click += new EventHandler(cmdFreegQK_Click);
			cmdJust = new Microsoft.VisualBasic.Compatibility.VB6.ButtonArray(components);
			cmdJust.Click += new EventHandler(cmdJust_Click);
			cmdJustCnvGrp = new Microsoft.VisualBasic.Compatibility.VB6.ButtonArray(components);
			cmdJustCnvGrp.Click += new EventHandler(cmdJustCnvGrp_Click);
			cmdJustCnvSys = new Microsoft.VisualBasic.Compatibility.VB6.ButtonArray(components);
			cmdJustCnvSys.Click += new EventHandler(cmdJustCnvSys_Click);
			cmdJustTGID = new Microsoft.VisualBasic.Compatibility.VB6.ButtonArray(components);
			cmdJustTGID.Click += new EventHandler(cmdJustTGID_Click);
			cmdJustTGIDChan = new Microsoft.VisualBasic.Compatibility.VB6.ButtonArray(components);
			cmdJustTGIDChan.Click += new EventHandler(cmdJustTGIDChan_Click);
			cmdJustTrnSite = new Microsoft.VisualBasic.Compatibility.VB6.ButtonArray(components);
			cmdJustTrnSite.Click += new EventHandler(cmdJustTrnSite_Click);
			cmdJustTrnSys = new Microsoft.VisualBasic.Compatibility.VB6.ButtonArray(components);
			cmdJustTrnSys.Click += new EventHandler(cmdJustTrnSys_Click);
			cmdToolBar = new Microsoft.VisualBasic.Compatibility.VB6.ButtonArray(components);
			cmdToolBar.Click += new EventHandler(cmdToolBar_Click);
			frmSiteOptConv = new Microsoft.VisualBasic.Compatibility.VB6.GroupBoxArray(components);
			mnuFavArray = new Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray(components);
			mnuFavArray.Click += new EventHandler(mnuFavArray_Click);
			_mnuFavArray_0 = new ToolStripMenuItem();
			mnuLastFile = new Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray(components);
			mnuLastFile.Click += new EventHandler(mnuLastFile_Click);
			_mnuLastFile_0 = new ToolStripMenuItem();
			_mnuLastFile_1 = new ToolStripMenuItem();
			_mnuLastFile_2 = new ToolStripMenuItem();
			_mnuLastFile_3 = new ToolStripMenuItem();
			mnuPopSel = new Microsoft.VisualBasic.Compatibility.VB6.ToolStripMenuItemArray(components);
			mnuPopSel.Click += new EventHandler(mnuPopSel_Click);
			optConvTapeOut = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			optConvTapeOut.CheckedChanged += new EventHandler(optConvTapeOut_CheckedChanged);
			optTrnRecord = new Microsoft.VisualBasic.Compatibility.VB6.RadioButtonArray(components);
			optTrnRecord.CheckedChanged += new EventHandler(optTrnRecord_CheckedChanged);
			txtAPCOBP = new Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(components);
			txtAPCOBPStep = new Microsoft.VisualBasic.Compatibility.VB6.TextBoxArray(components);
			MainMenu1 = new MenuStrip();
			mnuFile = new ToolStripMenuItem();
			mnuFileNew = new ToolStripMenuItem();
			mnuFileNew.Click += new EventHandler(mnuFileNew_Click);
			mnuFileOpen = new ToolStripMenuItem();
			mnuFileOpen.Click += new EventHandler(mnuFileOpen_Click);
			mnuFileSave = new ToolStripMenuItem();
			mnuFileSave.Click += new EventHandler(mnuFileSave_Click);
			mnuFileSaveAs = new ToolStripMenuItem();
			mnuFileSaveAs.Click += new EventHandler(mnuFileSaveas_Click);
			mnuImport = new ToolStripMenuItem();
			mnuImportFreeSCAN = new ToolStripMenuItem();
			mnuImportFreeSCAN.Click += new EventHandler(mnuImportFreeSCAN_Click);
			mnuImportMEM = new ToolStripMenuItem();
			mnuImportMEM.Click += new EventHandler(mnuImportMEM_Click);
			mnuImportUASD = new ToolStripMenuItem();
			mnuImportUASD.Click += new EventHandler(mnuImportUASD_Click);
			mnuImportRadRefConv = new ToolStripMenuItem();
			mnuImportRadRefConv.Click += new EventHandler(mnuImportRadRefConv_Click);
			mnuImportRadRefTrunk = new ToolStripMenuItem();
			mnuImportRadRefTrunk.Click += new EventHandler(mnuImportRadRefTrunk_Click);
			mnuExport = new ToolStripMenuItem();
			mnuExportSngSys = new ToolStripMenuItem();
			mnuExportSngSys.Click += new EventHandler(mnuExportSngSys_Click);
			mnuExportAllSys = new ToolStripMenuItem();
			mnuExportAllSys.Click += new EventHandler(mnuExportAllSys_Click);
			mnuShowStat = new ToolStripMenuItem();
			mnuShowStat.Click += new EventHandler(mnuShowStat_Click);
			Sep11 = new ToolStripSeparator();
			mnuFilePrint = new ToolStripMenuItem();
			mnuFilePrint.Click += new EventHandler(mnuFilePrint_Click);
			Sep12 = new ToolStripSeparator();
			mnuSep2 = new ToolStripSeparator();
			mnuExitSaveChanges = new ToolStripMenuItem();
			mnuExitSaveChanges.Click += new EventHandler(mnuExitSaveChanges_Click);
			mnuProgramming = new ToolStripMenuItem();
			mnuDeleteSystem = new ToolStripMenuItem();
			mnuDeleteSystem.Click += new EventHandler(mnuDeleteSystem_Click);
			_Sep7_0 = new ToolStripSeparator();
			mnuCutChannel = new ToolStripMenuItem();
			mnuCutChannel.Click += new EventHandler(mnuCutChannel_Click);
			mnuPasteChannel = new ToolStripMenuItem();
			mnuPasteChannel.Click += new EventHandler(mnuPasteChannel_Click);
			mnuCopyChannel = new ToolStripMenuItem();
			mnuCopyChannel.Click += new EventHandler(mnuCopyChannel_Click);
			mnuEditSelectAll = new ToolStripMenuItem();
			mnuEditSelectAll.Click += new EventHandler(mnuEditSelectAll_Click);
			sep3 = new ToolStripSeparator();
			mnuEditJustChan = new ToolStripMenuItem();
			mnuEditJustChan.Click += new EventHandler(mnuEditJustChan_Click);
			mnuSort = new ToolStripMenuItem();
			mnuSortByName = new ToolStripMenuItem();
			mnuSortByNameAscending = new ToolStripMenuItem();
			mnuSortByNameAscending.Click += new EventHandler(mnuSortByNameAscending_Click);
			mnuSortByNameDescending = new ToolStripMenuItem();
			mnuSortByNameDescending.Click += new EventHandler(mnuSortByNameDescending_Click);
			mnuSortByFreq = new ToolStripMenuItem();
			mnuSortByFreqAscending = new ToolStripMenuItem();
			mnuSortByFreqAscending.Click += new EventHandler(mnuSortByFreqAscending_Click);
			mnuSortByFreqDescending = new ToolStripMenuItem();
			mnuSortByFreqDescending.Click += new EventHandler(mnuSortByFreqDescending_Click);
			mnuSep3 = new ToolStripSeparator();
			mnuFind = new ToolStripMenuItem();
			mnuFind.Click += new EventHandler(mnuFind_Click);
			PreferencesToolStripMenuItem = new ToolStripMenuItem();
			PreferencesToolStripMenuItem.Click += new EventHandler(PreferencesToolStripMenuItem_Click);
			ActionToolStripMenuItem = new ToolStripMenuItem();
			NewSystemToolStripMenuItem = new ToolStripMenuItem();
			NewSystemToolStripMenuItem.Click += new EventHandler(NewSystemToolStripMenuItem_Click);
			NewSiteToolStripMenuItem = new ToolStripMenuItem();
			NewSiteToolStripMenuItem.Click += new EventHandler(NewSiteToolStripMenuItem_Click);
			NewGroupToolStripMenuItem = new ToolStripMenuItem();
			NewGroupToolStripMenuItem.Click += new EventHandler(NewGroupToolStripMenuItem_Click);
			InsertChannelToolStripMenuItem = new ToolStripMenuItem();
			InsertChannelToolStripMenuItem.Click += new EventHandler(InsertChannelToolStripMenuItem_Click);
			DeleteChannelToolStripMenuItem = new ToolStripMenuItem();
			DeleteChannelToolStripMenuItem.Click += new EventHandler(DeleteChannelToolStripMenuItem_Click);
			mnuScanner = new ToolStripMenuItem();
			mnuToolsUL = new ToolStripMenuItem();
			mnuToolsUL.Click += new EventHandler(mnuToolsUL_Click);
			mnuToolsDL = new ToolStripMenuItem();
			mnuToolsDL.Click += new EventHandler(mnuToolsDL_Click);
			mnuToolsControl = new ToolStripMenuItem();
			mnuToolsControl.Click += new EventHandler(mnuToolsControl_Click);
			mnuToolsSetup = new ToolStripMenuItem();
			mnuToolsSetup.Click += new EventHandler(mnuToolsSetup_Click);
			BandplanToolStripMenuItem = new ToolStripMenuItem();
			BandplanToolStripMenuItem.Click += new EventHandler(BandplanToolStripMenuItem_Click);
			mnuTools = new ToolStripMenuItem();
			mnuEditSysQK = new ToolStripMenuItem();
			mnuEditSysQK.Click += new EventHandler(mnuEditSysQK_Click);
			mnuEditFreqFill = new ToolStripMenuItem();
			mnuEditFreqFill.Click += new EventHandler(mnuEditFreqFill_Click);
			mnuToolsAutoOpt = new ToolStripMenuItem();
			mnuToolsAutoOpt.Click += new EventHandler(mnuToolsAutoOpt_Click);
			mnuDupFind = new ToolStripMenuItem();
			mnuFindDupSystem = new ToolStripMenuItem();
			mnuFindDupSystem.Click += new EventHandler(mnuFindDupSystem_Click);
			mnuFindDupGlobal = new ToolStripMenuItem();
			mnuFindDupGlobal.Click += new EventHandler(mnuFindDupGlobal_Click);
			mnuFindDupGlobalTGID = new ToolStripMenuItem();
			mnuFindDupGlobalTGID.Click += new EventHandler(mnuFindDupGlobalTGID_Click);
			mnuToolsChanLockout = new ToolStripMenuItem();
			mnuToolsChanLockout.Click += new EventHandler(mnuToolsChanLockout_Click);
			mnuToolsScanner = new ToolStripSeparator();
			mnuLockoutAll = new ToolStripMenuItem();
			mnuLockoutAll.Click += new EventHandler(mnuLockoutAll_Click);
			mnuUnlockAll = new ToolStripMenuItem();
			mnuUnlockAll.Click += new EventHandler(mnuUnlockAll_Click);
			LetsDoItToolStripMenuItem = new ToolStripMenuItem();
			LetsDoItToolStripMenuItem.Click += new EventHandler(LetsDoItToolStripMenuItem_Click);
			mnuTree = new ToolStripMenuItem();
			mnuHighlight = new ToolStripMenuItem();
			mnuHighlightTrunkSys = new ToolStripMenuItem();
			mnuHighlightTrunkSys.Click += new EventHandler(mnuHighlightTrunkSys_Click);
			mnuHighlightSite = new ToolStripMenuItem();
			mnuHighlightSite.Click += new EventHandler(mnuHighlightSite_Click);
			mnuGroupHighlight = new ToolStripMenuItem();
			mnuGroupHighlight.Click += new EventHandler(mnuGroupHighlight_Click);
			mnuUseQuickDraw = new ToolStripMenuItem();
			mnuQuickDrawOff = new ToolStripMenuItem();
			mnuQuickDrawOff.Click += new EventHandler(mnuQuickDrawOff_Click);
			mnuQuickDrawOn = new ToolStripMenuItem();
			mnuQuickDrawOn.Click += new EventHandler(mnuQuickDrawOn_Click);
			mnuQuickDrawAUto = new ToolStripMenuItem();
			mnuQuickDrawAUto.Click += new EventHandler(mnuQuickDrawAUto_Click);
			mnuShowSysType = new ToolStripMenuItem();
			mnuShowSysType.Click += new EventHandler(mnuShowSysType_Click);
			mnuShowQK = new ToolStripMenuItem();
			mnuShowQK.Click += new EventHandler(mnuShowQK_Click);
			mnuTreeSort = new ToolStripMenuItem();
			mnuTreeSortName = new ToolStripMenuItem();
			mnuTreeSortName.Click += new EventHandler(mnuTreeSortName_Click);
			mnuTreeSortQK = new ToolStripMenuItem();
			mnuTreeSortQK.Click += new EventHandler(mnuTreeSortQK_Click);
			mnuTreeSortType = new ToolStripMenuItem();
			mnuTreeSortType.Click += new EventHandler(mnuTreeSortType_Click);
			mnuTreeSortNone = new ToolStripMenuItem();
			mnuTreeSortNone.Click += new EventHandler(mnuTreeSortNone_Click);
			mnuFav = new ToolStripMenuItem();
			mnuFavAdd = new ToolStripMenuItem();
			mnuFavAdd.Click += new EventHandler(mnuFavAdd_Click);
			mnuFavOrg = new ToolStripMenuItem();
			mnuFavOrg.Click += new EventHandler(mnuFavOrg_Click);
			mnuFavSep = new ToolStripSeparator();
			mnHelp = new ToolStripMenuItem();
			mnuHelpOnline = new ToolStripMenuItem();
			mnuHelpOnline.Click += new EventHandler(mnuHelpOnline_Click);
			mnuAbout = new ToolStripMenuItem();
			mnuAbout.Click += new EventHandler(mnuAbout_Click);
			mnuCheckUpdate = new ToolStripMenuItem();
			mnuCheckUpdate.Click += new EventHandler(mnuCheckUpdate_Click);
			OpenFileDialog1 = new OpenFileDialog();
			ProfileFileSaveDlg = new SaveFileDialog();
			ProfileFileSaveDlg.FileOk += new System.ComponentModel.CancelEventHandler(ProfileFileSaveDlg_FileOk);
			FontDialog1 = new FontDialog();
			Button1 = new Button();
			Button1.Click += new EventHandler(Button1_Click);
			ExportFileDlg = new SaveFileDialog();
			ExportFileDlg.FileOk += new System.ComponentModel.CancelEventHandler(ExportFileDlg_FileOk);
			mnuCutCopy = new ContextMenuStrip(components);
			mnuMoveCut = new ToolStripMenuItem();
			mnuMoveCut.Click += new EventHandler(mnuMoveCut_Click);
			mnuMoveCopy = new ToolStripMenuItem();
			mnuMoveCopy.Click += new EventHandler(mnuMoveCopy_Click);
			ToolStripSeparator1 = new ToolStripSeparator();
			mnuMoveCancel = new ToolStripMenuItem();
			NewToolStripButton = new ToolStripButton();
			OpenToolStripButton = new ToolStripButton();
			SaveToolStripButton = new ToolStripButton();
			PrintToolStripButton = new ToolStripButton();
			PrintToolStripButton.Click += new EventHandler(PrintToolStripButton_Click);
			toolStripSeparator = new ToolStripSeparator();
			CutToolStripButton = new ToolStripButton();
			CopyToolStripButton = new ToolStripButton();
			PasteToolStripButton = new ToolStripButton();
			toolStripSeparator2 = new ToolStripSeparator();
			HelpToolStripButton = new ToolStripButton();
			ToolStrip1 = new ToolStrip();
			NewToolStripButton1 = new ToolStripButton();
			NewToolStripButton1.Click += new EventHandler(NewToolStripButton1_Click);
			OpenToolStripButton1 = new ToolStripButton();
			OpenToolStripButton1.Click += new EventHandler(OpenToolStripButton1_Click);
			SaveToolStripButton1 = new ToolStripButton();
			SaveToolStripButton1.Click += new EventHandler(SaveToolStripButton1_Click);
			PrintToolStripButton1 = new ToolStripButton();
			PrintToolStripButton1.Click += new EventHandler(PrintToolStripButton1_Click);
			toolStripSeparator3 = new ToolStripSeparator();
			NewSysToolStripButton1 = new ToolStripButton();
			NewSysToolStripButton1.Click += new EventHandler(NewSysToolStripButton1_Click);
			NewSiteToolStripButton2 = new ToolStripButton();
			NewSiteToolStripButton2.Click += new EventHandler(NewSiteToolStripButton2_Click);
			NewGroupToolStripButton3 = new ToolStripButton();
			NewGroupToolStripButton3.Click += new EventHandler(NewGroupToolStripButton3_Click);
			ToolStripSeparator5 = new ToolStripSeparator();
			CutToolStripButton1 = new ToolStripButton();
			CutToolStripButton1.Click += new EventHandler(CutToolStripButton1_Click);
			CopyToolStripButton1 = new ToolStripButton();
			CopyToolStripButton1.Click += new EventHandler(CopyToolStripButton1_Click);
			PasteToolStripButton1 = new ToolStripButton();
			PasteToolStripButton1.Click += new EventHandler(PasteToolStripButton1_Click);
			toolStripSeparator4 = new ToolStripSeparator();
			UploadScannerToolStripButton4 = new ToolStripButton();
			UploadScannerToolStripButton4.Click += new EventHandler(UploadScannerToolStripButton4_Click);
			DownloadScannerToolStripButton5 = new ToolStripButton();
			DownloadScannerToolStripButton5.Click += new EventHandler(DownloadScannerToolStripButton5_Click);
			ControlScannerToolStripButton6 = new ToolStripButton();
			ControlScannerToolStripButton6.Click += new EventHandler(ControlScannerToolStripButton6_Click);
			SplitContainer1 = new SplitContainer();
			SplitContainer1.SplitterMoved += new SplitterEventHandler(SplitContainer1_SplitterMoved);
			_Label28_17 = new Label();
			_Label28_18 = new Label();
			_Label28_6 = new Label();
			_Label28_5 = new Label();
			_Label28_4 = new Label();
			_Label28_3 = new Label();
			_Label28_38 = new Label();
			_Label28_36 = new Label();
			_Label28_19 = new Label();
			GroupBox1 = new GroupBox();
			Label15 = new Label();
			Label4 = new Label();
			Label16 = new Label();
			Label2 = new Label();
			GroupBox2 = new GroupBox();
			Label6 = new Label();
			Label3 = new Label();
			Label5 = new Label();
			Label13 = new Label();
			Label1 = new Label();
			Label14 = new Label();
			GroupBox1.SuspendLayout();
			GroupBox2.SuspendLayout();
			tabTrunkSite.SuspendLayout();
			_tabTrunkSite_TabPage0.SuspendLayout();
			Frame9.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdReband).BeginInit();
			Frame12.SuspendLayout();
			_tabTrunkSite_TabPage1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdTrunkFreq).BeginInit();
			_tabTrunkSite_TabPage2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdAPCO).BeginInit();
			frmTrunkSys.SuspendLayout();
			Frame14.SuspendLayout();
			Frame6.SuspendLayout();
			Frame8.SuspendLayout();
			Frame7.SuspendLayout();
			_frmSiteOptConv_0.SuspendLayout();
			Frame13.SuspendLayout();
			Frame3.SuspendLayout();
			frmFleetMap.SuspendLayout();
			frmGroupTrunk.SuspendLayout();
			GroupBox3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdTGID).BeginInit();
			frmGroupConv.SuspendLayout();
			GroupBox4.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdConvChan).BeginInit();
			StatusBar.SuspendLayout();
			mnuPopUpCon.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)imgNull).BeginInit();
			((System.ComponentModel.ISupportInitialize)imgLock).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label27).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label28).BeginInit();
			((System.ComponentModel.ISupportInitialize)Label59).BeginInit();
			((System.ComponentModel.ISupportInitialize)Sep7).BeginInit();
			((System.ComponentModel.ISupportInitialize)chkQGLCnv).BeginInit();
			((System.ComponentModel.ISupportInitialize)chkQGLTrn).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmbAPCO).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmbSizeCode).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmdFreeGQK).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmdJust).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmdJustCnvGrp).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmdJustCnvSys).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmdJustTGID).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmdJustTGIDChan).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmdJustTrnSite).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmdJustTrnSys).BeginInit();
			((System.ComponentModel.ISupportInitialize)cmdToolBar).BeginInit();
			((System.ComponentModel.ISupportInitialize)frmSiteOptConv).BeginInit();
			((System.ComponentModel.ISupportInitialize)mnuFavArray).BeginInit();
			((System.ComponentModel.ISupportInitialize)mnuLastFile).BeginInit();
			((System.ComponentModel.ISupportInitialize)mnuPopSel).BeginInit();
			((System.ComponentModel.ISupportInitialize)optConvTapeOut).BeginInit();
			((System.ComponentModel.ISupportInitialize)optTrnRecord).BeginInit();
			((System.ComponentModel.ISupportInitialize)txtAPCOBP).BeginInit();
			((System.ComponentModel.ISupportInitialize)txtAPCOBPStep).BeginInit();
			MainMenu1.SuspendLayout();
			mnuCutCopy.SuspendLayout();
			ToolStrip1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)SplitContainer1).BeginInit();
			SplitContainer1.Panel1.SuspendLayout();
			SplitContainer1.Panel2.SuspendLayout();
			SplitContainer1.SuspendLayout();
			SuspendLayout();
			// 
			// _Label28_17
			// 
			_Label28_17.AutoSize = true;
			_Label28_17.BackColor = SystemColors.Control;
			_Label28_17.Cursor = Cursors.Default;
			_Label28_17.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_17.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_17, 17);
			_Label28_17.Location = new Point(12, 13);
			_Label28_17.Name = "_Label28_17";
			_Label28_17.RightToLeft = RightToLeft.No;
			_Label28_17.Size = new Size(506, 14);
			_Label28_17.TabIndex = 157;
			_Label28_17.Text = "Name:                                            Quick Key                       " + "  Startup Key        APCO Mode         Threshold";
			// 
			// _Label28_18
			// 
			_Label28_18.BackColor = SystemColors.Control;
			_Label28_18.Cursor = Cursors.Default;
			_Label28_18.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_18.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_18, 18);
			_Label28_18.Location = new Point(12, 55);
			_Label28_18.Name = "_Label28_18";
			_Label28_18.RightToLeft = RightToLeft.No;
			_Label28_18.Size = new Size(431, 13);
			_Label28_18.TabIndex = 211;
			_Label28_18.Text = "Site Type                                                                        " + "         Hold Time             Modulation";
			// 
			// _Label28_6
			// 
			_Label28_6.BackColor = SystemColors.Control;
			_Label28_6.Cursor = Cursors.Default;
			_Label28_6.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_6.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_6, 6);
			_Label28_6.Location = new Point(380, 19);
			_Label28_6.Name = "_Label28_6";
			_Label28_6.RightToLeft = RightToLeft.No;
			_Label28_6.Size = new Size(162, 119);
			_Label28_6.TabIndex = 276;
			_Label28_6.Text = resources.GetString("_Label28_6.Text");
			// 
			// _Label28_5
			// 
			_Label28_5.AutoSize = true;
			_Label28_5.BackColor = SystemColors.Control;
			_Label28_5.Cursor = Cursors.Default;
			_Label28_5.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_5.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_5, 5);
			_Label28_5.Location = new Point(76, 72);
			_Label28_5.Name = "_Label28_5";
			_Label28_5.RightToLeft = RightToLeft.No;
			_Label28_5.Size = new Size(41, 14);
			_Label28_5.TabIndex = 141;
			_Label28_5.Text = "Range:";
			// 
			// _Label28_4
			// 
			_Label28_4.AutoSize = true;
			_Label28_4.BackColor = SystemColors.Control;
			_Label28_4.Cursor = Cursors.Default;
			_Label28_4.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_4.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_4, 4);
			_Label28_4.Location = new Point(56, 56);
			_Label28_4.Name = "_Label28_4";
			_Label28_4.RightToLeft = RightToLeft.No;
			_Label28_4.Size = new Size(60, 14);
			_Label28_4.TabIndex = 140;
			_Label28_4.Text = "Longtitude:";
			// 
			// _Label28_3
			// 
			_Label28_3.AutoSize = true;
			_Label28_3.BackColor = SystemColors.Control;
			_Label28_3.Cursor = Cursors.Default;
			_Label28_3.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_3.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_3, 3);
			_Label28_3.Location = new Point(68, 40);
			_Label28_3.Name = "_Label28_3";
			_Label28_3.RightToLeft = RightToLeft.No;
			_Label28_3.Size = new Size(48, 14);
			_Label28_3.TabIndex = 139;
			_Label28_3.Text = "Latitude:";
			// 
			// _Label28_38
			// 
			_Label28_38.AutoSize = true;
			_Label28_38.BackColor = SystemColors.Control;
			_Label28_38.Cursor = Cursors.Default;
			_Label28_38.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_38.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_38, 38);
			_Label28_38.Location = new Point(24, 23);
			_Label28_38.Name = "_Label28_38";
			_Label28_38.RightToLeft = RightToLeft.No;
			_Label28_38.Size = new Size(34, 14);
			_Label28_38.TabIndex = 115;
			_Label28_38.Text = "Name";
			// 
			// _Label28_36
			// 
			_Label28_36.AutoSize = true;
			_Label28_36.BackColor = SystemColors.Control;
			_Label28_36.Cursor = Cursors.Default;
			_Label28_36.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_36.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_36, 36);
			_Label28_36.Location = new Point(307, 21);
			_Label28_36.Name = "_Label28_36";
			_Label28_36.RightToLeft = RightToLeft.No;
			_Label28_36.Size = new Size(191, 14);
			_Label28_36.TabIndex = 110;
			_Label28_36.Text = "TGID Group Quick Key Enable/Disable:";
			// 
			// _Label28_19
			// 
			_Label28_19.AutoSize = true;
			_Label28_19.BackColor = SystemColors.Control;
			_Label28_19.Cursor = Cursors.Default;
			_Label28_19.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_19.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_19, 19);
			_Label28_19.Location = new Point(179, 22);
			_Label28_19.Name = "_Label28_19";
			_Label28_19.RightToLeft = RightToLeft.No;
			_Label28_19.Size = new Size(59, 14);
			_Label28_19.TabIndex = 92;
			_Label28_19.Text = "Delay Time";
			// 
			// GroupBox1
			// 
			GroupBox1.Controls.Add(txtP25NacSearch);
			GroupBox1.Controls.Add(Label15);
			GroupBox1.Controls.Add(chkTrnPriScan);
			GroupBox1.Controls.Add(chkTrnSysProtect);
			GroupBox1.Controls.Add(Label4);
			GroupBox1.Controls.Add(Label16);
			GroupBox1.Controls.Add(cmbTrnAltCol);
			GroupBox1.Controls.Add(cmbTrnAltPat);
			GroupBox1.Controls.Add(txtTrnNumTag);
			GroupBox1.Controls.Add(Label2);
			GroupBox1.Controls.Add(chkTrnAGCD);
			GroupBox1.Controls.Add(chkTrnAGCA);
			GroupBox1.ForeColor = SystemColors.ControlText;
			GroupBox1.Location = new Point(22, 314);
			GroupBox1.Name = "GroupBox1";
			GroupBox1.Size = new Size(298, 147);
			GroupBox1.TabIndex = 267;
			GroupBox1.TabStop = false;
			GroupBox1.Text = "XT  Options";
			// 
			// txtP25NacSearch
			// 
			txtP25NacSearch.Location = new Point(6, 120);
			txtP25NacSearch.MaxLength = 4;
			txtP25NacSearch.Name = "txtP25NacSearch";
			txtP25NacSearch.Size = new Size(64, 20);
			txtP25NacSearch.TabIndex = 386;
			// 
			// Label15
			// 
			Label15.AutoSize = true;
			Label15.BackColor = SystemColors.Control;
			Label15.Cursor = Cursors.Default;
			Label15.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label15.ForeColor = SystemColors.ControlText;
			Label15.Location = new Point(6, 99);
			Label15.Name = "Label15";
			Label15.RightToLeft = RightToLeft.No;
			Label15.Size = new Size(162, 14);
			Label15.TabIndex = 385;
			Label15.Text = "P25 NAC Search (Hex or SRCH)";
			// 
			// chkTrnPriScan
			// 
			chkTrnPriScan.AutoSize = true;
			chkTrnPriScan.Location = new Point(6, 80);
			chkTrnPriScan.Name = "chkTrnPriScan";
			chkTrnPriScan.Size = new Size(99, 18);
			chkTrnPriScan.TabIndex = 384;
			chkTrnPriScan.Text = "Priority ID Scan";
			ToolTip1.SetToolTip(chkTrnPriScan, resources.GetString("chkTrnPriScan.ToolTip"));
			chkTrnPriScan.UseVisualStyleBackColor = true;
			// 
			// chkTrnSysProtect
			// 
			chkTrnSysProtect.AutoSize = true;
			chkTrnSysProtect.ForeColor = Color.Red;
			chkTrnSysProtect.Location = new Point(6, 61);
			chkTrnSysProtect.Name = "chkTrnSysProtect";
			chkTrnSysProtect.Size = new Size(147, 18);
			chkTrnSysProtect.TabIndex = 383;
			chkTrnSysProtect.Text = "Enable System Protect (!)";
			ToolTip1.SetToolTip(chkTrnSysProtect, "This will prevent users from being able to make any changes to the system. CAUTIO" + "N: Once enabled, this system cannot be accessed by the user or software.");
			chkTrnSysProtect.UseVisualStyleBackColor = true;
			// 
			// Label4
			// 
			Label4.AutoSize = true;
			Label4.BackColor = SystemColors.Control;
			Label4.Cursor = Cursors.Default;
			Label4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label4.ForeColor = SystemColors.ControlText;
			Label4.Location = new Point(138, 14);
			Label4.Name = "Label4";
			Label4.RightToLeft = RightToLeft.No;
			Label4.Size = new Size(149, 14);
			Label4.TabIndex = 382;
			Label4.Text = "Emergency Alert Light Pattern";
			// 
			// Label16
			// 
			Label16.AutoSize = true;
			Label16.BackColor = SystemColors.Control;
			Label16.Cursor = Cursors.Default;
			Label16.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label16.ForeColor = SystemColors.ControlText;
			Label16.Location = new Point(160, 58);
			Label16.Name = "Label16";
			Label16.RightToLeft = RightToLeft.No;
			Label16.Size = new Size(122, 14);
			Label16.TabIndex = 381;
			Label16.Text = "Emerg Alert Light Colour";
			// 
			// cmbTrnAltCol
			// 
			cmbTrnAltCol.BackColor = SystemColors.Window;
			cmbTrnAltCol.Cursor = Cursors.Default;
			cmbTrnAltCol.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnAltCol.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnAltCol.ForeColor = SystemColors.WindowText;
			cmbTrnAltCol.Location = new Point(177, 76);
			cmbTrnAltCol.Name = "cmbTrnAltCol";
			cmbTrnAltCol.RightToLeft = RightToLeft.No;
			cmbTrnAltCol.Size = new Size(81, 22);
			cmbTrnAltCol.TabIndex = 380;
			// 
			// cmbTrnAltPat
			// 
			cmbTrnAltPat.BackColor = SystemColors.Window;
			cmbTrnAltPat.Cursor = Cursors.Default;
			cmbTrnAltPat.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnAltPat.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnAltPat.ForeColor = SystemColors.WindowText;
			cmbTrnAltPat.Location = new Point(176, 31);
			cmbTrnAltPat.Name = "cmbTrnAltPat";
			cmbTrnAltPat.RightToLeft = RightToLeft.No;
			cmbTrnAltPat.Size = new Size(81, 22);
			cmbTrnAltPat.TabIndex = 379;
			// 
			// txtTrnNumTag
			// 
			txtTrnNumTag.Location = new Point(186, 117);
			txtTrnNumTag.MaxLength = 4;
			txtTrnNumTag.Name = "txtTrnNumTag";
			txtTrnNumTag.Size = new Size(64, 20);
			txtTrnNumTag.TabIndex = 94;
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.BackColor = SystemColors.Control;
			Label2.Cursor = Cursors.Default;
			Label2.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label2.ForeColor = SystemColors.ControlText;
			Label2.Location = new Point(184, 99);
			Label2.Name = "Label2";
			Label2.RightToLeft = RightToLeft.No;
			Label2.Size = new Size(64, 14);
			Label2.TabIndex = 93;
			Label2.Text = "Number Tag";
			// 
			// chkTrnAGCD
			// 
			chkTrnAGCD.AutoSize = true;
			chkTrnAGCD.Location = new Point(6, 43);
			chkTrnAGCD.Name = "chkTrnAGCD";
			chkTrnAGCD.Size = new Size(114, 18);
			chkTrnAGCD.TabIndex = 1;
			chkTrnAGCD.Text = "Enable D&igital AGC";
			ToolTip1.SetToolTip(chkTrnAGCD, "Digital XT Only");
			chkTrnAGCD.UseVisualStyleBackColor = true;
			// 
			// chkTrnAGCA
			// 
			chkTrnAGCA.AutoSize = true;
			chkTrnAGCA.Location = new Point(6, 24);
			chkTrnAGCA.Name = "chkTrnAGCA";
			chkTrnAGCA.Size = new Size(119, 18);
			chkTrnAGCA.TabIndex = 0;
			chkTrnAGCA.Text = "Enable &Analog AGC";
			ToolTip1.SetToolTip(chkTrnAGCA, "Digital XT Only");
			chkTrnAGCA.UseVisualStyleBackColor = true;
			// 
			// GroupBox2
			// 
			GroupBox2.Controls.Add(cmbCnvP25Wait);
			GroupBox2.Controls.Add(Label6);
			GroupBox2.Controls.Add(txtCnvNumTag);
			GroupBox2.Controls.Add(Label3);
			GroupBox2.Controls.Add(chkCnvAGCD);
			GroupBox2.Controls.Add(chkCnvAGCA);
			GroupBox2.ForeColor = SystemColors.ControlText;
			GroupBox2.Location = new Point(385, 139);
			GroupBox2.Name = "GroupBox2";
			GroupBox2.Size = new Size(232, 115);
			GroupBox2.TabIndex = 270;
			GroupBox2.TabStop = false;
			GroupBox2.Text = "XT  Options";
			// 
			// cmbCnvP25Wait
			// 
			cmbCnvP25Wait.BackColor = SystemColors.Window;
			cmbCnvP25Wait.Cursor = Cursors.Default;
			cmbCnvP25Wait.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbCnvP25Wait.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbCnvP25Wait.ForeColor = SystemColors.WindowText;
			cmbCnvP25Wait.Location = new Point(147, 38);
			cmbCnvP25Wait.Name = "cmbCnvP25Wait";
			cmbCnvP25Wait.RightToLeft = RightToLeft.No;
			cmbCnvP25Wait.Size = new Size(73, 22);
			cmbCnvP25Wait.TabIndex = 275;
			// 
			// Label6
			// 
			Label6.AutoSize = true;
			Label6.BackColor = SystemColors.Control;
			Label6.Cursor = Cursors.Default;
			Label6.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label6.ForeColor = SystemColors.ControlText;
			Label6.Location = new Point(146, 22);
			Label6.Name = "Label6";
			Label6.RightToLeft = RightToLeft.No;
			Label6.Size = new Size(74, 14);
			Label6.TabIndex = 274;
			Label6.Text = "P25 Wait Time";
			// 
			// txtCnvNumTag
			// 
			txtCnvNumTag.Location = new Point(9, 81);
			txtCnvNumTag.MaxLength = 4;
			txtCnvNumTag.Name = "txtCnvNumTag";
			txtCnvNumTag.Size = new Size(64, 20);
			txtCnvNumTag.TabIndex = 21;
			// 
			// Label3
			// 
			Label3.AutoSize = true;
			Label3.BackColor = SystemColors.Control;
			Label3.Cursor = Cursors.Default;
			Label3.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label3.ForeColor = SystemColors.ControlText;
			Label3.Location = new Point(7, 65);
			Label3.Name = "Label3";
			Label3.RightToLeft = RightToLeft.No;
			Label3.Size = new Size(64, 14);
			Label3.TabIndex = 93;
			Label3.Text = "Number Tag";
			// 
			// chkCnvAGCD
			// 
			chkCnvAGCD.AutoSize = true;
			chkCnvAGCD.Location = new Point(7, 43);
			chkCnvAGCD.Name = "chkCnvAGCD";
			chkCnvAGCD.Size = new Size(114, 18);
			chkCnvAGCD.TabIndex = 20;
			chkCnvAGCD.Text = "Enable D&igital AGC";
			ToolTip1.SetToolTip(chkCnvAGCD, "BCD396XT Only");
			chkCnvAGCD.UseVisualStyleBackColor = true;
			// 
			// chkCnvAGCA
			// 
			chkCnvAGCA.AutoSize = true;
			chkCnvAGCA.Location = new Point(7, 24);
			chkCnvAGCA.Name = "chkCnvAGCA";
			chkCnvAGCA.Size = new Size(119, 18);
			chkCnvAGCA.TabIndex = 19;
			chkCnvAGCA.Text = "Enable &Analog AGC";
			ToolTip1.SetToolTip(chkCnvAGCA, "BCD396XT Only");
			chkCnvAGCA.UseVisualStyleBackColor = true;
			// 
			// Label5
			// 
			Label5.AutoSize = true;
			Label5.BackColor = SystemColors.Control;
			Label5.Cursor = Cursors.Default;
			Label5.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label5.ForeColor = SystemColors.ControlText;
			Label5.Location = new Point(466, 55);
			Label5.Name = "Label5";
			Label5.RightToLeft = RightToLeft.No;
			Label5.Size = new Size(154, 14);
			Label5.TabIndex = 272;
			Label5.Text = "P25 Wait Time (Digital XT Only)";
			// 
			// Label13
			// 
			Label13.AutoSize = true;
			Label13.BackColor = SystemColors.Control;
			Label13.Cursor = Cursors.Default;
			Label13.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label13.ForeColor = SystemColors.ControlText;
			Label13.Location = new Point(241, 21);
			Label13.Name = "Label13";
			Label13.RightToLeft = RightToLeft.No;
			Label13.Size = new Size(56, 14);
			Label13.TabIndex = 269;
			Label13.Text = "Quick Key";
			// 
			// Label1
			// 
			Label1.AutoSize = true;
			Label1.BackColor = SystemColors.Control;
			Label1.Cursor = Cursors.Default;
			Label1.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label1.ForeColor = SystemColors.ControlText;
			Label1.Location = new Point(542, 13);
			Label1.Name = "Label1";
			Label1.RightToLeft = RightToLeft.No;
			Label1.Size = new Size(32, 14);
			Label1.TabIndex = 275;
			Label1.Text = "State";
			ToolTip1.SetToolTip(Label1, "BCT15 / BCT15X Only");
			// 
			// Label14
			// 
			Label14.AutoSize = true;
			Label14.BackColor = SystemColors.Control;
			Label14.Cursor = Cursors.Default;
			Label14.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label14.ForeColor = SystemColors.ControlText;
			Label14.Location = new Point(402, 76);
			Label14.Name = "Label14";
			Label14.RightToLeft = RightToLeft.No;
			Label14.Size = new Size(32, 14);
			Label14.TabIndex = 385;
			Label14.Text = "State";
			ToolTip1.SetToolTip(Label14, "BCT15 / BCT15X Only");
			// 
			// lblSiteNote1
			// 
			lblSiteNote1.AutoEllipsis = true;
			lblSiteNote1.BackColor = SystemColors.Control;
			lblSiteNote1.Cursor = Cursors.Default;
			lblSiteNote1.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSiteNote1.ForeColor = SystemColors.ControlText;
			lblSiteNote1.Location = new Point(155, 101);
			lblSiteNote1.Name = "lblSiteNote1";
			lblSiteNote1.RightToLeft = RightToLeft.No;
			lblSiteNote1.Size = new Size(404, 50);
			lblSiteNote1.TabIndex = 274;
			lblSiteNote1.Text = "SIteNotes";
			// 
			// cmdAutoCalcBP
			// 
			cmdAutoCalcBP.BackColor = SystemColors.Control;
			cmdAutoCalcBP.Cursor = Cursors.Default;
			cmdAutoCalcBP.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAutoCalcBP.ForeColor = SystemColors.ControlText;
			cmdAutoCalcBP.Location = new Point(416, 142);
			cmdAutoCalcBP.Name = "cmdAutoCalcBP";
			cmdAutoCalcBP.RightToLeft = RightToLeft.No;
			cmdAutoCalcBP.Size = new Size(84, 27);
			cmdAutoCalcBP.TabIndex = 275;
			cmdAutoCalcBP.Text = "A&uto Upper";
			ToolTip1.SetToolTip(cmdAutoCalcBP, "Click here to automatically calculate the upper frequency");
			cmdAutoCalcBP.UseVisualStyleBackColor = true;
			// 
			// _cmdJustTrnSite_2
			// 
			_cmdJustTrnSite_2.BackColor = SystemColors.Control;
			_cmdJustTrnSite_2.Cursor = Cursors.Default;
			_cmdJustTrnSite_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTrnSite_2.ForeColor = SystemColors.ControlText;
			_cmdJustTrnSite_2.Image = (Image)resources.GetObject("_cmdJustTrnSite_2.Image");
			cmdJustTrnSite.SetIndex(_cmdJustTrnSite_2, 2);
			_cmdJustTrnSite_2.Location = new Point(140, 8);
			_cmdJustTrnSite_2.Name = "_cmdJustTrnSite_2";
			_cmdJustTrnSite_2.RightToLeft = RightToLeft.No;
			_cmdJustTrnSite_2.Size = new Size(19, 20);
			_cmdJustTrnSite_2.TabIndex = 151;
			_cmdJustTrnSite_2.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustTrnSite_2, "Right Justify");
			_cmdJustTrnSite_2.UseVisualStyleBackColor = true;
			// 
			// _cmdJustTrnSite_1
			// 
			_cmdJustTrnSite_1.BackColor = SystemColors.Control;
			_cmdJustTrnSite_1.Cursor = Cursors.Default;
			_cmdJustTrnSite_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTrnSite_1.ForeColor = SystemColors.ControlText;
			_cmdJustTrnSite_1.Image = (Image)resources.GetObject("_cmdJustTrnSite_1.Image");
			cmdJustTrnSite.SetIndex(_cmdJustTrnSite_1, 1);
			_cmdJustTrnSite_1.Location = new Point(120, 8);
			_cmdJustTrnSite_1.Name = "_cmdJustTrnSite_1";
			_cmdJustTrnSite_1.RightToLeft = RightToLeft.No;
			_cmdJustTrnSite_1.Size = new Size(19, 20);
			_cmdJustTrnSite_1.TabIndex = 152;
			_cmdJustTrnSite_1.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustTrnSite_1, "Center Justify");
			_cmdJustTrnSite_1.UseVisualStyleBackColor = true;
			// 
			// _cmdJustTrnSite_0
			// 
			_cmdJustTrnSite_0.BackColor = SystemColors.Control;
			_cmdJustTrnSite_0.Cursor = Cursors.Default;
			_cmdJustTrnSite_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTrnSite_0.ForeColor = SystemColors.ControlText;
			_cmdJustTrnSite_0.Image = (Image)resources.GetObject("_cmdJustTrnSite_0.Image");
			cmdJustTrnSite.SetIndex(_cmdJustTrnSite_0, 0);
			_cmdJustTrnSite_0.Location = new Point(100, 8);
			_cmdJustTrnSite_0.Name = "_cmdJustTrnSite_0";
			_cmdJustTrnSite_0.RightToLeft = RightToLeft.No;
			_cmdJustTrnSite_0.Size = new Size(19, 20);
			_cmdJustTrnSite_0.TabIndex = 153;
			_cmdJustTrnSite_0.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustTrnSite_0, "Left Justify");
			_cmdJustTrnSite_0.UseVisualStyleBackColor = true;
			// 
			// _cmdJustCnvSys_0
			// 
			_cmdJustCnvSys_0.BackColor = SystemColors.Control;
			_cmdJustCnvSys_0.Cursor = Cursors.Default;
			_cmdJustCnvSys_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustCnvSys_0.ForeColor = SystemColors.ControlText;
			_cmdJustCnvSys_0.Image = (Image)resources.GetObject("_cmdJustCnvSys_0.Image");
			cmdJustCnvSys.SetIndex(_cmdJustCnvSys_0, 0);
			_cmdJustCnvSys_0.Location = new Point(104, 19);
			_cmdJustCnvSys_0.Name = "_cmdJustCnvSys_0";
			_cmdJustCnvSys_0.RightToLeft = RightToLeft.No;
			_cmdJustCnvSys_0.Size = new Size(17, 15);
			_cmdJustCnvSys_0.TabIndex = 2;
			_cmdJustCnvSys_0.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustCnvSys_0, "Justify Left");
			_cmdJustCnvSys_0.UseVisualStyleBackColor = true;
			// 
			// _cmdJustCnvSys_1
			// 
			_cmdJustCnvSys_1.BackColor = SystemColors.Control;
			_cmdJustCnvSys_1.Cursor = Cursors.Default;
			_cmdJustCnvSys_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustCnvSys_1.ForeColor = SystemColors.ControlText;
			_cmdJustCnvSys_1.Image = (Image)resources.GetObject("_cmdJustCnvSys_1.Image");
			cmdJustCnvSys.SetIndex(_cmdJustCnvSys_1, 1);
			_cmdJustCnvSys_1.Location = new Point(124, 19);
			_cmdJustCnvSys_1.Name = "_cmdJustCnvSys_1";
			_cmdJustCnvSys_1.RightToLeft = RightToLeft.No;
			_cmdJustCnvSys_1.Size = new Size(17, 15);
			_cmdJustCnvSys_1.TabIndex = 3;
			_cmdJustCnvSys_1.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustCnvSys_1, "Center Justify");
			_cmdJustCnvSys_1.UseVisualStyleBackColor = true;
			// 
			// _cmdJustCnvSys_2
			// 
			_cmdJustCnvSys_2.BackColor = SystemColors.Control;
			_cmdJustCnvSys_2.Cursor = Cursors.Default;
			_cmdJustCnvSys_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustCnvSys_2.ForeColor = SystemColors.ControlText;
			_cmdJustCnvSys_2.Image = (Image)resources.GetObject("_cmdJustCnvSys_2.Image");
			cmdJustCnvSys.SetIndex(_cmdJustCnvSys_2, 2);
			_cmdJustCnvSys_2.Location = new Point(144, 19);
			_cmdJustCnvSys_2.Name = "_cmdJustCnvSys_2";
			_cmdJustCnvSys_2.RightToLeft = RightToLeft.No;
			_cmdJustCnvSys_2.Size = new Size(17, 15);
			_cmdJustCnvSys_2.TabIndex = 4;
			_cmdJustCnvSys_2.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustCnvSys_2, "Right Justify");
			_cmdJustCnvSys_2.UseVisualStyleBackColor = true;
			// 
			// cmbConvDelayTime
			// 
			cmbConvDelayTime.BackColor = SystemColors.Window;
			cmbConvDelayTime.Cursor = Cursors.Default;
			cmbConvDelayTime.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbConvDelayTime.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbConvDelayTime.ForeColor = SystemColors.WindowText;
			cmbConvDelayTime.Location = new Point(320, 92);
			cmbConvDelayTime.Name = "cmbConvDelayTime";
			cmbConvDelayTime.RightToLeft = RightToLeft.No;
			cmbConvDelayTime.Size = new Size(65, 22);
			cmbConvDelayTime.TabIndex = 13;
			ToolTip1.SetToolTip(cmbConvDelayTime, "How long the scanner should wait after channel activety before resuming scanning");
			// 
			// cmbConvHoldTime
			// 
			cmbConvHoldTime.BackColor = SystemColors.Window;
			cmbConvHoldTime.Cursor = Cursors.Default;
			cmbConvHoldTime.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbConvHoldTime.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbConvHoldTime.ForeColor = SystemColors.WindowText;
			cmbConvHoldTime.Location = new Point(168, 92);
			cmbConvHoldTime.Name = "cmbConvHoldTime";
			cmbConvHoldTime.RightToLeft = RightToLeft.No;
			cmbConvHoldTime.Size = new Size(65, 22);
			cmbConvHoldTime.TabIndex = 12;
			ToolTip1.SetToolTip(cmbConvHoldTime, "Minimum amount of time the scanner will spend scanning the system before moving o" + "n to the next");
			// 
			// chkMotDigEndCode
			// 
			chkMotDigEndCode.BackColor = SystemColors.Control;
			chkMotDigEndCode.Cursor = Cursors.Default;
			chkMotDigEndCode.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkMotDigEndCode.ForeColor = SystemColors.ControlText;
			chkMotDigEndCode.Location = new Point(10, 57);
			chkMotDigEndCode.Name = "chkMotDigEndCode";
			chkMotDigEndCode.RightToLeft = RightToLeft.No;
			chkMotDigEndCode.Size = new Size(191, 17);
			chkMotDigEndCode.TabIndex = 267;
			chkMotDigEndCode.Text = "U&se Digital  Motorola End Code";
			ToolTip1.SetToolTip(chkMotDigEndCode, "Applies to 396/996 with firmware 3.0+ only.");
			chkMotDigEndCode.UseVisualStyleBackColor = true;
			// 
			// cmdMoveDownTGID
			// 
			cmdMoveDownTGID.BackColor = SystemColors.Control;
			cmdMoveDownTGID.Cursor = Cursors.Default;
			cmdMoveDownTGID.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdMoveDownTGID.ForeColor = SystemColors.ControlText;
			cmdMoveDownTGID.Image = (Image)resources.GetObject("cmdMoveDownTGID.Image");
			cmdMoveDownTGID.Location = new Point(316, 83);
			cmdMoveDownTGID.Name = "cmdMoveDownTGID";
			cmdMoveDownTGID.RightToLeft = RightToLeft.No;
			cmdMoveDownTGID.Size = new Size(29, 27);
			cmdMoveDownTGID.TabIndex = 48;
			cmdMoveDownTGID.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdMoveDownTGID, "Move Down");
			cmdMoveDownTGID.UseVisualStyleBackColor = true;
			// 
			// cmdMoveUpTGID
			// 
			cmdMoveUpTGID.BackColor = SystemColors.Control;
			cmdMoveUpTGID.Cursor = Cursors.Default;
			cmdMoveUpTGID.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdMoveUpTGID.ForeColor = SystemColors.ControlText;
			cmdMoveUpTGID.Image = (Image)resources.GetObject("cmdMoveUpTGID.Image");
			cmdMoveUpTGID.Location = new Point(283, 83);
			cmdMoveUpTGID.Name = "cmdMoveUpTGID";
			cmdMoveUpTGID.RightToLeft = RightToLeft.No;
			cmdMoveUpTGID.Size = new Size(29, 27);
			cmdMoveUpTGID.TabIndex = 47;
			cmdMoveUpTGID.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdMoveUpTGID, "Move Up");
			cmdMoveUpTGID.UseVisualStyleBackColor = true;
			// 
			// cmdNewTGID
			// 
			cmdNewTGID.BackColor = SystemColors.Control;
			cmdNewTGID.Cursor = Cursors.Default;
			cmdNewTGID.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdNewTGID.ForeColor = SystemColors.ControlText;
			cmdNewTGID.Image = (Image)resources.GetObject("cmdNewTGID.Image");
			cmdNewTGID.Location = new Point(209, 83);
			cmdNewTGID.Name = "cmdNewTGID";
			cmdNewTGID.RightToLeft = RightToLeft.No;
			cmdNewTGID.Size = new Size(29, 27);
			cmdNewTGID.TabIndex = 45;
			cmdNewTGID.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdNewTGID, "New TGID");
			cmdNewTGID.UseVisualStyleBackColor = true;
			// 
			// cmdDelTGID
			// 
			cmdDelTGID.BackColor = SystemColors.Control;
			cmdDelTGID.Cursor = Cursors.Default;
			cmdDelTGID.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdDelTGID.ForeColor = SystemColors.ControlText;
			cmdDelTGID.Image = (Image)resources.GetObject("cmdDelTGID.Image");
			cmdDelTGID.Location = new Point(242, 83);
			cmdDelTGID.Name = "cmdDelTGID";
			cmdDelTGID.RightToLeft = RightToLeft.No;
			cmdDelTGID.Size = new Size(29, 27);
			cmdDelTGID.TabIndex = 46;
			cmdDelTGID.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdDelTGID, "Delete TGID");
			cmdDelTGID.UseVisualStyleBackColor = true;
			// 
			// cmdDeleteConvChan
			// 
			cmdDeleteConvChan.BackColor = SystemColors.Control;
			cmdDeleteConvChan.Cursor = Cursors.Default;
			cmdDeleteConvChan.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdDeleteConvChan.ForeColor = SystemColors.ControlText;
			cmdDeleteConvChan.Image = (Image)resources.GetObject("cmdDeleteConvChan.Image");
			cmdDeleteConvChan.Location = new Point(227, 90);
			cmdDeleteConvChan.Name = "cmdDeleteConvChan";
			cmdDeleteConvChan.RightToLeft = RightToLeft.No;
			cmdDeleteConvChan.Size = new Size(29, 27);
			cmdDeleteConvChan.TabIndex = 237;
			cmdDeleteConvChan.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdDeleteConvChan, "Delete Channel");
			cmdDeleteConvChan.UseVisualStyleBackColor = true;
			// 
			// cmdNewConvChannel
			// 
			cmdNewConvChannel.AccessibleDescription = "Add new channel ACCess";
			cmdNewConvChannel.BackColor = SystemColors.Control;
			cmdNewConvChannel.Cursor = Cursors.Default;
			cmdNewConvChannel.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdNewConvChannel.ForeColor = SystemColors.ControlText;
			cmdNewConvChannel.Image = (Image)resources.GetObject("cmdNewConvChannel.Image");
			cmdNewConvChannel.Location = new Point(194, 90);
			cmdNewConvChannel.Name = "cmdNewConvChannel";
			cmdNewConvChannel.RightToLeft = RightToLeft.No;
			cmdNewConvChannel.Size = new Size(29, 27);
			cmdNewConvChannel.TabIndex = 236;
			cmdNewConvChannel.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdNewConvChannel, "New Channel");
			cmdNewConvChannel.UseVisualStyleBackColor = true;
			// 
			// cmdConvChanMoveUp
			// 
			cmdConvChanMoveUp.BackColor = SystemColors.Control;
			cmdConvChanMoveUp.Cursor = Cursors.Default;
			cmdConvChanMoveUp.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdConvChanMoveUp.ForeColor = SystemColors.ControlText;
			cmdConvChanMoveUp.Image = (Image)resources.GetObject("cmdConvChanMoveUp.Image");
			cmdConvChanMoveUp.Location = new Point(284, 90);
			cmdConvChanMoveUp.Name = "cmdConvChanMoveUp";
			cmdConvChanMoveUp.RightToLeft = RightToLeft.No;
			cmdConvChanMoveUp.Size = new Size(29, 27);
			cmdConvChanMoveUp.TabIndex = 238;
			cmdConvChanMoveUp.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdConvChanMoveUp, "Move Channel Up");
			cmdConvChanMoveUp.UseVisualStyleBackColor = true;
			// 
			// cmdConvChannelMoveDown
			// 
			cmdConvChannelMoveDown.BackColor = SystemColors.Control;
			cmdConvChannelMoveDown.Cursor = Cursors.Default;
			cmdConvChannelMoveDown.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdConvChannelMoveDown.ForeColor = SystemColors.ControlText;
			cmdConvChannelMoveDown.Image = (Image)resources.GetObject("cmdConvChannelMoveDown.Image");
			cmdConvChannelMoveDown.Location = new Point(317, 90);
			cmdConvChannelMoveDown.Name = "cmdConvChannelMoveDown";
			cmdConvChannelMoveDown.RightToLeft = RightToLeft.No;
			cmdConvChannelMoveDown.Size = new Size(29, 27);
			cmdConvChannelMoveDown.TabIndex = 239;
			cmdConvChannelMoveDown.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdConvChannelMoveDown, "Move Channel Down");
			cmdConvChannelMoveDown.UseVisualStyleBackColor = true;
			// 
			// chkCnvPic
			// 
			chkCnvPic.BackColor = SystemColors.Control;
			chkCnvPic.Cursor = Cursors.Default;
			chkCnvPic.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkCnvPic.ForeColor = SystemColors.ControlText;
			chkCnvPic.Location = new Point(490, 470);
			chkCnvPic.Name = "chkCnvPic";
			chkCnvPic.RightToLeft = RightToLeft.No;
			chkCnvPic.Size = new Size(62, 17);
			chkCnvPic.TabIndex = 226;
			chkCnvPic.Text = "Use &Pic";
			ToolTip1.SetToolTip(chkCnvPic, "When in Virtaul Control Mode, this pic will be automatically displayed");
			chkCnvPic.UseVisualStyleBackColor = true;
			chkCnvPic.Visible = false;
			// 
			// chkCnvSysProtect
			// 
			chkCnvSysProtect.AutoSize = true;
			chkCnvSysProtect.ForeColor = Color.Red;
			chkCnvSysProtect.Location = new Point(16, 111);
			chkCnvSysProtect.Name = "chkCnvSysProtect";
			chkCnvSysProtect.Size = new Size(147, 18);
			chkCnvSysProtect.TabIndex = 384;
			chkCnvSysProtect.Text = "Enable System Protect (!)";
			ToolTip1.SetToolTip(chkCnvSysProtect, "This will prevent users from being able to make any changes to the system. CAUTIO" + "N: Once enabled, this system cannot be accessed by the user or software.");
			chkCnvSysProtect.UseVisualStyleBackColor = true;
			// 
			// cmbTrnSiteHoldTime
			// 
			cmbTrnSiteHoldTime.BackColor = SystemColors.Window;
			cmbTrnSiteHoldTime.Cursor = Cursors.Default;
			cmbTrnSiteHoldTime.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnSiteHoldTime.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnSiteHoldTime.ForeColor = SystemColors.WindowText;
			cmbTrnSiteHoldTime.Location = new Point(301, 69);
			cmbTrnSiteHoldTime.Name = "cmbTrnSiteHoldTime";
			cmbTrnSiteHoldTime.RightToLeft = RightToLeft.No;
			cmbTrnSiteHoldTime.Size = new Size(65, 22);
			cmbTrnSiteHoldTime.TabIndex = 149;
			ToolTip1.SetToolTip(cmbTrnSiteHoldTime, "Sets the hold time for a trunk site");
			// 
			// cmbTrnSysQK
			// 
			cmbTrnSysQK.BackColor = SystemColors.Window;
			cmbTrnSysQK.Cursor = Cursors.Default;
			cmbTrnSysQK.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnSysQK.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnSysQK.ForeColor = SystemColors.WindowText;
			cmbTrnSysQK.Location = new Point(241, 37);
			cmbTrnSysQK.Name = "cmbTrnSysQK";
			cmbTrnSysQK.RightToLeft = RightToLeft.No;
			cmbTrnSysQK.Size = new Size(64, 22);
			cmbTrnSysQK.TabIndex = 268;
			ToolTip1.SetToolTip(cmbTrnSysQK, "Sets the same quickkey for sites in the system");
			// 
			// cmbTrunkSysDelay
			// 
			cmbTrunkSysDelay.BackColor = SystemColors.Window;
			cmbTrunkSysDelay.Cursor = Cursors.Default;
			cmbTrunkSysDelay.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrunkSysDelay.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrunkSysDelay.ForeColor = SystemColors.WindowText;
			cmbTrunkSysDelay.Location = new Point(175, 37);
			cmbTrunkSysDelay.Name = "cmbTrunkSysDelay";
			cmbTrunkSysDelay.RightToLeft = RightToLeft.No;
			cmbTrunkSysDelay.Size = new Size(57, 22);
			cmbTrunkSysDelay.TabIndex = 23;
			ToolTip1.SetToolTip(cmbTrunkSysDelay, "Delay Time");
			// 
			// cmbConvState
			// 
			cmbConvState.BackColor = SystemColors.Window;
			cmbConvState.Cursor = Cursors.Default;
			cmbConvState.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbConvState.DropDownWidth = 125;
			cmbConvState.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbConvState.ForeColor = SystemColors.WindowText;
			cmbConvState.Location = new Point(407, 92);
			cmbConvState.Name = "cmbConvState";
			cmbConvState.RightToLeft = RightToLeft.No;
			cmbConvState.Size = new Size(120, 22);
			cmbConvState.TabIndex = 386;
			ToolTip1.SetToolTip(cmbConvState, "State selection for BCT15(X) only");
			// 
			// cmbConvStartupKey
			// 
			cmbConvStartupKey.BackColor = SystemColors.Window;
			cmbConvStartupKey.Cursor = Cursors.Default;
			cmbConvStartupKey.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbConvStartupKey.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbConvStartupKey.ForeColor = SystemColors.WindowText;
			cmbConvStartupKey.Location = new Point(320, 40);
			cmbConvStartupKey.Name = "cmbConvStartupKey";
			cmbConvStartupKey.RightToLeft = RightToLeft.No;
			cmbConvStartupKey.Size = new Size(65, 22);
			cmbConvStartupKey.TabIndex = 7;
			ToolTip1.SetToolTip(cmbConvStartupKey, "Startup key");
			// 
			// cmbQuickKey
			// 
			cmbQuickKey.BackColor = SystemColors.Window;
			cmbQuickKey.Cursor = Cursors.Default;
			cmbQuickKey.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbQuickKey.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbQuickKey.ForeColor = SystemColors.WindowText;
			cmbQuickKey.Location = new Point(168, 40);
			cmbQuickKey.Name = "cmbQuickKey";
			cmbQuickKey.RightToLeft = RightToLeft.No;
			cmbQuickKey.Size = new Size(65, 22);
			cmbQuickKey.TabIndex = 5;
			ToolTip1.SetToolTip(cmbQuickKey, "Conventional system quick key");
			// 
			// _cmdJustTGID_2
			// 
			_cmdJustTGID_2.BackColor = SystemColors.Control;
			_cmdJustTGID_2.Cursor = Cursors.Default;
			_cmdJustTGID_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTGID_2.ForeColor = SystemColors.ControlText;
			_cmdJustTGID_2.Image = (Image)resources.GetObject("_cmdJustTGID_2.Image");
			cmdJustTGID.SetIndex(_cmdJustTGID_2, 2);
			_cmdJustTGID_2.Location = new Point(161, 22);
			_cmdJustTGID_2.Name = "_cmdJustTGID_2";
			_cmdJustTGID_2.RightToLeft = RightToLeft.No;
			_cmdJustTGID_2.Size = new Size(17, 15);
			_cmdJustTGID_2.TabIndex = 37;
			_cmdJustTGID_2.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustTGID_2, "Justify Right");
			_cmdJustTGID_2.UseVisualStyleBackColor = true;
			// 
			// _cmdJustTGID_1
			// 
			_cmdJustTGID_1.BackColor = SystemColors.Control;
			_cmdJustTGID_1.Cursor = Cursors.Default;
			_cmdJustTGID_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTGID_1.ForeColor = SystemColors.ControlText;
			_cmdJustTGID_1.Image = (Image)resources.GetObject("_cmdJustTGID_1.Image");
			cmdJustTGID.SetIndex(_cmdJustTGID_1, 1);
			_cmdJustTGID_1.Location = new Point(141, 22);
			_cmdJustTGID_1.Name = "_cmdJustTGID_1";
			_cmdJustTGID_1.RightToLeft = RightToLeft.No;
			_cmdJustTGID_1.Size = new Size(17, 15);
			_cmdJustTGID_1.TabIndex = 36;
			_cmdJustTGID_1.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustTGID_1, "Justify Center");
			_cmdJustTGID_1.UseVisualStyleBackColor = true;
			// 
			// _cmdJustTGID_0
			// 
			_cmdJustTGID_0.BackColor = SystemColors.Control;
			_cmdJustTGID_0.Cursor = Cursors.Default;
			_cmdJustTGID_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTGID_0.ForeColor = SystemColors.ControlText;
			_cmdJustTGID_0.Image = (Image)resources.GetObject("_cmdJustTGID_0.Image");
			cmdJustTGID.SetIndex(_cmdJustTGID_0, 0);
			_cmdJustTGID_0.Location = new Point(121, 22);
			_cmdJustTGID_0.Name = "_cmdJustTGID_0";
			_cmdJustTGID_0.RightToLeft = RightToLeft.No;
			_cmdJustTGID_0.Size = new Size(17, 15);
			_cmdJustTGID_0.TabIndex = 35;
			_cmdJustTGID_0.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustTGID_0, "Justify Left");
			_cmdJustTGID_0.UseVisualStyleBackColor = true;
			// 
			// _cmdJustTGIDChan_2
			// 
			_cmdJustTGIDChan_2.BackColor = SystemColors.Control;
			_cmdJustTGIDChan_2.Cursor = Cursors.Default;
			_cmdJustTGIDChan_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTGIDChan_2.ForeColor = SystemColors.ControlText;
			_cmdJustTGIDChan_2.Image = (Image)resources.GetObject("_cmdJustTGIDChan_2.Image");
			cmdJustTGIDChan.SetIndex(_cmdJustTGIDChan_2, 2);
			_cmdJustTGIDChan_2.Location = new Point(93, 95);
			_cmdJustTGIDChan_2.Name = "_cmdJustTGIDChan_2";
			_cmdJustTGIDChan_2.RightToLeft = RightToLeft.No;
			_cmdJustTGIDChan_2.Size = new Size(17, 15);
			_cmdJustTGIDChan_2.TabIndex = 44;
			_cmdJustTGIDChan_2.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustTGIDChan_2, "Justify Right");
			_cmdJustTGIDChan_2.UseVisualStyleBackColor = true;
			// 
			// cmbTGIDGroupQuickkey
			// 
			cmbTGIDGroupQuickkey.BackColor = SystemColors.Window;
			cmbTGIDGroupQuickkey.Cursor = Cursors.Default;
			cmbTGIDGroupQuickkey.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTGIDGroupQuickkey.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTGIDGroupQuickkey.ForeColor = SystemColors.WindowText;
			cmbTGIDGroupQuickkey.Location = new Point(201, 38);
			cmbTGIDGroupQuickkey.Name = "cmbTGIDGroupQuickkey";
			cmbTGIDGroupQuickkey.RightToLeft = RightToLeft.No;
			cmbTGIDGroupQuickkey.Size = new Size(57, 22);
			cmbTGIDGroupQuickkey.TabIndex = 38;
			ToolTip1.SetToolTip(cmbTGIDGroupQuickkey, "System-wide quick key");
			// 
			// _cmdJustTGIDChan_1
			// 
			_cmdJustTGIDChan_1.BackColor = SystemColors.Control;
			_cmdJustTGIDChan_1.Cursor = Cursors.Default;
			_cmdJustTGIDChan_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTGIDChan_1.ForeColor = SystemColors.ControlText;
			_cmdJustTGIDChan_1.Image = (Image)resources.GetObject("_cmdJustTGIDChan_1.Image");
			cmdJustTGIDChan.SetIndex(_cmdJustTGIDChan_1, 1);
			_cmdJustTGIDChan_1.Location = new Point(73, 95);
			_cmdJustTGIDChan_1.Name = "_cmdJustTGIDChan_1";
			_cmdJustTGIDChan_1.RightToLeft = RightToLeft.No;
			_cmdJustTGIDChan_1.Size = new Size(17, 15);
			_cmdJustTGIDChan_1.TabIndex = 43;
			_cmdJustTGIDChan_1.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustTGIDChan_1, "Justify Center");
			_cmdJustTGIDChan_1.UseVisualStyleBackColor = true;
			// 
			// _cmdJustTGIDChan_0
			// 
			_cmdJustTGIDChan_0.BackColor = SystemColors.Control;
			_cmdJustTGIDChan_0.Cursor = Cursors.Default;
			_cmdJustTGIDChan_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTGIDChan_0.ForeColor = SystemColors.ControlText;
			_cmdJustTGIDChan_0.Image = (Image)resources.GetObject("_cmdJustTGIDChan_0.Image");
			cmdJustTGIDChan.SetIndex(_cmdJustTGIDChan_0, 0);
			_cmdJustTGIDChan_0.Location = new Point(53, 95);
			_cmdJustTGIDChan_0.Name = "_cmdJustTGIDChan_0";
			_cmdJustTGIDChan_0.RightToLeft = RightToLeft.No;
			_cmdJustTGIDChan_0.Size = new Size(17, 15);
			_cmdJustTGIDChan_0.TabIndex = 42;
			_cmdJustTGIDChan_0.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustTGIDChan_0, "Justify Left");
			_cmdJustTGIDChan_0.UseVisualStyleBackColor = true;
			// 
			// chkSimpleView
			// 
			chkSimpleView.BackColor = SystemColors.Control;
			chkSimpleView.Cursor = Cursors.Default;
			chkSimpleView.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSimpleView.ForeColor = SystemColors.ControlText;
			chkSimpleView.Location = new Point(13, 84);
			chkSimpleView.Name = "chkSimpleView";
			chkSimpleView.RightToLeft = RightToLeft.No;
			chkSimpleView.Size = new Size(89, 19);
			chkSimpleView.TabIndex = 268;
			chkSimpleView.Text = "Simple View";
			ToolTip1.SetToolTip(chkSimpleView, "Selecting this will reduce the number of columns shown in the channel grid");
			chkSimpleView.UseVisualStyleBackColor = true;
			// 
			// _cmdJustCnvGrp_2
			// 
			_cmdJustCnvGrp_2.BackColor = SystemColors.Control;
			_cmdJustCnvGrp_2.Cursor = Cursors.Default;
			_cmdJustCnvGrp_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustCnvGrp_2.ForeColor = SystemColors.ControlText;
			_cmdJustCnvGrp_2.Image = (Image)resources.GetObject("_cmdJustCnvGrp_2.Image");
			cmdJustCnvGrp.SetIndex(_cmdJustCnvGrp_2, 2);
			_cmdJustCnvGrp_2.Location = new Point(163, 20);
			_cmdJustCnvGrp_2.Name = "_cmdJustCnvGrp_2";
			_cmdJustCnvGrp_2.RightToLeft = RightToLeft.No;
			_cmdJustCnvGrp_2.Size = new Size(17, 15);
			_cmdJustCnvGrp_2.TabIndex = 223;
			_cmdJustCnvGrp_2.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustCnvGrp_2, "Justify Right");
			_cmdJustCnvGrp_2.UseVisualStyleBackColor = true;
			// 
			// _cmdJustCnvGrp_1
			// 
			_cmdJustCnvGrp_1.BackColor = SystemColors.Control;
			_cmdJustCnvGrp_1.Cursor = Cursors.Default;
			_cmdJustCnvGrp_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustCnvGrp_1.ForeColor = SystemColors.ControlText;
			_cmdJustCnvGrp_1.Image = (Image)resources.GetObject("_cmdJustCnvGrp_1.Image");
			cmdJustCnvGrp.SetIndex(_cmdJustCnvGrp_1, 1);
			_cmdJustCnvGrp_1.Location = new Point(143, 20);
			_cmdJustCnvGrp_1.Name = "_cmdJustCnvGrp_1";
			_cmdJustCnvGrp_1.RightToLeft = RightToLeft.No;
			_cmdJustCnvGrp_1.Size = new Size(17, 15);
			_cmdJustCnvGrp_1.TabIndex = 221;
			_cmdJustCnvGrp_1.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustCnvGrp_1, "Justify Center");
			_cmdJustCnvGrp_1.UseVisualStyleBackColor = true;
			// 
			// _cmdJustCnvGrp_0
			// 
			_cmdJustCnvGrp_0.BackColor = SystemColors.Control;
			_cmdJustCnvGrp_0.Cursor = Cursors.Default;
			_cmdJustCnvGrp_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustCnvGrp_0.ForeColor = SystemColors.ControlText;
			_cmdJustCnvGrp_0.Image = (Image)resources.GetObject("_cmdJustCnvGrp_0.Image");
			cmdJustCnvGrp.SetIndex(_cmdJustCnvGrp_0, 0);
			_cmdJustCnvGrp_0.Location = new Point(123, 20);
			_cmdJustCnvGrp_0.Name = "_cmdJustCnvGrp_0";
			_cmdJustCnvGrp_0.RightToLeft = RightToLeft.No;
			_cmdJustCnvGrp_0.Size = new Size(17, 15);
			_cmdJustCnvGrp_0.TabIndex = 219;
			_cmdJustCnvGrp_0.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJustCnvGrp_0, "Justify Left");
			_cmdJustCnvGrp_0.UseVisualStyleBackColor = true;
			// 
			// cmbConvGroupQuickKey
			// 
			cmbConvGroupQuickKey.BackColor = SystemColors.Window;
			cmbConvGroupQuickKey.Cursor = Cursors.Default;
			cmbConvGroupQuickKey.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbConvGroupQuickKey.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbConvGroupQuickKey.ForeColor = SystemColors.WindowText;
			cmbConvGroupQuickKey.Location = new Point(203, 35);
			cmbConvGroupQuickKey.Name = "cmbConvGroupQuickKey";
			cmbConvGroupQuickKey.RightToLeft = RightToLeft.No;
			cmbConvGroupQuickKey.Size = new Size(57, 22);
			cmbConvGroupQuickKey.TabIndex = 227;
			ToolTip1.SetToolTip(cmbConvGroupQuickKey, "Group quick key");
			// 
			// _cmdJust_0
			// 
			_cmdJust_0.BackColor = SystemColors.Control;
			_cmdJust_0.Cursor = Cursors.Default;
			_cmdJust_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJust_0.ForeColor = SystemColors.ControlText;
			_cmdJust_0.Image = (Image)resources.GetObject("_cmdJust_0.Image");
			cmdJust.SetIndex(_cmdJust_0, 0);
			_cmdJust_0.Location = new Point(52, 105);
			_cmdJust_0.Name = "_cmdJust_0";
			_cmdJust_0.RightToLeft = RightToLeft.No;
			_cmdJust_0.Size = new Size(17, 15);
			_cmdJust_0.TabIndex = 232;
			_cmdJust_0.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJust_0, "Justify Left");
			_cmdJust_0.UseVisualStyleBackColor = true;
			// 
			// _cmdJust_1
			// 
			_cmdJust_1.BackColor = SystemColors.Control;
			_cmdJust_1.Cursor = Cursors.Default;
			_cmdJust_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJust_1.ForeColor = SystemColors.ControlText;
			_cmdJust_1.Image = (Image)resources.GetObject("_cmdJust_1.Image");
			cmdJust.SetIndex(_cmdJust_1, 1);
			_cmdJust_1.Location = new Point(72, 105);
			_cmdJust_1.Name = "_cmdJust_1";
			_cmdJust_1.RightToLeft = RightToLeft.No;
			_cmdJust_1.Size = new Size(17, 15);
			_cmdJust_1.TabIndex = 233;
			_cmdJust_1.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJust_1, "Justify Center");
			_cmdJust_1.UseVisualStyleBackColor = true;
			// 
			// _cmdJust_2
			// 
			_cmdJust_2.BackColor = SystemColors.Control;
			_cmdJust_2.Cursor = Cursors.Default;
			_cmdJust_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJust_2.ForeColor = SystemColors.ControlText;
			_cmdJust_2.Image = (Image)resources.GetObject("_cmdJust_2.Image");
			cmdJust.SetIndex(_cmdJust_2, 2);
			_cmdJust_2.Location = new Point(92, 105);
			_cmdJust_2.Name = "_cmdJust_2";
			_cmdJust_2.RightToLeft = RightToLeft.No;
			_cmdJust_2.Size = new Size(17, 15);
			_cmdJust_2.TabIndex = 234;
			_cmdJust_2.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(_cmdJust_2, "Justify Right");
			_cmdJust_2.UseVisualStyleBackColor = true;
			// 
			// tabTrunkSite
			// 
			tabTrunkSite.AllowDrop = true;
			tabTrunkSite.Controls.Add(_tabTrunkSite_TabPage0);
			tabTrunkSite.Controls.Add(_tabTrunkSite_TabPage1);
			tabTrunkSite.Controls.Add(_tabTrunkSite_TabPage2);
			tabTrunkSite.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			tabTrunkSite.HotTrack = true;
			tabTrunkSite.ImeMode = ImeMode.On;
			tabTrunkSite.ItemSize = new Size(42, 18);
			tabTrunkSite.Location = new Point(16, 145);
			tabTrunkSite.Name = "tabTrunkSite";
			tabTrunkSite.SelectedIndex = 0;
			tabTrunkSite.Size = new Size(120, 55);
			tabTrunkSite.TabIndex = 121;
			tabTrunkSite.Visible = false;
			// 
			// _tabTrunkSite_TabPage0
			// 
			_tabTrunkSite_TabPage0.Controls.Add(cmbSiteState);
			_tabTrunkSite_TabPage0.Controls.Add(Label1);
			_tabTrunkSite_TabPage0.Controls.Add(lblSiteNote1);
			_tabTrunkSite_TabPage0.Controls.Add(cmbTrnP25Wait);
			_tabTrunkSite_TabPage0.Controls.Add(Label5);
			_tabTrunkSite_TabPage0.Controls.Add(_Label28_18);
			_tabTrunkSite_TabPage0.Controls.Add(Frame9);
			_tabTrunkSite_TabPage0.Controls.Add(Frame12);
			_tabTrunkSite_TabPage0.Controls.Add(txtTrunkSiteName);
			_tabTrunkSite_TabPage0.Controls.Add(cmbSiteQK);
			_tabTrunkSite_TabPage0.Controls.Add(chkTrnSiteLO);
			_tabTrunkSite_TabPage0.Controls.Add(cmbTrnModMode);
			_tabTrunkSite_TabPage0.Controls.Add(chkTrnSiteAtt);
			_tabTrunkSite_TabPage0.Controls.Add(chkControlChanOnly);
			_tabTrunkSite_TabPage0.Controls.Add(cmbTrnSiteType);
			_tabTrunkSite_TabPage0.Controls.Add(cmbTrnSiteHoldTime);
			_tabTrunkSite_TabPage0.Controls.Add(cmbTrnSiteStartupKey);
			_tabTrunkSite_TabPage0.Controls.Add(_cmdJustTrnSite_2);
			_tabTrunkSite_TabPage0.Controls.Add(_cmdJustTrnSite_1);
			_tabTrunkSite_TabPage0.Controls.Add(_cmdJustTrnSite_0);
			_tabTrunkSite_TabPage0.Controls.Add(_cmdFreeGQK_4);
			_tabTrunkSite_TabPage0.Controls.Add(_cmbAPCO_2);
			_tabTrunkSite_TabPage0.Controls.Add(_cmbAPCO_3);
			_tabTrunkSite_TabPage0.Controls.Add(_Label28_17);
			_tabTrunkSite_TabPage0.Location = new Point(4, 22);
			_tabTrunkSite_TabPage0.Name = "_tabTrunkSite_TabPage0";
			_tabTrunkSite_TabPage0.Size = new Size(112, 29);
			_tabTrunkSite_TabPage0.TabIndex = 0;
			_tabTrunkSite_TabPage0.Text = "Site Setup";
			// 
			// cmbSiteState
			// 
			cmbSiteState.BackColor = SystemColors.Window;
			cmbSiteState.Cursor = Cursors.Default;
			cmbSiteState.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSiteState.DropDownWidth = 125;
			cmbSiteState.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSiteState.ForeColor = SystemColors.WindowText;
			cmbSiteState.Location = new Point(547, 29);
			cmbSiteState.Name = "cmbSiteState";
			cmbSiteState.RightToLeft = RightToLeft.No;
			cmbSiteState.Size = new Size(87, 22);
			cmbSiteState.TabIndex = 276;
			// 
			// cmbTrnP25Wait
			// 
			cmbTrnP25Wait.BackColor = SystemColors.Window;
			cmbTrnP25Wait.Cursor = Cursors.Default;
			cmbTrnP25Wait.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnP25Wait.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnP25Wait.ForeColor = SystemColors.WindowText;
			cmbTrnP25Wait.Location = new Point(467, 69);
			cmbTrnP25Wait.Name = "cmbTrnP25Wait";
			cmbTrnP25Wait.RightToLeft = RightToLeft.No;
			cmbTrnP25Wait.Size = new Size(73, 22);
			cmbTrnP25Wait.TabIndex = 273;
			// 
			// Frame9
			// 
			Frame9.BackColor = SystemColors.Control;
			Frame9.Controls.Add(grdReband);
			Frame9.Controls.Add(cmdAutoCalcBP);
			Frame9.Controls.Add(_Label28_6);
			Frame9.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame9.ForeColor = SystemColors.ControlText;
			Frame9.Location = new Point(13, 281);
			Frame9.Name = "Frame9";
			Frame9.RightToLeft = RightToLeft.No;
			Frame9.Size = new Size(549, 199);
			Frame9.TabIndex = 130;
			Frame9.TabStop = false;
			Frame9.Text = "System Band Plan";
			// 
			// grdReband
			// 
			grdReband.AllowUserToAddRows = false;
			grdReband.AllowUserToDeleteRows = false;
			grdReband.AllowUserToResizeColumns = false;
			grdReband.AllowUserToResizeRows = false;
			grdReband.BackgroundColor = SystemColors.ControlLight;
			grdReband.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdReband.Columns.AddRange(new DataGridViewColumn[] { grdReband_LowFreq, grdReband_UpperFreq, grdReband_Step, grdReband_Offset });
			grdReband.Location = new Point(19, 24);
			grdReband.Name = "grdReband";
			grdReband.RowHeadersVisible = false;
			grdReband.ScrollBars = ScrollBars.None;
			grdReband.Size = new Size(345, 160);
			grdReband.TabIndex = 277;
			// 
			// grdReband_LowFreq
			// 
			grdReband_LowFreq.HeaderText = "Lower Freq";
			grdReband_LowFreq.MaxInputLength = 9;
			grdReband_LowFreq.Name = "grdReband_LowFreq";
			grdReband_LowFreq.SortMode = DataGridViewColumnSortMode.NotSortable;
			grdReband_LowFreq.Width = 90;
			// 
			// grdReband_UpperFreq
			// 
			grdReband_UpperFreq.HeaderText = "Upper Freq";
			grdReband_UpperFreq.MaxInputLength = 9;
			grdReband_UpperFreq.Name = "grdReband_UpperFreq";
			grdReband_UpperFreq.Resizable = DataGridViewTriState.False;
			grdReband_UpperFreq.SortMode = DataGridViewColumnSortMode.NotSortable;
			grdReband_UpperFreq.Width = 90;
			// 
			// grdReband_Step
			// 
			grdReband_Step.FillWeight = 40.0f;
			grdReband_Step.HeaderText = "Step";
			grdReband_Step.Name = "grdReband_Step";
			grdReband_Step.Resizable = DataGridViewTriState.True;
			grdReband_Step.SortMode = DataGridViewColumnSortMode.Automatic;
			grdReband_Step.Width = 60;
			// 
			// grdReband_Offset
			// 
			grdReband_Offset.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			grdReband_Offset.HeaderText = "Offset";
			grdReband_Offset.Name = "grdReband_Offset";
			grdReband_Offset.Resizable = DataGridViewTriState.True;
			// 
			// Frame12
			// 
			Frame12.BackColor = SystemColors.Control;
			Frame12.Controls.Add(chkTrnGPSEnable);
			Frame12.Controls.Add(cmdTrnSiteEditGPS);
			Frame12.Controls.Add(_Label28_5);
			Frame12.Controls.Add(_Label28_4);
			Frame12.Controls.Add(_Label28_3);
			Frame12.Controls.Add(lblTrnRange);
			Frame12.Controls.Add(lblTrnLong);
			Frame12.Controls.Add(lblTrnLat);
			Frame12.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame12.ForeColor = SystemColors.ControlText;
			Frame12.Location = new Point(12, 159);
			Frame12.Name = "Frame12";
			Frame12.RightToLeft = RightToLeft.No;
			Frame12.Size = new Size(551, 121);
			Frame12.TabIndex = 133;
			Frame12.TabStop = false;
			Frame12.Text = "GPS";
			// 
			// chkTrnGPSEnable
			// 
			chkTrnGPSEnable.BackColor = SystemColors.Control;
			chkTrnGPSEnable.Cursor = Cursors.Default;
			chkTrnGPSEnable.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkTrnGPSEnable.ForeColor = SystemColors.ControlText;
			chkTrnGPSEnable.Location = new Point(12, 16);
			chkTrnGPSEnable.Name = "chkTrnGPSEnable";
			chkTrnGPSEnable.RightToLeft = RightToLeft.No;
			chkTrnGPSEnable.Size = new Size(137, 17);
			chkTrnGPSEnable.TabIndex = 135;
			chkTrnGPSEnable.Text = "&Use GPS with this site";
			chkTrnGPSEnable.UseVisualStyleBackColor = true;
			// 
			// cmdTrnSiteEditGPS
			// 
			cmdTrnSiteEditGPS.BackColor = SystemColors.Control;
			cmdTrnSiteEditGPS.Cursor = Cursors.Default;
			cmdTrnSiteEditGPS.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdTrnSiteEditGPS.ForeColor = SystemColors.ControlText;
			cmdTrnSiteEditGPS.Location = new Point(380, 84);
			cmdTrnSiteEditGPS.Name = "cmdTrnSiteEditGPS";
			cmdTrnSiteEditGPS.RightToLeft = RightToLeft.No;
			cmdTrnSiteEditGPS.Size = new Size(105, 25);
			cmdTrnSiteEditGPS.TabIndex = 134;
			cmdTrnSiteEditGPS.Text = "&Edit Loc && Range";
			cmdTrnSiteEditGPS.UseVisualStyleBackColor = true;
			// 
			// lblTrnRange
			// 
			lblTrnRange.AutoSize = true;
			lblTrnRange.BackColor = SystemColors.Control;
			lblTrnRange.Cursor = Cursors.Default;
			lblTrnRange.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTrnRange.ForeColor = SystemColors.ControlText;
			lblTrnRange.Location = new Point(118, 73);
			lblTrnRange.Name = "lblTrnRange";
			lblTrnRange.RightToLeft = RightToLeft.No;
			lblTrnRange.Size = new Size(64, 14);
			lblTrnRange.TabIndex = 138;
			lblTrnRange.Text = "lblTrnRange";
			// 
			// lblTrnLong
			// 
			lblTrnLong.AutoSize = true;
			lblTrnLong.BackColor = SystemColors.Control;
			lblTrnLong.Cursor = Cursors.Default;
			lblTrnLong.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTrnLong.ForeColor = SystemColors.ControlText;
			lblTrnLong.Location = new Point(118, 57);
			lblTrnLong.Name = "lblTrnLong";
			lblTrnLong.RightToLeft = RightToLeft.No;
			lblTrnLong.Size = new Size(57, 14);
			lblTrnLong.TabIndex = 137;
			lblTrnLong.Text = "lblTrnLong";
			// 
			// lblTrnLat
			// 
			lblTrnLat.AutoSize = true;
			lblTrnLat.BackColor = SystemColors.Control;
			lblTrnLat.Cursor = Cursors.Default;
			lblTrnLat.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTrnLat.ForeColor = SystemColors.ControlText;
			lblTrnLat.Location = new Point(118, 41);
			lblTrnLat.Name = "lblTrnLat";
			lblTrnLat.RightToLeft = RightToLeft.No;
			lblTrnLat.Size = new Size(48, 14);
			lblTrnLat.TabIndex = 136;
			lblTrnLat.Text = "lblTrnLat";
			// 
			// txtTrunkSiteName
			// 
			txtTrunkSiteName.AcceptsReturn = true;
			txtTrunkSiteName.BackColor = SystemColors.Window;
			txtTrunkSiteName.Cursor = Cursors.IBeam;
			txtTrunkSiteName.Font = new Font("Lucida Console", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtTrunkSiteName.ForeColor = SystemColors.WindowText;
			txtTrunkSiteName.Location = new Point(12, 31);
			txtTrunkSiteName.MaxLength = 16;
			txtTrunkSiteName.Name = "txtTrunkSiteName";
			txtTrunkSiteName.RightToLeft = RightToLeft.No;
			txtTrunkSiteName.Size = new Size(145, 18);
			txtTrunkSiteName.TabIndex = 142;
			txtTrunkSiteName.Text = "txtTrunkSiteName";
			// 
			// cmbSiteQK
			// 
			cmbSiteQK.BackColor = SystemColors.Window;
			cmbSiteQK.Cursor = Cursors.Default;
			cmbSiteQK.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbSiteQK.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbSiteQK.ForeColor = SystemColors.WindowText;
			cmbSiteQK.Location = new Point(165, 29);
			cmbSiteQK.Name = "cmbSiteQK";
			cmbSiteQK.RightToLeft = RightToLeft.No;
			cmbSiteQK.Size = new Size(65, 22);
			cmbSiteQK.TabIndex = 143;
			// 
			// chkTrnSiteLO
			// 
			chkTrnSiteLO.BackColor = SystemColors.Control;
			chkTrnSiteLO.Cursor = Cursors.Default;
			chkTrnSiteLO.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkTrnSiteLO.ForeColor = Color.FromArgb(192, 0, 0);
			chkTrnSiteLO.Location = new Point(12, 103);
			chkTrnSiteLO.Name = "chkTrnSiteLO";
			chkTrnSiteLO.RightToLeft = RightToLeft.No;
			chkTrnSiteLO.Size = new Size(105, 17);
			chkTrnSiteLO.TabIndex = 144;
			chkTrnSiteLO.Text = "Locked Out";
			chkTrnSiteLO.UseVisualStyleBackColor = true;
			// 
			// cmbTrnModMode
			// 
			cmbTrnModMode.BackColor = SystemColors.Window;
			cmbTrnModMode.Cursor = Cursors.Default;
			cmbTrnModMode.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnModMode.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnModMode.ForeColor = SystemColors.WindowText;
			cmbTrnModMode.Location = new Point(381, 69);
			cmbTrnModMode.Name = "cmbTrnModMode";
			cmbTrnModMode.RightToLeft = RightToLeft.No;
			cmbTrnModMode.Size = new Size(73, 22);
			cmbTrnModMode.TabIndex = 145;
			// 
			// chkTrnSiteAtt
			// 
			chkTrnSiteAtt.BackColor = SystemColors.Control;
			chkTrnSiteAtt.Cursor = Cursors.Default;
			chkTrnSiteAtt.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkTrnSiteAtt.ForeColor = SystemColors.ControlText;
			chkTrnSiteAtt.Location = new Point(12, 119);
			chkTrnSiteAtt.Name = "chkTrnSiteAtt";
			chkTrnSiteAtt.RightToLeft = RightToLeft.No;
			chkTrnSiteAtt.Size = new Size(113, 17);
			chkTrnSiteAtt.TabIndex = 146;
			chkTrnSiteAtt.Text = "&20dB Attenuation";
			chkTrnSiteAtt.UseVisualStyleBackColor = true;
			// 
			// chkControlChanOnly
			// 
			chkControlChanOnly.BackColor = SystemColors.Control;
			chkControlChanOnly.Cursor = Cursors.Default;
			chkControlChanOnly.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkControlChanOnly.ForeColor = SystemColors.ControlText;
			chkControlChanOnly.Location = new Point(12, 135);
			chkControlChanOnly.Name = "chkControlChanOnly";
			chkControlChanOnly.RightToLeft = RightToLeft.No;
			chkControlChanOnly.Size = new Size(129, 17);
			chkControlChanOnly.TabIndex = 147;
			chkControlChanOnly.Text = "C&ontrol Channel Only";
			chkControlChanOnly.UseVisualStyleBackColor = true;
			// 
			// cmbTrnSiteType
			// 
			cmbTrnSiteType.BackColor = SystemColors.Window;
			cmbTrnSiteType.Cursor = Cursors.Default;
			cmbTrnSiteType.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnSiteType.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnSiteType.ForeColor = SystemColors.WindowText;
			cmbTrnSiteType.Location = new Point(13, 69);
			cmbTrnSiteType.Name = "cmbTrnSiteType";
			cmbTrnSiteType.RightToLeft = RightToLeft.No;
			cmbTrnSiteType.Size = new Size(225, 22);
			cmbTrnSiteType.TabIndex = 148;
			// 
			// cmbTrnSiteStartupKey
			// 
			cmbTrnSiteStartupKey.BackColor = SystemColors.Window;
			cmbTrnSiteStartupKey.Cursor = Cursors.Default;
			cmbTrnSiteStartupKey.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnSiteStartupKey.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnSiteStartupKey.ForeColor = SystemColors.WindowText;
			cmbTrnSiteStartupKey.Location = new Point(300, 29);
			cmbTrnSiteStartupKey.Name = "cmbTrnSiteStartupKey";
			cmbTrnSiteStartupKey.RightToLeft = RightToLeft.No;
			cmbTrnSiteStartupKey.Size = new Size(65, 22);
			cmbTrnSiteStartupKey.TabIndex = 150;
			// 
			// _cmdFreeGQK_4
			// 
			_cmdFreeGQK_4.BackColor = SystemColors.Control;
			_cmdFreeGQK_4.Cursor = Cursors.Default;
			_cmdFreeGQK_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdFreeGQK_4.ForeColor = SystemColors.ControlText;
			cmdFreeGQK.SetIndex(_cmdFreeGQK_4, 4);
			_cmdFreeGQK_4.Location = new Point(233, 28);
			_cmdFreeGQK_4.Name = "_cmdFreeGQK_4";
			_cmdFreeGQK_4.RightToLeft = RightToLeft.No;
			_cmdFreeGQK_4.Size = new Size(64, 23);
			_cmdFreeGQK_4.TabIndex = 154;
			_cmdFreeGQK_4.Text = "Fi&nd Free";
			_cmdFreeGQK_4.UseVisualStyleBackColor = true;
			// 
			// _cmbAPCO_2
			// 
			_cmbAPCO_2.BackColor = SystemColors.Window;
			_cmbAPCO_2.Cursor = Cursors.Default;
			_cmbAPCO_2.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbAPCO_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbAPCO_2.ForeColor = SystemColors.WindowText;
			cmbAPCO.SetIndex(_cmbAPCO_2, 2);
			_cmbAPCO_2.Location = new Point(380, 29);
			_cmbAPCO_2.Name = "_cmbAPCO_2";
			_cmbAPCO_2.RightToLeft = RightToLeft.No;
			_cmbAPCO_2.Size = new Size(73, 22);
			_cmbAPCO_2.TabIndex = 270;
			// 
			// _cmbAPCO_3
			// 
			_cmbAPCO_3.BackColor = SystemColors.Window;
			_cmbAPCO_3.Cursor = Cursors.Default;
			_cmbAPCO_3.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbAPCO_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbAPCO_3.ForeColor = SystemColors.WindowText;
			cmbAPCO.SetIndex(_cmbAPCO_3, 3);
			_cmbAPCO_3.Location = new Point(466, 29);
			_cmbAPCO_3.Name = "_cmbAPCO_3";
			_cmbAPCO_3.RightToLeft = RightToLeft.No;
			_cmbAPCO_3.Size = new Size(73, 22);
			_cmbAPCO_3.TabIndex = 271;
			// 
			// _tabTrunkSite_TabPage1
			// 
			_tabTrunkSite_TabPage1.Controls.Add(grdTrunkFreq);
			_tabTrunkSite_TabPage1.Controls.Add(cmdEZGrabTrunk);
			_tabTrunkSite_TabPage1.Controls.Add(cmdDeleteTrunkFreq);
			_tabTrunkSite_TabPage1.Controls.Add(cmdNewTrunkFreq);
			_tabTrunkSite_TabPage1.Location = new Point(4, 22);
			_tabTrunkSite_TabPage1.Name = "_tabTrunkSite_TabPage1";
			_tabTrunkSite_TabPage1.Size = new Size(112, 29);
			_tabTrunkSite_TabPage1.TabIndex = 1;
			_tabTrunkSite_TabPage1.Text = "Trunk Frequencies";
			// 
			// grdTrunkFreq
			// 
			grdTrunkFreq.AccessibleDescription = "This grid contains every TGID channel programmied into this group";
			grdTrunkFreq.AccessibleName = "TGID Channels";
			grdTrunkFreq.AllowUserToAddRows = false;
			grdTrunkFreq.AllowUserToResizeRows = false;
			grdTrunkFreq.BackgroundColor = SystemColors.MenuBar;
			grdTrunkFreq.BorderStyle = BorderStyle.Fixed3D;
			DataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.TopCenter;
			DataGridViewCellStyle1.BackColor = SystemColors.Control;
			DataGridViewCellStyle1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			DataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
			DataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
			DataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
			DataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
			grdTrunkFreq.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1;
			grdTrunkFreq.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdTrunkFreq.Columns.AddRange(new DataGridViewColumn[] { grdTrunkFreq_Freq, grdTrunkFreq_LCN, grdTrunkFreq_LO, grdTrunkFreq_VolOffset, grdTrunkFreq_NumTag });
			grdTrunkFreq.ImeMode = ImeMode.Off;
			grdTrunkFreq.Location = new Point(47, 36);
			grdTrunkFreq.Name = "grdTrunkFreq";
			grdTrunkFreq.RowHeadersVisible = false;
			grdTrunkFreq.ScrollBars = ScrollBars.Vertical;
			grdTrunkFreq.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grdTrunkFreq.ShowCellToolTips = false;
			grdTrunkFreq.Size = new Size(378, 301);
			grdTrunkFreq.TabIndex = 267;
			// 
			// grdTrunkFreq_Freq
			// 
			grdTrunkFreq_Freq.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			grdTrunkFreq_Freq.HeaderText = "Frequency";
			grdTrunkFreq_Freq.MaxInputLength = 15;
			grdTrunkFreq_Freq.Name = "grdTrunkFreq_Freq";
			// 
			// grdTrunkFreq_LCN
			// 
			DataGridViewCellStyle2.Format = "##";
			DataGridViewCellStyle2.NullValue = "0";
			grdTrunkFreq_LCN.DefaultCellStyle = DataGridViewCellStyle2;
			grdTrunkFreq_LCN.HeaderText = "LCN";
			grdTrunkFreq_LCN.MaxInputLength = 2;
			grdTrunkFreq_LCN.Name = "grdTrunkFreq_LCN";
			grdTrunkFreq_LCN.Width = 50;
			// 
			// grdTrunkFreq_LO
			// 
			grdTrunkFreq_LO.HeaderText = "L/O";
			grdTrunkFreq_LO.Name = "grdTrunkFreq_LO";
			grdTrunkFreq_LO.SortMode = DataGridViewColumnSortMode.Automatic;
			grdTrunkFreq_LO.Width = 40;
			// 
			// grdTrunkFreq_VolOffset
			// 
			grdTrunkFreq_VolOffset.HeaderText = "Vol Adj";
			grdTrunkFreq_VolOffset.Name = "grdTrunkFreq_VolOffset";
			grdTrunkFreq_VolOffset.SortMode = DataGridViewColumnSortMode.Automatic;
			grdTrunkFreq_VolOffset.Width = 60;
			// 
			// grdTrunkFreq_NumTag
			// 
			grdTrunkFreq_NumTag.HeaderText = "Num Tag";
			grdTrunkFreq_NumTag.MaxInputLength = 4;
			grdTrunkFreq_NumTag.Name = "grdTrunkFreq_NumTag";
			grdTrunkFreq_NumTag.Width = 65;
			// 
			// cmdEZGrabTrunk
			// 
			cmdEZGrabTrunk.BackColor = SystemColors.Control;
			cmdEZGrabTrunk.Cursor = Cursors.Default;
			cmdEZGrabTrunk.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			cmdEZGrabTrunk.ForeColor = SystemColors.ControlText;
			cmdEZGrabTrunk.Location = new Point(47, 5);
			cmdEZGrabTrunk.Name = "cmdEZGrabTrunk";
			cmdEZGrabTrunk.RightToLeft = RightToLeft.No;
			cmdEZGrabTrunk.Size = new Size(86, 26);
			cmdEZGrabTrunk.TabIndex = 129;
			cmdEZGrabTrunk.Text = "EZ-Grab!";
			cmdEZGrabTrunk.UseVisualStyleBackColor = true;
			// 
			// cmdDeleteTrunkFreq
			// 
			cmdDeleteTrunkFreq.BackColor = SystemColors.Control;
			cmdDeleteTrunkFreq.Cursor = Cursors.Default;
			cmdDeleteTrunkFreq.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdDeleteTrunkFreq.ForeColor = SystemColors.ControlText;
			cmdDeleteTrunkFreq.Image = (Image)resources.GetObject("cmdDeleteTrunkFreq.Image");
			cmdDeleteTrunkFreq.Location = new Point(6, 82);
			cmdDeleteTrunkFreq.Name = "cmdDeleteTrunkFreq";
			cmdDeleteTrunkFreq.RightToLeft = RightToLeft.No;
			cmdDeleteTrunkFreq.Size = new Size(29, 29);
			cmdDeleteTrunkFreq.TabIndex = 123;
			cmdDeleteTrunkFreq.UseVisualStyleBackColor = true;
			// 
			// cmdNewTrunkFreq
			// 
			cmdNewTrunkFreq.BackColor = SystemColors.Control;
			cmdNewTrunkFreq.Cursor = Cursors.Default;
			cmdNewTrunkFreq.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdNewTrunkFreq.ForeColor = SystemColors.ControlText;
			cmdNewTrunkFreq.Image = (Image)resources.GetObject("cmdNewTrunkFreq.Image");
			cmdNewTrunkFreq.Location = new Point(6, 51);
			cmdNewTrunkFreq.Name = "cmdNewTrunkFreq";
			cmdNewTrunkFreq.RightToLeft = RightToLeft.No;
			cmdNewTrunkFreq.Size = new Size(29, 29);
			cmdNewTrunkFreq.TabIndex = 122;
			cmdNewTrunkFreq.UseVisualStyleBackColor = true;
			// 
			// _tabTrunkSite_TabPage2
			// 
			_tabTrunkSite_TabPage2.Controls.Add(grdAPCO);
			_tabTrunkSite_TabPage2.Controls.Add(_Label59_16);
			_tabTrunkSite_TabPage2.Location = new Point(4, 22);
			_tabTrunkSite_TabPage2.Name = "_tabTrunkSite_TabPage2";
			_tabTrunkSite_TabPage2.Size = new Size(112, 29);
			_tabTrunkSite_TabPage2.TabIndex = 2;
			_tabTrunkSite_TabPage2.Text = "APCO Band Plan";
			// 
			// grdAPCO
			// 
			grdAPCO.AllowUserToAddRows = false;
			grdAPCO.AllowUserToDeleteRows = false;
			grdAPCO.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdAPCO.Columns.AddRange(new DataGridViewColumn[] { grdAPCO_Num, grdAPCOFreq, grdAPCO_Step });
			grdAPCO.Location = new Point(13, 37);
			grdAPCO.Name = "grdAPCO";
			grdAPCO.RowHeadersVisible = false;
			grdAPCO.ScrollBars = ScrollBars.None;
			grdAPCO.Size = new Size(234, 425);
			grdAPCO.TabIndex = 192;
			// 
			// grdAPCO_Num
			// 
			grdAPCO_Num.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
			grdAPCO_Num.HeaderText = "Position";
			grdAPCO_Num.Name = "grdAPCO_Num";
			grdAPCO_Num.ReadOnly = true;
			grdAPCO_Num.Width = 69;
			// 
			// grdAPCOFreq
			// 
			grdAPCOFreq.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			grdAPCOFreq.HeaderText = "Frequency (MHz)";
			grdAPCOFreq.MaxInputLength = 9;
			grdAPCOFreq.Name = "grdAPCOFreq";
			grdAPCOFreq.SortMode = DataGridViewColumnSortMode.NotSortable;
			grdAPCOFreq.Width = 87;
			// 
			// grdAPCO_Step
			// 
			grdAPCO_Step.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			grdAPCO_Step.HeaderText = "Spacing (Khz)";
			grdAPCO_Step.MaxInputLength = 9;
			grdAPCO_Step.Name = "grdAPCO_Step";
			grdAPCO_Step.SortMode = DataGridViewColumnSortMode.NotSortable;
			grdAPCO_Step.Width = 74;
			// 
			// _Label59_16
			// 
			_Label59_16.AutoSize = true;
			_Label59_16.BackColor = SystemColors.Control;
			_Label59_16.Cursor = Cursors.Default;
			_Label59_16.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label59_16.ForeColor = SystemColors.ControlText;
			Label59.SetIndex(_Label59_16, 16);
			_Label59_16.Location = new Point(7, 16);
			_Label59_16.Name = "_Label59_16";
			_Label59_16.RightToLeft = RightToLeft.No;
			_Label59_16.Size = new Size(306, 14);
			_Label59_16.TabIndex = 191;
			_Label59_16.Text = "Applicable to full P25 systems && digital capable scanners only.";
			_Label59_16.TextAlign = ContentAlignment.TopCenter;
			// 
			// frmTrunkSys
			// 
			frmTrunkSys.BackColor = SystemColors.Control;
			frmTrunkSys.Controls.Add(cmbTrnSysQK);
			frmTrunkSys.Controls.Add(Label13);
			frmTrunkSys.Controls.Add(GroupBox1);
			frmTrunkSys.Controls.Add(cmbTrnSysType);
			frmTrunkSys.Controls.Add(_cmdJustTrnSys_0);
			frmTrunkSys.Controls.Add(_cmdJustTrnSys_1);
			frmTrunkSys.Controls.Add(_cmdJustTrnSys_2);
			frmTrunkSys.Controls.Add(_chkQGLTrn_10);
			frmTrunkSys.Controls.Add(_chkQGLTrn_9);
			frmTrunkSys.Controls.Add(_chkQGLTrn_8);
			frmTrunkSys.Controls.Add(_chkQGLTrn_7);
			frmTrunkSys.Controls.Add(_chkQGLTrn_6);
			frmTrunkSys.Controls.Add(_chkQGLTrn_5);
			frmTrunkSys.Controls.Add(_chkQGLTrn_4);
			frmTrunkSys.Controls.Add(_chkQGLTrn_3);
			frmTrunkSys.Controls.Add(_chkQGLTrn_2);
			frmTrunkSys.Controls.Add(_chkQGLTrn_1);
			frmTrunkSys.Controls.Add(Frame14);
			frmTrunkSys.Controls.Add(Frame6);
			frmTrunkSys.Controls.Add(cmbTrunkSysDelay);
			frmTrunkSys.Controls.Add(txtTrunkSysName);
			frmTrunkSys.Controls.Add(cmdEditFleetMap);
			frmTrunkSys.Controls.Add(Frame8);
			frmTrunkSys.Controls.Add(Frame7);
			frmTrunkSys.Controls.Add(lblTGIDStat);
			frmTrunkSys.Controls.Add(_Label28_38);
			frmTrunkSys.Controls.Add(_Label28_36);
			frmTrunkSys.Controls.Add(_Label28_21);
			frmTrunkSys.Controls.Add(_Label28_19);
			frmTrunkSys.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			frmTrunkSys.ForeColor = SystemColors.ControlText;
			frmTrunkSys.Location = new Point(31, 410);
			frmTrunkSys.Name = "frmTrunkSys";
			frmTrunkSys.RightToLeft = RightToLeft.No;
			frmTrunkSys.Size = new Size(103, 81);
			frmTrunkSys.TabIndex = 56;
			frmTrunkSys.TabStop = false;
			frmTrunkSys.Text = "Trunked System Setup";
			frmTrunkSys.Visible = false;
			// 
			// cmbTrnSysType
			// 
			cmbTrnSysType.BackColor = SystemColors.Window;
			cmbTrnSysType.Cursor = Cursors.Default;
			cmbTrnSysType.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnSysType.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnSysType.ForeColor = SystemColors.WindowText;
			cmbTrnSysType.Location = new Point(24, 89);
			cmbTrnSysType.Name = "cmbTrnSysType";
			cmbTrnSysType.RightToLeft = RightToLeft.No;
			cmbTrnSysType.Size = new Size(232, 22);
			cmbTrnSysType.TabIndex = 266;
			// 
			// _cmdJustTrnSys_0
			// 
			_cmdJustTrnSys_0.BackColor = SystemColors.Control;
			_cmdJustTrnSys_0.Cursor = Cursors.Default;
			_cmdJustTrnSys_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTrnSys_0.ForeColor = SystemColors.ControlText;
			_cmdJustTrnSys_0.Image = (Image)resources.GetObject("_cmdJustTrnSys_0.Image");
			cmdJustTrnSys.SetIndex(_cmdJustTrnSys_0, 0);
			_cmdJustTrnSys_0.Location = new Point(112, 19);
			_cmdJustTrnSys_0.Name = "_cmdJustTrnSys_0";
			_cmdJustTrnSys_0.RightToLeft = RightToLeft.No;
			_cmdJustTrnSys_0.Size = new Size(17, 15);
			_cmdJustTrnSys_0.TabIndex = 113;
			_cmdJustTrnSys_0.TextAlign = ContentAlignment.BottomCenter;
			_cmdJustTrnSys_0.UseVisualStyleBackColor = true;
			// 
			// _cmdJustTrnSys_1
			// 
			_cmdJustTrnSys_1.BackColor = SystemColors.Control;
			_cmdJustTrnSys_1.Cursor = Cursors.Default;
			_cmdJustTrnSys_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTrnSys_1.ForeColor = SystemColors.ControlText;
			_cmdJustTrnSys_1.Image = (Image)resources.GetObject("_cmdJustTrnSys_1.Image");
			cmdJustTrnSys.SetIndex(_cmdJustTrnSys_1, 1);
			_cmdJustTrnSys_1.Location = new Point(132, 19);
			_cmdJustTrnSys_1.Name = "_cmdJustTrnSys_1";
			_cmdJustTrnSys_1.RightToLeft = RightToLeft.No;
			_cmdJustTrnSys_1.Size = new Size(17, 15);
			_cmdJustTrnSys_1.TabIndex = 112;
			_cmdJustTrnSys_1.TextAlign = ContentAlignment.BottomCenter;
			_cmdJustTrnSys_1.UseVisualStyleBackColor = true;
			// 
			// _cmdJustTrnSys_2
			// 
			_cmdJustTrnSys_2.BackColor = SystemColors.Control;
			_cmdJustTrnSys_2.Cursor = Cursors.Default;
			_cmdJustTrnSys_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdJustTrnSys_2.ForeColor = SystemColors.ControlText;
			_cmdJustTrnSys_2.Image = (Image)resources.GetObject("_cmdJustTrnSys_2.Image");
			cmdJustTrnSys.SetIndex(_cmdJustTrnSys_2, 2);
			_cmdJustTrnSys_2.Location = new Point(152, 19);
			_cmdJustTrnSys_2.Name = "_cmdJustTrnSys_2";
			_cmdJustTrnSys_2.RightToLeft = RightToLeft.No;
			_cmdJustTrnSys_2.Size = new Size(17, 15);
			_cmdJustTrnSys_2.TabIndex = 111;
			_cmdJustTrnSys_2.TextAlign = ContentAlignment.BottomCenter;
			_cmdJustTrnSys_2.UseVisualStyleBackColor = true;
			// 
			// _chkQGLTrn_10
			// 
			_chkQGLTrn_10.BackColor = SystemColors.Control;
			_chkQGLTrn_10.Cursor = Cursors.Default;
			_chkQGLTrn_10.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLTrn_10.ForeColor = SystemColors.ControlText;
			chkQGLTrn.SetIndex(_chkQGLTrn_10, 10);
			_chkQGLTrn_10.Location = new Point(461, 67);
			_chkQGLTrn_10.Name = "_chkQGLTrn_10";
			_chkQGLTrn_10.RightToLeft = RightToLeft.No;
			_chkQGLTrn_10.Size = new Size(36, 21);
			_chkQGLTrn_10.TabIndex = 109;
			_chkQGLTrn_10.Text = "&0";
			_chkQGLTrn_10.UseVisualStyleBackColor = true;
			// 
			// _chkQGLTrn_9
			// 
			_chkQGLTrn_9.BackColor = SystemColors.Control;
			_chkQGLTrn_9.Cursor = Cursors.Default;
			_chkQGLTrn_9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLTrn_9.ForeColor = SystemColors.ControlText;
			chkQGLTrn.SetIndex(_chkQGLTrn_9, 9);
			_chkQGLTrn_9.Location = new Point(427, 67);
			_chkQGLTrn_9.Name = "_chkQGLTrn_9";
			_chkQGLTrn_9.RightToLeft = RightToLeft.No;
			_chkQGLTrn_9.Size = new Size(54, 21);
			_chkQGLTrn_9.TabIndex = 108;
			_chkQGLTrn_9.Text = "&9";
			_chkQGLTrn_9.UseVisualStyleBackColor = true;
			// 
			// _chkQGLTrn_8
			// 
			_chkQGLTrn_8.BackColor = SystemColors.Control;
			_chkQGLTrn_8.Cursor = Cursors.Default;
			_chkQGLTrn_8.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLTrn_8.ForeColor = SystemColors.ControlText;
			chkQGLTrn.SetIndex(_chkQGLTrn_8, 8);
			_chkQGLTrn_8.Location = new Point(389, 67);
			_chkQGLTrn_8.Name = "_chkQGLTrn_8";
			_chkQGLTrn_8.RightToLeft = RightToLeft.No;
			_chkQGLTrn_8.Size = new Size(54, 21);
			_chkQGLTrn_8.TabIndex = 107;
			_chkQGLTrn_8.Text = "&8";
			_chkQGLTrn_8.UseVisualStyleBackColor = true;
			// 
			// _chkQGLTrn_7
			// 
			_chkQGLTrn_7.BackColor = SystemColors.Control;
			_chkQGLTrn_7.Cursor = Cursors.Default;
			_chkQGLTrn_7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLTrn_7.ForeColor = SystemColors.ControlText;
			chkQGLTrn.SetIndex(_chkQGLTrn_7, 7);
			_chkQGLTrn_7.Location = new Point(351, 67);
			_chkQGLTrn_7.Name = "_chkQGLTrn_7";
			_chkQGLTrn_7.RightToLeft = RightToLeft.No;
			_chkQGLTrn_7.Size = new Size(54, 21);
			_chkQGLTrn_7.TabIndex = 106;
			_chkQGLTrn_7.Text = "&7";
			_chkQGLTrn_7.UseVisualStyleBackColor = true;
			// 
			// _chkQGLTrn_6
			// 
			_chkQGLTrn_6.BackColor = SystemColors.Control;
			_chkQGLTrn_6.Cursor = Cursors.Default;
			_chkQGLTrn_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLTrn_6.ForeColor = SystemColors.ControlText;
			chkQGLTrn.SetIndex(_chkQGLTrn_6, 6);
			_chkQGLTrn_6.Location = new Point(313, 67);
			_chkQGLTrn_6.Name = "_chkQGLTrn_6";
			_chkQGLTrn_6.RightToLeft = RightToLeft.No;
			_chkQGLTrn_6.Size = new Size(54, 21);
			_chkQGLTrn_6.TabIndex = 105;
			_chkQGLTrn_6.Text = "&6";
			_chkQGLTrn_6.UseVisualStyleBackColor = true;
			// 
			// _chkQGLTrn_5
			// 
			_chkQGLTrn_5.BackColor = SystemColors.Control;
			_chkQGLTrn_5.Cursor = Cursors.Default;
			_chkQGLTrn_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLTrn_5.ForeColor = SystemColors.ControlText;
			chkQGLTrn.SetIndex(_chkQGLTrn_5, 5);
			_chkQGLTrn_5.Location = new Point(460, 40);
			_chkQGLTrn_5.Name = "_chkQGLTrn_5";
			_chkQGLTrn_5.RightToLeft = RightToLeft.No;
			_chkQGLTrn_5.Size = new Size(34, 21);
			_chkQGLTrn_5.TabIndex = 104;
			_chkQGLTrn_5.Text = "&5";
			_chkQGLTrn_5.UseVisualStyleBackColor = true;
			// 
			// _chkQGLTrn_4
			// 
			_chkQGLTrn_4.BackColor = SystemColors.Control;
			_chkQGLTrn_4.Cursor = Cursors.Default;
			_chkQGLTrn_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLTrn_4.ForeColor = SystemColors.ControlText;
			chkQGLTrn.SetIndex(_chkQGLTrn_4, 4);
			_chkQGLTrn_4.Location = new Point(426, 40);
			_chkQGLTrn_4.Name = "_chkQGLTrn_4";
			_chkQGLTrn_4.RightToLeft = RightToLeft.No;
			_chkQGLTrn_4.Size = new Size(59, 21);
			_chkQGLTrn_4.TabIndex = 103;
			_chkQGLTrn_4.Text = "&4";
			_chkQGLTrn_4.UseVisualStyleBackColor = true;
			// 
			// _chkQGLTrn_3
			// 
			_chkQGLTrn_3.BackColor = SystemColors.Control;
			_chkQGLTrn_3.Cursor = Cursors.Default;
			_chkQGLTrn_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLTrn_3.ForeColor = SystemColors.ControlText;
			chkQGLTrn.SetIndex(_chkQGLTrn_3, 3);
			_chkQGLTrn_3.Location = new Point(388, 40);
			_chkQGLTrn_3.Name = "_chkQGLTrn_3";
			_chkQGLTrn_3.RightToLeft = RightToLeft.No;
			_chkQGLTrn_3.Size = new Size(59, 21);
			_chkQGLTrn_3.TabIndex = 102;
			_chkQGLTrn_3.Text = "&3";
			_chkQGLTrn_3.UseVisualStyleBackColor = true;
			// 
			// _chkQGLTrn_2
			// 
			_chkQGLTrn_2.BackColor = SystemColors.Control;
			_chkQGLTrn_2.Cursor = Cursors.Default;
			_chkQGLTrn_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLTrn_2.ForeColor = SystemColors.ControlText;
			chkQGLTrn.SetIndex(_chkQGLTrn_2, 2);
			_chkQGLTrn_2.Location = new Point(350, 40);
			_chkQGLTrn_2.Name = "_chkQGLTrn_2";
			_chkQGLTrn_2.RightToLeft = RightToLeft.No;
			_chkQGLTrn_2.Size = new Size(59, 21);
			_chkQGLTrn_2.TabIndex = 101;
			_chkQGLTrn_2.Text = "&2";
			_chkQGLTrn_2.UseVisualStyleBackColor = true;
			// 
			// _chkQGLTrn_1
			// 
			_chkQGLTrn_1.BackColor = SystemColors.Control;
			_chkQGLTrn_1.Cursor = Cursors.Default;
			_chkQGLTrn_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLTrn_1.ForeColor = SystemColors.ControlText;
			chkQGLTrn.SetIndex(_chkQGLTrn_1, 1);
			_chkQGLTrn_1.Location = new Point(312, 40);
			_chkQGLTrn_1.Name = "_chkQGLTrn_1";
			_chkQGLTrn_1.RightToLeft = RightToLeft.No;
			_chkQGLTrn_1.Size = new Size(59, 21);
			_chkQGLTrn_1.TabIndex = 100;
			_chkQGLTrn_1.Text = "&1";
			_chkQGLTrn_1.UseVisualStyleBackColor = true;
			// 
			// Frame14
			// 
			Frame14.BackColor = SystemColors.Control;
			Frame14.Controls.Add(_optTrnRecord_2);
			Frame14.Controls.Add(_optTrnRecord_1);
			Frame14.Controls.Add(_optTrnRecord_0);
			Frame14.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame14.ForeColor = SystemColors.ControlText;
			Frame14.Location = new Point(328, 224);
			Frame14.Name = "Frame14";
			Frame14.RightToLeft = RightToLeft.No;
			Frame14.Size = new Size(153, 89);
			Frame14.TabIndex = 69;
			Frame14.TabStop = false;
			Frame14.Text = "Tape Out";
			// 
			// _optTrnRecord_2
			// 
			_optTrnRecord_2.BackColor = SystemColors.Control;
			_optTrnRecord_2.Cursor = Cursors.Default;
			_optTrnRecord_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optTrnRecord_2.ForeColor = SystemColors.ControlText;
			optTrnRecord.SetIndex(_optTrnRecord_2, 2);
			_optTrnRecord_2.Location = new Point(8, 56);
			_optTrnRecord_2.Name = "_optTrnRecord_2";
			_optTrnRecord_2.RightToLeft = RightToLeft.No;
			_optTrnRecord_2.Size = new Size(97, 17);
			_optTrnRecord_2.TabIndex = 83;
			_optTrnRecord_2.TabStop = true;
			_optTrnRecord_2.Text = "All Channels";
			_optTrnRecord_2.UseVisualStyleBackColor = true;
			// 
			// _optTrnRecord_1
			// 
			_optTrnRecord_1.BackColor = SystemColors.Control;
			_optTrnRecord_1.Cursor = Cursors.Default;
			_optTrnRecord_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optTrnRecord_1.ForeColor = SystemColors.ControlText;
			optTrnRecord.SetIndex(_optTrnRecord_1, 1);
			_optTrnRecord_1.Location = new Point(8, 36);
			_optTrnRecord_1.Name = "_optTrnRecord_1";
			_optTrnRecord_1.RightToLeft = RightToLeft.No;
			_optTrnRecord_1.Size = new Size(129, 17);
			_optTrnRecord_1.TabIndex = 82;
			_optTrnRecord_1.TabStop = true;
			_optTrnRecord_1.Text = "Marked Channels Only";
			_optTrnRecord_1.UseVisualStyleBackColor = true;
			// 
			// _optTrnRecord_0
			// 
			_optTrnRecord_0.BackColor = SystemColors.Control;
			_optTrnRecord_0.Cursor = Cursors.Default;
			_optTrnRecord_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optTrnRecord_0.ForeColor = SystemColors.ControlText;
			optTrnRecord.SetIndex(_optTrnRecord_0, 0);
			_optTrnRecord_0.Location = new Point(8, 16);
			_optTrnRecord_0.Name = "_optTrnRecord_0";
			_optTrnRecord_0.RightToLeft = RightToLeft.No;
			_optTrnRecord_0.Size = new Size(97, 17);
			_optTrnRecord_0.TabIndex = 81;
			_optTrnRecord_0.TabStop = true;
			_optTrnRecord_0.Text = "&Off";
			_optTrnRecord_0.UseVisualStyleBackColor = true;
			// 
			// Frame6
			// 
			Frame6.BackColor = SystemColors.Control;
			Frame6.Controls.Add(optIDSearch);
			Frame6.Controls.Add(optIDScan);
			Frame6.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame6.ForeColor = SystemColors.ControlText;
			Frame6.Location = new Point(172, 224);
			Frame6.Name = "Frame6";
			Frame6.RightToLeft = RightToLeft.No;
			Frame6.Size = new Size(149, 89);
			Frame6.TabIndex = 67;
			Frame6.TabStop = false;
			Frame6.Text = "ID Mode";
			// 
			// optIDSearch
			// 
			optIDSearch.BackColor = SystemColors.Control;
			optIDSearch.Checked = true;
			optIDSearch.Cursor = Cursors.Default;
			optIDSearch.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optIDSearch.ForeColor = SystemColors.ControlText;
			optIDSearch.Location = new Point(8, 16);
			optIDSearch.Name = "optIDSearch";
			optIDSearch.RightToLeft = RightToLeft.No;
			optIDSearch.Size = new Size(73, 17);
			optIDSearch.TabIndex = 31;
			optIDSearch.TabStop = true;
			optIDSearch.Text = "ID Sea&rch";
			optIDSearch.UseVisualStyleBackColor = true;
			// 
			// optIDScan
			// 
			optIDScan.BackColor = SystemColors.Control;
			optIDScan.Cursor = Cursors.Default;
			optIDScan.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optIDScan.ForeColor = SystemColors.ControlText;
			optIDScan.Location = new Point(8, 40);
			optIDScan.Name = "optIDScan";
			optIDScan.RightToLeft = RightToLeft.No;
			optIDScan.Size = new Size(81, 25);
			optIDScan.TabIndex = 32;
			optIDScan.TabStop = true;
			optIDScan.Text = "ID S&can";
			optIDScan.UseVisualStyleBackColor = true;
			// 
			// txtTrunkSysName
			// 
			txtTrunkSysName.AcceptsReturn = true;
			txtTrunkSysName.BackColor = SystemColors.Window;
			txtTrunkSysName.Cursor = Cursors.IBeam;
			txtTrunkSysName.Font = new Font("Lucida Console", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtTrunkSysName.ForeColor = SystemColors.WindowText;
			txtTrunkSysName.Location = new Point(24, 39);
			txtTrunkSysName.MaxLength = 16;
			txtTrunkSysName.Name = "txtTrunkSysName";
			txtTrunkSysName.RightToLeft = RightToLeft.No;
			txtTrunkSysName.Size = new Size(145, 18);
			txtTrunkSysName.TabIndex = 22;
			txtTrunkSysName.Text = "txtTrunkSysName";
			// 
			// cmdEditFleetMap
			// 
			cmdEditFleetMap.BackColor = SystemColors.Control;
			cmdEditFleetMap.Cursor = Cursors.Default;
			cmdEditFleetMap.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdEditFleetMap.ForeColor = SystemColors.ControlText;
			cmdEditFleetMap.Location = new Point(328, 329);
			cmdEditFleetMap.Name = "cmdEditFleetMap";
			cmdEditFleetMap.RightToLeft = RightToLeft.No;
			cmdEditFleetMap.Size = new Size(137, 25);
			cmdEditFleetMap.TabIndex = 33;
			cmdEditFleetMap.Text = "Edit Fleet Ma&p...";
			cmdEditFleetMap.UseVisualStyleBackColor = true;
			// 
			// Frame8
			// 
			Frame8.BackColor = SystemColors.Control;
			Frame8.Controls.Add(optEDACSIDDec);
			Frame8.Controls.Add(optEDACSIDAFS);
			Frame8.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame8.ForeColor = SystemColors.ControlText;
			Frame8.Location = new Point(24, 224);
			Frame8.Name = "Frame8";
			Frame8.RightToLeft = RightToLeft.No;
			Frame8.Size = new Size(137, 89);
			Frame8.TabIndex = 58;
			Frame8.TabStop = false;
			Frame8.Text = "EDACS ID Format";
			// 
			// optEDACSIDDec
			// 
			optEDACSIDDec.BackColor = SystemColors.Control;
			optEDACSIDDec.Cursor = Cursors.Default;
			optEDACSIDDec.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optEDACSIDDec.ForeColor = SystemColors.ControlText;
			optEDACSIDDec.Location = new Point(8, 16);
			optEDACSIDDec.Name = "optEDACSIDDec";
			optEDACSIDDec.RightToLeft = RightToLeft.No;
			optEDACSIDDec.Size = new Size(73, 17);
			optEDACSIDDec.TabIndex = 29;
			optEDACSIDDec.TabStop = true;
			optEDACSIDDec.Text = "Decimal";
			optEDACSIDDec.UseVisualStyleBackColor = true;
			// 
			// optEDACSIDAFS
			// 
			optEDACSIDAFS.BackColor = SystemColors.Control;
			optEDACSIDAFS.Checked = true;
			optEDACSIDAFS.Cursor = Cursors.Default;
			optEDACSIDAFS.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			optEDACSIDAFS.ForeColor = SystemColors.ControlText;
			optEDACSIDAFS.Location = new Point(8, 48);
			optEDACSIDAFS.Name = "optEDACSIDAFS";
			optEDACSIDAFS.RightToLeft = RightToLeft.No;
			optEDACSIDAFS.Size = new Size(81, 17);
			optEDACSIDAFS.TabIndex = 30;
			optEDACSIDAFS.TabStop = true;
			optEDACSIDAFS.Text = "AFS";
			optEDACSIDAFS.UseVisualStyleBackColor = true;
			// 
			// Frame7
			// 
			Frame7.BackColor = SystemColors.Control;
			Frame7.Controls.Add(chkMotDigEndCode);
			Frame7.Controls.Add(cmbTrnEmergAlertLevel);
			Frame7.Controls.Add(cmbTrnEmergAlertType);
			Frame7.Controls.Add(chkMotStatusBit);
			Frame7.Controls.Add(chkUseMotEndCode);
			Frame7.Controls.Add(chkICall);
			Frame7.Controls.Add(_Label28_23);
			Frame7.Controls.Add(_Label28_22);
			Frame7.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame7.ForeColor = SystemColors.ControlText;
			Frame7.Location = new Point(24, 120);
			Frame7.Name = "Frame7";
			Frame7.RightToLeft = RightToLeft.No;
			Frame7.Size = new Size(457, 97);
			Frame7.TabIndex = 57;
			Frame7.TabStop = false;
			Frame7.Text = "General Options";
			// 
			// cmbTrnEmergAlertLevel
			// 
			cmbTrnEmergAlertLevel.BackColor = SystemColors.Window;
			cmbTrnEmergAlertLevel.Cursor = Cursors.Default;
			cmbTrnEmergAlertLevel.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnEmergAlertLevel.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnEmergAlertLevel.ForeColor = SystemColors.WindowText;
			cmbTrnEmergAlertLevel.Location = new Point(373, 51);
			cmbTrnEmergAlertLevel.Name = "cmbTrnEmergAlertLevel";
			cmbTrnEmergAlertLevel.RightToLeft = RightToLeft.No;
			cmbTrnEmergAlertLevel.Size = new Size(57, 22);
			cmbTrnEmergAlertLevel.TabIndex = 28;
			// 
			// cmbTrnEmergAlertType
			// 
			cmbTrnEmergAlertType.BackColor = SystemColors.Window;
			cmbTrnEmergAlertType.Cursor = Cursors.Default;
			cmbTrnEmergAlertType.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbTrnEmergAlertType.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbTrnEmergAlertType.ForeColor = SystemColors.WindowText;
			cmbTrnEmergAlertType.Location = new Point(263, 51);
			cmbTrnEmergAlertType.Name = "cmbTrnEmergAlertType";
			cmbTrnEmergAlertType.RightToLeft = RightToLeft.No;
			cmbTrnEmergAlertType.Size = new Size(57, 22);
			cmbTrnEmergAlertType.TabIndex = 27;
			// 
			// chkMotStatusBit
			// 
			chkMotStatusBit.BackColor = SystemColors.Control;
			chkMotStatusBit.Checked = true;
			chkMotStatusBit.CheckState = CheckState.Checked;
			chkMotStatusBit.Cursor = Cursors.Default;
			chkMotStatusBit.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkMotStatusBit.ForeColor = SystemColors.ControlText;
			chkMotStatusBit.Location = new Point(10, 21);
			chkMotStatusBit.Name = "chkMotStatusBit";
			chkMotStatusBit.RightToLeft = RightToLeft.No;
			chkMotStatusBit.Size = new Size(242, 19);
			chkMotStatusBit.TabIndex = 24;
			chkMotStatusBit.Text = "Use Motorola Status Bit (recommended Off)";
			chkMotStatusBit.UseVisualStyleBackColor = true;
			// 
			// chkUseMotEndCode
			// 
			chkUseMotEndCode.BackColor = SystemColors.Control;
			chkUseMotEndCode.Cursor = Cursors.Default;
			chkUseMotEndCode.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkUseMotEndCode.ForeColor = SystemColors.ControlText;
			chkUseMotEndCode.Location = new Point(10, 40);
			chkUseMotEndCode.Name = "chkUseMotEndCode";
			chkUseMotEndCode.RightToLeft = RightToLeft.No;
			chkUseMotEndCode.Size = new Size(161, 17);
			chkUseMotEndCode.TabIndex = 25;
			chkUseMotEndCode.Text = "&Use Motorola End Code";
			chkUseMotEndCode.UseVisualStyleBackColor = true;
			// 
			// chkICall
			// 
			chkICall.BackColor = SystemColors.Control;
			chkICall.Cursor = Cursors.Default;
			chkICall.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkICall.ForeColor = SystemColors.ControlText;
			chkICall.Location = new Point(10, 74);
			chkICall.Name = "chkICall";
			chkICall.RightToLeft = RightToLeft.No;
			chkICall.Size = new Size(89, 17);
			chkICall.TabIndex = 26;
			chkICall.Text = "E&nable I-Call";
			chkICall.UseVisualStyleBackColor = true;
			// 
			// _Label28_23
			// 
			_Label28_23.BackColor = SystemColors.Control;
			_Label28_23.Cursor = Cursors.Default;
			_Label28_23.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_23.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_23, 23);
			_Label28_23.Location = new Point(373, 15);
			_Label28_23.Name = "_Label28_23";
			_Label28_23.RightToLeft = RightToLeft.No;
			_Label28_23.Size = new Size(72, 29);
			_Label28_23.TabIndex = 95;
			_Label28_23.Text = "Emergency Alert Level";
			// 
			// _Label28_22
			// 
			_Label28_22.BackColor = SystemColors.Control;
			_Label28_22.Cursor = Cursors.Default;
			_Label28_22.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_22.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_22, 22);
			_Label28_22.Location = new Point(261, 19);
			_Label28_22.Name = "_Label28_22";
			_Label28_22.RightToLeft = RightToLeft.No;
			_Label28_22.Size = new Size(77, 29);
			_Label28_22.TabIndex = 94;
			_Label28_22.Text = "Emergency Alert Type (0=Off)";
			// 
			// lblTGIDStat
			// 
			lblTGIDStat.BackColor = SystemColors.Control;
			lblTGIDStat.Cursor = Cursors.Default;
			lblTGIDStat.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTGIDStat.ForeColor = Color.FromArgb(255, 128, 0);
			lblTGIDStat.Location = new Point(332, 361);
			lblTGIDStat.Name = "lblTGIDStat";
			lblTGIDStat.RightToLeft = RightToLeft.No;
			lblTGIDStat.Size = new Size(185, 41);
			lblTGIDStat.TabIndex = 210;
			lblTGIDStat.Text = "This system contains 0 TGIDs";
			// 
			// _Label28_21
			// 
			_Label28_21.AutoSize = true;
			_Label28_21.BackColor = SystemColors.Control;
			_Label28_21.Cursor = Cursors.Default;
			_Label28_21.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_21.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_21, 21);
			_Label28_21.Location = new Point(24, 72);
			_Label28_21.Name = "_Label28_21";
			_Label28_21.RightToLeft = RightToLeft.No;
			_Label28_21.Size = new Size(30, 14);
			_Label28_21.TabIndex = 93;
			_Label28_21.Text = "Type";
			// 
			// _frmSiteOptConv_0
			// 
			_frmSiteOptConv_0.BackColor = SystemColors.Control;
			_frmSiteOptConv_0.Controls.Add(cmbConvState);
			_frmSiteOptConv_0.Controls.Add(Label14);
			_frmSiteOptConv_0.Controls.Add(chkCnvSysProtect);
			_frmSiteOptConv_0.Controls.Add(GroupBox2);
			_frmSiteOptConv_0.Controls.Add(_cmbAPCO_1);
			_frmSiteOptConv_0.Controls.Add(_cmbAPCO_0);
			_frmSiteOptConv_0.Controls.Add(_cmdFreeGQK_2);
			_frmSiteOptConv_0.Controls.Add(chkDataSkip);
			_frmSiteOptConv_0.Controls.Add(chkSiteLockedOut);
			_frmSiteOptConv_0.Controls.Add(_cmdJustCnvSys_0);
			_frmSiteOptConv_0.Controls.Add(_cmdJustCnvSys_1);
			_frmSiteOptConv_0.Controls.Add(_cmdJustCnvSys_2);
			_frmSiteOptConv_0.Controls.Add(_chkQGLCnv_1);
			_frmSiteOptConv_0.Controls.Add(_chkQGLCnv_2);
			_frmSiteOptConv_0.Controls.Add(_chkQGLCnv_3);
			_frmSiteOptConv_0.Controls.Add(_chkQGLCnv_4);
			_frmSiteOptConv_0.Controls.Add(_chkQGLCnv_5);
			_frmSiteOptConv_0.Controls.Add(_chkQGLCnv_6);
			_frmSiteOptConv_0.Controls.Add(_chkQGLCnv_7);
			_frmSiteOptConv_0.Controls.Add(_chkQGLCnv_8);
			_frmSiteOptConv_0.Controls.Add(_chkQGLCnv_9);
			_frmSiteOptConv_0.Controls.Add(_chkQGLCnv_10);
			_frmSiteOptConv_0.Controls.Add(Frame13);
			_frmSiteOptConv_0.Controls.Add(cmbConvStartupKey);
			_frmSiteOptConv_0.Controls.Add(cmbConvDelayTime);
			_frmSiteOptConv_0.Controls.Add(cmbConvHoldTime);
			_frmSiteOptConv_0.Controls.Add(Frame3);
			_frmSiteOptConv_0.Controls.Add(cmbQuickKey);
			_frmSiteOptConv_0.Controls.Add(txtSiteName);
			_frmSiteOptConv_0.Controls.Add(_Label28_25);
			_frmSiteOptConv_0.Controls.Add(_Label28_35);
			_frmSiteOptConv_0.Controls.Add(_Label28_34);
			_frmSiteOptConv_0.Controls.Add(_Label28_24);
			_frmSiteOptConv_0.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_frmSiteOptConv_0.ForeColor = SystemColors.ControlText;
			frmSiteOptConv.SetIndex(_frmSiteOptConv_0, 0);
			_frmSiteOptConv_0.Location = new Point(16, 81);
			_frmSiteOptConv_0.Name = "_frmSiteOptConv_0";
			_frmSiteOptConv_0.RightToLeft = RightToLeft.No;
			_frmSiteOptConv_0.Size = new Size(65, 57);
			_frmSiteOptConv_0.TabIndex = 37;
			_frmSiteOptConv_0.TabStop = false;
			_frmSiteOptConv_0.Text = "Conventional System";
			_frmSiteOptConv_0.Visible = false;
			// 
			// _cmbAPCO_1
			// 
			_cmbAPCO_1.BackColor = SystemColors.Window;
			_cmbAPCO_1.Cursor = Cursors.Default;
			_cmbAPCO_1.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbAPCO_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbAPCO_1.ForeColor = SystemColors.WindowText;
			cmbAPCO.SetIndex(_cmbAPCO_1, 1);
			_cmbAPCO_1.Location = new Point(483, 39);
			_cmbAPCO_1.Name = "_cmbAPCO_1";
			_cmbAPCO_1.RightToLeft = RightToLeft.No;
			_cmbAPCO_1.Size = new Size(67, 22);
			_cmbAPCO_1.TabIndex = 9;
			// 
			// _cmbAPCO_0
			// 
			_cmbAPCO_0.BackColor = SystemColors.Window;
			_cmbAPCO_0.Cursor = Cursors.Default;
			_cmbAPCO_0.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbAPCO_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbAPCO_0.ForeColor = SystemColors.WindowText;
			cmbAPCO.SetIndex(_cmbAPCO_0, 0);
			_cmbAPCO_0.Location = new Point(407, 39);
			_cmbAPCO_0.Name = "_cmbAPCO_0";
			_cmbAPCO_0.RightToLeft = RightToLeft.No;
			_cmbAPCO_0.Size = new Size(67, 22);
			_cmbAPCO_0.TabIndex = 8;
			// 
			// _cmdFreeGQK_2
			// 
			_cmdFreeGQK_2.BackColor = SystemColors.Control;
			_cmdFreeGQK_2.Cursor = Cursors.Default;
			_cmdFreeGQK_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdFreeGQK_2.ForeColor = SystemColors.ControlText;
			cmdFreeGQK.SetIndex(_cmdFreeGQK_2, 2);
			_cmdFreeGQK_2.Location = new Point(236, 40);
			_cmdFreeGQK_2.Name = "_cmdFreeGQK_2";
			_cmdFreeGQK_2.RightToLeft = RightToLeft.No;
			_cmdFreeGQK_2.Size = new Size(66, 21);
			_cmdFreeGQK_2.TabIndex = 6;
			_cmdFreeGQK_2.Text = "Fi&nd Free";
			_cmdFreeGQK_2.UseVisualStyleBackColor = true;
			// 
			// chkDataSkip
			// 
			chkDataSkip.BackColor = SystemColors.Control;
			chkDataSkip.Cursor = Cursors.Default;
			chkDataSkip.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkDataSkip.ForeColor = SystemColors.ControlText;
			chkDataSkip.Location = new Point(16, 92);
			chkDataSkip.Name = "chkDataSkip";
			chkDataSkip.RightToLeft = RightToLeft.No;
			chkDataSkip.Size = new Size(89, 17);
			chkDataSkip.TabIndex = 11;
			chkDataSkip.Text = "&Data Skip";
			chkDataSkip.UseVisualStyleBackColor = true;
			// 
			// chkSiteLockedOut
			// 
			chkSiteLockedOut.BackColor = SystemColors.Control;
			chkSiteLockedOut.Cursor = Cursors.Default;
			chkSiteLockedOut.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSiteLockedOut.ForeColor = Color.FromArgb(192, 0, 0);
			chkSiteLockedOut.Location = new Point(16, 72);
			chkSiteLockedOut.Name = "chkSiteLockedOut";
			chkSiteLockedOut.RightToLeft = RightToLeft.No;
			chkSiteLockedOut.Size = new Size(105, 17);
			chkSiteLockedOut.TabIndex = 10;
			chkSiteLockedOut.Text = "&Locked Out";
			chkSiteLockedOut.UseVisualStyleBackColor = true;
			// 
			// _chkQGLCnv_1
			// 
			_chkQGLCnv_1.BackColor = SystemColors.Control;
			_chkQGLCnv_1.Cursor = Cursors.Default;
			_chkQGLCnv_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLCnv_1.ForeColor = SystemColors.ControlText;
			chkQGLCnv.SetIndex(_chkQGLCnv_1, 1);
			_chkQGLCnv_1.Location = new Point(181, 308);
			_chkQGLCnv_1.Name = "_chkQGLCnv_1";
			_chkQGLCnv_1.RightToLeft = RightToLeft.No;
			_chkQGLCnv_1.Size = new Size(37, 21);
			_chkQGLCnv_1.TabIndex = 22;
			_chkQGLCnv_1.Text = "&1";
			_chkQGLCnv_1.UseVisualStyleBackColor = true;
			// 
			// _chkQGLCnv_2
			// 
			_chkQGLCnv_2.BackColor = SystemColors.Control;
			_chkQGLCnv_2.Cursor = Cursors.Default;
			_chkQGLCnv_2.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLCnv_2.ForeColor = SystemColors.ControlText;
			chkQGLCnv.SetIndex(_chkQGLCnv_2, 2);
			_chkQGLCnv_2.Location = new Point(221, 308);
			_chkQGLCnv_2.Name = "_chkQGLCnv_2";
			_chkQGLCnv_2.RightToLeft = RightToLeft.No;
			_chkQGLCnv_2.Size = new Size(37, 21);
			_chkQGLCnv_2.TabIndex = 72;
			_chkQGLCnv_2.Text = "&2";
			_chkQGLCnv_2.UseVisualStyleBackColor = true;
			// 
			// _chkQGLCnv_3
			// 
			_chkQGLCnv_3.BackColor = SystemColors.Control;
			_chkQGLCnv_3.Cursor = Cursors.Default;
			_chkQGLCnv_3.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLCnv_3.ForeColor = SystemColors.ControlText;
			chkQGLCnv.SetIndex(_chkQGLCnv_3, 3);
			_chkQGLCnv_3.Location = new Point(261, 308);
			_chkQGLCnv_3.Name = "_chkQGLCnv_3";
			_chkQGLCnv_3.RightToLeft = RightToLeft.No;
			_chkQGLCnv_3.Size = new Size(37, 21);
			_chkQGLCnv_3.TabIndex = 73;
			_chkQGLCnv_3.Text = "&3";
			_chkQGLCnv_3.UseVisualStyleBackColor = true;
			// 
			// _chkQGLCnv_4
			// 
			_chkQGLCnv_4.BackColor = SystemColors.Control;
			_chkQGLCnv_4.Cursor = Cursors.Default;
			_chkQGLCnv_4.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLCnv_4.ForeColor = SystemColors.ControlText;
			chkQGLCnv.SetIndex(_chkQGLCnv_4, 4);
			_chkQGLCnv_4.Location = new Point(301, 308);
			_chkQGLCnv_4.Name = "_chkQGLCnv_4";
			_chkQGLCnv_4.RightToLeft = RightToLeft.No;
			_chkQGLCnv_4.Size = new Size(37, 21);
			_chkQGLCnv_4.TabIndex = 74;
			_chkQGLCnv_4.Text = "&4";
			_chkQGLCnv_4.UseVisualStyleBackColor = true;
			// 
			// _chkQGLCnv_5
			// 
			_chkQGLCnv_5.BackColor = SystemColors.Control;
			_chkQGLCnv_5.Cursor = Cursors.Default;
			_chkQGLCnv_5.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLCnv_5.ForeColor = SystemColors.ControlText;
			chkQGLCnv.SetIndex(_chkQGLCnv_5, 5);
			_chkQGLCnv_5.Location = new Point(341, 308);
			_chkQGLCnv_5.Name = "_chkQGLCnv_5";
			_chkQGLCnv_5.RightToLeft = RightToLeft.No;
			_chkQGLCnv_5.Size = new Size(37, 21);
			_chkQGLCnv_5.TabIndex = 75;
			_chkQGLCnv_5.Text = "&5";
			_chkQGLCnv_5.UseVisualStyleBackColor = true;
			// 
			// _chkQGLCnv_6
			// 
			_chkQGLCnv_6.BackColor = SystemColors.Control;
			_chkQGLCnv_6.Cursor = Cursors.Default;
			_chkQGLCnv_6.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLCnv_6.ForeColor = SystemColors.ControlText;
			chkQGLCnv.SetIndex(_chkQGLCnv_6, 6);
			_chkQGLCnv_6.Location = new Point(181, 340);
			_chkQGLCnv_6.Name = "_chkQGLCnv_6";
			_chkQGLCnv_6.RightToLeft = RightToLeft.No;
			_chkQGLCnv_6.Size = new Size(37, 21);
			_chkQGLCnv_6.TabIndex = 76;
			_chkQGLCnv_6.Text = "&6";
			_chkQGLCnv_6.UseVisualStyleBackColor = true;
			// 
			// _chkQGLCnv_7
			// 
			_chkQGLCnv_7.BackColor = SystemColors.Control;
			_chkQGLCnv_7.Cursor = Cursors.Default;
			_chkQGLCnv_7.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLCnv_7.ForeColor = SystemColors.ControlText;
			chkQGLCnv.SetIndex(_chkQGLCnv_7, 7);
			_chkQGLCnv_7.Location = new Point(221, 340);
			_chkQGLCnv_7.Name = "_chkQGLCnv_7";
			_chkQGLCnv_7.RightToLeft = RightToLeft.No;
			_chkQGLCnv_7.Size = new Size(37, 21);
			_chkQGLCnv_7.TabIndex = 77;
			_chkQGLCnv_7.Text = "&7";
			_chkQGLCnv_7.UseVisualStyleBackColor = true;
			// 
			// _chkQGLCnv_8
			// 
			_chkQGLCnv_8.BackColor = SystemColors.Control;
			_chkQGLCnv_8.Cursor = Cursors.Default;
			_chkQGLCnv_8.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLCnv_8.ForeColor = SystemColors.ControlText;
			chkQGLCnv.SetIndex(_chkQGLCnv_8, 8);
			_chkQGLCnv_8.Location = new Point(261, 340);
			_chkQGLCnv_8.Name = "_chkQGLCnv_8";
			_chkQGLCnv_8.RightToLeft = RightToLeft.No;
			_chkQGLCnv_8.Size = new Size(37, 21);
			_chkQGLCnv_8.TabIndex = 78;
			_chkQGLCnv_8.Text = "&8";
			_chkQGLCnv_8.UseVisualStyleBackColor = true;
			// 
			// _chkQGLCnv_9
			// 
			_chkQGLCnv_9.BackColor = SystemColors.Control;
			_chkQGLCnv_9.Cursor = Cursors.Default;
			_chkQGLCnv_9.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLCnv_9.ForeColor = SystemColors.ControlText;
			chkQGLCnv.SetIndex(_chkQGLCnv_9, 9);
			_chkQGLCnv_9.Location = new Point(301, 340);
			_chkQGLCnv_9.Name = "_chkQGLCnv_9";
			_chkQGLCnv_9.RightToLeft = RightToLeft.No;
			_chkQGLCnv_9.Size = new Size(37, 21);
			_chkQGLCnv_9.TabIndex = 79;
			_chkQGLCnv_9.Text = "&9";
			_chkQGLCnv_9.UseVisualStyleBackColor = true;
			// 
			// _chkQGLCnv_10
			// 
			_chkQGLCnv_10.BackColor = SystemColors.Control;
			_chkQGLCnv_10.Cursor = Cursors.Default;
			_chkQGLCnv_10.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_chkQGLCnv_10.ForeColor = SystemColors.ControlText;
			chkQGLCnv.SetIndex(_chkQGLCnv_10, 10);
			_chkQGLCnv_10.Location = new Point(341, 340);
			_chkQGLCnv_10.Name = "_chkQGLCnv_10";
			_chkQGLCnv_10.RightToLeft = RightToLeft.No;
			_chkQGLCnv_10.Size = new Size(37, 21);
			_chkQGLCnv_10.TabIndex = 80;
			_chkQGLCnv_10.Text = "&0";
			_chkQGLCnv_10.UseVisualStyleBackColor = true;
			// 
			// Frame13
			// 
			Frame13.BackColor = SystemColors.Control;
			Frame13.Controls.Add(_optConvTapeOut_2);
			Frame13.Controls.Add(_optConvTapeOut_1);
			Frame13.Controls.Add(_optConvTapeOut_0);
			Frame13.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame13.ForeColor = SystemColors.ControlText;
			Frame13.Location = new Point(15, 139);
			Frame13.Name = "Frame13";
			Frame13.RightToLeft = RightToLeft.No;
			Frame13.Size = new Size(141, 114);
			Frame13.TabIndex = 63;
			Frame13.TabStop = false;
			Frame13.Text = "Tape Out";
			// 
			// _optConvTapeOut_2
			// 
			_optConvTapeOut_2.BackColor = SystemColors.Control;
			_optConvTapeOut_2.Cursor = Cursors.Default;
			_optConvTapeOut_2.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optConvTapeOut_2.ForeColor = SystemColors.ControlText;
			optConvTapeOut.SetIndex(_optConvTapeOut_2, 2);
			_optConvTapeOut_2.Location = new Point(16, 57);
			_optConvTapeOut_2.Name = "_optConvTapeOut_2";
			_optConvTapeOut_2.RightToLeft = RightToLeft.No;
			_optConvTapeOut_2.Size = new Size(61, 17);
			_optConvTapeOut_2.TabIndex = 16;
			_optConvTapeOut_2.TabStop = true;
			_optConvTapeOut_2.Text = "&All";
			_optConvTapeOut_2.UseVisualStyleBackColor = true;
			// 
			// _optConvTapeOut_1
			// 
			_optConvTapeOut_1.BackColor = SystemColors.Control;
			_optConvTapeOut_1.Cursor = Cursors.Default;
			_optConvTapeOut_1.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optConvTapeOut_1.ForeColor = SystemColors.ControlText;
			optConvTapeOut.SetIndex(_optConvTapeOut_1, 1);
			_optConvTapeOut_1.Location = new Point(16, 41);
			_optConvTapeOut_1.Name = "_optConvTapeOut_1";
			_optConvTapeOut_1.RightToLeft = RightToLeft.No;
			_optConvTapeOut_1.Size = new Size(65, 17);
			_optConvTapeOut_1.TabIndex = 15;
			_optConvTapeOut_1.TabStop = true;
			_optConvTapeOut_1.Text = "&Marked";
			_optConvTapeOut_1.UseVisualStyleBackColor = true;
			// 
			// _optConvTapeOut_0
			// 
			_optConvTapeOut_0.BackColor = SystemColors.Control;
			_optConvTapeOut_0.Cursor = Cursors.Default;
			_optConvTapeOut_0.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_optConvTapeOut_0.ForeColor = SystemColors.ControlText;
			optConvTapeOut.SetIndex(_optConvTapeOut_0, 0);
			_optConvTapeOut_0.Location = new Point(16, 25);
			_optConvTapeOut_0.Name = "_optConvTapeOut_0";
			_optConvTapeOut_0.RightToLeft = RightToLeft.No;
			_optConvTapeOut_0.Size = new Size(47, 17);
			_optConvTapeOut_0.TabIndex = 14;
			_optConvTapeOut_0.TabStop = true;
			_optConvTapeOut_0.Text = "O&ff";
			_optConvTapeOut_0.UseVisualStyleBackColor = true;
			// 
			// Frame3
			// 
			Frame3.BackColor = SystemColors.Control;
			Frame3.Controls.Add(cmdSysGPS);
			Frame3.Controls.Add(chkSysGPSEnable);
			Frame3.Controls.Add(_Label27_2);
			Frame3.Controls.Add(_Label59_18);
			Frame3.Controls.Add(_Label59_17);
			Frame3.Controls.Add(lblSysLong);
			Frame3.Controls.Add(lblSysLat);
			Frame3.Controls.Add(lblSysRange);
			Frame3.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame3.ForeColor = SystemColors.ControlText;
			Frame3.Location = new Point(176, 139);
			Frame3.Name = "Frame3";
			Frame3.RightToLeft = RightToLeft.No;
			Frame3.Size = new Size(189, 114);
			Frame3.TabIndex = 59;
			Frame3.TabStop = false;
			Frame3.Text = "GPS (15/996T Only)";
			// 
			// cmdSysGPS
			// 
			cmdSysGPS.BackColor = SystemColors.Control;
			cmdSysGPS.Cursor = Cursors.Default;
			cmdSysGPS.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdSysGPS.ForeColor = SystemColors.ControlText;
			cmdSysGPS.Location = new Point(99, 86);
			cmdSysGPS.Name = "cmdSysGPS";
			cmdSysGPS.RightToLeft = RightToLeft.No;
			cmdSysGPS.Size = new Size(68, 25);
			cmdSysGPS.TabIndex = 18;
			cmdSysGPS.Text = "Edit...";
			cmdSysGPS.UseVisualStyleBackColor = true;
			// 
			// chkSysGPSEnable
			// 
			chkSysGPSEnable.BackColor = SystemColors.Control;
			chkSysGPSEnable.Cursor = Cursors.Default;
			chkSysGPSEnable.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkSysGPSEnable.ForeColor = SystemColors.ControlText;
			chkSysGPSEnable.Location = new Point(12, 12);
			chkSysGPSEnable.Name = "chkSysGPSEnable";
			chkSysGPSEnable.RightToLeft = RightToLeft.No;
			chkSysGPSEnable.Size = new Size(74, 17);
			chkSysGPSEnable.TabIndex = 17;
			chkSysGPSEnable.Text = "E&nabled";
			chkSysGPSEnable.UseVisualStyleBackColor = true;
			// 
			// _Label27_2
			// 
			_Label27_2.AutoSize = true;
			_Label27_2.BackColor = SystemColors.Control;
			_Label27_2.Cursor = Cursors.Default;
			_Label27_2.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label27_2.ForeColor = SystemColors.ControlText;
			Label27.SetIndex(_Label27_2, 2);
			_Label27_2.Location = new Point(21, 63);
			_Label27_2.Name = "_Label27_2";
			_Label27_2.RightToLeft = RightToLeft.No;
			_Label27_2.Size = new Size(41, 14);
			_Label27_2.TabIndex = 91;
			_Label27_2.Text = "Range:";
			// 
			// _Label59_18
			// 
			_Label59_18.AutoSize = true;
			_Label59_18.BackColor = SystemColors.Control;
			_Label59_18.Cursor = Cursors.Default;
			_Label59_18.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label59_18.ForeColor = SystemColors.ControlText;
			Label59.SetIndex(_Label59_18, 18);
			_Label59_18.Location = new Point(15, 31);
			_Label59_18.Name = "_Label59_18";
			_Label59_18.RightToLeft = RightToLeft.No;
			_Label59_18.Size = new Size(45, 14);
			_Label59_18.TabIndex = 89;
			_Label59_18.Text = "Latitude";
			_Label59_18.TextAlign = ContentAlignment.TopCenter;
			// 
			// _Label59_17
			// 
			_Label59_17.AutoSize = true;
			_Label59_17.BackColor = SystemColors.Control;
			_Label59_17.Cursor = Cursors.Default;
			_Label59_17.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label59_17.ForeColor = SystemColors.ControlText;
			Label59.SetIndex(_Label59_17, 17);
			_Label59_17.Location = new Point(3, 47);
			_Label59_17.Name = "_Label59_17";
			_Label59_17.RightToLeft = RightToLeft.No;
			_Label59_17.Size = new Size(60, 14);
			_Label59_17.TabIndex = 88;
			_Label59_17.Text = "Longtitude:";
			_Label59_17.TextAlign = ContentAlignment.TopCenter;
			// 
			// lblSysLong
			// 
			lblSysLong.AutoSize = true;
			lblSysLong.BackColor = SystemColors.Control;
			lblSysLong.Cursor = Cursors.Default;
			lblSysLong.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSysLong.ForeColor = SystemColors.ControlText;
			lblSysLong.Location = new Point(59, 47);
			lblSysLong.Name = "lblSysLong";
			lblSysLong.RightToLeft = RightToLeft.No;
			lblSysLong.Size = new Size(60, 14);
			lblSysLong.TabIndex = 62;
			lblSysLong.Text = "lblSysLong";
			// 
			// lblSysLat
			// 
			lblSysLat.AutoSize = true;
			lblSysLat.BackColor = SystemColors.Control;
			lblSysLat.Cursor = Cursors.Default;
			lblSysLat.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSysLat.ForeColor = SystemColors.ControlText;
			lblSysLat.Location = new Point(59, 31);
			lblSysLat.Name = "lblSysLat";
			lblSysLat.RightToLeft = RightToLeft.No;
			lblSysLat.Size = new Size(51, 14);
			lblSysLat.TabIndex = 61;
			lblSysLat.Text = "lblSysLat";
			// 
			// lblSysRange
			// 
			lblSysRange.AutoSize = true;
			lblSysRange.BackColor = SystemColors.Control;
			lblSysRange.Cursor = Cursors.Default;
			lblSysRange.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblSysRange.ForeColor = SystemColors.ControlText;
			lblSysRange.Location = new Point(59, 63);
			lblSysRange.Name = "lblSysRange";
			lblSysRange.RightToLeft = RightToLeft.No;
			lblSysRange.Size = new Size(67, 14);
			lblSysRange.TabIndex = 60;
			lblSysRange.Text = "lblSysRange";
			// 
			// txtSiteName
			// 
			txtSiteName.AcceptsReturn = true;
			txtSiteName.BackColor = SystemColors.Window;
			txtSiteName.Cursor = Cursors.IBeam;
			txtSiteName.Font = new Font("Lucida Console", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtSiteName.ForeColor = SystemColors.WindowText;
			txtSiteName.Location = new Point(16, 40);
			txtSiteName.MaxLength = 16;
			txtSiteName.Name = "txtSiteName";
			txtSiteName.RightToLeft = RightToLeft.No;
			txtSiteName.Size = new Size(145, 18);
			txtSiteName.TabIndex = 1;
			// 
			// _Label28_25
			// 
			_Label28_25.AutoSize = true;
			_Label28_25.BackColor = SystemColors.Control;
			_Label28_25.Cursor = Cursors.Default;
			_Label28_25.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_25.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_25, 25);
			_Label28_25.Location = new Point(168, 76);
			_Label28_25.Name = "_Label28_25";
			_Label28_25.RightToLeft = RightToLeft.No;
			_Label28_25.Size = new Size(216, 14);
			_Label28_25.TabIndex = 120;
			_Label28_25.Text = "Hold Time                                  Delay Time   ";
			// 
			// _Label28_35
			// 
			_Label28_35.AutoSize = true;
			_Label28_35.BackColor = SystemColors.Control;
			_Label28_35.Cursor = Cursors.Default;
			_Label28_35.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_35.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_35, 35);
			_Label28_35.Location = new Point(17, 268);
			_Label28_35.Name = "_Label28_35";
			_Label28_35.RightToLeft = RightToLeft.No;
			_Label28_35.Size = new Size(132, 14);
			_Label28_35.TabIndex = 99;
			_Label28_35.Text = "Quick Key Enable/Disable:";
			// 
			// _Label28_34
			// 
			_Label28_34.AutoSize = true;
			_Label28_34.BackColor = SystemColors.Control;
			_Label28_34.Cursor = Cursors.Default;
			_Label28_34.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_34.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_34, 34);
			_Label28_34.Location = new Point(29, 284);
			_Label28_34.Name = "_Label28_34";
			_Label28_34.RightToLeft = RightToLeft.No;
			_Label28_34.Size = new Size(530, 14);
			_Label28_34.TabIndex = 98;
			_Label28_34.Text = "Groups assigned the following quick keys can be enabled here. One key can be assi" + "gned to multiple groups.";
			// 
			// _Label28_24
			// 
			_Label28_24.AutoSize = true;
			_Label28_24.BackColor = SystemColors.Control;
			_Label28_24.Cursor = Cursors.Default;
			_Label28_24.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_24.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_24, 24);
			_Label28_24.Location = new Point(12, 24);
			_Label28_24.Name = "_Label28_24";
			_Label28_24.RightToLeft = RightToLeft.No;
			_Label28_24.Size = new Size(521, 14);
			_Label28_24.TabIndex = 96;
			_Label28_24.Text = "Name                                          Quick Key                          " + "        Startup Key          APCO Mode      Threshold";
			// 
			// frmFleetMap
			// 
			frmFleetMap.BackColor = SystemColors.Control;
			frmFleetMap.Controls.Add(_cmbSizeCode_7);
			frmFleetMap.Controls.Add(cmdSaveFleetMap);
			frmFleetMap.Controls.Add(cmbFleetMap);
			frmFleetMap.Controls.Add(_cmbSizeCode_6);
			frmFleetMap.Controls.Add(_cmbSizeCode_5);
			frmFleetMap.Controls.Add(_cmbSizeCode_4);
			frmFleetMap.Controls.Add(_cmbSizeCode_3);
			frmFleetMap.Controls.Add(_cmbSizeCode_2);
			frmFleetMap.Controls.Add(_cmbSizeCode_1);
			frmFleetMap.Controls.Add(_cmbSizeCode_0);
			frmFleetMap.Controls.Add(Label26);
			frmFleetMap.Controls.Add(Label31);
			frmFleetMap.Controls.Add(_Label28_2);
			frmFleetMap.Controls.Add(Label30);
			frmFleetMap.Controls.Add(Label29);
			frmFleetMap.Controls.Add(_Label28_13);
			frmFleetMap.Controls.Add(_Label28_12);
			frmFleetMap.Controls.Add(_Label28_11);
			frmFleetMap.Controls.Add(_Label28_10);
			frmFleetMap.Controls.Add(_Label28_9);
			frmFleetMap.Controls.Add(_Label28_1);
			frmFleetMap.Controls.Add(_Label28_0);
			frmFleetMap.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			frmFleetMap.ForeColor = SystemColors.ControlText;
			frmFleetMap.Location = new Point(16, 9);
			frmFleetMap.Name = "frmFleetMap";
			frmFleetMap.RightToLeft = RightToLeft.No;
			frmFleetMap.Size = new Size(100, 58);
			frmFleetMap.TabIndex = 43;
			frmFleetMap.TabStop = false;
			frmFleetMap.Text = "Custom Fleet Mapping";
			frmFleetMap.Visible = false;
			// 
			// _cmbSizeCode_7
			// 
			_cmbSizeCode_7.BackColor = SystemColors.Window;
			_cmbSizeCode_7.Cursor = Cursors.Default;
			_cmbSizeCode_7.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSizeCode_7.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSizeCode_7.ForeColor = SystemColors.WindowText;
			cmbSizeCode.SetIndex(_cmbSizeCode_7, 7);
			_cmbSizeCode_7.Location = new Point(96, 312);
			_cmbSizeCode_7.Name = "_cmbSizeCode_7";
			_cmbSizeCode_7.RightToLeft = RightToLeft.No;
			_cmbSizeCode_7.Size = new Size(49, 22);
			_cmbSizeCode_7.TabIndex = 20;
			// 
			// cmdSaveFleetMap
			// 
			cmdSaveFleetMap.BackColor = SystemColors.Control;
			cmdSaveFleetMap.Cursor = Cursors.Default;
			cmdSaveFleetMap.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdSaveFleetMap.ForeColor = SystemColors.ControlText;
			cmdSaveFleetMap.Location = new Point(424, 344);
			cmdSaveFleetMap.Name = "cmdSaveFleetMap";
			cmdSaveFleetMap.RightToLeft = RightToLeft.No;
			cmdSaveFleetMap.Size = new Size(89, 25);
			cmdSaveFleetMap.TabIndex = 21;
			cmdSaveFleetMap.Text = "Save && Appl&y";
			cmdSaveFleetMap.UseVisualStyleBackColor = true;
			// 
			// cmbFleetMap
			// 
			cmbFleetMap.BackColor = SystemColors.Window;
			cmbFleetMap.Cursor = Cursors.Default;
			cmbFleetMap.DropDownStyle = ComboBoxStyle.DropDownList;
			cmbFleetMap.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmbFleetMap.ForeColor = SystemColors.WindowText;
			cmbFleetMap.Location = new Point(152, 72);
			cmbFleetMap.Name = "cmbFleetMap";
			cmbFleetMap.RightToLeft = RightToLeft.No;
			cmbFleetMap.Size = new Size(105, 22);
			cmbFleetMap.TabIndex = 12;
			// 
			// _cmbSizeCode_6
			// 
			_cmbSizeCode_6.BackColor = SystemColors.Window;
			_cmbSizeCode_6.Cursor = Cursors.Default;
			_cmbSizeCode_6.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSizeCode_6.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSizeCode_6.ForeColor = SystemColors.WindowText;
			cmbSizeCode.SetIndex(_cmbSizeCode_6, 6);
			_cmbSizeCode_6.Location = new Point(96, 288);
			_cmbSizeCode_6.Name = "_cmbSizeCode_6";
			_cmbSizeCode_6.RightToLeft = RightToLeft.No;
			_cmbSizeCode_6.Size = new Size(49, 22);
			_cmbSizeCode_6.TabIndex = 19;
			// 
			// _cmbSizeCode_5
			// 
			_cmbSizeCode_5.BackColor = SystemColors.Window;
			_cmbSizeCode_5.Cursor = Cursors.Default;
			_cmbSizeCode_5.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSizeCode_5.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSizeCode_5.ForeColor = SystemColors.WindowText;
			cmbSizeCode.SetIndex(_cmbSizeCode_5, 5);
			_cmbSizeCode_5.Location = new Point(96, 264);
			_cmbSizeCode_5.Name = "_cmbSizeCode_5";
			_cmbSizeCode_5.RightToLeft = RightToLeft.No;
			_cmbSizeCode_5.Size = new Size(49, 22);
			_cmbSizeCode_5.TabIndex = 18;
			// 
			// _cmbSizeCode_4
			// 
			_cmbSizeCode_4.BackColor = SystemColors.Window;
			_cmbSizeCode_4.Cursor = Cursors.Default;
			_cmbSizeCode_4.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSizeCode_4.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSizeCode_4.ForeColor = SystemColors.WindowText;
			cmbSizeCode.SetIndex(_cmbSizeCode_4, 4);
			_cmbSizeCode_4.Location = new Point(96, 240);
			_cmbSizeCode_4.Name = "_cmbSizeCode_4";
			_cmbSizeCode_4.RightToLeft = RightToLeft.No;
			_cmbSizeCode_4.Size = new Size(49, 22);
			_cmbSizeCode_4.TabIndex = 17;
			// 
			// _cmbSizeCode_3
			// 
			_cmbSizeCode_3.BackColor = SystemColors.Window;
			_cmbSizeCode_3.Cursor = Cursors.Default;
			_cmbSizeCode_3.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSizeCode_3.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSizeCode_3.ForeColor = SystemColors.WindowText;
			cmbSizeCode.SetIndex(_cmbSizeCode_3, 3);
			_cmbSizeCode_3.Location = new Point(96, 216);
			_cmbSizeCode_3.Name = "_cmbSizeCode_3";
			_cmbSizeCode_3.RightToLeft = RightToLeft.No;
			_cmbSizeCode_3.Size = new Size(49, 22);
			_cmbSizeCode_3.TabIndex = 16;
			// 
			// _cmbSizeCode_2
			// 
			_cmbSizeCode_2.BackColor = SystemColors.Window;
			_cmbSizeCode_2.Cursor = Cursors.Default;
			_cmbSizeCode_2.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSizeCode_2.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSizeCode_2.ForeColor = SystemColors.WindowText;
			cmbSizeCode.SetIndex(_cmbSizeCode_2, 2);
			_cmbSizeCode_2.Location = new Point(96, 192);
			_cmbSizeCode_2.Name = "_cmbSizeCode_2";
			_cmbSizeCode_2.RightToLeft = RightToLeft.No;
			_cmbSizeCode_2.Size = new Size(49, 22);
			_cmbSizeCode_2.TabIndex = 15;
			// 
			// _cmbSizeCode_1
			// 
			_cmbSizeCode_1.BackColor = SystemColors.Window;
			_cmbSizeCode_1.Cursor = Cursors.Default;
			_cmbSizeCode_1.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSizeCode_1.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSizeCode_1.ForeColor = SystemColors.WindowText;
			cmbSizeCode.SetIndex(_cmbSizeCode_1, 1);
			_cmbSizeCode_1.Location = new Point(96, 168);
			_cmbSizeCode_1.Name = "_cmbSizeCode_1";
			_cmbSizeCode_1.RightToLeft = RightToLeft.No;
			_cmbSizeCode_1.Size = new Size(49, 22);
			_cmbSizeCode_1.TabIndex = 14;
			// 
			// _cmbSizeCode_0
			// 
			_cmbSizeCode_0.BackColor = SystemColors.Window;
			_cmbSizeCode_0.Cursor = Cursors.Default;
			_cmbSizeCode_0.DropDownStyle = ComboBoxStyle.DropDownList;
			_cmbSizeCode_0.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmbSizeCode_0.ForeColor = SystemColors.WindowText;
			cmbSizeCode.SetIndex(_cmbSizeCode_0, 0);
			_cmbSizeCode_0.Location = new Point(96, 144);
			_cmbSizeCode_0.Name = "_cmbSizeCode_0";
			_cmbSizeCode_0.RightToLeft = RightToLeft.No;
			_cmbSizeCode_0.Size = new Size(49, 22);
			_cmbSizeCode_0.TabIndex = 13;
			// 
			// Label26
			// 
			Label26.AutoSize = true;
			Label26.BackColor = SystemColors.Control;
			Label26.Cursor = Cursors.Default;
			Label26.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label26.ForeColor = SystemColors.ControlText;
			Label26.Location = new Point(96, 120);
			Label26.Name = "Label26";
			Label26.RightToLeft = RightToLeft.No;
			Label26.Size = new Size(56, 14);
			Label26.TabIndex = 55;
			Label26.Text = "Size Code";
			// 
			// Label31
			// 
			Label31.AutoSize = true;
			Label31.BackColor = SystemColors.Control;
			Label31.Cursor = Cursors.Default;
			Label31.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label31.ForeColor = SystemColors.ControlText;
			Label31.Location = new Point(24, 120);
			Label31.Name = "Label31";
			Label31.RightToLeft = RightToLeft.No;
			Label31.Size = new Size(64, 14);
			Label31.TabIndex = 54;
			Label31.Text = "Block Code:";
			// 
			// _Label28_2
			// 
			_Label28_2.BackColor = SystemColors.Control;
			_Label28_2.Cursor = Cursors.Default;
			_Label28_2.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_2.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_2, 2);
			_Label28_2.Location = new Point(72, 312);
			_Label28_2.Name = "_Label28_2";
			_Label28_2.RightToLeft = RightToLeft.No;
			_Label28_2.Size = new Size(17, 17);
			_Label28_2.TabIndex = 53;
			_Label28_2.Text = "7";
			// 
			// Label30
			// 
			Label30.BackColor = SystemColors.Control;
			Label30.Cursor = Cursors.Default;
			Label30.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label30.ForeColor = SystemColors.ControlText;
			Label30.Location = new Point(40, 74);
			Label30.Name = "Label30";
			Label30.RightToLeft = RightToLeft.No;
			Label30.Size = new Size(100, 15);
			Label30.TabIndex = 52;
			Label30.Text = "Choose Fleet Map:";
			// 
			// Label29
			// 
			Label29.BackColor = SystemColors.Control;
			Label29.Cursor = Cursors.Default;
			Label29.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label29.ForeColor = SystemColors.ControlText;
			Label29.Location = new Point(16, 24);
			Label29.Name = "Label29";
			Label29.RightToLeft = RightToLeft.No;
			Label29.Size = new Size(473, 25);
			Label29.TabIndex = 51;
			Label29.Text = "Fleet mapping is applicable only to Motorola Type I and Type II Hybrids. If unsur" + "e, leave default.";
			// 
			// _Label28_13
			// 
			_Label28_13.BackColor = SystemColors.Control;
			_Label28_13.Cursor = Cursors.Default;
			_Label28_13.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_13.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_13, 13);
			_Label28_13.Location = new Point(72, 192);
			_Label28_13.Name = "_Label28_13";
			_Label28_13.RightToLeft = RightToLeft.No;
			_Label28_13.Size = new Size(17, 17);
			_Label28_13.TabIndex = 50;
			_Label28_13.Text = "2";
			// 
			// _Label28_12
			// 
			_Label28_12.BackColor = SystemColors.Control;
			_Label28_12.Cursor = Cursors.Default;
			_Label28_12.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_12.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_12, 12);
			_Label28_12.Location = new Point(72, 216);
			_Label28_12.Name = "_Label28_12";
			_Label28_12.RightToLeft = RightToLeft.No;
			_Label28_12.Size = new Size(17, 17);
			_Label28_12.TabIndex = 49;
			_Label28_12.Text = "3";
			// 
			// _Label28_11
			// 
			_Label28_11.BackColor = SystemColors.Control;
			_Label28_11.Cursor = Cursors.Default;
			_Label28_11.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_11.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_11, 11);
			_Label28_11.Location = new Point(72, 240);
			_Label28_11.Name = "_Label28_11";
			_Label28_11.RightToLeft = RightToLeft.No;
			_Label28_11.Size = new Size(17, 17);
			_Label28_11.TabIndex = 48;
			_Label28_11.Text = "4";
			// 
			// _Label28_10
			// 
			_Label28_10.BackColor = SystemColors.Control;
			_Label28_10.Cursor = Cursors.Default;
			_Label28_10.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_10.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_10, 10);
			_Label28_10.Location = new Point(72, 264);
			_Label28_10.Name = "_Label28_10";
			_Label28_10.RightToLeft = RightToLeft.No;
			_Label28_10.Size = new Size(17, 17);
			_Label28_10.TabIndex = 47;
			_Label28_10.Text = "5";
			// 
			// _Label28_9
			// 
			_Label28_9.BackColor = SystemColors.Control;
			_Label28_9.Cursor = Cursors.Default;
			_Label28_9.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_9.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_9, 9);
			_Label28_9.Location = new Point(72, 288);
			_Label28_9.Name = "_Label28_9";
			_Label28_9.RightToLeft = RightToLeft.No;
			_Label28_9.Size = new Size(17, 17);
			_Label28_9.TabIndex = 46;
			_Label28_9.Text = "6";
			// 
			// _Label28_1
			// 
			_Label28_1.BackColor = SystemColors.Control;
			_Label28_1.Cursor = Cursors.Default;
			_Label28_1.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_1.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_1, 1);
			_Label28_1.Location = new Point(72, 168);
			_Label28_1.Name = "_Label28_1";
			_Label28_1.RightToLeft = RightToLeft.No;
			_Label28_1.Size = new Size(17, 17);
			_Label28_1.TabIndex = 45;
			_Label28_1.Text = "1";
			// 
			// _Label28_0
			// 
			_Label28_0.BackColor = SystemColors.Control;
			_Label28_0.Cursor = Cursors.Default;
			_Label28_0.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_0.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_0, 0);
			_Label28_0.Location = new Point(72, 144);
			_Label28_0.Name = "_Label28_0";
			_Label28_0.RightToLeft = RightToLeft.No;
			_Label28_0.Size = new Size(17, 17);
			_Label28_0.TabIndex = 44;
			_Label28_0.Text = "0";
			// 
			// frmGroupTrunk
			// 
			frmGroupTrunk.BackColor = SystemColors.Control;
			frmGroupTrunk.Controls.Add(_cmdFreeGQK_1);
			frmGroupTrunk.Controls.Add(GroupBox3);
			frmGroupTrunk.Controls.Add(_cmdJustTGID_2);
			frmGroupTrunk.Controls.Add(chkTGIDSimpleView);
			frmGroupTrunk.Controls.Add(_cmdJustTGID_1);
			frmGroupTrunk.Controls.Add(grdTGID);
			frmGroupTrunk.Controls.Add(_cmdJustTGID_0);
			frmGroupTrunk.Controls.Add(_cmdJustTGIDChan_2);
			frmGroupTrunk.Controls.Add(cmbTGIDGroupQuickkey);
			frmGroupTrunk.Controls.Add(_cmdJustTGIDChan_1);
			frmGroupTrunk.Controls.Add(txtTGIDGroupName);
			frmGroupTrunk.Controls.Add(_cmdJustTGIDChan_0);
			frmGroupTrunk.Controls.Add(chkTGIDGroupLockout);
			frmGroupTrunk.Controls.Add(cmdMoveDownTGID);
			frmGroupTrunk.Controls.Add(_Label28_26);
			frmGroupTrunk.Controls.Add(cmdMoveUpTGID);
			frmGroupTrunk.Controls.Add(cmdNewTGID);
			frmGroupTrunk.Controls.Add(cmdDelTGID);
			frmGroupTrunk.Controls.Add(cmdEZGrabTGID);
			frmGroupTrunk.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			frmGroupTrunk.ForeColor = SystemColors.ControlText;
			frmGroupTrunk.Location = new Point(299, 59);
			frmGroupTrunk.Name = "frmGroupTrunk";
			frmGroupTrunk.RightToLeft = RightToLeft.No;
			frmGroupTrunk.Size = new Size(137, 190);
			frmGroupTrunk.TabIndex = 40;
			frmGroupTrunk.TabStop = false;
			frmGroupTrunk.Text = "Group && Channel Options - Trunked System";
			frmGroupTrunk.Visible = false;
			// 
			// _cmdFreeGQK_1
			// 
			_cmdFreeGQK_1.BackColor = SystemColors.Control;
			_cmdFreeGQK_1.Cursor = Cursors.Default;
			_cmdFreeGQK_1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdFreeGQK_1.ForeColor = SystemColors.ControlText;
			cmdFreeGQK.SetIndex(_cmdFreeGQK_1, 1);
			_cmdFreeGQK_1.Location = new Point(268, 39);
			_cmdFreeGQK_1.Name = "_cmdFreeGQK_1";
			_cmdFreeGQK_1.RightToLeft = RightToLeft.No;
			_cmdFreeGQK_1.Size = new Size(61, 21);
			_cmdFreeGQK_1.TabIndex = 39;
			_cmdFreeGQK_1.Text = "Fi&nd Free";
			_cmdFreeGQK_1.UseVisualStyleBackColor = true;
			// 
			// GroupBox3
			// 
			GroupBox3.BackColor = SystemColors.Control;
			GroupBox3.Controls.Add(cmdTGIDGpsEdit);
			GroupBox3.Controls.Add(chkTGIDGpsEnabled);
			GroupBox3.Controls.Add(Label7);
			GroupBox3.Controls.Add(Label8);
			GroupBox3.Controls.Add(Label9);
			GroupBox3.Controls.Add(lblTGIDLong);
			GroupBox3.Controls.Add(lblTGIDLat);
			GroupBox3.Controls.Add(lblTGIDRange);
			GroupBox3.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			GroupBox3.ForeColor = SystemColors.ControlText;
			GroupBox3.Location = new Point(463, 8);
			GroupBox3.Name = "GroupBox3";
			GroupBox3.RightToLeft = RightToLeft.No;
			GroupBox3.Size = new Size(189, 100);
			GroupBox3.TabIndex = 60;
			GroupBox3.TabStop = false;
			GroupBox3.Text = "GPS (XT Scanners Only)";
			// 
			// cmdTGIDGpsEdit
			// 
			cmdTGIDGpsEdit.BackColor = SystemColors.Control;
			cmdTGIDGpsEdit.Cursor = Cursors.Default;
			cmdTGIDGpsEdit.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdTGIDGpsEdit.ForeColor = SystemColors.ControlText;
			cmdTGIDGpsEdit.Location = new Point(119, 76);
			cmdTGIDGpsEdit.Name = "cmdTGIDGpsEdit";
			cmdTGIDGpsEdit.RightToLeft = RightToLeft.No;
			cmdTGIDGpsEdit.Size = new Size(68, 22);
			cmdTGIDGpsEdit.TabIndex = 18;
			cmdTGIDGpsEdit.Text = "Edit...";
			cmdTGIDGpsEdit.UseVisualStyleBackColor = true;
			// 
			// chkTGIDGpsEnabled
			// 
			chkTGIDGpsEnabled.BackColor = SystemColors.Control;
			chkTGIDGpsEnabled.Cursor = Cursors.Default;
			chkTGIDGpsEnabled.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkTGIDGpsEnabled.ForeColor = SystemColors.ControlText;
			chkTGIDGpsEnabled.Location = new Point(12, 12);
			chkTGIDGpsEnabled.Name = "chkTGIDGpsEnabled";
			chkTGIDGpsEnabled.RightToLeft = RightToLeft.No;
			chkTGIDGpsEnabled.Size = new Size(74, 17);
			chkTGIDGpsEnabled.TabIndex = 17;
			chkTGIDGpsEnabled.Text = "E&nabled";
			chkTGIDGpsEnabled.UseVisualStyleBackColor = true;
			// 
			// Label7
			// 
			Label7.AutoSize = true;
			Label7.BackColor = SystemColors.Control;
			Label7.Cursor = Cursors.Default;
			Label7.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label7.ForeColor = SystemColors.ControlText;
			Label7.Location = new Point(21, 63);
			Label7.Name = "Label7";
			Label7.RightToLeft = RightToLeft.No;
			Label7.Size = new Size(41, 14);
			Label7.TabIndex = 91;
			Label7.Text = "Range:";
			// 
			// Label8
			// 
			Label8.AutoSize = true;
			Label8.BackColor = SystemColors.Control;
			Label8.Cursor = Cursors.Default;
			Label8.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label8.ForeColor = SystemColors.ControlText;
			Label8.Location = new Point(15, 31);
			Label8.Name = "Label8";
			Label8.RightToLeft = RightToLeft.No;
			Label8.Size = new Size(45, 14);
			Label8.TabIndex = 89;
			Label8.Text = "Latitude";
			Label8.TextAlign = ContentAlignment.TopCenter;
			// 
			// Label9
			// 
			Label9.AutoSize = true;
			Label9.BackColor = SystemColors.Control;
			Label9.Cursor = Cursors.Default;
			Label9.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label9.ForeColor = SystemColors.ControlText;
			Label9.Location = new Point(3, 47);
			Label9.Name = "Label9";
			Label9.RightToLeft = RightToLeft.No;
			Label9.Size = new Size(60, 14);
			Label9.TabIndex = 88;
			Label9.Text = "Longtitude:";
			Label9.TextAlign = ContentAlignment.TopCenter;
			// 
			// lblTGIDLong
			// 
			lblTGIDLong.AutoSize = true;
			lblTGIDLong.BackColor = SystemColors.Control;
			lblTGIDLong.Cursor = Cursors.Default;
			lblTGIDLong.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTGIDLong.ForeColor = SystemColors.ControlText;
			lblTGIDLong.Location = new Point(59, 47);
			lblTGIDLong.Name = "lblTGIDLong";
			lblTGIDLong.RightToLeft = RightToLeft.No;
			lblTGIDLong.Size = new Size(64, 14);
			lblTGIDLong.TabIndex = 62;
			lblTGIDLong.Text = "lblTGIDLong";
			// 
			// lblTGIDLat
			// 
			lblTGIDLat.AutoSize = true;
			lblTGIDLat.BackColor = SystemColors.Control;
			lblTGIDLat.Cursor = Cursors.Default;
			lblTGIDLat.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTGIDLat.ForeColor = SystemColors.ControlText;
			lblTGIDLat.Location = new Point(59, 31);
			lblTGIDLat.Name = "lblTGIDLat";
			lblTGIDLat.RightToLeft = RightToLeft.No;
			lblTGIDLat.Size = new Size(55, 14);
			lblTGIDLat.TabIndex = 61;
			lblTGIDLat.Text = "lblTGIDLat";
			// 
			// lblTGIDRange
			// 
			lblTGIDRange.AutoSize = true;
			lblTGIDRange.BackColor = SystemColors.Control;
			lblTGIDRange.Cursor = Cursors.Default;
			lblTGIDRange.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblTGIDRange.ForeColor = SystemColors.ControlText;
			lblTGIDRange.Location = new Point(59, 63);
			lblTGIDRange.Name = "lblTGIDRange";
			lblTGIDRange.RightToLeft = RightToLeft.No;
			lblTGIDRange.Size = new Size(71, 14);
			lblTGIDRange.TabIndex = 60;
			lblTGIDRange.Text = "lblTGIDRange";
			// 
			// chkTGIDSimpleView
			// 
			chkTGIDSimpleView.BackColor = SystemColors.Control;
			chkTGIDSimpleView.Cursor = Cursors.Default;
			chkTGIDSimpleView.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkTGIDSimpleView.ForeColor = SystemColors.ControlText;
			chkTGIDSimpleView.Location = new Point(16, 76);
			chkTGIDSimpleView.Name = "chkTGIDSimpleView";
			chkTGIDSimpleView.RightToLeft = RightToLeft.No;
			chkTGIDSimpleView.Size = new Size(89, 19);
			chkTGIDSimpleView.TabIndex = 41;
			chkTGIDSimpleView.Text = "Simple View";
			chkTGIDSimpleView.UseVisualStyleBackColor = true;
			// 
			// grdTGID
			// 
			grdTGID.AccessibleDescription = "This grid contains every TGID channel programmied into this group";
			grdTGID.AccessibleName = "TGID Channels";
			grdTGID.AllowUserToAddRows = false;
			grdTGID.AllowUserToDeleteRows = false;
			grdTGID.AllowUserToResizeRows = false;
			grdTGID.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			grdTGID.BackgroundColor = SystemColors.MenuBar;
			grdTGID.BorderStyle = BorderStyle.Fixed3D;
			grdTGID.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdTGID.Columns.AddRange(new DataGridViewColumn[] { txtTGID, colTGID, colLO, colTGIDPri, cmbTGIDAlertTone, cmbTGIDAlertLevel, grdTGID_AltColor, grdTGID_AltPat, grdTGID_VolOffset, cmbTGIDAudioType, grdTGID_NumTag, colTapeOut, txtTGIDComment });
			grdTGID.ImeMode = ImeMode.Off;
			grdTGID.Location = new Point(14, 115);
			grdTGID.Name = "grdTGID";
			grdTGID.RowHeadersVisible = false;
			grdTGID.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grdTGID.ShowCellToolTips = false;
			grdTGID.ShowEditingIcon = false;
			grdTGID.Size = new Size(118, 66);
			grdTGID.TabIndex = 50;
			// 
			// txtTGID
			// 
			txtTGID.HeaderText = "Display";
			txtTGID.MaxInputLength = 16;
			txtTGID.Name = "txtTGID";
			txtTGID.SortMode = DataGridViewColumnSortMode.NotSortable;
			txtTGID.Width = 140;
			// 
			// colTGID
			// 
			colTGID.HeaderText = "TGID";
			colTGID.MaxInputLength = 15;
			colTGID.Name = "colTGID";
			colTGID.SortMode = DataGridViewColumnSortMode.NotSortable;
			// 
			// colLO
			// 
			colLO.HeaderText = "L/O";
			colLO.Name = "colLO";
			colLO.Width = 40;
			// 
			// colTGIDPri
			// 
			colTGIDPri.HeaderText = "Pri";
			colTGIDPri.Name = "colTGIDPri";
			colTGIDPri.Width = 50;
			// 
			// cmbTGIDAlertTone
			// 
			DataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleCenter;
			cmbTGIDAlertTone.DefaultCellStyle = DataGridViewCellStyle3;
			cmbTGIDAlertTone.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			cmbTGIDAlertTone.FlatStyle = FlatStyle.System;
			cmbTGIDAlertTone.HeaderText = "Alt Tone";
			cmbTGIDAlertTone.Name = "cmbTGIDAlertTone";
			cmbTGIDAlertTone.Width = 60;
			// 
			// cmbTGIDAlertLevel
			// 
			cmbTGIDAlertLevel.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			cmbTGIDAlertLevel.FlatStyle = FlatStyle.System;
			cmbTGIDAlertLevel.HeaderText = "Alt Level";
			cmbTGIDAlertLevel.Name = "cmbTGIDAlertLevel";
			cmbTGIDAlertLevel.ToolTipText = "Alert tone volume level. 0 = Auto";
			cmbTGIDAlertLevel.Width = 60;
			// 
			// grdTGID_AltColor
			// 
			grdTGID_AltColor.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdTGID_AltColor.FlatStyle = FlatStyle.System;
			grdTGID_AltColor.HeaderText = "Alt Color";
			grdTGID_AltColor.Name = "grdTGID_AltColor";
			grdTGID_AltColor.Width = 60;
			// 
			// grdTGID_AltPat
			// 
			grdTGID_AltPat.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdTGID_AltPat.FlatStyle = FlatStyle.System;
			grdTGID_AltPat.HeaderText = "Alt Patern";
			grdTGID_AltPat.Name = "grdTGID_AltPat";
			grdTGID_AltPat.Width = 60;
			// 
			// grdTGID_VolOffset
			// 
			grdTGID_VolOffset.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdTGID_VolOffset.FlatStyle = FlatStyle.System;
			grdTGID_VolOffset.HeaderText = "Vol Adj";
			grdTGID_VolOffset.Name = "grdTGID_VolOffset";
			grdTGID_VolOffset.Width = 60;
			// 
			// cmbTGIDAudioType
			// 
			cmbTGIDAudioType.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			cmbTGIDAudioType.FlatStyle = FlatStyle.System;
			cmbTGIDAudioType.HeaderText = "AudioType";
			cmbTGIDAudioType.Name = "cmbTGIDAudioType";
			cmbTGIDAudioType.Width = 70;
			// 
			// grdTGID_NumTag
			// 
			grdTGID_NumTag.HeaderText = "Num Tag";
			grdTGID_NumTag.Name = "grdTGID_NumTag";
			grdTGID_NumTag.SortMode = DataGridViewColumnSortMode.NotSortable;
			grdTGID_NumTag.Width = 65;
			// 
			// colTapeOut
			// 
			colTapeOut.HeaderText = "Rec Out";
			colTapeOut.Name = "colTapeOut";
			colTapeOut.Width = 60;
			// 
			// txtTGIDComment
			// 
			txtTGIDComment.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			txtTGIDComment.HeaderText = "Comment";
			txtTGIDComment.MaxInputLength = 255;
			txtTGIDComment.MinimumWidth = 100;
			txtTGIDComment.Name = "txtTGIDComment";
			txtTGIDComment.SortMode = DataGridViewColumnSortMode.NotSortable;
			// 
			// txtTGIDGroupName
			// 
			txtTGIDGroupName.AcceptsReturn = true;
			txtTGIDGroupName.BackColor = SystemColors.Window;
			txtTGIDGroupName.Cursor = Cursors.IBeam;
			txtTGIDGroupName.Font = new Font("Lucida Console", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtTGIDGroupName.ForeColor = SystemColors.WindowText;
			txtTGIDGroupName.Location = new Point(14, 39);
			txtTGIDGroupName.MaxLength = 16;
			txtTGIDGroupName.Name = "txtTGIDGroupName";
			txtTGIDGroupName.RightToLeft = RightToLeft.No;
			txtTGIDGroupName.Size = new Size(169, 18);
			txtTGIDGroupName.TabIndex = 34;
			// 
			// chkTGIDGroupLockout
			// 
			chkTGIDGroupLockout.BackColor = SystemColors.Control;
			chkTGIDGroupLockout.Cursor = Cursors.Default;
			chkTGIDGroupLockout.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkTGIDGroupLockout.ForeColor = Color.FromArgb(192, 0, 0);
			chkTGIDGroupLockout.Location = new Point(345, 38);
			chkTGIDGroupLockout.Name = "chkTGIDGroupLockout";
			chkTGIDGroupLockout.RightToLeft = RightToLeft.No;
			chkTGIDGroupLockout.Size = new Size(105, 21);
			chkTGIDGroupLockout.TabIndex = 40;
			chkTGIDGroupLockout.Text = "Locked Out";
			chkTGIDGroupLockout.UseVisualStyleBackColor = true;
			// 
			// _Label28_26
			// 
			_Label28_26.AutoSize = true;
			_Label28_26.BackColor = SystemColors.Control;
			_Label28_26.Cursor = Cursors.Default;
			_Label28_26.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_26.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_26, 26);
			_Label28_26.Location = new Point(13, 23);
			_Label28_26.Name = "_Label28_26";
			_Label28_26.RightToLeft = RightToLeft.No;
			_Label28_26.Size = new Size(245, 14);
			_Label28_26.TabIndex = 97;
			_Label28_26.Text = "Name                                                      Quick Key";
			// 
			// cmdEZGrabTGID
			// 
			cmdEZGrabTGID.BackColor = SystemColors.Control;
			cmdEZGrabTGID.Cursor = Cursors.Default;
			cmdEZGrabTGID.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			cmdEZGrabTGID.ForeColor = SystemColors.ControlText;
			cmdEZGrabTGID.Location = new Point(361, 81);
			cmdEZGrabTGID.Name = "cmdEZGrabTGID";
			cmdEZGrabTGID.RightToLeft = RightToLeft.No;
			cmdEZGrabTGID.Size = new Size(97, 25);
			cmdEZGrabTGID.TabIndex = 49;
			cmdEZGrabTGID.Text = "E&Z-Grab!";
			cmdEZGrabTGID.UseVisualStyleBackColor = true;
			// 
			// frmGroupConv
			// 
			frmGroupConv.BackColor = SystemColors.Control;
			frmGroupConv.Controls.Add(GroupBox4);
			frmGroupConv.Controls.Add(_cmdFreeGQK_0);
			frmGroupConv.Controls.Add(chkSimpleView);
			frmGroupConv.Controls.Add(_cmdJustCnvGrp_2);
			frmGroupConv.Controls.Add(grdConvChan);
			frmGroupConv.Controls.Add(_cmdJustCnvGrp_1);
			frmGroupConv.Controls.Add(cmdDeleteConvChan);
			frmGroupConv.Controls.Add(_cmdJustCnvGrp_0);
			frmGroupConv.Controls.Add(cmdNewConvChannel);
			frmGroupConv.Controls.Add(cmbConvGroupQuickKey);
			frmGroupConv.Controls.Add(cmdConvChanMoveUp);
			frmGroupConv.Controls.Add(txtConvGroupName);
			frmGroupConv.Controls.Add(chkConvGroupLockout);
			frmGroupConv.Controls.Add(cmdConvChannelMoveDown);
			frmGroupConv.Controls.Add(_Label28_37);
			frmGroupConv.Controls.Add(cmdConvGrab);
			frmGroupConv.Controls.Add(_cmdJust_0);
			frmGroupConv.Controls.Add(_cmdJust_1);
			frmGroupConv.Controls.Add(_cmdJust_2);
			frmGroupConv.Controls.Add(cmdCnvPicPick);
			frmGroupConv.Controls.Add(chkCnvPic);
			frmGroupConv.Controls.Add(_Label28_41);
			frmGroupConv.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			frmGroupConv.ForeColor = SystemColors.ControlText;
			frmGroupConv.Location = new Point(167, 307);
			frmGroupConv.Name = "frmGroupConv";
			frmGroupConv.RightToLeft = RightToLeft.No;
			frmGroupConv.Size = new Size(366, 184);
			frmGroupConv.TabIndex = 38;
			frmGroupConv.TabStop = false;
			frmGroupConv.Text = "Edit Conventional Group";
			frmGroupConv.Visible = false;
			// 
			// GroupBox4
			// 
			GroupBox4.BackColor = SystemColors.Control;
			GroupBox4.Controls.Add(cmdCnvGrpGPSEdit);
			GroupBox4.Controls.Add(chkCnvGrpGPS);
			GroupBox4.Controls.Add(Label10);
			GroupBox4.Controls.Add(Label11);
			GroupBox4.Controls.Add(Label12);
			GroupBox4.Controls.Add(lblCnvGrpLong);
			GroupBox4.Controls.Add(lblCnvGrpLat);
			GroupBox4.Controls.Add(lblCnvGrpRange);
			GroupBox4.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			GroupBox4.ForeColor = SystemColors.ControlText;
			GroupBox4.Location = new Point(471, 13);
			GroupBox4.Name = "GroupBox4";
			GroupBox4.RightToLeft = RightToLeft.No;
			GroupBox4.Size = new Size(189, 100);
			GroupBox4.TabIndex = 269;
			GroupBox4.TabStop = false;
			GroupBox4.Text = "GPS (XT Scanners Only)";
			// 
			// cmdCnvGrpGPSEdit
			// 
			cmdCnvGrpGPSEdit.BackColor = SystemColors.Control;
			cmdCnvGrpGPSEdit.Cursor = Cursors.Default;
			cmdCnvGrpGPSEdit.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCnvGrpGPSEdit.ForeColor = SystemColors.ControlText;
			cmdCnvGrpGPSEdit.Location = new Point(119, 76);
			cmdCnvGrpGPSEdit.Name = "cmdCnvGrpGPSEdit";
			cmdCnvGrpGPSEdit.RightToLeft = RightToLeft.No;
			cmdCnvGrpGPSEdit.Size = new Size(68, 22);
			cmdCnvGrpGPSEdit.TabIndex = 18;
			cmdCnvGrpGPSEdit.Text = "Edit...";
			cmdCnvGrpGPSEdit.UseVisualStyleBackColor = true;
			// 
			// chkCnvGrpGPS
			// 
			chkCnvGrpGPS.BackColor = SystemColors.Control;
			chkCnvGrpGPS.Cursor = Cursors.Default;
			chkCnvGrpGPS.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkCnvGrpGPS.ForeColor = SystemColors.ControlText;
			chkCnvGrpGPS.Location = new Point(12, 12);
			chkCnvGrpGPS.Name = "chkCnvGrpGPS";
			chkCnvGrpGPS.RightToLeft = RightToLeft.No;
			chkCnvGrpGPS.Size = new Size(74, 17);
			chkCnvGrpGPS.TabIndex = 17;
			chkCnvGrpGPS.Text = "E&nabled";
			chkCnvGrpGPS.UseVisualStyleBackColor = true;
			// 
			// Label10
			// 
			Label10.AutoSize = true;
			Label10.BackColor = SystemColors.Control;
			Label10.Cursor = Cursors.Default;
			Label10.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label10.ForeColor = SystemColors.ControlText;
			Label10.Location = new Point(21, 63);
			Label10.Name = "Label10";
			Label10.RightToLeft = RightToLeft.No;
			Label10.Size = new Size(41, 14);
			Label10.TabIndex = 91;
			Label10.Text = "Range:";
			// 
			// Label11
			// 
			Label11.AutoSize = true;
			Label11.BackColor = SystemColors.Control;
			Label11.Cursor = Cursors.Default;
			Label11.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label11.ForeColor = SystemColors.ControlText;
			Label11.Location = new Point(15, 31);
			Label11.Name = "Label11";
			Label11.RightToLeft = RightToLeft.No;
			Label11.Size = new Size(45, 14);
			Label11.TabIndex = 89;
			Label11.Text = "Latitude";
			Label11.TextAlign = ContentAlignment.TopCenter;
			// 
			// Label12
			// 
			Label12.AutoSize = true;
			Label12.BackColor = SystemColors.Control;
			Label12.Cursor = Cursors.Default;
			Label12.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Label12.ForeColor = SystemColors.ControlText;
			Label12.Location = new Point(3, 47);
			Label12.Name = "Label12";
			Label12.RightToLeft = RightToLeft.No;
			Label12.Size = new Size(60, 14);
			Label12.TabIndex = 88;
			Label12.Text = "Longtitude:";
			Label12.TextAlign = ContentAlignment.TopCenter;
			// 
			// lblCnvGrpLong
			// 
			lblCnvGrpLong.AutoSize = true;
			lblCnvGrpLong.BackColor = SystemColors.Control;
			lblCnvGrpLong.Cursor = Cursors.Default;
			lblCnvGrpLong.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblCnvGrpLong.ForeColor = SystemColors.ControlText;
			lblCnvGrpLong.Location = new Point(59, 47);
			lblCnvGrpLong.Name = "lblCnvGrpLong";
			lblCnvGrpLong.RightToLeft = RightToLeft.No;
			lblCnvGrpLong.Size = new Size(52, 14);
			lblCnvGrpLong.TabIndex = 62;
			lblCnvGrpLong.Text = "0.000000";
			// 
			// lblCnvGrpLat
			// 
			lblCnvGrpLat.AutoSize = true;
			lblCnvGrpLat.BackColor = SystemColors.Control;
			lblCnvGrpLat.Cursor = Cursors.Default;
			lblCnvGrpLat.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblCnvGrpLat.ForeColor = SystemColors.ControlText;
			lblCnvGrpLat.Location = new Point(59, 31);
			lblCnvGrpLat.Name = "lblCnvGrpLat";
			lblCnvGrpLat.RightToLeft = RightToLeft.No;
			lblCnvGrpLat.Size = new Size(52, 14);
			lblCnvGrpLat.TabIndex = 61;
			lblCnvGrpLat.Text = "0.000000";
			// 
			// lblCnvGrpRange
			// 
			lblCnvGrpRange.AutoSize = true;
			lblCnvGrpRange.BackColor = SystemColors.Control;
			lblCnvGrpRange.Cursor = Cursors.Default;
			lblCnvGrpRange.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lblCnvGrpRange.ForeColor = SystemColors.ControlText;
			lblCnvGrpRange.Location = new Point(59, 63);
			lblCnvGrpRange.Name = "lblCnvGrpRange";
			lblCnvGrpRange.RightToLeft = RightToLeft.No;
			lblCnvGrpRange.Size = new Size(40, 14);
			lblCnvGrpRange.TabIndex = 60;
			lblCnvGrpRange.Text = "0 Miles";
			// 
			// _cmdFreeGQK_0
			// 
			_cmdFreeGQK_0.BackColor = SystemColors.Control;
			_cmdFreeGQK_0.Cursor = Cursors.Default;
			_cmdFreeGQK_0.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_cmdFreeGQK_0.ForeColor = SystemColors.ControlText;
			cmdFreeGQK.SetIndex(_cmdFreeGQK_0, 0);
			_cmdFreeGQK_0.Location = new Point(270, 36);
			_cmdFreeGQK_0.Name = "_cmdFreeGQK_0";
			_cmdFreeGQK_0.RightToLeft = RightToLeft.No;
			_cmdFreeGQK_0.Size = new Size(61, 21);
			_cmdFreeGQK_0.TabIndex = 229;
			_cmdFreeGQK_0.Text = "Fi&nd Free";
			_cmdFreeGQK_0.UseVisualStyleBackColor = true;
			// 
			// grdConvChan
			// 
			grdConvChan.AccessibleDescription = "This grid contains every conventional channel programmed into this group";
			grdConvChan.AccessibleName = "Conventional Channels";
			grdConvChan.AllowUserToAddRows = false;
			grdConvChan.AllowUserToDeleteRows = false;
			grdConvChan.AllowUserToResizeRows = false;
			DataGridViewCellStyle4.BackColor = Color.FromArgb(224, 224, 224);
			grdConvChan.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle4;
			grdConvChan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			grdConvChan.BackgroundColor = SystemColors.MenuBar;
			grdConvChan.BorderStyle = BorderStyle.Fixed3D;
			grdConvChan.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdConvChan.Columns.AddRange(new DataGridViewColumn[] { grdConvChan_Display, grdConvChan_Freq, grdConvChan_LO, grdConvChan_Tone, grdConvChan_ToneLO, grdConvChan_Att, grdConvChan_Pri, grdConvChan_Step, grdCOnvChan_MOD, grdConvChan_NAC, grdConvChan_AudioType, grdConvChan_AltTone, grdConvChan_AltLevel, grdConvChan_AltColor, grdConvChan_AltPattern, grdConvChan_VolOffset, grdConvChan_NumTag, grdConvChan_RecOut, grdConvChan_Comment });
			grdConvChan.Cursor = Cursors.Default;
			grdConvChan.ImeMode = ImeMode.Off;
			grdConvChan.Location = new Point(9, 126);
			grdConvChan.Name = "grdConvChan";
			grdConvChan.RowHeadersVisible = false;
			grdConvChan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grdConvChan.ShowCellToolTips = false;
			grdConvChan.ShowEditingIcon = false;
			grdConvChan.Size = new Size(351, 45);
			grdConvChan.TabIndex = 267;
			// 
			// grdConvChan_Display
			// 
			grdConvChan_Display.HeaderText = "Display";
			grdConvChan_Display.MaxInputLength = 16;
			grdConvChan_Display.Name = "grdConvChan_Display";
			grdConvChan_Display.SortMode = DataGridViewColumnSortMode.Programmatic;
			grdConvChan_Display.Width = 140;
			// 
			// grdConvChan_Freq
			// 
			grdConvChan_Freq.HeaderText = "Frequency";
			grdConvChan_Freq.MaxInputLength = 15;
			grdConvChan_Freq.Name = "grdConvChan_Freq";
			grdConvChan_Freq.SortMode = DataGridViewColumnSortMode.NotSortable;
			grdConvChan_Freq.Width = 80;
			// 
			// grdConvChan_LO
			// 
			grdConvChan_LO.HeaderText = "L/O";
			grdConvChan_LO.Name = "grdConvChan_LO";
			grdConvChan_LO.Width = 40;
			// 
			// grdConvChan_Tone
			// 
			grdConvChan_Tone.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdConvChan_Tone.FlatStyle = FlatStyle.System;
			grdConvChan_Tone.HeaderText = "Tone";
			grdConvChan_Tone.Name = "grdConvChan_Tone";
			grdConvChan_Tone.Resizable = DataGridViewTriState.True;
			grdConvChan_Tone.Width = 70;
			// 
			// grdConvChan_ToneLO
			// 
			grdConvChan_ToneLO.HeaderText = "Tone LO";
			grdConvChan_ToneLO.Name = "grdConvChan_ToneLO";
			grdConvChan_ToneLO.Width = 60;
			// 
			// grdConvChan_Att
			// 
			grdConvChan_Att.HeaderText = "Att";
			grdConvChan_Att.Name = "grdConvChan_Att";
			grdConvChan_Att.Width = 40;
			// 
			// grdConvChan_Pri
			// 
			grdConvChan_Pri.HeaderText = "Pri";
			grdConvChan_Pri.Name = "grdConvChan_Pri";
			grdConvChan_Pri.Width = 40;
			// 
			// grdConvChan_Step
			// 
			grdConvChan_Step.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdConvChan_Step.FlatStyle = FlatStyle.System;
			grdConvChan_Step.HeaderText = "Step";
			grdConvChan_Step.Name = "grdConvChan_Step";
			grdConvChan_Step.Width = 60;
			// 
			// grdCOnvChan_MOD
			// 
			grdCOnvChan_MOD.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdCOnvChan_MOD.FlatStyle = FlatStyle.System;
			grdCOnvChan_MOD.HeaderText = "Mod";
			grdCOnvChan_MOD.Name = "grdCOnvChan_MOD";
			grdCOnvChan_MOD.Width = 55;
			// 
			// grdConvChan_NAC
			// 
			grdConvChan_NAC.HeaderText = "NAC";
			grdConvChan_NAC.MaxInputLength = 4;
			grdConvChan_NAC.Name = "grdConvChan_NAC";
			grdConvChan_NAC.SortMode = DataGridViewColumnSortMode.NotSortable;
			grdConvChan_NAC.Width = 60;
			// 
			// grdConvChan_AudioType
			// 
			grdConvChan_AudioType.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdConvChan_AudioType.FlatStyle = FlatStyle.System;
			grdConvChan_AudioType.HeaderText = "AudioType";
			grdConvChan_AudioType.Name = "grdConvChan_AudioType";
			grdConvChan_AudioType.Width = 75;
			// 
			// grdConvChan_AltTone
			// 
			DataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleCenter;
			grdConvChan_AltTone.DefaultCellStyle = DataGridViewCellStyle5;
			grdConvChan_AltTone.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdConvChan_AltTone.FlatStyle = FlatStyle.System;
			grdConvChan_AltTone.HeaderText = "Alt Tone";
			grdConvChan_AltTone.Name = "grdConvChan_AltTone";
			grdConvChan_AltTone.Width = 60;
			// 
			// grdConvChan_AltLevel
			// 
			grdConvChan_AltLevel.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdConvChan_AltLevel.FlatStyle = FlatStyle.System;
			grdConvChan_AltLevel.HeaderText = "Alt Level";
			grdConvChan_AltLevel.Name = "grdConvChan_AltLevel";
			grdConvChan_AltLevel.ToolTipText = "Alert tone volume level. 0 = Auto";
			grdConvChan_AltLevel.Width = 60;
			// 
			// grdConvChan_AltColor
			// 
			grdConvChan_AltColor.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdConvChan_AltColor.FlatStyle = FlatStyle.System;
			grdConvChan_AltColor.HeaderText = "Alt Color";
			grdConvChan_AltColor.Name = "grdConvChan_AltColor";
			grdConvChan_AltColor.Width = 60;
			// 
			// grdConvChan_AltPattern
			// 
			grdConvChan_AltPattern.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdConvChan_AltPattern.FlatStyle = FlatStyle.System;
			grdConvChan_AltPattern.HeaderText = "Alt Pat";
			grdConvChan_AltPattern.Name = "grdConvChan_AltPattern";
			grdConvChan_AltPattern.Width = 60;
			// 
			// grdConvChan_VolOffset
			// 
			grdConvChan_VolOffset.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
			grdConvChan_VolOffset.FlatStyle = FlatStyle.System;
			grdConvChan_VolOffset.HeaderText = "Vol Adj";
			grdConvChan_VolOffset.Name = "grdConvChan_VolOffset";
			grdConvChan_VolOffset.Width = 60;
			// 
			// grdConvChan_NumTag
			// 
			grdConvChan_NumTag.HeaderText = "Num Tag";
			grdConvChan_NumTag.MaxInputLength = 4;
			grdConvChan_NumTag.Name = "grdConvChan_NumTag";
			grdConvChan_NumTag.SortMode = DataGridViewColumnSortMode.NotSortable;
			grdConvChan_NumTag.Width = 65;
			// 
			// grdConvChan_RecOut
			// 
			grdConvChan_RecOut.HeaderText = "Rec Out";
			grdConvChan_RecOut.Name = "grdConvChan_RecOut";
			grdConvChan_RecOut.Width = 60;
			// 
			// grdConvChan_Comment
			// 
			grdConvChan_Comment.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			grdConvChan_Comment.HeaderText = "Comment";
			grdConvChan_Comment.MaxInputLength = 255;
			grdConvChan_Comment.MinimumWidth = 100;
			grdConvChan_Comment.Name = "grdConvChan_Comment";
			grdConvChan_Comment.SortMode = DataGridViewColumnSortMode.NotSortable;
			// 
			// txtConvGroupName
			// 
			txtConvGroupName.AcceptsReturn = true;
			txtConvGroupName.BackColor = SystemColors.Window;
			txtConvGroupName.Cursor = Cursors.IBeam;
			txtConvGroupName.Font = new Font("Lucida Console", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			txtConvGroupName.ForeColor = SystemColors.WindowText;
			txtConvGroupName.Location = new Point(11, 35);
			txtConvGroupName.MaxLength = 16;
			txtConvGroupName.Name = "txtConvGroupName";
			txtConvGroupName.RightToLeft = RightToLeft.No;
			txtConvGroupName.Size = new Size(169, 18);
			txtConvGroupName.TabIndex = 225;
			// 
			// chkConvGroupLockout
			// 
			chkConvGroupLockout.BackColor = SystemColors.Control;
			chkConvGroupLockout.Cursor = Cursors.Default;
			chkConvGroupLockout.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			chkConvGroupLockout.ForeColor = Color.FromArgb(192, 0, 0);
			chkConvGroupLockout.Location = new Point(347, 35);
			chkConvGroupLockout.Name = "chkConvGroupLockout";
			chkConvGroupLockout.RightToLeft = RightToLeft.No;
			chkConvGroupLockout.Size = new Size(89, 21);
			chkConvGroupLockout.TabIndex = 231;
			chkConvGroupLockout.Text = "Locked Out";
			chkConvGroupLockout.UseVisualStyleBackColor = true;
			// 
			// _Label28_37
			// 
			_Label28_37.AutoSize = true;
			_Label28_37.BackColor = SystemColors.Control;
			_Label28_37.Cursor = Cursors.Default;
			_Label28_37.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_37.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_37, 37);
			_Label28_37.Location = new Point(11, 21);
			_Label28_37.Name = "_Label28_37";
			_Label28_37.RightToLeft = RightToLeft.No;
			_Label28_37.Size = new Size(245, 14);
			_Label28_37.TabIndex = 114;
			_Label28_37.Text = "Name                                                      Quick Key";
			// 
			// cmdConvGrab
			// 
			cmdConvGrab.BackColor = SystemColors.Control;
			cmdConvGrab.Cursor = Cursors.Default;
			cmdConvGrab.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
			cmdConvGrab.ForeColor = SystemColors.ControlText;
			cmdConvGrab.Location = new Point(360, 89);
			cmdConvGrab.Name = "cmdConvGrab";
			cmdConvGrab.RightToLeft = RightToLeft.No;
			cmdConvGrab.Size = new Size(97, 25);
			cmdConvGrab.TabIndex = 240;
			cmdConvGrab.Text = "E&Z-Grab!";
			cmdConvGrab.UseVisualStyleBackColor = true;
			// 
			// cmdCnvPicPick
			// 
			cmdCnvPicPick.BackColor = SystemColors.Control;
			cmdCnvPicPick.Cursor = Cursors.Default;
			cmdCnvPicPick.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCnvPicPick.ForeColor = SystemColors.ControlText;
			cmdCnvPicPick.Location = new Point(565, 471);
			cmdCnvPicPick.Name = "cmdCnvPicPick";
			cmdCnvPicPick.RightToLeft = RightToLeft.No;
			cmdCnvPicPick.Size = new Size(19, 17);
			cmdCnvPicPick.TabIndex = 230;
			cmdCnvPicPick.Text = "...";
			cmdCnvPicPick.UseVisualStyleBackColor = true;
			cmdCnvPicPick.Visible = false;
			// 
			// _Label28_41
			// 
			_Label28_41.BackColor = SystemColors.Control;
			_Label28_41.Cursor = Cursors.Default;
			_Label28_41.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			_Label28_41.ForeColor = SystemColors.ControlText;
			Label28.SetIndex(_Label28_41, 41);
			_Label28_41.Location = new Point(496, 489);
			_Label28_41.Name = "_Label28_41";
			_Label28_41.RightToLeft = RightToLeft.No;
			_Label28_41.Size = new Size(92, 40);
			_Label28_41.TabIndex = 249;
			_Label28_41.Text = "(Filename)";
			_Label28_41.Visible = false;
			// 
			// StatusBar
			// 
			StatusBar.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			StatusBar.Items.AddRange(new ToolStripItem[] { _StatusBar_Panel1, _StatusBar_Panel2 });
			StatusBar.Location = new Point(0, 721);
			StatusBar.Name = "StatusBar";
			StatusBar.Size = new Size(837, 25);
			StatusBar.TabIndex = 42;
			// 
			// _StatusBar_Panel1
			// 
			_StatusBar_Panel1.AutoSize = false;
			_StatusBar_Panel1.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;

			_StatusBar_Panel1.BorderStyle = Border3DStyle.SunkenOuter;
			_StatusBar_Panel1.Margin = new Padding(0);
			_StatusBar_Panel1.Name = "_StatusBar_Panel1";
			_StatusBar_Panel1.Size = new Size(516, 25);
			_StatusBar_Panel1.Spring = true;
			_StatusBar_Panel1.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// _StatusBar_Panel2
			// 
			_StatusBar_Panel2.AutoSize = false;
			_StatusBar_Panel2.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;

			_StatusBar_Panel2.BorderStyle = Border3DStyle.SunkenOuter;
			_StatusBar_Panel2.Margin = new Padding(0);
			_StatusBar_Panel2.Name = "_StatusBar_Panel2";
			_StatusBar_Panel2.Size = new Size(306, 25);
			_StatusBar_Panel2.TextAlign = ContentAlignment.MiddleLeft;
			// 
			// treeSystems
			// 
			treeSystems.AllowDrop = true;
			treeSystems.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			treeSystems.Font = new Font("Arial", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			treeSystems.HideSelection = false;
			treeSystems.ImeMode = ImeMode.On;
			treeSystems.Indent = 21;
			treeSystems.Location = new Point(0, -2);
			treeSystems.Name = "treeSystems";
			treeSystems.Size = new Size(164, 664);
			treeSystems.TabIndex = 0;
			// 
			// mnuPopUpCon
			// 
			mnuPopUpCon.Items.AddRange(new ToolStripItem[] { mnuPopUpCon_ObjName, mnuPopUpCon_Sep1, mnuPopUpCon_NewSys, mnuPopUpCon_NewSite, mnuPopUpCon_NewGroup, mnuPopUpCon_Sep2, mnuPopUpCon_Cut, mnuPopUpCon_Copy, mnuPopUpCon_Paste, mnuPopUpCon_Delete });
			mnuPopUpCon.Name = "mnuPopUpCon";
			mnuPopUpCon.Size = new Size(140, 192);
			// 
			// mnuPopUpCon_ObjName
			// 
			mnuPopUpCon_ObjName.Name = "mnuPopUpCon_ObjName";
			mnuPopUpCon_ObjName.Size = new Size(139, 22);
			mnuPopUpCon_ObjName.Text = "ObjName";
			// 
			// mnuPopUpCon_Sep1
			// 
			mnuPopUpCon_Sep1.Name = "mnuPopUpCon_Sep1";
			mnuPopUpCon_Sep1.Size = new Size(136, 6);
			// 
			// mnuPopUpCon_NewSys
			// 
			mnuPopUpCon_NewSys.Name = "mnuPopUpCon_NewSys";
			mnuPopUpCon_NewSys.Size = new Size(139, 22);
			mnuPopUpCon_NewSys.Text = "New System";
			// 
			// mnuPopUpCon_NewSite
			// 
			mnuPopUpCon_NewSite.Name = "mnuPopUpCon_NewSite";
			mnuPopUpCon_NewSite.Size = new Size(139, 22);
			mnuPopUpCon_NewSite.Text = "New Site";
			// 
			// mnuPopUpCon_NewGroup
			// 
			mnuPopUpCon_NewGroup.Name = "mnuPopUpCon_NewGroup";
			mnuPopUpCon_NewGroup.Size = new Size(139, 22);
			mnuPopUpCon_NewGroup.Text = "New Group";
			// 
			// mnuPopUpCon_Sep2
			// 
			mnuPopUpCon_Sep2.Name = "mnuPopUpCon_Sep2";
			mnuPopUpCon_Sep2.Size = new Size(136, 6);
			// 
			// mnuPopUpCon_Cut
			// 
			mnuPopUpCon_Cut.Name = "mnuPopUpCon_Cut";
			mnuPopUpCon_Cut.Size = new Size(139, 22);
			mnuPopUpCon_Cut.Text = "Cut";
			// 
			// mnuPopUpCon_Copy
			// 
			mnuPopUpCon_Copy.Name = "mnuPopUpCon_Copy";
			mnuPopUpCon_Copy.Size = new Size(139, 22);
			mnuPopUpCon_Copy.Text = "Copy";
			// 
			// mnuPopUpCon_Paste
			// 
			mnuPopUpCon_Paste.Name = "mnuPopUpCon_Paste";
			mnuPopUpCon_Paste.Size = new Size(139, 22);
			mnuPopUpCon_Paste.Text = "Paste";
			// 
			// mnuPopUpCon_Delete
			// 
			mnuPopUpCon_Delete.Name = "mnuPopUpCon_Delete";
			mnuPopUpCon_Delete.Size = new Size(139, 22);
			mnuPopUpCon_Delete.Text = "Delete...";
			// 
			// imgNull
			// 
			imgNull.Cursor = Cursors.Default;
			imgNull.Location = new Point(240, 514);
			imgNull.Name = "imgNull";
			imgNull.Size = new Size(28, 22);
			imgNull.TabIndex = 219;
			imgNull.TabStop = false;
			imgNull.Visible = false;
			// 
			// imgLock
			// 
			imgLock.Cursor = Cursors.Default;
			imgLock.Image = (Image)resources.GetObject("imgLock.Image");
			imgLock.Location = new Point(244, 478);
			imgLock.Name = "imgLock";
			imgLock.Size = new Size(17, 19);
			imgLock.TabIndex = 220;
			imgLock.TabStop = false;
			imgLock.Visible = false;
			// 
			// chkQGLCnv
			// 
			// 
			// chkQGLTrn
			// 
			// 
			// cmbAPCO
			// 
			// 
			// cmdFreeGQK
			// 
			// 
			// cmdJust
			// 
			// 
			// cmdJustCnvGrp
			// 
			// 
			// cmdJustCnvSys
			// 
			// 
			// cmdJustTGID
			// 
			// 
			// cmdJustTGIDChan
			// 
			// 
			// cmdJustTrnSite
			// 
			// 
			// cmdJustTrnSys
			// 
			// 
			// cmdToolBar
			// 
			// 
			// mnuFavArray
			// 
			// 
			// _mnuFavArray_0
			// 
			mnuFavArray.SetIndex(_mnuFavArray_0, 0);
			_mnuFavArray_0.Name = "_mnuFavArray_0";
			_mnuFavArray_0.Size = new Size(206, 22);
			_mnuFavArray_0.Text = "(Blank)";
			_mnuFavArray_0.Visible = false;
			// 
			// mnuLastFile
			// 
			// 
			// _mnuLastFile_0
			// 
			mnuLastFile.SetIndex(_mnuLastFile_0, 0);
			_mnuLastFile_0.Name = "_mnuLastFile_0";
			_mnuLastFile_0.Size = new Size(155, 22);
			_mnuLastFile_0.Text = "&1";
			_mnuLastFile_0.Visible = false;
			// 
			// _mnuLastFile_1
			// 
			mnuLastFile.SetIndex(_mnuLastFile_1, 1);
			_mnuLastFile_1.Name = "_mnuLastFile_1";
			_mnuLastFile_1.Size = new Size(155, 22);
			_mnuLastFile_1.Text = "&2";
			_mnuLastFile_1.Visible = false;
			// 
			// _mnuLastFile_2
			// 
			mnuLastFile.SetIndex(_mnuLastFile_2, 2);
			_mnuLastFile_2.Name = "_mnuLastFile_2";
			_mnuLastFile_2.Size = new Size(155, 22);
			_mnuLastFile_2.Text = "&3";
			_mnuLastFile_2.Visible = false;
			// 
			// _mnuLastFile_3
			// 
			mnuLastFile.SetIndex(_mnuLastFile_3, 3);
			_mnuLastFile_3.Name = "_mnuLastFile_3";
			_mnuLastFile_3.Size = new Size(155, 22);
			_mnuLastFile_3.Text = "&4";
			_mnuLastFile_3.Visible = false;
			// 
			// mnuPopSel
			// 
			// 
			// optConvTapeOut
			// 
			// 
			// optTrnRecord
			// 
			// 
			// MainMenu1
			// 
			MainMenu1.Items.AddRange(new ToolStripItem[] { mnuFile, mnuProgramming, ActionToolStripMenuItem, mnuScanner, mnuTools, mnuTree, mnuFav, mnHelp });
			MainMenu1.Location = new Point(0, 0);
			MainMenu1.Name = "MainMenu1";
			MainMenu1.Size = new Size(837, 24);
			MainMenu1.TabIndex = 221;
			// 
			// mnuFile
			// 
			mnuFile.DropDownItems.AddRange(new ToolStripItem[] { mnuFileNew, mnuFileOpen, mnuFileSave, mnuFileSaveAs, mnuImport, mnuExport, mnuShowStat, Sep11, mnuFilePrint, Sep12, _mnuLastFile_0, _mnuLastFile_1, _mnuLastFile_2, _mnuLastFile_3, mnuSep2, mnuExitSaveChanges });
			mnuFile.Name = "mnuFile";
			mnuFile.Size = new Size(37, 20);
			mnuFile.Text = "&File";
			// 
			// mnuFileNew
			// 
			mnuFileNew.Image = (Image)resources.GetObject("mnuFileNew.Image");
			mnuFileNew.Name = "mnuFileNew";
			mnuFileNew.ShortcutKeys = Keys.Control | Keys.N;
			mnuFileNew.Size = new Size(155, 22);
			mnuFileNew.Text = "New...";
			// 
			// mnuFileOpen
			// 
			mnuFileOpen.Image = (Image)resources.GetObject("mnuFileOpen.Image");
			mnuFileOpen.ImageAlign = ContentAlignment.TopLeft;
			mnuFileOpen.Name = "mnuFileOpen";
			mnuFileOpen.ShortcutKeys = Keys.Control | Keys.O;
			mnuFileOpen.Size = new Size(155, 22);
			mnuFileOpen.Text = "Ope&n...";
			// 
			// mnuFileSave
			// 
			mnuFileSave.Image = (Image)resources.GetObject("mnuFileSave.Image");
			mnuFileSave.Name = "mnuFileSave";
			mnuFileSave.ShortcutKeys = Keys.Control | Keys.S;
			mnuFileSave.Size = new Size(155, 22);
			mnuFileSave.Text = "Sa&ve";
			// 
			// mnuFileSaveAs
			// 
			mnuFileSaveAs.Image = (Image)resources.GetObject("mnuFileSaveAs.Image");
			mnuFileSaveAs.Name = "mnuFileSaveAs";
			mnuFileSaveAs.Size = new Size(155, 22);
			mnuFileSaveAs.Text = "Save &As...";
			// 
			// mnuImport
			// 
			mnuImport.DropDownItems.AddRange(new ToolStripItem[] { mnuImportFreeSCAN, mnuImportMEM, mnuImportUASD, mnuImportRadRefConv, mnuImportRadRefTrunk });
			mnuImport.Name = "mnuImport";
			mnuImport.Size = new Size(155, 22);
			mnuImport.Text = "&Import...";
			// 
			// mnuImportFreeSCAN
			// 
			mnuImportFreeSCAN.Name = "mnuImportFreeSCAN";
			mnuImportFreeSCAN.Size = new Size(239, 22);
			mnuImportFreeSCAN.Text = "From Fr&eeSCAN...";
			// 
			// mnuImportMEM
			// 
			mnuImportMEM.Image = (Image)resources.GetObject("mnuImportMEM.Image");
			mnuImportMEM.Name = "mnuImportMEM";
			mnuImportMEM.Size = new Size(239, 22);
			mnuImportMEM.Text = "From .&MEM /.m96...";
			// 
			// mnuImportUASD
			// 
			mnuImportUASD.Image = (Image)resources.GetObject("mnuImportUASD.Image");
			mnuImportUASD.Name = "mnuImportUASD";
			mnuImportUASD.Size = new Size(239, 22);
			mnuImportUASD.Text = "From UAS&D...";
			// 
			// mnuImportRadRefConv
			// 
			mnuImportRadRefConv.Image = (Image)resources.GetObject("mnuImportRadRefConv.Image");
			mnuImportRadRefConv.Name = "mnuImportRadRefConv";
			mnuImportRadRefConv.Size = new Size(239, 22);
			mnuImportRadRefConv.Text = "RadioReference &Conventional...";
			// 
			// mnuImportRadRefTrunk
			// 
			mnuImportRadRefTrunk.Image = (Image)resources.GetObject("mnuImportRadRefTrunk.Image");
			mnuImportRadRefTrunk.Name = "mnuImportRadRefTrunk";
			mnuImportRadRefTrunk.Size = new Size(239, 22);
			mnuImportRadRefTrunk.Text = "RadioReference &Trunked...";
			// 
			// mnuExport
			// 
			mnuExport.DropDownItems.AddRange(new ToolStripItem[] { mnuExportSngSys, mnuExportAllSys });
			mnuExport.Name = "mnuExport";
			mnuExport.Size = new Size(155, 22);
			mnuExport.Text = "E&xport CSV";
			// 
			// mnuExportSngSys
			// 
			mnuExportSngSys.Name = "mnuExportSngSys";
			mnuExportSngSys.Size = new Size(146, 22);
			mnuExportSngSys.Text = "This System...";
			// 
			// mnuExportAllSys
			// 
			mnuExportAllSys.Name = "mnuExportAllSys";
			mnuExportAllSys.Size = new Size(146, 22);
			mnuExportAllSys.Text = "A&ll Systems...";
			// 
			// mnuShowStat
			// 
			mnuShowStat.Name = "mnuShowStat";
			mnuShowStat.Size = new Size(155, 22);
			mnuShowStat.Text = "Statistics....";
			// 
			// Sep11
			// 
			Sep11.Name = "Sep11";
			Sep11.Size = new Size(152, 6);
			// 
			// mnuFilePrint
			// 
			mnuFilePrint.Image = (Image)resources.GetObject("mnuFilePrint.Image");
			mnuFilePrint.Name = "mnuFilePrint";
			mnuFilePrint.ShortcutKeys = Keys.Control | Keys.P;
			mnuFilePrint.Size = new Size(155, 22);
			mnuFilePrint.Text = "Print...";
			// 
			// Sep12
			// 
			Sep12.Name = "Sep12";
			Sep12.Size = new Size(152, 6);
			// 
			// mnuSep2
			// 
			mnuSep2.Name = "mnuSep2";
			mnuSep2.Size = new Size(152, 6);
			// 
			// mnuExitSaveChanges
			// 
			mnuExitSaveChanges.Name = "mnuExitSaveChanges";
			mnuExitSaveChanges.ShortcutKeys = Keys.Control | Keys.Q;
			mnuExitSaveChanges.Size = new Size(155, 22);
			mnuExitSaveChanges.Text = "&Quit";
			// 
			// mnuProgramming
			// 
			mnuProgramming.DropDownItems.AddRange(new ToolStripItem[] { mnuDeleteSystem, _Sep7_0, mnuCutChannel, mnuPasteChannel, mnuCopyChannel, mnuEditSelectAll, sep3, mnuEditJustChan, mnuSort, mnuSep3, mnuFind, PreferencesToolStripMenuItem });
			mnuProgramming.Name = "mnuProgramming";
			mnuProgramming.Size = new Size(39, 20);
			mnuProgramming.Text = "Ed&it";
			// 
			// mnuDeleteSystem
			// 
			mnuDeleteSystem.Image = (Image)resources.GetObject("mnuDeleteSystem.Image");
			mnuDeleteSystem.Name = "mnuDeleteSystem";
			mnuDeleteSystem.ShortcutKeys = Keys.Shift | Keys.Delete;
			mnuDeleteSystem.Size = new Size(241, 22);
			mnuDeleteSystem.Text = "&Delete";
			// 
			// _Sep7_0
			// 
			_Sep7_0.Name = "_Sep7_0";
			_Sep7_0.Size = new Size(238, 6);
			// 
			// mnuCutChannel
			// 
			mnuCutChannel.Image = (Image)resources.GetObject("mnuCutChannel.Image");
			mnuCutChannel.Name = "mnuCutChannel";
			mnuCutChannel.ShortcutKeys = Keys.Control | Keys.X;
			mnuCutChannel.Size = new Size(241, 22);
			mnuCutChannel.Text = "Cut";
			// 
			// mnuPasteChannel
			// 
			mnuPasteChannel.Image = (Image)resources.GetObject("mnuPasteChannel.Image");
			mnuPasteChannel.Name = "mnuPasteChannel";
			mnuPasteChannel.ShortcutKeys = Keys.Control | Keys.V;
			mnuPasteChannel.Size = new Size(241, 22);
			mnuPasteChannel.Text = "Paste";
			// 
			// mnuCopyChannel
			// 
			mnuCopyChannel.Image = (Image)resources.GetObject("mnuCopyChannel.Image");
			mnuCopyChannel.Name = "mnuCopyChannel";
			mnuCopyChannel.ShortcutKeys = Keys.Control | Keys.C;
			mnuCopyChannel.Size = new Size(241, 22);
			mnuCopyChannel.Text = "Copy";
			// 
			// mnuEditSelectAll
			// 
			mnuEditSelectAll.Name = "mnuEditSelectAll";
			mnuEditSelectAll.ShortcutKeys = Keys.Control | Keys.Shift | Keys.A;
			mnuEditSelectAll.Size = new Size(241, 22);
			mnuEditSelectAll.Text = "Select &All";
			// 
			// sep3
			// 
			sep3.Name = "sep3";
			sep3.Size = new Size(238, 6);
			// 
			// mnuEditJustChan
			// 
			mnuEditJustChan.Image = (Image)resources.GetObject("mnuEditJustChan.Image");
			mnuEditJustChan.Name = "mnuEditJustChan";
			mnuEditJustChan.ShortcutKeys = Keys.Control | Keys.J;
			mnuEditJustChan.Size = new Size(241, 22);
			mnuEditJustChan.Text = "Justify Channel Names...";
			// 
			// mnuSort
			// 
			mnuSort.DropDownItems.AddRange(new ToolStripItem[] { mnuSortByName, mnuSortByFreq });
			mnuSort.Name = "mnuSort";
			mnuSort.Size = new Size(241, 22);
			mnuSort.Text = "Sort";
			// 
			// mnuSortByName
			// 
			mnuSortByName.DropDownItems.AddRange(new ToolStripItem[] { mnuSortByNameAscending, mnuSortByNameDescending });
			mnuSortByName.Name = "mnuSortByName";
			mnuSortByName.Size = new Size(175, 22);
			mnuSortByName.Text = "By Name";
			// 
			// mnuSortByNameAscending
			// 
			mnuSortByNameAscending.Image = (Image)resources.GetObject("mnuSortByNameAscending.Image");
			mnuSortByNameAscending.Name = "mnuSortByNameAscending";
			mnuSortByNameAscending.Size = new Size(136, 22);
			mnuSortByNameAscending.Text = "Ascending";
			// 
			// mnuSortByNameDescending
			// 
			mnuSortByNameDescending.Image = (Image)resources.GetObject("mnuSortByNameDescending.Image");
			mnuSortByNameDescending.Name = "mnuSortByNameDescending";
			mnuSortByNameDescending.Size = new Size(136, 22);
			mnuSortByNameDescending.Text = "Descending";
			// 
			// mnuSortByFreq
			// 
			mnuSortByFreq.DropDownItems.AddRange(new ToolStripItem[] { mnuSortByFreqAscending, mnuSortByFreqDescending });
			mnuSortByFreq.Name = "mnuSortByFreq";
			mnuSortByFreq.Size = new Size(175, 22);
			mnuSortByFreq.Text = "By Frequency/TGID";
			// 
			// mnuSortByFreqAscending
			// 
			mnuSortByFreqAscending.Name = "mnuSortByFreqAscending";
			mnuSortByFreqAscending.Size = new Size(136, 22);
			mnuSortByFreqAscending.Text = "Ascending";
			// 
			// mnuSortByFreqDescending
			// 
			mnuSortByFreqDescending.Name = "mnuSortByFreqDescending";
			mnuSortByFreqDescending.Size = new Size(136, 22);
			mnuSortByFreqDescending.Text = "Descending";
			// 
			// mnuSep3
			// 
			mnuSep3.Name = "mnuSep3";
			mnuSep3.Size = new Size(238, 6);
			// 
			// mnuFind
			// 
			mnuFind.Image = (Image)resources.GetObject("mnuFind.Image");
			mnuFind.Name = "mnuFind";
			mnuFind.ShortcutKeys = Keys.Control | Keys.F;
			mnuFind.Size = new Size(241, 22);
			mnuFind.Text = "F&ind...";
			// 
			// PreferencesToolStripMenuItem
			// 
			PreferencesToolStripMenuItem.Name = "PreferencesToolStripMenuItem";
			PreferencesToolStripMenuItem.Size = new Size(241, 22);
			PreferencesToolStripMenuItem.Text = "Preferences...";
			// 
			// ActionToolStripMenuItem
			// 
			ActionToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { NewSystemToolStripMenuItem, NewSiteToolStripMenuItem, NewGroupToolStripMenuItem, InsertChannelToolStripMenuItem, DeleteChannelToolStripMenuItem });
			ActionToolStripMenuItem.Name = "ActionToolStripMenuItem";
			ActionToolStripMenuItem.Size = new Size(54, 20);
			ActionToolStripMenuItem.Text = "Act&ion";
			ActionToolStripMenuItem.Visible = false;
			// 
			// NewSystemToolStripMenuItem
			// 
			NewSystemToolStripMenuItem.Name = "NewSystemToolStripMenuItem";
			NewSystemToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
			NewSystemToolStripMenuItem.Size = new Size(228, 22);
			NewSystemToolStripMenuItem.Text = "New System";
			// 
			// NewSiteToolStripMenuItem
			// 
			NewSiteToolStripMenuItem.Name = "NewSiteToolStripMenuItem";
			NewSiteToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.T;
			NewSiteToolStripMenuItem.Size = new Size(228, 22);
			NewSiteToolStripMenuItem.Text = "New Site";
			// 
			// NewGroupToolStripMenuItem
			// 
			NewGroupToolStripMenuItem.Name = "NewGroupToolStripMenuItem";
			NewGroupToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.G;
			NewGroupToolStripMenuItem.Size = new Size(228, 22);
			NewGroupToolStripMenuItem.Text = "New Group";
			// 
			// InsertChannelToolStripMenuItem
			// 
			InsertChannelToolStripMenuItem.Name = "InsertChannelToolStripMenuItem";
			InsertChannelToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.I;
			InsertChannelToolStripMenuItem.Size = new Size(228, 22);
			InsertChannelToolStripMenuItem.Text = "Insert Channel";
			// 
			// DeleteChannelToolStripMenuItem
			// 
			DeleteChannelToolStripMenuItem.Name = "DeleteChannelToolStripMenuItem";
			DeleteChannelToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.D;
			DeleteChannelToolStripMenuItem.Size = new Size(228, 22);
			DeleteChannelToolStripMenuItem.Text = "Delete Channel";
			// 
			// mnuScanner
			// 
			mnuScanner.DropDownItems.AddRange(new ToolStripItem[] { mnuToolsUL, mnuToolsDL, mnuToolsControl, mnuToolsSetup, BandplanToolStripMenuItem });
			mnuScanner.Name = "mnuScanner";
			mnuScanner.Size = new Size(61, 20);
			mnuScanner.Text = "Scann&er";
			// 
			// mnuToolsUL
			// 
			mnuToolsUL.Name = "mnuToolsUL";
			mnuToolsUL.ShortcutKeys = Keys.Control | Keys.U;
			mnuToolsUL.Size = new Size(256, 22);
			mnuToolsUL.Text = "U&pload Programming...";
			// 
			// mnuToolsDL
			// 
			mnuToolsDL.Name = "mnuToolsDL";
			mnuToolsDL.ShortcutKeys = Keys.Control | Keys.D;
			mnuToolsDL.Size = new Size(256, 22);
			mnuToolsDL.Text = "&Download Programming...";
			// 
			// mnuToolsControl
			// 
			mnuToolsControl.Name = "mnuToolsControl";
			mnuToolsControl.ShortcutKeys = Keys.Shift | Keys.F1;
			mnuToolsControl.Size = new Size(256, 22);
			mnuToolsControl.Text = "&Control Scanner";
			// 
			// mnuToolsSetup
			// 
			mnuToolsSetup.Image = (Image)resources.GetObject("mnuToolsSetup.Image");
			mnuToolsSetup.Name = "mnuToolsSetup";
			mnuToolsSetup.Size = new Size(256, 22);
			mnuToolsSetup.Text = "Set&up Scanner Options...";
			// 
			// BandplanToolStripMenuItem
			// 
			BandplanToolStripMenuItem.Name = "BandplanToolStripMenuItem";
			BandplanToolStripMenuItem.Size = new Size(256, 22);
			BandplanToolStripMenuItem.Text = "Open Band Plan Editor...";
			// 
			// mnuTools
			// 
			mnuTools.DropDownItems.AddRange(new ToolStripItem[] { mnuEditSysQK, mnuEditFreqFill, mnuToolsAutoOpt, mnuDupFind, mnuToolsChanLockout, mnuToolsScanner, mnuLockoutAll, mnuUnlockAll, LetsDoItToolStripMenuItem });
			mnuTools.Name = "mnuTools";
			mnuTools.Size = new Size(47, 20);
			mnuTools.Text = "&Tools";
			// 
			// mnuEditSysQK
			// 
			mnuEditSysQK.Name = "mnuEditSysQK";
			mnuEditSysQK.ShortcutKeys = Keys.Control | Keys.K;
			mnuEditSysQK.Size = new Size(268, 22);
			mnuEditSysQK.Text = "S&ystem Quick Key Manager...";
			// 
			// mnuEditFreqFill
			// 
			mnuEditFreqFill.Name = "mnuEditFreqFill";
			mnuEditFreqFill.ShortcutKeys = Keys.Control | Keys.L;
			mnuEditFreqFill.Size = new Size(268, 22);
			mnuEditFreqFill.Text = "F&requency Fill...";
			// 
			// mnuToolsAutoOpt
			// 
			mnuToolsAutoOpt.Image = (Image)resources.GetObject("mnuToolsAutoOpt.Image");
			mnuToolsAutoOpt.Name = "mnuToolsAutoOpt";
			mnuToolsAutoOpt.Size = new Size(268, 22);
			mnuToolsAutoOpt.Text = "A&utomatic Scanner Optimizer...";
			// 
			// mnuDupFind
			// 
			mnuDupFind.DropDownItems.AddRange(new ToolStripItem[] { mnuFindDupSystem, mnuFindDupGlobal, mnuFindDupGlobalTGID });
			mnuDupFind.Name = "mnuDupFind";
			mnuDupFind.Size = new Size(268, 22);
			mnuDupFind.Text = "Duplicate Channel Finder";
			// 
			// mnuFindDupSystem
			// 
			mnuFindDupSystem.Name = "mnuFindDupSystem";
			mnuFindDupSystem.Size = new Size(233, 22);
			mnuFindDupSystem.Text = "&In this system...";
			// 
			// mnuFindDupGlobal
			// 
			mnuFindDupGlobal.Name = "mnuFindDupGlobal";
			mnuFindDupGlobal.ShortcutKeys = Keys.Control | Keys.G;
			mnuFindDupGlobal.Size = new Size(233, 22);
			mnuFindDupGlobal.Text = "&Global Conventional...";
			// 
			// mnuFindDupGlobalTGID
			// 
			mnuFindDupGlobalTGID.Name = "mnuFindDupGlobalTGID";
			mnuFindDupGlobalTGID.Size = new Size(233, 22);
			mnuFindDupGlobalTGID.Text = "Glo&bal TGID...";
			// 
			// mnuToolsChanLockout
			// 
			mnuToolsChanLockout.Image = (Image)resources.GetObject("mnuToolsChanLockout.Image");
			mnuToolsChanLockout.Name = "mnuToolsChanLockout";
			mnuToolsChanLockout.Size = new Size(268, 22);
			mnuToolsChanLockout.Text = "Chan&nel Lockout Manager...";
			// 
			// mnuToolsScanner
			// 
			mnuToolsScanner.Name = "mnuToolsScanner";
			mnuToolsScanner.Size = new Size(265, 6);
			// 
			// mnuLockoutAll
			// 
			mnuLockoutAll.Image = (Image)resources.GetObject("mnuLockoutAll.Image");
			mnuLockoutAll.Name = "mnuLockoutAll";
			mnuLockoutAll.Size = new Size(268, 22);
			mnuLockoutAll.Text = "&Lock System/Sites";
			// 
			// mnuUnlockAll
			// 
			mnuUnlockAll.Image = (Image)resources.GetObject("mnuUnlockAll.Image");
			mnuUnlockAll.Name = "mnuUnlockAll";
			mnuUnlockAll.Size = new Size(268, 22);
			mnuUnlockAll.Text = "&Unlock System/Sites";
			// 
			// LetsDoItToolStripMenuItem
			// 
			LetsDoItToolStripMenuItem.Name = "LetsDoItToolStripMenuItem";
			LetsDoItToolStripMenuItem.Size = new Size(268, 22);
			LetsDoItToolStripMenuItem.Text = "GPS System Plotter...";
			// 
			// mnuTree
			// 
			mnuTree.DropDownItems.AddRange(new ToolStripItem[] { mnuHighlight, mnuUseQuickDraw, mnuShowSysType, mnuShowQK, mnuTreeSort });
			mnuTree.Name = "mnuTree";
			mnuTree.Size = new Size(44, 20);
			mnuTree.Text = "&View";
			// 
			// mnuHighlight
			// 
			mnuHighlight.DropDownItems.AddRange(new ToolStripItem[] { mnuHighlightTrunkSys, mnuHighlightSite, mnuGroupHighlight });
			mnuHighlight.Name = "mnuHighlight";
			mnuHighlight.Size = new Size(196, 22);
			mnuHighlight.Text = "Highlight";
			// 
			// mnuHighlightTrunkSys
			// 
			mnuHighlightTrunkSys.Name = "mnuHighlightTrunkSys";
			mnuHighlightTrunkSys.Size = new Size(182, 22);
			mnuHighlightTrunkSys.Text = "Trunk S&ystems";
			// 
			// mnuHighlightSite
			// 
			mnuHighlightSite.Name = "mnuHighlightSite";
			mnuHighlightSite.ShortcutKeys = Keys.Shift | Keys.F2;
			mnuHighlightSite.Size = new Size(182, 22);
			mnuHighlightSite.Text = "&Trunk Sites";
			// 
			// mnuGroupHighlight
			// 
			mnuGroupHighlight.Name = "mnuGroupHighlight";
			mnuGroupHighlight.ShortcutKeys = Keys.F3;
			mnuGroupHighlight.Size = new Size(182, 22);
			mnuGroupHighlight.Text = "&Talk Groups";
			// 
			// mnuUseQuickDraw
			// 
			mnuUseQuickDraw.DropDownItems.AddRange(new ToolStripItem[] { mnuQuickDrawOff, mnuQuickDrawOn, mnuQuickDrawAUto });
			mnuUseQuickDraw.Name = "mnuUseQuickDraw";
			mnuUseQuickDraw.Size = new Size(196, 22);
			mnuUseQuickDraw.Text = "&Auto Expand Systems";
			// 
			// mnuQuickDrawOff
			// 
			mnuQuickDrawOff.Name = "mnuQuickDrawOff";
			mnuQuickDrawOff.Size = new Size(100, 22);
			mnuQuickDrawOff.Text = "&On";
			// 
			// mnuQuickDrawOn
			// 
			mnuQuickDrawOn.Name = "mnuQuickDrawOn";
			mnuQuickDrawOn.Size = new Size(100, 22);
			mnuQuickDrawOn.Text = "O&ff";
			// 
			// mnuQuickDrawAUto
			// 
			mnuQuickDrawAUto.Name = "mnuQuickDrawAUto";
			mnuQuickDrawAUto.Size = new Size(100, 22);
			mnuQuickDrawAUto.Text = "&Auto";
			// 
			// mnuShowSysType
			// 
			mnuShowSysType.Name = "mnuShowSysType";
			mnuShowSysType.ShortcutKeys = Keys.F5;
			mnuShowSysType.Size = new Size(196, 22);
			mnuShowSysType.Text = "Show System &Types";
			// 
			// mnuShowQK
			// 
			mnuShowQK.Name = "mnuShowQK";
			mnuShowQK.ShortcutKeys = Keys.F6;
			mnuShowQK.Size = new Size(196, 22);
			mnuShowQK.Text = "Show &Quick Keys";
			// 
			// mnuTreeSort
			// 
			mnuTreeSort.DropDownItems.AddRange(new ToolStripItem[] { mnuTreeSortName, mnuTreeSortQK, mnuTreeSortType, mnuTreeSortNone });
			mnuTreeSort.Name = "mnuTreeSort";
			mnuTreeSort.Size = new Size(196, 22);
			mnuTreeSort.Text = "S&ort By";
			// 
			// mnuTreeSortName
			// 
			mnuTreeSortName.Name = "mnuTreeSortName";
			mnuTreeSortName.Size = new Size(127, 22);
			mnuTreeSortName.Text = "&Name";
			// 
			// mnuTreeSortQK
			// 
			mnuTreeSortQK.Name = "mnuTreeSortQK";
			mnuTreeSortQK.Size = new Size(127, 22);
			mnuTreeSortQK.Text = "&Quick Key";
			// 
			// mnuTreeSortType
			// 
			mnuTreeSortType.Name = "mnuTreeSortType";
			mnuTreeSortType.Size = new Size(127, 22);
			mnuTreeSortType.Text = "&Type";
			// 
			// mnuTreeSortNone
			// 
			mnuTreeSortNone.Name = "mnuTreeSortNone";
			mnuTreeSortNone.Size = new Size(127, 22);
			mnuTreeSortNone.Text = "Unsorted";
			// 
			// mnuFav
			// 
			mnuFav.DropDownItems.AddRange(new ToolStripItem[] { mnuFavAdd, mnuFavOrg, mnuFavSep, _mnuFavArray_0 });
			mnuFav.Name = "mnuFav";
			mnuFav.Size = new Size(73, 20);
			mnuFav.Text = "F&avourites";
			mnuFav.Visible = false;
			// 
			// mnuFavAdd
			// 
			mnuFavAdd.Enabled = false;
			mnuFavAdd.Name = "mnuFavAdd";
			mnuFavAdd.ShortcutKeys = Keys.F7;
			mnuFavAdd.Size = new Size(206, 22);
			mnuFavAdd.Text = "Add To Favourites";
			// 
			// mnuFavOrg
			// 
			mnuFavOrg.Enabled = false;
			mnuFavOrg.Name = "mnuFavOrg";
			mnuFavOrg.ShortcutKeys = Keys.F8;
			mnuFavOrg.Size = new Size(206, 22);
			mnuFavOrg.Text = "&Organize Favourites...";
			// 
			// mnuFavSep
			// 
			mnuFavSep.Name = "mnuFavSep";
			mnuFavSep.Size = new Size(203, 6);
			// 
			// mnHelp
			// 
			mnHelp.DropDownItems.AddRange(new ToolStripItem[] { mnuHelpOnline, mnuAbout, mnuCheckUpdate });
			mnHelp.Name = "mnHelp";
			mnHelp.Size = new Size(44, 20);
			mnHelp.Text = "&Help";
			// 
			// mnuHelpOnline
			// 
			mnuHelpOnline.Image = (Image)resources.GetObject("mnuHelpOnline.Image");
			mnuHelpOnline.Name = "mnuHelpOnline";
			mnuHelpOnline.Size = new Size(168, 22);
			mnuHelpOnline.Text = "&Online Help...";
			// 
			// mnuAbout
			// 
			mnuAbout.Name = "mnuAbout";
			mnuAbout.Size = new Size(168, 22);
			mnuAbout.Text = "A&bout...";
			// 
			// mnuCheckUpdate
			// 
			mnuCheckUpdate.Image = (Image)resources.GetObject("mnuCheckUpdate.Image");
			mnuCheckUpdate.Name = "mnuCheckUpdate";
			mnuCheckUpdate.Size = new Size(168, 22);
			mnuCheckUpdate.Text = "&Check For Update";
			// 
			// OpenFileDialog1
			// 
			OpenFileDialog1.FileName = "OpenFileDialog1";
			// 
			// ProfileFileSaveDlg
			// 
			// 
			// Button1
			// 
			Button1.Location = new Point(575, 28);
			Button1.Name = "Button1";
			Button1.Size = new Size(65, 19);
			Button1.TabIndex = 222;
			Button1.Text = "Debug";
			Button1.UseVisualStyleBackColor = true;
			Button1.Visible = false;
			// 
			// ExportFileDlg
			// 
			// 
			// mnuCutCopy
			// 
			mnuCutCopy.Items.AddRange(new ToolStripItem[] { mnuMoveCut, mnuMoveCopy, ToolStripSeparator1, mnuMoveCancel });
			mnuCutCopy.Name = "mnuPopUpCon";
			mnuCutCopy.Size = new Size(111, 76);
			// 
			// mnuMoveCut
			// 
			mnuMoveCut.Name = "mnuMoveCut";
			mnuMoveCut.Size = new Size(110, 22);
			mnuMoveCut.Text = "M&ove";
			// 
			// mnuMoveCopy
			// 
			mnuMoveCopy.Name = "mnuMoveCopy";
			mnuMoveCopy.Size = new Size(110, 22);
			mnuMoveCopy.Text = "Copy";
			// 
			// ToolStripSeparator1
			// 
			ToolStripSeparator1.Name = "ToolStripSeparator1";
			ToolStripSeparator1.Size = new Size(107, 6);
			// 
			// mnuMoveCancel
			// 
			mnuMoveCancel.Name = "mnuMoveCancel";
			mnuMoveCancel.Size = new Size(110, 22);
			mnuMoveCancel.Text = "C&ancel";
			// 
			// NewToolStripButton
			// 
			NewToolStripButton.Name = "NewToolStripButton";
			NewToolStripButton.Size = new Size(23, 23);
			// 
			// OpenToolStripButton
			// 
			OpenToolStripButton.Name = "OpenToolStripButton";
			OpenToolStripButton.Size = new Size(23, 23);
			// 
			// SaveToolStripButton
			// 
			SaveToolStripButton.Name = "SaveToolStripButton";
			SaveToolStripButton.Size = new Size(23, 23);
			// 
			// PrintToolStripButton
			// 
			PrintToolStripButton.Name = "PrintToolStripButton";
			PrintToolStripButton.Size = new Size(23, 23);
			// 
			// toolStripSeparator
			// 
			toolStripSeparator.Name = "toolStripSeparator";
			toolStripSeparator.Size = new Size(6, 6);
			// 
			// CutToolStripButton
			// 
			CutToolStripButton.Name = "CutToolStripButton";
			CutToolStripButton.Size = new Size(23, 23);
			// 
			// CopyToolStripButton
			// 
			CopyToolStripButton.Name = "CopyToolStripButton";
			CopyToolStripButton.Size = new Size(23, 23);
			// 
			// PasteToolStripButton
			// 
			PasteToolStripButton.Name = "PasteToolStripButton";
			PasteToolStripButton.Size = new Size(23, 23);
			// 
			// toolStripSeparator2
			// 
			toolStripSeparator2.Name = "toolStripSeparator2";
			toolStripSeparator2.Size = new Size(6, 6);
			// 
			// HelpToolStripButton
			// 
			HelpToolStripButton.Name = "HelpToolStripButton";
			HelpToolStripButton.Size = new Size(23, 23);
			// 
			// ToolStrip1
			// 
			ToolStrip1.Items.AddRange(new ToolStripItem[] { NewToolStripButton1, OpenToolStripButton1, SaveToolStripButton1, PrintToolStripButton1, toolStripSeparator3, NewSysToolStripButton1, NewSiteToolStripButton2, NewGroupToolStripButton3, ToolStripSeparator5, CutToolStripButton1, CopyToolStripButton1, PasteToolStripButton1, toolStripSeparator4, UploadScannerToolStripButton4, DownloadScannerToolStripButton5, ControlScannerToolStripButton6 });
			ToolStrip1.Location = new Point(0, 24);
			ToolStrip1.Name = "ToolStrip1";
			ToolStrip1.Size = new Size(837, 25);
			ToolStrip1.TabIndex = 223;
			ToolStrip1.Text = "ToolStrip1";
			// 
			// NewToolStripButton1
			// 
			NewToolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
			NewToolStripButton1.Image = (Image)resources.GetObject("NewToolStripButton1.Image");
			NewToolStripButton1.ImageTransparentColor = Color.Magenta;
			NewToolStripButton1.Name = "NewToolStripButton1";
			NewToolStripButton1.Size = new Size(23, 22);
			NewToolStripButton1.Text = "&New";
			// 
			// OpenToolStripButton1
			// 
			OpenToolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
			OpenToolStripButton1.Image = (Image)resources.GetObject("OpenToolStripButton1.Image");
			OpenToolStripButton1.ImageTransparentColor = Color.Magenta;
			OpenToolStripButton1.Name = "OpenToolStripButton1";
			OpenToolStripButton1.Size = new Size(23, 22);
			OpenToolStripButton1.Text = "&Open";
			// 
			// SaveToolStripButton1
			// 
			SaveToolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
			SaveToolStripButton1.Image = (Image)resources.GetObject("SaveToolStripButton1.Image");
			SaveToolStripButton1.ImageTransparentColor = Color.Magenta;
			SaveToolStripButton1.Name = "SaveToolStripButton1";
			SaveToolStripButton1.Size = new Size(23, 22);
			SaveToolStripButton1.Text = "&Save";
			// 
			// PrintToolStripButton1
			// 
			PrintToolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
			PrintToolStripButton1.Image = (Image)resources.GetObject("PrintToolStripButton1.Image");
			PrintToolStripButton1.ImageTransparentColor = Color.Magenta;
			PrintToolStripButton1.Name = "PrintToolStripButton1";
			PrintToolStripButton1.Size = new Size(23, 22);
			PrintToolStripButton1.Text = "&Print";
			// 
			// toolStripSeparator3
			// 
			toolStripSeparator3.Name = "toolStripSeparator3";
			toolStripSeparator3.Size = new Size(6, 25);
			// 
			// NewSysToolStripButton1
			// 
			NewSysToolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
			NewSysToolStripButton1.Image = (Image)resources.GetObject("NewSysToolStripButton1.Image");
			NewSysToolStripButton1.ImageTransparentColor = Color.White;
			NewSysToolStripButton1.Name = "NewSysToolStripButton1";
			NewSysToolStripButton1.Size = new Size(23, 22);
			NewSysToolStripButton1.Text = "Create new system";
			// 
			// NewSiteToolStripButton2
			// 
			NewSiteToolStripButton2.DisplayStyle = ToolStripItemDisplayStyle.Image;
			NewSiteToolStripButton2.Image = (Image)resources.GetObject("NewSiteToolStripButton2.Image");
			NewSiteToolStripButton2.ImageTransparentColor = Color.White;
			NewSiteToolStripButton2.Name = "NewSiteToolStripButton2";
			NewSiteToolStripButton2.Size = new Size(23, 22);
			NewSiteToolStripButton2.Text = "Create new site";
			// 
			// NewGroupToolStripButton3
			// 
			NewGroupToolStripButton3.DisplayStyle = ToolStripItemDisplayStyle.Image;
			NewGroupToolStripButton3.Image = (Image)resources.GetObject("NewGroupToolStripButton3.Image");
			NewGroupToolStripButton3.ImageTransparentColor = Color.White;
			NewGroupToolStripButton3.Name = "NewGroupToolStripButton3";
			NewGroupToolStripButton3.Size = new Size(23, 22);
			NewGroupToolStripButton3.Text = "Create new group";
			// 
			// ToolStripSeparator5
			// 
			ToolStripSeparator5.Name = "ToolStripSeparator5";
			ToolStripSeparator5.Size = new Size(6, 25);
			// 
			// CutToolStripButton1
			// 
			CutToolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
			CutToolStripButton1.Image = (Image)resources.GetObject("CutToolStripButton1.Image");
			CutToolStripButton1.ImageTransparentColor = Color.Magenta;
			CutToolStripButton1.Name = "CutToolStripButton1";
			CutToolStripButton1.Size = new Size(23, 22);
			CutToolStripButton1.Text = "C&ut";
			// 
			// CopyToolStripButton1
			// 
			CopyToolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
			CopyToolStripButton1.Image = (Image)resources.GetObject("CopyToolStripButton1.Image");
			CopyToolStripButton1.ImageTransparentColor = Color.Magenta;
			CopyToolStripButton1.Name = "CopyToolStripButton1";
			CopyToolStripButton1.Size = new Size(23, 22);
			CopyToolStripButton1.Text = "&Copy";
			// 
			// PasteToolStripButton1
			// 
			PasteToolStripButton1.DisplayStyle = ToolStripItemDisplayStyle.Image;
			PasteToolStripButton1.Image = (Image)resources.GetObject("PasteToolStripButton1.Image");
			PasteToolStripButton1.ImageTransparentColor = Color.Magenta;
			PasteToolStripButton1.Name = "PasteToolStripButton1";
			PasteToolStripButton1.Size = new Size(23, 22);
			PasteToolStripButton1.Text = "&Paste";
			// 
			// toolStripSeparator4
			// 
			toolStripSeparator4.Name = "toolStripSeparator4";
			toolStripSeparator4.Size = new Size(6, 25);
			// 
			// UploadScannerToolStripButton4
			// 
			UploadScannerToolStripButton4.DisplayStyle = ToolStripItemDisplayStyle.Image;
			UploadScannerToolStripButton4.Image = (Image)resources.GetObject("UploadScannerToolStripButton4.Image");
			UploadScannerToolStripButton4.ImageTransparentColor = Color.White;
			UploadScannerToolStripButton4.Name = "UploadScannerToolStripButton4";
			UploadScannerToolStripButton4.Size = new Size(23, 22);
			UploadScannerToolStripButton4.Text = "Upload to scanner";
			// 
			// DownloadScannerToolStripButton5
			// 
			DownloadScannerToolStripButton5.DisplayStyle = ToolStripItemDisplayStyle.Image;
			DownloadScannerToolStripButton5.Image = (Image)resources.GetObject("DownloadScannerToolStripButton5.Image");
			DownloadScannerToolStripButton5.ImageTransparentColor = Color.White;
			DownloadScannerToolStripButton5.Name = "DownloadScannerToolStripButton5";
			DownloadScannerToolStripButton5.Size = new Size(23, 22);
			DownloadScannerToolStripButton5.Text = "Download from scanner";
			// 
			// ControlScannerToolStripButton6
			// 
			ControlScannerToolStripButton6.DisplayStyle = ToolStripItemDisplayStyle.Image;
			ControlScannerToolStripButton6.Image = (Image)resources.GetObject("ControlScannerToolStripButton6.Image");
			ControlScannerToolStripButton6.ImageTransparentColor = Color.White;
			ControlScannerToolStripButton6.Name = "ControlScannerToolStripButton6";
			ControlScannerToolStripButton6.Size = new Size(23, 22);
			ControlScannerToolStripButton6.Text = "Start Virtual Control";
			// 
			// SplitContainer1
			// 
			SplitContainer1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			SplitContainer1.BorderStyle = BorderStyle.Fixed3D;
			SplitContainer1.FixedPanel = FixedPanel.Panel1;
			SplitContainer1.Location = new Point(2, 49);
			SplitContainer1.Name = "SplitContainer1";
			// 
			// SplitContainer1.Panel1
			// 
			SplitContainer1.Panel1.Controls.Add(treeSystems);
			// 
			// SplitContainer1.Panel2
			// 
			SplitContainer1.Panel2.Controls.Add(frmFleetMap);
			SplitContainer1.Panel2.Controls.Add(_frmSiteOptConv_0);
			SplitContainer1.Panel2.Controls.Add(tabTrunkSite);
			SplitContainer1.Panel2.Controls.Add(frmGroupTrunk);
			SplitContainer1.Panel2.Controls.Add(frmTrunkSys);
			SplitContainer1.Panel2.Controls.Add(frmGroupConv);
			SplitContainer1.Size = new Size(823, 669);
			SplitContainer1.SplitterDistance = 167;
			SplitContainer1.TabIndex = 224;
			// 
			// lblSiteNote
			// 
			AutoScaleDimensions = new SizeF(6.0f, 13.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackgroundImageLayout = ImageLayout.None;
			ClientSize = new Size(837, 746);
			Controls.Add(SplitContainer1);
			Controls.Add(ToolStrip1);
			Controls.Add(Button1);
			Controls.Add(StatusBar);
			Controls.Add(imgNull);
			Controls.Add(MainMenu1);
			Controls.Add(imgLock);
			Cursor = Cursors.Default;
			DoubleBuffered = true;
			Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(11, 57);
			Name = "lblSiteNote";
			RightToLeft = RightToLeft.No;
			Text = "FreeSCAN";
			GroupBox1.ResumeLayout(false);
			GroupBox1.PerformLayout();
			GroupBox2.ResumeLayout(false);
			GroupBox2.PerformLayout();
			tabTrunkSite.ResumeLayout(false);
			_tabTrunkSite_TabPage0.ResumeLayout(false);
			_tabTrunkSite_TabPage0.PerformLayout();
			Frame9.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)grdReband).EndInit();
			Frame12.ResumeLayout(false);
			Frame12.PerformLayout();
			_tabTrunkSite_TabPage1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)grdTrunkFreq).EndInit();
			_tabTrunkSite_TabPage2.ResumeLayout(false);
			_tabTrunkSite_TabPage2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)grdAPCO).EndInit();
			frmTrunkSys.ResumeLayout(false);
			frmTrunkSys.PerformLayout();
			Frame14.ResumeLayout(false);
			Frame6.ResumeLayout(false);
			Frame8.ResumeLayout(false);
			Frame7.ResumeLayout(false);
			_frmSiteOptConv_0.ResumeLayout(false);
			_frmSiteOptConv_0.PerformLayout();
			Frame13.ResumeLayout(false);
			Frame3.ResumeLayout(false);
			Frame3.PerformLayout();
			frmFleetMap.ResumeLayout(false);
			frmFleetMap.PerformLayout();
			frmGroupTrunk.ResumeLayout(false);
			frmGroupTrunk.PerformLayout();
			GroupBox3.ResumeLayout(false);
			GroupBox3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)grdTGID).EndInit();
			frmGroupConv.ResumeLayout(false);
			frmGroupConv.PerformLayout();
			GroupBox4.ResumeLayout(false);
			GroupBox4.PerformLayout();
			((System.ComponentModel.ISupportInitialize)grdConvChan).EndInit();
			StatusBar.ResumeLayout(false);
			StatusBar.PerformLayout();
			mnuPopUpCon.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)imgNull).EndInit();
			((System.ComponentModel.ISupportInitialize)imgLock).EndInit();
			((System.ComponentModel.ISupportInitialize)Label27).EndInit();
			((System.ComponentModel.ISupportInitialize)Label28).EndInit();
			((System.ComponentModel.ISupportInitialize)Label59).EndInit();
			((System.ComponentModel.ISupportInitialize)Sep7).EndInit();
			((System.ComponentModel.ISupportInitialize)chkQGLCnv).EndInit();
			((System.ComponentModel.ISupportInitialize)chkQGLTrn).EndInit();
			((System.ComponentModel.ISupportInitialize)cmbAPCO).EndInit();
			((System.ComponentModel.ISupportInitialize)cmbSizeCode).EndInit();
			((System.ComponentModel.ISupportInitialize)cmdFreeGQK).EndInit();
			((System.ComponentModel.ISupportInitialize)cmdJust).EndInit();
			((System.ComponentModel.ISupportInitialize)cmdJustCnvGrp).EndInit();
			((System.ComponentModel.ISupportInitialize)cmdJustCnvSys).EndInit();
			((System.ComponentModel.ISupportInitialize)cmdJustTGID).EndInit();
			((System.ComponentModel.ISupportInitialize)cmdJustTGIDChan).EndInit();
			((System.ComponentModel.ISupportInitialize)cmdJustTrnSite).EndInit();
			((System.ComponentModel.ISupportInitialize)cmdJustTrnSys).EndInit();
			((System.ComponentModel.ISupportInitialize)cmdToolBar).EndInit();
			((System.ComponentModel.ISupportInitialize)frmSiteOptConv).EndInit();
			((System.ComponentModel.ISupportInitialize)mnuFavArray).EndInit();
			((System.ComponentModel.ISupportInitialize)mnuLastFile).EndInit();
			((System.ComponentModel.ISupportInitialize)mnuPopSel).EndInit();
			((System.ComponentModel.ISupportInitialize)optConvTapeOut).EndInit();
			((System.ComponentModel.ISupportInitialize)optTrnRecord).EndInit();
			((System.ComponentModel.ISupportInitialize)txtAPCOBP).EndInit();
			((System.ComponentModel.ISupportInitialize)txtAPCOBPStep).EndInit();
			MainMenu1.ResumeLayout(false);
			MainMenu1.PerformLayout();
			mnuCutCopy.ResumeLayout(false);
			ToolStrip1.ResumeLayout(false);
			ToolStrip1.PerformLayout();
			SplitContainer1.Panel1.ResumeLayout(false);
			SplitContainer1.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)SplitContainer1).EndInit();
			SplitContainer1.ResumeLayout(false);
			Activated += new EventHandler(frmSystemEditor_Activated);
			Load += new EventHandler(frmSystemEditor_Load);
			Resize += new EventHandler(frmSystemEditor_Resize);
			FormClosed += new FormClosedEventHandler(frmSystemEditor_FormClosed);
			FormClosing += new FormClosingEventHandler(frmSystemEditor_FormClosing);
			Click += new EventHandler(frmSystemEditor_Click);
			ResumeLayout(false);
			PerformLayout();

		}
		internal OpenFileDialog OpenFileDialog1;
		internal SaveFileDialog ProfileFileSaveDlg;
		internal FontDialog FontDialog1;
		internal ContextMenuStrip mnuPopUpCon;
		internal ToolStripMenuItem mnuPopUpCon_ObjName;
		internal ToolStripMenuItem mnuPopUpCon_NewSys;
		internal ToolStripMenuItem mnuPopUpCon_NewSite;
		internal ToolStripMenuItem mnuPopUpCon_NewGroup;
		internal ToolStripMenuItem mnuPopUpCon_Cut;
		internal ToolStripMenuItem mnuPopUpCon_Copy;
		internal ToolStripSeparator mnuPopUpCon_Sep1;
		internal ToolStripSeparator mnuPopUpCon_Sep2;
		internal ToolStripMenuItem mnuPopUpCon_Paste;
		internal ToolStripMenuItem mnuPopUpCon_Delete;
		internal Button Button1;
		internal DataGridView grdTGID;
		internal DataGridView grdConvChan;
		public CheckBox chkSimpleView;
		public CheckBox chkTGIDSimpleView;
		internal DataGridView grdTrunkFreq;
		internal SaveFileDialog ExportFileDlg;
		internal CheckBox chkTrnAGCD;
		internal CheckBox chkTrnAGCA;
		internal TextBox txtTrnNumTag;
		internal TextBox txtCnvNumTag;
		internal CheckBox chkCnvAGCD;
		internal CheckBox chkCnvAGCA;
		public ComboBox cmbTrnAltCol;
		public ComboBox cmbTrnAltPat;
		public ComboBox cmbTrnP25Wait;
		public ComboBox cmbCnvP25Wait;
		internal DataGridView grdAPCO;
		internal DataGridViewTextBoxColumn grdAPCO_Num;
		internal DataGridViewTextBoxColumn grdAPCOFreq;
		internal DataGridViewTextBoxColumn grdAPCO_Step;
		public GroupBox GroupBox3;
		public Button cmdTGIDGpsEdit;
		public CheckBox chkTGIDGpsEnabled;
		public Label Label7;
		public Label Label8;
		public Label Label9;
		public Label lblTGIDLong;
		public Label lblTGIDLat;
		public Label lblTGIDRange;
		public GroupBox GroupBox4;
		public Button cmdCnvGrpGPSEdit;
		public CheckBox chkCnvGrpGPS;
		public Label Label10;
		public Label Label11;
		public Label Label12;
		public Label lblCnvGrpLong;
		public Label lblCnvGrpLat;
		public Label lblCnvGrpRange;
		public ComboBox cmbTrnSysQK;
		internal ContextMenuStrip mnuCutCopy;
		internal ToolStripSeparator ToolStripSeparator1;
		internal ToolStripMenuItem mnuMoveCut;
		internal ToolStripMenuItem mnuMoveCopy;
		internal ToolStripMenuItem mnuMoveCancel;
		internal CheckBox chkTrnSysProtect;
		internal CheckBox chkCnvSysProtect;
		internal CheckBox chkTrnPriScan;
		internal ToolStripMenuItem mnuTreeSortName;
		internal ToolStripMenuItem mnuTreeSortQK;
		internal ToolStripMenuItem mnuTreeSortType;
		internal ToolStripMenuItem mnuTreeSortNone;
		internal ToolStripMenuItem mnuHighlightTrunkSys;
		internal ToolStripMenuItem BandplanToolStripMenuItem;
		internal DataGridView grdReband;
		internal Label lblSiteNote1;
		public ComboBox cmbSiteState;
		public ComboBox cmbConvState;
		internal ToolStripMenuItem ActionToolStripMenuItem;
		internal ToolStripMenuItem NewSystemToolStripMenuItem;
		internal ToolStripMenuItem NewSiteToolStripMenuItem;
		internal ToolStripMenuItem NewGroupToolStripMenuItem;
		internal ToolStripMenuItem InsertChannelToolStripMenuItem;
		internal ToolStripMenuItem DeleteChannelToolStripMenuItem;
		internal ToolStripMenuItem PreferencesToolStripMenuItem;
		internal TextBox txtP25NacSearch;
		internal ToolStripButton NewToolStripButton;
		internal ToolStripButton OpenToolStripButton;
		internal ToolStripButton SaveToolStripButton;
		internal ToolStripButton PrintToolStripButton;
		internal ToolStripSeparator toolStripSeparator;
		internal ToolStripButton CutToolStripButton;
		internal ToolStripButton CopyToolStripButton;
		internal ToolStripButton PasteToolStripButton;
		internal ToolStripSeparator toolStripSeparator2;
		internal ToolStripButton HelpToolStripButton;
		internal ToolStrip ToolStrip1;
		internal ToolStripButton NewToolStripButton1;
		internal ToolStripButton OpenToolStripButton1;
		internal ToolStripButton SaveToolStripButton1;
		internal ToolStripButton PrintToolStripButton1;
		internal ToolStripSeparator toolStripSeparator3;
		internal ToolStripButton NewSysToolStripButton1;
		internal ToolStripButton NewSiteToolStripButton2;
		internal ToolStripButton NewGroupToolStripButton3;
		internal ToolStripSeparator ToolStripSeparator5;
		internal ToolStripButton CutToolStripButton1;
		internal ToolStripButton CopyToolStripButton1;
		internal ToolStripButton PasteToolStripButton1;
		internal ToolStripSeparator toolStripSeparator4;
		internal ToolStripButton UploadScannerToolStripButton4;
		internal ToolStripButton DownloadScannerToolStripButton5;
		internal ToolStripButton ControlScannerToolStripButton6;
		internal DataGridViewTextBoxColumn grdReband_LowFreq;
		internal DataGridViewTextBoxColumn grdReband_UpperFreq;
		internal DataGridViewComboBoxColumn grdReband_Step;
		internal DataGridViewTextBoxColumn grdReband_Offset;
		internal DataGridViewTextBoxColumn grdTrunkFreq_Freq;
		internal DataGridViewTextBoxColumn grdTrunkFreq_LCN;
		internal DataGridViewCheckBoxColumn grdTrunkFreq_LO;
		internal DataGridViewComboBoxColumn grdTrunkFreq_VolOffset;
		internal DataGridViewTextBoxColumn grdTrunkFreq_NumTag;
		internal DataGridViewTextBoxColumn txtTGID;
		internal DataGridViewTextBoxColumn colTGID;
		internal DataGridViewCheckBoxColumn colLO;
		internal DataGridViewCheckBoxColumn colTGIDPri;
		internal DataGridViewComboBoxColumn cmbTGIDAlertTone;
		internal DataGridViewComboBoxColumn cmbTGIDAlertLevel;
		internal DataGridViewComboBoxColumn grdTGID_AltColor;
		internal DataGridViewComboBoxColumn grdTGID_AltPat;
		internal DataGridViewComboBoxColumn grdTGID_VolOffset;
		internal DataGridViewComboBoxColumn cmbTGIDAudioType;
		internal DataGridViewTextBoxColumn grdTGID_NumTag;
		internal DataGridViewCheckBoxColumn colTapeOut;
		internal DataGridViewTextBoxColumn txtTGIDComment;
		internal DataGridViewTextBoxColumn grdConvChan_Display;
		internal DataGridViewTextBoxColumn grdConvChan_Freq;
		internal DataGridViewCheckBoxColumn grdConvChan_LO;
		internal DataGridViewComboBoxColumn grdConvChan_Tone;
		internal DataGridViewCheckBoxColumn grdConvChan_ToneLO;
		internal DataGridViewCheckBoxColumn grdConvChan_Att;
		internal DataGridViewCheckBoxColumn grdConvChan_Pri;
		internal DataGridViewComboBoxColumn grdConvChan_Step;
		internal DataGridViewComboBoxColumn grdCOnvChan_MOD;
		internal DataGridViewTextBoxColumn grdConvChan_NAC;
		internal DataGridViewComboBoxColumn grdConvChan_AudioType;
		internal DataGridViewComboBoxColumn grdConvChan_AltTone;
		internal DataGridViewComboBoxColumn grdConvChan_AltLevel;
		internal DataGridViewComboBoxColumn grdConvChan_AltColor;
		internal DataGridViewComboBoxColumn grdConvChan_AltPattern;
		internal DataGridViewComboBoxColumn grdConvChan_VolOffset;
		internal DataGridViewTextBoxColumn grdConvChan_NumTag;
		internal DataGridViewCheckBoxColumn grdConvChan_RecOut;
		internal DataGridViewTextBoxColumn grdConvChan_Comment;
		internal ToolStripMenuItem mnuEditSelectAll;
		internal ToolStripMenuItem LetsDoItToolStripMenuItem;
		internal SplitContainer SplitContainer1;
		#endregion
	}
}