using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using FusionCoop.Core.Net;
using FusionCoop.Core.Protocol;
using Xunit;

namespace FusionCoop.Core.Tests;

public class TransportTests
{
    /// <summary>Polls until <paramref name="poll"/> returns non-null or the timeout passes.</summary>
    internal static T WaitFor<T>(Func<T?> poll, int ms, string what) where T : class
    {
        var sw = Stopwatch.StartNew();
        while (sw.ElapsedMilliseconds < ms)
        {
            var v = poll();
            if (v != null) return v;
            Thread.Sleep(5);
        }
        throw new TimeoutException($"Timed out after {ms} ms waiting for {what}");
    }

    static List<byte> WaitConnected(HostServer host, int count, int ms = 2000)
    {
        var ids = new List<byte>();
        WaitFor(() =>
        {
            while (host.TryReceive(out var e))
                if (e.Event == NetEvent.Connected) ids.Add(e.ConnId);
            return ids.Count >= count ? ids : null;
        }, ms, $"{count} connections");
        return ids;
    }

    static int UnusedPort()
    {
        var l = new TcpListener(IPAddress.Loopback, 0);
        l.Start();
        int p = ((IPEndPoint)l.LocalEndpoint).Port;
        l.Stop();
        return p;
    }

    [Fact]
    public async Task Three_joiners_receive_broadcasts_in_order()
    {
        using var host = new HostServer(0);
        host.Start();
        var clients = new List<JoinClient>();
        for (int i = 0; i < 3; i++) clients.Add(await JoinClient.ConnectAsync("127.0.0.1", host.Port, TimeSpan.FromSeconds(5)));
        try
        {
            WaitConnected(host, 3);
            for (uint i = 0; i < 1000; i++) host.Broadcast(new SunTotal(i, (int)i));

            foreach (var c in clients)
            {
                var got = new List<uint>();
                WaitFor(() =>
                {
                    while (c.TryReceive(out var e))
                        if (e.Msg is SunTotal s) got.Add(s.Seq);
                    return got.Count >= 1000 ? got : null;
                }, 3000, "1000 broadcasts");
                Assert.Equal(Enumerable.Range(0, 1000).Select(i => (uint)i), got);
            }
        }
        finally { clients.ForEach(c => c.Dispose()); }
    }

    [Fact]
    public void Oversize_frame_disconnects_peer()
    {
        using var host = new HostServer(0);
        host.Start();
        using var raw = new TcpClient("127.0.0.1", host.Port);
        byte id = WaitConnected(host, 1)[0];

        raw.GetStream().Write(new byte[] { 0x20, 0x4E }); // declares 20000 bytes
        var gone = WaitFor(() => host.TryReceive(out var e) && e.Event == NetEvent.Disconnected ? (object)e : null, 1000, "Disconnected");
        Assert.Equal(id, ((Inbound)gone).ConnId);
    }

    [Fact]
    public async Task Connect_to_closed_port_fails_within_5s()
    {
        var sw = Stopwatch.StartNew();
        var ex = await Assert.ThrowsAsync<IOException>(() => JoinClient.ConnectAsync("127.0.0.1", UnusedPort(), TimeSpan.FromSeconds(5)));
        Assert.True(sw.Elapsed < TimeSpan.FromSeconds(5.5), $"took {sw.Elapsed}");
        Assert.Contains("Could not reach the host", ex.Message);
    }

    [Fact]
    public async Task Host_dispose_gives_client_Disconnected()
    {
        var host = new HostServer(0);
        host.Start();
        using var c = await JoinClient.ConnectAsync("127.0.0.1", host.Port, TimeSpan.FromSeconds(5));
        WaitConnected(host, 1);
        host.Dispose();
        WaitFor(() => c.TryReceive(out var e) && e.Event == NetEvent.Disconnected ? "ok" : null, 2000, "client Disconnected");
    }

    [Fact]
    public void Silent_peer_times_out_after_5s()
    {
        using var host = new HostServer(0);
        host.Start();
        using var raw = new TcpClient("127.0.0.1", host.Port); // never sends anything
        byte id = WaitConnected(host, 1)[0];
        var sw = Stopwatch.StartNew();
        var gone = (Inbound)WaitFor(() => host.TryReceive(out var e) && e.Event == NetEvent.Disconnected ? (object)e : null, 6000, "timeout Disconnected");
        Assert.Equal(id, gone.ConnId);
        Assert.True(sw.Elapsed > TimeSpan.FromSeconds(4), $"dropped too early: {sw.Elapsed}");
    }

    [Fact]
    public async Task Sixth_joiner_is_refused()
    {
        using var host = new HostServer(0, maxJoiners: 5);
        host.Start();
        var clients = new List<JoinClient>();
        try
        {
            for (int i = 0; i < 5; i++) clients.Add(await JoinClient.ConnectAsync("127.0.0.1", host.Port, TimeSpan.FromSeconds(5)));
            WaitConnected(host, 5);

            using var sixth = await JoinClient.ConnectAsync("127.0.0.1", host.Port, TimeSpan.FromSeconds(5));
            var reject = (Reject)WaitFor(() => sixth.TryReceive(out var e) && e.Msg is Reject r ? (object)r : null, 2000, "Reject");
            Assert.Equal("Party is full (6 players).", reject.Reason);
            WaitFor(() => sixth.TryReceive(out var e) && e.Event == NetEvent.Disconnected ? "ok" : null, 2000, "sixth Disconnected");
        }
        finally { clients.ForEach(c => c.Dispose()); }
    }

    [Fact]
    public async Task Bytes_are_counted()
    {
        using var host = new HostServer(0);
        host.Start();
        using var c = await JoinClient.ConnectAsync("127.0.0.1", host.Port, TimeSpan.FromSeconds(5));
        byte id = WaitConnected(host, 1)[0];
        host.Send(id, new SunTotal(1, 2));
        WaitFor(() => c.TryReceive(out var e) && e.Msg is SunTotal ? "ok" : null, 2000, "SunTotal");
        Assert.True(c.BytesIn >= 2 + Codec.MaxSize(MessageType.SunTotal));
        Assert.True(host.BytesOut(id) >= 2 + Codec.MaxSize(MessageType.SunTotal));
    }
}

public class AcceptResilienceTests
{
    [Fact]
    public async Task Host_keeps_accepting_after_reset_connections()
    {
        using var host = new FusionCoop.Core.Net.HostServer(0);
        host.Start();
        // Clients that connect and reset straight away (as a timed-out connect can do).
        for (int i = 0; i < 30; i++)
        {
            var s = new System.Net.Sockets.Socket(System.Net.Sockets.AddressFamily.InterNetwork, System.Net.Sockets.SocketType.Stream, System.Net.Sockets.ProtocolType.Tcp);
            s.LingerState = new System.Net.Sockets.LingerOption(true, 0);
            s.Connect("127.0.0.1", host.Port);
            s.Close(); // RST
        }
        using var c = await FusionCoop.Core.Net.JoinClient.ConnectAsync("127.0.0.1", host.Port, TimeSpan.FromSeconds(5));
        c.Send(new FusionCoop.Core.Protocol.Ready(1, true));
        TransportTests.WaitFor(() =>
        {
            while (host.TryReceive(out var e)) if (e.Msg is FusionCoop.Core.Protocol.Ready) return "ok";
            return null;
        }, 3000, "the real joiner's message");
    }
}
