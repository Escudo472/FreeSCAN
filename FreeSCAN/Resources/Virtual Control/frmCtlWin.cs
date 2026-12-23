using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmCtlWin : Form
	{

		private string strFontName;
		private int intFontSize;
		private bool blnFontItalic;
		private bool blnFontBold, blnFontUl;
		private string strGrd;
		private double dblFontColour;
		private int[] intKeyHold = new int[101];
		private bool blnBusy;
		private int intCycle;
		private int intKeyID;
		private double dblLastJump; // last frequnecy jumped to
		private string strTimeoutTitle;
		private bool blnHaltChange;
		private void cmdClose_Click()
		{

		}

		private void cmdLink_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmCtlSetup.StartCOMMS();
			Refresh();
		}

		private void cmdStopCom_Click(object eventSender, EventArgs eventArgs)
		{

			My.MyProject.Forms.frmCtlSetup.StopCOMMS();
			Refresh();
		}

		public void DrawWin()
		{

			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 1091


							Input:
							On Error Resume Next

							 */
			int intCtl1, intCtl, intCnt;
			string strBuff;
			bool blnTGID;
			blnBusy = true;

			if (My.MyProject.Forms.frmCtlSetup.BaseStation(ref Module1.strMDL) == true)
			{
				BGPS.Enabled = true;
				BPRI.Enabled = true;
				BWX.Enabled = true;
				BPWR.Visible = false;
			}
			else
			{
				BGPS.Enabled = false;
				BPRI.Enabled = false;
				BWX.Enabled = false;
				BPWR.Visible = true;
			}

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

					lblCursor[(short)intCtl].Text = strBuff;

					strBuff = "";
				}
			}
			intCnt = (int)Math.Round(Conversion.Val(Module1.strDisplay[49]));
			if (intCnt < 1025 & intCnt >= 0)
			{
				prgSignal.Value = (int)Math.Round(Conversion.Val(Module1.strDisplay[49]));
			}
			else
			{
				prgSignal.Value = (int)Math.Round(Conversion.Val(Module1.strDisplay[29]) * 204d);
			}
			lblDisp[7].Text = Module1.strDisplay[31];
			lblHold.Visible = Conversions.ToBoolean(Conversion.Val(Module1.strDisplay[21]));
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

				if (Conversion.Val(strBuff) > 0d & Conversion.Val(strBuff) < 1d)
				{

					strBuff = (Conversion.Val(strBuff) * 10000d).ToString();
				}

				strBuff = Conversion.Val(strBuff).ToString("###0.0000") + " MHz";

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
			switch (Module1.strRxSta[8] ?? "")
			{
				case "0":
					PicLEDON.Visible = true;
					picLEDOff.Visible = false;
					break;
				default:
					picLEDOff.Visible = true;
					PicLEDON.Visible = false;
					break;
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

				strBuff = Conversion.Val(strBuff).ToString("###0.0000") + "MHz";

				if ((Text ?? "") != (strBuff ?? ""))
				{

					Text = strBuff;
				}
			}
			else if ((Text ?? "") != (My.MyProject.Forms.frmCtlSetup.VCTitle ?? ""))
			{
				Text = My.MyProject.Forms.frmCtlSetup.VCTitle;
			}
			prgBat.Value = (int)Math.Round(Conversion.Val(Module1.strDisplay[39]));
			lblBat.Text = Conversion.Val(Module1.strDisplay[38]).ToString("#0.0") + " V";
			// apco
			if (Conversion.Val(Module1.strDisplay[41]) <= prgP25.Maximum)
			{
				prgP25.Value = (int)Math.Round(Conversion.Val(Module1.strDisplay[41]));
			}
			else
			{
				prgP25.Value = prgP25.Maximum;
			}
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
			if (blnHaltChange == false)
			{
				long argintPos = (long)Math.Round(Conversion.Val(Module1.strDisplay[42]));
				intCtl = (int)Module1.MakePositive(ref argintPos);
				if (intCtl >= sldVol.Minimum & intCtl <= sldVol.Maximum)
				{
					sldVol.Value = intCtl;
				}

				long argintPos1 = (long)Math.Round(Conversion.Val(Module1.strDisplay[43]));
				intCtl = (int)Module1.MakePositive(ref argintPos1);
				if (intCtl >= sldSql.Minimum & intCtl <= sldSql.Maximum)
				{
					sldSql.Value = intCtl;

				}
				blnBusy = false;
				picLowBatt.Visible = Conversions.ToBoolean(Module1.MakeBinary(ref Module1.strDisplay[19]));

				// Audio recording
				if (Interaction.GetSetting("FreeSCAN", "Settings", "RecOn") == "0")
				{
					// is recording disabled? Then turn off all the graphics
					PicRecord.Visible = false;
					PicRecordOff.Visible = false;
				}
				else if (Module1.strDisplay[50] == "1")
				{
					PicRecord.Visible = true;
					PicRecordOff.Visible = false;
				}
				else
				{
					PicRecordOff.Visible = true;
					PicRecord.Visible = false;
				}
			}
			// Negative delay
			if (My.MyProject.Forms.frmCtlSetup.blnNegDelay & My.MyProject.Forms.frmCtlSetup.sngScanTime != 0f)
			{
				lblNegDelay.Visible = true;
				{
					var withBlock = My.MyProject.Forms.frmCtlSetup;
					lblNegDelay.Text = withBlock.sngScanTime.ToString();
					if (withBlock.sngMaxScanTime - withBlock.sngScanTime < 5f)
					{
						lblNegDelay.ForeColor = Color.Red;
					}
					else
					{
						lblNegDelay.ForeColor = Color.Green;
					}
					lblNegDelay.Text = (Conversion.Int(withBlock.sngMaxScanTime - withBlock.sngScanTime) + 1f).ToString();
				}
			}


			else if (lblNegDelay.Visible)
			{

				lblNegDelay.Visible = false;
			}

		}


		// UPGRADE_WARNING: Form event frmCtlWin.Activate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void frmCtlWin_Activated(object eventSender, EventArgs eventArgs)
		{
			mnuEnableLog.Checked = Module1.blnEnableLog;
		}

		private void frmCtlWin_Load(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 10654


							Input:
							On Error Resume Next

							 */
			int intCnt;
			blnFontBold = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "CONFontBold", "False"));
			strFontName = Interaction.GetSetting("FreeSCAN", "Settings", "CONFont", "MS Sans Serif");
			intFontSize = (int)Math.Round(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "CONFontSize", "8")));
			blnFontUl = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "CONFontUL", "False"));
			blnFontItalic = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "CONFontItalic", "False"));
			dblFontColour = Conversions.ToDouble(Interaction.GetSetting("FreeSCAN", "Settings", "CONFontColour", 0xC000.ToString()));
			ApplyFontStyle();



		}



		// UPGRADE_NOTE: Form_Terminate was upgraded to Form_Terminate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		// UPGRADE_WARNING: frmCtlWin event Form.Terminate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void Form_Terminate_Renamed()
		{
			mnuEditExit_Click(mnuEditExit, new EventArgs());
		}

		private void frmCtlWin_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			mnuEditExit_Click(mnuEditExit, new EventArgs());
		}

		private void imgKey(string SelKey)
		{
			int index = 0;
			// process a button pushed by the user
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 12577


							Input:
							On Error Resume Next

							 */
			string strKey;
			strKey = SelKey;

			if (index < 10) // numbers are sent directly
			{
				strKey = index + ",P";
			}
			else
			{
				switch (index)
				{
					case 19: // menu
						break;

					case 28: // func
						break;

					case 10: // hold
						break;

					case 11: // scan
						break;

					case 12: // lo
						break;

					case 13: // power
						break;

					case 14: // .no
						break;

					case 15: // .yes
						break;

					case 16: // +vol
						break;

					case 17: // push vol
						break;

					case 18: // -vol
						break;

					case 20: // hold function key
						break;

					case 22: // pri on
						break;

					case 23: // wx
						break;

					case 24: // GPS
						break;

					case 25: // push sql
						break;
				}
			}
			Module1.strUserCMD = "KEY," + strKey;

		}



		public void mnuEditExit_Click(object eventSender, EventArgs eventArgs)
		{
			cmdStopCom_Click(cmdStopCom, new EventArgs());

			Visible = false;
			My.MyProject.Forms.frmCtlSetup.Visible = true;
		}

		public void mnuEditFont_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 13998


							Input:
							On Error Resume Next

							 */
			My.MyProject.Forms.frmCtlSetup.Timer_Renamed.Enabled = false;
			int intCnt;
			{
				var withBlock = FontDialog1;
				withBlock.AllowScriptChange = true;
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

			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFontBold", Conversions.ToString(blnFontBold));
			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFont", strFontName);
			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFontSize", intFontSize.ToString());
			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFontUL", Conversions.ToString(blnFontUl));
			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFontItalic", Conversions.ToString(blnFontItalic));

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
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 16548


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
			lblHold.ForeColor = ColorTranslator.FromOle((int)Math.Round(dblFontColour));
			for (intCnt = 0; intCnt <= 2; intCnt++)
				lblCursor[(short)intCnt].Top = (int)Math.Round(Microsoft.VisualBasic.Compatibility.VB6.Support.TwipsToPixelsY(Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(lblDisp[(short)(intCnt + 1)].Top) + Microsoft.VisualBasic.Compatibility.VB6.Support.PixelsToTwipsY(lblDisp[(short)intCnt].Height) + 10d));
		}

		public void mnuEditFontColor_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.frmCtlSetup.Timer_Renamed.Enabled = false;
			{
				var withBlock = ColorDialog1;
				try
				{
					withBlock.Color = ColorTranslator.FromOle((int)Math.Round(dblFontColour));
					withBlock.ShowDialog();
					dblFontColour = ColorTranslator.ToOle(withBlock.Color);
				}
				catch (Exception ex)
				{
					Interaction.MsgBox("Error, unable to set selected color");
				}

			}
			Interaction.SaveSetting("FreeSCAN", "Settings", "CONFontColour", dblFontColour.ToString());
			ApplyFontStyle();
			My.MyProject.Forms.frmCtlSetup.Timer_Renamed.Enabled = true;
		}


		public void mnuEditJump_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.FreqJump.Visible = true;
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

		public void mnuJServ_Click(object eventSender, EventArgs eventArgs)
		{
			short index = mnuJServ.GetIndex((ToolStripMenuItem)eventSender);
			string strBuff;
			strBuff = null;
			switch (index)
			{
				case 1:
					strBuff = "PublicSafety";
					break;
				case 2:
					strBuff = "News";
					break;
				case 3:
					strBuff = "HAM";
					break;
				case 4:
					strBuff = "Marine";
					break;
				case 5:
					strBuff = "Railroad";
					break;
				case 6:
					strBuff = "Air";
					break;
				case 7:
					strBuff = "CB";
					break;
				case 8:
					strBuff = "FRS/GMRS";
					break;
				case 9:
					strBuff = "Racing";
					break;
				case 10:
					strBuff = "TV";
					break;
				case 11:
					strBuff = "FM";
					break;
				case 12:
					strBuff = "Special";
					break;
				case 13:
					strBuff = "Military";
					break;

			}
			Module1.strUserCMD = "JPM,SVC_MODE," + strBuff;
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





		public void mnuWX_Click(object eventSender, EventArgs eventArgs)
		{
			short index = mnuWX.GetIndex((ToolStripMenuItem)eventSender);
			string strBuff;
			strBuff = null;
			switch (index)
			{
				case 0:
					strBuff = "NORMAL";
					break;
				case 1:
					strBuff = "A_ONLY";
					break;
				case 2:
					strBuff = "SAME_1";
					break;

				case 3:
					strBuff = "SAME_2";
					break;
				case 4:
					strBuff = "SAME_3";
					break;
				case 5:
					strBuff = "SAME_4";
					break;
				case 6:
					strBuff = "SAME_5";
					break;
				case 7:
					strBuff = "ALL_FIPS";
					break;
			}
			Module1.strUserCMD = "JPM,WX_MODE," + strBuff;
		}



		private void sldVol_LostFocus(object sender, EventArgs e)
		{
			blnHaltChange = false;
		}

		private void sldVol_MouseDown(object sender, MouseEventArgs e)
		{
			blnHaltChange = true;
			Module1.strDisplay[42] = sldVol.Value.ToString();
		}

		private void sldVol_MouseUp(object sender, MouseEventArgs e)
		{
			blnHaltChange = false;
		}

		private void sldVol_Scroll(object sender, EventArgs e)
		{
			var intVal = default(float);
			if (!sldVol.Focused)
			{
				return;
			}
			Module1.strDisplay[42] = sldVol.Value.ToString();

			if (blnBusy == true)
			{
				while (!(blnBusy == false | intVal >= 125000f))
				{
					intVal = intVal + 1f;
					Application.DoEvents();
				}
			}

			intVal = sldVol.Value;

			if (My.MyProject.Forms.frmCtlSetup.BaseStation(ref Module1.strMDL) == false)
			{
				intVal = Conversion.Int(intVal / 2f);
			}

			Module1.strUserCMD = "VOL," + sldVol.Value;
			Module1.strDisplay[42] = sldVol.Value.ToString();
		}

		private void sldSql_Scroll(object sender, EventArgs e)
		{
			var intVal = default(float);
			if (!sldSql.Focused)
			{
				return;
			}
			Module1.strDisplay[43] = sldSql.Value.ToString();
			if (blnBusy == true)
			{
				System.Threading.Thread.Sleep(10);
			}

			if (My.MyProject.Forms.frmCtlSetup.BaseStation(ref Module1.strMDL) == false)
			{
				intVal = (float)Conversion.Int((double)intVal / 1.26d);
			}
			intVal = sldSql.Value;
			Module1.strUserCMD = "SQL," + intVal;
			Module1.strDisplay[43] = intVal.ToString();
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

		}

		private void B1_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "1,P";
		}

		private void BMENU_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "M,P";
		}

		private void BHOLD_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "H,P";
		}

		private void BSCAN_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "S,P";
		}

		private void BLO_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "L,P";
		}

		private void BNO_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + ".,P";
		}

		private void BYES_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "E,P";
		}

		private void BRIGHT_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + ">,P";
		}

		private void BLEFT_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "<,P";
		}

		private void BVOL_Click(object sender, EventArgs e)
		{
			if (My.MyProject.Forms.frmCtlSetup.BaseStation(ref Module1.strMDL) == false)
			{
				Module1.strUserCMD = "KEY," + "^,P";
			}
			else
			{
				Module1.strUserCMD = "KEY," + "V,P";
			}
		}

		private void BFUNC_Click(object sender, EventArgs e)
		{
			if (intKeyHold[20] == 1) // unpush
			{
				Module1.strUserCMD = "KEY," + "F,R";
				intKeyHold[20] = 0;
			}
			else
			{
				Module1.strUserCMD = "KEY," + "F,H";
				intKeyHold[20] = 1;
			}
		}

		private void BPRI_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,P,P";
			Module1.LetCMDFinish();
		}

		private void BWX_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,W,P";
			Module1.LetCMDFinish();
		}

		private void BGPS_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY,G,P";
			Module1.LetCMDFinish();
		}

		private void BSQL_Click(object sender, EventArgs e)
		{

			if (My.MyProject.Forms.frmCtlSetup.BaseStation(ref Module1.strMDL) == true)
			{
				Module1.strUserCMD = "KEY," + "Q,P";
			}
		}

		private void B2_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "2,P";
		}

		private void B3_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "3,P";
		}

		private void B4_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "4,P";
		}

		private void B5_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "5,P";
		}

		private void B6_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "6,P";
		}

		private void B7_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "7,P";
		}

		private void B8_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "8,P";
		}

		private void B9_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "9,P";
		}

		private void B0_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "0,P";
		}

		private void frmCtlWin_KeyPress(object sender, KeyPressEventArgs e)
		{

		}

		private void frmCtlWin_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
		{

		}

		private void BPWR_Click(object sender, EventArgs e)
		{
			Module1.strUserCMD = "KEY," + "P,P";
		}

		private void ShowHideMainWindowToolStripMenuItem_Click(object sender, EventArgs e)
		{
			if (My.MyProject.Forms.lblSiteNote.Visible == true)
			{
				My.MyProject.Forms.lblSiteNote.Visible = false;
			}
			else
			{
				My.MyProject.Forms.lblSiteNote.Visible = true;
			}
		}

		private void JumpToFrequencyToolStripMenuItem_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.FreqJump.Visible = true;
		}

		private void SetupAudioRecordingToolStripMenuItem_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.frmRecord.Visible = true;
		}

		private void SetupToolStripMenuItem_Click(object sender, EventArgs e)
		{
			My.MyProject.Forms.networkserver.Show();

		}
	}
}