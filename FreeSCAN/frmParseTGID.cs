using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmParse : Form
	{
		private string[] strCTCSS = new string[256];
		// FORM FOR CONVENTIONAL CHANNELS

		private void cmdClear_Click(object eventSender, EventArgs eventArgs)
		{
			grdField.Rows.Clear();
		}
		public string GridData(int intRow, int intCol)
		{
			string GridDataRet = default;
			GridDataRet = Conversions.ToString(grdField[intCol, intRow].Value);
			return GridDataRet;
		}
		public void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			My.MyProject.Forms.lblSiteNote.Visible = true;

		}

		private void cmdEZGrab_Click(object eventSender, EventArgs eventArgs)
		{
			string strDelimit;
			var ChanInfo = new string[1001, 16];
			var blnEnd = default(bool);
			int intLW, intIndex = default, intField, intChan;
			string strBuff1, strBuff;
			int intRow;
			int intCol, intLastRow;
			string[] strEntry, PreFilter;
			var optDelimit = new RadioButton[5];
			bool FullAuto = false;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 1427


							Input:
							On Error Resume Next

							 */
			optDelimit[0] = _optDelimit_0;
			optDelimit[1] = _optDelimit_1;
			optDelimit[2] = _optDelimit_2;
			optDelimit[3] = _optDelimit_3;
			optDelimit[4] = _optDelimit_4;


			// 1 frequency/tgid
			// 2 tgid name
			// 3 tone
			// 4 modmode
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
				// optDelimit(3).Checked = True
				txtDelimit.Text = "  ";
				FullAuto = true;
				strDelimit = " ";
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

			ChanInfo[intIndex, 0] = strBuff;
			// setup for custom delimiter
			if (optDelimit[0].Checked & !FullAuto)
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
				// first, see if space is the delimiter
				// if so kill the spaces in between words but not numbers
				strBuff1 = strDelimit;
				if ((strDelimit ?? "") == ' ' & FullAuto)
				{
					PreFilter = Strings.Split(ChanInfo[intChan, 0], strDelimit);
					if (Information.IsNumeric(PreFilter[0])) // is the first one a number
					{
						// if it is, seperate the number, and dump everything else into one field

						ChanInfo[intChan, 0] = Strings.Left(PreFilter[0], Strings.Len(PreFilter[0]) - 1) + Strings.Replace(ChanInfo[intChan, 0], " ", "_", Strings.Len(PreFilter[0]), 1);
						strDelimit = "_";
					}
				}


				strEntry = Strings.Split(ChanInfo[intChan, 0], strDelimit);
				strBuff = Information.UBound(strEntry).ToString();
				if (Conversions.ToDouble(strBuff) > 8d)
					strBuff = 8.ToString();

				var loopTo1 = Conversions.ToInteger(strBuff);
				for (intField = 0; intField <= loopTo1; intField++)
				{

					int argChopMode = 3;
					ChanInfo[intChan, intField + 1] = Module1.MakeItKosherSilent(ref strEntry[intField], ref argChopMode);
				}
				strDelimit = strBuff1;
			}
			// setup grid
			{
				var withBlock = grdField;
				if ((int)chkDelete.CheckState == 1)
				{
					withBlock.Rows.Clear();
					if (intChan <= 0)
					{
						withBlock.RowCount = 0;
					}
					else if (intChan == 1)
					{
						withBlock.RowCount = 1;
					}
					else if (intChan > 1)
					{
						withBlock.RowCount = intChan - 1;
					}
					var loopTo2 = intChan - 1;
					for (intRow = 1; intRow <= loopTo2; intRow++)
					{
						for (intCol = 1; intCol <= 9; intCol++)
						{

							strBuff = ChanInfo[intRow, intCol];
							if (strBuff == "&")
								strBuff = "";
							// uniden frequency import
							if (Conversion.Val(strBuff) >= 25000d)
							{
								strBuff = (Conversion.Val(strBuff) / 10000d).ToString();
							}
							// uniden tone import
							if (Strings.Len(strBuff) == 5)
							{
								if (Strings.Left(strBuff, 1) == "C")
								{
									strBuff1 = Strings.Right(strBuff, 4);
									if (Information.IsNumeric(strBuff1) == true)
									{
										strBuff = (Conversion.Val(strBuff1) / 10d).ToString();
									}
								}
							}

							SetGrid(intRow - 1, intCol - 1, strBuff);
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
						withBlock.RowCount = withBlock.RowCount + intChan - 1;
					}
					strBuff = 0.ToString();
					string cellText;
					var loopTo3 = intChan + intLastRow - 2;
					for (intRow = intLastRow; intRow <= loopTo3; intRow++)
					{
						strBuff = (Conversions.ToDouble(strBuff) + 1d).ToString();
						for (intCol = 1; intCol <= 8; intCol++)
						{
							cellText = ChanInfo[Conversions.ToInteger(strBuff), intCol];
							grdField[intCol - 1, intRow].Value = cellText;

							if (!(cellText == null))
							{
								if (cellText.Length > 8)
								{
									grdField[intCol - 1, intRow].ToolTipText = ChanInfo[Conversions.ToInteger(strBuff), intCol];
								} // if the length > 8 
							} // if not is nothing
						}
					}

				}
				// is the last row blank? then nuke it
				if (withBlock.RowCount > 0)
				{
					strBuff = "0";
					for (intCol = 0; intCol <= 8; intCol++)
					{
						if (!string.IsNullOrEmpty(GridData(withBlock.RowCount - 1, intCol)))
						{
							strBuff = "1";
							break;
						}
					}
					if (strBuff == "0") // nothing in last line? then get rid of it
					{
						withBlock.RowCount = withBlock.RowCount - 1;
					}
				}

			}

			GuessCombo();
		}
		public void SetGrid(int intRow, int intCol, string sData)
		{
			grdField[intCol, intRow].Value = sData;
			if (Strings.Len(sData) > 8)
			{
				grdField[intCol, intRow].ToolTipText = sData;
			}
		}
		public void GuessCombo()
		{
			// This subroutine guesses what what be in each
			// combo box by using analysis

			// CTCSS Variable
			if (chkAutoField.CheckState == 0)
				return;
			int intField;
			int intRow;
			string strBuff;
			var intGuess = new string[5, 9]; // guess type, field number, 1=freq, 2=name,3=tone,4=mod
			int intCnt;
			var intBest = new string[5];
			var intBestGuess = new string[5];
			for (intField = 0; intField <= 8; intField++)
			{
				var loopTo = grdField.RowCount - 1;
				for (intRow = 0; intRow <= loopTo; intRow++)
				{


					strBuff = Strings.Trim(Strings.UCase(GridData(intRow, intField)));
					if (!string.IsNullOrEmpty(strBuff))
					{
						// frequencies

						// intGuess(1, intField) = intGuess(1, intField) + 1
						if (Strings.InStr(strBuff, ".") > 0)
						{
							intGuess[1, intField] = (Conversions.ToDouble(intGuess[1, intField]) + 1d).ToString();
						}
						if (Strings.Len(strBuff) == 7 & Strings.Mid(strBuff, 4, 1) == ".")
						{
							intGuess[1, intField] = (Conversions.ToDouble(intGuess[1, intField]) + 3d).ToString();
						}
						if (Strings.Len(strBuff) == 8 & Strings.Mid(strBuff, 4, 1) == ".")
						{
							intGuess[1, intField] = (Conversions.ToDouble(intGuess[1, intField]) + 3d).ToString();
						}
						if (Strings.Len(strBuff) == 9 & Strings.Mid(strBuff, 4, 1) == ".")
						{
							intGuess[1, intField] = (Conversions.ToDouble(intGuess[1, intField]) + 3d).ToString();
						}
						if (Strings.InStr(strBuff, "-") > 0)
						{
							intGuess[1, intField] = (Conversions.ToDouble(intGuess[1, intField]) - 1d).ToString();
						}
						if (Conversion.Val(strBuff) > 300d & Conversion.Val(strBuff) < 1400d)
						{
							intGuess[1, intField] = (intGuess[1, intField] + 1d).ToString();
						}
						if (Conversion.Val(strBuff) >= 2000d)
						{
							intGuess[1, intField] = (intGuess[1, intField] - 1d).ToString();
						}

						// mod mode
						if (Strings.Len(strBuff) < 4 & Strings.InStr(strBuff, "AM") > 0)
						{
							intGuess[4, intField] = (Conversions.ToDouble(intGuess[4, intField]) + 1d).ToString();
						}
						if (Strings.Len(strBuff) < 4 & Strings.InStr(strBuff, "FM") > 0)
						{
							intGuess[4, intField] = (Conversions.ToDouble(intGuess[4, intField]) + 1d).ToString();
						}
						if (Strings.Len(strBuff) < 4 & Strings.InStr(strBuff, "P25") > 0)
						{
							intGuess[4, intField] = (Conversions.ToDouble(intGuess[4, intField]) + 1d).ToString();
						}
						// name
						if (Strings.Len(strBuff) > 4)
						{
							if (Module1.CheckForNum(ref strBuff) == false)
							{
								intGuess[2, intField] = (Conversions.ToDouble(intGuess[2, intField]) + 1d).ToString();
							}
						}

						// subtract point for the name if it contains typical RR function tags

						if (strBuff == "Emergency Ops" | strBuff == "Fire Dispatch" | strBuff == "Multi-Dispatch" | strBuff == "Law Dispatch" | strBuff == "Interop" | strBuff == "Law Tac" | strBuff == "Public Works" | strBuff == "Fire-Tac")
						{
							intGuess[2, intField] = (Conversions.ToDouble(intGuess[2, intField]) - 2d).ToString();
						}

						// is it really long
						if (Strings.Len(strBuff) >= 9 & Strings.Len(strBuff) <= 16)
						{
							intGuess[2, intField] = (Conversions.ToDouble(intGuess[2, intField]) + 1d).ToString();
						}
						// tone
						// Does it contain any of the tones?
						for (intCnt = 67; intCnt <= 230; intCnt++)
						{
							if (!string.IsNullOrEmpty(strCTCSS[intCnt]) & Strings.Len(strBuff) > 3)
							{
								if (Strings.InStr(strBuff, strCTCSS[intCnt]) > 0)
								{
									intGuess[3, intField] = (Conversions.ToDouble(intGuess[3, intField]) + 1d).ToString();
									intCnt = 230;
								}
								if (Conversion.Val(strBuff) == Conversion.Val(strCTCSS[intCnt]) & Conversion.Val(strBuff) > 0d)
								{
									intGuess[3, intField] = (Conversions.ToDouble(intGuess[3, intField]) + 1d).ToString();
								}
							}
						}

						// Does it contain DCS or PL
						if (Strings.InStr(strBuff, "DCS") > 0)
						{
							intGuess[3, intField] = (Conversions.ToDouble(intGuess[3, intField]) + 5d).ToString();
						}
						else if (Strings.InStr(strBuff, " PL") > 0)
						{
							intGuess[3, intField] = (Conversions.ToDouble(intGuess[3, intField]) + 5d).ToString();
						}
						else if (Strings.InStr(strBuff, "HZ") > 0 & Strings.InStr(strBuff, "MHZ") == 0)
						{
							intGuess[3, intField] = (Conversions.ToDouble(intGuess[3, intField]) + 3d).ToString();
						}
						else if (Strings.InStr(strBuff, "CSQ") > 0)
						{
							intGuess[3, intField] = (Conversions.ToDouble(intGuess[3, intField]) + 3d).ToString();
						}
						else if (Strings.InStr(strBuff, "NAC") > 0)
						{
							intGuess[3, intField] = (intGuess[3, intField] + 3d).ToString();
						}
						else if (Strings.Len(strBuff) > 8) // Too long?
						{
							intGuess[3, intField] = (intGuess[3, intField] - 1d).ToString();
						}

					} // strbuff <> ""
				}
			}
			// Now guess which is field by collecting the highest one of each

			int intBG;
			var FieldAlloc = new int[9];
			for (intCnt = 1; intCnt <= 4; intCnt++)
			{

				intBestGuess[intCnt] = (-1).ToString();
				intBG = 0;
				for (intField = 0; intField <= 8; intField++)
				{


					if (Conversions.ToDouble(intGuess[intCnt, intField]) > intBG) // this field holds the highest param
					{
						// does it already have a voting for another paramater, with more points?


						if (FieldAlloc[intField] > Conversions.ToDouble(intGuess[intCnt, intField]))
						{
						}
						// it's already voted more so for another paramater, forget it
						else
						{


							intBG = Conversions.ToInteger(intGuess[intCnt, intField]);


							intBestGuess[intCnt] = intField.ToString();

							FieldAlloc[intField] = intBG;
						}
					}
				}
			}
			// Apply best guess to listboxes
			for (intField = 0; intField <= 8; intField++)
				cmbField[(short)intField].SelectedIndex = 0;
			for (intField = 1; intField <= 4; intField++)
			{


				strBuff = intBestGuess[intField];
				if (Conversions.ToDouble(strBuff) >= 0d)
				{

					cmbField[Conversions.ToShort(strBuff)].SelectedIndex = intField;
				}
			}
		}

		private void cmdImportToSys_Click(object eventSender, EventArgs eventArgs)
		{
			int intField, intField1;
			bool blnSame = default, blnDone = default;
			int intRow = default, blnFreq = default, Response;
			int intModCol, intFreqCol, intNameCol, intToneCol;
			string strBuff = null;
			int intToneIndex, intChan;
			int intCommentCol, intNameCommCol, intNACDecCol, intNACHexCol;
			var cmbField = new ComboBox[9];

			cmbField[0] = _cmbField_0;
			cmbField[1] = _cmbField_1;
			cmbField[2] = _cmbField_2;
			cmbField[3] = _cmbField_3;
			cmbField[4] = _cmbField_4;
			cmbField[5] = _cmbField_5;
			cmbField[6] = _cmbField_6;
			cmbField[7] = _cmbField_7;
			cmbField[8] = _cmbField_8;
			// import data from the grid into freescan
			if (grdField.RowCount == 0)
			{
				Interaction.MsgBox("Please choose Copy From Clipboard first to import the channels.");
				return;
			}
			// First confirm that no two listboxes have the same field other than ignore
			for (intField = 0; intField <= 8; intField++)
			{
				for (intField1 = 0; intField1 <= 8; intField1++)
				{
					if (cmbField[intField].SelectedIndex == cmbField[intField1].SelectedIndex & cmbField[intField].SelectedIndex != 0 & intField != intField1)
					{
						blnSame = true;
					}
				}

				if (cmbField[intField].SelectedIndex == 1)
					blnFreq = Conversions.ToInteger(true);
			}
			if (blnSame == true)
			{
				Interaction.MsgBox("Sorry, but two field names have the same designation. Each field name must be either set to a unique setting (such as frequency) or set to 'Ignore'");
				return;
			}

			if (blnFreq == Conversions.ToInteger(false))
			{

				Response = (int)Interaction.MsgBox("You haven't designated any fields as containing a frequency. Are you sure you want to continue?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Question), "No frequency information");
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
			intNameCol = -1;
			intToneCol = -1;
			intModCol = -1;
			intCommentCol = -1;
			intNameCommCol = -1;
			intNACHexCol = -1;
			intNACDecCol = -1;
			for (intField = 0; intField <= 8; intField++)
			{
				if (cmbField[intField].SelectedIndex == 1)
					intFreqCol = intField;
				if (cmbField[intField].SelectedIndex == 2)
					intNameCol = intField;
				if (cmbField[intField].SelectedIndex == 3)
					intToneCol = intField;
				if (cmbField[intField].SelectedIndex == 4)
					intModCol = intField;
				if (cmbField[intField].SelectedIndex == 5)
					intCommentCol = intField; // comment
				if (cmbField[intField].SelectedIndex == 6)
					intNameCommCol = intField; // name + comment4
				if (cmbField[intField].SelectedIndex == 7)
					intNACDecCol = intField;
				if (cmbField[intField].SelectedIndex == 8)
					intNACHexCol = intField;
			}
			// finally begin importing stuff
			while (blnDone != true)
			{
				// insert chan

				intChan = Module1.InsertChan(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 10], true);
				if (intChan == -1)
				{
					Interaction.MsgBox("Sorry, but there is insuffcient memory to import any more channels.");
					return;
				}
				// frequency

				if (intFreqCol != -1)
				{
					strBuff = GridData(intRow, intFreqCol);
					strBuff = Module1.MakeItKosherFreqSilent(ref strBuff);
					Module1.ChanInfo[intChan, 2] = strBuff;
				}
				// NAME

				if (intNameCol != -1)
				{
					if (chkKompress.CheckState == 0)
					{
						string argstrItem = GridData(intRow, intNameCol);
						int argChopMode = (int)Math.Round(Conversion.Val(((int)chkNoChop.CheckState).ToString()));
						Module1.ChanInfo[intChan, 1] = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode);
					}
					else
					{
						string argstrInput = GridData(intRow, intNameCol);
						Module1.ChanInfo[intChan, 1] = Module1.Kompressor(ref argstrInput);
					}
				}
				else
				{
					Module1.ChanInfo[intChan, 1] = "";
				}
				// CTCSS
				if (intToneCol != -1)
				{
					// find the right tone for this
					strBuff = Strings.UCase(Strings.Trim(GridData(intRow, intToneCol)));
					for (intToneIndex = 1; intToneIndex <= 233; intToneIndex++)
					{
						if (Strings.InStr(strBuff, strCTCSS[intToneIndex]) > 0 & !string.IsNullOrEmpty(Module1.CTCSS[intToneIndex]))
						{
							Module1.ChanInfo[intChan, 9] = intToneIndex.ToString();
							Module1.ChanInfo[intChan, 12] = 1.ToString(); // set audio type to analog so squelch would work
							break;
						}
					}
					if (strBuff == "CSQ") // carrier squelch operation
					{
						Module1.ChanInfo[intChan, 9] = 0.ToString(); // set tone to none
						Module1.ChanInfo[intChan, 12] = 0.ToString(); // audio type to all
						Module1.ChanInfo[intChan, 4] = 0.ToString(); // modulation=auto
					}
					if (Strings.InStr(strBuff, "NAC") != 0)
					{
						strBuff = Strings.Replace(strBuff, "-", "");
						if (Strings.Left(strBuff, 3) == "NAC")
						{
							strBuff = Mod996.OldMid(strBuff, 4, 4);
						}
						else if (Strings.Right(strBuff, 3) == "NAC")
						{
							strBuff = Strings.Left(strBuff, Strings.InStr(strBuff, "NAC"));

						}
						strBuff = Mod996.MakeItKosherNAC(strBuff);
						Module1.ChanInfo[intChan, 12] = "2";
						Module1.ChanInfo[intChan, 9] = "0";
						Module1.ChanInfo[intChan, 15] = strBuff;
						Module1.ChanInfo[intChan, 12] = 2.ToString(); // set to digital if you set it to NAC
					}
					if (strBuff == "P25" | strBuff == "DIGITAL")
					{
						Module1.ChanInfo[intChan, 4] = 0.ToString(); // set modulation to auto
						Module1.ChanInfo[intChan, 9] = 0.ToString(); // no tone
						Module1.ChanInfo[intChan, 12] = 2.ToString(); // set audio type to digital
					}
				}
				if (string.IsNullOrEmpty(Module1.ChanInfo[intChan, 9]))
				{
					Module1.ChanInfo[intChan, 9] = "0";
					Module1.ChanInfo[intChan, 12] = 0.ToString();
				} // if nothing found set tone to NONE
				  // MOD MODE

				if (intModCol != -1)
				{
					strBuff = Strings.UCase(Strings.Trim(GridData(intRow, intModCol)));
					for (intToneIndex = 5; intToneIndex >= 0; intToneIndex -= 1)
					{
						if (Strings.InStr(strBuff, Module1.ModMode[intToneIndex]) > 0)
						{
							Module1.ChanInfo[intChan, 4] = intToneIndex.ToString();
							intToneIndex = 0;
						}
					}
					// check for digital modulation
					if (strBuff == "P25" | strBuff == "DIGITAL")
					{
						Module1.ChanInfo[intChan, 4] = 0.ToString(); // set modulation to auto
						Module1.ChanInfo[intChan, 9] = 0.ToString(); // no tone
						Module1.ChanInfo[intChan, 12] = 2.ToString(); // set audio type to digital
					}
					if (strBuff == "FMN" | strBuff == "NFM")
					{
						Module1.ChanInfo[intChan, 4] = "2"; // set modulation to NFM"
						Module1.ChanInfo[intChan, 12] = 1.ToString(); // set audio type to analog
					}
				}
				// COMMENT
				if (string.IsNullOrEmpty(Module1.ChanInfo[intChan, 4]))
					Module1.ChanInfo[intChan, 4] = 0.ToString();
				if (intCommentCol != -1) // import it into the comment field
				{
					string argstrItem1 = GridData(intRow, intCommentCol);
					int argChopMode1 = 3;
					Module1.ChanInfo[intChan, 14] = Module1.MakeItKosherSilent(ref argstrItem1, ref argChopMode1);
				}

				// NAME+COmment
				if (intNameCommCol != -1)
				{
					if (chkKompress.CheckState == 0)
					{
						string argstrItem2 = GridData(intRow, intNameCommCol);
						int argChopMode2 = (int)Math.Round(Conversion.Val(((int)chkNoChop.CheckState).ToString()));
						Module1.ChanInfo[intChan, 1] = Module1.MakeItKosherSilent(ref argstrItem2, ref argChopMode2);
					}
					else
					{
						string argstrInput1 = GridData(intRow, intNameCommCol);
						Module1.ChanInfo[intChan, 1] = Module1.Kompressor(ref argstrInput1);
					}
					string argstrItem3 = GridData(intRow, intNameCommCol);
					int argChopMode3 = 3;
					Module1.ChanInfo[intChan, 14] = Module1.MakeItKosherSilent(ref argstrItem3, ref argChopMode3);
				}

				// NAC DEC
				if (intNACDecCol != -1) // import it into the comment field
				{
					strBuff = GridData(intRow, intNACDecCol);
					strBuff = Strings.UCase(Strings.Trim(strBuff));
					string argstrItem4 = strBuff;
					int argChopMode4 = 0;
					strBuff = Module1.MakeItKosherSilent(ref argstrItem4, ref argChopMode4);
					if (!string.IsNullOrEmpty(strBuff))
					{
						Module1.ChanInfo[intChan, 12] = 2.ToString();
					}
					if (Information.IsNumeric(strBuff) == true)
					{
						strBuff = Mod996.MakeItKosherNAC(Conversion.Hex(strBuff));
					}
					else
					{
						strBuff = "SRCH";
					}
					Module1.ChanInfo[intChan, 15] = strBuff;

				}
				// NAC HEX
				if (intNACHexCol != -1) // import it into the comment field
				{
					strBuff = GridData(intRow, intNACHexCol);
					strBuff = Strings.UCase(Strings.Trim(strBuff));
					if (!string.IsNullOrEmpty(strBuff))
					{
						Module1.ChanInfo[intChan, 12] = 2.ToString();
					}
					bool argToInteger = true;
					if (Module1.HexToDec(ref strBuff, ref argToInteger) > 0)
					{
						strBuff = Mod996.MakeItKosherNAC(strBuff);
						Module1.ChanInfo[intChan, 15] = strBuff;
					}
					else
					{
						Module1.ChanInfo[intChan, 15] = "SRCH";
					}
				}
				intRow += 1;
				if (intRow == grdField.RowCount)
					blnDone = true;
			}


			Response = (int)Interaction.MsgBox(intRow + " channels have been imported.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Information));
			My.MyProject.Forms.lblSiteNote.LoadConvChanGrid();
		}


		private void frmParse_Activated(object eventSender, EventArgs eventArgs)
		{
			// grdField.Clear()
			// grdField.Rowcount = 0
		}

		private void frmParse_Load(object eventSender, EventArgs eventArgs)
		{
			// initialize combo boxes
			// CTCSS Variable

			strCTCSS[64] = "67.0";
			strCTCSS[65] = "69.3";
			strCTCSS[66] = "71.9";
			strCTCSS[67] = "74.4";
			strCTCSS[68] = "77.0";
			strCTCSS[69] = "79.7";
			strCTCSS[70] = "82.5";
			strCTCSS[71] = "85.4";
			strCTCSS[72] = "88.5";
			strCTCSS[73] = "91.5";
			strCTCSS[74] = "94.8";
			strCTCSS[75] = "97.4";
			strCTCSS[76] = "100.0";
			strCTCSS[77] = "103.5";
			strCTCSS[78] = "107.2";
			strCTCSS[79] = "110.9";
			strCTCSS[80] = "114.8";
			strCTCSS[81] = "118.8";
			strCTCSS[82] = "123.0";
			strCTCSS[83] = "127.3";
			strCTCSS[84] = "131.8";
			strCTCSS[85] = "136.5";
			strCTCSS[86] = "141.3";
			strCTCSS[87] = "146.2";
			strCTCSS[88] = "151.4";
			strCTCSS[89] = "156.7";
			strCTCSS[90] = "159.8";
			strCTCSS[91] = "162.2";
			strCTCSS[92] = "165.5";
			strCTCSS[93] = "167.9";
			strCTCSS[94] = "171.3";
			strCTCSS[95] = "173.8";
			strCTCSS[96] = "177.3";
			strCTCSS[97] = "179.9";
			strCTCSS[98] = "183.5";
			strCTCSS[99] = "186.2";
			strCTCSS[100] = "189.9";
			strCTCSS[101] = "192.8";
			strCTCSS[102] = "196.6";
			strCTCSS[103] = "199.5";
			strCTCSS[104] = "203.5";
			strCTCSS[105] = "206.5";
			strCTCSS[106] = "210.7";
			strCTCSS[107] = "218.1";
			strCTCSS[108] = "225.7";
			strCTCSS[109] = "229.1";
			strCTCSS[110] = "233.6";
			strCTCSS[111] = "241.8";
			strCTCSS[112] = "250.3";
			strCTCSS[113] = "254.1";
			strCTCSS[127] = "SEARCH";
			strCTCSS[128] = "023";
			strCTCSS[129] = "025";
			strCTCSS[130] = "026";
			strCTCSS[131] = "031";
			strCTCSS[132] = "032";
			strCTCSS[133] = "036";
			strCTCSS[134] = "043";
			strCTCSS[135] = "047";
			strCTCSS[136] = "051";
			strCTCSS[137] = "053";
			strCTCSS[138] = "054";
			strCTCSS[139] = "065";
			strCTCSS[140] = "071";
			strCTCSS[141] = "072";
			strCTCSS[142] = "073";
			strCTCSS[143] = "074";
			strCTCSS[144] = "114";
			strCTCSS[145] = "115";
			strCTCSS[146] = "116";
			strCTCSS[147] = "122";
			strCTCSS[148] = "125";
			strCTCSS[149] = "131";
			strCTCSS[150] = "132";
			strCTCSS[151] = "134";
			strCTCSS[152] = "143";
			strCTCSS[153] = "145";
			strCTCSS[154] = "152";
			strCTCSS[155] = "155";
			strCTCSS[156] = "156";
			strCTCSS[157] = "162";
			strCTCSS[158] = "165";
			strCTCSS[159] = "172";
			strCTCSS[160] = "174";
			strCTCSS[161] = "205";
			strCTCSS[162] = "212";
			strCTCSS[163] = "223";
			strCTCSS[164] = "225";
			strCTCSS[165] = "226";
			strCTCSS[166] = "243";
			strCTCSS[167] = "244";
			strCTCSS[168] = "245";
			strCTCSS[169] = "246";
			strCTCSS[170] = "251";
			strCTCSS[171] = "252";
			strCTCSS[172] = "255";
			strCTCSS[173] = "261";
			strCTCSS[174] = "263";
			strCTCSS[175] = "265";
			strCTCSS[176] = "266";
			strCTCSS[177] = "271";
			strCTCSS[178] = "274";
			strCTCSS[179] = "306";
			strCTCSS[180] = "311";
			strCTCSS[181] = "315";
			strCTCSS[182] = "325";
			strCTCSS[183] = "331";
			strCTCSS[184] = "332";
			strCTCSS[185] = "343";
			strCTCSS[186] = "346";
			strCTCSS[187] = "351";
			strCTCSS[188] = "356";
			strCTCSS[189] = "364";
			strCTCSS[190] = "365";
			strCTCSS[191] = "371";
			strCTCSS[192] = "411";
			strCTCSS[193] = "412";
			strCTCSS[194] = "413";
			strCTCSS[195] = "423";
			strCTCSS[196] = "431";
			strCTCSS[197] = "432";
			strCTCSS[198] = "445";
			strCTCSS[199] = "446";
			strCTCSS[200] = "452";
			strCTCSS[201] = "454";
			strCTCSS[202] = "455";
			strCTCSS[203] = "462";
			strCTCSS[204] = "464";
			strCTCSS[205] = "465";
			strCTCSS[206] = "466";
			strCTCSS[207] = "503";
			strCTCSS[208] = "506";
			strCTCSS[209] = "516";
			strCTCSS[210] = "523";
			strCTCSS[211] = "526";
			strCTCSS[212] = "532";
			strCTCSS[213] = "546";
			strCTCSS[214] = "565";
			strCTCSS[215] = "606";
			strCTCSS[216] = "612";
			strCTCSS[217] = "624";
			strCTCSS[218] = "627";
			strCTCSS[219] = "631";
			strCTCSS[220] = "632";
			strCTCSS[221] = "654";
			strCTCSS[222] = "662";
			strCTCSS[223] = "664";
			strCTCSS[224] = "703";
			strCTCSS[225] = "712";
			strCTCSS[226] = "723";
			strCTCSS[227] = "731";
			strCTCSS[228] = "732";
			strCTCSS[229] = "734";
			strCTCSS[230] = "743";
			strCTCSS[231] = "754";
			int cmb;

			for (cmb = 0; cmb <= 8; cmb++)
			{

				cmbField[(short)cmb].Items.Clear();
				cmbField[(short)cmb].Items.Add("Ignore");
				cmbField[(short)cmb].Items.Add("Frequency");
				cmbField[(short)cmb].Items.Add("Name");
				cmbField[(short)cmb].Items.Add("Tone");
				cmbField[(short)cmb].Items.Add("Modulation");
				cmbField[(short)cmb].Items.Add("Comment");
				cmbField[(short)cmb].Items.Add("Name+Comment");
				cmbField[(short)cmb].Items.Add("NAC(Dec)");
				cmbField[(short)cmb].Items.Add("NAC(Hex)");
				cmbField[(short)cmb].SelectedIndex = 0;
			}

		}

		private void Form_Terminate_Renamed()
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}

		private void frmParse_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}
	}
}