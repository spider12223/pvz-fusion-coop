using System.Buffers.Binary;
using System.Text;

namespace FusionCoop.Core.Protocol;

/// <summary>Binary encoding of messages: [type u8][fields], little-endian. Framing is separate.</summary>
public static class Codec
{
    public const int MaxFrame = 16384;
    public const int MaxPlayers = 6;
    public const int MaxWaveBlob = 8192;
    public const int MaxSnapshotEntities = 1000;
    public const int MaxResyncPlants = 200;
    public const int MaxResyncZombies = 500;
    public const int MaxHostPlants = 2000;
    public const int MaxAnimEntries = 1000;
    public const int MaxArmorEntries = 1000;
    public const int MaxPlantStateEntries = 1000;
    public const int MaxHitEntries = 1000;
    public const int MaxPopEntries = 100;
    public const int MaxWaveSounds = 8;

    // String caps in UTF-16 chars; each char is at most 3 UTF-8 bytes.
    const int HashChars = 16, VersionChars = 16, NameChars = 16, PasswordChars = 32, ReasonChars = 255, PopChars = 16, BannerChars = 32;
    const int MaxStrBytes = 255; // u8 length prefix
    static int Str(int chars) => 1 + Math.Min(chars * 3, MaxStrBytes);
    const int EntitySize = 2 + 1 + 2 + 2 + 8;
    const int PlantCellSize = 2 + 4 + 1 + 1 + 8;
    const int ZombieCellSize = 2 + 4 + 1 + 2 + 8;

    public static int MaxSize(MessageType t) => 1 + t switch
    {
        MessageType.Hello => 2 + Str(HashChars) + Str(VersionChars) + Str(NameChars) + Str(PasswordChars),
        MessageType.Welcome => 2,
        MessageType.Reject => Str(ReasonChars),
        MessageType.Ping or MessageType.ForceStart => 0,
        MessageType.LobbyState => 1 + MaxPlayers * (1 + Str(NameChars) + 1 + 1),
        MessageType.Ready => 2,
        MessageType.LevelEnter => 4 + 4 + 4 + 4 + 2 + MaxWaveBlob,
        MessageType.PlaceReq => 1 + 4 + 1 + 1 + 4,
        MessageType.ShovelReq => 1 + 1 + 1 + 4,
        MessageType.CollectSunReq => 1 + 2 + 4,
        MessageType.Applied => 4 + 1 + 1 + 2 + 4 + 1 + 1 + 4,
        MessageType.Rejected => 4 + 4,
        MessageType.SunTotal => 4 + 4,
        MessageType.ZombieSpawned => 4 + 2 + 4 + 1 + 2,
        MessageType.Died => 4 + 1 + 2 + 4,
        MessageType.SunDropped => 4 + 2 + 2 + 2 + 4 + 1 + 1 + 4 + 4 + 1 + 4 + 4 + 2 + 2 + 1,
        MessageType.LevelEnd => 4 + 1 + 1,
        MessageType.Snapshot => 4 + 2 + MaxSnapshotEntities * EntitySize,
        MessageType.Fingerprint => 4 + 8,
        MessageType.ResyncReq => 4,
        MessageType.Resync => 4 + 4 + 2 + MaxResyncPlants * PlantCellSize + 2 + MaxResyncZombies * ZombieCellSize,
        MessageType.Cursor => 1 + 2 + 2 + 1 + 4,
        MessageType.Leave => 1,
        MessageType.HostPlants => 2 + MaxHostPlants * 4,
        MessageType.PlantSpawned => 4 + 2 + 4 + 1 + 1,
        MessageType.EntityAction => 4 + 2 + 2,
        MessageType.SpeedChange => 4 + 4,
        MessageType.AnimSnapshot => 4 + 2 + MaxAnimEntries * (2 + 4 + 2 + 2),
        MessageType.ArmorUpdate => 4 + 2 + MaxArmorEntries * (2 + 4 + 4),
        MessageType.MowerStarted => 4 + 1,
        MessageType.EffectChanged => 4 + 2 + 1 + 1 + 4 + 4,
        MessageType.PlantStateUpdate => 4 + 2 + MaxPlantStateEntries * (2 + 4 + 4),
        MessageType.WaveEvent => 4 + 4 + 1 + 1 + 2 + MaxWaveSounds * 2 + Str(BannerChars),
        MessageType.ZombieCall => 4 + 2 + 1 + 4 + 1,
        MessageType.HitFlashes => 4 + 2 + MaxHitEntries * (2 + 4),
        MessageType.NumberPops => 4 + 2 + MaxPopEntries * (2 + 2 + Str(PopChars) + 4 + 1),
        MessageType.BulletSpawned => 4 + 2 + 4 + 1 + 1 + 2 + 2 + 4 + 4 + 4 + 4 + 2 + 1,
        _ => throw new ArgumentOutOfRangeException(nameof(t)),
    };

