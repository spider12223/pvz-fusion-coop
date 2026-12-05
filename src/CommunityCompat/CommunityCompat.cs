using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using HarmonyLib;
using MelonLoader;
using MelonLoader.Utils;

[assembly: MelonInfo(typeof(CommunityCompat.Mod), "CommunityCompat", "1.0.0", "FusionCoop")]
[assembly: MelonGame("LanPiaoPiao", "PlantsVsZombiesRH")]
[assembly: MelonPriority(-10000)] // set up before any library or plant mod initializes

namespace CommunityCompat;

/// <summary>
/// Support for the community plant mods ported from 4.0.5. (1) A Harmony patch class whose target method 4.2 removed is skipped and
/// logged, instead of aborting the rest of that mod's patching (Harmony stops PatchAll at the first failing class).
/// (2) English for community plant mods. They register their names, almanac text and buff text through CustomizeLib or MengxiLib;
/// this swaps each Chinese string for its English from UserData\community-english.json, and lists the ones it has none for in
/// UserData\community-english-missing.txt. Only display text is touched: names the mods use to find things in their asset bundles
/// never pass through these methods. (3) Faster starts: asset bundles converted once to a form Unity reads from disk (BundleCache).
/// </summary>
public sealed class Mod : MelonMod
{
    static readonly string[] Libraries = { "CustomizeLib.MelonLoader", "MengxiLib.MelonLoader" };
    static readonly HashSet<string> TextMethods = new()
    {
        "AddPlantAlmanacStrings", "AddPlantName", "AddZombieAlmanacStrings", "AddZombieName",
        "RegisterCustomBuff", "RegisterCustomDebuff", "RegisterCustomMixBombFusion", "AddBuffName",
        // lookups by that same text: a mod asking for its buff by the Chinese name must find the English one registered
        "GetAdvBuffByString", "GetUltiBuffByString", "GetTravelDebuffByString", "GetTravelUnlocksByString",
    };

    static Dictionary<string, string> _english = new();
    static readonly SortedSet<string> Missing = new(StringComparer.Ordinal);
    static int _swapped, _patched;
    static bool _dirty;

    public override void OnInitializeMelon()
    {
        HarmonyInstance.Patch(AccessTools.Method(typeof(PatchClassProcessor), nameof(PatchClassProcessor.Patch)),
            finalizer: new HarmonyMethod(typeof(Mod).GetMethod(nameof(SkipMissingTarget), BindingFlags.Static | BindingFlags.NonPublic)));
        BundleCache.Install(HarmonyInstance, Libraries);
        string file = Path.Combine(MelonEnvironment.UserDataDirectory, "community-english.json");
        if (File.Exists(file))
            _english = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(file)) ?? new();
        var prefix = new HarmonyMethod(typeof(Mod).GetMethod(nameof(Prefix), BindingFlags.Static | BindingFlags.NonPublic));
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies().Where(a => Libraries.Contains(a.GetName().Name)))
            foreach (var type in AccessTools.GetTypesFromAssembly(asm))
                foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
                    if (TextMethods.Contains(m.Name) && !m.IsGenericMethodDefinition)
                    {
                        HarmonyInstance.Patch(m, prefix: prefix);
                        _patched++;
                    }
        LoggerInstance.Msg($"{_english.Count} translations, {_patched} library methods patched");
        var contain = new HarmonyMethod(typeof(Mod).GetMethod(nameof(Contain), BindingFlags.Static | BindingFlags.NonPublic));
        foreach (var name in Contained)
        {
            var m = AccessTools.Method("Il2Cpp." + name);
            if (m == null) { LoggerInstance.Warning($"can't guard {name}: not in this game version"); continue; }
            HarmonyInstance.Patch(m, finalizer: contain);
        }
    }

    // Game methods that throw every frame with some community plants on the lawn (they expect 4.2 data those plants lack).
    // Uncaught, the exception aborts the caller (e.g. the rest of Board.Update) and such storms crashed the runtime in testing;
    // here it ends at the method, is counted, and logged once per method.
    static readonly string[] Contained = { "LaserUmbrella:UpdateLight", "SuperSnowGatling:Shoot1", "UltimateBigSniper:OnCreate", "LegionZombie:Die", "LegionZombie:BodyTakeDamage", "LegionZombie:AttributeEvent" };
    static readonly Dictionary<string, int> ContainedCount = new();

    static Exception Contain(Exception __exception, MethodBase __originalMethod)
    {
        if (__exception == null) return null;
        string key = __originalMethod.DeclaringType?.Name + "." + __originalMethod.Name;
        ContainedCount.TryGetValue(key, out int n);
        ContainedCount[key] = n + 1;
        if (n == 0) Melon<Mod>.Logger.Warning($"contained an error in {key} (logged once): {__exception.Message.Split('\n')[0]}");
        return null;
    }

    static readonly FieldInfo ContainerType = AccessTools.Field(typeof(PatchClassProcessor), "containerType");

    static Exception SkipMissingTarget(Exception __exception, PatchClassProcessor __instance)
    {
        if (__exception == null) return null;
        var type = ContainerType?.GetValue(__instance) as Type;
        bool community = type != null && type.Assembly.GetReferencedAssemblies().Any(a => Libraries.Contains(a.Name));
        if (!community) return __exception;
        Melon<Mod>.Logger.Warning($"skipped {type.Assembly.GetName().Name}: {type.FullName} ({(__exception.InnerException ?? __exception).Message})");
        return null;
    }

    static void Prefix(object[] __args)
    {
        for (int i = 0; i < __args.Length; i++)
        {
            if (__args[i] is string s) __args[i] = English(s);
            else if (__args[i] != null && Libraries.Any(l => __args[i].GetType().Namespace?.StartsWith(l) == true))
                TranslateFields(__args[i]); // a library info object (ZombieInfo, BuffConfig) carrying its own text
        }
    }

    static void TranslateFields(object o)
    {
        foreach (var f in o.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance).Where(f => f.FieldType == typeof(string)))
            f.SetValue(o, English((string)f.GetValue(o)));
        foreach (var p in o.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance)
                     .Where(p => p.PropertyType == typeof(string) && p.CanRead && p.CanWrite && p.GetIndexParameters().Length == 0))
            p.SetValue(o, English((string)p.GetValue(o)));
    }

    static string English(string s)
    {
        if (string.IsNullOrEmpty(s) || !s.Any(IsChinese)) return s;
        if (_english.TryGetValue(s, out var en)) { _swapped++; return en; }
        lock (Missing) _dirty |= Missing.Add(s);
        return s;
    }

    static bool IsChinese(char c) => c >= '㐀' && c <= '鿿' || c >= '＀' && c <= '￯';

    public override void OnUpdate()
    {
        BundleCache.Tick();
        if (!_dirty || UnityEngine.Time.frameCount % 300 != 0) return;
        _dirty = false;
        string[] lines;
        lock (Missing) lines = Missing.Select(s => JsonSerializer.Serialize(s)).ToArray();
        File.WriteAllLines(Path.Combine(MelonEnvironment.UserDataDirectory, "community-english-missing.txt"), lines);
        LoggerInstance.Msg($"{_swapped} strings shown in English, {lines.Length} without a translation yet");
    }
}
