"""Port decompiled BepInEx CustomizeLib/MengxiLib plant mods to MelonLoader on PvZ Fusion 4.2.
usage: python -I port.py <decompiled mods dir> <mod name>...
  PORT_MODE=clib (default)  mods written for CustomizeLib  -> community/mods-customizelib/<mod>
  PORT_MODE=mengxi-mod      mods written for MengxiLib     -> community/mods-mengxilib/<mod>
  PORT_MODE=mengxi-lib      MengxiLib itself               -> community/MengxiLib (then mengxilib-fixes.py runs)
  NOALIAS=1                 don't add the System/Il2CppSystem name aliases (use it for MengxiLib and its mods)
Writes the rewritten sources and a .csproj (references come from community/Directory.Build.props), builds it with the
auto-fixers, and prints one line per mod:  OK <mod> <dll>   or   FAIL <mod> <n errors> <first error>  (errors in errors.txt).
WARNING: it deletes and rewrites the mod's folder: hand fixes made there since are lost. See PORTING-NOTES.md.
"""
import os, re, shutil, subprocess, sys, xml.etree.ElementTree as ET

decomp = sys.argv[1]
# PORT_MODE: clib (CustomizeLib mods), mengxi-lib (MengxiLib itself), mengxi-mod (mods built on MengxiLib)
MODE = os.environ.get('PORT_MODE', 'clib')
# MengxiLib's runtime C# script compiler (code from skin folders) is left out of the port
SKIP_FILES = {'SkinScript.cs'} if MODE == 'mengxi-lib' else set()
mods = sys.argv[2:]
TOOLS = os.path.dirname(os.path.abspath(__file__))
COMMUNITY = os.path.dirname(TOOLS)

def out_dir(name):
    if MODE == 'mengxi-lib': return os.path.join(COMMUNITY, 'MengxiLib')
    return os.path.join(COMMUNITY, 'mods-mengxilib' if MODE == 'mengxi-mod' else 'mods-customizelib', name)

PLUGIN = re.compile(r'\[BepInPlugin\(\s*"([^"]*)"\s*,\s*"([^"]*)"\s*,\s*"([^"]*)"\s*\)\]\s*(?:public\s+)?(?:sealed\s+)?class\s+(\w+)')

NS = set(l.strip() for l in open(os.path.join(TOOLS, 'data', 'namespaces42.txt'), encoding='utf-8'))

ALIASES = "".join(f"using {a} = {b};\n" for a, b in [
    ("Object", "UnityEngine.Object"), ("Math", "System.Math"), ("Random", "UnityEngine.Random"),
    ("Exception", "System.Exception"), ("Type", "System.Type"), ("String", "System.String")])

KEEP = ('System', 'Microsoft', 'Mono', 'Unity', 'UnityEngine', 'Il2Cpp', 'HarmonyLib', 'BepInEx', 'MelonLoader',
        'CustomizeLib', 'MengxiLib')

def fix_using(m):
    ns = m.group(1)
    # BepInEx keeps the game's own namespaces (Core, GameLevel...); MelonLoader's Il2CppInterop prefixes them with Il2Cpp.
    # .NET and Unity namespaces stay as they are.
    if ns.split('.')[0] in KEEP: return m.group(0)
    if ns not in NS and ('Il2Cpp' + ns) in NS: return f'using Il2Cpp{ns};'
    return m.group(0)

def unwrap_op(text, op):
    """Type.op_Implicit(x) (a decompiler artifact) -> ((Type)(x))."""
    pat = re.compile(r'([A-Za-z_][\w.]*(?:<[\w.<>, ]*>)?)\.' + op + r'\(')
    out, i = [], 0
    while True:
        m = pat.search(text, i)
        if not m: out.append(text[i:]); return ''.join(out)
        depth, j = 1, m.end()
        while j < len(text) and depth:
            depth += {'(': 1, ')': -1}.get(text[j], 0); j += 1
        out.append(text[i:m.start()]); out.append(f'(({m.group(1)})({text[m.end():j - 1]}))'); i = j

