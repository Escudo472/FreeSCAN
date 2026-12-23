using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmCtlMini : Form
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

		public void DrawWin()
		{
			// begin label

			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 582


							Input:
							On Error Resume Next

							 */
			int intCtl1, intCtl, intCnt;
			string strBuff;
			bool blnTGID;

			for (intCtl = 1; intCtl <= 4; intCtl++)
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


			}

			// lblDisp(7).Caption = strDisplay(31)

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

				strBuff = (Conversion.Val(strBuff) / 10000d).ToString();

				strBuff = Strings.Format(strBuff, "###0.0000") + "MHz";

				if ((Text ?? "") != (strBuff ?? ""))
				{

					Text = strBuff;
				}
			}
			else if (Text != "FreeSCAN")
			{
				Text = "FreeSCAN";
			}

		}
		private void Timer1_Timer()
		{

		}

		private void frmCtlMini_Load(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 3158


							Input:
							On Error Resume Next

							 */
			int intCnt;
			lblDisp[1].ForeColor = cmdNothing.BackColor;
			lblDisp[2].ForeColor = cmdNothing.BackColor;
			lblDisp[3].ForeColor = cmdNothing.BackColor;
			lblDisp[4].ForeColor = cmdNothing.BackColor;

		}

		// UPGRADE_NOTE: Form_Terminate was upgraded to Form_Terminate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		// UPGRADE_WARNING: frmCtlMini event Form.Terminate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void Form_Terminate_Renamed()
		{
			// Call cmdClose_Click
		}
	}
}