using System;
using System.Net;
using System.Security.Principal;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{

	public partial class networkserver
	{

		private string sBroadcastMsg = null;
		private string waveAddress = null;
		private HttpListener m_WebServer;
		private const int MaxUsers = 50;
		private string protoVersion = "100";
		private string[] AuthCodes;
		private string logData;

		public struct userData
		{
			public string userName;
			public string Password;
			public bool NoControl;
		}

		private userData[] userDB;

		public networkserver()
		{
			InitializeComponent();
		}

		private void HTTPRequestReceived(HttpListenerContext e)
		{

			try
			{

				string fileName = e.Request.Url.AbsolutePath;
				// Dim xx() As String = e.Request.QueryString.AllKeys
				e.Response.ContentEncoding = System.Text.Encoding.UTF8;
				// Handle HTTP Request in this Procedure
				string sResponse = "(null)";
				bool noReturn = false;


				// All the freq jump variable
				double dblFreq;
				string toneMode;
				string modulation;
				string strBuff;
				bool isLoginRequest = false;
				Console.WriteLine(fileName);


				switch (fileName ?? "")
				{
					case "/display":
						sResponse = PreProcessData();
						break;
					case "/command":
						noReturn = true;
						break;

					case "/":
					case "/Index.htm":
					case "Default.htm":
						sResponse = "No access";
						break;
					case "/login": // Other Urls

						sResponse = Conversions.ToString(processLogin(e.Request.QueryString[0].ToString() + "," + e.Request.RemoteEndPoint.Address.ToString()));
						break;
					default:
						sResponse = "Unknown request";
						break;
				}
				// Console.WriteLine(xx.ToString)
				int intVal;

				// Process any incoming requests
				if (e.Request.QueryString.Count == 1 & !isLoginRequest)
				{
					// Console.WriteLine(e.Request.QueryString.Keys.Item(0).ToString)
					if (e.Request.QueryString[0] == "CLEARMSG")
					{
						sBroadcastMsg = null;
						waveAddress = null;
					}
					else if (e.Request.QueryString.Keys[0] == "VOL")
					{
						intVal = (int)Math.Round(Conversion.Val(e.Request.QueryString[0]));
						if (My.MyProject.Forms.frmCtlSetup.BaseStation(ref Module1.strMDL) == false)
						{
							intVal = (int)Math.Round(intVal / 2d);
						}
						Module1.strUserCMD = "VOL," + intVal.ToString();
					}
					else if (e.Request.QueryString.Keys[0] == "SQL")
					{
						intVal = (int)Math.Round(Conversion.Val(e.Request.QueryString[0]));
						if (My.MyProject.Forms.frmCtlSetup.BaseStation(ref Module1.strMDL) == false)
						{
							intVal = (int)Math.Round(intVal / 1.26d);
						}
						Module1.strUserCMD = "SQL," + intVal.ToString();
					}

					else if (e.Request.QueryString[0] == "SERIAL")
					{
						if (My.MyProject.Forms.Form1.msc.IsOpen)
						{
							My.MyProject.Forms.frmCtlSetup.StopCOMMS();
						}
						else
						{
							My.MyProject.Forms.frmCtlSetup.StartCOMMS();
						}
						noReturn = true;
					}

					else if (e.Request.QueryString.Keys[0] == "PUSH")
					{
						Module1.strUserCMD = e.Request.QueryString[0];
						Console.WriteLine(Module1.strUserCMD);
					}

					else if (e.Request.QueryString.Keys[0] == "JUMPFREQ")
					{
						object[] CommandArray;
						CommandArray = Strings.Split(e.Request.QueryString[0], ",", -1, CompareMethod.Text);

						Module1.strUserCMD = e.Request.QueryString[0];
						Console.WriteLine(Module1.strUserCMD);
						dblFreq = Conversion.Val(CommandArray[0]);
						modulation = Conversions.ToString(CommandArray[1]);
						toneMode = Conversions.ToString(CommandArray[2]);

						if (My.MyProject.Forms.frmCtlSetup.IsXTScanner(Module1.ScannerModel) == false)
						{
							strBuff = "QSH," + dblFreq.ToString() + ",AUTO," + modulation + ",0,2,0,";
							strBuff += toneMode + ",,";
							Module1.strUserCMD = strBuff;
						}
						else
						{
							Module1.strUserCMD = "QSH," + dblFreq.ToString() + ",," + modulation + ",0,2,,";
							Module1.strUserCMD += toneMode + ",,,,,,";
						}


					}

				}

				// Dim QueryString As String = e.Request.QueryString("q") ' IF Any QueryString Supplied
				byte[] arrBytes;
				var SmallResponse = new byte[1];
				SmallResponse[0] = (byte)Strings.AscW(" ");
				if (noReturn)
				{
					arrBytes = SmallResponse;
					e.Response.Close();
					return;
				}
				else
				{
					arrBytes = System.Text.Encoding.ASCII.GetBytes(sResponse);
				}
				e.Response.ContentLength64 = arrBytes.Length;
				e.Response.OutputStream.Write(arrBytes, 0, arrBytes.Length);
				e.Response.OutputStream.Flush();
				e.Response.Close();
			}
			catch (Exception ex)
			{
				Console.WriteLine("networkserver:HTTPRequestReceived:" + ex.Message);
			}
		}

		public string PreProcessData()
		{
			// Gets everything cleaned up from str display and returns it


			var strBuff = default(string);
			var iosDisplay = new string[Module1.SafeUBound(Module1.strDisplay) + 1];
			double frequency;
			int x;
			try
			{
				var loopTo = Module1.SafeUBound(Module1.strDisplay);
				for (x = 0; x <= loopTo; x++)
					iosDisplay[x] = Module1.strDisplay[x];

				int intCtl1, intCtl, intCnt;

				bool blnTGID;

				for (intCtl = 0; intCtl <= 5; intCtl++)
				{
					if (Module1.strDisplay[32] == "1" & intCtl == 1 & Strings.InStr(Module1.strDisplay[1], "PRI") == 0) // global pri mode on
					{
						iosDisplay[1] = iosDisplay[1] + "PRI ";
					}
					if (intCtl == 4 & Module1.strDisplay[30] == "1") // channel pri mode
					{
						iosDisplay[4] = iosDisplay[4] + " PRI";
					}
					if (intCtl < 3)
					{
						strBuff = "";
					}
				}
				intCnt = Conversions.ToInteger(Module1.strDisplay[49]);

				strBuff = Module1.strRxSta[1];

				if (Strings.InStr(strBuff, ".") != 0)
				{
					blnTGID = false;
				}
				else
				{
					blnTGID = true;
				}

				if (blnTGID == false)
				{

					if (Conversion.Val(strBuff) > 1200d)
					{

						strBuff = (Conversion.Val(strBuff) / 10000d).ToString();
					}

					if (Conversion.Val(strBuff) > 0d & Conversion.Val(strBuff) < 1d)
					{

						strBuff = (Conversion.Val(strBuff) * 10000d).ToString();
					}
					frequency = Conversion.Val(strBuff);

					strBuff = frequency.ToString("###0.0000");

					iosDisplay[6] = strBuff;
				}

				else if (!string.IsNullOrEmpty(strBuff))
				{
					iosDisplay[6] = "ID: " + strBuff;
				}
				else
				{
					// iosDisplay(6) = ""
				}
				// setup squelch
				Module1.strDisplay[38] = Conversion.Val(Module1.strDisplay[38]).ToString();

				iosDisplay[38] = Conversion.Val(Module1.strDisplay[38]).ToString("#0.0") + " V";
				// Function
				if (Module1.strDisplay[28] == "1")
				{
					if (!ReferenceEquals(iosDisplay[8], "FUNC"))
					{
						iosDisplay[8] = "FUNC";
					}
				}

				else
				{
					iosDisplay[8] = "";
				}

				// Negative delay
				strBuff = null;
				var loopTo1 = Module1.SafeUBound(iosDisplay);
				for (x = 0; x <= loopTo1; x++)
					strBuff += iosDisplay[x] + ",";
				// Add more stuff, like the broadcast message, file to download and play
				strBuff += sBroadcastMsg + "," + waveAddress;
			}

			catch (Exception ex)
			{

				if (Module1.blnDebug)
				{
					MessageBox.Show("networkserver:PreProcessData:" + ex.Message);
				}

			}
			return strBuff;
		}

		public bool StartWebServer()
		{
			if (!HttpListener.IsSupported)
			{
				MessageBox.Show("Operating System does not Support HTTP Server Registration.");
				return false;
			}

			cmdStopServer.Enabled = true;
			string portNum, targetPrefix;
			portNum = Conversion.Str(Conversion.Val(Strings.Trim(txtPort.Text)));
			if (Conversion.Val(portNum) < 1d | Conversion.Val(portNum) > 65535d)
			{
				Interaction.MsgBox("Invalid port number. Must be between 1 and 65535 and be a whole number.", MsgBoxStyle.Critical, "Cannot start");
				return default;
			}
			if (Conversion.Val(portNum) != Conversion.Int(Conversion.Val(portNum)))
			{
				Interaction.MsgBox("Invalid port number. Must be a whole number.", MsgBoxStyle.Critical, "Cannot start");
				return default;
			}
			AppDomain.CurrentDomain.SetPrincipalPolicy(PrincipalPolicy.WindowsPrincipal);
			// Dim adminPerm As New PrincipalPermission(SecurityAction.Demand, "BUILTIN\Administrators")
			// adminPerm.Demand()
			m_WebServer = new HttpListener();
			m_WebServer.Prefixes.Clear();
			m_WebServer.AuthenticationSchemes = AuthenticationSchemes.Anonymous;

			portNum = Strings.Trim(portNum);

			targetPrefix = "http://*:" + portNum + "/";
			log("Server started");
			Console.WriteLine("networkserver: listening on " + targetPrefix);
			m_WebServer.Prefixes.Add(targetPrefix);

			if (m_WebServer.Prefixes.Count == 0)
			{
				MessageBox.Show("Could not Bind to Port, Possibly Used by other Application.");
				return false;
			}

			try
			{
				m_WebServer.Start();
			}
			catch (Exception ex)
			{
				log("Error starting server: " + ex.Message);
				log("Confirm FreeSCAN is running with administrator permissions and try again.");
				cmdStopServer.Enabled = false;
				return false;
			}
			cmdStartServer.Enabled = false;
			DumpIP();
			IAsyncResult ir;
			ir = m_WebServer.BeginGetContext(HTTPListenerContextAvailable, m_WebServer);
			return true;
		}

		public void log(string logText)
		{
			string line = Conversions.ToString(DateTime.Now) + " " + logText + Constants.vbCrLf;

			logData += line;
		}

		private void HTTPListenerContextAvailable(IAsyncResult ar)
		{
			HttpListenerContext context;
			try
			{
				context = m_WebServer.EndGetContext(ar);
				m_WebServer.BeginGetContext(HTTPListenerContextAvailable, m_WebServer);

				context.Response.SendChunked = false;

				// context.Response.AddHeader("Cache-Control", "no-cache")

				HTTPRequestReceived(context);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error: HTTPListenerContextAvailable:" + ex.Message);
				log("Server error: " + ex.Message);
				// MessageBox.Show("HTTP Listener ContestAvailable/networkserver.vb:" & ex.Message)
			}
		}

		public void stopWebServer()
		{
			if (!(m_WebServer == null))
			{
				try
				{
					m_WebServer.Stop();
					m_WebServer = null;
					log("Shutting down webserver");
				}
				catch (Exception ex)
				{
					log("Server shut down error - " + ex.Message);
					Console.WriteLine("stopWebServer: " + ex.Message);
				}
			}
			cmdStopServer.Enabled = false;
			cmdStartServer.Enabled = true;
		}

		public object processLogin(string AuthInfo)
		{
			// 'Generates login tokens
			// verify the protocol version is compatible
			// It is up to the client to authenticate itself
			Console.WriteLine("Process login start with " + AuthInfo);

			userData userInfo;
			string[] rawData = Strings.Split(AuthInfo, ",", -1);
			string clientVersion;
			if (Module1.SafeUBound(rawData) != 3)
			{
				return "LOGONBAD";
			}
			string user = rawData[0];
			string Pass = rawData[1];
			string userSource = rawData[3];
			log("User '" + user + "' attempting to log in from " + userSource);
			clientVersion = rawData[2];
			if ((clientVersion ?? "") != (protoVersion ?? ""))
			{
				log("User client not compatible version, rejecting");
				return "BADVER";
			}
			// verify the user name exists
			log("Open mode, login OK");
			if (btnAnyUser.Checked)
				return "LOGONOK";


			int i;
			var loopTo = Module1.SafeUBound(userDB);
			for (i = 0; i <= loopTo; i++)
			{
				userInfo = userDB[i];
				if (Strings.StrComp(userInfo.userName, user, CompareMethod.Text) == 0)
				{
					if (Strings.StrComp(userInfo.Password, Pass, CompareMethod.Text) == 0)
					{
						log("User " + user + " logged in successfully");
						return "LOGONOK";
					}
				}
			}
			Console.WriteLine("Login failed no auth");
			return "LOGONBAD";
		}

		private void DumpIP()
		{
			log("Local host name:" + Dns.GetHostName());
			foreach (IPAddress ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList)
				log("Listening on:" + ip.ToString());
		}


		private void Form1_Load(object sender, EventArgs e)
		{
			LoadUserLogonData();
			DisplayUserDB();
			string OpMode = Interaction.GetSetting("FreeSCAN", "Settings", "SecureMode", "0");
			if (OpMode == "0") // 
			{
				btnAnyUser.Checked = true;
			}
			else
			{
				RadioButton2.Checked = true;
			}
		}

		private void cmdStartServer_Click(object sender, EventArgs e)
		{

			StartWebServer();

		}

		private void cmdStopServer_Click(object sender, EventArgs e)
		{
			stopWebServer();
		}

		private void cmdBroadcastMsg_Click(object sender, EventArgs e)
		{
			sBroadcastMsg = txtLog.Text;

		}

		private void Userlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
		{

		}
		public void AddUser(ref userData Userinfo)
		{
			// Adds a user to the db
			int newSize;
			if (userDB == null)
			{
				userDB = new userData[1];
				newSize = 0;
			}
			else
			{
				newSize = userDB.GetUpperBound(0) + 1;
				Array.Resize(ref userDB, newSize + 1);
			}
			userDB[newSize] = Userinfo;
			// LoadUserLogonData()
			DisplayUserDB();
		}
		public object MakeUser(ref string Username, ref string Password, string NoWrite)
		{
			userData newUser;
			newUser.userName = Username;
			newUser.Password = Password;
			if (NoWrite == "1")
			{
				newUser.NoControl = true;
			}
			else
			{
				newUser.NoControl = false;
			}
			return newUser;
		}
		public void SaveUserLogonData()
		{

			string dbPath = My.MyProject.Computer.FileSystem.SpecialDirectories.CurrentUserApplicationData;
			dbPath += "users.txt";
			var fileContents = default(string);
			string delimit = "!@!@!@!";
			userData userInfo;
			int i;
			try
			{

				if (Module1.SafeUBound(userDB) >= 0)
				{
					var loopTo = Information.UBound(userDB);
					for (i = 0; i <= loopTo; i++)
					{
						userInfo = userDB[i];
						fileContents += userInfo.userName + delimit + userInfo.Password + delimit + userInfo.NoControl + Constants.vbCrLf;
					}
				}

				My.MyProject.Computer.FileSystem.WriteAllText(dbPath, fileContents, false);
			}
			catch (Exception ex)
			{
				Console.WriteLine("Error saving user data " + ex.Message);
			}

		}
		public void LoadUserLogonData()
		{
			// '


			string dbPath = My.MyProject.Computer.FileSystem.SpecialDirectories.CurrentUserApplicationData;
			dbPath += "users.txt";
			string[] currentRow;
			userData userInfo;
			try
			{
				if (Module1.FileExists(ref dbPath))
				{
					using (var myReader = new Microsoft.VisualBasic.FileIO.TextFieldParser(dbPath))
					{
						myReader.TextFieldType = Microsoft.VisualBasic.FileIO.FieldType.Delimited;
						myReader.SetDelimiters("!@!@!@!");

						while (!myReader.EndOfData)
						{
							currentRow = myReader.ReadFields();
							if (Module1.SafeUBound(currentRow) == 2)
							{
								userInfo = (userData)MakeUser(ref currentRow[0], ref currentRow[1], currentRow[2]);
								AddUser(ref userInfo);
							}

						}
					}
				}
			}

			catch (Exception ex)
			{
				Console.WriteLine("Error loading user data " + ex.Message);
			}

		}
		public void DisplayUserDB()
		{
			lstUsers.Items.Clear();
			if (userDB == null)
			{
				GBUserInfo.Enabled = false;
				return;
			}
			int Cnt = userDB.GetUpperBound(0);
			int Row;
			var loopTo = Cnt;
			for (Row = 0; Row <= loopTo; Row++)
				lstUsers.Items.Add(userDB[Row].userName);
		}

		private void Userlist_CellEndEdit(object sender, DataGridViewCellEventArgs e)
		{
			SaveUserLogonData();
		}

		public object Encrypt(object clrtxt)
		{
			// Encrypts passwords using ROT13 encryption
			if (Strings.Len(clrtxt) == 0)
			{
				return null;
			}

			int Pos = 0;
			string enctxt = default, buffer;
			var loopTo = Strings.Len(clrtxt) - 1;
			for (Pos = 0; Pos <= loopTo; Pos++)
			{
				buffer = Mod996.OldMid(Conversions.ToString(clrtxt), Pos, 1);
				buffer = Conversions.ToString(Strings.Chr(Strings.Asc(buffer) + 13));
				enctxt += buffer;
			}
			return enctxt;

		}
		public object Decrypt(object enctxt)
		{
			// Decrypts passwords using ROT13 encryption
			if (Strings.Len(enctxt) == 0)
			{
				return null;
			}

			int Pos = 0;
			string clrtxt = default, buffer;
			var loopTo = Strings.Len(enctxt) - 1;
			for (Pos = 0; Pos <= loopTo; Pos++)
			{
				buffer = Mod996.OldMid(Conversions.ToString(enctxt), Pos, 1);
				buffer = Conversions.ToString(Strings.Chr(Conversions.ToInteger(Operators.SubtractObject(Asc(enctxt), 13))));
				clrtxt += buffer;
			}
			return clrtxt;
		}

		private void cmdAddNewUser_Click(object sender, EventArgs e)
		{
			// 'Adds a new user to the system
			userData newUser;
			int userCnt;
			if (userDB == null)
			{
				userCnt = 0;
			}
			else
			{
				userCnt = userDB.GetUpperBound(0);
				userCnt += 1;
			}

			newUser.userName = "User" + userCnt;
			newUser.Password = "";
			newUser.NoControl = false;
			AddUser(ref newUser);
			DisplayUserDB();
			lstUsers.SelectedIndex = userCnt;
			SaveUserLogonData();
		}

		private void lstUsers_SelectedIndexChanged(object sender, EventArgs e)
		{
			// 'A different selection has been made in the list box, update display
			object selIdx = lstUsers.SelectedIndex;
			if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(selIdx, -1, false)))
			{
				GBUserInfo.Enabled = false;
				txtUsername.Text = null;
				txtPassword.Text = null;
				return;
			}
			if (Conversions.ToBoolean(Operators.ConditionalCompareObjectGreater(selIdx, userDB.GetUpperBound(0), false)))
			{
				Console.WriteLine("networkserver.vb:lstuser_selindexchange:selection exceeds userdb bounds");
				return;
			}
			txtUsername.Text = userDB[Conversions.ToInteger(selIdx)].userName;
			txtPassword.Text = userDB[Conversions.ToInteger(selIdx)].Password;
			chkNoWrite.Checked = userDB[Conversions.ToInteger(selIdx)].NoControl;
			GBUserInfo.Enabled = true;
		}

		private void txtPassword_TextChanged(object sender, EventArgs e)
		{

		}

		private void cmdSaveUserInfo_Click(object sender, EventArgs e)
		{
			// 'Saves user info into current db

			object selIdx = lstUsers.SelectedIndex;
			if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(selIdx, -1, false)))
			{
				Console.WriteLine("Cannot save - nothing selected.");
				return;

			}
			if (userDB == null)
			{
				Console.WriteLine("Cannot save - no entries in user db");
				return;
			}
			if (Conversions.ToBoolean(Operators.ConditionalCompareObjectGreater(selIdx, userDB.GetUpperBound(0), false)))
			{
				Console.WriteLine("Cannot save - user array exceeds userdb");
				return;
			}

			if (txtUsername.TextLength == 0)
			{
				Interaction.MsgBox("Please enter a username.", MsgBoxStyle.Exclamation, "Cannot save");
				return;
			}
			// Do some input checking over here!!!!!!!!!!!!!!
			if (txtUsername.TextLength < 2 | txtUsername.TextLength > 16)
			{
				MessageBox.Show("Username is too or too short.");
				return;
			}
			if (txtPassword.TextLength < 2 | txtPassword.TextLength > 16)
			{
				MessageBox.Show("Password is too or too short.");
				return;
			}
			if (Strings.InStr(txtUsername.Text, ",") > 0 | Strings.InStr(txtPassword.Text, ",") > 0)
			{
				MessageBox.Show("Username and passwords should not contain commas or other special characters.");
				return;
			}

			userDB[Conversions.ToInteger(selIdx)].userName = txtUsername.Text;
			userDB[Conversions.ToInteger(selIdx)].Password = txtPassword.Text;
			userDB[Conversions.ToInteger(selIdx)].NoControl = chkNoWrite.Checked;
			DisplayUserDB();
			lstUsers.SelectedIndex = Conversions.ToInteger(selIdx);
			SaveUserLogonData();
		}

		private void cmdDelUser_Click(object sender, EventArgs e)
		{
			// 'Deletes the selected (l)user
			int NukeIDX;
			object selIdx = lstUsers.SelectedIndex;
			if (Conversions.ToBoolean(Operators.ConditionalCompareObjectEqual(selIdx, -1, false)))
			{
				Console.WriteLine("Cannot delete - nothing selected.");
				return;

			}
			if (userDB == null)
			{
				Console.WriteLine("Cannot delete - no entries in user db");
				return;
			}
			if (Conversions.ToBoolean(Operators.ConditionalCompareObjectGreater(selIdx, userDB.GetUpperBound(0), false)))
			{
				Console.WriteLine("Cannot delete - user array exceeds userdb");
				return;
			}
			MsgBoxResult response;
			response = Interaction.MsgBox("Are you sure you want to delete the user " + userDB[Conversions.ToInteger(selIdx)].userName + "?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Question), "Delete user?");
			if (response == MsgBoxResult.No)
			{
				return;
			}
			NukeIDX = Conversions.ToInteger(selIdx);
			// is there only one record? then delete array and quit
			int userCnt = userDB.GetUpperBound(0);
			if (userCnt == 0)
			{
				userDB = null;
				DisplayUserDB();
				return;
			}
			// otherwise delete specific record
			var newData = new userData[userCnt];
			int newIdx = 0;
			var loopTo = userDB.GetUpperBound(0);
			for (selIdx = 0; selIdx <= loopTo; selIdx++)
			{
				if (Conversions.ToBoolean(Operators.ConditionalCompareObjectNotEqual(selIdx, NukeIDX, false)))
				{
					newData[newIdx] = userDB[Conversions.ToInteger(selIdx)];
					newIdx += 1;
				}
			}
			userDB = null;
			userDB = (userData[])newData.Clone();
			DisplayUserDB();
		}

		private void timerTxt_Tick(object sender, EventArgs e)
		{
			if (!(logData == null))
			{
				txtLog.AppendText(logData);
				logData = null;
			}

		}

		private void btnAnyUser_CheckedChanged(object sender, EventArgs e)
		{
			Interaction.SaveSetting("FreeSCAN", "Settings", "SecureMode", "0");
		}

		private void RadioButton2_CheckedChanged(object sender, EventArgs e)
		{
			Interaction.SaveSetting("FreeSCAN", "Settings", "SecureMode", "1");
		}

		private void Button1_Click(object sender, EventArgs e)
		{
			string ShellCode, strSite;
			strSite = "https://itunes.apple.com/WebObjects/MZStore.woa/wa/viewSoftware?id=844590973&mt=8";

			string arglpOperation = "open";
			string arglpParameters = "";
			string arglpDirectory = "";
			string arglpOperation1 = "open";
			string arglpParameters1 = "";
			string arglpDirectory1 = "";
			ShellCode = Module1.ShellExecute(Handle.ToInt32(), ref arglpOperation1, ref strSite, ref arglpParameters1, ref arglpDirectory1, (short)1).ToString();

			WindowState = FormWindowState.Minimized;
		}

		private void Button2_Click(object sender, EventArgs e)
		{
			string ShellCode, strSite;
			strSite = "https://www.sixspotsoftware.com";

			string arglpOperation = "open";
			string arglpParameters = "";
			string arglpDirectory = "";
			string arglpOperation1 = "open";
			string arglpParameters1 = "";
			string arglpDirectory1 = "";
			ShellCode = Module1.ShellExecute(Handle.ToInt32(), ref arglpOperation1, ref strSite, ref arglpParameters1, ref arglpDirectory1, (short)1).ToString();

			WindowState = FormWindowState.Minimized;
		}
	}
}