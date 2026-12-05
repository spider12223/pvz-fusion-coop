"""Unique compiler errors from a dotnet build log, paths shortened.
usage: python -I errs.py <build.log> [CS codes to skip...]"""
import re, sys

skip = set(sys.argv[2:])
seen = set()
for l in open(sys.argv[1], encoding='utf-8', errors='replace'):
    m = re.search(r'([^\\/]+\.cs\(\d+,\d+\)): error (CS\d+): (.*?)(?: \[[A-Z]:.*)?$', l.strip())
    if not m or m.group(2) in skip: continue
    k = m.group(0)
    if k not in seen:
        seen.add(k)
        print(f'{m.group(1)} {m.group(2)} {m.group(3)}')
