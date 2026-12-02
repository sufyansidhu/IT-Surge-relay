namespace RemoteDesk.Core.Config;

/// <summary>
/// Persistent settings for the RemoteDesk Viewer.
/// </summary>
public sealed class ViewerConfiguration
{
    public string ViewerId { get; set; } = string.Empty;
    public string ViewerName { get; set; } = Environment.MachineName;
    public string RelayServerUrl { get; set; } = "http://localhost:5000";
    public bool EnableClipboardSync { get; set; } = true;
    public QualityProfile PreferredQuality { get; set; } = QualityProfile.Auto;
    public bool AutoReconnect { get; set; } = true;
    public int ReconnectMaxAttempts { get; set; } = 10;
    public int ReconnectInitialDelayMs { get; set; } = 1000;
    public int ReconnectMaxDelayMs { get; set; } = 30000;
    public bool FullscreenByDefault { get; set; } = false;
    public bool SmoothScaling { get; set; } = true;
}

/// <summary>
/// Shared network and STUN/TURN configuration.
/// </summary>
public sealed class NetworkConfiguration
{
    public string[] StunServers { get; set; } =
    [
        "stun.l.google.com:19302",
        "stun1.l.google.com:19302",
        "stun2.l.google.com:19302"
    ];

    public int ConnectionTimeoutMs { get; set; } = 10000;
    public int KeepAliveIntervalSeconds { get; set; } = 5;
    public int MaxMissedKeepAlives { get; set; } = 3;
}