def rewrite(text):
    text = re.sub(r'^using ([A-Za-z][\w.]*);', fix_using, text, flags=re.M)
    text = re.sub(r'(?<![\w.])Harmony\.CreateAndPatchAll\(', 'HarmonyLib.Harmony.CreateAndPatchAll(', text)
    # MelonMod has an Assembly property: inside a mod class "Assembly." meant System.Reflection.Assembly
    text = re.sub(r'(?<![\w.])Assembly\.(GetExecutingAssembly|GetCallingAssembly|Load|LoadFrom)\(', r'System.Reflection.Assembly.\1(', text)
    text = unwrap_op(unwrap_op(text, 'op_Implicit'), 'op_Explicit')
    # Il2Cpp list enumerators are nested types the decompiler named without their owner
    text = re.sub(r'(?<![\w.])Enumerator<[\w.<>, ]*>\s+(\w+)\s*=', r'var \1 =', text)
    # CustomizeLib.MelonLoader nests these in CustomCore; 4.2 nests DieReason in Plant
    text = re.sub(r'(?<![\w.])(TypeMgrExtra(?:Skin|SkinBackup)?)\.', r'CustomCore.\1.', text)
    text = qualify(text, 'DieReason', 'Plant.DieReason')
    text = qualify(text, 'BoardTag', 'Board.BoardTag')
    if 'using Il2CppSystem;' in text and os.environ.get('NOALIAS') != '1':
        # the decompiler shortened names that are ambiguous once both System and Il2CppSystem are imported
        text = ALIASES + text
    text = text.replace('using CustomizeLib.BepInEx;', 'using CustomizeLib.MelonLoader;')
    text = text.replace('CustomizeLib.BepInEx.', 'CustomizeLib.MelonLoader.')
    if MODE == 'clib':
        text = text.replace('using MengxiLib.BepInEx;', 'using CustomizeLib.MelonLoader;')
        text = text.replace('MengxiLib.BepInEx.', 'CustomizeLib.MelonLoader.')
    else:
        text = text.replace('MengxiLib.BepInEx', 'MengxiLib.MelonLoader')
    # CustomizeLib.MelonLoader's BepInEx log shim: handlers take "ref bool" (BepInEx: out), no Message handler, no format argument
    text = re.sub(r'^([ \t]*)(.*\bnew \w*LogInterpolatedStringHandler\(\d+, \d+, )out (?:var|bool) (\w+)\)',
                  r'\1bool \3 = true;\n\1\2ref \3)', text, flags=re.M)
    text = re.sub(r'(\bnew \w*LogInterpolatedStringHandler\(\d+, \d+, )out (\w+)\)', r'\1ref \2)', text)
    text = re.sub(r'^([ \t]*)bool (isEnabled\w*);', r'\1bool \2 = true;', text, flags=re.M)
    # CreateParticle is gone in 4.2: ParticleBridge (CustomizeLib.MelonLoader, and MengxiLib's copy) spawns through ParticleManager
    pb = 'global::' + ('CustomizeLib' if MODE == 'clib' else 'MengxiLib') + '.MelonLoader.ParticleBridge'
    text = re.sub(r'(?<![\w.])CreateParticle\.SetParticle\((\d+),', pb + r'.SpawnLegacy(\1,', text)
    text = re.sub(r'(?<![\w.])CreateParticle\.SetParticle\(([^,]+),', pb + r'.Spawn((ParticleType)(int)(\1),', text)
    text = re.sub(r'(?<![\w.])Lawnf\.GetChilds\(', 'Il2CppCore.Lawnf.GetChilds(', text)  # moved to Core.Lawnf
    # GameAPP.particlePrefab (by legacy id) is gone: 4.2 keeps prefabs by ParticleType in resourcesManager
    text = re.sub(r'GameAPP\.particlePrefab\[([^\[\]]+)\]', r'GameAPP.resourcesManager.particlePrefabs[ParticleManager.GetLegacyType(\1)]', text)
    text = re.sub(r'\.plantArray\b', '.plants', text)
    text = text.replace('BepInExDebugLogInterpolatedStringHandler', 'BepInExInfoLogInterpolatedStringHandler')
    text = re.sub(r'(?<![\w.])(?:BepInEx\.Logging\.)?Logger\.CreateLogSource\(', 'new BepInEx.Logging.ManualLogSource(', text)
    for bep, mel in (('GameRootPath', 'GameRootDirectory'), ('PluginPath', 'ModsDirectory'), ('ConfigPath', 'UserDataDirectory')):
        text = re.sub(r'(?<![\w.])(?:BepInEx\.)?Paths\.' + bep + r'\b', 'global::MelonLoader.Utils.MelonEnvironment.' + mel, text)
    text = convert_setdoom(text)
    # decompiled tuple construction: new (A, B) { Item1 = x, Item2 = y } -> (x, y)
    text = re.sub(r'new \([^{};\n]*\)\s*\{[ \t]*\n\s*Item1 = (.*),[ \t]*\n\s*Item2 = (.*?)[ \t]*\n\s*\}', r'(\1, \2)', text)
    text = text.replace('BepInExMessageLogInterpolatedStringHandler', 'BepInExInfoLogInterpolatedStringHandler')
    text = re.sub(r'\.AppendFormatted(?:<[\w.<>, ]+>)?\((.+?), ("[^"]*")\);',
                  lambda m: f'.AppendFormatted(string.Format("{{0:{m.group(2)[1:-1]}}}", {m.group(1)}));', text)
    # BepInEx's generated game types have no namespace; MelonLoader's are in Il2Cpp (TMPro -> Il2CppTMPro, ...)
    text = re.sub(r'^using TMPro;', 'using Il2CppTMPro;', text, flags=re.M)
    head = 'using Il2Cpp;\nusing MelonLoader;\n'
    return head + text

