using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using MelonLoader;
using MelonLoader.Utils;

[assembly: MelonInfo(typeof(LoadProfiler.Profiler), "LoadProfiler", "1.0.0", "dev")]
[assembly: MelonGame("LanPiaoPiao", "PlantsVsZombiesRH")]
[assembly: MelonPriority(-20000)]

namespace LoadProfiler;

/// <summary>Dev only: where startup time goes. Writes UserData\load-profile.txt once the main menu is up.</summary>
public sealed class Profiler : MelonMod
{
    static readonly Stopwatch Clock = Stopwatch.StartNew();
    static readonly Dictionary<string, double> InitMs = new(), PatchMs = new(), BundleMs = new();
    static readonly Dictionary<string, int> PatchCount = new();
    static readonly Dictionary<object, long> Started = new();
    static double _firstInit = -1, _lastInit, _menuAt = -1;
    static long _bundleBytes;
    static bool _written;

    static GcListener _gc;

    /// <summary>Runtime GC events: why each collection happened and how long it paused.</summary>
    sealed class GcListener : System.Diagnostics.Tracing.EventListener
    {
        public readonly Dictionary<string, int> Reasons = new();
        public double PausedMs;
        DateTime _suspend;
        protected override void OnEventSourceCreated(System.Diagnostics.Tracing.EventSource s)
        {
            if (s.Name == "Microsoft-Windows-DotNETRuntime")
                EnableEvents(s, System.Diagnostics.Tracing.EventLevel.Informational, (System.Diagnostics.Tracing.EventKeywords)0x1); // GC
        }
        protected override void OnEventWritten(System.Diagnostics.Tracing.EventWrittenEventArgs e)
        {
            switch (e.EventName)
            {
                case "GCStart_V2":
                    string r = e.PayloadNames.IndexOf("Reason") is var i and >= 0 ? e.Payload[i]?.ToString() : "?";
                    string d = e.PayloadNames.IndexOf("Depth") is var j and >= 0 ? e.Payload[j]?.ToString() : "?";
                    lock (Reasons) { string k = $"reason {r} gen {d}"; Reasons[k] = Reasons.GetValueOrDefault(k) + 1; }
                    break;
                case "GCSuspendEEBegin_V1": _suspend = e.TimeStamp; break;
                case "GCRestartEEEnd_V1": if (_suspend != default) PausedMs += (e.TimeStamp - _suspend).TotalMilliseconds; _suspend = default; break;
            }
        }
    }

    public override void OnInitializeMelon()
    {
        _gc = new GcListener();
        var h = HarmonyInstance;
        // every ported mod starts through the BepInEx shim's BasePlugin.OnInitializeMelon -> Load()
        var basePlugin = AccessTools.TypeByName("BepInEx.Unity.IL2CPP.BasePlugin");
        if (basePlugin != null)
            h.Patch(AccessTools.Method(basePlugin, "OnInitializeMelon"), prefix: M(nameof(Begin)), postfix: M(nameof(EndInit)));
        h.Patch(AccessTools.Method(typeof(PatchClassProcessor), nameof(PatchClassProcessor.Patch)), prefix: M(nameof(Begin)), finalizer: M(nameof(EndPatch)));
        foreach (var lib in new[] { "CustomizeLib.MelonLoader.CustomCore", "MengxiLib.MelonLoader.CustomCore" })
        {
            var t = AccessTools.TypeByName(lib);
            foreach (var m in t?.GetMethods(BindingFlags.Public | BindingFlags.Static).Where(m => m.Name == "GetAssetBundle" && m.GetParameters().Length == 2) ?? Enumerable.Empty<MethodInfo>())
                h.Patch(m, prefix: M(nameof(BeginBundle)), postfix: M(nameof(EndBundle)));
        }
    }

    static HarmonyMethod M(string name) => new(typeof(Profiler).GetMethod(name, BindingFlags.Static | BindingFlags.NonPublic));

    static void Begin(object __instance) => Started[__instance] = Clock.ElapsedTicks;
    static double Ms(object key) => Started.Remove(key, out var t) ? (Clock.ElapsedTicks - t) * 1000.0 / Stopwatch.Frequency : 0;

    static void EndInit(MelonBase __instance)
    {
        double ms = Ms(__instance);
        if (_firstInit < 0) _firstInit = Clock.Elapsed.TotalMilliseconds - ms;
        _lastInit = Clock.Elapsed.TotalMilliseconds;
        InitMs[__instance.Info.Name] = ms;
    }

    static readonly FieldInfo Container = AccessTools.Field(typeof(PatchClassProcessor), "containerType");
    static void EndPatch(PatchClassProcessor __instance)
    {
        double ms = Ms(__instance);
        string asm = (Container.GetValue(__instance) as Type)?.Assembly.GetName().Name ?? "?";
        PatchMs[asm] = PatchMs.GetValueOrDefault(asm) + ms;
        PatchCount[asm] = PatchCount.GetValueOrDefault(asm) + 1;
    }

