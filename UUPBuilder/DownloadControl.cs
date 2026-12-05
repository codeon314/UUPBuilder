// Relative Path: DownloadControl.cs
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace UUPBuilder
{
    public partial class DownloadControl : UserControl
    {
        private BindingList<DownloadItem> downloadItems = new BindingList<DownloadItem>();
        private Timer speedTimer = new Timer();
        private CancellationTokenSource? cts;

        // Event to trigger moving to Step 4
        public event Action? DownloadFinished;

        public DownloadControl()
        {
            InitializeComponent();

            dgvDownloads.AutoGenerateColumns = false;
            dgvDownloads.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "FileName", HeaderText = "File Name", FillWeight = 40 });
            dgvDownloads.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "SizeDisplay", HeaderText = "Size", FillWeight = 20 });
            dgvDownloads.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProgressPercentage", HeaderText = "Progress %", FillWeight = 15 });
            dgvDownloads.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Status", HeaderText = "Status", FillWeight = 25 });
            dgvDownloads.DataSource = downloadItems;

            speedTimer.Interval = 1000;
            speedTimer.Tick += SpeedTimer_Tick;
        }

        public async void StartDownloadAsync(List<UupFile> filesToDownload, string destinationFolder)
        {
            // Reset UI and token
            downloadItems.Clear();
            cts = new CancellationTokenSource();

            pbOverall.Value = 0;
            lblOverall.Text = "Overall Progress: 0 MB / 0 MB (0%)";
            lblSpeed.Text = "Speed: 0.00 MB/s";

            foreach (var file in filesToDownload)
            {
                downloadItems.Add(new DownloadItem
                {
                    FileName = file.FileName,
                    TotalBytes = file.Size,
                    Url = file.Url ?? string.Empty,
                    DownloadedBytes = 0,
                    Status = "Pending"
                });
            }

            speedTimer.Start();

            try
            {
                await DownloadManager.DownloadFilesAsync(downloadItems.ToList(), destinationFolder, cts.Token);

                // If we get here, download was completely successful
                speedTimer.Stop();
                DownloadFinished?.Invoke();
            }
            catch (OperationCanceledException)
            {
                speedTimer.Stop();
                // We handle UI transitions in MainForm, no extra logic needed here.
            }
            catch (Exception ex)
            {
                speedTimer.Stop();
                MessageBox.Show($"Download failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CancelDownload()
        {
            if (cts != null && !cts.IsCancellationRequested)
            {
                cts.Cancel();
            }
            speedTimer.Stop();
        }

        private void SpeedTimer_Tick(object? sender, EventArgs e)
        {
            long bytesThisSecond = DownloadManager.GetAndResetBytesDownloadedThisInterval();
            double mbPerSecond = bytesThisSecond / 1048576.0;

            long totalBytes = downloadItems.Sum(x => x.TotalBytes);
            long downloadedBytes = downloadItems.Sum(x => x.DownloadedBytes);

            int overallProgress = totalBytes == 0 ? 0 : (int)((downloadedBytes * 100) / totalBytes);

            // Cap the progress bar at 100 to prevent crashing
            if (overallProgress > 100) overallProgress = 100;

            pbOverall.Value = overallProgress;
            lblOverall.Text = $"Overall Progress: {(downloadedBytes / 1048576.0):F2} MB / {(totalBytes / 1048576.0):F2} MB ({overallProgress}%)";
            lblSpeed.Text = $"Speed: {mbPerSecond:F2} MB/s";

            dgvDownloads.Refresh();
        }
    }
}