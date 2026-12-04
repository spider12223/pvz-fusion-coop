using System.Buffers.Binary;
using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Net;

/// <summary>Frames are [length u16 LE][payload]; payload is one encoded message of at most <see cref="Codec.MaxFrame"/> bytes.</summary>
public static class Framing
{
    public const int HeaderSize = 2;

    /// <summary>Writes header + encoded message into <paramref name="dst"/>; returns the frame length.</summary>
    public static int Write(Span<byte> dst, in IMessage m)
    {
        int n = Codec.Encode(m, dst[HeaderSize..]);
        BinaryPrimitives.WriteUInt16LittleEndian(dst, (ushort)n);
        return HeaderSize + n;
    }

    /// <summary>Blocking read of one frame into <paramref name="buf"/> (at least MaxFrame long). False on clean end of stream.</summary>
    public static bool TryRead(Stream s, byte[] buf, out int len)
    {
        len = 0;
        if (!ReadExactly(s, buf, HeaderSize)) return false;
        len = BinaryPrimitives.ReadUInt16LittleEndian(buf);
        if (len == 0 || len > Codec.MaxFrame) throw new InvalidDataException($"Bad frame length {len}");
        if (!ReadExactly(s, buf, len)) throw new EndOfStreamException("Connection closed mid-frame");
        return true;
    }

    static bool ReadExactly(Stream s, byte[] buf, int n)
    {
        int got = 0;
        while (got < n)
        {
            int r = s.Read(buf, got, n - got);
            if (r == 0) return false;
            got += r;
        }
        return true;
    }
}
