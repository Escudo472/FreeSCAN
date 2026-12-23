using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmOptimizer : Form
	{
		private bool blnAutoMode;
		public void GenStats()
		{
			// this generates the statistics seen in the automatic optimizer screen
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 280


							Input:
							On Error Resume Next

							 */
			Cursor = Cursors.WaitCursor;
			int intChan, intCnt;
			string strBuff;
			string strDir;
			int intTGID;
			var dblLastFreq = default(double);
			int intDirChg = default, intFreqCnt = default;
			double dblFreq;
			string strBuff1;
			int intSys, intSite;
			int intSysCnt;
			var shpStat = new Label[4];
			shpStat[0] = _shpStat_0;
			shpStat[1] = _shpStat_1;
			shpStat[2] = _shpStat_2;
			shpStat[3] = _shpStat_3;
			for (intCnt = 0; intCnt <= 3; intCnt++)
				shpStat[intCnt].BackColor = Color.Beige;
			// *******************************count how many duplicate frequencies there are

			intCnt = GetDupeCount();
			lblDupFreq.Text = intCnt + " duplicate frequencies are present.";
			if (intCnt < 15) // green
			{

				shpStat[0].BackColor = Color.SpringGreen;
			}
			else if (intCnt < 50)  // yel
			{

				shpStat[0].BackColor = Color.Yellow;
			}
			else // red
			{

				shpStat[0].BackColor = Color.Red;
			}
			Application.DoEvents();
			// *******************************determine sorting efficient
			intCnt = 0;
			// this is done by measure the sorting efficiency in main memory
			strDir = "U";
			var loopTo = Module1.MaxChan;
			for (intChan = 1; intChan <= loopTo; intChan++)
			{
				// is this a conventional frequency?
				if (!string.IsNullOrEmpty(Module1.ChanInfo[intChan, 9]) & Strings.InStr(Module1.ChanInfo[intChan, 2], ".") != 0)
				{
					// compare to last frequency, bigger or smaller
					dblFreq = Conversion.Val(Module1.ChanInfo[intChan, 2]);
					intFreqCnt = intFreqCnt + 1;
					if (dblFreq > dblLastFreq)
					{
						if (strDir == "D") // we changed direction since last time, so this is inefficient
						{
							strDir = "U";
							intDirChg = intDirChg + 1;
						}
					}
					else if (dblFreq < dblLastFreq & Conversion.Val(Module1.ChanInfo[intChan, 2]) != 0d)
					{
						// frequency is less then previous
						if (strDir == "U") // changed direction, how inefficient
						{
							strDir = "D";
							intDirChg = intDirChg + 1;
						}
					}
					dblLastFreq = dblFreq;
				}
			}
			// calculate efficiency
			if (intFreqCnt > 0)
			{
				strBuff = (intDirChg / (double)intFreqCnt).ToString();
				strBuff = ((Conversions.ToDouble(strBuff) * 100d - 100d) * -1).ToString();
				strBuff1 = "Frequencies are sorted at " + Conversion.Str(Conversion.Int(Conversions.ToDouble(strBuff))) + "% efficiency";
				// choose a colour
				if (Conversions.ToDouble(strBuff) > 88d) // acceptabile efficiency, green
				{
					shpStat[1].BackColor = Color.SpringGreen;
				}
				else if (Conversions.ToDouble(strBuff) > 75d)  // mediocre efficient, yellow
				{
					shpStat[1].BackColor = Color.Yellow;
				}
				else // highly inefficient, red
				{
					shpStat[1].BackColor = Color.Red;
				}
			}
			else
			{
				strBuff1 = "No conventional frequencies are present.";

				shpStat[1].BackColor = Color.SpringGreen;
			}
			lblFreqSort.Text = strBuff1;
			// ********************************caculate long hold times
			intCnt = 0;
			strBuff = "";
			strBuff1 = "";
			intSysCnt = 0;
			// go through every system and site and assess the hold time
			for (intSys = 1; intSys <= Module1.MaxSystems; intSys++)
			{
				// what kind of system is this?
				if (Module1.varSite[intSys, 0, 0, 3] == "1") // conventional system
				{
					intSysCnt = intSysCnt + 1;
					if (Conversion.Val(Module1.varSite[intSys, 0, 0, 5]) > 0d) // hold time larger then 0, inefficient
					{
						intCnt = intCnt + 1;
					}
				}
				else if (Conversion.Val(Module1.varSite[intSys, 0, 0, 3]) > 1d)  // trunked system
				{
					// go through every bloody site and check the hold time
					for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
					{
						if (Conversion.Val(Module1.varSite[intSys, intSite, 0, 5]) == Conversions.ToDouble("3")) // is this a site?
						{
							intSysCnt = intSysCnt + 1;
							if (Conversion.Val(Module1.varSite[intSys, intSite, 0, 4]) > 2d) // is the hold time long?
							{
								intCnt = intCnt + 1;
							}
						}
					}
				}
			}
			// how many sites/systems are inefficient?
			lblHoldTime.Text = intCnt + " inefficient systems && sites found.";
			if (intCnt < 3) // green
			{
				shpStat[2].BackColor = Color.SpringGreen;
			}
			else if (intCnt < 6)  // yel
			{
				shpStat[2].BackColor = Color.Yellow;
			}
			else // red
			{
				shpStat[2].BackColor = Color.Red;
			}


			// ********************detect invalid TGIDs
			intCnt = 0;
			// setup grid
			{
				var withBlock = My.MyProject.Forms.frmViewInvalids.grdChan;
				withBlock.Rows.Clear();

				withBlock.RowCount = 1;

				var loopTo1 = Module1.MaxChan;
				for (intChan = 1; intChan <= loopTo1; intChan++)
				{
					strBuff = "";
					if (!string.IsNullOrEmpty(Module1.ChanInfo[intChan, 10])) // is this a channel?
					{
						// is this a valid TGID?

						if (Module1.IsValidChan(ref Module1.ChanInfo[intChan, 2]) == false)
						{
							intCnt = intCnt + 1;
							// add it to the grd
							withBlock.RowCount = withBlock.RowCount + 1;
							int argintIndex = intChan;
							Mod996.GetOwner(ref argintIndex);
							SetGrid(withBlock.RowCount - 1, 0, Module1.varSite[Module1.lngChanSys, 0, 0, 1]); // system name
							SetGrid(withBlock.RowCount - 1, 1, Module1.varSite[Module1.lngChanSys, Module1.lngChanGroup, 0, 1]); // group name
							SetGrid(withBlock.RowCount - 1, 2, Module1.ChanInfo[intChan, 1]); // channel name
							SetGrid(withBlock.RowCount - 1, 3, Module1.ChanInfo[intChan, 2]); // frequency or tgid or whatever
						}
					}
				}
			}
			if (intCnt < 5) // green
			{
				shpStat[3].BackColor = Color.SpringGreen;
			}
			else if (intCnt < 15)  // yel
			{
				shpStat[3].BackColor = Color.Yellow;
			}
			else // red
			{
				shpStat[3].BackColor = Color.Red;
			}
			lblTGID.Text = intCnt + " invalid channels found.";
			Cursor = Cursors.Default;
		}

		public void SetGrid(int intRow, int intCol, string sData)
		{
			My.MyProject.Forms.frmViewInvalids.grdChan[intCol, intRow].Value = sData;
		}
		public bool ReturnBadTGID(ref int intChan)
		{
			bool ReturnBadTGIDRet = default;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 8262


							Input:
							On Error Resume Next

							 */
			int intCnt, intChr;
			string strBuff;

			if (string.IsNullOrEmpty(Module1.ChanInfo[intChan, 9]) & !string.IsNullOrEmpty(Module1.ChanInfo[intChan, 10])) // is this a TGID?
			{
				// is this a valid TGID?

				if (Conversion.Val(Module1.ChanInfo[intChan, 2]) < 1d) // zero, negative, empty or non numeric TGID
				{

					ReturnBadTGIDRet = true;
				}
				else
				{
					// is there an invalid char in the TGID


				}
			}

			return ReturnBadTGIDRet;
		}
		public int GetDupeCount()
		{
			int GetDupeCountRet = default;
			// finds duplicate frequencies
			int lngCnt, lngCnt1;
			string strBuff;
			int j, lngNumChan = default, i, intParam;
			var blnFound = default(bool);
			float sngBuff, sngBuff1;
			int intIndexCnt = default, intDupes;
			var strGroup = new string[278];
			int intGroupCnt, intCnt;
			if (Module1.blnDebug == false)
				;
			// count number of channels that need to be done
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 9403


							Input:
							On Error Resume Next

							 */
			var loopTo = Module1.MaxChan;
			for (lngCnt = 1; lngCnt <= loopTo; lngCnt++)
			{
				if (!string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 9]))
				{
					lngNumChan = lngNumChan + 1;
				}
			}
			if (lngNumChan < 1)
			{

				GetDupeCountRet = 0;
				return GetDupeCountRet;
			}
			Module1.ChanShadow = new string[lngNumChan + 1, 32];
			Module1.ChanDup = new int[lngNumChan + 1];
			// Copy all the channels we are interested in into the buffer
			intDupes = 0;
			var loopTo1 = Module1.MaxChan;
			for (lngCnt = 1; lngCnt <= loopTo1; lngCnt++)
			{
				if (!string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 9]))
				{
					// Copy channel to buffer, add origanol as index
					intDupes = intDupes + 1;
					Module1.ChanShadow[intDupes, 2] = Conversion.Val(Module1.ChanInfo[lngCnt, 2]).ToString();
					Module1.ChanShadow[intDupes, 1] = lngCnt.ToString(); // store origanol position
					Module1.ChanShadow[intDupes, 9] = Module1.ChanInfo[lngCnt, 9]; // save tone
				}
			}
			intDupes = 0;

			// Next, sort the array
			// sort channel by frequency, ascending
			var best_value = new string[10];
			float best_j;
			var loopTo2 = lngNumChan - 1;
			for (i = 1; i <= loopTo2; i++)
			{

				best_value[1] = Module1.ChanShadow[i, 1];

				best_value[2] = Module1.ChanShadow[i, 2];

				best_value[9] = Module1.ChanShadow[i, 9];
				best_j = i;
				var loopTo3 = lngNumChan;
				for (j = i + 1; j <= loopTo3; j++)
				{

					if (Conversion.Val(Module1.ChanShadow[j, 2]) < Conversion.Val(best_value[2]))
					{

						best_value[1] = Module1.ChanShadow[j, 1];

						best_value[2] = Module1.ChanShadow[j, 2];

						best_value[9] = Module1.ChanShadow[j, 9];
						best_j = j;
					}
				}
				Module1.ChanShadow[(int)Math.Round(best_j), 9] = Module1.ChanShadow[i, 9];
				Module1.ChanShadow[(int)Math.Round(best_j), 2] = Module1.ChanShadow[i, 2];
				Module1.ChanShadow[(int)Math.Round(best_j), 1] = Module1.ChanShadow[i, 1];

				Module1.ChanShadow[i, 2] = best_value[2];

				Module1.ChanShadow[i, 1] = best_value[1];

				Module1.ChanShadow[i, 9] = best_value[9];
			}

			// Finally, begin building an index of channels that are dupicated
			var loopTo4 = lngNumChan - 1;
			for (lngCnt = 1; lngCnt <= loopTo4; lngCnt++) // last channel will be skipped, if its a dup then too bad
			{
				sngBuff = (float)Conversion.Val(Module1.ChanShadow[lngCnt, 2]);
				sngBuff1 = (float)Conversion.Val(Module1.ChanShadow[lngCnt + 1, 2]);
				if (sngBuff == sngBuff1 & (Module1.ChanShadow[lngCnt, 9] ?? "") == (Module1.ChanShadow[lngCnt + 1, 9] ?? ""))
				{
					// a duplicate frequency and PL tone is found
					// add the current to the index
					intIndexCnt = intIndexCnt + 1;
					Module1.ChanDup[intIndexCnt] = Conversions.ToInteger(Module1.ChanShadow[lngCnt, 1]);
					blnFound = true; // mark this as a known duplicate
					intDupes = intDupes + 1;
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

			GetDupeCountRet = intDupes;
			return GetDupeCountRet;
		}



		private void cmdAutoSort_Click(object eventSender, EventArgs eventArgs)
		{
			// sort everyconventional channel in memory'somehow
			// ummm
			// store all trunked freqs in temporary array
			// sort all conventioanl
			// move tgids back to the end
			Cursor = Cursors.WaitCursor;
			Module1.blnChgSaved = false;
			int intTGIDcnt, intChan, intCnt;
			string strBuff = null;
			var strTempChan = new string[2, 2];
			int intParam;
			var intTmpChan = default(int);
			strTempChan = new string[Module1.MaxChan + 1, 31];
			int i, intBuff;
			int j, intNew;
			var ChanSort = new string[2, 2];
			ChanSort = new string[Module1.MaxChan + 1, 31];
			var best_value = new string[31];
			var best_j = default(int);
			var Sanity = default(double);
			intCnt = 0;
			var loopTo = Module1.MaxChan;
			for (intChan = 1; intChan <= loopTo; intChan++)
			{

				if (string.IsNullOrEmpty(Module1.ChanInfo[intChan, 9]) & !string.IsNullOrEmpty(Module1.ChanInfo[intChan, 10]) & Strings.InStr(Module1.ChanInfo[intChan, 2], ".") == 0) // is this a TGID?
				{
					// move it on over

					intTmpChan = intTmpChan + 1;
					for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
					{

						strTempChan[intTmpChan, intParam] = Module1.ChanInfo[intChan, intParam];
						Module1.ChanInfo[intChan, intParam] = null;
					}
				}
			}
			// next, sort the entire chaninfo array by frequency

			intTGIDcnt = intTmpChan;
			intBuff = 0;

			// Dump the info from chaninfo to chandata so its nice and linear
			var loopTo1 = Module1.MaxChan;
			for (intChan = 1; intChan <= loopTo1; intChan++)
			{
				if (!string.IsNullOrEmpty(Module1.ChanInfo[intChan, 10]) | !string.IsNullOrEmpty(Module1.ChanInfo[intChan, 10]))
				{
					intBuff = intBuff + 1;
					for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
					{
						ChanSort[intBuff, intParam] = Module1.ChanInfo[intChan, intParam];
						// wipe out the old info, while at it
						Module1.ChanInfo[intChan, intParam] = null;
					}
					ChanSort[intBuff, 2] = Strings.Trim(ChanSort[intBuff, 2]);
				}
			}
			// sort channel by frequency, ascending
			var loopTo2 = intBuff - 1;
			for (i = 1; i <= loopTo2; i++)
			{
				for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
				{
					best_value[intParam] = ChanSort[i, intParam];
					best_j = i;
				}
				var loopTo3 = intBuff;
				for (j = i + 1; j <= loopTo3; j++)
				{
					if (Conversion.Val(ChanSort[j, 2]) < Conversion.Val(best_value[2]))
					{
						// Console.WriteLine(Val(ChanSort(j, 2)) & " < " & Val(best_value(2)))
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
			intNew = 0;
			// reinsert chansort back into memory
			Module1.ChanInfo = null;
			Module1.ChanInfo = new string[Module1.MaxChan + 1, 31];
			var loopTo4 = intBuff;
			for (intChan = 1; intChan <= loopTo4; intChan++)
			{
				if (Conversion.Val(ChanSort[intChan, 2]) >= Sanity)
				{
					Sanity = Conversion.Val(ChanSort[intChan, 2]);
				}
				else
				{
					Console.WriteLine(Sanity + "   -  " + Conversion.Val(ChanSort[intChan, 2]));
				}
			}
			var loopTo5 = intBuff;
			for (intChan = 1; intChan <= loopTo5; intChan++)
			{
				intNew = intNew + 1;
				for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
					Module1.ChanInfo[intNew, intParam] = ChanSort[intChan, intParam];
			}
			// reinsert trunked channels back into memory
			var loopTo6 = intTGIDcnt;
			for (intChan = 1; intChan <= loopTo6; intChan++)
			{
				intNew = intNew + 1;
				for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
					Module1.ChanInfo[intNew, intParam] = strTempChan[intChan, intParam];
			}
			ChanSort = null;
			strTempChan = null;
			if (blnAutoMode != true)
			{
				GenStats();
				My.MyProject.Forms.lblSiteNote.UpdateViewMode();
			}
			Activate();
		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			FormShutDown();
		}

		private void cmdHoldTimeReset_Click(object eventSender, EventArgs eventArgs)
		{
			Module1.blnChgSaved = false;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 19543


							Input:
							On Error Resume Next

							 */
			int intSys, intSite;
			string strBuff;
			for (intSys = 1; intSys <= Module1.MaxSystems; intSys++)
			{
				// what kind of system is this?
				if (Module1.varSite[intSys, 0, 0, 3] == "1") // conventional system
				{
					Module1.varSite[intSys, 0, 0, 5] = "0"; // hold time  0, efficient
				}
				else if (Conversion.Val(Module1.varSite[intSys, 0, 0, 3]) > 1d)  // trunked system
				{
					// go through every bloody site and check the hold time
					for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
					{
						if (Conversion.Val(Module1.varSite[intSys, intSite, 0, 5]) == Conversions.ToDouble("3")) // is this a site?
						{
							if (Conversion.Val(Module1.varSite[intSys, intSite, 0, 4]) > 2d) // is the hold time long?
							{
								Module1.varSite[intSys, intSite, 0, 4] = "2";
							}
						}
					}
				}
			}
			if (blnAutoMode != true)
			{
				GenStats();
				My.MyProject.Forms.lblSiteNote.UpdateViewMode();
				Activate();
			}
		}

		private void cmdOpenDup_Click(object eventSender, EventArgs eventArgs)
		{
			string argstrMode = "GLOBAL";
			string argstrType = "CONV";
			My.MyProject.Forms.lblSiteNote.FindDupe(ref argstrMode, ref argstrType);

		}

		private void cmdRefresh_Click(object eventSender, EventArgs eventArgs)
		{
			GenStats();
		}

		private void cmdRemTGID_Click(object eventSender, EventArgs eventArgs)
		{
			Module1.blnChgSaved = false;
			// removes invalid channels
			int intParam, intChan;
			string strBuff;
			var loopTo = Module1.MaxChan;
			for (intChan = 1; intChan <= loopTo; intChan++)
			{
				strBuff = "";
				if (!string.IsNullOrEmpty(Module1.ChanInfo[intChan, 10])) // is this a channel?
				{
					// is this a valid channel?

					if (Module1.IsValidChan(ref Module1.ChanInfo[intChan, 2]) == false)
					{
						// Nuke it
						for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
							Module1.ChanInfo[intChan, intParam] = "";
					}
				}
			}
			if (blnAutoMode != true)
			{
				GenStats();
				My.MyProject.Forms.lblSiteNote.UpdateViewMode();
			}
			Activate();
		}

		private void cmdViewBadChan_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmViewInvalids.Visible = true;
		}

		// UPGRADE_NOTE: Form_Terminate was upgraded to Form_Terminate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		// UPGRADE_WARNING: frmOptimizer event Form.Terminate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void Form_Terminate_Renamed()
		{
			FormShutDown();
		}

		public void FormShutDown()
		{
			Visible = false;
			My.MyProject.Forms.frmViewInvalids.Visible = false;
		}

		private void frmOptimizer_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			FormShutDown();
		}
	}
}