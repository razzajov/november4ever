"""The town's surfaces and openings, drawn here rather than generated, so they stay calm and regular the way
the reference pictures are: even brick in neat courses, smooth asphalt, plain concrete, dark glass in plain frames.
Generated photographs gave speckled brick and windows that looked pasted on.

    python Tools/Town/gen_tiles.py            # writes into Assets/Town/Resources/TownTextures
    NF_TOWN_TEX_OUT=<folder> overrides where they go, as in gen_textures.py.

Tiles are pale grey, about 0.8 bright, because TownPalette tints them. Pictures (win_, shop_, door_, rollup) carry
their own colour. Sizes in metres per tile are noted with each tile and must match TownPalette.
"""
import os, random
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(os.environ.get("NF_TOWN_TEX_OUT") or ROOT / "Assets" / "Town" / "Resources" / "TownTextures")
S = 256


def noise(seed, cells, size=S, wrap=True):
    """Smooth noise from -1 to 1 that tiles: random cells, enlarged."""
    rng = np.random.default_rng(seed)
    g = rng.random((cells, cells)).astype(np.float32)
    if wrap:
        g = np.tile(g, (3, 3))
        img = Image.fromarray((g * 255).astype(np.uint8)).resize((size * 3, size * 3), Image.BICUBIC)
        a = np.asarray(img, dtype=np.float32)[size:2 * size, size:2 * size] / 255
    else:
        a = np.asarray(Image.fromarray((g * 255).astype(np.uint8)).resize((size, size), Image.BICUBIC), dtype=np.float32) / 255
    return a * 2 - 1


def grain(seed, amount, size=S):
    rng = np.random.default_rng(seed)
    return (rng.random((size, size)).astype(np.float32) * 2 - 1) * amount


def save_grey(name, v):
    v = np.clip(v, 0, 1)
    Image.fromarray((v * 255).astype(np.uint8)).convert("RGB").save(OUT / (name + ".png"))


def soften(v, radius):
    img = Image.fromarray((np.clip(v, 0, 1) * 255).astype(np.uint8))
    big = Image.fromarray(np.tile(np.asarray(img), (3, 3))).filter(ImageFilter.GaussianBlur(radius))
    n = v.shape[0]
    return np.asarray(big, dtype=np.float32)[n:2 * n, n:2 * n] / 255


