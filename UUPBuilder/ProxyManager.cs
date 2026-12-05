using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using HtmlDocument = HtmlAgilityPack.HtmlDocument;

namespace UUPBuilder
{
    public static class ProxyManager
    {
        private const string ProxyListUrl = "https://cdn.jsdelivr.net/gh/proxifly/free-proxy-list@main/proxies/protocols/https/data.json";
        private const string WorkingProxiesCacheFile = "working_proxies.json";

        private static List<ProxyInfo> proxies = new List<ProxyInfo>();
        private static List<ProxyInfo> workingProxies = new List<ProxyInfo>();
        private static readonly Random random = new Random();

        // Lock object for thread-safe list additions
        private static readonly object listLock = new object();

        public class FreeProxyInfo
        {
            public string IpAddress { get; set; }
            public string Port { get; set; }
            public string IpPort => $"{IpAddress}:{Port}";
            public string Code { get; set; }
            public string Country { get; set; }
            public string Anonymity { get; set; }
            public string Google { get; set; }
            public string Https { get; set; }
            public string LastChecked { get; set; }

            public override string ToString()
            {
                return $"IP:Port: {IpPort,-22} | Code: {Code,-3} | Country: {Country,-15} | Anonymity: {Anonymity,-15} | Google: {Google,-4} | Https: {Https,-4} | Last Checked: {LastChecked}";
            }
        }

        private static async Task ScrapePublicProxies()
        {
            HttpClientHandler handler = new HttpClientHandler()
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };

            HttpClient client = new HttpClient(handler);
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
            client.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");
            client.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Chromium\";v=\"122\", \"Not(A:Brand\";v=\"24\", \"Google Chrome\";v=\"122\"");
            client.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
            client.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");
            client.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
            client.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
            client.DefaultRequestHeaders.Add("Sec-Fetch-Site", "none");
            client.DefaultRequestHeaders.Add("Sec-Fetch-User", "?1");
            client.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");

            string url1 = $"https://free-proxy-list.net/en/us-proxy.html";
            HttpResponseMessage response1 = await client.GetAsync(url1);
            response1.EnsureSuccessStatusCode();
            string html1 = await response1.Content.ReadAsStringAsync();

            List<FreeProxyInfo> freeProxies = ParseProxies(html1);
            List<FreeProxyInfo> freeHttpsProxies = new List<FreeProxyInfo>();
            foreach (FreeProxyInfo inf in freeProxies)
            {
                if (inf.Https == "yes")
                {
                    freeHttpsProxies.Add(inf);
                }
            }

            string url2 = $"https://api.proxyscrape.com/v4/free-proxy-list/get?request=display_proxies&protocol=https&proxy_format=protocolipport&format=text&timeout=20000";
            HttpResponseMessage response2 = await client.GetAsync(url2);
            response2.EnsureSuccessStatusCode();
            string html2 = await response2.Content.ReadAsStringAsync();
            string[] lines = html2.Split(Environment.NewLine);
            List<FreeProxyInfo> proxyScrapeLines = new List<FreeProxyInfo>();
            foreach (string line in lines)
            {
                if (!line.StartsWith("socks4"))
                {
                    string valu = line.Replace("http://", string.Empty);
                    if (valu != string.Empty && valu != null)
                    {
                        string[] ipPortParts = valu.Split(':');
                        FreeProxyInfo inf = new FreeProxyInfo();
                        inf.IpAddress = ipPortParts[0];
                        inf.Port = ipPortParts[1];

                        proxyScrapeLines.Add(inf);
                    }
                }
            }

            List<FreeProxyInfo> infosToConvert = new List<FreeProxyInfo>();
            infosToConvert.AddRange(freeHttpsProxies);
            infosToConvert.AddRange(proxyScrapeLines);

            List<ProxyInfo> newProxies = new List<ProxyInfo>();
            foreach (FreeProxyInfo inf in infosToConvert)
            {
                if (inf.IpAddress.Contains("socks5")) continue;

                ProxyInfo proxInf = new ProxyInfo();
                proxInf.ProxyUrl = $"http://{inf.IpAddress}:{inf.Port}";
                proxInf.Ip = inf.IpAddress;
                proxInf.Port = int.Parse(inf.Port);
                if (inf.Country != null && inf.Country != string.Empty)
                {
                    ProxyGeolocation proxyGeolocation = new ProxyGeolocation();
                    proxyGeolocation.Country = inf.Country;

                    proxInf.Geolocation = proxyGeolocation;
                }
                newProxies.Add(proxInf);
            }

