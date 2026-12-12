"""Package PixelHunt's tested Unity export, or check it without changing any files."""
import argparse
import gzip
import hashlib
import json
import re
import stat
import tempfile
import urllib.request
import zlib
from html.parser import HTMLParser
from http.client import HTTPException
from pathlib import Path
from urllib.parse import quote, urlsplit
from zipfile import BadZipFile, ZipFile, ZipInfo, ZIP_DEFLATED

ROOT = Path(__file__).resolve().parents[1]
PLAYER = ROOT / 'Builds' / 'PixelHunt-Web'
UNITY = ROOT / 'Unity3D'
ARCHIVE = PLAYER.with_suffix('.zip')
MANIFEST = PLAYER.with_name('PixelHunt-manifest.json')
LICENSES = {'Licenses/LilitaOne-OFL.txt', 'Licenses/Nunito-OFL.txt'}
SDK = 'https://sdk.crazygames.com/crazygames-sdk-v3.js'
MB = 1_000_000


def sha(data):
    return hashlib.sha256(data).hexdigest()


def only(items, label):
    if len(items) != 1:
        raise ValueError(f'Expected one {label}, found {len(items)}')
    return items[0]


class UnityPage(HTMLParser):
    """Read the script tags and literal configuration emitted by the MosaicBurrow template."""
    def __init__(self):
        super().__init__()
        self.canvases = 0
        self.sources = []
        self.inline = []
        self.in_script = False

    def handle_starttag(self, tag, attrs):
        if tag == 'script' and sum(key == 'src' for key, _ in attrs) > 1:
            raise ValueError('Duplicate script src in index.html')
        attrs = dict(attrs)
        if tag == 'canvas' and attrs.get('id') == 'unity-canvas':
            self.canvases += 1
        if tag == 'base' and attrs.get('href') not in (None, '', './'):
            raise ValueError('index.html changes the base of the relative Build paths')
        if tag == 'script':
            self.in_script = 'src' not in attrs
            if not self.in_script:
                self.sources.append(attrs['src'] or '')

    def handle_endtag(self, tag):
        if tag == 'script':
            self.in_script = False

    def handle_data(self, data):
        if self.in_script:
            self.inline.append(data)


def page_files(html, version):
    page = UnityPage()
    page.feed(html.decode('utf-8-sig'))
    page.close()
    if page.canvases != 1:
        raise ValueError('index.html needs one unity-canvas')
    # Ignore JS comments while preserving quoted URLs, including the SDK origin.
    code = re.sub(r'''("(?:\\.|[^"\\])*"|'(?:\\.|[^'\\])*')|//[^\n]*|/\*.*?\*/''',
                  lambda m: m[1] or '', '\n'.join(page.inline), flags=re.S)
    sdk_tags = page.sources.count(SDK) + len(re.findall(rf'''\.src\s*=\s*["']{re.escape(SDK)}["']''', code))
    if (sdk_tags != 1 or not re.search(r'\b(?:sdk|SDK)\.init\s*\(', code)
            or not re.search(r'\.game\??\.gameplayStart\s*\(', code)):
        raise ValueError('index.html needs the CrazyGames SDK v3, init and gameplayStart')
    config = only(re.findall(r'\bcreateUnityInstance\s*\(\s*canvas\s*,\s*\{([^{}]*)\}', code),
                  'createUnityInstance configuration in index.html')

    def field(key):
        value = only(re.findall(rf'\b{key}\s*:\s*([^,\n]+)', config), f'{key} in index.html')
        literal = re.fullmatch(r'''(["'])([^"']+)\1''', value.strip())
        if not literal:
            raise ValueError(f'Expected a string for {key} in index.html')
        return literal[2]

    if field('productVersion') != version:
        raise ValueError(f'index.html version differs from Unity {version}. Rebuild before packaging.')
    loader = only([src for src in page.sources if src != SDK], 'loader script in index.html')
    expected = {'index.html', *LICENSES}
    for reference, suffix in ((loader, '.loader.js'), (field('dataUrl'), '.data.gz'),
                              (field('frameworkUrl'), '.framework.js.gz'), (field('codeUrl'), '.wasm.gz')):
        name = reference[2:] if reference.startswith('./') else reference
        if not re.fullmatch(r'Build/[A-Za-z0-9_.-]+' + re.escape(suffix), name):
            raise ValueError(f'index.html needs a relative Build/*{suffix} path, found {reference!r}')
        expected.add(name)
    return expected