    public static int Encode(in IMessage m, Span<byte> dst)
    {
        var w = new Writer(dst);
        w.U8((byte)m.Type);
        switch (m)
        {
            case Hello x: w.U16(x.Protocol); w.Str(x.ModHash, HashChars); w.Str(x.GameVersion, VersionChars); w.Str(x.Name, NameChars); w.Str(x.Password, PasswordChars); break;
            case Welcome x: w.U8(x.PlayerId); w.U8(x.Color); break;
            case Reject x: w.Str(x.Reason, ReasonChars); break;
            case Ping or ForceStart: break;
            case LobbyState x:
                w.U8((byte)Cap(x.Players.Length, MaxPlayers));
                foreach (var p in x.Players) { w.U8(p.Id); w.Str(p.Name, NameChars); w.U8(p.Color); w.Bool(p.Ready); }
                break;
            case Ready x: w.U8(x.PlayerId); w.Bool(x.IsReady); break;
            case LevelEnter x: w.I32(x.LevelType); w.I32(x.LevelNumber); w.I32(x.Seed); w.F32(x.Speed); w.U16((ushort)Cap(x.WaveBlob.Length, MaxWaveBlob)); w.Raw(x.WaveBlob); break;
            case PlaceReq x: w.U8(x.PlayerId); w.I32(x.CardId); w.U8(x.Col); w.U8(x.Row); w.U32(x.ClientTag); break;
            case ShovelReq x: w.U8(x.PlayerId); w.U8(x.Col); w.U8(x.Row); w.U32(x.ClientTag); break;
            case CollectSunReq x: w.U8(x.PlayerId); w.U16(x.NetId); w.U32(x.ClientTag); break;
            case Applied x: w.U32(x.Seq); w.U8(x.PlayerId); w.U8(x.Kind); w.U16(x.NetId); w.I32(x.A); w.U8(x.Col); w.U8(x.Row); w.U32(x.ClientTag); break;
            case Rejected x: w.U32(x.ClientTag); w.I32(x.Refund); break;
            case SunTotal x: w.U32(x.Seq); w.I32(x.Sun); break;
            case ZombieSpawned x: w.U32(x.Seq); w.U16(x.NetId); w.I32(x.ZombieType); w.U8(x.Row); w.U16(x.X); break;
            case Died x: w.U32(x.Seq); w.U8(x.EntityKind); w.U16(x.NetId); w.I32(x.How); break;
            case SunDropped x:
                w.U32(x.Seq); w.U16(x.NetId); w.U16(x.X); w.U16(x.Y); w.I32(x.Value);
                w.U8(x.Col); w.U8(x.Row); w.I32(x.ItemType); w.I32(x.MoveType); w.Bool(x.FreeSet);
                w.F32(x.VelX); w.F32(x.VelY); w.U16(x.StartX); w.U16(x.StartY); w.Bool(x.IsLand);
                break;
            case EntityAction x: w.U32(x.Seq); w.U16(x.NetId); w.U16(x.ActionId); break;
            case SpeedChange x: w.U32(x.Seq); w.F32(x.Speed); break;
            case AnimSnapshot x:
                w.U32(x.Seq); w.U16((ushort)Cap(x.Entries.Length, MaxAnimEntries));
                foreach (var a in x.Entries) { w.U16(a.NetId); w.I32(a.StateHash); w.U16(a.Phase); w.U16(a.SpeedX100); }
                break;
            case MowerStarted x: w.U32(x.Seq); w.U8(x.Row); break;
            case PlantStateUpdate x:
                w.U32(x.Seq); w.U16((ushort)Cap(x.Entries.Length, MaxPlantStateEntries));
                foreach (var e in x.Entries) { w.U16(e.NetId); w.I32(e.Level); w.I32(e.Shield); }
                break;
            case WaveEvent x:
                w.U32(x.Seq); w.I32(x.Wave); w.Bool(x.Huge); w.U8(x.Flags); w.U16((ushort)Cap(x.Sounds.Length, MaxWaveSounds));
                foreach (var s in x.Sounds.Take(MaxWaveSounds)) w.U16(s);
                w.Str(x.Banner, BannerChars);
                break;
            case ZombieCall x: w.U32(x.Seq); w.U16(x.NetId); w.U8(x.Call); w.I32(x.Arg); w.U8(x.Flags); break;
            case HitFlashes x:
                w.U32(x.Seq); w.U16((ushort)Cap(x.Entries.Length, MaxHitEntries));
                foreach (var e in x.Entries) { w.U16(e.NetId); w.F32(e.Flash); }
                break;
            case NumberPops x:
                w.U32(x.Seq); w.U16((ushort)Cap(x.Entries.Length, MaxPopEntries));
                foreach (var e in x.Entries) { w.U16(e.X); w.U16(e.Y); w.Str(e.Text, PopChars); w.U32(e.Color); w.U8(e.MoveType); }
                break;
            case EffectChanged x: w.U32(x.Seq); w.U16(x.NetId); w.U8(x.EffectType); w.Bool(x.Added); w.F32(x.Duration); w.F32(x.Value); break;
            case ArmorUpdate x:
                w.U32(x.Seq); w.U16((ushort)Cap(x.Entries.Length, MaxArmorEntries));
                foreach (var a in x.Entries) { w.U16(a.NetId); w.I32(a.First); w.I32(a.Second); }
                break;
            case LevelEnd x: w.U32(x.Seq); w.Bool(x.Won); w.Bool(x.Quit); break;
            case Snapshot x:
                w.U32(x.Seq); w.U16((ushort)Cap(x.Changed.Length, MaxSnapshotEntities));
                foreach (var e in x.Changed) { w.U16(e.NetId); w.U8((byte)e.Kind); w.U16(e.X); w.U16(e.Y); w.I64(e.Hp); }
                break;
            case Fingerprint x: w.U32(x.Seq); w.U64(x.Hash); break;
            case ResyncReq x: w.U32(x.LastSeq); break;
            case Resync x:
                w.U32(x.Seq); w.I32(x.Sun);
                w.U16((ushort)Cap(x.Plants.Length, MaxResyncPlants));
                foreach (var p in x.Plants) { w.U16(p.NetId); w.I32(p.PlantType); w.U8(p.Col); w.U8(p.Row); w.I64(p.Hp); }
                w.U16((ushort)Cap(x.Zombies.Length, MaxResyncZombies));
                foreach (var z in x.Zombies) { w.U16(z.NetId); w.I32(z.ZombieType); w.U8(z.Row); w.U16(z.X); w.I64(z.Hp); }
                break;
            case Cursor x: w.U8(x.PlayerId); w.U16(x.X); w.U16(x.Y); w.U8(x.Held); w.I32(x.HeldType); break;
            case Leave x: w.U8(x.PlayerId); break;
            case HostPlants x:
                w.U16((ushort)Cap(x.PlantIds.Length, MaxHostPlants));
                foreach (var id in x.PlantIds) w.I32(id);
                break;
            case PlantSpawned x: w.U32(x.Seq); w.U16(x.NetId); w.I32(x.PlantType); w.U8(x.Col); w.U8(x.Row); break;
            case BulletSpawned x:
                w.U32(x.Seq); w.U16(x.NetId); w.I32(x.BulletType); w.U8(x.Row); w.U8(x.MoveWay); w.U16(x.X); w.U16(x.Y);
                w.F32(x.MoveSpeed); w.F32(x.NormalSpeed); w.F32(x.TrackSpeed); w.I32(x.Damage); w.U16(x.TargetNetId); w.Bool(x.FromZombie);
                break;
            default: throw new ArgumentException($"Unknown message {m.GetType().Name}", nameof(m));
        }
        return w.Pos;
    }

