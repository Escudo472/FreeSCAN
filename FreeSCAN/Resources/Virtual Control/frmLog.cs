using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using NAudio;
using NAudio.Wave;

namespace FreeSCAN
{
	internal partial class frmLog : Form
	{
		public string[,] RadioID = new string[2, 8];
		public string[] sPList;
		private const int MaxSearchResult = 2000;
		private bool bAbortPlayback = true;
		private bool bSkipPlayFile;
		private string sFileHeader = "FSLOG0000001-53157bb5d92b819b4cb046798971c50b";
		public string sIsolationDir = @"\Isolated";
		private string sLogFileName = null; // file name and path of last log file saved by user
		private string sLogFileDir = Interaction.GetSetting("FreeSCAN", "Settings", "LogFileDir", null); // default directory for auto save log files
		public string sDefaultCaption = "Log Viewer ";
		private bool bLoadLogThreadBusy = false;
		private string sPlayBackCmd = "";
		private IWavePlayer waveoutDevice = new WaveOut();
		private WaveStream mainOutputStream;
		private WaveChannel32 volumeStream;

		public void DrawDisplayLog()
		{
			// updates the grid
			// is there anything to draw at all
			if (Module1.intLogPos > 0)
			{
				int argintRow = Module1.intLogPos;
				DrawGridRow(ref argintRow);
			}
		}

		public void DrawGridRow(ref int intRow)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 1417


							Input:
							On Error Resume Next

							 */
			string strChan, strSys, strBuff, strGroup, strTone = default;
			string strHuh, strFreq, strTime, strDur, strNAC;
			int lngSysKey;
			int iNumHits = 0;
			int iRow = 0;
			int lngNodeCount, lngGrpKey, lngChnKey, lngCnt, iMaxRow;
			long lAvgRSSI = 0L;
			bool blnObj;
			bool bNewChan;
			bool blnTrunk;
			int lngSumSysKey, toneidx;
			TimeSpan dteStartTime;
			TimeSpan dteRunTime;
			DateTime dteAcuTime;
			string sUID, sRecName;
			strNAC = null;
			strBuff = Module1.strRecLog[intRow, 1];
			if (Information.IsNumeric(strBuff) == true & Strings.Len(strBuff) == 8) // convert to MHZ
			{

				if (My.MyProject.Forms.frmCtlSetup.BaseStation(ref Module1.strMDL) == false & Strings.InStr(strBuff, ".") == 0)
				{
					strBuff = (Conversion.Val(strBuff) / 10000d).ToString();
				}

				double argdblFreq = Conversion.Val(strBuff);
				strBuff = Module1.FormatFreq(ref argdblFreq);
				Module1.strRecLog[intRow, 1] = strBuff;
			}

			if (Strings.InStr(Module1.strRecLog[intRow, 1], ".") != 0) // convetional system
			{
				blnTrunk = false;
			}
			else
			{
				blnTrunk = true;
			}

			// lngNodeCount = tvwLin.NodeCount
			strSys = Module1.strRecLog[intRow, 5]; // system name
			strGroup = Module1.strRecLog[intRow, 6]; // group name
			strChan = Module1.strRecLog[intRow, 7]; // channel name
			toneidx = (int)Math.Round(Conversion.Val(Module1.strRecLog[intRow, 4]));
			if (toneidx >= 0 & toneidx < 232)
			{
				strTone = Module1.CTCSS[toneidx]; // tone
			}


			strFreq = strBuff; // tgid/freq
			strTime = Module1.strRecLog[intRow, 8]; // initial time
			strHuh = Module1.strRecLog[intRow, 9]; // date
			strDur = Module1.strRecLog[intRow, 10]; // duration
			strNAC = Module1.strRecLog[intRow, 13]; // NAC
			sUID = Module1.strRecLog[intRow, 14]; // uid
			sRecName = Module1.strRecLog[intRow, 15]; // recorded file name
													  // does the system already exist
			blnObj = false; // assum it does and a new obj not req
			lngSysKey = 0;
			lngGrpKey = 0;
			lngChnKey = 0;
			// Add to the summary grid first
			{
				var withBlock = grdSum;
				// First look for an existing one, if there is one
				iMaxRow = withBlock.Rows.Count - 1;

				bNewChan = true; // Might need a new row added to the grid
				if (iMaxRow != -1)
				{

					// ///////////////////////////////////////////This is just for the summary grid ONLY
					var loopTo = iMaxRow;
					for (lngCnt = 0; lngCnt <= loopTo; lngCnt++)
					{
						if (Conversions.ToBoolean(Operators.AndObject(Operators.AndObject(Operators.AndObject(Operators.ConditionalCompareObjectEqual(grdSum[7, lngCnt].Value, strSys, false), Operators.ConditionalCompareObjectEqual(grdSum[8, lngCnt].Value, strGroup, false)), Operators.ConditionalCompareObjectEqual(grdSum[1, lngCnt].Value, strChan, false)), Operators.ConditionalCompareObjectEqual(grdSum[2, lngCnt].Value, strFreq, false))))
						{
							// Found a match, so update that one line
							iNumHits = (int)Math.Round(Conversion.Val(grdSum[4, lngCnt].Value) + 1d);
							strBuff = iNumHits.ToString();
							strBuff = Strings.Format(Conversion.Val(strBuff), "#0000");
							grdSum[4, lngCnt].Value = strBuff; // updates sum
							bNewChan = false;
							strBuff = Conversions.ToString(grdSum[6, lngCnt].Value);
							if (Strings.Len(strBuff) == 8)
							{
								dteStartTime = new TimeSpan(Conversions.ToInteger(Mod996.OldMid(strBuff, 1, 2)), Conversions.ToInteger(Mod996.OldMid(strBuff, 4, 2)), Conversions.ToInteger(Mod996.OldMid(strBuff, 7, 2)));
								dteRunTime = new TimeSpan(Conversions.ToInteger(Mod996.OldMid(strDur, 1, 2)), Conversions.ToInteger(Mod996.OldMid(strDur, 4, 2)), Conversions.ToInteger(Mod996.OldMid(strDur, 7, 2)));
								dteRunTime = dteStartTime.Add(dteRunTime);
								strBuff = Strings.Format(dteRunTime.Hours, "00") + ":" + Strings.Format(dteRunTime.Minutes, "00") + ":" + Strings.Format(dteRunTime.Seconds, "00");
								grdSum[6, lngCnt].Value = strBuff; // update duration
																   // update avg rssi
								lAvgRSSI = (long)Math.Round(Conversions.ToDouble(grdSum[5, lngCnt].Value));
								lAvgRSSI = lAvgRSSI * iNumHits;
								lAvgRSSI = (long)Math.Round(lAvgRSSI + Conversion.Val(Module1.strRecLog[intRow, 12]));
								lAvgRSSI = (long)Math.Round(lAvgRSSI / (double)(iNumHits + 1));
								lAvgRSSI = (long)Math.Round(Math.Round((decimal)lAvgRSSI));

								grdSum[5, lngCnt].Value = lAvgRSSI.ToString();
							}
							break;
						}
					}
				}
				// ///////////////////STILL ON THE SUMMARY STUFF!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
				if (bNewChan) // add a new row to the grid
				{
					{
						var withBlock1 = grdSum;
						iRow = withBlock1.Rows.Count;
						withBlock1.Rows.Add();
						if (Strings.UCase(strNAC) != "NONE" & !string.IsNullOrEmpty(strNAC))
						{
							strBuff = strNAC;
						}
						else
						{
							strBuff = strTone;
						}
						grdSum[0, iRow].Value = Strings.Format(iRow, "#00000"); // counter
						grdSum[1, iRow].Value = strChan; // tag
						grdSum[2, iRow].Value = strFreq; // freq
						grdSum[3, iRow].Value = strBuff; // tone/NAC
						grdSum[4, iRow].Value = "0001";
						grdSum[5, iRow].Value = Module1.strRecLog[intRow, 12]; // rssi
						grdSum[6, iRow].Value = strDur; // dur
						grdSum[7, iRow].Value = strSys; // system
						grdSum[8, iRow].Value = strGroup; // group
						if (AutoscrollToolStripMenuItem.Checked)
						{
							withBlock1.FirstDisplayedScrollingRowIndex = iRow;
						}
					}
				}
			}

