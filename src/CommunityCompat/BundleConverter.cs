using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace CommunityCompat;

/// <summary>
/// Rewrites a Unity asset bundle (UnityFS) whose data is LZMA-compressed as the same bundle in 128 KB LZ4 chunks, the format
/// Unity opens from disk without unpacking everything first. Directory and data are unchanged; only the compression differs.
/// Pure managed code (no Unity calls), so it can run on a background thread.
/// </summary>
public static class BundleConverter
{
    const int Chunk = 128 * 1024;
    const uint DirectoryInfo = 0x40, BlocksInfoAtEnd = 0x80, PaddingAtStart = 0x200;

    /// <summary>Converts <paramref name="bundle"/> into <paramref name="output"/>; false if it isn't an LZMA UnityFS bundle.</summary>
    public static bool ToLz4(byte[] bundle, Stream output)
    {
        var r = new BigEndian(bundle);
        if (r.CString() != "UnityFS") return false;
        uint version = r.U32();
        string unityVersion = r.CString(), unityRevision = r.CString();
        r.I64(); // size
        uint cInfo = r.U32(), uInfo = r.U32(), flags = r.U32();
        if (version >= 7) r.Align16();
        byte[] info;
        int infoAt = (flags & BlocksInfoAtEnd) != 0 ? bundle.Length - (int)cInfo : r.Pos;
        var rawInfo = new ReadOnlySpan<byte>(bundle, infoAt, (int)cInfo);
        switch (flags & 0x3F)
        {
            case 0: info = rawInfo.ToArray(); break;
            case 2: case 3: info = Lz4.Decode(rawInfo, (int)uInfo); break;
            default: return false;
        }
        if ((flags & BlocksInfoAtEnd) == 0) r.Pos += (int)cInfo;
        if ((flags & PaddingAtStart) != 0) r.Align16();
        int dataAt = r.Pos;

        var ir = new BigEndian(info);
        byte[] hash = ir.Bytes(16);
        int blockCount = ir.I32();
        var blocks = new (uint U, uint C, ushort F)[blockCount];
        long total = 0;
        for (int i = 0; i < blockCount; i++) { blocks[i] = (ir.U32(), ir.U32(), ir.U16()); total += blocks[i].U; }
        byte[] nodes = info[ir.Pos..]; // node count and nodes, copied as they are (offsets are into the uncompressed data)
        bool anyLzma = false;
        foreach (var b in blocks) anyLzma |= (b.F & 0x3F) == 1;
        if (!anyLzma) return false; // nothing to gain

        // decode block by block, re-encode in 128 KB LZ4 chunks
        var newBlocks = new List<(uint U, uint C, ushort F)>();
        var data = new MemoryStream();
        var pending = new byte[Chunk];
        int pendingLen = 0;
        byte[] packed = new byte[Lz4.Bound(Chunk)];
        void Flush()
        {
            if (pendingLen == 0) return;
            int n = Lz4.Encode(pending, pendingLen, packed);
            if (n < pendingLen) { data.Write(packed, 0, n); newBlocks.Add(((uint)pendingLen, (uint)n, 2)); }
            else { data.Write(pending, 0, pendingLen); newBlocks.Add(((uint)pendingLen, (uint)pendingLen, 0)); }
            pendingLen = 0;
        }
        void Take(ReadOnlySpan<byte> s)
        {
            while (s.Length > 0)
            {
                int n = Math.Min(Chunk - pendingLen, s.Length);
                s[..n].CopyTo(new Span<byte>(pending, pendingLen, n));
                pendingLen += n; s = s[n..];
                if (pendingLen == Chunk) Flush();
            }
        }
        int at = dataAt;
        foreach (var b in blocks)
        {
            var raw = new ReadOnlySpan<byte>(bundle, at, (int)b.C);
            at += (int)b.C;
            switch (b.F & 0x3F)
            {
                case 0: Take(raw); break;
                case 1: Lzma.Decode(raw, b.U, Take); break;
                case 2: case 3: Take(Lz4.Decode(raw, (int)b.U)); break;
                default: return false;
            }
        }
        Flush();

        // block info, uncompressed: hash, blocks, nodes
        var bi = new MemoryStream();
        var biw = new BigEndianWriter(bi);
        biw.Bytes(hash);
        biw.I32(newBlocks.Count);
        foreach (var b in newBlocks) { biw.U32(b.U); biw.U32(b.C); biw.U16(b.F); }
        biw.Bytes(nodes);
        byte[] blockInfo = bi.ToArray();

        // header, block info, padding, data
        var head = new MemoryStream();
        var w = new BigEndianWriter(head);
        w.CString("UnityFS"); w.U32(version); w.CString(unityVersion); w.CString(unityRevision);
        long sizeAt = head.Position;
        w.I64(0); w.U32((uint)blockInfo.Length); w.U32((uint)blockInfo.Length); w.U32(DirectoryInfo | PaddingAtStart);
        if (version >= 7) w.Align16();
        w.Bytes(blockInfo);
        w.Align16();
        long size = head.Length + data.Length;
        head.Position = sizeAt; w.I64(size); head.Position = head.Length;
        head.WriteTo(output);
        data.WriteTo(output);
        return true;
    }