    public static IMessage Decode(ReadOnlySpan<byte> src)
    {
        var r = new Reader(src);
        var type = (MessageType)r.U8();
        IMessage m = type switch
        {
            MessageType.Hello => new Hello(r.U16(), r.Str(HashChars), r.Str(VersionChars), r.Str(NameChars), r.Str(PasswordChars)),
            MessageType.Welcome => new Welcome(r.U8(), r.U8()),
            MessageType.Reject => new Reject(r.Str(ReasonChars)),
            MessageType.Ping => new Ping(),
            MessageType.LobbyState => new LobbyState(r.Array(r.U8(), MaxPlayers, (ref Reader q) => new LobbyPlayer(q.U8(), q.Str(NameChars), q.U8(), q.Bool()))),
            MessageType.Ready => new Ready(r.U8(), r.Bool()),
            MessageType.ForceStart => new ForceStart(),
            MessageType.LevelEnter => new LevelEnter(r.I32(), r.I32(), r.I32(), r.F32(), r.Raw(r.U16(), MaxWaveBlob)),
            MessageType.PlaceReq => new PlaceReq(r.U8(), r.I32(), r.U8(), r.U8(), r.U32()),
            MessageType.ShovelReq => new ShovelReq(r.U8(), r.U8(), r.U8(), r.U32()),
            MessageType.CollectSunReq => new CollectSunReq(r.U8(), r.U16(), r.U32()),
            MessageType.Applied => new Applied(r.U32(), r.U8(), r.U8(), r.U16(), r.I32(), r.U8(), r.U8(), r.U32()),
            MessageType.Rejected => new Rejected(r.U32(), r.I32()),
            MessageType.SunTotal => new SunTotal(r.U32(), r.I32()),
            MessageType.ZombieSpawned => new ZombieSpawned(r.U32(), r.U16(), r.I32(), r.U8(), r.U16()),
            MessageType.Died => new Died(r.U32(), r.U8(), r.U16(), r.I32()),
            MessageType.SunDropped => new SunDropped(r.U32(), r.U16(), r.U16(), r.U16(), r.I32(), r.U8(), r.U8(), r.I32(), r.I32(), r.Bool(),
                r.F32(), r.F32(), r.U16(), r.U16(), r.Bool()),
            MessageType.EntityAction => new EntityAction(r.U32(), r.U16(), r.U16()),
            MessageType.SpeedChange => new SpeedChange(r.U32(), r.F32()),
            MessageType.AnimSnapshot => new AnimSnapshot(r.U32(), r.Array(r.U16(), MaxAnimEntries, (ref Reader q) => new AnimEntry(q.U16(), q.I32(), q.U16(), q.U16()))),
            MessageType.MowerStarted => new MowerStarted(r.U32(), r.U8()),
            MessageType.PlantStateUpdate => new PlantStateUpdate(r.U32(), r.Array(r.U16(), MaxPlantStateEntries, (ref Reader q) => new PlantStateEntry(q.U16(), q.I32(), q.I32()))),
            MessageType.WaveEvent => new WaveEvent(r.U32(), r.I32(), r.Bool(), r.U8(), r.Array(r.U16(), MaxWaveSounds, (ref Reader q) => q.U16()), r.Str(BannerChars)),
            MessageType.ZombieCall => new ZombieCall(r.U32(), r.U16(), r.U8(), r.I32(), r.U8()),
            MessageType.HitFlashes => new HitFlashes(r.U32(), r.Array(r.U16(), MaxHitEntries, (ref Reader q) => new HitEntry(q.U16(), q.F32()))),
            MessageType.NumberPops => new NumberPops(r.U32(), r.Array(r.U16(), MaxPopEntries, (ref Reader q) => new PopEntry(q.U16(), q.U16(), q.Str(PopChars), q.U32(), q.U8()))),
            MessageType.EffectChanged => new EffectChanged(r.U32(), r.U16(), r.U8(), r.Bool(), r.F32(), r.F32()),
            MessageType.ArmorUpdate => new ArmorUpdate(r.U32(), r.Array(r.U16(), MaxArmorEntries, (ref Reader q) => new ArmorEntry(q.U16(), q.I32(), q.I32()))),
            MessageType.LevelEnd => new LevelEnd(r.U32(), r.Bool(), r.Bool()),
            MessageType.Snapshot => new Snapshot(r.U32(), r.Array(r.U16(), MaxSnapshotEntities,
                (ref Reader q) => new EntityState { NetId = q.U16(), Kind = (EntityKind)q.U8(), X = q.U16(), Y = q.U16(), Hp = q.I64() })),
            MessageType.Fingerprint => new Fingerprint(r.U32(), r.U64()),
            MessageType.ResyncReq => new ResyncReq(r.U32()),
            MessageType.Resync => new Resync(r.U32(), r.I32(),
                r.Array(r.U16(), MaxResyncPlants, (ref Reader q) => new PlantCell(q.U16(), q.I32(), q.U8(), q.U8(), q.I64())),
                r.Array(r.U16(), MaxResyncZombies, (ref Reader q) => new ZombieCell(q.U16(), q.I32(), q.U8(), q.U16(), q.I64()))),
            MessageType.Cursor => new Cursor(r.U8(), r.U16(), r.U16(), r.U8(), r.I32()),
            MessageType.Leave => new Leave(r.U8()),
            MessageType.HostPlants => new HostPlants(r.Array(r.U16(), MaxHostPlants, (ref Reader q) => q.I32())),
            MessageType.PlantSpawned => new PlantSpawned(r.U32(), r.U16(), r.I32(), r.U8(), r.U8()),
            MessageType.BulletSpawned => new BulletSpawned(r.U32(), r.U16(), r.I32(), r.U8(), r.U8(), r.U16(), r.U16(), r.F32(), r.F32(), r.F32(), r.I32(), r.U16(), r.Bool()),
            _ => throw new FormatException($"Unknown message type {(byte)type}"),
        };
        if (r.Pos != src.Length) throw new FormatException($"{type}: {src.Length - r.Pos} trailing bytes");
        return m;
    }

