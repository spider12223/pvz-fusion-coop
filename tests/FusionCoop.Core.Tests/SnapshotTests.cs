using FusionCoop.Core.Net;
using FusionCoop.Core.Protocol;
using FusionCoop.Core.Sync;
using Xunit;

namespace FusionCoop.Core.Tests;

public class SnapshotTests
{
    readonly FakeGameBridge _g = new();
    readonly NetIds _ids = new();
    readonly SnapshotWriter _w = new();

    int Zombie(float x, int row = 0)
    {
        int h = _g.SpawnZombie(1, row, x);
        _ids.Assign(h);
        return h;
    }

    [Fact]
    public void Only_changed_entities_are_sent()
    {
        int a = Zombie(5), b = Zombie(6), c = Zombie(7);
        Assert.Equal(3, _w.Next(0, _g, _ids)!.Value.Changed.Length);

        _g.ApplyCorrection(b, 5.5f, 0, 270);
        var s = _w.Next(0.1, _g, _ids)!.Value;
        Assert.Single(s.Changed);
        Assert.True(_ids.TryNetId(b, out var bid));
        Assert.Equal(bid, s.Changed[0].NetId);
        Assert.Equal(Quant.Pack(5.5f), s.Changed[0].X);

        Assert.Null(_w.Next(0.2, _g, _ids));
        _g.ApplyCorrection(c, 7, 0, 100); // HP change alone counts
        Assert.Equal(c, Handle(_w.Next(0.3, _g, _ids)!.Value.Changed[0].NetId));
        _ = a;
    }

    [Fact]
    public void Entities_without_netId_are_not_sent()
    {
        _g.SpawnZombie(1, 0, 3); // never assigned an id
        Assert.Null(_w.Next(0, _g, _ids));
    }

    [Fact]
    public void Interval_is_0_05s_up_to_40_changed_0_1s_up_to_120_then_0_2s()
    {
        var hs = Enumerable.Range(0, 10).Select(i => Zombie(i)).ToList();
        void MoveAll(List<int> list, float t) { foreach (var h in list) _g.ApplyCorrection(h, t + h * 0.01f, 0, 270); }

        MoveAll(hs, 1); Assert.NotNull(_w.Next(0.0, _g, _ids));       // 10 changed: every 0.05 s
        MoveAll(hs, 2); Assert.Null(_w.Next(0.03, _g, _ids));
        Assert.NotNull(_w.Next(0.05, _g, _ids));

        hs.AddRange(Enumerable.Range(0, 40).Select(i => Zombie(i % 30)));
        MoveAll(hs, 3); Assert.Equal(50, _w.Next(0.10, _g, _ids)!.Value.Changed.Length); // 50 changed: every 0.1 s
        MoveAll(hs, 4); Assert.Null(_w.Next(0.17, _g, _ids));
        Assert.NotNull(_w.Next(0.20, _g, _ids));

        hs.AddRange(Enumerable.Range(0, 81).Select(i => Zombie(i % 30)));
        MoveAll(hs, 5); Assert.Equal(131, _w.Next(0.30, _g, _ids)!.Value.Changed.Length); // 131 changed: every 0.2 s
        MoveAll(hs, 6); Assert.Null(_w.Next(0.40, _g, _ids));
        Assert.NotNull(_w.Next(0.50, _g, _ids));
    }

    [Fact]
    public void Dead_entities_are_dropped_and_not_resent()
    {
        int a = Zombie(1);
        _w.Next(0, _g, _ids);
        _g.Kill(EntityKind.Zombie, a);
        Assert.Null(_w.Next(0.1, _g, _ids));
    }

    [Fact]
    public void Bandwidth_under_20KB_per_s()
    {
        var zombies = Enumerable.Range(0, 60).Select(i => Zombie(9 + (i % 5) * 0.1f, i % 6)).ToList();
        var plants = new List<int>();
        for (int i = 0; i < 45; i++) { int h = _g.Place(100 + i, i % 9, i / 9); _ids.Assign(h); plants.Add(h); }

        const float dt = 1f / 60;
        var buf = new byte[Codec.MaxFrame + Framing.HeaderSize];
        long bytes = 0;
        for (int f = 0; f < 600; f++)
        {
            float t = f * dt;
            foreach (var z in zombies) { var e = _g.Entities[z]; _g.ApplyCorrection(z, e.X - 0.25f * dt, e.Y, e.Hp); }
            foreach (var p in plants) { var e = _g.Entities[p]; _g.ApplyCorrection(p, e.X, e.Y, e.Hp - 1); }
            var s = _w.Next(t, _g, _ids);
            if (s != null) bytes += Framing.Write(buf, s.Value) + 40;
        }
        Assert.True(bytes < 200_000, $"{bytes} bytes in 10 s");
    }

    [Fact]
    public void Snapshot_is_capped_at_codec_limit()
    {
        for (int i = 0; i < Codec.MaxSnapshotEntities + 50; i++) Zombie(i % 20);
        Assert.Equal(Codec.MaxSnapshotEntities, _w.Next(0, _g, _ids)!.Value.Changed.Length);
        Assert.Equal(50, _w.Next(0.2, _g, _ids)!.Value.Changed.Length); // the rest go next time
    }

    [Fact]
    public void Large_zombie_health_survives_the_trip()
    {
        int z = Zombie(5);
        _g.ApplyCorrection(z, 5, 0, 7_000_000_000L);
        var s = _w.Next(0, _g, _ids)!.Value;
        Assert.Equal(7_000_000_000L, s.Changed.Single().Hp);
        var sm = new Smoother();
        int other = _g.SpawnZombie(1, 0, 5);
        sm.Target(other, 5, 0, s.Changed[0].Hp);
        sm.Tick(0.016f, _g);
        Assert.Equal(7_000_000_000L, _g.Entities[other].Hp);
    }

    [Fact]
    public void Smoother_lerps_small_error_over_0_1s()
    {
        var sm = new Smoother();
        int h = _g.SpawnZombie(1, 0, 1f);
        sm.Target(h, 1.3f, 0);
        sm.Tick(0.05f, _g);
        Assert.Equal(1.15f, _g.Entities[h].X, 3);
        sm.Tick(0.05f, _g);
        Assert.Equal(1.3f, _g.Entities[h].X, 3);
        sm.Tick(0.05f, _g);
        Assert.Equal(1.3f, _g.Entities[h].X, 3);
    }

    [Fact]
    public void Smoother_keeps_local_movement_while_correcting()
    {
        var sm = new Smoother();
        int h = _g.SpawnZombie(1, 0, 1f);
        sm.Target(h, 1.2f, 0);              // host says +0.2
        sm.Tick(0.05f, _g);                  // half the correction applied
        _g.ApplyCorrection(h, _g.Entities[h].X - 0.05f, 0, 270); // the zombie walks on its own
        sm.Tick(0.05f, _g);
        Assert.Equal(1.15f, _g.Entities[h].X, 3); // 1 + 0.2 - 0.05
    }

    [Fact]
    public void Smoother_snaps_error_over_0_5()
    {
        var sm = new Smoother();
        int h = _g.SpawnZombie(1, 0, 1f);
        sm.Target(h, 2f, 0);
        sm.Tick(0.016f, _g);
        Assert.Equal(2f, _g.Entities[h].X, 3);
    }

    [Fact]
    public void Smoother_ignores_unknown_handles()
    {
        var sm = new Smoother();
        sm.Target(999, 1, 1);
        sm.Tick(0.1f, _g); // no throw
    }

    int Handle(ushort netId) => _ids.TryHandle(netId, out var h) ? h : -1;
}
