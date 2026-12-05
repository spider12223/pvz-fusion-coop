"""usage: python -I fold.py methods.tsv asmdir Type.Method...  -> native address and how many methods share it (COMDAT folding)"""
import os, struct, sys
tsv, asmdir = sys.argv[1], sys.argv[2]
name2toks, tok2name = {}, {}
for line in open(tsv, encoding='utf-8'):
    p = line.rstrip('\n').split('\t')
    tok = int(p[0]); n = f"{p[1]}.{p[2]}"; s = f"{p[1].split('.')[-1]}.{p[2]}"
    tok2name[tok] = s
    name2toks.setdefault(n, []).append(tok); name2toks.setdefault(s, []).append(tok)
d = open(os.path.join(asmdir, 'MethodAddressToToken.db'), 'rb').read()
_, _, _, nm, off = struct.unpack_from('<4sIIII', d, 0)
addrs = struct.unpack_from(f'<{nm}q', d, off); pairs = struct.unpack_from(f'<{nm*2}i', d, off + nm*8)
tok2addr, addrcount = {}, {}
for i, a in enumerate(addrs):
    addrcount[a] = addrcount.get(a, 0) + 1
    if pairs[2*i+1] == 0:
        tok2addr[pairs[2*i]] = a
for t in sys.argv[3:]:
    for tok in dict.fromkeys(name2toks.get(t, [])):
        a = tok2addr.get(tok)
        print(f"{t}: tok {tok} addr {hex(a) if a else None} shared_by {addrcount.get(a, 0)}")
