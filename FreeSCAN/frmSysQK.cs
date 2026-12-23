using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmSysQK : Form
	{
		private string[] strQKArray = new string[101];

		private void chkQK_MouseMove(object eventSender, MouseEventArgs eventArgs)
		{
			short button = (short)((int)eventArgs.Button / 0x100000);
			short shift = (short)((int)ModifierKeys / 0x10000);
			float x = (float)Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsX(eventArgs.X);
			float y = (float)Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(eventArgs.Y);
			short index = chkQK.GetIndex((CheckBox)eventSender);
			int cnt;
			// display any systems assigned to this qk
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 809


							Input:
							On Error Resume Next

							 */
			string[] ListArray;
			if (Conversion.Val(lblQK.Text) == index)
			{
				return;
			}
			lstQK.Items.Clear();

			lblQK.Text = index.ToString();
			if (!string.IsNullOrEmpty(strQKArray[index]))
			{
				ListArray = Strings.Split(strQKArray[index], Conversions.ToString(Strings.Chr(255)));
				var loopTo = Information.UBound(ListArray);
				for (cnt = 0; cnt <= loopTo; cnt++)

					lstQK.Items.Add(ListArray[cnt]);
			}
		}

		private void cmdAllOff_Click(object eventSender, EventArgs eventArgs)
		{
			int cnt;
			for (cnt = 0; cnt <= 99; cnt++)
				chkQK[(short)cnt].CheckState = CheckState.Unchecked;
		}

		private void cmdAllOn_Click(object eventSender, EventArgs eventArgs)
		{
			int cnt;
			for (cnt = 0; cnt <= 99; cnt++)
				chkQK[(short)cnt].CheckState = CheckState.Checked;
		}

		private void cmdAutoSel_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2128


							Input:
							On Error Resume Next

							 */
			int cnt;
			for (cnt = 0; cnt <= 99; cnt++)
			{
				if (chkQK[(short)cnt].Font.Bold == true)
				{
					chkQK[(short)cnt].CheckState = CheckState.Checked;
				}
				else
				{
					chkQK[(short)cnt].CheckState = CheckState.Unchecked;
				}
			}
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2635


							Input:
							On Error Resume Next

							 */
			Visible = false;
			if (My.MyProject.Forms.lblSiteNote.Visible == true)
			{
				My.MyProject.Forms.lblSiteNote.Activate();
			}
		}

		private void cmdOK_Click(object eventSender, EventArgs eventArgs)
		{
			// write settings to memory
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 3058


							Input:
							On Error Resume Next

							 */
			string strBuff;
			int cnt, intSite;
			int CtlID;
			strBuff = null;
			// reencodes QK status in uniden order
			for (cnt = 1; cnt <= 100; cnt++)
			{
				CtlID = cnt;
				if (cnt / 10d == Conversion.Int(cnt / 10d))
				{
					CtlID = CtlID - 10;
				}
				if ((int)chkQK[(short)CtlID].CheckState == 1)
				{
					strBuff = strBuff + "1";
				}
				else
				{
					strBuff = strBuff + "2";
				}
			}
			Module1.RadioSetting[12] = strBuff;
			cmdCancel_Click(cmdCancel, new EventArgs());
			strBuff = "LCIS!";
			string argintMessage = "New system quick key settings saved.";
			My.MyProject.Forms.lblSiteNote.DispStat(ref argintMessage);
		}

		public void initForm()
		{
			int intSite;
			int cnt, intPos;
			string strBuff, strQSL;
			string strBuff1;
			int CtlID, cnt1, intQK;
			string strName;
			if (Module1.blnDebug == false)
				;
			// loads all the quickkeys from memory in the checkboxes
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 4163


							Input:
							On Error Resume Next

							 */
			if (Strings.Len(Module1.RadioSetting[12]) != 100 | Information.IsNumeric(Module1.RadioSetting[12]) == false)
			{
				Module1.RadioSetting[12] = "1111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111111";
			}
			strQSL = Module1.RadioSetting[12];
			// rearrange the bits on the variable because the scanner stores them all screwed up


			for (cnt = 0; cnt <= 100; cnt++)
			{
				if (cnt / 10d != Conversion.Int(cnt / 10d))
				{
					strBuff = Conversion.Val(Strings.Mid(strQSL, cnt, 1)).ToString();
					if (strBuff == "1") // system on
					{
						chkQK[(short)cnt].CheckState = CheckState.Checked;
					}
					else
					{
						chkQK[(short)cnt].CheckState = CheckState.Unchecked;
					}
				}
			}
			for (cnt = 10; cnt <= 100; cnt += 10)
			{
				strBuff = Conversion.Val(Strings.Mid(strQSL, cnt, 1)).ToString();
				if (strBuff == "1") // system on
				{
					chkQK[(short)(cnt - 10)].CheckState = CheckState.Checked;
				}
				else
				{
					chkQK[(short)(cnt - 10)].CheckState = CheckState.Unchecked;
				}
			}
			// setup the qk preview array

			Array.Clear(strQKArray, 0, strQKArray.Length);
			for (cnt = 1; cnt <= Module1.MaxSystems; cnt++)
			{
				if (Module1.varSite[cnt, 0, 0, 3] == "1")
				{
					if (Information.IsNumeric(Module1.varSite[cnt, 0, 0, 4]) == true)
					{
						strName = Module1.varSite[cnt, 0, 0, 1] + " [CNV]";
						if (string.IsNullOrEmpty(strQKArray[(int)Math.Round(Conversion.Val(Module1.varSite[cnt, 0, 0, 4]))]))
						{
							strQKArray[(int)Math.Round(Conversion.Val(Module1.varSite[cnt, 0, 0, 4]))] = strName;
						}
						else
						{
							strQKArray[(int)Math.Round(Conversion.Val(Module1.varSite[cnt, 0, 0, 4]))] = strQKArray[(int)Math.Round(Conversion.Val(Module1.varSite[cnt, 0, 0, 4]))] + Strings.Chr(255) + strName;
						}
					}
				}
				else if (Conversion.Val(Module1.varSite[cnt, 0, 0, 3]) > 1d)  // actions for a trunked ssytem
				{
					// search for any sites within that system and add to the array
					for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
					{

						if (Information.IsNumeric(Module1.varSite[cnt, intSite, 0, 2]) == true & Module1.varSite[cnt, intSite, 0, 5] == "3")
						{

							intQK = Conversions.ToInteger(Module1.varSite[cnt, intSite, 0, 2]);

							strName = Module1.varSite[cnt, intSite, 0, 1] + " " + "[" + Module1.SiteType[(int)Math.Round(Conversion.Val(Module1.varSite[cnt, intSite, 0, 9])), 1] + "] ";
							if (string.IsNullOrEmpty(strQKArray[intQK]))
							{
								strQKArray[intQK] = strName;
							}
							else
							{
								strQKArray[intQK] = strQKArray[intQK] + Strings.Chr(255) + strName;
							}
						}
					}
				}
			}
			// setup up checkboxes
			for (cnt = 0; cnt <= 99; cnt++)
			{
				chkQK[(short)cnt].Text = cnt.ToString();
				if (string.IsNullOrEmpty(strQKArray[cnt]))
				{
					chkQK[(short)cnt].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeBold(chkQK[(short)cnt].Font, false);
				}
				else
				{
					chkQK[(short)cnt].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeBold(chkQK[(short)cnt].Font, true);
				}
			}


		}

		// UPGRADE_NOTE: Form_Terminate was upgraded to Form_Terminate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		// UPGRADE_WARNING: frmSysQK event Form.Terminate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void Form_Terminate_Renamed()
		{
			cmdCancel_Click(cmdCancel, new EventArgs());
		}
	}
}