def split_args(s, i):
    """Top-level arguments of the call whose '(' is at s[i]; returns (args, index after ')')."""
    depth, start, args, j = 0, i + 1, [], i
    while j < len(s):
        c = s[j]
        if c in '"\'':
            j += 1
            while s[j] != c: j += 2 if s[j] == '\\' else 1
        elif c in '([{': depth += 1
        elif c in ')]}':
            depth -= 1
            if depth == 0:
                args.append(s[start:j].strip()); return args, j + 1
        elif c == ',' and depth == 1:
            args.append(s[start:j].strip()); start = j + 1
        j += 1
    return None, i

def convert_setdoom(text):
    """4.0.5 SetDoom(col, row, setPit, iceDoom, position, damage, effect, action, existParticle, fromType, id) -> 4.2 SetDoom(col, row,
    setPit, position, damage, effects, existParticle, fromType, particleType). iceDoom and action become DoomEffects; the old int effect
    code has no documented 4.2 equivalent and is dropped."""
    out, i = [], 0
    for m in re.finditer(r'\.SetDoom\(', text):
        if m.start() < i: continue
        args, end = split_args(text, m.end() - 1)
        if not args or len(args) != 11: continue
        col, row, pit, ice, pos, dmg, eff, act, exist, frm, pid = args
        if re.fullmatch(r'(\([\w.<>]+\))?null|default(\(.*\))?', act): act = 'null'
        new =(f'.SetDoom({col}, {row}, {pit}, {pos}, {dmg}, DoomCompat.Effects({ice}, {act}), {exist}, {frm}, (ParticleType)({pid}))'
               + (f' /* 4.0.5 doom effect code {eff} dropped */' if eff != '0' else ''))
        out.append(text[i:m.start()]); out.append(new); i = end
    out.append(text[i:])
    return ''.join(out)

