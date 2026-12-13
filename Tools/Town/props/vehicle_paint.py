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
    out = np.where(paint[..., None], np.where((noise > 0.55)[..., None], rust * (0.7 + 0.5 * noise[..., None]), faded), px * 0.8)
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


import sys
for job in (sys.argv[1:] or ["forklift", "car_blocks", "school_bus"]): globals()[job]()
print("repainted forklift, car_blocks, school_bus")
