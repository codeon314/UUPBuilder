// Relative Path: UnattendSettingsControl.cs
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml;
using Schneegans.Unattend;

namespace UUPBuilder
{
    public partial class UnattendSettingsControl : UserControl
    {
        private UnattendGenerator? unattendGen;

        public UnattendSettingsControl()
        {
            InitializeComponent();

            txtAssertScript.Text = "On Error Resume Next\r\nSet wmi = GetObject(\"winmgmts:\\\\.\\root\\cimv2\")\r\nSet drive = wmi.Get(\"Win32_DiskDrive.DeviceID='\\\\\\\\.\\\\PHYSICALDRIVE0'\")\r\nIf Err.Number <> 0 Then\r\n  WScript.Quit 1\r\nEnd If\r\nIf drive.InterfaceType = \"IDE\" Or drive.InterfaceType = \"SCSI\" Or drive.InterfaceType = \"NVMe\" Then\r\n  WScript.Quit 0\r\nElse\r\n  WScript.Quit 1\r\nEnd If";

            // 2. Fix RadioButton Groupings dynamically to prevent mutually exclusive conflicts

            // Group A: Partition Layout (GPT/MBR)
            Panel pnlPartLayout = new Panel { Location = new Point(0, 0), Size = new Size(250, 50), BorderStyle = BorderStyle.None };
            pnlPartLayout.Controls.Add(this.rbPartGpt);
            pnlPartLayout.Controls.Add(this.rbPartMbr);
            pnlPartLayout.Controls.Add(this.lblEspSize);
            pnlPartLayout.Controls.Add(this.numEspSize);
            this.rbPartGpt.Location = new Point(0, 0);
            this.rbPartGpt.Checked = true;
            this.rbPartMbr.Location = new Point(0, 25);
            this.lblEspSize.Location = new Point(60, 2);
            this.numEspSize.Location = new Point(145, 0);
            this.pnlPartUnattended.Controls.Add(pnlPartLayout);

            // Group B: Recovery Partition (WinRE)
            Panel pnlPartRecovery = new Panel { Location = new Point(0, 55), Size = new Size(400, 75), BorderStyle = BorderStyle.None };
            pnlPartRecovery.Controls.Add(this.rbRecPartition);
            pnlPartRecovery.Controls.Add(this.numRecSize);
            pnlPartRecovery.Controls.Add(this.rbRecFolder);
            pnlPartRecovery.Controls.Add(this.rbRecNone);
            this.rbRecPartition.Location = new Point(0, 0);
            this.numRecSize.Location = new Point(250, 0);
            this.rbRecFolder.Location = new Point(0, 25);
            this.rbRecNone.Location = new Point(0, 50);
            this.pnlPartUnattended.Controls.Add(pnlPartRecovery);

            // Group C: Disk Assertion
            Panel pnlDiskAssertion = new Panel { Location = new Point(15, 460), Size = new Size(400, 45), BorderStyle = BorderStyle.None };
            pnlDiskAssertion.Controls.Add(this.rbAssertSkip);
            pnlDiskAssertion.Controls.Add(this.rbAssertScript);
            this.rbAssertSkip.Location = new Point(0, 0);
            this.rbAssertScript.Location = new Point(0, 25);
            this.gbPartitioning.Controls.Add(pnlDiskAssertion);

            this.chkLang2.CheckedChanged += (s, e) => { this.cmbLocale2.Enabled = this.cmbKeyboard2.Enabled = this.chkLang2.Checked; };
            this.chkLang3.CheckedChanged += (s, e) => { this.cmbLocale3.Enabled = this.cmbKeyboard3.Enabled = this.chkLang3.Checked; };
            this.rbCompCustom.CheckedChanged += (s, e) => { this.txtCompCustom.Enabled = this.rbCompCustom.Checked; };
            this.rbCompScript.CheckedChanged += (s, e) => { this.txtCompScript.Enabled = this.rbCompScript.Checked; };
            this.rbTimeExplicit.CheckedChanged += (s, e) => { this.cmbTimeZone.Enabled = this.rbTimeExplicit.Checked; };
            this.rbAccUnattended.CheckedChanged += (s, e) => { this.pnlAccGrid.Enabled = this.gbFirstLogon.Enabled = this.gbPassExp.Enabled = this.gbLockout.Enabled = this.rbAccUnattended.Checked; };
            this.rbLogonBuiltin.CheckedChanged += (s, e) => { this.txtLogonBuiltinPass.Enabled = this.rbLogonBuiltin.Checked; };
            this.rbPassCustom.CheckedChanged += (s, e) => { this.numPassDays.Enabled = this.rbPassCustom.Checked; };
            this.rbLockoutCustom.CheckedChanged += (s, e) => { this.numLockThresh.Enabled = this.numLockWindow.Enabled = this.numLockDur.Enabled = this.rbLockoutCustom.Checked; };

            this.chkProcessAudit.CheckedChanged += (s, e) => { this.chkProcessAuditCmdLine.Enabled = this.chkProcessAudit.Checked; };
            this.rbDesktopIconsCustom.CheckedChanged += (s, e) => { this.pnlDesktopIcons.Enabled = this.rbDesktopIconsCustom.Checked; };
            this.rbStartFoldersCustom.CheckedChanged += (s, e) => { this.pnlStartFolders.Enabled = this.rbStartFoldersCustom.Checked; };

            this.rbEffectsCustom.CheckedChanged += (s, e) => { this.pnlCustomEffects.Enabled = this.rbEffectsCustom.Checked; };
            this.rbTaskbarIconsCustom.CheckedChanged += (s, e) => { this.txtTaskbarIconsXml.Enabled = this.rbTaskbarIconsCustom.Checked; };
            this.rbStartTilesCustom.CheckedChanged += (s, e) => { this.txtStartTilesXml.Enabled = this.rbStartTilesCustom.Checked; };
            this.rbStartPinsCustom.CheckedChanged += (s, e) => { this.txtStartPinsJson.Enabled = this.rbStartPinsCustom.Checked; };

            this.rbPartUnattended.CheckedChanged += (s, e) => { this.pnlPartUnattended.Enabled = this.rbPartUnattended.Checked; };
            this.rbPartCustom.CheckedChanged += (s, e) => { this.pnlPartCustom.Enabled = this.rbPartCustom.Checked; };
            this.rbAssertScript.CheckedChanged += (s, e) => { this.txtAssertScript.Enabled = this.rbAssertScript.Checked; };
            this.rbEdCustom.CheckedChanged += (s, e) => { this.txtEdCustom.Enabled = this.rbEdCustom.Checked; };
            this.rbImgIndex.CheckedChanged += (s, e) => { this.numImgIndex.Enabled = this.rbImgIndex.Checked; };
            this.rbImgName.CheckedChanged += (s, e) => { this.txtImgName.Enabled = this.rbImgName.Checked; };
            this.rbPeGenerated.CheckedChanged += (s, e) => { this.chkPeDisable8dot3.Enabled = this.chkPePauseFormat.Enabled = this.chkPePauseReboot.Enabled = this.rbPeGenerated.Checked; };
            this.rbPeScript.CheckedChanged += (s, e) => { this.txtPeScript.Enabled = this.rbPeScript.Checked; };
            this.rbWifiUnattended.CheckedChanged += (s, e) => { this.txtWifiSsid.Enabled = this.chkWifiHidden.Enabled = this.cmbWifiAuth.Enabled = this.txtWifiPass.Enabled = this.rbWifiUnattended.Checked; };
            this.rbWifiProfile.CheckedChanged += (s, e) => { this.txtWifiProfile.Enabled = this.rbWifiProfile.Checked; };
            this.rbWdacConfigure.CheckedChanged += (s, e) => { this.pnlWdac.Enabled = this.rbWdacConfigure.Checked; };
            this.rbAppLockerConfigure.CheckedChanged += (s, e) => { this.txtAppLocker.Enabled = this.rbAppLockerConfigure.Checked; };
            this.rbColorsCustom.CheckedChanged += (s, e) => { this.cmbColorSystem.Enabled = this.cmbColorApps.Enabled = this.txtColorAccent.Enabled = this.chkColorStart.Enabled = this.chkColorBorders.Enabled = this.chkColorTransparency.Enabled = this.rbColorsCustom.Checked; };
            this.rbWallSolid.CheckedChanged += (s, e) => { this.txtWallSolid.Enabled = this.rbWallSolid.Checked; };
            this.rbWallScript.CheckedChanged += (s, e) => { this.txtWallScript.Enabled = this.rbWallScript.Checked; };
            this.rbLockScript.CheckedChanged += (s, e) => { this.txtLockScript.Enabled = this.rbLockScript.Checked; };
            this.rbLockKeysConfigure.CheckedChanged += (s, e) => { this.cmbCapsInitial.Enabled = this.cmbCapsBehavior.Enabled = this.cmbNumInitial.Enabled = this.cmbNumBehavior.Enabled = this.cmbScrollInitial.Enabled = this.cmbScrollBehavior.Enabled = this.rbLockKeysConfigure.Checked; };
            this.rbStickyCustom.CheckedChanged += (s, e) => { this.chkSticky1.Enabled = this.chkSticky2.Enabled = this.chkSticky3.Enabled = this.chkSticky4.Enabled = this.chkSticky5.Enabled = this.chkSticky6.Enabled = this.rbStickyCustom.Checked; };

            InitializeEngine();
        }

