"""Generate Variant-2 Cobalt-Blue & Metallic-Gold UI textures and 3D wooden crates."""
from __future__ import annotations

from math import cos, pi, sin, sqrt
from pathlib import Path
import re

import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parents[1]
RES = ROOT / "Unity3D" / "Assets" / "Burrow" / "Resources"
TRAY = RES / "TrayArt"


def _hex_rgb(code: str) -> tuple[int, int, int]:
    return tuple(bytes.fromhex(code.lstrip("#")))


def _mix(a: tuple[int, ...], b: tuple[int, ...], t: float) -> tuple[int, ...]:
    t = max(0.0, min(1.0, t))
    return tuple(round(x * (1.0 - t) + y * t) for x, y in zip(a, b))


def _clamp_crate_rgb(rgb: tuple[int, int, int]) -> tuple[int, int, int]:
    """Keep extreme whites/blacks vivid enough to read bevels & plank seams cleanly."""
    r, g, b = rgb
    lum = 0.299 * r + 0.587 * g + 0.114 * b
    if lum > 235:
        # Soft sky-pearl wood crate so white digits with dark outline stay crisp
        return (206, 224, 246)
    if lum < 45:
        # Deep slate charcoal wood crate so plank grooves & seams read clearly
        return (48, 54, 72)
    return rgb


def make_cobalt_backdrop() -> None:
    """1024x1024 soft large-scale Royal Cobalt tonal diamond facets (NO harsh grid lines) + vignette."""
    n = 1024
    y, x = np.mgrid[:n, :n] / n
    k = 2.0  # large-scale subtle diamonds like Variant 2
    u = ((x + y) * k) % 1.0
    v = ((x - y) * k) % 1.0

    # Very subtle ±3% checkerboard facet difference + ultra-soft feathered edge (no dark grid lines)
    idx_u = np.floor((x + y) * k).astype(int)
    idx_v = np.floor((x - y) * k).astype(int)
    checker = ((idx_u + idx_v) % 2) * 2.0 - 1.0

    dist_edge = np.minimum(np.minimum(u, 1.0 - u), np.minimum(v, 1.0 - v))
    soft_seam = np.clip(dist_edge / 0.045, 0.0, 1.0)
    soft_seam = soft_seam * soft_seam * (3.0 - 2.0 * soft_seam)

    tl_glow = np.clip(1.0 - (u * 0.65 + v * 0.65), 0.0, 1.0) * 0.015

    base_r, base_g, base_b = 58.0, 82.0, 114.0  # #3A5272 muted slate-blue
    face_r = base_r + checker * 1.1 + tl_glow * 18.0
    face_g = base_g + checker * 1.5 + tl_glow * 22.0
    face_b = base_b + checker * 2.0 + tl_glow * 16.0

    seam_r, seam_g, seam_b = 54.0, 77.0, 108.0
    r = seam_r + (face_r - seam_r) * soft_seam
    g = seam_g + (face_g - seam_g) * soft_seam
    b = seam_b + (face_b - seam_b) * soft_seam

    arr = np.uint8(np.clip(np.stack([r, g, b], axis=-1), 0, 255))
    Image.fromarray(arr).save(RES / "Maple.jpg", quality=94)

    # Calm soft neutral center + gentle deep dusk-slate edge vignette
    vn = 512
    yy, xx = np.mgrid[:vn, :vn] / (vn - 1)
    dx = (xx - 0.5) * 1.15
    dy = (yy - 0.42) * 1.02
    dist = np.sqrt(dx * dx + dy * dy)

    center_glow = np.exp(-((dist / 0.40) ** 2))
    edge_dark = np.clip((dist - 0.34) / 0.56, 0.0, 1.0) ** 1.45

    vig = np.zeros((vn, vn, 4), dtype=np.float32)
    vig[..., 0] = 176.0 * center_glow + 18.0 * edge_dark
    vig[..., 1] = 192.0 * center_glow + 27.0 * edge_dark
    vig[..., 2] = 214.0 * center_glow + 44.0 * edge_dark
    vig[..., 3] = np.clip(center_glow * 0.05 + edge_dark * 0.46, 0.0, 0.52) * 255.0

    TRAY.mkdir(parents=True, exist_ok=True)
    Image.fromarray(np.uint8(np.clip(vig, 0, 255))).save(TRAY / "vignette.png", optimize=True)


def _draw_sparkle(draw: ImageDraw.ImageDraw, cx: float, cy: float, r_long: float, r_short: float) -> None:
    pts = []
    for i in range(8):
        ang = i * pi / 4.0
        rad = r_long if i % 2 == 0 else r_short
        pts.append((cx + rad * cos(ang), cy + rad * sin(ang)))
    draw.polygon(pts, fill=(255, 255, 255, 245))


def make_title_logo() -> None:
    """Arched glossy 3D gold 'Pixel' + sky-cyan 'Hunt' logo with navy extrusion & corner sparkles."""
    font = ImageFont.truetype(str(RES / "LilitaOne-Regular.ttf"), 305)
    canvas_w, canvas_h = 2000, 620
    flat = Image.new("RGBA", (canvas_w, canvas_h), (0, 0, 0, 0))
    draw = ImageDraw.Draw(flat)

    navy = "#0A2A6B"
    mid_blue = "#1854BD"
    px_w = font.getlength("Pixel")
    hunt_w = font.getlength("Hunt")
    total_w = px_w + 8 + hunt_w
    x_pixel = (canvas_w - total_w) * 0.5
    x_hunt = x_pixel + px_w + 8
    y_base = 120

    words = [
        (x_pixel, "Pixel", "#FFC21F", "#FFF58E", "#C66400"),
        (x_hunt, "Hunt", "#20AEFF", "#A2F8FF", "#0A64C4"),
    ]

    # Soft outer sky-blue aura + thick royal-navy 3D extruded bevel
    for dy in range(30, 0, -3):
        for x, word, *_ in words:
            draw.text((x, y_base + dy), word, fill=navy, font=font, stroke_width=24, stroke_fill=navy)
    for x, word, *_ in words:
        draw.text((x, y_base + 4), word, fill=mid_blue, font=font, stroke_width=22, stroke_fill=navy)

    for x, word, face, light, dark in words:
        draw.text((x, y_base + 8), word, fill=dark, font=font, stroke_width=6, stroke_fill=dark)
        draw.text((x, y_base - 3), word, fill=light, font=font, stroke_width=2, stroke_fill=light)
        draw.text((x, y_base), word, fill=face, font=font)

        # Glossy top vertical highlight inside glyph silhouette
        mask = Image.new("L", flat.size, 0)
        ImageDraw.Draw(mask).text((x, y_base), word, font=font, fill=255)
        f_rgb = _hex_rgb(face)
        l_rgb = _hex_rgb(light)
        for y in range(y_base + 10, y_base + 185):
            t = 0.68 * max(0.0, (y_base + 185 - y) / 175.0) ** 1.25
            col = _mix(f_rgb, l_rgb, t)
            draw.bitmap((0, y), mask.crop((0, y, flat.width, y + 1)), fill=col)

    # Apply subtle upward parabolic arch warp like Variant 2
    arr = np.array(flat)
    cx = canvas_w * 0.5
    half_w = total_w * 0.52
    cols = np.arange(canvas_w, dtype=np.float32)
    u = np.clip((cols - cx) / half_w, -1.0, 1.0)
    arch_shift = np.round(44.0 * (1.0 - u * u)).astype(int)  # positive = move center UP

    warped = np.zeros_like(arr)
    for c_idx in range(canvas_w):
        s = int(arch_shift[c_idx])
        if s > 0:
            warped[: canvas_h - s, c_idx] = arr[s:, c_idx]
        else:
            warped[:, c_idx] = arr[:, c_idx]

    arched = Image.fromarray(warped)
    # Soft outer blue glow halo
    alpha = arched.getchannel("A")
    glow = Image.new("RGBA", arched.size, (85, 185, 255, 0))
    glow.putalpha(alpha.filter(ImageFilter.GaussianBlur(14)))
    combined = Image.alpha_composite(glow, arched)

    # Crisp 4-point white sparkles on upper-left of P and upper-right of t
    sp = Image.new("RGBA", combined.size, (255, 255, 255, 0))
    sd = ImageDraw.Draw(sp)
    sp_l_x = round(x_pixel + 48)
    sp_l_y = round(y_base + 22)
    sp_r_x = round(x_hunt + hunt_w - 30)
    sp_r_y = round(y_base + 10)
    for sx, sy, rl in [(sp_l_x, sp_l_y, 34), (sp_r_x, sp_r_y, 32)]:
        sd.ellipse((sx - rl * 0.6, sy - rl * 0.6, sx + rl * 0.6, sy + rl * 0.6), fill=(180, 235, 255, 120))
        _draw_sparkle(sd, sx, sy, rl, rl * 0.22)
    sp = sp.filter(ImageFilter.GaussianBlur(0.8))
    combined = Image.alpha_composite(combined, sp)
    sd2 = ImageDraw.Draw(combined)
    _draw_sparkle(sd2, sp_l_x, sp_l_y, 30, 6.5)
    _draw_sparkle(sd2, sp_r_x, sp_r_y, 28, 6.0)

    bbox = combined.getbbox()
    cropped = combined.crop(bbox)
    w_out = 960
    h_out = round(w_out * cropped.height / cropped.width)
    cropped.resize((w_out, h_out), Image.Resampling.LANCZOS).save(RES / "MenuTitle.png", optimize=True)


