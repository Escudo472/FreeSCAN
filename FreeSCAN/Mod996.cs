using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace FreeSCAN
{
	static class Mod996
	{

		[DllImport("user32.dll", EntryPoint = "SendMessageA")]
		public static extern int SendMessage(int hwnd, int wMsg, int wParam, short lParam);


		public const short WM_PAINT = 0xF;
		public const short WM_PRINT = 0x317;
		public const int PRF_CLIENT = 0x4; // Draw the window's client area
		public const int PRF_CHILDREN = 0x10; // Draw all visible child
		public const int PRF_OWNED = 0x20; // Draw all owned windows



		public static void RRException(string strErr = null)
		{
			int intUse;
			intUse = (int)Interaction.MsgBox("Error retrieving data from Radio Reference. Verify your internet connection, account status, and try again." + strErr, MsgBoxStyle.Critical, "Error");

		}

		public static void GenLog(ref string strMsg)
		{
			// generates the error log window used when uploading/downloading
			{
				var withBlock = My.MyProject.Forms.frmConsole.lstErr;

				if (Strings.UCase(strMsg) == "CLEARALL" | withBlock.Items.Count > 200)
				{
					withBlock.Items.Clear();
					My.MyProject.Forms.frmConsole.Visible = false;
				}
				else
				{
					withBlock.Items.Add(strMsg);
					Application.DoEvents();
				}
			}
		}

		public static double GetBPParam(ref int intSys, ref int intSite, ref short intParamType, ref short intParamRow)
		{
			double GetBPParamRet = default;
			// retrieves a paramater from the band plan of the system specified
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 1616


							Input:
							On Error Resume Next

							 */
			var strBP = new string[7, 7];
			string[] strSet;
			string strBuff, strRet;
			string[] strVars;
			strRet = null;
			strBuff = Module1.varSite[intSys, intSite, 0, 62];
			if (Strings.Len(strBuff) > 10)
			{
				strVars = Strings.Split(strBuff, "@");
				if (Information.UBound(strVars) == 5)
				{
					strSet = null;
					strSet = Strings.Split(strVars[intParamRow], ",");
					if (Information.UBound(strSet) == 3)
					{
						strRet = strSet[intParamType];
					}
				}
			}
			GetBPParamRet = Conversion.Val(strRet);
			return GetBPParamRet;
		}
		public static void SaveBPParam(ref int intSys, ref int intSite, ref short intParamType, ref short intParamRow, ref string strParam)
		{
			// saves a given paramater to the system's band plan
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2648


							Input:
							On Error Resume Next

							 */
			var strBP = new string[7, 7];
			string[] strSet;
			int intCnt;
			int intParam;
			string strRet, strBuff, strLine;
			string[] strVars;
			strBuff = Module1.varSite[intSys, intSite, 0, 62];
			// Load the data to memory
			if (Strings.Len(strBuff) > 10)
			{
				strVars = Strings.Split(strBuff, "@");
				if (Information.UBound(strVars) == 5)
				{
					for (intCnt = 0; intCnt <= 5; intCnt++)
					{
						strSet = null;
						strSet = Strings.Split(strVars[intCnt], ",");
						for (intParam = 0; intParam <= 3; intParam++)
							strBP[intCnt, intParam] = strSet[intParam];
					}
				}
			}
			// replace given data
			strBP[intParamRow, intParamType] = strParam;
			// reencode and save
			strBuff = "";
			for (intCnt = 0; intCnt <= 5; intCnt++)
			{
				strLine = "";
				for (intParam = 0; intParam <= 3; intParam++)
				{
					strLine = strLine + strBP[intCnt, intParam];
					if (intParam != 3)
						strLine = strLine + ",";
				}
				strBuff = strBuff + strLine;
				if (intCnt != 5)
				{
					strBuff = strBuff + "@";
				}
			}
			// save changes
			Module1.varSite[intSys, intSite, 0, 62] = strBuff;
		}

		public static void ConvLegacyBP()
		{
			// goes through memory, converts old style bandplan to new style
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 4053


							Input:
							On Error Resume Next

							 */
			int intSys, intSite;
			short intCnt;
			for (intSys = 1; intSys <= Module1.MaxSystems; intSys++)
			{
				if (Conversion.Val(Module1.varSite[intSys, 0, 0, 3]) > 1d)
				{
					for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
					{
						// Does this site have an old style band plan? if so convert it and delete the old
						if (Conversion.Val(Module1.varSite[intSys, intSite, 0, 17]) > 0d)
						{
							// do the conversion
							for (intCnt = 0; intCnt <= 2; intCnt++)
							{
								short argintParamType = 0;
								string argstrParam = (Conversion.Val(Module1.varSite[intSys, intSite, 0, 17 + intCnt * 3]) * 10000d).ToString();
								SaveBPParam(ref intSys, ref intSite, ref argintParamType, ref intCnt, ref argstrParam);
								short argintParamType1 = 2;
								string argstrParam1 = (Conversion.Val(Module1.varSite[intSys, intSite, 0, 18 + intCnt * 3]) * 100d).ToString();
								SaveBPParam(ref intSys, ref intSite, ref argintParamType1, ref intCnt, ref argstrParam1);
								short argintParamType2 = 3;
								SaveBPParam(ref intSys, ref intSite, ref argintParamType2, ref intCnt, ref Module1.varSite[intSys, intSite, 0, 19 + intCnt * 3]);
							}
							// clear the old stuff
							for (intCnt = 17; intCnt <= 25; intCnt++)
								Module1.varSite[intSys, intSite, 0, intCnt] = default;
						}
					}
				}
			}
		}


		public static void AutoCalcUpper(ref int intSys, ref int intSite, ref bool blnSilent)
		{
			// automatically calculate upper band frequency
			// for xt scanners or motorola custom band plans
			var dblTable = new double[7, 4];
			double dblFreq, newFreq;
			int intOffset1;
			short intRow, intCol;
			int intOffset;
			double dblStep;
			for (intRow = 0; intRow <= 5; intRow++)
			{
				for (intCol = 0; intCol <= 3; intCol++)
					dblTable[intRow, intCol] = GetBPParam(ref intSys, ref intSite, ref intCol, ref intRow);
			}
			if (dblTable[0, 0] < 1d & blnSilent == false)
			{
				intRow = (short)Interaction.MsgBox("A base(lower) frequency, offset, and spacing/step value must be specified before upper frequencies can be calculated.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Critical));
				return;
			}
			else if (dblTable[0, 0] < 1d)
			{
				return;
			}
			// determine if we are using single band plan mode or multi
			if (dblTable[1, 0] == 0d) // single band plan calculation mode
			{
				dblFreq = dblTable[0, 0] / 10000d;
				dblStep = dblTable[0, 2] / 100000d;
				intOffset = (int)Math.Round(dblTable[0, 3]);
				newFreq = dblFreq + (759 - intOffset) * dblStep;
				newFreq = newFreq * 10000d;
				short argintParamType = 1;
				short argintParamRow = 0;
				string argstrParam = Conversion.Str(newFreq);
				SaveBPParam(ref intSys, ref intSite, ref argintParamType, ref argintParamRow, ref argstrParam);
			}
			else // mutli plan calculation mode
			{
				for (intRow = 0; intRow <= 5; intRow++)
				{
					dblFreq = dblTable[intRow, 0] / 10000d;
					dblStep = dblTable[intRow, 2] / 100000d;
					intOffset = (int)Math.Round(dblTable[intRow, 3]);
					if (intRow != 5)
					{
						if (dblTable[intRow + 1, 0] > 0d)
						{
							intOffset1 = (int)Math.Round(dblTable[intRow + 1, 3]);
						}
						else
						{
							intOffset1 = 760;
						}
					}
					else
					{
						intOffset1 = 760;
					}
					if (dblFreq > 0d)
					{
						newFreq = dblFreq + (intOffset1 - 1 - intOffset) * dblStep;
						newFreq = newFreq * 10000d;
						short argintParamType1 = 1;
						string argstrParam1 = Conversion.Str(newFreq);
						SaveBPParam(ref intSys, ref intSite, ref argintParamType1, ref intRow, ref argstrParam1);
					}
				}
			}

		}

		public static string StripQuote(ref string strName)
		{
			string StripQuoteRet = default;
			// removes quotes from start and end of a string
			StripQuoteRet = Strings.Replace(strName, "\"", "");
			return StripQuoteRet;

		}

		public static string FormatTGID(ref string strTGID)
		{
			string FormatTGIDRet = default;
			// reformats a TGID to be compatible with Motorola Type I systems
			int intCnt;
			string strBuff;
			strTGID = Strings.Trim(strTGID);
			if (Strings.InStr(strTGID, "-") == 0 & Strings.Len(strTGID) != 4)
			{
				strBuff = strTGID;
			}
			else if (Strings.Len(strTGID) == 4)
			{
				strBuff = Strings.Replace(strTGID, "-", "");
				strBuff = Strings.Format(strTGID, "000-0");
			}
			else
			{
				intCnt = Strings.InStr(strTGID, "-");
				if (intCnt != 0)
				{
					strBuff = Strings.Left(strTGID, intCnt);
					strBuff = strBuff + Conversion.Val(Strings.Right(strTGID, Strings.Len(strTGID) - intCnt));
				}
				else
				{
					strBuff = strTGID;
				}
			}
			FormatTGIDRet = strBuff;
			return FormatTGIDRet;
			// FormatTGID = Format(strTGID, "000-0#")

		}

		public static void GetOwner(ref int intIndex)
		{

			// Returns the system and group numbers of an individual channel in the CHanInfo array

			int lngGroup, lngSys;
			string strBuff;
			if ((Module1.varSite[Module1.lngChanSys, Module1.lngChanGroup, 0, 10] ?? "") == (Module1.ChanInfo[intIndex, 10] ?? ""))
			{
			}
			// if its already been found, dont go looking for it again
			else
			{

				strBuff = Module1.ChanInfo[intIndex, 10];
				for (lngSys = 1; lngSys <= Module1.MaxSystems; lngSys++)
				{
					for (lngGroup = 1; lngGroup <= Module1.MaxGroups; lngGroup++)
					{
						if ((Module1.varSite[lngSys, lngGroup, 0, 10] ?? "") == (strBuff ?? ""))
						{
							Module1.lngChanSys = lngSys;
							Module1.lngChanGroup = lngGroup;
							lngSys = Module1.MaxSystems;
							lngGroup = Module1.MaxGroups;
						}
					}
				}
			}
		}

		public static int RRToneLookUp(ref string strTone)
		{
			int RRToneLookUpRet = default;
			// gets an RR tone and returns a tone index for storage
			string strBuff;
			int intTone, cnt;
			intTone = 0;

			if (strTone == "CSQ" | strTone == "0")
			{

				RRToneLookUpRet = 0;
				return RRToneLookUpRet;
			}
			Console.WriteLine("Mod996:RRToneLookup:REceived raw tone " + strTone);
			strTone = Strings.UCase(strTone);
			strBuff = Conversion.Val(strTone).ToString();

			if (Strings.InStr(strTone, " PL") > 0)
			{
				for (cnt = 64; cnt <= 127; cnt++)
				{
					if (Strings.InStr(Strings.UCase(Module1.CTCSS[cnt]), strBuff) != 0) // found the tone
					{
						intTone = cnt;
						cnt = 127;
					}
				}
			}

			else if (Strings.InStr(strTone, "DPL") > 0)
			{
				for (cnt = 128; cnt <= 231; cnt++)
				{
					if (Strings.InStr(Strings.UCase(Module1.CTCSS[cnt]), strBuff) != 0) // found the tone
					{
						intTone = cnt;
						cnt = 231;
					}
				}
			}
			else if (!string.IsNullOrEmpty(strTone))
			{
				if (strTone == "OFF")
					strTone = "None";
				for (cnt = 0; cnt <= 231; cnt++)
				{
					if (Strings.InStr(Module1.CTCSS[cnt], Strings.UCase(strTone)) != 0) // found the tone
					{
						intTone = cnt;
						cnt = 231;
					}
				}
			}

			RRToneLookUpRet = intTone;
			return RRToneLookUpRet;
		}
		public static string TCase(string strMsg)
		{
			string TCaseRet = default;
			// converts string to title case
			TCaseRet = Strings.StrConv(strMsg, VbStrConv.ProperCase);
			return TCaseRet;
		}
		public static string MakeItKosherNAC(string strNAC)
		{
			string MakeItKosherNACRet = default;
			int intBuff;
			// sanitizes NAC
			bool argToInteger1 = true;
			if (Strings.UCase(strNAC) == "SRCH")
			{
				// good, do nothing
				strNAC = "SRCH";
			}
			else if (Module1.HexToDec(ref strNAC, ref argToInteger1) != 0 | strNAC == "0")
			{
				bool argToInteger = true;
				intBuff = Module1.HexToDec(ref strNAC, ref argToInteger);
				if (intBuff < 0)
				{
					intBuff = 0;
				}
				else if (intBuff > 4095)
				{
					intBuff = 4095;
				}
				strNAC = Conversion.Hex(intBuff);
			}
			else
			{
				strNAC = null;
			}

			MakeItKosherNACRet = strNAC;
			return MakeItKosherNACRet;
		}
		public static string MakeItKosherNumTag(string strNum)
		{
			string MakeItKosherNumTagRet = default;
			if (Information.IsNumeric(strNum) == false | Strings.Len(strNum) == 0)
			{
				strNum = "NONE";
			}
			else if (Conversion.Val(strNum) > 999d)
			{
				strNum = 999.ToString();
			}
			else if (Conversion.Val(strNum) < 0d)
			{
				strNum = 0.ToString();
			}
			MakeItKosherNumTagRet = strNum;
			return MakeItKosherNumTagRet;
		}
		public static string OldMid(string strInp, int intStart, int intLen)
		{
			string OldMidRet = default;
			// Does an old school mid operation
			string strBuff;
			strBuff = Strings.Mid(strInp, intStart);
			if (intLen < 0)
				intLen = 1;
			if (intLen < Strings.Len(strBuff))
			{
				strBuff = Strings.Left(strBuff, intLen);
			}
			OldMidRet = strBuff;
			return OldMidRet;
		}
	}
}