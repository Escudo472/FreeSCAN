using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmCOMPort : Form
	{
		private bool blnAbortAuto;


		private void cmbApplyComPortSettings_Click(object eventSender, EventArgs eventArgs)
		{
			// transfer COM port settings to memory
			if (cmbCOMPort.Text.Length == 4)
			{
				Module1.RadioSetting[44] = Strings.Right(cmbCOMPort.Text, 1);
			}
			else
			{
				Module1.RadioSetting[44] = Strings.Right(cmbCOMPort.Text, 2);
			}
			Module1.RadioSetting[45] = cmbPortSpeed.Text;
			// input checking
			if (Conversion.Val(Module1.RadioSetting[44]) < 1d)
			{
				Module1.RadioSetting[44] = 1.ToString();
			}
			switch (Module1.RadioSetting[45] ?? "")
			{
				case var @case when @case == (4800.ToString() ?? ""):
					break;
				// nothing
				case var case1 when case1 == (9600.ToString() ?? ""):
					break;

				case var case2 when case2 == (19200.ToString() ?? ""):
					break;

				case var case3 when case3 == (38400.ToString() ?? ""):
					break;

				case var case4 when case4 == (57600.ToString() ?? ""):
					break;

				case var case5 when case5 == (115200.ToString() ?? ""):
					break;
				default:
					Module1.RadioSetting[45] = 38400.ToString();
					break;
			}
			Interaction.SaveSetting("FreeSCAN", "Settings", "Port", Module1.RadioSetting[44]);
			Interaction.SaveSetting("FreeSCAN", "Settings", "PortSpeed", Module1.RadioSetting[45]);
			Visible = false;
			switch (My.MyProject.Forms.Form1.Visible)
			{
				case true:
					My.MyProject.Forms.Form1.Enabled = true;
					My.MyProject.Forms.Form1.Activate();
					My.MyProject.Forms.Form1.ShowComSettings();
					break;
				default:
					My.MyProject.Forms.frmCommsDownload.ShowComSettings();
					if (My.MyProject.Forms.frmCtlSetup.Visible == false)
					{
						My.MyProject.Forms.frmCommsDownload.Visible = true;
						My.MyProject.Forms.frmCommsDownload.Enabled = true;
						My.MyProject.Forms.frmCommsDownload.Activate();
					}
					else
					{
						My.MyProject.Forms.frmCtlSetup.Enabled = true;
						My.MyProject.Forms.frmCtlSetup.Activate();
					}

					break;
			}

			Interaction.SaveSetting("FreeSCAN", "Settings", "Careful", ((int)chkBeCareful.CheckState).ToString());
		}

		private void cmdAbortAuto_Click(object eventSender, EventArgs eventArgs)
		{
			blnAbortAuto = true;
		}

		private void cmdAutoDetect_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
			// this subroutine automatically
			// detects com port settings, with any luck:(
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 3017


							Input:
							On Error Resume Next

							 */
			long COMIdx, lngSpeed;
			string strPort;
			int SpdIDX;
			string strResponse;
			bool blnSuccess = false;

			blnAbortAuto = false;
			strPort = null;
			// generate list of COM ports
			string strSetting;
			cmdRefresh_Click(cmdRefresh, new EventArgs());
			cmdRefresh.Enabled = false;
			cmdAutoDetect.Enabled = false;
			// if none found exit sub
			if (cmbCOMPort.Items.Count == 0)
			{
				cmdRefresh.Enabled = true;
				cmdAutoDetect.Enabled = true;
				return;
			}
			for (SpdIDX = cmbPortSpeed.Items.Count; SpdIDX >= 1; SpdIDX -= 1)
			{
				lngSpeed = (long)Math.Round(Conversion.Val(Microsoft.VisualBasic.Compatibility.VB6.Support.GetItemString(cmbPortSpeed, SpdIDX - 1)));
				lblSpeed.Text = lngSpeed.ToString();
				var loopTo = (long)cmbCOMPort.Items.Count;
				for (COMIdx = 1L; COMIdx <= loopTo; COMIdx++)
				{
					strPort = Microsoft.VisualBasic.Compatibility.VB6.Support.GetItemString(cmbCOMPort, (int)(COMIdx - 1L));
					lblPort.Text = strPort;


					lblStat.Text = "Trying...";
					My.MyProject.Application.DoEvents();
					if (My.MyProject.Forms.Form1.msc.IsOpen == true)
						My.MyProject.Forms.Form1.msc.Close();
					{
						var withBlock = My.MyProject.Forms.Form1.msc;
						withBlock.BaudRate = (int)lngSpeed;
						withBlock.PortName = strPort;
						withBlock.Open();
						withBlock.DiscardOutBuffer();
						withBlock.DiscardInBuffer();
						string argstrCMD = "MDL";
						strResponse = Module1.SendCMD(ref argstrCMD);
						withBlock.Close();
					}
					if (strResponse == "-1")
					{
						lblStat.Text = "Fail";
					}

					else if (string.IsNullOrEmpty(strResponse))
					{
						lblStat.Text = "Fail";
					}

					else if (Strings.InStr(Module1.SupportedScanners, strResponse, CompareMethod.Binary) != 0 | Strings.InStr(strResponse, "ERR") != 0)
					{
						if ((strResponse ?? "") == "ERR" + '\r')
						{
							My.MyProject.Forms.Form1.msc.Open();

							string argstrCMD1 = "MDL";
							strResponse = Module1.SendCMD(ref argstrCMD1);
							My.MyProject.Forms.Form1.msc.Close();
							lblStat.Text = "Found " + strResponse;
						}
						else
						{
							lblStat.Text = "Found " + strResponse;
						}
						blnSuccess = true;

						COMIdx = cmbCOMPort.Items.Count;
						SpdIDX = 1;
						Module1.strMDL = strResponse;
						break;
					}
					if (blnAbortAuto == true)
					{
						SpdIDX = 1;
						COMIdx = cmbCOMPort.Items.Count;
						break;
						blnSuccess = false;
					}
				}
			}
			if (blnSuccess == true)
			{
				strResponse = ((int)Interaction.MsgBox("FreeSCAN has detected the scanner and is ready to operate with it. Model Found:" + Module1.strMDL, (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Information))).ToString();
				// save settings
				cmbCOMPort.Text = lblPort.Text;
				cmbPortSpeed.Text = lblSpeed.Text;
				cmbApplyComPortSettings_Click(null, null);
			}

			else
			{
				strResponse = ((int)Interaction.MsgBox("FreeSCAN could not establish communication with the scanner.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical))).ToString();
			}
			cmdRefresh.Enabled = true;
			cmdAutoDetect.Enabled = true;
		}

		private void cmdRefresh_Click(object eventSender, EventArgs eventArgs)
		{
			frmCOMPort_Load(this, new EventArgs());
		}


		private void frmCOMPort_Load(object eventSender, EventArgs eventArgs)
		{
			short i;
			;
			// load default values into drop down boxes

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 7593


						Input:
								On Error Resume Next

						 */
			cmbCOMPort.Items.Clear();


			foreach (string sp in My.MyProject.Computer.Ports.SerialPortNames)
				cmbCOMPort.Items.Add(sp);

			cmbCOMPort.Text = Module1.RadioSetting[44];
			chkBeCareful.CheckState = (CheckState)Conversions.ToShort(Interaction.GetSetting("FreeSCAN", "Settings", "Careful", 1.ToString()));
			if (cmbPortSpeed.Items.Count == 0)
			{

				{
					var withBlock = cmbPortSpeed;
					withBlock.Items.Add("4800");
					withBlock.Items.Add("9600");
					withBlock.Items.Add("19200");
					withBlock.Items.Add("38400");
					withBlock.Items.Add("57600");
					withBlock.Items.Add("115200");
				}

				// set default values

				cmbPortSpeed.Text = Module1.RadioSetting[45];
			}
			if (cmbCOMPort.Items.Count > 0)
			{
				cmbCOMPort.SelectedIndex = 0;
			}
			else
			{
				i = (short)Interaction.MsgBox("FreeSCAN was unable to detect any available COM ports. Make sure the port is not in use, it is COM15 or less, and that you have USB-COM Port drivers installed if applicable.", MsgBoxStyle.Critical, "Error");
			}
			lblPort.Text = "";
			lblSpeed.Text = "";
			lblStat.Text = "";
		}

		private void cmbCOMPort_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void cmdTest_Click(object sender, EventArgs e)
		{

			// If Not blnDebug Then On Error GoTo Aborted
			if (cmbCOMPort.SelectedIndex == -1)
			{
				Interaction.MsgBox("FreeSCAN cannot test the COM port until one is selected.", MsgBoxStyle.Critical);
			}
			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
				My.MyProject.Forms.Form1.msc.Close();
			{
				var withBlock = My.MyProject.Forms.Form1.msc;
				withBlock.BaudRate = Conversions.ToInteger(cmbPortSpeed.SelectedItem);
				withBlock.PortName = Conversions.ToString(cmbCOMPort.SelectedItem);
				withBlock.Open();
				string argstrCMD = "MDL";
				Module1.strMDL = Module1.SendCMD(ref argstrCMD);
				withBlock.Close();
			}
			if (Strings.InStr(Module1.SupportedScanners, Module1.strMDL) != 0 & !string.IsNullOrEmpty(Module1.strMDL))
			{
				Interaction.MsgBox("FreeSCAN has recognized the scanner and is ready to operate with it. Model found:" + Module1.strMDL, MsgBoxStyle.Information);
			}
			else
			{
				Interaction.MsgBox("FreeSCAN could not communicate with the scanner, or the scanner is not recognized as being compatible. Response received: " + Module1.strMDL, MsgBoxStyle.Critical);
			}
			return;
		Aborted:
			;

			if (My.MyProject.Forms.Form1.msc.IsOpen == true)
				My.MyProject.Forms.Form1.msc.Close();
			Interaction.MsgBox("An error has occured and FreeSCAN is unable to communicate with the scanner.", MsgBoxStyle.Critical);
		}
	}
}