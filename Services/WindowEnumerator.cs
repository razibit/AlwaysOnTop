using System;
using System.Collections.Generic;
using System.Diagnostics;
using AlwaysOnTop.Models;
using AlwaysOnTop.Native;

namespace AlwaysOnTop.Services
{
    /// <summary>
    /// Service for enumerating all visible windows
    /// </summary>
    public class WindowEnumerator
    {
        private static readonly IntPtr _shellWindow = WindowsApi.GetShellWindow();

        /// <summary>
        /// Gets all visible top-level windows
        /// </summary>
        public List<WindowInfo> GetAllWindows()
        {
            var windows = new List<WindowInfo>();
            var currentProcess = Process.GetCurrentProcess();
            IntPtr currentProcessMainWindow = currentProcess.MainWindowHandle;

            WindowsApi.EnumWindows((hWnd, lParam) =>
            {
                if (!ShouldIncludeWindow(hWnd, currentProcessMainWindow))
                    return true;

                try
                {
                    string title = WindowsApi.GetWindowTitle(hWnd);
                    WindowsApi.GetWindowThreadProcessId(hWnd, out uint processId);

                    string processName = string.Empty;
                    try
                    {
                        using var process = Process.GetProcessById((int)processId);
                        processName = process.ProcessName;
                    }
                    catch
                    {
                        processName = "Unknown";
                    }

                    var windowInfo = new WindowInfo
                    {
                        Handle = hWnd,
                        Title = title,
                        ProcessName = processName,
                        ProcessId = processId,
                        IsAlwaysOnTop = WindowsApi.IsWindowTopmost(hWnd),
                        Priority = 0
                    };

                    windows.Add(windowInfo);
                }
                catch
                {
                    // Skip windows that cause errors
                }

                return true;
            }, IntPtr.Zero);

            return windows;
        }

        /// <summary>
        /// Determines if a window should be included in the enumeration
        /// </summary>
        private bool ShouldIncludeWindow(IntPtr hWnd, IntPtr currentProcessMainWindow)
        {
            // Skip if not a valid window
            if (!WindowsApi.IsWindow(hWnd))
                return false;

            // Skip invisible windows
            if (!WindowsApi.IsWindowVisible(hWnd))
                return false;

            // Skip our own window
            if (hWnd == currentProcessMainWindow)
                return false;

            // Skip the shell window (desktop)
            if (hWnd == _shellWindow)
                return false;

            // Skip windows without a title (usually background windows)
            string title = WindowsApi.GetWindowTitle(hWnd);
            if (string.IsNullOrWhiteSpace(title))
                return false;

            // Skip cloaked windows (e.g., on different virtual desktops)
            if (WindowsApi.IsWindowCloaked(hWnd))
                return false;

            return true;
        }

        /// <summary>
        /// Updates window information for an existing WindowInfo object
        /// </summary>
        public bool UpdateWindowInfo(WindowInfo windowInfo)
        {
            if (!WindowsApi.IsWindow(windowInfo.Handle))
                return false;

            try
            {
                windowInfo.Title = WindowsApi.GetWindowTitle(windowInfo.Handle);
                windowInfo.IsAlwaysOnTop = WindowsApi.IsWindowTopmost(windowInfo.Handle);
                windowInfo.LastUpdated = DateTime.Now;
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