			if (!blnTrunk)
			{
				strBuff = 3.ToString();
			}
			else
			{
				strBuff = 6.ToString();
			}


			// Finally, update the traditional log
			{
				var withBlock2 = grdLog;


				iRow = intRow - 1;

				if (iRow >= withBlock2.Rows.Count)
				{
					withBlock2.Rows.Add();
					// iRow = intRow - 1
				}

				if (Strings.UCase(strNAC) != "NONE" & !string.IsNullOrEmpty(strNAC))
				{
					strBuff = strNAC;
				}
				else
				{
					strBuff = strTone;
				}
				grdLog[0, iRow].Value = Strings.Format(iRow, "#00000"); // counter
				grdLog[1, iRow].Value = strChan; // tag
				grdLog[2, iRow].Value = strFreq; // freq
				grdLog[3, iRow].Value = strBuff; // tone/NAC
				grdLog[4, iRow].Value = Module1.strRecLog[intRow, 12]; // rssi
				grdLog[5, iRow].Value = strTime; // time
				grdLog[6, iRow].Value = strDur; // dur
				grdLog[7, iRow].Value = strSys; // system
				grdLog[8, iRow].Value = strGroup; // group
				grdLog[9, iRow].Value = sUID;
				grdLog[10, iRow].Value = sRecName; // filename

				if (AutoscrollToolStripMenuItem.Checked)
				{
					withBlock2.FirstDisplayedScrollingRowIndex = iRow;
				}
			}

		}


		private void cmdRefresh_Click()
		{
			DrawDisplayLog();
		}


		public void mnuLogClear_Click(object eventSender, EventArgs eventArgs)
		{
			string Response;
			Response = ((int)Interaction.MsgBox("Are you sure you want to clear the log?", (MsgBoxStyle)((int)MsgBoxStyle.OkCancel + (int)MsgBoxStyle.Exclamation), "Clear log?")).ToString();
			if (Response == "1")
			{
				My.MyProject.Forms.frmCtlSetup.ClearLog();
				RadioID = new string[2, 8];


			}
		}

		public void mnuLogExport_Click(object eventSender, EventArgs eventArgs)
		{
			try
			{
				int intMaxRow, intRow, intCol, intMaxCol;
				string strBuff;
				bool blnFileOpen;
				string strFilename;
				int Response;
				strFilename = null;
				// UPGRADE_WARNING: CommonDialog variable was not upgraded Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="671167DC-EA81-475D-B690-7A40C7BF4A23"'
				{
					var withBlock = SaveFileDialog1;
					// UPGRADE_WARNING: Filter has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
					withBlock.Filter = "CSV File (*.csv)|*.csv| All Files (*.*)|*.*";
					withBlock.DefaultExt = "CSV";
					withBlock.FilterIndex = 1;
					withBlock.Title = "Save As...";

					withBlock.ShowDialog();

					// -- Did the user select a file name?
					if (string.IsNullOrEmpty(withBlock.FileName))
					{
						Interaction.MsgBox("Please enter a file name");
					}
					else
					{
						// -- Put some code here to save the file
						strFilename = withBlock.FileName;
					}
				}
				if (string.IsNullOrEmpty(strFilename) | strFilename == "*.CSV")
					return;
				int FF;
			}
			catch
			{
			}


		}


