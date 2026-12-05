// Relative Path: MainForm.cs
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;
using System.Drawing;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.InteropServices;

namespace UUPBuilder
{
    public partial class MainForm : Form
    {
        private BuildDetailsControl buildDetailsControl;
        private DownloadControl downloadControl;
        private BuildViewerControl buildViewerControl;

        private List<BuildInfo> fullDatabase = new List<BuildInfo>();
        private BindingList<BuildInfo> displayList = new BindingList<BuildInfo>();

        private BuildInfo? selectedBuild = null;

        private DataGridViewColumn? sortedColumn = null;
        private SortOrder sortOrder = SortOrder.None;

        // Tracks the current step in the wizard flow
        private int currentStep = 1;
        private byte[]? pendingUnattendXml = null; // Holds the XML payload during the download phase
        private bool pendingExportDrivers = false;
        private string pendingExportTarget = "ALL";
        private bool isInitializing = true;

        public MainForm()
        {
            InitializeComponent();
        }

        


        private void UpdateProxyStatus(string status)
        {
            if (this.IsHandleCreated)
            {
                this.Invoke((MethodInvoker)(() => lblProxyStatus.Text = $"Proxy Status: {status}"));
            }
        }

        private void UpdateApiStatusLabel()
        {
            if (GlobalConfig.UseLocalApi)
            {
                lblProxyStatus.Text = "Proxy Status: Using Local API (Direct Connection).";
            }
            else if (GlobalConfig.UseProxies)
            {
                lblProxyStatus.Text = "Proxy Status: Using Remote API (Proxies will be used).";
            }
            else
            {
                lblProxyStatus.Text = "Proxy Status: Using Remote API (Direct Connection).";
            }
        }

        private async void MainForm_Load(object sender, EventArgs e)
        {
            isInitializing = true;
            GlobalConfig.Load();
            cmbArch.SelectedIndex = 1;
            cmbRing.SelectedIndex = 5;
            chkUseLocalApi.Checked = GlobalConfig.UseLocalApi;
            chkUseProxies.Checked = GlobalConfig.UseProxies;
            chkUseProxies.Visible = !GlobalConfig.UseLocalApi;
            btnSyncDb.Visible = GlobalConfig.UseLocalApi;
            isInitializing = false;

            SetupDataGridView();

            if (GlobalConfig.UseLocalApi)
            {
                try
                {
                    lblProxyStatus.Text = "Proxy Status: Starting Local API Server...";
                    LocalApiManager.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to start local API: {ex.Message}\n\nFalling back to remote API.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    chkUseLocalApi.Checked = false;
                }
            }

            UpdateApiStatusLabel();

            buildDetailsControl = new BuildDetailsControl();
            buildDetailsControl.Dock = DockStyle.Fill;
            buildDetailsControl.ProxyStatusUpdated += UpdateProxyStatus;
            buildDetailsControl.ProceedToDownload += (filesToDownload, unattendXml, exportDrivers, exportTarget) =>
            {
                // Store the payloads and settings in memory
                pendingUnattendXml = unattendXml;
                pendingExportDrivers = exportDrivers;
                pendingExportTarget = exportTarget;

                NavigateToStep(3);

                string uupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UUPs");
                if (!Directory.Exists(uupDir)) Directory.CreateDirectory(uupDir);

                buildDetailsControl.GenerateConfigs();

                downloadControl.StartDownloadAsync(filesToDownload, uupDir);
            };
            pnlStep2_BuildDetails.Controls.Add(buildDetailsControl);

            downloadControl = new DownloadControl();
            downloadControl.Dock = DockStyle.Fill;
            downloadControl.DownloadFinished += () =>
            {
                NavigateToStep(4);

                // Pass the XML payload and driver settings to the Build Viewer
                buildViewerControl.StartBuildAsync(pendingUnattendXml, pendingExportDrivers, pendingExportTarget);
            };
            pnlStep3_Download.Controls.Add(downloadControl);

            buildViewerControl = new BuildViewerControl();
            buildViewerControl.Dock = DockStyle.Fill;
            buildViewerControl.ReturnToMain += () =>
            {
                // ISO is done, user clicked finish. Return to step 1.
                NavigateToStep(1);
            };
            pnlStep4_BuildViewer.Controls.Add(buildViewerControl);

            // Check if we need to run the scraper
            await CheckAndRunScraperAsync();

            // Load the database into the UI
            LoadDatabase();

            // Ensure we start on Step 1
            NavigateToStep(1);
        }

