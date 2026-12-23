using System;
using System.IO;
using System.Management;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;
using NAudio.Wave;

namespace FreeSCAN
{
	public partial class frmRecord
	{
		private LameShell _lameShell;
		// Public waveInStream As WaveInStream
		public WaveIn waveInStream;
		private WaveFileWriter writer;
		private string outputFilename;
		public bool blnRecFault = false;
		private const int MaxRecDev = 16;
		public int MaxRecTime = Conversions.ToInteger(Interaction.GetSetting("FreeSCAN", "Settings", "MaxRecTime", "500"));
		public float MinRecTime = 0.5f;
		public float HangRecTime = 1f;
		public int RecDevID = -2;
		public string[,] RecDev = new string[17, 7]; // 0=Manuf,1=Name,2=PNPDeviceID,3=ProductName
		public int iHangTime = Conversions.ToInteger(Interaction.GetSetting("FreeSCAN", "Settings", "HangTime", "3"));
		public string LastDirUsed = null;
		public string DefaultExt = ".mp3";
		public string RecDefaultDir = Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
		public string RecDefaultName = "%hit% %time% %system% %chan% %name%";
		public string RecFileName; // Default format for recorded file name
		public string RecDirName; // Dir to save files to
		public string FinalMP3Name = null;

		public frmRecord()
		{
			_lameShell = new LameShell();
			RecFileName = Interaction.GetSetting("FreeSCAN", "Settings", "RecFile", RecDefaultName);
			RecDirName = Interaction.GetSetting("FreeSCAN", "Settings", "RecDir", RecDefaultDir);
			InitializeComponent();
			chkRecord = _chkRecord;
			_chkRecord.Name = "chkRecord";
		}
		static bool MakeBoolean_bOneDirPerDay()
		{
			var argstrValue = Interaction.GetSetting("FreeSCAN", "Settings", "OneDirPerDay", "1");
			return Module1.MakeBoolean(ref argstrValue);
		}

		public bool bOneDirPerDay = MakeBoolean_bOneDirPerDay(); // create a new dir every day
		static bool MakeBoolean_bSysDir()
		{
			var argstrValue = Interaction.GetSetting("FreeSCAN", "Settings", "SysDir", "1");
			return Module1.MakeBoolean(ref argstrValue);
		}

