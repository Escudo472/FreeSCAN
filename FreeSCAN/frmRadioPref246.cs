using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmRadioPref246 : Form
	{


		public void LoadData()
		{
			if (Module1.blnDebug == false)
				;
			// loads all data into the preferences form, from memory
			// general setting
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 191


							Input:
							On Error Resume Next

							 */
			string[] strBuff;
			int cnt, cnt1, introw, introwcnt;


			CheckBox1.Checked = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "CustAdv", Conversions.ToString(false)));
			var optbacklight1 = new RadioButton[11];
			optbacklight1[0] = _optBackLight1_0;
			optbacklight1[1] = _optBackLight1_1;
			optbacklight1[2] = _optBackLight1_2;
			optbacklight1[3] = _optBackLight1_3;
			optbacklight1[4] = _optBackLight1_4;
			optbacklight1[5] = _optBackLight1_5;
			optbacklight1[6] = _optBackLight1_6;
			optbacklight1[7] = _optBackLight1_7;
			optbacklight1[8] = _optBackLight1_8;
			optbacklight1[9] = _optBackLight1_9;
			optbacklight1[10] = _optBackLight1_10;

			switch (Module1.RadioSetting[1] ?? "")
			{
				case "LOW":
					optbacklight1[1].Checked = true;
					break;
				case "MIDL":
					optbacklight1[2].Checked = true;
					break;
				case "HIGH":
					optbacklight1[3].Checked = true;
					break;
				case "+POL":
					optbacklight1[4].Checked = true;
					break;
				case "-POL":
					optbacklight1[5].Checked = true;
					break;
				default:
					optbacklight1[0].Checked = true;
					break;
			}

			// backlight colour
			switch (Module1.RadioSetting[2] ?? "")
			{
				case "GREEN":
					optBacklightGreen.Checked = true;
					break;
				case "BLUE":
					optBacklightBlue.Checked = true;
					break;
				case "RED":
					optBacklightRed.Checked = true;
					break;
				case "MAGENTA":
					optBacklightMagenta.Checked = true;
					break;
				case "CYAN":
					optBacklightCyan.Checked = true;
					break;
				case "YELLOW":
					optBacklightYellow.Checked = true;
					break;
				case "WHITE":
					optBacklightWhite.Checked = true;
					break;
			}
			// default state
			cmbState.SelectedIndex = (int)Math.Round(Conversion.Val(Module1.RadioSetting[109]) - 1d);
			// xt brightness
			cnt = (int)Math.Round(Conversion.Val(Module1.RadioSetting[95]));
			if (cnt >= 1 & cnt <= 3)
			{
				sldXTBright.Value = cnt;
			}
			else
			{
				Module1.RadioSetting[95] = "2";
				sldXTBright.Value = 2;
			}
			// xt channel logging
			switch (Module1.RadioSetting[96] ?? "")
			{
				case "0":
					optXTChanLog0.Checked = true;
					break;
				case "1":
					optXTChanLog1.Checked = true;
					break;
				case "2":
					optXTChanLog2.Checked = true;
					break;
				default:
					optXTChanLog0.Checked = true;
					Module1.RadioSetting[96] = "0";
					break;
			}
			// xt p25 low pass
			chkXTP25LP.Checked = Module1.MakeBoolean(ref Module1.RadioSetting[106]);
			// xt global att                                        
			chkXTGlobalAtt.Checked = Module1.MakeBoolean(ref Module1.RadioSetting[97]);
			// xt key safe and key lock
			chkXTKeySafe.Checked = Module1.MakeBoolean(ref Module1.RadioSetting[105]);
			chkXTKeyLock.Checked = Module1.MakeBoolean(ref Module1.RadioSetting[104]);
			// xt battery charge time
			if (Conversion.Val(Module1.RadioSetting[107]) > 0d & Conversion.Val(Module1.RadioSetting[107]) <= 16d)
			{
				cmbBatChg.Text = Module1.RadioSetting[107];
			}
			else
			{
				cmbBatChg.Text = "5";
				Module1.RadioSetting[107] = "5";
			}
			// xt unit ID
			chkUnitID.CheckState = (CheckState)Module1.MakeBinary(ref Module1.RadioSetting[108]);
			// XT Global IF Exchange
			introwcnt = 0;
			{
				var withBlock = grdGIF;
				withBlock.Rows.Clear();
				withBlock.RowCount = 1;
				if (Module1.strIFEX is Array)
				{
					var loopTo = Information.UBound(Module1.strIFEX);
					for (introw = 1; introw <= loopTo; introw++)
					{
						if (Conversion.Val(Module1.strIFEX[introw]) > 0d)
						{
							introwcnt += 1;
						}
					}
					withBlock.RowCount = introwcnt + 1;
					introwcnt = 0;
					var loopTo1 = Information.UBound(Module1.strIFEX);
					for (introw = 1; introw <= loopTo1; introw++)
					{

						if (Conversion.Val(Module1.strIFEX[introw]) > 0d)
						{
							var tmp = Module1.strIFEX;
							double argdblFreq = Conversions.ToDouble(tmp[introw]);
							grdGIF[0, introwcnt].Value = Module1.FormatFreq(ref argdblFreq);
							tmp[introw] = argdblFreq.ToString();
							introwcnt += 1;
						}
					}
				}
			}

			// battery save

			chkBatSave.CheckState = (CheckState)Module1.MakeBinary(ref Module1.RadioSetting[86]);
			switch (Module1.RadioSetting[85] ?? "") // handheld backlight mode
			{
				case "10":
					optbacklight1[7].Checked = true;
					break;
				case "30":
					optbacklight1[8].Checked = true;
					break;
				case "KY":
					optbacklight1[9].Checked = true;
					break;
				case "SQ":
					optbacklight1[10].Checked = true;
					break;
				default:
					optbacklight1[6].Checked = true;
					break;
			}
			// lcd settings
			switch (Module1.RadioSetting[28] ?? "")
			{
				case "1":
					optMode1.Checked = true;
					break;
				case "2":
					optMode2.Checked = true;
					break;
				default:
					OptMode3.Checked = true;
					break;
			}
			chkActChanDisp.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.RadioSetting[30]));
			chkLCDFlip.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.RadioSetting[31]));
			sldLCDContrast.Value = (int)Math.Round(Conversion.Val(Module1.RadioSetting[29]));

			txtStartupMsg1.Text = Module1.RadioSetting[5];
			txtStartUpMsg2.Text = Module1.RadioSetting[6];
			txtStartUpMsg3.Text = Module1.RadioSetting[22];
			txtStartUpMsg4.Text = Module1.RadioSetting[23];

			switch (Module1.RadioSetting[4] ?? "") // key beep off/level/auto
			{
				case var @case when @case == (99.ToString() ?? ""):
					sldKeyBeep.Value = 16;
					break;
				default:
					sldKeyBeep.Value = (int)Math.Round(Conversion.Val(Module1.RadioSetting[4]));
					break;
			}
			// AGC stuff

			var tmp1 = Module1.RadioSetting;
			long argintPos = Conversions.ToLong(tmp1[25]);
			chkAnalogAGC.CheckState = (CheckState)Module1.MakePositive(ref argintPos);
			tmp1[25] = argintPos.ToString();

			var tmp2 = Module1.RadioSetting;
			long argintPos1 = Conversions.ToLong(tmp2[26]);
			chkDigitalAGC.CheckState = (CheckState)Module1.MakePositive(ref argintPos1);
			tmp2[26] = argintPos1.ToString();
			strBuff = null;
			strBuff = Strings.Split(Module1.RadioSetting[87], ",");
			var cmbAGc = new ComboBox[6];
			cmbAGc[0] = _cmbAGC_0;
			cmbAGc[1] = _cmbAGC_1;
			cmbAGc[2] = _cmbAGC_2;
			cmbAGc[3] = _cmbAGC_3;
			cmbAGc[4] = _cmbAGC_4;
			cmbAGc[5] = _cmbAGC_5;
			if (Information.UBound(strBuff) == 5) // good data
			{
				for (cnt = 0; cnt <= 5; cnt++)
					cmbAGc[cnt].Text = Conversion.Val(strBuff[cnt]).ToString();
			}
			else
			{
				// load defaults
				cmbAGc[0].SelectedIndex = 4;
				cmbAGc[1].SelectedIndex = 5;
				cmbAGc[2].SelectedIndex = 6;
				cmbAGc[3].SelectedIndex = 8;
				cmbAGc[4].SelectedIndex = 5;
				cmbAGc[5].SelectedIndex = 6;
			}
			// p25 wait time
			cmbP25Wait.Text = Conversion.Val(Module1.RadioSetting[88]).ToString();
			var optprimode = new RadioButton[3];
			optprimode[0] = _optPriMode_0;
			optprimode[1] = _optPriMode_1;
			optprimode[2] = _optPriMode_2;
			switch (Module1.RadioSetting[3] ?? "")
			{
				case "0":
					optprimode[0].Checked = true;
					break;
				case "1":
					optprimode[1].Checked = true;
					break;
				default:
					optprimode[2].Checked = true;
					Module1.RadioSetting[3] = "2";
					break;
			}
			if (Conversion.Val(Module1.RadioSetting[89]) > 0d)
			{
				MaxPriChan.Text = Module1.RadioSetting[89];
			}
			else
			{
				MaxPriChan.Text = "100";
				Module1.RadioSetting[89] = "100";
			}
			if (Conversion.Val(Module1.RadioSetting[93]) > 0d)
			{
				PriIntTime.Text = Module1.RadioSetting[93];
			}
			else
			{
				PriIntTime.Text = "1";
				Module1.RadioSetting[93] = "1";
			}

			// gps settings
			// gps setting
			var optGPSDispMode = new RadioButton[5];
			optGPSDispMode[0] = _optGPSDispMode_0;
			optGPSDispMode[1] = _optGPSDispMode_1;
			optGPSDispMode[2] = _optGPSDispMode_2;
			optGPSDispMode[3] = _optGPSDispMode_3;
			optGPSDispMode[4] = _optGPSDispMode_4;
			optGPSDispMode[(int)Math.Round(Conversion.Val(Module1.RadioSetting[46]))].Checked = true; // gps display mode
			chkGPSKM.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.RadioSetting[47])); // use km instead of miles
			if (Module1.RadioSetting[49] == "DMS")
			{
				chkGPSDMS.Checked = true; // use dms instead of deg
			}
			else
			{
				chkGPSDMS.Checked = false;
			}
			chkGPSTimeFormat.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.RadioSetting[48])); // use 24 hour format
			if (!string.IsNullOrEmpty(Module1.RadioSetting[50])) // GMT offset
			{
				cmbGPSTimeZone.Text = Conversion.Val(Module1.RadioSetting[50]).ToString();
			}
			else
			{
				cmbGPSTimeZone.Text = "0";
			}
			var optCCMode = new RadioButton[3];

			optCCMode[0] = _optCCMode_0;
			optCCMode[1] = _optCCMode_1;
			optCCMode[2] = _optCCMode_2;
			// close call setting
			switch (Module1.RadioSetting[7] ?? "") // close call mode
			{
				case "2":
					optCCMode[2].Checked = true;
					break;
				case var case1 when case1 == (1.ToString() ?? ""):
					optCCMode[1].Checked = true;
					break;
				default:
					optCCMode[0].Checked = true;
					break;
			}

			// close call bands
			var chkCCBand = new CheckBox[7];
			chkCCBand[0] = _chkCCBand_0;
			chkCCBand[1] = _chkCCBand_1;
			chkCCBand[2] = _chkCCBand_2;
			chkCCBand[3] = _chkCCBand_3;
			chkCCBand[4] = _chkCCBand_4;
			chkCCBand[5] = _chkCCBand_5;
			chkCCBand[6] = _chkCCBand_6;
			for (cnt = 1; cnt <= 7; cnt++)
			{
				if (Strings.Mid(Module1.RadioSetting[14], cnt, 1) == "1")
				{
					chkCCBand[cnt - 1].CheckState = CheckState.Checked;
				}
				else
				{
					chkCCBand[cnt - 1].CheckState = CheckState.Unchecked;
				}
			}
			// close call xt alert light and pat
			if (!string.IsNullOrEmpty(Module1.RadioSetting[99]))
			{
				cmbCCAltCol.Text = Module1.RadioSetting[99];
			}
			else
			{
				cmbCCAltCol.Text = "Off";
				Module1.RadioSetting[99] = "OFF";
			}
			switch (Module1.RadioSetting[100] ?? "")
			{
				case "0":
					cmbCCAltPat.Text = "On";
					break;
				case "1": // slow
					cmbCCAltPat.Text = "Slow";
					break;
				case "2": // fast
					cmbCCAltPat.Text = "Fast";
					break;
			}
			// alert mode
			var optalertmode = new RadioButton[4];
			optalertmode[0] = _optAlertMode_0;
			optalertmode[1] = _optAlertMode_1;
			optalertmode[2] = _optAlertMode_2;
			optalertmode[3] = _optAlertMode_3;
			switch (Module1.RadioSetting[27] ?? "")
			{
				case "B":
					optalertmode[1].Checked = true;
					break;
				case "L":
					optalertmode[2].Checked = true;
					break;
				case "A":
					optalertmode[3].Checked = true;
					break;
				default:
					optalertmode[0].Checked = true;
					Module1.RadioSetting[27] = "N";
					break;
			}

			// cc alert
			cmbCloseCallAlertType.Text = Module1.RadioSetting[13];
			sldCCVol.Value = (int)Math.Round(Conversion.Val(Module1.RadioSetting[15]));

			// cc general options
			cmbCCPauseTime.Text = Module1.RadioSetting[11];
			cmbMaxAutoStore.Text = (Conversion.Val(Module1.RadioSetting[32]) - 1d).ToString(); // i can see this crashing!
			cmbCCQuickKey.Text = Module1.RadioSetting[9];
			chkCCHits.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.RadioSetting[10]));
			chkCloseCallOverride.Checked = Module1.MakeBoolean(ref Module1.RadioSetting[8]);
			switch (Module1.RadioSetting[24] ?? "")
			{
				case "0":
					optCCCodeSearch0.Checked = true;
					break;
				case "1":
					optCCCodeSearch1.Checked = true;
					break;
				default:
					optCCCodeSearch2.Checked = true;
					break;
			}

			chkCCAGCA.Checked = Module1.MakeBoolean(ref Module1.RadioSetting[101]);
			chkCCAGCD.Checked = Module1.MakeBoolean(ref Module1.RadioSetting[102]);
			// load custom search variables
			// setup up the grid
			LoadCustGrid();
			// load custom lockout frequencies
			LoadgrdFreqLO();

			// search key
			var cmbSearchKey = new ComboBox[6];
			cmbSearchKey[0] = _cmbSearchKey_0;
			cmbSearchKey[1] = _cmbSearchKey_1;
			cmbSearchKey[2] = _cmbSearchKey_2;
			cmbSearchKey[3] = _cmbSearchKey_3;
			cmbSearchKey[4] = _cmbSearchKey_4;
			cmbSearchKey[5] = _cmbSearchKey_5;
			for (cnt = 0; cnt <= 5; cnt++)
				cmbSearchKey[cnt].Text = Module1.RadioSetting[34 + cnt];
			cmbSSsystem.SelectedIndex = 1;

			LoadServSearchFrame();
			// searching tab


			cmbSSStep.Text = Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.RadioSetting[17])), 0];
			cmbSSModMode.Text = Module1.RadioSetting[18];
			cmbSSDelay.Text = Module1.RadioSetting[21];
			cmbSSHold.Text = Conversion.Val(Module1.RadioSetting[24]).ToString();
			cmbMaxAutoStore.Text = Module1.RadioSetting[32];
			chkSSAtt.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.RadioSetting[33]));
			chkSSDataSkip.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.RadioSetting[40]));
			chkSSRepeater.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.RadioSetting[41]));
			chkCCTapeOut.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.RadioSetting[42]));
			var chkbsc = new CheckBox[16];
			chkbsc[0] = _chkBSC_0;
			chkbsc[1] = _chkBSC_1;
			chkbsc[2] = _chkBSC_2;
			chkbsc[3] = _chkBSC_3;
			chkbsc[4] = _chkBSC_4;
			chkbsc[5] = _chkBSC_5;
			chkbsc[6] = _chkBSC_6;
			chkbsc[7] = _chkBSC_7;
			chkbsc[8] = _chkBSC_8;
			chkbsc[9] = _chkBSC_9;
			chkbsc[10] = _chkBSC_10;
			chkbsc[11] = _chkBSC_11;
			chkbsc[12] = _chkBSC_12;
			chkbsc[13] = _chkBSC_13;
			chkbsc[14] = _chkBSC_14;
			chkbsc[15] = _chkBSC_15;

			for (cnt = 0; cnt <= 15; cnt++)
				chkbsc[cnt].CheckState = (CheckState)Math.Round(Conversion.Val(Strings.Mid(Module1.RadioSetting[43], cnt + 1, 1)));
			var txtBBS = new TextBox[20];
			txtBBS[0] = _txtBBS_0;
			txtBBS[1] = _txtBBS_1;
			txtBBS[2] = _txtBBS_2;
			txtBBS[3] = _txtBBS_3;
			txtBBS[4] = _txtBBS_4;
			txtBBS[5] = _txtBBS_5;
			txtBBS[6] = _txtBBS_6;
			txtBBS[7] = _txtBBS_7;
			txtBBS[8] = _txtBBS_8;
			txtBBS[9] = _txtBBS_9;
			txtBBS[10] = _txtBBS_10;
			txtBBS[11] = _txtBBS_11;
			txtBBS[12] = _txtBBS_12;
			txtBBS[13] = _txtBBS_13;
			txtBBS[14] = _txtBBS_14;
			txtBBS[15] = _txtBBS_15;
			txtBBS[16] = _txtBBS_16;
			txtBBS[17] = _txtBBS_17;
			txtBBS[18] = _txtBBS_18;
			txtBBS[19] = _txtBBS_19;
			// broadcast band screening
			for (cnt = 0; cnt <= 19; cnt++)
				txtBBS[cnt].Text = Strings.Format(Conversion.Val(Module1.RadioSetting[51 + cnt]), "###0.0000");
			// lcd contrast
			sldLCDContrast.Value = Conversions.ToInteger(Module1.RadioSetting[29]);

			// weather alert
			// checkboxes
			strBuff = null;
			strBuff = Strings.Split(Module1.RadioSetting[71], "\t");
			var chkWX = new CheckBox[4];
			chkWX[0] = _chkWX_0;
			chkWX[1] = _chkWX_1;
			chkWX[2] = _chkWX_2;
			var loopTo2 = Information.UBound(strBuff);
			for (cnt = 0; cnt <= loopTo2; cnt++)
			{
				if (cnt < 3)
				{
					chkWX[cnt].CheckState = (CheckState)Math.Round(Conversion.Val(strBuff[cnt]));
				}
			}
			strBuff = null;
			// text boxes
			var txtwx = new TextBox[46];
			txtwx[0] = _txtWX_0;
			txtwx[1] = _txtWX_1;
			txtwx[2] = _txtWX_2;
			txtwx[3] = _txtWX_3;
			txtwx[4] = _txtWX_4;
			txtwx[5] = _txtWX_5;
			txtwx[6] = _txtWX_6;
			txtwx[7] = _txtWX_7;
			txtwx[8] = _txtWX_8;
			txtwx[9] = _txtWX_9;
			txtwx[10] = _txtWX_10;
			txtwx[11] = _txtWX_11;
			txtwx[12] = _txtWX_12;
			txtwx[13] = _txtWX_13;
			txtwx[14] = _txtWX_14;
			txtwx[15] = _txtWX_15;
			txtwx[16] = _txtWX_16;
			txtwx[17] = _txtWX_17;
			txtwx[18] = _txtWX_18;
			txtwx[19] = _txtWX_19;
			txtwx[20] = _txtWX_20;
			txtwx[21] = _txtWX_21;
			txtwx[22] = _txtWX_22;
			txtwx[23] = _txtWX_23;
			txtwx[24] = _txtWX_24;
			txtwx[25] = _txtWX_25;
			txtwx[26] = _txtWX_26;
			txtwx[27] = _txtWX_27;
			txtwx[28] = _txtWX_28;
			txtwx[29] = _txtWX_29;

			txtwx[30] = _txtWX_30;
			txtwx[31] = _txtWX_31;
			txtwx[32] = _txtWX_32;
			txtwx[33] = _txtWX_33;
			txtwx[34] = _txtWX_34;
			txtwx[35] = _txtWX_35;
			txtwx[36] = _txtWX_36;
			txtwx[37] = _txtWX_37;
			txtwx[38] = _txtWX_38;
			txtwx[39] = _txtWX_39;
			txtwx[40] = _txtWX_40;
			txtwx[41] = _txtWX_41;
			txtwx[42] = _txtWX_42;
			txtwx[43] = _txtWX_43;
			txtwx[44] = _txtWX_44;



			if (!string.IsNullOrEmpty(Module1.RadioSetting[72]))
			{
				strBuff = Strings.Split(Module1.RadioSetting[72], "\t");
				var loopTo3 = Information.UBound(strBuff);
				for (cnt = 0; cnt <= loopTo3; cnt++)
				{
					if (cnt < 45)
					{
						txtwx[cnt].Text = strBuff[cnt];
					}
				}
			}
			else
			{
				for (cnt = 1; cnt <= 44; cnt++)
					txtwx[cnt].Text = "";
				txtwx[0].Text = "SAME 1";
				txtwx[9].Text = "SAME 2";
				txtwx[18].Text = "SAME 3";
				txtwx[27].Text = "SAME 4";
				txtwx[36].Text = "SAME 5";
			}
			// delay
			cmbWXDelay.SelectedIndex = (int)Math.Round(Conversion.Val(Module1.RadioSetting[73]));

			// ***********************fire tone out**********************************
			strBuff = null;
			grdToneOut.Rows.Clear();
			grdToneOut.RowCount = 10;

			// names

			strBuff = Strings.Split(Module1.RadioSetting[74], "\t");

			if (Information.UBound(strBuff) == 45)
			{
				for (cnt = 0; cnt <= 9; cnt++)

					grdToneOut[0, cnt].Value = strBuff[cnt];
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[0, cnt].Value = "Tone Out " + (cnt + 1);
			}

			// base freq
			cnt1 = 0;
			strBuff = null;
			strBuff = Strings.Split(Module1.RadioSetting[75], "\t");
			if (Information.UBound(strBuff) == 45)
			{
				for (cnt = 1; cnt <= 37; cnt += 4)
				{
					double argdblFreq1 = Conversion.Val(strBuff[cnt1]);
					grdToneOut[1, cnt1].Value = Module1.FormatFreq(ref argdblFreq1);
					cnt1 += 1;
				}
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
				{
					grdToneOut[1, cnt1].Value = "0.0000";
					cnt1 += 1;
				}
			}

			// Tones A & B
			strBuff = null;
			cnt1 = 0;
			strBuff = Strings.Split(Module1.RadioSetting[76], "\t");
			if (Information.UBound(strBuff) == 20)
			{
				for (cnt = 0; cnt <= 18; cnt += 2)
				{
					grdToneOut[2, cnt1].Value = strBuff[cnt];
					grdToneOut[3, cnt1].Value = strBuff[cnt + 1];
					cnt1 += 1;
				}
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
				{
					grdToneOut[2, cnt].Value = "0";
					grdToneOut[3, cnt].Value = "0";
				}
			}

			// modulation
			strBuff = null;
			cnt1 = 0;
			strBuff = Strings.Split(Module1.RadioSetting[81], ",");
			if (Information.UBound(strBuff) == 9)
			{
				for (cnt = 0; cnt <= 9; cnt++)
				{
					switch (strBuff[cnt] ?? "")
					{
						case "AUTO":
							grdToneOut[5, cnt].Value = "AUTO";
							break;
						case "FM":
							grdToneOut[5, cnt].Value = "FM";
							break;
						case "NFM":
							grdToneOut[5, cnt].Value = "NFM";
							break;
					}
				}
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[5, cnt].Value = "AUTO";
			}

			// alert tone type
			strBuff = null;
			cnt1 = 0;
			strBuff = Strings.Split(Module1.RadioSetting[77], "\t");
			if (Information.UBound(strBuff) == 45)
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[6, cnt].Value = Conversion.Val(strBuff[cnt]).ToString();
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[6, cnt].Value = "0";
			}
			// alert tone level
			strBuff = null;
			cnt1 = 0;
			strBuff = Strings.Split(Module1.RadioSetting[78], "\t");
			if (Information.UBound(strBuff) == 45)
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[7, cnt].Value = Conversion.Val(strBuff[cnt]).ToString();
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[7, cnt].Value = "0";
			}
			// delay
			strBuff = null;
			cnt1 = 0;
			strBuff = Strings.Split(Module1.RadioSetting[79], "\t");
			if (Information.UBound(strBuff) == 45)
			{
				for (cnt = 0; cnt <= 9; cnt++)
				{
					if (!string.IsNullOrEmpty(strBuff[cnt]))
					{
						grdToneOut[4, cnt].Value = strBuff[cnt];
					}
					else
					{
						grdToneOut[4, cnt].Value = "2";
					}
				}
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[4, cnt].Value = "2";
			}
			// record
			strBuff = null;
			cnt1 = 0;
			strBuff = Strings.Split(Module1.RadioSetting[80], "\t");
			if (Information.UBound(strBuff) == 45)
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[12, cnt].Value = Module1.MakeBoolean(ref strBuff[cnt]);
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[12, cnt].Value = CheckState.Checked;
			}
			// alert colour
			strBuff = null;
			strBuff = Strings.Split(Module1.RadioSetting[90], ",");
			if (Information.UBound(strBuff) == 9)
			{
				for (cnt = 0; cnt <= 9; cnt++)
				{
					if (Strings.Len(strBuff[cnt]) > 2)
					{
						grdToneOut[8, cnt].Value = Mod996.TCase(strBuff[cnt]);
					}
					else
					{
						grdToneOut[8, cnt].Value = "Off";
					}
				}
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[8, cnt].Value = "Off";
			}
			// alert pattern
			strBuff = null;
			cnt1 = 0;
			strBuff = Strings.Split(Module1.RadioSetting[91], ",");
			if (Information.UBound(strBuff) == 9)
			{
				for (cnt = 0; cnt <= 9; cnt++)
				{
					switch (strBuff[cnt] ?? "")
					{
						case "0":  // on
							grdToneOut[9, cnt].Value = "On";
							break;
						case "1":  // slow
							grdToneOut[9, cnt].Value = "Slow";
							break;
						case "2":
							grdToneOut[9, cnt].Value = "Fast";
							break;
					}

				}
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[10, cnt].Value = "On";
			}
			// TON AGC
			strBuff = null;
			cnt1 = 0;
			strBuff = Strings.Split(Module1.RadioSetting[92], ",");
			if (Information.UBound(strBuff) == 45)
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[11, cnt].Value = Module1.MakeBoolean(ref strBuff[cnt]);
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[11, cnt].Value = CheckState.Checked;
			}
			// TON MODULATION

			// TON ATT
			strBuff = null;
			cnt1 = 0;
			strBuff = Strings.Split(Module1.RadioSetting[82], ",");
			if (Information.UBound(strBuff) == 9)
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[10, cnt].Value = Module1.MakeBoolean(ref strBuff[cnt]);
			}
			else
			{
				for (cnt = 0; cnt <= 9; cnt++)
					grdToneOut[10, cnt].Value = CheckState.Unchecked;
			}
		}
		public void LoadCustGrid()
		{
			int intRow;
			int AGCAnalog, AGCDIgital, P25Wait;
			string strBuff = null;
			AGCAnalog = 0;
			AGCDIgital = 0;
			P25Wait = 0;
			{
				var withBlock = grdCust;
				withBlock.Rows.Clear();
				withBlock.RowCount = 10;

				for (intRow = 0; intRow <= 9; intRow++)
				{
					strBuff = Module1.CustSearch[intRow + 1, 16];
					if (Strings.Len(strBuff) == 6)
					{
						string argstrValue = Mod996.OldMid(strBuff, 1, 1);
						AGCAnalog = Module1.MakeBinary(ref argstrValue);
						string argstrValue1 = Mod996.OldMid(strBuff, 2, 1);
						AGCDIgital = Module1.MakeBinary(ref argstrValue1);
						P25Wait = (int)Math.Round(Conversion.Val(Mod996.OldMid(strBuff, 4, 4)));
					}
					else
					{
						AGCAnalog = 1;
						AGCDIgital = 1;
						P25Wait = 0;
						Module1.CustSearch[intRow + 1, 16] = "110000";
					}
					// name
					grdCust[0, intRow].Value = Module1.CustSearch[intRow + 1, 0];
					// lo limit
					var tmp = Module1.CustSearch;
					double argdblFreq = Conversions.ToDouble(tmp[intRow + 1, 1]);
					grdCust[1, intRow].Value = Module1.FormatFreq(ref argdblFreq);
					tmp[intRow + 1, 1] = argdblFreq.ToString();
					// hi limit
					var tmp1 = Module1.CustSearch;
					double argdblFreq1 = Conversions.ToDouble(tmp1[intRow + 1, 2]);
					grdCust[2, intRow].Value = Module1.FormatFreq(ref argdblFreq1);
					tmp1[intRow + 1, 2] = argdblFreq1.ToString();
					// delay time
					grdCust[3, intRow].Value = Conversion.Val(Module1.CustSearch[intRow + 1, 6]).ToString();
					// lockout
					grdCust[4, intRow].Value = Module1.MakeBoolean(ref Module1.CustSearch[intRow + 1, 15]);
					// enabled
					var tmp2 = Module1.CustSearch;
					string argstrValue2 = tmp2[intRow + 1, 8];
					grdCust[5, intRow].Value = Module1.MakeBoolean(ref argstrValue2);
					// hold time
					grdCust[6, intRow].Value = Conversion.Val(Module1.CustSearch[intRow + 1, 9]).ToString();
					// step size
					grdCust[7, intRow].Value = Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.CustSearch[intRow + 1, 3])), 0];
					// att
					grdCust[8, intRow].Value = Module1.MakeBoolean(ref Module1.CustSearch[intRow + 1, 5]);
					// data(skip)
					grdCust[9, intRow].Value = Module1.MakeBoolean(ref Module1.CustSearch[intRow + 1, 7]);
					// Control(chan)
					grdCust[10, intRow].Value = Module1.MakeBoolean(ref Module1.CustSearch[intRow + 1, 10]);
					// quick(key)
					grdCust[11, intRow].Value = Module1.MakeItKosherQK(ref Module1.CustSearch[intRow + 1, 12]);
					// startup(key)
					grdCust[12, intRow].Value = Module1.MakeItKosherQK(ref Module1.CustSearch[intRow + 1, 13]);
					// modul()
					try
					{
						grdCust[13, intRow].Value = Module1.CustSearch[intRow + 1, 4];
					}
					catch (Exception ex)
					{
						grdCust[13, intRow].Value = "AUTO";
						Module1.CustSearch[intRow + 1, 4] = "AUTO";
					}

					// num(Tag)
					grdCust[14, intRow].Value = Mod996.MakeItKosherNumTag(Module1.CustSearch[intRow + 1, 11]);
					// analog(agc)
					string argstrValue3 = AGCAnalog.ToString();
					grdCust[15, intRow].Value = Module1.MakeBoolean(ref argstrValue3);
					AGCAnalog = Conversions.ToInteger(argstrValue3);
					// digital(agc)
					string argstrValue4 = AGCDIgital.ToString();
					grdCust[16, intRow].Value = Module1.MakeBoolean(ref argstrValue4);
					AGCDIgital = Conversions.ToInteger(argstrValue4);
					// p25 ait time 
					grdCust[17, intRow].Value = P25Wait.ToString();
					// rec(out)
					grdCust[18, intRow].Value = Module1.MakeBoolean(ref Module1.CustSearch[intRow + 1, 14]);
				}
			}

		}
		public void SaveCustGrid()
		{
			int intRow;
			int AGCAnalog, AGCDIgital, P25Wait;
			string strBuff = null;
			AGCAnalog = 0;
			AGCDIgital = 0;
			P25Wait = 0;

			{
				var withBlock = grdCust;
				for (intRow = 0; intRow <= 9; intRow++)
				{
					// name
					string argstrItem = Conversions.ToString(grdCust[0, intRow].Value);
					int argChopMode = 0;
					Module1.CustSearch[intRow + 1, 0] = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode);
					grdCust[0, intRow].Value = argstrItem;
					// lo limit
					string arginputfreq = Conversions.ToString(grdCust[1, intRow].Value);
					Module1.CustSearch[intRow + 1, 1] = Module1.MakeItKosherFreqSilent(ref arginputfreq);
					grdCust[1, intRow].Value = arginputfreq;
					// hi limit
					string arginputfreq1 = Conversions.ToString(grdCust[2, intRow].Value);
					Module1.CustSearch[intRow + 1, 2] = Module1.MakeItKosherFreqSilent(ref arginputfreq1);
					grdCust[2, intRow].Value = arginputfreq1;
					// delay time
					Module1.CustSearch[intRow + 1, 6] = Conversions.ToString(grdCust[3, intRow].Value);
					// lockout
					string argstrValue = Conversions.ToString(grdCust[4, intRow].Value);
					Module1.CustSearch[intRow + 1, 15] = Module1.MakeBinary(ref argstrValue).ToString();
					// enabled
					string argstrValue1 = Conversions.ToString(grdCust[5, intRow].Value);
					Module1.CustSearch[intRow + 1, 8] = Module1.MakeBinary(ref argstrValue1).ToString();
					grdCust[5, intRow].Value = argstrValue1;
					// hold time
					Module1.CustSearch[intRow + 1, 9] = Conversions.ToString(grdCust[6, intRow].Value);
					// step size
					string argintStep = Conversions.ToString(grdCust[7, intRow].Value);
					Module1.CustSearch[intRow + 1, 3] = Module1.MakeItKosherSearchStep(ref argintStep);
					grdCust[7, intRow].Value = argintStep;
					// att
					string argstrValue2 = Conversions.ToString(grdCust[8, intRow].Value);
					Module1.CustSearch[intRow + 1, 5] = Module1.MakeBinary(ref argstrValue2).ToString();
					// data(skip)
					string argstrValue3 = Conversions.ToString(grdCust[9, intRow].Value);
					Module1.CustSearch[intRow + 1, 7] = Module1.MakeBinary(ref argstrValue3).ToString();
					// Control(chan)
					string argstrValue4 = Conversions.ToString(grdCust[10, intRow].Value);
					Module1.CustSearch[intRow + 1, 10] = Module1.MakeBinary(ref argstrValue4).ToString();
					// quick(key)
					Module1.CustSearch[intRow + 1, 12] = Conversions.ToString(grdCust[11, intRow].Value);
					// startup(key)
					Module1.CustSearch[intRow + 1, 13] = Conversions.ToString(grdCust[12, intRow].Value);
					// modul()
					Module1.CustSearch[intRow + 1, 4] = Conversions.ToString(grdCust[13, intRow].Value);
					// num(Tag)
					Module1.CustSearch[intRow + 1, 11] = Mod996.MakeItKosherNumTag(Conversions.ToString(grdCust[14, intRow].Value));
					// analog(agc)
					string argstrValue5 = Conversions.ToString(grdCust[15, intRow].Value);
					AGCAnalog = Module1.MakeBinary(ref argstrValue5);
					// digital(agc)
					string argstrValue6 = Conversions.ToString(grdCust[16, intRow].Value);
					AGCDIgital = Module1.MakeBinary(ref argstrValue6);
					// p25 ait time 
					P25Wait = Conversions.ToInteger(grdCust[17, intRow].Value);
					strBuff = AGCAnalog.ToString() + AGCDIgital.ToString() + Strings.Format(P25Wait, "0000");
					Module1.CustSearch[intRow + 1, 16] = strBuff;
					// '               rec(out)
					string argstrValue7 = Conversions.ToString(grdCust[18, intRow].Value);
					Module1.CustSearch[intRow + 1, 14] = Conversions.ToString(Module1.MakeBoolean(ref argstrValue7));
				}
			}

		}
		public void LoadServSearchFrame()
		{
			// loads the frame for service search
			int intSS;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 37874


							Input:
							On Error Resume Next

							 */
			intSS = cmbSSsystem.SelectedIndex + 1;
			if (intSS > 0)
			{
				cmbSSDelayTime.Text = Conversion.Val(Module1.strSS[intSS, 2]).ToString();
				cmbSSQuickKey.Text = Module1.strSS[intSS, 5];
				cmbSSHoldTime.Text = Conversion.Val(Module1.strSS[intSS, 4]).ToString();
				cmbSSStartupKey.Text = Module1.strSS[intSS, 6];
				chkSrchLO.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.strSS[intSS, 8]));
				chkSSAtt.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.strSS[intSS, 3]));
				chkSSTapeOut.CheckState = (CheckState)Math.Round(Conversion.Val(Module1.strSS[intSS, 7]));
				if (Module1.strSSXT[intSS, 1] == "1")
				{
					chkSSPAnalogAGC.Checked = true;
				}
				else
				{
					chkSSPAnalogAGC.Checked = false;
				}
				if (Module1.strSSXT[intSS, 2] == "1")
				{
					chkSSPDigitalAGC.Checked = true;
				}
				else
				{
					chkSSPDigitalAGC.Checked = false;
				}
				txtSSPNumTag.Text = Mod996.MakeItKosherNumTag(Module1.strSSXT[intSS, 4]);
				cmbSSPP25Wait.Text = Conversion.Val(Module1.strSSXT[intSS, 3]).ToString();
			}
		}

		private void chkSrchLO_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			string argstrValue = ((int)chkSrchLO.CheckState).ToString();
			Module1.strSS[cmbSSsystem.SelectedIndex + 1, 8] = Module1.MakeBinary(ref argstrValue).ToString();
		}
		private void chkSSAtt_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			string argstrValue = ((int)chkSSAtt.CheckState).ToString();
			Module1.strSS[cmbSSsystem.SelectedIndex + 1, 3] = Module1.MakeBinary(ref argstrValue).ToString();
		}

		private void chkSSTapeOut_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			string argstrValue = ((int)chkSSTapeOut.CheckState).ToString();
			Module1.strSS[cmbSSsystem.SelectedIndex + 1, 7] = Module1.MakeBinary(ref argstrValue).ToString();
		}


		// UPGRADE_WARNING: ComboBox event cmbSSDelayTime.Change was upgraded to cmbSSDelayTime.TextChanged which has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="DFCDE711-9694-47D7-9C50-45A99CD8E91E"'
		private void cmbSSDelayTime_TextChanged(object eventSender, EventArgs eventArgs)
		{
			// save setting
			Module1.strSS[cmbSSsystem.SelectedIndex + 1, 2] = Conversion.Val(cmbSSDelayTime.Text).ToString();
		}

		private void cmbSSDelayTime_Leave(object eventSender, EventArgs eventArgs)
		{
			// save setting
			Module1.strSS[cmbSSsystem.SelectedIndex + 1, 2] = Conversion.Val(cmbSSDelayTime.Text).ToString();

		}


		// UPGRADE_WARNING: ComboBox event cmbSSHoldTime.Change was upgraded to cmbSSHoldTime.TextChanged which has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="DFCDE711-9694-47D7-9C50-45A99CD8E91E"'
		private void cmbSSHoldTime_TextChanged(object eventSender, EventArgs eventArgs)
		{
			// save setting
			Module1.strSS[cmbSSsystem.SelectedIndex + 1, 4] = Conversion.Val(cmbSSHoldTime.Text).ToString();
		}

		private void cmbSSHoldTime_Leave(object eventSender, EventArgs eventArgs)
		{
			// save setting
			cmbSSHoldTime_TextChanged(cmbSSHoldTime, new EventArgs());
		}


		// UPGRADE_WARNING: ComboBox event cmbSSQuickKey.Change was upgraded to cmbSSQuickKey.TextChanged which has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="DFCDE711-9694-47D7-9C50-45A99CD8E91E"'
		private void cmbSSQuickKey_TextChanged(object eventSender, EventArgs eventArgs)
		{
			// save setting
			Module1.strSS[cmbSSsystem.SelectedIndex + 1, 5] = cmbSSQuickKey.Text;
		}

		private void cmbSSQuickKey_Leave(object eventSender, EventArgs eventArgs)
		{
			cmbSSQuickKey_TextChanged(cmbSSQuickKey, new EventArgs());
		}

		private void cmbSSStartupKey_TextChanged(object eventSender, EventArgs eventArgs)
		{
			// save setting
			Module1.strSS[cmbSSsystem.SelectedIndex + 1, 6] = cmbSSStartupKey.Text;
		}

		private void cmbSSStartupKey_Leave(object eventSender, EventArgs eventArgs)
		{
			cmbSSStartupKey_TextChanged(cmbSSStartupKey, new EventArgs());
		}


		private void cmbSSsystem_TextChanged(object eventSender, EventArgs eventArgs)
		{
			LoadServSearchFrame();
		}


		private void cmbSSsystem_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			LoadServSearchFrame();
		}

		private void cmbSSsystem_Leave(object eventSender, EventArgs eventArgs)
		{
			LoadServSearchFrame();
		}

		// UPGRADE_ISSUE: ComboBox event cmbSSsystem.Scroll was not upgraded. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="ABD9AF39-7E24-4AFF-AD8D-3675C1AA3054"'
		private void cmbSSsystem_Scroll()
		{
			LoadServSearchFrame();
		}

		private void cmbSSsystem_Validating(object eventSender, System.ComponentModel.CancelEventArgs eventArgs)
		{
			bool Cancel = eventArgs.Cancel;
			LoadServSearchFrame();
			eventArgs.Cancel = Cancel;
		}

		private void cmdAddLockoutFreq_Click(object eventSender, EventArgs eventArgs)
		{


		}

		private void cmdApply_Click(object eventSender, EventArgs eventArgs)
		{
			SaveData();
			Visible = false;
			My.MyProject.Forms.lblSiteNote.Visible = true;
			My.MyProject.Forms.lblSiteNote.Activate();

		}

		private void cmdBlank_Click(object eventSender, EventArgs eventArgs)
		{
			txtStartupMsg1.Text = "";
			txtStartUpMsg2.Text = "";
			txtStartUpMsg3.Text = "";
			txtStartUpMsg4.Text = "";

		}

		private void cmdCanuckKodes_Click(object eventSender, EventArgs eventArgs)
		{
			string ShellCode;
			string arglpOperation = "open";
			string arglpFile = "http://ec.gc.ca/meteo-weather/default.asp?lang=En&n=1CD5BDF2-1";
			string arglpParameters = "";
			string arglpDirectory = "";
			string arglpOperation1 = "open";
			string arglpFile1 = "http://ec.gc.ca/meteo-weather/default.asp?lang=En&n=1CD5BDF2-1";
			string arglpParameters1 = "";
			string arglpDirectory1 = "";
			ShellCode = Module1.ShellExecute(Handle.ToInt32(), ref arglpOperation1, ref arglpFile1, ref arglpParameters1, ref arglpDirectory1, (short)1).ToString();
		}

		private void cmdClearLOFreq_Click(object eventSender, EventArgs eventArgs)
		{
			int Response;
			Response = (int)Interaction.MsgBox("Are you sure you want to delete all global LO frequencies?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Critical), "Delete all?");
			switch (Response)
			{
				case 7:
					break;
				// no
				case 6:
					// yes delete all
					grdFreqLO.Rows.Clear();

					grdFreqLO.RowCount = 1;
					break;

			}
		}



		private void cmdCSDefault_Click(object eventSender, EventArgs eventArgs)
		{
			int x, Response;


			Response = (int)Interaction.MsgBox("Are you sure you want to reset custom search bands to default?", (MsgBoxStyle)((int)MsgBoxStyle.Exclamation + (int)MsgBoxStyle.YesNo), "Reset to default?");
			switch (Response)
			{
				case 6: // yes?
						// custom search
					for (x = 1; x <= 10; x++)
					{
						Module1.CustSearch[x, 3] = 0.ToString(); // search step=auto
						Module1.CustSearch[x, 4] = "AUTO"; // auto modulation
						Module1.CustSearch[x, 5] = 0.ToString(); // attenuation off
						Module1.CustSearch[x, 6] = 2.ToString(); // search delay
						Module1.CustSearch[x, 7] = 1.ToString(); // data skip on\
						Module1.CustSearch[x, 8] = 1.ToString(); // turn on by default
						Module1.CustSearch[x, 0] = "Custom " + x; // default name
						Module1.CustSearch[x, 9] = 0.ToString(); // hold time
						Module1.CustSearch[x, 10] = 0.ToString(); // c-ch only
						Module1.CustSearch[x, 11] = "NONE";
						Module1.CustSearch[x, 12] = "."; // QK
						Module1.CustSearch[x, 13] = "."; // startup key
						Module1.CustSearch[x, 14] = 0.ToString(); // tape out
						Module1.CustSearch[x, 15] = 1.ToString(); // lockout
					}
					Module1.CustSearch[1, 1] = 25.0d.ToString();
					Module1.CustSearch[1, 2] = 27.995d.ToString();
					Module1.CustSearch[2, 1] = 28.0d.ToString();
					Module1.CustSearch[2, 2] = 29.68d.ToString();
					Module1.CustSearch[3, 1] = 29.7d.ToString();
					Module1.CustSearch[3, 2] = 49.99d.ToString();
					Module1.CustSearch[4, 1] = 50.0d.ToString();
					Module1.CustSearch[4, 2] = 54.0d.ToString();
					Module1.CustSearch[5, 1] = 137.0d.ToString();
					Module1.CustSearch[5, 2] = 143.9875d.ToString();
					Module1.CustSearch[6, 1] = 144.0d.ToString();
					Module1.CustSearch[6, 2] = 147.995d.ToString();
					Module1.CustSearch[7, 1] = 406.0d.ToString();
					Module1.CustSearch[7, 2] = 419.9875d.ToString();
					Module1.CustSearch[8, 1] = 420.0d.ToString();
					Module1.CustSearch[8, 2] = 449.9875d.ToString();
					Module1.CustSearch[9, 1] = 450.0d.ToString();
					Module1.CustSearch[9, 2] = 469.9875d.ToString();
					Module1.CustSearch[10, 1] = 806.0d.ToString();
					Module1.CustSearch[10, 2] = 956.0d.ToString();
					LoadCustGrid();
					break;
				default:
					break;
					// user has made the safe choice
					// breath easy and do nothing
			}


		}


		private void cmdUSCodes_Click(object eventSender, EventArgs eventArgs)
		{
			string ShellCode;
			string arglpOperation = "open";
			string arglpFile = "http://www.nws.noaa.gov/nwr/coverage/county_coverage.html";
			string arglpParameters = "";
			string arglpDirectory = "";
			string arglpOperation1 = "open";
			string arglpFile1 = "http://www.nws.noaa.gov/nwr/coverage/county_coverage.html";
			string arglpParameters1 = "";
			string arglpDirectory1 = "";
			ShellCode = Module1.ShellExecute(Handle.ToInt32(), ref arglpOperation1, ref arglpFile1, ref arglpParameters1, ref arglpDirectory1, (short)1).ToString();
		}

		private void Command1_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			My.MyProject.Forms.lblSiteNote.Visible = true;
			My.MyProject.Forms.lblSiteNote.Activate();
		}

		// UPGRADE_WARNING: Form event frmRadioPref246.Activate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void frmRadioPref246_Activated(object eventSender, EventArgs eventArgs)
		{

		}

		// UPGRADE_NOTE: Form_Initialize was upgraded to Form_Initialize_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		private void Form_Initialize_Renamed()
		{
			bool EndofList;
			float x;
			int cnt;

			// initialize listboxes
			if (grdCustSS.Items.Count == 0)
			{
				var loopTo = (float)Information.UBound(Module1.StepSize);
				for (x = 0f; x <= loopTo; x++)
				{
					grdCustSS.Items.Add(Module1.StepSize[(int)Math.Round(x), 0]);
					cmbSSStep.Items.Add(Module1.StepSize[(int)Math.Round(x), 0]);
				}

				{
					var withBlock = cmbCCPauseTime;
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
					withBlock.Items.Add("45");
					withBlock.Items.Add("60");
					// .Items.Add(("INF")) 'does not appear valid

				}
				cmbGPSTimeZone.Items.Clear();
				for (x = 0f; x <= 1000f; x += 100f)
					grdCustP25Wait.Items.Add(x.ToString());
				for (x = -14; x <= 14f; x += 0.5f)

					cmbGPSTimeZone.Items.Add(x.ToString());
				// quick key for 0-99 plus none
				cmbCCQuickKey.Items.Add(".");
				grdCustQK.Items.Add(".");
				cmbSSQuickKey.Items.Add(".");
				for (x = 0f; x <= 99f; x++)
				{
					cmbCCQuickKey.Items.Add(x.ToString());
					grdCustQK.Items.Add(x.ToString());
					cmbSSQuickKey.Items.Add(x.ToString());
				}
				grdCustStartupKey.Items.Add(".");
				cmbSSStartupKey.Items.Add(".");
				// cc alert beep & startup configuration key
				cmbTonAltTone.Items.Clear();

				for (x = 0f; x <= 9f; x++)
				{
					cmbCloseCallAlertType.Items.Add(x.ToString());
					grdCustStartupKey.Items.Add(x.ToString());
					cmbSSStartupKey.Items.Add(x.ToString());
					cmbTonAltTone.Items.Add(x.ToString());
				}
				// tone out alert level
				cmbTonAltToneLevel.Items.Clear();
				for (x = 0f; x <= 15f; x++)
					cmbTonAltToneLevel.Items.Add(x.ToString());

				// standard delay time 0-5

				cmbTonDelay.Items.Clear();

				{
					var withBlock1 = grdCustDelay.Items;
					withBlock1.Add("-10");
					withBlock1.Add("-5");
					withBlock1.Add("-2");
				}
				{
					var withBlock2 = cmbSSDelayTime.Items;
					withBlock2.Add("-10");
					withBlock2.Add("-5");
					withBlock2.Add("-2");
				}
				{
					var withBlock3 = cmbSSDelay.Items;
					withBlock3.Add("-10");
					withBlock3.Add("-5");
					withBlock3.Add("-2");
				}
				for (x = 0f; x <= 5f; x++)
				{
					grdCustDelay.Items.Add(x.ToString());
					cmbSSDelayTime.Items.Add(x.ToString());
					cmbSSDelay.Items.Add(x.ToString());
					cmbWXDelay.Items.Add(x.ToString());

					cmbTonDelay.Items.Add(x.ToString());

				}
				{
					var withBlock4 = grdCustDelay.Items;
					withBlock4.Add("10");
					withBlock4.Add("30");
				}
				{
					var withBlock5 = cmbSSDelayTime.Items;
					withBlock5.Add("10");
					withBlock5.Add("30");
				}
				{
					var withBlock6 = cmbSSDelay.Items;
					withBlock6.Add("10");
					withBlock6.Add("30");
				}
				// tone out delay


				{
					var withBlock7 = cmbTonDelay;
					withBlock7.Items.Add("10");
					withBlock7.Items.Add("30");
					withBlock7.Items.Add("INF");
				}


				// tone out colours
				{
					var withBlock8 = cmbTonAlertColor;
					withBlock8.Items.Add("Off");
					withBlock8.Items.Add("Blue");
					withBlock8.Items.Add("Red");
					withBlock8.Items.Add("Magenta");
					withBlock8.Items.Add("Green");
					withBlock8.Items.Add("Cyan");
					withBlock8.Items.Add("Yellow");
					withBlock8.Items.Add("White");
				}
				// close call combo boxes
				{
					var withBlock9 = cmbCCAltCol.Items;
					withBlock9.Add("Off");
					withBlock9.Add("Blue");
					withBlock9.Add("Red");
					withBlock9.Add("Magenta");
					withBlock9.Add("Green");
					withBlock9.Add("Cyan");
					withBlock9.Add("Yellow");
					withBlock9.Add("White");
				}
				{
					var withBlock10 = cmbCCAltPat.Items;

					withBlock10.Add("On");
					withBlock10.Add("Slow");
					withBlock10.Add("Fast");
				}

				// Tone out flash pattern
				{
					var withBlock11 = cmbAlertFlash;
					withBlock11.Items.Add("On");
					withBlock11.Items.Add("Slow");
					withBlock11.Items.Add("Fast");
				}
				{
					var withBlock12 = cmbTonMod;
					withBlock12.Items.Clear();
					withBlock12.Items.Add("AUTO");
					withBlock12.Items.Add("FM");
					withBlock12.Items.Add("NFM");
				}
				// hold time 0-255 & max auto store
				for (x = 0f; x <= 255f; x++)
				{
					grdCustHoldTime.Items.Add(x.ToString());
					cmbSSHoldTime.Items.Add(x.ToString());
					cmbSSHold.Items.Add(x.ToString());
					cmbMaxAutoStore.Items.Add(x.ToString());
				}
				// priority
				for (x = 1f; x <= 100f; x++)
					MaxPriChan.Items.Add(x);
				for (x = 1f; x <= 10f; x++)
					PriIntTime.Items.Add(x);
				// custom service search
				var cmbSearchKey = new ComboBox[6];
				cmbSearchKey[0] = _cmbSearchKey_0;
				cmbSearchKey[1] = _cmbSearchKey_1;
				cmbSearchKey[2] = _cmbSearchKey_2;
				cmbSearchKey[3] = _cmbSearchKey_3;
				cmbSearchKey[4] = _cmbSearchKey_4;
				cmbSearchKey[5] = _cmbSearchKey_5;
				for (x = 0f; x <= 25f; x++)
				{
					for (cnt = 0; cnt <= 5; cnt++)
						cmbSearchKey[cnt].Items.Add(Module1.strServiceSearch[(int)Math.Round(x)]);
				}
				// service search settings
				for (x = 1f; x <= 13f; x++)
					cmbSSsystem.Items.Add(Module1.strSS[(int)Math.Round(x), 1]);
				EndofList = false;
				x = 0f;
				while (EndofList != true)
				{
					grdCustModulation.Items.Add(Module1.ModMode[(int)Math.Round(x)]);
					cmbSSModMode.Items.Add(Module1.ModMode[(int)Math.Round(x)]);
					x = x + 1f;
					if (Strings.Len(Module1.ModMode[(int)Math.Round(x)]) == 0)
						EndofList = true;
				}

			}
			// gps time zone
			for (x = -14; x <= 14f; x++)
				cmbGPSTimeZone.Items.Add(Conversion.Val(x.ToString()).ToString());
			// agc advanced settings
			var CMBAGC = new ComboBox[6];
			CMBAGC[0] = _cmbAGC_0;
			CMBAGC[1] = _cmbAGC_1;
			CMBAGC[2] = _cmbAGC_2;
			CMBAGC[3] = _cmbAGC_3;
			CMBAGC[4] = _cmbAGC_4;
			CMBAGC[5] = _cmbAGC_5;
			for (x = -4; x <= 6f; x++)
				CMBAGC[0].Items.Add(x.ToString());
			for (x = -5; x <= 5f; x++)
			{
				CMBAGC[1].Items.Add(x.ToString());
				CMBAGC[4].Items.Add(x.ToString());
			}
			for (x = 0f; x <= 15f; x++)
				CMBAGC[2].Items.Add(x.ToString());
			for (x = -8; x <= 8f; x++)
				CMBAGC[3].Items.Add(x.ToString());
			for (x = 0f; x <= 6f; x++)
				CMBAGC[5].Items.Add(x.ToString());
			// p25 wait time
			for (x = 0f; x <= 1000f; x += 100f)
			{
				cmbP25Wait.Items.Add(x.ToString());
				cmbSSPP25Wait.Items.Add(x.ToString());
			}
			{
				var withBlock13 = cmbBatChg;
				withBlock13.Items.Clear();
				for (x = 1f; x <= 16f; x++)
					withBlock13.Items.Add(x);
			}

			// Default state
			{
				var withBlock14 = cmbState;
				withBlock14.Items.Clear();
				for (x = 1f; x <= 67f; x++)
					withBlock14.Items.Add(Module1.varState[(int)Math.Round(x), 1]);
				withBlock14.SelectedIndex = 0;
			}
		}


		public void SaveData()
		{
			var optbacklight1 = new RadioButton[11];
			optbacklight1[0] = _optBackLight1_0;
			optbacklight1[1] = _optBackLight1_1;
			optbacklight1[2] = _optBackLight1_2;
			optbacklight1[3] = _optBackLight1_3;
			optbacklight1[4] = _optBackLight1_4;
			optbacklight1[5] = _optBackLight1_5;
			optbacklight1[6] = _optBackLight1_6;
			optbacklight1[7] = _optBackLight1_7;
			optbacklight1[8] = _optBackLight1_8;
			optbacklight1[9] = _optBackLight1_9;
			optbacklight1[10] = _optBackLight1_10;

			var cmbAGc = new ComboBox[6];
			cmbAGc[0] = _cmbAGC_0;
			cmbAGc[1] = _cmbAGC_1;
			cmbAGc[2] = _cmbAGC_2;
			cmbAGc[3] = _cmbAGC_3;
			cmbAGc[4] = _cmbAGC_4;
			cmbAGc[5] = _cmbAGC_5;
			var optprimode = new RadioButton[3];
			optprimode[0] = _optPriMode_0;
			optprimode[1] = _optPriMode_1;
			optprimode[2] = _optPriMode_2;
			var optGPSDispMode = new RadioButton[5];
			optGPSDispMode[0] = _optGPSDispMode_0;
			optGPSDispMode[1] = _optGPSDispMode_1;
			optGPSDispMode[2] = _optGPSDispMode_2;
			optGPSDispMode[3] = _optGPSDispMode_3;
			optGPSDispMode[4] = _optGPSDispMode_4;

			var optCCMode = new RadioButton[3];

			optCCMode[0] = _optCCMode_0;
			optCCMode[1] = _optCCMode_1;
			optCCMode[2] = _optCCMode_2;

			var chkCCBand = new CheckBox[7];
			chkCCBand[0] = _chkCCBand_0;
			chkCCBand[1] = _chkCCBand_1;
			chkCCBand[2] = _chkCCBand_2;
			chkCCBand[3] = _chkCCBand_3;
			chkCCBand[4] = _chkCCBand_4;
			chkCCBand[5] = _chkCCBand_5;
			chkCCBand[6] = _chkCCBand_6;
			var optalertmode = new RadioButton[4];
			optalertmode[0] = _optAlertMode_0;
			optalertmode[1] = _optAlertMode_1;
			optalertmode[2] = _optAlertMode_2;
			optalertmode[3] = _optAlertMode_3;

			var cmbSearchKey = new ComboBox[6];
			cmbSearchKey[0] = _cmbSearchKey_0;
			cmbSearchKey[1] = _cmbSearchKey_1;
			cmbSearchKey[2] = _cmbSearchKey_2;
			cmbSearchKey[3] = _cmbSearchKey_3;
			cmbSearchKey[4] = _cmbSearchKey_4;
			cmbSearchKey[5] = _cmbSearchKey_5;

			var chkbsc = new CheckBox[16];
			chkbsc[0] = _chkBSC_0;
			chkbsc[1] = _chkBSC_1;
			chkbsc[2] = _chkBSC_2;
			chkbsc[3] = _chkBSC_3;
			chkbsc[4] = _chkBSC_4;
			chkbsc[5] = _chkBSC_5;
			chkbsc[6] = _chkBSC_6;
			chkbsc[7] = _chkBSC_7;
			chkbsc[8] = _chkBSC_8;
			chkbsc[9] = _chkBSC_9;
			chkbsc[10] = _chkBSC_10;
			chkbsc[11] = _chkBSC_11;
			chkbsc[12] = _chkBSC_12;
			chkbsc[13] = _chkBSC_13;
			chkbsc[14] = _chkBSC_14;
			chkbsc[15] = _chkBSC_15;
			var txtBBS = new TextBox[20];
			txtBBS[0] = _txtBBS_0;
			txtBBS[1] = _txtBBS_1;
			txtBBS[2] = _txtBBS_2;
			txtBBS[3] = _txtBBS_3;
			txtBBS[4] = _txtBBS_4;
			txtBBS[5] = _txtBBS_5;
			txtBBS[6] = _txtBBS_6;
			txtBBS[7] = _txtBBS_7;
			txtBBS[8] = _txtBBS_8;
			txtBBS[9] = _txtBBS_9;
			txtBBS[10] = _txtBBS_10;
			txtBBS[11] = _txtBBS_11;
			txtBBS[12] = _txtBBS_12;
			txtBBS[13] = _txtBBS_13;
			txtBBS[14] = _txtBBS_14;
			txtBBS[15] = _txtBBS_15;
			txtBBS[16] = _txtBBS_16;
			txtBBS[17] = _txtBBS_17;
			txtBBS[18] = _txtBBS_18;
			txtBBS[19] = _txtBBS_19;
			var txtwx = new TextBox[46];
			txtwx[0] = _txtWX_0;
			txtwx[1] = _txtWX_1;
			txtwx[2] = _txtWX_2;
			txtwx[3] = _txtWX_3;
			txtwx[4] = _txtWX_4;
			txtwx[5] = _txtWX_5;
			txtwx[6] = _txtWX_6;
			txtwx[7] = _txtWX_7;
			txtwx[8] = _txtWX_8;
			txtwx[9] = _txtWX_9;
			txtwx[10] = _txtWX_10;
			txtwx[11] = _txtWX_11;
			txtwx[12] = _txtWX_12;
			txtwx[13] = _txtWX_13;
			txtwx[14] = _txtWX_14;
			txtwx[15] = _txtWX_15;
			txtwx[16] = _txtWX_16;
			txtwx[17] = _txtWX_17;
			txtwx[18] = _txtWX_18;
			txtwx[19] = _txtWX_19;
			txtwx[20] = _txtWX_20;
			txtwx[21] = _txtWX_21;
			txtwx[22] = _txtWX_22;
			txtwx[23] = _txtWX_23;
			txtwx[24] = _txtWX_24;
			txtwx[25] = _txtWX_25;
			txtwx[26] = _txtWX_26;
			txtwx[27] = _txtWX_27;
			txtwx[28] = _txtWX_28;
			txtwx[29] = _txtWX_29;

			txtwx[30] = _txtWX_30;
			txtwx[31] = _txtWX_31;
			txtwx[32] = _txtWX_32;
			txtwx[33] = _txtWX_33;
			txtwx[34] = _txtWX_34;
			txtwx[35] = _txtWX_35;
			txtwx[36] = _txtWX_36;
			txtwx[37] = _txtWX_37;
			txtwx[38] = _txtWX_38;
			txtwx[39] = _txtWX_39;
			txtwx[40] = _txtWX_40;
			txtwx[41] = _txtWX_41;
			txtwx[42] = _txtWX_42;
			txtwx[43] = _txtWX_43;
			txtwx[44] = _txtWX_44;
			var chkWX = new CheckBox[4];
			chkWX[0] = _chkWX_0;
			chkWX[1] = _chkWX_1;
			chkWX[2] = _chkWX_2;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticerror' at character 65401


							Input:
							On Error GoTo criticerror

							 */
			string @var;
			int cnt, cnt1;
			var strBuff = new string[46];
			var strBuff1 = new string[10];
			// do the exact opposite of loaddata
			@var = "0";
			for (cnt = 0; cnt <= 5; cnt++)
			{
				if (optbacklight1[cnt].Checked == true)
				{
					@var = cnt.ToString();
				}
			}
			// general setting
			switch (@var ?? "")
			{
				case "1":
					Module1.RadioSetting[1] = "LOW";
					break;
				case "2":
					Module1.RadioSetting[1] = "MIDL";
					break;
				case "3":
					Module1.RadioSetting[1] = "HIGH";
					break;
				case "4":
					Module1.RadioSetting[1] = "+POL";
					break;
				case "5":
					Module1.RadioSetting[1] = "-POL";
					break;
				default:
					Module1.RadioSetting[1] = "OFF";
					break;
			}
			// keylock/keysafe
			Module1.RadioSetting[104] = ((int)chkXTKeyLock.CheckState).ToString();
			Module1.RadioSetting[105] = ((int)chkXTKeySafe.CheckState).ToString();
			// battery save
			Module1.RadioSetting[86] = ((int)chkBatSave.CheckState).ToString();

			if (optbacklight1[6].Checked)
			{
				Module1.RadioSetting[85] = "IF";
			}
			else if (optbacklight1[7].Checked)
			{
				Module1.RadioSetting[85] = "10";
			}
			else if (optbacklight1[8].Checked)
			{
				Module1.RadioSetting[85] = "30";
			}
			else if (optbacklight1[9].Checked)
			{
				Module1.RadioSetting[85] = "KY";
			}

			else
			{
				Module1.RadioSetting[85] = "SQ";
			}
			// backlight colour
			if (optBacklightGreen.Checked)
			{
				Module1.RadioSetting[2] = "GREEN";
			}
			else if (optBacklightBlue.Checked)
			{
				Module1.RadioSetting[2] = "BLUE";
			}
			else if (optBacklightRed.Checked)
			{
				Module1.RadioSetting[2] = "RED";
			}
			else if (optBacklightMagenta.Checked)
			{
				Module1.RadioSetting[2] = "MAGENTA";
			}
			else if (optBacklightCyan.Checked)
			{
				Module1.RadioSetting[2] = "CYAN";
			}
			else if (optBacklightYellow.Checked)
			{
				Module1.RadioSetting[2] = "YELLOW";
			}
			else if (optBacklightWhite.Checked)
			{
				Module1.RadioSetting[2] = "WHITE";
			}
			// default state
			Module1.RadioSetting[109] = (cmbState.SelectedIndex + 1).ToString();
			// backlight brightness (XT)
			Module1.RadioSetting[95] = sldXTBright.Value.ToString();
			// xt control channel logging
			if (optXTChanLog0.Checked)
			{
				Module1.RadioSetting[96] = "0";
			}
			else if (optXTChanLog1.Checked)
			{
				Module1.RadioSetting[96] = "1";
			}
			else
			{
				Module1.RadioSetting[96] = "2";
			}
			// xt p25 lowpass
			string argstrValue = ((int)chkXTP25LP.CheckState).ToString();
			Module1.RadioSetting[106] = Module1.MakeBinary(ref argstrValue).ToString();
			chkXTP25LP.CheckState = (CheckState)Conversions.ToInteger(argstrValue);
			// xt global att
			string argstrValue1 = ((int)chkXTGlobalAtt.CheckState).ToString();
			Module1.RadioSetting[97] = Module1.MakeBinary(ref argstrValue1).ToString();
			chkXTGlobalAtt.CheckState = (CheckState)Conversions.ToInteger(argstrValue1);
			// xt bat chg time
			Module1.RadioSetting[107] = cmbBatChg.Text;
			// keysafe/lock
			string argstrValue2 = ((int)chkXTKeySafe.CheckState).ToString();
			Module1.RadioSetting[105] = Module1.MakeBinary(ref argstrValue2).ToString();
			chkXTKeySafe.CheckState = (CheckState)Conversions.ToInteger(argstrValue2);
			string argstrValue3 = ((int)chkXTKeyLock.CheckState).ToString();
			Module1.RadioSetting[104] = Module1.MakeBinary(ref argstrValue3).ToString();
			chkXTKeyLock.CheckState = (CheckState)Conversions.ToInteger(argstrValue3);
			// lcd settings

			if (optMode1.Checked)
			{
				Module1.RadioSetting[28] = 1.ToString();
			}
			else if (optMode2.Checked)
			{
				Module1.RadioSetting[28] = 2.ToString();
			}
			else
			{
				Module1.RadioSetting[28] = "3";
			}
			// xt unit id
			Module1.RadioSetting[108] = ((int)chkUnitID.CheckState).ToString();

			string argstrValue4 = ((int)chkActChanDisp.CheckState).ToString();
			Module1.RadioSetting[30] = Module1.MakeBinary(ref argstrValue4).ToString();

			string argstrValue5 = ((int)chkLCDFlip.CheckState).ToString();
			Module1.RadioSetting[31] = Module1.MakeBinary(ref argstrValue5).ToString();

			string argstrValue6 = sldLCDContrast.Value.ToString();
			Module1.RadioSetting[29] = Module1.MakeBinary(ref argstrValue6).ToString();
			// startup msg

			string argstrItem = txtStartupMsg1.Text;
			Module1.RadioSetting[5] = Module1.MakeItKosher(ref argstrItem);
			string argstrItem1 = txtStartUpMsg2.Text;
			Module1.RadioSetting[6] = Module1.MakeItKosher(ref argstrItem1);
			string argstrItem2 = txtStartUpMsg3.Text;
			Module1.RadioSetting[22] = Module1.MakeItKosher(ref argstrItem2);
			string argstrItem3 = txtStartUpMsg4.Text;
			Module1.RadioSetting[23] = Module1.MakeItKosher(ref argstrItem3);
			switch (sldKeyBeep.Value)
			{
				case 16:
					Module1.RadioSetting[4] = 99.ToString();
					break;
				default:
					Module1.RadioSetting[4] = Conversion.Val(sldKeyBeep.Value.ToString()).ToString();
					break;
			}
			string argstrValue7 = ((int)chkAnalogAGC.CheckState).ToString();
			Module1.RadioSetting[25] = Module1.MakeBinary(ref argstrValue7).ToString();
			string argstrValue8 = ((int)chkDigitalAGC.CheckState).ToString();
			Module1.RadioSetting[26] = Module1.MakeBinary(ref argstrValue8).ToString();
			Array.Clear(strBuff, 0, strBuff.Length);
			for (cnt = 0; cnt <= 5; cnt++)
			{
				strBuff[0] = strBuff[0] + cmbAGc[cnt].Text;
				if (cnt != 5)
				{
					strBuff[0] = strBuff[0] + ",";
				}
			}

			Module1.RadioSetting[87] = strBuff[0];
			// p25 wait time
			Module1.RadioSetting[88] = cmbP25Wait.Text;
			// priority mode
			if (optprimode[0].Checked == true)
				Module1.RadioSetting[3] = 0.ToString();
			if (optprimode[1].Checked == true)
				Module1.RadioSetting[3] = 1.ToString();
			if (optprimode[2].Checked == true)
				Module1.RadioSetting[3] = 2.ToString();
			Module1.RadioSetting[89] = MaxPriChan.Text;
			Module1.RadioSetting[93] = PriIntTime.Text;

			if (optCCMode[0].Checked == true)
				Module1.RadioSetting[7] = 0.ToString();
			if (optCCMode[1].Checked == true)
				Module1.RadioSetting[7] = 1.ToString();
			if (optCCMode[2].Checked == true)
				Module1.RadioSetting[7] = 2.ToString();


			// close call setting
			// xt alert pat and light
			Module1.RadioSetting[99] = Strings.UCase(cmbCCAltCol.Text);
			switch (cmbCCAltPat.Text ?? "")
			{
				case "On":
					Module1.RadioSetting[100] = "0";
					break;
				case "Slow":
					Module1.RadioSetting[100] = "1";
					break;
				case "Fast":
					Module1.RadioSetting[100] = "2";
					break;
			}

			// gps setting
			for (cnt = 0; cnt <= 5; cnt++) // display mode
			{
				if (optGPSDispMode[cnt].Checked == true)
				{
					Module1.RadioSetting[46] = cnt.ToString();
					cnt = 5;
				}
			}
			string argstrValue9 = ((int)chkGPSKM.CheckState).ToString();
			Module1.RadioSetting[47] = Module1.MakeBinary(ref argstrValue9).ToString(); // use metric measurement
			string argstrValue10 = ((int)chkGPSTimeFormat.CheckState).ToString();
			Module1.RadioSetting[48] = Module1.MakeBinary(ref argstrValue10).ToString(); // use 24 hour format
																						 // use DMS format
			if (chkGPSDMS.Checked)
			{
				Module1.RadioSetting[49] = "DMS";
			}
			else
			{
				Module1.RadioSetting[49] = "DEG";
			}
			Module1.RadioSetting[50] = cmbGPSTimeZone.Text; // time zone
															// alert mode
			if (optalertmode[0].Checked == true)
				Module1.RadioSetting[27] = "N";
			if (optalertmode[1].Checked == true)
				Module1.RadioSetting[27] = "B";
			if (optalertmode[2].Checked == true)
				Module1.RadioSetting[27] = "L";
			if (optalertmode[3].Checked == true)
				Module1.RadioSetting[27] = "A";


			// close call bands
			Module1.RadioSetting[14] = "";
			for (cnt = 0; cnt <= 6; cnt++)
			{

				int localMakeBinary() { string argstrValue = ((int)chkCCBand[cnt].CheckState).ToString(); var ret = Module1.MakeBinary(ref argstrValue); chkCCBand[cnt].CheckState = (CheckState)Conversions.ToInteger(argstrValue); return ret; }

				Module1.RadioSetting[14] = Module1.RadioSetting[14] + localMakeBinary();
			}

			// cc alert
			Module1.RadioSetting[13] = cmbCloseCallAlertType.Text;
			Module1.RadioSetting[15] = sldCCVol.Value.ToString();

			// cc general options
			Module1.RadioSetting[11] = cmbCCPauseTime.Text;
			Module1.RadioSetting[32] = cmbMaxAutoStore.Text;
			Module1.RadioSetting[9] = cmbCCQuickKey.Text;
			Module1.RadioSetting[8] = ((int)chkCloseCallOverride.CheckState).ToString();
			string argstrValue11 = ((int)chkCCHits.CheckState).ToString();
			Module1.RadioSetting[10] = Module1.MakeBinary(ref argstrValue11).ToString();
			if (optCCCodeSearch0.Checked)
			{
				Module1.RadioSetting[24] = "0";
			}
			else if (optCCCodeSearch1.Checked)
			{
				Module1.RadioSetting[24] = "1";
			}
			else
			{
				Module1.RadioSetting[24] = "2";
			}
			Module1.RadioSetting[101] = ((int)chkCCAGCA.CheckState).ToString();
			Module1.RadioSetting[102] = ((int)chkCCAGCD.CheckState).ToString();

			// save global IF exchange grid
			SaveGrdGlobalIFEX();
			// frequency lockouts
			// first clear existing list in memory

			SavegrdFreqLO();


			// search key
			for (cnt = 0; cnt <= 5; cnt++)

				Module1.RadioSetting[34 + cnt] = cmbSearchKey[cnt].Text;

			// searching tab
			string argintStep = cmbSSStep.Text;
			Module1.RadioSetting[17] = Module1.MakeItKosherSearchStep(ref argintStep);

			string argintStep1 = cmbSSStep.Text;
			Module1.RadioSetting[17] = Module1.MakeItKosherSearchStep(ref argintStep1);
			Module1.RadioSetting[18] = cmbSSModMode.Text; // look ma no input checking
			Module1.RadioSetting[21] = cmbSSDelay.Text;
			// RadioSetting(24) = cmbSSHold.Text 'this is stored in strSS
			Module1.RadioSetting[32] = cmbMaxAutoStore.Text;
			string argstrValue12 = ((int)chkSSAtt.CheckState).ToString();
			Module1.RadioSetting[33] = Module1.MakeBinary(ref argstrValue12).ToString();
			string argstrValue13 = ((int)chkSSDataSkip.CheckState).ToString();
			Module1.RadioSetting[40] = Module1.MakeBinary(ref argstrValue13).ToString();
			string argstrValue14 = ((int)chkSSRepeater.CheckState).ToString();
			Module1.RadioSetting[41] = Module1.MakeBinary(ref argstrValue14).ToString();
			string argstrValue15 = ((int)chkCCTapeOut.CheckState).ToString();
			Module1.RadioSetting[42] = Module1.MakeBinary(ref argstrValue15).ToString();
			// broadcast screen settings
			Module1.RadioSetting[43] = "";
			for (cnt = 0; cnt <= 15; cnt++)
			{
				int localMakeBinary1() { string argstrValue1 = ((int)chkbsc[cnt].CheckState).ToString(); var ret = Module1.MakeBinary(ref argstrValue1); chkbsc[cnt].CheckState = (CheckState)Conversions.ToInteger(argstrValue1); return ret; }

				Module1.RadioSetting[43] = Module1.RadioSetting[43] + localMakeBinary1();
			}
			for (cnt = 0; cnt <= 19; cnt++)
			{
				string arginputfreq = txtBBS[cnt].Text;
				Module1.RadioSetting[51 + cnt] = Module1.MakeItKosherFrequency(ref arginputfreq);
				txtBBS[cnt].Text = arginputfreq;
			}

			// lcd contrast
			Module1.RadioSetting[29] = sldLCDContrast.Value.ToString();
			// custom search settings
			SaveCustGrid();
			// weather alert
			// checkboxes

			for (cnt = 0; cnt <= 2; cnt++)
				strBuff[cnt] = ((int)chkWX[cnt].CheckState).ToString();
			Module1.RadioSetting[71] = Strings.Join(strBuff, "\t");
			Array.Clear(strBuff, 0, strBuff.Length);
			// text boxes
			for (cnt = 0; cnt <= 44; cnt++)
			{
				if (cnt == 0 | cnt == 9 | cnt == 18 | cnt == 27 | cnt == 36)
				{
					string argstrItem4 = txtwx[cnt].Text;
					strBuff[cnt] = Module1.MakeItKosher(ref argstrItem4);
					txtwx[cnt].Text = argstrItem4;
				}
				else if (Strings.Len(txtwx[cnt].Text) > 0 & Information.IsNumeric(txtwx[cnt].Text) == true)
				{
					strBuff[cnt] = Strings.Format(Conversion.Val(txtwx[cnt].Text), "000000");
				}
				else
				{
					strBuff[cnt] = "------";
				}
			}
			Module1.RadioSetting[72] = Strings.Join(strBuff, "\t");
			// delay
			Module1.RadioSetting[73] = cmbWXDelay.SelectedIndex.ToString();
			// ***************************fire tone out
			// name

			Array.Clear(strBuff, 0, strBuff.Length);

			for (cnt = 0; cnt <= 9; cnt++)
			{
				string argstrItem5 = Conversions.ToString(grdToneOut[0, cnt].Value);
				strBuff[cnt] = Module1.MakeItKosher(ref argstrItem5);
				grdToneOut[0, cnt].Value = argstrItem5;
			}
			Module1.RadioSetting[74] = Strings.Join(strBuff, "\t");
			// base freqs

			Array.Clear(strBuff, 0, strBuff.Length);
			for (cnt = 0; cnt <= 9; cnt++)
			{
				string arginputfreq1 = Conversions.ToString(grdToneOut[1, cnt].Value);
				strBuff[cnt] = Module1.MakeItKosherFreqSilent(ref arginputfreq1);
				grdToneOut[1, cnt].Value = arginputfreq1;
			}
			Module1.RadioSetting[75] = Strings.Join(strBuff, "\t");
			// tone frequencies

			Array.Clear(strBuff, 0, strBuff.Length);

			cnt1 = 0;
			// tone values and modulation
			Module1.RadioSetting[76] = null;
			Module1.RadioSetting[81] = null;
			Module1.RadioSetting[82] = null;
			Module1.RadioSetting[92] = null; // agc on off
			for (cnt = 0; cnt <= 9; cnt++)
			{
				Module1.RadioSetting[76] = Conversions.ToString(Module1.RadioSetting[76] + Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject(grdToneOut[2, cnt].Value, '\t'), grdToneOut[3, cnt].Value), '\t'));
				Module1.RadioSetting[81] = Conversions.ToString(Module1.RadioSetting[81] + grdToneOut[5, cnt].Value);
				Module1.RadioSetting[82] = Conversions.ToString(Module1.RadioSetting[82] + grdToneOut[10, cnt].Value);
				Module1.RadioSetting[92] = Conversions.ToString(Module1.RadioSetting[92] + grdToneOut[11, cnt].Value);
				if (cnt != 9)
				{
					Module1.RadioSetting[81] += ",";
					Module1.RadioSetting[82] += ",";
					Module1.RadioSetting[92] += ",";
				}
			}

			// alert type
			Array.Clear(strBuff, 0, strBuff.Length);


			for (cnt = 0; cnt <= 9; cnt++)
				strBuff[cnt] = Conversions.ToString(grdToneOut[6, cnt].Value);
			Module1.RadioSetting[77] = Strings.Join(strBuff, "\t");

			// alert level

			Array.Clear(strBuff, 0, strBuff.Length);
			for (cnt = 0; cnt <= 9; cnt++)
				strBuff[cnt] = Conversions.ToString(grdToneOut[7, cnt].Value);
			Module1.RadioSetting[78] = Strings.Join(strBuff, "\t");

			// delay time

			Array.Clear(strBuff, 0, strBuff.Length);
			for (cnt = 0; cnt <= 9; cnt++)
				strBuff[cnt] = Conversions.ToString(grdToneOut[4, cnt].Value);
			Module1.RadioSetting[79] = Strings.Join(strBuff, "\t");

			// record on off

			Array.Clear(strBuff, 0, strBuff.Length);
			for (cnt = 0; cnt <= 9; cnt++)
			{
				string argstrValue16 = Conversions.ToString(grdToneOut[12, cnt].Value);
				strBuff[cnt] = Module1.MakeBinary(ref argstrValue16).ToString();
				grdToneOut[12, cnt].Value = argstrValue16;
			}
			Module1.RadioSetting[80] = Strings.Join(strBuff, "\t");
			// alert light colour

			Array.Clear(strBuff1, 0, strBuff1.Length);
			for (cnt = 0; cnt <= 9; cnt++)
				strBuff1[cnt] = Conversions.ToString(UCase(grdToneOut[8, cnt].Value));
			Module1.RadioSetting[90] = Strings.Join(strBuff1, ",");
			// alert light pattern

			Array.Clear(strBuff1, 0, strBuff1.Length);
			for (cnt = 0; cnt <= 9; cnt++)
			{
				switch (grdToneOut[9, cnt].Value)
				{
					case var @case when Operators.ConditionalCompareObjectEqual(@case, "On", false): // on
						strBuff1[cnt] = "0";
						break;
					case var case1 when Operators.ConditionalCompareObjectEqual(case1, "Slow", false): // slow
						strBuff1[cnt] = "1"; // fast
						break;
					default:
						strBuff1[cnt] = "2";
						break;
				}
			}
			Module1.RadioSetting[91] = Strings.Join(strBuff1, ",");
			Module1.blnChgSaved = false;
			return;

		criticerror:
			;

			Interaction.MsgBox("Error trying to save settings. Error code " + Information.Err().Number);
			;

