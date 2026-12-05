using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using HarmonyLib;
using MelonLoader;
using MelonLoader.Utils;
using UnityEngine;

namespace CommunityCompat;

/// <summary>
/// Faster starts and far less memory. PvZ Fusion+ and the community mods embed their asset bundles LZMA-compressed, and Unity
/// unpacks such a bundle whole into memory when it loads it (about 4.7 GB for all of them). After a start reaches the main menu,
/// a background thread converts every bundle the mods loaded to LZ4 chunks (BundleConverter) in UserData\BundleCache. From the
/// next start, CustomizeLib/MengxiLib GetAssetBundle opens that file instead: Unity then reads only the assets in use, from disk.
/// A bundle with no converted copy (new, or a mod was updated) loads the old way and is converted again.
/// </summary>
static class BundleCache
{
    static readonly string Dir = Path.Combine(MelonEnvironment.UserDataDirectory, "BundleCache");
    static readonly string IndexFile = Path.Combine(Dir, "index.txt");
    static readonly Dictionary<string, string> Index = new(StringComparer.Ordinal); // bundle key -> converted file name
    static readonly Dictionary<string, AssetBundle> Opened = new(StringComparer.Ordinal);
    // the libraries share an open bundle by its name (two mods may ship the same bundle; Unity won't open it twice)
    static readonly Dictionary<string, AssetBundle> OpenedByName = new(StringComparer.Ordinal);
    static readonly List<(Assembly Asm, string Resource, string Key)> ToConvert = new();
    static readonly Dictionary<Assembly, string[]> Resources = new();
    static bool _menuSeen;
    static int _fromCache, _unpacked;

    public static void Install(HarmonyLib.Harmony harmony, string[] libraries)
    {
        try
        {
            Directory.CreateDirectory(Dir);
            if (File.Exists(IndexFile))
                foreach (var line in File.ReadAllLines(IndexFile))
                    if (line.Split('\t') is { Length: 2 } p && File.Exists(Path.Combine(Dir, p[1]))) Index[p[0]] = p[1];
        }
        catch (Exception e) { Melon<Mod>.Logger.Warning("bundle cache index unreadable, starting over: " + e.Message); Index.Clear(); }
        var prefix = new HarmonyMethod(typeof(BundleCache).GetMethod(nameof(Prefix), BindingFlags.Static | BindingFlags.NonPublic));
        var postfix = new HarmonyMethod(typeof(BundleCache).GetMethod(nameof(Postfix), BindingFlags.Static | BindingFlags.NonPublic));
        foreach (var lib in libraries)
        {
            var core = AccessTools.TypeByName(lib + ".CustomCore");
            var m = core?.GetMethod("GetAssetBundle", BindingFlags.Public | BindingFlags.Static, null, new[] { typeof(Assembly), typeof(string) }, null);
            if (m != null && m.ReturnType == typeof(AssetBundle)) harmony.Patch(m, prefix: prefix, postfix: postfix);
        }
    }

    static string ResourceName(Assembly asm, string name)
    {
        if (!Resources.TryGetValue(asm, out var names)) Resources[asm] = names = asm.GetManifestResourceNames();
        string prefixed = asm.GetName().Name + "." + name; // the libraries try "<assembly>.<name>" first, then the bare name
        return names.Contains(prefixed) ? prefixed : names.Contains(name) ? name : null;
    }

    // the module version id changes with every build of the mod, so an updated mod never opens an old converted copy
    static string KeyOf(Assembly asm, string resource) => $"{asm.GetName().Name}/{asm.ManifestModule.ModuleVersionId:N}/{resource}";

    static string FileOf(string key) =>
        new string(key.Select(c => char.IsLetterOrDigit(c) || c == '.' || c == '_' || c == '-' ? c : '_').ToArray()) + ".bundle";

