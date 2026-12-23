using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	internal partial class frmFav
	{
		#region Windows Form Designer generated code 
		[DebuggerNonUserCode()]
		public frmFav() : base()
		{
			// This call is required by the Windows Form Designer.
			InitializeComponent();
		}

		private bool _Dispose_fTerminateCalled = default;
		// Form overrides dispose to clean up the component list.
		[DebuggerNonUserCode()]
		protected override void Dispose(bool Disposing)
		{
			if (Disposing)
			{
				if (!_Dispose_fTerminateCalled)
				{
					Form_Terminate_Renamed();
					_Dispose_fTerminateCalled = true;
				}
				if (components is not null)
				{
					components.Dispose();
				}
			}
			base.Dispose(Disposing);
		}
		// Required by the Windows Form Designer
		private System.ComponentModel.IContainer components;
		public ToolTip ToolTip1;
		public Button cmdDeleteConvChan;
		public ListBox lstFavs;
		public Button cmdRenameFav;
		public Button cmdMoveDown;
		public Button cmdMoveUp;
		public Button cmdSort;
		public GroupBox Frame1;
		public Button cmdCLose;
		// NOTE: The following procedure is required by the Windows Form Designer
		// It can be modified using the Windows Form Designer.
		// Do not modify it using the code editor.
		[DebuggerStepThrough()]
		private void InitializeComponent()
		{
			components = new System.ComponentModel.Container();
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmFav));
			ToolTip1 = new ToolTip(components);
			cmdDeleteConvChan = new Button();
			cmdDeleteConvChan.Click += new EventHandler(cmdDeleteConvChan_Click);
			cmdMoveDown = new Button();
			cmdMoveDown.Click += new EventHandler(cmdMoveDown_Click);
			cmdMoveUp = new Button();
			cmdMoveUp.Click += new EventHandler(cmdMoveUp_Click);
			Frame1 = new GroupBox();
			lstFavs = new ListBox();
			cmdRenameFav = new Button();
			cmdRenameFav.Click += new EventHandler(cmdRenameFav_Click);
			cmdSort = new Button();
			cmdSort.Click += new EventHandler(cmdSort_Click);
			cmdCLose = new Button();
			cmdCLose.Click += new EventHandler(cmdClose_Click);
			Frame1.SuspendLayout();
			SuspendLayout();
			// 
			// cmdDeleteConvChan
			// 
			cmdDeleteConvChan.BackColor = SystemColors.Control;
			cmdDeleteConvChan.Cursor = Cursors.Default;
			cmdDeleteConvChan.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdDeleteConvChan.ForeColor = SystemColors.ControlText;
			cmdDeleteConvChan.Image = (Image)resources.GetObject("cmdDeleteConvChan.Image");
			cmdDeleteConvChan.Location = new Point(332, 232);
			cmdDeleteConvChan.Name = "cmdDeleteConvChan";
			cmdDeleteConvChan.RightToLeft = RightToLeft.No;
			cmdDeleteConvChan.Size = new Size(29, 25);
			cmdDeleteConvChan.TabIndex = 7;
			cmdDeleteConvChan.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdDeleteConvChan, "Delete Favourite");
			cmdDeleteConvChan.UseVisualStyleBackColor = false;
			// 
			// cmdMoveDown
			// 
			cmdMoveDown.BackColor = SystemColors.Control;
			cmdMoveDown.Cursor = Cursors.Default;
			cmdMoveDown.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdMoveDown.ForeColor = SystemColors.ControlText;
			cmdMoveDown.Image = (Image)resources.GetObject("cmdMoveDown.Image");
			cmdMoveDown.Location = new Point(372, 116);
			cmdMoveDown.Name = "cmdMoveDown";
			cmdMoveDown.RightToLeft = RightToLeft.No;
			cmdMoveDown.Size = new Size(45, 41);
			cmdMoveDown.TabIndex = 4;
			cmdMoveDown.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdMoveDown, "Move Down");
			cmdMoveDown.UseVisualStyleBackColor = false;
			// 
			// cmdMoveUp
			// 
			cmdMoveUp.BackColor = SystemColors.Control;
			cmdMoveUp.Cursor = Cursors.Default;
			cmdMoveUp.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdMoveUp.ForeColor = SystemColors.ControlText;
			cmdMoveUp.Image = (Image)resources.GetObject("cmdMoveUp.Image");
			cmdMoveUp.Location = new Point(372, 52);
			cmdMoveUp.Name = "cmdMoveUp";
			cmdMoveUp.RightToLeft = RightToLeft.No;
			cmdMoveUp.Size = new Size(45, 41);
			cmdMoveUp.TabIndex = 3;
			cmdMoveUp.TextAlign = ContentAlignment.BottomCenter;
			ToolTip1.SetToolTip(cmdMoveUp, "Move Up");
			cmdMoveUp.UseVisualStyleBackColor = false;
			// 
			// Frame1
			// 
			Frame1.BackColor = SystemColors.Control;
			Frame1.Controls.Add(cmdDeleteConvChan);
			Frame1.Controls.Add(lstFavs);
			Frame1.Controls.Add(cmdRenameFav);
			Frame1.Controls.Add(cmdMoveDown);
			Frame1.Controls.Add(cmdMoveUp);
			Frame1.Controls.Add(cmdSort);
			Frame1.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			Frame1.ForeColor = SystemColors.ControlText;
			Frame1.Location = new Point(12, 12);
			Frame1.Name = "Frame1";
			Frame1.RightToLeft = RightToLeft.No;
			Frame1.Size = new Size(433, 297);
			Frame1.TabIndex = 1;
			Frame1.TabStop = false;
			Frame1.Text = "My Favourites";
			// 
			// lstFavs
			// 
			lstFavs.BackColor = SystemColors.Window;
			lstFavs.Cursor = Cursors.Default;
			lstFavs.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			lstFavs.ForeColor = SystemColors.WindowText;
			lstFavs.ItemHeight = 14;
			lstFavs.Location = new Point(8, 24);
			lstFavs.Name = "lstFavs";
			lstFavs.RightToLeft = RightToLeft.No;
			lstFavs.Size = new Size(349, 200);
			lstFavs.TabIndex = 6;
			// 
			// cmdRenameFav
			// 
			cmdRenameFav.BackColor = SystemColors.Control;
			cmdRenameFav.Cursor = Cursors.Default;
			cmdRenameFav.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdRenameFav.ForeColor = SystemColors.ControlText;
			cmdRenameFav.Location = new Point(8, 232);
			cmdRenameFav.Name = "cmdRenameFav";
			cmdRenameFav.RightToLeft = RightToLeft.No;
			cmdRenameFav.Size = new Size(85, 25);
			cmdRenameFav.TabIndex = 5;
			cmdRenameFav.Text = "Re&name";
			cmdRenameFav.UseVisualStyleBackColor = true;
			// 
			// cmdSort
			// 
			cmdSort.BackColor = SystemColors.Control;
			cmdSort.Cursor = Cursors.Default;
			cmdSort.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdSort.ForeColor = SystemColors.ControlText;
			cmdSort.Location = new Point(8, 260);
			cmdSort.Name = "cmdSort";
			cmdSort.RightToLeft = RightToLeft.No;
			cmdSort.Size = new Size(85, 25);
			cmdSort.TabIndex = 2;
			cmdSort.Text = "&Sort";
			cmdSort.UseVisualStyleBackColor = true;
			// 
			// cmdCLose
			// 
			cmdCLose.BackColor = SystemColors.Control;
			cmdCLose.Cursor = Cursors.Default;
			cmdCLose.Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			cmdCLose.ForeColor = SystemColors.ControlText;
			cmdCLose.Location = new Point(360, 320);
			cmdCLose.Name = "cmdCLose";
			cmdCLose.RightToLeft = RightToLeft.No;
			cmdCLose.Size = new Size(85, 25);
			cmdCLose.TabIndex = 0;
			cmdCLose.Text = "C&lose";
			cmdCLose.UseVisualStyleBackColor = true;
			// 
			// frmFav
			// 
			AutoScaleDimensions = new SizeF(6.0f, 14.0f);
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = SystemColors.Control;
			ClientSize = new Size(469, 352);
			Controls.Add(Frame1);
			Controls.Add(cmdCLose);
			Cursor = Cursors.Default;
			Font = new Font("Arial", 8.0f, FontStyle.Regular, GraphicsUnit.Point, 0);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			Location = new Point(3, 29);
			MaximizeBox = false;
			MinimizeBox = false;
			Name = "frmFav";
			RightToLeft = RightToLeft.No;
			Text = "Organize Favourites";
			Frame1.ResumeLayout(false);
			FormClosed += new FormClosedEventHandler(frmFav_FormClosed);
			ResumeLayout(false);

		}
		#endregion
	}
}