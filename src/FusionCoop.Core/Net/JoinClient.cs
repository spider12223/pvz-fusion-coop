using System.Collections.Concurrent;
using System.Net.Sockets;
using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Net;

/// <summary>A joiner's connection to the host. Inbound events carry ConnId 0 (the host).</summary>
public sealed class JoinClient : IDisposable
{
    readonly Connection _conn;
    readonly ConcurrentQueue<Inbound> _inbox = new();
    readonly ManualResetEventSlim _stop = new();

    JoinClient(TcpClient tcp)
    {
        _conn = new Connection(0, tcp, OnInbound);
        _conn.Start();
        new Thread(HeartbeatLoop) { IsBackground = true, Name = "FusionCoop heartbeat" }.Start();
    }

    public static async Task<JoinClient> ConnectAsync(string host, int port, TimeSpan timeout)
    {
        var tcp = new TcpClient();
        try
        {
            using var cts = new CancellationTokenSource(timeout);
            await tcp.ConnectAsync(host, port, cts.Token).ConfigureAwait(false);
            return new JoinClient(tcp);
        }
        catch (Exception e) when (e is SocketException or OperationCanceledException or ArgumentException)
        {
            tcp.Dispose();
            throw new IOException(
                $"Could not reach the host at {host}:{port}. Check the IP, that the host pressed Host, " +
                "and that you are both on the same Radmin VPN network.", e);
        }
    }

    public long BytesIn => _conn.BytesIn;
    public long BytesOut => _conn.BytesOut;
    public bool IsConnected => !_conn.IsClosed;

    public void Send(in IMessage m) => _conn.Send(m);

    public bool TryReceive(out Inbound msg) => _inbox.TryDequeue(out msg);

    void OnInbound(Inbound e)
    {
        if (e.Event == NetEvent.Disconnected) _stop.Set();
        _inbox.Enqueue(e);
    }

    void HeartbeatLoop()
    {
        long lastPing = 0;
        while (!_stop.Wait(Connection.CheckMs))
        {
            long now = Environment.TickCount64;
            if (now - _conn.LastHeardMs > Connection.TimeoutMs) _conn.Close();
            else if (now - lastPing >= Connection.HeartbeatMs) { lastPing = now; _conn.Send(new Ping()); }
        }
    }

    public void Dispose()
    {
        _stop.Set();
        _conn.Close();
    }
}
