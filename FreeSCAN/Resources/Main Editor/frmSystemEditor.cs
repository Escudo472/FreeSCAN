using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class lblSiteNote : Form
	{
		private bool blnSuccess;
		public bool blnBusy;
		static bool MakeBoolean_WarnDelete()
		{
			var argstrValue = Interaction.GetSetting("FreeSCAN", "Settings", "DeleteWarn", "1");
			return Module1.MakeBoolean(ref argstrValue);
		}

		public bool WarnDelete = MakeBoolean_WarnDelete();
		private bool blnUserCancel;
		private bool blnStartup;
		private bool blnLoadCmdLine;
		private bool blnSplashed;
		public bool blnVirtControlStartup = false;
		private int intCancel;
		private int intDraggedSysNum, intDraggedSiteNum;
		private int intTargetSys;
		private bool blnDragRightClick;
		public int[] intGridSel = new int[2];
		public int intTimer;
		public string strMode;
		public bool blnSkipGroup; // skip making courtesy groups if this is true
		public bool blnSkipRedraw = false;
		static bool MakeBoolean_blnCheckUpdateStartup()
		{
			var argstrValue = Interaction.GetSetting("FreeSCAN", "Settings", "CheckUpdateStartup", 0.ToString());
			return Module1.MakeBoolean(ref argstrValue);
		}

		public bool blnCheckUpdateStartup = MakeBoolean_blnCheckUpdateStartup();
		static bool MakeBoolean_blnSplash()
		{
			var argstrValue = Interaction.GetSetting("FreeSCAN", "Settings", "Splash", 1.ToString());
			return Module1.MakeBoolean(ref argstrValue);
		}

		public bool blnSplash = MakeBoolean_blnSplash();
		static bool MakeBoolean_blnWarnInvalidFreq()
		{
			var argstrValue = Interaction.GetSetting("FreeSCAN", "Settings", "WarnInvalidFreq", 1.ToString());
			return Module1.MakeBoolean(ref argstrValue);
		}

		public bool blnWarnInvalidFreq = MakeBoolean_blnWarnInvalidFreq();
		public void BuildGridArray()
		{
			// Build up the intGridSel variable, which is an array
			// of all currently selected rows, depending on the grid
			int intRowSelCount;
			int intCnt;
			DataGridView varGrid;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 1780


							Input:
							On Error Resume Next

							 */
			varGrid = null;
			if (grdTGID.Visible == true)
			{
				varGrid = grdTGID;
			}
			else if (grdConvChan.Visible == true)
			{
				varGrid = grdConvChan;
			}
			else if (grdTrunkFreq.Visible)
			{
				varGrid = grdTrunkFreq;
			}
			else
			{
				intGridSel = new int[1];
				Array.Clear(intGridSel, 0, intGridSel.Length);
				return;
			}
			intGridSel = null;
			intRowSelCount = varGrid.Rows.GetRowCount(DataGridViewElementStates.Selected);
			if (intRowSelCount == 0)
				return;
			// build an array of all selected rows
			intGridSel = new int[intRowSelCount];
			var loopTo = intRowSelCount - 1;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
				intGridSel[intCnt] = (int)Math.Round(Conversion.Val(varGrid.SelectedRows[intCnt].Index.ToString()));
			Array.Sort(intGridSel);
		}

		public void ImoprtUASD(string strFilename)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 2879


							Input:
							On Error GoTo criticerror

							 */
			int intTotalTrunkFreq, ChanNum, intNumSites;
			int NumSites;
			int intFF, cnt;
			string strBuff;
			string[] strUSD;
			string strFileType;
			int intLines, intLine;
			var blnMemFull = default(bool);
			string[] strLine;
			int intChan, intLastSite = default;
			int intABP;
			// next read the file into memory
			intFF = FileSystem.FreeFile();
			FileSystem.FileOpen(intFF, strFilename, OpenMode.Binary);
			strBuff = Strings.Space((int)FileSystem.LOF(intFF));

			FileSystem.FileGet(intFF, ref strBuff);
			FileSystem.FileClose(intFF);
			strUSD = Strings.Split(strBuff, "\r");
			intLines = Information.UBound(strUSD);
			blnSkipGroup = true;
			// begin importing
			if (intLines > 0)
			{
				intLine = 0; // set current line
				blnMemFull = false;
				Module1.intCurrentSys = 0;
				Module1.intCurrentGroup = 0;
				Module1.intCurrentChannel = 0;
				while (!(intLine == intLines | blnMemFull == true))
				{
					strLine = null;
					strLine = Strings.Split(strUSD[intLine], ",");
					// identify paramaters

					int argChopMode = 0;
					strLine[0] = Module1.MakeItKosherSilent(ref strLine[0], ref argChopMode);
					switch (strLine[0] ?? "")
					{
						case "SystemCT": // a system
										 // get the system type
							if (strLine[1] == "CNV") // create conv system
							{

								strBuff = Module1.GetFreeSysNum().ToString();
								if (strBuff != "-1")
								{
									MakeNewConvSystem();
									Module1.intCurrentGroup = 0;
									Module1.varSite[Module1.intCurrentSys, 0, 0, 2] = Module1.MakeBinary(ref strLine[5]).ToString(); // lockout
									Module1.varSite[Module1.intCurrentSys, 0, 0, 4] = Module1.MakeItKosherQK(ref strLine[3]); // quickkey
									Module1.varSite[Module1.intCurrentSys, 0, 0, 5] = Conversion.Val(strLine[4]).ToString(); // hold time
									Module1.varSite[Module1.intCurrentSys, 0, 0, 9] = Module1.MakeBinary(ref strLine[8]).ToString(); // data skip
									Module1.varSite[Module1.intCurrentSys, 0, 0, 10] = 0.ToString(); // num groups=0
									if (Information.UBound(strLine) > 13)
									{

										Module1.varSite[Module1.intCurrentSys, 0, 0, 7] = Module1.MakeItKosherQK(ref strLine[13]); // startup key
										switch (Strings.UCase(strLine[14]) ?? "") // record mode
										{
											case "ALL":
												Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = 2.ToString();
												break;
											case "MARKED":
												Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = 1.ToString();
												break;
											default:
												Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = 0.ToString();
												break;
										}
									}
									else
									{
										Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = 2.ToString(); // record all
										Module1.varSite[Module1.intCurrentSys, 0, 0, 7] = ".";
									} // startup key
								}
								// P25 mode not implemented
								else
								{
									blnMemFull = true;
								}
							}
							else // create trunk sys
							{

								strBuff = Module1.GetFreeSysNum().ToString();
								if (strBuff != "-1")
								{
									blnSkipGroup = true;
									// set system type
									int argSysType = Module1.ConvSiteToSys(ref strLine[1]);
									MakeNewTrunkSystem(ref argSysType);
									blnSkipGroup = false;
									Module1.varSite[Module1.intCurrentSys, 0, 0, 25] = Conversion.Val(strLine[9]).ToString(); // emergency alert type
									CreateGenericSite();
									Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = Module1.MakeBinary(ref strLine[5]).ToString(); // lockout
									Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 4] = Conversion.Val(strLine[4]).ToString(); // hold time
									Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7] = Module1.MakeBinary(ref strLine[6]).ToString(); // atten
									Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9] = Module1.RevSiteTypeLookup(ref strLine[1]).ToString(); // site type
									Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = Module1.MakeItKosherQK(ref strLine[3]); // quickkey
									intLastSite = Module1.intCurrentGroup;
									// for 15/996
									if (Information.UBound(strLine) > 14)
									{
										switch (Strings.UCase(strLine[14]) ?? "") // record mode
										{
											case "ALL":
												Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = 2.ToString();
												break;
											case "MARKED":
												Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = 1.ToString();
												break;
											default:
												Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = 0.ToString();
												break;
										}
										string argstrItem = Mod996.StripQuote(ref strLine[15]);
										int argChopMode1 = 0;
										Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode1); // site name
										Module1.varSite[Module1.intCurrentSys, 0, 0, 26] = Conversion.Val(strLine[10]).ToString(); // emerg alert level
									}
									else // import for a 246
									{
										string argstrItem1 = Mod996.StripQuote(ref strLine[2]);
										int argChopMode2 = 0;
										Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = Module1.MakeItKosherSilent(ref argstrItem1, ref argChopMode2); // set name
										Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = 2.ToString(); // rec all
										Module1.varSite[Module1.intCurrentSys, 0, 0, 26] = 0.ToString();
									} // emg alert level=auto
								}
								else
								{
									blnMemFull = true;
								}
							}
							// common to both
							if (blnMemFull == false)
							{

								string argstrItem2 = Mod996.StripQuote(ref strLine[2]);
								int argChopMode3 = 0;
								Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = Module1.MakeItKosherSilent(ref argstrItem2, ref argChopMode3); // system name
								Module1.varSite[Module1.intCurrentSys, 0, 0, 6] = Conversion.Val(strLine[7]).ToString(); // delay time
							}

							break;
						case "SystemT": // Trunk system paramaters
							Module1.varSite[Module1.intCurrentSys, 0, 0, 11] = Module1.MakeBinary(ref strLine[1]).ToString(); // search/scan mode
							Module1.varSite[Module1.intCurrentSys, 0, 0, 12] = Module1.MakeBinary(ref strLine[2]).ToString(); // ignore mot status bit
							Module1.varSite[Module1.intCurrentSys, 0, 0, 13] = Module1.MakeBinary(ref strLine[3]).ToString(); // mot end code
							Module1.varSite[Module1.intCurrentSys, 0, 0, 14] = Module1.MakeBinary(ref strLine[4]).ToString(); // afs or decimal mode
							Module1.varSite[Module1.intCurrentSys, 0, 0, 15] = Module1.MakeBinary(ref strLine[5]).ToString(); // i-call on/off
							Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8] = Module1.MakeBinary(ref strLine[6]).ToString(); // cont chan
							if (Information.UBound(strLine) > 6)
							{
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6] = strLine[7]; // modmode
							}
							else
							{
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6] = "Auto";
							} // default for 246

							break;
						case "Band-Plan": // Motorola VHF Bandplan
							for (cnt = 0; cnt <= 2; cnt++)
							{
								Module1.varSite[Module1.intCurrentSys, intLastSite, 0, 17 + cnt * 3] = (Conversion.Val(strLine[1 + cnt * 3]) / 10000d).ToString(); // base 1
								Module1.varSite[Module1.intCurrentSys, intLastSite, 0, 18 + cnt * 3] = (Conversion.Val(strLine[2 + cnt * 3]) / 100d).ToString(); // step 1
								Module1.varSite[Module1.intCurrentSys, intLastSite, 0, 19 + cnt * 3] = Conversion.Val(strLine[3 + cnt * 3]).ToString(); // offset 1
							}

							break;
						case "Band-Plan-P25":
							for (intABP = 30; intABP <= 60; intABP += 2)
							{
								// freq
								bool argToInteger = false;
								bool argToInteger1 = false;
								bool argToInteger2 = false;
								bool argToInteger3 = false;
								Module1.varSite[Module1.intCurrentSys, intLastSite, 0, intABP] = (Conversion.Val(Module1.HexToDec(ref strLine[intABP - 29], ToInteger: ref argToInteger3).ToString()) / 1000000d * 5d).ToString(); // freq
																																																								   // base
								bool argToInteger4 = false;
								bool argToInteger5 = false;
								bool argToInteger6 = false;
								bool argToInteger7 = false;
								Module1.varSite[Module1.intCurrentSys, intLastSite, 0, intABP + 1] = (Conversion.Val(Module1.HexToDec(ref strLine[intABP - 28], ToInteger: ref argToInteger7).ToString()) / 1000d * 125d).ToString(); // base
							}

							break;
						case "LCN": // actual trunk frequencies
							if (intLastSite == 0 | Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5] != "3") // create a default if there is none already
							{
								CreateGenericSite();
								intLastSite = Module1.intCurrentGroup;
							}

							intChan = Module1.InsertTrunkFreq(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10]);
							if (intChan != -1)
							{
								Module1.strTrunkFreq[intChan, 0] = (Conversion.Val(strLine[2]) / 10000d).ToString();
								Module1.strTrunkFreq[intChan, 1] = Conversion.Val(strLine[1]).ToString();
							}
							else
							{
								blnMemFull = true;
							}

							break;

						case "TGroup": // tgid group info
							if (Module1.intCurrentSys > 0)
							{

								strBuff = Module1.GetFreeGroupNum(ref Module1.intCurrentSys).ToString();
								if (strBuff != "-1")
								{
									blnSkipGroup = true;
									MakeNewGroup();
									blnSkipGroup = false;
									// set group paramters
									string argstrItem3 = Mod996.StripQuote(ref strLine[1]);
									int argChopMode4 = 0;
									Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = Module1.MakeItKosherSilent(ref argstrItem3, ref argChopMode4); // name
									Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = Module1.MakeItKosherQK(ref strLine[2]); // qk
									Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 3] = Module1.MakeBinary(ref strLine[3]).ToString(); // lo status
								}
							}

							break;
						case "CGroup": // conv group
							if (Module1.intCurrentSys > 0)
							{

								strBuff = Module1.GetFreeGroupNum(ref Module1.intCurrentSys).ToString();
								if (strBuff != "-1")
								{
									blnSkipGroup = true;
									MakeNewGroup();
									blnSkipGroup = false;
									// set group paramters
									string argstrItem4 = Mod996.StripQuote(ref strLine[1]);
									int argChopMode5 = 0;
									Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = Module1.MakeItKosherSilent(ref argstrItem4, ref argChopMode5); // name
									Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = Module1.MakeItKosherQK(ref strLine[2]); // qk
									Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 3] = Module1.MakeBinary(ref strLine[3]).ToString(); // lo status
								}
							}

							break;
						case "TGID": // individual TGID
							if (Module1.intCurrentGroup > 0)
							{

								string argGID = Module1.intCurrentGroup.ToString();
								strBuff = Module1.InsertChan(ref argGID, false).ToString();
								Module1.intCurrentGroup = Conversions.ToInteger(argGID);
								if (strBuff != "-1")
								{
									string argstrItem5 = Mod996.StripQuote(ref strLine[1]);
									int argChopMode6 = 0;
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 1] = Module1.MakeItKosherSilent(ref argstrItem5, ref argChopMode6); // channel name
									int argChopMode7 = 0;
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 2] = Module1.MakeItKosherSilent(ref strLine[2], ref argChopMode7); // tgid
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 3] = Module1.MakeBinary(ref strLine[3]).ToString(); // lockout
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 4] = Conversion.Val(strLine[4]).ToString(); // alert tone type
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 10] = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10];
									if (Information.UBound(strLine) > 7) // import from uasd 996
									{
										Module1.ChanInfo[Conversions.ToInteger(strBuff), 7] = Module1.MakeBinary(ref strLine[7]).ToString(); // record on/off
										Module1.ChanInfo[Conversions.ToInteger(strBuff), 5] = Conversion.Val(strLine[5]).ToString(); // alert level
										switch (strLine[8] ?? "") // audio type
										{
											case "ANALOG":
												Module1.ChanInfo[Conversions.ToInteger(strBuff), 6] = 1.ToString();
												break;
											case "DIGITAL":
												Module1.ChanInfo[Conversions.ToInteger(strBuff), 6] = 2.ToString();
												break;
											default:
												Module1.ChanInfo[Conversions.ToInteger(strBuff), 6] = 0.ToString();
												break;
										}
									}
								}
								else
								{
									blnMemFull = true;
								}
							}

							break;
						case "Point": // GPS Coordinates
							if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "1") // conv system
							{

								Module1.varSite[Module1.intCurrentSys, 0, 0, 22] = Module1.MakeBinary(ref strLine[1]).ToString(); // gps enable
								if (Strings.Len(strLine[3]) == 9) // lat
								{
									Module1.varSite[Module1.intCurrentSys, 0, 0, 19] = strLine[3];
								}
								if (Strings.Len(strLine[4]) == 10) // long
								{
									Module1.varSite[Module1.intCurrentSys, 0, 0, 20] = strLine[4];
								}
								Module1.varSite[Module1.intCurrentSys, 0, 0, 21] = (Conversion.Val(strLine[5]) / 100d).ToString(); // range in miles
							}
							else // trunked sys
							{

								Module1.varSite[Module1.intCurrentSys, intLastSite, 0, 16] = Module1.MakeBinary(ref strLine[1]).ToString(); // gps enable
								if (Strings.Len(strLine[3]) == 9) // lat
								{
									Module1.varSite[Module1.intCurrentSys, intLastSite, 0, 13] = strLine[3];
								}
								if (Strings.Len(strLine[4]) == 10) // long
								{
									Module1.varSite[Module1.intCurrentSys, intLastSite, 0, 14] = strLine[4];
								}
								Module1.varSite[Module1.intCurrentSys, intLastSite, 0, 15] = (Conversion.Val(strLine[5]) / 100d).ToString();
							} // range in miles

							break;
						case "SiteCT": // trunked site
							{
								CreateGenericSite();

								string argstrItem6 = Mod996.StripQuote(ref strLine[2]);
								int argChopMode8 = 0;
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = Module1.MakeItKosherSilent(ref argstrItem6, ref argChopMode8); // site name
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 3] = Module1.MakeBinary(ref strLine[5]).ToString(); // lockout
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 4] = Conversion.Val(strLine[4]).ToString(); // hold time
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7] = Module1.MakeBinary(ref strLine[6]).ToString(); // atten
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9] = Module1.RevSiteTypeLookup(ref strLine[1]).ToString(); // site type
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = Module1.MakeItKosherQK(ref strLine[3]); // quickkey
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 12] = Module1.MakeItKosherQK(ref strLine[13]); // startup key
								intLastSite = Module1.intCurrentGroup;
								break;
							}
						case "SiteT": // trunk site settings
							Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8] = Module1.MakeBinary(ref strLine[6]).ToString(); // c-ch only
							Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6] = strLine[7]; // modmode
							break;
						case "Channel": // conv channel
							if (Module1.intCurrentGroup > 0)
							{

								string argGID1 = Module1.intCurrentGroup.ToString();
								strBuff = Module1.InsertChan(ref argGID1, true).ToString();
								Module1.intCurrentGroup = Conversions.ToInteger(argGID1);
								if (strBuff != "-1")
								{
									string argstrItem7 = Mod996.StripQuote(ref strLine[1]);
									int argChopMode9 = 0;
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 1] = Module1.MakeItKosherSilent(ref argstrItem7, ref argChopMode9); // channel name
									string arginputfreq = (Conversion.Val(strLine[2]) / 10000d).ToString();
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 2] = Module1.MakeItKosherFreqSilent(ref arginputfreq); // frequency
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 4] = Module1.RevModModeLookup(ref strLine[4]).ToString(); // modmode
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 9] = USDToneLookUp(ref strLine[5]).ToString(); // tone
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 11] = Module1.MakeBinary(ref strLine[6]).ToString(); // tone lockout
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 5] = Module1.MakeBinary(ref strLine[7]).ToString(); // lockout
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 7] = Module1.MakeBinary(ref strLine[8]).ToString(); // pri
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 6] = Module1.MakeBinary(ref strLine[9]).ToString(); // atten
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 8] = Conversion.Val(strLine[10]).ToString(); // alert tone type
									Module1.ChanInfo[Conversions.ToInteger(strBuff), 10] = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10];
									if (Information.UBound(strLine) > 12)
									{
										Module1.ChanInfo[Conversions.ToInteger(strBuff), 13] = Conversion.Val(strLine[11]).ToString(); // alert level
																																	   // audio type
										if (Information.UBound(strLine) >= 13)
										{
											switch (Strings.UCase(strLine[13]) ?? "")
											{
												case "DIGITAL":
													Module1.ChanInfo[Conversions.ToInteger(strBuff), 12] = 2.ToString();
													break;
												case "ANALOG":
													Module1.ChanInfo[Conversions.ToInteger(strBuff), 12] = 1.ToString();
													break;
												default:
													if (Strings.UCase(strLine[5]) != "NONE")
													{
														Module1.ChanInfo[Conversions.ToInteger(strBuff), 12] = 1.ToString();
													}
													else
													{
														Module1.ChanInfo[Conversions.ToInteger(strBuff), 12] = "0";
													}

													break;
											}
										}
										else
										{
											Module1.ChanInfo[Conversions.ToInteger(strBuff), 12] = "0";
										}
									}

									else
									{
										Module1.ChanInfo[Conversions.ToInteger(strBuff), 13] = 0.ToString();
										if (Module1.ChanInfo[Conversions.ToInteger(strBuff), 9] != "0")
										{
											Module1.ChanInfo[Conversions.ToInteger(strBuff), 12] = 1.ToString(); // audiotype=analog
										}
										else
										{
											Module1.ChanInfo[Conversions.ToInteger(strBuff), 12] = 0.ToString();

										} // audiotype=all
									}
								}
							}
							else
							{
								blnMemFull = true;
							}

							break;
					}

					intLine = intLine + 1;
				}
			}
			else
			{
				Interaction.MsgBox("Invalid file, cannot import.");
			}
			if (blnMemFull == true)
			{
				strBuff = "FreeSCAN has insufficient memory to continue importing this file. As a result, not all of the file has been imported. Delete systems and/or channels and try again.";
				intLine = (int)Interaction.MsgBox(strBuff, (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical), "Out of Memory");
			}
			Module1.intCurrentGroup = 0;

			blnSkipGroup = false;
			return;
		criticerror:
			;

			if (Information.Err().Number != 32755)
			{
				Interaction.MsgBox("Critical error, cannot continue. Error code " + Information.Err().Number);
			}
			if (FileSystem.FreeFile() != 1)
				FileSystem.FileClose(intFF);
			blnSkipGroup = false;
			return;
		}
		public void LoadFileList()
		{
			// loads the recent file list
			var strBuff = new string[4];
			int intCnt;
			strBuff[0] = Interaction.GetSetting("FreeSCAN", "Settings", "File0", "");
			strBuff[1] = Interaction.GetSetting("FreeSCAN", "Settings", "File1", "");
			strBuff[2] = Interaction.GetSetting("FreeSCAN", "Settings", "File2", "");
			strBuff[3] = Interaction.GetSetting("FreeSCAN", "Settings", "File3", "");
			for (intCnt = 0; intCnt <= 3; intCnt++)
			{
				mnuLastFile[(short)intCnt].Visible = false;
				if (!string.IsNullOrEmpty(strBuff[intCnt]))
				{

					mnuLastFile[(short)intCnt].Text = "&" + (intCnt + 1) + "  " + Module1.StripName(ref strBuff[intCnt]);
					mnuLastFile[(short)intCnt].Visible = true;
				}
			}

		}
		public void ArrangeFileList(ref string strFile)
		{
			// whenever a file is accessed, this updates the recent file used list in the menu
			var strBuff = new string[6];
			int intCnt;
			var strSw = new string[6];
			var blnFound = default(bool);
			strBuff[0] = Interaction.GetSetting("FreeSCAN", "Settings", "File0", "");
			strBuff[1] = Interaction.GetSetting("FreeSCAN", "Settings", "File1", "");
			strBuff[2] = Interaction.GetSetting("FreeSCAN", "Settings", "File2", "");
			strBuff[3] = Interaction.GetSetting("FreeSCAN", "Settings", "File3", "");

			// is the file in the list already?
			for (intCnt = 0; intCnt <= 3; intCnt++)
			{

				if ((Strings.UCase(strFile) ?? "") == (Strings.UCase(strBuff[intCnt]) ?? "")) // yes it is
				{
					// is it in pos 1?
					if (intCnt == 0)
					{
						// do nothing, exit loop
						intCnt = 3;
						blnFound = true;
					}
					// was it in the last position
					else if (intCnt == 3)
					{
						blnFound = true;
					}
					else if (intCnt == 1)  // second  position
					{
						// strBuff(1) = strBuff(0)
						// strBuff(0) = strFile
						intCnt = 3;
						blnFound = true;
					}
					else if (intCnt == 2)  // third  position
					{
						strSw[0] = strBuff[0];
						strSw[1] = strBuff[1];
						strSw[2] = strBuff[2];
						strSw[3] = strBuff[3];
						intCnt = 3;
						blnFound = true;
					}
				}
			}
			if (blnFound != true)
			{
				strSw[1] = strBuff[0];
				strSw[2] = strBuff[1];
				strSw[3] = strBuff[2];

				strBuff[0] = strFile;
				strBuff[1] = strSw[1];
				strBuff[2] = strSw[2];
				strBuff[3] = strSw[3];
				intCnt = 3;
			}
			SaveFileList(ref strBuff[0], ref strBuff[1], ref strBuff[2], ref strBuff[3]);
			LoadFileList();
		}
		public void SaveFileList(ref string F1, ref string F2, ref string F3, ref string F4)
		{
			// saves file list to registery


			Interaction.SaveSetting("FreeSCAN", "Settings", "File0", F1);

			Interaction.SaveSetting("FreeSCAN", "Settings", "File1", F2);

			Interaction.SaveSetting("FreeSCAN", "Settings", "File2", F3);

			Interaction.SaveSetting("FreeSCAN", "Settings", "File3", F4);
		}
		public void SetFormCaption()
		{
			if (Module1.blnDebug == true)
			{
				Text = "FreeSCAN (Debug Mode) - " + Module1.strCurrFile;
			}
			else if (string.IsNullOrEmpty(Module1.strCurrFile))
			{
				Text = Module1.strProgTitle;
			}
			else
			{
				Text = "FreeSCAN - " + Module1.strCurrFile;
			}
		}


		public void BulkMemoryErase()
		{
			// clear all radio related data from memory
			Application.DoEvents();

			Array.Clear(Module1.RadioSetting, 0, Module1.RadioSetting.Length);

			Array.Clear(Module1.varSite, 0, Module1.varSite.Length);
			Module1.ChanInfo = null;
			Module1.MaxChan = 4000;
			Module1.ChanInfo = new string[Module1.MaxChan + 1, 31];

			Array.Clear(Module1.strSearchLockout, 0, Module1.strSearchLockout.Length);

			if (Module1.strIFEX is Array)
			{
				Array.Clear(Module1.strIFEX, 0, Module1.strIFEX.Length);
			}
			Array.Clear(Module1.strTrunkFreq, 0, Module1.strTrunkFreq.Length);
			Array.Clear(Module1.strSSXT, 0, Module1.strSSXT.Length);
			Array.Clear(Module1.strFavs, 0, Module1.strFavs.Length); // favourites, deprecated
			Array.Clear(Module1.GliDX, 0, Module1.GliDX.Length); // global tgid lockouts
			Array.Clear(Module1.CBPData, 0, Module1.CBPData.Length); // Custom Band Plan data for custom search
			DrawFavMenu();
			Module1.InitCOMPort();
			if (Visible == true & My.MyProject.Forms.frmCommsDownload.Visible == false)
				Activate();
			if (My.MyProject.Forms.frmGPSSummary.Visible)
			{
				My.MyProject.Forms.frmGPSSummary.cmdLoadSystemList_Click(null, null);
			}
		}


		public void InitMemoryArray()
		{
			// clear all memory settings and start a new
			int x;

			BulkMemoryErase();
			Module1.strCurrFile = "";
			// load default values into all variable
			Module1.RadioSetting[1] = "HIGH"; // backlight brightness
			Module1.RadioSetting[2] = "GREEN"; // backlight color
			Module1.RadioSetting[3] = 0.ToString(); // priority mode off
			Module1.RadioSetting[4] = 0.ToString(); // beep on keypress
			Module1.RadioSetting[5] = ""; // startup message
			Module1.RadioSetting[6] = ""; // startup message
			Module1.RadioSetting[7] = 0.ToString(); // close call mode disable
			Module1.RadioSetting[8] = 0.ToString(); // close call override
			Module1.RadioSetting[9] = "."; // close call QK
			Module1.RadioSetting[10] = 0.ToString(); // disable CC hits
			Module1.RadioSetting[11] = 3.ToString(); // close call pause time
													 // default system quickkeys
			Module1.RadioSetting[12] = "1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111";
			Module1.RadioSetting[13] = "1"; // close call alert,
			Module1.RadioSetting[14] = "1111111"; // - cc namds
			Module1.RadioSetting[15] = 0.ToString(); // cc alert vol auto
													 // RadioSetting(16) = "AUTO" 'p25 threshold
			Module1.RadioSetting[17] = "0"; // search step
			Module1.RadioSetting[18] = "AUTO"; // searching mod mode
											   // RadioSetting(19) = "BCD996T" 'rad type'deprecated
			Module1.RadioSetting[20] = 0.ToString(); // number of systems
			Module1.RadioSetting[21] = 3.ToString(); // searching delay time
			Module1.RadioSetting[22] = ""; // STARTUP MSG
			Module1.RadioSetting[23] = ""; // STARTUP MSG
			Module1.RadioSetting[24] = 1.ToString(); // cc code search on
			Module1.RadioSetting[25] = 1.ToString(); // AGC analog
			Module1.RadioSetting[26] = 1.ToString(); // AGC Digital
			Module1.RadioSetting[27] = "B"; // Handheld model close call alert mode
			Module1.RadioSetting[28] = 2.ToString(); // LCD Mode
			Module1.RadioSetting[29] = 7.ToString(); // contrast
			Module1.RadioSetting[30] = 1.ToString(); // enable act chan disp mode
			Module1.RadioSetting[31] = 0.ToString(); // flip display
			Module1.RadioSetting[32] = "100"; // max autostore
			Module1.RadioSetting[33] = 0.ToString(); // srching att
			Module1.RadioSetting[34] = ".";
			Module1.RadioSetting[35] = ".";
			Module1.RadioSetting[36] = ".";
			Module1.RadioSetting[37] = ".";
			Module1.RadioSetting[38] = ".";
			Module1.RadioSetting[39] = ".";
			Module1.RadioSetting[40] = 1.ToString(); // data skip on for close call
			Module1.RadioSetting[41] = 0.ToString(); // repeater find
			Module1.RadioSetting[42] = 1.ToString(); // tape out
			Module1.RadioSetting[43] = "1111110000000000"; // searching screen bands
			WarnDelete = Conversions.ToBoolean(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "DeleteWarn", "1")));
			Module1.RadioSetting[74] = "Tone Out 1\tTone Out 2\tTone Out 3\tTone Out 4\tTone Out 5\tTone Out 6\tTone Out 7\tTone Out 8\tTone Out 9\tTone Out 10\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t";
			Module1.RadioSetting[75] = "0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t";
			Module1.RadioSetting[76] = "0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t";
			Module1.RadioSetting[77] = "0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t"; // tone out alert type
			Module1.RadioSetting[78] = "0\t0\t0\t0\t0\t0\t0\t0\t0\t0\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t";  // tone out alert level
			Module1.RadioSetting[79] = "2\t2\t2\t2\t2\t2\t2\t2\t2\t2\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t\t"; // tone out delay time
			Module1.RadioSetting[80] = "1,1,1,1,1,1,1,1,1,1"; // tone out record enabled
			Module1.RadioSetting[81] = "AUTO,AUTO,AUTO,AUTO,AUTO,AUTO,AUTO,AUTO,AUTO,AUTO"; // tone out modulation
			Module1.RadioSetting[82] = "0,0,0,0,0,0,0,0,0,0"; // tone out att

			Module1.RadioSetting[87] = "0,0,6,0,0,6"; // default agc gain setting
			Module1.RadioSetting[88] = "0"; // P25 wait time
			Module1.RadioSetting[90] = "OFF,OFF,OFF,OFF,OFF,OFF,OFF,OFF,OFF,OFF"; // ALERT COLOR
			Module1.RadioSetting[91] = "0,0,0,0,0,0,0,0,0,0";
			Module1.RadioSetting[92] = "0,0,0,0,0,0,0,0,0,0"; // xt analog agc tone out
			Module1.RadioSetting[93] = "1"; // xt interval 1-10
			Module1.RadioSetting[94] = "1"; // xt agc analog agc
			Module1.RadioSetting[95] = "3"; // backlight brightness xt
			Module1.RadioSetting[96] = "0"; // xt control channel logging
			Module1.RadioSetting[97] = "0"; // xt global att
			Module1.RadioSetting[98] = "NONE"; // xt close call num tag
			Module1.RadioSetting[99] = "OFF"; // xt cc alert color
			Module1.RadioSetting[100] = "0"; // xt cc alert pat
			Module1.RadioSetting[101] = "1"; // xt cc analog agc
			Module1.RadioSetting[102] = "1"; // xt cc digital agc
			Module1.RadioSetting[103] = "0"; // xt cc p25 wait time
			Module1.RadioSetting[104] = "0"; // xt key lock
			Module1.RadioSetting[105] = "0"; // xt key safe
			Module1.RadioSetting[106] = "0"; // P25 low pass filter
			Module1.RadioSetting[107] = "5"; // battery charge time
			Module1.RadioSetting[108] = "0"; // Unit ID enabled/disable
			Module1.RadioSetting[109] = "1"; // Default State - defaults to ALABAMA
											 // custom search
			for (x = 1; x <= 10; x++)
			{
				Module1.CustSearch[x, 3] = 0.ToString(); // search step=auto
				Module1.CustSearch[x, 4] = "AUTO"; // auto modulation
				Module1.CustSearch[x, 5] = 0.ToString(); // attenuation off
				Module1.CustSearch[x, 6] = 2.ToString(); // search delay
				Module1.CustSearch[x, 7] = 1.ToString(); // data skip on\
				Module1.CustSearch[x, 8] = 1.ToString(); // turn on by default
				Module1.CustSearch[x, 0] = "Custom " + x; // default name
				Module1.CustSearch[x, 9] = 0.ToString(); // hold time
				Module1.CustSearch[x, 10] = 0.ToString(); // c-ch only
				Module1.CustSearch[x, 12] = "."; // QK
				Module1.CustSearch[x, 13] = "."; // startup key
				Module1.CustSearch[x, 14] = 0.ToString(); // tape out
				Module1.CustSearch[x, 15] = 1.ToString(); // lockout
				Module1.CustSearch[x, 11] = "NONE";
				Module1.CustSearch[x, 16] = "110000";
			}

			Module1.CustSearch[1, 1] = 25.0d.ToString();
			Module1.CustSearch[1, 2] = 27.995d.ToString();
			Module1.CustSearch[2, 1] = 28.0d.ToString();
			Module1.CustSearch[2, 2] = 29.68d.ToString();
			Module1.CustSearch[3, 1] = 29.7d.ToString();
			Module1.CustSearch[3, 2] = 49.99d.ToString();
			Module1.CustSearch[4, 1] = 50.0d.ToString();
			Module1.CustSearch[4, 2] = 54.0d.ToString();
			Module1.CustSearch[5, 1] = 137.0d.ToString();
			Module1.CustSearch[5, 2] = 143.9875d.ToString();
			Module1.CustSearch[6, 1] = 144.0d.ToString();
			Module1.CustSearch[6, 2] = 147.995d.ToString();
			Module1.CustSearch[7, 1] = 406.0d.ToString();
			Module1.CustSearch[7, 2] = 419.9875d.ToString();
			Module1.CustSearch[8, 1] = 420.0d.ToString();
			Module1.CustSearch[8, 2] = 449.9875d.ToString();
			Module1.CustSearch[9, 1] = 450.0d.ToString();
			Module1.CustSearch[9, 2] = 469.9875d.ToString();
			Module1.CustSearch[10, 1] = 806.0d.ToString();
			Module1.CustSearch[10, 2] = 956.0d.ToString();

			// service search settings
			Module1.strSS[1, 1] = "PublicSafety";
			Module1.strSS[2, 1] = "News";
			Module1.strSS[3, 1] = "HAM";
			Module1.strSS[4, 1] = "Marine";
			Module1.strSS[5, 1] = "Railroad";
			Module1.strSS[6, 1] = "Air";
			Module1.strSS[7, 1] = "CB";
			Module1.strSS[8, 1] = "FRS/GMRS";
			Module1.strSS[9, 1] = "Racing";
			Module1.strSS[10, 1] = "TV";
			Module1.strSS[11, 1] = "FM";
			Module1.strSS[12, 1] = "Special";
			Module1.strSS[13, 1] = "Military Air";

			for (x = 1; x <= 13; x++)
			{
				Module1.strSS[x, 2] = 2.ToString(); // delay
				Module1.strSS[x, 5] = ".";
				Module1.strSS[x, 6] = ".";
				Module1.strSS[x, 3] = 0.ToString();
				Module1.strSS[x, 4] = 0.ToString();
				Module1.strSS[x, 7] = 0.ToString();
				Module1.strSS[x, 8] = 1.ToString(); // lockout/record/att/hold
				Module1.strSSXT[x, 1] = "1";  // agc analog
				Module1.strSSXT[x, 2] = "1";  // agc digital
				Module1.strSSXT[x, 3] = "000";  // p25 wait time
				Module1.strSSXT[x, 4] = "NONE"; // number tag

			}
			// band plan setting
			for (x = 0; x <= 30; x++)
			{
				Module1.BandSet[x, 0] = Module1.BandData[x, 3]; // default step
				Module1.BandSet[x, 1] = Module1.BandData[x, 2]; // default mod
			}
			Module1.blnChgSaved = true;
			SetFormCaption();
		}

		public void LoadSystem(ref string strPreFile)
		{
			// load a system from disk into memory
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo abort' at character 48282


							Input:
							On Error GoTo abort

							 */
			int intTotalTrunkFreq, ChanNum, intNumSites = default;
			int NumSites;
			string strFileVer, strFilename, strBuff, strBuff1;
			int intParam;
			int intGroup, intRadSet, intSite = default, SiteSetting;
			int x, y;
			int GroupSetting, NumGroups, intChan;
			string strMsg;
			int intNumChan = default, cnt;
			bool blnLegacy;
			int intMaxRadioSet, intMaxSystemSet;

			strFilename = null;
			strFileVer = null;
			strMsg = null;

			if (string.IsNullOrEmpty(strPreFile))
			{
				// UPGRADE_WARNING: CommonDlg variable was not upgraded Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="671167DC-EA81-475D-B690-7A40C7BF4A23"'
				{
					var withBlock = OpenFileDialog1;

					switch (blnLoadCmdLine)
					{
						case false:
							withBlock.ShowReadOnly = false;
							withBlock.Multiselect = false;
							withBlock.CheckFileExists = true;
							withBlock.CheckPathExists = true;
							withBlock.FileName = "*.996";
							withBlock.Filter = "FreeSCAN (*.996)|*.996|FreeSCAN Log File (*.fslog)|*.fslog|All Files (*.*)|*.*";
							withBlock.FilterIndex = 0;
							withBlock.Title = "Open File";
							withBlock.ShowDialog();
							// -- Did the user select a file name?
							if (string.IsNullOrEmpty(withBlock.FileName))
							{
								Interaction.MsgBox("Please enter a file name");
								string argstrPreFile = "";
								LoadSystem(ref argstrPreFile);
								return;
							}
							else
							{
								// -- Put some code here to save the file
								strFilename = withBlock.FileName;
							}

							break;
						case true:
							{
								string argstrInp = Interaction.Command();
								strFilename = Module1.RemoveQuotes(ref argstrInp);
								blnLoadCmdLine = false;
								break;
							}
					}
				}
			}
			else
			{

				strFilename = strPreFile;
			}
			if (Strings.Right(strFilename, 6) == ".fslog")
			{
				// Load it up in the log viewer
				My.MyProject.Forms.frmLog.Visible = true;
				My.MyProject.Forms.frmLog.OpenLogFileDialog1.FileName = strFilename;
				My.MyProject.Forms.frmLog.OpenLogFileDialog1_FileOk(null, null);
				return;
			}

			if (string.IsNullOrEmpty(strFilename) | strFilename == "*.996")
				return;
			if (Module1.FileExists(ref strFilename) == false)
			{
				strFilename = ((int)Interaction.MsgBox("FreeSCAN is unable to find the file " + strFilename, (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical), "FreeSCAN")).ToString();
				return;
			}
			int FF;
			// wipe  memory
			string argstrFile = strFilename;
			ArrangeFileList(ref argstrFile);
			FileSystem.FileOpen(1, strFilename, OpenMode.Input);
			FileSystem.Input(1, ref strFileVer);

			if ((strFileVer ?? "") != Module1.strCurrVer & strFileVer != ".08BCD996T")
			{
				FileSystem.FileClose(1);
				Interaction.MsgBox("This file indicates version " + strFileVer + " and is not compatible with this version of FreeSCAN.");
				return;
			}

			if (strFileVer == ".08BCD996T")
			{
				intMaxRadioSet = 100;
				blnLegacy = true;
			}
			else
			{
				intMaxRadioSet = 200;
				blnLegacy = false;
			}
			InitMemoryArray();
			// load radio settings
			var loopTo = intMaxRadioSet;
			for (intRadSet = 1; intRadSet <= loopTo; intRadSet++)
				FileSystem.Input(1, ref Module1.RadioSetting[intRadSet]);
			Module1.InitCOMPort();
			// load custom search range
			for (x = 1; x <= 10; x++)
			{
				for (y = 0; y <= 16; y++)
					FileSystem.Input(1, ref Module1.CustSearch[x, y]);
			}
			strBuff = "0";
			// get number of sites to follow
			FileSystem.Input(1, ref strBuff);
			NumSites = (int)Math.Round(Conversion.Val(strBuff));
			int argStartProc = 1;
			int argEndProc = NumSites + 10;
			int argVisible = 1;
			Module1.FormWait(ref argStartProc, ref argEndProc, ref argVisible);
			string inputBuffer = null;
			if (NumSites != 0)
			{
				var loopTo1 = NumSites;
				for (intSite = 1; intSite <= loopTo1; intSite++) // ***** TOP LEVEL Number of SYSTEMS
				{
					for (SiteSetting = 1; SiteSetting <= Module1.MaxSetting; SiteSetting++)
						FileSystem.Input(1, ref Module1.varSite[intSite, 0, 0, SiteSetting]);


					if (string.IsNullOrEmpty(Module1.varSite[intSite, 0, 0, 23]))
						Module1.varSite[intSite, 0, 0, 23] = Module1.CreateGroupID(); // insert id if  there is none
																					  // add QGL Lockout
					if (Strings.Len(Module1.varSite[intSite, 0, 0, 8]) != 10)
					{
						Module1.varSite[intSite, 0, 0, 8] = "111111111";
					}
					FileSystem.Input(1, ref strBuff);
					NumGroups = (int)Math.Round(Conversion.Val(strBuff));
					if (NumGroups > 0)
					{
						// ********SECOND LEVEL, NUmber of Groups
						var loopTo2 = NumGroups;
						for (intGroup = 1; intGroup <= loopTo2; intGroup++)
						{
							for (GroupSetting = 1; GroupSetting <= Module1.MaxSetting; GroupSetting++)
							{
								FileSystem.Input(1, ref inputBuffer);
								// Console.WriteLine("LoadSysteM:Reading value " & inputBuffer & " for setting #" & GroupSetting)
								Module1.varSite[intSite, intGroup, 0, GroupSetting] = inputBuffer;
							}
							// this is done to compensate for a bug that stored system paramters in space reserved for ABP
							if (Strings.InStr(Module1.varSite[intSite, intGroup, 0, 62], "@") == 0) // move some stuff around
							{
								Console.WriteLine("LoadSystem:Override");
								Module1.varSite[intSite, intGroup, 0, 61] = "0";
								Module1.varSite[intSite, intGroup, 0, 62] = Module1.varSite[intSite, intGroup, 0, 50];
								Module1.varSite[intSite, intGroup, 0, 26] = Module1.varSite[intSite, intGroup, 0, 48];
								Module1.varSite[intSite, intGroup, 0, 27] = Module1.varSite[intSite, intGroup, 0, 49];
								Module1.varSite[intSite, intGroup, 0, 50] = null;
								Module1.varSite[intSite, intGroup, 0, 48] = null;
								Module1.varSite[intSite, intGroup, 0, 49] = null;
							}
							// Set state
							if (Module1.varSite[intSite, intGroup, 0, 5] == "3") // is this a site
							{
								// check state is set right
								strBuff = Module1.varSite[intSite, intGroup, 0, 32];
								if (!Information.IsNumeric(strBuff))
								{
									Module1.varSite[intSite, intGroup, 0, 32] = "0";
								}
								else if (Conversion.Val(strBuff) > 0d | Conversion.Val(strBuff) > 66d)
								{
									Module1.varSite[intSite, intGroup, 0, 32] = "0";
								}
							}
							// Console.WriteLine("LoadSysteM:Reading value " & varSite(intSite, intGroup, 0, 26) & " for setting #")
						} // ********END OF SECOND LEVEL
					}
					int argEndProc1 = NumSites + 10;
					int argVisible1 = 1;
					Module1.FormWait(ref intSite, ref argEndProc1, ref argVisible1);
				}

			}

			int argStartProc1 = intSite + 2;
			int argEndProc2 = NumSites + 10;
			int argVisible2 = 1;
			Module1.FormWait(ref argStartProc1, ref argEndProc2, ref argVisible2);
			// now start importing trunk frequencies
			FileSystem.Input(1, ref strMsg);
			if (strMsg != "TrunkSection")
				Interaction.MsgBox("Incorrect position error, failed loading trunk frequencies"); // : GoTo CriticError
			FileSystem.Input(1, ref intNumSites); // number of sites with trunk frequencies
			var loopTo3 = intNumSites;
			for (intChan = 1; intChan <= loopTo3; intChan++)
			{
				FileSystem.Input(1, ref Module1.strTrunkFreq[intChan, 0]); // freq
				FileSystem.Input(1, ref Module1.strTrunkFreq[intChan, 1]); // lcn ! lockout
				FileSystem.Input(1, ref Module1.strTrunkFreq[intChan, 2]); // groupid
				if (blnLegacy == false)
				{
					for (intParam = 3; intParam <= 10; intParam++)
						FileSystem.Input(1, ref Module1.strTrunkFreq[intChan, intParam]);
				}
				// process the lockout bit
				intParam = Strings.InStr(Module1.strTrunkFreq[intChan, 1], "!");
				if (intParam != 0) // seperate lockout status
				{
					Module1.strTrunkFreq[intChan, 3] = Conversion.Val(Strings.Right(Module1.strTrunkFreq[intChan, 1], 1)).ToString();
					Module1.strTrunkFreq[intChan, 1] = Conversion.Val(Module1.strTrunkFreq[intChan, 1]).ToString();
				}
				else
				{
					Module1.strTrunkFreq[intChan, 3] = "0";
				} // no lockout is available so set to off
			}
			if (!FileSystem.EOF(1))
			{
				// load search lockouts
				FileSystem.Input(1, ref strMsg);
				if (strMsg != "SEARCHLOCKOUTS")
					Interaction.MsgBox("Out of position at search lockouts.");
				FileSystem.Input(1, ref intNumChan);
				var loopTo4 = (int)Math.Round(Conversion.Val(intNumChan.ToString()));
				for (intChan = 1; intChan <= loopTo4; intChan++)
				{
					FileSystem.Input(1, ref strMsg);
					Module1.strSearchLockout[intChan] = strMsg;
				}
			}
			if (!FileSystem.EOF(1))
			{
				FileSystem.Input(1, ref strMsg);
				if (strMsg != "CHANDATA")
				{
					Interaction.MsgBox("Wrong header information found. File may be corrupt. Aborting.");
				}
				else
				{
					FileSystem.Input(1, ref intNumChan);
					while (Module1.MaxChan < intNumChan)
						Module1.ExpandChanArray();
					var loopTo5 = (int)Math.Round(Conversion.Val(intNumChan.ToString()));
					for (intChan = 1; intChan <= loopTo5; intChan++)
					{
						for (intParam = 1; intParam <= 30; intParam++)
						{
							FileSystem.Input(1, ref Module1.ChanInfo[intChan, intParam]);
							if (Module1.ChanInfo[intChan, intParam] == "123456789012345678901234567890" | FileSystem.EOF(1))
							{
								Interaction.MsgBox("Unexpected EOF. Aborting.");
								Text = Module1.strProgTitle + Module1.strCurrFile;
								SetFormCaption();
								Module1.MarkChange();
								intChan = intNumChan;
								intParam = 30;
								break;

							}
							if (intParam == 10 & Module1.blnDebug & Strings.Len(Module1.ChanInfo[intChan, intParam]) != 16)
							{
								strBuff = strBuff;
							}
						}
					}
				}
			}
			int argStartProc2 = 98;
			int argEndProc3 = 100;
			int argVisible3 = 1;
			Module1.FormWait(ref argStartProc2, ref argEndProc3, ref argVisible3);
			// ************************************************SERVICE SEARCH SETTINGS
			if (!FileSystem.EOF(1))
			{
				FileSystem.Input(1, ref strMsg);
				if (strMsg != "SERVSEARCH")
				{
					Interaction.MsgBox("Wrong header information found for service search. File may be corrupt. Aborting.");
				}
				else
				{
					for (ChanNum = 0; ChanNum <= 15; ChanNum++)
					{
						for (cnt = 1; cnt <= 8; cnt++)
							FileSystem.Input(1, ref Module1.strSS[ChanNum, cnt]);
					}
				}
			}
			// **************FAVOURITES
			if (!FileSystem.EOF(1))
			{
				FileSystem.Input(1, ref strMsg);
				if (strMsg != "FAV")
				{
					Interaction.MsgBox("Wrong header information for Favourites. File may be corrupt. ABorting");
				}
				else
				{
					FileSystem.Input(1, ref strMsg); // number of favourites
					intNumChan = (int)Math.Round(Conversion.Val(strMsg));
					if (intNumChan > Module1.MaxFavs)
						intNumChan = Module1.MaxFavs;
					var loopTo6 = intNumChan;
					for (intChan = 1; intChan <= loopTo6; intChan++)
					{
						for (intParam = 1; intParam <= 10; intParam++)
						{
							FileSystem.Input(1, ref strMsg);

							Module1.strFavs[intChan, intParam] = strMsg;
						}
					}
				}
			}

			if (!FileSystem.EOF(1))
			{
				FileSystem.Input(1, ref strMsg);
				if (strMsg == "IFEX")
				{
					// global IF data available, load it
					FileSystem.Input(1, ref strMsg);
					intParam = (int)Math.Round(Conversion.Val(strMsg));
					if (intParam >= 0)
					{
						Module1.strIFEX = new string[intParam + 1];
						var loopTo7 = intParam;
						for (intChan = 0; intChan <= loopTo7; intChan++)
						{
							FileSystem.Input(1, ref strMsg);
							Module1.strIFEX[intChan] = strMsg;
						}
					}
				}
			}
			// ***********************EXTENDED SERVICE SEARCH SETTINGS
			if (!FileSystem.EOF(1))
			{
				FileSystem.Input(1, ref strMsg);
				if (strMsg == "SSPXT")
				{
					for (x = 0; x <= 15; x++)
					{
						for (y = 0; y <= 8; y++)
						{
							FileSystem.Input(1, ref strMsg);
							Module1.strSSXT[x, y] = strMsg;
						}
					}

				}
			}
			else
			{
				for (x = 0; x <= 15; x++)
				{
					Module1.strSSXT[x, 1] = "1"; // agc
					Module1.strSSXT[x, 2] = "1"; // agc
					Module1.strSSXT[x, 3] = "0"; // p25 wait time
					Module1.strSSXT[x, 4] = "NONE"; // num tag
				}
			}
			// ***********************BAND PLAN SETTING
			if (!FileSystem.EOF(1))
			{
				FileSystem.Input(1, ref strMsg);
				if (strMsg == "BANDSET")
				{
					for (x = 0; x <= 1; x++)
					{
						for (y = 0; y <= 30; y++)
						{
							FileSystem.Input(1, ref strMsg);
							Module1.BandSet[y, x] = strMsg;
						}
					}
				}
			}
			// ***********************TGID LOCKOUT LIST
			if (!FileSystem.EOF(1))
			{
				strBuff = null;
				strBuff1 = null;
				FileSystem.Input(1, ref strMsg);
				if (strMsg == "GLIDFX")
				{
					FileSystem.Input(1, ref strMsg);
					intChan = (int)Math.Round(Conversion.Val(strMsg));
					Module1.GliDX = new string[intChan + 1, 2];
					var loopTo8 = intChan;
					for (x = 0; x <= loopTo8; x++)
					{
						FileSystem.Input(1, ref strBuff); // sysID
						FileSystem.Input(1, ref strBuff1); // TGID
						Module1.GliDX[x, 0] = strBuff;
						Module1.GliDX[x, 1] = strBuff1;
					}
				}
			}
			// *****************CUSTOM BAND PLAN SEARCH DATA
			if (!FileSystem.EOF(1))
			{
				FileSystem.Input(1, ref strMsg);
				if (strMsg == "CBPDATA")
				{
					for (x = 0; x <= 9; x++)
						FileSystem.Input(1, ref Module1.CBPData[x]);
				}
			}
			FileSystem.FileClose(1);
			// fix radiosetting(27), changed during different versions
			if (Strings.Len(Module1.RadioSetting[27]) != 1)
			{
				Module1.RadioSetting[27] = "A";
			}
			if (string.IsNullOrEmpty(Module1.RadioSetting[85])) // insert default backlight mode if not present
			{
				Module1.RadioSetting[85] = "KY";
			}
			if (string.IsNullOrEmpty(Module1.RadioSetting[109])) // set default state
			{
				Module1.RadioSetting[109] = "1";
			}
			// insert APCO settings if they are not already present
			for (intSite = 1; intSite <= Module1.MaxSystems; intSite++)
			{
				if (Module1.varSite[intSite, 0, 0, 3] == "1" & string.IsNullOrEmpty(Module1.varSite[intSite, 0, 0, 48]))
				{
					Module1.varSite[intSite, 0, 0, 48] = Module1.APCOMode;
					Module1.varSite[intSite, 0, 0, 49] = Module1.APCOThreshold;
				}
				else if (Conversion.Val(Module1.varSite[intSite, 0, 0, 3]) > 3d)
				{
					for (intGroup = 1; intGroup <= Module1.MaxGroups; intGroup++)
					{
						if (!string.IsNullOrEmpty(Module1.varSite[intSite, intGroup, 0, 5]) & string.IsNullOrEmpty(Module1.varSite[intSite, intGroup, 0, 26]))
						{
							Module1.varSite[intSite, intGroup, 0, 26] = Module1.APCOMode;
							Module1.varSite[intSite, intGroup, 0, 27] = Module1.APCOThreshold;
						}
					}
				}
			}
			int argStartProc3 = 0;
			int argEndProc4 = 1;
			int argVisible4 = 0;
			Module1.FormWait(ref argStartProc3, ref argEndProc4, ref argVisible4);
			Module1.strCurrFile = strFilename;
			Mod996.ConvLegacyBP(); // convert the old style motorola bandplan to new
								   // do some touching up
			if (string.IsNullOrEmpty(Module1.RadioSetting[90]))
			{
				Module1.RadioSetting[90] = "OFF,OFF,OFF,OFF,OFF,OFF,OFF,OFF,OFF,OFF"; // ALERT COLOR
				Module1.RadioSetting[91] = "0,0,0,0,0,0,0,0,0,0"; // light pattern
			}
			SetFormCaption();
			DrawFavMenu();
			DrawSystemTree();
			UpdateViewMode();
			if (My.MyProject.Forms.frmGPSSummary.Visible)
			{
				My.MyProject.Forms.frmGPSSummary.cmdLoadSystemList_Click(null, null);
			}
			Module1.blnChgSaved = true;
			return;
		abort:
			;

			int argStartProc4 = 0;
			int argEndProc5 = 1;
			int argVisible5 = 0;
			Module1.FormWait(ref argStartProc4, ref argEndProc5, ref argVisible5);
			if (Information.Err().Number != 32755) // if the user didnt click cancel
			{
				strBuff = Information.Err().Description;
				if (Information.Err().Number == 62)
				{
					strBuff = "(File is truncated)";
				}
				strMsg = ((int)Interaction.MsgBox("Serious error occured while trying to load this file", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical), "Error " + Information.Err().Number + strBuff)).ToString();
			}
			if (FileSystem.FreeFile() != 1)
			{
				FileSystem.FileClose(1);
			}
			return;
		}
		public int GetNumChan(ref int intSite, ref int intGroup)
		{
			int GetNumChanRet = default;
			// returns number of valid channels in a conventional group
			int x;
			int y;
			y = 0;
			var loopTo = Module1.MaxChan;
			for (x = 1; x <= loopTo; x++)
			{
				if ((Module1.ChanInfo[x, 10] ?? "") == (Module1.varSite[intSite, intGroup, 0, 10] ?? ""))
				{
					y = y + 1;
				}
			}

			GetNumChanRet = y;
			return GetNumChanRet;
		}
		public void MakeBrandNewConfig()
		{
			Module1.strCurrFile = "New Profile";
			InitMemoryArray();
			if (My.MyProject.Forms.frmCommsDownload.Visible == false & My.MyProject.Forms.Form1.Visible == false)
			{
				Visible = true;
			}
			ReadyForm();
			Module1.blnChgSaved = true;
			SetFormCaption();
			// Call frmSystemEditor.mnuCreateNewSystem_Click
		}
		public void LoadConvChanGrid()
		{
			// loads all of the relevant frequencies for a conventional system
			// into a grid.
			int intChannel, intRow, NumFreq;

			NumFreq = GetNumChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
			{
				var withBlock = grdConvChan;
				withBlock.Rows.Clear();
				if (Interaction.GetSetting("FreeSCAN", "Settings", "AltColour", "0") == "1")
				{
					// figure it out
					withBlock.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
				}
				else
				{
					withBlock.AlternatingRowsDefaultCellStyle.BackColor = grdAPCO.AlternatingRowsDefaultCellStyle.BackColor;
				}
				if (NumFreq == 0)
					return;
				withBlock.RowCount = NumFreq;
				intRow = 0;
			}
			var loopTo = Module1.MaxChan;
			for (intChannel = 1; intChannel <= loopTo; intChannel++)
			{
				if ((Module1.ChanInfo[intChannel, 10] ?? "") == (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10] ?? "")) // is this a valid channel?
				{
					LoadGridRow(ref intRow, intChannel);
					intRow += 1;
				}
			}

			try
			{
				if (grdConvChan.RowCount > 1 & Module1.intCurrentChannel < grdConvChan.RowCount & Module1.intCurrentChannel > 0)
				{
					grdConvChan.CurrentCell = grdConvChan[0, Module1.intCurrentChannel - 1];
				}
				else
				{
					grdConvChan.CurrentCell = grdConvChan[0, 0];
				}
			}
			catch
			{
				// meh
			}
		}

		public void LoadGridRow(ref int intRow, int intChannel)
		{
			if (Module1.blnDebug == false)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 73278


							Input:
							On Error Resume Next

							 */
			int intMode;
			// loads only one row in the grid
			blnBusy = true;
			grdConvChan[0, intRow].Value = Module1.ChanInfo[intChannel, 1]; // name
			double argdblFreq = Conversion.Val(Module1.ChanInfo[intChannel, 2]);
			grdConvChan[1, intRow].Value = Module1.FormatFreq(ref argdblFreq); // freq
			if (Conversion.Val(Module1.ChanInfo[intChannel, 5]) == 1d) // LO
			{
				grdConvChan[2, intRow].Value = 1;
			}
			else
			{
				grdConvChan[2, intRow].Value = 0;
			}

			// cts/dtcss mode
			intMode = (int)Math.Round(Conversion.Val(Module1.ChanInfo[intChannel, 9]));
			grdConvChan[3, intRow].Value = Module1.CTCSS[intMode];


			// TOne LO
			if (Conversion.Val(Module1.ChanInfo[intChannel, 11]) == 1d)
			{
				grdConvChan[4, intRow].Value = 1;
			}
			else
			{
				grdConvChan[4, intRow].Value = 0;
			}
			// attenution
			if (Conversion.Val(Module1.ChanInfo[intChannel, 6]) == 1d)
			{
				grdConvChan[5, intRow].Value = 1;
			}
			else
			{
				grdConvChan[5, intRow].Value = 0;
			}
			// pri
			if (Conversion.Val(Module1.ChanInfo[intChannel, 7]) == 1d)
			{
				grdConvChan[6, intRow].Value = 1;
			}
			else
			{
				grdConvChan[6, intRow].Value = 0;
			}

			// step size
			grdConvChan[7, intRow].Value = Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.ChanInfo[intChannel, 19])), 0];
			// modulation mode
			grdConvChan[8, intRow].Value = Module1.ModMode[(int)Math.Round(Conversion.Val(Module1.ChanInfo[intChannel, 4]))];
			// NAC
			grdConvChan[9, intRow].Value = Module1.ChanInfo[intChannel, 15];
			// Audio Type
			switch (Module1.ChanInfo[intChannel, 12] ?? "") // Audio Type
			{
				case var @case when @case == (0.ToString() ?? ""):
					grdConvChan[10, intRow].Value = "All";
					break;
				case var case1 when case1 == (1.ToString() ?? ""):
					grdConvChan[10, intRow].Value = "Analog Only";
					break;
				case var case2 when case2 == (2.ToString() ?? ""):
					grdConvChan[10, intRow].Value = "Digital Only";
					break;
			}

			// Alert Tone Type  
			switch (Conversion.Val(Module1.ChanInfo[intChannel, 8]))
			{
				case 0d:
					grdConvChan[11, intRow].Value = "0";
					break;
				default:
					grdConvChan[11, intRow].Value = Module1.ChanInfo[intChannel, 8];
					break;
			}
			// Alert Level

			switch (Conversion.Val(Module1.ChanInfo[intChannel, 13]))
			{
				case 0d:
					grdConvChan[12, intRow].Value = "0";
					break;
				default:
					if (Information.IsNumeric(Module1.ChanInfo[intChannel, 13]) == true)
					{
						grdConvChan[12, intRow].Value = Module1.ChanInfo[intChannel, 13];
					}
					else
					{
						grdConvChan[12, intRow].Value = "0";
						Module1.ChanInfo[intChannel, 13] = "0";
					}

					break;
			}

			// Alert COlor
			if (!string.IsNullOrEmpty(Module1.ChanInfo[intChannel, 17]) & Information.IsNumeric(Module1.ChanInfo[intChannel, 17]) == false)
			{
				grdConvChan[13, intRow].Value = Mod996.TCase(Module1.ChanInfo[intChannel, 17]);
			}
			else
			{
				grdConvChan[13, intRow].Value = "Off";
				Module1.ChanInfo[intChannel, 17] = "OFF";
			}

			// alert light pattern
			switch (Module1.ChanInfo[intChannel, 18] ?? "")
			{
				case "0":
					// on
					grdConvChan[14, intRow].Value = "On";
					break;
				case "1": // SLOW
					grdConvChan[14, intRow].Value = "Slow";
					break;
				case "2": // FAST
					grdConvChan[14, intRow].Value = "Fast";
					break;
				default:
					grdConvChan[14, intRow].Value = "On";
					Module1.ChanInfo[intChannel, 18] = "0";
					break;
			}

			// volume offset
			if (Conversion.Val(Module1.ChanInfo[intChannel, 20]) >= -3 & Conversion.Val(Module1.ChanInfo[intChannel, 20]) <= 3d)
			{
				grdConvChan[15, intRow].Value = Conversion.Val(Module1.ChanInfo[intChannel, 20]).ToString();
			}
			else
			{
				grdConvChan[15, intRow].Value = "0";
				Module1.ChanInfo[intChannel, 20] = "0";
			}
			// number tag
			if (!string.IsNullOrEmpty(Module1.ChanInfo[intChannel, 16]))
			{
				grdConvChan[16, intRow].Value = Module1.ChanInfo[intChannel, 16];
			}
			else
			{
				grdConvChan[16, intRow].Value = "None";
				Module1.ChanInfo[intChannel, 16] = "NONE";
			}
			// tape out
			if (Module1.ChanInfo[intChannel, 3] == "1")
			{
				grdConvChan[17, intRow].Value = true; // tapeout
			}
			else
			{
				grdConvChan[17, intRow].Value = false;
			}
			grdConvChan[18, intRow].Value = Module1.ChanInfo[intChannel, 14]; // comment
			blnBusy = false;
		}



		public void ReadyForm()
		{
			// this prepares the form, assuming it was just loaded up
			Module1.intCurrentGroup = 0;
			Module1.intCurrentSys = 0;
			DrawSystemTree();
			string argMode = "OFF";
			ViewMode(ref argMode);


		}
		public void DrawSystemTree()
		{
			if (Module1.blnDebug == false)
				;
			// Draws a map of the system on the tree
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 79518


							Input:
							On Error Resume Next

							 */
			int CSite, CGroup;
			int x, Gname;
			string GroupNodeIndex, TreeKey;
			string strMySite, strMyGroup;
			TreeNode noditem;
			var intUpdate = default(int);
			bool blnQuickDraw;
			int intSysCnt, intSysDrawn = default;
			int intSysIndex = 0;
			int intNodeIndex, intGrp;
			int intGroupNodeIndex;
			var SysOrder = new string[701, 5]; // 0=Index, 1=Name, 2=QK, 3=Type (short string MOT2)
			string SortMode;
			var GrpOrder = new string[278, 5];  // 0=Index, 1=Name, 2=QK, 3=Type (short string MOT2)'4=how many groups/sites
			int intGrpIndex = 0;
			int intGrpCnt;

			Cursor = Cursors.WaitCursor;

			// Preserve existing state of systems
			int OldNodeCount = treeSystems.GetNodeCount(false);
			var ExpandedSys = new string[OldNodeCount + 1];
			int ExpandedCount = 0;
			// Go through every node. If its expanded, remember its unique identifier
			var loopTo = OldNodeCount - 1;
			for (x = 0; x <= loopTo; x++)
			{
				if (treeSystems.Nodes[x].IsExpanded == true)
				{
					ExpandedSys[ExpandedCount] = Conversions.ToString(treeSystems.Nodes[x].Tag);
					ExpandedCount += 1;
				}
			}

			treeSystems.Nodes.Clear();
			treeSystems.Sorted = false;
			intNodeIndex = -1;
			intSysCnt = -1;
			treeSystems.BeginUpdate();
			string argintMessage = "";
			DispStat(ref argintMessage);
			if (Conversion.Val(Module1.RadioSetting[20]) == 0d)
			{
				Cursor = Cursors.Default;
				int argStartProc = 0;
				int argEndProc = 1;
				int argVisible = 0;
				Module1.FormWait(ref argStartProc, ref argEndProc, ref argVisible);
				string argintMessage1 = "Right click on left pane to create a new system";
				DispStat(ref argintMessage1);
			}

			// otherwise display systems
			// search entire memory
			// setup for quickdraw
			if (mnuQuickDrawAUto.Checked == true)
			{
				// are there more than 30 systems? if so then turn quick draw off
				blnQuickDraw = false;
				for (x = 1; x <= Module1.MaxSystems; x++)
				{
					if (Conversion.Val(Module1.varSite[x, 0, 0, 3]) > 0d)
					{
						intUpdate += 1;
					}

					if (intUpdate == 40)
					{
						blnQuickDraw = true;
						break;
					}
				}
				intUpdate = 0;
			}
			else if (mnuQuickDrawOff.Checked == true)
			{
				blnQuickDraw = false;
			}
			else
			{
				blnQuickDraw = true;
			}
			// determine how many systems need to be drawn
			SortMode = Interaction.GetSetting("FreeSCAN", "Settings", "SortOrder", "0");
			SysOrder = (string[,])GetSysArray(SortMode);
			intSysCnt = (int)Math.Round(Conversion.Val(SysOrder[0, 4]));



			// INITIAL DRAW AND DESTROY - WORK AROUND FOR BUG IN MS TREE
			if (intSysCnt > 0)
			{
				noditem = treeSystems.Nodes.Add("INIT");
				noditem = treeSystems.Nodes[0].Nodes.Add("INIT");
				treeSystems.EndUpdate();
				My.MyProject.Application.DoEvents();
				treeSystems.Nodes.Clear();
				treeSystems.BeginUpdate();
			}

			var loopTo1 = intSysCnt;
			for (x = 0; x <= loopTo1; x++)
			{
				// Begin drawing the tree for that site
				intSysIndex = (int)Math.Round(Conversion.Val(SysOrder[x, 0]));
				TreeKey = "S" + intSysIndex.ToString("D4"); // Key for first site would be S0001
				intNodeIndex += 1;

				noditem = treeSystems.Nodes.Add(SysKey(ref intSysIndex));
				treeSystems.Nodes[intNodeIndex].Tag = TreeKey;
				// HIGHLIGHT l/o systems
				if (Conversion.Val(Module1.varSite[intSysIndex, 0, 0, 2]) == 1d)
				{
					treeSystems.Nodes[intNodeIndex].ForeColor = Color.Red;
				}
				// trunk system highlighting
				if (mnuHighlightTrunkSys.Checked)
				{
					if (Module1.varSite[intSysIndex, 0, 0, 3] != "1")
					{
						treeSystems.Nodes[intNodeIndex].BackColor = Color.LightBlue;
					}
				}
				intSysDrawn += 1;
				// expand root
				// find out if there are any groups inside
				intGroupNodeIndex = -1;
				GrpOrder = (string[,])GetGroupArray(intSysIndex, SortMode);
				var loopTo2 = (int)Math.Round(Conversion.Val(GrpOrder[0, 4]));
				for (intGrp = 0; intGrp <= loopTo2; intGrp++) // loop through all possible groups and display them onscreen
				{
					CGroup = Conversions.ToInteger(GrpOrder[intGrp, 0]); // mem index for the group/site
					if (Module1.intCurrentSys == intSysIndex)
					{
						strMySite = TreeKey;
					}

					GroupNodeIndex = TreeKey + "G" + CGroup.ToString("D4");  // group keys will be S0001G0001
					if (Module1.intCurrentSys == intSysIndex & Module1.intCurrentGroup == CGroup)
					{
						strMyGroup = GroupNodeIndex;
					}
					treeSystems.Nodes[intNodeIndex].Nodes.Add(SiteKey(ref intSysIndex, ref CGroup));
					intGroupNodeIndex += 1;
					treeSystems.Nodes[intNodeIndex].Nodes[intGroupNodeIndex].Tag = GroupNodeIndex;
					{
						var withBlock = treeSystems.Nodes[intNodeIndex].Nodes[intGroupNodeIndex];

						// site highlighting
						if (mnuHighlightSite.Checked)
						{
							if (Conversion.Val(Module1.varSite[intSysIndex, CGroup, 0, 5]) == 3d)
							{
								withBlock.BackColor = Color.Yellow;
							}
						}
						// group highlighting
						if (mnuGroupHighlight.Checked)
						{
							if (Conversion.Val(Module1.varSite[intSysIndex, 0, 0, 3]) > 1d & Conversion.Val(Module1.varSite[intSysIndex, CGroup, 0, 5]) == 2d)
							{
								withBlock.BackColor = Color.LightGreen;
							}
						}
						// lockout highlighting
						if (Conversion.Val(Module1.varSite[intSysIndex, CGroup, 0, 3]) == 1d)
						{
							withBlock.ForeColor = Color.Red;
						}
					}
				}



			}

			if (blnQuickDraw == false)
			{
				treeSystems.ExpandAll();
			}
			else if (ExpandedCount > 0)
			{
				// Go through and expand previous systems that were expanded
				int CurrentNode;
				// Go through every node
				var loopTo3 = treeSystems.GetNodeCount(false) - 1;
				for (CurrentNode = 0; CurrentNode <= loopTo3; CurrentNode++)
				{
					var loopTo4 = ExpandedCount;
					for (x = 0; x <= loopTo4; x++) // Is this one of our nodes that was noted as being expanded? then expand it
					{
						if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(treeSystems.Nodes[CurrentNode].Tag, ExpandedSys[x], false)))
						{
							treeSystems.Nodes[CurrentNode].ExpandAll();
							x = ExpandedCount;
						}
					}
				}
			}

			if (intSysCnt == 0 | Module1.intCurrentSys == 0)
			{
				string argMode = "OFF";
				ViewMode(ref argMode);
			}
			treeSystems.EndUpdate();
			// this automatically select current group/systems
			Module1.UpdateTreeSelection();
			Cursor = Cursors.Default;
			treeSystems.EndUpdate();

		}

		public string SysKey(ref int intSystem)
		{
			string SysKeyRet = default;
			string strKey;
			strKey = null;
			// system type
			if (mnuShowSysType.Checked == true)
			{
				strKey = "[" + Module1.SysType[(int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 3])), 1] + "] ";
			}


			strKey = strKey + Module1.varSite[intSystem, 0, 0, 1];
			// Adds the quicklockout key to a system
			if (mnuShowQK.Checked == true)
			{
				if (!string.IsNullOrEmpty(Module1.varSite[intSystem, 0, 0, 4]) & Module1.varSite[intSystem, 0, 0, 4] != ".")
				{
					strKey += " [" + Module1.varSite[intSystem, 0, 0, 4] + "] ";
				}
			}
			SysKeyRet = strKey;
			return SysKeyRet;
		}
		public string SiteKey(ref int intSystem, ref int intSite)
		{
			string SiteKeyRet = default;
			string strKey;
			strKey = null;
			// Adds the quicklockout key to a site


			if (mnuShowSysType.Checked == true & Conversion.Val(Module1.varSite[intSystem, intSite, 0, 5]) == 3d)
			{
				strKey = "[" + Module1.SiteType[(int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 9])), 1] + "] ";
			}
			else if (mnuShowSysType.Checked == true)
			{
				strKey = "[GRP] ";
			}

			strKey = strKey + Module1.varSite[intSystem, intSite, 0, 1];
			if (mnuShowQK.Checked == true)
			{
				if (!string.IsNullOrEmpty(Module1.varSite[intSystem, intSite, 0, 2]) & Module1.varSite[intSystem, intSite, 0, 2] != ".")
				{
					strKey += " [" + Module1.varSite[intSystem, intSite, 0, 2] + "] ";
				}
			}
			SiteKeyRet = strKey;
			return SiteKeyRet;
		}








		private void chkControlChanOnly_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;

			string argstrValue = ((int)chkControlChanOnly.CheckState).ToString();
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8] = Module1.MakeBinary(ref argstrValue).ToString();
			Module1.MarkChange();
		}






		private void chkConvGroupLockout_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 3] = ((int)chkConvGroupLockout.CheckState).ToString();
			UpdateDisplayNode(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
			Module1.MarkChange();
		}


		private void chkDataSkip_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;

			string argstrValue = ((int)chkDataSkip.CheckState).ToString();
			Module1.varSite[Module1.intCurrentSys, 0, 0, 9] = Module1.MakeBinary(ref argstrValue).ToString();
			Module1.MarkChange();

		}


		private void chkICall_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			Module1.MarkChange();

			string argstrValue = ((int)chkICall.CheckState).ToString();
			Module1.varSite[Module1.intCurrentSys, 0, 0, 15] = Module1.MakeBinary(ref argstrValue).ToString();
		}


		private void chkMotDigEndCode_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			Module1.MarkChange();

			string argstrValue = ((int)chkMotDigEndCode.CheckState).ToString();
			Module1.varSite[Module1.intCurrentSys, 0, 0, 27] = Module1.MakeBinary(ref argstrValue).ToString();
		}


		private void chkMotStatusBit_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy)
				return;
			Module1.MarkChange();

			string argstrValue = ((int)chkMotStatusBit.CheckState).ToString();
			Module1.varSite[Module1.intCurrentSys, 0, 0, 12] = Module1.MakeBinary(ref argstrValue).ToString();
		}


		private void chkQGLCnv_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			short index = chkQGLCnv.GetIndex((CheckBox)eventSender);
			// save the entire QK array
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 92792


							Input:
							On Error Resume Next

							 */
			if (blnBusy == true)
				return;

			string strQGL = null;
			int cnt;
			for (cnt = 1; cnt <= 10; cnt++)
				strQGL = strQGL + Conversion.Val(((int)chkQGLCnv[(short)cnt].CheckState).ToString());
			Module1.varSite[Module1.intCurrentSys, 0, 0, 8] = strQGL;
			Module1.MarkChange();
			string argintMessage = "Quick key " + index + " state saved.";
			DispStat(ref argintMessage);
		}


		private void chkQGLTrn_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			short index = chkQGLTrn.GetIndex((CheckBox)eventSender);
			// save the entire QK array
			if (Module1.blnDebug == false)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 93633


							Input:
							On Error Resume Next

							 */
			if (blnBusy == true)
				return;
			string strQGL = null;
			int cnt;
			for (cnt = 1; cnt <= 10; cnt++)
				strQGL = strQGL + Conversion.Val(((int)chkQGLTrn[(short)cnt].CheckState).ToString());
			Module1.varSite[Module1.intCurrentSys, 0, 0, 8] = strQGL;
			Module1.MarkChange();
			string argintMessage = "Quick key " + index + " state saved.";
			DispStat(ref argintMessage);
		}


		private void chkSiteLockedOut_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;

			string argstrValue = ((int)chkSiteLockedOut.CheckState).ToString();
			Module1.varSite[Module1.intCurrentSys, 0, 0, 2] = Module1.MakeBinary(ref argstrValue).ToString();
			Module1.MarkChange();
			int argintGroup = 0;
			UpdateDisplayNode(ref Module1.intCurrentSys, ref argintGroup);
		}


		private void chkSysGPSEnable_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy)
				return;
			string argstrValue = ((int)chkSysGPSEnable.CheckState).ToString();
			Module1.varSite[Module1.intCurrentSys, 0, 0, 22] = Module1.MakeBinary(ref argstrValue).ToString();
			Module1.MarkChange();
		}


		private void chkTGIDGroupLockout_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 3] = ((int)chkTGIDGroupLockout.CheckState).ToString();
			UpdateDisplayNode(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
			Module1.MarkChange();
		}



		private void chkTrnGPSEnable_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;

			string argstrValue = ((int)chkTrnGPSEnable.CheckState).ToString();
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 16] = Module1.MakeBinary(ref argstrValue).ToString();
			Module1.MarkChange();
		}


		private void chkTrnSiteAtt_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;

			string argstrValue = ((int)chkTrnSiteAtt.CheckState).ToString();
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7] = Module1.MakeBinary(ref argstrValue).ToString();
			Module1.MarkChange();
		}


		private void chkTrnSiteLO_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;

			string argstrValue = ((int)chkTrnSiteLO.CheckState).ToString();
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 3] = Module1.MakeBinary(ref argstrValue).ToString();
			Module1.MarkChange();
			UpdateDisplayNode(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
		}


		private void chkUseMotEndCode_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy)
				return;
			Module1.MarkChange();
			string argstrValue = ((int)chkUseMotEndCode.CheckState).ToString();
			Module1.varSite[Module1.intCurrentSys, 0, 0, 13] = Module1.MakeBinary(ref argstrValue).ToString();
		}



		private void cmbAPCO_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			short index = cmbAPCO.GetIndex((ComboBox)eventSender);
			if (blnBusy == true)
				return;
			Module1.MarkChange();
			// saves apco settings
			switch (index)
			{
				case 0: // conv
					Module1.varSite[Module1.intCurrentSys, 0, 0, 48] = cmbAPCO[0].Text;
					break;
				case 1:
					Module1.varSite[Module1.intCurrentSys, 0, 0, 49] = cmbAPCO[1].Text;
					break;
				case 2: // trunked
					Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 26] = cmbAPCO[2].Text;
					break;
				case 3:
					Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 27] = cmbAPCO[3].Text;
					break;
			}
		}






		private void cmbConvDelayTime_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 6] = cmbConvDelayTime.Text;
			Module1.MarkChange();
		}


		private void cmbConvGroupQuickKey_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = cmbConvGroupQuickKey.Text;
			UpdateDisplayNode(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
			Module1.MarkChange();
		}



		private void cmbConvHoldTime_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 5] = cmbConvHoldTime.Text;
			Module1.MarkChange();
		}


		private void cmbConvStartupKey_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 7] = cmbConvStartupKey.Text;
			Module1.MarkChange();
		}




		private void cmbQuickKey_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{

			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 4] = cmbQuickKey.Text;
			Module1.MarkChange();
			int argintGroup = 0;
			UpdateDisplayNode(ref Module1.intCurrentSys, ref argintGroup);

		}






		private void cmbSiteQK_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = cmbSiteQK.Text;
			UpdateDisplayNode(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
			Module1.MarkChange();
		}



		private void cmbTGIDGroupQuickkey_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = cmbTGIDGroupQuickkey.Text;
			UpdateDisplayNode(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
			Module1.MarkChange();
		}

		private void cmbTrnEmergAlertLevel_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (blnBusy)
				return;
			Module1.MarkChange();
			Module1.varSite[Module1.intCurrentSys, 0, 0, 26] = cmbTrnEmergAlertLevel.Text;
		}


		private void cmbTrnEmergAlertType_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy)
				return;
			Module1.MarkChange();
			Module1.varSite[Module1.intCurrentSys, 0, 0, 25] = cmbTrnEmergAlertType.Text;
		}



		private void cmbTrnModMode_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6] = cmbTrnModMode.Text;
			Module1.MarkChange();
		}


		private void cmbTrnSiteHoldTime_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 4] = cmbTrnSiteHoldTime.Text;
			Module1.MarkChange();
		}


		private void cmbTrnSiteStartupKey_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 12] = cmbTrnSiteStartupKey.Text;
			Module1.MarkChange();
		}


		private void cmbTrnSiteType_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{

			// enable disable tabs first
			// enable APCO band plan tab
			Frame9.Visible = false;
			tabTrunkSite.TabPages[2].Enabled = false;
			int cnt;
			string strBuff;
			strBuff = cmbTrnSiteType.Text;
			if ((strBuff ?? "") == (Module1.SiteType[4, 0] ?? "") | (strBuff ?? "") == (Module1.SiteType[5, 0] ?? "") | (strBuff ?? "") == (Module1.SiteType[13, 0] ?? ""))
			{
				Frame9.Visible = true;
			}
			if ((strBuff ?? "") == (Module1.SiteType[6, 0] ?? "") | (strBuff ?? "") == (Module1.SiteType[15, 0] ?? "") | (strBuff ?? "") == (Module1.SiteType[14, 0] ?? ""))
			{
				tabTrunkSite.TabPages[2].Enabled = true;
			}
			if ((strBuff ?? "") == (Module1.SiteType[9, 0] ?? "") | (strBuff ?? "") == (Module1.SiteType[10, 0] ?? "") | (strBuff ?? "") == (Module1.SiteType[11, 0] ?? "") | (strBuff ?? "") == (Module1.SiteType[12, 0] ?? ""))
			{
				chkControlChanOnly.Enabled = false;
			}
			else
			{
				chkControlChanOnly.Enabled = true;
			}

			if (blnBusy == true)
				return;

			for (cnt = 0; cnt <= 16; cnt++)
			{
				if ((cmbTrnSiteType.Text ?? "") == (Module1.SiteType[cnt, 0] ?? ""))
				{
					Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9] = cnt.ToString();
					break;
				}
			}
			UpdateDisplayNode(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
			Module1.MarkChange();

		}

		public void UpdateDisplayNode(ref int intSys, ref int intGroup)
		{

			// updates one display node rather than redrawing the entire tree
			int intCnt;
			string strKey;
			string strBuff;
			int intSysNode, intGrpNode, intGrpNodeCnt, intSysNodeCnt;
			TreeNode varNode;
			if (Module1.blnDebug == false)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 106693


							Input:
							On Error Resume Next

							 */
			if (intGroup == 0)  // iterate through all system nodes
			{
				foreach (TreeNode currentVarNode in treeSystems.Nodes)
				{
					varNode = currentVarNode;
					strKey = Conversions.ToString(varNode.Tag);
					strBuff = Strings.Left(strKey, 5);
					intSysNode = (int)Math.Round(Conversion.Val(Strings.Right(strBuff, 4)));
					if (intSysNode == intSys) // update system name
					{
						varNode.Text = SysKey(ref intSys);
						// color
						if (Module1.varSite[intSys, 0, 0, 2] == "1")
						{
							varNode.ForeColor = Color.Red;
						}
						else
						{
							varNode.ForeColor = Color.Black;
						}
						return;
					}
				}
			}
			else if (intGroup > 0) // iterate through all group/site nodes
			{
				{
					var withBlock = treeSystems;
					var loopTo = withBlock.Nodes.Count;
					for (intSysNodeCnt = 0; intSysNodeCnt <= loopTo; intSysNodeCnt++)  // loop through every parent node
					{
						if (Conversion.Val(Mod996.OldMid(Conversions.ToString(withBlock.Nodes[intSysNodeCnt].Tag), 2, 4)) == intSys)  // is this the right parent node?
						{
							var loopTo1 = withBlock.Nodes[intSysNodeCnt].Nodes.Count;
							for (intGrpNodeCnt = 0; intGrpNodeCnt <= loopTo1; intGrpNodeCnt++)        // loop through every sub node
							{
								// get the site & group numbers
								strKey = Conversions.ToString(withBlock.Nodes[intSysNodeCnt].Nodes[intGrpNodeCnt].Tag);
								strBuff = Strings.Left(strKey, 5);
								intSysNode = (int)Math.Round(Conversion.Val(Strings.Right(strBuff, 4)));
								intGrpNode = (int)Math.Round(Conversion.Val(Strings.Right(strKey, 4)));
								// is this the one we are interested in??
								if (intGrpNode == intGroup)
								{
									varNode = withBlock.Nodes[intSysNodeCnt].Nodes[intGrpNodeCnt];
									varNode.Text = SiteKey(ref intSys, ref intGroup);
									if (Module1.varSite[intSys, intGroup, 0, 3] == "1")
									{
										varNode.ForeColor = Color.Red;
									}
									else
									{
										varNode.ForeColor = Color.Black;
									}
									return;
								}
							}
						}
					}
				}
			}
		}

		public string MakeItKosherCTCSS(ref string intMode)
		{
			string MakeItKosherCTCSSRet = default;
			int x, intNewMode = default;
			// takes a ctcss from user mode and translater
			// to radio code
			for (x = 1; x <= 231; x++)
			{
				if ((Strings.Trim(Strings.UCase(intMode)) ?? "") == (Strings.UCase(Module1.CTCSS[x]) ?? "") & !string.IsNullOrEmpty(Module1.CTCSS[x]))
				{
					intNewMode = x;
					x = 231;
				}
			}

			MakeItKosherCTCSSRet = intNewMode.ToString();
			return MakeItKosherCTCSSRet;
		}
		public string DispStat(ref string intMessage)
		{
			string DispStatRet = default;
			// writes information to the status bar
			DispStatRet = null;
			StatusBar.Items[0].Text = intMessage;
			return DispStatRet;
		}



		// UPGRADE_WARNING: ComboBox event cmbTrnSysType.Change was upgraded to cmbTrnSysType.TextChanged which has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="DFCDE711-9694-47D7-9C50-45A99CD8E91E"'
		private void cmbTrnSysType_TextChanged(object eventSender, EventArgs eventArgs)
		{
			if ((cmbTrnSysType.Text ?? "") == (Module1.SysType[2, 0] ?? ""))
			{
				cmdEditFleetMap.Enabled = true;
			}
			else
			{
				cmdEditFleetMap.Enabled = false;
			}
		}


		private void cmbTrnSysType_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if ((cmbTrnSysType.Text ?? "") == (Module1.SysType[2, 0] ?? ""))
			{
				cmdEditFleetMap.Enabled = true;
			}
			else
			{
				cmdEditFleetMap.Enabled = false;
			}

			if (blnBusy == true)
				return;
			// change the system type, and the sites below it
			int intSite, intSysType, intSiteType;

			// has the system type changed?
			intSysType = (int)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 3]));
			if (cmbTrnSysType.SelectedIndex + 2 == intSysType)
			{
				// system type has stayed the same, dont do anything
				return;
			}

			// reset site types for every site, mabey there should be a warning?
			intSiteType = (int)Interaction.MsgBox("Caution: Changing the system type will change all the site types within that system. Are you sure you want to continue?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Exclamation), "Caution");
			if (intSiteType == 7) // user backed out
			{
				return;
			}
			// reset system type
			Module1.varSite[Module1.intCurrentSys, 0, 0, 3] = (cmbTrnSysType.SelectedIndex + 2).ToString();

			switch (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] ?? "")
			{
				case var @case when @case == (2.ToString() ?? ""): // mot type i
					intSiteType = 7;
					break;
				case var case1 when case1 == (3.ToString() ?? ""): // mot type 2
					intSiteType = 1;
					break;
				case var case2 when case2 == (4.ToString() ?? ""): // edacs , wide
					intSiteType = 10;
					break;
				case var case3 when case3 == (5.ToString() ?? ""): // edacs scat
					intSiteType = 11;
					break;
				case var case4 when case4 == (6.ToString() ?? ""): // ltr
					intSiteType = 12;
					break;
				case var case5 when case5 == (7.ToString() ?? ""):
					intSiteType = 14;
					break;
				case var case6 when case6 == (8.ToString() ?? ""):
					intSiteType = 15;
					break;
				case var case7 when case7 == (9.ToString() ?? ""): // mototrbo
					intSiteType = 17;
					break;
				case var case8 when case8 == (10.ToString() ?? ""): // dmr
					intSiteType = 18;
					break;
			}
			for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
			{
				if (Module1.varSite[Module1.intCurrentSys, intSite, 0, 5] == "3") // this is a site, change it
				{
					Module1.varSite[Module1.intCurrentSys, intSite, 0, 9] = intSiteType.ToString();
				}
			}
			DrawSystemTree();
		}


		private void cmbTrunkSysDelay_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			// delay time
			if (blnBusy == true)
				return;
			Module1.MarkChange();
			Module1.varSite[Module1.intCurrentSys, 0, 0, 6] = cmbTrunkSysDelay.Text;
		}



		private void cmdAutoCalcBP_Click(object eventSender, EventArgs eventArgs)
		{
			bool argblnSilent = false;
			Mod996.AutoCalcUpper(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref argblnSilent);
			Module1.MarkChange();
			string argDest = "TRUNKSITESETUP";
			LoadData(ref argDest);
		}


		private void cmdConvChanMoveUp_Click(object eventSender, EventArgs eventArgs)
		{
			// moved a channel up in memory and display
			var tempchan = new string[31];
			int intParam, intCurrChan;
			int intPrevChan;

			if (Module1.intCurrentChannel <= 1)
			{
			}

			else
			{
				intCurrChan = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref Module1.intCurrentChannel);
				int argintChan = Module1.intCurrentChannel - 1;
				intPrevChan = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref argintChan);
				// swap it with the channel above and redraw
				for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
				{
					// copy the existing into a buffer
					tempchan[intParam] = Module1.ChanInfo[intCurrChan, intParam];
					// 'now copy the one above it into its space
					Module1.ChanInfo[intCurrChan, intParam] = Module1.ChanInfo[intPrevChan, intParam];
					// now copy the temp one into the previous used slot
					Module1.ChanInfo[intPrevChan, intParam] = tempchan[intParam];
				}

				Module1.intCurrentChannel = Module1.intCurrentChannel - 1;

				if (frmGroupTrunk.Visible == true)
				{
					LoadTrunkChanGrid();
					grdTGID.CurrentCell = grdTGID[0, Module1.intCurrentChannel - 1];
				}
				else
				{
					LoadConvChanGrid();
					grdConvChan.CurrentCell = grdConvChan[0, Module1.intCurrentChannel - 1];
				}

			}
			Module1.MarkChange();
		}

		private void cmdConvChannelMoveDown_Click(object eventSender, EventArgs eventArgs)
		{
			// moved a channel down in memory and display
			var tempchan = new string[31];
			int intParam, intCurrChan;
			int intNextChan;
			int RowCount;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 116945


							Input:
							On Error Resume Next

							 */
			if (frmGroupTrunk.Visible == false)
			{
				RowCount = grdConvChan.RowCount;
			}
			else
			{
				RowCount = grdTGID.RowCount;
			}
			if (Module1.intCurrentChannel == RowCount)
			{
				return;
			}
			// swap it with the channel below and redraw
			intCurrChan = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref Module1.intCurrentChannel);
			int argintChan = Module1.intCurrentChannel + 1;
			intNextChan = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref argintChan);
			// swap it with the channel above and redraw
			for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
			{
				// copy the current one into a buffer
				tempchan[intParam] = Module1.ChanInfo[intCurrChan, intParam];
				// 'now copy the destination it into the current one
				Module1.ChanInfo[intCurrChan, intParam] = Module1.ChanInfo[intNextChan, intParam];
				// now copy the temp one into the destination slot
				Module1.ChanInfo[intNextChan, intParam] = tempchan[intParam];
			}

			if (Module1.intCurrentChannel < RowCount)
			{
				Module1.intCurrentChannel += 1;
			}
			if (frmGroupTrunk.Visible == true)
			{
				LoadTrunkChanGrid();
				grdTGID.CurrentCell = grdTGID[0, Module1.intCurrentChannel - 1];
			}
			else
			{
				LoadConvChanGrid();
				grdConvChan.CurrentCell = grdConvChan[0, Module1.intCurrentChannel - 1];
			}
			Module1.MarkChange();
		}

		private void cmdConvGrab_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			// If frmDupesN_N.Visible = True Then frmDupesN_N.Visible = False
			My.MyProject.Forms.frmParse.Visible = true;

		}

		private void cmdDeleteConvChan_Click(object eventSender, EventArgs eventArgs)
		{
			// delete the highlighted channel from memory
			int Response;
			string strMsg;
			int intChan;
			int NumChan;
			int intParam;
			BuildGridArray();

			if (intGridSel is Array) // do multi channel delete, otherwise single channel
			{
				if (WarnDelete)
				{
					strMsg = "Are you sure you want to delete? " + (Information.UBound(intGridSel) + 1) + " channel(s) selected.";
					Response = (int)Interaction.MsgBox(strMsg, (MsgBoxStyle)((int)MsgBoxStyle.OkCancel + (int)MsgBoxStyle.Exclamation), "Delete Channels?");
				}
				else
				{
					Response = 1;
				}

				switch (Response)
				{
					case 2: // cancel
						return;
					case 1: // delete
						{
							// nuke the channels
							NumChan = Information.UBound(intGridSel);
							var NukeArray = new int[NumChan + 1];
							var loopTo = NumChan;
							for (intChan = 0; intChan <= loopTo; intChan++)
							{
								int argintChan = intGridSel[intChan] + 1;
								NukeArray[intChan] = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref argintChan);
							}
							var loopTo1 = NumChan;
							for (intChan = 0; intChan <= loopTo1; intChan++)
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
									Module1.ChanInfo[NukeArray[intChan], intParam] = null;
								strMsg = "";
							}
							string argintMessage = NumChan + 1 + " channels deleted.";
							DispStat(ref argintMessage);
							Module1.intCurrentChannel = 1;
							LoadConvChanGrid();
							Module1.MarkChange();
							break;
						}
				}
				return;
			}

		}

		public void WipeConvChan(ref int intsite, ref int intgroup, ref int intChan)
		{
			// wipes a channel from memory, by moving everything in memory up one spot
			int x;
			int intChanNum;
			intChanNum = Module1.GetRealChan(ref intsite, ref intgroup, ref intChan);
			for (x = 0; x <= Module1.MaxChanSetting; x++)
				Module1.ChanInfo[intChanNum, x] = null;
			Module1.intCurrentChannel = 1;
			Module1.varSite[intsite, intgroup, 0, 34] = "1";
			Module1.blnChgSaved = false;
		}



		private void cmdDelTGID_Click(object eventSender, EventArgs eventArgs)
		{
			// delete the highlighted channel from memory
			int Response;
			string strMsg;
			int intChan;
			int NumChan;
			int intParam;
			BuildGridArray();

			if (intGridSel is Array) // do multi channel delete, otherwise single channel
			{
				if (WarnDelete)
				{
					strMsg = "Are you sure you want to delete? " + (Information.UBound(intGridSel) + 1) + " channel(s) selected.";
					Response = (int)Interaction.MsgBox(strMsg, (MsgBoxStyle)((int)MsgBoxStyle.OkCancel + (int)MsgBoxStyle.Exclamation), "Delete Channels?");
				}
				else
				{
					Response = 1;
				}

				switch (Response)
				{
					case 2: // cancel
						return;
					case 1: // delete
						{
							// nuke the channels
							NumChan = Information.UBound(intGridSel);
							var NukeArray = new int[NumChan + 1];
							var loopTo = NumChan;
							for (intChan = 0; intChan <= loopTo; intChan++)
							{
								int argintChan = intGridSel[intChan] + 1;
								NukeArray[intChan] = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref argintChan);
							}
							var loopTo1 = NumChan;
							for (intChan = 0; intChan <= loopTo1; intChan++)
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
									Module1.ChanInfo[NukeArray[intChan], intParam] = null;
								strMsg = "";
							}
							string argintMessage = NumChan + 1 + " channels deleted.";
							DispStat(ref argintMessage);
							Module1.intCurrentChannel = 1;
							LoadTrunkChanGrid();
							Module1.MarkChange();
							break;
						}
				}
				return;
			}
		}


		private void cmdEditFleetMap_Click(object eventSender, EventArgs eventArgs)
		{
			string argMode = "FleetMap";
			ViewMode(ref argMode);

		}



		private void cmdEZGrabTGID_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			if (My.MyProject.Forms.frmDupeN_N.Visible == true)
				My.MyProject.Forms.frmDupeN_N.Visible = false;
			My.MyProject.Forms.frmParseTGID.Visible = true;

		}

		private void cmdEZGrabTrunk_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			if (My.MyProject.Forms.frmDupeN_N.Visible == true)
				My.MyProject.Forms.frmDupeN_N.Visible = false;
			My.MyProject.Forms.frmParseTrunk.Visible = true;

		}

		private void cmdFreegQK_Click(object eventSender, EventArgs eventArgs)
		{
			short index = cmdFreeGQK.GetIndex((Button)eventSender);
			// finds an unused groups QK
			int intGrp, intQK;
			var blnFound = default(bool);
			int intQKFound = default, intSite;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 125697


							Input:
							On Error Resume Next

							 */
			if (index < 2) // use group quick key mode
			{
				for (intQK = 0; intQK <= 9; intQK++)
				{
					blnFound = true;
					for (intGrp = 1; intGrp <= Module1.MaxGroups; intGrp++)
					{
						if (Conversion.Val(Module1.varSite[Module1.intCurrentSys, intGrp, 0, 2]) == intQK & Module1.varSite[Module1.intCurrentSys, intGrp, 0, 2] != ".")
						{
							if (Module1.varSite[Module1.intCurrentSys, intGrp, 0, 5] == "1" | Module1.varSite[Module1.intCurrentSys, intGrp, 0, 5] == "2")
							{
								blnFound = false;
								intGrp = Module1.MaxGroups;
							}
						}
					}
					if (blnFound == true)
					{
						intQKFound = intQK;
						intQK = 9;
					}
				}
				if (blnFound == true)
				{
					Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = intQKFound.ToString();
					if (index == 0)
					{
						cmbConvGroupQuickKey.SelectedIndex = intQKFound + 1;
					}
					else
					{
						cmbTGIDGroupQuickkey.SelectedIndex = intQKFound + 1;
					}
				}
				else
				{
					Interaction.MsgBox("Sorry, but there are no unused group Quick Keys available.");
				}
			}
			else if (index == 2 | index == 4)  // use system/site quick key mode
			{
				for (intQK = 0; intQK <= 99; intQK++)
				{
					blnFound = true;
					// search for site, then groups within those sites for an unused quick key
					for (intSite = 1; intSite <= Module1.MaxSystems; intSite++)
					{
						if (Module1.varSite[intSite, 0, 0, 3] == "1") // check this conv system
						{
							if (Conversion.Val(Module1.varSite[intSite, 0, 0, 4]) == intQK & Module1.varSite[intSite, 0, 0, 4] != ".")
							{
								blnFound = false;
								intSite = Module1.MaxSystems;
							}
						}
						else if (Conversion.Val(Module1.varSite[intSite, 0, 0, 3]) > 1d)  // search trunked site
						{
							for (intGrp = 1; intGrp <= Module1.MaxGroups; intGrp++)
							{
								if (Module1.varSite[intSite, intGrp, 0, 5] == "3") // this is a trunked site ,check the QK
								{
									if (Conversion.Val(Module1.varSite[intSite, intGrp, 0, 2]) == intQK & Module1.varSite[intSite, intGrp, 0, 2] != ".")
									{
										blnFound = false;
										intGrp = Module1.MaxGroups;
										intSite = Module1.MaxSystems;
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
				if (blnFound == true & Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "1") // a free qk available, assign to conv site
				{
					Module1.varSite[Module1.intCurrentSys, 0, 0, 4] = intQKFound.ToString();
					cmbQuickKey.SelectedIndex = intQKFound + 1;
					int argintGroup = 0;
					UpdateDisplayNode(ref Module1.intCurrentSys, ref argintGroup);
				}
				else if (blnFound == true)  // assign to trunked system
				{
					Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = intQKFound.ToString();
					cmbSiteQK.SelectedIndex = intQKFound + 1;
					UpdateDisplayNode(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
				}
				else // no free system/site key was found
				{
					Interaction.MsgBox("Sorry, but there are no free system/site quick keys available.");
				}
			}
		}

		private void cmdJust_Click(object eventSender, EventArgs eventArgs)
		{
			short index = cmdJust.GetIndex((Button)eventSender);
			if (blnBusy == true)
				return;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 130615


							Input:
							On Error Resume Next

							 */
			int Response;
			string strMsg;
			int intParam, intRow, intStartrow, intEndRow, intChan, intBuff;
			var NukeArray = new float[1001];
			string strDir;
			BuildGridArray();
			if (intGridSel is Array == false)
				return;

			// build an array of channels that need to be done
			var loopTo = Information.UBound(intGridSel);
			for (intRow = 0; intRow <= loopTo; intRow++)
			{
				int argintChan = intGridSel[intRow] + 1;
				NukeArray[intRow] = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref argintChan);
			}
			// select direction to justify channels
			switch (index)
			{
				case 0:
					strDir = "L";
					break;
				case 1:
					strDir = "C";
					break;
				default:
					strDir = "R";
					break;
			}

			var loopTo1 = Information.UBound(intGridSel);
			for (intChan = 0; intChan <= loopTo1; intChan++)
			{
				// perform ACTIO HERE

				Module1.ChanInfo[(int)Math.Round(NukeArray[intChan]), 1] = My.MyProject.Forms.frmJust.Justify(ref Module1.ChanInfo[(int)Math.Round(NukeArray[intChan]), 1], ref strDir);
				var tmp = intGridSel;
				int argintRow = tmp[intChan];
				LoadGridRow(ref argintRow, (int)Math.Round(NukeArray[intChan]));
			}

			grdConvChan.CurrentCell = grdConvChan[0, intGridSel[0]];
			Module1.MarkChange();
		}

		private void cmdJustCnvGrp_Click(object eventSender, EventArgs eventArgs)
		{
			short index = cmdJustCnvGrp.GetIndex((Button)eventSender);
			string strDir;
			switch (index)
			{
				case 0:
					strDir = "L";
					break;
				case 1:
					strDir = "C";
					break;
				default:
					strDir = "R";
					break;
			}
			{
				var withBlock = txtConvGroupName;

				string argstrName = withBlock.Text;
				withBlock.Text = My.MyProject.Forms.frmJust.Justify(ref argstrName, ref strDir);
				withBlock.Text = argstrName;
			}
		}

		private void cmdJustCnvSys_Click(object eventSender, EventArgs eventArgs)
		{
			short index = cmdJustCnvSys.GetIndex((Button)eventSender);
			string strDir;
			switch (index)
			{
				case 0:
					strDir = "L";
					break;
				case 1:
					strDir = "C";
					break;
				default:
					strDir = "R";
					break;
			}
			{
				var withBlock = txtSiteName;

				string argstrName = withBlock.Text;
				withBlock.Text = My.MyProject.Forms.frmJust.Justify(ref argstrName, ref strDir);
				withBlock.Text = argstrName;
			}
		}

		private void cmdJustTGID_Click(object eventSender, EventArgs eventArgs)
		{
			short index = cmdJustTGID.GetIndex((Button)eventSender);
			string strDir;
			switch (index)
			{
				case 0:
					strDir = "L";
					break;
				case 1:
					strDir = "C";
					break;
				default:
					strDir = "R";
					break;
			}
			{
				var withBlock = txtTGIDGroupName;

				string argstrName = withBlock.Text;
				withBlock.Text = My.MyProject.Forms.frmJust.Justify(ref argstrName, ref strDir);
				withBlock.Text = argstrName;
			}
		}

		private void cmdJustTGIDChan_Click(object eventSender, EventArgs eventArgs)
		{
			short index = cmdJustTGIDChan.GetIndex((Button)eventSender);
			if (blnBusy == true)
				return;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 134215


							Input:
							On Error Resume Next

							 */
			int Response;
			string strMsg;
			int intParam, intRow, intStartrow, intEndRow, intChan, intBuff;
			var NukeArray = new float[1001];
			string strDir;
			BuildGridArray();
			if (intGridSel is Array == false)
				return;
			intBuff = -1;
			// build an array of channels that need to be done
			var loopTo = Information.UBound(intGridSel);
			for (intRow = 0; intRow <= loopTo; intRow++)
			{
				intBuff = intBuff + 1;
				int argintChan = intGridSel[intRow] + 1;
				NukeArray[intRow] = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref argintChan);
			}


			// select direction to justify channels
			switch (index)
			{
				case 0:
					strDir = "L";
					break;
				case 1:
					strDir = "C";
					break;
				default:
					strDir = "R";
					break;
			}
			blnBusy = true;
			var loopTo1 = Information.UBound(intGridSel);
			for (intChan = 0; intChan <= loopTo1; intChan++)
			{
				// perform ACTIO HERE
				Module1.ChanInfo[(int)Math.Round(NukeArray[intChan]), 1] = My.MyProject.Forms.frmJust.Justify(ref Module1.ChanInfo[(int)Math.Round(NukeArray[intChan]), 1], ref strDir);

				LoadTrunkChanGridRow(intGridSel[intChan], (int)Math.Round(NukeArray[intChan]));
			}
			blnBusy = false;
			grdTGID.CurrentCell = grdTGID[0, intGridSel[0]];
			Module1.MarkChange();

		}

		private void cmdJustTrnSite_Click(object eventSender, EventArgs eventArgs)
		{
			short index = cmdJustTrnSite.GetIndex((Button)eventSender);
			string strDir;
			switch (index)
			{
				case 0:
					strDir = "L";
					break;
				case 1:
					strDir = "C";
					break;
				default:
					strDir = "R";
					break;
			}
			{
				var withBlock = txtTrunkSiteName;

				string argstrName = withBlock.Text;
				withBlock.Text = My.MyProject.Forms.frmJust.Justify(ref argstrName, ref strDir);
				withBlock.Text = argstrName;
			}
		}

		private void cmdJustTrnSys_Click(object eventSender, EventArgs eventArgs)
		{
			short index = cmdJustTrnSys.GetIndex((Button)eventSender);
			string strDir;
			switch (index)
			{
				case 0:
					strDir = "L";
					break;
				case 1:
					strDir = "C";
					break;
				default:
					strDir = "R";
					break;
			}
			{
				var withBlock = txtTrunkSysName;

				string argstrName = withBlock.Text;
				withBlock.Text = My.MyProject.Forms.frmJust.Justify(ref argstrName, ref strDir);
				withBlock.Text = argstrName;
			}
		}

		private void cmdMoveDownTGID_Click(object eventSender, EventArgs eventArgs)
		{
			// moved a channel down in memory and display
			cmdConvChannelMoveDown_Click(cmdConvChannelMoveDown, new EventArgs());

		}

		private void cmdMoveUpTGID_Click(object eventSender, EventArgs eventArgs)
		{
			// moved a channel up in memory and display
			cmdConvChanMoveUp_Click(cmdConvChanMoveUp, new EventArgs());


		}


		private void cmdNewConvChannel_Click(object eventSender, EventArgs eventArgs)
		{
			// create a new conventional channel, ready it for editing
			// first check for max
			if (Module1.blnDebug == false)
				;
			// find a free space for a channel
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 137981


							Input:
							On Error Resume Next

							 */
			Module1.intCurrentChannel = Module1.InsertChanTop(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], true);
			if (Module1.intCurrentChannel == -1)
			{
				Interaction.MsgBox("There is no more memory available for additional channels. Delete some and try again.");
				// intCurrentChannel = 1
				return;
			}
			// setup basic channel settings
			Module1.ChanInfo[Module1.intCurrentChannel, 1] = "";
			Module1.ChanInfo[Module1.intCurrentChannel, 10] = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10]; // associate GID
			Module1.intCurrentChannel = Module1.FindChanNum(ref Module1.intCurrentChannel);

			// update grid display
			LoadConvChanGrid();
			grdConvChan.CurrentCell = grdConvChan[0, Module1.intCurrentChannel - 1];

			Module1.MarkChange();
		}



		private void cmdNewSite_Click(object eventSender, EventArgs eventArgs)
		{
			// Dim CreateNewSite As Object
			CreateNewSite();
		}

		private void cmdNewSys_Click(object eventSender, EventArgs eventArgs)
		{
			mnuCreateNewSystem_Click();

		}

		private void cmdNewTGID_Click(object eventSender, EventArgs eventArgs)
		{
			// create a new tgid channel, ready it for editing
			// first check for max
			if (Module1.blnDebug == false)
				;
			// find a free space for a channel
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 139961


							Input:
							On Error Resume Next

							 */
			Module1.intCurrentChannel = Module1.InsertChanTop(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], false);
			if (Module1.intCurrentChannel == -1)
			{
				Interaction.MsgBox("There is no more memory available for additional channels. Delete some and try again.");
				return;
			}
			// setup basic channel settings
			Module1.ChanInfo[Module1.intCurrentChannel, 1] = "";
			Module1.ChanInfo[Module1.intCurrentChannel, 10] = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10]; // associate GID
			Module1.intCurrentChannel = Module1.FindChanNum(ref Module1.intCurrentChannel);
			// update grid display
			LoadTrunkChanGrid();
			grdTGID.CurrentCell = grdTGID[0, Module1.intCurrentChannel - 1];
			Module1.MarkChange();
		}
		public void FormReSize()
		{
			// resizes controls on form to take advantage of screen size
			int StanHeight;
			int StanWidth, StanLeft;
			int StanTop;
			long argintPos = SplitContainer1.Height - 20;
			StanHeight = (int)Module1.MakePositive(ref argintPos);
			long argintPos1 = Width - 20;
			SplitContainer1.Width = (int)Module1.MakePositive(ref argintPos1);
			treeSystems.Height = StanHeight;
			long argintPos2 = SplitContainer1.Panel2.Width - 10;
			StanWidth = (int)Module1.MakePositive(ref argintPos2);
			// setup frames in right places
			if (blnBusy == true)
				return;
			StanLeft = 10;

			StanTop = treeSystems.Top + 3;
			{
				var withBlock = frmGroupConv;
				withBlock.Height = StanHeight;
				withBlock.Left = StanLeft;
				withBlock.Top = StanTop;
				withBlock.Width = StanWidth;
			}
			// TRUNKED TGID EDITING
			{
				var withBlock1 = frmGroupTrunk;
				withBlock1.Height = treeSystems.Height;
				withBlock1.Left = StanLeft;
				withBlock1.Top = StanTop;
				withBlock1.Width = StanWidth;
			}

			{
				var withBlock2 = frmTrunkSys;
				withBlock2.Height = treeSystems.Height;
				withBlock2.Left = StanLeft;
				withBlock2.Top = StanTop;
				withBlock2.Width = StanWidth;
			}

			{
				var withBlock3 = frmFleetMap;
				withBlock3.Height = treeSystems.Height;
				withBlock3.Left = StanLeft;
				withBlock3.Width = StanWidth;
				withBlock3.Top = StanTop;
			}

			{
				var withBlock4 = frmSiteOptConv[0];
				withBlock4.Height = treeSystems.Height;
				withBlock4.Left = StanLeft;
				withBlock4.Top = StanTop;
				withBlock4.Width = StanWidth;
			}
			{
				var withBlock5 = tabTrunkSite;
				withBlock5.Height = treeSystems.Height; // dont touch
				withBlock5.Left = StanLeft;
				withBlock5.Top = StanTop;
				withBlock5.Width = StanWidth;
			}
			{
				var withBlock6 = grdTrunkFreq;
				withBlock6.Height = treeSystems.Height - 70;
			}


		}

		private void cmdNewTrunkFreq_Click(object eventSender, EventArgs eventArgs)
		{
			// add another trunking frequency
			if (grdTrunkFreq.RowCount == Module1.MaxTrunkFreq)
			{
				Interaction.MsgBox("You are at the maximum number of " + Module1.MaxTrunkFreq + " frequencies. No more can be added.");
				return;
			}
			else
			{
				Module1.InsertTrunkFreq(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10]);
				string argDest = "TRUNKFREQ";
				LoadData(ref argDest);
				grdTrunkFreq.CurrentCell = grdTrunkFreq[0, grdTrunkFreq.RowCount - 1];
			}
			Module1.MarkChange();
		}

		private void cmdSaveAPCOBP_Click(object eventSender, EventArgs eventArgs)
		{

		}

		private void cmdSaveFleetMap_Click(object eventSender, EventArgs eventArgs)
		{
			// saves settings to memory with silent but deadly input checking
			int x;
			string strCustom = null;
			if ((Strings.UCase(cmbFleetMap.Text) ?? "") == (Strings.Trim("CUSTOM") ?? ""))
			{
				Module1.varSite[Module1.intCurrentSys, 0, 0, 16] = 16.ToString();
			}
			else
			{
				Module1.varSite[Module1.intCurrentSys, 0, 0, 16] = (Conversion.Val(cmbFleetMap.Text) - 1d).ToString();
			}

			// run through the block codes and encode them
			for (x = 0; x <= 7; x++)
				strCustom = strCustom + "!" + Conversion.Val(cmbSizeCode[(short)x].Text).ToString("00");
			Module1.varSite[Module1.intCurrentSys, 0, 0, 17] = strCustom;
			string argMode = "TrunkSysSetup";
			ViewMode(ref argMode);
			string argintMessage = "New fleet mapping saved.";
			DispStat(ref argintMessage);
			Module1.MarkChange();
		}


		public void ApplyTrunkFreq()
		{
			// save the data from the grid to site array
			int intRow, cnt;
			// first wipe out all existing frequencies for this system
			for (cnt = 1; cnt <= Module1.MaxTrunkFreq; cnt++)
			{
				if ((Module1.strTrunkFreq[cnt, 2] ?? "") == (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10] ?? ""))
				{
					// wipe it out
					Module1.strTrunkFreq[cnt, 0] = null; // frequency
					Module1.strTrunkFreq[cnt, 1] = null; // LCN
					Module1.strTrunkFreq[cnt, 2] = null; // group id
					Module1.strTrunkFreq[cnt, 3] = null; // lockout status
					Module1.strTrunkFreq[cnt, 4] = null;
					Module1.strTrunkFreq[cnt, 5] = null;
				}
			}
			if (grdTrunkFreq.RowCount != 0) // is there data present in the grid?
			{
				// varSite(intCurrentSys, 0, 0, 29) = CStr(grdTrunkFreq.RowCount)
				var loopTo = grdTrunkFreq.RowCount - 1;
				for (intRow = 0; intRow <= loopTo; intRow++)
				{
					// find a free spot in memory and save it there
					for (cnt = 1; cnt <= Module1.MaxTrunkFreq; cnt++)
					{
						if (string.IsNullOrEmpty(Module1.strTrunkFreq[cnt, 2]))
						{
							Module1.strTrunkFreq[cnt, 0] = Conversions.ToString(grdTrunkFreq[0, intRow].Value); // freq
							Module1.strTrunkFreq[cnt, 1] = Conversions.ToString(grdTrunkFreq[1, intRow].Value); // lcn
							Module1.strTrunkFreq[cnt, 2] = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10];
							// lo status
							string argstrValue = Conversions.ToString(grdTrunkFreq[2, intRow].Value);
							Module1.strTrunkFreq[cnt, 3] = Module1.MakeBinary(ref argstrValue).ToString();
							grdTrunkFreq[2, intRow].Value = argstrValue;
							Module1.strTrunkFreq[cnt, 4] = Conversions.ToString(grdTrunkFreq[4, intRow].Value); // Number Tag
							Module1.strTrunkFreq[cnt, 5] = Conversions.ToString(grdTrunkFreq[3, intRow].Value); // volume adjust
							break;
						}
					}
				}
			}
			Module1.MarkChange();
		}
		private void cmdSysGPS_Click(object eventSender, EventArgs eventArgs)
		{
			Enabled = false;
			GPS.LoadGPS(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 19], ref Module1.varSite[Module1.intCurrentSys, 0, 0, 20], ref Module1.varSite[Module1.intCurrentSys, 0, 0, 21]);
			My.MyProject.Forms.frmGPS.Visible = true;
			My.MyProject.Forms.frmGPS.Activate();
		}

		private void cmdToolBar_Click(object eventSender, EventArgs eventArgs)
		{
			short index = cmdToolBar.GetIndex((Button)eventSender);
			switch (index)
			{
				case 0: // new file
					mnuFileNew_Click(mnuFileNew, new EventArgs());
					break;
				case 1: // load file
					break;

				case 2: // save file
					break;

				case 3: // print
					break;

				case 4: // download
					mnuToolsDL_Click(mnuToolsDL, new EventArgs());
					break;
				case 5: // upload
					mnuToolsUL_Click(mnuToolsUL, new EventArgs());
					break;
				case 6: // control
					mnuToolsControl_Click(mnuToolsControl, new EventArgs());
					break;
			}
		}

		private void cmdTrnMoveDown_Click(object eventSender, EventArgs eventArgs)
		{
			string strOld, strNew;
			int intCol;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 149489


							Input:
							On Error Resume Next

							 */
			{
				var withBlock = grdTrunkFreq;


			}

		}

		private void cmdTrnMoveUp_Click(object eventSender, EventArgs eventArgs)
		{
			string strOld, strNew;
			int intCol;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 149831


							Input:
							On Error Resume Next

							 */
			{
				var withBlock = grdTrunkFreq;

			}
		}

		private void cmdTrnSiteEditGPS_Click(object eventSender, EventArgs eventArgs)
		{
			Enabled = false;
			GPS.LoadGPS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 13], ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 14], ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 15]);
			My.MyProject.Forms.frmGPS.Visible = true;
			My.MyProject.Forms.frmGPS.Activate();

		}


		private void frmSystemEditor_Activated(object eventSender, EventArgs eventArgs)
		{
			FormReSize();
			if (My.MyProject.Forms.frmSplash.Visible == true & !blnSplashed)
			{
				// If blnBusy <> True Then
				My.MyProject.Forms.frmSplash.Activate();
				blnSplashed = true;

				// frmSplash.ShowDialog()
				// blnBusy = True
				// End If
			}
			if (Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "Blind", "0")) == 1d)
			{
				ActionToolStripMenuItem.Visible = true;
			}
			else
			{
				ActionToolStripMenuItem.Visible = false;
			}
			if (treeSystems.Nodes.Count == 0)
			{
				string argMode = "OFF";
				ViewMode(ref argMode);
			}
			if (blnVirtControlStartup == true)
			{
				blnVirtControlStartup = false;
				Visible = false;
			}
		}


		private void frmSystemEditor_Load(object eventSender, EventArgs eventArgs)
		{
			int y;
			float x;
			string SortMode = null;
			string DecimalSeparator = null;
			string sCMDLine = Interaction.Command();
			string[] strCMD;
			string strBuff = null;
			bool blnBadCmd = false;
			int iCOMPort = default, iSpeed = default, iLog = default, iInt = default;
			// program init
			blnStartup = true;

			blnLoadCmdLine = true;
			LoadFileList();
			Module1.InitVariables();
			Module1.InitCOMPort();

			blnStartup = false;
			Module1.blnChgSaved = true;
			mnuPopUpCon_NewSys.Click += cmdNewSys_Click;
			mnuPopUpCon_NewSite.Click += cmdNewSite_Click;
			mnuPopUpCon_NewGroup.Click += (_, __) => mnuCreateGroup_Click();
			Text = Module1.strProgTitle;
			VBMath.Randomize();
			// splash screen
			if (blnSplash)
			{
				My.MyProject.Forms.frmSplash.Visible = true;
				My.MyProject.Forms.frmSplash.Activate();
			}
			else
			{
				Visible = true;
			}

			// check for update
			if (blnCheckUpdateStartup)
			{
				Module1.blnNoWarn = true;
				var t = new System.Threading.Thread(CheckForUpdate);
				t.Start();
			}

			// Check for decimal seperator and bitch
			DecimalSeparator = Strings.Mid((1d / 2d).ToString(), 2, 1);
			if (DecimalSeparator != ".")
			{
				Interaction.MsgBox("Caution: This system is not using a standard decimal seperator. As a result, frequencies will not process properly. You must set the decimal point to a decimal in Control Panel and restart the program.", MsgBoxStyle.Critical, "Incompatible Regional Setting");
			}

			// form init
			cmbTrnSysType.Items.Clear();
			for (x = 2f; x <= 10f; x++)  // magic number
				cmbTrnSysType.Items.Add(Module1.SysType[(int)Math.Round(x), 0]);
			string argstrValue = Interaction.GetSetting("FreeSCAN", "Settings", "ShowSysType", Conversions.ToString(true));
			mnuShowSysType.Checked = Module1.MakeBoolean(ref argstrValue);
			string argstrValue1 = Interaction.GetSetting("FreeSCAN", "Settings", "mnuShowQK", Conversions.ToString(true));
			mnuShowQK.Checked = Module1.MakeBoolean(ref argstrValue1);
			string argstrValue2 = Interaction.GetSetting("FreeSCAN", "Settings", "mnuHighlightSite", Conversions.ToString(false));
			mnuHighlightSite.Checked = Module1.MakeBoolean(ref argstrValue2);
			string argstrValue3 = Interaction.GetSetting("FreeSCAN", "Settings", "mnuGroupHighlight", Conversions.ToString(false));
			mnuGroupHighlight.Checked = Module1.MakeBoolean(ref argstrValue3);
			string argstrValue4 = Interaction.GetSetting("FreeSCAN", "Settings", "mnuHighlightTrunkSys", Conversions.ToString(false));
			mnuHighlightTrunkSys.Checked = Module1.MakeBoolean(ref argstrValue4);
			// sorting
			SortMode = Interaction.GetSetting("FreeSCAN", "Settings", "SortOrder", "3");
			switch (SortMode ?? "")
			{
				case "3":
					mnuTreeSortNone.Checked = true;
					break;
				case "0":
					mnuTreeSortName.Checked = true;
					break;
				case "1":
					mnuTreeSortQK.Checked = true;
					break;
				case "2":
					mnuTreeSortType.Checked = true;
					break;
			}
			DrawFavMenu();
			x = (float)Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "QuickDraw", 1.ToString()));
			switch (x) // on
			{
				case 1f:
					mnuQuickDrawOn.Checked = true;
					break;
				case 2f:
					mnuQuickDrawAUto.Checked = true;
					break;
				default:
					mnuQuickDrawOff.Checked = true;
					break;
			}

			Module1.ChanCopy = new string[2, 2];

			// Me.Width = VB6.TwipsToPixelsX(14175)
			// Me.Height = VB6.TwipsToPixelsY(9915)
			// setup column widths
			{
				var withBlock = My.MyProject.Forms.frmGPS;
				// initialize combo boxes
				withBlock.cmbLat.Items.Clear();
				withBlock.cmbLong.Items.Clear();
				withBlock.cmbRange.Items.Clear();
				withBlock.cmbLat.Items.Add("N");
				withBlock.cmbLat.Items.Add("S");
				withBlock.cmbLong.Items.Add("W");
				withBlock.cmbLong.Items.Add("E");

				withBlock.cmbLat.Text = "N";
				withBlock.cmbLong.Text = "W";
				withBlock.cmbRange.Items.Add("0.5");
				withBlock.cmbRange.Text = "0.5";
				for (x = 1f; x <= 125f; x += 0.5f)
					withBlock.cmbRange.Items.Add(x.ToString("###.0"));
			}

			// Load combo drop down boxes with appropiate options
			// start with quickeys
			cmbConvGroupQuickKey.Items.Clear(); // 
			cmbTGIDGroupQuickkey.Items.Clear(); // 
			cmbQuickKey.Items.Clear(); // 

			grdCOnvChan_MOD.Items.Clear(); // 
			grdConvChan_AltLevel.Items.Clear(); // 
			grdConvChan_AltTone.Items.Clear(); // 
			grdConvChan_AudioType.Items.Clear(); // 

			cmbConvDelayTime.Items.Clear(); // 
			cmbConvHoldTime.Items.Clear(); // 
			cmbConvStartupKey.Items.Clear(); // 
			grdConvChan_Tone.Items.Clear(); // 
			cmbSiteQK.Items.Clear(); // 
			cmbTGIDAlertLevel.Items.Clear(); // 
			cmbTGIDAlertTone.Items.Clear(); // 
			cmbTGIDAudioType.Items.Clear(); // 
			cmbTGIDGroupQuickkey.Items.Clear(); // 
			cmbTrnModMode.Items.Clear(); // 
			cmbTrnSiteHoldTime.Items.Clear(); // 
			cmbTrnSiteStartupKey.Items.Clear(); // 
			cmbTrnSiteType.Items.Clear();
			cmbTrnEmergAlertType.Items.Clear();
			cmbTrnEmergAlertLevel.Items.Clear();
			grdConvChan_Step.Items.Clear();
			grdTGID_AltColor.Items.Clear();
			cmbTrnSysQK.Items.Clear();
			// step size
			x = 0f;
			while (x != 9f)
			{

				strMode = Module1.StepSize[(int)Math.Round(x), 0];
				x += 1f;
				grdConvChan_Step.Items.Add(strMode);
			}
			// step size for reband grid
			for (x = 0f; x <= 31f; x++)
			{
				strMode = Conversion.Val(Conversions.ToDouble(Module1.strMcpStep[(int)Math.Round(x)]) / 100d).ToString();
				grdReband_Step.Items.Add(strMode);
			}
			// delay time
			{
				var withBlock1 = cmbConvDelayTime.Items;
				withBlock1.Add("-10");
				withBlock1.Add("-5");
				withBlock1.Add("-2");
			}
			{
				var withBlock2 = cmbTrunkSysDelay.Items;
				withBlock2.Add("-10");
				withBlock2.Add("-5");
				withBlock2.Add("-2");
			}
			for (x = 0f; x <= 5f; x++)
			{
				cmbConvDelayTime.Items.Add(x.ToString());
				cmbTrunkSysDelay.Items.Add(x.ToString());
			}
			{
				var withBlock3 = cmbConvDelayTime.Items;
				withBlock3.Add("10");
				withBlock3.Add("30");
			}
			{
				var withBlock4 = cmbTrunkSysDelay.Items;
				withBlock4.Add("10");
				withBlock4.Add("30");
			}
			// hold time

			for (x = 0f; x <= 255f; x++)
			{
				cmbConvHoldTime.Items.Add(x.ToString());
				cmbTrnSiteHoldTime.Items.Add(x.ToString());
			}
			// alert level
			for (x = 0f; x <= 15f; x++)
			{
				grdConvChan_AltLevel.Items.Add(x.ToString());
				cmbTGIDAlertLevel.Items.Add(x.ToString());
				cmbTrnEmergAlertLevel.Items.Add(x.ToString());
			}
			// alert tone
			for (x = 0f; x <= 9f; x++)
			{
				grdConvChan_AltTone.Items.Add(x.ToString());
				cmbTrnEmergAlertType.Items.Add(x.ToString());
				cmbTGIDAlertTone.Items.Add(x.ToString());
			}

			// audio type
			{
				var withBlock5 = grdConvChan_AudioType;
				withBlock5.Items.Add("All");
				withBlock5.Items.Add("Analog Only");
				withBlock5.Items.Add("Digital Only");
			}
			{
				var withBlock6 = cmbTGIDAudioType;
				withBlock6.Items.Add("All");
				withBlock6.Items.Add("Analog Only");
				withBlock6.Items.Add("Digital Only");
			}
			// quick keys
			cmbTrnSysQK.Items.Add("[By Site]");
			cmbTrnSysQK.Items.Add(".");
			cmbConvGroupQuickKey.Items.Add(".");
			cmbTGIDGroupQuickkey.Items.Add(".");
			cmbQuickKey.Items.Add(".");
			cmbSiteQK.Items.Add(".");
			cmbTrnSiteStartupKey.Items.Add(".");
			cmbConvStartupKey.Items.Add(".");
			for (x = 0f; x <= 99f; x++)
			{
				cmbSiteQK.Items.Add(x.ToString());
				cmbQuickKey.Items.Add(x.ToString());
				cmbTrnSysQK.Items.Add(x.ToString());
			}

			// startupkeys/limited quick keys
			for (x = 0f; x <= 9f; x++)
			{
				cmbConvStartupKey.Items.Add(x.ToString());
				cmbConvGroupQuickKey.Items.Add(x.ToString());
				cmbTGIDGroupQuickkey.Items.Add(x.ToString());
				cmbTrnSiteStartupKey.Items.Add(x.ToString());
			}
			// modulation mode
			x = 0f;
			while (!string.IsNullOrEmpty(Module1.ModMode[(int)Math.Round(x)]))
			{
				strMode = Module1.ModMode[(int)Math.Round(x)];
				x = x + 1f;
				grdCOnvChan_MOD.Items.Add(strMode);

			}
			cmbTrnModMode.Items.Add("Auto");
			cmbTrnModMode.Items.Add("FM");
			cmbTrnModMode.Items.Add("NFM");

			x = 0f;
			while (x != 9f)
			{
				strMode = Module1.StepSize[(int)Math.Round(x), 0];
				x = x + 1f;
			}

			x = 0f;
			while (x != 232f)
			{
				strMode = Module1.CTCSS[(int)Math.Round(x)];
				x = x + 1f;
				if (!string.IsNullOrEmpty(strMode))
					grdConvChan_Tone.Items.Add(strMode);
			}
			// APCO Mode
			for (x = 0f; x <= 3f; x++)
				cmbAPCO[(short)Math.Round(x)].Items.Clear();
			// refine this later
			cmbAPCO[0].Items.Add("MAN");
			cmbAPCO[0].Items.Add("AUTO");
			cmbAPCO[0].Items.Add("DFLT");
			cmbAPCO[2].Items.Add("MAN");
			cmbAPCO[2].Items.Add("AUTO");
			cmbAPCO[2].Items.Add("DFLT");
			for (x = 0f; x <= 63f; x++)
			{
				cmbAPCO[1].Items.Add(x.ToString());
				cmbAPCO[3].Items.Add(x.ToString());
			}
			// setup for fleet map frame
			cmbFleetMap.Items.Clear();
			cmbFleetMap.Items.Add("Custom");
			for (x = 1f; x <= 16f; x++)
				cmbFleetMap.Items.Add(x.ToString());
			for (x = 0f; x <= 7f; x++)
			{
				cmbSizeCode[(short)Math.Round(x)].Items.Clear();
				for (y = 0; y <= 14; y++)
					cmbSizeCode[(short)Math.Round(x)].Items.Add(y.ToString());
			}
			// reband
			grdReband_Step.Items.Clear();
			var loopTo = (float)Information.UBound(Module1.strMcpStep);
			for (x = 0f; x <= loopTo; x++)
				grdReband_Step.Items.Add((Conversion.Val(Module1.strMcpStep[(int)Math.Round(x)]) / 100d).ToString("###0.0##"));
			MakeBrandNewConfig();

			// Trunked editing stuff OFF,BLUE,RED,MAGENTA,GREEN,CYAN,YELLOW,WHITE
			{
				var withBlock7 = grdTGID_AltColor;
				withBlock7.Items.Add("Off");
				withBlock7.Items.Add("Blue");
				withBlock7.Items.Add("Red");
				withBlock7.Items.Add("Magenta");
				withBlock7.Items.Add("Green");
				withBlock7.Items.Add("Cyan");
				withBlock7.Items.Add("Yellow");
				withBlock7.Items.Add("White");
			}

			{
				var withBlock8 = grdTGID_AltPat;
				withBlock8.Items.Add("On");
				withBlock8.Items.Add("Slow");
				withBlock8.Items.Add("Fast");
			}
			{
				var withBlock9 = cmbTrnAltCol;
				withBlock9.Items.Add("Off");
				withBlock9.Items.Add("Blue");
				withBlock9.Items.Add("Red");
				withBlock9.Items.Add("Magenta");
				withBlock9.Items.Add("Green");
				withBlock9.Items.Add("Cyan");
				withBlock9.Items.Add("Yellow");
				withBlock9.Items.Add("White");
			}

			{
				var withBlock10 = cmbTrnAltPat;
				withBlock10.Items.Add("On");
				withBlock10.Items.Add("Slow");
				withBlock10.Items.Add("Fast");
			}
			for (x = -3; x <= 3f; x++)
			{
				grdTGID_VolOffset.Items.Add(x.ToString());
				grdConvChan_VolOffset.Items.Add(x.ToString());
				grdTrunkFreq_VolOffset.Items.Add(x.ToString());
			}

			// Site List
			var loopTo1 = (float)Information.UBound(Module1.varState);
			for (x = 0f; x <= loopTo1; x++)
			{
				cmbSiteState.Items.Add(Module1.varState[(int)Math.Round(x), 1]);
				cmbConvState.Items.Add(Module1.varState[(int)Math.Round(x), 1]);
			}
			// COnventional Grid Initialization
			{
				var withBlock11 = grdConvChan_AltColor;
				withBlock11.Items.Add("Off");
				withBlock11.Items.Add("Blue");
				withBlock11.Items.Add("Red");
				withBlock11.Items.Add("Magenta");
				withBlock11.Items.Add("Green");
				withBlock11.Items.Add("Cyan");
				withBlock11.Items.Add("Yellow");
				withBlock11.Items.Add("White");
			}
			{
				var withBlock12 = grdConvChan_AltPattern;
				withBlock12.Items.Add("On");
				withBlock12.Items.Add("Slow");
				withBlock12.Items.Add("Fast");
			}
			// setup p25 wait time
			cmbTrnP25Wait.Items.Clear();
			cmbCnvP25Wait.Items.Clear();
			for (x = 0f; x <= 1000f; x += 100f)
			{
				cmbTrnP25Wait.Items.Add(x.ToString());
				cmbCnvP25Wait.Items.Add(x.ToString());
			}
			chkSimpleView.Checked = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "ConvSimple", Conversions.ToString(false)));
			chkTGIDSimpleView.Checked = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "TGIDSimple", Conversions.ToString(false)));
			chkTGIDSimpleView_Click(this, null);
			chkSimpleView_CheckedChanged(this, null);


			// Process startup commands
			sCMDLine = Strings.UCase(sCMDLine);
			sCMDLine = Strings.Trim(sCMDLine);

			if (Strings.InStr(sCMDLine, ".996") != 0)
			{
				blnLoadCmdLine = true;
				string argstrPreFile = "";
				LoadSystem(ref argstrPreFile);
			}
			else if (sCMDLine == "/?")
			{
				Interaction.MsgBox("Usage Example to load virtual control on startup: freescan.exe /com1,115200,loggingon,int0 .'int0' specifies virtual control interface type ", MsgBoxStyle.Information);
			}
			else if (Strings.InStr(sCMDLine, "/COM") != 0)
			{
				strCMD = Strings.Split(sCMDLine, ",");
				if (Information.UBound(strCMD) != 3)
				{
					blnBadCmd = true;
				}
				else
				{
					iCOMPort = (int)Math.Round(Conversion.Val(Mod996.OldMid(strCMD[0], 5, 2)));
					if (iCOMPort < 1 | iCOMPort > 24)
					{
						blnBadCmd = true;
					}
					iSpeed = (int)Math.Round(Conversion.Val(strCMD[1]));
					if (iSpeed < 4800 | iSpeed > 115200)
					{
						blnBadCmd = true;
					}

					if (strCMD[2] == "LOGGINGON")
					{
						iLog = 1;
					}
					else
					{
						iLog = 0;
					}

					if (strCMD[3] == "INT1")
					{
						iInt = 1;
					}
					else if (strCMD[3] == "INT2")
					{
						iInt = 2;
					}
					else
					{
						iInt = 0;
					}
				}
				if (blnBadCmd)
				{
					Interaction.MsgBox("Usage Example to load virtual control on startup: freescan.exe /com1,115200,loggingon,int0 .'int0' specifies virtual control interface type ", MsgBoxStyle.Information);
				}
				else
				{
					// Setup and start the virtual control interface
					Visible = false;
					if (iInt == 1) // ipod interface
					{
						My.MyProject.Forms.frmCtlSetup._optInterface_0.Checked = true;
					}
					else if (iInt == 2) // lcars interface
					{
						My.MyProject.Forms.frmCtlSetup._optInterface_2.Checked = true;
					}
					else
					{
						My.MyProject.Forms.frmCtlSetup._optInterface_1.Checked = true;
					}
					Module1.RadioSetting[44] = iCOMPort.ToString();
					Module1.RadioSetting[45] = iSpeed.ToString();
					My.MyProject.Forms.frmCtlSetup.chkLog.CheckState = (CheckState)iLog;
					blnVirtControlStartup = true;
					My.MyProject.Forms.frmCtlSetup.cmdOpenControl_Click(null, null);
				}
			}
			else if (sCMDLine == "/DEBUG")
			{
				Module1.blnDebug = true;
				SetFormCaption();

			}
			string pState;
			pState = Interaction.GetSetting("FreeSCAN", "Settings", "Stage", "3");

			// If state is not 3 (status OK), abort with error'
			if (pState == "3")
			{
				My.MyProject.Forms.frmRecord.SetupRec();
			}
			// setup panel width
			int pWidth;
			pWidth = (int)Math.Round(Conversion.Int(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "PanelWidth", 167.ToString()))));
			if (pWidth < 25)
			{
				pWidth = 25;
			}
			else if (pWidth > 500)
			{
				pWidth = 500;
			}
			SplitContainer1.SplitterDistance = pWidth;
			Module1.blnChgSaved = true;
			if (Module1.blnDebug == false)
				Button1.Visible = false;

		}


		public void MakeNewTrunkSystem(ref int SysType)
		{

			// first find the total number of existing sites
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 169748


							Input:
							On Error Resume Next

							 */
			int intSite;
			var SiteFound = default(bool);

			// loop through and find the first available memory spot for the site
			intSite = 1;
			while (!(SiteFound == true | intSite == Module1.MaxSystems))
			{
				if (Conversion.Val(Module1.varSite[intSite, 0, 0, 3]) == 0d)
				{
					SiteFound = true;
					intSite = intSite - 1;
				}
				intSite = intSite + 1;
			}
			if (intSite == Module1.MaxSystems)
			{
				Interaction.MsgBox("CRITICAL ERROR: " + Module1.MaxSystems + " System Limit Reached.");
				return;
			}


			Module1.intCurrentGroup = 0;
			Module1.intCurrentChannel = 0;
			Module1.intCurrentSys = intSite;
			// now initialize default values
			if (string.IsNullOrEmpty(Module1.strSysname))
			{
				Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = "System " + Module1.intCurrentSys;
			}
			else
			{
				Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = Module1.strSysname;
			}
			Module1.strSysname = "";
			Module1.varSite[Module1.intCurrentSys, 0, 0, 2] = 0.ToString(); // L/O

			Module1.varSite[Module1.intCurrentSys, 0, 0, 3] = SysType.ToString();
			Module1.varSite[Module1.intCurrentSys, 0, 0, 4] = ""; // no quickkey
			Module1.varSite[Module1.intCurrentSys, 0, 0, 5] = "0"; // hold time
			Module1.varSite[Module1.intCurrentSys, 0, 0, 6] = "2"; // delay time
			Module1.varSite[Module1.intCurrentSys, 0, 0, 7] = "."; // startup key
			Module1.varSite[Module1.intCurrentSys, 0, 0, 8] = "1111111111"; // quick keys enable
			Module1.varSite[Module1.intCurrentSys, 0, 0, 9] = 1.ToString(); // data skip
			Module1.varSite[Module1.intCurrentSys, 0, 0, 10] = 0.ToString(); // number of groups
			Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = 2.ToString(); // record everything
			Module1.varSite[Module1.intCurrentSys, 0, 0, 11] = "1"; // id search mode
			Module1.varSite[Module1.intCurrentSys, 0, 0, 12] = "0"; // ignore mot status bit
			Module1.varSite[Module1.intCurrentSys, 0, 0, 13] = "1"; // use mot end code
			Module1.varSite[Module1.intCurrentSys, 0, 0, 14] = "0";  // decimal mode
			Module1.varSite[Module1.intCurrentSys, 0, 0, 15] = "0"; // enable i call
			Module1.varSite[Module1.intCurrentSys, 0, 0, 16] = "16"; // fleetmap number
			Module1.RadioSetting[20] = (Conversions.ToDouble(Module1.RadioSetting[20]) + 1d).ToString();

			Module1.varSite[Module1.intCurrentSys, 0, 0, 23] = Module1.CreateGroupID(); // SITE ID
			Module1.varSite[Module1.intCurrentSys, 0, 0, 28] = "NONE";   // number tag
			Module1.varSite[Module1.intCurrentSys, 0, 0, 27] = "1";        // mot digital end code
			Module1.varSite[Module1.intCurrentSys, 0, 0, 29] = "1";        // analog agc
			Module1.varSite[Module1.intCurrentSys, 0, 0, 30] = "1";     // digital agc
			Module1.varSite[Module1.intCurrentSys, 0, 0, 32] = "0";     // protect bit
			Module1.varSite[Module1.intCurrentSys, 0, 0, 50] = "0";
			Module1.varSite[Module1.intCurrentSys, 0, 0, 51] = "OFF";
			Module1.varSite[Module1.intCurrentSys, 0, 0, 52] = "0";
			Module1.varSite[Module1.intCurrentSys, 0, 0, 53] = "SRCH"; // P25 nac search
			Module1.varSite[Module1.intCurrentSys, 0, 0, 54] = "0";
			// create a courtesy site and a courtesy group
			if (blnSkipGroup == false)
			{
				blnSkipGroup = true;
				CreateNewSite();
				blnSkipGroup = false;
				mnuCreateGroup_Click();
				Module1.UpdateTreeSelection();
				Module1.MarkChange();
			}

		}



		public void mnuAbout_Click(object eventSender, EventArgs eventArgs)
		{
			string strMsg;
			strMsg = Module1.strProgTitle + " ";
			strMsg = strMsg + "Written by Assaf Shool" + Constants.vbNewLine;
			strMsg = strMsg + "This program is Freeware. If you enjoy using this program, please consider a donation to";
			strMsg = strMsg + " help with development efforts." + Constants.vbNewLine;

			strMsg = strMsg + "This version supports the " + Module1.SupportedScanners + " scanners." + Constants.vbNewLine;
			strMsg = strMsg + "Thanks goes out to all of you who donated your time and through PayPal, with which without your help this program would not have been possible." + Constants.vbNewLine;
			strMsg = strMsg + "Use at your own risk. (This program contains proprietery Uniden control codes.)" + Constants.vbNewLine;
			strMsg = strMsg + "See http://www.sixspotsoftware.com for updates and information.";
			My.MyProject.Forms.frmAbout.Text1.Text = strMsg;
			My.MyProject.Forms.frmAbout.Visible = true;

		}




		public void mnuCheckUpdate_Click(object eventSender, EventArgs eventArgs)
		{
			CheckForUpdate();
		}
		public void CheckForUpdate()
		{
			// check the internet to see if there is an update available
			string argintMessage = "Please wait, attempting to connect to scannow.org";
			DispStat(ref argintMessage);
			string strVer, strMsg;
			bool bWarn = Module1.blnNoWarn;
			string argstrCMD = "http://scannow.org/version.txt";
			strVer = Module1.SendNetCMD(ref argstrCMD);
			string argintMessage1 = "";
			DispStat(ref argintMessage1);
			string ShellCode;
			if (strVer == "ERROR")
			{
				if (bWarn == false)
					strVer = ((int)Interaction.MsgBox("FreeSCAN was unable to connect to scannow.org. Check your connection.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical))).ToString();
			}
			else if (Conversion.Val(strVer) == Module1.BuildNum & Visible == true & !bWarn)
			{
				strVer = ((int)Interaction.MsgBox("You are using the most current version of FreeSCAN.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Information))).ToString();
			}
			else if (Conversion.Val(strVer) > Module1.BuildNum) // get a good path, if not then open the website
			{
				// a direct download path is available
				strVer = ((int)Interaction.MsgBox("A newer version of FreeSCAN is available. Would you like to download it now?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Question))).ToString();

				if (strVer == "6") // yes, i think?
				{
					string argstrCMD1 = "http://scannow.org/goupdate.txt";
					strMsg = Module1.SendNetCMD(ref argstrCMD1);
					string arglpOperation = "open";
					string arglpParameters = "";
					string arglpDirectory = "";
					string arglpOperation1 = "open";
					string arglpParameters1 = "";
					string arglpDirectory1 = "";
					ShellCode = Module1.ShellExecute(Handle.ToInt32(), ref arglpOperation1, ref strMsg, ref arglpParameters1, ref arglpDirectory1, (short)2).ToString();
				}
			}
			else if (Conversion.Val(strVer) == Module1.BuildNum)
			{
				string argintMessage2 = "You are using the most current version of FreeSCAN";
				DispStat(ref argintMessage2);
			}

			Module1.blnNoWarn = false;

		}
		public void mnuFileSave_Click(object eventSender, EventArgs eventArgs)
		{
			if (string.IsNullOrEmpty(Module1.strCurrFile))
			{
				// no file name set, save as
				mnuFileSaveas_Click(mnuFileSaveAs, new EventArgs());
			}
			else
			{
				SaveMyFile(ref Module1.strCurrFile);
			}

		}

		public void mnuFindDupGlobalTGID_Click(object eventSender, EventArgs eventArgs)
		{
			string argstrMode = "GLOBAL";
			string argstrType = "TGID";
			FindDupe(ref argstrMode, ref argstrType);
		}

		public void mnuHelpOnline_Click(object eventSender, EventArgs eventArgs)
		{
			string ShellCode, strSite;
			strSite = "http://wiki.radioreference.com/index.php/FreeScan_User_Guide";
			string arglpOperation = "open";
			string arglpParameters = "";
			string arglpDirectory = "";
			string arglpOperation1 = "open";
			string arglpParameters1 = "";
			string arglpDirectory1 = "";
			ShellCode = Module1.ShellExecute(Handle.ToInt32(), ref arglpOperation1, ref strSite, ref arglpParameters1, ref arglpDirectory1, (short)1).ToString();

			WindowState = FormWindowState.Minimized;

		}

		public void mnuImportMEM_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 179688


							Input:
							On Error GoTo criticerror

							 */
			int intTotalTrunkFreq, ChanNum, intNumSites;
			int NumSites;
			int intFF, intParam, cnt;
			string strBuff;
			string[] strUSD;
			string strFilename, strFileType;
			int intLines, intLine;
			bool blnMemFull;
			string[] strLine;
			int intChan, intLastSite;
			int intABP;
			int intFile;

			// UPGRADE_WARNING: The CommonDlg CancelError property is not supported in Visual Basic .NET. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="8B377936-3DF7-4745-AA26-DD00FA5B9BE1"'
			// CommonDlg.CancelError = True

			// UPGRADE_WARNING: CommonDlg variable was not upgraded Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="671167DC-EA81-475D-B690-7A40C7BF4A23"'
			{
				var withBlock = OpenFileDialog1;
				withBlock.ShowReadOnly = false;
				withBlock.Multiselect = true;
				// UPGRADE_WARNING: MSComDlg.CommonDlg property CommonDlg.Flags was upgraded to CommonDlgOpen.CheckFileExists which has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="DFCDE711-9694-47D7-9C50-45A99CD8E91E"'
				withBlock.CheckFileExists = true;
				withBlock.CheckPathExists = true;
				withBlock.FileName = "*.mem";
				withBlock.Filter = "MEM File (*.mem)|*.mem| m96 File (*.m96)|*.m96|  All Files (*.*)|*.*";
				withBlock.Title = "Select file to import";
				withBlock.FilterIndex = 0;
				withBlock.ShowDialog();
			}
			var loopTo = Information.UBound(OpenFileDialog1.FileNames);
			for (intFile = 0; intFile <= loopTo; intFile++)
			{
				strFilename = OpenFileDialog1.FileNames[intFile];
				if (Module1.FileExists(ref strFilename))
				{
					// next read the file into memory
					intFF = FileSystem.FreeFile();
					FileSystem.FileOpen(intFF, strFilename, OpenMode.Binary);
					strBuff = Strings.Space((int)FileSystem.LOF(intFF));
					// UPGRADE_WARNING: Get was upgraded to FileGet and has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
					FileSystem.FileGet(intFF, ref strBuff);
					FileSystem.FileClose(intFF);
					strUSD = Strings.Split(strBuff, "\r");
					intLines = Information.UBound(strUSD);
					strUSD[0] = Strings.UCase(strUSD[0]);
					if (Strings.InStr(strUSD[0], "ARC246 MEM V1.0") != 0)
					{
						ImportMEM246(ref strFilename);
					}
					else if (Strings.InStr(strUSD[0], "ARC15 MEM V1.") != 0 | Strings.InStr(strUSD[0], "ARC996 MEM") != 0)
					{
						ImportMEM996(ref strFilename);
					}
					else if (Strings.InStr(strUSD[0], "ARC780 MEM V1.") != 0 | Strings.InStr(strUSD[0], "ARC250 MEM V1.") != 0 | Strings.InStr(strUSD[0], "ARC245 MEM V1.") != 0)
					{
						ImportMEM780(ref strFilename);
					}
					else if (Strings.InStr(strUSD[0], "ARC230 MEM") != 0 | Strings.InStr(strUSD[0], "ARC330R MEM") != 0)
					{
						// Call importMEM330(strFilename)
						Interaction.MsgBox("Sorry, but format " + Strings.Left(strUSD[0], 6) + " is not yet supported.");
					}
					else
					{
						Interaction.MsgBox("Unrecognized file format. Supported file formats are 780/246T/230/15T/396T/996T.");
					}
					// begin importing
				}
			}
			Module1.intCurrentGroup = 0;
			Mod996.ConvLegacyBP();
			DrawSystemTree();
			UpdateViewMode();
			blnSkipGroup = false;
			return;
		criticerror:
			;

			if (Information.Err().Number != 32755)
			{
				Interaction.MsgBox("Critical error, cannot continue. Error code " + Information.Err().Number);
			}
			if (FileSystem.FreeFile() != 1)
				FileSystem.FileClose(1);
			DrawSystemTree();
			UpdateViewMode();
			blnSkipGroup = false;
			return;
		}
		public void ImportMEM996(ref string strFilename)
		{
			// Dim CreateNewSite As Object
			// import an arc246 system
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 184887


							Input:
							On Error GoTo criticerror

							 */
			int intNumSites, ChanNum, intTotalTrunkFreq, intSite = default;
			int intFF, cnt;
			string strBuff;
			string[] strUSD;
			string strFileType;
			int intLine, intLines, intCnt;
			var blnMemFull = default(bool);
			string[] strLine;
			int intChan, intLastSite;
			int intABP, intGroupCnt;
			bool blnTrunk;
			var intChanID = new int[1001];
			int intSysType = default, intChanCnt, intSiteType; // number of channels in a given group
			double dblFreq;
			var intGrpChnCnt = new int[21];
			int intGrpCnt;
			intFF = FileSystem.FreeFile();
			FileSystem.FileOpen(intFF, strFilename, OpenMode.Binary);
			strBuff = Strings.Space((int)FileSystem.LOF(intFF));
			// UPGRADE_WARNING: Get was upgraded to FileGet and has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
			FileSystem.FileGet(1, ref strBuff);
			FileSystem.FileClose(intFF);
			strUSD = Strings.Split(strBuff, "\r");
			intLines = Information.UBound(strUSD);
			blnSkipGroup = true;
			if (intLines < 24)
			{
				intLines = (int)Interaction.MsgBox("File does not appear to be valid", MsgBoxStyle.Critical, "Error");
				blnSkipGroup = false;
				return;
			}

			if (Strings.Mid(strUSD[24], 2, 1) == "T")
			{
				blnTrunk = true;
			}
			else if (Strings.Mid(strUSD[24], 2, 1) == "C")
			{
				blnTrunk = false;
			}
			else
			{
				intLines = (int)Interaction.MsgBox("Error reading file on line 24", MsgBoxStyle.Critical, "Error");
				blnSkipGroup = false;
				return;
			}


			// begin importing
			if (intLines > 0)
			{
				intLine = 0; // set current line
				blnMemFull = false;
				Module1.intCurrentSys = 0;
				Module1.intCurrentGroup = 0;
				Module1.intCurrentChannel = 0;
				intGroupCnt = 0;
				intChanCnt = 0;
				intChan = 0;

				Array.Clear(intChanID, 0, intChanID.Length);
				// Preallocate which channels are going in which group
				strLine = null;
				strBuff = Strings.Replace(strUSD[24], "\n", "", 1, Compare: CompareMethod.Binary);
				strLine = Strings.Split(strBuff, ",");
				intGrpCnt = 0;
				for (intChan = 1; intChan <= 20; intChan++)
				{

					strBuff = Conversion.Val(Module1.RemoveQuotes(ref strLine[intChan])).ToString(); // # channels in this group
					intGrpChnCnt[intChan] = (int)Math.Round(Conversion.Val(strBuff));
					if (Conversion.Val(strBuff) > 0d)
					{
						intGrpCnt = intGrpCnt + 1;

						var loopTo = (int)Math.Round(Conversion.Val(strBuff));
						for (intCnt = 1; intCnt <= loopTo; intCnt++)
						{
							intChanID[intChanCnt] = intGrpCnt; // channel# intchancnt will be assigned to group#intchan
							intChanCnt = intChanCnt + 1;
						}
					}
				}
				intChan = 0;
				intGrpCnt = 0;

				while (!(intLine == intLines | blnMemFull == true))
				{
					strLine = null;
					strUSD[intLine] = Strings.Replace(strUSD[intLine], "\n", "", 1, Compare: CompareMethod.Binary);
					strUSD[intLine] = Strings.Replace(strUSD[intLine], "\"", "", 1, Compare: CompareMethod.Binary);
					strLine = Strings.Split(strUSD[intLine], ",");
					// identify paramaters
					// strLine(0) = MakeItKosherSilent(strLine(0), 0)
					switch (Strings.Left(strLine[0], 6) ?? "")
					{
						case "SYSDAT":
							// create the new system
							if (blnTrunk == false)
							{
								Module1.intCurrentSys = 0;
								MakeNewConvSystem();

								if (Module1.intCurrentSys == 0)
								{
									blnMemFull = true;
								}
								// begin setting system paramters

								int argChopMode = 0;
								strBuff = Module1.MakeItKosherSilent(ref strLine[1], ref argChopMode);
								if (string.IsNullOrEmpty(strBuff))
								{
									string argstrItem = Module1.StripName(ref strFilename);
									int argChopMode1 = 0;
									strBuff = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode1);
								}
								Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = strBuff;
								// system qk
								strBuff = Conversion.Val(strLine[2]).ToString();
								if (strBuff == "0")
								{
									strBuff = ".";
								}
								else
								{
									strBuff = (Conversion.Val(strBuff) - 1d).ToString();
								}


								Module1.varSite[Module1.intCurrentSys, 0, 0, 4] = Module1.MakeItKosherQK(ref strBuff);
								// hold time
								strBuff = Conversion.Val(strLine[4]).ToString();
								if (Conversion.Val(strBuff) < 6d)
								{
									Module1.varSite[Module1.intCurrentSys, 0, 0, 5] = strBuff;
								}
							}
							else // create a new trunk system
							{
								Module1.intCurrentSys = 0;
								switch (Conversion.Val(strLine[10])) // convert to compatible system type
																	 // type 1 stan
								{
									case 1d:
										intSysType = 2; // type 2 stan
										break;
									case 3d:
										intSysType = 3; // edacs narrow'OK
										break;
									case 8d:
										intSysType = 4; // scat
										break;
									case 10d:
										intSysType = 5; // ltr
										break;
									case 11d:
										intSysType = 5;
										break;
								}
								MakeNewTrunkSystem(ref intSysType);
								if (Module1.intCurrentSys == 0)
								{
									blnMemFull = true;
								}
								// begin setting system paramters

								int argChopMode2 = 0;
								strBuff = Module1.MakeItKosherSilent(ref strLine[1], ref argChopMode2);
								Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = strBuff;
								Module1.varSite[Module1.intCurrentSys, intSite, 0, 1] = strBuff;
								// system qk
								// strBuff = Val(strLine(2))
								// varSite(intCurrentSys, 0, 0, 4) = MakeItKosherQK(strBuff)
								// hold time
								strBuff = Conversion.Val(strLine[4]).ToString();
								if (Conversion.Val(strBuff) < 6d)
								{
									Module1.varSite[Module1.intCurrentSys, 0, 0, 5] = strBuff;
								}
							}

							break;
						case "GROUPD":

							// is this group valid?\

							strLine[1] = Strings.Trim(Module1.RemoveQuotes(ref strLine[1])); // trim has to be there to prevent false pos

							strLine[2] = Strings.Trim(Module1.RemoveQuotes(ref strLine[2]));
							intGroupCnt = intGroupCnt + 1;
							if (intGrpChnCnt[intGroupCnt] > 0)
							{

								MakeNewGroup();
								// assign group name

								int argChopMode3 = 0;
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = Module1.MakeItKosherSilent(ref strLine[1], ref argChopMode3);
								// quick key
								strBuff = strLine[3];
								if (strBuff == "0")
								{
									strBuff = ".";
								}
								else
								{
									strBuff = (Conversion.Val(strBuff) - 1d).ToString();
								}

								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 4] = Module1.MakeItKosherQK(ref strBuff);
								// preassign memory to channels

							}

							break;
						case "CHN":
							// channel data
							if (blnTrunk == false) // import conventional channel
							{
								// get the GID
								strBuff = Module1.varSite[Module1.intCurrentSys, intChanID[intChan], 0, 10];

								intCnt = Module1.InsertChan(ref strBuff, true);
								if (intCnt == -1)
								{
									blnMemFull = true;
									intCnt = 0;
								}
								Module1.ChanInfo[intCnt, 2] = Module1.MakeItKosherFreqSilent(ref strLine[1]); // freq
								int argChopMode4 = 0;
								Module1.ChanInfo[intCnt, 1] = Module1.MakeItKosherSilent(ref strLine[2], ref argChopMode4); // name
								Module1.ChanInfo[intCnt, 5] = Module1.MakeBinary(ref strLine[3]).ToString(); // lockout
								Module1.ChanInfo[intCnt, 6] = Module1.MakeBinary(ref strLine[6]).ToString(); // attenuation
								Module1.ChanInfo[intCnt, 11] = Module1.MakeBinary(ref strLine[5]).ToString(); // toneLO
								int argChopMode5 = 14;
								Module1.ChanInfo[intCnt, 14] = Module1.MakeItKosherSilent(ref strLine[11], ref argChopMode5); // comment
																															  // tone frequency
								Module1.ChanInfo[intCnt, 9] = Mod996.RRToneLookUp(ref strLine[4]).ToString();
								switch (strLine[13] ?? "") // set audio type
								{
									case "Analog":
										Module1.ChanInfo[intCnt, 12] = "1";
										break;
									case "Digital":
										Module1.ChanInfo[intCnt, 12] = "2";
										break;
									default:
										if (Module1.ChanInfo[intCnt, 9] != "0")
										{
											Module1.ChanInfo[intCnt, 12] = "1";
										}
										else
										{
											Module1.ChanInfo[intCnt, 12] = "0";
										}

										break;
								}
								if (strLine[11] == "PRI")
								{
									Module1.ChanInfo[intCnt, 7] = "1"; // priority
								}
								else
								{
									Module1.ChanInfo[intCnt, 7] = "0";
								}
								intChan = intChan + 1;
							}
							else
							{
								// get the GID
								strBuff = Module1.varSite[Module1.intCurrentSys, intChanID[intChan], 0, 10];

								intCnt = Module1.InsertChan(ref strBuff, false);
								if (intCnt == -1)
								{
									blnMemFull = true;
									intCnt = 0;
								}
								int argChopMode6 = 0;
								Module1.ChanInfo[intCnt, 2] = Module1.MakeItKosherSilent(ref strLine[1], ref argChopMode6); // TGID
								int argChopMode7 = 0;
								Module1.ChanInfo[intCnt, 1] = Module1.MakeItKosherSilent(ref strLine[2], ref argChopMode7); // name
								Module1.ChanInfo[intCnt, 3] = Module1.MakeBinary(ref strLine[3]).ToString(); // lockout
								int argChopMode8 = 3;
								Module1.ChanInfo[intCnt, 14] = Module1.MakeItKosherSilent(ref strLine[9], ref argChopMode8); // comment
								if (strLine[8] == "Analog")
								{
									Module1.ChanInfo[intCnt, 6] = "1";
								}
								else if (strLine[8] == "Digital")
								{
									Module1.ChanInfo[intCnt, 6] = "2";
								}
								else
								{
									Module1.ChanInfo[intCnt, 6] = "0";
								}
								intChan = intChan + 1;
							}

							break;
						case "SITEFR":
							// trunk frequency
							if (blnTrunk == true & intSite > 0)
							{

								intCnt = Module1.InsertTrunkFreq(ref Module1.varSite[Module1.intCurrentSys, intSite, 0, 10]);
								if (intCnt < 1)
								{
									blnMemFull = true;
									intCnt = 0;
								}
								else
								{
									string arginputfreq = (Conversion.Val(strLine[1]) / 10000d).ToString();
									Module1.strTrunkFreq[intCnt, 0] = Module1.MakeItKosherFreqSilent(ref arginputfreq); // frequency
									long argintPos = (long)Math.Round(Conversion.Val(strLine[2]));
									Module1.strTrunkFreq[intCnt, 1] = Module1.MakePositive(ref argintPos).ToString(); // LCN
									string argstrValue = Conversion.Val(strLine[3]).ToString();
									Module1.strTrunkFreq[intCnt, 3] = Module1.MakeBinary(ref argstrValue).ToString();
								} // L/O
							}

							break;

						case "TRSDAT": // trunk settings
							if (blnTrunk)
							{
								Module1.varSite[Module1.intCurrentSys, 0, 0, 11] = Module1.MakeBinary(ref strLine[1]).ToString(); // id search
								Module1.varSite[Module1.intCurrentSys, 0, 0, 12] = Module1.MakeBinary(ref strLine[2]).ToString(); // status flag CHECK THIS
								Module1.varSite[Module1.intCurrentSys, 0, 0, 13] = Module1.MakeBinary(ref strLine[3]).ToString(); // mot end code
								Module1.varSite[Module1.intCurrentSys, 0, 0, 14] = Module1.MakeBinary(ref strLine[4]).ToString(); // afs
								Module1.varSite[Module1.intCurrentSys, 0, 0, 15] = Module1.MakeBinary(ref strLine[5]).ToString(); // i-call
								Module1.varSite[Module1.intCurrentSys, intSite, 0, 8] = Module1.MakeBinary(ref strLine[6]).ToString(); // cconly
								Module1.varSite[Module1.intCurrentSys, 0, 0, 16] = Conversion.Val(strLine[7]).ToString(); // fleetmap number
							}

							break;
						case "SBP#": // site band plan
							if (blnTrunk & intSite > 0 & Information.UBound(strLine) >= 8)
							{
								// band plan
								dblFreq = Conversion.Val(strLine[2]) * 10000d;

								short argintParamType = 0;
								short argintParamRow = 0;
								string argstrParam = Conversion.Str(dblFreq);
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType, ref argintParamRow, ref argstrParam); // base 1
								short argintParamType1 = 2;
								short argintParamRow1 = 0;
								string argstrParam1 = (Conversion.Val(strLine[3]) * 100d).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType1, ref argintParamRow1, ref argstrParam1); // step 1
								short argintParamType2 = 3;
								short argintParamRow2 = 0;
								string argstrParam2 = Conversion.Val(strLine[4]).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType2, ref argintParamRow2, ref argstrParam2); // offset 1
								dblFreq = Conversion.Val(strLine[5]) * 10000d;

								short argintParamType3 = 0;
								short argintParamRow3 = 1;
								string argstrParam3 = Conversion.Str(dblFreq);
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType3, ref argintParamRow3, ref argstrParam3); // base 1
								short argintParamType4 = 2;
								short argintParamRow4 = 1;
								string argstrParam4 = (Conversion.Val(strLine[6]) * 100d).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType4, ref argintParamRow4, ref argstrParam4); // step 1
								short argintParamType5 = 3;
								short argintParamRow5 = 1;
								string argstrParam5 = Conversion.Val(strLine[7]).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType5, ref argintParamRow5, ref argstrParam5); // offset 1
								dblFreq = Conversion.Val(strLine[8]) * 10000d;

								short argintParamType6 = 0;
								short argintParamRow6 = 2;
								string argstrParam6 = Conversion.Str(dblFreq);
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType6, ref argintParamRow6, ref argstrParam6); // base 3
								short argintParamType7 = 2;
								short argintParamRow7 = 2;
								string argstrParam7 = (Conversion.Val(strLine[9]) * 100d).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType7, ref argintParamRow7, ref argstrParam7); // step 3
								short argintParamType8 = 3;
								short argintParamRow8 = 2;
								string argstrParam8 = Conversion.Val(strLine[10]).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType8, ref argintParamRow8, ref argstrParam8); // offset 3
								bool argblnSilent = true;
								Mod996.AutoCalcUpper(ref Module1.intCurrentSys, ref intSite, ref argblnSilent);
							}

							break;
						case "SITESE": // site
							{
								CreateNewSite();
								intSite = Module1.intCurrentGroup;
								switch (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] ?? "")
								{
									case "2": // type I
										switch (strLine[10] ?? "")
										{
											case "1":
												intSiteType = 7;
												break;
											default:
												intSiteType = 8;
												break;
										}

										break;
									case "3": // type II
										switch (strLine[10] ?? "")
										{
											case "3":
												intSiteType = 1;
												break;
											case "4":
												intSiteType = 2;
												break;
											case "5":
												intSiteType = 3;
												break;
											case "6":
												intSiteType = 4;
												break;
											case "7":
												intSiteType = 5;
												break;
											default:
												intSiteType = 6;
												break;
										}

										break;

									case "4": // edacs nar/wide
										switch (strLine[10] ?? "")
										{
											case "8":
												intSiteType = Conversions.ToInteger("9");
												break;
											default:
												intSiteType = Conversions.ToInteger("10");
												break;
										}

										break;
									case "5": // edacs scat
										intSiteType = 11;
										break;
									case "6": // LTR
										intSiteType = 12;
										break;
									default:
										Module1.varSite[Module1.intCurrentSys, 0, 0, 3] = 3.ToString();
										intSiteType = 1;
										break;
								}
								// type
								Module1.varSite[Module1.intCurrentSys, intSite, 0, 9] = intSiteType.ToString();
								// name

								int argChopMode9 = 0;
								Module1.varSite[Module1.intCurrentSys, intSite, 0, 1] = Module1.MakeItKosherSilent(ref strLine[1], ref argChopMode9);
								// qk
								strBuff = strLine[2];
								if (strBuff == "0")
								{
									strBuff = ".";
								}
								else
								{
									strBuff = (Conversion.Val(strBuff) - 1d).ToString();
								}

								Module1.varSite[Module1.intCurrentSys, intSite, 0, 2] = Module1.MakeItKosherQK(ref strBuff);
								break;
							}
					}

					intLine = intLine + 1;
				}
			}
			else
			{
				Interaction.MsgBox("Invalid file, cannot import.");
			}
			if (blnMemFull == true)
			{
				strBuff = "FreeSCAN has insufficient memory to continue importing this file. As a result, not all of the file has been imported. Delete systems and/or channels and try again.";
				intLine = (int)Interaction.MsgBox(strBuff, (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical), "Out of Memory");
			}
			Mod996.ConvLegacyBP();

			return;
		criticerror:
			;

			if (Information.Err().Number != 32755)
			{
				Interaction.MsgBox("Critical error, cannot continue. Error code " + Information.Err().Number);
			}
			if (FileSystem.FreeFile() != 1)
				FileSystem.FileClose(1);
			blnSkipGroup = false;
			return;
		}
		public void ImportMEM246(ref string strFilename)
		{
			// Dim CreateNewSite As Object
			// import an arc246 system
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 208731


							Input:
							On Error GoTo criticerror

							 */
			int intNumSites, ChanNum, intTotalTrunkFreq, intSite = default;
			int intFF, intParam, cnt;
			string strBuff;
			string[] strUSD;
			string strFileType;
			int intLine, intLines, intCnt;
			var blnMemFull = default(bool);
			string[] strLine;
			int intChan, intLastSite;
			int intABP, intGroupCnt;
			bool blnTrunk;
			var intChanID = new int[1001];
			int intSysType, intChanCnt, intSiteType; // number of channels in a given group
			double dblFreq;
			intFF = FileSystem.FreeFile();
			FileSystem.FileOpen(intFF, strFilename, OpenMode.Binary);
			strBuff = Strings.Space((int)FileSystem.LOF(intFF));
			// UPGRADE_WARNING: Get was upgraded to FileGet and has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
			FileSystem.FileGet(1, ref strBuff);
			FileSystem.FileClose(intFF);
			strUSD = Strings.Split(strBuff, "\r");
			intLines = Information.UBound(strUSD);
			blnSkipGroup = true;
			if (intLines < 24)
			{
				intLines = (int)Interaction.MsgBox("File does not appear to be valid", MsgBoxStyle.Critical, "Error");
				blnSkipGroup = false;
				return;
			}

			if (Strings.Mid(strUSD[24], 2, 1) == "T")
			{
				blnTrunk = true;
			}
			else if (Strings.Mid(strUSD[24], 2, 1) == "C")
			{
				blnTrunk = false;
			}
			else
			{
				intLines = (int)Interaction.MsgBox("Error reading file on line 24", MsgBoxStyle.Critical, "Error");
				blnSkipGroup = false;
				return;
			}


			// begin importing
			if (intLines > 0)
			{
				intLine = 0; // set current line
				blnMemFull = false;
				Module1.intCurrentSys = 0;
				Module1.intCurrentGroup = 0;
				Module1.intCurrentChannel = 0;
				intGroupCnt = 0;
				intChanCnt = 0;
				intChan = 0;

				Array.Clear(intChanID, 0, intChanID.Length);
				// Preallocate which channels are going in which group
				strLine = null;
				strBuff = Strings.Replace(strUSD[24], "\n", "", 1, Compare: CompareMethod.Binary);
				strLine = Strings.Split(strBuff, ",");
				for (intChan = 1; intChan <= 20; intChan++)
				{

					strBuff = Conversion.Val(Module1.RemoveQuotes(ref strLine[intChan])).ToString();
					var loopTo = (int)Math.Round(Conversion.Val(strBuff));
					for (intCnt = 1; intCnt <= loopTo; intCnt++)
					{
						intChanID[intChanCnt] = intChan; // channel# intchancnt will be assigned to group#intchan
						intChanCnt = intChanCnt + 1;
					}
				}
				intChan = 0;

				while (!(intLine == intLines | blnMemFull == true))
				{
					strLine = null;
					strUSD[intLine] = Strings.Replace(strUSD[intLine], "\n", "", 1, Compare: CompareMethod.Binary);
					strUSD[intLine] = Strings.Replace(strUSD[intLine], "\"", "", 1, Compare: CompareMethod.Binary);
					strLine = Strings.Split(strUSD[intLine], ",");
					// identify paramaters
					// strLine(0) = MakeItKosherSilent(strLine(0), 0)
					switch (Strings.Left(strLine[0], 6) ?? "")
					{
						case "SYSDAT":
							// create the new system
							if (blnTrunk == false)
							{
								Module1.intCurrentSys = 0;
								MakeNewConvSystem();

								if (Module1.intCurrentSys == 0)
								{
									blnMemFull = true;
								}
								// begin setting system paramters

								int argChopMode = 0;
								strBuff = Module1.MakeItKosherSilent(ref strLine[1], ref argChopMode);
								if (string.IsNullOrEmpty(strBuff))
								{
									string argstrItem = Module1.StripName(ref strFilename);
									int argChopMode1 = 0;
									strBuff = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode1);
								}
								Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = strBuff;

								// system qk
								strBuff = (Conversion.Val(strLine[2]) - 1d).ToString();

								Module1.varSite[Module1.intCurrentSys, 0, 0, 4] = Module1.MakeItKosherQK(ref strBuff);
								// hold time
								strBuff = Conversion.Val(strLine[4]).ToString();
								if (Conversion.Val(strBuff) < 6d)
								{
									Module1.varSite[Module1.intCurrentSys, 0, 0, 5] = strBuff;
								}
							}
							else // create a new trunk system
							{
								Module1.intCurrentSys = 0;
								switch (Conversion.Val(strLine[10])) // convert to compatible system type
																	 // type 1 stan
								{
									case 1d:
										intSysType = 2;
										intSiteType = 7; // type i spl
										break;
									case 2d:
										intSysType = 2;
										intSiteType = 8; // type 2 stan
										break;
									case 3d:
										intSysType = 3;
										intSiteType = 1; // type ii splin
										break;
									case 4d:
										intSysType = 3;
										intSiteType = 2; // type ii 900mhz
										break;
									case 5d:
										intSysType = 3;
										intSiteType = 3; // type ii vhf
										break;
									case 6d:
										intSysType = 3;
										intSiteType = 4; // type ii uhf
										break;
									case 7d:
										intSysType = 3;
										intSiteType = 5; // edacs narrow
										break;
									case 8d:
										intSysType = 4;
										intSiteType = 9; // edacs wide
										break;
									case 9d:
										intSysType = 4;
										intSiteType = 9; // scat
										break;
									case 10d:
										intSysType = 5;
										intSiteType = 11; // ltr
										break;
									case 11d:
										intSysType = 6;
										intSiteType = 12; // P25
										break;
									case 12d:
										intSysType = 4;
										intSiteType = 6; // motorola reband
										break;
									default:
										intSysType = 3;
										intSiteType = 13;
										break;
								}
								MakeNewTrunkSystem(ref intSysType);
								for (intCnt = 1; intCnt <= 20; intCnt++) // this is done so the new site is always created at position 21
									Module1.varSite[Module1.intCurrentSys, intCnt, 0, 10] = "XXXXXXXXXXXXXX";
								CreateNewSite();
								for (intCnt = 1; intCnt <= 20; intCnt++)
									Module1.varSite[Module1.intCurrentSys, intCnt, 0, 10] = "";
								intSite = Module1.intCurrentGroup;
								Module1.varSite[Module1.intCurrentSys, intSite, 0, 9] = intSiteType.ToString();

								if (Module1.intCurrentSys == 0)
								{
									blnMemFull = true;
								}
								// begin setting system paramters

								int argChopMode2 = 0;
								strBuff = Module1.MakeItKosherSilent(ref strLine[1], ref argChopMode2);
								Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = strBuff;
								Module1.varSite[Module1.intCurrentSys, intSite, 0, 1] = strBuff;
								// system qk
								strBuff = Conversion.Val(strLine[2]).ToString();

								Module1.varSite[Module1.intCurrentSys, intSite, 0, 2] = Module1.MakeItKosherQK(ref strBuff);
								// hold time
								strBuff = Conversion.Val(strLine[4]).ToString();
								if (Conversion.Val(strBuff) < 6d)
								{
									Module1.varSite[Module1.intCurrentSys, 0, 0, 5] = strBuff;
								}
							}

							break;
						case "GROUPD":

							// is this group valid?\

							strLine[1] = Strings.Trim(Module1.RemoveQuotes(ref strLine[1])); // trim has to be there to prevent false pos

							strLine[2] = Strings.Trim(Module1.RemoveQuotes(ref strLine[1]));
							if (!string.IsNullOrEmpty(strLine[1]) | !string.IsNullOrEmpty(strLine[2]))
							{
								intGroupCnt = intGroupCnt + 1;
								MakeNewGroup();
								// assign group name

								int argChopMode3 = 0;
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = Module1.MakeItKosherSilent(ref strLine[1], ref argChopMode3);
								// quick key

								strBuff = Module1.MakeItKosherQK(ref strLine[3]);
								Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = strBuff;
								// preassign memory to channels

							}

							break;
						case "CHN":
							// channel data
							if (blnTrunk == false) // import conventional channel
							{
								// get the GID
								strBuff = Module1.varSite[Module1.intCurrentSys, intChanID[intChan], 0, 10];

								intCnt = Module1.InsertChan(ref strBuff, true);
								if (intCnt == -1)
								{
									blnMemFull = true;
									intCnt = 0;
								}
								Module1.ChanInfo[intCnt, 2] = Module1.MakeItKosherFreqSilent(ref strLine[1]); // freq
								int argChopMode4 = 0;
								Module1.ChanInfo[intCnt, 1] = Module1.MakeItKosherSilent(ref strLine[2], ref argChopMode4); // name
								Module1.ChanInfo[intCnt, 5] = Module1.MakeBinary(ref strLine[3]).ToString(); // lockout
								Module1.ChanInfo[intCnt, 6] = Module1.MakeBinary(ref strLine[7]).ToString(); // attenuation
								Module1.ChanInfo[intCnt, 11] = Module1.MakeBinary(ref strLine[6]).ToString(); // toneLO
								int argChopMode5 = 3;
								Module1.ChanInfo[intCnt, 14] = Module1.MakeItKosherSilent(ref strLine[11], ref argChopMode5); // comment
																															  // tone frequency

								Module1.ChanInfo[intCnt, 9] = Mod996.RRToneLookUp(ref strLine[4]).ToString();
								if (Module1.ChanInfo[intCnt, 9] != "0") // set audio type
								{
									Module1.ChanInfo[intCnt, 12] = "1";
								}
								else
								{
									Module1.ChanInfo[intCnt, 12] = "0";
								}

								Module1.ChanInfo[intCnt, 7] = Module1.MakeBinary(ref strLine[11]).ToString(); // priority
								intChan = intChan + 1;
							}
							else
							{
								// get the GID
								strBuff = Module1.varSite[Module1.intCurrentSys, intChanID[intChan], 0, 10];

								intCnt = Module1.InsertChan(ref strBuff, false);
								if (intCnt == -1)
								{
									blnMemFull = true;
									intCnt = 0;
								}
								int argChopMode6 = 0;
								Module1.ChanInfo[intCnt, 2] = Module1.MakeItKosherSilent(ref strLine[1], ref argChopMode6); // TGID
								int argChopMode7 = 0;
								Module1.ChanInfo[intCnt, 1] = Module1.MakeItKosherSilent(ref strLine[2], ref argChopMode7); // name
								Module1.ChanInfo[intCnt, 3] = Module1.MakeBinary(ref strLine[3]).ToString(); // lockout
								int argChopMode8 = 3;
								Module1.ChanInfo[intCnt, 14] = Module1.MakeItKosherSilent(ref strLine[5], ref argChopMode8); // comment
								Module1.ChanInfo[intCnt, 12] = "0"; // set audio type
								Module1.ChanInfo[intCnt, 19] = "NONE"; // number tag
								Module1.ChanInfo[intCnt, 20] = "OFF"; // alert colour
								Module1.ChanInfo[intCnt, 21] = "0"; // alert patt
								Module1.ChanInfo[intCnt, 22] = "0"; // vol offset
								Module1.ChanInfo[intCnt, 4] = "0";
								Module1.ChanInfo[intCnt, 5] = "0";
								intChan += 1;
							}

							break;
						case "TRKFR#":
							// trunk frequency
							if (blnTrunk == true)
							{

								if (!string.IsNullOrEmpty(strLine[1]) | !string.IsNullOrEmpty(strLine[3]))
								{

									intCnt = Module1.InsertTrunkFreq(ref Module1.varSite[Module1.intCurrentSys, intSite, 0, 10]);
									if (intCnt < 1)
									{
										blnMemFull = true;
										intCnt = 0;
									}
									else
									{
										Module1.strTrunkFreq[intCnt, 0] = Module1.MakeItKosherFreqSilent(ref strLine[1]); // frequency
										long argintPos = (long)Math.Round(Conversion.Val(strLine[3]));
										Module1.strTrunkFreq[intCnt, 1] = Module1.MakePositive(ref argintPos).ToString();
										// strTrunkFreq(intCnt, 3) = MakeBinary(strLine(4))'L/O not supported?
									} // LCN
								}
							}

							break;
						case "TRSDAT": // trunk settings
							if (blnTrunk == true)
							{
								Module1.varSite[Module1.intCurrentSys, 0, 0, 11] = Module1.MakeBinary(ref strLine[1]).ToString(); // id search
								Module1.varSite[Module1.intCurrentSys, 0, 0, 12] = Module1.MakeBinary(ref strLine[2]).ToString(); // status flag CHECK THIS
								Module1.varSite[Module1.intCurrentSys, 0, 0, 13] = Module1.MakeBinary(ref strLine[3]).ToString(); // mot end code
								Module1.varSite[Module1.intCurrentSys, 0, 0, 14] = Module1.MakeBinary(ref strLine[4]).ToString(); // afs
								Module1.varSite[Module1.intCurrentSys, 0, 0, 15] = Module1.MakeBinary(ref strLine[5]).ToString(); // i-call
								Module1.varSite[Module1.intCurrentSys, intSite, 0, 8] = Module1.MakeBinary(ref strLine[6]).ToString(); // cconly
								Module1.varSite[Module1.intCurrentSys, 0, 0, 16] = Conversion.Val(strLine[7]).ToString(); // fleetmap number
																														  // band plan
								dblFreq = Conversion.Val(strLine[9]) * 10000d;

								short argintParamType = 0;
								short argintParamRow = 0;
								string argstrParam = Conversion.Str(dblFreq);
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType, ref argintParamRow, ref argstrParam); // base 1
								short argintParamType1 = 2;
								short argintParamRow1 = 0;
								string argstrParam1 = (Conversion.Val(strLine[10]) * 100d).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType1, ref argintParamRow1, ref argstrParam1); // step 1
								short argintParamType2 = 3;
								short argintParamRow2 = 0;
								string argstrParam2 = Conversion.Val(strLine[11]).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType2, ref argintParamRow2, ref argstrParam2); // offset 1
								dblFreq = Conversion.Val(strLine[12]) * 10000d;

								short argintParamType3 = 0;
								short argintParamRow3 = 1;
								string argstrParam3 = Conversion.Str(dblFreq);
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType3, ref argintParamRow3, ref argstrParam3); // base 1
								short argintParamType4 = 2;
								short argintParamRow4 = 1;
								string argstrParam4 = (Conversion.Val(strLine[13]) * 100d).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType4, ref argintParamRow4, ref argstrParam4); // step 1
								short argintParamType5 = 3;
								short argintParamRow5 = 1;
								string argstrParam5 = Conversion.Val(strLine[14]).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType5, ref argintParamRow5, ref argstrParam5); // offset 1
								dblFreq = Conversion.Val(strLine[15]) * 10000d;

								short argintParamType6 = 0;
								short argintParamRow6 = 2;
								string argstrParam6 = Conversion.Str(dblFreq);
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType6, ref argintParamRow6, ref argstrParam6); // base 3
								short argintParamType7 = 2;
								short argintParamRow7 = 2;
								string argstrParam7 = (Conversion.Val(strLine[16]) * 100d).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType7, ref argintParamRow7, ref argstrParam7); // step 3
								short argintParamType8 = 3;
								short argintParamRow8 = 2;
								string argstrParam8 = Conversion.Val(strLine[17]).ToString();
								Mod996.SaveBPParam(ref Module1.intCurrentSys, ref intSite, ref argintParamType8, ref argintParamRow8, ref argstrParam8); // offset 3
								bool argblnSilent = true;
								Mod996.AutoCalcUpper(ref Module1.intCurrentSys, ref intSite, ref argblnSilent);
							}

							break;
					}

					intLine = intLine + 1;
				}
			}
			else
			{
				Interaction.MsgBox("Invalid file, cannot import.");
			}
			if (blnMemFull == true)
			{
				strBuff = "FreeSCAN has insufficient memory to continue importing this file. As a result, not all of the file has been imported. Delete systems and/or channels and try again.";
				intLine = (int)Interaction.MsgBox(strBuff, (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical), "Out of Memory");
			}

			return;
		criticerror:
			;

			if (Information.Err().Number != 32755)
			{
				Interaction.MsgBox("Critical error, cannot continue. Error code " + Information.Err().Number);
			}
			if (FileSystem.FreeFile() != 1)
				FileSystem.FileClose(1);
			blnSkipGroup = false;
			return;
		}
		public void ImportMEM780(ref string strFilename)
		{
			// import an arc780 system
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 230297


							Input:
							On Error GoTo criticerror

							 */
			int ChanNum, intSite;
			string strBuff;
			string[] strUSD;
			int cnt;
			string strFileType;
			int intLine, intLines, intCnt;
			var blnMemFull = default(bool);
			string[] strLine;
			int intChan;
			int intChanCnt, intFF;
			var dblFreq = default(double);
			intFF = FileSystem.FreeFile();
			FileSystem.FileOpen(intFF, strFilename, OpenMode.Binary);
			strBuff = Strings.Space((int)FileSystem.LOF(intFF));
			// UPGRADE_WARNING: Get was upgraded to FileGet and has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
			FileSystem.FileGet(1, ref strBuff);
			FileSystem.FileClose(intFF);
			strUSD = Strings.Split(strBuff, "\r");
			intLines = Information.UBound(strUSD);
			blnSkipGroup = true;
			if (intLines < 24)
			{
				intLines = (int)Interaction.MsgBox("File does not appear to be valid", MsgBoxStyle.Critical, "Error");
				blnSkipGroup = false;
				return;
			}



			// begin importing
			if (intLines > 0)
			{
				intLine = 0; // set current line
				blnMemFull = false;
				Module1.intCurrentSys = 0;
				Module1.intCurrentGroup = 0;
				Module1.intCurrentChannel = 0;
				intChanCnt = 0;
				intChan = 0;
				// create the new system
				Module1.intCurrentSys = 0;
				MakeNewConvSystem();
				if (Module1.intCurrentSys == 0)
				{
					blnMemFull = true;
				}
				// begin setting system paramters


				string argstrItem = Module1.StripName(ref strFilename);
				int argChopMode = 0;
				strBuff = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode);
				Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = strBuff;
				// system qk
				Module1.varSite[Module1.intCurrentSys, 0, 0, 4] = ".";
				// create a group to hold the systems
				MakeNewGroup();
				// assign group name
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = "Banked Group";

				while (!(intLine == intLines | blnMemFull == true))
				{
					strLine = null;
					strUSD[intLine] = Strings.Replace(strUSD[intLine], "\n", "", 1, Compare: CompareMethod.Binary);
					strUSD[intLine] = Strings.Replace(strUSD[intLine], "\"", "", 1, Compare: CompareMethod.Binary);
					strLine = Strings.Split(strUSD[intLine], ",");
					if (Information.UBound(strLine) > 0)
					{
						dblFreq = Conversion.Val(strLine[1]);
					}
					if (Information.IsNumeric(strLine[0]) == true & dblFreq > 0d)
					{
						// channel data
						// get the GID

						intCnt = Module1.InsertChan(ref Module1.varSite[Module1.intCurrentSys, 1, 0, 10], true);
						if (intCnt == -1)
						{
							blnMemFull = true;
							intCnt = 0;
						}
						Module1.ChanInfo[intCnt, 2] = Module1.MakeItKosherFreqSilent(ref strLine[1]); // freq
						int argChopMode1 = 0;
						Module1.ChanInfo[intCnt, 1] = Module1.MakeItKosherSilent(ref strLine[2], ref argChopMode1); // name
						intChan = intChan + 1;
						dblFreq = 0d;
					}

					intLine = intLine + 1;
				}
			}
			else
			{
				Interaction.MsgBox("Invalid file, cannot import.");
			}
			if (blnMemFull == true)
			{
				strBuff = "FreeSCAN has insufficient memory to continue importing this file. As a result, not all of the file has been imported. Delete systems and/or channels and try again.";
				intLine = (int)Interaction.MsgBox(strBuff, (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical), "Out of Memory");
			}

			return;
		criticerror:
			;

			if (Information.Err().Number != 32755)
			{
				Interaction.MsgBox("Critical error, cannot continue. Error code " + Information.Err().Number);
			}
			if (FileSystem.FreeFile() != 1)
				FileSystem.FileClose(1);
			blnSkipGroup = false;
			return;
		}
		public void mnuLastFile_Click(object eventSender, EventArgs eventArgs)
		{
			short index = mnuLastFile.GetIndex((ToolStripMenuItem)eventSender);
			string strBuff;
			strBuff = Interaction.GetSetting("FreeSCAN", "Settings", "File" + index, "");
			int Response;
			blnLoadCmdLine = false;
			if (!Module1.blnChgSaved)
			{
				// warn user changes are going to be lost
				Response = (int)Interaction.MsgBox("Do you wish to save changes to " + Module1.strCurrFile, MsgBoxStyle.YesNoCancel, "Save changes?");
				switch (Response)
				{
					case 6: // save changes
						mnuFileSave_Click(mnuFileSave, new EventArgs());
						LoadSystem(ref strBuff);
						break;
					case 7: // dont save
						LoadSystem(ref strBuff);
						break;
					case 2: // cancel action
						return;
				}
			}
			else
			{
				LoadSystem(ref strBuff);
			}
			DrawSystemTree();

		}

		public void mnuToolsAutoOpt_Click(object eventSender, EventArgs eventArgs)
		{
			// frmSystemEditor.Visible = False
			My.MyProject.Forms.frmOptimizer.Visible = true;
			My.MyProject.Forms.frmOptimizer.GenStats();
		}





		public void MakeNewConvSystem()
		{
			// This is the first part of creating a conventional system
			// this subroutine just sets up the variable so they are ready to accept
			// input from the user

			// first find the total number of existing sites
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 237772


							Input:
							On Error Resume Next

							 */
			int intSite;
			var SiteFound = default(bool);

			if (Conversion.Val(Module1.RadioSetting[20]) == 0d) // no existing sites
			{
				Module1.RadioSetting[20] = 1.ToString();
				Module1.intCurrentSys = 1;
				intSite = 1;
				Module1.intCurrentGroup = 0;
				Module1.intCurrentChannel = 0;
			}
			else
			{
				// loop through and find the first available memory spot for the site
				intSite = 1;
				while (!(SiteFound == true | intSite == Module1.MaxSystems))
				{
					if (Conversion.Val(Module1.varSite[intSite, 0, 0, 3]) == 0d)
					{
						SiteFound = true;
						intSite = intSite - 1;
					}
					intSite = intSite + 1;
				}
				if (intSite == Module1.MaxSystems)
				{
					Interaction.MsgBox("CRITICAL ERROR: " + Module1.MaxSystems + " Site Limit Reached. Just what the hell are you scanning anyways???");
					return;

				}
				Module1.RadioSetting[20] = (Conversions.ToDouble(Module1.RadioSetting[20]) + 1d).ToString();
			}
			Module1.intCurrentSys = intSite;
			Module1.intCurrentGroup = 0;
			Module1.intCurrentChannel = 0;

			// basic variable array is setup, now apply default settings
			if (string.IsNullOrEmpty(Module1.strSysname))
			{
				Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = "System " + Module1.intCurrentSys;
			}
			else
			{
				Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = Module1.strSysname;
			}
			Module1.strSysname = "";
			Module1.varSite[Module1.intCurrentSys, 0, 0, 2] = 0.ToString(); // l/o off
			Module1.varSite[Module1.intCurrentSys, 0, 0, 3] = 1.ToString(); // conventional site, see systype variable for more
			Module1.varSite[Module1.intCurrentSys, 0, 0, 4] = "."; // no quick key
			Module1.varSite[Module1.intCurrentSys, 0, 0, 5] = "0"; // hold time
			Module1.varSite[Module1.intCurrentSys, 0, 0, 6] = "2"; // delay time
			Module1.varSite[Module1.intCurrentSys, 0, 0, 7] = "."; // startupkey
			Module1.varSite[Module1.intCurrentSys, 0, 0, 9] = 0.ToString(); // data skip
			Module1.varSite[Module1.intCurrentSys, 0, 0, 10] = (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 10]) + 1d).ToString(); // number of groups
			Module1.varSite[Module1.intCurrentSys, 0, 0, 8] = "1111111111"; // quick keys enable
			Module1.varSite[Module1.intCurrentSys, 0, 0, 18] = Module1.APCOMode; // for conv sys only apco mode\
			Module1.varSite[Module1.intCurrentSys, 0, 0, 19] = GPS.DefaultLat; // Default latitude
			Module1.varSite[Module1.intCurrentSys, 0, 0, 20] = GPS.DefaultLong; // Default longtitude
			Module1.varSite[Module1.intCurrentSys, 0, 0, 22] = "0"; // gps enable
			Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = "2"; // record out all
			Module1.varSite[Module1.intCurrentSys, 0, 0, 25] = "0"; // emergy alert type
			Module1.varSite[Module1.intCurrentSys, 0, 0, 26] = "0"; // emergy alert volume
			Module1.varSite[Module1.intCurrentSys, 0, 0, 27] = "1"; // mot digital end code
			Module1.varSite[Module1.intCurrentSys, 0, 0, 28] = "NONE";  // number tag
			Module1.varSite[Module1.intCurrentSys, 0, 0, 29] = "1"; // analog agc on
			Module1.varSite[Module1.intCurrentSys, 0, 0, 30] = "1"; // digital agc on
			Module1.varSite[Module1.intCurrentSys, 0, 0, 31] = "400"; // P25 wait time
			Module1.varSite[Module1.intCurrentSys, 0, 0, 32] = "0"; // Protect bit
			Module1.varSite[Module1.intCurrentSys, 0, 0, 33] = "0"; // state
			Module1.varSite[Module1.intCurrentSys, 0, 0, 23] = Module1.CreateGroupID(); // SITE ID
			Module1.varSite[Module1.intCurrentSys, 0, 0, 48] = Module1.APCOMode;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 49] = Module1.APCOThreshold;
			// create default group
			if (Visible == true & blnSkipGroup == false)
				MakeNewGroup(); // dont do this while downloadng
			Module1.MarkChange();
		}

		public void MakeNewGroup()
		{
			// create default group
			int x, TotGroups = default;
			var NewGroupNum = default(int);
			if (Module1.intCurrentGroup == Module1.MaxGroups)
			{
				Interaction.MsgBox("The maximum number of groups has been reached. No more can be created.");
				return;
			}
			if (Module1.intCurrentSys == 0)
			{
				Interaction.MsgBox("Please select or create a system before creating a group.");
				return;
			}
			// check for edacs and ltr limitations
			if (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 3]) == 5d)
			{
				Interaction.MsgBox("This scanner cannot track group ID's in a EDACS SCAT system. As a result, you cannot create a new group");
				DrawSystemTree();
				return;
			}
			// ltr maximum one group limitation
			// Says WHO??
			// If Val(varSite(intCurrentSys, 0, 0, 3)) = 6 And Val(varSite(intCurrentSys, 1, 0, 5)) <> 3 And blnSkipGroup = False Then 'there is already a tgid group present
			// MsgBox("LTR systems can only support one group per system.")
			// ' Exit Sub
			// End If

			// find a spot in memory for new group
			for (x = 1; x <= Module1.MaxGroups; x++)
			{
				if (string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, x, 0, 10]))
				{
					NewGroupNum = x;
					x = Module1.MaxGroups;
				}
				if (Conversion.Val(Module1.varSite[Module1.intCurrentSys, x, 0, 5]) == 1d | Conversion.Val(Module1.varSite[Module1.intCurrentSys, x, 0, 5]) == 2d)
					TotGroups = TotGroups + 1;
			}

			if (TotGroups == 20 | NewGroupNum == 0)
			{
				Interaction.MsgBox("This scanner only supports 20 groups per system.");
				return;
			}
			// ltr one group limitation

			Module1.intCurrentGroup = NewGroupNum;


			Module1.varSite[Module1.intCurrentSys, 0, 0, 10] = (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 10]) + 1d).ToString();
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6] = GPS.DefaultLat; // Default latitude
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7] = GPS.DefaultLong; // Default longtitude

			if (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 3]) == 1d) // create a conventional group
			{

				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = "Group " + (TotGroups + 1);
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = "."; // quick key
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 3] = 0.ToString(); // no lockout

				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10] = Module1.CreateGroupID();
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5] = 1.ToString();
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8] = "1"; // gps  range
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9] = "0"; // gps enable
			}
			else
			{
				// create trunk group

				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = "TGID Group " + (TotGroups + 1);
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2] = "."; // quick key
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 3] = 0.ToString(); // no lockout

				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10] = Module1.CreateGroupID();
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5] = 2.ToString();
				// gps stuff
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8] = "1"; // gps  range
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9] = "0";
			} // gps enable
			if (blnSkipGroup == false)
			{
				DrawSystemTree();
			}
			if (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 3]) == 6d & NewGroupNum >= 3 & blnSkipGroup == false)
			{
				// ("LTR systems can only support one group per system.")
				string argintMessage = "Caution: Not all scanners support more than 1 group for LTR!";
				DispStat(ref argintMessage);
			}
		}




		private void frmSystemEditor_Resize(object eventSender, EventArgs eventArgs)
		{
			FormReSize();
		}

		private void frmSystemEditor_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{

			// UPGRADE_ISSUE: Event parameter Cancel was not upgraded. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="FB723E3C-1C06-4D2B-B083-E6CD0D334DA8"'
			// Cancel = intCancel
		}



		public void mnuCopyChannel_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.intCurrentChannel != 0)
				CopyChannel();
			// copy a site, group, or system
			// Determine what is select
			int intParam, intCnt, intNumGroups = default;
			var strID = new string[278];
			int intMaxChan, intParam1;
			string strBuff;
			int intNumChan, intCurChan, intChan;
			if (Module1.intCurrentSys == 0)
			{
				return; // nothing to do
			}
			else if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup == 0)
			{
				// copy a system
				Module1.ChanCopy = null;

				Array.Clear(Module1.strSysCopy, 0, Module1.strSysCopy.Length);
				intCurChan = 0;
				intMaxChan = 0;
				// Copy the entire system to buffer
				for (intCnt = 0; intCnt <= Module1.MaxGroups; intCnt++)
				{
					for (intParam = 0; intParam <= Module1.MaxSetting; intParam++)

						Module1.strSysCopy[intCnt, intParam] = Module1.varSite[Module1.intCurrentSys, intCnt, 0, intParam];
					// save all groups IDs for later referencing
					if (!string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, intCnt, 0, 10]))
					{
						intNumGroups = intNumGroups + 1;
						strID[intNumGroups] = Module1.varSite[Module1.intCurrentSys, intCnt, 0, 10];
					}
				}


				Module1.strSysCopy[0, 23] = Module1.CreateGroupID();
				// Count how many channels are going to be needed
				var loopTo = intNumGroups;
				for (intCnt = 1; intCnt <= loopTo; intCnt++)
				{
					strBuff = Module1.varSite[Module1.intCurrentSys, intCnt, 0, 10];
					var loopTo1 = Module1.MaxChan;
					for (intParam = 0; intParam <= loopTo1; intParam++)
					{
						if ((Module1.ChanInfo[intParam, 10] ?? "") == (strBuff ?? "") & !string.IsNullOrEmpty(Module1.ChanInfo[intParam, 10])) // does this channel belong to the system being copied?
						{
							intMaxChan = intMaxChan + 1;
						}
					}
					for (intParam = 0; intParam <= Module1.MaxTrunkFreq; intParam++)
					{
						if ((Module1.strTrunkFreq[intParam, 2] ?? "") == (strBuff ?? "") & !string.IsNullOrEmpty(Module1.strTrunkFreq[intParam, 2])) // does this channel belong to the system being copied?
						{
							intMaxChan = intMaxChan + 1;
						}
					}
				}
				Module1.ChanCopy = new string[intMaxChan + 1 + 1, 31];

				// Copy all of the channels over
				for (intCnt = 1; intCnt <= Module1.MaxGroups; intCnt++)
				{
					strBuff = Module1.varSite[Module1.intCurrentSys, intCnt, 0, 10];
					if (!string.IsNullOrEmpty(strBuff))
					{
						var loopTo2 = Module1.MaxChan;
						for (intParam = 0; intParam <= loopTo2; intParam++)
						{
							if ((Module1.ChanInfo[intParam, 10] ?? "") == (strBuff ?? "")) // does this channel belong to the system being copied?
							{
								// copy this channel to the buffer
								intCurChan = intCurChan + 1;
								for (intParam1 = 0; intParam1 <= Module1.MaxChanSetting; intParam1++)
									Module1.ChanCopy[intCurChan, intParam1] = Module1.ChanInfo[intParam, intParam1];
							}
						}
						for (intParam = 0; intParam <= Module1.MaxTrunkFreq; intParam++)
						{
							if ((Module1.strTrunkFreq[intParam, 2] ?? "") == (strBuff ?? "")) // does this channel belong to the system being copied?
							{
								// copy this frequency to the buffer
								intCurChan = intCurChan + 1;
								for (intParam1 = 0; intParam1 <= 2; intParam1++)
									Module1.ChanCopy[intCurChan, intParam1] = Module1.strTrunkFreq[intParam, intParam1];
							}
						}
					}
				}

				// finally, write the chancopy type variable and set other variables
				if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "1")
				{
					mnuPasteChannel.Text = "Paste (" + Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + " Conv System)";
				}
				else
				{
					mnuPasteChannel.Text = "Paste (" + Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + " Trunk System)";
				}
				Module1.ChanCopy[0, 0] = "SYSTEM";
				string argintMessage = "System " + Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + " copied to clipboard";
				DispStat(ref argintMessage);
			}
			else if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup != 0 & treeSystems.Focused)
			{
				// copy a group or site
				// determine what is being copied\
				Module1.ChanCopy = null;

				Array.Clear(Module1.strSysCopy, 0, Module1.strSysCopy.Length);
				intCurChan = 0;
				intMaxChan = 0;
				intNumChan = 0;
				strBuff = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10];
				if (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5] == "3") // a site
				{
					// Count how many channels are associated with it
					for (intChan = 0; intChan <= Module1.MaxTrunkFreq; intChan++)
					{
						if ((Module1.strTrunkFreq[intChan, 2] ?? "") == (strBuff ?? ""))
						{
							intNumChan = intNumChan + 1;
						}
					}
					Module1.ChanCopy = new string[intNumChan + 2 + 1, 11];
					Module1.ChanCopy[0, 0] = "TRUNKSITE";
					// copy all the channels to the buffer first
					if (intNumChan != 0)
					{
						for (intChan = 1; intChan <= Module1.MaxTrunkFreq; intChan++)
						{
							if ((Module1.strTrunkFreq[intChan, 2] ?? "") == (strBuff ?? ""))
							{
								intCurChan = intCurChan + 1;
								Module1.ChanCopy[intCurChan, 0] = Module1.strTrunkFreq[intChan, 0];
								Module1.ChanCopy[intCurChan, 1] = Module1.strTrunkFreq[intChan, 1];
								Module1.ChanCopy[intCurChan, 2] = Module1.strTrunkFreq[intChan, 2];
							}
						}
					}
					mnuPasteChannel.Text = "Paste (" + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] + " Trunk Site)";
				}
				else // a group
				{
					var loopTo3 = Module1.MaxChan;
					for (intChan = 0; intChan <= loopTo3; intChan++)
					{
						if ((Module1.ChanInfo[intChan, 10] ?? "") == (strBuff ?? ""))
						{
							intNumChan = intNumChan + 1;
						}
					}
					Module1.ChanCopy = new string[intNumChan + 2 + 1, 31];
					if (intNumChan != 0)
					{
						var loopTo4 = Module1.MaxChan;
						for (intChan = 1; intChan <= loopTo4; intChan++)
						{
							if ((Module1.ChanInfo[intChan, 10] ?? "") == (strBuff ?? ""))
							{
								intCurChan = intCurChan + 1;
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
									Module1.ChanCopy[intCurChan, intParam] = Module1.ChanInfo[intChan, intParam];
							}
						}
					}
					switch (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5] ?? "")
					{
						case "1":
							Module1.ChanCopy[0, 0] = "CONVGROUP";
							break;
						case "2":
							Module1.ChanCopy[0, 0] = "TRUNKGROUP";
							break;
					}
					mnuPasteChannel.Text = "Paste (" + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] + " Group)";
				}
				// now copy the rest of the group information
				for (intParam = 0; intParam <= Module1.MaxSetting; intParam++)

					Module1.strSysCopy[0, intParam] = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, intParam];
				string argintMessage1 = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] + " copied to clipboard.";
				DispStat(ref argintMessage1);
			}
			else if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup != 0 & Module1.intCurrentChannel != 0)
			{
				CopyChannel();
			}
		}
		public void CopyChannel()
		{
			if (Module1.blnDebug == false)
				;
			// copies channels to buffer
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 259841


							Input:
							On Error Resume Next

							 */
			int intStartrow, intEndRow;
			int intNumRow;
			int intParam, intRow, intChan, intBuff = default;
			string strBuffer;
			int intCol, intColSel;
			if (frmGroupConv.Visible == true)
			{
				// copy trunked channels
				BuildGridArray();
				if (intGridSel is Array == false)
					return;
				intNumRow = Information.UBound(intGridSel);
				Module1.ChanCopy = new string[intNumRow + 2 + 1, 31];
				Module1.ChanCopy[0, 0] = "CONV";

				var loopTo = intNumRow;
				for (intRow = 0; intRow <= loopTo; intRow++)
				{
					intBuff = intBuff + 1;
					int argintChan = intGridSel[intRow] + 1;
					intChan = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref argintChan);
					for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						Module1.ChanCopy[intBuff, intParam] = Module1.ChanInfo[intChan, intParam];
				}
				// Copy channels to the actual clipboard
				mnuPasteChannel.Text = "Paste (" + intBuff + " Conventional Channels)";
				string argintMessage = intBuff + " channel(s) copied to buffer.";
				DispStat(ref argintMessage);
				blnSuccess = true;
				grdConvChan.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
				strBuffer = grdConvChan.GetClipboardContent().GetText();
				My.MyProject.Computer.Clipboard.Clear();
				My.MyProject.Computer.Clipboard.SetText(strBuffer);
			}
			else if (frmGroupTrunk.Visible == true)
			{
				// copy trunked channels
				BuildGridArray();
				if (intGridSel is Array == false)
					return;
				intNumRow = Information.UBound(intGridSel);
				Module1.ChanCopy = new string[intNumRow + 2 + 1, 31];
				Module1.ChanCopy[0, 0] = "TGID";
				var loopTo1 = intNumRow;
				for (intRow = 0; intRow <= loopTo1; intRow++)
				{
					intBuff = intBuff + 1;
					int argintChan1 = intGridSel[intRow] + 1;
					intChan = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref argintChan1);
					for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						Module1.ChanCopy[intBuff, intParam] = Module1.ChanInfo[intChan, intParam];
				}
				// Copy channels to the actual clipboard


				mnuPasteChannel.Text = "Paste (" + intBuff + " TGID)";
				string argintMessage1 = intBuff + " channel(s) copied to buffer.";
				DispStat(ref argintMessage1);
				blnSuccess = true;
				grdTGID.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
				strBuffer = grdTGID.GetClipboardContent().GetText();
				My.MyProject.Computer.Clipboard.Clear();
				My.MyProject.Computer.Clipboard.SetText(strBuffer);
			}
			else if (grdTrunkFreq.Visible == true & tabTrunkSite.SelectedIndex == 1)
			{
				// copy trunked channels
				strBuffer = "";
				BuildGridArray();
				if (intGridSel is Array == false)
					return;
				intNumRow = Information.UBound(intGridSel);
				Module1.ChanCopy = new string[intNumRow + 2 + 1, 6];
				Module1.ChanCopy[0, 0] = "TRN";

				var loopTo2 = intNumRow;
				for (intRow = 0; intRow <= loopTo2; intRow++)
				{
					intBuff = intGridSel[intRow];
					Module1.ChanCopy[intRow + 1, 1] = Conversions.ToString(grdTrunkFreq[0, intBuff].Value); // freq
					Module1.ChanCopy[intRow + 1, 2] = Conversions.ToString(grdTrunkFreq[1, intBuff].Value); // lcn
					string argstrValue = Conversions.ToString(grdTrunkFreq[2, intBuff].Value);
					Module1.ChanCopy[intRow + 1, 3] = Module1.MakeBinary(ref argstrValue).ToString();
					grdTrunkFreq[2, intBuff].Value = argstrValue; // l/o status
					Module1.ChanCopy[intRow + 1, 5] = Conversions.ToString(grdTrunkFreq[3, intBuff].Value); // vol adjust
					Module1.ChanCopy[intRow + 1, 4] = Conversions.ToString(grdTrunkFreq[4, intBuff].Value); // num tag
				}
				mnuPasteChannel.Text = "Paste (" + intBuff + " Trunk Frequencies)";
				grdTrunkFreq.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
				strBuffer = grdTrunkFreq.GetClipboardContent().GetText();
				My.MyProject.Computer.Clipboard.Clear();
				My.MyProject.Computer.Clipboard.SetText(strBuffer);
				blnSuccess = true;
			}
			else
			{
				Interaction.MsgBox("Please select a conventional group, TGID group, or the trunk frequencies you wish to copy.");
			}
		}
		private void mnuCreateGroup_Click()
		{
			MakeNewGroup();
			Module1.UpdateTreeSelection();
			UpdateViewMode();
			// automatic highlighting of default group name
			if (txtConvGroupName.Visible == true)
			{
				txtConvGroupName.Focus();
				txtConvGroupName.SelectionStart = 0;
				txtConvGroupName.SelectionLength = Strings.Len(txtConvGroupName.Text);
			}
			else if (txtTGIDGroupName.Visible == true)
			{
				{
					var withBlock = txtTGIDGroupName;
					withBlock.Focus();
					withBlock.SelectionStart = 0;
					withBlock.SelectionLength = Strings.Len(withBlock.Text);
				}
			}
		}

		public void mnuCreateNewSystem_Click()
		{
			// create a new site
			// first, find out what type of site
			// brings up a dialog box to ask the user for the site type
			Enabled = false;
			My.MyProject.Forms.frmNewSite.Enabled = true;
			My.MyProject.Forms.frmNewSite.Visible = true;
			My.MyProject.Forms.frmNewSite.cmdSelectSysType.Focus();
			// MarkChange()
		}

		public void CreateNewSystem()
		{
			// called from the frmNewSite dialog box
			if (Module1.ChosenSysType == 0)
			{
				return; // user abort or invalid input
			}
			else if (Module1.ChosenSysType == 1)  // conventional
			{
				// setup for conventional system
				// first setup variable array
				MakeNewConvSystem();
				// DrawSystemTree
				string argMode1 = "SystemEdit";
				ViewMode(ref argMode1); // Turns on right screen for user editing
			}
			else
			{
				int argSysType = Module1.ChosenSysType;
				MakeNewTrunkSystem(ref argSysType);
				// DrawSystemTree
				string argMode = "TrunkSysSetup";
				ViewMode(ref argMode);
			}
			Module1.UpdateTreeSelection();
			UpdateViewMode();
			// Call treeSystems_Click(treeSystems, New System.EventArgs())
			Module1.MarkChange();
		}
		public string ViewMode(ref string Mode)
		{
			string ViewModeRet = default;
			ViewModeRet = null;
			// this function turns various frames on/off to suit the current desired view mode
			frmSiteOptConv[0].Visible = false;
			frmGroupConv.Visible = false;
			frmGroupTrunk.Visible = false;

			frmFleetMap.Visible = false;
			frmTrunkSys.Visible = false;
			tabTrunkSite.Visible = false;
			mnuSort.Enabled = false;
			NewSiteToolStripButton2.Enabled = false;
			mnuEditJustChan.Enabled = false;
			mnuEditFreqFill.Enabled = false;

			switch (Strings.UCase(Mode) ?? "")
			{
				case "SYSTEMEDIT":
					frmSiteOptConv[0].Visible = true;
					LoadData(ref Mode);
					break;
				case "CONVSYSGROUP":
					frmGroupConv.Visible = true;
					mnuSort.Enabled = true;
					Module1.intCurrentChannel = 1;
					LoadData(ref Mode);
					mnuEditJustChan.Enabled = true;
					mnuEditFreqFill.Enabled = true;
					break;
				case "TRUNKSYSSETUP":
					frmTrunkSys.Visible = true;
					LoadData(ref Mode);
					NewSiteToolStripButton2.Enabled = true;
					break;
				case "TRUNKSITESETUP":
					{
						tabTrunkSite.Visible = true;
						// tabTrunkSite.Tab = 0
						LoadData(ref Mode);
						string argDest = "TRUNKFREQ";
						LoadData(ref argDest);
						NewSiteToolStripButton2.Enabled = true;
						break;
					}
				case "APCOBP":
					LoadData(ref Mode);
					NewSiteToolStripButton2.Enabled = true;
					break;
				case "TRUNKFREQ":
					LoadData(ref Mode);
					NewSiteToolStripButton2.Enabled = true;
					break;
				case "GROUPTRUNK":
					frmGroupTrunk.Visible = true;
					mnuSort.Enabled = true;
					Module1.intCurrentChannel = 1;
					LoadData(ref Mode);
					NewSiteToolStripButton2.Enabled = true;
					mnuEditJustChan.Enabled = true;
					break;
				case "FLEETMAP":
					frmFleetMap.Visible = true;
					LoadData(ref Mode);
					NewSiteToolStripButton2.Enabled = true;
					break;
				default:
					break;
					// everything stays off
			}

			return ViewModeRet;
		}
		public string LoadData(ref string Dest)
		{
			string LoadDataRet = default;
			// this function loads data from the memory array
			// and into checkboxes, text boxes etc for editing
			// Exit Function
			LoadDataRet = null;
			int x, cnt;
			int intNumFreqs;
			string strQGL, strBuff;
			string[] strVars;
			string[] strSet;

			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 270053


							Input:
							On Error Resume Next

							 */
			blnBusy = true;

			int intnumFreq;
			int intLCN;

			switch (Strings.UCase(Dest) ?? "")
			{
				case "SYSTEMEDIT": // conventional system edit
					txtSiteName.Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1];
					chkSiteLockedOut.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 2]));
					cmbQuickKey.Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 4];
					cmbConvStartupKey.Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 7];
					cmbConvHoldTime.Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 5];
					cmbConvDelayTime.Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 6];
					chkDataSkip.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 9]));
					optConvTapeOut[(short)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 24]))].Checked = Conversions.ToBoolean(1);
					chkSysGPSEnable.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 22]));
					lblSysLong.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 20]);
					lblSysLat.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 19]);
					lblSysRange.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 21]) + " Miles / " + Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 21]) * 1.60934d + " KMs";
					// load quick keys
					if (Strings.Len(Module1.varSite[Module1.intCurrentSys, 0, 0, 8]) != 10) // valid quick key data is not present
					{
						strQGL = "1111111111";
					}
					else
					{
						strQGL = Module1.varSite[Module1.intCurrentSys, 0, 0, 8];
					}
					for (cnt = 1; cnt <= 10; cnt++)

						chkQGLCnv[(short)cnt].CheckState = (CheckState)Math.Round(Conversion.Val(Strings.Mid(strQGL, cnt, 1)));
					// 396xt options
					chkCnvAGCA.CheckState = (CheckState)Module1.MakeBinary(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 29]);
					chkCnvAGCD.CheckState = (CheckState)Module1.MakeBinary(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 30]);
					txtCnvNumTag.Text = Mod996.MakeItKosherNumTag(Module1.varSite[Module1.intCurrentSys, 0, 0, 28]);
					cmbCnvP25Wait.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 31]).ToString();
					// system protect
					chkCnvSysProtect.Checked = Module1.MakeBoolean(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 32]);
					// apco settings
					if (!string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, 0, 0, 48]))
					{
						cmbAPCO[0].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 48];
						cmbAPCO[1].Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 49]).ToString();
					}
					else
					{
						cmbAPCO[0].Text = Module1.APCOMode;
						cmbAPCO[1].Text = Module1.APCOThreshold;
						Module1.varSite[Module1.intCurrentSys, 0, 0, 48] = Module1.APCOMode;
						Module1.varSite[Module1.intCurrentSys, 0, 0, 49] = Module1.APCOThreshold;
					}
					// State
					strBuff = Module1.varSite[Module1.intCurrentSys, 0, 0, 33];
					if (!Information.IsNumeric(strBuff))
					{
						Module1.varSite[Module1.intCurrentSys, 0, 0, 33] = "0";
					}
					cmbConvState.Text = Module1.varState[(int)Math.Round(Conversion.Val(strBuff)), 1];
					break;
				case "CONVSYSGROUP":
					txtConvGroupName.Text = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];
					cmbConvGroupQuickKey.Text = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2];
					chkConvGroupLockout.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 3]));
					// GPS PARAMETERS
					chkCnvGrpGPS.CheckState = (CheckState)Module1.MakeBinary(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9]);
					lblCnvGrpLat.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6]);
					lblCnvGrpLong.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7]);
					lblCnvGrpRange.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8]) + " Miles / " + Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8]) * 1.60934d + " KMs";

					LoadConvChanGrid();
					break;
				case "TRUNKSITESETUP":

					LoadAPCOBP();
					blnBusy = true;
					txtTrunkSiteName.Text = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];
					cmbSiteQK.Text = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2];
					cmbTrnSiteStartupKey.Text = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 12];
					cmbTrnSiteHoldTime.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 4]).ToString();
					if (!string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6]))
					{
						cmbTrnModMode.Text = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6];
					}
					// site type stuff, gets more complicated
					cmbTrnSiteType.Items.Clear();
					switch (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] ?? "")
					{
						case var @case when @case == (2.ToString() ?? ""): // motorola type 1
							cmbTrnSiteType.Items.Add(Module1.SiteType[7, 0]); // standard
							cmbTrnSiteType.Items.Add(Module1.SiteType[8, 0]); // splinter
							cmbTrnSiteType.Items.Add(Module1.SiteType[16, 0]); // custom
							switch (Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9]))
							{
								case 7d:
									cmbTrnSiteType.SelectedIndex = 0;
									break;
								case 8d:
									cmbTrnSiteType.SelectedIndex = 1;
									break;
								default:
									cmbTrnSiteType.SelectedIndex = 2;
									break;
							}

							break;
						case var case1 when case1 == (3.ToString() ?? ""): // motorola type II
							cmbTrnSiteType.Items.Add(Module1.SiteType[1, 0]);
							cmbTrnSiteType.Items.Add(Module1.SiteType[2, 0]);
							cmbTrnSiteType.Items.Add(Module1.SiteType[3, 0]);
							cmbTrnSiteType.Items.Add(Module1.SiteType[4, 0]);
							cmbTrnSiteType.Items.Add(Module1.SiteType[5, 0]);
							cmbTrnSiteType.Items.Add(Module1.SiteType[6, 0]);
							cmbTrnSiteType.Items.Add(Module1.SiteType[13, 0]);

							cnt = (int)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9]));

							if (cnt > 0 & cnt < 7)
							{
								cmbTrnSiteType.SelectedIndex = (int)Math.Round(Conversion.Val((Conversions.ToDouble(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9]) - 1d).ToString()));
							}

							else if (cnt == 13)  // Mot type II Custom
							{
								cmbTrnSiteType.SelectedIndex = 6;
							}
							else
							{
								cmbTrnSiteType.SelectedIndex = 0;
							}

							break;
						case var case2 when case2 == (4.ToString() ?? ""): // edacs narrow/wide
							cmbTrnSiteType.Items.Add(Module1.SiteType[9, 0]);
							cmbTrnSiteType.Items.Add(Module1.SiteType[10, 0]);
							if (Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9]) == 10d)
							{
								cmbTrnSiteType.SelectedIndex = 1;
							}
							else
							{
								cmbTrnSiteType.SelectedIndex = 0;
							}

							break;
						case var case3 when case3 == (5.ToString() ?? ""): // edacs SCAT
							cmbTrnSiteType.Items.Add(Module1.SiteType[11, 0]);
							cmbTrnSiteType.SelectedIndex = 0;
							break;
						case var case4 when case4 == (6.ToString() ?? ""): // LTR
							cmbTrnSiteType.Items.Add(Module1.SiteType[12, 0]);
							cmbTrnSiteType.SelectedIndex = 0;
							break;
						case var case5 when case5 == (7.ToString() ?? ""): // p25 standard
							cmbTrnSiteType.Items.Add(Module1.SiteType[14, 0]);
							cmbTrnSiteType.SelectedIndex = 0;
							break;
						case var case6 when case6 == (8.ToString() ?? ""): // p25 one freq trunk
							cmbTrnSiteType.Items.Add(Module1.SiteType[15, 0]);
							cmbTrnSiteType.SelectedIndex = 0;
							break;
						case var case7 when case7 == (9.ToString() ?? ""): // MotoTurbo
							cmbTrnSiteType.Items.Add(Module1.SiteType[17, 0]);
							cmbTrnSiteType.SelectedIndex = 0;
							break;
						case var case8 when case8 == (10.ToString() ?? ""): // DMR
							cmbTrnSiteType.Items.Add(Module1.SiteType[18, 0]);
							cmbTrnSiteType.SelectedIndex = 0;
							break;
					}

					// GPS Stuff
					chkTrnGPSEnable.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 16]));

					lblTrnLong.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 14]);

					lblTrnLat.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 13]);
					lblTrnRange.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 15]) + " Miles / " + Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 15]) * 1.60934d + " KMs";

					// control channel only
					if (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9] == "14" | Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9] == "6")
					{
						// P25 site, CCO mode enforce on
						Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8] = "1";
						chkControlChanOnly.Enabled = false;
					}
					else
					{
						chkControlChanOnly.Enabled = true;
					}
					chkControlChanOnly.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8]));
					// LO
					chkTrnSiteLO.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 3]));
					chkTrnSiteAtt.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7]));
					// APCO Setting
					if (!string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 26]))
					{
						cmbAPCO[2].Text = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 26];
						cmbAPCO[3].Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 27]).ToString();
					}
					else
					{
						cmbAPCO[2].Text = Module1.APCOMode;
						cmbAPCO[3].Text = Module1.APCOThreshold;
						Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 26] = Module1.APCOMode;
						Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 27] = Module1.APCOThreshold;
					}


					// xt p25 wait time
					cmbTrnP25Wait.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 61]).ToString();
					// Load the Band Plan
					{
						var withBlock = grdReband;
						withBlock.Rows.Clear();
						withBlock.RowCount = 6;

						strBuff = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 62];
						if (Strings.Len(strBuff) > 10)
						{
							strVars = Strings.Split(strBuff, "@");
							if (Information.UBound(strVars) == 5)
							{
								for (x = 0; x <= 5; x++)
								{
									strSet = null;
									strSet = Strings.Split(strVars[x], ",");
									if (Information.UBound(strSet) == 3)
									{

										double argdblFreq = Conversion.Val(strSet[0]) / 10000d;
										grdReband[0, x].Value = Module1.FormatFreq(ref argdblFreq); // low freq
										double argdblFreq1 = Conversion.Val(strSet[1]) / 10000d;
										grdReband[1, x].Value = Module1.FormatFreq(ref argdblFreq1); // upper freq
																									 // step
										for (cnt = 0; cnt <= 31; cnt++)
										{
											if ((strSet[2] ?? "") == (Module1.strMcpStep[cnt] ?? ""))
											{
												grdReband[2, x].Value = Conversion.Val(Conversions.ToDouble(Module1.strMcpStep[cnt]) / 100d).ToString("###0.0#");
												cnt = 31;
											}
										}
										grdReband[3, x].Value = strSet[3]; // offset
									}
								}
							}
						}
						else
						{
							// no data, leave it blank?
						}
					}
					// Site note
					lblSiteNote1.Text = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 28];
					// State
					strBuff = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 32];
					if (Information.IsNumeric(strBuff))
					{
						cmbSiteState.Text = Module1.varState[(int)Math.Round(Conversion.Val(strBuff)), 1];
					}
					else
					{
						cmbSiteState.Text = "Off";
						Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 32] = "0";
					}

					break;

				case "TRUNKSYSSETUP":

					// id/scan or search mode
					txtTrunkSysName.Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1];
					switch (Module1.varSite[Module1.intCurrentSys, 0, 0, 11] ?? "")
					{
						case var case9 when case9 == (1.ToString() ?? ""):
							optIDSearch.Checked = Conversions.ToBoolean(1);
							break;
						default:
							optIDScan.Checked = Conversions.ToBoolean(1);
							break;
					}
					switch (Module1.varSite[Module1.intCurrentSys, 0, 0, 14] ?? "")
					{
						case var case10 when case10 == (1.ToString() ?? ""):
							optEDACSIDAFS.Checked = true;
							break;
						default:
							optEDACSIDDec.Checked = true;
							break;
					}
					cmbTrunkSysDelay.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 6]).ToString();
					// motorola status bit
					chkMotStatusBit.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 12]));
					// i-call
					chkICall.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 15]));
					// mot end code
					chkUseMotEndCode.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 13]));
					chkMotDigEndCode.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 27]));
					cmbTrnEmergAlertType.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 25]).ToString();
					cmbTrnEmergAlertLevel.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 26]).ToString();

					// quick key
					cmbTrnSysQK.SelectedIndex = 0; // always at non set since systems cant have qks

					x = (int)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 3]));
					// If x = 9 Or x = 10 Then ' if this is a mototrbo or dmr system, only one site type avail
					// cmbTrnSysType.SelectedIndex = 0

					if (Conversion.Val(x) > 1d)
					{
						cmbTrnSysType.SelectedIndex = x - 2;
					}
					// 396xt options
					chkTrnAGCA.CheckState = (CheckState)Module1.MakeBinary(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 29]);
					chkTrnAGCD.CheckState = (CheckState)Module1.MakeBinary(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 30]);
					txtTrnNumTag.Text = Mod996.MakeItKosherNumTag(Module1.varSite[Module1.intCurrentSys, 0, 0, 28]);
					switch (Module1.varSite[Module1.intCurrentSys, 0, 0, 52] ?? "")
					{
						case "0":
							cmbTrnAltPat.Text = "On";
							break;
						case "1":
							cmbTrnAltPat.Text = "Slow";
							break;
						case "2":
							cmbTrnAltPat.Text = "Fast";
							break;
					}
					if (!string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, 0, 0, 51]))
					{
						cmbTrnAltCol.Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 51];
					}
					else
					{
						cmbTrnAltCol.Text = "Off";
						Module1.varSite[Module1.intCurrentSys, 0, 0, 51] = "OFF";
					}
					optTrnRecord[(short)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 24]))].Checked = Conversions.ToBoolean(1);
					// priority ID scan
					chkTrnPriScan.Checked = Module1.MakeBoolean(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 54]);
					// P25 NAC Search
					txtP25NacSearch.Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 53];
					if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "8")
					{
						txtP25NacSearch.Enabled = true;
					}
					else
					{
						txtP25NacSearch.Enabled = false;
					}
					// load quick keys
					if (Strings.Len(Module1.varSite[Module1.intCurrentSys, 0, 0, 8]) != 10) // valid quick key data is not present
					{
						strQGL = "1111111111";
					}
					else
					{
						strQGL = Module1.varSite[Module1.intCurrentSys, 0, 0, 8];
					}
					for (cnt = 1; cnt <= 10; cnt++)

						chkQGLTrn[(short)cnt].CheckState = (CheckState)Math.Round(Conversion.Val(Strings.Mid(strQGL, cnt, 1)));
					// number of tgid
					intNumFreqs = 0;
					for (cnt = 1; cnt <= Module1.MaxGroups; cnt++)
					{

						if (Module1.varSite[Module1.intCurrentSys, cnt, 0, 5] == "2") // this is a tgid group
						{

							intNumFreqs = intNumFreqs + GetNumChan(ref Module1.intCurrentSys, ref cnt);
						}
					}
					if (intNumFreqs > 500)
					{
						strQGL = intNumFreqs + " TGIDs in this system (Over maximum TGID Limit!)";
						lblTGIDStat.ForeColor = ColorTranslator.FromOle(0xFF);
					}
					else if (intNumFreqs > 250)
					{
						strQGL = intNumFreqs + " TGIDs in this system (Over limit for all except XT scanners)";
						lblTGIDStat.ForeColor = ColorTranslator.FromOle(unchecked((int)0x80000012));
					}
					else if (intNumFreqs > 200)
					{
						strQGL = intNumFreqs + " TGIDs in this system (Over limit for 246/330/396T)";
						lblTGIDStat.ForeColor = ColorTranslator.FromOle(unchecked((int)0x80000012));
					}
					else
					{
						strQGL = intNumFreqs + " TGIDs in this system.";
						lblTGIDStat.ForeColor = ColorTranslator.FromOle(unchecked((int)0x80000012));
					}
					lblTGIDStat.Text = strQGL;
					// system protect
					chkTrnSysProtect.Checked = Module1.MakeBoolean(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 32]);
					break;
				case "TRUNKFREQ":
					// load all current trunk frequencies for the current site
					{
						var withBlock1 = grdTrunkFreq;
						intnumFreq = 0;
						intLCN = 0;
						// if there are anyfrequencies, proceed to load them
						withBlock1.EndEdit();
						withBlock1.ClearSelection();
						withBlock1.Refresh();
						withBlock1.RowCount = 0;
						intnumFreq = 0;
						for (x = 1; x <= Module1.MaxTrunkFreq; x++)
						{
							// does this belong to the current group?
							if ((Module1.strTrunkFreq[x, 2] ?? "") == (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10] ?? ""))
							{
								withBlock1.RowCount = withBlock1.RowCount + 1;
								double argdblFreq2 = Conversion.Val(Module1.strTrunkFreq[x, 0]);
								grdTrunkFreq[0, intnumFreq].Value = Module1.FormatFreq(ref argdblFreq2); // freq
								grdTrunkFreq[1, intnumFreq].Value = Module1.strTrunkFreq[x, 1]; // cln
								if (Module1.strTrunkFreq[x, 3] == "1")
								{
									grdTrunkFreq[2, intnumFreq].Value = true; // lo
								}
								else
								{
									grdTrunkFreq[2, intnumFreq].Value = false;
								}
								cnt = (int)Math.Round(Conversion.Val(Module1.strTrunkFreq[x, 5]));
								if (cnt >= -3 & cnt <= 3)
								{
									grdTrunkFreq[3, intnumFreq].Value = cnt.ToString(); // vol
								}
								else
								{
									grdTrunkFreq[3, intnumFreq].Value = "0";
									Module1.strTrunkFreq[x, 5] = "0";
								}
								grdTrunkFreq[4, intnumFreq].Value = Module1.strTrunkFreq[x, 4]; // Number tag
								intnumFreq = intnumFreq + 1;
							}
						}
					}

					break;
				case "GROUPTRUNK":
					// loads TGID information for the current group
					// start with group setting
					if (Module1.intCurrentGroup == 0)
					{
						// should never be the case
						frmGroupTrunk.Visible = false;
					}
					else
					{
						frmGroupTrunk.Visible = true;
						txtTGIDGroupName.Text = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];
						cmbTGIDGroupQuickkey.Text = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 2];
						chkTGIDGroupLockout.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 3]));
						// GPS PARAMETERS
						chkTGIDGpsEnabled.CheckState = (CheckState)Module1.MakeBinary(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9]);
						lblTGIDLat.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6]);
						lblTGIDLong.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7]);
						lblTGIDRange.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8]) + " Miles / " + Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8]) * 1.60934d + " KMs";

						LoadTrunkChanGrid();
					}

					break;
				case "FLEETMAP":
					// loads fleet map information
					for (x = 0; x <= 7; x++)
					{
						int argintgroup = 0;
						int argintgroup1 = 0;
						cmbSizeCode[(short)x].Text = Conversion.Val(GetSizeCode(ref Module1.intCurrentSys, ref argintgroup1, ref x)).ToString();
					}
					if (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 16]) == 16d)
					{
						cmbFleetMap.Text = "Custom";
					}
					else
					{
						cmbFleetMap.Text = Conversion.Val((Conversions.ToDouble(Module1.varSite[Module1.intCurrentSys, 0, 0, 16]) + 1d).ToString()).ToString();
					}

					break;
				case "APCOBP":
					LoadAPCOBP();
					break;
			}
			blnBusy = false;
			return LoadDataRet;
		}
		public void LoadAPCOBP()
		{
			// APCO BAND PLAN
			string[] strFreq;
			string[] strSpacing;
			int cnt;
			grdAPCO.ClearSelection();
			grdAPCO.RowCount = 16;
			strFreq = Strings.Split(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 30], ",");
			strSpacing = Strings.Split(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 31], ",");
			if (Information.UBound(strFreq) != 15)
			{
				strFreq = Strings.Split("0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0", ",");
				strSpacing = Strings.Split("0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0", ",");
			}

			for (cnt = 0; cnt <= 15; cnt++)
			{
				grdAPCO[0, cnt].Value = Conversion.Hex(cnt); // pos numb
				var tmp = strFreq;
				double argdblFreq = Conversions.ToDouble(tmp[cnt]);
				grdAPCO[1, cnt].Value = Module1.FormatFreq(ref argdblFreq);
				tmp[cnt] = argdblFreq.ToString();
				grdAPCO[2, cnt].Value = Conversion.Val(strSpacing[cnt]).ToString("##0.000");
			}
		}
		public string GetSizeCode(ref int intsite, ref int intgroup, ref int intPos)
		{
			string GetSizeCodeRet = default;
			// returns the size code from memory for a custom fleet map
			string strFleet;
			string strSizeCode;




			strFleet = Module1.varSite[intsite, intgroup, 0, 17];
			if (Strings.Len(strFleet) == 24)
			{


				strSizeCode = Strings.Mid(strFleet, 3 * intPos + 2, 2);

				GetSizeCodeRet = strSizeCode;
			}
			else
			{

				GetSizeCodeRet = 0.ToString();
			}

			return GetSizeCodeRet;
		}

		public void LoadTrunkChanGrid()
		{
			// loads all of the relevant frequencies for a TGID system
			// into a grid.
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 303494


							Input:
							On Error Resume Next

							 */
			int intRow, x, intChannel;
			int intCol;
			intRow = 0;
			{
				var withBlock = grdTGID;
				withBlock.Rows.Clear();
				withBlock.RowCount = GetNumChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
				if (Interaction.GetSetting("FreeSCAN", "Settings", "AltColour", "0") == "1")
				{
					// figure it out
					withBlock.AlternatingRowsDefaultCellStyle.BackColor = Color.LightGray;
				}
				else
				{
					withBlock.AlternatingRowsDefaultCellStyle.BackColor = Color.White;
				}
			}
			// now load data into remaining cell
			blnBusy = true;
			if (GetNumChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup) == 0)
			{
			}
			// no freqs loaded
			else
			{
				// cycle through and find and display all the channels
				var loopTo = Module1.MaxChan;
				for (intChannel = 1; intChannel <= loopTo; intChannel++)
				{
					if ((Module1.ChanInfo[intChannel, 10] ?? "") == (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10] ?? "")) // is this a valid channel?
					{
						LoadTrunkChanGridRow(intRow, intChannel);
						intRow += 1;
					}
				}
			}
			blnBusy = false;

			{
				var withBlock1 = grdTGID;
				if (withBlock1.RowCount > 1 & Module1.intCurrentChannel < withBlock1.RowCount & Module1.intCurrentChannel > 0)
				{
					grdTGID.CurrentCell = grdTGID[0, Module1.intCurrentChannel - 1];
				}
				else if (withBlock1.RowCount != 0)
				{
					grdTGID.CurrentCell = grdTGID[0, 0];
				}
			}

		}
		public void LoadTrunkChanGridRow(int intRow, int intChannel)
		{

			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 305536


							Input:
							On Error Resume Next

							 */
			grdTGID[0, intRow].Value = Module1.ChanInfo[intChannel, 1]; // name
			grdTGID[1, intRow].Value = Module1.ChanInfo[intChannel, 2]; // TGID
			if (Module1.ChanInfo[intChannel, 3] == "1") // LO
			{
				grdTGID[2, intRow].Value = 1;
			}
			else
			{
				grdTGID[2, intRow].Value = 0;
			}
			if (Module1.ChanInfo[intChannel, 8] == "1") // PRI
			{
				grdTGID[3, intRow].Value = 1;
			}
			else
			{
				grdTGID[3, intRow].Value = 0;
			}
			// alert tone
			if (Information.IsNumeric(Module1.ChanInfo[intChannel, 4]) == true & Conversion.Val(Module1.ChanInfo[intChannel, 4]) >= 0d & Conversion.Val(Module1.ChanInfo[intChannel, 4]) <= 9d)
			{
				grdTGID[4, intRow].Value = Module1.ChanInfo[intChannel, 4];
			}
			else
			{
				grdTGID[4, intRow].Value = "0";
				Module1.ChanInfo[intChannel, 4] = "0";
			}
			// alert level
			if (Information.IsNumeric(Module1.ChanInfo[intChannel, 5]) == true & Conversion.Val(Module1.ChanInfo[intChannel, 5]) >= 0d & Conversion.Val(Module1.ChanInfo[intChannel, 5]) <= 15d)
			{
				grdTGID[5, intRow].Value = Module1.ChanInfo[intChannel, 5];
			}

			else
			{
				grdTGID[5, intRow].Value = "0";
				Module1.ChanInfo[intChannel, 5] = "0";
			}
			// alert colour
			if (!string.IsNullOrEmpty(Module1.ChanInfo[intChannel, 20]) & Information.IsNumeric(Module1.ChanInfo[intChannel, 20]) == false)
			{
				grdTGID[6, intRow].Value = Mod996.TCase(Module1.ChanInfo[intChannel, 20]);
			}
			else
			{
				grdTGID[6, intRow].Value = "Off";
				Module1.ChanInfo[intChannel, 20] = "OFF";
			}
			// alert light pattern0
			switch (Module1.ChanInfo[intChannel, 21] ?? "")
			{
				case "0": // on
					grdTGID[7, intRow].Value = "On";
					break;
				case "1": // slow
					grdTGID[7, intRow].Value = "Slow";
					break;
				case "2": // fast
					grdTGID[7, intRow].Value = "Fast";
					break;
				default:
					grdTGID[7, intRow].Value = "On";
					Module1.ChanInfo[intChannel, 21] = "0";
					break;
			}

			// volume offset
			if (Conversion.Val(Module1.ChanInfo[intChannel, 22]) >= -3 & Conversion.Val(Module1.ChanInfo[intChannel, 22]) <= 3d)
			{
				grdTGID[8, intRow].Value = Conversion.Val(Module1.ChanInfo[intChannel, 22]).ToString();
			}
			else
			{
				grdTGID[8, intRow].Value = "0";
				Module1.ChanInfo[intChannel, 22] = "0";
			}
			// audio type
			switch (Conversion.Val(Module1.ChanInfo[intChannel, 6]))
			{
				case 0d:
					grdTGID[9, intRow].Value = "All";
					break;
				case 1d:
					grdTGID[9, intRow].Value = "Analog Only";
					break;
				default:
					grdTGID[9, intRow].Value = "Digital Only";
					break;
			}

			// numer tag
			if (!string.IsNullOrEmpty(Module1.ChanInfo[intChannel, 19]))
			{
				grdTGID[10, intRow].Value = Module1.ChanInfo[intChannel, 19];
			}
			else
			{
				grdTGID[10, intRow].Value = "None";
				Module1.ChanInfo[intChannel, 19] = "NONE";
			}

			if (Module1.ChanInfo[intChannel, 7] == "1")
			{
				grdTGID[11, intRow].Value = true; // tapeout
			}
			else
			{
				grdTGID[11, intRow].Value = false;
			}
			grdTGID[12, intRow].Value = Module1.ChanInfo[intChannel, 14]; // comment
		}

		public void UpdateViewMode()
		{
			// this subroutine turns frames on/off, depending on what kind of branch is clicking on
			string strKey;
			try
			{
				if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(null, treeSystems.SelectedNode.Tag, false)))
					return;
			}
			catch (Exception ex)
			{
				return;
			}
			try
			{
				// first get the key from the tree
				strKey = Conversions.ToString(treeSystems.SelectedNode.Tag);
				// update currently selected system in memory


				// turning view modes on/off
				if (treeSystems.Nodes.Count == 0 | Strings.Len(strKey) == 0)
				{
					// click everything off
					string argMode = "OFF";
					ViewMode(ref argMode);
					Module1.intCurrentSys = 0;
					Module1.intCurrentGroup = 0;
					Module1.intCurrentChannel = 0;
				}
				else if (Strings.Len(strKey) == 5)  // a system has been selected, determine if its trunked or conventional
				{
					// set current site paramaters to this one
					Module1.intCurrentSys = (int)Math.Round(Conversion.Val(Strings.Right(strKey, 4)));
					Module1.intCurrentGroup = 0;
					Module1.intCurrentChannel = 0;
					if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "1")
					{
						string argMode2 = "SystemEdit";
						ViewMode(ref argMode2);
					}
					else // assume its trunked
					{
						string argMode3 = "TrunkSyssetup";
						ViewMode(ref argMode3);
					}
				}
				else if (Strings.Len(strKey) == 10)  // A group has been selected
				{
					// is this a trunk site or an actual group?
					// set current site/groups to this one
					Module1.intCurrentSys = (int)Math.Round(Conversion.Val(Strings.Right(Strings.Left(strKey, 5), 4)));
					Module1.intCurrentGroup = (int)Math.Round(Conversion.Val(Strings.Right(strKey, 4)));
					Module1.intCurrentChannel = 0;
					// find out if it belongs to a conv or trunked site and turn on appropiate view

					if (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5] == "1")
					{
						string argMode4 = "ConvSysGroup";
						ViewMode(ref argMode4);
						FormReSize();
					}
					else if (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5] == "2")
					{
						string argMode5 = "GroupTrunk";
						ViewMode(ref argMode5);
						FormReSize();
					}
					else if (Module1.varSite[Module1.intCurrentSys, (int)Math.Round(Conversion.Val(Strings.Right(strKey, 4))), 0, 5] == "3")
					{
						string argMode6 = "TrunkSiteSetup";
						ViewMode(ref argMode6);
					}
				}
				else // something weird and unexpected, turn all views off
				{
					string argMode1 = "OFF";
					ViewMode(ref argMode1);
					if (Module1.blnDebug)
					{
						Console.WriteLine("frmSystemEdtitor-UpdateViewMode-Unknown view mode key " + strKey);
					}
				}
			}
			catch (Exception ex)
			{
				if (Module1.blnDebug)
				{
					Interaction.MsgBox("Exception in UpdateViewMode:" + ex.Message);
				}
			}


		}

		public string GetSysType(ref string SysNum)
		{
			string GetSysTypeRet = default;
			// receives Sxxxx in and spits out system type back

			if (Conversion.Val(Module1.varSite[Conversions.ToInteger(Strings.Right(SysNum, 4)), 0, 0, 3]) == 1d)
			{

				GetSysTypeRet = "CNV";
			}
			else
			{

				GetSysTypeRet = "Trunk";
			}

			return GetSysTypeRet;
		}




		public void CreateNewSite()
		{
			// creates a new trunk site within a system
			// make sure its a trunk system to begin with
			int intTotSites = default, intParam, cnt, intGroup = default;
			var blnBad = default(bool);
			int Response;
			if (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 3]) == 1d | Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 3]) == 0d)
			{
				Interaction.MsgBox("You need to select a trunk system to add an additional site.");
				return;
			}
			// find a spot in memory for the new group
			for (cnt = 1; cnt <= Module1.MaxGroups; cnt++)
			{
				if (string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, cnt, 0, 10]))
				{
					intGroup = cnt;
					cnt = Module1.MaxGroups;
				}
				if (Conversion.Val(Module1.varSite[Module1.intCurrentSys, cnt, 0, 5]) == 3d)
					intTotSites = intTotSites + 1;
			}

			if (intGroup == 0 | intTotSites == 256)
			{
				Interaction.MsgBox("You have reached the maximum number of sites that can be created in this system.");
				return;
			}
			if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "6" & !blnSkipGroup) // ltr system, maximum 1 group 
			{
				if (intGroup == 1)
				{
				}
				// this is the first addition to this system, which is OK
				else if (intGroup == 2)  // the second addition, it can be either a group or site but not both
				{
					if (Conversions.ToDouble(Module1.varSite[Module1.intCurrentSys, 1, 0, 5]) != 2d & !blnSkipGroup)
					{
						string argintMessage = "LTR systems can have a maximum of one site per system on non-XT scanners.";
						DispStat(ref argintMessage);
						// blnBad = True
					}
				}
			}

			// edacs scat also one site per system and no groups
			if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "5" & blnSkipGroup == false) // edacs scat
			{

				if (intGroup != 1)
				{
					Interaction.MsgBox("EDACS SCAT systems can only support one site per system and cannot support groups.");
					blnBad = true;
				}
			}

			if (blnBad == true)
			{

				intGroup = 0;
				DrawSystemTree();
				return;
			}
			// maximum 256 sites per system

			if (intTotSites == 256)
			{

				Response = (int)Interaction.MsgBox("This scanner supports a maximum of 256 sites per system.", (MsgBoxStyle)((int)MsgBoxStyle.Critical + (int)MsgBoxStyle.OkOnly), "Error");
			}
			// now begin applying settings
			Module1.varSite[Module1.intCurrentSys, 0, 0, 10] = (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 10]) + 1d).ToString();
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 1] = "Site " + (intTotSites + 1);
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 2] = "."; // quickkey
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 3] = 0.ToString(); // LO
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 4] = 0.ToString(); // Hold Time
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 5] = "3"; // group type
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 6] = "AUTO"; // modulation
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 7] = 0.ToString(); // att
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 8] = 1.ToString(); // C-ch only
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 13] = GPS.DefaultLat; // Default latitude
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 14] = GPS.DefaultLong; // Default longtitude
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 32] = "0"; // state, set to off
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 62] = "@0@0@5000@0@0@0@5000@0@0@0@5000@0@0@0@5000@0@0@0@5000@0@0@0@5000@0"; // state, set to off
																																			// site type - this will have to get worked out
																																			// site type
			switch (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 3]))
			{
				case 2d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 7.ToString();
					break;
				case 3d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 1.ToString();
					break;
				case 4d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 9.ToString();
					break;
				case 5d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 11.ToString();
					break;
				case 6d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 12.ToString();
					break;
				case 7d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 14.ToString();
					break;
				case 8d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 15.ToString();
					break;
			}

			// varSite(intCurrentSys, intGroup, 0, 9) = 1 'fleet map, for mot type I systems only
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 10] = Module1.CreateGroupID();
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 26] = Module1.APCOMode;
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 27] = Module1.APCOThreshold;
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 12] = ".";
			for (intParam = 17; intParam <= 25; intParam++)
				Module1.varSite[Module1.intCurrentSys, intGroup, 0, intParam] = 0.ToString(); // mot frequencies

			Module1.intCurrentGroup = intGroup;
			if (blnSkipGroup == false)
			{
				DrawSystemTree();
				UpdateViewMode();
			}
			// create a default group
			// MakeNewGroup

		}
		public void CreateGenericSite()
		{
			// find a spot in memory for the new group
			// This is used for internal functions such as RR import which
			// may need to create sites
			int intTotSites = default, intGroup = default, cnt, intParam;
			for (cnt = 1; cnt <= Module1.MaxGroups; cnt++)
			{
				if (string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, cnt, 0, 10]))
				{
					intGroup = cnt;
					cnt = Module1.MaxGroups;
				}
				if (Conversion.Val(Module1.varSite[Module1.intCurrentSys, intGroup, 0, 5]) == 3d)
					intTotSites += 1;
			}
			Module1.varSite[Module1.intCurrentSys, 0, 0, 10] = (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 10]) + 1d).ToString();
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 1] = "Site " + (intTotSites + 1);
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 2] = "."; // quickkey
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 3] = 0.ToString(); // LO
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 4] = 0.ToString(); // Hold Time
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 5] = 3.ToString(); // group type
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 6] = "AUTO"; // modmode
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 7] = 0.ToString(); // att
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 8] = 0.ToString(); // C-ch only
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 13] = GPS.DefaultLat; // Default latitude
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 14] = GPS.DefaultLong; // Default longtitude
																					   // site type - this will have to get worked out
																					   // site type
			switch (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 3]))
			{
				case 2d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 7.ToString();
					break;
				case 3d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 1.ToString();
					break;
				case 4d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 9.ToString();
					break;
				case 5d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 11.ToString();
					break;
				case 6d:
					Module1.varSite[Module1.intCurrentSys, intGroup, 0, 9] = 12.ToString();
					break;
			}


			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 10] = Module1.CreateGroupID();

			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 12] = ".";
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 26] = Module1.APCOMode;
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 27] = Module1.APCOThreshold;
			Module1.varSite[Module1.intCurrentSys, intGroup, 0, 32] = "0"; // state, set to off
			for (intParam = 17; intParam <= 25; intParam++)
				Module1.varSite[Module1.intCurrentSys, intGroup, 0, intParam] = 0.ToString(); // mot frequencies
			Module1.intCurrentGroup = intGroup;
		}
		public void mnuCutChannel_Click(object eventSender, EventArgs eventArgs)
		{
			// CUTS CHANNELS
			var intNukeIndex = new int[2001];
			int intNumRows;
			bool blnSaver;
			blnSuccess = false;
			blnSaver = WarnDelete;
			WarnDelete = false;
			mnuCopyChannel_Click(mnuCopyChannel, new EventArgs()); // copy them to buffer
			var strTrn = new string[6002, 3];
			if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup == 0) // cut a system
			{
				mnuDeleteSystem_Click(mnuDeleteSystem, new EventArgs());
			}
			else if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup != 0 & treeSystems.Focused)  // cut a group/site/whatever
			{
				mnuDeleteSystem_Click(mnuDeleteSystem, new EventArgs());
			}
			else if (!treeSystems.Focused)
			{
				if (blnSuccess == true) // did it work?
				{
					// wipe out channels selected
					if (frmGroupConv.Visible)
					{
						// copy conv channel
						BuildGridArray();
						if (intGridSel is Array == false)
						{
							WarnDelete = blnSaver;
							return;
						}
						intNumRows = Information.UBound(intGridSel) + 1;
						cmdDeleteConvChan_Click(mnuDeleteSystem, new EventArgs());

						string argintMessage = intNumRows + " channel(s) cut to buffer.";
						DispStat(ref argintMessage);
						Module1.intCurrentChannel = 1;
						LoadConvChanGrid();
					}

					else if (frmGroupTrunk.Visible == true)
					{
						// copy trunked channels
						// copy conv channel
						BuildGridArray();
						if (intGridSel is Array == false)
						{
							WarnDelete = blnSaver;
							return;
						}
						intNumRows = Information.UBound(intGridSel) + 1;
						cmdDelTGID_Click(mnuDeleteSystem, new EventArgs());
						string argintMessage1 = intNumRows + " channel(s) cut to buffer.";
						DispStat(ref argintMessage1);
						Module1.intCurrentChannel = 1;
						LoadTrunkChanGrid();
					}
					else if (grdTrunkFreq.Visible == true)
					{
						// delete all selected rows
						cmdDeleteTrunkFreq_Click(null, null);
						string argintMessage2 = Information.UBound(intGridSel) + 1 + " channel(s) cut to buffer.";
						DispStat(ref argintMessage2);
					} // type of action requested
				} // boolean success

			}
			WarnDelete = blnSaver;
		}

		public void mnuDeleteGroup_Click()
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 328405


							Input:
							On Error Resume Next

							 */
			int y;
			string strGID;
			int Response;
			string strName;
			int intParam;
			if (Module1.intCurrentGroup == 0 | Module1.intCurrentSys == 0)
			{
				Interaction.MsgBox("Please select the group you wish to delete.");
				return;
			}


			Response = (int)Interaction.MsgBox("Are you sure you want to delete the group/site " + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1], MsgBoxStyle.YesNo, "Confirm Delete");
			// yes is 6 no is 7

			if (Response == 7) // dont delete
			{
				return;
			}
			else // delete
			{
				strName = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];
				// save the group id
				strGID = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10];
				// delete all related channels
				if (Conversions.ToDouble(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5]) < 3d)
				{
					var loopTo = Module1.MaxChan;
					for (y = 1; y <= loopTo; y++)
					{
						if ((Module1.ChanInfo[y, 10] ?? "") == (strGID ?? ""))
						{
							for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
								Module1.ChanInfo[y, intParam] = "";
						}
					}
				}
				// delete any trunking frequencies, if applicable
				if (Conversions.ToDouble(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5]) == 3d)
				{
					for (y = 1; y <= Module1.MaxTrunkFreq; y++)
					{
						if ((Module1.strTrunkFreq[y, 2] ?? "") == (strGID ?? ""))
						{
							Module1.strTrunkFreq[y, 0] = "";
							Module1.strTrunkFreq[y, 1] = "";
							Module1.strTrunkFreq[y, 2] = "";
						}
					}
				}
				// decimate the group
				for (y = 0; y <= Module1.MaxSetting; y++)
					Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, y] = "";

				string argintMessage = strName + " has been decimated.";
				DispStat(ref argintMessage);

			}
			Module1.intCurrentGroup = 0;
			DrawSystemTree();
			UpdateViewMode();
			Module1.MarkChange();
		}

		public void mnuDeleteSystem_Click(object eventSender, EventArgs eventArgs)
		{
			int y, intSetting, intGroup, x, intParam, Response;
			string strGID;
			string strName;
			// wipe out  system from memory
			if (Module1.intCurrentSys == 0)
			{
				Interaction.MsgBox("Please click on the object you wish to delete.");
				return;
			}
			if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup == 0)
			{
				if (WarnDelete)
				{
					Response = (int)Interaction.MsgBox("Are you sure you want to delete the system " + Module1.varSite[Module1.intCurrentSys, 0, 0, 1], MsgBoxStyle.YesNo, "Confirm Delete");
				}
				else
				{
					Response = 6;
				}
				// yes is 6 no is 7

				if (Response == 7) // dont delete
				{
					return;
				}
				else // delete
				{
					// wipe all system information
					for (x = 0; x <= Module1.MaxSetting; x++)

						Module1.varSite[Module1.intCurrentSys, 0, 0, x] = "";
					// wipe all group information
					for (intGroup = 0; intGroup <= Module1.MaxGroups; intGroup++)
					{

						if (!string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, intGroup, 0, 10]))
						{
							// its a real group, wipe out any associated channels
							strGID = Module1.varSite[Module1.intCurrentSys, intGroup, 0, 10];
							var loopTo = Module1.MaxChan;
							for (y = 1; y <= loopTo; y++)
							{
								if ((Module1.ChanInfo[y, 10] ?? "") == (strGID ?? ""))
								{
									for (intParam = 0; intParam <= 30; intParam++)
										Module1.ChanInfo[y, intParam] = "";
								}
							}

							if (Module1.varSite[Module1.intCurrentSys, intGroup, 0, 5] == "3") // a trunked site
							{
								// wipe out any associated trunking frequencies
								for (y = 1; y <= Module1.MaxTrunkFreq; y++)
								{
									if ((Module1.strTrunkFreq[y, 2] ?? "") == (strGID ?? ""))
									{
										Module1.strTrunkFreq[y, 0] = "";
										Module1.strTrunkFreq[y, 1] = "";
										Module1.strTrunkFreq[y, 2] = "";
									}
								}
							} // trunked site
						} // is this site/group valid?
						for (intSetting = 0; intSetting <= Module1.MaxSetting; intSetting++)


							Module1.varSite[Module1.intCurrentSys, intGroup, 0, intSetting] = "";
					}
					// need to move to a different site after this one has been desicated
					Module1.intCurrentSys = 0;
					UpdateViewMode();
				}
			}
			else if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup != 0)  // Delete a group
			{
				if (WarnDelete)
				{
					Response = (int)Interaction.MsgBox("Are you sure you want to delete the group/site " + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1], MsgBoxStyle.YesNo, "Confirm Delete");
				}
				else
				{
					Response = 6;
				}
				// yes is 6 no is 7

				if (Response == 7) // dont delete
				{
					return;
				}
				else // delete
				{
					strName = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];
					// save the group id
					strGID = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10];
					// delete all related channels
					if (Conversions.ToDouble(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5]) < 3d)
					{
						var loopTo1 = Module1.MaxChan;
						for (y = 1; y <= loopTo1; y++)
						{
							if ((Module1.ChanInfo[y, 10] ?? "") == (strGID ?? ""))
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
									Module1.ChanInfo[y, intParam] = "";
							}
						}
					}
					// delete any trunking frequencies, if applicable
					if (Conversions.ToDouble(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5]) == 3d)
					{
						for (y = 1; y <= Module1.MaxTrunkFreq; y++)
						{
							if ((Module1.strTrunkFreq[y, 2] ?? "") == (strGID ?? ""))
							{
								Module1.strTrunkFreq[y, 0] = "";
								Module1.strTrunkFreq[y, 1] = "";
								Module1.strTrunkFreq[y, 2] = "";
							}
						}
					}
					// decimate the group
					for (y = 0; y <= Module1.MaxSetting; y++)
						Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, y] = "";
					Module1.intCurrentGroup = 0;
					string argintMessage = strName + " has been decimated.";
					DispStat(ref argintMessage);
					Module1.UpdateTreeSelection();
					UpdateViewMode();
				}
			}


			if (!blnSkipRedraw)
				DrawSystemTree();
			// blnNoWarn = False
			Module1.MarkChange();
		}

		public void mnuEditFreqFill_Click(object eventSender, EventArgs eventArgs)
		{
			Enabled = false;
			My.MyProject.Forms.frmFill.Visible = true;
			My.MyProject.Forms.frmFill.Activate();
		}

		public void mnuEditJustChan_Click(object eventSender, EventArgs eventArgs)
		{
			Enabled = false;
			My.MyProject.Forms.frmJust.Visible = true;
			My.MyProject.Forms.frmJust.Activate();
		}

		public void mnuEditSysQK_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmSysQK.initForm();
			My.MyProject.Forms.frmSysQK.Visible = true;
			My.MyProject.Forms.frmSysQK.Activate();
		}

		public void mnuExitSaveChanges_Click(object eventSender, EventArgs eventArgs)
		{
			int Response;
			intCancel = 0;
			if (!Module1.blnChgSaved)
			{
				// warn user changes are going to be lost
				Response = (int)Interaction.MsgBox("Do you wish to save changes to " + Module1.strCurrFile, MsgBoxStyle.YesNoCancel, "Save changes?");
				switch (Response)
				{
					case 6: // save changes
						mnuFileSave_Click(mnuFileSave, new EventArgs());
						Environment.Exit(0);
						break;
					case 7: // dont save
						Environment.Exit(0);
						break;
					case 2: // cancel action
						intCancel = 1;
						return;
				}
			}
			else
			{
				Environment.Exit(0);
			}
		}

		public void mnuExportAllSys_Click(object eventSender, EventArgs eventArgs)
		{
			// exports the currently selected system as a CSV file
			if (Module1.blnDebug == false)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 340043


							Input:
							On Error Resume Next

							 */
			int intSys, intCnt, intFileNum, intSysCnt = default;
			string strBuff;

			// open the file

			string argstrFName = Module1.strCurrFile + ".csv";
			intFileNum = csvFileChooser(ref argstrFName);
			if (intFileNum == -1)
			{
				return;
			}
			FileSystem.PrintLine(intFileNum, "Name,Freq/ID,Lockout,Tone/NAC,Modulation,Comment,Group,System");
			for (intSys = 1; intSys <= Module1.MaxSystems; intSys++)
			{
				if (!string.IsNullOrEmpty(Module1.varSite[intSys, 0, 0, 3]))
				{

					strBuff = GenCSV(ref intSys);
					FileSystem.PrintLine(intFileNum, strBuff);
					intSysCnt = intSysCnt + 1;
				}
				int argEndProc = Module1.MaxSystems;
				int argVisible = 1;
				Module1.FormWait(ref intSys, ref argEndProc, ref argVisible);
			}
			FileSystem.FileClose(intFileNum);
			int argStartProc = 0;
			int argEndProc1 = 0;
			int argVisible1 = 0;
			Module1.FormWait(ref argStartProc, ref argEndProc1, ref argVisible1);
			string argintMessage = intSysCnt + " systems have been exported.";
			DispStat(ref argintMessage);
		}
		public string GenCSV(ref int intSys)
		{
			string GenCSVRet = default;
			// takes the system # given and generates a CSV export of it
			string strLine;
			string strCR, C;
			int intChan, intGrp;
			string Tone;
			strCR = "\r";
			C = ",";
			GenCSVRet = null;
			if (intSys == 0)
			{
				return GenCSVRet;
			}
			strLine = null;
			if (Module1.varSite[intSys, 0, 0, 3] == "1") // conventional system
			{
				// print headings
				strLine += "Quick Key:" + C + Module1.varSite[intSys, 0, 0, 4] + strCR;
				strLine += "Startup Key:" + C + Module1.varSite[intSys, 0, 0, 7] + strCR;
				strLine += "Latitude:" + C + Module1.varSite[intSys, 0, 0, 19] + strCR;
				strLine += "Longtitude:" + C + Module1.varSite[intSys, 0, 0, 20] + strCR;
				strLine += "RR D/L Time:" + C + Module1.varSite[intSys, 0, 0, 55] + strCR;
				strLine += "Range (Miles):" + C + Module1.varSite[intSys, 0, 0, 21] + strCR + strCR;
				// now search the system for every channel present
				for (intGrp = 1; intGrp <= Module1.MaxGroups; intGrp++)
				{
					if (!string.IsNullOrEmpty(Module1.varSite[intSys, intGrp, 0, 10])) // valid group, export channels
					{
						strLine += "Quick Key:" + C + Module1.varSite[intSys, intGrp, 0, 2] + strCR;
						strLine += "Latitude:" + C + Module1.varSite[intSys, intGrp, 0, 6] + strCR;
						strLine += "Longtitude:" + C + Module1.varSite[intSys, intGrp, 0, 7] + strCR;
						strLine += "Range (Miles):" + C + Module1.varSite[intSys, intGrp, 0, 8] + strCR + strCR;
						var loopTo = Module1.MaxChan;
						for (intChan = 1; intChan <= loopTo; intChan++)
						{
							if ((Module1.ChanInfo[intChan, 10] ?? "") == (Module1.varSite[intSys, intGrp, 0, 10] ?? "")) // export this channel
							{
								if (Module1.ChanInfo[intChan, 12] == "2" & !string.IsNullOrEmpty(Module1.ChanInfo[intChan, 15]))
								{
									Tone = Module1.ChanInfo[intChan, 15];
								}
								else
								{
									Tone = Module1.CTCSS[(int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 9]))];
								}
								string localFormatFreq() { double argdblFreq = Conversions.ToDouble(Module1.ChanInfo[intChan, 2]); var ret = Module1.FormatFreq(ref argdblFreq); return ret; }

								strLine += Module1.ChanInfo[intChan, 1] + C + localFormatFreq() + C + Module1.MakeOnOff(ref Module1.ChanInfo[intChan, 5]) + C;
								strLine += Tone + C + Module1.ModMode[(int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 4]))] + C + Module1.ChanInfo[intChan, 14] + C;
								// NAc status, nuymber tag, alert lights, alert pattern
								strLine += Module1.ChanInfo[intChan, 15] + C + Module1.ChanInfo[intChan, 16] + C + Module1.ChanInfo[intChan, 17] + C + Module1.ChanInfo[intChan, 1] + C;
								strLine += Module1.varSite[intSys, intGrp, 0, 1] + C + Module1.varSite[intSys, 0, 0, 1] + strCR;

							}
						}
					}
				}
			}

			else if (Conversion.Val(Module1.varSite[intSys, 0, 0, 3]) != 0d)  // export trunked sys
			{
				// strbuff = strbuff & "Name,TGID,Lockout,,,Comment,Group" & strCR
				// now search the system for every channel present
				for (intGrp = 1; intGrp <= Module1.MaxGroups; intGrp++)
				{


					if (Module1.varSite[intSys, intGrp, 0, 5] == "2") // valid tgid group, export channels
					{
						strLine += "Quick Key:" + C + Module1.varSite[intSys, intGrp, 0, 2] + strCR;
						strLine += "Latitude:" + C + Module1.varSite[intSys, intGrp, 0, 6] + strCR;
						strLine += "Longtitude:" + C + Module1.varSite[intSys, intGrp, 0, 7] + strCR;
						strLine += "Range (Miles):" + C + Module1.varSite[intSys, intGrp, 0, 8] + strCR + strCR;
						var loopTo1 = Module1.MaxChan;
						for (intChan = 1; intChan <= loopTo1; intChan++)
						{
							if ((Module1.ChanInfo[intChan, 10] ?? "") == (Module1.varSite[intSys, intGrp, 0, 10] ?? "")) // export this channel
							{
								strLine += Module1.ChanInfo[intChan, 1] + C + Module1.ChanInfo[intChan, 2] + C + Module1.MakeOnOff(ref Module1.ChanInfo[intChan, 3]) + Module1.ChanInfo[intChan, 19] + Module1.ChanInfo[intChan, 20] + Module1.ChanInfo[intChan, 21] + C + Module1.ChanInfo[intChan, 22] + C + C;
								strLine += Module1.ChanInfo[intChan, 14] + C;
								strLine += Module1.varSite[intSys, intGrp, 0, 1] + C + Module1.varSite[intSys, 0, 0, 1] + strCR;

							}
						}
					}
					else if (Module1.varSite[intSys, intGrp, 0, 5] == "3") // site information
					{
						strLine += "Quick Key:" + C + Module1.varSite[intSys, intGrp, 0, 2] + strCR;
						strLine += "Latitude:" + C + Module1.varSite[intSys, intGrp, 0, 13] + strCR;
						strLine += "Longtitude:" + C + Module1.varSite[intSys, intGrp, 0, 14] + strCR;
						strLine += "Range (Miles):" + C + Module1.varSite[intSys, intGrp, 0, 15] + strCR + strCR;
						for (intChan = 1; intChan <= Module1.MaxTrunkFreq; intChan++)
						{
							if ((Module1.strTrunkFreq[intChan, 2] ?? "") == (Module1.varSite[intSys, intGrp, 0, 10] ?? "")) // export this channel
							{
								strLine += Module1.strTrunkFreq[intChan, 0] + C + Module1.strTrunkFreq[intChan, 1] + C + Module1.strTrunkFreq[intChan, 4] + strCR;
							}
						}
					}
				}
			}

			GenCSVRet = strLine;
			return GenCSVRet;
		}

		public int csvFileChooser(ref string strFName)
		{
			int csvFileChooserRet = default;
			// opens a dialog box for exporting a CSV file and returns the file number
			string strFilename;
			int Response, intFileNum;
			try
			{
				strFilename = null;
				csvFileChooserRet = -1;
				// UPGRADE_WARNING: CommonDlg variable was not upgraded Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="671167DC-EA81-475D-B690-7A40C7BF4A23"'
				{
					var withBlock = ExportFileDlg;
					withBlock.Filter = "CSV File (*.csv)|*.csv| All Files (*.*)|*.*";
					withBlock.DefaultExt = "CSV";
					withBlock.FilterIndex = 0;
					withBlock.Title = "Save As...";
					withBlock.FileName = strFName;
					blnUserCancel = true;
					withBlock.ShowDialog();
					strFilename = withBlock.FileName;
				}

				if (string.IsNullOrEmpty(strFilename) | strFilename == "*.CSV")
					return csvFileChooserRet;
				if (blnUserCancel == true)
				{
					csvFileChooserRet = -1;
					return csvFileChooserRet;
				}
				intFileNum = FileSystem.FreeFile();
				FileSystem.FileOpen(intFileNum, strFilename, OpenMode.Output);

				csvFileChooserRet = intFileNum;
				return csvFileChooserRet;
			}
			catch
			{

				if (Information.Err().Number == 70)
				{
					Interaction.MsgBox("This file is presentley in use or access is denied. Correct and try again.");
				}
				else if (Information.Err().Number != 32755)
				{
					Interaction.MsgBox("Unknown error. Code " + Information.Err().Number);
				}
			}

		}
		public void mnuExportSngSys_Click(object eventSender, EventArgs eventArgs)
		{
			// exports the currently selected system as a CSV file
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 350018


							Input:
							On Error Resume Next

							 */
			int intCnt, intFileNum;
			string strBuff;

			if (Module1.intCurrentSys == 0)
			{
				intCnt = (int)Interaction.MsgBox("Please select the system you would like to export.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Exclamation));
				return;
			}
			// open the file

			intFileNum = csvFileChooser(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 1]);
			if (intFileNum == -1)
			{
				return;
			}

			strBuff = GenCSV(ref Module1.intCurrentSys);
			FileSystem.PrintLine(intFileNum, "Name,Freq/ID,Lockout,Tone,Modulation,Comment,Group,System");
			FileSystem.PrintLine(intFileNum, strBuff);
			FileSystem.FileClose(intFileNum);
			string argintMessage = "System " + Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + " export complete";
			DispStat(ref argintMessage);
		}

		public void mnuFavAdd_Click(object eventSender, EventArgs eventArgs)
		{
			// Add the currently select system/site/group to favourites
			int intCnt, intFavNum = default;
			string strBuff;
			// check there is space in memory
			for (intCnt = 1; intCnt <= Module1.MaxFavs; intCnt++)
			{

				if (string.IsNullOrEmpty(Module1.strFavs[intCnt, 1])) // found an empty spot
				{
					intFavNum = intCnt;
					intCnt = Module1.MaxFavs;
				}
			}
			if (intFavNum == 0) // if nothing could be found
			{
				intCnt = (int)Interaction.MsgBox("Sorry, but you can only have up to " + Module1.MaxFavs + " favourites.", MsgBoxStyle.Critical, "Cannot add");
				return;
			}
			// Determine what we are saving
			if (Module1.intCurrentSys == 0) // Nothing selected to add
			{
				intCnt = (int)Interaction.MsgBox("Please select the system, site, or group you would like to add to favourites.", MsgBoxStyle.Critical, "Cannot add");
				return;
			}
			if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup == 0) // Add a system
			{

				Module1.strFavs[intFavNum, 1] = Module1.varSite[Module1.intCurrentSys, 0, 0, 23]; // add group id

				Module1.strFavs[intFavNum, 2] = ""; // No image ID by default
				strBuff = "[SYS]     ";
				strBuff = strBuff + Module1.varSite[Module1.intCurrentSys, 0, 0, 1];

				Module1.strFavs[intFavNum, 3] = strBuff; // Name

				Module1.strFavs[intFavNum, 4] = "0"; // Type = System
			}
			if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup != 0) // Add a site or group
			{

				Module1.strFavs[intFavNum, 1] = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10]; // add group id

				Module1.strFavs[intFavNum, 2] = ""; // No image ID by default

				if (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5] == "3") // a site
				{
					strBuff = "[SITE]    ";
				}
				else
				{
					strBuff = "[GRP]     ";
				}
				strBuff = strBuff + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];

				Module1.strFavs[intFavNum, 3] = strBuff; // Name

				Module1.strFavs[intFavNum, 4] = "1"; // Type = Group/Site    End If
			}
			DrawFavMenu();
		}
		public void DrawFavMenu()
		{
			// redraws favourites menu
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 354351


							Input:
							On Error Resume Next

							 */
			int intCnt, intNumMenu;
			intNumMenu = mnuFavArray.Count() - 1;
			// If there are any existing controls, destroy them
			if (intNumMenu != 0)
			{
				var loopTo = intNumMenu;
				for (intCnt = 1; intCnt <= loopTo; intCnt++)
					mnuFavArray.Unload((short)intCnt);
			}
			intNumMenu = 0;

			// Next, go through the entire memory array and add everything to the menu
			for (intCnt = 1; intCnt <= Module1.MaxFavs; intCnt++)
			{
				if (Strings.Len(Module1.strFavs[intCnt, 1]) > 2)
				{
					intNumMenu = intNumMenu + 1;
					mnuFavArray.Load((short)intNumMenu);
					{
						var withBlock = mnuFavArray[(short)intNumMenu];

						withBlock.Text = Module1.strFavs[intCnt, 3];
						withBlock.Visible = true;
					}

					Module1.strFavs[intCnt, 5] = intNumMenu.ToString();
				}
			}
		}

		public void mnuFavArray_Click(object eventSender, EventArgs eventArgs)
		{
			short index = mnuFavArray.GetIndex((ToolStripMenuItem)eventSender);
			// Recall the associated system/group of this site
			int intGroup = default, intSite = default, intCnt;
			int intFavID = default, intGroupCnt;
			// First, look up and check which favourite this is
			for (intCnt = 1; intCnt <= Module1.MaxFavs; intCnt++)
			{

				if (Conversions.ToDouble(Module1.strFavs[intCnt, 5]) == Conversion.Val(index.ToString()))
				{
					intFavID = intCnt;
					intCnt = Module1.MaxFavs;
				}
			}
			// find out if we are looking for a system or group

			if (Module1.strFavs[intFavID, 4] == "0") // search for a site of this ID
			{
				for (intCnt = 1; intCnt <= Module1.MaxSystems; intCnt++)
				{

					if ((Module1.varSite[intCnt, 0, 0, 23] ?? "") == (Module1.strFavs[intFavID, 1] ?? "")) // found a ID match between the shortcut and owner
					{
						intSite = intCnt;
						intCnt = Module1.MaxSystems;
					}
				}
				Module1.intCurrentSys = intSite;
				Module1.intCurrentGroup = 0;
				if (Module1.intCurrentSys == 0)
				{
					intCnt = (int)Interaction.MsgBox("This system no longer exists.", MsgBoxStyle.Exclamation, "Can't find");
				}
			}
			else // search for a group with this ID
			{
				for (intCnt = 1; intCnt <= Module1.MaxSystems; intCnt++)
				{
					for (intGroupCnt = 1; intGroupCnt <= Module1.MaxGroups; intGroupCnt++)
					{

						if ((Module1.varSite[intCnt, intGroupCnt, 0, 10] ?? "") == (Module1.strFavs[intFavID, 1] ?? ""))
						{
							intSite = intCnt;
							intGroup = intGroupCnt;
							intCnt = Module1.MaxSystems;
							intGroupCnt = Module1.MaxGroups;
						}
					}
				}
				Module1.intCurrentSys = intSite;
				Module1.intCurrentGroup = intGroup;
				if (Module1.intCurrentGroup == 0)
				{
					intCnt = (int)Interaction.MsgBox("This group or site no longer exists.", MsgBoxStyle.Exclamation, "Can't find");
				}
			}

			// Now set the display mode to the object
			Module1.intCurrentChannel = 0;
			Module1.UpdateTreeSelection();
			UpdateViewMode();

		}

		public void mnuFavOrg_Click(object eventSender, EventArgs eventArgs)
		{
			Enabled = false;
			return;
			if (My.MyProject.Forms.frmDupeN_N.Visible == true)
				My.MyProject.Forms.frmDupeN_N.Visible = false;
			My.MyProject.Forms.frmFav.initForm();
			My.MyProject.Forms.frmFav.Visible = true;
			My.MyProject.Forms.frmFav.Activate();
		}

		public void mnuFileNew_Click(object eventSender, EventArgs eventArgs)
		{
			int Response;
			// this needs some work
			if (Module1.blnChgSaved == true)
			{
				// Create a brand new configuration
				MakeBrandNewConfig();
			}

			else if (!Module1.blnChgSaved)
			{
				// warn user changes are going to be lost
				Response = (int)Interaction.MsgBox("Do you wish to save changes to " + Module1.strCurrFile, MsgBoxStyle.YesNoCancel, "Save changes?");
				switch (Response)
				{
					case 6: // save changes
						mnuFileSave_Click(mnuFileSave, new EventArgs());
						MakeBrandNewConfig();
						break;
					case 7: // dont save
						MakeBrandNewConfig();
						break;
					case 2: // cancel action
						return;
				}
			}
			else
			{
				MakeBrandNewConfig();
			}
		}

		public void mnuFileOpen_Click(object eventSender, EventArgs eventArgs)
		{
			int Response;
			blnLoadCmdLine = false;
			if (!Module1.blnChgSaved)
			{
				// warn user changes are going to be lost
				Response = (int)Interaction.MsgBox("Do you wish to save changes to " + Module1.strCurrFile, MsgBoxStyle.YesNoCancel, "Save changes?");
				switch (Response)
				{
					case 6: // save changes
						{
							mnuFileSave_Click(mnuFileSave, new EventArgs());
							string argstrPreFile = "";
							LoadSystem(ref argstrPreFile);
							break;
						}
					case 7: // dont save
						{
							string argstrPreFile1 = "";
							LoadSystem(ref argstrPreFile1);
							break;
						}
					case 2: // cancel action
						return;
				}
			}
			else
			{
				string argstrPreFile2 = "";
				LoadSystem(ref argstrPreFile2);
			}
			DrawSystemTree();
		}

		public void mnuFilePrint_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			if (My.MyProject.Forms.frmDupeN_N.Visible == true)
				My.MyProject.Forms.frmDupeN_N.Visible = false;
			My.MyProject.Forms.frmPrintSetup.updatelist();
			My.MyProject.Forms.frmPrintSetup.cmdCheckAll_Click(null, null);

			My.MyProject.Forms.frmPrintSetup.Visible = true;
		}

		public void mnuFileSaveas_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 361744


							Input:
							On Error Resume Next

							 */
			int ChanNum, intTotalTrunkFreq, intNumSites, intCurrSite, intNumChan;
			bool blnFileOpen;
			string strFilename;
			int x, Response, y;
			int intParam, GroupNum, intNumGroups, z, cnt;

			strFilename = null;

			// saves everything from memory to disk
			// first confirm there is something loaded

			// bring up save as dialog box
			// UPGRADE_WARNING: CommonDlg variable was not upgraded Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="671167DC-EA81-475D-B690-7A40C7BF4A23"'
			{
				var withBlock = ProfileFileSaveDlg;
				// UPGRADE_WARNING: Filter has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
				withBlock.DefaultExt = "996";
				withBlock.Filter = "FreeSCAN (*.996)|*.996| All Files (*.*)|*.*";
				withBlock.FilterIndex = 0;
				withBlock.FileName = Module1.strCurrFile;
				withBlock.Title = "Save As...";
				withBlock.ShowDialog();
			}

		}
		public void SaveMyFile(ref string strFilename)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 362989


							Input:
							On Error GoTo criticerror

							 */
			int ChanNum, intTotalTrunkFreq, intNumSites = default, intCurrSite, intNumChan;
			int x, Response, y;
			int intParam, GroupNum, intNumGroups, z, cnt;
			string sFileContents;
			if (Module1.blnDebug)
			{
				Console.WriteLine("SaveMyFile: File ended at ");
				Console.WriteLine(DateTime.Now.Second);
			}

			SetFormCaption();
			string argstrFile = strFilename;
			ArrangeFileList(ref argstrFile);

			// version info
			int argStartProc = 0;
			int argEndProc = 100;
			int argVisible = 1;
			Module1.FormWait(ref argStartProc, ref argEndProc, ref argVisible);
			// WriteLine(1, strCurrVer)
			// sFileContents = strCurrVer )
			AppendData(Module1.strCurrVer, true);
			// radio settings
			for (x = 1; x <= Module1.MaxRadioSetting; x++)
				// WriteLine(1, NoNull(RadioSetting(x)))
				AppendData(NoNull(Module1.RadioSetting[x]));
			// Dump Custom search setting

			for (x = 1; x <= 10; x++)
			{
				for (y = 0; y <= 16; y++)
					// WriteLine(1, NoNull(CustSearch(x, y)))
					AppendData(NoNull(Module1.CustSearch[x, y]));
			}
			// write site information
			// find out how many sites there are
			for (x = 1; x <= Module1.MaxSystems; x++)
			{
				if (Conversion.Val(Module1.varSite[x, 0, 0, 3]) > 0d) // this is a valid site, count  it
				{
					intNumSites = intNumSites + 1;

				}
			}
			// WriteLine(1, intNumSites)
			AppendData(Conversion.Str(intNumSites), treatAsInt: true);
			for (intCurrSite = 1; intCurrSite <= Module1.MaxSystems; intCurrSite++)
			{
				// ******* TOP LEVEL,  SITE LEVEL LOOP
				int argEndProc1 = Module1.MaxSystems + 10;
				int argVisible1 = 1;
				Module1.FormWait(ref intCurrSite, ref argEndProc1, ref argVisible1);
				if (Conversion.Val(Module1.varSite[intCurrSite, 0, 0, 3]) > 0d) // this is a valid site, write it
				{
					intNumGroups = 0;
					intNumChan = 0;
					for (y = 1; y <= Module1.MaxSetting; y++)
						// WriteLine(1, NoNull(varSite(intCurrSite, 0, 0, y)))
						AppendData(Module1.varSite[intCurrSite, 0, 0, y]);

					for (GroupNum = 1; GroupNum <= Module1.MaxGroups; GroupNum++)
					{
						if (Conversion.Val(Module1.varSite[intCurrSite, GroupNum, 0, 5]) > 0d)
						{
							intNumGroups = intNumGroups + 1;
						}
					}
					// WriteLine(1, intNumGroups) 'write number of groups to follow
					AppendData(Conversion.Str(intNumGroups), treatAsInt: true);
					// ********** SECOND LEVEL, GROUP/SITE LEVEL
					for (GroupNum = 1; GroupNum <= Module1.MaxGroups; GroupNum++)
					{
						if (Conversion.Val(Module1.varSite[intCurrSite, GroupNum, 0, 5]) > 0d) // is this a valid group?
						{
							// write group setting, x40
							for (z = 1; z <= Module1.MaxSetting; z++)
								// WriteLine(1, NoNull(varSite(intCurrSite, GroupNum, 0, z)))
								AppendData(Module1.varSite[intCurrSite, GroupNum, 0, z]);
						}
					}
					// finish group level

				}
			}
			// finish site level
			// WriteLine(1, "TrunkSection")
			AppendData("TrunkSection");
			// write trunk frequencies
			// find out how many sites there are stored in there
			intNumSites = 0;
			intTotalTrunkFreq = 0;
			// **********************************************begin trunk loop
			for (ChanNum = 1; ChanNum <= Module1.MaxTrunkFreq; ChanNum++)
			{
				if (!string.IsNullOrEmpty(Module1.strTrunkFreq[ChanNum, 2]))
				{
					intTotalTrunkFreq = intTotalTrunkFreq + 1;
				}
			}
			// write how many trunk frequencies there are

			// WriteLine(1, intTotalTrunkFreq)
			AppendData(Conversion.Str(intTotalTrunkFreq), treatAsInt: true);

			string tLockout = null;
			for (ChanNum = 1; ChanNum <= Module1.MaxTrunkFreq; ChanNum++)
			{
				if (!string.IsNullOrEmpty(Module1.strTrunkFreq[ChanNum, 2]))
				{
					// WriteLine(1, NoNull(strTrunkFreq(ChanNum, 0))) 'frequency
					// WriteLine(1, strTrunkFreq(ChanNum, 1) & "!" & Val(strTrunkFreq(ChanNum, 3))) 'LCN & trunk lockout
					// WriteLine(1, NoNull(strTrunkFreq(ChanNum, 2))) 'group ID
					tLockout = Module1.strTrunkFreq[ChanNum, 3];
					if (tLockout.Length == 0)
					{
						tLockout = "0";
					}
					AppendData(Module1.strTrunkFreq[ChanNum, 0]);
					AppendData(Module1.strTrunkFreq[ChanNum, 1] + "!" + tLockout);
					AppendData(Module1.strTrunkFreq[ChanNum, 2]);
					for (intParam = 3; intParam <= 10; intParam++)
						// WriteLine(1, NoNull(strTrunkFreq(ChanNum, intParam)))
						AppendData(NoNull(Module1.strTrunkFreq[ChanNum, intParam]));
				}
			}
			int argEndProc2 = Module1.MaxSystems + 5;
			int argVisible2 = 1;
			Module1.FormWait(ref intCurrSite, ref argEndProc2, ref argVisible2);
			intNumChan = 0;
			// ********************************************Search frequency lockouts
			// find out how many there are
			for (ChanNum = 1; ChanNum <= Module1.MaxSearchLockout; ChanNum++)
			{

				if (Conversion.Val(Module1.strSearchLockout[ChanNum]) > 0d)
				{
					intNumChan = intNumChan + 1;
				}
			}
			// WriteLine(1, "SEARCHLOCKOUTS")
			// WriteLine(1, intNumChan)
			AppendData("SEARCHLOCKOUTS");
			AppendData(Conversion.Str(intNumChan), treatAsInt: true);
			var loopTo = intNumChan;
			for (ChanNum = 1; ChanNum <= loopTo; ChanNum++)
				// WriteLine(1, NoNull(strSearchLockout(ChanNum)))
				AppendData(NoNull(Module1.strSearchLockout[ChanNum]));
			intNumChan = 0;
			// ******************************************************CHANNEL DATA
			// WriteLine(1, "CHANDATA")
			AppendData("CHANDATA");
			var loopTo1 = Module1.MaxChan;
			for (ChanNum = 1; ChanNum <= loopTo1; ChanNum++)
			{
				// is this a valid channel?
				if (!string.IsNullOrEmpty(Module1.ChanInfo[ChanNum, 10]))
					intNumChan = intNumChan + 1;
			}
			// WriteLine(1, intNumChan)
			AppendData(Conversion.Str(intNumChan), treatAsInt: true);
			var loopTo2 = Module1.MaxChan;
			for (ChanNum = 1; ChanNum <= loopTo2; ChanNum++)
			{
				// is this a valid channel?
				if (!string.IsNullOrEmpty(Module1.ChanInfo[ChanNum, 10]))
				{
					for (intParam = 1; intParam <= 30; intParam++)
						// WriteLine(1, NoNull(ChanInfo(ChanNum, intParam)))
						AppendData(NoNull(Module1.ChanInfo[ChanNum, intParam]));
				}
			}
			int argEndProc3 = Module1.MaxSystems + 2;
			int argVisible3 = 1;
			Module1.FormWait(ref intCurrSite, ref argEndProc3, ref argVisible3);
			// ************************************************SERVICE SEARCH SETTINGS
			// WriteLine(1, "SERVSEARCH")
			AppendData("SERVSEARCH");
			for (ChanNum = 0; ChanNum <= 15; ChanNum++)
			{
				for (cnt = 1; cnt <= 8; cnt++)
					// WriteLine(1, NoNull(strSS(ChanNum, cnt)))
					AppendData(NoNull(Module1.strSS[ChanNum, cnt]));
			}
			// ******************************FAVOURITES
			// WriteLine(1, "FAV")
			AppendData("FAV");
			// WriteLine(1, MaxFavs)
			AppendData(Conversion.Str(Module1.MaxFavs), treatAsInt: true);
			for (ChanNum = 1; ChanNum <= Module1.MaxFavs; ChanNum++)
			{
				for (intParam = 1; intParam <= 10; intParam++)
					// WriteLine(1, NoNull(strFavs(ChanNum, intParam)))
					AppendData(NoNull(Module1.strFavs[ChanNum, intParam]));
			}
			// ********************************* GLOBAL IF EXCHANGE
			// WriteLine(1, "IFEX")
			AppendData("IFEX");
			if (!(Module1.strIFEX is Array))
			{
				// WriteLine(1, "-1")
				AppendData("-1");
			}
			else
			{
				// WriteLine(1, UBound(strIFEX))
				AppendData(Conversion.Str(Information.UBound(Module1.strIFEX)), treatAsInt: true);
				var loopTo3 = Information.UBound(Module1.strIFEX);
				for (ChanNum = 0; ChanNum <= loopTo3; ChanNum++)
					// WriteLine(1, NoNull(strIFEX(ChanNum)))
					AppendData(NoNull(Module1.strIFEX[ChanNum]));
			}
			// ******************************EXTENDED SERVICE SEARCH SETTING
			// WriteLine(1, "SSPXT")
			AppendData("SSPXT");
			for (ChanNum = 0; ChanNum <= 15; ChanNum++)
			{
				for (x = 0; x <= 8; x++)
					// WriteLine(1, NoNull(strSSXT(ChanNum, x)))
					AppendData(NoNull(Module1.strSSXT[ChanNum, x]));
			}
			// ******************************BAND PLAN SETTINGS
			// WriteLine(1, "BANDSET")
			AppendData("BANDSET");
			for (ChanNum = 0; ChanNum <= 1; ChanNum++)
			{
				for (x = 0; x <= 30; x++)
					// WriteLine(1, NoNull(BandSet(x, ChanNum)))
					AppendData(NoNull(Module1.BandSet[x, ChanNum]));
			}
			// ******************************SYSTEM TGID LOCKOUT
			// WriteLine(1, "GLIDFX")
			AppendData("GLIDFX");
			// WriteLine(1, NoNull(UBound(GliDX)))
			AppendData(NoNull(Information.UBound(Module1.GliDX).ToString()));
			var loopTo4 = Information.UBound(Module1.GliDX);
			for (ChanNum = 0; ChanNum <= loopTo4; ChanNum++)
			{

				// WriteLine(1, NoNull(GliDX(ChanNum, 0)))
				// WriteLine(1, NoNull(GliDX(ChanNum, 1)))
				AppendData(NoNull(Module1.GliDX[ChanNum, 0]));
				AppendData(NoNull(Module1.GliDX[ChanNum, 1]));

			}
			// WriteLine(1, "CBPDATA")
			AppendData("CBPDATA");
			for (ChanNum = 0; ChanNum <= 9; ChanNum++)
				// WriteLine(1, CBPData(ChanNum))
				AppendData(Module1.CBPData[ChanNum]);
			// WriteLine(1, "123456789012345678901234567890") 'eof termination index

			int argStartProc1 = 0;
			int argEndProc4 = 10;
			int argVisible4 = 0;
			Module1.FormWait(ref argStartProc1, ref argEndProc4, ref argVisible4);
			// WriteLine(1, sFileContents)
			// FileClose(1)
			// blnFileOpen = False
			sFileContents = AppendData("123456789012345678901234567890", false, true);
			My.MyProject.Computer.FileSystem.WriteAllText(strFilename, sFileContents, false, System.Text.Encoding.ASCII);
			Module1.blnChgSaved = true;
			SetFormCaption();
			if (Module1.blnDebug)
			{
				Console.WriteLine("SaveMyFile: File ended at ");
				Console.WriteLine(DateTime.Now.Second);
			}
			string argintMessage = "Saved file " + strFilename;
			DispStat(ref argintMessage);
			return;
		criticerror:
			;

			if (Information.Err().Number != 32755) // if the user didnt click cancel
			{
				Interaction.MsgBox("An error has occured while attempting to save the file. File may be corrupt. Sorry.");
			}
			int argStartProc2 = 0;
			int argEndProc5 = 10;
			int argVisible5 = 0;
			Module1.FormWait(ref argStartProc2, ref argEndProc5, ref argVisible5);

		}

		private string _AppendData_sFileContents = default;
		private string _AppendData_lineBuffer = default;
		public string AppendData(string sData, bool clearPrevious = false, bool returnOldData = false, bool treatAsInt = false)
		{
			if (clearPrevious | _AppendData_sFileContents == null)
			{
				_AppendData_sFileContents = "";
				_AppendData_lineBuffer = "";
			}
			if (treatAsInt)
			{
				_AppendData_lineBuffer += Strings.Trim(sData) + Constants.vbCrLf;
			}
			else
			{
				string sBuff = "\"" + sData + "\"" + Constants.vbCrLf;
				_AppendData_lineBuffer += sBuff;
				// sFileContents = sFileContents.Insert(sFileContents.Length, Chr(34) + sData + Chr(34) + vbCrLf)
			}
			if (_AppendData_lineBuffer.Length > 16384)
			{
				_AppendData_sFileContents += _AppendData_lineBuffer;
				_AppendData_lineBuffer = null;
			}
			if (returnOldData)
			{
				_AppendData_sFileContents += _AppendData_lineBuffer;
				_AppendData_lineBuffer = null;
				return _AppendData_sFileContents;
			}
			return null;
		}

		public string NoNull(string strInp)
		{
			string NoNullRet = default;
			// makes sure a null value isn't written to disk corrupting everything
			if (string.IsNullOrEmpty(strInp))
			{
				strInp = "";
			}
			NoNullRet = strInp;
			return NoNullRet;
		}

		public void mnuFind_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmFind.Visible = true;


		}

		public void mnuFindDupGlobal_Click(object eventSender, EventArgs eventArgs)
		{
			string argstrMode = "GLOBAL";
			string argstrType = "CONV";
			FindDupe(ref argstrMode, ref argstrType);
		}
		public void FindDupe(ref string strMode, ref string strType) // strMode=Global/system, strType = CONV or TGID
		{
			// finds duplicate frequencies/tgid
			int lngSys, lngCnt, lngCnt1, lngGroup;
			string strBuff;
			int j, lngNumChan = default, i, intParam;
			var blnFound = default(bool);
			string sngBuff, sngBuff1;
			int intIndexCnt = default, intDupes;
			var strGroup = new string[278];
			int intGroupCnt = default, intCnt;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 377936


							Input:
							On Error Resume Next

							 */
			{
				var withBlock = My.MyProject.Forms.frmDupeN_N;
				withBlock.strMode = strMode;
				withBlock.strType = strType;
				withBlock.DupeGrid.Rows.Clear();
			}
			if (strMode == "GLOBAL")
			{
				// count number of channels that need to be done
				var loopTo = Module1.MaxChan;
				for (lngCnt = 1; lngCnt <= loopTo; lngCnt++)
				{
					if (!string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 9]) & strType == "CONV")
					{
						lngNumChan = lngNumChan + 1;
					}
					else if (string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 9]) & !string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 10]) & strType == "TGID")
					{
						lngNumChan = lngNumChan + 1;
					}
				}
				if (lngNumChan < 1)
				{
					Interaction.MsgBox("No duplicate channels found. (Out of < 1 channels)");
					return;
				}
				Module1.ChanShadow = new string[lngNumChan + 1, 32];
				Module1.ChanDup = new int[lngNumChan + 1];
				// Copy all the channels we are interested in into the buffer
				intDupes = 0;
				var loopTo1 = Module1.MaxChan;
				for (lngCnt = 1; lngCnt <= loopTo1; lngCnt++)
				{
					if (strType == "TGID")
					{
						if (string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 9]) & !string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 10]))
						{
							// Copy channel to buffer, add origanol as index
							intDupes = intDupes + 1;
							Module1.ChanShadow[intDupes, 2] = Module1.ChanInfo[lngCnt, 2];
							Module1.ChanShadow[intDupes, 1] = lngCnt.ToString(); // store origanol position
							Module1.ChanShadow[intDupes, 9] = ""; // save tone
						}
					}
					else if (!string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 9]))
					{
						// Copy channel to buffer, add origanol as index
						intDupes = intDupes + 1;
						Module1.ChanShadow[intDupes, 2] = Conversion.Val(Module1.ChanInfo[lngCnt, 2]).ToString();
						Module1.ChanShadow[intDupes, 1] = lngCnt.ToString(); // store origanol position
						Module1.ChanShadow[intDupes, 9] = Module1.ChanInfo[lngCnt, 9]; // save tone
						Module1.ChanShadow[intDupes, 15] = Module1.ChanInfo[lngCnt, 15]; // save nac
					}
				}
				intDupes = 0;
			}
			else
			{
				// round up all the conventional group ids belonging to that system
				for (intCnt = 1; intCnt <= Module1.MaxGroups; intCnt++)
				{
					strBuff = Module1.varSite[Module1.intCurrentSys, intCnt, 0, 10];
					if (!string.IsNullOrEmpty(strBuff))
					{
						strGroup[intGroupCnt] = strBuff;
						intGroupCnt = intGroupCnt + 1;
					}
				}
				lngNumChan = 0;
				// now go through all those groups and check to see how many channels there are
				var loopTo2 = intGroupCnt - 1;
				for (intCnt = 0; intCnt <= loopTo2; intCnt++)
				{
					strBuff = strGroup[intCnt];
					var loopTo3 = Module1.MaxChan;
					for (lngCnt = 1; lngCnt <= loopTo3; lngCnt++)
					{
						if ((Module1.ChanInfo[lngCnt, 10] ?? "") == (strBuff ?? ""))
						{
							lngNumChan = lngNumChan + 1;
						}
					}
				}
				// check to make sure SOMETHING was found
				if (lngNumChan < 1)
				{
					Interaction.MsgBox("No duplicate frequencies found. (Out of < 1 channels)");
					return;
				}
				// add found channels to the array
				Module1.ChanShadow = new string[lngNumChan + 1, 32];
				Module1.ChanDup = new int[lngNumChan + 1];
				// Copy all the channels we are interested in into the buffer
				intDupes = 0;
				var loopTo4 = intGroupCnt - 1;
				for (intCnt = 0; intCnt <= loopTo4; intCnt++)
				{
					var loopTo5 = Module1.MaxChan;
					for (lngCnt = 1; lngCnt <= loopTo5; lngCnt++)
					{
						if ((Module1.ChanInfo[lngCnt, 10] ?? "") == (strGroup[intCnt] ?? ""))
						{
							// Copy channel to buffer, add origanol as index
							intDupes = intDupes + 1;
							if (strType == "CONV")
							{
								Module1.ChanShadow[intDupes, 2] = Conversion.Val(Module1.ChanInfo[lngCnt, 2]).ToString();
							}
							else
							{
								Module1.ChanShadow[intDupes, 2] = Module1.ChanInfo[lngCnt, 2];
							}
							Module1.ChanShadow[intDupes, 1] = lngCnt.ToString(); // store origanol position
							Module1.ChanShadow[intDupes, 9] = Module1.ChanInfo[lngCnt, 9]; // save tone
							Module1.ChanShadow[intDupes, 15] = Module1.ChanInfo[lngCnt, 15]; // save nac
							if (string.IsNullOrEmpty(Module1.ChanShadow[intDupes, 15]))
								Module1.ChanShadow[intDupes, 15] = null;
						}
					}
				}
				intDupes = 0;
			}

			// Next, sort the array
			// sort channel by frequency/tgid, ascending
			var best_value = new string[16];
			float best_j;
			var loopTo6 = lngNumChan - 1;
			for (i = 1; i <= loopTo6; i++)
			{
				best_value[1] = Module1.ChanShadow[i, 1];
				best_value[2] = Module1.ChanShadow[i, 2];
				best_value[9] = Module1.ChanShadow[i, 9];
				best_value[15] = Module1.ChanShadow[i, 15];
				best_j = i;
				var loopTo7 = lngNumChan;
				for (j = i + 1; j <= loopTo7; j++)
				{
					if (Operators.CompareString(Module1.ChanShadow[j, 2], best_value[2], false) < 0)
					{
						best_value[1] = Module1.ChanShadow[j, 1];
						best_value[2] = Module1.ChanShadow[j, 2];
						best_value[9] = Module1.ChanShadow[j, 9];
						best_value[15] = Module1.ChanShadow[j, 15];
						best_j = j;
					}
				}
				Module1.ChanShadow[(int)Math.Round(best_j), 15] = Module1.ChanShadow[i, 15];
				Module1.ChanShadow[(int)Math.Round(best_j), 9] = Module1.ChanShadow[i, 9];
				Module1.ChanShadow[(int)Math.Round(best_j), 2] = Module1.ChanShadow[i, 2];
				Module1.ChanShadow[(int)Math.Round(best_j), 1] = Module1.ChanShadow[i, 1];
				Module1.ChanShadow[i, 2] = best_value[2];
				Module1.ChanShadow[i, 1] = best_value[1];
				Module1.ChanShadow[i, 9] = best_value[9];
				Module1.ChanShadow[i, 15] = best_value[15];
			}

			// Finally, begin building an index of channels that are dupicated
			var loopTo8 = lngNumChan - 1;
			for (lngCnt = 1; lngCnt <= loopTo8; lngCnt++) // last channel will be skipped, if its a dup then too bad
			{
				if (strType == "CONV")
				{
					sngBuff = Conversion.Val(Module1.ChanShadow[lngCnt, 2]).ToString();
					sngBuff1 = Conversion.Val(Module1.ChanShadow[lngCnt + 1, 2]).ToString();
				}
				else
				{
					sngBuff = Module1.ChanShadow[lngCnt, 2];
					sngBuff1 = Module1.ChanShadow[lngCnt + 1, 2];
				}
				if ((sngBuff ?? "") == (sngBuff1 ?? "") & My.MyProject.Forms.frmDupeN_N.chkPL.CheckState == 0) // 
				{
					// a duplicate frequency is found
					// add the current to the index
					intIndexCnt = intIndexCnt + 1;
					Module1.ChanDup[intIndexCnt] = Conversions.ToInteger(Module1.ChanShadow[lngCnt, 1]);
					blnFound = true; // mark this as a known duplicate
					intDupes = intDupes + 1;
				}
				else if ((sngBuff ?? "") == (sngBuff1 ?? "") & (int)My.MyProject.Forms.frmDupeN_N.chkPL.CheckState == 1 & (Module1.ChanShadow[lngCnt, 9] ?? "") == (Module1.ChanShadow[lngCnt + 1, 9] ?? ""))
				{
					if ((Module1.ChanShadow[lngCnt, 15] ?? "") == (Module1.ChanShadow[lngCnt + 1, 15] ?? ""))
					{
						// a duplicate frequency and PL tone is found
						// add the current to the index
						intIndexCnt = intIndexCnt + 1;
						Module1.ChanDup[intIndexCnt] = Conversions.ToInteger(Module1.ChanShadow[lngCnt, 1]);
						blnFound = true; // mark this as a known duplicate
						intDupes = intDupes + 1;
					}
				}
				// not a duplicate, but if the last one
				// was a duplicate then add it to the index
				else if (blnFound == true & lngCnt > 1)
				{
					intIndexCnt = intIndexCnt + 1;
					Module1.ChanDup[intIndexCnt] = Conversions.ToInteger(Module1.ChanShadow[lngCnt, 1]);
					blnFound = false;
					intDupes = intDupes + 1;
				}
			}
			if (intIndexCnt == 0)
			{
				lngCnt = (int)Interaction.MsgBox("No duplicates were found. " + lngNumChan + " channels searched.", MsgBoxStyle.Information);
				return;
			}

			// Prepare the grid

			var blnFlip = default(bool);
			int intCol;
			{
				var withBlock1 = My.MyProject.Forms.frmDupeN_N;
				withBlock1.DupeGrid.Rows.Clear();
				withBlock1.DupeGrid.RowCount = intDupes;

				lngSys = 0;
				lngGroup = 0;
				var loopTo9 = intDupes;
				for (lngCnt = 1; lngCnt <= loopTo9; lngCnt++)
				{
					// strbuff = ChanInfo(ChanDup(lngCnt), 10)
					// look up the system and group that this belongs to
					var tmp = Module1.ChanDup;
					int argintIndex = tmp[lngCnt];
					Mod996.GetOwner(ref argintIndex);
					withBlock1.DupeGrid[0, lngCnt - 1].Value = lngCnt.ToString();
					withBlock1.DupeGrid[1, lngCnt - 1].Value = Module1.ChanInfo[Module1.ChanDup[lngCnt], 1]; // name
					if (strType == "CONV")
					{

						double argdblFreq = Conversion.Val(Module1.ChanInfo[Module1.ChanDup[lngCnt], 2]);
						withBlock1.DupeGrid[2, lngCnt - 1].Value = Module1.FormatFreq(ref argdblFreq); // freq
						withBlock1.DupeGrid[3, lngCnt - 1].Value = Module1.CTCSS[(int)Math.Round(Conversion.Val(Module1.ChanInfo[Module1.ChanDup[lngCnt], 9]))]; // ctcss
					}
					else
					{
						withBlock1.DupeGrid[2, lngCnt - 1].Value = Module1.ChanInfo[Module1.ChanDup[lngCnt], 2];
					}
					withBlock1.DupeGrid[4, lngCnt - 1].Value = Module1.varSite[Module1.lngChanSys, 0, 0, 1];
					withBlock1.DupeGrid[5, lngCnt - 1].Value = Module1.varSite[Module1.lngChanSys, Module1.lngChanGroup, 0, 1];

					if (lngCnt > 1)
					{
						if ((Module1.ChanInfo[Module1.ChanDup[lngCnt], 2] ?? "") != (Module1.ChanInfo[Module1.ChanDup[lngCnt - 1], 2] ?? ""))
						{
							if (blnFlip == false)
							{
								blnFlip = true;
							}
							else
							{
								blnFlip = false;
							}
						}
					}

				}
				withBlock1.Visible = true;
			}
		}


		public void mnuFindDupSystem_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "1")
			{
				string argstrMode = "SYSTEM";
				string argstrType = "CONV";
				FindDupe(ref argstrMode, ref argstrType);
			}
			else if (Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 3]) > 1d)
			{
				string argstrMode1 = "SYSTEM";
				string argstrType1 = "TGID";
				FindDupe(ref argstrMode1, ref argstrType1);
			}
			else
			{
				Interaction.MsgBox("Please select a valid system before continuing.");
			}
		}

		public void mnuGroupHighlight_Click(object eventSender, EventArgs eventArgs)
		{
			{
				var withBlock = mnuGroupHighlight;
				if (withBlock.Checked == false)
				{
					withBlock.Checked = true;
				}
				else
				{
					withBlock.Checked = false;
				}
				Interaction.SaveSetting("FreeSCAN", "Settings", "mnuGroupHighlight", Conversions.ToString(withBlock.Checked));
			}
			DrawSystemTree();
		}



		public void mnuHighlightSite_Click(object eventSender, EventArgs eventArgs)
		{
			{
				var withBlock = mnuHighlightSite;
				if (withBlock.Checked == false)
				{
					withBlock.Checked = true;
				}
				else
				{
					withBlock.Checked = false;
				}
				Interaction.SaveSetting("FreeSCAN", "Settings", "mnuHighlightSite", Conversions.ToString(withBlock.Checked));
			}
			DrawSystemTree();
		}

		public void mnuImportFreeSCAN_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmImport.Visible = true;
			Enabled = false;
		}

		public void mnuImportRadRefConv_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmRRCon.initForm();
			My.MyProject.Forms.frmRRCon.Visible = true;
			My.MyProject.Forms.frmRRCon.Activate();
		}

		public void mnuImportRadRefTrunk_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmRRTrn.initForm();
			My.MyProject.Forms.frmRRTrn.Visible = true;
		}

		public void mnuImportUASD_Click(object eventSender, EventArgs eventArgs)
		{
			// Dim CreateGenericSite As Object
			// import a UASD file
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 393098


							Input:
							On Error Resume Next

							 */
			int intTotalTrunkFreq, ChanNum, intNumSites;
			int NumSites;
			int intFF, intParam, cnt;
			string strFilename;
			{
				var withBlock = OpenFileDialog1;
				withBlock.ShowReadOnly = false;
				withBlock.CheckFileExists = true;
				withBlock.CheckPathExists = true;
				withBlock.FileName = "*.usd";
				withBlock.Multiselect = true;
				withBlock.Filter = "UASD 246/396/996/15 Files (*.usd)|*.usd| All Files (*.*)|*.*";
				withBlock.Title = "Open File";
				withBlock.FilterIndex = 0;
				withBlock.ShowDialog();
				// -- Did the user select a file name?
				if (string.IsNullOrEmpty(withBlock.FileName))
				{
					Interaction.MsgBox("Please enter a file name");
					return;
				}
				else
				{
					// -- Put some code here to save the file
					strFilename = withBlock.FileName;
				}
			}

			if (string.IsNullOrEmpty(strFilename) | strFilename == "*.usd")
				return;
			string argintMessage = "Please wait... Importing";
			DispStat(ref argintMessage);

			var loopTo = Information.UBound(OpenFileDialog1.FileNames);
			for (cnt = 0; cnt <= loopTo; cnt++)
			{
				strFilename = OpenFileDialog1.FileNames[cnt];
				if (Module1.FileExists(ref strFilename))
				{
					ImoprtUASD(strFilename);
				}

			}
			string argintMessage1 = "Import complete.";
			DispStat(ref argintMessage1);
			Mod996.ConvLegacyBP();
			DrawSystemTree();
			UpdateViewMode();

		}
		public int USDToneLookUp(ref string strTone)
		{
			int USDToneLookUpRet = default;
			// takes a USD tone and returns an index number for that tone
			// used for uasd file import
			// If blnDebug = False Then On Error Resume Next
			int intCode, intPos;
			string strBuff;
			intCode = 0;

			strBuff = strTone;
			if (Strings.Len(strTone) > 2)
			{
				if (strTone == "NONE")
				{
					intCode = 0;
				}
				else if (strTone == "SEARCH")
				{
					intCode = 127;
				}
				else if (Strings.Left(strTone, 1) == "D")  // perform dcs lookup
				{
					strBuff = Strings.Right(strTone, Strings.Len(strTone) - 1);
					for (intPos = 127; intPos <= 231; intPos++)
					{
						if (Strings.InStr(Module1.CTCSS[intPos], strBuff) > 0)
						{
							intCode = intPos;
							intPos = 231;
						}
					}
				}
				else if (Strings.Left(strTone, 1) == "C")  // perform CTCSS lookup
				{
					strBuff = Strings.Right(strTone, Strings.Len(strTone) - 1);
					strBuff = (Conversion.Val(strBuff) / 10d).ToString();
					for (intPos = 0; intPos <= 127; intPos++)
					{
						if (Strings.InStr(Module1.CTCSS[intPos], strBuff) > 0)
						{
							intCode = intPos;
							intPos = 127;
						}
					}
				}
			}

			USDToneLookUpRet = intCode;
			return USDToneLookUpRet;
		}
		public void mnuLockoutAll_Click(object eventSender, EventArgs eventArgs)
		{
			// lockout everything
			int argintLO = 1;
			ModAllLO(ref argintLO);
		}

		public void ModAllLO(ref int intLO)
		{
			int intSys, intGroup;
			intSys = Module1.intCurrentSys;
			if (Conversion.Val(Module1.varSite[intSys, 0, 0, 3]) != 0d) // valid site
			{
				if (Conversion.Val(Module1.varSite[intSys, 0, 0, 3]) == 1d) // conventional site
				{
					Module1.varSite[intSys, 0, 0, 2] = intLO.ToString(); // set lockout
				}
				for (intGroup = 1; intGroup <= Module1.MaxGroups; intGroup++)
				{
					if (Conversion.Val(Module1.varSite[intSys, intGroup, 0, 5]) == 3d)
					{

						Module1.varSite[intSys, intGroup, 0, 3] = intLO.ToString(); // set lockout
					}
				}
			}

			UpdateViewMode();
			DrawSystemTree();
		}

		public void mnuPasteChannel_Click(object eventSender, EventArgs eventArgs)
		{
			// pastes channels to buffer
			var blnEndChan = default(bool);
			int intParam, intChan, intBuff = default;
			string strGID;
			int intCnt, intSite, intGroup;
			string strBuff;
			if (Information.UBound(Module1.ChanCopy) == 0)
				Module1.ChanCopy = new string[2, 2];
			var intPos = default(int); // no existing sites
			var SiteFound = default(bool);
			var strOldGrpID = new string[278];
			if (frmGroupConv.Visible == true & Module1.ChanCopy[0, 0] == "CONV")
			{
				strGID = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10];
				while (blnEndChan != true)
				{
					intBuff = intBuff + 1;

					intChan = Module1.InsertChanTop(ref strGID, true);
					if (intChan == -1)
					{
						Interaction.MsgBox("Insufficient memory resources to create any more channels. Delete some and try again.");
						blnEndChan = true;
					}
					else
					{
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
							Module1.ChanInfo[intChan, intParam] = Module1.ChanCopy[intBuff, intParam];
						Module1.ChanInfo[intChan, 10] = strGID;
						if (string.IsNullOrEmpty(Module1.ChanCopy[intBuff + 1, 10]))
						{
							blnEndChan = true;
						}
					}
				}
				LoadConvChanGrid();

				// begin past channels from buffer
				string argintMessage = intBuff + " channel(s) pasted from buffer.";
				DispStat(ref argintMessage);
			}
			else if (frmGroupTrunk.Visible == true & Module1.ChanCopy[0, 0] == "TGID")
			{
				strGID = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10];
				intBuff = Information.UBound(Module1.ChanCopy) - 1;
				// intLimit = CheckTGIDSpace(intCurrentSys)
				// If intLimit < intBuff Then
				// intBuff = MsgBox("This scanner can only contain " & MaxTgidChan & " TGIDs per system, and there is not sufficient room in this system for any more channels. Delete some and try again. No channels have been pasted.", vbExclamation)
				// Exit Sub
				// End If
				intBuff = 0;
				while (blnEndChan != true)
				{
					intBuff = intBuff + 1;

					intChan = Module1.InsertChanTop(ref strGID, false);
					if (intChan == -1)
					{
						Interaction.MsgBox("Insufficient memory resources to create any more channels. Delete some and try again.");
						blnEndChan = true;
					}
					else
					{
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
							Module1.ChanInfo[intChan, intParam] = Module1.ChanCopy[intBuff, intParam];
						Module1.ChanInfo[intChan, 10] = strGID; // mark this channel as belonging to the current group
						if (string.IsNullOrEmpty(Module1.ChanCopy[intBuff + 1, 10]))
						{
							blnEndChan = true;
						}
					}
				}
				LoadTrunkChanGrid();
				// begin past channels from buffer
				string argintMessage1 = intBuff + " channel(s) pasted from buffer.";
				DispStat(ref argintMessage1);
			}
			else if (grdTrunkFreq.Visible == true & Module1.ChanCopy[0, 0] == "TRN")
			{
				strGID = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10];
				while (blnEndChan != true)
				{
					intBuff = intBuff + 1;
					intChan = Module1.InsertTrunkFreq(ref strGID);
					if (intChan == -1)
					{
						Interaction.MsgBox("Insufficient memory resources to create any more channels. Delete some and try again.");
						blnEndChan = true;
					}
					else
					{
						Module1.strTrunkFreq[intChan, 0] = Module1.ChanCopy[intBuff, 1]; // freq
						Module1.strTrunkFreq[intChan, 1] = Module1.ChanCopy[intBuff, 2]; // lcn
						Module1.strTrunkFreq[intChan, 2] = strGID;
						Module1.strTrunkFreq[intChan, 3] = Module1.ChanCopy[intBuff, 3]; // LO
						Module1.strTrunkFreq[intChan, 4] = Module1.ChanCopy[intBuff, 4]; // num tag
						Module1.strTrunkFreq[intChan, 5] = Module1.ChanCopy[intBuff, 5]; // vol adj
						if (string.IsNullOrEmpty(Module1.ChanCopy[intBuff + 1, 1]))
						{
							blnEndChan = true;
						}
					}
				}
				string argDest = "TrunkFreq";
				LoadData(ref argDest);
				// begin past channels from buffer
				string argintMessage2 = intBuff + " trunk frequencies pasted from buffer.";
				DispStat(ref argintMessage2);
			}
			else if (Module1.ChanCopy[0, 0] == "SYSTEM")  // paste a trunk system
			{
				if (Conversion.Val(Module1.RadioSetting[20]) == 0d)
				{
					Module1.RadioSetting[20] = 1.ToString();
					Module1.intCurrentSys = 1;
					intSite = 1;
					Module1.intCurrentGroup = 0;
					Module1.intCurrentChannel = 0;
				}
				else
				{
					// loop through and find the first available memory spot for the site
					intSite = 1;
					while (!(SiteFound == true | intSite == Module1.MaxSystems))
					{
						if (Conversion.Val(Module1.varSite[intSite, 0, 0, 3]) == 0d)
						{
							SiteFound = true;
							intSite = intSite - 1;
						}
						intSite = intSite + 1;
					}
					if (intSite == Module1.MaxSystems)
					{
						Interaction.MsgBox("CRITICAL ERROR: " + Module1.MaxSystems + " system limit reached. No more systems can be created.");
						return;
					}
					Module1.RadioSetting[20] = (Conversion.Val(Module1.RadioSetting[20]) + 1d).ToString();
				}
				Module1.intCurrentSys = intSite;
				Module1.intCurrentGroup = 0;
				Module1.intCurrentChannel = 0;
				// begin copying over all system paramaters
				for (intParam = 0; intParam <= Module1.MaxSetting; intParam++)

					Module1.varSite[Module1.intCurrentSys, 0, 0, intParam] = Module1.strSysCopy[0, intParam];
				for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
				{
					if (Strings.Len(Module1.strSysCopy[intSite, 10]) == 16) // if this is a valid site then paste it
					{
						for (intParam = 0; intParam <= Module1.MaxSetting; intParam++)

							Module1.varSite[Module1.intCurrentSys, intSite, 0, intParam] = Module1.strSysCopy[intSite, intParam];
						// Note the OLD id and assign a new one
						strOldGrpID[intSite] = Module1.varSite[Module1.intCurrentSys, intSite, 0, 10];

						Module1.varSite[Module1.intCurrentSys, intSite, 0, 10] = Module1.CreateGroupID();
						// CHANNELS
						if (intPos != -1)
						{
							// is this a trunk site?
							if (Module1.varSite[Module1.intCurrentSys, intSite, 0, 5] == "3")
							{
								// find if there are any trunk frequencies that belong to it in memory
								strBuff = strOldGrpID[intSite];
								var loopTo = Information.UBound(Module1.ChanCopy);
								for (intChan = 1; intChan <= loopTo; intChan++)
								{
									if ((Module1.ChanCopy[intChan, 2] ?? "") == (strBuff ?? "")) // insert this a trunk frequency
									{

										intPos = Module1.InsertTrunkFreq(ref strBuff);
										if (intPos > 0)
										{
											Module1.strTrunkFreq[intPos, 0] = Module1.ChanCopy[intChan, 0];
											Module1.strTrunkFreq[intPos, 1] = Module1.ChanCopy[intChan, 1];
											Module1.strTrunkFreq[intPos, 2] = Module1.varSite[Module1.intCurrentSys, intSite, 0, 10];
										}
									}
								}
							}
							else if (!string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, intSite, 0, 5]))  // a regular group
							{
								// find if there are any regular channels that belong to it in memory, if so copy them
								strBuff = strOldGrpID[intSite];
								var loopTo1 = Information.UBound(Module1.ChanCopy);
								for (intChan = 1; intChan <= loopTo1; intChan++)
								{
									if ((Module1.ChanCopy[intChan, 10] ?? "") == (strBuff ?? "")) // insert this a trunk frequency
									{
										if (Module1.varSite[Module1.intCurrentSys, intSite, 0, 5] == "1") // conv group
										{
											intPos = Module1.InsertChan(ref strBuff, true);
										}
										else
										{
											intPos = Module1.InsertChan(ref strBuff, false);
										}
										if (intPos > 0)
										{
											for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
												Module1.ChanInfo[intPos, intParam] = Module1.ChanCopy[intChan, intParam];
											Module1.ChanInfo[intPos, 10] = Module1.varSite[Module1.intCurrentSys, intSite, 0, 10];
										}
									}
								}
							}
						}
					}
				}
				if (intPos == -1) // out of memory
				{
					intPos = (int)Interaction.MsgBox("Insufficient memory available to copy all channels and/or trunked frequencies. As a result, some may be lost.", (MsgBoxStyle)((int)MsgBoxStyle.Critical + (int)MsgBoxStyle.OkOnly), "Out of memory");
				}
				// Assign new ID to this system

				Module1.varSite[Module1.intCurrentSys, 0, 0, 23] = Module1.CreateGroupID();


				Module1.MarkChange();
				DrawSystemTree();
			}
			else if (Module1.ChanCopy[0, 0] == "TRUNKSITE" | Module1.ChanCopy[0, 0] == "TRUNKGROUP" | Module1.ChanCopy[0, 0] == "CONVGROUP")
			{
				// Verify it is being pasted into an appropiate destination
				if (Module1.ChanCopy[0, 0] == "CONVGROUP" & Module1.varSite[Module1.intCurrentSys, 0, 0, 3] != "1")
				{
					Interaction.MsgBox("Please select a conventional system prior to pasting this group.");
					return;
				}
				if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "1" & Module1.ChanCopy[0, 0] != "CONVGROUP")
				{
					Interaction.MsgBox("You cannot paste a trunk group or site into a conventional system.");
					return;
				}
				// Verify there is room
				intPos = -1;
				for (intCnt = 1; intCnt <= Module1.MaxGroups; intCnt++)
				{
					if (string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, intCnt, 0, 10]))
					{
						intPos = intCnt;
						intCnt = Module1.MaxGroups;
					}
				}
				if (intPos == -1)
				{
					Interaction.MsgBox("This system cannot hold any more groups or sites.");
					return;
				}
				Module1.intCurrentGroup = intPos;
				intSite = intPos;
				intGroup = intPos;
				// paste in settings
				for (intCnt = 0; intCnt <= Module1.MaxSetting; intCnt++)

					Module1.varSite[Module1.intCurrentSys, intSite, 0, intCnt] = Module1.strSysCopy[0, intCnt];
				// assign new ID
				strBuff = Module1.varSite[Module1.intCurrentSys, intGroup, 0, 10];

				Module1.varSite[Module1.intCurrentSys, intGroup, 0, 10] = Module1.CreateGroupID();
				// paste in channels
				intPos = 0;
				// find if there are any trunk frequencies that belong to it in memory
				if (Module1.varSite[Module1.intCurrentSys, intSite, 0, 5] == "3")
				{
					var loopTo2 = Information.UBound(Module1.ChanCopy);
					for (intChan = 1; intChan <= loopTo2; intChan++)
					{
						if ((Module1.ChanCopy[intChan, 2] ?? "") == (strBuff ?? "")) // insert this a trunk frequency
						{

							intPos = Module1.InsertTrunkFreq(ref strBuff);
							if (intPos > 0)
							{
								Module1.strTrunkFreq[intPos, 0] = Module1.ChanCopy[intChan, 0];
								Module1.strTrunkFreq[intPos, 1] = Module1.ChanCopy[intChan, 1];
								Module1.strTrunkFreq[intPos, 2] = Module1.varSite[Module1.intCurrentSys, intSite, 0, 10];
							}
						}
					}
				}
				else if (!string.IsNullOrEmpty(Module1.varSite[Module1.intCurrentSys, intSite, 0, 5]))  // a regular group
				{
					// find if there are any regular channels that belong to it in memory, if so copy them
					var loopTo3 = Information.UBound(Module1.ChanCopy);
					for (intChan = 1; intChan <= loopTo3; intChan++)
					{
						if ((Module1.ChanCopy[intChan, 10] ?? "") == (strBuff ?? "")) // insert this a trunk frequency
						{
							if (Module1.ChanCopy[0, 0] == "TRUNKGROUP")
							{
								intPos = Module1.InsertChan(ref strBuff, false);
							}
							else
							{
								intPos = Module1.InsertChan(ref strBuff, true);
							}
							if (intPos > 0)
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
									Module1.ChanInfo[intPos, intParam] = Module1.ChanCopy[intChan, intParam];
								Module1.ChanInfo[intPos, 10] = Module1.varSite[Module1.intCurrentSys, intSite, 0, 10];
							}
						}
					}
				}
				if (intPos == -1) // out of memory
				{
					intPos = (int)Interaction.MsgBox("Insufficient memory available to copy all channels and/or trunked frequencies. As a result, some may be lost.", (MsgBoxStyle)((int)MsgBoxStyle.Critical + (int)MsgBoxStyle.OkOnly), "Out of memory");
				}
				Module1.MarkChange();
				if (!blnSkipRedraw)
					DrawSystemTree();
			}
			else if (string.IsNullOrEmpty(Module1.ChanCopy[0, 0]))
			{
				intBuff = (int)Interaction.MsgBox("Nothing in clipboard", MsgBoxStyle.Exclamation, "Cannot Paste");
				return;
			}
			UpdateViewMode();
			if (Module1.ChanCopy[0, 0] == "TRN")
			{
				tabTrunkSite.SelectedIndex = 1;
			}
		}

		public void mnuPopSel_Click(object eventSender, EventArgs eventArgs)
		{
			short index = mnuPopSel.GetIndex((ToolStripMenuItem)eventSender);
			// Dim CreateNewSite As Object
			// this is actions for the context menu showen in the object tree
			switch (index)
			{
				case 2: // new system
					mnuCreateNewSystem_Click();
					break;
				case 3: // new site
					CreateNewSite();
					break;
				case 4: // new group
					mnuCreateGroup_Click();
					break;
				case 6: // cut
					mnuCutChannel_Click(mnuCutChannel, new EventArgs());
					break;
				case 7: // copy
					mnuCopyChannel_Click(mnuCopyChannel, new EventArgs());
					break;
				case 8: // paste
					mnuPasteChannel_Click(mnuPasteChannel, new EventArgs());
					break;
				case 9: // delete
					mnuDeleteSystem_Click(mnuDeleteSystem, new EventArgs());
					break;
			}
		}

		public void mnuQuickDrawAUto_Click(object eventSender, EventArgs eventArgs)
		{
			{
				var withBlock = mnuQuickDrawAUto;
				if (withBlock.Checked == false)
				{
					withBlock.Checked = true;
					mnuQuickDrawOn.Checked = false;
					mnuQuickDrawOff.Checked = false;
				}
				else
				{
					withBlock.Checked = false;
				}
				Interaction.SaveSetting("FreeSCAN", "Settings", "QuickDraw", "2");
			}
		}

		public void mnuQuickDrawOff_Click(object eventSender, EventArgs eventArgs)
		{
			{
				var withBlock = mnuQuickDrawOff;
				if (withBlock.Checked == false)
				{
					withBlock.Checked = true;
					mnuQuickDrawOn.Checked = false;
					mnuQuickDrawAUto.Checked = false;
				}
				else
				{
					withBlock.Checked = false;
				}
				Interaction.SaveSetting("FreeSCAN", "Settings", "QuickDraw", "0");
			}
		}

		public void mnuQuickDrawOn_Click(object eventSender, EventArgs eventArgs)
		{
			{
				var withBlock = mnuQuickDrawOn;
				if (withBlock.Checked == false)
				{
					withBlock.Checked = true;
					mnuQuickDrawOff.Checked = false;
					mnuQuickDrawAUto.Checked = false;
				}
				else
				{
					withBlock.Checked = false;
				}
				Interaction.SaveSetting("FreeSCAN", "Settings", "QuickDraw", "1");
			}
		}

		public void mnuShowQK_Click(object eventSender, EventArgs eventArgs)
		{
			{
				var withBlock = mnuShowQK;
				if (withBlock.Checked == false)
				{
					withBlock.Checked = true;
				}
				else
				{
					withBlock.Checked = false;
				}
				Interaction.SaveSetting("FreeSCAN", "Settings", "mnuShowQK", Conversions.ToString(withBlock.Checked));
			}
			DrawSystemTree();
		}

		public void mnuShowStat_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmStats.Visible = true;
			My.MyProject.Forms.frmStats.MakeStats();
		}

		public void mnuShowSysType_Click(object eventSender, EventArgs eventArgs)
		{
			{
				var withBlock = mnuShowSysType;
				if (withBlock.Checked == false)
				{
					withBlock.Checked = true;
				}
				else
				{
					withBlock.Checked = false;
				}
				Interaction.SaveSetting("FreeSCAN", "Settings", "ShowSysType", Conversions.ToString(withBlock.Checked));
			}
			DrawSystemTree();
		}

		public void mnuSortByFreqAscending_Click(object eventSender, EventArgs eventArgs)
		{
			int intNumChan;
			if (grdConvChan.Visible == true) // sort by conventional frequency, ascending
			{

				intNumChan = grdConvChan.RowCount;

				if (intNumChan > 1)
				{
					// begin sorting
					string argstrWhich = "FREQ";
					string argstrDir = "ASC";
					SortIt(ref argstrWhich, ref argstrDir);
					LoadConvChanGrid();
				}
			}
			else if (grdTGID.Visible == true)
			{
				intNumChan = grdTGID.RowCount;
				if (intNumChan > 1)
				{
					// begin sorting
					string argstrWhich1 = "TGID";
					string argstrDir1 = "ASC";
					SortIt(ref argstrWhich1, ref argstrDir1);
					LoadTrunkChanGrid();
				}
			}
		}

		public void SortIt(ref string strWhich, ref string strDir)
		{
			int intChan, i, intNumChan, intBuff = default;
			int intParam;
			int j, intNew;
			var ChanSort = new string[2001, 31];
			var best_value = new string[31];
			var best_j = default(int);
			// using SelectionSort

			if (strWhich == "FREQ") // conventional channel frequency
			{
				// first find how manu
				intNumChan = grdConvChan.RowCount - 1;
				if (intNumChan > 2000)
				{
					Interaction.MsgBox("FreeSCAN can only sort groups up to 2000 channels.");
					return;
				}
				// Dump the info from chaninfo to chandata so its nice and linear
				var loopTo = Module1.MaxChan;
				for (intChan = 1; intChan <= loopTo; intChan++)
				{
					if ((Module1.ChanInfo[intChan, 10] ?? "") == (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10] ?? ""))
					{
						intBuff = intBuff + 1;
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							ChanSort[intBuff, intParam] = Module1.ChanInfo[intChan, intParam];
							// wipe out the old info, while at it

							Module1.ChanInfo[intChan, intParam] = "";
						}
					}
				}

				if (strDir == "ASC")
				{
					// sort channel by frequency, ascending
					var loopTo1 = intBuff - 1;
					for (i = 1; i <= loopTo1; i++)
					{
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{
							best_value[intParam] = ChanSort[i, intParam];
							best_j = i;
						}
						var loopTo2 = intBuff;
						for (j = i + 1; j <= loopTo2; j++)
						{
							if (Conversion.Val(ChanSort[j, 2]) < Conversion.Val(best_value[2]))
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
									best_value[intParam] = ChanSort[j, intParam];
								best_j = j;
							}
						}
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{
							ChanSort[best_j, intParam] = ChanSort[i, intParam];
							ChanSort[i, intParam] = best_value[intParam];
						}
					}

					// reinsert chansort back into memory
					var loopTo3 = intBuff;
					for (intChan = 1; intChan <= loopTo3; intChan++)
					{
						intNew = Module1.InsertChan(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], true);
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
							Module1.ChanInfo[intNew, intParam] = ChanSort[intChan, intParam];
					}
				}

				else // descending
				{
					var loopTo4 = intBuff - 1;
					for (i = 1; i <= loopTo4; i++)
					{
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{
							best_value[intParam] = ChanSort[i, intParam];
							best_j = i;
						}
						var loopTo5 = intBuff;
						for (j = i + 1; j <= loopTo5; j++)
						{
							if (Conversion.Val(ChanSort[j, 2]) > Conversion.Val(best_value[2]))
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
									best_value[intParam] = ChanSort[j, intParam];
								best_j = j;
							}
						}
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{
							ChanSort[best_j, intParam] = ChanSort[i, intParam];
							ChanSort[i, intParam] = best_value[intParam];
						}
					}

					// reinsert chansort back into memory
					var loopTo6 = intBuff;
					for (intChan = 1; intChan <= loopTo6; intChan++)
					{
						intNew = Module1.InsertChan(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], true);
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
							Module1.ChanInfo[intNew, intParam] = ChanSort[intChan, intParam];
					}
				}
			}


			else if (strWhich == "CONVNAME")  // sort by name
			{
				// first find how manu
				intNumChan = grdConvChan.RowCount - 1;
				if (intNumChan > 2000)
				{
					Interaction.MsgBox("FreeSCAN can only sort group up to 2000 channels.");
					return;
				}
				// Dump the info from chaninfo to chandata so its nice and linear
				var loopTo7 = Module1.MaxChan;
				for (intChan = 1; intChan <= loopTo7; intChan++)
				{
					if ((Module1.ChanInfo[intChan, 10] ?? "") == (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10] ?? ""))
					{
						intBuff = intBuff + 1;
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{
							ChanSort[intBuff, intParam] = Module1.ChanInfo[intChan, intParam];
							// wipe out the old info, while at it
							Module1.ChanInfo[intChan, intParam] = null;
						}
					}
				}

				if (strDir == "ASC")
				{
					// sort channel by name, ascending
					var loopTo8 = intBuff - 1;
					for (i = 1; i <= loopTo8; i++)
					{
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							best_value[intParam] = ChanSort[i, intParam];
							best_j = i;
						}
						var loopTo9 = intBuff;
						for (j = i + 1; j <= loopTo9; j++)
						{
							if (Operators.CompareString(Strings.UCase(ChanSort[j, 1]), Strings.UCase(best_value[1]), false) < 0)
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)

									best_value[intParam] = ChanSort[j, intParam];
								best_j = j;
							}
						}
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{
							ChanSort[best_j, intParam] = ChanSort[i, intParam];
							ChanSort[i, intParam] = best_value[intParam];
						}
					}

					// reinsert chansort back into memory
					var loopTo10 = intBuff;
					for (intChan = 1; intChan <= loopTo10; intChan++)
					{
						intNew = Module1.InsertChan(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], true);
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
							Module1.ChanInfo[intNew, intParam] = ChanSort[intChan, intParam];
					}
				}

				else // descending
				{
					// sort channel by name, descending
					var loopTo11 = intBuff - 1;
					for (i = 1; i <= loopTo11; i++)
					{
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							best_value[intParam] = ChanSort[i, intParam];
							best_j = i;
						}
						var loopTo12 = intBuff;
						for (j = i + 1; j <= loopTo12; j++)
						{
							if (Operators.CompareString(Strings.UCase(ChanSort[j, 1]), Strings.UCase(best_value[1]), false) > 0)
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
									best_value[intParam] = ChanSort[j, intParam];
								best_j = j;
							}
						}
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{
							ChanSort[best_j, intParam] = ChanSort[i, intParam];
							ChanSort[i, intParam] = best_value[intParam];
						}
					}

					// reinsert chansort back into memory
					var loopTo13 = intBuff;
					for (intChan = 1; intChan <= loopTo13; intChan++)
					{
						intNew = Module1.InsertChan(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], true);
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
							Module1.ChanInfo[intNew, intParam] = ChanSort[intChan, intParam];
					}
				}
			}

			else if (strWhich == "TGIDNAME")
			{
				// first find how manu
				intNumChan = grdTGID.RowCount - 1;
				if (intNumChan > 2000)
				{
					Interaction.MsgBox("FreeSCAN can only sort groups up to 2000 channels.");
					return;
				}
				// Dump the info from chaninfo to chandata so its nice and linear
				var loopTo14 = Module1.MaxChan;
				for (intChan = 1; intChan <= loopTo14; intChan++)
				{
					if ((Module1.ChanInfo[intChan, 10] ?? "") == (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10] ?? ""))
					{
						intBuff = intBuff + 1;
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							ChanSort[intBuff, intParam] = Module1.ChanInfo[intChan, intParam];
							// wipe out the old info, while at it

							Module1.ChanInfo[intChan, intParam] = null;
						}
					}
				}

				if (strDir == "ASC")
				{
					// sort channel by name, ascending
					var loopTo15 = intBuff - 1;
					for (i = 1; i <= loopTo15; i++)
					{
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							best_value[intParam] = ChanSort[i, intParam];
							best_j = i;
						}
						var loopTo16 = intBuff;
						for (j = i + 1; j <= loopTo16; j++)
						{
							if (Operators.CompareString(Strings.UCase(ChanSort[j, 1]), Strings.UCase(best_value[1]), false) < 0)
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)

									best_value[intParam] = ChanSort[j, intParam];
								best_j = j;
							}
						}
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							ChanSort[best_j, intParam] = ChanSort[i, intParam];

							ChanSort[i, intParam] = best_value[intParam];
						}
					}

					// reinsert chansort back into memory
					var loopTo17 = intBuff;
					for (intChan = 1; intChan <= loopTo17; intChan++)
					{

						intNew = Module1.InsertChan(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], true);
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)

							Module1.ChanInfo[intNew, intParam] = ChanSort[intChan, intParam];
					}
				}
				else // descending
				{
					// sort channel by name, descending
					var loopTo18 = intBuff - 1;
					for (i = 1; i <= loopTo18; i++)
					{
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							best_value[intParam] = ChanSort[i, intParam];
							best_j = i;
						}
						var loopTo19 = intBuff;
						for (j = i + 1; j <= loopTo19; j++)
						{
							if (Operators.CompareString(Strings.UCase(ChanSort[j, 1]), Strings.UCase(best_value[1]), false) > 0)
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
									best_value[intParam] = ChanSort[j, intParam];
								best_j = j;
							}
						}
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{
							ChanSort[best_j, intParam] = ChanSort[i, intParam];
							ChanSort[i, intParam] = best_value[intParam];
						}
					}
					// reinsert chansort back into memory
					var loopTo20 = intBuff;
					for (intChan = 1; intChan <= loopTo20; intChan++)
					{
						intNew = Module1.InsertChan(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], true);
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
							Module1.ChanInfo[intNew, intParam] = ChanSort[intChan, intParam];
					}
				}
			}

			else if (strWhich == "TGID")
			{
				// first find how manu
				intNumChan = grdTGID.RowCount - 1;
				if (intNumChan > 2000)
				{
					Interaction.MsgBox("FreeSCAN can only sort groups up to 2000 channels.");
					return;
				}
				// Dump the info from chaninfo to chandata so its nice and linear
				var loopTo21 = Module1.MaxChan;
				for (intChan = 1; intChan <= loopTo21; intChan++)
				{
					if ((Module1.ChanInfo[intChan, 10] ?? "") == (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10] ?? ""))
					{
						intBuff = intBuff + 1;
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							ChanSort[intBuff, intParam] = Module1.ChanInfo[intChan, intParam];
							// wipe out the old info, while at it

							Module1.ChanInfo[intChan, intParam] = "";
						}
					}
				}

				if (strDir == "ASC")
				{
					// sort tgid by name, ascending
					var loopTo22 = intBuff - 1;
					for (i = 1; i <= loopTo22; i++)
					{
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							best_value[intParam] = ChanSort[i, intParam];
							best_j = i;
						}
						var loopTo23 = intBuff;
						for (j = i + 1; j <= loopTo23; j++)
						{
							if (Information.IsNumeric(ChanSort[j, 2]) == true & Information.IsNumeric(best_value[2]) == true)
							{
								if (Conversion.Val(ChanSort[j, 2]) < Conversion.Val(best_value[2]))
								{
									for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)

										best_value[intParam] = ChanSort[j, intParam];
									best_j = j;
								}
							}
							else if (Operators.CompareString(ChanSort[j, 2], best_value[2], false) < 0)
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)

									best_value[intParam] = ChanSort[j, intParam];
								best_j = j;
							}
						}
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							ChanSort[best_j, intParam] = ChanSort[i, intParam];

							ChanSort[i, intParam] = best_value[intParam];
						}
					}

					// reinsert chansort back into memory
					var loopTo24 = intBuff;
					for (intChan = 1; intChan <= loopTo24; intChan++)
					{
						intNew = Module1.InsertChan(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], true);
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
							Module1.ChanInfo[intNew, intParam] = ChanSort[intChan, intParam];
					}
				}
				else // descending
				{
					// sort tgid by name, ascending
					var loopTo25 = intBuff - 1;
					for (i = 1; i <= loopTo25; i++)
					{
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							best_value[intParam] = ChanSort[i, intParam];
							best_j = i;
						}
						var loopTo26 = intBuff;
						for (j = i + 1; j <= loopTo26; j++)
						{
							if (Information.IsNumeric(ChanSort[j, 2]) == true & Information.IsNumeric(best_value[2]) == true) // sort TGID numerically
							{
								if (Conversion.Val(ChanSort[j, 2]) > Conversion.Val(best_value[2]))
								{
									for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)

										best_value[intParam] = ChanSort[j, intParam];
									best_j = j;
								}
							}
							else if (Operators.CompareString(ChanSort[j, 2], best_value[2], false) > 0)
							{
								for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)

									best_value[intParam] = ChanSort[j, intParam];
								best_j = j;
							}
						}
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
						{

							ChanSort[best_j, intParam] = ChanSort[i, intParam];

							ChanSort[i, intParam] = best_value[intParam];
						}
					}

					// reinsert chansort back into memory
					var loopTo27 = intBuff;
					for (intChan = 1; intChan <= loopTo27; intChan++)
					{

						intNew = Module1.InsertChan(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], true);
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)

							Module1.ChanInfo[intNew, intParam] = ChanSort[intChan, intParam];
					}
				}
			} // which
		}

		public void mnuSortByFreqDescending_Click(object eventSender, EventArgs eventArgs)
		{
			int intNumChan;
			if (grdConvChan.Visible == true) // sort by conventional frequency, ascending
			{

				intNumChan = grdConvChan.RowCount - 1;

				if (intNumChan > 1)
				{
					// begin sorting
					string argstrWhich = "FREQ";
					string argstrDir = "DESC";
					SortIt(ref argstrWhich, ref argstrDir);
					LoadConvChanGrid();

				}
			}
			else if (grdTGID.Visible == true)
			{

				intNumChan = grdTGID.RowCount - 1;

				if (intNumChan > 1)
				{
					// begin sorting
					string argstrWhich1 = "TGID";
					string argstrDir1 = "DESC";
					SortIt(ref argstrWhich1, ref argstrDir1);
					LoadTrunkChanGrid();
				}
			}

		}

		public void mnuSortByNameAscending_Click(object eventSender, EventArgs eventArgs)
		{
			int intNumChan;
			if (grdConvChan.Visible == true) // sort by conventional frequency, ascending
			{

				intNumChan = grdConvChan.RowCount - 1;

				if (intNumChan > 1)
				{
					// begin sorting
					string argstrWhich = "CONVNAME";
					string argstrDir = "ASC";
					SortIt(ref argstrWhich, ref argstrDir);
					LoadConvChanGrid();

				}
			}
			else if (grdTGID.Visible == true)
			{

				intNumChan = grdTGID.RowCount - 1;

				if (intNumChan > 1)
				{
					// begin sorting
					string argstrWhich1 = "TGIDNAME";
					string argstrDir1 = "ASC";
					SortIt(ref argstrWhich1, ref argstrDir1);
					LoadTrunkChanGrid();
				}
			}

		}

		public void mnuSortByNameDescending_Click(object eventSender, EventArgs eventArgs)
		{
			int intNumChan;
			if (grdConvChan.Visible == true) // sort by conventional frequency, ascending
			{

				intNumChan = grdConvChan.RowCount - 1;

				if (intNumChan > 1)
				{
					// begin sorting
					string argstrWhich = "CONVNAME";
					string argstrDir = "DESC";
					SortIt(ref argstrWhich, ref argstrDir);
					LoadConvChanGrid();

				}
			}
			else if (grdTGID.Visible == true)
			{

				intNumChan = grdTGID.RowCount - 1;

				if (intNumChan > 1)
				{
					// begin sorting
					string argstrWhich1 = "TGIDNAME";
					string argstrDir1 = "DESC";
					SortIt(ref argstrWhich1, ref argstrDir1);
					LoadTrunkChanGrid();
				}
			}
		}



		public void mnuToolsChanLockout_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmLockout.Visible = true;
			My.MyProject.Forms.frmLockout.cmdRefresh_Click_1(null, new EventArgs());
		}

		public void mnuToolsControl_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 443452


							Input:
							On Error Resume Next

							 */
			My.MyProject.Forms.frmCtlSetup.Visible = true;
			My.MyProject.Forms.frmCtlSetup.Enabled = true;
			My.MyProject.Forms.frmCtlSetup.Activate();
		}

		public void mnuToolsDL_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnRmtCtlMode == true)
			{
				Interaction.MsgBox("You currently have a remote control window open. Please close this window before proceeding.");
				return;
			}
			Visible = false;
			My.MyProject.Forms.frmCommsDownload.Visible = true;
		}

		public void mnuToolsSetup_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			My.MyProject.Forms.frmRadioPref246.LoadData();
			My.MyProject.Forms.frmRadioPref246.Visible = true;
			My.MyProject.Forms.frmRadioPref246.Activate();
		}

		public void mnuToolsUL_Click(object eventSender, EventArgs eventArgs)
		{
			if (My.MyProject.Forms.Form1.optWriteMode[0].Checked)
			{
				My.MyProject.Forms.Form1.optWriteMode[1].Checked = true;
			}
			My.MyProject.Forms.Form1.Visible = true;
			Visible = false;
			if (!My.MyProject.Forms.Form1.msc.IsOpen)
			{
				My.MyProject.Forms.Form1.initForm();
				My.MyProject.Forms.Form1.LoadList();
			}
		}


		public void mnuUnlockAll_Click(object eventSender, EventArgs eventArgs)
		{
			int argintLO = 0;
			ModAllLO(ref argintLO);
		}



		private void optConvTapeOut_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(((dynamic)eventSender).Checked))
			{
				short index = optConvTapeOut.GetIndex((RadioButton)eventSender);
				if (blnBusy == true)
					return;
				int cnt;
				for (cnt = 0; cnt <= 2; cnt++)
				{
					if (optConvTapeOut[(short)cnt].Checked == true)
					{
						Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = cnt.ToString();
						cnt = 2;
					}
				}
				Module1.MarkChange();
			}
		}


		private void optEDACSIDAFS_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy)
				return;
			if (Conversions.ToBoolean(((dynamic)eventSender).Checked))
			{

				string argstrValue = Conversions.ToString(optEDACSIDAFS.Checked);
				Module1.varSite[Module1.intCurrentSys, 0, 0, 14] = Module1.MakeBinary(ref argstrValue).ToString();
				Module1.MarkChange();
			}
		}


		private void optEDACSIDDec_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy)
				return;
			if (Conversions.ToBoolean(((dynamic)eventSender).Checked))
			{

				string argstrValue = Conversions.ToString(optEDACSIDAFS.Checked);
				Module1.varSite[Module1.intCurrentSys, 0, 0, 14] = Module1.MakeBinary(ref argstrValue).ToString();
				Module1.MarkChange();
			}
		}


		private void optIDScan_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy)
				return;
			if (Conversions.ToBoolean(((dynamic)eventSender).Checked))
			{

				string argstrValue = Conversions.ToString(optIDSearch.Checked);
				Module1.varSite[Module1.intCurrentSys, 0, 0, 11] = Module1.MakeBinary(ref argstrValue).ToString();
				Module1.MarkChange();
			}
		}


		private void optIDSearch_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy)
				return;
			if (Conversions.ToBoolean(((dynamic)eventSender).Checked))
			{

				string argstrValue = Conversions.ToString(optIDSearch.Checked);
				Module1.varSite[Module1.intCurrentSys, 0, 0, 11] = Module1.MakeBinary(ref argstrValue).ToString();
				Module1.MarkChange();
			}
		}


		private void optTrnRecord_CheckedChanged(object eventSender, EventArgs eventArgs)
		{
			if (Conversions.ToBoolean(((dynamic)eventSender).Checked))
			{
				short index = optTrnRecord.GetIndex((RadioButton)eventSender);
				Module1.varSite[Module1.intCurrentSys, 0, 0, 24] = index.ToString();
				Module1.MarkChange();
			}
		}
		private short _tabTrunkSite_SelectedIndexChanged_PreviousTab = (short)tabTrunkSite.SelectedIndex;





		private void tabTrunkSite_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			switch (tabTrunkSite.SelectedIndex)
			{
				case 0: // main trunk site setup
					{
						string argDest = "TRUNKSITESETUP";
						LoadData(ref argDest);
						break;
					}
				case 1: // load trunk frequencies
					{
						string argDest1 = "TrunkFreq";
						LoadData(ref argDest1);
						break;
					}
				case 2: // apco band plan
					{
						string argDest2 = "APCOBP";
						LoadData(ref argDest2);
						break;
					}
				case 3:
					{
						string argDest3 = "REBAND";
						LoadData(ref argDest3);
						break;
					}
			}


			_tabTrunkSite_SelectedIndexChanged_PreviousTab = (short)tabTrunkSite.SelectedIndex;
		}

		private void treeSystems_AfterLabelEdit(object eventSender, NodeLabelEditEventArgs eventArgs)
		{
			bool Cancel = eventArgs.CancelEdit;
			string strNewName = eventArgs.Label;
			// This subroutine updates memory when the user edits the name of a site/group in treeview
			string strKey, intTargetNum;
			int intSiteTargetNum;
			int intGroupTargetNum;

			strKey = treeSystems.SelectedNode.Name;
			if (strKey == "Root")
			{
				// you can't do that
				treeSystems.SelectedNode.Text = Module1.RadioSetting[19];
				Interaction.MsgBox("This paramater cannot be changed.");
			}
			else if (Strings.Len(strKey) == 5)
			{
				// a system name was changed, clean it up and apply changes
				strNewName = Module1.MakeItKosher(ref strNewName);
				intTargetNum = Strings.Right(strKey, 4);
				Module1.varSite[Conversions.ToInteger(intTargetNum), 0, 0, 1] = strNewName;
				txtSiteName.Text = strNewName;
			}
			else if (Strings.Len(strKey) == 10)  // update a group name
			{
				strNewName = Module1.MakeItKosher(ref strNewName);
				intGroupTargetNum = Conversions.ToInteger(Strings.Right(strKey, 4));
				intSiteTargetNum = Conversions.ToInteger(Strings.Right(Strings.Left(strKey, 5), 4));
				Module1.varSite[intSiteTargetNum, intGroupTargetNum, 0, 1] = strNewName;
				txtTGIDGroupName.Text = strNewName;
				txtConvGroupName.Text = strNewName;
			}
			Module1.MarkChange();

			StatusBar.Items[1].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + " - " + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];
		}

		private void treeSystems_AfterSelect(object sender, TreeViewEventArgs e)
		{

			UpdateViewMode();
			if (Module1.intCurrentGroup > 0)
			{
				StatusBar.Items[1].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + " - " + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];
			}
			else
			{
				StatusBar.Items[1].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1];
			}
		}



		private void treeSystems_DragDrop(object sender, DragEventArgs e)
		{
			// Primary event when a user drops off an object
			Point pt;
			TreeNode DestinationNode;
			string strTag, strSrcSysType, strTrgSysType;
			pt = ((TreeView)sender).PointToClient(new Point(e.X, e.Y));
			DestinationNode = ((TreeView)sender).GetNodeAt(pt);
			strTag = Conversions.ToString(DestinationNode.Tag);
			intTargetSys = (int)Math.Round(Conversion.Val(Mod996.OldMid(strTag, 2, 4)));
			// validate the operation as being possible
			strSrcSysType = Module1.varSite[intDraggedSysNum, 0, 0, 3];
			strTrgSysType = Module1.varSite[intTargetSys, 0, 0, 3];
			if (strSrcSysType == "1" & strTrgSysType == "1")
			{
			}
			// Conventional move, OK
			// Perform a move operation
			else if (strSrcSysType == "1" & strTrgSysType != "1")
			{
				// cannot move a conventional group to a trunk system
				Interaction.MsgBox("You cannot move a conventional group into a trunked system", MsgBoxStyle.Critical);
				return;
			}
			else if (strTrgSysType == "1" & strSrcSysType != "1")
			{
				// cannot move a trunked site/group to a conventional system
				Interaction.MsgBox("You cannot move a trunked site/group into a conventional system.", MsgBoxStyle.Critical);
				return;
			}
			else if (intTargetSys == intDraggedSysNum)
			{
				// cannot move within the same system
				return;
			}
			else
			{
				// trunk to trunk operation, OK
			}
			if (blnDragRightClick)
			{
				ContextMenuStrip = mnuCutCopy;
				ContextMenuStrip.Show(this, pt);
				return;
			}
			Module1.intCurrentSys = intDraggedSysNum;
			Module1.intCurrentGroup = intDraggedSiteNum;
			Module1.intCurrentChannel = 0;
			blnSkipRedraw = true;
			mnuCutChannel_Click(null, null);
			Module1.intCurrentSys = intTargetSys;
			Module1.intCurrentGroup = 0;
			blnSkipRedraw = false;
			mnuPasteChannel_Click(null, null);

		}

		private void treeSystems_DragEnter(object sender, DragEventArgs e)
		{
			// User has clicked on an object an wants to drag it off somewhere
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 454912


							Input:
							On Error Resume Next

							 */
			string strKey;
			if (Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 455013


							Input:
							On Error Resume Next

							 */
			switch (e.KeyState)
			{
				case 2: // right button, bring up context menu to cut/copy/paste
					blnDragRightClick = true; // just to a normal move operation
					break;
				default:
					blnDragRightClick = false;
					break;
			}

			if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(null, treeSystems.SelectedNode.Tag, false)))
				return;
			// first get the key from the tree
			strKey = Conversions.ToString(treeSystems.SelectedNode.Tag);
			// update currently selected system in memory
			// turning view modes on/off
			if (treeSystems.Nodes.Count == 0 | Strings.Len(strKey) == 0)
			{
			}
			// nothing to do

			else if (Strings.Len(strKey) == 5)  // a system has been selected, determine if its trunked or conventional
			{
			}
			// a system cannot be moved

			else if (Strings.Len(strKey) == 10)  // A group has been selected
			{
				// is this a trunk site or an actual group?
				// set current site/groups to this one
				// find out if it belongs to a conv or trunked site and turn on appropiate view
				intDraggedSysNum = (int)Math.Round(Conversion.Val(Strings.Right(Strings.Left(strKey, 5), 4)));
				intDraggedSiteNum = (int)Math.Round(Conversion.Val(Strings.Right(strKey, 4)));
				e.Effect = DragDropEffects.Move;
			}
			else if (Module1.blnDebug) // something weird and unexpected
			{
				Interaction.MsgBox("Unknown mystery value - treesystems-Dragenter-" + strKey);

				return;
			}
		}

		private void treeSystems_ItemDrag(object sender, ItemDragEventArgs e)
		{
			DoDragDrop(e.Item, DragDropEffects.Move);

		}

		private void treeSystems_MouseClick(object sender, MouseEventArgs eventargs)
		{
			short button = (short)((int)eventargs.Button / 0x100000);
			short shift = (short)((int)ModifierKeys / 0x10000);
			return;
			// Popup menu for the object tree
			if (button != 2 | !treeSystems.Focused)
				return;
			// Call treeSystems_AfterSelect(Nothing, Nothing)
			// set the object to be operated on name

			// Exit Sub
			My.MyProject.Application.DoEvents();
			UpdateViewMode();
			if (Module1.intCurrentSys == 0 & Module1.intCurrentGroup == 0)
			{

				// determine if it is a conventional or trunked system that was selected
				mnuPopUpCon_NewSite.Enabled = false;
				mnuPopUpCon_ObjName.Text = "(No System Selected)";
			}
			else if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup == 0)
			{
				// determine if it is a conventional or trunked system that was selected
				if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "1") // conventional system, disable new site
				{
					mnuPopUpCon_NewSite.Enabled = false;
				}
				else
				{
					mnuPopUpCon_NewSite.Enabled = true;
				}
				mnuPopUpCon_ObjName.Text = " --    " + Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + "    -- ";
			}
			else if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup != 0)
			{
				// determine ifthey  it is a conventional or trunked system that was selected
				if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "1") // conventional system, disable new site
				{
					mnuPopUpCon_NewSite.Enabled = false;
				}
				else
				{
					mnuPopUpCon_NewSite.Enabled = true;
				}
				mnuPopUpCon_ObjName.Text = " --    " + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] + "    -- ";
			}

			if (eventargs.Button == MouseButtons.Right)
			{
				ContextMenuStrip = mnuPopUpCon;
			}
			if (eventargs.Button == MouseButtons.Right)
			{
				ContextMenuStrip = mnuPopUpCon;
			}
		}


		private void treeSystems_MouseDown(object eventSender, MouseEventArgs eventArgs)
		{
			short button = (short)((int)eventArgs.Button / 0x100000);
			short shift = (short)((int)ModifierKeys / 0x10000);

			// Popup menu for the object tree
			if (button != 2 | !treeSystems.Focused)
				return;
			// Call treeSystems_AfterSelect(Nothing, Nothing)
			// set the object to be operated on name

			// Exit Sub
			// UpdateViewMode()
			if (Module1.intCurrentSys == 0 & Module1.intCurrentGroup == 0)
			{

				// determine if it is a conventional or trunked system that was selected
				mnuPopUpCon_NewSite.Enabled = false;
				mnuPopUpCon_ObjName.Text = "(No System Selected)";
			}
			else if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup == 0)
			{
				// determine if it is a conventional or trunked system that was selected
				if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "1") // conventional system, disable new site
				{
					mnuPopUpCon_NewSite.Enabled = false;
				}
				else
				{
					mnuPopUpCon_NewSite.Enabled = true;
				}
				mnuPopUpCon_ObjName.Text = " --    " + Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + "    -- ";
			}
			else if (Module1.intCurrentSys != 0 & Module1.intCurrentGroup != 0)
			{
				// determine ifthey  it is a conventional or trunked system that was selected
				if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "1") // conventional system, disable new site
				{
					mnuPopUpCon_NewSite.Enabled = false;
				}
				else
				{
					mnuPopUpCon_NewSite.Enabled = true;
				}
				mnuPopUpCon_ObjName.Text = " --    " + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] + "    -- ";
			}

			if (eventArgs.Button == MouseButtons.Right)
			{
				ContextMenuStrip = mnuPopUpCon;
			}
		}
		public void ShowTreeContextMenu()
		{

		}



		private void txtConvGroupName_TextChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;

			string argstrItem = txtConvGroupName.Text;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = Module1.MakeItKosher(ref argstrItem);
			UpdateDisplayNode(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
		}



		private void txtConvGroupName_Leave(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy)
				return;
			Module1.MarkChange();
		}


		private void txtSiteName_TextChanged(object eventSender, EventArgs eventArgs)
		{

			if (blnBusy)
				return;
			string argstrItem = txtSiteName.Text;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = Module1.MakeItKosher(ref argstrItem);
			Module1.MarkChange();
			int argintGroup = 0;
			UpdateDisplayNode(ref Module1.intCurrentSys, ref argintGroup);
		}




		private void txtTGIDGroupName_TextChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;

			string argstrItem = txtTGIDGroupName.Text;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = Module1.MakeItKosher(ref argstrItem);
			UpdateDisplayNode(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
			Module1.MarkChange();
		}





		private void txtTrunkSiteName_TextChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;

			string argstrItem = txtTrunkSiteName.Text;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1] = Module1.MakeItKosher(ref argstrItem);
			UpdateDisplayNode(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
			Module1.MarkChange();
		}


		private void txtTrunkSysName_TextChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;

			string argstrItem = txtTrunkSysName.Text;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = Module1.MakeItKosher(ref argstrItem);
			txtTrunkSysName.Text = argstrItem;
			int argintGroup = 0;
			UpdateDisplayNode(ref Module1.intCurrentSys, ref argintGroup);
			Module1.MarkChange();
		}

		public void EncodeRebandGrid()
		{
			// Takes all the text from the reband grid
			// and it saves it to the rebanding variable in the current system
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 465397


							Input:
							On Error Resume Next

							 */
			if (blnBusy)
				return;

			int intRow, intCol;
			string strBuff;
			string strRow, strReband;
			strReband = null;
			{
				var withBlock = grdReband;
				if (withBlock.RowCount != 6)
					return;
				for (intRow = 0; intRow <= 5; intRow++)
				{
					strRow = "";
					// lower freq

					string arginputfreq = Conversions.ToString(grdReband[0, intRow].Value);
					strBuff = Module1.MakeItKosherFreqSilent(ref arginputfreq);
					grdReband[0, intRow].Value = arginputfreq;
					if (Conversion.Val(strBuff) > 1300d)
						strBuff = 1300.ToString();
					strBuff = (Conversion.Val(strBuff) * 10000d).ToString();
					strRow = strBuff + ",";

					// upper freq

					string arginputfreq1 = Conversions.ToString(grdReband[1, intRow].Value);
					strBuff = Module1.MakeItKosherFreqSilent(ref arginputfreq1);
					grdReband[1, intRow].Value = arginputfreq1;
					if (Conversions.ToDouble(strBuff) > 1300d)
						strBuff = 1300.ToString();
					strBuff = (Conversion.Val(strBuff) * 10000d).ToString();
					strRow = strRow + strBuff + ",";
					// step
					strBuff = Conversions.ToString(grdReband[2, intRow].Value);
					strBuff = (Conversion.Val(strBuff) * 100d).ToString();
					strRow = strRow + strBuff + ",";
					// offset
					strBuff = Conversion.Val(grdReband[3, intRow].Value).ToString();
					if (Conversion.Val(strBuff) >= -1023 & Conversion.Val(strBuff) <= 1023d)
					{
						strRow = strRow + strBuff;
					}
					else
					{
						strRow = strRow + "0";
					}
					strReband = strReband + strRow;
					if (intRow != 5)
					{
						strReband = strReband + "@";
					}
				}


			}
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 62] = strReband;
		}



		private void mnuPopUpCon_Cut_Click(object sender, EventArgs e)
		{
			mnuCutChannel_Click(this, null);
		}

		private void mnuPopUpCon_Delete_Click(object sender, EventArgs e)
		{
			mnuDeleteSystem_Click(this, null);
		}

		private void mnuPopUpCon_Paste_Click(object sender, EventArgs e)
		{
			mnuPasteChannel_Click(this, null);
		}

		private void mnuPopUpCon_Copy_Click(object sender, EventArgs e)
		{
			mnuCopyChannel_Click(this, null);
		}

		private void grdTGID_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (grdTGID.RowCount == 0)
				return;
			Module1.intCurrentChannel = grdTGID.CurrentRow.Index + 1;

		}


		private void Button1_Click(object sender, EventArgs e)
		{
			int t;
			t = 0;

		}



		private void grdConvChan_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			if (grdConvChan.RowCount > 0)
			{
				Module1.intCurrentChannel = grdConvChan.CurrentRow.Index + 1;
			}
		}



		private void chkSimpleView_CheckedChanged(object sender, EventArgs e)
		{
			// This hides various columns in the conventional grid
			// to avoid blowing the user's mind
			bool intMde;
			intMde = chkSimpleView.Checked;
			Interaction.SaveSetting("FreeSCAN", "Settings", "ConvSimple", Conversions.ToString(intMde));
			if (intMde == true)
			{
				intMde = false;
			}
			else
			{
				intMde = true;
			}
			grdConvChan_NAC.Visible = intMde;
			grdConvChan_AltTone.Visible = intMde;
			grdConvChan_AltLevel.Visible = intMde;
			grdConvChan_AltColor.Visible = intMde;
			grdConvChan_AltPattern.Visible = intMde;
			grdConvChan_VolOffset.Visible = intMde;
			grdConvChan_NumTag.Visible = intMde;
			grdConvChan_RecOut.Visible = intMde;
			grdConvChan_Step.Visible = intMde;
			// save setting

		}

		private void chkTGIDSimpleView_Click(object sender, EventArgs e)
		{
			// This hides various columns in the conventional grid
			// to avoid blowing the user's mind
			bool intMde;
			intMde = chkTGIDSimpleView.Checked;
			Interaction.SaveSetting("FreeSCAN", "Settings", "TGIDSimple", Conversions.ToString(intMde));
			if (intMde == true)
			{
				intMde = false;
			}
			else
			{
				intMde = true;
			}
			cmbTGIDAlertTone.Visible = intMde;
			cmbTGIDAlertLevel.Visible = intMde;
			grdTGID_AltColor.Visible = intMde;
			grdTGID_AltPat.Visible = intMde;
			grdTGID_VolOffset.Visible = intMde;
			grdTGID_NumTag.Visible = intMde;
			colTapeOut.Visible = intMde;
			// save setting

		}

		private void grdTrunkFreq_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			if (blnBusy == true)
				return;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 471284


							Input:
							On Error Resume Next

							 */
			string strMsg;
			DataGridViewCell objCell;
			int intParam, intRow, intChan, intBuff;
			intRow = grdTrunkFreq.CurrentCell.RowIndex + 1;
			intBuff = 0;

			objCell = grdTrunkFreq.CurrentCell;
			strMsg = Conversions.ToString(objCell.Value);
			switch (grdTrunkFreq.CurrentCell.ColumnIndex)
			{
				case 0: // freq
					objCell.Value = Module1.MakeItKosherFrequency(ref strMsg);
					break;
				case 1: // LCN
					{
						long argintPos = (long)Math.Round(Conversion.Val(strMsg));
						objCell.Value = Module1.MakePositive(ref argintPos);
						break;
					}
				case 2: // LO
					break;
				// doesnt need to be validated
				case 3: // num tag
					objCell.Value = Mod996.MakeItKosherNumTag(strMsg);
					break;
				case 4: // Vol Adj
					break;
					// validation not needed
			}
			ApplyTrunkFreq();
			objCell = null;
			// Call LoadData("TRUNKFREQ")
		}

		private void grdTrunkFreq_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
		{
			ApplyTrunkFreq();
			Module1.MarkChange();
		}

		private void cmdDeleteTrunkFreq_Click(object sender, EventArgs e)
		{
			int intCnt;
			BuildGridArray();
			if (intGridSel is Array == false)
				return;
			if (WarnDelete)
			{
				intCnt = (int)Interaction.MsgBox("Are you sure you want to delete the selected rows?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Exclamation));
				if (intCnt == 7)
					return; // user selected no
			}

			for (intCnt = Information.UBound(intGridSel); intCnt >= 0; intCnt -= 1)
				grdTrunkFreq.Rows.RemoveAt(intGridSel[intCnt]);
			ApplyTrunkFreq();
		}

		private void grdTrunkFreq_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}

		private void grdTrunkFreq_Click(object sender, EventArgs e)
		{
			if (grdTrunkFreq.RowCount > 0)
			{
				Module1.intCurrentChannel = grdTrunkFreq.CurrentCell.RowIndex + 1;
			}
		}

		private void grdTGID_Click(object sender, EventArgs e)
		{
			if (grdTGID.RowCount > 0)
			{
				Module1.intCurrentChannel = grdTGID.CurrentCell.RowIndex + 1;
			}
		}




		private void ProfileFileSaveDlg_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
		{
			string strFIlename = ProfileFileSaveDlg.FileName;

			if (string.IsNullOrEmpty(strFIlename) | strFIlename == "*.996")
				return;

			Module1.strCurrFile = strFIlename;
			string argstrFilename = strFIlename;
			SaveMyFile(ref argstrFilename);
			SetFormCaption();
		}

		private void ExportFileDlg_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
		{
			blnUserCancel = false;
		}

		private void chkTrnAGCA_CheckStateChanged(object sender, EventArgs e)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 29] = ((int)chkTrnAGCA.CheckState).ToString();
		}

		private void chkTrnAGCD_CheckStateChanged(object sender, EventArgs e)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 30] = ((int)chkTrnAGCD.CheckState).ToString();
		}

		private void txtTrnNumTag_LostFocus(object sender, EventArgs e)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 28] = Mod996.MakeItKosherNumTag(txtTrnNumTag.Text);
			txtTrnNumTag.Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 28];
		}


		private void txtCnvNumTag_LostFocus(object sender, EventArgs e)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 28] = Mod996.MakeItKosherNumTag(txtCnvNumTag.Text);
			txtCnvNumTag.Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 28];
		}

		private void chkCnvAGCA_CheckStateChanged(object sender, EventArgs e)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 29] = ((int)chkCnvAGCA.CheckState).ToString();
		}

		private void chkCnvAGCD_CheckStateChanged(object sender, EventArgs e)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 30] = ((int)chkCnvAGCD.CheckState).ToString();
		}

		private void frmSystemEditor_FormClosing(object sender, FormClosingEventArgs e)
		{
			mnuExitSaveChanges_Click(mnuExitSaveChanges, new EventArgs());

			e.Cancel = true;
		}

		private void cmbTrnAltPat_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (blnBusy == true)
				return;
			switch (cmbTrnAltPat.Text ?? "")
			{
				case "On":
					Module1.varSite[Module1.intCurrentSys, 0, 0, 52] = "0";
					break;
				case "Slow":
					Module1.varSite[Module1.intCurrentSys, 0, 0, 52] = "1";
					break;
				case "Fast":
					Module1.varSite[Module1.intCurrentSys, 0, 0, 52] = "2";
					break;

			}

			Module1.MarkChange();
		}

		private void cmbTrnAltCol_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (blnBusy)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 51] = Strings.UCase(cmbTrnAltCol.Text);
			Module1.MarkChange();
		}

		private void cmbTrnP25Wait_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (blnBusy)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 61] = cmbTrnP25Wait.Text;
			Module1.MarkChange();
		}

		private void cmbCnvP25Wait_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (blnBusy)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 31] = cmbCnvP25Wait.Text;
			Module1.MarkChange();
		}

		private void grdTGID_CurrentCellChanged(object sender, EventArgs e)
		{
			if (blnBusy)
				return;
			// Call grdTGID_CellEndEdit(Nothing, Nothing)'should this be needed?
		}


		private void grdTGID_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{


			if (blnBusy)
				return;


			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 479883


							Input:
							On Error Resume Next

							 */
			string strMsg;
			int intParam, intRow, intChan, intBuff;
			int ArrayIndex;
			BuildGridArray();
			if (intGridSel is Array == false)
				return;

			var loopTo = Information.UBound(intGridSel);
			for (ArrayIndex = 0; ArrayIndex <= loopTo; ArrayIndex++)
			{

				intRow = intGridSel[ArrayIndex] + 1;
				intBuff = 0;
				intChan = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref intRow);
				strMsg = Conversions.ToString(grdTGID[grdTGID.CurrentCell.ColumnIndex, grdTGID.CurrentCell.RowIndex].Value);

				switch (grdTGID.CurrentCell.ColumnIndex)
				{
					case 0: // display
						Module1.ChanInfo[intChan, 1] = Module1.MakeItKosher(ref strMsg);
						strMsg = Module1.ChanInfo[intChan, 1];
						break;
					case 1: // TGID
						if (strMsg == ".0")
							strMsg = "i0";
						Module1.ChanInfo[intChan, 2] = Module1.MakeItKosher(ref strMsg);
						strMsg = Module1.ChanInfo[intChan, 2];
						break;
					case 2: // L/O
						{
							string argstrValue = strMsg;
							Module1.ChanInfo[intChan, 3] = Module1.MakeBinary(ref argstrValue).ToString();
							break;
						}
					case 3: // priority
						Module1.ChanInfo[intChan, 8] = Module1.MakeBinary(ref strMsg).ToString();
						break;
					case 4: // alert tone
						Module1.ChanInfo[intChan, 4] = strMsg;
						break;
					case 5: // alert level
						Module1.ChanInfo[intChan, 5] = strMsg;
						break;
					case 6: // alert colour
						Module1.ChanInfo[intChan, 20] = Strings.UCase(strMsg);
						break;
					case 7: // alert light pattern
						switch (strMsg ?? "")
						{
							case "On":
								Module1.ChanInfo[intChan, 21] = "0";
								break;
							case "Slow":
								Module1.ChanInfo[intChan, 21] = "1";
								break;
							case "Fast":
								Module1.ChanInfo[intChan, 21] = "2";
								break;
						}

						break;

					case 8: // volume offset
						Module1.ChanInfo[intChan, 22] = strMsg;
						break;
					case 9: // audio type
						switch (strMsg ?? "")
						{
							case "All":
								Module1.ChanInfo[intChan, 6] = "0";
								break;
							case "Analog Only":
								Module1.ChanInfo[intChan, 6] = "1";
								break;
							default:
								Module1.ChanInfo[intChan, 6] = "2";
								break;
						}

						break;
					case 10: // number tag
						if (Information.IsNumeric(strMsg) == false | Strings.Len(strMsg) == 0)
						{
							Module1.ChanInfo[intChan, 19] = "NONE";
						}
						else
						{
							long argintPos = (long)Math.Round(Conversion.Val(strMsg));
							intBuff = (int)Module1.MakePositive(ref argintPos);
							if (intBuff > 999)
							{
								intBuff = 999;
							}
							Module1.ChanInfo[intChan, 19] = intBuff.ToString();
						}

						break;
					case 11: // tape out
						Module1.ChanInfo[intChan, 7] = Module1.MakeBinary(ref strMsg).ToString();
						break;
					case 12: // comment
						{
							int argChopMode = 3;
							Module1.ChanInfo[intChan, 14] = Module1.MakeItKosherSilent(ref strMsg, ref argChopMode);
							break;
						}
				}
				LoadTrunkChanGridRow(intRow - 1, intChan);
			}
			Module1.MarkChange();

		}

		private void grdConvChan_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{

			if (blnBusy == true)
				return;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 484269


							Input:
							On Error Resume Next

							 */
			string strMsg;
			int intParam, intRow, intChan, intBuff;
			int ArrayIndex;
			BuildGridArray();
			if (!(intGridSel is Array))
				return;

			var loopTo = Information.UBound(intGridSel);
			for (ArrayIndex = 0; ArrayIndex <= loopTo; ArrayIndex++)
			{

				intRow = intGridSel[ArrayIndex] + 1;
				intBuff = 0;
				intChan = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref intRow);
				strMsg = Conversions.ToString(grdConvChan[grdConvChan.CurrentCell.ColumnIndex, grdConvChan.CurrentCell.RowIndex].Value);
				switch (grdConvChan.CurrentCell.ColumnIndex)
				{
					case 0: // display
						Module1.ChanInfo[intChan, 1] = Module1.MakeItKosher(ref strMsg);
						strMsg = Module1.ChanInfo[intChan, 1];
						break;
					case 1: // TGID
						Module1.ChanInfo[intChan, 2] = Module1.MakeItKosherFrequency(ref strMsg);
						strMsg = Module1.ChanInfo[intChan, 2];
						break;
					case 2: // L/O
						Module1.ChanInfo[intChan, 5] = Module1.MakeBinary(ref strMsg).ToString();
						break;
					case 3: // ctcss tone
						Module1.ChanInfo[intChan, 9] = MakeItKosherCTCSS(ref strMsg);
						Module1.ChanInfo[intChan, 12] = "1";
						break;
					case 4: // TONE LO
						Module1.ChanInfo[intChan, 11] = Module1.MakeBinary(ref strMsg).ToString();
						break;
					case 5: // ATT
						Module1.ChanInfo[intChan, 6] = Module1.MakeBinary(ref strMsg).ToString();
						break;
					case 6: // PRI
						Module1.ChanInfo[intChan, 7] = Module1.MakeBinary(ref strMsg).ToString();
						break;
					case 7: // step size
						{
							string argintStep = (Conversion.Val(strMsg) * 100d).ToString();
							Module1.ChanInfo[intChan, 19] = Module1.RevStepLookup(ref argintStep);
							break;
						}
					case 8: // MOD MODE
						Module1.ChanInfo[intChan, 4] = Module1.MakeItKosherModMode(ref strMsg);
						break;
					case 9: // NAC
						if (Strings.UCase(strMsg) == "SEAR")
							strMsg = "SRCH";
						Module1.ChanInfo[intChan, 15] = Mod996.MakeItKosherNAC(strMsg);
						// change audio type to digital only if nac is specificied
						if (!string.IsNullOrEmpty(Module1.ChanInfo[intChan, 15]))
						{
							Module1.ChanInfo[intChan, 12] = "2";
							Module1.ChanInfo[intChan, 9] = "0";
						}

						break;
					case 10: // audio type
						switch (strMsg ?? "")
						{
							case "All":
								Module1.ChanInfo[intChan, 12] = "0";
								Module1.ChanInfo[intChan, 9] = "0";
								break;
							case "Analog Only":
								Module1.ChanInfo[intChan, 12] = "1";                   // digital only
								break;
							default:
								Module1.ChanInfo[intChan, 12] = "2";
								Module1.ChanInfo[intChan, 9] = "0";
								break;
						}

						break;

					case 11: // alert tone
						Module1.ChanInfo[intChan, 8] = strMsg;
						break;
					case 12: // alert level
						Module1.ChanInfo[intChan, 13] = strMsg;
						break;
					case 13: // alert colour
						Module1.ChanInfo[intChan, 17] = Strings.UCase(strMsg);
						break;
					case 14: // alert light pattern
						switch (strMsg ?? "")
						{
							case "On":
								Module1.ChanInfo[intChan, 18] = "0";
								break;
							case "Slow":
								Module1.ChanInfo[intChan, 18] = "1";
								break;
							case "Fast":
								Module1.ChanInfo[intChan, 18] = "2";
								break;
						}

						break;
					case 15: // volume offset
						Module1.ChanInfo[intChan, 20] = strMsg;
						break;
					case 16: // number tag
						Module1.ChanInfo[intChan, 16] = Mod996.MakeItKosherNumTag(strMsg);
						break;
					case 17: // tape out
						Module1.ChanInfo[intChan, 3] = Module1.MakeBinary(ref strMsg).ToString();
						break;
					case 18: // comment
						{
							int argChopMode = 3;
							Module1.ChanInfo[intChan, 14] = Module1.MakeItKosherSilent(ref strMsg, ref argChopMode);
							break;
						}
				}
				int argintRow = intRow - 1;
				LoadGridRow(ref argintRow, intChan);
			}
			Module1.MarkChange();

		}


		private void grdAPCO_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			// commit all settings to memory
			var strFreq = new string[16];
			var strSpacing = new string[16];
			double lngSpace;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 489819


							Input:
							On Error Resume Next

							 */
			int cnt;
			for (cnt = 0; cnt <= 15; cnt++)
			{
				string arginputfreq = Conversions.ToString(grdAPCO[1, cnt].Value);
				strFreq[cnt] = Module1.MakeItKosherFrequency(ref arginputfreq);
				grdAPCO[1, cnt].Value = arginputfreq;
				strSpacing[cnt] = Conversions.ToString(grdAPCO[2, cnt].Value);
				lngSpace = Conversion.Val(strSpacing[cnt]) / 0.125d;
				if (lngSpace >= 1d & lngSpace <= 1024d & lngSpace == Conversion.Int(lngSpace))
				{
				}
				// were ok, do nothing
				else
				{
					strSpacing[cnt] = "1.00";
				}
			}
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 30] = Strings.Join(strFreq, ",");
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 31] = Strings.Join(strSpacing, ",");
			string argDest = "APCOBP";
			LoadData(ref argDest);
			string argintMessage = "APCO Band Plan saved.";
			DispStat(ref argintMessage);
			Module1.MarkChange();
		}


		private void cmdTGIDGpsEdit_Click(object sender, EventArgs e)
		{
			Enabled = false;
			GPS.LoadGPS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6], ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7], ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8]);
			My.MyProject.Forms.frmGPS.Visible = true;
			My.MyProject.Forms.frmGPS.Activate();
		}

		private void chkTGIDGpsEnabled_CheckedChanged(object sender, EventArgs e)
		{
			if (blnBusy)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9] = ((int)chkTGIDGpsEnabled.CheckState).ToString();
		}

		private void chkCnvGrpGPS_CheckedChanged(object sender, EventArgs e)
		{
			if (blnBusy)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 9] = ((int)chkCnvGrpGPS.CheckState).ToString();
		}

		private void cmdCnvGrpGPSEdit_Click(object sender, EventArgs e)
		{
			cmdTGIDGpsEdit_Click(null, null);
		}

		private void cmbTrnSysQK_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (blnBusy)
				return;
			if (Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 492823


							Input:
							On Error Resume Next

							 */
			int intSite;
			string strQK;
			string intResponse;
			strQK = cmbTrnSysQK.Text;
			if (cmbTrnSysQK.SelectedIndex != 0)
			{
				intResponse = ((int)Interaction.MsgBox("Changing this will affect the Quick Key of all sites under this system. Do you wish to continue?", (MsgBoxStyle)((int)MsgBoxStyle.OkCancel + (int)MsgBoxStyle.Exclamation), "Change all site QKs?")).ToString();
				if (Conversions.ToDouble(intResponse) == 1d) // go ahead
				{
					for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
					{
						if (Module1.varSite[Module1.intCurrentSys, intSite, 0, 5] == "3") // this is a trunk site
						{
							Module1.varSite[Module1.intCurrentSys, intSite, 0, 2] = strQK;
						}
					}
					if (mnuShowQK.Checked)
					{
						DrawSystemTree();
					}
				}
			}
		}

		private void mnuMoveCut_Click(object sender, EventArgs e)
		{

			Module1.intCurrentSys = intDraggedSysNum;
			Module1.intCurrentGroup = intDraggedSiteNum;
			Module1.intCurrentChannel = 0;
			blnSkipRedraw = true;
			mnuCutChannel_Click(null, null);
			Module1.intCurrentSys = intTargetSys;
			Module1.intCurrentGroup = 0;
			blnSkipRedraw = false;
			mnuPasteChannel_Click(null, null);
		}

		private void mnuMoveCopy_Click(object sender, EventArgs e)
		{

			Module1.intCurrentSys = intDraggedSysNum;
			Module1.intCurrentGroup = intDraggedSiteNum;
			Module1.intCurrentChannel = 0;
			blnSkipRedraw = true;
			mnuCopyChannel_Click(null, null);
			Module1.intCurrentSys = intTargetSys;
			Module1.intCurrentGroup = 0;
			blnSkipRedraw = false;
			mnuPasteChannel_Click(null, null);
		}

		private void _cmdToolBar_3_Click(object sender, EventArgs e)
		{
			mnuFilePrint_Click(null, null);
		}



		private void chkTrnSysProtect_CheckStateChanged(object sender, EventArgs e)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 32] = ((int)chkTrnSysProtect.CheckState).ToString();
		}



		private void chkCnvSysProtect_CheckStateChanged(object sender, EventArgs e)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 32] = ((int)chkCnvSysProtect.CheckState).ToString();
		}

		private void mnuPopUpCon_Closed(object sender, ToolStripDropDownClosedEventArgs e)
		{
			ContextMenuStrip = null;
		}


		private void chkTrnPriScan_CheckStateChanged(object sender, EventArgs e)
		{
			if (blnBusy == true)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 54] = ((int)chkTrnPriScan.CheckState).ToString();
		}

		private void mnuTreeSortName_Click(object sender, EventArgs e)
		{
			// sort by name
			object ThisMenu;
			ThisMenu = mnuTreeSortName;
			if (Conversions.ToBoolean(((dynamic)ThisMenu).Checked))
				return;
			((dynamic)ThisMenu).Checked = true;
			mnuTreeSortQK.Checked = false;
			mnuTreeSortType.Checked = false;
			mnuTreeSortNone.Checked = false;
			Interaction.SaveSetting("FreeSCAN", "Settings", "SortOrder", "0"); // 0=name.1=QK,2=TYPE,3=NONE
			DrawSystemTree();
		}

		private void mnuTreeSortQK_Click(object sender, EventArgs e)
		{
			// sort by QK
			object ThisMenu;
			ThisMenu = mnuTreeSortQK;
			if (Conversions.ToBoolean(((dynamic)ThisMenu).Checked))
				return;
			((dynamic)ThisMenu).Checked = true;
			mnuTreeSortName.Checked = false;
			mnuTreeSortType.Checked = false;
			mnuTreeSortNone.Checked = false;
			Interaction.SaveSetting("FreeSCAN", "Settings", "SortOrder", "1"); // 0=name.1=QK,2=TYPE,3=NONE
			DrawSystemTree();
		}

		private void mnuTreeSortType_Click(object sender, EventArgs e)
		{
			// sort by QK
			object ThisMenu;
			ThisMenu = mnuTreeSortType;
			if (Conversions.ToBoolean(((dynamic)ThisMenu).Checked))
				return;
			((dynamic)ThisMenu).Checked = true;
			mnuTreeSortName.Checked = false;
			mnuTreeSortQK.Checked = false;
			mnuTreeSortNone.Checked = false;
			Interaction.SaveSetting("FreeSCAN", "Settings", "SortOrder", "2"); // 0=name.1=QK,2=TYPE,3=NONE
			DrawSystemTree();
		}

		private void mnuTreeSortNone_Click(object sender, EventArgs e)
		{
			// sort by QK
			object ThisMenu;
			ThisMenu = mnuTreeSortNone;
			if (Conversions.ToBoolean(((dynamic)ThisMenu).Checked))
				return;
			((dynamic)ThisMenu).Checked = true;
			mnuTreeSortName.Checked = false;
			mnuTreeSortType.Checked = false;
			mnuTreeSortQK.Checked = false;
			Interaction.SaveSetting("FreeSCAN", "Settings", "SortOrder", "3"); // 0=name.1=QK,2=TYPE,3=NONE
			DrawSystemTree();
		}
		public object GetGroupArray(int intSys, string SortMode)
		{
			object GetGroupArrayRet = default;
			// Returns an array of groups, sorted for drawing the system tree
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 499235


							Input:
							On Error Resume Next

							 */
			int j, i, intParam, best_j = default;
			var GrpOrder = new string[278, 5];  // 0=Index, 1=Name, 2=QK, 3=Type (short string MOT2)
			int intGrpIndex = 0;
			int intGrpCnt = -1;
			var best_value = new string[6];
			int intGrp;
			for (intGrp = 1; intGrp <= Module1.MaxGroups; intGrp++)
			{
				if (Module1.varSite[intSys, intGrp, 0, 5] == "1" | Module1.varSite[intSys, intGrp, 0, 5] == "2") // Normal groups
				{
					intGrpCnt += 1;
					GrpOrder[intGrpCnt, 0] = intGrp.ToString();
					GrpOrder[intGrpCnt, 1] = Module1.varSite[intSys, intGrp, 0, 1];
					GrpOrder[intGrpCnt, 2] = Module1.varSite[intSys, intGrp, 0, 2]; // qk
					if (GrpOrder[intGrpCnt, 2] == "." | string.IsNullOrEmpty(GrpOrder[intGrpCnt, 2]))
						GrpOrder[intGrpCnt, 2] = ((1 + intGrpCnt) * -1).ToString();
					GrpOrder[intGrpCnt, 3] = "ZZZ";
				}
				else if (Module1.varSite[intSys, intGrp, 0, 5] == "3")
				{
					intGrpCnt += 1;
					GrpOrder[intGrpCnt, 0] = intGrp.ToString();
					GrpOrder[intGrpCnt, 1] = Module1.varSite[intSys, intGrp, 0, 1];
					GrpOrder[intGrpCnt, 2] = Module1.varSite[intSys, intGrp, 0, 2]; // qk
					if (GrpOrder[intGrpCnt, 2] == ".")
						GrpOrder[intGrpCnt, 2] = ((1 + intGrpCnt) * -1).ToString();
					GrpOrder[intGrpCnt, 3] = Module1.SiteType[(int)Math.Round(Conversion.Val(Module1.varSite[intSys, intGrp, 0, 9])), 1];

				}
			}
			// Next, sort the array
			// Sorting algorithem
			if (SortMode != "3" & intGrpCnt > 0) // sort the grporder array
			{
				var loopTo = intGrpCnt;
				for (i = 0; i <= loopTo; i++)
				{
					for (intParam = 0; intParam <= 4; intParam++)
					{
						best_value[intParam] = GrpOrder[i, intParam];
						best_j = i;
					}
					var loopTo1 = intGrpCnt;
					for (j = i + 1; j <= loopTo1; j++)
					{
						switch (SortMode ?? "")
						{
							case "0": // name
								if (Operators.CompareString(Strings.Trim(Strings.UCase(GrpOrder[j, 1])), Strings.Trim(Strings.UCase(best_value[1])), false) < 0)
								{
									for (intParam = 0; intParam <= 4; intParam++)
										best_value[intParam] = GrpOrder[j, intParam];
									best_j = j;
								}

								break;
							case "1": // QK
								if (Conversion.Val(GrpOrder[j, 2]) < Conversion.Val(best_value[2]))
								{
									for (intParam = 0; intParam <= 4; intParam++)
										best_value[intParam] = GrpOrder[j, intParam];
									best_j = j;
								}

								break;
							case "2": // TYPE
								if (Operators.CompareString(GrpOrder[j, 3], best_value[3], false) < 0)
								{
									for (intParam = 0; intParam <= 4; intParam++)
										best_value[intParam] = GrpOrder[j, intParam];
									best_j = j;
								}

								break;
						}
					}
					for (intParam = 0; intParam <= 4; intParam++)
					{
						GrpOrder[best_j, intParam] = GrpOrder[i, intParam];
						GrpOrder[i, intParam] = best_value[intParam];
					}
				}
			}
			GrpOrder[0, 4] = intGrpCnt.ToString(); // how many groups/sites will we need?
			GetGroupArrayRet = GrpOrder;
			return GetGroupArrayRet;
		}
		public object GetSysArray(string SortMode)
		{
			object GetSysArrayRet = default;
			// returns an object showing what order the
			// systems need to be drawn in the tree in
			var SysOrder = new string[701, 5]; // 0=Index, 1=Name, 2=QK, 3=Type (short string MOT2)
			int intSysCnt, x;
			int intSysIndex = 0;
			int intGroup;
			string Sys1Name, Sys2Name;
			int j, i, intParam, best_j = default;
			var best_value = new string[6];
			intSysCnt = -1;
			for (x = 1; x <= Module1.MaxSystems; x++)
			{
				if (!string.IsNullOrEmpty(Module1.varSite[x, 0, 0, 3]))
				{
					// build the array for sorting
					intSysCnt += 1;
					SysOrder[intSysCnt, 0] = x.ToString();
					SysOrder[intSysCnt, 1] = Module1.varSite[x, 0, 0, 1]; // name
					if (Module1.varSite[x, 0, 0, 3] == "1")
					{
						SysOrder[intSysCnt, 2] = Module1.varSite[x, 0, 0, 4]; // conventional system qk
					}
					else
					{
						// for trunked system, grab the lowest available site QK
						SysOrder[intSysCnt, 2] = "100";
						for (intGroup = 1; intGroup <= Module1.MaxGroups; intGroup++)
						{
							if (Module1.varSite[x, intGroup, 0, 5] == "3")
							{
								if (Conversion.Val(Module1.varSite[x, intGroup, 0, 2]) < Conversion.Val(SysOrder[intSysCnt, 2]) & Module1.varSite[x, intGroup, 0, 2] != ".")
								{

									SysOrder[intSysCnt, 2] = Module1.varSite[x, intGroup, 0, 2];
								}
							}
						}
						if (SysOrder[intSysCnt, 2] == "0")
							SysOrder[intSysCnt, 2] = "-1";
					}
					SysOrder[intSysCnt, 3] = Module1.SysType[(int)Math.Round(Conversion.Val(Module1.varSite[x, 0, 0, 3])), 1]; // type
				}
			}

			// Sorting algorithem
			if (SortMode != "3" & intSysCnt > 0) // sort the sysorder array
			{
				var loopTo = intSysCnt;
				for (i = 0; i <= loopTo; i++)
				{
					for (intParam = 0; intParam <= 3; intParam++)
					{
						best_value[intParam] = SysOrder[i, intParam];
						best_j = i;
					}
					var loopTo1 = intSysCnt;
					for (j = i + 1; j <= loopTo1; j++)
					{
						switch (SortMode ?? "") // name
						{
							case "0":
								Sys1Name = Strings.Trim(Strings.UCase(SysOrder[j, 1]));
								Sys2Name = Strings.Trim(Strings.UCase(best_value[1]));
								if (Operators.CompareString(Sys1Name, Sys2Name, false) < 0)
								{
									for (intParam = 0; intParam <= 3; intParam++)
										best_value[intParam] = SysOrder[j, intParam];
									best_j = j;
								} // QK

								break;
							case "1":
								if (Conversion.Val(SysOrder[j, 2]) < Conversion.Val(best_value[2]))
								{
									for (intParam = 0; intParam <= 3; intParam++)
										best_value[intParam] = SysOrder[j, intParam];
									best_j = j;
								} // TYPE

								break;
							case "2":
								if (Operators.CompareString(SysOrder[j, 3], best_value[3], false) < 0)
								{
									for (intParam = 0; intParam <= 3; intParam++)
										best_value[intParam] = SysOrder[j, intParam];
									best_j = j;
								}

								break;
						}
					}
					for (intParam = 0; intParam <= 3; intParam++)
					{
						SysOrder[best_j, intParam] = SysOrder[i, intParam];
						SysOrder[i, intParam] = best_value[intParam];
					}
				}
			}
			SysOrder[0, 4] = intSysCnt.ToString();
			GetSysArrayRet = SysOrder;
			return GetSysArrayRet;

		}

		private void mnuHighlightTrunkSys_Click(object sender, EventArgs e)
		{
			{
				var withBlock = mnuHighlightTrunkSys;
				if (withBlock.Checked == false)
				{
					withBlock.Checked = true;
				}
				else
				{
					withBlock.Checked = false;
				}
				Interaction.SaveSetting("FreeSCAN", "Settings", "mnuHighlightTrunkSys", ((int)withBlock.CheckState).ToString());
			}
			DrawSystemTree();
		}

		private void BandplanToolStripMenuItem_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.frmBandPlan.LoadGrid();
			My.MyProject.Forms.frmBandPlan.Visible = true;
		}

		private void frmSystemEditor_Click(object sender, EventArgs e)
		{
			if (My.MyProject.Forms.frmSplash.Visible)
			{
				My.MyProject.Forms.frmSplash.Visible = false;
			}
		}

		private void grdReband_CellValueChanged(object sender, DataGridViewCellEventArgs e)
		{
			EncodeRebandGrid();
		}

		private void cmbSiteState_SelectedIndexChanged(object sender, EventArgs e)
		{
			// State changed
			if (blnBusy)
				return;
			Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 32] = cmbSiteState.SelectedIndex.ToString();
			Module1.MarkChange();
		}

		private void cmbConvState_SelectedIndexChanged(object sender, EventArgs e)
		{
			// State changed
			if (blnBusy)
				return;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 33] = cmbConvState.SelectedIndex.ToString();
			Module1.MarkChange();
		}


		private void NewSystemToolStripMenuItem_Click(object sender, EventArgs e)
		{
			mnuCreateNewSystem_Click();
		}

		private void NewSiteToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (NewSiteToolStripButton2.Enabled)
			{
				CreateNewSite();
			}
			else
			{
				Interaction.MsgBox("Unable to create a new site. You may be attempting to add a site to a conventional system.");
			}
		}

		private void NewGroupToolStripMenuItem_Click(object sender, EventArgs e)
		{
			mnuCreateGroup_Click();
		}

		private void InsertChannelToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (grdTGID.Visible)
			{
				cmdNewTGID_Click(null, null);
			}
			else if (grdConvChan.Visible)
			{
				cmdNewConvChannel_Click(null, null);
			}
			else if (grdTrunkFreq.Visible)
			{
				cmdNewTrunkFreq_Click(null, null);
			}
			else
			{
				Interaction.MsgBox("Please select a group before trying to insert a channel.");
			}
		}

		private void DeleteChannelToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (grdTGID.Visible)
			{
				cmdDelTGID_Click(null, null);
			}
			else if (grdConvChan.Visible)
			{
				cmdDeleteConvChan_Click(null, null);
			}
			else if (grdTrunkFreq.Visible)
			{
				cmdDeleteTrunkFreq_Click(null, null);
			}
			else
			{
				Interaction.MsgBox("Please select a group before trying to insert a channel.");
			}
		}



		private void PreferencesToolStripMenuItem_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.frmFSSetup.LoadData();
			My.MyProject.Forms.frmFSSetup.Visible = true;
		}

		private void txtP25NacSearch_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar ?? new char[0].ToString() == Constants.vbCr)
			{
				txtTrnNumTag.SelectNextControl(txtTrnNumTag, true, false, false, false);
			}
		}

		private void txtP25NacSearch_LostFocus(object sender, EventArgs e)
		{
			// Validate the data and exit
			// For P25 Nac search, valid for P25 One Freq Trunk systems only
			string sP25 = txtP25NacSearch.Text;
			sP25 = Strings.UCase(sP25);
			if ((sP25 ?? "") != (Module1.varSite[Module1.intCurrentSys, 0, 0, 53] ?? ""))
			{
				Module1.MarkChange();
			}
			bool argToInteger = false;
			bool argToInteger1 = false;
			if (sP25 == "SRCH")
			{
				Module1.varSite[Module1.intCurrentSys, 0, 0, 53] = sP25;
			}

			else if (sP25 == "0" | sP25 == "000")
			{
				Module1.varSite[Module1.intCurrentSys, 0, 0, 53] = sP25;
			}

			else if (string.IsNullOrEmpty(sP25))
			{
				Module1.varSite[Module1.intCurrentSys, 0, 0, 53] = "SRCH";
			}

			else if (Module1.HexToDec(ref sP25, ToInteger: ref argToInteger) == 0) // BAD USER!
			{
				sP25 = "SRCH";
				Module1.varSite[Module1.intCurrentSys, 0, 0, 53] = sP25;
				Interaction.MsgBox("Invalid input. Enter P25 search option in hex (from 0-FFF) or enter SRCH.", Constants.vbCritical);
			}

			else if (Module1.HexToDec(ref sP25, ToInteger: ref argToInteger1) > 4095)
			{
				Interaction.MsgBox("Invalid input. Enter P25 search option in hex (from 0-FFF) or enter SRCH.", Constants.vbCritical);
				sP25 = "SRCH";
				Module1.varSite[Module1.intCurrentSys, 0, 0, 53] = sP25;
			}
			else
			{

				Module1.varSite[Module1.intCurrentSys, 0, 0, 53] = Mod996.MakeItKosherNAC(sP25);
			}
			txtP25NacSearch.Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 53];
		}




		private void PrintToolStripButton_Click(object sender, EventArgs e)
		{
			mnuFilePrint_Click(mnuFilePrint, new EventArgs());
		}



		private void NewToolStripButton1_Click(object sender, EventArgs e)
		{
			mnuFileNew_Click(mnuFileNew, new EventArgs());
		}

		private void OpenToolStripButton1_Click(object sender, EventArgs e)
		{
			mnuFileOpen_Click(mnuFileOpen, new EventArgs());
		}

		private void SaveToolStripButton1_Click(object sender, EventArgs e)
		{
			mnuFileSave_Click(mnuFileSave, new EventArgs());
		}

		private void PrintToolStripButton1_Click(object sender, EventArgs e)
		{
			mnuFilePrint_Click(mnuFilePrint, new EventArgs());
		}

		private void UploadScannerToolStripButton4_Click(object sender, EventArgs e)
		{
			mnuToolsUL_Click(null, null);
		}



		private void CopyToolStripButton1_Click(object sender, EventArgs e)
		{
			mnuCopyChannel_Click(null, null);
		}

		private void CutToolStripButton1_Click(object sender, EventArgs e)
		{
			mnuCutChannel_Click(null, null);
		}

		private void DownloadScannerToolStripButton5_Click(object sender, EventArgs e)
		{
			mnuToolsDL_Click(null, null);
		}

		private void ControlScannerToolStripButton6_Click(object sender, EventArgs e)
		{
			mnuToolsControl_Click(null, null);
		}


		private void NewSysToolStripButton1_Click(object sender, EventArgs e)
		{
			mnuCreateNewSystem_Click();
		}

		private void NewSiteToolStripButton2_Click(object sender, EventArgs e)
		{
			CreateNewSite();
		}

		private void NewGroupToolStripButton3_Click(object sender, EventArgs e)
		{
			mnuCreateGroup_Click();
		}

		private void PasteToolStripButton1_Click(object sender, EventArgs e)
		{
			mnuPasteChannel_Click(null, null);
		}

		private void mnuEditSelectAll_Click(object sender, EventArgs e)
		{
			// Selects all in a grid
			DataGridView VisGrid;
			if (grdConvChan.Visible)
			{
				VisGrid = grdConvChan;
			}
			else if (grdTrunkFreq.Visible)
			{
				VisGrid = grdTrunkFreq;
			}
			else if (grdTGID.Visible)
			{
				VisGrid = grdTGID;
			}
			else
			{
				string argintMessage = "Nothing to select";
				DispStat(ref argintMessage);
				return;
			}

			VisGrid.SelectAll();
		}

		private void LetsDoItToolStripMenuItem_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.frmGPSSummary.Visible = true;
			My.MyProject.Forms.frmGPSSummary.ReadyForm();
			My.MyProject.Forms.frmGPSSummary.Focus();
		}

		private void SplitContainer1_SplitterMoved(object sender, SplitterEventArgs e)
		{

			if (Visible)
			{
				Interaction.SaveSetting("FreeSCAN", "Settings", "PanelWidth", Conversion.Str(SplitContainer1.SplitterDistance));
			}
		}
	}
}