def courses(seed, row_h, unit_w, joint, vary, dark_share=0.05, half_offset=True, joint_value=0.64):
    """Bricks, blocks or shingle tabs in rows: each unit one even tone, thin joints between."""
    rng = random.Random(seed)
    v = np.full((S, S), joint_value, dtype=np.float32)
    for r in range(S // row_h):
        off = (unit_w // 2) if (half_offset and r % 2) else 0
        for c in range(-1, S // unit_w + 1):
            tone = 0.82 + rng.uniform(-vary, vary)
            if rng.random() < dark_share:
                tone -= 0.07
            x0, x1 = c * unit_w + off + joint, (c + 1) * unit_w + off
            y0, y1 = r * row_h + joint, (r + 1) * row_h
            for xa, xb in ((x0, x1), (x0 - S, x1 - S), (x0 + S, x1 + S)):
                xa, xb = max(0, xa), min(S, xb)
                if xb > xa:
                    v[y0:y1, xa:xb] = tone
    return v


def tiles():
    # brick: 2.4 m a tile. 32 courses of 7.5 cm, bricks 30 cm long.
    v = soften(courses(1, 8, 32, 1, 0.035, joint_value=0.56), 0.3)
    yield "brick", v * (1 + noise(2, 4) * 0.035) + grain(3, 0.012)

    # block: 1.6 m a tile. Concrete blocks 40 by 20 cm.
    v = soften(courses(4, 32, 64, 2, 0.02, 0.0), 0.6)
    yield "block", v * (1 + noise(5, 5) * 0.03) + grain(6, 0.02)

    # shingle: 1.6 m a tile. Eight rows of tabs, each row shadowed along its lower edge.
    v = courses(7, 32, 32, 1, 0.05, 0.08, joint_value=0.60)
    shade = np.tile(np.concatenate([np.full(4, -0.10), np.linspace(0.03, -0.03, 28)]).astype(np.float32), S // 32)[:, None]
    yield "shingle", soften(v + shade, 0.5) + grain(8, 0.035)

    # asphalt: smooth and even, a little grit, a few hairline cracks.
    v = 0.80 + noise(9, 5) * 0.035 + noise(10, 20) * 0.02 + grain(11, 0.035)
    img = Image.fromarray((np.clip(v, 0, 1) * 255).astype(np.uint8))
    d = ImageDraw.Draw(img)
    rng = random.Random(12)
    for _ in range(3):
        x, y = rng.uniform(0, S), rng.uniform(0, S)
        for _ in range(rng.randint(8, 16)):
            nx, ny = x + rng.uniform(-9, 9), y + rng.uniform(3, 9)
            d.line([x, y, nx, ny], fill=int(0.66 * 255), width=1)
            x, y = nx, ny
    yield "asphalt", soften(np.asarray(img, dtype=np.float32) / 255, 0.4)

    # tar: flat roof felt, faint lap seams.
    v = 0.80 + noise(13, 4) * 0.05 + grain(14, 0.02)
    v[::128, :] -= 0.07
    yield "tar", soften(v, 0.5)

    # slab: 3 m a tile, four sidewalk squares, soft joints, each square a shade of its own.
    rng = random.Random(15)
    v = np.zeros((S, S), dtype=np.float32)
    for r in range(2):
        for c in range(2):
            v[r * 128:(r + 1) * 128, c * 128:(c + 1) * 128] = 0.82 + rng.uniform(-0.02, 0.02)
    v += noise(16, 6) * 0.03 + grain(17, 0.02)
    for k in (0, 128):
        v[k:k + 2, :] = 0.66; v[:, k:k + 2] = 0.66
    yield "slab", soften(v, 0.55)

    # stucco and plain render.
    yield "stucco", soften(0.82 + noise(18, 5) * 0.03 + grain(19, 0.035), 0.5)

    # siding: 1.8 m a tile, sixteen clapboards, each lit at the top and shadowed under its lip.
    board = np.concatenate([np.linspace(0.86, 0.80, 14), [0.60, 0.70]]).astype(np.float32)
    v = np.tile(board, S // 16)[:, None] * np.ones((1, S), dtype=np.float32)
    v += noise(20, 6) * 0.02 + grain(21, 0.012)
    rng = random.Random(22)
    for r in range(16):
        x = rng.randrange(S)
        v[r * 16:r * 16 + 14, x] -= 0.08
    yield "siding", v

    # wood: upright planks 20 cm wide (1.4 m a tile, seven planks... eight here), fine grain.
    def planks(seed, width, gap_value, streak):
        rng = random.Random(seed)
        v = np.zeros((S, S), dtype=np.float32)
        for c in range(S // width):
            v[:, c * width:(c + 1) * width] = 0.80 + rng.uniform(-0.04, 0.04)
            v[:, c * width] = gap_value
        streaks = np.random.default_rng(seed).random((1, S)).astype(np.float32) * 2 - 1
        streaks = np.asarray(Image.fromarray(((streaks * 0.5 + 0.5) * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.8)), dtype=np.float32) / 255 * 2 - 1
        return v + streaks * streak + noise(seed + 1, 6) * 0.02
    yield "wood", planks(23, 32, 0.52, 0.05)
    yield "floorboards", planks(25, 32, 0.62, 0.04)
    yield "panelling", planks(27, 64, 0.60, 0.035)

    # corrugated: 2.4 m a tile, sixteen ribs, faint rain streaks.
    x = np.arange(S, dtype=np.float32)
    v = 0.78 + 0.09 * np.sin(x / 16 * 2 * np.pi)[None, :] * np.ones((S, 1), dtype=np.float32)
    yield "corrugated", v + noise(29, 5) * 0.035 + grain(30, 0.01)

    # lino: 1.2 m a tile, four squares, two close tones.
    v = np.zeros((S, S), dtype=np.float32)
    for r in range(4):
        for c in range(4):
            v[r * 64:(r + 1) * 64, c * 64:(c + 1) * 64] = 0.86 if (r + c) % 2 else 0.74
    for k in range(0, S, 64):
        v[k, :] = 0.66; v[:, k] = 0.66
    yield "lino", soften(v, 0.4) + noise(31, 6) * 0.02 + grain(32, 0.01)

    # ceiling: 1.2 m a tile, four panels in a thin grid.
    v = 0.86 + grain(33, 0.02)
    for k in (0, 128):
        v[k:k + 2, :] = 0.70; v[:, k:k + 2] = 0.70
    yield "ceiling", v


# ---------------------------------------------------------------- openings

def canvas(w, h, colour):
    return Image.new("RGB", (w, h), colour)


def glass(d, box, seed, lit=None):
    """Dark glass, a little paler toward the top where it catches the sky."""
    x0, y0, x1, y1 = box
    top, bottom = ((96, 104, 108), (52, 58, 62)) if lit is None else (lit, tuple(int(c * 0.8) for c in lit))
    for y in range(y0, y1):
        t = (y - y0) / max(1, y1 - y0 - 1)
        d.line([x0, y, x1 - 1, y], fill=tuple(int(top[i] + (bottom[i] - top[i]) * t ** 0.7) for i in range(3)))


def finish(img, seed, amount=0.05):
    """A little uneven grime and a shadow under the head of the frame, so it sits in the wall."""
    w, h = img.size
    a = np.asarray(img, dtype=np.float32) / 255
    n = np.asarray(Image.fromarray(((noise(seed, 4, 64, False) * 0.5 + 0.5) * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC), dtype=np.float32) / 255
    a *= (1 - amount + n * amount)[..., None]
    shade = np.ones(h, dtype=np.float32); shade[:max(2, h // 28)] = np.linspace(0.72, 1, max(2, h // 28))
    a *= shade[:, None, None]
    return Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8))


def window(seed, frame, kind):
    w, h, f = 128, 256, 10
    img = canvas(w, h, frame); d = ImageDraw.Draw(img)
    dark = tuple(int(c * 0.72) for c in frame)
    d.rectangle([0, 0, w - 1, h - 1], outline=dark)
    lit = (150, 132, 92) if kind == "lit" else None
    for (y0, y1) in ((f, h // 2 - 3), (h // 2 + 3, h - f - 4)):
        glass(d, (f, y0, w - f, y1), seed, lit)
        d.rectangle([f, y0, w - f - 1, y1 - 1], outline=dark)
    d.rectangle([0, h - f - 4, w - 1, h - 1], fill=tuple(int(c * 0.9) for c in frame))          # sill
    if kind == "six":
        for (y0, y1) in ((f, h // 2 - 3), (h // 2 + 3, h - f - 4)):
            for k in (1, 2):
                x = f + (w - 2 * f) * k // 3
                d.rectangle([x - 1, y0, x + 1, y1], fill=frame)
            ym = (y0 + y1) // 2
            d.rectangle([f, ym - 1, w - f, ym + 1], fill=frame)
    if kind == "curtain":
        for side in (0, 1):
            x0 = f + 1 if side == 0 else w - f - 1
            pts = [(x0, f + 1), (x0 + (30 if side == 0 else -30), f + 1), (x0 + (10 if side == 0 else -10), h - f - 6), (x0, h - f - 6)]
            d.polygon(pts, fill=(168, 164, 150))
        d.rectangle([0, h // 2 - 3, w, h // 2 + 3], fill=frame)
    if kind in ("blind", "blind_half"):
        end = h - f - 6 if kind == "blind" else h // 2 + 40
        for y in range(f + 1, end, 6):
            d.rectangle([f + 1, y, w - f - 2, y + 3], fill=(176, 172, 158))
            d.line([f + 1, y + 4, w - f - 2, y + 4], fill=(120, 118, 110))
        d.rectangle([0, h // 2 - 3, w, h // 2 + 3], fill=frame)
    if kind == "board":
        d.rectangle([f - 2, f - 2, w - f + 1, h - f - 3], fill=(150, 132, 104))
        rng = random.Random(seed)
        for x in range(f, w - f, 3):
            d.line([x, f, x + rng.randint(-1, 1), h - f - 4], fill=(140 + rng.randint(-8, 8), 124, 98))
        for (x, y) in ((f + 5, f + 6), (w - f - 6, f + 6), (f + 5, h - f - 10), (w - f - 6, h - f - 10), (f + 5, h // 2), (w - f - 6, h // 2)):
            d.ellipse([x - 1, y - 1, x + 1, y + 1], fill=(70, 66, 60))
    return finish(img, seed)


def card(d, x, y, w, h, lines, seed):
    d.rectangle([x, y, x + w, y + h], fill=(214, 210, 196), outline=(120, 118, 110))
    f = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", max(7, h // (len(lines) + 1)))
    for i, t in enumerate(lines):
        box = d.textbbox((0, 0), t, font=f)
        d.text((x + w / 2 - (box[2] - box[0]) / 2, y + 2 + i * (h - 4) / len(lines)), t, font=f, fill=(60, 40, 40))


def shop(seed, frame, panes, kind):
    w = h = 256; f = 9
    img = canvas(w, h, frame); d = ImageDraw.Draw(img)
    dark = tuple(int(c * 0.6) for c in frame)
    transom = 54
    rng = random.Random(seed)
    for k in range(panes):
        x0, x1 = f + k * (w - f) // panes, (k + 1) * (w - f) // panes
        for (y0, y1) in ((f, transom - 3), (transom + 3, h - f)):
            glass(d, (x0, y0, x1, y1), seed)
            d.rectangle([x0, y0, x1 - 1, y1 - 1], outline=dark)
        if kind == "stock":                              # a dim suggestion of things inside
            for s in range(3):
                yy = transom + 60 + s * 44
                d.rectangle([x0 + 8, yy, x1 - 9, yy + 2], fill=(84, 86, 84))
                for b in range(x0 + 10, x1 - 14, 9):
                    hgt = rng.randint(10, 22)
                    c = rng.choice([(92, 88, 80), (80, 86, 92), (98, 84, 78), (86, 92, 84)])
                    d.rectangle([b, yy - hgt, b + 6, yy - 1], fill=c)
        if kind == "blinds":
            for y in range(transom + 5, h - f - 40, 7):
                d.rectangle([x0 + 2, y, x1 - 3, y + 4], fill=(150, 148, 138))
        if kind == "paper":
            for yy in range(transom + 6, h - f - 4, 46):
                for xx in range(x0 + 3, x1 - 20, 38):
                    c = rng.randint(168, 196)
                    d.rectangle([xx, yy, min(x1 - 3, xx + 35), min(h - f - 2, yy + 43)], fill=(c, c - 6, c - 26), outline=(140, 134, 112))
        if kind == "soap":
            for _ in range(7):
                cx, cy, r = rng.randint(x0 + 10, x1 - 10), rng.randint(transom + 20, h - 30), rng.randint(14, 34)
                d.arc([cx - r, cy - r, cx + r, cy + r], rng.randint(0, 180), rng.randint(200, 360), fill=(150, 156, 158), width=5)
    if kind == "stock":
        card(d, w // 2 - 26, transom + 16, 52, 30, ["OPEN"], seed)
    if kind == "blinds":
        card(d, f + 12, h - 70, 46, 40, ["HOURS", "9 - 5"], seed)
    if kind in ("paper", "soap"):
        card(d, w // 2 - 34, transom + 30, 68, 44, ["FOR", "RENT"], seed)
    return finish(img, seed)


def door(seed, kind):
    w, h = 128, 256
    if kind == "steel":
        img = canvas(w, h, (128, 132, 134)); d = ImageDraw.Draw(img)
        d.rectangle([0, 0, w - 1, h - 1], outline=(84, 88, 90), width=3)
        d.rectangle([w - 26, h // 2 - 4, w - 14, h // 2 + 14], fill=(70, 72, 74))
        d.rectangle([6, h - 26, w - 7, h - 6], fill=(112, 116, 118))
        return finish(img, seed, 0.09)
    if kind == "shop":
        img = canvas(w, h, (150, 152, 150)); d = ImageDraw.Draw(img)
        glass(d, (12, 12, w - 12, h - 34), seed)
        d.rectangle([12, 12, w - 13, h - 35], outline=(90, 92, 92))
        d.rectangle([12, h // 2 - 4, w - 13, h // 2 + 3], fill=(170, 172, 170))
        d.rectangle([w - 22, h // 2 - 22, w - 17, h // 2 + 22], fill=(190, 192, 190))
        card(d, 40, 60, 48, 34, ["PUSH"], seed)
        return finish(img, seed)
    colours = {"house_1": (64, 88, 74), "house_2": (196, 194, 184), "flat": (86, 62, 50), "civic": (74, 54, 42)}
    body = colours[kind]
    frame = (196, 194, 184) if kind != "civic" else (60, 58, 56)
    img = canvas(w, h, frame); d = ImageDraw.Draw(img)
    d.rectangle([9, 9, w - 10, h - 1], fill=body, outline=tuple(int(c * 0.6) for c in body))
    lo, hi = tuple(int(c * 0.78) for c in body), tuple(min(255, int(c * 1.12)) for c in body)

    def panel(x0, y0, x1, y1):
        d.rectangle([x0, y0, x1, y1], outline=lo)
        d.line([x0 + 1, y1 - 1, x1 - 1, y1 - 1], fill=hi); d.line([x1 - 1, y0 + 1, x1 - 1, y1 - 1], fill=hi)
    if kind == "civic":
        d.rectangle([w // 2 - 1, 9, w // 2 + 1, h], fill=(40, 34, 30))
        for x0, x1 in ((16, w // 2 - 6), (w // 2 + 6, w - 17)):
            glass(d, (x0, 22, x1, 130), seed); d.rectangle([x0, 22, x1 - 1, 129], outline=lo)
            panel(x0, 144, x1 - 1, h - 14)
        d.rectangle([w // 2 - 12, 138, w // 2 - 8, 160], fill=(150, 140, 110)); d.rectangle([w // 2 + 8, 138, w // 2 + 12, 160], fill=(150, 140, 110))
    else:
        top = 26
        if kind == "house_2":
            for k in range(3):
                x0 = 20 + k * 30
                glass(d, (x0, 24, x0 + 26, 56), seed); d.rectangle([x0, 24, x0 + 25, 55], outline=lo)
            top = 68
        if kind == "flat":
            glass(d, (44, 26, 84, 78), seed); d.rectangle([44, 26, 83, 77], outline=lo)
            top = 90
        mid = (top + h - 14) // 2
        for (y0, y1) in ((top, mid - 6), (mid + 6, h - 14)):
            panel(20, y0, w // 2 - 5, y1); panel(w // 2 + 4, y0, w - 21, y1)
        d.ellipse([w - 24, h // 2 + 6, w - 16, h // 2 + 14], fill=(160, 148, 110))
    return finish(img, seed)


def rollup(seed):
    v = np.tile(np.concatenate([np.linspace(0.66, 0.56, 6), [0.40, 0.48]]).astype(np.float32), S // 8)[:, None] * np.ones((1, S), dtype=np.float32)
    v += noise(seed, 5) * 0.03
    v[:, :5] = 0.36; v[:, -5:] = 0.36; v[-10:, :] = 0.44
    rgb = np.stack([v * 0.98, v, v * 1.02], axis=-1)
    return Image.fromarray((np.clip(rgb, 0, 1) * 255).astype(np.uint8))


WHITE, CREAM, DARK, GREEN, BROWN = (198, 196, 186), (186, 180, 160), (58, 58, 60), (60, 78, 68), (84, 66, 54)


def pictures():
    yield "win_1", window(41, WHITE, "plain")
    yield "win_2", window(42, WHITE, "lit")
    yield "win_3", window(43, CREAM, "curtain")
    yield "win_4", window(44, WHITE, "six")
    yield "win_5", window(45, DARK, "plain")
    yield "win_blind_1", window(46, WHITE, "blind")
    yield "win_blind_2", window(47, CREAM, "blind_half")
    yield "win_board", window(48, WHITE, "board")
    yield "shop_1", shop(51, DARK, 2, "stock")
    yield "shop_2", shop(52, GREEN, 3, "stock")
    yield "shop_3", shop(53, WHITE, 2, "blinds")
    yield "shop_4", shop(54, BROWN, 3, "plain")
    yield "shop_vacant_1", shop(55, WHITE, 2, "paper")
    yield "shop_vacant_2", shop(56, DARK, 3, "soap")
    yield "door_house_1", door(61, "house_1")
    yield "door_house_2", door(62, "house_2")
    yield "door_flat", door(63, "flat")
    yield "door_civic", door(64, "civic")
    yield "door_shop", door(65, "shop")
    yield "door_steel", door(66, "steel")
    yield "rollup", rollup(67)


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    names = []
    for name, v in tiles():
        save_grey(name, v); names.append(name)
    for name, img in pictures():
        img.save(OUT / (name + ".png")); names.append(name)
    cols = 8
    sheet = Image.new("RGB", (cols * 264, ((len(names) + cols - 1) // cols) * 264), (40, 40, 40))
    for i, n in enumerate(names):
        t = Image.open(OUT / (n + ".png")).convert("RGB"); t.thumbnail((256, 256))
        sheet.paste(t, ((i % cols) * 264 + 4, (i // cols) * 264 + 4))
    raw = ROOT / "Tools" / "Town" / "raw"; raw.mkdir(exist_ok=True)
    sheet.save(raw / "_tiles.jpg", quality=90)
    print("wrote", len(names), "to", OUT, "and", raw / "_tiles.jpg")


if __name__ == "__main__":
    main()
