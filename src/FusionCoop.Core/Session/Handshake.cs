using FusionCoop.Core.Protocol;

namespace FusionCoop.Core.Session;

public static class Handshake
{
    public const ushort Protocol = 1;

    /// <summary>Checks a joiner's Hello. Returns null when accepted, otherwise the Reject to send.</summary>
    public static Reject? Check(in Hello h, string modHash, string gameVersion, string password, bool levelInProgress)
    {
        if (h.Protocol != Protocol || h.ModHash != modHash || h.GameVersion != gameVersion)
            return new Reject($"Version mismatch: host has mod {modHash} on game {gameVersion}, you have mod {h.ModHash} on game {h.GameVersion}.");
        if (password.Length > 0 && h.Password != password)
            return new Reject("Wrong password.");
        if (levelInProgress)
            return new Reject("A level is in progress. Join when the host is back in the menu.");
        return null;
    }
}