DOOMCOMPAT = '''using Il2Cpp;

// 4.0.5's SetDoom(iceDoom, action) as 4.2 DoomEffects
internal static class DoomCompat
{
\tinternal static Il2CppSystem.Collections.Generic.List<DoomEffect> Effects(bool iceDoom, Il2CppSystem.Action<Zombie> action)
\t{
\t\tif (!iceDoom && action == null) return null;
\t\tvar list = new Il2CppSystem.Collections.Generic.List<DoomEffect>();
\t\tif (iceDoom) list.Add(new DoomEffect(DoomEffectType.Freeze));
\t\tif (action != null) list.Add(new DoomEffect(action));
\t\treturn list;
\t}
}
'''

def port_mod(name):
    src = os.path.join(decomp, name)
    dst = out_dir(name)
    if os.path.exists(dst): shutil.rmtree(dst)
    os.makedirs(dst)
    entry = None
    for root, _, files in os.walk(src):
        rel = os.path.relpath(root, src)
        if rel.startswith('Properties') or rel.startswith('obj') or rel.startswith('bin'): continue
        for f in files:
            s = os.path.join(root, f)
            d = os.path.join(dst, rel, f)
            os.makedirs(os.path.dirname(d), exist_ok=True)
            if f in SKIP_FILES: continue
            if f.endswith('.cs'):
                t = open(s, encoding='utf-8-sig').read()
                m = PLUGIN.search(t)
                if m and entry is None:
                    ns = re.search(r'^namespace\s+([\w.]+)', t, re.M)
                    entry = (m.group(1), m.group(2), m.group(3), (ns.group(1) + '.' if ns else '') + m.group(4))
                open(d, 'w', encoding='utf-8').write(rewrite(t))
            elif not f.endswith('.csproj'):
                shutil.copy2(s, d)
    if any('DoomCompat.Effects(' in open(os.path.join(r, f), encoding='utf-8').read()
           for r, _, fs in os.walk(dst) for f in fs if f.endswith('.cs')):
        open(os.path.join(dst, 'DoomCompat.cs'), 'w', encoding='utf-8').write(DOOMCOMPAT)
    # embedded resources: same logical names as the original
    res = []
    for p in os.listdir(src):
        if p.endswith('.csproj'):
            tree = ET.parse(os.path.join(src, p))
            for e in tree.iter('EmbeddedResource'):
                res.append(f'<EmbeddedResource Include="{e.get("Include")}" LogicalName="{e.get("LogicalName") or e.get("Include")}" />')
    if entry is None: return ('FAIL', name, 0, 'no [BepInPlugin] class found')
    guid, title, ver, cls = entry
    if MODE != 'clib': cls = cls.replace('MengxiLib.BepInEx', 'MengxiLib.MelonLoader')  # same rename as rewrite()
    deps = '"CustomizeLib.MelonLoader", "MengxiLib.MelonLoader"' if MODE == 'mengxi-mod' else '"CustomizeLib.MelonLoader"'
    author = guid.split('.')[0] if '.' in guid else 'community'
    open(os.path.join(dst, 'MelonEntry.cs'), 'w', encoding='utf-8').write(
        'using MelonLoader;\n'
        f'[assembly: MelonInfo(typeof({cls}), "{title}", "{ver}", "{author}")]\n'
        '[assembly: MelonGame("LanPiaoPiao", "PlantsVsZombiesRH")]\n'
        '[assembly: HarmonyDontPatchAll]\n'
        f'[assembly: MelonAdditionalDependencies({deps})]\n')
    # references and build settings: community/Directory.Build.props (and mods-mengxilib/Directory.Build.props)
    open(os.path.join(dst, name + '.csproj'), 'w', encoding='utf-8', newline='\n').write(f'''<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <AssemblyName>{'MengxiLib.MelonLoader' if MODE == 'mengxi-lib' else name}</AssemblyName>
  </PropertyGroup>
  <ItemGroup>
    {chr(10).join(res)}
  </ItemGroup>
</Project>
''')
    dll = os.path.join(dst, 'bin', 'Release', 'net6.0', ('MengxiLib.MelonLoader' if MODE == 'mengxi-lib' else name) + '.dll')
    if MODE == 'mengxi-lib':  # hand fixes go in before the auto-fixers, so the errors they hide get fixed too
        subprocess.run([sys.executable, '-I', os.path.join(TOOLS, 'mengxilib-fixes.py'), dst], check=True)
    for _ in range(10):
        ok, raw = build(dst, name)
        if ok and os.path.exists(dll): return ('OK', name, 0, dll)
        if not resolve_ambiguities(dst, raw): break
    errs = sorted({re.sub(r'^.*?\\' + re.escape(name) + r'\\', '', l).split(' [')[0] for l in raw if ': error ' in l})
    open(os.path.join(dst, 'errors.txt'), 'w', encoding='utf-8').write('\n'.join(errs))
    return ('FAIL', name, len(errs), errs[0][:200] if errs else '')