        private void InitializeEngine()
        {
            try
            {
                unattendGen = new UnattendGenerator();

                void Bind<T>(ComboBox cmb, IEnumerable<T> source, string defaultId) where T : IKeyed
                {
                    var list = source.ToList();
                    cmb.DataSource = list;
                    cmb.DisplayMember = "DisplayName";
                    cmb.ValueMember = "Id";
                    var defaultItem = list.FirstOrDefault(x => x.Id == defaultId);
                    if (defaultItem != null) cmb.SelectedItem = defaultItem;
                }

                Bind(cmbDisplayLang, unattendGen.ImageLanguages.Values.OrderBy(x => x.DisplayName), "en-US");

                var locales = unattendGen.UserLocales.Values.OrderBy(x => x.DisplayName).ToList();
                Bind(cmbLocale1, locales, "en-US");
                Bind(cmbLocale2, locales, "en-US");
                Bind(cmbLocale3, locales, "en-US");

                var keyboards = unattendGen.KeyboardIdentifiers.Values.OrderBy(x => x.DisplayName).ToList();
                Bind(cmbKeyboard1, keyboards, "00000409");
                Bind(cmbKeyboard2, keyboards, "00000409");
                Bind(cmbKeyboard3, keyboards, "00000409");

                Bind(cmbGeoLoc, unattendGen.GeoLocations.Values.OrderBy(x => x.DisplayName), "244");
                Bind(cmbTimeZone, unattendGen.TimeOffsets.Values.OrderBy(x => x.Id), "UTC");

                Bind(cmbEdGeneric, unattendGen.WindowsEditions.Values.Where(ed => ed.Visible).OrderBy(x => x.DisplayName), "pro");

                // Initialize Grid Group Defaults
                cmbAccGroup0.SelectedIndex = 0; // Admin
                cmbAccGroup1.SelectedIndex = 1; // User
                cmbAccGroup2.SelectedIndex = 1;
                cmbAccGroup3.SelectedIndex = 1;
                cmbAccGroup4.SelectedIndex = 1;

                // Personalization
                cmbColorSystem.SelectedIndex = 1;
                cmbColorApps.SelectedIndex = 1;
                cmbCapsInitial.SelectedIndex = 0;
                cmbCapsBehavior.SelectedIndex = 0;
                cmbNumInitial.SelectedIndex = 0;
                cmbNumBehavior.SelectedIndex = 0;
                cmbScrollInitial.SelectedIndex = 0;
                cmbScrollBehavior.SelectedIndex = 0;

                // Deployment
                cmbWifiAuth.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to initialize Schneegans Engine.\n\nError: {ex.Message}", "Unattend Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Enabled = false;
            }
        }