def extract_mascot_island(source_path: Path | None = None) -> None:
    """Border flood-fill chroma-key isolated 3D Corgi-on-island onto transparent MenuDiorama.png."""
    if source_path is None:
        source_path = Path(
            r"C:\Users\Developartwo\.gemini\antigravity\brain\c659cf10-2b61-4ede-bd7c-92c678ffb18c\corgi_island_centerpiece_magenta_v2_1796811063108.jpg"
        )
    if not source_path.exists():
        return
    im = Image.open(source_path).convert("RGBA")
    arr = np.array(im, dtype=np.float32)
    h_src, w_src = arr.shape[:2]
    r, g, b = arr[..., 0], arr[..., 1], arr[..., 2]

    corners = np.concatenate([
        arr[:24, :24, :3].reshape(-1, 3),
        arr[:24, -24:, :3].reshape(-1, 3),
        arr[-24:, :24, :3].reshape(-1, 3),
        arr[-24:, -24:, :3].reshape(-1, 3),
    ], axis=0)
    bg_rgb = np.median(corners, axis=0)
    dist_bg = np.sqrt((r - bg_rgb[0]) ** 2 + (g - bg_rgb[1]) ** 2 + (b - bg_rgb[2]) ** 2)
    magenta_score = np.minimum(r, b) - g

    # Flood-fill ONLY exterior background connected to the border so interior pinks (ears/tongue) remain 100% solid!
    bg_candidate = (dist_bg < 105.0) & (magenta_score > 30.0)
    exterior = np.zeros((h_src, w_src), dtype=bool)
    from collections import deque
    q: deque[tuple[int, int]] = deque()
    for y0 in (0, h_src - 1):
        for x0 in range(w_src):
            if bg_candidate[y0, x0] and not exterior[y0, x0]:
                exterior[y0, x0] = True
                q.append((y0, x0))
    for y0 in range(h_src):
        for x0 in (0, w_src - 1):
            if bg_candidate[y0, x0] and not exterior[y0, x0]:
                exterior[y0, x0] = True
                q.append((y0, x0))
    while q:
        cy, cx = q.popleft()
        for ny, nx in ((cy - 1, cx), (cy + 1, cx), (cy, cx - 1), (cy, cx + 1)):
            if 0 <= ny < h_src and 0 <= nx < w_src and not exterior[ny, nx] and bg_candidate[ny, nx]:
                exterior[ny, nx] = True
                q.append((ny, nx))

    alpha = np.where(exterior, 0.0, 1.0).astype(np.float32)
    # Feather only the immediate 2px exterior/interior boundary gently and de-fringe magenta rim spill
    alpha_img = Image.fromarray(np.uint8(alpha * 255.0)).filter(ImageFilter.GaussianBlur(0.8))
    alpha = np.array(alpha_img, dtype=np.float32) / 255.0

    # Dilate exterior mask by 4px to locate rim pixels that may hold magenta reflection
    ext_dilated = np.array(
        Image.fromarray(np.uint8(exterior * 255)).filter(ImageFilter.MaxFilter(9))
    ) > 0
    rim = ext_dilated & (~exterior) & (magenta_score > 16.0)
    if np.any(rim):
        arr[rim, 0] = np.minimum(arr[rim, 0], arr[rim, 1] + 20.0)
        arr[rim, 2] = np.minimum(arr[rim, 2], arr[rim, 1] + 14.0)

    arr[..., 3] = alpha * 255.0

    out = Image.fromarray(np.uint8(np.clip(arr, 0, 255)))
    bbox = out.getbbox()
    if bbox:
        out = out.crop(bbox)

    target_w = 820
    target_h = round(target_w * out.height / out.width)
    resized = out.resize((target_w, target_h), Image.Resampling.LANCZOS)

    pad_w, pad_h = target_w + 80, target_h + 76
    final_im = Image.new("RGBA", (pad_w, pad_h), (0, 0, 0, 0))
    sh = Image.new("RGBA", (pad_w, pad_h), (0, 0, 0, 0))
    sd = ImageDraw.Draw(sh)
    sd.ellipse((68, pad_h - 165, pad_w - 68, pad_h - 14), fill=(5, 22, 68, 165))
    sh = sh.filter(ImageFilter.GaussianBlur(18))
    final_im.alpha_composite(sh)
    final_im.alpha_composite(resized, (40, 14))
    final_im.save(RES / "MenuDiorama.png", optimize=True)