def validate_payload(name, data):
    if not data:
        raise ValueError(f'Empty file: {name}')
    if name.endswith('.gz'):
        try:
            data = gzip.decompress(data)  # Read through the trailer to verify the CRC and size.
        except (OSError, EOFError, zlib.error) as error:
            raise ValueError(f'Invalid gzip file {name}: {error}') from error
    if name.endswith('.data.gz') and not data.startswith(b'UnityWebData1.0\0'):
        raise ValueError(f'Invalid Unity data: {name}')
    if name.endswith('.wasm.gz') and not data.startswith(b'\0asm\1\0\0\0'):
        raise ValueError(f'Invalid WebAssembly header: {name}')
    if name.endswith('.loader.js') and b'createUnityInstance' not in data:
        raise ValueError(f'Invalid Unity loader: {name}')
    if name.endswith('.framework.js.gz') and b'unityFramework' not in data:
        raise ValueError(f'Invalid Unity framework: {name}')


def read_export(version):
    files = {}
    total = 0
    for path in sorted(PLAYER.rglob('*')):
        name = path.relative_to(PLAYER).as_posix()
        if path.is_symlink() or getattr(path, 'is_junction', lambda: False)():
            raise ValueError(f'Linked export path: {name}')
        if path.is_dir():
            continue
        if not path.is_file() or not name.isascii():
            raise ValueError(f'Invalid export file: {name}')
        total += path.stat().st_size
        if total > 250 * MB:
            raise ValueError('WebGL export exceeds 250 MB')
        files[name] = path
    if 'index.html' not in files:
        raise ValueError('Missing index.html at the root of the WebGL export')
    html = files['index.html'].read_bytes()
    expected = page_files(html, version)
    if files.keys() != expected:
        raise ValueError(f'File list differs from index.html and licenses. Missing {sorted(expected-files.keys())}, '
                         f'unexpected {sorted(files.keys()-expected)}')
    payloads = {name: html if name == 'index.html' else path.read_bytes() for name, path in files.items()}
    for name, data in payloads.items():
        validate_payload(name, data)
    return payloads


def verify_http(base, files):
    url = urlsplit(base)
    if url.scheme not in ('http', 'https') or not url.netloc or url.query or url.fragment:
        raise ValueError('--url needs the HTTP(S) directory containing index.html')
    types = {'.html': ('text/html',), '.js': ('text/javascript', 'application/javascript'),
             '.wasm': ('application/wasm',), '.data': ('application/octet-stream', 'application/gzip')}
    for name, data in files.items():
        try:
            with urllib.request.urlopen(base.rstrip('/') + '/' + quote(name), timeout=10) as response:
                if response.status != 200:
                    raise ValueError(f'HTTP {response.status} for {name}')
                encoding = ','.join(response.headers.get_all('Content-Encoding', [])).strip().lower()
                if name.endswith('.gz') and encoding != 'gzip':
                    raise ValueError(f'Missing Content-Encoding: gzip for {name}')
                kind = types.get(Path(name.removesuffix('.gz')).suffix)
                if kind and response.headers.get_content_type() not in kind:
                    raise ValueError(f'Wrong Content-Type for {name}: {response.headers.get("Content-Type")}')
                # The .gz artifacts must match on the wire. A server may independently
                # gzip the ordinary HTML or loader, which the browser decodes on receipt.
                if not name.endswith('.gz') and encoding == 'gzip':
                    with gzip.GzipFile(fileobj=response) as decoded:
                        body = decoded.read(len(data) + 1)
                elif encoding in ('', 'identity', 'gzip'):
                    body = response.read(len(data) + 1)
                else:
                    raise ValueError(f'Unexpected Content-Encoding for {name}: {encoding}')
                if body != data:
                    raise ValueError(f'HTTP content differs from {name}')
        except (OSError, HTTPException, EOFError, zlib.error) as error:
            raise ValueError(f'HTTP check failed for {name}: {error}') from error


