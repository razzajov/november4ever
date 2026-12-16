"""Surfaces and pictures for the inside of the locals' homes, drawn the way gen_tiles.py draws the town's.

    python Tools/Town/gen_home_tiles.py       # writes into Assets/Town/Resources/TownTextures

Tiles (grey, tinted by TownPalette): plaster, paper_sprig, paper_stripe, paper_floral, lino_check, carpet_worn.
Pictures (home_ prefix, their own colour): windows seen from inside, rugs, photos, a calendar, a crucifix, a
mirror, coat hooks, mailboxes, Cody's train timetables, a child's drawing. Nothing in a lived-in home is new or
square, so every picture is a little faded, a little crooked, and has grime where hands go.
"""
import math, os, random
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

import gen_tiles as T

OUT = T.OUT
S = T.S


def font(size, bold=False):
    for p in ("C:/Windows/Fonts/arialbd.ttf" if bold else "C:/Windows/Fonts/arial.ttf",
              "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf" if bold else "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf"):
        if os.path.exists(p):
            return ImageFont.truetype(p, size)
    return ImageFont.load_default()


# ---------------------------------------------------------------- tiles (grey, tinted)

def tiles():
    # plaster: 2 m a tile. Old plaster over lath, painted many times: soft cloudy unevenness, a hairline crack.
    v = 0.80 + T.noise(301, 3) * 0.035 + T.noise(302, 12) * 0.015 + T.grain(303, 0.01)
    img = Image.fromarray((np.clip(v, 0, 1) * 255).astype(np.uint8)); d = ImageDraw.Draw(img)
    rng = random.Random(304)
    x, y = 40, 30
    for _ in range(14):
        nx, ny = x + rng.randint(-6, 10), y + rng.randint(6, 14)
        d.line([x, y, nx, ny], fill=168); x, y = nx, ny
    yield "plaster", np.asarray(img, dtype=np.float32) / 255

    # paper_sprig: 0.5 m a tile. A small scattered motif on a ground, the cheapest kind of paper.
    img = Image.new("L", (S, S), 208); d = ImageDraw.Draw(img)
    rng = random.Random(311)
    for r in range(4):
        for c in range(4):
            cx, cy = c * 64 + (32 if r % 2 else 0) + 16, r * 64 + 20
            for k in range(3):
                a = k * 2.1 + 0.4
                d.ellipse([cx + math.cos(a) * 6 - 4, cy + math.sin(a) * 6 - 3, cx + math.cos(a) * 6 + 4, cy + math.sin(a) * 6 + 3], fill=170)
            d.line([cx, cy + 4, cx - 3, cy + 16], fill=176, width=2)
    v = np.asarray(img, dtype=np.float32) / 255
    yield "paper_sprig", T.soften(v, 0.6) * (1 + T.noise(312, 4) * 0.03) + T.grain(313, 0.01)

    # paper_stripe: 0.8 m a tile. Regency stripes, a wide and a pin stripe, faded unevenly.
    v = np.full((S, S), 0.82, dtype=np.float32)
    for k in range(4):
        x0 = k * 64
        v[:, x0 + 4:x0 + 26] = 0.72
        v[:, x0 + 40:x0 + 42] = 0.70
    yield "paper_stripe", T.soften(v, 0.5) * (1 + T.noise(321, 3) * 0.04) + T.grain(322, 0.01)

    # paper_floral: 0.7 m a tile. Big cabbage roses and trailing leaves, a half-drop repeat.
    img = Image.new("L", (S, S), 200); d = ImageDraw.Draw(img)
    for (cx, cy) in ((64, 64), (192, 192), (192, -64), (64 + 256, 64), (-64, 192)):
        for ring, tone in ((30, 160), (22, 176), (14, 150), (7, 140)):
            d.ellipse([cx - ring, cy - ring * 0.85, cx + ring, cy + ring * 0.85], fill=tone)
        for k in range(5):
            a = k * 1.26 + 0.3
            lx, ly = cx + math.cos(a) * 46, cy + math.sin(a) * 40
            d.ellipse([lx - 12, ly - 5, lx + 12, ly + 5], fill=182)
    v = np.asarray(img, dtype=np.float32) / 255
    yield "paper_floral", T.soften(v, 1.2) * (1 + T.noise(331, 4) * 0.04) + T.grain(332, 0.012)

    # lino_check: 1.2 m a tile. Kitchen sheet lino in a 30 cm check, worn grey in a path.
    v = np.zeros((S, S), dtype=np.float32)
    for r in range(4):
        for c in range(4):
            v[r * 64:(r + 1) * 64, c * 64:(c + 1) * 64] = 0.86 if (r + c) % 2 else 0.62
    v = v * (1 + T.noise(341, 3) * 0.05) + T.noise(342, 6) * 0.03 + T.grain(343, 0.015)
    yield "lino_check", v

    # carpet_worn: 2 m a tile. Short pile with a faint pattern, flattened in patches.
    v = 0.78 + T.grain(351, 0.05) + T.noise(352, 3) * 0.05
    yy, xx = np.mgrid[0:S, 0:S]
    v += (np.sin(xx / S * math.pi * 8) * np.sin(yy / S * math.pi * 8)) * 0.015
    yield "carpet_worn", T.soften(v, 0.4)


