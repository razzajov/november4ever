"""Height and normal maps for the town's floors, walls, roads and pavement, so the Town/Surface shader can sink
the mortar, the sidewalk joints and the gaps between boards behind the face of the surface.

    python Tools/Town/gen_depth.py      # writes Assets/Town/Resources/TownTextures/Depth/<tile>_h.png and _n.png

Drawn tiles (brick, block, siding, shingle, slab, planks, lino, ceiling, corrugated) get their relief from the same
layout gen_tiles.py draws, so every joint lines up with the colour picture. Photographed tiles (ashlar, asbestos,
gravel, dirt) and the plain ones (asphalt, stucco) take it from their own picture: darker fine detail sits lower.

Height is 0 at the bottom of a joint and 1 at the face. RELIEF gives each tile its depth in metres and the tile's
size in metres, which set the normal map's strength; TownPalette reads the same depths (keep them in step).
Normal maps are tangent space, green up (OpenGL), as Unity expects.
"""
import os, sys
from pathlib import Path
import numpy as np
from PIL import Image

sys.path.insert(0, str(Path(__file__).resolve().parent))
import gen_tiles as gt  # noqa: E402

ROOT = Path(__file__).resolve().parents[2]
TEX = ROOT / "Assets" / "Town" / "Resources" / "TownTextures"
OUT = Path(os.environ.get("NF_TOWN_DEPTH_OUT") or TEX / "Depth")
S = gt.S

# tile: (relief depth in metres, tile size in metres). Mirrors TownPalette.Relief.
RELIEF = {
    "brick": (0.012, 2.4),
    "block": (0.010, 1.6),
    "ashlar": (0.014, 2.4),
    "siding": (0.018, 1.8),
    "asbestos": (0.008, 1.2),
    "shingle": (0.012, 1.6),
    "asphalt": (0.005, 4.0),
    "slab": (0.010, 3.0),
    "stucco": (0.003, 3.0),
    "floorboards": (0.004, 2.0),
    "wood": (0.006, 1.4),
    "panelling": (0.006, 2.0),
    "lino": (0.0015, 1.2),
    "corrugated": (0.020, 2.4),
    "ceiling": (0.006, 1.2),
    "gravel": (0.020, 3.0),
    "dirt": (0.010, 4.0),
}


def blur(v, r):
    """Gaussian blur that wraps, so the tile still tiles."""
    if r <= 0:
        return v
    k = int(np.ceil(r * 3))
    x = np.arange(-k, k + 1, dtype=np.float32)
    w = np.exp(-x * x / (2 * r * r)); w /= w.sum()
    out = v.astype(np.float32)
    for axis in (0, 1):
        out = sum(wi * np.roll(out, int(xi), axis) for xi, wi in zip(x, w))
    return out.astype(np.float32)


def lum(name):
    a = np.asarray(Image.open(TEX / (name + ".png")).convert("L"), dtype=np.float32) / 255
    if a.shape != (S, S):
        a = np.asarray(Image.fromarray((a * 255).astype(np.uint8)).resize((S, S), Image.BICUBIC), dtype=np.float32) / 255
    return a


def norm01(v, lo_pct=1, hi_pct=99):
    lo, hi = np.percentile(v, lo_pct), np.percentile(v, hi_pct)
    return np.clip((v - lo) / max(hi - lo, 1e-6), 0, 1)


def faces(mask, bevel, seed, wobble):
    """1 on the faces, 0 in the joints, rounded over `bevel` pixels, each face very slightly uneven."""
    h = blur(mask.astype(np.float32), bevel)
    h = np.clip((h - 0.15) / 0.7, 0, 1)
    h = h * h * (3 - 2 * h)
    return np.clip(h * (1 - wobble + wobble * (gt.noise(seed, 8) * 0.5 + 0.5)), 0, 1)


def joints_of(v, threshold):
    return v > threshold


def detail(name, radius, gamma=1.0, base=0.5, amount=0.5):
    """Relief from a picture: fine light detail stands proud, dark detail sinks."""
    l = lum(name)
    hp = l - blur(l, radius)
    h = base + norm01(hp) * amount * 2 - amount
    return np.clip(h, 0, 1) ** gamma


