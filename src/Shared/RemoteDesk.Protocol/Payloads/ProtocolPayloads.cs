using System.Text.Json.Serialization;

namespace RemoteDesk.Protocol.Payloads;

public sealed class HandshakePayload
{
    public string ClientId { get; set; } = string.Empty;
    public string ClientName { get; set; } = string.Empty;
    public string EphemeralPublicKeyBase64 { get; set; } = string.Empty;
    public string IdentityPublicKeyBase64 { get; set; } = string.Empty;
    public string NonceBase64 { get; set; } = string.Empty;
    public bool ViewOnly { get; set; }
}

public sealed class ControlModePayload
{
    public bool ViewOnly { get; set; }
}

public sealed class AuthChallengePayload
{
    public string ChallengeNonceBase64 { get; set; } = string.Empty;
    public string EphemeralPublicKeyBase64 { get; set; } = string.Empty;
    public long TimestampUtc { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}

public sealed class AuthResponsePayload
{
    public string ClientId { get; set; } = string.Empty;
    public string SignatureBase64 { get; set; } = string.Empty;
    public string EphemeralPublicKeyBase64 { get; set; } = string.Empty;
}

public sealed class PairingRequestPayload
{
    public string ViewerId { get; set; } = string.Empty;
    public string ViewerName { get; set; } = string.Empty;
    public string ViewerPublicKeyBase64 { get; set; } = string.Empty;
    public string PairingCode { get; set; } = string.Empty;
}

public sealed class PairingResponsePayload
{
    public bool Success { get; set; }
    public string? ErrorMessage { get; set; }
    public string HostId { get; set; } = string.Empty;
    public string HostName { get; set; } = string.Empty;
    public string HostPublicKeyBase64 { get; set; } = string.Empty;
    public string ConfirmationHashBase64 { get; set; } = string.Empty;
}

public sealed class FrameHeaderPayload
{
    public int MonitorIndex { get; set; }
    public uint FrameIndex { get; set; }
    public int DisplayWidth { get; set; }
    public int DisplayHeight { get; set; }
    public int TileX { get; set; }
    public int TileY { get; set; }
    public int TileWidth { get; set; }
    public int TileHeight { get; set; }
    public bool IsKeyFrame { get; set; }
    public byte QualityProfile { get; set; }
}

public enum MouseAction : byte
{
    Move = 0,
    LeftDown = 1,
    LeftUp = 2,
    RightDown = 3,
    RightUp = 4,
    MiddleDown = 5,
    MiddleUp = 6,
    VerticalWheel = 7,
    HorizontalWheel = 8
}

public sealed class MouseEventPayload
{
    public MouseAction Action { get; set; }
    public double NormalizedX { get; set; } // 0.0 to 1.0
    public double NormalizedY { get; set; } // 0.0 to 1.0
    public int WheelDelta { get; set; }
    public int MonitorIndex { get; set; }
}

public sealed class KeyboardEventPayload
{
    public ushort VirtualKeyCode { get; set; }
    public ushort ScanCode { get; set; }
    public bool IsKeyDown { get; set; }
    public bool IsExtendedKey { get; set; }
}

public sealed class ClipboardPayload
{
    public string Format { get; set; } = "text/plain";
    public string Text { get; set; } = string.Empty;
}

public sealed class EncryptedEnvelopePayload
{
    public string SessionId { get; set; } = string.Empty;
    public string SenderId { get; set; } = string.Empty;
    public string RecipientId { get; set; } = string.Empty;
    public string NonceBase64 { get; set; } = string.Empty;     // 12 bytes IV
    public string CiphertextBase64 { get; set; } = string.Empty;
    public string TagBase64 { get; set; } = string.Empty;        // 16 bytes authentication tag
}
