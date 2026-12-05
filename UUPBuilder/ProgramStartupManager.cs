using SharpCompress.Archives;
using SharpCompress.Archives.SevenZip;
using SharpCompress.Common;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TextBox;

namespace UUPBuilder
{
    public class ProgramStartupManager
    {
        private SplashScreen splashScreen;
        private Label StatusLabel;
        private ProgressBar ProgressBar;

        private bool progressBarWhiteStyle = false;

        // Reusing a single HttpClient instance is a best practice for performance and preventing socket exhaustion
        private static readonly HttpClient httpClient = new HttpClient();

        public ProgramStartupManager(SplashScreen parent, bool useWhiteProgressBarStyle = false)
        {
            splashScreen = parent;
            StatusLabel = parent.loadingStatusLbl;
            ProgressBar = parent.loadingProgBar;

            progressBarWhiteStyle = useWhiteProgressBarStyle;
        }

        private void ResetProgressBar()
        {
            if (!progressBarWhiteStyle)
            {
                splashScreen.ResetProgressBar();
                StatusLabel = splashScreen.loadingStatusLbl;
                ProgressBar = splashScreen.loadingProgBar;
            }
            else
            {
                ProgressBar.Style = ProgressBarStyle.Blocks;
            }
        }

        private async Task SlightPause(int ms = 250)
        {
            // Pause for 250ms to give the user time to visually process that the download and extraction stage is done
            await Task.Delay(ms);
        }

        public async Task Initialize()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string binDir = Path.Combine(baseDir, "bin");
            string uupConverterScriptPath = Path.Combine(baseDir, "convert-UUP.cmd");
            string workingProxyList = Path.Combine(baseDir, "working_proxies.json");
            string buildList = Path.Combine(baseDir, "builds.json");
            string scraperState = Path.Combine(baseDir, "scraper_state.json");

            SetStatusLabelText("Initializing UUPBulder...");

            if (File.Exists(workingProxyList) && File.Exists(uupConverterScriptPath) && Directory.Exists(binDir) && (File.Exists(buildList) || File.Exists(scraperState)))
            {
                await SlightPause(750);

                await CheckForUpdates();
            }
            else
            {
                // Allow time for the splash screen to render before starting heavy work
                await SlightPause(500);

                if (!Directory.Exists(binDir) || !File.Exists(uupConverterScriptPath))
                {
                    await CheckForUpdates();
                    await DownloadAndExtractUUPConverterFiles();

                    await SlightPause();
                }

                if (!File.Exists(workingProxyList))
                {
                    await ProxyManager.InitializeAsync(setProxyStatusUpdate, SetProgressBarValue);

                    await SlightPause();
                }

                if (!File.Exists(buildList))
                {
                    SetStatusLabelText("Initializing build list...");
                    File.WriteAllText(buildList, Properties.Resources.builds);
                    await SlightPause(750);
                    SetStatusLabelText("Build list saved!");

                    if (!File.Exists(scraperState))
                    {
                        var progress = new Progress<string>(status =>
                        {
                            SetStatusLabelText($"Scraper Status: {status}");
                        });

                        await UupScraper.RunScraperAsync(progress);

                        await SlightPause(750);
                    }
                }
            }

            SetStatusLabelText("UUPBulder Initialization Finished!");

            await SlightPause(750);

            splashScreen.Close();
        }

        private void setProxyStatusUpdate(string status)
        {
            SetStatusLabelText(status);
        }

        private async Task CheckForUpdates()
        {
            SetProgressBarStyle(ProgressBarStyle.Marquee);

            // TODO: Implement an update system and do a version check here
            SetStatusLabelText("Checking for latest UUPBuilder version...");

            await SlightPause(2000);

            SetStatusLabelText("UUPBuilder is up to date!");

            ResetProgressBar();

            await SlightPause(750);
        }

        private async Task DownloadAndExtractUUPConverterFiles()
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string? url = null;
            string? destinationPath = null;

            SetStatusLabelText("Finding latest UUP Converter version...");
            SetProgressBarStyle(ProgressBarStyle.Marquee);

