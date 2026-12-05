using System.Collections;
using FusionCoop.Core.Protocol;
using Xunit;

namespace FusionCoop.Core.Tests;

public class CodecTests
{
    static readonly string Long3Byte = new('玩', 200); // 3 UTF-8 bytes per char, longer than any cap

    static EntityState Ent(ushort id) => new() { NetId = id, Kind = EntityKind.Zombie, X = 40000, Y = 1234, Hp = 5_000_000_000L };

    // One ordinary sample per message type.
    public static IEnumerable<object[]> Samples() => new IMessage[]
    {
        new Hello(1, "a1b2c3d4e5f6", "4.2", "Sam", "pw"),
        new Welcome(2, 3),
        new Reject("Wrong password."),
        new Ping(),
        new LobbyState(new[] { new LobbyPlayer(0, "Host", 0, true), new LobbyPlayer(1, "玩家", 1, false) }),
        new Ready(1, true),
        new ForceStart(),
        new LevelEnter(0, 8, 195317984, 2f, new byte[] { 1, 2, 3 }),
        new PlaceReq(1, 1042, 3, 4, 77),
        new ShovelReq(2, 8, 0, 78),
        new CollectSunReq(1, 900, 79),
        new Applied(10, 1, 1, 501, 1042, 3, 4, 77),
        new Rejected(77, 150),
        new SunTotal(11, 9990),
        new ZombieSpawned(12, 502, 33, 5, 61000),
        new Died(13, (byte)EntityKind.Plant, 501, 7),
        new SunDropped(14, 903, 100, 200, 25, 3, 2, 1, 2, true, 1.5f, -2f, 300, 400, false),
        new LevelEnd(15, true),
        new LevelEnd(16, false, Quit: true),
        new Snapshot(16, new[] { Ent(1), Ent(2) }),
        new Fingerprint(17, 0xDEADBEEFCAFEF00DUL),
        new ResyncReq(9),
        new Resync(18, 50, new[] { new PlantCell(1, 7, 2, 3, 300) }, new[] { new ZombieCell(2, 4, 1, 30000, 9_000_000_000L) }),
        new Cursor(3, 1000, 2000, CursorHeld.Plant, 1034),
        new Leave(4),
        new HostPlants(new[] { 0, 1, 2, 1042 }),
        new PlantSpawned(19, 503, 1042, 4, 2),
        new BulletSpawned(20, 600, 3, 2, 1, 12000, 34000, 5.5f, 6f, 0f, 20, 77, false),
        new EntityAction(21, 601, 12),
        new SpeedChange(22, 3f),
        new AnimSnapshot(23, new[] { new AnimEntry(5, -123456, 16384, 100), new AnimEntry(6, 99, 0, 300) }),
        new ArmorUpdate(24, new[] { new ArmorEntry(5, 1100, 0), new ArmorEntry(6, 0, 370) }),
        new MowerStarted(25, 3),
        new EffectChanged(26, 601, 2, true, 4.5f, 1f),
        new PlantStateUpdate(27, new[] { new PlantStateEntry(7, 2, 0), new PlantStateEntry(8, 0, 400) }),
        new WaveEvent(30, 10, true, WaveFlags.WaveAdded, new ushort[] { 32, 35 }, "HugeWavePrefab"),
        new ZombieCall(31, 77, ZombieCalls.Garliced, 3, 1),
        new HitFlashes(28, new[] { new HitEntry(7, 0.1f), new HitEntry(9, 0f) }),
        new NumberPops(29, new[] { new PopEntry(100, 200, "1200", 0xFF0000FF, 1), new PopEntry(0, ushort.MaxValue, "", 0, 0) }),
    }.Select(m => new object[] { m });

