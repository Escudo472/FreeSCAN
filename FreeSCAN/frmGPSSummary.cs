using System;
using System.IO;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	public partial class frmGPSSummary
	{
		private bool ComplainedAboutIt = false;

		public frmGPSSummary()
		{
			InitializeComponent();
		}
		public void ReadyForm()
		{
			cmdLoadSystemList_Click(null, null);
			// If cmbSysName.Items.Count >= 2 Then
			// cmbSysName.SelectedIndex = 1
			// End If
			LoadMap();
		}
		private void Button1_Click(object sender, EventArgs e)
		{

		}
		public string RetCode(ref string Lat, ref string Longitude, ref string Range, ref string Title, ref string Type, int index)
		{
			string Code = null;
			string BaseCode;
			string LineColor, FillColor;

			// Generate HTML code for drawing circles and markers
			// on google maps
			switch (Type ?? "")
			{
				case "0": // conv system
					LineColor = "#000080";
					FillColor = "#0000FF";
					break;
				case "1": // conv group, green
					LineColor = "#06F400";
					FillColor = "#06F400";
					break;
				case "2": // site
					LineColor = "#E20005";
					FillColor = "#E20005"; // tgid group
					break;
				default:
					LineColor = "#F4A600";
					FillColor = "#F4A600";
					break;
			}
			string CircleName = "circle" + index.ToString();
			string MarkerName = "marker" + index.ToString();

			BaseCode = "    var MARKERNAME = new google.maps.Marker({draggable: false,title: 'TITLEBARSPEC',position:  new google.maps.LatLng(LATSPEC, LONGSPEC)});";
			BaseCode += "  MARKERNAME.bindTo('map', this);";
			BaseCode += "var CIRCLENAME = new google.maps.Circle({ strokeWeight: 1,center:new google.maps.LatLng(LATSPEC, LONGSPEC),";
			BaseCode += "radius:RADIUS_MILES,strokeColor:DBLQUOTEFillColorDBLQUOTE,fillColor:DBLQUOTELineColorDBLQUOTE,map:map});";



			if (Conversion.Val(Range) > 250d)
			{
				Range = "250";
			}
			BaseCode = Strings.Replace(BaseCode, "CIRCLENAME", CircleName);
			BaseCode = Strings.Replace(BaseCode, "MARKERNAME", MarkerName);
			BaseCode = Strings.Replace(BaseCode, "DBLQUOTE", "\"");
			BaseCode = Strings.Replace(BaseCode, "LATSPEC", Lat);
			BaseCode = Strings.Replace(BaseCode, "LONGSPEC", Longitude);
			if (radKM.Checked) // Strangely RADIUS_MILES is apparently in kilometers
			{
				BaseCode = Strings.Replace(BaseCode, "RADIUS_MILES", (Conversions.ToDouble(Conversion.Str(Conversion.Val(Range))) * 1000d).ToString());
			}
			else
			{
				BaseCode = Strings.Replace(BaseCode, "RADIUS_MILES", (Conversions.ToDouble(Conversion.Str(Conversion.Val(Range) * 1.60934d)) * 1000d).ToString());
			}

			BaseCode = Strings.Replace(BaseCode, "TITLEBARSPEC", Title);
			BaseCode = Strings.Replace(BaseCode, "FillColor", FillColor);
			BaseCode = Strings.Replace(BaseCode, "LineColor", LineColor);
			return BaseCode;
		}

		private void cmbSysName_SelectionChangeCommitted(object sender, EventArgs e)
		{
			LoadMap();
		}
		public void LoadMap()
		{
			// draws a summary of all coordinates loaded on the database
			var Point = new string[2001, 5];
			// 0=LAT, LONG, 2=RANGE, 3=TITLE, 4=TYPE 
			// TYPES:0=CONV SYS, 1=CONV GROUP, 2=SITE, 3=TGID GROUP
			int Idx, PointIDX;
			string DocSTART;
			string DocEND;
			string TempDir = Module1.GetTempFileName() + ".html";
			string BaseCode;
			int intFile, MaxSysToDraw;
			string CodeHold;
			string SysType;
			StreamWriter objStreamWriter;
			int StartIndex, EndIndex;
			int mapX = WebSee.Width;
			int mapY = WebSee.Height;
			int Response;
			string CentreX, CentreY;
			bool SingleSite = false;
			string MapHeight;
			bool PointSet = false;
			BaseCode = My.Resources.Resources.SystemPlotter.ToString();

			// 0=lat, 1=lon, 2=range miles, 3=text label
			// So now go through every system, etc

			if (Module1.blnDebug == false)
				;
			// Draws a map of the system on the tree
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 4766


							Input:
							On Error Resume Next

							 */
			int intSysIndex, CGroup;
			Cursor = Cursors.WaitCursor;
			PointIDX = -1;
			CentreX = "44.00000000";
			CentreY = "-76.0000000";
			MapHeight = Conversion.Str(Height);
			var loopTo = chkSysList.Items.Count;
			for (intSysIndex = 1; intSysIndex <= loopTo; intSysIndex++)
			{
				// find out if there are valid coords for this, if so add to database
				SysType = Module1.varSite[intSysIndex, 0, 0, 3];
				if (SysType == "1" & chkSysList.GetItemChecked(intSysIndex - 1)) // conv system
				{
					// does it have good gps coords? if so add it to the database
					if (Conversion.Val(Module1.varSite[intSysIndex, 0, 0, 19]) != 0d | SingleSite)
					{
						PointIDX += 1;
						Point[PointIDX, 0] = Module1.varSite[intSysIndex, 0, 0, 19];
						Point[PointIDX, 1] = Module1.varSite[intSysIndex, 0, 0, 20];
						Point[PointIDX, 2] = Module1.varSite[intSysIndex, 0, 0, 21];
						Point[PointIDX, 3] = "[CONVSYS] " + Module1.varSite[intSysIndex, 0, 0, 1];
						Point[PointIDX, 4] = "0";
					}
				}
				if (!string.IsNullOrEmpty(SysType) & chkSysList.GetItemChecked(intSysIndex - 1))
				{
					for (CGroup = 1; CGroup <= Module1.MaxGroups; CGroup++) // loop through all possible groups and display them onscreen
					{
						if (Module1.varSite[intSysIndex, CGroup, 0, 5] == "1") // is this a conv group?
						{
							if (Conversion.Val(Module1.varSite[intSysIndex, CGroup, 0, 6]) != 0d) // gps coords good?
							{
								PointIDX += 1;
								Point[PointIDX, 0] = Module1.varSite[intSysIndex, CGroup, 0, 6];
								Point[PointIDX, 1] = Module1.varSite[intSysIndex, CGroup, 0, 7];
								Point[PointIDX, 2] = Module1.varSite[intSysIndex, CGroup, 0, 8];
								Point[PointIDX, 3] = "[CONVGRP] " + Module1.varSite[intSysIndex, 0, 0, 1] + "/" + Module1.varSite[intSysIndex, CGroup, 0, 1];
								Point[PointIDX, 4] = "1";
								// PointIDX += 1
							}
						}
						else if (Module1.varSite[intSysIndex, CGroup, 0, 5] == "2") // tgid group
						{
							if (Conversion.Val(Module1.varSite[intSysIndex, CGroup, 0, 6]) != 0d) // gps coords good?
							{
								PointIDX += 1;
								Point[PointIDX, 0] = Module1.varSite[intSysIndex, CGroup, 0, 6];
								Point[PointIDX, 1] = Module1.varSite[intSysIndex, CGroup, 0, 7];
								Point[PointIDX, 2] = Module1.varSite[intSysIndex, CGroup, 0, 8];
								Point[PointIDX, 3] = "[TGID GRP] " + Module1.varSite[intSysIndex, 0, 0, 1] + "/" + Module1.varSite[intSysIndex, CGroup, 0, 1];
								// PointIDX += 1
								Point[PointIDX, 4] = "3";
							}
						}
						else if (Module1.varSite[intSysIndex, CGroup, 0, 5] == "3") // A site
						{
							if (Conversion.Val(Module1.varSite[intSysIndex, CGroup, 0, 13]) != 0d | SingleSite) // gps coords good?
							{
								PointIDX += 1;
								Point[PointIDX, 0] = Module1.varSite[intSysIndex, CGroup, 0, 13];
								Point[PointIDX, 1] = Module1.varSite[intSysIndex, CGroup, 0, 14];
								Point[PointIDX, 2] = Module1.varSite[intSysIndex, CGroup, 0, 15];
								Point[PointIDX, 3] = "[SITE] " + Module1.varSite[intSysIndex, 0, 0, 1] + "/" + Module1.varSite[intSysIndex, CGroup, 0, 1];
								// 
								// PointIDX += 1
								Point[PointIDX, 4] = "2";
							}
						}

					}
				}
				if (PointIDX == 2000)
					break;
			}
			if (PointIDX > 300 & !ComplainedAboutIt)
			{
				Response = (int)Interaction.MsgBox("You have selected a large number of points. As a result, drawing may be very slow. Do you " + "wish to continue?", (MsgBoxStyle)((int)MsgBoxStyle.Question + (int)MsgBoxStyle.YesNo), "Draw all points?");
				switch (Response)
				{
					case 7: // no
						return;
					case 6: // yes, quit bitching
						ComplainedAboutIt = true;
						break;
				}
			}

			// Now that we have out information, build the HTML code
			var JavaBuff = default(string);
			var loopTo1 = PointIDX;
			for (Idx = 0; Idx <= loopTo1; Idx++)
			{
				Point[Idx, 0] = GPS.DMSToDec(Point[Idx, 0]);
				Point[Idx, 1] = GPS.DMSToDec(Point[Idx, 1]);
				Point[Idx, 3] = Strings.Replace(Point[Idx, 3], "'", " ");

				CodeHold = RetCode(ref Point[Idx, 0], ref Point[Idx, 1], ref Point[Idx, 2], ref Point[Idx, 3], ref Point[Idx, 4], Idx);

				JavaBuff += CodeHold + Constants.vbCrLf;
				// calculate middle spot in map, at least for the first hit
				if (Conversion.Val(Point[Idx, 0]) != 0d & !PointSet)
				{
					// CentreX = ((CentreX * (Idx + 1)) + Val(Point(Idx, 0))) / (Idx + 2)
					// CentreY = ((CentreY * (Idx + 1)) + Val(Point(Idx, 1))) / (Idx + 2)
					CentreX = Point[Idx, 0];
					CentreY = Point[Idx, 1];
					PointSet = true;
				}
			}
			BaseCode = Strings.Replace(BaseCode, "JAVASCRIPTREPLACE", JavaBuff);


			BaseCode = Strings.Replace(BaseCode, "DBLQUOTE", "\"");
			// Dim CenString As String = Strings.Left(Str(CentreX), 7)

			BaseCode = Strings.Replace(BaseCode, "Map_Centre_X", Strings.Left(Conversion.Str(CentreX), 11));
			BaseCode = Strings.Replace(BaseCode, "Map_Centre_Y", Strings.Left(Conversion.Str(CentreY), 11));
			BaseCode = Strings.Replace(BaseCode, "GPSMAPHEIGHT", MapHeight);
			intFile = FileSystem.FreeFile();
			objStreamWriter = new StreamWriter(TempDir);
			objStreamWriter.WriteLine(BaseCode);
			objStreamWriter.Close();

			WebSee.Url = new Uri(TempDir);
			WebSee.Select();
			Cursor = Cursors.Default;
		}

		public void cmdLoadSystemList_Click(object sender, EventArgs e)
		{
			// Prepares combo box
			chkSysList.Items.Clear();

			int sysIdx;
			int SysNum;
			for (SysNum = 1; SysNum <= Module1.MaxSystems; SysNum++)
			{
				if (!string.IsNullOrEmpty(Module1.varSite[SysNum, 0, 0, 3]))
				{
					sysIdx = chkSysList.Items.Add(Module1.varSite[SysNum, 0, 0, 1]);
					if (Module1.varSite[SysNum, 0, 0, 56] == "1") // auto enable this system
					{
						chkSysList.SetItemChecked(sysIdx, true);
					}

				}
			}
			// chkSysList.SelectedIndex = 0


		}

		private void cmdReloadMap_Click(object sender, EventArgs e)
		{
			LoadMap();
		}

		private void frmGPSSummary_Load(object sender, EventArgs e)
		{

		}

		private void chkSysList_ItemCheck(object sender, ItemCheckEventArgs e)
		{
			try
			{
				// User has checked or unchecked an item so update the system
				int sysIdx;
				var loopTo = Information.UBound(Module1.varSite);
				for (sysIdx = 1; sysIdx <= loopTo; sysIdx++)
				{
					if (sysIdx > chkSysList.Items.Count)
					{
						break;
					}
					if (chkSysList.GetItemChecked(sysIdx - 1))
					{
						Module1.varSite[sysIdx, 0, 0, 56] = "1";
					}
					else
					{
						Module1.varSite[sysIdx, 0, 0, 56] = "0";
					}
				}
			}
			catch (Exception ex)
			{
				if (Module1.blnDebug)
				{
					Interaction.MsgBox("GPSSummary - SysListItemCheck - Fault - " + ex.InnerException.ToString());
				}
			}
		}

		private void chkSysList_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void AutoToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// Put checkmarks below any system that has a group or site enabled

			int x;
			CheckState GroupIdx, bState;
			string SysType;
			// Sanity check
			if (chkSysList.Items.Count > Information.UBound(Module1.varSite))
			{
				return;
			}
			var loopTo = chkSysList.Items.Count;
			for (x = 1; x <= loopTo; x++)
			{
				bState = CheckState.Unchecked;
				SysType = Module1.varSite[x, 0, 0, 3];

				// is the system enabled? 
				if (SysType == "1" & Module1.varSite[x, 0, 0, 22] == "1")
				{
					bState = CheckState.Checked;
				}
				else if (!string.IsNullOrEmpty(SysType)) // System not enabled? Then go deeper and check
				{
					for (GroupIdx = (CheckState)1; GroupIdx <= (CheckState)Module1.MaxGroups; GroupIdx++)
					{
						// check for conventional group
						if (Module1.varSite[x, (int)GroupIdx, 0, 5] == "1" & Module1.varSite[x, (int)GroupIdx, 0, 9] == "1")
						{
							bState = CheckState.Checked;
							break;
						}
						// check for trunk group
						if (Module1.varSite[x, (int)GroupIdx, 0, 5] == "2" & Module1.varSite[x, (int)GroupIdx, 0, 9] == "1")
						{
							bState = CheckState.Checked;
							break;
						}
						// check for trunk site
						if (Module1.varSite[x, (int)GroupIdx, 0, 5] == "3" & Module1.varSite[x, (int)GroupIdx, 0, 16] == "1")
						{
							bState = CheckState.Checked;
							break;
						}

					}
				}

				chkSysList.SetItemCheckState(x - 1, bState);
			}
		}

		private void AllToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// Select all systems
			int x;
			var loopTo = chkSysList.Items.Count - 1;
			for (x = 0; x <= loopTo; x++)
				chkSysList.SetItemCheckState(x, CheckState.Checked);
		}

		private void NoneToolStripMenuItem_Click(object sender, EventArgs e)
		{
			// Select all systems
			int x;
			var loopTo = chkSysList.Items.Count - 1;
			for (x = 0; x <= loopTo; x++)
				chkSysList.SetItemCheckState(x, CheckState.Unchecked);
		}
	}
}