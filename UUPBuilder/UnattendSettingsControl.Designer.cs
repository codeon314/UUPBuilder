// Relative Path: UnattendSettingsControl.Designer.cs
namespace UUPBuilder
{
    partial class UnattendSettingsControl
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UnattendSettingsControl));
            tcMain = new TabControl();
            tpGeneral = new TabPage();
            gbRegional = new GroupBox();
            panel1 = new Panel();
            rbLangUnattended = new RadioButton();
            lblDisplayLang = new Label();
            rbLangInteractive = new RadioButton();
            cmbDisplayLang = new ComboBox();
            cmbGeoLoc = new ComboBox();
            chkLang1 = new CheckBox();
            lblGeoLoc = new Label();
            cmbLocale1 = new ComboBox();
            cmbKeyboard3 = new ComboBox();
            cmbKeyboard1 = new ComboBox();
            cmbLocale3 = new ComboBox();
            chkLang2 = new CheckBox();
            chkLang3 = new CheckBox();
            cmbLocale2 = new ComboBox();
            cmbKeyboard2 = new ComboBox();
            gbComputerName = new GroupBox();
            rbCompRandom = new RadioButton();
            rbCompCustom = new RadioButton();
            txtCompCustom = new TextBox();
            rbCompScript = new RadioButton();
            txtCompScript = new TextBox();
            gbTimeZone = new GroupBox();
            rbTimeImplicit = new RadioButton();
            rbTimeExplicit = new RadioButton();
            cmbTimeZone = new ComboBox();
            gbCompactOS = new GroupBox();
            rbCompactDefault = new RadioButton();
            rbCompactAlways = new RadioButton();
            rbCompactNever = new RadioButton();
            gbExpress = new GroupBox();
            rbExpressDisable = new RadioButton();
            rbExpressEnable = new RadioButton();
            rbExpressInteractive = new RadioButton();
            tpAccounts = new TabPage();
            gbAccounts = new GroupBox();
            rbAccUnattended = new RadioButton();
            pnlAccGrid = new Panel();
            lblGridName = new Label();
            lblGridDisp = new Label();
            lblGridPass = new Label();
            lblGridGroup = new Label();
            txtAccName0 = new TextBox();
            txtAccDisp0 = new TextBox();
            txtAccPass0 = new TextBox();
            cmbAccGroup0 = new ComboBox();
            txtAccName1 = new TextBox();
            txtAccDisp1 = new TextBox();
            txtAccPass1 = new TextBox();
            cmbAccGroup1 = new ComboBox();
            txtAccName2 = new TextBox();
            txtAccDisp2 = new TextBox();
            txtAccPass2 = new TextBox();
            cmbAccGroup2 = new ComboBox();
            txtAccName3 = new TextBox();
            txtAccDisp3 = new TextBox();
            txtAccPass3 = new TextBox();
            cmbAccGroup3 = new ComboBox();
            txtAccName4 = new TextBox();
            txtAccDisp4 = new TextBox();
            txtAccPass4 = new TextBox();
            cmbAccGroup4 = new ComboBox();
            rbAccInteractive = new RadioButton();
            rbAccInteractiveLocal = new RadioButton();
            gbFirstLogon = new GroupBox();
            rbLogonOwn = new RadioButton();
            rbLogonBuiltin = new RadioButton();
            txtLogonBuiltinPass = new TextBox();
            rbLogonNone = new RadioButton();
            chkObscure = new CheckBox();
            gbPassExp = new GroupBox();
            rbPassUnlimited = new RadioButton();
            rbPassDefault = new RadioButton();
            rbPassCustom = new RadioButton();
            numPassDays = new NumericUpDown();
            gbLockout = new GroupBox();
            rbLockoutDefault = new RadioButton();
            rbLockoutDisable = new RadioButton();
            rbLockoutCustom = new RadioButton();
            lblLockThresh = new Label();
            numLockThresh = new NumericUpDown();
            lblLockWindow = new Label();
            numLockWindow = new NumericUpDown();
            lblLockDur = new Label();
            numLockDur = new NumericUpDown();
            tpSystemTweaks = new TabPage();
            gbSystemTweaks = new GroupBox();
            chkDisableDefender = new CheckBox();
            chkDisableWindowsUpdate = new CheckBox();
            chkDisableUac = new CheckBox();
            chkDisableSac = new CheckBox();
            chkDisableSmartScreen = new CheckBox();
            chkDisableFastStartup = new CheckBox();
            chkDisableSystemRestore = new CheckBox();
            chkEnableLongPaths = new CheckBox();
            chkEnableRemoteDesktop = new CheckBox();
            chkHardenAcls = new CheckBox();
            chkDeleteJunctions = new CheckBox();
            chkAllowPowerShell = new CheckBox();
            chkDisableLastAccess = new CheckBox();
            chkPreventAutoReboot = new CheckBox();
            chkTurnOffSystemSounds = new CheckBox();
            chkDisableAppSuggestions = new CheckBox();
            chkPreventDeviceEncryption = new CheckBox();
            chkHideEdgeFre = new CheckBox();
            chkDisableEdgeStartupBoost = new CheckBox();
            chkMakeEdgeUninstallable = new CheckBox();
            chkDisablePointerPrecision = new CheckBox();
            chkDisableCoreIsolation = new CheckBox();
            chkDeleteWindowsOld = new CheckBox();
            chkDisableAutoRestartSignOn = new CheckBox();
            chkDisableWpbt = new CheckBox();
            chkProcessAudit = new CheckBox();
            chkProcessAuditCmdLine = new CheckBox();
            chkBypassRequirements = new CheckBox();
            chkBypassNetwork = new CheckBox();
            chkHidePowerShell = new CheckBox();
            tpExplorer = new TabPage();
            gbExplorer = new GroupBox();
            rbHideFilesDefault = new RadioButton();
            rbHideFilesSystem = new RadioButton();
            rbHideFilesNone = new RadioButton();
            chkShowFileExtensions = new CheckBox();
            chkClassicContextMenu = new CheckBox();
            chkHideInfoTip = new CheckBox();
            chkLaunchToThisPC = new CheckBox();
            chkShowEndTask = new CheckBox();
            gbDesktopIcons = new GroupBox();
            chkDeleteEdgeDesktopIcon = new CheckBox();
            rbDesktopIconsDefault = new RadioButton();
            rbDesktopIconsCustom = new RadioButton();
            pnlDesktopIcons = new FlowLayoutPanel();
            chkIconControlPanel = new CheckBox();
            chkIconDesktop = new CheckBox();
            chkIconDocuments = new CheckBox();
            chkIconDownloads = new CheckBox();
            chkIconGallery = new CheckBox();
            chkIconHome = new CheckBox();
            chkIconMusic = new CheckBox();
            chkIconNetwork = new CheckBox();
            chkIconPictures = new CheckBox();
            chkIconRecycleBin = new CheckBox();
            chkIconThisPC = new CheckBox();
            chkIconUserFiles = new CheckBox();
            chkIconVideos = new CheckBox();
            gbStartFolders = new GroupBox();
            rbStartFoldersDefault = new RadioButton();
            rbStartFoldersCustom = new RadioButton();
            pnlStartFolders = new FlowLayoutPanel();
            chkFolderDocuments = new CheckBox();
            chkFolderDownloads = new CheckBox();
            chkFolderFileExplorer = new CheckBox();
            chkFolderMusic = new CheckBox();
            chkFolderNetwork = new CheckBox();
            chkFolderPersonal = new CheckBox();
            chkFolderPictures = new CheckBox();
            chkFolderSettings = new CheckBox();
            chkFolderVideos = new CheckBox();
            tpVisualsTaskbar = new TabPage();
            gbVisualEffects = new GroupBox();
            rbEffectsDefault = new RadioButton();
            rbEffectsAppearance = new RadioButton();
            rbEffectsPerformance = new RadioButton();
            rbEffectsCustom = new RadioButton();
            pnlCustomEffects = new FlowLayoutPanel();
            chkEffectControlAnimations = new CheckBox();
            chkEffectAnimateMinMax = new CheckBox();
            chkEffectTaskbarAnimations = new CheckBox();
            chkEffectDWMAeroPeekEnabled = new CheckBox();
            chkEffectMenuAnimation = new CheckBox();
            chkEffectTooltipAnimation = new CheckBox();
            chkEffectSelectionFade = new CheckBox();
            chkEffectDWMSaveThumbnailEnabled = new CheckBox();
            chkEffectCursorShadow = new CheckBox();
            chkEffectListviewShadow = new CheckBox();
            chkEffectThumbnailsOrIcon = new CheckBox();
            chkEffectListviewAlphaSelect = new CheckBox();
            chkEffectDragFullWindows = new CheckBox();
            chkEffectComboBoxAnimation = new CheckBox();
            chkEffectFontSmoothing = new CheckBox();
            chkEffectListBoxSmoothScrolling = new CheckBox();
            chkEffectDropShadow = new CheckBox();
            gbTaskbarSearch = new GroupBox();
            rbSearchBox = new RadioButton();
            rbSearchIconLabel = new RadioButton();
            rbSearchIcon = new RadioButton();
            rbSearchHide = new RadioButton();
            gbTaskbarIcons = new GroupBox();
            rbTaskbarIconsDefault = new RadioButton();
            rbTaskbarIconsEmpty = new RadioButton();
            rbTaskbarIconsCustom = new RadioButton();
            txtTaskbarIconsXml = new TextBox();
            gbStartMenu = new GroupBox();
            lblWin10Tiles = new Label();
            rbStartTilesDefault = new RadioButton();
            rbStartTilesEmpty = new RadioButton();
            rbStartTilesCustom = new RadioButton();
            txtStartTilesXml = new TextBox();
            lblWin11Pins = new Label();
            rbStartPinsDefault = new RadioButton();
            rbStartPinsEmpty = new RadioButton();
            rbStartPinsCustom = new RadioButton();
            txtStartPinsJson = new TextBox();
            gbOtherTaskbar = new GroupBox();
            chkDisableWidgets = new CheckBox();
            chkLeftTaskbar = new CheckBox();
            chkHideTaskView = new CheckBox();
            chkShowAllTrayIcons = new CheckBox();
            chkDisableBingResults = new CheckBox();
            tpDeployment = new TabPage();
            gbPartitioning = new GroupBox();
            rbPartInteractive = new RadioButton();
            rbPartUnattended = new RadioButton();
            pnlPartUnattended = new Panel();
            rbPartGpt = new RadioButton();
            rbPartMbr = new RadioButton();
            lblEspSize = new Label();
            numEspSize = new NumericUpDown();
            rbRecPartition = new RadioButton();
            numRecSize = new NumericUpDown();
            rbRecFolder = new RadioButton();
            rbRecNone = new RadioButton();
            rbPartCustom = new RadioButton();
            pnlPartCustom = new Panel();
            txtDiskpartScript = new TextBox();
            rbInstallAvailable = new RadioButton();
            rbInstallCustom = new RadioButton();
            numInstallDisk = new NumericUpDown();
            numInstallPartition = new NumericUpDown();
            lblDiskAssertion = new Label();
            rbAssertSkip = new RadioButton();
            rbAssertScript = new RadioButton();
            txtAssertScript = new TextBox();
            gbEdition = new GroupBox();
            rbEdGeneric = new RadioButton();
            cmbEdGeneric = new ComboBox();
            rbEdCustom = new RadioButton();
            txtEdCustom = new TextBox();
            rbEdInteractive = new RadioButton();
            rbEdFirmware = new RadioButton();
            gbImage = new GroupBox();
            rbImgAuto = new RadioButton();
            rbImgIndex = new RadioButton();
            numImgIndex = new NumericUpDown();
            rbImgName = new RadioButton();
            txtImgName = new TextBox();
            gbWinPE = new GroupBox();
            rbPeDefault = new RadioButton();
            rbPeGenerated = new RadioButton();
            chkPeDisable8dot3 = new CheckBox();
            chkPePauseFormat = new CheckBox();
            chkPePauseReboot = new CheckBox();
            rbPeScript = new RadioButton();
            txtPeScript = new TextBox();
            gbWiFi = new GroupBox();
            rbWifiInteractive = new RadioButton();
            rbWifiSkip = new RadioButton();
            rbWifiUnattended = new RadioButton();
            txtWifiSsid = new TextBox();
            chkWifiHidden = new CheckBox();
            cmbWifiAuth = new ComboBox();
            txtWifiPass = new TextBox();
            rbWifiProfile = new RadioButton();
            txtWifiProfile = new TextBox();
            gbVM = new GroupBox();
            chkVmBox = new CheckBox();
            chkVmWare = new CheckBox();
            chkVmVirtIo = new CheckBox();
            chkVmParallels = new CheckBox();
            tpSecurity = new TabPage();
            gbWdac = new GroupBox();
            rbWdacSkip = new RadioButton();
            rbWdacConfigure = new RadioButton();
            pnlWdac = new Panel();
            rbWdacAudit = new RadioButton();
            rbWdacAuditBoot = new RadioButton();
            rbWdacEnforce = new RadioButton();
            rbWdacRestricted = new RadioButton();
            rbWdacUnrestricted = new RadioButton();
            gbAppLocker = new GroupBox();
            rbAppLockerSkip = new RadioButton();
            rbAppLockerConfigure = new RadioButton();
            txtAppLocker = new TextBox();
            tpPersonalization = new TabPage();
            gbColors = new GroupBox();
            rbColorsDefault = new RadioButton();
            rbColorsCustom = new RadioButton();
            cmbColorSystem = new ComboBox();
            cmbColorApps = new ComboBox();
            txtColorAccent = new TextBox();
            chkColorStart = new CheckBox();
            chkColorBorders = new CheckBox();
            chkColorTransparency = new CheckBox();
            gbWallpaper = new GroupBox();
            rbWallDefault = new RadioButton();
            rbWallSolid = new RadioButton();
            txtWallSolid = new TextBox();
            rbWallScript = new RadioButton();
            txtWallScript = new TextBox();
            gbLockScreen = new GroupBox();
            rbLockDefault = new RadioButton();
            rbLockScript = new RadioButton();
            txtLockScript = new TextBox();
            gbLockKeys = new GroupBox();
            rbLockKeysDefault = new RadioButton();
            rbLockKeysConfigure = new RadioButton();
            cmbCapsInitial = new ComboBox();
            cmbCapsBehavior = new ComboBox();
            cmbNumInitial = new ComboBox();
            cmbNumBehavior = new ComboBox();
            cmbScrollInitial = new ComboBox();
            cmbScrollBehavior = new ComboBox();
            gbStickyKeys = new GroupBox();
            rbStickyDefault = new RadioButton();
            rbStickyDisabled = new RadioButton();
            rbStickyCustom = new RadioButton();
            chkSticky1 = new CheckBox();
            chkSticky2 = new CheckBox();
            chkSticky3 = new CheckBox();
            chkSticky4 = new CheckBox();
            chkSticky5 = new CheckBox();
            chkSticky6 = new CheckBox();
            tpScripts = new TabPage();
            gbScriptsSystem = new GroupBox();
            txtSys0 = new TextBox();
            cmbSys0 = new ComboBox();
            txtSys1 = new TextBox();
            cmbSys1 = new ComboBox();
            txtSys2 = new TextBox();
            cmbSys2 = new ComboBox();
            txtSys3 = new TextBox();
            cmbSys3 = new ComboBox();
            gbScriptsDefaultUser = new GroupBox();
            txtDu0 = new TextBox();
            cmbDu0 = new ComboBox();
            txtDu1 = new TextBox();
            cmbDu1 = new ComboBox();
            txtDu2 = new TextBox();
            cmbDu2 = new ComboBox();
            gbScriptsFirstLogon = new GroupBox();
            txtFl0 = new TextBox();
            cmbFl0 = new ComboBox();
            txtFl1 = new TextBox();
            cmbFl1 = new ComboBox();
            txtFl2 = new TextBox();
            cmbFl2 = new ComboBox();
            txtFl3 = new TextBox();
            cmbFl3 = new ComboBox();
            gbScriptsUserOnce = new GroupBox();
            txtUo0 = new TextBox();
            cmbUo0 = new ComboBox();
            txtUo1 = new TextBox();
            cmbUo1 = new ComboBox();
            txtUo2 = new TextBox();
            cmbUo2 = new ComboBox();
            txtUo3 = new TextBox();
            cmbUo3 = new ComboBox();
            chkRestartExplorer = new CheckBox();
            pnlTopBar = new Panel();
            btnExportXml = new Button();
            btnLoadXml = new Button();
            tcMain.SuspendLayout();
            tpGeneral.SuspendLayout();
            gbRegional.SuspendLayout();
            panel1.SuspendLayout();
            gbComputerName.SuspendLayout();
            gbTimeZone.SuspendLayout();
            gbCompactOS.SuspendLayout();
            gbExpress.SuspendLayout();
            tpAccounts.SuspendLayout();
            gbAccounts.SuspendLayout();
            pnlAccGrid.SuspendLayout();
            gbFirstLogon.SuspendLayout();
            gbPassExp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numPassDays).BeginInit();
            gbLockout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numLockThresh).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLockWindow).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numLockDur).BeginInit();
            tpSystemTweaks.SuspendLayout();
            gbSystemTweaks.SuspendLayout();
            tpExplorer.SuspendLayout();
            gbExplorer.SuspendLayout();
            gbDesktopIcons.SuspendLayout();
            pnlDesktopIcons.SuspendLayout();
            gbStartFolders.SuspendLayout();
            pnlStartFolders.SuspendLayout();
            tpVisualsTaskbar.SuspendLayout();
            gbVisualEffects.SuspendLayout();
            pnlCustomEffects.SuspendLayout();
            gbTaskbarSearch.SuspendLayout();
            gbTaskbarIcons.SuspendLayout();
            gbStartMenu.SuspendLayout();
            gbOtherTaskbar.SuspendLayout();
            tpDeployment.SuspendLayout();
            gbPartitioning.SuspendLayout();
            pnlPartUnattended.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numEspSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numRecSize).BeginInit();
            pnlPartCustom.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numInstallDisk).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numInstallPartition).BeginInit();
            gbEdition.SuspendLayout();
            gbImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numImgIndex).BeginInit();
            gbWinPE.SuspendLayout();
            gbWiFi.SuspendLayout();
            gbVM.SuspendLayout();
            tpSecurity.SuspendLayout();
            gbWdac.SuspendLayout();
            pnlWdac.SuspendLayout();
            gbAppLocker.SuspendLayout();
            tpPersonalization.SuspendLayout();
            gbColors.SuspendLayout();
            gbWallpaper.SuspendLayout();
            gbLockScreen.SuspendLayout();
            gbLockKeys.SuspendLayout();
            gbStickyKeys.SuspendLayout();
            tpScripts.SuspendLayout();
            gbScriptsSystem.SuspendLayout();
            gbScriptsDefaultUser.SuspendLayout();
            gbScriptsFirstLogon.SuspendLayout();
            gbScriptsUserOnce.SuspendLayout();
            pnlTopBar.SuspendLayout();
            SuspendLayout();
            // 
            // tcMain
            // 
            tcMain.Controls.Add(tpGeneral);
            tcMain.Controls.Add(tpAccounts);
            tcMain.Controls.Add(tpSystemTweaks);
            tcMain.Controls.Add(tpExplorer);
            tcMain.Controls.Add(tpVisualsTaskbar);
            tcMain.Controls.Add(tpDeployment);
            tcMain.Controls.Add(tpSecurity);
            tcMain.Controls.Add(tpPersonalization);
            tcMain.Controls.Add(tpScripts);
            tcMain.Dock = DockStyle.Fill;
            tcMain.Location = new Point(0, 40);
            tcMain.Name = "tcMain";
            tcMain.SelectedIndex = 0;
            tcMain.Size = new Size(756, 340);
            tcMain.TabIndex = 0;
            // 
            // tpGeneral
            // 
            tpGeneral.AutoScroll = true;
            tpGeneral.BackColor = SystemColors.Control;
            tpGeneral.Controls.Add(gbRegional);
            tpGeneral.Controls.Add(gbComputerName);
            tpGeneral.Controls.Add(gbTimeZone);
            tpGeneral.Controls.Add(gbCompactOS);
            tpGeneral.Controls.Add(gbExpress);
            tpGeneral.Location = new Point(4, 24);
            tpGeneral.Name = "tpGeneral";
            tpGeneral.Padding = new Padding(3);
            tpGeneral.Size = new Size(748, 312);
            tpGeneral.TabIndex = 0;
            tpGeneral.Text = "General & Regional";
            // 
            // gbRegional
            // 
            gbRegional.Controls.Add(panel1);
            gbRegional.Location = new Point(10, 10);
            gbRegional.Name = "gbRegional";
            gbRegional.Size = new Size(700, 270);
            gbRegional.TabIndex = 0;
            gbRegional.TabStop = false;
            gbRegional.Text = "Region and language settings";
            // 
            // panel1
            // 
            panel1.Controls.Add(rbLangUnattended);
            panel1.Controls.Add(lblDisplayLang);
            panel1.Controls.Add(rbLangInteractive);
            panel1.Controls.Add(cmbDisplayLang);
            panel1.Controls.Add(cmbGeoLoc);
            panel1.Controls.Add(chkLang1);
            panel1.Controls.Add(lblGeoLoc);
            panel1.Controls.Add(cmbLocale1);
            panel1.Controls.Add(cmbKeyboard3);
            panel1.Controls.Add(cmbKeyboard1);
            panel1.Controls.Add(cmbLocale3);
            panel1.Controls.Add(chkLang2);
            panel1.Controls.Add(chkLang3);
            panel1.Controls.Add(cmbLocale2);
            panel1.Controls.Add(cmbKeyboard2);
            panel1.Location = new Point(6, 22);
            panel1.Name = "panel1";
            panel1.Size = new Size(688, 242);
            panel1.TabIndex = 15;
            // 
            // rbLangUnattended
            // 
            rbLangUnattended.AutoSize = true;
            rbLangUnattended.Checked = true;
            rbLangUnattended.Location = new Point(3, 3);
            rbLangUnattended.Name = "rbLangUnattended";
            rbLangUnattended.Size = new Size(270, 19);
            rbLangUnattended.TabIndex = 0;
            rbLangUnattended.TabStop = true;
            rbLangUnattended.Text = "Install Windows using these language settings:";
            rbLangUnattended.UseVisualStyleBackColor = true;
            // 
            // lblDisplayLang
            // 
            lblDisplayLang.AutoSize = true;
            lblDisplayLang.Location = new Point(28, 28);
            lblDisplayLang.Name = "lblDisplayLang";
            lblDisplayLang.Size = new Size(151, 15);
            lblDisplayLang.TabIndex = 1;
            lblDisplayLang.Text = "Windows display language:";
            // 
            // rbLangInteractive
            // 
            rbLangInteractive.AutoSize = true;
            rbLangInteractive.Location = new Point(3, 218);
            rbLangInteractive.Name = "rbLangInteractive";
            rbLangInteractive.Size = new Size(342, 19);
            rbLangInteractive.TabIndex = 14;
            rbLangInteractive.Text = "Select language settings interactively during Windows Setup";
            rbLangInteractive.UseVisualStyleBackColor = true;
            // 
            // cmbDisplayLang
            // 
            cmbDisplayLang.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDisplayLang.FlatStyle = FlatStyle.Flat;
            cmbDisplayLang.FormattingEnabled = true;
            cmbDisplayLang.Location = new Point(28, 43);
            cmbDisplayLang.Name = "cmbDisplayLang";
            cmbDisplayLang.Size = new Size(250, 23);
            cmbDisplayLang.TabIndex = 2;
            // 
            // cmbGeoLoc
            // 
            cmbGeoLoc.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbGeoLoc.FlatStyle = FlatStyle.Flat;
            cmbGeoLoc.FormattingEnabled = true;
            cmbGeoLoc.Location = new Point(528, 93);
            cmbGeoLoc.Name = "cmbGeoLoc";
            cmbGeoLoc.Size = new Size(150, 23);
            cmbGeoLoc.TabIndex = 13;
            // 
            // chkLang1
            // 
            chkLang1.AutoSize = true;
            chkLang1.Checked = true;
            chkLang1.CheckState = CheckState.Checked;
            chkLang1.Enabled = false;
            chkLang1.Location = new Point(28, 73);
            chkLang1.Name = "chkLang1";
            chkLang1.Size = new Size(214, 19);
            chkLang1.TabIndex = 3;
            chkLang1.Text = "Specify first language and keyboard";
            chkLang1.UseVisualStyleBackColor = true;
            // 
            // lblGeoLoc
            // 
            lblGeoLoc.AutoSize = true;
            lblGeoLoc.Location = new Point(528, 78);
            lblGeoLoc.Name = "lblGeoLoc";
            lblGeoLoc.Size = new Size(132, 15);
            lblGeoLoc.TabIndex = 12;
            lblGeoLoc.Text = "Home location (GeoID):";
            // 
            // cmbLocale1
            // 
            cmbLocale1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLocale1.FlatStyle = FlatStyle.Flat;
            cmbLocale1.FormattingEnabled = true;
            cmbLocale1.Location = new Point(48, 93);
            cmbLocale1.Name = "cmbLocale1";
            cmbLocale1.Size = new Size(230, 23);
            cmbLocale1.TabIndex = 4;
            // 
            // cmbKeyboard3
            // 
            cmbKeyboard3.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKeyboard3.Enabled = false;
            cmbKeyboard3.FlatStyle = FlatStyle.Flat;
            cmbKeyboard3.FormattingEnabled = true;
            cmbKeyboard3.Location = new Point(288, 193);
            cmbKeyboard3.Name = "cmbKeyboard3";
            cmbKeyboard3.Size = new Size(230, 23);
            cmbKeyboard3.TabIndex = 11;
            // 
            // cmbKeyboard1
            // 
            cmbKeyboard1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKeyboard1.FlatStyle = FlatStyle.Flat;
            cmbKeyboard1.FormattingEnabled = true;
            cmbKeyboard1.Location = new Point(288, 93);
            cmbKeyboard1.Name = "cmbKeyboard1";
            cmbKeyboard1.Size = new Size(230, 23);
            cmbKeyboard1.TabIndex = 5;
            // 
            // cmbLocale3
            // 
            cmbLocale3.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLocale3.Enabled = false;
            cmbLocale3.FlatStyle = FlatStyle.Flat;
            cmbLocale3.FormattingEnabled = true;
            cmbLocale3.Location = new Point(48, 193);
            cmbLocale3.Name = "cmbLocale3";
            cmbLocale3.Size = new Size(230, 23);
            cmbLocale3.TabIndex = 10;
            // 
            // chkLang2
            // 
            chkLang2.AutoSize = true;
            chkLang2.Location = new Point(28, 123);
            chkLang2.Name = "chkLang2";
            chkLang2.Size = new Size(232, 19);
            chkLang2.TabIndex = 6;
            chkLang2.Text = "Specify second language and keyboard";
            chkLang2.UseVisualStyleBackColor = true;
            // 
            // chkLang3
            // 
            chkLang3.AutoSize = true;
            chkLang3.Location = new Point(28, 173);
            chkLang3.Name = "chkLang3";
            chkLang3.Size = new Size(219, 19);
            chkLang3.TabIndex = 9;
            chkLang3.Text = "Specify third language and keyboard";
            chkLang3.UseVisualStyleBackColor = true;
            // 
            // cmbLocale2
            // 
            cmbLocale2.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLocale2.Enabled = false;
            cmbLocale2.FlatStyle = FlatStyle.Flat;
            cmbLocale2.FormattingEnabled = true;
            cmbLocale2.Location = new Point(48, 143);
            cmbLocale2.Name = "cmbLocale2";
            cmbLocale2.Size = new Size(230, 23);
            cmbLocale2.TabIndex = 7;
            // 
            // cmbKeyboard2
            // 
            cmbKeyboard2.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKeyboard2.Enabled = false;
            cmbKeyboard2.FlatStyle = FlatStyle.Flat;
            cmbKeyboard2.FormattingEnabled = true;
            cmbKeyboard2.Location = new Point(288, 143);
            cmbKeyboard2.Name = "cmbKeyboard2";
            cmbKeyboard2.Size = new Size(230, 23);
            cmbKeyboard2.TabIndex = 8;
            // 
            // gbComputerName
            // 
            gbComputerName.Controls.Add(rbCompRandom);
            gbComputerName.Controls.Add(rbCompCustom);
            gbComputerName.Controls.Add(txtCompCustom);
            gbComputerName.Controls.Add(rbCompScript);
            gbComputerName.Controls.Add(txtCompScript);
            gbComputerName.Location = new Point(10, 280);
            gbComputerName.Name = "gbComputerName";
            gbComputerName.Size = new Size(700, 160);
            gbComputerName.TabIndex = 1;
            gbComputerName.TabStop = false;
            gbComputerName.Text = "Computer Name";
            // 
            // rbCompRandom
            // 
            rbCompRandom.AutoSize = true;
            rbCompRandom.Checked = true;
            rbCompRandom.Location = new Point(15, 25);
            rbCompRandom.Name = "rbCompRandom";
            rbCompRandom.Size = new Size(205, 19);
            rbCompRandom.TabIndex = 0;
            rbCompRandom.TabStop = true;
            rbCompRandom.Text = "Random (e.g. DESKTOP-ZFAH8Z2)";
            rbCompRandom.UseVisualStyleBackColor = true;
            // 
            // rbCompCustom
            // 
            rbCompCustom.AutoSize = true;
            rbCompCustom.Location = new Point(15, 50);
            rbCompCustom.Name = "rbCompCustom";
            rbCompCustom.Size = new Size(70, 19);
            rbCompCustom.TabIndex = 1;
            rbCompCustom.Text = "Custom:";
            rbCompCustom.UseVisualStyleBackColor = true;
            // 
            // txtCompCustom
            // 
            txtCompCustom.BorderStyle = BorderStyle.FixedSingle;
            txtCompCustom.Enabled = false;
            txtCompCustom.Location = new Point(100, 49);
            txtCompCustom.Name = "txtCompCustom";
            txtCompCustom.Size = new Size(150, 23);
            txtCompCustom.TabIndex = 2;
            // 
            // rbCompScript
            // 
            rbCompScript.AutoSize = true;
            rbCompScript.Location = new Point(15, 75);
            rbCompScript.Name = "rbCompScript";
            rbCompScript.Size = new Size(119, 19);
            rbCompScript.TabIndex = 3;
            rbCompScript.Text = "PowerShell Script:";
            rbCompScript.UseVisualStyleBackColor = true;
            // 
            // txtCompScript
            // 
            txtCompScript.BorderStyle = BorderStyle.FixedSingle;
            txtCompScript.Enabled = false;
            txtCompScript.Location = new Point(35, 95);
            txtCompScript.Multiline = true;
            txtCompScript.Name = "txtCompScript";
            txtCompScript.Size = new Size(659, 59);
            txtCompScript.TabIndex = 4;
            txtCompScript.Text = "return 'DESKTOP-{0:D3}' -f ( Get-Random -Minimum 0 -Maximum 999 );";
            // 
            // gbTimeZone
            // 
            gbTimeZone.Controls.Add(rbTimeImplicit);
            gbTimeZone.Controls.Add(rbTimeExplicit);
            gbTimeZone.Controls.Add(cmbTimeZone);
            gbTimeZone.Location = new Point(10, 450);
            gbTimeZone.Name = "gbTimeZone";
            gbTimeZone.Size = new Size(700, 80);
            gbTimeZone.TabIndex = 2;
            gbTimeZone.TabStop = false;
            gbTimeZone.Text = "Time Zone";
            // 
            // rbTimeImplicit
            // 
            rbTimeImplicit.AutoSize = true;
            rbTimeImplicit.Checked = true;
            rbTimeImplicit.Location = new Point(15, 25);
            rbTimeImplicit.Name = "rbTimeImplicit";
            rbTimeImplicit.Size = new Size(273, 19);
            rbTimeImplicit.TabIndex = 0;
            rbTimeImplicit.TabStop = true;
            rbTimeImplicit.Text = "Implicit (Determine based on language/region)";
            rbTimeImplicit.UseVisualStyleBackColor = true;
            // 
            // rbTimeExplicit
            // 
            rbTimeExplicit.AutoSize = true;
            rbTimeExplicit.Location = new Point(15, 50);
            rbTimeExplicit.Name = "rbTimeExplicit";
            rbTimeExplicit.Size = new Size(65, 19);
            rbTimeExplicit.TabIndex = 1;
            rbTimeExplicit.Text = "Explicit:";
            rbTimeExplicit.UseVisualStyleBackColor = true;
            // 
            // cmbTimeZone
            // 
            cmbTimeZone.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTimeZone.Enabled = false;
            cmbTimeZone.FlatStyle = FlatStyle.Flat;
            cmbTimeZone.FormattingEnabled = true;
            cmbTimeZone.Location = new Point(100, 49);
            cmbTimeZone.Name = "cmbTimeZone";
            cmbTimeZone.Size = new Size(350, 23);
            cmbTimeZone.TabIndex = 2;
            // 
            // gbCompactOS
            // 
            gbCompactOS.Controls.Add(rbCompactDefault);
            gbCompactOS.Controls.Add(rbCompactAlways);
            gbCompactOS.Controls.Add(rbCompactNever);
            gbCompactOS.Location = new Point(10, 540);
            gbCompactOS.Name = "gbCompactOS";
            gbCompactOS.Size = new Size(340, 100);
            gbCompactOS.TabIndex = 3;
            gbCompactOS.TabStop = false;
            gbCompactOS.Text = "Compact OS";
            // 
            // rbCompactDefault
            // 
            rbCompactDefault.AutoSize = true;
            rbCompactDefault.Checked = true;
            rbCompactDefault.Location = new Point(15, 25);
            rbCompactDefault.Name = "rbCompactDefault";
            rbCompactDefault.Size = new Size(180, 19);
            rbCompactDefault.TabIndex = 0;
            rbCompactDefault.TabStop = true;
            rbCompactDefault.Text = "Default (Let Windows decide)";
            rbCompactDefault.UseVisualStyleBackColor = true;
            // 
            // rbCompactAlways
            // 
            rbCompactAlways.AutoSize = true;
            rbCompactAlways.Location = new Point(15, 50);
            rbCompactAlways.Name = "rbCompactAlways";
            rbCompactAlways.Size = new Size(62, 19);
            rbCompactAlways.TabIndex = 1;
            rbCompactAlways.Text = "Always";
            rbCompactAlways.UseVisualStyleBackColor = true;
            // 
            // rbCompactNever
            // 
            rbCompactNever.AutoSize = true;
            rbCompactNever.Location = new Point(15, 75);
            rbCompactNever.Name = "rbCompactNever";
            rbCompactNever.Size = new Size(56, 19);
            rbCompactNever.TabIndex = 2;
            rbCompactNever.Text = "Never";
            rbCompactNever.UseVisualStyleBackColor = true;
            // 
            // gbExpress
            // 
            gbExpress.Controls.Add(rbExpressDisable);
            gbExpress.Controls.Add(rbExpressEnable);
            gbExpress.Controls.Add(rbExpressInteractive);
            gbExpress.Location = new Point(360, 540);
            gbExpress.Name = "gbExpress";
            gbExpress.Size = new Size(350, 100);
            gbExpress.TabIndex = 4;
            gbExpress.TabStop = false;
            gbExpress.Text = "Express Settings (Telemetry)";
            // 
            // rbExpressDisable
            // 
            rbExpressDisable.AutoSize = true;
            rbExpressDisable.Checked = true;
            rbExpressDisable.Location = new Point(15, 25);
            rbExpressDisable.Name = "rbExpressDisable";
            rbExpressDisable.Size = new Size(163, 19);
            rbExpressDisable.TabIndex = 0;
            rbExpressDisable.TabStop = true;
            rbExpressDisable.Text = "Disable All (Privacy Focus)";
            rbExpressDisable.UseVisualStyleBackColor = true;
            // 
            // rbExpressEnable
            // 
            rbExpressEnable.AutoSize = true;
            rbExpressEnable.Location = new Point(15, 50);
            rbExpressEnable.Name = "rbExpressEnable";
            rbExpressEnable.Size = new Size(77, 19);
            rbExpressEnable.TabIndex = 1;
            rbExpressEnable.Text = "Enable All";
            rbExpressEnable.UseVisualStyleBackColor = true;
            // 
            // rbExpressInteractive
            // 
            rbExpressInteractive.AutoSize = true;
            rbExpressInteractive.Location = new Point(15, 75);
            rbExpressInteractive.Name = "rbExpressInteractive";
            rbExpressInteractive.Size = new Size(151, 19);
            rbExpressInteractive.TabIndex = 2;
            rbExpressInteractive.Text = "Interactive during Setup";
            rbExpressInteractive.UseVisualStyleBackColor = true;
            // 
            // tpAccounts
            // 
            tpAccounts.AutoScroll = true;
            tpAccounts.BackColor = SystemColors.Control;
            tpAccounts.Controls.Add(gbAccounts);
            tpAccounts.Controls.Add(gbFirstLogon);
            tpAccounts.Controls.Add(gbPassExp);
            tpAccounts.Controls.Add(gbLockout);
            tpAccounts.Location = new Point(4, 24);
            tpAccounts.Name = "tpAccounts";
            tpAccounts.Padding = new Padding(3);
            tpAccounts.Size = new Size(748, 312);
            tpAccounts.TabIndex = 1;
            tpAccounts.Text = "Accounts & Security";
            // 
            // gbAccounts
            // 
            gbAccounts.Controls.Add(rbAccUnattended);
            gbAccounts.Controls.Add(pnlAccGrid);
            gbAccounts.Controls.Add(rbAccInteractive);
            gbAccounts.Controls.Add(rbAccInteractiveLocal);
            gbAccounts.Location = new Point(10, 10);
            gbAccounts.Name = "gbAccounts";
            gbAccounts.Size = new Size(715, 240);
            gbAccounts.TabIndex = 0;
            gbAccounts.TabStop = false;
            gbAccounts.Text = "User Accounts";
            // 
            // rbAccUnattended
            // 
            rbAccUnattended.AutoSize = true;
            rbAccUnattended.Checked = true;
            rbAccUnattended.Location = new Point(15, 25);
            rbAccUnattended.Name = "rbAccUnattended";
            rbAccUnattended.Size = new Size(253, 19);
            rbAccUnattended.TabIndex = 0;
            rbAccUnattended.TabStop = true;
            rbAccUnattended.Text = "Create local offline accounts automatically:";
            rbAccUnattended.UseVisualStyleBackColor = true;
            // 
            // pnlAccGrid
            // 
            pnlAccGrid.Controls.Add(lblGridName);
            pnlAccGrid.Controls.Add(lblGridDisp);
            pnlAccGrid.Controls.Add(lblGridPass);
            pnlAccGrid.Controls.Add(lblGridGroup);
            pnlAccGrid.Controls.Add(txtAccName0);
            pnlAccGrid.Controls.Add(txtAccDisp0);
            pnlAccGrid.Controls.Add(txtAccPass0);
            pnlAccGrid.Controls.Add(cmbAccGroup0);
            pnlAccGrid.Controls.Add(txtAccName1);
            pnlAccGrid.Controls.Add(txtAccDisp1);
            pnlAccGrid.Controls.Add(txtAccPass1);
            pnlAccGrid.Controls.Add(cmbAccGroup1);
            pnlAccGrid.Controls.Add(txtAccName2);
            pnlAccGrid.Controls.Add(txtAccDisp2);
            pnlAccGrid.Controls.Add(txtAccPass2);
            pnlAccGrid.Controls.Add(cmbAccGroup2);
            pnlAccGrid.Controls.Add(txtAccName3);
            pnlAccGrid.Controls.Add(txtAccDisp3);
            pnlAccGrid.Controls.Add(txtAccPass3);
            pnlAccGrid.Controls.Add(cmbAccGroup3);
            pnlAccGrid.Controls.Add(txtAccName4);
            pnlAccGrid.Controls.Add(txtAccDisp4);
            pnlAccGrid.Controls.Add(txtAccPass4);
            pnlAccGrid.Controls.Add(cmbAccGroup4);
            pnlAccGrid.Location = new Point(35, 45);
            pnlAccGrid.Name = "pnlAccGrid";
            pnlAccGrid.Size = new Size(650, 140);
            pnlAccGrid.TabIndex = 1;
            // 
            // lblGridName
            // 
            lblGridName.Location = new Point(0, 0);
            lblGridName.Name = "lblGridName";
            lblGridName.Size = new Size(120, 15);
            lblGridName.TabIndex = 0;
            lblGridName.Text = "Account Name";
            // 
            // lblGridDisp
            // 
            lblGridDisp.Location = new Point(130, 0);
            lblGridDisp.Name = "lblGridDisp";
            lblGridDisp.Size = new Size(120, 15);
            lblGridDisp.TabIndex = 1;
            lblGridDisp.Text = "Display Name";
            // 
            // lblGridPass
            // 
            lblGridPass.Location = new Point(260, 0);
            lblGridPass.Name = "lblGridPass";
            lblGridPass.Size = new Size(120, 15);
            lblGridPass.TabIndex = 2;
            lblGridPass.Text = "Password";
            // 
            // lblGridGroup
            // 
            lblGridGroup.Location = new Point(390, 0);
            lblGridGroup.Name = "lblGridGroup";
            lblGridGroup.Size = new Size(120, 15);
            lblGridGroup.TabIndex = 3;
            lblGridGroup.Text = "Group";
            // 
            // txtAccName0
            // 
            txtAccName0.BorderStyle = BorderStyle.FixedSingle;
            txtAccName0.Location = new Point(0, 20);
            txtAccName0.Name = "txtAccName0";
            txtAccName0.Size = new Size(120, 23);
            txtAccName0.TabIndex = 4;
            txtAccName0.Text = "Admin";
            // 
            // txtAccDisp0
            // 
            txtAccDisp0.BorderStyle = BorderStyle.FixedSingle;
            txtAccDisp0.Location = new Point(130, 20);
            txtAccDisp0.Name = "txtAccDisp0";
            txtAccDisp0.Size = new Size(120, 23);
            txtAccDisp0.TabIndex = 5;
            // 
            // txtAccPass0
            // 
            txtAccPass0.BorderStyle = BorderStyle.FixedSingle;
            txtAccPass0.Location = new Point(260, 20);
            txtAccPass0.Name = "txtAccPass0";
            txtAccPass0.Size = new Size(120, 23);
            txtAccPass0.TabIndex = 6;
            txtAccPass0.UseSystemPasswordChar = true;
            // 
            // cmbAccGroup0
            // 
            cmbAccGroup0.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccGroup0.FormattingEnabled = true;
            cmbAccGroup0.Items.AddRange(new object[] { "Administrators", "Users" });
            cmbAccGroup0.Location = new Point(390, 20);
            cmbAccGroup0.Name = "cmbAccGroup0";
            cmbAccGroup0.Size = new Size(120, 23);
            cmbAccGroup0.TabIndex = 7;
            // 
            // txtAccName1
            // 
            txtAccName1.BorderStyle = BorderStyle.FixedSingle;
            txtAccName1.Location = new Point(0, 44);
            txtAccName1.Name = "txtAccName1";
            txtAccName1.Size = new Size(120, 23);
            txtAccName1.TabIndex = 8;
            txtAccName1.Text = "User";
            // 
            // txtAccDisp1
            // 
            txtAccDisp1.BorderStyle = BorderStyle.FixedSingle;
            txtAccDisp1.Location = new Point(130, 44);
            txtAccDisp1.Name = "txtAccDisp1";
            txtAccDisp1.Size = new Size(120, 23);
            txtAccDisp1.TabIndex = 9;
            // 
            // txtAccPass1
            // 
            txtAccPass1.BorderStyle = BorderStyle.FixedSingle;
            txtAccPass1.Location = new Point(260, 44);
            txtAccPass1.Name = "txtAccPass1";
            txtAccPass1.Size = new Size(120, 23);
            txtAccPass1.TabIndex = 10;
            txtAccPass1.UseSystemPasswordChar = true;
            // 
            // cmbAccGroup1
            // 
            cmbAccGroup1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccGroup1.FormattingEnabled = true;
            cmbAccGroup1.Items.AddRange(new object[] { "Administrators", "Users" });
            cmbAccGroup1.Location = new Point(390, 44);
            cmbAccGroup1.Name = "cmbAccGroup1";
            cmbAccGroup1.Size = new Size(120, 23);
            cmbAccGroup1.TabIndex = 11;
            // 
            // txtAccName2
            // 
            txtAccName2.BorderStyle = BorderStyle.FixedSingle;
            txtAccName2.Location = new Point(0, 68);
            txtAccName2.Name = "txtAccName2";
            txtAccName2.Size = new Size(120, 23);
            txtAccName2.TabIndex = 12;
            // 
            // txtAccDisp2
            // 
            txtAccDisp2.BorderStyle = BorderStyle.FixedSingle;
            txtAccDisp2.Location = new Point(130, 68);
            txtAccDisp2.Name = "txtAccDisp2";
            txtAccDisp2.Size = new Size(120, 23);
            txtAccDisp2.TabIndex = 13;
            // 
            // txtAccPass2
            // 
            txtAccPass2.BorderStyle = BorderStyle.FixedSingle;
            txtAccPass2.Location = new Point(260, 68);
            txtAccPass2.Name = "txtAccPass2";
            txtAccPass2.Size = new Size(120, 23);
            txtAccPass2.TabIndex = 14;
            txtAccPass2.UseSystemPasswordChar = true;
            // 
            // cmbAccGroup2
            // 
            cmbAccGroup2.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccGroup2.FormattingEnabled = true;
            cmbAccGroup2.Items.AddRange(new object[] { "Administrators", "Users" });
            cmbAccGroup2.Location = new Point(390, 68);
            cmbAccGroup2.Name = "cmbAccGroup2";
            cmbAccGroup2.Size = new Size(120, 23);
            cmbAccGroup2.TabIndex = 15;
            // 
            // txtAccName3
            // 
            txtAccName3.BorderStyle = BorderStyle.FixedSingle;
            txtAccName3.Location = new Point(0, 92);
            txtAccName3.Name = "txtAccName3";
            txtAccName3.Size = new Size(120, 23);
            txtAccName3.TabIndex = 16;
            // 
            // txtAccDisp3
            // 
            txtAccDisp3.BorderStyle = BorderStyle.FixedSingle;
            txtAccDisp3.Location = new Point(130, 92);
            txtAccDisp3.Name = "txtAccDisp3";
            txtAccDisp3.Size = new Size(120, 23);
            txtAccDisp3.TabIndex = 17;
            // 
            // txtAccPass3
            // 
            txtAccPass3.BorderStyle = BorderStyle.FixedSingle;
            txtAccPass3.Location = new Point(260, 92);
            txtAccPass3.Name = "txtAccPass3";
            txtAccPass3.Size = new Size(120, 23);
            txtAccPass3.TabIndex = 18;
            txtAccPass3.UseSystemPasswordChar = true;
            // 
            // cmbAccGroup3
            // 
            cmbAccGroup3.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccGroup3.FormattingEnabled = true;
            cmbAccGroup3.Items.AddRange(new object[] { "Administrators", "Users" });
            cmbAccGroup3.Location = new Point(390, 92);
            cmbAccGroup3.Name = "cmbAccGroup3";
            cmbAccGroup3.Size = new Size(120, 23);
            cmbAccGroup3.TabIndex = 19;
            // 
            // txtAccName4
            // 
            txtAccName4.BorderStyle = BorderStyle.FixedSingle;
            txtAccName4.Location = new Point(0, 116);
            txtAccName4.Name = "txtAccName4";
            txtAccName4.Size = new Size(120, 23);
            txtAccName4.TabIndex = 20;
            // 
            // txtAccDisp4
            // 
            txtAccDisp4.BorderStyle = BorderStyle.FixedSingle;
            txtAccDisp4.Location = new Point(130, 116);
            txtAccDisp4.Name = "txtAccDisp4";
            txtAccDisp4.Size = new Size(120, 23);
            txtAccDisp4.TabIndex = 21;
            // 
            // txtAccPass4
            // 
            txtAccPass4.BorderStyle = BorderStyle.FixedSingle;
            txtAccPass4.Location = new Point(260, 116);
            txtAccPass4.Name = "txtAccPass4";
            txtAccPass4.Size = new Size(120, 23);
            txtAccPass4.TabIndex = 22;
            txtAccPass4.UseSystemPasswordChar = true;
            // 
            // cmbAccGroup4
            // 
            cmbAccGroup4.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAccGroup4.FormattingEnabled = true;
            cmbAccGroup4.Items.AddRange(new object[] { "Administrators", "Users" });
            cmbAccGroup4.Location = new Point(390, 116);
            cmbAccGroup4.Name = "cmbAccGroup4";
            cmbAccGroup4.Size = new Size(120, 23);
            cmbAccGroup4.TabIndex = 23;
            // 
            // rbAccInteractive
            // 
            rbAccInteractive.AutoSize = true;
            rbAccInteractive.Location = new Point(15, 190);
            rbAccInteractive.Name = "rbAccInteractive";
            rbAccInteractive.Size = new Size(250, 19);
            rbAccInteractive.TabIndex = 2;
            rbAccInteractive.Text = "Add Microsoft online account interactively";
            rbAccInteractive.UseVisualStyleBackColor = true;
            // 
            // rbAccInteractiveLocal
            // 
            rbAccInteractiveLocal.AutoSize = true;
            rbAccInteractiveLocal.Location = new Point(15, 210);
            rbAccInteractiveLocal.Name = "rbAccInteractiveLocal";
            rbAccInteractiveLocal.Size = new Size(225, 19);
            rbAccInteractiveLocal.TabIndex = 3;
            rbAccInteractiveLocal.Text = "Add local offline account interactively";
            rbAccInteractiveLocal.UseVisualStyleBackColor = true;
            // 
            // gbFirstLogon
            // 
            gbFirstLogon.Controls.Add(rbLogonOwn);
            gbFirstLogon.Controls.Add(rbLogonBuiltin);
            gbFirstLogon.Controls.Add(txtLogonBuiltinPass);
            gbFirstLogon.Controls.Add(rbLogonNone);
            gbFirstLogon.Controls.Add(chkObscure);
            gbFirstLogon.Location = new Point(10, 260);
            gbFirstLogon.Name = "gbFirstLogon";
            gbFirstLogon.Size = new Size(715, 120);
            gbFirstLogon.TabIndex = 1;
            gbFirstLogon.TabStop = false;
            gbFirstLogon.Text = "First Logon & AutoLogon";
            // 
            // rbLogonOwn
            // 
            rbLogonOwn.AutoSize = true;
            rbLogonOwn.Checked = true;
            rbLogonOwn.Location = new Point(15, 25);
            rbLogonOwn.Name = "rbLogonOwn";
            rbLogonOwn.Size = new Size(313, 19);
            rbLogonOwn.TabIndex = 0;
            rbLogonOwn.TabStop = true;
            rbLogonOwn.Text = "Logon to the first administrator account created above";
            rbLogonOwn.UseVisualStyleBackColor = true;
            // 
            // rbLogonBuiltin
            // 
            rbLogonBuiltin.AutoSize = true;
            rbLogonBuiltin.Location = new Point(15, 50);
            rbLogonBuiltin.Name = "rbLogonBuiltin";
            rbLogonBuiltin.Size = new Size(349, 19);
            rbLogonBuiltin.TabIndex = 1;
            rbLogonBuiltin.Text = "Activate built-in 'Administrator' account and set password to:";
            rbLogonBuiltin.UseVisualStyleBackColor = true;
            // 
            // txtLogonBuiltinPass
            // 
            txtLogonBuiltinPass.BorderStyle = BorderStyle.FixedSingle;
            txtLogonBuiltinPass.Enabled = false;
            txtLogonBuiltinPass.Location = new Point(365, 49);
            txtLogonBuiltinPass.Name = "txtLogonBuiltinPass";
            txtLogonBuiltinPass.Size = new Size(120, 23);
            txtLogonBuiltinPass.TabIndex = 2;
            txtLogonBuiltinPass.UseSystemPasswordChar = true;
            // 
            // rbLogonNone
            // 
            rbLogonNone.AutoSize = true;
            rbLogonNone.Location = new Point(15, 75);
            rbLogonNone.Name = "rbLogonNone";
            rbLogonNone.Size = new Size(122, 19);
            rbLogonNone.TabIndex = 3;
            rbLogonNone.Text = "Do not auto logon";
            rbLogonNone.UseVisualStyleBackColor = true;
            // 
            // chkObscure
            // 
            chkObscure.AutoSize = true;
            chkObscure.Checked = true;
            chkObscure.CheckState = CheckState.Checked;
            chkObscure.Location = new Point(15, 100);
            chkObscure.Name = "chkObscure";
            chkObscure.Size = new Size(233, 19);
            chkObscure.TabIndex = 4;
            chkObscure.Text = "Obscure passwords in XML with Base64";
            chkObscure.UseVisualStyleBackColor = true;
            // 
            // gbPassExp
            // 
            gbPassExp.Controls.Add(rbPassUnlimited);
            gbPassExp.Controls.Add(rbPassDefault);
            gbPassExp.Controls.Add(rbPassCustom);
            gbPassExp.Controls.Add(numPassDays);
            gbPassExp.Location = new Point(10, 390);
            gbPassExp.Name = "gbPassExp";
            gbPassExp.Size = new Size(340, 104);
            gbPassExp.TabIndex = 2;
            gbPassExp.TabStop = false;
            gbPassExp.Text = "Password Expiration";
            // 
            // rbPassUnlimited
            // 
            rbPassUnlimited.AutoSize = true;
            rbPassUnlimited.Checked = true;
            rbPassUnlimited.Location = new Point(15, 25);
            rbPassUnlimited.Name = "rbPassUnlimited";
            rbPassUnlimited.Size = new Size(158, 19);
            rbPassUnlimited.TabIndex = 0;
            rbPassUnlimited.TabStop = true;
            rbPassUnlimited.Text = "Unlimited (Do not expire)";
            rbPassUnlimited.UseVisualStyleBackColor = true;
            // 
            // rbPassDefault
            // 
            rbPassDefault.AutoSize = true;
            rbPassDefault.Location = new Point(15, 50);
            rbPassDefault.Name = "rbPassDefault";
            rbPassDefault.Size = new Size(113, 19);
            rbPassDefault.TabIndex = 1;
            rbPassDefault.Text = "Default (42 days)";
            rbPassDefault.UseVisualStyleBackColor = true;
            // 
            // rbPassCustom
            // 
            rbPassCustom.AutoSize = true;
            rbPassCustom.Location = new Point(15, 75);
            rbPassCustom.Name = "rbPassCustom";
            rbPassCustom.Size = new Size(97, 19);
            rbPassCustom.TabIndex = 2;
            rbPassCustom.Text = "Custom days:";
            rbPassCustom.UseVisualStyleBackColor = true;
            // 
            // numPassDays
            // 
            numPassDays.Enabled = false;
            numPassDays.Location = new Point(115, 75);
            numPassDays.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numPassDays.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPassDays.Name = "numPassDays";
            numPassDays.Size = new Size(50, 23);
            numPassDays.TabIndex = 3;
            numPassDays.Value = new decimal(new int[] { 42, 0, 0, 0 });
            // 
            // gbLockout
            // 
            gbLockout.Controls.Add(rbLockoutDefault);
            gbLockout.Controls.Add(rbLockoutDisable);
            gbLockout.Controls.Add(rbLockoutCustom);
            gbLockout.Controls.Add(lblLockThresh);
            gbLockout.Controls.Add(numLockThresh);
            gbLockout.Controls.Add(lblLockWindow);
            gbLockout.Controls.Add(numLockWindow);
            gbLockout.Controls.Add(lblLockDur);
            gbLockout.Controls.Add(numLockDur);
            gbLockout.Location = new Point(360, 390);
            gbLockout.Name = "gbLockout";
            gbLockout.Size = new Size(365, 104);
            gbLockout.TabIndex = 3;
            gbLockout.TabStop = false;
            gbLockout.Text = "Account Lockout Policy";
            // 
            // rbLockoutDefault
            // 
            rbLockoutDefault.AutoSize = true;
            rbLockoutDefault.Checked = true;
            rbLockoutDefault.Location = new Point(15, 25);
            rbLockoutDefault.Name = "rbLockoutDefault";
            rbLockoutDefault.Size = new Size(205, 19);
            rbLockoutDefault.TabIndex = 0;
            rbLockoutDefault.TabStop = true;
            rbLockoutDefault.Text = "Default (10 attempts / 10 minutes)";
            rbLockoutDefault.UseVisualStyleBackColor = true;
            // 
            // rbLockoutDisable
            // 
            rbLockoutDisable.AutoSize = true;
            rbLockoutDisable.Location = new Point(15, 50);
            rbLockoutDisable.Name = "rbLockoutDisable";
            rbLockoutDisable.Size = new Size(70, 19);
            rbLockoutDisable.TabIndex = 1;
            rbLockoutDisable.Text = "Disabled";
            rbLockoutDisable.UseVisualStyleBackColor = true;
            // 
            // rbLockoutCustom
            // 
            rbLockoutCustom.AutoSize = true;
            rbLockoutCustom.Location = new Point(15, 75);
            rbLockoutCustom.Name = "rbLockoutCustom";
            rbLockoutCustom.Size = new Size(70, 19);
            rbLockoutCustom.TabIndex = 2;
            rbLockoutCustom.Text = "Custom:";
            rbLockoutCustom.UseVisualStyleBackColor = true;
            // 
            // lblLockThresh
            // 
            lblLockThresh.AutoSize = true;
            lblLockThresh.Location = new Point(83, 77);
            lblLockThresh.Name = "lblLockThresh";
            lblLockThresh.Size = new Size(33, 15);
            lblLockThresh.TabIndex = 3;
            lblLockThresh.Text = "Fails:";
            // 
            // numLockThresh
            // 
            numLockThresh.Enabled = false;
            numLockThresh.Location = new Point(118, 75);
            numLockThresh.Maximum = new decimal(new int[] { 999, 0, 0, 0 });
            numLockThresh.Name = "numLockThresh";
            numLockThresh.Size = new Size(40, 23);
            numLockThresh.TabIndex = 4;
            numLockThresh.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblLockWindow
            // 
            lblLockWindow.AutoSize = true;
            lblLockWindow.Location = new Point(163, 77);
            lblLockWindow.Name = "lblLockWindow";
            lblLockWindow.Size = new Size(53, 15);
            lblLockWindow.TabIndex = 5;
            lblLockWindow.Text = "Win (m):";
            // 
            // numLockWindow
            // 
            numLockWindow.Enabled = false;
            numLockWindow.Location = new Point(218, 75);
            numLockWindow.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numLockWindow.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numLockWindow.Name = "numLockWindow";
            numLockWindow.Size = new Size(40, 23);
            numLockWindow.TabIndex = 6;
            numLockWindow.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblLockDur
            // 
            lblLockDur.AutoSize = true;
            lblLockDur.Location = new Point(263, 77);
            lblLockDur.Name = "lblLockDur";
            lblLockDur.Size = new Size(51, 15);
            lblLockDur.TabIndex = 7;
            lblLockDur.Text = "Dur (m):";
            // 
            // numLockDur
            // 
            numLockDur.Enabled = false;
            numLockDur.Location = new Point(318, 75);
            numLockDur.Maximum = new decimal(new int[] { 99999, 0, 0, 0 });
            numLockDur.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numLockDur.Name = "numLockDur";
            numLockDur.Size = new Size(40, 23);
            numLockDur.TabIndex = 8;
            numLockDur.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // tpSystemTweaks
            // 
            tpSystemTweaks.AutoScroll = true;
            tpSystemTweaks.BackColor = SystemColors.Control;
            tpSystemTweaks.Controls.Add(gbSystemTweaks);
            tpSystemTweaks.Location = new Point(4, 24);
            tpSystemTweaks.Name = "tpSystemTweaks";
            tpSystemTweaks.Padding = new Padding(3);
            tpSystemTweaks.Size = new Size(748, 312);
            tpSystemTweaks.TabIndex = 2;
            tpSystemTweaks.Text = "System Tweaks";
            // 
            // gbSystemTweaks
            // 
            gbSystemTweaks.Controls.Add(chkDisableDefender);
            gbSystemTweaks.Controls.Add(chkDisableWindowsUpdate);
            gbSystemTweaks.Controls.Add(chkDisableUac);
            gbSystemTweaks.Controls.Add(chkDisableSac);
            gbSystemTweaks.Controls.Add(chkDisableSmartScreen);
            gbSystemTweaks.Controls.Add(chkDisableFastStartup);
            gbSystemTweaks.Controls.Add(chkDisableSystemRestore);
            gbSystemTweaks.Controls.Add(chkEnableLongPaths);
            gbSystemTweaks.Controls.Add(chkEnableRemoteDesktop);
            gbSystemTweaks.Controls.Add(chkHardenAcls);
            gbSystemTweaks.Controls.Add(chkDeleteJunctions);
            gbSystemTweaks.Controls.Add(chkAllowPowerShell);
            gbSystemTweaks.Controls.Add(chkDisableLastAccess);
            gbSystemTweaks.Controls.Add(chkPreventAutoReboot);
            gbSystemTweaks.Controls.Add(chkTurnOffSystemSounds);
            gbSystemTweaks.Controls.Add(chkDisableAppSuggestions);
            gbSystemTweaks.Controls.Add(chkPreventDeviceEncryption);
            gbSystemTweaks.Controls.Add(chkHideEdgeFre);
            gbSystemTweaks.Controls.Add(chkDisableEdgeStartupBoost);
            gbSystemTweaks.Controls.Add(chkMakeEdgeUninstallable);
            gbSystemTweaks.Controls.Add(chkDisablePointerPrecision);
            gbSystemTweaks.Controls.Add(chkDisableCoreIsolation);
            gbSystemTweaks.Controls.Add(chkDeleteWindowsOld);
            gbSystemTweaks.Controls.Add(chkDisableAutoRestartSignOn);
            gbSystemTweaks.Controls.Add(chkDisableWpbt);
            gbSystemTweaks.Controls.Add(chkProcessAudit);
            gbSystemTweaks.Controls.Add(chkProcessAuditCmdLine);
            gbSystemTweaks.Controls.Add(chkBypassRequirements);
            gbSystemTweaks.Controls.Add(chkBypassNetwork);
            gbSystemTweaks.Controls.Add(chkHidePowerShell);
            gbSystemTweaks.Location = new Point(10, 10);
            gbSystemTweaks.Name = "gbSystemTweaks";
            gbSystemTweaks.Size = new Size(715, 460);
            gbSystemTweaks.TabIndex = 0;
            gbSystemTweaks.TabStop = false;
            gbSystemTweaks.Text = "System Tweaks";
            // 
            // chkDisableDefender
            // 
            chkDisableDefender.AutoSize = true;
            chkDisableDefender.Location = new Point(15, 25);
            chkDisableDefender.Name = "chkDisableDefender";
            chkDisableDefender.Size = new Size(167, 19);
            chkDisableDefender.TabIndex = 0;
            chkDisableDefender.Text = "Disable Windows Defender";
            chkDisableDefender.UseVisualStyleBackColor = true;
            // 
            // chkDisableWindowsUpdate
            // 
            chkDisableWindowsUpdate.AutoSize = true;
            chkDisableWindowsUpdate.Location = new Point(15, 50);
            chkDisableWindowsUpdate.Name = "chkDisableWindowsUpdate";
            chkDisableWindowsUpdate.Size = new Size(157, 19);
            chkDisableWindowsUpdate.TabIndex = 1;
            chkDisableWindowsUpdate.Text = "Disable Windows Update";
            chkDisableWindowsUpdate.UseVisualStyleBackColor = true;
            // 
            // chkDisableUac
            // 
            chkDisableUac.AutoSize = true;
            chkDisableUac.Location = new Point(15, 75);
            chkDisableUac.Name = "chkDisableUac";
            chkDisableUac.Size = new Size(216, 19);
            chkDisableUac.TabIndex = 2;
            chkDisableUac.Text = "Disable User Account Control (UAC)";
            chkDisableUac.UseVisualStyleBackColor = true;
            // 
            // chkDisableSac
            // 
            chkDisableSac.AutoSize = true;
            chkDisableSac.Location = new Point(15, 100);
            chkDisableSac.Name = "chkDisableSac";
            chkDisableSac.Size = new Size(166, 19);
            chkDisableSac.TabIndex = 3;
            chkDisableSac.Text = "Disable Smart App Control";
            chkDisableSac.UseVisualStyleBackColor = true;
            // 
            // chkDisableSmartScreen
            // 
            chkDisableSmartScreen.AutoSize = true;
            chkDisableSmartScreen.Location = new Point(15, 125);
            chkDisableSmartScreen.Name = "chkDisableSmartScreen";
            chkDisableSmartScreen.Size = new Size(229, 19);
            chkDisableSmartScreen.TabIndex = 4;
            chkDisableSmartScreen.Text = "Disable SmartScreen in Windows/Edge";
            chkDisableSmartScreen.UseVisualStyleBackColor = true;
            // 
            // chkDisableFastStartup
            // 
            chkDisableFastStartup.AutoSize = true;
            chkDisableFastStartup.Location = new Point(15, 150);
            chkDisableFastStartup.Name = "chkDisableFastStartup";
            chkDisableFastStartup.Size = new Size(129, 19);
            chkDisableFastStartup.TabIndex = 5;
            chkDisableFastStartup.Text = "Disable Fast Startup";
            chkDisableFastStartup.UseVisualStyleBackColor = true;
            // 
            // chkDisableSystemRestore
            // 
            chkDisableSystemRestore.AutoSize = true;
            chkDisableSystemRestore.Location = new Point(15, 175);
            chkDisableSystemRestore.Name = "chkDisableSystemRestore";
            chkDisableSystemRestore.Size = new Size(248, 19);
            chkDisableSystemRestore.TabIndex = 6;
            chkDisableSystemRestore.Text = "Disable System Protection/System Restore";
            chkDisableSystemRestore.UseVisualStyleBackColor = true;
            // 
            // chkEnableLongPaths
            // 
            chkEnableLongPaths.AutoSize = true;
            chkEnableLongPaths.Location = new Point(15, 200);
            chkEnableLongPaths.Name = "chkEnableLongPaths";
            chkEnableLongPaths.Size = new Size(120, 19);
            chkEnableLongPaths.TabIndex = 7;
            chkEnableLongPaths.Text = "Enable long paths";
            chkEnableLongPaths.UseVisualStyleBackColor = true;
            // 
            // chkEnableRemoteDesktop
            // 
            chkEnableRemoteDesktop.AutoSize = true;
            chkEnableRemoteDesktop.Location = new Point(15, 225);
            chkEnableRemoteDesktop.Name = "chkEnableRemoteDesktop";
            chkEnableRemoteDesktop.Size = new Size(228, 19);
            chkEnableRemoteDesktop.TabIndex = 8;
            chkEnableRemoteDesktop.Text = "Enable Remote Desktop services (RDP)";
            chkEnableRemoteDesktop.UseVisualStyleBackColor = true;
            // 
            // chkHardenAcls
            // 
            chkHardenAcls.AutoSize = true;
            chkHardenAcls.Location = new Point(15, 250);
            chkHardenAcls.Name = "chkHardenAcls";
            chkHardenAcls.Size = new Size(95, 19);
            chkHardenAcls.TabIndex = 9;
            chkHardenAcls.Text = "Harden ACLs";
            chkHardenAcls.UseVisualStyleBackColor = true;
            // 
            // chkDeleteJunctions
            // 
            chkDeleteJunctions.AutoSize = true;
            chkDeleteJunctions.Location = new Point(15, 275);
            chkDeleteJunctions.Name = "chkDeleteJunctions";
            chkDeleteJunctions.Size = new Size(182, 19);
            chkDeleteJunctions.TabIndex = 10;
            chkDeleteJunctions.Text = "Delete hidden junction points";
            chkDeleteJunctions.UseVisualStyleBackColor = true;
            // 
            // chkAllowPowerShell
            // 
            chkAllowPowerShell.AutoSize = true;
            chkAllowPowerShell.Location = new Point(15, 300);
            chkAllowPowerShell.Name = "chkAllowPowerShell";
            chkAllowPowerShell.Size = new Size(222, 19);
            chkAllowPowerShell.TabIndex = 11;
            chkAllowPowerShell.Text = "Allow execution of PowerShell scripts";
            chkAllowPowerShell.UseVisualStyleBackColor = true;
            // 
            // chkDisableLastAccess
            // 
            chkDisableLastAccess.AutoSize = true;
            chkDisableLastAccess.Location = new Point(15, 325);
            chkDisableLastAccess.Name = "chkDisableLastAccess";
            chkDisableLastAccess.Size = new Size(231, 19);
            chkDisableLastAccess.TabIndex = 12;
            chkDisableLastAccess.Text = "Do not update Last Access Time stamp";
            chkDisableLastAccess.UseVisualStyleBackColor = true;
            // 
            // chkPreventAutoReboot
            // 
            chkPreventAutoReboot.AutoSize = true;
            chkPreventAutoReboot.Location = new Point(350, 25);
            chkPreventAutoReboot.Name = "chkPreventAutoReboot";
            chkPreventAutoReboot.Size = new Size(288, 19);
            chkPreventAutoReboot.TabIndex = 13;
            chkPreventAutoReboot.Text = "Prevent Windows Update from rebooting your PC";
            chkPreventAutoReboot.UseVisualStyleBackColor = true;
            // 
            // chkTurnOffSystemSounds
            // 
            chkTurnOffSystemSounds.AutoSize = true;
            chkTurnOffSystemSounds.Location = new Point(350, 50);
            chkTurnOffSystemSounds.Name = "chkTurnOffSystemSounds";
            chkTurnOffSystemSounds.Size = new Size(150, 19);
            chkTurnOffSystemSounds.TabIndex = 14;
            chkTurnOffSystemSounds.Text = "Turn off system sounds";
            chkTurnOffSystemSounds.UseVisualStyleBackColor = true;
            // 
            // chkDisableAppSuggestions
            // 
            chkDisableAppSuggestions.AutoSize = true;
            chkDisableAppSuggestions.Location = new Point(350, 75);
            chkDisableAppSuggestions.Name = "chkDisableAppSuggestions";
            chkDisableAppSuggestions.Size = new Size(296, 19);
            chkDisableAppSuggestions.TabIndex = 15;
            chkDisableAppSuggestions.Text = "Disable app suggestions/Content Delivery Manager";
            chkDisableAppSuggestions.UseVisualStyleBackColor = true;
            // 
            // chkPreventDeviceEncryption
            // 
            chkPreventDeviceEncryption.AutoSize = true;
            chkPreventDeviceEncryption.Location = new Point(350, 100);
            chkPreventDeviceEncryption.Name = "chkPreventDeviceEncryption";
            chkPreventDeviceEncryption.Size = new Size(163, 19);
            chkPreventDeviceEncryption.TabIndex = 16;
            chkPreventDeviceEncryption.Text = "Prevent device encryption";
            chkPreventDeviceEncryption.UseVisualStyleBackColor = true;
            // 
            // chkHideEdgeFre
            // 
            chkHideEdgeFre.AutoSize = true;
            chkHideEdgeFre.Location = new Point(350, 125);
            chkHideEdgeFre.Name = "chkHideEdgeFre";
            chkHideEdgeFre.Size = new Size(188, 19);
            chkHideEdgeFre.TabIndex = 17;
            chkHideEdgeFre.Text = "Hide Edge First Run Experience";
            chkHideEdgeFre.UseVisualStyleBackColor = true;
            // 
            // chkDisableEdgeStartupBoost
            // 
            chkDisableEdgeStartupBoost.AutoSize = true;
            chkDisableEdgeStartupBoost.Location = new Point(350, 150);
            chkDisableEdgeStartupBoost.Name = "chkDisableEdgeStartupBoost";
            chkDisableEdgeStartupBoost.Size = new Size(291, 19);
            chkDisableEdgeStartupBoost.TabIndex = 18;
            chkDisableEdgeStartupBoost.Text = "Disable Edge Startup Boost and Background mode";
            chkDisableEdgeStartupBoost.UseVisualStyleBackColor = true;
            // 
            // chkMakeEdgeUninstallable
            // 
            chkMakeEdgeUninstallable.AutoSize = true;
            chkMakeEdgeUninstallable.Location = new Point(350, 175);
            chkMakeEdgeUninstallable.Name = "chkMakeEdgeUninstallable";
            chkMakeEdgeUninstallable.Size = new Size(154, 19);
            chkMakeEdgeUninstallable.TabIndex = 19;
            chkMakeEdgeUninstallable.Text = "Make Edge uninstallable";
            chkMakeEdgeUninstallable.UseVisualStyleBackColor = true;
            // 
            // chkDisablePointerPrecision
            // 
            chkDisablePointerPrecision.AutoSize = true;
            chkDisablePointerPrecision.Location = new Point(350, 200);
            chkDisablePointerPrecision.Name = "chkDisablePointerPrecision";
            chkDisablePointerPrecision.Size = new Size(282, 19);
            chkDisablePointerPrecision.TabIndex = 20;
            chkDisablePointerPrecision.Text = "Disable Enhance Pointer Precision mouse setting";
            chkDisablePointerPrecision.UseVisualStyleBackColor = true;
            // 
            // chkDisableCoreIsolation
            // 
            chkDisableCoreIsolation.AutoSize = true;
            chkDisableCoreIsolation.Location = new Point(350, 225);
            chkDisableCoreIsolation.Name = "chkDisableCoreIsolation";
            chkDisableCoreIsolation.Size = new Size(257, 19);
            chkDisableCoreIsolation.TabIndex = 21;
            chkDisableCoreIsolation.Text = "Disable Core isolation/virtualization security";
            chkDisableCoreIsolation.UseVisualStyleBackColor = true;
            // 
            // chkDeleteWindowsOld
            // 
            chkDeleteWindowsOld.AutoSize = true;
            chkDeleteWindowsOld.Location = new Point(350, 250);
            chkDeleteWindowsOld.Name = "chkDeleteWindowsOld";
            chkDeleteWindowsOld.Size = new Size(218, 19);
            chkDeleteWindowsOld.TabIndex = 22;
            chkDeleteWindowsOld.Text = "Delete empty C:\\Windows.old folder";
            chkDeleteWindowsOld.UseVisualStyleBackColor = true;
            // 
            // chkDisableAutoRestartSignOn
            // 
            chkDisableAutoRestartSignOn.AutoSize = true;
            chkDisableAutoRestartSignOn.Location = new Point(350, 275);
            chkDisableAutoRestartSignOn.Name = "chkDisableAutoRestartSignOn";
            chkDisableAutoRestartSignOn.Size = new Size(297, 19);
            chkDisableAutoRestartSignOn.TabIndex = 23;
            chkDisableAutoRestartSignOn.Text = "Disable automatic sign-on of last user after a restart";
            chkDisableAutoRestartSignOn.UseVisualStyleBackColor = true;
            // 
            // chkDisableWpbt
            // 
            chkDisableWpbt.AutoSize = true;
            chkDisableWpbt.Location = new Point(350, 300);
            chkDisableWpbt.Name = "chkDisableWpbt";
            chkDisableWpbt.Size = new Size(286, 19);
            chkDisableWpbt.TabIndex = 24;
            chkDisableWpbt.Text = "Disable Windows Platform Binary Table execution";
            chkDisableWpbt.UseVisualStyleBackColor = true;
            // 
            // chkProcessAudit
            // 
            chkProcessAudit.AutoSize = true;
            chkProcessAudit.Location = new Point(350, 325);
            chkProcessAudit.Name = "chkProcessAudit";
            chkProcessAudit.Size = new Size(181, 19);
            chkProcessAudit.TabIndex = 25;
            chkProcessAudit.Text = "Audit process creation events";
            chkProcessAudit.UseVisualStyleBackColor = true;
            // 
            // chkProcessAuditCmdLine
            // 
            chkProcessAuditCmdLine.AutoSize = true;
            chkProcessAuditCmdLine.Enabled = false;
            chkProcessAuditCmdLine.Location = new Point(370, 350);
            chkProcessAuditCmdLine.Name = "chkProcessAuditCmdLine";
            chkProcessAuditCmdLine.Size = new Size(215, 19);
            chkProcessAuditCmdLine.TabIndex = 26;
            chkProcessAuditCmdLine.Text = "Include command line in log events";
            chkProcessAuditCmdLine.UseVisualStyleBackColor = true;
            // 
            // chkBypassRequirements
            // 
            chkBypassRequirements.AutoSize = true;
            chkBypassRequirements.Location = new Point(350, 375);
            chkBypassRequirements.Name = "chkBypassRequirements";
            chkBypassRequirements.Size = new Size(242, 19);
            chkBypassRequirements.TabIndex = 27;
            chkBypassRequirements.Text = "Bypass Windows 11 system requirements";
            chkBypassRequirements.UseVisualStyleBackColor = true;
            // 
            // chkBypassNetwork
            // 
            chkBypassNetwork.AutoSize = true;
            chkBypassNetwork.Location = new Point(350, 400);
            chkBypassNetwork.Name = "chkBypassNetwork";
            chkBypassNetwork.Size = new Size(239, 19);
            chkBypassNetwork.TabIndex = 28;
            chkBypassNetwork.Text = "Bypass network connection requirement";
            chkBypassNetwork.UseVisualStyleBackColor = true;
            // 
            // chkHidePowerShell
            // 
            chkHidePowerShell.AutoSize = true;
            chkHidePowerShell.Location = new Point(350, 425);
            chkHidePowerShell.Name = "chkHidePowerShell";
            chkHidePowerShell.Size = new Size(232, 19);
            chkHidePowerShell.TabIndex = 29;
            chkHidePowerShell.Text = "Hide PowerShell windows during setup";
            chkHidePowerShell.UseVisualStyleBackColor = true;
            // 
            // tpExplorer
            // 
            tpExplorer.AutoScroll = true;
            tpExplorer.BackColor = SystemColors.Control;
            tpExplorer.Controls.Add(gbExplorer);
            tpExplorer.Controls.Add(gbDesktopIcons);
            tpExplorer.Controls.Add(gbStartFolders);
            tpExplorer.Location = new Point(4, 24);
            tpExplorer.Name = "tpExplorer";
            tpExplorer.Padding = new Padding(3);
            tpExplorer.Size = new Size(748, 312);
            tpExplorer.TabIndex = 3;
            tpExplorer.Text = "Explorer & Desktop";
            // 
            // gbExplorer
            // 
            gbExplorer.Controls.Add(rbHideFilesDefault);
            gbExplorer.Controls.Add(rbHideFilesSystem);
            gbExplorer.Controls.Add(rbHideFilesNone);
            gbExplorer.Controls.Add(chkShowFileExtensions);
            gbExplorer.Controls.Add(chkClassicContextMenu);
            gbExplorer.Controls.Add(chkHideInfoTip);
            gbExplorer.Controls.Add(chkLaunchToThisPC);
            gbExplorer.Controls.Add(chkShowEndTask);
            gbExplorer.Location = new Point(10, 10);
            gbExplorer.Name = "gbExplorer";
            gbExplorer.Size = new Size(715, 130);
            gbExplorer.TabIndex = 0;
            gbExplorer.TabStop = false;
            gbExplorer.Text = "File Explorer Tweaks";
            // 
            // rbHideFilesDefault
            // 
            rbHideFilesDefault.AutoSize = true;
            rbHideFilesDefault.Checked = true;
            rbHideFilesDefault.Location = new Point(15, 25);
            rbHideFilesDefault.Name = "rbHideFilesDefault";
            rbHideFilesDefault.Size = new Size(265, 19);
            rbHideFilesDefault.TabIndex = 0;
            rbHideFilesDefault.TabStop = true;
            rbHideFilesDefault.Text = "Use File Explorer default setting (Hide hidden)";
            rbHideFilesDefault.UseVisualStyleBackColor = true;
            // 
            // rbHideFilesSystem
            // 
            rbHideFilesSystem.AutoSize = true;
            rbHideFilesSystem.Location = new Point(15, 50);
            rbHideFilesSystem.Name = "rbHideFilesSystem";
            rbHideFilesSystem.Size = new Size(222, 19);
            rbHideFilesSystem.TabIndex = 1;
            rbHideFilesSystem.Text = "Hide protected operating system files";
            rbHideFilesSystem.UseVisualStyleBackColor = true;
            // 
            // rbHideFilesNone
            // 
            rbHideFilesNone.AutoSize = true;
            rbHideFilesNone.Location = new Point(15, 75);
            rbHideFilesNone.Name = "rbHideFilesNone";
            rbHideFilesNone.Size = new Size(93, 19);
            rbHideFilesNone.TabIndex = 2;
            rbHideFilesNone.Text = "Show all files";
            rbHideFilesNone.UseVisualStyleBackColor = true;
            // 
            // chkShowFileExtensions
            // 
            chkShowFileExtensions.AutoSize = true;
            chkShowFileExtensions.Location = new Point(350, 25);
            chkShowFileExtensions.Name = "chkShowFileExtensions";
            chkShowFileExtensions.Size = new Size(171, 19);
            chkShowFileExtensions.TabIndex = 3;
            chkShowFileExtensions.Text = "Always show file extensions";
            chkShowFileExtensions.UseVisualStyleBackColor = true;
            // 
            // chkClassicContextMenu
            // 
            chkClassicContextMenu.AutoSize = true;
            chkClassicContextMenu.Location = new Point(350, 50);
            chkClassicContextMenu.Name = "chkClassicContextMenu";
            chkClassicContextMenu.Size = new Size(272, 19);
            chkClassicContextMenu.TabIndex = 4;
            chkClassicContextMenu.Text = "Use classic context (right-click) menu in Win11";
            chkClassicContextMenu.UseVisualStyleBackColor = true;
            // 
            // chkHideInfoTip
            // 
            chkHideInfoTip.AutoSize = true;
            chkHideInfoTip.Location = new Point(350, 75);
            chkHideInfoTip.Name = "chkHideInfoTip";
            chkHideInfoTip.Size = new Size(287, 19);
            chkHideInfoTip.TabIndex = 5;
            chkHideInfoTip.Text = "Hide pop-up description for folder/desktop items";
            chkHideInfoTip.UseVisualStyleBackColor = true;
            // 
            // chkLaunchToThisPC
            // 
            chkLaunchToThisPC.AutoSize = true;
            chkLaunchToThisPC.Location = new Point(350, 100);
            chkLaunchToThisPC.Name = "chkLaunchToThisPC";
            chkLaunchToThisPC.Size = new Size(304, 19);
            chkLaunchToThisPC.TabIndex = 6;
            chkLaunchToThisPC.Text = "Open File Explorer to This PC instead of Quick access";
            chkLaunchToThisPC.UseVisualStyleBackColor = true;
            // 
            // chkShowEndTask
            // 
            chkShowEndTask.AutoSize = true;
            chkShowEndTask.Location = new Point(15, 100);
            chkShowEndTask.Name = "chkShowEndTask";
            chkShowEndTask.Size = new Size(234, 19);
            chkShowEndTask.TabIndex = 7;
            chkShowEndTask.Text = "Show End task command in the taskbar";
            chkShowEndTask.UseVisualStyleBackColor = true;
            // 
            // gbDesktopIcons
            // 
            gbDesktopIcons.Controls.Add(chkDeleteEdgeDesktopIcon);
            gbDesktopIcons.Controls.Add(rbDesktopIconsDefault);
            gbDesktopIcons.Controls.Add(rbDesktopIconsCustom);
            gbDesktopIcons.Controls.Add(pnlDesktopIcons);
            gbDesktopIcons.Location = new Point(10, 150);
            gbDesktopIcons.Name = "gbDesktopIcons";
            gbDesktopIcons.Size = new Size(715, 151);
            gbDesktopIcons.TabIndex = 1;
            gbDesktopIcons.TabStop = false;
            gbDesktopIcons.Text = "Desktop Icons";
            // 
            // chkDeleteEdgeDesktopIcon
            // 
            chkDeleteEdgeDesktopIcon.AutoSize = true;
            chkDeleteEdgeDesktopIcon.Location = new Point(15, 25);
            chkDeleteEdgeDesktopIcon.Name = "chkDeleteEdgeDesktopIcon";
            chkDeleteEdgeDesktopIcon.Size = new Size(197, 19);
            chkDeleteEdgeDesktopIcon.TabIndex = 0;
            chkDeleteEdgeDesktopIcon.Text = "Delete Edge shortcut on desktop";
            chkDeleteEdgeDesktopIcon.UseVisualStyleBackColor = true;
            // 
            // rbDesktopIconsDefault
            // 
            rbDesktopIconsDefault.AutoSize = true;
            rbDesktopIconsDefault.Checked = true;
            rbDesktopIconsDefault.Location = new Point(15, 50);
            rbDesktopIconsDefault.Name = "rbDesktopIconsDefault";
            rbDesktopIconsDefault.Size = new Size(170, 19);
            rbDesktopIconsDefault.TabIndex = 1;
            rbDesktopIconsDefault.TabStop = true;
            rbDesktopIconsDefault.Text = "Show default desktop icons";
            rbDesktopIconsDefault.UseVisualStyleBackColor = true;
            // 
            // rbDesktopIconsCustom
            // 
            rbDesktopIconsCustom.AutoSize = true;
            rbDesktopIconsCustom.Location = new Point(15, 75);
            rbDesktopIconsCustom.Name = "rbDesktopIconsCustom";
            rbDesktopIconsCustom.Size = new Size(164, 19);
            rbDesktopIconsCustom.TabIndex = 2;
            rbDesktopIconsCustom.Text = "Show these desktop icons:";
            rbDesktopIconsCustom.UseVisualStyleBackColor = true;
            // 
            // pnlDesktopIcons
            // 
            pnlDesktopIcons.AutoScroll = true;
            pnlDesktopIcons.Controls.Add(chkIconControlPanel);
            pnlDesktopIcons.Controls.Add(chkIconDesktop);
            pnlDesktopIcons.Controls.Add(chkIconDocuments);
            pnlDesktopIcons.Controls.Add(chkIconDownloads);
            pnlDesktopIcons.Controls.Add(chkIconGallery);
            pnlDesktopIcons.Controls.Add(chkIconHome);
            pnlDesktopIcons.Controls.Add(chkIconMusic);
            pnlDesktopIcons.Controls.Add(chkIconNetwork);
            pnlDesktopIcons.Controls.Add(chkIconPictures);
            pnlDesktopIcons.Controls.Add(chkIconRecycleBin);
            pnlDesktopIcons.Controls.Add(chkIconThisPC);
            pnlDesktopIcons.Controls.Add(chkIconUserFiles);
            pnlDesktopIcons.Controls.Add(chkIconVideos);
            pnlDesktopIcons.Enabled = false;
            pnlDesktopIcons.Location = new Point(35, 95);
            pnlDesktopIcons.Name = "pnlDesktopIcons";
            pnlDesktopIcons.Size = new Size(674, 50);
            pnlDesktopIcons.TabIndex = 3;
            pnlDesktopIcons.WrapContents = false;
            // 
            // chkIconControlPanel
            // 
            chkIconControlPanel.AutoSize = true;
            chkIconControlPanel.Location = new Point(3, 3);
            chkIconControlPanel.Name = "chkIconControlPanel";
            chkIconControlPanel.Size = new Size(98, 19);
            chkIconControlPanel.TabIndex = 0;
            chkIconControlPanel.Text = "Control Panel";
            chkIconControlPanel.UseVisualStyleBackColor = true;
            // 
            // chkIconDesktop
            // 
            chkIconDesktop.AutoSize = true;
            chkIconDesktop.Location = new Point(107, 3);
            chkIconDesktop.Name = "chkIconDesktop";
            chkIconDesktop.Size = new Size(69, 19);
            chkIconDesktop.TabIndex = 1;
            chkIconDesktop.Text = "Desktop";
            chkIconDesktop.UseVisualStyleBackColor = true;
            // 
            // chkIconDocuments
            // 
            chkIconDocuments.AutoSize = true;
            chkIconDocuments.Location = new Point(182, 3);
            chkIconDocuments.Name = "chkIconDocuments";
            chkIconDocuments.Size = new Size(87, 19);
            chkIconDocuments.TabIndex = 2;
            chkIconDocuments.Text = "Documents";
            chkIconDocuments.UseVisualStyleBackColor = true;
            // 
            // chkIconDownloads
            // 
            chkIconDownloads.AutoSize = true;
            chkIconDownloads.Location = new Point(275, 3);
            chkIconDownloads.Name = "chkIconDownloads";
            chkIconDownloads.Size = new Size(85, 19);
            chkIconDownloads.TabIndex = 3;
            chkIconDownloads.Text = "Downloads";
            chkIconDownloads.UseVisualStyleBackColor = true;
            // 
            // chkIconGallery
            // 
            chkIconGallery.AutoSize = true;
            chkIconGallery.Location = new Point(366, 3);
            chkIconGallery.Name = "chkIconGallery";
            chkIconGallery.Size = new Size(62, 19);
            chkIconGallery.TabIndex = 4;
            chkIconGallery.Text = "Gallery";
            chkIconGallery.UseVisualStyleBackColor = true;
            // 
            // chkIconHome
            // 
            chkIconHome.AutoSize = true;
            chkIconHome.Location = new Point(434, 3);
            chkIconHome.Name = "chkIconHome";
            chkIconHome.Size = new Size(59, 19);
            chkIconHome.TabIndex = 5;
            chkIconHome.Text = "Home";
            chkIconHome.UseVisualStyleBackColor = true;
            // 
            // chkIconMusic
            // 
            chkIconMusic.AutoSize = true;
            chkIconMusic.Location = new Point(499, 3);
            chkIconMusic.Name = "chkIconMusic";
            chkIconMusic.Size = new Size(58, 19);
            chkIconMusic.TabIndex = 6;
            chkIconMusic.Text = "Music";
            chkIconMusic.UseVisualStyleBackColor = true;
            // 
            // chkIconNetwork
            // 
            chkIconNetwork.AutoSize = true;
            chkIconNetwork.Location = new Point(563, 3);
            chkIconNetwork.Name = "chkIconNetwork";
            chkIconNetwork.Size = new Size(71, 19);
            chkIconNetwork.TabIndex = 7;
            chkIconNetwork.Text = "Network";
            chkIconNetwork.UseVisualStyleBackColor = true;
            // 
            // chkIconPictures
            // 
            chkIconPictures.AutoSize = true;
            chkIconPictures.Location = new Point(640, 3);
            chkIconPictures.Name = "chkIconPictures";
            chkIconPictures.Size = new Size(68, 19);
            chkIconPictures.TabIndex = 8;
            chkIconPictures.Text = "Pictures";
            chkIconPictures.UseVisualStyleBackColor = true;
            // 
            // chkIconRecycleBin
            // 
            chkIconRecycleBin.AutoSize = true;
            chkIconRecycleBin.Location = new Point(714, 3);
            chkIconRecycleBin.Name = "chkIconRecycleBin";
            chkIconRecycleBin.Size = new Size(86, 19);
            chkIconRecycleBin.TabIndex = 9;
            chkIconRecycleBin.Text = "Recycle bin";
            chkIconRecycleBin.UseVisualStyleBackColor = true;
            // 
            // chkIconThisPC
            // 
            chkIconThisPC.AutoSize = true;
            chkIconThisPC.Location = new Point(806, 3);
            chkIconThisPC.Name = "chkIconThisPC";
            chkIconThisPC.Size = new Size(66, 19);
            chkIconThisPC.TabIndex = 10;
            chkIconThisPC.Text = "This PC";
            chkIconThisPC.UseVisualStyleBackColor = true;
            // 
            // chkIconUserFiles
            // 
            chkIconUserFiles.AutoSize = true;
            chkIconUserFiles.Location = new Point(878, 3);
            chkIconUserFiles.Name = "chkIconUserFiles";
            chkIconUserFiles.Size = new Size(83, 19);
            chkIconUserFiles.TabIndex = 11;
            chkIconUserFiles.Text = "User's Files";
            chkIconUserFiles.UseVisualStyleBackColor = true;
            // 
            // chkIconVideos
            // 
            chkIconVideos.AutoSize = true;
            chkIconVideos.Location = new Point(967, 3);
            chkIconVideos.Name = "chkIconVideos";
            chkIconVideos.Size = new Size(61, 19);
            chkIconVideos.TabIndex = 12;
            chkIconVideos.Text = "Videos";
            chkIconVideos.UseVisualStyleBackColor = true;
            // 
            // gbStartFolders
            // 
            gbStartFolders.Controls.Add(rbStartFoldersDefault);
            gbStartFolders.Controls.Add(rbStartFoldersCustom);
            gbStartFolders.Controls.Add(pnlStartFolders);
            gbStartFolders.Location = new Point(10, 307);
            gbStartFolders.Name = "gbStartFolders";
            gbStartFolders.Size = new Size(715, 136);
            gbStartFolders.TabIndex = 2;
            gbStartFolders.TabStop = false;
            gbStartFolders.Text = "Folders on Start";
            // 
            // rbStartFoldersDefault
            // 
            rbStartFoldersDefault.AutoSize = true;
            rbStartFoldersDefault.Checked = true;
            rbStartFoldersDefault.Location = new Point(15, 25);
            rbStartFoldersDefault.Name = "rbStartFoldersDefault";
            rbStartFoldersDefault.Size = new Size(311, 19);
            rbStartFoldersDefault.TabIndex = 0;
            rbStartFoldersDefault.TabStop = true;
            rbStartFoldersDefault.Text = "Show default folders on Start next to the Power button";
            rbStartFoldersDefault.UseVisualStyleBackColor = true;
            // 
            // rbStartFoldersCustom
            // 
            rbStartFoldersCustom.AutoSize = true;
            rbStartFoldersCustom.Location = new Point(15, 50);
            rbStartFoldersCustom.Name = "rbStartFoldersCustom";
            rbStartFoldersCustom.Size = new Size(127, 19);
            rbStartFoldersCustom.TabIndex = 1;
            rbStartFoldersCustom.Text = "Show these folders:";
            rbStartFoldersCustom.UseVisualStyleBackColor = true;
            // 
            // pnlStartFolders
            // 
            pnlStartFolders.AutoScroll = true;
            pnlStartFolders.Controls.Add(chkFolderDocuments);
            pnlStartFolders.Controls.Add(chkFolderDownloads);
            pnlStartFolders.Controls.Add(chkFolderFileExplorer);
            pnlStartFolders.Controls.Add(chkFolderMusic);
            pnlStartFolders.Controls.Add(chkFolderNetwork);
            pnlStartFolders.Controls.Add(chkFolderPersonal);
            pnlStartFolders.Controls.Add(chkFolderPictures);
            pnlStartFolders.Controls.Add(chkFolderSettings);
            pnlStartFolders.Controls.Add(chkFolderVideos);
            pnlStartFolders.Enabled = false;
            pnlStartFolders.Location = new Point(35, 70);
            pnlStartFolders.Name = "pnlStartFolders";
            pnlStartFolders.Size = new Size(674, 49);
            pnlStartFolders.TabIndex = 2;
            pnlStartFolders.WrapContents = false;
            // 
            // chkFolderDocuments
            // 
            chkFolderDocuments.AutoSize = true;
            chkFolderDocuments.Location = new Point(3, 3);
            chkFolderDocuments.Name = "chkFolderDocuments";
            chkFolderDocuments.Size = new Size(87, 19);
            chkFolderDocuments.TabIndex = 0;
            chkFolderDocuments.Text = "Documents";
            chkFolderDocuments.UseVisualStyleBackColor = true;
            // 
            // chkFolderDownloads
            // 
            chkFolderDownloads.AutoSize = true;
            chkFolderDownloads.Location = new Point(96, 3);
            chkFolderDownloads.Name = "chkFolderDownloads";
            chkFolderDownloads.Size = new Size(85, 19);
            chkFolderDownloads.TabIndex = 1;
            chkFolderDownloads.Text = "Downloads";
            chkFolderDownloads.UseVisualStyleBackColor = true;
            // 
            // chkFolderFileExplorer
            // 
            chkFolderFileExplorer.AutoSize = true;
            chkFolderFileExplorer.Location = new Point(187, 3);
            chkFolderFileExplorer.Name = "chkFolderFileExplorer";
            chkFolderFileExplorer.Size = new Size(89, 19);
            chkFolderFileExplorer.TabIndex = 2;
            chkFolderFileExplorer.Text = "File Explorer";
            chkFolderFileExplorer.UseVisualStyleBackColor = true;
            // 
            // chkFolderMusic
            // 
            chkFolderMusic.AutoSize = true;
            chkFolderMusic.Location = new Point(282, 3);
            chkFolderMusic.Name = "chkFolderMusic";
            chkFolderMusic.Size = new Size(58, 19);
            chkFolderMusic.TabIndex = 3;
            chkFolderMusic.Text = "Music";
            chkFolderMusic.UseVisualStyleBackColor = true;
            // 
            // chkFolderNetwork
            // 
            chkFolderNetwork.AutoSize = true;
            chkFolderNetwork.Location = new Point(346, 3);
            chkFolderNetwork.Name = "chkFolderNetwork";
            chkFolderNetwork.Size = new Size(71, 19);
            chkFolderNetwork.TabIndex = 4;
            chkFolderNetwork.Text = "Network";
            chkFolderNetwork.UseVisualStyleBackColor = true;
            // 
            // chkFolderPersonal
            // 
            chkFolderPersonal.AutoSize = true;
            chkFolderPersonal.Location = new Point(423, 3);
            chkFolderPersonal.Name = "chkFolderPersonal";
            chkFolderPersonal.Size = new Size(107, 19);
            chkFolderPersonal.TabIndex = 5;
            chkFolderPersonal.Text = "Personal Folder";
            chkFolderPersonal.UseVisualStyleBackColor = true;
            // 
            // chkFolderPictures
            // 
            chkFolderPictures.AutoSize = true;
            chkFolderPictures.Location = new Point(536, 3);
            chkFolderPictures.Name = "chkFolderPictures";
            chkFolderPictures.Size = new Size(68, 19);
            chkFolderPictures.TabIndex = 6;
            chkFolderPictures.Text = "Pictures";
            chkFolderPictures.UseVisualStyleBackColor = true;
            // 
            // chkFolderSettings
            // 
            chkFolderSettings.AutoSize = true;
            chkFolderSettings.Location = new Point(610, 3);
            chkFolderSettings.Name = "chkFolderSettings";
            chkFolderSettings.Size = new Size(68, 19);
            chkFolderSettings.TabIndex = 7;
            chkFolderSettings.Text = "Settings";
            chkFolderSettings.UseVisualStyleBackColor = true;
            // 
            // chkFolderVideos
            // 
            chkFolderVideos.AutoSize = true;
            chkFolderVideos.Location = new Point(684, 3);
            chkFolderVideos.Name = "chkFolderVideos";
            chkFolderVideos.Size = new Size(61, 19);
            chkFolderVideos.TabIndex = 8;
            chkFolderVideos.Text = "Videos";
            chkFolderVideos.UseVisualStyleBackColor = true;
            // 
            // tpVisualsTaskbar
            // 
            tpVisualsTaskbar.AutoScroll = true;
            tpVisualsTaskbar.BackColor = SystemColors.Control;
            tpVisualsTaskbar.Controls.Add(gbVisualEffects);
            tpVisualsTaskbar.Controls.Add(gbTaskbarSearch);
            tpVisualsTaskbar.Controls.Add(gbTaskbarIcons);
            tpVisualsTaskbar.Controls.Add(gbStartMenu);
            tpVisualsTaskbar.Controls.Add(gbOtherTaskbar);
            tpVisualsTaskbar.Location = new Point(4, 24);
            tpVisualsTaskbar.Name = "tpVisualsTaskbar";
            tpVisualsTaskbar.Padding = new Padding(3);
            tpVisualsTaskbar.Size = new Size(748, 312);
            tpVisualsTaskbar.TabIndex = 4;
            tpVisualsTaskbar.Text = "Visuals & Taskbar";
            // 
            // gbVisualEffects
            // 
            gbVisualEffects.Controls.Add(rbEffectsDefault);
            gbVisualEffects.Controls.Add(rbEffectsAppearance);
            gbVisualEffects.Controls.Add(rbEffectsPerformance);
            gbVisualEffects.Controls.Add(rbEffectsCustom);
            gbVisualEffects.Controls.Add(pnlCustomEffects);
            gbVisualEffects.Location = new Point(10, 10);
            gbVisualEffects.Name = "gbVisualEffects";
            gbVisualEffects.Size = new Size(715, 220);
            gbVisualEffects.TabIndex = 0;
            gbVisualEffects.TabStop = false;
            gbVisualEffects.Text = "Visual Effects";
            // 
            // rbEffectsDefault
            // 
            rbEffectsDefault.AutoSize = true;
            rbEffectsDefault.Checked = true;
            rbEffectsDefault.Location = new Point(15, 25);
            rbEffectsDefault.Name = "rbEffectsDefault";
            rbEffectsDefault.Size = new Size(237, 19);
            rbEffectsDefault.TabIndex = 0;
            rbEffectsDefault.TabStop = true;
            rbEffectsDefault.Text = "Use default settings chosen by Windows";
            rbEffectsDefault.UseVisualStyleBackColor = true;
            // 
            // rbEffectsAppearance
            // 
            rbEffectsAppearance.AutoSize = true;
            rbEffectsAppearance.Location = new Point(15, 50);
            rbEffectsAppearance.Name = "rbEffectsAppearance";
            rbEffectsAppearance.Size = new Size(166, 19);
            rbEffectsAppearance.TabIndex = 1;
            rbEffectsAppearance.Text = "Adjust for best appearance";
            rbEffectsAppearance.UseVisualStyleBackColor = true;
            // 
            // rbEffectsPerformance
            // 
            rbEffectsPerformance.AutoSize = true;
            rbEffectsPerformance.Location = new Point(15, 75);
            rbEffectsPerformance.Name = "rbEffectsPerformance";
            rbEffectsPerformance.Size = new Size(173, 19);
            rbEffectsPerformance.TabIndex = 2;
            rbEffectsPerformance.Text = "Adjust for best performance";
            rbEffectsPerformance.UseVisualStyleBackColor = true;
            // 
            // rbEffectsCustom
            // 
            rbEffectsCustom.AutoSize = true;
            rbEffectsCustom.Location = new Point(15, 100);
            rbEffectsCustom.Name = "rbEffectsCustom";
            rbEffectsCustom.Size = new Size(134, 19);
            rbEffectsCustom.TabIndex = 3;
            rbEffectsCustom.Text = "Use custom settings:";
            rbEffectsCustom.UseVisualStyleBackColor = true;
            // 
            // pnlCustomEffects
            // 
            pnlCustomEffects.AutoScroll = true;
            pnlCustomEffects.Controls.Add(chkEffectControlAnimations);
            pnlCustomEffects.Controls.Add(chkEffectAnimateMinMax);
            pnlCustomEffects.Controls.Add(chkEffectTaskbarAnimations);
            pnlCustomEffects.Controls.Add(chkEffectDWMAeroPeekEnabled);
            pnlCustomEffects.Controls.Add(chkEffectMenuAnimation);
            pnlCustomEffects.Controls.Add(chkEffectTooltipAnimation);
            pnlCustomEffects.Controls.Add(chkEffectSelectionFade);
            pnlCustomEffects.Controls.Add(chkEffectDWMSaveThumbnailEnabled);
            pnlCustomEffects.Controls.Add(chkEffectCursorShadow);
            pnlCustomEffects.Controls.Add(chkEffectListviewShadow);
            pnlCustomEffects.Controls.Add(chkEffectThumbnailsOrIcon);
            pnlCustomEffects.Controls.Add(chkEffectListviewAlphaSelect);
            pnlCustomEffects.Controls.Add(chkEffectDragFullWindows);
            pnlCustomEffects.Controls.Add(chkEffectComboBoxAnimation);
            pnlCustomEffects.Controls.Add(chkEffectFontSmoothing);
            pnlCustomEffects.Controls.Add(chkEffectListBoxSmoothScrolling);
            pnlCustomEffects.Controls.Add(chkEffectDropShadow);
            pnlCustomEffects.Enabled = false;
            pnlCustomEffects.FlowDirection = FlowDirection.TopDown;
            pnlCustomEffects.Location = new Point(35, 120);
            pnlCustomEffects.Name = "pnlCustomEffects";
            pnlCustomEffects.Size = new Size(674, 90);
            pnlCustomEffects.TabIndex = 4;
            // 
            // chkEffectControlAnimations
            // 
            chkEffectControlAnimations.AutoSize = true;
            chkEffectControlAnimations.Location = new Point(3, 3);
            chkEffectControlAnimations.Name = "chkEffectControlAnimations";
            chkEffectControlAnimations.Size = new Size(275, 19);
            chkEffectControlAnimations.TabIndex = 0;
            chkEffectControlAnimations.Text = "Animate controls and elements inside windows";
            chkEffectControlAnimations.UseVisualStyleBackColor = true;
            // 
            // chkEffectAnimateMinMax
            // 
            chkEffectAnimateMinMax.AutoSize = true;
            chkEffectAnimateMinMax.Location = new Point(3, 28);
            chkEffectAnimateMinMax.Name = "chkEffectAnimateMinMax";
            chkEffectAnimateMinMax.Size = new Size(303, 19);
            chkEffectAnimateMinMax.TabIndex = 1;
            chkEffectAnimateMinMax.Text = "Animate windows when minimizing and maximizing";
            chkEffectAnimateMinMax.UseVisualStyleBackColor = true;
            // 
            // chkEffectTaskbarAnimations
            // 
            chkEffectTaskbarAnimations.AutoSize = true;
            chkEffectTaskbarAnimations.Location = new Point(3, 53);
            chkEffectTaskbarAnimations.Name = "chkEffectTaskbarAnimations";
            chkEffectTaskbarAnimations.Size = new Size(161, 19);
            chkEffectTaskbarAnimations.TabIndex = 2;
            chkEffectTaskbarAnimations.Text = "Animations in the taskbar";
            chkEffectTaskbarAnimations.UseVisualStyleBackColor = true;
            // 
            // chkEffectDWMAeroPeekEnabled
            // 
            chkEffectDWMAeroPeekEnabled.AutoSize = true;
            chkEffectDWMAeroPeekEnabled.Location = new Point(312, 3);
            chkEffectDWMAeroPeekEnabled.Name = "chkEffectDWMAeroPeekEnabled";
            chkEffectDWMAeroPeekEnabled.Size = new Size(89, 19);
            chkEffectDWMAeroPeekEnabled.TabIndex = 3;
            chkEffectDWMAeroPeekEnabled.Text = "Enable Peek";
            chkEffectDWMAeroPeekEnabled.UseVisualStyleBackColor = true;
            // 
            // chkEffectMenuAnimation
            // 
            chkEffectMenuAnimation.AutoSize = true;
            chkEffectMenuAnimation.Location = new Point(312, 28);
            chkEffectMenuAnimation.Name = "chkEffectMenuAnimation";
            chkEffectMenuAnimation.Size = new Size(182, 19);
            chkEffectMenuAnimation.TabIndex = 4;
            chkEffectMenuAnimation.Text = "Fade or slide menus into view";
            chkEffectMenuAnimation.UseVisualStyleBackColor = true;
            // 
            // chkEffectTooltipAnimation
            // 
            chkEffectTooltipAnimation.AutoSize = true;
            chkEffectTooltipAnimation.Location = new Point(312, 53);
            chkEffectTooltipAnimation.Name = "chkEffectTooltipAnimation";
            chkEffectTooltipAnimation.Size = new Size(191, 19);
            chkEffectTooltipAnimation.TabIndex = 5;
            chkEffectTooltipAnimation.Text = "Fade or slide ToolTips into view";
            chkEffectTooltipAnimation.UseVisualStyleBackColor = true;
            // 
            // chkEffectSelectionFade
            // 
            chkEffectSelectionFade.AutoSize = true;
            chkEffectSelectionFade.Location = new Point(509, 3);
            chkEffectSelectionFade.Name = "chkEffectSelectionFade";
            chkEffectSelectionFade.Size = new Size(209, 19);
            chkEffectSelectionFade.TabIndex = 6;
            chkEffectSelectionFade.Text = "Fade out menu items after clicking";
            chkEffectSelectionFade.UseVisualStyleBackColor = true;
            // 
            // chkEffectDWMSaveThumbnailEnabled
            // 
            chkEffectDWMSaveThumbnailEnabled.AutoSize = true;
            chkEffectDWMSaveThumbnailEnabled.Location = new Point(509, 28);
            chkEffectDWMSaveThumbnailEnabled.Name = "chkEffectDWMSaveThumbnailEnabled";
            chkEffectDWMSaveThumbnailEnabled.Size = new Size(198, 19);
            chkEffectDWMSaveThumbnailEnabled.TabIndex = 7;
            chkEffectDWMSaveThumbnailEnabled.Text = "Save taskbar thumbnail previews";
            chkEffectDWMSaveThumbnailEnabled.UseVisualStyleBackColor = true;
            // 
            // chkEffectCursorShadow
            // 
            chkEffectCursorShadow.AutoSize = true;
            chkEffectCursorShadow.Location = new Point(509, 53);
            chkEffectCursorShadow.Name = "chkEffectCursorShadow";
            chkEffectCursorShadow.Size = new Size(218, 19);
            chkEffectCursorShadow.TabIndex = 8;
            chkEffectCursorShadow.Text = "Show shadows under mouse pointer";
            chkEffectCursorShadow.UseVisualStyleBackColor = true;
            // 
            // chkEffectListviewShadow
            // 
            chkEffectListviewShadow.AutoSize = true;
            chkEffectListviewShadow.Location = new Point(733, 3);
            chkEffectListviewShadow.Name = "chkEffectListviewShadow";
            chkEffectListviewShadow.Size = new Size(281, 19);
            chkEffectListviewShadow.TabIndex = 9;
            chkEffectListviewShadow.Text = "Use drop shadows for icon labels on the desktop";
            chkEffectListviewShadow.UseVisualStyleBackColor = true;
            // 
            // chkEffectThumbnailsOrIcon
            // 
            chkEffectThumbnailsOrIcon.AutoSize = true;
            chkEffectThumbnailsOrIcon.Location = new Point(733, 28);
            chkEffectThumbnailsOrIcon.Name = "chkEffectThumbnailsOrIcon";
            chkEffectThumbnailsOrIcon.Size = new Size(204, 19);
            chkEffectThumbnailsOrIcon.TabIndex = 10;
            chkEffectThumbnailsOrIcon.Text = "Show thumbnails instead of icons";
            chkEffectThumbnailsOrIcon.UseVisualStyleBackColor = true;
            // 
            // chkEffectListviewAlphaSelect
            // 
            chkEffectListviewAlphaSelect.AutoSize = true;
            chkEffectListviewAlphaSelect.Location = new Point(733, 53);
            chkEffectListviewAlphaSelect.Name = "chkEffectListviewAlphaSelect";
            chkEffectListviewAlphaSelect.Size = new Size(219, 19);
            chkEffectListviewAlphaSelect.TabIndex = 11;
            chkEffectListviewAlphaSelect.Text = "Show translucent selection rectangle";
            chkEffectListviewAlphaSelect.UseVisualStyleBackColor = true;
            // 
            // chkEffectDragFullWindows
            // 
            chkEffectDragFullWindows.AutoSize = true;
            chkEffectDragFullWindows.Location = new Point(1020, 3);
            chkEffectDragFullWindows.Name = "chkEffectDragFullWindows";
            chkEffectDragFullWindows.Size = new Size(231, 19);
            chkEffectDragFullWindows.TabIndex = 12;
            chkEffectDragFullWindows.Text = "Show window contents while dragging";
            chkEffectDragFullWindows.UseVisualStyleBackColor = true;
            // 
            // chkEffectComboBoxAnimation
            // 
            chkEffectComboBoxAnimation.AutoSize = true;
            chkEffectComboBoxAnimation.Location = new Point(1020, 28);
            chkEffectComboBoxAnimation.Name = "chkEffectComboBoxAnimation";
            chkEffectComboBoxAnimation.Size = new Size(155, 19);
            chkEffectComboBoxAnimation.TabIndex = 13;
            chkEffectComboBoxAnimation.Text = "Slide open combo boxes";
            chkEffectComboBoxAnimation.UseVisualStyleBackColor = true;
            // 
            // chkEffectFontSmoothing
            // 
            chkEffectFontSmoothing.AutoSize = true;
            chkEffectFontSmoothing.Location = new Point(1020, 53);
            chkEffectFontSmoothing.Name = "chkEffectFontSmoothing";
            chkEffectFontSmoothing.Size = new Size(183, 19);
            chkEffectFontSmoothing.TabIndex = 14;
            chkEffectFontSmoothing.Text = "Smooth edges of screen fonts";
            chkEffectFontSmoothing.UseVisualStyleBackColor = true;
            // 
            // chkEffectListBoxSmoothScrolling
            // 
            chkEffectListBoxSmoothScrolling.AutoSize = true;
            chkEffectListBoxSmoothScrolling.Location = new Point(1257, 3);
            chkEffectListBoxSmoothScrolling.Name = "chkEffectListBoxSmoothScrolling";
            chkEffectListBoxSmoothScrolling.Size = new Size(152, 19);
            chkEffectListBoxSmoothScrolling.TabIndex = 15;
            chkEffectListBoxSmoothScrolling.Text = "Smooth-scroll list boxes";
            chkEffectListBoxSmoothScrolling.UseVisualStyleBackColor = true;
            // 
            // chkEffectDropShadow
            // 
            chkEffectDropShadow.AutoSize = true;
            chkEffectDropShadow.Location = new Point(1257, 28);
            chkEffectDropShadow.Name = "chkEffectDropShadow";
            chkEffectDropShadow.Size = new Size(188, 19);
            chkEffectDropShadow.TabIndex = 16;
            chkEffectDropShadow.Text = "Show shadows under windows";
            chkEffectDropShadow.UseVisualStyleBackColor = true;
            // 
            // gbTaskbarSearch
            // 
            gbTaskbarSearch.Controls.Add(rbSearchBox);
            gbTaskbarSearch.Controls.Add(rbSearchIconLabel);
            gbTaskbarSearch.Controls.Add(rbSearchIcon);
            gbTaskbarSearch.Controls.Add(rbSearchHide);
            gbTaskbarSearch.Location = new Point(10, 240);
            gbTaskbarSearch.Name = "gbTaskbarSearch";
            gbTaskbarSearch.Size = new Size(715, 60);
            gbTaskbarSearch.TabIndex = 1;
            gbTaskbarSearch.TabStop = false;
            gbTaskbarSearch.Text = "Taskbar Search Box";
            // 
            // rbSearchBox
            // 
            rbSearchBox.AutoSize = true;
            rbSearchBox.Checked = true;
            rbSearchBox.Location = new Point(15, 25);
            rbSearchBox.Name = "rbSearchBox";
            rbSearchBox.Size = new Size(44, 19);
            rbSearchBox.TabIndex = 0;
            rbSearchBox.TabStop = true;
            rbSearchBox.Text = "Full";
            rbSearchBox.UseVisualStyleBackColor = true;
            // 
            // rbSearchIconLabel
            // 
            rbSearchIconLabel.AutoSize = true;
            rbSearchIconLabel.Location = new Point(100, 25);
            rbSearchIconLabel.Name = "rbSearchIconLabel";
            rbSearchIconLabel.Size = new Size(99, 19);
            rbSearchIconLabel.TabIndex = 1;
            rbSearchIconLabel.Text = "Icon and label";
            rbSearchIconLabel.UseVisualStyleBackColor = true;
            // 
            // rbSearchIcon
            // 
            rbSearchIcon.AutoSize = true;
            rbSearchIcon.Location = new Point(240, 25);
            rbSearchIcon.Name = "rbSearchIcon";
            rbSearchIcon.Size = new Size(48, 19);
            rbSearchIcon.TabIndex = 2;
            rbSearchIcon.Text = "Icon";
            rbSearchIcon.UseVisualStyleBackColor = true;
            // 
            // rbSearchHide
            // 
            rbSearchHide.AutoSize = true;
            rbSearchHide.Location = new Point(330, 25);
            rbSearchHide.Name = "rbSearchHide";
            rbSearchHide.Size = new Size(50, 19);
            rbSearchHide.TabIndex = 3;
            rbSearchHide.Text = "Hide";
            rbSearchHide.UseVisualStyleBackColor = true;
            // 
            // gbTaskbarIcons
            // 
            gbTaskbarIcons.Controls.Add(rbTaskbarIconsDefault);
            gbTaskbarIcons.Controls.Add(rbTaskbarIconsEmpty);
            gbTaskbarIcons.Controls.Add(rbTaskbarIconsCustom);
            gbTaskbarIcons.Controls.Add(txtTaskbarIconsXml);
            gbTaskbarIcons.Location = new Point(10, 310);
            gbTaskbarIcons.Name = "gbTaskbarIcons";
            gbTaskbarIcons.Size = new Size(715, 180);
            gbTaskbarIcons.TabIndex = 2;
            gbTaskbarIcons.TabStop = false;
            gbTaskbarIcons.Text = "Taskbar Icons";
            // 
            // rbTaskbarIconsDefault
            // 
            rbTaskbarIconsDefault.AutoSize = true;
            rbTaskbarIconsDefault.Checked = true;
            rbTaskbarIconsDefault.Location = new Point(15, 25);
            rbTaskbarIconsDefault.Name = "rbTaskbarIconsDefault";
            rbTaskbarIconsDefault.Size = new Size(115, 19);
            rbTaskbarIconsDefault.TabIndex = 0;
            rbTaskbarIconsDefault.TabStop = true;
            rbTaskbarIconsDefault.Text = "Use default icons";
            rbTaskbarIconsDefault.UseVisualStyleBackColor = true;
            // 
            // rbTaskbarIconsEmpty
            // 
            rbTaskbarIconsEmpty.AutoSize = true;
            rbTaskbarIconsEmpty.Location = new Point(15, 50);
            rbTaskbarIconsEmpty.Name = "rbTaskbarIconsEmpty";
            rbTaskbarIconsEmpty.Size = new Size(114, 19);
            rbTaskbarIconsEmpty.TabIndex = 1;
            rbTaskbarIconsEmpty.Text = "Remove all icons";
            rbTaskbarIconsEmpty.UseVisualStyleBackColor = true;
            // 
            // rbTaskbarIconsCustom
            // 
            rbTaskbarIconsCustom.AutoSize = true;
            rbTaskbarIconsCustom.Location = new Point(15, 75);
            rbTaskbarIconsCustom.Name = "rbTaskbarIconsCustom";
            rbTaskbarIconsCustom.Size = new Size(190, 19);
            rbTaskbarIconsCustom.TabIndex = 2;
            rbTaskbarIconsCustom.Text = "Configure icons using XML file:";
            rbTaskbarIconsCustom.UseVisualStyleBackColor = true;
            // 
            // txtTaskbarIconsXml
            // 
            txtTaskbarIconsXml.BorderStyle = BorderStyle.FixedSingle;
            txtTaskbarIconsXml.Enabled = false;
            txtTaskbarIconsXml.Location = new Point(35, 95);
            txtTaskbarIconsXml.Multiline = true;
            txtTaskbarIconsXml.Name = "txtTaskbarIconsXml";
            txtTaskbarIconsXml.ScrollBars = ScrollBars.Both;
            txtTaskbarIconsXml.Size = new Size(674, 79);
            txtTaskbarIconsXml.TabIndex = 3;
            txtTaskbarIconsXml.Text = resources.GetString("txtTaskbarIconsXml.Text");
            txtTaskbarIconsXml.WordWrap = false;
            // 
            // gbStartMenu
            // 
            gbStartMenu.Controls.Add(lblWin10Tiles);
            gbStartMenu.Controls.Add(rbStartTilesDefault);
            gbStartMenu.Controls.Add(rbStartTilesEmpty);
            gbStartMenu.Controls.Add(rbStartTilesCustom);
            gbStartMenu.Controls.Add(txtStartTilesXml);
            gbStartMenu.Controls.Add(lblWin11Pins);
            gbStartMenu.Controls.Add(rbStartPinsDefault);
            gbStartMenu.Controls.Add(rbStartPinsEmpty);
            gbStartMenu.Controls.Add(rbStartPinsCustom);
            gbStartMenu.Controls.Add(txtStartPinsJson);
            gbStartMenu.Location = new Point(10, 500);
            gbStartMenu.Name = "gbStartMenu";
            gbStartMenu.Size = new Size(715, 380);
            gbStartMenu.TabIndex = 3;
            gbStartMenu.TabStop = false;
            gbStartMenu.Text = "Start Menu";
            // 
            // lblWin10Tiles
            // 
            lblWin10Tiles.AutoSize = true;
            lblWin10Tiles.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblWin10Tiles.Location = new Point(15, 25);
            lblWin10Tiles.Name = "lblWin10Tiles";
            lblWin10Tiles.Size = new Size(103, 15);
            lblWin10Tiles.TabIndex = 0;
            lblWin10Tiles.Text = "Windows 10 Tiles";
            // 
            // rbStartTilesDefault
            // 
            rbStartTilesDefault.AutoSize = true;
            rbStartTilesDefault.Checked = true;
            rbStartTilesDefault.Location = new Point(15, 45);
            rbStartTilesDefault.Name = "rbStartTilesDefault";
            rbStartTilesDefault.Size = new Size(108, 19);
            rbStartTilesDefault.TabIndex = 1;
            rbStartTilesDefault.TabStop = true;
            rbStartTilesDefault.Text = "Use default tiles";
            rbStartTilesDefault.UseVisualStyleBackColor = true;
            // 
            // rbStartTilesEmpty
            // 
            rbStartTilesEmpty.AutoSize = true;
            rbStartTilesEmpty.Location = new Point(15, 70);
            rbStartTilesEmpty.Name = "rbStartTilesEmpty";
            rbStartTilesEmpty.Size = new Size(107, 19);
            rbStartTilesEmpty.TabIndex = 2;
            rbStartTilesEmpty.Text = "Remove all tiles";
            rbStartTilesEmpty.UseVisualStyleBackColor = true;
            // 
            // rbStartTilesCustom
            // 
            rbStartTilesCustom.AutoSize = true;
            rbStartTilesCustom.Location = new Point(15, 95);
            rbStartTilesCustom.Name = "rbStartTilesCustom";
            rbStartTilesCustom.Size = new Size(183, 19);
            rbStartTilesCustom.TabIndex = 3;
            rbStartTilesCustom.Text = "Configure tiles using XML file:";
            rbStartTilesCustom.UseVisualStyleBackColor = true;
            // 
            // txtStartTilesXml
            // 
            txtStartTilesXml.BorderStyle = BorderStyle.FixedSingle;
            txtStartTilesXml.Enabled = false;
            txtStartTilesXml.Location = new Point(35, 115);
            txtStartTilesXml.Multiline = true;
            txtStartTilesXml.Name = "txtStartTilesXml";
            txtStartTilesXml.ScrollBars = ScrollBars.Both;
            txtStartTilesXml.Size = new Size(674, 82);
            txtStartTilesXml.TabIndex = 4;
            txtStartTilesXml.Text = resources.GetString("txtStartTilesXml.Text");
            txtStartTilesXml.WordWrap = false;
            // 
            // lblWin11Pins
            // 
            lblWin11Pins.AutoSize = true;
            lblWin11Pins.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblWin11Pins.Location = new Point(15, 200);
            lblWin11Pins.Name = "lblWin11Pins";
            lblWin11Pins.Size = new Size(100, 15);
            lblWin11Pins.TabIndex = 5;
            lblWin11Pins.Text = "Windows 11 Pins";
            // 
            // rbStartPinsDefault
            // 
            rbStartPinsDefault.AutoSize = true;
            rbStartPinsDefault.Checked = true;
            rbStartPinsDefault.Location = new Point(15, 220);
            rbStartPinsDefault.Name = "rbStartPinsDefault";
            rbStartPinsDefault.Size = new Size(109, 19);
            rbStartPinsDefault.TabIndex = 6;
            rbStartPinsDefault.TabStop = true;
            rbStartPinsDefault.Text = "Use default pins";
            rbStartPinsDefault.UseVisualStyleBackColor = true;
            // 
            // rbStartPinsEmpty
            // 
            rbStartPinsEmpty.AutoSize = true;
            rbStartPinsEmpty.Location = new Point(15, 245);
            rbStartPinsEmpty.Name = "rbStartPinsEmpty";
            rbStartPinsEmpty.Size = new Size(108, 19);
            rbStartPinsEmpty.TabIndex = 7;
            rbStartPinsEmpty.Text = "Remove all pins";
            rbStartPinsEmpty.UseVisualStyleBackColor = true;
            // 
            // rbStartPinsCustom
            // 
            rbStartPinsCustom.AutoSize = true;
            rbStartPinsCustom.Location = new Point(15, 270);
            rbStartPinsCustom.Name = "rbStartPinsCustom";
            rbStartPinsCustom.Size = new Size(188, 19);
            rbStartPinsCustom.TabIndex = 8;
            rbStartPinsCustom.Text = "Configure pins using JSON file:";
            rbStartPinsCustom.UseVisualStyleBackColor = true;
            // 
            // txtStartPinsJson
            // 
            txtStartPinsJson.BorderStyle = BorderStyle.FixedSingle;
            txtStartPinsJson.Enabled = false;
            txtStartPinsJson.Location = new Point(35, 290);
            txtStartPinsJson.Multiline = true;
            txtStartPinsJson.Name = "txtStartPinsJson";
            txtStartPinsJson.ScrollBars = ScrollBars.Both;
            txtStartPinsJson.Size = new Size(674, 84);
            txtStartPinsJson.TabIndex = 9;
            txtStartPinsJson.Text = resources.GetString("txtStartPinsJson.Text");
            txtStartPinsJson.WordWrap = false;
            // 
            // gbOtherTaskbar
            // 
            gbOtherTaskbar.Controls.Add(chkDisableWidgets);
            gbOtherTaskbar.Controls.Add(chkLeftTaskbar);
            gbOtherTaskbar.Controls.Add(chkHideTaskView);
            gbOtherTaskbar.Controls.Add(chkShowAllTrayIcons);
            gbOtherTaskbar.Controls.Add(chkDisableBingResults);
            gbOtherTaskbar.Location = new Point(10, 890);
            gbOtherTaskbar.Name = "gbOtherTaskbar";
            gbOtherTaskbar.Size = new Size(715, 150);
            gbOtherTaskbar.TabIndex = 4;
            gbOtherTaskbar.TabStop = false;
            gbOtherTaskbar.Text = "Other Taskbar & Start Tweaks";
            // 
            // chkDisableWidgets
            // 
            chkDisableWidgets.AutoSize = true;
            chkDisableWidgets.Location = new Point(15, 25);
            chkDisableWidgets.Name = "chkDisableWidgets";
            chkDisableWidgets.Size = new Size(108, 19);
            chkDisableWidgets.TabIndex = 0;
            chkDisableWidgets.Text = "Disable widgets";
            chkDisableWidgets.UseVisualStyleBackColor = true;
            // 
            // chkLeftTaskbar
            // 
            chkLeftTaskbar.AutoSize = true;
            chkLeftTaskbar.Location = new Point(15, 50);
            chkLeftTaskbar.Name = "chkLeftTaskbar";
            chkLeftTaskbar.Size = new Size(167, 19);
            chkLeftTaskbar.TabIndex = 1;
            chkLeftTaskbar.Text = "Left-align taskbar in Win11";
            chkLeftTaskbar.UseVisualStyleBackColor = true;
            // 
            // chkHideTaskView
            // 
            chkHideTaskView.AutoSize = true;
            chkHideTaskView.Location = new Point(15, 75);
            chkHideTaskView.Name = "chkHideTaskView";
            chkHideTaskView.Size = new Size(233, 19);
            chkHideTaskView.TabIndex = 2;
            chkHideTaskView.Text = "Hide the Task view button from taskbar";
            chkHideTaskView.UseVisualStyleBackColor = true;
            // 
            // chkShowAllTrayIcons
            // 
            chkShowAllTrayIcons.AutoSize = true;
            chkShowAllTrayIcons.Location = new Point(15, 100);
            chkShowAllTrayIcons.Name = "chkShowAllTrayIcons";
            chkShowAllTrayIcons.Size = new Size(163, 19);
            chkShowAllTrayIcons.TabIndex = 3;
            chkShowAllTrayIcons.Text = "Always show all tray icons";
            chkShowAllTrayIcons.UseVisualStyleBackColor = true;
            // 
            // chkDisableBingResults
            // 
            chkDisableBingResults.AutoSize = true;
            chkDisableBingResults.Location = new Point(15, 125);
            chkDisableBingResults.Name = "chkDisableBingResults";
            chkDisableBingResults.Size = new Size(344, 19);
            chkDisableBingResults.TabIndex = 4;
            chkDisableBingResults.Text = "Do not show Bing results when searching in Start/search box";
            chkDisableBingResults.UseVisualStyleBackColor = true;
            // 
            // tpDeployment
            // 
            tpDeployment.AutoScroll = true;
            tpDeployment.BackColor = SystemColors.Control;
            tpDeployment.Controls.Add(gbPartitioning);
            tpDeployment.Controls.Add(gbEdition);
            tpDeployment.Controls.Add(gbImage);
            tpDeployment.Controls.Add(gbWinPE);
            tpDeployment.Controls.Add(gbWiFi);
            tpDeployment.Controls.Add(gbVM);
            tpDeployment.Location = new Point(4, 24);
            tpDeployment.Name = "tpDeployment";
            tpDeployment.Padding = new Padding(3);
            tpDeployment.Size = new Size(748, 312);
            tpDeployment.TabIndex = 5;
            tpDeployment.Text = "Deployment & Advanced";
            // 
            // gbPartitioning
            // 
            gbPartitioning.Controls.Add(rbPartInteractive);
            gbPartitioning.Controls.Add(rbPartUnattended);
            gbPartitioning.Controls.Add(pnlPartUnattended);
            gbPartitioning.Controls.Add(rbPartCustom);
            gbPartitioning.Controls.Add(pnlPartCustom);
            gbPartitioning.Controls.Add(lblDiskAssertion);
            gbPartitioning.Controls.Add(rbAssertSkip);
            gbPartitioning.Controls.Add(rbAssertScript);
            gbPartitioning.Controls.Add(txtAssertScript);
            gbPartitioning.Location = new Point(10, 10);
            gbPartitioning.Name = "gbPartitioning";
            gbPartitioning.Size = new Size(715, 650);
            gbPartitioning.TabIndex = 0;
            gbPartitioning.TabStop = false;
            gbPartitioning.Text = "Partitioning and formatting";
            // 
            // rbPartInteractive
            // 
            rbPartInteractive.AutoSize = true;
            rbPartInteractive.Checked = true;
            rbPartInteractive.Location = new Point(15, 25);
            rbPartInteractive.Name = "rbPartInteractive";
            rbPartInteractive.Size = new Size(252, 19);
            rbPartInteractive.TabIndex = 0;
            rbPartInteractive.TabStop = true;
            rbPartInteractive.Text = "Partition the disk interactively during Setup";
            rbPartInteractive.UseVisualStyleBackColor = true;
            // 
            // rbPartUnattended
            // 
            rbPartUnattended.AutoSize = true;
            rbPartUnattended.Location = new Point(15, 50);
            rbPartUnattended.Name = "rbPartUnattended";
            rbPartUnattended.Size = new Size(353, 19);
            rbPartUnattended.TabIndex = 1;
            rbPartUnattended.Text = "Let Windows Setup wipe, partition and format your hard drive:";
            rbPartUnattended.UseVisualStyleBackColor = true;
            // 
            // pnlPartUnattended
            // 
            pnlPartUnattended.Controls.Add(rbPartGpt);
            pnlPartUnattended.Controls.Add(rbPartMbr);
            pnlPartUnattended.Controls.Add(lblEspSize);
            pnlPartUnattended.Controls.Add(numEspSize);
            pnlPartUnattended.Controls.Add(rbRecPartition);
            pnlPartUnattended.Controls.Add(numRecSize);
            pnlPartUnattended.Controls.Add(rbRecFolder);
            pnlPartUnattended.Controls.Add(rbRecNone);
            pnlPartUnattended.Enabled = false;
            pnlPartUnattended.Location = new Point(35, 70);
            pnlPartUnattended.Name = "pnlPartUnattended";
            pnlPartUnattended.Size = new Size(674, 130);
            pnlPartUnattended.TabIndex = 2;
            // 
            // rbPartGpt
            // 
            rbPartGpt.AutoSize = true;
            rbPartGpt.Checked = true;
            rbPartGpt.Location = new Point(0, 0);
            rbPartGpt.Name = "rbPartGpt";
            rbPartGpt.Size = new Size(47, 19);
            rbPartGpt.TabIndex = 0;
            rbPartGpt.TabStop = true;
            rbPartGpt.Text = "GPT";
            rbPartGpt.UseVisualStyleBackColor = true;
            // 
            // rbPartMbr
            // 
            rbPartMbr.AutoSize = true;
            rbPartMbr.Location = new Point(0, 25);
            rbPartMbr.Name = "rbPartMbr";
            rbPartMbr.Size = new Size(50, 19);
            rbPartMbr.TabIndex = 1;
            rbPartMbr.Text = "MBR";
            rbPartMbr.UseVisualStyleBackColor = true;
            // 
            // lblEspSize
            // 
            lblEspSize.AutoSize = true;
            lblEspSize.Location = new Point(60, 2);
            lblEspSize.Name = "lblEspSize";
            lblEspSize.Size = new Size(81, 15);
            lblEspSize.TabIndex = 2;
            lblEspSize.Text = "ESP Size (MB):";
            // 
            // numEspSize
            // 
            numEspSize.Location = new Point(145, 0);
            numEspSize.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numEspSize.Minimum = new decimal(new int[] { 100, 0, 0, 0 });
            numEspSize.Name = "numEspSize";
            numEspSize.Size = new Size(60, 23);
            numEspSize.TabIndex = 3;
            numEspSize.Value = new decimal(new int[] { 300, 0, 0, 0 });
            // 
            // rbRecPartition
            // 
            rbRecPartition.AutoSize = true;
            rbRecPartition.Checked = true;
            rbRecPartition.Location = new Point(0, 55);
            rbRecPartition.Name = "rbRecPartition";
            rbRecPartition.Size = new Size(238, 19);
            rbRecPartition.TabIndex = 4;
            rbRecPartition.TabStop = true;
            rbRecPartition.Text = "Install WinRE on recovery partition (MB):";
            rbRecPartition.UseVisualStyleBackColor = true;
            // 
            // numRecSize
            // 
            numRecSize.Location = new Point(250, 55);
            numRecSize.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numRecSize.Minimum = new decimal(new int[] { 300, 0, 0, 0 });
            numRecSize.Name = "numRecSize";
            numRecSize.Size = new Size(60, 23);
            numRecSize.TabIndex = 5;
            numRecSize.Value = new decimal(new int[] { 1000, 0, 0, 0 });
            // 
            // rbRecFolder
            // 
            rbRecFolder.AutoSize = true;
            rbRecFolder.Location = new Point(0, 80);
            rbRecFolder.Name = "rbRecFolder";
            rbRecFolder.Size = new Size(210, 19);
            rbRecFolder.TabIndex = 6;
            rbRecFolder.Text = "Install WinRE on Windows partition";
            rbRecFolder.UseVisualStyleBackColor = true;
            // 
            // rbRecNone
            // 
            rbRecNone.AutoSize = true;
            rbRecNone.Location = new Point(0, 105);
            rbRecNone.Name = "rbRecNone";
            rbRecNone.Size = new Size(105, 19);
            rbRecNone.TabIndex = 7;
            rbRecNone.Text = "Remove WinRE";
            rbRecNone.UseVisualStyleBackColor = true;
            // 
            // rbPartCustom
            // 
            rbPartCustom.AutoSize = true;
            rbPartCustom.Location = new Point(15, 210);
            rbPartCustom.Name = "rbPartCustom";
            rbPartCustom.Size = new Size(244, 19);
            rbPartCustom.TabIndex = 3;
            rbPartCustom.Text = "Use a custom diskpart script to configure:";
            rbPartCustom.UseVisualStyleBackColor = true;
            // 
            // pnlPartCustom
            // 
            pnlPartCustom.Controls.Add(txtDiskpartScript);
            pnlPartCustom.Controls.Add(rbInstallAvailable);
            pnlPartCustom.Controls.Add(rbInstallCustom);
            pnlPartCustom.Controls.Add(numInstallDisk);
            pnlPartCustom.Controls.Add(numInstallPartition);
            pnlPartCustom.Enabled = false;
            pnlPartCustom.Location = new Point(35, 230);
            pnlPartCustom.Name = "pnlPartCustom";
            pnlPartCustom.Size = new Size(674, 200);
            pnlPartCustom.TabIndex = 4;
            // 
            // txtDiskpartScript
            // 
            txtDiskpartScript.BorderStyle = BorderStyle.FixedSingle;
            txtDiskpartScript.Location = new Point(0, 0);
            txtDiskpartScript.Multiline = true;
            txtDiskpartScript.Name = "txtDiskpartScript";
            txtDiskpartScript.ScrollBars = ScrollBars.Both;
            txtDiskpartScript.Size = new Size(674, 120);
            txtDiskpartScript.TabIndex = 0;
            txtDiskpartScript.Text = resources.GetString("txtDiskpartScript.Text");
            txtDiskpartScript.WordWrap = false;
            // 
            // rbInstallAvailable
            // 
            rbInstallAvailable.AutoSize = true;
            rbInstallAvailable.Checked = true;
            rbInstallAvailable.Location = new Point(0, 130);
            rbInstallAvailable.Name = "rbInstallAvailable";
            rbInstallAvailable.Size = new Size(293, 19);
            rbInstallAvailable.TabIndex = 1;
            rbInstallAvailable.TabStop = true;
            rbInstallAvailable.Text = "Install to first available partition with enough space";
            rbInstallAvailable.UseVisualStyleBackColor = true;
            // 
            // rbInstallCustom
            // 
            rbInstallCustom.AutoSize = true;
            rbInstallCustom.Location = new Point(0, 155);
            rbInstallCustom.Name = "rbInstallCustom";
            rbInstallCustom.Size = new Size(165, 19);
            rbInstallCustom.TabIndex = 2;
            rbInstallCustom.Text = "Install to another partition:";
            rbInstallCustom.UseVisualStyleBackColor = true;
            // 
            // numInstallDisk
            // 
            numInstallDisk.Location = new Point(175, 155);
            numInstallDisk.Name = "numInstallDisk";
            numInstallDisk.Size = new Size(40, 23);
            numInstallDisk.TabIndex = 3;
            // 
            // numInstallPartition
            // 
            numInstallPartition.Location = new Point(225, 155);
            numInstallPartition.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numInstallPartition.Name = "numInstallPartition";
            numInstallPartition.Size = new Size(40, 23);
            numInstallPartition.TabIndex = 4;
            numInstallPartition.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // lblDiskAssertion
            // 
            lblDiskAssertion.AutoSize = true;
            lblDiskAssertion.Location = new Point(15, 440);
            lblDiskAssertion.Name = "lblDiskAssertion";
            lblDiskAssertion.Size = new Size(350, 15);
            lblDiskAssertion.TabIndex = 5;
            lblDiskAssertion.Text = "Disk Assertion (Check if disk 0 is actually the hard drive, not USB):";
            // 
            // rbAssertSkip
            // 
            rbAssertSkip.AutoSize = true;
            rbAssertSkip.Checked = true;
            rbAssertSkip.Location = new Point(15, 460);
            rbAssertSkip.Name = "rbAssertSkip";
            rbAssertSkip.Size = new Size(123, 19);
            rbAssertSkip.TabIndex = 6;
            rbAssertSkip.TabStop = true;
            rbAssertSkip.Text = "Do not run a script";
            rbAssertSkip.UseVisualStyleBackColor = true;
            // 
            // rbAssertScript
            // 
            rbAssertScript.AutoSize = true;
            rbAssertScript.Location = new Point(15, 485);
            rbAssertScript.Name = "rbAssertScript";
            rbAssertScript.Size = new Size(226, 19);
            rbAssertScript.TabIndex = 7;
            rbAssertScript.Text = "Run this VBScript to check disk layout:";
            rbAssertScript.UseVisualStyleBackColor = true;
            // 
            // txtAssertScript
            // 
            txtAssertScript.BorderStyle = BorderStyle.FixedSingle;
            txtAssertScript.Enabled = false;
            txtAssertScript.Location = new Point(35, 505);
            txtAssertScript.Multiline = true;
            txtAssertScript.Name = "txtAssertScript";
            txtAssertScript.ScrollBars = ScrollBars.Both;
            txtAssertScript.Size = new Size(674, 139);
            txtAssertScript.TabIndex = 8;
            txtAssertScript.Text = resources.GetString("txtAssertScript.Text");
            txtAssertScript.WordWrap = false;
            // 
            // gbEdition
            // 
            gbEdition.Controls.Add(rbEdGeneric);
            gbEdition.Controls.Add(cmbEdGeneric);
            gbEdition.Controls.Add(rbEdCustom);
            gbEdition.Controls.Add(txtEdCustom);
            gbEdition.Controls.Add(rbEdInteractive);
            gbEdition.Controls.Add(rbEdFirmware);
            gbEdition.Location = new Point(10, 670);
            gbEdition.Name = "gbEdition";
            gbEdition.Size = new Size(715, 130);
            gbEdition.TabIndex = 1;
            gbEdition.TabStop = false;
            gbEdition.Text = "Windows Edition";
            // 
            // rbEdGeneric
            // 
            rbEdGeneric.AutoSize = true;
            rbEdGeneric.Checked = true;
            rbEdGeneric.Location = new Point(15, 25);
            rbEdGeneric.Name = "rbEdGeneric";
            rbEdGeneric.Size = new Size(155, 19);
            rbEdGeneric.TabIndex = 0;
            rbEdGeneric.TabStop = true;
            rbEdGeneric.Text = "Use generic product key:";
            rbEdGeneric.UseVisualStyleBackColor = true;
            // 
            // cmbEdGeneric
            // 
            cmbEdGeneric.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbEdGeneric.FormattingEnabled = true;
            cmbEdGeneric.Location = new Point(180, 24);
            cmbEdGeneric.Name = "cmbEdGeneric";
            cmbEdGeneric.Size = new Size(200, 23);
            cmbEdGeneric.TabIndex = 1;
            // 
            // rbEdCustom
            // 
            rbEdCustom.AutoSize = true;
            rbEdCustom.Location = new Point(15, 50);
            rbEdCustom.Name = "rbEdCustom";
            rbEdCustom.Size = new Size(165, 19);
            rbEdCustom.TabIndex = 2;
            rbEdCustom.Text = "Enter another product key:";
            rbEdCustom.UseVisualStyleBackColor = true;
            // 
            // txtEdCustom
            // 
            txtEdCustom.BorderStyle = BorderStyle.FixedSingle;
            txtEdCustom.Enabled = false;
            txtEdCustom.Location = new Point(180, 49);
            txtEdCustom.Name = "txtEdCustom";
            txtEdCustom.Size = new Size(200, 23);
            txtEdCustom.TabIndex = 3;
            txtEdCustom.Text = "VK7JG-NPHTM-C97JM-9MPGT-3V66T";
            // 
            // rbEdInteractive
            // 
            rbEdInteractive.AutoSize = true;
            rbEdInteractive.Location = new Point(15, 75);
            rbEdInteractive.Name = "rbEdInteractive";
            rbEdInteractive.Size = new Size(265, 19);
            rbEdInteractive.TabIndex = 4;
            rbEdInteractive.Text = "Enter a product key interactively during Setup";
            rbEdInteractive.UseVisualStyleBackColor = true;
            // 
            // rbEdFirmware
            // 
            rbEdFirmware.AutoSize = true;
            rbEdFirmware.Location = new Point(15, 100);
            rbEdFirmware.Name = "rbEdFirmware";
            rbEdFirmware.Size = new Size(265, 19);
            rbEdFirmware.TabIndex = 5;
            rbEdFirmware.Text = "Use product key stored in BIOS/UEFI firmware";
            rbEdFirmware.UseVisualStyleBackColor = true;
            // 
            // gbImage
            // 
            gbImage.Controls.Add(rbImgAuto);
            gbImage.Controls.Add(rbImgIndex);
            gbImage.Controls.Add(numImgIndex);
            gbImage.Controls.Add(rbImgName);
            gbImage.Controls.Add(txtImgName);
            gbImage.Location = new Point(10, 810);
            gbImage.Name = "gbImage";
            gbImage.Size = new Size(715, 100);
            gbImage.TabIndex = 2;
            gbImage.TabStop = false;
            gbImage.Text = "Source Image";
            // 
            // rbImgAuto
            // 
            rbImgAuto.AutoSize = true;
            rbImgAuto.Checked = true;
            rbImgAuto.Location = new Point(15, 25);
            rbImgAuto.Name = "rbImgAuto";
            rbImgAuto.Size = new Size(228, 19);
            rbImgAuto.TabIndex = 0;
            rbImgAuto.TabStop = true;
            rbImgAuto.Text = "Select image according to product key";
            rbImgAuto.UseVisualStyleBackColor = true;
            // 
            // rbImgIndex
            // 
            rbImgIndex.AutoSize = true;
            rbImgIndex.Location = new Point(15, 50);
            rbImgIndex.Name = "rbImgIndex";
            rbImgIndex.Size = new Size(152, 19);
            rbImgIndex.TabIndex = 1;
            rbImgIndex.Text = "Select image with index:";
            rbImgIndex.UseVisualStyleBackColor = true;
            // 
            // numImgIndex
            // 
            numImgIndex.Enabled = false;
            numImgIndex.Location = new Point(180, 50);
            numImgIndex.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numImgIndex.Name = "numImgIndex";
            numImgIndex.Size = new Size(60, 23);
            numImgIndex.TabIndex = 2;
            numImgIndex.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // rbImgName
            // 
            rbImgName.AutoSize = true;
            rbImgName.Location = new Point(15, 75);
            rbImgName.Name = "rbImgName";
            rbImgName.Size = new Size(154, 19);
            rbImgName.TabIndex = 3;
            rbImgName.Text = "Select image with name:";
            rbImgName.UseVisualStyleBackColor = true;
            // 
            // txtImgName
            // 
            txtImgName.BorderStyle = BorderStyle.FixedSingle;
            txtImgName.Enabled = false;
            txtImgName.Location = new Point(180, 74);
            txtImgName.Name = "txtImgName";
            txtImgName.Size = new Size(200, 23);
            txtImgName.TabIndex = 4;
            txtImgName.Text = "Windows 11 Pro";
            // 
            // gbWinPE
            // 
            gbWinPE.Controls.Add(rbPeDefault);
            gbWinPE.Controls.Add(rbPeGenerated);
            gbWinPE.Controls.Add(chkPeDisable8dot3);
            gbWinPE.Controls.Add(chkPePauseFormat);
            gbWinPE.Controls.Add(chkPePauseReboot);
            gbWinPE.Controls.Add(rbPeScript);
            gbWinPE.Controls.Add(txtPeScript);
            gbWinPE.Location = new Point(10, 920);
            gbWinPE.Name = "gbWinPE";
            gbWinPE.Size = new Size(715, 250);
            gbWinPE.TabIndex = 3;
            gbWinPE.TabStop = false;
            gbWinPE.Text = "Windows PE Operation";
            // 
            // rbPeDefault
            // 
            rbPeDefault.AutoSize = true;
            rbPeDefault.Checked = true;
            rbPeDefault.Location = new Point(15, 25);
            rbPeDefault.Name = "rbPeDefault";
            rbPeDefault.Size = new Size(307, 19);
            rbPeDefault.TabIndex = 0;
            rbPeDefault.TabStop = true;
            rbPeDefault.Text = "Let Windows Setup (setup.exe) handle WinPE as usual";
            rbPeDefault.UseVisualStyleBackColor = true;
            // 
            // rbPeGenerated
            // 
            rbPeGenerated.AutoSize = true;
            rbPeGenerated.Location = new Point(15, 50);
            rbPeGenerated.Name = "rbPeGenerated";
            rbPeGenerated.Size = new Size(279, 19);
            rbPeGenerated.TabIndex = 1;
            rbPeGenerated.Text = "Generate a .cmd script using the form's settings:";
            rbPeGenerated.UseVisualStyleBackColor = true;
            // 
            // chkPeDisable8dot3
            // 
            chkPeDisable8dot3.AutoSize = true;
            chkPeDisable8dot3.Enabled = false;
            chkPeDisable8dot3.Location = new Point(35, 75);
            chkPeDisable8dot3.Name = "chkPeDisable8dot3";
            chkPeDisable8dot3.Size = new Size(139, 19);
            chkPeDisable8dot3.TabIndex = 2;
            chkPeDisable8dot3.Text = "Disable 8.3 file names";
            chkPeDisable8dot3.UseVisualStyleBackColor = true;
            // 
            // chkPePauseFormat
            // 
            chkPePauseFormat.AutoSize = true;
            chkPePauseFormat.Enabled = false;
            chkPePauseFormat.Location = new Point(35, 100);
            chkPePauseFormat.Name = "chkPePauseFormat";
            chkPePauseFormat.Size = new Size(248, 19);
            chkPePauseFormat.TabIndex = 3;
            chkPePauseFormat.Text = "Pause before disk is partitioned/formatted";
            chkPePauseFormat.UseVisualStyleBackColor = true;
            // 
            // chkPePauseReboot
            // 
            chkPePauseReboot.AutoSize = true;
            chkPePauseReboot.Enabled = false;
            chkPePauseReboot.Location = new Point(35, 125);
            chkPePauseReboot.Name = "chkPePauseReboot";
            chkPePauseReboot.Size = new Size(230, 19);
            chkPePauseReboot.TabIndex = 4;
            chkPePauseReboot.Text = "Pause before WinPE reboots at the end";
            chkPePauseReboot.UseVisualStyleBackColor = true;
            // 
            // rbPeScript
            // 
            rbPeScript.AutoSize = true;
            rbPeScript.Location = new Point(15, 150);
            rbPeScript.Name = "rbPeScript";
            rbPeScript.Size = new Size(251, 19);
            rbPeScript.TabIndex = 5;
            rbPeScript.Text = "Use a custom .cmd script to handle WinPE:";
            rbPeScript.UseVisualStyleBackColor = true;
            // 
            // txtPeScript
            // 
            txtPeScript.BorderStyle = BorderStyle.FixedSingle;
            txtPeScript.Enabled = false;
            txtPeScript.Location = new Point(35, 170);
            txtPeScript.Multiline = true;
            txtPeScript.Name = "txtPeScript";
            txtPeScript.ScrollBars = ScrollBars.Both;
            txtPeScript.Size = new Size(674, 74);
            txtPeScript.TabIndex = 6;
            txtPeScript.Text = resources.GetString("txtPeScript.Text");
            txtPeScript.WordWrap = false;
            // 
            // gbWiFi
            // 
            gbWiFi.Controls.Add(rbWifiInteractive);
            gbWiFi.Controls.Add(rbWifiSkip);
            gbWiFi.Controls.Add(rbWifiUnattended);
            gbWiFi.Controls.Add(txtWifiSsid);
            gbWiFi.Controls.Add(chkWifiHidden);
            gbWiFi.Controls.Add(cmbWifiAuth);
            gbWiFi.Controls.Add(txtWifiPass);
            gbWiFi.Controls.Add(rbWifiProfile);
            gbWiFi.Controls.Add(txtWifiProfile);
            gbWiFi.Location = new Point(10, 1180);
            gbWiFi.Name = "gbWiFi";
            gbWiFi.Size = new Size(715, 250);
            gbWiFi.TabIndex = 4;
            gbWiFi.TabStop = false;
            gbWiFi.Text = "WLAN / Wi-Fi Setup";
            // 
            // rbWifiInteractive
            // 
            rbWifiInteractive.AutoSize = true;
            rbWifiInteractive.Checked = true;
            rbWifiInteractive.Location = new Point(15, 25);
            rbWifiInteractive.Name = "rbWifiInteractive";
            rbWifiInteractive.Size = new Size(247, 19);
            rbWifiInteractive.TabIndex = 0;
            rbWifiInteractive.TabStop = true;
            rbWifiInteractive.Text = "Configure Wi-Fi interactively during Setup";
            rbWifiInteractive.UseVisualStyleBackColor = true;
            // 
            // rbWifiSkip
            // 
            rbWifiSkip.AutoSize = true;
            rbWifiSkip.Location = new Point(15, 50);
            rbWifiSkip.Name = "rbWifiSkip";
            rbWifiSkip.Size = new Size(153, 19);
            rbWifiSkip.TabIndex = 1;
            rbWifiSkip.Text = "Skip Wi-Fi configuration";
            rbWifiSkip.UseVisualStyleBackColor = true;
            // 
            // rbWifiUnattended
            // 
            rbWifiUnattended.AutoSize = true;
            rbWifiUnattended.Location = new Point(15, 75);
            rbWifiUnattended.Name = "rbWifiUnattended";
            rbWifiUnattended.Size = new Size(188, 19);
            rbWifiUnattended.TabIndex = 2;
            rbWifiUnattended.Text = "Configure Wi-Fi using settings:";
            rbWifiUnattended.UseVisualStyleBackColor = true;
            // 
            // txtWifiSsid
            // 
            txtWifiSsid.BorderStyle = BorderStyle.FixedSingle;
            txtWifiSsid.Enabled = false;
            txtWifiSsid.Location = new Point(150, 95);
            txtWifiSsid.Name = "txtWifiSsid";
            txtWifiSsid.PlaceholderText = "SSID";
            txtWifiSsid.Size = new Size(150, 23);
            txtWifiSsid.TabIndex = 3;
            // 
            // chkWifiHidden
            // 
            chkWifiHidden.AutoSize = true;
            chkWifiHidden.Enabled = false;
            chkWifiHidden.Location = new Point(310, 97);
            chkWifiHidden.Name = "chkWifiHidden";
            chkWifiHidden.Size = new Size(202, 19);
            chkWifiHidden.TabIndex = 4;
            chkWifiHidden.Text = "Connect even if not broadcasting";
            chkWifiHidden.UseVisualStyleBackColor = true;
            // 
            // cmbWifiAuth
            // 
            cmbWifiAuth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbWifiAuth.Enabled = false;
            cmbWifiAuth.FormattingEnabled = true;
            cmbWifiAuth.Items.AddRange(new object[] { "Open", "WPA2PSK", "WPA3SAE" });
            cmbWifiAuth.Location = new Point(150, 124);
            cmbWifiAuth.Name = "cmbWifiAuth";
            cmbWifiAuth.Size = new Size(150, 23);
            cmbWifiAuth.TabIndex = 5;
            // 
            // txtWifiPass
            // 
            txtWifiPass.BorderStyle = BorderStyle.FixedSingle;
            txtWifiPass.Enabled = false;
            txtWifiPass.Location = new Point(310, 124);
            txtWifiPass.Name = "txtWifiPass";
            txtWifiPass.PlaceholderText = "Password";
            txtWifiPass.Size = new Size(150, 23);
            txtWifiPass.TabIndex = 6;
            // 
            // rbWifiProfile
            // 
            rbWifiProfile.AutoSize = true;
            rbWifiProfile.Location = new Point(15, 155);
            rbWifiProfile.Name = "rbWifiProfile";
            rbWifiProfile.Size = new Size(206, 19);
            rbWifiProfile.TabIndex = 7;
            rbWifiProfile.Text = "Configure Wi-Fi using an XML file:";
            rbWifiProfile.UseVisualStyleBackColor = true;
            // 
            // txtWifiProfile
            // 
            txtWifiProfile.BorderStyle = BorderStyle.FixedSingle;
            txtWifiProfile.Enabled = false;
            txtWifiProfile.Location = new Point(35, 175);
            txtWifiProfile.Multiline = true;
            txtWifiProfile.Name = "txtWifiProfile";
            txtWifiProfile.ScrollBars = ScrollBars.Both;
            txtWifiProfile.Size = new Size(674, 69);
            txtWifiProfile.TabIndex = 8;
            txtWifiProfile.Text = "<WLANProfile xmlns=\"http://www.microsoft.com/networking/WLAN/profile/v1\">\r\n  <name>WLAN-123456</name>\r\n</WLANProfile>";
            txtWifiProfile.WordWrap = false;
            // 
            // gbVM
            // 
            gbVM.Controls.Add(chkVmBox);
            gbVM.Controls.Add(chkVmWare);
            gbVM.Controls.Add(chkVmVirtIo);
            gbVM.Controls.Add(chkVmParallels);
            gbVM.Location = new Point(10, 1440);
            gbVM.Name = "gbVM";
            gbVM.Size = new Size(715, 60);
            gbVM.TabIndex = 5;
            gbVM.TabStop = false;
            gbVM.Text = "Virtual Machine Support";
            // 
            // chkVmBox
            // 
            chkVmBox.AutoSize = true;
            chkVmBox.Location = new Point(15, 25);
            chkVmBox.Name = "chkVmBox";
            chkVmBox.Size = new Size(133, 19);
            chkVmBox.TabIndex = 0;
            chkVmBox.Text = "VirtualBox Additions";
            chkVmBox.UseVisualStyleBackColor = true;
            // 
            // chkVmWare
            // 
            chkVmWare.AutoSize = true;
            chkVmWare.Location = new Point(180, 25);
            chkVmWare.Name = "chkVmWare";
            chkVmWare.Size = new Size(100, 19);
            chkVmWare.TabIndex = 1;
            chkVmWare.Text = "VMware Tools";
            chkVmWare.UseVisualStyleBackColor = true;
            // 
            // chkVmVirtIo
            // 
            chkVmVirtIo.AutoSize = true;
            chkVmVirtIo.Location = new Point(310, 25);
            chkVmVirtIo.Name = "chkVmVirtIo";
            chkVmVirtIo.Size = new Size(120, 19);
            chkVmVirtIo.TabIndex = 2;
            chkVmVirtIo.Text = "VirtIO Guest Tools";
            chkVmVirtIo.UseVisualStyleBackColor = true;
            // 
            // chkVmParallels
            // 
            chkVmParallels.AutoSize = true;
            chkVmParallels.Location = new Point(460, 25);
            chkVmParallels.Name = "chkVmParallels";
            chkVmParallels.Size = new Size(100, 19);
            chkVmParallels.TabIndex = 3;
            chkVmParallels.Text = "Parallels Tools";
            chkVmParallels.UseVisualStyleBackColor = true;
            // 
            // tpSecurity
            // 
            tpSecurity.AutoScroll = true;
            tpSecurity.BackColor = SystemColors.Control;
            tpSecurity.Controls.Add(gbWdac);
            tpSecurity.Controls.Add(gbAppLocker);
            tpSecurity.Location = new Point(4, 24);
            tpSecurity.Name = "tpSecurity";
            tpSecurity.Padding = new Padding(3);
            tpSecurity.Size = new Size(748, 312);
            tpSecurity.TabIndex = 6;
            tpSecurity.Text = "Security Policies";
            // 
            // gbWdac
            // 
            gbWdac.Controls.Add(rbWdacSkip);
            gbWdac.Controls.Add(rbWdacConfigure);
            gbWdac.Controls.Add(pnlWdac);
            gbWdac.Location = new Point(10, 10);
            gbWdac.Name = "gbWdac";
            gbWdac.Size = new Size(715, 150);
            gbWdac.TabIndex = 0;
            gbWdac.TabStop = false;
            gbWdac.Text = "Windows Defender Application Control (WDAC)";
            // 
            // rbWdacSkip
            // 
            rbWdacSkip.AutoSize = true;
            rbWdacSkip.Checked = true;
            rbWdacSkip.Location = new Point(15, 25);
            rbWdacSkip.Name = "rbWdacSkip";
            rbWdacSkip.Size = new Size(153, 19);
            rbWdacSkip.TabIndex = 0;
            rbWdacSkip.TabStop = true;
            rbWdacSkip.Text = "Do not configure WDAC";
            rbWdacSkip.UseVisualStyleBackColor = true;
            // 
            // rbWdacConfigure
            // 
            rbWdacConfigure.AutoSize = true;
            rbWdacConfigure.Location = new Point(15, 50);
            rbWdacConfigure.Name = "rbWdacConfigure";
            rbWdacConfigure.Size = new Size(193, 19);
            rbWdacConfigure.TabIndex = 1;
            rbWdacConfigure.Text = "Configure a basic WDAC policy:";
            rbWdacConfigure.UseVisualStyleBackColor = true;
            // 
            // pnlWdac
            // 
            pnlWdac.Controls.Add(rbWdacAudit);
            pnlWdac.Controls.Add(rbWdacAuditBoot);
            pnlWdac.Controls.Add(rbWdacEnforce);
            pnlWdac.Controls.Add(rbWdacRestricted);
            pnlWdac.Controls.Add(rbWdacUnrestricted);
            pnlWdac.Enabled = false;
            pnlWdac.Location = new Point(35, 70);
            pnlWdac.Name = "pnlWdac";
            pnlWdac.Size = new Size(650, 70);
            pnlWdac.TabIndex = 2;
            // 
            // rbWdacAudit
            // 
            rbWdacAudit.AutoSize = true;
            rbWdacAudit.Location = new Point(0, 0);
            rbWdacAudit.Name = "rbWdacAudit";
            rbWdacAudit.Size = new Size(105, 19);
            rbWdacAudit.TabIndex = 0;
            rbWdacAudit.Text = "Auditing mode";
            rbWdacAudit.UseVisualStyleBackColor = true;
            // 
            // rbWdacAuditBoot
            // 
            rbWdacAuditBoot.AutoSize = true;
            rbWdacAuditBoot.Checked = true;
            rbWdacAuditBoot.Location = new Point(120, 0);
            rbWdacAuditBoot.Name = "rbWdacAuditBoot";
            rbWdacAuditBoot.Size = new Size(169, 19);
            rbWdacAuditBoot.TabIndex = 1;
            rbWdacAuditBoot.TabStop = true;
            rbWdacAuditBoot.Text = "Auditing mode on boot fail";
            rbWdacAuditBoot.UseVisualStyleBackColor = true;
            // 
            // rbWdacEnforce
            // 
            rbWdacEnforce.AutoSize = true;
            rbWdacEnforce.Location = new Point(320, 0);
            rbWdacEnforce.Name = "rbWdacEnforce";
            rbWdacEnforce.Size = new Size(127, 19);
            rbWdacEnforce.TabIndex = 2;
            rbWdacEnforce.Text = "Enforcement mode";
            rbWdacEnforce.UseVisualStyleBackColor = true;
            // 
            // rbWdacRestricted
            // 
            rbWdacRestricted.AutoSize = true;
            rbWdacRestricted.Checked = true;
            rbWdacRestricted.Location = new Point(0, 30);
            rbWdacRestricted.Name = "rbWdacRestricted";
            rbWdacRestricted.Size = new Size(181, 19);
            rbWdacRestricted.TabIndex = 3;
            rbWdacRestricted.TabStop = true;
            rbWdacRestricted.Text = "Restricted (Constrained Lang)";
            rbWdacRestricted.UseVisualStyleBackColor = true;
            // 
            // rbWdacUnrestricted
            // 
            rbWdacUnrestricted.AutoSize = true;
            rbWdacUnrestricted.Location = new Point(200, 30);
            rbWdacUnrestricted.Name = "rbWdacUnrestricted";
            rbWdacUnrestricted.Size = new Size(148, 19);
            rbWdacUnrestricted.TabIndex = 4;
            rbWdacUnrestricted.Text = "Unrestricted (Full Lang)";
            rbWdacUnrestricted.UseVisualStyleBackColor = true;
            // 
            // gbAppLocker
            // 
            gbAppLocker.Controls.Add(rbAppLockerSkip);
            gbAppLocker.Controls.Add(rbAppLockerConfigure);
            gbAppLocker.Controls.Add(txtAppLocker);
            gbAppLocker.Location = new Point(10, 170);
            gbAppLocker.Name = "gbAppLocker";
            gbAppLocker.Size = new Size(715, 160);
            gbAppLocker.TabIndex = 1;
            gbAppLocker.TabStop = false;
            gbAppLocker.Text = "AppLocker";
            // 
            // rbAppLockerSkip
            // 
            rbAppLockerSkip.AutoSize = true;
            rbAppLockerSkip.Checked = true;
            rbAppLockerSkip.Location = new Point(15, 25);
            rbAppLockerSkip.Name = "rbAppLockerSkip";
            rbAppLockerSkip.Size = new Size(175, 19);
            rbAppLockerSkip.TabIndex = 0;
            rbAppLockerSkip.TabStop = true;
            rbAppLockerSkip.Text = "Do not configure AppLocker";
            rbAppLockerSkip.UseVisualStyleBackColor = true;
            // 
            // rbAppLockerConfigure
            // 
            rbAppLockerConfigure.AutoSize = true;
            rbAppLockerConfigure.Location = new Point(15, 50);
            rbAppLockerConfigure.Name = "rbAppLockerConfigure";
            rbAppLockerConfigure.Size = new Size(154, 19);
            rbAppLockerConfigure.TabIndex = 1;
            rbAppLockerConfigure.Text = "Apply AppLocker policy:";
            rbAppLockerConfigure.UseVisualStyleBackColor = true;
            // 
            // txtAppLocker
            // 
            txtAppLocker.BorderStyle = BorderStyle.FixedSingle;
            txtAppLocker.Enabled = false;
            txtAppLocker.Location = new Point(35, 70);
            txtAppLocker.Multiline = true;
            txtAppLocker.Name = "txtAppLocker";
            txtAppLocker.ScrollBars = ScrollBars.Both;
            txtAppLocker.Size = new Size(674, 80);
            txtAppLocker.TabIndex = 2;
            txtAppLocker.Text = resources.GetString("txtAppLocker.Text");
            txtAppLocker.WordWrap = false;
            // 
            // tpPersonalization
            // 
            tpPersonalization.AutoScroll = true;
            tpPersonalization.BackColor = SystemColors.Control;
            tpPersonalization.Controls.Add(gbColors);
            tpPersonalization.Controls.Add(gbWallpaper);
            tpPersonalization.Controls.Add(gbLockScreen);
            tpPersonalization.Controls.Add(gbLockKeys);
            tpPersonalization.Controls.Add(gbStickyKeys);
            tpPersonalization.Location = new Point(4, 24);
            tpPersonalization.Name = "tpPersonalization";
            tpPersonalization.Padding = new Padding(3);
            tpPersonalization.Size = new Size(748, 312);
            tpPersonalization.TabIndex = 7;
            tpPersonalization.Text = "Personalization";
            // 
            // gbColors
            // 
            gbColors.Controls.Add(rbColorsDefault);
            gbColors.Controls.Add(rbColorsCustom);
            gbColors.Controls.Add(cmbColorSystem);
            gbColors.Controls.Add(cmbColorApps);
            gbColors.Controls.Add(txtColorAccent);
            gbColors.Controls.Add(chkColorStart);
            gbColors.Controls.Add(chkColorBorders);
            gbColors.Controls.Add(chkColorTransparency);
            gbColors.Location = new Point(10, 10);
            gbColors.Name = "gbColors";
            gbColors.Size = new Size(715, 180);
            gbColors.TabIndex = 0;
            gbColors.TabStop = false;
            gbColors.Text = "Colors";
            // 
            // rbColorsDefault
            // 
            rbColorsDefault.AutoSize = true;
            rbColorsDefault.Checked = true;
            rbColorsDefault.Location = new Point(15, 25);
            rbColorsDefault.Name = "rbColorsDefault";
            rbColorsDefault.Size = new Size(151, 19);
            rbColorsDefault.TabIndex = 0;
            rbColorsDefault.TabStop = true;
            rbColorsDefault.Text = "Use default color theme";
            rbColorsDefault.UseVisualStyleBackColor = true;
            // 
            // rbColorsCustom
            // 
            rbColorsCustom.AutoSize = true;
            rbColorsCustom.Location = new Point(15, 50);
            rbColorsCustom.Name = "rbColorsCustom";
            rbColorsCustom.Size = new Size(154, 19);
            rbColorsCustom.TabIndex = 1;
            rbColorsCustom.Text = "Use custom color theme";
            rbColorsCustom.UseVisualStyleBackColor = true;
            // 
            // cmbColorSystem
            // 
            cmbColorSystem.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbColorSystem.Enabled = false;
            cmbColorSystem.Items.AddRange(new object[] { "Dark", "Light" });
            cmbColorSystem.Location = new Point(35, 75);
            cmbColorSystem.Name = "cmbColorSystem";
            cmbColorSystem.Size = new Size(120, 23);
            cmbColorSystem.TabIndex = 2;
            // 
            // cmbColorApps
            // 
            cmbColorApps.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbColorApps.Enabled = false;
            cmbColorApps.Items.AddRange(new object[] { "Dark", "Light" });
            cmbColorApps.Location = new Point(165, 75);
            cmbColorApps.Name = "cmbColorApps";
            cmbColorApps.Size = new Size(120, 23);
            cmbColorApps.TabIndex = 3;
            // 
            // txtColorAccent
            // 
            txtColorAccent.BorderStyle = BorderStyle.FixedSingle;
            txtColorAccent.Enabled = false;
            txtColorAccent.Location = new Point(295, 75);
            txtColorAccent.Name = "txtColorAccent";
            txtColorAccent.Size = new Size(100, 23);
            txtColorAccent.TabIndex = 4;
            txtColorAccent.Text = "#0078D4";
            // 
            // chkColorStart
            // 
            chkColorStart.AutoSize = true;
            chkColorStart.Enabled = false;
            chkColorStart.Location = new Point(35, 105);
            chkColorStart.Name = "chkColorStart";
            chkColorStart.Size = new Size(244, 19);
            chkColorStart.TabIndex = 5;
            chkColorStart.Text = "Show accent color on Start menu/taskbar";
            chkColorStart.UseVisualStyleBackColor = true;
            // 
            // chkColorBorders
            // 
            chkColorBorders.AutoSize = true;
            chkColorBorders.Enabled = false;
            chkColorBorders.Location = new Point(35, 130);
            chkColorBorders.Name = "chkColorBorders";
            chkColorBorders.Size = new Size(278, 19);
            chkColorBorders.TabIndex = 6;
            chkColorBorders.Text = "Show accent color on title bars/window borders";
            chkColorBorders.UseVisualStyleBackColor = true;
            // 
            // chkColorTransparency
            // 
            chkColorTransparency.AutoSize = true;
            chkColorTransparency.Enabled = false;
            chkColorTransparency.Location = new Point(35, 155);
            chkColorTransparency.Name = "chkColorTransparency";
            chkColorTransparency.Size = new Size(245, 19);
            chkColorTransparency.TabIndex = 7;
            chkColorTransparency.Text = "Windows and surfaces appear translucent";
            chkColorTransparency.UseVisualStyleBackColor = true;
            // 
            // gbWallpaper
            // 
            gbWallpaper.Controls.Add(rbWallDefault);
            gbWallpaper.Controls.Add(rbWallSolid);
            gbWallpaper.Controls.Add(txtWallSolid);
            gbWallpaper.Controls.Add(rbWallScript);
            gbWallpaper.Controls.Add(txtWallScript);
            gbWallpaper.Location = new Point(10, 200);
            gbWallpaper.Name = "gbWallpaper";
            gbWallpaper.Size = new Size(715, 160);
            gbWallpaper.TabIndex = 1;
            gbWallpaper.TabStop = false;
            gbWallpaper.Text = "Desktop Wallpaper";
            // 
            // rbWallDefault
            // 
            rbWallDefault.AutoSize = true;
            rbWallDefault.Checked = true;
            rbWallDefault.Location = new Point(15, 25);
            rbWallDefault.Name = "rbWallDefault";
            rbWallDefault.Size = new Size(182, 19);
            rbWallDefault.TabIndex = 0;
            rbWallDefault.TabStop = true;
            rbWallDefault.Text = "Use default wallpaper settings";
            rbWallDefault.UseVisualStyleBackColor = true;
            // 
            // rbWallSolid
            // 
            rbWallSolid.AutoSize = true;
            rbWallSolid.Location = new Point(15, 50);
            rbWallSolid.Name = "rbWallSolid";
            rbWallSolid.Size = new Size(178, 19);
            rbWallSolid.TabIndex = 1;
            rbWallSolid.Text = "Use a solid color background";
            rbWallSolid.UseVisualStyleBackColor = true;
            // 
            // txtWallSolid
            // 
            txtWallSolid.BorderStyle = BorderStyle.FixedSingle;
            txtWallSolid.Enabled = false;
            txtWallSolid.Location = new Point(200, 49);
            txtWallSolid.Name = "txtWallSolid";
            txtWallSolid.Size = new Size(100, 23);
            txtWallSolid.TabIndex = 2;
            txtWallSolid.Text = "#008080";
            // 
            // rbWallScript
            // 
            rbWallScript.AutoSize = true;
            rbWallScript.Location = new Point(15, 75);
            rbWallScript.Name = "rbWallScript";
            rbWallScript.Size = new Size(262, 19);
            rbWallScript.TabIndex = 3;
            rbWallScript.Text = "Provide a PowerShell script to load an image:";
            rbWallScript.UseVisualStyleBackColor = true;
            // 
            // txtWallScript
            // 
            txtWallScript.BorderStyle = BorderStyle.FixedSingle;
            txtWallScript.Enabled = false;
            txtWallScript.Location = new Point(35, 95);
            txtWallScript.Multiline = true;
            txtWallScript.Name = "txtWallScript";
            txtWallScript.ScrollBars = ScrollBars.Both;
            txtWallScript.Size = new Size(674, 59);
            txtWallScript.TabIndex = 4;
            txtWallScript.Text = resources.GetString("txtWallScript.Text");
            txtWallScript.WordWrap = false;
            // 
            // gbLockScreen
            // 
            gbLockScreen.Controls.Add(rbLockDefault);
            gbLockScreen.Controls.Add(rbLockScript);
            gbLockScreen.Controls.Add(txtLockScript);
            gbLockScreen.Location = new Point(10, 370);
            gbLockScreen.Name = "gbLockScreen";
            gbLockScreen.Size = new Size(715, 130);
            gbLockScreen.TabIndex = 2;
            gbLockScreen.TabStop = false;
            gbLockScreen.Text = "Lock Screen Image";
            // 
            // rbLockDefault
            // 
            rbLockDefault.AutoSize = true;
            rbLockDefault.Checked = true;
            rbLockDefault.Location = new Point(15, 25);
            rbLockDefault.Name = "rbLockDefault";
            rbLockDefault.Size = new Size(182, 19);
            rbLockDefault.TabIndex = 0;
            rbLockDefault.TabStop = true;
            rbLockDefault.Text = "Use default lock screen image";
            rbLockDefault.UseVisualStyleBackColor = true;
            // 
            // rbLockScript
            // 
            rbLockScript.AutoSize = true;
            rbLockScript.Location = new Point(15, 50);
            rbLockScript.Name = "rbLockScript";
            rbLockScript.Size = new Size(262, 19);
            rbLockScript.TabIndex = 1;
            rbLockScript.Text = "Provide a PowerShell script to load an image:";
            rbLockScript.UseVisualStyleBackColor = true;
            // 
            // txtLockScript
            // 
            txtLockScript.BorderStyle = BorderStyle.FixedSingle;
            txtLockScript.Enabled = false;
            txtLockScript.Location = new Point(35, 70);
            txtLockScript.Multiline = true;
            txtLockScript.Name = "txtLockScript";
            txtLockScript.ScrollBars = ScrollBars.Both;
            txtLockScript.Size = new Size(674, 54);
            txtLockScript.TabIndex = 2;
            txtLockScript.Text = resources.GetString("txtLockScript.Text");
            txtLockScript.WordWrap = false;
            // 
            // gbLockKeys
            // 
            gbLockKeys.Controls.Add(rbLockKeysDefault);
            gbLockKeys.Controls.Add(rbLockKeysConfigure);
            gbLockKeys.Controls.Add(cmbCapsInitial);
            gbLockKeys.Controls.Add(cmbCapsBehavior);
            gbLockKeys.Controls.Add(cmbNumInitial);
            gbLockKeys.Controls.Add(cmbNumBehavior);
            gbLockKeys.Controls.Add(cmbScrollInitial);
            gbLockKeys.Controls.Add(cmbScrollBehavior);
            gbLockKeys.Location = new Point(10, 510);
            gbLockKeys.Name = "gbLockKeys";
            gbLockKeys.Size = new Size(715, 130);
            gbLockKeys.TabIndex = 3;
            gbLockKeys.TabStop = false;
            gbLockKeys.Text = "Lock Key Settings";
            // 
            // rbLockKeysDefault
            // 
            rbLockKeysDefault.AutoSize = true;
            rbLockKeysDefault.Checked = true;
            rbLockKeysDefault.Location = new Point(15, 25);
            rbLockKeysDefault.Name = "rbLockKeysDefault";
            rbLockKeysDefault.Size = new Size(219, 19);
            rbLockKeysDefault.TabIndex = 0;
            rbLockKeysDefault.TabStop = true;
            rbLockKeysDefault.Text = "Use default lock key states/behaviors";
            rbLockKeysDefault.UseVisualStyleBackColor = true;
            // 
            // rbLockKeysConfigure
            // 
            rbLockKeysConfigure.AutoSize = true;
            rbLockKeysConfigure.Location = new Point(15, 50);
            rbLockKeysConfigure.Name = "rbLockKeysConfigure";
            rbLockKeysConfigure.Size = new Size(253, 19);
            rbLockKeysConfigure.TabIndex = 1;
            rbLockKeysConfigure.Text = "Configure initial state and behavior of keys:";
            rbLockKeysConfigure.UseVisualStyleBackColor = true;
            // 
            // cmbCapsInitial
            // 
            cmbCapsInitial.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCapsInitial.Enabled = false;
            cmbCapsInitial.Items.AddRange(new object[] { "Off", "On" });
            cmbCapsInitial.Location = new Point(35, 75);
            cmbCapsInitial.Name = "cmbCapsInitial";
            cmbCapsInitial.Size = new Size(80, 23);
            cmbCapsInitial.TabIndex = 2;
            // 
            // cmbCapsBehavior
            // 
            cmbCapsBehavior.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCapsBehavior.Enabled = false;
            cmbCapsBehavior.Items.AddRange(new object[] { "Toggle state", "Ignore keystroke" });
            cmbCapsBehavior.Location = new Point(120, 75);
            cmbCapsBehavior.Name = "cmbCapsBehavior";
            cmbCapsBehavior.Size = new Size(120, 23);
            cmbCapsBehavior.TabIndex = 3;
            // 
            // cmbNumInitial
            // 
            cmbNumInitial.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNumInitial.Enabled = false;
            cmbNumInitial.Items.AddRange(new object[] { "Off", "On" });
            cmbNumInitial.Location = new Point(250, 75);
            cmbNumInitial.Name = "cmbNumInitial";
            cmbNumInitial.Size = new Size(80, 23);
            cmbNumInitial.TabIndex = 4;
            // 
            // cmbNumBehavior
            // 
            cmbNumBehavior.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbNumBehavior.Enabled = false;
            cmbNumBehavior.Items.AddRange(new object[] { "Toggle state", "Ignore keystroke" });
            cmbNumBehavior.Location = new Point(335, 75);
            cmbNumBehavior.Name = "cmbNumBehavior";
            cmbNumBehavior.Size = new Size(120, 23);
            cmbNumBehavior.TabIndex = 5;
            // 
            // cmbScrollInitial
            // 
            cmbScrollInitial.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbScrollInitial.Enabled = false;
            cmbScrollInitial.Items.AddRange(new object[] { "Off", "On" });
            cmbScrollInitial.Location = new Point(465, 75);
            cmbScrollInitial.Name = "cmbScrollInitial";
            cmbScrollInitial.Size = new Size(80, 23);
            cmbScrollInitial.TabIndex = 6;
            // 
            // cmbScrollBehavior
            // 
            cmbScrollBehavior.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbScrollBehavior.Enabled = false;
            cmbScrollBehavior.Items.AddRange(new object[] { "Toggle state", "Ignore keystroke" });
            cmbScrollBehavior.Location = new Point(550, 75);
            cmbScrollBehavior.Name = "cmbScrollBehavior";
            cmbScrollBehavior.Size = new Size(120, 23);
            cmbScrollBehavior.TabIndex = 7;
            // 
            // gbStickyKeys
            // 
            gbStickyKeys.Controls.Add(rbStickyDefault);
            gbStickyKeys.Controls.Add(rbStickyDisabled);
            gbStickyKeys.Controls.Add(rbStickyCustom);
            gbStickyKeys.Controls.Add(chkSticky1);
            gbStickyKeys.Controls.Add(chkSticky2);
            gbStickyKeys.Controls.Add(chkSticky3);
            gbStickyKeys.Controls.Add(chkSticky4);
            gbStickyKeys.Controls.Add(chkSticky5);
            gbStickyKeys.Controls.Add(chkSticky6);
            gbStickyKeys.Location = new Point(10, 650);
            gbStickyKeys.Name = "gbStickyKeys";
            gbStickyKeys.Size = new Size(715, 180);
            gbStickyKeys.TabIndex = 4;
            gbStickyKeys.TabStop = false;
            gbStickyKeys.Text = "Sticky Keys";
            // 
            // rbStickyDefault
            // 
            rbStickyDefault.AutoSize = true;
            rbStickyDefault.Checked = true;
            rbStickyDefault.Location = new Point(15, 25);
            rbStickyDefault.Name = "rbStickyDefault";
            rbStickyDefault.Size = new Size(188, 19);
            rbStickyDefault.TabIndex = 0;
            rbStickyDefault.TabStop = true;
            rbStickyDefault.Text = "Use default Sticky keys settings";
            rbStickyDefault.UseVisualStyleBackColor = true;
            // 
            // rbStickyDisabled
            // 
            rbStickyDisabled.AutoSize = true;
            rbStickyDisabled.Location = new Point(15, 50);
            rbStickyDisabled.Name = "rbStickyDisabled";
            rbStickyDisabled.Size = new Size(180, 19);
            rbStickyDisabled.TabIndex = 1;
            rbStickyDisabled.Text = "Disable Sticky keys altogether";
            rbStickyDisabled.UseVisualStyleBackColor = true;
            // 
            // rbStickyCustom
            // 
            rbStickyCustom.AutoSize = true;
            rbStickyCustom.Location = new Point(15, 75);
            rbStickyCustom.Name = "rbStickyCustom";
            rbStickyCustom.Size = new Size(196, 19);
            rbStickyCustom.TabIndex = 2;
            rbStickyCustom.Text = "Configure Sticky keys as follows:";
            rbStickyCustom.UseVisualStyleBackColor = true;
            // 
            // chkSticky1
            // 
            chkSticky1.AutoSize = true;
            chkSticky1.Enabled = false;
            chkSticky1.Location = new Point(35, 100);
            chkSticky1.Name = "chkSticky1";
            chkSticky1.Size = new Size(257, 19);
            chkSticky1.TabIndex = 3;
            chkSticky1.Text = "Press Shift 5 times to turn Sticky keys on/off";
            chkSticky1.UseVisualStyleBackColor = true;
            // 
            // chkSticky2
            // 
            chkSticky2.AutoSize = true;
            chkSticky2.Enabled = false;
            chkSticky2.Location = new Point(35, 125);
            chkSticky2.Name = "chkSticky2";
            chkSticky2.Size = new Size(264, 19);
            chkSticky2.TabIndex = 4;
            chkSticky2.Text = "Play siren sound when turned on/off via Shift";
            chkSticky2.UseVisualStyleBackColor = true;
            // 
            // chkSticky3
            // 
            chkSticky3.AutoSize = true;
            chkSticky3.Enabled = false;
            chkSticky3.Location = new Point(35, 150);
            chkSticky3.Name = "chkSticky3";
            chkSticky3.Size = new Size(219, 19);
            chkSticky3.TabIndex = 5;
            chkSticky3.Text = "Show the Sticky keys icon on taskbar";
            chkSticky3.UseVisualStyleBackColor = true;
            // 
            // chkSticky4
            // 
            chkSticky4.AutoSize = true;
            chkSticky4.Enabled = false;
            chkSticky4.Location = new Point(350, 100);
            chkSticky4.Name = "chkSticky4";
            chkSticky4.Size = new Size(251, 19);
            chkSticky4.TabIndex = 6;
            chkSticky4.Text = "Play sound when shortcut keys are pressed";
            chkSticky4.UseVisualStyleBackColor = true;
            // 
            // chkSticky5
            // 
            chkSticky5.AutoSize = true;
            chkSticky5.Enabled = false;
            chkSticky5.Location = new Point(350, 125);
            chkSticky5.Name = "chkSticky5";
            chkSticky5.Size = new Size(275, 19);
            chkSticky5.TabIndex = 7;
            chkSticky5.Text = "Lock shortcut keys when pressed twice in a row";
            chkSticky5.UseVisualStyleBackColor = true;
            // 
            // chkSticky6
            // 
            chkSticky6.AutoSize = true;
            chkSticky6.Enabled = false;
            chkSticky6.Location = new Point(350, 150);
            chkSticky6.Name = "chkSticky6";
            chkSticky6.Size = new Size(254, 19);
            chkSticky6.TabIndex = 8;
            chkSticky6.Text = "Turn off when two keys are pressed at once";
            chkSticky6.UseVisualStyleBackColor = true;
            // 
            // tpScripts
            // 
            tpScripts.AutoScroll = true;
            tpScripts.BackColor = SystemColors.Control;
            tpScripts.Controls.Add(gbScriptsSystem);
            tpScripts.Controls.Add(gbScriptsDefaultUser);
            tpScripts.Controls.Add(gbScriptsFirstLogon);
            tpScripts.Controls.Add(gbScriptsUserOnce);
            tpScripts.Controls.Add(chkRestartExplorer);
            tpScripts.Location = new Point(4, 24);
            tpScripts.Name = "tpScripts";
            tpScripts.Padding = new Padding(3);
            tpScripts.Size = new Size(748, 312);
            tpScripts.TabIndex = 8;
            tpScripts.Text = "Custom Scripts";
            // 
            // gbScriptsSystem
            // 
            gbScriptsSystem.Controls.Add(txtSys0);
            gbScriptsSystem.Controls.Add(cmbSys0);
            gbScriptsSystem.Controls.Add(txtSys1);
            gbScriptsSystem.Controls.Add(cmbSys1);
            gbScriptsSystem.Controls.Add(txtSys2);
            gbScriptsSystem.Controls.Add(cmbSys2);
            gbScriptsSystem.Controls.Add(txtSys3);
            gbScriptsSystem.Controls.Add(cmbSys3);
            gbScriptsSystem.Location = new Point(10, 10);
            gbScriptsSystem.Name = "gbScriptsSystem";
            gbScriptsSystem.Size = new Size(715, 454);
            gbScriptsSystem.TabIndex = 0;
            gbScriptsSystem.TabStop = false;
            gbScriptsSystem.Text = "System Scripts (Run before user accounts are created)";
            // 
            // txtSys0
            // 
            txtSys0.BorderStyle = BorderStyle.FixedSingle;
            txtSys0.Location = new Point(15, 343);
            txtSys0.Multiline = true;
            txtSys0.Name = "txtSys0";
            txtSys0.ScrollBars = ScrollBars.Both;
            txtSys0.Size = new Size(580, 100);
            txtSys0.TabIndex = 0;
            txtSys0.WordWrap = false;
            // 
            // cmbSys0
            // 
            cmbSys0.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSys0.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbSys0.Location = new Point(605, 24);
            cmbSys0.Name = "cmbSys0";
            cmbSys0.Size = new Size(80, 23);
            cmbSys0.TabIndex = 1;
            // 
            // txtSys1
            // 
            txtSys1.BorderStyle = BorderStyle.FixedSingle;
            txtSys1.Location = new Point(15, 25);
            txtSys1.Multiline = true;
            txtSys1.Name = "txtSys1";
            txtSys1.ScrollBars = ScrollBars.Both;
            txtSys1.Size = new Size(580, 100);
            txtSys1.TabIndex = 2;
            txtSys1.WordWrap = false;
            // 
            // cmbSys1
            // 
            cmbSys1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSys1.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbSys1.Location = new Point(605, 130);
            cmbSys1.Name = "cmbSys1";
            cmbSys1.Size = new Size(80, 23);
            cmbSys1.TabIndex = 3;
            // 
            // txtSys2
            // 
            txtSys2.BorderStyle = BorderStyle.FixedSingle;
            txtSys2.Location = new Point(15, 131);
            txtSys2.Multiline = true;
            txtSys2.Name = "txtSys2";
            txtSys2.ScrollBars = ScrollBars.Both;
            txtSys2.Size = new Size(580, 100);
            txtSys2.TabIndex = 4;
            txtSys2.WordWrap = false;
            // 
            // cmbSys2
            // 
            cmbSys2.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSys2.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbSys2.Location = new Point(605, 237);
            cmbSys2.Name = "cmbSys2";
            cmbSys2.Size = new Size(80, 23);
            cmbSys2.TabIndex = 5;
            // 
            // txtSys3
            // 
            txtSys3.BorderStyle = BorderStyle.FixedSingle;
            txtSys3.Location = new Point(15, 237);
            txtSys3.Multiline = true;
            txtSys3.Name = "txtSys3";
            txtSys3.ScrollBars = ScrollBars.Both;
            txtSys3.Size = new Size(580, 100);
            txtSys3.TabIndex = 6;
            txtSys3.WordWrap = false;
            // 
            // cmbSys3
            // 
            cmbSys3.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSys3.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbSys3.Location = new Point(605, 343);
            cmbSys3.Name = "cmbSys3";
            cmbSys3.Size = new Size(80, 23);
            cmbSys3.TabIndex = 7;
            // 
            // gbScriptsDefaultUser
            // 
            gbScriptsDefaultUser.Controls.Add(txtDu0);
            gbScriptsDefaultUser.Controls.Add(cmbDu0);
            gbScriptsDefaultUser.Controls.Add(txtDu1);
            gbScriptsDefaultUser.Controls.Add(cmbDu1);
            gbScriptsDefaultUser.Controls.Add(txtDu2);
            gbScriptsDefaultUser.Controls.Add(cmbDu2);
            gbScriptsDefaultUser.Location = new Point(10, 470);
            gbScriptsDefaultUser.Name = "gbScriptsDefaultUser";
            gbScriptsDefaultUser.Size = new Size(715, 345);
            gbScriptsDefaultUser.TabIndex = 1;
            gbScriptsDefaultUser.TabStop = false;
            gbScriptsDefaultUser.Text = "DefaultUser Scripts (Modify default user registry hive)";
            // 
            // txtDu0
            // 
            txtDu0.BorderStyle = BorderStyle.FixedSingle;
            txtDu0.Location = new Point(15, 25);
            txtDu0.Multiline = true;
            txtDu0.Name = "txtDu0";
            txtDu0.ScrollBars = ScrollBars.Both;
            txtDu0.Size = new Size(580, 100);
            txtDu0.TabIndex = 0;
            txtDu0.WordWrap = false;
            // 
            // cmbDu0
            // 
            cmbDu0.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDu0.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg" });
            cmbDu0.Location = new Point(605, 25);
            cmbDu0.Name = "cmbDu0";
            cmbDu0.Size = new Size(80, 23);
            cmbDu0.TabIndex = 1;
            // 
            // txtDu1
            // 
            txtDu1.BorderStyle = BorderStyle.FixedSingle;
            txtDu1.Location = new Point(15, 131);
            txtDu1.Multiline = true;
            txtDu1.Name = "txtDu1";
            txtDu1.ScrollBars = ScrollBars.Both;
            txtDu1.Size = new Size(580, 100);
            txtDu1.TabIndex = 2;
            txtDu1.WordWrap = false;
            // 
            // cmbDu1
            // 
            cmbDu1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDu1.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg" });
            cmbDu1.Location = new Point(605, 131);
            cmbDu1.Name = "cmbDu1";
            cmbDu1.Size = new Size(80, 23);
            cmbDu1.TabIndex = 3;
            // 
            // txtDu2
            // 
            txtDu2.BorderStyle = BorderStyle.FixedSingle;
            txtDu2.Location = new Point(15, 237);
            txtDu2.Multiline = true;
            txtDu2.Name = "txtDu2";
            txtDu2.ScrollBars = ScrollBars.Both;
            txtDu2.Size = new Size(580, 100);
            txtDu2.TabIndex = 4;
            txtDu2.WordWrap = false;
            // 
            // cmbDu2
            // 
            cmbDu2.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDu2.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg" });
            cmbDu2.Location = new Point(605, 237);
            cmbDu2.Name = "cmbDu2";
            cmbDu2.Size = new Size(80, 23);
            cmbDu2.TabIndex = 5;
            // 
            // gbScriptsFirstLogon
            // 
            gbScriptsFirstLogon.Controls.Add(txtFl0);
            gbScriptsFirstLogon.Controls.Add(cmbFl0);
            gbScriptsFirstLogon.Controls.Add(txtFl1);
            gbScriptsFirstLogon.Controls.Add(cmbFl1);
            gbScriptsFirstLogon.Controls.Add(txtFl2);
            gbScriptsFirstLogon.Controls.Add(cmbFl2);
            gbScriptsFirstLogon.Controls.Add(txtFl3);
            gbScriptsFirstLogon.Controls.Add(cmbFl3);
            gbScriptsFirstLogon.Location = new Point(10, 821);
            gbScriptsFirstLogon.Name = "gbScriptsFirstLogon";
            gbScriptsFirstLogon.Size = new Size(715, 460);
            gbScriptsFirstLogon.TabIndex = 2;
            gbScriptsFirstLogon.TabStop = false;
            gbScriptsFirstLogon.Text = "FirstLogon Scripts (Run when first user logs on)";
            // 
            // txtFl0
            // 
            txtFl0.BorderStyle = BorderStyle.FixedSingle;
            txtFl0.Location = new Point(15, 25);
            txtFl0.Multiline = true;
            txtFl0.Name = "txtFl0";
            txtFl0.ScrollBars = ScrollBars.Both;
            txtFl0.Size = new Size(580, 100);
            txtFl0.TabIndex = 0;
            txtFl0.WordWrap = false;
            // 
            // cmbFl0
            // 
            cmbFl0.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFl0.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbFl0.Location = new Point(605, 25);
            cmbFl0.Name = "cmbFl0";
            cmbFl0.Size = new Size(80, 23);
            cmbFl0.TabIndex = 1;
            // 
            // txtFl1
            // 
            txtFl1.BorderStyle = BorderStyle.FixedSingle;
            txtFl1.Location = new Point(15, 140);
            txtFl1.Multiline = true;
            txtFl1.Name = "txtFl1";
            txtFl1.ScrollBars = ScrollBars.Both;
            txtFl1.Size = new Size(580, 100);
            txtFl1.TabIndex = 2;
            txtFl1.WordWrap = false;
            // 
            // cmbFl1
            // 
            cmbFl1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFl1.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbFl1.Location = new Point(605, 140);
            cmbFl1.Name = "cmbFl1";
            cmbFl1.Size = new Size(80, 23);
            cmbFl1.TabIndex = 3;
            // 
            // txtFl2
            // 
            txtFl2.BorderStyle = BorderStyle.FixedSingle;
            txtFl2.Location = new Point(15, 246);
            txtFl2.Multiline = true;
            txtFl2.Name = "txtFl2";
            txtFl2.ScrollBars = ScrollBars.Both;
            txtFl2.Size = new Size(580, 100);
            txtFl2.TabIndex = 4;
            txtFl2.WordWrap = false;
            // 
            // cmbFl2
            // 
            cmbFl2.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFl2.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbFl2.Location = new Point(605, 246);
            cmbFl2.Name = "cmbFl2";
            cmbFl2.Size = new Size(80, 23);
            cmbFl2.TabIndex = 5;
            // 
            // txtFl3
            // 
            txtFl3.BorderStyle = BorderStyle.FixedSingle;
            txtFl3.Location = new Point(15, 352);
            txtFl3.Multiline = true;
            txtFl3.Name = "txtFl3";
            txtFl3.ScrollBars = ScrollBars.Both;
            txtFl3.Size = new Size(580, 100);
            txtFl3.TabIndex = 6;
            txtFl3.WordWrap = false;
            // 
            // cmbFl3
            // 
            cmbFl3.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFl3.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbFl3.Location = new Point(605, 352);
            cmbFl3.Name = "cmbFl3";
            cmbFl3.Size = new Size(80, 23);
            cmbFl3.TabIndex = 7;
            // 
            // gbScriptsUserOnce
            // 
            gbScriptsUserOnce.Controls.Add(txtUo0);
            gbScriptsUserOnce.Controls.Add(cmbUo0);
            gbScriptsUserOnce.Controls.Add(txtUo1);
            gbScriptsUserOnce.Controls.Add(cmbUo1);
            gbScriptsUserOnce.Controls.Add(txtUo2);
            gbScriptsUserOnce.Controls.Add(cmbUo2);
            gbScriptsUserOnce.Controls.Add(txtUo3);
            gbScriptsUserOnce.Controls.Add(cmbUo3);
            gbScriptsUserOnce.Location = new Point(10, 1290);
            gbScriptsUserOnce.Name = "gbScriptsUserOnce";
            gbScriptsUserOnce.Size = new Size(715, 450);
            gbScriptsUserOnce.TabIndex = 3;
            gbScriptsUserOnce.TabStop = false;
            gbScriptsUserOnce.Text = "UserOnce Scripts (Run whenever a user logs on for the first time)";
            // 
            // txtUo0
            // 
            txtUo0.BorderStyle = BorderStyle.FixedSingle;
            txtUo0.Location = new Point(15, 25);
            txtUo0.Multiline = true;
            txtUo0.Name = "txtUo0";
            txtUo0.ScrollBars = ScrollBars.Both;
            txtUo0.Size = new Size(580, 100);
            txtUo0.TabIndex = 0;
            txtUo0.WordWrap = false;
            // 
            // cmbUo0
            // 
            cmbUo0.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUo0.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbUo0.Location = new Point(605, 25);
            cmbUo0.Name = "cmbUo0";
            cmbUo0.Size = new Size(80, 23);
            cmbUo0.TabIndex = 1;
            // 
            // txtUo1
            // 
            txtUo1.BorderStyle = BorderStyle.FixedSingle;
            txtUo1.Location = new Point(15, 131);
            txtUo1.Multiline = true;
            txtUo1.Name = "txtUo1";
            txtUo1.ScrollBars = ScrollBars.Both;
            txtUo1.Size = new Size(580, 100);
            txtUo1.TabIndex = 2;
            txtUo1.WordWrap = false;
            // 
            // cmbUo1
            // 
            cmbUo1.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUo1.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbUo1.Location = new Point(605, 131);
            cmbUo1.Name = "cmbUo1";
            cmbUo1.Size = new Size(80, 23);
            cmbUo1.TabIndex = 3;
            // 
            // txtUo2
            // 
            txtUo2.BorderStyle = BorderStyle.FixedSingle;
            txtUo2.Location = new Point(15, 237);
            txtUo2.Multiline = true;
            txtUo2.Name = "txtUo2";
            txtUo2.ScrollBars = ScrollBars.Both;
            txtUo2.Size = new Size(580, 100);
            txtUo2.TabIndex = 4;
            txtUo2.WordWrap = false;
            // 
            // cmbUo2
            // 
            cmbUo2.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUo2.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbUo2.Location = new Point(605, 237);
            cmbUo2.Name = "cmbUo2";
            cmbUo2.Size = new Size(80, 23);
            cmbUo2.TabIndex = 5;
            // 
            // txtUo3
            // 
            txtUo3.BorderStyle = BorderStyle.FixedSingle;
            txtUo3.Location = new Point(15, 343);
            txtUo3.Multiline = true;
            txtUo3.Name = "txtUo3";
            txtUo3.ScrollBars = ScrollBars.Both;
            txtUo3.Size = new Size(580, 100);
            txtUo3.TabIndex = 6;
            txtUo3.WordWrap = false;
            // 
            // cmbUo3
            // 
            cmbUo3.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUo3.Items.AddRange(new object[] { "Cmd", "Ps1", "Reg", "Vbs", "Js" });
            cmbUo3.Location = new Point(605, 343);
            cmbUo3.Name = "cmbUo3";
            cmbUo3.Size = new Size(80, 23);
            cmbUo3.TabIndex = 7;
            // 
            // chkRestartExplorer
            // 
            chkRestartExplorer.AutoSize = true;
            chkRestartExplorer.Location = new Point(10, 1750);
            chkRestartExplorer.Name = "chkRestartExplorer";
            chkRestartExplorer.Size = new Size(241, 19);
            chkRestartExplorer.TabIndex = 4;
            chkRestartExplorer.Text = "Restart File Explorer after scripts have run";
            chkRestartExplorer.UseVisualStyleBackColor = true;
            // 
            // pnlTopBar
            // 
            pnlTopBar.Controls.Add(btnExportXml);
            pnlTopBar.Controls.Add(btnLoadXml);
            pnlTopBar.Dock = DockStyle.Top;
            pnlTopBar.Location = new Point(0, 0);
            pnlTopBar.Name = "pnlTopBar";
            pnlTopBar.Size = new Size(756, 40);
            pnlTopBar.TabIndex = 1;
            // 
            // btnExportXml
            // 
            btnExportXml.Location = new Point(166, 5);
            btnExportXml.Name = "btnExportXml";
            btnExportXml.Size = new Size(150, 30);
            btnExportXml.TabIndex = 1;
            btnExportXml.Text = "Export Generated XML";
            btnExportXml.UseVisualStyleBackColor = true;
            btnExportXml.Click += btnExportXml_Click;
            // 
            // btnLoadXml
            // 
            btnLoadXml.Location = new Point(10, 5);
            btnLoadXml.Name = "btnLoadXml";
            btnLoadXml.Size = new Size(150, 30);
            btnLoadXml.TabIndex = 0;
            btnLoadXml.Text = "Load Existing XML";
            btnLoadXml.UseVisualStyleBackColor = true;
            btnLoadXml.Click += btnLoadXml_Click;
            // 
            // UnattendSettingsControl
            // 
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tcMain);
            Controls.Add(pnlTopBar);
            Name = "UnattendSettingsControl";
            Size = new Size(756, 380);
            DragDrop += UnattendSettingsControl_DragDrop;
            DragEnter += UnattendSettingsControl_DragEnter;
            tcMain.ResumeLayout(false);
            tpGeneral.ResumeLayout(false);
            gbRegional.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            gbComputerName.ResumeLayout(false);
            gbComputerName.PerformLayout();
            gbTimeZone.ResumeLayout(false);
            gbTimeZone.PerformLayout();
            gbCompactOS.ResumeLayout(false);
            gbCompactOS.PerformLayout();
            gbExpress.ResumeLayout(false);
            gbExpress.PerformLayout();
            tpAccounts.ResumeLayout(false);
            gbAccounts.ResumeLayout(false);
            gbAccounts.PerformLayout();
            pnlAccGrid.ResumeLayout(false);
            pnlAccGrid.PerformLayout();
            gbFirstLogon.ResumeLayout(false);
            gbFirstLogon.PerformLayout();
            gbPassExp.ResumeLayout(false);
            gbPassExp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numPassDays).EndInit();
            gbLockout.ResumeLayout(false);
            gbLockout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numLockThresh).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLockWindow).EndInit();
            ((System.ComponentModel.ISupportInitialize)numLockDur).EndInit();
            tpSystemTweaks.ResumeLayout(false);
            gbSystemTweaks.ResumeLayout(false);
            gbSystemTweaks.PerformLayout();
            tpExplorer.ResumeLayout(false);
            gbExplorer.ResumeLayout(false);
            gbExplorer.PerformLayout();
            gbDesktopIcons.ResumeLayout(false);
            gbDesktopIcons.PerformLayout();
            pnlDesktopIcons.ResumeLayout(false);
            pnlDesktopIcons.PerformLayout();
            gbStartFolders.ResumeLayout(false);
            gbStartFolders.PerformLayout();
            pnlStartFolders.ResumeLayout(false);
            pnlStartFolders.PerformLayout();
            tpVisualsTaskbar.ResumeLayout(false);
            gbVisualEffects.ResumeLayout(false);
            gbVisualEffects.PerformLayout();
            pnlCustomEffects.ResumeLayout(false);
            pnlCustomEffects.PerformLayout();
            gbTaskbarSearch.ResumeLayout(false);
            gbTaskbarSearch.PerformLayout();
            gbTaskbarIcons.ResumeLayout(false);
            gbTaskbarIcons.PerformLayout();
            gbStartMenu.ResumeLayout(false);
            gbStartMenu.PerformLayout();
            gbOtherTaskbar.ResumeLayout(false);
            gbOtherTaskbar.PerformLayout();
            tpDeployment.ResumeLayout(false);
            gbPartitioning.ResumeLayout(false);
            gbPartitioning.PerformLayout();
            pnlPartUnattended.ResumeLayout(false);
            pnlPartUnattended.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numEspSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numRecSize).EndInit();
            pnlPartCustom.ResumeLayout(false);
            pnlPartCustom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numInstallDisk).EndInit();
            ((System.ComponentModel.ISupportInitialize)numInstallPartition).EndInit();
            gbEdition.ResumeLayout(false);
            gbEdition.PerformLayout();
            gbImage.ResumeLayout(false);
            gbImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numImgIndex).EndInit();
            gbWinPE.ResumeLayout(false);
            gbWinPE.PerformLayout();
            gbWiFi.ResumeLayout(false);
            gbWiFi.PerformLayout();
            gbVM.ResumeLayout(false);
            gbVM.PerformLayout();
            tpSecurity.ResumeLayout(false);
            gbWdac.ResumeLayout(false);
            gbWdac.PerformLayout();
            pnlWdac.ResumeLayout(false);
            pnlWdac.PerformLayout();
            gbAppLocker.ResumeLayout(false);
            gbAppLocker.PerformLayout();
            tpPersonalization.ResumeLayout(false);
            gbColors.ResumeLayout(false);
            gbColors.PerformLayout();
            gbWallpaper.ResumeLayout(false);
            gbWallpaper.PerformLayout();
            gbLockScreen.ResumeLayout(false);
            gbLockScreen.PerformLayout();
            gbLockKeys.ResumeLayout(false);
            gbLockKeys.PerformLayout();
            gbStickyKeys.ResumeLayout(false);
            gbStickyKeys.PerformLayout();
            tpScripts.ResumeLayout(false);
            tpScripts.PerformLayout();
            gbScriptsSystem.ResumeLayout(false);
            gbScriptsSystem.PerformLayout();
            gbScriptsDefaultUser.ResumeLayout(false);
            gbScriptsDefaultUser.PerformLayout();
            gbScriptsFirstLogon.ResumeLayout(false);
            gbScriptsFirstLogon.PerformLayout();
            gbScriptsUserOnce.ResumeLayout(false);
            gbScriptsUserOnce.PerformLayout();
            pnlTopBar.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.TabControl tcMain;
        private System.Windows.Forms.TabPage tpGeneral;
        private System.Windows.Forms.GroupBox gbRegional;
        private System.Windows.Forms.Label lblDisplayLang;
        private System.Windows.Forms.ComboBox cmbDisplayLang;
        private System.Windows.Forms.CheckBox chkLang1;
        private System.Windows.Forms.ComboBox cmbLocale1;
        private System.Windows.Forms.ComboBox cmbKeyboard1;
        private System.Windows.Forms.CheckBox chkLang2;
        private System.Windows.Forms.ComboBox cmbLocale2;
        private System.Windows.Forms.ComboBox cmbKeyboard2;
        private System.Windows.Forms.CheckBox chkLang3;
        private System.Windows.Forms.ComboBox cmbLocale3;
        private System.Windows.Forms.ComboBox cmbKeyboard3;
        private System.Windows.Forms.Label lblGeoLoc;
        private System.Windows.Forms.ComboBox cmbGeoLoc;
        private System.Windows.Forms.RadioButton rbLangUnattended;
        private System.Windows.Forms.RadioButton rbLangInteractive;
        private System.Windows.Forms.GroupBox gbComputerName;
        private System.Windows.Forms.RadioButton rbCompRandom;
        private System.Windows.Forms.RadioButton rbCompCustom;
        private System.Windows.Forms.TextBox txtCompCustom;
        private System.Windows.Forms.RadioButton rbCompScript;
        private System.Windows.Forms.TextBox txtCompScript;
        private System.Windows.Forms.GroupBox gbTimeZone;
        private System.Windows.Forms.RadioButton rbTimeImplicit;
        private System.Windows.Forms.RadioButton rbTimeExplicit;
        private System.Windows.Forms.ComboBox cmbTimeZone;
        private System.Windows.Forms.GroupBox gbCompactOS;
        private System.Windows.Forms.RadioButton rbCompactDefault;
        private System.Windows.Forms.RadioButton rbCompactAlways;
        private System.Windows.Forms.RadioButton rbCompactNever;
        private System.Windows.Forms.GroupBox gbExpress;
        private System.Windows.Forms.RadioButton rbExpressDisable;
        private System.Windows.Forms.RadioButton rbExpressEnable;
        private System.Windows.Forms.RadioButton rbExpressInteractive;
        private System.Windows.Forms.TabPage tpAccounts;
        private System.Windows.Forms.GroupBox gbAccounts;
        private System.Windows.Forms.RadioButton rbAccUnattended;
        private System.Windows.Forms.Panel pnlAccGrid;
        private System.Windows.Forms.Label lblGridName;
        private System.Windows.Forms.Label lblGridDisp;
        private System.Windows.Forms.Label lblGridPass;
        private System.Windows.Forms.Label lblGridGroup;
        private System.Windows.Forms.TextBox txtAccName0;
        private System.Windows.Forms.TextBox txtAccDisp0;
        private System.Windows.Forms.TextBox txtAccPass0;
        private System.Windows.Forms.ComboBox cmbAccGroup0;
        private System.Windows.Forms.TextBox txtAccName1;
        private System.Windows.Forms.TextBox txtAccDisp1;
        private System.Windows.Forms.TextBox txtAccPass1;
        private System.Windows.Forms.ComboBox cmbAccGroup1;
        private System.Windows.Forms.TextBox txtAccName2;
        private System.Windows.Forms.TextBox txtAccDisp2;
        private System.Windows.Forms.TextBox txtAccPass2;
        private System.Windows.Forms.ComboBox cmbAccGroup2;
        private System.Windows.Forms.TextBox txtAccName3;
        private System.Windows.Forms.TextBox txtAccDisp3;
        private System.Windows.Forms.TextBox txtAccPass3;
        private System.Windows.Forms.ComboBox cmbAccGroup3;
        private System.Windows.Forms.TextBox txtAccName4;
        private System.Windows.Forms.TextBox txtAccDisp4;
        private System.Windows.Forms.TextBox txtAccPass4;
        private System.Windows.Forms.ComboBox cmbAccGroup4;
        private System.Windows.Forms.RadioButton rbAccInteractive;
        private System.Windows.Forms.RadioButton rbAccInteractiveLocal;
        private System.Windows.Forms.GroupBox gbFirstLogon;
        private System.Windows.Forms.RadioButton rbLogonOwn;
        private System.Windows.Forms.RadioButton rbLogonBuiltin;
        private System.Windows.Forms.TextBox txtLogonBuiltinPass;
        private System.Windows.Forms.RadioButton rbLogonNone;
        private System.Windows.Forms.CheckBox chkObscure;
        private System.Windows.Forms.GroupBox gbPassExp;
        private System.Windows.Forms.RadioButton rbPassUnlimited;
        private System.Windows.Forms.RadioButton rbPassDefault;
        private System.Windows.Forms.RadioButton rbPassCustom;
        private System.Windows.Forms.NumericUpDown numPassDays;
        private System.Windows.Forms.GroupBox gbLockout;
        private System.Windows.Forms.RadioButton rbLockoutDefault;
        private System.Windows.Forms.RadioButton rbLockoutDisable;
        private System.Windows.Forms.RadioButton rbLockoutCustom;
        private System.Windows.Forms.Label lblLockThresh;
        private System.Windows.Forms.NumericUpDown numLockThresh;
        private System.Windows.Forms.Label lblLockWindow;
        private System.Windows.Forms.NumericUpDown numLockWindow;
        private System.Windows.Forms.Label lblLockDur;
        private System.Windows.Forms.NumericUpDown numLockDur;

        private System.Windows.Forms.TabPage tpSystemTweaks;
        private System.Windows.Forms.GroupBox gbSystemTweaks;
        private System.Windows.Forms.CheckBox chkDisableDefender;
        private System.Windows.Forms.CheckBox chkDisableWindowsUpdate;
        private System.Windows.Forms.CheckBox chkDisableUac;
        private System.Windows.Forms.CheckBox chkDisableSac;
        private System.Windows.Forms.CheckBox chkDisableSmartScreen;
        private System.Windows.Forms.CheckBox chkDisableFastStartup;
        private System.Windows.Forms.CheckBox chkDisableSystemRestore;
        private System.Windows.Forms.CheckBox chkEnableLongPaths;
        private System.Windows.Forms.CheckBox chkEnableRemoteDesktop;
        private System.Windows.Forms.CheckBox chkHardenAcls;
        private System.Windows.Forms.CheckBox chkDeleteJunctions;
        private System.Windows.Forms.CheckBox chkAllowPowerShell;
        private System.Windows.Forms.CheckBox chkDisableLastAccess;
        private System.Windows.Forms.CheckBox chkPreventAutoReboot;
        private System.Windows.Forms.CheckBox chkTurnOffSystemSounds;
        private System.Windows.Forms.CheckBox chkDisableAppSuggestions;
        private System.Windows.Forms.CheckBox chkPreventDeviceEncryption;
        private System.Windows.Forms.CheckBox chkHideEdgeFre;
        private System.Windows.Forms.CheckBox chkDisableEdgeStartupBoost;
        private System.Windows.Forms.CheckBox chkMakeEdgeUninstallable;
        private System.Windows.Forms.CheckBox chkDisablePointerPrecision;
        private System.Windows.Forms.CheckBox chkDisableCoreIsolation;
        private System.Windows.Forms.CheckBox chkDeleteWindowsOld;
        private System.Windows.Forms.CheckBox chkDisableAutoRestartSignOn;
        private System.Windows.Forms.CheckBox chkDisableWpbt;
        private System.Windows.Forms.CheckBox chkProcessAudit;
        private System.Windows.Forms.CheckBox chkProcessAuditCmdLine;

        private System.Windows.Forms.TabPage tpExplorer;
        private System.Windows.Forms.GroupBox gbExplorer;
        private System.Windows.Forms.RadioButton rbHideFilesDefault;
        private System.Windows.Forms.RadioButton rbHideFilesSystem;
        private System.Windows.Forms.RadioButton rbHideFilesNone;
        private System.Windows.Forms.CheckBox chkShowFileExtensions;
        private System.Windows.Forms.CheckBox chkClassicContextMenu;
        private System.Windows.Forms.CheckBox chkHideInfoTip;
        private System.Windows.Forms.CheckBox chkLaunchToThisPC;
        private System.Windows.Forms.CheckBox chkShowEndTask;

        private System.Windows.Forms.GroupBox gbDesktopIcons;
        private System.Windows.Forms.CheckBox chkDeleteEdgeDesktopIcon;
        private System.Windows.Forms.RadioButton rbDesktopIconsDefault;
        private System.Windows.Forms.RadioButton rbDesktopIconsCustom;
        private System.Windows.Forms.FlowLayoutPanel pnlDesktopIcons;
        private System.Windows.Forms.CheckBox chkIconControlPanel;
        private System.Windows.Forms.CheckBox chkIconDesktop;
        private System.Windows.Forms.CheckBox chkIconDocuments;
        private System.Windows.Forms.CheckBox chkIconDownloads;
        private System.Windows.Forms.CheckBox chkIconGallery;
        private System.Windows.Forms.CheckBox chkIconHome;
        private System.Windows.Forms.CheckBox chkIconMusic;
        private System.Windows.Forms.CheckBox chkIconNetwork;
        private System.Windows.Forms.CheckBox chkIconPictures;
        private System.Windows.Forms.CheckBox chkIconRecycleBin;
        private System.Windows.Forms.CheckBox chkIconThisPC;
        private System.Windows.Forms.CheckBox chkIconUserFiles;
        private System.Windows.Forms.CheckBox chkIconVideos;

        private System.Windows.Forms.GroupBox gbStartFolders;
        private System.Windows.Forms.RadioButton rbStartFoldersDefault;
        private System.Windows.Forms.RadioButton rbStartFoldersCustom;
        private System.Windows.Forms.FlowLayoutPanel pnlStartFolders;
        private System.Windows.Forms.CheckBox chkFolderDocuments;
        private System.Windows.Forms.CheckBox chkFolderDownloads;
        private System.Windows.Forms.CheckBox chkFolderFileExplorer;
        private System.Windows.Forms.CheckBox chkFolderMusic;
        private System.Windows.Forms.CheckBox chkFolderNetwork;
        private System.Windows.Forms.CheckBox chkFolderPersonal;
        private System.Windows.Forms.CheckBox chkFolderPictures;
        private System.Windows.Forms.CheckBox chkFolderSettings;
        private System.Windows.Forms.CheckBox chkFolderVideos;

        private System.Windows.Forms.TabPage tpVisualsTaskbar;
        private System.Windows.Forms.GroupBox gbVisualEffects;
        private System.Windows.Forms.RadioButton rbEffectsDefault;
        private System.Windows.Forms.RadioButton rbEffectsAppearance;
        private System.Windows.Forms.RadioButton rbEffectsPerformance;
        private System.Windows.Forms.RadioButton rbEffectsCustom;
        private System.Windows.Forms.FlowLayoutPanel pnlCustomEffects;
        private System.Windows.Forms.CheckBox chkEffectControlAnimations;
        private System.Windows.Forms.CheckBox chkEffectAnimateMinMax;
        private System.Windows.Forms.CheckBox chkEffectTaskbarAnimations;
        private System.Windows.Forms.CheckBox chkEffectDWMAeroPeekEnabled;
        private System.Windows.Forms.CheckBox chkEffectMenuAnimation;
        private System.Windows.Forms.CheckBox chkEffectTooltipAnimation;
        private System.Windows.Forms.CheckBox chkEffectSelectionFade;
        private System.Windows.Forms.CheckBox chkEffectDWMSaveThumbnailEnabled;
        private System.Windows.Forms.CheckBox chkEffectCursorShadow;
        private System.Windows.Forms.CheckBox chkEffectListviewShadow;
        private System.Windows.Forms.CheckBox chkEffectThumbnailsOrIcon;
        private System.Windows.Forms.CheckBox chkEffectListviewAlphaSelect;
        private System.Windows.Forms.CheckBox chkEffectDragFullWindows;
        private System.Windows.Forms.CheckBox chkEffectComboBoxAnimation;
        private System.Windows.Forms.CheckBox chkEffectFontSmoothing;
        private System.Windows.Forms.CheckBox chkEffectListBoxSmoothScrolling;
        private System.Windows.Forms.CheckBox chkEffectDropShadow;

        private System.Windows.Forms.GroupBox gbTaskbarSearch;
        private System.Windows.Forms.RadioButton rbSearchBox;
        private System.Windows.Forms.RadioButton rbSearchIconLabel;
        private System.Windows.Forms.RadioButton rbSearchIcon;
        private System.Windows.Forms.RadioButton rbSearchHide;

        private System.Windows.Forms.GroupBox gbTaskbarIcons;
        private System.Windows.Forms.RadioButton rbTaskbarIconsDefault;
        private System.Windows.Forms.RadioButton rbTaskbarIconsEmpty;
        private System.Windows.Forms.RadioButton rbTaskbarIconsCustom;
        private System.Windows.Forms.TextBox txtTaskbarIconsXml;

        private System.Windows.Forms.GroupBox gbStartMenu;
        private System.Windows.Forms.Label lblWin10Tiles;
        private System.Windows.Forms.RadioButton rbStartTilesDefault;
        private System.Windows.Forms.RadioButton rbStartTilesEmpty;
        private System.Windows.Forms.RadioButton rbStartTilesCustom;
        private System.Windows.Forms.TextBox txtStartTilesXml;
        private System.Windows.Forms.Label lblWin11Pins;
        private System.Windows.Forms.RadioButton rbStartPinsDefault;
        private System.Windows.Forms.RadioButton rbStartPinsEmpty;
        private System.Windows.Forms.RadioButton rbStartPinsCustom;
        private System.Windows.Forms.TextBox txtStartPinsJson;

        private System.Windows.Forms.GroupBox gbOtherTaskbar;
        private System.Windows.Forms.CheckBox chkDisableWidgets;
        private System.Windows.Forms.CheckBox chkLeftTaskbar;
        private System.Windows.Forms.CheckBox chkHideTaskView;
        private System.Windows.Forms.CheckBox chkShowAllTrayIcons;
        private System.Windows.Forms.CheckBox chkDisableBingResults;

        private System.Windows.Forms.TabPage tpDeployment;
        private System.Windows.Forms.GroupBox gbPartitioning;
        private System.Windows.Forms.RadioButton rbPartInteractive;
        private System.Windows.Forms.RadioButton rbPartUnattended;
        private System.Windows.Forms.Panel pnlPartUnattended;
        private System.Windows.Forms.RadioButton rbPartGpt;
        private System.Windows.Forms.RadioButton rbPartMbr;
        private System.Windows.Forms.Label lblEspSize;
        private System.Windows.Forms.NumericUpDown numEspSize;
        private System.Windows.Forms.RadioButton rbRecPartition;
        private System.Windows.Forms.NumericUpDown numRecSize;
        private System.Windows.Forms.RadioButton rbRecFolder;
        private System.Windows.Forms.RadioButton rbRecNone;
        private System.Windows.Forms.RadioButton rbPartCustom;
        private System.Windows.Forms.Panel pnlPartCustom;
        private System.Windows.Forms.TextBox txtDiskpartScript;
        private System.Windows.Forms.RadioButton rbInstallAvailable;
        private System.Windows.Forms.RadioButton rbInstallCustom;
        private System.Windows.Forms.NumericUpDown numInstallDisk;
        private System.Windows.Forms.NumericUpDown numInstallPartition;
        private System.Windows.Forms.Label lblDiskAssertion;
        private System.Windows.Forms.RadioButton rbAssertSkip;
        private System.Windows.Forms.RadioButton rbAssertScript;
        private System.Windows.Forms.TextBox txtAssertScript;

        private System.Windows.Forms.GroupBox gbEdition;
        private System.Windows.Forms.RadioButton rbEdGeneric;
        private System.Windows.Forms.ComboBox cmbEdGeneric;
        private System.Windows.Forms.RadioButton rbEdCustom;
        private System.Windows.Forms.TextBox txtEdCustom;
        private System.Windows.Forms.RadioButton rbEdInteractive;
        private System.Windows.Forms.RadioButton rbEdFirmware;

        private System.Windows.Forms.GroupBox gbImage;
        private System.Windows.Forms.RadioButton rbImgAuto;
        private System.Windows.Forms.RadioButton rbImgIndex;
        private System.Windows.Forms.NumericUpDown numImgIndex;
        private System.Windows.Forms.RadioButton rbImgName;
        private System.Windows.Forms.TextBox txtImgName;

        private System.Windows.Forms.GroupBox gbWinPE;
        private System.Windows.Forms.RadioButton rbPeDefault;
        private System.Windows.Forms.RadioButton rbPeGenerated;
        private System.Windows.Forms.CheckBox chkPeDisable8dot3;
        private System.Windows.Forms.CheckBox chkPePauseFormat;
        private System.Windows.Forms.CheckBox chkPePauseReboot;
        private System.Windows.Forms.RadioButton rbPeScript;
        private System.Windows.Forms.TextBox txtPeScript;

        private System.Windows.Forms.GroupBox gbWiFi;
        private System.Windows.Forms.RadioButton rbWifiInteractive;
        private System.Windows.Forms.RadioButton rbWifiSkip;
        private System.Windows.Forms.RadioButton rbWifiUnattended;
        private System.Windows.Forms.TextBox txtWifiSsid;
        private System.Windows.Forms.CheckBox chkWifiHidden;
        private System.Windows.Forms.ComboBox cmbWifiAuth;
        private System.Windows.Forms.TextBox txtWifiPass;
        private System.Windows.Forms.RadioButton rbWifiProfile;
        private System.Windows.Forms.TextBox txtWifiProfile;

        private System.Windows.Forms.GroupBox gbVM;
        private System.Windows.Forms.CheckBox chkVmBox;
        private System.Windows.Forms.CheckBox chkVmWare;
        private System.Windows.Forms.CheckBox chkVmVirtIo;
        private System.Windows.Forms.CheckBox chkVmParallels;

        private System.Windows.Forms.TabPage tpSecurity;
        private System.Windows.Forms.GroupBox gbWdac;
        private System.Windows.Forms.RadioButton rbWdacSkip;
        private System.Windows.Forms.RadioButton rbWdacConfigure;
        private System.Windows.Forms.Panel pnlWdac;
        private System.Windows.Forms.RadioButton rbWdacAudit;
        private System.Windows.Forms.RadioButton rbWdacAuditBoot;
        private System.Windows.Forms.RadioButton rbWdacEnforce;
        private System.Windows.Forms.RadioButton rbWdacRestricted;
        private System.Windows.Forms.RadioButton rbWdacUnrestricted;

        private System.Windows.Forms.GroupBox gbAppLocker;
        private System.Windows.Forms.RadioButton rbAppLockerSkip;
        private System.Windows.Forms.RadioButton rbAppLockerConfigure;
        private System.Windows.Forms.TextBox txtAppLocker;

        private System.Windows.Forms.TabPage tpPersonalization;
        private System.Windows.Forms.GroupBox gbColors;
        private System.Windows.Forms.RadioButton rbColorsDefault;
        private System.Windows.Forms.RadioButton rbColorsCustom;
        private System.Windows.Forms.ComboBox cmbColorSystem;
        private System.Windows.Forms.ComboBox cmbColorApps;
        private System.Windows.Forms.TextBox txtColorAccent;
        private System.Windows.Forms.CheckBox chkColorStart;
        private System.Windows.Forms.CheckBox chkColorBorders;
        private System.Windows.Forms.CheckBox chkColorTransparency;

        private System.Windows.Forms.GroupBox gbWallpaper;
        private System.Windows.Forms.RadioButton rbWallDefault;
        private System.Windows.Forms.RadioButton rbWallSolid;
        private System.Windows.Forms.TextBox txtWallSolid;
        private System.Windows.Forms.RadioButton rbWallScript;
        private System.Windows.Forms.TextBox txtWallScript;

        private System.Windows.Forms.GroupBox gbLockScreen;
        private System.Windows.Forms.RadioButton rbLockDefault;
        private System.Windows.Forms.RadioButton rbLockScript;
        private System.Windows.Forms.TextBox txtLockScript;

        private System.Windows.Forms.GroupBox gbLockKeys;
        private System.Windows.Forms.RadioButton rbLockKeysDefault;
        private System.Windows.Forms.RadioButton rbLockKeysConfigure;
        private System.Windows.Forms.ComboBox cmbCapsInitial;
        private System.Windows.Forms.ComboBox cmbCapsBehavior;
        private System.Windows.Forms.ComboBox cmbNumInitial;
        private System.Windows.Forms.ComboBox cmbNumBehavior;
        private System.Windows.Forms.ComboBox cmbScrollInitial;
        private System.Windows.Forms.ComboBox cmbScrollBehavior;

        private System.Windows.Forms.GroupBox gbStickyKeys;
        private System.Windows.Forms.RadioButton rbStickyDefault;
        private System.Windows.Forms.RadioButton rbStickyDisabled;
        private System.Windows.Forms.RadioButton rbStickyCustom;
        private System.Windows.Forms.CheckBox chkSticky1;
        private System.Windows.Forms.CheckBox chkSticky2;
        private System.Windows.Forms.CheckBox chkSticky3;
        private System.Windows.Forms.CheckBox chkSticky4;
        private System.Windows.Forms.CheckBox chkSticky5;
        private System.Windows.Forms.CheckBox chkSticky6;

        private System.Windows.Forms.TabPage tpScripts;
        private System.Windows.Forms.GroupBox gbScriptsSystem;
        private System.Windows.Forms.TextBox txtSys0;
        private System.Windows.Forms.ComboBox cmbSys0;
        private System.Windows.Forms.TextBox txtSys1;
        private System.Windows.Forms.ComboBox cmbSys1;
        private System.Windows.Forms.TextBox txtSys2;
        private System.Windows.Forms.ComboBox cmbSys2;
        private System.Windows.Forms.TextBox txtSys3;
        private System.Windows.Forms.ComboBox cmbSys3;

        private System.Windows.Forms.GroupBox gbScriptsDefaultUser;
        private System.Windows.Forms.TextBox txtDu0;
        private System.Windows.Forms.ComboBox cmbDu0;
        private System.Windows.Forms.TextBox txtDu1;
        private System.Windows.Forms.ComboBox cmbDu1;
        private System.Windows.Forms.TextBox txtDu2;
        private System.Windows.Forms.ComboBox cmbDu2;

        private System.Windows.Forms.GroupBox gbScriptsFirstLogon;
        private System.Windows.Forms.TextBox txtFl0;
        private System.Windows.Forms.ComboBox cmbFl0;
        private System.Windows.Forms.TextBox txtFl1;
        private System.Windows.Forms.ComboBox cmbFl1;
        private System.Windows.Forms.TextBox txtFl2;
        private System.Windows.Forms.ComboBox cmbFl2;
        private System.Windows.Forms.TextBox txtFl3;
        private System.Windows.Forms.ComboBox cmbFl3;

        private System.Windows.Forms.GroupBox gbScriptsUserOnce;
        private System.Windows.Forms.TextBox txtUo0;
        private System.Windows.Forms.ComboBox cmbUo0;
        private System.Windows.Forms.TextBox txtUo1;
        private System.Windows.Forms.ComboBox cmbUo1;
        private System.Windows.Forms.TextBox txtUo2;
        private System.Windows.Forms.ComboBox cmbUo2;
        private System.Windows.Forms.TextBox txtUo3;
        private System.Windows.Forms.ComboBox cmbUo3;

        private System.Windows.Forms.CheckBox chkRestartExplorer;
        private Panel panel1;

        private System.Windows.Forms.Panel pnlTopBar;
        private System.Windows.Forms.Button btnLoadXml;

        private System.Windows.Forms.CheckBox chkBypassRequirements;
        private System.Windows.Forms.CheckBox chkBypassNetwork;
        private System.Windows.Forms.CheckBox chkHidePowerShell;
        private Button btnExportXml;
    }
}