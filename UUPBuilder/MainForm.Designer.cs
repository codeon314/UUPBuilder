// Relative Path: MainForm.Designer.cs
namespace UUPBuilder
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            panelGlobalTop = new Panel();
            btnBack = new Button();
            panelContainer = new Panel();
            pnlStep1_BuildList = new Panel();
            dgvBuilds = new DataGridView();
            panelBottom = new Panel();
            lblProxyStatus = new Label();
            btnNextToDetails = new Button();
            lblStatus = new Label();
            panelTop = new Panel();
            chkUseProxies = new CheckBox();
            btnSyncDb = new Button();
            chkUseLocalApi = new CheckBox();
            btnFetch = new Button();
            cmbRing = new ComboBox();
            lblRing = new Label();
            cmbArch = new ComboBox();
            lblArch = new Label();
            pnlStep2_BuildDetails = new Panel();
            pnlStep3_Download = new Panel();
            pnlStep4_BuildViewer = new Panel();
            panelGlobalTop.SuspendLayout();
            panelContainer.SuspendLayout();
            pnlStep1_BuildList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBuilds).BeginInit();
            panelBottom.SuspendLayout();
            panelTop.SuspendLayout();
            SuspendLayout();
            // 
            // panelGlobalTop
            // 
            panelGlobalTop.BackColor = Color.FromArgb(45, 45, 48);
            panelGlobalTop.Controls.Add(btnBack);
            panelGlobalTop.Dock = DockStyle.Top;
            panelGlobalTop.Location = new Point(0, 0);
            panelGlobalTop.Name = "panelGlobalTop";
            panelGlobalTop.Size = new Size(984, 40);
            panelGlobalTop.TabIndex = 0;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(10, 8);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(75, 25);
            btnBack.TabIndex = 0;
            btnBack.Text = "<- Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Visible = false;
            btnBack.Click += btnBack_Click;
            // 
            // panelContainer
            // 
            panelContainer.Controls.Add(pnlStep1_BuildList);
            panelContainer.Controls.Add(pnlStep2_BuildDetails);
            panelContainer.Controls.Add(pnlStep3_Download);
            panelContainer.Controls.Add(pnlStep4_BuildViewer);
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 40);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(984, 521);
            panelContainer.TabIndex = 1;
            // 
            // pnlStep1_BuildList
            // 
            pnlStep1_BuildList.Controls.Add(dgvBuilds);
            pnlStep1_BuildList.Controls.Add(panelBottom);
            pnlStep1_BuildList.Controls.Add(panelTop);
            pnlStep1_BuildList.Dock = DockStyle.Fill;
            pnlStep1_BuildList.Location = new Point(0, 0);
            pnlStep1_BuildList.Name = "pnlStep1_BuildList";
            pnlStep1_BuildList.Size = new Size(984, 521);
            pnlStep1_BuildList.TabIndex = 0;
            // 
            // dgvBuilds
            // 
            dgvBuilds.AllowUserToAddRows = false;
            dgvBuilds.AllowUserToDeleteRows = false;
            dgvBuilds.AllowUserToResizeRows = false;
            dgvBuilds.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBuilds.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBuilds.Dock = DockStyle.Fill;
            dgvBuilds.Location = new Point(0, 60);
            dgvBuilds.MultiSelect = false;
            dgvBuilds.Name = "dgvBuilds";
            dgvBuilds.ReadOnly = true;
            dgvBuilds.RowHeadersVisible = false;
            dgvBuilds.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBuilds.Size = new Size(984, 401);
            dgvBuilds.TabIndex = 1;
            dgvBuilds.CellDoubleClick += dgvBuilds_CellDoubleClick;
            dgvBuilds.ColumnHeaderMouseClick += dgvBuilds_ColumnHeaderMouseClick;
            dgvBuilds.SelectionChanged += dgvBuilds_SelectionChanged;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(lblProxyStatus);
            panelBottom.Controls.Add(btnNextToDetails);
            panelBottom.Controls.Add(lblStatus);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 461);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(984, 60);
            panelBottom.TabIndex = 2;
            // 
            // lblProxyStatus
            // 
            lblProxyStatus.AutoSize = true;
            lblProxyStatus.ForeColor = Color.DimGray;
            lblProxyStatus.Location = new Point(10, 35);
            lblProxyStatus.Name = "lblProxyStatus";
            lblProxyStatus.Size = new Size(74, 15);
            lblProxyStatus.TabIndex = 4;
            lblProxyStatus.Text = "Proxy Status:";
            // 
            // btnNextToDetails
            // 
            btnNextToDetails.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnNextToDetails.Enabled = false;
            btnNextToDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnNextToDetails.Location = new Point(850, 10);
            btnNextToDetails.Name = "btnNextToDetails";
            btnNextToDetails.Size = new Size(120, 40);
            btnNextToDetails.TabIndex = 3;
            btnNextToDetails.Text = "Configure Build";
            btnNextToDetails.UseVisualStyleBackColor = true;
            btnNextToDetails.Click += btnNextToDetails_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(10, 10);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(121, 15);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status: Ready to fetch";
            // 
            // panelTop
            // 
            panelTop.Controls.Add(chkUseProxies);
            panelTop.Controls.Add(btnSyncDb);
            panelTop.Controls.Add(chkUseLocalApi);
            panelTop.Controls.Add(btnFetch);
            panelTop.Controls.Add(cmbRing);
            panelTop.Controls.Add(lblRing);
            panelTop.Controls.Add(cmbArch);
            panelTop.Controls.Add(lblArch);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(984, 60);
            panelTop.TabIndex = 0;
            // 
            // chkUseProxies
            // 
            chkUseProxies.AutoSize = true;
            chkUseProxies.Location = new Point(862, 22);
            chkUseProxies.Name = "chkUseProxies";
            chkUseProxies.Size = new Size(85, 19);
            chkUseProxies.TabIndex = 7;
            chkUseProxies.Text = "Use Proxies";
            chkUseProxies.UseVisualStyleBackColor = true;
            chkUseProxies.CheckedChanged += chkUseProxies_CheckedChanged;
            // 
            // btnSyncDb
            // 
            btnSyncDb.Location = new Point(470, 18);
            btnSyncDb.Name = "btnSyncDb";
            btnSyncDb.Size = new Size(100, 25);
            btnSyncDb.TabIndex = 6;
            btnSyncDb.Text = "Sync Local DB";
            btnSyncDb.UseVisualStyleBackColor = true;
            btnSyncDb.Click += btnSyncDb_Click;
            // 
            // chkUseLocalApi
            // 
            chkUseLocalApi.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            chkUseLocalApi.AutoSize = true;
            chkUseLocalApi.Checked = true;
            chkUseLocalApi.CheckState = CheckState.Checked;
            chkUseLocalApi.Location = new Point(759, 22);
            chkUseLocalApi.Name = "chkUseLocalApi";
            chkUseLocalApi.Size = new Size(97, 19);
            chkUseLocalApi.TabIndex = 5;
            chkUseLocalApi.Text = "Use Local API";
            chkUseLocalApi.UseVisualStyleBackColor = true;
            chkUseLocalApi.CheckedChanged += chkUseLocalApi_CheckedChanged;
            // 
            // btnFetch
            // 
            btnFetch.Location = new Point(360, 18);
            btnFetch.Name = "btnFetch";
            btnFetch.Size = new Size(100, 25);
            btnFetch.TabIndex = 4;
            btnFetch.Text = "Update Database";
            btnFetch.UseVisualStyleBackColor = true;
            btnFetch.Click += btnFetch_Click;
            // 
            // cmbRing
            // 
            cmbRing.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRing.FormattingEnabled = true;
            cmbRing.Items.AddRange(new object[] { "All", "Retail", "Release Preview", "Beta", "Dev", "Canary" });
            cmbRing.Location = new Point(220, 19);
            cmbRing.Name = "cmbRing";
            cmbRing.Size = new Size(120, 23);
            cmbRing.TabIndex = 3;
            cmbRing.SelectedIndexChanged += cmbRing_SelectedIndexChanged;
            // 
            // lblRing
            // 
            lblRing.AutoSize = true;
            lblRing.Location = new Point(180, 23);
            lblRing.Name = "lblRing";
            lblRing.Size = new Size(34, 15);
            lblRing.TabIndex = 2;
            lblRing.Text = "Ring:";
            // 
            // cmbArch
            // 
            cmbArch.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbArch.FormattingEnabled = true;
            cmbArch.Items.AddRange(new object[] { "all", "x64", "arm64", "x86" });
            cmbArch.Location = new Point(50, 19);
            cmbArch.Name = "cmbArch";
            cmbArch.Size = new Size(110, 23);
            cmbArch.TabIndex = 1;
            cmbArch.SelectedIndexChanged += cmbArch_SelectedIndexChanged;
            // 
            // lblArch
            // 
            lblArch.AutoSize = true;
            lblArch.Location = new Point(10, 23);
            lblArch.Name = "lblArch";
            lblArch.Size = new Size(35, 15);
            lblArch.TabIndex = 0;
            lblArch.Text = "Arch:";
            // 
            // pnlStep2_BuildDetails
            // 
            pnlStep2_BuildDetails.BackColor = SystemColors.Control;
            pnlStep2_BuildDetails.Dock = DockStyle.Fill;
            pnlStep2_BuildDetails.Location = new Point(0, 0);
            pnlStep2_BuildDetails.Name = "pnlStep2_BuildDetails";
            pnlStep2_BuildDetails.Size = new Size(984, 521);
            pnlStep2_BuildDetails.TabIndex = 1;
            pnlStep2_BuildDetails.Visible = false;
            // 
            // pnlStep3_Download
            // 
            pnlStep3_Download.BackColor = SystemColors.Control;
            pnlStep3_Download.Dock = DockStyle.Fill;
            pnlStep3_Download.Location = new Point(0, 0);
            pnlStep3_Download.Name = "pnlStep3_Download";
            pnlStep3_Download.Size = new Size(984, 521);
            pnlStep3_Download.TabIndex = 2;
            pnlStep3_Download.Visible = false;
            // 
            // pnlStep4_BuildViewer
            // 
            pnlStep4_BuildViewer.BackColor = SystemColors.Control;
            pnlStep4_BuildViewer.Dock = DockStyle.Fill;
            pnlStep4_BuildViewer.Location = new Point(0, 0);
            pnlStep4_BuildViewer.Name = "pnlStep4_BuildViewer";
            pnlStep4_BuildViewer.Size = new Size(984, 521);
            pnlStep4_BuildViewer.TabIndex = 3;
            pnlStep4_BuildViewer.Visible = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(panelContainer);
            Controls.Add(panelGlobalTop);
            DoubleBuffered = true;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(800, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UUP GUI Builder";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            panelGlobalTop.ResumeLayout(false);
            panelContainer.ResumeLayout(false);
            pnlStep1_BuildList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBuilds).EndInit();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelGlobalTop;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel panelContainer;

        private System.Windows.Forms.Panel pnlStep1_BuildList;
        private System.Windows.Forms.Panel pnlStep2_BuildDetails;
        private System.Windows.Forms.Panel pnlStep3_Download;
        private System.Windows.Forms.Panel pnlStep4_BuildViewer;

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.ComboBox cmbArch;
        private System.Windows.Forms.Label lblArch;
        private System.Windows.Forms.ComboBox cmbRing;
        private System.Windows.Forms.Label lblRing;
        private System.Windows.Forms.Button btnFetch;
        private System.Windows.Forms.DataGridView dgvBuilds;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnNextToDetails;
        private System.Windows.Forms.Label lblProxyStatus;
        private System.Windows.Forms.CheckBox chkUseLocalApi;
        private System.Windows.Forms.Button btnSyncDb;
        private CheckBox chkUseProxies;
    }
}