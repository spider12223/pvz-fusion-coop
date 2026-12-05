"""Translation batches for CommunityCompat.
  split <missing.txt> <n>       -> english/batches/batch-<i>.json (JSON arrays of the Chinese strings)
  check                         -> validates english/batches/en-<i>.json against batch-<i>.json
  merge <out.json>              -> one {chinese: english} map from every valid en-<i>.json
A translation is valid when it keeps the original's rich-text tags, {placeholders}, line breaks and numbers, and has no Chinese left."""
import json, os, re, sys

here = os.path.dirname(os.path.abspath(__file__))
bdir = os.path.join(here, 'batches')
CJK = re.compile(r'[㐀-鿿]')

def shape(s):
    # {...} with Chinese inside is flavour text in braces (a formula, a joke), not a placeholder: it gets translated
    return (sorted(re.findall(r'</?[a-zA-Z]+(?:=[^>]*)?>', s)), sorted(p for p in re.findall(r'\{[^}]*\}', s) if not CJK.search(p)), s.count('\n'),
            sorted(re.findall(r'\d+(?:\.\d+)?', s)))

def problems(src, en):
    out = []
    if not isinstance(en, str) or not en.strip(): return ['empty']
    a, b = shape(src), shape(en)
    for name, x, y in zip(('tags', 'placeholders', 'line breaks', 'numbers'), a, b):
        if name == 'placeholders':  # every real placeholder kept, and as many braces as before
            if not set(x) <= set(y) or src.count('{') != en.count('{'): out.append(f'{name} differ: {x} vs {y}')
        elif x != y: out.append(f'{name} differ: {x} vs {y}')
    if CJK.search(en): out.append('Chinese left')
    return out

cmd = sys.argv[1]
if cmd == 'split':
    items = [json.loads(l) for l in open(sys.argv[2], encoding='utf-8') if l.strip()]
    n = int(sys.argv[3]); os.makedirs(bdir, exist_ok=True)
    size = (len(items) + n - 1) // n
    for i in range(n):
        json.dump(items[i * size:(i + 1) * size], open(os.path.join(bdir, f'batch-{i}.json'), 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print(len(items), 'strings in', n, 'batches of', size)
elif cmd == 'check':
    total = bad = 0
    for f in sorted(os.listdir(bdir)):
        if not f.startswith('batch-'): continue
        src = json.load(open(os.path.join(bdir, f), encoding='utf-8'))
        enf = os.path.join(bdir, f.replace('batch-', 'en-'))
        if not os.path.exists(enf): print(f, 'no translation yet'); continue
        try: en = json.load(open(enf, encoding='utf-8'))
        except ValueError as e: print(f, 'translation file is not valid JSON:', e); bad += len(src); total += len(src); continue
        for s in src:
            total += 1
            p = ['missing'] if s not in en else problems(s, en[s])
            if p: bad += 1; print(f, repr(s[:60]), '|', '; '.join(p))
    print(f'{total - bad}/{total} valid')
elif cmd == 'merge':
    merged = {}
    for f in sorted(os.listdir(bdir)):
        if f.startswith('en-'):
            try: en = json.load(open(os.path.join(bdir, f), encoding='utf-8'))
            except ValueError as e: print(f, 'skipped, not valid JSON:', e); continue
            for k, v in en.items():
                if not problems(k, v): merged[k] = v
    json.dump(merged, open(sys.argv[2], 'w', encoding='utf-8'), ensure_ascii=False, indent=1)
    print(len(merged), 'translations written')
