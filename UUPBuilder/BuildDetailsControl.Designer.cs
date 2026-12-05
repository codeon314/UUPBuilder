// Relative Path: BuildDetailsControl.Designer.cs
namespace UUPBuilder
{
    partial class BuildDetailsControl
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabBasic = new TabPage();
            chkSolid = new CheckBox();
            chkNetFx = new CheckBox();
            chkCleanup = new CheckBox();
            chkUpdates = new CheckBox();
            label3 = new Label();
            clbEditions = new CheckedListBox();
            label2 = new Label();
            cmbLanguage = new ComboBox();
            label1 = new Label();
            tabAdvanced = new TabPage();
            flpAdvanced = new FlowLayoutPanel();
            chkAutoStart = new CheckBox();
            chkResetBase = new CheckBox();
            chkStartVirtual = new CheckBox();
            chkwim2swm = new CheckBox();
            chkSkipISO = new CheckBox();
            chkSkipWinRE = new CheckBox();
            chkLCUwinre = new CheckBox();
            chkLCUmsuExpand = new CheckBox();
            chkUpdtBootFiles = new CheckBox();
            chkForceDism = new CheckBox();
            chkRefESD = new CheckBox();
            chkSkipLCUmsu = new CheckBox();
            chkSkipEdge = new CheckBox();
            chkAutoExit = new CheckBox();
            chkDisableUpdatingUpgrade = new CheckBox();
            chkSkipApps = new CheckBox();
            chkStubAppsFull = new CheckBox();
            chkAddDrivers = new CheckBox();
            chkExportHostDrivers = new CheckBox();
            cmbExportDriverTarget = new ComboBox();
            tabApps = new TabPage();
            dgvApps = new DataGridView();
            tabUnattend = new TabPage();
            pnlUnattendWrapper = new Panel();
            chkEnableUnattend = new CheckBox();
            panelBottom = new Panel();
            btnNext = new Button();
            lblStatus = new Label();
            lblBuildInfo = new Label();
            tabControl1.SuspendLayout();
            tabBasic.SuspendLayout();
            tabAdvanced.SuspendLayout();
            flpAdvanced.SuspendLayout();
            tabApps.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvApps).BeginInit();
            tabUnattend.SuspendLayout();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabBasic);
            tabControl1.Controls.Add(tabAdvanced);
            tabControl1.Controls.Add(tabApps);
            tabControl1.Controls.Add(tabUnattend);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 40);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(784, 461);
            tabControl1.TabIndex = 0;
            // 
            // tabBasic
            // 
            tabBasic.BackColor = SystemColors.Control;
            tabBasic.Controls.Add(chkSolid);
            tabBasic.Controls.Add(chkNetFx);
            tabBasic.Controls.Add(chkCleanup);
            tabBasic.Controls.Add(chkUpdates);
            tabBasic.Controls.Add(label3);
            tabBasic.Controls.Add(clbEditions);
            tabBasic.Controls.Add(label2);
            tabBasic.Controls.Add(cmbLanguage);
            tabBasic.Controls.Add(label1);
            tabBasic.Location = new Point(4, 24);
            tabBasic.Name = "tabBasic";
            tabBasic.Padding = new Padding(3);
            tabBasic.Size = new Size(776, 433);
            tabBasic.TabIndex = 0;
            tabBasic.Text = "Basic Options";
            // 
            // chkSolid
            // 
            chkSolid.AutoSize = true;
            chkSolid.Location = new Point(400, 130);
            chkSolid.Name = "chkSolid";
            chkSolid.Size = new Size(175, 19);
            chkSolid.TabIndex = 8;
            chkSolid.Text = "Use solid (ESD) compression";
            chkSolid.UseVisualStyleBackColor = true;
            // 
            // chkNetFx
            // 
            chkNetFx.AutoSize = true;
            chkNetFx.Checked = true;
            chkNetFx.CheckState = CheckState.Checked;
            chkNetFx.Location = new Point(400, 100);
            chkNetFx.Name = "chkNetFx";
            chkNetFx.Size = new Size(181, 19);
            chkNetFx.TabIndex = 7;
            chkNetFx.Text = "Integrate .NET Framework 3.5";
            chkNetFx.UseVisualStyleBackColor = true;
            // 
            // chkCleanup
            // 
            chkCleanup.AutoSize = true;
            chkCleanup.Checked = true;
            chkCleanup.CheckState = CheckState.Checked;
            chkCleanup.Location = new Point(400, 70);
            chkCleanup.Name = "chkCleanup";
            chkCleanup.Size = new Size(157, 19);
            chkCleanup.TabIndex = 6;
            chkCleanup.Text = "Run component cleanup";
            chkCleanup.UseVisualStyleBackColor = true;
            // 
            // chkUpdates
            // 
            chkUpdates.AutoSize = true;
            chkUpdates.Checked = true;
            chkUpdates.CheckState = CheckState.Checked;
            chkUpdates.Location = new Point(400, 40);
            chkUpdates.Name = "chkUpdates";
            chkUpdates.Size = new Size(110, 19);
            chkUpdates.TabIndex = 5;
            chkUpdates.Text = "Include updates";
            chkUpdates.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label3.Location = new Point(400, 15);
            label3.Name = "label3";
            label3.Size = new Size(115, 15);
            label3.TabIndex = 4;
            label3.Text = "Conversion Options";
            // 
            // clbEditions
            // 
            clbEditions.FormattingEnabled = true;
            clbEditions.Location = new Point(20, 90);
            clbEditions.Name = "clbEditions";
            clbEditions.Size = new Size(300, 310);
            clbEditions.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 70);
            label2.Name = "label2";
            label2.Size = new Size(90, 15);
            label2.TabIndex = 2;
            label2.Text = "Choose Edition:";
            // 
            // cmbLanguage
            // 
            cmbLanguage.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLanguage.FlatStyle = FlatStyle.Flat;
            cmbLanguage.FormattingEnabled = true;
            cmbLanguage.Location = new Point(20, 35);
            cmbLanguage.Name = "cmbLanguage";
            cmbLanguage.Size = new Size(300, 23);
            cmbLanguage.TabIndex = 1;
            cmbLanguage.SelectedIndexChanged += cmbLanguage_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 15);
            label1.Name = "label1";
            label1.Size = new Size(105, 15);
            label1.TabIndex = 0;
            label1.Text = "Choose Language:";
            // 
            // tabAdvanced
            // 
            tabAdvanced.BackColor = SystemColors.Control;
            tabAdvanced.Controls.Add(flpAdvanced);
            tabAdvanced.Location = new Point(4, 24);
            tabAdvanced.Name = "tabAdvanced";
            tabAdvanced.Padding = new Padding(3);
            tabAdvanced.Size = new Size(776, 433);
            tabAdvanced.TabIndex = 1;
            tabAdvanced.Text = "Advanced Settings";
            // 
            // flpAdvanced
            // 
            flpAdvanced.AutoScroll = true;
            flpAdvanced.BackColor = SystemColors.Control;
            flpAdvanced.Controls.Add(chkAutoStart);
            flpAdvanced.Controls.Add(chkResetBase);
            flpAdvanced.Controls.Add(chkStartVirtual);
            flpAdvanced.Controls.Add(chkwim2swm);
            flpAdvanced.Controls.Add(chkSkipISO);
            flpAdvanced.Controls.Add(chkSkipWinRE);
            flpAdvanced.Controls.Add(chkLCUwinre);
            flpAdvanced.Controls.Add(chkLCUmsuExpand);
            flpAdvanced.Controls.Add(chkUpdtBootFiles);
            flpAdvanced.Controls.Add(chkForceDism);
            flpAdvanced.Controls.Add(chkRefESD);
            flpAdvanced.Controls.Add(chkSkipLCUmsu);
            flpAdvanced.Controls.Add(chkSkipEdge);
            flpAdvanced.Controls.Add(chkAutoExit);
            flpAdvanced.Controls.Add(chkDisableUpdatingUpgrade);
            flpAdvanced.Controls.Add(chkSkipApps);
            flpAdvanced.Controls.Add(chkStubAppsFull);
            flpAdvanced.Controls.Add(chkAddDrivers);
            flpAdvanced.Controls.Add(chkExportHostDrivers);
            flpAdvanced.Controls.Add(cmbExportDriverTarget);
            flpAdvanced.Dock = DockStyle.Fill;
            flpAdvanced.FlowDirection = FlowDirection.TopDown;
            flpAdvanced.Location = new Point(3, 3);
            flpAdvanced.Name = "flpAdvanced";
            flpAdvanced.Padding = new Padding(10);
            flpAdvanced.Size = new Size(770, 427);
            flpAdvanced.TabIndex = 0;
            // 
            // chkAutoStart
            // 
            chkAutoStart.AutoSize = true;
            chkAutoStart.Checked = true;
            chkAutoStart.CheckState = CheckState.Checked;
            chkAutoStart.Location = new Point(13, 13);
            chkAutoStart.Name = "chkAutoStart";
            chkAutoStart.Size = new Size(76, 19);
            chkAutoStart.TabIndex = 0;
            chkAutoStart.Text = "AutoStart";
            // 
            // chkResetBase
            // 
            chkResetBase.AutoSize = true;
            chkResetBase.Location = new Point(13, 38);
            chkResetBase.Name = "chkResetBase";
            chkResetBase.Size = new Size(78, 19);
            chkResetBase.TabIndex = 1;
            chkResetBase.Text = "ResetBase";
            // 
            // chkStartVirtual
            // 
            chkStartVirtual.AutoSize = true;
            chkStartVirtual.Location = new Point(13, 63);
            chkStartVirtual.Name = "chkStartVirtual";
            chkStartVirtual.Size = new Size(84, 19);
            chkStartVirtual.TabIndex = 2;
            chkStartVirtual.Text = "StartVirtual";
            // 
            // chkwim2swm
            // 
            chkwim2swm.AutoSize = true;
            chkwim2swm.Location = new Point(13, 88);
            chkwim2swm.Name = "chkwim2swm";
            chkwim2swm.Size = new Size(80, 19);
            chkwim2swm.TabIndex = 3;
            chkwim2swm.Text = "wim2swm";
            // 
            // chkSkipISO
            // 
            chkSkipISO.AutoSize = true;
            chkSkipISO.Location = new Point(13, 113);
            chkSkipISO.Name = "chkSkipISO";
            chkSkipISO.Size = new Size(66, 19);
            chkSkipISO.TabIndex = 4;
            chkSkipISO.Text = "SkipISO";
            // 
            // chkSkipWinRE
            // 
            chkSkipWinRE.AutoSize = true;
            chkSkipWinRE.Location = new Point(13, 138);
            chkSkipWinRE.Name = "chkSkipWinRE";
            chkSkipWinRE.Size = new Size(82, 19);
            chkSkipWinRE.TabIndex = 5;
            chkSkipWinRE.Text = "SkipWinRE";
            // 
            // chkLCUwinre
            // 
            chkLCUwinre.AutoSize = true;
            chkLCUwinre.Location = new Point(13, 163);
            chkLCUwinre.Name = "chkLCUwinre";
            chkLCUwinre.Size = new Size(77, 19);
            chkLCUwinre.TabIndex = 6;
            chkLCUwinre.Text = "LCUwinre";
            // 
            // chkLCUmsuExpand
            // 
            chkLCUmsuExpand.AutoSize = true;
            chkLCUmsuExpand.Location = new Point(13, 188);
            chkLCUmsuExpand.Name = "chkLCUmsuExpand";
            chkLCUmsuExpand.Size = new Size(109, 19);
            chkLCUmsuExpand.TabIndex = 7;
            chkLCUmsuExpand.Text = "LCUmsuExpand";
            // 
            // chkUpdtBootFiles
            // 
            chkUpdtBootFiles.AutoSize = true;
            chkUpdtBootFiles.Location = new Point(13, 213);
            chkUpdtBootFiles.Name = "chkUpdtBootFiles";
            chkUpdtBootFiles.Size = new Size(100, 19);
            chkUpdtBootFiles.TabIndex = 8;
            chkUpdtBootFiles.Text = "UpdtBootFiles";
            // 
            // chkForceDism
            // 
            chkForceDism.AutoSize = true;
            chkForceDism.Location = new Point(13, 238);
            chkForceDism.Name = "chkForceDism";
            chkForceDism.Size = new Size(82, 19);
            chkForceDism.TabIndex = 9;
            chkForceDism.Text = "ForceDism";
            // 
            // chkRefESD
            // 
            chkRefESD.AutoSize = true;
            chkRefESD.Location = new Point(13, 263);
            chkRefESD.Name = "chkRefESD";
            chkRefESD.Size = new Size(63, 19);
            chkRefESD.TabIndex = 10;
            chkRefESD.Text = "RefESD";
            // 
            // chkSkipLCUmsu
            // 
            chkSkipLCUmsu.AutoSize = true;
            chkSkipLCUmsu.Location = new Point(13, 288);
            chkSkipLCUmsu.Name = "chkSkipLCUmsu";
            chkSkipLCUmsu.Size = new Size(93, 19);
            chkSkipLCUmsu.TabIndex = 11;
            chkSkipLCUmsu.Text = "SkipLCUmsu";
            // 
            // chkSkipEdge
            // 
            chkSkipEdge.AutoSize = true;
            chkSkipEdge.Location = new Point(13, 313);
            chkSkipEdge.Name = "chkSkipEdge";
            chkSkipEdge.Size = new Size(74, 19);
            chkSkipEdge.TabIndex = 12;
            chkSkipEdge.Text = "SkipEdge";
            // 
            // chkAutoExit
            // 
            chkAutoExit.AutoSize = true;
            chkAutoExit.Location = new Point(13, 338);
            chkAutoExit.Name = "chkAutoExit";
            chkAutoExit.Size = new Size(70, 19);
            chkAutoExit.TabIndex = 13;
            chkAutoExit.Text = "AutoExit";
            // 
            // chkDisableUpdatingUpgrade
            // 
            chkDisableUpdatingUpgrade.AutoSize = true;
            chkDisableUpdatingUpgrade.Location = new Point(13, 363);
            chkDisableUpdatingUpgrade.Name = "chkDisableUpdatingUpgrade";
            chkDisableUpdatingUpgrade.Size = new Size(158, 19);
            chkDisableUpdatingUpgrade.TabIndex = 14;
            chkDisableUpdatingUpgrade.Text = "DisableUpdatingUpgrade";
            // 
            // chkSkipApps
            // 
            chkSkipApps.AutoSize = true;
            chkSkipApps.Location = new Point(13, 388);
            chkSkipApps.Name = "chkSkipApps";
            chkSkipApps.Size = new Size(75, 19);
            chkSkipApps.TabIndex = 16;
            chkSkipApps.Text = "SkipApps";
            // 
            // chkStubAppsFull
            // 
            chkStubAppsFull.AutoSize = true;
            chkStubAppsFull.Checked = true;
            chkStubAppsFull.CheckState = CheckState.Checked;
            chkStubAppsFull.Location = new Point(177, 13);
            chkStubAppsFull.Name = "chkStubAppsFull";
            chkStubAppsFull.Size = new Size(96, 19);
            chkStubAppsFull.TabIndex = 17;
            chkStubAppsFull.Text = "StubAppsFull";
            // 
            // chkAddDrivers
            // 
            chkAddDrivers.AutoSize = true;
            chkAddDrivers.Location = new Point(177, 38);
            chkAddDrivers.Name = "chkAddDrivers";
            chkAddDrivers.Size = new Size(84, 19);
            chkAddDrivers.TabIndex = 15;
            chkAddDrivers.Text = "AddDrivers";
            // 
            // chkExportHostDrivers
            // 
            chkExportHostDrivers.AutoSize = true;
            chkExportHostDrivers.Enabled = false;
            chkExportHostDrivers.Location = new Point(177, 63);
            chkExportHostDrivers.Name = "chkExportHostDrivers";
            chkExportHostDrivers.Size = new Size(165, 19);
            chkExportHostDrivers.TabIndex = 18;
            chkExportHostDrivers.Text = "Export Host Drivers (DISM)";
            chkExportHostDrivers.UseVisualStyleBackColor = true;
            // 
            // cmbExportDriverTarget
            // 
            cmbExportDriverTarget.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExportDriverTarget.Enabled = false;
            cmbExportDriverTarget.FormattingEnabled = true;
            cmbExportDriverTarget.Items.AddRange(new object[] { "ALL", "OS", "WinPE" });
            cmbExportDriverTarget.Location = new Point(177, 88);
            cmbExportDriverTarget.Name = "cmbExportDriverTarget";
            cmbExportDriverTarget.Size = new Size(121, 23);
            cmbExportDriverTarget.TabIndex = 19;
            // 
            // tabApps
            // 
            tabApps.Controls.Add(dgvApps);
            tabApps.Location = new Point(4, 24);
            tabApps.Name = "tabApps";
            tabApps.Padding = new Padding(3);
            tabApps.Size = new Size(776, 433);
            tabApps.TabIndex = 2;
            tabApps.Text = "Store Apps";
            tabApps.UseVisualStyleBackColor = true;
            // 
            // dgvApps
            // 
            dgvApps.AllowUserToAddRows = false;
            dgvApps.AllowUserToDeleteRows = false;
            dgvApps.AllowUserToResizeRows = false;
            dgvApps.BackgroundColor = SystemColors.Control;
            dgvApps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvApps.Dock = DockStyle.Fill;
            dgvApps.Location = new Point(3, 3);
            dgvApps.Name = "dgvApps";
            dgvApps.RowHeadersVisible = false;
            dgvApps.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvApps.Size = new Size(770, 427);
            dgvApps.TabIndex = 0;
            // 
            // tabUnattend
            // 
            tabUnattend.BackColor = SystemColors.Control;
            tabUnattend.Controls.Add(pnlUnattendWrapper);
            tabUnattend.Controls.Add(chkEnableUnattend);
            tabUnattend.Location = new Point(4, 24);
            tabUnattend.Name = "tabUnattend";
            tabUnattend.Padding = new Padding(10);
            tabUnattend.Size = new Size(776, 433);
            tabUnattend.TabIndex = 3;
            tabUnattend.Text = "Autounattend.xml (Optional)";
            // 
            // pnlUnattendWrapper
            // 
            pnlUnattendWrapper.Dock = DockStyle.Fill;
            pnlUnattendWrapper.Enabled = false;
            pnlUnattendWrapper.Location = new Point(10, 43);
            pnlUnattendWrapper.Name = "pnlUnattendWrapper";
            pnlUnattendWrapper.Size = new Size(756, 380);
            pnlUnattendWrapper.TabIndex = 1;
            // 
            // chkEnableUnattend
            // 
            chkEnableUnattend.AutoSize = true;
            chkEnableUnattend.Dock = DockStyle.Top;
            chkEnableUnattend.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            chkEnableUnattend.Location = new Point(10, 10);
            chkEnableUnattend.Name = "chkEnableUnattend";
            chkEnableUnattend.Padding = new Padding(0, 0, 0, 10);
            chkEnableUnattend.Size = new Size(756, 33);
            chkEnableUnattend.TabIndex = 0;
            chkEnableUnattend.Text = "Enable Unattended Installation (Inject autounattend.xml into ISO)";
            chkEnableUnattend.UseVisualStyleBackColor = true;
            chkEnableUnattend.CheckedChanged += chkEnableUnattend_CheckedChanged;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(btnNext);
            panelBottom.Controls.Add(lblStatus);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 501);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(784, 60);
            panelBottom.TabIndex = 1;
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnNext.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNext.Location = new Point(620, 5);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(150, 50);
            btnNext.TabIndex = 2;
            btnNext.Text = "Next: Download Payloads";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(10, 10);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(77, 15);
            lblStatus.TabIndex = 1;
            lblStatus.Text = "Status: Ready";
            // 
            // lblBuildInfo
            // 
            lblBuildInfo.BackColor = Color.FromArgb(45, 45, 48);
            lblBuildInfo.Dock = DockStyle.Top;
            lblBuildInfo.ForeColor = Color.White;
            lblBuildInfo.Location = new Point(0, 0);
            lblBuildInfo.Name = "lblBuildInfo";
            lblBuildInfo.Padding = new Padding(10, 0, 0, 0);
            lblBuildInfo.Size = new Size(784, 40);
            lblBuildInfo.TabIndex = 2;
            lblBuildInfo.Text = "Build Info";
            lblBuildInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BuildDetailsControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tabControl1);
            Controls.Add(lblBuildInfo);
            Controls.Add(panelBottom);
            Name = "BuildDetailsControl";
            Size = new Size(784, 561);
            tabControl1.ResumeLayout(false);
            tabBasic.ResumeLayout(false);
            tabBasic.PerformLayout();
            tabAdvanced.ResumeLayout(false);
            flpAdvanced.ResumeLayout(false);
            flpAdvanced.PerformLayout();
            tabApps.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvApps).EndInit();
            tabUnattend.ResumeLayout(false);
            tabUnattend.PerformLayout();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabBasic;
        private System.Windows.Forms.TabPage tabAdvanced;
        private System.Windows.Forms.TabPage tabApps;
        private System.Windows.Forms.TabPage tabUnattend;

        private System.Windows.Forms.CheckBox chkEnableUnattend;
        private System.Windows.Forms.Panel pnlUnattendWrapper;

        // Standard Controls
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblBuildInfo;
        private System.Windows.Forms.ComboBox cmbLanguage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckedListBox clbEditions;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        public System.Windows.Forms.CheckBox chkSolid;
        public System.Windows.Forms.CheckBox chkNetFx;
        public System.Windows.Forms.CheckBox chkCleanup;
        public System.Windows.Forms.CheckBox chkUpdates;
        private System.Windows.Forms.FlowLayoutPanel flpAdvanced;
        public System.Windows.Forms.CheckBox chkAutoStart;
        public System.Windows.Forms.CheckBox chkResetBase;
        public System.Windows.Forms.CheckBox chkStartVirtual;
        public System.Windows.Forms.CheckBox chkwim2swm;
        public System.Windows.Forms.CheckBox chkSkipISO;
        public System.Windows.Forms.CheckBox chkSkipWinRE;
        public System.Windows.Forms.CheckBox chkLCUwinre;
        public System.Windows.Forms.CheckBox chkLCUmsuExpand;
        public System.Windows.Forms.CheckBox chkUpdtBootFiles;
        public System.Windows.Forms.CheckBox chkForceDism;
        public System.Windows.Forms.CheckBox chkRefESD;
        public System.Windows.Forms.CheckBox chkSkipLCUmsu;
        public System.Windows.Forms.CheckBox chkSkipEdge;
        public System.Windows.Forms.CheckBox chkAutoExit;
        public System.Windows.Forms.CheckBox chkDisableUpdatingUpgrade;
        public System.Windows.Forms.CheckBox chkAddDrivers;
        public System.Windows.Forms.CheckBox chkSkipApps;
        public System.Windows.Forms.CheckBox chkStubAppsFull;
        private System.Windows.Forms.DataGridView dgvApps;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblStatus;
        private CheckBox chkExportHostDrivers;
        private ComboBox cmbExportDriverTarget;
    }
}