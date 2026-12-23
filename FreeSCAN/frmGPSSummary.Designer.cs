using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	public partial class frmGPSSummary : Form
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
			GroupBox GroupBox1;
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGPSSummary));
			WebSee = new WebBrowser();
			cmdLoadSystemList = new Button();
			cmdLoadSystemList.Click += new EventHandler(cmdLoadSystemList_Click);
			ToolTip1 = new ToolTip(components);
			cmdReloadMap = new Button();
			cmdReloadMap.Click += new EventHandler(cmdReloadMap_Click);
			chkSysList = new CheckedListBox();
			chkSysList.ItemCheck += new ItemCheckEventHandler(chkSysList_ItemCheck);
			chkSysList.SelectedIndexChanged += new EventHandler(chkSysList_SelectedIndexChanged);
			MenuStrip1 = new MenuStrip();
			SelectToolStripMenuItem = new ToolStripMenuItem();
			AllToolStripMenuItem = new ToolStripMenuItem();
			AllToolStripMenuItem.Click += new EventHandler(AllToolStripMenuItem_Click);
			NoneToolStripMenuItem = new ToolStripMenuItem();
			NoneToolStripMenuItem.Click += new EventHandler(NoneToolStripMenuItem_Click);
			AutoToolStripMenuItem = new ToolStripMenuItem();
			AutoToolStripMenuItem.Click += new EventHandler(AutoToolStripMenuItem_Click);
			radMiles = new RadioButton();
			radKM = new RadioButton();
			GroupBox1 = new GroupBox();
			GroupBox1.SuspendLayout();
			MenuStrip1.SuspendLayout();
			SuspendLayout();
			// 
			// GroupBox1
			// 
			GroupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			GroupBox1.Controls.Add(WebSee);
			GroupBox1.Location = new Point(153, 35);
			GroupBox1.Name = "GroupBox1";
			GroupBox1.Size = new Size(632, 461);
			GroupBox1.TabIndex = 31;
			GroupBox1.TabStop = false;
			GroupBox1.Text = "Map View";
			// 
			// WebSee
			// 
			WebSee.AllowWebBrowserDrop = false;
			WebSee.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			WebSee.CausesValidation = false;
			WebSee.Location = new Point(6, 19);
			WebSee.MinimumSize = new Size(20, 20);
			WebSee.Name = "WebSee";
			WebSee.ScriptErrorsSuppressed = true;
			WebSee.Size = new Size(620, 436);
			WebSee.TabIndex = 23;
			WebSee.TabStop = false;
			WebSee.Url = new Uri("about:blank", UriKind.Absolute);
			WebSee.WebBrowserShortcutsEnabled = false;
			// 
			// cmdLoadSystemList
			// 
			cmdLoadSystemList.AccessibleDescription = "Reloads system list";
			cmdLoadSystemList.Image = (Image)resources.GetObject("cmdLoadSystemList.Image");
			cmdLoadSystemList.ImageAlign = ContentAlignment.MiddleLeft;
			cmdLoadSystemList.Location = new Point(8, 61);
			cmdLoadSystemList.Name = "cmdLoadSystemList";
			cmdLoadSystemList.Size = new Size(139, 23);
			cmdLoadSystemList.TabIndex = 27;
			cmdLoadSystemList.Text = "&System List";
			cmdLoadSystemList.UseVisualStyleBackColor = true;
			// 
			// ToolTip1
			// 
			ToolTip1.ToolTipTitle = "Reload system list";
			// 
			// cmdReloadMap
			// 
			cmdReloadMap.Image = (Image)resources.GetObject("cmdReloadMap.Image");
			cmdReloadMap.ImageAlign = ContentAlignment.MiddleLeft;
			cmdReloadMap.Location = new Point(8, 90);
			cmdReloadMap.Name = "cmdReloadMap";
			cmdReloadMap.Size = new Size(139, 23);
			cmdReloadMap.TabIndex = 28;
			cmdReloadMap.Text = "&Map";
			cmdReloadMap.UseVisualStyleBackColor = true;
			// 
			// chkSysList
			// 
			chkSysList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
			chkSysList.CheckOnClick = true;
			chkSysList.ColumnWidth = 120;
			chkSysList.FormattingEnabled = true;
			chkSysList.IntegralHeight = false;
			chkSysList.Items.AddRange(new object[] { "test1", "test2", "test3", "1234567890123456", "1234567890123456", "1234567890123456", "1234567890123456", "1234567890123456", "1234567890123456", "1234567890123456", "1234567890123456", "1234567890123456", "1234567890123456", "odd line" });
			chkSysList.Location = new Point(8, 119);
			chkSysList.Name = "chkSysList";
			chkSysList.Size = new Size(139, 377);
			chkSysList.TabIndex = 29;
			chkSysList.ThreeDCheckBoxes = true;
			// 
			// MenuStrip1
			// 
			MenuStrip1.Items.AddRange(new ToolStripItem[] { SelectToolStripMenuItem });
			MenuStrip1.Location = new Point(0, 0);
			MenuStrip1.Name = "MenuStrip1";
			MenuStrip1.Size = new Size(797, 24);
			MenuStrip1.TabIndex = 30;
			MenuStrip1.Text = "MenuStrip1";
			// 
			// SelectToolStripMenuItem
			// 
			SelectToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { AllToolStripMenuItem, NoneToolStripMenuItem, AutoToolStripMenuItem });
			SelectToolStripMenuItem.Name = "SelectToolStripMenuItem";
			SelectToolStripMenuItem.Size = new Size(50, 20);
			SelectToolStripMenuItem.Text = "Select";
			// 
			// AllToolStripMenuItem
			// 
			AllToolStripMenuItem.Name = "AllToolStripMenuItem";
			AllToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.A;
			AllToolStripMenuItem.Size = new Size(190, 22);
			AllToolStripMenuItem.Text = "&All";
			// 
			// NoneToolStripMenuItem
			// 
			NoneToolStripMenuItem.Name = "NoneToolStripMenuItem";
			NoneToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
			NoneToolStripMenuItem.Size = new Size(190, 22);
			NoneToolStripMenuItem.Text = "&None";
			// 
			// AutoToolStripMenuItem
			// 
			AutoToolStripMenuItem.Name = "AutoToolStripMenuItem";
			AutoToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.A;
			AutoToolStripMenuItem.Size = new Size(190, 22);
			AutoToolStripMenuItem.Text = "&Enabled";
			// 
			// radMiles
			// 
			radMiles.AutoSize = true;
			radMiles.Checked = true;
			radMiles.Location = new Point(22, 28);
			radMiles.Name = "radMiles";
			radMiles.Size = new Size(49, 17);
			radMiles.TabIndex = 32;
			radMiles.TabStop = true;
			radMiles.Text = "Miles";
			radMiles.UseVisualStyleBackColor = true;
			// 
			// radKM
			// 
			radKM.AutoSize = true;
			radKM.Location = new Point(77, 28);
			radKM.Name = "radKM";
			radKM.Size = new Size(41, 17);
			radKM.TabIndex = 33;
			radKM.Text = "KM";
			radKM.UseVisualStyleBackColor = true;
			// 
			// frmGPSSummary
			// 
			AutoScaleDimensions = new SizeF(6.0f, 13.0f);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(797, 508);
			Controls.Add(radKM);
			Controls.Add(radMiles);
			Controls.Add(GroupBox1);
			Controls.Add(chkSysList);
			Controls.Add(cmdReloadMap);
			Controls.Add(cmdLoadSystemList);
			Controls.Add(MenuStrip1);
			Icon = (Icon)resources.GetObject("$this.Icon");
			MainMenuStrip = MenuStrip1;
			Name = "frmGPSSummary";
			StartPosition = FormStartPosition.CenterParent;
			Text = "GPS System Summary (Internet connection required)";
			WindowState = FormWindowState.Maximized;
			GroupBox1.ResumeLayout(false);
			MenuStrip1.ResumeLayout(false);
			MenuStrip1.PerformLayout();
			Load += new EventHandler(frmGPSSummary_Load);
			ResumeLayout(false);
			PerformLayout();

		}
		internal WebBrowser WebSee;
		internal Button cmdLoadSystemList;
		internal ToolTip ToolTip1;
		internal Button cmdReloadMap;
		internal CheckedListBox chkSysList;
		internal MenuStrip MenuStrip1;
		internal ToolStripMenuItem SelectToolStripMenuItem;
		internal ToolStripMenuItem AllToolStripMenuItem;
		internal ToolStripMenuItem NoneToolStripMenuItem;
		internal ToolStripMenuItem AutoToolStripMenuItem;
		internal RadioButton radMiles;
		internal RadioButton radKM;
	}
}