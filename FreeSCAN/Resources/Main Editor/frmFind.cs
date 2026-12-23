using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace FreeSCAN
{
	internal partial class frmFind : Form
	{
		private bool bRestart = false; // Is this the second time find has been run?
		private void cmdCancelFind_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			My.MyProject.Forms.lblSiteNote.Enabled = true;
			if (My.MyProject.Forms.lblSiteNote.Visible == true)
				My.MyProject.Forms.lblSiteNote.Activate();

		}

		private void cmdFind_Click(object eventSender, EventArgs eventArgs)
		{
			int intSys;
			int intGroup;
			int intChan;
			string txtSearch;



			txtSearch = txtSearchString.Text;
			if (string.IsNullOrEmpty(txtSearch))
			{
				Interaction.MsgBox("Please specify the string you are searching for.");
				return;
			}
			intSys = Module1.intCurrentSys;
			intGroup = Module1.intCurrentGroup;

			// remove case
			string argstrSearch = txtSearchString.Text;
			txtSearch = CaseSel(ref argstrSearch);
			txtSearchString.Text = argstrSearch;
			// If optDirection(1).Checked = True Then 'search down
			// first find if its in the current group
			intChan = Module1.GetRealChan(ref Module1.intCurrentSys, ref Module1.intCurrentGroup, ref Module1.intCurrentChannel); // find the channel index for the present system
			if (intChan != 1)
			{
				int argintStartChan = intChan + 1;
				int argintDir = 1;
				intChan = SearchCurrGroup(ref intSys, ref intGroup, ref argintStartChan, ref txtSearch, ref argintDir); // tell the subroutine to go looking for it
			}
			else
			{
				int argintDir1 = 1;
				intChan = SearchCurrGroup(ref intSys, ref intGroup, ref intChan, ref txtSearch, ref argintDir1);
			}
			if (intChan > 0) // a channel was found, display
			{

				if (!string.IsNullOrEmpty(Module1.ChanInfo[intChan, 9])) // is this a conventional channel, if so it should have a tone present
				{
					// setup for the right system, group
					// find the system and group this belongs to
					for (intSys = 1; intSys <= Module1.MaxSystems; intSys++)
					{
						for (intGroup = 1; intGroup <= Module1.MaxGroups; intGroup++)
						{
							if (Conversion.Val(Module1.varSite[intSys, intGroup, 0, 5]) == 1d) // a site is found
							{
								// is this the one that belongs to the found channel
								if ((Module1.varSite[intSys, intGroup, 0, 10] ?? "") == (Module1.ChanInfo[intChan, 10] ?? ""))
								{
									// yes? then setup for this
									Module1.intCurrentSys = intSys;
									Module1.intCurrentGroup = intGroup;
									intGroup = Module1.MaxGroups;
									intSys = Module1.MaxSystems;
									// Exit For
								}
							}
						}
					}

					intChan = Module1.FindChanNum(ref intChan); // convert it back into a icc type channel number
																// intCurrentChannel = intChan
					string argMode = "CONVSYSGROUP";
					My.MyProject.Forms.lblSiteNote.ViewMode(ref argMode); // bring up the grid


					if (Module1.intCurrentGroup > 0)
					{
						My.MyProject.Forms.lblSiteNote.StatusBar.Items[1].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + " - " + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];
					}
					else
					{
						My.MyProject.Forms.lblSiteNote.StatusBar.Items[1].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1];
					}
					Module1.UpdateTreeSelection();

					long localMakePositive() { long argintPos = intChan - 1; var ret = Module1.MakePositive(ref argintPos); return ret; }

					long localMakePositive1() { long argintPos1 = intChan - 1; var ret = Module1.MakePositive(ref argintPos1); return ret; }

					My.MyProject.Forms.lblSiteNote.grdConvChan.CurrentCell = My.MyProject.Forms.lblSiteNote.grdConvChan[0, (int)localMakePositive1()];
					Module1.intCurrentChannel = intChan;

					return;
				}
				else // bring up a trunked system for display
				{
					// setup for the right system, group
					// find the system and group this belongs to
					for (intSys = 1; intSys <= Module1.MaxSystems; intSys++)
					{
						// need to insert an if state ment for speed optimization
						for (intGroup = 1; intGroup <= Module1.MaxGroups; intGroup++)
						{
							if (Conversion.Val(Module1.varSite[intSys, intGroup, 0, 5]) == 2d) // a site is found
							{
								// is this the one that belongs to the found channel
								if ((Module1.varSite[intSys, intGroup, 0, 10] ?? "") == (Module1.ChanInfo[intChan, 10] ?? ""))
								{
									// yes? then setup for this
									Module1.intCurrentSys = intSys;
									Module1.intCurrentGroup = intGroup;
									intGroup = Module1.MaxGroups;
									intSys = Module1.MaxSystems;
									break;
								}
							}
						}
					}

					intChan = Module1.FindChanNum(ref intChan); // convert it back into a icc type channel number

					string argMode1 = "GROUPTRUNK";
					My.MyProject.Forms.lblSiteNote.ViewMode(ref argMode1); // bring up the grid

					if (Module1.intCurrentGroup > 0)
					{
						My.MyProject.Forms.lblSiteNote.StatusBar.Items[1].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1] + " - " + Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 1];
					}
					else
					{
						My.MyProject.Forms.lblSiteNote.StatusBar.Items[1].Text = Module1.varSite[Module1.intCurrentSys, 0, 0, 1];
					}
					Module1.UpdateTreeSelection();
					Module1.intCurrentChannel = intChan;
					if (My.MyProject.Forms.lblSiteNote.grdTGID.RowCount >= Module1.intCurrentChannel)
					{
						long localMakePositive2() { long argintPos2 = Module1.intCurrentChannel - 1; var ret = Module1.MakePositive(ref argintPos2); return ret; }

						long localMakePositive3() { long argintPos3 = Module1.intCurrentChannel - 1; var ret = Module1.MakePositive(ref argintPos3); return ret; }

						My.MyProject.Forms.lblSiteNote.grdTGID.CurrentCell = My.MyProject.Forms.lblSiteNote.grdTGID[0, (int)localMakePositive3()];
					}
					return;
				}
			}
			else if (bRestart == false)
			{

				Module1.intCurrentSys = 1;
				Module1.intCurrentGroup = 1;
				Module1.intCurrentChannel = 0;
				bRestart = true;
				cmdFind_Click(cmdFind, new EventArgs());

				return;
			}
			else if (bRestart == true)
			{
				Interaction.MsgBox("Unable to find search term.", Constants.vbInformation, "Find");
				bRestart = false;
				return;
			}
			bRestart = false;
		}
		public string CaseSel(ref string strSearch)
		{
			string CaseSelRet = default;
			// this function sets the case sensitivety for searching
			if (chkCase.CheckState == 0)
			{

				CaseSelRet = Strings.UCase(strSearch);
			}
			else
			{


				CaseSelRet = strSearch;
			}

			return CaseSelRet;
		}

		// UPGRADE_WARNING: Form event frmFind.Activate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void frmFind_Activated(object eventSender, EventArgs eventArgs)
		{
			txtSearchString.Focus();
			txtSearchString.SelectionStart = 0;
			txtSearchString.SelectionLength = Strings.Len(txtSearchString.Text);
		}

		private void Form_Terminate_Renamed()
		{
			cmdCancelFind_Click(cmdCancelFind, new EventArgs());
		}

		public int SearchCurrGroup(ref int intSite, ref int intGroup, ref int intStartChan, ref string strSrch, ref int intDir)

		// site#,group#, intcurrentchannel equiv start position, search string, direction 1=up
		{
			int SearchCurrGroupRet = default;
			// searches the current site
			// returns the intcurrentchannel equivelant if found
			// otherwise returns -1
			int cnt;
			bool MatchFound = false;
			SearchCurrGroupRet = 0;
			if (intDir == 1) // search down
			{
				// now begin searching from here down

				var loopTo = Module1.MaxChan;
				for (cnt = intStartChan; cnt <= loopTo; cnt++) // search from this position down
				{
					// If IsNumeric(strSrch) = True Then strSrch = Val(strSrch)
					if (Strings.InStr(CaseSel(ref Module1.ChanInfo[cnt, 1]), strSrch, CompareMethod.Text) != 0 | Strings.InStr(Module1.ChanInfo[cnt, 2], strSrch, CompareMethod.Text) != 0 & Conversion.Val(strSrch) != 0d)
					{
						// we found the match
						SearchCurrGroupRet = cnt;
						cnt = Module1.MaxChan;
						MatchFound = true;
					}
					else if (Strings.InStr(CaseSel(ref Module1.ChanInfo[cnt, 14]), strSrch) != 0 | Strings.InStr(CaseSel(ref Module1.ChanInfo[cnt, 15]), strSrch) != 0 | Conversion.Val(strSrch) == Conversion.Val(Module1.ChanInfo[cnt, 2]) & Conversion.Val(strSrch) != 0d)
					// search paramaters
					{
						// we found the match
						SearchCurrGroupRet = cnt;
						cnt = Module1.MaxChan;
						MatchFound = true;
					}
				}
				// If Not MatchFound Then
				// 'Try searching the trunk frequencies
				// For cnt = 1 To UBound(strTrunkFreq) 'search from this position down
				// 'If IsNumeric(strSrch) = True Then strSrch = Val(strSrch)
				// If InStr(CaseSel(strTrunkFreq(cnt, 0)), strSrch, CompareMethod.Text) <> 0 Or InStr(ChanInfo(cnt, 4), strSrch, CompareMethod.Text) <> 0 _
				// And Val(strSrch) <> 0 Then
				// 'we found the match
				// SearchCurrGroup = cnt * -1 'returns a negative, referrering to a site
				// cnt = MaxChan
				// MatchFound = True
				// End If
				// Next cnt
				// End If
			}

			return SearchCurrGroupRet;
		}

		private void Timer1_Tick(object eventSender, EventArgs eventArgs)
		{
			if (My.MyProject.Forms.lblSiteNote.Visible == false)
			{
				if (My.MyProject.Forms.frmDupeN_N.Visible == true)
					My.MyProject.Forms.frmDupeN_N.Visible = false;
				Visible = false;
			}
		}

		private void txtSearchString_KeyPress(object eventSender, KeyPressEventArgs eventArgs)
		{
			short KeyAscii = (short)Strings.Asc(eventArgs.KeyChar);
			if (KeyAscii == 13)
			{
				cmdFind_Click(cmdFind, new EventArgs());
			}
			eventArgs.KeyChar = Strings.Chr(KeyAscii);
			if (KeyAscii == 0)
			{
				eventArgs.Handled = true;
			}
		}

		private void frmFind_FormClosing(object sender, FormClosingEventArgs e)
		{
			bRestart = false;
		}
	}
}