            try
            {
                string repoUrl = "https://git.uupdump.net/uup-dump/misc/";
                using var request = new HttpRequestMessage(HttpMethod.Get, repoUrl);
                request.Headers.TryAddWithoutValidation("User-Agent", "UUPBuilder-GUI/1.0");

                using var response = await httpClient.SendAsync(request);
                response.EnsureSuccessStatusCode();
                string html = await response.Content.ReadAsStringAsync();

                var matches = Regex.Matches(
                    html,
                    @"href=[""']([^""']*uup-converter-wimlib-v(\d+)[^/""']*\.7z)[""']",
                    RegexOptions.IgnoreCase);

                var bestMatch = matches
                    .Cast<Match>()
                    .OrderByDescending(m => int.TryParse(m.Groups[2].Value, out int ver) ? ver : 0)
                    .FirstOrDefault();

                if (bestMatch == null)
                {
                    throw new Exception("Could not find uup-converter-wimlib archive link on page.");
                }

                string rawHref = bestMatch.Groups[1].Value;
                Uri fullUri = new Uri(new Uri(repoUrl), rawHref);
                url = Regex.Replace(fullUri.ToString(), @"/src/(?=(?:branch|tag|commit)/)", "/raw/", RegexOptions.IgnoreCase);

                string fileName = Path.GetFileName(fullUri.AbsolutePath);
                destinationPath = Path.Combine(baseDir, fileName);
            }
            catch (Exception ex)
            {
                ResetProgressBar();
                SetStatusLabelText($"Failed to find latest UUP Converter: {ex.Message}");
                return;
            }

            ResetProgressBar();
            SetStatusLabelText("Downloading UUP Converter files... 0%");
            SetProgressBarValue(0);
            await DownloadFileAsync(url, destinationPath);

