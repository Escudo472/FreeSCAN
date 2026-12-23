using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmGPS : Form
	{
		private string[] Coords = new string[2]; // 0=latitude, 1=longitude
		private const int SmallSize = 341; // size of window when map invisible
		public const int LargeSize = 800; // size of window when map visible
		public void LoadCoords()
		{
			// Retrieves user entered coordinates
			// sanitizes, validates and saves
			// lat long to coords array
			Coords[0] = null;
			Coords[1] = null;
			string sBuff;
			string[] sPoint;
			bool Validate = true;
			double DVal;
			sBuff = txtGPS.Text;
			if (Strings.Len(sBuff) < 3)
			{
				Validate = false;
			}
			if (Strings.InStr(sBuff, ",") == 0)
			{
				Validate = false;
			}
			sPoint = Strings.Split(sBuff, ",");
			if (Module1.SafeUBound(sPoint) != 1)
			{
				Validate = false;
			}
			if (!Validate)
			{
				Interaction.MsgBox("Invalid coordinates entered. Try again following the example. Use decimal format only.", MsgBoxStyle.Exclamation, "Invalid Input");
				return;
			}
			sPoint[0] = Conversion.Val(sPoint[0]).ToString();
			sPoint[1] = Conversion.Val(sPoint[1]).ToString();

			// Validate ranges
			// Longitude
			DVal = Conversions.ToDouble(sPoint[1]);
			if (DVal > 180d | DVal < -180)
			{
				Validate = false;
			}
			DVal = Conversions.ToDouble(sPoint[0]); // latitude
			if (DVal > 90d | DVal < -90)
			{
				Validate = false;
			}


			// save the cleaned up coordinates
			Coords[0] = sPoint[0];
			Coords[1] = sPoint[1];
		}

		private void cmdApplyGPS_Click(object eventSender, EventArgs eventArgs)
		{
			LoadCoords();
			if (string.IsNullOrEmpty(Coords[0]))
				return;
			Coords[0] = Conversion.Val(Coords[0]).ToString(); // * 1000000
			Coords[1] = Conversion.Val(Coords[1]).ToString(); // * 1000000
			string Lat, Lon;
			Lat = GPS.DecToDMS(Conversions.ToSingle(Coords[0]), true);
			Lon = GPS.DecToDMS(Conversions.ToSingle(Coords[1]), false);
			Lat = Strings.Replace(Lat, ".", null);
			Lon = Strings.Replace(Lon, ".", null);
			Visible = false;
			if (My.MyProject.Forms.lblSiteNote.Enabled == false & My.MyProject.Forms.lblSiteNote.frmSiteOptConv[0].Visible == true)
			{
				My.MyProject.Forms.lblSiteNote.Enabled = true;
				My.MyProject.Forms.lblSiteNote.Activate();
				// save coordinates to memory			
				Module1.varSite[Module1.intCurrentSys, 0, 0, 19] = Lat;
				Module1.varSite[Module1.intCurrentSys, 0, 0, 20] = Lon;
				Module1.varSite[Module1.intCurrentSys, 0, 0, 21] = cmbRange.Text;
				{
					var withBlock = My.MyProject.Forms.lblSiteNote;
					withBlock.lblSysLong.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 20]);
					withBlock.lblSysLat.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, 0, 0, 19]);
					withBlock.lblSysRange.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, 0, 0, 21]) + " Miles";
					string argintMessage = "GPS Coordinates updated.";
					withBlock.DispStat(ref argintMessage);
				}
			}
			else if (My.MyProject.Forms.lblSiteNote.Enabled == false & My.MyProject.Forms.lblSiteNote.tabTrunkSite.Visible)
			{
				// edit for a trunk site
				My.MyProject.Forms.lblSiteNote.Enabled = true;
				My.MyProject.Forms.lblSiteNote.Activate();
				// save coordinates to memory			
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 13] = Lat;
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 14] = Lon;
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 15] = cmbRange.Text;
				{
					var withBlock1 = My.MyProject.Forms.lblSiteNote;
					withBlock1.lblTrnLong.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 14]);
					withBlock1.lblTrnLat.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 13]);
					withBlock1.lblTrnRange.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 15]) + " Miles";
					string argintMessage1 = "GPS Coordinates updated.";
					withBlock1.DispStat(ref argintMessage1);
				}
			}
			else if (My.MyProject.Forms.lblSiteNote.grdTGID.Visible)
			{
				// edit for a trunk site
				My.MyProject.Forms.lblSiteNote.Enabled = true;
				My.MyProject.Forms.lblSiteNote.Activate();
				// save coordinates to memory
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6] = Lat;
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7] = Lon;
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8] = cmbRange.Text;
				{
					var withBlock2 = My.MyProject.Forms.lblSiteNote;
					withBlock2.lblTGIDLong.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7]);
					withBlock2.lblTGIDLat.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6]);
					withBlock2.lblTGIDRange.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8]) + " Miles";
					string argintMessage2 = "GPS Coordinates updated.";
					withBlock2.DispStat(ref argintMessage2);
				}
			}
			else if (My.MyProject.Forms.lblSiteNote.grdConvChan.Visible)
			{
				// edit for a conventional group
				My.MyProject.Forms.lblSiteNote.Enabled = true;
				My.MyProject.Forms.lblSiteNote.Activate();
				// save coordinates to memory
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6] = Lat;
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7] = Lon;
				Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8] = cmbRange.Text;
				{
					var withBlock3 = My.MyProject.Forms.lblSiteNote;
					withBlock3.lblCnvGrpLong.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 7]);
					withBlock3.lblCnvGrpLat.Text = GPS.FormatDMS(ref Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 6]);
					withBlock3.lblCnvGrpRange.Text = Conversion.Val(Module1.varSite[Module1.intCurrentSys, Module1.intCurrentGroup, 0, 8]) + " Miles";
					string argintMessage3 = "GPS Coordinates updated.";
					withBlock3.DispStat(ref argintMessage3);
				}
			}
			My.MyProject.Forms.lblSiteNote.Enabled = true;
			Module1.MarkChange();
		}

		private void cmdCancelGPS_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			if (My.MyProject.Forms.lblSiteNote.Enabled == false & My.MyProject.Forms.lblSiteNote.Visible == true)
			{
				My.MyProject.Forms.lblSiteNote.Enabled = true;
				My.MyProject.Forms.lblSiteNote.Activate();
			}
		}

		private void cmdViewStreet_Click(object sender, EventArgs e)
		{
			string strLat, strLong;
			strLat = lblZIPLat.Text;
			strLong = lblZIPLong.Text;
			if (Information.IsNumeric(strLat) & Information.IsNumeric(strLong))
			{
				GPS.GoogleViewDEG(strLat, strLong, 0.ToString());
			}
			else
			{
				Interaction.MsgBox("FreeSCAN does not have a valid Lat/Long address to lookup");
			}
		}

		private void cmdViewDMS_Click(object sender, EventArgs e)
		{
			// Views the current location in google maps

			LoadCoords();
			if (string.IsNullOrEmpty(Coords[0]))
			{
				return;
			}

			GPS.GoogleViewDEG(Coords[0], Coords[1], cmbRange.Text);

		}

		private void cmdLookUpStreet_Click(object sender, EventArgs e)
		{

			string strBody;
			var strAdd = new string[6];
			string strGAddress = null;
			string strTarget;
			string strLat = null;
			string strLong = null;
			string[] strline;
			string strBuff;
			int intLine;
			bool blnValidated;
			strTarget = Strings.Trim(txtAdd0.Text);
			strAdd[5] = "http://maps.googleapis.com/maps/api/geocode/xml?address=STRADD&sensor=false";
			lblGoogleAddress.Text = "Working...";
			cmdLookUpStreet.Enabled = false;
			// if a zip code was used, we use that only
			MiniWeb.Url = new Uri("about:blank");
			int argChopMode = 2;
			strTarget = Module1.MakeItKosherSilent(ref strTarget, ref argChopMode);
			strTarget = Strings.Replace(strTarget, "\r", ",");
			strTarget = Strings.Replace(strTarget, " ", "+");
			strAdd[5] = Strings.Replace(strAdd[5], "STRADD", strTarget); // build the google web address

			try
			{
				MiniWeb.Url = new Uri(strAdd[5]);
				// MiniWeb.Url = New Uri(strAdd(5))
				MiniWeb.Refresh();

				My.MyProject.Application.DoEvents();
				System.Threading.Thread.Sleep(2000);
				My.MyProject.Application.DoEvents();
				if (MiniWeb.ReadyState == WebBrowserReadyState.Loading | MiniWeb.IsBusy)
				{
					System.Threading.Thread.Sleep(3000);
					lblGoogleAddress.Text = "Working...Working...";
				}
				if (MiniWeb.ReadyState == WebBrowserReadyState.Loading)
				{
					System.Threading.Thread.Sleep(3000);
					lblGoogleAddress.Text = "Working...Working...Working...";
				}
				My.MyProject.Application.DoEvents();
				strBody = null;
				for (intLine = 0; intLine <= 20; intLine++)
				{
					My.MyProject.Application.DoEvents();
					// wait up to 5 seconds
					if (!MiniWeb.IsBusy)
					{
						strBody = MiniWeb.Document.Body.InnerText;
					}
					if (!string.IsNullOrEmpty(strBody))
					{
						break;
					}
					else
					{
						System.Threading.Thread.Sleep(500);
					}
				}
				My.MyProject.Application.DoEvents();
				if (string.IsNullOrEmpty(strBody))
				{
					strBody = MiniWeb.Document.Body.InnerText;
				}
			}
			// If blnDebug Then txtAdd0.Text = strBody
			catch (Exception ex)
			{
				Interaction.MsgBox("FreeSCAN was unable to download from Google. Check your Internet connection, address, and try again. (" + ex.Message + ")");
				cmdLookUpStreet.Enabled = true;
				return;
			}
			// Parse the stuff we want     
			cmdLookUpStreet.Enabled = true;
			strline = Strings.Split(strBody, "\r");
			bool LatOK = false;
			bool LongOK = false;
			bool AddrOK = false;
			var loopTo = Information.UBound(strline);
			for (intLine = 0; intLine <= loopTo; intLine++)
			{
				strBuff = strline[intLine];
				if (Strings.InStr(strBuff, "<lat>") != 0 & !LatOK)
				{
					int argChopMode1 = 2;
					strLat = Module1.MakeItKosherSilent(ref strBuff, ref argChopMode1);
					strLat = Strings.Replace(strLat, "<lat>", "");
					strLat = Strings.Replace(strLat, "</lat>", "");
					strLat = Strings.Trim(strLat);
					LatOK = true;
				}
				else if (Strings.InStr(strBuff, "<lng>") != 0 & !LongOK)
				{
					int argChopMode2 = 2;
					strLong = Module1.MakeItKosherSilent(ref strBuff, ref argChopMode2);
					strLong = Strings.Replace(strLong, "<lng>", "");
					strLong = Strings.Replace(strLong, "</lng>", "");
					strLong = Strings.Trim(strLong);
					LongOK = true;
				}
				else if (Strings.InStr(strBuff, "<formatted_address>") != 0)
				{
					// get the google address
					strGAddress = Strings.Trim(strBuff);
					int argChopMode3 = 2;
					strGAddress = Module1.MakeItKosherSilent(ref strGAddress, ref argChopMode3);
					strGAddress = Strings.Replace(strGAddress, "<formatted_address>", "");
					strGAddress = Strings.Replace(strGAddress, "</formatted_address>", "");
					AddrOK = true;
				}
				if (LatOK & LongOK & AddrOK)
				{
					intLine = Information.UBound(strline);
				}
			}

			// validate the information as correct
			blnValidated = true;
			if (Strings.Len(strGAddress) < 3 | Strings.Len(strLat) < 5 | Strings.Len(strLong) < 5)
			{
				blnValidated = false;
			}
			if (Information.IsNumeric(strLat) == false | Information.IsNumeric(strLong) == false)
			{
				blnValidated = false;
			}
			if (blnValidated)
			{
				// strLat = strLat
				// strLong = (strLong)
				lblZIPLat.Text = strLat;
				lblZIPLong.Text = strLong;
				lblGoogleAddress.Text = strGAddress;
			}
			else
			{
				lblZIPLat.Text = "?";
				lblZIPLong.Text = "?";
				lblGoogleAddress.Text = "Could not locate address";
			}


		}

		private void cmdConvertToDMS_Click(object sender, EventArgs e)
		{
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 16461


							Input:
							On Error Resume Next

							 */
			if (string.IsNullOrEmpty(txtLongDEC.Text) | string.IsNullOrEmpty(txtLatDEC.Text))
			{
				Interaction.MsgBox("Please specify both latitude and longtitude before converting");
			}
			lblDMSLong.Text = GPS.DecToDMS((float)Conversion.Val(txtLongDEC.Text), false);
			lblDMSLat.Text = GPS.DecToDMS((float)Conversion.Val(txtLatDEC.Text), true);
		}

		private void cmdViewDeg_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(txtLatDEC.Text) | string.IsNullOrEmpty(txtLongDEC.Text))
			{
				Interaction.MsgBox("Please enter the Latitude & Longtitude you wish to view.");
				txtLatDEC.Focus();
				return;
			}
			GPS.GoogleViewDEG(txtLatDEC.Text, txtLongDEC.Text, cmbRange.Text);
		}

		private void cmdImportStreet_Click(object sender, EventArgs e)
		{
			string strLat;
			string strLong;
			strLong = Conversion.Val(lblZIPLong.Text).ToString();
			strLat = Conversion.Val(lblZIPLat.Text).ToString();
			// cmbLat.Text = Strings.Right(strLat, 1)
			// cmbLong.Text = Strings.Right(strLong, 1)
			txtGPS.Text = strLat + ", " + strLong;
			// txtLongDMS.Text = Strings.Left(strLong, Len(strLong) - 1)
			// txtLatDMS.Text = Strings.Left(strLat, Len(strLat) - 1)
		}

		private void cmdImportDec_Click(object sender, EventArgs e)
		{
			string strLat;
			string strLong;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 18456


							Input:
							On Error Resume Next

							 */
			strLong = GPS.DecToDMS((float)Conversion.Val(txtLongDEC.Text), false);
			strLat = GPS.DecToDMS((float)Conversion.Val(txtLatDEC.Text), true);
			cmbLat.Text = Strings.Right(strLat, 1);
			cmbLong.Text = Strings.Right(strLong, 1);

			txtLongDMS.Text = Strings.Left(strLong, Strings.Len(strLong) - 1);
			txtLatDMS.Text = Strings.Left(strLat, Strings.Len(strLat) - 1);
		}

		private void frmGPS_FormClosing(object sender, FormClosingEventArgs e)
		{
			My.MyProject.Forms.lblSiteNote.Enabled = true;
			Width = SmallSize;
		}



		private void frmGPS_Load(object sender, EventArgs e)
		{

		}

		private void frmGPS_VisibleChanged(object sender, EventArgs e)
		{
			Width = SmallSize;
			cmdShrink.Visible = false;
		}

		private void cmdShrink_Click(object sender, EventArgs e)
		{
			if (Width > SmallSize)
			{
				TmrClose.Enabled = true;
			}
		}

		private void Timer1_Tick(object sender, EventArgs e)
		{
			if (!Module1.blnDebug)
				;

			// Shrinks the Window down by 10% every time
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 20256


							Input:
							On Error Resume Next

							 */
			int iCycle, iSize, iStep;
			iSize = Width;
			iStep = (int)Math.Round(Conversion.Int((Width - SmallSize) * 0.85d));
			iStep = SmallSize + iStep;
			Width = iStep;
			if (Width == SmallSize | Width - SmallSize < 15)
			{
				Width = SmallSize;
				TmrClose.Enabled = false;
				cmdShrink.Visible = false;
				WebSee.Visible = false;
			}
		}

		private void TmrOpen_Tick(object sender, EventArgs e)
		{
			if (!Module1.blnDebug)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 21105


							Input:
							On Error Resume Next

							 */
			if (Width == LargeSize)
			{
				TmrOpen.Enabled = false;
				WebSee.Visible = true;
				return;
			}
			// Inceases the Window up by 10% every time
			int iCycle, iSize, iStep;
			iSize = Width;
			iStep = (int)Math.Round(Conversion.Int((LargeSize - Width) * 0.22d));
			if (iStep < 5)
				iStep = 5;
			iStep = Width + iStep;
			if (iStep > LargeSize)
				iStep = LargeSize;
			Width = iStep;
			cmdShrink.Visible = true;
			if (Width >= LargeSize | LargeSize - Width < 10)
			{
				Width = LargeSize;
				TmrOpen.Enabled = false;

				WebSee.Visible = true;
			}
			My.MyProject.Application.DoEvents();
		}
	}
}