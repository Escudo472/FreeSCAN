using System;
using System.Drawing;
using System.Windows.Forms;
using VB = Microsoft.VisualBasic;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class Form1 : Form
	{
		private bool oktogo;
		private float intTx, intRx;
		private int[] intSystems = new int[701];
		private int intMemCheckCnt;
		private string strSQL, strVOL, strBKL;
		public int intTimer;
		public void LoadPrefs()
		{

			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 448


							Input:
							On Error Resume Next

							 */
			string[] strPrefs;
			string x;
			x = Interaction.GetSetting("FreeSCAN", "Settings", "UploadPref", "");
			strPrefs = Strings.Split(x, ",");
			if (Information.UBound(strPrefs) == 5)
			{
				chkUploadCustomSettings.Checked = Module1.MakeBoolean(ref strPrefs[0]);
				chkAnalog.Checked = Module1.MakeBoolean(ref strPrefs[1]);
				chkGlobalLO.Checked = Module1.MakeBoolean(ref strPrefs[2]);
				chkSysQK.Checked = Module1.MakeBoolean(ref strPrefs[3]);
				chkResume.Checked = Module1.MakeBoolean(ref strPrefs[4]);
			}

		}
		public string MakeDelay(string strDelay, bool blnXT)
		{
			string MakeDelayRet = default;
			// Takes a delay input from the program and confirms that it is compatible with the scanner it is being uploaded to
			if (blnXT == true)
			{
				switch (strDelay ?? "")
				{
					case "3":
						strDelay = "2";
						break;
					case "4":
						strDelay = "5";
						break;

				}
			}
			else if (Conversion.Val(strDelay) < 0d)
			{
				strDelay = "0";
			}
			else if (Conversion.Val(strDelay) > 5d)
			{
				strDelay = "5";
			}
			if (string.IsNullOrEmpty(strDelay))
				strDelay = "0";
			MakeDelayRet = strDelay;
			return MakeDelayRet;
		}
		public void SavePrefs()
		{
			string strArray, C;
			// build the array
			C = ",";
			strArray = chkUploadCustomSettings.Checked + C + chkAnalog.Checked + C + chkGlobalLO.Checked + C + chkSysQK.Checked + C;
			strArray += chkResume.Checked + C + "0"; // 0 is reserv
			Interaction.SaveSetting("FreeSCAN", "Settings", "UploadPref", strArray);
		}
		public void QGLUL396(ref int intIndex, ref int intSystem)
		{
			string strBuff, strQGL;
			int cnt;
			string strBuff1;
			strQGL = null;
			strBuff = Module1.varSite[intSystem, 0, 0, 8];
			if (Strings.Len(strBuff) == 10)
			{
				for (cnt = 1; cnt <= 10; cnt++)
				{

					strBuff1 = Strings.Mid(strBuff, cnt, 1);

					if (strBuff1 == "1")
					{
						strQGL = strQGL + "1";
					}
					else
					{
						strQGL = strQGL + "2";
					}
				}
			}
			else
			{
				strQGL = "1111111111";
			}


			string argstrCMD = "QGL," + intIndex + "," + strQGL;
			strBuff = Module1.SendCMD(ref argstrCMD);
		}
		public void CheckMem(ref string strMode)
		{
			// checks to see how much memory there is left on the scanner
			int intMem;

			if (strMode == "C") // in channel mode, only run every , um, 5 times?
			{

				if (intMemCheckCnt < 7)
				{

					intMemCheckCnt = intMemCheckCnt + 1;
					return;
				}
				else
				{

					intMemCheckCnt = 0;
				}
			}

			if (msc.IsOpen == false)
				return;
			string strBuff;

			string argstrCMD = "MEM";
			strBuff = Module1.SendCMD(ref argstrCMD);

			int argintParam = 1;
			intMem = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strBuff, ref argintParam)));
			{
				var withBlock = lblMemUsed;
				withBlock.Text = intMem + "%";
				if (intMem < 92)
				{
					withBlock.ForeColor = ColorTranslator.FromOle(0x0);
					withBlock.Font = VB.Compatibility.VB6.Support.FontChangeBold(withBlock.Font, false);
				}
				else
				{
					withBlock.ForeColor = ColorTranslator.FromOle(0xFF);
					withBlock.Font = VB.Compatibility.VB6.Support.FontChangeBold(withBlock.Font, true);
				}
			}
		}
		public void Upload396(string strMDL)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 4671


							Input:
							On Error GoTo criticerror

							 */
			var strCMD = new string[6];
			string strModMode, strName, strChanName, Response;
			string strQK;
			int intToneLock, intGroup, intChan, intGroupIndex;
			int intIndex = default, intSystem = default, intChannelIndex = default;
			int intEMG, intDelay, intAtt, intLockout, intDataSkip, intCTCSS;
			int intHoldTime, intLO;
			double dblFreq;
			int intPri;
			int intAlert, intTrunkChan;
			string ResponseCode;
			int intConCh, intEDACSFormat, intStatusBit, intIDMode, intEndCode, intICALL, intFleetMap;
			string strCustFleetMap, C;
			var intBase = new double[3];
			var intOffset = new double[3];
			var intMStep = new double[3];
			string strSysType;
			int cnt, x, intSeqIndex, intList, intGPSEnable;
			string strStartKey;
			int intSite, intSiteIndex;
			double strLong, strLat, strRange;
			int intEmgAlertLevel, intEmgAlertType;
			string[] strBuff;
			string strBuff1;
			int intGrpSite, intStep;
			var strbuff2 = new string[5];
			bool Bln246, blnBR330T, blnAnalog;
			string strQGL;
			bool Bln396 = default, bln230, blnSkipGroup, blnSysOK;
			int intDigCode;
			int MemErrCount = 0;
			Module1.strCurOp = "";
			Module1.strLog = "";
			initForm();

			C = ",";
			blnBR330T = false;
			bln230 = false;
			Bln246 = false;
			// load programming onto radio

			My.MyProject.Forms.frmQKEdit.Visible = false;

			ResponseCode = strMDL;
			strName = strMDL;
			if (ResponseCode == "-1" | string.IsNullOrEmpty(ResponseCode))
			{
				Response = ((int)Interaction.MsgBox("Unable to establish communications with scanner. Please review your COM port settings.")).ToString();
				mnuScannerCOMPort_Click(mnuScannerCOMPort, new EventArgs());
				return;
			}
			else if (Strings.InStr(Module1.SupportedScanners, ResponseCode) == 0)
			{
				Response = ((int)Interaction.MsgBox("This version of FreeSCAN is only compatible with the " + Module1.SupportedScanners + " scanners.It will not work with other types. Code Received: " + ResponseCode, MsgBoxStyle.Exclamation)).ToString();

				string argstrCMD = "EPG";
				Response = Module1.SendCMD(ref argstrCMD);
				msc.Close();
				return;
			}

			// set whether to upload digital channels to an analog scanner
			if ((int)chkAnalog.CheckState == 1 & Strings.InStr(ResponseCode, "396") == 0)
			{
				blnAnalog = true;
			}
			else
			{
				blnAnalog = false;
			}

			// erase radio
			if (msc.IsOpen == false)
				msc.Open();
			Module1.strLog += Module1.strProgTitle + Constants.vbNewLine;


			string argstrCMD1 = "PRG";
			ResponseCode = Module1.SendCMD(ref argstrCMD1);
			if (ResponseCode != "OK")
			{
				Interaction.MsgBox("Unable to enter programming mode. Please exit menu mode or correct other scanner problem before attempting to program.");
				msc.Close();
				return;
			}

			SetWriteMode();
			if (Strings.InStr(strName, "246") != 0)
			{
				Bln246 = true;
			}
			else if (Strings.InStr(strName, "230") != 0)
			{
				Bln246 = true;
				bln230 = true;
			}
			else if (Strings.InStr(strName, "396") != 0)
			{
				Bln396 = true;
			}
			if (strName == "UBR330T" | strName == "BR330T" | strName == "UBC3500XLT")
			{
				blnBR330T = true;
			}
			if (Bln396 | blnBR330T)
			{
				SaveVolSql(strMDL);
			}

			// insert radio settings.
			string argstrMode = "";
			CheckMem(ref argstrMode);
			if ((int)chkUploadCustomSettings.CheckState == 1)
			{
				Module1.strCurOp = "Sending scanner settings...";
				if (!string.IsNullOrEmpty(Module1.RadioSetting[85]))
				{

					string argstrCMD2 = "BLT," + Strings.UCase(Module1.RadioSetting[85]);
					Response = Module1.SendCMD(ref argstrCMD2); // backlight
				}
				strBuff1 = Module1.RadioSetting[3];
				if (Bln246 == true & strBuff1 == "2")
					strBuff1 = "1";
				string argstrCMD3 = "PRI," + strBuff1;
				Response = Module1.SendCMD(ref argstrCMD3); // priority mode
				string argstrCMD4 = "BSV," + Module1.MakeBinary(ref Module1.RadioSetting[86]);
				Response = Module1.SendCMD(ref argstrCMD4); // battery save
				strBuff = Strings.Split(Module1.RadioSetting[71], "\t");

				if (Bln246 == false & bln230 == false)
				{
					CommonWX(strName);
				}
				else
				{
					Send246WX();
				}
				if (Bln246 == false)
				{
					string argstrCMD5 = "AGV," + Module1.RadioSetting[25] + C + Module1.RadioSetting[26];
					Response = Module1.SendCMD(ref argstrCMD5); // auto gain  setting
					string argstrCMD6 = "KBP," + Module1.RadioSetting[4];
					Response = Module1.SendCMD(ref argstrCMD6); // key beep
					ToneUL396();
					string argstrCMD7 = "CNT," + Module1.RadioSetting[29];
					Response = Module1.SendCMD(ref argstrCMD7); // lcd contrast
					string argstrCMD8 = "OMS," + Module1.RadioSetting[5] + "," + Module1.RadioSetting[6] + C + Module1.RadioSetting[22] + C + Module1.RadioSetting[23];
					Response = Module1.SendCMD(ref argstrCMD8); // opening message
				}
				else
				{
					strBuff1 = Module1.RadioSetting[4];
					if (strBuff1 == "99")
					{
						strBuff1 = "0"; // off
					}
					else
					{
						strBuff1 = "1";
					} // on
					string argstrCMD9 = "KBP," + strBuff1;
					Response = Module1.SendCMD(ref argstrCMD9); // key beep
					string argstrCMD10 = "OMS," + Module1.RadioSetting[5] + "," + Module1.RadioSetting[6];
					Response = Module1.SendCMD(ref argstrCMD10);
				}
				// AGC
				if (blnBR330T == false & Bln246 == false)
				{
					CommonAGC(); // send advanced agc settings
				}
				// Search/Close Call Settings
				intDelay = (int)Math.Round(Conversion.Val(MakeDelay(Module1.RadioSetting[21], false)));
				if (Bln246 == false)
				{
					strCMD[0] = "SCO," + Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.RadioSetting[17])), 1] + C + Module1.RadioSetting[18] + C + Module1.RadioSetting[33] + C;
					strCMD[1] = intDelay + "," + Module1.RadioSetting[40] + C + Module1.RadioSetting[24] + C + Module1.RadioSetting[43] + C;
					if (blnBR330T == false)
					{
						strCMD[2] = Module1.RadioSetting[41] + C + "AUTO,8," + Module1.RadioSetting[32];
					}
					else
					{
						strCMD[2] = Module1.RadioSetting[41] + C + C + C + Module1.RadioSetting[32];
					}
					string argstrCMD11 = strCMD[0] + strCMD[1] + strCMD[2];
					Response = Module1.SendCMD(ref argstrCMD11); // close call settings
				}
				else
				{
					strbuff2[0] = Strings.Left(Module1.RadioSetting[43], 1);
					// modmode
					strbuff2[1] = Module1.RadioSetting[18];
					if (strbuff2[1] == "WFM")
						strbuff2[1] = "FM";
					strCMD[0] = "SCO," + Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.RadioSetting[17])), 1] + C + strbuff2[1] + C + Module1.RadioSetting[33] + C;
					strCMD[1] = intDelay + "," + Module1.RadioSetting[40] + C + Module1.RadioSetting[24] + C + strbuff2[2] + C;
					strCMD[2] = Module1.RadioSetting[41] + C + Module1.RadioSetting[32];
					string argstrCMD12 = strCMD[0] + strCMD[1] + strCMD[2];
					Response = Module1.SendCMD(ref argstrCMD12);
				} // close call settings
				if (Response == "ERR")
				{
					Module1.sngErr = Module1.sngErr + 1f;
					string argstrMsg = "SCO CMD Error";
					Mod996.GenLog(ref argstrMsg);
				}
				// even more close call settings
				if (Bln246 == false)
				{
					strCMD[0] = "CLC," + Module1.RadioSetting[7] + C + Module1.RadioSetting[8] + C + Module1.RadioSetting[27] + C + Module1.RadioSetting[13] + C + Module1.RadioSetting[15] + C;
					strCMD[1] = Module1.RadioSetting[11] + C + Module1.RadioSetting[14];
					string argstrCMD13 = strCMD[0] + strCMD[1];
					Response = Module1.SendCMD(ref argstrCMD13);
					if (Response == "ERR")
					{
						Module1.sngErr = Module1.sngErr + 1f;
						string argstrMsg1 = "Close Call setting error";
						Mod996.GenLog(ref argstrMsg1);
					}
				}
				else
				{
					strBuff1 = "";
					strBuff1 = Conversion.Val(Strings.Left(Module1.RadioSetting[14], 1)).ToString(); // vhf
					strBuff1 = strBuff1 + Conversion.Val(Strings.Mid(Module1.RadioSetting[14], 3, 1)); // air band
					strBuff1 = strBuff1 + Conversion.Val(Strings.Mid(Module1.RadioSetting[14], 4, 1)); // vhf
					strBuff1 = strBuff1 + Conversion.Val(Strings.Mid(Module1.RadioSetting[14], 6, 1)); // uhf
					strBuff1 = strBuff1 + Conversion.Val(Strings.Mid(Module1.RadioSetting[14], 7, 1)); // 800mhz+
																									   // cc mode
					strbuff2[0] = Module1.RadioSetting[7];
					// If strbuff2(0) = "2" Then strbuff2(0) = 1'this was to the old firmware

					strCMD[0] = "CLC," + strbuff2[0] + C + Module1.RadioSetting[8] + C + Module1.RadioSetting[27] + C + strBuff1;

					Response = Module1.SendCMD(ref strCMD[0]);
					if (Response == "ERR")
					{
						Module1.sngErr = Module1.sngErr + 1f;
						string argstrMsg2 = "Can't set Close Call - May need to upgrade firmware";
						Mod996.GenLog(ref argstrMsg2);
					}
				}

				lstSystems.Enabled = true;
				// broadcast screen settings
				if (Bln246 == false)
				{
					x = 0;
					for (cnt = 0; cnt <= 19; cnt += 2)
					{
						x = x + 1;
						if (x == 10)
							x = 0;

						strCMD[0] = "BBS," + x + C + Conversion.Val(Module1.RadioSetting[51 + cnt]) * 10000d + C + Conversion.Val(Module1.RadioSetting[52 + cnt]) * 10000d;

						Response = Module1.SendCMD(ref strCMD[0]);
					}
					// service search settings
					for (x = 1; x <= 12; x++)
					{
						strCMD[0] = "SSP," + x + C + MakeDelay(Module1.strSS[x, 2], false) + C + Module1.strSS[x, 3] + C + Module1.strSS[x, 4] + C + Module1.strSS[x, 8];
						Response = Module1.SendCMD(ref strCMD[0]);
					}
				}


				// custom search ranges
				Module1.strCurOp = "Sending custom search range settings...";
				for (x = 1; x <= 10; x++)
					strCMD[5] = strCMD[5] + Module1.FlipIt(ref Module1.CustSearch[x, 8]);
				string argstrCMD14 = "CSG," + strCMD[5];
				Response = Module1.SendCMD(ref argstrCMD14);
				for (x = 1; x <= 10; x++)
				{
					intChan = x;
					if (intChan == 10)
						intChan = 0;
					intDelay = (int)Math.Round(Conversion.Val(MakeDelay(Module1.CustSearch[x, 6], false)));
					if (Bln246 == false)
					{
						strCMD[0] = "CSP," + intChan + C + Module1.CustSearch[x, 0] + C + Conversion.Val((Conversions.ToDouble(Module1.CustSearch[x, 1]) * 10000d).ToString()) + C + Conversion.Val((Conversions.ToDouble(Module1.CustSearch[x, 2]) * 10000d).ToString()) + C;
						strCMD[1] = Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.CustSearch[x, 3])), 1] + C + Module1.CustSearch[x, 4] + C + Module1.CustSearch[x, 5] + C;
						strCMD[2] = intDelay + C + Module1.CustSearch[x, 7] + C + Module1.CustSearch[x, 9] + C + Module1.CustSearch[x, 15] + C;
						if (blnBR330T == false)
						{
							strCMD[3] = Module1.CustSearch[x, 10] + C + Module1.APCOMode + C + Module1.APCOThreshold;
						}
						else
						{
							strCMD[3] = Module1.CustSearch[x, 10] + C + C;
						}
						string argstrCMD15 = strCMD[0] + strCMD[1] + strCMD[2] + strCMD[3];
						Response = Module1.SendCMD(ref argstrCMD15);
					}
					else
					{
						strbuff2[1] = Module1.CustSearch[x, 4];
						if (strbuff2[1] == "WFM")
							strbuff2[1] = "FM";
						strCMD[0] = "CSP," + intChan + C + Module1.CustSearch[x, 0] + C + Conversion.Val((Conversions.ToDouble(Module1.CustSearch[x, 1]) * 10000d).ToString()) + C + Conversion.Val((Conversions.ToDouble(Module1.CustSearch[x, 2]) * 10000d).ToString()) + C;
						strCMD[1] = Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.CustSearch[x, 3])), 1] + C + strbuff2[1] + C + Module1.CustSearch[x, 5] + C;
						strCMD[2] = intDelay + C + Module1.CustSearch[x, 7];
						string argstrCMD16 = strCMD[0] + strCMD[1] + strCMD[2];
						Response = Module1.SendCMD(ref argstrCMD16);
					}
				}
			} // send custom scanner settings


			if ((int)chkGlobalLO.CheckState == 1)
			{
				// locked out frequency ranges
				Module1.strCurOp = "Sending Global Frequency Lockouts...";
				for (x = 1; x <= Module1.MaxSearchLockout; x++)
				{

					if (!string.IsNullOrEmpty(Module1.strSearchLockout[x]) & Conversions.ToDouble(Module1.strSearchLockout[x]) != 0d)
					{


						string argstrCMD17 = "LOF," + Conversion.Val((Conversions.ToDouble(Module1.strSearchLockout[x]) * 10000d).ToString());
						Response = Module1.SendCMD(ref argstrCMD17);
						string argstrMode1 = "C";
						CheckMem(ref argstrMode1);
					}
				}
			}
			// find out which sites we are doing
			var loopTo = lstSystems.Items.Count - 1;
			for (intList = 0; intList <= loopTo; intList++)
			{
				blnSysOK = true;
				lstSystems.SelectedIndex = intList;
				if (lstSystems.GetItemChecked(intList) == true)
				{
					// Approve this site for this scanner
					if (Module1.varSite[intSystem, 0, 0, 3] == "8")
					{
						blnSysOK = false;
						string argstrMsg3 = "System " + Module1.varSite[intSystem, 0, 0, 1] + " is a P25 Single Frequency Trunk system and is only supported by the BCD396XT, BCD325P2, BCD996P2 and the BCD996XT. As a result, it will not get uploaded.";
						Mod996.GenLog(ref argstrMsg3);
						Module1.sngErr = Module1.sngErr + 1f;
					}
					else if (Module1.varSite[intSystem, 0, 0, 3] == "7" & blnAnalog)
					{
						blnSysOK = false;
						string argstrMsg4 = "System " + Module1.varSite[intSystem, 0, 0, 1] + " is a P25 system and is only supported by the digital scanners. As a result, it will not get uploaded.";
						Mod996.GenLog(ref argstrMsg4);
						Module1.sngErr = Module1.sngErr + 1f;
					}
					intSystem = intSystems[intList];
					if (Module1.varSite[intSystem, 0, 0, 3] == "1")
					{
						// create system, store
						Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]);
						string argstrCMD18 = "CSY,CNV";
						intIndex = (int)Math.Round(Conversion.Val(Module1.SendCMD(ref argstrCMD18)));
						// Begin applying site setting
						// begin translating
						Module1.intSitesFound = Module1.intSitesFound + 1f;
						strName = Module1.varSite[intSystem, 0, 0, 1];
						strQK = Module1.varSite[intSystem, 0, 0, 4];
						intHoldTime = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 5]));
						intLockout = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 2]));
						intDelay = (int)Math.Round(Conversion.Val(MakeDelay(Module1.varSite[intSystem, 0, 0, 6], false)));
						intDataSkip = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 9]));
						intEMG = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 8]));
						Module1.varSite[intSystem, 0, 0, 34] = "0"; // clear sys change flag
						string argstrMode2 = "";
						CheckMem(ref argstrMode2);
						if (Bln246 == false)
						{
							strCMD[0] = "SIN," + intIndex + "," + strName + "," + strQK + "," + intHoldTime + "," + intLockout + C + intDelay + C;
							if (blnBR330T == false)
							{
								strCMD[1] = intDataSkip + C + C + C + "AUTO,8";
							}
							else
							{
								strCMD[1] = intDataSkip + C + C + C + C;
							}
						}
						else
						{
							strCMD[0] = "SIN," + intIndex + "," + strName + "," + Make246QK(ref strQK) + "," + intHoldTime + "," + intLockout + C + C + intDelay + C;
							strCMD[1] = intDataSkip + C;
						}

						string argstrCMD19 = strCMD[0] + strCMD[1];
						Response = Module1.SendCMD(ref argstrCMD19);
						// START GROUP LOOP
						if (Conversion.Val(Module1.varSite[intSystem, 0, 0, 10]) > 0d) // are there any groups in this system?
						{
							for (intGroup = 1; intGroup <= Module1.MaxGroups; intGroup++)
							{
								if (!string.IsNullOrEmpty(Module1.varSite[intSystem, intGroup, 0, 2])) // is this a valid group?
								{
									// begin programming group
									Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intGroup, 0, 1]);
									Module1.intGroupsFound = Module1.intGroupsFound + 1f;
									string localSendCMD() { string argstrCMD = "AGC," + intIndex; var ret = Module1.SendCMD(ref argstrCMD); return ret; }

									intGroupIndex = (int)Math.Round(Conversion.Val(localSendCMD()));
									if (Bln246 == false)
									{
										strCMD[0] = "GIN," + intGroupIndex + "," + Module1.varSite[intSystem, intGroup, 0, 1] + "," + Module1.varSite[intSystem, intGroup, 0, 2] + "," + Module1.varSite[intSystem, intGroup, 0, 3];
									}
									else
									{
										strCMD[0] = "GIN," + intGroupIndex + "," + Module1.varSite[intSystem, intGroup, 0, 1] + "," + Make246QK(ref Module1.varSite[intSystem, intGroup, 0, 2]) + "," + Module1.varSite[intSystem, intGroup, 0, 3];
									}
									string argstrMode3 = "";
									CheckMem(ref argstrMode3);
									Response = Module1.SendCMD(ref strCMD[0]);
									if (Response == "-1")
									{
										Interaction.MsgBox("Insufficient scanner resources to continue. Aborting.");
										string argstrCMD20 = "EPG";
										ResponseCode = Module1.SendCMD(ref argstrCMD20);
										Module1.sngErr = Module1.sngErr + 1f;
										msc.Close();
										return;
									}

									// BEGIN CHANNEL LOOP
									var loopTo1 = Module1.MaxChan;
									for (intChan = 1; intChan <= loopTo1; intChan++)
									{
										if ((Module1.ChanInfo[intChan, 10] ?? "") == (Module1.varSite[intSystem, intGroup, 0, 10] ?? ""))
										{
											// valid channel
											if (blnAnalog == true & Module1.ChanInfo[intChan, 12] == "2")
											{
												// skip it
												Module1.intChnSkip = Module1.intChnSkip + 1;
												Module1.strCurOp = Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intGroup, 0, 1]) + @"\";
												Module1.strCurOp = Module1.strCurOp + Module1.ChanInfo[intChan, 1] + " " + Conversion.Val(Module1.ChanInfo[intChan, 2]).ToString("###0.0000") + "MHz is digital, skipped.";
											}
											else
											{
												Module1.intChannelsFound = Module1.intChannelsFound + 1f;
												strChanName = Module1.ChanInfo[intChan, 1];
												dblFreq = Conversion.Val(Module1.ChanInfo[intChan, 2]) * 10000d;
												strModMode = Module1.ModMode[(int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 4]))];
												if (strModMode == "WFM" & Bln246 == true)
													strModMode = "FM"; // CHECK FOR COMPATIBLE MODE
												intCTCSS = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 9]));
												intToneLock = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 11]));
												intLockout = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 5]));
												intPri = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 7]));
												intAtt = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 6]));
												intAlert = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 8]));
												if (dblFreq > 0d)
												{
													string localSendCMD1() { string argstrCMD1 = "ACC," + intGroupIndex; var ret = Module1.SendCMD(ref argstrCMD1); return ret; }

													intChannelIndex = (int)Math.Round(Conversion.Val(localSendCMD1()));
												}
												else
												{
													Module1.intChannelsFound = Module1.intChannelsFound - 1f;
													Module1.intChnSkip = Module1.intChnSkip + 1;
													Module1.strCurOp = Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intGroup, 0, 1]) + @"\";
													Module1.strCurOp = Module1.strCurOp + Module1.ChanInfo[intChan, 1] + " is 0Mhz, skipped.";
												}
												if (intChannelIndex == 0 | intChannelIndex == -1)
												{
													if (dblFreq > 0d)
													{
														Module1.sngErr = Module1.sngErr + 1f;
														Interaction.MsgBox("Critical error, invalid response code or insufficient resources, aborting present system");
														intChan = Module1.MaxChan;
														intGroup = Module1.MaxGroups;
													}
												}
												if (Bln246 == false)
												{
													strCMD[0] = "CIN," + intChannelIndex + "," + strChanName + "," + dblFreq + "," + strModMode;
													strCMD[1] = "," + intCTCSS + "," + intToneLock + "," + intLockout + "," + intPri + "," + intAtt;
													strCMD[2] = "," + intAlert + C + Module1.ChanInfo[intChan, 13];
												}
												else
												{
													strBuff1 = Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 19])), 1];
													strCMD[0] = "CIN," + intChannelIndex + "," + strChanName + C + dblFreq + C + strBuff1 + C + strModMode;
													strCMD[1] = "," + intCTCSS + "," + intToneLock + "," + intLockout + "," + intPri + "," + intAtt;
													strCMD[2] = "," + intAlert;
												}
												if (dblFreq > 0d)
												{

													string argstrCMD21 = strCMD[0] + strCMD[1] + strCMD[2];
													ResponseCode = Module1.SendCMD(ref argstrCMD21);
													string argstrMode4 = "C";
													CheckMem(ref argstrMode4);
												}
											} // is this a digital channel?
										} // channel loop
									}
								} // is this a valid group
							}
						} // are there any groups in this site?
						if (Bln246 == false)
						{
							QGLUL396(ref intIndex, ref intSystem); // upload group qk settings
						}
						else
						{
							QGLUL246(ref intIndex, ref intSystem);
						}
					}
					else if (Conversion.Val(Module1.varSite[intSystem, 0, 0, 3]) > 1d & bln230 == false & blnSysOK)
					{
						// ****************** start trunk system
						intGrpSite = 0;
						for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
						{
							if (Module1.varSite[intSystem, intSite, 0, 5] == "3") // is this a valid site to upload?
							{
								// this will be a trunking system
								// first create the system
								// 
								strSysType = Module1.SiteType[Conversions.ToInteger(Module1.varSite[intSystem, intSite, 0, 9]), 1];
								blnSkipGroup = false;
								if (strSysType == "P25S" | strSysType == "P25F")
								{
									strSysType = "MP25";
								}

								if (strSysType == "MP25" & blnBR330T == true)
								{
									// do nothing
									intIndex = -1;
									Module1.intChnSkip = Module1.intChnSkip + 1;
									blnSkipGroup = true;
									Interaction.MsgBox("FreeSCAN can not upload a P25 system to an analog scanner", MsgBoxStyle.Exclamation);
								}
								else if (strSysType == "MP25" & Bln246 == true)
								{
									intIndex = -1;
									Module1.intChnSkip = Module1.intChnSkip + 1;
									blnSkipGroup = true;
									Interaction.MsgBox("FreeSCAN can not upload a P25 system to an analog scanner", MsgBoxStyle.Exclamation);
								}
								else
								{

									string localSendCMD2() { string argstrCMD2 = "CSY," + strSysType; var ret = Module1.SendCMD(ref argstrCMD2); return ret; }

									intIndex = (int)Math.Round(Conversion.Val(localSendCMD2()));
								}
								if (intIndex == 0 & strSysType == "M82C")
								{
									// if a custom 800mhz system was attempted and failed then
									strCMD[3] = "Cannot create a 800Mhz Custom/Rebanded site. This is likely due to your scanner not being loaded with rev 3.0 firmware required to support this site. Other possible cause is scanner is out of memory. As a result, this site will be skipped.";
									cnt = (int)Interaction.MsgBox(strCMD[3], MsgBoxStyle.Critical, Module1.varSite[intSystem, intSite, 0, 1]);
									Module1.sngErr = +1;
								}
								if (intGrpSite == 0 & intIndex > 0)
									intGrpSite = intIndex;
								// Begin applying site setting
								// begin translating
								Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, intSite, 0, 1]);
								Module1.intSitesFound = Module1.intSitesFound + 1f;
								strName = Module1.varSite[intSystem, intSite, 0, 1];
								strQK = Module1.varSite[intSystem, intSite, 0, 2];
								intHoldTime = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 4]));
								intLockout = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 3]));
								intDelay = (int)Math.Round(Conversion.Val(MakeDelay(Module1.varSite[intSystem, 0, 0, 6], false)));
								intDataSkip = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 9]));
								intAtt = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 7]));
								intEmgAlertLevel = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 26]));
								Module1.varSite[intSystem, 0, 0, 34] = "0"; // clear sys change flag
								strCMD[0] = "SIN," + intIndex + "," + strName + C + strQK + C + intHoldTime + C + intLockout + C + intDelay + C + intDataSkip + C;
								if (blnBR330T == false & Bln246 == false) // 396 mode
								{
									strCMD[1] = Module1.varSite[intSystem, intSite, 0, 6] + C + intAtt + C + Module1.varSite[intSystem, intSite, 0, 26] + C + Module1.varSite[intSystem, intSite, 0, 27];
								}
								else if (blnBR330T == true)  // 330 mode
								{
									strCMD[1] = Module1.varSite[intSystem, intSite, 0, 6] + C + intAtt + C + C;
								}
								else if (Bln246 == true)
								{
									if (intEmgAlertLevel > 0)
										intEMG = 1;
									strCMD[0] = "SIN," + intIndex + "," + strName + C + Make246QK(ref strQK) + C + intHoldTime + C + intLockout + C + intAtt + C;
									strCMD[1] = intDelay + C + intDataSkip + C + intEmgAlertLevel;
								}

								if (strSysType == "MP25" & blnBR330T == true)
								{
									Response = ""; // do not upload a MP25 system to the 330
								}
								else if (strSysType == "MP25" & Bln246 == true)
								{
									Response = "";
								}
								else
								{
									string argstrCMD22 = strCMD[0] + strCMD[1];
									Response = Module1.SendCMD(ref argstrCMD22);
									string argstrMode5 = "";
									CheckMem(ref argstrMode5);
								}
								// If this is a rebanded system, send band plan
								if (Module1.varSite[intSystem, intSite, 0, 9] == "13" & Conversion.Val(intIndex.ToString()) > -1 | Module1.varSite[intSystem, intSite, 0, 9] == "16" & Conversion.Val(intIndex.ToString()) > -1)
								{
									int argintSys = (int)Math.Round(Conversion.Val(intSystem.ToString()));
									int argintSiteIndex = (int)Math.Round(Conversion.Val(intIndex.ToString()));
									CommonSendReband(ref argintSys, ref intSite, ref argintSiteIndex);
								}
								// send TGID Lockout list
								UploadLOI(Module1.varSite[intSystem, 0, 0, 23], intIndex.ToString());
								// begin trunk settings
								intIDMode = Module1.MakeBinary(ref Module1.varSite[intSystem, 0, 0, 11]); // id search
								intEDACSFormat = Module1.MakeBinary(ref Module1.varSite[intSystem, 0, 0, 14]);
								intStatusBit = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 12]));
								intEndCode = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 13]));
								intICALL = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 15]));
								intConCh = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 8]));
								intFleetMap = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 16]));
								strCustFleetMap = MakeFleetMap(ref Module1.varSite[intSystem, 0, 0, 17]);
								intEmgAlertType = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 25]));
								// setup for MBP
								short argintParamType = 0;
								short argintParamRow = 0;
								intBase[0] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType, ref argintParamRow);
								short argintParamType1 = 0;
								short argintParamRow1 = 1;
								intBase[1] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType1, ref argintParamRow1);
								short argintParamType2 = 0;
								short argintParamRow2 = 2;
								intBase[2] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType2, ref argintParamRow2);
								short argintParamType3 = 2;
								short argintParamRow3 = 0;
								intMStep[0] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType3, ref argintParamRow3);
								short argintParamType4 = 2;
								short argintParamRow4 = 1;
								intMStep[1] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType4, ref argintParamRow4);
								short argintParamType5 = 2;
								short argintParamRow5 = 2;
								intMStep[2] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType5, ref argintParamRow5);
								short argintParamType6 = 3;
								short argintParamRow6 = 0;
								intOffset[0] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType6, ref argintParamRow6);
								short argintParamType7 = 3;
								short argintParamRow7 = 1;
								intOffset[1] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType7, ref argintParamRow7);
								short argintParamType8 = 3;
								short argintParamRow8 = 2;
								intOffset[2] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType8, ref argintParamRow8);
								if (Module1.varSite[intSystem, 0, 0, 3] != "2")
								{
									strCustFleetMap = "";
								}
								intDigCode = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 27]));
								if (Bln246 == false) // use trn command for 330/396
								{
									if (strSysType == "M82S" | strSysType == "M82P" | strSysType == "M82C")
									{
										strCMD[0] = "TRN," + intIndex + "," + intIDMode + "," + intStatusBit + "," + intEndCode + "," + intEDACSFormat + C;
										strCMD[1] = intICALL + C + intConCh + C + intEmgAlertType + C + intEmgAlertLevel + C + C + C;
										strCMD[2] = intBase[0] + C + intMStep[0] + C + intOffset[0] + C + intBase[1] + C + intMStep[1] + C;
										strCMD[3] = intOffset[1] + C + intBase[2] + C + intMStep[2] + C + intOffset[2] + C + intDigCode;
									}
									else if (intIndex > -1)  // dont send the fleetmap
									{
										strCMD[0] = "TRN," + intIndex + "," + intIDMode + "," + intStatusBit + "," + intEndCode + "," + intEDACSFormat + C;
										strCMD[1] = intICALL + C + intConCh + C + intEmgAlertType + C + intEmgAlertLevel + C + intFleetMap + C + strCustFleetMap + C;
										strCMD[2] = intBase[0] + C + intMStep[0] + C + intOffset[0] + C + intBase[1] + C + intMStep[1] + C;
										strCMD[3] = intOffset[1] + C + intBase[2] + C + intMStep[2] + C + intOffset[2] + C + intDigCode;
									}
								}
								else if (strSysType == "M82S" | strSysType == "M82P" | strSysType == "M82C") // this TRN command is for the 246
								{
									strCMD[0] = "TRN," + intIndex + "," + intIDMode + "," + intStatusBit + "," + intEndCode + "," + intEDACSFormat + C;
									strCMD[1] = intICALL + C + intConCh + C + C + C;
									strCMD[2] = intBase[0] + C + intMStep[0] + C + intOffset[0] + C + intBase[1] + C + intMStep[1] + C;
									strCMD[3] = intOffset[1] + C + intBase[2] + C + intMStep[2] + C + intOffset[2];
								}
								else
								{
									strCMD[0] = "TRN," + intIndex + "," + intIDMode + "," + intStatusBit + "," + intEndCode + "," + intEDACSFormat + C;
									strCMD[1] = intICALL + C + intConCh + C + intFleetMap + C + strCustFleetMap + C;
									strCMD[2] = intBase[0] + C + intMStep[0] + C + intOffset[0] + C + intBase[1] + C + intMStep[1] + C;
									strCMD[3] = intOffset[1] + C + intBase[2] + C + intMStep[2] + C + intOffset[2];
								}
								if (intIndex > 0)
								{
									string argstrCMD23 = strCMD[0] + strCMD[1] + strCMD[2] + strCMD[3];
									Response = Module1.SendCMD(ref argstrCMD23);
								}

								// Retrieves the site index
								if (intIndex > -1) // dont perform this step if we skipped a mp25 system
								{
									string argstrCMD24 = "SIN," + intIndex;
									Response = Module1.SendCMD(ref argstrCMD24);
									if (Bln246 == false)
									{
										int argintParam = 14;
										intSiteIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref Response, ref argintParam)));
									}
									else
									{
										int argintParam1 = 12;
										intSiteIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref Response, ref argintParam1)));
									}
								}
								else
								{
									intSiteIndex = -1;
								}
								// while the system index is available, upload frequencies

								intSeqIndex = intSiteIndex; // EQUALS THE INDEX NUMBER FOR THE SITE
								if (intSeqIndex > 0) // is this a valid site?
								{
									intTrunkChan = 0;
									Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, intSite, 0, 1]) + @"\Trunk Frequencies";
									for (intChan = 1; intChan <= Module1.MaxTrunkFreq; intChan++) // search through every trunk freq, if applicable then upload to scanner
									{
										if ((Module1.strTrunkFreq[intChan, 2] ?? "") == (Module1.varSite[intSystem, intSite, 0, 10] ?? "") & !string.IsNullOrEmpty(Module1.strTrunkFreq[intChan, 2])) // is this a valid trunk frequency? Then upload!
										{
											string argstrCMD25 = "ACC," + intSeqIndex;
											Response = Module1.SendCMD(ref argstrCMD25);
											if (Response == "-1")
											{
												Module1.sngErr = Module1.sngErr + 1f;

												intChan = Module1.MaxTrunkFreq;

												intGroup = Module1.MaxGroups;
												intList = lstSystems.Items.Count - 1;
												Interaction.MsgBox("The scanner has insufficient memory to continue. Aborting");
											}
											if (Response != "ERR")
											{
												if (Information.IsNumeric(Response))
													intChannelIndex = Conversions.ToInteger(Response);
												intTrunkChan = intTrunkChan + 1;
												Module1.intChannelsFound = Module1.intChannelsFound + 1f;

												if (Conversion.Val(Module1.strTrunkFreq[intChan, 1]) != 0d) // preserve LCN
												{

													intTrunkChan = (int)Math.Round(Conversion.Val(Module1.strTrunkFreq[intChan, 1]));
												}
												if (Bln246 == false)
												{
													string argstrCMD26 = "TFQ," + intChannelIndex + "," + Conversion.Val(Module1.strTrunkFreq[intChan, 0]) * 10000d + "," + intTrunkChan + C + Module1.MakeBinary(ref Module1.strTrunkFreq[intChan, 3]);
													Response = Module1.SendCMD(ref argstrCMD26);
												}
												else
												{
													string argstrCMD27 = "TFQ," + intChannelIndex + "," + Conversion.Val(Module1.strTrunkFreq[intChan, 0]) * 10000d + "," + intTrunkChan;
													Response = Module1.SendCMD(ref argstrCMD27);
												}
												string argstrMode6 = "C";
												CheckMem(ref argstrMode6);
											}
											else
											{
												Module1.sngErr = Module1.sngErr + 1f;
												string argstrMsg5 = "Cannot add trunk frequency " + Module1.strTrunkFreq[intChan, 0];
												Mod996.GenLog(ref argstrMsg5);
											}
										}
									}

									if (Module1.varSite[intSystem, intSite, 0, 9] == "6" & blnBR330T == false & Bln246 == false & bln230 == false) // this is a P25 system on a 396
									{
										CommonABP(intSystem, intSite, intIndex);

									}
								} // intseqindex>0


								// That was fun, now add channel groups
								// intIndex = intSiteIndex
								for (intGroup = 1; intGroup <= Module1.MaxGroups; intGroup++)
								{
									if (Conversion.Val(Module1.varSite[intSystem, intGroup, 0, 5]) == 2d) // is this a valid group?
									{
										// begin programming group
										string localSendCMD3() { string argstrCMD3 = "AGT," + intIndex; var ret = Module1.SendCMD(ref argstrCMD3); return ret; }

										intGroupIndex = (int)Math.Round(Conversion.Val(localSendCMD3()));
										strCMD[0] = "GIN," + intGroupIndex + "," + Module1.varSite[intSystem, intGroup, 0, 1] + "," + Module1.varSite[intSystem, intGroup, 0, 2] + "," + Module1.varSite[intSystem, intGroup, 0, 3];
										Response = Module1.SendCMD(ref strCMD[0]);
										Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intGroup, 0, 1]);
										Module1.intGroupsFound = Module1.intGroupsFound + 1f;
										if (Response != "OK")
										{
											Interaction.MsgBox("Failed adding group " + Module1.varSite[intSystem, intGroup, 0, 1] + ". Scanner may be out of memory");
											intGroup = Module1.MaxGroups;
											MemErrCount += 1;
											Module1.sngErr = Module1.sngErr + 1f;
										}

										if (MemErrCount == 5)
										{
											// Way too many errors, abort upload
											Interaction.MsgBox("Too many error uploading - scanner may be out of memory. Aborting");
											intList = 9999;
										}
										string argstrMode7 = "";
										CheckMem(ref argstrMode7);
										// BEGIN CHANNEL LOOP
										var loopTo2 = Module1.MaxChan;
										for (intChan = 1; intChan <= loopTo2; intChan++)
										{
											if ((Module1.ChanInfo[intChan, 10] ?? "") == (Module1.varSite[intSystem, intGroup, 0, 10] ?? ""))
											{
												// valid channel
												if (blnAnalog == true & Module1.ChanInfo[intChan, 6] == "2") // skip uploading a digital channel to analog scanner
												{
												}
												else
												{
													string localSendCMD4() { string argstrCMD4 = "ACT," + intGroupIndex; var ret = Module1.SendCMD(ref argstrCMD4); return ret; }

													intChannelIndex = (int)Math.Round(Conversion.Val(localSendCMD4())); // append channel
													if (intChannelIndex < 1)
													{
														intChan = Module1.MaxChan;
														intGroup = Module1.MaxGroups;
														string argstrMsg6 = "ERROR: Scanner max channel or MAX TGID limit reached.";
														Mod996.GenLog(ref argstrMsg6);
														Module1.sngErr += 1f;
														Module1.strLog += "out of TGID memory";
														lblOp.Text = Module1.strCurOp;
													}
													else
													{
														strbuff2[0] = Strings.Trim(Module1.ChanInfo[intChan, 2]);
														if (!string.IsNullOrEmpty(Module1.ChanInfo[intChan, 1]))
														{
															strName = Module1.ChanInfo[intChan, 1];
														}
														else
														{
															strName = "ID: " + strbuff2[0];
														}
														if (Bln246 == false) // THIS IS FOR 396!!!
														{
															strCMD[0] = "TIN," + intChannelIndex + C + strName + C;
															strCMD[1] = strbuff2[0] + C + Module1.ChanInfo[intChan, 3] + C;
															strCMD[2] = Module1.MakeBinary(ref Module1.ChanInfo[intChan, 8]) + C + Module1.ChanInfo[intChan, 4] + C + Module1.ChanInfo[intChan, 5]; // alert
														}
														else // THIS IS 246
														{
															strCMD[0] = "TIN," + intChannelIndex + C + strName + C;
															strCMD[1] = strbuff2[0] + C + Module1.ChanInfo[intChan, 3] + C;
															strCMD[2] = Module1.MakeBinary(ref Module1.ChanInfo[intChan, 5]).ToString();
														}
														string argstrCMD28 = strCMD[0] + strCMD[1] + strCMD[2];
														Response = Module1.SendCMD(ref argstrCMD28);
														string argstrMode8 = "C";
														CheckMem(ref argstrMode8);
														Module1.intChannelsFound += 1f;
													}
												} // blnanalog=true
											} // channel loop
										} // channel loop
									} // is this a valid group?
								} // top loop of this section
							} // is this a valid site to upload?
						}
						// *******************************end trunk system

						if (Bln246 == false)
						{
							QGLUL396(ref intIndex, ref intSystem); // upload group qk settings
						}
						else
						{
							QGLUL246(ref intIndex, ref intSystem);
						}
					} // end the big system? loop
				}
			}

			// upload system quick key on/off settings
			if ((int)chkSysQK.CheckState == 1)
			{
				if (Bln246 == false)
				{
					UploadQSL();
				}

				else
				{
					strQGL = "";
					strBuff1 = Module1.RadioSetting[12];
					if (Strings.Len(strBuff1) == 100)
					{
						for (intIndex = 1; intIndex <= 10; intIndex++)
						{
							if (Strings.Mid(strBuff1, intIndex, 1) == "1")
							{
								strQGL = strQGL + "1";
							}
							else
							{
								strQGL = strQGL + "0";
							}
						}
					}
					else
					{
						strQGL = "111111111";
					}

					string argstrCMD29 = "QSL," + strQGL;
					ResponseCode = Module1.SendCMD(ref argstrCMD29);
				}
			}

			Module1.strCurOp = "Finished uploading. Click on 'Close' to continue";
			if (Bln396 | blnBR330T)
			{
				RestoreVolSql(strMDL);
			}
			string argstrCMD30 = "EPG";
			ResponseCode = Module1.SendCMD(ref argstrCMD30);
			CheckResume();
			SetFinishGraphic();
			msc.Close();
			if (Visible == true)
			{
				cmdClose.Focus();
			}
			else
			{
				{
					var withBlock = My.MyProject.Forms.lblSiteNote;
					if (Module1.sngErr == 0f)
					{
						string argintMessage = "Upload complete with no errors";
						withBlock.DispStat(ref argintMessage);
					}
					else
					{
						string argintMessage1 = "Errors during upload";
						withBlock.DispStat(ref argintMessage1);
						Visible = true;
					}
				}
			}
			return;

		criticerror:
			;

			lblOp.Text = "ERROR " + Information.Err().Number;
			string argstrMode9 = "F";
			Module1.IOGraphic(ref argstrMode9);
			int argintCode = Information.Err().Number;
			Module1.ErrorHandler(ref argintCode, ref Module1.strLog);
			Information.Err().Number = argintCode;
			if (msc.IsOpen == true)
				msc.Close();


		}
		public string Make246QK(ref string strQK)
		{
			string Make246QKRet = default;
			// this converts QKs to be compatible with the 246

			if (Conversion.Val(strQK) > 9d)
			{

				strQK = ".";
			}


			Make246QKRet = strQK;
			return Make246QKRet;
		}
		public void QGLUL246(ref int intIndex, ref int intSite)
		{
			// upload quick key group selection setting

			intIndex = (int)Math.Round(Conversion.Val(intIndex));
			string ResponseCode, strQGL;
			strQGL = null;

			if (Conversion.Val(intIndex) > 0d & Conversion.Val(intSite) > 0d)
			{

				strQGL = Module1.varSite[intSite, 0, 0, 8];
			}
			if (Strings.Len(strQGL) != 10 | Information.IsNumeric(strQGL) == false)
			{
				strQGL = "1111111111";
			}


			string argstrCMD = "QGL," + intIndex + "," + strQGL;
			ResponseCode = Module1.SendCMD(ref argstrCMD);
		}
		public void UploadQSL()
		{
			if (Module1.blnDebug == false)
				;
			// uploads the quick key system status to the 396
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 61396


							Input:
							On Error Resume Next

							 */
			string strBuff1, strBuff, strQSL;
			int cnt;
			strQSL = Module1.RadioSetting[12];
			// if there is bad data then just enable everything
			if (Strings.Len(strQSL) != 100 | Information.IsNumeric(strQSL) == false)
			{
				strQSL = "1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111";
			}
			// Now take that string and insert commas
			strBuff = "";
			for (cnt = 1; cnt <= 10; cnt++)
			{
				strBuff = strBuff + Strings.Left(strQSL, 10);
				strQSL = Strings.Right(strQSL, Strings.Len(strQSL) - 10);
				strBuff = strBuff + ",";
			}
			strBuff = Strings.Left(strBuff, 109);

			string argstrCMD = "QSL," + strBuff;
			strBuff1 = Module1.SendCMD(ref argstrCMD);
		}
		public void CheckResume()
		{
			string Response;
			// automatically resume scanning
			if ((int)chkResume.CheckState == 1)
			{

				string argstrCMD = "KEY,S,P";
				Response = Module1.SendCMD(ref argstrCMD);
			}
		}
		public string MakeFleetMap(ref string strMap)
		{
			string MakeFleetMapRet = default;
			// This takes the custom fleet map paramaters saved in file
			// and converts them to a format uploadable directly to scanner

			string strFleet;
			string strSizeCode, strMap1;
			int intPos;
			strMap1 = null;
			for (intPos = 0; intPos <= 7; intPos++)
			{
				strFleet = strMap;
				if (Strings.Len(strFleet) == 24)
				{
					strSizeCode = Strings.Mid(strFleet, 3 * intPos + 2, 2);
					if (Conversion.Val(strSizeCode) <= 9d)
					{
						strMap1 = strMap1 + Conversion.Val(strSizeCode);
					}
					else
					{
						strMap1 = strMap1 + Strings.Chr((int)Math.Round(55d + Conversions.ToDouble(strSizeCode)));
					}
				}
			}
			if (Strings.Len(strMap1) != 8)
			{
				strMap1 = "00000000";
			}

			MakeFleetMapRet = strMap1;
			return MakeFleetMapRet;
		}
		public void LoadList()
		{
			lstSystems.Items.Clear();

			var strSysArray = new string[701, 3];
			int x;
			var best_value = new string[3];

			var GrpOrder = new string[278, 5];  // 0=Index, 1=Name, 2=QK, 3=Type (short string MOT2)'4=how many groups/sites
			int intGrpIndex = 0;
			string SortMode;
			int intsyscnt;
			var SysOrder = new string[701, 5]; // 0=Index, 1=Name, 2=QK, 3=Type (short string MOT2)
											   // loads all sites into the list for user picking
											   // determine how many systems need to be drawn
			SortMode = Interaction.GetSetting("FreeSCAN", "Settings", "SortOrder", "0");
			SysOrder = (string[,])My.MyProject.Forms.lblSiteNote.GetSysArray(SortMode);
			intsyscnt = (int)Math.Round(Conversion.Val(SysOrder[0, 4]));
			Array.Clear(intSystems, 0, intSystems.Length);
			SysOrder = (string[,])My.MyProject.Forms.lblSiteNote.GetSysArray(SortMode);
			var loopTo = intsyscnt;
			for (x = 0; x <= loopTo; x++)
			{
				// Begin drawing the tree for that site
				lstSystems.Items.Add(SysOrder[x, 1]);
				intSystems[x] = (int)Math.Round(Conversion.Val(SysOrder[x, 0]));
			}
			cmdChkChange_Click(null, null);
			if (lstSystems.Items.Count > 0)
			{
				lstSystems.SelectedIndex = 0;
			}
		}



		private void chkAnalog_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (Visible == false)
				return;
			SavePrefs();
		}


		private void chkGlobalLO_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (Visible == false)
				return;
			SavePrefs();
		}


		private void cmdAbort_Click()
		{
			if (msc.IsOpen == true)
				msc.Close();

		}


		private void chkResume_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (Visible == false)
				return;
			SavePrefs();
		}


		private void chkSysQK_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (Visible == false)
				return;
			SavePrefs();
		}


		private void chkUploadCustomSettings_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (Visible == false)
				return;
			SavePrefs();
		}

		private void cmdChkAllSys_Click(object eventSender, EventArgs eventArgs)
		{
			// checks all  items in list box
			int x;
			var loopTo = lstSystems.Items.Count - 1;
			for (x = 0; x <= loopTo; x++)
			{
				lstSystems.SelectedIndex = x;
				lstSystems.SetItemChecked(x, true);
			}

		}

		private void cmdClearAllSys_Click(object eventSender, EventArgs eventArgs)
		{
			// checks all  items in list box
			int x;
			var loopTo = lstSystems.Items.Count - 1;
			for (x = 0; x <= loopTo; x++)
			{
				lstSystems.SelectedIndex = x;
				lstSystems.SetItemChecked(x, false);
			}

		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			My.MyProject.Forms.lblSiteNote.Visible = true;
			My.MyProject.Forms.lblSiteNote.Enabled = true;
			My.MyProject.Forms.lblSiteNote.Activate();
			My.MyProject.Forms.lblSiteNote.UpdateViewMode();
			string argstrMsg = "CLEARALL";
			Mod996.GenLog(ref argstrMsg);
		}

		private void cmdComSetup_Click()
		{
			Enabled = false;
			My.MyProject.Forms.frmCOMPort.Visible = true;
			My.MyProject.Forms.frmCOMPort.Activate();

		}

		private void cmdCopyDownload_Click()
		{
			My.MyProject.Computer.Clipboard.Clear();
			My.MyProject.Computer.Clipboard.SetText(Module1.strLog);
			Interaction.MsgBox(Strings.Len(Module1.strLog) + " bytes copied to clipboard.");
		}

		public void SetWriteMode()
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 68677


							Input:
							On Error GoTo criticerror

							 */
			string Response;
			var intNukeEm = new string[1001];
			int intSysIndex = default, intScanSys, intSite;
			int intCnt, intLocalSys, intPos;
			int intOldTimer;
			bool blnHH;
			string strSysname, sLocalSys, sScannerSys;
			ListView.CheckedIndexCollection ChkItem;
			if (optWriteMode[0].Checked)
			{
				// wipe all systems
				Module1.strCurOp = "Clearing scanner memory - Please Wait...";
				string argstrCMD = "CLR";
				Response = Module1.SendCMD(ref argstrCMD);
			}
			else if (optWriteMode[1].Checked)
			{
				// replace systems.......
				// grab a list of systems already on the scanner
				{
					var withBlock = My.MyProject.Forms.frmCommsDownload;
					msc.Close();
					My.MyProject.Forms.frmCommsDownload.cmdQueueSystems_Click(null, new EventArgs());
					while (msc.IsOpen != false)
						Application.DoEvents();
					msc.Open();
					string argstrCMD1 = "PRG";
					Response = Module1.SendCMD(ref argstrCMD1);
					// is this a handheld scanner?
					blnHH = false;

					string argstrCMD2 = "MDL";
					Response = Module1.SendCMD(ref argstrCMD2);
					if (Strings.InStr(Response, "330") != 0 | Strings.InStr(Response, "396T") != 0 | Strings.InStr(Response, "246") != 0)
					{
						blnHH = true;
					}
					// if there are any systems on the list to upload that have the same name as the ones to upload, erase them

					var loopTo = withBlock.lstSystems.Items.Count - 1;
					for (intScanSys = 0; intScanSys <= loopTo; intScanSys++) // scan the remote list
					{
						var loopTo1 = lstSystems.CheckedItems.Count - 1;
						for (intLocalSys = 0; intLocalSys <= loopTo1; intLocalSys++) // scan the local list, only care about checked items
						{
							string localRemoveType() { string argstrSysname = lstSystems.GetItemText(lstSystems.CheckedItems[intLocalSys]); var ret = RemoveType(ref argstrSysname); return ret; }

							sLocalSys = Strings.Trim(localRemoveType());
							sScannerSys = withBlock.lstSystems.GetItemText(withBlock.lstSystems.Items[intScanSys]);
							sScannerSys = Strings.Trim(RemoveType(ref sScannerSys));
							if (string.Equals(sLocalSys, sScannerSys, StringComparison.CurrentCultureIgnoreCase))
							{
								// This is an existing system on the scanner, scheduale to nuke it
								intSysIndex += 1;
								intNukeEm[intSysIndex] = Conversion.Val(Module1.lstArray[intScanSys, 0]).ToString();
							}

						}
					}
				}
				// need to insert site search code here??
				// on one site only scanners, search through each site of each checked system to see if it exists
				if (blnHH == true)
				{
					var loopTo2 = lstSystems.Items.Count - 1;
					for (intLocalSys = 0; intLocalSys <= loopTo2; intLocalSys++) // go through each item on the upload selection list
					{
						if (lstSystems.GetItemChecked(intLocalSys)) // is it selected
						{
							// go through every site belonging to this system and find out if its in the scanner already
							for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
							{
								var loopTo3 = My.MyProject.Forms.frmCommsDownload.lstSystems.Items.Count - 1;
								for (intScanSys = 0; intScanSys <= loopTo3; intScanSys++)
								{

									string localRemoveType1() { string argstrSysname1 = My.MyProject.Forms.frmCommsDownload.lstSystems.Items[intScanSys].ToString(); var ret = RemoveType(ref argstrSysname1); return ret; }

									strSysname = Strings.Trim(localRemoveType1());

									if (Module1.varSite[intSystems[intLocalSys], intSite, 0, 5] == "3" & (Strings.Trim(Module1.varSite[intSystems[intLocalSys], intSite, 0, 1]) ?? "") == (strSysname ?? ""))
									{
										intSysIndex = intSysIndex + 1;

										intNukeEm[intSysIndex] = Conversion.Val(Module1.lstArray[intScanSys, 0]).ToString();
									}
								}
							}
						}
					}
				}
				if (intSysIndex >= 1)
				{
					// if there are systems to delete, delete them now
					var loopTo4 = intSysIndex;
					for (intCnt = 1; intCnt <= loopTo4; intCnt++)
					{
						Module1.strCurOp = "Deleting system " + intCnt + " of " + intSysIndex + ". Please wait...";
						string argstrMode = "";
						CheckMem(ref argstrMode);


						string argstrCMD3 = "DSY," + intNukeEm[intCnt];
						Response = Module1.SendCMD(ref argstrCMD3);
						string argstrMode1 = "";
						CheckMem(ref argstrMode1);
					}
				}
			}

			else
			{
				// do nothing
			} // only add
			return;
		criticerror:
			;

			Interaction.MsgBox("Critical error, unable to replace systems. Some systems may appear twice on your scanner.");
			if (msc.IsOpen == false)
				msc.Open();
		}
		public void CommonToneOut(ref bool blnXT, string strMDL)
		{
			// upload toneout settings to radio
			string[] strBuff;
			string[] strBuff1;
			string[] strbuff2;
			string[] strbuff3;
			string[] strBuff4;
			string[] strBuff5;
			string[] strBuff6;
			string strCMD, Response, ALT_COLOR, ALT_PATTERN;
			int cnt, intTonIndex;
			float sngTone1, sngTone2;
			string[] strBuff7;
			string[] strBuff8;
			string[] strBuff9;
			string[] ATT;
			string[] MODMode;
			string[] AGC;

			// get settings into buffer
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 74800


							Input:
							On Error GoTo criticerror

							 */
			strBuff = Strings.Split(Module1.RadioSetting[74], "\t"); // name
			strBuff1 = Strings.Split(Module1.RadioSetting[75], "\t"); // frequency
			strbuff2 = Strings.Split(Module1.RadioSetting[76], "\t"); // tone out freqs
			strbuff3 = Strings.Split(Module1.RadioSetting[77], "\t"); // alert type
			strBuff5 = Strings.Split(Module1.RadioSetting[78], "\t"); // alert level
			strBuff6 = Strings.Split(Module1.RadioSetting[79], "\t"); // delay time
			strBuff7 = Strings.Split(Module1.RadioSetting[80], "\t"); // record on/off
			strBuff8 = Strings.Split(Module1.RadioSetting[90], ","); // alert colour
			strBuff9 = Strings.Split(Module1.RadioSetting[91], ","); // alert pattern
			ATT = Strings.Split(Module1.RadioSetting[82], ","); // attenuation
			AGC = Strings.Split(Module1.RadioSetting[92], ","); // agc
			MODMode = Strings.Split(Module1.RadioSetting[81], ",");

			if (Information.UBound(strBuff1) == 45 & Information.UBound(MODMode) == 9 & Information.UBound(AGC) == 9 & Information.UBound(ATT) == 9)
			{
				for (cnt = 1; cnt <= 10; cnt++)
				{
					intTonIndex = cnt;
					if (cnt == 10)
						intTonIndex = 0; // make up for uniden weirdness
										 // set defaults
					if (string.IsNullOrEmpty(strBuff6[cnt - 1]))
						strBuff6[cnt - 1] = "2"; // delay time
					sngTone1 = (float)(Conversion.Val(strbuff2[(cnt - 1) * 2]) * 10d);
					sngTone2 = (float)(Conversion.Val(strbuff2[(cnt - 1) * 2 + 1]) * 10d);
					ALT_COLOR = strBuff8[cnt - 1];
					ALT_PATTERN = strBuff9[cnt - 1];
					ALT_PATTERN = ChgAlertCode(ALT_PATTERN, ALT_COLOR, strMDL);
					strCMD = "TON," + intTonIndex + "," + MakeItKosher(ref strBuff[cnt - 1]) + "," + Conversion.Val(strBuff1[cnt - 1]) * 10000d + "," + MODMode[cnt - 1] + "," + Module1.MakeBinary(ref ATT[cnt - 1]) + ",";
					strCMD = strCMD + strBuff6[cnt - 1] + "," + Conversion.Val(strbuff3[cnt - 1]) + "," + Conversion.Val(strBuff5[cnt - 1]) + ",";
					if (blnXT == false)
					{
						strCMD = strCMD + sngTone1 + ",," + sngTone2 + ",,," + Conversion.Val(strBuff7[cnt - 1]);
					}
					else
					{
						strCMD = strCMD + sngTone1 + ",," + sngTone2 + ",,,," + ALT_COLOR + "," + ALT_PATTERN + "," + AGC[cnt - 1] + ",,";
					}

					Response = Module1.SendCMD(ref strCMD);
					if (Response != "OK")
					{
						Module1.sngErr += 1f;
						string argstrMsg = "Fire Tone Out Error - Line " + cnt;
						Mod996.GenLog(ref argstrMsg);
					}
				}
			}
			else
			{
				Module1.sngErr += 1f;
				string argstrMsg1 = "Fire Tone Out settings are invalid - cannot upload";
				Mod996.GenLog(ref argstrMsg1);
			}
			return;
		criticerror:
			;

			Module1.sngErr += 1f;
			string argstrMsg2 = "FTO Error, may need to reinitalize settings. FTO Upload aborted.";
			Mod996.GenLog(ref argstrMsg2);
		}


		public void CommonAGC()
		{
			// sets up AGC gain paramters
			string[] strBuff;
			string strBuff1, Response;
			strBuff = Strings.Split(Module1.RadioSetting[87], ",");
			if (Information.UBound(strBuff) == 5)
			{
				strBuff1 = "AGS," + Module1.RadioSetting[87];

				strBuff[0] = Module1.SendCMD(ref strBuff1);
				if (strBuff[0] != "OK")
				{
					Module1.sngErr += 1f;
					string argstrMsg = "Error setting AGC";
					Mod996.GenLog(ref argstrMsg);
				}
			}
			if (!string.IsNullOrEmpty(Module1.RadioSetting[88]) & Information.IsNumeric(Module1.RadioSetting[88]) == true)
			{
				// send P25 wait time

				string argstrCMD = "PWT," + Module1.RadioSetting[88];
				Response = Module1.SendCMD(ref argstrCMD);
				if (Response != "OK")
				{
					Module1.sngErr += 1f;
					string argstrMsg1 = "Error setting Global P25 wait time.";
					Mod996.GenLog(ref argstrMsg1);
				}
			}
		}

		private void cmdFlash_Click(object eventSender, EventArgs eventArgs)
		{

			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 80362


							Input:
							On Error GoTo criticerror

							 */
			var strCMD = new string[6];
			string strChanName, strName, strQK, strModMode;
			string Response;
			int intSystem = default, intGroup = default, lngChannelIndex = default;
			int intIndex, intChan, intToneLock, intGroupIndex;
			int intEMG, intDelay, intAtt, intLockout, intRecord, intDataSkip, intCTCSS;
			int intHoldTime, intLO;
			double dblFreq;
			int intPri;
			int intAlert, intTrunkChan;
			string ResponseCode, strNAC;
			int I_CALL, End_Code, ID_Search, S_Bit, AFS, intConCh;
			string AGC_ANALOG;
			string AGC_DIGITAL;
			string P25WAITING;
			string FMAP;
			string strCustFleetMap, C;
			var intBase = new double[3];
			var intOffset = new double[3];
			var intMStep = new double[3];
			string strSysType;
			string[] strAGV;
			int cnt, x, intSeqIndex, intList, intGPSEnable;
			string strStartKey;
			int intSite, intSiteIndex;
			string strLong;
			string strLat;
			int EMG, EMGL, intDigCode;
			bool Bln396XT = default, Bln996 = default, bln346 = default, bln15XT = default, bln996XT = default, bln325P2 = default, blnXT = default, DMRCapable;
			bool blnAnalog = default, blnBC15, blnSysOK = default;
			string NumTag;
			string strSIN;
			string strRange, Vol_Offset, CODE_SRCH, Audio_Type;
			string ALT_PATTERN, ALT_COLOR, BAND_NO, STP, strMOD, DISP_UID, STATE;
			string strBuff;
			Module1.strLog = "";

			C = ",";
			blnBC15 = false;
			DMRCapable = false;
			string argstrMsg = "CLEARALL";
			Mod996.GenLog(ref argstrMsg);
			if (Module1.RemoteMode() == true)
				return;
			if (msc.IsOpen == true)
				msc.Close();


			initForm();
			Module1.SetDLMode();
			// load programming onto radio
			// check com port settings
			if (Conversion.Val(Module1.RadioSetting[44]) == 0d) // nocomport num
			{
				Interaction.MsgBox("Please choose a COM port before continuing.");
				return;
			}
			if (Conversion.Val(Module1.RadioSetting[45]) == 0d) // baud rate
			{
				Interaction.MsgBox("Please set COM Port speed before continuing.");
				return;
			}

			msc.PortName = "COM" + Module1.RadioSetting[44];
			msc.BaudRate = (int)Math.Round(Conversion.Val(Module1.RadioSetting[45]));
			if (Module1.COMPortExists() == false)
			{
				return;
			}
			msc.Open();
			Module1.blnRmtCtlMode = false;

			string argstrCMD = "MDL";
			Module1.strMDL = Module1.SendCMD(ref argstrCMD);

			if (Module1.strMDL == "UBC800XLT")
			{
				Module1.strMDL = "BCT15";
			}
			string argstrCMD1 = "EPG";
			Response = Module1.SendCMD(ref argstrCMD1);
			if (Strings.Left(Module1.strMDL, 1) == "U")
			{
				Module1.strMDL = Strings.Right(Module1.strMDL, Strings.Len(Module1.strMDL) - 1);
			}

			if (Module1.strMDL == "-1")
			{
				msc.Close();
				lblOp.Text = "Serial port error";
				Interaction.MsgBox("FreeSCAN is unable to establish communications with the scanner. Check your COM port settings.");
				string argstrMode = "F";
				Module1.IOGraphic(ref argstrMode);
				mnuScannerCOMPort_Click(mnuScannerCOMPort, new EventArgs());
				return;
			}
			else if (Module1.strMDL == "BCD996XT" | Module1.strMDL == "BCD996P2")
			{
				bln996XT = true;
				blnXT = true;
				DMRCapable = true;
			}
			else if (Module1.strMDL == "BCT15X")
			{
				bln15XT = true;
				blnXT = true;
				blnAnalog = true;
			}
			else if (Strings.InStr(Module1.SupportedScanners, Module1.strMDL) == 0)  // lecture user
			{

				string argstrCMD2 = "EPG";
				Response = Module1.SendCMD(ref argstrCMD2);
				msc.Close();
				lblOp.Text = "Incompatible scanner.";
				Interaction.MsgBox("This version of FreeSCAN is only designed for the " + Module1.SupportedScanners + ".It will not work with other types. If you are using one of these scanners, then you need to recheck your COM port settings.");
				string argstrMode1 = "F";
				Module1.IOGraphic(ref argstrMode1);
				return;
			}
			else if (Strings.InStr(Module1.strMDL, "BCT15") != 0)
			{
				blnBC15 = true;
				blnAnalog = true;
			}
			else if (Strings.InStr(Module1.strMDL, "996T") != 0)
			{
				Bln996 = true;
			}
			else if (Strings.InStr(Module1.strMDL, "BC346XT") != 0)
			{
				bln346 = true;
				blnAnalog = true;
				blnXT = true;
			}
			else if (Strings.InStr(Module1.strMDL, "BCD396XT") != 0)
			{
				Bln396XT = true;
				blnXT = true;
			}
			else if (Strings.InStr(Module1.strMDL, "BCD325P2") != 0)
			{
				Bln396XT = true;
				bln325P2 = true;
				blnXT = true;
				DMRCapable = true;
			}
			else if (Strings.InStr(Module1.strMDL, "246") != 0 | Strings.InStr(Module1.strMDL, "330") != 0 | Strings.InStr(Module1.strMDL, "396") != 0 | Strings.InStr(Module1.strMDL, "230") != 0 | Strings.InStr(Module1.strMDL, "3500") != 0)
			{
				Upload396(Module1.strMDL);
				return;
			}
			Module1.DisableCCO(Module1.strMDL, true);

			// erase radio
			if (msc.IsOpen == false)
				msc.Open();
			Module1.strLog = Module1.strLog + Module1.strProgTitle + Constants.vbNewLine;


			string argstrCMD3 = "PRG";
			ResponseCode = Module1.SendCMD(ref argstrCMD3);
			if (ResponseCode == "NG")
			{
				Interaction.MsgBox("Please exit menu mode before attempting to program.");
				msc.Close();
				return;
			}
			if (ResponseCode == "ERR" | ResponseCode == "FAI")
			{
				Interaction.MsgBox("Unexpected error, aborting.");
				msc.Close();
				return;
			}
			// Save the volume and sql settings, for the whiners
			if (Bln396XT | bln346 | bln325P2)
			{
				SaveVolSql(Module1.strMDL);
			}
			string argstrMode2 = "";
			CheckMem(ref argstrMode2);
			SetWriteMode();
			string argstrMode3 = "";
			CheckMem(ref argstrMode3);

			// insert radio settings.
			if ((int)chkUploadCustomSettings.CheckState == 1)
			{
				Module1.strCurOp = "Sending scanner settings...";
				if (Bln996)
				{
					string argstrCMD4 = "BKL," + Strings.UCase(Module1.RadioSetting[1] + "," + Strings.UCase(Module1.RadioSetting[2]));
					Response = Module1.SendCMD(ref argstrCMD4); // backlight
				}
				else if (blnBC15)
				{
					string argstrCMD5 = "BKL," + Strings.UCase(Module1.RadioSetting[1] + ",RED");
					Response = Module1.SendCMD(ref argstrCMD5);
				}
				else if (bln346)
				{
					string argstrCMD6 = "BLT," + Module1.RadioSetting[85] + C + C + Module1.RadioSetting[95];
					Response = Module1.SendCMD(ref argstrCMD6);
				}
				else if (bln325P2)
				{
					string argstrCMD7 = "BLT," + Module1.RadioSetting[85] + C + C + Module1.RadioSetting[95];
					Response = Module1.SendCMD(ref argstrCMD7);
				}
				else if (Bln396XT)
				{
					string argstrCMD8 = "BLT," + Module1.RadioSetting[85] + C + Module1.RadioSetting[2] + C + Module1.RadioSetting[95];
					Response = Module1.SendCMD(ref argstrCMD8);
				}
				else if (bln996XT)
				{
					string argstrCMD9 = "BKL," + Strings.UCase(Module1.RadioSetting[1] + "," + Strings.UCase(Module1.RadioSetting[2]));
					Response = Module1.SendCMD(ref argstrCMD9); // backlight
				}
				else if (bln15XT)
				{
					string argstrCMD10 = "BKL," + Strings.UCase(Module1.RadioSetting[1] + ",RED");
					Response = Module1.SendCMD(ref argstrCMD10); // backlight
				}
				if (Response != "OK")
				{
					Module1.sngErr += 1f;
					string argstrMsg1 = "Error setting backlight";
					Mod996.GenLog(ref argstrMsg1);
				}
				if (!blnXT)
				{
					string argstrCMD11 = "PRI," + Module1.RadioSetting[3];
					Response = Module1.SendCMD(ref argstrCMD11); // priority mode
				}
				else
				{
					string argstrCMD12 = "PRI," + Module1.RadioSetting[3] + C + Module1.RadioSetting[89] + C + Module1.RadioSetting[93];
					Response = Module1.SendCMD(ref argstrCMD12);
				} // priority mode
				if (Response != "OK")
				{
					Module1.sngErr += 1f;
					string argstrMsg2 = "Error setting priority";
					Mod996.GenLog(ref argstrMsg2);
				}
				string argstrCMD13 = "CNT," + Module1.RadioSetting[29];
				Response = Module1.SendCMD(ref argstrCMD13); // lcd contrast
				if (!Bln396XT & !bln346)
				{
					string argstrCMD14 = "DUD," + Module1.RadioSetting[31];
					Response = Module1.SendCMD(ref argstrCMD14); // lcd orientation
					if (Response != "OK")
					{
						Module1.sngErr += 1f;
						string argstrMsg3 = "Error on DUD";
						Mod996.GenLog(ref argstrMsg3);
					}
				}
				if (blnXT) // send band plan setting
				{
					SendDBC(blnAnalog, Module1.strMDL);
				}
				// display mode & act chan disp on/off
				strBuff = Module1.RadioSetting[28];
				if (strBuff == "3" & blnXT == false)
				{
					strBuff = "2";
				}
				Module1.RadioSetting[106] = Conversion.Val(Module1.RadioSetting[106]).ToString();
				DISP_UID = Module1.MakeBinary(ref Module1.RadioSetting[108]).ToString();
				if (!blnXT)
				{
					strCMD[0] = "SCN," + strBuff + C + Module1.RadioSetting[30] + C + C + C + C + C + C + C + C + C + C + C + C + C + C + C + C + C + C;
				}
				else
				{
					strCMD[0] = "SCN," + strBuff + C + C + Module1.RadioSetting[96] + C + Module1.RadioSetting[97] + C + C + Module1.RadioSetting[106] + C + DISP_UID + ",,,,,,,,,,,,,,";
				}

				Response = Module1.SendCMD(ref strCMD[0]);
				CommonWX(Module1.strMDL);
				CommonToneOut(ref blnXT, Module1.strMDL);

				if (Bln996)
				{
					string argstrCMD15 = "AGV," + Module1.RadioSetting[25] + C + Module1.RadioSetting[26];
					Response = Module1.SendCMD(ref argstrCMD15); // auto gain  setting
				}
				else if (blnBC15)
				{
					string argstrCMD16 = "AGV," + Module1.RadioSetting[25] + C;
					Response = Module1.SendCMD(ref argstrCMD16); // auto gain  setting
				}
				else if (Bln396XT | bln996XT)
				{
					strAGV = Strings.Split(Module1.RadioSetting[87], ",");
					if (Information.UBound(strAGV) == 5)
					{
						string argstrCMD17 = "AGV,,," + strAGV[0] + C + strAGV[1] + C + strAGV[2] + C + strAGV[3] + C + strAGV[4];
						Response = Module1.SendCMD(ref argstrCMD17);
						// command n/a on 346
					}
				}
				if (blnBC15 | bln15XT) // set default beartracker state
				{
					x = (int)Math.Round(Conversion.Val(Module1.RadioSetting[109]));
					if (x > 0 & x <= 67)
					{
						string argstrCMD18 = "STT," + Module1.varState[x, 0];
						Response = Module1.SendCMD(ref argstrCMD18);
						if (Response != "OK")
						{
							Module1.sngErr += 1f;
							string argstrMsg4 = "Cannot set BT State";
							Mod996.GenLog(ref argstrMsg4);
						}
					}
				}
				if (Response != "OK")
				{
					Module1.sngErr += 1f;
					string argstrMsg5 = "Error setting AGC";
					Mod996.GenLog(ref argstrMsg5);
				}
				if (blnXT == false)
				{
					CommonAGC();
					string argstrCMD19 = "KBP," + Module1.RadioSetting[4];
					Response = Module1.SendCMD(ref argstrCMD19); // key beep
				}
				else if (bln346 | Bln396XT) // send  KBP for XTs 
				{
					string argstrCMD20 = "KBP," + Module1.RadioSetting[4] + C + Module1.MakeBinary(ref Module1.RadioSetting[104]) + C + Module1.MakeBinary(ref Module1.RadioSetting[105]);
					Response = Module1.SendCMD(ref argstrCMD20);
					// battery settings
					if (Conversion.Val(Module1.RadioSetting[107]) < 1d)
					{
						Module1.RadioSetting[107] = "5";
					}
					if (Module1.strMDL != "BC346XTC")
					{
						string argstrCMD21 = "BSV," + Module1.MakeBinary(ref Module1.RadioSetting[86]) + C + Module1.RadioSetting[107];
						Response = Module1.SendCMD(ref argstrCMD21); // battery save
					}
				}
				else if (blnXT)
				{
					string argstrCMD22 = "KBP," + Module1.RadioSetting[4] + C + C + Module1.MakeBinary(ref Module1.RadioSetting[105]);
					Response = Module1.SendCMD(ref argstrCMD22);
				}
				if (Response != "OK")
				{
					Module1.sngErr = (float)(Module1.sngErr + Conversions.ToDouble("1"));
					string argstrMsg6 = "Error setting keybeep or BSV";
					Mod996.GenLog(ref argstrMsg6);
				}

				string argstrCMD23 = "OMS," + Module1.RadioSetting[5] + "," + Module1.RadioSetting[6] + C + Module1.RadioSetting[22] + C + Module1.RadioSetting[23];
				Response = Module1.SendCMD(ref argstrCMD23); // opening message
				if (Response != "OK")
				{
					Module1.sngErr += 1f;
					string argstrMsg7 = "Error setting opening text";
					Mod996.GenLog(ref argstrMsg7);
				}
				// Search/Close Call Settings
				intDelay = (int)Math.Round(Conversion.Val(MakeDelay(Module1.RadioSetting[21], blnXT)));
				CODE_SRCH = Module1.RadioSetting[24];
				if (CODE_SRCH == "2" & blnXT == false | CODE_SRCH == "2" & blnAnalog)
				{
					CODE_SRCH = "1"; // P25 NAC not supported on all scanners
				}
				if (Bln996 == true)
				{
					strCMD[0] = "SCO," + Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.RadioSetting[17])), 1] + C + Module1.RadioSetting[18] + C + Module1.RadioSetting[33] + C;
					strCMD[1] = intDelay + "," + Module1.RadioSetting[40] + C + CODE_SRCH + C + Module1.RadioSetting[43] + C;
					strCMD[2] = Module1.RadioSetting[41] + C + "AUTO,8" + C + Module1.RadioSetting[32];
					strCMD[3] = C + Module1.RadioSetting[42];
				}
				else if (blnBC15 == true)
				{
					strCMD[0] = "SCO," + Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.RadioSetting[17])), 1] + C + Module1.RadioSetting[18] + C + Module1.RadioSetting[33] + C;
					strCMD[1] = intDelay + "," + Module1.RadioSetting[40] + C + CODE_SRCH + C + Module1.RadioSetting[43] + C;
					strCMD[2] = Module1.RadioSetting[41] + C + C + C + Module1.RadioSetting[32];
					strCMD[3] = C + Module1.RadioSetting[42];
				}
				else if (Bln396XT == true)
				{
					strCMD[0] = "SCO," + C + Module1.RadioSetting[18] + C + Module1.RadioSetting[33] + C;
					strCMD[1] = intDelay + ",," + CODE_SRCH + C + Module1.RadioSetting[43] + C;
					strCMD[2] = Module1.RadioSetting[41] + ",,," + Module1.RadioSetting[32] + C + C + Module1.RadioSetting[101] + C;
					strCMD[3] = Module1.RadioSetting[102] + C + Module1.RadioSetting[103];
				}
				else if (bln346 == true)
				{
					strCMD[0] = "SCO," + C + Module1.RadioSetting[18] + C + Module1.RadioSetting[33] + C;
					strCMD[1] = intDelay + ",," + CODE_SRCH + C + Module1.RadioSetting[43] + C;
					strCMD[2] = Module1.RadioSetting[41] + ",,," + Module1.RadioSetting[32] + C + C + C;
					strCMD[3] = C;
				}
				else if (bln996XT)
				{
					strCMD[0] = "SCO," + C + Module1.RadioSetting[18] + C + Module1.RadioSetting[33] + C;
					strCMD[1] = intDelay + ",," + CODE_SRCH + C + Module1.RadioSetting[43] + C;
					strCMD[2] = Module1.RadioSetting[41] + ",,," + Module1.RadioSetting[32] + C + Module1.RadioSetting[42] + C + Module1.RadioSetting[101] + C;
					strCMD[3] = Module1.RadioSetting[102] + C + Module1.RadioSetting[103];
				}
				else if (bln15XT) // UPDATE WHEN I HAVE THE 15XT PROTOCOL
				{
					strCMD[0] = "SCO," + C + Module1.RadioSetting[18] + C + Module1.RadioSetting[33] + C;
					strCMD[1] = intDelay + ",," + CODE_SRCH + C + Module1.RadioSetting[43] + C;
					strCMD[2] = Module1.RadioSetting[41] + ",,," + Module1.RadioSetting[32] + C + Module1.RadioSetting[42] + C + Module1.RadioSetting[101] + C;
					strCMD[3] = Module1.RadioSetting[102] + C + Module1.RadioSetting[103];
				}

				string argstrCMD24 = strCMD[0] + strCMD[1] + strCMD[2] + strCMD[3];
				Response = Module1.SendCMD(ref argstrCMD24); // close call settings
															 // even more close call settings

				strCMD[0] = "CLC," + Module1.RadioSetting[7] + C + Module1.RadioSetting[8] + C + C + Module1.RadioSetting[13] + C + Module1.RadioSetting[15] + C;
				strCMD[1] = Module1.RadioSetting[11] + C + Module1.RadioSetting[14] + C + Module1.RadioSetting[10] + C + Module1.RadioSetting[21] + C + Module1.RadioSetting[9];
				if (string.IsNullOrEmpty(Module1.RadioSetting[98]))
				{
					Module1.RadioSetting[98] = "NONE";
					Module1.RadioSetting[99] = "OFF";
					Module1.RadioSetting[100] = "0";
				}
				ALT_COLOR = Module1.RadioSetting[99];
				if (bln325P2 & ALT_COLOR != "OFF")
				{
					ALT_COLOR = "RED";
				}
				ALT_PATTERN = Module1.RadioSetting[100];
				ALT_PATTERN = ChgAlertCode(ALT_PATTERN, ALT_COLOR, Module1.strMDL);
				if (Bln396XT | bln996XT)
				{
					strCMD[1] += C + Module1.RadioSetting[98] + C + ALT_COLOR + C + ALT_PATTERN;
				}
				else if (bln346 | bln15XT)
				{
					strCMD[1] += C + Module1.RadioSetting[98] + C + C + ALT_PATTERN;
				}
				string argstrCMD25 = strCMD[0] + strCMD[1];
				Response = Module1.SendCMD(ref argstrCMD25);
				if (Response != "OK")
				{
					Module1.sngErr += 1f;
					string argstrMsg8 = "Error setting Close Call";
					Mod996.GenLog(ref argstrMsg8);
				}
				// global IF Exchange

				if (blnXT)
				{
					// Response = SendCMD("CIE")
					if (Response == "ERR")
					{
						Module1.sngErr += 1f;
						string argstrMsg9 = "Error clearing Global IF";
						Mod996.GenLog(ref argstrMsg9);
					}
					intChan = 0;
					if (Module1.strIFEX is Array)
					{
						var loopTo = Information.UBound(Module1.strIFEX);
						for (intChan = 0; intChan <= loopTo; intChan++)
						{
							if (Conversion.Val(Module1.strIFEX[intChan]) > 0d)
							{
								string argstrCMD26 = "RIE," + Conversion.Val(Module1.strIFEX[intChan]) * 10000d;
								Response = Module1.SendCMD(ref argstrCMD26);
								if (Response != "OK")
								{
									Module1.sngErr += 1f;
									string argstrMsg10 = "RIE ERROR " + Response + " " + Module1.strIFEX[intChan];
									Mod996.GenLog(ref argstrMsg10);
								}
							}
						}
					}
				}
				// search key assignments
				strCMD[0] = "SHK,";
				if (Bln996 == true)
				{
					for (x = 1; x <= 6; x++)
					{
						strCMD[0] = strCMD[0] + Module1.RadioSetting[33 + x];

						if (x != 6)
							strCMD[0] = strCMD[0] + C;
					}
				}
				else
				{
					strCMD[1] = Module1.RadioSetting[34];
					strCMD[2] = Module1.RadioSetting[35];
					strCMD[3] = Module1.RadioSetting[36];
					for (x = 1; x <= 3; x++)
					{
						if (blnXT & strCMD[x] == "FRS/GMRS")
						{
							strCMD[x] = "FRS/GMRS/MURS";
						}
					}
					strCMD[0] += strCMD[1] + C + strCMD[2] + C + strCMD[3] + ",,,";
				}

				Response = Module1.SendCMD(ref strCMD[0]);
				lstSystems.Enabled = true;
				// broadcast screen settings
				x = 0;
				// i dont freakin understand how this works
				for (cnt = 0; cnt <= 19; cnt += 2)
				{
					x = x + 1;
					if (x == 10)
						x = 0;
					strCMD[0] = "BBS," + x + C + Conversion.Val(Module1.RadioSetting[51 + cnt]) * 10000d + C + Conversion.Val(Module1.RadioSetting[52 + cnt]) * 10000d;
					Response = Module1.SendCMD(ref strCMD[0]);
				}
				// service search settings
				for (x = 1; x <= 13; x++)
				{
					cnt = x;
					AGC_ANALOG = Module1.strSSXT[x, 1];
					AGC_DIGITAL = Module1.strSSXT[x, 2];
					P25WAITING = Module1.strSSXT[x, 3];
					if (cnt == 13)
						cnt = 15; // adjust for weird uniden gap
					strCMD[0] = null;

					if (blnXT == false)
					{

						strCMD[0] = "SSP," + cnt + C + MakeDelay(Module1.strSS[x, 2], blnXT) + C + Module1.strSS[x, 3] + C + Module1.strSS[x, 4] + C + Module1.strSS[x, 8] + C;
						strCMD[1] = Module1.strSS[x, 5] + C + Module1.strSS[x, 6] + C + Module1.strSS[x, 7];
					}
					else if (Bln396XT == true)
					{
						strCMD[0] = "SSP," + cnt + C + MakeDelay(Module1.strSS[x, 2], blnXT) + C + Module1.strSS[x, 3] + C + Module1.strSS[x, 4] + C + Module1.strSS[x, 8] + C;
						strCMD[1] = Module1.strSS[x, 5] + C + Module1.strSS[x, 6] + C + C + Mod996.MakeItKosherNumTag(Module1.strSSXT[x, 4]) + C + AGC_ANALOG + C + AGC_DIGITAL + C + P25WAITING;
					}
					else if (bln346 == true & cnt != 15 & cnt != 10)
					{
						strCMD[0] = "SSP," + cnt + C + MakeDelay(Module1.strSS[x, 2], blnXT) + C + Module1.strSS[x, 3] + C + Module1.strSS[x, 4] + C + Module1.strSS[x, 8] + C;
						strCMD[1] = Module1.strSS[x, 5] + C + Module1.strSS[x, 6] + C + C + Mod996.MakeItKosherNumTag(Module1.strSSXT[x, 4]) + ",,,";
					}
					else if (bln996XT)
					{
						strCMD[0] = "SSP," + cnt + C + MakeDelay(Module1.strSS[x, 2], blnXT) + C + Module1.strSS[x, 3] + C + Module1.strSS[x, 4] + C + Module1.strSS[x, 8] + C;
						strCMD[1] = Module1.strSS[x, 5] + C + Module1.strSS[x, 6] + C + Module1.strSS[x, 7] + C + Mod996.MakeItKosherNumTag(Module1.strSSXT[x, 4]) + C + AGC_ANALOG + C + AGC_DIGITAL + C + P25WAITING;
					}
					else if (bln15XT)
					{
						strCMD[0] = "SSP," + cnt + C + MakeDelay(Module1.strSS[x, 2], blnXT) + C + Module1.strSS[x, 3] + C + Module1.strSS[x, 4] + C + Module1.strSS[x, 8] + C;
						strCMD[1] = Module1.strSS[x, 5] + C + Module1.strSS[x, 6] + C + Module1.strSS[x, 7] + C + Mod996.MakeItKosherNumTag(Module1.strSSXT[x, 4]) + ",,,";

					}
					if (!string.IsNullOrEmpty(strCMD[0]))
					{
						string argstrCMD27 = strCMD[0] + strCMD[1];
						Response = Module1.SendCMD(ref argstrCMD27);
					}
				}

				uploadGDO(); // gps settings


				// custom search ranges
				for (x = 1; x <= 10; x++)
					strCMD[5] = strCMD[5] + Module1.FlipIt(ref Module1.CustSearch[x, 8]);

				string argstrCMD28 = "CSG," + strCMD[5];
				Response = Module1.SendCMD(ref argstrCMD28);
				for (x = 1; x <= 10; x++)
				{
					intChan = x;
					if (intChan == 10)
						intChan = 0;
					strCMD[0] = "CSP," + intChan + C + Module1.CustSearch[x, 0] + C + Conversion.Val((Conversions.ToDouble(Module1.CustSearch[x, 1]) * 10000d).ToString()) + C + Conversion.Val((Conversions.ToDouble(Module1.CustSearch[x, 2]) * 10000d).ToString()) + C;
					strCMD[1] = Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.CustSearch[x, 3])), 1] + C + Module1.CustSearch[x, 4] + C + Module1.CustSearch[x, 5] + C;
					strCMD[2] = MakeDelay(Module1.CustSearch[x, 6], blnXT) + C + Module1.CustSearch[x, 7] + C + Module1.CustSearch[x, 9] + C + Module1.CustSearch[x, 15] + C;
					if (Bln996 == true)
					{
						strCMD[3] = Module1.CustSearch[x, 10] + C + Module1.APCOMode + C + Module1.APCOThreshold + C;
					}
					else if (blnBC15 == true)
					{
						strCMD[3] = Module1.CustSearch[x, 10] + C + C + C;
					}
					strCMD[4] = Module1.CustSearch[x, 12] + C + Module1.CustSearch[x, 13] + C + Module1.CustSearch[x, 14];
					if (string.IsNullOrEmpty(Module1.CustSearch[x, 11]))
						Module1.CustSearch[x, 11] = "NONE";
					if (Bln396XT == true)
					{
						strBuff = Mod996.OldMid(Module1.CustSearch[x, 16], 2, 1);
						strCMD[3] = Module1.CustSearch[x, 10] + ",,," + Module1.CustSearch[x, 12] + C + Module1.CustSearch[x, 13] + C + C;
						strCMD[4] = Module1.CustSearch[x, 11] + C + Mod996.OldMid(Module1.CustSearch[x, 16], 1, 1) + C + strBuff + C;
						strCMD[4] += Strings.Mid(Module1.CustSearch[x, 16], 3);
					}
					else if (bln346 == true)
					{
						strCMD[3] = Module1.CustSearch[x, 10] + ",,," + Module1.CustSearch[x, 12] + C + Module1.CustSearch[x, 13] + C + C;
						strCMD[4] = Module1.CustSearch[x, 11] + C + C + C;
					}
					else if (bln996XT)
					{
						strBuff = Mod996.OldMid(Module1.CustSearch[x, 16], 2, 1);
						strCMD[3] = Module1.CustSearch[x, 10] + ",,," + Module1.CustSearch[x, 12] + C + Module1.CustSearch[x, 13] + C + Module1.CustSearch[x, 14] + C;
						strCMD[4] = Module1.CustSearch[x, 11] + C + Mod996.OldMid(Module1.CustSearch[x, 16], 1, 1) + C + strBuff + C;
						strCMD[4] += Strings.Mid(Module1.CustSearch[x, 16], 3);
					}
					else if (bln15XT)
					{
						strCMD[3] = Module1.CustSearch[x, 10] + ",,," + Module1.CustSearch[x, 12] + C + Module1.CustSearch[x, 13] + C + Module1.CustSearch[x, 14] + C;
						strCMD[4] = Module1.CustSearch[x, 11] + C + C + C;
					}
					string argstrCMD29 = strCMD[0] + strCMD[1] + strCMD[2] + strCMD[3] + strCMD[4];
					Response = Module1.SendCMD(ref argstrCMD29);
				}
				// cUSTOM BAND PLAN
				if (blnXT)
				{
					UploadCBP();
				}
			} // send custom settings



			if ((int)chkGlobalLO.CheckState == 1)
			{
				// locked out frequency ranges
				Module1.strCurOp = "Sending Global Frequency Lockouts...";
				for (x = 1; x <= Module1.MaxSearchLockout; x++)
				{
					if (!string.IsNullOrEmpty(Module1.strSearchLockout[x]) & Conversions.ToDouble(Module1.strSearchLockout[x]) != 0d)
					{
						string argstrCMD30 = "LOF," + (Conversion.Val(Module1.strSearchLockout[x]) * 10000d).ToString();
						Response = Module1.SendCMD(ref argstrCMD30);
						string argstrMode4 = "C";
						CheckMem(ref argstrMode4);
					}
				}
			}
			// find out which sites we are doing
			var loopTo1 = lstSystems.Items.Count - 1;
			for (intList = 0; intList <= loopTo1; intList++)
			{
				lstSystems.SelectedIndex = intList;
				if (lstSystems.GetItemChecked(intList) == true)
				{

					intSystem = (int)Math.Round(Conversion.Val(intSystems[intList]));
					blnSysOK = true;
				}
				// Approve this system for this scanner
				if (Module1.varSite[intSystem, 0, 0, 3] == "8" & Bln396XT == false & bln996XT == false)
				{
					blnSysOK = false;
					string argstrMsg11 = "System " + Module1.varSite[intSystem, 0, 0, 1] + " is a P25 Single Frequency Trunk system and is only supported by the BCD396XT and the BCD996XT. As a result, it will not get uploaded.";
					Mod996.GenLog(ref argstrMsg11);
					Module1.sngErr = Module1.sngErr + 1f;
				}
				else if (Module1.varSite[intSystem, 0, 0, 3] == "7" & blnAnalog)
				{
					blnSysOK = false;
					string argstrMsg12 = "System " + Module1.varSite[intSystem, 0, 0, 1] + " is a P25 system and is only supported by the digital scanners. As a result, it will not get uploaded.";
					Mod996.GenLog(ref argstrMsg12);
					Module1.sngErr = Module1.sngErr + 1f;
				}
				else if (Module1.varSite[intSystem, 0, 0, 3] == "9" & !DMRCapable) // Dont upload a DMR or MOTOTRBO system to an incapable scanner
				{
					blnSysOK = false;
					string argstrMsg13 = "System " + Module1.varSite[intSystem, 0, 0, 1] + " is a MotoTRBO system and not supported on this scanner. It will not be uploaded";
					Mod996.GenLog(ref argstrMsg13);
					Module1.sngErr = Module1.sngErr + 1f;
				}
				else if (Module1.varSite[intSystem, 0, 0, 3] == "10" & !DMRCapable) // Dont upload a DMR or MOTOTRBO system to an incapable scanner
				{
					blnSysOK = false;
					string argstrMsg14 = "System " + Module1.varSite[intSystem, 0, 0, 1] + " is a DMR system and not supported on this scanner. It will not be uploaded";
					Mod996.GenLog(ref argstrMsg14);
					Module1.sngErr = Module1.sngErr + 1f;
				}

				strSysType = Module1.SysType[Conversions.ToInteger(Module1.varSite[intSystem, 0, 0, 3]), 1];
				// are there any P25 sites and this is analog? THen abort
				if (strSysType == "MOT2")
				{
					for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
					{
						if (Module1.varSite[intSystem, intSite, 0, 9] == "6" & blnAnalog)
						{
							blnSysOK = false;
							string argstrMsg15 = "System " + Module1.varSite[intSystem, 0, 0, 1] + " is a P25 system and is only supported by the digital scanners. As a result, it will not get uploaded.";
							Mod996.GenLog(ref argstrMsg15);
							Module1.sngErr = Module1.sngErr + 1f;
						}
					}
				}


				if (Module1.varSite[intSystem, 0, 0, 3] == "1")
				{
					// create system, store

					Array.Clear(strCMD, 0, strCMD.Length);
					if (blnXT == true)
					{
						strCMD[0] = "," + Module1.MakeBinary(ref Module1.varSite[intSystem, 0, 0, 32]); // system protect on/off
					}
					string localSendCMD() { string argstrCMD5 = "CSY,CNV" + strCMD[0]; var ret = Module1.SendCMD(ref argstrCMD5); return ret; }

					intIndex = (int)Math.Round(Conversion.Val(localSendCMD()));
					if (intIndex == -1)
					{
						Module1.sngErr += 1f;
						blnSysOK = false;
						string argstrMsg16 = "Unable to generate system " + Module1.varSite[intSystem, 0, 0, 1];
						Mod996.GenLog(ref argstrMsg16);
						// Exit if?
						// Exit if?
					}
					string argstrMode5 = "";
					CheckMem(ref argstrMode5);
					// Begin applying site setting
					// begin translating
					Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]);
					Module1.intSitesFound = Module1.intSitesFound + 1f;
					strName = Module1.varSite[intSystem, 0, 0, 1];
					strQK = Module1.varSite[intSystem, 0, 0, 4];
					intHoldTime = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 5]));
					intLockout = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 2]));
					intDelay = (int)Math.Round(Conversion.Val(MakeDelay(Module1.varSite[intSystem, 0, 0, 6], blnXT)));
					intDataSkip = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 9]));
					Array.Clear(strCMD, 0, strCMD.Length);
					strRange = GPS.MakeGPS(Module1.varSite[intSystem, 0, 0, 21], blnXT);
					Module1.varSite[intSystem, 0, 0, 34] = "0"; // Clear change flag after upload
					strCMD[0] = "SIN," + intIndex + "," + strName + "," + strQK + C + intHoldTime + C + intLockout + C + MakeDelay(intDelay.ToString(), blnXT) + C;
					STATE = Module1.varState[(int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 33])), 0];

					// CONVENTIONAL SYSTEM ONLY!!!!!!!!!!!!
					if (Bln996 == true)
					{
						strCMD[1] = intDataSkip + C + C + C + Module1.varSite[intSystem, 0, 0, 48] + C + Module1.varSite[intSystem, 0, 0, 49] + C;
						strCMD[2] = Module1.varSite[intSystem, 0, 0, 7] + C + Module1.varSite[intSystem, 0, 0, 24] + C + Module1.varSite[intSystem, 0, 0, 19] + C;
						strCMD[3] = Module1.varSite[intSystem, 0, 0, 20] + C + strRange + C + Module1.varSite[intSystem, 0, 0, 22] + C;
					}
					else if (blnBC15 == true)
					{
						strCMD[1] = intDataSkip + C + C + C + C + C;
						strCMD[2] = Module1.varSite[intSystem, 0, 0, 7] + C + Module1.varSite[intSystem, 0, 0, 24] + C + Module1.varSite[intSystem, 0, 0, 19] + C;
						strCMD[3] = Module1.varSite[intSystem, 0, 0, 20] + C + strRange + C + Module1.varSite[intSystem, 0, 0, 22] + C + STATE;
					}
					else if (Bln396XT == true)
					{
						strCMD[1] = C + C + C + C + C;
						strCMD[2] = Module1.varSite[intSystem, 0, 0, 7] + ",,,,,,," + Module1.varSite[intSystem, 0, 0, 28] + C + Conversion.Val(Module1.varSite[intSystem, 0, 0, 29]) + C;
						strCMD[3] = Conversion.Val(Module1.varSite[intSystem, 0, 0, 30]) + C + Conversion.Val(Module1.varSite[intSystem, 0, 0, 31]);
					}
					else if (bln346 == true)
					{
						strCMD[1] = C + C + C + C + C;
						strCMD[2] = Module1.varSite[intSystem, 0, 0, 7] + ",,,,,,," + Module1.varSite[intSystem, 0, 0, 28] + ",,,";
					}
					else if (bln996XT)
					{
						strCMD[1] = C + C + C + C + C;
						strCMD[2] = Module1.varSite[intSystem, 0, 0, 7] + C + Module1.varSite[intSystem, 0, 0, 24] + ",,,,,," + Module1.varSite[intSystem, 0, 0, 28] + C + Conversion.Val(Module1.varSite[intSystem, 0, 0, 29]) + C;
						strCMD[3] = Conversion.Val(Module1.varSite[intSystem, 0, 0, 30]) + C + Conversion.Val(Module1.varSite[intSystem, 0, 0, 31]);
					}
					else if (bln15XT)
					{
						strCMD[1] = C + C + C + C + C;
						strCMD[2] = Module1.varSite[intSystem, 0, 0, 7] + C + Module1.varSite[intSystem, 0, 0, 24] + ",,,,," + STATE + C + Module1.varSite[intSystem, 0, 0, 28] + ",,,";
					}

					string argstrCMD31 = strCMD[0] + strCMD[1] + strCMD[2] + strCMD[3];
					Response = Module1.SendCMD(ref argstrCMD31);
					if (Response == "ERR" | Response == "-1")
					{
						Module1.sngErr = Module1.sngErr + 1f;
						string argstrMsg17 = "Error creating system " + Module1.varSite[intSystem, 0, 0, 1];
						Mod996.GenLog(ref argstrMsg17);
					}
					// START GROUP LOOP
					if (Conversion.Val(Module1.varSite[intSystem, 0, 0, 10]) > 0d) // are there any groups in this site?
					{
						for (intGroup = 1; intGroup <= Module1.MaxGroups; intGroup++)
						{
							if (!string.IsNullOrEmpty(Module1.varSite[intSystem, intGroup, 0, 2])) // is this a valid group?
							{
								// begin programming group
								string localSendCMD1() { string argstrCMD6 = "AGC," + intIndex; var ret = Module1.SendCMD(ref argstrCMD6); return ret; }

								intGroupIndex = (int)Math.Round(Conversion.Val(localSendCMD1()));
								Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intGroup, 0, 1]);
								Module1.intGroupsFound += 1f;
								strRange = GPS.MakeGPS(Module1.varSite[intSystem, intGroup, 0, 8], blnXT);
								strCMD[0] = "GIN," + intGroupIndex + "," + Module1.varSite[intSystem, intGroup, 0, 1] + "," + Module1.varSite[intSystem, intGroup, 0, 2] + "," + Module1.varSite[intSystem, intGroup, 0, 3];
								if (blnXT == true)
								{
									strRange = GPS.MakeGPS(Module1.varSite[intSystem, intGroup, 0, 8], blnXT);
									strCMD[1] = C + Module1.varSite[intSystem, intGroup, 0, 6] + C + Module1.varSite[intSystem, intGroup, 0, 7] + C + strRange;
									strCMD[1] += C + Conversion.Val(Module1.varSite[intSystem, intGroup, 0, 9]);
								}
								else
								{
									strCMD[1] = "";
								}

								string argstrCMD32 = strCMD[0] + strCMD[1];
								Response = Module1.SendCMD(ref argstrCMD32);
								if (Response == "-1")
								{
									Interaction.MsgBox("Insufficient scanner resources to continue. Aborting.");
									string argstrCMD33 = "EPG";
									ResponseCode = Module1.SendCMD(ref argstrCMD33);
									msc.Close();
									Module1.sngErr = Module1.sngErr + 1f;
									return;
								}

								// BEGIN CHANNEL LOOP
								var loopTo2 = Module1.MaxChan;
								for (intChan = 1; intChan <= loopTo2; intChan++)
								{
									if ((Module1.ChanInfo[intChan, 10] ?? "") == (Module1.varSite[intSystem, intGroup, 0, 10] ?? ""))
									{
										// valid channel
										if (blnAnalog == true & Module1.ChanInfo[intChan, 12] == "2" & chkAnalog.Checked) // skip digital channels
										{
											// do nothing
											Module1.intChnSkip = Module1.intChnSkip + 1;
											Module1.strCurOp = Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intGroup, 0, 1]) + @"\";
											Module1.strCurOp = Module1.strCurOp + Module1.ChanInfo[intChan, 1] + " " + Conversion.Val(Module1.ChanInfo[intChan, 2]).ToString("###0.0000") + "MHz is digital, skipped.";
											Mod996.GenLog(ref Module1.strCurOp);
										}
										else
										{
											strChanName = Module1.ChanInfo[intChan, 1];
											dblFreq = Conversion.Val(Module1.ChanInfo[intChan, 2]) * 10000d;
											strModMode = Module1.ModMode[(int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 4]))];
											intCTCSS = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 9]));
											intToneLock = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 11]));
											intLockout = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 5]));
											intPri = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 7]));
											intAtt = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 6]));
											intAlert = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 8]));
											intRecord = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 3]));
											ALT_PATTERN = Module1.ChanInfo[intChan, 18];
											ALT_COLOR = Module1.ChanInfo[intChan, 17];
											ALT_PATTERN = ChgAlertCode(ALT_PATTERN, ALT_COLOR, Module1.strMDL);
											if (dblFreq > 0d)
											{
												string localSendCMD2() { string argstrCMD7 = "ACC," + intGroupIndex; var ret = Module1.SendCMD(ref argstrCMD7); return ret; }

												lngChannelIndex = (int)Math.Round(Conversion.Val(localSendCMD2()));
											}
											else
											{
												Module1.intChannelsFound = Module1.intChannelsFound - 1f;
												Module1.intChnSkip = Module1.intChnSkip + 1;
												Module1.strCurOp = Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intGroup, 0, 1]) + @"\";
												Module1.strCurOp += Module1.ChanInfo[intChan, 1] + " is 0Mhz, skipped.";
												Mod996.GenLog(ref Module1.strCurOp);
											}
											if (lngChannelIndex == 0 | lngChannelIndex == -1)
											{
												Module1.sngErr = Module1.sngErr + 1f;
												if (dblFreq > 0d)
												{
													Interaction.MsgBox("Critical error, invalid response code or insufficient resources, aborting channel programming");

													intChan = Module1.MaxChan;
													intGroup = Module1.MaxGroups;
													intList = lstSystems.Items.Count - 1;
												}
											}
											strNAC = Mod996.MakeItKosherNAC(Module1.ChanInfo[intChan, 15]);

											Module1.intChannelsFound += 1f;
											strCMD[0] = "CIN," + lngChannelIndex + "," + strChanName + C + dblFreq + C + strModMode;
											strCMD[1] = "," + intCTCSS + "," + intToneLock + "," + intLockout + "," + intPri + "," + intAtt;
											strCMD[3] = null;

											if (Bln996)
											{
												strCMD[2] = "," + intAlert + C + Module1.ChanInfo[intChan, 13] + C + intRecord + C + Module1.ChanInfo[intChan, 12];
											}
											else if (blnBC15)
											{
												strCMD[2] = "," + intAlert + C + Module1.ChanInfo[intChan, 13] + C + intRecord + C;
											}
											else if (bln346)
											{

												strCMD[2] = C + intAlert + C + Module1.ChanInfo[intChan, 13] + ",,,,";
												strCMD[3] = Module1.ChanInfo[intChan, 16] + ",," + ALT_PATTERN + C + Module1.ChanInfo[intChan, 20];
											}
											else if (bln325P2)
											{
												strCMD[2] = C + intAlert + C + Module1.ChanInfo[intChan, 13] + ",," + Module1.ChanInfo[intChan, 12] + C + strNAC + C;
												strCMD[3] = Module1.ChanInfo[intChan, 16] + C + C + ALT_PATTERN + C + Module1.ChanInfo[intChan, 20];
											}
											else if (Bln396XT)
											{
												strCMD[2] = C + intAlert + C + Module1.ChanInfo[intChan, 13] + ",," + Module1.ChanInfo[intChan, 12] + C + strNAC + C;
												strCMD[3] = Module1.ChanInfo[intChan, 16] + C + ALT_COLOR + C + ALT_PATTERN + C + Module1.ChanInfo[intChan, 20];
											}
											else if (bln996XT)
											{
												strCMD[2] = C + intAlert + C + Module1.ChanInfo[intChan, 13] + C + intRecord + C + Module1.ChanInfo[intChan, 12] + C + strNAC + C;
												strCMD[3] = Module1.ChanInfo[intChan, 16] + C + ALT_COLOR + C + ALT_PATTERN + C + Module1.ChanInfo[intChan, 20];
											}
											else if (bln15XT)
											{
												strCMD[2] = C + intAlert + C + Module1.ChanInfo[intChan, 13] + C + intRecord + ",,,";
												strCMD[3] = Module1.ChanInfo[intChan, 16] + ",," + ALT_PATTERN + C + Module1.ChanInfo[intChan, 20];
											}
											if (dblFreq > 0d)
											{
												string argstrCMD34 = strCMD[0] + strCMD[1] + strCMD[2] + strCMD[3];
												ResponseCode = Module1.SendCMD(ref argstrCMD34);
												if (ResponseCode == "ERR")
												{
													Module1.sngErr += 1f;
													string argstrMsg18 = "Error creating channel " + strChanName + C + Module1.ChanInfo[intChan, 2];
													Mod996.GenLog(ref argstrMsg18);
												}
												string argstrMode6 = "C";
												CheckMem(ref argstrMode6);
											}

											else
											{
												// ADD COMMAND FOR SKIPIG CHANNELS
												// += 1

											}
										} // is this a digital channel?
									} // channel loop
								}
							} // is this a valid group
						}
						QGLUL396(ref intIndex, ref intSystem);
					} // are there any groups in this site?
				}

				else if (Conversion.Val(Module1.varSite[intSystem, 0, 0, 3]) > 0d & blnSysOK)
				{
					// this will be a trunking system
					// first create the system

					strSysType = Module1.SysType[Conversions.ToInteger(Module1.varSite[intSystem, 0, 0, 3]), 1];
					if (blnXT == true & strSysType == "MOT1") // convert to XT compatibility
					{
						strSysType = "MOT";
					}
					else if (blnXT == true & strSysType == "MOT2")
					{
						strSysType = "MOT";
					}
					if (blnXT == false & strSysType == "P25S")
					{
						strSysType = "MOT2";
					}
					if (blnXT == true)
					{
						strCMD[0] = "," + Module1.MakeBinary(ref Module1.varSite[intSystem, 0, 0, 32]);  // turn off system protect
					}
					else
					{
						strCMD[0] = "";
					}

					Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]);

					// are there any P25 sites and this is an XT? Then change to P25
					if (strSysType == "MOT" & blnXT)
					{
						for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
						{
							if (Module1.varSite[intSystem, intSite, 0, 9] == "6")
							{
								strSysType = "P25S";
							}
						}
					}
					string localSendCMD3() { string argstrCMD8 = "CSY," + strSysType + strCMD[0]; var ret = Module1.SendCMD(ref argstrCMD8); return ret; }

					intIndex = (int)Math.Round(Conversion.Val(localSendCMD3()));
					string argstrMode7 = "";
					CheckMem(ref argstrMode7);
					// Begin applying site setting
					// begin translatin
					strName = Module1.varSite[intSystem, 0, 0, 1];
					intDelay = (int)Math.Round(Conversion.Val(MakeDelay(Module1.varSite[intSystem, 0, 0, 6], blnXT)));
					Array.Clear(strCMD, 0, strCMD.Length);
					// TRUNKED SYSTEM***********************************
					if (string.IsNullOrEmpty(Module1.varSite[intSystem, 0, 0, 28]))
						Module1.varSite[intSystem, 0, 0, 28] = "NONE";
					Module1.varSite[intSystem, 0, 0, 34] = "0"; // clear system has changed flag
					intRecord = Conversions.ToInteger(Module1.varSite[intSystem, 0, 0, 24]);
					if (blnXT == false)
					{
						strCMD[0] = "SIN," + intIndex + "," + strName + C + C + C + C + intDelay + C + C + C + C;
						strCMD[1] = C + C + C + intRecord + C + C + C + C + C;
					}
					else if (Bln396XT == true)
					{
						strCMD[0] = "SIN," + intIndex + "," + strName + ",,,," + intDelay;
						strCMD[1] = ",,,,,,,,,,,,,";
						strCMD[2] = Module1.varSite[intSystem, 0, 0, 28] + C + Conversion.Val(Module1.varSite[intSystem, 0, 0, 29]) + C + Conversion.Val(Module1.varSite[intSystem, 0, 0, 30]);
						strCMD[3] = C;
					}
					else if (bln346 == true)
					{
						strCMD[0] = "SIN," + intIndex + "," + strName + ",,,," + intDelay;
						strCMD[1] = ",,,,,,,,,,,,,";
						strCMD[2] = Module1.varSite[intSystem, 0, 0, 28] + ",,,";
					}
					else if (bln996XT == true)
					{
						strCMD[0] = "SIN," + intIndex + "," + strName + ",,,," + intDelay;
						strCMD[1] = ",,,,,,," + intRecord + ",,,,,,";
						strCMD[2] = Module1.varSite[intSystem, 0, 0, 28] + C + Conversion.Val(Module1.varSite[intSystem, 0, 0, 29]) + C + Conversion.Val(Module1.varSite[intSystem, 0, 0, 30]);
						strCMD[3] = C;
					}
					else if (bln15XT == true)
					{
						strCMD[0] = "SIN," + intIndex + "," + strName + ",,,," + intDelay;
						strCMD[1] = ",,,,,,," + intRecord + ",,,,,,";
						strCMD[2] = Module1.varSite[intSystem, 0, 0, 28] + ",,,";
					}
					string argstrCMD35 = strCMD[0] + strCMD[1] + strCMD[2] + strCMD[3];
					Response = Module1.SendCMD(ref argstrCMD35);
					// send TGID Lockout list
					UploadLOI(Module1.varSite[intSystem, 0, 0, 23], intIndex.ToString());
					// begin trunk settings
					ID_Search = Module1.MakeBinary(ref Module1.varSite[intSystem, 0, 0, 11]);
					AFS = Module1.MakeBinary(ref Module1.varSite[intSystem, 0, 0, 14]);
					S_Bit = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 12]));
					End_Code = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 13]));
					I_CALL = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 15]));
					FMAP = Conversion.Val(Module1.varSite[intSystem, 0, 0, 16]).ToString();
					strCustFleetMap = MakeFleetMap(ref Module1.varSite[intSystem, 0, 0, 17]);
					EMGL = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 26]));
					EMG = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 25]));
					intDigCode = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 27]));

					Array.Clear(strCMD, 0, strCMD.Length);
					if (Module1.varSite[intSystem, 0, 0, 3] != "2")
					{

						strCustFleetMap = "";
						FMAP = "";
					}
					if (blnXT == false)
					{
						strCMD[0] = "TRN," + intIndex + "," + ID_Search + "," + S_Bit + "," + End_Code + "," + AFS + C;
						strCMD[1] = I_CALL + C + C + EMG + C + EMGL + C + FMAP + C + strCustFleetMap + ",,,,,,,,,," + intDigCode;
					}
					else if (Bln396XT | bln996XT | bln325P2)
					{
						if (Module1.varSite[intSystem, 0, 0, 27] == "1")
						{
							End_Code = 2;
						}

						ALT_COLOR = Module1.varSite[intSystem, 0, 0, 51];
						if (bln325P2 & ALT_COLOR != "OFF")
						{
							ALT_COLOR = "RED";
						}
						strCMD[0] = "TRN," + intIndex + C + ID_Search + C + S_Bit + C + End_Code + C + AFS + ",,,";
						strCMD[1] = EMG + C + EMGL + C + FMAP + C + strCustFleetMap + ",,,,,,,,,,," + Conversion.Val(Module1.varSite[intSystem, 0, 0, 50]);
						strCMD[2] = C + ALT_COLOR + C + Conversion.Val(Module1.varSite[intSystem, 0, 0, 52]) + C + Module1.varSite[intSystem, 0, 0, 53] + C;
						strCMD[3] = Module1.MakeBinary(ref Module1.varSite[intSystem, 0, 0, 54]).ToString(); // SHOULD THERE BE AN EXTRA , HERE ????
					}
					else if (bln346 | bln15XT)
					{
						strCMD[0] = "TRN," + intIndex + C + ID_Search + C + S_Bit + C + End_Code + C + AFS + ",,,";
						strCMD[1] = EMG + C + EMGL + C + FMAP + C + strCustFleetMap + ",,,,,,,,,,," + Conversion.Val(Module1.varSite[intSystem, 0, 0, 50]);
						strCMD[2] = ",," + Conversion.Val(Module1.varSite[intSystem, 0, 0, 52]) + C + C;
						strCMD[3] = Module1.MakeBinary(ref Module1.varSite[intSystem, 0, 0, 54]).ToString();
					}


					string argstrCMD36 = strCMD[0] + strCMD[1] + strCMD[2] + strCMD[3];
					Response = Module1.SendCMD(ref argstrCMD36);
					if (Response == "ERR")
					{
						Module1.sngErr += 1f;
						string argstrMsg19 = "Error sending trunk paramters, system " + Module1.varSite[intSystem, 0, 0, 1];
						Mod996.GenLog(ref argstrMsg19);
					}



					// *************************************************BEGIN SITE LOOP
					for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
					{

						// is this an edacs scat system? if so than this is special
						// *******EDACS/LTR DISASTER CODE STARTS HERE ***************************************************
						if (Conversion.Val(Module1.varSite[intSystem, 0, 0, 3]) == 5d | Conversion.Val(Module1.varSite[intSystem, intSite, 0, 9]) == 12d & blnXT == false) // this is a scat /ltrsystem, treat it different
						{
							string argstrCMD37 = "SIN," + intIndex;
							Response = Module1.SendCMD(ref argstrCMD37);
							Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intSite, 0, 1]) + @"\Trunk Frequencies";
							int argintParam = 14;
							intSiteIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref Response, ref argintParam))); // all trunk frequencies will be appended to system index, not the site index
							if (intSiteIndex > 0) // is this a valid site?
							{
								intSeqIndex = intSiteIndex;
								intTrunkChan = 0;
								for (intChan = 1; intChan <= Module1.MaxTrunkFreq; intChan++) // search through every trunk freq, if applicable then upload to scanner
								{
									if ((Module1.strTrunkFreq[intChan, 2] ?? "") == (Module1.varSite[intSystem, intSite, 0, 10] ?? "") & !string.IsNullOrEmpty(Module1.strTrunkFreq[intChan, 2])) // is this a valid trunk frequency? Then upload!
									{
										string argstrCMD38 = "ACC," + intSeqIndex;
										Response = Module1.SendCMD(ref argstrCMD38);
										if (Response != "ERR")
										{
											if (Information.IsNumeric(Response))
												lngChannelIndex = Conversions.ToInteger(Response);
											intTrunkChan += 1;
											Module1.intChannelsFound += 1f;
											if (Conversion.Val(Module1.strTrunkFreq[intChan, 1]) != 0d) // preserve LCN
											{
												intTrunkChan = (int)Math.Round(Conversion.Val(Module1.strTrunkFreq[intChan, 1]));
											}
											intRecord = Module1.MakeBinary(ref Module1.strTrunkFreq[intChan, 6]);
											NumTag = Module1.strTrunkFreq[intChan, 4];
											Vol_Offset = Conversion.Val(Module1.strTrunkFreq[intChan, 5]).ToString();
											if (string.IsNullOrEmpty(NumTag))
												NumTag = "NONE";
											if (blnXT == false)
											{
												string argstrCMD39 = "TFQ," + lngChannelIndex + "," + Conversion.Val(Module1.strTrunkFreq[intChan, 0]) * 10000d + C + intTrunkChan + C + Conversion.Val(Module1.strTrunkFreq[intChan, 3]) + C;
												Response = Module1.SendCMD(ref argstrCMD39);
											}
											else if (Bln396XT | bln346)
											{
												string argstrCMD40 = "TFQ," + lngChannelIndex + "," + Conversion.Val(Module1.strTrunkFreq[intChan, 0]) * 10000d + C + intTrunkChan + C + Conversion.Val(Module1.strTrunkFreq[intChan, 3]) + ",," + NumTag + C + Vol_Offset + C;
												Response = Module1.SendCMD(ref argstrCMD40);
											}
											else if (bln15XT | bln996XT)
											{
												string argstrCMD41 = "TFQ," + lngChannelIndex + "," + Conversion.Val(Module1.strTrunkFreq[intChan, 0]) * 10000d + C + intTrunkChan + C + Conversion.Val(Module1.strTrunkFreq[intChan, 3]) + C + intRecord + C + NumTag + C + Vol_Offset + C;
												Response = Module1.SendCMD(ref argstrCMD41);
											}
											string argstrMode8 = "C";
											CheckMem(ref argstrMode8);
										}
										else
										{
											Module1.sngErr += 1f;
											string argstrMsg20 = "Error adding trunk frequency " + Conversion.Val(Module1.strTrunkFreq[intChan, 0]);
											Mod996.GenLog(ref argstrMsg20);
										} // response=err
									} // valid trunk frequency
								}
								// UPLOAD SITE PARAMETERS

								strQK = Module1.varSite[intSystem, intSite, 0, 2];
								intHoldTime = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 4]));
								intLO = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 3]));
								intAtt = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 7]));
								intConCh = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 8]));
								strStartKey = Module1.varSite[intSystem, intSite, 0, 12];
								strLat = Module1.varSite[intSystem, intSite, 0, 13];
								strLong = Module1.varSite[intSystem, intSite, 0, 14];
								strRange = GPS.MakeGPS(Module1.varSite[intSystem, intSite, 0, 15], blnXT);
								intGPSEnable = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 16]));
								strModMode = Module1.varSite[intSystem, intSite, 0, 6];
								STATE = Module1.varState[(int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 32])), 0];

								Array.Clear(strCMD, 0, strCMD.Length);
								if (Bln996 == true)
								{
									strCMD[0] = "SIF," + intSiteIndex + C + strName + C + strQK + C + intHoldTime + C + intLO + C + strModMode;
									strCMD[1] = C + intAtt + C + intConCh + C + Module1.varSite[intSystem, intSite, 0, 26] + C + Module1.varSite[intSystem, intSite, 0, 27];
									strCMD[2] = C + strStartKey + C;
									strCMD[3] = strLat + C + strLong + C + strRange + C + intGPSEnable + C;
								}
								else if (blnBC15 == true)
								{
									strCMD[0] = "SIF," + intSiteIndex + C + strName + C + strQK + C + intHoldTime + C + intLO + C + strModMode;
									strCMD[1] = C + intAtt + C + intConCh + C + C;
									strCMD[2] = C + strStartKey + C;
									strCMD[3] = strLat + C + strLong + C + strRange + C + intGPSEnable + C + STATE;
								}
								else if (Bln396XT | bln996XT)
								{
									strCMD[0] = "SIF," + intSiteIndex + C + strName + C + strQK + C + intHoldTime + C + intLO + C;
									strCMD[1] = strModMode + C + intAtt + C + Module1.varSite[intSystem, intSite, 0, 8] + C + C;
									strCMD[2] = C + strStartKey + C;
									strCMD[3] = strLat + C + strLong + C + strRange + C + intGPSEnable + ",,,,";
									strCMD[4] = Module1.varSite[intSystem, intSite, 0, 61] + C;
								}
								else if (bln346)
								{
									strCMD[0] = "SIF," + intSiteIndex + C + strName + C + strQK + C + intHoldTime + C + intLO + C;
									strCMD[1] = strModMode + C + intAtt + C + Module1.varSite[intSystem, intSite, 0, 8] + C + C;
									strCMD[2] = C + strStartKey + C;
									strCMD[3] = strLat + C + strLong + C + strRange + C + intGPSEnable + ",,,,,";
									strCMD[4] = null;
								}
								else if (bln15XT)
								{
									strCMD[0] = "SIF," + intSiteIndex + C + strName + C + strQK + C + intHoldTime + C + intLO + C;
									strCMD[1] = strModMode + C + intAtt + C + Module1.varSite[intSystem, intSite, 0, 8] + C + C;
									strCMD[2] = C + strStartKey + C;
									strCMD[3] = strLat + C + strLong + C + strRange + C + intGPSEnable + C + STATE + ",,,,";
									strCMD[4] = null;
								}
								string argstrCMD42 = strCMD[0] + strCMD[1] + strCMD[2] + strCMD[3] + strCMD[4];
								Module1.SendCMD(ref argstrCMD42);
								string argstrMode9 = "";
								CheckMem(ref argstrMode9);

							}
							intSite = Module1.MaxGroups; // do not continue further with a SCAT system
						}
						// EDACS SCAT /LTR BREAKS POINT END ******************************************************************
						else if (Conversion.Val(Module1.varSite[intSystem, intSite, 0, 5]) == 3d)  // a trunk site is present, upload it
						{
							// create a site first
							// if this is a mp25 motorola going to an XT, then change it for the user
							// since they never read the instructions anyway
							strSysType = Module1.SiteType[(int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 9])), 1];
							if (strSysType == "MP25" & blnXT)
							{
								strSysType = "P25S";
							}
							else if (strSysType == "P25S" & !blnXT)
							{
								strSysType = "MP25";
							}
							string localSendCMD4() { string argstrCMD9 = "AST," + intIndex + C + strSysType; var ret = Module1.SendCMD(ref argstrCMD9); return ret; }

							intSiteIndex = (int)Math.Round(Conversion.Val(localSendCMD4()));
							if (intSiteIndex == -1 & Module1.varSite[intSystem, intSite, 0, 9] == "13")
							{
								// if a custom 800mhz system was attempted and failed then
								strCMD[3] = "Cannot create a 800Mhz Custom/Rebanded site. This is likely due to your scanner not being loaded with latest firmware required to support this site. Other possible cause is scanner is out of memory. As a result, this site will be skipped.";
								cnt = (int)Interaction.MsgBox(strCMD[3], MsgBoxStyle.Critical, Module1.varSite[intSystem, intSite, 0, 1]);
							}
							if (intSiteIndex > -1)
							{
								if (Conversion.Val(Module1.varSite[intSystem, intSite, 0, 9]) == 6d & blnAnalog | Module1.varSite[intSystem, intSite, 0, 9] == "14" & blnAnalog) // Do not upload a P25 site to a 15
								{
									Module1.strLog = Module1.strLog + "SITE " + Module1.varSite[intSystem, intSite, 0, 1] + " is a P25-only site. It will not be uploaded." + Constants.vbNewLine;
								}
								else
								{
									Module1.intSitesFound += 1f;
									Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intSite, 0, 1]) + "";
									strName = Module1.varSite[intSystem, intSite, 0, 1];
									strQK = Module1.varSite[intSystem, intSite, 0, 2];
									intHoldTime = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 4]));
									intLO = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 3]));
									strModMode = Module1.varSite[intSystem, intSite, 0, 6];
									intAtt = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 7]));
									intConCh = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 8]));
									strStartKey = Module1.varSite[intSystem, intSite, 0, 12];
									strLat = Module1.varSite[intSystem, intSite, 0, 13];
									strLong = Module1.varSite[intSystem, intSite, 0, 14];
									strRange = GPS.MakeGPS(Module1.varSite[intSystem, intSite, 0, 15], blnXT);
									intGPSEnable = (int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 16]));
									switch (Module1.varSite[intSystem, intSite, 0, 9] ?? "") // set system paramters for XT series, base on site type
									{
										case "1": // mot standard
											strSysType = "STD,,";
											break;
										case "2": // mot splint
											strSysType = "SPL,,";
											break;
										case "3": // mot 900mhz
											strSysType = "STD,,";
											break;
										case "4": // mot vhf
											strSysType = "CUSTOM,,";
											break;
										case "5": // mot uhf
											strSysType = "CUSTOM,,";
											break;
										case "6": // mot P25
											strSysType = "STD,,";
											break;
										case "7": // mot standar
											strSysType = "STD,,";
											break;
										case "8": // mot splint
											strSysType = "SPL,,";
											break;
										case "9": // edacs narrow
											strSysType = ",NARROW,";
											break;

										case "10": // edacs wide
											strSysType = ",,";
											break;
										case "11": // scat
											strSysType = ",,";
											break;
										case "12": // ltr
											strSysType = ",,";
											break;
										case "13": // reband
											strSysType = "CUSTOM,,";
											break;
										default:
											strSysType = ",,";
											break;
									}
									// SEND SITE INFO

									Array.Clear(strCMD, 0, strCMD.Length);
									STATE = Module1.varState[(int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 32])), 0];
									if (Bln996 == true)
									{
										strCMD[0] = "SIF," + intSiteIndex + C + strName + C + strQK + C + intHoldTime + C + intLO + C + strModMode;
										strCMD[1] = C + intAtt + C + intConCh + C + Module1.varSite[intSystem, intSite, 0, 26] + C + Module1.varSite[intSystem, intSite, 0, 27];
										strCMD[2] = C + strStartKey + C;
										strCMD[3] = strLat + C + strLong + C + strRange + C + intGPSEnable + C;
									}
									else if (blnBC15 == true)
									{
										strCMD[0] = "SIF," + intSiteIndex + C + strName + C + strQK + C + intHoldTime + C + intLO + C + strModMode;
										strCMD[1] = C + intAtt + C + intConCh + C + C;
										strCMD[2] = C + strStartKey + C;
										strCMD[3] = strLat + C + strLong + C + strRange + C + intGPSEnable + C + STATE;
									}
									else if (Bln396XT | bln996XT)
									{
										strCMD[0] = "SIF," + intSiteIndex + C + strName + C + strQK + C + intHoldTime + C + intLO + C;
										strCMD[1] = strModMode + C + intAtt + C + Module1.varSite[intSystem, intSite, 0, 8] + C + C;
										strCMD[2] = C + strStartKey + C;
										strCMD[3] = strLat + C + strLong + C + strRange + C + intGPSEnable + C + C;
										strCMD[4] = strSysType + Module1.varSite[intSystem, intSite, 0, 61] + C;
									}
									else if (bln346)
									{
										strCMD[0] = "SIF," + intSiteIndex + C + strName + C + strQK + C + intHoldTime + C + intLO + C;
										strCMD[1] = strModMode + C + intAtt + C + Module1.varSite[intSystem, intSite, 0, 8] + C + C;
										strCMD[2] = C + strStartKey + C;
										strCMD[3] = strLat + C + strLong + C + strRange + C + intGPSEnable + C + C;
										strCMD[4] = strSysType + C;
									}
									else if (bln15XT)
									{
										strCMD[0] = "SIF," + intSiteIndex + C + strName + C + strQK + C + intHoldTime + C + intLO + C;
										strCMD[1] = strModMode + C + intAtt + C + Module1.varSite[intSystem, intSite, 0, 8] + C + C;
										strCMD[2] = C + strStartKey + C;
										strCMD[3] = strLat + C + strLong + C + strRange + C + intGPSEnable + C + STATE + C;
										strCMD[4] = strSysType + C;
									}
									string argstrCMD43 = strCMD[0] + strCMD[1] + strCMD[2] + strCMD[3] + strCMD[4];
									Module1.SendCMD(ref argstrCMD43);
									if (Response == "ERR")
									{
										Module1.sngErr = Module1.sngErr + 1f;
										string argstrMsg21 = "Error sending site parameters, scanner may be out of resources. Site " + Module1.varSite[intSystem, intGroup, 0, 1];
										Mod996.GenLog(ref argstrMsg21);
									}
									// If this is a rebanded system, send band plan
									if (Module1.varSite[intSystem, intSite, 0, 9] == "13" & intSiteIndex >= 0)
									{
										int argintSys = (int)Math.Round(Conversion.Val(intSystem.ToString()));
										int argintSiteIndex = (int)Math.Round(Conversion.Val(intSiteIndex.ToString()));
										CommonSendReband(ref argintSys, ref intSite, ref argintSiteIndex); // MCP
									}
									else if (Module1.varSite[intSystem, intSite, 0, 9] == "13" & intSiteIndex < 0)
									{
										Module1.sngErr = Module1.sngErr + 1f;
										string argstrMsg22 = "Can't send Motorola Custom Bandplan - Update your scanner's firmware";
										Mod996.GenLog(ref argstrMsg22);
									}
									string argstrMode10 = "";
									CheckMem(ref argstrMode10);
									if (Module1.varSite[intSystem, intSite, 0, 9] == "4" & blnXT == false | Module1.varSite[intSystem, intSite, 0, 9] == "5" & blnXT == false)
									{
										// setup for MBP
										short argintParamType = 0;
										short argintParamRow = 0;
										intBase[0] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType, ref argintParamRow);
										short argintParamType1 = 0;
										short argintParamRow1 = 1;
										intBase[1] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType1, ref argintParamRow1);
										short argintParamType2 = 0;
										short argintParamRow2 = 2;
										intBase[2] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType2, ref argintParamRow2);
										short argintParamType3 = 2;
										short argintParamRow3 = 0;
										intMStep[0] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType3, ref argintParamRow3);
										short argintParamType4 = 2;
										short argintParamRow4 = 1;
										intMStep[1] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType4, ref argintParamRow4);
										short argintParamType5 = 2;
										short argintParamRow5 = 2;
										intMStep[2] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType5, ref argintParamRow5);
										short argintParamType6 = 3;
										short argintParamRow6 = 0;
										intOffset[0] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType6, ref argintParamRow6);
										short argintParamType7 = 3;
										short argintParamRow7 = 1;
										intOffset[1] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType7, ref argintParamRow7);
										short argintParamType8 = 3;
										short argintParamRow8 = 2;
										intOffset[2] = Mod996.GetBPParam(ref intSystem, ref intSite, ref argintParamType8, ref argintParamRow8);
										// send motorola band plan
										strCMD[0] = "MBP," + intSiteIndex + C + intBase[0] + C + intMStep[0] + C + intOffset[0] + C;
										strCMD[1] = intBase[1] + C + intMStep[1] + C + intOffset[1] + C;
										strCMD[2] = intBase[2] + C + intMStep[2] + C + intOffset[2];
										string argstrCMD44 = strCMD[0] + strCMD[1] + strCMD[2];
										Module1.SendCMD(ref argstrCMD44);
									}
									else if (Module1.varSite[intSystem, intSite, 0, 9] == "4" & blnXT == true | Module1.varSite[intSystem, intSite, 0, 9] == "5" & blnXT == true)
									{
										bool argblnSilent = true;
										Mod996.AutoCalcUpper(ref intSystem, ref intSite, ref argblnSilent);
										CommonSendReband(ref intSystem, ref intSite, ref intSiteIndex);

									}

									// *****************************************apco band plan
									if (Module1.varSite[intSystem, intSite, 0, 9] == "6" & !blnAnalog | Module1.varSite[intSystem, intSite, 0, 9] == "14" & blnAnalog == false) // this is a P25 system
									{
										CommonABP(intSystem, intSite, intSiteIndex);
									}
									// while the system index is available, upload frequencies
									// grab the sequence index
									intSeqIndex = intSiteIndex; // EQUALS THE INDEX NUMBER FOR THE SITE
									if (intSeqIndex > 0) // is this a valid site?
									{
										intTrunkChan = 0;
										Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intSite, 0, 1]) + @"\Trunk Frequencies";

										for (intChan = 1; intChan <= Module1.MaxTrunkFreq; intChan++) // search through every trunk freq, if applicable then upload to scanner
										{
											if ((Module1.strTrunkFreq[intChan, 2] ?? "") == (Module1.varSite[intSystem, intSite, 0, 10] ?? "") & !string.IsNullOrEmpty(Module1.strTrunkFreq[intChan, 2])) // is this a valid trunk frequency? Then upload!
											{
												string argstrCMD45 = "ACC," + intSeqIndex;
												Response = Module1.SendCMD(ref argstrCMD45);
												if (Response != "ERR" & Response != "-1")
												{
													if (Information.IsNumeric(Response))
														lngChannelIndex = Conversions.ToInteger(Response);
													intTrunkChan = intTrunkChan + 1;
													Module1.intChannelsFound = Module1.intChannelsFound + 1f;
													if (Conversion.Val(Module1.strTrunkFreq[intChan, 1]) != 0d) // preserve LCN
													{

														intTrunkChan = (int)Math.Round(Conversion.Val(Module1.strTrunkFreq[intChan, 1]));
													}
													intRecord = Module1.MakeBinary(ref Module1.strTrunkFreq[intChan, 6]);
													NumTag = Module1.strTrunkFreq[intChan, 4];
													Vol_Offset = Conversion.Val(Module1.strTrunkFreq[intChan, 5]).ToString();
													if (string.IsNullOrEmpty(NumTag))
														NumTag = "NONE";
													if (blnXT == false)
													{
														string argstrCMD46 = "TFQ," + lngChannelIndex + "," + Conversion.Val(Module1.strTrunkFreq[intChan, 0]) * 10000d + C + intTrunkChan + C + Conversion.Val(Module1.strTrunkFreq[intChan, 3]) + C;
														Response = Module1.SendCMD(ref argstrCMD46);
													}
													else if (Bln396XT | bln346)
													{
														string argstrCMD47 = "TFQ," + lngChannelIndex + "," + Conversion.Val(Module1.strTrunkFreq[intChan, 0]) * 10000d + C + intTrunkChan + C + Conversion.Val(Module1.strTrunkFreq[intChan, 3]) + ",," + NumTag + C + Vol_Offset + C;
														Response = Module1.SendCMD(ref argstrCMD47);
													}
													else if (bln15XT | bln996XT)
													{
														string argstrCMD48 = "TFQ," + lngChannelIndex + "," + Conversion.Val(Module1.strTrunkFreq[intChan, 0]) * 10000d + C + intTrunkChan + C + Conversion.Val(Module1.strTrunkFreq[intChan, 3]) + C + intRecord + C + NumTag + C + Vol_Offset + C;
														Response = Module1.SendCMD(ref argstrCMD48);
													}
													string argstrMode11 = "C";
													CheckMem(ref argstrMode11);
												}
												else
												{
													Module1.sngErr += 1f;
													string argstrMsg23 = "Error adding trunk frequency " + Conversion.Val(Module1.strTrunkFreq[intChan, 0]);
													Mod996.GenLog(ref argstrMsg23);
												}
												if (Response == "-1")
												{
													string argstrMsg24 = "Scanner out of resources or other error - skipping remainder trunk frequencies";
													Mod996.GenLog(ref argstrMsg24);
													intChan = Module1.MaxTrunkFreq;
												}
											}
										}
									}
								} // is the site valid?
								  // is this a mp25 system?
							}
							else
							{
								Module1.sngErr += 1f;
								string argstrMsg25 = "Unable to add site - scanner may be out of resources";
								Mod996.GenLog(ref argstrMsg25);
							} // end if valid site
						} // is site index positive?
					}
					// That was fun, now add channel groups

					for (intGroup = 1; intGroup <= Module1.MaxGroups; intGroup++)
					{
						if (Conversion.Val(Module1.varSite[intSystem, intGroup, 0, 5]) == 2d) // is this a valid group?
						{
							// begin programming group
							string localSendCMD5() { string argstrCMD10 = "AGT," + intIndex; var ret = Module1.SendCMD(ref argstrCMD10); return ret; }

							intGroupIndex = (int)Math.Round(Conversion.Val(localSendCMD5()));
							Module1.strCurOp = "Sending system " + Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intGroup, 0, 1]);
							Module1.intGroupsFound = Module1.intGroupsFound + 1f;
							Array.Clear(strCMD, 0, strCMD.Length);
							strRange = GPS.MakeGPS(Module1.varSite[intSystem, intGroup, 0, 8], blnXT);
							if (blnXT == false)
							{
								strCMD[0] = "GIN," + intGroupIndex + "," + Module1.varSite[intSystem, intGroup, 0, 1] + "," + Module1.varSite[intSystem, intGroup, 0, 2] + "," + Module1.varSite[intSystem, intGroup, 0, 3];
							}
							else
							{
								strCMD[0] = "GIN," + intGroupIndex + "," + Module1.varSite[intSystem, intGroup, 0, 1] + "," + Module1.varSite[intSystem, intGroup, 0, 2] + "," + Module1.varSite[intSystem, intGroup, 0, 3];
								strCMD[1] = C + Module1.varSite[intSystem, intGroup, 0, 6] + C + Module1.varSite[intSystem, intGroup, 0, 7] + C + strRange;
								strCMD[1] += C + Conversion.Val(Module1.varSite[intSystem, intGroup, 0, 9]);
							}
							string argstrCMD49 = strCMD[0] + strCMD[1];
							Response = Module1.SendCMD(ref argstrCMD49);
							if (Response != "OK")
							{
								string argstrMsg26 = "Failed adding group " + Module1.varSite[intSystem, intGroup, 0, 1] + ". Please report this to the FreeSCAN yahoo group.";
								Mod996.GenLog(ref argstrMsg26);
								Module1.sngErr += 1f;
							}
							// BEGIN CHANNEL LOOP
							var loopTo3 = Module1.MaxChan;
							for (intChan = 1; intChan <= loopTo3; intChan++)
							{
								if ((Module1.ChanInfo[intChan, 10] ?? "") == (Module1.varSite[intSystem, intGroup, 0, 10] ?? ""))
								{
									// valid channel
									if (blnAnalog == true & Module1.ChanInfo[intChan, 6] == "2" & chkAnalog.Checked) // skip uploading a digital channel to analog scanner
									{
										Module1.intChnSkip += 1;
										Module1.strCurOp = Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSystem, intGroup, 0, 1]) + @"\";
										Module1.strCurOp += Module1.ChanInfo[intChan, 1] + " " + Module1.ChanInfo[intChan, 2] + " is digital, skipped.";
										Mod996.GenLog(ref Module1.strCurOp);
									}
									else
									{
										Module1.intChannelsFound += 1f;
										string argstrCMD50 = "ACT," + intGroupIndex;
										strBuff = Module1.SendCMD(ref argstrCMD50);
										lngChannelIndex = (int)Math.Round(Conversion.Val(strBuff)); // append channel
										if (lngChannelIndex == 0) // error
										{
											lngChannelIndex = (int)Interaction.MsgBox("Critical error, possibly caused by insufficient scanner resources. Aborting", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical));
											intGroup = Module1.MaxGroups;
											intChan = Module1.MaxChan;
											intList = lstSystems.Items.Count - 1;
											Module1.sngErr += 1f;
										}
										Array.Clear(strCMD, 0, strCMD.Length);
										if (string.IsNullOrEmpty(Module1.ChanInfo[intChan, 19]))
											Module1.ChanInfo[intChan, 19] = "NONE";
										if (string.IsNullOrEmpty(Module1.ChanInfo[intChan, 20]))
											Module1.ChanInfo[intChan, 20] = "OFF";
										strBuff = Strings.Trim(Module1.ChanInfo[intChan, 2]);
										if (!string.IsNullOrEmpty(Module1.ChanInfo[intChan, 1]))
										{
											strName = Module1.ChanInfo[intChan, 1];
										}
										else
										{
											strName = "ID: " + strBuff;
										}
										intRecord = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 7]));
										Vol_Offset = Module1.ChanInfo[intChan, 22];
										Audio_Type = Module1.ChanInfo[intChan, 6];
										ALT_PATTERN = Module1.ChanInfo[intChan, 21];
										ALT_COLOR = Module1.ChanInfo[intChan, 20];
										ALT_PATTERN = ChgAlertCode(ALT_PATTERN, ALT_COLOR, Module1.strMDL);

										if (bln325P2 & ALT_COLOR != "OFF")
										{
											ALT_COLOR = "RED";
										}
										if (Bln996 == true)
										{
											strCMD[0] = "TIN," + lngChannelIndex + C + strName + C;
											strCMD[1] = strBuff + C + Module1.ChanInfo[intChan, 3] + C + C;
											strCMD[2] = Module1.ChanInfo[intChan, 4] + C + Module1.ChanInfo[intChan, 5] + C + Module1.ChanInfo[intChan, 7] + C;
											strCMD[3] = Audio_Type;
										}
										else if (blnBC15 == true)
										{
											strCMD[0] = "TIN," + lngChannelIndex + C + strName + C;
											strCMD[1] = strBuff + C + Module1.ChanInfo[intChan, 3] + C + C;
											strCMD[2] = Module1.ChanInfo[intChan, 4] + C + Module1.ChanInfo[intChan, 5] + C + Module1.ChanInfo[intChan, 7] + C;
											strCMD[3] = "";
										}
										else if (Bln396XT == true | bln325P2)
										{
											strCMD[0] = "TIN," + lngChannelIndex + C + strName + C;
											strCMD[1] = strBuff + C + Module1.ChanInfo[intChan, 3] + C + Module1.ChanInfo[intChan, 8] + C;
											strCMD[2] = Module1.ChanInfo[intChan, 4] + C + Module1.ChanInfo[intChan, 5] + C;
											strCMD[3] = C + Audio_Type + C + Module1.ChanInfo[intChan, 19] + C + ALT_COLOR;
											strCMD[4] = C + ALT_PATTERN + C + Vol_Offset;
										}
										else if (bln346 == true)
										{
											strCMD[0] = "TIN," + lngChannelIndex + C + strName + C;
											strCMD[1] = strBuff + C + Module1.ChanInfo[intChan, 3] + C + Conversion.Val(Module1.ChanInfo[intChan, 8]) + C;
											strCMD[2] = Module1.ChanInfo[intChan, 4] + C + Module1.ChanInfo[intChan, 5] + ",,,";
											strCMD[3] = Module1.ChanInfo[intChan, 19] + C;
											strCMD[4] = C + ALT_PATTERN + C + Vol_Offset;
										}
										else if (bln996XT == true)
										{
											strCMD[0] = "TIN," + lngChannelIndex + C + strName + C;
											strCMD[1] = strBuff + C + Module1.ChanInfo[intChan, 3] + C + Module1.ChanInfo[intChan, 8] + C;
											strCMD[2] = Module1.ChanInfo[intChan, 4] + C + Module1.ChanInfo[intChan, 5] + C + intRecord.ToString();
											strCMD[3] = C + Audio_Type + C + Module1.ChanInfo[intChan, 19] + C + ALT_COLOR;
											strCMD[4] = C + ALT_PATTERN + C + Vol_Offset;
										}
										else if (bln15XT == true)
										{
											strCMD[0] = "TIN," + lngChannelIndex + C + strName + C;
											strCMD[1] = strBuff + C + Module1.ChanInfo[intChan, 3] + C + Conversion.Val(Module1.ChanInfo[intChan, 8]) + C;
											strCMD[2] = Module1.ChanInfo[intChan, 4] + C + Module1.ChanInfo[intChan, 5] + ",," + intRecord.ToString() + C;
											strCMD[3] = Module1.ChanInfo[intChan, 19] + C;
											strCMD[4] = C + ALT_PATTERN + C + Vol_Offset;
										}

										string argstrCMD51 = strCMD[0] + strCMD[1] + strCMD[2] + strCMD[3] + strCMD[4];
										Response = Module1.SendCMD(ref argstrCMD51);
										if (Response == "ERR")
										{
											Module1.sngErr += 1f;
											string argstrMsg27 = "Unable to store TGID, COMMS error or scanner out of memory " + Module1.varSite[intSystem, intGroup, 0, 1];
											Mod996.GenLog(ref argstrMsg27);
										}
										if (Response == "ERR" & Module1.sngErr > 25f)
										{
											intChan = Module1.MaxChan;
											intGroup = Module1.MaxGroups;
											string argstrMsg28 = "Too many errors, aborting remainder of system " + Module1.varSite[intSystem, 0, 0, 1];
											Mod996.GenLog(ref argstrMsg28);
										}
										string argstrMode12 = "C";
										CheckMem(ref argstrMode12);
									} // is this a digital channel?
								} // channel loop
							} // channel loop
						}
					} // top loop of this section
					QGLUL396(ref intIndex, ref intSystem); // send group quickkey status
				}
				else if (blnSysOK)
				{
					Module1.sngErr += 1f;
					if (intGroup > 257)
						intGroup = 258;
					string argstrMsg29 = "Skipped site " + Module1.varSite[intSystem, intGroup, 0, 1] + " - insufficient scanner memory";
					Mod996.GenLog(ref argstrMsg29);
				}  // site index>0
				   // End If     'end the big system? loop
			}
			string argstrMode13 = "";
			CheckMem(ref argstrMode13);
			if ((int)chkSysQK.CheckState == 1)
				UploadQSL(); // SEND SYSTEM quick key state
			if (Bln396XT | bln346)
			{
				RestoreVolSql(Module1.strMDL);
			}
			Module1.strCurOp = "Finished uploading systems. Click on 'Close' to continue.";
			// If a BCT15 or BCT15X and a full reset was done, kill beartracker
			if (optWriteMode[0].Checked & Strings.InStr(Module1.strMDL, "BCT15") != 0)
			{
				string argstrCMD52 = "BTL,1,1,1,1";
				ResponseCode = Module1.SendCMD(ref argstrCMD52);
				if (ResponseCode != "OK")
				{
					Module1.sngErr += 1f;
					string argstrMsg30 = "Error disabling Bear Tracker";
					Mod996.GenLog(ref argstrMsg30);
				}
			}
			string argstrCMD53 = "EPG";
			ResponseCode = Module1.SendCMD(ref argstrCMD53);
			CheckResume(); // go back to normal scanning
			msc.Close();

			if (Visible == true)
			{
				cmdClose.Focus();
			}
			else
			{
				{
					var withBlock = My.MyProject.Forms.lblSiteNote;
					if (Module1.sngErr == 0f)
					{
						string argintMessage = "Upload complete with no errors";
						withBlock.DispStat(ref argintMessage);
					}
					else
					{
						string argintMessage1 = "Errors during upload";
						withBlock.DispStat(ref argintMessage1);
						Visible = true;
					}
				}
			}


			SetFinishGraphic();
			return;
		criticerror:
			;

			string argstrMode14 = "F";
			Module1.IOGraphic(ref argstrMode14);

			int argintCode = Information.Err().Number;
			Module1.ErrorHandler(ref argintCode, ref Module1.strLog);
			Information.Err().Number = argintCode;
			if (msc.IsOpen == true)
				msc.Close();


		}
		public void SetFinishGraphic()
		{
			if (lblErr.Text == "0")
			{
				string argstrMode = "D";
				Module1.IOGraphic(ref argstrMode);
			}
		}



		public void ShowComSettings()
		{
			// displays current com port settings
			cmdSetupCom.Text = "COM" + Module1.RadioSetting[44] + " " + Module1.RadioSetting[45] + "...";
		}
		public string MakeItKosher(ref string strItem)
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
				if (Strings.Asc(strChar) <= 31 | Strings.Asc(strChar) >= 127)
				{
					// replace with null
					strChar = "";
				}
				strKosher = strKosher + strChar;
			}
			MakeItKosherRet = strKosher;
			return MakeItKosherRet;

		}





		// UPGRADE_WARNING: Form event Form1.Activate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void Form1_Activated(object eventSender, EventArgs eventArgs)
		{
			ShowComSettings();
			// LoadPrefs()
		}

		private void Form1_Load(object eventSender, EventArgs eventArgs)
		{

			ShowComSettings();
			LoadPrefs();
			Module1.InitCOMPort();

		}


		// UPGRADE_NOTE: Form_Terminate was upgraded to Form_Terminate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		// UPGRADE_WARNING: Form1 event Form.Terminate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void Form_Terminate_Renamed()
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}

		private void Form1_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}

		public void initForm()
		{
			Module1.strLog = "";
			Module1.intChannelsFound = 0f;
			Module1.intGroupsFound = 0f;
			Module1.intSitesFound = 0f;
			Module1.sngErr = 0f;
			Module1.intChnSkip = 0;
			WriteStats();
			lblOp.Text = "Click on 'Start Upload' to upload";
		}
		public void WriteStats()
		{
			// displays a total count for all sites,channels,groups found
			lblSystemsFound.Text = Module1.intSitesFound.ToString();
			lblGroupsFound.Text = Module1.intGroupsFound.ToString();
			lblChannelsFound.Text = Module1.intChannelsFound.ToString();
			lblErr.Text = Module1.sngErr.ToString();
			lblChnSkip.Text = Module1.intChnSkip.ToString();
		}

		private void lblErr_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmConsole.Visible = true;
		}

		public void mnuAbort_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmCommsDownload.mnuAbort_Click(null, new EventArgs());
		}

		public void mnuCopyClipbaord_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmCommsDownload.mnuCopyLog_Click(null, new EventArgs());
		}

		public void mnuScannerCOMPort_Click(object eventSender, EventArgs eventArgs)
		{
			Enabled = false;
			My.MyProject.Forms.frmCOMPort.Visible = true;
			My.MyProject.Forms.frmCOMPort.Activate();
		}

		public void mnuScannerQKEdit_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmQKEdit.initForm();
			My.MyProject.Forms.frmQKEdit.Visible = true;
		}

		private void msc_OnComm(object eventSender, EventArgs eventArgs)
		{

		}

		private void Timer1_Tick(object eventSender, EventArgs eventArgs)
		{
			intTimer = intTimer + 1;
			if (intTimer == 10)
				intTimer = 0;
			if (My.MyProject.Forms.lblSiteNote.Visible == false & My.MyProject.Forms.frmDupeN_N.Visible == true)
			{
				My.MyProject.Forms.frmDupeN_N.Visible = false;
			}
		}
		public void uploadGDO()
		{
			// upload gps setting
			string strCMD;
			strCMD = "GDO," + Module1.RadioSetting[46] + "," + Module1.RadioSetting[47] + "," + Module1.RadioSetting[48] + "," + Conversion.Val(Module1.RadioSetting[50]).ToString("##.0") + "," + Module1.RadioSetting[49];
			Module1.SendCMD(ref strCMD);
		}
		public void UploadCBP()
		{
			// upload custom search band plan for custom search
			// verify data is good
			int Srch_Index;
			string Response;
			for (Srch_Index = 0; Srch_Index <= 9; Srch_Index++)
			{
				if (Strings.Len(Module1.CBPData[Srch_Index]) > 8)
				{
					string argstrCMD = "CBP," + Strings.Trim(Conversion.Str(Srch_Index)) + "," + Module1.CBPData[Srch_Index];
					Response = Module1.SendCMD(ref argstrCMD);
					if (Response != "OK")
					{
						Module1.sngErr += 1f;
						string argstrMsg = "Caution:Trouble settings Band Plan on custom search range #" + Srch_Index;
						Mod996.GenLog(ref argstrMsg);
					}
				}
			}
		}
		public void CommonWX(string strMDL)
		{
			if (!Module1.blnDebug)
				;
			// upload weather setting
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 192066


							Input:
							On Error GoTo criticerror

							 */
			string[] strBuff;
			string Response = null;
			string strCMD;
			int cnt, cnt1;
			bool blnXT;
			string strDelay;
			if (Strings.InStr(strMDL, "XT") != 0 | strMDL == "BCT15X")
			{
				blnXT = true;
			}
			else
			{
				blnXT = false;
			}
			// eventually need to add support for record output
			strDelay = MakeDelay(Module1.RadioSetting[73], blnXT);
			strBuff = Strings.Split(Module1.RadioSetting[71], "\t");
			if (Information.UBound(strBuff) >= 2 & blnXT == false)
			{

				strCMD = "WXS," + strDelay + "," + strBuff[1] + "," + strBuff[0];
				if (strMDL == "BCD996T" | strMDL == "BC15T")
				{
					strCMD += ",1";
				}
				Response = Module1.SendCMD(ref strCMD);
			}
			else if (Information.UBound(strBuff) >= 2 & blnXT)
			{
				strCMD = "WXS," + strDelay + "," + strBuff[1] + "," + strBuff[0] + ",," + Module1.MakeBinary(ref Module1.RadioSetting[94]) + ",";
				Response = Module1.SendCMD(ref strCMD);
			}
			if (Response != "OK")
			{
				Module1.sngErr += 1f;
				string argstrMsg = "Unable to set WX";
				Mod996.GenLog(ref argstrMsg);
			}
			strBuff = null;
			strCMD = "";
			cnt1 = 0;
			strBuff = Strings.Split(Module1.RadioSetting[72], "\t");
			if (Information.UBound(strBuff) == 45)
			{
				for (cnt = 0; cnt <= 4; cnt++)
				{
					cnt1 = cnt * 9;
					strCMD = "SGP," + (cnt + 1) + "," + strBuff[cnt1] + "," + strBuff[cnt1 + 1] + "," + strBuff[cnt1 + 2] + "," + strBuff[cnt1 + 3] + ",";
					strCMD = strCMD + strBuff[cnt1 + 4] + "," + strBuff[cnt1 + 5] + "," + strBuff[cnt1 + 6] + "," + strBuff[cnt1 + 7] + "," + strBuff[cnt1 + 8];

					Response = Module1.SendCMD(ref strCMD);
				}
			}
			return;
		criticerror:
			;

			Interaction.MsgBox("Critical error occured , cannot upload Weather settings.");
			return;
		}
		public void Send246WX()
		{
			try
			{
				// upload weather setting
				string[] strBuff;
				string Response, strCMD;
				int cnt, cnt1;
				strBuff = Strings.Split(Module1.RadioSetting[71], "\t");
				if (Information.UBound(strBuff) >= 2)
				{
					strCMD = "WPR," + strBuff[0];

					Response = Module1.SendCMD(ref strCMD);
				}
				strBuff = null;
				strCMD = "";
				cnt1 = 0;
				strBuff = Strings.Split(Module1.RadioSetting[72], "\t");
				if (Information.UBound(strBuff) == 45)
				{
					for (cnt = 0; cnt <= 4; cnt++)
					{
						cnt1 = cnt * 9;
						strCMD = "SGP," + (cnt + 1) + "," + strBuff[cnt1] + "," + strBuff[cnt1 + 1] + "," + strBuff[cnt1 + 2] + "," + strBuff[cnt1 + 3] + ",";
						strCMD = strCMD + strBuff[cnt1 + 4] + "," + strBuff[cnt1 + 5] + "," + strBuff[cnt1 + 6] + "," + strBuff[cnt1 + 7] + "," + strBuff[cnt1 + 8];

						Response = Module1.SendCMD(ref strCMD);
					}
				}
				return;
			}
			catch
			{

				Interaction.MsgBox("Critical error occured , cannot upload Weather settings.");
				return;
			}
		}
		public void ToneUL396()
		{
			// upload toneout settings to radio
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo Oops' at character 196191


							Input:
							On Error GoTo Oops

							 */
			string[] strBuff;
			string[] strBuff1;
			string[] strbuff2;
			string[] strbuff3;
			string[] strBuff5;
			string[] strBuff6;
			string strCMD, Response;
			int cnt, intTonIndex;
			float sngTone1, sngTone2;
			// get settings into buffer

			strBuff = Strings.Split(Module1.RadioSetting[74], "\t"); // name
			strBuff1 = Strings.Split(Module1.RadioSetting[75], "\t"); // frequency
			strbuff2 = Strings.Split(Module1.RadioSetting[76], "\t"); // tone out freqs
			if (Strings.InStr(Module1.RadioSetting[77], "\t") == 0)
			{
				strbuff3 = Strings.Split(Module1.RadioSetting[77], ","); // alert type
			}
			else
			{
				strbuff3 = Strings.Split(Module1.RadioSetting[77], "\t");
			} // alert type
			strBuff5 = Strings.Split(Module1.RadioSetting[78], "\t"); // alert level
			strBuff6 = Strings.Split(Module1.RadioSetting[79], "\t"); // delay time
			if (Information.UBound(strBuff1) == 45 & Information.UBound(strbuff3) == 45)
			{
				for (cnt = 1; cnt <= 10; cnt++)
				{
					intTonIndex = cnt;
					if (cnt == 10)
						intTonIndex = 0; // make up for uniden weirdness
										 // set defaults
					if (string.IsNullOrEmpty(strBuff6[cnt - 1]))
						strBuff6[cnt - 1] = "2"; // delay time
					sngTone1 = (float)(Conversion.Val(strbuff2[(cnt - 1) * 2]) * 10d);
					sngTone2 = (float)(Conversion.Val(strbuff2[(cnt - 1) * 2 + 1]) * 10d);

					strCMD = "TON," + intTonIndex + "," + MakeItKosher(ref strBuff[cnt - 1]) + "," + Conversion.Val(strBuff1[cnt - 1]) * 10000d + ",AUTO,0,";
					strCMD = strCMD + strBuff6[cnt - 1] + "," + Conversion.Val(strbuff3[cnt - 1]) + "," + Conversion.Val(strBuff5[cnt - 1]) + ",";
					strCMD = strCMD + sngTone1 + ",," + sngTone2 + ",,";

					Response = Module1.SendCMD(ref strCMD);
				}
			}
			return;
		Oops:
			;

			Module1.sngErr += 1f;
			string argstrMsg = "Error uploading Fire Tone Out";
			Mod996.GenLog(ref argstrMsg);
		}

		public void CommonSendReband(ref int intSys, ref int intSite, ref int intSiteIndex)
		{
			// sends the MCP band plan to the scanner
			string strBuff, Response;
			// Is there a valid band plan avail
			strBuff = Module1.varSite[intSys, intSite, 0, 62];
			if (Strings.Len(strBuff) < 10)
				return;
			// reformat it for the scanner
			strBuff = Strings.Replace(strBuff, "@", ",");
			// send it away

			string argstrCMD = "MCP," + intSiteIndex + "," + strBuff;
			Response = Module1.SendCMD(ref argstrCMD);
			if (Response != "OK")
			{
				Module1.sngErr = Module1.sngErr + 1f;
				string argstrMsg = "Error attempting to send Motorola Custom Band Plan";
				Mod996.GenLog(ref argstrMsg);
			}
		}
		public string RemoveType(ref string strSysname)
		{
			string RemoveTypeRet = default;
			// removes the type of system from the name
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 200243


							Input:
							On Error Resume Next

							 */
			int intPos;
			intPos = Strings.InStr(strSysname, "]");
			strSysname = Strings.Right(strSysname, Strings.Len(strSysname) - intPos);
			RemoveTypeRet = strSysname;
			return RemoveTypeRet;
		}

		public void CommonABP(int intSystem, int intSite, int intSiteIndex)
		{
			string strCMD;
			int cnt;
			string Response;
			int intChan;
			string[] strFreq;
			string[] strSpacing;
			if (Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 200855


							Input:
							On Error GoTo criticerror

							 */
			strCMD = "ABP," + intSiteIndex;
			strFreq = Strings.Split(Module1.varSite[intSystem, intSite, 0, 30], ",");
			strSpacing = Strings.Split(Module1.varSite[intSystem, intSite, 0, 31], ",");
			if (Information.UBound(strFreq) == 15)
			{
				for (intChan = 0; intChan <= 15; intChan++)
				{
					strCMD += "," + Conversion.Hex(Conversion.Val(strFreq[intChan]) * 1000000d / 5d); // freq
					strCMD += "," + Conversion.Hex(Conversion.Val(strSpacing[intChan]) * 1000d / 125d); // spacing
				}
				Response = Module1.SendCMD(ref strCMD);
				if (Response == "ERR")
					goto criticerror;
			}
			else
			{
				string argstrMsg = "No APCO band plan available for " + Module1.varSite[intSystem, intSite, 0, 1];
				Mod996.GenLog(ref argstrMsg);
			}

			return;
		criticerror:
			;

			string argstrMsg1 = "APCO Upload error " + Module1.varSite[intSystem, intSite, 0, 1];
			Mod996.GenLog(ref argstrMsg1);
			Module1.sngErr += 1f;
		}

		public string ChgAlertCode(string ALT_PATTERN, string ALT_COLOR, string strMdl)
		{
			string ChgAlertCodeRet = default;
			ChgAlertCodeRet = ALT_PATTERN;
			// Takes a 346XT alert pattern mode and converts it to a color XT alert pattern mode to 
			// because the codes are different across scanners
			if (strMdl == "BC346XT" | strMdl == "BCT15X" | strMdl == "BC346XTC")
			{
				if (ALT_COLOR == "OFF" & ALT_PATTERN == "0")
				{
					ChgAlertCodeRet = "0";
				}
				else if (ALT_PATTERN == "0")
				{
					ChgAlertCodeRet = "1";
				}
				else if (ALT_PATTERN == "1")
				{
					ChgAlertCodeRet = "2";
				}
				else if (ALT_PATTERN == "2")
				{
					ChgAlertCodeRet = "3";
				}
			}

			return ChgAlertCodeRet;

		}
		public void SendDBC(bool blnAnalog, string strMDL)
		{
			// Send custom bandplan to XT
			int cnt;
			string STp, strMOD, strBuff;
			string strCMD;
			string Response;
			string C = ",";
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo Critic' at character 203252


							Input:
							On Error GoTo Critic

							 */
			if (strMDL != "BC346XT" | strMDL != "BC346XTC")
			{
				for (cnt = 0; cnt <= 30; cnt++)
				{
					STp = Module1.BandSet[cnt, 0];
					strMOD = Module1.BandSet[cnt, 1];
					strCMD = "DBC," + (cnt + 1).ToString() + C + STp + C + strMOD;
					Response = Module1.SendCMD(ref strCMD);
					if (Response != "OK")
					{
						string argstrMsg = "Caution: Possible issue sending bandplan";
						Mod996.GenLog(ref argstrMsg);
					}
				}
			}
			else
			{
				for (cnt = 0; cnt <= 17; cnt++)
				{
					STp = Module1.BandSet[cnt, 0];
					strMOD = Module1.BandSet[cnt, 1];
					strCMD = "DBC," + (cnt + 1).ToString() + C + STp + C + strMOD;
					Response = Module1.SendCMD(ref strCMD);
					if (Response != "OK")
					{
						string argstrMsg1 = "Caution: Possible issue sending bandplan";
						Mod996.GenLog(ref argstrMsg1);
					}
				}
				for (cnt = 20; cnt <= 24; cnt++)
				{
					STp = Module1.BandSet[cnt, 0];
					strMOD = Module1.BandSet[cnt, 1];
					strCMD = "DBC," + (cnt - 1).ToString() + C + STp + C + strMOD;
					Response = Module1.SendCMD(ref strCMD);
					if (Response != "OK")
					{
						string argstrMsg2 = "Caution: Possible issue sending bandplan";
						Mod996.GenLog(ref argstrMsg2);
					}
				}
				for (cnt = 27; cnt <= 30; cnt++)
				{
					STp = Module1.BandSet[cnt, 0];
					strMOD = Module1.BandSet[cnt, 1];
					strCMD = "DBC," + (cnt - 3).ToString() + C + STp + C + strMOD;
					Response = Module1.SendCMD(ref strCMD);
					if (Response != "OK")
					{

						string argstrMsg3 = "Caution: Possible issue sending bandplan";
						Mod996.GenLog(ref argstrMsg3);
					}
				}
			}
			return;
		critic:
			;

			Interaction.MsgBox("Critical error attempting to set band plan.Uploading will continue but bandplan settings may not be complete.");
			string argstrMsg4 = "Critic BP";
			Mod996.GenLog(ref argstrMsg4);
		}
		public void SaveVolSql(string strMDL)
		{
			// saves volume, backlight state, and squelch settings
			// for the whiners

			string argstrCMD = "VOL";
			strVOL = Module1.SendCMD(ref argstrCMD);
			string argstrCMD1 = "SQL";
			strSQL = Module1.SendCMD(ref argstrCMD1);
			// get back to this'strBKL = ParaParse(SendCMD("BKL"), )
		}
		public void RestoreVolSql(string strMDL)
		{
			string response;
			string argstrCMD = "VOL," + strVOL;
			response = Module1.SendCMD(ref argstrCMD);
			string argstrCMD1 = "SQL," + strSQL;
			response = Module1.SendCMD(ref argstrCMD1);
		}

		private void cmdChkChange_Click(object sender, EventArgs e)
		{
			// checks all  items in list box that have the changed flag\
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 206376


							Input:
							On Error Resume Next

							 */
			int x;
			string SortMode;
			var SysOrder = new string[701, 5]; // 0=Index, 1=Name, 2=QK, 3=Type (short string MOT2)
			SortMode = Interaction.GetSetting("FreeSCAN", "Settings", "SortOrder", "0");
			SysOrder = (string[,])My.MyProject.Forms.lblSiteNote.GetSysArray(SortMode);
			// System.Array.Clear(intSystems, 0, intSystems.Length)
			// SysOrder = lblSiteNote.GetSysArray(SortMode)
			var loopTo = lstSystems.Items.Count - 1;
			for (x = 0; x <= loopTo; x++)
			{
				lstSystems.SelectedIndex = x;
				if (Module1.varSite[(int)Math.Round(Conversion.Val(SysOrder[x, 0])), 0, 0, 34] == "1")
				{
					lstSystems.SetItemChecked(x, true);
				}
				else
				{
					lstSystems.SetItemChecked(x, false);
				}
			}
		}
		public void UploadLOI(string SysID, string SysIndex)
		{
			// Sends all the TGID lockouts to a system
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo LOIError' at character 207465


							Input:
							On Error GoTo LOIError

							 */
			int iPos = 0;
			int iMax = Information.UBound(Module1.GliDX);
			string sBuff = null;
			var loopTo = iMax;
			for (iPos = 0; iPos <= loopTo; iPos++)
			{
				if ((Module1.GliDX[iPos, 0] ?? "") == (SysID ?? ""))
				{
					string argstrCMD = "LOI," + SysIndex + "," + Module1.GliDX[iPos, 1];
					sBuff = Module1.SendCMD(ref argstrCMD);
					if (sBuff != "OK")
					{
						Module1.sngErr += 1f;
						string argstrMsg = "Error sending system TGID lockouts - out of resources?";
						Mod996.GenLog(ref argstrMsg);
						return;
					}
				}
			}
			return;
		LOIError:
			;

			Module1.sngErr += 1f;
			string argstrMsg1 = "Critical Error sending system TGID lockouts";
			Mod996.GenLog(ref argstrMsg1);
		}

		private void cmdSetupCom_Click(object sender, EventArgs e)
		{
			mnuScannerCOMPort_Click(null, null);
		}
	}
}