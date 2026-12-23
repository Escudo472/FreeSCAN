using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using VB = Microsoft.VisualBasic;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmPrintSetup : Form
	{
		private string[,] strColDatType = new string[21, 2]; // this stores each field assignment for each column, 0=conv
		private int intNumConvCol, intNumTGIDCol;
		private string strFontName;
		private int intFontSize;
		private bool blnFontItalic;
		private bool blnFontBold, blnFontUl;
		private string strKillFile;
		private bool SkipChildSelect;
		// Printing Variables

		// Control Tracking
		private string strSummary;



		public void cmdCheckAll_Click(object eventSender, EventArgs eventArgs)
		{
			int lngNode;
			TreeNode ParentNode, ChildNode;
			int intChildNode;
			var loopTo = treeSystems.Nodes.Count - 1;
			for (lngNode = 0; lngNode <= loopTo; lngNode++)
			{
				ParentNode = treeSystems.Nodes[lngNode];
				if (ParentNode.Checked == false)
				{
					ParentNode.Checked = true;
				}
				var loopTo1 = ParentNode.Nodes.Count - 1;
				for (intChildNode = 0; intChildNode <= loopTo1; intChildNode++)
				{
					ChildNode = ParentNode.Nodes[intChildNode];
					if (ChildNode.Checked == false)
					{
						ChildNode.Checked = true;
					}
				}
			}
		}

		private void cmdClearAll_Click(object eventSender, EventArgs eventArgs)
		{
			int lngNode;
			TreeNode ParentNode, ChildNode;
			int intChildNode;
			var loopTo = treeSystems.Nodes.Count - 1;
			for (lngNode = 0; lngNode <= loopTo; lngNode++)
			{
				ParentNode = treeSystems.Nodes[lngNode];
				if (ParentNode.Checked == true)
				{
					ParentNode.Checked = false;
				}
				var loopTo1 = ParentNode.Nodes.Count - 1;
				for (intChildNode = 0; intChildNode <= loopTo1; intChildNode++)
				{
					ChildNode = ParentNode.Nodes[intChildNode];
					if (ChildNode.Checked == true)
					{
						ChildNode.Checked = false;
					}
				}
			}
		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			My.MyProject.Forms.lblSiteNote.Visible = true;
			Visible = false;
			try
			{
				if (Module1.FileExists(ref strKillFile) & !string.IsNullOrEmpty(strKillFile))
				{
					File.Delete(strKillFile);
				}
			}
			catch
			{
				// meh thats just too bad
			}
			strKillFile = "";
		}
		public void initForm()
		{
			// initialize the form prior to display to user
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2924


							Input:
							On Error Resume Next

							 */
			int cnt;
			string strPrnName;
			int cnt1;

			cmdRecallDEfault_Click(cmdRecallDEfault, new EventArgs());
			updatelist();
			UpdateFieldSelection();

		}


		private void cmdFontChoose_Click(object eventSender, EventArgs eventArgs)
		{
			{
				var withBlock = FontDialog1;
				withBlock.Font = VB.Compatibility.VB6.Support.FontChangeName(withBlock.Font, strFontName);
				withBlock.Font = VB.Compatibility.VB6.Support.FontChangeBold(withBlock.Font, blnFontBold);
				withBlock.Font = VB.Compatibility.VB6.Support.FontChangeItalic(withBlock.Font, blnFontItalic);
				withBlock.Font = VB.Compatibility.VB6.Support.FontChangeUnderline(withBlock.Font, blnFontUl);
				withBlock.Font = VB.Compatibility.VB6.Support.FontChangeSize(withBlock.Font, intFontSize);
				withBlock.ShowDialog();
				strFontName = withBlock.Font.Name;
				blnFontBold = withBlock.Font.Bold;
				blnFontItalic = withBlock.Font.Italic;
				blnFontUl = withBlock.Font.Underline;
				intFontSize = (int)Math.Round(withBlock.Font.Size);
			}

		}
		public void GenPrintBuff()
		{
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 4262


							Input:
							On Error Resume Next

							 */
			int intSystem, intSysCnt, intGrpCnt, intGroup;
			int intNodeCnt;
			string strBuff, strBuff1;
			int intCnt, intCnt1;
			int intNode, intChildNode;
			string strNodeKey;
			bool blnFirstPage;
			int intStart, intEnd;
			bool blnDone;
			int[] intChanDone, intChanPerPage;
			int intNumLine, intLineDone;
			string strPage;
			string strExtraTags = null;
			int WebFontSize;
			string TempDir;
			int intFile;
			StreamWriter objStreamWriter;
			string ShellCode;
			Module1.blnAbortOp = false;
			UseWaitCursor = true;
			UpdateFieldSelection();
			prerender.DocumentText = null;
			intNodeCnt = treeSystems.Nodes.Count;

			// Now begin the primary loop to start adding things to the buffer
			strPage = "<html><head><meta http-equiv=$QUOTE$Content-Type$QUOTE$ content=$QUOTE$text/html; charset=windows-1252$QUOTE$><title>";
			strPage += Module1.StripName(ref Module1.strCurrFile) + "</title></head><body>" + FontTag() + Constants.vbCr;

			if (blnFontItalic)
			{
				strPage += "<i>";
				strExtraTags = "</i>";
			}
			if (blnFontUl)
			{
				strPage += "<u>";
				strExtraTags = "</u>";
			}
			if (chkPrintQKSummary.Checked)
			{
				strPage += GenCard();
			}
			if (chkPrintSummary.Checked)
			{
				strPage += "<br><b><p align=$QUOTE$center$QUOTE$><i>System Summary<br><br></b></i></p>";
				var loopTo = intNodeCnt - 1;
				for (intNode = 0; intNode <= loopTo; intNode++)
				{
					if (treeSystems.Nodes[intNode].Checked)
					{
						// this node will be going to the printer
						// what kind of node is this?
						strNodeKey = Conversions.ToString(treeSystems.Nodes[intNode].Tag);
						strPage += "<br>";
						if (Strings.Len(strNodeKey) == 5)
						{
							// a system node
							intSystem = (int)Math.Round(Conversion.Val(Strings.Right(strNodeKey, 4)));
							if (!string.IsNullOrEmpty(Module1.varSite[intSystem, 0, 0, 4]) & Module1.varSite[intSystem, 0, 0, 4] != ".") // add quickey
							{
								strPage += "[" + Module1.varSite[intSystem, 0, 0, 4] + "] ";
							}
							strPage += Strings.Trim(Module1.varSite[intSystem, 0, 0, 1]);
							strPage += "<br>";
							var loopTo1 = treeSystems.Nodes[intNode].Nodes.Count - 1;
							for (intChildNode = 0; intChildNode <= loopTo1; intChildNode++)
							{
								strNodeKey = Conversions.ToString(treeSystems.Nodes[intNode].Nodes[intChildNode].Tag);
								// either a site or a group, dont matter  which kind
								// get sys num
								strBuff = Strings.Left(strNodeKey, 5);
								strBuff = Strings.Right(strBuff, 4);
								intSystem = (int)Math.Round(Conversion.Val(strBuff));
								// get group num
								strBuff = Strings.Right(strNodeKey, 4);
								intGroup = (int)Math.Round(Conversion.Val(strBuff));
								strPage += "\t";
								if (!string.IsNullOrEmpty(Module1.varSite[intSystem, intGroup, 0, 2]) & Module1.varSite[intSystem, intGroup, 0, 2] != ".") // add quickkey
								{
									strPage += "[" + Module1.varSite[intSystem, intGroup, 0, 2] + "] ";
								}
								strPage += Strings.Trim(Module1.varSite[intSystem, intGroup, 0, 1]);
								strPage += "<br>";
							}
						}

					}
					if (Module1.blnAbortOp == true)
					{
						intNode = intNodeCnt;
					}
				}
			}


			if (chkPrintSys.Checked)
			{
				var loopTo2 = intNodeCnt - 1;
				for (intNode = 0; intNode <= loopTo2; intNode++)
				{
					if (treeSystems.Nodes[intNode].Checked)
					{
						// this node will be going to the printer
						// what kind of node is this?
						strNodeKey = Conversions.ToString(treeSystems.Nodes[intNode].Tag);
						// a system node
						// either conventional or trunked, find out which one
						intSystem = (int)Math.Round(Conversion.Val(Strings.Right(strNodeKey, 4)));
						intCnt = Conversions.ToInteger(Module1.varSite[intSystem, 0, 0, 3]);
						if (intCnt == 1) // a conventional system
						{
							int argintSystem = intSystem;
							strPage += PrintConvSys(ref argintSystem);
						}
						else if (intCnt > 1)
						{
							int argintSystem1 = intSystem;
							strPage += PrintTrunkSys(ref argintSystem1);
						}
						var loopTo3 = treeSystems.Nodes[intNode].Nodes.Count - 1;
						for (intChildNode = 0; intChildNode <= loopTo3; intChildNode++)
						{
							strNodeKey = Conversions.ToString(treeSystems.Nodes[intNode].Nodes[intChildNode].Tag);
							// either a site or a group, find out which kind
							// get sys num
							if (treeSystems.Nodes[intNode].Nodes[intChildNode].Checked)
							{
								strBuff = Strings.Left(strNodeKey, 5);
								strBuff = Strings.Right(strBuff, 4);
								intSystem = (int)Math.Round(Conversion.Val(strBuff));
								// get group num
								strBuff = Strings.Right(strNodeKey, 4);
								intGroup = (int)Math.Round(Conversion.Val(strBuff));
								if (intSystem > 0 & intGroup > 0)
								{
									switch (Conversion.Val(Module1.varSite[intSystem, intGroup, 0, 5])) // conv group
									{
										case 1d:
											strPage += PrintConvGroup(ref intSystem, ref intGroup); // trunk group
											break;
										case 2d:
											strPage += PrintTGIDGroup(ref intSystem, ref intGroup); // trunk site
											break;
										case 3d:
											strPage += PrintTrunkSite(ref intSystem, ref intGroup);
											break;
									}
								}
							}
						}
					}
					if (Module1.blnAbortOp == true)
					{
						intNode = intNodeCnt;
						break;
					}
				}
			}
			strPage += strExtraTags;
			strPage += "</f></head></body>";
			strPage = Strings.Replace(strPage, "$QUOTE$", "\"");
			strPage = Strings.Replace(strPage, "\t", "&nbsp;&nbsp;&nbsp;");


			// DUMP CONTENTS TO HTML
			TempDir = Module1.GetTempFileName() + ".html";
			// prerender.DocumentText = strPage
			intFile = FileSystem.FreeFile();
			objStreamWriter = new StreamWriter(TempDir);
			objStreamWriter.WriteLine(strPage);
			objStreamWriter.Close();
			// 
			prerender.Url = new Uri("file://" + TempDir);
			prerender.ResumeLayout();
			strKillFile = TempDir;
			// If FileExists(TempDir) Then My.Computer.FileSystem.DeleteFile(TempDir)

			// 
			My.MyProject.Application.DoEvents();

		TerminateSub:
			;

			// Terminal Sub routine gracefully
			UseWaitCursor = false;
			int argStartProc = 0;
			int argEndProc = 0;
			int argVisible = 0;
			Module1.FormWait(ref argStartProc, ref argEndProc, ref argVisible);
		}

		private void cmdPreview_Click(object eventSender, EventArgs eventArgs)
		{
			GenPrintBuff();
			My.MyProject.Application.DoEvents();
			prerender.ShowPrintPreviewDialog();
		}

		public void cmdPrint_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
			// print stuff out
			// this is going to get COMPLICATED
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 13450


							Input:
							On Error Resume Next

							 */
			int intSystem, intSysCnt = default, intGrpCnt = default, intGroup;
			int intNodeCnt;
			string strBuff, strBuff1;
			int intCnt, intCnt1;
			int intNode;
			string strNodeKey;
			bool blnFirstPage;
			int intStart, intEnd;

			// printer setup
			// first loop through and make sure the user has actually selected something that they wanted to print

			intNodeCnt = treeSystems.Nodes.Count;

			if (intNodeCnt == 0)
			{
				cmdRedrawTree_Click(cmdRedrawTree, new EventArgs());

				intNodeCnt = treeSystems.Nodes.Count;

				if (intNodeCnt == 0)
				{
					Interaction.MsgBox("There is nothing to print.");
					goto TerminateSub;
				}
			}

			var loopTo = intNodeCnt - 1;
			for (intNode = 0; intNode <= loopTo; intNode++)
			{
				Application.DoEvents();
				if (treeSystems.Nodes[intNode].Checked == true)
				{
					strNodeKey = Conversions.ToString(treeSystems.Nodes[intNode].Tag);
					if (Strings.Len(strNodeKey) == 5)
					{
						intSysCnt = intSysCnt + 1;
					}
					else if (Strings.Len(strNodeKey) == 10)
					{
						intGrpCnt = intGrpCnt + 1;
					}
				}
			}
			if (intSysCnt == 0 & intGrpCnt == 0)
			{
				Interaction.MsgBox("No systems have been selected for printing. Select some, and try again.");
				goto TerminateSub;
			}
			// Generate the print buffer, so there is something to print

			cmdPrint.Enabled = false;
			GenPrintBuff();
			My.MyProject.Application.DoEvents();
			cmdPrint.Enabled = true;
			prerender.ShowPrintDialog();
			if (Module1.blnDebug == false)
			{
				My.MyProject.Forms.lblSiteNote.Visible = true;
				Visible = false;
			}
			else
			{
				Visible = true;
			}

		TerminateSub:
			;


		}


		public string PrintConvSys(ref int intSystem)
		{
			string PrintConvSysRet = default;
			// prints out conventional system paramters
			string strBuff = null;
			strBuff = "<br><b><u>" + Module1.varSite[intSystem, 0, 0, 1] + " (Conventional System) </u><br>";
			int argintType = 0;
			strBuff += "Quick Key: </b>" + MakeItNice(ref Module1.varSite[intSystem, 0, 0, 4], ref argintType) + "<br>"; // quick key                
			int argintType1 = 0;
			strBuff += "<b>Startup Key: </b>" + MakeItNice(ref Module1.varSite[intSystem, 0, 0, 7], ref argintType1) + "<br>"; // 'startup key
			strBuff += "<b>Lock Out: </b>" + Module1.MakeOnOff(ref Module1.varSite[intSystem, 0, 0, 2]) + "<br>"; // 'l/o
			strBuff += "<b>Data Skip: </b>" + Module1.MakeOnOff(ref Module1.varSite[intSystem, 0, 0, 9]) + "<br><b>"; // 'data skip
																													  // tape out
			switch (Conversion.Val(Module1.varSite[intSystem, 0, 0, 24]))
			{
				case 0d:
					strBuff += "Tape Out: </b>Off<br>";
					break;
				case 1d:
					strBuff += "Tape Out: </b>Marked Only<br>";
					break;
				case 2d:
					strBuff += "Tape Out: </b>All Channels<br>";
					break;
			}
			strBuff += "<b>GPS Enabled: </b>" + Module1.MakeOnOff(ref Module1.varSite[intSystem, 0, 0, 22]) + "<br>"; // 
			strBuff += "<b>GPS Range: </b>" + Conversion.Val(Module1.varSite[intSystem, 0, 0, 21]) + " Miles" + "<br>"; // 
			strBuff += "<b>Longtitude: </b>" + GPS.FormatDMS(ref Module1.varSite[intSystem, 0, 0, 20]) + "<br>"; // 'longtitude               
			strBuff += "<b>Latitude: </b>" + GPS.FormatDMS(ref Module1.varSite[intSystem, 0, 0, 19]) + "<br><br><br>"; // 'latitude

			// apco mode? meh
			PrintConvSysRet = strBuff;
			return PrintConvSysRet;
		}

		public string MakeItNice(ref string strParam, ref int intType)
		{
			string MakeItNiceRet = default;
			// takes a radio input and makes it look like something presentable
			MakeItNiceRet = "";
			switch (intType)
			{
				case 0: // Quick Key               
					if (strParam == "." | string.IsNullOrEmpty(strParam))
					{
						MakeItNiceRet = "None";
					}
					else
					{
						MakeItNiceRet = strParam;
					}

					break;
				case 1:
					if (strParam == "0") // this needs to be double checked
					{
						MakeItNiceRet = "ID Scan";
					}
					else
					{
						MakeItNiceRet = "ID Search";
					}

					break;
				case 2:
					if (strParam == "1")
					{
						MakeItNiceRet = "AFS";
					}
					else
					{
						MakeItNiceRet = "Decimal";
					}

					break;
				case 3: // for alert tone type
					if (Conversion.Val(strParam) == 0d)
					{
						MakeItNiceRet = "Off";
					}
					else
					{
						MakeItNiceRet = strParam;
					}

					break;
				case 4: // alert volume

					if (Conversion.Val(strParam) == 0d)
					{

						MakeItNiceRet = "Auto";
					}
					else
					{
						MakeItNiceRet = strParam;
					}

					break;
			}

			return MakeItNiceRet;
		}
		public string PrintTrunkSys(ref int intSystem)
		{
			string PrintTrunkSysRet = default;
			// prints out trunk system paramters
			string strSysType;
			string strBuff;

			strSysType = Module1.SysType[(int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 3])), 0];
			strBuff = "<br><b></u>" + Module1.varSite[intSystem, 0, 0, 1] + " (" + strSysType + " System)</b></u><br>";
			int argintType = 2;
			strBuff += "<b>Format: </b>" + MakeItNice(ref Module1.varSite[intSystem, 0, 0, 14], ref argintType) + "<br>"; // afs/dec               
			int argintType1 = 0;
			strBuff += "<b>Startup Key: </b>" + MakeItNice(ref Module1.varSite[intSystem, 0, 0, 7], ref argintType1) + "<br>"; // startup key               
			strBuff += "<b>I-CALL: </b>" + Module1.MakeOnOff(ref Module1.varSite[intSystem, 0, 0, 15]) + "<br>"; // i-call               
			int argintType2 = 1;
			strBuff += "<b>Search/Scan: </b>" + MakeItNice(ref Module1.varSite[intSystem, 0, 0, 11], ref argintType2) + "<br>"; // search/scan        
			if (Conversion.Val(Module1.varSite[intSystem, 0, 0, 16]) < 16d)
			{
				strBuff += "<b>Fleet Map #: </b>" + (Conversion.Val(Module1.varSite[intSystem, 0, 0, 16]) + 1d) + "<br>";
			}
			else
			{
				strBuff += "<b>Fleet Map #: Custom</b>" + "<br>";
			}
			strBuff += "<b>Emergency Alert Level:</b> " + Conversion.Val(Module1.varSite[intSystem, 0, 0, 25]) + "<br>";
			strBuff += "<b>Emergency Alert Type: </b>" + Conversion.Val(Module1.varSite[intSystem, 0, 0, 26]) + "<br>";
			// tape out

			switch (Conversion.Val(Module1.varSite[intSystem, 0, 0, 24]))
			{
				case 0d:
					strBuff += "<b>Tape Out: </b>Off" + "<br>";
					break;
				case 1d:
					strBuff += "<b>Tape Out: </b>Marked Only" + "<br>";
					break;
				case 2d:
					strBuff += "<b>Tape Out: </b>All Channels" + "<br>" + "<br>";
					break;
			}
			PrintTrunkSysRet = strBuff;
			return PrintTrunkSysRet;
		}
		public string PrintConvGroup(ref int intSystem, ref int intGroup)
		{
			string PrintConvGroupRet = default;
			// prints out conventional group paramters
			string strBuff;
			// setup contents of label
			strBuff = "<b><u>" + Module1.varSite[intSystem, intGroup, 0, 1] + " (Conventional Group)" + "</u><br>";
			int argintType = 0;
			strBuff += "Quick Key: </b>" + MakeItNice(ref Module1.varSite[intSystem, intGroup, 0, 2], ref argintType) + "<br>"; // quick key
			strBuff += "<b>Lock Out: </b>" + Module1.MakeOnOff(ref Module1.varSite[intSystem, intGroup, 0, 3]) + "<br>";  // l/o
																														  // eventually add gps stuff
			strBuff += PrintChannelGrid(ref intSystem, ref intGroup);
			PrintConvGroupRet = strBuff;
			return PrintConvGroupRet;
		}

		public string PrintChannelGrid(ref int intSystem, ref int intGroup)
		{
			string PrintChannelGridRet = default;
			int intChan, intTotChan, intNumCol;
			int intCnt;
			bool blnConv;
			string strGID;
			string strBuff;
			string[,] strData = new string[2, 2];
			int intCol, intRow;
			var ChanMatrix = new int[3001];
			strBuff = null;
			// how many channels need to be printed?
			PrintChannelGridRet = null;
			intTotChan = 0;
			intNumCol = 0;
			if (Module1.varSite[intSystem, 0, 0, 3] == "1")
			{
				blnConv = true;
				for (intCnt = 0; intCnt <= 20; intCnt++)
				{
					if (strColDatType[intCnt, 0] != "0" & !string.IsNullOrEmpty(strColDatType[intCnt, 0]))
					{
						intNumCol += 1;
					}
				}
			}
			else
			{
				blnConv = false;
				for (intCnt = 0; intCnt <= 20; intCnt++)
				{
					if (strColDatType[intCnt, 1] != "0" & !string.IsNullOrEmpty(strColDatType[intCnt, 1]))
					{
						intNumCol += 1;
					}
				}
			}


			strGID = Module1.varSite[intSystem, intGroup, 0, 10];
			var loopTo = Module1.MaxChan;
			for (intCnt = 1; intCnt <= loopTo; intCnt++)
			{
				if ((Module1.ChanInfo[intCnt, 10] ?? "") == (strGID ?? ""))
				{
					ChanMatrix[intTotChan] = intCnt;
					intTotChan = intTotChan + 1;
				}
			}
			strData = new string[intTotChan + 1, intNumCol + 1];
			// Fill up the strdata variable with what we want
			var loopTo1 = intNumCol - 1;
			for (intCol = 0; intCol <= loopTo1; intCol++)
			{
				if (blnConv) // draw headings for conventional group
				{
					strBuff = "";
					switch (strColDatType[intCol, 0] ?? "") // conv chan name
					{
						case "1":
							strBuff = "Display"; // frequency
							break;
						case "2":
							strBuff = "Frequency"; // record on off
							break;
						case "3":
							strBuff = "Rec"; // modmode
							break;
						case "4":
							strBuff = "Modulation"; // lockout
							break;
						case "5":
							strBuff = "L/O"; // attenuation
							break;
						case "6":
							strBuff = "Att"; // priority
							break;
						case "7":
							strBuff = "Pri"; // alert tone type
							break;
						case "8":
							strBuff = "Alt Tone"; // ctcss/dcs mode
							break;
						case "9":
							strBuff = "Tone"; // tone lockout
							break;
						case "11":
							strBuff = "Tone L/O"; // audio type
							break;
						case "12":
							strBuff = "Audio Type"; // alert level
							break;
						case "13":
							strBuff = "Alt Level"; // comment
							break;
						case "14":
							strBuff = "Comment"; // p25 nac
							break;
						case "15":
							strBuff = "NAC"; // number tag
							break;
						case "16":
							strBuff = "Num Tag"; // light col
							break;
						case "17":
							strBuff = "Colour"; // light pat
							break;
						case "18":
							strBuff = "Light Pat"; // step size
							break;
						case "19":
							strBuff = "Step Size"; // volume offset
							break;
						case "20":
							strBuff = "Vol Offset";
							break;
					}
				}
				else
				{
					// insert code for generating TGID header
					switch (strColDatType[intCol, 1] ?? "") // conv chan name
					{
						case "1":
							strBuff = "Display"; // frequency
							break;
						case "2":
							strBuff = "TGID"; // lockout
							break;
						case "3":
							strBuff = "L/O"; // alert tone type
							break;
						case "4":
							strBuff = "Alt Tone"; // alert level
							break;
						case "5":
							strBuff = "Alt Level"; // audio type
							break;
						case "6":
							strBuff = "Audio Type"; // record on off
							break;
						case "7":
							strBuff = "Rec"; // priority
							break;
						case "8":
							strBuff = "Pri"; // comment
							break;
						case "14":
							strBuff = "Comment"; // number tag
							break;
						case "19":
							strBuff = "Num Tag"; // light col
							break;
						case "20":
							strBuff = "Colour"; // light pat
							break;
						case "21":
							strBuff = "Light Pat"; // volume offset
							break;
						case "22":
							strBuff = "Vol Offset";
							break;
					}

				}
				strData[0, intCol] = strBuff;
			}
			// Columns are done, move onto actualy channel data
			var loopTo2 = intTotChan;
			for (intRow = 1; intRow <= loopTo2; intRow++)
			{
				intChan = ChanMatrix[intRow - 1];
				var loopTo3 = intNumCol - 1;
				for (intCol = 0; intCol <= loopTo3; intCol++)
				{
					if (blnConv)
					{
						switch (strColDatType[intCol, 0] ?? "") // conv chan name
						{
							case "1":
								strBuff = Module1.ChanInfo[intChan, 1]; // frequency
								break;
							case "2":
								{
									var tmp = Module1.ChanInfo;
									double argdblFreq = Conversions.ToDouble(tmp[intChan, 2]);
									strBuff = Module1.FormatFreq(ref argdblFreq);
									tmp[intChan, 2] = argdblFreq.ToString(); // record on off
									break;
								}

							case "3":
								strBuff = Module1.MakeOnOff(ref Module1.ChanInfo[intChan, 3]); // modmode
								break;
							case "4":
								strBuff = Module1.ModMode[(int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 4]))]; // lockout
								break;
							case "5":
								strBuff = Module1.MakeOnOff(ref Module1.ChanInfo[intChan, 5]); // attenuation
								break;
							case "6":
								strBuff = Module1.MakeOnOff(ref Module1.ChanInfo[intChan, 6]); // priority
								break;
							case "7":
								strBuff = Module1.MakeOnOff(ref Module1.ChanInfo[intChan, 7]); // alert tone type
								break;
							case "8":
								{
									int argintType = 3;
									strBuff = MakeItNice(ref Module1.ChanInfo[intChan, 8], ref argintType); // ctcss/dcs mode
									break;
								}

							case "9":
								strBuff = Module1.CTCSS[(int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 9]))]; // tone lockout
								break;
							case "11":
								strBuff = Module1.MakeOnOff(ref Module1.ChanInfo[intChan, 11]); // audio type
								break;
							case "12":
								switch (Conversion.Val(Module1.ChanInfo[intChan, 12]))
								{
									case 0d:
										strBuff = "All";
										break;
									case 1d:
										strBuff = "Analog";
										break;
									case 2d:
										strBuff = "Digital";
										break;
								} // alert level

								break;
							case "13":
								{
									int argintType1 = 4;
									strBuff = MakeItNice(ref Module1.ChanInfo[intChan, 13], ref argintType1); // comment
									break;
								}

							case "14":
								strBuff = Module1.ChanInfo[intChan, 14]; // p25 nac
								break;
							case "15":
								strBuff = Module1.ChanInfo[intChan, 15]; // number tag
								break;
							case "16":
								strBuff = Module1.ChanInfo[intChan, 16]; // light col
								break;
							case "17":
								strBuff = Module1.ChanInfo[intChan, 17]; // light pat
								break;
							case "18":
								switch (Module1.ChanInfo[intChan, 18] ?? "")
								{
									case "0":
										strBuff = "On";
										break;
									case "1":
										strBuff = "Slow";
										break;
									default:
										strBuff = "Fast";
										break;
								} // step size

								break;
							case "19":
								strBuff = Module1.StepSize[(int)Math.Round(Conversion.Val(Module1.ChanInfo[intChan, 19])), 1]; // volume offset
								break;
							case "20":
								strBuff = Module1.ChanInfo[intChan, 20];
								break;
						}
					}

					else // generate information for a TGID       
					{
						switch (strColDatType[intCol, 1] ?? "")
						{
							case var @case when @case == (1.ToString() ?? ""): // name
								strBuff = Module1.ChanInfo[intChan, 1];
								break;
							case var case1 when case1 == (2.ToString() ?? ""): // tgid
								strBuff = Module1.ChanInfo[intChan, 2];
								break;
							case var case2 when case2 == (3.ToString() ?? ""): // lockout
								strBuff = Module1.MakeOnOff(ref Module1.ChanInfo[intChan, 3]);
								break;
							case var case3 when case3 == (4.ToString() ?? ""): // Alert Tone
								{
									int argintType2 = 3;
									strBuff = MakeItNice(ref Module1.ChanInfo[intChan, 4], ref argintType2);
									break;
								}
							case var case4 when case4 == (5.ToString() ?? ""): // Alert Level
								{
									int argintType3 = 4;
									strBuff = MakeItNice(ref Module1.ChanInfo[intChan, 5], ref argintType3);
									break;
								}
							case var case5 when case5 == (6.ToString() ?? ""): // audio type
								switch (Conversion.Val(Module1.ChanInfo[intChan, 6]))
								{
									case 0d:
										strBuff = "All";
										break;
									case 1d:
										strBuff = "Analog";
										break;
									case 2d:
										strBuff = "Digital";
										break;
								}

								break;
							case var case6 when case6 == (7.ToString() ?? ""): // tape out
								strBuff = Module1.MakeOnOff(ref Module1.ChanInfo[intChan, 7]);
								break;
							case "8": // rpi
								strBuff = Module1.MakeOnOff(ref Module1.ChanInfo[intChan, 8]);
								break;
							case "14": // comment
								strBuff = Module1.ChanInfo[intChan, 14];
								break;
							case "19": // num tag
								strBuff = Module1.ChanInfo[intChan, 19];
								break;
							case "20": // alert color
								strBuff = Module1.ChanInfo[intChan, 20];
								break;
							case "21": // alert pat
								switch (Module1.ChanInfo[intChan, 21] ?? "")
								{
									case "0":
										strBuff = "On";
										break;
									case "1":
										strBuff = "Slow";
										break;
									default:
										strBuff = "Fast";
										break;
								}

								break;
							case "22": // vol offset
								strBuff = Module1.ChanInfo[intChan, 22];
								break;

						}
					}
					strData[intRow, intCol] = strBuff;
				}
			}
			long localMakePositive() { long argintPos = (intNumCol - 1) * 50; var ret = Module1.MakePositive(ref argintPos); return ret; }

			intCnt = (int)(localMakePositive() + 120L + intNumCol * intFontSize);
			PrintChannelGridRet = GenHTMLTable(intNumCol, intTotChan, strData, intCnt, 1);
			return PrintChannelGridRet;
		}

		public string PrintTGIDGroup(ref int intSystem, ref int intGroup)
		{
			string PrintTGIDGroupRet = default;
			// prints out conventional group paramters

			string strBuff;

			strBuff = "<br><b><u>" + Module1.varSite[intSystem, intGroup, 0, 1] + " (TGID Group)<br></b></u>";
			int argintType = 0;
			strBuff += "<b>Quick Key: </b>" + MakeItNice(ref Module1.varSite[intSystem, intGroup, 0, 2], ref argintType) + "<br>"; // quick key
			strBuff += "<b>Lock Out: </b>" + Module1.MakeOnOff(ref Module1.varSite[intSystem, intGroup, 0, 3]) + "<br><br>"; // l/o
			strBuff += PrintChannelGrid(ref intSystem, ref intGroup);
			PrintTGIDGroupRet = strBuff;
			return PrintTGIDGroupRet;
		}
		public string PrintTrunkSite(ref int intSystem, ref int intSite)
		{
			string PrintTrunkSiteRet = default;
			// prints out trunk site paramters
			float sngCnt, sngCnt1;
			string strSysType;
			int intNumChan, intCnt, intLine;
			string strGID;
			string strBuff;
			var strData = new string[2, 2];
			var TrunkArray = new string[2, 2];
			strSysType = Module1.SiteType[(int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 9])), 0];

			// setup contents of label
			strBuff = "<br><b><u>" + Module1.varSite[intSystem, intSite, 0, 1] + " (" + strSysType + " Trunk Site) <br></b></u>";
			int argintType = 0;
			strBuff += "<b>Quick Key: </b>" + MakeItNice(ref Module1.varSite[intSystem, intSite, 0, 2], ref argintType) + "<br>"; // quick key
			strBuff += "<b>Control Chan Only: </b>" + Module1.MakeOnOff(ref Module1.varSite[intSystem, intSite, 0, 8]) + "<br>";  // control chan only
			strBuff += "<b>Lock Out: </b>" + Module1.MakeOnOff(ref Module1.varSite[intSystem, intSite, 0, 3]) + "<br>"; // l/o
			strBuff += "<b>Attenuation: </b>" + Module1.MakeOnOff(ref Module1.varSite[intSystem, intSite, 0, 7]) + "<br>"; // attenuation
			strBuff += "<b>Hold Time: </b>" + Conversion.Val(Module1.varSite[intSystem, intSite, 0, 4]) + "<br>";
			int argintType1 = 0;
			strBuff += "<b>Startup Key: </b>" + MakeItNice(ref Module1.varSite[intSystem, intSite, 0, 12], ref argintType1) + "<br>"; // startup key
																																	  // tape out

			switch (Conversion.Val(Module1.varSite[intSystem, 0, 0, 24]))
			{
				case 0d:
					strBuff += "<b>Tape Out: </b>Off" + "<br>";
					break;
				case 1d:
					strBuff += "<b>Tape Out: </b>Marked Only" + "<br>";
					break;
				case 2d:
					strBuff += "<b>Tape Out: </b>All Channels" + "<br>";
					break;
			}
			strBuff += "<b>GPS Enabled: </b>" + Module1.MakeOnOff(ref Module1.varSite[intSystem, intSite, 0, 16]) + "<br>";
			strBuff += "<b>GPS Range: </b>" + Conversion.Val(Module1.varSite[intSystem, intSite, 0, 15]) + " Miles / " + Conversion.Val(Module1.varSite[intSystem, intSite, 0, 15]) * 1.60934d + " KMs" + "<br>";
			strBuff += "<b>Longtitude: </b>" + GPS.FormatDMS(ref Module1.varSite[intSystem, intSite, 0, 14]) + "<br>"; // longtitude
			strBuff += "Latitude: </b>" + GPS.FormatDMS(ref Module1.varSite[intSystem, intSite, 0, 13]) + "<br>"; // latitude

			// Motorola band plan
			if (Module1.varSite[intSystem, intSite, 0, 9] == "4")
			{
				// print MBP`
				strBuff += "<b>Motorola VHF/UHF Band Plan</b>" + "<br>";
			}

			else if (Module1.varSite[intSystem, intSite, 0, 9] == "6" & (int)chkTrunk.CheckState == 1)  // apco 25
			{
				// determine if there is anything to print at all
				sngCnt1 = 0f;
				for (sngCnt = 30f; sngCnt <= 62f; sngCnt += 2f)
				{


					if (Conversion.Val(Module1.varSite[intSystem, intSite, 0, (int)Math.Round(sngCnt)]) != 0d)
					{
						sngCnt1 = 1f;
					}
				}
				if (sngCnt1 == 1f)
				{
					// create a APCO 25 band plan printout
					strBuff += "<b>APCO P25 Band Plan</b>" + "<br>";

				}
			}

			// find out if there are any trunking frequencies associated with this site


			strGID = Module1.varSite[intSystem, intSite, 0, 10];
			intNumChan = 0;
			for (intCnt = 1; intCnt <= Module1.MaxTrunkFreq; intCnt++)
			{
				if ((Module1.strTrunkFreq[intCnt, 2] ?? "") == (strGID ?? ""))
				{
					intNumChan = intNumChan + 1;
				}
			}

			if (intNumChan > 0 & (int)chkTrunk.CheckState == 1)
			{
				// print out trunk frequencies
				// how much room is going to be needed?
				if (intNumChan / 2d == Conversion.Int(intNumChan / 2d)) // determine num of rows needed
				{
					intCnt = (int)Math.Round(intNumChan / 2d);
				}
				else
				{
					intCnt = (int)Math.Round(intNumChan / 2d + 1d);
				}
				if (intNumChan == 1)
					intCnt = 1;
				TrunkArray = new string[intNumChan + 1 + 1, 8];
				strBuff += "<b>Trunk Frequencies</b>" + "<br>";
				strData = new string[intNumChan + 1 + 1, 8];
				strData[0, 0] = "Freq";
				strData[0, 1] = "LCN";
				strData[0, 2] = "Num Tag";
				strData[0, 3] = "Vol Offset";
				strData[0, 4] = "Freq";
				strData[0, 5] = "LCN";
				strData[0, 6] = "Num Tag";
				strData[0, 7] = "Vol Offset";
				intNumChan = 0;
				for (intCnt = 1; intCnt <= Module1.MaxTrunkFreq; intCnt++)
				{
					if ((Module1.strTrunkFreq[intCnt, 2] ?? "") == (strGID ?? ""))
					{
						intNumChan += 1;
						var tmp = Module1.strTrunkFreq;
						double argdblFreq = Conversions.ToDouble(tmp[intCnt, 0]);
						TrunkArray[intNumChan, 0] = Module1.FormatFreq(ref argdblFreq);
						tmp[intCnt, 0] = argdblFreq.ToString();
						TrunkArray[intNumChan, 1] = Module1.strTrunkFreq[intCnt, 1];
						TrunkArray[intNumChan, 2] = Module1.strTrunkFreq[intCnt, 4];
						TrunkArray[intNumChan, 3] = Module1.strTrunkFreq[intCnt, 5];
					}
				}
				intLine = 0;
				if (intNumChan / 2d != Conversion.Int(intNumChan / 2d))
				{
					intNumChan += 1;
				}
				var loopTo = intNumChan;
				for (intCnt = 1; intCnt <= loopTo; intCnt += 2)
				{
					intLine += 1;
					var tmp1 = TrunkArray;
					double argdblFreq1 = Conversions.ToDouble(tmp1[intCnt, 0]);
					strData[intLine, 0] = Module1.FormatFreq(ref argdblFreq1);
					tmp1[intCnt, 0] = argdblFreq1.ToString();
					strData[intLine, 1] = TrunkArray[intCnt, 1];
					strData[intLine, 2] = TrunkArray[intCnt, 4];
					strData[intLine, 3] = TrunkArray[intCnt, 5];
					if (!string.IsNullOrEmpty(TrunkArray[intCnt + 1, 0]))
					{
						var tmp2 = TrunkArray;
						double argdblFreq2 = Conversions.ToDouble(tmp2[intCnt + 1, 0]);
						strData[intLine, 4] = Module1.FormatFreq(ref argdblFreq2);
						tmp2[intCnt + 1, 0] = argdblFreq2.ToString();
						strData[intLine, 5] = TrunkArray[intCnt + 1, 1];
						strData[intLine, 6] = TrunkArray[intCnt + 1, 4];
						strData[intLine, 7] = TrunkArray[intCnt + 1, 5];
					}
				}
				strBuff += GenHTMLTable(8, (int)Math.Round(intNumChan / 2d), strData, 600, 1);
				strBuff += "<br><br>";
			}
			else if ((int)chkTrunk.CheckState == 1)
			{
				strBuff += "No trunk frequencies associated with above site" + "<br>";

			}
			PrintTrunkSiteRet = strBuff + Constants.vbCr;
			Array.Clear(TrunkArray, 0, TrunkArray.Length);
			return PrintTrunkSiteRet;
		}

		public void cmdRecallDEfault_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
			// loads layout settings from the registry                     
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 41894


							Input:
							On Error Resume Next

							 */
			string[] strColSet;
			int intCnt, intColWidth;
			string strBuff;
			int intBuff;


			// setup for fonts
			blnFontBold = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "FontBold", "False"));
			strFontName = Interaction.GetSetting("FreeSCAN", "Settings", "Font", "MS Sans Serif");
			intFontSize = (int)Math.Round(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "FontSize", "8")));
			blnFontUl = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "FontUL", "False"));
			blnFontItalic = Conversions.ToBoolean(Interaction.GetSetting("FreeSCAN", "Settings", "FontItalic", "False"));

			chkTrunk.CheckState = (CheckState)Math.Round(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "chkTrunk", "1")));



			// conventional settings
			strBuff = Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "ConvColCnt", 6.ToString())).ToString();

			strBuff = Interaction.GetSetting("FreeSCAN", "Settings", "ConvField", "1#2#3#5#12#6#0#0#0#0#0#0#0#0#0#0#0#0#0#0#0");
			strColSet = Strings.Split(strBuff, "#");
			// apply column field settings
			if (Information.UBound(strColSet) == 20)
			{
				for (intCnt = 0; intCnt <= 20; intCnt++)
					strColDatType[intCnt, 0] = Conversion.Val(strColSet[intCnt]).ToString();
			}

			// trunk settings
			strBuff = Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "TrunkColCnt", 3.ToString())).ToString();

			strBuff = Interaction.GetSetting("FreeSCAN", "Settings", "TrunkField", "1#2#3#0#0#0#0#0#0#0#0#0#0#0#0#0#0#0#0#0#0");
			strColSet = Strings.Split(strBuff, "#");
			// apply column field settings
			if (Information.UBound(strColSet) == 20)
			{
				for (intCnt = 0; intCnt <= 20; intCnt++)
					strColDatType[intCnt, 1] = Conversion.Val(strColSet[intCnt]).ToString();
			}
			ApplyListSelection();

		}

		private void cmdRedrawTree_Click(object eventSender, EventArgs eventArgs)
		{
			updatelist();
		}

		private void cmdResetDefaykt_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
			// automaticly sets layout paramaters
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 44965


							Input:
							On Error Resume Next

							 */
			int intCnt;
			// setup font
			blnFontBold = false;
			strFontName = "MS Sans Serif";
			intFontSize = 8;
			blnFontUl = false;
			blnFontItalic = false;


			strColDatType[0, 0] = 1.ToString(); // name
			strColDatType[1, 0] = 2.ToString(); // freq
			strColDatType[2, 0] = 3.ToString(); // tone
			strColDatType[3, 0] = 5.ToString(); // modulation
			strColDatType[4, 0] = 12.ToString(); // audio type
			strColDatType[5, 0] = 6.ToString(); // lockout
			strColDatType[0, 1] = 1.ToString(); // name
			strColDatType[1, 1] = 2.ToString(); // tgid
			strColDatType[2, 1] = 3.ToString(); // lockout
			chkTrunk.CheckState = CheckState.Checked;

			ApplyListSelection();
		}

		private void cmdSaveDefaultLayout_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
			// save the current settings to the registry
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 46061


							Input:
							On Error Resume Next

							 */
			UpdateFieldSelection();
			// font settings
			Interaction.SaveSetting("FreeSCAN", "Settings", "FontBold", Conversions.ToString(blnFontBold));
			Interaction.SaveSetting("FreeSCAN", "Settings", "Font", strFontName);
			Interaction.SaveSetting("FreeSCAN", "Settings", "FontSize", intFontSize.ToString());
			Interaction.SaveSetting("FreeSCAN", "Settings", "FontUL", Conversions.ToString(blnFontUl));
			Interaction.SaveSetting("FreeSCAN", "Settings", "FontItalic", Conversions.ToString(blnFontItalic));
			// SaveSetting("FreeSCAN", "Settings", "chkCentre", CStr(chkCentre.CheckState))
			Interaction.SaveSetting("FreeSCAN", "Settings", "chkTrunk", ((int)chkTrunk.CheckState).ToString());
			// SaveSetting("FreeSCAN", "Settings", "chkPageNum", CStr(chkPageNum.CheckState))



			var strColSet = new string[21];
			string strBUff = "";
			int intCnt, intColWidth;

			// conventional settings
			for (intCnt = 0; intCnt <= 20; intCnt++)

				strColSet[intCnt] = strColDatType[intCnt, 0];
			Interaction.SaveSetting("FreeSCAN", "Settings", "ConvField", Strings.Join(strColSet, "#"));
			// Save the state of the list boxes
			var loopTo = lstConv.Items.Count - 1;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
				strBUff += ((int)lstConv.GetItemCheckState(intCnt)).ToString();
			Interaction.SaveSetting("FreeSCAN", "Settings", "ConvFieldList", strBUff);
			strBUff = null;
			var loopTo1 = lstTGID.Items.Count - 1;
			for (intCnt = 0; intCnt <= loopTo1; intCnt++)
				strBUff += ((int)lstTGID.GetItemCheckState(intCnt)).ToString();
			Interaction.SaveSetting("FreeSCAN", "Settings", "TGIDFieldList", strBUff);

			intCnt = (int)Interaction.MsgBox("Settings saved. These will be loaded by default next time.", (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Information));
			Activate();
		}

		private void cmdSetupPrinter_Click()
		{
			CommonDialogPrint.ShowDialog();
			CommonDialogFont.MaxSize = CommonDialogPrint.PrinterSettings.MaximumPage;
			CommonDialogFont.MinSize = CommonDialogPrint.PrinterSettings.MinimumPage;
		}

		public void ApplyListSelection()
		{
			if (Module1.blnDebug)
				;
			// Applies data from strCOlDat to the two checklists
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 48690


							Input:
							On Error Resume Next

							 */
			int intCnt;
			bool blnCheckState;
			string strBuff;
			strBuff = Interaction.GetSetting("FreeSCAN", "Settings", "ConvFieldList", "11100000000000000");
			var loopTo = lstConv.Items.Count - 1;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
			{
				string argstrValue = Mod996.OldMid(strBuff, intCnt + 1, 1);
				blnCheckState = Module1.MakeBoolean(ref argstrValue);
				lstConv.SetItemChecked(intCnt, blnCheckState);
			}
			strBuff = Interaction.GetSetting("FreeSCAN", "Settings", "TGIDFieldList", "11100000000000000");
			var loopTo1 = lstTGID.Items.Count - 1;
			for (intCnt = 0; intCnt <= loopTo1; intCnt++)
			{
				string argstrValue1 = Mod996.OldMid(strBuff, intCnt + 1, 1);
				blnCheckState = Module1.MakeBoolean(ref argstrValue1);
				lstTGID.SetItemChecked(intCnt, blnCheckState);
			}
		}
		public void updatelist()
		{
			if (Module1.blnDebug == false)
				;
			// Draws a map of the system on the tree
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 49718


							Input:
							On Error Resume Next

							 */
			int CSite, CGroup;
			int x, Gname;
			string GroupNodeIndex, TreeKey;
			string strMySite, strMyGroup;
			TreeNode noditem;
			var intUpdate = default(int);
			bool blnQuickDraw;
			int intSysCnt, intSysDrawn = default;
			int intSysIndex = 0;
			int intNodeIndex, intGrp;
			int intGroupNodeIndex;
			var SysOrder = new string[701, 5]; // 0=Index, 1=Name, 2=QK, 3=Type (short string MOT2)
			string SortMode;
			var GrpOrder = new string[278, 5];  // 0=Index, 1=Name, 2=QK, 3=Type (short string MOT2)'4=how many groups/sites
			int intGrpIndex = 0;
			int intGrpCnt;

			Cursor = Cursors.WaitCursor;
			// Call FormWait(0, 100, 1)
			// treeSystems.Sorted = False
			treeSystems.Nodes.Clear();
			treeSystems.Sorted = false;
			intNodeIndex = -1;
			intSysCnt = -1;
			treeSystems.BeginUpdate();

			// otherwise display systems
			// search entire memory
			// setup for quickdraw
			if (My.MyProject.Forms.lblSiteNote.mnuQuickDrawAUto.Checked == true)
			{
				// are there more than 30 sites? if so then turn quick draw off
				blnQuickDraw = false;
				for (x = 1; x <= Module1.MaxSystems; x++)
				{
					if (Conversion.Val(Module1.varSite[x, 0, 0, 3]) > 0d)
					{
						intUpdate += 1;
					}

					if (intUpdate == 40)
					{
						blnQuickDraw = true;
						break;
					}
				}
				intUpdate = 0;
			}
			else if (My.MyProject.Forms.lblSiteNote.mnuQuickDrawOff.Checked == true)
			{
				blnQuickDraw = false;
			}
			else
			{
				blnQuickDraw = true;
			}
			// determine how many systems need to be drawn
			SortMode = Interaction.GetSetting("FreeSCAN", "Settings", "SortOrder", "0");
			SysOrder = (string[,])My.MyProject.Forms.lblSiteNote.GetSysArray(SortMode);
			intSysCnt = (int)Math.Round(Conversion.Val(SysOrder[0, 4]));
			// INITIAL DRAW AND DESTROY - WORK AROUND FOR BUG IN MS TREE
			if (intSysCnt > 0)
			{
				noditem = treeSystems.Nodes.Add("INIT");
				noditem = treeSystems.Nodes[0].Nodes.Add("INIT");
				treeSystems.EndUpdate();
				My.MyProject.Application.DoEvents();
				treeSystems.Nodes.Clear();
				treeSystems.BeginUpdate();
			}

			var loopTo = intSysCnt;
			for (x = 0; x <= loopTo; x++)
			{
				// Begin drawing the tree for that site
				intSysIndex = (int)Math.Round(Conversion.Val(SysOrder[x, 0]));
				TreeKey = "S" + Strings.Format(intSysIndex, "0000"); // Key for first site would be S0001
				intNodeIndex += 1;
				noditem = treeSystems.Nodes.Add(SysKey(ref intSysIndex));
				treeSystems.Nodes[intNodeIndex].Tag = TreeKey;
				// HIGHLIGHT l/o systems
				if (Conversion.Val(Module1.varSite[intSysIndex, 0, 0, 2]) == 1d)
				{
					treeSystems.Nodes[intNodeIndex].ForeColor = Color.Red;
				}
				else
				{
					// treeSystems.Nodes(intNodeIndex).ForeColor = color.black
				}
				// trunk system highlighting
				if (My.MyProject.Forms.lblSiteNote.mnuHighlightTrunkSys.Checked)
				{
					if (Module1.varSite[intSysIndex, 0, 0, 3] != "1")
					{
						treeSystems.Nodes[intNodeIndex].BackColor = Color.LightBlue;
					}
				}
				intSysDrawn += 1;
				// expand root
				// find out if there are any groups inside
				intGroupNodeIndex = -1;
				GrpOrder = (string[,])My.MyProject.Forms.lblSiteNote.GetGroupArray(intSysIndex, SortMode);
				var loopTo1 = (int)Math.Round(Conversion.Val(GrpOrder[0, 4]));
				for (intGrp = 0; intGrp <= loopTo1; intGrp++) // loop through all possible groups and display them onscreen
				{
					CGroup = Conversions.ToInteger(GrpOrder[intGrp, 0]); // mem index for the group/site
					if (Module1.intCurrentSys == intSysIndex)
					{
						strMySite = TreeKey;
					}

					GroupNodeIndex = TreeKey + "G" + Strings.Format(CGroup, "0000"); // group keys will be S0001G0001
					if (Module1.intCurrentSys == intSysIndex & Module1.intCurrentGroup == CGroup)
					{
						strMyGroup = GroupNodeIndex;
					}
					treeSystems.Nodes[intNodeIndex].Nodes.Add(SiteKey(ref intSysIndex, ref CGroup));
					intGroupNodeIndex += 1;
					treeSystems.Nodes[intNodeIndex].Nodes[intGroupNodeIndex].Tag = GroupNodeIndex;
					{
						var withBlock = treeSystems.Nodes[intNodeIndex].Nodes[intGroupNodeIndex];

						// site highlighting
						if (My.MyProject.Forms.lblSiteNote.mnuHighlightSite.Checked)
						{
							if (Conversion.Val(Module1.varSite[intSysIndex, CGroup, 0, 5]) == 3d)
							{
								withBlock.BackColor = Color.Yellow;
							}
						}
						// group highlighting
						if (My.MyProject.Forms.lblSiteNote.mnuGroupHighlight.Checked)
						{
							if (Conversion.Val(Module1.varSite[intSysIndex, 0, 0, 3]) > 1d & Conversion.Val(Module1.varSite[intSysIndex, CGroup, 0, 5]) == 2d)
							{
								withBlock.BackColor = Color.LightGreen;
							}
						}
						// lockout highlighting
						if (Conversion.Val(Module1.varSite[intSysIndex, CGroup, 0, 3]) == 1d)
						{
							withBlock.ForeColor = Color.Red;
						}
					}
				}



			}
			if (blnQuickDraw == false)
			{
				treeSystems.ExpandAll();
			}

			treeSystems.EndUpdate();

			Cursor = Cursors.Default;
			treeSystems.EndUpdate();
			cmdCheckAll_Click(null, null);
		}
		public void UpdateListOLD()
		{
			// draws a list of systems in the tree
			if (Module1.blnDebug == false)
				;
			// Draws a map of the system on the tree
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 56735


							Input:
							On Error Resume Next

							 */
			int CSite, CGroup;
			int x, Gname;
			string GroupNodeIndex, TreeKey;
			string strMySite, strMyGroup;
			TreeNode noditem;
			var intUpdate = default(int);
			bool blnQuickDraw;
			int intSysCnt = default, intSysDrawn = default;
			int intNodeIndex;
			int intGroupNodeIndex;
			Cursor = Cursors.WaitCursor;
			// Call FormWait(0, 100, 1)
			// treeSystems.Sorted = False
			treeSystems.Nodes.Clear();
			treeSystems.Sorted = false;
			intNodeIndex = -1;
			treeSystems.BeginUpdate();

			if (Conversion.Val(Module1.RadioSetting[20]) == 0d)
			{
				Cursor = Cursors.Default;
				int argStartProc = 0;
				int argEndProc = 1;
				int argVisible = 0;
				Module1.FormWait(ref argStartProc, ref argEndProc, ref argVisible);
			}

			// otherwise display systems
			// search entire memory
			// setup for quickdraw
			if (My.MyProject.Forms.lblSiteNote.mnuQuickDrawAUto.Checked == true)
			{
				// are there more than 30 sites? if so then turn quick draw off
				blnQuickDraw = false;
				for (x = 1; x <= Module1.MaxSystems; x++)
				{
					if (Conversion.Val(Module1.varSite[x, 0, 0, 3]) > 0d)
					{
						intUpdate = intUpdate + 1;
					}

					if (intUpdate == 40)
					{
						blnQuickDraw = true;
						x = Module1.MaxSystems;
					}
				}
				intUpdate = 0;
			}
			else if (My.MyProject.Forms.lblSiteNote.mnuQuickDrawOff.Checked == true)
			{
				blnQuickDraw = false;
			}
			else
			{
				blnQuickDraw = true;
			}
			// determine how many systems need to be drawn
			// this will make for smoother scrolling in the wait dialog
			for (x = 1; x <= Module1.MaxSystems; x++)
			{
				if (Conversion.Val(Module1.varSite[x, 0, 0, 3]) != 0d)
				{
					intSysCnt = intSysCnt + 1;
				}
			}
			// INITIAL DRAW AND DESTROY - WORK AROUND FOR BUG IN MS TREE
			if (intSysCnt > 0)
			{
				noditem = treeSystems.Nodes.Add("INIT");
				noditem = treeSystems.Nodes[0].Nodes.Add("INIT");
				treeSystems.EndUpdate();
				My.MyProject.Application.DoEvents();
				treeSystems.Nodes.Clear();
				treeSystems.BeginUpdate();
			}

			for (x = 1; x <= Module1.MaxSystems; x++)
			{
				if (Conversion.Val(Module1.varSite[x, 0, 0, 3]) > 0d)
				{
					// Begin drawing the tree for that site
					TreeKey = "S" + Strings.Format(x, "0000"); // Key for first site would be S0001
					intNodeIndex = intNodeIndex + 1;
					noditem = treeSystems.Nodes.Add(SysKey(ref x));
					treeSystems.Nodes[intNodeIndex].Tag = TreeKey;
					// HIGHLIGHT l/o systems
					if (Conversion.Val(Module1.varSite[x, 0, 0, 2]) == 1d)
					{
						treeSystems.Nodes[intNodeIndex].ForeColor = Color.Red;
					}
					else
					{
						treeSystems.Nodes[intNodeIndex].ForeColor = Color.Black;
					}
					intSysDrawn = intSysDrawn + 1;
					if (intUpdate == 3)
					{
						// Call FormWait(intSysDrawn, intSysCnt, 1)
						intUpdate = 0;
					}
					intUpdate = intUpdate + 1;
					// expand root
					// find out if there are any groups inside
					intGroupNodeIndex = -1;
					for (CGroup = 1; CGroup <= Module1.MaxGroups; CGroup++) // loop through all possible groups and display them onscreen
					{
						Gname = (int)Math.Round(Conversion.Val(Module1.varSite[x, CGroup, 0, 5]));
						if (Module1.intCurrentSys == x)
						{
							strMySite = TreeKey;
						}
						if (Gname == 1 | Gname == 2 | Gname == 3) // is this a valid group type?
						{
							GroupNodeIndex = TreeKey + "G" + Strings.Format(CGroup, "0000"); // group keys will be S0001G0001
							if (Module1.intCurrentSys == x & Module1.intCurrentGroup == CGroup)
							{
								strMyGroup = GroupNodeIndex;
							}
							treeSystems.Nodes[intNodeIndex].Nodes.Add(SiteKey(ref x, ref CGroup));
							intGroupNodeIndex = intGroupNodeIndex + 1;
							treeSystems.Nodes[intNodeIndex].Nodes[intGroupNodeIndex].Tag = GroupNodeIndex;
							// site highlighting
							if (My.MyProject.Forms.lblSiteNote.mnuHighlightSite.Checked == true)
							{
								if (Conversion.Val(Module1.varSite[x, CGroup, 0, 5]) == 3d)
								{
									treeSystems.Nodes[intNodeIndex].Nodes[intGroupNodeIndex].BackColor = Color.Yellow;
								}
							}
							// group highlighting
							if (My.MyProject.Forms.lblSiteNote.mnuGroupHighlight.Checked == true)
							{
								if (Conversion.Val(Module1.varSite[x, 0, 0, 3]) > 1d & Conversion.Val(Module1.varSite[x, CGroup, 0, 5]) == 2d)
								{
									treeSystems.Nodes[intNodeIndex].Nodes[intGroupNodeIndex].BackColor = Color.LightGreen;
								}
							}

							// lockout highlighting

							if (Conversion.Val(Module1.varSite[x, CGroup, 0, 3]) == 1d)
							{
								treeSystems.Nodes[intNodeIndex].Nodes[intGroupNodeIndex].ForeColor = Color.Red;
							}
						}
					}
				}
			}
			// treeSystems.Sorted = frmSystemEditor.mnuTreeSort.Checked
			if (blnQuickDraw == false)
			{
				treeSystems.ExpandAll();
			}
			treeSystems.EndUpdate();
			Cursor = Cursors.Default;

			// Call FormWait(1, 1, 0)
			treeSystems.EndUpdate();
			// select all
			cmdCheckAll_Click(null, null);
		}


		private void frmPrintSetup_Load(object eventSender, EventArgs eventArgs)
		{

			{
				var withBlock = lstConv.Items;
				withBlock.Add("Display");
				withBlock.Add("Frequency");
				withBlock.Add("Step Size");
				withBlock.Add("Lockout");
				withBlock.Add("CTCSS/DCS");
				withBlock.Add("P25 NAC");
				withBlock.Add("Tone Lockout");
				withBlock.Add("Attenuation");
				withBlock.Add("Number Tag");
				withBlock.Add("Priority");
				withBlock.Add("Audio Type");
				withBlock.Add("Alert Level");
				withBlock.Add("Alert Tone Type");
				withBlock.Add("Alert Light Colour");
				withBlock.Add("Alert Light Pattern");
				withBlock.Add("Record Out");
				withBlock.Add("Modulation");
				withBlock.Add("Volume Offset");
				withBlock.Add("Comment");
			}
			{
				var withBlock1 = lstConv;

			}
			{
				var withBlock2 = lstTGID.Items;
				withBlock2.Add("Display");
				withBlock2.Add("TGID");
				withBlock2.Add("Lockout");
				withBlock2.Add("Number Tag");
				withBlock2.Add("Priority");
				withBlock2.Add("Audio Type");
				withBlock2.Add("Record Out");
				withBlock2.Add("Alert Level");
				withBlock2.Add("Alert Tone Type");
				withBlock2.Add("Alert Light Colour");
				withBlock2.Add("Alert Light Pattern");
				withBlock2.Add("Comment");
			}
			initForm();
		}
		public void UpdateFieldSelection()
		{
			// update the strCOlDatType field everytime the checkboxes are modified
			int intCnt;
			int intCol;
			intCol = 0;
			Array.Clear(strColDatType, 0, strColDatType.Length);
			{
				var withBlock = lstConv;
				var loopTo = withBlock.Items.Count - 1;
				for (intCnt = 0; intCnt <= loopTo; intCnt++)
				{
					if (withBlock.GetItemChecked(intCnt))
					{
						switch (intCnt)
						{
							case 0: // display
								strColDatType[intCol, 0] = "1";
								break;
							case 1: // freq
								strColDatType[intCol, 0] = "2";
								break;
							case 2: // step size
								strColDatType[intCol, 0] = "19";
								break;
							case 3: // lockout
								strColDatType[intCol, 0] = "5";
								break;
							case 4: // ctcss/dvs
								strColDatType[intCol, 0] = "9";
								break;
							case 5: // nac code
								strColDatType[intCol, 0] = "15";
								break;
							case 6: // tone lo
								strColDatType[intCol, 0] = "11";
								break;
							case 7: // aattenuation
								strColDatType[intCol, 0] = "6";
								break;
							case 8: // num tag
								strColDatType[intCol, 0] = "16";
								break;
							case 9: // pri
								strColDatType[intCol, 0] = "7";
								break;
							case 10: // audio type
								strColDatType[intCol, 0] = "12";
								break;
							case 11: // alert level
								strColDatType[intCol, 0] = "13";
								break;
							case 12: // alert tone type
								strColDatType[intCol, 0] = "8";
								break;
							case 13: // alert ligt colour
								strColDatType[intCol, 0] = "17";
								break;
							case 14: // alert light pattern
								strColDatType[intCol, 0] = "18";
								break;
							case 15: // recordu
								strColDatType[intCol, 0] = "3";
								break;
							case 16: // modulation
								strColDatType[intCol, 0] = "4";
								break;
							case 17: // vol offset
								strColDatType[intCol, 0] = "20";
								break;
							case 18: // comment
								strColDatType[intCol, 0] = "14";
								break;
						}
						intCol += 1;
					}
					else
					{
						strColDatType[intCnt, 0] = "";
					}

				}
			}
			intCol = 0;
			{
				var withBlock1 = lstTGID;
				var loopTo1 = withBlock1.Items.Count - 1;
				for (intCnt = 0; intCnt <= loopTo1; intCnt++)
				{
					if (withBlock1.GetItemChecked(intCnt))
					{
						switch (intCnt)
						{
							case 5: // audio type
								strColDatType[intCol, 1] = "6";
								break;
							case 7: // alert level
								strColDatType[intCol, 1] = "5";
								break;
							case 8: // alert tone type
								strColDatType[intCol, 1] = "4";
								break;
							case 9: // alert ligt colour
								strColDatType[intCol, 1] = "20";
								break;
							case 10: // alert light pattern
								strColDatType[intCol, 1] = "21";
								break;
							case 11: // comment
								strColDatType[intCol, 1] = "14";
								break;
							case 0: // display
								strColDatType[intCol, 1] = "1";
								break;
							case 1: // tgid
								strColDatType[intCol, 1] = "2";
								break;
							case 2: // lockout
								strColDatType[intCol, 1] = "3";
								break;
							case 3: // number tag
								strColDatType[intCol, 1] = "19";
								break;
							case 4: // priority
								strColDatType[intCol, 1] = "8";
								break;
							case 6: // record out
								strColDatType[intCol, 1] = "7";
								break;
						}
						intCol += 1;
					}
					else
					{
						strColDatType[intCnt, 1] = "";
					}

				}
			}
		}
		private void Form_Terminate_Renamed()
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}

		private void frmPrintSetup_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			cmdClose_Click(cmdClose, new EventArgs());
		}


		private void TabStrip1_Click()
		{

		}

		private void treeSystems_AfterCheck(object eventSender, TreeViewEventArgs eventArgs)
		{
			var Node = eventArgs.Node;
			var ParentNode = eventArgs.Node;
			int intNode, intGroupNode;
			bool blnLastGroup;
			string TreeKey;
			int intSysNode;

			if (!Module1.blnDebug)
				;

#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 70537


							Input:
							On Error Resume Next

							 */
			{
				var withBlock = treeSystems;
				TreeKey = Conversions.ToString(Node.Tag);
				if (Strings.Len(TreeKey) == 5 & !SkipChildSelect)
				{
					var loopTo = Node.Nodes.Count - 1;
					for (intNode = 0; intNode <= loopTo; intNode++)
						Node.Nodes[intNode].Checked = Node.Checked;
				}
				else if (Strings.Len(TreeKey) == 10)
				{
					ParentNode = Node.Parent;
					if (Node.Checked & !ParentNode.Checked)
					{
						SkipChildSelect = true;
						ParentNode.Checked = true;
						SkipChildSelect = false;
					}
				}

			}

		}
		public string SysKey(ref int intSystem)
		{
			string SysKeyRet = default;
			string strKey;
			strKey = null;
			// Adds the quicklockout key to a system

			if (!string.IsNullOrEmpty(Module1.varSite[intSystem, 0, 0, 4]) & Module1.varSite[intSystem, 0, 0, 4] != ".")
			{
				strKey = "[" + Strings.Format(Conversion.Val(Module1.varSite[intSystem, 0, 0, 4]), "00") + "] ";
			}

			// system type

			strKey = strKey + "[" + Module1.SysType[(int)Math.Round(Conversion.Val(Module1.varSite[intSystem, 0, 0, 3])), 1] + "] ";

			strKey = strKey + Module1.varSite[intSystem, 0, 0, 1];
			SysKeyRet = strKey;
			return SysKeyRet;
		}
		public string SiteKey(ref int intSystem, ref int intSite)
		{
			string SiteKeyRet = default;
			string strKey;
			strKey = null;
			// Adds the quicklockout key to a site

			if (!string.IsNullOrEmpty(Module1.varSite[intSystem, intSite, 0, 2]) & Module1.varSite[intSystem, intSite, 0, 2] != ".")
			{
				strKey = "[" + Strings.Format(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 2]), "00") + "] ";
			}


			if (Conversion.Val(Module1.varSite[intSystem, intSite, 0, 5]) == 3d)
			{
				strKey = strKey + "[" + Module1.SiteType[(int)Math.Round(Conversion.Val(Module1.varSite[intSystem, intSite, 0, 9])), 1] + "] ";
			}
			else
			{
				strKey = strKey + "[GRP] ";
			}

			strKey = strKey + Module1.varSite[intSystem, intSite, 0, 1];
			SiteKeyRet = strKey;
			return SiteKeyRet;
		}
		public string FontTag()
		{
			string FontTagRet = default;
			// Returns font tag for setup
			int WebFontSize;
			switch (intFontSize)
			{
				case 8:
					WebFontSize = 1;
					break;
				case 10:
					WebFontSize = 2;
					break;
				case 12:
					WebFontSize = 3;
					break;
				case 14:
					WebFontSize = 4;
					break;
				case 18:
					WebFontSize = 5;
					break;
				case 24:
					WebFontSize = 6;
					break;
				case 26:
					WebFontSize = 8;
					break;
				case 36:
					WebFontSize = 9;
					break;
				default:
					WebFontSize = 2;
					break;
			}

			FontTagRet = "<font face=$QUOTE$" + strFontName + "$QUOTE$ size=$QUOTE$" + WebFontSize.ToString() + "$QUOTE$>";
			return FontTagRet;

		}
		public string GenHTMLTable(int NumCol, int NumRow, object strData, int intTableWidth, int BorderWidth)
		{
			string GenHTMLTableRet = default;
			int intCol;
			int intRow;
			string strBuff;
			GenHTMLTableRet = null;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo Endfunction' at character 74281


							Input:
							On Error GoTo Endfunction

							 */
			if (strData is Array == false)
				return GenHTMLTableRet;
			// Writes out an HTML tables
			strBuff = null;
			strBuff = "<br><table border=$QUOTE$" + BorderWidth.ToString() + "$QUOTE$ cellpadding=$QUOTE$0$QUOTE$ cellspacing=$QUOTE$0$QUOTE$ bordercolor=$QUOTE$#000000$QUOTE$ width=$QUOTE$" + intTableWidth.ToString();
			strBuff += "$QUOTE$ bgcolor=$QUOTE$#FFFFFF$QUOTE$>";
			var loopTo = NumRow;
			for (intRow = 0; intRow <= loopTo; intRow++)
			{
				strBuff += "<tr>" + Constants.vbCr;
				var loopTo1 = NumCol - 1;
				for (intCol = 0; intCol <= loopTo1; intCol++)
					strBuff = Conversions.ToString(strBuff + Operators.ConcatenateObject(Operators.ConcatenateObject(Operators.ConcatenateObject("<td>" + FontTag() + "&nbsp;", strData(intRow, intCol)), "&nbsp;</font></td>"), Constants.vbCr));
				strBuff += "</tr>" + Constants.vbCr;
			}
			strBuff += "</table></div><br>";
		EndFunction:
			;

			GenHTMLTableRet = strBuff;
			return GenHTMLTableRet;
		}



		private void cmdPageSetup_Click(object sender, EventArgs e)
		{
			GenPrintBuff();
			prerender.ShowPageSetupDialog();
		}

		private void cmdPrintHTML_Click(object sender, EventArgs e)
		{
			prerender.DocumentText = null;
			GenPrintBuff();
			My.MyProject.Application.DoEvents();
			prerender.ShowSaveAsDialog();

		}
		public string GenCard()
		{
			string GenCardRet = default;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 75888


							Input:
							On Error Resume Next

							 */
			int intSystem, intSysCnt, intSite;
			int intNodeCnt;
			string strBuff, strBuff1;
			int intCnt, intCnt1;
			int intNode, intChildNode;
			string strNodeKey;
			bool blnFirstPage;
			int intRow = default, intMaxRow, intCol = default;
			bool blnDone;
			int intQK;
			int intColSize = 0;
			int intLine = -1;
			string strPage = null;
			string strExtraTags = null;
			int WebFontSize;
			string TempDir;
			int intFile;
			StreamWriter objStreamWriter;
			string ShellCode;
			var QKTable = new string[1001, 2];
			var QKOutput = new string[501, 7];
			Module1.blnAbortOp = false;
			UseWaitCursor = true;
			intFontSize = (int)Math.Round(Conversion.Val(Interaction.GetSetting("FreeSCAN", "Settings", "FontSize", "8")));
			if (intFontSize > 8)
			{
				intFontSize = intFontSize - 8;
				intColSize = intFontSize * 50;
			}

			// Now begin the primary loop to start adding things to the buffer
			for (intQK = 0; intQK <= 99; intQK++)
			{
				for (intSystem = 0; intSystem <= Module1.MaxSystems; intSystem++)
				{
					if (Module1.varSite[intSystem, 0, 0, 3] == "1" & (Module1.varSite[intSystem, 0, 0, 4] ?? "") == (intQK.ToString() ?? ""))
					{
						// this is a conventional system with a QK, add it to the list
						intLine += 1;
						QKTable[intLine, 0] = intQK.ToString();
						QKTable[intLine, 1] = Module1.varSite[intSystem, 0, 0, 1];
					}
					else if (!string.IsNullOrEmpty(Module1.varSite[intSystem, 0, 0, 3]))
					{
						// loop through all the sites looking for a QK
						for (intSite = 0; intSite <= Module1.MaxGroups; intSite++)
						{
							if ((Module1.varSite[intSystem, intSite, 0, 2] ?? "") == (intQK.ToString() ?? "") & Module1.varSite[intSystem, intSite, 0, 5] == "3")
							{
								intLine += 1;
								QKTable[intLine, 0] = intQK.ToString();
								QKTable[intLine, 1] = Module1.varSite[intSystem, intSite, 0, 1];
							}
							if (intLine == 1000)
								break;
						}
					}
					if (intLine == 1000)
						break;
				}
				if (intLine == 1000)
					break;
			}

			// Split the resulting variable into 3 columns
			intMaxRow = (int)Math.Round(intLine / 3d);
			if (intLine / 3d != Conversion.Int(intLine / 3d))
			{
				intMaxRow += 1;
			}
			var loopTo = intLine;
			for (intCnt = 0; intCnt <= loopTo; intCnt++)
			{
				QKOutput[intRow, intCol] = QKTable[intCnt, 0];
				QKOutput[intRow, intCol + 1] = QKTable[intCnt, 1];
				intRow += 1;
				if (intRow > intMaxRow)
				{
					intRow = 0;
					intCol += 2;
				}
			}
			strPage += GenHTMLTable(6, intMaxRow, QKOutput, 400 + intColSize, 0);
			GenCardRet = strPage;
		TerminateSub:
			;

			// Terminal Sub routine gracefully
			UseWaitCursor = false;
			return GenCardRet;
		}
	}
}