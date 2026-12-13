"""Two ground tiles for the farm land round the town, pale grey as TownPalette tints them:

    furrow   ploughed ground: ridges and furrows running up the tile (6 per tile; TownPalette sets 6 m, so 1 m apart),
             clods, a little straw left in the bottoms
    stubble  a mown or harvested field: drills of short stalks up the tile (8 per tile) on paler ground

    python Tools/Town/gen_field_tiles.py      # writes into Assets/Town/Resources/TownTextures
"""
import os
from pathlib import Path
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(os.environ.get("NF_TOWN_TEX_OUT") or ROOT / "Assets" / "Town" / "Resources" / "TownTextures")
S = 256


def noise(seed, cells):
    rng = np.random.default_rng(seed)
    g = np.tile(rng.random((cells, cells)).astype(np.float32), (3, 3))
    img = Image.fromarray((g * 255).astype(np.uint8)).resize((S * 3, S * 3), Image.BICUBIC)
    return np.asarray(img, dtype=np.float32)[S:2 * S, S:2 * S] / 255 * 2 - 1


def save(name, v):
    v = np.clip(v, 0, 1)
    Image.fromarray((np.stack([v, v, v], -1) * 255).astype(np.uint8)).save(OUT / (name + ".png"))


def furrow():
    x = np.arange(S, dtype=np.float32)[None, :].repeat(S, 0)
    wob = noise(11, 6) * 3.0                                 # the plough never ran quite straight
    phase = (x + wob) / (S / 6) * 2 * np.pi
    ridge = 0.5 + 0.5 * np.cos(phase)                        # 1 on the ridge, 0 in the furrow
    v = 0.62 + 0.26 * ridge ** 0.8
    rng = np.random.default_rng(12)
    clods = (rng.random((S, S)) < 0.05).astype(np.float32)
    v += clods * 0.1 * ridge - (rng.random((S, S)) * 0.08)
    v += noise(13, 4) * 0.06 + noise(14, 16) * 0.04
    straw = (rng.random((S, S)) < 0.02) & (ridge < 0.25)
    v[straw] = 0.95
    save("furrow", v)


def stubble():
    rng = np.random.default_rng(21)
    v = 0.74 + noise(22, 5) * 0.06 + noise(23, 20) * 0.04 + (rng.random((S, S)) - 0.5) * 0.08
    x = np.arange(S)
    for k in range(8):                                       # drills of stalks up the tile
        c = k * S / 8 + S / 16
        for y in range(0, S, 2):
            if rng.random() < 0.55:
                cx = int(c + rng.normal(0, 1.6)) % S
                v[y, cx] = 0.95 if rng.random() < 0.7 else 0.45
        band = np.exp(-((x - c) ** 2) / (2 * 3.0 ** 2))
        v -= band[None, :] * 0.05                            # each drill a little darker
    save("stubble", v)


if __name__ == "__main__":
    furrow()
    stubble()
    print("wrote furrow.png and stubble.png to", OUT)