    // The largest legal sample per message type.
    public static IEnumerable<object[]> WorstCases() => new IMessage[]
    {
        new Hello(ushort.MaxValue, Long3Byte, Long3Byte, Long3Byte, Long3Byte),
        new Welcome(255, 255),
        new Reject(Long3Byte),
        new Ping(),
        new LobbyState(Enumerable.Range(0, Codec.MaxPlayers).Select(i => new LobbyPlayer((byte)i, Long3Byte, 5, true)).ToArray()),
        new Ready(255, true),
        new ForceStart(),
        new LevelEnter(int.MaxValue, int.MaxValue, int.MinValue, 10f, new byte[Codec.MaxWaveBlob]),
        new PlaceReq(255, int.MaxValue, 255, 255, uint.MaxValue),
        new ShovelReq(255, 255, 255, uint.MaxValue),
        new CollectSunReq(255, ushort.MaxValue, uint.MaxValue),
        new Applied(uint.MaxValue, 255, 255, ushort.MaxValue, int.MinValue, 255, 255, uint.MaxValue),
        new Rejected(uint.MaxValue, int.MaxValue),
        new SunTotal(uint.MaxValue, int.MaxValue),
        new ZombieSpawned(uint.MaxValue, ushort.MaxValue, int.MaxValue, 255, ushort.MaxValue),
        new Died(uint.MaxValue, 255, ushort.MaxValue, int.MaxValue),
        new SunDropped(uint.MaxValue, ushort.MaxValue, ushort.MaxValue, ushort.MaxValue, int.MaxValue, 255, 255, int.MaxValue, int.MaxValue, true, float.MaxValue, float.MaxValue, ushort.MaxValue, ushort.MaxValue, true),
        new LevelEnd(uint.MaxValue, true),
        new Snapshot(uint.MaxValue, Enumerable.Range(0, Codec.MaxSnapshotEntities).Select(i => Ent((ushort)i)).ToArray()),
        new Fingerprint(uint.MaxValue, ulong.MaxValue),
        new ResyncReq(uint.MaxValue),
        new Resync(uint.MaxValue, int.MaxValue,
            Enumerable.Range(0, Codec.MaxResyncPlants).Select(i => new PlantCell((ushort)i, int.MaxValue, 255, 255, long.MaxValue)).ToArray(),
            Enumerable.Range(0, Codec.MaxResyncZombies).Select(i => new ZombieCell((ushort)i, int.MaxValue, 255, ushort.MaxValue, long.MaxValue)).ToArray()),
        new Cursor(255, ushort.MaxValue, ushort.MaxValue, 255, int.MinValue),
        new Leave(255),
        new HostPlants(Enumerable.Range(0, Codec.MaxHostPlants).ToArray()),
        new PlantSpawned(uint.MaxValue, ushort.MaxValue, int.MaxValue, 255, 255),
        new BulletSpawned(uint.MaxValue, ushort.MaxValue, int.MaxValue, 255, 255, ushort.MaxValue, ushort.MaxValue, float.MaxValue, float.MaxValue, float.MaxValue, int.MaxValue, ushort.MaxValue, true),
        new EntityAction(uint.MaxValue, ushort.MaxValue, ushort.MaxValue),
        new SpeedChange(uint.MaxValue, float.MaxValue),
        new AnimSnapshot(uint.MaxValue, Enumerable.Range(0, Codec.MaxAnimEntries).Select(i => new AnimEntry((ushort)i, int.MinValue, ushort.MaxValue, ushort.MaxValue)).ToArray()),
        new ArmorUpdate(uint.MaxValue, Enumerable.Range(0, Codec.MaxArmorEntries).Select(i => new ArmorEntry((ushort)i, int.MinValue, int.MaxValue)).ToArray()),
        new MowerStarted(uint.MaxValue, 255),
        new EffectChanged(uint.MaxValue, ushort.MaxValue, 255, true, float.MaxValue, float.MaxValue),
        new PlantStateUpdate(uint.MaxValue, Enumerable.Range(0, Codec.MaxPlantStateEntries).Select(i => new PlantStateEntry((ushort)i, int.MaxValue, int.MinValue)).ToArray()),
        new WaveEvent(uint.MaxValue, int.MaxValue, true, 255, Enumerable.Repeat(ushort.MaxValue, Codec.MaxWaveSounds).ToArray(), new string('一', 40)),
        new ZombieCall(uint.MaxValue, ushort.MaxValue, 255, int.MinValue, 255),
        new HitFlashes(uint.MaxValue, Enumerable.Range(0, Codec.MaxHitEntries).Select(i => new HitEntry((ushort)i, float.MaxValue)).ToArray()),
        new NumberPops(uint.MaxValue, Enumerable.Range(0, Codec.MaxPopEntries).Select(i => new PopEntry(ushort.MaxValue, ushort.MaxValue, new string('一', 40), uint.MaxValue, 255)).ToArray()),
    }.Select(m => new object[] { m });

