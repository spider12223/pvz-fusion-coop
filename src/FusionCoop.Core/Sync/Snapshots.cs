using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Sync;

/// <summary>
/// Host: builds delta snapshots — only entities whose packed position or HP changed since they were last sent.
/// Every 0.05 s while 40 or fewer things change, 0.1 s up to 120, then 0.2 s (keeps a joiner under ~20 KB/s).
/// Reuses its buffers between calls.
/// The returned Snapshot has Seq 0; the session stamps it.
/// </summary>
public sealed class SnapshotWriter
{
    public const double FastInterval = 0.05, Interval = 0.1, BusyInterval = 0.2;
    public const int FastThreshold = 40, BusyThreshold = 120;
    /// <summary>Position changes smaller than this many quanta (~0.008 world units) are not worth sending.</summary>
    const int DeadBand = 8;

    struct Sent { public ushort X, Y; public long Hp; public int Gen; }

    readonly List<(int handle, EntityKind kind, float x, float y, long hp)> _read = new();
    readonly Dictionary<ushort, Sent> _sent = new();
    readonly List<EntityState> _changed = new();
    readonly List<ushort> _stale = new();
    double _last = double.NegativeInfinity, _interval = FastInterval;
    int _gen;

    /// <summary>Bullets fly the same way everywhere once fired, so they are only sent for the dev sync stats.</summary>
    public bool IncludeBullets { get; set; }

    public Snapshot? Next(double now, IGameBridge g, NetIds ids)
    {
        if (now - _last < _interval - 1e-9) return null;

        g.ReadEntities(_read);
        _gen++;
        _changed.Clear();
        int totalChanged = 0;
        foreach (var (handle, kind, x, y, hp) in _read)
        {
            if (kind == EntityKind.Bullet && !IncludeBullets) continue;
            if (!ids.TryNetId(handle, out var id)) continue;
            ushort qx = Quant.Pack(x), qy = Quant.Pack(y);
            bool known = _sent.TryGetValue(id, out var s);
            if (known) { s.Gen = _gen; _sent[id] = s; }
            if (known && Math.Abs(qx - s.X) <= DeadBand && Math.Abs(qy - s.Y) <= DeadBand && hp == s.Hp) continue;

            totalChanged++;
            if (_changed.Count >= Codec.MaxSnapshotEntities) continue; // the rest stay "changed" for next time
            _changed.Add(new EntityState { NetId = id, Kind = kind, X = qx, Y = qy, Hp = hp });
            _sent[id] = new Sent { X = qx, Y = qy, Hp = hp, Gen = _gen };
        }

        DropGone();
        if (_changed.Count == 0) return null;
        _last = now;
        _interval = totalChanged > BusyThreshold ? BusyInterval : totalChanged > FastThreshold ? Interval : FastInterval;
        return new Snapshot(0, _changed.ToArray());
    }

    /// <summary>Forget everything sent (new level, or before a full resync).</summary>
    public void Reset()
    {
        _sent.Clear();
        _last = double.NegativeInfinity;
        _interval = FastInterval;
    }

    void DropGone()
    {
        _stale.Clear();
        foreach (var (id, s) in _sent) if (s.Gen != _gen) _stale.Add(id);
        foreach (var id in _stale) _sent.Remove(id);
    }
}
