"""Hand fixes for the MelonLoader/4.2 port of MengxiLib (run after port.py, then dotnet build).
usage: CUSTOMIZELIB_SRC=<clone> python -I mengxilib-fixes.py <community/MengxiLib>  (port.py runs it in mengxi-lib mode)
"""
import os, re, sys

root = sys.argv[1]
def path(*p): return os.path.join(root, *p)
def edit(rel, fn):
    p = path(*rel.split('/'))
    t = open(p, encoding='utf-8').read()
    t2 = fn(t)
    assert t2 != t, f'no change in {rel}'
    open(p, 'w', encoding='utf-8').write(t2)

# 1. Native detours: BepInEx's INativeDetour -> MelonLoader's NativeHook<T>. The detour delegate is kept alive with the hook.
def native(t):
    t = t.replace('using BepInEx.Unity.IL2CPP.Hook;\n', 'using MelonLoader.NativeUtils;\nusing System.Runtime.InteropServices;\n')
    t = t.replace('private static List<INativeDetour> Detours { get; set; } = new List<INativeDetour>();',
                  'private static List<object> Detours { get; set; } = new List<object>(); // hooks and their detour delegates, kept alive')
    t = t.replace('public static INativeDetour? CreateAndApply<T>', 'public static object? CreateAndApply<T>')
    t, n = re.subn(r'INativeDetour (\w+) = INativeDetour\.CreateAndApply(?:<T>)?\((?:\(IntPtr\))?from, to, (?:ref|out) original\);\s*Detours\.Add\(\1\);\s*return \1;',
               'NativeHook<T> val = new NativeHook<T>((IntPtr)from, Marshal.GetFunctionPointerForDelegate(to));\n'
               '\t\tval.Attach();\n\t\toriginal = val.Trampoline;\n\t\tDetours.Add(val);\n\t\tDetours.Add(to);\n\t\treturn val;', t)
    assert n == 1, 'INativeDetour.CreateAndApply call not found'
    return t
edit('MengxiLib.BepInEx.Hook/LibNativeHook.cs', native)

# 2. BuffBgType: the two BgType overloads are TravelBuffOptionButton.BgType and TravelStoreWindow.BgType (the decompiler lost the owners)
def bgtype(t):
    i = t.index('public struct BuffBgType')
    conv = ''
    for o in ('TravelBuffOptionButton.BgType', 'TravelStoreWindow.BgType'):
        conv += (f'\tpublic BuffBgType({o} bgType) {{ BgType = (int)bgType; }}\n'
                 f'\tpublic static implicit operator {o}(BuffBgType bgType) => ({o})bgType.BgType;\n'
                 f'\tpublic static implicit operator BuffBgType({o} bgType) => new BuffBgType(bgType);\n')
    return t[:i] + ('public struct BuffBgType\n{\n\tpublic int BgType;\n'
        '\tpublic static BuffBgType Day = new BuffBgType(0);\n\tpublic static BuffBgType Night = new BuffBgType(1);\n'
        '\tpublic static BuffBgType Pool = new BuffBgType(2);\n\tpublic BuffBgType() { BgType = 0; }\n'
        '\tpublic BuffBgType(int bgType) { BgType = bgType; }\n'
        '\tpublic static implicit operator int(BuffBgType bgType) => bgType.BgType;\n'
        '\tpublic static implicit operator BuffBgType(int bgType) => new BuffBgType(bgType);\n' + conv + '}\n')
edit('MengxiLib.BepInEx/BuffBgType.cs', bgtype)

# 3. "Nullable subType" lost its type argument: it is PlantType? (converted to Il2CppSystem.Nullable<PlantType> when used)
edit('MengxiLib.BepInEx/CustomCore.cs', lambda t: t.replace('(Nullable subType,', '(PlantType? subType,').replace('(Nullable, object, object, bool)', '(PlantType?, object, object, bool)').replace('PlantType ultiType, Nullable subType', 'PlantType ultiType, PlantType? subType'))

# 4. Skin scripts compiled C# found in skin folders at runtime: left out. Skins still load; their scripts don't run.
def skins(t):
    t = t.replace('using MengxiLib.MelonLoader.Script;\n', '')
    t = re.sub(r'Assembly cSharpScript = SkinScript\.GetCSharpScript\(script\);', 'Assembly cSharpScript = null; // skin scripts are not compiled in this port', t)
    t = t.replace('SkinScript.CallMethod(value, name);', '// skin scripts are not run in this port')
    return t
edit('MengxiLib.BepInEx/SkinMgr.cs', skins)

