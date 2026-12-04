using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Sync;

/// <summary>
/// Host only: applies player actions one at a time, in arrival order, against the lawn as it is now.
/// Owns the event sequence counter that every host event uses. Game thread only (no locks).
/// </summary>
public sealed class ActionArbiter
{
    readonly IGameBridge _g;
    readonly SunBank _sun;
    readonly NetIds _ids;
    uint _seq;

    public ActionArbiter(IGameBridge g, SunBank sun, NetIds ids)
    {
        _g = g;
        _sun = sun;
        _ids = ids;
    }

    public uint LastSeq => _seq;
    public uint NextSeq() => ++_seq;

    public IMessage Handle(in PlaceReq r)
    {
        int cost = _g.CardCost(r.CardId);
        if (!_g.CanPlace(r.CardId, r.Col, r.Row) || !_sun.TrySpend(cost))
            return new Rejected(r.ClientTag, cost);
        int h = _g.Place(r.CardId, r.Col, r.Row);
        if (h < 0)
        {
            _sun.Add(cost);
            return new Rejected(r.ClientTag, cost);
        }
        return new Applied(NextSeq(), r.PlayerId, ActionKind.Place, _ids.Assign(h), r.CardId, r.Col, r.Row, r.ClientTag);
    }

    public IMessage Handle(in ShovelReq r) =>
        _g.Shovel(r.Col, r.Row)
            ? new Applied(NextSeq(), r.PlayerId, ActionKind.Shovel, 0, 0, r.Col, r.Row, r.ClientTag)
            : new Rejected(r.ClientTag, 0);

    public IMessage Handle(in CollectSunReq r)
    {
        if (!_ids.TryHandle(r.NetId, out int h)) return new Rejected(r.ClientTag, 0);
        int value = _g.CollectSun(h);
        _ids.Forget(r.NetId);
        if (value < 0) return new Rejected(r.ClientTag, 0);
        _sun.Add(value);
        return new Applied(NextSeq(), r.PlayerId, ActionKind.CollectSun, r.NetId, value, 0, 0, r.ClientTag);
    }
}
