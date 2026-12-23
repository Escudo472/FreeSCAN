using System;
using Microsoft.VisualBasic;
using Microsoft.VisualBasic.CompilerServices;

namespace FreeSCAN
{
	public partial class frmFSSetup
	{
		public frmFSSetup()
		{
			InitializeComponent();
			chkForceCCO = _chkForceCCO;
			chkBlind = _chkBlind;
			chkAltColor = _chkAltColor;
			chkWarnInvalidFreq = _chkWarnInvalidFreq;
			chkUpdateStartup = _chkUpdateStartup;
			chkSplash = _chkSplash;
			chkDelWarn = _chkDelWarn;
			_chkForceCCO.Name = "chkForceCCO";
			_chkBlind.Name = "chkBlind";
			_chkAltColor.Name = "chkAltColor";
			_chkWarnInvalidFreq.Name = "chkWarnInvalidFreq";
			_chkUpdateStartup.Name = "chkUpdateStartup";
			_chkSplash.Name = "chkSplash";
			_chkDelWarn.Name = "chkDelWarn";
		}

		private void _chkPref_2_CheckedChanged(object sender, EventArgs e)
		{

		}

		private void cmdOK_Click(object sender, EventArgs e)
		{
			// grid alternate backcolor
			Interaction.SaveSetting("FreeSCAN", "Settings", "AltColour", ((int)chkAltColor.CheckState).ToString());

			// save preferences

			// Canadian Bias

			if (radBias1.Checked)
			{
				Module1.UseCdnBias = false;
			}
			else
			{
				Module1.UseCdnBias = true;
			}
			int localMakeBinary() { string argstrValue = Conversions.ToString(Module1.UseCdnBias); var ret = Module1.MakeBinary(ref argstrValue); return ret; }

			int localMakeBinary1() { string argstrValue1 = Conversions.ToString(Module1.UseCdnBias); var ret = Module1.MakeBinary(ref argstrValue1); return ret; }

			Interaction.SaveSetting("FreeSCAN", "Settings", "Canadian", localMakeBinary1().ToString());
			// backlight mode for handhelds
			Interaction.SaveSetting("FreeSCAN", "Settings", "DeleteWarn", ((int)chkDelWarn.CheckState).ToString());
			My.MyProject.Forms.lblSiteNote.WarnDelete = chkDelWarn.Checked;
			Interaction.SaveSetting("FreeSCAN", "Settings", "Blind", ((int)chkBlind.CheckState).ToString());

			Interaction.SaveSetting("FreeSCAN", "Settings", "ForceCCO", ((int)chkForceCCO.CheckState).ToString());
			Interaction.SaveSetting("FreeSCAN", "Settings", "CheckUpdateStartup", ((int)chkUpdateStartup.CheckState).ToString());
			Interaction.SaveSetting("FreeSCAN", "Settings", "Splash", ((int)chkSplash.CheckState).ToString());
			My.MyProject.Forms.lblSiteNote.blnSplash = chkSplash.Checked;
			Interaction.SaveSetting("FreeSCAN", "Settings", "WarnInvalidFreq", ((int)chkWarnInvalidFreq.CheckState).ToString());
			My.MyProject.Forms.lblSiteNote.blnWarnInvalidFreq = chkWarnInvalidFreq.Checked;
			Visible = false;
			string argintMessage = "Settings saved.";
			My.MyProject.Forms.lblSiteNote.DispStat(ref argintMessage);
		}
		public void LoadData()
		{

			string MyString = null;
			string strBuff = null;

			cmdClearFile.Enabled = true;
			// Save settings
			string argstrValue = Interaction.GetSetting("FreeSCAN", "Settings", "ForceCCO", "1");
			chkForceCCO.Checked = Module1.MakeBoolean(ref argstrValue);
			if (Module1.UseCdnBias)
			{
				radBias2.Checked = true;
			}
			else
			{
				radBias1.Checked = true;
			}
			// preferences

			chkDelWarn.Checked = My.MyProject.Forms.lblSiteNote.WarnDelete;
			string argstrValue1 = Interaction.GetSetting("FreeSCAN", "Settings", "Blind", "0");
			chkBlind.Checked = Module1.MakeBoolean(ref argstrValue1);
			// grid alternate colours
			string argstrValue2 = Interaction.GetSetting("FreeSCAN", "Settings", "AltColour", "0");
			chkAltColor.Checked = Module1.MakeBoolean(ref argstrValue2);
			chkUpdateStartup.Checked = My.MyProject.Forms.lblSiteNote.blnCheckUpdateStartup;
			chkSplash.Checked = My.MyProject.Forms.lblSiteNote.blnSplash;
			chkWarnInvalidFreq.Checked = My.MyProject.Forms.lblSiteNote.blnWarnInvalidFreq;
		}
		private void cmdCancel_Click(object sender, EventArgs e)
		{
			// Cancel without saving any settings
			Visible = false;

		}

		private void cmdClearFile_Click(object sender, EventArgs e)
		{
			// clears the recently accessed file list

			Interaction.SaveSetting("FreeSCAN", "Settings", "File0", "");

			Interaction.SaveSetting("FreeSCAN", "Settings", "File1", "");

			Interaction.SaveSetting("FreeSCAN", "Settings", "File2", "");

			Interaction.SaveSetting("FreeSCAN", "Settings", "File3", "");
			My.MyProject.Forms.lblSiteNote.LoadFileList();
			cmdClearFile.Enabled = false;
		}
	}
}