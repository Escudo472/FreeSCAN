using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{

	internal partial class frmQKEdit : Form
	{
		private int[] lstIndex = new int[5001];
		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
		}

		private void cmdeNuke_Click(object eventSender, EventArgs eventArgs)
		{
			int intSin, intLstCnt;
			string strBuff;
			if (lstSystems.Items.Count == 0)
			{
				intSin = (int)Interaction.MsgBox("No systems selected for deletion. Please clikc on Read Systems to download list.", MsgBoxStyle.Information);
				return;
			}
			if (Module1.RemoteMode() == true)
				return;

			if (ReadyCOM() == false)
				return;
			string argstrCMD = "PRG";
			Module1.SendCMD(ref argstrCMD);
			{
				var withBlock = My.MyProject.Forms.Form1;
				var loopTo = lstSystems.Items.Count - 1;
				for (intLstCnt = 0; intLstCnt <= loopTo; intLstCnt++)
				{
					int argEndProc = lstSystems.Items.Count - 1;
					int argVisible = 1;
					Module1.FormWait(ref intLstCnt, ref argEndProc, ref argVisible);
					if (lstSystems.GetItemChecked(intLstCnt) == true) // nuke this system
					{
						string argstrCMD1 = "DSY," + lstIndex[intLstCnt];
						strBuff = Module1.SendCMD(ref argstrCMD1);
					}
				}
			}
			string argstrCMD2 = "EPG";
			Module1.SendCMD(ref argstrCMD2);
			My.MyProject.Forms.Form1.msc.Close();

			cmdReadScan_Click(cmdReadScan, new EventArgs());
		}
		public bool ReadyCOM()
		{
			bool ReadyCOMRet = default;
			// readies COM Port

			ReadyCOMRet = false;
			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
			{
				Interaction.MsgBox("FreeSCAN is currently busy. Please wait until the current operation is complete or restart the program.");
				int argStartProc = 0;
				int argEndProc = 0;
				int argVisible = 0;
				Module1.FormWait(ref argStartProc, ref argEndProc, ref argVisible);
				return ReadyCOMRet;
			}
			// download system
			// check com port settings
			if (Conversion.Val(Module1.RadioSetting[44]) == 0d) // nocomport num
			{
				Interaction.MsgBox("Please choose a COM port before continuing.");
				int argStartProc1 = 0;
				int argEndProc1 = 0;
				int argVisible1 = 0;
				Module1.FormWait(ref argStartProc1, ref argEndProc1, ref argVisible1);
				return ReadyCOMRet;
			}
			if (Conversion.Val(Module1.RadioSetting[45]) == 0d) // baud rate
			{
				Interaction.MsgBox("Please set COM Port speed before continuing.");
				int argStartProc2 = 0;
				int argEndProc2 = 0;
				int argVisible2 = 0;
				Module1.FormWait(ref argStartProc2, ref argEndProc2, ref argVisible2);
				return ReadyCOMRet;
			}
			try
			{
				My.MyProject.Forms.Form1.msc.PortName = "COM" + Module1.RadioSetting[44];
				My.MyProject.Forms.Form1.msc.BaudRate = Conversions.ToInteger(Module1.RadioSetting[45]);
				My.MyProject.Forms.Form1.msc.Open();
				My.MyProject.Forms.Form1.msc.Close();
			}
			catch (Exception ex)
			{
				Interaction.MsgBox("FreeSCAN has detected an invalid COM port. Please select another COM port and try again.");
				int argStartProc3 = 0;
				int argEndProc3 = 0;
				int argVisible3 = 0;
				Module1.FormWait(ref argStartProc3, ref argEndProc3, ref argVisible3);
				return ReadyCOMRet;
			}

			{
				var withBlock = My.MyProject.Forms.Form1;
				withBlock.msc.Open();
			}

			ReadyCOMRet = true;
			return ReadyCOMRet;

		}
		private void cmdReadScan_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo criticalerror' at character 3757


							Input:
							On Error GoTo criticalerror

							 */
			string strBuff;
			string strMDL;
			int intMem;
			int intSysCnt, intPos;
			if (Module1.RemoteMode() == true)
				return;

			if (ReadyCOM() == false)
				return;
			int argStartProc = 1;
			int argEndProc = 5;
			int argVisible = 1;
			Module1.FormWait(ref argStartProc, ref argEndProc, ref argVisible);
			GenSysList();
			intPos = 13;
			int argStartProc1 = 3;
			int argEndProc1 = 5;
			int argVisible1 = 1;
			Module1.FormWait(ref argStartProc1, ref argEndProc1, ref argVisible1);
			{
				var withBlock = My.MyProject.Forms.Form1;
				string argstrCMD = "MDL";
				strMDL = Module1.SendCMD(ref argstrCMD);
				if (Strings.InStr(strMDL, "246") != 0 | Strings.InStr(strMDL, "230") != 0)
				{
					strMDL = "246";
					intPos = 11;
				}
				else if (Strings.InStr(strMDL, "330") != 0)
				{
					strMDL = "330";
				}
				else if (Strings.InStr(strMDL, "15") != 0)
				{
					strMDL = "15";
				}
				else if (Strings.InStr(strMDL, "996") != 0)
				{
					strMDL = "996";
				}
				else if (Strings.InStr(strMDL, "396") != 0)
				{
					strMDL = "396";
				}
				else if (Strings.InStr(strMDL, "346") != 0)
				{
					strMDL = "346";
				}
				else
				{
					My.MyProject.Forms.Form1.msc.Close();
					strMDL = ((int)Interaction.MsgBox("Incompatible model or other error. Check your serial port settings. Cannot continue. Code Received: " + strMDL, MsgBoxStyle.Critical)).ToString();
					lstSystems.Items.Clear();
					int argStartProc2 = 0;
					int argEndProc2 = 0;
					int argVisible2 = 0;
					Module1.FormWait(ref argStartProc2, ref argEndProc2, ref argVisible2);
					return;
				}
				string argstrCMD1 = "PRG";
				strBuff = Module1.SendCMD(ref argstrCMD1);
				string argstrCMD2 = "MEM";
				intMem = (int)Math.Round(Conversion.Val(Module1.SendCMD(ref argstrCMD2)));
				int argStartProc3 = 5;
				int argEndProc3 = 5;
				int argVisible3 = 1;
				Module1.FormWait(ref argStartProc3, ref argEndProc3, ref argVisible3);
				string argstrCMD3 = "SCT";
				intSysCnt = (int)Math.Round(Conversion.Val(Module1.SendCMD(ref argstrCMD3)));
				string argstrCMD4 = "EPG";
				strBuff = Module1.SendCMD(ref argstrCMD4);
				if (intMem < 0 | intMem > 100)
				{

					intMem = 0;
					strMDL = ((int)Interaction.MsgBox("Bad data received from scanner. Try lowering the baud rate and try again.")).ToString();
					int argStartProc4 = 0;
					int argEndProc4 = 0;
					int argVisible4 = 0;
					Module1.FormWait(ref argStartProc4, ref argEndProc4, ref argVisible4);
					return;
				}

				prgMem.Value = intMem;

				lblMem.Text = intMem + "% Full";

				if (strMDL == "246" | strMDL == "330")
				{

					intMem = 200 - intSysCnt;
				}
				else if (strMDL == "396")
				{

					intMem = 400 - intSysCnt;
				}
				else if (strMDL == "996")
				{

					intMem = 500 - intSysCnt;
				}
				else if (strMDL == "15")
				{

					intMem = 500 - intSysCnt;
				}
				else if (strMDL == "246")
				{

					intMem = 1000 - intSysCnt;
				}

				lblFreeSys.Text = intMem + " Free Systems";
			}
			string argstrCMD5 = "EPG";
			Module1.SendCMD(ref argstrCMD5);
			My.MyProject.Forms.frmCommsDownload.CheckResume();
			My.MyProject.Forms.Form1.msc.Close();
			int argStartProc5 = 0;
			int argEndProc5 = 0;
			int argVisible5 = 0;
			Module1.FormWait(ref argStartProc5, ref argEndProc5, ref argVisible5);
			return;
		CriticalError:
			;

			Interaction.MsgBox("Critical Comms Error detected, confirm you have selected a valid COM Port and that is not used by any other application. ");
			return;
		}

		public void initForm()
		{
			lstSystems.Items.Clear();
			prgMem.Value = 0;
			lblMem.Text = "";
			lblFreeSys.Text = "";
		}
		public void GenSysList()
		{
			try
			{
				var strCMD = new string[6];
				string strChanName, strName, strMDL, strModMode;
				string Response;
				int intEMG, intDelay, intAtt, intLockout, intDataSkip, intCTCSS;
				int intHoldTime;

				string ResponseCode;
				int intPos;
				string strCustFleetMap;
				string strSysType;
				var blnLastSys = default(bool);
				int intSin, x, intSeqIndex, intList, intSIH;
				string strSIN;
				lstIndex = new int[5001];
				int lstCount = 0;
				// build a list of systems on the scanner
				if (Visible == true)
				{

					string argstrCMD = "PRG";
					ResponseCode = Module1.SendCMD(ref argstrCMD);
					if (ResponseCode == "NG")
					{
						Interaction.MsgBox("Please exit menu mode before attempting to download.");
						return;
					}
				}
				intPos = 13;


				string argstrCMD1 = "MDL";
				strMDL = Module1.SendCMD(ref argstrCMD1);

				if (Strings.InStr(strMDL, "246") != 0)
				{
					intPos = 11;
				}
				// begin download
				lstSystems.Items.Clear();

				string argstrCMD2 = "SIH";
				intSIH = (int)Math.Round(Conversion.Val(Module1.SendCMD(ref argstrCMD2)));
				intSin = intSIH;
				if (intSIH == -1)
				{
					// no systems loaded in radio
					Interaction.MsgBox("No systems can be found in scanner.");
					blnLastSys = true;
				}
				else
				{
					while (blnLastSys != true)
					{
						// start system loop
						if (intSin == -1)
						{
							// no more sites to download
							blnLastSys = true;
						}
						else
						{
							// download basic site paramaters

							string argstrCMD3 = "SIN," + intSin;
							strSIN = Module1.SendCMD(ref argstrCMD3);
							// add the name to the site list


							int argintParam = 1;
							int argintParam1 = 2;
							lstSystems.Items.Add("[" + Module1.ParaParse(ref strSIN, ref argintParam) + "] " + Module1.ParaParse(ref strSIN, ref argintParam1));
							// create an index of lstSystems index array versus system index array
							lstIndex[lstCount] = intSin;
							lstCount += 1;
							// log the memory entry for the site after this

							intSin = (int)Math.Round(Conversion.Val(Module1.ParaParse(ref strSIN, ref intPos)));
							if (intSin == -1)
								blnLastSys = true;
						}
					}
				}
				lstSystems.Enabled = true;
				return;
			}
			catch
			{

				Interaction.MsgBox("Critical Comms Error detected, confirm you have selected a valid COM Port and that is not used by any other application.");
				return;
			}

		}

		private void cmdReset_Click(object eventSender, EventArgs eventArgs)
		{
			int intSin;
			intSin = (int)Interaction.MsgBox("Are you sure you want to reset? This will delete all programming and settings on the scanner.", (MsgBoxStyle)((int)MsgBoxStyle.Exclamation + (int)MsgBoxStyle.YesNo));
			if (Module1.RemoteMode() == true)
				return;
			if (intSin == 6)
			{

				if (ReadyCOM() == false)
					return;
				int argStartProc = 50;
				int argEndProc = 100;
				int argVisible = 1;
				Module1.FormWait(ref argStartProc, ref argEndProc, ref argVisible);
				string argstrCMD = "PRG";
				Module1.SendCMD(ref argstrCMD);
				string argstrCMD1 = "CLR";
				Module1.SendCMD(ref argstrCMD1);
				int argStartProc1 = 100;
				int argEndProc1 = 100;
				int argVisible1 = 1;
				Module1.FormWait(ref argStartProc1, ref argEndProc1, ref argVisible1);
				string argstrCMD2 = "EPG";
				Module1.SendCMD(ref argstrCMD2);
				My.MyProject.Forms.Form1.msc.Close();
				lstSystems.Items.Clear();
				prgMem.Value = 0;
				lblMem.Text = "0% Used";
				lblFreeSys.Text = "";
			}
			else
			{
				return;
			}
			int argStartProc2 = 0;
			int argEndProc2 = 0;
			int argVisible2 = 0;
			Module1.FormWait(ref argStartProc2, ref argEndProc2, ref argVisible2);
			intSin = (int)Interaction.MsgBox("All programming has been cleared.", MsgBoxStyle.Information);
		}
	}
}