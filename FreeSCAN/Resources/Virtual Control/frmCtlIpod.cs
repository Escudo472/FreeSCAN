using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmCtlIpod : Form
	{

		private string strFontName;
		private int intFontSize;
		private bool blnFontItalic;
		private bool blnFontBold, blnFontUl;
		private string strGrd;
		private double dblFontColour;
		private int[] intKeyHold = new int[101];
		private bool blnBusy;
		private int intLastMode;
		private int intCycle;
		private int intKeyID;
		private double dblLastJump; // last frequnecy jumped to

		public void LetCMDFinish()
		{
			var intVal = default(float);
			while (!(string.IsNullOrEmpty(Module1.strUserCMD) | intVal == 300000f))
			{
				intVal = intVal + 1f;
				Application.DoEvents();
			}
		}
		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			My.MyProject.Forms.frmCtlSetup.Visible = true;
			cmdStopCom_Click(cmdStopCom, new EventArgs());
		}


		private void cmdLink_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmCtlSetup.StartCOMMS();
			DrawWin();
		}

		private void cmdStopCom_Click(object eventSender, EventArgs eventArgs)
		{

			My.MyProject.Forms.frmCtlSetup.StopCOMMS();
			DrawWin();
		}

		private void Timer1_Timer()
		{

		}
		public void DrawWin()
		{
			// begin label
			int intCtl, intCnt;
			string strBuff;
			var blnTGID = default(bool);
			blnBusy = true;
			if (Module1.strRxSta[19] == "1")
			{
				if (picLowBatt.Visible == true)
				{
					picLowBatt.Visible = false;
				}
				else
				{
					picLowBatt.Visible = false;
				}
			}
			else
			{
				picLowBatt.Visible = false;
			}
			if (intCycle == 100)
			{
				intCycle = 0;
			}
			else
			{
				intCycle = intCycle + 1;
			}
			for (intCtl = 0; intCtl <= 5; intCtl++)
			{
				if (Module1.strDisplay[32] == "1" & intCtl == 1 & Strings.InStr(Module1.strDisplay[1], "PRI") == 0) // global pri mode on
				{
					Module1.strDisplay[1] = Module1.strDisplay[1] + "PRI ";
				}
				if (intCtl == 4 & Module1.strDisplay[30] == "1") // channel pri mode
				{
					Module1.strDisplay[4] = Module1.strDisplay[4] + " PRI";
				}
				lblDisp[(short)intCtl].Text = Module1.strDisplay[intCtl + 1];
				if (Conversions.ToBoolean(Strings.InStr(Module1.strDisplay[intCtl + 9], "*")))
				{
					lblDisp[(short)intCtl].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeBold(lblDisp[(short)intCtl].Font, true);
				}
				else
				{
					lblDisp[(short)intCtl].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeBold(lblDisp[(short)intCtl].Font, false);
				}

				if (intCtl < 3)
				{

					strBuff = "";
					// For intCtl1 = 1 To 16
					// If Mid(strDisplay(10 + intCtl), intCtl1, 1) = "*" Then
					// strBuff = strBuff & "-"
					// Else
					// strBuff = strBuff & " "
					// End If
					// Next intCtl1
					// lblCursor(intCtl) = strBuff

					strBuff = "";
				}
			}

			lblDisp[7].Text = Module1.strDisplay[31];
			picPause.Visible = Conversions.ToBoolean(Conversion.Val(Module1.strDisplay[21]));
			lblLO.Visible = Conversions.ToBoolean(Conversion.Val(Module1.strDisplay[27]));
			if (Module1.strDisplay[25] == "1")
			{
				picUpArrow.Visible = true;
			}
			else
			{
				picUpArrow.Visible = false;
			}
			if (Module1.strDisplay[26] == "1")
			{
				picDownArrow.Visible = true;
			}
			else
			{
				picDownArrow.Visible = false;
			}

			strBuff = Module1.strRxSta[1];
			if (Strings.Len(strBuff) == 8)
			{
				for (intCnt = 1; intCnt <= 8; intCnt++)
				{

					if (Information.IsNumeric(Strings.Mid(strBuff, intCnt, 1)) == false)
					{
						blnTGID = true;
					}
				}
			}
			else
			{
				blnTGID = true;
			}
			if (blnTGID == false)
			{

				strBuff = (Conversion.Val(strBuff) / 10000d).ToString();

				strBuff = Strings.Format(strBuff, "###0.0000") + " MHz";

				lblDisp[6].Text = strBuff;
			}

			else if (!string.IsNullOrEmpty(strBuff))
			{

				lblDisp[6].Text = "ID: " + strBuff;
			}
			else
			{
				lblDisp[6].Text = "";
			}
			// setup squelch
			switch (Conversion.Val(Module1.strRxSta[8]))
			{
				case 0d:
					PicLEDON.Visible = true;
					break;
				default:
					PicLEDON.Visible = false;
					break;
			}

			// If strRxSta(7) <> "" Then
			// If frmCtlIpod.Caption <> strRxSta(7) Then
			// frmCtlIpod.Caption = strRxSta(7)
			// End If
			// ElseIf Len(strRxSta(1)) > 1 Then
			// strBuff = strRxSta(1)
			// strBuff = Val(strBuff) / 10000
			// strBuff = Format(strBuff, "###0.0000") & "MHz"
			// If frmCtlIpod.Caption <> strBuff Then
			// frmCtlIpod.Caption = strBuff
			// End If
			// Else
			// If frmCtlIpod.Caption <> "iSCAN" Then
			// frmCtlIpod.Caption = "iSCAN"
			// End If
			// End If

			// Function
			if (Module1.strDisplay[28] == "1")
			{
				if (lblDisp[8].Text != "FUNC")
				{
					lblDisp[8].Text = "FUNC";
				}
				lblDisp[8].Visible = true;
			}
			else
			{
				lblDisp[8].Visible = false;
			}

			// Close Call
			if (Module1.strDisplay[22] == "1")
			{
				PicCC.Visible = true;
			}
			else
			{
				PicCC.Visible = false;
			}
			// Volume Level
			// If intCycle = 1 Then
			// sldVol.Value = Val(strDisplay(42))
			// sldSql.Value = Val(strDisplay(43))
			// End If
			blnBusy = false;
			// battery
			picLowBatt.Visible = Conversions.ToBoolean(Conversion.Val(Module1.strDisplay[19]));
			if (picLowBatt.Visible == false)
			{
				if (Conversion.Val(Module1.strDisplay[39]) >= 90d) // 100% full
				{
					picBatt[3].Visible = true;
					picBatt[0].Visible = false;
					picBatt[1].Visible = false;
					picBatt[2].Visible = false;
				}
				else if (Conversion.Val(Module1.strDisplay[39]) >= 60d)  // 75% full
				{
					picBatt[2].Visible = true;
					picBatt[0].Visible = false;
					picBatt[1].Visible = false;
					picBatt[3].Visible = false;
				}
				else if (Conversion.Val(Module1.strDisplay[39]) > 30d)  // 50% full
				{
					picBatt[1].Visible = true;
					picBatt[0].Visible = false;
					picBatt[3].Visible = false;
					picBatt[2].Visible = false;
				}
				else if (Conversion.Val(Module1.strDisplay[39]) <= 30d)  // less than 50% full
				{
					picBatt[0].Visible = true;
					picBatt[3].Visible = false;
					picBatt[1].Visible = false;
					picBatt[2].Visible = false;
				}
			}
			else // flash low bat warning
			{
				for (intCtl = 0; intCtl <= 3; intCtl++)
					picBatt[(short)intCtl].Visible = false;
			}
			// setup for signal level

			strBuff = Conversion.Val(Module1.strDisplay[29]).ToString();

			if (Conversion.Val(strBuff) == 0d)
			{
				var loopTo = picSigLvl.Count() - 1;
				for (intCtl = 0; intCtl <= loopTo; intCtl++)
					picSigLvl[(short)intCtl].Visible = false;
			}

			else if (Conversion.Val(strBuff) == 1d)
			{
				picSigLvl[0].Visible = true;
				picSigLvl[1].Visible = false;
				picSigLvl[2].Visible = false;
				picSigLvl[3].Visible = false;
				picSigLvl[4].Visible = false;
			}

			else if (Conversion.Val(strBuff) == 2d)
			{
				picSigLvl[1].Visible = true;
				picSigLvl[0].Visible = false;
				picSigLvl[2].Visible = false;
				picSigLvl[3].Visible = false;
				picSigLvl[4].Visible = false;
			}

			else if (Conversion.Val(strBuff) == 3d)
			{
				picSigLvl[2].Visible = true;
				picSigLvl[1].Visible = false;
				picSigLvl[0].Visible = false;
				picSigLvl[3].Visible = false;
				picSigLvl[4].Visible = false;
			}

			else if (Conversion.Val(strBuff) == 4d)
			{
				picSigLvl[3].Visible = true;
				picSigLvl[1].Visible = false;
				picSigLvl[2].Visible = false;
				picSigLvl[0].Visible = false;
				picSigLvl[4].Visible = false;
			}

			else if (Conversion.Val(strBuff) == 5d)
			{
				picSigLvl[4].Visible = true;
				picSigLvl[1].Visible = false;
				picSigLvl[2].Visible = false;
				picSigLvl[3].Visible = false;
				picSigLvl[0].Visible = false;
			}
		}
		private void frmCtlIpod_Load(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 9247


							Input:
							On Error Resume Next

							 */
			int intCnt;
			blnFontBold = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "CON1FontBold", "False"));
			strFontName = Interaction.GetSetting("FreeSCAN", "Settings", "CON1Font", "Fixedsys");
			intFontSize = (int)Math.Round(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "CON1FontSize", "12")));
			blnFontUl = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "CON1FontUL", "False"));
			blnFontItalic = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "CON1FontItalic", "False"));
			dblFontColour = Conversions.ToDouble(Interaction.GetSetting("FreeSCAN", "Settings", "CON1FontColour", 0x0.ToString()));
			ApplyFontStyle();
			// For intCnt = 0 To imgKey.Count - 1
			// imgKey(intCnt) = PicKeyUp(intCnt)
			// Next intCnt
		}

		// UPGRADE_NOTE: Form_Terminate was upgraded to Form_Terminate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		// UPGRADE_WARNING: frmCtlIpod event Form.Terminate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void Form_Terminate_Renamed()
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}

		private void frmCtlIpod_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}

		private void imgKey_Click(object eventSender, EventArgs eventArgs)
		{
			short index = imgKey.GetIndex((PictureBox)eventSender);
			// process a button pushed by the user
			string strKey;
			strKey = "";
			intKeyID = index;
			// imgKey(Index).Enabled = False
			if (index < 10) // numbers are sent directly
			{
				strKey = index + ",P";
			}
			else
			{
				switch (index)
				{
					case 19: // menu
						strKey = "M,P";
						break;
					case 28: // func
						strKey = "F,L";
						break;
					case 10: // hold
						strKey = "H,P";
						break;
					case 11: // scan
						strKey = "S,P";
						break;
					case 12: // lo
						strKey = "L,P";
						break;
					case 13: // power
						strKey = "P,P";
						break;
					case 14: // .no
						strKey = ".,P";
						break;
					case 15: // .yes
						strKey = "E,P";
						break;
					case 16: // +vol
						strKey = ">,P";
						break;
					case 17: // push vol
						strKey = "^,P";
						break;
					// If intKeyHold(17) = 1 Then 'unpush volume
					// strKey = "^,R"
					// intKeyHold(17) = 0
					// Else
					// strKey = "^,H"
					// intKeyHold(17) = 1
					// End If
					case 18: // -vol
						strKey = "<,P";
						break;
					case 20: // hold function key
						if (intKeyHold[20] == 1) // unpush
						{
							strKey = "F,R";
							intKeyHold[20] = 0;
						}
						else
						{
							strKey = "F,H";
							intKeyHold[20] = 1;
						}

						break;
					case 21: // cc on
						Module1.strUserCMD = "KEY,F,H";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,H,P";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,F,R";
						LetCMDFinish();
						break;
					case 22: // pri on
						Module1.strUserCMD = "KEY,F,H";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,1,P";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,F,R";
						LetCMDFinish();
						break;
					case 23: // wx
						Module1.strUserCMD = "KEY,F,H";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,2,P";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,F,R";
						LetCMDFinish();
						break;
					case 24: // srch
						Module1.strUserCMD = "KEY,F,H";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,S,P";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,F,R";
						LetCMDFinish();
						break;
					case 25: // recall
						Module1.strUserCMD = "KEY,F,H";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,7,P";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,F,R";
						LetCMDFinish();
						break;
					case 26: // rev
						Module1.strUserCMD = "KEY,F,H";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,.,P";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,F,R";
						LetCMDFinish();
						break;
					case 27: // att
						Module1.strUserCMD = "KEY,F,H";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,E,P";
						LetCMDFinish();
						Module1.strUserCMD = "KEY,F,R";
						LetCMDFinish();
						break;

				}
			}
			Module1.strUserCMD = "KEY," + strKey;
			// imgKey(Index).Enabled = True
		}

		private void imgKey_MouseDown(object eventSender, MouseEventArgs eventArgs)
		{
			short button = (short)((int)eventArgs.Button / 0x100000);
			short shift = (short)((int)ModifierKeys / 0x10000);
			float x = (float)Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsX(eventArgs.X);
			float y = (float)Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(eventArgs.Y);
			short index = imgKey.GetIndex((PictureBox)eventSender);
			// imgKey(Index).Picture = picKeyDown(Index).Picture
		}

		private void imgKey_MouseUp(object eventSender, MouseEventArgs eventArgs)
		{
			short button = (short)((int)eventArgs.Button / 0x100000);
			short shift = (short)((int)ModifierKeys / 0x10000);
			float x = (float)Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsX(eventArgs.X);
			float y = (float)Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(eventArgs.Y);
			short index = imgKey.GetIndex((PictureBox)eventSender);
			// imgKey(Index).Picture = PicKeyUp(Index).Picture
		}



		public void mnuEditExit_Click(object eventSender, EventArgs eventArgs)
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}


		public void ApplyFontStyle()
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 15737


							Input:
							On Error Resume Next

							 */
			int intCnt;
			var loopTo = lblDisp.Count() - 1;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
			{
				{
					var withBlock = lblDisp[(short)intCnt];
					withBlock.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeName(withBlock.Font, strFontName);
					withBlock.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeBold(withBlock.Font, blnFontBold);
					withBlock.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeItalic(withBlock.Font, blnFontItalic);
					withBlock.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeUnderline(withBlock.Font, blnFontUl);
					withBlock.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeSize(withBlock.Font, intFontSize);
					withBlock.ForeColor = ColorTranslator.FromOle((int)Math.Round(dblFontColour));
				}
				if (intCnt < 3)
				{
					// With lblCursor(intCnt)
					// .Font = strFontName
					// .FontSize = intFontSize
					// End With
				}
			}


			long localMakePositive() { long argintPos = intFontSize - 4; var ret = Module1.MakePositive(ref argintPos); return ret; }

			lblDisp[8].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeSize(lblDisp[8].Font, localMakePositive());


			long localMakePositive1() { long argintPos1 = intFontSize - 2; var ret = Module1.MakePositive(ref argintPos1); return ret; }

			lblDisp[4].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeSize(lblDisp[4].Font, localMakePositive1());


			long localMakePositive2() { long argintPos2 = intFontSize - 2; var ret = Module1.MakePositive(ref argintPos2); return ret; }

			lblDisp[5].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeSize(lblDisp[5].Font, localMakePositive2());


			long localMakePositive3() { long argintPos3 = intFontSize - 2; var ret = Module1.MakePositive(ref argintPos3); return ret; }

			lblDisp[6].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeSize(lblDisp[6].Font, localMakePositive3());

			// For intCnt = 0 To 2
			// lblCursor(intCnt).Top = lblDisp(intCnt + 1).Top + lblDisp(intCnt).Height + 10
			// Next intCnt
		}




		public void mnuQK_Click(object eventSender, EventArgs eventArgs)
		{
			short index = mnuQK.GetIndex((ToolStripMenuItem)eventSender);
			imgKey_Click(imgKey[index], new EventArgs());
		}


		private void JumpToolStripMenuItem_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.FreqJump.Visible = true;
		}

		private void EnableLoggingToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (Module1.blnEnableLog == false)
			{
				EnableLoggingToolStripMenuItem.Checked = true;
				Module1.blnEnableLog = true;
			}
			else
			{
				EnableLoggingToolStripMenuItem.Checked = false;
				Module1.blnEnableLog = false;
			}
		}

		private void OpenLogWindowToolStripMenuItem_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.frmLog.Visible = true;
		}

		private void LockoutToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,L,P";
		}

		private void EstablishLinkToolStripMenuItem_Click(object sender, EventArgs e)
		{
			cmdLink_Click(cmdLink, new EventArgs());
		}

		private void DisableLinkToolStripMenuItem_Click(object sender, EventArgs e)
		{
			cmdStopCom_Click(cmdStopCom, new EventArgs());
		}

		private void ChooseFontToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 19689


							Input:
							On Error Resume Next

							 */
			My.MyProject.Forms.frmCtlSetup.Timer_Renamed.Enabled = false;
			int intCnt;
			// UPGRADE_WARNING: CommonDialog variable was not upgraded Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="671167DC-EA81-475D-B690-7A40C7BF4A23"'
			{
				var withBlock = FontDialog1;
				withBlock.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeName(withBlock.Font, strFontName);
				withBlock.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeBold(withBlock.Font, blnFontBold);
				withBlock.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeItalic(withBlock.Font, blnFontItalic);
				withBlock.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeUnderline(withBlock.Font, blnFontUl);
				withBlock.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeSize(withBlock.Font, intFontSize);
				withBlock.ShowDialog();
				strFontName = withBlock.Font.Name;
				My.MyProject.Forms.frmCtlWin.CheckFont();
				blnFontBold = withBlock.Font.Bold;
				blnFontItalic = withBlock.Font.Italic;
				blnFontUl = withBlock.Font.Underline;
				intFontSize = (int)Math.Round(withBlock.Font.Size);
			}

			Interaction.SaveSetting("FreeSCAN", "Settings", "CON1FontBold", Conversions.ToString(blnFontBold));
			Interaction.SaveSetting("FreeSCAN", "Settings", "CON1Font", strFontName);
			Interaction.SaveSetting("FreeSCAN", "Settings", "CON1FontSize", intFontSize.ToString());
			Interaction.SaveSetting("FreeSCAN", "Settings", "CON1FontUL", Conversions.ToString(blnFontUl));
			Interaction.SaveSetting("FreeSCAN", "Settings", "CON1FontItalic", Conversions.ToString(blnFontItalic));

			ApplyFontStyle();
			My.MyProject.Forms.frmCtlSetup.Timer_Renamed.Enabled = true;
		}

		private void FontColourToolStripMenuItem_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.frmCtlSetup.Timer_Renamed.Enabled = false;

			{
				ref var withBlock = ref CommonDialogColor;
				withBlock.Color = ColorTranslator.FromOle((int)Math.Round(dblFontColour));
				withBlock.ShowDialog();
				dblFontColour = ColorTranslator.ToOle(withBlock.Color);
			}
			Interaction.SaveSetting("FreeSCAN", "Settings", "CON1FontColour", dblFontColour.ToString());
			ApplyFontStyle();
			My.MyProject.Forms.frmCtlSetup.Timer_Renamed.Enabled = true;
		}

		private void QK0_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,0,P";
		}

		private void QK1_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,1,P";
		}

		private void QK2_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,2,P";
		}

		private void QK3_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,3,P";
		}

		private void QK4_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,4,P";
		}

		private void Qk5_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,5,P";
		}

		private void QK6_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,6,P";
		}

		private void QK7_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,7,P";
		}

		private void QK8_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,8,P";
		}

		private void QK9_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,9,P";
		}

		private void ToolStripMenuItem2_Click(object sender, EventArgs e)
		{
			Opacity = 1d;
		}

		private void ToolStripMenuItem3_Click(object sender, EventArgs e)
		{
			Opacity = 0.75d;
		}

		private void ToolStripMenuItem4_Click(object sender, EventArgs e)
		{
			Opacity = 0.5d;
		}

		private void ToolStripMenuItem5_Click(object sender, EventArgs e)
		{
			Opacity = 0.3d;
		}

		private void AlwaysOnTopToolStripMenuItem_Click(object sender, EventArgs e)
		{
			{
				var withBlock = AlwaysOnTopToolStripMenuItem;
				if (withBlock.Checked == true)
				{
					withBlock.Checked = false;
					TopMost = false;
				}
				else
				{
					withBlock.Checked = true;
					TopMost = true;
				}
			}
		}

		private void MainMenu1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
		{

		}

		private void SetupAudioRecordingToolStripMenuItem_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.frmRecord.Visible = true;
		}
	}
}