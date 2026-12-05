using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Sync;

/// <summary>
/// Joiner: eases entities toward the host's positions. The error is measured once, then removed
/// over <see cref="Duration"/> as an offset, so the entity keeps its own movement meanwhile.
/// Errors above <see cref="SnapDistance"/> jump straight into place.
/// </summary>
public sealed class Smoother
{
    public const float Duration = 0.1f, SnapDistance = 0.5f;

    public const long KeepHp = long.MinValue;

    sealed class Fix { public float TargetX, TargetY, OffX, OffY, Left; public long Hp = KeepHp; public bool Measured; }

    readonly Dictionary<int, Fix> _fixes = new();
    readonly Dictionary<int, (float x, float y, long hp)> _now = new();
    readonly List<(int handle, EntityKind kind, float x, float y, long hp)> _read = new();
    readonly List<int> _done = new();

    public int Pending => _fixes.Count;

    /// <summary>Total distance the corrections moved things since <see cref="ResetMoved"/>.</summary>
    public float MovedTotal { get; private set; }
    public void ResetMoved() => MovedTotal = 0;

    /// <summary>Eases toward (x, y). A given <paramref name="hp"/> is applied right away.</summary>
    public void Target(int handle, float x, float y, long hp = KeepHp)
    {
        if (!_fixes.TryGetValue(handle, out var f)) _fixes[handle] = f = new Fix();
        f.TargetX = x; f.TargetY = y; f.Hp = hp; f.Measured = false;
    }

    public void Tick(float dt, IGameBridge g)
    {
        if (_fixes.Count == 0) return;
        g.ReadEntities(_read);
        _now.Clear();
        foreach (var (h, _, x, y, hp) in _read) _now[h] = (x, y, hp);

        _done.Clear();
        foreach (var (h, f) in _fixes)
        {
            if (!_now.TryGetValue(h, out var cur)) { _done.Add(h); continue; }
            if (f.Hp != KeepHp) { cur.hp = f.Hp; f.Hp = KeepHp; }
            if (!f.Measured)
            {
                f.OffX = f.TargetX - cur.x;
                f.OffY = f.TargetY - cur.y;
                f.Left = Duration;
                f.Measured = true;
                float off = MathF.Sqrt(f.OffX * f.OffX + f.OffY * f.OffY);
                if (off > SnapDistance)
                {
                    MovedTotal += off;
                    g.ApplyCorrection(h, f.TargetX, f.TargetY, cur.hp);
                    _done.Add(h);
                    continue;
                }
            }
            float k = Math.Min(1f, dt / f.Left);
            float sx = f.OffX * k, sy = f.OffY * k;
            MovedTotal += MathF.Sqrt(sx * sx + sy * sy);
            g.ApplyCorrection(h, cur.x + sx, cur.y + sy, cur.hp);
            f.OffX -= sx; f.OffY -= sy; f.Left -= dt;
            if (f.Left <= 1e-6f) _done.Add(h);
        }
        foreach (var h in _done) _fixes.Remove(h);
    }

    public void Clear() => _fixes.Clear();
}
