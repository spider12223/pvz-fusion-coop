namespace FusionCoop.Core.Sync;

/// <summary>A 64-bit FNV-1a hash of what every player's lawn must agree on: sun, plants by cell, zombie count.</summary>
public static class LawnFingerprint
{
    const ulong Offset = 14695981039346656037UL, Prime = 1099511628211UL;

    public static ulong Of(IGameBridge g)
    {
        ulong h = Offset;
        Mix(ref h, g.Sun);
        foreach (var (col, row, type) in g.PlantGrid().OrderBy(p => p.col).ThenBy(p => p.row).ThenBy(p => p.plantType))
        {
            Mix(ref h, col);
            Mix(ref h, row);
            Mix(ref h, type);
        }
        Mix(ref h, g.ZombieCount);
        return h;
    }

    static void Mix(ref ulong h, int v)
    {
        for (int i = 0; i < 4; i++)
        {
            h ^= (byte)(v >> (8 * i));
            h *= Prime;
        }
    }
}
