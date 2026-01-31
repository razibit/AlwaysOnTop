using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace AlwaysOnTop.Models
{
    /// <summary>
    /// Represents information about a window with priority management
    /// </summary>
    public class WindowInfo : INotifyPropertyChanged
    {
        private int _priority;
        private bool _isAlwaysOnTop;
        private bool _isSelected;
        private string _title;

        public IntPtr Handle { get; set; }

        public string Title
        {
            get => _title;
            set
            {
                _title = value;
                OnPropertyChanged();
            }
        }

        public string ProcessName { get; set; } = string.Empty;
        public uint ProcessId { get; set; }

        public int Priority
        {
            get => _priority;
            set
            {
                if (_priority != value)
                {
                    _priority = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(PriorityDisplay));
                }
            }
        }

        public bool IsAlwaysOnTop
        {
            get => _isAlwaysOnTop;
            set
            {
                if (_isAlwaysOnTop != value)
                {
                    _isAlwaysOnTop = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(StatusDisplay));
                }
            }
        }

        public bool IsSelected
        {
            get => _isSelected;
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;
                    OnPropertyChanged();
                }
            }
        }

        public string DisplayName => string.IsNullOrWhiteSpace(Title) 
            ? $"[{ProcessName}]" 
            : $"{Title} - [{ProcessName}]";

        public string PriorityDisplay => Priority > 0 ? $"Priority: {Priority}" : "Not Set";
        
        public string StatusDisplay => IsAlwaysOnTop ? "✓ Always on Top" : "Normal";

        public DateTime LastUpdated { get; set; } = DateTime.Now;

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public override bool Equals(object? obj)
        {
            return obj is WindowInfo other && Handle == other.Handle;
        }

        public override int GetHashCode()
        {
            return Handle.GetHashCode();
        }
    }
}
