using System;
using System.Runtime.InteropServices;

namespace StormGameSystem.Services
{
    public static class NativeMethods
    {
        private const int SW_RESTORE = 9;
        private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern IntPtr FindWindow(string? lpClassName, string? lpWindowName);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool ShowWindowAsync(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("dwmapi.dll")]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        public static void BringExistingInstanceToFront(string partialOrFullTitle)
        {
            try
            {
                var processes = System.Diagnostics.Process.GetProcessesByName("StormGameSystem");
                int currentId = System.Diagnostics.Process.GetCurrentProcess().Id;

                foreach (var proc in processes)
                {
                    if (proc.Id != currentId && proc.MainWindowHandle != IntPtr.Zero)
                    {
                        ShowWindowAsync(proc.MainWindowHandle, SW_RESTORE);
                        SetForegroundWindow(proc.MainWindowHandle);
                        return;
                    }
                }

                IntPtr hWnd = FindWindow(null, partialOrFullTitle);
                if (hWnd != IntPtr.Zero)
                {
                    ShowWindowAsync(hWnd, SW_RESTORE);
                    SetForegroundWindow(hWnd);
                }
            }
            catch { }
        }

        public static void SetWindowImmersiveDarkMode(IntPtr hWnd, bool enabled)
        {
            if (hWnd == IntPtr.Zero) return;
            try
            {
                int darkMode = enabled ? 1 : 0;
                DwmSetWindowAttribute(hWnd, DWMWA_USE_IMMERSIVE_DARK_MODE, ref darkMode, sizeof(int));
            }
            catch { }
        }
    }
}
