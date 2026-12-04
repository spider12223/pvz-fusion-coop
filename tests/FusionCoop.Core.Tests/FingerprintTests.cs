using FusionCoop.Core.Protocol;
using FusionCoop.Core.Sync;
using Xunit;

namespace FusionCoop.Core.Tests;

public class FingerprintTests
{
    static FakeGameBridge Lawn(params (int card, int col, int row)[] plants)
    {
        var g = new FakeGameBridge { Sun = 300 };
        foreach (var (card, col, row) in plants) g.Place(card, col, row);
        g.SpawnZombie(1, 0, 8);
        return g;
    }

    [Fact]
    public void Same_lawn_same_hash() =>
        Assert.Equal(LawnFingerprint.Of(Lawn((1, 0, 0), (2, 3, 4))), LawnFingerprint.Of(Lawn((1, 0, 0), (2, 3, 4))));

    [Fact]
    public void Order_of_plants_does_not_matter() =>
        Assert.Equal(LawnFingerprint.Of(Lawn((1, 0, 0), (2, 3, 4))), LawnFingerprint.Of(Lawn((2, 3, 4), (1, 0, 0))));

    [Fact]
    public void Different_sun_different_hash()
    {
        var a = Lawn((1, 0, 0));
        var b = Lawn((1, 0, 0));
        b.Sun = 325;
        Assert.NotEqual(LawnFingerprint.Of(a), LawnFingerprint.Of(b));
    }

    [Fact]
    public void Different_plant_type_or_cell_different_hash()
    {
        Assert.NotEqual(LawnFingerprint.Of(Lawn((1, 0, 0))), LawnFingerprint.Of(Lawn((2, 0, 0))));
        Assert.NotEqual(LawnFingerprint.Of(Lawn((1, 0, 0))), LawnFingerprint.Of(Lawn((1, 0, 1))));
    }

    [Fact]
    public void Different_zombie_count_different_hash()
    {
        var a = Lawn((1, 0, 0));
        var b = Lawn((1, 0, 0));
        b.SpawnZombie(1, 2, 8);
        Assert.NotEqual(LawnFingerprint.Of(a), LawnFingerprint.Of(b));
    }
}
