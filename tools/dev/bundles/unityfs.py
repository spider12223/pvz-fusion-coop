"""Reference: read a UnityFS bundle, decode its LZMA blocks with Python's lzma, and report the layout.
Used to check the C# converter (same uncompressed data, same nodes).
usage: python -I unityfs.py <bundle> [--dump <raw data out>]"""
import lzma, struct, sys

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

def lzma_block(data, usize):
    d = data[0]; lc = d % 9; d //= 9; lp = d % 5; pb = d // 5
    dict_size, = struct.unpack('<I', data[1:5])
    f = [{'id': lzma.FILTER_LZMA1, 'dict_size': max(dict_size, 4096), 'lc': lc, 'lp': lp, 'pb': pb}]
    return lzma.LZMADecompressor(format=lzma.FORMAT_RAW, filters=f).decompress(data[5:], max_length=usize)

def read(path):
    d = open(path, 'rb').read()
    p = 8
    ver, = struct.unpack('>I', d[p:p + 4]); p += 4
    strs = []
    for _ in range(2):
        e = d.index(b'\0', p); strs.append(d[p:e].decode()); p = e + 1
    total, csize, usize, flags = struct.unpack('>qIII', d[p:p + 20]); p += 20
    if ver >= 7: p = (p + 15) // 16 * 16
    if flags & 0x80: bi = d[len(d) - csize:]
    else: bi = d[p:p + csize]; p += csize
    if flags & 0x3F in (2, 3): bi = lz4_block(bi, usize)
    elif flags & 0x3F == 1: bi = lzma_block(bi, usize)
    if flags & 0x200: p = (p + 15) // 16 * 16
    n, = struct.unpack('>I', bi[16:20]); q = 20
    blocks = []
    for _ in range(n):
        u, c, fl = struct.unpack('>IIH', bi[q:q + 10]); q += 10; blocks.append((u, c, fl))
    nn, = struct.unpack('>I', bi[q:q + 4]); q += 4
    nodes = []
    for _ in range(nn):
        off, size, fl = struct.unpack('>qqI', bi[q:q + 20]); q += 20
        e = bi.index(b'\0', q); nodes.append((off, size, fl, bi[q:e].decode())); q = e + 1
    data = bytearray()
    for u, c, fl in blocks:
        raw = d[p:p + c]; p += c
        k = fl & 0x3F
        data += raw if k == 0 else lzma_block(raw, u) if k == 1 else lz4_block(raw, u)
    return {'version': ver, 'strings': strs, 'flags': hex(flags), 'blocks': len(blocks), 'block_flags': sorted({hex(b[2]) for b in blocks}),
            'nodes': nodes, 'data_len': len(data), 'expected': sum(b[0] for b in blocks)}, bytes(data)

info, data = read(sys.argv[1])
print({k: v for k, v in info.items() if k != 'nodes'}, 'nodes:', len(info['nodes']), info['nodes'][:2])
if '--dump' in sys.argv: open(sys.argv[sys.argv.index('--dump') + 1], 'wb').write(data)
