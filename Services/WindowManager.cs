using System;
using System.Collections.Generic;
using System.Linq;
using System.Timers;
using AlwaysOnTop.Models;
using AlwaysOnTop.Native;

namespace AlwaysOnTop.Services
{
    /// <summary>
    /// Manages window Z-order and always-on-top behavior with priority ranking
    /// </summary>
    public class WindowManager : IDisposable
    {
        private readonly WindowEnumerator _enumerator;
        private readonly List<WindowInfo> _managedWindows;
        private readonly Timer _monitorTimer;
        private readonly object _lockObject = new object();

        public WindowManager()
        {
            _enumerator = new WindowEnumerator();
            _managedWindows = new List<WindowInfo>();

            // Monitor timer to maintain Z-order
            _monitorTimer = new Timer(500); // Check every 500ms
            _monitorTimer.Elapsed += OnMonitorTimerElapsed;
        }

        /// <summary>
        /// Starts background monitoring of managed windows
        /// </summary>
        public void StartMonitoring()
        {
            _monitorTimer.Start();
        }

        /// <summary>
        /// Stops background monitoring
        /// </summary>
        public void StopMonitoring()
        {
            _monitorTimer.Stop();
        }

        /// <summary>
        /// Adds a window to be managed with always-on-top behavior
        /// </summary>
        public bool AddManagedWindow(WindowInfo window, int priority)
        {
            lock (_lockObject)
            {
                // Remove if already exists
                _managedWindows.RemoveAll(w => w.Handle == window.Handle);

                window.Priority = priority;
                window.IsAlwaysOnTop = true;
                _managedWindows.Add(window);

                // Apply the topmost flag
                return WindowsApi.SetWindowTopmost(window.Handle, true);
            }
        }

        /// <summary>
        /// Removes a window from management
        /// </summary>
        public bool RemoveManagedWindow(WindowInfo window)
        {
            lock (_lockObject)
            {
                _managedWindows.RemoveAll(w => w.Handle == window.Handle);
                window.IsAlwaysOnTop = false;
                window.Priority = 0;

                // Remove topmost flag
                return WindowsApi.SetWindowTopmost(window.Handle, false);
            }
        }

        /// <summary>
        /// Updates priorities for multiple windows and re-applies Z-order
        /// </summary>
        public void UpdatePriorities(IEnumerable<WindowInfo> windows)
        {
            lock (_lockObject)
            {
                foreach (var window in windows)
                {
                    var managed = _managedWindows.FirstOrDefault(w => w.Handle == window.Handle);
                    if (managed != null)
                    {
                        managed.Priority = window.Priority;
                    }
                }

                EnforceZOrder();
            }
        }

        /// <summary>
        /// Enforces the Z-order based on priority rankings
        /// Priority 1 = highest (on top), Priority 2 = below Priority 1, etc.
        /// </summary>
        public void EnforceZOrder()
        {
            lock (_lockObject)
            {
                // Remove invalid windows
                _managedWindows.RemoveAll(w => !WindowsApi.IsWindow(w.Handle));

                if (_managedWindows.Count == 0)
                    return;

                // Sort by priority (lower number = higher priority = on top)
                var sortedWindows = _managedWindows
                    .Where(w => w.Priority > 0)
                    .OrderBy(w => w.Priority)
                    .ToList();

                if (sortedWindows.Count == 0)
                    return;

                // First, ensure all windows have the topmost flag
                foreach (var window in sortedWindows)
                {
                    if (!WindowsApi.IsWindowTopmost(window.Handle))
                    {
                        WindowsApi.SetWindowTopmost(window.Handle, true);
                    }
                }

                // Now arrange them in order using SetWindowPos
                // We need to position them from bottom to top of our priority stack
                // The lowest priority (highest number) goes first
                for (int i = sortedWindows.Count - 1; i >= 0; i--)
                {
                    var window = sortedWindows[i];
                    
                    // Position this window as topmost
                    // This ensures they stack correctly relative to each other
                    WindowsApi.SetWindowPos(
                        window.Handle,
                        WindowsApi.HWND_TOPMOST,
                        0, 0, 0, 0,
                        WindowsApi.SWP_NOMOVE | WindowsApi.SWP_NOSIZE | WindowsApi.SWP_NOACTIVATE
                    );
                }

                // Now go through in priority order and ensure stacking
                for (int i = 0; i < sortedWindows.Count - 1; i++)
                {
                    var higherPriorityWindow = sortedWindows[i];
                    
                    // Bring to front in priority order
                    WindowsApi.SetWindowPos(
                        higherPriorityWindow.Handle,
                        IntPtr.Zero,
                        0, 0, 0, 0,
                        WindowsApi.SWP_NOMOVE | WindowsApi.SWP_NOSIZE | 
                        WindowsApi.SWP_NOACTIVATE | 0x0004 // HWND_TOP
                    );
                }
            }
        }

        /// <summary>
        /// Gets all currently managed windows
        /// </summary>
        public IReadOnlyList<WindowInfo> GetManagedWindows()
        {
            lock (_lockObject)
            {
                return _managedWindows.ToList();
            }
        }

        /// <summary>
        /// Gets the next available priority number
        /// </summary>
        public int GetNextPriority()
        {
            lock (_lockObject)
            {
                if (_managedWindows.Count == 0)
                    return 1;

                return _managedWindows.Max(w => w.Priority) + 1;
            }
        }

        /// <summary>
        /// Clears all managed windows and removes topmost flags
        /// </summary>
        public void ClearAll()
        {
            lock (_lockObject)
            {
                foreach (var window in _managedWindows.ToList())
                {
                    WindowsApi.SetWindowTopmost(window.Handle, false);
                    window.IsAlwaysOnTop = false;
                    window.Priority = 0;
                }
                _managedWindows.Clear();
            }
        }

        private void OnMonitorTimerElapsed(object? sender, ElapsedEventArgs e)
        {
            try
            {
                lock (_lockObject)
                {
                    // Remove windows that no longer exist
                    var invalidWindows = _managedWindows
                        .Where(w => !WindowsApi.IsWindow(w.Handle))
                        .ToList();

                    foreach (var window in invalidWindows)
                    {
                        _managedWindows.Remove(window);
                    }

                    // Check if any managed window lost its topmost status
                    bool needsReordering = false;
                    foreach (var window in _managedWindows)
                    {
                        if (!WindowsApi.IsWindowTopmost(window.Handle))
                        {
                            needsReordering = true;
                            break;
                        }
                    }

                    if (needsReordering)
                    {
                        EnforceZOrder();
                    }
                }
            }
            catch
            {
                // Suppress errors in background thread
            }
        }

        public void Dispose()
        {
            _monitorTimer?.Dispose();
        }
    }
}