    static int Cap(int count, int max) =>
        count <= max ? count : throw new ArgumentException($"Too many items: {count} > {max}");

    /// <summary>Cuts to at most <paramref name="maxChars"/> UTF-16 chars without splitting a surrogate pair.</summary>
    internal static string Cut(string s, int maxChars)
    {
        if (s.Length <= maxChars) return s;
        int n = char.IsHighSurrogate(s[maxChars - 1]) ? maxChars - 1 : maxChars;
        return s[..n];
    }

    /// <summary>Cuts whole chars off the end until the UTF-8 form fits in <paramref name="maxBytes"/>.</summary>
    static string CutBytes(string s, int maxBytes)
    {
        while (Encoding.UTF8.GetByteCount(s) > maxBytes)
            s = s[..(s.Length >= 2 && char.IsLowSurrogate(s[^1]) ? s.Length - 2 : s.Length - 1)];
        return s;
    }

    ref struct Writer
    {
        readonly Span<byte> _b;
        public int Pos;
        public Writer(Span<byte> b) { _b = b; Pos = 0; }
        Span<byte> Take(int n) { var s = _b.Slice(Pos, n); Pos += n; return s; }
        public void U8(byte v) => Take(1)[0] = v;
        public void Bool(bool v) => U8(v ? (byte)1 : (byte)0);
        public void U16(ushort v) => BinaryPrimitives.WriteUInt16LittleEndian(Take(2), v);
        public void U32(uint v) => BinaryPrimitives.WriteUInt32LittleEndian(Take(4), v);
        public void I32(int v) => BinaryPrimitives.WriteInt32LittleEndian(Take(4), v);
        public void U64(ulong v) => BinaryPrimitives.WriteUInt64LittleEndian(Take(8), v);
        public void I64(long v) => BinaryPrimitives.WriteInt64LittleEndian(Take(8), v);
        public void F32(float v) => BinaryPrimitives.WriteSingleLittleEndian(Take(4), v);
        public void Raw(ReadOnlySpan<byte> v) => v.CopyTo(Take(v.Length));
        public void Str(string s, int maxChars)
        {
            s = CutBytes(Cut(s ?? "", maxChars), MaxStrBytes);
            int n = Encoding.UTF8.GetBytes(s, _b[(Pos + 1)..]);
            U8((byte)n);
            Pos += n;
        }
    }

