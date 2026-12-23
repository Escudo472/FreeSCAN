using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	public partial class frmBandPlan
	{
		public frmBandPlan()
		{
			InitializeComponent();
		}
		public void LoadGrid()
		{
			int intRow;
			int intCol;
			string strBuff = null;
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 209


							Input:
							On Error Resume Next

							 */
			{
				var withBlock = grdBP;
				withBlock.Rows.Clear();
				withBlock.RowCount = 31;
				// load data
				for (intRow = 0; intRow <= 30; intRow++)
				{
					// lower edge
					double argdblFreq = Conversion.Val(Module1.BandData[intRow, 0]);
					grdBP[0, intRow].Value = Module1.FormatFreq(ref argdblFreq);
					// upper edge
					double argdblFreq1 = Conversion.Val(Module1.BandData[intRow, 1]);
					grdBP[1, intRow].Value = Module1.FormatFreq(ref argdblFreq1);
					// modulation
					grdBP[2, intRow].Value = Module1.BandSet[intRow, 1];
					// step size
					strBuff = Module1.BandSet[intRow, 0];
					strBuff = (Conversion.Val(strBuff) / 100d).ToString();
					grdBP[3, intRow].Value = strBuff;
					// remark
					grdBP[4, intRow].Value = Module1.BandData[intRow, 4];
				}
			}
		}

		private void frmBandPlan_Load(object sender, EventArgs e)
		{
			// Ready the combo boxes
			int x = 0;
			string strBuff;
			{
				var withBlock = colMod;
				withBlock.Items.Clear();
				for (x = 1; x <= 5; x++)
					withBlock.Items.Add(Module1.ModMode[x]);
			}
			{
				var withBlock1 = colStep;
				withBlock1.Items.Clear();
				for (x = 1; x <= 11; x++)
				{
					strBuff = Module1.StepSizeFull[x, 1];
					strBuff = (Conversion.Val(strBuff) / 100d).ToString();
					withBlock1.Items.Add(strBuff);
				}
			}
		}

		private void cmdOK_Click(object sender, EventArgs e)
		{
			// Apply changes
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2207


							Input:
							On Error Resume Next

							 */
			int RowNum;
			string strBuff;
			for (RowNum = 0; RowNum <= 30; RowNum++)
			{
				// Save step size, direct format
				strBuff = Conversions.ToString(grdBP[3, RowNum].Value);
				strBuff = (Conversion.Val(strBuff) * 100d).ToString(); // lose then k
				Module1.BandSet[RowNum, 0] = strBuff;
				// modulation
				Module1.BandSet[RowNum, 1] = Conversions.ToString(grdBP[2, RowNum].Value);
			}
			Module1.blnChgSaved = false;
			Visible = false;
		}

		private void cmdCancel_Click(object sender, EventArgs e)
		{
			Visible = false;
		}

		private void cmdReset_Click(object sender, EventArgs e)
		{
			// Load default band plan
			if (!Module1.blnDebug)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 3189


							Input:
							On Error Resume Next

							 */
			int x = 0;
			int intRow;
			int intCol;
			string strBuff = null;

			{
				var withBlock = grdBP;
				withBlock.Rows.Clear();
				withBlock.RowCount = 31;
				// load data
				for (intRow = 0; intRow <= 30; intRow++)
				{
					// lower edge
					double argdblFreq = Conversion.Val(Module1.BandData[intRow, 0]);
					grdBP[0, intRow].Value = Module1.FormatFreq(ref argdblFreq);
					// upper edge
					double argdblFreq1 = Conversion.Val(Module1.BandData[intRow, 1]);
					grdBP[1, intRow].Value = Module1.FormatFreq(ref argdblFreq1);
					// modulation
					grdBP[2, intRow].Value = Module1.BandData[intRow, 2];
					// step size
					strBuff = Module1.BandData[intRow, 3];
					strBuff = (Conversion.Val(strBuff) / 100d).ToString();
					grdBP[3, intRow].Value = strBuff;
					// remark
					grdBP[4, intRow].Value = Module1.BandData[intRow, 4];
				}
			}
		}
	}
}