using System.Collections.Generic;
using FusionCoop.Core.Protocol;
using HarmonyLib;
using Il2Cpp;
using UnityEngine;

namespace FusionCoop.Hooks;

/// <summary>
/// Host: what its wave code (Board.NewZombieUpdate) does on screen, so joiners (whose wave code is blocked) replay it.
/// Seen on 4.1: every wave triggers BoardWaveAdd; wave 1 plays Awooga (34); the huge-wave warning plays HugeWave (32)
/// and puts "HugeWavePrefab" (Resources "Board/RSP/HugeWavePrefab") under the Board; the huge wave plays Siren (35).
/// </summary>
internal static class WaveCues
{
    internal static bool Inside;
    static readonly List<ushort> _sounds = new();
    static byte _flags;
    static readonly HashSet<int> _bannersSeen = new();

    [HarmonyPatch(typeof(GameAPP), nameof(GameAPP.PlaySound), typeof(int), typeof(float), typeof(float))]
    static class SoundIdPatch { static void Prefix(int theSoundID) => Sound(theSoundID); }

    [HarmonyPatch(typeof(GameAPP), nameof(GameAPP.PlaySound), typeof(SoundType), typeof(float), typeof(float))]
    static class SoundPatch { static void Prefix(SoundType soundType) => Sound((int)soundType); }

    [HarmonyPatch(typeof(EventManager), nameof(EventManager.TriggerEvent), typeof(GameEvent))]
    static class EventPatch { static void Prefix(GameEvent eventName) { if (Inside && eventName == GameEvent.BoardWaveAdd) _flags |= WaveFlags.WaveAdded; } }

    [HarmonyPatch(typeof(SnowMap), nameof(SnowMap.BigSnow))]
    static class SnowPatch { static void Prefix() { if (Inside) _flags |= WaveFlags.BigSnow; } }

    static void Sound(int id)
    {
        // one overload may call the other: count a sound once
        if (Inside && id is >= 0 and <= ushort.MaxValue && (_sounds.Count == 0 || _sounds[^1] != id)) _sounds.Add((ushort)id);
    }

    public static void Begin()
    {
        Inside = true;
        _sounds.Clear();
        _flags = 0;
    }

    /// <summary>After the host's NewZombieUpdate: send a cue if the wave changed or the wave code did anything visible.</summary>
    public static void End(Board b, int wave, bool huge)
    {
        Inside = false;
        if (b.theWave == wave && b.isHugeWave == huge && _sounds.Count == 0 && _flags == 0) return;
        string banner = "";
        if (_sounds.Count > 0) // banners came with a sound so far; only look then
            for (int i = 0; i < b.transform.childCount; i++)
            {
                var c = b.transform.GetChild(i);
                if (c.name.EndsWith("WavePrefab") && _bannersSeen.Add(c.GetInstanceID())) { banner = c.name; break; }
            }
        Mod.Host?.OnWave(b.theWave, b.isHugeWave, _flags, _sounds.ToArray(), banner);
        if (Prefs.DevStats.Value)
            Log.Info($"[wave] {wave}->{b.theWave}/{b.theMaxWave} huge {huge}->{b.isHugeWave} flags {_flags} sounds [{string.Join(",", _sounds)}] banner '{banner}'");
    }

    public static void Reset() => _bannersSeen.Clear();
}
