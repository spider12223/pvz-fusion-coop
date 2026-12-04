using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Session;

public sealed record PlayerInfo(byte Id, string Name, byte Color, bool Ready);

/// <summary>Who is in the party. Ids and colors are the lowest free (host is id 0 as the first added).</summary>
public sealed class Lobby
{
    readonly List<PlayerInfo> _players = new();

    public IReadOnlyList<PlayerInfo> Players => _players;

    public bool AllReady => _players.Count > 0 && _players.All(p => p.Ready);

    public PlayerInfo Add(string name)
    {
        if (_players.Count >= Codec.MaxPlayers) throw new InvalidOperationException("Party is full (6 players).");
        byte id = LowestFree(p => p.Id);
        byte color = LowestFree(p => p.Color);
        name = string.IsNullOrWhiteSpace(name) ? $"Player {id}" : Codec.Cut(name.Trim(), 16);
        var p = new PlayerInfo(id, name, color, false);
        _players.Add(p);
        _players.Sort((a, b) => a.Id.CompareTo(b.Id));
        return p;
    }

    public void Remove(byte id) => _players.RemoveAll(p => p.Id == id);

    public void SetReady(byte id, bool ready)
    {
        int i = _players.FindIndex(p => p.Id == id);
        if (i >= 0) _players[i] = _players[i] with { Ready = ready };
    }

    public void ClearReady()
    {
        for (int i = 0; i < _players.Count; i++) _players[i] = _players[i] with { Ready = false };
    }

    public LobbyState ToMessage() =>
        new(_players.Select(p => new LobbyPlayer(p.Id, p.Name, p.Color, p.Ready)).ToArray());

    byte LowestFree(Func<PlayerInfo, byte> key)
    {
        for (byte v = 0; ; v++)
            if (!_players.Any(p => key(p) == v)) return v;
    }
}
