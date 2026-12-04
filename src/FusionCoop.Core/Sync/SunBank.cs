namespace FusionCoop.Core.Sync;

/// <summary>The host's shared sun total. Stored in the game's own counter so the HUD always shows it.</summary>
public sealed class SunBank
{
    readonly IGameBridge _g;
    public SunBank(IGameBridge g) => _g = g;

    public int Total => _g.Sun;

    public bool TrySpend(int n)
    {
        if (n < 0 || _g.Sun < n) return false;
        _g.Sun -= n;
        return true;
    }

    public void Add(int n)
    {
        if (n > 0) _g.Sun += n;
    }
}