		public bool bSysDir = MakeBoolean_bSysDir(); // create a dir for each system
		public bool bWaveDeviceValid = false;
		public void SetupRec()
		{
			// Debug  - check where we are
			string pState;
			pState = Interaction.GetSetting("FreeSCAN", "Settings", "Stage", "3");

			// If state is not 3 (status OK), abort with error'
			if (pState != "3")
			{
				Console.WriteLine("frmRecord.SetupRec:Aborting, pstate is bad");
				// Exit Sub
			}
			Interaction.SaveSetting("FreeSCAN", "Settings", "Stage", "0");
			// Sets up recording variables & the dialog box

			bool bFault = false;
			int DevID = 0;
			string sBuff = null;
			string argstrValue = Interaction.GetSetting("FreeSCAN", "Settings", "RecOn", "0");
			bool RecOn = Module1.MakeBoolean(ref argstrValue);
			int iSavedDevID = Conversions.ToInteger(Interaction.GetSetting("FreeSCAN", "Settings", "RecDevID", "-1"));
			// First, get a list of recording devices, if there are any
			string sCMDLine = Interaction.Command();

			if (string.IsNullOrEmpty(RecDirName))
			{
				Environment.GetFolderPath(Environment.SpecialFolder.MyMusic);
			}

			txtDefaultDir.Text = RecDirName;
			// Setup default record name




			txtFileName.Text = RecFileName;

			// Setup option to make a new directory
			chkDayDir.Checked = bOneDirPerDay;

			// Number of Seconds to record
			txtMaxRecTime.Text = MaxRecTime.ToString();

			// setup give each system its own directory
			chkSysDir.Checked = bSysDir;

			// setup recording enabled by defualt
			chkRecord.Checked = RecOn;

			// Setup default record dir
			if (string.IsNullOrEmpty(RecDirName))
			{
				RecDirName = RecDefaultDir;
			}
			// setup Hang Time
			if (iHangTime >= 0 & iHangTime <= 10)
			{
				trkHangTime.Value = iHangTime;
			}
			sCMDLine = Strings.UCase(sCMDLine);
			if (Strings.InStr(sCMDLine, "/NOSOUND") != 0)
			{
				Console.WriteLine("NOSOUND - Aborting sound setup");
				Interaction.SaveSetting("FreeSCAN", "Settings", "Stage", "3");
				return;

			}

			try
			{
				RecDev = new string[7, 17];
				cmbDevList.Items.Clear();
				// Dim cap As NAudio.Wave.WaveInCapabilities
				if (WaveIn.DeviceCount > 0)
				{
					var loopTo = WaveIn.DeviceCount - 1;
					for (DevID = 0; DevID <= loopTo; DevID++)
					{
						RecDev[DevID, 0] = WaveIn.GetCapabilities(DevID).ProductName + "ID:" + DevID;
						Console.WriteLine("frmRecord.SetupRec:Found device " + RecDev[DevID, 0]);
						cmbDevList.Items.Add(RecDev[DevID, 0]);
						if (DevID >= MaxRecDev)
						{
							Interaction.SaveSetting("FreeSCAN", "Settings", "Stage", "3");
							break;
						}
					}
				}
				if (cmbDevList.Items.Count == 0)
				{
					Interaction.SaveSetting("FreeSCAN", "Settings", "Stage", "3");
					return;
				}

				// if a default recording device is already picked, recall it
				if (cmbDevList.Items.Count - 1 >= iSavedDevID & iSavedDevID > -1)
				{

					cmbDevList.SelectedIndex = iSavedDevID;
					RecDevID = iSavedDevID;
				}
				else if (cmbDevList.Items.Count > 0)
				{
					cmbDevList.SelectedIndex = 0;
					RecDevID = 0;
				}
				else
				{
					RecDevID = -1;
				}
			}

			catch (ManagementException err)
			{
				MessageBox.Show("An error occurred while detecting recording devices: " + err.Message);
				bFault = true;
			}
			Interaction.SaveSetting("FreeSCAN", "Settings", "Stage", "3");
		}
		public string GenFileName()
		{
			string GenFileNameRet = default;
			// This generates a recording file name ready to be fed back to the recording

			string sBuff1;
			int intCnt = 0;
			string sDate = Strings.Format(DateTime.Now, "d");
			sDate = Strings.Replace(sDate, "/", "-");
			string sDirName = @"\" + sDate;
			bool bFailDir = false;

			string sFileName = RecFileName;
			string SysName = Module1.strRxSta[5];
			SysName = Module1.MakeItKosherFileName(SysName, false);
			string SysDir = @"\" + SysName;
			// See if there is existing data, if so pull it
			if (Strings.Len(sFileName) < 3)
			{
				sFileName = "No ID - %date% %time%" + Conversions.ToString(DateTime.Now);
			}
			sFileName = Strings.Replace(sFileName, "%system%", Module1.strRxSta[5], Compare: CompareMethod.Text);
			sFileName = Strings.Replace(sFileName, "%site%", Module1.strRxSta[6], Compare: CompareMethod.Text);
			sFileName = Strings.Replace(sFileName, "%name%", Module1.strRxSta[7], Compare: CompareMethod.Text);
			sFileName = Strings.Replace(sFileName, "%chan%", Module1.strRxSta[1], Compare: CompareMethod.Text);
			sFileName = Strings.Replace(sFileName, "%date%", Strings.Format(DateTime.Now, "Short Date"), Compare: CompareMethod.Text);
			sFileName = Strings.Replace(sFileName, "%time%", Strings.Format(DateTime.Now, "HH-mm"), Compare: CompareMethod.Text);
			sFileName = Strings.Replace(sFileName, "%hit%", Strings.Format(My.MyProject.Forms.frmCtlSetup.NumHits, "##0000"), Compare: CompareMethod.Text);
			sFileName = Strings.Replace(sFileName, "%nac%", Module1.strRxSta[13], Compare: CompareMethod.Text);
			sFileName = Strings.Replace(sFileName, "%uid%", Module1.strRxSta[11], Compare: CompareMethod.Text);
			sFileName = Strings.Replace(sFileName, "%rssi%", Module1.strRxSta[12], Compare: CompareMethod.Text);

			sFileName = Module1.MakeItKosherFileName(sFileName, false);

			// should one directory be made per day?
			if (bOneDirPerDay)
			{
				// if so, does it already exist?
				if (!Directory.Exists(RecDirName + sDirName))
				{
					// make it
					try
					{
						Directory.CreateDirectory(RecDirName + sDirName);
					}
					catch (Exception ex)
					{
						bFailDir = true;
					}
				}
				// Have we made it? if so append the path to sfilename
				if (bFailDir)
				{
					sDirName = null;
				}
			}
			else
			{
				sDirName = null;
			}

			// should one directory per system be made?
			if (bSysDir & !string.IsNullOrEmpty(SysName))
			{
				// if so, does it already exist?
				if (!Directory.Exists(RecDirName + sDirName + SysDir))
				{
					// make it
					try
					{
						Directory.CreateDirectory(RecDirName + sDirName + SysDir);
					}
					catch (Exception ex)
					{
						bFailDir = true;
					}
				}
				// Have we made it? if so append the path to sfilename
				if (bFailDir)
				{
					SysDir = null;
				}
			}
			else
			{
				SysDir = null;
			}
			// LastDirUsed = RecDirName & sDirName & SysDir
			sFileName = RecDirName + sDirName + SysDir + @"\" + sFileName;
			// Finally, make sure this file doesn't already exist
			string argFname = sFileName + DefaultExt;
			string argFname1 = sFileName + DefaultExt;
			if (Module1.FileExists(ref argFname1))
			{
				// Add a numerical notation to the file
				sBuff1 = sFileName + " (" + intCnt.ToString() + ")";
				bool localFileExists() { string argFname = sBuff1 + DefaultExt; string argFname1 = sBuff1 + DefaultExt; var ret = Module1.FileExists(ref argFname1); return ret; }

				while (!(localFileExists() == false | intCnt == 9999))
				{
					sBuff1 = sFileName + " (" + intCnt.ToString() + ")";
					intCnt += 1;
				}
				sFileName = sBuff1;
			}
			sFileName += DefaultExt;

			GenFileNameRet = sFileName;
			FinalMP3Name = sFileName;
			return GenFileNameRet;

		}
		public void StartRec(string sFileName, int DevID)
		{
			bWaveDeviceValid = false;
			try
			{
				if (waveInStream is not null)
				{
					waveInStream.Dispose();
				}
				// If no sound card available, abort
				if (DevID < 0)
				{
					DisableRec();
					// Console.WriteLine("FrmRecord:StartRec:Aborting recording on device id" & DevID)
					return;
				}

				if (WaveIn.DeviceCount == 0)
				{
					// Console.WriteLine(DateTime.Now & " frmRecord:StartRec:Aborting - Device count is 0. Recording stays enabled")
					return;
				}

				Module1.strDisplay[50] = "1";
				var recordingFormat = new WaveFormat(16000, 16, 1);

				writer = new WaveFileWriter(sFileName, recordingFormat);

				waveInStream = new WaveIn();
				waveInStream.DeviceNumber = DevID;

				bWaveDeviceValid = true;
				// waveInStream.GetMixerLine()
				waveInStream.WaveFormat = recordingFormat;
				waveInStream.DataAvailable += waveInStream_DataAvailable;
				waveInStream.StartRecording();
			}

			catch (Exception ex)
			{
				Console.WriteLine("frmRecord:StartRec:" + ex.Message.ToString());
				Interaction.SaveSetting("FreeSCAN", "Settings", "RecOn", "0");
				DisableRec();
				Interaction.MsgBox(ex.Message + " Recording has been disabled.");

			}

		}

