// Relative Path: BuildViewerControl.cs
using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UUPBuilder
{
    public partial class BuildViewerControl : UserControl
    {
        private Process? activeProcess;
        private readonly object processLock = new object();
        private bool isCancelled = false;

        // --- Injection State ---
        private byte[]? injectionPayload = null;
        private bool hasInjected = false;

        // Event to tell MainForm we are completely done and returning to Step 1
        public event Action? ReturnToMain;

        // --- Win32 API for Suspending UI Rendering (Fixes Flickering) ---
        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int wMsg, IntPtr wParam, IntPtr lParam);

        private const int WM_SETREDRAW = 0x000B;

        // --- Regex for Text Sanitization and Progress Detection ---
        private static readonly Regex AnsiRegex = new Regex(@"\x1B\[[0-9;]*[a-zA-Z]", RegexOptions.Compiled);
        private static readonly Regex ArchivingRegex = new Regex(@"^Archiving file data:.*?\((\d+)%\)\s*done", RegexOptions.Compiled);
        private static readonly Regex DismRegex = new Regex(@"^\[.*?(\d+(?:\.\d+)?)%.*?\]", RegexOptions.Compiled);
        private static readonly Regex PercentRegex = new Regex(@"^(\d+)%\s*complete", RegexOptions.Compiled);

        // --- State Machine Trackers ---
        private enum ProgressType { None, Archiving, Dism, Percent }
        private ProgressType currentProgressType = ProgressType.None;
        private int progressLineStartIndex = -1;

        public BuildViewerControl()
        {
            InitializeComponent();
        }

        // UPDATED: Now accepts the XML payload and driver export settings
        public async void StartBuildAsync(byte[]? unattendXmlPayload, bool exportDrivers, string exportTarget)
        {
            // Reset state
            txtConsole.Clear();
            btnFinish.Visible = false;
            isCancelled = false;
            currentProgressType = ProgressType.None;
            progressLineStartIndex = -1;

            // Setup injection
            injectionPayload = unattendXmlPayload;
            hasInjected = false;

            lblStatus.Text = "Status: Building ISO... This will take a while.";

            try
            {
                if (exportDrivers)
                {
                    await ExportHostDriversAsync(exportTarget);
                }

                if (!isCancelled)
                {
                    await ExecuteConverterAsync();
                }

                if (!isCancelled)
                {
                    lblStatus.Text = "Status: Build Completed Successfully!";
                    btnFinish.Visible = true;
                    MessageBox.Show("ISO Build Completed Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                if (!isCancelled)
                {
                    lblStatus.Text = "Status: Build Failed.";
                    AppendText($"\r\n--- ERROR ---\r\n{ex.Message}");
                    MessageBox.Show($"Build failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async Task ExportHostDriversAsync(string targetFolder)
        {
            string targetDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Drivers", targetFolder);
            Directory.CreateDirectory(targetDir); // Ensure it exists just in case

            AppendTextToConsole($"\r\n[UUPBuilder] Exporting host drivers to Drivers\\{targetFolder}...\r\n\r\n");

            int exitCode;
            if (Program.IsRunningAsAdministrator())
            {
                exitCode = await RunRedirectedProcessAsync(
                    "dism.exe",
                    $"/online /export-driver /destination:\"{targetDir}\"",
                    AppDomain.CurrentDomain.BaseDirectory);
            }
            else
            {
                exitCode = await RunElevatedWithLogTailingAsync(
                    "dism.exe",
                    $"/online /export-driver /destination:\"{targetDir}\"",
                    AppDomain.CurrentDomain.BaseDirectory);
            }

            if (!isCancelled && exitCode != 0)
            {
                AppendTextToConsole($"\r\n[UUPBuilder] WARNING: Driver export exited with code {exitCode}. Continuing build...\r\n");
            }
            else if (!isCancelled)
            {
                AppendTextToConsole($"\r\n[UUPBuilder] Driver export completed successfully.\r\n\r\n");
            }
        }

        private async Task ExecuteConverterAsync()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string scriptPath = Path.Combine(baseDir, "convert-UUP.cmd");
            if (!File.Exists(scriptPath))
            {
                throw new FileNotFoundException("convert-UUP.cmd not found in the application directory.");
            }

            int exitCode;
            if (Program.IsRunningAsAdministrator())
            {
                // Pass -qedit so convert-UUP.cmd skips its PowerShell QuickEdit re-launch wrapper
                exitCode = await RunRedirectedProcessAsync(
                    "cmd.exe",
                    $"/c \"\"{scriptPath}\" -qedit\"",
                    baseDir);
            }
            else
            {
                exitCode = await RunElevatedWithLogTailingAsync(
                    $"\"{scriptPath}\"",
                    "-qedit",
                    baseDir);
            }

            if (!isCancelled && exitCode != 0)
            {
                throw new Exception($"Converter script exited with code {exitCode}");
            }
        }

        private Task<int> RunRedirectedProcessAsync(string fileName, string arguments, string workingDirectory)
        {
            return Task.Run(() =>
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    WorkingDirectory = workingDirectory,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    RedirectStandardInput = true
                };

                var proc = new Process { StartInfo = psi };
                lock (processLock)
                {
                    activeProcess = proc;
                }

                proc.OutputDataReceived += (s, e) => AppendText(e.Data);
                proc.ErrorDataReceived += (s, e) => AppendText(e.Data);

                proc.Start();
                // Close stdin immediately so any 'pause' (e.g. AutoExit=0) or sub-command does not hang
                proc.StandardInput.Close();
                proc.BeginOutputReadLine();
                proc.BeginErrorReadLine();

                proc.WaitForExit();
                int exitCode = proc.ExitCode;

                lock (processLock)
                {
                    activeProcess = null;
                }
                proc.Dispose();

                return exitCode;
            });
        }

        private async Task<int> RunElevatedWithLogTailingAsync(string command, string arguments, string workingDirectory)
        {
            string trimmedDir = workingDirectory.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string tempLog = Path.Combine(Path.GetTempPath(), $"UUPBuilder_{Guid.NewGuid():N}.log");
            File.WriteAllText(tempLog, string.Empty);

            try
            {
                string cmdArgs = $"/c \"cd /d \"{trimmedDir}\" && {command} {arguments} < NUL > \"{tempLog}\" 2>&1\"";

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = cmdArgs,
                    UseShellExecute = true,
                    Verb = "runas",
                    WindowStyle = ProcessWindowStyle.Hidden
                };

                var proc = Process.Start(psi) ?? throw new InvalidOperationException($"Failed to start {command}.");
                lock (processLock)
                {
                    activeProcess = proc;
                }

                using var cts = new CancellationTokenSource();
                var tailTask = Task.Run(async () =>
                {
                    using var fs = new FileStream(tempLog, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    using var sr = new StreamReader(fs);

                    while (!cts.Token.IsCancellationRequested)
                    {
                        string? line = await sr.ReadLineAsync();
                        if (line != null)
                        {
                            AppendText(line);
                        }
                        else
                        {
                            try
                            {
                                await Task.Delay(100, cts.Token);
                            }
                            catch (OperationCanceledException)
                            {
                                break;
                            }
                        }
                    }

                    string? remaining;
                    while ((remaining = await sr.ReadLineAsync()) != null)
                    {
                        AppendText(remaining);
                    }
                });

                await Task.Run(() => proc.WaitForExit());
                await Task.Delay(250);
                cts.Cancel();
                await tailTask;

                int exitCode = proc.ExitCode;
                lock (processLock)
                {
                    activeProcess = null;
                }
                proc.Dispose();

                return exitCode;
            }
            finally
            {
                try
                {
                    if (File.Exists(tempLog)) File.Delete(tempLog);
                }
                catch
                {
                }
            }
        }

        private void AppendText(string? text)
        {
            if (string.IsNullOrEmpty(text)) return;

            // Ensure cross-thread safety
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action<string?>(AppendText), new object[] { text });
                return;
            }

            string cleanText = AnsiRegex.Replace(text, string.Empty);
            if (string.IsNullOrEmpty(cleanText)) return;

            // =========================================================================
            // INJECTION HOOK: Watch for the ISOFOLDER to be ready. 
            // Once the script starts creating the WIMs, the base folder structure is guaranteed to exist.
            // =========================================================================
            if (injectionPayload != null && !hasInjected)
            {
                if (cleanText.Contains("=== Creating install.") ||
                    cleanText.Contains("=== Creating boot.wim") ||
                    cleanText.Contains("=== Creating ISO"))
                {
                    try
                    {
                        string targetDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ISOFOLDER");

                        // Fallback: If they chose "WIM ONLY" (SkipISO), ISOFOLDER might not be used. Drop it in root.
                        if (!Directory.Exists(targetDir))
                        {
                            targetDir = AppDomain.CurrentDomain.BaseDirectory;
                        }

                        File.WriteAllBytes(Path.Combine(targetDir, "autounattend.xml"), injectionPayload);
                        hasInjected = true;

                        string displayDir = Path.GetFileName(targetDir.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar));
                        // Tell the user! (We do this right before appending the current text so it logs chronologically)
                        AppendTextToConsole($"\r\n[UUPBuilder] Successfully injected autounattend.xml into {displayDir}!\r\n");
                    }
                    catch (Exception ex)
                    {
                        AppendTextToConsole($"\r\n[UUPBuilder] ERROR injecting autounattend.xml: {ex.Message}\r\n");
                    }
                }
            }
            // =========================================================================

            ProgressType detectedType = ProgressType.None;
            bool isComplete = false;

            Match mArchive = ArchivingRegex.Match(cleanText);
            Match mDism = DismRegex.Match(cleanText);
            Match mPercent = PercentRegex.Match(cleanText);

            if (mArchive.Success)
            {
                detectedType = ProgressType.Archiving;
                if (mArchive.Groups[1].Value == "100") isComplete = true;
            }
            else if (mDism.Success)
            {
                detectedType = ProgressType.Dism;
                if (mDism.Groups[1].Value == "100.0" || mDism.Groups[1].Value == "100") isComplete = true;
            }
            else if (mPercent.Success)
            {
                detectedType = ProgressType.Percent;
                if (mPercent.Groups[1].Value == "100") isComplete = true;
            }

            // Pause UI rendering while we manipulate the text selection
            SendMessage(txtConsole.Handle, WM_SETREDRAW, IntPtr.Zero, IntPtr.Zero);

            try
            {
                if (detectedType != ProgressType.None && detectedType == currentProgressType)
                {
                    txtConsole.Select(progressLineStartIndex, txtConsole.TextLength - progressLineStartIndex);
                    txtConsole.SelectedText = cleanText;

                    if (isComplete)
                    {
                        txtConsole.AppendText(Environment.NewLine);
                        currentProgressType = ProgressType.None;
                    }
                }
                else
                {
                    if (currentProgressType != ProgressType.None)
                    {
                        txtConsole.AppendText(Environment.NewLine);
                    }

                    progressLineStartIndex = txtConsole.TextLength;
                    txtConsole.AppendText(cleanText);

                    if (detectedType != ProgressType.None)
                    {
                        if (isComplete)
                        {
                            txtConsole.AppendText(Environment.NewLine);
                            currentProgressType = ProgressType.None;
                        }
                        else
                        {
                            currentProgressType = detectedType;
                        }
                    }
                    else
                    {
                        txtConsole.AppendText(Environment.NewLine);
                        currentProgressType = ProgressType.None;
                    }
                }
            }
            finally
            {
                SendMessage(txtConsole.Handle, WM_SETREDRAW, new IntPtr(1), IntPtr.Zero);

                txtConsole.SelectionStart = txtConsole.TextLength;
                txtConsole.SelectionLength = 0;
                txtConsole.ScrollToCaret();

                txtConsole.Invalidate();
            }
        }

        // Helper method for the injector to write direct text while bypassing the state machine
        private void AppendTextToConsole(string text)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string?>(AppendTextToConsole), new object[] { text });
            }
            else
            {
                txtConsole.AppendText(text);
                progressLineStartIndex = txtConsole.TextLength;
            }
        }

        public void CancelBuild()
        {
            isCancelled = true;
            lblStatus.Text = "Status: Cancelling build... cleaning up.";

            if (currentProgressType != ProgressType.None)
            {
                txtConsole.AppendText(Environment.NewLine);
                currentProgressType = ProgressType.None;
            }
            AppendText("--- BUILD CANCELLED BY USER ---");

            try
            {
                Process? proc;
                lock (processLock)
                {
                    proc = activeProcess;
                }

                if (proc != null && !proc.HasExited)
                {
                    try
                    {
                        proc.Kill(true);
                    }
                    catch
                    {
                        // If child process was elevated from a non-elevated debugger, terminate tree via elevated taskkill
                        Process.Start(new ProcessStartInfo
                        {
                            FileName = "taskkill.exe",
                            Arguments = $"/F /T /PID {proc.Id}",
                            UseShellExecute = true,
                            Verb = "runas",
                            WindowStyle = ProcessWindowStyle.Hidden
                        });
                    }
                }
            }
            catch
            {
            }
        }

        private void btnFinish_Click(object sender, EventArgs e)
        {
            Process.Start(new ProcessStartInfo()
            {
                FileName = AppDomain.CurrentDomain.BaseDirectory,
                UseShellExecute = true,
                Verb = "open"
            });

            ReturnToMain?.Invoke();
        }
    }
}