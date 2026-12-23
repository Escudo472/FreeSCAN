using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	public partial class networkserver : Form
	{

		// Form overrides dispose to clean up the component list.
		[DebuggerNonUserCode()]
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && components is not null)
				{
					components.Dispose();
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Required by the Windows Form Designer
		private System.ComponentModel.IContainer components;

		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.  
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			Label Label1;
			Label Label4;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(networkserver));
			Label Label5;
			Label Label6;
			Label Label3;
			TabControl1 = new TabControl();
			TabPage1 = new TabPage();
			txtLog = new TextBox();
			GroupBox1 = new GroupBox();
			cmdStopServer = new Button();
			cmdStopServer.Click += new EventHandler(cmdStopServer_Click);
			txtPort = new TextBox();
			cmdStartServer = new Button();
			cmdStartServer.Click += new EventHandler(cmdStartServer_Click);
			TabPage2 = new TabPage();
			GBUserInfo = new GroupBox();
			Label2 = new Label();
			cmdSaveUserInfo = new Button();
			cmdSaveUserInfo.Click += new EventHandler(cmdSaveUserInfo_Click);
			txtUsername = new TextBox();
			chkNoWrite = new CheckBox();
			cmdDelUser = new Button();
			cmdDelUser.Click += new EventHandler(cmdDelUser_Click);
			txtPassword = new TextBox();
			txtPassword.TextChanged += new EventHandler(txtPassword_TextChanged);
			cmdAddNewUser = new Button();
			cmdAddNewUser.Click += new EventHandler(cmdAddNewUser_Click);
			lstUsers = new ListBox();
			lstUsers.SelectedIndexChanged += new EventHandler(lstUsers_SelectedIndexChanged);
			RadioButton2 = new RadioButton();
			RadioButton2.CheckedChanged += new EventHandler(RadioButton2_CheckedChanged);
			btnAnyUser = new RadioButton();
			btnAnyUser.CheckedChanged += new EventHandler(btnAnyUser_CheckedChanged);
			TabPage3 = new TabPage();
			Button2 = new Button();
			Button2.Click += new EventHandler(Button2_Click);
			Button1 = new Button();
			Button1.Click += new EventHandler(Button1_Click);
			ToolTip1 = new ToolTip(components);
			timerTxt = new Timer(components);
			timerTxt.Tick += new EventHandler(timerTxt_Tick);
			Label1 = new Label();
			Label4 = new Label();
			Label5 = new Label();
			Label6 = new Label();
			Label3 = new Label();
			TabControl1.SuspendLayout();
			TabPage1.SuspendLayout();
			GroupBox1.SuspendLayout();
			TabPage2.SuspendLayout();
			GBUserInfo.SuspendLayout();
			TabPage3.SuspendLayout();
			SuspendLayout();
			// 
			// Label1
			// 
			Label1.AutoSize = true;
			Label1.Location = new Point(21, 74);
			Label1.Name = "Label1";
			Label1.Size = new Size(29, 13);
			Label1.TabIndex = 3;
			Label1.Text = "Port:";
			// 
			// Label4
			// 
			Label4.Location = new Point(7, 11);
			Label4.Name = "Label4";
			Label4.Size = new Size(440, 55);
			Label4.TabIndex = 7;
			Label4.Text = resources.GetString("Label4.Text");
			// 
			// Label5
			// 
			Label5.AutoSize = true;
			Label5.Location = new Point(6, 50);
			Label5.Name = "Label5";
			Label5.Size = new Size(56, 13);
			Label5.TabIndex = 5;
			Label5.Text = "Password:";
			// 
			// Label6
			// 
			Label6.AutoSize = true;
			Label6.Location = new Point(6, 16);
			Label6.Name = "Label6";
			Label6.Size = new Size(58, 13);
			Label6.TabIndex = 8;
			Label6.Text = "Username:";
			// 
			// Label3
			// 
			Label3.Location = new Point(12, 19);
			Label3.Name = "Label3";
			Label3.Size = new Size(506, 48);
			Label3.TabIndex = 0;
			Label3.Text = "Use FreeSCAN server to remote control your scanner using your iPhone.  Whether lo" + "cally or across the world. For more information, click on the buttons below. ";
			// 
			// TabControl1
			// 
			TabControl1.Controls.Add(TabPage1);
			TabControl1.Controls.Add(TabPage2);
			TabControl1.Controls.Add(TabPage3);
			TabControl1.Location = new Point(8, 10);
			TabControl1.Name = "TabControl1";
			TabControl1.SelectedIndex = 0;
			TabControl1.Size = new Size(539, 362);
			TabControl1.TabIndex = 0;
			// 
			// TabPage1
			// 
			TabPage1.Controls.Add(txtLog);
			TabPage1.Controls.Add(GroupBox1);
			TabPage1.Location = new Point(4, 22);
			TabPage1.Name = "TabPage1";
			TabPage1.Padding = new Padding(3);
			TabPage1.Size = new Size(531, 336);
			TabPage1.TabIndex = 0;
			TabPage1.Text = "Configuration && Control";
			TabPage1.UseVisualStyleBackColor = true;
			// 
			// txtLog
			// 
			txtLog.Location = new Point(4, 166);
			txtLog.Multiline = true;
			txtLog.Name = "txtLog";
			txtLog.ReadOnly = true;
			txtLog.ScrollBars = ScrollBars.Both;
			txtLog.Size = new Size(458, 151);
			txtLog.TabIndex = 4;
			// 
			// GroupBox1
			// 
			GroupBox1.Controls.Add(Label4);
			GroupBox1.Controls.Add(cmdStopServer);
			GroupBox1.Controls.Add(txtPort);
			GroupBox1.Controls.Add(cmdStartServer);
			GroupBox1.Controls.Add(Label1);
			GroupBox1.Location = new Point(4, 12);
			GroupBox1.Name = "GroupBox1";
			GroupBox1.Size = new Size(458, 148);
			GroupBox1.TabIndex = 0;
			GroupBox1.TabStop = false;
			GroupBox1.Text = "Listen On";
			// 
			// cmdStopServer
			// 
			cmdStopServer.Location = new Point(10, 119);
			cmdStopServer.Name = "cmdStopServer";
			cmdStopServer.Size = new Size(136, 23);
			cmdStopServer.TabIndex = 1;
			cmdStopServer.Text = "S&top Server";
			cmdStopServer.UseVisualStyleBackColor = true;
			// 
			// txtPort
			// 
			txtPort.Location = new Point(49, 70);
			txtPort.MaxLength = 5;
			txtPort.Name = "txtPort";
			txtPort.Size = new Size(64, 20);
			txtPort.TabIndex = 4;
			txtPort.Text = "1300";
			txtPort.WordWrap = false;
			// 
			// cmdStartServer
			// 
			cmdStartServer.Location = new Point(10, 96);
			cmdStartServer.Name = "cmdStartServer";
			cmdStartServer.Size = new Size(136, 23);
			cmdStartServer.TabIndex = 0;
			cmdStartServer.Text = "&Start Server";
			cmdStartServer.UseVisualStyleBackColor = true;
			// 
			// TabPage2
			// 
			TabPage2.Controls.Add(GBUserInfo);
			TabPage2.Controls.Add(cmdAddNewUser);
			TabPage2.Controls.Add(lstUsers);
			TabPage2.Controls.Add(RadioButton2);
			TabPage2.Controls.Add(btnAnyUser);
			TabPage2.Location = new Point(4, 22);
			TabPage2.Name = "TabPage2";
			TabPage2.Padding = new Padding(3);
			TabPage2.Size = new Size(531, 336);
			TabPage2.TabIndex = 1;
			TabPage2.Text = "Users";
			TabPage2.UseVisualStyleBackColor = true;
			// 
			// GBUserInfo
			// 
			GBUserInfo.Controls.Add(Label2);
			GBUserInfo.Controls.Add(cmdSaveUserInfo);
			GBUserInfo.Controls.Add(Label6);
			GBUserInfo.Controls.Add(txtUsername);
			GBUserInfo.Controls.Add(Label5);
			GBUserInfo.Controls.Add(chkNoWrite);
			GBUserInfo.Controls.Add(cmdDelUser);
			GBUserInfo.Controls.Add(txtPassword);
			GBUserInfo.Enabled = false;
			GBUserInfo.Location = new Point(243, 98);
			GBUserInfo.Name = "GBUserInfo";
			GBUserInfo.Size = new Size(268, 206);
			GBUserInfo.TabIndex = 8;
			GBUserInfo.TabStop = false;
			// 
			// Label2
			// 
			Label2.AutoSize = true;
			Label2.Location = new Point(7, 116);
			Label2.Name = "Label2";
			Label2.Size = new Size(223, 13);
			Label2.TabIndex = 11;
			Label2.Text = "Tip: Do not use commas or special characters";
			// 
			// cmdSaveUserInfo
			// 
			cmdSaveUserInfo.Location = new Point(9, 143);
			cmdSaveUserInfo.Name = "cmdSaveUserInfo";
			cmdSaveUserInfo.Size = new Size(108, 23);
			cmdSaveUserInfo.TabIndex = 10;
			cmdSaveUserInfo.Text = "&Save";
			cmdSaveUserInfo.UseVisualStyleBackColor = true;
			// 
			// txtUsername
			// 
			txtUsername.Location = new Point(9, 32);
			txtUsername.MaxLength = 16;
			txtUsername.Name = "txtUsername";
			txtUsername.Size = new Size(192, 20);
			txtUsername.TabIndex = 9;
			// 
			// chkNoWrite
			// 
			chkNoWrite.AutoSize = true;
			chkNoWrite.Location = new Point(9, 92);
			chkNoWrite.Name = "chkNoWrite";
			chkNoWrite.Size = new Size(248, 17);
			chkNoWrite.TabIndex = 7;
			chkNoWrite.Text = "User cannot access &keypad (read only access)";
			chkNoWrite.UseVisualStyleBackColor = true;
			chkNoWrite.Visible = false;
			// 
			// cmdDelUser
			// 
			cmdDelUser.Location = new Point(9, 172);
			cmdDelUser.Name = "cmdDelUser";
			cmdDelUser.Size = new Size(108, 23);
			cmdDelUser.TabIndex = 4;
			cmdDelUser.Text = "&Delete User...";
			cmdDelUser.UseVisualStyleBackColor = true;
			// 
			// txtPassword
			// 
			txtPassword.Location = new Point(9, 66);
			txtPassword.MaxLength = 16;
			txtPassword.Name = "txtPassword";
			txtPassword.PasswordChar = '*';
			txtPassword.Size = new Size(192, 20);
			txtPassword.TabIndex = 6;
			// 
			// cmdAddNewUser
			// 
			cmdAddNewUser.Font = new Font("Microsoft Sans Serif", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdAddNewUser.Location = new Point(17, 75);
			cmdAddNewUser.Name = "cmdAddNewUser";
			cmdAddNewUser.Size = new Size(127, 24);
			cmdAddNewUser.TabIndex = 3;
			cmdAddNewUser.Text = "+Create New User";
			cmdAddNewUser.TextAlign = ContentAlignment.BottomLeft;
			cmdAddNewUser.UseVisualStyleBackColor = true;
			// 
			// lstUsers
			// 
			lstUsers.FormattingEnabled = true;
			lstUsers.Location = new Point(17, 105);
			lstUsers.Name = "lstUsers";
			lstUsers.Size = new Size(220, 199);
			lstUsers.TabIndex = 2;
			// 
			// RadioButton2
			// 
			RadioButton2.AutoSize = true;
			RadioButton2.Location = new Point(17, 40);
			RadioButton2.Name = "RadioButton2";
			RadioButton2.Size = new Size(166, 17);
			RadioButton2.TabIndex = 1;
			RadioButton2.Text = "Only allow the following users:";
			RadioButton2.UseVisualStyleBackColor = true;
			// 
			// btnAnyUser
			// 
			btnAnyUser.AutoSize = true;
			btnAnyUser.Checked = true;
			btnAnyUser.Location = new Point(17, 17);
			btnAnyUser.Name = "btnAnyUser";
			btnAnyUser.Size = new Size(220, 17);
			btnAnyUser.TabIndex = 0;
			btnAnyUser.TabStop = true;
			btnAnyUser.Text = "&Allow anyone to connect to this computer";
			btnAnyUser.UseVisualStyleBackColor = true;
			// 
			// TabPage3
			// 
			TabPage3.Controls.Add(Button2);
			TabPage3.Controls.Add(Button1);
			TabPage3.Controls.Add(Label3);
			TabPage3.Location = new Point(4, 22);
			TabPage3.Name = "TabPage3";
			TabPage3.Size = new Size(531, 336);
			TabPage3.TabIndex = 2;
			TabPage3.Text = "About";
			TabPage3.UseVisualStyleBackColor = true;
			// 
			// Button2
			// 
			Button2.Image = (Image)resources.GetObject("Button2.Image");
			Button2.ImageAlign = ContentAlignment.MiddleLeft;
			Button2.Location = new Point(312, 80);
			Button2.Name = "Button2";
			Button2.Size = new Size(148, 70);
			Button2.TabIndex = 2;
			Button2.Text = "Find out more information";
			Button2.TextImageRelation = TextImageRelation.ImageBeforeText;
			Button2.UseVisualStyleBackColor = true;
			// 
			// Button1
			// 
			Button1.Image = My.Resources.Resources._1375121_10151880936949421_1072291165_t;
			Button1.ImageAlign = ContentAlignment.MiddleLeft;
			Button1.Location = new Point(67, 80);
			Button1.Name = "Button1";
			Button1.Size = new Size(148, 70);
			Button1.TabIndex = 1;
			Button1.Text = "Purchase at the Apple App Store";
			Button1.TextImageRelation = TextImageRelation.ImageBeforeText;
			Button1.UseVisualStyleBackColor = true;
			// 
			// timerTxt
			// 
			timerTxt.Enabled = true;
			timerTxt.Interval = 4000;
			// 
			// networkserver
			// 
			AutoScaleDimensions = new SizeF(6.0f, 13.0f);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(562, 384);
			Controls.Add(TabControl1);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Name = "networkserver";
			Text = "FreeSCAN Server";
			TabControl1.ResumeLayout(false);
			TabPage1.ResumeLayout(false);
			TabPage1.PerformLayout();
			GroupBox1.ResumeLayout(false);
			GroupBox1.PerformLayout();
			TabPage2.ResumeLayout(false);
			TabPage2.PerformLayout();
			GBUserInfo.ResumeLayout(false);
			GBUserInfo.PerformLayout();
			TabPage3.ResumeLayout(false);
			Load += new EventHandler(Form1_Load);
			ResumeLayout(false);

		}
		internal TabControl TabControl1;
		internal TabPage TabPage1;
		internal TabPage TabPage2;
		internal GroupBox GroupBox1;
		internal Button cmdStopServer;
		internal Button cmdStartServer;
		internal TextBox txtPort;
		internal ToolTip ToolTip1;
		internal RadioButton RadioButton2;
		internal RadioButton btnAnyUser;
		internal CheckBox chkNoWrite;
		internal TextBox txtPassword;
		internal Button cmdDelUser;
		internal Button cmdAddNewUser;
		internal ListBox lstUsers;
		internal GroupBox GBUserInfo;
		internal Button cmdSaveUserInfo;
		internal TextBox txtUsername;
		internal Timer timerTxt;
		internal TextBox txtLog;
		internal Label Label2;
		internal TabPage TabPage3;
		internal Button Button1;
		internal Button Button2;
	}
}