def verify_zip(path, files):
    try:
        with ZipFile(path) as z:
            entries = z.infolist()
            # Membership alone would let a second central-directory entry shadow the first.
            if sorted(entry.orig_filename for entry in entries) != sorted(files):
                raise ValueError('ZIP must contain the seven exact export paths once each')
            for entry in entries:
                data = files[entry.filename]
                if (stat.S_ISLNK(entry.external_attr >> 16) or entry.file_size != len(data)
                        or z.read(entry) != data):
                    raise ValueError(f'ZIP entry differs from {entry.filename}')
    except (BadZipFile, RuntimeError, EOFError, zlib.error) as error:
        raise ValueError(f'Invalid ZIP: {error}') from error
    return sha(path.read_bytes())


def unique_keys(pairs):
    result = dict(pairs)
    if len(result) != len(pairs):
        raise ValueError('Duplicate key in manifest')
    return result


def package(check, url):
    settings = (UNITY / 'ProjectSettings/ProjectSettings.asset').read_text(encoding='utf8')
    version = only(re.findall(r'^  bundleVersion: (\S+)\s*$', settings, re.M), 'Unity bundleVersion')
    android = int(only(re.findall(r'^  AndroidBundleVersionCode: (\d+)\s*$', settings, re.M),
                       'AndroidBundleVersionCode'))
    files = read_export(version)
    # https://docs.crazygames.com/requirements/technical/
    # Only the platform can measure all transfers up to the first gameplayStart.
    initial = sum(len(data) for name, data in files.items() if name not in LICENSES)
    print(f'Local initial payload estimate: {initial} bytes ({initial / MB:.2f} MB), '
          f'{"above" if initial > 20 * MB else "within"} 20 MB mobile homepage budget.')
    if initial > 50 * MB:
        raise ValueError('Local initial payload exceeds 50 MB')
    if url:
        verify_http(url, files)
    sources = {p.relative_to(UNITY).as_posix(): sha(p.read_bytes())
               for folder in ('Assets', 'Packages', 'ProjectSettings')
               for p in sorted((UNITY / folder).rglob('*')) if p.is_file()}

    def fingerprints(target):
        return dict(productVersion=version, AndroidBundleVersionCode=android, archive=verify_zip(target, files),
                    web={name: sha(data) for name, data in files.items()}, unity=sources)

    if check:
        current = fingerprints(ARCHIVE)
        if json.loads(MANIFEST.read_text(encoding='utf8'), object_pairs_hook=unique_keys) != current:
            raise ValueError('Existing manifest differs from the Unity source, WebGL export or ZIP')
    else:
        with tempfile.TemporaryDirectory(dir=ARCHIVE.parent) as work:
            target = Path(work) / ARCHIVE.name
            metadata = Path(work) / MANIFEST.name
            with ZipFile(target, 'w') as z:
                for name, data in files.items():
                    # Fixed ZIP timestamps keep repeated exports of the same bytes reproducible.
                    z.writestr(ZipInfo(name), data, compress_type=ZIP_DEFLATED)
            metadata.write_text(json.dumps(fingerprints(target), indent=2) + '\n', encoding='utf8')
            target.replace(ARCHIVE)
            metadata.replace(MANIFEST)
    print('Verified', len(sources), 'source files and', len(files), 'WebGL files.', ARCHIVE.stat().st_size, 'bytes in ZIP.')


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--url', help='Also compare each live HTTP response with its local file')
    parser.add_argument('--check', action='store_true', help='Verify the existing manifest and ZIP without writing')
    args = parser.parse_args()
    try:
        package(args.check, args.url)
    except (ValueError, OSError) as error:
        raise SystemExit(f'PixelHunt packaging failed: {error}') from error