    static bool Prefix(Assembly assembly, string name, ref AssetBundle __result, out string __state)
    {
        __state = null;
        try
        {
            if (OpenedByName.TryGetValue(name, out var shared) && shared != null) { __result = shared; return false; }
            string resource = ResourceName(assembly, name);
            if (resource == null) return true;
            string key = __state = KeyOf(assembly, resource);
            if (Opened.TryGetValue(key, out var open) && open != null) { __result = open; return false; }
            string file;
            lock (Index) Index.TryGetValue(key, out file);
            if (file != null)
            {
                var bundle = AssetBundle.LoadFromFile(Path.Combine(Dir, file));
                if (bundle != null) { Opened[key] = OpenedByName[name] = bundle; __result = bundle; _fromCache++; return false; }
                lock (Index) Index.Remove(key); // won't open: load it the old way and convert it again
            }
            _unpacked++;
            if (ToConvert.All(t => t.Key != key)) ToConvert.Add((assembly, resource, key));
        }
        catch (Exception e) { Melon<Mod>.Logger.Warning($"bundle cache skipped {name}: {e.Message}"); }
        return true;
    }

    static void Postfix(string name, AssetBundle __result, string __state)
    {
        if (__result == null) return;
        if (__state != null) Opened[__state] = __result;
        OpenedByName[name] = __result;
    }

    /// <summary>Called every frame: once the main menu is up, starts converting in the background (once per start).</summary>
    public static void Tick()
    {
        if (_menuSeen || Time.frameCount % 30 != 0 || UnityEngine.Object.FindObjectOfType<Il2Cpp.MainMenu>() == null) return;
        _menuSeen = true;
        Melon<Mod>.Logger.Msg($"asset bundles: {_fromCache} opened from the cache, {_unpacked} unpacked" +
                              (ToConvert.Count > 0 ? $"; converting {ToConvert.Count} in the background for faster starts" : ""));
        var work = ToConvert.ToList();
        ToConvert.Clear();
        if (work.Count == 0) { Tidy(); return; }
        new Thread(() => Convert(work)) { IsBackground = true, Priority = System.Threading.ThreadPriority.BelowNormal, Name = "bundle cache" }.Start();
    }

    static void Convert(List<(Assembly Asm, string Resource, string Key)> work)
    {
        var clock = System.Diagnostics.Stopwatch.StartNew();
        int done = 0;
        foreach (var (asm, resource, key) in work)
        {
            string file = FileOf(key), path = Path.Combine(Dir, file), part = path + ".part";
            try
            {
                byte[] bytes;
                using (var s = asm.GetManifestResourceStream(resource))
                {
                    bytes = new byte[s.Length];
                    for (int at = 0, n; at < bytes.Length; at += n)
                        if ((n = s.Read(bytes, at, bytes.Length - at)) == 0) throw new EndOfStreamException();
                }
                bool converted;
                using (var o = File.Create(part)) converted = BundleConverter.ToLz4(bytes, o);
                if (!converted) { File.Delete(part); continue; }
                File.Move(part, path, true);
                lock (Index) Index[key] = file;
                done++;
            }
            catch (Exception e)
            {
                Melon<Mod>.Logger.Warning($"couldn't convert {key}: {e.Message}");
                try { File.Delete(part); } catch { }
            }
        }
        Tidy();
        Melon<Mod>.Logger.Msg($"bundle cache: {done} bundles converted in {clock.Elapsed.TotalSeconds:F0} s; the next start loads them from disk");
    }

    /// <summary>Saves the index and deletes converted files no current bundle uses (left by updated or removed mods).</summary>
    static void Tidy()
    {
        try
        {
            HashSet<string> keep;
            lock (Index)
            {
                File.WriteAllLines(IndexFile, Index.Select(kv => kv.Key + "\t" + kv.Value));
                keep = new HashSet<string>(Index.Values, StringComparer.OrdinalIgnoreCase);
            }
            var loaded = new HashSet<string>(Opened.Keys.Select(FileOf), StringComparer.OrdinalIgnoreCase);
            foreach (var f in Directory.GetFiles(Dir, "*.bundle"))
                if (!keep.Contains(Path.GetFileName(f)) && !loaded.Contains(Path.GetFileName(f))) File.Delete(f);
        }
        catch (Exception e) { Melon<Mod>.Logger.Warning("bundle cache tidy-up: " + e.Message); }
    }
}