#error Cannot convert ResumeStatementSyntax - see comment for details
			/* Cannot convert ResumeStatementSyntax, CONVERSION ERROR: Conversion for ResumeNextStatement not implemented, please report this issue in 'Resume Next' at character 83118


						Input:
								Resume Next

						 */
		}



		private void grdFreqLO_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}
		public void LoadgrdFreqLO()
		{
			// loads all the locked out frequencies to the grid for editing
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 83505


							Input:
							On Error Resume Next

							 */
			int intRow, intRowCnt;
			intRowCnt = 0;
			{
				var withBlock = grdFreqLO;
				withBlock.Rows.Clear();
				withBlock.RowCount = 1;
				var loopTo = Information.UBound(Module1.strSearchLockout);
				for (intRow = 1; intRow <= loopTo; intRow++)
				{
					if (Conversion.Val(Module1.strSearchLockout[intRow]) > 0d)
					{
						intRowCnt += 1;
					}
				}
				if (intRowCnt > 0)
				{

				}
				withBlock.RowCount = intRowCnt + 1;
				intRowCnt = 0;
				var loopTo1 = Information.UBound(Module1.strSearchLockout);
				for (intRow = 1; intRow <= loopTo1; intRow++)
				{

					if (Conversion.Val(Module1.strSearchLockout[intRow]) > 0d)
					{
						var tmp = Module1.strSearchLockout;
						double argdblFreq = Conversions.ToDouble(tmp[intRow]);
						grdFreqLO[0, intRowCnt].Value = Module1.FormatFreq(ref argdblFreq);
						tmp[intRow] = argdblFreq.ToString();
						intRowCnt += 1;
					}
				}
			}
		}
		public void SavegrdFreqLO()
		{
			// saves all the frequency in the grid to memory
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 84752


							Input:
							On Error Resume Next

							 */
			int intRow;
			double dblFreq;
			string strBuff;
			Array.Clear(Module1.strSearchLockout, 0, Module1.strSearchLockout.Length);
			int intRowCnt = 0;
			var loopTo = grdFreqLO.RowCount;
			for (intRow = 1; intRow <= loopTo; intRow++)
			{
				strBuff = Conversions.ToString(grdFreqLO[0, intRow - 1].Value);
				dblFreq = Conversion.Val(strBuff);
				if (dblFreq > 0d)
				{
					strBuff = Module1.MakeItKosherFreqSilent(ref strBuff);
					intRowCnt += 1;
					Module1.strSearchLockout[intRowCnt] = strBuff;
				}
			}
			Module1.strSearchLockout[0] = intRowCnt.ToString();
		}

		public void SaveGrdGlobalIFEX()
		{
			// saves all the frequency in the global if exchange grid to memory
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 85724


							Input:
							On Error Resume Next

							 */
			int intRow;
			double dblFreq;
			string strBuff;
			int intRowCnt = 0;
			if (Module1.strIFEX is Array)
				Array.Clear(Module1.strIFEX, 0, Module1.strIFEX.Length);
			Module1.strIFEX = new string[grdGIF.RowCount + 1];
			var loopTo = grdGIF.RowCount - 1;
			for (intRow = 0; intRow <= loopTo; intRow++)
			{
				strBuff = Conversions.ToString(grdGIF[0, intRow].Value);
				dblFreq = Conversion.Val(strBuff);
				if (dblFreq > 0d)
				{
					strBuff = Module1.MakeItKosherFreqSilent(ref strBuff);
					intRowCnt += 1;
					Module1.strIFEX[intRowCnt] = strBuff;
				}
			}

		}

		private void grdFreqLO_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			string strFreq;
			try
			{
				strFreq = Conversions.ToString(grdFreqLO.CurrentCell.Value);
				strFreq = Module1.MakeItKosherFrequency(ref strFreq);
				grdFreqLO.CurrentCell.Value = strFreq;
			}
			catch (Exception ex)
			{

			}
		}

		private void CheckBox1_CheckedChanged(object sender, EventArgs e)
		{
			bool intMde;
			intMde = CheckBox1.Checked;
			Interaction.SaveSetting("FreeSCAN", "Settings", "CustAdv", Conversions.ToString(intMde));
			grdCustAGCA.Visible = intMde;
			grdCustAGCD.Visible = intMde;
			grdCustP25Wait.Visible = intMde;
			grdCustTapeOut.Visible = intMde;
			grdCustCtlChn.Visible = intMde;
			grdCustStartupKey.Visible = intMde;
			grdCustEnabled.Visible = intMde;


		}

		private void frmRadioPref246_Load(object sender, EventArgs e)
		{
			CheckBox1_CheckedChanged(null, null); // SETS up simple mode view for custom search setting

		}

		private void cmdClearGIF_Click(object sender, EventArgs e)
		{
			int Response;
			Response = (int)Interaction.MsgBox("Are you sure you want to delete all global IF Exchange frequencies?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Critical), "Delete all?");
			switch (Response)
			{
				case 7:
					break;
				// no
				case 6:
					// yes delete all
					grdGIF.Rows.Clear();
					grdGIF.RowCount = 1;
					break;
			}
		}

		private void chkSSPAnalogAGC_CheckStateChanged(object sender, EventArgs e)
		{
			string argstrValue = ((int)chkSSPAnalogAGC.CheckState).ToString();
			Module1.strSSXT[cmbSSsystem.SelectedIndex + 1, 1] = Module1.MakeBinary(ref argstrValue).ToString();
		}

		private void chkSSPDigitalAGC_CheckStateChanged(object sender, EventArgs e)
		{
			string argstrValue = ((int)chkSSPDigitalAGC.CheckState).ToString();
			Module1.strSSXT[cmbSSsystem.SelectedIndex + 1, 2] = Module1.MakeBinary(ref argstrValue).ToString();
		}

		private void cmbP25Wait_DropDownClosed(object sender, EventArgs e)
		{
			Module1.strSSXT[cmbSSsystem.SelectedIndex + 1, 3] = cmbP25Wait.Text;
		}

		private void txtSSPNumTag_TextChanged(object sender, EventArgs e)
		{
			Module1.strSSXT[cmbSSsystem.SelectedIndex + 1, 4] = Mod996.MakeItKosherNumTag(txtSSPNumTag.Text);
		}


	}
}