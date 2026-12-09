"""Compare actual WebGL frames with the finished card. Run after check-postcard-sheen.cjs."""
import argparse
import json
from pathlib import Path
import shutil
import subprocess

import numpy as np
from PIL import Image


def read(path):
    with Image.open(path) as im:
        return np.asarray(im.convert("RGB"), dtype=np.int16)


def video(folder, frames):
    # Replay the sampled browser timestamps at normal speed. Pad odd widths for H.264.
    import imageio_ffmpeg
    h, w = read(folder / frames[0]["file"]).shape[:2]
    cmd = [imageio_ffmpeg.get_ffmpeg_exe(), "-loglevel", "error", "-y", "-f", "rawvideo",
           "-pix_fmt", "rgb24", "-s", f"{w}x{h}", "-r", "60", "-i", "-", "-vf",
           "pad=ceil(iw/2)*2:ceil(ih/2)*2", "-c:v", "libx264", "-crf", "15", "-pix_fmt",
           "yuv420p", "-movflags", "+faststart", str(folder / "delivery.mp4")]
    start = max(-850, frames[0]["ms"])
    with subprocess.Popen(cmd, stdin=subprocess.PIPE) as proc:
        previous = None
        for t in np.arange(start, frames[-1]["ms"], 1000/60):
            frame = min(frames, key=lambda f: abs(f["ms"]-t))
            if frame is not previous:
                rgb = read(folder / frame["file"]).astype(np.uint8).tobytes()
                previous = frame
            proc.stdin.write(rgb)
        proc.stdin.close()
        assert proc.wait() == 0


def check(folder, encode):
    def load(name):
        return json.loads((folder / (name+".json")).read_text())
    win = load("win")["frames"]
    total = load("win")["total"]
    assert any(f["n"] == total - 1 and f["loaded"] and f["ms"] < 0 for f in win)
    ref = read(folder / win[-1]["file"])
    h, w = ref.shape[:2]
    s = min(w/360, h/680)
    x = lambda u: round(w/2+(u-180)*s)
    y = lambda v: round(h/2+(v-340)*s)
    card = np.s_[y(128):y(489), x(31):x(329)]
    art = np.s_[y(150):y(405), x(53):x(307)]
    assert np.array_equal(ref[card], read(folder/"settled.png")[card])
    # The stationary card is identical in the detail and result views.
    for name in ("detail", "back", "reload", "reduced"):
        frames = load(name)["frames"]
        seen = []
        for f in frames:
            im = read(folder/f["file"])
            # Ignore frames of the previous screen before the tap takes effect.
            if np.mean(np.max(abs(im[art]-ref[art]), axis=2) < 3) < .42:
                assert not seen, (name, "card disappeared")
                continue
            assert np.max(abs(im[card]-ref[card])) <= 2, (name, f)
            seen.append(f["ms"])
        assert len(seen) >= 3 and seen[-1]-seen[0] >= 350, (name, seen)
        if name == "reduced":
            assert seen[0] < 90, seen[0]
        print(w, name, len(seen), "unchanged card frames")
    positions = []
    for f in win:
        if f["ms"] < 0:
            continue
        assert f["n"] == total
        delta = read(folder/f["file"]) - ref
        light = delta[art].mean(axis=2)
        outside = delta.copy()
        outside[card] = 0
        assert np.max(abs(outside)) <= 2, ("outside postcard", f)
        # Paper behind the caption may catch the light. Solid ink must stay dark.
        title = np.s_[y(427):y(457), x(48):x(264)]
        # PostcardUI.Ink is navy (#102961). Allow small rendering differences
        # when finding solid glyph interiors, then compare those pixels strictly.
        ink = np.max(abs(ref[title] - [16, 41, 97]), axis=2) <= 6
        assert ink.sum() >= 50 and np.max(abs(delta[title][ink])) <= 2, ("caption", f)
        if light.max() < 8:
            continue
        rows, cols = np.where(light > 10)
        if len(rows) < 30:
            continue
        assert f["ms"] < 355, ("late or repeated sweep", f)
        # A diagonal leaning right at the top has decreasing x as screen y rises.
        positions.append((f, float(cols.mean()/light.shape[1]), float(np.corrcoef(rows, cols)[0,1])))
    print(w, "ms, horizontal center, diagonal correlation",
          [(f["ms"], round(c,2), round(r,2)) for f,c,r in positions])
    assert len(positions) >= 3 and win[-1]["ms"] >= 750
    centers = [c for _,c,_ in positions]
    assert min(centers) < .35 and max(centers) > .65 and np.min(np.diff(centers)) > -.02
    assert min(r for _,_,r in positions) < -.5
    for name in ("replay","next"):
        data = load(name)
        assert 0 < data["up"] < 320
        # Confirm the sweep was visible before release, even on an already collected card.
        before = [f for f in data["frames"] if 0 <= f["ms"] < data["up"] and f["n"] == total][-1]
        diff = read(folder/before["file"])[art]-ref[art]
        assert diff.min() >= -2 and diff.mean(axis=2).max() > 8, name
    picks = [max((f for f in win if f["ms"] < 0), key=lambda f:f["ms"])]
    picks.extend(min(positions, key=lambda item:abs(item[1]-p))[0] for p in (.22,.5,.78))
    picks.append(next(f for f in win if f["ms"] >= 400))
    for label, f in zip(("arrival","left","middle","right","done"), picks):
        shutil.copyfile(folder/f["file"],folder/(label+".png"))
        print(w, label, f["ms"], "ms")
    if encode:
        video(folder, win)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("root",type=Path)
    parser.add_argument("--video",action="store_true",help="Also export MP4 using imageio-ffmpeg")
    parser.add_argument("--width",choices=["390","907"])
    args = parser.parse_args()
    for size in ([args.width] if args.width else ["390","907"]):
        check(args.root/("sheen-"+size), args.video)