def make_wooden_crates() -> None:
    """Render 192x184 3D beveled wooden colored crates (box00..15.png) matching Variant 2."""
    TRAY.mkdir(parents=True, exist_ok=True)
    palette = re.findall(r'"(#[0-9A-F]{6})"', (ROOT / "Unity3D/Assets/Burrow/BerryPicture.cs").read_text())
    white = (255, 255, 255)
    navy_shadow = (7, 26, 74)
    w, h = 384, 368  # 2x supersampled -> 192x184

    for idx, hex_code in enumerate(palette):
        base = _clamp_crate_rgb(_hex_rgb(hex_code))
        im = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        d = ImageDraw.Draw(im)

        outline = _mix(base, navy_shadow, 0.68)
        lip_dark = _mix(base, (12, 22, 48), 0.48)
        frame_mid = _mix(base, white, 0.08)
        frame_hi = _mix(base, white, 0.56)
        frame_edge = _mix(base, (18, 30, 62), 0.25)
        plank_mid = _mix(base, (10, 20, 46), 0.14)
        plank_groove = _mix(base, (8, 18, 42), 0.42)
        plank_glow = _mix(base, white, 0.20)

        # 1. Soft navy drop shadow under crate
        sh = Image.new("RGBA", (w, h), (0, 0, 0, 0))
        ImageDraw.Draw(sh).rounded_rectangle((18, 30, w - 18, h - 10), radius=34, fill=(6, 22, 68, 145))
        im.alpha_composite(sh.filter(ImageFilter.GaussianBlur(8)))

        # 2. Outer crate silhouette + 3D bottom extrusion skirt
        d.rounded_rectangle((20, 12, w - 20, h - 22), radius=30, fill=outline)
        d.rounded_rectangle((24, 24, w - 24, h - 26), radius=26, fill=lip_dark)
        d.rounded_rectangle((24, 16, w - 24, h - 42), radius=26, fill=frame_mid)

        # 3. Recessed square inner plank panel
        px0, py0, px1, py1 = 68, 66, w - 68, h - 88
        d.rounded_rectangle((px0 - 4, py0 - 4, px1 + 4, py1 + 4), radius=12, fill=frame_edge)
        d.rounded_rectangle((px0, py0, px1, py1), radius=8, fill=plank_mid)

        # Top cast shadow inside recessed inner face
        d.rectangle((px0, py0, px1, py0 + 18), fill=_mix(plank_mid, navy_shadow, 0.34))
        # Soft bright sheen across lower middle of inner planks
        d.ellipse((px0 + 18, py0 + 28, px1 - 18, py1 - 10), fill=plank_glow)
        # Re-tint inner center smoothly toward vivid crate face color
        inner_mask = Image.new("L", (w, h), 0)
        ImageDraw.Draw(inner_mask).rounded_rectangle((px0, py0 + 14, px1, py1 - 4), radius=6, fill=190)
        solid_inner = Image.new("RGBA", (w, h), (*_mix(base, white, 0.12), 255))
        im.paste(solid_inner, (0, 0), inner_mask)

        # 3 crisp vertical wooden plank seams inside recessed face
        d = ImageDraw.Draw(im)
        for gx in (132, 192, 252):
            d.line((gx, py0 + 2, gx, py1 - 2), fill=plank_groove, width=5)
            d.line((gx + 4, py0 + 2, gx + 4, py1 - 2), fill=_mix(base, white, 0.30), width=2)

        # 4. Left & right vertical corner frame posts
        for fx0, fx1 in [(24, 68), (w - 68, w - 24)]:
            d.rounded_rectangle((fx0, 44, fx1, h - 66), radius=8, fill=frame_mid, outline=frame_edge, width=3)
            d.line((fx0 + 5, 52, fx0 + 5, h - 74), fill=_mix(base, white, 0.38), width=4)

        # 5. Top & bottom horizontal crossbeams with corner joint grooves (exact Variant 2 silhouette!)
        # Upper beam (lighter 3D top face + front vertical face)
        d.rounded_rectangle((22, 14, w - 22, 70), radius=20, fill=frame_mid, outline=outline, width=4)
        d.rounded_rectangle((28, 18, w - 28, 38), radius=12, fill=frame_hi)
        d.line((30, 68, w - 30, 68), fill=lip_dark, width=4)
        # Bottom beam
        d.rounded_rectangle((22, h - 92, w - 22, h - 38), radius=18, fill=frame_mid, outline=outline, width=4)
        d.line((32, h - 90, w - 32, h - 90), fill=_mix(base, white, 0.42), width=3)
        d.line((32, h - 42, w - 32, h - 42), fill=lip_dark, width=5)

        # Corner block vertical seams & tiny subtle wood-peg nails on top/bottom beams
        for jx in (66, w - 66):
            for jy0, jy1 in [(18, 68), (h - 90, h - 42)]:
                d.line((jx, jy0, jx, jy1), fill=frame_edge, width=4)
        for nx, ny in [(46, 44), (w - 46, 44), (46, h - 66), (w - 46, h - 66)]:
            d.ellipse((nx - 4, ny - 4, nx + 4, ny + 4), fill=_mix(base, navy_shadow, 0.38))

        # 6. Roomy 3D arched top-front ant tunnel doorway (u in [0.33..0.67], v in [0.766..0.962])
        hx0, hx1 = 126, w - 126  # 126..258 (132px wide centered at 192)
        hy0, hy1 = 14, 86
        d.rounded_rectangle((hx0 - 6, 12, hx1 + 6, hy1 + 6), radius=18, fill=outline)
        d.rounded_rectangle((hx0 - 2, 13, hx1 + 2, hy1 + 3), radius=15, fill=lip_dark)
        # Inner dark tunnel cavity with subtle depth ramp
        d.rounded_rectangle((hx0 + 3, hy0, hx1 - 3, hy1 - 1), radius=12, fill=(12, 18, 34))
        d.rounded_rectangle((hx0 + 8, hy0 + 3, hx1 - 8, hy1 - 6), radius=10, fill=(5, 8, 18))
        # Warm lit 3D wooden threshold sill along bottom of tunnel mouth + side cheek highlights
        d.line((hx0 + 4, hy1 + 3, hx1 - 4, hy1 + 3), fill=frame_hi, width=4)
        d.line((hx0 - 3, 20, hx0 - 3, hy1 - 2), fill=_mix(base, white, 0.34), width=2)
        d.line((hx1 + 3, 20, hx1 + 3, hy1 - 2), fill=_mix(base, white, 0.34), width=2)

        out = im.resize((192, 184), Image.Resampling.LANCZOS)
        out.save(TRAY / f"box{idx:02}.png", optimize=True)


