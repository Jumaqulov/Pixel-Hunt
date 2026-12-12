"""Browser-free package regressions. Run python Tests/test_package_pixelhunt.py."""
import gzip
import hashlib
import json
import shutil
import subprocess
import sys
import tempfile
import threading
import unittest
import warnings
from http.server import BaseHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from zipfile import ZipFile

SCRIPT = Path(__file__).resolve().parents[1] / 'Tools' / 'package_pixelhunt.py'
PAGE = '''<!doctype html><html><body><canvas id="unity-canvas"></canvas>
<script src="Build/demo.loader.js"></script>
<script>
  s.src = "https://sdk.crazygames.com/crazygames-sdk-v3.js";
  sdk.init();
  sdk.game?.gameplayStart();
  createUnityInstance(canvas, {
    dataUrl: "Build/demo.data.gz",
    frameworkUrl: "Build/demo.framework.js.gz",
    codeUrl: "Build/demo.wasm.gz",
    productVersion: "1.2.3",
  });
</script></body></html>'''


class PackageTests(unittest.TestCase):
    def setUp(self):
        temp = tempfile.TemporaryDirectory()
        self.addCleanup(temp.cleanup)
        self.root = Path(temp.name)
        self.script = self.root / 'Tools' / SCRIPT.name
        self.script.parent.mkdir()
        shutil.copyfile(SCRIPT, self.script)
        self.settings = self.root / 'Unity3D/ProjectSettings/ProjectSettings.asset'
        self.settings.parent.mkdir(parents=True)
        self.settings.write_text('  bundleVersion: 1.2.3\n  AndroidBundleVersionCode: 8\n', encoding='utf8')
        self.player = self.root / 'Builds/PixelHunt-Web'
        self.archive = self.player.with_suffix('.zip')
        self.manifest = self.player.with_name('PixelHunt-manifest.json')
        self.files = {
            'index.html': PAGE.encode(),
            'Licenses/Nunito-OFL.txt': b'Nunito OFL',
            'Licenses/LilitaOne-OFL.txt': b'Lilita OFL',
            'Build/demo.loader.js': b'function createUnityInstance(){}',
            'Build/demo.data.gz': gzip.compress(b'UnityWebData1.0\0data'),
            'Build/demo.framework.js.gz': gzip.compress(b'var unityFramework = function(){};'),
            'Build/demo.wasm.gz': gzip.compress(b'\0asm\1\0\0\0'),
        }
        for name, body in self.files.items():
            path = self.player / name
            path.parent.mkdir(exist_ok=True, parents=True)
            path.write_bytes(body)

    def cli(self, *args, error=None):
        # Optimized Python must perform exactly the same release checks.
        process = subprocess.run([sys.executable, '-B', '-O', '-X', 'utf8', self.script, *args],
                                 cwd=self.root, capture_output=True, encoding='utf8', timeout=30)
        if error is None:
            self.assertEqual(process.returncode, 0, process.stderr)
        else:
            self.assertNotEqual(process.returncode, 0, process.stdout)
            self.assertIn(error, process.stderr)
            self.assertNotIn('Traceback', process.stderr)
        return process.stdout

    def test_pack_and_check(self):
        initial = sum(len(b) for n, b in self.files.items() if not n.startswith('Licenses/'))
        output = self.cli()
        self.assertIn(f'{initial} bytes', output)
        self.assertIn('20 MB', output)
        meta = json.loads(self.manifest.read_bytes())
        self.assertEqual(set(meta), {'productVersion', 'AndroidBundleVersionCode', 'archive', 'web', 'unity'})
        self.assertEqual(meta['productVersion'], '1.2.3')
        self.assertEqual(meta['AndroidBundleVersionCode'], 8)
        self.assertEqual(set(meta['web']), set(self.files))
        with ZipFile(self.archive) as z:
            self.assertEqual(sorted(z.namelist()), sorted(self.files))
            for name, body in self.files.items():
                self.assertEqual(z.read(name), body)
        before = [p.stat().st_mtime_ns for p in (self.archive, self.manifest)]
        self.cli('--check')
        self.settings.write_text('  bundleVersion: 1.2.3\n  AndroidBundleVersionCode: 9\n', encoding='utf8')
        self.cli('--check', error='manifest')
        self.assertEqual(before, [p.stat().st_mtime_ns for p in (self.archive, self.manifest)])

    def test_bad_page_or_reference_preserves_release(self):
        self.cli()
        old = (self.archive.read_bytes(), self.manifest.read_bytes())
        for old_text, new_text in (
            ('unity-canvas', 'missing'), ('createUnityInstance', 'missing'),
            ('<script src=', '<script src="bad.js" src='),
            ('crazygames-sdk-v3.js', 'wrong.js'), ('sdk.init()', '// sdk.init()'),
            ('sdk.game?.gameplayStart()', 'sdk.game?.wrong()'), ('1.2.3', '1.2.2'),
            ('dataUrl:', 'dataUrl: "Build/other.data.gz", dataUrl:'),
            ('Build/demo.data.gz', '/Build/demo.data.gz'), ('Build/demo.wasm.gz', 'https://x/demo.wasm.gz'),
            ('Build/demo.loader.js', '../Build/demo.loader.js'),
            ('Build/demo.framework.js.gz', 'Build/../Build/demo.framework.js.gz'),
            ('Build/demo.loader.js', 'Build/☀.loader.js'),
            ('Build/demo.data.gz', 'Build\\demo.data.gz'),
            *((name, name.replace('demo', 'missing')) for name in self.files if name.startswith('Build/')),
        ):
            with self.subTest(replacement=new_text):
                (self.player / 'index.html').write_text(PAGE.replace(old_text, new_text), encoding='utf8')
                self.cli(error='index.html')
                self.assertEqual(old, (self.archive.read_bytes(), self.manifest.read_bytes()))

    def test_missing_extra_and_invalid_payloads(self):
        for name, body in self.files.items():
            with self.subTest(missing=name):
                path = self.player / name
                path.unlink()
                self.cli(error=name)
                path.write_bytes(body)
            if name.endswith('.gz'):
                for data in (body[:-1], gzip.compress(b'not a Unity payload')):
                    with self.subTest(damaged=name):
                        path.write_bytes(data)
                        self.cli(error=name)
                        path.write_bytes(body)
        for name in ('Build/previous.loader.js', 'note.txt', 'Licenses/☀.txt'):
            path = self.player / name
            path.write_text('unrelated', encoding='utf8')
            self.cli(error=name)
            path.unlink()
        self.assertFalse(self.archive.exists())
        self.assertFalse(self.manifest.exists())

    def test_reject_duplicate_unsafe_and_changed_members_even_with_updated_hash(self):
        self.cli()
        meta = json.loads(self.manifest.read_bytes())
        for name in ('index.html', 'INDEX.HTML', '../index.html', '/index.html', 'Build\\demo.data.gz',
                     'Build/☀.wasm.gz', 'Build/unused', None):
            with self.subTest(member=name), warnings.catch_warnings():
                warnings.simplefilter('ignore', UserWarning)
                with ZipFile(self.archive, 'w') as z:
                    for key, body in self.files.items():
                        z.writestr(key, body if name or key != 'index.html' else b'corrupt')
                    if name:
                        z.writestr(name, self.files['index.html'])
                meta['archive'] = hashlib.sha256(self.archive.read_bytes()).hexdigest()
                self.manifest.write_text(json.dumps(meta), encoding='utf8')
                self.cli('--check', error='ZIP')
        self.archive.write_bytes(b'corrupt')
        self.cli('--check', error='ZIP')

    def test_mobile_homepage_budget_is_advisory(self):
        with (self.player / 'Build/demo.loader.js').open('ab') as f:
            f.write(b' ' * 20_000_000)
        self.assertIn('above 20 MB', self.cli())

    def test_http_under_a_subdirectory(self):
        self.cli()
        files = self.files
        failures = {}

        class Handler(BaseHTTPRequestHandler):
            def log_message(self, *args):
                pass

            def do_GET(self):
                name = self.path[len('/games/demo/'):] if self.path.startswith('/games/demo/') else ''
                if name not in files:
                    self.send_error(404)
                    return
                wrong = failures.get(name)
                mime = 'text/plain'
                for suffix, kind in (('.html', 'text/html'), ('.js', 'text/javascript'),
                                     ('.js.gz', 'application/javascript'), ('.wasm.gz', 'application/wasm'),
                                     ('.data.gz', 'application/octet-stream')):
                    if name.endswith(suffix):
                        mime = kind
                self.send_response(206 if wrong == 'status' else 200)
                self.send_header('Content-Type', 'text/plain' if wrong == 'mime' else mime)
                if (name.endswith('.gz') and wrong != 'encoding') or wrong in ('compressed', 'false-gzip'):
                    self.send_header('Content-Encoding', 'gzip')
                self.end_headers()
                data = gzip.compress(files[name]) if wrong == 'compressed' else files[name]
                self.wfile.write(b'wrong' if wrong == 'body' else data)

        with ThreadingHTTPServer(('127.0.0.1', 0), Handler) as server:
            thread = threading.Thread(target=server.serve_forever, daemon=True)
            thread.start()
            try:
                url = f'http://127.0.0.1:{server.server_port}/games/demo'
                self.cli('--check', '--url', url)
                failures['index.html'] = 'compressed'
                self.cli('--check', '--url', url)
                failures.clear()
                for name, reason in [('index.html', 'status'), ('index.html', 'mime'),
                                     ('index.html', 'false-gzip'),
                                     ('Build/demo.data.gz', 'encoding'), ('Build/demo.wasm.gz', 'mime'),
                                     ('Build/demo.framework.js.gz', 'mime'), ('Build/demo.loader.js', 'body'),
                                     ('Licenses/Nunito-OFL.txt', 'body')]:
                    with self.subTest(name=name, reason=reason):
                        failures[name] = reason
                        self.cli('--check', '--url', url + '/', error=name)
                        failures.clear()
            finally:
                server.shutdown()
                thread.join()


if __name__ == '__main__':
    unittest.main()
