using System.Buffers;
using System.Collections.Concurrent;
using System.Net.Sockets;
using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Net;

public enum NetEvent { Message, Connected, Disconnected }

public readonly record struct Inbound(byte ConnId, IMessage? Msg, NetEvent Event);

/// <summary>
/// One TCP peer: a receive thread and a send thread. Pings are handled here and never surfaced.
/// Disconnected is reported exactly once.
/// </summary>
public sealed class Connection
{
    public const int HeartbeatMs = 1000, TimeoutMs = 5000;
    /// <summary>How often owners check for silent peers, so a drop is noticed within TimeoutMs + CheckMs.</summary>
    public const int CheckMs = 250;
    const int MaxQueuedFrames = 1024; // a peer this far behind is stalled; drop it rather than grow memory

    public byte Id { get; }
    public long BytesIn => Interlocked.Read(ref _bytesIn);
    public long BytesOut => Interlocked.Read(ref _bytesOut);
    internal long LastHeardMs => Interlocked.Read(ref _lastHeard);

    readonly TcpClient _tcp;
    readonly NetworkStream _stream;
    readonly Action<Inbound> _sink;
    readonly BlockingCollection<(byte[] buf, int len)> _sendQ = new(MaxQueuedFrames);
    long _bytesIn, _bytesOut, _lastHeard;
    int _closed;

    public Connection(byte id, TcpClient tcp, Action<Inbound> sink)
    {
        Id = id;
        _tcp = tcp;
        _tcp.NoDelay = true;
        _stream = tcp.GetStream();
        _sink = sink;
        _lastHeard = Environment.TickCount64;
    }

    public void Start()
    {
        new Thread(ReceiveLoop) { IsBackground = true, Name = $"FusionCoop recv {Id}" }.Start();
        new Thread(SendLoop) { IsBackground = true, Name = $"FusionCoop send {Id}" }.Start();
    }

    public bool IsClosed => Volatile.Read(ref _closed) != 0;

    public void Send(in IMessage m)
    {
        var buf = ArrayPool<byte>.Shared.Rent(Framing.HeaderSize + Codec.MaxSize(m.Type));
        int len = Framing.Write(buf, m);
        Enqueue(buf, len);
    }

    /// <summary>Queues an already-framed copy of <paramref name="frame"/>.</summary>
    internal void SendFrame(ReadOnlySpan<byte> frame)
    {
        var buf = ArrayPool<byte>.Shared.Rent(frame.Length);
        frame.CopyTo(buf);
        Enqueue(buf, frame.Length);
    }

    void Enqueue(byte[] buf, int len)
    {
        bool added = false;
        try { added = !IsClosed && _sendQ.TryAdd((buf, len)); }
        catch (InvalidOperationException) { } // adding completed: closing
        if (!added)
        {
            ArrayPool<byte>.Shared.Return(buf);
            if (!IsClosed && !_sendQ.IsAddingCompleted) Close(); // queue full: peer stalled
        }
    }

    /// <summary>Sends what is queued, then closes.</summary>
    public void CloseAfterFlush()
    {
        try { _sendQ.CompleteAdding(); } catch (ObjectDisposedException) { }
    }

    public void Close()
    {
        if (Interlocked.Exchange(ref _closed, 1) != 0) return;
        try { _sendQ.CompleteAdding(); } catch (ObjectDisposedException) { }
        try { _tcp.Close(); } catch { /* already closed */ }
        _sink(new Inbound(Id, null, NetEvent.Disconnected));
    }

    void ReceiveLoop()
    {
        var buf = new byte[Codec.MaxFrame];
        try
        {
            while (!IsClosed && Framing.TryRead(_stream, buf, out int len))
            {
                Interlocked.Add(ref _bytesIn, Framing.HeaderSize + len);
                Interlocked.Exchange(ref _lastHeard, Environment.TickCount64);
                var msg = Codec.Decode(buf.AsSpan(0, len));
                if (msg is Ping) continue;
                _sink(new Inbound(Id, msg, NetEvent.Message));
            }
        }
        catch (Exception) { } // any failure ends this peer; never let a background thread take the game down
        Close();
    }

    void SendLoop()
    {
        try
        {
            foreach (var (buf, len) in _sendQ.GetConsumingEnumerable())
            {
                try
                {
                    if (!IsClosed) { _stream.Write(buf, 0, len); Interlocked.Add(ref _bytesOut, len); }
                }
                finally { ArrayPool<byte>.Shared.Return(buf); }
            }
        }
        catch (Exception) { }
        Close();
    }
}