    delegate T ItemReader<T>(ref Reader r);

    ref struct Reader
    {
        readonly ReadOnlySpan<byte> _b;
        public int Pos;
        public Reader(ReadOnlySpan<byte> b) { _b = b; Pos = 0; }
        ReadOnlySpan<byte> Take(int n)
        {
            if (n < 0 || Pos + n > _b.Length) throw new FormatException("Message is truncated");
            var s = _b.Slice(Pos, n); Pos += n; return s;
        }
        public byte U8() => Take(1)[0];
        public bool Bool() => U8() != 0;
        public ushort U16() => BinaryPrimitives.ReadUInt16LittleEndian(Take(2));
        public uint U32() => BinaryPrimitives.ReadUInt32LittleEndian(Take(4));
        public int I32() => BinaryPrimitives.ReadInt32LittleEndian(Take(4));
        public ulong U64() => BinaryPrimitives.ReadUInt64LittleEndian(Take(8));
        public long I64() => BinaryPrimitives.ReadInt64LittleEndian(Take(8));
        public float F32() => BinaryPrimitives.ReadSingleLittleEndian(Take(4));
        public byte[] Raw(int n, int max) => n <= max ? Take(n).ToArray() : throw new FormatException($"Blob too large: {n}");
        public string Str(int maxChars) => Cut(Encoding.UTF8.GetString(Take(U8())), maxChars);
        public T[] Array<T>(int count, int max, ItemReader<T> item)
        {
            if (count > max) throw new FormatException($"Too many items: {count} > {max}");
            var a = new T[count];
            for (int i = 0; i < count; i++) a[i] = item(ref this);
            return a;
        }
    }
}
