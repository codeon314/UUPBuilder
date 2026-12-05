<div align="center">
  <img src="https://raw.githubusercontent.com/codeon314/UUPBuilder/main/UUPBuilder/logo.svg" alt="UUPBuilder Logo" width="128" height="128" />
  <h1>UUPBuilder</h1>
  <p>
    A Windows Forms desktop GUI for browsing UUP Dump builds, downloading Windows UUP (Unified Update Platform) payloads, customizing Store apps, drivers, and unattended installations (<code>autounattend.xml</code>), and compiling bootable Windows ISOs using <code>uup-converter-wimlib</code>.
  </p>
</div>

---

## Features

### 1. Automated First-Run Setup
- **Automatic Converter Acquisition:** Scrapes `https://git.uupdump.net/uup-dump/misc/` to find, download, and extract the latest `uup-converter-wimlib-v*.7z` release (`bin/` and `convert-UUP.cmd`) via SharpCompress.
- **Proxy Discovery & Caching:** Automatically fetches and tests public HTTPS proxies against the UUP Dump API and caches working proxies in `working_proxies.json`.
- **Initial Build Database:** Seeds `builds.json` and runs the UUP Dump scraper (`scraper_state.json`) automatically when needed or when the local cache is older than 30 days.

### 2. Build Browser & Scraper
- **Incremental Web Scraper:** Scrapes `uupdump.net/known.php` to discover new Windows builds and extracts Build Title, Build Number, Branch, Channel/Ring, Architecture, and Date Added.
- **Filtering & Sorting:** Filter builds by **Architecture** (`all`, `x64`, `arm64`, `x86`) and **Ring** (`All`, `Retail`, `Release Preview`, `Beta`, `Dev`, `Canary`), with version-aware column sorting.
- **Flexible API Modes:**
  - **Remote API (`https://api.uupdump.net`):** Supports direct connections or automatic rotation through cached HTTPS proxies (**Use Proxies**).
  - **Local API (`http://localhost:80`):** Can launch a local PHP JSON API server (`bin\php\php.exe` + `bin\json-api`) bound to `127.0.0.1`, with automatic fallback to the remote API if local packs are missing.

### 3. Build & Conversion Customization
- **Language & Edition Selection:** Fetches available languages and editions for any chosen build.
- **Conversion Options (`ConvertConfig.ini`):**
  - Basic toggles: Include updates (`AddUpdates`), component cleanup (`Cleanup`), .NET Framework 3.5 integration (`NetFx3`), and solid ESD compression (`wim2esd`).
  - Advanced toggles: `AutoStart`, `ResetBase`, `StartVirtual`, `wim2swm`, `SkipISO`, `SkipWinRE`, `LCUwinre`, `LCUmsuExpand`, `UpdtBootFiles`, `ForceDism`, `RefESD`, `SkipLCUmsu`, `SkipEdge`, `AutoExit`, `DisableUpdatingUpgrade`, `SkipApps`, `StubAppsFull`, and `AddDrivers`.
- **Store Apps (`CustomAppsList.txt`):** Choose which inbox Microsoft Store / UWP packages are included or excluded via an interactive checklist.
- **Driver Integration & Host Export:** Automatically creates `Drivers\ALL`, `Drivers\OS`, and `Drivers\WinPE` directories and can optionally export the current host machine's drivers using DISM (`/online /export-driver`) into `ALL`, `OS`, or `WinPE` before building.

### 4. Built-in Unattended Setup (`autounattend.xml`)
Powered by the integrated **Schneegans Unattend** engine, UUPBuilder includes an optional multi-tab configuration editor that can also **Load Existing XML** (via file picker or drag-and-drop) and **Export Generated XML**:
- **General & Regional:** Display language, up to 3 locale/keyboard pairs, GeoID, computer name (random, custom, or PowerShell script), time zone, Compact OS mode, and Express Settings / telemetry.
- **Accounts & Security:** Up to 5 local offline accounts or interactive Microsoft/local account creation, AutoLogon options, Base64 password obscuring, password expiration, and account lockout policies.
- **System Tweaks:** Disable Windows Defender, Windows Update, UAC, Smart App Control, SmartScreen, Fast Startup, System Restore, Core Isolation, WPBT, automatic restart sign-on, Windows 11 hardware requirement checks, and OOBE network requirements (`BypassNRO`); configure RDP, long paths, PowerShell execution policy, ACL hardening, process auditing, and Edge policies.
- **Explorer & Desktop:** Hidden/system file visibility, file extensions, classic Windows 11 context menu, Launch to This PC, taskbar End Task, custom desktop icons, Edge desktop icon removal, and Start folder pins.
- **Visuals & Taskbar:** Visual effects presets/custom flags, taskbar search box modes, custom taskbar layout XML, Windows 10 Start tiles XML, Windows 11 Start pins JSON, taskbar alignment, widget toggle, and Bing search suppression.
- **Deployment & Advanced:** Interactive, unattended, or custom Diskpart partitioning (GPT/MBR, ESP size, WinRE recovery partition/folder/removal), disk assertion VBScript, generic/custom/firmware product keys, source image index/name selection, WinPE `.cmd` generation, Wi-Fi profile provisioning, and VM guest additions (VirtualBox, VMware, VirtIO, Parallels).
- **Security Policies:** Basic WDAC policy configuration and custom AppLocker XML policies.
- **Personalization:** Light/Dark system and app themes, accent color, solid/scripted wallpapers, lock screen scripts, Lock Key initial states/behaviors, and Sticky Keys configuration.
- **Custom Scripts:** Run custom `.cmd`, `.ps1`, `.reg`, `.vbs`, or `.js` scripts during `System` (Specialize), `DefaultUser`, `FirstLogon`, and `UserOnce` phases.
- **Automatic ISO Injection:** Automatically injects `autounattend.xml` into `ISOFOLDER` (or the application root if `SkipISO` is enabled) during compilation.

