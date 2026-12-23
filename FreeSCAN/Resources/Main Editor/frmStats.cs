using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmStats : Form
	{

		public string MakeStats()
		{
			string MakeStatsRet = default;
			// generates statistics
			MakeStatsRet = null;
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 262


							Input:
							On Error Resume Next

							 */
			string strWait;
			int intSys, intSite;
			int intChan;
			double sngMaxSites;
			int staChan = default, staSys = default, staSite = default, staGroup = default;
			var staTrn = default(double);
			double p1, p2;
			string strModel;
			Enabled = false;
			Cursor = Cursors.WaitCursor; // hourglass

			// freescan capacity

			sngMaxSites = (Conversion.Val(Module1.MaxGroups.ToString()) - 20d) * Conversion.Val(Module1.MaxSystems.ToString());
			lblMaxSystem[0].Text = Module1.MaxSystems.ToString();

			lblMaxSites[0].Text = sngMaxSites.ToString();
			lblMaxGroups[0].Text = (20 * Module1.MaxSystems).ToString();
			p1 = 32000d + Conversion.Val(Module1.MaxTrunkFreq.ToString());


			lblMaxChannels[0].Text = Conversion.Str(32000);

			strWait = "Compiling...";

			for (intSite = 0; intSite <= 2; intSite++)
			{

				lblSysUsed.Text = strWait;
				lblSitesUsed.Text = strWait;
				lblUsedGroups.Text = strWait;
				lblUsedChannels.Text = strWait;

			}

			intSite = 0;
			for (intSys = 1; intSys <= Module1.MaxSystems; intSys++)
			{

				if (!string.IsNullOrEmpty(Module1.varSite[intSys, 0, 0, 6]))
				{
					// how many systems
					staSys = staSys + 1;
					// Conventional sites are normally counted                
					if (Conversion.Val(Module1.varSite[intSys, 0, 0, 3]) == 1d) // add conventional site
					{
						staSite = staSite + 1;
					}
					for (intSite = 1; intSite <= Module1.MaxGroups; intSite++)
					{
						if (Conversion.Val(Module1.varSite[intSys, intSite, 0, 5]) == 1d | Conversion.Val(Module1.varSite[intSys, intSite, 0, 5]) == 2d)
						{
							// how many groups
							staGroup = staGroup + 1;
							var loopTo = Module1.MaxChan;
							for (intChan = 1; intChan <= loopTo; intChan++)
							{
								// how many channels in this group                           
								if ((Module1.ChanInfo[intChan, 10] ?? "") == (Module1.varSite[intSys, intSite, 0, 10] ?? ""))
								{
									staChan = staChan + 1;
								}
							}
						}
						else if (Conversion.Val(Module1.varSite[intSys, intSite, 0, 5]) == 3d)
						{
							// how many sites
							staSite = staSite + 1;
						}
					}
				}
			}
			for (intSys = 1; intSys <= Module1.MaxTrunkFreq; intSys++)
			{

				if (!string.IsNullOrEmpty(Module1.strTrunkFreq[intSys, 0]))
				{
					staTrn = staTrn + 1d;
				}
			}
			Cursor = Cursors.Arrow;
			Enabled = true;
			// general stats

			lblSysUsed.Text = staSys.ToString();
			lblSitesUsed.Text = staSite.ToString();
			lblUsedGroups.Text = staGroup.ToString();
			lblUsedChannels.Text = (staChan + staTrn).ToString();

			// freescan capacity
			sngMaxSites = (Conversion.Val(Module1.MaxGroups.ToString()) - 20d) * Conversion.Val(Module1.MaxSystems.ToString());
			int argintMax = Module1.MaxSystems;
			lblMaxSystem[0].Text = MakePretty(ref staSys, ref argintMax);
			int argintMax1 = (int)Math.Round(sngMaxSites);
			lblMaxSites[0].Text = MakePretty(ref staSite, ref argintMax1);
			sngMaxSites = argintMax1;
			int argintMax2 = 20 * Module1.MaxSystems;
			lblMaxGroups[0].Text = MakePretty(ref staGroup, ref argintMax2);
			p1 = Conversion.Val(staChan.ToString()) + Conversion.Val(staTrn.ToString());
			p2 = 32000d;
			int argintCnt = Conversions.ToInteger(Conversion.Str(p1));
			int argintMax3 = Conversions.ToInteger(Conversion.Str(p2));
			lblMaxChannels[0].Text = MakePretty(ref argintCnt, ref argintMax3); // PROBLEM HER
			strModel = cmbModel.Text;
			if (strModel == "BCD996XT")
				strModel = "BCD396XT";
			if (strModel == "BCT15X")
				strModel = "BC346XT";
			switch (strModel ?? "")
			{
				case "BCD396XT":
					{
						int argintMax4 = 500;
						lblMaxSystem[1].Text = MakePretty(ref staSys, ref argintMax4);
						int argintMax5 = 1000;
						lblMaxSites[1].Text = MakePretty(ref staSite, ref argintMax5);
						int argintMax6 = 20 * 500;
						lblMaxGroups[1].Text = MakePretty(ref staGroup, ref argintMax6);
						int argintCnt1 = (int)Math.Round(staTrn + staChan);
						int argintMax7 = 25000;
						lblMaxChannels[1].Text = MakePretty(ref argintCnt1, ref argintMax7);
						break;
					}
				case "BC346XT":
					{
						int argintMax8 = 500;
						lblMaxSystem[1].Text = MakePretty(ref staSys, ref argintMax8);
						int argintMax9 = 1000;
						lblMaxSites[1].Text = MakePretty(ref staSite, ref argintMax9);
						int argintMax10 = 20 * 500;
						lblMaxGroups[1].Text = MakePretty(ref staGroup, ref argintMax10);
						int argintCnt2 = (int)Math.Round(staTrn + staChan);
						int argintMax11 = 9000;
						lblMaxChannels[1].Text = MakePretty(ref argintCnt2, ref argintMax11);
						break;
					}
				case "BCD996T":
					{
						// 996 capacity
						int argintMax12 = 500;
						lblMaxSystem[1].Text = MakePretty(ref staSys, ref argintMax12);
						int argintMax13 = 1000;
						lblMaxSites[1].Text = MakePretty(ref staSite, ref argintMax13);
						int argintMax14 = 20 * 500;
						lblMaxGroups[1].Text = MakePretty(ref staGroup, ref argintMax14);
						int argintCnt3 = (int)Math.Round(staTrn + staChan);
						int argintMax15 = 6000;
						lblMaxChannels[1].Text = MakePretty(ref argintCnt3, ref argintMax15);
						break;
					}
				case "BC15T":
					{
						// 15 capacity
						int argintMax16 = 500;
						lblMaxSystem[1].Text = MakePretty(ref staSys, ref argintMax16);
						int argintMax17 = 1000;
						lblMaxSites[1].Text = MakePretty(ref staSite, ref argintMax17);
						int argintMax18 = 20 * 500;
						lblMaxGroups[1].Text = MakePretty(ref staGroup, ref argintMax18);
						int argintCnt4 = (int)Math.Round(staTrn + staChan);
						int argintMax19 = 2500;
						lblMaxChannels[1].Text = MakePretty(ref argintCnt4, ref argintMax19);
						break;
					}
				case "BCD396T":
					{
						// 396 capacity
						int argintMax20 = 400;
						lblMaxSystem[1].Text = MakePretty(ref staSite, ref argintMax20);
						int argintMax21 = 400;
						lblMaxSites[1].Text = MakePretty(ref staSite, ref argintMax21);
						int argintMax22 = 20 * 400;
						lblMaxGroups[1].Text = MakePretty(ref staGroup, ref argintMax22);
						int argintCnt5 = (int)Math.Round(staTrn + staChan);
						int argintMax23 = 6000;
						lblMaxChannels[1].Text = MakePretty(ref argintCnt5, ref argintMax23);
						break;
					}
				case "BR330T":
					{
						// 330 capacity
						int argintMax24 = 200;
						lblMaxSystem[1].Text = MakePretty(ref staSite, ref argintMax24);
						int argintMax25 = 200;
						lblMaxSites[1].Text = MakePretty(ref staSite, ref argintMax25);
						int argintMax26 = 20 * 200;
						lblMaxGroups[1].Text = MakePretty(ref staGroup, ref argintMax26);
						int argintCnt6 = (int)Math.Round(staTrn + staChan);
						int argintMax27 = 2500;
						lblMaxChannels[1].Text = MakePretty(ref argintCnt6, ref argintMax27);
						break;
					}
				case "BC246T":
					{
						// 246 capacity
						int argintMax28 = 200;
						lblMaxSystem[1].Text = MakePretty(ref staSite, ref argintMax28);
						int argintMax29 = 200;
						lblMaxSites[1].Text = MakePretty(ref staSite, ref argintMax29);
						int argintMax30 = 3050;
						lblMaxGroups[1].Text = MakePretty(ref staGroup, ref argintMax30);
						int argintCnt7 = (int)Math.Round(staTrn + staChan * 2);
						int argintMax31 = 2500;
						lblMaxChannels[1].Text = MakePretty(ref argintCnt7, ref argintMax31);
						break;
					}
			}

			return MakeStatsRet;





		}
		public string MakePretty(ref int intCnt, ref int intMax)
		{
			string MakePrettyRet = default;
			if (intMax == 0)
				intMax = 1;
			MakePrettyRet = Conversion.Val(intMax) + " (" + Conversion.Int(intCnt / (double)intMax * 100d) + "% used)";
			return MakePrettyRet;
		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;

		}

		private void frmStats_Load(object sender, EventArgs e)
		{
			{
				var withBlock = cmbModel.Items;
				withBlock.Clear();
				withBlock.Add("BCD996XT");
				withBlock.Add("BCT15X");
				withBlock.Add("BCD396XT");
				withBlock.Add("BC346XT");
				withBlock.Add("BCD996T");
				withBlock.Add("BC15T");
				withBlock.Add("BCD396T");
				withBlock.Add("BR330T");
				withBlock.Add("BC246T");
			}
			cmbModel.SelectedIndex = 0;
		}

		private void cmbModel_SelectedIndexChanged(object sender, EventArgs e)
		{
			MakeStats();
		}
	}
}