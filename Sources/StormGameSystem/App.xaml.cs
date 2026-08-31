using System;
using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace StormGameSystem
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
        }

        private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            try
            {
                string logFile = Path.Combine(Path.GetTempPath(), "StormGameSystem_Crash.log");
                File.WriteAllText(logFile, e.Exception.ToString());
                MessageBox.Show($"Ошибка выполнения программы:\n{e.Exception.Message}\n\nПодробный лог: {logFile}", "STORM GAME SYSTEM", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch { }
            e.Handled = true;
        }

        private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            try
            {
                string logFile = Path.Combine(Path.GetTempPath(), "StormGameSystem_FatalCrash.log");
                File.WriteAllText(logFile, e.ExceptionObject?.ToString() ?? "Unknown fatal error");
            }
            catch { }
        }
    }
}