    [Fact]
    public void Samples_cover_every_message_type()
    {
        var covered = Samples().Select(s => ((IMessage)s[0]).Type).ToHashSet();
        Assert.Equal(Enum.GetValues<MessageType>().ToHashSet(), covered);
        var worst = WorstCases().Select(s => ((IMessage)s[0]).Type).ToHashSet();
        Assert.Equal(Enum.GetValues<MessageType>().ToHashSet(), worst);
    }

    [Theory, MemberData(nameof(Samples))]
    public void Every_message_round_trips(IMessage m)
    {
        var buf = new byte[Codec.MaxFrame];
        int n = Codec.Encode(m, buf);
        var back = Codec.Decode(buf.AsSpan(0, n));
        AssertDeepEqual(m, back);
    }

    [Theory, MemberData(nameof(WorstCases))]
    public void Encoded_size_never_exceeds_MaxSize(IMessage m)
    {
        var buf = new byte[64 * 1024];
        int n = Codec.Encode(m, buf);
        Assert.InRange(n, 1, Codec.MaxSize(m.Type));
        Assert.True(Codec.MaxSize(m.Type) <= Codec.MaxFrame, $"{m.Type} MaxSize {Codec.MaxSize(m.Type)} > {Codec.MaxFrame}");
    }

    [Fact]
    public void Name_is_cut_to_16_chars_utf8()
    {
        const string name = "لاعب_玩家_PlayerNameTooLong";
        var buf = new byte[Codec.MaxFrame];
        int n = Codec.Encode(new Hello(1, "h", "4.2", name, ""), buf);
        var back = (Hello)Codec.Decode(buf.AsSpan(0, n));
        Assert.Equal(name[..16], back.Name);
    }

    [Fact]
    public void Quant_error_is_below_0_001()
    {
        for (float v = -32f; v <= 32f; v += 0.37f)
            Assert.True(Math.Abs(Quant.Unpack(Quant.Pack(v)) - v) < 0.001f, $"v={v}");
        Assert.Equal(-32f, Quant.Unpack(Quant.Pack(-1000f)));
        Assert.Equal(32f, Quant.Unpack(Quant.Pack(1000f)));
    }

    [Fact]
    public void Decode_of_truncated_frame_throws_FormatException()
    {
        var buf = new byte[Codec.MaxFrame];
        int n = Codec.Encode(new Applied(1, 2, 3, 4, 5, 6, 7, 8), buf);
        for (int cut = 0; cut < n; cut++)
            Assert.Throws<FormatException>(() => Codec.Decode(buf.AsSpan(0, cut)));
    }

    [Fact]
    public void Decode_of_unknown_type_throws_FormatException()
    {
        Assert.Throws<FormatException>(() => Codec.Decode(new byte[] { 0xEE }));
    }

    [Fact]
    public void Decode_of_oversized_array_count_throws_FormatException()
    {
        // HostPlants with a declared count above the cap must not allocate a huge array.
        var bad = new byte[] { (byte)MessageType.HostPlants, 0xFF, 0xFF };
        Assert.Throws<FormatException>(() => Codec.Decode(bad));
    }

    static void AssertDeepEqual(object? expected, object? actual, string path = "msg")
    {
        if (expected is null || actual is null) { Assert.Equal(expected, actual); return; }
        Assert.Equal(expected.GetType(), actual.GetType());
        var t = expected.GetType();
        if (t.IsPrimitive || t.IsEnum || expected is string) { Assert.True(Equals(expected, actual), $"{path}: {expected} != {actual}"); return; }
        if (expected is IList el && actual is IList al)
        {
            Assert.True(el.Count == al.Count, $"{path}: length {el.Count} != {al.Count}");
            for (int i = 0; i < el.Count; i++) AssertDeepEqual(el[i], al[i], $"{path}[{i}]");
            return;
        }
        foreach (var p in t.GetProperties().Where(p => p.GetIndexParameters().Length == 0))
            AssertDeepEqual(p.GetValue(expected), p.GetValue(actual), $"{path}.{p.Name}");
        foreach (var f in t.GetFields().Where(f => !f.IsStatic))
            AssertDeepEqual(f.GetValue(expected), f.GetValue(actual), $"{path}.{f.Name}");
    }
}
