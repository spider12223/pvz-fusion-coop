"""List IL2CPP-injected class names (namespace.class) that more than one community mod registers.
Two mods injecting the same full name would clash in IL2CPP (it looks classes up by name). Checked: none today.
usage: python -I dupclasses.py"""
import collections, os, re

community = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
seen = collections.defaultdict(set)
for kind in ('mods-customizelib', 'mods-mengxilib'):
    base = os.path.join(community, kind)
    for mod in os.listdir(base):
        if not os.path.isdir(os.path.join(base, mod)): continue
        classes, regs = {}, set()
        for dp, dirs, fs in os.walk(os.path.join(base, mod)):
            dirs[:] = [d for d in dirs if d not in ('obj', 'bin')]
            for f in fs:
                if not f.endswith('.cs'): continue
                t = open(os.path.join(dp, f), encoding='utf-8', errors='replace').read()
                ns = re.search(r'^namespace\s+([\w.]+)', t, re.M)
                ns = ns.group(1) if ns else ''
                for m in re.finditer(r'class\s+(\w+)', t): classes.setdefault(m.group(1), ns)
                regs |= set(re.findall(r'RegisterTypeInIl2Cpp<([\w.]+)>', t))
                regs |= set(re.findall(r'RegisterTypeInIl2Cpp\(typeof\(([\w.]+)\)', t))
                regs |= set(re.findall(r'RegisterCustom(?:Plant|Zombie|Bullet)<[\w.]+,\s*([\w.]+)>', t))
        for c in regs:
            c = c.split('.')[-1]
            seen[classes.get(c, '?') + '.' + c].add(mod)
dups = {k: v for k, v in seen.items() if len(v) > 1}
print(len(seen), 'injected class names,', len(dups), 'registered by more than one mod')
for k, v in sorted(dups.items()): print(k, '<-', ', '.join(sorted(v)))
