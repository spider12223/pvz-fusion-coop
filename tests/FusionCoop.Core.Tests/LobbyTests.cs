using FusionCoop.Core.Protocol;
using FusionCoop.Core.Session;
using Xunit;

namespace FusionCoop.Core.Tests;

public class LobbyTests
{
    const string HostHash = "aaaaaaaaaaaa", HostGame = "4.2", Pw = "secret";

    static Hello Hi(string hash = HostHash, string game = HostGame, string pw = Pw, ushort proto = Handshake.Protocol) =>
        new(proto, hash, game, "Joiner", pw);

    [Fact]
    public void Matching_hello_is_accepted()
    {
        Assert.Null(Handshake.Check(Hi(), HostHash, HostGame, Pw, levelInProgress: false));
    }

    [Fact]
    public void Version_mismatch_rejects()
    {
        var r = Handshake.Check(Hi(hash: "bbbbbbbbbbbb", game: "4.1"), HostHash, HostGame, Pw, false);
        Assert.Equal("Version mismatch: host has mod aaaaaaaaaaaa on game 4.2, you have mod bbbbbbbbbbbb on game 4.1.", r?.Reason);
    }

    [Fact]
    public void Protocol_mismatch_rejects_as_version_mismatch()
    {
        var r = Handshake.Check(Hi(proto: 99), HostHash, HostGame, Pw, false);
        Assert.StartsWith("Version mismatch:", r?.Reason);
    }

    [Fact]
    public void Wrong_password_rejects()
    {
        Assert.Equal("Wrong password.", Handshake.Check(Hi(pw: "nope"), HostHash, HostGame, Pw, false)?.Reason);
    }

    [Fact]
    public void Empty_host_password_accepts_any()
    {
        Assert.Null(Handshake.Check(Hi(pw: "whatever"), HostHash, HostGame, "", false));
    }

    [Fact]
    public void Join_during_level_rejects()
    {
        Assert.Equal("A level is in progress. Join when the host is back in the menu.",
            Handshake.Check(Hi(), HostHash, HostGame, Pw, levelInProgress: true)?.Reason);
    }

    [Fact]
    public void Host_is_id_0_and_ids_are_lowest_free()
    {
        var l = new Lobby();
        Assert.Equal(0, l.Add("Host").Id);
        Assert.Equal(1, l.Add("A").Id);
        Assert.Equal(2, l.Add("B").Id);
        l.Remove(1);
        Assert.Equal(1, l.Add("C").Id);
    }

    [Fact]
    public void Colors_are_unique_and_reused_after_leave()
    {
        var l = new Lobby();
        var ps = Enumerable.Range(0, 6).Select(i => l.Add($"P{i}")).ToList();
        Assert.Equal(new byte[] { 0, 1, 2, 3, 4, 5 }, ps.Select(p => p.Color));
        l.Remove(ps[2].Id);
        Assert.Equal(2, l.Add("New").Color);
        Assert.Equal(6, l.Players.Select(p => p.Color).Distinct().Count());
    }

    [Fact]
    public void Seventh_player_throws()
    {
        var l = new Lobby();
        for (int i = 0; i < 6; i++) l.Add($"P{i}");
        Assert.Throws<InvalidOperationException>(() => l.Add("Too many"));
    }

    [Fact]
    public void AllReady_true_only_when_every_player_ready()
    {
        var l = new Lobby();
        var a = l.Add("Host"); var b = l.Add("A"); var c = l.Add("B");
        Assert.False(l.AllReady);
        l.SetReady(a.Id, true); l.SetReady(b.Id, true);
        Assert.False(l.AllReady);
        l.SetReady(c.Id, true);
        Assert.True(l.AllReady);
        l.SetReady(b.Id, false);
        Assert.False(l.AllReady);
        l.Remove(b.Id);
        Assert.True(l.AllReady);
    }

    [Fact]
    public void Blank_name_becomes_Player_N()
    {
        var l = new Lobby();
        l.Add("Host");
        Assert.Equal("Player 1", l.Add("   ").Name);
    }
}
