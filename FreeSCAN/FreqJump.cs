using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	public partial class FreqJump
	{
		public FreqJump()
		{
			InitializeComponent();
			cmbDelayTime = _cmbDelayTime;
			cmbModMode = _cmbModMode;
			chkDataSkip = _chkDataSkip;
			chkAtt = _chkAtt;
			cmbStep = _cmbStep;
			_cmbDelayTime.Name = "cmbDelayTime";
			_cmbModMode.Name = "cmbModMode";
			_chkDataSkip.Name = "chkDataSkip";
			_chkAtt.Name = "chkAtt";
			_cmbStep.Name = "cmbStep";
		}

		private void RadioButton2_CheckedChanged(object sender, EventArgs e)
		{

		}

		private void RadioButton3_CheckedChanged(object sender, EventArgs e)
		{

		}

		private void cmdJump_Click(object sender, EventArgs e)
		{
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 555


							Input:
							On Error Resume Next

							 */
			double dblFreq;
			string strBuff;
			string CodeSearch;
			string sStepSize;
			strBuff = txtFreq.Text;
			dblFreq = Conversion.Val(strBuff);
			sStepSize = Module1.StepSize[cmbStep.SelectedIndex, 1];
			if (RadioButton1.Checked)
			{
				CodeSearch = "0";
			}
			else if (RadioButton2.Checked)
			{
				CodeSearch = "1";
			}
			else
			{
				CodeSearch = "2";
			}
			if (!string.IsNullOrEmpty(strBuff) & Information.IsNumeric(dblFreq) == true)
			{

				dblFreq = Conversion.Val(Module1.MakeItKosherFreqSilent(ref strBuff));
				if (My.MyProject.Forms.frmCtlSetup.IsXTScanner(Module1.ScannerModel) == false)
				{
					Module1.strUserCMD = "QSH," + dblFreq * 10000d + "," + sStepSize + "," + Conversions.ToString(cmbModMode.SelectedItem) + ",";
					Module1.strUserCMD += ((int)chkAtt.CheckState).ToString() + "," + Conversions.ToString(cmbDelayTime.SelectedItem) + "," + ((int)chkDataSkip.CheckState).ToString() + ",";
					Module1.strUserCMD += CodeSearch + ",,";
				}
				else
				{
					Module1.strUserCMD = "QSH," + dblFreq * 10000d + "," + sStepSize + "," + Conversions.ToString(cmbModMode.SelectedItem) + "," + ((int)chkAtt.CheckState).ToString();
					Module1.strUserCMD += "," + Conversions.ToString(cmbDelayTime.SelectedItem) + ",," + CodeSearch + ",,,,,,";
				}
			}
			else
			{
				Interaction.MsgBox("You have entered an invalid frequency. Please try again.", MsgBoxStyle.Exclamation);
				txtFreq.Show();
			}
		}

		private void FreqJump_Load(object sender, EventArgs e)
		{
			int x;
			bool EndofList;
			if (cmbModMode.Items.Count == 0)
			{
				// initialize form
				{
					var withBlock = cmbDelayTime;
					withBlock.Items.Add("-10");
					withBlock.Items.Add("-5");
					withBlock.Items.Add("-2");
					withBlock.Items.Add("0");
					withBlock.Items.Add("1");
					withBlock.Items.Add("2");
					withBlock.Items.Add("3");
					withBlock.Items.Add("4");
					withBlock.Items.Add("5");
					withBlock.Items.Add("10");
					withBlock.Items.Add("15");
					withBlock.Items.Add("30");
				}
				EndofList = false;
				x = 0;
				while (EndofList != true)
				{
					cmbModMode.Items.Add(Module1.ModMode[x]);
					x = x + 1;
					if (Strings.Len(Module1.ModMode[x]) == 0)
						EndofList = true;
				}
				EndofList = false;
				x = 0;
				var loopTo = Information.UBound(Module1.StepSize);
				for (x = 0; x <= loopTo; x++)
				{
					cmbStep.Items.Add(Module1.StepSize[x, 0]);

					if (Strings.Len(Module1.StepSize[x, 0]) == 0)
						EndofList = true;
				}
				RadioButton1.Checked = true;
				cmbStep.SelectedIndex = 0;
				cmbModMode.SelectedIndex = 0;
				cmbDelayTime.SelectedIndex = 5;
			}
		}

		private void txtFreq_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				cmdJump_Click(null, null);
			}
		}

		private void txtFreq_TextChanged(object sender, EventArgs e)
		{

		}

		private void cmdClose_Click(object sender, EventArgs e)
		{
			Visible = false;
		}
	}
}