namespace RemoteDesk.Protocol;

/// <summary>
/// Protocol message types for RemoteDesk binary framing.
/// </summary>
public enum MessageType : ushort
{
    None = 0,
    Handshake = 1,
    HandshakeAck = 2,
    AuthChallenge = 3,
    AuthResponse = 4,
    AuthResult = 5,
    PairingRequest = 6,
    PairingResponse = 7,
    SessionInit = 8,
    SessionReady = 9,
    FrameData = 10,
    FrameAck = 11,
    MouseEvent = 12,
    KeyboardEvent = 13,
    ClipboardEvent = 14,
    Heartbeat = 15,
    QualityChange = 16,
    MonitorSelect = 17,
    Disconnect = 18,
    ControlModeChange = 19,
    EncryptedEnvelope = 99
}

/// <summary>
/// Fixed 20-byte binary header preceding every packet.
/// [0..3]   Magic "RDSK" (0x5244534B)
/// [4..5]   Protocol Version (uint16)
/// [6..7]   Message Type (uint16)
/// [8..11]  Payload Length in bytes (uint32)
/// [12..15] Sequence Number (uint32)
/// [16..19] Reserved (uint32)
/// </summary>
public readonly record struct PacketHeader(
    ushort Version,
    MessageType Type,
    uint PayloadLength,
    uint SequenceNumber,
    uint Reserved = 0)
{
    public const uint MagicNumber = 0x5244534B; // "RDSK"
    public const int HeaderSize = 20;
    public const ushort CurrentVersion = 1;
}
