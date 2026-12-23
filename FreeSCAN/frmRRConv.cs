using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmRRCon : Form
	{
		private string[,] strCountry = new string[301, 4]; // 0=coid,  1=full name, 2=country code
		private string[,] strProvince = new string[301, 5]; // 0=stid, 1=prov name, 2=state_code
		private string[,] strCounty = new string[2, 5]; // 0=county ctid, 1=name, 2=type, 0=normal 1=independentent
		private string[,] strPrAgency = new string[2, 6];
		private string[,] strCntAgency = new string[2, 6];
		private string[,] strGroupList = new string[801, 6]; // group list, 0=ID, 1=name 2=range, 3=type  4=lat in DMS 5=long in DMS(aid/ctid agency or ctid for county group)
		private string strCatID; // category ID
		private string[,] strFreqData = new string[2, 2];
		private FreeSCAN.Agency[] NationWideAgencyList;
		private float lngSec; // one second for timer
		private int strTime;
		private bool blnBusy;
		private int iMiscGroupIDX = -1;
		private bool bRecycleGroup = false; // if true, forget about the new group we just made because we reused the misc group
		private string[] strSysInfo = new string[11]; // 0=latitude DMS, 1=long, 2=range all cleaned
		private FreeSCAN.RRWsdl WebServ = new FreeSCAN.RRWsdl();
		// Dim CDServ As New RRCDService
		static object initialActiveServ() => WebServ;

		private object ActiveServ;
		private ToolStripMenuItem[] H1Menu = new ToolStripMenuItem[6];

		public void initForm()
		{
			int cnt;
			// gets the form ready
			cmbCountry.Items.Clear();
			cmbProvince.Items.Clear();
			cmbCounty.Items.Clear();
			cmbProvAgency.Items.Clear();
			cmbCntAgency.Items.Clear();
			cmbNumMisc.Items.Clear();
			cmbCountry.Enabled = false;
			cmbProvince.Enabled = false;
			cmbCounty.Enabled = false;
			cmbProvAgency.Enabled = false;
			cmbCntAgency.Enabled = false; // 
			lstGroup.Items.Clear();

			txtSysName.Text = "";

			Array.Clear(strCountry, 0, strCountry.Length);
			Array.Clear(strProvince, 0, strProvince.Length);
			Array.Clear(strCounty, 0, strCounty.Length);
			Array.Clear(strPrAgency, 0, strPrAgency.Length);
			Array.Clear(strCntAgency, 0, strCntAgency.Length);
			UpdateCount();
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

			for (cnt = 1; cnt <= 99; cnt++)
				cmbNumMisc.Items.Add(cnt);
			H1Menu[0] = H1;
			H1Menu[1] = H2;
			H1Menu[2] = H3;
			H1Menu[3] = H4;
			H1Menu[4] = H5;
		}
		public void UpdateCount()
		{
			// draws counts for each category
			int cnt;
			for (cnt = 0; cnt <= 4; cnt++)
				lblCnt[(short)cnt].Text = "";
			{
				var withBlock = cmbCountry;
				if (withBlock.Items.Count > 0)
				{
					lblCnt[0].Text = "[" + withBlock.Items.Count + "]";
				}
				else
				{
					lblCnt[0].Text = "";
				}
			}
			{
				var withBlock1 = cmbProvince;
				if (withBlock1.Items.Count > 0)
				{
					lblCnt[1].Text = "[" + withBlock1.Items.Count + "]";
				}
				else
				{
					lblCnt[1].Text = "";
				}
			}
			{
				var withBlock2 = cmbCounty;
				if (withBlock2.Items.Count > 0)
				{
					lblCnt[2].Text = "[" + withBlock2.Items.Count + "]";
				}
				else
				{
					lblCnt[2].Text = "";
				}
			}
			{
				var withBlock3 = cmbProvAgency;
				if (withBlock3.Items.Count > 0)
				{
					lblCnt[3].Text = "[" + withBlock3.Items.Count + "]";
				}
				else
				{
					lblCnt[3].Text = "";
				}
			}
			{
				var withBlock4 = cmbCntAgency;
				if (withBlock4.Items.Count > 0)
				{
					lblCnt[4].Text = "[" + withBlock4.Items.Count + "]";
				}
				else
				{
					lblCnt[4].Text = "";
				}
			}

		}
		public int CountString(ref string strMain, ref string strSrch)
		{
			int CountStringRet = default;
			// returns how often a string occurs in another string
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 4708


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


		private void cmbCntAgency_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			{
				var withBlock = cmbCntAgency;
				if (withBlock.SelectedIndex > -1)
				{
					string argstrGroupType = "aid";
					GetGroup(ref argstrGroupType, ref strCntAgency[withBlock.SelectedIndex, 0]);
				}
				if (chkCompress.CheckState == 0)
				{
					string argstrItem = withBlock.Text;
					int argChopMode = 0;
					txtSysName.Text = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode);
					withBlock.Text = argstrItem;
				}
				else
				{
					string argstrInput = withBlock.Text;
					txtSysName.Text = Module1.Kompressor(ref argstrInput);
					withBlock.Text = argstrInput;
				}
			}
			cmbProvAgency.SelectedIndex = -1;
			if (chkCompress.CheckState == 0)
			{

				string argstrItem1 = cmbCntAgency.Text;
				int argChopMode1 = 0;
				txtSysName.Text = Module1.MakeItKosherSilent(ref argstrItem1, ref argChopMode1);
			}
			else
			{

				string argstrInput1 = cmbCntAgency.Text;
				txtSysName.Text = Module1.Kompressor(ref argstrInput1);
			}
		}


		private void cmbCountry_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (cmbCountry.Enabled == false)
				return;

			int intNumStid, intResponse, intCnt;
			int intSL; // StateList() As State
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
			cmbProvAgency.Items.Clear();
			cmbCntAgency.Items.Clear();
			lstGroup.Items.Clear();
			cmbProvince.Enabled = false;
			cmbCounty.Enabled = false;
			cmbProvAgency.Enabled = false;
			cmbCntAgency.Enabled = false;
			Disp("Downloading country list...");
			NationWideAgencyList = null;
			// assuming that all worked, load everything into the state variable
			try
			{
				CInfo = (FreeSCAN.CountryInfo)((dynamic)ActiveServ).getCountryInfo(intSL, Module1.varAuthInfo);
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
			// 'Add the nationwide information
			cmbProvince.Items.Add("Nationwide");
			NationWideAgencyList = CInfo.agencyList;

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
			int j, intSL, i, intParam;
			var best_value = new string[1001];
			var best_j = default(int);
			FreeSCAN.cat[] arrCounty;
			int intNumCats;
			int intCat;
			int intSubCat;
			int intGroupNum;
			FreeSCAN.Agency[] arrAgency;
			string strLat, strLong, strRange;
			if (blnBusy == true)
				return;
			// check for valid logon information

			if (CheckValid() == 0 & !Module1.RRCDMode)
				return;
			if (cmbCounty.SelectedIndex == -1)
				return;
			intSL = (int)Math.Round(Conversion.Val(strCounty[cmbCounty.SelectedIndex, 0]));
			cmbProvAgency.SelectedIndex = -1;
			// attempt to grab the list of counties and province-wide agencies
			cmbCntAgency.Items.Clear();
			lstGroup.Items.Clear();
			My.MyProject.Application.DoEvents();
			cmbCntAgency.Enabled = false;
			// Grab all the counties first
			// assuming that all worked, load everything into the county variable
			Disp("Downloading information...");
			Array.Clear(strCntAgency, 0, strCntAgency.Length);
			try
			{
				arrCounty = (FreeSCAN.cat[])((dynamic)ActiveServ).getCountyInfo(intSL, Module1.varAuthInfo).cats;
				arrAgency = (FreeSCAN.Agency[])((dynamic)ActiveServ).getCountyInfo(intSL, Module1.varAuthInfo).agencyList;
				strLat = GPS.StripDMSDOT(GPS.DecToDMS(Conversions.ToSingle(((dynamic)ActiveServ).getCountyInfo(intSL, Module1.varAuthInfo).lat), true));
				strLong = GPS.StripDMSDOT(GPS.DecToDMS(Conversions.ToSingle(((dynamic)ActiveServ).getCountyInfo(intSL, Module1.varAuthInfo).lon), false));
				strRange = GPS.MakeItKosherGPSRange(Conversions.ToString(((dynamic)ActiveServ).getCountyInfo(intSL, Module1.varAuthInfo).range));
			}
			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}
			strSysInfo[0] = strLat;
			strSysInfo[1] = strLong;
			strSysInfo[2] = strRange;
			if (arrCounty is DBNull == false & arrCounty is Array == true)
			{
				intNumCats = Information.UBound(arrCounty);
			}
			else
			{
				intNumCats = -1;
			}
			intCat = 0;
			intSubCat = 0;
			intGroupNum = 0;
			Array.Clear(strGroupList, 0, strGroupList.Length);
			if (intNumCats > -1)
			{
				while (intCat <= intNumCats)
				{
					if (arrCounty[intCat].subcats is Array)
					{
						var loopTo = Information.UBound(arrCounty[intCat].subcats);
						for (intSubCat = 0; intSubCat <= loopTo; intSubCat++)
						{
							strGroupList[intGroupNum, 0] = arrCounty[intCat].subcats[intSubCat].scid.ToString(); // subcat scid
							strGroupList[intGroupNum, 1] = arrCounty[intCat].subcats[intSubCat].scName; // subcat name
							strGroupList[intGroupNum, 4] = GPS.StripDMSDOT(GPS.DecToDMS((float)arrCounty[intCat].subcats[intSubCat].lat, true));
							strGroupList[intGroupNum, 5] = GPS.StripDMSDOT(GPS.DecToDMS((float)arrCounty[intCat].subcats[intSubCat].lon, false));
							strGroupList[intGroupNum, 2] = GPS.MakeItKosherGPSRange(arrCounty[intCat].subcats[intSubCat].range.ToString());
							strGroupList[intGroupNum, 3] = "stid"; // command to retrieve frequencies
							intGroupNum = intGroupNum + 1;
						}
					}
					intCat += 1;

				}
				Disp("Found " + intGroupNum.ToString() + " groups.");
				// sort the group array
				var loopTo1 = intGroupNum - 1;
				for (i = 0; i <= loopTo1; i++)
				{
					for (intParam = 0; intParam <= 5; intParam++)
					{
						best_value[intParam] = strGroupList[i, intParam];
						best_j = i;
					}
					var loopTo2 = intGroupNum - 2;
					for (j = i + 1; j <= loopTo2; j++)
					{
						if (Operators.CompareString(Strings.UCase(strGroupList[j, 1]), Strings.UCase(best_value[1]), false) < 0)
						{
							for (intParam = 0; intParam <= 5; intParam++)
								best_value[intParam] = strGroupList[j, intParam];
							best_j = j;
						}
					}
					for (intParam = 0; intParam <= 5; intParam++)
					{
						strGroupList[best_j, intParam] = strGroupList[i, intParam];
						strGroupList[i, intParam] = best_value[intParam];
					}
				}
			}
			else
			{
				Disp("Finished downloading. No groups available to download.");
			}

			lstGroup.Items.Clear();



			var loopTo3 = intGroupNum - 1;
			for (intCnt = 0; intCnt <= loopTo3; intCnt++)
				lstGroup.Items.Add(My.MyProject.Forms.lblSiteNote.NoNull(strGroupList[intCnt, 1]));
			var loopTo4 = lstGroup.Items.Count;
			for (intCnt = 1; intCnt <= loopTo4; intCnt++)
				lstGroup.SetItemChecked(intCnt - 1, true);
			tabImport.SelectedIndex = 0;


			// download the county agencies
			if (arrAgency is DBNull == false & arrAgency is Array == true)
			{
				intNumStid = Information.UBound(arrAgency);
			}
			else
			{
				intNumStid = -1;
			}
			strCntAgency = new string[intNumStid + 1 + 1, 6];
			var loopTo5 = intNumStid;
			for (intCnt = 0; intCnt <= loopTo5; intCnt++)
			{
				// Dump data from the strNet variable into the country variable
				strCntAgency[intCnt, 0] = arrAgency[intCnt].aid.ToString(); // agency id
				strCntAgency[intCnt, 1] = arrAgency[intCnt].aName; // agency name
			}
			// sort the list
			var loopTo6 = intNumStid;
			for (i = 0; i <= loopTo6; i++)
			{
				for (intParam = 0; intParam <= 5; intParam++)
				{
					best_value[intParam] = strCntAgency[i, intParam];
					best_j = i;
				}
				var loopTo7 = intNumStid - 1;
				for (j = i + 1; j <= loopTo7; j++)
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
			var loopTo8 = intNumStid;
			for (intCnt = 0; intCnt <= loopTo8; intCnt++)
				cmbCntAgency.Items.Add(My.MyProject.Forms.lblSiteNote.NoNull(strCntAgency[intCnt, 1]));
			UpdateCount();
			cmbCntAgency.Enabled = true;
			if (chkCompress.CheckState == 0)
			{
				string argstrItem = cmbCounty.Text;
				int argChopMode = 0;
				txtSysName.Text = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode);
			}
			else
			{

				string argstrInput = cmbCounty.Text;
				txtSysName.Text = Module1.Kompressor(ref argstrInput);
			}

		}


		private void cmbProvAgency_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (blnBusy == true)
				return;
			{
				var withBlock = cmbProvAgency;
				if (withBlock.SelectedIndex > -1)
				{
					string argstrGroupType = "aid";
					GetGroup(ref argstrGroupType, ref strPrAgency[withBlock.SelectedIndex, 0]);
					cmbCounty.SelectedIndex = -1;
					if (chkCompress.CheckState == 0)
					{

						string argstrItem = withBlock.Text;
						int argChopMode = 0;
						txtSysName.Text = Module1.MakeItKosherSilent(ref argstrItem, ref argChopMode);
						withBlock.Text = argstrItem;
					}
					else
					{

						string argstrInput = withBlock.Text;
						txtSysName.Text = Module1.Kompressor(ref argstrInput);
						withBlock.Text = argstrInput;
					}
				}

			}


			cmbCntAgency.SelectedIndex = -1;
			cmbCntAgency.Items.Clear();
		}


		private void cmbProvince_SelectedIndexChanged(object eventSender, EventArgs eventArgs)
		{
			if (cmbProvince.Enabled == false)
				return;
			int intNumStid = default, intResponse, intCnt;
			var intSL = default(int);
			int intCountyCnt;
			int j, i, intParam, best_j = default;
			var best_value = new string[6];
			FreeSCAN.StateInfo strStateInfo;
			FreeSCAN.County[] strCountyList;
			FreeSCAN.Agency[] strAgencyList;
			// check for valid logon information
			bool NationWide = false;
			if (CheckValid() == 0)
				return;
			if (cmbProvince.SelectedIndex == -1)
				return;
			if (blnBusy == true)
				return;
			if (cmbProvince.Enabled == false)
				return;

			// attempt to grab the list of counties and province-wide agencies
			cmbCounty.Items.Clear();
			cmbProvAgency.Items.Clear();
			cmbCntAgency.Items.Clear();
			lstGroup.Items.Clear();
			cmbCounty.Enabled = false;
			cmbProvAgency.Enabled = false;
			cmbCntAgency.Enabled = false;
			// Grab all the counties first
			Disp("Downloading information...");
			// Try to figure out if we want nationwide frequencies
			if (cmbProvince.SelectedIndex == 0) // yes, get nationwide information loaded
			{
				NationWide = true;
			}
			else
			{
				intSL = (int)Math.Round(Conversion.Val(strProvince[cmbProvince.SelectedIndex - 1, 0]));
			}

			if (!NationWide)
			{
				try
				{

					strStateInfo = (FreeSCAN.StateInfo)((dynamic)ActiveServ).getStateInfo(intSL, Module1.varAuthInfo);
				}

				catch (Exception ex)
				{
					Mod996.RRException(ex.Message);
					return;
				}
				strCountyList = strStateInfo.countyList;
				intCountyCnt = Information.UBound(strCountyList);
				if (intCountyCnt == -1)
				{
					intResponse = (int)Interaction.MsgBox("Cannot connect to RadioReference. Verify you have entered the correct username & password and that your internet connection is available.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical));
					return;
				}
				// assuming that all worked, load everything into the county variable

				Array.Clear(strCounty, 0, strCounty.Length);
				long localMakePositive() { long argintPos = intCountyCnt; var ret = Module1.MakePositive(ref argintPos); intCountyCnt = (int)argintPos; return ret; }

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
					for (intParam = 0; intParam <= 3; intParam++)
					{

						best_value[intParam] = strCounty[i, intParam];
						best_j = i;
					}
					var loopTo2 = intNumStid - 2;
					for (j = i + 1; j <= loopTo2; j++)
					{

						if (Operators.CompareString(Strings.UCase(strCounty[j, 1]), Strings.UCase(best_value[1]), false) < 0)
						{
							for (intParam = 0; intParam <= 3; intParam++)

								best_value[intParam] = strCounty[j, intParam];
							best_j = j;
						}
					}
					for (intParam = 0; intParam <= 3; intParam++)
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
				// Next grab the province-wide agencies
				strAgencyList = strStateInfo.agencyList;
			}
			else
			{
				strAgencyList = NationWideAgencyList;
			}

			if (strAgencyList is Array == true)
			{
				intNumStid = Information.UBound(strAgencyList);
			}
			else
			{
				intNumStid = -1;
			}
			strPrAgency = new string[intNumStid + 1 + 1, 6];
			// assuming that all worked, load everything into the county variable

			Array.Clear(strPrAgency, 0, strPrAgency.Length);
			var loopTo4 = intNumStid;
			for (intCnt = 0; intCnt <= loopTo4; intCnt++)
			{
				// Dump data from the strNet variable into the country variable
				strPrAgency[intCnt, 0] = strAgencyList[intCnt].aid.ToString(); // aid
				strPrAgency[intCnt, 1] = strAgencyList[intCnt].aName; // name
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
				cmbProvAgency.Items.Add(My.MyProject.Forms.lblSiteNote.NoNull(strPrAgency[intCnt, 1]));
			cmbProvAgency.Enabled = true;
			UpdateCount();
			Disp("");
		}

		private void cmdAmerica_Click(object eventSender, EventArgs eventArgs)
		{
			if (cmbCountry.Items.Count > 2 & Module1.varAuthInfo.version != "3")
			{
				cmbCountry.SelectedIndex = Module1.RRUSAIndex;
			}
			else if (cmbCountry.Items.Count > 2)
			{
				cmbCountry.SelectedIndex = 223;
			}

		}

		private void cmdCanada_Click(object eventSender, EventArgs eventArgs)
		{
			if (cmbCountry.Items.Count > 2)
				cmbCountry.SelectedIndex = 37;

		}

		private void cmdConnect_Click(object eventSender, EventArgs eventArgs)
		{

			int intNumCoid, intCnt;
			string strBuff;
			FreeSCAN.Country[] strCountryList;
			// check for valid logon information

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
			Disp("Connecting...");
			ActiveServ = WebServ;
			// attempt to grab the list of countries
			cmbCountry.Items.Clear();
			cmbProvince.Items.Clear();
			cmbCounty.Items.Clear();
			cmbProvAgency.Items.Clear();
			cmbCntAgency.Items.Clear();
			cmbCountry.Enabled = false;
			cmbProvince.Enabled = false;
			cmbCounty.Enabled = false;
			cmbProvAgency.Enabled = false;
			cmbCntAgency.Enabled = false;
			Module1.varAuthInfo.username = txtUserName.Text;
			Module1.varAuthInfo.password = txtpassword.Text;
			Module1.varAuthInfo.version = "9";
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



			Disp("Subscription expires on " + strBuff);

			// assuming that all worked, load everything into the country variable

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
			// If lstTag.Items.Count = 0 Or blnDebug Then
			My.MyProject.Forms.frmRRTrn.PopulateTagList();
			// End If
			Disp("");

		}

		public int CheckValid()
		{
			int CheckValidRet = default;
			// check to see if the login info is valid

			CheckValidRet = 1; // valid state
			if (Module1.RRCDMode)
				return CheckValidRet;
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

		public void Disp(string strMsg)
		{
			// displays a text onthe bottom to inform the user
			string LogTxt;
			LogTxt = Strings.Format(DateTime.Now, "T");
			LogTxt += " " + strMsg + Constants.vbCrLf;
			_StatusBar_Panel1.Text = strMsg;
			if (Strings.Len(strMsg) != 0)
			{
				txtLog.AppendText(LogTxt);
			}
			My.MyProject.Application.DoEvents();
		}
		public void GetGroup(ref string strGroupType, ref string strID)
		{
			// retrieves data from groups within a system
			// ctid=[county id] county related groups
			// aid=[agency num] all groups belonging to a agency
			int intNumCoid, intCnt, intStid;
			FreeSCAN.cat[] strCatFIeld;
			int j, i, intParam;
			var best_value = new string[1001];
			var best_j = default(int);
			FreeSCAN.AgencyInfo strAgency;
			FreeSCAN.CountyInfo strCounty;
			int intNumCats;
			int intCat;
			var intGroupNum = default(int);
			// check for valid logon information

			if (CheckValid() == 0)
				return;
			// attempt to grab the list of countries
			lstGroup.Items.Clear();
			Array.Clear(strGroupList, 0, strGroupList.Length);
			if (strGroupType == "aid") // download an agency
			{
				try
				{
					strAgency = (FreeSCAN.AgencyInfo)((dynamic)ActiveServ).getAgencyInfo(Conversion.Val(strID), Module1.varAuthInfo);
				}
				catch (Exception ex)
				{
					Mod996.RRException(ex.Message);
					return;
				}
				// do some error checking here
				// Download basically conventional group information
				intStid = strAgency.stid;
				strCatFIeld = strAgency.cats;
				strSysInfo[0] = GPS.StripDMSDOT(GPS.DecToDMS((float)strAgency.lat, true));
				strSysInfo[1] = GPS.StripDMSDOT(GPS.DecToDMS((float)strAgency.lon, false));
				strSysInfo[2] = GPS.MakeItKosherGPSRange(strAgency.range.ToString());
				intNumCoid = 0;
				if (strAgency.cats is Array)
				{
					intNumCats = Information.UBound(strCatFIeld);
				}
				else
				{
					intNumCats = -1;
					Disp("Nothing to download - no groups listed for this agency.");
				}
				intCat = 0;
				intGroupNum = 0;
				try
				{
					while (intCat <= intNumCats)
					{
						intNumCoid = Information.UBound(strAgency.cats[intCat].subcats);
						var loopTo = intNumCoid;
						for (intCnt = 0; intCnt <= loopTo; intCnt++)
						{
							// Dump data from the strNet variable into the country variable
							strGroupList[intGroupNum, 0] = strAgency.cats[intCat].subcats[intCnt].scid.ToString(); // subcat scid
							strGroupList[intGroupNum, 1] = strAgency.cats[intCat].subcats[intCnt].scName; // subcat name
							strGroupList[intGroupNum, 4] = GPS.StripDMSDOT(GPS.DecToDMS((float)strAgency.cats[intCat].subcats[intCnt].lat, true));
							strGroupList[intGroupNum, 5] = GPS.StripDMSDOT(GPS.DecToDMS((float)strAgency.cats[intCat].subcats[intCnt].lon, false));
							strGroupList[intGroupNum, 2] = GPS.MakeItKosherGPSRange(strAgency.cats[intCat].subcats[intCnt].range.ToString());
							strGroupList[intGroupNum, 3] = strGroupType; // huh?
							intGroupNum = intGroupNum + 1;
						}
						intCat = intCat + 1;
					}
				}
				catch (Exception ex)
				{
					Mod996.RRException(ex.Message);
					return;
				}
			}
			else if (strGroupType == "ctid")
			{
				try
				{
					strCounty = (FreeSCAN.CountyInfo)((dynamic)ActiveServ).getCountyInfo(Conversion.Val(strID), Module1.varAuthInfo);
					intNumCoid = 0;
					strSysInfo[0] = GPS.StripDMSDOT(GPS.DecToDMS((float)strCounty.lat, true));
					strSysInfo[1] = GPS.StripDMSDOT(GPS.DecToDMS((float)strCounty.lon, false));
					strSysInfo[2] = GPS.MakeItKosherGPSRange(strCounty.range.ToString());
				}
				catch (Exception ex)
				{
					Mod996.RRException(ex.Message);
					return;
				}
				// 
				// sort the list
			}

			try
			{

				var loopTo1 = intGroupNum - 1;
				for (i = 0; i <= loopTo1; i++)
				{
					for (intParam = 0; intParam <= 5; intParam++)
					{
						best_value[intParam] = strGroupList[i, intParam];
						best_j = i;
					}
					var loopTo2 = intGroupNum - 2;
					for (j = i + 1; j <= loopTo2; j++)
					{
						if (Operators.CompareString(Strings.UCase(strGroupList[j, 1]), Strings.UCase(best_value[1]), false) < 0)
						{
							for (intParam = 0; intParam <= 5; intParam++)
								best_value[intParam] = strGroupList[j, intParam];
							best_j = j;
						}
					}
					for (intParam = 0; intParam <= 5; intParam++)
					{
						strGroupList[best_j, intParam] = strGroupList[i, intParam];
						strGroupList[i, intParam] = best_value[intParam];
					}
				}
				var loopTo3 = intGroupNum - 1;
				for (intCnt = 0; intCnt <= loopTo3; intCnt++)
					lstGroup.Items.Add(My.MyProject.Forms.lblSiteNote.NoNull(strGroupList[intCnt, 1]));



				UpdateCount();
				// check all items by default
				var loopTo4 = lstGroup.Items.Count;
				for (intCnt = 1; intCnt <= loopTo4; intCnt++)
					lstGroup.SetItemChecked(intCnt - 1, true);
				tabImport.SelectedIndex = 0;
			}

			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}
		}
		public void LoadFreqData(ref int intSCID, string strGroupName, string strTip)
		{
			// loads the frequency data for an agency
			int intNumCoid, intChan, intChanCnt;
			string strMode, strBuff;
			FreeSCAN.freq[] arrFreqs;
			int iSkipTag = 0;
			// check for valid logon information

			if (CheckValid() == 0)
				return;
			// attempt to grab the list of countries


			// Disp("Downloading frequency info...")
			Array.Clear(strFreqData, 0, strFreqData.Length);
			try
			{
				arrFreqs = (FreeSCAN.freq[])((dynamic)ActiveServ).getSubcatFreqs(intSCID, Module1.varAuthInfo);
			}
			catch (Exception ex)
			{
				Mod996.RRException(ex.Message);
				return;
			}
			// assuming that all worked, load everything into the country variable

			if (arrFreqs is Array == false)
			{
				Disp(strTip + "No frequencies to import for " + strGroupName + ", skipping group.");
				return;
			}
			intNumCoid = Information.UBound(arrFreqs);
			intChanCnt = 0;
			strFreqData = new string[intNumCoid + 1 + 1, 16]; // frequency data will be stored in native format

			Disp(strTip + "Downloaded " + (intNumCoid + 1) + " frequencies for " + strGroupName);
			var loopTo = intNumCoid + 1;
			for (intChan = 1; intChan <= loopTo; intChan++)
			{
				if (My.MyProject.Forms.frmRRTrn.TagSkip(arrFreqs[intChan - 1].tags))
				{
					// This frequency has a skip tag, so it won't be imported
					iSkipTag += 1;
				}
				else if (arrFreqs[intChan - 1].out < 25m)
				{
					this.Disp("Frequency " + arrFreqs[intChan - 1].descr + " skipped, frequency is below 25MHz");
				}
				else if (arrFreqs[intChan - 1].out > 1300m)
				{
					this.Disp("Frequency " + arrFreqs[intChan - 1].descr + " skipped, frequency is above 1300MHz");
				}
				else
				{
					intChanCnt += 1;
					strMode = arrFreqs[intChan - 1].mode; // valid modes are 1, 3, or 4
					strFreqData[intChanCnt, 1] = arrFreqs[intChan - 1].descr;
					string arginputfreq = arrFreqs[intChan - 1].out.ToString();
					strFreqData[intChanCnt, 2] = Module1.MakeItKosherFreqSilent(ref arginputfreq);
					// Tone and NAC
					strBuff = arrFreqs[intChan - 1].tone;
					if (Strings.InStr(strBuff, "NAC") != 0)
					{
						strBuff = strBuff.Replace("NAC", "");
						strBuff = strBuff.Trim();
						strFreqData[intChanCnt, 15] = strBuff;
						strFreqData[intChanCnt, 9] = "0";
					}


					else
					{
						string argstrTone = arrFreqs[intChan - 1].tone;
						strFreqData[intChanCnt, 9] = Mod996.RRToneLookUp(ref argstrTone).ToString();
						arrFreqs[intChan - 1].tone = argstrTone; // tone
						strFreqData[intChanCnt, 15] = "SRCH";
					}


					strFreqData[intChanCnt, 10] = arrFreqs[intChan - 1].alpha; // display
					strFreqData[intChanCnt, 4] = RRModLookup(ref strMode).ToString();
					strFreqData[intChanCnt, 14] = strMode; // raw mode
					Console.WriteLine("frmRRConv:LoadFreqData:raw modulation mode is " + strMode + " for " + arrFreqs[intChan - 1].alpha);
					strFreqData[intChanCnt, 3] = 1.ToString(); // tape out on
					strFreqData[intChanCnt, 5] = 0.ToString(); // l/o off
					strFreqData[intChanCnt, 6] = 0.ToString(); // atten off
					strFreqData[intChanCnt, 7] = 0.ToString(); // pri off
					strFreqData[intChanCnt, 8] = 0.ToString(); // alert tone type
					strFreqData[intChanCnt, 11] = 0.ToString(); // tone lockout
					strFreqData[intChanCnt, 13] = 0.ToString(); // alert level
					if (strMode == "2") // set mod mode
					{
						strFreqData[intChanCnt, 12] = 2.ToString(); // set to digital modulation
					}
					else if (strFreqData[intChanCnt, 4] != "0")  // coded squelch, set to analog only
					{
						strFreqData[intChanCnt, 12] = 1.ToString();
					}
					else
					{
						strFreqData[intChanCnt, 12] = 0.ToString();
					} // all audio
				}
			}
			strFreqData[0, 0] = intChanCnt.ToString();
			if (iSkipTag > 0)
			{
				Disp(iSkipTag + " channels skipped through tag selection");
			}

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

		private void cmdImport_Click(object eventSender, EventArgs eventArgs)
		{
			// import frequencies into freescan
			int intSysNum;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 41924


							Input:
							On Error Resume Next

							 */
			cmdImport.Enabled = false;

			string[] strBuff = new string[6];
			string strTip, MasterQK;
			int intSys, intGrp = default, intList;
			bool blnMemFull;
			Module1.intCurrentSys = 0;
			Module1.intCurrentGroup = 0;
			Module1.intCurrentChannel = 0;
			iMiscGroupIDX = -1;
			short argintSysNum = 0;
			CreateImportSys(ref argintSysNum);
			intSysNum = 1;
			intSys = Module1.intCurrentSys;
			// insert code here for maximum memory
			// Save to history
			// assign a QK
			if (radAutoQK.Checked)
			{
				MasterQK = Module1.FindFreeQK().ToString();
			}
			else if (radManQK.Checked)
			{
				MasterQK = cmbQK.Text;
			}
			else
			{
				MasterQK = ".";
			}
			intSys = Module1.intCurrentSys;
			Module1.varSite[intSys, 0, 0, 4] = MasterQK;
			strBuff[0] = cmbProvince.Text + " - " + cmbCounty.Text;
			strBuff[1] = cmbCountry.SelectedIndex + "," + cmbProvince.SelectedIndex + "," + cmbCounty.SelectedIndex;
			SaveHistory(strBuff[0], strBuff[1]);
			var loopTo = lstGroup.Items.Count - 1;
			for (intList = 0; intList <= loopTo; intList++)
			{

				if (lstGroup.GetItemChecked(intList) == true) // download this group
				{
					intGrp = intGrp + 1;
					if (intGrp == 21)
					{
						intSysNum = intSysNum + 1;
						iMiscGroupIDX = -1;
						short argintSysNum1 = (short)intSysNum;
						CreateImportSys(ref argintSysNum1);
						intSys = Module1.intCurrentSys;
						Module1.varSite[intSys, 0, 0, 4] = MasterQK;
						if (Module1.intCurrentSys == 0)
						{
							blnMemFull = true;
							intList = lstGroup.Items.Count - 1;
						}
						intGrp = 1;
					}
					strTip = "(" + Conversion.Int(intList / (double)lstGroup.Items.Count * 100d).ToString() + "% Complete) ";
					// download the group to memory
					var tmp = strGroupList;
					int argintSCID = Conversions.ToInteger(tmp[intList, 0]);
					LoadFreqData(ref argintSCID, strGroupList[intList, 1], strTip);
					tmp[intList, 0] = argintSCID.ToString();
					My.MyProject.Application.DoEvents();
					// import that group into memory
					if (Conversions.ToDouble(strFreqData[0, 0]) != 0d)
					{
						ImportCurrentGroup(ref intSys, intGrp, ref intList);
						if (bRecycleGroup) // The old misc group was used to import these channels, so forget about the new one we made
						{
							intGrp -= 1;
						}
					}
					else // This group has no frequencies in, not getting imported, so back off the group counter
					{
						intGrp -= 1;

					}

				}
			}
			// assign a QK

			Disp("Finished importing of frequencies.");
			Module1.intCurrentGroup = 0;
			cmdImport.Enabled = true;

			My.MyProject.Forms.lblSiteNote.DrawSystemTree();
			My.MyProject.Forms.lblSiteNote.UpdateViewMode();

			Disp("Import complete");

		}

		public void CreateImportSys(ref short intSysNum)
		{
			// creates a default system for importing groups
			string strBuff;
			My.MyProject.Forms.lblSiteNote.blnSkipGroup = true;

			strBuff = Module1.GetFreeSysNum().ToString();
			if (strBuff == "-1")
			{
				Module1.intCurrentSys = 0;
				return;
			}
			My.MyProject.Forms.lblSiteNote.MakeNewConvSystem();
			My.MyProject.Forms.lblSiteNote.blnSkipGroup = false;
			strBuff = txtSysName.Text;

			// If more than one system is being imported, append a system number
			if (intSysNum > 1)
			{
				if (Strings.Len(strBuff) >= 16)
				{
					strBuff = Module1.Kompressor(ref strBuff);
				}
				if (Strings.Len(strBuff) >= 16)
				{
					strBuff = Strings.Left(strBuff, 15);
				}
				strBuff = strBuff + intSysNum;
			}
			string argstrInput = strBuff;
			Module1.varSite[Module1.intCurrentSys, 0, 0, 1] = Module1.Kompressor(ref argstrInput);
			Module1.varSite[Module1.intCurrentSys, 0, 0, 19] = strSysInfo[0];
			Module1.varSite[Module1.intCurrentSys, 0, 0, 20] = strSysInfo[1];
			Module1.varSite[Module1.intCurrentSys, 0, 0, 21] = strSysInfo[2];
			// Enable GPS by default if desired
			if (chkGPSDefault.Checked & Conversion.Val(strSysInfo[1]) != 0d & Conversion.Val(strSysInfo[0]) != 0d)
			{
				Module1.varSite[Module1.intCurrentSys, 0, 0, 22] = "1";
			}
		}
		public void ImportCurrentGroup(ref int intSys, int intGrp, ref int intGrp2)
		{
			// takes the currently loaded group in strgrouplist and dumps into the current system
			if (Module1.blnDebug == false)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 47327


							Input:
							On Error Resume Next

							 */
			if (intSys == 0)
				return;
			int intChan, intParam, intCnt;
			int intTotChan;
			string strDesc, strBuff, strDisp;
			var Buff = new string[3];
			bool bChanSel = true;
			strBuff = null;
			intTotChan = (int)Math.Round(Conversion.Val(strFreqData[0, 0]));
			bRecycleGroup = false;
			// SHould we compress a group with few channels into a misc group?
			if (chkMiscGroup.Checked & Conversion.Val(cmbNumMisc.Text) >= intTotChan)
			{
				Disp("Placing " + intTotChan + " channels from subcategory " + strGroupList[intGrp2, 1] + " into the Misc group");
				if (iMiscGroupIDX == -1) // create a misc group
				{
					iMiscGroupIDX = intGrp;
					Module1.varSite[intSys, intGrp, 0, 1] = "Misc";

					Module1.varSite[intSys, intGrp, 0, 10] = Module1.CreateGroupID();
				}
				else // put channels in the existing misc group
				{
					intGrp = iMiscGroupIDX;
					bRecycleGroup = true;

				} // group was reused so backoff the index variable
			}
			else // make a regular group
			{

				Module1.varSite[intSys, intGrp, 0, 10] = Module1.CreateGroupID();
				if (chkCompress.CheckState == 0)
				{
					int argChopMode = 0;
					Module1.varSite[intSys, intGrp, 0, 1] = Module1.MakeItKosherSilent(ref strGroupList[intGrp2, 1], ref argChopMode);
				}
				else
				{
					string localKompressor(ref int intGrp2) { var tmp = strGroupList; string argstrInput = tmp[intGrp2, 1]; var ret = Module1.Kompressor(ref argstrInput); return ret; }

					string argstrItem = localKompressor(ref intGrp2);
					Module1.varSite[intSys, intGrp, 0, 1] = Module1.MakeItKosher(ref argstrItem);
				}
			}
			Module1.varSite[intSys, intGrp, 0, 2] = "."; // qk
			Module1.varSite[intSys, intGrp, 0, 3] = 0.ToString(); // l/o
			Module1.varSite[intSys, intGrp, 0, 5] = 1.ToString(); // grouptype

			if (!string.IsNullOrEmpty(strGroupList[intGrp2, 2]))
			{
				// import GPS parameters
				Module1.varSite[intSys, intGrp, 0, 6] = strGroupList[intGrp2, 4];  // lat
				Module1.varSite[intSys, intGrp, 0, 7] = strGroupList[intGrp2, 5];   // long
				if (Conversion.Val(strGroupList[intGrp2, 4]) == 0d & Conversion.Val(strGroupList[intGrp2, 5]) == 0d & Conversion.Val(strSysInfo[0]) != 0d)
				{
					Disp("No GPS info available for group " + Module1.varSite[intSys, intGrp, 0, 1] + " - importing info from main system.");
					Module1.varSite[intSys, intGrp, 0, 6] = strSysInfo[0];
					Module1.varSite[intSys, intGrp, 0, 7] = strSysInfo[1];

					strGroupList[intGrp2, 2] = strSysInfo[2];
				}
				if (Conversion.Val(strGroupList[intGrp2, 2]) > 125d)
				{
					strGroupList[intGrp2, 2] = "125";
				}
				else if (Conversion.Val(strGroupList[intGrp2, 2]) < 1d)
				{
					strGroupList[intGrp2, 2] = "1";
				}
				// Enable GPS by default if desired
				if (chkGPSDefault.Checked & Conversion.Val(Module1.varSite[intSys, intGrp, 0, 6]) != 0d & Conversion.Val(Module1.varSite[intSys, intGrp, 0, 7]) != 0d)
				{
					Module1.varSite[intSys, intGrp, 0, 9] = "1";
				}
				Module1.varSite[intSys, intGrp, 0, 8] = GPS.MakeItKosherGPSRange(strGroupList[intGrp2, 2]); // range
			}

			Module1.intCurrentGroup = intGrp;
			var loopTo = intTotChan;
			for (intCnt = 1; intCnt <= loopTo; intCnt++)
			{
				// skip digital channels if told to do so
				bChanSel = true;
				if ((int)chkSkipDig.CheckState == 1 & strFreqData[intCnt, 14] == "2") // skip digital channels if not wanted
				{
					bChanSel = false;
				}
				else if (chkSkipMode.Checked) // skip channels with incompatible modulation if not wanted
				{
					if (strFreqData[intCnt, 14] != "1" & strFreqData[intCnt, 14] != "3" & strFreqData[intCnt, 14] != "4")
					{
						bChanSel = false;
					}

				}

				if (bChanSel)
				{
					intChan = Module1.InsertChan(ref strBuff, true);
					strBuff = Module1.varSite[intSys, intGrp, 0, 10];
					if (intChan > 0)
					{
						for (intParam = 2; intParam <= 15; intParam++)
						{
							Module1.ChanInfo[intChan, intParam] = strFreqData[intCnt, intParam];
							if (Module1.ChanInfo[intChan, 9] == "0" & Module1.ChanInfo[intChan, 12] != "2") // set audio type
							{
								Module1.ChanInfo[intChan, 12] = "0"; // no ctcss but mode still on analog=all
							}
						}

						// manipulate name
						strDesc = strFreqData[intCnt, 1]; // orig name
						strDisp = strFreqData[intCnt, 10]; // display name
						if ((int)chkDisp.CheckState == 1 & !string.IsNullOrEmpty(strDisp))
						{
							Module1.ChanInfo[intChan, 1] = strDisp;
							Module1.ChanInfo[intChan, 14] = strDesc;
						}
						else
						{
							Module1.ChanInfo[intChan, 1] = strDesc;
							Module1.ChanInfo[intChan, 14] = "";
						}
						if ((int)chkCompress.CheckState == 1)
						{

							Module1.ChanInfo[intChan, 1] = Module1.Kompressor(ref Module1.ChanInfo[intChan, 1]);
						}
						else
						{

							int argChopMode1 = 0;
							Module1.ChanInfo[intChan, 1] = Module1.MakeItKosherSilent(ref Module1.ChanInfo[intChan, 1], ref argChopMode1);
						}
						if ((int)chkDescComm.CheckState == 1 & Strings.Len(strDesc) > 16)
						{
							Module1.ChanInfo[intChan, 14] = Module1.ChanInfo[intChan, 14] + " " + strDesc;
						}
						int argChopMode2 = 3;
						Module1.ChanInfo[intChan, 14] = Module1.MakeItKosherSilent(ref Module1.ChanInfo[intChan, 14], ref argChopMode2);
						Module1.ChanInfo[intChan, 10] = strBuff; // reset group id
						Module1.ChanInfo[intChan, 3] = "1"; // tape out on
					}

					else
					{
						Interaction.MsgBox("Insufficient memory is available to import any more channels. Aborting");
						intCnt = intTotChan;
					} // intchan>0
				} // skip channel
			}

		}

		private void cmdJumpHome_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
			// retrieves home settings and applies them
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 54865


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
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 56351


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

			WindowState = FormWindowState.Minimized;

		}

		private void cmdSiteChkAll_Click(object eventSender, EventArgs eventArgs)
		{
			short index = cmdSiteChkAll.GetIndex((Button)eventSender);
			int intitem, intCnt;
			switch (index)
			{
				case 2:
					{
						var withBlock = lstGroup;
						intCnt = withBlock.Items.Count - 1;
						var loopTo = intCnt;
						for (intitem = 0; intitem <= loopTo; intitem++)
							withBlock.SetItemChecked(intitem, true);
					}

					break;
				default:
					{
						var withBlock1 = lstGroup;
						intCnt = withBlock1.Items.Count - 1;
						var loopTo1 = intCnt;
						for (intitem = 0; intitem <= loopTo1; intitem++)
							withBlock1.SetItemChecked(intitem, false);
					}

					break;
			}
		}
		public void RecallHist(string strID)
		{
			// Loads an item references in history
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 58506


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
			if (cmbProvAgency.SelectedIndex >= 0) // province wide agency
			{
				intSysID = Conversions.ToInteger(strPrAgency[cmbProvAgency.SelectedIndex, 0]);

				if (intSysID < 1)
				{
					Interaction.MsgBox("Sorry, but no system is currently available for viewing.");
					return;
				}
				strSite = SrcRoot + "?aid=" + intSysID;
			}
			else if (cmbCntAgency.SelectedIndex >= 0)  // a county level agency
			{
				intSysID = Conversions.ToInteger(strCntAgency[cmbCntAgency.SelectedIndex, 0]);

				if (intSysID < 1)
				{
					Interaction.MsgBox("Sorry, but no system is currently available for viewing.");
					return;
				}
				strSite = SrcRoot + "?aid=" + intSysID;
			}
			else if (cmbCounty.SelectedIndex >= 0)  // an entire county
			{
				intSysID = Conversions.ToInteger(strCounty[cmbCounty.SelectedIndex, 0]);

				if (intSysID < 1)
				{
					Interaction.MsgBox("Sorry, but no system is currently available for viewing.");
					return;
				}
				strSite = SrcRoot + "?ctid=" + intSysID;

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
				// frmSystemEditor.WindowState = System.Windows.Forms.FormWindowState.Minimized
			}
		}



		private void cmdChkAll_Click(object sender, EventArgs e)
		{
			int intitem;
			{
				var withBlock = lstGroup;
				var loopTo = withBlock.Items.Count - 1;
				for (intitem = 0; intitem <= loopTo; intitem++)
					withBlock.SetItemChecked(intitem, true);
			}
		}

		private void cmdChkNone_Click(object sender, EventArgs e)
		{
			int intitem;
			{
				var withBlock = lstGroup;
				var loopTo = withBlock.Items.Count - 1;
				for (intitem = 0; intitem <= loopTo; intitem++)
					withBlock.SetItemChecked(intitem, false);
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
		public void SaveHistory(string strDesc, string strKey)
		{
			// Once a country/place is selected, add it to the history already if it isn't there
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 64704


							Input:
							On Error Resume Next

							 */
			var NameArray = new string[5];
			var KeyArray = new string[5];
			int intCnt;
			bool blnFound = false;
			int intPos = 0;
			NameArray[0] = Interaction.GetSetting("FreeSCAN", "Settings", "Hist0", "");
			NameArray[1] = Interaction.GetSetting("FreeSCAN", "Settings", "Hist1", "");
			NameArray[2] = Interaction.GetSetting("FreeSCAN", "Settings", "Hist2", "");
			NameArray[3] = Interaction.GetSetting("FreeSCAN", "Settings", "Hist3", "");
			NameArray[4] = Interaction.GetSetting("FreeSCAN", "Settings", "Hist4", "");
			KeyArray[0] = Interaction.GetSetting("FreeSCAN", "Settings", "Key0", "");
			KeyArray[1] = Interaction.GetSetting("FreeSCAN", "Settings", "Key1", "");
			KeyArray[2] = Interaction.GetSetting("FreeSCAN", "Settings", "Key2", "");
			KeyArray[3] = Interaction.GetSetting("FreeSCAN", "Settings", "Key3", "");
			KeyArray[4] = Interaction.GetSetting("FreeSCAN", "Settings", "Key4", "");
			// is this already in history? then exity
			for (intCnt = 0; intCnt <= 4; intCnt++)
			{
				if ((strDesc ?? "") == (NameArray[intCnt] ?? ""))
				{
					return;
				}
			}
			// its not in the history, so push everything down by one then overwrite the last entry
			for (intCnt = 4; intCnt >= 1; intCnt -= 1)
			{
				KeyArray[intCnt] = KeyArray[intCnt - 1];
				NameArray[intCnt] = NameArray[intCnt - 1];
			}
			NameArray[0] = strDesc;
			KeyArray[0] = strKey;

			// Save to registry
			for (intCnt = 0; intCnt <= 4; intCnt++)
			{
				Interaction.SaveSetting("FreeSCAN", "Settings", "Hist" + intCnt.ToString(), NameArray[intCnt]);
				Interaction.SaveSetting("FreeSCAN", "Settings", "Key" + intCnt.ToString(), KeyArray[intCnt]);
			}
			// Reload the history menu
			if (Visible)
			{
				LoadHistory();
			}
			else if (My.MyProject.Forms.frmRRTrn.Visible)
			{
				My.MyProject.Forms.frmRRTrn.LoadHistory();
			}

		}

		private void ClearAllHistoryToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// Erases history
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 67362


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

		private void frmRRCon_Load(object sender, EventArgs e)
		{
			string iBuff;
			int cnt;
			// Load the history menu

			try
			{
				LoadHistory();
				iBuff = Interaction.GetSetting("FreeSCAN", "Settings", "MiscGroup", "0");
				if (iBuff == "0")
				{
					chkMiscGroup.Checked = false;
				}
				else
				{
					chkMiscGroup.Checked = true;
				}

				iBuff = Interaction.GetSetting("FreeSCAN", "Settings", "MiscGroupIDX", "1");
				if (Conversion.Val(iBuff) > -1 & Conversion.Val(iBuff) <= cmbNumMisc.Items.Count)
				{
					cmbNumMisc.SelectedIndex = (int)Math.Round(Conversion.Val(iBuff));
				}
				cmbQK.Items.Clear();
				cmbQK.Items.Add(".");
				for (cnt = 0; cnt <= 99; cnt++)
					cmbQK.Items.Add(cnt.ToString());
				cmbQK.SelectedIndex = 0;
			}
			catch (Exception ex)
			{
				Console.WriteLine("RRConLoadEvent: " + ex.Message);
			}
		}

		private void _StatusBar_Panel1_Click(object sender, EventArgs e)
		{

		}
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
		public void SaveSkipTagSelectionConv()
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
			SaveSkipTagSelectionConv();

		}

		private void lstTag_MouseUp(object sender, MouseEventArgs e)
		{
			SaveSkipTagSelectionConv();

		}

		private void chkMiscGroup_CheckedChanged(object sender, EventArgs e)
		{
			// Save to registry
			Interaction.SaveSetting("FreeSCAN", "Settings", "MiscGroup", ((int)chkMiscGroup.CheckState).ToString());
		}

		private void cmbNumMisc_SelectedIndexChanged(object sender, EventArgs e)
		{
			// Save setting
			Interaction.SaveSetting("FreeSCAN", "Settings", "MiscGroupIDX", cmbNumMisc.SelectedIndex.ToString());
		}

		private void cmdPrevFreq_Click(object sender, EventArgs e)
		{

		}

		private void cmdFindQK_Click(object sender, EventArgs e)
		{
			try
			{
				cmbQK.Text = Module1.FindFreeQK().ToString();
			}
			catch (Exception ex)
			{
				Console.WriteLine("RRCONV:CMDFINDQK: " + ex.Message);
			}
		}
	}
}