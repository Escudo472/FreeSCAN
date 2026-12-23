using System;
using System.IO;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	static class GPS
	{
		public const string DefaultLat = "00000000N";
		public const string DefaultLong = "00000000E";
		public static string DecToDMS(float Decimal_Deg, bool blnLat)
		{
			string DecToDMSRet = default;
			int Degrees;
			float Minutes;
			float Seconds;
			float MiliSecond;
			string strDir;
			// accepts an angle formatted as a decimal value and converts it to a text value displayed in degrees, minutes, and seconds.
			// Set degree to Integer of Argument Passed
			if (Decimal_Deg < 0f & blnLat == true)
			{
				strDir = "S";
			}
			else if (Decimal_Deg >= 0f & blnLat == true)
			{
				strDir = "N";
			}
			else if (Decimal_Deg <= 0f & !blnLat)
			{
				strDir = "W";
			}
			else
			{
				strDir = "E";
			}
			if (Decimal_Deg < 0f)
				Decimal_Deg = Decimal_Deg * -1;
			Degrees = (int)Math.Round(Conversion.Int(Decimal_Deg));   // double conversion because Cint rounds UP

			// Set minutes to 60 times the number to the right
			// of the decimal for the variable Decimal_Deg
			Minutes = (Decimal_Deg - Conversion.Int(Degrees)) * 60f;
			// Set seconds to 60 times the number to the right of the
			// decimal for the variable Minute

			Seconds = (Minutes - Conversion.Int(Minutes)) * 60f;
			MiliSecond = (Seconds - Conversion.Int(Seconds)) * 100f;

			if (MiliSecond >= 100f)
			{
				Seconds += 1f;
				MiliSecond -= 100f;
			}

			if (Seconds >= 60f)
			{
				Seconds -= 60f;
				Minutes += 1f;
			}
			if (Minutes >= 60f)
			{
				Minutes -= 60f;
				Degrees += 1;
			}
			// Returns the Result of degree conversion
			// (for example, 10.46 = 10~ 27  ' 36")

			DecToDMSRet = Strings.Format(Degrees, "000") + "." + Strings.Format(Conversion.Int(Minutes), "00") + Strings.Format(Conversion.Int(Seconds), "00") + Strings.Format(Conversion.Int(MiliSecond), "00") + strDir;
			return DecToDMSRet;

		}
		public static string DMSToDec(string Degree_Deg)
		{
			string DMSToDecRet = default;
			// Declare the variables to be double precision floating-point.
			double degrees;
			double minutes;
			double seconds;
			string strDir;
			int intPrecision;
			double miliSeconds;
			int intMult = 0;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2783


							Input:
							On Error Resume Next

							 */
			strDir = Strings.Right(Degree_Deg, 1);
			if (strDir == "S") // returns a negative number
			{
				intMult = -1;
			}
			else if (strDir == "W")
			{
				intMult = -1;
			}
			else if (strDir == "N" | strDir == "E")
			{
				intMult = 1;
			}
			if (intMult != 0)  // chop off the last letter
			{
				Degree_Deg = Strings.Left(Degree_Deg, Strings.Len(Degree_Deg) - 1);
			}
			if (Conversion.Val(Degree_Deg) > 10000d)
			{
				Degree_Deg = (Conversion.Val(Degree_Deg) / 1000000d).ToString();
			}
			Degree_Deg = Strings.Format(Conversion.Val(Degree_Deg), @"00.00\'0000");
			// Set degree to value before "°" of Argument Passed.
			if (Strings.InStr(Degree_Deg, "'") == 0)
			{
				// garbage input? abort
				DMSToDecRet = "0.00000000";
				return DMSToDecRet;
			}
			degrees = Conversions.ToDouble(Strings.Left(Degree_Deg, Strings.InStr(Degree_Deg, ".") - 1));
			// Set minutes to the value between the "°" and the "'"
			// of the text string for the variable Degree_Deg divided by
			// 60. The Val function converts the text string to a number.
			minutes = Conversions.ToInteger(Mod996.OldMid(Degree_Deg, Strings.InStr(Degree_Deg, ".") + 1, 2));
			minutes = minutes / 60d;
			// minutes = OldMid(Degree_Deg, InStr(Degree_Deg, ".") + 2, 2)
			// Set seconds to the number to the right of "'" that is
			// converted to a value and then divided by 3600.

			seconds = Conversions.ToInteger(Mod996.OldMid(Degree_Deg, Strings.InStr(Degree_Deg, "'") + 1, 4));
			seconds = seconds / 3600d;
			seconds = seconds / 100d;



			DMSToDecRet = (degrees + minutes + seconds).ToString();
			if (intMult == -1)
			{
				DMSToDecRet = (Conversions.ToDouble(DMSToDecRet) * -1).ToString();
			}

			return DMSToDecRet;
		}
		public static void GoogleViewDEG(string strLat, string strLong, string strRange)
		{
			// Opens a new thingy in google
			string strPage;
			string TempDir;
			int intFile;
			StreamWriter objStreamWriter;
			string ShellCode;
			string strTitle;
			int ZoomLevel;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 5451


							Input:
							On Error Resume Next

							 */
			if (Module1.intCurrentGroup != 0)
			{
				strTitle = My.MyProject.Forms.lblSiteNote.SiteKey(ref Module1.intCurrentSys, ref Module1.intCurrentGroup);
			}
			else
			{
				strTitle = My.MyProject.Forms.lblSiteNote.SysKey(ref Module1.intCurrentSys);

			}
			My.MyProject.Forms.frmGPS.TmrOpen.Enabled = true;
			My.MyProject.Application.DoEvents();
			// frmGPS.lblLoc.Text = strTitle
			strTitle += " - Google Maps provided by FreeSCAN";
			// TempDir = System.Environment.CurrentDirectory & "\fs-234683723-12332.htm"
			TempDir = Module1.GetTempFileName() + ".html";
			string C = "\r";
			strPage = My.Resources.Resources.GPSView.ToString();

			// setup zoom level, depending on range
			if (Conversion.Val(strRange) == 0d)
			{
				ZoomLevel = 15;
			}
			else if (Conversion.Val(strRange) < 6d)
			{
				ZoomLevel = 11;
			}
			else if (Conversion.Val(strRange) <= 15d)
			{
				ZoomLevel = 10;
			}
			else if (Conversion.Val(strRange) <= 30d)
			{
				ZoomLevel = 8;
			}
			else if (Conversion.Val(strRange) < 50d)
			{
				ZoomLevel = 7;
			}
			else if (Conversion.Val(strRange) <= 70d)
			{
				ZoomLevel = 6;
			}
			else
			{
				ZoomLevel = 5;
			}

			strPage = Strings.Replace(strPage, "DBLQUOTE", "\"");
			strPage = Strings.Replace(strPage, "LATSPEC", strLat);
			strPage = Strings.Replace(strPage, "LONGSPEC", strLong);
			strPage = Strings.Replace(strPage, "RADIUS_MILES", (Conversion.Val(strRange) * 1.60934d).ToString());
			strPage = Strings.Replace(strPage, "TITLEBARSPEC", strTitle);
			strPage = Strings.Replace(strPage, "GPSZOOMLEVEL", ZoomLevel.ToString());
			objStreamWriter = new StreamWriter(TempDir);
			objStreamWriter.WriteLine(strPage);
			Console.WriteLine("GPs.VB:GoogleViewDeg:Saved file to " + TempDir);
			objStreamWriter.Close();

			My.MyProject.Forms.frmGPS.WebSee.Url = new Uri(TempDir);


		}

		public static void LoadGPS(ref string strLat, ref string strLong, ref string strRange)
		{
			// Loads the appropiate dimension into the GPS box for editing
			// start with lat


			double dblLoc;
			string sbuff;
			string sText;
			if (Module1.blnDebug == false)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 8441


							Input:
							On Error Resume Next

							 */
			sbuff = DMSToDec(strLat);

			sText = Strings.Format(Conversion.Val(sbuff), "00.000000") + ", ";

			sbuff = DMSToDec(strLong);

			sText += Strings.Format(Conversion.Val(sbuff), "00.000000");
			My.MyProject.Forms.frmGPS.txtGPS.Text = sText;
			My.MyProject.Forms.frmGPS.cmbRange.Text = Strings.Format(Conversion.Val(strRange), "##0.0");
		}
		public static string FormatDMS(ref string strCO)
		{
			string FormatDMSRet = default;
			// this function takes co-ordinates stored in rad format and converts them to something more presentable
			double dblLoc;
			// Dim strLat As String, strRet As String
			// Dim strMinutes As String
			// Dim strSeconds As String
			// Dim intOffset As Integer
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 9513


							Input:
							On Error Resume Next

							 */
			FormatDMSRet = "";
			// If Len(strCO) = 10 Then
			// NORMAL FORMATTING
			// strMinutes = Strings.Left(strCO, 3)
			// strSeconds = OldMid(strCO, 4, 6)
			// FormatDMS = strMinutes & "." & strSeconds & Right(strCO, 1)
			dblLoc = Conversion.Val(strCO);
			if (Strings.Len(dblLoc) == 10)
			{
				dblLoc = dblLoc / 10000000d;
			}
			else
			{
				dblLoc = dblLoc / 1000000d;
			}
			FormatDMSRet = Strings.Format(dblLoc, "#00.000000") + Strings.Right(strCO, 1);
			return FormatDMSRet;
			// ElseIf Len(strCO) = 9 Then
			// dblLoc = CDbl(Val(strCO))
			// strLat = CStr(dblLoc)
			// strMinutes = Strings.Left(strCO, 2)
			// strSeconds = OldMid(strLat, 3, 6)
			// FormatDMS = strMinutes & "." & strSeconds & Right(strCO, 1)
			// End If
		}

		public static string MakeItKosherGPS(ref string strCO, ref string strMode)
		{
			string MakeItKosherGPSRet = default;
			// Takes GPS input from the user and verifies
			// silent but deadly input checking
			// could probably be done much more efficiently but who cares
			var strGPS = new string[5];
			var blnFailed = default(bool);

			switch (Strings.UCase(strMode) ?? "")
			{
				case "LAT":
					{
						// validate coordinates
						strCO = Strings.Format(Conversion.Val(strCO), "000.000000");
						string argstrCO = Conversion.Int(Conversion.Val(strCO)).ToString();
						int argintMaxRange = 90;
						strGPS[1] = ValidateGPSRange(ref argstrCO, ref argintMaxRange);
						string argstrCO1 = Strings.Mid(strCO, 5, 2);
						int argintMaxRange1 = 59;
						strGPS[2] = ValidateGPSRange(ref argstrCO1, ref argintMaxRange1);
						string argstrCO2 = Strings.Mid(strCO, 7, 2);
						int argintMaxRange2 = 59;
						strGPS[3] = ValidateGPSRange(ref argstrCO2, ref argintMaxRange2);
						string argstrCO3 = Strings.Mid(strCO, 9, 2);
						int argintMaxRange3 = 99;
						strGPS[4] = ValidateGPSRange(ref argstrCO3, ref argintMaxRange3); // validate longtitude
						break;
					}

				default:
					{
						strCO = Strings.Format(Conversion.Val(strCO), "000.000000");
						string argstrCO4 = Conversion.Int(Conversion.Val(strCO)).ToString();
						int argintMaxRange4 = 180;
						strGPS[1] = ValidateGPSRange(ref argstrCO4, ref argintMaxRange4);
						string argstrCO5 = Strings.Mid(strCO, 5, 2);
						int argintMaxRange5 = 59;
						strGPS[2] = ValidateGPSRange(ref argstrCO5, ref argintMaxRange5);
						string argstrCO6 = Strings.Mid(strCO, 7, 2);
						int argintMaxRange6 = 59;
						strGPS[3] = ValidateGPSRange(ref argstrCO6, ref argintMaxRange6);
						string argstrCO7 = Strings.Mid(strCO, 9, 2);
						int argintMaxRange7 = 99;
						strGPS[4] = ValidateGPSRange(ref argstrCO7, ref argintMaxRange7);
						break;
					}
			}
			if (blnFailed == true)
			{
				MakeItKosherGPSRet = "";
			}
			else
			{
				MakeItKosherGPSRet = strGPS[1] + strGPS[2] + strGPS[3] + strGPS[4];
			}

			return MakeItKosherGPSRet;
		}
		public static string ValidateGPSRange(ref string strCO, ref int intMaxRange)
		{
			string ValidateGPSRangeRet = default;
			strCO = Conversion.Val(strCO).ToString();
			if (Conversion.Val(strCO) < 0d)
				strCO = "0";
			if (Conversion.Val(strCO) > intMaxRange)
				strCO = intMaxRange.ToString();

			if (intMaxRange < 100)
			{
				strCO = Strings.Format(Conversion.Val(strCO), "00");
			}
			else
			{
				strCO = Strings.Format(Conversion.Val(strCO), "000");
			}
			ValidateGPSRangeRet = strCO;
			return ValidateGPSRangeRet;
		}
		public static string StripDMSDOT(string strDMS)
		{
			string StripDMSDOTRet = default;
			// converts a DMS like 23.231322W to a scanner uploadable version
			string strDir;
			strDir = Strings.Right(strDMS, 1);
			strDMS = Strings.Format(Conversion.Val(strDMS) + 1000d, "000.000000");
			strDMS = Strings.Right(strDMS, Strings.Len(strDMS) - 1);
			strDMS = Strings.Replace(strDMS, ".", "") + strDir;
			StripDMSDOTRet = strDMS;
			return StripDMSDOTRet;
		}
		public static string MakeItKosherGPSRange(string strRange)
		{
			string MakeItKosherGPSRangeRet = default;
			int sngRange;
			sngRange = Conversions.ToInteger(strRange);
			if (sngRange < 1)
			{
				sngRange = 1;
			}
			else if (sngRange > 125)
			{
				sngRange = 125;
			}
			MakeItKosherGPSRangeRet = sngRange.ToString();
			return MakeItKosherGPSRangeRet;

		}
		// Converts a Mile range figure into something uploadable to the scanner
		public static string MakeGPS(string strRange, bool blnXT)
		{
			string MakeGPSRet = default;
			try
			{
				float intRange;
				intRange = (float)Conversion.Val(strRange);
				MakeGPSRet = "1";
				if (Conversion.Val(strRange) == 0d)
					strRange = "1";
				if (blnXT)
				{
					strRange = (Conversion.Val(strRange) * 2d).ToString();
				}
				else
				{
					if ((double)intRange <= 0.5d)
					{
						intRange = 0.5f;
					}
					else if (intRange <= 1f)
					{
						intRange = 1f;
					}
					else if (intRange <= 3f)
					{
						intRange = 3f;
					}
					else if (intRange <= 5f)
					{
						intRange = 5f;
					}
					else if (intRange <= 10f)
					{
						intRange = 10f;
					}
					else if (intRange <= 20f)
					{
						intRange = 20f;
					}
					else if (intRange <= 30f)
					{
						intRange = 30f;
					}
					else if (intRange > 30f)
					{
						intRange = 50f;
					}
					strRange = (intRange * 100f).ToString();
				}
				MakeGPSRet = strRange;
				return MakeGPSRet;
			}
			catch
			{

				Module1.sngErr += 1f;
				string argstrMsg = "Error in GPS range";
				Mod996.GenLog(ref argstrMsg);
				MakeGPSRet = "1";
			}

		}
	}
}