namespace FusionCoop.Core.Sync;

/// <summary>Maps the host's network ids to this game's local handles. Id 0 means "none".</summary>
public sealed class NetIds
{
    readonly Dictionary<ushort, int> _toHandle = new();
    readonly Dictionary<int, ushort> _toId = new();
    ushort _next = 1;

    public int Count => _toHandle.Count;

    /// <summary>Host: gives <paramref name="handle"/> an id (the same one if it already has one).</summary>
    public ushort Assign(int handle)
    {
        if (_toId.TryGetValue(handle, out var existing)) return existing;
        if (_toHandle.Count >= ushort.MaxValue - 1) throw new InvalidOperationException("Out of network ids");
        while (_next == 0 || _toHandle.ContainsKey(_next)) _next++;
        Bind(_next, handle);
        return _next++;
    }

    /// <summary>Joiner: records the id the host chose for a local object.</summary>
    public void Bind(ushort netId, int handle)
    {
        if (_toHandle.TryGetValue(netId, out var old)) _toId.Remove(old);
        if (_toId.TryGetValue(handle, out var oldId)) _toHandle.Remove(oldId);
        _toHandle[netId] = handle;
        _toId[handle] = netId;
    }

    public bool TryHandle(ushort netId, out int handle) => _toHandle.TryGetValue(netId, out handle);
    public bool TryNetId(int handle, out ushort netId) => _toId.TryGetValue(handle, out netId);

    public void Forget(ushort netId)
    {
        if (_toHandle.Remove(netId, out var h)) _toId.Remove(h);
    }

    public void Clear()
    {
        _toHandle.Clear();
        _toId.Clear();
        _next = 1;
    }
}