# 5. Coexist mode looks for CustomizeLib by its BepInEx name and in BepInEx's plugin folder
edit('MengxiLib.BepInEx.Coexist/CoexistMode.cs', lambda t: t.replace('"CustomizeLib.BepInEx"', '"CustomizeLib.MelonLoader"')
     .replace('Paths.PluginPath', 'global::MelonLoader.Utils.MelonEnvironment.ModsDirectory'))

# 4.0.5 -> 4.2 changes, done the way CustomizeLib.MelonLoader's 4.2 port does them:
# 6. CreateParticle is gone: a copy of CustomizeLib's ParticleBridge that looks in MengxiLib's own custom particles
# CUSTOMIZELIB_SRC: a clone of https://github.com/Hubtech280/CustomizeLib.Melonloader (the version the installer pins)
clib_src = os.environ.get('CUSTOMIZELIB_SRC')
if not clib_src: sys.exit('set CUSTOMIZELIB_SRC to a clone of Hubtech280/CustomizeLib.Melonloader')
src = open(os.path.join(clib_src, 'src', 'CustomizeLib', 'MelonLoader', 'ParticleBridge.cs'), encoding='utf-8').read()
open(path('MengxiLib.BepInEx', 'ParticleBridge.cs'), 'w', encoding='utf-8').write(
    'using Il2Cpp;\n' + src.replace('namespace CustomizeLib.MelonLoader;', 'namespace MengxiLib.MelonLoader;'))
# 7. GameAPP.particlePrefab is gone; resourcesManager.particlePrefabs (still set below it) is what 4.2 reads
def gameapp(t):
    t, n1 = re.subn(r'if \(CustomCore\.CustomParticles\.Count > 0 && [^\n]*GameAPP\.particlePrefab\.Length\)\s*\{[^{}]*\}\s*', '', t)
    t, n2 = re.subn(r'[ \t]*GameAPP\.particlePrefab\[\(int\)customParticle\.Key\] = customParticle\.Value;\n', '', t)
    assert n1 == 1 and n2 == 1, (n1, n2)
    return t
edit('MengxiLib.BepInEx.Patch/GameAPPPatch.cs', gameapp)
# 8. the legacy RogueManager and the Rogue buff list are gone (4.1); Rogue almanac entries go with the general buffs
edit('MengxiLib.BepInEx.Patch/UIMgrPatch.cs', lambda t: t.replace('\t\tRogueManager.Instance.Clear();\n', ''))
edit('MengxiLib.BepInEx/CoreTools.cs', lambda t: t.replace('\t\tTravelDictionary.RogueBuffs = new Il2CppSystem.Collections.Generic.HashSet<AdvBuff>();\n', ''))
edit('MengxiLib.BepInEx.Patch/AlmanacBuffMenuPatch.cs', lambda t: t.replace('list2 = __instance.rogueBuffs;', 'list2 = __instance.generalBuffs;'))
# 9. BgType is nested in the window that uses it
edit('MengxiLib.BepInEx.Patch/TravelStoreWindowPatch.cs', lambda t: t.replace('SetBackground((BgType)', 'SetBackground((TravelStoreWindow.BgType)'))
for f in ('TravelBuffOptionButtonIconPatch', 'TravelLookBuffPatch'):
    edit(f'MengxiLib.BepInEx.Patch/{f}.cs', lambda t: t.replace('SetBackground((BgType)', 'SetBackground((TravelBuffOptionButton.BgType)'))
# 10. a custom level's LevelData is the one LevelManager registers (GameLevel.LevelData, not the older Il2Cpp.LevelData)
edit('MengxiLib.BepInEx/CustomLevelData.cs', lambda t: 'using LevelData = Il2CppGameLevel.LevelData;\n' + t)
# 11. decompiler reused a local name in a nested scope
edit('MengxiLib.BepInEx/CustomCore.cs', lambda t: re.sub(
    r'BepInExInfoLogInterpolatedStringHandler bepInExInfoLogInterpolatedStringHandler = new BepInExInfoLogInterpolatedStringHandler\(31, 1, (?:out|ref) isEnabled\);\s*'
    r'if \(isEnabled\)\s*\{\s*bepInExInfoLogInterpolatedStringHandler\.AppendLiteral\("Successfully load AssetBundle "\);\s*'
    r'bepInExInfoLogInterpolatedStringHandler\.AppendFormatted\(name\);\s*bepInExInfoLogInterpolatedStringHandler\.AppendLiteral\("\."\);\s*\}\s*'
    r'log\.LogInfo\(bepInExInfoLogInterpolatedStringHandler\);', 'log.LogInfo("Successfully load AssetBundle " + name + ".");', t, count=1))
print('MengxiLib hand fixes applied')