		public void StopRec()
		{
			// Stops the recording, encodes it as Mp3, deletes originaol temp file
			Module1.strDisplay[50] = "0";
			if (Module1.blnDebug)
			{
				Console.WriteLine("Form2:StopRec:Entering with bwavedevicevalid in state " + bWaveDeviceValid);
			}
			if (blnRecFault)
				return;
			try
			{

				if (waveInStream is not null)
				{
					waveInStream.StopRecording();
					waveInStream.Dispose();
					waveInStream = (object)null;
				}

				if (bWaveDeviceValid & writer is not null)
				{
					// Console.WriteLine("Form2:StopRec:Closing Writer " & bWaveDeviceValid)
					writer.Close();
					writer = (object)null;
				}

				// attempt to encode as mp3
				if (!string.IsNullOrEmpty(Module1.LastWavMade))
				{
					// Console.WriteLine("Form2:StopRec:Starting Encoder " & bWaveDeviceValid)
					_lameShell.InFile = Module1.LastWavMade;
					_lameShell.OutFile = FinalMP3Name;
					_lameShell.Options = "-b 32";
					_lameShell.Start();
					prgRecLevel.Value = 0;
				}
				bWaveDeviceValid = false;
			}
			catch (Exception ex)
			{
				Interaction.SaveSetting("FreeSCAN", "Settings", "RecOn", "0");
				if (!blnRecFault)
					Interaction.MsgBox(ex.Message + " Error code #0x006502");
				chkRecord.Checked = false;
				blnRecFault = true; // this is to keep a million msgboxes from popping up
			}
		}

