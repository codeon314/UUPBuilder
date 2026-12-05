using System.IO;
using System.Text.Json;

namespace UUPBuilder
{
    // A simple class to hold the data for serialization
    public class ConfigData
    {
        public bool UseLocalApi { get; set; }
        public bool UseProxies { get; set; }
        public int LocalPort { get; set; }
    }

    public static class GlobalConfig
    {
        private static bool _UseLocalApi = false;
        private static bool _UseProxies = false;
        private static int _LocalPort = 80;
        
        public static bool UseLocalApi
        {
            get
            {
                return _UseLocalApi;
            }
            set
            {
                _UseLocalApi = value;
                Save();
            }
        }

        public static bool UseProxies
        {
            get
            {
                return _UseProxies;
            }
            set
            {
                _UseProxies = value;
                Save();
            }
        }

        public static int LocalPort
        {
            get
            {
                return _LocalPort;
            }
            set
            {
                _LocalPort = value;
                Save();
            }
        }

        public static string ApiBaseUrl => UseLocalApi
            ? $"http://localhost:{LocalPort}"
            : "https://api.uupdump.net";

        private static readonly string FilePath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "config_global.json");

        public static void Save()
        {
            var data = new ConfigData
            {
                UseLocalApi = _UseLocalApi,
                UseProxies = _UseProxies,
                LocalPort = _LocalPort
            };

            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(FilePath, json);
        }

        public static void Load()
        {
            if (!File.Exists(FilePath)) return;

            try
            {
                string json = File.ReadAllText(FilePath);
                var data = JsonSerializer.Deserialize<ConfigData>(json);

                if (data != null)
                {
                    _UseLocalApi = data.UseLocalApi;
                    _UseProxies = data.UseProxies;
                    _LocalPort = data.LocalPort > 0 ? data.LocalPort : 80;
                }
            }
            catch
            {
            }
        }
    }
}
