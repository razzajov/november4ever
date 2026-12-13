"""Cards for the woods round the town, and two plain floors.

    twigs_bare    a November hardwood crown seen side on: limbs and fine twigs, grey-brown, with a thin haze between,
                  transparent elsewhere (RGBA). Drawn on crossed cards over each woods tree's trunk and limbs.
    twigs_leaves  the same with a scatter of brown leaves held, for oaks and beeches.
    lino_tiles    pale lino in 30 cm squares with faint joints (TownPalette: 1.2 m a tile, so 4 x 4).
    concrete_stained  a garage floor: smooth slab, a saw-cut joint, oil stains.

    python Tools/Town/gen_tree_cards.py      # writes into Assets/Town/Resources/TownTextures
"""
import math, os, random
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(os.environ.get("NF_TOWN_TEX_OUT") or ROOT / "Assets" / "Town" / "Resources" / "TownTextures")
S = 256


def crown(seed, leaves):
    rnd = random.Random(seed)
    big = 4 * S
    img = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    # A thin haze inside the crown's outline, so a wood reads as a mass from afar and is still seen through.
    haze = Image.new("L", (big, big), 0)
    hd = ImageDraw.Draw(haze)
    for _ in range(26):
        cx, cy = rnd.uniform(0.2, 0.8) * big, rnd.uniform(0.15, 0.7) * big
        r = rnd.uniform(0.12, 0.25) * big
        hd.ellipse((cx - r, cy - r * 0.8, cx + r, cy + r * 0.8), fill=38)
    haze = haze.filter(ImageFilter.GaussianBlur(big * 0.04))
    twig = (92, 84, 80)

    def branch(x, y, ang, length, width, depth):
        x2, y2 = x + math.cos(ang) * length, y - math.sin(ang) * length
        d.line((x, y, x2, y2), fill=twig + (255,), width=max(1, int(width)))
        if depth == 0 or length < big * 0.02:
            if leaves and rnd.random() < 0.22:
                for _ in range(3):
                    lx, ly = x2 + rnd.uniform(-10, 10), y2 + rnd.uniform(-10, 10)
                    d.ellipse((lx - 5, ly - 4, lx + 5, ly + 4), fill=(120, 84, 52, 255))
            return
        for k in range(rnd.choice((2, 2, 3))):
            branch(x2, y2, ang + rnd.uniform(-0.7, 0.7), length * rnd.uniform(0.6, 0.8), width * 0.68, depth - 1)

    for a in (-0.38, 0.0, 0.38):
        branch(big * 0.5 + rnd.uniform(-12, 12), big, math.pi / 2 + a + rnd.uniform(-0.08, 0.08), big * 0.27, 14, 7)
    out = Image.alpha_composite(Image.merge("RGBA", (Image.new("L", (big, big), 96), Image.new("L", (big, big), 90), Image.new("L", (big, big), 88), haze)), img)
    out.resize((S, S), Image.LANCZOS).save(OUT / ("twigs_leaves.png" if leaves else "twigs_bare.png"))


def lino():
    rng = np.random.default_rng(31)
    v = np.full((S, S), 0.86, np.float32)
    tile = S // 4
    for i in range(4):
        for j in range(4):
            v[i * tile:(i + 1) * tile, j * tile:(j + 1) * tile] += rng.uniform(-0.025, 0.025)
    v += (rng.random((S, S)).astype(np.float32) - 0.5) * 0.02
    for k in range(4):
        v[k * tile, :] = 0.7
        v[:, k * tile] = 0.7
    Image.fromarray((np.clip(np.stack([v] * 3, -1), 0, 1) * 255).astype(np.uint8)).save(OUT / "lino_tiles.png")


def concrete():
    rng = np.random.default_rng(41)
    g = rng.random((8, 8)).astype(np.float32)
    n = np.asarray(Image.fromarray((np.tile(g, (3, 3)) * 255).astype(np.uint8)).resize((S * 3, S * 3), Image.BICUBIC), np.float32)[S:2 * S, S:2 * S] / 255
    v = 0.8 + (n - 0.5) * 0.08 + (rng.random((S, S)).astype(np.float32) - 0.5) * 0.03
    yy, xx = np.mgrid[0:S, 0:S]
    for _ in range(5):
        cx, cy, r = rng.uniform(0, S), rng.uniform(0, S), rng.uniform(10, 34)
        dist = np.sqrt(np.minimum(abs(xx - cx), S - abs(xx - cx)) ** 2 + np.minimum(abs(yy - cy), S - abs(yy - cy)) ** 2)
        v -= np.clip(1 - dist / r, 0, 1) ** 0.7 * rng.uniform(0.15, 0.3)
    v[S // 2, :] -= 0.15
    Image.fromarray((np.clip(np.stack([v] * 3, -1), 0, 1) * 255).astype(np.uint8)).save(OUT / "concrete_stained.png")


if __name__ == "__main__":
    crown(7, False)
    crown(8, True)
    lino()
    concrete()
    print("wrote twigs_bare, twigs_leaves, lino_tiles, concrete_stained to", OUT)
