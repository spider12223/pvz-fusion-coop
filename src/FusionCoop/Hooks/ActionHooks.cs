using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using HarmonyLib;
using Il2Cpp;
using Il2CppInterop.Common;
using Il2CppInterop.Runtime.InteropTypes;

namespace FusionCoop.Hooks;

/// <summary>
/// One-off actions (explosions) that each game fires from its own animation events. The host announces them;
/// joiners can't run them by themselves and run exactly the host's ones. Found by name on every Plant and Zombie
/// class at startup; methods whose compiled body is shared with unrelated methods (COMDAT folding) are skipped,
/// because patching one of those would run this prefix for all of them.
/// </summary>
internal static class ActionHooks
{
    static readonly string[] Names = { "AnimExplode", "Explode", "BombEffect", "Bomb", "ExplodeAction", "DieAndExplode", "SetBomb" };
    static readonly List<MethodInfo> _actions = new();
    static readonly Dictionary<MethodBase, int> _idOf = new();

    public static int Count => _actions.Count;

    public static void Apply(HarmonyLib.Harmony harmony)
    {
        var asm = typeof(Plant).Assembly;
        var candidates = Types(asm)
            .Where(t => typeof(Plant).IsAssignableFrom(t) || typeof(Zombie).IsAssignableFrom(t))
            .SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.DeclaredOnly))
            .Where(m => Names.Contains(m.Name) && m.GetParameters().Length == 0 && m.ReturnType == typeof(void))
            .OrderBy(m => m.DeclaringType!.FullName, StringComparer.Ordinal).ThenBy(m => m.Name, StringComparer.Ordinal)
            .ToList();

        var bodyOf = candidates.ToDictionary(m => m, NativeBody);
        var allBodies = AllNativeBodies(asm);
        var prefix = new HarmonyMethod(typeof(ActionHooks).GetMethod(nameof(Prefix), BindingFlags.NonPublic | BindingFlags.Static));
        var patchedBodies = new HashSet<IntPtr>();
        foreach (var m in candidates)
        {
            var body = bodyOf[m];
            int sharers = body == IntPtr.Zero ? 0 : allBodies.GetValueOrDefault(body);
            int sharingCandidates = bodyOf.Values.Count(b => b == body);
            if (body == IntPtr.Zero || sharers > sharingCandidates)
            {
                Log.Debug($"action skipped (body shared with {sharers - sharingCandidates} other methods): {m.DeclaringType!.Name}.{m.Name}");
                continue;
            }
            int id = _actions.Count;
            _actions.Add(m);
            _idOf[m] = id;
            if (!patchedBodies.Add(body)) continue; // same body as an action already patched: that patch fires for this one too
            try { harmony.Patch(m, prefix: prefix); }
            catch (Exception e) { Log.Warn($"could not patch action {m.DeclaringType!.Name}.{m.Name}: {e.Message}"); }
        }
    }

    static bool Prefix(object __instance, MethodBase __originalMethod)
    {
        if (Party.JoinerInLevel && !Mod.Join!.AllowLocalAction) return false; // the host's copy decides
        if (Mod.Host is { InLevel: true } host && _idOf.TryGetValue(__originalMethod, out int id) && __instance is Il2CppObjectBase o)
        {
            Log.Debug($"[action] host {__originalMethod.DeclaringType!.Name}.{__originalMethod.Name} (#{id})");
            host.OnAction(Mod.Bridge.HandleOf(new UnityEngine.Object(o.Pointer)), id);
        }
        return true;
    }

    /// <summary>Joiner: run the host's action on this game's copy.</summary>
    public static bool Run(Il2CppObjectBase entity, int id)
    {
        if (id < 0 || id >= _actions.Count) return false;
        var m = _actions[id];
        try
        {
            var proxy = Activator.CreateInstance(m.DeclaringType!, entity.Pointer);
            m.Invoke(proxy, null);
            Log.Debug($"[action] ran {m.DeclaringType!.Name}.{m.Name} (#{id}) for the host");
            return true;
        }
        catch (Exception e)
        {
            Log.Warn($"action {m.DeclaringType!.Name}.{m.Name} failed: {(e.InnerException ?? e).Message}");
            return false;
        }
    }

    /// <summary>The native code address an Il2Cpp proxy method calls (IntPtr.Zero if unknown).</summary>
    static IntPtr NativeBody(MethodBase m)
    {
        try
        {
            var field = Il2CppInteropUtils.GetIl2CppMethodInfoPointerFieldForGeneratedMethod(m);
            var info = field == null ? IntPtr.Zero : (IntPtr)field.GetValue(null)!;
            return info == IntPtr.Zero ? IntPtr.Zero : Marshal.ReadIntPtr(info);
        }
        catch (Exception) { return IntPtr.Zero; }
    }

    /// <summary>How many methods of the game share each native code address.</summary>
    static Dictionary<IntPtr, int> AllNativeBodies(Assembly asm)
    {
        var counts = new Dictionary<IntPtr, int>();
        foreach (var t in Types(asm))
            foreach (var f in t.GetFields(BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Static))
            {
                if (f.FieldType != typeof(IntPtr) || !f.Name.StartsWith("NativeMethodInfoPtr_", StringComparison.Ordinal)) continue;
                try
                {
                    var info = (IntPtr)f.GetValue(null)!;
                    if (info == IntPtr.Zero) continue;
                    var body = Marshal.ReadIntPtr(info);
                    counts[body] = counts.GetValueOrDefault(body) + 1;
                }
                catch (Exception) { }
            }
        return counts;
    }

    static IEnumerable<Type> Types(Assembly asm)
    {
        try { return asm.GetTypes(); }
        catch (ReflectionTypeLoadException e) { return e.Types.Where(t => t != null)!; }
    }
}