# ---------------------------------------------------------------- pictures (own colour)

def fade(img, seed, amount=0.08, yellow=0.0):
    """Sun and years: a little grime, a little pale, optionally yellowed."""
    a = np.asarray(img.convert("RGB"), dtype=np.float32) / 255
    w, h = img.size
    n = np.asarray(Image.fromarray(((T.noise(seed, 4, 64, False) * 0.5 + 0.5) * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC), dtype=np.float32) / 255
    a = a * (1 - amount + n[..., None] * amount)
    if yellow:
        a = a * (1 - yellow) + a * np.array([1.0, 0.95, 0.78]) * yellow
    return Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8))


def window_inside(seed, kind):
    """A sash window seen from the room: white light of an overcast day, nets, drapes, a sill with things on it."""
    w, h = 128, 256
    img = Image.new("RGB", (w, h), (214, 210, 198)); d = ImageDraw.Draw(img)
    f = 9
    # the day outside: pale, flat, brighter at the top
    for y in range(f, h - 18):
        t = (y - f) / (h - 18 - f)
        c = int(206 - 30 * t)
        d.line([f, y, w - f - 1, y], fill=(c - 4, c, c + 4))
    # a roofline or a wall across the street, dim through the fog
    rng = random.Random(seed)
    base = h // 2 + rng.randint(10, 40)
    pts = [(f, base)]
    x = f
    while x < w - f:
        x += rng.randint(14, 30); pts.append((min(x, w - f), base - rng.choice((0, 0, 12, 22))))
    pts += [(w - f, h - 18), (f, h - 18)]
    d.polygon(pts, fill=(160, 160, 158))
    # the sash bars
    d.rectangle([0, h // 2 - 4, w, h // 2 + 3], fill=(206, 202, 190))
    d.rectangle([w // 2 - 2, f, w // 2 + 1, h - 18], fill=(206, 202, 190))
    if kind in ("net", "net_drape"):
        net = Image.new("RGBA", (w, h), (0, 0, 0, 0)); nd = ImageDraw.Draw(net)
        top = h // 2 + 2 if kind == "net" else f
        nd.rectangle([f, top, w - f, h - 18], fill=(236, 234, 226, 170))
        for x in range(f, w - f, 5):
            nd.line([x, top, x + rng.randint(-1, 1), h - 18], fill=(250, 248, 240, 60))
        img = Image.alpha_composite(img.convert("RGBA"), net).convert("RGB"); d = ImageDraw.Draw(img)
    if kind in ("drape", "net_drape", "blind"):
        col = {"drape": (128, 92, 78), "net_drape": (110, 112, 86), "blind": (196, 186, 156)}[kind]
        if kind == "blind":
            stop = h // 2 - 20 + rng.randint(-20, 20)
            d.rectangle([f, f, w - f, stop], fill=col)
            d.line([f, stop, w - f, stop + 3], fill=(120, 112, 92), width=2)
            d.line([w // 2, stop, w // 2, stop + 18], fill=(90, 84, 70))
            d.ellipse([w // 2 - 3, stop + 16, w // 2 + 3, stop + 22], fill=(200, 196, 180))
        else:
            for side in (0, 1):
                x0 = 0 if side == 0 else w
                wid = 30 + rng.randint(-6, 6)
                sgn = 1 if side == 0 else -1
                poly = [(x0, 0), (x0 + sgn * wid, 0), (x0 + sgn * (wid - 12), h // 2), (x0 + sgn * (wid + 4), h - 16), (x0, h - 16)]
                d.polygon(poly, fill=col)
                for k in range(3):
                    xk = x0 + sgn * (6 + k * 8)
                    d.line([xk, 0, xk + sgn * 3, h - 18], fill=tuple(int(c * 0.82) for c in col), width=2)
    # the sill, with something on it
    d.rectangle([0, h - 18, w, h - 1], fill=(198, 194, 180))
    d.line([0, h - 18, w, h - 18], fill=(150, 146, 134))
    thing = rng.choice(("plant", "bottle", "none", "ornament"))
    if thing == "plant":
        d.rectangle([20, h - 30, 34, h - 18], fill=(150, 90, 70)); d.ellipse([14, h - 46, 40, h - 28], fill=(88, 104, 70))
    elif thing == "bottle":
        d.rectangle([90, h - 40, 98, h - 18], fill=(110, 130, 120)); d.rectangle([92, h - 46, 96, h - 40], fill=(110, 130, 120))
    elif thing == "ornament":
        d.ellipse([60, h - 30, 74, h - 18], fill=(200, 190, 170))
    d.rectangle([0, 0, w - 1, h - 1], outline=(170, 166, 154))
    return fade(img, seed, 0.06)


def rug(seed, kind):
    w, h = 256, 160
    rng = random.Random(seed)
    if kind == "rag":
        img = Image.new("RGB", (w, h), (120, 100, 84)); d = ImageDraw.Draw(img)
        cols = [(140, 70, 60), (90, 100, 120), (160, 140, 100), (80, 90, 70), (150, 120, 110), (100, 80, 70)]
        for y in range(6, h - 6, 4):
            c = rng.choice(cols)
            d.line([6, y, w - 6, y + rng.randint(-1, 1)], fill=c, width=4)
        for x in (0, w - 6):
            for y in range(0, h, 4):
                d.line([x, y, x + 6, y + rng.randint(-1, 1)], fill=(190, 180, 160))
    elif kind == "oriental":
        img = Image.new("RGB", (w, h), (120, 46, 40)); d = ImageDraw.Draw(img)
        d.rectangle([10, 10, w - 11, h - 11], outline=(46, 40, 60), width=12)
        d.rectangle([28, 28, w - 29, h - 29], outline=(170, 140, 90), width=3)
        cx, cy = w // 2, h // 2
        d.polygon([(cx - 60, cy), (cx, cy - 40), (cx + 60, cy), (cx, cy + 40)], fill=(46, 40, 60))
        d.polygon([(cx - 36, cy), (cx, cy - 24), (cx + 36, cy), (cx, cy + 24)], fill=(170, 140, 90))
        for (x, y) in ((50, 50), (w - 50, 50), (50, h - 50), (w - 50, h - 50)):
            d.ellipse([x - 8, y - 8, x + 8, y + 8], fill=(170, 140, 90))
        # worn to the threads in the middle, where feet go
        a = np.asarray(img, dtype=np.float32)
        yy, xx = np.mgrid[0:h, 0:w]
        wear = np.exp(-(((xx - w * 0.45) / 70) ** 2 + ((yy - h * 0.55) / 40) ** 2)) * 0.45
        a = a * (1 - wear[..., None]) + np.array([150, 130, 110]) * wear[..., None]
        img = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))
    elif kind == "remnant":
        img = Image.new("RGB", (w, h), (108, 96, 80)); d = ImageDraw.Draw(img)
        for _ in range(900):
            x, y = rng.randrange(w), rng.randrange(h)
            d.point((x, y), fill=(96 + rng.randint(-10, 10), 86, 72))
        d.line([0, h - 3, w, h - 1], fill=(80, 70, 60), width=3)       # the unbound edge, fraying
    else:   # mat: a rubber-backed mat by a door or a sink
        img = Image.new("RGB", (w, h), (70, 74, 70)); d = ImageDraw.Draw(img)
        for x in range(12, w - 12, 8):
            d.line([x, 12, x, h - 12], fill=(84, 88, 84), width=3)
        d.rectangle([0, 0, w - 1, h - 1], outline=(50, 52, 50), width=6)
    return fade(img, seed, 0.12)


def frame_photo(seed, kind):
    """A framed photograph: a school portrait, a wedding, a group at a lake, an old soldier."""
    w, h = 96, 128
    rng = random.Random(seed)
    frame = rng.choice([(70, 50, 36), (160, 140, 100), (60, 60, 60), (190, 180, 160)])
    img = Image.new("RGB", (w, h), frame); d = ImageDraw.Draw(img)
    d.rectangle([7, 7, w - 8, h - 8], fill=(222, 216, 200))     # the mount
    bg = {"school": (96, 116, 150), "wedding": (200, 196, 186), "lake": (150, 170, 176), "soldier": (150, 140, 120)}[kind]
    x0, y0, x1, y1 = 14, 14, w - 15, h - 15
    d.rectangle([x0, y0, x1, y1], fill=bg)
    def person(cx, top, scale, shirt):
        d.ellipse([cx - 8 * scale, top, cx + 8 * scale, top + 18 * scale], fill=(206, 170, 140))
        d.chord([cx - 18 * scale, top + 18 * scale, cx + 18 * scale, top + 60 * scale], 180, 360, fill=shirt)
    if kind == "school":
        person((x0 + x1) // 2, y0 + 26, 1.4, (60, 70, 90))
    elif kind == "wedding":
        person((x0 + x1) // 2 - 13, y0 + 24, 1.1, (40, 40, 44)); person((x0 + x1) // 2 + 13, y0 + 28, 1.05, (240, 238, 232))
    elif kind == "lake":
        d.rectangle([x0, (y0 + y1) // 2 + 10, x1, y1], fill=(110, 130, 140))
        for k in range(4):
            person(x0 + 10 + k * 15, y0 + 40 + (k % 2) * 4, 0.6, rng.choice([(140, 60, 50), (60, 80, 120), (200, 190, 100)]))
    else:
        person((x0 + x1) // 2, y0 + 20, 1.3, (90, 96, 70))
        img = img.convert("L").convert("RGB"); d = ImageDraw.Draw(img)
    img = fade(img, seed, 0.1, yellow=0.4 if kind in ("soldier", "wedding") else 0.15)
    return img


def calendar(seed, title):
    w, h = 128, 192
    img = Image.new("RGB", (w, h), (236, 232, 220)); d = ImageDraw.Draw(img)
    d.rectangle([6, 6, w - 7, 86], fill=(120, 140, 150))
    d.polygon([(6, 86), (40, 40), (70, 70), (96, 30), (w - 7, 86)], fill=(90, 110, 100))
    f = font(13, True); box = d.textbbox((0, 0), title, font=f)
    d.text(((w - (box[2] - box[0])) / 2, 92), title, font=f, fill=(60, 50, 50))
    rng = random.Random(seed)
    for r in range(5):
        for c in range(7):
            x, y = 8 + c * 16, 112 + r * 15
            d.rectangle([x, y, x + 14, y + 13], outline=(170, 166, 156))
            if rng.random() < 0.12:
                d.line([x + 2, y + 6, x + 12, y + 8], fill=(40, 40, 120), width=2)       # writing in a square
    d.line([w // 2, 0, w // 2, 6], fill=(80, 80, 80))
    return fade(img, seed, 0.08)


def timetable(seed, line):
    """A railroad timetable, the folding kind, pinned up flat: Cody's."""
    w, h = 128, 192
    img = Image.new("RGB", (w, h), (232, 226, 206)); d = ImageDraw.Draw(img)
    d.rectangle([0, 0, w - 1, 30], fill=(40, 60, 110))
    f = font(10, True)
    d.text((6, 4), line, font=f, fill=(240, 236, 220))
    d.text((6, 16), "TIMETABLE", font=font(9), fill=(220, 214, 196))
    rng = random.Random(seed)
    for r in range(13):
        y = 38 + r * 11
        d.line([6, y + 9, w - 6, y + 9], fill=(200, 194, 176))
        d.rectangle([6, y + 2, 40, y + 6], fill=(110, 104, 96))
        for c in range(3):
            d.text((48 + c * 26, y), "%d:%02d" % (rng.randint(5, 11), rng.randrange(0, 60, 5)), font=font(8), fill=(50, 46, 44))
    # pencil ticks down the side
    for r in range(13):
        if rng.random() < 0.5:
            d.line([w - 10, 40 + r * 11, w - 6, 46 + r * 11], fill=(90, 90, 96), width=1)
    img = img.rotate(rng.uniform(-2.5, 2.5), resample=Image.BICUBIC, fillcolor=(0, 0, 0))
    return fade(img, seed, 0.1, yellow=0.15)


def train_poster(seed):
    w, h = 128, 192
    img = Image.new("RGB", (w, h), (214, 200, 160)); d = ImageDraw.Draw(img)
    d.rectangle([0, 120, w, h], fill=(110, 100, 90))
    for x in range(-10, w, 14):
        d.line([x, 150, x + 20, 190], fill=(80, 72, 66), width=3)
    d.rectangle([16, 72, 112, 128], fill=(60, 64, 70))
    d.rectangle([20, 60, 50, 74], fill=(60, 64, 70))
    d.rectangle([96, 76, 112, 104], fill=(240, 220, 140))
    for x in (30, 58, 86):
        d.ellipse([x - 12, 116, x + 12, 140], fill=(40, 40, 44))
    d.text((10, 10), "ASHBY", font=font(18, True), fill=(120, 40, 36))
    d.text((10, 32), "JUNCTION", font=font(14, True), fill=(120, 40, 36))
    return fade(img, seed, 0.12, yellow=0.2)


def drawing(seed):
    """A child's crayon drawing of a train, taped up, one corner come loose."""
    w, h = 128, 96
    img = Image.new("RGB", (w, h), (244, 242, 236)); d = ImageDraw.Draw(img)
    rng = random.Random(seed)
    for k in range(4):
        x = 10 + k * 28
        d.rectangle([x, 40, x + 24, 62], outline=(rng.choice([(200, 40, 40), (40, 80, 180), (40, 140, 60)])), width=2)
        d.ellipse([x + 3, 60, x + 11, 68], outline=(30, 30, 30), width=2); d.ellipse([x + 14, 60, x + 22, 68], outline=(30, 30, 30), width=2)
    d.line([0, 70, w, 72], fill=(110, 80, 60), width=2)
    d.ellipse([96, 6, 120, 30], outline=(230, 190, 40), width=3)
    d.polygon([(w - 14, 0), (w, 0), (w, 14)], fill=(200, 196, 186))           # the corner come loose
    d.rectangle([4, 0, 20, 5], fill=(226, 222, 200))                          # tape
    return fade(img, seed, 0.06)


def crucifix(seed):
    w, h = 64, 128
    img = Image.new("RGB", (w, h), (0, 0, 0)); d = ImageDraw.Draw(img)
    d.rectangle([0, 0, w, h], fill=(196, 188, 170))       # shows as a slightly cleaner patch of wall behind it
    d.rectangle([w // 2 - 5, 8, w // 2 + 5, h - 8], fill=(84, 58, 40))
    d.rectangle([10, 34, w - 10, 44], fill=(84, 58, 40))
    d.ellipse([w // 2 - 5, 36, w // 2 + 5, 48], fill=(200, 180, 120))
    d.line([w // 2, 48, w // 2, 90], fill=(200, 180, 120), width=4)
    d.line([w // 2 + 10, 20, w // 2 + 18, 60], fill=(110, 130, 80), width=3)  # a dried palm frond tucked behind
    return fade(img, seed, 0.1)


def mirror(seed):
    w, h = 96, 128
    img = Image.new("RGB", (w, h), (150, 120, 70)); d = ImageDraw.Draw(img)
    for y in range(8, h - 8):
        c = int(150 + 40 * (1 - y / h))
        d.line([8, y, w - 9, y], fill=(c - 10, c, c + 6))
    d.line([20, 20, 60, 70], fill=(214, 220, 222), width=3)
    for _ in range(30):                                   # the silvering going at the edges
        x, y = random.Random(seed + _).randrange(8, w - 8), random.Random(seed * 3 + _).choice((10, 12, h - 12, h - 10))
        d.ellipse([x - 3, y - 2, x + 3, y + 2], fill=(110, 100, 80))
    return fade(img, seed, 0.08)


def coat_hooks(seed, coats):
    """A board of hooks by the door with coats on it. coats: list of colours, None for an empty hook."""
    w, h = 256, 192
    img = Image.new("RGB", (w, h), (0, 0, 0)); d = ImageDraw.Draw(img)
    d.rectangle([0, 0, w, h], fill=(188, 182, 166))
    d.rectangle([8, 14, w - 9, 30], fill=(120, 94, 70))
    n = len(coats)
    for k, col in enumerate(coats):
        x = 24 + k * (w - 48) // max(1, n - 1) if n > 1 else w // 2
        d.rectangle([x - 2, 20, x + 2, 36], fill=(60, 60, 60))
        if col:
            dark = tuple(int(c * 0.75) for c in col)
            d.polygon([(x - 6, 34), (x + 6, 34), (x + 26, 70), (x + 22, h - 6), (x - 22, h - 4), (x - 26, 70)], fill=col)
            d.line([x, 40, x, h - 10], fill=dark, width=2)
            d.polygon([(x - 6, 34), (x + 6, 34), (x, 52)], fill=dark)
    return fade(img, seed, 0.08)


def mailboxes(seed, names):
    w, h = 256, 128
    img = Image.new("RGB", (w, h), (150, 140, 110)); d = ImageDraw.Draw(img)
    n = len(names)
    bw = (w - 16) // n
    for k, nm in enumerate(names):
        x = 8 + k * bw
        d.rectangle([x, 10, x + bw - 6, h - 12], fill=(170, 158, 120), outline=(90, 84, 66))
        d.rectangle([x + 6, 20, x + bw - 12, 30], fill=(60, 56, 46))
        d.rectangle([x + 8, 40, x + bw - 14, 54], fill=(226, 222, 206))
        if nm:
            f = font(9, True); box = d.textbbox((0, 0), nm, font=f)
            d.text((x + (bw - 6 - (box[2] - box[0])) / 2, 41), nm, font=f, fill=(40, 40, 40))
        d.ellipse([x + bw // 2 - 6, h - 34, x + bw // 2, h - 28], fill=(80, 76, 60))
    return fade(img, seed, 0.12)


def notice(seed, lines):
    w, h = 128, 176
    img = Image.new("RGB", (w, h), (238, 236, 228)); d = ImageDraw.Draw(img)
    d.text((10, 8), lines[0], font=font(12, True), fill=(40, 40, 40))
    for i, t in enumerate(lines[1:]):
        d.text((10, 30 + i * 14), t, font=font(9), fill=(60, 60, 60))
    for (x, y) in ((6, 4), (w - 10, 4)):
        d.rectangle([x, y, x + 6, y + 4], fill=(200, 60, 50))
    return fade(img, seed, 0.06)


def pictures():
    yield "home_pane_1", window_inside(401, "net")
    yield "home_pane_2", window_inside(402, "drape")
    yield "home_pane_3", window_inside(403, "net_drape")
    yield "home_pane_4", window_inside(404, "blind")
    yield "home_pane_5", window_inside(405, "bare")
    yield "home_rug_rag", rug(411, "rag")
    yield "home_rug_oriental", rug(412, "oriental")
    yield "home_rug_remnant", rug(413, "remnant")
    yield "home_rug_mat", rug(414, "mat")
    yield "home_photo_school", frame_photo(421, "school")
    yield "home_photo_wedding", frame_photo(422, "wedding")
    yield "home_photo_lake", frame_photo(423, "lake")
    yield "home_photo_soldier", frame_photo(424, "soldier")
    yield "home_calendar_feed", calendar(431, "TRI-COUNTY FEED")
    yield "home_calendar_church", calendar(432, "ST. BRIGID'S")
    yield "home_timetable_1", timetable(441, "CORBIN VALLEY")
    yield "home_timetable_2", timetable(442, "ASHBY JCT.")
    yield "home_train_poster", train_poster(443)
    yield "home_drawing_train", drawing(444)
    yield "home_crucifix", crucifix(451)
    yield "home_mirror", mirror(452)
    yield "home_hooks_brandt", coat_hooks(461, [(36, 44, 68), (90, 100, 70), None, (150, 60, 50)])   # Ray's navy parka first
    yield "home_hooks_1", coat_hooks(462, [(80, 70, 60), None, (60, 70, 90)])
    yield "home_hooks_2", coat_hooks(463, [(120, 40, 40), (70, 70, 70), (180, 170, 140), None])
    yield "home_mailboxes_garrow", mailboxes(471, ["1 HOOVER", "2 BRANDT", "3", "4 KOZAK"])
    yield "home_mailboxes_3", mailboxes(472, ["1", "2", "3"])
    yield "home_notice_rent", notice(481, ["NOTICE", "Rent due the 1st.", "No exceptions.", "Late fee $35", "after the 5th.", "", "Hall light is", "on a timer. Do", "not prop the", "street door.", "  - Mgmt"])


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    names = []
    for name, v in tiles():
        T.save_grey(name, v); names.append(name)
    for name, img in pictures():
        img.convert("RGB").save(OUT / (name + ".png")); names.append(name)
    cols = 8
    sheet = Image.new("RGB", (cols * 264, ((len(names) + cols - 1) // cols) * 264), (40, 40, 40))
    for i, n in enumerate(names):
        t = Image.open(OUT / (n + ".png")).convert("RGB"); t.thumbnail((256, 256))
        sheet.paste(t, ((i % cols) * 264 + 4, (i // cols) * 264 + 4))
    raw = T.ROOT / "Tools" / "Town" / "raw"; raw.mkdir(exist_ok=True)
    sheet.save(raw / "_home_tiles.jpg", quality=90)
    print("wrote", len(names), "to", OUT, "and", raw / "_home_tiles.jpg")


if __name__ == "__main__":
    main()
