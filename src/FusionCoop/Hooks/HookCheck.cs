using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace FusionCoop.Hooks;

/// <summary>Finds which <see cref="HookList"/> entries this game build lacks. Never throws.</summary>
public static class HookCheck
{
    const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

    static readonly Dictionary<string, string> Aliases = new()
    {
        ["int"] = "Int32", ["float"] = "Single", ["bool"] = "Boolean", ["string"] = "String",
        ["long"] = "Int64", ["double"] = "Double", ["byte"] = "Byte",
    };

    // Every target lives in the game's own Assembly-CSharp; scanning all assemblies is slow and logs Unity type-load noise.
    static readonly Assembly? GameAssembly = AppDomain.CurrentDomain.GetAssemblies().FirstOrDefault(a => a.GetName().Name == "Assembly-CSharp");

    public static List<HookTarget> Missing() => HookList.All.Where(t => !Exists(t)).ToList();

    /// <summary>
    /// Entries written without parameters that match no parameterless method but do match methods with
    /// parameters: a mistake in the list, not a game change. Logged separately so it is obvious which.
    /// </summary>
    public static List<HookTarget> MissingArgs() => HookList.All.Where(t =>
    {
        if (t.Args is { Length: > 0 } || Exists(t)) return false;
        var type = GameAssembly?.GetType(t.Class);
        return type != null && type.GetMethods(All).Any(m => m.Name == t.Member);
    }).ToList();

    public static bool Exists(HookTarget t)
    {
        try
        {
            var type = GameAssembly?.GetType(t.Class);
            if (type == null) return false;
            if (t.Args == null || t.Args.Length == 0 && type.GetProperty(t.Member, All) != null)
                return type.GetMethods(All).Any(m => m.Name == t.Member)
                    || type.GetProperty(t.Member, All) != null
                    || type.GetField(t.Member, All) != null;
            return type.GetMethods(All).Any(m => m.Name == t.Member && Matches(m.GetParameters(), t.Args));
        }
        catch (Exception) { return false; }
    }

    static bool Matches(ParameterInfo[] ps, string[] args) =>
        ps.Length == args.Length && ps.Zip(args).All(p => p.First.ParameterType.Name == (Aliases.TryGetValue(p.Second, out var a) ? a : p.Second));
}
