using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	internal partial class frmFav : Form
	{

		public void initForm()
		{
			// initialize the form for user edit
			lstFavs.Items.Clear();

			int intCnt;
			// populate the list
			for (intCnt = 1; intCnt <= Module1.MaxFavs; intCnt++)
			{
				if (!string.IsNullOrEmpty(Module1.strFavs[intCnt, 1]))
				{
					lstFavs.Items.Add(Module1.strFavs[intCnt, 3]);
				}
			}

		}

		private void cmdClose_Click(object eventSender, EventArgs eventArgs)
		{
			Visible = false;
			My.MyProject.Forms.lblSiteNote.Enabled = true;
			My.MyProject.Forms.lblSiteNote.DrawFavMenu();
			My.MyProject.Forms.lblSiteNote.Activate();
		}

		private void cmdDeleteConvChan_Click(object eventSender, EventArgs eventArgs)
		{
			if (lstFavs.Items.Count == 0)
				return;
			if (lstFavs.SelectedIndex == -1)
			{
				Interaction.MsgBox("Please select the favourite you would like to delete.");
				return;
			}
			int intCnt, intFavID = default, intPos = default;
			string strBuff;
			// find the favourite that this ID belongs to
			for (intCnt = 1; intCnt <= Module1.MaxFavs; intCnt++)
			{

				if (!string.IsNullOrEmpty(Module1.strFavs[intCnt, 1]))
				{
					intPos = intPos + 1;
					if (intPos == lstFavs.SelectedIndex + 1)
					{
						intFavID = intCnt;
						intCnt = Module1.MaxFavs;
					}
				}
			}

			strBuff = "Are you sure you want to delete " + Module1.strFavs[intFavID, 3] + " from your favourites?";
			intCnt = (int)Interaction.MsgBox(strBuff, (MsgBoxStyle)((int)MsgBoxStyle.YesNo + (int)MsgBoxStyle.Question));
			// yes is 6
			if (intCnt != 6)
				return;
			// delete it
			for (intCnt = 0; intCnt <= 10; intCnt++)

				Module1.strFavs[intFavID, intCnt] = "";
			initForm();
		}

		private void Command3_Click()
		{

		}

		private void cmdMoveDown_Click(object eventSender, EventArgs eventArgs)
		{
			// moves a favourite up in the list
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 2415


							Input:
							On Error Resume Next

							 */
			if (lstFavs.Items.Count == 0)
				return;
			if (lstFavs.SelectedIndex == -1)
			{
				Interaction.MsgBox("Please select the favourite you would like to move.");
				return;
			}
			int intParam, intCnt, intRow;
			var intFavID = new int[3];
			var intIndex = new int[3];
			var x = default(int);
			intRow = lstFavs.SelectedIndex + 1;
			if (intRow == lstFavs.Items.Count)
				return; // cant move bottom position bottom anymore
						// identify the owners of each ID
			for (intCnt = 1; intCnt <= Module1.MaxFavs; intCnt++)
			{

				if (!string.IsNullOrEmpty(Module1.strFavs[intCnt, 1]))
				{

					x = x + 1;

					if (x == intRow)
					{

						intFavID[1] = intCnt;
						intCnt = Module1.MaxFavs;
					}
				}
			}

			x = 0;
			for (intCnt = 1; intCnt <= Module1.MaxFavs; intCnt++)
			{

				if (!string.IsNullOrEmpty(Module1.strFavs[intCnt, 1]))
				{

					x = x + 1;

					if (x == intRow + 1)
					{

						intFavID[2] = intCnt;
					}
				}
			}
			SwitchID(ref intFavID[2], ref intFavID[1]);
			initForm();
			lstFavs.SelectedIndex = intRow;
		}

		private void cmdMoveUp_Click(object eventSender, EventArgs eventArgs)
		{
			// moves a favourite up in the list
			if (Module1.blnDebug == false)
				;
#error Cannot convert OnErrorResumeNextStatementSyntax - see comment for details
			/* Cannot convert OnErrorResumeNextStatementSyntax, CONVERSION ERROR: Conversion for OnErrorResumeNextStatement not implemented, please report this issue in 'On Error Resume Next' at character 3864


							Input:
							On Error Resume Next

							 */
			if (lstFavs.Items.Count == 0)
				return;
			if (lstFavs.SelectedIndex == -1)
			{
				Interaction.MsgBox("Please select the favourite you would like to move.");
				return;
			}
			int intParam, intCnt, intRow;
			var intFavID = new int[3];
			var intIndex = new int[3];
			var x = default(int);
			intRow = lstFavs.SelectedIndex + 1;
			if (intRow == 1)
				return; // cant move top position up anymore
						// identify the owners of each ID
			for (intCnt = 1; intCnt <= Module1.MaxFavs; intCnt++)
			{

				if (!string.IsNullOrEmpty(Module1.strFavs[intCnt, 1]))
				{

					x = x + 1;

					if (x == intRow)
					{

						intFavID[1] = intCnt;
						intCnt = Module1.MaxFavs;
					}
				}
			}

			x = 0;
			for (intCnt = 1; intCnt <= Module1.MaxFavs; intCnt++)
			{

				if (!string.IsNullOrEmpty(Module1.strFavs[intCnt, 1]))
				{

					x = x + 1;

					if (x == intRow - 1)
					{

						intFavID[2] = intCnt;
					}
				}
			}
			SwitchID(ref intFavID[2], ref intFavID[1]);
			initForm();
			lstFavs.SelectedIndex = intRow - 2;
		}
		public void SwitchID(ref int intID1, ref int intID2)
		{
			// switches two id's around
			var strBuff = new string[11];
			int intCnt;
			for (intCnt = 0; intCnt <= 10; intCnt++)
			{


				strBuff[intCnt] = Module1.strFavs[intID1, intCnt];




				Module1.strFavs[intID1, intCnt] = Module1.strFavs[intID2, intCnt];


				Module1.strFavs[intID2, intCnt] = strBuff[intCnt];
			}


		}

		private void cmdRenameFav_Click(object eventSender, EventArgs eventArgs)
		{
			if (lstFavs.Items.Count == 0)
			{
				return;
			}
			if (lstFavs.SelectedIndex == -1)
			{
				Interaction.MsgBox("Please select the item you would like to rename.");
			}
			int x, intRow, intFavID = default, intCnt;
			string strBuff, strBuff1;
			intRow = lstFavs.SelectedIndex + 1;
			// finds the owner
			x = 0;
			for (intCnt = 1; intCnt <= Module1.MaxFavs; intCnt++)
			{

				if (!string.IsNullOrEmpty(Module1.strFavs[intCnt, 1]))
				{
					x = x + 1;
					if (x == intRow)
					{
						intFavID = intCnt;
					}
				}
			}

			strBuff = Module1.strFavs[intFavID, 3]; // name
			strBuff1 = Interaction.InputBox("Enter the new name", "Rename Favourite", strBuff);

			int argChopMode = 3;
			strBuff = Module1.MakeItKosherSilent(ref strBuff1, ref argChopMode);
			if (Strings.Len(strBuff) != 0)
			{

				Module1.strFavs[intFavID, 3] = strBuff;
				strBuff = lstFavs.SelectedIndex.ToString();
				initForm();
				lstFavs.SelectedIndex = (int)Math.Round(Conversion.Val(strBuff));
			}

		}

		private void cmdSort_Click(object eventSender, EventArgs eventArgs)
		{
			// sort the favourite list A-Z
			int i;
			int intParam;
			int j;
			var best_value = new string[11];
			var best_j = default(int);
			// sort channel by frequency, ascending
			for (i = 1; i <= Module1.MaxFavs - 1; i++)
			{
				for (intParam = 0; intParam <= 10; intParam++)
				{


					best_value[intParam] = Module1.strFavs[i, intParam];
					best_j = i;
				}
				for (j = i + 1; j <= Module1.MaxFavs; j++)
				{

					if (Operators.CompareString(Module1.strFavs[j, 3], best_value[3], false) < 0)
					{
						for (intParam = 0; intParam <= 10; intParam++)


							best_value[intParam] = Module1.strFavs[j, intParam];
						best_j = j;
					}
				}
				for (intParam = 0; intParam <= 10; intParam++)
				{



					Module1.strFavs[best_j, intParam] = Module1.strFavs[i, intParam];


					Module1.strFavs[i, intParam] = best_value[intParam];
				}

			}
			initForm();
		}

		// UPGRADE_NOTE: Form_Terminate was upgraded to Form_Terminate_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		// UPGRADE_WARNING: frmFav event Form.Terminate has a new behavior. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="6BA9B8D2-2A32-4B6E-8D36-44949974A5B4"'
		private void Form_Terminate_Renamed()
		{
			cmdClose_Click(cmdCLose, new EventArgs());
		}

		private void frmFav_FormClosed(object eventSender, FormClosedEventArgs eventArgs)
		{
			cmdClose_Click(cmdCLose, new EventArgs());
		}
	}
}