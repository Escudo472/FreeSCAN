using System;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace FreeSCAN
{
	internal partial class frmNewSite : Form
	{

		private void cmbsystype_DoubleClick(object eventSender, EventArgs eventArgs)
		{
			cmdSelectSysType_Click(cmdSelectSysType, new EventArgs());
		}

		private void cmdCancel_Click(object eventSender, EventArgs eventArgs)
		{

			Visible = false;
			My.MyProject.Forms.lblSiteNote.Enabled = true;
			My.MyProject.Forms.lblSiteNote.Activate();
			My.MyProject.Forms.lblSiteNote.Activate();


		}

		private void cmdSelectSysType_Click(object eventSender, EventArgs eventArgs)
		{

			Module1.ChosenSysType = cmbsystype.SelectedIndex + 1;
			if (Module1.ChosenSysType < 0)
				Module1.ChosenSysType = 0;

			Visible = false;
			My.MyProject.Forms.lblSiteNote.Enabled = true;
			My.MyProject.Forms.lblSiteNote.Activate();
			if ((int)My.MyProject.Forms.lblSiteNote.WindowState == 1)
			{
				My.MyProject.Forms.lblSiteNote.WindowState = FormWindowState.Normal;
			}
			My.MyProject.Forms.lblSiteNote.Activate();

			string argstrItem = txtSysName.Text;
			Module1.strSysname = Module1.MakeItKosher(ref argstrItem);
			My.MyProject.Forms.lblSiteNote.CreateNewSystem();
			// Call frmSystemEditor.treeSystems_Click
		}

		// UPGRADE_NOTE: Form_Initialize was upgraded to Form_Initialize_Renamed. Click for more: 'ms-help://MS.VSCC.v80/dv_commoner/local/redirect.htm?keyword="A9E4979A-37FA-4718-9994-97DD76ED70A7"'
		private void Form_Initialize_Renamed()
		{
			// populate the combo box with system types
			var EndofList = default(bool);
			var x = default(int);
			if (cmbsystype.Items.Count == 0)
			{
				while (EndofList != true)
				{

					{
						var withBlock = cmbsystype;
						if (!string.IsNullOrEmpty(Module1.SysType[x, 0]))
							withBlock.Items.Add(Module1.SysType[x, 0]);
					}
					x = x + 1;
					if (Strings.Len(Module1.SysType[x, 0]) == 0)
						EndofList = true;
				}
				cmbsystype.SelectedIndex = 0;
			}
			txtSysName.Focus();
		}

		private void txtSysName_TextChanged(object sender, EventArgs e)
		{

		}

	}
}