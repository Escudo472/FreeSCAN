using System;
using System.Windows.Forms;

namespace FreeSCAN
{
	internal partial class frmAbout : Form
	{


		private void cmdOK_Click(object eventSender, EventArgs eventArgs)
		{
			Close();
		}

		private void frmAbout_Load(object sender, EventArgs e)
		{
			My.MyProject.Forms.frmSplash.NewSlogan();
		}
	}
}