		private void SaveFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
		{
			// Exports grid contents as CSV
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 12201


							Input:
							On Error GoTo criticerror

							 */
			int intMaxRow, intRow, intCol, intMaxCol;
			string strBuff;
			bool blnFileOpen;
			string strFilename;
			int Response;
			strFilename = SaveFileDialog1.FileName;
			FileSystem.FileOpen(1, strFilename, OpenMode.Output);
			blnFileOpen = true;
			if (tabLog.SelectedIndex == 0) // save the linear grid log
			{
				var loopTo = grdLog.RowCount - 1;
				for (intRow = 0; intRow <= loopTo; intRow++)
				{
					strBuff = null;
					var loopTo1 = grdLog.ColumnCount - 1;
					for (intCol = 0; intCol <= loopTo1; intCol++)
					{
						strBuff = Conversions.ToString(strBuff + grdLog[intCol, intRow].Value);
						if (intCol != grdLog.ColumnCount - 1)
							strBuff += ",";
					}
					FileSystem.PrintLine(1, strBuff);
				}
			}
			else if (tabLog.SelectedIndex == 1) // save the review grid log
			{
				var loopTo2 = grdSum.RowCount - 1;
				for (intRow = 0; intRow <= loopTo2; intRow++)
				{
					strBuff = null;
					var loopTo3 = grdSum.ColumnCount - 1;
					for (intCol = 0; intCol <= loopTo3; intCol++)
					{
						strBuff = Conversions.ToString(strBuff + grdSum[intCol, intRow].Value);
						if (intCol != grdSum.ColumnCount - 1)
							strBuff += ",";
					}
					FileSystem.PrintLine(1, strBuff);
				}
			}
			else if (tabLog.SelectedIndex == 2) // save the radio id log
			{
				var loopTo4 = grdID.RowCount - 1;
				for (intRow = 0; intRow <= loopTo4; intRow++)
				{
					strBuff = null;
					var loopTo5 = grdID.ColumnCount - 1;
					for (intCol = 0; intCol <= loopTo5; intCol++)
					{
						strBuff = Conversions.ToString(strBuff + grdID[intCol, intRow].Value);
						if (intCol != grdID.ColumnCount - 1)
							strBuff += ",";
					}
					FileSystem.PrintLine(1, strBuff);
				}
			}
			else if (tabLog.SelectedIndex == 3) // save the search grid log
			{
				var loopTo6 = grdSearch.RowCount - 1;
				for (intRow = 0; intRow <= loopTo6; intRow++)
				{
					strBuff = null;
					var loopTo7 = grdSearch.ColumnCount - 1;
					for (intCol = 0; intCol <= loopTo7; intCol++)
					{
						strBuff = Conversions.ToString(strBuff + grdSearch[intCol, intRow].Value);
						if (intCol != grdSearch.ColumnCount - 1)
							strBuff += ",";
					}
					FileSystem.PrintLine(1, strBuff);
				}
			}
			FileSystem.FileClose(1);
			blnFileOpen = false;
			return;
		criticerror:
			;

			if (Information.Err().Number != 32755) // if the user didnt click cancel
			{
				Interaction.MsgBox("An error has occured attempting to save the file. File may be corrupt. Sorry.");
				int argStartProc = 0;
				int argEndProc = 10;
				int argVisible = 0;
				Module1.FormWait(ref argStartProc, ref argEndProc, ref argVisible);
			}
			if (blnFileOpen == true)
				FileSystem.FileClose(1);
		}
		public void LogRadioID(string RadID, string TGID, string Sysname, string Groupname, string IDName)
		{
			// Saves a radio ID to the RadioID variable
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 15455


							Input:
							On Error Resume Next

							 */
			RadID = RadID;

			// Setup variables
			int MaxID, cnt;
			string strBuff;
			int IDIndex, DrawLine, FreeIDIndex;
			MaxID = Information.UBound(RadioID);
			IDIndex = -1;
			FreeIDIndex = -1;
			var loopTo = MaxID;
			for (cnt = 0; cnt <= loopTo; cnt++)
			{
				// Is this a rad ID we have seen before?
				if ((RadioID[cnt, 1] ?? "") == (RadID ?? "") & (RadioID[cnt, 7] ?? "") == (IDName ?? "") & IDIndex == -1)
				{
					IDIndex = cnt;
				}
				// Just in case it isn't, find a free place in memory for the next one
				if (string.IsNullOrEmpty(RadioID[cnt, 1]) & FreeIDIndex == -1)
				{
					FreeIDIndex = cnt;
					if (IDIndex != -1) // Both if conditions fulfilled, don't need to be in the loop anymore
					{
						break;
					}
				}
			}
			if (IDIndex != -1) // This is an ID we already know about
			{
				// Increment counter by 1
				cnt = (int)Math.Round(Conversion.Val(RadioID[IDIndex, 5]));
				cnt += 1;
				RadioID[IDIndex, 5] = cnt.ToString();
				// Redraw the line on the display
				PrintIDLine(IDIndex);
			}
			else // This is a new ID, add it to the database
			{
				// Is there enough room or do we need to expand the variable
				if (FreeIDIndex == -1 & MaxID <= 32000)
				{

					var TempID = new string[32763, 8];
					long ArrLen;
					ArrLen = RadioID.Length;
					Array.Copy(RadioID, TempID, ArrLen);
					RadioID = new string[MaxID + 100 + 1, 8];
					FreeIDIndex = MaxID + 1;
					Array.Copy(TempID, RadioID, ArrLen);
					TempID = null;
				}
				else if (FreeIDIndex == -1) // There is no more room for logging IDs
				{
					// Abort, no one will ever have 32,000 radio IDs
					return;
				}
				// Finally, setup the radio logging variable
				IDIndex = FreeIDIndex;
				RadioID[IDIndex, 1] = RadID;
				RadioID[IDIndex, 2] = TGID;
				RadioID[IDIndex, 3] = Sysname;
				RadioID[IDIndex, 4] = Groupname;
				RadioID[IDIndex, 5] = "0001"; // Count
				RadioID[IDIndex, 6] = grdID.RowCount.ToString();
				RadioID[IDIndex, 7] = IDName;
				grdID.RowCount += 1;

				PrintIDLine(IDIndex);
			}
			if (IDIndex == 5)
			{
				IDIndex = 5;
			}
		}
		public void PrintIDLog()
		{
			// Prints the Radio ID Log
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 18186


							Input:
							On Error Resume Next

							 */
			string strBuff;
			int cnt;
			string MaxID;
			var NumLines = default(int);
			int LineNum = 0;
			// Sort the array

			// Yeah right

			// Print the array
			MaxID = Information.UBound(RadioID).ToString();
			var loopTo = Conversions.ToInteger(MaxID);
			for (cnt = 0; cnt <= loopTo; cnt++)
			{
				if (!string.IsNullOrEmpty(RadioID[cnt, 1]))
				{
					NumLines += 1;
				}
			}
			// grdID.Rows.Clear()
			grdID.RowCount = NumLines;
			grdID.SuspendLayout();
			var loopTo1 = Conversions.ToInteger(MaxID);
			for (cnt = 0; cnt <= loopTo1; cnt++)
			{
				if (!string.IsNullOrEmpty(RadioID[cnt, 1]))
				{
					RadioID[cnt, 6] = LineNum.ToString();
					PrintIDLine(LineNum);
					LineNum += 1;

				}
			}
			grdID.ResumeLayout();
		}
		public void PrintIDLine(int IDIndex)
		{
			// Prints one line of the ID to the log
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 19174


							Input:
							On Error Resume Next

							 */
			int LineNum;
			bool blnUpdate = false;

			// update an existing line
			var loopTo = grdID.RowCount - 1;
			for (LineNum = 0; LineNum <= loopTo; LineNum++)
			{
				if (Conversions.ToBoolean(Operators.AndObject(Operators.ConditionalCompareObjectEqual(grdID[0, LineNum].Value, RadioID[IDIndex, 1], false), Operators.ConditionalCompareObjectEqual(grdID[1, LineNum].Value, RadioID[IDIndex, 2], false))))
				{
					blnUpdate = true;
					break;
				}
			}
			if (blnUpdate == false) // add a new line
			{
				LineNum = (int)Math.Round(Conversion.Val(RadioID[IDIndex, 6]));
			}
			grdID[0, LineNum].Value = RadioID[IDIndex, 1]; // radio id
			grdID[1, LineNum].Value = RadioID[IDIndex, 2]; // TGID
			grdID[2, LineNum].Value = RadioID[IDIndex, 7]; // alpha tag
			grdID[3, LineNum].Value = RadioID[IDIndex, 3] + " / " + RadioID[IDIndex, 4];
			grdID[4, LineNum].Value = Strings.Format(Conversion.Val(RadioID[IDIndex, 5]), "#0000");
		}

