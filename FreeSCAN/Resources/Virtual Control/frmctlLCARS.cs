using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmCtlLCARS : Form
	{

		private string strFontName;
		private int intFontSize;
		private bool blnFontItalic;
		private bool blnFontBold, blnFontUl;
		private string strGrd;
		private double dblFontColour;
		private int[] intKeyHold = new int[101];
		private bool blnBusy;

		private int intKeyID;
		private double dblLastJump; // last frequnecy jumped to
		private string strTimeoutTitle;
		public void LetCMDFinish()
		{
			var intVal = default(float);
			while (!(string.IsNullOrEmpty(Module1.strUserCMD) | intVal == 300000f))
			{
				intVal = intVal + 1f;
				Application.DoEvents();
			}
		}
		public void InsertSig(ref double dblFreq, ref short intRSSI)
		{
			// This creates a little graphic circle
			// showing what frequency and signal strength were
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 893


							Input:
							On Error Resume Next

							 */
			int intMaxRight, intMaxLeft, intTop;
			int intBottom, intIdx;
			intMaxLeft = 399;
			intMaxRight = 530;
			intTop = 46;
			intBottom = 109;
			intIdx = shpSig.UBound();
			if (intRSSI < 6)
			{
				intRSSI = (short)(intRSSI * 200);
			}

			if (intIdx > 600) // too many shapes, clear them
			{
				ClearShapes();
				intIdx = shpSig.UBound();
			}
			intIdx = intIdx + 1;
			shpSig.Load((short)intIdx);
			{
				var withBlock = shpSig[(short)intIdx];
				withBlock.Left = (int)Math.Round(intMaxLeft + (dblFreq - 27d) / 929d * (intMaxRight - intMaxLeft));
				withBlock.Top = (int)Math.Round(intBottom - intRSSI / 1024d * (intBottom - intTop));
				withBlock.Visible = true;
			}

		}
		public void ClearShapes()
		{
			// wipes out all the little sig indicator
			while (shpSig.UBound() != 0)
				shpSig.Unload(shpSig.UBound());
		}
		private void cmdClose_Click()
		{
			cmdStopCom_Click();

			Visible = false;
			My.MyProject.Forms.frmCtlSetup.Visible = true;
		}

		private void cmdLink_Click()
		{
			My.MyProject.Forms.frmCtlSetup.StartCOMMS();
			Refresh();
		}

		private void cmdStopCom_Click()
		{

			My.MyProject.Forms.frmCtlSetup.StopCOMMS();
			Refresh();
		}


		public void DrawWin()
		{
			// begin label

			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2222


							Input:
							On Error Resume Next

							 */
			int intCtl1, intCtl, intCnt;
			string strBuff;
			bool blnTGID;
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

					lblCursor[(short)intCtl].Text = strBuff;

					strBuff = "";
				}
			}

			// max 5
			// signal strength
			if (Module1.strDisplay[49] == "0")
			{
				shpIndicate[0].Width = (int)Math.Round(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsX(Conversion.Val(Module1.strDisplay[29]) * 303d));
			}
			else
			{
				// 1530 max


				long localMakePositive() { long argintPos = (long)Math.Round(Conversion.Val(Module1.strDisplay[49]) * 1.49d); var ret = Module1.MakePositive(ref argintPos); return ret; }

				shpIndicate[0].Width = (int)Math.Round(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsX(localMakePositive()));
			}
			lblDisp[7].Text = Module1.strDisplay[31];
			picHOld.Visible = Conversions.ToBoolean(Conversion.Val(Module1.strDisplay[21]));
			PicLO.Visible = Conversions.ToBoolean(Conversion.Val(Module1.strDisplay[27]));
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

			if (Strings.InStr(strBuff, ".") != 0)
			{
				blnTGID = false;
			}
			else
			{
				blnTGID = true;
			}
			if (blnTGID == false)
			{

				if (Conversion.Val(strBuff) > 1200d)
				{

					strBuff = (Conversion.Val(strBuff) / 10000d).ToString();
				}

				strBuff = Strings.Format(Conversion.Val(strBuff), "###0.0000") + " MHz";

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
					PicOnline1.Visible = true;
					PicOnline2.Visible = true;
					break;
				default:
					PicOnline1.Visible = false;
					PicOnline2.Visible = false;
					break;
			}
			// signal strength
			if (Conversion.Val(Module1.strDisplay[49]) > 0d)
			{
				lblDisp[9].Text = Module1.strDisplay[49];
			}
			else
			{
				lblDisp[9].Text = Module1.strDisplay[28];
			}
			if (!string.IsNullOrEmpty(Module1.strRxSta[7]))
			{
				if ((Text ?? "") != (Module1.strRxSta[7] ?? ""))
				{
					Text = Module1.strRxSta[7];
				}
			}
			else if (Strings.Len(Module1.strRxSta[1]) > 1)
			{

				strBuff = Module1.strRxSta[1];

				if (Conversion.Val(strBuff) > 1200d)
				{

					strBuff = (Conversion.Val(strBuff) / 10000d).ToString();
				}

				if (Conversion.Val(strBuff) > 0d & Conversion.Val(strBuff) < 1d)
				{

					strBuff = (Conversion.Val(strBuff) * 10000d).ToString();
				}

				strBuff = Strings.Format(Conversion.Val(strBuff), "###0.0000") + "MHz";

				if ((Text ?? "") != (strBuff ?? ""))
				{

					Text = strBuff;
				}
			}
			else if (Text != "LCARS Control")
			{
				Text = "LCARS Control";
			}
			shpIndicate[2].Width = (int)Math.Round(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsX(Conversion.Val(Module1.strDisplay[39]) * 15.15d));

			lblBat.Text = Strings.Format(Conversion.Val(Module1.strDisplay[38]), "#0.0") + " V";
			// apco

			shpIndicate[1].Width = (int)Math.Round(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsX(Conversion.Val(Module1.strDisplay[41]) * 15.3d));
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
			// Need to implenet 22 Close Call ICON
			// Close Call
			if (Module1.strDisplay[45] == "1")
			{
				PicCC.Visible = true;
			}
			else
			{
				PicCC.Visible = false;
			}
			// Alert
			if (Module1.strDisplay[46] == "1")
			{
				picAlertLED.Visible = true;
			}
			else
			{
				picAlertLED.Visible = false;
			}
			// Volume Level
			shpIndicate[3].Width = (int)Math.Round(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsX(Conversion.Val(Module1.strDisplay[42]) * 52.24d));
			shpIndicate[4].Width = (int)Math.Round(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsX(Conversion.Val(Module1.strDisplay[43]) * 81.63d));
			if (Module1.strDisplay[22] == "1") // close call active
			{
				picCloseCallACt.Visible = true;
			}
			else
			{
				picCloseCallACt.Visible = false;
			}
			// Weather alert
			if (Module1.strDisplay[20] == "1")
			{
				picWX.Visible = true;
			}
			else
			{
				picWX.Visible = false;
			}
			// crypto alarm
			if (Module1.strDisplay[44] == "1")
			{
				picENC.Visible = true;
			}
			else
			{
				picENC.Visible = false;
			}

			blnBusy = false;
			picLowBatt.Visible = Conversions.ToBoolean(Conversion.Val(Module1.strDisplay[19]));

		}


		private void frmCtlLCARS_Activated(object eventSender, EventArgs eventArgs)
		{
			mnuEnableLog.Checked = Module1.blnEnableLog;
		}

		private void frmCtlLCARS_Load(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 10733


							Input:
							On Error Resume Next

							 */
			int intCnt;
			blnFontBold = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "CONFont1Bold", "False"));
			strFontName = Interaction.GetSetting("FreeSCAN", "Settings", "CONFont1", "MS Sans Serif");
			intFontSize = (int)Math.Round(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "CONFont1Size", "12")));
			blnFontUl = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "CONFont1UL", "False"));
			blnFontItalic = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "CONFont1Italic", "False"));
			dblFontColour = Conversions.ToDouble(Interaction.GetSetting("FreeSCAN", "Settings", "CONFont1Colour", 0x99FF.ToString()));
			ApplyFontStyle();
			// For intCnt = 0 To imgKey.Count - 1
			// imgKey(intCnt) = PicKeyUp(intCnt)
			// Next intCnt

		}
		private void Form_Terminate_Renamed()
		{
			cmdClose_Click();
		}

		private void frmCtlLCARS_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			cmdClose_Click();
		}



		private void imgClearALl_Click(object eventSender, EventArgs eventArgs)
		{
			ClearShapes();
		}

		private void imgKey_Click(object eventSender, EventArgs eventArgs)
		{
			short index = imgKey.GetIndex((PictureBox)eventSender);
			// process a button pushed by the user
			string strKey;
			strKey = null;
			intKeyID = index;
			// imgKey(Index).Enabled = False
			if (My.MyProject.Forms.frmCtlSetup.blnCommsUp == false & index != 30)
				return;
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
					case 25: // menu on torpedo
						strKey = "M,P";
						break;
					case 28: // func
						strKey = "F,L";
						break;
					case 10: // hold
						strKey = "H,P";
						break;
					case 31: // scan,bottom
						strKey = "S,P";
						break;
					case 11: // scan
						strKey = "S,P";
						break;
					case var @case when @case == (short)31: // scan, bottom
						strKey = "S,P";
						break;
					case 32: // hold, bottom
						strKey = "H,P";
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
					case 21: // +Vol
						Module1.strUserCMD = "+VOL";
						break;
					case 22: // -Vol
						Module1.strUserCMD = "-VOL";
						break;
					case 23: // -Sql
						Module1.strUserCMD = "-SQL";
						break;
					case 24: // +Sql
						Module1.strUserCMD = "+SQL";
						break;
					case 29: // stop comms
						cmdStopCom_Click();
						break;
					case 30: // start comm
						cmdLink_Click();
						break;
					case 33: // push backlight
						Module1.strUserCMD = "KEY,!,P";
						LetCMDFinish();
						break;
					case 34: // jump to freq
						mnuEditJump_Click(mnuEditJump, new EventArgs());
						break;
					case 35: // power of
						Module1.strUserCMD = "POF";
						LetCMDFinish();
						cmdStopCom_Click();
						break;
					case 26: // close call
						Module1.strUserCMD = "JPM,CC_MODE,";
						break;
					// LetCMDFinish
					case 27: // custom search
						Module1.strUserCMD = "JPM,CTM_MODE";
						break;
					// LetCMDFinish
					case 36: // PUBLIC SAFETY
						Module1.strUserCMD = "JPM,SVC_MODE";
						break;
					// LetCMDFinish
					case 37: // cWX
						Module1.strUserCMD = "JPM,WX_MODE,NORMAL";
						break;
					// LetCMDFinish
					case 38: // ham
						Module1.strUserCMD = "JPM,SVC_MODE,HAM";
						break;
					// LetCMDFinish
					case 39: // MARINE
						Module1.strUserCMD = "JPM,SVC_MODE,Marine";
						break;
					// LetCMDFinish
					case 40: // CB
						Module1.strUserCMD = "JPM,SVC_MODE,CB";
						break;
					// LetCMDFinish
					case 41: // FRS
						Module1.strUserCMD = "JPM,SVC_MODE,FRS/GMRS";
						break;
					// LetCMDFinish
					case 42: // AIR
						Module1.strUserCMD = "JPM,SVC_MODE,Air";
						break;
					// LetCMDFinish
					case 43: // MIL
						Module1.strUserCMD = "JPM,SVC_MODE,Military";
						break;
					// LetCMDFinish
					case 44: // MIL
						Module1.strUserCMD = "JPM,SVC_MODE,Military";
						break;
					// LetCMDFinish
					case 45: // MIL
						Module1.strUserCMD = "JPM,SVC_MODE,Military";
						break;
					// LetCMDFinish
					case 46: // FTO
						Module1.strUserCMD = "JPM,FTO_MODE";
						break;
						// LetCMDFinish
				}
			}
			if (!string.IsNullOrEmpty(strKey))
			{
				Module1.strUserCMD = "KEY," + strKey;
			}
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
			cmdClose_Click();
		}

		public void mnuEditFont_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 19107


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
				CheckFont();
				blnFontBold = withBlock.Font.Bold;
				blnFontItalic = withBlock.Font.Italic;
				blnFontUl = withBlock.Font.Underline;
				intFontSize = (int)Math.Round(withBlock.Font.Size);
			}

			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFont1Bold", Conversions.ToString(blnFontBold));
			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFont1", strFontName);
			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFont1Size", intFontSize.ToString());
			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFont1UL", Conversions.ToString(blnFontUl));
			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFont1Italic", Conversions.ToString(blnFontItalic));

			ApplyFontStyle();
			My.MyProject.Forms.frmCtlSetup.Timer_Renamed.Enabled = true;
		}
		public void CheckFont()
		{
			// checks to make sure the user didn't pick a silly font like wingdings
			int Response;
			if (Strings.InStr(strFontName, "Wingdings") != 0)
			{
				Response = (int)Interaction.MsgBox("You have selected the Wingdings font, which is a silly and somewhat inappropiate choice. Would you like FreeSCAN to automatically select a more reasonable and average font for you?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Question), "Odd font choice");
				if (Response == 6) // yes?
				{
					strFontName = "Arial";
				}
			}
		}
		public void ApplyFontStyle()
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 21804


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
					{
						var withBlock1 = lblCursor[(short)intCnt];
						withBlock1.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeName(withBlock1.Font, strFontName);
						withBlock1.Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeSize(withBlock1.Font, intFontSize);
					}
				}
			}


			long localMakePositive() { long argintPos1 = intFontSize - 4; var ret = Module1.MakePositive(ref argintPos1); return ret; }

			lblDisp[8].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeSize(lblDisp[8].Font, localMakePositive());


			long localMakePositive1() { long argintPos2 = intFontSize - 2; var ret = Module1.MakePositive(ref argintPos2); return ret; }

			lblDisp[4].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeSize(lblDisp[4].Font, localMakePositive1());


			long localMakePositive2() { long argintPos3 = intFontSize - 2; var ret = Module1.MakePositive(ref argintPos3); return ret; }

			lblDisp[5].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeSize(lblDisp[5].Font, localMakePositive2());


			long localMakePositive3() { long argintPos4 = intFontSize - 2; var ret = Module1.MakePositive(ref argintPos4); return ret; }

			lblDisp[6].Font = Microsoft.VisualBasic.Compatibility.VB6.Support.FontChangeSize(lblDisp[6].Font, localMakePositive3());
			// lblHold.ForeColor = dblFontColour
			for (intCnt = 0; intCnt <= 2; intCnt++)
				lblCursor[(short)intCnt].Top = (int)Math.Round(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsY(Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(lblDisp[(short)(intCnt + 1)].Top) + Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(lblDisp[(short)intCnt].Height) + 10d));
		}

		public void mnuEditFontColor_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmCtlSetup.Timer_Renamed.Enabled = false;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 24142


							Input:
							On Error Resume Next

							 */
			{
				var withBlock = ColorDialog1;
				withBlock.Color = ColorTranslator.FromOle((int)Math.Round(dblFontColour));
				withBlock.ShowDialog();
				dblFontColour = ColorTranslator.ToOle(withBlock.Color);
			}
			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFont1Colour", dblFontColour.ToString());
			ApplyFontStyle();
			My.MyProject.Forms.frmCtlSetup.Timer_Renamed.Enabled = true;
		}

		private void TmrGraphics_Timer()
		{
			// flash low battery on/off

		}

		public void mnuEditJump_Click(object eventSender, EventArgs eventArgs)
		{
			double dblFreq;
			string strBuff;
			strBuff = Interaction.InputBox("Please enter the frequency you would like to jump to", "Jump To Frequency", dblLastJump.ToString());
			dblFreq = Conversion.Val(strBuff);
			if (!string.IsNullOrEmpty(strBuff) & Information.IsNumeric(dblFreq) == true)
			{

				string localMakeItKosherFreqSilent() { string arginputfreq = dblFreq.ToString(); var ret = Module1.MakeItKosherFreqSilent(ref arginputfreq); dblFreq = Conversions.ToDouble(arginputfreq); return ret; }

				dblFreq = Conversion.Val(localMakeItKosherFreqSilent());
				dblLastJump = dblFreq;
				Module1.strUserCMD = "QSH," + dblFreq * 10000d + ",,,,,,,,";
			}
		}

		public void mnuEditViewLog_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmLog.Visible = true;
		}

		public void mnuEnableLog_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnEnableLog == false)
			{
				mnuEnableLog.Checked = true;
				Module1.blnEnableLog = true;
			}
			else
			{
				mnuEnableLog.Checked = false;
				Module1.blnEnableLog = false;
			}
		}

		public void mnuToolsNegDlyEnable_Click(object eventSender, EventArgs eventArgs)
		{
			if (mnuToolsNegDlyEnable.Checked == true)
			{
				mnuToolsNegDlyEnable.Checked = false;
			}
			else
			{
				mnuToolsNegDlyEnable.Checked = true;
			}
			My.MyProject.Forms.frmCtlSetup.blnNegDelay = mnuToolsNegDlyEnable.Checked;
			Interaction.SaveSetting("FreeSCAN", "Settings", "EnableNegDelay", Conversions.ToString(mnuToolsNegDlyEnable.Checked));
		}
		public void UpdateMenuCaption()
		{

			strTimeoutTitle = "Set Delay Time... (";

			mnuToolsNegDlyTime.Text = strTimeoutTitle + Conversion.Val(My.MyProject.Forms.frmCtlSetup.sngMaxScanTime.ToString()) + " Seconds)";
		}

		public void mnuToolsNegDlyTime_Click(object eventSender, EventArgs eventArgs)
		{
			float sngTime;
			string strBuff;

			strBuff = Interaction.InputBox("Please enter the negative delay timeout. Must be at least 3 seconds for the 246. Enter 0 to disable.", "Enter Delay Time", My.MyProject.Forms.frmCtlSetup.sngMaxScanTime.ToString());

			if (string.IsNullOrEmpty(strBuff))
				return;

			sngTime = (float)Conversion.Val(strBuff);
			if (sngTime < 1f)
			{
				sngTime = 0f;
			}

			My.MyProject.Forms.frmCtlSetup.sngMaxScanTime = sngTime;
			Interaction.SaveSetting("FreeSCAN", "Settings", "MaxScanTime", sngTime.ToString());
			UpdateMenuCaption();
		}

		private void sldSql_Change()
		{
			var intVal = default(float);
			// strDisplay(43) = sldSql.Value
			if (blnBusy == true)
			{
				while (!(blnBusy == false | intVal >= 125000f))
				{
					intVal = intVal + 1f;
					Application.DoEvents();
				}
			}

			if (My.MyProject.Forms.frmCtlSetup.BaseStation(ref Module1.strMDL) == false)
			{
				intVal = (float)Conversion.Int((double)intVal / 1.26d);
			}
			// intVal = sldSql.Value
			Module1.strUserCMD = "SQL," + intVal;
			Module1.strDisplay[43] = intVal.ToString();

		}

		private void sldVol_Change()
		{
			var intVal = default(float);
			// strDisplay(42) = sldVol.Value
			if (blnBusy == true)
			{
				while (!(blnBusy == false | intVal >= 125000f))
				{
					intVal = intVal + 1f;
					Application.DoEvents();
				}
			}

			// intVal = sldVol.Value

			if (My.MyProject.Forms.frmCtlSetup.BaseStation(ref Module1.strMDL) == false)
			{
				intVal = Conversion.Int(intVal / 2f);
			}

			// strUserCMD = "VOL," & sldVol.Value
			// strDisplay(42) = sldVol.Value


		}
		public void mnuJCC_Click(object eventSender, EventArgs eventArgs)
		{
			Module1.strUserCMD = "JPM,CC_MODE";
		}

		public void mnuJCust_Click(object eventSender, EventArgs eventArgs)
		{
			Module1.strUserCMD = "JPM,CTM_MODE";
		}

		public void mnuJFTO_Click(object eventSender, EventArgs eventArgs)
		{
			Module1.strUserCMD = "JPM,FTO_MODE";
		}

		public void mnuJScan_Click(object eventSender, EventArgs eventArgs)
		{
			Module1.strUserCMD = "JPM,SCN_MODE";
		}


		private void _mnuJServ_1_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,PublicSafety";
		}

		private void _mnuJServ_2_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,News";
		}

		private void _mnuJServ_3_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,HAM";
		}

		private void _mnuJServ_4_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,Marine";
		}

		private void _mnuJServ_5_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,Railroad";
		}

		private void _mnuJServ_6_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,Air";
		}

		private void _mnuJServ_7_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,CB";
		}

		private void _mnuJServ_8_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,FRS/GMRS";
		}

		private void _mnuJServ_9_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,Racing";
		}

		private void _mnuJServ_10_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,TV";
		}

		private void _mnuJServ_11_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,FM";
		}

		private void _mnuJServ_12_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,Special";
		}

		private void _mnuJServ_13_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,SVC_MODE,Military";

		}

		private void sldOpacity_Scroll(object sender, EventArgs e)
		{
			Opacity = sldOpacity.Value / 10d;
		}

		private void chkTopMost_CheckedChanged(object sender, EventArgs e)
		{
			TopMost = chkTopMost.Checked;
		}

		private void _mnuWX_0_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,WX_MODE,NORMAL";
		}

		private void _mnuWX_1_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,WX_MODE,A_ONLY";
		}

		private void _mnuWX_2_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,WX_MODE,SAME_1";
		}

		private void _mnuWX_3_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,WX_MODE,SAME_2";
		}

		private void _mnuWX_4_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,WX_MODE,SAME_3";
		}

		private void _mnuWX_5_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,WX_MODE,SAME_4";
		}

		private void _mnuWX_6_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,WX_MODE,SAME_5";
		}

		private void _mnuWX_7_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "JPM,WX_MODE,ALL_FIPS";
		}

		private void _imgKey_33_Click(object sender, EventArgs e)
		{

		}

		private void ToolStripMenuItem1_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.FreqJump.Visible = true;
		}

		private void ShowHideMainWindowToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (My.MyProject.Forms.lblSiteNote.Visible)
			{
				My.MyProject.Forms.lblSiteNote.Visible = false;
			}
			else
			{
				My.MyProject.Forms.lblSiteNote.Visible = true;
			}
		}

		private void SetupAudioRecordingToolStripMenuItem_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.frmRecord.Visible = true;
		}
	}
}