"""Repaints for the yard vehicles (shortfall evaluations Q and R), on Assets/Town/Props textures:
    python vehicle_paint.py
- forklift.png: the mottled generated colour flattened to two paints, plain faded yellow and black, by hue.
- car_blocks.png: car_1's paint gone to rust and chalk, for the car on blocks.
- school_bus.png (+ school_bus.fbx copied from bus.fbx): the town bus's white turned school-bus yellow, its green
  stripe and skirt black.
"""
import shutil
from pathlib import Path
import numpy as np
from PIL import Image, ImageFilter
A = Path(__file__).resolve().parents[2].parent / "Assets" / "Town" / "Props"


def hsv(px):
    mx, mn = px.max(-1), px.min(-1)
    s = np.where(mx > 1e-3, (mx - mn) / np.maximum(mx, 1e-3), 0)
    r, g, b = px[..., 0], px[..., 1], px[..., 2]
    h = np.zeros_like(mx)
    d = np.maximum(mx - mn, 1e-5)
    h = np.where(mx == r, ((g - b) / d) % 6, h); h = np.where(mx == g, (b - r) / d + 2, h); h = np.where(mx == b, (r - g) / d + 4, h)
    return h * 60, s, mx


def forklift():
    im = Image.open(A / "forklift.png").convert("RGB")
    px = np.asarray(im, dtype=np.float32) / 255
    h, s, v = hsv(px)
    yellow = v > 0.1                                   # all of it but the tyres and the black of the seat: plain yellow
    m = Image.fromarray((yellow * 255).astype(np.uint8)).filter(ImageFilter.MedianFilter(7))
    yellow = np.asarray(m) > 127
    out = np.where(yellow[..., None], np.array([0.72, 0.58, 0.18]) * (0.85 + 0.15 * v[..., None]), np.array([0.13, 0.13, 0.13]) + 0.12 * v[..., None])
    Image.fromarray((out.clip(0, 1) * 255).astype(np.uint8)).save(A / "forklift.png")


def car_blocks():
    im = Image.open(A / "car_1.png").convert("RGB")
    px = np.asarray(im, dtype=np.float32) / 255
    h, s, v = hsv(px)
    paint = s > 0.18
    rng = np.random.default_rng(7)
    noise = np.asarray(Image.fromarray((rng.random((64, 64)) * 255).astype(np.uint8)).resize(im.size, Image.BILINEAR), dtype=np.float32) / 255
    rust = np.array([0.42, 0.26, 0.17]); chalk = np.array([0.52, 0.54, 0.56])
    faded = px * 0.55 + chalk * 0.45
    # Round 3 (evaluation T: camouflage blobs): one plain rust colour, only a little darker and lighter in fine grain.
    fine = np.asarray(Image.fromarray((rng.random((256, 256)) * 255).astype(np.uint8)).resize(im.size, Image.BILINEAR), dtype=np.float32) / 255
    out = np.where(paint[..., None], rust * (0.82 + 0.16 * fine[..., None] + 0.08 * noise[..., None]), px * 0.7)
    Image.fromarray((out.clip(0, 1) * 255).astype(np.uint8)).save(A / "car_blocks.png")


def school_bus():
    shutil.copy2(A / "bus.fbx", A / "school_bus.fbx")
    im = Image.open(A / "bus.png").convert("RGB")
    px = np.asarray(im, dtype=np.float32) / 255
    h, s, v = hsv(px)
    white = (s < 0.18) & (v > 0.55)
    green = (h > 80) & (h < 200) & (s > 0.15)
    yellow = np.array([0.86, 0.62, 0.12]) * (0.75 + 0.3 * v[..., None])
    out = np.where(white[..., None], yellow, np.where(green[..., None], np.array([0.08, 0.08, 0.08]) + 0.1 * v[..., None], px))
    Image.fromarray((out.clip(0, 1) * 255).astype(np.uint8)).save(A / "school_bus.png")


PAINTS = {"maroon": (0.40, 0.10, 0.11), "tan": (0.62, 0.53, 0.38), "green": (0.16, 0.30, 0.20), "silver": (0.60, 0.61, 0.62),
          "white": (0.80, 0.79, 0.76), "brown": (0.33, 0.22, 0.14), "navy": (0.12, 0.16, 0.32), "red": (0.58, 0.14, 0.10), "gold": (0.60, 0.48, 0.22)}


def car_paints():
    """Two more paints for each street car (evaluations Q, S and T: the same blue sedan twice in one frame): the paint,
    found as the body's most common colour, set to another era colour at its own light and shade; glass, chrome, tyres
    and trim are kept. Writes car_N_p1.png and car_N_p2.png; TownPropImport makes car_(N+10) and car_(N+20) of them."""
    rng = np.random.default_rng(5)
    for n in range(1, 7):
        im = Image.open(A / ("car_%d.png" % n)).convert("RGB")
        px = np.asarray(im, dtype=np.float32) / 255
        h, s, v = hsv(px)
        # The paint: the hue bin most of the saturated texels fall in, or (a white or grey car) the light neutral texels.
        sat = (s > 0.2) & (v > 0.12)
        if sat.mean() > 0.12:
            hist, edges = np.histogram(h[sat], bins=18, range=(0, 360))
            k = hist.argmax(); lo_, hi_ = edges[max(0, k - 1)], edges[min(18, k + 2)]
            paint = sat & (h >= lo_) & (h <= hi_)
        else:
            paint = (s < 0.15) & (v > 0.45)
        m = Image.fromarray((paint * 255).astype(np.uint8)).filter(ImageFilter.MedianFilter(5))
        paint = np.asarray(m) > 127
        ref = np.median(v[paint]) if paint.any() else 0.5
        names = [c for c in PAINTS]
        rng.shuffle(names)
        for k, cname in enumerate(names[:2], 1):
            col = np.array(PAINTS[cname])
            shade = (v / max(ref, 0.05))[..., None].clip(0.35, 1.5)
            out = np.where(paint[..., None], (col * shade).clip(0, 1), px)
            Image.fromarray((out * 255).astype(np.uint8)).save(A / ("car_%d_p%d.png" % (n, k)))
            print("car_%d paint %d: %s (%d%% of the texture)" % (n, k, cname, paint.mean() * 100))

import sys
for job in (sys.argv[1:] or ["forklift", "car_blocks", "school_bus"]): globals()[job]()
print("repainted forklift, car_blocks, school_bus")
