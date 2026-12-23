using System;
using System.Diagnostics;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{

	public class LameShell
	{
		private Process _lameProcess;
		private System.Threading.Thread _lameThread;
		private int _percentDone;
		private bool _isRunning = false;
		private ProcessStartInfo _startInfo = new ProcessStartInfo();

		// The Regular Expression to get the info from Lame.exe StandardError on a line to line basis
		// If suddenly this class stops working with a new version of Lame, thats what is to change
		// this one is tested with 3.94 beta 1 with following data per line:
		// Frame/MaxFrame (PercentDone%) |  CPU time/estim | REAL time/estim | play/CPU |    ETA 

		private static Regex _regLine = new Regex(@"(\d+)/(\d+)\D+(\d+)\D+([\d:]+)\D+([\d:]+)\D+([\d:]+)\D+([\d:]+)\D+([\d\.]+)\D+([\d:]+)", RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.IgnorePatternWhitespace | RegexOptions.Compiled);







		// vars for commandline
		private string _inFile;
		private string _outFile;
		private string _options;

		// Events
		public event DoneEventHandler Done;

		public delegate void DoneEventHandler();
		public event ProgressEventHandler Progress;

		public delegate void ProgressEventHandler(ref LameProgress Progress);
		public event IgnoredLineEventHandler IgnoredLine;

		public delegate void IgnoredLineEventHandler(string Line);
		public event CanceledEventHandler Canceled;

		public delegate void CanceledEventHandler();

		public LameShell()
		{
			DefStartInfo();
			_startInfo.WorkingDirectory = Application.StartupPath;
		}
		public LameShell(string InFile, string OutFile = "", string Options = "", string LamePath = null)
		{
			DefStartInfo();
			if (string.IsNullOrEmpty(LamePath))
			{
				_startInfo.WorkingDirectory = Application.StartupPath;
			}
			_inFile = InFile;
			_outFile = OutFile;
			_options = Options;
		}
		private void DefStartInfo()
		{
			// need this stuff to hide the window and redirect the output
			_startInfo.FileName = "lame.exe";
			_startInfo.UseShellExecute = false;
			_startInfo.RedirectStandardOutput = true;
			_startInfo.RedirectStandardError = true;
			_startInfo.CreateNoWindow = true;
		}
		public string InFile
		{
			get
			{
				return _inFile;
			}
			set
			{
				_inFile = value;
			}
		}
		public string OutFile
		{
			get
			{
				return _outFile;
			}
			set
			{
				_outFile = value;
			}
		}
		public string Options
		{
			get
			{
				return _options;
			}
			set
			{
				_options = value;
			}
		}
		public string LamePath
		{
			get
			{
				return _startInfo.WorkingDirectory;
			}
			set
			{
				_startInfo.WorkingDirectory = value;
			}
		}
		private void Reset()
		{
			string arguments = null;

			_percentDone = 0;
			_lameProcess = new Process();

			if (!string.IsNullOrEmpty(_options))
			{
				arguments = _options + " ";
			}
			arguments += "\"" + _inFile + "\" ";
			if (!string.IsNullOrEmpty(_outFile))
			{
				arguments += "\"" + _outFile + "\"";
			}

			_startInfo.Arguments = arguments;

			_lameProcess.StartInfo = _startInfo;
		}
		public bool Start()
		{

			if (_isRunning | _inFile == "-" | _outFile == "-")
				return false;
			_isRunning = true;

			Reset();
			try
			{
				_lameThread = new System.Threading.Thread(LameReader);
				_lameThread.IsBackground = true;
				_lameThread.Name = "LameReader";
				_lameThread.Start();
				return true;
			}
			catch (Exception ex)
			{
				return false;
			}

		}
		private void LameReader()
		{
			Match m;
			string oneLine;
			string sFile = Module1.LastWavMade;
			try
			{
				_lameProcess.Start();

				oneLine = _lameProcess.StandardError.ReadLine();
				while (oneLine is not null)
				{
					m = _regLine.Match(oneLine);
					if (m.Success)
					{
						// a line is found thats a lame.exe progress report
						_percentDone = Conversions.ToInteger(m.Groups[3].Value);
						var argProgress = new LameProgress(m);
						Progress?.Invoke(ref argProgress);
					}
					else
					{
						// line isnt interesting
						IgnoredLine?.Invoke(oneLine);
					}
					// this call is blocking... thats why we are using a thread
					oneLine = _lameProcess.StandardError.ReadLine();
					// TempCarrier &= vbCrLf & oneLine
				}
				// whatever happened .. when we get here we dont need the process anymore
				_lameProcess.Close();
				_lameProcess = null;

				if (_percentDone == 100)
				{
					// if we get here its safe to assume the file written by lame.exe is valid
					Done?.Invoke();
					// Kill the file
					if (Module1.FileExists(ref sFile))
					{
						System.IO.File.Delete(sFile);
					}
				}

				else
				{
					// we get here if anything went wrong
					Canceled?.Invoke();
				}
			}

			// Catch tex As Threading.ThreadAbortException
			// hrm .. this isnt thrown when the application exits, make sure to call Cancel()

			catch (Exception ex)
			{
				// shouldnt happen
				if (_lameProcess is not null)
				{
					_lameProcess.Close();
					_lameProcess = null;
				}
				My.MyProject.Forms.frmRecord.DisableRec();

				Interaction.MsgBox(ex.Message + Constants.vbNewLine + "FreeSCAN is unable to locate lame.exe. Recording has been disabled. Please make sure it is in the following path:" + Constants.vbNewLine + _startInfo.WorkingDirectory);
			}
			finally
			{
				_isRunning = false;
			}

		}
		public void Cancel()
		{
			try
			{
				if (_lameProcess is not null)
				{
					_lameProcess.Kill();
				}
			}
			catch (Exception ex)
			{
				// could happen in rare instances while already cancelling
				// nothing to do here
			}
		}

	}

	public class LameProgress
	{
		private Match _m;

		public int FrameCurrent
		{
			get
			{
				return Conversions.ToInteger(_m.Groups[1].Value);
			}
		}
		public int FrameMax
		{
			get
			{
				return Conversions.ToInteger(_m.Groups[2].Value);
			}
		}
		public int PercentDone
		{
			get
			{
				return Conversions.ToInteger(_m.Groups[3].Value);
			}

		}
		public string CPUTime
		{
			get
			{
				return _m.Groups[4].Value;
			}
		}
		public string CPUEstimate
		{
			get
			{
				return _m.Groups[5].Value;
			}
		}
		public string REALTime
		{
			get
			{
				return _m.Groups[6].Value;
			}
		}
		public string REALEstimate
		{
			get
			{
				return _m.Groups[7].Value;
			}
		}
		public float PlayCPU
		{
			get
			{
				return Conversions.ToSingle(_m.Groups[8].Value);
			}
		}
		public string ETA
		{
			get
			{
				return _m.Groups[9].Value;
			}
		}

		public LameProgress(Match m)
		{
			_m = m;
		}
	}
}