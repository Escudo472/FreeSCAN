using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmRRTrn : Form
	{
		private string[,] strCountry = new string[301, 4]; // 0=coid,  1=full name, 2=country code
		private string[,] strProvince = new string[101, 5]; // 0=stid, 1=prov name, 2=state_code
		private string[,] strCounty = new string[401, 5]; // 0=county ctid, 1=name, 2=type, 0=normal 1=independentent
		private string[,] strCntAgency = new string[201, 6]; // 0=sid 1=name 2=type 3=flavour 4=full name
		private string strFleetMap;
		private float lngSec; // one second for timer
		private int strTime;
		private bool blnBusy;
		private string TrnSite; // entire contents of trunked system
		private string[] strSystem = new string[51]; // basic system paramters
		private string[,] strvarSite = new string[2, 30]; // 0=desc/name 1=lat   2=long 3=range 4=mod, 5=groupid, 6=original index,7=1 for splinter, 2=rebanded, 8=notes, 10+=bandplans
		private string[,] strGroup = new string[2, 5]; // 0=lat,1=lon,2=range,3=name, 4=cid
		private string[,] strFreq = new string[2, 5]; // site num,freq,reserve
		private string[,] strBandPlan = new string[11, 3];
		private bool HybridSys;
		private string[,] strPrAgency = new string[2, 6]; // 0=sid, 1=name, 2=flavour, 3=voice, 4=lastupdated, 5=type.
		private int intSysID; // system id of new system created
		private int intDownloadSystemID;
		private FreeSCAN.RRWsdl WebServ = new FreeSCAN.RRWsdl();
		private object ActiveServ;
		private ToolStripMenuItem[] H1Menu = new ToolStripMenuItem[6];

		public frmRRTrn()
		{
			ActiveServ = WebServ;
			InitializeComponent();
		}
		public bool SetSysType(int intType, int intFlavor, int intVoice)
		{
			bool SetSysTypeRet = default;
			// Sets the system and site type, based on type and flavour from RR
			SetSysTypeRet = false;
			HybridSys = false;
			bool DispCaution = false;
			if (Module1.blnDebug)
			{
				Console.WriteLine("Type " + intType + "Flavour " + intFlavor);
			}
			switch (intType) // system type
							 // motorola
			{
				case 1:
					switch (intFlavor) // type 1
					{
						case 1:
							strSystem[1] = 2.ToString();
							strSystem[2] = 7.ToString(); // type 2 standard
							break;
						case 2:
							strSystem[1] = 3.ToString();
							strSystem[2] = 1.ToString(); // type 2i hybrid standard
							break;
						case 3:
							strSystem[1] = 2.ToString(); // now handled as a type 2 system??
							strSystem[2] = 7.ToString();
							HybridSys = true; // hybrids get custom zereod fleetmaps
							SetSysTypeRet = true; // type 2 smartzone STANDARD 'vhf uhf, i think
							break;
						case 4:
							strSystem[1] = 3.ToString();
							strSystem[2] = 1.ToString(); // type 2 analog, sometimes MP25 but sVoice picks that up
							break;
						case 5:
							strSystem[1] = "3";
							strSystem[2] = "1"; // motorola(P25)
							break;
						case 20:
							strSystem[1] = 3.ToString();
							strSystem[2] = 6.ToString(); // type II VOC standard?
							break;
						case 23:
							strSystem[1] = 3.ToString();
							strSystem[2] = 1.ToString(); // type 2 smartnet SPLINTER, mabye not?
							break;
						case 24:
							strSystem[1] = 3.ToString();
							strSystem[2] = 1.ToString(); // type 2 smartzone omnlink =STANDARD
							break;
						default:
							strSystem[1] = 3.ToString();
							strSystem[2] = 1.ToString();
							break;
					} // edacs

					break;
				case 2:
					switch (intFlavor) // edacs standard/wide
					{
						case 6:
							strSystem[1] = 4.ToString();
							strSystem[2] = 10.ToString(); // standard w/esk???
							break;
						case 7:
							strSystem[1] = 4.ToString();
							strSystem[2] = 10.ToString(); // edacs networked/narrow
							break;
						case 8:
							strSystem[1] = 4.ToString();
							strSystem[2] = 10.ToString(); // edacs stan net w/esk (wide)
							break;
						case 9:
							strSystem[1] = 4.ToString();
							strSystem[2] = 10.ToString(); // edacs narrow"
							break;
						case 10:
							strSystem[1] = 4.ToString();
							strSystem[2] = 9.ToString(); // edacs narrow
							break;
						case 11:
							strSystem[1] = 4.ToString();
							strSystem[2] = 9.ToString(); // edacs scat
							break;
						case 22:
							strSystem[1] = 4.ToString();
							strSystem[2] = 11.ToString(); // edacs standard
							break;
						default:
							strSystem[1] = 4.ToString();
							strSystem[2] = 10.ToString();
							break;
					} // ltr

					break;
				case 3:
					// only one type available, dont care about flavour
					strSystem[1] = 6.ToString();
					strSystem[2] = 12.ToString();
					if (intFlavor != 12)
					{
						DispCaution = true;
					} // p25?

					break;
				case 8:
					// set type to motorola type II
					strSystem[1] = 3.ToString();
					strSystem[2] = 6.ToString();
					// intflavor = 30 means Phase 2
					if (intFlavor == 30)
					{
						DispCaution = true;
						// set site type to mot P25
					} // motorola

					break;
				default:
					// set sys type to M82S
					strSystem[1] = 3.ToString();
					strSystem[2] = 1.ToString();
					DispCaution = true;
					break;
			}
			lblCaution.Visible = DispCaution;
			return SetSysTypeRet;
		}
		public void initForm()
		{
			int cnt;

			// gets the form ready
			cmbCountry.Items.Clear();
			cmbProvince.Items.Clear();
			cmbCounty.Items.Clear();

			cmbTrnSys.Items.Clear();
			cmbCountry.Enabled = false;
			cmbProvince.Enabled = false;
			cmbCounty.Enabled = false;
			H1Menu[0] = H1;
			H1Menu[1] = H2;
			H1Menu[2] = H3;
			H1Menu[3] = H4;
			H1Menu[4] = H5;
			cmbTrnSys.Enabled = false; // 
			lstSite.Items.Clear();
			lstGroup.Items.Clear();
			// grdTGID.Rows.
			txtSysName.Text = "";
			Array.Clear(strCountry, 0, strCountry.Length);
			Array.Clear(strProvince, 0, strProvince.Length);
			Array.Clear(strCounty, 0, strCounty.Length);
			Array.Clear(strCntAgency, 0, strCntAgency.Length);
			TrnSite = "";
			strvarSite = null;
			strGroup = null;
			UpdateCount();
			cmdImport.Enabled = false;
			// recall username and password
			cnt = Conversions.ToInteger(Interaction.GetSetting("FreeSCAN", "Settings", "Saveinfo", "0"));
			if (cnt == Conversions.ToDouble("0"))
			{
				txtpassword.Text = "";
				chkSavepw.CheckState = CheckState.Unchecked;
			}
			else
			{
				txtUserName.Text = Interaction.GetSetting("FreeSCAN", "Settings", "UserName", "");
				txtpassword.Text = Interaction.GetSetting("FreeSCAN", "Settings", "UserPW", "");
				chkSavepw.CheckState = CheckState.Checked;
			}

		}
		public void UpdateCount()
		{
			// draws counts for each category
			_lblCnt_0.Text = "";
			_lblCnt_1.Text = "";
			_lblCnt_2.Text = "";
			lblNumSys.Text = "";
			{
				var withBlock = cmbCountry;
				if (withBlock.Items.Count > 0)
				{
					_lblCnt_0.Text = "[" + withBlock.Items.Count + "]";
				}
				else
				{
					_lblCnt_0.Text = "";
				}
			}
			{
				var withBlock1 = cmbProvince;
				if (withBlock1.Items.Count > 0)
				{
					_lblCnt_1.Text = "[" + withBlock1.Items.Count + "]";
				}
				else
				{
					_lblCnt_1.Text = "";
				}
			}
			{
				var withBlock2 = cmbCounty;
				if (withBlock2.Items.Count > 0)
				{
					_lblCnt_2.Text = "[" + withBlock2.Items.Count + "]";
				}
				else
				{
					_lblCnt_2.Text = "";
				}
			}
			{
				var withBlock3 = cmbTrnSys;
				if (withBlock3.Items.Count > 0)
				{
					lblNumSys.Text = "[" + withBlock3.Items.Count + "]";
				}
				else
				{
					lblNumSys.Text = "";
				}
			}
			if (cmbTrnSys.SelectedIndex == -1)
			{
				lblCaution.Visible = false;
				lblGrpSel.Text = null;
				lblSiteSel.Text = null;
			}

		}
		public int CountString(ref string strMain, ref string strSrch)
		{
			int CountStringRet = default;
			// returns how often a string occurs in another string
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 9212


							Input:
							On Error Resume Next

							 */
			int lngCnt = default, lngPos, lngNewPos;
			var blnEnd = default(bool);
			lngPos = 1;

			while (blnEnd != true)
			{


				lngNewPos = Strings.InStr(lngPos, strMain, strSrch);
				if (lngNewPos == 0)
				{
					blnEnd = true;
				}
				else
				{
					lngPos = lngNewPos + 1;
					lngCnt = lngCnt + 1;
				}
			}

			CountStringRet = lngCnt;
			return CountStringRet;
		}


		private void chkSavepw_CheckStateChanged(object eventSender, EventArgs eventArgs)
		{
			switch (chkSavepw.CheckState)
			{
				case 0:
					Interaction.SaveSetting("FreeSCAN", "Settings", "SaveInfo", 0.ToString());
					Interaction.SaveSetting("FreeSCAN", "Settings", "UserName", "");
					Interaction.SaveSetting("FreeSCAN", "Settings", "UserPW", "");
					break;
				case (CheckState)1:
					Interaction.SaveSetting("FreeSCAN", "Settings", "SaveInfo", 1.ToString());
					break;
			}
		}


		private void cmbTrnSys_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			cmdImport.Enabled = false;
			lblLastUpdate.Visible = false;
			string SysName;
			int DashPos;
			{
				var withBlock = cmbTrnSys;
				if (withBlock.SelectedIndex > -1)
				{
					string argstrGroupType = "sid";
					DownloadSys(ref argstrGroupType, ref strPrAgency[withBlock.SelectedIndex, 0]);
				}
				long localMakePositive() { long argintPos = cmbTrnSys.SelectedIndex; var ret = Module1.MakePositive(ref argintPos); cmbTrnSys.SelectedIndex = (int)argintPos; return ret; }

				SysName = strPrAgency[(int)localMakePositive(), 1];
				DashPos = Strings.InStr(SysName, "[");
				if (DashPos != 0)
				{
					SysName = Strings.Left(SysName, DashPos - 1);
				}
				if (chkCompress.CheckState == 0)
				{
					int argChopMode = 0;
					txtSysName.Text = Module1.MakeItKosherSilent(ref SysName, ref argChopMode);
				}
				else
				{
					txtSysName.Text = Module1.Kompressor(ref SysName);
				}

				long localMakePositive2() { long argintPos1 = cmbTrnSys.SelectedIndex; var ret = Module1.MakePositive(ref argintPos1); cmbTrnSys.SelectedIndex = (int)argintPos1; return ret; }

				if (!string.IsNullOrEmpty(strPrAgency[(int)localMakePositive2(), 4]))
				{
					long localMakePositive1() { long argintPos2 = cmbTrnSys.SelectedIndex; var ret = Module1.MakePositive(ref argintPos2); cmbTrnSys.SelectedIndex = (int)argintPos2; return ret; }

					lblLastUpdate.Text = "Last Updated: " + strPrAgency[(int)localMakePositive1(), 4];
					lblLastUpdate.Visible = true;
				}
				else
				{
					lblLastUpdate.Visible = false;
				}
			}

		}


		private void cmbCountry_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{

			int intNumStid, intResponse, intCnt;
			int intSL;
			// check for valid logon information
			FreeSCAN.CountryInfo CInfo;
			if (CheckValid() == 0)
				return;
			if (blnBusy == true)
				return;
			if (cmbCountry.SelectedIndex == -1)
				return;
			intSL = (int)Math.Round(Conversion.Val(strCountry[cmbCountry.SelectedIndex, 0]));
			// attempt to grab the list of provinces
			cmbProvince.Items.Clear();
			cmbCounty.Items.Clear();

			cmbTrnSys.Items.Clear();
			lstSite.Items.Clear();
			lstGroup.Items.Clear();
			cmbProvince.Enabled = false;
			cmbCounty.Enabled = false;
			cmdImport.Enabled = false;
			cmbTrnSys.Enabled = false;


			Disp("Downloading country list...");
			// assuming that all worked, load everything into the state variable
			try
			{
				Disp("Getting list of states...");
				CInfo = (FreeSCAN.CountryInfo)((dynamic)ActiveServ).getCountryInfo(intSL, Module1.varAuthInfo);
				Disp("");
			}
			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}
			Array.Clear(strProvince, 0, strProvince.Length);

			intNumStid = Module1.SafeUBound(CInfo.stateList);
			if (intNumStid == -1)
			{
				intResponse = (int)Interaction.MsgBox("Invalid data returned from RadioReference. Verify you have entered the correct username & password and that your internet connection is available.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical));
				cmbCountry.ResetText();
				return;
			}


			if (intNumStid > 300)
				intNumStid = 300;
			var loopTo = intNumStid;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
			{
				// Dump data from the strNet variable into the country variable
				strProvince[intCnt, 0] = CInfo.stateList[intCnt].stid.ToString(); // state stid
				strProvince[intCnt, 1] = CInfo.stateList[intCnt].stateName;  // state name
				strProvince[intCnt, 2] = CInfo.stateList[intCnt].stateCode; // state code
				cmbProvince.Items.Add(My.MyProject.Forms.lblSiteNote.NoNull(strProvince[intCnt, 1]));
			}
			UpdateCount();
			cmbProvince.Enabled = true;
			Disp("");
		}


		private void cmbCounty_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			// do two things
			// load up all county agencies
			// load up all county groups
			int intNumStid, intCnt;

			int intSL;
			FreeSCAN.CountyInfo strCountyInfo;
			FreeSCAN.TrsListDef[] strAgencyList;

			if (blnBusy == true)
				return;
			// check for valid logon information
			int i;
			int intParam;
			var best_value = new string[11];
			var best_j = default(int);
			int j;

			if (CheckValid() == 0)
				return;
			if (cmbCounty.SelectedIndex == -1)
				return;
			intSL = (int)Math.Round(Conversion.Val(strCounty[cmbCounty.SelectedIndex, 0]));
			cmdImport.Enabled = false;
			// attempt to grab the list of counties and province-wide agencies
			cmbTrnSys.Items.Clear();
			lstSite.Items.Clear();
			lstGroup.Items.Clear();
			cmbTrnSys.Enabled = false;
			// Grab all the counties first

			// assuming that all worked, load everything into the county variable

			Array.Clear(strCntAgency, 0, strCntAgency.Length);
			try
			{
				strCountyInfo = (FreeSCAN.CountyInfo)((dynamic)ActiveServ).getCountyInfo(intSL, Module1.varAuthInfo);
			}
			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}
			strAgencyList = strCountyInfo.trsList;

			if (strAgencyList is Array == true)
			{
				intNumStid = Information.UBound(strAgencyList);
			}
			else
			{
				intNumStid = -1;
			}
			strPrAgency = new string[intNumStid + 1 + 1, 8];
			// assuming that all worked, load everything into the county variable

			Array.Clear(strPrAgency, 0, strPrAgency.Length);
			var loopTo = intNumStid;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
			{
				// Dump data from the strNet variable into the country variable
				strPrAgency[intCnt, 0] = strAgencyList[intCnt].sid.ToString(); // sid
				strPrAgency[intCnt, 2] = strAgencyList[intCnt].sFlavor.ToString();
				strPrAgency[intCnt, 3] = strAgencyList[intCnt].sVoice.ToString();
				strPrAgency[intCnt, 4] = Conversions.ToString(strAgencyList[intCnt].lastUpdated);
				strPrAgency[intCnt, 5] = strAgencyList[intCnt].sType.ToString();
				string localFindSysDesc() { int argintType = (int)Math.Round(Conversion.Val(strPrAgency[intCnt, 5])); int argintFlav = (int)Math.Round(Conversion.Val(strPrAgency[intCnt, 2])); var ret = FindSysDesc(ref argintType, ref argintFlav); return ret; }

				strPrAgency[intCnt, 1] = strAgencyList[intCnt].sName + " [" + localFindSysDesc() + "]"; // name
			}

			// sort the list
			var loopTo1 = intNumStid - 1;
			for (i = 0; i <= loopTo1; i++)
			{
				for (intParam = 0; intParam <= 5; intParam++)
				{
					best_value[intParam] = strPrAgency[i, intParam];
					best_j = i;
				}
				var loopTo2 = intNumStid - 2;
				for (j = i + 1; j <= loopTo2; j++)
				{

					if (Operators.CompareString(Strings.UCase(strPrAgency[j, 1]), Strings.UCase(best_value[1]), false) < 0)
					{
						for (intParam = 0; intParam <= 5; intParam++)

							best_value[intParam] = strPrAgency[j, intParam];
						best_j = j;
					}
				}
				for (intParam = 0; intParam <= 5; intParam++)
				{
					strPrAgency[best_j, intParam] = strPrAgency[i, intParam];
					strPrAgency[i, intParam] = best_value[intParam];
				}
			}
			var loopTo3 = intNumStid;
			for (intCnt = 0; intCnt <= loopTo3; intCnt++)
				cmbTrnSys.Items.Add(My.MyProject.Forms.lblSiteNote.NoNull(strPrAgency[intCnt, 1]));
			cmbTrnSys.Enabled = true;
			UpdateCount();
			Disp("");
		}
		public string GetParam(string a, string b, string d, string c)
		{
			string GetParamRet = default;
			GetParamRet = null;
			return GetParamRet;
		}
		public string FindSysDesc(ref int intType, ref int intFlav)
		{
			string FindSysDescRet = default;
			string strDesc;
			strDesc = "Unknown";

			// takes a RR trunk system type number and returns a description
			switch (intType) // motorola
			{
				case 1:
					switch (intFlav)
					{
						case 1:
							strDesc = "Mot Type I";
							break;
						case 3:
							strDesc = "Mot Type IIi Hybrid";
							break;
						default:
							strDesc = "Mot Type II";
							break;
					}

					break;
				case 2:
					switch (intFlav)
					{
						case 6:
							strDesc = "EDACS Wide";
							break;
						case 7:
							strDesc = "EDACS Wide";
							break;
						case 8:
							strDesc = "EDACS Wide";
							break;
						case 9:
							strDesc = "EDACS Wide";
							break;
						case 10:
							strDesc = "EDACS Narrow";
							break;
						default:
							strDesc = "EDACS Narrow";
							break;
					}

					break;
				case 3:
					strDesc = "LTR";
					break;
				case 4:
					strDesc = "MPT-1327";
					break;
				case 5:
					strDesc = "TETRA";
					break;
				case 6:
					strDesc = "Midland CMS";
					break;
				case 7:
					strDesc = "OpenSky";
					break;
				case 8:
					strDesc = "APCO P25";
					if (intFlav == 30)
					{
						strDesc = "APCO P25 Phase 2 (Untrackable)";
					}

					break;
				case 9:
					strDesc = "iDEN";
					break;
				case 90:
					strDesc = "Other";
					break;
				case 10:
					strDesc = "SmarTrunk";
					break;
				default:
					strDesc = "Unknown";
					break;
			}

			FindSysDescRet = strDesc;
			return FindSysDescRet;
		}
		public void SortAgencyArray(ref int intNumStid)
		{
			if (Module1.blnDebug == false)
				;
			// Sorts the entire TGID group array by group
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 20892


							Input:
							On Error Resume Next

							 */
			int j, i, intParam, best_j = default;
			var best_value = new string[6];


			var loopTo = intNumStid - 1;
			for (i = 0; i <= loopTo; i++)
			{
				for (intParam = 0; intParam <= 5; intParam++)
				{

					best_value[intParam] = strCntAgency[i, intParam];
					best_j = i;
				}

				var loopTo1 = intNumStid - 2;
				for (j = i + 1; j <= loopTo1; j++)
				{

					if (Operators.CompareString(Strings.UCase(strCntAgency[j, 1]), Strings.UCase(best_value[1]), false) < 0)
					{
						for (intParam = 0; intParam <= 5; intParam++)

							best_value[intParam] = strCntAgency[j, intParam];
						best_j = j;
					}
				}
				for (intParam = 0; intParam <= 5; intParam++)
				{
					strCntAgency[best_j, intParam] = strCntAgency[i, intParam];

					strCntAgency[i, intParam] = best_value[intParam];
				}
			}




		}
		public void SortSiteArray()
		{

			if (Module1.blnDebug == false)
				;
			// Sorts the entire TGID group array by group
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 22022


							Input:
							On Error Resume Next

							 */
			int j, i, intParam, best_j = default;
			var best_value = new string[30];
			int intNumStid;
			intNumStid = (int)Math.Round(Conversion.Val(strvarSite[0, 0]));

			var loopTo = intNumStid;
			for (i = 1; i <= loopTo; i++)
			{
				for (intParam = 0; intParam <= 29; intParam++)
				{

					best_value[intParam] = strvarSite[i, intParam];
					best_j = i;
				}
				var loopTo1 = intNumStid;
				for (j = i + 1; j <= loopTo1; j++)
				{

					if (Operators.CompareString(Strings.UCase(strvarSite[j, 0]), Strings.UCase(best_value[0]), false) < 0)
					{
						for (intParam = 0; intParam <= 29; intParam++)

							best_value[intParam] = strvarSite[j, intParam];
						best_j = j;
					}
				}
				for (intParam = 0; intParam <= 29; intParam++)
				{
					strvarSite[best_j, intParam] = strvarSite[i, intParam];
					strvarSite[i, intParam] = best_value[intParam];
				}
			}
		}


		private void cmbProvince_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{

			int intNumStid = default, intResponse, intCnt;

			// check for valid logon information
			int intSL;
			int intCountyCnt;
			int j, i, intParam, best_j = default;
			var best_value = new string[6];
			FreeSCAN.StateInfo strStateInfo;
			FreeSCAN.County[] strCountyList;
			FreeSCAN.TrsListDef[] strAgencyList;
			if (CheckValid() == 0)
				return;
			if (cmbProvince.SelectedIndex == -1)
				return;
			if (blnBusy == true)
				return;
			intSL = (int)Math.Round(Conversion.Val(strProvince[cmbProvince.SelectedIndex, 0]));
			// attempt to grab the list of counties and province-wide agencies
			cmbCounty.Items.Clear();

			cmbTrnSys.Items.Clear();
			lstSite.Items.Clear();
			lstGroup.Items.Clear();
			cmbCounty.Enabled = false;
			cmdImport.Enabled = false;
			cmbTrnSys.Enabled = false;
			// Grab all the counties first
			Disp("Downloading information...");
			try
			{

				strStateInfo = (FreeSCAN.StateInfo)((dynamic)ActiveServ).getStateInfo(intSL, Module1.varAuthInfo);
				strCountyList = strStateInfo.countyList;
				intCountyCnt = Information.UBound(strCountyList);
			}

			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}

			if (intCountyCnt == -1)
			{
				intResponse = (int)Interaction.MsgBox("Cannot connect to RadioReference. Verify you have entered the correct username & password and that your internet connection is available.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical));
				return;
			}
			// assuming that all worked, load everything into the county variable

			Array.Clear(strCounty, 0, strCounty.Length);
			long localMakePositive() { long argintPos3 = intCountyCnt; var ret = Module1.MakePositive(ref argintPos3); intCountyCnt = (int)argintPos3; return ret; }

			strCounty = new string[(int)(localMakePositive() + 1L + 1), 5];
			var loopTo = intCountyCnt;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
			{
				strCounty[intCnt, 0] = strCountyList[intCnt].ctid.ToString(); // ctid
				strCounty[intCnt, 1] = strCountyList[intCnt].countyName; // name
				strCounty[intCnt, 2] = strCountyList[intCnt].countyHeader; // header??
			}

			// sort the county
			var loopTo1 = intCountyCnt - 1;
			for (i = 0; i <= loopTo1; i++)
			{
				for (intParam = 0; intParam <= 4; intParam++)
				{

					best_value[intParam] = strCounty[i, intParam];
					best_j = i;
				}
				var loopTo2 = intNumStid - 2;
				for (j = i + 1; j <= loopTo2; j++)
				{
					if (Operators.CompareString(Strings.UCase(strCounty[j, 1]), Strings.UCase(best_value[1]), false) < 0)
					{
						for (intParam = 0; intParam <= 4; intParam++)
							best_value[intParam] = strCounty[j, intParam];
						best_j = j;
					}
				}
				for (intParam = 0; intParam <= 4; intParam++)
				{
					strCounty[best_j, intParam] = strCounty[i, intParam];
					strCounty[i, intParam] = best_value[intParam];
				}
			}
			var loopTo3 = intCountyCnt;
			for (intCnt = 0; intCnt <= loopTo3; intCnt++)
				cmbCounty.Items.Add(My.MyProject.Forms.lblSiteNote.NoNull(strCounty[intCnt, 1]));

			cmbCounty.Enabled = true;
			UpdateCount();
			// ************************Next grab the province-wide trunk systems
			strAgencyList = strStateInfo.trsList;
			if (strAgencyList is Array == true)
			{
				intNumStid = Information.UBound(strAgencyList);
			}
			else
			{
				intNumStid = -1;
			}
			strPrAgency = new string[intNumStid + 1 + 1, 8];
			// assuming that all worked, load everything into the county variable

			Array.Clear(strPrAgency, 0, strPrAgency.Length);
			var loopTo4 = intNumStid;
			for (intCnt = 0; intCnt <= loopTo4; intCnt++)
			{
				// Dump data from the strNet variable into the country variable
				strPrAgency[intCnt, 0] = strAgencyList[intCnt].sid.ToString(); // sid
				strPrAgency[intCnt, 2] = strAgencyList[intCnt].sFlavor.ToString();
				strPrAgency[intCnt, 3] = strAgencyList[intCnt].sVoice.ToString();
				strPrAgency[intCnt, 4] = Conversions.ToString(strAgencyList[intCnt].lastUpdated);
				strPrAgency[intCnt, 5] = strAgencyList[intCnt].sType.ToString();
				string localFindSysDesc() { int argintType1 = (int)Math.Round(Conversion.Val(strPrAgency[intCnt, 5])); int argintFlav1 = (int)Math.Round(Conversion.Val(strPrAgency[intCnt, 2])); var ret = FindSysDesc(ref argintType1, ref argintFlav1); return ret; }

				strPrAgency[intCnt, 1] = strAgencyList[intCnt].sName + " [" + localFindSysDesc() + "]"; // name
			}

			// sort the list
			var loopTo5 = intNumStid - 1;
			for (i = 0; i <= loopTo5; i++)
			{
				for (intParam = 0; intParam <= 5; intParam++)
				{
					best_value[intParam] = strPrAgency[i, intParam];
					best_j = i;
				}
				var loopTo6 = intNumStid - 2;
				for (j = i + 1; j <= loopTo6; j++)
				{
					if (Operators.CompareString(Strings.UCase(strPrAgency[j, 1]), Strings.UCase(best_value[1]), false) < 0)
					{
						for (intParam = 0; intParam <= 5; intParam++)
							best_value[intParam] = strPrAgency[j, intParam];
						best_j = j;
					}
				}
				for (intParam = 0; intParam <= 5; intParam++)
				{
					strPrAgency[best_j, intParam] = strPrAgency[i, intParam];
					strPrAgency[i, intParam] = best_value[intParam];
				}
			}
			var loopTo7 = intNumStid;
			for (intCnt = 0; intCnt <= loopTo7; intCnt++)
				cmbTrnSys.Items.Add(My.MyProject.Forms.lblSiteNote.NoNull(strPrAgency[intCnt, 1]));
			cmbTrnSys.Enabled = true;
			UpdateCount();
			Disp("");

		}


		private void cmdCanada_Click(object eventSender, EventArgs eventArgs)
		{
			if (cmbCountry.Items.Count > 2)
				cmbCountry.SelectedIndex = 37;

		}

		private void cmdConnect_Click(object eventSender, EventArgs eventArgs)
		{
			ActiveServ = WebServ;
			int intNumCoid, intCnt;
			string strBuff;
			// check for valid logon information
			FreeSCAN.Country[] strCountryList;
			Module1.varAuthInfo.username = (string)null;
			Module1.varAuthInfo.password = (string)null;
			if (CheckValid() == 0)
				return;
			// save info to registry
			if ((int)chkSavepw.CheckState == 1)
			{
				Interaction.SaveSetting("FreeSCAN", "Settings", "UserName", txtUserName.Text);
				Interaction.SaveSetting("FreeSCAN", "Settings", "UserPW", txtpassword.Text);
			}
			else
			{
				Interaction.SaveSetting("FreeSCAN", "Settings", "UserName", "");
				Interaction.SaveSetting("FreeSCAN", "Settings", "UserPW", "");
			}
			// attempt to grab the list of countries

			cmbCountry.Items.Clear();
			cmbProvince.Items.Clear();
			cmbCounty.Items.Clear();

			cmbTrnSys.Items.Clear();
			cmbCountry.Enabled = false;
			cmbProvince.Enabled = false;
			cmbCounty.Enabled = false;

			cmbTrnSys.Enabled = false;
			Disp("Connecting...");
			// assuming that all worked, load everything into the country variable
			Module1.varAuthInfo.username = txtUserName.Text;
			Module1.varAuthInfo.password = txtpassword.Text;
			Module1.varAuthInfo.version = "9"; // change this to 8 eventually but will need extensive testing
			Module1.varAuthInfo.style = "RPC";
			Module1.varAuthInfo.appKey = ""; // Apply for an API key and put it here
			try
			{
				strBuff = Conversions.ToString(((dynamic)ActiveServ).getUserData(Module1.varAuthInfo).subExpireDate);
			}
			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}
			if (Information.IsDate(strBuff) == false)
			{
			}
			// MsgBox("Subscription appears to be invalid or expired. Check your RR account and try again.")
			// Exit Sub
			// Disp("Subscription appears to be expired or invalid.")
			else
			{
				Disp("Subscription expires on " + strBuff);

			}
			Array.Clear(strCountry, 0, strCountry.Length);
			Array.Clear(strCountry, 0, strCountry.Length);

			try
			{
				strCountryList = (FreeSCAN.Country[])((dynamic)ActiveServ).getCountryList;
			}

			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}
			intNumCoid = Information.UBound(strCountryList);

			if (intNumCoid > 400)
				intNumCoid = 300;
			var loopTo = intNumCoid;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
			{
				// Dump data from the strNet variable into the country variable
				strCountry[intCnt, 0] = strCountryList[intCnt].coid.ToString(); // coid
				strCountry[intCnt, 1] = strCountryList[intCnt].countryName; // name
				strCountry[intCnt, 2] = strCountryList[intCnt].countryCode; // country code
				cmbCountry.Items.Add(My.MyProject.Forms.lblSiteNote.NoNull(strCountry[intCnt, 1]));
			}
			UpdateCount();
			cmbCountry.Enabled = true;
			if (intCnt > 1)
			{
				if (Module1.UseCdnBias) // use canadian bias
				{
					cmbCountry.SelectedIndex = Module1.RRCANIndex;
				}
				else
				{
					cmbCountry.SelectedIndex = Module1.RRUSAIndex;
				}
			}
			Disp("");
			cmbCountry.Enabled = true;
			if (lstTag.Items.Count == 0 | Module1.blnDebug)
			{
				PopulateTagList();
			}
		}
		public void Disp(string strMsg)
		{
			// displays a text onthe bottom to inform the user

			ToolStripStatusLabel1.Text = strMsg;
			// displays a text onthe bottom to inform the user
			string LogTxt;
			LogTxt = Strings.Format(DateTime.Now, "T");
			LogTxt += " " + strMsg + Constants.vbCrLf;
			if (!string.IsNullOrEmpty(strMsg))
			{
				txtLog.AppendText(LogTxt);
			}
			My.MyProject.Application.DoEvents();

		}
		public int CheckValid()
		{
			int CheckValidRet = default;
			// check to see if the login info is valid

			CheckValidRet = 1; // valid state
							   // get out of here if we are just importing from cd
			if (Module1.varAuthInfo.username == "user" & Module1.varAuthInfo.password == "password")
			{
				return CheckValidRet;
			}
			int intRes;


			if (string.IsNullOrEmpty(txtUserName.Text))
			{

				CheckValidRet = 0;
				intRes = (int)Interaction.MsgBox("Please enter a user name.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Exclamation));
			}
			else if (string.IsNullOrEmpty(txtpassword.Text))
			{

				CheckValidRet = 0;
				intRes = (int)Interaction.MsgBox("Please enter a valid password", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Exclamation));
			}

			return CheckValidRet;

		}


		public void DownloadSys(ref string strGroupType, ref string strID)
		{
			// retrieves sites & TGID groups from a specific system
			// sid=trunked system        Dim strNet As String
			int intCnt;
			int intCnt1;
			int intSite;
			var intFreq = default(int);
			string strBuff1;
			var dblCtlChn = new double[1001];
			int intBP;
			bool blnZeroMap;
			int intNumGroup;
			// check for valid logon information
			FreeSCAN.TrsSite[] varSiteList;
			FreeSCAN.TalkgroupCat[] varTGCat;
			FreeSCAN.Trs varSiteBandPlan;
			FreeSCAN.Trs varSysInfo;
			int LastReband = -1;
			if (CheckValid() == 0)
				return;
			// attempt to grab the list of countries
			lstSite.Items.Clear();
			lstGroup.Items.Clear();
			strGroup = null;
			strvarSite = null;
			intDownloadSystemID = (int)Math.Round(Conversion.Val(strID));
			Array.Clear(strBandPlan, 0, strBandPlan.Length);
			TrnSite = "";
			strFleetMap = "";
			if (string.IsNullOrEmpty(strID))
			{
				Interaction.MsgBox("FreeSCAN cannot download information on this system.");
				return;
			}
			try
			{
				Disp("Downloading site list...");
				varSiteList = (FreeSCAN.TrsSite[])((dynamic)ActiveServ).getTrsSites(intDownloadSystemID, Module1.varAuthInfo);
				Disp("");
			}
			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}
			if (varSiteList is Array == false)
			{
				Interaction.MsgBox("No sites are available for this system.");
				return;
			}
			// setup system type
			try
			{

				varSysInfo = (FreeSCAN.Trs)((dynamic)ActiveServ).getTrsDetails(intDownloadSystemID, Module1.varAuthInfo);

				blnZeroMap = this.SetSysType(varSysInfo.sType, varSysInfo.sFlavor, default(int));
				// Begin downloading site information
				if (varSiteList is Array == false) // no sites present
				{
					intSite = -1;
				}
				else
				{
					intSite = Information.UBound(varSiteList);
				}
			}

			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}
			strvarSite = new string[intSite + 2 + 1, 30];
			strFreq = new string[4001, 5];
			var loopTo = intSite;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
			{
				strvarSite[intCnt + 1, 0] = varSiteList[intCnt].siteDescr; // name
				strvarSite[intCnt + 1, 8] = varSiteList[intCnt].siteNotes; // site notes
																		   // BANDPLAN INFO GOES HERE
				if (string.IsNullOrEmpty(strvarSite[intCnt + 1, 0]))
				{
					strvarSite[intCnt + 1, 0] = "Site " + intCnt;
				}
				strvarSite[intCnt + 1, 1] = GPS.StripDMSDOT(GPS.DecToDMS((float)varSiteList[intCnt].lat, true)); // latitude
				strvarSite[intCnt + 1, 2] = GPS.StripDMSDOT(GPS.DecToDMS((float)varSiteList[intCnt].lon, false)); // longtitude
				strvarSite[intCnt + 1, 3] = GPS.MakeItKosherGPSRange(varSiteList[intCnt].range.ToString()); // range
				strvarSite[intCnt + 1, 4] = varSiteList[intCnt].siteModulation;

				strvarSite[intCnt + 1, 5] = Module1.CreateGroupID();
				strvarSite[intCnt + 1, 6] = intCnt.ToString(); // original index,m to remain intact after sorting

				// Bandplan, NEW for version 6
				if (varSiteList[intCnt].bandplan is Array == true)
				{
					intBP = 10;
					var loopTo1 = Information.UBound(varSiteList[intCnt].bandplan);
					for (intCnt1 = 0; intCnt1 <= loopTo1; intCnt1++)
					{
						string arginputfreq = varSiteList[intCnt].bandplan[intCnt1].@base;
						strvarSite[intCnt + 1, intBP] = Module1.MakeItKosherFreqSilent(ref arginputfreq);
						varSiteList[intCnt].bandplan[intCnt1].@base = arginputfreq; // base
						strvarSite[intCnt + 1, intBP + 1] = Conversion.Val(varSiteList[intCnt].bandplan[intCnt1].offset).ToString(); // offset
						strvarSite[intCnt + 1, intBP + 2] = varSiteList[intCnt].bandplan[intCnt1].spacing; // spacing/step
						intBP += 3;
					}
				}
				if (varSiteList[intCnt].splinter != default(int) | varSiteList[intCnt].rebanded != default(int))
				{
					intCnt = intCnt;
				}
				if ((double)varSiteList[intCnt].rebanded == Conversions.ToDouble("1"))
				{
					strvarSite[intCnt + 1, 7] = "2"; // set site to rebanded
					LastReband = intCnt;
				}
				else if ((double)varSiteList[intCnt].splinter == Conversions.ToDouble("1"))
				{
					strvarSite[intCnt + 1, 7] = "1"; // set site to splinter mode
				}
				else
				{
					strvarSite[intCnt + 1, 7] = "0";
				}  // neither
			}
			if (intSite >= 0)
			{
				try
				{
					Disp("Downloading trunk radio information...");
					varSiteBandPlan = (FreeSCAN.Trs)((dynamic)ActiveServ).getTrsDetails(intDownloadSystemID, Module1.varAuthInfo);
					Disp("");
				}
				catch (Exception ex)
				{
					Mod996.RRException(ex.Message);
					return;
				}
				intBP = 0;
				intCnt = varSiteBandPlan.sVoice;

				if (varSiteBandPlan.bandplan is Array == true)
				{
					var loopTo2 = Information.UBound(varSiteBandPlan.bandplan);
					for (intCnt1 = 0; intCnt1 <= loopTo2; intCnt1++)
					{
						string arginputfreq1 = varSiteBandPlan.bandplan[intCnt1].@base;
						strBandPlan[intBP, 0] = Module1.MakeItKosherFreqSilent(ref arginputfreq1);
						varSiteBandPlan.bandplan[intCnt1].@base = arginputfreq1; // base
						strBandPlan[intBP, 1] = Conversion.Val(varSiteBandPlan.bandplan[intCnt1].offset).ToString(); // offset
						strBandPlan[intBP, 2] = varSiteBandPlan.bandplan[intCnt1].spacing; // spacing/step
						intBP = intBP + 1;
					}
				}
				else if (LastReband != -1) // if there is a rebanded system, and no band plan is available, use a default one
				{
					strBandPlan[0, 0] = "REBAND";
				}
				// ************ FLEET MAP IF TYPE I
				if (strSystem[1] == "2" & !HybridSys)
				{
					strBuff1 = null;
					try
					{
						{
							var withBlock = varSiteBandPlan.fleetmap;
							strBuff1 = this.ConvFleetMap(withBlock.b0);
							strBuff1 += this.ConvFleetMap(withBlock.b1);
							strBuff1 += this.ConvFleetMap(withBlock.b2);
							strBuff1 += this.ConvFleetMap(withBlock.b3);
							strBuff1 += this.ConvFleetMap(withBlock.b4);
							strBuff1 += this.ConvFleetMap(withBlock.b5);
							strBuff1 += this.ConvFleetMap(withBlock.b6);
							strBuff1 += this.ConvFleetMap(withBlock.b7);
						}
						strFleetMap = strBuff1;
					}
					catch
					{
						strFleetMap = null;
						strBuff1 = ((int)Interaction.MsgBox("Fleetmap information is not available for this system. As a result, the scanner may not be able to track it properly.", MsgBoxStyle.Exclamation)).ToString();
					}
				}
				else if (strSystem[1] == "2" & HybridSys)
				{
					strFleetMap = "00000000";
				}
			}



			// **************************Download TGID groups
			try
			{
				Disp("Downloading talk group information...");
				varTGCat = (FreeSCAN.TalkgroupCat[])((dynamic)ActiveServ).getTrsTalkgroupCats(intDownloadSystemID, Module1.varAuthInfo);
				Disp("");
			}
			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}
			if (varTGCat is Array == true)
			{
				intNumGroup = Information.UBound(varTGCat);
				strGroup = new string[intNumGroup + 1, 5];
				var loopTo3 = intNumGroup;
				for (intCnt = 0; intCnt <= loopTo3; intCnt++)
				{
					strGroup[intCnt, 0] = GPS.StripDMSDOT(GPS.DecToDMS((float)varTGCat[intCnt].lat, true));
					strGroup[intCnt, 1] = GPS.StripDMSDOT(GPS.DecToDMS((float)varTGCat[intCnt].lon, false));
					strGroup[intCnt, 2] = GPS.MakeItKosherGPSRange(varTGCat[intCnt].range.ToString());
					strGroup[intCnt, 3] = varTGCat[intCnt].tgCname;
					strGroup[intCnt, 4] = varTGCat[intCnt].tgCid.ToString();

				}

			}


			strvarSite[0, 0] = (intSite + 1).ToString();
			strFreq[0, 0] = (intFreq + 1).ToString();
			// strGroup(0, 0) = CStr(intMaxTGID + 1)
			SortGroupArray();
			SortSiteArray();
			ListDownloads();


		}

		public void SortGroupArray()
		{
			if (Module1.blnDebug == false)
				;
			// Sorts the entire TGID group array by group
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 44778


							Input:
							On Error Resume Next

							 */
			int j, intBuff, i, intParam, best_j = default;
			var best_value = new string[5];
			if (strGroup is Array == false)
				return;
			if (Information.UBound(strGroup) < 2)
				return;

			var loopTo = Information.UBound(strGroup);
			for (i = 0; i <= loopTo; i++)
			{
				for (intParam = 0; intParam <= 4; intParam++)
				{
					best_value[intParam] = strGroup[i, intParam];
					best_j = i;
				}
				var loopTo1 = Information.UBound(strGroup) - 1;
				for (j = i + 1; j <= loopTo1; j++)
				{
					if (Operators.CompareString(Strings.UCase(strGroup[j, 3]), Strings.UCase(best_value[3]), false) < 0)
					{
						for (intParam = 0; intParam <= 4; intParam++)
							best_value[intParam] = strGroup[j, intParam];
						best_j = j;
					}
				}
				for (intParam = 0; intParam <= 4; intParam++)
				{
					strGroup[best_j, intParam] = strGroup[i, intParam];
					strGroup[i, intParam] = best_value[intParam];
				}
			}
		}
		public void ListDownloads()
		{
			// populates listboxes and tgid preview grid with available groups and sites
			int intCnt, intSite;
			string strBuff;
			int intGrpCnt;
			var strGrpName = new string[2001, 2];
			string SiteNote;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 46414


							Input:
							On Error Resume Next

							 */
			lstSite.Items.Clear();
			lstGroup.Items.Clear();

			// populate site list
			intCnt = (int)Math.Round(Conversion.Val(strvarSite[0, 0]));
			strBuff = "";
			if (intCnt == 0)
			{
			}
			// intCnt = MsgBox("No sites could be found in this system. Possible error?", MsgBoxStyle.OkOnly + MsgBoxStyle.Question)
			else
			{
				var loopTo = intCnt;
				for (intSite = 1; intSite <= loopTo; intSite++)
				{
					strBuff = strvarSite[intSite, 6];
					if (!string.IsNullOrEmpty(strvarSite[intSite, 8]))
					{
						SiteNote = "*";
					}
					else
					{
						SiteNote = null;
					}
					if (!string.IsNullOrEmpty(strvarSite[intSite, 0]))
					{
						lstSite.Items.Add(My.MyProject.Forms.lblSiteNote.NoNull(strvarSite[intSite, 0] + SiteNote));
					}
					else
					{
						lstSite.Items.Add("Unnamed Site" + SiteNote);
						strvarSite[intSite, 0] = "Unnamed Site";
					}
					lstSite.SetItemChecked(intSite - 1, true);
				}
			}
			lstSite_SelectedIndexChanged(null, null);
			// populate group list
			lstGroup.Items.Clear();
			if (strGroup is Array == true)
			{
				intGrpCnt = Information.UBound(strGroup);
				var loopTo1 = intGrpCnt;
				for (intCnt = 0; intCnt <= loopTo1; intCnt++)
				{
					if (!string.IsNullOrEmpty(strGroup[intCnt, 3]))
					{
						lstGroup.Items.Add(strGroup[intCnt, 3], true);
					}
					else
					{
						lstGroup.Items.Add("Unnamed Group", true);
					}
				}
			}
			lstGroup_SelectedIndexChanged1(lstSite, new EventArgs());
			cmdImport.Enabled = true;
		}


		public int RRToneLookUp(ref string strTone)
		{
			int RRToneLookUpRet = default;
			// gets an RR tone and returns a tone index for storage
			string strBuff;
			int intTone, cnt;
			intTone = 0;

			if (strTone == "CSQ")
			{

				RRToneLookUpRet = 0;
				return RRToneLookUpRet;
			}

			strBuff = Conversion.Val(strTone).ToString();



			if (Strings.InStr(strTone, "DPL") > 0)
			{
				for (cnt = 128; cnt <= 231; cnt++)
				{
					if (Strings.InStr(Module1.CTCSS[cnt], strBuff) != 0) // found the tone
					{
						intTone = cnt;
						cnt = 231;
					}
				}
			}
			else
			{
				for (cnt = 64; cnt <= 127; cnt++)
				{
					if (Strings.InStr(Module1.CTCSS[cnt], strBuff) != 0) // found the tone
					{
						intTone = cnt;
						cnt = 127;
					}
				}
			}

			RRToneLookUpRet = intTone;
			return RRToneLookUpRet;
		}

		public int RRModLookup(ref string strMod)
		{
			int RRModLookupRet = default;
			// gets an RR mod code and converts to a freesan mode index

			strMod = Conversion.Val(strMod).ToString();
			switch (strMod ?? "")
			{
				case "1": // fm

					RRModLookupRet = 1;
					break;
				case "3": // am

					RRModLookupRet = 3;
					break;
				case "4": // fmn

					RRModLookupRet = 2;
					break;
				default:

					RRModLookupRet = 0;
					break;
			}

			return RRModLookupRet;
		}




		public void CreateImportSys()
		{
			// creates a default system for importing groups

			My.MyProject.Forms.lblSiteNote.blnSkipGroup = true;

			intSysID = Module1.GetFreeSysNum();
			if (intSysID == -1)
			{

				return;
			}
			Module1.intCurrentSys = intSysID;
			int argSysType = Conversions.ToInteger("2");
			My.MyProject.Forms.lblSiteNote.MakeNewTrunkSystem(ref argSysType);
			My.MyProject.Forms.lblSiteNote.blnSkipGroup = false;

			string argstrItem = txtSysName.Text;
			Module1.varSite[intSysID, 0, 0, 1] = Module1.MakeItKosher(ref argstrItem);
		}




		private void H1_Click(object sender, EventArgs e)
		{
			RecallHist("0");
		}

		private void H2_Click(object sender, EventArgs e)
		{
			RecallHist("1");
		}

		private void H3_Click(object sender, EventArgs e)
		{
			RecallHist("2");
		}

		private void H4_Click(object sender, EventArgs e)
		{
			RecallHist("3");
		}

		private void H5_Click(object sender, EventArgs e)
		{
			RecallHist("4");
		}
		public void RecallHist(string strID)
		{
			// Loads an item references in history
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 51547


							Input:
							On Error Resume Next

							 */
			string strKey;
			string[] KeyArray;
			int x;
			strKey = Interaction.GetSetting("FreeSCAN", "Settings", "Key" + strID, "-1,-1,-1");
			if (cmbCountry.Items.Count == 0)
			{
				cmdConnect_Click(cmdConnect, new EventArgs());
			}
			KeyArray = Strings.Split(strKey, ",");
			if (KeyArray is Array)
			{
				if (Information.UBound(KeyArray) == 2)
				{
					if (cmbCountry.Items.Count >= Conversion.Val(KeyArray[0]))
					{
						cmbCountry.SelectedIndex = (int)Math.Round(Conversion.Val(KeyArray[0]));
					}
					if (cmbProvince.Items.Count >= Conversion.Val(KeyArray[1]))
					{
						cmbProvince.SelectedIndex = (int)Math.Round(Conversion.Val(KeyArray[1]));
					}
					if (cmbCounty.Items.Count >= Conversion.Val(KeyArray[2]))
					{
						cmbCounty.SelectedIndex = (int)Math.Round(Conversion.Val(KeyArray[2]));
					}
				}
			}

		}
		private void cmdJumpHome_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
			// retrieves home settings and applies them
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 53144


							Input:
							On Error Resume Next

							 */
			int intProv, intCntry, intCnty;
			intCntry = (int)Math.Round(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "HomeCountry", cmbCountry.SelectedIndex.ToString())));
			intProv = (int)Math.Round(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "HomeProvince", cmbProvince.SelectedIndex.ToString())));
			intCnty = (int)Math.Round(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "HomeCounty", cmbCounty.SelectedIndex.ToString())));
			if (cmbCountry.Items.Count == 0)
			{
				cmdConnect_Click(cmdConnect, new EventArgs());
			}
			if (cmbCountry.Items.Count >= intCntry)
			{
				cmbCountry.SelectedIndex = intCntry;
			}
			if (cmbProvince.Items.Count >= intProv)
			{
				cmbProvince.SelectedIndex = intProv;
			}
			if (cmbCounty.Items.Count >= intCnty)
			{
				cmbCounty.SelectedIndex = intCnty;
			}
		}

		private void cmdSaveHome_Click(object eventSender, EventArgs eventArgs)
		{
			// SAVES THE CURRENT location as the home location
			if (Module1.blnDebug == false)
				; // 
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 54626


							Input:
							On Error Resume Next '

							 */
			Interaction.SaveSetting("FreeSCAN", "Settings", "HomeCountry", cmbCountry.SelectedIndex.ToString());
			Interaction.SaveSetting("FreeSCAN", "Settings", "HomeProvince", cmbProvince.SelectedIndex.ToString());
			Interaction.SaveSetting("FreeSCAN", "Settings", "HomeCounty", cmbCounty.SelectedIndex.ToString());
			string xt;
			xt = "Home is where the heart is";
			xt = ((int)Interaction.MsgBox("Home location saved.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Information), "Settings Saved")).ToString();
		}

		private void cmdSignUp_Click(object eventSender, EventArgs eventArgs)
		{
			string ShellCode;
			string arglpOperation = "open";
			string arglpFile = "http://www.radioreference.com/apps/register/";
			string arglpParameters = "";
			string arglpDirectory = "";
			string arglpOperation1 = "open";
			string arglpFile1 = "http://www.radioreference.com/apps/register/";
			string arglpParameters1 = "";
			string arglpDirectory1 = "";
			ShellCode = Module1.ShellExecute(Handle.ToInt32(), ref arglpOperation1, ref arglpFile1, ref arglpParameters1, ref arglpDirectory1, (short)1).ToString();

			My.MyProject.Forms.frmRRCon.WindowState = FormWindowState.Minimized;

		}

		private void cmdSiteChkAll_Click(object eventSender, EventArgs eventArgs) // Handles cmdSiteChkAll.Click
		{

			int intitem;
			{
				var withBlock = lstSite;
				var loopTo = withBlock.Items.Count - 1;
				for (intitem = 0; intitem <= loopTo; intitem++)
					withBlock.SetItemChecked(intitem, true);
			}

		}

		private void cmdViewBrowse_Click(object eventSender, EventArgs eventArgs)
		{
			// loads the current select system in the browser
			int intSysID;
			string ShellCode, strSite;
			string SrcRoot;
			strSite = null;
			if (Module1.varAuthInfo.version == "3")
			{
				SrcRoot = "http://127.0.0.1:9000/";
			}
			else
			{
				SrcRoot = "http://www.radioreference.com/apps/db/";
			}
			if (cmbTrnSys.SelectedIndex >= 0) // province wide agency
			{
				intSysID = Conversions.ToInteger(strPrAgency[cmbTrnSys.SelectedIndex, 0]);

				if (intSysID < 1)
				{
					Interaction.MsgBox("Sorry, but no system is currently available for viewing.");
					return;
				}
				strSite = SrcRoot + "?sid=" + intSysID;
			}
			if (!string.IsNullOrEmpty(strSite))
			{
				string arglpOperation = "open";
				string arglpParameters = "";
				string arglpDirectory = "";
				string arglpOperation1 = "open";
				string arglpParameters1 = "";
				string arglpDirectory1 = "";
				ShellCode = Module1.ShellExecute(Handle.ToInt32(), ref arglpOperation1, ref strSite, ref arglpParameters1, ref arglpDirectory1, (short)1).ToString();
			}
		}

		private void frmRRTrn_Load(object eventSender, EventArgs eventArgs)
		{
			strFreq = new string[1, 1];
			strvarSite = new string[1, 1];
			strGroup = new string[1, 1];
			cmbQK.Items.Clear();
			int cnt;
			cmbQK.Items.Add(".");
			for (cnt = 0; cnt <= 99; cnt++)
				cmbQK.Items.Add(cnt.ToString());
			cmbQK.SelectedIndex = 0;
			LoadHistory();
		}



		private void cmdChkNone_Click(object sender, EventArgs e)
		{
			int intitem;
			{
				var withBlock = lstSite;
				var loopTo = withBlock.Items.Count - 1;
				for (intitem = 0; intitem <= loopTo; intitem++)
					withBlock.SetItemChecked(intitem, false);
			}
		}


		private void Button2_Click(object sender, EventArgs e)
		{
			int intitem;
			{
				var withBlock = lstGroup;
				var loopTo = withBlock.Items.Count - 1;
				for (intitem = 0; intitem <= loopTo; intitem++)
					withBlock.SetItemChecked(intitem, true);
			}
			lstGroup_SelectedIndexChanged1(null, null);
		}

		private void cmdGroupChkNone_Click(object sender, EventArgs e)
		{
			int intitem;
			{
				var withBlock = lstGroup;
				var loopTo = withBlock.Items.Count - 1;
				for (intitem = 0; intitem <= loopTo; intitem++)
					withBlock.SetItemChecked(intitem, false);
			}
			lstGroup_SelectedIndexChanged1(null, null);
		}

		private void cmdFindFree_Click(object sender, EventArgs e)
		{
			if (Module1.blnDebug == false)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 59225


							Input:
							On Error Resume Next

							 */
			cmbQK.Text = Module1.FindFreeQK().ToString();
		}

		private void lstGroup_SelectedIndexChanged1(object sender, EventArgs e)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 59531


							Input:
							On Error Resume Next

							 */
			int intCnt, intTGID, intNonSel;
			intCnt = lstGroup.CheckedItems.Count;
			lblGrpSel.Text = intCnt + " out of 20 (max) groups selected.";
			if (intCnt > 20)
			{
				lblGrpSel.ForeColor = Color.Red;
			}
			else
			{
				lblGrpSel.ForeColor = Color.Black;
			}
		}
		public string ConvFleetMap(string strBuff)
		{
			string ConvFleetMapRet = default;
			ConvFleetMapRet = "!00";
			if (strBuff == "2")
			{
				ConvFleetMapRet = "!00";
			}
			else if (strBuff == "O")
			{
				ConvFleetMapRet = "!14";
			}
			else if (Strings.Asc(strBuff) >= 65 & Strings.Asc(strBuff) <= 79)
			{
				ConvFleetMapRet = "!" + Strings.Format(Strings.Asc(strBuff) - 64, "00");
			}
			else if (strBuff == "Q")
			{
				ConvFleetMapRet = "!14";
			}

			return ConvFleetMapRet;
		}

		private void lstSite_MouseMove(object sender, MouseEventArgs e)
		{
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 60744


							Input:
							On Error Resume Next

							 */
			var MousePositionInClientCoords = lstSite.PointToClient(MousePosition);
			int indexUnderTheMouse = lstSite.IndexFromPoint(MousePositionInClientCoords);
			if (indexUnderTheMouse > -1)
			{
				Disp(strvarSite[indexUnderTheMouse + 1, 8]);


			}
		}

		private void lstSite_SelectedIndexChanged(object sender, EventArgs e)
		{
			lblSiteSel.Text = lstSite.CheckedItems.Count + " selected.";
		}

		private void ClearAllHistoryToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// Erases history
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 61668


							Input:
							On Error Resume Next

							 */
			int x;
			x = (int)Interaction.MsgBox("Are you sure you want to delete the history?", (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Question), "Delete history?");
			if (x == 6)
			{
				// erase all history
				for (x = 0; x <= 4; x++)
				{
					Interaction.SaveSetting("FreeSCAN", "Settings", "Hist" + x.ToString(), "");
					Interaction.SaveSetting("FreeSCAN", "Settings", "Key" + x.ToString(), "");
				}
				// Reload the history menu
				LoadHistory();
			}
		}
		public void LoadHistory()
		{
			// loads the recent file list
			var strBuff = new string[5];
			int intCnt;
			strBuff[0] = Interaction.GetSetting("FreeSCAN", "Settings", "Hist0", "");
			strBuff[1] = Interaction.GetSetting("FreeSCAN", "Settings", "Hist1", "");
			strBuff[2] = Interaction.GetSetting("FreeSCAN", "Settings", "Hist2", "");
			strBuff[3] = Interaction.GetSetting("FreeSCAN", "Settings", "Hist3", "");
			strBuff[4] = Interaction.GetSetting("FreeSCAN", "Settings", "Hist4", "");
			for (intCnt = 0; intCnt <= 4; intCnt++)
			{
				H1Menu[intCnt].Visible = false;
				if (!string.IsNullOrEmpty(strBuff[intCnt]))
				{
					H1Menu[intCnt].Text = "&" + (intCnt + 1) + "  " + strBuff[intCnt];
					H1Menu[intCnt].Visible = true;
				}
			}

		}
		public void PopulateTagList()
		{
			// This downloads the tag list, and saves to the registery and the lstTag
			// list box
			// Dim cnt As Integer
			FreeSCAN.tag[] TagList;
			int MaxTag;
			var TagCnt = default(int);
			string strbuff;

			blnBusy = true;
			do
			{
				try
				{
					if (Module1.varAuthInfo.version == "3")
					{
						break;
					}
					Disp("Downloading channel tag list...");
					TagList = (FreeSCAN.tag[])((dynamic)ActiveServ).getTag((object)null, Module1.varAuthInfo);
					if (TagList is Array)
					{
						TagCnt = Information.UBound(TagList);
						lstTag.Items.Clear();
						if (TagCnt != 0)
						{
							Module1.SkipTag = new string[TagCnt + 1, 4];
							strbuff = Interaction.GetSetting("FreeSCAN", "Settings", "SkipTag", null);
							var loopTo = TagCnt;
							for (MaxTag = 0; MaxTag <= loopTo; MaxTag++)
							{
								string argstrItem = TagList[MaxTag].tagDescr;
								int argChopMode = 2;
								Module1.SkipTag[MaxTag, 0] = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode);
								TagList[MaxTag].tagDescr = argstrItem;
								Module1.SkipTag[MaxTag, 2] = TagList[MaxTag].tagId.ToString();
								if (Strings.InStr(strbuff, "!" + Module1.SkipTag[MaxTag, 0] + "!", CompareMethod.Binary) != 0)
								{
									Module1.SkipTag[MaxTag, 1] = "1"; // Is  selected
								}
								else
								{
									Module1.SkipTag[MaxTag, 1] = "0";
								} // Is not selected
							}
						}
					}
				}
				catch (Exception ex)
				{
					Mod996.RRException(ex.Message);
					return;
				}
			}
			while (false);
			Disp("");
			// Sort the tag array
			SortSkipTagArray();

			// Next, select the ones we already skipped
			lstTag.Items.Clear();
			My.MyProject.Forms.frmRRCon.lstTag.Items.Clear();
			blnBusy = false;
			if (TagCnt == 0)
			{
				return;
			}
			var loopTo1 = TagCnt;
			for (MaxTag = 0; MaxTag <= loopTo1; MaxTag++)
			{
				lstTag.Items.Add(Module1.SkipTag[MaxTag, 0]);
				My.MyProject.Forms.frmRRCon.lstTag.Items.Add(Module1.SkipTag[MaxTag, 0]);
				if (Module1.SkipTag[MaxTag, 1] == "1")
				{
					lstTag.SetItemChecked(MaxTag, true);
					My.MyProject.Forms.frmRRCon.lstTag.SetItemChecked(MaxTag, true);
				}
			}

		}

		private void Button1_Click(object sender, EventArgs e)
		{
			var cnt = default(int);
			FreeSCAN.tag[] TagList;
			int MaxTag;
			string strbuff;
			// For cnt = 0 To 50
			TagList = (FreeSCAN.tag[])((dynamic)ActiveServ).getTag((object)null, Module1.varAuthInfo);
			strbuff = null;
			if (TagList is Array)
			{

				var loopTo = Information.UBound(TagList);
				for (MaxTag = 0; MaxTag <= loopTo; MaxTag++)
					strbuff += TagList[MaxTag].tagDescr;
				Disp(strbuff);

			}
			// Next cnt
			cnt = cnt;

		}
		public void SortSkipTagArray()
		{

			if (Module1.blnDebug == false)
				;
			// Sorts the entire TGID group array by group
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 66952


							Input:
							On Error Resume Next

							 */
			int j, i, intParam, best_j = default;
			var best_value = new string[4];
			int intNumStid;
			intNumStid = Information.UBound(Module1.SkipTag);

			var loopTo = intNumStid;
			for (i = 1; i <= loopTo; i++)
			{
				for (intParam = 0; intParam <= 3; intParam++)
				{
					best_value[intParam] = Module1.SkipTag[i, intParam];
					best_j = i;
				}
				var loopTo1 = intNumStid;
				for (j = i + 1; j <= loopTo1; j++)
				{

					if (Operators.CompareString(Strings.UCase(Module1.SkipTag[j, 0]), Strings.UCase(best_value[0]), false) < 0)
					{
						for (intParam = 0; intParam <= 3; intParam++)

							best_value[intParam] = Module1.SkipTag[j, intParam];
						best_j = j;
					}
				}
				for (intParam = 0; intParam <= 3; intParam++)
				{
					Module1.SkipTag[best_j, intParam] = Module1.SkipTag[i, intParam];
					Module1.SkipTag[i, intParam] = best_value[intParam];
				}
			}
		}

		// Private Sub lstTag_ItemCheck(ByVal sender As Object, ByVal e As System.Windows.Forms.ItemCheckEventArgs) Handles lstTag.ItemCheck

		// End Sub
		public void SaveSkipTagSelection()
		{
			// After the user makes a change to what tags they want to skip
			// save it to the registry
			// and update the SkipTag variable

			int Cnt;
			string sBuff;
			if (blnBusy)
				return;
			sBuff = " ";
			if (lstTag.Items.Count == 0)
			{
				return;
			}
			else
			{
				var loopTo = lstTag.Items.Count - 1;
				for (Cnt = 0; Cnt <= loopTo; Cnt++)
				{
					if (lstTag.GetItemCheckState(Cnt) == CheckState.Checked)
					{
						Module1.SkipTag[Cnt, 1] = "1";
						sBuff += "!" + Module1.SkipTag[Cnt, 0] + "!";
					}
					else
					{
						Module1.SkipTag[Cnt, 1] = "0";
					}
				}
			}
			Interaction.SaveSetting("FreeSCAN", "Settings", "SkipTag", sBuff);

		}

		private void lstTag_KeyUp(object sender, KeyEventArgs e)
		{
			SaveSkipTagSelection();
		}

		private void lstTag_MouseUp(object sender, MouseEventArgs e)
		{
			SaveSkipTagSelection();
		}

		private void lstTag_SelectedValueChanged(object sender, EventArgs e)
		{

		}
		public bool TagSkip(FreeSCAN.tag[] sTag)
		{
			bool TagSkipRet = default;
			// Checks the TAG information for a channel
			// Return true if this is a tag that the user doesn't want
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 70075


							Input:
							On Error Resume Next

							 */
			int cnt, TagCnt;
			TagSkipRet = false;
			if (sTag is Array == false)
				return TagSkipRet;
			var loopTo = Information.UBound(sTag);
			for (TagCnt = 0; TagCnt <= loopTo; TagCnt++)
			{
				var loopTo1 = Information.UBound(Module1.SkipTag);
				for (cnt = 0; cnt <= loopTo1; cnt++)
				{
					if (Conversions.ToDouble(Module1.SkipTag[cnt, 2]) == (double)sTag[TagCnt].tagId & Module1.SkipTag[cnt, 1] == "1")
					{
						TagSkipRet = true;
					}
				}
			}

			return TagSkipRet;
		}


		private void cmdImport_Click(object sender, EventArgs e)
		{
			// import frequencies into freescan

			cmdImport.Enabled = false;
			FreeSCAN.TrsSite[] varSiteList;
			var strBuff = new string[6];
			int intChan = default, intGrp, intSite;
			bool blnDone, blnMemFault = default;
			// Dim intTFreq, intMaxFreq As Integer
			int intTGIDGrp, intMaxObj, intTGIDcnt = default;
			// Dim blnMemFull As Boolean
			int intGrpCnt;
			var dblSampFreq = default(double);
			short intBP;
			int intRRIndex;
			int intNumFreq;
			int intCnt1, intFreq = default;
			FreeSCAN.Talkgroup[] varTGID;
			var intLastGrp = default(int);
			bool blnCtlChan;
			int intCtlCnt = 0;
			var dblCtlChn = new double[1001];
			int iSkipDigital, iSkipEnc, iSkipTag;
			iSkipDigital = 0;
			iSkipEnc = 0;
			iSkipTag = 0;
			Module1.intCurrentSys = 0;
			Module1.intCurrentGroup = 0;
			Module1.intCurrentChannel = 0;
			CreateImportSys();
			if (intSysID == -1)
				return;
			// insert code here for maximum memory
			// generate system
			if ((int)chkCompress.CheckState == 1)
			{
				string localKompressor() { string argstrInput = txtSysName.Text; var ret = Module1.Kompressor(ref argstrInput); return ret; }

				string argstrItem = localKompressor();
				int argChopMode = 0;
				Module1.varSite[intSysID, 0, 0, 1] = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode);
			}
			else
			{
				string argstrItem1 = txtSysName.Text;
				int argChopMode1 = 0;
				Module1.varSite[intSysID, 0, 0, 1] = Module1.MakeItKosherSilent(ref argstrItem1, ref argChopMode1);
			}
			// system type
			Module1.varSite[intSysID, 0, 0, 3] = strSystem[1];

			// generate sites
			intMaxObj = lstSite.Items.Count;
			intGrpCnt = 0;
			var loopTo = lstSite.Items.Count - 1;
			for (intGrp = 0; intGrp <= loopTo; intGrp++)
			{
				if (lstSite.GetItemChecked(intGrp) == true)
				{
					intGrpCnt = intGrpCnt + 1;
				}
			}
			if (intGrpCnt > 256)
			{
				Interaction.MsgBox("This scanner cannot handle more than 256 sites per system. As a result, only the first 256 chosen sites will be imported");
			}
			if (intGrpCnt == 0)
			{
				Interaction.MsgBox("Select at least one site before importing.");
				cmdImport.Enabled = true;
				return;
			}
			intGrpCnt = 0;
			try
			{
				Disp("Please wait... Downloading site information");
				varSiteList = (FreeSCAN.TrsSite[])((dynamic)ActiveServ).getTrsSites(intDownloadSystemID, Module1.varAuthInfo);
			}
			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}
			// Save to history
			strBuff[0] = cmbProvince.Text + " - " + cmbCounty.Text;
			strBuff[1] = cmbCountry.SelectedIndex + "," + cmbProvince.SelectedIndex + "," + cmbCounty.SelectedIndex;
			My.MyProject.Forms.frmRRCon.SaveHistory(strBuff[0], strBuff[1]);
			var loopTo1 = lstSite.Items.Count;
			for (intGrp = 1; intGrp <= loopTo1; intGrp++)
			{
				if (lstSite.GetItemChecked(intGrp - 1) == true & blnMemFault == false & intGrpCnt <= 256)
				{
					// create the site
					{
						var withBlock = My.MyProject.Forms.lblSiteNote;
						withBlock.blnSkipGroup = true;
						withBlock.CreateNewSite();
						withBlock.blnSkipGroup = false;
					}
					intSite = Module1.intCurrentGroup;
					intGrpCnt = intGrpCnt + 1;

					// set site paramters
					blnDone = false;
					if ((int)chkCompress.CheckState == 1) // site name
					{
						string argstrItem2 = Module1.Kompressor(ref strvarSite[intGrp, 0]);
						int argChopMode2 = 0;
						Module1.varSite[intSysID, intSite, 0, 1] = Module1.MakeItKosherSilent(ref argstrItem2, ref argChopMode2);
					}
					else
					{
						int argChopMode3 = 0;
						Module1.varSite[intSysID, intSite, 0, 1] = Module1.MakeItKosherSilent(ref strvarSite[intGrp, 0], ref argChopMode3);
					}

					// quickkey
					if (OptQK0.Checked == true) // do not assign a QK
					{
						Module1.varSite[intSysID, intSite, 0, 2] = ".";
					}
					else if (OptQK1.Checked == true)  // assign a manual quick key
					{
						Module1.varSite[intSysID, intSite, 0, 2] = cmbQK.Text;
					}
					else if (OptQK2.Checked == true)  // automatically assign a free QK
					{

						Module1.varSite[intSysID, intSite, 0, 2] = Module1.FindFreeQK().ToString();
					}
					Module1.varSite[intSysID, intSite, 0, 8] = ((int)chkConCh.CheckState).ToString(); // control channel by default
																									  // is this a combined control channel site? if so turn on control channel only mode
					if (strvarSite[intGrp, 0] == "*COMBINED CC")
					{
						Module1.varSite[intSysID, intSite, 0, 8] = "1";
					}
					// site band plan
					if (strBandPlan[0, 0] != "REBAND" & string.IsNullOrEmpty(strvarSite[intGrp, 10]))
					{
						// This site doesn't have its own band plan, so use the general system one
						for (intBP = 0; intBP <= 6; intBP++)
						{
							short argintParamType = 0;
							string argstrParam = (Conversion.Val(strBandPlan[intBP, 0]) * 10000d).ToString();
							Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType, ref intBP, ref argstrParam); // base
							short argintParamType1 = 2;
							string argstrParam1 = (Conversion.Val(strBandPlan[intBP, 2]) * 100d).ToString();
							Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType1, ref intBP, ref argstrParam1); // step
							short argintParamType2 = 3;
							string argstrParam2 = Conversion.Val(strBandPlan[intBP, 1]).ToString();
							Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType2, ref intBP, ref argstrParam2); // offset
						}
						bool argblnSilent = true;
						Mod996.AutoCalcUpper(ref intSysID, ref intSite, ref argblnSilent); // calculate upper frequencies
					}
					else if (Conversions.ToDouble(strvarSite[intGrp, 10]) != 0d)
					{
						// This site has its own bandplan, so import that instead
						intCnt1 = 0;
						for (intBP = 10; intBP <= 25; intBP += 3)
						{
							short argintParamType3 = 0;
							short argintParamRow = (short)intCnt1;
							string argstrParam3 = (Conversion.Val(strvarSite[intGrp, intBP]) * 10000d).ToString();
							Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType3, ref argintParamRow, ref argstrParam3);
							intCnt1 = argintParamRow; // base
							short argintParamType4 = 3;
							short argintParamRow1 = (short)intCnt1;
							string argstrParam4 = Conversion.Val(strvarSite[intGrp, intBP + 1]).ToString();
							Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType4, ref argintParamRow1, ref argstrParam4);
							intCnt1 = argintParamRow1; // offset
							short argintParamType5 = 2;
							short argintParamRow2 = (short)intCnt1;
							string argstrParam5 = (Conversion.Val(strvarSite[intGrp, intBP + 2]) * 100d).ToString();
							Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType5, ref argintParamRow2, ref argstrParam5);
							intCnt1 = argintParamRow2; // step
							intCnt1 += 1;
						}
						bool argblnSilent1 = true;
						Mod996.AutoCalcUpper(ref intSysID, ref intSite, ref argblnSilent1); // calculate upper frequencies
					}
					else if (strBandPlan[0, 0] == "REBAND")
					{
						short argintParamType6 = 0;
						short argintParamRow3 = 0;
						string argstrParam6 = "8510250";
						Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType6, ref argintParamRow3, ref argstrParam6); // base
						short argintParamType7 = 1;
						short argintParamRow4 = 0;
						string argstrParam7 = "8540000";
						Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType7, ref argintParamRow4, ref argstrParam7); // base
						short argintParamType8 = 2;
						short argintParamRow5 = 0;
						string argstrParam8 = "2500";
						Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType8, ref argintParamRow5, ref argstrParam8); // step
						short argintParamType9 = 3;
						short argintParamRow6 = 0;
						string argstrParam9 = "440";
						Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType9, ref argintParamRow6, ref argstrParam9); // offset
						short argintParamType10 = 0;
						short argintParamRow7 = 1;
						string argstrParam10 = "8510125";
						Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType10, ref argintParamRow7, ref argstrParam10); // base
						short argintParamType11 = 1;
						short argintParamRow8 = 1;
						string argstrParam11 = "8689875";
						Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType11, ref argintParamRow8, ref argstrParam11); // base
						short argintParamType12 = 2;
						short argintParamRow9 = 1;
						string argstrParam12 = "2500";
						Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType12, ref argintParamRow9, ref argstrParam12); // step
						short argintParamType13 = 3;
						short argintParamRow10 = 1;
						string argstrParam13 = "0";
						Mod996.SaveBPParam(ref intSysID, ref intSite, ref argintParamType13, ref argintParamRow10, ref argstrParam13); // offset
					}


					// GPS Stuff
					Module1.varSite[intSysID, intSite, 0, 13] = strvarSite[intGrp, 1]; // latitude
					Module1.varSite[intSysID, intSite, 0, 14] = strvarSite[intGrp, 2]; // longtitude
					Module1.varSite[intSysID, intSite, 0, 15] = strvarSite[intGrp, 3]; // range
																					   // GPS Enable
																					   // Enable GPS by default if desired
					if (chkGPSDefault.Checked & Conversion.Val(strvarSite[intGrp, 1]) != 0d & Conversion.Val(strvarSite[intGrp, 1]) != 0d)
					{
						Module1.varSite[intSysID, intSite, 0, 16] = "1";
					}
					// site frequencies

					intRRIndex = Conversions.ToInteger(strvarSite[intGrp, 6]);
					if (varSiteList[intRRIndex].siteFreqs is Array)
					{
						intNumFreq = Information.UBound(varSiteList[intRRIndex].siteFreqs);
					}
					else
					{
						intNumFreq = -1;
					}
					// Site notes
					int argChopMode4 = 3;
					Module1.varSite[intSysID, intSite, 0, 28] = Module1.MakeItKosherSilent(ref strvarSite[intGrp, 8], ref argChopMode4);
					var loopTo2 = intNumFreq;
					for (intCnt1 = 0; intCnt1 <= loopTo2; intCnt1++)
					{
						if (intChan < 0)
						{
							blnMemFault = true;
							intCnt1 = intNumFreq;
						}
						else if (Conversion.Val(varSiteList[intRRIndex].siteFreqs[intCnt1].freq) > 0d)
						{
							strBuff[0] = varSiteList[intRRIndex].siteFreqs[intCnt1].use;
							if (strBuff[0] == "a" | strBuff[0] == "d")
							{
								blnCtlChan = true;
							}
							else if (strSystem[1] != "2" & strSystem[1] != "3") // bypass cc only mode for non mot systems
							{
								blnCtlChan = true;
							}
							else
							{
								blnCtlChan = false;
							}

							if (chkCtlOnly.Checked == false | chkCtlOnly.Checked == true & blnCtlChan)
							{
								intChan = Module1.InsertTrunkFreq(ref Module1.varSite[intSysID, intSite, 0, 10]);
								if (intChan > -1)
								{
									string arginputfreq = varSiteList[intRRIndex].siteFreqs[intCnt1].freq.ToString();
									Module1.strTrunkFreq[intChan, 0] = Module1.MakeItKosherFreqSilent(ref arginputfreq);
									varSiteList[intRRIndex].siteFreqs[intCnt1].freq = Conversions.ToDecimal(arginputfreq); // set frequency
									if (dblSampFreq == 0d)
									{
										dblSampFreq = Conversion.Val(Module1.strTrunkFreq[intChan, 0]);
									}
									long argintPos = (long)varSiteList[intRRIndex].siteFreqs[intCnt1].lcn;
									Module1.strTrunkFreq[intChan, 1] = Module1.MakePositive(ref argintPos).ToString();
									varSiteList[intRRIndex].siteFreqs[intCnt1].lcn = (int)argintPos; // LCN
									intFreq = intFreq + 1;
								}
								else if (Module1.blnDebug)
								{
									Interaction.MsgBox("Invalid trunk frequency intChan. FrmTRn - cmdImport");

								}
							}

							else
							{
								// wipe out the inserted trunk frequency
								// strTrunkFreq(intChan, 2) = Nothing
							}
							// **CC COMBINED 

							// If blnCtlChan Then 'is this a control channel
							// If intCtlCnt < 1000 Then
							// dblCtlChn(intCtlCnt) = CDbl(strFreq(intFreq, 1))
							// intCtlCnt = intCtlCnt + 1
							// End If
							// End If

						}
					}
					// set site type
					if (intFreq > 0 & strSystem[1] == "3" & strSystem[2] != "13" & strSystem[2] != "6" & strSystem[2] != "2") // if this is a type II vhf system reconsider
					{
						if (dblSampFreq < 300d) // vhf band
						{
							strSystem[2] = 4.ToString();
						}
						else if (dblSampFreq < 600d)  // uhf band
						{
							strSystem[2] = 5.ToString();
						}
						else if (dblSampFreq < 900d)
						{
							strSystem[2] = 1.ToString(); // 800Mhz band
						}
						else
						{
							strSystem[2] = 3.ToString();
						} // 900Mhz band
					}
					// set reband/splinter flags
					if (strSystem[1] == "3" & strSystem[2] != "6") // motorola type II
					{
						if (strvarSite[1, 7] == "1") // splinter sys
						{
							strSystem[2] = "2";
						}
						else if (strvarSite[1, 7] == "2") // rebanded sys
						{
							strSystem[2] = "13";
							if (strBandPlan[0, 0] != "REBAND")
							{
								bool argblnSilent2 = true;
								Mod996.AutoCalcUpper(ref intSysID, ref intSite, ref argblnSilent2);
							}
						}
					}
					else if (strSystem[1] == "2") // mot type i
					{
						if (strvarSite[1, 7] == "1") // splinter sys
						{
							strSystem[2] = "8";
						}
						else if (strvarSite[1, 7] == "2") // rebanded sys
						{
							strSystem[2] = "16";
							if (strBandPlan[0, 0] != "REBAND")
							{
								bool argblnSilent3 = true;
								Mod996.AutoCalcUpper(ref intSysID, ref intSite, ref argblnSilent3);
							}
						}
					}
					Module1.varSite[intSysID, intSite, 0, 9] = strSystem[2];
				}
				// always reset this to zero incase two different sites have different ranges (400mhz & 800mhz in one sys)
				dblSampFreq = 0d;

			} // *************************** END SITE LOOP


			// generate groups
			intMaxObj = lstGroup.Items.Count;
			intGrpCnt = lstGroup.CheckedItems.Count;
			strBuff[2] = null;
			if (intGrpCnt > 20)
			{
				strBuff[3] = "You have selected more than 20 groups, which is the maximum this scanner can support. Would you like FreeSCAN to try and compress all the selected groups within the 20 groups? Answering No here would cause groups after 20 to not get imported.";
				strBuff[2] = ((int)Interaction.MsgBox(strBuff[3], MsgBoxStyle.YesNoCancel)).ToString(); // yes=6 no=7
			}

			if (strBuff[2] == "2")
			{
				cmdImport.Enabled = true;
				return; // user has selected cancel
			}
			intGrpCnt = 0;

			var loopTo3 = lstGroup.Items.Count;
			for (intGrp = 1; intGrp <= loopTo3; intGrp++)
			{
				if (lstGroup.GetItemChecked(intGrp - 1) == true)
				{
					if (intGrpCnt >= 20) // at the 20 group limit, either abort or pack on
					{
						if (strBuff[2] == "6") // compress all t he groups
						{
							intSite = intLastGrp; // set the current group to the last good known group
						}
						else
						{
							intSite = 0;
						} // do not import this group
					}
					else
					{
						intSite = Module1.GetFreeGroupNum(ref intSysID);
						intLastGrp = intSite;
						strBuff[0] = strGroup[intGrp - 1, 3];

						if ((int)chkCompress.CheckState == 1)
						{
							string argstrItem3 = Module1.Kompressor(ref strBuff[0]);
							Module1.varSite[intSysID, intSite, 0, 1] = Module1.MakeItKosher(ref argstrItem3);
						}
						else
						{
							Module1.varSite[intSysID, intSite, 0, 1] = Module1.MakeItKosher(ref strBuff[0]);
						}
					}
					if (intSite > 0)
					{
						intGrpCnt = intGrpCnt + 1;
						strBuff[5] = strGroup[intGrp - 1, 4];
						try
						{
							Disp("Downloading information for " + strBuff[0]);
							varTGID = (FreeSCAN.Talkgroup[])((dynamic)ActiveServ).getTrsTalkgroups(intSysID, Conversion.Val(strBuff[5]), 0, 0, Module1.varAuthInfo);
						}
						// Disp("")
						catch (Exception ex)
						{
							Mod996.RRException(ex.Message);
							return;
						}
						// create trunk group
						Module1.varSite[intSysID, intSite, 0, 2] = "."; // quick key
						Module1.varSite[intSysID, intSite, 0, 3] = 0.ToString(); // no lockout
						if (string.IsNullOrEmpty(Module1.varSite[intSysID, intSite, 0, 10]))
						{

							Module1.varSite[intSysID, intSite, 0, 10] = Module1.CreateGroupID();
						}
						Module1.varSite[intSysID, intSite, 0, 5] = 2.ToString();
						// download gps stuff
						Module1.varSite[intSysID, intSite, 0, 6] = strGroup[intGrp - 1, 0]; // latitude
						Module1.varSite[intSysID, intSite, 0, 7] = strGroup[intGrp - 1, 1]; // longtitude
						Module1.varSite[intSysID, intSite, 0, 8] = strGroup[intGrp - 1, 2]; // range
																							// GPS Enable
																							// Enable GPS by default if desired
						if (chkGPSDefault.Checked & Conversion.Val(strGroup[intGrp - 1, 0]) != 0d & Conversion.Val(strGroup[intGrp - 1, 1]) != 0d)
						{
							Module1.varSite[intSysID, intSite, 0, 9] = "1";
						}
						// find all the channels with this group and import them
						intTGIDGrp = 0;

						var loopTo4 = Information.UBound(varTGID);
						for (intChan = 0; intChan <= loopTo4; intChan++)
						{
							// decide if the channel needs to be skipped or not
							strBuff[1] = "-1";
							if (varTGID[intChan].tgMode == "D" & (int)chkSkipDig.CheckState == 1)
							{
								// skip importing
								iSkipDigital += 1;
							}
							else if (varTGID[intChan].tgMode == "E" & (int)chkSkipENc.CheckState == 1)
							{
								// skip importing an encrypted channel
								iSkipEnc += 1;
							}
							else if (varTGID[intChan].tgMode == "E" & (int)chkSkipDig.CheckState == 1)
							{
								// again skip importing it
								iSkipDigital += 1;
							}
							else if (this.TagSkip(varTGID[intChan].tags) == true)
							{
								// belongs to a skip tag
								iSkipTag += 1;
							}
							else
							{
								strBuff[1] = Module1.InsertChan(ref Module1.varSite[intSysID, intSite, 0, 10], false).ToString();
							}

							if (strBuff[1] != "-1")
							{
								intTGIDcnt = intTGIDcnt + 1;
								// chkdisp=use disp rather than desc
								// chkdesccomm.value = save longer channel names
								// chkcompress compress long names
								if ((int)chkDisp.CheckState == 1 & !string.IsNullOrEmpty(varTGID[intChan].tgAlpha)) // import display rather than description
								{
									Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 1] = varTGID[intChan].tgAlpha; // display
									string argstrItem4 = varTGID[intChan].tgDescr;
									int argChopMode5 = 3;
									Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 14] = Module1.MakeItKosherSilent(ref argstrItem4, ref argChopMode5);
									varTGID[intChan].tgDescr = argstrItem4; // put desc in comment
								}
								else
								{
									Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 1] = varTGID[intChan].tgDescr;
								}
								if ((int)chkDescComm.CheckState == 1 & Strings.Len(Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 1]) > 16) // copy channel name into desc
								{
									int argChopMode6 = 3;
									Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 14] = Module1.MakeItKosherSilent(ref Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 1], ref argChopMode6);
								}
								if ((int)chkCompress.CheckState == 1)
								{
									Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 1] = Module1.Kompressor(ref Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 1]);
								}
								else
								{
									Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 1] = Module1.MakeItKosher(ref Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 1]);
								}
								// if we are importing alpha tags, and there is no comment, but a long desc, then put the long desc in the comment lol
								if ((int)chkDisp.CheckState == 1 & string.IsNullOrEmpty(Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 14]))
								{
									string argstrItem5 = varTGID[intChan].tgDescr;
									int argChopMode7 = 3;
									Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 14] = Module1.MakeItKosherSilent(ref argstrItem5, ref argChopMode7);
									varTGID[intChan].tgDescr = argstrItem5;
									// but if its the same bloody thing then just forget about it and blank it out
									if ((Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 14] ?? "") == (Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 1] ?? ""))
									{
										Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 14] = null;
									}
								}
								if (Conversions.ToDouble(strSystem[2]) != 12d)
								{
									string argstrItem6 = varTGID[intChan].tgDec.ToString();
									int argChopMode8 = 0;
									Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 2] = Module1.MakeItKosherSilent(ref argstrItem6, ref argChopMode8);
									varTGID[intChan].tgDec = Conversions.ToInteger(argstrItem6); // save tgid
									if (Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 2] == "0" & varTGID[intChan].tgSubfleet != "0" & !string.IsNullOrEmpty(varTGID[intChan].tgSubfleet))
									{
										string argstrItem7 = varTGID[intChan].tgSubfleet;
										int argChopMode9 = 0;
										Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 2] = Module1.MakeItKosherSilent(ref argstrItem7, ref argChopMode9);
										varTGID[intChan].tgSubfleet = argstrItem7;
									}
								}
								else
								{
									// format for LTR
									string argstrItem8 = varTGID[intChan].tgDec.ToString();
									int argChopMode10 = 0;
									strBuff[0] = Module1.MakeItKosherSilent(ref argstrItem8, ref argChopMode10);
									varTGID[intChan].tgDec = Conversions.ToInteger(argstrItem8);
									strBuff[0] = Strings.Format(Conversion.Val(strBuff[0]), "0-00-000");
									Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 2] = strBuff[0];
								}
								// set mode
								switch (Strings.UCase(varTGID[intChan].tgMode) ?? "")
								{
									case "D": // set it to digital only
										Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 6] = 2.ToString();
										break;
									case "E":
										Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 6] = 2.ToString();
										break;
									case "A": // set to analog only
										Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 6] = 1.ToString();
										break;
									default:
										Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 6] = 0.ToString();
										break;
								}
								// set alert tones and junk
								Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 4] = "0";
								Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 5] = "0";
								Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 8] = "0"; // priority
								Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 19] = "NONE";  // # tag
								Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 20] = "OFF";   // alert col
								Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 21] = "ON";  // light patern
								Module1.ChanInfo[(int)Math.Round(Conversion.Val(strBuff[1])), 22] = "0";
							} // strbuff>-1
							  // set the group name
							  // End If 'is this the group we want
						} // ******BREAK CHANNEL LOOP
					}

					else
					{
						intSite = 0;
						intGrp = intMaxObj;
					}
				}
			}

			cmdImport.Enabled = true;
			My.MyProject.Forms.lblSiteNote.DrawSystemTree();
			My.MyProject.Forms.lblSiteNote.UpdateViewMode();
			if (iSkipDigital > 0)
			{
				Disp(iSkipDigital + " digital channels automatically skipped");
			}
			if (iSkipEnc > 0)
			{
				Disp(iSkipEnc + " encrypted channels automatically skipped");
			}
			if (iSkipTag > 0)
			{
				Disp(iSkipTag + " channels with unwanted tags automatically skipped");
			}
			intChan = iSkipDigital + iSkipEnc + iSkipTag;
			Disp("Download complete (" + intChan + " channels skipped)");
			// import fleetmap
			if (!string.IsNullOrEmpty(strFleetMap))
			{
				Module1.varSite[intSysID, 0, 0, 16] = 16.ToString(); // set mode to custom
				Module1.varSite[intSysID, 0, 0, 17] = strFleetMap;
			}
			else
			{
				Module1.varSite[intSysID, 0, 0, 16] = 16.ToString();
			} // always set to custom
			Module1.MarkChange();

		}

		private void cmdAmerica_Click1(object sender, EventArgs e)
		{
			if (cmbCountry.Items.Count > 2 & Module1.varAuthInfo.version != "3")
			{
				cmbCountry.SelectedIndex = Module1.RRUSAIndex;
			}
			else if (cmbCountry.Items.Count > 222)
			{
				cmbCountry.SelectedIndex = 223;
			}
		}

		private void cmdSiteCHkAll_Click_2(object sender, EventArgs e)
		{

			int intitem;
			{
				var withBlock = lstSite;
				var loopTo = withBlock.Items.Count - 1;
				for (intitem = 0; intitem <= loopTo; intitem++)
					withBlock.SetItemChecked(intitem, true);
			}
			lstSite_SelectedIndexChanged(null, null);
		}

		private void lstSite_TextChanged(object sender, EventArgs e)
		{
			lstSite_SelectedIndexChanged(null, null);
		}


		private void cmbQK_GotFocus(object sender, EventArgs e)
		{
			OptQK1.Checked = true;

		}

	}
}