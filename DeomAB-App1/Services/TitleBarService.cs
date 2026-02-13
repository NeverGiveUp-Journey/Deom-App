using System;
using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace DeomAB_App1.Services
{
    public class TitleBarService
    {
        // DWMWA constants
        private const int DWMWA_CAPTION_COLOR = 35;
        private const int DWMWA_TEXT_COLOR = 36;

        public void ApplyTheme(bool isDark, string captionHex)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                return;

            try
            {
                IntPtr hwnd = IntPtr.Zero;

                var lifetime = Application.Current?.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
                var mainWindow = lifetime?.MainWindow;

                if (mainWindow != null)
                {
                    hwnd = GetHwndFromWindow(mainWindow);
                }

                if (hwnd == IntPtr.Zero)
                {
                    hwnd = System.Diagnostics.Process.GetCurrentProcess().MainWindowHandle;
                }

                if (hwnd == IntPtr.Zero)
                {
                    hwnd = FindTopLevelWindowForCurrentProcess();
                }

                if (hwnd == IntPtr.Zero)
                    return;

                uint captionColor = HexToColorRef(captionHex);
                uint textColor = isDark ? HexToColorRef("#FFFFFF") : HexToColorRef("#000000");

                DwmSetWindowAttribute(hwnd, DWMWA_CAPTION_COLOR, ref captionColor, sizeof(uint));
                DwmSetWindowAttribute(hwnd, DWMWA_TEXT_COLOR, ref textColor, sizeof(uint));
            }
            catch
            {
                // best-effort; swallow errors
            }
        }

        private static uint HexToColorRef(string hex)
        {
            if (string.IsNullOrWhiteSpace(hex)) return 0;
            hex = hex.Trim();
            if (hex.StartsWith("#")) hex = hex.Substring(1);
            if (hex.Length == 6)
            {
                byte r = Convert.ToByte(hex.Substring(0, 2), 16);
                byte g = Convert.ToByte(hex.Substring(2, 2), 16);
                byte b = Convert.ToByte(hex.Substring(4, 2), 16);
                // COLORREF is 0x00bbggrr
                return (uint)(b << 16 | g << 8 | r);
            }
            return 0;
        }

        private static IntPtr GetHwndFromWindow(object window)
        {
            if (window == null) return IntPtr.Zero;
            try
            {
                var platformImplProp = window.GetType().GetProperty("PlatformImpl");
                var platformImpl = platformImplProp?.GetValue(window, null);
                if (platformImpl == null) return IntPtr.Zero;

                var handleProp = platformImpl.GetType().GetProperty("Handle");
                var platformHandle = handleProp?.GetValue(platformImpl, null);
                if (platformHandle == null) return IntPtr.Zero;

                var innerHandleProp = platformHandle.GetType().GetProperty("Handle");
                var hwndObj = innerHandleProp?.GetValue(platformHandle, null);
                if (hwndObj is IntPtr hwnd)
                    return hwnd;

                // fallback if it's a numeric type
                if (hwndObj is long l) return new IntPtr(l);
                if (hwndObj is int i) return new IntPtr(i);

                return IntPtr.Zero;
            }
            catch
            {
                return IntPtr.Zero;
            }
        }

        private static IntPtr FindTopLevelWindowForCurrentProcess()
        {
            IntPtr found = IntPtr.Zero;
            uint pid = (uint)System.Diagnostics.Process.GetCurrentProcess().Id;

            bool Callback(IntPtr hWnd, IntPtr lParam)
            {
                GetWindowThreadProcessId(hWnd, out uint windowPid);
                if (windowPid == pid && IsWindowVisible(hWnd))
                {
                    found = hWnd;
                    return false; // stop enumeration
                }
                return true; // continue
            }

            EnumWindows(Callback, IntPtr.Zero);
            return found;
        }

        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int dwAttribute, ref uint pvAttribute, int cbAttribute);
    }
}