def build(dst, name):
    p = subprocess.run(['dotnet', 'build', os.path.join(dst, name + '.csproj'), '-c', 'Release', '-nologo', '-clp:ErrorsOnly;NoSummary'],
                       capture_output=True, text=True, encoding='utf-8', errors='replace')
    return p.returncode == 0, p.stdout.splitlines()

AMBIG = re.compile(r"^(.*\.cs)\(\d+,\d+\): error CS0104: '([\w<>, ]+)' is an ambiguous reference between '([\w.<>, ]+)' and '([\w.<>, ]+)'")

def prefer(a, b):
    """Which of two same-named types the original (BepInEx) build meant."""
    rank = lambda t: (0 if t.startswith('Il2Cpp.') else 1 if t.startswith('UnityEngine.') else 2 if t.startswith('System.')
                      else 4 if t.startswith('Il2CppSystem.') else 3)
    return a if rank(a) <= rank(b) else b

NESTED = {}
for _l in open(os.path.join(TOOLS, 'data', 'types42.txt'), encoding='utf-8'):
    _l = _l.strip()
    if _l.startswith('Il2Cpp.') and '+' in _l and _l.count('+') == 1 and '<' not in _l and '`' not in _l:
        NESTED.setdefault(_l.split('+')[1], []).append(_l[len('Il2Cpp.'):].replace('+', '.'))

KEYWORDS = {'public', 'private', 'protected', 'internal', 'static', 'readonly', 'new', 'ref', 'out', 'in', 'return', 'override',
            'virtual', 'abstract', 'const', 'params', 'this', 'typeof', 'is', 'as', 'case', 'sizeof', 'default', 'else', 'sealed',
            'unsafe', 'volatile', 'extern', 'partial', 'async', 'await', 'yield', 'throw', 'using', 'where', 'from', 'select', 'var',
            'operator', 'implicit', 'explicit'}

def qualify(text, name, full):
    """Replace the bare name used as a type, but not where it is the name being declared ("Foo PlantData")."""
    out, i = [], 0
    for m in re.finditer(r'(?<![\w.])' + re.escape(name) + r'(?![\w])', text):
        before = text[:m.start()].rstrip(' ')
        prev = re.search(r'([\w>\]?])$', before)
        word = re.search(r'(\w+)$', before)
        declarator = bool(prev) and before != text[:m.start()] and not (word and word.group(1) in KEYWORDS)
        declarator |= bool(re.match(r'\s*=(?!=)', text[m.end():]))  # a member being assigned ("PlantData = new ..."), never a type
        out.append(text[i:m.start()]); out.append(m.group(0) if declarator else full); i = m.end()
    out.append(text[i:])
    return ''.join(out)

HARMONYNS = re.compile(r"^(.*\.cs)\(\d+,\d+\): error CS0118: 'Harmony' is a namespace but is used like a type")

