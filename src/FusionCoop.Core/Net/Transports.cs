using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Net;

/// <summary>What a host session needs from its network. <see cref="HostServer"/> is the TCP one.</summary>
public interface IHostTransport
{
    void Send(byte connId, in IMessage m);
    void Broadcast(in IMessage m, byte? except = null);
    bool TryReceive(out Inbound msg);
    void Kick(byte connId, string reason);
}

/// <summary>What a join session needs from its network. <see cref="JoinClient"/> is the TCP one.</summary>
public interface IJoinTransport
{
    void Send(in IMessage m);
    bool TryReceive(out Inbound msg);
}
