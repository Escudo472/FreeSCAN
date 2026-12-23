using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmCommsDownload : Form
	{
		private bool oktogo;
		private float intTx, intRx;
		private bool blnQueue, blnNagged;
		private bool bAbortPressed = false;
		public void CommonAGC(ref string strCMD)
		{
			// gets advanced AGC setttings
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 372


							Input:
							On Error Resume Next

							 */
			string[] strBuff;
			string strBuff1, Response;

			Response = Module1.SendCMD(ref strCMD);
			strBuff = Strings.Split(Response, ",");

			if (Information.UBound(strBuff) == 5) // downloaded properly
			{
				Module1.RadioSetting[87] = Response;
			}

			// get P25 wait time, if possible

			string argstrCMD = "PWT";
			Response = Module1.SendCMD(ref argstrCMD);
			if (Information.IsNumeric(Response) == true)
			{
				Module1.RadioSetting[88] = Conversion.Val(Response).ToString();
			}
			else
			{
				Module1.RadioSetting[88] = 0.ToString();
			}
		}


		public void DownloadMCP(ref int intSys, ref int intSite, ref int intIndex)
		{
			// Downloads the MCP band plan
			string Response, strBuff;
			int intCnt;
			string[] strMcp;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 1385


							Input:
							On Error Resume Next

							 */
			strBuff = "";

			string argstrCMD = "MCP," + intIndex;
			Response = Module1.SendCMD(ref argstrCMD);
			if (Response == "ERR")
				return;
			strMcp = Strings.Split(Response, ",");
			if (Information.UBound(strMcp) != 23)
			{
				Module1.sngErr = Module1.sngErr + 1f;
				string argstrMsg = "Can't download Motorola Custom Band Plan, error";
				Mod996.GenLog(ref argstrMsg);
				return;
			}
			for (intCnt = 0; intCnt <= 23; intCnt++)
			{
				strBuff = strBuff + strMcp[intCnt];
				if (intCnt != 23 & intCnt != 3 & intCnt != 7 & intCnt != 11 & intCnt != 15 & intCnt != 19)
				{
					strBuff = strBuff + ",";
				}
				else if (intCnt != 23)
				{
					strBuff = strBuff + "@";
				}
			}
			Module1.varSite[intSys, intSite, 0, 62] = strBuff;
		}
		public void LoadPrefs()
		{

			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2287


							Input:
							On Error Resume Next

							 */
			string[] strPrefs;
			string x;
			x = Interaction.GetSetting("FreeSCAN", "Settings", "DownloadPref", "");
			strPrefs = Strings.Split(x, ",");
			if (Information.UBound(strPrefs) == 5)
			{
				// chkClearMemory.CheckState = CShort(strPrefs(0))
				chkResume.CheckState = (CheckState)Conversions.ToShort(strPrefs[1]);
				chkSysQK.CheckState = (CheckState)Conversions.ToShort(strPrefs[2]);
				chkDownloadCustomSearch.CheckState = (CheckState)Conversions.ToShort(strPrefs[3]);
			}
			chkClearMemory.CheckState = (CheckState)Conversions.ToInteger(false);
			x = Interaction.GetSetting("FreeSCAN", "Settings", "SortDL", "1");
			if (x == "0")
			{
				AutoSortSystemListToolStripMenuItem.Checked = false;
			}
			else
			{
				AutoSortSystemListToolStripMenuItem.Checked = true;

			}
		}
		public void SavePrefs()
		{
			string strArray, C;
			// build the array
			C = ",";
			strArray = ((int)chkClearMemory.CheckState).ToString() + C + ((int)chkResume.CheckState).ToString() + C + ((int)chkSysQK.CheckState).ToString() + C + ((int)chkDownloadCustomSearch.CheckState).ToString() + C;
			strArray = strArray + "0" + C + "0";
			Interaction.SaveSetting("FreeSCAN", "Settings", "DownloadPref", strArray);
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
		public void DownloadQSL()
		{
			// downloads QSL settings from the 396/15/996
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 3899


							Input:
							On Error Resume Next

							 */
			string strBuff, strBuff1;
			int cnt, cnt1;
			string strbuff3;
			strBuff1 = "";
			string argstrCMD = "QSL";
			strBuff = Module1.SendCMD(ref argstrCMD);
			if (Strings.Len(strBuff) == 109)
			{
				// encode it onto the radiosetting(12)
				for (cnt = 1; cnt <= 109; cnt++)
				{

					strbuff3 = Strings.Mid(strBuff, cnt, 1);

					if (strbuff3 == "1" | strbuff3 == "2")
					{

						strBuff1 = strBuff1 + strbuff3;
					}

					else if (strbuff3 == "0")
					{
						strBuff1 = strBuff1 + "2";
					}
				}
				cnt = Strings.Len(strBuff);
				Module1.RadioSetting[12] = strBuff1;
			}
			else
			{
				// insert default string
				Module1.RadioSetting[12] = "1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111";
			}
		}
		public void Download396(string strMDL)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 4912


							Input:
							On Error GoTo criticerror

							 */
			var strCMD = new string[6];
			string strName, Response;
			string strChanName, strQK, strModMode;
			int intIndex, intGroup, intGroupIndex;
			int intToneLock, intSystem, intChannelIndex;
			float intChan;
			float intTrunkIndex;
			string strABP;
			int intABP;
			string ResponseCode, strQGL;
			bool blnDone;
			int cnt;
			string strBuff;

			string strCustFleetMap;
			string strSysType;
			int x, intSeqIndex, intList;
			string strGroup;
			int intSin;
			string strSIN, CResponseCode;
			bool blnLastGroup;
			float intChannel;
			bool blnLastChan;
			string strChan, strTrunk;
			int intTGIDGroupIndex, intSiteLimit;
			string strCustSearchEnable, strSIF;
			bool blnLastSite;
			int intSiteIndex, intSite = default, intSysNum;
			string strMBP;
			int intCurrTrn;
			var blnNoMoreMem = default(bool);
			bool bln230 = default, blnBR330T, Bln246, Bln396;

			strQGL = null;
			strSIF = null;
			Module1.strLog = "";
			Module1.intChannelsFound = 0f;
			Module1.intGroupsFound = 0f;
			Module1.sngErr = 0f;
			blnBR330T = false;
			Bln246 = false;
			Bln396 = false;
			// load programming from radio

			Common_CheckQueue(); // checks to make sure the user queued systems first
								 // should we erase everything in memory before downloading?
			if ((int)chkClearMemory.CheckState == 1)
			{
				My.MyProject.Forms.lblSiteNote.BulkMemoryErase();
				My.MyProject.Forms.lblSiteNote.InitMemoryArray();
				Module1.blnChgSaved = false;
			}

			Module1.blnChgSaved = false;
			Module1.intSitesFound = Conversions.ToSingle(Conversions.ToInteger(Module1.intGroupsFound == Module1.intChannelsFound) == 0);
			intSiteLimit = lstSystems.Items.Count;
			if (intSiteLimit < lstSystems.Items.Count)
			{
				Response = ((int)Interaction.MsgBox("You cannot download more than " + Module1.MaxSystems + " systems. Only the first " + Module1.MaxSystems + " will be downloaded.", Title: "Memory Limit")).ToString();
				intSiteLimit = Module1.MaxSystems;
			}

			strSIN = strMDL;

			if (strSIN == "UBR330T" | strSIN == "BR330T" | strSIN == "UBC3500XLT")
			{
				blnBR330T = true;
			}
			else if (Strings.InStr(strSIN, "246") != 0)
			{
				Bln246 = true;
			}
			else if (Strings.InStr(strSIN, "230") != 0)
			{
				bln230 = true;
				Bln246 = true;
			}
			else if (Strings.InStr(strSIN, "396") != 0)
			{
				Bln396 = true;
			}
			bAbortPressed = false;
			cmdAbortDownload.Enabled = true;
			string argstrCMD = "PRG";
			strBuff = Module1.SendCMD(ref argstrCMD);
			if (Bln246 == false & (int)chkSysQK.CheckState == 1)
			{
				DownloadQSL();
			}
			else if ((int)chkSysQK.CheckState == 1)
			{

				string argstrCMD1 = "QSL";
				strQGL = Module1.SendCMD(ref argstrCMD1);
				if (Strings.Len(strQGL) == 10) // valid response
				{
					Module1.RadioSetting[12] = strQGL + "000000000000000000000000000000000000000000000000000000000000000000000000000000000000000000";
				}
				else
				{
					Module1.RadioSetting[12] = "111111111000000000000000000000000000000000000000000000000000000000000000000000000000000000";
				}
			}

			var loopTo = intSiteLimit;
			for (intSystem = 1; intSystem <= loopTo; intSystem++)
			{
				// begin downloading systems to memory
				lstSystems.SelectedIndex = intSystem - 1;
				intSin = (int)Math.Round(Conversion.Val(Module1.lstArray[intSystem - 1, 0]));
				if (lstSystems.GetItemChecked(intSystem - 1) == true & !bAbortPressed) // yes we want to download this specific system
				{

					string argstrCMD2 = "SIN," + intSin;
					strSIN = Module1.SendCMD(ref argstrCMD2);
					if (strSIN != "ERR" & strSIN != "-1") // if everything is good, make a new system
					{
						// grab the group quick key status
						Module1.RadioSetting[19] = (Conversion.Val(Module1.RadioSetting[19]) + 1d).ToString();
						// what kind of system is this?

						int argintParam = 1;
						strBuff = Module1.ParaParse(ref strSIN, ref argintParam);
						if (strBuff == "RACE")
							strBuff = "CNV"; // convert to CNV for sc230

						int argintParam151 = 1;
						if (Module1.ParaParse(ref strSIN, ref argintParam151) == "CNV")
						{
							Module1.intSitesFound = Module1.intSitesFound + 1f;
							My.MyProject.Forms.lblSiteNote.MakeNewConvSystem();
							intSysNum = Module1.intCurrentSys;
							Module1.intCurrentGroup = 0;
							int argintParam1 = 2;
							Module1.varSite[intSysNum, 0, 0, 1] = Module1.ParaParse(ref strSIN, ref argintParam1); // name
							int argintParam2 = 3;
							Module1.varSite[intSysNum, 0, 0, 4] = Module1.ParaParse(ref strSIN, ref argintParam2); // quick key
							int argintParam3 = 4;
							Module1.varSite[intSysNum, 0, 0, 5] = Module1.ParaParse(ref strSIN, ref argintParam3); // hold time
							int argintParam4 = 5;
							Module1.varSite[intSysNum, 0, 0, 2] = Module1.ParaParse(ref strSIN, ref argintParam4); // lockout
							Module1.varSite[intSysNum, 0, 0, 34] = "0"; // No changes have been made to this system
							if (Bln246 == false)
							{
								int argintParam5 = 6;
								Module1.varSite[intSysNum, 0, 0, 6] = Module1.ParaParse(ref strSIN, ref argintParam5); // delay
							}
							else
							{
								int argintParam6 = 7;
								Module1.varSite[intSysNum, 0, 0, 6] = Module1.ParaParse(ref strSIN, ref argintParam6);
							}

							Module1.varSite[intSysNum, 0, 0, 8] = strQGL; // quick key status
							if (Bln246 == false)
							{
								int argintParam7 = 7;
								Module1.varSite[intSysNum, 0, 0, 9] = Module1.ParaParse(ref strSIN, ref argintParam7); // data skip
							}
							else
							{
								int argintParam8 = 8;
								Module1.varSite[intSysNum, 0, 0, 9] = Module1.ParaParse(ref strSIN, ref argintParam8);
							} // data skip
							  // apco settings
							if (Bln396 == true)
							{

								int argintParam9 = 10;
								strBuff = Module1.ParaParse(ref strSIN, ref argintParam9); // apco mode
								if (strBuff == "AUTO" | strBuff == "MAN" | strBuff == "DFLT")
								{
									Module1.varSite[intSysNum, 0, 0, 48] = strBuff;
									int argintParam10 = 11;
									Module1.varSite[intSysNum, 0, 0, 49] = Module1.ParaParse(ref strSIN, ref argintParam10);
								}
							}
							else
							{
								Module1.varSite[intSysNum, 0, 0, 48] = Module1.APCOMode;
								Module1.varSite[intSysNum, 0, 0, 49] = Module1.APCOThreshold;
							}

							// now begin group loop
							// get the next group id, if any
							if (Bln246 == false)
							{
								int argintParam11 = 14;
								intGroupIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam11)));
							}
							else
							{
								int argintParam12 = 12;
								intGroupIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam12)));
							}
							DownloadQGL(ref intSin, ref intSysNum);
							// is there a group here? if so start GROUP LOOP**************************
							blnLastGroup = false;
							intGroup = 1;
							if (intGroupIndex > 0)
							{
								while (!(blnLastGroup == true | bAbortPressed))
								{
									// download group info
									string argstrCMD3 = "GIN," + intGroupIndex;
									strGroup = Module1.SendCMD(ref argstrCMD3);
									Module1.intGroupsFound = Module1.intGroupsFound + 1f;
									// save group settings
									if (strGroup == "ERR")
									{
										Module1.sngErr = Module1.sngErr + 1f;
										Module1.strLog = Module1.strLog + "Error: Bad Group Data";
										string argstrMsg = "Cannot download group information";
										Mod996.GenLog(ref argstrMsg);
									}
									if (strGroup != "ERR")
									{
										int argintParam13 = 2;
										Module1.varSite[intSysNum, intGroup, 0, 1] = Module1.ParaParse(ref strGroup, ref argintParam13); // GROUP NAME
										int argintParam14 = 3;
										Module1.varSite[intSysNum, intGroup, 0, 2] = Module1.ParaParse(ref strGroup, ref argintParam14); // quickkey
										int argintParam15 = 4;
										Module1.varSite[intSysNum, intGroup, 0, 3] = Module1.ParaParse(ref strGroup, ref argintParam15); // l/o status
										Module1.varSite[intSysNum, intGroup, 0, 5] = 1.ToString(); // group type conv
										Module1.varSite[intSysNum, intGroup, 0, 10] = Module1.CreateGroupID();
										Module1.strCurOp = "Downloading " + Strings.Trim(Module1.varSite[intSysNum, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSysNum, intGroup, 0, 1]);
										// are there any channels available
										blnLastChan = false;
										int argintParam16 = 8;
										intChannelIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strGroup, ref argintParam16)));
										if (intChannelIndex > 0)
										{
											// begin CHANNEL LOOP***************
											string argstrCMD4 = "CIN," + intChannelIndex;
											strChan = Module1.SendCMD(ref argstrCMD4);
											while (!(blnLastChan == true | bAbortPressed))
											{
												Module1.intChannelsFound = Module1.intChannelsFound + 1f;
												intChannel = Module1.InsertChan(ref Module1.varSite[intSysNum, intGroup, 0, 10], true);
												if (intChannel > 0f)
												{
													int argintParam17 = 1;
													Module1.ChanInfo[(int)Math.Round(intChannel), 1] = Module1.ParaParse(ref strChan, ref argintParam17); // channel name
													int argChopMode = 0;
													Module1.ChanInfo[(int)Math.Round(intChannel), 1] = Module1.MakeItKosherSilent(ref Module1.ChanInfo[(int)Math.Round(intChannel), 1], ref argChopMode);
													int argintParam18 = 2;
													int argintParam19 = 2;
													int argintParam20 = 2;
													int argintParam21 = 2;
													Module1.ChanInfo[(int)Math.Round(intChannel), 2] = Conversion.Val((Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam21)) / 10000d).ToString()).ToString(); // frequency
													if (Bln246 == false)
													{
														int argintParam22 = 3;
														string argstrMode = Module1.ParaParse(ref strChan, ref argintParam22);
														Module1.ChanInfo[(int)Math.Round(intChannel), 4] = Module1.RevModModeLookup(ref argstrMode).ToString(); // modmode
														int argintParam23 = 4;
														Module1.ChanInfo[(int)Math.Round(intChannel), 9] = Module1.ParaParse(ref strChan, ref argintParam23); // ctcss
														int argintParam24 = 5;
														Module1.ChanInfo[(int)Math.Round(intChannel), 11] = Module1.ParaParse(ref strChan, ref argintParam24); // TONE lockout
														int argintParam25 = 6;
														Module1.ChanInfo[(int)Math.Round(intChannel), 5] = Module1.ParaParse(ref strChan, ref argintParam25); // lockout
														int argintParam26 = 7;
														Module1.ChanInfo[(int)Math.Round(intChannel), 7] = Module1.ParaParse(ref strChan, ref argintParam26); // priority
														int argintParam27 = 8;
														Module1.ChanInfo[(int)Math.Round(intChannel), 6] = Module1.ParaParse(ref strChan, ref argintParam27); // attenuation
														int argintParam28 = 9;
														Module1.ChanInfo[(int)Math.Round(intChannel), 8] = Module1.ParaParse(ref strChan, ref argintParam28); // alert  tone type
														int argintParam29 = 10;
														Module1.ChanInfo[(int)Math.Round(intChannel), 13] = Module1.ParaParse(ref strChan, ref argintParam29); // alert level
													}
													else
													{
														int argintParam30 = 4;
														string argstrMode1 = Module1.ParaParse(ref strChan, ref argintParam30);
														Module1.ChanInfo[(int)Math.Round(intChannel), 4] = Module1.RevModModeLookup(ref argstrMode1).ToString(); // modmode
														int argintParam31 = 5;
														Module1.ChanInfo[(int)Math.Round(intChannel), 9] = Module1.ParaParse(ref strChan, ref argintParam31); // ctcss
														int argintParam32 = 6;
														Module1.ChanInfo[(int)Math.Round(intChannel), 11] = Module1.ParaParse(ref strChan, ref argintParam32); // TONE lockout
														int argintParam33 = 7;
														Module1.ChanInfo[(int)Math.Round(intChannel), 5] = Module1.ParaParse(ref strChan, ref argintParam33); // lockout
														int argintParam34 = 8;
														Module1.ChanInfo[(int)Math.Round(intChannel), 7] = Module1.ParaParse(ref strChan, ref argintParam34); // priority
														int argintParam35 = 9;
														Module1.ChanInfo[(int)Math.Round(intChannel), 6] = Module1.ParaParse(ref strChan, ref argintParam35); // attenuation
														int argintParam36 = 10;
														Module1.ChanInfo[(int)Math.Round(intChannel), 8] = Module1.ParaParse(ref strChan, ref argintParam36); // alert  tone type
														Module1.ChanInfo[(int)Math.Round(intChannel), 13] = 0.ToString(); // alert level

														int argintParam37 = 3;
														string argintStep = Module1.ParaParse(ref strChan, ref argintParam37);
														Module1.ChanInfo[(int)Math.Round(intChannel), 19] = Module1.RevStepLookup(ref argintStep);
													} // stepsize
													if (Module1.ChanInfo[(int)Math.Round(intChannel), 9] == "0" | string.IsNullOrEmpty(Module1.ChanInfo[(int)Math.Round(intChannel), 9]))
													{
														Module1.ChanInfo[(int)Math.Round(intChannel), 12] = "0"; // audiotype=all
													}
													else
													{
														Module1.ChanInfo[(int)Math.Round(intChannel), 12] = "1";
													} // audiotype=analog
												}
												else
												{
													blnLastGroup = true;
													intSystem = intSiteLimit;
													Module1.sngErr = Module1.sngErr + 1f;
													Interaction.MsgBox("Sorry, but FreeSCAN has insufficient channel memory to continue downloading.");
												}

												// is there another channel after this?

												int argintParam39 = 12;
												if (Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam39)) > 0d)
												{
													// get the info for the next loop

													int argintParam38 = 12;
													intChannelIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam38)));

													string argstrCMD5 = "CIN," + intChannelIndex;
													strChan = Module1.SendCMD(ref argstrCMD5);
												}
												else
												{
													blnLastChan = true;
												}
											}  // END CHANNEL LOOP
										} // channel loop if
									} // strgrp<>ERR if

									// is there another group to download after this one?

									int argintParam41 = 6;
									if (Conversion.Val(Module1.ParaParse(ref strGroup, ref argintParam41)) > 0d)
									{
										int argintParam40 = 6;
										intGroupIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strGroup, ref argintParam40)));
										string argstrCMD6 = "GIN," + intGroupIndex;
										strGroup = Module1.SendCMD(ref argstrCMD6);
										intGroup = intGroup + 1;
									}
									else
									{
										blnLastGroup = true;
									}
								}  // END GROUP LOOP
							}
						}
						else if (!bAbortPressed) // actions for a trunked system
						{
							// this is handled, similarly but different to conv systems
							Module1.intSitesFound = Module1.intSitesFound + 1f;
							Module1.RadioSetting[20] = (Conversions.ToDouble(Module1.RadioSetting[20]) + 1d).ToString();
							My.MyProject.Forms.lblSiteNote.blnSkipGroup = true;
							int argSysType = 3;
							My.MyProject.Forms.lblSiteNote.MakeNewTrunkSystem(ref argSysType);
							intSysNum = Module1.intCurrentSys;
							My.MyProject.Forms.lblSiteNote.blnSkipGroup = false;

							if (intSysNum == -1 | intSysNum == 0)
							{
								intSysNum = 1;
								Module1.sngErr += 1f;
								string argstrCMD7 = "EPG";
								intGroup = Conversions.ToInteger(Module1.SendCMD(ref argstrCMD7));
								Interaction.MsgBox("Sorry, but the maximum number of systems has been reached. No more can be downloaded");
								My.MyProject.Forms.Form1.msc.Close();
								return;
							}

							int argintParam42 = 1;
							strBuff = Module1.ParaParse(ref strSIN, ref argintParam42);

							// convert site type to sin type
							if (strBuff == "M81S" | strBuff == "M81P")
							{
								Module1.varSite[intSysNum, 0, 0, 3] = 2.ToString();
							}
							else if (strBuff == "M82S" | strBuff == "M82P" | strBuff == "M92" | strBuff == "MV2" | strBuff == "MU2" | strBuff == "MP25")
							{
								Module1.varSite[intSysNum, 0, 0, 3] = 3.ToString();
							}
							else if (strBuff == "EDN" | strBuff == "EDW")
							{
								Module1.varSite[intSysNum, 0, 0, 3] = 4.ToString();
							}
							else if (strBuff == "EDS")
							{
								Module1.varSite[intSysNum, 0, 0, 3] = 5.ToString();
							}
							else if (strBuff == "LTR")
							{
								Module1.varSite[intSysNum, 0, 0, 3] = 6.ToString();
							}
							else if (strBuff == "M82C")
							{
								Module1.varSite[intSysNum, 0, 0, 3] = 3.ToString();
							}
							else if (strBuff == "M81C")
							{
								Module1.varSite[intSysNum, 0, 0, 3] = 2.ToString();
							}
							else
							{
								Module1.sngErr = Module1.sngErr + 1f;
								string argstrMsg1 = "Invalid system type [" + strBuff + "]";
								Mod996.GenLog(ref argstrMsg1);
								Module1.strLog = Module1.strLog + "INVALID SYSTEM TYPE";
							}
							if (strBuff == "M82C" | strBuff == "M81C") // download custom band plan
							{
								int argintSys = (int)Math.Round(Conversion.Val(intSysNum.ToString()));
								int argintSite = 1;
								int argintIndex = (int)Math.Round(Conversion.Val(intSin.ToString()));
								DownloadMCP(ref argintSys, ref argintSite, ref argintIndex);
							}
							Module1.varSite[intSysNum, 1, 0, 9] = Module1.RevSiteTypeLookup(ref strBuff).ToString();
							int argintParam43 = 2;
							Module1.varSite[intSysNum, 0, 0, 1] = Module1.ParaParse(ref strSIN, ref argintParam43); // name
							int argintParam44 = 2;
							Module1.varSite[intSysNum, 1, 0, 1] = Module1.ParaParse(ref strSIN, ref argintParam44); // name
							Module1.varSite[intSysNum, 1, 0, 12] = "."; // startup key
							Module1.varSite[intSysNum, 0, 0, 34] = "0"; // No changes have been made to this system
							if (Bln396 == true)
							{
								int argintParam45 = 10;
								strBuff = Module1.ParaParse(ref strSIN, ref argintParam45); // apco mode
								if (strBuff == "AUTO" | strBuff == "MAN" | strBuff == "DFLT")
								{
									Module1.varSite[intSysNum, 1, 0, 26] = strBuff;
									int argintParam46 = 11;
									Module1.varSite[intSysNum, 1, 0, 27] = Module1.ParaParse(ref strSIN, ref argintParam46);
								}
							}
							else
							{
								Module1.varSite[intSysNum, 1, 0, 26] = Module1.APCOMode;
								Module1.varSite[intSysNum, 1, 0, 27] = Module1.APCOThreshold;
							}

							if (Bln246 == false)
							{
								int argintParam47 = 6;
								Module1.varSite[intSysNum, 0, 0, 6] = Module1.ParaParse(ref strSIN, ref argintParam47); // delay
							}
							else
							{
								int argintParam48 = 7;
								Module1.varSite[intSysNum, 0, 0, 6] = Module1.ParaParse(ref strSIN, ref argintParam48);
							}

							Module1.varSite[intSysNum, 0, 0, 8] = strQGL; // quick key status
							Module1.varSite[intSysNum, 0, 0, 24] = 1.ToString(); // Tape out
							DownloadQGL(ref intSin, ref intSysNum);
							// download TGID lockout list
							DownloadGLI(Module1.varSite[intSysNum, 0, 0, 23], intSin.ToString());
							// download all the trunking paramaters

							string argstrCMD8 = "TRN," + intSin;
							strTrunk = Module1.SendCMD(ref argstrCMD8);
							if (strTrunk == "ERR")
							{
								Module1.sngErr = Module1.sngErr + 1f;
								Module1.strLog = Module1.strLog + "ERROR: Unable to download trunk site settings";
								string argstrMsg2 = "Cannot download trunk settings " + Module1.varSite[intSysNum, 0, 0, 1];
								Mod996.GenLog(ref argstrMsg2);
							}
							if (strTrunk != "ERR")
							{
								Module1.varSite[intSysNum, 1, 0, 10] = Module1.CreateGroupID();
								Module1.varSite[intSysNum, 0, 0, 18] = Module1.APCOMode;
								int argintParam49 = 5;
								int argintParam50 = 5;
								Module1.varSite[intSysNum, 1, 0, 3] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam50)).ToString(); // lockout
								int argintParam51 = 4;
								int argintParam52 = 4;
								Module1.varSite[intSysNum, 1, 0, 4] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam52)).ToString(); // hold time
								int argintParam53 = 3;
								Module1.varSite[intSysNum, 1, 0, 2] = Module1.ParaParse(ref strSIN, ref argintParam53); // quickkey
								int argintParam54 = 8;
								Module1.varSite[intSysNum, 1, 0, 6] = Module1.ParaParse(ref strSIN, ref argintParam54); // modmode
								if (string.IsNullOrEmpty(Module1.varSite[intSysNum, 1, 0, 6]))
									Module1.varSite[intSysNum, 1, 0, 6] = "AUTO";
								int argintParam55 = 9;
								int argintParam56 = 9;
								Module1.varSite[intSysNum, 1, 0, 7] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam56)).ToString(); // att

								Module1.intCurrentGroup = intSite;
								int argintParam57 = 21;
								intTGIDGroupIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam57))); // save index of first TGID group
																																		 // begin extracting all the trunking information
								int argintParam58 = 1;
								int argintParam59 = 1;
								Module1.varSite[intSysNum, 0, 0, 11] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam59)).ToString(); // id search on/off
								int argintParam60 = 2;
								int argintParam61 = 2;
								Module1.varSite[intSysNum, 0, 0, 12] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam61)).ToString(); // motorola status bit
								int argintParam62 = 3;
								int argintParam63 = 3;
								Module1.varSite[intSysNum, 0, 0, 13] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam63)).ToString(); // end code
								int argintParam64 = 4;
								int argintParam65 = 4;
								Module1.varSite[intSysNum, 0, 0, 14] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam65)).ToString(); // AFS mode
								int argintParam66 = 5;
								int argintParam67 = 5;
								Module1.varSite[intSysNum, 0, 0, 15] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam67)).ToString(); // i call
								int argintParam68 = 6;
								int argintParam69 = 6;
								Module1.varSite[intSysNum, 1, 0, 8] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam69)).ToString(); // c-ch only
								Module1.varSite[intSysNum, 1, 0, 5] = 3.ToString(); // type=3 special
								if (Bln246 == false)
								{
									int argintParam70 = 7;
									Module1.varSite[intSysNum, 0, 0, 25] = Module1.ParaParse(ref strTrunk, ref argintParam70); // emerg alert type
									int argintParam71 = 8;
									Module1.varSite[intSysNum, 0, 0, 26] = Module1.ParaParse(ref strTrunk, ref argintParam71); // emerg alert level
									int argintParam72 = 9;
									int argintParam73 = 9;
									Module1.varSite[intSysNum, 0, 0, 16] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam73)).ToString(); // Fleet Map
									int argintParam74 = 10;
									string argstrMap = Module1.ParaParse(ref strTrunk, ref argintParam74);
									Module1.varSite[intSysNum, 0, 0, 17] = RevFleetMap(ref argstrMap); // Custom Fleet Map
									int argintParam75 = 20;
									int argintParam76 = 20;
									Module1.varSite[intSysNum, 0, 0, 27] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam76)).ToString();

									// motorola band plan
									if (Module1.varSite[intSysNum, 1, 0, 9] != "13")
									{
										// download band plan as long as its not a custom 800mhz site
										int argintSite1 = 1;
										short argintParamType = 0;
										short argintParamRow = 0;
										int argintParam77 = 11;
										int argintParam78 = 11;
										string argstrParam = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam78)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite1, ref argintParamType, ref argintParamRow, ref argstrParam); // base 1
										int argintSite2 = 1;
										short argintParamType1 = 2;
										short argintParamRow1 = 0;
										int argintParam79 = 12;
										int argintParam80 = 12;
										string argstrParam1 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam80)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite2, ref argintParamType1, ref argintParamRow1, ref argstrParam1); // step 1
										int argintSite3 = 1;
										short argintParamType2 = 3;
										short argintParamRow2 = 0;
										int argintParam81 = 13;
										int argintParam82 = 13;
										string argstrParam2 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam82)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite3, ref argintParamType2, ref argintParamRow2, ref argstrParam2); // offset 1
										int argintSite4 = 1;
										short argintParamType3 = 0;
										short argintParamRow3 = 1;
										int argintParam83 = 14;
										int argintParam84 = 14;
										string argstrParam3 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam84)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite4, ref argintParamType3, ref argintParamRow3, ref argstrParam3); // base 1
										int argintSite5 = 1;
										short argintParamType4 = 2;
										short argintParamRow4 = 1;
										int argintParam85 = 15;
										int argintParam86 = 15;
										string argstrParam4 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam86)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite5, ref argintParamType4, ref argintParamRow4, ref argstrParam4); // step 1
										int argintSite6 = 1;
										short argintParamType5 = 3;
										short argintParamRow5 = 1;
										int argintParam87 = 16;
										int argintParam88 = 16;
										string argstrParam5 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam88)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite6, ref argintParamType5, ref argintParamRow5, ref argstrParam5); // offset 1
										int argintSite7 = 1;
										short argintParamType6 = 0;
										short argintParamRow6 = 2;
										int argintParam89 = 17;
										int argintParam90 = 17;
										string argstrParam6 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam90)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite7, ref argintParamType6, ref argintParamRow6, ref argstrParam6); // base 1
										int argintSite8 = 1;
										short argintParamType7 = 2;
										short argintParamRow7 = 2;
										int argintParam91 = 18;
										int argintParam92 = 18;
										string argstrParam7 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam92)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite8, ref argintParamType7, ref argintParamRow7, ref argstrParam7); // step 1
										int argintSite9 = 1;
										short argintParamType8 = 3;
										short argintParamRow8 = 2;
										int argintParam93 = 19;
										int argintParam94 = 19;
										string argstrParam8 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam94)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite9, ref argintParamType8, ref argintParamRow8, ref argstrParam8); // offset 1
									}
									int argintParam95 = 20;
									int argintParam96 = 20;
									Module1.varSite[intSysNum, 0, 0, 27] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam96)).ToString(); // digital end code
								}
								else
								{
									Module1.varSite[intSysNum, 0, 0, 26] = 0.ToString(); // emerg alert level
									int argintParam97 = 7;
									int argintParam98 = 7;
									Module1.varSite[intSysNum, 0, 0, 16] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam98)).ToString(); // Fleet Map
									int argintParam99 = 8;
									string argstrMap1 = Module1.ParaParse(ref strTrunk, ref argintParam99);
									Module1.varSite[intSysNum, 0, 0, 17] = RevFleetMap(ref argstrMap1); // Custom Fleet Map

									// motorola band plan
									if (Module1.varSite[intSysNum, 1, 0, 9] != "13")
									{
										int argintSite10 = 1;
										short argintParamType9 = 0;
										short argintParamRow9 = 0;
										int argintParam100 = 9;
										int argintParam101 = 9;
										string argstrParam9 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam101)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite10, ref argintParamType9, ref argintParamRow9, ref argstrParam9); // base 1
										int argintSite11 = 1;
										short argintParamType10 = 2;
										short argintParamRow10 = 0;
										int argintParam102 = 10;
										int argintParam103 = 10;
										string argstrParam10 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam103)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite11, ref argintParamType10, ref argintParamRow10, ref argstrParam10); // step 1
										int argintSite12 = 1;
										short argintParamType11 = 3;
										short argintParamRow11 = 0;
										int argintParam104 = 11;
										int argintParam105 = 11;
										string argstrParam11 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam105)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite12, ref argintParamType11, ref argintParamRow11, ref argstrParam11); // offset 1
										int argintSite13 = 1;
										short argintParamType12 = 0;
										short argintParamRow12 = 1;
										int argintParam106 = 12;
										int argintParam107 = 12;
										string argstrParam12 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam107)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite13, ref argintParamType12, ref argintParamRow12, ref argstrParam12); // base 1
										int argintSite14 = 1;
										short argintParamType13 = 2;
										short argintParamRow13 = 1;
										int argintParam108 = 13;
										int argintParam109 = 13;
										string argstrParam13 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam109)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite14, ref argintParamType13, ref argintParamRow13, ref argstrParam13); // step 1
										int argintSite15 = 1;
										short argintParamType14 = 3;
										short argintParamRow14 = 1;
										int argintParam110 = 14;
										int argintParam111 = 14;
										string argstrParam14 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam111)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite15, ref argintParamType14, ref argintParamRow14, ref argstrParam14); // offset 1
										int argintSite16 = 1;
										short argintParamType15 = 0;
										short argintParamRow15 = 2;
										int argintParam112 = 15;
										int argintParam113 = 15;
										string argstrParam15 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam113)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite16, ref argintParamType15, ref argintParamRow15, ref argstrParam15); // base 1
										int argintSite17 = 1;
										short argintParamType16 = 2;
										short argintParamRow16 = 2;
										int argintParam114 = 16;
										int argintParam115 = 16;
										string argstrParam16 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam115)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite17, ref argintParamType16, ref argintParamRow16, ref argstrParam16); // step 1
										int argintSite18 = 1;
										short argintParamType17 = 3;
										short argintParamRow17 = 2;
										int argintParam116 = 17;
										int argintParam117 = 17;
										string argstrParam17 = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam117)).ToString();
										Mod996.SaveBPParam(ref intSysNum, ref argintSite18, ref argintParamType17, ref argintParamRow17, ref argstrParam17); // offset 1
									}
									Module1.varSite[intSysNum, 0, 0, 27] = "0";
								} // digital end code off
								  // ****************APCO band plan

								if (Conversion.Val(Module1.varSite[intSysNum, 1, 0, 3]) == 6d) // this is a P25 site, download apco band plan
								{
									CommonABP(intSysNum, 1, intSin);
								}

								Module1.varSite[intSysNum, 0, 0, 10] = (Conversion.Val(Module1.varSite[intSysNum, 0, 0, 10]) + 1d).ToString();
								if (Bln246 == false)
								{

									int argintParam119 = 14;
									if (Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam119)) > 0d) // is there a group of trunk frequencies?
									{
										int argintParam118 = 14;
										string argstrCMD9 = "GIN," + Module1.ParaParse(ref strSIN, ref argintParam118);
										strSIF = Module1.SendCMD(ref argstrCMD9);
									}
								}
								else
								{
									int argintParam121 = 13;
									if (Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam121)) > 0d) // is there a group of trunk frequencies?
									{
										int argintParam120 = 13;
										string argstrCMD10 = "GIN," + Module1.ParaParse(ref strSIN, ref argintParam120);
										strSIF = Module1.SendCMD(ref argstrCMD10);
									}
								}

								int argintParam122 = 8;
								intTrunkIndex = (float)Conversion.Val(Module1.ParaParse(ref strSIF, ref argintParam122)); // this gets the first memory location for the trunk frequencies
								if (intTrunkIndex == 0f)
								{
									Module1.sngErr = Module1.sngErr + 1f;
									string argstrMsg3 = "Invalid trunk index";
									Mod996.GenLog(ref argstrMsg3);
									Module1.strLog = Module1.strLog + "ERROR: Invalid trunk index";
								}
								if (intTrunkIndex > 0f & !bAbortPressed)
								{
									// *************************START TRUNKING FREQUENCY LOOP
									blnLastChan = false;
									intChan = 1f;

									string argstrCMD11 = "TFQ," + intTrunkIndex;
									ResponseCode = Module1.SendCMD(ref argstrCMD11); // get the first TFQ
									while (!(blnLastChan == true | blnNoMoreMem == true | bAbortPressed))
									{
										// advance to next
										Module1.strCurOp = "Downloading trunk frequencies - " + intChan + " channels found so far.";
										Module1.intChannelsFound = Module1.intChannelsFound + 1f;
										if (Bln246 == false)
										{

											int argintParam123 = 5;
											intTrunkIndex = (float)Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam123));
										}
										else
										{

											int argintParam124 = 4;
											intTrunkIndex = (float)Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam124));
										}

										intCurrTrn = Module1.InsertTrunkFreq(ref Module1.varSite[intSysNum, 1, 0, 10]);
										if (intCurrTrn == -1)
										{
											Interaction.MsgBox("Reached maximum amount of trunk frequencies that can be stored. Remaining will be ignored.");
											blnLastChan = true;
											Module1.sngErr = Module1.sngErr + 1f;
											blnNoMoreMem = true;
										}
										else if (intCurrTrn >= 0)
										{
											int argintParam125 = 1;
											int argintParam126 = 1;
											Module1.strTrunkFreq[intCurrTrn, 0] = (Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam126)) / 10000d).ToString(); // freq
											int argintParam127 = 2;
											int argintParam128 = 2;
											Module1.strTrunkFreq[intCurrTrn, 1] = Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam128)).ToString(); // lcn
											if (Bln246 == false) // 246 does not support locking out trunk frequencies
											{

												int argintParam129 = 3;
												int argintParam130 = 3;
												Module1.strTrunkFreq[intCurrTrn, 3] = Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam130)).ToString(); // lockout
											}
											else
											{
												Module1.strTrunkFreq[intCurrTrn, 3] = "0";
											}
										}
										if (intTrunkIndex > 0f) // is there another frequency to follow this one?
										{
											// grab it and get ready for the next loop
											intChan = intChan + 1f;
											if (Bln246 == false)
											{
												int argintParam131 = 5;
												string argstrCMD12 = "TFQ," + Module1.ParaParse(ref ResponseCode, ref argintParam131);
												ResponseCode = Module1.SendCMD(ref argstrCMD12);
											}
											else
											{
												int argintParam132 = 4;
												string argstrCMD13 = "TFQ," + Module1.ParaParse(ref ResponseCode, ref argintParam132);
												ResponseCode = Module1.SendCMD(ref argstrCMD13);
											}
										}
										else
										{
											blnLastChan = true;
										}
									}  // trunk frequencies loop
								} // are there any trunking frequencies?
								  // START TGID LOOP**********************

								intGroup = 2;
								if (Bln246 == false)
								{
									string localSendCMD() { string argstrCMD = "TRN," + intSin; var ret = Module1.SendCMD(ref argstrCMD); return ret; }

									string localParaParse() { string argstrCMD1 = localSendCMD(); int argintParam = 21; var ret = Module1.ParaParse(ref argstrCMD1, ref argintParam); return ret; }

									intTGIDGroupIndex = (int)Math.Round(Conversion.Val(localParaParse()));
								}
								else
								{
									string localSendCMD1() { string argstrCMD2 = "TRN," + intSin; var ret = Module1.SendCMD(ref argstrCMD2); return ret; }

									string localParaParse1() { string argstrCMD3 = localSendCMD1(); int argintParam1 = 18; var ret = Module1.ParaParse(ref argstrCMD3, ref argintParam1); return ret; }

									intTGIDGroupIndex = (int)Math.Round(Conversion.Val(localParaParse1()));
								}
								if (intTGIDGroupIndex > 0) // are there any TGID groups to download?
								{
									while (!(intTGIDGroupIndex < 1 | bAbortPressed))
									{
										Module1.intGroupsFound = Module1.intGroupsFound + 1f;

										string argstrCMD14 = "GIN," + intTGIDGroupIndex;
										ResponseCode = Module1.SendCMD(ref argstrCMD14); // get the basic group info
																						 // save basic group info
										int argintParam133 = 2;
										Module1.varSite[intSysNum, intGroup, 0, 1] = Module1.ParaParse(ref ResponseCode, ref argintParam133); // group name
										int argintParam134 = 3;
										Module1.varSite[intSysNum, intGroup, 0, 2] = Module1.ParaParse(ref ResponseCode, ref argintParam134); // quick key name
										int argintParam135 = 4;
										Module1.varSite[intSysNum, intGroup, 0, 3] = Module1.ParaParse(ref ResponseCode, ref argintParam135); // l/o status name
										Module1.varSite[intSysNum, intGroup, 0, 5] = 2.ToString(); // group type trunk
										Module1.varSite[intSysNum, intGroup, 0, 10] = Module1.CreateGroupID();
										if (intGroup == Module1.MaxGroups)
											intTGIDGroupIndex = -1;

										Module1.strCurOp = "Downloading " + Strings.Trim(Module1.varSite[intSysNum, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSysNum, intGroup, 0, 1]);
										int argintParam136 = 8;
										intChannelIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam136))); // get channel index
										if (intChannelIndex > 0) // are there any channel present? if so start another loop
										{
											while (!(intChannelIndex < 1 | bAbortPressed))
											{
												intChan = Module1.InsertChan(ref Module1.varSite[intSysNum, intGroup, 0, 10], false);
												string argstrCMD15 = "TIN," + intChannelIndex;
												CResponseCode = Module1.SendCMD(ref argstrCMD15);
												if (intChan == -1)
												{
													Module1.sngErr = Module1.sngErr + 1f;
													intChannelIndex = -1;
													Interaction.MsgBox("The number of channels in this group has exceeded memory capacity. Remaining channels ignored.");
												}
												else
												{
													// save basic channel info
													int argintParam137 = 1;
													Module1.ChanInfo[(int)Math.Round(intChan), 1] = Module1.ParaParse(ref CResponseCode, ref argintParam137); // name
													int argChopMode1 = 0;
													Module1.ChanInfo[(int)Math.Round(intChan), 1] = Module1.MakeItKosherSilent(ref Module1.ChanInfo[(int)Math.Round(intChan), 1], ref argChopMode1);
													int argintParam138 = 2;
													Module1.ChanInfo[(int)Math.Round(intChan), 2] = Module1.ParaParse(ref CResponseCode, ref argintParam138); // TGID
													int argintParam139 = 3;
													int argintParam140 = 3;
													Module1.ChanInfo[(int)Math.Round(intChan), 3] = Conversion.Val(Module1.ParaParse(ref CResponseCode, ref argintParam140)).ToString(); // lockout status
													Module1.ChanInfo[(int)Math.Round(intChan), 6] = 0.ToString(); // audio type = all
													if (Bln246 == false)
													{
														int argintParam141 = 5;
														int argintParam142 = 5;
														Module1.ChanInfo[(int)Math.Round(intChan), 4] = Conversion.Val(Module1.ParaParse(ref CResponseCode, ref argintParam142)).ToString(); // alert type
														int argintParam143 = 6;
														int argintParam144 = 6;
														Module1.ChanInfo[(int)Math.Round(intChan), 5] = Conversion.Val(Module1.ParaParse(ref CResponseCode, ref argintParam144)).ToString(); // alert level
														int argintParam145 = 4;
														int argintParam146 = 4;
														Module1.ChanInfo[(int)Math.Round(intChan), 7] = Conversion.Val(Module1.ParaParse(ref CResponseCode, ref argintParam146)).ToString(); // PRIORITY
													}
													else
													{

														int argintParam147 = 4;
														Module1.ChanInfo[(int)Math.Round(intChan), 4] = Module1.ParaParse(ref CResponseCode, ref argintParam147); // alert type
														Module1.ChanInfo[(int)Math.Round(intChan), 5] = 0.ToString(); // alert level
														Module1.ChanInfo[(int)Math.Round(intChan), 7] = 0.ToString();
													} // PRIORITY
													Module1.intChannelsFound = Module1.intChannelsFound + 1f;
													if (Bln246 == false)
													{
														int argintParam148 = 8;
														intChannelIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref CResponseCode, ref argintParam148)));
													}
													else
													{
														int argintParam149 = 6;
														intChannelIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref CResponseCode, ref argintParam149)));
													}
												} // is there any memory left?
											}  // end channel loop
										}

										intGroup = intGroup + 1;
										Module1.varSite[intSysNum, 0, 0, 10] = (Conversion.Val(Module1.varSite[intSysNum, 0, 0, 10]) + 1d).ToString();
										// grab the next group, if there is one

										int argintParam150 = 6;
										intTGIDGroupIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam150)));
									}  // end group loop
								} // end main tgid group if
							}
						}
					}
				}
				if (bAbortPressed)
				{
					intSystem = intSiteLimit;
				}
			}
			// need to do something about QSL list for the 246, possibly?
			if ((int)chkDownloadCustomSettings.CheckState == 1 & !bAbortPressed) // download custom radio settings to memory
			{
				Module1.strCurOp = "Downloading scanner settings...";
				string argstrCMD16 = "BLT";
				strSIN = Module1.SendCMD(ref argstrCMD16);
				int argintParam152 = 1;
				Module1.RadioSetting[85] = Module1.ParaParse(ref strSIN, ref argintParam152);
				string argstrCMD17 = "PRI";
				Module1.RadioSetting[3] = Module1.SendCMD(ref argstrCMD17);
				string argstrCMD18 = "KBP";
				Response = Module1.SendCMD(ref argstrCMD18);
				int argintParam153 = 1;
				Module1.RadioSetting[4] = Module1.ParaParse(ref Response, ref argintParam153);
				Module1.RadioSetting[104] = "0";
				Module1.RadioSetting[105] = "0";
				string argstrCMD19 = "BSV";
				string argstrCMD20 = "BSV";
				Module1.RadioSetting[86] = Conversion.Val(Module1.SendCMD(ref argstrCMD20)).ToString(); // battery save
				Module1.RadioSetting[107] = "5"; // charge time default
												 // lcd setting
				if (Bln246 | bln230)
				{
					Module1.RadioSetting[29] = 6.ToString();
				}
				else
				{
					string argstrCMD21 = "CNT";
					Response = Module1.SendCMD(ref argstrCMD21);
					if (Conversion.Val(Response) > 0d & Conversion.Val(Response) < 16d)
					{
						Module1.RadioSetting[29] = Response;
					}
					else
					{
						Module1.RadioSetting[29] = 6.ToString();
					}
				}


				string argstrCMD22 = "OMS";
				strSIN = Module1.SendCMD(ref argstrCMD22);
				CommonWX();
				if (Bln246 == false)
				{
					ToneDL396();
				}
				int argintParam154 = 1;
				Module1.RadioSetting[5] = Module1.ParaParse(ref strSIN, ref argintParam154);
				int argintParam155 = 2;
				Module1.RadioSetting[6] = Module1.ParaParse(ref strSIN, ref argintParam155);
				if (Bln246 == false)
				{
					int argintParam156 = 3;
					Module1.RadioSetting[22] = Module1.ParaParse(ref strSIN, ref argintParam156);
					int argintParam157 = 4;
					Module1.RadioSetting[23] = Module1.ParaParse(ref strSIN, ref argintParam157);
				}
				else
				{
					Module1.RadioSetting[22] = "";
					Module1.RadioSetting[23] = "";
				}

				string argstrCMD23 = "CLC";
				strSIN = Module1.SendCMD(ref argstrCMD23); // close call setting

				int argintParam158 = 1;
				Module1.RadioSetting[7] = Module1.ParaParse(ref strSIN, ref argintParam158); // close call mode

				int argintParam159 = 2;
				Module1.RadioSetting[8] = Module1.ParaParse(ref strSIN, ref argintParam159); // cc override

				int argintParam160 = 3;
				Module1.RadioSetting[27] = Module1.ParaParse(ref strSIN, ref argintParam160); // cc alert mode
				Module1.RadioSetting[9] = "."; // CC Hits with scan quick key
				if (Bln246 == false)
				{
					int argintParam161 = 4;
					Module1.RadioSetting[13] = Module1.ParaParse(ref strSIN, ref argintParam161); // cc alert beep type
					int argintParam162 = 5;
					Module1.RadioSetting[15] = Module1.ParaParse(ref strSIN, ref argintParam162); // alert level
					int argintParam163 = 6;
					Module1.RadioSetting[11] = Module1.ParaParse(ref strSIN, ref argintParam163); // cc pause
					int argintParam164 = 7;
					Module1.RadioSetting[14] = Module1.ParaParse(ref strSIN, ref argintParam164); // cc bands
				}
				else
				{
					int argintParam165 = 4;
					strBuff = Module1.ParaParse(ref strSIN, ref argintParam165); // cc bands
					Module1.RadioSetting[14] = Strings.Mid(strBuff, 1, 1) + Strings.Mid(strBuff, 1, 1) + Strings.Mid(strBuff, 2, 1) + Strings.Mid(strBuff, 3, 1) + Strings.Mid(strBuff, 3, 1) + Strings.Mid(strBuff, 4, 1) + Strings.Mid(strBuff, 5, 1);
					Module1.RadioSetting[13] = "0"; // cc alert beep type
					Module1.RadioSetting[15] = "0"; // alert level
					Module1.RadioSetting[11] = "3";
				} // cc pause
				string argstrCMD24 = "SCO";
				strSIN = Module1.SendCMD(ref argstrCMD24);
				int argintParam166 = 1;
				string argintStep1 = Module1.ParaParse(ref strSIN, ref argintParam166);
				Module1.RadioSetting[17] = Module1.RevStepLookup(ref argintStep1); // search step
				int argintParam167 = 2;
				Module1.RadioSetting[18] = Module1.ParaParse(ref strSIN, ref argintParam167); // mod type
				int argintParam168 = 3;
				Module1.RadioSetting[33] = Module1.ParaParse(ref strSIN, ref argintParam168); // atten
				int argintParam169 = 4;
				Module1.RadioSetting[21] = Module1.ParaParse(ref strSIN, ref argintParam169); // delay
				int argintParam170 = 5;
				Module1.RadioSetting[40] = Module1.ParaParse(ref strSIN, ref argintParam170); // data skip
				int argintParam171 = 6;
				Module1.RadioSetting[24] = Module1.ParaParse(ref strSIN, ref argintParam171); // code search
				int argintParam172 = 7;
				Module1.RadioSetting[43] = Module1.ParaParse(ref strSIN, ref argintParam172); // pager screen
				int argintParam173 = 8;
				Module1.RadioSetting[41] = Module1.ParaParse(ref strSIN, ref argintParam173); // repeater find
				Module1.RadioSetting[16] = Module1.APCOMode; // apco stuff

				if (Bln246 == false)
				{

					int argintParam174 = 11;
					Module1.RadioSetting[32] = Module1.ParaParse(ref strSIN, ref argintParam174); // max auto store
				}
				else
				{

					int argintParam175 = 9;
					Module1.RadioSetting[32] = Module1.ParaParse(ref strSIN, ref argintParam175);
				} // max auto store
				lstSystems.Enabled = true;

				// AGC control
				if (Bln246 == false)
				{
					string argstrCMD25 = "AGV";
					Response = Module1.SendCMD(ref argstrCMD25);
					int argintParam176 = 1;
					int argintParam177 = 1;
					Module1.RadioSetting[25] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam177)).ToString(); // analog agc
					int argintParam178 = 2;
					int argintParam179 = 2;
					Module1.RadioSetting[26] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam179)).ToString(); // digital agc
				}
				else
				{
					Module1.RadioSetting[25] = "0"; // analog agc
					Module1.RadioSetting[26] = "0";
				} // digital agc
				if (blnBR330T == false & Bln246 == false & bln230 == false)
				{
					// try to get advanced agc and p25 settings
					string argstrCMD26 = "AGS";
					CommonAGC(ref argstrCMD26);

				}
				// broadcast screen settings
				x = 0;
				for (cnt = 0; cnt <= 19; cnt += 2)
				{
					x = x + 1;
					if (x == 10)
						x = 0;
					if (Bln246 == false & bln230 == false)
					{
						strCMD[0] = "BBS," + x;
						Response = Module1.SendCMD(ref strCMD[0]);
						int argintParam180 = 1;
						int argintParam181 = 1;
						Module1.RadioSetting[51 + cnt] = (Conversion.Val(Module1.ParaParse(ref Response, ref argintParam181)) / 10000d).ToString();
						int argintParam182 = 2;
						int argintParam183 = 2;
						Module1.RadioSetting[52 + cnt] = (Conversion.Val(Module1.ParaParse(ref Response, ref argintParam183)) / 10000d).ToString();
					}
					else
					{
						Module1.RadioSetting[51 + cnt] = 0.ToString();
						Module1.RadioSetting[52 + cnt] = 0.ToString();
					}
				}


				// GLOBAL FREQ LOCKOUT
				blnDone = false;

				Array.Clear(Module1.strSearchLockout, 0, Module1.strSearchLockout.Length);
				intChan = 0f;
				while (!(blnDone == true | bAbortPressed))
				{


					string argstrCMD27 = "GLF";
					strSIN = Module1.SendCMD(ref argstrCMD27);
					switch (strSIN ?? "")
					{
						case "-1":
							blnDone = true;
							break;
						case "ERR":
							blnDone = true;
							Module1.sngErr = Module1.sngErr + 1f;
							Module1.strLog = Module1.strLog + "ERROR: INVALID GLF RESPONSE";
							break;
						case "FAI":
							blnDone = true;
							Module1.sngErr = Module1.sngErr + 1f;
							Module1.strLog = Module1.strLog + "ERROR, GENERAL COMMUNICATIONS";
							break;
						default:
							intChan = intChan + 1f;
							if (intChan <= Module1.MaxSearchLockout)
							{

								Module1.strSearchLockout[(int)Math.Round(intChan)] = (Conversion.Val(strSIN) / 10000d).ToString();
							}
							else
							{
								blnDone = true;
							}

							break;
					}
				}
				// service search setting
				for (intChan = 1f; intChan <= 12f; intChan++)
				{
					Module1.strSS[(int)Math.Round(intChan), 5] = "."; // qk
					Module1.strSS[(int)Math.Round(intChan), 6] = "."; // startup key
					Module1.strSS[(int)Math.Round(intChan), 7] = 1.ToString(); // record out
					string argstrCMD28 = "SSP," + intChan;
					Response = Module1.SendCMD(ref argstrCMD28);
					Module1.strSSXT[(int)Math.Round(intChan), 1] = "1";
					Module1.strSSXT[(int)Math.Round(intChan), 2] = "1";
					Module1.strSSXT[(int)Math.Round(intChan), 3] = "0"; // p25 wait time
					Module1.strSSXT[(int)Math.Round(intChan), 4] = "NONE"; // num tag
					if (Bln246 == false)
					{
						if (Response != "ERR")
						{
							int argintParam184 = 2;
							Module1.strSS[(int)Math.Round(intChan), 2] = Module1.ParaParse(ref Response, ref argintParam184);
							int argintParam185 = 3;
							Module1.strSS[(int)Math.Round(intChan), 3] = Module1.ParaParse(ref Response, ref argintParam185);
							int argintParam186 = 4;
							Module1.strSS[(int)Math.Round(intChan), 4] = Module1.ParaParse(ref Response, ref argintParam186);
							int argintParam187 = 5;
							Module1.strSS[(int)Math.Round(intChan), 8] = Module1.ParaParse(ref Response, ref argintParam187);
						}
						else
						{
							Module1.sngErr += 1f;
							string argstrMsg4 = "Invalid service search request";
							Mod996.GenLog(ref argstrMsg4);
						}
					}
					else
					{
						Module1.strSS[(int)Math.Round(intChan), 2] = "2"; // delay
						Module1.strSS[(int)Math.Round(intChan), 3] = "0"; // att
						Module1.strSS[(int)Math.Round(intChan), 4] = "2"; // hold time
						Module1.strSS[(int)Math.Round(intChan), 8] = "1";
					} // l/o
				}
			}

			// custom search ranges
			if ((int)chkDownloadCustomSearch.CheckState == 1 & !bAbortPressed)
			{

				string argstrCMD29 = "CSG";
				strCustSearchEnable = Module1.SendCMD(ref argstrCMD29);
				for (x = 0; x <= 9; x++)
				{
					intChan = x;
					string argstrCMD30 = "CSP," + x;
					strChan = Module1.SendCMD(ref argstrCMD30);
					if (x == 0)
						intChan = 10f;
					int argintParam188 = 1;
					Module1.CustSearch[(int)Math.Round(intChan), 0] = Module1.ParaParse(ref strChan, ref argintParam188); // name
					int argintParam189 = 2;
					int argintParam190 = 2;
					Module1.CustSearch[(int)Math.Round(intChan), 1] = (Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam190)) / 10000d).ToString(); // low limit
					int argintParam191 = 3;
					int argintParam192 = 3;
					Module1.CustSearch[(int)Math.Round(intChan), 2] = (Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam192)) / 10000d).ToString(); // high limit
					int argintParam193 = 4;
					string argintStep2 = Module1.ParaParse(ref strChan, ref argintParam193);
					Module1.CustSearch[(int)Math.Round(intChan), 3] = Module1.IndexSearchStep(ref argintStep2).ToString(); // search step
					int argintParam194 = 5;
					Module1.CustSearch[(int)Math.Round(intChan), 4] = Module1.ParaParse(ref strChan, ref argintParam194); // modulation
					int argintParam195 = 6;
					Module1.CustSearch[(int)Math.Round(intChan), 5] = Module1.ParaParse(ref strChan, ref argintParam195); // attenuation
					int argintParam196 = 7;
					Module1.CustSearch[(int)Math.Round(intChan), 6] = Module1.ParaParse(ref strChan, ref argintParam196); // delay time
					int argintParam197 = 8;
					Module1.CustSearch[(int)Math.Round(intChan), 7] = Module1.ParaParse(ref strChan, ref argintParam197); // data skip
					Module1.CustSearch[(int)Math.Round(intChan), 11] = "NONE";        // xt num tag
					Module1.CustSearch[(int)Math.Round(intChan), 16] = "110000";      // xt other settings
					if (Bln246 == false)
					{
						string argintBit = Conversion.Val(Strings.Mid(strCustSearchEnable, x + 1, 1)).ToString();
						Module1.CustSearch[x + 1, 8] = BinaryFlip(ref argintBit).ToString(); // enabled/disabled
						int argintParam198 = 9;
						Module1.CustSearch[(int)Math.Round(intChan), 9] = Module1.ParaParse(ref strChan, ref argintParam198); // hold time
						int argintParam199 = 10;
						Module1.CustSearch[(int)Math.Round(intChan), 15] = Module1.ParaParse(ref strChan, ref argintParam199); // l/o
						int argintParam200 = 11;
						Module1.CustSearch[(int)Math.Round(intChan), 10] = Module1.ParaParse(ref strChan, ref argintParam200); // c-ch only
					}
					else
					{
						Module1.CustSearch[x + 1, 8] = "1"; // enabled/disabled
						Module1.CustSearch[(int)Math.Round(intChan), 9] = "2"; // hold time
						Module1.CustSearch[(int)Math.Round(intChan), 15] = "1"; // l/o
						Module1.CustSearch[(int)Math.Round(intChan), 10] = "0";
					} // c-ch only

				}
			}
			Enabled = true;
			if (bAbortPressed)
			{
				Module1.strCurOp = "Download aborted";
			}
			else
			{
				Module1.strCurOp = "Finished downloading systems. Click 'Close' to continue.";
			}


			bAbortPressed = false;
			cmdAbortDownload.Enabled = false;
			string argstrCMD31 = "EPG";
			ResponseCode = Module1.SendCMD(ref argstrCMD31);
			SetFinishGraphic();
			CheckResume();
			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
				My.MyProject.Forms.Form1.msc.Close();
			My.MyProject.Forms.lblSiteNote.SetFormCaption();
			if (Visible == true)
			{
				cmdClose.Focus();
			}
			else
			{
				{
					var withBlock = My.MyProject.Forms.lblSiteNote;
					withBlock.DrawSystemTree();
					if (Module1.sngErr == 0f)
					{
						string argintMessage = "Download complete with no errors";
						withBlock.DispStat(ref argintMessage);
					}
					else
					{
						string argintMessage1 = "Errors during download";
						withBlock.DispStat(ref argintMessage1);
						Visible = true;
					}
				}
			}
			return;
		criticerror:
			;

			Enabled = true;
			int argintCode = Information.Err().Number;
			Module1.ErrorHandler(ref argintCode, ref Module1.strLog);
			Information.Err().Number = argintCode;
		}

		public void Common_CheckQueue()
		{
			// this checks to make sure the user queued systems first
			// so they dont download a lot of nothing
			string Response;
			if (blnQueue != true & blnNagged != true) // yes=6
			{
				blnNagged = true;
				Response = ((int)Interaction.MsgBox("You haven't clicked on Queue Systems to view available systems. This will result in no systems being downloaded. Would you like to Queue Systems now?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Question), "No systems selected for download")).ToString();
				switch (Response ?? "")
				{
					case var @case when @case == (6.ToString() ?? ""): // yes
						{
							cmdQueueSystems_Click(cmdQueueSystems, new EventArgs());
							if (My.MyProject.Forms.Form1.msc.IsOpen == false)
								My.MyProject.Forms.Form1.msc.Open();

							string argstrCMD = "PRG";
							Response = Module1.SendCMD(ref argstrCMD);
							break;
						}
				}
			}
		}
		public string RevFleetMap(ref string strMap)
		{
			string RevFleetMapRet = default;
			// This function takes the custom fleet map from scanner (strmap)
			// and returns a format that is used to save it onto disk
			int x;
			string strFM;
			string strMode;
			strFM = "";
			for (x = 1; x <= 8; x++)
			{


				strMode = Strings.Mid(strMap, x, 1);
				switch (Strings.UCase(strMode) ?? "")
				{
					case "A":

						strFM = strFM + "!10";
						break;
					case "B":

						strFM = strFM + "!11";
						break;
					case "C":

						strFM = strFM + "!12";
						break;
					case "D":

						strFM = strFM + "!13";
						break;
					case "E":

						strFM = strFM + "!14";
						break;
					default:

						strFM = strFM + "!" + Strings.Format(strMode, "00");
						break;
				}
			}


			RevFleetMapRet = strFM;
			return RevFleetMapRet;
		}
		public string MakeFleetMap(ref string strMap)
		{
			string MakeFleetMapRet = default;
			string strFleet;
			string strSizeCode, strMap1;
			int intPos;
			strMap1 = "";
			for (intPos = 0; intPos <= 6; intPos++)
			{


				strFleet = strMap;
				if (Strings.Len(strFleet) == 21)
				{

					strSizeCode = Strings.Mid(strFleet, 3 * intPos + 2, 2);

					if (Conversion.Val(strSizeCode) <= 9d)
					{
						strMap1 = strMap1 + strSizeCode;
					}
					else
					{
						strMap1 = strMap1 + Strings.Chr((int)Math.Round(55d + Conversions.ToDouble(strSizeCode)));
					}

				}
			}
			if (Strings.Len(strMap1) != 7)
			{
				strMap1 = "0000000";
			}

			MakeFleetMapRet = strMap1;
			return MakeFleetMapRet;
		}
		public void WriteStats()
		{
			// displays a total count for all sites,channels,groups found
			lblSystemsFound.Text = Module1.intSitesFound.ToString();
			lblGroupsFound.Text = Module1.intGroupsFound.ToString();
			lblChannelsFound.Text = Module1.intChannelsFound.ToString();
			lblErr.Text = Module1.sngErr.ToString();
		}




		private void chkClearMemory_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (Visible == false)
				return;
			SavePrefs();
		}


		private void chkDownloadCustomSearch_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (Visible == false)
				return;
			SavePrefs();
		}


		private void chkDownloadCustomSettings_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (Visible == false)
				return;
			SavePrefs();
		}


		private void chkLinux_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (Visible == false)
				return;
			SavePrefs();
		}

		private void cmdAbort_Click()
		{
			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
				My.MyProject.Forms.Form1.msc.Close();
			Interaction.MsgBox("Aborted operation");
			Enabled = true;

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
		public void CommonToneOut(ref bool blnXT, ref bool bln346)
		{
			try
			{
				// download ToneOut settings
				var strBuff0 = new string[46];
				var strBuff1 = new string[46];
				var strbuff2 = new string[46];
				var strbuff3 = new string[46];
				var strBuff4 = new string[46];
				var strBuff5 = new string[21];
				var strBuff6 = new string[46];
				string strName;
				int lngTone1, intAlertTone, intAlertLevel, lngTone2;
				int lngFreq, intRecord, cnt;
				string strDelay, Response, strMDL;
				int cnt1, intToneIndex;
				string strCMD;
				var strBuff7 = new string[10];
				var strBuff8 = new string[10];
				var strBuff9 = new string[10];
				var ATT = new string[10];
				var ModMode = new string[10];
				if (bln346)
				{
					strMDL = "BC346XT";
				}
				else
				{
					strMDL = null;
				}

				for (cnt = 0; cnt <= 9; cnt++)
				{
					intToneIndex = cnt + 1;
					if (intToneIndex == 10)
						intToneIndex = 0;

					string argstrCMD = "TON," + intToneIndex;
					Response = Module1.SendCMD(ref argstrCMD);
					// name
					int argintParam = 2;
					strBuff0[cnt] = Module1.ParaParse(ref Response, ref argintParam);
					// frequency
					int argintParam1 = 3;
					string arginputfreq = (Conversion.Val(Module1.ParaParse(ref Response, ref argintParam1)) / 10000d).ToString();
					strBuff1[cnt] = Module1.MakeItKosherFreqSilent(ref arginputfreq);
					// delay time
					int argintParam2 = 6;
					strbuff2[cnt] = Module1.ParaParse(ref Response, ref argintParam2);
					// alert tone type
					int argintParam3 = 7;
					strbuff3[cnt] = Module1.ParaParse(ref Response, ref argintParam3);
					// alert tone level
					int argintParam4 = 8;
					strBuff4[cnt] = Module1.ParaParse(ref Response, ref argintParam4);
					// tone a hrmmm
					int argintParam5 = 9;
					strBuff5[cnt * 2] = (Conversion.Val(Module1.ParaParse(ref Response, ref argintParam5)) / 10d).ToString();
					// tone b
					int argintParam6 = 11;
					strBuff5[cnt * 2 + 1] = (Conversion.Val(Module1.ParaParse(ref Response, ref argintParam6)) / 10d).ToString();
					// attenuation
					int argintParam7 = 5;
					string argstrValue = Module1.ParaParse(ref Response, ref argintParam7);
					ATT[cnt] = Module1.MakeBinary(ref argstrValue).ToString();
					// modulation
					int argintParam8 = 4;
					ModMode[cnt] = Module1.ParaParse(ref Response, ref argintParam8);
					if (blnXT == false)
					{
						// record
						int argintParam9 = 14;
						strBuff6[cnt] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam9)).ToString();
						strBuff7[cnt] = 0.ToString(); // alert pattern
						strBuff8[cnt] = "OFF"; // colour
						strBuff9[cnt] = 1.ToString(); // AGC on /off
					}
					else if (bln346)
					{
						int argintParam15 = 16;
						int argintParam16 = 16;
						strBuff7[cnt] = ChgAlertCode(Conversion.Val(Module1.ParaParse(ref Response, ref argintParam16)).ToString(), strMDL); // alert pattern
						int argintParam17 = 16;
						if (Module1.ParaParse(ref Response, ref argintParam17) != "0")
						{
							strBuff8[cnt] = "RED"; // colour
						}
						else
						{
							strBuff8[cnt] = "OFF";
						} // colour
						strBuff9[cnt] = 0.ToString(); // AGC on /off
					}
					else
					{
						int argintParam10 = 16;
						int argintParam11 = 16;
						strBuff7[cnt] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam11)).ToString(); // alert pattern
						int argintParam12 = 15;
						strBuff8[cnt] = Module1.ParaParse(ref Response, ref argintParam12); // 'colour
						int argintParam13 = 17;
						int argintParam14 = 17;
						strBuff9[cnt] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam14)).ToString();
					} // 'AGC on /off
				}

				// save the new settings to memory
				Module1.RadioSetting[74] = Strings.Join(strBuff0, "\t"); // name
				Module1.RadioSetting[75] = Strings.Join(strBuff1, "\t"); // freq
				Module1.RadioSetting[76] = Strings.Join(strBuff5, "\t"); // tones
				Module1.RadioSetting[77] = Strings.Join(strbuff3, "\t"); // alert tone
				Module1.RadioSetting[78] = Strings.Join(strBuff4, "\t"); // alert tone level
				Module1.RadioSetting[79] = Strings.Join(strbuff2, "\t"); // delay time
				Module1.RadioSetting[80] = Strings.Join(strBuff6, "\t"); // delay on/off
				Module1.RadioSetting[91] = Strings.Join(strBuff7, ","); // pattern
				Module1.RadioSetting[90] = Strings.Join(strBuff8, ","); // colour
				Module1.RadioSetting[92] = Strings.Join(strBuff9, ","); // agc on/off
				Module1.RadioSetting[81] = Strings.Join(ModMode, ","); // modulation
				Module1.RadioSetting[82] = Strings.Join(ATT, ","); // attenuation
				return;
			}
			catch
			{

				Interaction.MsgBox("Critical error processing fire tone outs. Fire tone outs will not be imported.");
				return;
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

		public void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			string argstrMsg = "CLEARALL";
			Mod996.GenLog(ref argstrMsg);
			{
				var withBlock = My.MyProject.Forms.lblSiteNote;
				withBlock.Visible = true;
				withBlock.Enabled = true;
				withBlock.Activate();
				withBlock.DrawSystemTree();
				withBlock.UpdateViewMode();
			}
		}

		private void cmdComSetup_Click()
		{
			Enabled = false;
			My.MyProject.Forms.frmCOMPort.Visible = true;
			My.MyProject.Forms.frmCOMPort.Activate();

		}

		private void cmdCopyDownload_Click()
		{
			if (string.IsNullOrEmpty(Module1.strLog))
			{
				Interaction.MsgBox("Nothing to copy to clipboard");
				return;
			}
			My.MyProject.Computer.Clipboard.Clear();
			My.MyProject.Computer.Clipboard.SetText(Module1.strLog);
			Interaction.MsgBox(Strings.Len(Module1.strLog) + " bytes copied to clipboard.");
		}

		private void cmdFlash_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 78843


							Input:
							On Error GoTo criticerror

							 */
			var strCMD = new string[6];
			string strChanName, strName, Response;
			string strQK, strModMode;
			int intIndex, intGroup, intGroupIndex;
			int intToneLock, intSystem, intChannelIndex;
			float intChan;
			float intTrunkIndex;

			string ResponseCode;
			bool blnDone;
			int cnt, intSys;
			bool blnBC15;
			string strBuff;
			string strCustFleetMap;
			string strSysType;
			int x, intSeqIndex, intList;
			string strGroup;
			int intSin;
			string strSIN, C, CResponseCode;
			bool blnLastGroup;
			var intChannel = default(float);
			bool blnLastChan;
			string strChan, strTrunk;
			int intTGIDGroupIndex, intSiteLimit;
			string strCustSearchEnable, strSIF;
			bool blnLastSite;
			int intSiteIndex, intSite;
			string strMBP, sBuff;
			int intCurrTrn;
			bool blnNoMoreMem = default, blnAnalog, bln346 = default;
			bool Bln996 = default, Bln396XT = default, blnXT = default, Bln325P2 = default, blnNoMemDlg = default, blnYeah;
			bool Bln996XT = false;
			bool bln15XT = false;
			string strMDL;
			string ALT_COLOR;
			string Alt_Pattern;
			string[] strPad;
			if (Module1.RemoteMode() == true)
				return;
			ResponseCode = 0.ToString();

			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
				My.MyProject.Forms.Form1.msc.Close();

			blnBC15 = false;

			string argstrMsg = "CLEARALL";
			Mod996.GenLog(ref argstrMsg);
			Module1.strLog = "";
			lblOp.Text = "";
			Module1.intGroupsFound = 0f;
			Module1.intSitesFound = 0f;
			Module1.intChannelsFound = 0f;
			Module1.sngErr = 0f;
			C = ",";
			WriteStats();
			Module1.blnRmtCtlMode = false;
			blnAnalog = false;
			// load programming from radio
			// check com port settings
			if (Conversion.Val(Module1.RadioSetting[44]) == 0d) // nocomport num
			{
				Interaction.MsgBox("Please choose a COM port before continuing.");
				mnuScannerCOMPort_Click(mnuScannerCOMPort, new EventArgs());
				return;
			}
			if (Conversion.Val(Module1.RadioSetting[45]) == 0d) // baud rate
			{
				Interaction.MsgBox("Please set COM Port speed before continuing.");
				mnuScannerCOMPort_Click(mnuScannerCOMPort, new EventArgs());
				return;
			}
			Module1.SetDLMode();
			My.MyProject.Forms.Form1.msc.PortName = "COM" + Module1.RadioSetting[44];
			My.MyProject.Forms.Form1.msc.BaudRate = Conversions.ToInteger(Module1.RadioSetting[45]);
			if (!Module1.COMPortExists())
			{
				return;
			}
			if (My.MyProject.Forms.Form1.msc.IsOpen == false)
				My.MyProject.Forms.Form1.msc.Open();
			My.MyProject.Forms.frmQKEdit.Visible = false;
			string argstrCMD = "MDL";
			strMDL = Module1.SendCMD(ref argstrCMD);
			if (strMDL == "UBC800XLT")
			{
				strMDL = "BCT15";
			}
			if (Strings.Left(strMDL, 1) == "U")
			{
				strMDL = Strings.Right(strMDL, Strings.Len(strMDL) - 1);
			}

			if (strMDL == "-1")
			{
				Module1.sngErr += 1f;
				string argstrMsg1 = "Serial port error";
				Mod996.GenLog(ref argstrMsg1);

				string argstrCMD1 = "EPG";
				Response = Module1.SendCMD(ref argstrCMD1);
				My.MyProject.Forms.Form1.msc.Close();
				lblOp.Text = "Serial port error";
				Interaction.MsgBox("FreeSCAN is unable to establish communication with the scanner. Check your serial port settings.");
				string argstrMode = "F";
				Module1.IOGraphic(ref argstrMode);
				mnuScannerCOMPort_Click(mnuScannerCOMPort, new EventArgs());
				return;
			}
			else if (Strings.InStr(strMDL, "BCD996XT") != 0 | Strings.InStr(strMDL, "BCD996P2") != 0)
			{
				Bln996XT = true;
				blnXT = true;
			}
			else if (Strings.InStr(strMDL, "BCT15X") != 0)
			{
				bln15XT = true;
				blnXT = true;
				blnAnalog = true;
			}
			else if (Strings.InStr(Module1.SupportedScanners, strMDL) == 0)  // lecture user
			{
				string argstrCMD2 = "EPG";
				Response = Module1.SendCMD(ref argstrCMD2);
				My.MyProject.Forms.Form1.msc.Close();
				lblOp.Text = "Incompatible scanner.";
				Interaction.MsgBox("This version of FreeSCAN is only designed for the " + Module1.SupportedScanners + ". It will not work with other types. If you are using one of these scanners, then you need to recheck your COM port settings.");
				string argstrMode1 = "F";
				Module1.IOGraphic(ref argstrMode1);
				return;
			}
			else if (strMDL == "BC15T" | strMDL == "UBC15T")
			{
				blnBC15 = true;
				blnAnalog = true;
			}
			else if (strMDL == "BCD996T" | strMDL == "UBCD996T")
			{
				Bln996 = true;
			}
			else if (Strings.InStr(strMDL, "246") != 0 | Strings.InStr(strMDL, "330") != 0 | Strings.InStr(strMDL, "3500") != 0 | Strings.InStr(strMDL, "396T") != 0 | Strings.InStr(strMDL, "230") != 0)
			{

				Download396(strMDL);
				GenFileName(ref strMDL);
				return;
			}
			else if (strMDL == "BC346XT" | strMDL == "BC346XTC")
			{
				bln346 = true;
				blnXT = true;
				blnAnalog = true;
			}
			else if (strMDL == "BCD396XT")
			{
				Bln396XT = true;
				blnXT = true;
			}
			else if (strMDL == "BCD325P2")
			{
				Bln325P2 = true;
				Bln396XT = true;
				blnXT = true;
			}

			Module1.DisableCCO(strMDL, true);
			string argstrCMD3 = "PRG";
			Response = Module1.SendCMD(ref argstrCMD3);
			Common_CheckQueue(); // checks to make sure the user queued systems first
								 // should we erase everything in memory before downloading?
			if ((int)chkClearMemory.CheckState == 1)
			{
				My.MyProject.Forms.lblSiteNote.mnuFileNew_Click(null, null);
				Module1.blnChgSaved = false;
			}
			GenFileName(ref strMDL);
			Module1.blnChgSaved = false;
			Module1.intSitesFound = Conversions.ToSingle(Conversions.ToInteger(Module1.intGroupsFound == Module1.intChannelsFound) == 0);
			intSiteLimit = lstSystems.Items.Count;
			if (intSiteLimit < lstSystems.Items.Count)
			{
				Response = ((int)Interaction.MsgBox("You cannot download more than " + Module1.MaxSystems + " systems. Only the first " + Module1.MaxSystems + " will be downloaded.", Title: "Memory Limit")).ToString();
				intSiteLimit = Module1.MaxSystems;
			}

			cmdAbortDownload.Enabled = true;
			bAbortPressed = false;
			var loopTo = intSiteLimit;
			for (intSystem = 1; intSystem <= loopTo; intSystem++)
			{

				// begin downloading systems to memory
				lstSystems.SelectedIndex = intSystem - 1;
				intSin = Conversions.ToInteger(Module1.lstArray[intSystem - 1, 0]);
				if (lstSystems.GetItemChecked(intSystem - 1) == true) // yes we want to download this specific system
				{

					string argstrCMD4 = "SIN," + intSin;
					strSIN = Module1.SendCMD(ref argstrCMD4);
					if (strSIN == "ERR")
					{
						Module1.sngErr += 1f;
						string argstrMsg2 = "Can't download system, may need to requeue";
						Mod996.GenLog(ref argstrMsg2);
					}
					if (strSIN != "ERR" & strSIN != "-1" & !bAbortPressed) // if everything is good, make a new system
					{
						// what kind of system is this?
						int argintParam185 = 1;
						if (Module1.ParaParse(ref strSIN, ref argintParam185) == "CNV")
						{
							Module1.intSitesFound += 1f;
							My.MyProject.Forms.lblSiteNote.MakeNewConvSystem();
							intSys = Module1.intCurrentSys;
							Module1.intCurrentGroup = 0;
							DownloadQSL(); // download system quick key status
							int argintParam = 2;
							Module1.varSite[intSys, 0, 0, 1] = Module1.ParaParse(ref strSIN, ref argintParam); // name
							int argintParam1 = 3;
							Module1.varSite[intSys, 0, 0, 4] = Module1.ParaParse(ref strSIN, ref argintParam1); // quick key
							int argintParam2 = 17;
							Module1.varSite[intSys, 0, 0, 7] = Module1.ParaParse(ref strSIN, ref argintParam2); // startup key
							int argintParam3 = 4;
							Module1.varSite[intSys, 0, 0, 5] = Module1.ParaParse(ref strSIN, ref argintParam3); // hold time
							int argintParam4 = 5;
							Module1.varSite[intSys, 0, 0, 2] = Module1.ParaParse(ref strSIN, ref argintParam4); // lockout
							int argintParam5 = 6;
							Module1.varSite[intSys, 0, 0, 6] = Module1.ParaParse(ref strSIN, ref argintParam5); // delay
							int argintParam6 = 7;
							int argintParam7 = 7;
							Module1.varSite[intSys, 0, 0, 9] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam7)).ToString(); // data skip
							int argintParam8 = 18;
							Module1.varSite[intSys, 0, 0, 24] = Module1.ParaParse(ref strSIN, ref argintParam8); // Tape out
							Module1.varSite[intSys, 0, 0, 34] = "0"; // No changes have been made to this system
																	 // State

							if (blnBC15)
							{
								int argintParam9 = 23;
								strBuff = Module1.ParaParse(ref strSIN, ref argintParam9);
								Module1.varSite[intSys, 0, 0, 33] = GetStateIndex(strBuff).ToString();
							}
							else if (bln15XT)
							{
								int argintParam10 = 28;
								strBuff = Module1.ParaParse(ref strSIN, ref argintParam10);
								Module1.varSite[intSys, 0, 0, 33] = GetStateIndex(strBuff).ToString();
							}
							if (blnXT == false)
							{
								int argintParam11 = 19;
								Module1.varSite[intSys, 0, 0, 19] = Module1.ParaParse(ref strSIN, ref argintParam11); // lat
								int argintParam12 = 20;
								Module1.varSite[intSys, 0, 0, 20] = Module1.ParaParse(ref strSIN, ref argintParam12); // long
								int argintParam13 = 21;
								int argintParam14 = 21;
								Module1.varSite[intSys, 0, 0, 21] = (Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam14)) / 100d).ToString(); // range
								int argintParam15 = 22;
								Module1.varSite[intSys, 0, 0, 22] = Module1.ParaParse(ref strSIN, ref argintParam15); // gps enable
							}
							else
							{
								int argintParam16 = 23;
								Module1.varSite[intSys, 0, 0, 28] = Mod996.MakeItKosherNumTag(Module1.ParaParse(ref strSIN, ref argintParam16)); // number tag
								int argintParam17 = 24;
								string argstrValue = Module1.ParaParse(ref strSIN, ref argintParam17);
								Module1.varSite[intSys, 0, 0, 29] = Module1.MakeBinary(ref argstrValue).ToString(); // analog agc
								int argintParam18 = 25;
								string argstrValue1 = Module1.ParaParse(ref strSIN, ref argintParam18);
								Module1.varSite[intSys, 0, 0, 30] = Module1.MakeBinary(ref argstrValue1).ToString();  // digital agc
								int argintParam19 = 27;
								string argstrValue2 = Module1.ParaParse(ref strSIN, ref argintParam19);
								Module1.varSite[intSys, 0, 0, 32] = Module1.MakeBinary(ref argstrValue2).ToString(); // system protect bit
								if (Bln396XT | Bln996XT)
								{
									int argintParam20 = 26;
									int argintParam21 = 26;
									Module1.varSite[intSys, 0, 0, 31] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam21)).ToString(); // P25 wait time
								}
							}


							// apco stuff
							if (blnBC15 == true | blnXT == true)
							{
								Module1.varSite[intSys, 0, 0, 48] = Module1.APCOMode;
								Module1.varSite[intSys, 0, 0, 49] = Module1.APCOThreshold;
							}
							else if (Bln996) // every other scanner not supported or unsupported
							{

								int argintParam22 = 10;
								strBuff = Module1.ParaParse(ref strSIN, ref argintParam22); // apco mode
								if (strBuff == "AUTO" | strBuff == "MAN" | strBuff == "DFLT")
								{
									Module1.varSite[intSys, 0, 0, 48] = strBuff;
									int argintParam23 = 11;
									Module1.varSite[intSys, 0, 0, 49] = Module1.ParaParse(ref strSIN, ref argintParam23);
								}
							}
							// now begin group loop
							Module1.strCurOp = "Downloading " + Strings.Trim(Module1.varSite[intSys, 0, 0, 1]);
							DownloadQGL(ref intSin, ref intSys);
							// get the next group id, if any


							int argintParam24 = 14;
							intGroupIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam24)));
							// is there a group here? if so start GROUP LOOP**************************
							blnLastGroup = false;
							intGroup = 1;

							if (intGroupIndex > 0)
							{
								while (!(blnLastGroup == true | bAbortPressed))
								{
									// download group info
									string argstrCMD5 = "GIN," + intGroupIndex;
									strGroup = Module1.SendCMD(ref argstrCMD5);
									// save group settings
									if (strGroup == "ERR" | string.IsNullOrEmpty(strGroup))
									{
										string argstrMsg3 = "Error downloading group " + intGroupIndex;
										Mod996.GenLog(ref argstrMsg3);
										Module1.sngErr = Module1.sngErr + 1f;
									}
									if (strGroup != "ERR")
									{
										Module1.intGroupsFound = Module1.intGroupsFound + 1f;
										int argintParam25 = 2;
										Module1.varSite[intSys, intGroup, 0, 1] = Module1.ParaParse(ref strGroup, ref argintParam25); // GROUP NAME
										int argintParam26 = 3;
										Module1.varSite[intSys, intGroup, 0, 2] = Module1.ParaParse(ref strGroup, ref argintParam26); // quickkey
										int argintParam27 = 4;
										Module1.varSite[intSys, intGroup, 0, 3] = Module1.ParaParse(ref strGroup, ref argintParam27); // l/o status
										Module1.varSite[intSys, intGroup, 0, 5] = 1.ToString(); // group type conv
										Module1.varSite[intSys, intGroup, 0, 10] = Module1.CreateGroupID();
										// gps stuff
										if (blnXT == true)
										{
											int argintParam28 = 11;
											Module1.varSite[intSys, intGroup, 0, 6] = Module1.ParaParse(ref strGroup, ref argintParam28); // latitude
											int argintParam29 = 12;
											Module1.varSite[intSys, intGroup, 0, 7] = Module1.ParaParse(ref strGroup, ref argintParam29); // longtitude
											int argintParam30 = 13;
											int argintParam31 = 13;
											Module1.varSite[intSys, intGroup, 0, 8] = (Conversion.Val(Module1.ParaParse(ref strGroup, ref argintParam31)) / 2d).ToString(); // range
											int argintParam32 = 14;
											Module1.varSite[intSys, intGroup, 0, 9] = Module1.ParaParse(ref strGroup, ref argintParam32); // gps enable
										}
										else
										{
											Module1.varSite[intSys, intGroup, 0, 6] = ""; // latitude
											Module1.varSite[intSys, intGroup, 0, 7] = ""; // longtitude
											Module1.varSite[intSys, intGroup, 0, 8] = "1"; // range
											Module1.varSite[intSys, intGroup, 0, 9] = "0";
										} // gps enable

										Module1.strCurOp = "Downloading " + Strings.Trim(Module1.varSite[intSys, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSys, intGroup, 0, 1]);
										// are there any channels available
										blnLastChan = false;

										int argintParam33 = 8;
										intChannelIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strGroup, ref argintParam33)));
										if (intChannelIndex > 0)
										{
											// begin CHANNEL LOOP***************

											string argstrCMD6 = "CIN," + intChannelIndex;
											strChan = Module1.SendCMD(ref argstrCMD6);
											while (!(blnLastChan == true | intChannel == -1 | bAbortPressed))
											{
												Module1.intChannelsFound += 1f;
												intChannel = Module1.InsertChan(ref Module1.varSite[intSys, intGroup, 0, 10], true);
												if (intChannel == -1)
												{
													Module1.sngErr = Module1.sngErr + 1f;
													string argstrMsg4 = "Insufficient memory to continue adding channels.";
													Mod996.GenLog(ref argstrMsg4);
													blnLastChan = true;
													blnLastGroup = true;
													intChannel = 0f;
													if (!blnNoMemDlg)
														Interaction.MsgBox("The number of channels in this group has exceeded memory capacity. Remaining channels ignored.");
													Module1.sngErr = Module1.sngErr + 1f;
													blnNoMemDlg = true;
													intChan = 0f;
													intTGIDGroupIndex = 0;
													blnLastSite = true;
													intSystem = intSiteLimit;
												}

												int argintParam34 = 1;
												Module1.ChanInfo[(int)Math.Round(intChannel), 1] = Module1.ParaParse(ref strChan, ref argintParam34); // channel name
												int argChopMode = 0;
												Module1.ChanInfo[(int)Math.Round(intChannel), 1] = Module1.MakeItKosherSilent(ref Module1.ChanInfo[(int)Math.Round(intChannel), 1], ref argChopMode);
												int argintParam35 = 2;
												int argintParam36 = 2;
												Module1.ChanInfo[(int)Math.Round(intChannel), 2] = (Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam36)) / 10000d).ToString(); // frequency
												int argintParam37 = 3;
												string argstrMode2 = Module1.ParaParse(ref strChan, ref argintParam37);
												Module1.ChanInfo[(int)Math.Round(intChannel), 4] = Module1.RevModModeLookup(ref argstrMode2).ToString(); // modmode
												int argintParam38 = 4;
												Module1.ChanInfo[(int)Math.Round(intChannel), 9] = Module1.ParaParse(ref strChan, ref argintParam38); // ctcss
												int argintParam39 = 5;
												Module1.ChanInfo[(int)Math.Round(intChannel), 11] = Module1.ParaParse(ref strChan, ref argintParam39); // TONE lockout
												int argintParam40 = 6;
												Module1.ChanInfo[(int)Math.Round(intChannel), 5] = Module1.ParaParse(ref strChan, ref argintParam40); // lockout
												int argintParam41 = 7;
												Module1.ChanInfo[(int)Math.Round(intChannel), 7] = Module1.ParaParse(ref strChan, ref argintParam41); // priority
												int argintParam42 = 8;
												Module1.ChanInfo[(int)Math.Round(intChannel), 6] = Module1.ParaParse(ref strChan, ref argintParam42); // attenuation
												int argintParam43 = 9;
												Module1.ChanInfo[(int)Math.Round(intChannel), 8] = Module1.ParaParse(ref strChan, ref argintParam43); // alert  tone type
												int argintParam44 = 10;
												Module1.ChanInfo[(int)Math.Round(intChannel), 13] = Module1.ParaParse(ref strChan, ref argintParam44); // alert level
												int argintParam45 = 15;
												Module1.ChanInfo[(int)Math.Round(intChannel), 3] = Module1.ParaParse(ref strChan, ref argintParam45); // tape out
												if (Bln996 | Bln396XT | Bln996XT)
												{
													int argintParam46 = 16;
													Module1.ChanInfo[(int)Math.Round(intChannel), 12] = Module1.ParaParse(ref strChan, ref argintParam46); // audio type
												}
												else if (Module1.ChanInfo[(int)Math.Round(intChannel), 9] == "0") // is ctcss off?
												{
													Module1.ChanInfo[(int)Math.Round(intChannel), 12] = 0.ToString(); // set audio type to ALL
												}
												else
												{
													Module1.ChanInfo[(int)Math.Round(intChannel), 12] = "1";
												} // set type to analog
												if (blnXT)
												{
													int argintParam47 = 18;
													Module1.ChanInfo[(int)Math.Round(intChannel), 16] = Module1.ParaParse(ref strChan, ref argintParam47); // Number Tag
													int argintParam48 = 20;
													Module1.ChanInfo[(int)Math.Round(intChannel), 18] = ChgAlertCode(Module1.ParaParse(ref strChan, ref argintParam48), strMDL); // alert pattern
													int argintParam49 = 20;
													if (Module1.ParaParse(ref strChan, ref argintParam49) != "0")
													{
														Module1.ChanInfo[(int)Math.Round(intChannel), 17] = "RED";
													}
													int argintParam50 = 21;
													Module1.ChanInfo[(int)Math.Round(intChannel), 20] = Module1.ParaParse(ref strChan, ref argintParam50); // volume offset
												}
												if (Bln396XT | Bln996XT)  // P25 NAC and color
												{
													int argintParam51 = 17;
													Module1.ChanInfo[(int)Math.Round(intChannel), 15] = Module1.ParaParse(ref strChan, ref argintParam51);
													int argintParam52 = 19;
													Module1.ChanInfo[(int)Math.Round(intChannel), 17] = Module1.ParaParse(ref strChan, ref argintParam52);  // color
												}
												// is there another channel after this?

												int argintParam54 = 12;
												if (Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam54)) > 0d)
												{
													// get the info for the next loop
													int argintParam53 = 12;
													intChannelIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam53)));
													string argstrCMD7 = "CIN," + intChannelIndex;
													strChan = Module1.SendCMD(ref argstrCMD7);
												}
												else
												{
													blnLastChan = true;
												}
											}  // END CHANNEL LOOP
										} // channel loop if
									} // strgrp<>ERR if

									// is there another group to download after this one?

									int argintParam56 = 6;
									if (Conversion.Val(Module1.ParaParse(ref strGroup, ref argintParam56)) > 0d)
									{
										int argintParam55 = 6;
										intGroupIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strGroup, ref argintParam55)));
										string argstrCMD8 = "GIN," + intGroupIndex;
										strGroup = Module1.SendCMD(ref argstrCMD8);
										intGroup += 1;
									}
									else
									{
										blnLastGroup = true;
									}
								}  // END GROUP LOOP
							}
						}
						else // actions for a trunked system
						{
							// this is handled, similarly but different to conv systems

							Module1.RadioSetting[20] = (Conversions.ToInteger(Module1.RadioSetting[20]) + 1).ToString();
							My.MyProject.Forms.lblSiteNote.blnSkipGroup = true;
							int argSysType = 3;
							My.MyProject.Forms.lblSiteNote.MakeNewTrunkSystem(ref argSysType);
							intSys = Module1.intCurrentSys;
							My.MyProject.Forms.lblSiteNote.blnSkipGroup = false;

							if (intSys == -1 | intSys == 0)
							{
								intSys = 1;
								Interaction.MsgBox("Sorry, but the maximum number of systems has been reached. No more can be downloaded");
								My.MyProject.Forms.Form1.msc.Close();
								Module1.sngErr += 1f;
								return;
							}
							int argintParam57 = 1;
							string argstrSite = Module1.ParaParse(ref strSIN, ref argintParam57);
							Module1.varSite[intSys, 0, 0, 3] = Module1.RevSysTypeLookup(ref argstrSite).ToString(); // system type
							int argintParam58 = 2;
							Module1.varSite[intSys, 0, 0, 1] = Module1.ParaParse(ref strSIN, ref argintParam58); // name
							int argintParam59 = 6;
							int argintParam60 = 6;
							Module1.varSite[intSys, 0, 0, 6] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam60)).ToString(); // delay
							int argintParam61 = 18;
							int argintParam62 = 18;
							Module1.varSite[intSys, 0, 0, 24] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam62)).ToString(); // Tape out
							Module1.varSite[intSys, 0, 0, 34] = "0"; // No changes have been made to this system
							if (blnXT)
							{
								int argintParam63 = 23;
								Module1.varSite[intSys, 0, 0, 28] = Module1.ParaParse(ref strSIN, ref argintParam63); // number tag
								int argintParam64 = 24;
								Module1.varSite[intSys, 0, 0, 29] = Module1.ParaParse(ref strSIN, ref argintParam64); // analog agc
								int argintParam65 = 25;
								int argintParam66 = 25;
								Module1.varSite[intSys, 0, 0, 30] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam66)).ToString(); // digital tag
								int argintParam67 = 26;
								int argintParam68 = 26;
								Module1.varSite[intSys, 0, 0, 31] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam68)).ToString(); // p25 wait time
								int argintParam69 = 27;
								int argintParam70 = 27;
								Module1.varSite[intSys, 0, 0, 32] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam70)).ToString(); // system protect on/off
							}
							else
							{
								Module1.varSite[intSys, 0, 0, 28] = "NONE"; // number tag
								Module1.varSite[intSys, 0, 0, 29] = "0"; // analog agc
								Module1.varSite[intSys, 0, 0, 30] = "0"; // digital tag
								Module1.varSite[intSys, 0, 0, 31] = "400"; // p25 wait time
								Module1.varSite[intSys, 0, 0, 32] = "0";
							} // system protect on/off
							Module1.strCurOp = "Downloading " + Strings.Trim(Module1.varSite[intSys, 0, 0, 1]);

							DownloadQGL(ref intSin, ref intSys);
							// download TGID lockout list
							DownloadGLI(Module1.varSite[intSys, 0, 0, 23], intSin.ToString());
							// download all the trunking paramaters

							string argstrCMD9 = "TRN," + intSin;
							strTrunk = Module1.SendCMD(ref argstrCMD9);
							if (Strings.Len(strTrunk) < 4)
							{
								Module1.sngErr += 1f;
								string argstrMsg5 = "Invalid response for trunk settings [" + Strings.Trim(Module1.varSite[intSys, 0, 0, 1]) + "]";
								Mod996.GenLog(ref argstrMsg5);
							}
							if (Strings.Len(strTrunk) > 3)
							{

								int argintParam71 = 21;
								intTGIDGroupIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam71))); // save index of first TGID group
																																		 // begin extracting all the trunking information
								int argintParam72 = 1;
								Module1.varSite[intSys, 0, 0, 11] = Module1.ParaParse(ref strTrunk, ref argintParam72); // id search on/off
								int argintParam73 = 2;
								Module1.varSite[intSys, 0, 0, 12] = Module1.ParaParse(ref strTrunk, ref argintParam73); // motorola status bit
								if (blnXT == false)
								{
									int argintParam74 = 3;
									Module1.varSite[intSys, 0, 0, 13] = Module1.ParaParse(ref strTrunk, ref argintParam74); // end code
									int argintParam75 = 20;
									int argintParam76 = 20;
									Module1.varSite[intSys, 0, 0, 27] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam76)).ToString(); // digital end code
									Module1.varSite[intSys, 0, 0, 50] = "0"; // motorola hex/dec format
									Module1.varSite[intSys, 0, 0, 52] = "0"; // emerg ID pattern
									Module1.varSite[intSys, 0, 0, 54] = "0"; // pri ID scan on/off
									Module1.varSite[intSys, 0, 0, 51] = "OFF"; // emerg light colour
									Module1.varSite[intSys, 0, 0, 53] = "0"; // P25 NAC search
								}
								else
								{
									int argintParam77 = 3;
									strBuff = Module1.ParaParse(ref strTrunk, ref argintParam77);
									if (strBuff == "2") // digital and analog end codes on
									{
										Module1.varSite[intSys, 0, 0, 13] = "1"; // end code
										Module1.varSite[intSys, 0, 0, 27] = "1"; // digital end code
									}
									else if (strBuff == "1")
									{
										Module1.varSite[intSys, 0, 0, 13] = "1"; // end code
										Module1.varSite[intSys, 0, 0, 27] = "0"; // digital end code
									}
									else
									{
										Module1.varSite[intSys, 0, 0, 13] = "0"; // end code
										Module1.varSite[intSys, 0, 0, 27] = "0";

									} // digital end code
									int argintParam78 = 25;
									int argintParam79 = 25;
									Module1.varSite[intSys, 0, 0, 50] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam79)).ToString(); // motorola hex/dec format
									int argintParam80 = 27;
									int argintParam81 = 27;
									Module1.varSite[intSys, 0, 0, 52] = ChgAlertCode(Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam81)).ToString(), strMDL); // emerg ID pattern

									int argintParam82 = 29;
									string argstrValue3 = Module1.ParaParse(ref strTrunk, ref argintParam82);
									Module1.varSite[intSys, 0, 0, 54] = Module1.MakeBinary(ref argstrValue3).ToString(); // pri ID scan on/off
									if (Bln396XT | Bln996XT)
									{
										int argintParam83 = 26;
										Module1.varSite[intSys, 0, 0, 51] = Module1.ParaParse(ref strTrunk, ref argintParam83); // emerg light colour
										int argintParam84 = 28;
										int argintParam85 = 28;
										Module1.varSite[intSys, 0, 0, 53] = Module1.ParaParse(ref strTrunk, ref argintParam85); // P25 NAC search
									}
									else
									{
										int argintParam86 = 26;
										if (blnXT & Module1.ParaParse(ref strTrunk, ref argintParam86) != "0")
										{
											Module1.varSite[intSys, 0, 0, 51] = "RED";
										}
										else
										{
											Module1.varSite[intSys, 0, 0, 51] = "OFF";
										}
										Module1.varSite[intSys, 0, 0, 51] = "OFF"; // emerg light colour
										Module1.varSite[intSys, 0, 0, 53] = "0";
									} // P25 NAC search
									  // *******************set this to a type I system if the right conditions are met

									int argintParam87 = 10;
									int argintParam88 = 9;
									int argintParam89 = 9;
									if (Module1.varSite[intSys, 0, 0, 3] == "3" & Module1.ParaParse(ref strTrunk, ref argintParam87) != "00000000" & blnXT == true)
									{
										// must be a type I system since it has a non standard fleetmap
										Module1.varSite[intSys, 0, 0, 3] = "2";
									}
									else if (Module1.varSite[intSys, 0, 0, 3] == "3" & Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam88)) <= 15d & !string.IsNullOrEmpty(Module1.ParaParse(ref strTrunk, ref argintParam89)) & blnXT == true)
									{
										// a preset fleetmap is in use, set to type I
										Module1.varSite[intSys, 0, 0, 3] = "2";
									}
								}
								int argintParam90 = 4;
								Module1.varSite[intSys, 0, 0, 14] = Module1.ParaParse(ref strTrunk, ref argintParam90); // AFS mode
								int argintParam91 = 5;
								int argintParam92 = 5;
								Module1.varSite[intSys, 0, 0, 15] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam92)).ToString(); // i call
								int argintParam93 = 7;
								Module1.varSite[intSys, 0, 0, 25] = Module1.ParaParse(ref strTrunk, ref argintParam93); // emerg alert type
								int argintParam94 = 8;
								Module1.varSite[intSys, 0, 0, 26] = Module1.ParaParse(ref strTrunk, ref argintParam94); // emerg alert level
								int argintParam95 = 9;
								int argintParam96 = 9;
								Module1.varSite[intSys, 0, 0, 16] = Conversion.Val(Module1.ParaParse(ref strTrunk, ref argintParam96)).ToString(); // Fleet Map #
								int argintParam97 = 10;
								string argstrMap = Module1.ParaParse(ref strTrunk, ref argintParam97);
								Module1.varSite[intSys, 0, 0, 17] = RevFleetMap(ref argstrMap); // Custom Fleet Map
																								// ************************START SITE DOWNLOAD LOOP
								blnLastSite = false;
								intSite = 0;
								int argintParam98 = 14;
								intSiteIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam98)));
								while (!(blnLastSite == true | bAbortPressed))
								{
									// is there a site to download?
									if (intSiteIndex > 0)
									{
										// yes, download site
										intSite += 1;
										Module1.intSitesFound += 1f;
										Module1.intCurrentGroup = intSite;
										string argstrCMD10 = "SIF," + intSiteIndex;
										strSIF = Module1.SendCMD(ref argstrCMD10);
										// create a new site and record paramaters
										if (blnXT == false)
										{
											int argintParam99 = 1;
											string argstrSite1 = Module1.ParaParse(ref strSIF, ref argintParam99);
											Module1.varSite[intSys, intSite, 0, 9] = Module1.RevSiteTypeLookup(ref argstrSite1).ToString(); // site type
										}
										else // set the site type based on system type
										{
											int argintSys = (int)Math.Round(Conversion.Val(intSys.ToString()));
											SetSiteType(ref argintSys, ref intSite, ref strSIF);
										}

										int argintParam100 = 2;
										Module1.varSite[intSys, intSite, 0, 1] = Module1.ParaParse(ref strSIF, ref argintParam100); // name
										if (Module1.varSite[intSys, intSite, 0, 9] == "13" & blnXT == false) // download custom band plan
										{
											int argintSys1 = (int)Math.Round(Conversion.Val(intSys.ToString()));
											DownloadMCP(ref argintSys1, ref intSite, ref intSiteIndex);
										}

										if (Module1.varSite[intSys, intSite, 0, 9] == "11") // this is an edacs scat site, makeup a name
										{
											Module1.varSite[intSys, intSite, 0, 1] = "EDACS Site";
										}
										else if (Module1.varSite[intSys, intSite, 0, 9] == "12" & blnXT == false)
										{
											Module1.varSite[intSys, intSite, 0, 1] = "LTR Site";
										}
										Module1.strCurOp = "Downloading " + Strings.Trim(Module1.varSite[intSys, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSys, intSite, 0, 1]);
										int argintParam101 = 3;
										Module1.varSite[intSys, intSite, 0, 2] = Module1.ParaParse(ref strSIF, ref argintParam101); // quickkey
										int argintParam102 = 4;
										Module1.varSite[intSys, intSite, 0, 4] = Module1.ParaParse(ref strSIF, ref argintParam102); // hold time
										int argintParam103 = 5;
										Module1.varSite[intSys, intSite, 0, 3] = Module1.ParaParse(ref strSIF, ref argintParam103); // lockout
										int argintParam104 = 6;
										Module1.varSite[intSys, intSite, 0, 6] = Module1.ParaParse(ref strSIF, ref argintParam104); // modmode
										int argintParam105 = 7;
										Module1.varSite[intSys, intSite, 0, 7] = Module1.ParaParse(ref strSIF, ref argintParam105); // att
										int argintParam106 = 8;
										Module1.varSite[intSys, intSite, 0, 8] = Module1.ParaParse(ref strSIF, ref argintParam106); // c-ch only
										int argintParam107 = 17;
										Module1.varSite[intSys, intSite, 0, 12] = Module1.ParaParse(ref strSIF, ref argintParam107); // startup key
										int argintParam108 = 18;
										Module1.varSite[intSys, intSite, 0, 13] = Module1.ParaParse(ref strSIF, ref argintParam108); // lat
										int argintParam109 = 19;
										Module1.varSite[intSys, intSite, 0, 14] = Module1.ParaParse(ref strSIF, ref argintParam109); // long
										if (blnXT == false)
										{
											int argintParam110 = 20;
											int argintParam111 = 20;
											Module1.varSite[intSys, intSite, 0, 15] = (Conversion.Val(Module1.ParaParse(ref strSIF, ref argintParam111)) / 100d).ToString(); // range
										}
										else
										{
											int argintParam112 = 20;
											int argintParam113 = 20;
											Module1.varSite[intSys, intSite, 0, 15] = (Conversion.Val(Module1.ParaParse(ref strSIF, ref argintParam113)) / 2d).ToString();
										} // range
										int argintParam114 = 21;
										Module1.varSite[intSys, intSite, 0, 16] = Module1.ParaParse(ref strSIF, ref argintParam114); // gps enable
										Module1.varSite[intSys, intSite, 0, 5] = "3";
										Module1.varSite[intSys, intSite, 0, 10] = Module1.CreateGroupID();
										// state
										if (blnBC15 | bln15XT)
										{
											int argintParam115 = 22;
											strBuff = Module1.ParaParse(ref strSIF, ref argintParam115);
											Module1.varSite[intSys, intSite, 0, 32] = GetStateIndex(strBuff).ToString();
										}
										// apco stuff
										if (Bln396XT | Bln996XT)
										{
											int argintParam116 = 25;
											int argintParam117 = 25;
											Module1.varSite[intSys, intSite, 0, 61] = Conversion.Val(Module1.ParaParse(ref strSIF, ref argintParam117)).ToString(); // p25 wait time
										}
										else
										{
											Module1.varSite[intSys, intSite, 0, 61] = "0";
										}
										if (Bln996 == false)
										{
											Module1.varSite[intSys, intSite, 0, 26] = Module1.APCOMode;
											Module1.varSite[intSys, intSite, 0, 27] = Module1.APCOThreshold;
										}
										else
										{
											int argintParam118 = 9;
											strBuff = Module1.ParaParse(ref strSIF, ref argintParam118); // apco mode
											if (strBuff == "AUTO" | strBuff == "MAN" | strBuff == "DFLT")
											{
												Module1.varSite[intSys, intSite, 0, 26] = strBuff;
												int argintParam119 = 10;
												Module1.varSite[intSys, intSite, 0, 27] = Module1.ParaParse(ref strSIF, ref argintParam119);
											}
										}
										// motorola band plan
										if (blnXT == false & Module1.varSite[intSys, intSite, 0, 9] != "13")
										{
											string argstrCMD11 = "MBP," + intSiteIndex;
											strMBP = Module1.SendCMD(ref argstrCMD11);
											short argintParamType = 0;
											short argintParamRow = 0;
											int argintParam120 = 1;
											int argintParam121 = 1;
											string argstrParam = Conversion.Val(Module1.ParaParse(ref strMBP, ref argintParam121)).ToString();
											Mod996.SaveBPParam(ref intSys, ref intSite, ref argintParamType, ref argintParamRow, ref argstrParam); // base 1
											short argintParamType1 = 2;
											short argintParamRow1 = 0;
											int argintParam122 = 2;
											int argintParam123 = 2;
											string argstrParam1 = Conversion.Val(Module1.ParaParse(ref strMBP, ref argintParam123)).ToString();
											Mod996.SaveBPParam(ref intSys, ref intSite, ref argintParamType1, ref argintParamRow1, ref argstrParam1); // step 1
											short argintParamType2 = 3;
											short argintParamRow2 = 0;
											int argintParam124 = 3;
											int argintParam125 = 3;
											string argstrParam2 = Conversion.Val(Module1.ParaParse(ref strMBP, ref argintParam125)).ToString();
											Mod996.SaveBPParam(ref intSys, ref intSite, ref argintParamType2, ref argintParamRow2, ref argstrParam2); // offset 1
											short argintParamType3 = 0;
											short argintParamRow3 = 1;
											int argintParam126 = 4;
											int argintParam127 = 4;
											string argstrParam3 = Conversion.Val(Module1.ParaParse(ref strMBP, ref argintParam127)).ToString();
											Mod996.SaveBPParam(ref intSys, ref intSite, ref argintParamType3, ref argintParamRow3, ref argstrParam3); // base 1
											short argintParamType4 = 2;
											short argintParamRow4 = 1;
											int argintParam128 = 5;
											int argintParam129 = 5;
											string argstrParam4 = Conversion.Val(Module1.ParaParse(ref strMBP, ref argintParam129)).ToString();
											Mod996.SaveBPParam(ref intSys, ref intSite, ref argintParamType4, ref argintParamRow4, ref argstrParam4); // step 1
											short argintParamType5 = 3;
											short argintParamRow5 = 1;
											int argintParam130 = 6;
											int argintParam131 = 6;
											string argstrParam5 = Conversion.Val(Module1.ParaParse(ref strMBP, ref argintParam131)).ToString();
											Mod996.SaveBPParam(ref intSys, ref intSite, ref argintParamType5, ref argintParamRow5, ref argstrParam5); // offset 1
											short argintParamType6 = 0;
											short argintParamRow6 = 2;
											int argintParam132 = 7;
											int argintParam133 = 7;
											string argstrParam6 = Conversion.Val(Module1.ParaParse(ref strMBP, ref argintParam133)).ToString();
											Mod996.SaveBPParam(ref intSys, ref intSite, ref argintParamType6, ref argintParamRow6, ref argstrParam6); // base 1
											short argintParamType7 = 2;
											short argintParamRow7 = 2;
											int argintParam134 = 8;
											int argintParam135 = 8;
											string argstrParam7 = Conversion.Val(Module1.ParaParse(ref strMBP, ref argintParam135)).ToString();
											Mod996.SaveBPParam(ref intSys, ref intSite, ref argintParamType7, ref argintParamRow7, ref argstrParam7); // step 1
											short argintParamType8 = 3;
											short argintParamRow8 = 2;
											int argintParam136 = 9;
											int argintParam137 = 9;
											string argstrParam8 = Conversion.Val(Module1.ParaParse(ref strMBP, ref argintParam137)).ToString();
											Mod996.SaveBPParam(ref intSys, ref intSite, ref argintParamType8, ref argintParamRow8, ref argstrParam8); // offset 1
										}
										else
										{
											int argintSys2 = (int)Math.Round(Conversion.Val(intSys.ToString()));
											DownloadMCP(ref argintSys2, ref intSite, ref intSiteIndex);
										}
										// ****************APCO band plan
										if (Conversion.Val(Module1.varSite[intSys, intSite, 0, 9]) == 6d | Module1.varSite[intSys, intSite, 0, 9] == "14") // this is a P25 site, download apco band plan
										{
											CommonABP(intSys, intSite, intSiteIndex);
										}
										int argintParam138 = 12;
										intSiteIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strSIF, ref argintParam138)));
										Module1.varSite[intSys, 0, 0, 10] = (Conversion.Val(Module1.varSite[intSys, 0, 0, 10]) + 1d).ToString();
										int argintParam139 = 14;
										intTrunkIndex = (float)Conversion.Val(Module1.ParaParse(ref strSIF, ref argintParam139)); // this gets the first memory location for the trunk frequencies
										if (intTrunkIndex > 0f)
										{
											// *************************START TRUNKING FREQUENCY LOOP
											blnLastChan = false;
											intChan = 1f;
											string argstrCMD12 = "TFQ," + intTrunkIndex;
											ResponseCode = Module1.SendCMD(ref argstrCMD12); // get the first TFQ
											while (!(blnLastChan == true | blnNoMoreMem == true | bAbortPressed))
											{
												// advance to next
												int argintParam140 = 5;
												intTrunkIndex = (float)Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam140));
												intCurrTrn = Module1.InsertTrunkFreq(ref Module1.varSite[intSys, intSite, 0, 10]);
												if (intCurrTrn == -1)
												{
													Interaction.MsgBox("Reached maximum amount of trunk frequencies that can be stored. Remaining will be ignored.");
													blnLastChan = true;
													Module1.sngErr = Module1.sngErr + 1f;
													string argstrMsg6 = "Out of memory";
													Mod996.GenLog(ref argstrMsg6);
													blnNoMoreMem = true;
												}
												else if (intCurrTrn >= 0)
												{
													Module1.intChannelsFound += 1f;
													Module1.strCurOp = "Downloading " + Strings.Trim(Module1.varSite[intSys, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSys, intSite, 0, 1]) + @"\Trunk Frequencies";
													int argintParam141 = 1;
													int argintParam142 = 1;
													Module1.strTrunkFreq[intCurrTrn, 0] = (Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam142)) / 10000d).ToString();
													int argintParam143 = 2;
													int argintParam144 = 2;
													Module1.strTrunkFreq[intCurrTrn, 1] = Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam144)).ToString(); // lcn
													int argintParam145 = 3;
													int argintParam146 = 3;
													Module1.strTrunkFreq[intCurrTrn, 3] = Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam146)).ToString(); // lockout
													if (blnXT)
													{
														int argintParam147 = 9;
														int argintParam148 = 9;
														Module1.strTrunkFreq[intCurrTrn, 4] = Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam148)).ToString(); // num tag
														int argintParam149 = 10;
														int argintParam150 = 10;
														Module1.strTrunkFreq[intCurrTrn, 5] = Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam150)).ToString(); // volume offset
																																												  // change site type to 900MHz - for greater compatibility for going from XT to non XT scanner
														if (Module1.varSite[intSys, intSite, 0, 9] == "1" & Conversion.Val(Module1.strTrunkFreq[intCurrTrn, 0]) > 900d)
														{
															// During an upload to an xt, this will change back to a 800/900 band plan
															Module1.varSite[intSys, intSite, 0, 9] = "3";
														}
													}
													if (Bln996XT | bln15XT)
													{
														int argintParam151 = 8;
														int argintParam152 = 8;
														Module1.strTrunkFreq[intCurrTrn, 6] = Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam152)).ToString(); // record on/off
													}
												}
												if (intTrunkIndex > 0f) // is there another frequency to follow this one?
												{
													// grab it and get ready for the next loop
													intChan += 1f;
													int argintParam153 = 5;
													string argstrCMD13 = "TFQ," + Module1.ParaParse(ref ResponseCode, ref argintParam153);
													ResponseCode = Module1.SendCMD(ref argstrCMD13);
												}
												else
												{
													blnLastChan = true;
												}
											}  // trunk frequencies loop
										} // are there any trunking frequencies?
									}
									else // no more sites to download
									{
										blnLastSite = true;
									} // is this a valid site?
								}
								// next, associated trunking frequencies need to be downloaded
								// START TGID LOOP**********************
								intGroup = intSite;
								intGroup += 1;
								string localSendCMD() { string argstrCMD4 = "TRN," + intSin; var ret = Module1.SendCMD(ref argstrCMD4); return ret; }

								string localParaParse() { string argstrCMD5 = localSendCMD(); int argintParam2 = 21; var ret = Module1.ParaParse(ref argstrCMD5, ref argintParam2); return ret; }

								intTGIDGroupIndex = (int)Math.Round(Conversion.Val(localParaParse()));
								if (intTGIDGroupIndex > 0) // are there any TGID groups to download?
								{

									while (!(intTGIDGroupIndex < 1 | bAbortPressed))
									{
										Module1.intGroupsFound += 1f;
										string argstrCMD14 = "GIN," + intTGIDGroupIndex;
										ResponseCode = Module1.SendCMD(ref argstrCMD14); // get the basic group info
										if (string.IsNullOrEmpty(ResponseCode))
										{
											Module1.sngErr = Module1.sngErr + 1f;
											string argstrMsg7 = "No response to group D/L";
											Mod996.GenLog(ref argstrMsg7);
										}
										// save basic group info
										int argintParam154 = 2;
										Module1.varSite[intSys, intGroup, 0, 1] = Module1.ParaParse(ref ResponseCode, ref argintParam154); // group name
										int argintParam155 = 3;
										Module1.varSite[intSys, intGroup, 0, 2] = Module1.ParaParse(ref ResponseCode, ref argintParam155); // quick key name
										int argintParam156 = 4;
										Module1.varSite[intSys, intGroup, 0, 3] = Module1.ParaParse(ref ResponseCode, ref argintParam156); // l/o status name
										Module1.varSite[intSys, intGroup, 0, 5] = 2.ToString(); // group type trunk
										Module1.varSite[intSys, intGroup, 0, 10] = Module1.CreateGroupID();
										// gps stuff
										if (blnXT)
										{
											int argintParam157 = 11;
											Module1.varSite[intSys, intGroup, 0, 6] = Module1.ParaParse(ref ResponseCode, ref argintParam157); // latitude
											int argintParam158 = 12;
											Module1.varSite[intSys, intGroup, 0, 7] = Module1.ParaParse(ref ResponseCode, ref argintParam158); // longtitude
											int argintParam159 = 13;
											int argintParam160 = 13;
											Module1.varSite[intSys, intGroup, 0, 8] = (Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam160)) / 2d).ToString(); // range
											int argintParam161 = 14;
											Module1.varSite[intSys, intGroup, 0, 9] = Module1.ParaParse(ref ResponseCode, ref argintParam161); // gps enable
										}
										else
										{
											Module1.varSite[intSys, intGroup, 0, 6] = ""; // latitude
											Module1.varSite[intSys, intGroup, 0, 7] = ""; // longtitude
											Module1.varSite[intSys, intGroup, 0, 8] = "1"; // range
											Module1.varSite[intSys, intGroup, 0, 9] = "0";
										} // gps enable

										Module1.strCurOp = "Downloading " + Strings.Trim(Module1.varSite[intSys, 0, 0, 1]) + @"\" + Strings.Trim(Module1.varSite[intSys, intGroup, 0, 1]);
										if (intGroup == Module1.MaxGroups)
											intTGIDGroupIndex = -1;
										int argintParam162 = 8;
										intChannelIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam162))); // get channel index
										if (intChannelIndex > 0) // are there any channel present? if so start another loop
										{
											while (intChannelIndex >= 1)
											{
												intChan = Module1.InsertChan(ref Module1.varSite[intSys, intGroup, 0, 10], false);
												string argstrCMD15 = "TIN," + intChannelIndex;
												CResponseCode = Module1.SendCMD(ref argstrCMD15);
												if (intChan == -1)
												{
													string argstrMsg8 = "Out of memory";
													Mod996.GenLog(ref argstrMsg8);
													intChannelIndex = -1;
													if (!blnNoMemDlg)
														Interaction.MsgBox("The number of channels in this group has exceeded memory capacity. Remaining channels ignored.");
													Module1.sngErr += 1f;
													blnNoMemDlg = true;
													intChan = 0f;
													intTGIDGroupIndex = 0;
													blnLastSite = true;
													intSystem = intSiteLimit;
												}
												else
												{
													// save basic channel info
													int argintParam163 = 1;
													Module1.ChanInfo[(int)Math.Round(intChan), 1] = Module1.ParaParse(ref CResponseCode, ref argintParam163); // name
													int argChopMode1 = 0;
													Module1.ChanInfo[(int)Math.Round(intChan), 1] = Module1.MakeItKosherSilent(ref Module1.ChanInfo[(int)Math.Round(intChan), 1], ref argChopMode1);

													int argintParam164 = 2;
													Module1.ChanInfo[(int)Math.Round(intChan), 2] = Module1.ParaParse(ref CResponseCode, ref argintParam164); // TGID
													int argintParam165 = 3;
													Module1.ChanInfo[(int)Math.Round(intChan), 3] = Module1.ParaParse(ref CResponseCode, ref argintParam165); // lockout status
													int argintParam166 = 5;
													Module1.ChanInfo[(int)Math.Round(intChan), 4] = Module1.ParaParse(ref CResponseCode, ref argintParam166); // alert type
													int argintParam167 = 6;
													Module1.ChanInfo[(int)Math.Round(intChan), 5] = Module1.ParaParse(ref CResponseCode, ref argintParam167); // alert level
													int argintParam168 = 11;
													string argstrValue4 = Module1.ParaParse(ref CResponseCode, ref argintParam168);
													Module1.ChanInfo[(int)Math.Round(intChan), 7] = Module1.MakeBinary(ref argstrValue4).ToString(); // tape out
													if (blnXT == false)
													{
														if (Bln996 == true)
														{
															int argintParam169 = 12;
															int argintParam170 = 12;
															Module1.ChanInfo[(int)Math.Round(intChan), 6] = Conversion.Val(Module1.ParaParse(ref CResponseCode, ref argintParam170)).ToString(); // audio type
														}
														else
														{
															Module1.ChanInfo[(int)Math.Round(intChan), 6] = "0";
														} // audio type set to all on BC15
													}
													else if (Bln396XT | Bln996XT)
													{
														int argintParam171 = 13;
														Module1.ChanInfo[(int)Math.Round(intChan), 19] = Module1.ParaParse(ref CResponseCode, ref argintParam171); // number tag
														int argintParam172 = 14;
														Module1.ChanInfo[(int)Math.Round(intChan), 20] = Module1.ParaParse(ref CResponseCode, ref argintParam172); // alert color
														int argintParam173 = 15;
														Module1.ChanInfo[(int)Math.Round(intChan), 21] = Module1.ParaParse(ref CResponseCode, ref argintParam173); // alert pat
														int argintParam174 = 16;
														Module1.ChanInfo[(int)Math.Round(intChan), 22] = Module1.ParaParse(ref CResponseCode, ref argintParam174); // volume offset
														int argintParam175 = 12;
														int argintParam176 = 12;
														Module1.ChanInfo[(int)Math.Round(intChan), 6] = Conversion.Val(Module1.ParaParse(ref CResponseCode, ref argintParam176)).ToString();   // audio type
														int argintParam177 = 4;
														string argstrValue5 = Module1.ParaParse(ref CResponseCode, ref argintParam177);
														Module1.ChanInfo[(int)Math.Round(intChan), 8] = Module1.MakeBinary(ref argstrValue5).ToString();   // priority
													}
													else if (bln346 | bln15XT)
													{
														int argintParam178 = 13;
														Module1.ChanInfo[(int)Math.Round(intChan), 19] = Module1.ParaParse(ref CResponseCode, ref argintParam178); // number tag
														Module1.ChanInfo[(int)Math.Round(intChan), 20] = "OFF"; // alert color
														int argintParam179 = 15;
														Module1.ChanInfo[(int)Math.Round(intChan), 21] = ChgAlertCode(Module1.ParaParse(ref CResponseCode, ref argintParam179), strMDL); // alert pat
														int argintParam180 = 15;
														if (Module1.ParaParse(ref CResponseCode, ref argintParam180) != "0")
														{
															Module1.ChanInfo[(int)Math.Round(intChan), 20] = "RED";
														}
														int argintParam181 = 16;
														Module1.ChanInfo[(int)Math.Round(intChan), 22] = Module1.ParaParse(ref CResponseCode, ref argintParam181); // volume offset
														int argintParam182 = 4;
														string argstrValue6 = Module1.ParaParse(ref CResponseCode, ref argintParam182);
														Module1.ChanInfo[(int)Math.Round(intChan), 8] = Module1.MakeBinary(ref argstrValue6).ToString();   // priority
													}
													Module1.intChannelsFound += 1f;
													int argintParam183 = 8;
													intChannelIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref CResponseCode, ref argintParam183)));
												} // is there any memory left?
											}  // end channel loop
										}
										intGroup += 1;
										Module1.varSite[intSys, 0, 0, 10] = (Conversion.Val(Module1.varSite[intSys, 0, 0, 10]) + 1d).ToString();
										// grab the next group, if there is one
										int argintParam184 = 6;
										intTGIDGroupIndex = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref ResponseCode, ref argintParam184)));
									}  // end group loop
								} // end main tgid group if
							}
						}
					}
				}
				if (bAbortPressed)
				{
					intSystem = intSiteLimit;
				}
			}

			if ((int)chkDownloadCustomSettings.CheckState == 1 & !bAbortPressed) // download custom radio settings to memory
			{
				Module1.strCurOp = "Downloading scanner settings...";
				string argstrCMD16 = "PRI";
				Response = Module1.SendCMD(ref argstrCMD16);
				if (blnXT)
				{
					int argintParam186 = 1;
					Module1.RadioSetting[3] = Module1.ParaParse(ref Response, ref argintParam186); // mode
					int argintParam187 = 2;
					Module1.RadioSetting[89] = Module1.ParaParse(ref Response, ref argintParam187); // max chan
					int argintParam188 = 3;
					Module1.RadioSetting[93] = Module1.ParaParse(ref Response, ref argintParam188); // interval 
					DownloadDBC(strMDL);
				}
				else
				{
					Module1.RadioSetting[3] = Response;
					Module1.RadioSetting[89] = "100";
					Module1.RadioSetting[93] = "10";
				}
				// Download Service Search settings
				for (intChan = 1f; intChan <= 13f; intChan++)
				{
					Module1.strSS[(int)Math.Round(intChan), 5] = "."; // qk
					Module1.strSS[(int)Math.Round(intChan), 6] = "."; // startup key
					Module1.strSS[(int)Math.Round(intChan), 7] = 1.ToString(); // record out 
					if (intChan == 13f)
						intChan = 15f;
					string argstrCMD17 = "SSP," + intChan;
					Response = Module1.SendCMD(ref argstrCMD17);
					if (intChan == 15f)
						intChan = 13f;
					if (Response != "ERR")
					{
						int argintParam189 = 2;
						Module1.strSS[(int)Math.Round(intChan), 2] = Module1.ParaParse(ref Response, ref argintParam189);
						int argintParam190 = 3;
						Module1.strSS[(int)Math.Round(intChan), 3] = Module1.ParaParse(ref Response, ref argintParam190);
						int argintParam191 = 4;
						Module1.strSS[(int)Math.Round(intChan), 4] = Module1.ParaParse(ref Response, ref argintParam191);
						int argintParam192 = 5;
						Module1.strSS[(int)Math.Round(intChan), 8] = Module1.ParaParse(ref Response, ref argintParam192); // lockout
						int argintParam193 = 6;
						Module1.strSS[(int)Math.Round(intChan), 5] = Module1.ParaParse(ref Response, ref argintParam193); // quick key
						int argintParam194 = 7;
						Module1.strSS[(int)Math.Round(intChan), 6] = Module1.ParaParse(ref Response, ref argintParam194); // startup key
						if (blnXT == false)
						{
							int argintParam195 = 8;
							Module1.strSS[(int)Math.Round(intChan), 7] = Module1.ParaParse(ref Response, ref argintParam195); // record out
							Module1.strSSXT[(int)Math.Round(intChan), 1] = "1";
							Module1.strSSXT[(int)Math.Round(intChan), 2] = "1";
							Module1.strSSXT[(int)Math.Round(intChan), 3] = "0"; // p25 wait time
							Module1.strSSXT[(int)Math.Round(intChan), 4] = "NONE"; // num tag
						}
						else if (blnXT)
						{
							Module1.strSS[(int)Math.Round(intChan), 7] = "1"; // record out
							int argintParam196 = 10;
							string argstrValue7 = Module1.ParaParse(ref Response, ref argintParam196);
							Module1.strSSXT[(int)Math.Round(intChan), 1] = Module1.MakeBinary(ref argstrValue7).ToString(); // analog agc
							int argintParam197 = 11;
							string argstrValue8 = Module1.ParaParse(ref Response, ref argintParam197);
							Module1.strSSXT[(int)Math.Round(intChan), 2] = Module1.MakeBinary(ref argstrValue8).ToString(); // digital agc
							int argintParam198 = 12;
							int argintParam199 = 12;
							Module1.strSSXT[(int)Math.Round(intChan), 3] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam199)).ToString();  // p25 wait time
							int argintParam200 = 9;
							Module1.strSSXT[(int)Math.Round(intChan), 4] = Module1.ParaParse(ref Response, ref argintParam200); // num tag
						}
					}


				}
				string argstrCMD18 = "KBP";
				Response = Module1.SendCMD(ref argstrCMD18);
				int argintParam201 = 1;
				Module1.RadioSetting[4] = Module1.ParaParse(ref Response, ref argintParam201);
				if (blnXT == true)
				{
					int argintParam202 = 2;
					string argstrValue9 = Module1.ParaParse(ref Response, ref argintParam202);
					Module1.RadioSetting[104] = Module1.MakeBinary(ref argstrValue9).ToString(); // key lock
					int argintParam203 = 3;
					string argstrValue10 = Module1.ParaParse(ref Response, ref argintParam203);
					Module1.RadioSetting[105] = Module1.MakeBinary(ref argstrValue10).ToString(); // key safe
				}
				else
				{
					Module1.RadioSetting[104] = "0";
					Module1.RadioSetting[105] = "0";
				}
				// battery charge setting
				if (Bln396XT | bln346)
				{
					string argstrCMD19 = "BSV";
					Response = Module1.SendCMD(ref argstrCMD19);
					int argintParam204 = 1;
					int argintParam205 = 1;
					Module1.RadioSetting[86] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam205)).ToString();  // battery save on/off
					int argintParam206 = 2;
					int argintParam207 = 2;
					Module1.RadioSetting[107] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam207)).ToString(); // battery charge time
				}
				DownloadGDO(); // GPS settings
				DownloadSCN(blnXT); // lcd setting
				string argstrCMD20 = "OMS";
				strSIN = Module1.SendCMD(ref argstrCMD20);
				CommonWX();
				if (bln346 | bln15XT)
				{
					blnYeah = true;
				}
				else
				{
					blnYeah = false;
				}
				CommonToneOut(ref blnXT, ref blnYeah);
				int argintParam208 = 1;
				Module1.RadioSetting[5] = Module1.ParaParse(ref strSIN, ref argintParam208);
				int argintParam209 = 2;
				Module1.RadioSetting[6] = Module1.ParaParse(ref strSIN, ref argintParam209);
				int argintParam210 = 3;
				Module1.RadioSetting[22] = Module1.ParaParse(ref strSIN, ref argintParam210);
				int argintParam211 = 4;
				Module1.RadioSetting[23] = Module1.ParaParse(ref strSIN, ref argintParam211);
				string argstrCMD21 = "CLC";
				strSIN = Module1.SendCMD(ref argstrCMD21); // close call setting
				int argintParam212 = 1;
				Module1.RadioSetting[7] = Module1.ParaParse(ref strSIN, ref argintParam212); // close call mode
				int argintParam213 = 2;
				Module1.RadioSetting[8] = Module1.ParaParse(ref strSIN, ref argintParam213); // cc override
				int argintParam214 = 4;
				Module1.RadioSetting[13] = Module1.ParaParse(ref strSIN, ref argintParam214); // calert beep type
				int argintParam215 = 5;
				Module1.RadioSetting[15] = Module1.ParaParse(ref strSIN, ref argintParam215); // alert level
				int argintParam216 = 6;
				Module1.RadioSetting[11] = Module1.ParaParse(ref strSIN, ref argintParam216); // cc pause
				int argintParam217 = 7;
				Module1.RadioSetting[14] = Module1.ParaParse(ref strSIN, ref argintParam217); // cc bands
				int argintParam218 = 8;
				Module1.RadioSetting[10] = Module1.ParaParse(ref strSIN, ref argintParam218); // cc l/o hits with scan
				if (blnXT == true)
				{
					int argintParam219 = 11;
					Module1.RadioSetting[98] = Mod996.MakeItKosherNumTag(Module1.ParaParse(ref strSIN, ref argintParam219)); // number tag
					int argintParam220 = 12;
					ALT_COLOR = Module1.ParaParse(ref strSIN, ref argintParam220);
					int argintParam221 = 13;
					Alt_Pattern = Module1.ParaParse(ref strSIN, ref argintParam221);
					if (bln346 | bln15XT)
					{
						if (Alt_Pattern != "0")
						{
							ALT_COLOR = "RED";
						}
						else
						{
							ALT_COLOR = "OFF";
						}
					}
					Module1.RadioSetting[100] = ChgAlertCode(Alt_Pattern, strMDL);
					Module1.RadioSetting[99] = ALT_COLOR;
				}
				else
				{
					// make default setting
					Module1.RadioSetting[98] = "NONE";
					Module1.RadioSetting[99] = "OFF";
					Module1.RadioSetting[100] = "0";
				}
				// RadioSetting() = ParaParse(strSIN, 9) 'hold time cc hits with scan not implemented????
				int argintParam222 = 10;
				Module1.RadioSetting[9] = Module1.ParaParse(ref strSIN, ref argintParam222); // cc quick key
				string argstrCMD22 = "SCO";
				strSIN = Module1.SendCMD(ref argstrCMD22);
				int argintParam223 = 1;
				string argintStep = Module1.ParaParse(ref strSIN, ref argintParam223);
				Module1.RadioSetting[17] = Module1.RevStepLookup(ref argintStep); // search step
				int argintParam224 = 2;
				Module1.RadioSetting[18] = Module1.ParaParse(ref strSIN, ref argintParam224); // mod type
				int argintParam225 = 3;
				Module1.RadioSetting[33] = Module1.ParaParse(ref strSIN, ref argintParam225); // atten
				int argintParam226 = 4;
				Module1.RadioSetting[21] = Module1.ParaParse(ref strSIN, ref argintParam226); // delay
				int argintParam227 = 5;
				Module1.RadioSetting[40] = Module1.ParaParse(ref strSIN, ref argintParam227); // data skip
				int argintParam228 = 6;
				Module1.RadioSetting[24] = Module1.ParaParse(ref strSIN, ref argintParam228); // code search
				int argintParam229 = 7;
				Module1.RadioSetting[43] = Module1.ParaParse(ref strSIN, ref argintParam229); // pager screen
				int argintParam230 = 8;
				Module1.RadioSetting[41] = Module1.ParaParse(ref strSIN, ref argintParam230); // repeater find
				int argintParam231 = 11;
				Module1.RadioSetting[32] = Module1.ParaParse(ref strSIN, ref argintParam231); // max auto store
				if (blnXT == false)
				{
					int argintParam232 = 12;
					Module1.RadioSetting[42] = Module1.ParaParse(ref strSIN, ref argintParam232); // tape out mode
					Module1.RadioSetting[101] = "1"; // agc analog
					Module1.RadioSetting[102] = "1";  // agc digital
					Module1.RadioSetting[103] = "0"; // p25 wait time
				}
				else if (bln346)
				{
					Module1.RadioSetting[42] = "1"; // tape out mode
					Module1.RadioSetting[101] = "1"; // agc analog
					Module1.RadioSetting[102] = "1";  // agc digital
					Module1.RadioSetting[103] = "0"; // p25 wait time
				}
				else if (Bln396XT)
				{
					Module1.RadioSetting[42] = "1"; // tape out mode
					int argintParam233 = 13;
					Module1.RadioSetting[101] = Module1.ParaParse(ref strSIN, ref argintParam233); // agc analog
					int argintParam234 = 14;
					Module1.RadioSetting[102] = Module1.ParaParse(ref strSIN, ref argintParam234);  // agc digital
					int argintParam235 = 15;
					Module1.RadioSetting[103] = Module1.ParaParse(ref strSIN, ref argintParam235);  // p25 wait time
				}
				else if (Bln996XT)
				{
					int argintParam236 = 12;
					Module1.RadioSetting[42] = Module1.ParaParse(ref strSIN, ref argintParam236);  // tape out mode
					int argintParam237 = 13;
					Module1.RadioSetting[101] = Module1.ParaParse(ref strSIN, ref argintParam237); // agc analog
					int argintParam238 = 14;
					Module1.RadioSetting[102] = Module1.ParaParse(ref strSIN, ref argintParam238);  // agc digital
					int argintParam239 = 15;
					Module1.RadioSetting[103] = Module1.ParaParse(ref strSIN, ref argintParam239);  // p25 wait time
				}
				else if (bln15XT)
				{
					int argintParam240 = 12;
					Module1.RadioSetting[42] = Module1.ParaParse(ref strSIN, ref argintParam240);  // tape out mode
					Module1.RadioSetting[101] = "1"; // agc analog
					Module1.RadioSetting[102] = "1";  // agc digital
					Module1.RadioSetting[103] = "0"; // p25 wait time
				}
				// search key assignments

				string argstrCMD23 = "SHK";
				Response = Module1.SendCMD(ref argstrCMD23);
				if (Bln996 == false)
				{
					cnt = 3;
				}
				else
				{
					cnt = 6;
				}
				var loopTo1 = cnt;
				for (x = 1; x <= loopTo1; x++)
				{
					strBuff = Module1.ParaParse(ref Response, ref x);
					if (strBuff == "FRS/GMRS/MURS")
					{
						strBuff = "FRS/GMRS";
					}
					Module1.RadioSetting[33 + x] = strBuff;
				}
				lstSystems.Enabled = true;

				// AGC control - Not set at this level on the XT
				if (blnXT == false)
				{
					string argstrCMD24 = "AGV";
					Response = Module1.SendCMD(ref argstrCMD24);
					int argintParam241 = 1;
					int argintParam242 = 1;
					Module1.RadioSetting[25] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam242)).ToString(); // analog agc
					if (Bln996 == true)
					{
						int argintParam243 = 2;
						int argintParam244 = 2;
						Module1.RadioSetting[26] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam244)).ToString(); // digital agc
					}
					else
					{
						Module1.RadioSetting[26] = "0";
					} // always 0 for 15
				}
				else
				{
					Module1.RadioSetting[25] = 1.ToString();
					Module1.RadioSetting[26] = 1.ToString();
				}
				// Default state
				if (bln15XT | blnBC15)
				{
					string argstrCMD25 = "STT";
					Response = Module1.SendCMD(ref argstrCMD25);
					for (x = 0; x <= 67; x++)
					{
						if ((Response ?? "") == (Module1.varState[x, 0] ?? ""))
						{
							Module1.RadioSetting[109] = x.ToString();
							break;
						}
					}
				}
				// set BKL defaults

				if (blnBC15 | Bln996)
				{
					string argstrCMD26 = "AGS";
					CommonAGC(ref argstrCMD26); // advanced agc settings
					DownloadDUD();
					string argstrCMD27 = "BKL";
					strSIN = Module1.SendCMD(ref argstrCMD27); // backlight setting
					int argintParam245 = 1;
					Module1.RadioSetting[1] = Module1.ParaParse(ref strSIN, ref argintParam245);
					int argintParam246 = 2;
					Module1.RadioSetting[2] = Module1.ParaParse(ref strSIN, ref argintParam246);
					if (blnBC15)
					{
						Module1.RadioSetting[2] = "RED";
					}
					Module1.RadioSetting[95] = "2";
				}
				else if (Bln396XT)
				{
					// need custom command to download backlight
					string argstrCMD28 = "BLT";
					strSIN = Module1.SendCMD(ref argstrCMD28); // backlight setting
					int argintParam251 = 1;
					if (Module1.ParaParse(ref strSIN, ref argintParam251) != "ERR")
					{
						int argintParam247 = 1;
						Module1.RadioSetting[85] = Module1.ParaParse(ref strSIN, ref argintParam247); // bk mode
						int argintParam248 = 2;
						Module1.RadioSetting[2] = Module1.ParaParse(ref strSIN, ref argintParam248); // bk color
						int argintParam249 = 3;
						int argintParam250 = 3;
						Module1.RadioSetting[95] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam250)).ToString(); // bk dimmer
					}
					if (Bln325P2)
					{
						Module1.RadioSetting[2] = "RED";
					}
					// download AGC settings for 396xt
					string argstrCMD29 = "AGV";
					Response = Module1.SendCMD(ref argstrCMD29);
					strPad = Strings.Split(Response, ",");
					if (Information.UBound(strPad) == 6)
					{
						Module1.RadioSetting[87] = null;
						Module1.RadioSetting[87] += strPad[2] + ",";
						Module1.RadioSetting[87] += strPad[3] + ",";
						Module1.RadioSetting[87] += strPad[4] + ",";
						Module1.RadioSetting[87] += strPad[5] + ",";
						Module1.RadioSetting[87] += strPad[6];
					}
				}
				else if (bln346)
				{
					string argstrCMD30 = "BLT";
					strSIN = Module1.SendCMD(ref argstrCMD30);
					int argintParam255 = 1;
					if (Module1.ParaParse(ref strSIN, ref argintParam255) != "ERR")
					{
						int argintParam252 = 1;
						Module1.RadioSetting[85] = Module1.ParaParse(ref strSIN, ref argintParam252);
						Module1.RadioSetting[2] = "RED";
						int argintParam253 = 3;
						int argintParam254 = 3;
						Module1.RadioSetting[95] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam254)).ToString();
					}
					Module1.RadioSetting[87] = ",,,,";
				}
				else if (Bln996XT)
				{
					// need custom command to download backlight
					string argstrCMD31 = "BKL";
					strSIN = Module1.SendCMD(ref argstrCMD31); // backlight setting
					int argintParam258 = 1;
					if (Module1.ParaParse(ref strSIN, ref argintParam258) != "ERR")
					{
						int argintParam256 = 1;
						Module1.RadioSetting[1] = Module1.ParaParse(ref strSIN, ref argintParam256); // bk mode
						int argintParam257 = 2;
						Module1.RadioSetting[2] = Module1.ParaParse(ref strSIN, ref argintParam257); // bk color
					}
					else
					{
						Module1.sngErr += 1f;
						string argstrMsg9 = "Error downloading backlight setting";
						Mod996.GenLog(ref argstrMsg9);
					}
					// download AGC settings for 996xt
					string argstrCMD32 = "AGV";
					Response = Module1.SendCMD(ref argstrCMD32);
					strPad = Strings.Split(Response, ",");
					if (Information.UBound(strPad) == 6)
					{
						Module1.RadioSetting[87] = null;
						Module1.RadioSetting[87] += strPad[2] + ",";
						Module1.RadioSetting[87] += strPad[3] + ",";
						Module1.RadioSetting[87] += strPad[4] + ",";
						Module1.RadioSetting[87] += strPad[5] + ",";
						Module1.RadioSetting[87] += strPad[6];
					}
				}
				else if (bln15XT)
				{
					string argstrCMD33 = "BKL";
					strSIN = Module1.SendCMD(ref argstrCMD33); // backlight setting
					int argintParam260 = 1;
					if (Module1.ParaParse(ref strSIN, ref argintParam260) != "ERR")
					{
						int argintParam259 = 1;
						Module1.RadioSetting[1] = Module1.ParaParse(ref strSIN, ref argintParam259); // bk mode
					}
					Module1.RadioSetting[2] = "RED";
					Module1.RadioSetting[87] = ",,,,";
				}

				// broadcast screen settings
				x = 0;
				for (cnt = 0; cnt <= 19; cnt += 2)
				{
					x = x + 1;
					if (x == 10)
						x = 0;
					strCMD[0] = "BBS," + x;
					Response = Module1.SendCMD(ref strCMD[0]);
					int argintParam261 = 1;
					int argintParam262 = 1;
					Module1.RadioSetting[51 + cnt] = (Conversion.Val(Module1.ParaParse(ref Response, ref argintParam262)) / 10000d).ToString();
					int argintParam263 = 2;
					int argintParam264 = 2;
					Module1.RadioSetting[52 + cnt] = (Conversion.Val(Module1.ParaParse(ref Response, ref argintParam264)) / 10000d).ToString();
				}
				// GLOBAL FREQ LOCKOUT
				blnDone = false;

				Array.Clear(Module1.strSearchLockout, 0, Module1.strSearchLockout.Length);
				intChan = 0f;
				while (blnDone != true)
				{
					string argstrCMD34 = "GLF";
					strSIN = Module1.SendCMD(ref argstrCMD34);
					switch (strSIN ?? "")
					{
						case "-1":
							blnDone = true;
							break;
						case "ERR":
							blnDone = true;
							break;
						case "FAI":
							blnDone = true;
							break;
						default:
							intChan = intChan + 1f;

							Module1.strSearchLockout[(int)Math.Round(intChan)] = (Conversion.Val(strSIN) / 10000d).ToString();
							break;
					}
				}
				// Global IF Exchange
				if (Module1.strIFEX is Array)
				{
					Array.Clear(Module1.strIFEX, 0, Module1.strIFEX.Length);
				}
				if (blnXT)
				{
					Module1.strIFEX = new string[2001];
					Module1.strCurOp = "Downloading Global IF Exchange list...";
					intChan = 0f;
					string argstrCMD35 = "GIE";
					Response = Module1.SendCMD(ref argstrCMD35);
					while (Conversion.Val(Response) > 0d | intChan == 2000f)
					{
						if (Conversion.Val(Response) > 0d)
						{
							Module1.strIFEX[(int)Math.Round(intChan)] = (Conversion.Val(Response) / 10000d).ToString();
							intChan += 1f;
							string argstrCMD36 = "GIE";
							Response = Module1.SendCMD(ref argstrCMD36);
							if (Response == "ERR")
							{
								Module1.sngErr += 1f;
								string argstrMsg10 = "Error download global IF";
								Mod996.GenLog(ref argstrMsg10);
							}
						}
					}
					Array.Resize(ref Module1.strIFEX, (int)Math.Round(intChan + 100f + 1));
				}

			}


			// custom search ranges
			if ((int)chkDownloadCustomSearch.CheckState == 1 & !bAbortPressed)
			{
				string argstrCMD37 = "CSG";
				strCustSearchEnable = Module1.SendCMD(ref argstrCMD37);
				for (x = 0; x <= 9; x++)
				{
					intChan = x;
					string argstrCMD38 = "CSP," + x;
					strChan = Module1.SendCMD(ref argstrCMD38);
					if (x == 0)
						intChan = 10f;
					// this is written out instead of a loop to aid in debugging
					int argintParam265 = 1;
					Module1.CustSearch[(int)Math.Round(intChan), 0] = Module1.ParaParse(ref strChan, ref argintParam265); // name
					int argintParam266 = 2;
					int argintParam267 = 2;
					Module1.CustSearch[(int)Math.Round(intChan), 1] = (Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam267)) / 10000d).ToString(); // low limit
					int argintParam268 = 3;
					int argintParam269 = 3;
					Module1.CustSearch[(int)Math.Round(intChan), 2] = (Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam269)) / 10000d).ToString(); // high limit
					int argintParam270 = 4;
					string argintStep1 = Module1.ParaParse(ref strChan, ref argintParam270);
					Module1.CustSearch[(int)Math.Round(intChan), 3] = Module1.IndexSearchStep(ref argintStep1).ToString(); // search step
					int argintParam271 = 5;
					Module1.CustSearch[(int)Math.Round(intChan), 4] = Module1.ParaParse(ref strChan, ref argintParam271); // modulation
					int argintParam272 = 6;
					Module1.CustSearch[(int)Math.Round(intChan), 5] = Module1.ParaParse(ref strChan, ref argintParam272); // attenuation
					int argintParam273 = 7;
					Module1.CustSearch[(int)Math.Round(intChan), 6] = Module1.ParaParse(ref strChan, ref argintParam273); // delay time
					int argintParam274 = 8;
					Module1.CustSearch[(int)Math.Round(intChan), 7] = Module1.ParaParse(ref strChan, ref argintParam274); // data skip
					string argintBit = Conversion.Val(Strings.Mid(strCustSearchEnable, x + 1, 1)).ToString();
					Module1.CustSearch[x + 1, 8] = BinaryFlip(ref argintBit).ToString(); // enabled/disabled
					int argintParam275 = 9;
					Module1.CustSearch[(int)Math.Round(intChan), 9] = Module1.ParaParse(ref strChan, ref argintParam275); // hold time
					int argintParam276 = 10;
					Module1.CustSearch[(int)Math.Round(intChan), 15] = Module1.ParaParse(ref strChan, ref argintParam276); // l/o
					int argintParam277 = 11;
					Module1.CustSearch[(int)Math.Round(intChan), 10] = Module1.ParaParse(ref strChan, ref argintParam277); // c-ch only

					int argintParam278 = 14;
					Module1.CustSearch[(int)Math.Round(intChan), 12] = Module1.ParaParse(ref strChan, ref argintParam278); // quickkey
					int argintParam279 = 15;
					Module1.CustSearch[(int)Math.Round(intChan), 13] = Module1.ParaParse(ref strChan, ref argintParam279); // startup key
					Module1.CustSearch[(int)Math.Round(intChan), 16] = "";
					if (blnXT == false)
					{
						int argintParam280 = 16;
						string argstrValue11 = Module1.ParaParse(ref strChan, ref argintParam280);
						Module1.CustSearch[(int)Math.Round(intChan), 14] = Module1.MakeBinary(ref argstrValue11).ToString(); // tape out
						Module1.CustSearch[(int)Math.Round(intChan), 11] = "NONE";
						Module1.CustSearch[(int)Math.Round(intChan), 16] = "110000";
					}
					else if (Bln396XT == true)
					{
						Module1.CustSearch[(int)Math.Round(intChan), 14] = "1"; // tapeout
						int argintParam281 = 17;
						Module1.CustSearch[(int)Math.Round(intChan), 11] = Mod996.MakeItKosherNumTag(Module1.ParaParse(ref strChan, ref argintParam281)); // num tag
						int argintParam282 = 18;
						string argstrValue12 = Module1.ParaParse(ref strChan, ref argintParam282);
						Module1.CustSearch[(int)Math.Round(intChan), 16] = Module1.MakeBinary(ref argstrValue12).ToString(); // agc analog
						int argintParam283 = 19;
						string argstrValue13 = Module1.ParaParse(ref strChan, ref argintParam283);
						Module1.CustSearch[(int)Math.Round(intChan), 16] = (Module1.CustSearch[(int)Math.Round(intChan), 16] + (double)Module1.MakeBinary(ref argstrValue13)).ToString(); // agc digital
						int argintParam284 = 20;
						Module1.CustSearch[(int)Math.Round(intChan), 16] += Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam284)).ToString("0000"); // p25 wait time
					}
					else if (bln346 == true)
					{
						Module1.CustSearch[(int)Math.Round(intChan), 14] = "1"; // tapeout
						int argintParam285 = 17;
						Module1.CustSearch[(int)Math.Round(intChan), 11] = Mod996.MakeItKosherNumTag(Module1.ParaParse(ref strChan, ref argintParam285));
						Module1.CustSearch[(int)Math.Round(intChan), 16] = "110000";
					}
					else if (Bln996XT)
					{
						int argintParam286 = 16;
						string argstrValue14 = Module1.ParaParse(ref strChan, ref argintParam286);
						Module1.CustSearch[(int)Math.Round(intChan), 14] = Module1.MakeBinary(ref argstrValue14).ToString(); // tape out
						int argintParam287 = 17;
						Module1.CustSearch[(int)Math.Round(intChan), 11] = Mod996.MakeItKosherNumTag(Module1.ParaParse(ref strChan, ref argintParam287)); // num tag
						int argintParam288 = 18;
						string argstrValue15 = Module1.ParaParse(ref strChan, ref argintParam288);
						Module1.CustSearch[(int)Math.Round(intChan), 16] = Module1.MakeBinary(ref argstrValue15).ToString(); // agc analog
						int argintParam289 = 19;
						string argstrValue16 = Module1.ParaParse(ref strChan, ref argintParam289);
						Module1.CustSearch[(int)Math.Round(intChan), 16] = (Module1.CustSearch[(int)Math.Round(intChan), 16] + (double)Module1.MakeBinary(ref argstrValue16)).ToString(); // agc digital
						int argintParam290 = 20;
						Module1.CustSearch[(int)Math.Round(intChan), 16] += Conversion.Val(Module1.ParaParse(ref strChan, ref argintParam290)).ToString("0000"); // p25 wait time
					}
					else if (bln15XT)
					{
						int argintParam291 = 16;
						string argstrValue17 = Module1.ParaParse(ref strChan, ref argintParam291);
						Module1.CustSearch[(int)Math.Round(intChan), 14] = Module1.MakeBinary(ref argstrValue17).ToString(); // tape out
						int argintParam292 = 17;
						Module1.CustSearch[(int)Math.Round(intChan), 11] = Mod996.MakeItKosherNumTag(Module1.ParaParse(ref strChan, ref argintParam292));
						Module1.CustSearch[(int)Math.Round(intChan), 16] = "110000";
					}
				}
				if (blnXT) // if its an xt scanner, download the custom search band plan settings
				{
					DownloadCBP();
				}
			}
			if ((int)chkSysQK.CheckState == 1)
				DownloadQSL(); // download system quick key status
			Enabled = true;

			if (!bAbortPressed)
			{
				Module1.strCurOp = "Finished downloading systems. Click on 'Close' to continue";
			}
			else
			{
				Module1.strCurOp = "Download aborted";
			}
			string argstrCMD39 = "EPG";
			ResponseCode = Module1.SendCMD(ref argstrCMD39);
			CheckResume();
			SetFinishGraphic();
			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
				My.MyProject.Forms.Form1.msc.Close();
			My.MyProject.Forms.lblSiteNote.SetFormCaption();
			if (Visible == true)
			{
				cmdClose.Focus();
			}
			else
			{
				{
					var withBlock = My.MyProject.Forms.lblSiteNote;
					withBlock.DrawSystemTree();
					if (Module1.sngErr == 0f)
					{
						string argintMessage = "Download complete with no errors";
						withBlock.DispStat(ref argintMessage);
					}
					else
					{
						string argintMessage1 = "Errors during download";
						withBlock.DispStat(ref argintMessage1);
						Visible = true;
					}
				}
			}
			bAbortPressed = false;
			cmdAbortDownload.Enabled = false;
			return;
		criticerror:
			;

			lblOp.Text = "ERROR " + Information.Err().Number + " " + Information.Err().Description;
			Module1.strLog += Information.Err().Description;
			Enabled = true;
			int argintCode = Information.Err().Number;
			Module1.ErrorHandler(ref argintCode, ref Module1.strLog);
			Information.Err().Number = argintCode;
		}
		public void SetFinishGraphic()
		{
			if (lblErr.Text == "0")
			{
				string argstrMode = "D";
				Module1.IOGraphic(ref argstrMode);
			}

		}
		public int BinaryFlip(ref string intBit)
		{
			int BinaryFlipRet = default;
			// inverts digit

			if (Conversion.Val(intBit) == 0d)
			{

				BinaryFlipRet = 1;
			}
			else
			{

				BinaryFlipRet = 0;
			}

			return BinaryFlipRet;
		}



		public void ShowComSettings()
		{
			// displays current com port settings
			cmdSetupCom.Text = "COM" + Module1.RadioSetting[44] + " " + Module1.RadioSetting[45] + "...";
			My.MyProject.Forms.frmCtlSetup.lblComSetting.Text = "COM:" + Module1.RadioSetting[44] + "SPEED: " + Module1.RadioSetting[45];
		}
		public string MakeItKosher(ref string strItem)
		{
			string MakeItKosherRet = default;
			string strKosher, strChar;
			int intCharPos;
			// cleans up a name for a group/system so it can be accepted

			strItem = Strings.Trim(strItem);
			strKosher = "";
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







		public void cmdQueueSystems_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo CriticalError' at character 170628


							Input:
							On Error GoTo CriticalError

							 */
			var strCMD = new string[6];
			string strChanName, strName, strQK, strModMode;
			string Response;
			float dblFreq;
			int intPri;
			int intAlert;
			string ResponseCode;
			int intSIH, intPos, i, intSin;
			var blnLastSys = default(bool);
			string strSIN;
			var intSys = default(int);
			int best_j, j, intParam;
			var best_value = new string[2];

			// check we aren't already in remote control mode
			if (Module1.RemoteMode() == true)
			{
				lblOp.Text = "Cannot queue systems while in remote control mode.";
				return;
			}

			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
				My.MyProject.Forms.Form1.msc.Close();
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
			My.MyProject.Forms.Form1.msc.PortName = "COM" + Module1.RadioSetting[44];
			My.MyProject.Forms.Form1.msc.BaudRate = Conversions.ToInteger(Module1.RadioSetting[45]);
			// check com port settings
			if (Module1.COMPortExists() == false)
			{
				return;
			}
			if (My.MyProject.Forms.Form1.msc.IsOpen == false)
				My.MyProject.Forms.Form1.msc.Open();

			if (Visible == true)
			{
				string argstrCMD = "EPG";
				ResponseCode = Module1.SendCMD(ref argstrCMD);
				string argstrCMD1 = "PRG";
				ResponseCode = Module1.SendCMD(ref argstrCMD1);
			}

			string argstrCMD2 = "MDL";
			ResponseCode = Module1.SendCMD(ref argstrCMD2);
			if (ResponseCode == "BC246T" | ResponseCode == "UBC246T" | ResponseCode == "SC230" | ResponseCode == "USC230")
			{
				intPos = 11;
			}
			else
			{
				intPos = 13;
			}
			Module1.DisableCCO(ResponseCode, true);

			// begin download
			lstSystems.Items.Clear();
			// clear list array
			Array.Clear(Module1.lstArray, 0, Module1.lstArray.Length);
			string argstrCMD3 = "SIH";
			intSIH = (int)Math.Round(Conversion.Val(Module1.SendCMD(ref argstrCMD3)));
			intSin = intSIH;
			if (intSIH == -1)
			{
				// no systems loaded in radio
				if (Visible == true)
					Interaction.MsgBox("No systems can be found in scanner.");
				blnLastSys = true;
			}
			else
			{
				while (blnLastSys != true)
				{
					// start system loop
					if (intSin == -1 | intSys > 1 & intSin == 0)
					{
						// no more sites to download
						blnLastSys = true;
					}
					else
					{
						Module1.strCurOp = "Reading system list...";
						// download basic site paramaters
						string argstrCMD4 = "SIN," + intSin;
						strSIN = Module1.SendCMD(ref argstrCMD4);
						Module1.lstArray[intSys, 0] = intSin.ToString();
						int argintParam = 1;
						int argintParam1 = 2;
						Module1.lstArray[intSys, 1] = "[" + Module1.ParaParse(ref strSIN, ref argintParam) + "] " + Module1.ParaParse(ref strSIN, ref argintParam1);
						// log the memory entry for the site after this
						intSin = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strSIN, ref intPos)));
						if (intSin == -1)
							blnLastSys = true;
						intSys = intSys + 1;
					}
				}
			}
			intSys = intSys - 1;
			if (AutoSortSystemListToolStripMenuItem.Checked)
			{
				// sort the system list
				var loopTo = intSys;
				for (i = 0; i <= loopTo; i++)
				{
					best_value[0] = Module1.lstArray[i, 0];
					best_value[1] = Module1.lstArray[i, 1];
					best_j = i;
					var loopTo1 = intSys;
					for (j = i + 1; j <= loopTo1; j++)
					{
						if (Operators.CompareString(Module1.lstArray[j, 1], best_value[1], false) < 0)
						{
							best_value[0] = Module1.lstArray[j, 0];
							best_value[1] = Module1.lstArray[j, 1];
							best_j = j;
						}
					}
					for (intParam = 0; intParam <= 1; intParam++)
					{
						Module1.lstArray[best_j, intParam] = Module1.lstArray[i, intParam];
						Module1.lstArray[i, intParam] = best_value[intParam];
					}
				}
			}
			var loopTo2 = intSys;
			for (intSin = 0; intSin <= loopTo2; intSin++)
				lstSystems.Items.Add(Module1.lstArray[intSin, 1]);
			if (Visible == true)
			{
				blnQueue = true;
				Module1.strCurOp = "";
				string argstrCMD5 = "EPG";
				Module1.SendCMD(ref argstrCMD5);
				CheckResume();
				cmdChkAllSys_Click(cmdChkAllSys, new EventArgs());
			}
			My.MyProject.Forms.Form1.msc.Close();

			SetFinishGraphic();
			lstSystems.Enabled = true;

			return;
		CriticalError:
			;

			string argstrMode = "F";
			Module1.IOGraphic(ref argstrMode);
			lblOp.Text = "QUEUE ERROR " + Information.Err().Number;
			if (My.MyProject.Forms.Form1.msc.IsOpen)
				My.MyProject.Forms.Form1.msc.Close();
			Interaction.MsgBox("Critical Comms Error detected, confirm you have selected a valid COM Port and that is not used by any other application.");
			return;


		}



		// UPGRADE_WARNING: Form event frmCommsDownload.Activate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void frmCommsDownload_Activated(object eventSender, EventArgs eventArgs)
		{
			ShowComSettings();

			lstSystems.Enabled = true;
			LoadPrefs();
		}

		private void frmCommsDownload_Load(object eventSender, EventArgs eventArgs)
		{
			ShowComSettings();
			LoadPrefs();
			lstSystems.Items.Clear();
		}

		// UPGRADE_NOTE: Form_Terminate was upgraded to Form_Terminate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		// UPGRADE_WARNING: frmCommsDownload event Form.Terminate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void Form_Terminate_Renamed()
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}

		private void frmCommsDownload_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}

		private void msc_OnComm()
		{
			// If chkLinux.CheckState = 0 Then strCommchar = strCommchar & Form1.msc.ReadByte
			Interaction.MsgBox("does this get executed?:");
		}

		public void DownloadSCN(bool blnXT)
		{
			string strSIN;
			string argstrCMD = "SCN";
			strSIN = Module1.SendCMD(ref argstrCMD);
			if (!blnXT)
			{
				int argintParam = 2;
				int argintParam1 = 2;
				Module1.RadioSetting[30] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam1)).ToString();
				int argintParam2 = 1;
				int argintParam3 = 1;
				Module1.RadioSetting[28] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam3)).ToString();
				Module1.RadioSetting[96] = "0";
				Module1.RadioSetting[97] = "0";
				Module1.RadioSetting[106] = "0";
			}
			else
			{
				int argintParam4 = 1;
				int argintParam5 = 1;
				Module1.RadioSetting[28] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam5)).ToString();
				int argintParam6 = 3;
				string argstrValue = Module1.ParaParse(ref strSIN, ref argintParam6);
				Module1.RadioSetting[96] = Module1.MakeBinary(ref argstrValue).ToString();  // control ch logging
				int argintParam7 = 4;
				string argstrValue1 = Module1.ParaParse(ref strSIN, ref argintParam7);
				Module1.RadioSetting[97] = Module1.MakeBinary(ref argstrValue1).ToString();     // global att
				int argintParam8 = 6;
				string argstrValue2 = Module1.ParaParse(ref strSIN, ref argintParam8);
				Module1.RadioSetting[106] = Module1.MakeBinary(ref argstrValue2).ToString();  // p25 lowpass filter
				int localMakeBinary() { int argintParam3 = 7; string argstrValue = Module1.ParaParse(ref strSIN, ref argintParam3); var ret = Module1.MakeBinary(ref argstrValue); return ret; }

				int localMakeBinary1() { int argintParam4 = 7; string argstrValue1 = Module1.ParaParse(ref strSIN, ref argintParam4); var ret = Module1.MakeBinary(ref argstrValue1); return ret; }

				Module1.RadioSetting[108] = localMakeBinary1().ToString();
			} // unit id on/off
			string argstrCMD1 = "CNT";
			strSIN = Module1.SendCMD(ref argstrCMD1);
			int argintParam9 = 1;
			int argintParam10 = 1;
			Module1.RadioSetting[29] = Conversion.Val(Module1.ParaParse(ref strSIN, ref argintParam10)).ToString();
		}
		public void DownloadCBP()
		{
			// Downloads custom search MOT Band Plan Settings
			int Srch_Index;
			for (Srch_Index = 0; Srch_Index <= 9; Srch_Index++)
			{
				string argstrCMD = "CBP," + Strings.Trim(Conversion.Str(Srch_Index));
				Module1.CBPData[Srch_Index] = Module1.SendCMD(ref argstrCMD);

				if (Module1.blnDebug)
				{
					Console.WriteLine("frmCommsDownload:DownloadCBP:" + Module1.CBPData[Srch_Index]);

				}
			}
		}
		public void DownloadGDO()
		{
			// GPS settings
			string Response;
			string argstrCMD = "GDO";
			Response = Module1.SendCMD(ref argstrCMD);
			int argintParam = 1;
			Module1.RadioSetting[46] = Module1.ParaParse(ref Response, ref argintParam); // disp mode
			int argintParam1 = 2;
			Module1.RadioSetting[47] = Module1.ParaParse(ref Response, ref argintParam1); // metric system
			int argintParam2 = 3;
			Module1.RadioSetting[48] = Module1.ParaParse(ref Response, ref argintParam2); // 24 hour format
			int argintParam3 = 5;
			Module1.RadioSetting[49] = Module1.ParaParse(ref Response, ref argintParam3); // dms
			int argintParam4 = 4;
			Module1.RadioSetting[50] = Module1.ParaParse(ref Response, ref argintParam4); // time zone
		}
		public void DownloadDUD()
		{
			string Response;
			// lcd upside download setting

			string argstrCMD = "DUD";
			Response = Module1.SendCMD(ref argstrCMD);

			int argintParam = 1;
			int argintParam1 = 1;
			Module1.RadioSetting[31] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam1)).ToString();
		}
		public void CommonWX()
		{
			// download weather settings
			string Response;

			var strBuff1 = new string[46];
			int cnt, cnt1;
			var intPos = default(int);

			string argstrCMD = "WXS";
			Response = Module1.SendCMD(ref argstrCMD); // get weather settings
			if (Strings.Len(Response) > 4)
			{

				int argintParam = 1;
				int argintParam1 = 1;
				Module1.RadioSetting[73] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam1)).ToString();

				int argintParam2 = 3;
				strBuff1[0] = Module1.ParaParse(ref Response, ref argintParam2);

				int argintParam3 = 2;
				strBuff1[1] = Module1.ParaParse(ref Response, ref argintParam3);
				if (Strings.Len(Response) > 5)
				{
					int argintParam4 = 4;
					int argintParam5 = 4;
					strBuff1[2] = Conversion.Val(Module1.ParaParse(ref Response, ref argintParam5)).ToString(); // record out
				}
				else
				{
					strBuff1[2] = "1";

				}
				Module1.RadioSetting[71] = Strings.Join(strBuff1, "\t");
				// same settings
			}
			Array.Clear(strBuff1, 0, strBuff1.Length);
			for (cnt = 1; cnt <= 5; cnt++)
			{

				string argstrCMD1 = "SGP," + cnt;
				Response = Module1.SendCMD(ref argstrCMD1);
				for (cnt1 = 1; cnt1 <= 9; cnt1++)
				{

					strBuff1[intPos] = Module1.ParaParse(ref Response, ref cnt1);
					intPos = intPos + 1;
				}
			}
			Module1.RadioSetting[72] = Strings.Join(strBuff1, "\t");
		}
		public void DownloadQGL(ref int intIndex, ref int intSys)
		{
			// download quick keys from a 396
			string strQGL, strBuff;
			int cnt;
			string strBuff1;

			strQGL = "";
			string argstrCMD = "QGL," + intIndex;
			strBuff = Module1.SendCMD(ref argstrCMD);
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
						strQGL = strQGL + "0";
					}
				}
			}
			else // invalid data download, assume all on
			{
				strQGL = "111111111";
			}

			Module1.varSite[intSys, 0, 0, 8] = strQGL;
		}

		private void lblErr_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmConsole.Visible = true;
		}

		public void mnuAbort_Click(object eventSender, EventArgs eventArgs)
		{
			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
				My.MyProject.Forms.Form1.msc.Close();
			Interaction.MsgBox("Aborted operation");
			if (Visible == true)
				Enabled = true;
			if (My.MyProject.Forms.Form1.Visible == true)
				My.MyProject.Forms.Form1.Enabled = true;
		}

		public void mnuCopyLog_Click(object eventSender, EventArgs eventArgs)
		{
			if (string.IsNullOrEmpty(Module1.strLog))
			{
				Interaction.MsgBox("Nothing to copy.");
				return;
			}
			My.MyProject.Computer.Clipboard.Clear();

			My.MyProject.Computer.Clipboard.SetText(Module1.strLog);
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
		public void ToneDL396()
		{
			if (Module1.blnDebug == false)
				;
			// download ToneOut settings
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 186079


							Input:
							On Error GoTo criticerror

							 */
			var strBuff0 = new string[46];
			var strBuff1 = new string[46];
			var strbuff2 = new string[46];
			var strbuff3 = new string[46];
			var strBuff4 = new string[46];
			var strBuff5 = new string[46];
			var strBuff6 = new string[46];
			string strName;
			int lngTone1, intAlertTone, intAlertLevel, lngTone2;
			int lngFreq, intRecord, cnt;
			string strDelay, Response;
			int cnt1, intToneIndex;
			string strCMD;

			for (cnt = 0; cnt <= 9; cnt++)
			{
				intToneIndex = cnt + 1;
				if (intToneIndex == 10)
					intToneIndex = 0;

				string argstrCMD = "TON," + intToneIndex;
				Response = Module1.SendCMD(ref argstrCMD);
				// name
				int argintParam = 2;
				strBuff0[cnt] = Module1.ParaParse(ref Response, ref argintParam);
				// frequency
				int argintParam1 = 3;
				string arginputfreq = (Conversion.Val(Module1.ParaParse(ref Response, ref argintParam1)) / 10000d).ToString();
				strBuff1[cnt] = Module1.MakeItKosherFreqSilent(ref arginputfreq);
				// delay time
				int argintParam2 = 6;
				strbuff2[cnt] = Module1.ParaParse(ref Response, ref argintParam2);
				// alert tone type
				int argintParam3 = 7;
				strbuff3[cnt] = Module1.ParaParse(ref Response, ref argintParam3);
				// alert tone level
				int argintParam4 = 8;
				strBuff4[cnt] = Module1.ParaParse(ref Response, ref argintParam4);
				// tone a hrmmm
				int argintParam5 = 9;
				strBuff5[cnt * 2] = (Conversion.Val(Module1.ParaParse(ref Response, ref argintParam5)) / 10d).ToString();
				// tone b
				int argintParam6 = 11;
				strBuff5[cnt * 2 + 1] = (Conversion.Val(Module1.ParaParse(ref Response, ref argintParam6)) / 10d).ToString();
			}

			// save the new settings to memory
			Module1.RadioSetting[74] = Strings.Join(strBuff0, "\t"); // name
			Module1.RadioSetting[75] = Strings.Join(strBuff1, "\t"); // freq
			Module1.RadioSetting[76] = Strings.Join(strBuff5, "\t"); // tones
			Module1.RadioSetting[77] = Strings.Join(strbuff3, "\t"); // alert tone
			Module1.RadioSetting[78] = Strings.Join(strBuff4, "\t"); // alert tone level
			Module1.RadioSetting[79] = Strings.Join(strbuff2, "\t"); // delay time
			Module1.RadioSetting[80] = Strings.Join(strBuff6, "\t"); // delay on/off
			return;
		criticerror:
			;

			Interaction.MsgBox("Critical error processing fire tone outs. Fire tone outs will not be imported.");
			return;
		}
		public void GenFileName(ref string strMDL)
		{
			// generates default file name if there is none
			if (string.IsNullOrEmpty(Module1.strCurrFile))
			{

				Module1.strCurrFile = strMDL + " " + Strings.Format(DateTime.Now, "d") + ".996";
				Module1.strCurrFile = Strings.Replace(Module1.strCurrFile, "/", "-");
				My.MyProject.Forms.lblSiteNote.SetFormCaption();
			}
		}
		public void SetSiteType(ref int intSys, ref int intSite, ref string strSIF)
		{
			string strBuff;
			// Sets the site type when downloading from a 346/396XT
			if (Module1.blnDebug == false)
				;

#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticfail' at character 189997


							Input:
							On Error GoTo criticfail

							 */
			int argintParam = 23;
			strBuff = Module1.ParaParse(ref strSIF, ref argintParam); // record motorola type standard/split/custom or null?
			if (string.IsNullOrEmpty(strBuff))
			{

				int argintParam1 = 24;
				strBuff = Module1.ParaParse(ref strSIF, ref argintParam1);
			}
			if (Module1.varSite[intSys, 0, 0, 3] == "2") // Motorola type I
			{
				if (strBuff == "STD") // standard mot 1
				{
					Module1.varSite[intSys, intSite, 0, 9] = "7";
				}
				else if (strBuff == "SPL")  // splinter mot 1
				{
					Module1.varSite[intSys, intSite, 0, 9] = "8";
				}
				else if (strBuff == "CUSTOM")
				{
					Module1.varSite[intSys, intSite, 0, 9] = "16";
				}
				else // huh??
				{
					Interaction.MsgBox("Error, cannot set site type, please report this bug.");
					Module1.varSite[intSys, intSite, 0, 9] = "7";
				}
			}
			else if (Module1.varSite[intSys, 0, 0, 3] == "3")  // motorola type 2
			{

				if (strBuff == "STD") // standard mot 2
				{
					Module1.varSite[intSys, intSite, 0, 9] = "1";
				}
				else if (strBuff == "SPL")  // splinter mot 2
				{
					Module1.varSite[intSys, intSite, 0, 9] = "2";
				}
				else // custom site
				{
					Module1.varSite[intSys, intSite, 0, 9] = "13";
				}
			}
			else if (Module1.varSite[intSys, 0, 0, 3] == "4")  // EDACS Narrow/Wide
			{

				int argintParam2 = 24;
				strBuff = Module1.ParaParse(ref strSIF, ref argintParam2);
				if (strBuff == "NARROW")
				{
					Module1.varSite[intSys, intSite, 0, 9] = "9";
				}
				else
				{
					Module1.varSite[intSys, intSite, 0, 9] = "10";
				}
			}
			else if (Module1.varSite[intSys, 0, 0, 3] == "5")  // EDACS SCAT
			{
				Module1.varSite[intSys, intSite, 0, 9] = "11";
			}
			else if (Module1.varSite[intSys, 0, 0, 3] == "6")  // LTR
			{
				Module1.varSite[intSys, intSite, 0, 9] = "12";
			}
			else if (Module1.varSite[intSys, 0, 0, 3] == "7")  // P25 Standard
			{
				Module1.varSite[intSys, intSite, 0, 9] = "14";
			}
			else if (Module1.varSite[intSys, 0, 0, 3] == "8")  // P25 on freq
			{
				Module1.varSite[intSys, intSite, 0, 9] = "15";
			}
			return;
		criticfail:
			;

			Module1.sngErr = Module1.sngErr + 1f;
			string argstrMsg = "Fault at SetSiteType, see log";
			Mod996.GenLog(ref argstrMsg);
			Module1.strLog = Module1.strLog + intSys + " " + Module1.varSite[intSys, 0, 0, 3] + " " + strSIF + '\r';
		}
		public void CommonABP(int intSysNum, int intSite, int intSiteIndex)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 193103


							Input:
							On Error Resume Next

							 */
			string strABP = null;
			int intABP = 0;
			var strFreq = new string[16];
			var strSpacing = new string[16];
			string[] strBuff;
			string argstrCMD = "ABP," + intSiteIndex;
			strABP = Module1.SendCMD(ref argstrCMD);
			strBuff = Strings.Split(strABP, ",");
			if (Information.UBound(strBuff) == 31) // assuming there wasnt an error proceed
			{
				for (intABP = 0; intABP <= 31; intABP += 2)
				{
					bool argToInteger = false;
					bool argToInteger1 = false;
					strFreq[(int)Math.Round(intABP / 2d)] = (Module1.HexToDec(ref strBuff[intABP], ToInteger: ref argToInteger1) / 1000000d * 5d).ToString();   // frequency
					bool argToInteger2 = false;
					bool argToInteger3 = false;
					strSpacing[(int)Math.Round(intABP / 2d)] = (Module1.HexToDec(ref strBuff[intABP + 1], ToInteger: ref argToInteger3) / 1000d * 125d).ToString();
				}
				Module1.varSite[intSysNum, intSite, 0, 30] = Strings.Join(strFreq, ",");
				Module1.varSite[intSysNum, intSite, 0, 31] = Strings.Join(strSpacing, ",");
			}
			else
			{
				Module1.sngErr += 1f;
				Module1.strCurOp = "Invalid response from APCO bandplan";
				Mod996.GenLog(ref Module1.strCurOp);
				Module1.strLog = Module1.strLog + "ERROR: INVALID APCO BANDPLAN";
			}
		}
		public string ChgAlertCode(string ALT_PATTERN, string strMdl)
		{
			string ChgAlertCodeRet = default;
			ChgAlertCodeRet = ALT_PATTERN;
			// Takes a 346XT alert pattern mode and converts it to a color XT alert pattern mode to 
			// because the codes are different across scanners
			if (strMdl == "BC346XT" | strMdl == "BCT15X" | strMdl == "BC346XTC")
			{
				switch (ALT_PATTERN ?? "")
				{
					case "1":
						ChgAlertCodeRet = "0";
						break;

					case "2":
						ChgAlertCodeRet = "1";
						break;
					case "3":
						ChgAlertCodeRet = "2";
						break;
				}
			}

			return ChgAlertCodeRet;
		}
		public void DownloadDBC(string strMDL)
		{
			// Download the master band plan from the scanner
			int cnt, Band;
			bool blnSkip;
			string strBuff;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 195380


							Input:
							On Error Resume Next

							 */
			if (strMDL != "BC346XT" & strMDL != "BC346XTC")  // 396XT etc
			{
				for (Band = 0; Band <= 30; Band++)
				{
					string argstrCMD = "DBC," + (Band + 1).ToString();
					strBuff = Module1.SendCMD(ref argstrCMD);

					if (strBuff != "ERR" & strBuff != "-1")
					{
						// set modulation
						int argintParam = 2;
						Module1.BandSet[Band, 1] = Module1.ParaParse(ref strBuff, ref argintParam);
						int argintParam1 = 1;
						Module1.BandSet[Band, 0] = Module1.ParaParse(ref strBuff, ref argintParam1); // step
					}
				}
			}
			else          // for 346XT only
			{
				for (cnt = 0; cnt <= 30; cnt++)
				{
					blnSkip = false;
					Band = cnt;
					if (cnt == 18 | cnt == 19 | cnt == 25 | cnt == 26)
					{
						blnSkip = true; // these bands are unsupported
					}
					if (cnt >= 20 & cnt <= 24)
					{
						Band = cnt - 2;
					}
					if (cnt >= 27)
					{
						Band = cnt - 4;
					}
					if (!blnSkip)
					{
						string argstrCMD1 = "DBC," + (Band + 1).ToString();
						strBuff = Module1.SendCMD(ref argstrCMD1);
						if (strBuff != "ERR" & strBuff != "-1")
						{
							// set modulation
							int argintParam2 = 2;
							Module1.BandSet[cnt, 1] = Module1.ParaParse(ref strBuff, ref argintParam2);
							int argintParam3 = 1;
							Module1.BandSet[cnt, 0] = Module1.ParaParse(ref strBuff, ref argintParam3); // step
						}
					}
				}
			}
		}

		private void AutoSortSystemListToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// sort by QK
			object ThisMenu;
			ThisMenu = AutoSortSystemListToolStripMenuItem;
			if (Conversions.ToBoolean(((dynamic)ThisMenu).Checked))
			{
				((dynamic)ThisMenu).@checked = false;
			}
			else
			{
				((dynamic)ThisMenu).Checked = true;
			}
			Interaction.SaveSetting("FreeSCAN", "Settings", "SortDL", ((int)AutoSortSystemListToolStripMenuItem.CheckState).ToString());
		}
		public int GetStateIndex(string strState)
		{
			int GetStateIndexRet = default;
			// Takes a state index from the scanner such as AZ and returns
			// an index to the variable varState
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 197848


							Input:
							On Error Resume Next

							 */
			int x, StateSel;
			StateSel = 0;
			for (x = 0; x <= 66; x++)
			{
				if ((strState ?? "") == (Module1.varState[x, 0] ?? ""))
				{
					StateSel = x;
					break;
				}
			}
			GetStateIndexRet = StateSel;
			return GetStateIndexRet;
		}
		public void DownloadGLI(string SysID, string SysIndex)
		{
			// Downloads all the TGID lockouts
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo GLiError' at character 198331


							Input:
							On Error GoTo GLiError

							 */
			string sBuff = null;
			string sTGID = null;
			int iSanityChk = 0;

			do
			{
				iSanityChk += 1;
				string argstrCMD = "GLI," + SysIndex;
				sBuff = Module1.SendCMD(ref argstrCMD);
				if (sBuff != "-1" & Strings.Len(sBuff) != 0)
				{
					Module1.InsertGliDX(SysID, sBuff);
				}
			}
			while (!(sBuff == "-1" | !Information.IsNumeric(sBuff) | iSanityChk > 500));

			if (iSanityChk > 500)
			{
				Module1.sngErr += 1f;
				string argstrMsg = "Sanity check fail - TGID Lockout list";
				Mod996.GenLog(ref argstrMsg);
			}
			return;
		GliError:
			;

			Module1.sngErr += 1f;
			string argstrMsg1 = "Error retrieving TGID Lockout list";
			Mod996.GenLog(ref argstrMsg1);
		}

		private void cmdSetupCom_Click(object sender, EventArgs e)
		{
			mnuScannerCOMPort_Click(null, null);
		}

		private void cmdAbortDownload_Click(object sender, EventArgs e)
		{
			bAbortPressed = true;
		}
	}
}