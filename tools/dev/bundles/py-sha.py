"""Reference hashes: Python's lzma decode of every bundle's data (to compare with convtest --verify)."""
import hashlib, importlib.util, os, sys
spec = importlib.util.spec_from_file_location('ufs', os.path.join(os.path.dirname(os.path.abspath(__file__)), 'unityfs.py'))
src = open(spec.origin).read().split("info, data = read(sys.argv[1])")[0]
ns = {}; exec(src, ns)
for d in sys.argv[1:]:
    for root, _, files in os.walk(d):
        for f in files:
            p = os.path.join(root, f)
            if f.endswith('.android'): continue
            with open(p, 'rb') as fh:
                if fh.read(7) != b'UnityFS': continue
            info, data = ns['read'](p)
            print(hashlib.sha256(data).hexdigest(), f)