    sealed class BigEndian
    {
        readonly byte[] _b; public int Pos;
        public BigEndian(byte[] b) { _b = b; }
        public uint U32() { uint v = (uint)(_b[Pos] << 24 | _b[Pos + 1] << 16 | _b[Pos + 2] << 8 | _b[Pos + 3]); Pos += 4; return v; }
        public int I32() => (int)U32();
        public ushort U16() { ushort v = (ushort)(_b[Pos] << 8 | _b[Pos + 1]); Pos += 2; return v; }
        public long I64() => (long)((ulong)U32() << 32 | U32());
        public byte[] Bytes(int n) { var v = _b[Pos..(Pos + n)]; Pos += n; return v; }
        public string CString() { int e = Array.IndexOf(_b, (byte)0, Pos); string s = Encoding.UTF8.GetString(_b, Pos, e - Pos); Pos = e + 1; return s; }
        public void Align16() => Pos = (Pos + 15) & ~15;
    }

    sealed class BigEndianWriter
    {
        readonly Stream _s;
        public BigEndianWriter(Stream s) { _s = s; }
        public void U32(uint v) { _s.WriteByte((byte)(v >> 24)); _s.WriteByte((byte)(v >> 16)); _s.WriteByte((byte)(v >> 8)); _s.WriteByte((byte)v); }
        public void I32(int v) => U32((uint)v);
        public void U16(ushort v) { _s.WriteByte((byte)(v >> 8)); _s.WriteByte((byte)v); }
        public void I64(long v) { U32((uint)(v >> 32)); U32((uint)v); }
        public void Bytes(byte[] b) => _s.Write(b, 0, b.Length);
        public void CString(string s) { Bytes(Encoding.UTF8.GetBytes(s)); _s.WriteByte(0); }
        public void Align16() { while (_s.Position % 16 != 0) _s.WriteByte(0); }
    }

    /// <summary>LZ4 block format (no frame), as Unity uses for chunks and block info.</summary>
    public static class Lz4
    {
        public static int Bound(int n) => n + n / 255 + 16;

        public static byte[] Decode(ReadOnlySpan<byte> src, int size)
        {
            var dst = new byte[size];
            int i = 0, o = 0;
            while (i < src.Length)
            {
                int token = src[i++];
                int lit = token >> 4;
                if (lit == 15) { int b; do { b = src[i++]; lit += b; } while (b == 255); }
                src.Slice(i, lit).CopyTo(dst.AsSpan(o)); i += lit; o += lit;
                if (i >= src.Length || o >= size) break;
                int off = src[i] | src[i + 1] << 8; i += 2;
                int ml = token & 15;
                if (ml == 15) { int b; do { b = src[i++]; ml += b; } while (b == 255); }
                ml += 4;
                for (int k = 0; k < ml; k++, o++) dst[o] = dst[o - off];
            }
            return dst;
        }

        /// <summary>Greedy LZ4 with a 64K hash table; returns the encoded length.</summary>
        public static int Encode(byte[] src, int len, byte[] dst)
        {
            const int MinMatch = 4, LastLiterals = 5, MfLimit = 12;
            var table = new int[1 << 16];
            Array.Fill(table, -1);
            int ip = 0, anchor = 0, op = 0, mfLimit = len - MfLimit, matchLimit = len - LastLiterals;
            static uint Read32(byte[] b, int p) => (uint)(b[p] | b[p + 1] << 8 | b[p + 2] << 16 | b[p + 3] << 24);
            while (ip < mfLimit)
            {
                uint seq = Read32(src, ip);
                int h = (int)((seq * 2654435761u) >> 16);
                int r = table[h];
                table[h] = ip;
                if (r < 0 || ip - r > 65535 || Read32(src, r) != seq) { ip++; continue; }
                int ml = MinMatch;
                while (ip + ml < matchLimit && src[r + ml] == src[ip + ml]) ml++;
                op = Sequence(src, anchor, ip - anchor, dst, op, ip - r, ml - MinMatch);
                ip += ml;
                anchor = ip;
            }
            // last literals
            int litLen = len - anchor;
            int t = op++;
            dst[t] = (byte)(Math.Min(litLen, 15) << 4);
            if (litLen >= 15) op = Extra(dst, op, litLen - 15);
            Buffer.BlockCopy(src, anchor, dst, op, litLen);
            return op + litLen;
        }

