using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace FreeSCAN
{
	internal partial class frmJust : Form
	{


		private void CancelButton_Click()
		{

		}
		public string Justify(ref string strName, ref string strDir)
		{
			string JustifyRet = default;
			// justifies a 16-char long string
			JustifyRet = null;

			strName = Strings.Trim(strName);
			int intPos, intLen;
			int intCnt;
			string strBuff;
			strBuff = null;
			intLen = Strings.Len(strName);
			if (intLen == 16)
			{
				JustifyRet = strName;
				return JustifyRet;
			}
			else if (intLen == 0)
			{
				JustifyRet = "";
				return JustifyRet;
			}
			switch (strDir ?? "")
			{
				case "L": // left just
					JustifyRet = strName;
					break;
				case "C": // center just
					{
						intPos = 16 - intLen;
						intPos = (int)Math.Round(Conversion.Int(intPos / 2d));
						var loopTo = intPos;
						for (intCnt = 1; intCnt <= loopTo; intCnt++)
							strBuff = strBuff + " ";
						JustifyRet = strBuff + strName;
						break;
					}
				case "R": // right just
					{
						intPos = 16 - intLen;
						var loopTo1 = intPos;
						for (intCnt = 1; intCnt <= loopTo1; intCnt++)
							strBuff = strBuff + " ";

						JustifyRet = strBuff + strName;
						break;
					}
			}

			return JustifyRet;
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			My.MyProject.Forms.lblSiteNote.Visible = true;
			My.MyProject.Forms.lblSiteNote.Enabled = true;
			My.MyProject.Forms.lblSiteNote.Activate();
		}

		private void cmdOK_Click(object eventSender, EventArgs eventArgs)
		{
			// Justify channel names

			string strDir;
			int lngSys, lngChan, lngGroup;
			strDir = null;
			if (optJust[0].Checked == true)
				strDir = "L";
			if (optJust[1].Checked == true)
				strDir = "C";
			if (optJust[2].Checked == true)
				strDir = "R";
			if (optJustSel[0].Checked == true) // justify selected channels
			{
			}

			else if (optJustSel[1].Checked == true)  // justify channels within this group
			{
				var loopTo = Module1.MaxChan;
				for (lngChan = 1; lngChan <= loopTo; lngChan++)
				{
					if ((Module1.ChanInfo[lngChan, 10] ?? "") == (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10] ?? "")) // justify this name
					{

						Module1.ChanInfo[lngChan, 1] = Justify(ref Module1.ChanInfo[lngChan, 1], ref strDir);
					}
				}
			}
			else if (optJustSel[2].Checked == true)  // justify current system
			{
				for (lngGroup = 1; lngGroup <= Module1.MaxGroups; lngGroup++)
				{
					if (Module1.varSite[Module1.intCurrentSys, lngGroup, 0, 5] == "1" | Module1.varSite[Module1.intCurrentSys, lngGroup, 0, 5] == "2")
					{
						var loopTo1 = Module1.MaxChan;
						for (lngChan = 1; lngChan <= loopTo1; lngChan++)
						{
							if ((Module1.ChanInfo[lngChan, 10] ?? "") == (Module1.varSite[Module1.intCurrentSys, lngGroup, 0, 10] ?? "")) // justify this name
							{

								Module1.ChanInfo[lngChan, 1] = Justify(ref Module1.ChanInfo[lngChan, 1], ref strDir);
							}
						}
					}
				}
			}
			else if (optJustSel[3].Checked == true)  // global justify
			{
				for (lngSys = 1; lngSys <= Module1.MaxSystems; lngSys++)
				{
					if (!string.IsNullOrEmpty(Module1.varSite[lngSys, 0, 0, 3]))
					{
						for (lngGroup = 1; lngGroup <= Module1.MaxGroups; lngGroup++)
						{
							if (Module1.varSite[lngSys, lngGroup, 0, 5] == "1" | Module1.varSite[lngSys, lngGroup, 0, 5] == "2")
							{
								var loopTo2 = Module1.MaxChan;
								for (lngChan = 1; lngChan <= loopTo2; lngChan++)
								{
									if ((Module1.ChanInfo[lngChan, 10] ?? "") == (Module1.varSite[lngSys, lngGroup, 0, 10] ?? "")) // justify this name
									{

										Module1.ChanInfo[lngChan, 1] = Justify(ref Module1.ChanInfo[lngChan, 1], ref strDir);
									}
								}
							}
						}
					}
				}
			}
			// redraw grids if needed
			if (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5] == "1")
			{
				// redraw convgroup
				My.MyProject.Forms.lblSiteNote.LoadConvChanGrid();
			}
			else if (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5] == "2")
			{
				My.MyProject.Forms.lblSiteNote.LoadTrunkChanGrid();
			}
			Module1.blnChgSaved = false;
			cmdCancel_Click(cmdCancel, new EventArgs());
		}
	}
}