		private void waveInStream_DataAvailable(object sender, WaveInEventArgs e)
		{
			if (blnRecFault)
				return;
			writer.Write(e.Buffer, 0, e.BytesRecorded);
			int secondsRecorded = (int)(writer.Length / writer.WaveFormat.AverageBytesPerSecond);
			double RecLevel;

			if (secondsRecorded >= MaxRecTime & !My.MyProject.Forms.frmCtlSetup.bRecTimeout)
			{
				My.MyProject.Forms.frmCtlSetup.bRecTimeout = true; // Make a note that this is a timeout and not to start recording again
				StopRec();
				return;
			}
			else
			{
				// progressbar1.Value = secondsRecorded
			}

			// Volume level
			if (Visible)
			{
				try
				{
					byte[] Smp = e.Buffer;
					int BytesRecorded = e.BytesRecorded;
					int Cnt;
					var Sample = default(double);
					var loopTo = Information.UBound(Smp);
					for (Cnt = 1; Cnt <= loopTo; Cnt += 2)
						Sample += Smp[Cnt];
					RecLevel = Sample / (e.BytesRecorded / 1);
					RecLevel = RecLevel * 1.5d;
					if (RecLevel < 0d)
						RecLevel = 0d;
					if (RecLevel > 100d)
						RecLevel = 100d;
					prgRecLevel.Value = (int)Math.Round(RecLevel);
				}
				catch
				{
					Console.WriteLine("Error setting volume level bar");
				}
			}
			// Kill the recording of the COMport goes down
			if (!My.MyProject.Forms.Form1.msc.IsOpen)
			{
				StopRec();
			}
		}

		private void frmRecord_Load(object sender, EventArgs e)
		{
			cmdApply.Enabled = true;
			SetupRec();

		}

		private void cmdChooseSaveDir_Click(object sender, EventArgs e)
		{
			// Lets the user pick a new default directory
			ChooseDir.ShowDialog();
			if (string.IsNullOrEmpty(ChooseDir.SelectedPath))
				return;
			txtDefaultDir.Text = ChooseDir.SelectedPath;
		}



		private void cmbDevList_SelectedIndexChanged(object sender, EventArgs e)
		{
			RecDevID = cmbDevList.SelectedIndex; // - 1
		}

		private void cmdClose_Click(object sender, EventArgs e)
		{
			Visible = false;
		}

