using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmImport : Form
	{
		private string strFilename;
		private bool blnBusy = false;
		private string strFileType;

		private void cmdChooseFile_Click(object eventSender, EventArgs eventArgs)
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo abort' at character 456


							Input:
							On Error GoTo abort

							 */
			string strBuff;
			string strFileVer;
			bool blnFileOpen = false;
			strBuff = "";
			// UPGRADE_WARNING: The CommonDialog CancelError property is not supported in Visual Basic .NET. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="8B377936-3DF7-4745-AA26-DD00FA5B9BE1"'
			// CommonDialog.CancelError = True
			// UPGRADE_WARNING: CommonDialog variable was not upgraded Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="671167DC-EA81-475D-B690-7A40C7BF4A23"'
			{
				var withBlock = OpenFileDialog1;
				// UPGRADE_WARNING: FileOpenConstants constant FileOpenConstants.cdlOFNHideReadOnly was upgraded to OpenFileDialog.ShowReadOnly which has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="DFCDE711-9694-47D7-9C50-45A99CD8E91E"'
				// UPGRADE_WARNING: MSComDlg.CommonDialog property CommonDialog.Flags was upgraded to CommonDialogOpen.ShowReadOnly which has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="DFCDE711-9694-47D7-9C50-45A99CD8E91E"'
				// UPGRADE_WARNING: FileOpenConstants constant FileOpenConstants.cdlOFNHideReadOnly was upgraded to OpenFileDialog.ShowReadOnly which has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="DFCDE711-9694-47D7-9C50-45A99CD8E91E"'
				withBlock.ShowReadOnly = false;
				// UPGRADE_WARNING: MSComDlg.CommonDialog property CommonDialog.Flags was upgraded to CommonDialogOpen.CheckFileExists which has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="DFCDE711-9694-47D7-9C50-45A99CD8E91E"'
				withBlock.CheckFileExists = true;
				withBlock.CheckPathExists = true;
				withBlock.FileName = "*.996";
				// UPGRADE_WARNING: Filter has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="9B7D5ADD-D8FE-4819-A36C-6DEDAF088CC7"'
				withBlock.Filter = "FreeSCAN (*.996)|*.996|All Files (*.*)|*.*";
				withBlock.Title = "Open File";
				withBlock.FilterIndex = 0;
				withBlock.Title = "Open File";
				withBlock.ShowDialog();
				// -- Did the user select a file name?
				if (string.IsNullOrEmpty(withBlock.FileName))
				{
					Interaction.MsgBox("Please enter a file name");
					return;
				}
				else
				{
					// -- Put some code here to save the file
					strFilename = withBlock.FileName;
				}
			}

			if (string.IsNullOrEmpty(strFilename) | strFilename == "*.996")
				return;
			if (Module1.FileExists(ref strFilename) == false)
			{
				Interaction.MsgBox("Cannot find the file " + strFilename + Constants.vbNewLine + "Please try again.");
				return;
			}
			lblFileName.Text = strFilename;
			// now that we have what we want, import it and display the list
			// determine if its a compatible file type
			FileSystem.FileOpen(1, strFilename, OpenMode.Input);
			FileSystem.Input(1, ref strBuff);
			FileSystem.FileClose(1);
			strFileType = strBuff;
			switch (strBuff ?? "")
			{
				// Case ".03BCD996T"               'old versions not supported anymore
				// LoadSysList99603()
				// Exit Sub
				// Case ".08BCD996T"
				// LoadSysList99603()
				// Exit Sub
				case ".7BCD996T":
					LoadSysList99607();
					return;
				default:
					Interaction.MsgBox("Sorry, but the file type " + strBuff + " is not compatible with this version of FreeSCAN. Please check the website for future updates and compatbility with file type " + strBuff);
					return;
			}

			return;
		abort:
			;

			Interaction.MsgBox("Critical error on import, unable to continue.");
			if (blnFileOpen == true)
				FileSystem.FileClose(1);
		}


		public void LoadSysList99603()
		{
			// loads a system list of of file type .03 BC996 for the user selecting which
			// systems they want to import
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo abort' at character 4796


							Input:
							On Error GoTo abort

							 */
			var sngPos = default(float);
			string strBuff1, strBuff, strTreeKey;
			int cnt, intSys;
			int intNumSys;
			var Systems = new string[701, 258, 6];
			int intNumGroup, intGroup;
			string GroupNodeIndex, TreeKey;
			TreeNode noditem;
			int intGroupNodeIndex = -1;
			int intNodeIndex = -1;
			bool blnFileOpen;
			string Marker;
			FileSystem.FileOpen(1, strFilename, OpenMode.Input);
			blnFileOpen = true;
			strBuff = "";
			treeview.Nodes.Clear();
			for (cnt = 1; cnt <= 271; cnt++) // radiosetting and custom search range, don't care
			{
				sngPos = sngPos + 1f;
				FileSystem.Input(1, ref strBuff);
			}
			FileSystem.Input(1, ref strBuff);

			intNumSys = (int)Math.Round(Conversion.Val(strBuff));
			sngPos = sngPos + 1f;

			if (intNumSys == 0)
			{
				Interaction.MsgBox("No systems were found in the selected file.");
			}

			var loopTo = intNumSys;
			for (intSys = 1; intSys <= loopTo; intSys++)
			{
				// download the first system
				sngPos = sngPos + 1f;
				FileSystem.Input(1, ref Systems[intSys, 0, 1]); // system name
				Systems[intSys, 0, 0] = sngPos.ToString(); // where to find it in the file
				FileSystem.Input(1, ref strBuff); // skip l/o status
				FileSystem.Input(1, ref Systems[intSys, 0, 3]); // sys type
				sngPos = sngPos + 2f;
				for (cnt = 1; cnt <= 59; cnt++) // skip everything else, since we don't care
				{
					sngPos = sngPos + 1f;
					FileSystem.Input(1, ref strBuff);
				}

				// *******************GROUP LEVEL
				sngPos = sngPos + 1f;
				FileSystem.Input(1, ref strBuff);
				intNumGroup = (int)Math.Round(Conversion.Val(strBuff));
				var loopTo1 = intNumGroup;
				for (intGroup = 1; intGroup <= loopTo1; intGroup++)
				{
					// group information
					sngPos = sngPos + 1f;
					FileSystem.Input(1, ref strBuff); // group name
					Systems[intSys, intGroup, 1] = strBuff; // group name
					Systems[intSys, intGroup, 0] = sngPos.ToString(); // position
																	  // dont care about the rest of the details
					for (cnt = 1; cnt <= 61; cnt++)
					{
						FileSystem.Input(1, ref strBuff);
						sngPos = sngPos + 1f;
					}
				}
			}
			FileSystem.FileClose(1);
			blnFileOpen = false;

			var loopTo2 = intNumSys;
			for (intSys = 1; intSys <= loopTo2; intSys++)
			{
				// populate the tree
				if (Systems[intSys, 0, 3] == "1")
				{
					Marker = "C";
				}
				else
				{
					Marker = "T";
				}
				// Tree key will be the position in the file
				TreeKey = "S" + Strings.Format(Conversion.Val(Systems[intSys, 0, 0]), "0000000");
				intNodeIndex += 1;
				noditem = treeview.Nodes.Add(Systems[intSys, 0, 1] + "     " + Marker);
				treeview.Nodes[intNodeIndex].Checked = true;
				treeview.Nodes[intNodeIndex].Tag = Systems[intSys, 0, 0];
				// if there are any groups, show them
				intGroupNodeIndex = -1;
				for (intGroup = 1; intGroup <= 257; intGroup++)
				{
					if (Conversion.Val(Systems[intSys, intGroup, 0]) != 0d) // is this a valid group?
					{
						intGroupNodeIndex += 1;
						GroupNodeIndex = TreeKey + "G" + Strings.Format(Conversion.Val(Systems[intSys, intGroup, 0]), "0000000");
						noditem = treeview.Nodes[intNodeIndex].Nodes.Add(Systems[intSys, intGroup, 1]);
						treeview.Nodes[intNodeIndex].Nodes[intGroupNodeIndex].Tag = Systems[intSys, intGroup, 0];
						treeview.Nodes[intNodeIndex].Nodes[intGroupNodeIndex].Checked = true;
						// UPGRADE_WARNING: Add method behavior has changed Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="DBD08912-7C17-401D-9BE9-BA85E7772B99"'
						// noditem = treeview.Nodes.Find(TreeKey, True)(0).Nodes.Add(GroupNodeIndex, Systems(intSys, intGroup, 1))
						// treeview.Nodes.Item(GroupNodeIndex).Checked = True
						// treeview.Nodes.Item(TreeKey).Tag = Systems(intSys, intGroup, 0)
					}
				}
			}
			cmdImportSys.Enabled = true;
			// ConvLegacyBP()
			return;
		abort:
			;

			Interaction.MsgBox("A critical error occured trying to import the file. Cannot continue.");
			if (blnFileOpen == true)
				FileSystem.FileClose(1);

		}
		public void LoadSysList99607()
		{
			// loads a system list of of file type .7 BC996 for the user selecting which
			// systems they want to import
			// If blnDebug = False Then On Error GoTo abort
			var sngPos = default(float);
			string strBuff;
			int cnt, intSys;
			int intNumSys;
			var Systems = new string[701, 258, 6];
			int intNumGroup, intGroup;
			string GroupNodeIndex, TreeKey;

			TreeNode noditem;
			int intGroupNodeIndex = -1;
			int intNodeIndex = -1;
			bool blnFileOpen;
			string Marker;
			FileSystem.FileOpen(1, strFilename, OpenMode.Input);
			blnFileOpen = true;
			treeview.Nodes.Clear();
			strBuff = "";
			for (cnt = 1; cnt <= 371; cnt++) // radiosetting and custom search range, don't care
			{
				sngPos = sngPos + 1f;
				FileSystem.Input(1, ref strBuff);
			}
			FileSystem.Input(1, ref strBuff);

			intNumSys = (int)Math.Round(Conversion.Val(strBuff));
			sngPos += 1f;

			if (intNumSys == 0)
			{
				Interaction.MsgBox("No systems were found in the selected file.");
			}

			var loopTo = intNumSys;
			for (intSys = 1; intSys <= loopTo; intSys++)
			{
				// download the first system
				sngPos = sngPos + 1f;
				FileSystem.Input(1, ref Systems[intSys, 0, 1]); // system name
				Systems[intSys, 0, 0] = sngPos.ToString(); // where to find it in the file
				FileSystem.Input(1, ref strBuff); // skip l/o status
				FileSystem.Input(1, ref Systems[intSys, 0, 3]); // sys type
				sngPos = sngPos + 2f;
				for (cnt = 1; cnt <= 59; cnt++) // skip everything else, since we don't care
				{
					sngPos = sngPos + 1f;
					FileSystem.Input(1, ref strBuff);
				}

				// *******************GROUP LEVEL
				sngPos = sngPos + 1f;
				FileSystem.Input(1, ref strBuff);
				intNumGroup = (int)Math.Round(Conversion.Val(strBuff));
				var loopTo1 = intNumGroup;
				for (intGroup = 1; intGroup <= loopTo1; intGroup++)
				{
					// group information
					sngPos = sngPos + 1f;
					FileSystem.Input(1, ref strBuff); // group name
					Systems[intSys, intGroup, 1] = strBuff; // group name
					Systems[intSys, intGroup, 0] = sngPos.ToString(); // position
																	  // dont care about the rest of the details
					for (cnt = 1; cnt <= 61; cnt++)
					{
						FileSystem.Input(1, ref strBuff);
						sngPos = sngPos + 1f;
					}
				}
			}

			FileSystem.FileClose(1);
			blnFileOpen = false;

			var loopTo2 = intNumSys;
			for (intSys = 1; intSys <= loopTo2; intSys++)
			{
				// populate the tree
				if (Systems[intSys, 0, 3] == "1")
				{
					Marker = "C";
				}
				else
				{
					Marker = "T";
				}
				// Tree key will be the position in the file
				TreeKey = "S" + Strings.Format(Conversion.Val(Systems[intSys, 0, 0]), "0000000");
				intNodeIndex += 1;
				noditem = treeview.Nodes.Add(Systems[intSys, 0, 1] + "     " + Marker);
				noditem.Name = TreeKey;
				treeview.Nodes[intNodeIndex].Checked = true;
				treeview.Nodes[intNodeIndex].Tag = Systems[intSys, 0, 0];
				// if there are any groups, show them
				intGroupNodeIndex = -1;
				for (intGroup = 1; intGroup <= 257; intGroup++)
				{
					if (Conversion.Val(Systems[intSys, intGroup, 0]) != 0d) // is this a valid group?
					{
						intGroupNodeIndex += 1;
						GroupNodeIndex = TreeKey + "G" + Strings.Format(Conversion.Val(Systems[intSys, intGroup, 0]), "0000000");
						noditem = treeview.Nodes[intNodeIndex].Nodes.Add(Systems[intSys, intGroup, 1]);
						noditem.Tag = Systems[intSys, intGroup, 0];
						noditem.Checked = true;
						noditem.Name = GroupNodeIndex;
					}
				}
			}
			cmdImportSys.Enabled = true;
			// ConvLegacyBP()
			return;
		abort:
			;

			Interaction.MsgBox("A critical error occured trying to import the file. Cannot continue.");
			if (blnFileOpen == true)
				FileSystem.FileClose(1);

		}
		private void cmdClearAll_Click(object eventSender, EventArgs eventArgs)
		{
			int intNode;
			var loopTo = treeview.Nodes.Count - 1;
			for (intNode = 0; intNode <= loopTo; intNode++)

				treeview.Nodes[intNode].Checked = false;
		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			if (My.MyProject.Forms.lblSiteNote.Visible == true)
			{
				My.MyProject.Forms.lblSiteNote.Enabled = true;
				My.MyProject.Forms.lblSiteNote.Activate();
				My.MyProject.Forms.lblSiteNote.DrawSystemTree();
			}
			else
			{
				My.MyProject.Forms.lblSiteNote.Visible = true;
				My.MyProject.Forms.lblSiteNote.Enabled = true;
				My.MyProject.Forms.lblSiteNote.Activate();
			}
		}

		public void cmdImportSys_Click(object eventSender, EventArgs eventArgs)
		{
			// load a system from disk into memory
			switch (strFileType ?? "")
			{
				// Case ".03BCD996T"
				// ImportFrom996()
				// Case ".08BCD996T"
				// ImportFrom996()
				case ".7BCD996T":
					// Case ".10BCD396T"
					// ImportFrom396()
					ImportFrom996();
					break;
				default:
					Interaction.MsgBox("Cannot import this file, the format is not supported.");
					break;

			}

		}
		public void ShowStat(ref int intTotSys, ref int intSys, ref int intSiteCnt, ref int intChanCnt, ref int intTrnCnt)
		{
			// displays statistics as to how well the import is going

			lblStat[0].Text = intSys.ToString();

			lblStat[1].Text = intSiteCnt.ToString();

			lblStat[2].Text = intChanCnt.ToString();

			lblStat[3].Text = intTrnCnt.ToString();

			if (intTotSys > 0)
			{


				barComplete.Value = (int)Math.Round(Conversion.Int(intSys / (double)intTotSys * 100d));
			}
			else
			{
				barComplete.Value = 0;
			}
			Application.DoEvents();
		}
		private void cmdSelectAll_Click(object eventSender, EventArgs eventArgs)
		{
			int intNode;
			var loopTo = treeview.Nodes.Count - 1;
			for (intNode = 0; intNode <= loopTo; intNode++)

				// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
				treeview.Nodes[intNode].Checked = true;
		}
		public void ImportFrom996()
		{
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorGoToStatementSyntax - see comment for details
			/* Cannot convert OnErrorGoToStatementSyntax, CONVERSION ERROR: Conversion for OnErrorGoToLabelStatement not implemented, please report this issue in 'On Error GoTo abort' at character 16972


							Input:
							On Error GoTo abort

							 */
			int intParam, intTotalTrunkFreq, ChanNum, intNumSys = default, intSys = default;
			string strFileVer;
			bool blnFileOpen, blnFailed;
			int intNodeCount;
			float sngPos = default, sngTargetPos;
			int intNumGroup, intNumChannel;
			string strBuff;
			int intGroup, intNode, intIndex = default, intSubNode;
			var strIndex = new string[2001, 2];
			// counters
			int intGroupCount = default, intSysCount = default, intChannelCount = default;
			string strBuff1, strbuff2;
			var intTrnCnt = default(int);
			var strBuffA = new string[11];
			int intCnt, intChan, intChanNum, intTrunkCount;
			var ChanBuff = new string[32];
			bool blnTrunkMem = default, blnLegacy;
			// strIndex x,y y=0 Old Index, y=1 New Index
			FileSystem.FileOpen(1, strFilename, OpenMode.Input);
			blnFileOpen = true;
			blnFailed = false;
			strBuff = "";
			strbuff2 = null;
			strFileVer = null;
			intNodeCount = treeview.Nodes.Count;
			// begin setup
			strBuff1 = "Experience the timeless beauty of being a woman";
			FileSystem.Input(1, ref strFileVer);
			sngPos = sngPos + 1f;
			if (strFileVer == ".7BCD996T")
			{
				blnLegacy = false;
			}
			else
			{
				blnLegacy = true;
			}
			if (blnLegacy == false)
			{
				intCnt = 370;
			}
			else
			{
				intCnt = 270;
			}
			var loopTo = intCnt;
			for (intParam = 1; intParam <= loopTo; intParam++) // radiosetting and custom search range, don't care
			{
				sngPos += 1f;
				FileSystem.Input(1, ref strBuff);
			}
			sngPos = sngPos + 1f;
			FileSystem.Input(1, ref strBuff);

			var loopTo1 = intNodeCount - 1;
			for (intNode = 0; intNode <= loopTo1; intNode++)
			{
				// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
				if (Strings.Len(treeview.Nodes[intNode].Name) == 8 & treeview.Nodes[intNode].Checked == true)
				{
					intNumSys += 1;
				}
			}
			{
				var withBlock = treeview;

				var loopTo2 = intNodeCount - 1;
				for (intNode = 0; intNode <= loopTo2; intNode++)
				{
					ShowStat(ref intNumSys, ref intSysCount, ref intGroupCount, ref intChannelCount, ref intTrnCnt);
					// are we downloading this system?
					if (withBlock.Nodes[intNode].Checked == true & blnFailed == false)
					{
						// yes we are
						// grab the position we want
						// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
						sngTargetPos = (float)Conversion.Val(Strings.Right(withBlock.Nodes[intNode].Name, 7));
						sngTargetPos = sngTargetPos - 1f;
						// are we already there
						if (sngPos == sngTargetPos)
						{
						}
						// ok we are, good
						else if (sngPos < sngTargetPos)  // advance till we get there
						{
							while (sngPos != sngTargetPos)
							{
								sngPos = sngPos + 1f;
								FileSystem.Input(1, ref strBuff);
							}
						}
						else if (sngPos > sngTargetPos)  // this should never happen
						{
							Interaction.MsgBox("Critical error, target position fault, cannot load systems.");

							blnFailed = true;
							break;
						}
						// is this a site or a group
						// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
						if (Strings.Len(withBlock.Nodes[intNode].Name) == 8 & !blnFailed) // its a system
						{

							// begin downloading all site information

							intSys = Module1.GetFreeSysNum();

							intSysCount = intSysCount + 1;
							Module1.RadioSetting[20] = (Conversion.Val(Module1.RadioSetting[20]) + 1d).ToString();
							ShowStat(ref intNumSys, ref intSysCount, ref intGroupCount, ref intChannelCount, ref intTrnCnt);
							if (intSys == -1)
							{
								blnFailed = true;
								Interaction.MsgBox("Insufficient memory to import any more systems. Delete some and try again.");
								FileSystem.FileClose(1);
								return;
							}
							for (intParam = 1; intParam <= 62; intParam++)
							{
								sngPos = sngPos + 1f;
								FileSystem.Input(1, ref strBuff);
								Module1.varSite[intSys, 0, 0, intParam] = strBuff;
							}

							Module1.varSite[intSys, 0, 0, 23] = Module1.CreateGroupID(); // insert a new id here
							sngPos += 1f;
							FileSystem.Input(1, ref strBuff); // number of groups to follow

						}
						// this checks to see if there are any subnodes
						var loopTo3 = withBlock.Nodes[intNode].Nodes.Count - 1;
						for (intSubNode = 0; intSubNode <= loopTo3; intSubNode++)
						{
							if (Strings.Len(withBlock.Nodes[intNode].Nodes[intSubNode].Name) == 16 & withBlock.Nodes[intNode].Nodes[intSubNode].Checked)  // its a group
							{

								intGroup = Module1.GetFreeGroupNum(ref intSys);

								intGroupCount = intGroupCount + 1;
								ShowStat(ref intNumSys, ref intSysCount, ref intGroupCount, ref intChannelCount, ref intTrnCnt);
								if (intGroup == -1) // fail, insufficient resources
								{
									Interaction.MsgBox("Insufficient memory, loading of some groups has failed.");
								}
								else
								{
									// load all the group/site paramaters
									for (intParam = 1; intParam <= 62; intParam++)
									{
										sngPos = sngPos + 1f;
										FileSystem.Input(1, ref strBuff);
										Module1.varSite[intSys, intGroup, 0, intParam] = strBuff;
										// save the site/group key for later use
										if (intParam == 10)
										{
											intIndex = intIndex + 1;
											// group index is reassigned to avoid major problems
											strIndex[intIndex, 0] = Module1.varSite[intSys, intGroup, 0, intParam];

											Module1.varSite[intSys, intGroup, 0, intParam] = Module1.CreateGroupID();
											strIndex[intIndex, 1] = Module1.varSite[intSys, intGroup, 0, intParam];
										}
									}

								}
							}
							else if (Strings.Len(withBlock.Nodes[intNode].Nodes[intSubNode].Name) == 16 & !withBlock.Nodes[intNode].Nodes[intSubNode].Checked)
							{
								// This is an unchecked node, skip it
								for (intParam = 1; intParam <= 62; intParam++)
								{
									sngPos += 1f;
									FileSystem.Input(1, ref strBuff);
								}
							} // what kind of node
						}
					} // is this a node we want?
				}
			}
			// grab the index of the last group
			// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
			// strBuff = CStr(Val(VB.Right(treeview.Nodes.Item(treeview.Nodes.Count - 1).Name, 7)) + 62) 'this is the very last position of the last group, before trunking freqs begin
			// now advance till we get at the start of the very last group
			while (strBuff1 != "TrunkSection")
			{
				sngPos += 1f;
				FileSystem.Input(1, ref strBuff1);
			}
			// start downloading channels
			// start with trunk frequencies
			FileSystem.Input(1, ref strBuff);
			intTrunkCount = (int)Math.Round(Conversion.Val(strBuff));
			if (intTrunkCount > 0 & blnTrunkMem == false) // are there any trunk frequencies to download?
			{
				var loopTo4 = intTrunkCount;
				for (intParam = 1; intParam <= loopTo4; intParam++)
				{
					FileSystem.Input(1, ref strBuff);
					FileSystem.Input(1, ref strBuff1);
					FileSystem.Input(1, ref strbuff2);
					if (blnLegacy == false)
					{
						for (intCnt = 3; intCnt <= 10; intCnt++)
							FileSystem.Input(1, ref strBuffA[intCnt]);
					}

					// do we care about this particular frequencies
					var loopTo5 = intIndex;
					for (intGroup = 1; intGroup <= loopTo5; intGroup++)
					{
						if ((strIndex[intGroup, 0] ?? "") == (strbuff2 ?? "") & blnTrunkMem == false) // The group ID matches, so download
						{

							intNode = Module1.InsertTrunkFreq(ref strIndex[intGroup, 1]);
							if (intNode == -1) // insuffcient memory
							{
								Interaction.MsgBox("Insufficient memory to download any more trunking frequencies. Remaining will be ignored.");
								blnTrunkMem = true;
							}
							else
							{
								ShowStat(ref intNumSys, ref intSysCount, ref intGroupCount, ref intChannelCount, ref intTrnCnt);
								// store data
								intTrnCnt = intTrnCnt + 1;
								Module1.strTrunkFreq[intNode, 0] = strBuff; // freq
								Module1.strTrunkFreq[intNode, 1] = strBuff1;
								if (blnLegacy == false)
								{
									for (intCnt = 3; intCnt <= 10; intCnt++)
										Module1.strTrunkFreq[intNode, intCnt] = strBuffA[intCnt];

									if (Strings.InStr(strBuff1, "!") != 0) // seperate lockout status
									{
										// lockout is always off because sometimes its set to 1
										// strTrunkFreq(intNode, 3) = CStr(Val(OldMid(strBuff1, 2, 1)))
										Module1.strTrunkFreq[intNode, 1] = Conversion.Val(strBuff1).ToString();
									}
									else
									{
										Module1.strTrunkFreq[intNode, 3] = "0";
									} // no lockout is available so set to off
								}
								else
								{
									// set defaults
									Module1.strTrunkFreq[intNode, 3] = "0"; // lockout
									Module1.strTrunkFreq[intNode, 4] = "NONE"; // NUmber tag
									Module1.strTrunkFreq[intNode, 5] = "0";
								} // volume offset
							}
						}
					}
				}
			}
			FileSystem.Input(1, ref strBuff); // search lockouts
											  // dont care about sngPOS any more
			while (!(strBuff == "SEARCHLOCKOUTS" | FileSystem.EOF(1) == true))
				FileSystem.Input(1, ref strBuff);
			if (FileSystem.EOF(1) == true)
				Interaction.MsgBox("reached end of file");
			if (strBuff != "SEARCHLOCKOUTS")
			{
				Interaction.MsgBox("Positional error reading search lockouts. Cannot import channels");
			}
			else
			{
				FileSystem.Input(1, ref strBuff); // number of search lockouts to expect
				var loopTo6 = (int)Math.Round(Conversion.Val(strBuff));
				for (intParam = 1; intParam <= loopTo6; intParam++)
					FileSystem.Input(1, ref strBuff1);
			} // dont give a damn about lockouts

			// download channel data
			FileSystem.Input(1, ref strBuff);
			if (strBuff != "CHANDATA")
			{
				Interaction.MsgBox("Channel data header mismatch, channel information will not be imported.");
			}
			else
			{
				// import channel input
				FileSystem.Input(1, ref strBuff);
				intTrunkCount = (int)Math.Round(Conversion.Val(strBuff));
				// are there any channnels to download?
				blnTrunkMem = false;
				if (intTrunkCount > 0)
				{
					var loopTo7 = intTrunkCount;
					for (intChan = 1; intChan <= loopTo7; intChan++)
					{
						// load the channel into the buff
						for (intParam = 1; intParam <= 30; intParam++)
						{
							FileSystem.Input(1, ref strBuff);
							ChanBuff[intParam] = strBuff;
						}
						// is this a channel we want?
						var loopTo8 = intIndex;
						for (intCnt = 1; intCnt <= loopTo8; intCnt++)
						{
							if ((strIndex[intCnt, 0] ?? "") == (ChanBuff[10] ?? "")) // yes we want this
							{

								intChannelCount = intChannelCount + 1;
								ShowStat(ref intNumSys, ref intSysCount, ref intGroupCount, ref intChannelCount, ref intTrnCnt);

								intChanNum = Module1.InsertChan(ref strIndex[intCnt, 1], true); // reassign to the new group id
								if (intChanNum == -1 & blnTrunkMem == false)
								{
									Interaction.MsgBox("Sorry, but the channel memory is full. No more channels can be imported.");
									blnTrunkMem = true;
									intChan = intTrunkCount;
									intCnt = intIndex;
								}
								else if (intChanNum > 0 & blnTrunkMem == false)
								{
									for (intParam = 1; intParam <= 30; intParam++)
										Module1.ChanInfo[intChanNum, intParam] = ChanBuff[intParam];
									Module1.ChanInfo[intChanNum, 10] = strIndex[intCnt, 1]; // assign correct group ID
								}
							}
						}
					}
				}
			}
			FileSystem.FileClose(1);
			blnFileOpen = false;
			Module1.blnChgSaved = false;


			strBuff = ((int)Interaction.MsgBox("Import complete." + Constants.vbNewLine + "Systems: " + intSysCount + Constants.vbNewLine + "Sites / Groups: " + intGroupCount + Constants.vbNewLine + "Channels: " + intChannelCount, (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Information), "Import complete")).ToString();
			Mod996.ConvLegacyBP();
			return;
		abort:
			;

			Interaction.MsgBox("Critical error, loading of file failed, aborting. Error code " + Information.Err().Number);
			if (blnFileOpen == true)
				FileSystem.FileClose(1);
		}
		// UPGRADE_WARNING: Form event frmImport.Activate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void frmImport_Activated(object eventSender, EventArgs eventArgs)
		{
			// Call Form_Load
		}
		public void ImportFrom396()
		{
			try
			{
				int intParam, intTotalTrunkFreq, ChanNum, intNumSys = default, intSys = default;
				string strFileVer;
				bool blnFileOpen, blnFailed;
				int intNodeCount;
				float sngPos = default, sngTargetPos;
				int intNumGroup, intNumChannel;
				string strBuff;
				int intGroup, intNode, intIndex = default;
				var strIndex = new string[2001, 2];
				// counters
				string intChannelCount, intSysCount, intGroupCount, strbuff2;
				string strBuff1;
				var intTrnCnt = default(int);
				int intCnt, intChan, intChanNum, intTrunkCount;
				var ChanBuff = new string[32];
				bool blnTrunkMem = default, blnTrunkSys = default;
				strBuff = "";
				// strIndex x,y y=0 Old Index, y=1 New Index
				FileSystem.FileOpen(1, strFilename, OpenMode.Input);
				blnFileOpen = true;
				blnFailed = false;
				intChannelCount = 0.ToString();
				intGroupCount = 0.ToString();
				intSysCount = 0.ToString();
				strbuff2 = null;
				intNodeCount = treeview.Nodes.Count;
				// begin setup
				strBuff1 = "Experience the timeless beauty of being a woman";
				for (intParam = 1; intParam <= 271; intParam++) // radiosetting and custom search range, don't care
				{
					sngPos = sngPos + 1f;
					FileSystem.Input(1, ref strBuff);
				}
				sngPos = sngPos + 1f;
				FileSystem.Input(1, ref strBuff);

				var loopTo = intNodeCount;
				for (intNode = 1; intNode <= loopTo; intNode++)
				{
					// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
					if (Strings.Len(treeview.Nodes[intNode].Name) == 8 & treeview.Nodes[intNode].Checked == true)
					{
						intNumSys = intNumSys + 1;
					}
				}
				{
					var withBlock = treeview;

					var loopTo1 = intNodeCount;
					for (intNode = 1; intNode <= loopTo1; intNode++)
					{

						int argintSys = Conversions.ToInteger(intSysCount);
						int argintSiteCnt = Conversions.ToInteger(intGroupCount);
						int argintChanCnt = Conversions.ToInteger(intChannelCount);
						ShowStat(ref intNumSys, ref argintSys, ref argintSiteCnt, ref argintChanCnt, ref intTrnCnt);
						intSysCount = argintSys.ToString();
						intGroupCount = argintSiteCnt.ToString();
						intChannelCount = argintChanCnt.ToString();
						// are we downloading this system?
						// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
						if (withBlock.Nodes[intNode].Checked == true & blnFailed == false)
						{
							// yes we are
							// grab the position we want
							// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
							sngTargetPos = (float)Conversion.Val(Strings.Right(withBlock.Nodes[intNode].Name, 7));
							sngTargetPos = sngTargetPos - 1f;
							// are we already there
							if (sngPos == sngTargetPos)
							{
							}
							// ok we are, good
							else if (sngPos < sngTargetPos)  // advance till we get there
							{
								while (sngPos != sngTargetPos)
								{
									sngPos = sngPos + 1f;
									FileSystem.Input(1, ref strBuff);
								}
							}
							else if (sngPos > sngTargetPos)  // this should never happen
							{
								Interaction.MsgBox("Critical error, target position fault, cannot load systems.");

								intNode = intNodeCount;
								blnFailed = true;
							}
							// is this a site or a group
							// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
							if (Strings.Len(withBlock.Nodes[intNode].Name) == 8) // its a system
							{
								if (blnFailed == false)
								{
									// see if trunk system conversion needs to take place
									if (blnTrunkSys == true)
									{
										int argintSys1 = intSys;
										ImportTrunkSys(ref argintSys1);
									} // import a trunk system, incase the last one was it
									  // UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
									if (Strings.Right(withBlock.Nodes[intNode].Text, 1) == "C")
									{
										blnTrunkSys = false;
									}
									// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
									else if (Strings.Right(withBlock.Nodes[intNode].Text, 1) == "T")
									{
										blnTrunkSys = true;
									}
									// begin downloading all site information

									intSys = Module1.GetFreeSysNum();

									intSysCount = (Conversions.ToDouble(intSysCount) + 1d).ToString();
									Module1.RadioSetting[20] = (Conversion.Val(Module1.RadioSetting[20]) + 1d).ToString();
									int argintSys2 = Conversions.ToInteger(intSysCount);
									int argintSiteCnt1 = Conversions.ToInteger(intGroupCount);
									int argintChanCnt1 = Conversions.ToInteger(intChannelCount);
									ShowStat(ref intNumSys, ref argintSys2, ref argintSiteCnt1, ref argintChanCnt1, ref intTrnCnt);
									intSysCount = argintSys2.ToString();
									intGroupCount = argintSiteCnt1.ToString();
									intChannelCount = argintChanCnt1.ToString();
									if (intSys == -1)
									{
										blnFailed = true;
										Interaction.MsgBox("Insufficient memory to import any more systems. Delete some and try again.");
										FileSystem.FileClose(1);
										return;
									}
									for (intParam = 1; intParam <= 62; intParam++)
									{
										sngPos = sngPos + 1f;
										FileSystem.Input(1, ref strBuff);
										Module1.varSite[intSys, 0, 0, intParam] = strBuff;
									}

									Module1.varSite[intSys, 0, 0, 23] = Module1.CreateGroupID(); // insert a new id here
									sngPos = sngPos + 1f;
									FileSystem.Input(1, ref strBuff); // number of groups to follow
									int argintSys3 = intSys;
									SetupSysParam(ref argintSys3); // sets up basic system paramters unset on the 396
								}
							}
							// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
							else if (Strings.Len(withBlock.Nodes[intNode].Name) == 16)  // its a group
							{

								intGroup = Module1.GetFreeGroupNum(ref intSys);

								intGroupCount = (Conversions.ToDouble(intGroupCount) + 1d).ToString();
								int argintSys4 = Conversions.ToInteger(intSysCount);
								int argintSiteCnt2 = Conversions.ToInteger(intGroupCount);
								int argintChanCnt2 = Conversions.ToInteger(intChannelCount);
								ShowStat(ref intNumSys, ref argintSys4, ref argintSiteCnt2, ref argintChanCnt2, ref intTrnCnt);
								intSysCount = argintSys4.ToString();
								intGroupCount = argintSiteCnt2.ToString();
								intChannelCount = argintChanCnt2.ToString();
								if (intGroup == -1) // fail, insufficient resources
								{
									Interaction.MsgBox("Insufficient memory, loading of some groups has failed.");
								}
								else
								{
									// load all the group/site paramaters
									for (intParam = 1; intParam <= 62; intParam++)
									{
										sngPos = sngPos + 1f;
										FileSystem.Input(1, ref strBuff);
										Module1.varSite[intSys, intGroup, 0, intParam] = strBuff;
										// save the site/group key for later use
										if (intParam == 10)
										{
											intIndex = intIndex + 1;
											// group index is reassigned to avoid major problems
											strIndex[intIndex, 0] = Module1.varSite[intSys, intGroup, 0, intParam];

											Module1.varSite[intSys, intGroup, 0, intParam] = Module1.CreateGroupID();
											strIndex[intIndex, 1] = Module1.varSite[intSys, intGroup, 0, intParam];
										}
									}
								} // blnfailed=false
							} // what kind of node
						} // is this a node we want?
					}
					if (blnTrunkSys == true)
					{
						int argintSys5 = intSys;
						ImportTrunkSys(ref argintSys5);
					} // import a trunk system
				}
				// grab the index of the last group
				// UPGRADE_WARNING: Lower bound of collection TreeView.Nodes has changed from 1 to 0. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A3B628A0-A810-4AE2-BFA2-9E7A29EB9AD0"'
				strBuff = (Conversion.Val(Strings.Right(treeview.Nodes[treeview.Nodes.Count].Name, 7)) + 62d).ToString(); // this is the very last position of the last group, before trunking freqs begin
																														  // now advance till we get at the start of the very last group
				while ((double)sngPos < Conversion.Val(strBuff))
				{
					sngPos = sngPos + 1f;
					FileSystem.Input(1, ref strBuff1);
				}


				// start downloading channels
				// start with trunk frequencies
				FileSystem.Input(1, ref strBuff);
				intTrunkCount = (int)Math.Round(Conversion.Val(strBuff));
				if (intTrunkCount > 0 & blnTrunkMem == false) // are there any trunk frequencies to download?
				{
					var loopTo2 = intTrunkCount;
					for (intParam = 1; intParam <= loopTo2; intParam++)
					{
						FileSystem.Input(1, ref strBuff);
						FileSystem.Input(1, ref strBuff1);
						FileSystem.Input(1, ref strbuff2);
						// do we care about this particular frequencies
						var loopTo3 = intIndex;
						for (intGroup = 1; intGroup <= loopTo3; intGroup++)
						{

							if ((strIndex[intGroup, 0] ?? "") == (strbuff2 ?? "") & blnTrunkMem == false) // The group ID matches, so download
							{

								intNode = Module1.InsertTrunkFreq(ref strIndex[intGroup, 1]);
								if (intNode == -1) // insuffcient memory
								{
									Interaction.MsgBox("Insufficient memory to download any more trunking frequencies. Remaining will be ignored.");
									blnTrunkMem = true;
								}
								else
								{
									int argintSys6 = Conversions.ToInteger(intSysCount);
									int argintSiteCnt3 = Conversions.ToInteger(intGroupCount);
									int argintChanCnt3 = Conversions.ToInteger(intChannelCount);
									ShowStat(ref intNumSys, ref argintSys6, ref argintSiteCnt3, ref argintChanCnt3, ref intTrnCnt);
									intSysCount = argintSys6.ToString();
									intGroupCount = argintSiteCnt3.ToString();
									intChannelCount = argintChanCnt3.ToString();
									// store data
									intTrnCnt = intTrnCnt + 1;
									Module1.strTrunkFreq[intNode, 0] = strBuff; // freq
									Module1.strTrunkFreq[intNode, 1] = strBuff1;
								}
							}
						}
					}
				}
				FileSystem.Input(1, ref strBuff); // search lockouts
												  // dont care about sngPOS any more
				while (!(strBuff == "SEARCHLOCKOUTS" | FileSystem.EOF(1) == true))
					FileSystem.Input(1, ref strBuff);
				if (FileSystem.EOF(1) == true)
					Interaction.MsgBox("reached end of file");
				if (strBuff != "SEARCHLOCKOUTS")
				{
					Interaction.MsgBox("Positional error reading search lockouts. Cannot import channels");
				}
				else
				{
					FileSystem.Input(1, ref strBuff); // number of search lockouts to expect
					var loopTo4 = (int)Math.Round(Conversion.Val(strBuff));
					for (intParam = 1; intParam <= loopTo4; intParam++)
						FileSystem.Input(1, ref strBuff1);
				} // dont give a damn about lockouts

				// download channel data
				FileSystem.Input(1, ref strBuff);
				if (strBuff != "CHANDATA")
				{
					Interaction.MsgBox("Channel data header mismatch, channel information will not be imported.");
				}
				else
				{
					// import channel input
					FileSystem.Input(1, ref strBuff);
					intTrunkCount = (int)Math.Round(Conversion.Val(strBuff));
					// are there any channnels to download?
					blnTrunkMem = false;
					if (intTrunkCount > 0)
					{
						var loopTo5 = intTrunkCount;
						for (intChan = 1; intChan <= loopTo5; intChan++)
						{
							// load the channel into the buff
							for (intParam = 1; intParam <= 30; intParam++)
							{
								FileSystem.Input(1, ref strBuff);
								ChanBuff[intParam] = strBuff;
							}
							// is this a channel we want?
							var loopTo6 = intIndex;
							for (intCnt = 1; intCnt <= loopTo6; intCnt++)
							{
								if ((strIndex[intCnt, 0] ?? "") == (ChanBuff[10] ?? "")) // yes we want this
								{

									intChannelCount = (Conversions.ToDouble(intChannelCount) + 1d).ToString();
									int argintSys7 = Conversions.ToInteger(intSysCount);
									int argintSiteCnt4 = Conversions.ToInteger(intGroupCount);
									int argintChanCnt4 = Conversions.ToInteger(intChannelCount);
									ShowStat(ref intNumSys, ref argintSys7, ref argintSiteCnt4, ref argintChanCnt4, ref intTrnCnt);
									intSysCount = argintSys7.ToString();
									intGroupCount = argintSiteCnt4.ToString();
									intChannelCount = argintChanCnt4.ToString();

									intChanNum = Module1.InsertChan(ref strIndex[intCnt, 1], true); // reassign to the new group id
									if (intChanNum == -1 & blnTrunkMem == false)
									{
										Interaction.MsgBox("Sorry, but the channel memory is full. No more channels can be imported.");
										blnTrunkMem = true;
										intChan = intTrunkCount;
										intCnt = intIndex;
									}
									else if (intChanNum > 0 & blnTrunkMem == false)
									{
										for (intParam = 1; intParam <= 30; intParam++)
											Module1.ChanInfo[intChanNum, intParam] = ChanBuff[intParam];
										Module1.ChanInfo[intChanNum, 10] = strIndex[intCnt, 1]; // assign correct group ID
									}
								}
							}
						}
					}
				}
				FileSystem.FileClose(1);
				blnFileOpen = false;



				strBuff = ((int)Interaction.MsgBox("Import complete." + Constants.vbNewLine + "Systems: " + intSysCount + Constants.vbNewLine + "Sites / Groups: " + intGroupCount + Constants.vbNewLine + "Channels: " + intChannelCount, (MsgBoxStyle)((int)MsgBoxStyle.OkOnly + (int)MsgBoxStyle.Information), "Import complete")).ToString();

				return;
			}
			catch
			{

				Interaction.MsgBox("Critical error, loading of file failed, aborting. Error code " + Information.Err().Number);
				if (blnFileOpen == true)
					FileSystem.FileClose(1);
			}
		}

		private void frmImport_FormClosing(object sender, FormClosingEventArgs e)
		{
			cmdClose_Click(null, null);

		}
		public void frmImport_Load(object eventSender, EventArgs eventArgs)
		{
			cmdImportSys.Enabled = false;
			treeview.Nodes.Clear();
			lblFileName.Text = "(None)";
			strFilename = "";
			int argintTotSys = 0;
			int argintSys = 0;
			int argintSiteCnt = 0;
			int argintChanCnt = 0;
			int argintTrnCnt = 0;
			ShowStat(ref argintTotSys, ref argintSys, ref argintSiteCnt, ref argintChanCnt, ref argintTrnCnt);
		}

		private void treeview_AfterCheck(object eventSender, TreeViewEventArgs eventArgs)
		{
			if (blnBusy)
				return;
			blnBusy = true;
			var Node = eventArgs.Node;
			int intGroupNode;
			Node = eventArgs.Node;
			{
				var withBlock = treeview;
				// if a group was checked, check its parent as well
				// check to see if a group was checked, make sure the respective system is enabled
				if (Node.Checked == true & Strings.Len(Node.Name) == 16) // a group was checked
				{
					Node.Parent.Checked = true;
				}
				// a system was cleared, clear all groups
				if (Node.Checked == false & Strings.Len(Node.Name) == 8)
				{
					intGroupNode = Node.Nodes.Count - 1;
					var loopTo = intGroupNode;
					for (intGroupNode = 0; intGroupNode <= loopTo; intGroupNode++)
						Node.Nodes[intGroupNode].Checked = false;
				}

				else if (Node.Checked == true & Strings.Len(Node.Name) == 8)
				{
					// a system was checked, automatically check all the groups below
					intGroupNode = Node.Nodes.Count - 1;
					var loopTo1 = intGroupNode;
					for (intGroupNode = 0; intGroupNode <= loopTo1; intGroupNode++)
						Node.Nodes[intGroupNode].Checked = true;
				}
			}
			blnBusy = false;
		}

		public void ImportTrunkSys(ref int intSys)
		{
			if (Module1.blnDebug == false)
				;
			// This takes the trunking storage format used in the
			// 396 version of freescan and converts it to the 996 version
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 52485


							Input:
							On Error Resume Next

							 */
			int intSysType = default, intSiteType = default;
			// initialize site paramaters

			Module1.varSite[intSys, 1, 0, 1] = Module1.varSite[intSys, 0, 0, 1]; // name

			Module1.varSite[intSys, 1, 0, 2] = Module1.varSite[intSys, 0, 0, 4]; // qk

			Module1.varSite[intSys, 1, 0, 3] = Module1.varSite[intSys, 0, 0, 2]; // lo

			Module1.varSite[intSys, 1, 0, 4] = Module1.varSite[intSys, 0, 0, 5]; // hold time
																				 // varSite(intSys, 1, 0, 9) = Site type, change this



			Module1.varSite[intSys, 1, 0, 12] = "."; // startup key

			Module1.varSite[intSys, 1, 0, 13] = ""; // gps

			Module1.varSite[intSys, 1, 0, 14] = ""; // gps

			Module1.varSite[intSys, 1, 0, 15] = "0"; // gps

			Module1.varSite[intSys, 1, 0, 16] = "0"; // gps
													 // everything else stays the same

			// setup system paramters

			Module1.varSite[intSys, 0, 0, 5] = "";

			Module1.varSite[intSys, 0, 0, 2] = "";

			Module1.varSite[intSys, 0, 0, 4] = "";

			Module1.varSite[intSys, 0, 0, 18] = null;

			// setup system types

			switch (Conversion.Val(Module1.varSite[intSys, 0, 0, 3]))
			{
				case 1d:
					intSysType = 1;
					intSiteType = 1;
					break;
				case 2d:
					intSysType = 3;
					intSiteType = 1;
					break;
				case 3d:
					intSysType = 3;
					intSiteType = 2;
					break;
				case 4d:
					intSysType = 3;
					intSiteType = 3;
					break;
				case 5d:
					intSysType = 3;
					intSiteType = 4;
					break;
				case 6d:
					intSysType = 3;
					intSiteType = 5;
					break;
				case 7d:
					intSysType = 2;
					intSiteType = 7;
					break;
				case 8d:
					intSysType = 2;
					intSiteType = 8;
					break;
				case 9d:
					intSysType = 3;
					intSiteType = 6;
					break;
				case 10d:
					intSysType = 4;
					intSiteType = 9;
					break;
				case 11d:
					intSysType = 4;
					intSiteType = 10;
					break;
				case 12d:
					intSysType = 5;
					intSiteType = 11;
					break;
				case 13d:
					intSysType = 6;
					intSiteType = 12;
					break;
			}

			Module1.varSite[intSys, 0, 0, 3] = intSysType.ToString();

			Module1.varSite[intSys, 1, 0, 9] = intSiteType.ToString();

		}
		public void SetupSysParam(ref int intSys)
		{

			Module1.varSite[intSys, 0, 0, 7] = ".";

			Module1.varSite[intSys, 0, 0, 22] = 0.ToString();

			Module1.varSite[intSys, 0, 0, 24] = "1";

		}
	}
}