        private void SetupDataGridView()
        {
            dgvBuilds.AutoGenerateColumns = false;
            dgvBuilds.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Title", HeaderText = "Build Title", Name = "Title", FillWeight = 40 });
            dgvBuilds.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "BuildNumber", HeaderText = "Build Number", Name = "BuildNumber", FillWeight = 15 });
            dgvBuilds.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Branch", HeaderText = "Branch", Name = "Branch", FillWeight = 15 });
            dgvBuilds.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Ring", HeaderText = "Ring", Name = "Ring", FillWeight = 15 });
            dgvBuilds.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Architecture", HeaderText = "Arch", Name = "Architecture", FillWeight = 10 });
            dgvBuilds.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DateAdded", HeaderText = "Date Added", Name = "DateAdded", FillWeight = 20 });

            dgvBuilds.EnableHeadersVisualStyles = false;
            dgvBuilds.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 45, 48);
            dgvBuilds.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBuilds.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(60, 60, 63);

            dgvBuilds.DataSource = displayList;
        }

        private async Task CheckAndRunScraperAsync()
        {
            bool needsScan = false;

            if (!File.Exists(UupScraper.DbFilePath))
            {
                needsScan = true;
            }
            else if (File.Exists(UupScraper.StateFilePath))
            {
                try
                {
                    string stateJson = await File.ReadAllTextAsync(UupScraper.StateFilePath);
                    var state = JsonSerializer.Deserialize<ScraperState>(stateJson);
                    if (state != null && (DateTime.Now - state.LastScanDate).TotalDays >= 30)
                    {
                        needsScan = true;
                    }
                }
                catch
                {
                    needsScan = true;
                }
            }
            else
            {
                needsScan = true;
            }

            if (needsScan)
            {
                await RunScraperAsync();
            }
        }

        private async Task RunScraperAsync()
        {
            btnFetch.Enabled = false;
            cmbArch.Enabled = false;
            cmbRing.Enabled = false;
            btnNextToDetails.Enabled = false;

            try
            {
                var progress = new Progress<string>(status =>
                {
                    lblStatus.Text = $"Scraper Status: {status}";
                });

                await UupScraper.RunScraperAsync(progress);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Scraper failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Scraper Status: Failed.";
            }
            finally
            {
                btnFetch.Enabled = true;
                cmbArch.Enabled = true;
                cmbRing.Enabled = true;
                LoadDatabase(); // Reload the UI with the new data
            }
        }

        private void LoadDatabase()
        {
            if (File.Exists(UupScraper.DbFilePath))
            {
                try
                {
                    string json = File.ReadAllText(UupScraper.DbFilePath);
                    fullDatabase = JsonSerializer.Deserialize<List<BuildInfo>>(json) ?? new List<BuildInfo>();
                    ApplyFilters();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to load database: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                lblStatus.Text = "Status: Database not found. Please update database.";
            }
        }

        private void ApplyFilters()
        {
            string archFilter = cmbArch.SelectedItem?.ToString() ?? "all";
            string ringFilter = cmbRing.SelectedItem?.ToString() ?? "All";

            var filtered = fullDatabase.AsEnumerable();

            if (archFilter != "all")
            {
                filtered = filtered.Where(b => b.Architecture.Equals(archFilter, StringComparison.OrdinalIgnoreCase));
            }

            if (ringFilter != "All")
            {
                filtered = filtered.Where(b => b.Ring.Contains(ringFilter, StringComparison.OrdinalIgnoreCase));
            }

            displayList.Clear();
            foreach (var item in filtered)
            {
                displayList.Add(item);
            }

            lblStatus.Text = $"Status: Displaying {displayList.Count} builds (Total in DB: {fullDatabase.Count}).";
        }

        private void cmbArch_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private void cmbRing_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        private async void btnFetch_Click(object sender, EventArgs e)
        {
            await RunScraperAsync();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            LocalApiManager.Stop();
        }

        private void chkUseLocalApi_CheckedChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;

            GlobalConfig.UseLocalApi = chkUseLocalApi.Checked;
            btnSyncDb.Visible = GlobalConfig.UseLocalApi;
            chkUseProxies.Visible = !GlobalConfig.UseLocalApi;

            if (GlobalConfig.UseLocalApi)
            {
                try
                {
                    lblProxyStatus.Text = "Proxy Status: Starting Local API Server...";
                    LocalApiManager.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to start local API: {ex.Message}\n\nFalling back to remote API.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    chkUseLocalApi.Checked = false;
                    return;
                }
            }
            else
            {
                LocalApiManager.Stop();
            }

            UpdateApiStatusLabel();
        }

        private void chkUseProxies_CheckedChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;

            GlobalConfig.UseProxies = chkUseProxies.Checked;
            UpdateApiStatusLabel();
        }

        private void btnSyncDb_Click(object sender, EventArgs e)
        {
            MessageBox.Show("The Sync Local DB feature is no longer needed for the main list, as the Scraper now builds the local database directly from the website.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dgvBuilds_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBuilds.SelectedRows.Count > 0)
            {
                selectedBuild = dgvBuilds.SelectedRows[0].DataBoundItem as BuildInfo;
                btnNextToDetails.Enabled = selectedBuild != null;
            }
            else
            {
                selectedBuild = null;
                btnNextToDetails.Enabled = false;
            }
        }

        private void btnNextToDetails_Click(object sender, EventArgs e)
        {
            OpenBuildDetails();
        }

        private void dgvBuilds_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                OpenBuildDetails();
            }
        }

        private void OpenBuildDetails()
        {
            if (selectedBuild == null) return;

            // Load the selected build into the UserControl
            buildDetailsControl.LoadBuild(selectedBuild);

            NavigateToStep(2);
        }

        // ==========================================
        // UI Navigation Logic
        // ==========================================
        private void btnBack_Click(object sender, EventArgs e)
        {
            if (currentStep == 2)
            {
                // Cancel details, go back to list
                NavigateToStep(1);
            }
            else if (currentStep == 3)
            {
                // Cancel download logic
                downloadControl.CancelDownload();
                NavigateToStep(2);
            }
            else if (currentStep == 4)
            {
                // Cancel the running command prompt and child processes
                buildViewerControl.CancelBuild();

                // As requested: Skip Step 3 and go back to Step 2
                NavigateToStep(2);
            }
        }

        private void NavigateToStep(int step)
        {
            currentStep = step;

            // Hide all panels
            pnlStep1_BuildList.Visible = false;
            pnlStep2_BuildDetails.Visible = false;
            pnlStep3_Download.Visible = false;
            pnlStep4_BuildViewer.Visible = false;

            // Manage Back Button visibility
            btnBack.Visible = (step > 1);

            // Show target panel
            switch (step)
            {
                case 1:
                    pnlStep1_BuildList.Visible = true;
                    this.Text = "UUP GUI Builder - Select Build";
                    UpdateApiStatusLabel();
                    break;
                case 2:
                    pnlStep2_BuildDetails.Visible = true;
                    this.Text = $"Configure Build: {selectedBuild?.Title}";
                    break;
                case 3:
                    pnlStep3_Download.Visible = true;
                    this.Text = "Downloading Payloads...";
                    break;
                case 4:
                    pnlStep4_BuildViewer.Visible = true;
                    this.Text = "Building ISO...";
                    break;
            }
        }

        public class VersionComparer : IComparer<string?>
        {
            public int Compare(string? x, string? y)
            {
                if (Version.TryParse(x, out var versionX) && Version.TryParse(y, out var versionY))
                    return versionX.CompareTo(versionY);
                return string.Compare(x, y);
            }
        }

        private void dgvBuilds_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            var newSortedColumn = dgvBuilds.Columns[e.ColumnIndex];

            if (sortedColumn == newSortedColumn)
                sortOrder = (sortOrder == SortOrder.Ascending) ? SortOrder.Descending : SortOrder.Ascending;
            else
            {
                sortOrder = SortOrder.Ascending;
                if (sortedColumn != null) sortedColumn.HeaderCell.SortGlyphDirection = SortOrder.None;
            }

            sortedColumn = newSortedColumn;
            sortedColumn.HeaderCell.SortGlyphDirection = sortOrder;

            IEnumerable<BuildInfo> sortedList = displayList.ToList();
            var versionComparer = new VersionComparer();

            switch (newSortedColumn.Name)
            {
                case "Title": sortedList = (sortOrder == SortOrder.Ascending) ? sortedList.OrderBy(b => b.Title) : sortedList.OrderByDescending(b => b.Title); break;
                case "BuildNumber": sortedList = (sortOrder == SortOrder.Ascending) ? sortedList.OrderBy(b => b.BuildNumber, versionComparer) : sortedList.OrderByDescending(b => b.BuildNumber, versionComparer); break;
                case "Branch": sortedList = (sortOrder == SortOrder.Ascending) ? sortedList.OrderBy(b => b.Branch) : sortedList.OrderByDescending(b => b.Branch); break;
                case "Ring": sortedList = (sortOrder == SortOrder.Ascending) ? sortedList.OrderBy(b => b.Ring) : sortedList.OrderByDescending(b => b.Ring); break;
                case "Architecture": sortedList = (sortOrder == SortOrder.Ascending) ? sortedList.OrderBy(b => b.Architecture) : sortedList.OrderByDescending(b => b.Architecture); break;
                case "DateAdded": sortedList = (sortOrder == SortOrder.Ascending) ? sortedList.OrderBy(b => b.DateAdded) : sortedList.OrderByDescending(b => b.DateAdded); break;
                default: return;
            }

            displayList.Clear();
            foreach (var item in sortedList) displayList.Add(item);
        }
    }
}