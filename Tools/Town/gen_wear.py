"""Wear for the lived-in houses, drawn here (no generator): python Tools/Town/gen_wear.py

    asbestos.png     cement-asbestos shingle siding, rows of wavy-edged sheets (greyscale; the palette tints it)
    lattice.png      the diagonal lattice skirting under a porch
    wear_base.png    grime splashed up the foot of a wall, see-through above (repeats along the wall)
    wear_streak.png  a dirty run-off streak under a window sill
    moss_1/2.png     moss and lichen patches for low on a roof
into Assets/Town/Resources/TownTextures. Deterministic.
"""
from pathlib import Path
import numpy as np
from PIL import Image, ImageFilter

OUT = Path(__file__).resolve().parents[2] / "Assets" / "Town" / "Resources" / "TownTextures"
rng = np.random.default_rng(1108)
S = 256


def noise(s, cells, octaves=4, seed=0):
    r = np.random.default_rng(seed); out = np.zeros((s, s)); amp = 1.0; tot = 0
    for o in range(octaves):
        c = cells * 2 ** o; g = r.normal(0, 1, (c, c))
        im = Image.fromarray(((g - g.min()) / (np.ptp(g) + 1e-9) * 255).astype(np.uint8)).resize((s, s), Image.BICUBIC)
        out += (np.asarray(im, np.float32) / 255 - 0.5) * amp; tot += amp; amp *= 0.5
    return out / tot


def save(a, name):
    a = np.clip(a, 0, 1)
    mode = "RGBA" if a.shape[-1] == 4 else "RGB"
    Image.fromarray((a * 255).astype(np.uint8), mode).save(OUT / name); print("wrote", name)


# asbestos shingles: 30 cm courses, 60 cm sheets, a wavy bottom edge, a faint dimple texture, a few broken corners
y, x = np.mgrid[0:S, 0:S]
row = y // 64; xs = (x + (row % 2) * 64) % S; v = 0.86 + noise(S, 8, 4, 1) * 0.10
edge = (y % 64) > 64 - 4 - 2 * np.sin(xs / 128 * np.pi * 6)
v = v + (np.random.default_rng(5).normal(0, 0.03, (8, 4))[np.clip(row, 0, 7)[..., None] * 0 + row, np.clip(xs // 64, 0, 3)] if False else 0)
sheet = np.random.default_rng(5).normal(0, 0.035, (S // 64 + 1, 5))
v = v + sheet[row, (xs // 128 + row) % 5]
v = np.where(edge, v * 0.8, v); v = np.where(xs % 128 < 2, v * 0.86, v)
v += ((x * 7 + y * 13) % 5 == 0) * -0.02
for _ in range(5):
    cx, cy = rng.integers(0, S, 2); m = (np.abs(x - cx) + np.abs(y - cy)) < rng.integers(6, 14); v = np.where(m, v * 0.78, v)
save(np.repeat(v[..., None], 3, -1), "asbestos.png")

# lattice
d1 = ((x + y) % 32) < 5; d2 = ((x - y) % 32) < 5
v = np.where(d1 | d2, 0.9 + noise(S, 8, 3, 2) * 0.1, 0.18)
save(np.repeat(v[..., None], 3, -1), "lattice.png")

# grime at the foot of a wall: dense at the bottom, ragged top, splashes, a few streaks
t = y / S                                                      # 1 at the bottom row of the picture, where v = 0 meets the ground
n = noise(S, 6, 5, 3); top = 0.55 + n * 0.5
a = np.clip((t - (1 - top)) / 0.35, 0, 1) ** 1.6 * 0.85
spl = noise(S, 32, 3, 4) > 0.28; a = np.maximum(a, spl * np.clip(t * 1.6 - 0.5, 0, 1) * 0.5)
for _ in range(10):
    cx = rng.integers(0, S); w = rng.integers(2, 6); ln = rng.integers(40, 150)
    m = (np.abs(x - cx) < w) & (t > 1 - (S - ln) / S * 0 - ln / S) ; a = np.maximum(a, m * 0.25 * t)
a = np.asarray(Image.fromarray((a * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.2)), np.float32) / 255
col = np.stack([0.17 + n * 0.05, 0.15 + n * 0.04, 0.12 + n * 0.03], -1)
save(np.concatenate([col, a[..., None]], -1), "wear_base.png")

# a streak under a sill: strongest at the top, narrowing and fading down
cx = S / 2 + noise(S, 3, 2, 5)[:, :1] * 60
w = 0.42 * S * (0.35 + 0.65 * (y / S)) ** 0.5
a = np.clip(1 - np.abs(x - cx) / w, 0, 1) ** 0.7 * (y / S) ** 1.5 * 0.55
a *= 0.75 + 0.5 * (noise(S, 16, 3, 6) + 0.5)
for _ in range(7):
    c = rng.integers(S // 4, 3 * S // 4); a = np.maximum(a, ((np.abs(x - c) < 2) * (y / S) ** 2 * 0.45))
a = np.asarray(Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.5)), np.float32) / 255
a = a[::-1]                                                     # v runs up: strongest just under the sill
col = np.ones((S, S, 3)) * np.array([0.24, 0.2, 0.15])
save(np.concatenate([col, a[..., None]], -1), "wear_streak.png")

# moss: soft-edged blotches of dark olive with lighter lichen flecks
for i in (1, 2):
    r2 = ((x - S / 2) / (S / 2)) ** 2 + ((y - S / 2) / (S / 2)) ** 2
    n = noise(S, 5, 5, 10 + i); a = np.clip((0.75 - r2 + n * 0.9) / 0.35, 0, 1) * 0.85
    fl = noise(S, 48, 2, 20 + i) > 0.3
    col = np.where(fl[..., None], [0.42, 0.44, 0.30], [0.20 + 0.04 * i, 0.25, 0.13]) * (0.85 + n[..., None] * 0.3)
    a = np.where((y < 6) | (y > S - 6) | (x < 6) | (x > S - 6), 0, a)
    save(np.concatenate([col, a[..., None]], -1), f"moss_{i}.png")

# rust run-off: the same streak, rust-brown and stronger, for tin sheds, steel lintels and fixings
rng_r = np.random.default_rng(2207)
cx = S / 2 + noise(S, 3, 2, 31)[:, :1] * 70
w = 0.38 * S * (0.3 + 0.7 * (y / S)) ** 0.5
a = np.clip(1 - np.abs(x - cx) / w, 0, 1) ** 0.6 * (y / S) ** 1.2 * 0.8
a *= 0.7 + 0.6 * (noise(S, 20, 3, 32) + 0.5)
for _ in range(9):
    c = rng_r.integers(S // 5, 4 * S // 5); a = np.maximum(a, ((np.abs(x - c) < 2) * (y / S) ** 1.6 * 0.6))
a = np.asarray(Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.2)), np.float32) / 255
a = a[::-1]
tone = 0.85 + 0.3 * (noise(S, 12, 3, 33) + 0.5)[..., None]
col = np.clip(np.ones((S, S, 3)) * np.array([0.42, 0.2, 0.09]) * tone, 0, 1)
save(np.concatenate([col, a[..., None]], -1), "wear_rust.png")
