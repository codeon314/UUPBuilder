// Relative Path: BuildDetailsControl.cs
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UUPBuilder
{
    public partial class BuildDetailsControl : UserControl
    {
        private BuildInfo? buildData;
        private Dictionary<string, string> availableLangs = new Dictionary<string, string>();
        private Dictionary<string, string> availableEditions = new Dictionary<string, string>();
        private BindingList<AppModel> appsList = new BindingList<AppModel>();

        private string currentApiBaseUrl = GlobalConfig.ApiBaseUrl;
        private bool forceRemoteApi = false;

        private string GetApiBaseUrl()
        {
            return forceRemoteApi ? "https://api.uupdump.net" : GlobalConfig.ApiBaseUrl;
        }

        // Host the new Unattend Settings Control
        private UnattendSettingsControl unattendSettingsControl;

        public event Action<string>? ProxyStatusUpdated;
        // UPDATED: Added exportDrivers (bool) and exportTarget (string) to the event signature
        public event Action<List<UupFile>, byte[]?, bool, string>? ProceedToDownload;

        public BuildDetailsControl()
        {
            InitializeComponent();
            PopulateAppsList();

            // Initialize and inject the new Unattend control into the wrapper
            unattendSettingsControl = new UnattendSettingsControl();
            unattendSettingsControl.Dock = DockStyle.Fill;
            pnlUnattendWrapper.Controls.Add(unattendSettingsControl);

            pnlUnattendWrapper.Visible = chkEnableUnattend.Checked;
            pnlUnattendWrapper.Enabled = chkEnableUnattend.Checked;

            // Setup Driver Export UI Logic
            if (cmbExportDriverTarget.Items.Count == 0)
            {
                cmbExportDriverTarget.Items.AddRange(new object[] { "ALL", "OS", "WinPE" });
            }
            cmbExportDriverTarget.SelectedIndex = 0;

            chkAddDrivers.CheckedChanged += (s, e) =>
            {
                chkExportHostDrivers.Enabled = chkAddDrivers.Checked;
                cmbExportDriverTarget.Enabled = chkAddDrivers.Checked && chkExportHostDrivers.Checked;
            };

            chkExportHostDrivers.CheckedChanged += (s, e) =>
            {
                cmbExportDriverTarget.Enabled = chkExportHostDrivers.Checked;
            };
        }

        private void chkEnableUnattend_CheckedChanged(object sender, EventArgs e)
        {
            pnlUnattendWrapper.Visible = chkEnableUnattend.Checked;
            pnlUnattendWrapper.Enabled = chkEnableUnattend.Checked;
        }

        public async void LoadBuild(BuildInfo build)
        {
            buildData = build;
            forceRemoteApi = false;
            currentApiBaseUrl = GlobalConfig.ApiBaseUrl;
            lblBuildInfo.Text = $"Build: {build.BuildNumber} | Arch: {build.Architecture} | Channel: {build.Title}";

            btnNext.Enabled = true;
            tabControl1.Enabled = true;
            clbEditions.Items.Clear();

            await FetchLanguagesAsync();
        }

        private void UpdateProxyStatus(string status)
        {
            ProxyStatusUpdated?.Invoke(status);
        }

        private void PopulateAppsList()
        {
            string[] defaultApps = {
                "Microsoft.WindowsStore_8wekyb3d8bbwe", "Microsoft.StorePurchaseApp_8wekyb3d8bbwe",
                "Microsoft.SecHealthUI_8wekyb3d8bbwe", "Microsoft.DesktopAppInstaller_8wekyb3d8bbwe",
                "Microsoft.Windows.Photos_8wekyb3d8bbwe", "Microsoft.WindowsCamera_8wekyb3d8bbwe",
                "Microsoft.WindowsNotepad_8wekyb3d8bbwe", "Microsoft.Paint_8wekyb3d8bbwe",
                "Microsoft.WindowsTerminal_8wekyb3d8bbwe", "MicrosoftWindows.Client.WebExperience_cw5n1h2txyewy",
                "Microsoft.WindowsAlarms_8wekyb3d8bbwe", "Microsoft.WindowsCalculator_8wekyb3d8bbwe",
                "Microsoft.WindowsMaps_8wekyb3d8bbwe", "Microsoft.MicrosoftStickyNotes_8wekyb3d8bbwe",
                "Microsoft.ScreenSketch_8wekyb3d8bbwe", "microsoft.windowscommunicationsapps_8wekyb3d8bbwe",
                "Microsoft.People_8wekyb3d8bbwe", "Microsoft.BingNews_8wekyb3d8bbwe",
                "Microsoft.BingWeather_8wekyb3d8bbwe", "Microsoft.MicrosoftSolitaireCollection_8wekyb3d8bbwe",
                "Microsoft.MicrosoftOfficeHub_8wekyb3d8bbwe", "Microsoft.WindowsFeedbackHub_8wekyb3d8bbwe",
                "Microsoft.GetHelp_8wekyb3d8bbwe", "Microsoft.Getstarted_8wekyb3d8bbwe",
                "Microsoft.Todos_8wekyb3d8bbwe", "Microsoft.XboxSpeechToTextOverlay_8wekyb3d8bbwe",
                "Microsoft.XboxGameOverlay_8wekyb3d8bbwe", "Microsoft.XboxIdentityProvider_8wekyb3d8bbwe",
                "Microsoft.PowerAutomateDesktop_8wekyb3d8bbwe", "Microsoft.549981C3F5F10_8wekyb3d8bbwe",
                "MicrosoftCorporationII.QuickAssist_8wekyb3d8bbwe", "MicrosoftCorporationII.MicrosoftFamily_8wekyb3d8bbwe",
                "Clipchamp.Clipchamp_yxz26nhyzhsrt", "Microsoft.OutlookForWindows_8wekyb3d8bbwe",
                "MicrosoftTeams_8wekyb3d8bbwe", "Microsoft.Windows.DevHome_8wekyb3d8bbwe",
                "Microsoft.BingSearch_8wekyb3d8bbwe", "Microsoft.ApplicationCompatibilityEnhancements_8wekyb3d8bbwe",
                "MicrosoftWindows.CrossDevice_cw5n1h2txyewy", "MSTeams_8wekyb3d8bbwe",
                "Microsoft.MicrosoftPCManager_8wekyb3d8bbwe", "Microsoft.StartExperiencesApp_8wekyb3d8bbwe",
                "Microsoft.WidgetsPlatformRuntime_8wekyb3d8bbwe", "Microsoft.ZuneMusic_8wekyb3d8bbwe",
                "Microsoft.ZuneVideo_8wekyb3d8bbwe", "Microsoft.YourPhone_8wekyb3d8bbwe",
                "Microsoft.WindowsSoundRecorder_8wekyb3d8bbwe", "Microsoft.GamingApp_8wekyb3d8bbwe",
                "Microsoft.XboxGamingOverlay_8wekyb3d8bbwe", "Microsoft.Xbox.TCUI_8wekyb3d8bbwe",
                "Microsoft.WebMediaExtensions_8wekyb3d8bbwe", "Microsoft.RawImageExtension_8wekyb3d8bbwe",
                "Microsoft.HEIFImageExtension_8wekyb3d8bbwe", "Microsoft.HEVCVideoExtension_8wekyb3d8bbwe",
                "Microsoft.VP9VideoExtensions_8wekyb3d8bbwe", "Microsoft.WebpImageExtension_8wekyb3d8bbwe",
                "Microsoft.DolbyAudioExtensions_8wekyb3d8bbwe", "Microsoft.AVCEncoderVideoExtension_8wekyb3d8bbwe",
                "Microsoft.MPEG2VideoExtension_8wekyb3d8bbwe", "Microsoft.AV1VideoExtension_8wekyb3d8bbwe"
            };

            appsList.Clear();
            foreach (var app in defaultApps)
            {
                bool include = app.Contains("WindowsStore") || app.Contains("StorePurchaseApp") ||
                               app.Contains("SecHealthUI") || app.Contains("DesktopAppInstaller");
                appsList.Add(new AppModel { Include = include, PackageName = app });
            }

            dgvApps.AutoGenerateColumns = false;
            if (dgvApps.Columns.Count == 0)
            {
                dgvApps.Columns.Add(new DataGridViewCheckBoxColumn { DataPropertyName = "Include", HeaderText = "Include", Width = 60 });
                dgvApps.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "PackageName", HeaderText = "Package Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            }
            dgvApps.DataSource = appsList;
        }

        private async Task FetchLanguagesAsync()
        {
            if (buildData == null) return;

            try
            {
                lblStatus.Text = "Fetching languages...";
                string url = $"{GetApiBaseUrl()}/listlangs.php?id={buildData.Id}";

                using var client = await ProxyManager.GetWorkingClientAsync(UpdateProxyStatus, forceRemoteApi);
                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var json = await System.Text.Json.JsonSerializer.DeserializeAsync<LangResponse>(await response.Content.ReadAsStreamAsync());

                if (json?.Response?.LangFancyNames != null && json.Response.LangFancyNames.Count > 0)
                {
                    availableLangs = json.Response.LangFancyNames;
                    cmbLanguage.DataSource = new BindingSource(availableLangs, null);
                    cmbLanguage.DisplayMember = "Value";
                    cmbLanguage.ValueMember = "Key";

                    if (availableLangs.ContainsKey("en-us"))
                        cmbLanguage.SelectedValue = "en-us";
                }
                else
                {
                    if (!forceRemoteApi && GlobalConfig.UseLocalApi)
                    {
                        lblStatus.Text = "Local packs missing. Falling back to remote API...";
                        forceRemoteApi = true;
                        currentApiBaseUrl = "https://api.uupdump.net";
                        await FetchLanguagesAsync();
                        return;
                    }
                    else
                    {
                        MessageBox.Show("No languages found for this build. It might be a cumulative update or an incomplete sync.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        lblStatus.Text = "Ready.";
                    }
                }
            }
            catch (Exception ex)
            {
                if (!forceRemoteApi && GlobalConfig.UseLocalApi)
                {
                    lblStatus.Text = "Local API failed. Falling back to remote API...";
                    forceRemoteApi = true;
                    currentApiBaseUrl = "https://api.uupdump.net";
                    await FetchLanguagesAsync();
                    return;
                }
                MessageBox.Show("Failed to fetch languages: " + ex.Message);
                lblStatus.Text = "Error.";
            }
        }

        private async void cmbLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbLanguage.SelectedValue is string lang)
            {
                await FetchEditionsAsync(lang);
                lblStatus.Text = "Ready.";
            }
        }

        private async Task FetchEditionsAsync(string lang)
        {
            if (buildData == null) return;
            try
            {
                lblStatus.Text = "Fetching editions...";
                clbEditions.Items.Clear();
                string url = $"{GetApiBaseUrl()}/listeditions.php?id={buildData.Id}&lang={lang}";

                using var client = await ProxyManager.GetWorkingClientAsync(UpdateProxyStatus, forceRemoteApi);
                var response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                var json = await System.Text.Json.JsonSerializer.DeserializeAsync<EditionResponse>(await response.Content.ReadAsStreamAsync());

                if (json?.Response?.EditionFancyNames != null && json.Response.EditionFancyNames.Count > 0)
                {
                    availableEditions = json.Response.EditionFancyNames;
                    foreach (var edition in availableEditions)
                    {
                        bool check = edition.Key.Equals("Professional", StringComparison.OrdinalIgnoreCase);
                        clbEditions.Items.Add(new KeyValuePair<string, string>(edition.Key, edition.Value), check);
                    }
                    clbEditions.DisplayMember = "Value";
                    clbEditions.ValueMember = "Key";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to fetch editions: " + ex.Message);
            }
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            byte[]? unattendPayload = null;
            if (chkEnableUnattend.Checked)
            {
                unattendPayload = unattendSettingsControl.GeneratePayload();
                if (unattendPayload == null) return; // Validation failed, stop here.
            }

            // Handle Driver Folders Creation and Validation
            if (chkAddDrivers.Checked)
            {
                string driversDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Drivers");
                string allDir = Path.Combine(driversDir, "ALL");
                string osDir = Path.Combine(driversDir, "OS");
                string peDir = Path.Combine(driversDir, "WinPE");

                Directory.CreateDirectory(allDir);
                Directory.CreateDirectory(osDir);
                Directory.CreateDirectory(peDir);

                if (!chkExportHostDrivers.Checked)
                {
                    bool hasFiles = Directory.EnumerateFileSystemEntries(allDir).Any() ||
                                    Directory.EnumerateFileSystemEntries(osDir).Any() ||
                                    Directory.EnumerateFileSystemEntries(peDir).Any();

                    if (!hasFiles)
                    {
                        MessageBox.Show("You have enabled 'AddDrivers' but the Drivers folders (ALL, OS, WinPE) are currently empty.\n\nPlease place your driver files into the appropriate folders before the ISO build begins.", "Drivers Folder Empty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }

            string lang = cmbLanguage.SelectedValue?.ToString() ?? "";
            btnNext.Enabled = false;
            tabControl1.Enabled = false;

            try
            {
                lblStatus.Text = "Fetching OS payload URLs...";
                string selectedEdition = "";
                if (clbEditions.CheckedItems.Count > 0)
                {
                    var firstChecked = (KeyValuePair<string, string>)clbEditions.CheckedItems[0];
                    selectedEdition = firstChecked.Key;
                }

                var osFiles = await FetchPayloadUrlsAsync(lang, selectedEdition);

                List<UupFile> appFiles = new List<UupFile>();

                // OPTIMIZATION: Skip fetching apps entirely if SkipApps is checked
                if (!chkSkipApps.Checked)
                {
                    if (!GlobalConfig.UseLocalApi || forceRemoteApi)
                    {
                        lblStatus.Text = "Waiting for API cooldown before fetching App payload URLs...";
                        await Task.Delay(5500);
                    }

                    lblStatus.Text = "Fetching App payload URLs...";

                    try
                    {
                        appFiles = await FetchPayloadUrlsAsync("neutral", "app");
                    }
                    catch (Exception ex) when (ex.Message.Contains("UNSUPPORTED_COMBINATION", StringComparison.OrdinalIgnoreCase) ||
                                               ex.Message.Contains("UNSUPPORTED_LANG", StringComparison.OrdinalIgnoreCase) ||
                                               ex.Message.Contains("NO_FILES", StringComparison.OrdinalIgnoreCase))
                    {
                        if (!GlobalConfig.UseLocalApi || forceRemoteApi)
                        {
                            lblStatus.Text = "Waiting for API cooldown before fetching App payload URLs...";
                            await Task.Delay(5500);
                        }

                        lblStatus.Text = "Fetching App payload URLs...";
                        var allBuildFiles = await FetchPayloadUrlsAsync("", "");
                        foreach (var file in allBuildFiles)
                        {
                            if (file.FileName.EndsWith(".appx", StringComparison.OrdinalIgnoreCase) ||
                                file.FileName.EndsWith(".appxbundle", StringComparison.OrdinalIgnoreCase) ||
                                file.FileName.EndsWith(".msix", StringComparison.OrdinalIgnoreCase) ||
                                file.FileName.EndsWith(".msixbundle", StringComparison.OrdinalIgnoreCase))
                            {
                                appFiles.Add(file);
                            }
                        }
                    }
                }

                var allFiles = new List<UupFile>();
                allFiles.AddRange(osFiles);

                // INTELLIGENT APP FILTERING LOGIC
                if (!chkSkipApps.Checked && appFiles.Count > 0)
                {
                    bool filterApps = false;
                    HashSet<string> requiredFileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    string csvPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "_AppsFilesList.csv");

                    if (File.Exists(csvPath))
                    {
                        filterApps = true;
                        var selectedPackages = appsList.Where(a => a.Include).Select(a => a.PackageName).ToList();

                        var lines = File.ReadAllLines(csvPath);
                        var prefixToFiles = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                        var packageToPrefixes = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);

                        foreach (var line in lines)
                        {
                            if (string.IsNullOrWhiteSpace(line) || !line.Contains(';')) continue;
                            var parts = line.Split(';');
                            if (parts.Length < 2) continue;

                            string prefix = parts[0].Trim();
                            string targetPath = parts[1].Trim();
                            string fileName = Path.GetFileName(targetPath);

                            if (!prefixToFiles.ContainsKey(prefix))
                                prefixToFiles[prefix] = new List<string>();
                            prefixToFiles[prefix].Add(fileName);

                            // Check which package this target path belongs to
                            string[] pathParts = targetPath.Split('\\');
                            if (pathParts.Length >= 2 && pathParts[0].Equals("Apps", StringComparison.OrdinalIgnoreCase))
                            {
                                string folderName = pathParts[1];
                                // Ignore MSIXFramework here, we map dependencies via the shared prefix
                                if (!folderName.Equals("MSIXFramework", StringComparison.OrdinalIgnoreCase))
                                {
                                    if (!packageToPrefixes.ContainsKey(folderName))
                                        packageToPrefixes[folderName] = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                                    packageToPrefixes[folderName].Add(prefix);
                                }
                            }
                        }

                        // Resolve required files based on selected packages and their shared prefixes
                        foreach (var pkg in selectedPackages)
                        {
                            if (packageToPrefixes.TryGetValue(pkg, out var prefixes))
                            {
                                foreach (var prefix in prefixes)
                                {
                                    if (prefixToFiles.TryGetValue(prefix, out var files))
                                    {
                                        foreach (var f in files)
                                        {
                                            requiredFileNames.Add(f);
                                        }
                                    }
                                }
                            }
                        }
                    }

                    foreach (var app in appFiles)
                    {
                        if (filterApps)
                        {
                            // Only add if it's in the required list (resolves dependencies automatically)
                            if (requiredFileNames.Contains(app.FileName))
                            {
                                if (!allFiles.Any(f => f.FileName.Equals(app.FileName, StringComparison.OrdinalIgnoreCase)))
                                {
                                    allFiles.Add(app);
                                }
                            }
                        }
                        else
                        {
                            // Fallback: download all apps if CSV is missing to prevent breaking the build
                            if (!allFiles.Any(f => f.FileName.Equals(app.FileName, StringComparison.OrdinalIgnoreCase)))
                            {
                                allFiles.Add(app);
                            }
                        }
                    }
                }

                lblStatus.Text = "Ready to download.";

                bool exportDrivers = chkAddDrivers.Checked && chkExportHostDrivers.Checked;
                string exportTarget = cmbExportDriverTarget.SelectedItem?.ToString() ?? "ALL";

                // Pass the files, XML payload, and driver export settings to MainForm
                ProceedToDownload?.Invoke(allFiles, unattendPayload, exportDrivers, exportTarget);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to generate payload URLs: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Failed.";
            }
            finally
            {
                btnNext.Enabled = true;
                tabControl1.Enabled = true;
            }
        }

        private async Task<List<UupFile>> FetchPayloadUrlsAsync(string lang, string edition)
        {
            if (buildData == null) return new List<UupFile>();

            int maxRetries = 3;
            for (int attempt = 0; attempt < maxRetries; attempt++)
            {
                string url = $"{GetApiBaseUrl()}/get.php?id={buildData.Id}";
                if (!string.IsNullOrEmpty(lang)) url += $"&lang={lang}";
                if (!string.IsNullOrEmpty(edition)) url += $"&edition={edition}";

                using var client = await ProxyManager.GetWorkingClientAsync(UpdateProxyStatus, forceRemoteApi);
                var response = await client.GetAsync(url);

                GetResponse? json = null;
                try
                {
                    using var stream = await response.Content.ReadAsStreamAsync();
                    json = await System.Text.Json.JsonSerializer.DeserializeAsync<GetResponse>(stream);
                }
                catch
                {
                }

                string? apiError = json?.Response?.Error;

                if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests ||
                    string.Equals(apiError, "RATE_LIMITED", StringComparison.OrdinalIgnoreCase))
                {
                    if (attempt < maxRetries - 1)
                    {
                        lblStatus.Text = $"Rate limited by API, retrying in {(attempt + 1) * 2}s...";
                        await Task.Delay((attempt + 1) * 2000);
                        continue;
                    }
                }

                if (!string.IsNullOrEmpty(apiError))
                {
                    if (!forceRemoteApi && GlobalConfig.UseLocalApi &&
                        !apiError.Contains("UNSUPPORTED_COMBINATION", StringComparison.OrdinalIgnoreCase))
                    {
                        lblStatus.Text = "Local packs missing. Falling back to remote API...";
                        forceRemoteApi = true;
                        currentApiBaseUrl = "https://api.uupdump.net";
                        attempt--;
                        continue;
                    }
                    throw new Exception(apiError);
                }

                if (!response.IsSuccessStatusCode)
                {
                    if (!forceRemoteApi && GlobalConfig.UseLocalApi)
                    {
                        lblStatus.Text = "Local API error. Falling back to remote API...";
                        forceRemoteApi = true;
                        currentApiBaseUrl = "https://api.uupdump.net";
                        attempt--;
                        continue;
                    }
                    response.EnsureSuccessStatusCode();
                }

                var files = new List<UupFile>();
                if (json?.Response?.Files != null)
                {
                    foreach (var kvp in json.Response.Files)
                    {
                        kvp.Value.FileName = kvp.Key;
                        files.Add(kvp.Value);
                    }
                }
                return files;
            }

            throw new Exception("Failed to fetch payload URLs after multiple attempts.");
        }

        public void GenerateConfigs()
        {
            ConfigGenerator.GenerateConvertConfig(this);
            ConfigGenerator.GenerateCustomAppsList(appsList.ToList());
        }
    }
}