### 5. High-Speed Payload Downloader & Live Build Viewer
- **Multi-Threaded & Chunked Downloads:** Downloads smaller files (< 100 MB) concurrently (up to 4 parallel downloads) and large files (>= 100 MB) using 4-chunk HTTP Range requests, with resume/skip checks for completed files, overall progress bar, and live MB/s speed readout.
- **Live Build Console:** Executes `convert-UUP.cmd -qedit` with real-time, flicker-free console output, progress line replacement for `wimlib` / `DISM`, and full process-tree cancellation support.

---

## Requirements

### To Run (Compiled Release)
- **Operating System:** Windows 10 or Windows 11
- **Runtime:** **.NET 10 Desktop Runtime** (`Microsoft.WindowsDesktop.App` 10.x) must be installed
- **Privileges:** **Administrator privileges** (UUPBuilder will prompt for UAC elevation on launch; required for DISM driver export/servicing and `convert-UUP.cmd`)
- **Network:** Active internet connection for scraping builds, fetching `uup-converter-wimlib`, and downloading UUP payloads

### To Build from Source
- **IDE:** **Visual Studio 2026** (with the **.NET desktop development** workload installed)
- **SDK:** **.NET 10 SDK**
- **NuGet Packages** (restored automatically):
  - `HtmlAgilityPack`
  - `Newtonsoft.Json`
  - `SharpCompress`

---

## How to Build

1. Clone the repository:

       git clone https://github.com/codeon314/UUPBuilder.git

2. Open the solution (`UUPBuilder.sln` / `.slnx`) in **Visual Studio 2026**.
3. Ensure the **.NET 10 SDK** is selected and let NuGet restore all dependencies.
4. Build and run (`Ctrl+Shift+B` / `F5`), or publish via **dotnet CLI**:

       dotnet restore
       dotnet build -c Release

---

## How to Use

1. **Launch UUPBuilder:** Run the executable as Administrator (it will automatically request elevation if not already elevated). On first launch, the splash screen will download the latest `uup-converter-wimlib` tools, initialize proxies, and populate the build database.
2. **Step 1 — Select a Build:**
   - Use the **Arch** and **Ring** dropdowns to filter builds, or click **Update Database** to scrape the latest builds from UUP Dump.
   - Optionally toggle **Use Local API** or **Use Proxies** depending on your network preferences.
   - Select a build and click **Configure Build** (or double-click a row).
3. **Step 2 — Configure Build Options:**
   - **Basic Options:** Choose your desired **Language**, check one or more **Editions**, and select basic conversion options (updates, cleanup, .NET 3.5, ESD compression).
   - **Advanced Settings:** Fine-tune `convert-UUP` flags. If you enable **AddDrivers**, place `.inf`/driver files into `Drivers\ALL`, `Drivers\OS`, or `Drivers\WinPE`—or check **Export Host Drivers (DISM)** and select a target folder to export drivers from your current PC automatically.
   - **Store Apps:** Check or uncheck the Store apps you want bundled into the image.
   - **Autounattend.xml (Optional):** Check **Enable Unattended Installation** to configure unattended settings from scratch or load an existing `autounattend.xml`.
   - Click **Next: Download Payloads**.
4. **Step 3 — Download Payloads:**
   - UUPBuilder fetches the required OS and App file URLs into the `UUPs` folder and downloads them with real-time progress and speed monitoring.
   - You can click **<- Back** at any time to cancel the downloads and return to configuration.
5. **Step 4 — Build ISO:**
   - Once downloads finish, UUPBuilder automatically exports host drivers (if enabled), invokes `convert-UUP.cmd`, and injects `autounattend.xml` into `ISOFOLDER` before ISO creation.
   - Monitor progress in the live console window. When complete, click **Finish (Open Folder)** to open the output directory containing your generated ISO.