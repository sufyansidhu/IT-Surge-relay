namespace RemoteDesk.Core;

/// <summary>
/// Defines the explicit connection states for the remote session state machine.
/// </summary>
public enum ConnectionState
{
    Disconnected = 0,
    Connecting = 1,
    Authenticating = 2,
    Negotiating = 3,
    Connected = 4,
    Reconnecting = 5,
    Failed = 6
}

/// <summary>
/// Video and stream quality profiles for adaptive streaming.
/// </summary>
public enum QualityProfile
{
    Auto = 0,
    Low = 1,
    Balanced = 2,
    High = 3,
    Lossless = 4
}

/// <summary>
/// Indicates the active transport route between Host and Viewer.
/// </summary>
public enum TransportType
{
    DirectP2P = 0,
    Relay = 1
}

/// <summary>
/// Status of unattended remote access on the Host.
/// </summary>
public enum UnattendedAccessStatus
{
    Disabled = 0,
    Enabled = 1
}
