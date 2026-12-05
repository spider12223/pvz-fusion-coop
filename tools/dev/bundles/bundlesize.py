"""Total compressed vs uncompressed size of UnityFS bundles (from the block table)."""
import os, struct, sys
sys.argv = sys.argv  # paths
exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'bundleinfo.py')).read().split('tot = collections.Counter()')[0])
def sizes(path):
    d = open(path, 'rb').read()
    if not d.startswith(b'UnityFS\0'): return None
    p = 8; ver, = struct.unpack('>I', d[p:p + 4]); p += 4
    for _ in range(2): p = d.index(b'\0', p) + 1
    total, csize, usize, flags = struct.unpack('>qIII', d[p:p + 20]); p += 20
    if ver >= 7: p = (p + 15) // 16 * 16
    bi = d[-csize:] if flags & 0x80 else d[p:p + csize]
    if flags & 0x3F in (2, 3): bi = lz4_block(bi, usize)
    n, = struct.unpack('>I', bi[16:20]); q = 20; u = c = 0
    for _ in range(n):
        a, b, fl = struct.unpack('>IIH', bi[q:q + 10]); q += 10; u += a; c += b
    return c, u
for root in sys.argv[1:]:
    C = U = k = 0
    for dp, _, fs in os.walk(root):
        for f in fs:
            if f.endswith('.android'): continue
            r = sizes(os.path.join(dp, f))
            if r: C += r[0]; U += r[1]; k += 1
    print(f'{root}: {k} bundles, {C / 1048576:.0f} MB LZMA -> {U / 1048576:.0f} MB unpacked')
