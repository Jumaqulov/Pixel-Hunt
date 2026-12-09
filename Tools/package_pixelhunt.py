"""Package the tested WebGL directory. Record local source and release fingerprints."""
import argparse
import gzip
import hashlib
import json
import re
import urllib.request
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED

root = Path(__file__).resolve().parents[1]
player = root / 'Builds' / 'PixelHunt-Web'
unity = root / 'Unity3D'
archive = player.with_suffix('.zip')
manifest = player.with_name('PixelHunt-manifest.json')
parser = argparse.ArgumentParser()
parser.add_argument('--url', help='Also compare each live HTTP response with its local file')
parser.add_argument('--check', action='store_true', help='Verify the existing manifest and ZIP without writing')
args = parser.parse_args()


def sha(data):
    return hashlib.sha256(data).hexdigest()


files = {p.relative_to(player).as_posix(): p for p in sorted(player.rglob('*')) if p.is_file()}
sources = {p.relative_to(unity).as_posix(): sha(p.read_bytes())
           for folder in ('Assets', 'Packages', 'ProjectSettings')
           for p in sorted((unity / folder).rglob('*')) if p.is_file()}
assert 'index.html' in files and 'Licenses/LilitaOne-OFL.txt' in files
assert 'Licenses/Nunito-OFL.txt' in files
settings = (unity / 'ProjectSettings/ProjectSettings.asset').read_text(encoding='utf8')
version = re.search(r'^  bundleVersion: (\S+)', settings, re.M).group(1)
android_code = int(re.search(r'^  AndroidBundleVersionCode: (\d+)', settings, re.M).group(1))
exported = re.search(r'\bproductVersion:\s*"([^"]+)"', files['index.html'].read_text(encoding='utf8'))
if not exported or exported.group(1) != version:
    raise SystemExit(f'WebGL version differs from Unity {version}. Rebuild before packaging.')
if args.url:
    for name, file in files.items():
        with urllib.request.urlopen(args.url.rstrip('/')+'/'+name, timeout=10) as response:
            assert response.read() == file.read_bytes(), name
            if name.endswith('.gz'):
                assert response.headers.get('Content-Encoding') == 'gzip', name
            if name.endswith('.wasm.gz'):
                assert response.headers.get_content_type() == 'application/wasm'
target = archive if args.check else archive.with_suffix('.new.zip')
if not args.check:
    with ZipFile(target, 'w', compression=ZIP_DEFLATED) as z:
        for name, file in files.items():
            z.write(file, name)
with ZipFile(target) as z:
    assert z.testzip() is None and set(z.namelist()) == set(files)
    for name, file in files.items():
        assert z.read(name) == file.read_bytes(), name
    assert gzip.decompress(z.read(next(n for n in files if n.endswith('.wasm.gz')))).startswith(b'\0asm')
fingerprints = dict(productVersion=version, AndroidBundleVersionCode=android_code,
                    archive=sha(target.read_bytes()), web={n: sha(f.read_bytes()) for n,f in files.items()}, unity=sources)
if args.check:
    assert json.loads(manifest.read_text(encoding='utf8')) == fingerprints, 'Source or export changed since packaging'
else:
    target.replace(archive)
    manifest.write_text(json.dumps(fingerprints, indent=2)+'\n', encoding='utf8')
print('Verified', len(sources), 'source files and', len(files), 'WebGL files.', archive.stat().st_size, 'bytes in ZIP.')
