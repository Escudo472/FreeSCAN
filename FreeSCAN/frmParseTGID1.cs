using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmParseTGID : Form
	{
		// CONVENTIONAL CHANNEL
		private void cmdClear_Click(object eventSender, EventArgs eventArgs)
		{
			grdField.Rows.Clear();
		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			My.MyProject.Forms.lblSiteNote.Visible = true;

		}

		private void cmdEZGrab_Click(object eventSender, EventArgs eventArgs)
		{
			// CONVENTIONAL CHANNEL
			string strDelimit;
			var ChanInfo = new string[1001, 16];
			var blnEnd = default(bool);
			int intLW, intIndex = default, intField, intChan;
			string strBuff;
			int intRow;
			int intCol, intLastRow;
			string[] strEntry;
			// 1 frequency/tgid
			// 2 tgid name
			// 3comment
			// 4 'name+comment
			var optDelimit = new RadioButton[5];

			optDelimit[0] = _optDelimit_0;
			optDelimit[1] = _optDelimit_1;
			optDelimit[2] = _optDelimit_2;
			optDelimit[3] = _optDelimit_3;
			optDelimit[4] = _optDelimit_4;
			strDelimit = null;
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
			while (blnEnd != true)
			{
				// Take the strbuff variable, and break it up into pieces by line
				intIndex = intIndex + 1;
				intLW = Strings.InStr(strBuff, "\r");
				if (intLW == 0)
				{
					blnEnd = true;
				}
				else
				{
					// grab the first line, dump it into the array at 0
					ChanInfo[intIndex, 0] = Strings.Left(strBuff, intLW);
					strBuff = Strings.Right(strBuff, Strings.Len(strBuff) - intLW);
				}
				if (intIndex == 999)
				{
					Interaction.MsgBox("FreeSCAN has reached the maximum number of items that can be imported in one step. Further items will be ignored.");
					blnEnd = true;
				}
			}
			// the last one is done manually
			ChanInfo[intIndex, 0] = strBuff;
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
			// next, break up the line into fields
			var loopTo = intIndex;
			for (intChan = 1; intChan <= loopTo; intChan++)
			{
				strEntry = Strings.Split(ChanInfo[intChan, 0], strDelimit);
				strBuff = Information.UBound(strEntry).ToString();
				if (Conversions.ToDouble(strBuff) > 7d)
					strBuff = 7.ToString();
				var loopTo1 = Conversions.ToInteger(strBuff);
				for (intField = 0; intField <= loopTo1; intField++)
				{
					int argChopMode = 3;
					ChanInfo[intChan, intField + 1] = Module1.MakeItKosherSilent(ref strEntry[intField], ref argChopMode);
				}
			}


			// setup grid
			{
				var withBlock = grdField;
				if ((int)chkDelete.CheckState == 1)
				{
					withBlock.Rows.Clear();
					if (intChan <= 0)
					{
					}

					else if (intChan == 1)
					{
						withBlock.RowCount = 1;
					}
					else if (intChan > 1)
					{
						withBlock.RowCount = intChan - 1;
					}


					string cellText;

					var loopTo2 = intChan - 1;
					for (intRow = 1; intRow <= loopTo2; intRow++)
					{
						for (intCol = 1; intCol <= 8; intCol++)
						{
							cellText = ChanInfo[intRow, intCol];
							if (cellText == null)
								cellText = "";
							grdField[intCol - 1, intRow - 1].Value = cellText; // 'write the text to the grid
							if (cellText.Length > 8)
							{
								grdField[intCol - 1, intRow - 1].ToolTipText = cellText; // add a tooltip to the cell if needed
							}
						}
					}
				}
				else // add on to existing grid
				{
					intLastRow = withBlock.RowCount;
					if (withBlock.RowCount == 0)
					{
						withBlock.RowCount = intChan - 1;
						intLastRow = 0;
					}
					else
					{
						withBlock.RowCount += intChan - 1;
					}

					strBuff = 0.ToString();
					var loopTo3 = intChan + intLastRow - 2;
					for (intRow = intLastRow; intRow <= loopTo3; intRow++)
					{
						strBuff = (Conversions.ToDouble(strBuff) + 1d).ToString();
						// check to make sure this is not just a blank line
						intLW = 0;
						for (intCol = 1; intCol <= 8; intCol++)
						{
							intLW = Conversions.ToInteger(Strings.Trim(Strings.Len(ChanInfo[Conversions.ToInteger(strBuff), intCol]).ToString()));
							if (intLW > 0)
								intCol = 8;
						}
						string cellText;
						if (intLW > 2)
						{
							for (intCol = 1; intCol <= 8; intCol++)
							{
								cellText = ChanInfo[Conversions.ToInteger(strBuff), intCol];
								grdField[intCol - 1, intRow].Value = cellText; // 'write the text to the grid
								if (cellText == null)
									cellText = "";
								if (cellText.Length > 8)
								{
									grdField[intCol - 1, intRow].ToolTipText = cellText; // add a tooltip to the cell if needed
								}
							}
						}
					}
				}
			}
			GuessCombo();
		}

		public void GuessCombo()
		{
			// This subroutine guesses what what be in each
			// combo box by using analysis
			if (chkAutoField.CheckState == 0)
				return;
			int intField;
			int intRow;
			string strBuff;
			var intGuess = new string[5, 9]; // guess type, field number: 1=freq, 2=name,3=mode either analog or digital
			int intCnt;
			var intBest = new string[5];
			var intBestGuess = new string[5];
			var cmbField = new ComboBox[8];
			cmbField[0] = _cmbField_0;
			cmbField[1] = _cmbField_1;
			cmbField[2] = _cmbField_2;
			cmbField[3] = _cmbField_3;
			cmbField[4] = _cmbField_4;
			cmbField[5] = _cmbField_5;
			cmbField[6] = _cmbField_6;
			cmbField[7] = _cmbField_7;
			for (intField = 0; intField <= 7; intField++)
			{

				var loopTo = grdField.RowCount - 1;
				for (intRow = 0; intRow <= loopTo; intRow++)
				{
					strBuff = Strings.Trim(Conversions.ToString(UCase(grdField[intField, intRow].Value)));
					if (!string.IsNullOrEmpty(strBuff))
					{
						// TGID
						if (Information.IsNumeric(strBuff) == true)
						{
							intGuess[1, intField] = (Conversions.ToDouble(intGuess[1, intField]) + 1d).ToString();
							if (Conversion.Val(strBuff) > 1000d)
							{
								intGuess[1, intField] = (Conversions.ToDouble(intGuess[1, intField]) + 2d).ToString();
							}
						}
						// name
						if (Strings.Len(strBuff) > 4)
						{
							intGuess[2, intField] = (intGuess[2, intField] + 1d).ToString();
						}
						// is it really long
						if (Strings.Len(strBuff) > 12)
						{
							intGuess[2, intField] = (intGuess[2, intField] - 1d).ToString();

						}

						// subtract point for the name if it contains typical RR function tags

						if (strBuff == "Emergency Ops" | strBuff == "Fire Dispatch" | strBuff == "Multi-Dispatch" | strBuff == "Law Dispatch" | strBuff == "Interop" | strBuff == "Law Tac" | strBuff == "Public Works" | strBuff == "Fire-Tac")
						{
							intGuess[2, intField] = (Conversions.ToDouble(intGuess[2, intField]) - 2d).ToString();
						}



						// Guess mode (analog or digital\

						if (strBuff == "A" | strBuff == "D" | strBuff == "E")
						{
							intGuess[3, intField] = (intGuess[3, intField] + 2d).ToString();
						}
						else if (strBuff == "P25" | strBuff == "ANALOG" | strBuff == "DIGITAL")
						{
							intGuess[3, intField] = (intGuess[3, intField] + 3d).ToString();
						}
						else if (strBuff == "ENC" | strBuff == "ENCRYPTED")
						{
							intGuess[3, intField] = (intGuess[3, intField] + 3d).ToString();
						}

					}
				}
			}
			// Now guess which is field by collecting the highest one of each

			int intBG;
			var FieldAlloc = new int[8];
			for (intCnt = 1; intCnt <= 3; intCnt++)
			{
				intBestGuess[intCnt] = 0.ToString();
				intBG = 0;
				for (intField = 0; intField <= 7; intField++)
				{
					// is this field and this paramteres the highest seen so far?
					if (Conversions.ToDouble(intGuess[intCnt, intField]) > intBG)
					{
						// does it already have a voting for another paramater, with more points?
						if (FieldAlloc[intField] > Conversions.ToDouble(intGuess[intCnt, intField]))
						{
						}
						// it's already voted more so for another paramater, forget it
						else // ok, assign this data type to this column
						{
							intBG = Conversions.ToInteger(intGuess[intCnt, intField]); // note that this column has got the highest score so far
							intBestGuess[intCnt] = intField.ToString(); // assign the column to that field
							FieldAlloc[intField] = intBG;
						} // make a note of it
					}
				}
			}

			// Apply best guess to listboxes
			for (intField = 0; intField <= 7; intField++)
				cmbField[intField].SelectedIndex = 0;
			for (intField = 1; intField <= 3; intField++)
			{
				strBuff = intBestGuess[intField];
				if (Conversions.ToDouble(strBuff) >= 0d)
				{
					cmbField[Conversions.ToInteger(strBuff)].SelectedIndex = intField;
				}
			}
		}


		private void cmdImportToSys_Click(object eventSender, EventArgs eventArgs)
		{
			int intField, intField1;
			bool blnFreq = default, blnSame = default, blnDone = default;
			short intRow = default, Response, intCol;
			short intFreqCol;
			int intModCol, intNameCol, intToneCol;
			string strBuff;
			int intToneIndex, intChan;
			int intNameCommCOl, intCommentCol, intModeCol, intSpace;
			int intFreeChan;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 12612


							Input:
							On Error Resume Next

							 */
			var cmbField = new ComboBox[9];

			cmbField[0] = _cmbField_0;
			cmbField[1] = _cmbField_1;
			cmbField[2] = _cmbField_2;
			cmbField[3] = _cmbField_3;
			cmbField[4] = _cmbField_4;
			cmbField[5] = _cmbField_5;
			cmbField[6] = _cmbField_6;
			cmbField[7] = _cmbField_7;

			// import data from the grid into freescan
			if (grdField.RowCount == 0)
			{
				Interaction.MsgBox("Please choose Copy From Clipboard first to import the channels.");
				return;
			}
			// First confirm that no two listboxes have the same field other than ignore
			for (intField = 0; intField <= 7; intField++)
			{
				for (intField1 = 0; intField1 <= 7; intField1++)
				{
					if (cmbField[intField].SelectedIndex == cmbField[intField1].SelectedIndex & cmbField[intField].SelectedIndex != 0 & cmbField[intField].SelectedIndex != -1 & intField != intField1)
					{
						blnSame = true;
					}
				}
				if (cmbField[intField].SelectedIndex == 1)
					blnFreq = true;
			}
			if (blnSame == true)
			{
				Interaction.MsgBox("Sorry, but two field names have the same designation. Each field name must be either set to a unique setting (such as TGID) or set to 'Ignore'");
				return;
			}
			if (blnFreq == false)
			{
				Response = (short)Interaction.MsgBox("You haven't designated any fields as containing a TGID. Are you sure you want to continue?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Question), "No frequency information");
				switch (Response)
				{
					case 7: // no?
						return;
					case 6:
						break;
						// yes, continue anyways
				}
			}
			intFreqCol = -1;
			intModeCol = -1;
			intNameCol = -1;
			intCommentCol = -1;
			intNameCommCOl = -1;
			for (intField = 0; intField <= 7; intField++)
			{
				if (cmbField[intField].SelectedIndex == 1)
					intFreqCol = (short)intField;
				if (cmbField[intField].SelectedIndex == 2)
					intNameCol = intField;
				if (cmbField[intField].SelectedIndex == 3)
					intModeCol = intField;
				if (cmbField[intField].SelectedIndex == 4)
					intCommentCol = intField;
				if (cmbField[intField].SelectedIndex == 5)
					intNameCommCOl = intField;
			}
			// finally begin importing stuff

			intFreeChan = 0;
			var loopTo = Module1.MaxChan;
			for (intChan = 1; intChan <= loopTo; intChan++)
			{
				if (string.IsNullOrEmpty(Module1.ChanInfo[intChan, 10]))
					intFreeChan += 1;
			}

			if (intFreeChan < grdField.RowCount & Module1.MaxChan == 32766)
			{
				strBuff = ((int)Interaction.MsgBox("FreeSCAN has insufficient channel memory to hold the requested channels. Delete some and try again. No channels have been imported.", MsgBoxStyle.Exclamation)).ToString();
				return;
			}
			while (blnDone != true)
			{
				// insert chan

				intChan = Module1.InsertChan(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], false);
				if (intChan == -1)
				{
					Interaction.MsgBox("Sorry, but there is insuffcient memory to import any more channels. Delete some and try again.");
					Response = (short)Interaction.MsgBox(intRow + " channels have been imported.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Information));
					My.MyProject.Forms.lblSiteNote.LoadTrunkChanGrid();
					return;
				}
				// frequency
				if (intFreqCol != -1)
				{
					strBuff = Conversions.ToString(grdField[intFreqCol, intRow].Value);

					int argChopMode = 0;
					strBuff = Module1.MakeItKosherSilent(ref strBuff, ref argChopMode); // 0=standard chop
					Module1.ChanInfo[intChan, 2] = strBuff;
				}
				// Mode (Analog, Digital or encrypted)
				if (intModeCol != -1)
				{
					strBuff = Conversions.ToString(grdField[intModeCol, intRow].Value);
					strBuff = Strings.UCase(strBuff);
					if (strBuff == "A" | strBuff == "ANALOG" | strBuff == "FM")
					{
						Module1.ChanInfo[intChan, 6] = "1"; // analog
					}
					else if (strBuff == "D" | strBuff == "DIGITAL" | strBuff == "P25")
					{
						Module1.ChanInfo[intChan, 6] = "2"; // digital
					}
					else if (strBuff == "E" | strBuff == "ENCRYPTED" | strBuff == "ENC")
					{
						Module1.ChanInfo[intChan, 6] = "2";
						Module1.ChanInfo[intChan, 14] = "Encrypted";
					}
					else
					{
						Module1.ChanInfo[intChan, 6] = "0";
					} // Any audio type
				}


				// NAME

				if (intNameCol != -1)
				{
					if (chkKompress.CheckState == 0)
					{
						string argstrItem = Conversions.ToString(grdField[intNameCol, intRow].Value);
						int argChopMode1 = (int)Math.Round(Conversion.Val(((int)chkNoChop.CheckState).ToString()));
						Module1.ChanInfo[intChan, 1] = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode1);
						grdField[intNameCol, intRow].Value = argstrItem;
					}
					else
					{
						string argstrInput = GridData(intRow, intNameCol);
						Module1.ChanInfo[intChan, 1] = Module1.Kompressor(ref argstrInput);
					}
				}
				else
				{
					Module1.ChanInfo[intChan, 1] = "TGID " + Module1.ChanInfo[intChan, 2];
				}

				if (string.IsNullOrEmpty(Module1.ChanInfo[intChan, 4]))
					Module1.ChanInfo[intChan, 4] = 0.ToString();
				if (intCommentCol != -1) // import it into the comment field
				{
					string argstrItem1 = GridData(intRow, intCommentCol);
					int argChopMode2 = 3;
					Module1.ChanInfo[intChan, 14] = Module1.MakeItKosherSilent(ref argstrItem1, ref argChopMode2);
				}

				// NAME+COmment
				if (intNameCommCOl != -1)
				{
					if (chkKompress.CheckState == 0)
					{
						string argstrItem2 = GridData(intRow, intNameCommCOl);
						int argChopMode3 = (int)Math.Round(Conversion.Val(((int)chkNoChop.CheckState).ToString()));
						Module1.ChanInfo[intChan, 1] = Module1.MakeItKosherSilent(ref argstrItem2, ref argChopMode3);
					}
					else
					{
						string argstrInput1 = GridData(intRow, intNameCommCOl);
						Module1.ChanInfo[intChan, 1] = Module1.Kompressor(ref argstrInput1);
					}
					string argstrItem3 = GridData(intRow, intNameCommCOl);
					int argChopMode4 = 3;
					Module1.ChanInfo[intChan, 14] = Module1.MakeItKosherSilent(ref argstrItem3, ref argChopMode4);
				}


				intRow = (short)(intRow + 1);
				if (intRow == grdField.RowCount)
					blnDone = true;
			}
			Response = (short)Interaction.MsgBox(intRow + " channels have been imported.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Information));
			My.MyProject.Forms.lblSiteNote.LoadTrunkChanGrid();
		}

		public string GridData(int intRow, int intCol)
		{
			string GridDataRet = default;
			GridDataRet = Conversions.ToString(grdField[intCol, intRow].Value);
			return GridDataRet;
		}

		private void frmParseTGID_Load(object eventSender, EventArgs eventArgs)
		{
			// initialize combo boxes
			var cmbField = new ComboBox[8];
			int cnt;
			cmbField[0] = _cmbField_0;
			cmbField[1] = _cmbField_1;
			cmbField[2] = _cmbField_2;
			cmbField[3] = _cmbField_3;
			cmbField[4] = _cmbField_4;
			cmbField[5] = _cmbField_5;
			cmbField[6] = _cmbField_6;
			cmbField[7] = _cmbField_7;
			// 1 frequency/tgid
			// 2 tgid name
			// 3comment
			// 4 'name+comment
			for (cnt = 0; cnt <= 7; cnt++)
			{
				cmbField[cnt].Items.Add("Ignore");
				cmbField[cnt].Items.Add("TGID");
				cmbField[cnt].Items.Add("Display");
				cmbField[cnt].Items.Add("Mode");
				cmbField[cnt].Items.Add("Comment");
				cmbField[cnt].Items.Add("Name+Comment");

			}
		}

		// UPGRADE_NOTE: Form_Terminate was upgraded to Form_Terminate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		// UPGRADE_WARNING: frmParseTGID event Form.Terminate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void Form_Terminate_Renamed()
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}

		private void frmParseTGID_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}

		private void DupeGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}
	}
}