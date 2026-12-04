using FusionCoop.Core.Protocol;
using FusionCoop.Core.Sync;
using Xunit;

namespace FusionCoop.Core.Tests;

public class ArbiterTests
{
    const int Pea = 1, Sunflower = 2, Fused = 12, Cherry = 3, Triple = 123;

    readonly FakeGameBridge _g = new() { Sun = 500 };
    readonly ActionArbiter _a;

    public ArbiterTests()
    {
        _g.Fusions[(Pea, Sunflower)] = Fused;
        _g.Fusions[(Fused, Cherry)] = Triple;
        _a = new ActionArbiter(_g, new SunBank(_g), new NetIds());
    }

    [Fact]
    public void Place_spends_sun_and_assigns_netId()
    {
        var m = Assert.IsType<Applied>(_a.Handle(new PlaceReq(1, Pea, 2, 3, 77)));
        Assert.Equal(400, _g.Sun);
        Assert.Equal(ActionKind.Place, m.Kind);
        Assert.Equal((byte)1, m.PlayerId);
        Assert.Equal(Pea, m.A);
        Assert.Equal((byte)2, m.Col);
        Assert.Equal((byte)3, m.Row);
        Assert.Equal(77u, m.ClientTag);
        Assert.NotEqual(0, m.NetId);
        Assert.Equal(Pea, _g.CellType(2, 3));
    }

    [Fact]
    public void Not_enough_sun_rejects_with_full_refund()
    {
        _g.Sun = 50;
        var r = Assert.IsType<Rejected>(_a.Handle(new PlaceReq(1, Pea, 0, 0, 5)));
        Assert.Equal(5u, r.ClientTag);
        Assert.Equal(100, r.Refund);
        Assert.Equal(50, _g.Sun);
        Assert.Equal(-1, _g.CellType(0, 0));
    }

    [Fact]
    public void Two_plants_on_same_empty_cell_first_wins_second_refunded()
    {
        Assert.IsType<Applied>(_a.Handle(new PlaceReq(1, Pea, 4, 4, 1)));
        var r = Assert.IsType<Rejected>(_a.Handle(new PlaceReq(2, Pea, 4, 4, 2)));
        Assert.Equal(100, r.Refund);
        Assert.Equal(400, _g.Sun);
    }

    [Fact]
    public void Second_fusion_on_same_cell_is_validated_against_new_state()
    {
        _a.Handle(new PlaceReq(0, Pea, 1, 1, 1));
        // Two players fuse a Sunflower onto the Pea at the same moment: the second no longer fits.
        Assert.IsType<Applied>(_a.Handle(new PlaceReq(1, Sunflower, 1, 1, 2)));
        Assert.Equal(Fused, _g.CellType(1, 1));
        var r = Assert.IsType<Rejected>(_a.Handle(new PlaceReq(2, Sunflower, 1, 1, 3)));
        Assert.Equal(100, r.Refund);
        // A card that fuses with the new plant is accepted.
        Assert.IsType<Applied>(_a.Handle(new PlaceReq(2, Cherry, 1, 1, 4)));
        Assert.Equal(Triple, _g.CellType(1, 1));
        Assert.Equal(200, _g.Sun);
    }

    [Fact]
    public void Seq_increases_by_one_per_Applied()
    {
        var a1 = (Applied)_a.Handle(new PlaceReq(1, Pea, 0, 0, 1));
        _a.Handle(new PlaceReq(1, Pea, 0, 0, 2)); // rejected: no seq used
        var a2 = (Applied)_a.Handle(new PlaceReq(1, Pea, 0, 1, 3));
        var a3 = (Applied)_a.Handle(new ShovelReq(1, 0, 0, 4));
        Assert.Equal(a1.Seq + 1, a2.Seq);
        Assert.Equal(a2.Seq + 1, a3.Seq);
        Assert.Equal(a3.Seq + 1, _a.NextSeq());
    }

    [Fact]
    public void Shovel_on_empty_cell_rejects_without_refund()
    {
        var r = Assert.IsType<Rejected>(_a.Handle(new ShovelReq(1, 5, 5, 9)));
        Assert.Equal(0, r.Refund);
    }

    [Fact]
    public void Same_sun_collected_twice_counts_once()
    {
        var ids = new NetIds();
        var a = new ActionArbiter(_g, new SunBank(_g), ids);
        ushort sunId = ids.Assign(_g.SpawnSun(1, 1, 25));
        Assert.IsType<Applied>(a.Handle(new CollectSunReq(1, sunId, 1)));
        Assert.IsType<Rejected>(a.Handle(new CollectSunReq(2, sunId, 2)));
        Assert.Equal(525, _g.Sun);
    }

    [Fact]
    public void Card_off_the_lawn_is_rejected()
    {
        Assert.IsType<Rejected>(_a.Handle(new PlaceReq(1, Pea, 200, 0, 1)));
        Assert.Equal(500, _g.Sun);
    }
}
