using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmFill : Form
	{

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			My.MyProject.Forms.lblSiteNote.Visible = true;
			My.MyProject.Forms.lblSiteNote.Enabled = true;
			My.MyProject.Forms.lblSiteNote.Activate();
		}

		private void cmdFill_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
			// Adds a series of channels to the current system
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 648


							Input:
							On Error Resume Next

							 */
			double dblStartFreq, dblEndFreq;
			float sngStepSize;
			int intStep;
			float intRepeat, intCnt;
			int Response, intChanNum;
			string strGID, strName;
			double dblPrevFreq = default, dblFreq;
			var intSanity = default(int);
			float sngBuff;
			strGID = Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10];
			// sanity checking
			// check to make sure a conventional system is active
			if (Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 5] != "1")
			{
				Response = (int)Interaction.MsgBox("Please close out and select a conventional system before proceeding.", (MsgBoxStyle)((int)MsgBoxStyle.OkCancel + (int)MsgBoxStyle.Exclamation));
				return;
			}
			// check start frequency is sane
			dblStartFreq = Conversion.Val(txtStartFreq.Text);
			dblEndFreq = Conversion.Val(txtEndFreq.Text);
			intRepeat = (float)Conversion.Val(txtNumFreq.Text);

			sngStepSize = (float)Conversion.Val(cmbStepSize.Text);
			if (dblStartFreq > 1300d | dblStartFreq < 25d)
			{
				Response = (int)Interaction.MsgBox("You have entered a start frequency beyond the scanner's range. Change the start frequency and try again.", MsgBoxStyle.Exclamation);
				return;
			}
			// check end freq
			// 1000 Is the maximum number of freqs in a conventional system
			if (optEnd[1].Checked == true)
			{
				if (intRepeat < 1f | intRepeat > 1000f)
				{
					Response = (int)Interaction.MsgBox("You have entered a repeat value either too small or too big. A conventional system can contain up to 1000 frequencies. Change it and try again.", MsgBoxStyle.Exclamation);
					return;
				}
			}
			else if (optEnd[0].Checked == true)
			{
				if (dblEndFreq > 1300d | dblEndFreq < 25d)
				{
					Response = (int)Interaction.MsgBox("You have entered an end frequency beyond the scanner's range. Change the end frequency and try again.", MsgBoxStyle.Exclamation);
					return;
				}
			}
			// step size
			if (sngStepSize == 0f & optEnd[0].Checked == true)
			{
				Response = (int)Interaction.MsgBox("You have specified a step size of 0. Change this to a larger number or change the fill mode to a pre-set number of frequencies.", MsgBoxStyle.Exclamation);
				return;
			}

			// FINALLY begin filling
			switch (optEnd[0].Checked)
			{
				case true: // fill up to a frequency
						   // find out how many times it needs to be repeater
					if (dblStartFreq <= dblEndFreq)
					{
						sngBuff = (float)((dblEndFreq - dblStartFreq) / (double)(sngStepSize / 1000f));
					}
					else
					{
						sngBuff = (float)((dblStartFreq - dblEndFreq) / (double)(sngStepSize / 1000f));
					}
					intRepeat = sngBuff;
					if (Conversion.Int(sngBuff) != sngBuff) // always round up
					{
						intRepeat = intRepeat + 1f;
					} // fill a certain number of times

					break;
				default:
					intRepeat = intRepeat - 1f;
					break;
			}
			var loopTo = intRepeat + 1f;
			for (intCnt = 1f; intCnt <= loopTo; intCnt++)
			{

				intChanNum = Module1.InsertChan(ref strGID, true);
				intSanity += 1;
				if (intSanity == 2500)
				{
					Interaction.MsgBox("FreeSCAN has created the maximum number of channels.");
					break;
				}
				if (intChanNum == -1) // is there enough memory?
				{
					Response = (int)Interaction.MsgBox("There is insufficient memory remaining to insert any more channels. Delete some and try again.", MsgBoxStyle.Critical);
					intCnt = intRepeat + 1f;
				}
				else
				{
					// insert the frequency
					if (dblPrevFreq == 0d)
					{
						dblPrevFreq = dblStartFreq;
						dblFreq = dblStartFreq;
					}
					else if (dblEndFreq < dblStartFreq & optEnd[0].Checked == true) // reverse order
					{
						dblFreq = dblPrevFreq - (double)(sngStepSize / 1000f);
						dblPrevFreq = dblFreq;
					}
					else
					{
						dblFreq = dblPrevFreq + (double)(sngStepSize / 1000f);
						dblPrevFreq = dblFreq;
					}
					strName = txtName.Text;
					if ((int)chkNameNum.CheckState == 1)
					{
						strName = strName + " " + intCnt;
					}
					if ((int)chkNameFreq.CheckState == 1)
					{

						string localMakeItKosherFreqSilent() { string arginputfreq = dblFreq.ToString(); var ret = Module1.MakeItKosherFreqSilent(ref arginputfreq); dblFreq = Conversions.ToDouble(arginputfreq); return ret; }

						string localFormatFreq() { double argdblFreq = Conversions.ToDouble(localMakeItKosherFreqSilent()); var ret = Module1.FormatFreq(ref argdblFreq); return ret; }

						strName = strName + " " + localFormatFreq();
					}

					strName = Module1.MakeItKosher(ref strName);
					Module1.ChanInfo[intChanNum, 1] = strName;

					string arginputfreq = dblFreq.ToString();
					Module1.ChanInfo[intChanNum, 2] = Module1.MakeItKosherFreqSilent(ref arginputfreq);
					dblFreq = Conversions.ToDouble(arginputfreq);
					var tmp = Module1.ChanInfo;
					double argdblFreq = Conversions.ToDouble(tmp[intChanNum, 2]);
					Module1.ChanInfo[intChanNum, 2] = Module1.FormatFreq(ref argdblFreq);
					tmp[intChanNum, 2] = argdblFreq.ToString();
					Module1.ChanInfo[intChanNum, 4] = 0.ToString(); // modmode
					Module1.ChanInfo[intChanNum, 5] = 0.ToString(); // l/o
					Module1.ChanInfo[intChanNum, 6] = 0.ToString(); // att
					Module1.ChanInfo[intChanNum, 7] = 0.ToString(); // pri
					Module1.ChanInfo[intChanNum, 8] = 0.ToString(); // alert
					Module1.ChanInfo[intChanNum, 9] = 127.ToString(); // ctcss
					Module1.ChanInfo[intChanNum, 11] = 0.ToString(); // tone lockout
					Module1.ChanInfo[intChanNum, 12] = 0.ToString(); // audio type=all
					Module1.ChanInfo[intChanNum, 13] = 0.ToString();
				} // alert level
			}
			My.MyProject.Forms.lblSiteNote.LoadConvChanGrid();
			{
				var withBlock = My.MyProject.Forms.lblSiteNote.grdConvChan; // make sure freshly created rows are visible
				if (withBlock.Visible == true)
				{
					// If .get_RowIsVisible(.Rows - 1) = False Then
					// .Row = .Rows - 1
					// End If
				}
			}
			Module1.blnChgSaved = false;
			string argintMessage = intCnt - 1f + " frequencies created.";
			My.MyProject.Forms.lblSiteNote.DispStat(ref argintMessage);
		}

		private void frmFill_Load(object eventSender, EventArgs eventArgs)
		{
			// initialize everything
			string x, strMode;
			cmbStepSize.Items.Clear();

			x = 1.ToString();

			while (Conversions.ToDouble(x) != 9d)
			{
				strMode = Conversion.Val((Conversions.ToDouble(Module1.StepSize[Conversions.ToInteger(x), 1]) / 100d).ToString()).ToString();
				x = (Conversions.ToDouble(x) + 1d).ToString();
				cmbStepSize.Items.Add(strMode);
			}
			cmbStepSize.SelectedIndex = 4;
			txtStartFreq.Text = "25";
			txtNumFreq.Text = "10";
		}

		// UPGRADE_NOTE: Form_Terminate was upgraded to Form_Terminate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		// UPGRADE_WARNING: frmFill event Form.Terminate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void Form_Terminate_Renamed()
		{
			cmdCancel_Click(cmdCancel, new EventArgs());
		}

		private void txtNumFreq_GotFocus(object sender, EventArgs e)
		{
			_optEnd_1.Checked = true;
		}

		private void txtNumFreq_TextChanged(object sender, EventArgs e)
		{

		}

		private void txtEndFreq_GotFocus(object sender, EventArgs e)
		{
			_optEnd_0.Checked = true;
		}
	}
}