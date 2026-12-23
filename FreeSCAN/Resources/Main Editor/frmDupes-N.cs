using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	public partial class frmDupeN_N
	{
		public string strMode, strType;

		public frmDupeN_N()
		{
			InitializeComponent();
			Frame1 = _Frame1;
			cmdJump = _cmdJump;
			cmdNuke = _cmdNuke;
			cmdCLose = _cmdCLose;
			ChkConf = _ChkConf;
			cmdRefresh = _cmdRefresh;
			chkPL = _chkPL;
			_Frame1.Name = "Frame1";
			_cmdJump.Name = "cmdJump";
			_cmdNuke.Name = "cmdNuke";
			_cmdCLose.Name = "cmdCLose";
			_ChkConf.Name = "ChkConf";
			_cmdRefresh.Name = "cmdRefresh";
			_chkPL.Name = "chkPL";
		}
		private void chkPL_CheckedChanged(object sender, EventArgs e)
		{

		}
		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			Close();
		}

		private void cmdJump_Click(object eventSender, EventArgs eventArgs)
		{

		}

		private void cmdNuke_Click(object eventSender, EventArgs eventArgs)
		{


		}

		private void cmdRefresh_Click(object eventSender, EventArgs eventArgs)
		{

		}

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
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 1219


							Input:
							On Error Resume Next

							 */
			varGrid = DupeGrid;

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


		private void cmdCLose_Click1(object sender, EventArgs e)
		{
			Visible = false;
		}

		private void cmdJump_Click_1(object sender, EventArgs e)
		{
			// This jumps the system editor to the correct system/channel
			int intChan;
			if (Module1.blnDebug == false)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2316


							Input:
							On Error Resume Next

							 */
			intChan = Module1.ChanDup[DupeGrid.SelectedRows[0].Index + 1];
			// if this is a deleted channel, exit now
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
				Module1.UpdateTreeSelection();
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
					My.MyProject.Forms.lblSiteNote.StatusBar.Items[1].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + " - " + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];
				}
				else
				{
					My.MyProject.Forms.lblSiteNote.StatusBar.Items[1].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1];
				}
			}

			else
			{
				// can't determine channe
				Interaction.MsgBox("Can't jump to this channel.");
			}
			Activate();
		}

		private void cmdRefresh_Click_1(object sender, EventArgs e)
		{
			My.MyProject.Forms.lblSiteNote.FindDupe(ref strMode, ref strType);
		}

		private void cmdNuke_Click_1(object sender, EventArgs e)
		{
			// Delete select row
			int intCnt, Response;
			int ChanIndex, intRow;
			int[] iSelRow = BuildGridArray();

			// Put things in right order

			if (!(iSelRow is Array))
			{
				Response = (int)Interaction.MsgBox("Please select the channel(s) you would like to delete.", MsgBoxStyle.Exclamation);
				return;
			}


			// delete multiple channels
			if ((int)ChkConf.CheckState == 1)
			{
				Response = (int)Interaction.MsgBox("Are you sure you wish to delete the selected channels?", (MsgBoxStyle)((int)MsgBoxStyle.Question + (int)MsgBoxStyle.YesNo));
			}
			else
			{
				Response = 6;
			}
			switch (Response)
			{
				case 6: // proceed with delete
					{
						var loopTo = Information.UBound(iSelRow);
						for (intRow = 0; intRow <= loopTo; intRow++)
						{
							ChanIndex = Module1.ChanDup[iSelRow[intRow] + 1];
							// clear the grid
							DupeGrid.Rows[iSelRow[intRow]].Visible = false;
							// delete the channel
							for (intCnt = 0; intCnt <= Module1.MaxChanSetting; intCnt++)
								Module1.ChanInfo[ChanIndex, intCnt] = null;
						}
						Module1.blnChgSaved = false;
						break;
					}
				case 7:
					return;
			}
		}

		private void cmdAutoNuke_Click(object sender, EventArgs e)
		{

		}
	}
}