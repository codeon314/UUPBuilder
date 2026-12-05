using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;

namespace UUPBuilder
{
    public class PhpDictionaryConverter<TValue> : JsonConverter<Dictionary<string, TValue>>
    {
        public override Dictionary<string, TValue>? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            if (reader.TokenType == JsonTokenType.StartArray)
            {
                reader.Skip();
                return new Dictionary<string, TValue>();
            }

            if (reader.TokenType == JsonTokenType.StartObject)
            {
                var dict = new Dictionary<string, TValue>();
                using (var doc = JsonDocument.ParseValue(ref reader))
                {
                    foreach (var prop in doc.RootElement.EnumerateObject())
                    {
                        dict[prop.Name] = prop.Value.Deserialize<TValue>(options)!;
                    }
                }
                return dict;
            }

            throw new JsonException($"Expected StartObject or StartArray, got {reader.TokenType}");
        }

        public override void Write(Utf8JsonWriter writer, Dictionary<string, TValue> value, JsonSerializerOptions options)
        {
            JsonSerializer.Serialize(writer, value, options);
        }
    }

    // --- Scraper Models ---
    public class BuildInfo
    {
        public string Id { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string BuildNumber { get; set; } = string.Empty;
        public string Branch { get; set; } = string.Empty;
        public string Ring { get; set; } = string.Empty;
        public string Architecture { get; set; } = string.Empty;
        public string DateAdded { get; set; } = string.Empty;
    }

    public class ScraperState
    {
        public DateTime LastScanDate { get; set; }
    }

    // --- API Models ---
    public class LangResponse
    {
        [JsonPropertyName("response")]
        public LangResponseData? Response { get; set; }
        [JsonPropertyName("error")]
        public ErrorData? Error { get; set; }
    }

    public class LangResponseData
    {
        [JsonPropertyName("langList")]
        public List<string>? LangList { get; set; }

        [JsonPropertyName("langFancyNames")]
        [JsonConverter(typeof(PhpDictionaryConverter<string>))]
        public Dictionary<string, string>? LangFancyNames { get; set; }
    }

    public class EditionResponse
    {
        [JsonPropertyName("response")]
        public EditionResponseData? Response { get; set; }
        [JsonPropertyName("error")]
        public ErrorData? Error { get; set; }
    }

    public class EditionResponseData
    {
        [JsonPropertyName("editionList")]
        public List<string>? EditionList { get; set; }
        [JsonPropertyName("editionFancyNames")]
        [JsonConverter(typeof(PhpDictionaryConverter<string>))]
        public Dictionary<string, string>? EditionFancyNames { get; set; }
    }

    public class GetResponse
    {
        [JsonPropertyName("response")]
        public GetResponseData? Response { get; set; }
        [JsonPropertyName("jsonApiVersion")]
        public string? JsonApiVersion { get; set; }
    }

    public class GetResponseData
    {
        [JsonPropertyName("files")]
        [JsonConverter(typeof(PhpDictionaryConverter<UupFile>))]
        public Dictionary<string, UupFile>? Files { get; set; }

        [JsonPropertyName("error")]
        public string? Error { get; set; }
    }

    public class ErrorData
    {
        [JsonPropertyName("error")]
        public string? ErrorMessage { get; set; }
    }

    public class UupFile
    {
        [JsonPropertyName("sha1")]
        public string? Sha1 { get; set; }
        [JsonPropertyName("size")]
        [JsonNumberHandling(JsonNumberHandling.AllowReadingFromString)]
        public long Size { get; set; }

        [JsonPropertyName("url")]
        public string? Url { get; set; }

        [JsonPropertyName("uuid")]
        public string? Uuid { get; set; }

        [JsonIgnore]
        public string FileName { get; set; } = string.Empty;
    }

    public class AppModel
    {
        public bool Include { get; set; }
        public string PackageName { get; set; } = string.Empty;
    }

    public class ProxyInfo
    {
        [JsonPropertyName("proxy")]
        public string? ProxyUrl { get; set; }
        [JsonPropertyName("ip")]
        public string? Ip { get; set; }
        [JsonPropertyName("port")]
        public int Port { get; set; }

        [JsonPropertyName("geolocation")]
        public ProxyGeolocation? Geolocation { get; set; }
    }

    public class ProxyGeolocation
    {
        [JsonPropertyName("country")]
        public string? Country { get; set; }
        [JsonPropertyName("city")]
        public string? City { get; set; }
    }

    public class DownloadItem : INotifyPropertyChanged
    {
        private long downloadedBytes;
        private string status = "Pending";

        public string FileName { get; set; } = string.Empty;
        public long TotalBytes { get; set; }
        public string Url { get; set; } = string.Empty;

        public long DownloadedBytes
        {
            get => Interlocked.Read(ref downloadedBytes);
            set
            {
                Interlocked.Exchange(ref downloadedBytes, value);
                OnPropertyChanged();
                OnPropertyChanged(nameof(ProgressPercentage));
                OnPropertyChanged(nameof(SizeDisplay));
            }
        }

        // Thread-safe method for multi-chunked downloading
        public void AddBytes(long bytes)
        {
            Interlocked.Add(ref downloadedBytes, bytes);
            OnPropertyChanged(nameof(DownloadedBytes));
            OnPropertyChanged(nameof(ProgressPercentage));
            OnPropertyChanged(nameof(SizeDisplay));
        }

        public string Status
        {
            get => status;
            set
            {
                if (status != value)
                {
                    status = value;
                    OnPropertyChanged();
                }
            }
        }

        public int ProgressPercentage => TotalBytes == 0 ? 0 : (int)((DownloadedBytes * 100) / TotalBytes);

        public string SizeDisplay => $"{(DownloadedBytes / 1048576.0):F2} MB / {(TotalBytes / 1048576.0):F2} MB";

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}