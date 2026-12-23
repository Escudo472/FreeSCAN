using System;
using System.Windows.Forms;

namespace FreeSCAN
{
	internal partial class frmPrintWait : Form
	{

		private void cmdAbort_Click(object eventSender, EventArgs eventArgs)
		{
			Module1.blnAbortOp = true;
		}
	}
}