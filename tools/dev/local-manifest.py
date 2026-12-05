"""Copy of a release manifest whose own-release files point at the local artifacts folders (testing before upload).
usage: python -I local-manifest.py <release dir> <out.json>   (a file from release vX.Y.Z is read from <artifacts>/release-X.Y.Z)"""
import json, os, re, sys

d, out = sys.argv[1], sys.argv[2]
artifacts = os.path.dirname(os.path.normpath(d))
m = json.load(open(os.path.join(d, 'manifest.json'), encoding='utf-8-sig'))
for c in m['components']:
    hit = re.search(r'/spider12223/[^/]+/releases/download/v([^/]+)/(.+)$', c['url'])
    if hit:
        c['url'] = os.path.join(artifacts, 'release-' + hit.group(1), hit.group(2))
        assert os.path.exists(c['url']), c['url']
json.dump(m, open(out, 'w', encoding='utf-8'), indent=1)
print('\n'.join(c['id'] + ' ' + c['url'][-60:] for c in m['components']))