		private void CopyToClipboardToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 20420


							Input:
							On Error GoTo criticerror

							 */
			int intMaxRow, intRow, intCol, intMaxCol;
			string strBuff;
			bool blnFileOpen;
			string strFilename;
			int Response;
			string strClip = null;
			DataGridView MyGrid;
			MyGrid = grdID;
			if (tabLog.SelectedIndex == 0)
			{
				MyGrid = grdLog;
			}
			else if (tabLog.SelectedIndex == 1) // save the other one
			{
				MyGrid = grdSum;
			}
			else if (tabLog.SelectedIndex == 2) // save the radio id log
			{
				MyGrid = grdID;
			}
			var loopTo = MyGrid.RowCount - 1;
			for (intRow = 0; intRow <= loopTo; intRow++)
			{
				strBuff = null;

				var loopTo1 = MyGrid.ColumnCount - 1;
				for (intCol = 0; intCol <= loopTo1; intCol++)
				{
					strBuff = Conversions.ToString(strBuff + MyGrid[intCol, intRow].Value);
					if (intCol != MyGrid.ColumnCount - 1)
						strBuff += "\t";
				}
				strClip += strBuff + Constants.vbCrLf;
			}
			My.MyProject.Computer.Clipboard.Clear();
			My.MyProject.Computer.Clipboard.SetText(strClip);
			return;
		criticerror:
			;