    static readonly object BundleKey = new();
    static void BeginBundle(Assembly assembly) => Started[assembly] = Clock.ElapsedTicks;
    static void EndBundle(Assembly assembly, string name)
    {
        double ms = Ms(assembly);
        BundleMs[assembly.GetName().Name] = BundleMs.GetValueOrDefault(assembly.GetName().Name) + ms;
        try { using var s = assembly.GetManifestResourceStream(name) ?? assembly.GetManifestResourceStream(assembly.GetName().Name + "." + name); _bundleBytes += s?.Length ?? 0; } catch { }
    }

    static string PatchSummary()
    {
        var methods = HarmonyLib.Harmony.GetAllPatchedMethods().ToList();
        int total = 0, il2cpp = 0, maxOn = 0; string busiest = "";
        foreach (var m in methods)
        {
            var info = HarmonyLib.Harmony.GetPatchInfo(m);
            int n = info.Prefixes.Count + info.Postfixes.Count + info.Transpilers.Count + info.Finalizers.Count;
            total += n;
            if (m.DeclaringType?.Namespace?.StartsWith("Il2Cpp") == true || m.DeclaringType?.Assembly.GetName().Name == "Assembly-CSharp") il2cpp++;
            if (n > maxOn) { maxOn = n; busiest = m.DeclaringType?.Name + "." + m.Name; }
        }
        return $"patched methods: {methods.Count} ({il2cpp} game methods), {total} patches on them; busiest: {busiest} with {maxOn}";
    }

    public override void OnUpdate()
    {
        if (_written || UnityEngine.Time.frameCount < 60 || UnityEngine.Object.FindObjectOfType<Il2Cpp.MainMenu>() == null) return;
        _written = true;
        _menuAt = Clock.Elapsed.TotalMilliseconds;
        var proc = Process.GetCurrentProcess();
        var lines = new List<string>
        {
            $"profiler start -> first mod init: {_firstInit / 1000:F1} s",
            $"mod inits: {(_lastInit - _firstInit) / 1000:F1} s wall, {InitMs.Values.Sum() / 1000:F1} s inside {InitMs.Count} BepInEx-style mods",
            $"  of which Harmony patching: {PatchMs.Values.Sum() / 1000:F1} s in {PatchCount.Values.Sum()} patch classes (all assemblies)",
            $"  of which asset bundles: {BundleMs.Values.Sum() / 1000:F1} s, {_bundleBytes / 1048576.0:F0} MB embedded",
            $"last mod init -> main menu: {(_menuAt - _lastInit) / 1000:F1} s",
            $"profiler start -> main menu: {_menuAt / 1000:F1} s",
            $"process: {proc.WorkingSet64 / 1048576} MB working set, {proc.PrivateMemorySize64 / 1048576} MB private, {proc.TotalProcessorTime.TotalSeconds:F0} s CPU",
            $"managed heap: {GC.GetTotalMemory(false) / 1048576} MB",
            $"JIT: {System.Runtime.JitInfo.GetCompilationTime(false).TotalSeconds:F1} s compiling {System.Runtime.JitInfo.GetCompiledMethodCount(false)} methods ({System.Runtime.JitInfo.GetCompiledILBytes(false) / 1048576.0:F1} MB IL)",
            $"GC: {GC.CollectionCount(0)}/{GC.CollectionCount(1)}/{GC.CollectionCount(2)} collections (gen 0/1/2)",
            $"GC pauses since the profiler started: {_gc.PausedMs / 1000:F1} s; reasons (0 small alloc, 1 induced, 2 low memory, 4 large alloc, 6 low memory host): " +
                string.Join(", ", _gc.Reasons.OrderByDescending(kv => kv.Value).Select(kv => $"{kv.Key}: {kv.Value}")),
            PatchSummary(),
            "--- slowest mod inits (ms)",
        };
        lines.AddRange(InitMs.OrderByDescending(kv => kv.Value).Take(15).Select(kv => $"{kv.Value,8:F0}  {kv.Key}"));
        lines.Add("--- Harmony patching by assembly (ms, classes)");
        lines.AddRange(PatchMs.OrderByDescending(kv => kv.Value).Take(15).Select(kv => $"{kv.Value,8:F0}  {PatchCount[kv.Key],4}  {kv.Key}"));
        lines.Add("--- asset bundles by assembly (ms)");
        lines.AddRange(BundleMs.OrderByDescending(kv => kv.Value).Take(10).Select(kv => $"{kv.Value,8:F0}  {kv.Key}"));
        File.WriteAllLines(Path.Combine(MelonEnvironment.UserDataDirectory, "load-profile.txt"), lines);
        LoggerInstance.Msg("load profile written");
    }
}
