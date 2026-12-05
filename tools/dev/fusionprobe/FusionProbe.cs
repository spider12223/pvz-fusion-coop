using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Il2Cpp;
using MelonLoader;
using MelonLoader.Utils;

[assembly: MelonInfo(typeof(FusionProbe.Probe), "FusionProbe", "1.0.0", "probe")]
[assembly: MelonGame("LanPiaoPiao", "PlantsVsZombiesRH")]

namespace FusionProbe;

/// <summary>Writes UserData\fusion-count.txt: every fusion recipe the game registered, once the main menu is up.</summary>
public sealed class Probe : MelonMod
{
    bool _done;

    public override void OnUpdate()
    {
        if (_done) { if (Environment.GetEnvironmentVariable("PROBE_PLANTS") == "1") PlantPass(); return; }
        if (UnityEngine.Time.frameCount < 300 || UnityEngine.Object.FindObjectOfType<MainMenu>() == null) return;
        _done = true;
        try { Write(); }
        catch (Exception e) { File.WriteAllText(Path.Combine(MelonEnvironment.UserDataDirectory, "fusion-count.txt"), "failed: " + e); }
    }

    // gameplay pass (PROBE_PLANTS=1): every custom plant on a lawn with zombies, a few at a time, at top speed;
    // writes UserData\probe-plants.txt when done: per wave the plant ids, the errors logged meanwhile and their top frames
    static readonly int PerWave = int.TryParse(Environment.GetEnvironmentVariable("PROBE_PERWAVE"), out var w) ? w : 10;
    List<int> _ids;
    readonly List<string> _refused = new(), _report = new();
    readonly Dictionary<string, int> _frames = new();
    int _next, _phase, _wave, _errors, _waveFirst;
    float _at;

    void OnError(string section, string text)
    {
        _errors++;
        // the first frames of the stack that are not interop plumbing say which plant code failed
        foreach (var f in text.Split('\n').Select(l => l.Trim()).Where(l => l.StartsWith("at ") && !l.Contains("Il2CppInterop") &&
                     !l.Contains("HarmonyLib") && !l.Contains("DMD<") && !l.Contains("System.")).Take(2))
        {
            string k = f.Split('(')[0];
            _frames[k] = _frames.TryGetValue(k, out var n) ? n + 1 : 1;
        }
    }

    void EndWave()
    {
        if (_wave == 0) return;
        _report.Add($"wave {_wave} ids {string.Join(",", _ids.Skip(_waveFirst).Take(_next - _waveFirst))}: {_errors} errors" +
                    (_frames.Count > 0 ? " | " + string.Join(" ; ", _frames.OrderByDescending(kv => kv.Value).Take(4).Select(kv => $"{kv.Value}x {kv.Key}")) : ""));
        _errors = 0; _frames.Clear();
        File.WriteAllLines(Path.Combine(MelonEnvironment.UserDataDirectory, "probe-plants-progress.txt"), _report); // survives a crash
    }

