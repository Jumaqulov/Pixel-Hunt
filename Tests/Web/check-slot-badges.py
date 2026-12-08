"""Check badge shapes in the reduced-motion frames from check-rules.cjs daisy."""
from pathlib import Path
import re
import sys

from PIL import Image

folder = Path(sys.argv[1]) if len(sys.argv) > 1 else Path(__file__).resolve().parents[2] / "Builds/Controls"


def badge(image, seat):
    # Sample only the symbol, excluding the circular outline. Discard hue so
    # changing just the badge color cannot satisfy the two shape assertions.
    w, h = image.size
    scale = min(w / 358, h / 692)
    x = round(w / 2 + (102 * seat - 15) * scale)
    y = round(h - 247 * scale)
    radius = round(7.3 * scale)

    def row(dy):
        return "".join("1" if image.getpixel((i, y + round(dy * scale))) > 175 else "0"
                       for i in range(x - radius, x + radius + 1))

    middle = row(0)
    ends = [row(dy)[1:-1] for dy in (-5, 5)]  # avoid the rim at the corners
    if len(re.findall("1+", middle)) == 3 and all("1" not in r for r in ends):
        return "dots"
    if (len(re.findall("1+", middle)) == 1 and
            all(r.count("1") >= 2 * middle.count("1") for r in ends)):
        return "hourglass"
    raise AssertionError((image.size, seat, ends[0], middle, ends[1]))


for width, height in [(390, 740), (907, 510)]:
    for stage, expected in [
        ("working", ["dots"]),
        ("nine-waiting", ["hourglass"]),
        ("mixed", ["hourglass", "dots"]),
        ("resumed", ["dots"]),
    ]:
        with Image.open(folder / f"{width}-daisy-{stage}.png") as frame:
            assert frame.size == (width, height)
            gray = frame.convert("L")
            actual = [badge(gray, seat) for seat in range(len(expected))]
            assert actual == expected, (width, stage, actual)
            print(width, stage, *actual)
