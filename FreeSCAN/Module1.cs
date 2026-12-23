using System;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	static class Module1
	{
		public static int lngChanSys, lngChanGroup;
		public const short SWP_NOMOVE = 2;
		public static bool blnDebug = false;
		public const short SWP_NOSIZE = 1;
		public const short HWND_TOPMOST = -1;
		public const short HWND_NOTOPMOST = -2;
		public const short FLOAT = 1;
		public const short SINK = 0;
		[DllImport("user32")]
		public static extern void SetWindowPos(int hwnd, int hWndInsertAfter, int x, int y, int cX, int cY, short wFlags);
		public const int MaxChanCopy = 2000; // maximum number of channels that can be copied into the buffer
		public const string strCurrVer = ".7BCD996T"; // files without this header are considerd incompatible
		public const int MaxSystems = 700;
		public static string[,] lstArray = new string[701, 2];
		public const int MaxGroups = 277;

		public const short SW_SHOW = 1;
		public const short MaxFavs = 100; // Maximum number of favourites
		[DllImport("shell32.dll", EntryPoint = "ShellExecuteA")]
		public static extern int ShellExecute(int hwnd, string lpOperation, string lpFile, string lpParameters, string lpDirectory, short nShowCmd);
		public const int MaxTrunkFreq = 6000;
		public const int MaxSearchLockout = 500;
		public const int MaxSetting = 62; // changing this will destroy compatibility with existing files
		public const short MaxScannerTrnChan = 500; // maximum number of channels in a trunked group
		public const int MaxTgidChan = 500;
		public const int MaxChanSetting = 30;  // Do not change!
		public const string strProgTitle = "FreeSCAN 2.19-beta1";
		public const int MaxRadioSetting = 200; // Do not change!
		public const int BuildNum = 1052; // set for version 2/19 beta1
		public const int NumPrefs = 3;
		public const string APCOMode = "AUTO";
		public const string APCOThreshold = "8";
		public const int MaxRecLogFields = 15;
		public const string SupportedScanners = "SC230, BC246T, UBC3500XLT, UBC800XLT, BR330T, BCD396T, BC346XT, BC346XTC, BCD396XT, BCT15X, BCD996XT, BCT15, BCD996P2, BCD325P2, and BCD996T";
		public const int RRUSAIndex = 221;
		public const int RRCANIndex = 37;

		public static string[] strPrefs;
		// create variable arrays
		public static string[,] StepSize = new string[11, 2]; // Step size for searching, Text description)
		public static string[,] StepSizeFull = new string[21, 2]; // Step size for searching, Text description)
		public static string[] CTCSS = new string[241];
		public static string[,] strFavs = new string[(MaxFavs + 1), 11]; // Favourites array
		public static string[] ModMode = new string[11];
		// these are used for download systems
		public static float intGroupsFound, intSitesFound, intChannelsFound;
		public static float sngErr;
		public static int intChnSkip;
		public static bool blnAbortOp;
		public static string[,] BandSet = new string[31, 2]; // current band settings, 0=step direct, 1=modulation direct
		public static string[,] BandData = new string[31, 5]; // default band settings, 0=low edge, 1=up edge, 2=mode, 3=step, 4=remark
		public static int ChosenSysType;
		public static string[,] SysType = new string[21, 2];
		public static int intRestartCount; // how many times comms restarted on its own in a row
		public static string[] strMcpStep = new string[32]; // restep for rebanding numeric direct
															// radioreference stuff
		public static FreeSCAN.authInfo varAuthInfo = new FreeSCAN.authInfo();
		// Build Memory Array
		public static string[] RadioSetting = new string[201];
		public static int intLastChan;
		public static string[,] CustSearch = new string[11, 17];
		public static string[,,,] varSite = new string[701, 278, 1, 63]; // Site#,group#,unused,setting
		public static string[,] ChanInfo = new string[2, 31];
		public static int intCurrentGroup, intCurrentSys, intCurrentChannel;
		public static string[,] strTrunkFreq = new string[6001, 11]; // 0=freq,1=LCN,2=ChanID,3=L/O on or off
		public static string strCurrFile; // current file that is open
		public static bool blnNoWarn;
		public static bool blnFileSaved;
		public static string[,] ChanCopy = new string[2, 2]; // buffer for copying/pasting channels
		public static string[,] strSysCopy = new string[278, 63]; // another part of the clipboard
		public static bool blnChgSaved;
		public static string[,] SiteType = new string[19, 2];
		public static string[] strServiceSearch = new string[26];
		public static string[] strSearchLockout = new string[501];
		public static string[,] strSS = new string[16, 9]; // service search
		public static string[,] strSSXT = new string[16, 9]; // service search extension variable
		public static int[] ChanDup;
		public static string[,] ChanShadow = new string[2, 31];
		public static string strCurOp; // current operation being done by d/l or u/l routine
		public static int[] intIOState = new int[2]; // used for IO graphic function
		public static bool DownloadCarefully = true;
		public static string[] CBPData = new string[10]; // Custom Band Plan data for custom search
														 // Virtual control variables
		public static string strLog;
		public static string[] strDisplay = new string[61];
		public static string[] strRxSta = new string[21];
		public static string strUserCMD;
		public static string strMDL;
		public static bool blnRmtCtlMode;
		public static string[,] strRecLog = new string[101, 16]; // normal 15,Log Number
		public static int intLogPos; // What was the last position in the logging array that was used
		public static bool blnEnableLog;
		public static string strCommchar; // rx string for sendcmd
		public static bool blnSendBusy;
		public static string[,] varState = new string[68, 2]; // State list, 0=SHor desc, 1=Long Desc
		public static string strSysname; // used to pass on info from new system dialogue box to subroutine
		public static int intErrors; // count how many errors in a row sendCMD had
		public static string[] strIFEX; // Global IF Exchange list
		public static string ScannerModel = null; // Used for virtual control
		public static string strNameSPace;
		public static int MaxChan;
		public static bool UseCdnBias = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "Canadian", "0"));
		public static bool RRCDMode = false; // Is the RR CD being accessed?\
		public static string[,] SkipTag = new string[2, 4]; // Skip tag list, 0=Tag Alpha, 1=Tag on/off,2=Tag RR ID, 3=RSV
		public static string[,] GliDX = new string[26, 2]; // Global list of system TGID lockouts 0=sysid 1=TGID
		public static string LastWavMade = null; // The last wave file written to disk by the recorder
		public static int FindFreeQK()
		{
			int FindFreeQKRet = default;
			// finds an unused groups QK
			int intGrp, intQK;
			var blnFound = default(bool);
			int intQKFound = default, intSite;
			if (blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 7058


							Input:
							On Error Resume Next

							 */
			for (intQK = 0; intQK <= 99; intQK++)
			{
				blnFound = true;
				// search for site, then groups within those sites for an unused quick key
				for (intSite = 1; intSite <= MaxSystems; intSite++)
				{
					if (varSite[intSite, 0, 0, 3] == "1") // check this conv system
					{
						if (Conversion.Val(varSite[intSite, 0, 0, 4]) == intQK & varSite[intSite, 0, 0, 4] != ".")
						{
							blnFound = false;
							intSite = MaxSystems;
						}
					}
					else if (Conversion.Val(varSite[intSite, 0, 0, 3]) > 1d)  // search trunked site
					{
						for (intGrp = 1; intGrp <= MaxGroups; intGrp++)
						{
							if (varSite[intSite, intGrp, 0, 5] == "3") // this is a trunked site ,check the QK
							{
								if (Conversion.Val(varSite[intSite, intGrp, 0, 2]) == intQK & varSite[intSite, intGrp, 0, 2] != ".")
								{
									blnFound = false;
									intGrp = MaxGroups;
									intSite = MaxSystems;
								}
							}
						}
					}
				}
				if (blnFound == true)
				{
					intQKFound = intQK;
					intQK = 99;
				}
			}
			if (blnFound == true)
			{

				FindFreeQKRet = intQKFound;
			}
			else
			{

				FindFreeQKRet = Conversions.ToInteger(".");
			}

			return FindFreeQKRet;
		}
		public static void LetCMDFinish()
		{
			var intVal = default(float);
			while (!(string.IsNullOrEmpty(strUserCMD) | intVal == 300000f))
			{
				intVal = intVal + 1f;
				Application.DoEvents();
			}
		}
		public static int SafeUBound(object oObject)
		{
			int SafeUBoundRet = default;
			// This function safely checks the upper boundary without crashing on NULL object
			if (oObject == null)
			{
				SafeUBoundRet = -1;
				return SafeUBoundRet;
			}
			else
			{
				SafeUBoundRet = Information.UBound((Array)oObject);
			}

			return SafeUBoundRet;
		}
		public static void IOGraphic(ref string strMode)
		{
			var intState = default(int);
			// select which IO graphic to display

			switch (strMode ?? "") // no activety,
			{
				case var @case when @case == "":
					intState = 0;
					break;
				case "A": // active, are we downllading or uploading
					if (My.MyProject.Forms.frmCommsDownload.Visible == true)
					{
						if (intIOState[0] == 0)
						{
							intState = 1;
						}
						else if (intIOState[0] == 1)
						{
							intState = 2;
						}
						else if (intIOState[0] == 2)
						{
							intState = 3;
						}
						else if (intIOState[0] == 3)
						{
							intState = 0;
						}
						else if (intIOState[0] == 4)
						{
							intState = 1;
						}
					}
					else if (intIOState[0] == 0) // on the upload state, icons are draw in reverse order
					{
						intState = 3;
					}
					else if (intIOState[0] == 3)
					{
						intState = 2;
					}
					else if (intIOState[0] == 2)
					{
						intState = 1;
					}
					else if (intIOState[0] == 1)
					{
						intState = 0;
					}
					else if (intIOState[0] == 4)
					{
						intState = 3;
					}

					break;
				case "E": // error state
					intState = 4;
					break;
				case "D": // done, happy
					intState = 9;
					break;
				case "F": // total fail
					intState = 10;
					break;

			}
			if (intState == 9) // HAPPY
			{
				if (My.MyProject.Forms.frmCommsDownload.Visible == true)
				{
					My.MyProject.Forms.frmCommsDownload.imgIOState.Image = My.MyProject.Forms.frmCommsDownload.imgIO[5].Image;
				}
				else if (My.MyProject.Forms.Form1.Visible == true)
				{
					My.MyProject.Forms.Form1.imgIOState.Image = My.MyProject.Forms.frmCommsDownload.imgIO[5].Image;
				}
				return;

			}
			if (intState == 10) // TOTAL FAIL
			{
				if (My.MyProject.Forms.frmCommsDownload.Visible == true)
				{
					My.MyProject.Forms.frmCommsDownload.imgIOState.Image = My.MyProject.Forms.frmCommsDownload.imgIO[6].Image;
				}
				else if (My.MyProject.Forms.Form1.Visible == true)
				{
					My.MyProject.Forms.Form1.imgIOState.Image = My.MyProject.Forms.frmCommsDownload.imgIO[6].Image;
				}
				return;
			}
			if (intIOState[1] == 6) // sets up a delay for the graphic
			{
				if (My.MyProject.Forms.frmCommsDownload.Visible == true)
				{
					My.MyProject.Forms.frmCommsDownload.imgIOState.Image = My.MyProject.Forms.frmCommsDownload.imgIO[(short)intState].Image;
				}
				else if (My.MyProject.Forms.Form1.Visible == true)
				{
					My.MyProject.Forms.Form1.imgIOState.Image = My.MyProject.Forms.frmCommsDownload.imgIO[(short)intState].Image;
				}
				intIOState[1] = 0;
				intIOState[0] = intState;
			}
			else if (intIOState[1] < 6)
			{
				intIOState[1] = intIOState[1] + 1;
			}
			else
			{
				intIOState[1] = 0;
			}


		}
		public static string MakeFixedLen(ref string strParam, ref int intLen)
		{
			string MakeFixedLenRet = default;
			int intCnt;
			string strBuff;
			// Buffers a string with spaces to make at least as big as len
			strBuff = "";
			if (Strings.Len(strParam) < intLen)
			{

				var loopTo = intLen - Strings.Len(strParam);
				for (intCnt = 1; intCnt <= loopTo; intCnt++)
					strBuff = strBuff + " ";
			}
			MakeFixedLenRet = strParam + strBuff;
			return MakeFixedLenRet;
		}


		public static void ErrorHandler(ref int intCode, ref string strLog)
		{
			string Response, strMsg;


			strMsg = "A communications error has occured. Check that you have selected the right COM port, speed, and that no other program is using the port. Error code " + intCode + Constants.vbNewLine + "Would you like to copy the contents of the log to the clipboard?";
			if (intCode == 57)
			{
				strMsg += "(Port does not exist or is unavailable)";
			}
			else if (intCode == 438)
			{
				strMsg += "(General Port Error)";
			}
			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
				My.MyProject.Forms.Form1.msc.Close();

			Response = ((int)Interaction.MsgBox(strMsg, (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Critical), "Critical Error")).ToString();

			switch (Response ?? "") // yes
			{
				case "6":
					My.MyProject.Computer.Clipboard.Clear();

					My.MyProject.Computer.Clipboard.SetText(strLog + Constants.vbNewLine + intCode);
					break;
				default:
					break;
					// do nothing
			}
		}
		public static void FloatWindow(ref float x, ref short action)
		{

			// When called by a form:
			// 
			// If action <> 0 makes the form float (always on top)
			// If action = 0 "unfloats" the window.

			int wFlags;
			wFlags = SWP_NOMOVE | SWP_NOSIZE;

			if (action != 0) // Float
			{
				SetWindowPos((int)Math.Round(x), HWND_TOPMOST, 0, 0, 0, 0, (short)wFlags);
			}
			else // Sink
			{
				SetWindowPos((int)Math.Round(x), HWND_NOTOPMOST, 0, 0, 0, 0, (short)wFlags);
			}

		}


		public static string ParaParse(ref string strCMD, ref int intParam)
		{
			string ParaParseRet = default;
			// takes an input like MV2,TESTSYS,.,3,0,0,0,,1,31,-1,51,51,4
			// and returns the desired field depending on intParam
			string[] strField;
			strField = Strings.Split(strCMD, ",");
			ParaParseRet = null;

			if (intParam - 1 <= Information.UBound(strField))
			{
				ParaParseRet = strField[intParam - 1];
			}
			else if (!blnRmtCtlMode)
			{
				sngErr += 1f;
				string argstrMsg = intParam.ToString() + "Out of bounds Unable to parse string " + strCMD;
				Mod996.GenLog(ref argstrMsg);
			}

			return ParaParseRet;

		}

		public static int GetFreeSysNum()
		{
			int GetFreeSysNumRet = default;
			// searches memory for a free spot in memory for a new site
			int x;

			GetFreeSysNumRet = -1;
			for (x = 1; x <= MaxSystems; x++)
			{
				if (Conversion.Val(varSite[x, 0, 0, 3]) == 0d)
				{

					GetFreeSysNumRet = x;
					x = MaxSystems;
				}
			}

			return GetFreeSysNumRet;

		}
		public static int GetFreeGroupNum(ref int intSys)
		{
			int GetFreeGroupNumRet = default;
			int x;

			GetFreeGroupNumRet = -1;
			for (x = 1; x <= MaxGroups; x++)
			{

				if (Conversion.Val(varSite[intSys, x, 0, 5]) == 0d)
				{

					GetFreeGroupNumRet = x;
					x = MaxGroups;
				}
			}

			return GetFreeGroupNumRet;
		}
		public static bool CheckForNum(ref string strCheck)
		{
			bool CheckForNumRet = default;
			// returns true if input is a number, or something?

			CheckForNumRet = false;
			int intPos;
			var loopTo = Strings.Len(strCheck);
			for (intPos = 1; intPos <= loopTo; intPos++)
			{

				if (Information.IsNumeric(Strings.Mid(strCheck, intPos, 1)) == true)
				{

					CheckForNumRet = true;
				}
			}

			return CheckForNumRet;
		}
		public static bool FileExists(ref string Fname)
		{
			bool FileExistsRet = default;


			if (string.IsNullOrEmpty(Fname) | Strings.Right(Fname, 1) == @"\")
			{
				FileExistsRet = false;
				return FileExistsRet;
			}


			// UPGRADE_WARNING: Dir has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
			FileExistsRet = !string.IsNullOrEmpty(FileSystem.Dir(Fname));
			return FileExistsRet;

		}

		public static int IndexSearchStep(ref string intStep)
		{
			int IndexSearchStepRet = default;
			// takes radio input for search step and saves it in a form that
			// is indexed
			var intnewstep = default(int);
			int x;
			for (x = 1; x <= 10; x++)
			{
				if (Conversion.Val(Strings.Trim(intStep)) == Conversion.Val(StepSize[x, 1]))
				{
					// we found our step, save it
					intnewstep = x;
				}
			}
			IndexSearchStepRet = intnewstep;
			return IndexSearchStepRet;
		}


		public static string CreateGroupID()
		{
			string CreateGroupIDRet = default;
			// generates a random group id
			int x;
			string GroupID;
			GroupID = "";
			for (x = 1; x <= 16; x++)
				GroupID = GroupID + Strings.Chr((int)Math.Round(Conversion.Int((90 - 65 + 1) * VBMath.Rnd()) + 65f));
			CreateGroupIDRet = GroupID;
			return CreateGroupIDRet;
		}
		public static int MakeBinary(ref string strValue)
		{
			int MakeBinaryRet = default;
			// returns a 0 or a 1 depending on input
			if (Conversion.Val(strValue) > 1d)
				strValue = "1";
			switch (Strings.Trim(Strings.UCase(strValue)) ?? "")
			{
				case "ON":
					MakeBinaryRet = 1;
					break;
				case "TRUE":
					MakeBinaryRet = 1;
					break;
				case "LOCKED":
					MakeBinaryRet = 1;
					break;
				case "LOCKOUT":
					MakeBinaryRet = 1;
					break;
				case "1":
					MakeBinaryRet = 1;
					break;
				case "ENABLED":
					MakeBinaryRet = 1;
					break;
				case "SEARCH":
					MakeBinaryRet = 1;
					break;
				case "AFS":
					MakeBinaryRet = 1;
					break;
				default:
					MakeBinaryRet = 0;
					break;
			}

			return MakeBinaryRet;
		}
		public static bool MakeBoolean(ref string strValue)
		{
			bool MakeBooleanRet = default;
			// returns a 0 or a 1 depending on input

			switch (Strings.Trim(Strings.UCase(strValue)) ?? "")
			{
				case "ON":
					MakeBooleanRet = true;
					break;
				case "TRUE":
					MakeBooleanRet = true;
					break;
				case "LOCKED":
					MakeBooleanRet = true;
					break;
				case "LOCKOUT":
					MakeBooleanRet = true;
					break;
				case "1":
					MakeBooleanRet = true;
					break;
				case "ENABLED":
					MakeBooleanRet = true;
					break;
				case "SEARCH":
					MakeBooleanRet = true;
					break;
				case "AFS":
					MakeBooleanRet = true;
					break;
				default:
					MakeBooleanRet = false;
					break;
			}

			return MakeBooleanRet;
		}
		public static string MakeItKosherQK(ref string strValue)
		{
			string MakeItKosherQKRet = default;

			switch (Strings.Trim(Strings.UCase(strValue)) ?? "")
			{
				case "NONE":
					MakeItKosherQKRet = ".";
					break;
				case var @case when @case == "":
					MakeItKosherQKRet = ".";
					break;
				case ".":
					MakeItKosherQKRet = ".";
					break;
				default:
					MakeItKosherQKRet = strValue;
					break;
			}

			return MakeItKosherQKRet;
		}

		public static int FlipIt(ref string intBit)
		{
			int FlipItRet = default;

			// inverts digit

			if (Conversion.Val(intBit) == 0d)
			{

				FlipItRet = 1;
			}
			else
			{

				FlipItRet = 0;
			}

			return FlipItRet;
		}
		public static string ReadChan(ref int Setting)
		{
			string ReadChanRet = default;
			// for compatibility reasons, takes intCurrentChannel
			// and returns data back as if that channel is stored
			// linearly, ie group 5 channel 2 would be #2
			// where as in reality it may be #546
			ReadChanRet = null;
			int intFound = default, intCurrChan;
			bool blnDone;
			var loopTo = MaxChan;
			for (intCurrChan = 1; intCurrChan <= loopTo; intCurrChan++)
			{
				// is this one of the channels we're hunting after?
				if ((varSite[intCurrentSys, intCurrentGroup, 0, 10] ?? "") == (ChanInfo[intCurrChan, 10] ?? ""))
				{
					intFound = intFound + 1;
					// is it the specific one we are hunting after?
					if (intFound == intCurrentChannel)
					{
						// then save the data
						ReadChanRet = ChanInfo[intCurrChan, Setting];
						blnDone = true;
						intCurrChan = MaxChan;
					}
				}
			}

			return ReadChanRet;


		}
		public static void UpdateTreeSelection()
		{
			;
			// this subroutine updates the tree to reflect the currently selected
			// group/site
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 23191


						Input:
								On Error Resume Next

						 */
			string strKey;
			TreeNode baby;
			int intCnt;
			if (intCurrentSys == 0)
			{
				return;
			}
			else if (intCurrentGroup == 0)
			{
				// select a system
				strKey = "S" + intCurrentSys.ToString("0000");
			}
			else
			{
				strKey = "S" + intCurrentSys.ToString("0000") + "G" + intCurrentGroup.ToString("0000");
			}
			foreach (TreeNode child in My.MyProject.Forms.lblSiteNote.treeSystems.Nodes)
			{
				if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(child.Tag, strKey, false)))
				{
					My.MyProject.Forms.lblSiteNote.treeSystems.SelectedNode = child;
					// If Not child.IsVisible Then
					My.MyProject.Forms.lblSiteNote.treeSystems.SelectedNode.ExpandAll();
					// End If
					break;
				}
				else if (Conversions.ToBoolean(Operators.AndObject(Operators.ConditionalCompareObjectEqual(child.Tag, Strings.Left(strKey, 5), false), child.Nodes.Count > 0)))
				{
					child.EnsureVisible();
					var loopTo = child.Nodes.Count;
					for (intCnt = 0; intCnt <= loopTo; intCnt++)
					{

						if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(child.Nodes[intCnt].Tag, strKey, false)))
						{
							if (!child.Nodes[intCnt].IsVisible)
							{
								child.Nodes[intCnt].EnsureVisible();
							}
							My.MyProject.Forms.lblSiteNote.treeSystems.SelectedNode = child.Nodes[intCnt];
							break;
						}
					}
				}
			}

		}

		public static int FindChanNum(ref int intChan)
		{
			int FindChanNumRet = default;

			// Take an array index for ChanInfo
			// and returns a simple channel number
			// as it purtains to the currently selected group
			// opposite of GetRealChanNum
			int cnt;
			var intSimpChan = default(int);

			var loopTo = intChan;
			for (cnt = 1; cnt <= loopTo; cnt++)
			{

				if ((ChanInfo[cnt, 10] ?? "") == (varSite[intCurrentSys, intCurrentGroup, 0, 10] ?? ""))
				{
					intSimpChan = intSimpChan + 1;
				}
			}

			FindChanNumRet = intSimpChan;
			return FindChanNumRet;
		}


		public static int InsertChan(ref string GID, bool blnConv)
		{
			int InsertChanRet = default;
			// this function finds a free spot in memory for a channel
			// returns the ChanInfo array index where data should be written to
			int x;

			InsertChanRet = -1;
			var loopTo = MaxChan;
			for (x = 1; x <= loopTo; x++)
			{
				if (string.IsNullOrEmpty(ChanInfo[x, 10]))
				{
					// we found out channel
					InsertChanRet = x;
					x = MaxChan;
				}
			}

			if (InsertChanRet == -1)
			{
				ExpandChanArray();
				var loopTo1 = MaxChan;
				for (x = 1; x <= loopTo1; x++)
				{
					if (string.IsNullOrEmpty(ChanInfo[x, 10]))
					{
						// we found out channel
						InsertChanRet = x;
						x = MaxChan;
					}
				}
			}
			SetChannelDefault(InsertChanRet, blnConv, GID);
			return InsertChanRet;
		}
		public static void SetChannelDefault(int intChan, bool blnConv, string GID)
		{

			if (intChan != -1 & blnConv == true)
			{
				ChanInfo[intChan, 2] = 0.ToString(); // freq
				ChanInfo[intChan, 3] = 0.ToString(); // search step=auto
				ChanInfo[intChan, 4] = 0.ToString(); // modmode=auto
				ChanInfo[intChan, 5] = 0.ToString(); // lockout=off
				ChanInfo[intChan, 6] = 0.ToString(); // att =off
				ChanInfo[intChan, 7] = 0.ToString(); // pri=off
				ChanInfo[intChan, 8] = 0.ToString(); // alert tone type=off
				ChanInfo[intChan, 12] = "0"; // audio type
				ChanInfo[intChan, 9] = "0"; // ctcss search
				ChanInfo[intChan, 13] = "0"; // alert level
				ChanInfo[intChan, 10] = GID;
				ChanInfo[intChan, 14] = "";
				ChanInfo[intChan, 15] = ""; // p25 nac status
				ChanInfo[intChan, 16] = "NONE"; // number tag
				ChanInfo[intChan, 17] = "OFF";
				ChanInfo[intChan, 18] = "0";
				ChanInfo[intChan, 19] = "0";
				ChanInfo[intChan, 20] = "0";
			}
			else if (intChan != -1) // set TGID default
			{
				ChanInfo[intChan, 3] = "0"; // lockout
				ChanInfo[intChan, 4] = "0"; // alert tone
				ChanInfo[intChan, 5] = "0"; // alert level
				ChanInfo[intChan, 14] = "";
				ChanInfo[intChan, 10] = GID;
				ChanInfo[intChan, 6] = "0"; // audio type
				ChanInfo[intChan, 7] = "1"; // tape out
				ChanInfo[intChan, 8] = "0"; // priority
				ChanInfo[intChan, 19] = "NONE"; // number tag
				ChanInfo[intChan, 20] = "OFF"; // alert colour
				ChanInfo[intChan, 21] = "0"; // alert pattern
				ChanInfo[intChan, 22] = "0"; // vol offset
			}
		}
		public static int InsertChanTop(ref string GID, bool blnConv)
		{
			int InsertChanTopRet = default;
			// this function finds a free spot in memory for a channel
			// returns the ChanInfo array index where data should be written to
			// it does it from the top down, so pasted channels always end up
			// in the end
			int x, intLastChan;

			InsertChanTopRet = -1;
			intLastChan = 1;
			var loopTo = MaxChan;
			for (x = 1; x <= loopTo; x++)
			{
				if ((ChanInfo[x, 10] ?? "") == (GID ?? ""))
				{
					intLastChan = x;
				}
			}
			var loopTo1 = MaxChan;
			for (x = intLastChan; x <= loopTo1; x++)
			{
				if (string.IsNullOrEmpty(ChanInfo[x, 10]))
				{
					// we found out channel
					ChanInfo[x, 10] = GID;
					InsertChanTopRet = x;

					x = MaxChan;
				}
			}

			// if we can't find a logical next place to put the channel, put it anywhere we can

			if (InsertChanTopRet == 6000 | InsertChanTopRet == -1)
			{
				var loopTo2 = MaxChan;
				for (x = 1; x <= loopTo2; x++)
				{
					if (string.IsNullOrEmpty(ChanInfo[x, 10]))
					{
						// we found out channel
						ChanInfo[x, 10] = GID;
						x = MaxChan;
					}
				}
			}

			// still can't find anywhere? expand memory

			if (InsertChanTopRet == -1)
			{
				ExpandChanArray();
				for (x = MaxChan; x >= 1; x -= 1)
				{
					if (string.IsNullOrEmpty(ChanInfo[x, 10]))
					{
						// we found out channel
						ChanInfo[x, 10] = GID;
						InsertChanTopRet = x;
						x = MaxChan;
					}
				}
			}
			SetChannelDefault(InsertChanTopRet, blnConv, GID);
			return InsertChanTopRet;
		}

		public static string StripName(ref string strFile)
		{
			string StripNameRet = default;
			// strips a path from a filename
			int intCnt;
			intCnt = 1;
			while (intCnt != 0)
			{
				intCnt = Strings.InStr(strFile, @"\");
				if (intCnt != 0)
				{
					strFile = Strings.Right(strFile, Strings.Len(strFile) - intCnt);
				}
			}
			StripNameRet = strFile;
			return StripNameRet;
		}
		public static string StripFileName(ref string strFile)
		{
			string StripFileNameRet = default;
			// strips the file name from the path
			int intCnt;
			intCnt = Strings.Len(strFile);
			while (intCnt > 1)
			{

				if (Mod996.OldMid(strFile, intCnt, 1) != @"\")
				{
					strFile = Strings.Left(strFile, Strings.Len(strFile) - 1);
				}
				else
				{
					intCnt = 1;
				}
				intCnt -= 1;
			}
			StripFileNameRet = strFile;
			return StripFileNameRet;
		}
		public static int InsertTrunkFreq(ref string GID)
		{
			int InsertTrunkFreqRet = default;
			// this function finds a free spot in memory for a channel
			// returns the ChanInfo array index where data should be written to
			int x;

			InsertTrunkFreqRet = -1;
			for (x = 1; x <= MaxTrunkFreq; x++)
			{

				if (string.IsNullOrEmpty(strTrunkFreq[x, 2]))
				{
					// we found out channel
					strTrunkFreq[x, 2] = GID;
					strTrunkFreq[x, 3] = "0";
					strTrunkFreq[x, 4] = "NONE"; // number tag
					strTrunkFreq[x, 5] = "0"; // volume offset
					strTrunkFreq[x, 6] = "1"; // record on/off
					InsertTrunkFreqRet = x;
					x = MaxTrunkFreq;
				}
			}

			return InsertTrunkFreqRet;
		}
		// convert from hexadecimal to decimal

		public static int HexToDec(ref string HexValue, [Optional, DefaultParameterValue(false)] ref bool ToInteger)
		{
			int HexToDecRet = default;
			if (ToInteger)
			{
				// convert to an integer value, if possible.
				// Use CInt() if you want to *always* convert to an Integer
				HexToDecRet = (int)Math.Round(Conversion.Val("&H" + HexValue));
			}
			else
			{
				// always convert to a Long. You can also use the CLng() function.
				HexToDecRet = (int)Math.Round(Conversion.Val("&H" + HexValue + "&"));
			}

			return HexToDecRet;
		}
		public static int GetRealChan(ref int intsite, ref int intgroup, ref int intChan)
		{
			int GetRealChanRet = default;
			// takes a nice channel number and returns the array index
			string GroupID;
			int x, intFound;


			intFound = 0;

			GroupID = varSite[intsite, intgroup, 0, 10];
			var loopTo = MaxChan;
			for (x = 1; x <= loopTo; x++)
			{
				if ((ChanInfo[x, 10] ?? "") == (GroupID ?? ""))
				{
					intFound = intFound + 1;
					if (intFound == intChan)
					{
						GetRealChanRet = x;
						x = MaxChan;
					}
				}
			}

			return GetRealChanRet;
		}
		public static string MakeItKosherModMode(ref string intMode)
		{
			string MakeItKosherModModeRet = default;
			// takes user input for mod mode and saves it in a form that
			// return an index 
			string intNewMode;
			int x;
			intNewMode = "0";
			for (x = 0; x <= 5; x++)
			{
				if ((Strings.Trim(Strings.UCase(intMode)) ?? "") == (ModMode[x] ?? ""))
				{
					// we found our step, save it
					intNewMode = x.ToString();
				}
			}
			MakeItKosherModModeRet = intNewMode;
			return MakeItKosherModModeRet;
		}
		public static int RevSysTypeLookup(ref string strSite)
		{
			int RevSysTypeLookupRet = default;
			// takes the three letter code describing the site in
			// and returns an array index back
			int intSite = default, x;
			for (x = 0; x <= 20; x++)
			{
				if ((strSite ?? "") == (SysType[x, 1] ?? ""))
				{
					intSite = x;
					x = 20;
				}
			}
			if (strSite == "MOT")
			{
				intSite = 3;
			}
			if (strSite == "M82C")
			{
				intSite = 3;
			}
			if (strSite == "M81C")
			{
				intSite = 2;
			}
			if (intSite == 0)
			{
				// assume a motorola type 2 system
				intSite = 3;
			}
			RevSysTypeLookupRet = intSite;
			return RevSysTypeLookupRet;
		}
		public static int RevSiteTypeLookup(ref string strSite)
		{
			int RevSiteTypeLookupRet = default;
			// takes the three letter code describing the site in
			// and returns an array index back
			int intSite, x;

			intSite = 2;
			for (x = 0; x <= 16; x++)
			{
				if ((strSite ?? "") == (SiteType[x, 1] ?? ""))
				{
					intSite = x;
					break;
				}
			}
			RevSiteTypeLookupRet = intSite;
			return RevSiteTypeLookupRet;
		}
		public static int ConvSiteToSys(ref string strSite)
		{
			int ConvSiteToSysRet = default;
			// This takes a site type such as MV2
			// and converts it to the appropiate system type code
			// used for importing uasd files
			switch (strSite ?? "")
			{
				case "M82S":
					ConvSiteToSysRet = 3;
					break;
				case "M82P":
					ConvSiteToSysRet = 3;
					break;
				case "M92":
					ConvSiteToSysRet = 3;
					break;
				case "MV2":
					ConvSiteToSysRet = 3;
					break;
				case "MU2":
					ConvSiteToSysRet = 3;
					break;
				case "MP25":
					ConvSiteToSysRet = 3;
					break;
				case "M81S":
					ConvSiteToSysRet = 2;
					break;
				case "M81P":
					ConvSiteToSysRet = 2;
					break;
				case "EDN":
					ConvSiteToSysRet = 4;
					break;
				case "EDW":
					ConvSiteToSysRet = 4;
					break;
				case "EDS":
					ConvSiteToSysRet = 5;
					break;
				case "LTR":
					ConvSiteToSysRet = 6;
					break;
				case "M82C":
					ConvSiteToSysRet = 3;
					break;
				case "M81C":
					ConvSiteToSysRet = 2; // ?
					break;
				default:

					ConvSiteToSysRet = 3;
					break;
			}

			return ConvSiteToSysRet;
		}
		public static string MakeItKosherSearchStep(ref string intStep)
		{
			string MakeItKosherSearchStepRet = default;
			// takes user input for search step and saves it in a form that
			// can be transmitted to radio
			var intnewstep = default(double);
			int x;
			for (x = 1; x <= 10; x++)
			{
				if ((Strings.Trim(intStep) ?? "") == (StepSize[x, 0] ?? ""))
				{
					// we found our step, save it

					intnewstep = x;
				}
			}

			MakeItKosherSearchStepRet = intnewstep.ToString();
			return MakeItKosherSearchStepRet;

		}
		public static string RevStepLookup(ref string intStep)
		{
			string RevStepLookupRet = default;
			// This function looks at a step index taken from the radio (ie 1500)
			// and translates that to a stepsize() array index
			string intnewstep;
			int x;
			intnewstep = "0";
			for (x = 0; x <= 10; x++)
			{
				if ((StepSize[x, 1] ?? "") == (intStep ?? ""))
				{
					// we found our step, save it
					intnewstep = x.ToString();
					x = 9;
				}
			}
			RevStepLookupRet = intnewstep;
			if (intStep == "AUTO")
				RevStepLookupRet = "0";
			return RevStepLookupRet;
		}
		public static int RevModModeLookup(ref string strMode)
		{
			int RevModModeLookupRet = default;
			// this takes a str modmode eg NFM and converts
			// it into a modmode array index
			int intNewMode;
			int x;
			intNewMode = 0;
			for (x = 0; x <= 9; x++)
			{
				if ((ModMode[x] ?? "") == (strMode ?? ""))
				{
					// we found our step, save it
					intNewMode = x;
				}
			}
			RevModModeLookupRet = intNewMode;
			return RevModModeLookupRet;

		}
		public static string MakeItKosherFrequency(ref string inputfreq)
		{
			string MakeItKosherFrequencyRet = default;
			// check to make sure the range is valid
			double dblFreq;
			var blnBadRange = default(bool);
			string Response;
			if (!blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 39748


							Input:
							On Error Resume Next

							 */
			dblFreq = Conversion.Val(inputfreq);
			if (dblFreq == 0d)
			{
			}
			// do nothing
			else if (dblFreq < 25d)
			{
				blnBadRange = true;
			}
			else if (dblFreq > 512d & dblFreq < 764d)
			{
				blnBadRange = true;
			}
			else if (dblFreq > 775.9875d & dblFreq < 794d)
			{
				blnBadRange = true;
			}
			else if (dblFreq > 823.9875d & dblFreq < 849.0125d)
			{
				blnBadRange = true;
			}
			else if (dblFreq > 868.9875d & dblFreq < 894.0125d)
			{
				blnBadRange = true;
			}
			else if (dblFreq > 956d & dblFreq < 1240d)
			{
				blnBadRange = true;
			}
			else if (dblFreq > 1300d)
			{
				blnBadRange = true;
			}
			if (blnBadRange == true & My.MyProject.Forms.lblSiteNote.blnWarnInvalidFreq)
			{
				Response = ((int)Interaction.MsgBox("The frequency " + dblFreq + " is out of band. You have been warned.", MsgBoxStyle.OkOnly, "Frequency Range")).ToString();
			}
			if (dblFreq < 0d)
				dblFreq = 0d;
			if (dblFreq > 1300d)
				dblFreq = 1300d;

			MakeItKosherFrequencyRet = dblFreq.ToString();
			return MakeItKosherFrequencyRet;
		}
		public static string MakeItKosherFreqSilent(ref string inputfreq)
		{
			string MakeItKosherFreqSilentRet = default;
			// check to make sure the range is valid
			double dblFreq;


			dblFreq = Conversion.Val(inputfreq);

			if (dblFreq < 0d)
				dblFreq = 0d;
			if (dblFreq > 1300d)
				dblFreq = 1300d;

			MakeItKosherFreqSilentRet = dblFreq.ToString();
			return MakeItKosherFreqSilentRet;
		}



		public static void InitCOMPort()
		{
			// loads comport settings from the registry and saved them to memory

			RadioSetting[44] = Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "Port", 1.ToString())).ToString();
			RadioSetting[45] = Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "PortSpeed", 57600.ToString())).ToString();

		}
		public static string MakeItKosher(ref string strItem)
		{
			string MakeItKosherRet = default;
			string strKosher, strChar;
			int intCharPos;
			strKosher = null;
			// cleans up a name for a group/system so it can be accepted
			// remove/replace evil characters, such as quotations or commas
			var loopTo = Strings.Len(strItem);
			for (intCharPos = 1; intCharPos <= loopTo; intCharPos++)
			{

				strChar = Strings.Mid(strItem, intCharPos, 1);
				if (Strings.Asc(strChar) == 34)
				{
					// replace with apostophe
					strChar = "'";
				}
				else if (Strings.Asc(strChar) == 44)
				{
					strChar = "."; // no comma allowed
				}
				else if (Strings.Asc(strChar) <= 31 | Strings.Asc(strChar) >= 127)
				{
					// replace with ?
					strChar = "?";
				}
				strKosher = strKosher + strChar;
			}
			strKosher = Strings.Left(strKosher, 16);

			MakeItKosherRet = strKosher;
			return MakeItKosherRet;
		}



		public static void FormWait(ref int StartProc, ref int EndProc, ref int Visible)
		{
			int intDone;

			if (EndProc == 0)
				EndProc = 1;



			intDone = (int)Math.Round(Conversion.Int(StartProc / (double)EndProc * 1070d));
			switch (Visible)
			{
				case 1:

					My.MyProject.Forms.frmWaitXP.Pic1.Width = intDone;
					My.MyProject.Forms.frmWaitXP.Visible = true;
					Application.DoEvents();
					break;
				default:
					My.MyProject.Forms.frmWaitXP.Visible = false;
					break;
			}
		}
		// start with step size(text description, numerical)
		public static string MakeItKosherFileName(string sFileName, bool AllowSlashes)
		{
			string MakeItKosherFileNameRet = default;
			string strKosher, strChar;
			int intCharPos, intLen;
			// cleans up a name so a file directory with the same name can be safely created
			strKosher = null;
			intLen = Strings.Len(sFileName);
			sFileName = Strings.Replace(sFileName, "\"", "'");
			sFileName = Strings.Replace(sFileName, ",", ".");

			var loopTo = intLen;
			for (intCharPos = 1; intCharPos <= loopTo; intCharPos++)
			{
				strChar = Strings.Mid(sFileName, intCharPos, 1);
				if (Strings.Asc(strChar) <= 31 | Strings.Asc(strChar) >= 127)
				{
					// replace with nothing
					strChar = null;
				}
				strKosher = strKosher + strChar;
			}

			strKosher = Strings.Replace(strKosher, "/", "-");
			strKosher = Strings.Replace(strKosher, ":", "-");
			strKosher = Strings.Replace(strKosher, "$", "_");
			strKosher = Strings.Replace(strKosher, "*", "");
			strKosher = Strings.Replace(strKosher, "&", "and");
			strKosher = Strings.Replace(strKosher, "%", "_");
			strKosher = Strings.Replace(strKosher, ";", "_");
			strKosher = Strings.Replace(strKosher, "\"", "_");
			strKosher = Strings.Replace(strKosher, "+", "_");
			strKosher = Strings.Replace(strKosher, "?", "");
			strKosher = Strings.Replace(strKosher, "<", "");
			strKosher = Strings.Replace(strKosher, ">", "");
			strKosher = Strings.Replace(strKosher, "|", "");
			if (!AllowSlashes)
			{
				strKosher = Strings.Replace(strKosher, @"\", "_");
			}
			MakeItKosherFileNameRet = Strings.Trim(strKosher);
			return MakeItKosherFileNameRet;
		}
		public static string MakeItKosherSilent(ref string strItem, ref int ChopMode)
		{
			string MakeItKosherSilentRet = default;

			string strKosher, strChar;
			int intCharPos, intLen;
			// cleans up a name for a group/system so it can be accepted
			strKosher = null;
			intLen = Strings.Len(strItem);
			strItem = Strings.Replace(strItem, "\"", "''");
			strItem = Strings.Replace(strItem, ",", ".");

			var loopTo = intLen;
			for (intCharPos = 1; intCharPos <= loopTo; intCharPos++)
			{
				strChar = Strings.Mid(strItem, intCharPos, 1);
				if (Strings.Asc(strChar) <= 31 | Strings.Asc(strChar) >= 127)
				{
					// replace with nothing
					strChar = "";
				}
				strKosher = strKosher + strChar;
			}

			switch (ChopMode)
			{
				case 2:
					break;
				// No chop
				case 0:
					// keep the first 16
					strKosher = Strings.Left(strKosher, 16);
					break;
				case 1:
					// keep the last 16
					strKosher = Strings.Right(Strings.Trim(strKosher), 16);
					break;
				case 3:
					// keep 275 for comments
					strKosher = Strings.Left(Strings.Trim(strKosher), 275);
					break;
			}
			// Chopmode select how long string are handled
			// remove/replace evil characters, such as quotations or commas

			MakeItKosherSilentRet = strKosher;
			return MakeItKosherSilentRet;
		}


		public static void InitVariables()
		{
			StepSize[0, 0] = "AUTO";
			StepSize[0, 1] = "AUTO";
			StepSize[1, 0] = "5k";
			StepSize[1, 1] = 500.ToString();
			StepSize[2, 0] = "6.25k";
			StepSize[2, 1] = 625.ToString();
			StepSize[3, 0] = "7.5k";
			StepSize[3, 1] = 750.ToString();
			StepSize[4, 0] = "10k";
			StepSize[4, 1] = 1000.ToString();
			StepSize[5, 0] = "12.5k";
			StepSize[5, 1] = 1250.ToString();
			StepSize[6, 0] = "15k";
			StepSize[6, 1] = 1500.ToString();
			StepSize[7, 0] = "20k";
			StepSize[7, 1] = 2000.ToString();
			StepSize[8, 0] = "25k";
			StepSize[8, 1] = 2500.ToString();
			StepSize[8, 1] = 2500.ToString();
			StepSize[9, 0] = "50k";
			StepSize[9, 1] = "5000";
			StepSize[10, 0] = "100k";
			StepSize[10, 1] = "10000";

			StepSizeFull[0, 0] = "AUTO";
			StepSizeFull[0, 1] = "AUTO";
			StepSizeFull[1, 0] = "5k";
			StepSizeFull[1, 1] = 500.ToString();
			StepSizeFull[2, 0] = "6.25k";
			StepSizeFull[2, 1] = 625.ToString();
			StepSizeFull[3, 0] = "7.5k";
			StepSizeFull[3, 1] = 750.ToString();
			StepSizeFull[4, 0] = "8.33k";
			StepSizeFull[4, 1] = 833.ToString();
			StepSizeFull[5, 0] = "10k";
			StepSizeFull[5, 1] = 1000.ToString();
			StepSizeFull[6, 0] = "12.5k";
			StepSizeFull[6, 1] = 1250.ToString();
			StepSizeFull[7, 0] = "15k";
			StepSizeFull[7, 1] = 1500.ToString();
			StepSizeFull[8, 0] = "20k";
			StepSizeFull[8, 1] = 2000.ToString();
			StepSizeFull[9, 0] = "25k";
			StepSizeFull[9, 1] = 2500.ToString();
			StepSizeFull[10, 0] = "50k";
			StepSizeFull[10, 1] = 5000.ToString();
			StepSizeFull[11, 0] = "100k";
			StepSizeFull[11, 1] = "10000";

			// CTCSS Variable
			CTCSS[0] = "None";
			CTCSS[64] = "67.0Hz";
			CTCSS[65] = "69.3Hz";
			CTCSS[66] = "71.9Hz";
			CTCSS[67] = "74.4Hz";
			CTCSS[68] = "77.0Hz";
			CTCSS[69] = "79.7Hz";
			CTCSS[70] = "82.5Hz";
			CTCSS[71] = "85.4Hz";
			CTCSS[72] = "88.5Hz";
			CTCSS[73] = "91.5Hz";
			CTCSS[74] = "94.8Hz";
			CTCSS[75] = "97.4Hz";
			CTCSS[76] = "100.0Hz";
			CTCSS[77] = "103.5Hz";
			CTCSS[78] = "107.2Hz";
			CTCSS[79] = "110.9Hz";
			CTCSS[80] = "114.8Hz";
			CTCSS[81] = "118.8Hz";
			CTCSS[82] = "123.0Hz";
			CTCSS[83] = "127.3Hz";
			CTCSS[84] = "131.8Hz";
			CTCSS[85] = "136.5Hz";
			CTCSS[86] = "141.3Hz";
			CTCSS[87] = "146.2Hz";
			CTCSS[88] = "151.4Hz";
			CTCSS[89] = "156.7Hz";
			CTCSS[90] = "159.8Hz";
			CTCSS[91] = "162.2Hz";
			CTCSS[92] = "165.5Hz";
			CTCSS[93] = "167.9Hz";
			CTCSS[94] = "171.3Hz";
			CTCSS[95] = "173.8Hz";
			CTCSS[96] = "177.3Hz";
			CTCSS[97] = "179.9Hz";
			CTCSS[98] = "183.5Hz";
			CTCSS[99] = "186.2Hz";
			CTCSS[100] = "189.9Hz";
			CTCSS[101] = "192.8Hz";
			CTCSS[102] = "196.6Hz";
			CTCSS[103] = "199.5Hz";
			CTCSS[104] = "203.5Hz";
			CTCSS[105] = "206.5Hz";
			CTCSS[106] = "210.7Hz";
			CTCSS[107] = "218.1Hz";
			CTCSS[108] = "225.7Hz";
			CTCSS[109] = "229.1Hz";
			CTCSS[110] = "233.6Hz";
			CTCSS[111] = "241.8Hz";
			CTCSS[112] = "250.3Hz";
			CTCSS[113] = "254.1Hz";
			CTCSS[127] = "SEARCH";



			CTCSS[128] = "DCS 023";
			CTCSS[129] = "DCS 025";
			CTCSS[130] = "DCS 026";
			CTCSS[131] = "DCS 031";
			CTCSS[132] = "DCS 032";
			CTCSS[133] = "DCS 036";
			CTCSS[134] = "DCS 043";
			CTCSS[135] = "DCS 047";
			CTCSS[136] = "DCS 051";
			CTCSS[137] = "DCS 053";
			CTCSS[138] = "DCS 054";
			CTCSS[139] = "DCS 065";
			CTCSS[140] = "DCS 071";
			CTCSS[141] = "DCS 072";
			CTCSS[142] = "DCS 073";
			CTCSS[143] = "DCS 074";
			CTCSS[144] = "DCS 114";
			CTCSS[145] = "DCS 115";
			CTCSS[146] = "DCS 116";
			CTCSS[147] = "DCS 122";
			CTCSS[148] = "DCS 125";
			CTCSS[149] = "DCS 131";
			CTCSS[150] = "DCS 132";
			CTCSS[151] = "DCS 134";
			CTCSS[152] = "DCS 143";
			CTCSS[153] = "DCS 145";
			CTCSS[154] = "DCS 152";
			CTCSS[155] = "DCS 155";
			CTCSS[156] = "DCS 156";
			CTCSS[157] = "DCS 162";
			CTCSS[158] = "DCS 165";
			CTCSS[159] = "DCS 172";
			CTCSS[160] = "DCS 174";
			CTCSS[161] = "DCS 205";
			CTCSS[162] = "DCS 212";
			CTCSS[163] = "DCS 223";
			CTCSS[164] = "DCS 225";
			CTCSS[165] = "DCS 226";
			CTCSS[166] = "DCS 243";
			CTCSS[167] = "DCS 244";
			CTCSS[168] = "DCS 245";
			CTCSS[169] = "DCS 246";
			CTCSS[170] = "DCS 251";
			CTCSS[171] = "DCS 252";
			CTCSS[172] = "DCS 255";
			CTCSS[173] = "DCS 261";
			CTCSS[174] = "DCS 263";
			CTCSS[175] = "DCS 265";
			CTCSS[176] = "DCS 266";
			CTCSS[177] = "DCS 271";
			CTCSS[178] = "DCS 274";
			CTCSS[179] = "DCS 306";
			CTCSS[180] = "DCS 311";
			CTCSS[181] = "DCS 315";
			CTCSS[182] = "DCS 325";
			CTCSS[183] = "DCS 331";
			CTCSS[184] = "DCS 332";
			CTCSS[185] = "DCS 343";
			CTCSS[186] = "DCS 346";
			CTCSS[187] = "DCS 351";
			CTCSS[188] = "DCS 356";
			CTCSS[189] = "DCS 364";
			CTCSS[190] = "DCS 365";
			CTCSS[191] = "DCS 371";
			CTCSS[192] = "DCS 411";
			CTCSS[193] = "DCS 412";
			CTCSS[194] = "DCS 413";
			CTCSS[195] = "DCS 423";
			CTCSS[196] = "DCS 431";
			CTCSS[197] = "DCS 432";
			CTCSS[198] = "DCS 445";
			CTCSS[199] = "DCS 446";
			CTCSS[200] = "DCS 452";
			CTCSS[201] = "DCS 454";
			CTCSS[202] = "DCS 455";
			CTCSS[203] = "DCS 462";
			CTCSS[204] = "DCS 464";
			CTCSS[205] = "DCS 465";
			CTCSS[206] = "DCS 466";
			CTCSS[207] = "DCS 503";
			CTCSS[208] = "DCS 506";
			CTCSS[209] = "DCS 516";
			CTCSS[210] = "DCS 523";
			CTCSS[211] = "DCS 526";
			CTCSS[212] = "DCS 532";
			CTCSS[213] = "DCS 546";
			CTCSS[214] = "DCS 565";
			CTCSS[215] = "DCS 606";
			CTCSS[216] = "DCS 612";
			CTCSS[217] = "DCS 624";
			CTCSS[218] = "DCS 627";
			CTCSS[219] = "DCS 631";
			CTCSS[220] = "DCS 632";
			CTCSS[221] = "DCS 654";
			CTCSS[222] = "DCS 662";
			CTCSS[223] = "DCS 664";
			CTCSS[224] = "DCS 703";
			CTCSS[225] = "DCS 712";
			CTCSS[226] = "DCS 723";
			CTCSS[227] = "DCS 731";
			CTCSS[228] = "DCS 732";
			CTCSS[229] = "DCS 734";
			CTCSS[230] = "DCS 743";
			CTCSS[231] = "DCS 754";

			ModMode[0] = "AUTO";
			ModMode[1] = "FM";
			ModMode[2] = "NFM";
			ModMode[3] = "AM";
			ModMode[4] = "FMB";
			ModMode[5] = "WFM";

			SysType[1, 0] = "Conventional";
			SysType[2, 0] = "Mot 800Mhz Type I";
			SysType[3, 0] = "Mot Type II / P25";
			SysType[4, 0] = "EDACS Narrow / Wide";
			SysType[5, 0] = "EDACS SCAT";
			SysType[6, 0] = "LTR";
			SysType[7, 0] = "P25 Standard (Digital XT)";
			SysType[8, 0] = "P25 One Freq Trunk (Digital XT)";
			SysType[9, 0] = "MotoTRBO";
			SysType[10, 0] = "DMR One Freq";

			SysType[1, 1] = "CNV";
			SysType[2, 1] = "MOT1";
			SysType[3, 1] = "MOT2";
			SysType[4, 1] = "EDC";
			SysType[5, 1] = "EDS";
			SysType[6, 1] = "LTR";
			SysType[7, 1] = "P25S";
			SysType[8, 1] = "P25F";
			SysType[9, 1] = "TRBO";
			SysType[10, 1] = "DMR";

			SiteType[1, 0] = "Mot 800MHz Standard (Type II)";
			SiteType[2, 0] = "Mot 800MHz Splinter (Type II)";
			SiteType[3, 0] = "Mot 900MHZ Band";
			SiteType[4, 0] = "Mot VHF Band";
			SiteType[5, 0] = "Mot UHF Band";
			SiteType[6, 0] = "Mot P25/P25 Standard";
			SiteType[7, 0] = "Mot 800MHz Standard (Type I)";
			SiteType[8, 0] = "Mot 800MHz Splinter (Type I)";
			SiteType[9, 0] = "EDACS NARROW";
			SiteType[10, 0] = "EDACS Standard/Wide";
			SiteType[11, 0] = "EDACS SCAT";
			SiteType[12, 0] = "LTR";
			SiteType[13, 0] = "Mot Custom/Reband Type II"; // motorola type 2 custom
			SiteType[14, 0] = "P25 Standard (Digital XT)";
			SiteType[15, 0] = "P25 One Freq Trunk (Digital XT)";
			SiteType[16, 0] = "Mot Custom/Reband Type I"; // motorola type 1 custom
			SiteType[17, 0] = "MotoTRBO";
			SiteType[18, 0] = "DMR One-Freq";

			SiteType[1, 1] = "M82S";
			SiteType[2, 1] = "M82P";
			SiteType[3, 1] = "M92";
			SiteType[4, 1] = "MV2";
			SiteType[5, 1] = "MU2";
			SiteType[6, 1] = "MP25";
			SiteType[7, 1] = "M81S";
			SiteType[8, 1] = "M81P";
			SiteType[9, 1] = "EDN";
			SiteType[10, 1] = "EDW";
			SiteType[11, 1] = "EDS";
			SiteType[12, 1] = "LTR";
			SiteType[13, 1] = "M82C";
			SiteType[14, 1] = "P25S";
			SiteType[15, 1] = "P25F";
			SiteType[16, 1] = "M81C";
			SiteType[17, 1] = "TRB";
			SiteType[18, 1] = "DMR";

			strServiceSearch[0] = ".";
			strServiceSearch[1] = "PublicSafety";
			strServiceSearch[2] = "News";
			strServiceSearch[3] = "HAM";
			strServiceSearch[4] = "Marine";
			strServiceSearch[5] = "Railroad";
			strServiceSearch[6] = "Air";
			strServiceSearch[7] = "CB";
			strServiceSearch[8] = "FRS/GMRS";
			strServiceSearch[9] = "Racing";
			strServiceSearch[10] = "TV";
			strServiceSearch[11] = "FM";
			strServiceSearch[12] = "Special";
			strServiceSearch[13] = "Military";
			strServiceSearch[14] = "CUSTOM_1";
			strServiceSearch[15] = "CUSTOM_2";
			strServiceSearch[16] = "CUSTOM_3";
			strServiceSearch[17] = "CUSTOM_4";
			strServiceSearch[18] = "CUSTOM_5";
			strServiceSearch[19] = "CUSTOM_6";
			strServiceSearch[20] = "CUSTOM_7";
			strServiceSearch[21] = "CUSTOM_8";
			strServiceSearch[22] = "CUSTOM_9";
			strServiceSearch[23] = "CUSTOM_10";
			strServiceSearch[24] = "TONE_OUT";
			strServiceSearch[25] = "B_SCOPE";
			// rebanding steps

			strMcpStep[0] = "500";

			strMcpStep[1] = "625";

			strMcpStep[2] = "1000";

			strMcpStep[3] = "1250";

			strMcpStep[4] = "1500";

			strMcpStep[5] = "1875";

			strMcpStep[6] = "2000";

			strMcpStep[7] = "2500";

			strMcpStep[8] = "3000";

			strMcpStep[9] = "3125";

			strMcpStep[10] = "3500";

			strMcpStep[11] = "3750";

			strMcpStep[12] = "4000";

			strMcpStep[13] = "4375";

			strMcpStep[14] = "4500";

			strMcpStep[15] = "5000";

			strMcpStep[16] = "5500";

			strMcpStep[17] = "5625";

			strMcpStep[18] = "6000";

			strMcpStep[19] = "6250";

			strMcpStep[20] = "6500";

			strMcpStep[21] = "6875";

			strMcpStep[22] = "7000";

			strMcpStep[23] = "7500";

			strMcpStep[24] = "8000";

			strMcpStep[25] = "8125";

			strMcpStep[26] = "8500";

			strMcpStep[27] = "8750";

			strMcpStep[28] = "9000";

			strMcpStep[29] = "9375";

			strMcpStep[30] = "9500";

			strMcpStep[31] = "10000";

			BandData[0, 0] = "25";
			BandData[1, 0] = "26.965";
			BandData[2, 0] = "27.41";
			BandData[3, 0] = "28";
			BandData[4, 0] = "29.7";
			BandData[5, 0] = "50";
			BandData[6, 0] = "54";
			BandData[7, 0] = "72";
			BandData[8, 0] = "76";
			BandData[9, 0] = "88";
			BandData[10, 0] = "108";
			BandData[11, 0] = "137";
			BandData[12, 0] = "144";
			BandData[13, 0] = "148";
			BandData[14, 0] = "150.8";
			BandData[15, 0] = "162";
			BandData[16, 0] = "174";
			BandData[17, 0] = "216";
			BandData[18, 0] = "225";
			BandData[19, 0] = "380";
			BandData[20, 0] = "400";
			BandData[21, 0] = "406";
			BandData[22, 0] = "420";
			BandData[23, 0] = "450";
			BandData[24, 0] = "470";
			BandData[25, 0] = "763";
			BandData[26, 0] = "793";
			BandData[27, 0] = "806";
			BandData[28, 0] = "849.0125";
			BandData[29, 0] = "894.0125";
			BandData[30, 0] = "1240";

			BandData[0, 1] = "26.96";
			BandData[1, 1] = "27.405";
			BandData[2, 1] = "27.995";
			BandData[3, 1] = "29.68";
			BandData[4, 1] = "49.99";
			BandData[5, 1] = "53.98";
			BandData[6, 1] = "71.95";
			BandData[7, 1] = "75.995";
			BandData[8, 1] = "87.95";
			BandData[9, 1] = "107.9";
			BandData[10, 1] = "136.9916";
			BandData[11, 1] = "143.9875";
			BandData[12, 1] = "147.995";
			BandData[13, 1] = "150.7875";
			BandData[14, 1] = "161.995";
			BandData[15, 1] = "173.9875";
			BandData[16, 1] = "215.95";
			BandData[17, 1] = "224.98";
			BandData[18, 1] = "379.975";
			BandData[19, 1] = "399.9875";
			BandData[20, 1] = "405.9875";
			BandData[21, 1] = "419.9875";
			BandData[22, 1] = "449.9875";
			BandData[23, 1] = "469.9875";
			BandData[24, 1] = "512";
			BandData[25, 1] = "775.9937";
			BandData[26, 1] = "805.9937";
			BandData[27, 1] = "823.9875";
			BandData[28, 1] = "868.9875";
			BandData[29, 1] = "960";
			BandData[30, 1] = "1300";

			BandData[0, 2] = "AM";
			BandData[1, 2] = "AM";
			BandData[2, 2] = "AM";
			BandData[3, 2] = "NFM";
			BandData[4, 2] = "NFM";
			BandData[5, 2] = "NFM";
			BandData[6, 2] = "WFM";
			BandData[7, 2] = "FM";
			BandData[8, 2] = "WFM";
			BandData[9, 2] = "FMB";
			BandData[10, 2] = "AM";
			BandData[11, 2] = "NFM";
			BandData[12, 2] = "NFM";
			BandData[13, 2] = "NFM";
			BandData[14, 2] = "NFM";
			BandData[15, 2] = "NFM";
			BandData[16, 2] = "WFM";
			BandData[17, 2] = "NFM";
			BandData[18, 2] = "AM";
			BandData[19, 2] = "NFM";
			BandData[20, 2] = "NFM";
			BandData[21, 2] = "NFM";
			BandData[22, 2] = "NFM";
			BandData[23, 2] = "NFM";
			BandData[24, 2] = "NFM";
			BandData[25, 2] = "NFM";
			BandData[26, 2] = "NFM";
			BandData[27, 2] = "NFM";
			BandData[28, 2] = "NFM";
			BandData[29, 2] = "NFM";
			BandData[30, 2] = "NFM";

			BandData[0, 3] = "500";
			BandData[1, 3] = "500";
			BandData[2, 3] = "500";
			BandData[3, 3] = "2000";
			BandData[4, 3] = "1000";
			BandData[5, 3] = "2000";
			BandData[6, 3] = "5000";
			BandData[7, 3] = "500";
			BandData[8, 3] = "5000";
			BandData[9, 3] = "10000";
			BandData[10, 3] = "833";
			BandData[11, 3] = "1250";
			BandData[12, 3] = "500";
			BandData[13, 3] = "1250";
			BandData[14, 3] = "500";
			BandData[15, 3] = "1250";
			BandData[16, 3] = "5000";
			BandData[17, 3] = "2000";
			BandData[18, 3] = "2500";
			BandData[19, 3] = "1250";
			BandData[20, 3] = "1250";
			BandData[21, 3] = "1250";
			BandData[22, 3] = "1250";
			BandData[23, 3] = "1250";
			BandData[24, 3] = "1250";
			BandData[25, 3] = "625";
			BandData[26, 3] = "625";
			BandData[27, 3] = "1250";
			BandData[28, 3] = "1250";
			BandData[29, 3] = "1250";
			BandData[30, 3] = "2500";

			BandData[0, 4] = "Petroleum Products & Broadcast Pickup";
			BandData[1, 4] = "CB Radio";
			BandData[2, 4] = "Business & Forest Products";
			BandData[3, 4] = "10 Meter Amateur Band";
			BandData[4, 4] = "VHF Low Band";
			BandData[5, 4] = "6 Meter Amateur Band";
			BandData[6, 4] = "VHF TV Broadcast 2 – 4";
			BandData[7, 4] = "Intersystem & Astronomy";
			BandData[8, 4] = "VHF TV Broadcast 5 – 6";
			BandData[9, 4] = "FM Broadcast";
			BandData[10, 4] = "Aircraft Band";
			BandData[11, 4] = "Military Land Mobile";
			BandData[12, 4] = "2 Meter Amateur Band";
			BandData[13, 4] = "Military Land Mobile";
			BandData[14, 4] = "VHF High Band";
			BandData[15, 4] = "Federal Government";
			BandData[16, 4] = "TV Broadcast 7 – 13";
			BandData[17, 4] = "1.25 Meter Amateur Band";
			BandData[18, 4] = "UHF Aircraft Band";
			BandData[19, 4] = "Military Band";
			BandData[20, 4] = "Miscellaneous";
			BandData[21, 4] = "Federal Government Land Mobile";
			BandData[22, 4] = "70 cm Amateur Band";
			BandData[23, 4] = "UHF Standard Band";
			BandData[24, 4] = "UHF TV";
			BandData[25, 4] = "Public Service Band";
			BandData[26, 4] = "Public Service Band";
			BandData[27, 4] = "Public Service Band";
			BandData[28, 4] = "Public Service Band";
			BandData[29, 4] = "Public Service Band";
			BandData[30, 4] = "25 cm Amateur Band";

			varState[0, 0] = "00";
			varState[1, 0] = "AL";
			varState[2, 0] = "AK";
			varState[3, 0] = "AZ";
			varState[4, 0] = "AR";
			varState[5, 0] = "CA";
			varState[6, 0] = "CO";
			varState[7, 0] = "CT";
			varState[8, 0] = "DE";
			varState[9, 0] = "DC";
			varState[10, 0] = "FL";
			varState[11, 0] = "GA";
			varState[12, 0] = "GU";
			varState[13, 0] = "HI";
			varState[14, 0] = "ID";
			varState[15, 0] = "IL";
			varState[16, 0] = "IN";
			varState[17, 0] = "IA";
			varState[18, 0] = "KS";
			varState[19, 0] = "KY";
			varState[20, 0] = "LA";
			varState[21, 0] = "ME";
			varState[22, 0] = "MD";
			varState[23, 0] = "MA";
			varState[24, 0] = "MI";
			varState[25, 0] = "MN";
			varState[26, 0] = "MS";
			varState[27, 0] = "MO";
			varState[28, 0] = "MT";
			varState[29, 0] = "NE";
			varState[30, 0] = "NV";
			varState[31, 0] = "NH";
			varState[32, 0] = "NJ";
			varState[33, 0] = "NM";
			varState[34, 0] = "NY";
			varState[35, 0] = "NC";
			varState[36, 0] = "ND";
			varState[37, 0] = "OH";
			varState[38, 0] = "OK";
			varState[39, 0] = "OR";
			varState[40, 0] = "PA";
			varState[41, 0] = "PR";
			varState[42, 0] = "RI";
			varState[43, 0] = "SC";
			varState[44, 0] = "SD";
			varState[45, 0] = "TN";
			varState[46, 0] = "TX";
			varState[47, 0] = "UT";
			varState[48, 0] = "VT";
			varState[49, 0] = "VI";
			varState[50, 0] = "VA";
			varState[51, 0] = "WA";
			varState[52, 0] = "WV";
			varState[53, 0] = "WI";
			varState[54, 0] = "WY";
			varState[55, 0] = "CAN_AB";
			varState[56, 0] = "CAN_BC";
			varState[57, 0] = "CAN_MB";
			varState[58, 0] = "CAN_NF";
			varState[59, 0] = "CAN_NB";
			varState[60, 0] = "CAN_NS";
			varState[61, 0] = "CAN_NU";
			varState[62, 0] = "CAN_NW";
			varState[63, 0] = "CAN_ON";
			varState[64, 0] = "CAN_PE";
			varState[65, 0] = "CAN_QC";
			varState[66, 0] = "CAN_SK";
			varState[67, 0] = "CAN_YU";

			varState[0, 1] = "Off";
			varState[1, 1] = "Alabama";
			varState[2, 1] = "Alaska";
			varState[3, 1] = "Arizona";
			varState[4, 1] = "Arkansas";
			varState[5, 1] = "California";
			varState[6, 1] = "Colorado";
			varState[7, 1] = "Connecticut";
			varState[8, 1] = "Delaware";
			varState[9, 1] = "Dist.of Columbia";
			varState[10, 1] = "Florida";
			varState[11, 1] = "Georga";
			varState[12, 1] = "Guam";
			varState[13, 1] = "Hawaii";
			varState[14, 1] = "Idaho";
			varState[15, 1] = "Illinois";
			varState[16, 1] = "Indiana";
			varState[17, 1] = "Iowa";
			varState[18, 1] = "Kansas";
			varState[19, 1] = "Kentucky";
			varState[20, 1] = "Louisiana";
			varState[21, 1] = "Maine";
			varState[22, 1] = "Maryland";
			varState[23, 1] = "Massachusetts";
			varState[24, 1] = "Michigan";
			varState[25, 1] = "Minnesota";
			varState[26, 1] = "Mississippi";
			varState[27, 1] = "Missouri";
			varState[28, 1] = "Montana";
			varState[29, 1] = "Nebraska";
			varState[30, 1] = "Nevada";
			varState[31, 1] = "New Hampshire";
			varState[32, 1] = "New Jersey";
			varState[33, 1] = "New Mexico";
			varState[34, 1] = "New York";
			varState[35, 1] = "North Carolina";
			varState[36, 1] = "North Dakota";
			varState[37, 1] = "Ohio";
			varState[38, 1] = "Oklahoma";
			varState[39, 1] = "Oregon";
			varState[40, 1] = "Pennsylvania";
			varState[41, 1] = "Puerto Rico";
			varState[42, 1] = "Rhode Island";
			varState[43, 1] = "South Carolina";
			varState[44, 1] = "South Dakota";
			varState[45, 1] = "Tennessee";
			varState[46, 1] = "Texas";
			varState[47, 1] = "Utah";
			varState[48, 1] = "Vermont";
			varState[49, 1] = "Virgin Islands";
			varState[50, 1] = "Virginia";
			varState[51, 1] = "Washington";
			varState[52, 1] = "West Virginia";
			varState[53, 1] = "Wisconsin";
			varState[54, 1] = "Wyoming";
			varState[55, 1] = "Alberta";
			varState[56, 1] = "British Columbia";
			varState[57, 1] = "Manitoba";
			varState[58, 1] = "Newfoundland";
			varState[59, 1] = "New Brunswick";
			varState[60, 1] = "Nova Scotia";
			varState[61, 1] = "Nunavit";
			varState[62, 1] = "NW Territories";
			varState[63, 1] = "ONTARIO";
			varState[64, 1] = "P.E.I";
			varState[65, 1] = "Quebec";
			varState[66, 1] = "Saskachewan";
			varState[67, 1] = "Yukon";

		}
		public static int CheckTGIDSpace(ref int intSys)
		{
			int CheckTGIDSpaceRet = default;
			// checks to see how many more TGIDs can be entered in a system
			string strSYSID;
			int lngChan, lngNumChan = default;
			int intGroup;
			for (intGroup = 2; intGroup <= MaxGroups; intGroup++)
			{

				strSYSID = varSite[intSys, intGroup, 0, 10];
				if (!string.IsNullOrEmpty(strSYSID))
				{
					var loopTo = MaxChan;
					for (lngChan = 1; lngChan <= loopTo; lngChan++)
					{
						if ((ChanInfo[lngChan, 10] ?? "") == (strSYSID ?? ""))
						{
							lngNumChan = lngNumChan + 1;
						}
					}
				}
			}

			CheckTGIDSpaceRet = MaxScannerTrnChan - lngNumChan;
			return CheckTGIDSpaceRet;
		}
		public static string MakeOnOff(ref string strValue)
		{
			string MakeOnOffRet = default;
			// returns On or Off as a text string

			switch (Strings.UCase(strValue) ?? "")
			{
				case "1":

					MakeOnOffRet = "On";
					break;
				case "TRUE":

					MakeOnOffRet = "On";
					break;
				default:

					MakeOnOffRet = "Off";
					break;
			}

			return MakeOnOffRet;
		}
		public static long MakePositive(ref long intPos)
		{
			long MakePositiveRet = default;
			// always returns a positive number

			intPos = (long)Math.Round(Conversion.Val(intPos));

			if (intPos > 0L)
			{


				MakePositiveRet = intPos;
			}
			else
			{

				MakePositiveRet = 0L;
			}

			return MakePositiveRet;
		}

		public static string RemoveQuotes(ref string strInp)
		{
			string RemoveQuotesRet = default;

			RemoveQuotesRet = Strings.Replace(strInp, "\"", "", 1, Compare: CompareMethod.Binary);
			return RemoveQuotesRet;
		}

		public static string Kompressor(ref string strInput)
		{
			string KompressorRet = default;
			// automatically shrinks down long fields to below 16 chars
			string strField;

			strField = Strings.Trim(strInput);
			if (Strings.Len(strField) > 16) // remove spaces
			{
				strField = Strings.Replace(strField, " or ", "/", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, " ", "");
				strField = Strings.Replace(strField, ".", "");
			}
			if (Strings.Len(strField) > 16) // remove spaces
			{
				strField = Strings.Replace(strField, "Police Department", "PD", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Communications", "Comms", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Communication", "Comm", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Fire Department", "FD", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Ambulance", "Amb", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Police Dep", "PD", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Fire Dep", "FD", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Corporation", "Corp", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Business", "Biz", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Hospital", "Hosp", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "General", "Gen", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Military", "Mil", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Control", "Ctl", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Emergency", "EMG", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Information", "Info", Compare: CompareMethod.Text);

				strField = Strings.Replace(strField, "Intelligence", "INT", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Investigative", "INV", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Investigations", "Inv", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Investigation", "Inv", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Detective", "Det", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Organized", "Org", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Service", "Svc", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Surveillance", "Surv", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Tactical", "TAC", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Technician", "Tech", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Technical", "Tech", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Operations", "Ops", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Operation", "Op", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Enforcement", "Enf", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Channel", "Chn", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "District", "Dst", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Rescue", "Resc", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Vehicle", "Veh", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Canine", "K9", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Repeater", "Rep", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Traffic", "Traf", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Helicopter", "Hel", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Division", "Div", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "System", "Sys", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Dispatch", "Disp", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Fireground", "FireGrnd", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Maintenance", "Maint", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Talkgroup", "TG", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Inspector", "Insp", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Electrical", "Elec", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Special", "Spec", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Administration", "Adm", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Department", "Dep", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Police Department", "PD", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Amateur", "HAM", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Sanitation", "San", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Command Post", "CP", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Federal", "Fed", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Medical", "Med", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "University", "Univ", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "International", "Intl", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Generator", "Gen", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Government", "Govt", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Recreation", "Rec", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "County", "Cnty", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Primary", "Pri", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Identified", "Idnt", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Highway", "Hwy", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Townshipof", "TownOf", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Vehicular", "Veh", Compare: CompareMethod.Text);
			}
			if (Strings.Len(strField) > 16) // more aggresive compressing
			{
				strField = Strings.Replace(strField, "TownOf", "");
				strField = Strings.Replace(strField, "Ground", "Grnd", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "California", "CA.", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Southern", "South", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Western", "West", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Northern", "North", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Eastern", "East", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Private", "Pvt", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Govt", "Gov", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Stateof", "", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Systems", "Sys", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "System", "Sys", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Network", "Net", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Power", "Pwr", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Automatic", "Auto", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Battalion", "BN", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Terminal", "Trm", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Police", "PD", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Region", "Rgn", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Simplex", "SIM", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Mount", "Mnt", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Ministry", "Min", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Engineering", "Eng", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Television", "TV", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Station", "Stn", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "HWY", "HW", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Ranger", "Rng", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Commission", "COMM", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Supervisor", "Sprvsr", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Command", "Cmd", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Weather", "WX", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Search", "Srch", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Center", "Cen", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Centre", "Cen", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Aircraft", "AC", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Flight Level", "FL", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Tech", "Tek", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Conservation", "Cons", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Animal", "Anml", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Wildlife", "WLDLF", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Aircraft", "Plane", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Tower", "Twr", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Runway", "RW", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Airforce", "AF", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Canadian", "Cdn", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Repeater", "Rpt", Compare: CompareMethod.Text);
				strField = Strings.Replace(strField, "Structure", "Strct", Compare: CompareMethod.Text);

			}
			if (Strings.Len(strField) > 16) // more aggresive compressing
			{
				strField = Strings.Replace(strField, "Cityof", null, (int)CompareMethod.Text);
				strField = Strings.Replace(strField, "Townof", null, (int)CompareMethod.Text);
				strField = Strings.Replace(strField, "Downtown", "DwnTwn", (int)CompareMethod.Text, (int)CompareMethod.Text);
				strField = Strings.Replace(strField, "(", null, (int)CompareMethod.Text);
				strField = Strings.Replace(strField, ")", null, (int)CompareMethod.Text);
				strField = Strings.Replace(strField, "Simulcast", null, (int)CompareMethod.Text);
				strField = Strings.Replace(strField, "-", null, (int)CompareMethod.Text);
			}

			int argChopMode = 0;
			KompressorRet = MakeItKosherSilent(ref strField, ref argChopMode);
			return KompressorRet;
		}




		public static string SendCMD(ref string strCMD)
		{
			string SendCMDRet = default;

			var blnGotResponse = default(bool);
			int intLoopCount;
			string strInp;
			int intExtraTime;
			string strbuffer;
			var varByte = new byte[501];
			int intByte, intByteCnt;
			int intChkLinux, lngLoopTimeout;
			SendCMDRet = null;
			strbuffer = null;
			if (blnSendBusy == true)
				return SendCMDRet;

			// if this is a command that takes a long time, add extra time
			if (Conversions.ToBoolean(Strings.InStr(strCMD, "DSY") | Strings.InStr(strCMD, "CLR")))
			{
				intExtraTime = 25000;
			}
			else if (My.MyProject.Forms.frmCOMPort.Visible)
			{
				intExtraTime = -1950;
			}
			else
			{
				intExtraTime = 0;
			}
			// sends and receives a response
			string argstrMode = "A";
			IOGraphic(ref argstrMode);
			if (blnDebug == false)
				;

#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo errhandler' at character 106735


							Input:
							On Error GoTo errhandler

							 */
			if (My.MyProject.Forms.Form1.msc.IsOpen == false)
			{

				SendCMDRet = "-1";
				string argstrMode1 = "E";
				IOGraphic(ref argstrMode1);
				strCurOp = "Error, port could not be opened";
				blnSendBusy = false;
				intErrors += 1;
				sngErr += 1f;
				blnSendBusy = false;
				return SendCMDRet;
			}
			My.MyProject.Forms.Form1.msc.WriteLine(strCMD + Constants.vbCr);
			blnSendBusy = true;
			if (My.MyProject.Forms.Form1.Visible == true)
			{
				{
					var withBlock = My.MyProject.Forms.Form1;
					withBlock.lblOp.Text = strCurOp;
				}
			}
			else if (My.MyProject.Forms.frmCommsDownload.Visible == true)
			{
				{
					var withBlock1 = My.MyProject.Forms.frmCommsDownload;
					withBlock1.lblOp.Text = strCurOp;
				}
			}
			else if (My.MyProject.Forms.lblSiteNote.Visible == true)
			{
				My.MyProject.Forms.lblSiteNote.DispStat(ref strCurOp);
			}
			if (blnRmtCtlMode == false)
				strLog += "TX: " + strCMD + Constants.vbNewLine;
			// wait for a response

			lngLoopTimeout = 0;
			{
				var withBlock2 = My.MyProject.Forms.Form1;
				strbuffer = null;
				while (!(Strings.InStr(strbuffer, "\r") != 0 | blnGotResponse == true | My.MyProject.Forms.Form1.msc.IsOpen == false))
				{
					Application.DoEvents();
					// slow down if there are errors in the downlad
					if (sngErr != 0f)
					{
						DownloadCarefully = true;
					}
					if (DownloadCarefully)
					{
						System.Threading.Thread.Sleep(25);
					}
					else
					{
						System.Threading.Thread.Sleep(2);
					}
					if (My.MyProject.Forms.Form1.msc.IsOpen & blnRmtCtlMode)
					{
						if (!DownloadCarefully)
							System.Threading.Thread.Sleep(5);
						intByteCnt = My.MyProject.Forms.Form1.msc.BytesToRead;
						Array.Clear(varByte, 0, varByte.Length);
						My.MyProject.Forms.Form1.msc.Read(varByte, 0, intByteCnt);
						var loopTo = intByteCnt;
						for (intByte = 0; intByte <= loopTo; intByte++)
							strbuffer += Conversions.ToString(Strings.Chr(varByte[intByte]));
						strbuffer = Strings.Replace(strbuffer, "\0", null);
					}
					else if (My.MyProject.Forms.Form1.msc.IsOpen)
					{

						strbuffer += My.MyProject.Forms.Form1.msc.ReadExisting();
					}


					if (lngLoopTimeout >= 2000 + intExtraTime)
					{
						blnGotResponse = true;
						strbuffer += "-1";
						string argstrMode2 = "E";
						IOGraphic(ref argstrMode2);
						strCurOp = "Timeout error";
						sngErr += 1f;
						string argstrMsg = "Timeout Error";
						Mod996.GenLog(ref argstrMsg);
					}
					lngLoopTimeout += 1;

					if (Strings.InStr(strbuffer, "\r") == 0 & blnRmtCtlMode == false) // wait a bit if a response hasnt come yet
					{
						System.Threading.Thread.Sleep(1);
					}
				}
			}

			blnSendBusy = false;
			if (My.MyProject.Forms.Form1.Visible == true & blnRmtCtlMode == false)
			{
				long localMakePositive() { long argintPos = Strings.Len(strbuffer) - 1; var ret = MakePositive(ref argintPos); return ret; }

				strLog += "RX: " + Strings.Left(strbuffer, (int)localMakePositive()) + Constants.vbNewLine + Constants.vbNewLine;
				My.MyProject.Forms.Form1.WriteStats();
			}
			else if (My.MyProject.Forms.frmCommsDownload.Visible == true & blnRmtCtlMode == false)
			{
				long localMakePositive1() { long argintPos1 = Strings.Len(strbuffer) - 1; var ret = MakePositive(ref argintPos1); return ret; }

				strLog += "RX: " + Strings.Left(strbuffer, (int)localMakePositive1()) + Constants.vbNewLine + Constants.vbNewLine;
				My.MyProject.Forms.frmCommsDownload.WriteStats();
			}
			if (Strings.Len(strbuffer) > 4)
			{
				long localMakePositive2() { long argintPos2 = Strings.InStr(strbuffer, ","); var ret = MakePositive(ref argintPos2); return ret; }

				strbuffer = Strings.Right(strbuffer, (int)(Strings.Len(strbuffer) - localMakePositive2())); // remove first command response
				strbuffer = Strings.Replace(strbuffer, "\r", null); // remove CR
			}
			SendCMDRet = strbuffer;

			if (intErrors >= 6 & blnRmtCtlMode == true) // abort remote control mode if too many errors
			{
				My.MyProject.Forms.frmCtlSetup.StopCOMMS();
			}
			return SendCMDRet;
		errhandler:
			;

			My.MyProject.Forms.Form1.msc.Close();
			sngErr += 1f;
			strLog += "Error " + Information.Err().Number;
		}

		public static string SendNetCMD(ref string strCMD)
		{
			string SendNetCMDRet = default;
			// retrieves a document from the INTERNET

			// Get HTML data
			var client = new WebClient();


			string strResult = null;
			try
			{
				var data = client.OpenRead(strCMD);
				var reader = new StreamReader(data);
				strResult = reader.ReadLine();
			}
			catch
			{
				// didnt work
				strResult = "ERROR";
			}
			SendNetCMDRet = strResult;
			return SendNetCMDRet;
		}
		public static bool RemoteMode()
		{
			bool RemoteModeRet = default;
			// nags user and returns true if the program
			// is currently in remote control mode
			if (blnRmtCtlMode == true)
			{
				Interaction.MsgBox("FreeSCAN currently has a Virtual Control window open. FreeSCAN cannot proceed until this window is closed.");

				RemoteModeRet = true;
			}

			return RemoteModeRet;
		}
		public static string FormatFreq(ref double dblFreq)
		{
			string FormatFreqRet = default;
			FormatFreqRet = dblFreq.ToString("###0.00000");
			return FormatFreqRet;
		}
		public static bool IsValidChan(ref string strID)
		{
			bool IsValidChanRet = default;
			// returns true if a frequency or TGID is numerically valid
			string strBuff;

			IsValidChanRet = true;
			if (blnDebug == false)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 114208


							Input:
							On Error Resume Next

							 */
			strBuff = strID;
			strBuff = Strings.Replace(strBuff, "-", "");
			// a small i is acceptable as a first letter
			if (Strings.Left(strBuff, 1) == "i" | Strings.Left(strBuff, 1) == "D")
			{
				IsValidChanRet = true;
				return IsValidChanRet;
			}
			if (Information.IsNumeric(strBuff) == false | Conversion.Val(strBuff) < 0.5d)
			{
				// Nuke it

				IsValidChanRet = false;
			}

			return IsValidChanRet;
		}

		public static void ExpandChanArray()
		{
			// Expands memory available to store channels
			if (blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 114983


							Input:
							On Error Resume Next

							 */
			var chanTemp = new string[2, 2];
			chanTemp = new string[MaxChan + 1, 31];
			int intChan, intParam, intNewMax;
			if (MaxChan < 30766) // expand by 2000 channels
			{
				intNewMax = MaxChan + 2000;
			}
			else
			{
				intNewMax = 32766;
			}
			var loopTo = MaxChan;
			for (intChan = 0; intChan <= loopTo; intChan++)
			{
				for (intParam = 0; intParam <= MaxChanSetting; intParam++)
					chanTemp[intChan, intParam] = ChanInfo[intChan, intParam];
			}
			// Erase ChanInfo
			ChanInfo = new string[intNewMax + 1, 31];
			// copy the data back
			var loopTo1 = MaxChan;
			for (intChan = 0; intChan <= loopTo1; intChan++)
			{
				for (intParam = 0; intParam <= MaxChanSetting; intParam++)
					ChanInfo[intChan, intParam] = chanTemp[intChan, intParam];
			}


			MaxChan = intNewMax;
		}

		public static string GetTempFileName()
		{
			string GetTempFileNameRet = default;
			string returnValue;

			returnValue = Path.GetTempFileName();
			GetTempFileNameRet = returnValue;
			return GetTempFileNameRet;
		}
		public static void SetDLMode()
		{
			// Sets the flag to download carefully or not depending on prefs
			string argstrValue = Interaction.GetSetting("FreeSCAN", "Settings", "Careful", "1");
			DownloadCarefully = MakeBoolean(ref argstrValue);
		}
		public static void MarkChange()
		{
			// When a file is changed, the current system
			// is flagged to indicate it has been changed
			// and the file saved flag reset
			varSite[intCurrentSys, 0, 0, 34] = "1";
			blnChgSaved = false;
		}
		public static void InsertGliDX(string SysID, string TGID)
		{
			// Inserts another entry in the global TGID system lockout
			int iPos, iMax;
			bool bFound = false;
			var chanTemp = new string[2, 2];
			int intNewMax;
			iMax = Information.UBound(GliDX);
			var loopTo = iMax;
			for (iPos = 0; iPos <= loopTo; iPos++)
			{
				if (string.IsNullOrEmpty(GliDX[iPos, 0]))
				{
					bFound = true;
					break;
				}
			}
			if (!bFound) // we may have to expand the array
			{
				if (iMax < 32000)
				{
					// make a backup copy of orig variable
					chanTemp = new string[iMax + 1, 2];
					var loopTo1 = iMax;
					for (iPos = 0; iPos <= loopTo1; iPos++)
					{
						chanTemp[iPos, 0] = GliDX[iPos, 0];
						chanTemp[iPos, 1] = GliDX[iPos, 1];
					}

					// expand by 200 channels
					if (iMax < 30766)
					{
						intNewMax = iMax + 200;
					}
					else
					{
						intNewMax = 32766;
					}
					GliDX = new string[intNewMax + 1, 2];


					// copy the data back
					var loopTo2 = iMax;
					for (iPos = 0; iPos <= loopTo2; iPos++)
					{
						GliDX[iPos, 0] = chanTemp[iPos, 0];
						GliDX[iPos, 1] = chanTemp[iPos, 1];
					}

					iPos = iMax + 1;
				}
				else // can't find a free spot, just exit this data isnt that important
				{
					return;
				}
			}
			// finally, save the data
			GliDX[iPos, 0] = SysID;
			GliDX[iPos, 1] = TGID;
		}
		public static void DisableCCO(string sModel, bool bLeaveInPRGmode)
		{
			// Disable control channel output of XT scanners
			string sBuff;
			string[] sCmd;
			if (My.MyProject.Forms.Form1.msc.IsOpen == false)
				return; // 
			sBuff = Interaction.GetSetting("FreeSCAN", "Settings", "ForceCCO", "1");
			if (sBuff == "0") // user does not want this feature
			{
				return;
			}
			try
			{
				if (Strings.InStr(sModel, "XT") != 0 | sModel == "BCT15X")
				{
					// An XT model
					string argstrCMD = "PRG";
					sBuff = SendCMD(ref argstrCMD);
					string argstrCMD1 = "SCN";
					sBuff = SendCMD(ref argstrCMD1);
					// Force CCO off
					sCmd = Strings.Split(sBuff, ",");
					if (Information.UBound(sCmd) == 20)
					{
						// Was it even on? if so disable it
						if (sCmd[2] == "1" | sCmd[2] == "2")
						{
							string argstrMsg = "Forced Control Channel Ouput to OFF";
							Mod996.GenLog(ref argstrMsg);
							sCmd[2] = "0";
							sBuff = "SCN," + Strings.Join(sCmd, ",");
							sBuff = SendCMD(ref sBuff);
							if (sBuff != "OK")
							{
								Interaction.MsgBox("Error disabling control channel output. You may receive further error messages or crashes. It is recommended that you disable this via front panel.", MsgBoxStyle.Exclamation);
							}
						}
					}
					if (!bLeaveInPRGmode)
					{
						string argstrCMD2 = "EPG";
						sBuff = SendCMD(ref argstrCMD2);
					}
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("Error attempting to disable control channel output." + ex.Message, MsgBoxStyle.Critical);
			}
		}
		public static bool COMPortExists()
		{
			bool COMPortExistsRet = default;
			COMPortExistsRet = false;
			// Verifies that the currently selected COM port still exists before trying to access it

			var ComPorts = new int[256];
			int cnt = 0;
			foreach (string sp in My.MyProject.Computer.Ports.SerialPortNames)
			{
				if ((My.MyProject.Forms.Form1.msc.PortName ?? "") == (sp ?? ""))
				{
					COMPortExistsRet = true;
					return COMPortExistsRet;
				}
			}
			// Bitch at user
			Interaction.MsgBox("FreeSCAN is unable to access " + My.MyProject.Forms.Form1.msc.PortName + ". Check your settings and try again.", MsgBoxStyle.Critical);
			return COMPortExistsRet;
		}
	}
}