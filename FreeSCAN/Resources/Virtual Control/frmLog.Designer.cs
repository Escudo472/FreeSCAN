using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmLog
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmLog() : base()
		{
			// This call is required by the Windows Form Designer.
			InitializeComponent();
		}
		// Form overrides dispose to clean up the component list.
		[DebuggerNonUserCode()]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing)
			{
				if (components is not null)
				{
					components.Dispose();
				}
			}
			base.Dispose(Disposing);
		}
		// Required by the Windows Form Designer
		private System.ComponentModel.IContainer components;
		// Public CommonDialogSave As System.Windows.Forms.SaveFileDialog
		public ToolStripMenuItem mnuLogClear;
		public ToolStripMenuItem mnuLogExport;
		public ToolStripMenuItem mnuLog;
		public MenuStrip MainMenu1;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLog));
			var DataGridViewCellStyle1 = new DataGridViewCellStyle();
			mnuLinear = new ContextMenuStrip(components);
			PlaybackFileToolStripMenuItem = new ToolStripMenuItem();
			PlaybackFileToolStripMenuItem.Click += new EventHandler(PlaybackFileToolStripMenuItem_Click);
			CopyToIsolationToolStripMenuItem = new ToolStripMenuItem();
			CopyToIsolationToolStripMenuItem.Click += new EventHandler(CopyToIsolationToolStripMenuItem_Click);
			ShowInExplorerToolStripMenuItem = new ToolStripMenuItem();
			ShowInExplorerToolStripMenuItem.Click += new EventHandler(ShowInExplorerToolStripMenuItem_Click);
			DeleteSelectedFilesToolStripMenuItem = new ToolStripMenuItem();
			DeleteSelectedFilesToolStripMenuItem.Click += new EventHandler(DeleteSelectedFilesToolStripMenuItem_Click);
			MainMenu1 = new MenuStrip();
			mnuLog = new ToolStripMenuItem();
			mnuLogOpen = new ToolStripMenuItem();
			mnuLogOpen.Click += new EventHandler(mnuLogOpen_Click);
			SaveToolStripMenuItem = new ToolStripMenuItem();
			SaveToolStripMenuItem.Click += new EventHandler(SaveToolStripMenuItem_Click);
			OpenToolStripMenuItem = new ToolStripMenuItem();
			OpenToolStripMenuItem.Click += new EventHandler(OpenToolStripMenuItem_Click);
			mnuLogExport = new ToolStripMenuItem();
			mnuLogExport.Click += new EventHandler(mnuLogExport_Click);
			AutoscrollToolStripMenuItem = new ToolStripMenuItem();
			AutoscrollToolStripMenuItem.Click += new EventHandler(AutoscrollToolStripMenuItem_Click);
			CopyToClipboardToolStripMenuItem = new ToolStripMenuItem();
			CopyToClipboardToolStripMenuItem.Click += new EventHandler(CopyToClipboardToolStripMenuItem_Click);
			SaveClearAtMidnightToolStripMenuItem = new ToolStripMenuItem();
			SaveClearAtMidnightToolStripMenuItem.Click += new EventHandler(SaveClearAtMidnightToolStripMenuItem_Click);
			mnuLogClear = new ToolStripMenuItem();
			mnuLogClear.Click += new EventHandler(mnuLogClear_Click);
			SaveFileDialog1 = new SaveFileDialog();
			SaveFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(SaveFileDialog1_FileOk);
			StatusStrip = new StatusStrip();
			StatusStrip.DoubleClick += new EventHandler(StatusStrip_DoubleClick);
			Label = new ToolStripStatusLabel();
			tabLog = new TabControl();
			TabPage2 = new TabPage();
			grdLog = new DataGridView();
			grdLog.DoubleClick += new EventHandler(grdLog_DoubleClick);
			_tabLog_TabPage1 = new TabPage();
			grdSum = new DataGridView();
			grdSum.CellContentDoubleClick += new DataGridViewCellEventHandler(grdSum_CellContentDoubleClick);
			DataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
			Count = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn8 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn9 = new DataGridViewTextBoxColumn();
			TabPage1 = new TabPage();
			grdID = new DataGridView();
			grdRadID = new DataGridViewTextBoxColumn();
			grdID_TGID = new DataGridViewTextBoxColumn();
			grdID_AlphaTag = new DataGridViewTextBoxColumn();
			grdID_Sys = new DataGridViewTextBoxColumn();
			grdID_Count = new DataGridViewTextBoxColumn();
			grdID_Remark = new DataGridViewTextBoxColumn();
			TabPage3 = new TabPage();
			cmdSearch = new Button();
			cmdSearch.Click += new EventHandler(cmdSearch_Click);
			txtSearch = new TextBox();
			txtSearch.KeyUp += new KeyEventHandler(txtSearch_KeyUp);
			grdSearch = new DataGridView();
			grdSearch.DoubleClick += new EventHandler(grdSearch_DoubleClick);
			DataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn10 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn11 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn12 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn13 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn14 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn15 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn16 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn17 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn18 = new DataGridViewTextBoxColumn();
			DataGridViewTextBoxColumn19 = new DataGridViewTextBoxColumn();
			SaveFileDialog2 = new SaveFileDialog();
			SaveFileDialog2.FileOk += new System.ComponentModel.CancelEventHandler(SaveFileDialog2_FileOk);
			OpenLogFileDialog1 = new OpenFileDialog();
			OpenLogFileDialog1.FileOk += new System.ComponentModel.CancelEventHandler(OpenLogFileDialog1_FileOk);
			ToolStrip1 = new ToolStrip();
			cmdPlayAll = new ToolStripButton();
			cmdPlayAll.Click += new EventHandler(cmdPlayAll_Click);
			cmdPlayAudio = new ToolStripButton();
			cmdPlayAudio.Click += new EventHandler(cmdPlayAudio_Click);
			cmdPauseAudio = new ToolStripButton();
			cmdPauseAudio.Click += new EventHandler(cmdPauseAudio_Click);
			cmdStopAudio = new ToolStripButton();
			cmdStopAudio.Click += new EventHandler(cmdStopAudio_Click);
			ToolStripButtonRewind = new ToolStripButton();
			ToolStripButtonRewind.Click += new EventHandler(ToolStripButtonRewind_Click);
			ToolStripButtonFastForward = new ToolStripButton();
			ToolStripButtonFastForward.Click += new EventHandler(ToolStripButtonFastForward_Click);
			Column8 = new DataGridViewTextBoxColumn();
			Col1 = new DataGridViewTextBoxColumn();
			Column1 = new DataGridViewTextBoxColumn();
			Column2 = new DataGridViewTextBoxColumn();
			Column3 = new DataGridViewTextBoxColumn();
			Column4 = new DataGridViewTextBoxColumn();
			Column5 = new DataGridViewTextBoxColumn();
			Column6 = new DataGridViewTextBoxColumn();
			Column7 = new DataGridViewTextBoxColumn();
			Column9 = new DataGridViewTextBoxColumn();
			Column10 = new DataGridViewTextBoxColumn();
			mnuLinear.SuspendLayout();
			MainMenu1.SuspendLayout();
			StatusStrip.SuspendLayout();
			tabLog.SuspendLayout();
			TabPage2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdLog).BeginInit();
			_tabLog_TabPage1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdSum).BeginInit();
			TabPage1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdID).BeginInit();
			TabPage3.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)grdSearch).BeginInit();
			ToolStrip1.SuspendLayout();
			SuspendLayout();
			// 
			// mnuLinear
			// 
			mnuLinear.Items.AddRange(new ToolStripItem[] { PlaybackFileToolStripMenuItem, CopyToIsolationToolStripMenuItem, ShowInExplorerToolStripMenuItem, DeleteSelectedFilesToolStripMenuItem });
			mnuLinear.Name = "mnuLinear";
			mnuLinear.Size = new Size(190, 114);
			// 
			// PlaybackFileToolStripMenuItem
			// 
			PlaybackFileToolStripMenuItem.Image = (Image)resources.GetObject("PlaybackFileToolStripMenuItem.Image");
			PlaybackFileToolStripMenuItem.Name = "PlaybackFileToolStripMenuItem";
			PlaybackFileToolStripMenuItem.Size = new Size(189, 22);
			PlaybackFileToolStripMenuItem.Text = "Playback Selection";
			// 
			// CopyToIsolationToolStripMenuItem
			// 
			CopyToIsolationToolStripMenuItem.Name = "CopyToIsolationToolStripMenuItem";
			CopyToIsolationToolStripMenuItem.Size = new Size(189, 22);
			CopyToIsolationToolStripMenuItem.Text = "Copy To Isolation";
			// 
			// ShowInExplorerToolStripMenuItem
			// 
			ShowInExplorerToolStripMenuItem.Name = "ShowInExplorerToolStripMenuItem";
			ShowInExplorerToolStripMenuItem.Size = new Size(189, 22);
			ShowInExplorerToolStripMenuItem.Text = "Show in Explorer";
			// 
			// DeleteSelectedFilesToolStripMenuItem
			// 
			DeleteSelectedFilesToolStripMenuItem.Image = (Image)resources.GetObject("DeleteSelectedFilesToolStripMenuItem.Image");
			DeleteSelectedFilesToolStripMenuItem.Name = "DeleteSelectedFilesToolStripMenuItem";
			DeleteSelectedFilesToolStripMenuItem.Size = new Size(189, 22);
			DeleteSelectedFilesToolStripMenuItem.Text = "Delete Selected Files...";
			// 
			// MainMenu1
			// 
			MainMenu1.Items.AddRange(new ToolStripItem[] { mnuLog });
			MainMenu1.Location = new Point(0, 0);
			MainMenu1.Name = "MainMenu1";
			MainMenu1.Padding = new Padding(6, 0, 0, 0);
			MainMenu1.Size = new Size(885, 24);
			MainMenu1.TabIndex = 2;
			// 
			// mnuLog
			// 
			mnuLog.DropDownItems.AddRange(new ToolStripItem[] { mnuLogOpen, SaveToolStripMenuItem, OpenToolStripMenuItem, mnuLogExport, AutoscrollToolStripMenuItem, CopyToClipboardToolStripMenuItem, SaveClearAtMidnightToolStripMenuItem, mnuLogClear });
			mnuLog.Name = "mnuLog";
			mnuLog.Size = new Size(39, 24);
			mnuLog.Text = "&Log";
			// 
			// mnuLogOpen
			// 
			mnuLogOpen.Name = "mnuLogOpen";
			mnuLogOpen.ShortcutKeys = Keys.Control | Keys.O;
			mnuLogOpen.Size = new Size(239, 22);
			mnuLogOpen.Text = "&Open...";
			// 
			// SaveToolStripMenuItem
			// 
			SaveToolStripMenuItem.Name = "SaveToolStripMenuItem";
			SaveToolStripMenuItem.Size = new Size(239, 22);
			SaveToolStripMenuItem.Text = "Save";
			// 
			// OpenToolStripMenuItem
			// 
			OpenToolStripMenuItem.Name = "OpenToolStripMenuItem";
			OpenToolStripMenuItem.Size = new Size(239, 22);
			OpenToolStripMenuItem.Text = "Save As...";
			// 
			// mnuLogExport
			// 
			mnuLogExport.Name = "mnuLogExport";
			mnuLogExport.ShortcutKeys = Keys.Control | Keys.E;
			mnuLogExport.Size = new Size(239, 22);
			mnuLogExport.Text = "E&xport to CSV...";
			// 
			// AutoscrollToolStripMenuItem
			// 
			AutoscrollToolStripMenuItem.Checked = true;
			AutoscrollToolStripMenuItem.CheckState = CheckState.Checked;
			AutoscrollToolStripMenuItem.Name = "AutoscrollToolStripMenuItem";
			AutoscrollToolStripMenuItem.Size = new Size(239, 22);
			AutoscrollToolStripMenuItem.Text = "Autoscroll";
			// 
			// CopyToClipboardToolStripMenuItem
			// 
			CopyToClipboardToolStripMenuItem.Name = "CopyToClipboardToolStripMenuItem";
			CopyToClipboardToolStripMenuItem.Size = new Size(239, 22);
			CopyToClipboardToolStripMenuItem.Text = "Copy to Clipboard";
			// 
			// SaveClearAtMidnightToolStripMenuItem
			// 
			SaveClearAtMidnightToolStripMenuItem.Name = "SaveClearAtMidnightToolStripMenuItem";
			SaveClearAtMidnightToolStripMenuItem.Size = new Size(239, 22);
			SaveClearAtMidnightToolStripMenuItem.Text = "Auto-Save && &Clear At Midnight";
			// 
			// mnuLogClear
			// 
			mnuLogClear.Name = "mnuLogClear";
			mnuLogClear.ShortcutKeys = Keys.Control | Keys.C;
			mnuLogClear.Size = new Size(239, 22);
			mnuLogClear.Text = "C&lear...";
			// 
			// SaveFileDialog1
			// 
			// 
			// StatusStrip
			// 
			StatusStrip.Items.AddRange(new ToolStripItem[] { Label });
			StatusStrip.LayoutStyle = ToolStripLayoutStyle.HorizontalStackWithOverflow;
			StatusStrip.Location = new Point(0, 459);
			StatusStrip.Name = "StatusStrip";
			StatusStrip.Size = new Size(885, 22);
			StatusStrip.SizingGrip = false;
			StatusStrip.TabIndex = 3;
			StatusStrip.Text = "StatusStrip1";
			// 
			// Label
			// 
			Label.Name = "Label";
			Label.Size = new Size(0, 17);
			// 
			// tabLog
			// 
			tabLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			tabLog.Controls.Add(TabPage2);
			tabLog.Controls.Add(_tabLog_TabPage1);
			tabLog.Controls.Add(TabPage1);
			tabLog.Controls.Add(TabPage3);
			tabLog.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			tabLog.ItemSize = new Size(42, 18);
			tabLog.Location = new Point(3, 52);
			tabLog.Multiline = true;
			tabLog.Name = "tabLog";
			tabLog.SelectedIndex = 0;
			tabLog.Size = new Size(879, 405);
			tabLog.TabIndex = 4;
			// 
			// TabPage2
			// 
			TabPage2.Controls.Add(grdLog);
			TabPage2.Location = new Point(4, 22);
			TabPage2.Name = "TabPage2";
			TabPage2.Size = new Size(871, 379);
			TabPage2.TabIndex = 3;
			TabPage2.Text = "Linear";
			TabPage2.UseVisualStyleBackColor = true;
			// 
			// grdLog
			// 
			grdLog.AccessibleDescription = "Log View - Traditional";
			grdLog.AllowUserToAddRows = false;
			grdLog.AllowUserToOrderColumns = true;
			grdLog.AllowUserToResizeRows = false;
			grdLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			grdLog.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
			grdLog.BackgroundColor = SystemColors.MenuBar;
			grdLog.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdLog.Columns.AddRange(new DataGridViewColumn[] { Column8, Col1, Column1, Column2, Column3, Column4, Column5, Column6, Column7, Column9, Column10 });
			grdLog.ContextMenuStrip = mnuLinear;
			grdLog.Location = new Point(0, 3);
			grdLog.Name = "grdLog";
			grdLog.ReadOnly = true;
			grdLog.RowHeadersVisible = false;
			grdLog.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grdLog.ShowCellErrors = false;
			grdLog.ShowCellToolTips = false;
			grdLog.ShowEditingIcon = false;
			grdLog.ShowRowErrors = false;
			grdLog.Size = new Size(868, 374);
			grdLog.TabIndex = 0;
			// 
			// _tabLog_TabPage1
			// 
			_tabLog_TabPage1.Controls.Add(grdSum);
			_tabLog_TabPage1.Location = new Point(4, 22);
			_tabLog_TabPage1.Name = "_tabLog_TabPage1";
			_tabLog_TabPage1.Size = new Size(871, 379);
			_tabLog_TabPage1.TabIndex = 1;
			_tabLog_TabPage1.Text = "Review";
			_tabLog_TabPage1.UseVisualStyleBackColor = true;
			// 
			// grdSum
			// 
			grdSum.AccessibleDescription = "Log View - Summary";
			grdSum.AllowUserToAddRows = false;
			grdSum.AllowUserToOrderColumns = true;
			grdSum.AllowUserToResizeRows = false;
			grdSum.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			grdSum.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
			grdSum.BackgroundColor = SystemColors.MenuBar;
			grdSum.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdSum.Columns.AddRange(new DataGridViewColumn[] { DataGridViewTextBoxColumn1, DataGridViewTextBoxColumn2, DataGridViewTextBoxColumn3, DataGridViewTextBoxColumn4, Count, DataGridViewTextBoxColumn5, DataGridViewTextBoxColumn7, DataGridViewTextBoxColumn8, DataGridViewTextBoxColumn9 });
			grdSum.Location = new Point(0, 3);
			grdSum.Name = "grdSum";
			grdSum.ReadOnly = true;
			grdSum.RowHeadersVisible = false;
			grdSum.ShowCellErrors = false;
			grdSum.ShowCellToolTips = false;
			grdSum.ShowEditingIcon = false;
			grdSum.ShowRowErrors = false;
			grdSum.Size = new Size(870, 400);
			grdSum.TabIndex = 1;
			// 
			// DataGridViewTextBoxColumn1
			// 
			DataGridViewTextBoxColumn1.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn1.HeaderText = "";
			DataGridViewTextBoxColumn1.MinimumWidth = 40;
			DataGridViewTextBoxColumn1.Name = "DataGridViewTextBoxColumn1";
			DataGridViewTextBoxColumn1.ReadOnly = true;
			DataGridViewTextBoxColumn1.Width = 40;
			// 
			// DataGridViewTextBoxColumn2
			// 
			DataGridViewTextBoxColumn2.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			DataGridViewTextBoxColumn2.HeaderText = "Tag";
			DataGridViewTextBoxColumn2.MinimumWidth = 150;
			DataGridViewTextBoxColumn2.Name = "DataGridViewTextBoxColumn2";
			DataGridViewTextBoxColumn2.ReadOnly = true;
			DataGridViewTextBoxColumn2.Width = 150;
			// 
			// DataGridViewTextBoxColumn3
			// 
			DataGridViewTextBoxColumn3.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			DataGridViewTextBoxColumn3.HeaderText = "Freq/TGID";
			DataGridViewTextBoxColumn3.Name = "DataGridViewTextBoxColumn3";
			DataGridViewTextBoxColumn3.ReadOnly = true;
			DataGridViewTextBoxColumn3.Width = 80;
			// 
			// DataGridViewTextBoxColumn4
			// 
			DataGridViewTextBoxColumn4.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn4.HeaderText = "Tone/NAC";
			DataGridViewTextBoxColumn4.Name = "DataGridViewTextBoxColumn4";
			DataGridViewTextBoxColumn4.ReadOnly = true;
			DataGridViewTextBoxColumn4.Width = 80;
			// 
			// Count
			// 
			Count.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			Count.HeaderText = "Count";
			Count.Name = "Count";
			Count.ReadOnly = true;
			Count.Width = 60;
			// 
			// DataGridViewTextBoxColumn5
			// 
			DataGridViewTextBoxColumn5.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn5.HeaderText = "Avg RSSI";
			DataGridViewTextBoxColumn5.Name = "DataGridViewTextBoxColumn5";
			DataGridViewTextBoxColumn5.ReadOnly = true;
			DataGridViewTextBoxColumn5.Width = 78;
			// 
			// DataGridViewTextBoxColumn7
			// 
			DataGridViewTextBoxColumn7.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn7.HeaderText = "Duration";
			DataGridViewTextBoxColumn7.Name = "DataGridViewTextBoxColumn7";
			DataGridViewTextBoxColumn7.ReadOnly = true;
			DataGridViewTextBoxColumn7.Width = 72;
			// 
			// DataGridViewTextBoxColumn8
			// 
			DataGridViewTextBoxColumn8.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn8.HeaderText = "System";
			DataGridViewTextBoxColumn8.Name = "DataGridViewTextBoxColumn8";
			DataGridViewTextBoxColumn8.ReadOnly = true;
			DataGridViewTextBoxColumn8.Width = 68;
			// 
			// DataGridViewTextBoxColumn9
			// 
			DataGridViewTextBoxColumn9.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			DataGridViewTextBoxColumn9.HeaderText = "Group";
			DataGridViewTextBoxColumn9.Name = "DataGridViewTextBoxColumn9";
			DataGridViewTextBoxColumn9.ReadOnly = true;
			DataGridViewTextBoxColumn9.Resizable = DataGridViewTriState.False;
			// 
			// TabPage1
			// 
			TabPage1.Controls.Add(grdID);
			TabPage1.Location = new Point(4, 22);
			TabPage1.Name = "TabPage1";
			TabPage1.Size = new Size(871, 379);
			TabPage1.TabIndex = 2;
			TabPage1.Text = "Unit IDs";
			TabPage1.UseVisualStyleBackColor = true;
			// 
			// grdID
			// 
			grdID.AccessibleDescription = "";
			grdID.AccessibleName = "Conventional Channels";
			grdID.AllowUserToAddRows = false;
			grdID.AllowUserToDeleteRows = false;
			grdID.AllowUserToResizeRows = false;
			DataGridViewCellStyle1.BackColor = Color.FromArgb(224, 224, 224);
			grdID.AlternatingRowsDefaultCellStyle = DataGridViewCellStyle1;
			grdID.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			grdID.BackgroundColor = SystemColors.MenuBar;
			grdID.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdID.Columns.AddRange(new DataGridViewColumn[] { grdRadID, grdID_TGID, grdID_AlphaTag, grdID_Sys, grdID_Count, grdID_Remark });
			grdID.Cursor = Cursors.Default;
			grdID.ImeMode = ImeMode.Off;
			grdID.Location = new Point(0, 3);
			grdID.Name = "grdID";
			grdID.RowHeadersVisible = false;
			grdID.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grdID.ShowCellToolTips = false;
			grdID.ShowEditingIcon = false;
			grdID.Size = new Size(870, 398);
			grdID.TabIndex = 268;
			// 
			// grdRadID
			// 
			grdRadID.HeaderText = "Radio ID";
			grdRadID.MaxInputLength = 30;
			grdRadID.Name = "grdRadID";
			grdRadID.ReadOnly = true;
			grdRadID.Width = 140;
			// 
			// grdID_TGID
			// 
			grdID_TGID.HeaderText = "TGID";
			grdID_TGID.MaxInputLength = 30;
			grdID_TGID.Name = "grdID_TGID";
			grdID_TGID.ReadOnly = true;
			grdID_TGID.Width = 80;
			// 
			// grdID_AlphaTag
			// 
			grdID_AlphaTag.HeaderText = "Alpha Tag";
			grdID_AlphaTag.Name = "grdID_AlphaTag";
			grdID_AlphaTag.ReadOnly = true;
			grdID_AlphaTag.Width = 140;
			// 
			// grdID_Sys
			// 
			grdID_Sys.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			grdID_Sys.HeaderText = "System / Group";
			grdID_Sys.Name = "grdID_Sys";
			grdID_Sys.ReadOnly = true;
			grdID_Sys.Width = 107;
			// 
			// grdID_Count
			// 
			grdID_Count.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
			grdID_Count.HeaderText = "Count";
			grdID_Count.Name = "grdID_Count";
			grdID_Count.ReadOnly = true;
			grdID_Count.Width = 60;
			// 
			// grdID_Remark
			// 
			grdID_Remark.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			grdID_Remark.HeaderText = "Remark";
			grdID_Remark.MaxInputLength = 300;
			grdID_Remark.Name = "grdID_Remark";
			// 
			// TabPage3
			// 
			TabPage3.Controls.Add(cmdSearch);
			TabPage3.Controls.Add(txtSearch);
			TabPage3.Controls.Add(grdSearch);
			TabPage3.Location = new Point(4, 22);
			TabPage3.Name = "TabPage3";
			TabPage3.Size = new Size(871, 379);
			TabPage3.TabIndex = 4;
			TabPage3.Text = "Search";
			TabPage3.UseVisualStyleBackColor = true;
			// 
			// cmdSearch
			// 
			cmdSearch.Location = new Point(191, 10);
			cmdSearch.Name = "cmdSearch";
			cmdSearch.Size = new Size(81, 21);
			cmdSearch.TabIndex = 3;
			cmdSearch.Text = "&Search";
			cmdSearch.UseVisualStyleBackColor = true;
			// 
			// txtSearch
			// 
			txtSearch.AccessibleDescription = "Enter text you wish to search for";
			txtSearch.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
			txtSearch.Location = new Point(16, 11);
			txtSearch.MaxLength = 32;
			txtSearch.Name = "txtSearch";
			txtSearch.Size = new Size(168, 20);
			txtSearch.TabIndex = 2;
			// 
			// grdSearch
			// 
			grdSearch.AccessibleDescription = "Log View - Traditional";
			grdSearch.AllowUserToAddRows = false;
			grdSearch.AllowUserToOrderColumns = true;
			grdSearch.AllowUserToResizeRows = false;
			grdSearch.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

			grdSearch.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
			grdSearch.BackgroundColor = SystemColors.MenuBar;
			grdSearch.BorderStyle = BorderStyle.None;
			grdSearch.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdSearch.Columns.AddRange(new DataGridViewColumn[] { DataGridViewTextBoxColumn6, DataGridViewTextBoxColumn10, DataGridViewTextBoxColumn11, DataGridViewTextBoxColumn12, DataGridViewTextBoxColumn13, DataGridViewTextBoxColumn14, DataGridViewTextBoxColumn15, DataGridViewTextBoxColumn16, DataGridViewTextBoxColumn17, DataGridViewTextBoxColumn18, DataGridViewTextBoxColumn19 });
			grdSearch.ContextMenuStrip = mnuLinear;
			grdSearch.Location = new Point(2, 38);
			grdSearch.Name = "grdSearch";
			grdSearch.ReadOnly = true;
			grdSearch.RowHeadersVisible = false;
			grdSearch.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grdSearch.ShowCellErrors = false;
			grdSearch.ShowCellToolTips = false;
			grdSearch.ShowEditingIcon = false;
			grdSearch.ShowRowErrors = false;
			grdSearch.Size = new Size(867, 361);
			grdSearch.TabIndex = 1;
			// 
			// DataGridViewTextBoxColumn6
			// 
			DataGridViewTextBoxColumn6.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn6.HeaderText = "";
			DataGridViewTextBoxColumn6.MinimumWidth = 40;
			DataGridViewTextBoxColumn6.Name = "DataGridViewTextBoxColumn6";
			DataGridViewTextBoxColumn6.ReadOnly = true;
			DataGridViewTextBoxColumn6.Width = 40;
			// 
			// DataGridViewTextBoxColumn10
			// 
			DataGridViewTextBoxColumn10.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn10.HeaderText = "Tag";
			DataGridViewTextBoxColumn10.MinimumWidth = 150;
			DataGridViewTextBoxColumn10.Name = "DataGridViewTextBoxColumn10";
			DataGridViewTextBoxColumn10.ReadOnly = true;
			DataGridViewTextBoxColumn10.Width = 150;
			// 
			// DataGridViewTextBoxColumn11
			// 
			DataGridViewTextBoxColumn11.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn11.HeaderText = "Freq/TGID";
			DataGridViewTextBoxColumn11.Name = "DataGridViewTextBoxColumn11";
			DataGridViewTextBoxColumn11.ReadOnly = true;
			DataGridViewTextBoxColumn11.Width = 80;
			// 
			// DataGridViewTextBoxColumn12
			// 
			DataGridViewTextBoxColumn12.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn12.HeaderText = "Tone/NAC";
			DataGridViewTextBoxColumn12.Name = "DataGridViewTextBoxColumn12";
			DataGridViewTextBoxColumn12.ReadOnly = true;
			DataGridViewTextBoxColumn12.Width = 80;
			// 
			// DataGridViewTextBoxColumn13
			// 
			DataGridViewTextBoxColumn13.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn13.HeaderText = "RSSI";
			DataGridViewTextBoxColumn13.Name = "DataGridViewTextBoxColumn13";
			DataGridViewTextBoxColumn13.ReadOnly = true;
			DataGridViewTextBoxColumn13.Width = 55;
			// 
			// DataGridViewTextBoxColumn14
			// 
			DataGridViewTextBoxColumn14.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn14.HeaderText = "Time";
			DataGridViewTextBoxColumn14.Name = "DataGridViewTextBoxColumn14";
			DataGridViewTextBoxColumn14.ReadOnly = true;
			DataGridViewTextBoxColumn14.Width = 54;
			// 
			// DataGridViewTextBoxColumn15
			// 
			DataGridViewTextBoxColumn15.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn15.HeaderText = "Duration";
			DataGridViewTextBoxColumn15.Name = "DataGridViewTextBoxColumn15";
			DataGridViewTextBoxColumn15.ReadOnly = true;
			DataGridViewTextBoxColumn15.Width = 72;
			// 
			// DataGridViewTextBoxColumn16
			// 
			DataGridViewTextBoxColumn16.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			DataGridViewTextBoxColumn16.HeaderText = "System";
			DataGridViewTextBoxColumn16.Name = "DataGridViewTextBoxColumn16";
			DataGridViewTextBoxColumn16.ReadOnly = true;
			DataGridViewTextBoxColumn16.Width = 68;
			// 
			// DataGridViewTextBoxColumn17
			// 
			DataGridViewTextBoxColumn17.FillWeight = 250.0f;
			DataGridViewTextBoxColumn17.HeaderText = "Group";
			DataGridViewTextBoxColumn17.Name = "DataGridViewTextBoxColumn17";
			DataGridViewTextBoxColumn17.ReadOnly = true;
			DataGridViewTextBoxColumn17.Resizable = DataGridViewTriState.False;
			DataGridViewTextBoxColumn17.Width = 62;
			// 
			// DataGridViewTextBoxColumn18
			// 
			DataGridViewTextBoxColumn18.FillWeight = 150.0f;
			DataGridViewTextBoxColumn18.HeaderText = "Unit ID";
			DataGridViewTextBoxColumn18.Name = "DataGridViewTextBoxColumn18";
			DataGridViewTextBoxColumn18.ReadOnly = true;
			DataGridViewTextBoxColumn18.Width = 62;
			// 
			// DataGridViewTextBoxColumn19
			// 
			DataGridViewTextBoxColumn19.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
			DataGridViewTextBoxColumn19.HeaderText = "Recorded File";
			DataGridViewTextBoxColumn19.MinimumWidth = 150;
			DataGridViewTextBoxColumn19.Name = "DataGridViewTextBoxColumn19";
			DataGridViewTextBoxColumn19.ReadOnly = true;
			// 
			// SaveFileDialog2
			// 
			// 
			// OpenLogFileDialog1
			// 
			OpenLogFileDialog1.DefaultExt = "fslog";
			// 
			// ToolStrip1
			// 
			ToolStrip1.Items.AddRange(new ToolStripItem[] { cmdPlayAll, cmdPlayAudio, cmdPauseAudio, cmdStopAudio, ToolStripButtonRewind, ToolStripButtonFastForward });
			ToolStrip1.Location = new Point(0, 24);
			ToolStrip1.Name = "ToolStrip1";
			ToolStrip1.Size = new Size(885, 25);
			ToolStrip1.TabIndex = 7;
			ToolStrip1.Text = "ToolStrip1";
			// 
			// cmdPlayAll
			// 
			cmdPlayAll.DisplayStyle = ToolStripItemDisplayStyle.Image;
			cmdPlayAll.Image = (Image)resources.GetObject("cmdPlayAll.Image");
			cmdPlayAll.ImageTransparentColor = Color.Magenta;
			cmdPlayAll.Name = "cmdPlayAll";
			cmdPlayAll.Size = new Size(23, 22);
			cmdPlayAll.Text = "Start playing at current position and play each file until the end is reached";
			// 
			// cmdPlayAudio
			// 
			cmdPlayAudio.DisplayStyle = ToolStripItemDisplayStyle.Image;
			cmdPlayAudio.Image = (Image)resources.GetObject("cmdPlayAudio.Image");
			cmdPlayAudio.ImageTransparentColor = Color.Transparent;
			cmdPlayAudio.Name = "cmdPlayAudio";
			cmdPlayAudio.Size = new Size(23, 22);
			cmdPlayAudio.Text = "Play the currently selected or paused file(s) only";
			// 
			// cmdPauseAudio
			// 
			cmdPauseAudio.DisplayStyle = ToolStripItemDisplayStyle.Image;
			cmdPauseAudio.Image = (Image)resources.GetObject("cmdPauseAudio.Image");
			cmdPauseAudio.ImageTransparentColor = Color.Transparent;
			cmdPauseAudio.Name = "cmdPauseAudio";
			cmdPauseAudio.Size = new Size(23, 22);
			cmdPauseAudio.Text = "Pause Playback";
			// 
			// cmdStopAudio
			// 
			cmdStopAudio.DisplayStyle = ToolStripItemDisplayStyle.Image;
			cmdStopAudio.Image = (Image)resources.GetObject("cmdStopAudio.Image");
			cmdStopAudio.ImageTransparentColor = Color.Transparent;
			cmdStopAudio.Name = "cmdStopAudio";
			cmdStopAudio.Size = new Size(23, 22);
			cmdStopAudio.Text = "Stop Playback";
			// 
			// ToolStripButtonRewind
			// 
			ToolStripButtonRewind.DisplayStyle = ToolStripItemDisplayStyle.Image;
			ToolStripButtonRewind.Image = (Image)resources.GetObject("ToolStripButtonRewind.Image");
			ToolStripButtonRewind.ImageTransparentColor = Color.Magenta;
			ToolStripButtonRewind.Name = "ToolStripButtonRewind";
			ToolStripButtonRewind.Size = new Size(23, 22);
			ToolStripButtonRewind.Text = "Replay current recording";
			// 
			// ToolStripButtonFastForward
			// 
			ToolStripButtonFastForward.DisplayStyle = ToolStripItemDisplayStyle.Image;
			ToolStripButtonFastForward.Image = (Image)resources.GetObject("ToolStripButtonFastForward.Image");
			ToolStripButtonFastForward.ImageTransparentColor = Color.Magenta;
			ToolStripButtonFastForward.Name = "ToolStripButtonFastForward";
			ToolStripButtonFastForward.Size = new Size(23, 22);
			ToolStripButtonFastForward.Text = "Skip to end of recording";
			// 
			// Column8
			// 
			Column8.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			Column8.HeaderText = "";
			Column8.MinimumWidth = 40;
			Column8.Name = "Column8";
			Column8.ReadOnly = true;
			Column8.Width = 40;
			// 
			// Col1
			// 
			Col1.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			Col1.HeaderText = "Tag";
			Col1.MinimumWidth = 150;
			Col1.Name = "Col1";
			Col1.ReadOnly = true;
			Col1.Width = 150;
			// 
			// Column1
			// 
			Column1.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			Column1.HeaderText = "Freq/TGID";
			Column1.Name = "Column1";
			Column1.ReadOnly = true;
			Column1.Width = 80;
			// 
			// Column2
			// 
			Column2.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			Column2.HeaderText = "Tone/NAC";
			Column2.Name = "Column2";
			Column2.ReadOnly = true;
			Column2.Width = 80;
			// 
			// Column3
			// 
			Column3.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			Column3.HeaderText = "RSSI";
			Column3.Name = "Column3";
			Column3.ReadOnly = true;
			Column3.Width = 55;
			// 
			// Column4
			// 
			Column4.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			Column4.HeaderText = "Time";
			Column4.Name = "Column4";
			Column4.ReadOnly = true;
			Column4.Width = 54;
			// 
			// Column5
			// 
			Column5.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			Column5.HeaderText = "Duration";
			Column5.Name = "Column5";
			Column5.ReadOnly = true;
			Column5.Width = 72;
			// 
			// Column6
			// 
			Column6.AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
			Column6.HeaderText = "System";
			Column6.Name = "Column6";
			Column6.ReadOnly = true;
			Column6.Width = 68;
			// 
			// Column7
			// 
			Column7.FillWeight = 250.0f;
			Column7.HeaderText = "Group";
			Column7.Name = "Column7";
			Column7.ReadOnly = true;
			Column7.Resizable = DataGridViewTriState.False;
			Column7.Width = 62;
			// 
			// Column9
			// 
			Column9.FillWeight = 150.0f;
			Column9.HeaderText = "Unit ID";
			Column9.Name = "Column9";
			Column9.ReadOnly = true;
			Column9.Width = 62;
			// 
			// Column10
			// 
			Column10.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			Column10.HeaderText = "Recorded File";
			Column10.MinimumWidth = 300;
			Column10.Name = "Column10";
			Column10.ReadOnly = true;
			Column10.Width = 300;
			// 
			// frmLog
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(885, 481);
			Controls.Add(ToolStrip1);
			Controls.Add(MainMenu1);
			Controls.Add(tabLog);
			Controls.Add(StatusStrip);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(11, 57);
			Name = "frmLog";
			RightToLeft = RightToLeft.No;
			Text = "Log Viewer";
			mnuLinear.ResumeLayout(false);
			MainMenu1.ResumeLayout(false);
			MainMenu1.PerformLayout();
			StatusStrip.ResumeLayout(false);
			StatusStrip.PerformLayout();
			tabLog.ResumeLayout(false);
			TabPage2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)grdLog).EndInit();
			_tabLog_TabPage1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)grdSum).EndInit();
			TabPage1.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)grdID).EndInit();
			TabPage3.ResumeLayout(false);
			TabPage3.PerformLayout();
			((System.ComponentModel.ISupportInitialize)grdSearch).EndInit();
			ToolStrip1.ResumeLayout(false);
			ToolStrip1.PerformLayout();
			Load += new EventHandler(frmLog_Load);
			Resize += new EventHandler(frmLog_Resize);
			ResumeLayout(false);
			PerformLayout();

		}
		internal SaveFileDialog SaveFileDialog1;
		internal ToolStripMenuItem CopyToClipboardToolStripMenuItem;
		internal ContextMenuStrip mnuLinear;
		internal ToolStripMenuItem PlaybackFileToolStripMenuItem;
		internal StatusStrip StatusStrip;
		internal ToolStripStatusLabel Label;
		public TabControl tabLog;
		internal TabPage TabPage2;
		internal DataGridView grdLog;
		public TabPage _tabLog_TabPage1;
		internal DataGridView grdSum;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn1;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn2;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn3;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn4;
		internal DataGridViewTextBoxColumn Count;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn5;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn7;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn8;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn9;
		internal TabPage TabPage1;
		internal DataGridView grdID;
		internal DataGridViewTextBoxColumn grdRadID;
		internal DataGridViewTextBoxColumn grdID_TGID;
		internal DataGridViewTextBoxColumn grdID_AlphaTag;
		internal DataGridViewTextBoxColumn grdID_Sys;
		internal DataGridViewTextBoxColumn grdID_Count;
		internal DataGridViewTextBoxColumn grdID_Remark;
		internal ToolStripMenuItem DeleteSelectedFilesToolStripMenuItem;
		internal ToolStripMenuItem CopyToIsolationToolStripMenuItem;
		internal ToolStripMenuItem AutoscrollToolStripMenuItem;
		internal TabPage TabPage3;
		internal Button cmdSearch;
		internal TextBox txtSearch;
		internal DataGridView grdSearch;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn6;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn10;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn11;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn12;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn13;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn14;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn15;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn16;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn17;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn18;
		internal DataGridViewTextBoxColumn DataGridViewTextBoxColumn19;
		internal ToolStripMenuItem OpenToolStripMenuItem;
		internal ToolStripMenuItem mnuLogOpen;
		internal SaveFileDialog SaveFileDialog2;
		internal OpenFileDialog OpenLogFileDialog1;
		internal ToolStripMenuItem SaveToolStripMenuItem;
		internal ToolStripMenuItem SaveClearAtMidnightToolStripMenuItem;
		internal ToolStrip ToolStrip1;
		internal ToolStripButton cmdPlayAll;
		internal ToolStripButton cmdPlayAudio;
		internal ToolStripButton cmdPauseAudio;
		internal ToolStripButton cmdStopAudio;
		internal ToolStripButton ToolStripButtonRewind;
		internal ToolStripButton ToolStripButtonFastForward;
		internal ToolStripMenuItem ShowInExplorerToolStripMenuItem;
		internal DataGridViewTextBoxColumn Column8;
		internal DataGridViewTextBoxColumn Col1;
		internal DataGridViewTextBoxColumn Column1;
		internal DataGridViewTextBoxColumn Column2;
		internal DataGridViewTextBoxColumn Column3;
		internal DataGridViewTextBoxColumn Column4;
		internal DataGridViewTextBoxColumn Column5;
		internal DataGridViewTextBoxColumn Column6;
		internal DataGridViewTextBoxColumn Column7;
		internal DataGridViewTextBoxColumn Column9;
		internal DataGridViewTextBoxColumn Column10;
		#endregion
	}
}