def heights():
    # brick: the same courses gen_tiles draws; joints are the pixels left at the joint value.
    v = gt.courses(1, 8, 32, 1, 0.035, joint_value=0.56)
    yield "brick", faces(joints_of(v, 0.66), 0.7, 101, 0.06)

    v = gt.courses(4, 32, 64, 2, 0.02, 0.0)
    yield "block", faces(joints_of(v, 0.70), 1.0, 102, 0.04)

    # shingle: each row of tabs thin at the top, thick at its lower lip, a slot between tabs.
    v = gt.courses(7, 32, 32, 1, 0.05, 0.08, joint_value=0.60)
    slots = faces(joints_of(v, 0.66), 0.5, 103, 0.0)
    ramp = np.tile(np.linspace(0.35, 1.0, 32, dtype=np.float32), S // 32)[:, None] * np.ones((1, S), np.float32)
    yield "shingle", np.minimum(ramp, 0.2 + 0.8 * slots)

    # siding: sixteen clapboards, each thin under the board above and thick at its own lower lip.
    board = np.concatenate([np.linspace(0.15, 1.0, 14), [0.97, 0.92]]).astype(np.float32)
    v = np.tile(board, S // 16)[:, None] * np.ones((1, S), np.float32)
    yield "siding", blur(v, 0.4)

    # slab: four squares, the joints tooled into the concrete, each square tilted a touch by frost.
    v = np.ones((S, S), np.float32)
    for k in (0, 128):
        v[k:k + 2, :] = 0; v[:, k:k + 2] = 0
    v = faces(v > 0.5, 2.0, 104, 0.0)
    v = v * (0.9 + 0.1 * (gt.noise(105, 2) * 0.5 + 0.5)) + gt.grain(106, 0.02)
    yield "slab", np.clip(v, 0, 1)

    # planks: gaps between the boards, a faint raised grain along each.
    def planks(seed, width, grain_amount):
        v = np.ones((S, S), np.float32)
        for c in range(S // width):
            v[:, c * width] = 0
        h = faces(v > 0.5, 0.6, seed, 0.0)
        streaks = np.random.default_rng(seed).random((1, S)).astype(np.float32)
        streaks = blur(np.repeat(streaks, S, 0), 0.8)
        return np.clip(h * (1 - grain_amount + grain_amount * streaks), 0, 1)
    yield "wood", planks(23, 32, 0.15)
    yield "floorboards", planks(25, 32, 0.10)
    yield "panelling", planks(27, 64, 0.10)

    # lino: shallow seams between the squares.
    v = np.ones((S, S), np.float32)
    for k in range(0, S, 64):
        v[k, :] = 0; v[:, k] = 0
    yield "lino", faces(v > 0.5, 0.5, 107, 0.0)

    # ceiling: the grid of T-bars hangs below the panels, so the grid is the high part.
    v = np.full((S, S), 0.0, np.float32)
    for k in (0, 128):
        v[k:k + 2, :] = 1; v[:, k:k + 2] = 1
    yield "ceiling", np.clip(blur(v, 0.6) * 1.6, 0, 1)

    # corrugated: sixteen ribs, the same phase as the colour.
    x = np.arange(S, dtype=np.float32)
    yield "corrugated", (0.5 + 0.5 * np.sin(x / 16 * 2 * np.pi))[None, :] * np.ones((S, 1), np.float32)

    # From the pictures.
    yield "asphalt", detail("asphalt", 2.0, base=0.6, amount=0.4)
    yield "stucco", detail("stucco", 2.0, base=0.6, amount=0.4)
    # ashlar: the picture's stains would carve gullies, so only its course joints (rows darker than their
    # neighbours) are cut in, over a faint tooled roughness.
    l = lum("ashlar")
    prof = l.mean(1)
    pad = np.r_[prof[-8:], prof, prof[:8]]
    rows = (prof - np.convolve(pad, np.ones(17) / 17, "valid")) * 255 < -3.5
    v = np.ones((S, S), np.float32); v[rows, :] = 0
    yield "ashlar", np.clip(faces(v > 0.5, 1.0, 108, 0.0) * (0.9 + 0.1 * norm01(l - blur(l, 2))), 0, 1)
    yield "asbestos", np.clip(blur(norm01(lum("asbestos") - blur(lum("asbestos"), 5), 1, 99), 0.6) * 1.4, 0, 1)
    yield "gravel", blur(norm01(lum("gravel") - blur(lum("gravel"), 10)), 0.8)
    yield "dirt", detail("dirt", 6.0, base=0.5, amount=0.5)


def normal_map(h, depth, tile):
    """Tangent-space normals from height. Pixel rows run top to bottom in the PNG, V runs bottom to top in Unity."""
    texel = tile / S                                  # metres per pixel
    z = h * depth / texel                             # height in pixels
    dx = (np.roll(z, -1, 1) - np.roll(z, 1, 1)) * 0.5
    dy = (np.roll(z, 1, 0) - np.roll(z, -1, 0)) * 0.5  # up the picture is +V
    n = np.stack([-dx, -dy, np.ones_like(z)], -1)
    n /= np.linalg.norm(n, axis=-1, keepdims=True)
    return ((n * 0.5 + 0.5) * 255 + 0.5).astype(np.uint8)


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    names = []
    for name, h in heights():
        depth, tile = RELIEF[name]
        h = np.clip(h, 0, 1).astype(np.float32)
        Image.fromarray((h * 255 + 0.5).astype(np.uint8)).save(OUT / (name + "_h.png"))
        Image.fromarray(normal_map(h, depth, tile), "RGB").save(OUT / (name + "_n.png"))
        names.append(name)
    missing = set(RELIEF) - set(names)
    assert not missing, missing
    # A check sheet: colour, height, normals side by side.
    sheet = Image.new("RGB", (3 * 132, len(names) * 132), (40, 40, 40))
    for i, n in enumerate(names):
        for j, p in enumerate((TEX / (n + ".png"), OUT / (n + "_h.png"), OUT / (n + "_n.png"))):
            t = Image.open(p).convert("RGB").resize((128, 128))
            sheet.paste(t, (j * 132 + 2, i * 132 + 2))
    raw = ROOT / "Tools" / "Town" / "raw"; raw.mkdir(exist_ok=True)
    sheet.save(raw / "_depth.jpg", quality=90)
    print("wrote", len(names), "height and normal maps to", OUT)


if __name__ == "__main__":
    main()