def fix_harmony(raw):
    files = {m.group(1) for m in (HARMONYNS.match(l.strip()) for l in raw) if m}
    for f in files:
        t = open(f, encoding='utf-8').read()
        open(f, 'w', encoding='utf-8').write(qualify(t, 'Harmony', 'HarmonyLib.Harmony'))
    return bool(files)

PREFERRED = {'PlantData': 'PlantDataManager.PlantData', 'ZombieData': 'ZombieDataManager.ZombieData', 'ZombieColor': 'Zombie.ZombieColor'}
MISSING = re.compile(r"^(.*\.cs)\(\d+,\d+\): error CS(?:0246|0103): The (?:type or namespace )?name '(\w+)' (?:could not be found|does not exist)")

def fix_nested_types(raw):
    """A game type the mod used bare that 4.2 (or Il2CppInterop) nests in another class: qualify it, if unambiguous."""
    spots = {}
    for l in raw:
        m = MISSING.match(l.strip())
        if m and m.group(2) in PREFERRED or (m and len(NESTED.get(m.group(2), [])) == 1): spots.setdefault(m.group(1), set()).add(m.group(2))
    changed = False
    for f, names in spots.items():
        if not os.path.exists(f): continue
        t = open(f, encoding='utf-8').read()
        for n in names:
            # not where the name is being declared ("Type PlantData {" / "PlantData PlantData"): only as a type
            t2 = qualify(t, n, PREFERRED.get(n) or NESTED[n][0])
            changed |= t2 != t; t = t2
        open(f, 'w', encoding='utf-8').write(t)
    return changed

OUTARG = re.compile(r"^(.*\.cs)\((\d+),(\d+)\): error CS1620: Argument \d+ must be passed with the 'out' keyword")

def fix_out_args(raw):
    """BepInEx's interop took some out parameters as ref (TryGetComponent, TryGetValue): use out where the compiler says."""
    spots = {}
    for l in raw:
        m = OUTARG.match(l.strip())
        if m: spots.setdefault(m.group(1), set()).add((int(m.group(2)), int(m.group(3))))
    changed = False
    for f, places in spots.items():
        if not os.path.exists(f): continue
        lines = open(f, encoding='utf-8').read().split('\n')
        for ln, col in sorted(places, reverse=True):
            s = lines[ln - 1]
            i = col - 1  # the compiler points at the variable just after "ref "
            if s[i - 4:i] == 'ref ':
                lines[ln - 1] = s[:i - 4] + 'out ' + s[i:]; changed = True
            elif s[i:i + 4] == 'ref ':
                lines[ln - 1] = s[:i] + 'out ' + s[i + 4:]; changed = True
        open(f, 'w', encoding='utf-8').write('\n'.join(lines))
    return changed

def resolve_ambiguities(dst, raw):
    """For each 'X is ambiguous between A.X and B.X': pin X in that file (alias, or qualify a generic)."""
    fixes = {}
    out_fixed = fix_out_args(raw) | fix_nested_types(raw) | fix_harmony(raw)
    for l in raw:
        m = AMBIG.match(l.strip())
        if m: fixes.setdefault(m.group(1), {})[m.group(2)] = prefer(m.group(3), m.group(4))
    changed = False
    for f, names in fixes.items():
        if not os.path.exists(f): continue
        t = open(f, encoding='utf-8').read()
        for short, full in names.items():
            if '<' in short:  # generic: qualify each use, e.g. Action<int> -> System.Action<int>
                base = short.split('<')[0]
                t2 = re.sub(r'(?<![\w.])' + base + r'<', full.split('<')[0] + '<', t)
            else:
                alias = f'using {short} = {full};\n'
                t2 = t if alias in t else alias + t
            changed |= t2 != t
            t = t2
        open(f, 'w', encoding='utf-8').write(t)
    return changed or out_fixed

for m in mods:
    r = port_mod(m)
    print('\t'.join(str(x) for x in r), flush=True)
