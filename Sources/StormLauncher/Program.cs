using System;
using System.Diagnostics;
using System.IO;
using System.Threading;

namespace StormLauncher
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            string appDir = AppDomain.CurrentDomain.BaseDirectory;
            string targetExe = Path.Combine(appDir, "StormGameSystem.exe");

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "schtasks.exe",
                    Arguments = "/run /tn \"STORM_GAME_SYSTEM\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                using var p = Process.Start(psi);
                p?.WaitForExit(2000);

                Thread.Sleep(300);
                if (Process.GetProcessesByName("StormGameSystem").Length > 0)
                {
                    return;
                }
            }
            catch { }

            try
            {
                if (File.Exists(targetExe))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = targetExe,
                        WorkingDirectory = appDir,
                        UseShellExecute = true
                    });
                }
            }
            catch { }
        }
    }
}
