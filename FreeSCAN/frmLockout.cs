using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmLockout : Form
	{

		public int[] BuildGridArray()
		{
			int[] BuildGridArrayRet = default;
			// Build up the intGridSel variable, which is an array
			// of all currently selected rows, depending on the grid
			int intRowSelCount;
			int intCnt;
			DataGridView varGrid;
			int[] intGridSel;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 506


							Input:
							On Error Resume Next

							 */
			varGrid = grdLO;

			intGridSel = null;
			intRowSelCount = varGrid.Rows.GetRowCount(DataGridViewElementStates.Selected);
			if (intRowSelCount == 0)
			{
				BuildGridArrayRet = null;
				return BuildGridArrayRet;
			}

			// build an array of all selected rows
			intGridSel = new int[intRowSelCount];
			var loopTo = intRowSelCount - 1;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
				intGridSel[intCnt] = Conversions.ToInteger(varGrid.SelectedRows[intCnt].Index.ToString());
			Array.Sort(intGridSel);
			BuildGridArrayRet = intGridSel;
			return BuildGridArrayRet;
		}
		public void UpdateSysEditor()
		{
			{
				var withBlock = My.MyProject.Forms.lblSiteNote;
				if (withBlock.grdConvChan.Visible == true)
				{
					withBlock.LoadConvChanGrid();
				}
				else if (withBlock.grdTGID.Visible == true)
				{
					withBlock.LoadTrunkChanGrid();
				}
			}

		}

		private void frmLockout_Resize(object eventSender, EventArgs eventArgs)
		{

			long localMakePositive() { long argintPos = (long)Math.Round(Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(Height) - (Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(Frame1.Height) + 650d)); var ret = Module1.MakePositive(ref argintPos); return ret; }

			grdLO.Height = (int)Math.Round(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsY(localMakePositive()));
			Frame1.Top = (int)Math.Round(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsY(Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(grdLO.Height) + 120d));
		}


		private void grdLO_DblClick(object eventSender, EventArgs eventArgs)
		{
			// This jumps the system editor to the correct system/channel
			int ChanIndex, intChan = default;
			DataGridViewBand band;
			if (Module1.blnDebug == false)
				;
			// intChan = CInt(ChanShadow(grdLO.Row, 1))
			// if this is a deleted channel, exit now
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2411


							Input:
							On Error Resume Next

							 */
			if (string.IsNullOrEmpty(Module1.ChanInfo[intChan, 10]))
			{
				Interaction.MsgBox("Channel no longer exists.");
				return;

			}
			int argintIndex = intChan;
			Mod996.GetOwner(ref argintIndex);
			if (Module1.lngChanSys > 0)
			{
				Module1.intCurrentSys = Module1.lngChanSys;
				Module1.intCurrentGroup = Module1.lngChanGroup;

				intChan = Module1.FindChanNum(ref intChan); // convert it back into a icc type channel number
				if (Module1.varSite[Module1.intCurrentSys, 0, 0, 3] == "1")
				{
					string argMode = "CONVSYSGROUP";
					My.MyProject.Forms.lblSiteNote.ViewMode(ref argMode); // bring up the grid
					{
						var withBlock = My.MyProject.Forms.lblSiteNote.grdConvChan;
						My.MyProject.Forms.lblSiteNote.blnBusy = true;
						withBlock.CurrentCell = My.MyProject.Forms.lblSiteNote.grdConvChan[0, intChan - 1];
						My.MyProject.Forms.lblSiteNote.blnBusy = false;
					}
				}
				else
				{
					string argMode1 = "GROUPTRUNK";
					My.MyProject.Forms.lblSiteNote.ViewMode(ref argMode1); // bring up the grid
					{
						var withBlock1 = My.MyProject.Forms.lblSiteNote.grdTGID;
						My.MyProject.Forms.lblSiteNote.blnBusy = true;
						withBlock1.CurrentCell = My.MyProject.Forms.lblSiteNote.grdTGID[0, intChan - 1];
						My.MyProject.Forms.lblSiteNote.blnBusy = false;
					}
				}


				if (Module1.intCurrentGroup > 0)
				{
					// UPGRADE_WARNING: Lower bound of collection frmSystemEditor.StatusBar.Panels has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
					My.MyProject.Forms.lblSiteNote.StatusBar.Items[2].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + " - " + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];
				}
				else
				{
					// UPGRADE_WARNING: Lower bound of collection frmSystemEditor.StatusBar.Panels has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
					My.MyProject.Forms.lblSiteNote.StatusBar.Items[2].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1];
				}
				Module1.UpdateTreeSelection();
			}
			else
			{
				// can't determine channe
				Interaction.MsgBox("Can't jump to this channel.");
			}
			Activate();

		}

		private void grdLO_CellClick(object sender, DataGridViewCellEventArgs e)
		{

			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 5601


							Input:
							On Error Resume Next

							 */
			int intLock, intChan;
			int SelCol = e.ColumnIndex;
			int SelRow = e.RowIndex;
			{
				var withBlock = grdLO;
				if (SelCol == 5) // l/o column
				{
					// is this channel locked or unlock?
					if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(grdLO[SelCol, SelRow].Value, "L/O", false)))
					{
						intLock = 0;
						grdLO[SelCol, SelRow].Value = null;
					}
					else
					{
						intLock = 1;
						grdLO[SelCol, SelRow].Value = "L/O";
					}
					intChan = Conversions.ToInteger(Module1.ChanShadow[SelRow + 1, 1]);
					if (optMode[0].Checked == true) // conventional channel mode
					{
						Module1.ChanInfo[intChan, 5] = intLock.ToString();
					}
					else
					{
						Module1.ChanInfo[intChan, 3] = intLock.ToString();
					}

					UpdateSysEditor();
					Module1.blnChgSaved = false;
				}


			}

		}

		public void cmdRefresh_Click_1(object sender, EventArgs e)
		{
			if (Module1.blnDebug == false)
				;
			// Generates a list of locked out channels
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 6897


							Input:
							On Error Resume Next

							 */
			int lngSys, lngCnt, lngGroup;
			int j, lngNumChan, i, intParam;
			int intDupes;
			var strGroup = new string[278];
			bool blnConv;
			blnConv = optMode[0].Checked; // should this be in conv or trunked mode?
			grdLO.RowCount = 0;
			lngNumChan = 0;
			// count the number of channel that need to be done
			var loopTo = Module1.MaxChan;
			for (lngCnt = 1; lngCnt <= loopTo; lngCnt++)
			{
				if (!string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 9]) & blnConv & Module1.ChanInfo[lngCnt, 5] == "1")
				{
					lngNumChan = lngNumChan + 1;
				}
				else if (string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 9]) & !string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 10]) & blnConv == false & Module1.ChanInfo[lngCnt, 3] == "1")
				{
					lngNumChan = lngNumChan + 1;
				}
			}
			Module1.ChanShadow = new string[lngNumChan * 2 + 1, 32];
			// Copy all the channels we are interested in into the buffer
			intDupes = 0;
			var loopTo1 = Module1.MaxChan;
			for (lngCnt = 1; lngCnt <= loopTo1; lngCnt++)
			{
				if (blnConv == false)
				{
					if (string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 9]) & !string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 10]) & Module1.ChanInfo[lngCnt, 3] == "1") // TGID
					{
						// Copy channel to buffer, add origanol as index
						intDupes = intDupes + 1;
						Module1.ChanShadow[intDupes, 2] = Module1.ChanInfo[lngCnt, 2]; // freq/tgid
						Module1.ChanShadow[intDupes, 1] = lngCnt.ToString(); // store origanol position
						int argintIndex = lngCnt;
						Mod996.GetOwner(ref argintIndex);
						Module1.ChanShadow[intDupes, 3] = Module1.varSite[Module1.lngChanSys, 0, 0, 1];
						Module1.ChanShadow[intDupes, 4] = Module1.varSite[Module1.lngChanSys, Module1.lngChanGroup, 0, 1];
						Module1.ChanShadow[intDupes, 5] = Module1.ChanInfo[lngCnt, 1]; // tag
																					   // need to save system and group name as well
																					   // ChanShadow(intDupes, 9) = "" 'save tone
					}
				}
				else if (!string.IsNullOrEmpty(Module1.ChanInfo[lngCnt, 9]) & Module1.ChanInfo[lngCnt, 5] == "1") // conventional
				{
					// Copy channel to buffer, add origanol as index
					intDupes = intDupes + 1;
					Module1.ChanShadow[intDupes, 2] = Conversion.Val(Module1.ChanInfo[lngCnt, 2]).ToString();
					Module1.ChanShadow[intDupes, 1] = lngCnt.ToString(); // store origanol position
					Module1.ChanShadow[intDupes, 9] = Module1.ChanInfo[lngCnt, 9]; // save tone
					int argintIndex1 = lngCnt;
					Mod996.GetOwner(ref argintIndex1);
					Module1.ChanShadow[intDupes, 3] = Module1.varSite[Module1.lngChanSys, 0, 0, 1];
					Module1.ChanShadow[intDupes, 4] = Module1.varSite[Module1.lngChanSys, Module1.lngChanGroup, 0, 1];
					Module1.ChanShadow[intDupes, 5] = Module1.ChanInfo[lngCnt, 1]; // tag
				}
			}
			var best_value = new string[10];
			float best_j;
			var loopTo2 = lngNumChan - 1;
			for (i = 1; i <= loopTo2; i++)
			{
				for (intParam = 0; intParam <= 9; intParam++)

					best_value[intParam] = Module1.ChanShadow[i, intParam];
				best_j = i;
				var loopTo3 = lngNumChan;
				for (j = i + 1; j <= loopTo3; j++)
				{
					// sort by system, then group, then freq or TGID

					if (Operators.CompareString(Module1.ChanShadow[j, 3], best_value[3], false) < 0)
					{
						for (intParam = 0; intParam <= 9; intParam++)

							best_value[intParam] = Module1.ChanShadow[j, intParam];
						best_j = j;
					}
					else if ((Module1.ChanShadow[j, 3] ?? "") == (best_value[3] ?? "") & Operators.CompareString(Module1.ChanShadow[j, 4], best_value[4], false) < 0)
					{
						for (intParam = 0; intParam <= 9; intParam++)
							best_value[intParam] = Module1.ChanShadow[j, intParam];
						best_j = j;
					}
					else if ((Module1.ChanShadow[j, 3] ?? "") == (best_value[3] ?? "") & (Module1.ChanShadow[j, 4] ?? "") == (best_value[4] ?? "") & Operators.CompareString(Module1.ChanShadow[j, 1], best_value[1], false) < 0)
					{
						for (intParam = 0; intParam <= 9; intParam++)
							best_value[intParam] = Module1.ChanShadow[j, intParam];
						best_j = j;
					}
				}
				for (intParam = 0; intParam <= 9; intParam++)
				{
					Module1.ChanShadow[(int)Math.Round(best_j), intParam] = Module1.ChanShadow[i, intParam];

					Module1.ChanShadow[i, intParam] = best_value[intParam];
				}
			}

			{
				var withBlock = grdLO;
				withBlock.Rows.Clear();
				if (intDupes == 0)
				{
					return;
				}
				withBlock.RowCount = intDupes;

				lngSys = 0;
				lngGroup = 0;
				var loopTo4 = lngNumChan;
				for (lngCnt = 1; lngCnt <= loopTo4; lngCnt++)
				{
					// strbuff = ChanInfo(ChanDup(lngCnt), 10)
					// look up the system and group that this belongs to
					// GetOwner (ChanDup(lngCnt))
					grdLO[0, lngCnt - 1].Value = Conversion.Str(lngCnt);

					grdLO[1, lngCnt - 1].Value = Module1.ChanShadow[lngCnt, 3]; // sys name
					grdLO[2, lngCnt - 1].Value = Module1.ChanShadow[lngCnt, 4]; // grp name
					grdLO[3, lngCnt - 1].Value = Module1.ChanShadow[lngCnt, 5]; // tag

					if (blnConv)
					{
						double argdblFreq = Conversion.Val(Module1.ChanShadow[lngCnt, 2]);
						grdLO[4, lngCnt - 1].Value = Module1.FormatFreq(ref argdblFreq); // freq                 
					}
					else
					{
						grdLO[4, lngCnt - 1].Value = Module1.ChanShadow[lngCnt, 2];

					}
					grdLO[5, lngCnt - 1].Value = "L/O";
				}
			}
		}

		private void cmdBulkClear_Click_1(object sender, EventArgs e)
		{
			int Response;
			int intRow, intchan;


			Response = (int)Interaction.MsgBox("Are you sure you want to unlock all channels?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Question), "Unlock All?");
			if (Response != 6)
				return;
			// build an array of channels that need to be nuked

			var loopTo = grdLO.RowCount;
			for (intRow = 1; intRow <= loopTo; intRow++)
			{
				intchan = (int)Math.Round(Conversion.Val(Module1.ChanShadow[intRow, 1]));
				// is it trunked?
				if (string.IsNullOrEmpty(Module1.ChanInfo[intchan, 9]))
				{
					Module1.ChanInfo[intchan, 3] = "0";
				}
				else
				{
					Module1.ChanInfo[intchan, 5] = "0";
				}
				grdLO[5, intRow - 1].Value = null;
			}
			Module1.blnChgSaved = false;
			UpdateSysEditor();
		}

		private void cmdUnlock_Click_1(object sender, EventArgs e)
		{
			int Response;
			string strMsg;
			int intParam, intRow, intChan, intBuff;

			int[] iSelGrid = BuildGridArray();
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 15332


							Input:
							On Error Resume Next

							 */
			if (!(iSelGrid is Array))
				return;

			// do multi channel unlock, otherwise single channel
			intBuff = 0;
			// build an array of channels that need to be nuked
			var loopTo = Information.UBound(iSelGrid);
			for (intRow = 0; intRow <= loopTo; intRow++)
			{
				intChan = (int)Math.Round(Conversion.Val(Module1.ChanShadow[iSelGrid[intRow] + 1, 1]));
				// is it trunked?
				if (string.IsNullOrEmpty(Module1.ChanInfo[intChan, 9]))
				{
					Module1.ChanInfo[intChan, 3] = "0";
				}
				else
				{
					Module1.ChanInfo[intChan, 5] = "0";
				}
				grdLO[5, iSelGrid[intRow]].Value = null;

			}
			// Exit Sub

			UpdateSysEditor();
			Module1.blnChgSaved = false;
			grdLO.Focus();
		}

		private void cmdNuke_Click_1(object sender, EventArgs e)
		{
			int Response = 6;
			string strMsg;
			int intParam, intRow, intChan, intBuff;
			var NukeArray = new float[1001];
			int[] iSelGrid = BuildGridArray();
			if (!(iSelGrid is Array))
				return;
			strMsg = "Are you sure you want to delete the selected channels?";

			if ((int)ChkConf.CheckState == 1)
			{
				Response = (int)Interaction.MsgBox(strMsg, (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Question), "Delete channel(s)?");
			}
			intBuff = 0;
			// build an array of channels that need to be nuked
			var loopTo = Information.UBound(iSelGrid);
			for (intRow = 0; intRow <= loopTo; intRow++)
			{
				intChan = (int)Math.Round(Conversion.Val(Module1.ChanShadow[iSelGrid[intRow] + 1, 1]));
				for (intParam = 0; intParam <= Module1.MaxChanSetting; intParam++)
					Module1.ChanInfo[intChan, intParam] = null;
			}
			UpdateSysEditor();
			cmdRefresh_Click_1(cmdRefresh, new EventArgs());
			Module1.blnChgSaved = false;
		}
	}
}