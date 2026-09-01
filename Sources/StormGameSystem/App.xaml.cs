using System;
using System.IO;
using System.Threading;
using System.Windows;
using System.Windows.Threading;
using StormGameSystem.Services;
using StormGameSystem.Themes;

namespace StormGameSystem
{
    public partial class App : Application
    {
        private static Mutex? _singleInstanceMutex;

        protected override void OnStartup(StartupEventArgs e)
        {
            const string mutexName = @"Global\STORM_GAME_SYSTEM_SingleInstanceMutex";
            _singleInstanceMutex = new Mutex(true, mutexName, out bool createdNew);

            if (!createdNew)
            {
                NativeMethods.BringExistingInstanceToFront("STORM GAME SYSTEM");
                MessageBox.Show(
                    LocalizationService.Instance["MsgAlreadyRunning"],
                    "STORM GAME SYSTEM",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
                Shutdown();
                return;
            }

            base.OnStartup(e);
            this.DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            ThemeManager.Instance.ApplyTheme(SettingsService.Instance.Settings.Theme);
        }

        protected override void OnExit(ExitEventArgs e)
        {
            try
            {
                _singleInstanceMutex?.ReleaseMutex();
                _singleInstanceMutex?.Dispose();
            }
            catch { }
            base.OnExit(e);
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