        private void btnLoadXml_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                ofd.Title = "Select autounattend.xml";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadXml(ofd.FileName);
                }
            }
        }

        private void UnattendSettingsControl_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop)!;
                if (files.Length > 0 && Path.GetExtension(files[0]).Equals(".xml", StringComparison.OrdinalIgnoreCase))
                {
                    e.Effect = DragDropEffects.Copy;
                    return;
                }
            }
            e.Effect = DragDropEffects.None;
        }

        private void UnattendSettingsControl_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data != null)
            {
                string[] files = (string[])e.Data.GetData(DataFormats.FileDrop)!;
                if (files.Length > 0)
                {
                    LoadXml(files[0]);
                }
            }
        }

        public void LoadXml(string filePath)
        {
            if (unattendGen == null) return;

            try
            {
                string xmlContent = File.ReadAllText(filePath);
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlContent);

                XmlNamespaceManager ns = new XmlNamespaceManager(doc.NameTable);
                ns.AddNamespace("u", "urn:schemas-microsoft-com:unattend");
                ns.AddNamespace("wcm", "http://schemas.microsoft.com/WMIConfig/2002/State");
                ns.AddNamespace("s", "https://schneegans.de/windows/unattend-generator/");

                // Extract embedded files
                Dictionary<string, string> embeddedFiles = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                var fileNodes = doc.SelectNodes("//s:Extensions/s:File", ns);
                if (fileNodes != null)
                {
                    foreach (XmlNode fileNode in fileNodes)
                    {
                        string path = fileNode.Attributes?["path"]?.Value ?? "";
                        string content = fileNode.InnerText;
                        embeddedFiles[path] = content;
                    }
                }

                bool HasScriptContent(string text)
                {
                    return embeddedFiles.Values.Any(v => v.Contains(text, StringComparison.OrdinalIgnoreCase)) ||
                           xmlContent.Contains(text, StringComparison.OrdinalIgnoreCase);
                }

                string GetScriptContent(string text)
                {
                    return embeddedFiles.Values.FirstOrDefault(v => v.Contains(text, StringComparison.OrdinalIgnoreCase)) ?? "";
                }

                // 1. Language Settings
                var intlCore = doc.SelectSingleNode("//u:component[@name='Microsoft-Windows-International-Core']", ns);
                if (intlCore != null)
                {
                    rbLangUnattended.Checked = true;
                    var sysLocale = intlCore.SelectSingleNode("u:SystemLocale", ns)?.InnerText;
                    var inputLocale = intlCore.SelectSingleNode("u:InputLocale", ns)?.InnerText;
                    var uiLang = intlCore.SelectSingleNode("u:UILanguage", ns)?.InnerText;

                    if (!string.IsNullOrEmpty(uiLang)) cmbDisplayLang.SelectedValue = uiLang;
                    if (!string.IsNullOrEmpty(sysLocale)) cmbLocale1.SelectedValue = sysLocale;

                    if (!string.IsNullOrEmpty(inputLocale))
                    {
                        var keyboards = inputLocale.Split(';');
                        if (keyboards.Length > 0) cmbKeyboard1.SelectedValue = keyboards[0].Split(':').Last();
                        if (keyboards.Length > 1) { chkLang2.Checked = true; cmbKeyboard2.SelectedValue = keyboards[1].Split(':').Last(); }
                        if (keyboards.Length > 2) { chkLang3.Checked = true; cmbKeyboard3.SelectedValue = keyboards[2].Split(':').Last(); }
                    }
                }
                else
                {
                    rbLangInteractive.Checked = true;
                }

                // GeoLocation
                var geoIdMatch = Regex.Match(GetScriptContent("Set-WinHomeLocation"), @"-GeoId\s+(\d+)");
                if (geoIdMatch.Success) cmbGeoLoc.SelectedValue = geoIdMatch.Groups[1].Value;

                // 2. Computer Name
                var compName = doc.SelectSingleNode("//u:component[@name='Microsoft-Windows-Shell-Setup']/u:ComputerName", ns)?.InnerText;
                if (compName == "TEMPNAME")
                {
                    rbCompScript.Checked = true;
                    if (embeddedFiles.TryGetValue(@"C:\Windows\Setup\Scripts\GetComputerName.ps1", out string script))
                        txtCompScript.Text = script.Trim();
                }
                else if (!string.IsNullOrEmpty(compName) && compName != "*")
                {
                    rbCompCustom.Checked = true;
                    txtCompCustom.Text = compName;
                }
                else
                {
                    rbCompRandom.Checked = true;
                }

                // 3. Time Zone
                var timeZone = doc.SelectSingleNode("//u:component[@name='Microsoft-Windows-Shell-Setup']/u:TimeZone", ns)?.InnerText;
                if (!string.IsNullOrEmpty(timeZone))
                {
                    rbTimeExplicit.Checked = true;
                    cmbTimeZone.SelectedValue = timeZone;
                }
                else
                {
                    rbTimeImplicit.Checked = true;
                }

                // 4. Compact OS
                var compact = doc.SelectSingleNode("//u:Compact", ns)?.InnerText;
                if (compact == "true") rbCompactAlways.Checked = true;
                else if (compact == "false") rbCompactNever.Checked = true;
                else rbCompactDefault.Checked = true;

                // 5. Express Settings
                var protect = doc.SelectSingleNode("//u:OOBE/u:ProtectYourPC", ns)?.InnerText;
                if (protect == "1") rbExpressEnable.Checked = true;
                else if (protect == "3") rbExpressDisable.Checked = true;
                else rbExpressInteractive.Checked = true;

                // 6. Accounts
                var localAccounts = doc.SelectNodes("//u:UserAccounts/u:LocalAccounts/u:LocalAccount", ns);
                if (localAccounts != null && localAccounts.Count > 0)
                {
                    rbAccUnattended.Checked = true;
                    int i = 0;
                    foreach (XmlNode acc in localAccounts)
                    {
                        if (i >= 5) break;
                        var txtName = (TextBox)pnlAccGrid.Controls["txtAccName" + i];
                        var txtDisp = (TextBox)pnlAccGrid.Controls["txtAccDisp" + i];
                        var txtPass = (TextBox)pnlAccGrid.Controls["txtAccPass" + i];
                        var cmbGrp = (ComboBox)pnlAccGrid.Controls["cmbAccGroup" + i];

                        txtName.Text = acc.SelectSingleNode("u:Name", ns)?.InnerText ?? "";
                        txtDisp.Text = acc.SelectSingleNode("u:DisplayName", ns)?.InnerText ?? "";
                        cmbGrp.SelectedItem = acc.SelectSingleNode("u:Group", ns)?.InnerText ?? "Users";

                        var plainText = acc.SelectSingleNode("u:Password/u:PlainText", ns)?.InnerText;
                        var passVal = acc.SelectSingleNode("u:Password/u:Value", ns)?.InnerText ?? "";
                        if (plainText == "false" && !string.IsNullOrEmpty(passVal))
                        {
                            try
                            {
                                string decoded = System.Text.Encoding.Unicode.GetString(Convert.FromBase64String(passVal));
                                if (decoded.EndsWith("AdministratorPassword")) decoded = decoded.Substring(0, decoded.Length - 21);
                                else if (decoded.EndsWith("Password")) decoded = decoded.Substring(0, decoded.Length - 8);
                                txtPass.Text = decoded;
                            }
                            catch { txtPass.Text = passVal; }
                        }
                        else
                        {
                            txtPass.Text = passVal;
                        }
                        i++;
                    }
                    // Clear remaining
                    for (; i < 5; i++)
                    {
                        ((TextBox)pnlAccGrid.Controls["txtAccName" + i]).Text = "";
                        ((TextBox)pnlAccGrid.Controls["txtAccDisp" + i]).Text = "";
                        ((TextBox)pnlAccGrid.Controls["txtAccPass" + i]).Text = "";
                    }
                }
                else
                {
                    var hideOnline = doc.SelectSingleNode("//u:OOBE/u:HideOnlineAccountScreens", ns)?.InnerText;
                    if (hideOnline == "true") rbAccInteractiveLocal.Checked = true;
                    else rbAccInteractive.Checked = true;
                }

                // 7. AutoLogon
                var autoLogon = doc.SelectSingleNode("//u:AutoLogon", ns);
                if (autoLogon != null)
                {
                    var user = autoLogon.SelectSingleNode("u:Username", ns)?.InnerText;
                    if (user == "Administrator")
                    {
                        rbLogonBuiltin.Checked = true;
                        var plainText = autoLogon.SelectSingleNode("u:Password/u:PlainText", ns)?.InnerText;
                        var passVal = autoLogon.SelectSingleNode("u:Password/u:Value", ns)?.InnerText ?? "";
                        if (plainText == "false" && !string.IsNullOrEmpty(passVal))
                        {
                            try
                            {
                                string decoded = System.Text.Encoding.Unicode.GetString(Convert.FromBase64String(passVal));
                                if (decoded.EndsWith("AdministratorPassword")) decoded = decoded.Substring(0, decoded.Length - 21);
                                else if (decoded.EndsWith("Password")) decoded = decoded.Substring(0, decoded.Length - 8);
                                txtLogonBuiltinPass.Text = decoded;
                            }
                            catch { txtLogonBuiltinPass.Text = passVal; }
                        }
                        else
                        {
                            txtLogonBuiltinPass.Text = passVal;
                        }
                    }
                    else
                    {
                        rbLogonOwn.Checked = true;
                    }
                }
                else
                {
                    rbLogonNone.Checked = true;
                }

                // Password Expiration
                var maxPwAgeMatch = Regex.Match(GetScriptContent("maxpwage"), @"/maxpwage:(\w+)");
                if (maxPwAgeMatch.Success)
                {
                    if (maxPwAgeMatch.Groups[1].Value.Equals("UNLIMITED", StringComparison.OrdinalIgnoreCase))
                        rbPassUnlimited.Checked = true;
                    else if (int.TryParse(maxPwAgeMatch.Groups[1].Value, out int days))
                    {
                        rbPassCustom.Checked = true;
                        numPassDays.Value = days;
                    }
                }
                else rbPassDefault.Checked = true;

                // Lockout
                var lockoutMatch = Regex.Match(GetScriptContent("lockoutthreshold"), @"/lockoutthreshold:(\d+)");
                if (lockoutMatch.Success)
                {
                    int thresh = int.Parse(lockoutMatch.Groups[1].Value);
                    if (thresh == 0) rbLockoutDisable.Checked = true;
                    else
                    {
                        rbLockoutCustom.Checked = true;
                        numLockThresh.Value = thresh;
                        var durMatch = Regex.Match(GetScriptContent("lockoutduration"), @"/lockoutduration:(\d+)");
                        if (durMatch.Success) numLockDur.Value = int.Parse(durMatch.Groups[1].Value);
                        var winMatch = Regex.Match(GetScriptContent("lockoutwindow"), @"/lockoutwindow:(\d+)");
                        if (winMatch.Success) numLockWindow.Value = int.Parse(winMatch.Groups[1].Value);
                    }
                }
                else rbLockoutDefault.Checked = true;

                // System Tweaks
                chkDisableDefender.Checked = HasScriptContent("DisableNotifications") || HasScriptContent("DisableDefender.vbs");
                chkDisableWindowsUpdate.Checked = HasScriptContent("PauseWindowsUpdate");
                chkDisableUac.Checked = HasScriptContent("EnableLUA");
                chkDisableSac.Checked = HasScriptContent("VerifiedAndReputablePolicyState");
                chkDisableSmartScreen.Checked = HasScriptContent("SmartScreenEnabled");
                chkDisableFastStartup.Checked = HasScriptContent("HiberbootEnabled");
                chkDisableSystemRestore.Checked = HasScriptContent("Disable-ComputerRestore");
                chkEnableLongPaths.Checked = HasScriptContent("LongPathsEnabled");
                chkEnableRemoteDesktop.Checked = HasScriptContent("fDenyTSConnections");
                chkHardenAcls.Checked = HasScriptContent("icacls.exe C:\\ /remove:g");
                chkDeleteJunctions.Checked = HasScriptContent("ReparsePoint");
                chkAllowPowerShell.Checked = HasScriptContent("ExecutionPolicy 'RemoteSigned'");
                chkDisableLastAccess.Checked = HasScriptContent("disableLastAccess 1");
                chkPreventAutoReboot.Checked = HasScriptContent("NoAutoRebootWithLoggedOnUsers");
                chkTurnOffSystemSounds.Checked = HasScriptContent("DisableStartupSound");
                chkDisableAppSuggestions.Checked = HasScriptContent("ContentDeliveryAllowed");
                chkPreventDeviceEncryption.Checked = HasScriptContent("PreventDeviceEncryption");
                chkHideEdgeFre.Checked = HasScriptContent("HideFirstRunExperience");
                chkDisableEdgeStartupBoost.Checked = HasScriptContent("StartupBoostEnabled");
                chkMakeEdgeUninstallable.Checked = HasScriptContent("MakeEdgeUninstallable.ps1");
                chkDisablePointerPrecision.Checked = HasScriptContent("MouseSpeed");
                chkDisableCoreIsolation.Checked = HasScriptContent("EnableVirtualizationBasedSecurity");
                chkDeleteWindowsOld.Checked = HasScriptContent("rmdir C:\\Windows.old");
                chkDisableAutoRestartSignOn.Checked = HasScriptContent("DisableAutomaticRestartSignOn");
                chkDisableWpbt.Checked = HasScriptContent("DisableWpbtExecution");
                chkProcessAudit.Checked = HasScriptContent("0CCE922B-69AE-11D9-BED3-505054503030");
                chkProcessAuditCmdLine.Checked = HasScriptContent("ProcessCreationIncludeCmdLine_Enabled");

                chkBypassRequirements.Checked = HasScriptContent("BypassTPMCheck") || HasScriptContent("AllowUpgradesWithUnsupportedTPMOrCPU");
                chkBypassNetwork.Checked = HasScriptContent("BypassNRO");
                chkHidePowerShell.Checked = xmlContent.Contains("-WindowStyle \"Hidden\"", StringComparison.OrdinalIgnoreCase) || xmlContent.Contains("-WindowStyle Hidden", StringComparison.OrdinalIgnoreCase);

                // Explorer Tweaks
                if (HasScriptContent("ShowSuperHidden")) rbHideFilesNone.Checked = true;
                else if (HasScriptContent("\"Hidden\" /t REG_DWORD /d 1")) rbHideFilesSystem.Checked = true;
                else rbHideFilesDefault.Checked = true;

                chkShowFileExtensions.Checked = HasScriptContent("HideFileExt");
                chkClassicContextMenu.Checked = HasScriptContent("86ca1aa0-34aa-4e8b-a509-50c905bae2a2");
                chkHideInfoTip.Checked = HasScriptContent("ShowInfoTip");
                chkLaunchToThisPC.Checked = HasScriptContent("LaunchTo");
                chkShowEndTask.Checked = HasScriptContent("TaskbarEndTask");

                // Desktop Icons
                chkDeleteEdgeDesktopIcon.Checked = HasScriptContent("Microsoft Edge.lnk");
                if (HasScriptContent("HideDesktopIcons\\ClassicStartMenu"))
                {
                    rbDesktopIconsCustom.Checked = true;
                    string uoScript = GetScriptContent("HideDesktopIcons");
                    chkIconControlPanel.Checked = uoScript.Contains("5399E694-6CE5-4D6C-8FCE-1D8870FDCBA0' -Value 0");
                    chkIconDesktop.Checked = uoScript.Contains("B4BFCC3A-DB2C-424C-B029-7FE99A87C641' -Value 0");
                    chkIconDocuments.Checked = uoScript.Contains("59031a47-3f72-44a7-89c5-5595fe6b30ee' -Value 0");
                    chkIconDownloads.Checked = uoScript.Contains("088e3905-0323-4b02-9826-5d99428e115f' -Value 0");
                    chkIconGallery.Checked = uoScript.Contains("e88865ea-0e1c-4e20-9aa6-edcd0212c87c' -Value 0");
                    chkIconHome.Checked = uoScript.Contains("f874310e-b6b7-47dc-bc84-b9e6b38f5903' -Value 0");
                    chkIconMusic.Checked = uoScript.Contains("3dfdf296-dbec-4fb4-81d1-6a3438bcf4de' -Value 0");
                    chkIconNetwork.Checked = uoScript.Contains("F02C1A0D-BE21-4350-88B0-7367FC96EF3C' -Value 0");
                    chkIconPictures.Checked = uoScript.Contains("24ad3ad4-a569-4530-98e1-ab02f9417aa8' -Value 0");
                    chkIconRecycleBin.Checked = uoScript.Contains("645FF040-5081-101B-9F08-00AA002F954E' -Value 0");
                    chkIconThisPC.Checked = uoScript.Contains("20D04FE0-3AEA-1069-A2D8-08002B30309D' -Value 0");
                    chkIconUserFiles.Checked = uoScript.Contains("59031a47-3f72-44a7-89c5-5595fe6b30ee' -Value 0");
                    chkIconVideos.Checked = uoScript.Contains("f86fa3ab-70d2-4fc7-9c99-fcbf05467f3a' -Value 0");
                }
                else rbDesktopIconsDefault.Checked = true;

                // Start Folders
                if (HasScriptContent("VisiblePlaces"))
                {
                    rbStartFoldersCustom.Checked = true;
                }
                else rbStartFoldersDefault.Checked = true;

                // Visual Effects
                if (HasScriptContent("VisualFXSetting' -Type 'DWord' -Value 1")) rbEffectsAppearance.Checked = true;
                else if (HasScriptContent("VisualFXSetting' -Type 'DWord' -Value 2")) rbEffectsPerformance.Checked = true;
                else if (HasScriptContent("VisualFXSetting' -Type 'DWord' -Value 3"))
                {
                    rbEffectsCustom.Checked = true;
                    string specScript = GetScriptContent("VisualEffects");
                    chkEffectControlAnimations.Checked = specScript.Contains("ControlAnimations\" -Name 'DefaultValue' -Value 1");
                    chkEffectAnimateMinMax.Checked = specScript.Contains("AnimateMinMax\" -Name 'DefaultValue' -Value 1");
                    chkEffectTaskbarAnimations.Checked = specScript.Contains("TaskbarAnimations\" -Name 'DefaultValue' -Value 1");
                    chkEffectDWMAeroPeekEnabled.Checked = specScript.Contains("DWMAeroPeekEnabled\" -Name 'DefaultValue' -Value 1");
                    chkEffectMenuAnimation.Checked = specScript.Contains("MenuAnimation\" -Name 'DefaultValue' -Value 1");
                    chkEffectTooltipAnimation.Checked = specScript.Contains("TooltipAnimation\" -Name 'DefaultValue' -Value 1");
                    chkEffectSelectionFade.Checked = specScript.Contains("SelectionFade\" -Name 'DefaultValue' -Value 1");
                    chkEffectDWMSaveThumbnailEnabled.Checked = specScript.Contains("DWMSaveThumbnailEnabled\" -Name 'DefaultValue' -Value 1");
                    chkEffectCursorShadow.Checked = specScript.Contains("CursorShadow\" -Name 'DefaultValue' -Value 1");
                    chkEffectListviewShadow.Checked = specScript.Contains("ListviewShadow\" -Name 'DefaultValue' -Value 1");
                    chkEffectThumbnailsOrIcon.Checked = specScript.Contains("ThumbnailsOrIcon\" -Name 'DefaultValue' -Value 1");
                    chkEffectListviewAlphaSelect.Checked = specScript.Contains("ListviewAlphaSelect\" -Name 'DefaultValue' -Value 1");
                    chkEffectDragFullWindows.Checked = specScript.Contains("DragFullWindows\" -Name 'DefaultValue' -Value 1");
                    chkEffectComboBoxAnimation.Checked = specScript.Contains("ComboBoxAnimation\" -Name 'DefaultValue' -Value 1");
                    chkEffectFontSmoothing.Checked = specScript.Contains("FontSmoothing\" -Name 'DefaultValue' -Value 1");
                    chkEffectListBoxSmoothScrolling.Checked = specScript.Contains("ListBoxSmoothScrolling\" -Name 'DefaultValue' -Value 1");
                    chkEffectDropShadow.Checked = specScript.Contains("DropShadow\" -Name 'DefaultValue' -Value 1");
                }
                else rbEffectsDefault.Checked = true;

                // Taskbar Search
                if (HasScriptContent("SearchboxTaskbarMode' -Type 'DWord' -Value 3")) rbSearchIconLabel.Checked = true;
                else if (HasScriptContent("SearchboxTaskbarMode' -Type 'DWord' -Value 1")) rbSearchIcon.Checked = true;
                else if (HasScriptContent("SearchboxTaskbarMode' -Type 'DWord' -Value 0")) rbSearchHide.Checked = true;
                else rbSearchBox.Checked = true;

                // Taskbar Icons
                if (HasScriptContent("DesktopApplicationLinkPath=\"#leaveempty\"")) rbTaskbarIconsEmpty.Checked = true;
                else if (HasScriptContent("TaskbarLayoutModification.xml"))
                {
                    rbTaskbarIconsCustom.Checked = true;
                    if (embeddedFiles.TryGetValue(@"C:\Windows\Setup\Scripts\TaskbarLayoutModification.xml", out string xml))
                        txtTaskbarIconsXml.Text = xml.Trim();
                }
                else rbTaskbarIconsDefault.Checked = true;

                // Start Menu
                if (HasScriptContent("StartTileGroupCellWidth")) rbStartTilesEmpty.Checked = true;
                else if (HasScriptContent("LayoutModification.xml"))
                {
                    rbStartTilesCustom.Checked = true;
                    if (embeddedFiles.TryGetValue(@"C:\Users\Default\AppData\Local\Microsoft\Windows\Shell\LayoutModification.xml", out string xml))
                        txtStartTilesXml.Text = xml.Trim();
                }
                else rbStartTilesDefault.Checked = true;

                if (HasScriptContent("\"pinnedList\":[]")) rbStartPinsEmpty.Checked = true;
                else if (HasScriptContent("SetStartPins.ps1"))
                {
                    rbStartPinsCustom.Checked = true;
                    if (embeddedFiles.TryGetValue(@"C:\Windows\Setup\Scripts\SetStartPins.ps1", out string pinsScript))
                    {
                        var match = Regex.Match(pinsScript, @"\$json = '(.*?)';");
                        if (match.Success) txtStartPinsJson.Text = match.Groups[1].Value.Replace("''", "'");
                    }
                }
                else rbStartPinsDefault.Checked = true;

                // Other Taskbar
                chkDisableWidgets.Checked = HasScriptContent("AllowNewsAndInterests");
                chkLeftTaskbar.Checked = HasScriptContent("TaskbarAl");
                chkHideTaskView.Checked = HasScriptContent("ShowTaskViewButton");
                chkShowAllTrayIcons.Checked = HasScriptContent("ShowAllTrayIcons.ps1");
                chkDisableBingResults.Checked = HasScriptContent("DisableSearchBoxSuggestions");

                // Partitioning
                var installTo = doc.SelectSingleNode("//u:InstallTo", ns);
                if (installTo == null && !HasScriptContent("diskpart.txt")) rbPartInteractive.Checked = true;
                else if (HasScriptContent("diskpart.txt") && !HasScriptContent("InstallToAvailablePartition"))
                {
                    rbPartUnattended.Checked = true;
                    if (embeddedFiles.TryGetValue(@"X:\diskpart.txt", out string dp))
                    {
                        rbPartGpt.Checked = dp.Contains("CONVERT GPT", StringComparison.OrdinalIgnoreCase);
                        rbPartMbr.Checked = !rbPartGpt.Checked;
                        var espMatch = Regex.Match(dp, @"CREATE PARTITION EFI SIZE=(\d+)");
                        if (espMatch.Success) numEspSize.Value = int.Parse(espMatch.Groups[1].Value);
                        var recMatch = Regex.Match(dp, @"SHRINK MINIMUM=(\d+)");
                        if (recMatch.Success)
                        {
                            rbRecPartition.Checked = true;
                            numRecSize.Value = int.Parse(recMatch.Groups[1].Value);
                        }
                        else if (HasScriptContent("del W:\\Windows\\System32\\Recovery\\winre.wim") || HasScriptContent("ReAgentc.exe /disable"))
                            rbRecNone.Checked = true;
                        else rbRecFolder.Checked = true;
                    }
                }
                else
                {
                    rbPartCustom.Checked = true;
                    if (embeddedFiles.TryGetValue(@"X:\diskpart.txt", out string dp)) txtDiskpartScript.Text = dp.Trim();
                    if (doc.SelectSingleNode("//u:InstallToAvailablePartition", ns) != null) rbInstallAvailable.Checked = true;
                    else
                    {
                        rbInstallCustom.Checked = true;
                        if (installTo != null)
                        {
                            numInstallDisk.Value = int.Parse(installTo.SelectSingleNode("u:DiskID", ns)?.InnerText ?? "0");
                            numInstallPartition.Value = int.Parse(installTo.SelectSingleNode("u:PartitionID", ns)?.InnerText ?? "3");
                        }
                    }
                }

                // Disk Assertion
                if (HasScriptContent("assert.vbs"))
                {
                    rbAssertScript.Checked = true;
                    if (embeddedFiles.TryGetValue(@"X:\assert.vbs", out string vbs)) txtAssertScript.Text = vbs.Trim();
                }
                else rbAssertSkip.Checked = true;

                // Edition
                var prodKey = doc.SelectSingleNode("//u:UserData/u:ProductKey/u:Key", ns)?.InnerText;
                if (prodKey == "00000-00000-00000-00000-00000") rbEdInteractive.Checked = true;
                else if (string.IsNullOrEmpty(prodKey)) rbEdFirmware.Checked = true;
                else
                {
                    var genericEd = unattendGen.WindowsEditions.Values.FirstOrDefault(e => e.ProductKey.Equals(prodKey, StringComparison.OrdinalIgnoreCase));
                    if (genericEd != null)
                    {
                        rbEdGeneric.Checked = true;
                        cmbEdGeneric.SelectedValue = genericEd.Id;
                    }
                    else
                    {
                        rbEdCustom.Checked = true;
                        txtEdCustom.Text = prodKey;
                    }
                }

                // Image
                var metaKey = doc.SelectSingleNode("//u:InstallFrom/u:MetaData/u:Key", ns)?.InnerText;
                var metaVal = doc.SelectSingleNode("//u:InstallFrom/u:MetaData/u:Value", ns)?.InnerText;
                if (metaKey == "/IMAGE/INDEX")
                {
                    rbImgIndex.Checked = true;
                    if (int.TryParse(metaVal, out int idx)) numImgIndex.Value = idx;
                }
                else if (metaKey == "/IMAGE/NAME")
                {
                    rbImgName.Checked = true;
                    txtImgName.Text = metaVal;
                }
                else rbImgAuto.Checked = true;

                // WinPE
                if (HasScriptContent("pe.cmd"))
                {
                    if (embeddedFiles.TryGetValue(@"X:\pe.cmd", out string peCmd))
                    {
                        if (peCmd.Contains("wpeutil.exe SetKeyboardLayout") || peCmd.Contains("IMAGE_FILE"))
                        {
                            rbPeGenerated.Checked = true;
                            chkPeDisable8dot3.Checked = peCmd.Contains("fsutil.exe 8dot3name strip");
                            chkPePauseFormat.Checked = peCmd.Contains("diskpart will now partition");
                            chkPePauseReboot.Checked = peCmd.Contains("Computer will now reboot");
                        }
                        else
                        {
                            rbPeScript.Checked = true;
                            txtPeScript.Text = peCmd.Trim();
                        }
                    }
                }
                else rbPeDefault.Checked = true;

                // WiFi
                var hideWifi = doc.SelectSingleNode("//u:OOBE/u:HideWirelessSetupInOOBE", ns)?.InnerText;
                if (hideWifi == "true") rbWifiSkip.Checked = true;
                else if (hideWifi == "false") rbWifiInteractive.Checked = true;
                else if (HasScriptContent("Wifi.xml"))
                {
                    if (embeddedFiles.TryGetValue(@"C:\Windows\Setup\Scripts\Wifi.xml", out string wifiXml))
                    {
                        if (wifiXml.Contains("WLANProfile.xml") || wifiXml.Contains("ESS")) // It's parameterized
                        {
                            rbWifiUnattended.Checked = true;
                            var ssidMatch = Regex.Match(wifiXml, @"<name>(.*?)</name>");
                            if (ssidMatch.Success) txtWifiSsid.Text = ssidMatch.Groups[1].Value;
                            var passMatch = Regex.Match(wifiXml, @"<keyMaterial>(.*?)</keyMaterial>");
                            if (passMatch.Success) txtWifiPass.Text = passMatch.Groups[1].Value;
                            chkWifiHidden.Checked = wifiXml.Contains("<nonBroadcast>true</nonBroadcast>");
                            var authMatch = Regex.Match(wifiXml, @"<authentication>(.*?)</authentication>");
                            if (authMatch.Success) cmbWifiAuth.SelectedItem = authMatch.Groups[1].Value;
                        }
                        else
                        {
                            rbWifiProfile.Checked = true;
                            txtWifiProfile.Text = wifiXml.Trim();
                        }
                    }
                }

                // VM
                chkVmBox.Checked = HasScriptContent("VBoxGuestAdditions.ps1");
                chkVmWare.Checked = HasScriptContent("VMwareTools.ps1");
                chkVmVirtIo.Checked = HasScriptContent("VirtIoGuestTools.ps1");
                chkVmParallels.Checked = HasScriptContent("ParallelsTools.ps1");

                // WDAC
                if (HasScriptContent("Wdac.ps1"))
                {
                    rbWdacConfigure.Checked = true;
                    if (embeddedFiles.TryGetValue(@"C:\Windows\Setup\Scripts\Wdac.ps1", out string wdac))
                    {
                        if (wdac.Contains("-Option 3")) rbWdacAudit.Checked = true;
                        else if (wdac.Contains("-Option 10") && !wdac.Contains("-Option 3")) rbWdacAuditBoot.Checked = true;
                        else rbWdacEnforce.Checked = true;

                        if (wdac.Contains("-Option 11")) rbWdacUnrestricted.Checked = true;
                        else rbWdacRestricted.Checked = true;
                    }
                }
                else rbWdacSkip.Checked = true;

                // AppLocker
                if (HasScriptContent("AppLockerPolicy.xml"))
                {
                    rbAppLockerConfigure.Checked = true;
                    if (embeddedFiles.TryGetValue(@"C:\Windows\Setup\Scripts\AppLockerPolicy.xml", out string al))
                        txtAppLocker.Text = al.Trim();
                }
                else rbAppLockerSkip.Checked = true;

                // Colors
                if (HasScriptContent("SetColorTheme.ps1"))
                {
                    rbColorsCustom.Checked = true;
                    if (embeddedFiles.TryGetValue(@"C:\Windows\Setup\Scripts\SetColorTheme.ps1", out string colorScript))
                    {
                        cmbColorSystem.SelectedIndex = colorScript.Contains("$lightThemeSystem = 1") ? 1 : 0;
                        cmbColorApps.SelectedIndex = colorScript.Contains("$lightThemeApps = 1") ? 1 : 0;
                        chkColorStart.Checked = colorScript.Contains("$accentColorOnStart = 1");
                        chkColorTransparency.Checked = colorScript.Contains("$enableTransparency = 1");
                        chkColorBorders.Checked = HasScriptContent("ColorPrevalence\" /t REG_DWORD /d 1");
                        var colorMatch = Regex.Match(colorScript, @"\$htmlAccentColor = '(.*?)'");
                        if (colorMatch.Success) txtColorAccent.Text = colorMatch.Groups[1].Value;
                    }
                }
                else rbColorsDefault.Checked = true;

                // Wallpaper
                if (HasScriptContent("Set-WallpaperColor"))
                {
                    rbWallSolid.Checked = true;
                    if (embeddedFiles.TryGetValue(@"C:\Windows\Setup\Scripts\SetWallpaper.ps1", out string wallScript))
                    {
                        var colorMatch = Regex.Match(wallScript, @"-HtmlColor '(.*?)'");
                        if (colorMatch.Success) txtWallSolid.Text = colorMatch.Groups[1].Value;
                    }
                }
                else if (HasScriptContent("GetWallpaper.ps1"))
                {
                    rbWallScript.Checked = true;
                    if (embeddedFiles.TryGetValue(@"C:\Windows\Setup\Scripts\GetWallpaper.ps1", out string script))
                        txtWallScript.Text = script.Trim();
                }
                else rbWallDefault.Checked = true;

                // Lock Screen
                if (HasScriptContent("GetLockScreenImage.ps1"))
                {
                    rbLockScript.Checked = true;
                    if (embeddedFiles.TryGetValue(@"C:\Windows\Setup\Scripts\GetLockScreenImage.ps1", out string script))
                        txtLockScript.Text = script.Trim();
                }
                else rbLockDefault.Checked = true;

                // Lock Keys
                if (HasScriptContent("InitialKeyboardIndicators"))
                {
                    rbLockKeysConfigure.Checked = true;
                    var match = Regex.Match(GetScriptContent("InitialKeyboardIndicators"), @"-Value (\d+)");
                    if (match.Success)
                    {
                        int val = int.Parse(match.Groups[1].Value);
                        cmbCapsInitial.SelectedIndex = (val & 1) != 0 ? 1 : 0;
                        cmbNumInitial.SelectedIndex = (val & 2) != 0 ? 1 : 0;
                        cmbScrollInitial.SelectedIndex = (val & 4) != 0 ? 1 : 0;
                    }
                    string scancode = GetScriptContent("Scancode Map");
                    cmbCapsBehavior.SelectedIndex = scancode.Contains("3A") ? 1 : 0;
                    cmbNumBehavior.SelectedIndex = scancode.Contains("45") ? 1 : 0;
                    cmbScrollBehavior.SelectedIndex = scancode.Contains("46") ? 1 : 0;
                }
                else rbLockKeysDefault.Checked = true;

                // Sticky Keys
                var stickyMatch = Regex.Match(GetScriptContent("Accessibility\\StickyKeys"), @"/d (\d+)");
                if (stickyMatch.Success)
                {
                    int flags = int.Parse(stickyMatch.Groups[1].Value);
                    if (flags == 10) rbStickyDisabled.Checked = true;
                    else
                    {
                        rbStickyCustom.Checked = true;
                        chkSticky1.Checked = (flags & 0x00000004) != 0;
                        chkSticky2.Checked = (flags & 0x00000010) != 0;
                        chkSticky3.Checked = (flags & 0x00000020) != 0;
                        chkSticky4.Checked = (flags & 0x00000040) != 0;
                        chkSticky5.Checked = (flags & 0x00000080) != 0;
                        chkSticky6.Checked = (flags & 0x00000100) != 0;
                    }
                }
                else rbStickyDefault.Checked = true;

                // Scripts
                void LoadScriptsForPhase(string phaseScript, TextBox[] txts, ComboBox[] cmbs)
                {
                    if (!embeddedFiles.TryGetValue($@"C:\Windows\Setup\Scripts\{phaseScript}", out string phaseContent))
                        return;

                    var matches = Regex.Matches(phaseContent, @"unattend-\w+\.\w+");
                    int i = 0;
                    foreach (Match m in matches)
                    {
                        if (i >= txts.Length) break;
                        string fileName = m.Value;
                        string fullPath = $@"C:\Windows\Setup\Scripts\{fileName}";
                        if (embeddedFiles.TryGetValue(fullPath, out string scriptContent))
                        {
                            txts[i].Text = scriptContent.Trim();
                            string ext = Path.GetExtension(fileName).TrimStart('.');
                            cmbs[i].SelectedItem = char.ToUpper(ext[0]) + ext.Substring(1).ToLower();
                            i++;
                        }
                    }
                }

                LoadScriptsForPhase("Specialize.ps1", new[] { txtSys0, txtSys1, txtSys2, txtSys3 }, new[] { cmbSys0, cmbSys1, cmbSys2, cmbSys3 });
                LoadScriptsForPhase("DefaultUser.ps1", new[] { txtDu0, txtDu1, txtDu2 }, new[] { cmbDu0, cmbDu1, cmbDu2 });
                LoadScriptsForPhase("FirstLogon.ps1", new[] { txtFl0, txtFl1, txtFl2, txtFl3 }, new[] { cmbFl0, cmbFl1, cmbFl2, cmbFl3 });
                LoadScriptsForPhase("UserOnce.ps1", new[] { txtUo0, txtUo1, txtUo2, txtUo3 }, new[] { cmbUo0, cmbUo1, cmbUo2, cmbUo3 });

                chkRestartExplorer.Checked = HasScriptContent("RestartExplorer.ps1") || HasScriptContent("Stop-Process -Name 'explorer'");

                MessageBox.Show("XML loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load XML:\n\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public byte[]? GeneratePayload()
        {
            if (unattendGen == null) return null;

            try
            {
                // 1. Language Settings
                ILanguageSettings langSettings;
                if (rbLangInteractive.Checked)
                {
                    langSettings = new InteractiveLanguageSettings();
                }
                else
                {
                    LocaleAndKeyboard? l2 = chkLang2.Checked ? new LocaleAndKeyboard(unattendGen.Lookup<UserLocale>((string)cmbLocale2.SelectedValue), unattendGen.Lookup<KeyboardIdentifier>((string)cmbKeyboard2.SelectedValue)) : null;
                    LocaleAndKeyboard? l3 = chkLang3.Checked ? new LocaleAndKeyboard(unattendGen.Lookup<UserLocale>((string)cmbLocale3.SelectedValue), unattendGen.Lookup<KeyboardIdentifier>((string)cmbKeyboard3.SelectedValue)) : null;

                    langSettings = new UnattendedLanguageSettings(
                        ImageLanguage: unattendGen.Lookup<ImageLanguage>((string)cmbDisplayLang.SelectedValue),
                        LocaleAndKeyboard: new LocaleAndKeyboard(
                            unattendGen.Lookup<UserLocale>((string)cmbLocale1.SelectedValue),
                            unattendGen.Lookup<KeyboardIdentifier>((string)cmbKeyboard1.SelectedValue)
                        ),
                        LocaleAndKeyboard2: l2,
                        LocaleAndKeyboard3: l3,
                        GeoLocation: unattendGen.Lookup<GeoLocation>((string)cmbGeoLoc.SelectedValue)
                    );
                }

                // 2. Computer Name
                IComputerNameSettings compSettings = rbCompRandom.Checked ? new RandomComputerNameSettings()
                    : rbCompCustom.Checked ? new CustomComputerNameSettings(txtCompCustom.Text)
                    : new ScriptComputerNameSettings(txtCompScript.Text);

                // 3. TimeZone
                ITimeZoneSettings timeSettings = rbTimeExplicit.Checked
                    ? new ExplicitTimeZoneSettings(unattendGen.Lookup<TimeOffset>((string)cmbTimeZone.SelectedValue))
                    : new ImplicitTimeZoneSettings();

                // 4. Compact OS & Express
                CompactOsModes compactOs = rbCompactAlways.Checked ? CompactOsModes.Always : rbCompactNever.Checked ? CompactOsModes.Never : CompactOsModes.Default;
                ExpressSettingsMode express = rbExpressEnable.Checked ? ExpressSettingsMode.EnableAll : rbExpressInteractive.Checked ? ExpressSettingsMode.Interactive : ExpressSettingsMode.DisableAll;

                // 5. Accounts
                IAccountSettings accSettings;
                if (rbAccInteractive.Checked) accSettings = new InteractiveMicrosoftAccountSettings();
                else if (rbAccInteractiveLocal.Checked) accSettings = new InteractiveLocalAccountSettings();
                else
                {
                    var accList = new List<Account>();
                    for (int i = 0; i < 5; i++)
                    {
                        var txtName = (TextBox)pnlAccGrid.Controls["txtAccName" + i];
                        var txtDisp = (TextBox)pnlAccGrid.Controls["txtAccDisp" + i];
                        var txtPass = (TextBox)pnlAccGrid.Controls["txtAccPass" + i];
                        var cmbGrp = (ComboBox)pnlAccGrid.Controls["cmbAccGroup" + i];

                        if (!string.IsNullOrWhiteSpace(txtName.Text))
                        {
                            accList.Add(new Account(txtName.Text.Trim(), txtDisp.Text.Trim(), txtPass.Text, cmbGrp.SelectedItem.ToString()));
                        }
                    }

                    IAutoLogonSettings autoLogon = rbLogonOwn.Checked ? new OwnAutoLogonSettings()
                        : rbLogonBuiltin.Checked ? new BuiltinAutoLogonSettings(txtLogonBuiltinPass.Text)
                        : new NoneAutoLogonSettings();

                    accSettings = new UnattendedAccountSettings(ImmutableList.CreateRange(accList), autoLogon, chkObscure.Checked);
                }

                // 6. Pass/Lockout
                IPasswordExpirationSettings passExp = rbPassUnlimited.Checked ? new UnlimitedPasswordExpirationSettings()
                    : rbPassCustom.Checked ? new CustomPasswordExpirationSettings((int)numPassDays.Value)
                    : new DefaultPasswordExpirationSettings();

                ILockoutSettings lockout = rbLockoutDisable.Checked ? new DisableLockoutSettings()
                    : rbLockoutCustom.Checked ? new CustomLockoutSettings((int)numLockThresh.Value, (int)numLockDur.Value, (int)numLockWindow.Value)
                    : new DefaultLockoutSettings();

                // 7. System Tweaks
                bool disableDefender = chkDisableDefender.Checked;
                bool disableWindowsUpdate = chkDisableWindowsUpdate.Checked;
                bool disableUac = chkDisableUac.Checked;
                bool disableSac = chkDisableSac.Checked;
                bool disableSmartScreen = chkDisableSmartScreen.Checked;
                bool disableFastStartup = chkDisableFastStartup.Checked;
                bool disableSystemRestore = chkDisableSystemRestore.Checked;
                bool enableLongPaths = chkEnableLongPaths.Checked;
                bool enableRemoteDesktop = chkEnableRemoteDesktop.Checked;
                bool hardenAcls = chkHardenAcls.Checked;
                bool deleteJunctions = chkDeleteJunctions.Checked;
                bool allowPowerShell = chkAllowPowerShell.Checked;
                bool disableLastAccess = chkDisableLastAccess.Checked;
                bool preventAutoReboot = chkPreventAutoReboot.Checked;
                bool turnOffSystemSounds = chkTurnOffSystemSounds.Checked;
                bool disableAppSuggestions = chkDisableAppSuggestions.Checked;
                bool preventDeviceEncryption = chkPreventDeviceEncryption.Checked;
                bool hideEdgeFre = chkHideEdgeFre.Checked;
                bool disableEdgeStartupBoost = chkDisableEdgeStartupBoost.Checked;
                bool makeEdgeUninstallable = chkMakeEdgeUninstallable.Checked;
                bool disablePointerPrecision = chkDisablePointerPrecision.Checked;
                bool disableCoreIsolation = chkDisableCoreIsolation.Checked;
                bool deleteWindowsOld = chkDeleteWindowsOld.Checked;
                bool disableAutoRestartSignOn = chkDisableAutoRestartSignOn.Checked;
                bool disableWpbt = chkDisableWpbt.Checked;

                bool bypassRequirements = chkBypassRequirements.Checked;
                bool bypassNetwork = chkBypassNetwork.Checked;
                bool hidePowerShell = chkHidePowerShell.Checked;

                IProcessAuditSettings processAudit = chkProcessAudit.Checked
                    ? new EnabledProcessAuditSettings(chkProcessAuditCmdLine.Checked)
                    : new DisabledProcessAuditSettings();

                // 8. Explorer Tweaks
                HideModes hideFiles = rbHideFilesSystem.Checked ? HideModes.HiddenSystem
                    : rbHideFilesNone.Checked ? HideModes.None
                    : HideModes.Hidden;

                bool showFileExtensions = chkShowFileExtensions.Checked;
                bool classicContextMenu = chkClassicContextMenu.Checked;
                bool hideInfoTip = chkHideInfoTip.Checked;
                bool launchToThisPC = chkLaunchToThisPC.Checked;
                bool showEndTask = chkShowEndTask.Checked;

                // 9. Desktop Icons
                IDesktopIconSettings desktopIcons;
                if (rbDesktopIconsDefault.Checked)
                {
                    desktopIcons = new DefaultDesktopIconSettings();
                }
                else
                {
                    var dict = new Dictionary<DesktopIcon, bool>
                    {
                        { unattendGen.Lookup<DesktopIcon>("ControlPanel"), chkIconControlPanel.Checked },
                        { unattendGen.Lookup<DesktopIcon>("Desktop"), chkIconDesktop.Checked },
                        { unattendGen.Lookup<DesktopIcon>("Documents"), chkIconDocuments.Checked },
                        { unattendGen.Lookup<DesktopIcon>("Downloads"), chkIconDownloads.Checked },
                        { unattendGen.Lookup<DesktopIcon>("Gallery"), chkIconGallery.Checked },
                        { unattendGen.Lookup<DesktopIcon>("Home"), chkIconHome.Checked },
                        { unattendGen.Lookup<DesktopIcon>("Music"), chkIconMusic.Checked },
                        { unattendGen.Lookup<DesktopIcon>("Network"), chkIconNetwork.Checked },
                        { unattendGen.Lookup<DesktopIcon>("Pictures"), chkIconPictures.Checked },
                        { unattendGen.Lookup<DesktopIcon>("RecycleBin"), chkIconRecycleBin.Checked },
                        { unattendGen.Lookup<DesktopIcon>("ThisPC"), chkIconThisPC.Checked },
                        { unattendGen.Lookup<DesktopIcon>("UserFiles"), chkIconUserFiles.Checked },
                        { unattendGen.Lookup<DesktopIcon>("Videos"), chkIconVideos.Checked }
                    };
                    desktopIcons = new CustomDesktopIconSettings(dict);
                }

                bool deleteEdgeDesktopIcon = chkDeleteEdgeDesktopIcon.Checked;

                // 10. Start Folders
                IStartFolderSettings startFolders;
                if (rbStartFoldersDefault.Checked)
                {
                    startFolders = new DefaultStartFolderSettings();
                }
                else
                {
                    var dict = new Dictionary<StartFolder, bool>
                    {
                        { unattendGen.Lookup<StartFolder>("Documents"), chkFolderDocuments.Checked },
                        { unattendGen.Lookup<StartFolder>("Downloads"), chkFolderDownloads.Checked },
                        { unattendGen.Lookup<StartFolder>("FileExplorer"), chkFolderFileExplorer.Checked },
                        { unattendGen.Lookup<StartFolder>("Music"), chkFolderMusic.Checked },
                        { unattendGen.Lookup<StartFolder>("Network"), chkFolderNetwork.Checked },
                        { unattendGen.Lookup<StartFolder>("PersonalFolder"), chkFolderPersonal.Checked },
                        { unattendGen.Lookup<StartFolder>("Pictures"), chkFolderPictures.Checked },
                        { unattendGen.Lookup<StartFolder>("Settings"), chkFolderSettings.Checked },
                        { unattendGen.Lookup<StartFolder>("Videos"), chkFolderVideos.Checked }
                    };
                    startFolders = new CustomStartFolderSettings(dict);
                }

                // 11. Visual Effects
                IEffects effects;
                if (rbEffectsAppearance.Checked) effects = new BestAppearanceEffects();
                else if (rbEffectsPerformance.Checked) effects = new BestPerformanceEffects();
                else if (rbEffectsCustom.Checked)
                {
                    var dict = new Dictionary<Effect, bool>
                    {
                        { Effect.ControlAnimations, chkEffectControlAnimations.Checked }, { Effect.AnimateMinMax, chkEffectAnimateMinMax.Checked }, { Effect.TaskbarAnimations, chkEffectTaskbarAnimations.Checked }, { Effect.DWMAeroPeekEnabled, chkEffectDWMAeroPeekEnabled.Checked }, { Effect.MenuAnimation, chkEffectMenuAnimation.Checked }, { Effect.TooltipAnimation, chkEffectTooltipAnimation.Checked }, { Effect.SelectionFade, chkEffectSelectionFade.Checked }, { Effect.DWMSaveThumbnailEnabled, chkEffectDWMSaveThumbnailEnabled.Checked }, { Effect.CursorShadow, chkEffectCursorShadow.Checked }, { Effect.ListviewShadow, chkEffectListviewShadow.Checked }, { Effect.ThumbnailsOrIcon, chkEffectThumbnailsOrIcon.Checked }, { Effect.ListviewAlphaSelect, chkEffectListviewAlphaSelect.Checked }, { Effect.DragFullWindows, chkEffectDragFullWindows.Checked }, { Effect.ComboBoxAnimation, chkEffectComboBoxAnimation.Checked }, { Effect.FontSmoothing, chkEffectFontSmoothing.Checked }, { Effect.ListBoxSmoothScrolling, chkEffectListBoxSmoothScrolling.Checked }, { Effect.DropShadow, chkEffectDropShadow.Checked }
                    };
                    effects = new CustomEffects(dict.ToImmutableDictionary());
                }
                else
                {
                    effects = new DefaultEffects();
                }

                // 12. Taskbar Search
                TaskbarSearchMode searchMode = rbSearchBox.Checked ? TaskbarSearchMode.Box
                    : rbSearchIconLabel.Checked ? TaskbarSearchMode.Label
                    : rbSearchIcon.Checked ? TaskbarSearchMode.Icon
                    : TaskbarSearchMode.Hide;

                // 13. Taskbar Icons
                ITaskbarIcons taskbarIcons = rbTaskbarIconsEmpty.Checked ? new EmptyTaskbarIcons()
                    : rbTaskbarIconsCustom.Checked ? new CustomTaskbarIcons(txtTaskbarIconsXml.Text)
                    : new DefaultTaskbarIcons();

                // 14. Start Menu Tiles (Win10)
                IStartTilesSettings startTiles = rbStartTilesEmpty.Checked ? new EmptyStartTilesSettings()
                    : rbStartTilesCustom.Checked ? new CustomStartTilesSettings(txtStartTilesXml.Text)
                    : new DefaultStartTilesSettings();

                // 15. Start Menu Pins (Win11)
                IStartPinsSettings startPins = rbStartPinsEmpty.Checked ? new EmptyStartPinsSettings()
                    : rbStartPinsCustom.Checked ? new CustomStartPinsSettings(txtStartPinsJson.Text)
                    : new DefaultStartPinsSettings();

                // 16. Other Taskbar Tweaks
                bool disableWidgets = chkDisableWidgets.Checked;
                bool leftTaskbar = chkLeftTaskbar.Checked;
                bool hideTaskView = chkHideTaskView.Checked;
                bool showAllTrayIcons = chkShowAllTrayIcons.Checked;
                bool disableBingResults = chkDisableBingResults.Checked;

                // 17. Partitioning
                IPartitionSettings partSettings;
                if (rbPartInteractive.Checked) partSettings = new InteractivePartitionSettings();
                else if (rbPartUnattended.Checked)
                {
                    RecoveryMode rm = rbRecPartition.Checked ? RecoveryMode.Partition : rbRecFolder.Checked ? RecoveryMode.Folder : RecoveryMode.None;
                    partSettings = new UnattendedPartitionSettings(rbPartGpt.Checked ? PartitionLayout.GPT : PartitionLayout.MBR, rm, (int)numEspSize.Value, (int)numRecSize.Value);
                }
                else
                {
                    IInstallToSettings installTo = rbInstallAvailable.Checked ? new AvailableInstallToSettings() : new CustomInstallToSettings((int)numInstallDisk.Value, (int)numInstallPartition.Value);
                    partSettings = new CustomPartitionSettings(txtDiskpartScript.Text, installTo);
                }

                // 18. Disk Assertion
                IDiskAssertionSettings assertSettings = rbAssertSkip.Checked ? new SkipDiskAssertionSettings() : new ScriptDiskAssertionsSettings(txtAssertScript.Text);

                // 19. Edition
                IEditionSettings edSettings;
                if (rbEdGeneric.Checked) edSettings = new UnattendedEditionSettings(unattendGen.Lookup<WindowsEdition>((string)cmbEdGeneric.SelectedValue));
                else if (rbEdCustom.Checked) edSettings = new CustomEditionSettings(txtEdCustom.Text);
                else if (rbEdInteractive.Checked) edSettings = new InteractiveEditionSettings();
                else edSettings = new FirmwareEditionSettings();

                // 20. Source Image
                IInstallFromSettings imgSettings;
                if (rbImgAuto.Checked) imgSettings = new AutomaticInstallFromSettings();
                else if (rbImgIndex.Checked) imgSettings = new IndexInstallFromSettings((int)numImgIndex.Value);
                else imgSettings = new NameInstallFromSettings(txtImgName.Text);

                // 21. WinPE
                IPESettings peSettings;
                if (rbPeDefault.Checked) peSettings = new DefaultPESettings();
                else if (rbPeGenerated.Checked) peSettings = new GeneratePESettings(chkPeDisable8dot3.Checked, chkPePauseFormat.Checked, chkPePauseReboot.Checked);
                else peSettings = new ScriptPESetttings(txtPeScript.Text);

                // 22. Wi-Fi
                IWifiSettings wifiSettings;
                if (rbWifiInteractive.Checked) wifiSettings = new InteractiveWifiSettings();
                else if (rbWifiSkip.Checked) wifiSettings = new SkipWifiSettings();
                else if (rbWifiUnattended.Checked) wifiSettings = new ParameterizedWifiSettings(txtWifiSsid.Text, txtWifiPass.Text, true, (WifiAuthentications)Enum.Parse(typeof(WifiAuthentications), cmbWifiAuth.SelectedItem.ToString()), chkWifiHidden.Checked);
                else wifiSettings = new XmlWifiSettings(txtWifiProfile.Text);

                // 23. VM Support
                bool vbox = chkVmBox.Checked;
                bool vmware = chkVmWare.Checked;
                bool virtio = chkVmVirtIo.Checked;
                bool parallels = chkVmParallels.Checked;

                // 24. WDAC
                IWdacSettings wdacSettings;
                if (rbWdacSkip.Checked) wdacSettings = new SkipWdacSettings();
                else
                {
                    WdacAuditModes audit = rbWdacAudit.Checked ? WdacAuditModes.Auditing : rbWdacAuditBoot.Checked ? WdacAuditModes.AuditingOnBootFailure : WdacAuditModes.Enforcement;
                    WdacScriptModes script = rbWdacRestricted.Checked ? WdacScriptModes.Restricted : WdacScriptModes.Unrestricted;
                    wdacSettings = new ConfigureWdacSettings(audit, script);
                }

                // 25. AppLocker
                IAppLockerSettings appLockerSettings = rbAppLockerSkip.Checked ? new SkipAppLockerSettings() : new ConfigureAppLockerSettings(txtAppLocker.Text);

                // 26. Colors
                IColorSettings colorSettings;
                if (rbColorsDefault.Checked) colorSettings = new DefaultColorSettings();
                else
                {
                    ColorTheme sysTheme = cmbColorSystem.SelectedIndex == 0 ? ColorTheme.Dark : ColorTheme.Light;
                    ColorTheme appTheme = cmbColorApps.SelectedIndex == 0 ? ColorTheme.Dark : ColorTheme.Light;
                    colorSettings = new CustomColorSettings(sysTheme, appTheme, chkColorTransparency.Checked, chkColorStart.Checked, chkColorBorders.Checked, ColorTranslator.FromHtml(txtColorAccent.Text));
                }

                // 27. Wallpaper
                IWallpaperSettings wallSettings;
                if (rbWallDefault.Checked) wallSettings = new DefaultWallpaperSettings();
                else if (rbWallSolid.Checked) wallSettings = new SolidWallpaperSettings(ColorTranslator.FromHtml(txtWallSolid.Text));
                else wallSettings = new ScriptWallpaperSettings(txtWallScript.Text);

                // 28. Lock Screen
                ILockScreenSettings lockSettings = rbLockDefault.Checked ? new DefaultLockScreenSettings() : new ScriptLockScreenSettings(txtLockScript.Text);

                // 29. Lock Keys
                ILockKeySettings lockKeySettings;
                if (rbLockKeysDefault.Checked) lockKeySettings = new SkipLockKeySettings();
                else
                {
                    LockKeySetting GetLockKey(ComboBox init, ComboBox beh) => new LockKeySetting(init.SelectedIndex == 0 ? LockKeyInitial.Off : LockKeyInitial.On, beh.SelectedIndex == 0 ? LockKeyBehavior.Toggle : LockKeyBehavior.Ignore);
                    lockKeySettings = new ConfigureLockKeySettings(GetLockKey(cmbCapsInitial, cmbCapsBehavior), GetLockKey(cmbNumInitial, cmbNumBehavior), GetLockKey(cmbScrollInitial, cmbScrollBehavior));
                }

                // 30. Sticky Keys
                IStickyKeysSettings stickySettings;
                if (rbStickyDefault.Checked) stickySettings = new DefaultStickyKeysSettings();
                else if (rbStickyDisabled.Checked) stickySettings = new DisabledStickyKeysSettings();
                else
                {
                    var flags = new HashSet<StickyKeys>();
                    if (chkSticky1.Checked) flags.Add(StickyKeys.HotKeyActive);
                    if (chkSticky2.Checked) flags.Add(StickyKeys.HotKeySound);
                    if (chkSticky3.Checked) flags.Add(StickyKeys.Indicator);
                    if (chkSticky4.Checked) flags.Add(StickyKeys.AudibleFeedback);
                    if (chkSticky5.Checked) flags.Add(StickyKeys.TriState);
                    if (chkSticky6.Checked) flags.Add(StickyKeys.TwoKeysOff);
                    stickySettings = new CustomStickyKeysSettings(flags);
                }

                // 31. Scripts
                var scripts = new List<Script>();
                void AddScript(TextBox txt, ComboBox cmb, ScriptPhase phase)
                {
                    if (!string.IsNullOrWhiteSpace(txt.Text))
                    {
                        scripts.Add(new Script(txt.Text, phase, (ScriptType)Enum.Parse(typeof(ScriptType), cmb.SelectedItem.ToString(), true)));
                    }
                }
                AddScript(txtSys0, cmbSys0, ScriptPhase.System);
                AddScript(txtSys1, cmbSys1, ScriptPhase.System);
                AddScript(txtSys2, cmbSys2, ScriptPhase.System);
                AddScript(txtSys3, cmbSys3, ScriptPhase.System);
                AddScript(txtDu0, cmbDu0, ScriptPhase.DefaultUser);
                AddScript(txtDu1, cmbDu1, ScriptPhase.DefaultUser);
                AddScript(txtDu2, cmbDu2, ScriptPhase.DefaultUser);
                AddScript(txtFl0, cmbFl0, ScriptPhase.FirstLogon);
                AddScript(txtFl1, cmbFl1, ScriptPhase.FirstLogon);
                AddScript(txtFl2, cmbFl2, ScriptPhase.FirstLogon);
                AddScript(txtFl3, cmbFl3, ScriptPhase.FirstLogon);
                AddScript(txtUo0, cmbUo0, ScriptPhase.UserOnce);
                AddScript(txtUo1, cmbUo1, ScriptPhase.UserOnce);
                AddScript(txtUo2, cmbUo2, ScriptPhase.UserOnce);
                AddScript(txtUo3, cmbUo3, ScriptPhase.UserOnce);
                var scriptSettings = new ScriptSettings(scripts, chkRestartExplorer.Checked);

                // Compile into Configuration
                var config = Configuration.Default with
                {
                    LanguageSettings = langSettings,
                    ComputerNameSettings = compSettings,
                    TimeZoneSettings = timeSettings,
                    CompactOsMode = compactOs,
                    ExpressSettings = express,
                    AccountSettings = accSettings,
                    PasswordExpirationSettings = passExp,
                    LockoutSettings = lockout,

                    DisableDefender = disableDefender,
                    DisableWindowsUpdate = disableWindowsUpdate,
                    DisableUac = disableUac,
                    DisableSac = disableSac,
                    DisableSmartScreen = disableSmartScreen,
                    DisableFastStartup = disableFastStartup,
                    DisableSystemRestore = disableSystemRestore,
                    EnableLongPaths = enableLongPaths,
                    EnableRemoteDesktop = enableRemoteDesktop,
                    HardenSystemDriveAcl = hardenAcls,
                    DeleteJunctions = deleteJunctions,
                    AllowPowerShellScripts = allowPowerShell,
                    DisableLastAccess = disableLastAccess,
                    PreventAutomaticReboot = preventAutoReboot,
                    TurnOffSystemSounds = turnOffSystemSounds,
                    DisableAppSuggestions = disableAppSuggestions,
                    PreventDeviceEncryption = preventDeviceEncryption,
                    HideEdgeFre = hideEdgeFre,
                    DisableEdgeStartupBoost = disableEdgeStartupBoost,
                    MakeEdgeUninstallable = makeEdgeUninstallable,
                    DisablePointerPrecision = disablePointerPrecision,
                    DisableCoreIsolation = disableCoreIsolation,
                    DeleteWindowsOld = deleteWindowsOld,
                    DisableAutomaticRestartSignOn = disableAutoRestartSignOn,
                    DisableWpbt = disableWpbt,
                    ProcessAuditSettings = processAudit,

                    BypassRequirementsCheck = bypassRequirements,
                    BypassNetworkCheck = bypassNetwork,
                    HidePowerShellWindows = hidePowerShell,

                    HideFiles = hideFiles,
                    ShowFileExtensions = showFileExtensions,
                    ClassicContextMenu = classicContextMenu,
                    HideInfoTip = hideInfoTip,
                    LaunchToThisPC = launchToThisPC,
                    ShowEndTask = showEndTask,

                    DesktopIcons = desktopIcons,
                    DeleteEdgeDesktopIcon = deleteEdgeDesktopIcon,

                    StartFolderSettings = startFolders,

                    Effects = effects,
                    TaskbarSearch = searchMode,
                    TaskbarIcons = taskbarIcons,
                    StartTilesSettings = startTiles,
                    StartPinsSettings = startPins,
                    DisableWidgets = disableWidgets,
                    LeftTaskbar = leftTaskbar,
                    HideTaskViewButton = hideTaskView,
                    ShowAllTrayIcons = showAllTrayIcons,
                    DisableBingResults = disableBingResults,

                    PartitionSettings = partSettings,
                    DiskAssertionSettings = assertSettings,
                    EditionSettings = edSettings,
                    InstallFromSettings = imgSettings,
                    PESettings = peSettings,
                    WifiSettings = wifiSettings,

                    VBoxGuestAdditions = vbox,
                    VMwareTools = vmware,
                    VirtIoGuestTools = virtio,
                    ParallelsTools = parallels,

                    WdacSettings = wdacSettings,
                    AppLockerSettings = appLockerSettings,

                    ColorSettings = colorSettings,
                    WallpaperSettings = wallSettings,
                    LockScreenSettings = lockSettings,
                    LockKeySettings = lockKeySettings,
                    StickyKeysSettings = stickySettings,

                    ScriptSettings = scriptSettings
                };

                return UnattendGenerator.Serialize(unattendGen.GenerateXml(config));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Validation Error:\n\n{ex.Message}", "Unattend Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void btnExportXml_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog ofd = new SaveFileDialog())
            {
                ofd.Filter = "XML Files (*.xml)|*.xml|All Files (*.*)|*.*";
                ofd.Title = "Generate and Export autounattend.xml";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    byte[] data = GeneratePayload();
                    File.WriteAllBytes(ofd.FileName, data);
                }
            }
        }
    }
}