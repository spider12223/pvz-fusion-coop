"""Name callers/callees of game methods using Il2CppInterop's xref cache.
usage: python -I xref.py <methods.tsv from mdump> <Il2CppAssemblies dir> Type.Method [...]
Type may be short (Zombie) or full (Il2Cpp.Zombie). Prints every overload.
Callers come from the method's RefRange (Pointer = caller start); callees from XrefRange (type 1 = method).
"""
import os, struct, sys, bisect

tsv, asmdir = sys.argv[1], sys.argv[2]
targets = sys.argv[3:]
tok2name, byname = {}, {}
for line in open(tsv, encoding='utf-8'):
    parts = line.rstrip('\n').split('\t')
    tok, typ, meth = int(parts[0]), parts[1], parts[2]
    short = typ.split('.')[-1]
    tok2name[tok] = f'{short}.{meth}'
    if parts[3]:
        r = tuple(map(int, parts[3].split()))
        byname.setdefault(f'{typ}.{meth}', []).append(r)
        byname.setdefault(f'{short}.{meth}', []).append(r)

d = open(os.path.join(asmdir, 'MethodAddressToToken.db'), 'rb').read()
_, _, _, nm, off = struct.unpack_from('<4sIIII', d, 0)
addrs = struct.unpack_from(f'<{nm}q', d, off)
pairs = struct.unpack_from(f'<{nm * 2}i', d, off + nm * 8)
# other assemblies: m_<AsmName>.tsv next to this script, keyed by index in the db's name table
here = os.path.dirname(os.path.abspath(__file__))
asmnames = open(os.path.join(here, 'asmnames.txt'), encoding='utf-8').read().splitlines()
extra = {}
for i, n in enumerate(asmnames):
    f = os.path.join(here, f'm_{n}.tsv')
    if os.path.exists(f):
        m = {}
        for line in open(f, encoding='utf-8'):
            q = line.rstrip(chr(10)).split(chr(9))
            m[int(q[0])] = f"{q[1].split('.')[-1]}.{q[2]}"
        extra[i] = m
addr2names = {}
for i, a in enumerate(addrs):
    tok, asm = pairs[2 * i], pairs[2 * i + 1]
    if asm == 0 and tok in tok2name:
        addr2names.setdefault(a, []).append(tok2name[tok])
    elif asm in extra and tok in extra[asm]:
        addr2names.setdefault(a, []).append(extra[asm][tok])

x = open(os.path.join(asmdir, 'MethodXrefScanCache.db'), 'rb').read()

def ent(i):
    return struct.unpack_from('<qqq', x, 16 + i * 24)

def nm_(a):
    n = addr2names.get(a)
    if not n:
        return f'?{a:x}'
    return n[0] if len(n) == 1 else f'{n[0]}(+{len(n) - 1} folded)'

def main():
  seen = set()
  for t in targets:
      for (xs, xe, rs, re_) in byname.get(t, []):
          if (xs, rs) in seen:
              continue
          seen.add((xs, rs))
          callers = [ent(i)[0] for i in range(rs, re_)]
          cn = {}
          for a in callers:
              for n in addr2names.get(a, [f'?{a:x}']):
                  cn[n] = 1
          callees = [nm_(ent(i)[0]) for i in range(xs, xe) if ent(i)[2] == 1]
          print(f'## {t}  [{re_ - rs} call sites, {len(set(callers))} distinct caller bodies]')
          print('  callers: ' + ', '.join(cn))
          print('  calls:   ' + ', '.join(c for c in dict.fromkeys(callees) if not c.startswith('?')))
      if t not in byname:
          print(f'## {t}: not found')


def reverse(names):
    want = set(names)
    out = {}
    for line in open(tsv, encoding='utf-8'):
        q = line.rstrip(chr(10)).split(chr(9))
        if not q[3]:
            continue
        xs, xe, rs, re_ = map(int, q[3].split())
        for i in range(xs, xe):
            p_, at, typ = ent(i)
            for n in addr2names.get(p_, []):
                if n in want:
                    out.setdefault(n, set()).add(f"{q[1].split('.')[-1]}.{q[2]}")
    for n, c in out.items():
        print(f'## callers of {n} ({len(c)}): ' + ', '.join(sorted(c)))

if __name__ == '__main__':
    if targets and targets[0] == '--rev':
        reverse(targets[1:])
    else:
        main()
