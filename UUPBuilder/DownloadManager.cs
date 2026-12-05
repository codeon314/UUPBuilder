// Relative Path: DownloadManager.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace UUPBuilder
{
    public static class DownloadManager
    {
        private static readonly HttpClient httpClient = new HttpClient();

        // Used to calculate speed
        private static long bytesDownloadedThisInterval = 0;

        static DownloadManager()
        {
            httpClient.DefaultRequestHeaders.Add("User-Agent", "UUPBuilder-GUI/1.0");
            httpClient.Timeout = Timeout.InfiniteTimeSpan;
        }

        public static async Task DownloadFilesAsync(List<DownloadItem> downloadItems, string destinationFolder, CancellationToken cancellationToken)
        {
            long chunkThreshold = 100 * 1024 * 1024; // 100 MB
            int maxConcurrentThreads = 4;

            var smallFiles = downloadItems
                .Where(x => x.TotalBytes < chunkThreshold)
                .OrderBy(x => x.TotalBytes)
                .ToList();
            var largeFiles = downloadItems.Where(x => x.TotalBytes >= chunkThreshold).ToList();

            using var semaphore = new SemaphoreSlim(maxConcurrentThreads);
            var smallTasks = smallFiles.Select(async item =>
            {
                await semaphore.WaitAsync(cancellationToken);
                try
                {
                    await ProcessDownloadItemAsync(item, destinationFolder, false, 1, cancellationToken);
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(smallTasks);

            foreach (var item in largeFiles)
            {
                cancellationToken.ThrowIfCancellationRequested();
                await ProcessDownloadItemAsync(item, destinationFolder, true, maxConcurrentThreads, cancellationToken);
            }
        }

        private static async Task ProcessDownloadItemAsync(DownloadItem item, string destinationFolder, bool useChunking, int numChunks, CancellationToken cancellationToken)
        {
            string filePath = Path.Combine(destinationFolder, item.FileName);

            if (File.Exists(filePath) && new FileInfo(filePath).Length == item.TotalBytes)
            {
                item.DownloadedBytes = item.TotalBytes;
                item.Status = "Completed";
                return;
            }

            item.Status = useChunking ? $"Downloading ({numChunks} Chunks)" : "Downloading";

            try
            {
                if (useChunking && item.TotalBytes > 0)
                {
                    await DownloadFileChunkedAsync(item, filePath, numChunks, cancellationToken, (bytesRead) =>
                    {
                        item.AddBytes(bytesRead);
                        Interlocked.Add(ref bytesDownloadedThisInterval, bytesRead);
                    });
                }
                else
                {
                    await DownloadSingleFileAsync(item.Url, filePath, item.TotalBytes, cancellationToken, (bytesRead) =>
                    {
                        item.AddBytes(bytesRead);
                        Interlocked.Add(ref bytesDownloadedThisInterval, bytesRead);
                    });
                }

                item.Status = "Completed";
            }
            catch (OperationCanceledException)
            {
                item.Status = "Cancelled";
                throw; // Rethrow to halt the outer process
            }
            catch (Exception ex)
            {
                item.Status = $"Error: {ex.Message}";
            }
        }

        private static async Task DownloadFileChunkedAsync(DownloadItem item, string destinationPath, int numChunks, CancellationToken cancellationToken, Action<long> onBytesRead)
        {
            long fileSize = item.TotalBytes;

            using (var fs = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
            {
                fs.SetLength(fileSize);
            }

            long chunkSize = fileSize / numChunks;
            var tasks = new List<Task>();

            for (int i = 0; i < numChunks; i++)
            {
                long start = i * chunkSize;
                long end = (i == numChunks - 1) ? fileSize - 1 : (start + chunkSize - 1);

                tasks.Add(DownloadChunkAsync(item.Url, destinationPath, start, end, cancellationToken, onBytesRead));
            }

            await Task.WhenAll(tasks);
        }

        private static async Task DownloadChunkAsync(string url, string destinationPath, long start, long end, CancellationToken cancellationToken, Action<long> onBytesRead)
        {
            int maxRetries = 3;
            for (int i = 0; i < maxRetries; i++)
            {
                long bytesReadThisAttempt = 0;
                try
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var request = new HttpRequestMessage(HttpMethod.Get, url);
                    request.Headers.Range = new System.Net.Http.Headers.RangeHeaderValue(start, end);

                    using var response = await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                    response.EnsureSuccessStatusCode();

                    using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
                    using var fileStream = new FileStream(destinationPath, FileMode.Open, FileAccess.Write, FileShare.ReadWrite, 81920, true);
                    fileStream.Seek(start, SeekOrigin.Begin);

                    var buffer = new byte[81920];
                    int bytesRead;

                    while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
                    {
                        await fileStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);
                        bytesReadThisAttempt += bytesRead;
                        onBytesRead(bytesRead);
                    }

                    break; // Success
                }
                catch (OperationCanceledException)
                {
                    throw; // Abort immediately if cancelled
                }
                catch (Exception)
                {
                    if (bytesReadThisAttempt > 0)
                    {
                        onBytesRead(-bytesReadThisAttempt);
                    }

                    if (i == maxRetries - 1) throw;
                    await Task.Delay(2000, cancellationToken);
                }
            }
        }

        private static async Task DownloadSingleFileAsync(string url, string destinationPath, long expectedSize, CancellationToken cancellationToken, Action<long> onBytesRead)
        {
            int maxRetries = 3;
            for (int i = 0; i < maxRetries; i++)
            {
                long bytesReadThisAttempt = 0;
                try
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    using var response = await httpClient.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                    response.EnsureSuccessStatusCode();

                    using var contentStream = await response.Content.ReadAsStreamAsync(cancellationToken);
                    using var fileStream = new FileStream(destinationPath, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true);

                    var buffer = new byte[81920];
                    int bytesRead;

                    while ((bytesRead = await contentStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
                    {
                        await fileStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);
                        bytesReadThisAttempt += bytesRead;
                        onBytesRead(bytesRead);
                    }

                    if (bytesReadThisAttempt == expectedSize) return;
                    else throw new Exception("File size mismatch after download.");
                }
                catch (OperationCanceledException)
                {
                    throw; // Abort immediately if cancelled
                }
                catch (Exception)
                {
                    if (bytesReadThisAttempt > 0)
                    {
                        onBytesRead(-bytesReadThisAttempt);
                    }

                    if (i == maxRetries - 1) throw;
                    await Task.Delay(2000, cancellationToken);
                }
            }
        }

        public static long GetAndResetBytesDownloadedThisInterval()
        {
            return Interlocked.Exchange(ref bytesDownloadedThisInterval, 0);
        }
    }
}