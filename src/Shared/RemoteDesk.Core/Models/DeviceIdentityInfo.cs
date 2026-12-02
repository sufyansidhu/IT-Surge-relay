using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace RemoteDesk.Core.Models;

/// <summary>
/// Public metadata describing an enrolled device identity with observable presence properties.
/// </summary>
public sealed class DeviceIdentityInfo : INotifyPropertyChanged
{
    private string _deviceId = string.Empty;
    private string _deviceName = string.Empty;
    private string _publicKeyBase64 = string.Empty;
    private DateTime _createdUtc = DateTime.UtcNow;
    private DateTime? _lastSeenUtc;
    private bool _isOnline;
    private string? _operatingSystem;

    public string DeviceId
    {
        get => _deviceId;
        set { if (_deviceId != value) { _deviceId = value; OnPropertyChanged(); } }
    }

    public string DeviceName
    {
        get => _deviceName;
        set { if (_deviceName != value) { _deviceName = value; OnPropertyChanged(); } }
    }

    public string PublicKeyBase64
    {
        get => _publicKeyBase64;
        set { if (_publicKeyBase64 != value) { _publicKeyBase64 = value; OnPropertyChanged(); } }
    }

    public DateTime CreatedUtc
    {
        get => _createdUtc;
        set { if (_createdUtc != value) { _createdUtc = value; OnPropertyChanged(); } }
    }

    public DateTime? LastSeenUtc
    {
        get => _lastSeenUtc;
        set { if (_lastSeenUtc != value) { _lastSeenUtc = value; OnPropertyChanged(); } }
    }

    public bool IsOnline
    {
        get => _isOnline;
        set
        {
            if (_isOnline != value)
            {
                _isOnline = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(StatusText));
                OnPropertyChanged(nameof(StatusColorBrushHex));
                OnPropertyChanged(nameof(StatusBadgeBackgroundHex));
                OnPropertyChanged(nameof(StatusBadgeForegroundHex));
                OnPropertyChanged(nameof(PresenceSubtitle));
            }
        }
    }

    public string? OperatingSystem
    {
        get => _operatingSystem;
        set { if (_operatingSystem != value) { _operatingSystem = value; OnPropertyChanged(); } }
    }

    // Helper properties for direct binding in UI
    public string StatusText => IsOnline ? "Online & Ready" : "Offline";
    public string StatusColorBrushHex => IsOnline ? "#10B981" : "#6B7280";
    public string StatusBadgeBackgroundHex => IsOnline ? "#064E3B" : "#1F2937";
    public string StatusBadgeForegroundHex => IsOnline ? "#34D399" : "#9CA3AF";
    public string PresenceSubtitle => IsOnline ? "• Ready to Connect" : "• Offline";

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public override string ToString() => $"{DeviceName} ({DeviceId})";
}
