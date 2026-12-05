using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Sync;

/// <summary>
/// Everyone's mouse cursor in world units, and what they hold (<see cref="CursorHeld"/>).
/// Decides when this player's own cursor is worth sending: when it changed, at most 15 times a second,
/// and once a second anyway so others know the player is still there.
/// </summary>
public sealed class CursorBoard
{
    public const double SendEvery = 1.0 / 15, KeepAlive = 1, StaleAfter = 3;

    public readonly record struct Seen(float X, float Y, byte Held, int HeldType, double At);

    readonly Dictionary<byte, Seen> _seen = new();
    readonly List<byte> _stale = new();
    Cursor _last;
    double _lastSent = double.NegativeInfinity;

    /// <summary>Other players' cursors by player id.</summary>
    public IReadOnlyDictionary<byte, Seen> All => _seen;

    public void Update(in Cursor c, double now) => _seen[c.PlayerId] = new(Quant.Unpack(c.X), Quant.Unpack(c.Y), c.Held, c.HeldType, now);

    public void Forget(byte playerId) => _seen.Remove(playerId);

    /// <summary>Forgets cursors not heard from for <see cref="StaleAfter"/> seconds (a player who left the window).</summary>
    public void DropStale(double now)
    {
        _stale.Clear();
        foreach (var (id, s) in _seen) if (now - s.At > StaleAfter) _stale.Add(id);
        foreach (var id in _stale) _seen.Remove(id);
    }

    /// <summary>This player's cursor to send now, or null when it is too soon or nothing changed.</summary>
    public Cursor? Next(double now, byte me, float x, float y, byte held, int heldType)
    {
        if (now - _lastSent < SendEvery - 1e-9) return null;
        var c = new Cursor(me, Quant.Pack(x), Quant.Pack(y), held, heldType);
        if (c == _last && now - _lastSent < KeepAlive) return null;
        _last = c;
        _lastSent = now;
        return c;
    }

    public void Clear()
    {
        _seen.Clear();
        _last = default;
        _lastSent = double.NegativeInfinity;
    }
}
