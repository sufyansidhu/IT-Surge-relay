namespace RemoteDesk.Core.Config;

/// <summary>
/// Persistent settings for the RemoteDesk Host.
/// </summary>
public sealed class HostConfiguration
{
    public string DeviceId { get; set; } = string.Empty;
    public string DeviceName { get; set; } = Environment.MachineName;
    public bool UnattendedAccessEnabled { get; set; } = true;
    public bool StartWithWindows { get; set; } = true;
    public string RelayServerUrl { get; set; } = "http://localhost:5000";
    public int ListenPort { get; set; } = 48100;
    public bool EnableClipboardSync { get; set; } = true;
    public bool AllowRemoteControl { get; set; } = true;
    public QualityProfile DefaultQuality { get; set; } = QualityProfile.Balanced;
    public int TargetFps { get; set; } = 30;
    public int MaxBitrateKbps { get; set; } = 8000;
    public bool RequirePinForPairing { get; set; } = true;
}