        static int Sequence(byte[] src, int litAt, int litLen, byte[] dst, int op, int offset, int matchExtra)
        {
            int t = op++;
            dst[t] = (byte)(Math.Min(litLen, 15) << 4 | Math.Min(matchExtra, 15));
            if (litLen >= 15) op = Extra(dst, op, litLen - 15);
            Buffer.BlockCopy(src, litAt, dst, op, litLen); op += litLen;
            dst[op++] = (byte)offset; dst[op++] = (byte)(offset >> 8);
            if (matchExtra >= 15) op = Extra(dst, op, matchExtra - 15);
            return op;
        }

        static int Extra(byte[] dst, int op, int n)
        {
            for (; n >= 255; n -= 255) dst[op++] = 255;
            dst[op++] = (byte)n;
            return op;
        }
    }

    /// <summary>
    /// LZMA decoder (Unity's block format: 5 property bytes, then the raw stream). Follows Igor Pavlov's public-domain
    /// reference decoder (LzmaSpec). Output is handed out in pieces of at most 128 KB as it is produced.
    /// </summary>
    public static class Lzma
    {
        public delegate void Sink(ReadOnlySpan<byte> piece);

        public static void Decode(ReadOnlySpan<byte> src, uint outSize, Sink sink) => new Decoder(src.ToArray(), outSize, sink).Run();

        sealed class Decoder
        {
            const int NumStates = 12, PosBitsMax = 4, LenToPosStates = 4, EndPosModelIndex = 14, FullDistances = 128, AlignBits = 4;
            readonly byte[] _in; int _ip;
            uint _range = 0xFFFFFFFF, _code;
            readonly uint _outSize;
            readonly Sink _sink;
            // the whole output stays addressable (matches can reach anywhere back), but is handed out in pieces
            readonly byte[] _out;
            long _pos, _flushed;
            readonly int _lc, _lp, _pb;
            readonly ushort[] _lit, _isMatch, _isRep, _isRepG0, _isRepG1, _isRepG2, _isRep0Long, _posDecoders, _align;
            readonly ushort[][] _posSlot;
            readonly LenDecoder _len, _repLen;

            public Decoder(byte[] src, uint outSize, Sink sink)
            {
                _in = src; _outSize = outSize; _sink = sink;
                int d = src[0];
                _lc = d % 9; d /= 9; _lp = d % 5; _pb = d / 5;
                _ip = 5;
                _out = new byte[outSize];
                _lit = Probs(0x300 << (_lc + _lp));
                _isMatch = Probs(NumStates << PosBitsMax); _isRep = Probs(NumStates); _isRepG0 = Probs(NumStates);
                _isRepG1 = Probs(NumStates); _isRepG2 = Probs(NumStates); _isRep0Long = Probs(NumStates << PosBitsMax);
                _posSlot = new ushort[LenToPosStates][];
                for (int i = 0; i < LenToPosStates; i++) _posSlot[i] = Probs(1 << 6);
                _posDecoders = Probs(1 + FullDistances - EndPosModelIndex);
                _align = Probs(1 << AlignBits);
                _len = new LenDecoder(); _repLen = new LenDecoder();
                if (_in[_ip++] != 0) throw new InvalidDataException("LZMA: bad first byte");
                for (int i = 0; i < 4; i++) _code = _code << 8 | _in[_ip++];
            }

            static ushort[] Probs(int n) { var p = new ushort[n]; Array.Fill(p, (ushort)1024); return p; }

            void Normalize()
            {
                if (_range < 1u << 24) { _range <<= 8; _code = _code << 8 | (_ip < _in.Length ? _in[_ip++] : (byte)0); }
            }

            uint Bit(ushort[] probs, int i)
            {
                uint p = probs[i];
                uint bound = (_range >> 11) * p;
                uint bit;
                if (_code < bound) { p += ((1u << 11) - p) >> 5; _range = bound; bit = 0; }
                else { p -= p >> 5; _code -= bound; _range -= bound; bit = 1; }
                probs[i] = (ushort)p;
                Normalize();
                return bit;
            }

            uint Direct(int n)
            {
                uint res = 0;
                do
                {
                    _range >>= 1;
                    _code -= _range;
                    uint t = 0 - (_code >> 31);
                    _code += _range & t;
                    Normalize();
                    res = (res << 1) + (t + 1);
                } while (--n > 0);
                return res;
            }

            uint Tree(ushort[] probs, int baseAt, int bits)
            {
                uint m = 1;
                for (int i = 0; i < bits; i++) m = (m << 1) + Bit(probs, baseAt + (int)m);
                return m - (1u << bits);
            }

            uint ReverseTree(ushort[] probs, int baseAt, int bits)
            {
                uint m = 1, sym = 0;
                for (int i = 0; i < bits; i++) { uint b = Bit(probs, baseAt + (int)m); m = (m << 1) + b; sym |= b << i; }
                return sym;
            }

