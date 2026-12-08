"""Serve the current standalone Unity export with gzip and WebAssembly headers."""
from functools import partial
from http.server import SimpleHTTPRequestHandler, ThreadingHTTPServer
from pathlib import Path
from urllib.parse import urlsplit
import argparse

ROOT = Path(__file__).resolve().parents[1] / 'Builds' / 'PixelHunt-Web'


class Player(SimpleHTTPRequestHandler):
    def send_head(self):
        # Unity reuses the same filenames across exports. Two builds can have
        # identical timestamps, and copying an export can move its date back.
        # Always serve the file currently on disk, including on Unity cache checks.
        del self.headers['If-Modified-Since']
        return super().send_head()

    def guess_type(self, path):
        plain = path[:-3] if path.endswith('.gz') else path
        return {'.wasm': 'application/wasm', '.js': 'application/javascript',
                '.data': 'application/octet-stream'}.get(Path(plain).suffix, super().guess_type(plain))

    def end_headers(self):
        if urlsplit(self.path).path.endswith('.gz'):
            self.send_header('Content-Encoding', 'gzip')
        self.send_header('Cache-Control', 'no-store')
        super().end_headers()


if __name__ == '__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument('--port', type=int, default=8523)
    parser.add_argument('--directory', type=Path, default=ROOT,
                        help='Unity export to serve, e.g. an archived build for timing comparisons')
    args = parser.parse_args()
    if not (args.directory / 'index.html').is_file():
        raise SystemExit('Build PixelHunt-Web in Unity first.')
    with ThreadingHTTPServer(('127.0.0.1', args.port), partial(Player, directory=str(args.directory.resolve()))) as server:
        print(f'PixelHunt at http://127.0.0.1:{args.port}/', flush=True)
        server.serve_forever()
