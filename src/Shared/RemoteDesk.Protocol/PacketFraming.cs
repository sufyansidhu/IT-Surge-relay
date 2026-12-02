using System.Buffers.Binary;

namespace RemoteDesk.Protocol;

public static class PacketFraming
{
    public static void WriteHeader(Span<byte> destination, PacketHeader header)
    {
        if (destination.Length < PacketHeader.HeaderSize)
        {
            throw new ArgumentException($"Destination buffer must be at least {PacketHeader.HeaderSize} bytes.", nameof(destination));
        }

        BinaryPrimitives.WriteUInt32BigEndian(destination[0..4], PacketHeader.MagicNumber);
        BinaryPrimitives.WriteUInt16BigEndian(destination[4..6], header.Version);
        BinaryPrimitives.WriteUInt16BigEndian(destination[6..8], (ushort)header.Type);
        BinaryPrimitives.WriteUInt32BigEndian(destination[8..12], header.PayloadLength);
        BinaryPrimitives.WriteUInt32BigEndian(destination[12..16], header.SequenceNumber);
        BinaryPrimitives.WriteUInt32BigEndian(destination[16..20], header.Reserved);
    }

    public static bool TryReadHeader(ReadOnlySpan<byte> source, out PacketHeader header)
    {
        header = default;
        if (source.Length < PacketHeader.HeaderSize)
        {
            return false;
        }

        var magic = BinaryPrimitives.ReadUInt32BigEndian(source[0..4]);
        if (magic != PacketHeader.MagicNumber)
        {
            return false;
        }

        var version = BinaryPrimitives.ReadUInt16BigEndian(source[4..6]);
        var type = (MessageType)BinaryPrimitives.ReadUInt16BigEndian(source[6..8]);
        var payloadLength = BinaryPrimitives.ReadUInt32BigEndian(source[8..12]);
        var seqNum = BinaryPrimitives.ReadUInt32BigEndian(source[12..16]);
        var reserved = BinaryPrimitives.ReadUInt32BigEndian(source[16..20]);

        header = new PacketHeader(version, type, payloadLength, seqNum, reserved);
        return true;
    }

    public static byte[] CreatePacket(MessageType type, uint sequenceNumber, ReadOnlySpan<byte> payload)
    {
        var buffer = new byte[PacketHeader.HeaderSize + payload.Length];
        var header = new PacketHeader(PacketHeader.CurrentVersion, type, (uint)payload.Length, sequenceNumber);
        WriteHeader(buffer.AsSpan(0, PacketHeader.HeaderSize), header);
        if (!payload.IsEmpty)
        {
            payload.CopyTo(buffer.AsSpan(PacketHeader.HeaderSize));
        }
        return buffer;
    }
}
