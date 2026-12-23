using System;
using System.IO;
using System.Speech.Synthesis;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{

	internal partial class frmCtlSetup : Form
	{

		private int intCycle; // cycle count, for updating things that happen every once in a while
		private float sngLastBAV;
		private int intLastRecID;
		public string strIdent; // unique identifier for this scanner
								// negative delay
		public bool blnNegDelay;
		public bool blnCommsUp; // this simply indicate whether there is good communication with the scanner
		public long NumHits = 0L; // How many hits received in virtual control
		public float sngMaxScanTime; // Max amount of seconds for channel activety before autoscan (negative delay)
		public bool bRecTimeout = false; // Has the last recording timed out? if so dont start a new one
		private int CycleCntRst; // How many cycles before the last recording was stopped
		public float sngScanTime; // How many seconds the current channel has been active for
		private string[,] strTGIDidx = new string[2, 2]; // 0,0=boundry limit, x,0=Sys&Grp Name,1=TGID,2=TGID Name, 3 +4 =rsv
		private bool GotID;
		private bool LastSqlState = false; // Last state of the squelch, used for hit tracking
		public string strColour; // background colour for window
		private bool blnRSSI; // is RSSi available
		private bool LastActiveTrans; // Last state of receive when run through the timer cycle
		private string sLogSaveDate = null;
		private string DefaultLogExt = ".fslog";
		public string VCTitle = "Virtual Control";

		private string LastCTCSSFound;
		// ////// VOICE SYNTEHSIS STUFF
		private SpeechSynthesizer VoiceOutput = new SpeechSynthesizer();
		private string LastTag;


		public void ClearLog()
		{
			// clear the log
			Module1.strRecLog = null;
			Module1.strRecLog = new string[101, 16];
			Module1.intLogPos = 0;
			{
				var withBlock = My.MyProject.Forms.frmLog;
				withBlock.grdSum.Rows.Clear();
				withBlock.grdID.Rows.Clear();
				withBlock.grdLog.Rows.Clear();
				withBlock.DrawDisplayLog();
			}

		}
		public void GenTGIDIndex()
		{
			// this subroutine generates the variable strTGIDidx
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2489


							Input:
							On Error Resume Next

							 */
			int intGrp, intSys, intTGID = default;
			string strMemName;
			string strBuff1, strBuff, strbuff2;
			bool blnFound;
			string strGroupID;
			int intCnt;
			int intGrpCnt;

			// figure out how much memory we need to allocate
			for (intSys = 1; intSys <= Module1.MaxSystems; intSys++)
			{
				if (Conversion.Val(Module1.varSite[intSys, 0, 0, 3]) > 1d) // this is a trunked system, go hunting
				{
					for (intGrp = 1; intGrp <= Module1.MaxGroups; intGrp++)
					{
						if (Module1.varSite[intSys, intGrp, 0, 5] == "2") // this is a group, save the ID
						{

							intTGID = (int)Math.Round(intTGID + Conversion.Val(My.MyProject.Forms.lblSiteNote.GetNumChan(ref intSys, ref intGrp)));
						}
					}
				}
			}
			strTGIDidx = null;

			strTGIDidx = new string[intTGID + 1, 5];

			strTGIDidx[0, 0] = intTGID.ToString();
			if (intTGID == 0)
				return;
			// finally build the index
			intTGID = 0;
			for (intSys = 1; intSys <= Module1.MaxSystems; intSys++)
			{
				if (Conversion.Val(Module1.varSite[intSys, 0, 0, 3]) > 1d) // this is a trunked system, go hunting
				{
					for (intGrp = 1; intGrp <= Module1.MaxGroups; intGrp++)
					{
						strGroupID = Module1.varSite[intSys, intGrp, 0, 10];
						if (!string.IsNullOrEmpty(strGroupID))
						{
							var loopTo = Module1.MaxChan;
							for (intCnt = 1; intCnt <= loopTo; intCnt++)
							{
								if ((Module1.ChanInfo[intCnt, 10] ?? "") == (strGroupID ?? "")) // this is a tgid
								{
									intTGID = intTGID + 1;
									strTGIDidx[intTGID, 0] = Strings.Trim(Module1.varSite[intSys, 0, 0, 1]);
									strTGIDidx[intTGID, 1] = Module1.ChanInfo[intCnt, 2]; // tgid
									strTGIDidx[intTGID, 2] = Module1.ChanInfo[intCnt, 1]; // name
																						  // other two paramrs are rsv
								}
							}
						} // strgroupid<>""
					}
				}
			}
			Module1.strDisplay[5] = "SmartScan Ready";
			Module1.strDisplay[6] = intTGID + " TGIDs loaded.";
		}


		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.lblSiteNote.Visible = true;
			Visible = false;
			Timer_Renamed.Enabled = false;
		}

		private void cmdComSetup_Click(object eventSender, EventArgs eventArgs)
		{
			Enabled = false;
			My.MyProject.Forms.frmCOMPort.Visible = true;
			My.MyProject.Forms.frmCOMPort.Activate();
		}
		public void ShowComSettings()
		{
			// displays current com port settings
			lblComSetting.Text = "COM: " + Module1.RadioSetting[44] + " SPEED: " + Module1.RadioSetting[45];
		}



		public void cmdOpenControl_Click(object eventSender, EventArgs eventArgs)
		{
			string sBuff = null;

			if (Module1.blnDebug == false)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 6208


							Input:
							On Error Resume Next

							 */
			Array.Clear(Module1.strDisplay, 0, Module1.strDisplay.Length);

			Array.Clear(Module1.strRxSta, 0, Module1.strRxSta.Length);
			if ((int)chkHideMain.CheckState == 1)
			{
				My.MyProject.Forms.lblSiteNote.Visible = false;
			}

			long argintPos = (long)Math.Round(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "MaxScanTime", 8.ToString())));
			sngMaxScanTime = Module1.MakePositive(ref argintPos);
			if (Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "EnableNegDelay", Conversions.ToString(false))) == true)
			{
				blnNegDelay = true;
			}
			else
			{
				blnNegDelay = false;
			}
			Module1.blnEnableLog = Conversions.ToBoolean(chkLog.CheckState);
			if (Module1.intLogPos == 0) // get the log ready if its not ready
			{
				ClearLog();
				Module1.strRecLog = new string[151, 16];
			}
			if ((int)chkLog.CheckState == 1)
			{
				My.MyProject.Forms.frmLog.Visible = true;
			}
			else
			{
				My.MyProject.Forms.frmLog.Visible = false;
			}

			// now that we have good comms, launch the interface
			if (optInterface[0].Checked)
			{
				My.MyProject.Forms.frmCtlIpod.DrawWin();
				Visible = false;
				My.MyProject.Forms.frmCtlIpod.EnableLoggingToolStripMenuItem.Checked = Module1.blnEnableLog;
				My.MyProject.Forms.frmCtlIpod.Visible = true;
			}
			else if (optInterface[1].Checked)
			{
				Visible = false;
				My.MyProject.Forms.frmCtlWin.Visible = true;
				My.MyProject.Forms.frmCtlWin.mnuToolsNegDlyEnable.Checked = blnNegDelay;
				My.MyProject.Forms.frmCtlWin.UpdateMenuCaption();
				tmrNegDelay.Enabled = blnNegDelay;
			}
			else if (optInterface[2].Checked)
			{
				My.MyProject.Forms.frmCtlLCARS.Visible = true;
				Visible = false;
				My.MyProject.Forms.frmCtlLCARS.mnuToolsNegDlyEnable.Checked = blnNegDelay;
				My.MyProject.Forms.frmCtlLCARS.UpdateMenuCaption();
				tmrNegDelay.Enabled = blnNegDelay;
			}
			if (chkReduceCPU.Checked)
			{
				Timer_Renamed.Interval = 550;
			}
			else
			{
				Timer_Renamed.Interval = 250;
			}
			// Save virtual control preferences
			sBuff = 0.ToString();
			if (chkLog.Checked)
			{
				sBuff = 1.ToString();
			}
			Interaction.SaveSetting("FreeSCAN", "Settings", "Autolog", sBuff);
			sBuff = 0.ToString();
			if (chkHideMain.Checked)
			{
				sBuff = 1.ToString();
			}
			Interaction.SaveSetting("FreeSCAN", "Settings", "HideMain", sBuff);
			sBuff = 0.ToString();
			if (chkReduceCPU.Checked)
			{
				sBuff = 1.ToString();
			}
			Interaction.SaveSetting("FreeSCAN", "Settings", "ReduceCPU", sBuff);

			StartCOMMS();
		}
		public void StartCOMMS()
		{
			// start virtual scanner control
			string strBuff;
			Module1.blnRmtCtlMode = true;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 9617


							Input:
							On Error GoTo criticerror

							 */
			Module1.strUserCMD = "";

			Array.Clear(Module1.strDisplay, 0, Module1.strDisplay.Length);
			Module1.strDisplay[1] = "Establishing...";
			// generate a tgid index for the expander to handle
			GenTGIDIndex();
			DrawDisplay();
			blnCommsUp = false;
			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
				My.MyProject.Forms.Form1.msc.Close();
			string Response;
			Timer_Renamed.Enabled = false;
			// find the scanner model, if any
			if (!My.MyProject.Forms.lblSiteNote.blnVirtControlStartup)
			{
				Module1.InitCOMPort();
			}
			Module1.blnSendBusy = false;
			My.MyProject.Forms.Form1.msc.PortName = "COM" + Module1.RadioSetting[44];
			My.MyProject.Forms.Form1.msc.BaudRate = Conversions.ToInteger(Module1.RadioSetting[45]);
			if (Module1.COMPortExists() == false)
			{
				Module1.strDisplay[1] = "Check settings";
				DrawDisplay();
				return;
			}
			My.MyProject.Forms.frmRecord.FinalMP3Name = null;
			Module1.intErrors = 0;

			if (!My.MyProject.Forms.Form1.msc.IsOpen)
				My.MyProject.Forms.Form1.msc.Open();
			My.MyProject.Forms.Form1.msc.DiscardOutBuffer();
			My.MyProject.Forms.Form1.msc.DiscardInBuffer();
			string argstrCMD = "MDL";
			Module1.strMDL = Module1.SendCMD(ref argstrCMD);



			VCTitle = Module1.strMDL;

			if (Module1.strMDL == "UBC800XLT")
			{
				Module1.strMDL = "BCT15";
			}
			else if (Module1.strMDL == "UBC3500XLT")
			{
				Module1.strMDL = "BR330T";
			}
			if (Strings.Left(Module1.strMDL, 1) == "U")
			{
				Module1.strMDL = Strings.Right(Module1.strMDL, Strings.Len(Module1.strMDL) - 1);
			}

			if (Strings.InStr(Module1.SupportedScanners, Module1.strMDL) == 0 & !string.IsNullOrEmpty(Module1.strMDL))
			{
				Module1.strDisplay[1] = "CANNOT ESTABLISH";
				Module1.strDisplay[2] = "Bad data or incompatible";
				Module1.strDisplay[3] = Module1.strMDL;
				DrawDisplay();
				My.MyProject.Forms.Form1.msc.Close();
				return;
			}
			else if (string.IsNullOrEmpty(Module1.strMDL) | Module1.strMDL == "-1")
			{
				Module1.strDisplay[1] = "CANNOT ESTABLISH";
				Module1.strDisplay[2] = "Check Com Settings";
				Module1.strDisplay[3] = "No response from";
				Module1.strDisplay[4] = "scanner.";
				DrawDisplay();
				My.MyProject.Forms.Form1.msc.Close();
				return;
			}
			Module1.ScannerModel = Module1.strMDL;

			// Add in scanner serial number, if possible
			string argstrCMD1 = "ESN";
			strBuff = Module1.SendCMD(ref argstrCMD1);
			if (strBuff != "ERR" & Strings.Len(strBuff) > 14)
			{
				VCTitle += "-" + Mod996.OldMid(strBuff, 12, 3);
			}
			Module1.DisableCCO(Module1.strMDL, false); // Disable control output
			strBuff = "";
			// check for RSSI indicator capability
			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
			{

				string argstrCMD2 = "PWR";
				strBuff = Module1.SendCMD(ref argstrCMD2);
			}
			else
			{
				blnRSSI = true;
			}
			strIdent = "";

			string argstrCMD3 = "ESN";
			strIdent = Module1.strMDL + Module1.SendCMD(ref argstrCMD3);

			if (Strings.Len(strBuff) > 9)
			{
				blnRSSI = true;
				My.MyProject.Forms.frmCtlWin.mnuJump.Enabled = true;
			}
			else
			{
				blnRSSI = false;
				My.MyProject.Forms.frmCtlWin.mnuJump.Enabled = false;
			}


			intCycle = 0;
			Module1.blnSendBusy = false;
			Timer_Renamed.Enabled = true;
			My.MyProject.Forms.frmRecord.blnRecFault = false;
			if (My.MyProject.Forms.Form1.msc.IsOpen == false)
			{
				Module1.strDisplay[1] = "Cannot establish";
				DrawDisplay();
			}
			return;
		criticerror:
			;

			Interaction.MsgBox("Critical Comms Error detected, confirm you have selected a valid COM Port and that is not used by any other application.");
			Module1.strDisplay[1] = "Cannot establish";
			Module1.strDisplay[2] = "Try Again";
			Timer_Renamed.Enabled = false;
			DrawDisplay();
			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
				My.MyProject.Forms.Form1.msc.Close();
			return;
		}
		public void StopCOMMS()
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 15001


							Input:
							On Error Resume Next

							 */
			Timer_Renamed.Enabled = false;
			blnCommsUp = false;
			int intCnt;
			My.MyProject.Forms.frmRecord.StopRec();
			Module1.strUserCMD = "";
			for (intCnt = 1; intCnt <= 300000; intCnt++)
				Module1.strDisplay[1] = "COMMS Off";
			DrawDisplay();
			if (My.MyProject.Forms.Form1.msc.IsOpen)
				My.MyProject.Forms.Form1.msc.Close();

			Array.Clear(Module1.strDisplay, 0, Module1.strDisplay.Length);
			Module1.strDisplay[1] = "COMMS Off";
			DrawDisplay();
			Module1.blnRmtCtlMode = false;
		}

		private void frmCtlSetup_KeyPress(object sender, KeyPressEventArgs e)
		{

		}
		private void frmCtlSetup_Load(object eventSender, EventArgs eventArgs)
		{
			string sBuff = null;
			Module1.InitCOMPort();
			ShowComSettings();


			optInterface[0].Checked = false;
			optInterface[1].Checked = true;  // set win interface as the default

			// Load up virtual control preferences
			sBuff = Interaction.GetSetting("FreeSCAN", "Settings", "Autolog", "1");
			chkLog.Checked = Module1.MakeBoolean(ref sBuff);
			sBuff = Interaction.GetSetting("FreeSCAN", "Settings", "HideMain", "1");
			chkHideMain.Checked = Module1.MakeBoolean(ref sBuff);
			sBuff = Interaction.GetSetting("FreeSCAN", "Settings", "ReduceCPU", "0");
			chkReduceCPU.Checked = Module1.MakeBoolean(ref sBuff);
		}

		private void Form_Terminate_Renamed()
		{
			cmdCancel_Click(cmdCancel, new EventArgs());
		}
		public string AsciiOnly(ref string strItem)
		{
			string AsciiOnlyRet = default;
			// returns only valid ascii characters
			string strKosher, strChar;
			int intCharPos;
			// cleans up a name for a group/system so it can be accepted
			strKosher = null;
			strItem = Strings.Replace(strItem, "\"", "''");
			strItem = Strings.Replace(strItem, ",", " ");
			// remove/replace evil characters, such as quotations or commas
			var loopTo = Strings.Len(strItem);
			for (intCharPos = 1; intCharPos <= loopTo; intCharPos++)
			{
				strChar = Strings.Mid(strItem, intCharPos, 1);
				if (Strings.Asc(strChar) <= 31 | Strings.Asc(strChar) >= 127)
				{
					// replace with ?
					strChar = " ";
				}
				strKosher += strChar;
			}
			AsciiOnlyRet = Strings.Replace(strKosher, "&", "&&");
			return AsciiOnlyRet;
		}
		public void DrawDisplay()
		{
			if (My.MyProject.Forms.frmCtlWin.Visible == true)
			{
				My.MyProject.Forms.frmCtlWin.DrawWin();
			}
			else if (My.MyProject.Forms.frmCtlIpod.Visible == true)
			{
				My.MyProject.Forms.frmCtlIpod.DrawWin();
			}
			else if (My.MyProject.Forms.frmCtlLCARS.Visible == true)
			{
				My.MyProject.Forms.frmCtlLCARS.DrawWin();
			}

		}
		public bool BaseStation(ref string mdl)
		{
			bool BaseStationRet = default;

			if (Strings.InStr(mdl, "996") != 0 | Strings.InStr(mdl, "15") != 0)
			{

				BaseStationRet = true;
			}
			else
			{

				BaseStationRet = false;
			}

			return BaseStationRet;
		}
		public bool IsXTScanner(string strMDL)
		{
			bool IsXTScannerRet = default;
			switch (strMDL ?? "")
			{
				case "BCD396XT":
					IsXTScannerRet = true;
					break;
				case "BC346XT":
					IsXTScannerRet = true;
					break;
				case "BC346XTC":
					IsXTScannerRet = true;
					break;
				case "BCT15X":
					IsXTScannerRet = true;
					break;
				case "BCD996XT":
					IsXTScannerRet = true;
					break;
				case "BCD996P2":
					IsXTScannerRet = true;
					break;
				case "BCD325P2":
					IsXTScannerRet = true;
					break;
				default:
					IsXTScannerRet = false;
					break;
			}

			return IsXTScannerRet;
		}

		private void frmCtlSetup_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			cmdCancel_Click(cmdCancel, new EventArgs());
		}

		private void Timer_Renamed_Tick(object eventSender, EventArgs eventArgs)
		{
			// loops the scanner through the cycle
			string strGLG, strDisp, strBuff;
			int intCnt;
			int intVol, intBAV, intSql;
			string strAPCO = "";
			string strWin;
			var intRSSI = default(int);
			bool blnNAC = false;
			string strNAC = "";
			const string MuteActive = "1"; // somebody is NOT talking
			const string MuteInactive = "0"; // Somebody is talking
			const string SqlOpen = "1"; // Squelch Open / Talking
			const string SqlClosed = "0"; // Squelch Closed / NOT Talking

			bool ActiveTransmission, RecordingStopped;
			bool isXTScanner, isDigitalScanner, isHandHeld, isColor;




			ActiveTransmission = false;
			RecordingStopped = true;
			if (Module1.blnSendBusy == true)
				return;
			strBuff = "";
			strWin = null;

			// set scanner properties
			isXTScanner = false;
			isDigitalScanner = false;
			isHandHeld = false;
			isColor = false;
			blnNAC = false;
			switch (Module1.ScannerModel ?? "")
			{
				case "SC230":
					isHandHeld = true;
					break;
				case "BC246T":
					isHandHeld = true;
					break;
				case "BR330T":
					isHandHeld = true;
					break;
				case "BCD396T":
					isHandHeld = true;
					isDigitalScanner = true;
					break;
				// Case "BCT15"

				case "BCD996T":
					isDigitalScanner = true;
					break;
				case "BCD396XT":
					isDigitalScanner = true;
					isHandHeld = true;
					isColor = true;
					blnNAC = true;
					isXTScanner = true;
					break;
				case "BC346XT":
					isHandHeld = true;
					isXTScanner = true;
					break;
				case "BC346XTC":
					isHandHeld = true;
					isXTScanner = true;
					break;
				case "BCT15X":
					isXTScanner = true;
					break;
				case "BCD996XT":
					isDigitalScanner = true;
					isColor = true;
					blnNAC = true;
					isXTScanner = true;
					break;
				case "BCD996P2":
					isDigitalScanner = true;
					isColor = true;
					blnNAC = true;
					isXTScanner = true;
					break;
				case "BCD325P2":
					isDigitalScanner = true;
					isHandHeld = true;
					blnNAC = true;
					isXTScanner = true;
					break;
				default:
					isXTScanner = false;
					break;
			}


			if (Module1.strUserCMD == "+VOL") // increase volume
			{

				string argstrCMD = "VOL";
				strBuff = Module1.SendCMD(ref argstrCMD);
				if (Information.IsNumeric(strBuff) == true) // valid response, increase by one and send back
				{
					string argstrCMD1 = "VOL," + (Conversion.Val(strBuff) + 1d);
					Module1.SendCMD(ref argstrCMD1);
					// LetCMDFinish()
				}
			}
			else if (Module1.strUserCMD == "-VOL")  // decrease volume
			{

				string argstrCMD2 = "VOL";
				strBuff = Module1.SendCMD(ref argstrCMD2);
				if (Information.IsNumeric(strBuff) == true) // valid response, increase by one and send back
				{
					string argstrCMD3 = "VOL," + (Conversion.Val(strBuff) - 1d);
					Module1.SendCMD(ref argstrCMD3);
					// LetCMDFinish()
				}
			}
			else if (Module1.strUserCMD == "+SQL")  // increase squelch
			{

				string argstrCMD4 = "SQL";
				strBuff = Module1.SendCMD(ref argstrCMD4);
				if (Information.IsNumeric(strBuff) == true) // valid response, increase by one and send back
				{
					string argstrCMD5 = "SQL," + (Conversion.Val(strBuff) + 1d);
					Module1.SendCMD(ref argstrCMD5);
					// LetCMDFinish()
				}
			}
			else if (Module1.strUserCMD == "-SQL")  // decrease squelch
			{

				string argstrCMD6 = "SQL";
				strBuff = Module1.SendCMD(ref argstrCMD6);
				if (Information.IsNumeric(strBuff) == true) // valid response, increase by one and send back
				{
					string argstrCMD7 = "SQL," + (Conversion.Val(strBuff) - 1d);
					Module1.SendCMD(ref argstrCMD7);
					// LetCMDFinish()
				}
			}

			else if (Module1.strUserCMD == "KEY,!,P" & Strings.InStr(Module1.strMDL, "396") != 0 | Strings.InStr(Module1.strMDL, "346") != 0 & Module1.strUserCMD == "KEY,!,P")
			{
				// change backlight for compatibility with other scanners
				// strUserCMD = ""
				string argstrCMD8 = "KEY,P,P";
				strBuff = Module1.SendCMD(ref argstrCMD8);
			}
			// LetCMDFinish()
			else if (!string.IsNullOrEmpty(Module1.strUserCMD))
			{
				// send the command up
				if (Module1.strUserCMD == "JPM,SVC_MODE,FRS/GMRS" & isXTScanner & Module1.strUserCMD == "JPM,SVC_MODE,FRS/GMRS")
				{
					Module1.strUserCMD = "JPM,SVC_MODE,FRS/GMRS/MURS";
				}
				strDisp = Module1.SendCMD(ref Module1.strUserCMD);
			}
			if (!string.IsNullOrEmpty(Module1.strUserCMD))
			{
				Module1.strUserCMD = null;
				return;
			}
			// Dont send out more then one command at a time
			// strMDL = "BCD396T"
			if (intCycle == 2 & isHandHeld)
			{
				string argstrCMD9 = "VOL";
				intVol = (int)Math.Round(Conversion.Val(Module1.SendCMD(ref argstrCMD9)));
				string argstrCMD10 = "SQL";
				intSql = (int)Math.Round(Conversion.Val(Module1.SendCMD(ref argstrCMD10)));
			}
			else
			{
				intVol = (int)Math.Round(Conversion.Val(Module1.strDisplay[42]));
				intSql = (int)Math.Round(Conversion.Val(Module1.strDisplay[43]));
			}

			if (intCycle == 20)
			{
				intCycle = 0;
			}
			else
			{
				intCycle += 1;
			}

			if (intCycle == 1 & isHandHeld)
			{
				string argstrCMD11 = "BAV";
				intBAV = (int)Math.Round(Conversion.Val(Module1.SendCMD(ref argstrCMD11)));
				sngLastBAV = intBAV;
			}
			else
			{
				intBAV = (int)Math.Round(sngLastBAV);
			}

			if (Strings.Len(Module1.strMDL) > 3)
			{
				blnCommsUp = true;
			}

			string argstrCMD12 = "STS";
			strDisp = Module1.SendCMD(ref argstrCMD12);

			if (blnRSSI == true)
			{
				string localParaParse() { string argstrCMD = "PWR"; string argstrCMD1 = Module1.SendCMD(ref argstrCMD); int argintParam = 1; var ret = Module1.ParaParse(ref argstrCMD1, ref argintParam); return ret; }

				intRSSI = (int)Math.Round(Conversion.Val(localParaParse()));
				if (intRSSI < 600)
				{
					intRSSI = (int)Math.Round(intRSSI * 1.7d);
				}
				else
				{
					intRSSI = 1024;
				}
				Module1.strDisplay[49] = intRSSI.ToString();
			}
			else
			{
				Module1.strDisplay[49] = 0.ToString();
			}
			Module1.intRestartCount = 0;
			Module1.strRxSta[12] = intRSSI.ToString();

			// if ishandheld and isxt or ishandheld and isdigital or 330
			if (isHandHeld & isXTScanner | isHandHeld & isDigitalScanner | Strings.InStr(Module1.strMDL, "BR330") > 0)
			{

				string argstrCMD13 = "GLG";
				strGLG = Module1.SendCMD(ref argstrCMD13);
				// break the two variables down

				int argintParam = 2;
				string argstrItem = Module1.ParaParse(ref strDisp, ref argintParam);
				Module1.strDisplay[1] = AsciiOnly(ref argstrItem); // l1 display
				int argintParam1 = 4;
				string argstrItem1 = Module1.ParaParse(ref strDisp, ref argintParam1);
				Module1.strDisplay[2] = AsciiOnly(ref argstrItem1); // l2 disp
				int argintParam2 = 6;
				string argstrItem2 = Module1.ParaParse(ref strDisp, ref argintParam2);
				Module1.strDisplay[3] = AsciiOnly(ref argstrItem2); // 3
				int argintParam3 = 8;
				string argstrItem3 = Module1.ParaParse(ref strDisp, ref argintParam3);
				Module1.strDisplay[4] = AsciiOnly(ref argstrItem3); // 4
				int argintParam4 = 10;
				string argstrItem4 = Module1.ParaParse(ref strDisp, ref argintParam4);
				Module1.strDisplay[5] = AsciiOnly(ref argstrItem4); // 5
																	// detect crypto use
				if (Strings.InStr(Module1.strDisplay[4], "ENC") != 0) // crypto on
				{
					Module1.strDisplay[44] = "1";
				}
				else
				{
					Module1.strDisplay[44] = "0";
				}

				int argintParam5 = 12;
				string argstrItem5 = Module1.ParaParse(ref strDisp, ref argintParam5);
				Module1.strDisplay[6] = AsciiOnly(ref argstrItem5);
				if (Strings.Len(Module1.strDisplay[6]) == 1)
					Module1.strDisplay[6] = "";
				if (Strings.Len(Module1.strDisplay[5]) == 1)
					Module1.strDisplay[5] = "";
				int argintParam6 = 14;
				string argstrItem6 = Module1.ParaParse(ref strDisp, ref argintParam6);
				Module1.strDisplay[7] = AsciiOnly(ref argstrItem6);
				int argintParam7 = 16;
				string argstrItem7 = Module1.ParaParse(ref strDisp, ref argintParam7);
				Module1.strDisplay[8] = AsciiOnly(ref argstrItem7); // l8 display
				int argintParam8 = 3;
				string argstrItem8 = Module1.ParaParse(ref strDisp, ref argintParam8);
				Module1.strDisplay[9] = AsciiOnly(ref argstrItem8); // l1 mode
				int argintParam9 = 5;
				Module1.strDisplay[10] = Module1.ParaParse(ref strDisp, ref argintParam9);
				int argintParam10 = 7;
				Module1.strDisplay[11] = Module1.ParaParse(ref strDisp, ref argintParam10);
				int argintParam11 = 9;
				Module1.strDisplay[12] = Module1.ParaParse(ref strDisp, ref argintParam11);
				int argintParam12 = 11;
				Module1.strDisplay[13] = Module1.ParaParse(ref strDisp, ref argintParam12);
				Module1.strRxSta[13] = Module1.strDisplay[13]; // NAC
				int argintParam13 = 13;
				Module1.strDisplay[14] = Module1.ParaParse(ref strDisp, ref argintParam13);
				int argintParam14 = 15;
				Module1.strDisplay[15] = Module1.ParaParse(ref strDisp, ref argintParam14); // ?
				int argintParam15 = 17;
				Module1.strDisplay[16] = Module1.ParaParse(ref strDisp, ref argintParam15); // l8 mode
				int argintParam16 = 14;
				Module1.strDisplay[17] = Module1.ParaParse(ref strDisp, ref argintParam16); // squelch status
				int argintParam17 = 15;
				Module1.strDisplay[18] = Module1.ParaParse(ref strDisp, ref argintParam17); // mute status
				int argintParam18 = 16;
				Module1.strDisplay[19] = Module1.ParaParse(ref strDisp, ref argintParam18); // battery alert
				int argintParam19 = 1;
				Module1.strDisplay[24] = Module1.ParaParse(ref strDisp, ref argintParam19); // display mode
				int argintParam20 = 17;
				Module1.strDisplay[20] = Module1.ParaParse(ref strDisp, ref argintParam20); // wx alert
																							// begin breaking down everything else
																							// Line 1 graphics
				Module1.strRxSta[8] = Module1.strDisplay[18]; // mute status
				int argintParam21 = 2;
				strBuff = Module1.ParaParse(ref strDisp, ref argintParam21);
				if (Strings.InStr(strBuff, "\u008dŽ\u008f\u0090") != 0) // hold icon
				{
					Module1.strDisplay[21] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[21] = 0.ToString();
				}
				if (Strings.InStr(strBuff, "¦") != 0) // SIGNAL STRENTCH
				{
					Module1.strDisplay[29] = 1.ToString();
				}
				else if (Strings.InStr(strBuff, "§") != 0)
				{
					Module1.strDisplay[29] = 2.ToString();
				}
				else if (Strings.InStr(strBuff, "¨©") != 0)
				{
					Module1.strDisplay[29] = 3.ToString();
				}
				else if (Strings.InStr(strBuff, "ª«") != 0)
				{
					Module1.strDisplay[29] = 4.ToString();
				}
				else if (Strings.InStr(strBuff, "¬­") != 0)
				{
					Module1.strDisplay[29] = 5.ToString();
				}
				else
				{
					Module1.strDisplay[29] = 0.ToString();
				}
				if (Strings.InStr(strBuff, "¡¢") != 0) // PRIORITY GLOBAL
				{
					Module1.strDisplay[32] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[32] = 0.ToString();
				}
				// function key
				if (Strings.InStr(strBuff, "‹") != 0)
				{
					Module1.strDisplay[28] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[28] = 0.ToString();
				}
				if (Strings.InStr(strBuff, "•–—") != 0) // l/O
				{
					Module1.strDisplay[27] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[27] = 0.ToString();
				}
				// line 3'

				int argintParam22 = 6;
				strBuff = Module1.ParaParse(ref strDisp, ref argintParam22);
				if (Strings.InStr(strBuff, Conversions.ToString(Strings.Chr(129))) != 0) // up arrow
				{
					Module1.strDisplay[25] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[25] = 0.ToString();
				}
				if (Strings.InStr(strBuff, Conversions.ToString(Strings.Chr(130))) != 0) // down arrow
				{
					Module1.strDisplay[26] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[26] = 0.ToString();
				}
				// line 4'

				int argintParam23 = 8;
				strBuff = Module1.ParaParse(ref strDisp, ref argintParam23);
				if (Strings.InStr(strBuff, Conversions.ToString(Strings.Chr(135)) + Strings.Chr(136)) != 0) // close call
				{
					Module1.strDisplay[22] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[22] = 0.ToString();
				}
				if (Strings.InStr(strBuff, "£¤¥") != 0) // att
				{
					Module1.strDisplay[23] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[23] = 0.ToString();
				}
				if (Strings.InStr(strBuff, Conversions.ToString(Strings.Chr(161)) + Strings.Chr(162)) != 0) // PRIORITY
				{
					Module1.strDisplay[30] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[30] = 0.ToString();
				}
				if (Strings.InStr(strBuff, "£¤¥") != 0) // att
				{
					Module1.strDisplay[23] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[23] = 0.ToString();
				}
				if (Strings.InStr(strBuff, "\u009džœš") != 0) // NFM
				{
					Module1.strDisplay[31] = "NFM";
				}
				else if (Strings.InStr(strBuff, "›œš") != 0)  // FM
				{
					Module1.strDisplay[31] = "FM";
				}
				else if (Strings.InStr(strBuff, "˜™š") != 0)  // AM
				{
					Module1.strDisplay[31] = "AM";
				}
				else if (Strings.InStr(strBuff, Conversions.ToString(Strings.Chr(159)) + Strings.Chr(160) + Strings.Chr(156) + Strings.Chr(154)) != 0)  // WFM
				{
					Module1.strDisplay[31] = "WFM";
				}
				else
				{
					Module1.strDisplay[31] = "";
				}
				if (Strings.InStr(strBuff, "‘’\"") != 0) // data skip
				{
					Module1.strDisplay[36] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[36] = 0.ToString();
				}
				// setup GLG status variable
				for (intCnt = 1; intCnt <= 7; intCnt++)

					Module1.strRxSta[intCnt] = Module1.ParaParse(ref strGLG, ref intCnt);
				int argintParam24 = 9;
				Module1.strRxSta[9] = Module1.ParaParse(ref strGLG, ref argintParam24);
				if (Strings.Len(Module1.strRxSta[1]) == 8 & Strings.InStr(Module1.strRxSta[1], "-") == 0)
				{
					if (Strings.InStr(Module1.strRxSta[1], ".") == 0)
					{
						Module1.strRxSta[1] = (Conversion.Val(Module1.strRxSta[1]) / 10000d).ToString();
					}

					double argdblFreq = Conversion.Val(Module1.strRxSta[1]);
					Module1.strRxSta[1] = Module1.FormatFreq(ref argdblFreq);
				}
				if (blnNAC)
				{
					int argintParam25 = 12;
					Module1.strRxSta[10] = Module1.ParaParse(ref strGLG, ref argintParam25);
				}
				// should this be commented out??? maybe???
				if (Conversion.Val(Module1.strRxSta[9]) == 1d)
				{
					Array.Clear(Module1.strRxSta, 0, Module1.strRxSta.Length);
				}


				// battery stuff
				Module1.strDisplay[38] = (3.2d * intBAV * 2d / 1023d).ToString();

				long localMakePositive() { long argintPos = (long)Math.Round(Conversion.Val(Module1.strDisplay[38]) - 3.2d); var ret = Module1.MakePositive(ref argintPos); return ret; }

				long localMakePositive1() { long argintPos1 = (long)Math.Round(Conversion.Val(Module1.strDisplay[38]) - 3.2d); var ret = Module1.MakePositive(ref argintPos1); return ret; }

				Module1.strDisplay[39] = Conversion.Int(localMakePositive1() * 100L).ToString();
				if (Conversion.Val(Module1.strDisplay[39]) > 100d)
					Module1.strDisplay[39] = 100.ToString();
				// apco
				if (Module1.strMDL == "BCD396T" | Module1.strMDL == "BCD396XT" | Module1.strMDL == "BCD996XT")
				{
					string argstrCMD14 = "P25";
					strAPCO = Module1.SendCMD(ref argstrCMD14);
					int argintParam26 = 2;
					int argintParam27 = 2;
					Module1.strDisplay[40] = Conversion.Val(Module1.ParaParse(ref strAPCO, ref argintParam27)).ToString(); // apco thres

					int argintParam28 = 3;
					int argintParam29 = 3;
					Module1.strDisplay[41] = Conversion.Val(Module1.ParaParse(ref strAPCO, ref argintParam29)).ToString(); // apco err rate
				}

				// vol and squelch
				Module1.strDisplay[42] = intVol.ToString();
				Module1.strDisplay[43] = intSql.ToString();
				// TGID expander
				if (Strings.Left(Module1.strDisplay[3], 3) == "ID:")
				{
					strBuff = Module1.strRxSta[5];
					if (string.IsNullOrEmpty(strBuff)) // this is because no system name is reported when the tgid isnt active
					{
						strBuff = Module1.strDisplay[2];
					}

					string argstrTGID = Strings.Right(Module1.strDisplay[3], Strings.Len(Module1.strDisplay[3]) - 3);
					Module1.strRxSta[7] = XpandTGID(ref strBuff, ref Module1.strDisplay[3], ref argstrTGID);
					Module1.strDisplay[3] = Module1.strRxSta[7];
				}
			}
			else if (Module1.ScannerModel == "BC246T" | Module1.ScannerModel == "SC230")
			{

				int argintParam30 = 9;
				Module1.strDisplay[18] = Module1.ParaParse(ref strDisp, ref argintParam30); // mute status

				int argintParam31 = 8;
				int argintParam32 = 8;
				Module1.strRxSta[9] = Conversion.Val(Module1.ParaParse(ref strDisp, ref argintParam32)).ToString(); // squelch status
																													// setup logging variable
				Module1.strRxSta[8] = Module1.strDisplay[18];
				int argintParam33 = 3;
				string argstrItem9 = Module1.ParaParse(ref strDisp, ref argintParam33);
				Module1.strDisplay[3] = AsciiOnly(ref argstrItem9);
				// if its muted, then there is no activety to note
				if (Conversion.Val(Module1.strRxSta[8]) == 1d)
				{

					// System.Array.Clear(strRxSta, 0, strRxSta.Length) 'HUH?????????????????????????
				}

				// break the two variables down
				Module1.strDisplay[1] = "";
				int argintParam34 = 1;
				string argstrItem10 = Module1.ParaParse(ref strDisp, ref argintParam34);
				Module1.strDisplay[2] = AsciiOnly(ref argstrItem10);
				int argintParam35 = 5;
				string argintStr = Module1.ParaParse(ref strDisp, ref argintParam35);
				string argintMode = 0.ToString();
				Module1.strDisplay[5] = Trans246(ref argintStr, ref argintMode); // 5
				Module1.strDisplay[4] = "";
				int argintParam36 = 6;
				string argintStr1 = Module1.ParaParse(ref strDisp, ref argintParam36);
				string argintMode1 = 1.ToString();
				Module1.strDisplay[6] = Trans246(ref argintStr1, ref argintMode1);
				if (Strings.Len(Module1.strDisplay[6]) == 1)
					Module1.strDisplay[6] = "";
				if (Strings.Len(Module1.strDisplay[5]) == 1)
					Module1.strDisplay[5] = "";
				Module1.strDisplay[7] = "";
				Module1.strDisplay[8] = ""; // l8 display

				int argintParam37 = 2;
				string argstrItem11 = Module1.ParaParse(ref strDisp, ref argintParam37);
				Module1.strDisplay[9] = AsciiOnly(ref argstrItem11); // l1 mode
				int argintParam38 = 4;
				Module1.strDisplay[10] = Module1.ParaParse(ref strDisp, ref argintParam38);
				Module1.strDisplay[11] = "";
				Module1.strDisplay[12] = "";
				Module1.strDisplay[13] = "";
				Module1.strDisplay[14] = "";
				Module1.strDisplay[15] = "";
				Module1.strDisplay[16] = ""; // l8 mode
				int argintParam39 = 8;
				Module1.strDisplay[17] = Module1.ParaParse(ref strDisp, ref argintParam39); // squelch status
				int argintParam40 = 10;
				Module1.strDisplay[19] = Module1.ParaParse(ref strDisp, ref argintParam40); // battery alert
				Module1.strDisplay[24] = "0"; // display mode
				int argintParam41 = 11;
				Module1.strDisplay[20] = Module1.ParaParse(ref strDisp, ref argintParam41); // wx alert
																							// begin breaking down everything else
																							// Line 1 graphics

				if (Conversions.ToInteger(Module1.strDisplay[2] == "Scan Hold       ") != 0) // hold icon
				{
					Module1.strDisplay[21] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[21] = 0.ToString();
				}
				// SIGNAL STRENTCH
				Module1.strDisplay[29] = 0.ToString();
				// PRIORITY GLOBAL
				int argintParam42 = 5;
				int argintParam43 = 5;
				Module1.strDisplay[32] = Conversion.Val(Strings.Mid(Module1.ParaParse(ref strDisp, ref argintParam43), 13, 1)).ToString();
				int argintParam44 = 6;
				int argintParam45 = 6;
				Module1.strDisplay[28] = Conversion.Val(Strings.Mid(Module1.ParaParse(ref strDisp, ref argintParam45), 16, 1)).ToString();
				int argintParam46 = 6;
				int argintParam47 = 6;
				Module1.strDisplay[27] = Conversion.Val(Strings.Mid(Module1.ParaParse(ref strDisp, ref argintParam47), 15, 1)).ToString();
				// line 3'

				int argintParam48 = 6;
				strBuff = Module1.ParaParse(ref strDisp, ref argintParam48);
				// up arrow
				Module1.strDisplay[22] = 0.ToString();
				// down arrow
				Module1.strDisplay[26] = 0.ToString();
				// line 4'

				int argintParam49 = 8;
				strBuff = Module1.ParaParse(ref strDisp, ref argintParam49);
				// close call
				int argintParam50 = 6;
				int argintParam51 = 6;
				Module1.strDisplay[22] = Conversion.Val(Strings.Mid(Module1.ParaParse(ref strDisp, ref argintParam51), 17, 1)).ToString();

				// att
				int argintParam52 = 5;
				int argintParam53 = 5;
				Module1.strDisplay[23] = Conversion.Val(Strings.Mid(Module1.ParaParse(ref strDisp, ref argintParam53), 12, 1)).ToString();

				// PRIORITY
				Module1.strDisplay[30] = Module1.strDisplay[32];

				if (Strings.InStr(strBuff, "\u009džœš") != 0) // NFM
				{
					Module1.strDisplay[31] = "NFM";
				}
				else if (Strings.InStr(strBuff, "›œš") != 0)  // FM
				{
					Module1.strDisplay[31] = "FM";
				}
				else if (Strings.InStr(strBuff, "˜™š") != 0)  // AM
				{
					Module1.strDisplay[31] = "AM";
				}
				else if (Strings.InStr(strBuff, Conversions.ToString(Strings.Chr(159)) + Strings.Chr(160) + Strings.Chr(156) + Strings.Chr(154)) != 0)  // WFM
				{
					Module1.strDisplay[31] = "WFM";
				}
				else
				{
					Module1.strDisplay[31] = "";
				}
				if (Strings.InStr(strBuff, "‘’\"") != 0) // data skip
				{
					Module1.strDisplay[36] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[36] = 0.ToString();
				}

				// battery stuff

				Module1.strDisplay[38] = (5.22d * intBAV / 255d).ToString();

				long localMakePositive2() { long argintPos2 = (long)Math.Round(Conversions.ToDouble(Module1.strDisplay[38]) - 2.2d); var ret = Module1.MakePositive(ref argintPos2); return ret; }

				long localMakePositive3() { long argintPos3 = (long)Math.Round(Conversions.ToDouble(Module1.strDisplay[38]) - 2.2d); var ret = Module1.MakePositive(ref argintPos3); return ret; }

				Module1.strDisplay[39] = Conversion.Int(localMakePositive3() * 100L).ToString();

				var tmp = Module1.strDisplay;
				long argintPos = Conversions.ToLong(tmp[39]);
				Module1.strDisplay[39] = Module1.MakePositive(ref argintPos).ToString();
				tmp[39] = argintPos.ToString();
				if (Conversion.Val(Module1.strDisplay[39]) > 100d)
					Module1.strDisplay[39] = 100.ToString();
				// apco
				Module1.strDisplay[40] = 0.ToString(); // apco thres
				Module1.strDisplay[41] = 0.ToString(); // apco err rate
													   // vol and squelch
				Module1.strDisplay[42] = intVol.ToString();
				Module1.strDisplay[43] = intSql.ToString();
				// If ActiveTransmission Then 'is there an active channel
				// is it trunked?
				if (Module1.strMDL == "SC230") // GID command not available on SC230
				{
					strGLG = ",,,,,";
				}
				else
				{

					string argstrCMD15 = "GID";
					strGLG = Module1.SendCMD(ref argstrCMD15);
				}
				if (strGLG != ",,,,,")
				{
					int argintParam54 = 2;
					Module1.strRxSta[1] = Module1.ParaParse(ref strGLG, ref argintParam54); // freq/tgid
					Module1.strRxSta[2] = "Auto"; // modmode
					Module1.strRxSta[3] = "0"; // att
					Module1.strRxSta[4] = "0"; // CTCSS
					int argintParam55 = 4;
					Module1.strRxSta[5] = Module1.ParaParse(ref strGLG, ref argintParam55); // system name
					int argintParam56 = 5;
					Module1.strRxSta[6] = Module1.ParaParse(ref strGLG, ref argintParam56); // group name
					int argintParam57 = 6;
					Module1.strRxSta[7] = Module1.ParaParse(ref strGLG, ref argintParam57); // channel name
					if (string.IsNullOrEmpty(Module1.strRxSta[5]))
						Module1.strRxSta[5] = Module1.strDisplay[2];
					// TGID expansion
					// strRxSta(7) = XpandTGID(strRxSta(5), strRxSta(7), strRxSta(1))
					Module1.strDisplay[3] = Module1.strRxSta[7];
				}
				else // conventional system
				{
					string argstrCMD16 = "WIN";
					strWin = Module1.SendCMD(ref argstrCMD16);
					int argintParam58 = 2;
					double argdblFreq1 = Conversion.Val(Module1.ParaParse(ref strWin, ref argintParam58)) / 10000d;
					Module1.strRxSta[1] = Module1.FormatFreq(ref argdblFreq1); // & "MHz"
					Module1.strRxSta[2] = "Auto"; // modmode
					Module1.strRxSta[3] = "0"; // att
					Module1.strRxSta[4] = "0"; // CTCSS
					Module1.strRxSta[5] = "Conventional"; // system name
					Module1.strRxSta[6] = "Group"; // group name
					Module1.strRxSta[7] = Module1.strDisplay[3];
				} // freq/tgid 'freq/tgid 'channel name
			}
			// Else

			// System.Array.Clear(strRxSta, 0, strRxSta.Length)
			// End If

			// '//////END 246 / 230
			// ElseIf strMDL = "BCD996T" Or strMDL = "BCT15" Or strMDL = "UBCD996T" Or strMDL = "UBCT15" Or strMDL = "BCD996XT" Or strMDL = "BCT15X" Then

			else if (!isHandHeld)
			{
				string argstrCMD17 = "STS";
				strDisp = Module1.SendCMD(ref argstrCMD17);

				string argstrCMD18 = "GLG";
				strGLG = Module1.SendCMD(ref argstrCMD18);
				// break the two variables down
				int argintParam59 = 2;
				string argstrItem12 = Module1.ParaParse(ref strDisp, ref argintParam59);
				Module1.strDisplay[1] = AsciiOnly(ref argstrItem12); // l1 display
				int argintParam60 = 4;
				string argstrItem13 = Module1.ParaParse(ref strDisp, ref argintParam60);
				Module1.strDisplay[2] = AsciiOnly(ref argstrItem13); // l2 disp
				int argintParam61 = 6;
				string argstrItem14 = Module1.ParaParse(ref strDisp, ref argintParam61);
				Module1.strDisplay[3] = AsciiOnly(ref argstrItem14); // 3
				int argintParam62 = 8;
				Module1.strDisplay[4] = Module1.ParaParse(ref strDisp, ref argintParam62); // 4
				int argintParam63 = 10;
				string argstrItem15 = Module1.ParaParse(ref strDisp, ref argintParam63);
				Module1.strDisplay[5] = AsciiOnly(ref argstrItem15); // 5
				int argintParam64 = 12;
				string argstrItem16 = Module1.ParaParse(ref strDisp, ref argintParam64);
				Module1.strDisplay[6] = AsciiOnly(ref argstrItem16);
				if (Strings.Len(Module1.strDisplay[6]) == 1)
					Module1.strDisplay[6] = "";
				if (Strings.Len(Module1.strDisplay[5]) == 1)
					Module1.strDisplay[5] = "";

				int argintParam65 = 14;
				string argstrItem17 = Module1.ParaParse(ref strDisp, ref argintParam65);
				Module1.strDisplay[7] = AsciiOnly(ref argstrItem17);

				int argintParam66 = 16;
				string argstrItem18 = Module1.ParaParse(ref strDisp, ref argintParam66);
				Module1.strDisplay[8] = AsciiOnly(ref argstrItem18); // l8 display\
																	 // MAKE SOME PRETTY GRAPHICS FOR TRUNKED SYSTEMS
				if (Strings.Len(Module1.strDisplay[4]) == 16)
				{
					Module1.strDisplay[4] = Strings.Replace(Module1.strDisplay[4], Conversions.ToString(Strings.Chr(180)), "_");
					Module1.strDisplay[4] = Strings.Replace(Module1.strDisplay[4], Conversions.ToString(Strings.Chr(174)), "+");
					Module1.strDisplay[4] = Strings.Replace(Module1.strDisplay[4], "?", "_");
				}
				// detect crypto use
				if (Strings.InStr(Module1.strDisplay[4], "ENC") != 0) // crypto on
				{
					Module1.strDisplay[44] = "1";
				}
				else
				{
					Module1.strDisplay[44] = "0";
				}

				Module1.strDisplay[4] = AsciiOnly(ref Module1.strDisplay[4]);
				int argintParam67 = 3;
				string argstrItem19 = Module1.ParaParse(ref strDisp, ref argintParam67);
				Module1.strDisplay[9] = AsciiOnly(ref argstrItem19); // l1 mode
				int argintParam68 = 5;
				Module1.strDisplay[10] = Module1.ParaParse(ref strDisp, ref argintParam68);
				int argintParam69 = 7;
				Module1.strDisplay[11] = Module1.ParaParse(ref strDisp, ref argintParam69);
				int argintParam70 = 9;
				Module1.strDisplay[12] = Module1.ParaParse(ref strDisp, ref argintParam70);
				int argintParam71 = 11;
				Module1.strDisplay[13] = Module1.ParaParse(ref strDisp, ref argintParam71);
				Module1.strRxSta[13] = Module1.strDisplay[13]; // NAC
				int argintParam72 = 13;
				Module1.strDisplay[14] = Module1.ParaParse(ref strDisp, ref argintParam72);
				int argintParam73 = 15;
				Module1.strDisplay[15] = Module1.ParaParse(ref strDisp, ref argintParam73); // ?
				int argintParam74 = 17;
				Module1.strDisplay[16] = Module1.ParaParse(ref strDisp, ref argintParam74); // l8 mode
				int argintParam75 = 14;
				Module1.strDisplay[17] = Module1.ParaParse(ref strDisp, ref argintParam75); // squelch status
				int argintParam76 = 15;
				Module1.strDisplay[18] = Module1.ParaParse(ref strDisp, ref argintParam76); // 
				Module1.strDisplay[19] = 0.ToString(); // battery alert
				int argintParam77 = 1;
				Module1.strDisplay[24] = Module1.ParaParse(ref strDisp, ref argintParam77); // display mode
				int argintParam78 = 17;
				Module1.strDisplay[20] = Module1.ParaParse(ref strDisp, ref argintParam78); // wx alert
																							// begin breaking down everything else
																							// Line 1 graphics
				Module1.strRxSta[8] = Module1.strDisplay[18]; // mute status
				int argintParam79 = 2;
				strBuff = Module1.ParaParse(ref strDisp, ref argintParam79);
				if (Strings.InStr(strBuff, "\u008dŽ\u008f\u0090") != 0) // hold icon
				{
					Module1.strDisplay[21] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[21] = 0.ToString();
				}
				// SIGNAL STRENTCH

				int argintParam80 = 20;
				int argintParam81 = 20;
				Module1.strDisplay[29] = Conversion.Val(Module1.ParaParse(ref strDisp, ref argintParam81)).ToString();
				// LEDs

				int argintParam82 = 19;
				if (Module1.ParaParse(ref strDisp, ref argintParam82) == "1") // alert LED
				{
					Module1.strDisplay[46] = "1";
				}
				else
				{
					Module1.strDisplay[46] = "0";
				}

				int argintParam83 = 18;
				if (Module1.ParaParse(ref strDisp, ref argintParam83) == "1") // Close Call LED
				{
					Module1.strDisplay[45] = "1";
				}
				else
				{
					Module1.strDisplay[45] = "0";
				}
				if (Strings.InStr(strBuff, "¡¢") != 0) // PRIORITY GLOBAL
				{
					Module1.strDisplay[32] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[32] = 0.ToString();
				}
				// function key
				if (Strings.InStr(strBuff, "‹") != 0)
				{
					Module1.strDisplay[28] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[28] = 0.ToString();
				}
				if (Strings.InStr(strBuff, "•–—") != 0) // l/O
				{
					Module1.strDisplay[27] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[27] = 0.ToString();
				}
				// line 3'

				int argintParam84 = 6;
				strBuff = Module1.ParaParse(ref strDisp, ref argintParam84);
				if (Strings.InStr(strBuff, Conversions.ToString(Strings.Chr(129))) != 0) // up arrow
				{
					Module1.strDisplay[25] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[25] = 0.ToString();
				}
				if (Strings.InStr(strBuff, Conversions.ToString(Strings.Chr(130))) != 0) // down arrow
				{
					Module1.strDisplay[26] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[26] = 0.ToString();
				}
				// line 4'

				int argintParam85 = 8;
				strBuff = Module1.ParaParse(ref strDisp, ref argintParam85);
				if (Strings.InStr(strBuff, Conversions.ToString(Strings.Chr(135)) + Strings.Chr(136)) != 0) // close call
				{
					Module1.strDisplay[22] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[22] = 0.ToString();
				}
				if (Strings.InStr(strBuff, "£¤¥") != 0) // att
				{
					Module1.strDisplay[23] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[23] = 0.ToString();
				}
				if (Strings.InStr(strBuff, Conversions.ToString(Strings.Chr(161)) + Strings.Chr(162)) != 0) // PRIORITY
				{
					Module1.strDisplay[30] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[30] = 0.ToString();
				}
				if (Strings.InStr(strBuff, "£¤¥") != 0) // att
				{
					Module1.strDisplay[23] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[23] = 0.ToString();
				}
				if (Strings.InStr(strBuff, "\u009džœš") != 0) // NFM
				{
					Module1.strDisplay[31] = "NFM";
				}
				else if (Strings.InStr(strBuff, "›œš") != 0)  // FM
				{
					Module1.strDisplay[31] = "FM";
				}
				else if (Strings.InStr(strBuff, "˜™š") != 0)  // AM
				{
					Module1.strDisplay[31] = "AM";
				}
				else if (Strings.InStr(strBuff, Conversions.ToString(Strings.Chr(159)) + Strings.Chr(160) + Strings.Chr(156) + Strings.Chr(154)) != 0)  // WFM
				{
					Module1.strDisplay[31] = "WFM";
				}
				else
				{
					Module1.strDisplay[31] = "";
				}
				if (Strings.InStr(strBuff, "‘’\"") != 0) // data skip
				{
					Module1.strDisplay[36] = 1.ToString();
				}
				else
				{
					Module1.strDisplay[36] = 0.ToString();
				}
				// setup GLG status variable
				for (intCnt = 1; intCnt <= 7; intCnt++)
					Module1.strRxSta[intCnt] = Module1.ParaParse(ref strGLG, ref intCnt);

				int argintParam86 = 9;
				Module1.strRxSta[9] = Module1.ParaParse(ref strGLG, ref argintParam86);
				// NAC 
				if (blnNAC)
				{
					int argintParam87 = 12;
					Module1.strRxSta[10] = Module1.ParaParse(ref strGLG, ref argintParam87);
				}
				if (Conversion.Val(Module1.strRxSta[9]) == 1d)
				{

					// System.Array.Clear(strRxSta, 0, strRxSta.Length)
				}
				if (Strings.Len(strGLG) > 8)
				{
					strWin = strWin;
				}

				// battery stuff
				Module1.strDisplay[38] = 12.ToString();
				Module1.strDisplay[39] = 100.ToString();
				// apco
				if (Strings.InStr(Module1.strMDL, "996") != 0 & Module1.strDisplay[18] == "0")
				{

					string argstrCMD19 = "P25";
					strAPCO = Module1.SendCMD(ref argstrCMD19);
					int argintParam88 = 2;
					int argintParam89 = 2;
					Module1.strDisplay[40] = Conversion.Val(Module1.ParaParse(ref strAPCO, ref argintParam89)).ToString(); // apco thres
					int argintParam90 = 3;
					int argintParam91 = 3;
					Module1.strDisplay[41] = Conversion.Val(Module1.ParaParse(ref strAPCO, ref argintParam91)).ToString(); // apco err rate
				}
				else
				{
					Module1.strDisplay[40] = 0.ToString();
					Module1.strDisplay[41] = 0.ToString();
				}

				// vol and squelch
				Module1.strDisplay[42] = intVol.ToString();
				Module1.strDisplay[43] = intSql.ToString();

			}
			// //////////////// END 996T TEXT PROCESSING ////////////////////////////////
			if ((Module1.strRxSta[8] ?? "") == MuteInactive & (Module1.strDisplay[17] ?? "") == SqlOpen)
			{
				ActiveTransmission = true;
				LastSqlState = true;
				// is there a tone active? if there record it for search
				if (Module1.strRxSta[4] != "0" & !string.IsNullOrEmpty(Module1.strRxSta[4]))
				{
					LastCTCSSFound = Module1.strRxSta[4];
				}
			}
			else
			{
				ActiveTransmission = false;
				// If the squelch has now turned off, then reset the recording timeout/counter
				bRecTimeout = false;
				LastSqlState = false;
				sngScanTime = 0f;

			}

			// TGID expander
			if (Conversion.Val(Module1.strRxSta[1]) > 0d & Conversion.Val(Module1.strRxSta[1]) < 1d)
			{
				strBuff = (Conversion.Val(strBuff) * 10000d).ToString();
			}
			if (Strings.Left(Module1.strDisplay[3], 3) == "ID:" & string.IsNullOrEmpty(Module1.strRxSta[6]) & 1 == 0)
			{
				strBuff = Module1.strRxSta[5];
				if (string.IsNullOrEmpty(strBuff)) // this is because no system name is reported when the tgid isnt active
				{
					strBuff = Module1.strDisplay[2];
				}

				string argstrTGID1 = Strings.Right(Module1.strDisplay[3], Strings.Len(Module1.strDisplay[3]) - 3);
				Module1.strRxSta[7] = XpandTGID(ref strBuff, ref Module1.strDisplay[3], ref argstrTGID1);
				Module1.strDisplay[3] = Module1.strRxSta[7];
			}

			// Negative delay
			tmrNegDelay.Enabled = blnNegDelay;

			// Finally all the recording stuff
			// Is there already a recording in progress? should we stop?

			// This is used to add some hang time before ending the file and starting another one
			if (!ActiveTransmission)
			{
				CycleCntRst += 1;
			}
			else
			{
				CycleCntRst = 0;
			}
			if (CycleCntRst == 11)
				CycleCntRst = 0;

			// Do some cleanup for unknown ID
			if (string.IsNullOrEmpty(Module1.strRxSta[7]) & ActiveTransmission)
			{
				Module1.strRxSta[7] = "ID:" + Module1.strRxSta[1];
			}



			if (Module1.blnEnableLog == true)        // Radio logging
			{
				if (string.IsNullOrEmpty(Module1.strRxSta[9]))
				{
					GotID = false;
				}

				// Hack for CTCSS tone, if nothing then put in a 0, or else the radio puts in a 0 by itself later
				if (string.IsNullOrEmpty(Module1.strRxSta[4]) | string.IsNullOrEmpty(Module1.strRxSta[4]))
				{
					Module1.strRxSta[4] = "0";
				}
				string sName;
				if (Strings.InStr(Module1.strDisplay[3], "UID:") != 0)
				{

					if (Strings.InStr(Module1.strDisplay[3], "UID:") != 0 & GotID == false & !string.IsNullOrEmpty(Module1.strRxSta[5])) // a radio ID is found, process it
					{
						strBuff = Strings.Replace(Module1.strDisplay[3], "UID:", null);
						strBuff = Strings.Trim(strBuff);
						Module1.strRxSta[11] = strBuff;
						GotID = true;
						My.MyProject.Forms.frmLog.LogRadioID(strBuff, Module1.strRxSta[1], Module1.strRxSta[5], Module1.strRxSta[6], Module1.strRxSta[7]);
					}
					sName = Module1.strDisplay[3];
				}

				else
				{

					if (Strings.InStr(Module1.strDisplay[4], "UID:") != 0 & GotID == false & !string.IsNullOrEmpty(Module1.strRxSta[5])) // a radio ID is found, process it
					{
						strBuff = Strings.Replace(Module1.strDisplay[4], "UID:", null);
						strBuff = Strings.Trim(strBuff);
						Module1.strRxSta[11] = strBuff;
						GotID = true;
						My.MyProject.Forms.frmLog.LogRadioID(strBuff, Module1.strRxSta[1], Module1.strRxSta[5], Module1.strRxSta[6], Module1.strRxSta[7]);

					}
					sName = Module1.strDisplay[3];
				}


				// make sure transmission is active, state hasnt change, and channel data is available
				string VoiceFileName = My.MyProject.Forms.frmRecord.FinalMP3Name;
				if (ActiveTransmission & !LastActiveTrans & !string.IsNullOrEmpty(Module1.strRxSta[1]))
				{
					// A new transmission has started since last time, so add a new line
					bool argStartNew = true;
					UpdateLog(sName, ref argStartNew);
					LastActiveTrans = true;
				}
				else if (!ActiveTransmission & LastActiveTrans)
				{
					// The transmission has ended, so close up the last log entry
					Module1.strRxSta[4] = LastCTCSSFound;
					LastActiveTrans = false;
					LastCTCSSFound = "0";
				}

			}


			// ''''''''''''''recording FILE CONTROL
			if (My.MyProject.Forms.frmRecord.waveInStream is not null & !ActiveTransmission & CycleCntRst >= My.MyProject.Forms.frmRecord.iHangTime)
			{
				// If there is a recording in process,, AND they have stopped talking, and we have exceeded the hang time, end the file
				// End the recording, and start a new file
				My.MyProject.Forms.frmRecord.StopRec();
				Module1.strRecLog[Module1.intLogPos, 15] = My.MyProject.Forms.frmRecord.FinalMP3Name;
				bool argStartNew1 = false;
				UpdateLog(null, ref argStartNew1);
				My.MyProject.Forms.frmRecord.FinalMP3Name = null;
			}
			// Should we start recording a new file?
			else if (My.MyProject.Forms.frmRecord.waveInStream is null & ActiveTransmission & !bRecTimeout & Interaction.GetSetting("FreeSCAN", "Settings", "RecOn") == "1")
			{

				// Validate the recording device still exists
				intCnt = My.MyProject.Forms.frmRecord.GetMaxDevID();

				if (My.MyProject.Forms.frmRecord.RecDevID > intCnt) // if the device doesn't exist anymore, abort recording
				{
					My.MyProject.Forms.frmRecord.DisableRec();
					Interaction.MsgBox("FreeSCAN has disabled recording due to the sound device no longer being available.", MsgBoxStyle.Exclamation);
					return;
				}
				NumHits += 1L;
				Module1.LastWavMade = Path.GetTempFileName();
				My.MyProject.Forms.frmRecord.StartRec(Module1.LastWavMade, My.MyProject.Forms.frmRecord.RecDevID);
				if (My.MyProject.Forms.frmRecord.FinalMP3Name == null)
				{
					My.MyProject.Forms.frmRecord.FinalMP3Name = My.MyProject.Forms.frmRecord.GenFileName();
				}
			}


			// Automatic logging
			// This automatically clears & writes the log
			// Conditions: 23:59 Local time, log save date not the same, logging auto save selected on
			if (My.MyProject.Forms.frmLog.SaveClearAtMidnightToolStripMenuItem.Checked & Strings.Format(DateTime.Now, "HH:m") == "23:59" & (sLogSaveDate ?? "") != (Strings.Format(DateTime.Now, "M/d/yy") ?? ""))
			{
				// Save the log file and clear it
				sLogSaveDate = Strings.Format(DateTime.Now, "M/d/yy");
				My.MyProject.Forms.frmLog.SaveFileDialog2.FileName = GenLogFileName();

				My.MyProject.Forms.frmLog.SaveFileDialog2_FileOk(null, null);
				ClearLog();
				My.MyProject.Forms.frmLog.RadioID = new string[2, 8];
				My.MyProject.Forms.frmLog.SaveFileDialog2.FileName = null;
				My.MyProject.Forms.frmLog.Text = My.MyProject.Forms.frmLog.sDefaultCaption;
			}



			// ///// SPEECH SYNTEHSIS STUFF
			if ((LastTag ?? "") != (Module1.strRxSta[7] ?? "") & !string.IsNullOrEmpty(Module1.strRxSta[7]) & ActiveTransmission & chkSpeech.Checked)
			{
				var t = new System.Threading.Thread((_) => this.SpeechSynth());
				LastTag = Module1.strRxSta[7];
				t.Start();


			}
			DrawDisplay();

		}
		public void SpeechSynth(string toSay)
		{
			if (VoiceOutput.State == SynthesizerState.Speaking)
			{
				return;
			}
			VoiceOutput.SetOutputToDefaultAudioDevice();

			VoiceOutput.Rate = 2;
			VoiceOutput.Speak(LastTag);

		}
		public string GenLogFileName()
		{
			string GenLogFileNameRet = default;
			// This generates a log file name ready to be fed back to saving it to disk
			try
			{
				string sBuff1;
				int intCnt = 0;
				string sDirName = @"\";
				string sDate = Strings.Format(DateTime.Now, "d");
				bool bFailDir = false;
				string RecDirName = Interaction.GetSetting("FreeSCAN", "Settings", "LogFileDir", Environment.GetFolderPath(Environment.SpecialFolder.Personal));
				string sFileName = Interaction.GetSetting("FreeSCAN", "Settings", "RecFile", My.MyProject.Forms.frmRecord.RecDefaultName);
				string sCleanDate = Strings.Format(DateTime.Now, "Short Date");

				sDate = Strings.Replace(sDate, "/", "-");
				sDirName += sDate;

				sCleanDate = Module1.MakeItKosherFileName(sCleanDate, false);
				// See if the date is specified, otherwise add it
				if (Strings.InStr(sFileName, "%date%", CompareMethod.Text) == 0)
				{
					sFileName += " " + sCleanDate;
				}


				sFileName = Strings.Replace(sFileName, "%system%", null, Compare: CompareMethod.Text);
				sFileName = Strings.Replace(sFileName, "%site%", null, Compare: CompareMethod.Text);
				sFileName = Strings.Replace(sFileName, "%name%", null, Compare: CompareMethod.Text);
				sFileName = Strings.Replace(sFileName, "%chan%", null, Compare: CompareMethod.Text);
				sFileName = Strings.Replace(sFileName, "%date%", sCleanDate, Compare: CompareMethod.Text);
				sFileName = Strings.Replace(sFileName, "%time%", Strings.Format(DateTime.Now, "HH-mm"), Compare: CompareMethod.Text);
				sFileName = Strings.Replace(sFileName, "%hit%", null, Compare: CompareMethod.Text);
				sFileName = Strings.Replace(sFileName, "%nac%", null, Compare: CompareMethod.Text);
				sFileName = Strings.Replace(sFileName, "%uid%", null, Compare: CompareMethod.Text);
				sFileName = Strings.Replace(sFileName, "%rssi%", null, Compare: CompareMethod.Text);

				sFileName = Module1.MakeItKosherFileName(sFileName, false);

				sFileName = "FreeSCAN Autosave Log - " + sCleanDate;
				sFileName = RecDirName + @"\" + sFileName;
				// Finally, make sure this file doesn't already exist
				string argFname = sFileName + DefaultLogExt;
				string argFname1 = sFileName + DefaultLogExt;
				if (Module1.FileExists(ref argFname1))
				{
					// Add a numerical notation to the file
					sBuff1 = sFileName + " (" + intCnt.ToString() + ")";
					bool localFileExists() { string argFname = sBuff1 + DefaultLogExt; string argFname1 = sBuff1 + DefaultLogExt; var ret = Module1.FileExists(ref argFname1); return ret; }

					while (!(localFileExists() == false | intCnt == 9999))
					{
						sBuff1 = sFileName + " (" + intCnt.ToString() + ")";
						intCnt += 1;
					}
					sFileName = sBuff1;
				}
				sFileName += DefaultLogExt;
				GenLogFileNameRet = sFileName;
			}
			catch (Exception ex)
			{
				My.MyProject.Forms.frmLog.SaveClearAtMidnightToolStripMenuItem.Checked = false;
				GenLogFileNameRet = null;
				Interaction.MsgBox("Unable to autosave log. " + ex.Message, Constants.vbCritical);
			}

			return GenLogFileNameRet;
		}

		public void UpdateLog(string RadioID, ref bool StartNew)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 74424


							Input:
							On Error Resume Next

							 */
			int intCnt;

			string strBuff;
			bool blnDateStamp;
			DateTime datStart, datEnd;

			if (!StartNew)
			{
				// write the termination time/date of the last entry, we have been called to terminate the last one
				if (Module1.intLogPos != 0 & intLastRecID != Module1.intLogPos)
				{
					datEnd = DateAndTime.TimeOfDay;
					datStart = Conversions.ToDate(Module1.strRecLog[Module1.intLogPos, 8]);
					strBuff = Strings.Format(DateTime.FromOADate(datEnd.ToOADate() - datStart.ToOADate()), "HH:mm:ss");
					Module1.strRecLog[Module1.intLogPos, 10] = strBuff;
					// get the ctccss tone as well
					Module1.strRecLog[Module1.intLogPos, 4] = Module1.strRxSta[4];
					intLastRecID = Module1.intLogPos;
					int argintRow = Module1.intLogPos;
					My.MyProject.Forms.frmLog.DrawGridRow(ref argintRow);


				}
			}
			else if (StartNew) // add it to the log
			{
				AddToLog();
				blnDateStamp = false;
				int argintRow1 = Module1.intLogPos;
				My.MyProject.Forms.frmLog.DrawGridRow(ref argintRow1);
			}
		}
		public void AddToLog()
		{
			int intParam, intBuff, intCnt, intNumRec;
			var strTemp = new string[2, 2];
			if (Module1.blnDebug == false)
				;
			// adds a new entry to the log
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 76044


							Input:
							On Error Resume Next

							 */
			Module1.intLogPos += 1;
			if (Module1.intLogPos >= 31800)
			{

				Module1.intLogPos = 1;
			}
			intBuff = Information.UBound(Module1.strRecLog);
			if (intBuff <= Module1.intLogPos) // expand the variable
			{
				// redim preserve cannot be used on multi dimensional arrays
				strTemp = new string[intBuff + 1, 16];
				var loopTo = intBuff;
				for (intCnt = 0; intCnt <= loopTo; intCnt++)
				{
					for (intParam = 0; intParam <= Module1.MaxRecLogFields; intParam++)
						strTemp[intCnt, intParam] = Module1.strRecLog[intCnt, intParam];
				}
				Module1.strRecLog = new string[intBuff + 1000 + 1, 16];
				var loopTo1 = intBuff;
				for (intCnt = 0; intCnt <= loopTo1; intCnt++)
				{
					for (intParam = 0; intParam <= Module1.MaxRecLogFields; intParam++)
						Module1.strRecLog[intCnt, intParam] = strTemp[intCnt, intParam];
				}
			}
			for (intBuff = 1; intBuff <= 7; intBuff++)
				Module1.strRecLog[Module1.intLogPos, intBuff] = Module1.strRxSta[intBuff];
			Module1.strRecLog[Module1.intLogPos, 8] = Conversions.ToString(DateAndTime.TimeOfDay);
			Module1.strRecLog[Module1.intLogPos, 9] = Conversions.ToString(DateTime.Today);
			Module1.strRecLog[Module1.intLogPos, 13] = Module1.strRxSta[10]; // nac
			Module1.strRecLog[Module1.intLogPos, 14] = Module1.strRxSta[11]; // Radio ID
			Module1.strRxSta[11] = null;
			if (Conversion.Val(Module1.strDisplay[49]) > 0d) // rssi
			{
				Module1.strRecLog[Module1.intLogPos, 12] = Module1.strDisplay[49];
			}
			else
			{
				Module1.strRecLog[Module1.intLogPos, 12] = Module1.strDisplay[29];
			}
			Module1.strRecLog[Module1.intLogPos, 11] = DateAndTime.DateDiff(DateInterval.Second, DateAndTime.DateSerial(1970, 1, 1), DateTime.Now).ToString(); // save unix time for easy processing

		}

		public string Trans246(ref string intStr, ref string intMode)
		{
			string Trans246Ret = default;
			// Convert Icon Mode 1 from a 246 into a text string
			string strBuff;
			bool BlinkOn;
			int intCnt;
			strBuff = null;
			if (intCycle / 2d == Conversion.Int(intCycle / 2d))
			{
				BlinkOn = true;
			}
			else
			{
				BlinkOn = false;
			}
			if (Strings.Len(intStr) == 15)
			{

				if (Strings.Left(intStr, 1) == "1")
				{

					if (Conversions.ToDouble(intMode) == 0d)
					{
						strBuff = strBuff + "S0:";
					}
					else
					{
						strBuff = strBuff + "G0:";
					}
				}
				for (intCnt = 1; intCnt <= 10; intCnt++)
				{

					if (Strings.Mid(intStr, intCnt + 1, 1) == "1")
					{
						if (intCnt != 10)
						{
							strBuff = strBuff + intCnt;
						}
						else
						{
							strBuff = strBuff + "0";
						}
					}

					else if (Strings.Mid(intStr, intCnt, 1) == "2")
					{
						if (BlinkOn == true)
						{
							if (intCnt != 10)
							{
								strBuff = strBuff + intCnt;
							}
							else
							{
								strBuff = strBuff + "0";
							}
						}
						else
						{
							strBuff = strBuff + "-";
						}
					}
					else
					{
						strBuff = strBuff + "-";
					}
				}
			}
			else if (Strings.Len(intStr) == 17)
			{

				if (Strings.Left(intStr, 1) == "1")
				{
					strBuff = strBuff + "G0:";
				}
				for (intCnt = 1; intCnt <= 10; intCnt++)
				{

					if (Strings.Mid(intStr, intCnt + 1, 1) == "1")
					{
						if (intCnt != 10)
						{
							strBuff = strBuff + intCnt;
						}
						else
						{
							strBuff = strBuff + "0";
						}
					}

					else if (Strings.Mid(intStr, intCnt, 1) == "2")
					{
						if (BlinkOn == true)
						{
							if (intCnt != 10)
							{
								strBuff = strBuff + intCnt;
							}
							else
							{
								strBuff = strBuff + "0";
							}
						}
						else
						{
							strBuff = strBuff + "-";
						}
					}
					else
					{
						strBuff = strBuff + "-";
					}
				}
			}
			else
			{

				strBuff = "";
			}

			Trans246Ret = strBuff;
			return Trans246Ret;
		}
		public string XpandTGID(ref string strSysname, ref string strTGIDName, ref string strTGID)
		{
			string XpandTGIDRet = default;
			// Takes in current system name, group name, tgid name, and tgid
			// does a lookup in memory of the tgid name and returns whats stored in memory
			// if available
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 82092


							Input:
							On Error Resume Next

							 */
			int intGrp, intSys, intTGID;
			string strMemName;
			string strBuff1, strBuff, strbuff2;
			bool blnFound;
			int intCnt;
			int intGrpCnt;

			strSysname = Strings.Trim(strSysname);


			strTGIDName = Strings.Trim(strTGIDName);

			strTGID = Strings.Trim(strTGID);
			blnFound = false;
			// now that we have the group ID's , we need to search each one to find the appropiate TGiD, if its there
			intTGID = (int)Math.Round(Conversion.Val(strTGIDidx[0, 0]));

			if (intTGID > 0 & !string.IsNullOrEmpty(strTGID))
			{

				var loopTo = intTGID;
				for (intCnt = 1; intCnt <= loopTo; intCnt++)
				{
					strBuff = Strings.UCase(strTGIDidx[intCnt, 0]);


					if ((strBuff ?? "") == (Strings.UCase(strSysname) ?? "") & (strTGIDidx[intCnt, 1] ?? "") == (strTGID ?? ""))
					{
						// If strTGIDidx(intCnt, 1) = strTGID Then
						XpandTGIDRet = strTGIDidx[intCnt, 2];
						return XpandTGIDRet;
					}
				}
			}
			// no tgid could be found

			if (string.IsNullOrEmpty(strTGIDName))
			{


				XpandTGIDRet = "ID:" + strTGID;
			}
			else
			{


				XpandTGIDRet = strTGIDName;
			}

			return XpandTGIDRet;
		}


		private void tmrNegDelay_Tick(object eventSender, EventArgs eventArgs)
		{
			// this is the time to make negative delay work
			if (Timer_Renamed.Enabled == false)
			{
				tmrNegDelay.Enabled = false;
				return;
			}
			if (My.MyProject.Forms.Form1.msc.IsOpen == false)
			{
				return;
			}
			// This disable negative delay if we are on hold
			if (Module1.strDisplay[21] == "1")
			{
				sngScanTime = 0f;
				return;
			}
			sngScanTime = (float)(sngScanTime + tmrNegDelay.Interval / 1000d);
			if (sngScanTime >= sngMaxScanTime & sngScanTime > 1f)
			{
				sngScanTime = 0f;
				Module1.strUserCMD = "KEY,>,P";
			}
		}

		private void cmdShowRec_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.frmRecord.SetupRec();
			My.MyProject.Forms.frmRecord.Visible = true;
		}

		private void chkServer_CheckedChanged(object sender, EventArgs e)
		{

		}

		private void Button1_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.networkserver.Visible = true;
		}
	}
}