    void PlantPass()
    {
        float now = UnityEngine.Time.realtimeSinceStartup;
        try
        {
            switch (_phase)
            {
                case 0:
                    // PROBE_SKIP: ids left out (known crashers), PROBE_ONLY: test just these
                    var skip = (Environment.GetEnvironmentVariable("PROBE_SKIP") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToHashSet();
                    var only = (Environment.GetEnvironmentVariable("PROBE_ONLY") ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(int.Parse).ToHashSet();
                    _ids = CustomIds().Distinct().Where(i => !skip.Contains(i) && (only.Count == 0 || only.Contains(i))).OrderBy(i => i).ToList();
                    MelonLogger.Msg($"plant pass: {_ids.Count} custom plants");
                    MelonLogger.ErrorCallbackHandler += OnError;
                    UIMgr.EnterGame(LevelType.Advanture, 8, -1, null);
                    _at = now + 6; _phase = 1; break;
                case 1 when now >= _at:
                    UnityEngine.Object.FindObjectOfType<StartGameBtn>()?.OnMouseUp();
                    _at = now + 4; _phase = 2; break;
                case 2 when now >= _at && Board.Instance != null:
                    UnityEngine.Time.timeScale = 3;
                    Wave(); _at = now + 9; _phase = 3; break;
                case 3 when now >= _at:
                    var board = Board.Instance;
                    if (board == null) { Finish("board gone"); break; }
                    var plants = new List<Plant>();
                    foreach (var p in board.boardEntity.plants) if (p != null) plants.Add(p);
                    foreach (var p in plants) if (!p.dying) try { p.Die(Plant.DieReason.ByShovel); } catch (Exception e) { OnError("probe", "at Plant.Die " + e.Message); }
                    EndWave();
                    if (_next >= _ids.Count) { Finish("done"); break; }
                    Wave(); _at = now + 9; break;
            }
        }
        catch (Exception e) { MelonLogger.Error("plant pass: " + e); Finish("failed: " + e.Message); }
    }

    void Wave()
    {
        var board = Board.Instance;
        board.theSun = 99999;
        _waveFirst = _next;
        for (int i = 0; i < PerWave && _next < _ids.Count; i++, _next++)
        {
            try
            {
                if (CreatePlant.Instance.SetPlant(i / 5 * 2, i % 5, (PlantType)_ids[_next], null, default, true, true, null, null) == null)
                    _refused.Add($"{_ids[_next]} (refused)");
            }
            catch (Exception e) { _refused.Add($"{_ids[_next]} ({e.Message.Split('\n')[0]})"); OnError("probe", e.ToString()); }
        }
        for (int row = 0; row < 5; row++)
            for (int z = 0; z < 3; z++) CreateZombie.Instance.SetZombie(row, (ZombieType)z, 9f + z, false, false);
        MelonLogger.Msg($"plant pass wave {++_wave}: ids {string.Join(",", _ids.Skip(_waveFirst).Take(_next - _waveFirst))} planted");
    }

    void Finish(string how)
    {
        _phase = 9;
        UnityEngine.Time.timeScale = 1;
        MelonLogger.ErrorCallbackHandler -= OnError;
        File.WriteAllLines(Path.Combine(MelonEnvironment.UserDataDirectory, "probe-plants.txt"),
            new[] { how, $"plants tried: {_next}", $"refused or failed to place: {string.Join(", ", _refused)}" }.Concat(_report));
        MelonLogger.Msg($"plant pass {how}: {_next} plants, {_refused.Count} refused");
    }

    static IEnumerable<int> CustomIds()
    {
        foreach (var name in new[] { "CustomizeLib.MelonLoader.CustomCore", "MengxiLib.MelonLoader.CustomCore" })
        {
            var t = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(name)).FirstOrDefault(x => x != null);
            if (t?.GetProperty("CustomPlants", System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)?.GetValue(null)
                is System.Collections.IDictionary d)
                foreach (var k in d.Keys) yield return Convert.ToInt32(k);
        }
    }

    static void Write()
    {
        if (MixData._recipes == null || MixData._recipes.Count == 0) MixData.InitMixData();
        // results straight from the recipe table; ingredient pairs by asking the game about every pair
        // (the table's tuple keys don't read back correctly through Il2CppInterop)
        var results = new SortedDictionary<int, string>();
        foreach (var kv in MixData._recipes) results[(int)kv.Value] = kv.Value.ToString();
        var types = Enum.GetValues(typeof(PlantType)).Cast<PlantType>().Where(t => (int)t >= 0).ToArray();
        var pairs = new HashSet<(int, int)>();
        var recipesFor = new Dictionary<int, List<string>>();
        foreach (var a in types)
            foreach (var b in types)
            {
                if ((int)b < (int)a) continue;
                PlantType c;
                if (!MixData.TryGetMix(a, b, out c, true) && !MixData.TryGetMix(b, a, out c, true)) continue;
                pairs.Add(((int)a, (int)b));
                if (!recipesFor.TryGetValue((int)c, out var l)) recipesFor[(int)c] = l = new();
                l.Add($"{a} + {b}");
            }
        int random = MixData._recipes_random?.Count ?? 0;
        int ultimates = MixData.BaseOfUltimatePlants?.Count ?? 0;
        int plantTypes = Enum.GetValues(typeof(PlantType)).Length - 1; // minus Nothing
        var lines = new List<string>
        {
            $"game {UnityEngine.Application.version}",
            $"plant types in the game: {plantTypes}",
            $"recipe entries: {MixData._recipes.Count}",
            $"distinct ingredient pairs: {pairs.Count}",
            $"distinct fusion results: {results.Count}",
            $"random-mix recipes: {random}",
            $"ultimate plants with listed bases: {ultimates}",
            "--- results (type id, name, recipes)",
        };
        lines.AddRange(results.Select(r => $"{r.Key}\t{r.Value}\t{(recipesFor.TryGetValue(r.Key, out var rl) ? string.Join(" | ", rl) : "")}"));
        File.WriteAllLines(Path.Combine(MelonEnvironment.UserDataDirectory, "fusion-count.txt"), lines);
        MelonLogger.Msg($"fusion count written: {results.Count} fusions from {pairs.Count} pairs");
    }
}