            proxies.AddRange(newProxies);
        }

        static List<FreeProxyInfo> ParseProxies(string html)
        {
            List<FreeProxyInfo> proxyList = new List<FreeProxyInfo>();

            HtmlDocument doc = new HtmlDocument();
            doc.LoadHtml(html);

            HtmlNodeCollection rows = doc.DocumentNode.SelectNodes("//div[contains(@class, 'fpl-list')]//table/tbody/tr");

            if (rows != null)
            {
                foreach (HtmlNode row in rows)
                {
                    HtmlNodeCollection cols = row.SelectNodes("td");

                    if (cols != null && cols.Count >= 8)
                    {
                        FreeProxyInfo proxy = new FreeProxyInfo
                        {
                            IpAddress = cols[0].InnerText.Trim(),
                            Port = cols[1].InnerText.Trim(),
                            Code = cols[2].InnerText.Trim(),
                            Country = cols[3].InnerText.Trim(),
                            Anonymity = cols[4].InnerText.Trim(),
                            Google = cols[5].InnerText.Trim(),
                            Https = cols[6].InnerText.Trim(),
                            LastChecked = cols[7].InnerText.Trim()
                        };

                        proxyList.Add(proxy);
                    }
                }
            }

            return proxyList;
        }

        public static async Task InitializeAsync(Action<string> onStatusUpdate, Action<int> onStatusProgUpdate)
        {
            // 1. Check if we have a cached list of working proxies
            if (File.Exists(WorkingProxiesCacheFile))
            {
                try
                {
                    string json = await File.ReadAllTextAsync(WorkingProxiesCacheFile);
                    var cachedProxies = JsonSerializer.Deserialize<List<ProxyInfo>>(json);

                    if (cachedProxies != null && cachedProxies.Count > 0)
                    {
                        workingProxies = cachedProxies;
                        onStatusUpdate?.Invoke($"Loaded {workingProxies.Count} working proxies from cache.");
                        return; // Skip the full scrape and scan
                    }
                }
                catch
                {
                    // If deserialization fails, ignore and proceed to full scan
                }
            }

            // 2. If no cache, perform full scrape and scan
            await ScrapePublicProxies();

            try
            {
                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("User-Agent", "UUPBuilder-GUI/1.0");
                var response = await client.GetStringAsync(ProxyListUrl);
                proxies.AddRange(JsonSerializer.Deserialize<List<ProxyInfo>>(response));

                int workingProxyCount = 0;
                int nonWorkingProxyCount = 0;
                int testedCount = 0;
                int totalProxies = proxies.Count;

                // Use a SemaphoreSlim to limit concurrent tests to 16 at a time
                using var semaphore = new SemaphoreSlim(16);

                var tasks = proxies.Select(async proxyInfo =>
                {
                    await semaphore.WaitAsync();
                    try
                    {
                        bool isWorking = await TestSingleProxyAsync(proxyInfo);

                        if (isWorking)
                        {
                            // Thread-safe increment
                            Interlocked.Increment(ref workingProxyCount);

                            // Thread-safe list addition
                            lock (listLock)
                            {
                                workingProxies.Add(proxyInfo);
                            }
                        }
                        else
                        {
                            // Thread-safe increment
                            Interlocked.Increment(ref nonWorkingProxyCount);
                        }

                        // Thread-safe increment and read for the UI update
                        int currentTested = Interlocked.Increment(ref testedCount);
                        int currentWorking = Volatile.Read(ref workingProxyCount);
                        int currentNonWorking = Volatile.Read(ref nonWorkingProxyCount);

                        double percentage = Math.Round(((double)currentTested / (double)totalProxies) * 100.0, 2);

                        onStatusUpdate?.Invoke($"Proxies Tested: {currentTested} / {totalProxies} %{percentage}, Working Proxies: {currentWorking}, Non-Working Proxies: {currentNonWorking}");

                        onStatusProgUpdate?.Invoke((int)percentage);
                    }
                    finally
                    {
                        semaphore.Release();
                    }
                });

                // Wait for all 1400+ proxy tests to finish
                await Task.WhenAll(tasks);

                // 3. Save the working proxies to cache for next time
                if (workingProxies.Count > 0)
                {
                    try
                    {
                        string json = JsonSerializer.Serialize(workingProxies, new JsonSerializerOptions { WriteIndented = true });
                        await File.WriteAllTextAsync(WorkingProxiesCacheFile, json);
                    }
                    catch
                    {
                        // Ignore save errors
                    }
                }
            }
            catch (Exception)
            {
                // Fallback to direct connection
            }
        }

        private static HttpClient CreateDirectClient()
        {
            HttpClientHandler handler = new HttpClientHandler()
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };
            var directClient = new HttpClient(handler);
            directClient.Timeout = TimeSpan.FromSeconds(60);
            directClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
            directClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml,application/json;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
            directClient.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");
            directClient.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Chromium\";v=\"122\", \"Not(A:Brand\";v=\"24\", \"Google Chrome\";v=\"122\"");
            directClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
            directClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");
            directClient.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
            directClient.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
            directClient.DefaultRequestHeaders.Add("Sec-Fetch-Site", "none");
            directClient.DefaultRequestHeaders.Add("Sec-Fetch-User", "?1");
            directClient.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");
            return directClient;
        }

        public static async Task<HttpClient> GetWorkingClientAsync(Action<string> onStatusUpdate, bool forceRemote = false)
        {
            if (GlobalConfig.UseLocalApi && !forceRemote)
            {
                onStatusUpdate?.Invoke("Using Local API (Direct Connection).");
                return CreateDirectClient();
            }

            if (!GlobalConfig.UseProxies)
            {
                onStatusUpdate?.Invoke("Using Remote API (Direct Connection).");
                return CreateDirectClient();
            }

            if (workingProxies.Count == 0)
            {
                await InitializeAsync(onStatusUpdate, null);
            }

            // Safety check: If we tested all proxies and NONE of them worked, fallback to direct connection
            if (workingProxies.Count > 0)
            {
                int idx = random.Next(0, workingProxies.Count);
                ProxyInfo prox = workingProxies[idx];

                while (await TestSingleProxyAsync(prox) == false)
                {
                    if (workingProxies.Contains(prox))
                    {
                        workingProxies.Remove(prox);
                        if (workingProxies.Count == 0)
                        {
                            // If we burned through all cached proxies, delete the cache file so we do a fresh scrape next time
                            if (File.Exists(WorkingProxiesCacheFile))
                            {
                                File.Delete(WorkingProxiesCacheFile);
                            }
                            await InitializeAsync(onStatusUpdate, null);
                        }

                        if (workingProxies.Count == 0)
                        {
                            prox = null;
                            break;
                        }
                    }
                    idx = random.Next(0, workingProxies.Count);
                    prox = workingProxies[idx];
                }

                if (workingProxies.Count != 0 && prox != null)
                {
                    var webProxy = new WebProxy(prox.ProxyUrl);

                    var finalHandler = new HttpClientHandler
                    {
                        AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                        Proxy = webProxy,
                        UseProxy = true,
                        ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
                    };
                    var finalClient = new HttpClient(finalHandler);
                    finalClient.Timeout = TimeSpan.FromSeconds(30);
                    finalClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
                    finalClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml,application/json;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
                    finalClient.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");
                    finalClient.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Chromium\";v=\"122\", \"Not(A:Brand\";v=\"24\", \"Google Chrome\";v=\"122\"");
                    finalClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
                    finalClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");
                    finalClient.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
                    finalClient.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
                    finalClient.DefaultRequestHeaders.Add("Sec-Fetch-Site", "none");
                    finalClient.DefaultRequestHeaders.Add("Sec-Fetch-User", "?1");
                    finalClient.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");

                    string statusStr = $"Using proxy: {prox.Ip}:{prox.Port}";
                    if (prox.Geolocation != null)
                    {
                        if (prox.Geolocation.Country != null && prox.Geolocation.Country != string.Empty)
                        {
                            statusStr += $", Country: {prox.Geolocation.Country}";
                        }
                    }
                    onStatusUpdate?.Invoke(statusStr);

                    return finalClient;
                }
            }

            onStatusUpdate?.Invoke("All proxies failed. Falling back to direct connection.");
            return CreateDirectClient();
        }

        private static async Task<bool> TestSingleProxyAsync(ProxyInfo proxyInfo)
        {
            if (string.IsNullOrEmpty(proxyInfo.ProxyUrl) || string.IsNullOrEmpty(proxyInfo.Ip)) return false;

            var webProxy = new WebProxy(proxyInfo.ProxyUrl);

            var handler = new HttpClientHandler
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
                Proxy = webProxy,
                UseProxy = true,
                ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
            };

            using var testClient = new HttpClient(handler);
            testClient.Timeout = TimeSpan.FromSeconds(5);
            testClient.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
            testClient.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
            testClient.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");
            testClient.DefaultRequestHeaders.Add("Sec-Ch-Ua", "\"Chromium\";v=\"122\", \"Not(A:Brand\";v=\"24\", \"Google Chrome\";v=\"122\"");
            testClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Mobile", "?0");
            testClient.DefaultRequestHeaders.Add("Sec-Ch-Ua-Platform", "\"Windows\"");
            testClient.DefaultRequestHeaders.Add("Sec-Fetch-Dest", "document");
            testClient.DefaultRequestHeaders.Add("Sec-Fetch-Mode", "navigate");
            testClient.DefaultRequestHeaders.Add("Sec-Fetch-Site", "none");
            testClient.DefaultRequestHeaders.Add("Sec-Fetch-User", "?1");
            testClient.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");

            try
            {
                var response = await testClient.GetStringAsync("https://api.uupdump.net/index.php");

                if (response.Contains("\"apiVersion\""))
                {
                    testClient.Dispose();
                    return true;
                }
            }
            catch
            {
                testClient.Dispose();
                return false;
            }

            testClient.Dispose();
            return false;
        }
    }
}