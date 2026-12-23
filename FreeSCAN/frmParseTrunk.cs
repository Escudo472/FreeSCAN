using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmParseTrunk : Form
	{

		private void cmdClear_Click(object eventSender, EventArgs eventArgs)
		{
			grdField.Rows.Clear();
		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			My.MyProject.Forms.lblSiteNote.Visible = true;
			My.MyProject.Forms.lblSiteNote.BringToFront();

		}
		public string GridData(int intRow, int intCol)
		{
			string GridDataRet = default;
			GridDataRet = Conversions.ToString(grdField[intCol, intRow].Value);
			return GridDataRet;
		}
		public void SetGrid(int intRow, int intCol, string sData)
		{
			grdField[intCol, intRow].Value = sData;
		}
		private void cmdEZGrab_Click(object eventSender, EventArgs eventArgs)
		{
			string strDelimit;
			var ChanInfo = new string[1001, 3];
			var intChan = default(int);
			string strBuff1, strBuff, strbuff2;
			int intPos = default, intPos1;
			int intRow;
			int intPos2;
			string[] strEntry;
			strDelimit = null;
			var optDelimit = new RadioButton[5];

			optDelimit[0] = _optDelimit_0;
			optDelimit[1] = _optDelimit_1;
			optDelimit[2] = _optDelimit_2;
			optDelimit[3] = _optDelimit_3;
			optDelimit[4] = _optDelimit_4;
			if (My.MyProject.Computer.Clipboard.ContainsText() == false)
			{
				Interaction.MsgBox("The clipboard does not have any text in it.");
				return;
			}
			strBuff = My.MyProject.Computer.Clipboard.GetText();
			if (Strings.Len(strBuff) < 5)
			{
				Interaction.MsgBox("The clipboard does not have anything useful in it.");
				return;
			}
			if (Strings.Len(strBuff) > 10 & Strings.InStr(strBuff, "\t") == 0 & optDelimit[0].Checked) // internet explorer mode since there are no tabs present
			{
				optDelimit[3].Checked = true;
				txtDelimit.Text = "  ";
			}

			// setup for custom delimiter
			if (optDelimit[0].Checked == true)
			{

				strDelimit = "\t"; // tab
			}
			else if (optDelimit[1].Checked == true)
			{

				strDelimit = ",";
			}
			else if (optDelimit[2].Checked == true)
			{

				strDelimit = " ";
			}
			else if (optDelimit[3].Checked == true)
			{
				if (Strings.Len(txtDelimit.Text) == 0)
				{
					Interaction.MsgBox("You have selected a custom delimiter, but have not specified one. Please try again.");
					return;
				}
				else
				{

					strDelimit = txtDelimit.Text;
				}
			}
			else if (optDelimit[4].Checked == true)
			{

				strDelimit = "\r";
			}

			strEntry = Strings.Split(strBuff, strDelimit, -1);
			while (intPos <= Information.UBound(strEntry))
			{
				if (!string.IsNullOrEmpty(Strings.Trim(strEntry[intPos])))
				{
					intChan = intChan + 1;
					ChanInfo[intChan, 0] = Strings.Trim(strEntry[intPos]);

				}
				intPos = intPos + 1;
			}
			// Now go through each one and remove garbage
			// it must be a number, or a space, or its getting nuked
			var loopTo = intChan;
			for (intPos = 1; intPos <= loopTo; intPos++)
			{
				strBuff = "";
				intPos2 = 0;
				var loopTo1 = Strings.Len(ChanInfo[intPos, 0]);
				for (intPos1 = 1; intPos1 <= loopTo1; intPos1++)
				{
					strBuff1 = Strings.Mid(ChanInfo[intPos, 0], intPos1, 1);
					if (strBuff1 == " ") // if theres a space, then delete the reference channel number
					{
						intPos2 = intPos1;
						intPos1 = Strings.Len(ChanInfo[intPos, 0]);
					}
				}
				// remove control channel number, if it was detected above
				if (intPos2 > 0)
				{
					strBuff = Strings.Right(ChanInfo[intPos, 0], Strings.Len(ChanInfo[intPos, 0]) - intPos2);
					ChanInfo[intPos, 0] = strBuff;
				}
				strbuff2 = "";
				// next, go through and remove anything that doesn't belong in a number
				strBuff = ChanInfo[intPos, 0];
				var loopTo2 = Strings.Len(strBuff);
				for (intPos1 = 1; intPos1 <= loopTo2; intPos1++)
				{
					strBuff1 = Strings.Mid(strBuff, intPos1, 1);

					if (Information.IsNumeric(strBuff1) == true)
					{
						strbuff2 = strbuff2 + strBuff1;
					}
					else if (strBuff1 == ".")
					{
						strbuff2 = strbuff2 + ".";
					}
				}
				ChanInfo[intPos, 1] = strbuff2;
			}



			// setup grid
			{
				var withBlock = grdField;
				if ((int)chkDelete.CheckState == 1)
				{
					withBlock.Rows.Clear();
					withBlock.RowCount = 0;
					intPos = 0;
					var loopTo3 = intChan;
					for (intRow = 1; intRow <= loopTo3; intRow++)
					{

						strBuff = ChanInfo[intRow, 1];
						if (Conversion.Val(strBuff) > 32d) // val>32 to avoid including any loose LCN numbers in the table
						{
							withBlock.RowCount = withBlock.RowCount + 1;
							SetGrid(intPos, 1, strBuff);
							SetGrid(intPos, 0, withBlock.RowCount.ToString());
							intPos = intPos + 1;
						}
					}
				}
				else // add on to existing grid
				{
					intPos = 0;
					var loopTo4 = intChan;
					for (intRow = 1; intRow <= loopTo4; intRow++)
					{
						strBuff = ChanInfo[intRow, 1];
						if (Conversion.Val(strBuff) > 32d)
						{
							withBlock.RowCount = withBlock.RowCount + 1;
							intPos = withBlock.RowCount - 1;
							SetGrid(intPos, 1, strBuff);
							SetGrid(intPos, 0, withBlock.RowCount.ToString());
						}
					}
				}
			}

		}



		private void cmdImportToSys_Click(object eventSender, EventArgs eventArgs)
		{
			int intRow;
			string strBuff;
			int intChan;
			int intLCN;
			// import data from the grid into freescan
			if (grdField.RowCount == 0)
			{
				Interaction.MsgBox("Please choose Copy From Clipboard first to import the trunking frequencies.");
				return;
			}
			intLCN = 0;
			{
				var withBlock = grdField;
				var loopTo = withBlock.RowCount - 1;
				for (intRow = 0; intRow <= loopTo; intRow++)
				{
					intChan = Module1.InsertTrunkFreq(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10]);
					if (intChan == -1)
					{
						Interaction.MsgBox("Sorry, but there is insufficient memory available to import any additional channels. " + (intRow + 1) + " channels imported.");
						return;
					}
					else
					{
						intLCN = intLCN + 1;
						string arginputfreq = GridData(intRow, 1);
						Module1.strTrunkFreq[intChan, 0] = Module1.MakeItKosherFreqSilent(ref arginputfreq);
						Module1.strTrunkFreq[intChan, 1] = intLCN.ToString();
						Module1.strTrunkFreq[intChan, 3] = "0";
					} // lockout status
				}
			}
			strBuff = ((int)Interaction.MsgBox(grdField.RowCount + " trunk frequencies have been imported successfully.", MsgBoxStyle.Information)).ToString();
			string argDest = "TrunkFreq";
			My.MyProject.Forms.lblSiteNote.LoadData(ref argDest);
		}

		private void frmParseTrunk_Load(object eventSender, EventArgs eventArgs)
		{
			// initialize combo boxes
			grdField.Rows.Clear();
		}

		private void frmParseTrunk_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}
	}
}