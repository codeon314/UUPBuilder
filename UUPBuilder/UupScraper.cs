using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace UUPBuilder
{
    public static class UupScraper
    {
        private static readonly Regex BuildNumberRegex = new Regex(
            @"(?:\b10\.0\.\d{4,5}\.\d{1,5}\b|\b\d{3,4}\.\d{2,4}\.\d{2,5}\.\d{1,3}\b|\b\d{4,5}\.\d{1,5}\b|\b\d{5}\b)",
            RegexOptions.Compiled);

        private static readonly Regex BranchRegex = new Regex(
            @"\(([a-zA-Z0-9]+_[a-zA-Z0-9_]+)\)",
            RegexOptions.Compiled);

        public static readonly string DbFilePath = "builds.json";
        public static readonly string StateFilePath = "scraper_state.json";

        public static async Task<int> RunScraperAsync(IProgress<string> progress)
        {
            progress.Report("Starting UUP Dump Scraper...");

            List<BuildInfo> database = new List<BuildInfo>();

            if (File.Exists(DbFilePath))
            {
                try
                {
                    string json = await File.ReadAllTextAsync(DbFilePath);
                    database = JsonSerializer.Deserialize<List<BuildInfo>>(json) ?? new List<BuildInfo>();
                    progress.Report($"Loaded {database.Count} existing builds from database.");

                    bool dbUpdated = false;
                    foreach (var build in database)
                    {
                        bool modified = false;

                        if (string.IsNullOrEmpty(build.BuildNumber))
                        {
                            Match m = BuildNumberRegex.Match(build.Title);
                            if (m.Success) { build.BuildNumber = m.Value; modified = true; }
                        }

                        if (string.IsNullOrEmpty(build.Branch))
                        {
                            Match m = BranchRegex.Match(build.Title);
                            if (m.Success) { build.Branch = m.Groups[1].Value; modified = true; }
                        }

                        if (string.IsNullOrEmpty(build.Ring))
                        {
                            build.Ring = DetermineRing(build.Title, build.Branch, build.BuildNumber);
                            modified = true;
                        }

                        if (modified) dbUpdated = true;
                    }

                    if (dbUpdated)
                    {
                        string updatedJson = JsonSerializer.Serialize(database, new JsonSerializerOptions { WriteIndented = true });
                        await File.WriteAllTextAsync(DbFilePath, updatedJson);
                    }
                }
                catch (Exception ex)
                {
                    progress.Report($"Error loading existing database: {ex.Message}");
                }
            }

            HashSet<string> existingIds = new HashSet<string>(database.Select(b => b.Id));
            List<BuildInfo> newlyScrapedBuilds = new List<BuildInfo>();

            HttpClientHandler handler = new HttpClientHandler()
            {
                AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate
            };

            using HttpClient client = new HttpClient(handler);
            client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.Add("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8");
            client.DefaultRequestHeaders.Add("Accept-Language", "en-US,en;q=0.9");
            client.DefaultRequestHeaders.Add("Upgrade-Insecure-Requests", "1");

            int currentPage = 1;
            int maxPage = 1;
            bool stopScraping = false;
            int newBuildsCount = 0;

            while (!stopScraping)
            {
                progress.Report($"Scraping page {currentPage}{(maxPage > 1 ? $" of {maxPage}" : "")}...");

                Stopwatch sw = Stopwatch.StartNew();

                string url = $"https://uupdump.net/known.php?q=&p={currentPage}";
                HttpResponseMessage response = await client.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string html = await response.Content.ReadAsStringAsync();

                if (currentPage == 1)
                {
                    MatchCollection pageMatches = Regex.Matches(html, @"known\.php\?[^""]*?p=(\d+)");
                    foreach (Match m in pageMatches)
                    {
                        if (int.TryParse(m.Groups[1].Value, out int p))
                        {
                            if (p > maxPage) maxPage = p;
                        }
                    }
                }

                string rowPattern = @"<a href=""selectlang\.php\?id=([^""]+)"">\s*([^<]+?)\s*</a>\s*</td>\s*<td[^>]*>\s*([^<]+?)\s*</td>\s*<td[^>]*>\s*([^<]+?)\s*</td>";
                MatchCollection rowMatches = Regex.Matches(html, rowPattern);

                if (rowMatches.Count == 0)
                {
                    progress.Report("No builds found on this page. Stopping.");
                    break;
                }

                bool foundExistingOnThisPage = false;

                foreach (Match match in rowMatches)
                {
                    string id = match.Groups[1].Value.Trim();
                    string title = match.Groups[2].Value.Trim();
                    string arch = match.Groups[3].Value.Trim();
                    string date = match.Groups[4].Value.Trim();

                    if (existingIds.Contains(id))
                    {
                        foundExistingOnThisPage = true;
                        continue;
                    }

                    string buildNumber = "";
                    Match buildMatch = BuildNumberRegex.Match(title);
                    if (buildMatch.Success) buildNumber = buildMatch.Value;

                    string branch = "";
                    Match branchMatch = BranchRegex.Match(title);
                    if (branchMatch.Success) branch = branchMatch.Groups[1].Value;

                    string ring = DetermineRing(title, branch, buildNumber);

                    BuildInfo newBuild = new BuildInfo
                    {
                        Id = id,
                        Title = title,
                        BuildNumber = buildNumber,
                        Branch = branch,
                        Ring = ring,
                        Architecture = arch,
                        DateAdded = date
                    };

                    newlyScrapedBuilds.Add(newBuild);
                    existingIds.Add(id);
                    newBuildsCount++;
                }

                List<BuildInfo> combinedDatabase = new List<BuildInfo>(newlyScrapedBuilds);
                combinedDatabase.AddRange(database);

                string updatedJson = JsonSerializer.Serialize(combinedDatabase, new JsonSerializerOptions { WriteIndented = true });
                await File.WriteAllTextAsync(DbFilePath, updatedJson);

                if (foundExistingOnThisPage)
                {
                    progress.Report("Reached already known builds. Update complete.");
                    stopScraping = true;
                    break;
                }

                if (currentPage >= maxPage)
                {
                    progress.Report("Reached the last page.");
                    stopScraping = true;
                    break;
                }

                currentPage++;

                sw.Stop();
                int elapsedMs = (int)sw.ElapsedMilliseconds;
                int delayMs = 1000 - elapsedMs;

                if (delayMs > 0)
                {
                    await Task.Delay(delayMs);
                }
            }

            // Save the state
            var state = new ScraperState { LastScanDate = DateTime.Now };
            await File.WriteAllTextAsync(StateFilePath, JsonSerializer.Serialize(state));

            progress.Report($"Scrape finished! Added {newBuildsCount} new builds.");
            return newBuildsCount;
        }

        private static string DetermineRing(string title, string branch, string buildNumber)
        {
            string lowerTitle = title.ToLowerInvariant();
            string lowerBranch = branch?.ToLowerInvariant() ?? "";

            if (lowerTitle.Contains("update stack package")) return "Update Stack Package";

            int majorBuild = 0;
            if (!string.IsNullOrEmpty(buildNumber))
            {
                Match m = Regex.Match(buildNumber, @"(?:10\.0\.)?(\d{4,5})");
                if (m.Success) int.TryParse(m.Groups[1].Value, out majorBuild);
            }

            bool isInsider = lowerTitle.Contains("insider preview");

            if (isInsider)
            {
                if (lowerBranch.Contains("rs_prerelease")) return "Canary";
                if (majorBuild >= 27000) return "Canary";
                if (lowerBranch.Contains("prerelease")) return "Dev";
                if (lowerBranch == "br_release" || lowerBranch == "fe_release" || lowerBranch == "mn_release") return "Dev";
                if (majorBuild >= 26000 && majorBuild < 27000) return "Dev";
                if (lowerBranch.Contains("betaflt")) return "Beta";
                if (majorBuild == 22635) return "Beta";
                return "Beta / Release Preview";
            }
            else
            {
                if (lowerTitle.Contains("preview")) return "Release Preview / Retail (Optional)";
                return "Retail";
            }
        }
    }
}