			if (Information.Err().Number != 32755) // if the user didnt click cancel
			{
				Interaction.MsgBox("An error has occured attempting to copy. Sorry.");
				int argStartProc = 0;
				int argEndProc = 10;
				int argVisible = 0;
				Module1.FormWait(ref argStartProc, ref argEndProc, ref argVisible);
			}
		}

		private void frmLog_Load(object sender, EventArgs e)
		{
			LoadLogData();
		}
		public void LoadLogData()
		{
			// Loads all the data from memory into the log
			if (bLoadLogThreadBusy)
				return;

			try
			{
				if (Module1.intLogPos > 500)
				{
					grdLog.Visible = false;
					grdSum.Visible = false;
				}

				UseWaitCursor = true;
				grdLog.RowCount = 0;
				My.MyProject.Application.DoEvents();
				grdLog.SuspendLayout();
				grdSum.SuspendLayout();
				bLoadLogThreadBusy = true;
				int cnt = 0;
				var loopTo = Module1.intLogPos;
				for (cnt = 1; cnt <= loopTo; cnt++)
					DrawGridRow(ref cnt);
				grdLog.ResumeLayout();
				grdSum.ResumeLayout();
				grdLog.Visible = true;
				grdSum.Visible = true;
			}

			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				Interaction.MsgBox("Error creating log. " + ex.Message, MsgBoxStyle.Critical);
			}
			UseWaitCursor = false;

		}

		private void PlaybackFileToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// Plays back a file(s) selected
			sPList = BuildSelArray();
			var t = new System.Threading.Thread(Playback);
			t.Start();
		}
		public string[] BuildSelArray()
		{
			string[] BuildSelArrayRet = default;
			// Build a string array
			// of recorded files selected in the grid
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 23867


							Input:
							On Error Resume Next

							 */
			string[] sPlayList;
			int iFileNum = 0;
			int iNumFile = 0;
			int intRowSelCount, intCnt;
			int[] iPlaylist;
			int iRow = 0;
			string FName;
			DataGridView GrdName;

			// Determine which grid we clicked on
			if (grdLog.Focused)
			{
				GrdName = grdLog;
			}
			else
			{
				GrdName = grdSearch;


			}
			// First, build a play back list of all the files selected
			intRowSelCount = GrdName.Rows.GetRowCount(DataGridViewElementStates.Selected);
			if (intRowSelCount == 0)
			{
				sPlayList = new string[1];
				BuildSelArrayRet = sPlayList;
				return BuildSelArrayRet;
			}

			// build an array of all selected rows
			sPlayList = new string[intRowSelCount];
			iPlaylist = new int[intRowSelCount];
			var loopTo = intRowSelCount - 1;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
				// Store the index
				iPlaylist[intCnt] = (int)Math.Round(Conversion.Val(GrdName.SelectedRows[intCnt].Index.ToString()));
			// Sort the index
			Array.Sort(iPlaylist);
			// NEED to compensate for the way the grid organizes selected rows
			// Sometimes its up, sometimes its down, this makes sure that
			// playback always plays down
			var loopTo1 = intRowSelCount - 1;
			for (intCnt = 0; intCnt <= loopTo1; intCnt++)
			{
				// store the file names
				FName = Conversions.ToString(GrdName[10, iPlaylist[intCnt]].Value);
				if (!string.IsNullOrEmpty(FName) & Module1.FileExists(ref FName))
				{
					sPlayList[iRow] = FName;
					iRow += 1;
				}
			}
			BuildSelArrayRet = sPlayList;
			return BuildSelArrayRet;

		}
		public void PrePlayback(int iRow)
		{
			string sFile;

			var sPlayList = new string[1];
			if (grdLog.Visible)
			{
				sFile = Conversions.ToString(grdLog[10, iRow].Value);
			}
			else
			{
				sFile = Conversions.ToString(grdSearch[10, iRow].Value);
			}
			var t = new System.Threading.Thread(Playback);
			if (Module1.FileExists(ref sFile) & !string.IsNullOrEmpty(sFile))
			{
				sPlayList[0] = sFile;
				sPList = sPlayList;
				t.Start();
			}

		}

		private WaveStream CreateInputStream(ref string fileName)
		{
			WaveChannel32 inputStream;
			WaveStream fReader;
			if (fileName.EndsWith(".aiff"))
			{
				fReader = new AiffFileReader(fileName);
			}
			else if (fileName.EndsWith(".mp3"))
			{
				fReader = new Mp3FileReader(fileName);
			}
			else
			{
				throw new InvalidOperationException("Invalid file extension");
			}
			inputStream = new WaveChannel32(fReader);
			return inputStream;
		}


		public void Playback()
		{

			string[] sPlayList = sPList;
			int iNumFile = Information.UBound(sPlayList);
			int iFileNum;
			string sFile;
			string ShortName = null;
			float iFileLen;
			float iFilePos;
			string sPlayPos;
			bAbortPlayback = false;

			try
			{

				var loopTo = iNumFile;
				for (iFileNum = 0; iFileNum <= loopTo; iFileNum += 1) // Play backwards since the grid generates row indexes backwards
				{
					// This is just for safety, should the play list be rewritten half way during playback
					if (Information.UBound(sPlayList) >= iFileNum)
					{
						sFile = sPlayList[iFileNum];
					}
					else
					{
						return;
					}

					if (Module1.FileExists(ref sFile) & !string.IsNullOrEmpty(sFile))
					{
						ShortName = sFile;
						ShortName = Module1.StripName(ref ShortName);
						StatusStrip.Items[0].Text = "Playing " + (iFileNum + 1).ToString() + "/" + (iNumFile + 1).ToString() + " " + ShortName;

						My.MyProject.Application.DoEvents();

						bAbortPlayback = false;
						// begin playing back the file\
						mainOutputStream = CreateInputStream(ref sFile);
						waveoutDevice.Init(mainOutputStream);
						waveoutDevice.Play();
					}
					sPlayBackCmd = null;


					while (!(mainOutputStream.Position > mainOutputStream.Length | waveoutDevice.PlaybackState == PlaybackState.Stopped))
					{
						if (waveoutDevice.PlaybackState != PlaybackState.Playing & sPlayBackCmd == "PLAY")
						{
							waveoutDevice.Play();
						}
						else if (sPlayBackCmd == "PAUSE" & waveoutDevice.PlaybackState == PlaybackState.Playing)
						{
							waveoutDevice.Pause();
							sPlayBackCmd = null;
						}
						else if (sPlayBackCmd == "PAUSE" & waveoutDevice.PlaybackState == PlaybackState.Paused)
						{
							waveoutDevice.Play();
							sPlayBackCmd = null;
						}
						else if (sPlayBackCmd == "REWIND" & mainOutputStream.CanSeek)
						{
							mainOutputStream.Seek(0, SeekOrigin.Begin);
							sPlayBackCmd = null;
						}
						else if (sPlayBackCmd == "FORWARD" & mainOutputStream.CanSeek)
						{
							mainOutputStream.Seek(0, SeekOrigin.End);
							waveoutDevice.Stop();

							sPlayBackCmd = null;
						}
						else if (sPlayBackCmd == "STOP")
						{
							waveoutDevice.Stop();

						}

						System.Threading.Thread.Sleep(100);
					}
					mainOutputStream.Close();
					sPlayBackCmd = null;
					// End If
					// sPlayBackCmd = Nothing
					// iFilePos = (Int(av1.CurrentPosition * 10)) / 10
					// sPlayPos = Format(iFilePos, "###0.0") & "/" & Format(iFileLen, "###0.0") & "   "
					// StatusStrip.Items.Item(0).Text = sPlayPos & ShortName & Chr(32) & "(" & CStr(iFileNum + 1) & " of " & CStr(iNumFile + 1) & ")"
					// My.Application.DoEvents()
					// If bAbortPlayback Then
					// av1.Stop()
					StatusStrip.Items[0].Text = null;
					// bAbortPlayback = False
					// If Not av1.Disposed Then av1.Dispose()
					// sPList = Nothing
					// Exit Sub
					// 'End If
					// If av1.CurrentPosition = av1.Duration Then av1.Dispose()
					// '                        System.Threading.Thread.Sleep(100)
					// Loop
					// 
					// End If
					// 
					// If Not IsNothing(av1) Then
					// av1.Dispose()
					// av1 = Nothing
					// End If

					if (bAbortPlayback)
					{
						bAbortPlayback = false;
						break;
					}
				}
				StatusStrip.Items[0].Text = null;
				sPList = null;

				return;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.Message);
				sPList = null;


				if (Module1.blnDebug)
				{
					Interaction.MsgBox("frmlog:Playback: " + ex.Message);
				}
			}

		}

		private void Button1_Click(object sender, EventArgs e)
		{
			bAbortPlayback = true;
		}

		private void StatusStrip_DoubleClick(object sender, EventArgs e)
		{
			bAbortPlayback = true;
		}


		private void grdLog_DoubleClick(object sender, EventArgs e)
		{
			PrePlayback(grdLog.CurrentCell.RowIndex);
		}

		private void DeleteSelectedFilesToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// Deletes files
			int cnt;
			int iResponse;
			string[] KillList;
			// 1.5 second delay incase the user is having a spaz
			System.Threading.Thread.Sleep(1000);
			iResponse = (int)Interaction.MsgBox("Are you sure you want to delete the selected recordings?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Exclamation + (int)Constants.vbDefaultButton2), "Delete recording?");
			switch (iResponse)
			{
				case 6: // Yes?
					try
					{
						KillList = BuildSelArray();
						var loopTo = Information.UBound(KillList);
						for (cnt = 0; cnt <= loopTo; cnt++)
						{
							if (Module1.FileExists(ref KillList[cnt]))
							{
								FileSystem.Kill(KillList[cnt]);
								StatusStrip.Items[0].Text = "Killing " + Module1.StripName(ref KillList[cnt]);
								My.MyProject.Application.DoEvents();
								System.Threading.Thread.Sleep(50);
							}
						}
					}
					// StatusStrip.Items.Item(0).Text = Nothing
					catch (Exception ex)
					{
						Interaction.MsgBox(ex.Message);
					}

					break;
				default:
					break;

			}

		}

		private void CopyToIsolationToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// Copied files to isolation directory
			string[] sFilelist;
			int Cnt = 0;
			string sTargetDir;
			string SourceFile;
			string DestFile;
			sTargetDir = My.MyProject.Forms.frmRecord.RecDirName + sIsolationDir;

			// Generate list of files that need to be made
			sFilelist = BuildSelArray();
			if (!(sFilelist is Array))
				return;

			// Verify the dest directory exists
			if (!Directory.Exists(sTargetDir))
			{
				// make it
				try
				{
					Directory.CreateDirectory(sTargetDir);
				}
				catch (Exception ex)
				{
					Interaction.MsgBox("Error, unable to create isolation directory " + sTargetDir, Constants.vbCritical);
					return;
				}
			}

			// Begin copying files
			try
			{
				StatusStrip.Items[0].Text = "Copying...";
				var loopTo = Information.UBound(sFilelist);
				for (Cnt = 0; Cnt <= loopTo; Cnt++)
				{
					SourceFile = sFilelist[Cnt];
					DestFile = sTargetDir + @"\" + Module1.StripName(ref sFilelist[Cnt]);
					if (Module1.FileExists(ref SourceFile))
					{
						File.Copy(SourceFile, DestFile, true);
					}
					StatusStrip.Items[0].Text = "Finished copying files";
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("Error, unable to complete file copy operation. " + ex.Message, Constants.vbCritical);
			}
		}

		private void AutoscrollToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (AutoscrollToolStripMenuItem.Checked)
			{
				AutoscrollToolStripMenuItem.Checked = false;
			}
			else
			{
				AutoscrollToolStripMenuItem.Checked = true;
			}
		}

		private void TSPrg_DoubleClick(object sender, EventArgs e)
		{
			bAbortPlayback = true;
		}

		private void cmdSearch_Click(object sender, EventArgs e)
		{
			// Searches all log data for strings, and displays them on the grid
			string sSearchString = txtSearch.Text;
			var iFoundAry = new int[2001];
			int cnt = 0;
			int iNumFound = -1;
			bool blnMatch = false;
			if (Strings.Len(sSearchString) == 0)
				return;

			// Begin searching the log data for our string
			{
				var withBlock = grdSearch;
				try
				{
					withBlock.Visible = false;
					withBlock.RowCount = 0;
					var loopTo = Module1.intLogPos;
					for (cnt = 1; cnt <= loopTo; cnt++)
					{
						blnMatch = false;
						if (Strings.InStr(Module1.strRecLog[cnt, 5], sSearchString, CompareMethod.Text) != 0 & Strings.Len(Module1.strRecLog[cnt, 5]) != 0) // sys name
						{
							blnMatch = true; // system name
						}
						else if (Strings.InStr(Module1.strRecLog[cnt, 6], sSearchString, CompareMethod.Text) != 0 & Strings.Len(Module1.strRecLog[cnt, 6]) != 0)
						{
							blnMatch = true; // group name
						}
						else if (Strings.InStr(Module1.strRecLog[cnt, 7], sSearchString, CompareMethod.Text) != 0 & Strings.Len(Module1.strRecLog[cnt, 7]) != 0)
						{
							blnMatch = true; // channel name
						}
						else if (Strings.InStr(Module1.strRecLog[cnt, 1], sSearchString, CompareMethod.Text) != 0 & Strings.Len(Module1.strRecLog[cnt, 1]) != 0)
						{
							blnMatch = true; // channel
						}
						else if (Strings.InStr(Module1.strRecLog[cnt, 13], sSearchString, CompareMethod.Text) != 0 & Strings.Len(Module1.strRecLog[cnt, 13]) != 0)
						{
							blnMatch = true; // nac
						}
						else if (Strings.InStr(Module1.strRecLog[cnt, 14], sSearchString, CompareMethod.Text) != 0 & Strings.Len(Module1.strRecLog[cnt, 14]) != 0)
						{
							blnMatch = true; // uid
						}
						else if (Strings.InStr(Module1.strRecLog[cnt, 15], sSearchString, CompareMethod.Text) != 0 & Strings.Len(Module1.strRecLog[cnt, 15]) != 0)
						{
							blnMatch = true; // filename
						}
						else if (Strings.InStr(Module1.strRecLog[cnt, 9], sSearchString, CompareMethod.Text) != 0 & Strings.Len(Module1.strRecLog[cnt, 9]) != 0)
						{
							blnMatch = true; // date
						}
						else if (Strings.InStr(Module1.strRecLog[cnt, 8], sSearchString, CompareMethod.Text) != 0 & Strings.Len(Module1.strRecLog[cnt, 8]) != 0)
						{
							blnMatch = true; // time
						}

						if (blnMatch)
						{
							iNumFound += 1;
							iFoundAry[iNumFound] = cnt;
						}
						if (iNumFound == MaxSearchResult)
						{
							break;
						}
					}

					// Now that an array of found results is available, display it
					var loopTo1 = iNumFound;
					for (cnt = 0; cnt <= loopTo1; cnt++)

						DrawSearchGridRow(iFoundAry[cnt]);
					grdSearch.Visible = true;
					if (iNumFound == -1)
					{
						grdSearch.RowCount = 0;
						// MsgBox("No results found", MsgBoxStyle.Information)
					}
				}
				catch (Exception ex)
				{
					Console.WriteLine(ex.Message);
				}
			}
		}
		public void DrawSearchGridRow(int introw)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 41524


							Input:
							On Error Resume Next

							 */
			string strChan, strSys, strBuff, strGroup, strTone;
			string strHuh, strFreq, strTime, strDur, strNAC;
			int lngSysKey;
			int iNumHits = 0;
			int iRow = 0;
			int lngNodeCount, lngGrpKey, lngChnKey, lngCnt, iMaxRow;
			long lAvgRSSI = 0L;
			bool blnObj;
			bool bNewChan;
			bool blnTrunk;
			int lngSumSysKey;
			TimeSpan dteStartTime;
			TimeSpan dteRunTime;
			DateTime dteAcuTime;
			string sUID, sRecName;
			strNAC = null;
			strBuff = Module1.strRecLog[introw, 1];
			if (Information.IsNumeric(strBuff) == true & Strings.Len(strBuff) == 8) // convert to MHZ
			{

				if (My.MyProject.Forms.frmCtlSetup.BaseStation(ref Module1.strMDL) == false & Strings.InStr(strBuff, ".") == 0)
				{
					strBuff = (Conversion.Val(strBuff) / 10000d).ToString();
				}

				double argdblFreq = Conversion.Val(strBuff);
				strBuff = Module1.FormatFreq(ref argdblFreq);
				Module1.strRecLog[introw, 1] = strBuff;
			}

			if (Strings.InStr(Module1.strRecLog[introw, 1], ".") != 0) // convetional system
			{
				blnTrunk = false;
			}
			else
			{
				blnTrunk = true;
			}

			// lngNodeCount = tvwLin.NodeCount
			strSys = Module1.strRecLog[introw, 5]; // system name
			strGroup = Module1.strRecLog[introw, 6]; // group name
			strChan = Module1.strRecLog[introw, 7]; // channel name
			strTone = Module1.CTCSS[(int)Math.Round(Conversion.Val(Module1.strRecLog[introw, 4]))]; // tone
			strFreq = strBuff; // tgid/freq
			strTime = Module1.strRecLog[introw, 8]; // initial time
			strHuh = Module1.strRecLog[introw, 9]; // date
			strDur = Module1.strRecLog[introw, 10]; // duration
			strNAC = Module1.strRecLog[introw, 13]; // NAC
			sUID = Module1.strRecLog[introw, 14]; // uid
			sRecName = Module1.strRecLog[introw, 15]; // recorded file name
													  // does the system already exist
			blnObj = false; // assum it does and a new obj not req
			if (!blnTrunk)
			{
				strBuff = 3.ToString();
			}
			else
			{
				strBuff = 6.ToString();
			}

			{
				var withBlock = grdSearch;
				iRow = withBlock.Rows.Count;
				withBlock.Rows.Add();
				if (Strings.UCase(strNAC) != "NONE" & !string.IsNullOrEmpty(strNAC))
				{
					strBuff = strNAC;
				}
				else
				{
					strBuff = strTone;
				}
				grdSearch[0, iRow].Value = Strings.Format(introw - 1, "#00000"); // counter
				grdSearch[1, iRow].Value = strChan; // tag
				grdSearch[2, iRow].Value = strFreq; // freq
				grdSearch[3, iRow].Value = strBuff; // tone/NAC
				grdSearch[4, iRow].Value = Module1.strRecLog[introw, 12]; // rssi
				grdSearch[5, iRow].Value = strTime; // time
				grdSearch[6, iRow].Value = strDur; // dur
				grdSearch[7, iRow].Value = strSys; // system
				grdSearch[8, iRow].Value = strGroup; // group
				grdSearch[9, iRow].Value = sUID;
				grdSearch[10, iRow].Value = sRecName;

				if (AutoscrollToolStripMenuItem.Checked)
				{
					withBlock.FirstDisplayedScrollingRowIndex = iRow;
				}

			}
		}



		private void txtSearch_KeyUp(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Enter)
			{
				cmdSearch_Click(null, null);
			}
		}



		private void grdSearch_DoubleClick(object sender, EventArgs e)
		{
			PrePlayback(grdSearch.CurrentCell.RowIndex);
		}

		// Saves the log file to disk
		private void OpenToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				int intMaxRow, intRow, intCol, intMaxCol;
				string strBuff;
				bool blnFileOpen;
				string strFilename;
				int Response;
				strFilename = null;
				{
					var withBlock = SaveFileDialog2;
					withBlock.Filter = "FreeSCAN Log File (*.fslog)|*.fslog| All Files (*.*)|*.*";
					withBlock.DefaultExt = "fslog";
					withBlock.FilterIndex = 1;
					withBlock.Title = "Save Log File...";
					withBlock.ShowDialog();
				}
			}
			catch
			{
			}

		}

		public void SaveFileDialog2_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
		{
			// Saves the entire logging variable to disk

			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 46942


							Input:
							On Error GoTo criticerror

							 */
			int intMaxRow, intRow, intCol, intMaxCol;
			bool blnFileOpen;
			string strFilename;
			int Response;
			string strBuff = null;
			// Get the wanted file name
			strFilename = SaveFileDialog2.FileName;
			// Save it
			sLogFileName = strFilename;
			sLogFileDir = strFilename;
			// Remember the directory, autosave will go into this dir
			sLogFileDir = Module1.StripFileName(ref sLogFileDir);
			// If FileExists(sLogFileDir) Then
			Interaction.SaveSetting("FreeSCAN", "Settings", "LogFileDir", sLogFileDir);
			// End If
			FileSystem.FileOpen(1, strFilename, OpenMode.Output);

			// Update caption
			Text = sDefaultCaption + Module1.StripName(ref strFilename);


			blnFileOpen = true;
			// Dump the output variable
			FileSystem.PrintLine(1, sFileHeader);
			FileSystem.PrintLine(1, DateTime.Now);
			var loopTo = Module1.intLogPos;
			for (intRow = 1; intRow <= loopTo; intRow++)
			{
				strBuff = null;
				for (intCol = 0; intCol <= Module1.MaxRecLogFields; intCol++)
				{
					strBuff += Module1.strRecLog[intRow, intCol];
					if (intCol != Module1.MaxRecLogFields)
						strBuff += ",";
				}
				FileSystem.PrintLine(1, strBuff);
			}

			FileSystem.FileClose(1);
			blnFileOpen = false;
			return;
		criticerror:
			;

			if (Information.Err().Number != 32755) // if the user didnt click cancel
			{
				Interaction.MsgBox("An error has occured attempting to save the file. File may be corrupt. Sorry.");
			}
			if (blnFileOpen == true)
				FileSystem.FileClose(1);
		}

		public void OpenLogFileDialog1_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
		{
			// Loads a log file from disk and into memory
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 49366


							Input:
							On Error GoTo criticerror

							 */
			int intMaxRow, intRow, intCol, intMaxCol;
			string strFilename;
			int Response;
			string sFileReader;
			string[] sLineArray;
			string[] sFieldArray;
			string strBuff = null;
			strFilename = OpenLogFileDialog1.FileName;
			// abort if file is not valid
			if (!Module1.FileExists(ref strFilename))
			{
				return;
			}

			sFileReader = File.ReadAllText(strFilename, System.Text.Encoding.UTF8);

			sLogFileName = strFilename;
			SaveFileDialog2.FileName = strFilename;
			sLogFileDir = strFilename;
			sLogFileDir = Module1.StripFileName(ref sLogFileDir);
			Text = sDefaultCaption + Module1.StripName(ref strFilename);

			sLineArray = Strings.Split(sFileReader, "\r");
			intMaxRow = Information.UBound(sLineArray);

			if (intMaxRow < 3)
			{
				return;
			}
			if (Strings.Len(sLineArray[intMaxRow]) < Module1.MaxRecLogFields - 1)
			{
				intMaxRow -= 1;
			}
			if ((sLineArray[0] ?? "") != (sFileHeader ?? ""))
			{
				Interaction.MsgBox("This file does not appear to be a FreeSCAN log file. Aborting.", MsgBoxStyle.Exclamation);
				return;
			}
			// Clear the existing log
			My.MyProject.Forms.frmCtlSetup.ClearLog();
			RadioID = new string[2, 8];
			Module1.strRecLog = new string[intMaxRow + 198 + 1, 16];
			// This loop starts at 2 since the first two lines are header and date
			var loopTo = intMaxRow;
			for (intRow = 2; intRow <= loopTo; intRow++)
			{
				Module1.intLogPos += 1;
				sFieldArray = Strings.Split(sLineArray[intRow], ",");
				if (Information.UBound(sFieldArray) == Module1.MaxRecLogFields) // Data is ok and can be copied to the main logging variable
				{
					for (intCol = 0; intCol <= Module1.MaxRecLogFields; intCol++)
						Module1.strRecLog[Module1.intLogPos, intCol] = sFieldArray[intCol];
				}
				else
				{
					Module1.intLogPos = 0;
					Interaction.MsgBox("This file appears to be corrupt or not a FreeSCAN log file. As a result, loading has been aborted.", MsgBoxStyle.Exclamation);
					break;
				}
			}

			if (Module1.intLogPos > 0)
			{
				Module1.intLogPos -= 1;
			}
			bLoadLogThreadBusy = false;
			LoadLogData();
			return;
		criticerror:
			;

			if (Information.Err().Number != 32755) // if the user didnt click cancel
			{
				Interaction.MsgBox("An error has occured attempting to load the file. File may be corrupt or impossible to access.");
			}
		}

		private void mnuLogOpen_Click(object sender, EventArgs e)
		{
			{
				var withBlock = OpenLogFileDialog1;
				withBlock.Filter = "FreeSCAN Log File (*.fslog)|*.fslog| All Files (*.*)|*.*";
				withBlock.DefaultExt = "fslog";
				withBlock.FileName = null;
				withBlock.FilterIndex = 1;
				withBlock.Title = "Open FreeSCAN Log File...";
				withBlock.ShowDialog();
			}
		}

		private void SaveToolStripMenuItem_Click(object sender, EventArgs e)
		{
			try
			{
				// Saves log file
				if (string.IsNullOrEmpty(sLogFileName))
				{
					// No log file name created, goto Save As
					OpenToolStripMenuItem_Click(null, null);
				}
				else
				{

					SaveFileDialog2.FileName = sLogFileName;
					SaveFileDialog2_FileOk(null, null);
				}
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("Unable to save file. " + ex.Message);
			}
		}

		private void frmLog_Resize(object sender, EventArgs e)
		{
			grdSearch.Update();

		}


		private void grdSum_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
		{
			// Double click on review grid
			// This routine will enter the tag in the search box and hit search on behalf of the user
			try
			{
				// search by tag, if nothing then search by tgid/freq
				string sSearchText = Conversions.ToString(grdSum[1, grdSum.CurrentRow.Index].Value);
				if (string.IsNullOrEmpty(sSearchText))
				{
					sSearchText = Conversions.ToString(grdSum[2, grdSum.CurrentRow.Index].Value);
				}
				if (!string.IsNullOrEmpty(sSearchText))
				{
					txtSearch.Text = sSearchText;
					tabLog.SelectedIndex = 3;
					cmdSearch_Click(null, null);

				}
			}
			catch (Exception ex)
			{
				Console.WriteLine("grdsum_cellcontentDoubleClick:" + ex.Message);
				return;
			}
		}

		private void SaveClearAtMidnightToolStripMenuItem_Click(object sender, EventArgs e)
		{
			{
				var withBlock = SaveClearAtMidnightToolStripMenuItem;
				if (withBlock.Checked)
				{
					withBlock.Checked = false;
				}
				else
				{
					withBlock.Checked = true;
				}
			}
		}



		private void cmdPlayAudio_Click(object sender, EventArgs e)
		{
			if (sPList is Array)
			{
				sPlayBackCmd = "PLAY";
			}
			else
			{
				PlaybackFileToolStripMenuItem_Click(null, null);
			}

		}

		private void cmdPauseAudio_Click(object sender, EventArgs e)
		{
			// Pause audio
			sPlayBackCmd = "PAUSE";
		}

		private void cmdStopAudio_Click(object sender, EventArgs e)
		{
			bAbortPlayback = true;
			sPlayBackCmd = "STOP";
		}

		private void cmdPlayAll_Click(object sender, EventArgs e)
		{

			// Finds out how many files are playable in the current grid starting 
			// from the cursor position
			// builds a playlist and plays then
			string sFile = null;
			int iRow, Row;
			DataGridView SelGrid;
			int ArrSize = -1;
			int ArrIdx = 0;
			// Find out how big the array needs to be
			// First are there any rows?

			if (grdSearch.Visible)
			{
				SelGrid = grdSearch;
			}
			else
			{
				SelGrid = grdLog;
			}


			if (SelGrid.Rows.Count == 0)
			{
				return;
			}
			else if (SelGrid.SelectedRows.Count == 0)
			{
				iRow = 0;
			}
			else
			{
				iRow = SelGrid.CurrentRow.Index;
			}
			bAbortPlayback = true;
			var loopTo = SelGrid.Rows.Count - 1;
			for (Row = iRow; Row <= loopTo; Row++)
			{
				sFile = Conversions.ToString(SelGrid[10, Row].Value);
				if (!string.IsNullOrEmpty(sFile))
				{
					ArrSize += 1;
				}
				sFile = null;
			}

			if (ArrSize == -1)
			{
				return;
			}

			// Build and populate the array
			var sPlayList = new string[ArrSize + 1];
			var loopTo1 = SelGrid.Rows.Count - 1;
			for (Row = iRow; Row <= loopTo1; Row++)
			{
				sFile = Conversions.ToString(SelGrid[10, Row].Value);
				if (!string.IsNullOrEmpty(sFile))
				{
					sPlayList[ArrIdx] = sFile;
					ArrIdx += 1;
				}
			}

			var t = new System.Threading.Thread(Playback);
			if (ArrIdx != -1)
			{
				sPList = sPlayList;
				t.Start();
			}
		}

		private void ToolStripButtonRewind_Click(object sender, EventArgs e)
		{
			// Rewind current track
			sPlayBackCmd = "REWIND";
		}

		private void ToolStripButtonFastForward_Click(object sender, EventArgs e)
		{
			// Fast forward to end of track
			sPlayBackCmd = "FORWARD";
		}

		private void ShowInExplorerToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// opens the file in explorer
			string[] sFilelist;

			// Generate list of files that need to be made
			sFilelist = BuildSelArray();
			if (!(sFilelist is Array))
				return;

			string TargetFile;
			int x;
			TargetFile = sFilelist[0];
			x = Interaction.Shell("explorer /select," + TargetFile, AppWinStyle.NormalFocus);

		}

	}
}