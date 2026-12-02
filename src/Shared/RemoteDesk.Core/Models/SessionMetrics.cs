namespace RemoteDesk.Core.Models;

/// <summary>
/// Telemetry metrics for an active remote desktop session.
/// </summary>
public sealed class SessionMetrics
{
    public double RoundTripTimeMs { get; set; }
    public double Fps { get; set; }
    public double BitrateKbps { get; set; }
    public double PacketLossPercent { get; set; }
    public TransportType ActiveTransport { get; set; } = TransportType.DirectP2P;
    public QualityProfile CurrentQuality { get; set; } = QualityProfile.Balanced;
    public int SelectedMonitorIndex { get; set; }
    public int TotalMonitors { get; set; } = 1;
    public bool IsClipboardSyncActive { get; set; } = true;
    public long TotalFramesReceived { get; set; }
    public long TotalBytesReceived { get; set; }
}
