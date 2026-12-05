"""Build class->base map from Il2CppInterop proxy sources and report overrides per hierarchy.
usage: python -I hier.py <src41 dir> <command> [args]
  overrides <Root> <MethodName>   - list classes under Root that override MethodName (any signature)
  subs <Root>                     - count/list subclasses of Root
  chain <Class>                   - print ancestry
"""
import os, re, sys

src = sys.argv[1]
cmd = sys.argv[2]
decl = re.compile(r'^public (?:abstract |sealed |static )*class (\w+)(?:<[^>]*>)? : ([\w.]+)')
base, files = {}, {}
for root, _, fs in os.walk(src):
    for f in fs:
        if not f.endswith('.cs'):
            continue
        p = os.path.join(root, f)
        with open(p, encoding='utf-8', errors='replace') as fh:
            text = fh.read()
        ns = re.search(r'^namespace ([\w.]+);', text, re.M)
        for m in decl.finditer(text) if False else re.finditer(decl.pattern, text, re.M):
            n = ns.group(1) if ns else ''
            name = m.group(1)
            # prefer the Il2Cpp (gameplay) namespace when simple names collide
            if name in base and n != 'Il2Cpp':
                continue
            b = m.group(2).split('.')[-1]
            base[name] = b
            files[name] = (p, text, n)

def is_sub(c, root):
    seen = 0
    while c in base and seen < 50:
        if c == root:
            return True
        c = base[c]; seen += 1
    return c == root

if cmd == 'chain':
    c = sys.argv[3]; out = [c]
    while c in base:
        c = base[c]; out.append(c)
    print(' -> '.join(out))
elif cmd == 'subs':
    root = sys.argv[3]
    subs = sorted(c for c in base if c != root and is_sub(c, root))
    print(len(subs)); print(' '.join(subs))
elif cmd == 'overrides':
    root, meth = sys.argv[3], sys.argv[4]
    pat = re.compile(r'^\tpublic unsafe override [\w<>.\[\], ]+ ' + re.escape(meth) + r'\(([^)]*)\)', re.M)
    hits = []
    for c in sorted(base):
        if c == root or not is_sub(c, root):
            continue
        p, text, ns = files[c]
        for m in pat.finditer(text):
            hits.append((c, m.group(1)))
    print(f'{len(hits)} overrides of {meth} under {root}')
    print('; '.join(f'{c}({a})' if a else c for c, a in hits))