		private void cmdApply_Click(object sender, EventArgs e)
		{
			// Save settings
			int iTime;
			string sBuff;
			iTime = (int)Math.Round(Conversion.Val(txtMaxRecTime.Text));
			if (iTime < 0 | iTime > 999)
			{
				Interaction.MsgBox("Please enter a max recording time of between 1 and 999 seconds.");
				txtMaxRecTime.Text = "500";
				return;
			}
			StopRec();
			Interaction.SaveSetting("FreeSCAN", "Settings", "MaxRecTime", iTime.ToString());
			MaxRecTime = iTime;
			sBuff = txtFileName.Text;
			sBuff = Strings.Trim(sBuff);
			int argChopMode = 2;
			sBuff = Module1.MakeItKosherSilent(ref sBuff, ref argChopMode);
			if (Strings.Len(sBuff) < 4)
			{
				Interaction.MsgBox("Default format for file name is too short. It has been adjusted for you.");
				txtFileName.Text = RecDefaultName;
				sBuff = RecDefaultName;
			}
			RecFileName = sBuff;
			Interaction.SaveSetting("FreeSCAN", "Settings", "RecFile", sBuff);
			// Save default device
			Interaction.SaveSetting("FreeSCAN", "Settings", "RecDevID", RecDevID.ToString());

			// Save Default Dir
			RecDirName = txtDefaultDir.Text;
			Interaction.SaveSetting("FreeSCAN", "Settings", "RecDir", RecDirName);


			// Save daydir
			int localMakeBinary() { string argstrValue = ((int)chkDayDir.CheckState).ToString(); var ret = Module1.MakeBinary(ref argstrValue); return ret; }

			int localMakeBinary1() { string argstrValue1 = ((int)chkDayDir.CheckState).ToString(); var ret = Module1.MakeBinary(ref argstrValue1); return ret; }

			Interaction.SaveSetting("FreeSCAN", "Settings", "OneDirPerDay", localMakeBinary1().ToString());
			bOneDirPerDay = chkDayDir.Checked;

			// should we create one dir per system?
			int localMakeBinary2() { string argstrValue2 = ((int)chkSysDir.CheckState).ToString(); var ret = Module1.MakeBinary(ref argstrValue2); return ret; }

			int localMakeBinary3() { string argstrValue3 = ((int)chkSysDir.CheckState).ToString(); var ret = Module1.MakeBinary(ref argstrValue3); return ret; }

			Interaction.SaveSetting("FreeSCAN", "Settings", "SysDir", localMakeBinary3().ToString());
			bSysDir = chkSysDir.Checked;

			// setup enable/disable recording
			int localMakeBinary4() { string argstrValue4 = ((int)chkRecord.CheckState).ToString(); var ret = Module1.MakeBinary(ref argstrValue4); return ret; }

			int localMakeBinary5() { string argstrValue5 = ((int)chkRecord.CheckState).ToString(); var ret = Module1.MakeBinary(ref argstrValue5); return ret; }

			Interaction.SaveSetting("FreeSCAN", "Settings", "RecOn", localMakeBinary5().ToString());

			// hang time
			iHangTime = trkHangTime.Value;
			Interaction.SaveSetting("FreeSCAN", "Settings", "Hangtime", iHangTime.ToString());
		}

		private void cmdClose_VisibleChanged(object sender, EventArgs e)
		{
			if (Visible)
			{
				cmdApply.Enabled = true;
			}
		}

		private void cmdResetFileName_Click(object sender, EventArgs e)
		{
			txtFileName.Text = RecDefaultName;
		}

		private void cmdLoadFileName_Click(object sender, EventArgs e)
		{
			txtFileName.Text = RecFileName;
		}
		public int GetMaxDevID()
		{
			int GetMaxDevIDRet = default;
			int DevID = 0;
			// Returns the highest valid device ID possible
			try
			{
				var searcher = new ManagementObjectSearcher(@"root\CIMV2", "SELECT * FROM Win32_SoundDevice");

				var dt = Audio.getSoundDeviceStructure();

				foreach (ManagementObject queryObj in searcher.Get())
				{
					DevID += 1;
					if (DevID >= MaxRecDev)
					{
						break;
					}
				}
				searcher.Dispose();
			}
			catch (ManagementException err)
			{
				DevID = -2;
				Console.WriteLine("frmRecord:GetMaxDevID:Inner exception:" + err.InnerException.ToString());
			}
			GetMaxDevIDRet = DevID;
			return GetMaxDevIDRet;
		}

		private void frmRecord_VisibleChanged(object sender, EventArgs e)
		{
			if (Visible)
			{
				SetupRec();
			}
		}

		private void txtDefaultDir_DoubleClick(object sender, EventArgs e)
		{
			string sDir = txtDefaultDir.Text;
			string ShellCode;
			if (!string.IsNullOrEmpty(sDir))
			{
				try
				{
					string arglpOperation = "open";
					string arglpParameters = "";
					string arglpDirectory = "";
					string arglpOperation1 = "open";
					string arglpParameters1 = "";
					string arglpDirectory1 = "";
					ShellCode = Module1.ShellExecute(Handle.ToInt32(), ref arglpOperation1, ref sDir, ref arglpParameters1, ref arglpDirectory1, (short)1).ToString();
				}
				catch (Exception ex)
				{

				}
			}
		}


		public void DisableRec()
		{

			Interaction.SaveSetting("FreeSCAN", "Settings", "RecOn", "0");

			chkRecord.CheckState = 0;
			My.MyProject.Application.DoEvents();

		}


		private void cmdRefresh_Click(object sender, EventArgs e)
		{
			// Attempt to redetect soundcards...
			Interaction.SaveSetting("FreeSCAN", "Settings", "Stage", "3");
			SetupRec();
		}
	}
}