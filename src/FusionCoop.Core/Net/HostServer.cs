using System.Buffers;
using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Net;

/// <summary>TCP server for the host. Joiners get connection ids 1..maxJoiners (lowest free first).</summary>
public sealed class HostServer : IHostTransport, IDisposable
{
    public const string FullReason = "Party is full (6 players).";

    readonly int _requestedPort, _maxJoiners;
    readonly ConcurrentDictionary<byte, Connection> _conns = new();
    readonly ConcurrentQueue<Inbound> _inbox = new();
    readonly ManualResetEventSlim _stop = new();
    TcpListener? _listener;

    public HostServer(int port, int maxJoiners = 5)
    {
        _requestedPort = port;
        _maxJoiners = maxJoiners;
    }

    /// <summary>The bound port (useful when constructed with port 0).</summary>
    public int Port { get; private set; }

    public void Start()
    {
        _listener = new TcpListener(IPAddress.Any, _requestedPort);
        _listener.Start();
        Port = ((IPEndPoint)_listener.LocalEndpoint).Port;
        new Thread(AcceptLoop) { IsBackground = true, Name = "FusionCoop accept" }.Start();
        new Thread(HeartbeatLoop) { IsBackground = true, Name = "FusionCoop heartbeat" }.Start();
    }

    public bool TryReceive(out Inbound msg) => _inbox.TryDequeue(out msg);

    public void Send(byte connId, in IMessage m)
    {
        if (_conns.TryGetValue(connId, out var c)) c.Send(m);
    }

    public void Broadcast(in IMessage m, byte? except = null)
    {
        var buf = ArrayPool<byte>.Shared.Rent(Framing.HeaderSize + Codec.MaxSize(m.Type));
        try
        {
            int len = Framing.Write(buf, m);
            foreach (var c in _conns.Values)
                if (c.Id != except) c.SendFrame(buf.AsSpan(0, len));
        }
        finally { ArrayPool<byte>.Shared.Return(buf); }
    }

    /// <summary>Sends <see cref="Reject"/> with the reason, then closes the connection.</summary>
    public void Kick(byte connId, string reason)
    {
        if (!_conns.TryGetValue(connId, out var c)) return;
        c.Send(new Reject(reason));
        c.CloseAfterFlush();
    }

    public long BytesOut(byte connId) => _conns.TryGetValue(connId, out var c) ? c.BytesOut : 0;
    public long BytesIn(byte connId) => _conns.TryGetValue(connId, out var c) ? c.BytesIn : 0;

    void AcceptLoop()
    {
        while (!_stop.IsSet)
        {
            TcpClient tcp;
            try { tcp = _listener!.AcceptTcpClient(); }
            catch (SocketException) when (!_stop.IsSet) { Thread.Sleep(50); continue; } // e.g. a client reset before accept
            catch (Exception) { return; } // listener stopped

            byte id = FreeId();
            if (id == 0) { RefuseFull(tcp); continue; }

            try
            {
                var conn = new Connection(id, tcp, OnInbound);
                _conns[id] = conn;
                _inbox.Enqueue(new Inbound(id, null, NetEvent.Connected));
                conn.Start();
            }
            catch (Exception)
            {
                _conns.TryRemove(id, out _);
                tcp.Close();
            }
        }
    }

    byte FreeId()
    {
        for (int i = 1; i <= _maxJoiners; i++)
            if (!_conns.ContainsKey((byte)i)) return (byte)i;
        return 0;
    }

    static void RefuseFull(TcpClient tcp)
    {
        try
        {
            tcp.NoDelay = true;
            var buf = new byte[Framing.HeaderSize + Codec.MaxSize(MessageType.Reject)];
            int len = Framing.Write(buf, new Reject(FullReason));
            tcp.GetStream().Write(buf, 0, len);
            tcp.Client.Shutdown(SocketShutdown.Send);
        }
        catch (Exception) { }
        finally { tcp.Close(); }
    }

    void OnInbound(Inbound e)
    {
        if (e.Event == NetEvent.Disconnected) _conns.TryRemove(e.ConnId, out _);
        _inbox.Enqueue(e);
    }

    void HeartbeatLoop()
    {
        long lastPing = 0;
        while (!_stop.Wait(Connection.CheckMs))
        {
            long now = Environment.TickCount64;
            bool ping = now - lastPing >= Connection.HeartbeatMs;
            if (ping) lastPing = now;
            foreach (var c in _conns.Values)
            {
                if (now - c.LastHeardMs > Connection.TimeoutMs) c.Close();
                else if (ping) c.Send(new Ping());
            }
        }
    }

    public void Dispose()
    {
        if (_stop.IsSet) return;
        _stop.Set();
        try { _listener?.Stop(); } catch (Exception) { }
        foreach (var c in _conns.Values) c.Close();
    }
}
