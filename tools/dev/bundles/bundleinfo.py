"""Compression of Unity asset bundles (UnityFS): block-info and data-block compression.
usage: python -I bundleinfo.py <file or folder>...   (folders: every file starting with UnityFS)"""
import os, struct, sys, collections

KIND = {0: 'none', 1: 'LZMA', 2: 'LZ4', 3: 'LZ4HC'}

def lz4_block(src, size):
    out, i = bytearray(), 0
    while i < len(src):
        tok = src[i]; i += 1
        lit = tok >> 4
        if lit == 15:
            while True:
                b = src[i]; i += 1; lit += b
                if b != 255: break
        out += src[i:i + lit]; i += lit
        if i >= len(src) or len(out) >= size: break
        off = src[i] | src[i + 1] << 8; i += 2
        ml = tok & 15
        if ml == 15:
            while True:
                b = src[i]; i += 1; ml += b
                if b != 255: break
        ml += 4
        for _ in range(ml): out.append(out[-off])
    return bytes(out)

def info(path):
    d = open(path, 'rb').read()
    if not d.startswith(b'UnityFS\0'): return None
    p = 8
    ver, = struct.unpack('>I', d[p:p + 4]); p += 4
    for _ in range(2): p = d.index(b'\0', p) + 1
    total, csize, usize, flags = struct.unpack('>qIII', d[p:p + 20]); p += 20
    if ver >= 7: p = (p + 15) // 16 * 16
    if flags & 0x80: bi = d[-csize:] if csize else b''
    else: bi = d[p:p + csize]
    kind = flags & 0x3F
    if kind in (2, 3): bi = lz4_block(bi, usize)
    elif kind == 1: return {'blocks': 'LZMA block info', 'size': len(d)}
    q = 16
    n, = struct.unpack('>I', bi[q:q + 4]); q += 4
    c = collections.Counter()
    for _ in range(n):
        u, cs, fl = struct.unpack('>IIH', bi[q:q + 10]); q += 10
        c[KIND.get(fl & 0x3F, fl & 0x3F)] += cs
    return {'blocks': dict(c), 'size': len(d)}

tot = collections.Counter(); files = []
for a in sys.argv[1:]:
    paths = [os.path.join(r, f) for r, _, fs in os.walk(a) for f in fs] if os.path.isdir(a) else [a]
    for p in paths:
        try: r = info(p)
        except Exception as e: r = {'blocks': f'error {e}', 'size': os.path.getsize(p)}
        if r is None: continue
        files.append((p, r))
        if isinstance(r['blocks'], dict):
            for k, v in r['blocks'].items(): tot[k] += v
        else: tot[r['blocks']] += r['size']
print(len(files), 'bundles; bytes by data-block compression:', {k: f'{v / 1048576:.0f} MB' for k, v in tot.items()})
for p, r in files[:4]: print(' ', os.path.basename(p), r)
