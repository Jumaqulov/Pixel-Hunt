"""Read-only preflight for the PixelHunt Basic Launch files, including the separate media."""
import argparse
import json
import re
import shutil
import subprocess

import package_pixelhunt as build


SUBMISSION = build.ROOT / 'Submission'


def ffmpeg_path():
    binary = shutil.which('ffmpeg')
    if binary:
        return binary
    try:
        import imageio_ffmpeg
    except ImportError as error:
        raise ValueError('Media validation requires FFmpeg on PATH or the imageio-ffmpeg package') from error
    return imageio_ffmpeg.get_ffmpeg_exe()


def check_media(binary, name, resolution):
    path = SUBMISSION / name
    video = path.suffix == '.mp4'
    size = path.stat().st_size
    if video and size > 50 * build.MB:
        raise ValueError(f'{name} exceeds 50 MB')
    # Decode the entire stream to catch broken files, including errors near the end.
    run = subprocess.run([binary, '-nostdin', '-hide_banner', '-nostats', '-xerror',
                          '-i', str(path), '-map', '0:v', '-f', 'null', '-'],
                         capture_output=True, encoding='utf8', errors='replace', timeout=120)
    if run.returncode:
        raise ValueError(f'{name} could not be decoded\n{run.stderr[-600:]}')
    info = run.stderr.partition('Stream mapping:')[0]
    streams = re.findall(r'^\s*Stream #0:\d+.*?Video: (.*)$', info, re.M)
    stream = build.only(streams, f'video stream in {name}')
    if not re.search(rf'\b{resolution}\b', stream):
        raise ValueError(f'Expected {resolution} for {name}, got {stream}')
    if video:
        duration = re.search(r'Duration: 00:00:(\d+(?:\.\d+)?)', info)
        if not duration or not 15 <= float(duration[1]) <= 20 or 'Audio:' in info:
            raise ValueError(f'{name} must be silent and last 15–20 seconds')
    print(f'{name}  {resolution}  {size} bytes' + (f'  {duration[1]} s  silent' if video else ''))


def check(url=None):
    build.package(check=True, url=url)
    manifest = json.loads(build.MANIFEST.read_text(encoding='utf8'))
    version = manifest['productVersion']
    if 'const fullLaunch = false;' not in (build.PLAYER / 'index.html').read_text(encoding='utf8'):
        raise ValueError('Export is missing the Basic Launch ad gate')
    listing = (SUBMISSION / 'Listing.md').read_text(encoding='utf8')
    if not listing.startswith(f'# PixelHunt {version} · CrazyGames Basic Launch\n'):
        raise ValueError('Check the version and launch stage in Submission/Listing.md')
    binary = ffmpeg_path()
    for name, resolution in (
            ('Covers/landscape.png', '1920x1080'), ('Covers/portrait.png', '800x1200'),
            ('Covers/square.png', '800x800'), ('Videos/landscape.mp4', '1920x1080'),
            ('Videos/portrait.mp4', '1080x1620')):
        if f'({name})' not in listing:
            raise ValueError(f'Listing does not link to {name}')
        check_media(binary, name, resolution)
    print(f'PixelHunt {version} Basic Launch local files passed. Verify Preview in the portal separately.')


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--url', help='Also compare the locally served WebGL files to the ZIP')
    try:
        check(parser.parse_args().url)
    except (ValueError, OSError, subprocess.TimeoutExpired) as error:
        raise SystemExit(f'Submission check failed: {error}') from error