            sealed class LenDecoder
            {
                readonly ushort[] _choice = Probs(2), _high = Probs(1 << 8);
                readonly ushort[][] _low = new ushort[1 << PosBitsMax][], _mid = new ushort[1 << PosBitsMax][];
                public LenDecoder() { for (int i = 0; i < _low.Length; i++) { _low[i] = Probs(1 << 3); _mid[i] = Probs(1 << 3); } }
                public uint Decode(Decoder d, int posState)
                {
                    if (d.Bit(_choice, 0) == 0) return d.Tree(_low[posState], 0, 3);
                    if (d.Bit(_choice, 1) == 0) return 8 + d.Tree(_mid[posState], 0, 3);
                    return 16 + d.Tree(_high, 0, 8);
                }
            }

            byte Back(uint dist) => _out[_pos - dist];

            void Put(byte b)
            {
                _out[_pos++] = b;
                if (_pos - _flushed >= Chunk) Hand();
            }

            void Hand()
            {
                if (_pos == _flushed) return;
                _sink(new ReadOnlySpan<byte>(_out, (int)_flushed, (int)(_pos - _flushed)));
                _flushed = _pos;
            }

            public void Run()
            {
                uint rep0 = 0, rep1 = 0, rep2 = 0, rep3 = 0;
                int state = 0;
                int pbMask = (1 << _pb) - 1, lpMask = (1 << _lp) - 1;
                while (_pos < _outSize)
                {
                    int posState = (int)(_pos & pbMask);
                    if (Bit(_isMatch, (state << PosBitsMax) + posState) == 0)
                    {
                        uint prev = _pos > 0 ? _out[_pos - 1] : 0u;
                        int litState = (int)(((_pos & lpMask) << _lc) + (prev >> (8 - _lc)));
                        int baseAt = 0x300 * litState;
                        uint sym = 1;
                        if (state >= 7)
                        {
                            uint matchByte = Back(rep0 + 1);
                            do
                            {
                                uint matchBit = (matchByte >> 7) & 1;
                                matchByte <<= 1;
                                uint bit = Bit(_lit, baseAt + (int)(((1 + matchBit) << 8) + sym));
                                sym = (sym << 1) | bit;
                                if (matchBit != bit) break;
                            } while (sym < 0x100);
                        }
                        while (sym < 0x100) sym = (sym << 1) | Bit(_lit, baseAt + (int)sym);
                        Put((byte)(sym - 0x100));
                        state = state < 4 ? 0 : state < 10 ? state - 3 : state - 6;
                        continue;
                    }
                    uint len;
                    if (Bit(_isRep, state) != 0)
                    {
                        if (_pos == 0) throw new InvalidDataException("LZMA: rep at start");
                        if (Bit(_isRepG0, state) == 0)
                        {
                            if (Bit(_isRep0Long, (state << PosBitsMax) + posState) == 0)
                            {
                                state = state < 7 ? 9 : 11;
                                Put(Back(rep0 + 1));
                                continue;
                            }
                        }
                        else
                        {
                            uint dist;
                            if (Bit(_isRepG1, state) == 0) dist = rep1;
                            else
                            {
                                if (Bit(_isRepG2, state) == 0) dist = rep2;
                                else { dist = rep3; rep3 = rep2; }
                                rep2 = rep1;
                            }
                            rep1 = rep0;
                            rep0 = dist;
                        }
                        len = _repLen.Decode(this, posState);
                        state = state < 7 ? 8 : 11;
                    }
                    else
                    {
                        rep3 = rep2; rep2 = rep1; rep1 = rep0;
                        len = _len.Decode(this, posState);
                        state = state < 7 ? 7 : 10;
                        rep0 = Distance(len);
                        if (rep0 == 0xFFFFFFFF) break; // end marker
                        if (rep0 >= _pos) throw new InvalidDataException("LZMA: distance past start");
                    }
                    len += 2;
                    for (uint k = 0; k < len && _pos < _outSize; k++) Put(Back(rep0 + 1));
                }
                Hand();
                if (_pos != _outSize) throw new InvalidDataException($"LZMA: {_pos} of {_outSize} bytes");
            }

            uint Distance(uint len)
            {
                int lenState = (int)Math.Min(len, LenToPosStates - 1);
                uint posSlot = Tree(_posSlot[lenState], 0, 6);
                if (posSlot < 4) return posSlot;
                int numDirect = (int)((posSlot >> 1) - 1);
                uint dist = (2 | (posSlot & 1)) << numDirect;
                if (posSlot < EndPosModelIndex) dist += ReverseTree(_posDecoders, (int)(dist - posSlot), numDirect);
                else dist += (Direct(numDirect - AlignBits) << AlignBits) + ReverseTree(_align, 0, AlignBits);
                return dist;
            }
        }
    }
}
