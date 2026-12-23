using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace FreeSCAN
{
	[Microsoft.VisualBasic.CompilerServices.DesignerGenerated()]
	public partial class frmBandPlan : Form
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
			var resources = new System.ComponentModel.ComponentResourceManager(typeof(frmBandPlan));
			grdBP = new DataGridView();
			colLE = new DataGridViewTextBoxColumn();
			colUE = new DataGridViewTextBoxColumn();
			colMod = new DataGridViewComboBoxColumn();
			colStep = new DataGridViewComboBoxColumn();
			colRemark = new DataGridViewTextBoxColumn();
			cmdOK = new Button();
			cmdOK.Click += new EventHandler(cmdOK_Click);
			cmdCancel = new Button();
			cmdCancel.Click += new EventHandler(cmdCancel_Click);
			cmdReset = new Button();
			cmdReset.Click += new EventHandler(cmdReset_Click);
			((System.ComponentModel.ISupportInitialize)grdBP).BeginInit();
			SuspendLayout();
			// 
			// grdBP
			// 
			grdBP.AllowUserToAddRows = false;
			grdBP.AllowUserToDeleteRows = false;
			grdBP.BackgroundColor = SystemColors.ControlLight;
			grdBP.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grdBP.Columns.AddRange(new DataGridViewColumn[] { colLE, colUE, colMod, colStep, colRemark });
			grdBP.Dock = DockStyle.Top;
			grdBP.Location = new Point(0, 0);
			grdBP.MultiSelect = false;
			grdBP.Name = "grdBP";
			grdBP.RowHeadersVisible = false;
			grdBP.ShowEditingIcon = false;
			grdBP.ShowRowErrors = false;
			grdBP.Size = new Size(623, 381);
			grdBP.TabIndex = 0;
			// 
			// colLE
			// 
			colLE.Frozen = true;
			colLE.HeaderText = "Lower Edge";
			colLE.Name = "colLE";
			colLE.ReadOnly = true;
			// 
			// colUE
			// 
			colUE.Frozen = true;
			colUE.HeaderText = "Upper Edge";
			colUE.Name = "colUE";
			colUE.ReadOnly = true;
			// 
			// colMod
			// 
			colMod.Frozen = true;
			colMod.HeaderText = "Mod";
			colMod.Name = "colMod";
			// 
			// colStep
			// 
			colStep.Frozen = true;
			colStep.HeaderText = "Step (kHz)";
			colStep.Name = "colStep";
			// 
			// colRemark
			// 
			colRemark.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
			colRemark.Frozen = true;
			colRemark.HeaderText = "Remark";
			colRemark.Name = "colRemark";
			colRemark.ReadOnly = true;
			colRemark.Width = 69;
			// 
			// cmdOK
			// 
			cmdOK.Location = new Point(457, 386);
			cmdOK.Name = "cmdOK";
			cmdOK.Size = new Size(75, 24);
			cmdOK.TabIndex = 1;
			cmdOK.Text = "&OK";
			cmdOK.UseVisualStyleBackColor = true;
			// 
			// cmdCancel
			// 
			cmdCancel.Location = new Point(540, 386);
			cmdCancel.Name = "cmdCancel";
			cmdCancel.Size = new Size(75, 24);
			cmdCancel.TabIndex = 2;
			cmdCancel.Text = "C&ancel";
			cmdCancel.UseVisualStyleBackColor = true;
			// 
			// cmdReset
			// 
			cmdReset.Location = new Point(3, 386);
			cmdReset.Name = "cmdReset";
			cmdReset.Size = new Size(82, 24);
			cmdReset.TabIndex = 3;
			cmdReset.Text = "&Load Default";
			cmdReset.UseVisualStyleBackColor = true;
			// 
			// frmBandPlan
			// 
			AutoScaleDimensions = new SizeF(6.0f, 13.0f);
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size(623, 418);
			Controls.Add(cmdReset);
			Controls.Add(cmdCancel);
			Controls.Add(cmdOK);
			Controls.Add(grdBP);
			FormBorderStyle = FormBorderStyle.FixedDialog;
			Icon = (Icon)resources.GetObject("$this.Icon");
			MaximizeBox = false;
			Name = "frmBandPlan";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Band Plan Editor (XT Scanners Only)";
			((System.ComponentModel.ISupportInitialize)grdBP).EndInit();
			Load += new EventHandler(frmBandPlan_Load);
			ResumeLayout(false);

		}
		internal DataGridView grdBP;
		internal Button cmdOK;
		internal Button cmdCancel;
		internal DataGridViewTextBoxColumn colLE;
		internal DataGridViewTextBoxColumn colUE;
		internal DataGridViewComboBoxColumn colMod;
		internal DataGridViewComboBoxColumn colStep;
		internal DataGridViewTextBoxColumn colRemark;
		internal Button cmdReset;
	}
}