using System.Collections.Generic;
using System.Linq;
using FusionCoop.Core.Protocol;
using UnityEngine;

namespace FusionCoop;

/// <summary>
/// Dev build only (DevStats preference): every 5 s, logs and shows how far this player's plants, zombies,
/// bullets and suns are from the host's, measured on each snapshot before any correction.
/// </summary>
internal static class DevStats
{
    const double Window = 5;
    static double _last;
    static string[] _lines = { "FusionCoop dev stats: waiting for a level" };

    public static void Tick(double now)
    {
        if (!Prefs.DevStats.Value || now - _last < Window) return;
        _last = now;
        if (Mod.Host is { } h)
        {
            h.IncludeBulletsInSnapshots = true;
            h.SendAnimations = true;
            _lines = new[] { "FusionCoop dev stats: you are the host (the reference everyone is measured against)" };
            return;
        }
        if (Mod.Join is not { InLevel: true } j) return;
        var lines = new List<string> { $"FusionCoop dev stats (last {Window:F0} s vs host, world units)" };
        lines.AddRange(j.Stats.Select(kv => $"  {kv.Key,-6} {kv.Value}"));
        lines.AddRange(j.AnimStats.Where(kv => kv.Value.Samples > 0).Select(kv => $"  anim {kv.Key,-6} {kv.Value}"));
        lines.Add($"  position nudges: {j.NudgeTotal / Window:F3} world units/s in total");
        lines.Add($"  out of sync: {j.OutOfSync}");
        _lines = lines.ToArray();
        Log.Info("[stats] " + string.Join(" | ", j.Stats.Select(kv => $"{kv.Key}: {kv.Value}")));
        Log.Info("[anim] " + string.Join(" | ", j.AnimStats.Where(kv => kv.Value.Samples > 0).Select(kv => $"{kv.Key}: {kv.Value}"))
            + $" | nudges {j.NudgeTotal / Window:F3}/s over {Mod.Bridge.ZombieCount} zombies");
        foreach (var (kind, s) in j.Stats)
            if (s.MaxError >= 0.3f && j.TryLocalHandle(s.WorstNetId, out int worst))
            {
                var d = Mod.Bridge.Describe(worst);
                Log.Info($"[stats] worst {kind}: {s.MaxError:F3} off, type {d.type}{(kind == EntityKind.Bullet ? $" moveWay {(Il2Cpp.BulletMoveWay)d.col} row {d.row}" : kind == EntityKind.Zombie ? $" ({(Il2Cpp.ZombieType)d.type}) row {d.row}" : "")}");
            }
        j.ResetStats();
    }

    public static void Draw()
    {
        if (!Prefs.DevStats.Value) return;
        GUI.Box(new Rect(10, Screen.height - 20 - 18 * _lines.Length, 560, 10 + 18 * _lines.Length), "");
        for (int i = 0; i < _lines.Length; i++)
            GUI.Label(new Rect(16, Screen.height - 15 - 18 * (_lines.Length - i), 550, 20), _lines[i]);
    }
}
