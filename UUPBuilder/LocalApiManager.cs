using System;
using System.Diagnostics;
using System.IO;

namespace UUPBuilder
{
    public static class LocalApiManager
    {
        private static Process? phpProcess;

        public static void Start()
        {
            if (phpProcess != null && !phpProcess.HasExited)
                return;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string phpExePath = Path.Combine(baseDir, "bin", "php", "php.exe");
            string apiFolderPath = Path.Combine(baseDir, "bin", "json-api");

            if (!File.Exists(phpExePath))
            {
                throw new FileNotFoundException($"PHP executable not found at: {phpExePath}");
            }

            if (!Directory.Exists(apiFolderPath))
            {
                throw new DirectoryNotFoundException($"JSON API folder not found at: {apiFolderPath}");
            }

            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = phpExePath,
                // Binding to 127.0.0.1 prevents the Windows Firewall prompt
                Arguments = $"-S 127.0.0.1:{GlobalConfig.LocalPort} -t \"{apiFolderPath}\"",
                UseShellExecute = false,
                CreateNoWindow = true,
                WindowStyle = ProcessWindowStyle.Hidden
            };

            phpProcess = new Process { StartInfo = psi };
            phpProcess.Start();
        }

        public static void Stop()
        {
            if (phpProcess != null && !phpProcess.HasExited)
            {
                try
                {
                    phpProcess.Kill();
                    phpProcess.Dispose();
                }
                catch
                {
                    // Ignore errors if the process is already dead
                }
            }
        }
    }
}