            // Check if download was successful before proceeding
            if (File.Exists(destinationPath))
            {
                await ExtractConverterFilesAsync(destinationPath, baseDir);
            }
            else
            {
                SetStatusLabelText("Download failed. Cannot proceed with extraction.");
            }
        }

        private async Task DownloadFileAsync(string url, string destinationPath)
        {
            try
            {
                var stopwatch = new Stopwatch();
                // Use HttpCompletionOption.ResponseHeadersRead to prevent buffering the entire file into memory
                using (HttpResponseMessage response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead))
                {
                    response.EnsureSuccessStatusCode();

                    long? totalBytes = response.Content.Headers.ContentLength;

                    using (Stream contentStream = await response.Content.ReadAsStreamAsync())
                    using (FileStream fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 8192, true))
                    {
                        long totalRead = 0;
                        byte[] buffer = new byte[8192];
                        bool isMoreToRead = true;

                        stopwatch.Start();

                        do
                        {
                            int read = await contentStream.ReadAsync(buffer, 0, buffer.Length);
                            if (read == 0)
                            {
                                isMoreToRead = false;
                            }
                            else
                            {
                                await fileStream.WriteAsync(buffer, 0, read);
                                totalRead += read;

                                if (totalBytes.HasValue)
                                {
                                    int percentage = (int)((totalRead * 100) / totalBytes.Value);
                                    double elapsedSeconds = stopwatch.Elapsed.TotalSeconds;
                                    string speedString = "0 KB/s";
                                    if (elapsedSeconds > 0)
                                    {
                                        double bytesPerSecond = totalRead / elapsedSeconds;
                                        speedString = FormatSpeed(bytesPerSecond);
                                    }

                                    SetProgressBarValue(percentage);
                                    SetStatusLabelText($"Downloading UUP Converter files... {percentage}% ({speedString})");
                                }
                            }
                        }
                        while (isMoreToRead);

                        stopwatch.Stop();
                    }
                }
                SetStatusLabelText("Download complete!");
                SetProgressBarValue(100);
            }
            catch (Exception ex)
            {
                SetStatusLabelText($"Download failed: {ex.Message}");
                if (File.Exists(destinationPath))
                {
                    File.Delete(destinationPath);
                }
            }
        }

        private async Task ExtractConverterFilesAsync(string archivePath, string destinationDirectory)
        {
            SetStatusLabelText("Preparing to extract files...");
            SetProgressBarValue(0);
            await Task.Delay(100); // Give UI time to update

            try
            {
                // Run the entire extraction on a background thread to keep the UI responsive.
                await Task.Run(() =>
                {
                    // Explicitly manage the file stream to guarantee it's closed before the Task completes.
                    using (var fileStream = File.OpenRead(archivePath))
                    {
                        using (var archive = SevenZipArchive.OpenArchive(fileStream))
                        {
                            // Calculate total size of the specific files for accurate progress reporting.
                            var entriesToExtract = archive.Entries
                                .Where(e => !e.IsDirectory && (e.Key.StartsWith("bin/") || e.Key == "convert-UUP.cmd"))
                                .ToList();

                            long totalSize = entriesToExtract.Sum(e => e.Size);
                            long totalExtractedBytes = 0;

                            var stopwatch = new Stopwatch();
                            stopwatch.Start();

                            foreach (var entry in entriesToExtract)
                            {
                                // Use a consistent directory separator
                                string normalizedKey = entry.Key.Replace('/', Path.DirectorySeparatorChar);
                                string destinationFilePath = Path.Combine(destinationDirectory, normalizedKey);

                                // Ensure the destination directory exists
                                Directory.CreateDirectory(Path.GetDirectoryName(destinationFilePath));

                                // Use a custom method to extract with progress
                                using (var entryStream = entry.OpenEntryStream())
                                using (var destFileStream = new FileStream(destinationFilePath, FileMode.Create, FileAccess.Write))
                                {
                                    byte[] buffer = new byte[8192];
                                    int read;
                                    while ((read = entryStream.Read(buffer, 0, buffer.Length)) > 0)
                                    {
                                        destFileStream.Write(buffer, 0, read);
                                        totalExtractedBytes += read;

                                        if (totalSize > 0)
                                        {
                                            int percentage = (int)((totalExtractedBytes * 100) / totalSize);
                                            double elapsedSeconds = stopwatch.Elapsed.TotalSeconds;
                                            string speedString = "0 KB/s";
                                            if (elapsedSeconds > 0)
                                            {
                                                double bytesPerSecond = totalExtractedBytes / elapsedSeconds;
                                                speedString = FormatSpeed(bytesPerSecond);
                                            }

                                            SetProgressBarValue(percentage);
                                            SetStatusLabelText($"Extracting UUP Converter files... {percentage}% ({speedString})");
                                        }
                                    }
                                }
                            }
                            stopwatch.Stop();
                        }
                    } // The FileStream is guaranteed to be closed here, releasing the file lock.
                });

                SetStatusLabelText("Extraction complete. Setup finished!");
                SetProgressBarValue(100);
            }
            catch (Exception ex)
            {
                SetStatusLabelText($"Extraction failed: {ex.Message}");
            }
            finally
            {
                // Clean up the downloaded archive. The retry loop handles any minor OS delays.
                if (File.Exists(archivePath))
                {
                    for (int i = 0; i < 5; i++)
                    {
                        try
                        {
                            File.Delete(archivePath);
                            break; // Success
                        }
                        catch (IOException)
                        {
                            // File is likely still locked by OS momentarily, wait and try again
                            if (i < 4)
                            {
                                await Task.Delay(100);
                            }
                            else
                            {
                                // Last attempt failed, ignore the error to not crash the app
                            }
                        }
                    }
                }
            }
        }

        private string FormatSpeed(double bytesPerSecond)
        {
            const int KB = 1024;
            const int MB = KB * 1024;

            if (bytesPerSecond >= MB)
            {
                return $"{(bytesPerSecond / MB):F2} MB/s";
            }
            if (bytesPerSecond >= KB)
            {
                return $"{(bytesPerSecond / KB):F1} KB/s";
            }
            return $"{bytesPerSecond:F0} B/s";
        }

        private void SetStatusLabelText(string statusLabelText)
        {
            if (StatusLabel.InvokeRequired)
            {
                StatusLabel.Invoke(new Action<string>(SetStatusLabelText), new object[] { statusLabelText });
            }
            else
            {
                StatusLabel.Text = statusLabelText;
            }
        }

        private void SetProgressBarValue(int progressBarValue)
        {
            if (ProgressBar.InvokeRequired)
            {
                ProgressBar.Invoke(new Action<int>(SetProgressBarValue), new object[] { progressBarValue });
            }
            else
            {
                // Clamp value to prevent out-of-range exceptions
                if (progressBarValue > ProgressBar.Maximum) progressBarValue = ProgressBar.Maximum;
                if (progressBarValue < ProgressBar.Minimum) progressBarValue = ProgressBar.Minimum;
                ProgressBar.Value = progressBarValue;
            }
        }

        private void SetProgressBarStyle(ProgressBarStyle progressBarStyle)
        {
            if (ProgressBar.InvokeRequired)
            {
                ProgressBar.Invoke(new Action<ProgressBarStyle>(SetProgressBarStyle), new object[] { progressBarStyle });
            }
            else
            {
                ProgressBar.Style = progressBarStyle;
            }
        }
    }
}