def make_numbers_sheet() -> None:
    """5 rows x 10 cols crisp white arcade digits (0..49) with dark slate outline."""
    TRAY.mkdir(parents=True, exist_ok=True)
    font = ImageFont.truetype(str(RES / "LilitaOne-Regular.ttf"), 56)
    sheet = Image.new("RGBA", (960, 320), (0, 0, 0, 0))
    d = ImageDraw.Draw(sheet)
    for n in range(50):
        x = (n % 10) * 96 + 48
        y = (n // 10) * 64 + 31
        d.text((x, y + 3), str(n), font=font, anchor="mm", fill="#0A1E47", stroke_width=4, stroke_fill="#0A1E47")
        d.text((x, y), str(n), font=font, anchor="mm", fill="#FFFFFF", stroke_width=3, stroke_fill="#122B61")
    sheet.save(TRAY / "numbers.png", optimize=True)


def make_medallions_and_chrome() -> None:
    """High-res gold medallions, pause bars, 2x/1x badges, CTA pill, HUD header plaque, & curved bottom bar."""
    TRAY.mkdir(parents=True, exist_ok=True)
    navy = "#082056"
    gold_hi = "#FFF4A8"
    gold_mid = "#F7BA2B"
    gold_lo = "#9D5A04"
    cream = "#FFFBEB"

    # 1. Metallic Gold & Azure Dome Medallion (224x224)
    s = 448  # 2x supersampled
    yy, xx = np.mgrid[:s, :s]
    cx = cy = s * 0.5
    dist = np.sqrt((xx - cx) ** 2 + (yy - cy) ** 2)
    med = np.zeros((s, s, 4), dtype=np.float32)

    # Drop shadow under medallion
    dy_sh = np.sqrt((xx - cx) ** 2 + (yy - (cy + 16)) ** 2)
    sh_alpha = np.clip(1.0 - (dy_sh - 188.0) / 26.0, 0.0, 1.0) * 0.58
    med[..., 0] = 6.0
    med[..., 1] = 20.0
    med[..., 2] = 64.0
    med[..., 3] = sh_alpha * 255.0

    # Gold outer rim (radius 176..206)
    rim_mask = (dist <= 208.0) & (dist >= 166.0)
    ty = np.clip(yy / s, 0.0, 1.0)
    rim_r = np.where(ty < 0.45, 255.0 - ty * 22.0, 245.0 - (ty - 0.45) * 185.0)
    rim_g = np.where(ty < 0.45, 240.0 - ty * 110.0, 190.0 - (ty - 0.45) * 200.0)
    rim_b = np.where(ty < 0.45, 162.0 - ty * 230.0, 56.0 - (ty - 0.45) * 95.0)

    edge_aa = np.clip((208.0 - dist) / 3.0, 0.0, 1.0)
    # Dark outer hairline stroke + inner groove
    outer_stroke = (dist >= 201.0) & (dist <= 208.0)
    inner_groove = (dist >= 166.0) & (dist <= 173.0)

    # Inner azure 3D spherical dome (radius < 168)
    dome_mask = dist < 168.0
    nx = (xx - (cx - 48.0)) / 168.0
    ny = (yy - (cy - 56.0)) / 168.0
    dome_shine = np.exp(-((nx * nx + ny * ny) / 0.58))
    top_arc = np.exp(-((((dist - 150.0) / 14.0) ** 2))) * np.clip((cy - yy) / 90.0, 0.0, 1.0)
    dome_r = 22.0 + dome_shine * 42.0 + top_arc * 95.0
    dome_g = 94.0 + dome_shine * 72.0 + top_arc * 105.0
    dome_b = 206.0 + dome_shine * 49.0 + top_arc * 45.0

    for idx_mask, rr, gg, bb, aa in [
        (rim_mask, rim_r, rim_g, rim_b, edge_aa * 255.0),
        (outer_stroke, 128.0, 74.0, 6.0, edge_aa * 255.0),
        (inner_groove, 10.0, 34.0, 92.0, 255.0),
        (dome_mask, dome_r, dome_g, dome_b, 255.0),
    ]:
        med[idx_mask, 0] = rr[idx_mask] if isinstance(rr, np.ndarray) else rr
        med[idx_mask, 1] = gg[idx_mask] if isinstance(gg, np.ndarray) else gg
        med[idx_mask, 2] = bb[idx_mask] if isinstance(bb, np.ndarray) else bb
        med[idx_mask, 3] = aa[idx_mask] if isinstance(aa, np.ndarray) else aa

    Image.fromarray(np.uint8(np.clip(med, 0, 255))).resize((224, 224), Image.Resampling.LANCZOS).save(
        TRAY / "medallion.png", optimize=True
    )

    # 2. Golden Pause Bars (128x128)
    pb = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    pd = ImageDraw.Draw(pb)
    for bx0 in (68, 146):
        pd.rounded_rectangle((bx0, 52, bx0 + 42, 212), radius=14, fill=navy)
        pd.rounded_rectangle((bx0, 44, bx0 + 42, 204), radius=14, fill=gold_mid, outline=navy, width=6)
        pd.rounded_rectangle((bx0 + 6, 50, bx0 + 36, 98), radius=9, fill=gold_hi)
    pb.resize((128, 128), Image.Resampling.LANCZOS).save(TRAY / "pause_bars.png", optimize=True)

    # 3. Hint lightbulb (128x128)
    hint = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    hd = ImageDraw.Draw(hint)
    for x1, y1, x2, y2 in [(48, 66, 30, 48), (128, 30, 128, 12), (208, 66, 226, 48), (40, 122, 18, 122), (216, 122, 238, 122)]:
        hd.line((x1, y1, x2, y2), fill=gold_hi, width=12)
    hd.ellipse((64, 46, 192, 174), fill=gold_mid, outline=navy, width=10)
    hd.ellipse((78, 56, 144, 114), fill=cream)
    hd.rounded_rectangle((94, 158, 162, 194), radius=10, fill=cream, outline=navy, width=9)
    hd.rounded_rectangle((100, 190, 156, 216), radius=10, fill=gold_lo, outline=navy, width=9)
    hint.resize((128, 128), Image.Resampling.LANCZOS).save(TRAY / "hint.png", optimize=True)

    # 4. Speed "2x" and "1x" medallions text icons (matching Variant 2!)
    sfont = ImageFont.truetype(str(RES / "LilitaOne-Regular.ttf"), 142)
    for fname, cap, fill_c in [("speed_2x.png", "2x", "#FFF9D6"), ("speed_1x.png", "1x", "#DCEEFF")]:
        sp = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
        sd = ImageDraw.Draw(sp)
        sd.text((128, 134), cap, font=sfont, anchor="mm", fill=navy, stroke_width=16, stroke_fill=navy)
        sd.text((128, 124), cap, font=sfont, anchor="mm", fill=fill_c, stroke_width=6, stroke_fill="#1547A8")
        sp.resize((128, 128), Image.Resampling.LANCZOS).save(TRAY / fname, optimize=True)

    # 5. Album tilted stacked photo cards (both golden gameplay icon and silver menu tab icon)
    for fname, frame_col, sky_col in [
        ("album.png", cream, "#32A8FF"),
        ("tab_album.png", "#D8ECFF", "#4E8FE6"),
    ]:
        al = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
        # Back card tilted left
        back = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
        bd = ImageDraw.Draw(back)
        bd.rounded_rectangle((56, 52, 196, 178), radius=18, fill=frame_col, outline=navy, width=9)
        bd.rounded_rectangle((70, 66, 182, 152), radius=10, fill=sky_col, outline=navy, width=5)
        back = back.rotate(13, resample=Image.Resampling.BICUBIC)
        al.alpha_composite(back, (-10, -8))

        # Front card tilted right
        front = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
        fd = ImageDraw.Draw(front)
        fd.rounded_rectangle((62, 62, 206, 190), radius=18, fill=frame_col, outline=navy, width=10)
        fd.rounded_rectangle((76, 76, 192, 162), radius=10, fill=sky_col, outline=navy, width=5)
        fd.ellipse((150, 86, 176, 112), fill=gold_mid)
        fd.polygon([(80, 158), (116, 108), (144, 138), (160, 120), (188, 158)], fill="#27A856")
        front = front.rotate(-7, resample=Image.Resampling.BICUBIC)
        al.alpha_composite(front, (8, 8))
        al.resize((128, 128), Image.Resampling.LANCZOS).save(TRAY / fname, optimize=True)

    # 6. Gameplay golden circular Restart arrow (128x128)
    rs = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    rd = ImageDraw.Draw(rs)
    rd.arc((44, 48, 212, 216), -50, 255, fill=navy, width=42)
    rd.arc((48, 52, 208, 212), -50, 255, fill=gold_mid, width=26)
    rd.polygon([(140, 32), (206, 58), (160, 108)], fill=gold_hi, outline=navy, width=8)
    rs.resize((128, 128), Image.Resampling.LANCZOS).save(TRAY / "restart.png", optimize=True)

    # 7. Crisp 8-tooth Silver-Blue 3D Cogwheel (tab_gear.png, 128x128)
    gr = Image.new("RGBA", (256, 256), (0, 0, 0, 0))
    gd = ImageDraw.Draw(gr)
    pts = []
    for k in range(32):
        ang = k * 2 * pi / 32.0
        tooth = (k % 4) in (0, 1)
        rad = 102.0 if tooth else 76.0
        pts.append((128 + rad * cos(ang), 130 + rad * sin(ang)))
    gd.polygon([(x, y + 6) for x, y in pts], fill=navy)
    gd.polygon(pts, fill="#CDE3FF", outline="#1B4D9E", width=8)
    gd.ellipse((74, 74, 182, 182), fill="#A3CCFF")
    gd.ellipse((94, 94, 162, 162), fill=(0, 0, 0, 0), outline="#1B4D9E", width=8)
    # Punch true transparent center hole
    garr = np.array(gr)
    gy, gx = np.mgrid[:256, :256]
    hole = np.sqrt((gx - 128) ** 2 + (gy - 128) ** 2) < 30.0
    garr[hole, 3] = 0
    Image.fromarray(garr).resize((128, 128), Image.Resampling.LANCZOS).save(TRAY / "tab_gear.png", optimize=True)

    # 8. Gold 3D Play Triangle for Main Menu bottom center tab (160x160) — plump rounded SDF triangle
    sw = 320
    yy_p, xx_p = np.mgrid[:sw, :sw]
    # Signed distance to triangle vertices A=(72, 52), B=(260, 154), C=(72, 260)
    def sd_tri(px: np.ndarray, py: np.ndarray, ax: float, ay: float, bx: float, by: float, cx_: float, cy_: float) -> np.ndarray:
        def seg_dist(x1: float, y1: float, x2: float, y2: float) -> tuple[np.ndarray, np.ndarray]:
            ex, ey = x2 - x1, y2 - y1
            wx, wy = px - x1, py - y1
            t = np.clip((wx * ex + wy * ey) / (ex * ex + ey * ey), 0.0, 1.0)
            dx, dy = wx - ex * t, wy - ey * t
            d2 = dx * dx + dy * dy
            s_val = ex * wy - ey * wx
            return d2, s_val
        d0, s0 = seg_dist(ax, ay, bx, by)
        d1, s1 = seg_dist(bx, by, cx_, cy_)
        d2, s2 = seg_dist(cx_, cy_, ax, ay)
        d = np.sqrt(np.minimum(np.minimum(d0, d1), d2))
        inside_tri = (s0 >= 0) & (s1 >= 0) & (s2 >= 0)
        return np.where(inside_tri, -d, d)

    sdf_face = sd_tri(xx_p, yy_p, 84.0, 62.0, 248.0, 154.0, 84.0, 248.0) - 24.0
    sdf_extrude = sd_tri(xx_p, yy_p, 84.0, 74.0, 248.0, 166.0, 84.0, 260.0) - 24.0
    sdf_shadow = sd_tri(xx_p, yy_p, 84.0, 86.0, 248.0, 178.0, 84.0, 272.0) - 26.0

    pt_arr = np.zeros((sw, sw, 4), dtype=np.float32)
    # Soft drop shadow
    sh_a = np.clip(1.0 - sdf_shadow / 22.0, 0.0, 1.0) * 0.55
    pt_arr[..., :3] = [6.0, 20.0, 64.0]
    pt_arr[..., 3] = sh_a * 255.0

    # Extruded warm bronze base
    ext_m = sdf_extrude <= 0.0
    ext_aa = np.clip(-sdf_extrude / 2.5, 0.0, 1.0)
    pt_arr[ext_m, 0] = 178.0
    pt_arr[ext_m, 1] = 104.0
    pt_arr[ext_m, 2] = 10.0
    pt_arr[ext_m, 3] = np.maximum(pt_arr[ext_m, 3], ext_aa[ext_m] * 255.0)

    # Smooth gold top face gradient + glossy top bevel gleam
    face_m = sdf_face <= 0.0
    face_aa = np.clip(-sdf_face / 2.5, 0.0, 1.0)
    v_t = np.clip((yy_p - 40.0) / 230.0, 0.0, 1.0)
    edge_hi = np.exp(-((-sdf_face / 9.0) ** 2)) * np.clip((180.0 - yy_p) / 140.0, 0.0, 1.0)
    top_shine = np.clip(1.0 - (yy_p - 40.0) / 115.0, 0.0, 1.0) * 0.45 + edge_hi * 0.45
    fr = np.clip(255.0 - v_t * 20.0 + top_shine * 18.0, 0, 255)
    fg = np.clip(226.0 - v_t * 62.0 + top_shine * 36.0, 0, 255)
    fb = np.clip(62.0 - v_t * 44.0 + top_shine * 125.0, 0, 255)
    pt_arr[face_m, 0] = fr[face_m]
    pt_arr[face_m, 1] = fg[face_m]
    pt_arr[face_m, 2] = fb[face_m]
    pt_arr[face_m, 3] = np.maximum(pt_arr[face_m, 3], face_aa[face_m] * 255.0)

    Image.fromarray(np.uint8(np.clip(pt_arr, 0, 255))).resize((160, 160), Image.Resampling.LANCZOS).save(
        TRAY / "play_triangle.png", optimize=True
    )

    # 9. Plump 3D Casual-Game Lightning Bolt (128x128)
    make_bolt_icon()

    # 10. Gold-Framed Emerald-Green "LEVEL 1 · PLAY" CTA Pill (640x168)
    cw, ch = 1280, 336
    cta = Image.new("RGBA", (cw, ch), (0, 0, 0, 0))
    sh = Image.new("RGBA", (cw, ch), (0, 0, 0, 0))
    ImageDraw.Draw(sh).rounded_rectangle((28, 38, cw - 28, ch - 12), radius=136, fill=(5, 22, 68, 165))
    cta.alpha_composite(sh.filter(ImageFilter.GaussianBlur(12)))
    cd = ImageDraw.Draw(cta)
    # Gold 3D outer bezel
    cd.rounded_rectangle((26, 20, cw - 26, ch - 28), radius=140, fill=navy)
    cd.rounded_rectangle((32, 22, cw - 32, ch - 34), radius=134, fill=gold_lo)
    cd.rounded_rectangle((32, 18, cw - 32, ch - 46), radius=132, fill=gold_mid)
    # Clip top gold highlight cleanly inside outer gold rim
    gold_hi_layer = Image.new("RGBA", (cw, ch), (255, 244, 168, 0))
    gold_band = Image.new("L", (cw, ch), 0)
    ImageDraw.Draw(gold_band).rounded_rectangle((36, 18, cw - 36, ch - 48), radius=130, fill=255)
    g_arr = np.array(gold_band)
    g_arr[112:, :] = 0
    gold_hi_layer.putalpha(Image.fromarray(g_arr))
    cta.alpha_composite(gold_hi_layer)
    cd = ImageDraw.Draw(cta)
    # Emerald-green inner pill with clipped glossy specular band
    cd.rounded_rectangle((54, 42, cw - 54, ch - 60), radius=116, fill="#0D6E1B", outline=navy, width=6)
    cd.rounded_rectangle((58, 44, cw - 58, ch - 70), radius=110, fill="#22BA32")
    green_hi_layer = Image.new("RGBA", (cw, ch), (86, 235, 82, 0))
    green_band = Image.new("L", (cw, ch), 0)
    ImageDraw.Draw(green_band).rounded_rectangle((66, 48, cw - 66, ch - 76), radius=104, fill=255)
    gr_arr = np.array(green_band)
    gr_arr[138:, :] = 0
    green_hi_layer.putalpha(Image.fromarray(gr_arr))
    cta.alpha_composite(green_hi_layer)
    cta.resize((640, 168), Image.Resampling.LANCZOS).save(TRAY / "cta_play.png", optimize=True)

    # 11. Compact Separated 2-Pill Gameplay Header Plaque + Gold Pill (444x144 & 64x36)
    make_hud_plaque()

    # Gold Pill Indicator inside HUD track (64x36)
    gp = Image.new("RGBA", (128, 72), (0, 0, 0, 0))
    gpd = ImageDraw.Draw(gp)
    gpd.rounded_rectangle((6, 12, 122, 66), radius=26, fill=gold_lo, outline=navy, width=4)
    gpd.rounded_rectangle((8, 8, 120, 58), radius=24, fill=gold_mid)
    gpd.rounded_rectangle((16, 13, 112, 32), radius=12, fill=gold_hi)
    gp.resize((64, 36), Image.Resampling.LANCZOS).save(TRAY / "gold_pill.png", optimize=True)

    # 12. Curved Arch Bottom Navigation Bar (900x210)
    bw, bh = 1800, 420
    yy, xx = np.mgrid[:bh, :bw]
    cx_b = bw * 0.5
    u_b = (xx - cx_b) / cx_b
    # Gentle upward arch horizon: center highest at y=36, edges lower at y=98
    arch_y = 36.0 + 62.0 * (u_b * u_b)
    bar = np.zeros((bh, bw, 4), dtype=np.float32)

    inside = yy >= arch_y
    rim_line = (yy >= arch_y) & (yy < arch_y + 10.0)
    center_tab = inside & (xx >= bw / 3.0) & (xx <= 2.0 * bw / 3.0)
    # Depth fade top->bottom inside footer
    v_fade = np.clip((yy - arch_y) / (bh - 50.0), 0.0, 1.0)

    # Outer dark royal-navy wing tabs (#144296 -> #0A2562)
    bar[inside, 0] = 22.0 - v_fade[inside] * 12.0
    bar[inside, 1] = 74.0 - v_fade[inside] * 36.0
    bar[inside, 2] = 166.0 - v_fade[inside] * 68.0
    bar[inside, 3] = 255.0

    # Active center cobalt spotlight (#2878F2 -> #144DB4)
    bar[center_tab, 0] = 44.0 - v_fade[center_tab] * 24.0
    bar[center_tab, 1] = 132.0 - v_fade[center_tab] * 55.0
    bar[center_tab, 2] = 248.0 - v_fade[center_tab] * 66.0

    # Bright sky-blue glowing curved arch top line
    aa_top = np.clip((yy - arch_y + 2.0) / 3.0, 0.0, 1.0)
    bar[..., 3] = np.where(yy >= arch_y - 2.0, aa_top * 255.0, 0.0)
    bar[rim_line, 0] = 110.0
    bar[rim_line, 1] = 192.0
    bar[rim_line, 2] = 255.0

    # Crisp subtle vertical dividers at x = bw/3 and x = 2*bw/3
    for div_x in (round(bw / 3.0), round(2.0 * bw / 3.0)):
        div_mask = (np.abs(xx - div_x) <= 2.0) & (yy >= arch_y + 12.0)
        bar[div_mask, 0] = 90.0
        bar[div_mask, 1] = 165.0
        bar[div_mask, 2] = 255.0

    Image.fromarray(np.uint8(np.clip(bar, 0, 255))).resize((900, 210), Image.Resampling.LANCZOS).save(
        TRAY / "bottom_bar.png", optimize=True
    )


def make_modal_chrome() -> None:
    """Sculpted 3D gold/cobalt modal cabinet, title ribbon, crimson close medallion & white MenuIcons."""
    TRAY.mkdir(parents=True, exist_ok=True)
    navy = "#082056"
    gold_hi = "#FFF4A6"
    gold_mid = "#F5B627"
    gold_lo = "#9D5A04"

    # 1. Modal Cabinet (688x940, rendered at 2x 1376x1880)
    mw, mh = 1376, 1880
    cab = Image.new("RGBA", (mw, mh), (0, 0, 0, 0))
    sh = Image.new("RGBA", (mw, mh), (0, 0, 0, 0))
    ImageDraw.Draw(sh).rounded_rectangle((36, 48, mw - 36, mh - 14), radius=128, fill=(5, 20, 62, 160))
    cab.alpha_composite(sh.filter(ImageFilter.GaussianBlur(18)))
    cd = ImageDraw.Draw(cab)
    # Metallic gold outer bezel
    cd.rounded_rectangle((30, 22, mw - 30, mh - 32), radius=126, fill=navy)
    cd.rounded_rectangle((36, 26, mw - 36, mh - 38), radius=120, fill=gold_lo)
    cd.rounded_rectangle((36, 20, mw - 36, mh - 52), radius=120, fill=gold_mid)
    gold_band = Image.new("RGBA", (mw, mh), (255, 244, 166, 0))
    gb_mask = Image.new("L", (mw, mh), 0)
    ImageDraw.Draw(gb_mask).rounded_rectangle((40, 22, mw - 40, mh - 56), radius=116, fill=255)
    gb_arr = np.array(gb_mask)
    gb_arr[360:, :] = 0
    gold_band.putalpha(Image.fromarray(gb_arr))
    cab.alpha_composite(gold_band)
    cd = ImageDraw.Draw(cab)
    # Royal-cobalt sculpted collar
    cd.rounded_rectangle((58, 42, mw - 58, mh - 74), radius=102, fill="#0D3688", outline=navy, width=6)
    cd.rounded_rectangle((62, 46, mw - 62, mh - 86), radius=98, fill="#2A7EF5")
    cd.rounded_rectangle((68, 56, mw - 68, mh - 86), radius=92, fill="#1650BC")
    # Recessed cool sky-ice inner board (#E9F2FF) with top inner drop shadow
    cd.rounded_rectangle((90, 74, mw - 90, mh - 106), radius=74, fill="#C5DCF9", outline="#0B2E78", width=6)
    cd.rounded_rectangle((94, 84, mw - 94, mh - 110), radius=70, fill="#EAF2FF")
    cab.resize((688, 940), Image.Resampling.LANCZOS).save(TRAY / "modal_cabinet.png", optimize=True)

    # 2. Modal Header Ribbon Plaque (500x124, rendered at 2x 1000x248)
    rw, rh = 1000, 248
    rib = Image.new("RGBA", (rw, rh), (0, 0, 0, 0))
    sh_r = Image.new("RGBA", (rw, rh), (0, 0, 0, 0))
    ImageDraw.Draw(sh_r).rounded_rectangle((30, 34, rw - 30, rh - 14), radius=72, fill=(5, 20, 62, 165))
    rib.alpha_composite(sh_r.filter(ImageFilter.GaussianBlur(12)))
    rd = ImageDraw.Draw(rib)
    rd.rounded_rectangle((26, 18, rw - 26, rh - 24), radius=74, fill=navy)
    rd.rounded_rectangle((32, 22, rw - 32, rh - 30), radius=68, fill=gold_lo)
    rd.rounded_rectangle((32, 16, rw - 32, rh - 40), radius=68, fill=gold_mid)
    rb_hi = Image.new("RGBA", (rw, rh), (255, 244, 166, 0))
    rb_mask = Image.new("L", (rw, rh), 0)
    ImageDraw.Draw(rb_mask).rounded_rectangle((36, 18, rw - 36, rh - 44), radius=64, fill=255)
    rb_arr = np.array(rb_mask)
    rb_arr[92:, :] = 0
    rb_hi.putalpha(Image.fromarray(rb_arr))
    rib.alpha_composite(rb_hi)
    rd = ImageDraw.Draw(rib)
    # Royal-blue inner plaque with specular top highlight
    rd.rounded_rectangle((50, 36, rw - 50, rh - 52), radius=54, fill="#0D3688", outline=navy, width=6)
    rd.rounded_rectangle((54, 40, rw - 54, rh - 60), radius=50, fill="#1E66DB")
    bl_hi = Image.new("RGBA", (rw, rh), (84, 174, 255, 0))
    bl_mask = Image.new("L", (rw, rh), 0)
    ImageDraw.Draw(bl_mask).rounded_rectangle((58, 42, rw - 58, rh - 64), radius=46, fill=255)
    bl_arr = np.array(bl_mask)
    bl_arr[106:, :] = 0
    bl_hi.putalpha(Image.fromarray(bl_arr))
    rib.alpha_composite(bl_hi)
    rib.resize((500, 124), Image.Resampling.LANCZOS).save(TRAY / "modal_ribbon.png", optimize=True)

    # 3. Circular Gold-Rimmed Crimson Close (X) Medallion (128x128, rendered at 2x 256x256)
    cs = 256
    cl = Image.new("RGBA", (cs, cs), (0, 0, 0, 0))
    sh_c = Image.new("RGBA", (cs, cs), (0, 0, 0, 0))
    ImageDraw.Draw(sh_c).ellipse((18, 26, cs - 18, cs - 10), fill=(5, 20, 62, 160))
    cl.alpha_composite(sh_c.filter(ImageFilter.GaussianBlur(8)))
    cld = ImageDraw.Draw(cl)
    cld.ellipse((14, 10, cs - 14, cs - 18), fill=navy)
    cld.ellipse((18, 16, cs - 18, cs - 20), fill=gold_lo)
    cld.ellipse((18, 12, cs - 18, cs - 26), fill=gold_mid)
    # Glossy crimson red inner dome
    cld.ellipse((32, 26, cs - 32, cs - 38), fill="#8B0E1D", outline=navy, width=5)
    cld.ellipse((36, 28, cs - 36, cs - 42), fill="#DF2438")
    cld.ellipse((50, 34, cs - 50, 108), fill="#FF6E7D")
    # Crisp white X with navy/crimson shadow
    for dy_x, xcol in [(5, "#720A16"), (0, "#FFFFFF")]:
        cld.line((86, 82 + dy_x, cs - 86, cs - 92 + dy_x), fill=xcol, width=22)
        cld.line((cs - 86, 82 + dy_x, 86, cs - 92 + dy_x), fill=xcol, width=22)
    # Rounded end caps on X strokes
    for ex, ey in [(86, 82), (cs - 86, cs - 92), (cs - 86, 82), (86, cs - 92)]:
        cld.ellipse((ex - 10, ey - 10, ex + 10, ey + 10), fill="#FFFFFF")
    cl.resize((128, 128), Image.Resampling.LANCZOS).save(TRAY / "close_btn.png", optimize=True)

    # 4. Crisp Pure-White MenuIcons.png (700x100) so UI tints cleanly with zero brown artifacts
    icons = Image.new("RGBA", (700, 100), (255, 255, 255, 0))
    wh = "#FFFFFF"
    for n in range(7):
        tile = Image.new("RGBA", (400, 400), (255, 255, 255, 0))
        d = ImageDraw.Draw(tile)
        def poly(points):
            d.polygon([(4 * x, 4 * y) for x, y in points], fill=wh)
        def oval(x, y, r, col=wh):
            d.ellipse(((x - r) * 4, (y - r) * 4, (x + r) * 4, (y + r) * 4), fill=col)
        def rect(x, y, w, h, r, col=wh):
            d.rounded_rectangle((4 * x, 4 * y, 4 * (x + w), 4 * (y + h)), radius=4 * r, fill=col)
        if n == 0:  # Play triangle
            poly([(22, 10), (88, 50), (22, 90)])
        elif n == 1:  # Album frame
            rect(10, 14, 80, 72, 12, wh)
            rect(20, 24, 60, 48, 6, (255, 255, 255, 0))
            poly([(24, 68), (40, 45), (55, 60), (65, 50), (76, 68)])
        elif n == 2:  # Settings gear
            for i in range(8):
                a = i * pi / 4
                poly([(50 + x * cos(a) - y * sin(a), 50 + x * sin(a) + y * cos(a)) for x, y in [(26, -11), (45, -8), (45, 8), (26, 11)]])
            oval(50, 50, 35, wh)
            oval(50, 50, 16, (255, 255, 255, 0))
        elif n == 3:  # Restart circular arrow
            d.arc((48, 48, 352, 352), -110, 170, fill=wh, width=54)
            poly([(14, 12), (56, 44), (10, 56)])
        elif n == 4:  # Home house
            poly([(4, 48), (50, 8), (96, 48), (82, 48), (82, 88), (58, 88), (58, 58), (42, 58), (42, 88), (18, 88), (18, 48)])
        elif n == 5:  # Back arrow
            poly([(8, 50), (46, 12), (56, 22), (34, 43), (90, 43), (90, 57), (34, 57), (56, 78), (46, 88)])
        elif n == 6:  # Crisp rounded checkmark
            d.line([(52, 212), (156, 312), (348, 92)], fill=wh, width=58, joint="curve")
            for cx_, cy_ in [(52, 212), (156, 312), (348, 92)]:
                d.ellipse((cx_ - 29, cy_ - 29, cx_ + 29, cy_ + 29), fill=wh)
        icons.paste(tile.resize((100, 100), Image.Resampling.LANCZOS), (100 * n, 0))
    icons.save(RES / "MenuIcons.png", optimize=True)


def make_bolt_icon() -> None:
    """Plump rounded 3D casual-game golden lightning bolt (384x384 SDF -> 128x128)."""
    sw = 384
    yy, xx = np.mgrid[:sw, :sw]

    def sd_poly(px: np.ndarray, py: np.ndarray, verts: list[tuple[float, float]]) -> np.ndarray:
        n = len(verts)
        d2 = np.full(px.shape, 1e12, dtype=np.float32)
        inside = np.zeros(px.shape, dtype=bool)
        for i in range(n):
            x1, y1 = verts[i]
            x2, y2 = verts[(i + 1) % n]
            ex, ey = x2 - x1, y2 - y1
            wx, wy = px - x1, py - y1
            denom = ex * ex + ey * ey
            t = np.clip((wx * ex + wy * ey) / denom, 0.0, 1.0)
            dx, dy = wx - ex * t, wy - ey * t
            d2 = np.minimum(d2, dx * dx + dy * dy)
            cond = ((y1 > py) != (y2 > py)) & (px < (x2 - x1) * (py - y1) / (y2 - y1 + 1e-12) + x1)
            inside ^= cond
        d = np.sqrt(d2)
        return np.where(inside, -d, d)

    verts = [(226.0, 46.0), (92.0, 196.0), (176.0, 196.0), (154.0, 326.0), (292.0, 180.0), (208.0, 180.0)]
    sdf_face = sd_poly(xx, yy, verts) - 14.0
    sdf_extrude = sd_poly(xx, yy - 13.0, verts) - 14.0
    sdf_body = np.minimum(sdf_face, sdf_extrude)
    sdf_border = sdf_body - 10.5
    sdf_shadow = sd_poly(xx, yy - 21.0, verts) - 16.0

    arr = np.zeros((sw, sw, 4), dtype=np.float32)
    sh_a = np.clip(1.0 - sdf_shadow / 16.0, 0.0, 1.0) * 0.42
    arr[..., 0] = 5.0
    arr[..., 1] = 16.0
    arr[..., 2] = 44.0
    arr[..., 3] = sh_a * 255.0

    # Smooth dark-navy outer contour (#071A42)
    bm = sdf_border <= 0.0
    baa = np.clip(-sdf_border / 2.2, 0.0, 1.0)
    b_blend = baa[bm]
    arr[bm, 0] = arr[bm, 0] * (1.0 - b_blend) + 7.0 * b_blend
    arr[bm, 1] = arr[bm, 1] * (1.0 - b_blend) + 26.0 * b_blend
    arr[bm, 2] = arr[bm, 2] * (1.0 - b_blend) + 66.0 * b_blend
    arr[bm, 3] = np.maximum(arr[bm, 3], baa[bm] * 255.0)

    # Warm 3D amber-orange downward extrusion
    em = sdf_extrude <= 0.0
    eaa = np.clip(-sdf_extrude / 2.2, 0.0, 1.0)
    vt_e = np.clip((yy - 40.0) / 300.0, 0.0, 1.0)
    er = 214.0 + (176.0 - 214.0) * vt_e
    eg = 104.0 + (78.0 - 104.0) * vt_e
    eb = 6.0 + (4.0 - 6.0) * vt_e
    e_blend = eaa[em]
    arr[em, 0] = arr[em, 0] * (1.0 - e_blend) + er[em] * e_blend
    arr[em, 1] = arr[em, 1] * (1.0 - e_blend) + eg[em] * e_blend
    arr[em, 2] = arr[em, 2] * (1.0 - e_blend) + eb[em] * e_blend
    arr[em, 3] = np.maximum(arr[em, 3], eaa[em] * 255.0)

    # Glossy golden top face gradient + top-left inner bevel gleam
    fm = sdf_face <= 0.0
    faa = np.clip(-sdf_face / 2.2, 0.0, 1.0)
    vt = np.clip((yy - 32.0) / 308.0, 0.0, 1.0)
    # Piecewise lemon-gold -> vibrant gold -> juicy amber-gold
    mid = np.clip(vt / 0.52, 0.0, 1.0)
    low = np.clip((vt - 0.52) / 0.48, 0.0, 1.0)
    fr = np.where(vt <= 0.52, 255.0, 255.0)
    fg = np.where(vt <= 0.52, 245.0 + (200.0 - 245.0) * mid, 200.0 + (148.0 - 200.0) * low)
    fb = np.where(vt <= 0.52, 108.0 + (24.0 - 108.0) * mid, 24.0 + (12.0 - 24.0) * low)

    gy, gx = np.gradient(sdf_face)
    norm = np.sqrt(gx * gx + gy * gy) + 1e-6
    nx, ny = gx / norm, gy / norm
    rim = np.exp(-(((-sdf_face - 6.5) / 5.5) ** 2)) * np.clip(-(0.62 * nx + 0.78 * ny), 0.0, 1.0)
    sheen = 0.26 * np.clip(1.0 - (yy - 36.0) / 145.0, 0.0, 1.0)
    spec = np.clip(0.72 * rim + sheen, 0.0, 0.85)
    fr = fr + (255.0 - fr) * spec
    fg = fg + (253.0 - fg) * spec
    fb = fb + (224.0 - fb) * spec

    f_blend = faa[fm]
    arr[fm, 0] = arr[fm, 0] * (1.0 - f_blend) + fr[fm] * f_blend
    arr[fm, 1] = arr[fm, 1] * (1.0 - f_blend) + fg[fm] * f_blend
    arr[fm, 2] = arr[fm, 2] * (1.0 - f_blend) + fb[fm] * f_blend
    arr[fm, 3] = np.maximum(arr[fm, 3], faa[fm] * 255.0)

    TRAY.mkdir(parents=True, exist_ok=True)
    Image.fromarray(np.uint8(np.clip(arr, 0, 255))).resize((128, 128), Image.Resampling.LANCZOS).save(
        TRAY / "bolt.png", optimize=True
    )


def make_hud_plaque() -> None:
    """Compact separated 2-pill metallic-gold & slate-cobalt HUD plaque (888x288 -> 444x144)."""
    TRAY.mkdir(parents=True, exist_ok=True)
    hw, hh = 888, 288
    hud = Image.new("RGBA", (hw, hh), (0, 0, 0, 0))

    # 1. Top Separated Level Pill (y in [6..108] -> logical [1..18])
    sh_top = Image.new("RGBA", (hw, hh), (0, 0, 0, 0))
    ImageDraw.Draw(sh_top).rounded_rectangle((220, 11, 668, 112), radius=50, fill=(5, 16, 44, 95))
    hud.alpha_composite(sh_top.filter(ImageFilter.GaussianBlur(3.5)))

    d = ImageDraw.Draw(hud)
    d.rounded_rectangle((216, 6, 672, 108), radius=51, fill="#071A42")
    d.rounded_rectangle((221, 11, 667, 103), radius=46, fill="#9E5B06")
    d.rounded_rectangle((221, 10, 667, 100), radius=45, fill="#F5BA28")

    top_hi = Image.new("RGBA", (hw, hh), (255, 243, 161, 220))
    top_mask = Image.new("L", (hw, hh), 0)
    ImageDraw.Draw(top_mask).rounded_rectangle((225, 12, 663, 96), radius=42, fill=255)
    tm_arr = np.array(top_mask)
    tm_arr[42:, :] = 0
    top_hi.putalpha(Image.fromarray(tm_arr))
    hud.alpha_composite(top_hi)

    d = ImageDraw.Draw(hud)
    d.rounded_rectangle((229, 18, 659, 93), radius=37, fill="#081E4B")
    d.rounded_rectangle((232, 20, 656, 91), radius=35, fill="#19499B")

    blue_hi = Image.new("RGBA", (hw, hh), (45, 108, 216, 215))
    blue_mask = Image.new("L", (hw, hh), 0)
    ImageDraw.Draw(blue_mask).rounded_rectangle((236, 22, 652, 87), radius=32, fill=255)
    bm_arr = np.array(blue_mask)
    bm_arr[52:, :] = 0
    blue_hi.putalpha(Image.fromarray(bm_arr))
    hud.alpha_composite(blue_hi)

    # Clean 24px (4.0 logical pt) transparent gap between y=108 and y=132!

    # 2. Lower Separated Progress Housing (y in [132..270] -> logical [22..45])
    sh_low = Image.new("RGBA", (hw, hh), (0, 0, 0, 0))
    ImageDraw.Draw(sh_low).rounded_rectangle((18, 142, 870, 278), radius=68, fill=(6, 18, 46, 140))
    hud.alpha_composite(sh_low.filter(ImageFilter.GaussianBlur(6)))

    d = ImageDraw.Draw(hud)
    d.rounded_rectangle((14, 132, 874, 270), radius=69, fill="#071A42")
    d.rounded_rectangle((20, 138, 868, 264), radius=63, fill="#9E5B06")
    d.rounded_rectangle((20, 136, 868, 260), radius=62, fill="#F5BA28")

    low_hi = Image.new("RGBA", (hw, hh), (255, 243, 161, 220))
    low_mask = Image.new("L", (hw, hh), 0)
    ImageDraw.Draw(low_mask).rounded_rectangle((24, 138, 864, 256), radius=59, fill=255)
    lm_arr = np.array(low_mask)
    lm_arr[176:, :] = 0
    low_hi.putalpha(Image.fromarray(lm_arr))
    hud.alpha_composite(low_hi)

    d = ImageDraw.Draw(hud)
    d.rounded_rectangle((29, 145, 859, 253), radius=54, fill="#081E4B")
    d.rounded_rectangle((32, 148, 856, 250), radius=51, fill="#4876B8")
    d.rounded_rectangle((32, 151, 856, 250), radius=49, fill="#244B86")
    d.rounded_rectangle((38, 152, 850, 247), radius=47, fill="#05122E")
    d.rounded_rectangle((42, 156, 846, 246), radius=45, fill="#0A1F4A")

    hud.resize((444, 144), Image.Resampling.LANCZOS).save(TRAY / "hud_plaque.png", optimize=True)


def main() -> None:
    make_cobalt_backdrop()
    make_title_logo()
    extract_mascot_island()
    make_wooden_crates()
    make_numbers_sheet()
    make_medallions_and_chrome()
    make_modal_chrome()
    print("Generated Variant-2 Cobalt UI textures & 3D wooden crates in", RES)


if __name__ == "__main__":
    main()
