"""The Millrace's own surfaces and pictures, drawn by hand like gen_tiles.py, after two reference photographs
(Docs/LookPass/refs): Jack's Bar on Pittsburgh's South Side for the outside, the Broadalbin Hotel bar for the room.

    python Tools/Town/gen_bar.py              # writes into Assets/Town/Resources/TownTextures
    NF_TOWN_TEX_OUT=<folder> overrides where they go.

Tiles (glassblock, tin, paintboard) are pale and neutral; TownPalette tints them. Pictures carry their own colour.
"""
import math, os, random
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(os.environ.get("NF_TOWN_TEX_OUT") or ROOT / "Assets" / "Town" / "Resources" / "TownTextures")
S = 256
FONTS = ["C:/Windows/Fonts/arialbd.ttf", "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf",
         "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf"]
SERIF = ["C:/Windows/Fonts/timesbd.ttf", "/usr/share/fonts/truetype/liberation/LiberationSerif-Bold.ttf",
         "/usr/share/fonts/truetype/dejavu/DejaVuSerif-Bold.ttf"]


def font(size, names=FONTS):
    for n in names:
        try:
            return ImageFont.truetype(n, size)
        except OSError:
            pass
    return ImageFont.load_default()


def centred(d, cx, cy, text, f, fill):
    b = d.textbbox((0, 0), text, font=f)
    d.text((cx - (b[0] + b[2]) / 2, cy - (b[1] + b[3]) / 2), text, font=f, fill=fill)


def noise(seed, cells, size=S):
    rng = np.random.default_rng(seed)
    g = np.tile(rng.random((cells, cells)).astype(np.float32), (3, 3))
    img = Image.fromarray((g * 255).astype(np.uint8)).resize((size * 3, size * 3), Image.BICUBIC)
    return np.asarray(img, dtype=np.float32)[size:2 * size, size:2 * size] / 255 * 2 - 1


def grain(seed, amount, shape):
    return (np.random.default_rng(seed).random(shape).astype(np.float32) * 2 - 1) * amount


def save_grey(name, v):
    Image.fromarray((np.clip(v, 0, 1) * 255).astype(np.uint8)).convert("RGB").save(OUT / (name + ".png"))


def dirty(img, seed, amount=0.06, blotch=0.07):
    """Grain and uneven grime over a finished picture, so nothing is one flat colour."""
    a = np.asarray(img.convert("RGB"), dtype=np.float32) / 255
    h, w = a.shape[:2]
    n = np.asarray(Image.fromarray(((noise(seed, 5) + 1) * 127).astype(np.uint8)).resize((w, h), Image.BICUBIC), dtype=np.float32) / 127 - 1
    a = a * (1 + n[..., None] * blotch) + grain(seed + 1, amount, (h, w))[..., None]
    out = Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8))
    if img.mode == "RGBA":
        out.putalpha(img.getchannel("A"))
    return out


# ---- tiles ----

def glassblock():
    """Four by four glass blocks, 0.8 m to the tile: pale wavy glass in light mortar, a few gone cloudy."""
    rng = random.Random(41)
    big = 4
    img = Image.new("L", (S * big, S * big), 150)
    d = ImageDraw.Draw(img)
    cell = S * big // 4
    for r in range(4):
        for c in range(4):
            x0, y0 = c * cell + 10, r * cell + 10
            x1, y1 = x0 + cell - 20, y0 + cell - 20
            tone = 205 + rng.randint(-14, 12) - (26 if rng.random() < 0.15 else 0)
            d.rounded_rectangle((x0, y0, x1, y1), 14, fill=tone)
            d.rounded_rectangle((x0 + 16, y0 + 16, x1 - 16, y1 - 16), 10, outline=tone - 30, width=6)
            for k in range(5):      # the ribbed, wavy face
                yy = y0 + 34 + k * (cell - 88) / 4
                pts = [(x0 + 28 + i * (cell - 76) / 12, yy + math.sin(i * 1.1 + k + c) * 6) for i in range(13)]
                d.line(pts, fill=tone + (22 if k % 2 else -22), width=7)
            d.line((x0 + 22, y0 + 24, x0 + 22, y1 - 30), fill=min(255, tone + 34), width=5)
    img = img.filter(ImageFilter.GaussianBlur(2.2)).resize((S, S), Image.LANCZOS)
    v = np.asarray(img, dtype=np.float32) / 255 + noise(7, 3) * 0.05 + grain(8, 0.02, (S, S))
    save_grey("glassblock", v)


def tin():
    """Pressed-tin ceiling, two panels by two, 1.2 m to the tile: a raised border, a diamond and a boss in each."""
    big = 4
    n = S * big
    cell = n // 2
    img = Image.new("L", (n, n), 196)
    d = ImageDraw.Draw(img)
    for r in range(2):
        for c in range(2):
            x0, y0 = c * cell, r * cell
            d.rectangle((x0, y0, x0 + cell, y0 + cell), outline=120, width=10)                       # the seam
            d.rectangle((x0 + 30, y0 + 30, x0 + cell - 30, y0 + cell - 30), outline=232, width=12)   # raised border
            d.rectangle((x0 + 44, y0 + 44, x0 + cell - 44, y0 + cell - 44), outline=150, width=8)
            m = cell // 2
            dia = [(x0 + m, y0 + 78), (x0 + cell - 78, y0 + m), (x0 + m, y0 + cell - 78), (x0 + 78, y0 + m)]
            d.polygon(dia, outline=228)
            d.line(dia + [dia[0]], fill=228, width=12)
            inner = [(x0 + m, y0 + 130), (x0 + cell - 130, y0 + m), (x0 + m, y0 + cell - 130), (x0 + 130, y0 + m)]
            d.line(inner + [inner[0]], fill=150, width=9)
            d.ellipse((x0 + m - 44, y0 + m - 44, x0 + m + 44, y0 + m + 44), fill=226, outline=140, width=8)
            d.ellipse((x0 + m - 16, y0 + m - 16, x0 + m + 16, y0 + m + 16), fill=160)
            for cx, cy in ((x0 + 86, y0 + 86), (x0 + cell - 86, y0 + 86), (x0 + 86, y0 + cell - 86), (x0 + cell - 86, y0 + cell - 86)):
                d.ellipse((cx - 20, cy - 20, cx + 20, cy + 20), fill=222, outline=146, width=6)
    img = img.filter(ImageFilter.GaussianBlur(3)).resize((S, S), Image.LANCZOS)
    v = np.asarray(img, dtype=np.float32) / 255
    v = 0.78 + (v - 0.78) * 0.45                                                     # under many coats of paint
    v = v + noise(21, 4) * 0.07 + noise(22, 2) * 0.05 + grain(23, 0.025, (S, S))     # decades of smoke, unevenly
    save_grey("tin", v)


def paintboard():
    """Painted plywood sheets, 2.4 m to the tile so each sheet is 1.2 m: seams, grooves, flaking, nail heads."""
    rng = random.Random(77)
    v = np.full((S, S), 0.83, dtype=np.float32)
    v += noise(31, 3) * 0.06 + noise(32, 9) * 0.035
    for sheet in range(2):
        v[:, sheet * 128:(sheet + 1) * 128] += rng.uniform(-0.035, 0.035)        # sheets painted in different years
    for x in range(0, S, 16):
        v[:, x] -= 0.05 if x % 128 else 0.0
    for x in (0, 128):
        v[:, x:x + 2] = 0.52
        v[:, (x + 2) % S] += 0.05
    img = Image.fromarray((np.clip(v, 0, 1) * 255).astype(np.uint8))
    d = ImageDraw.Draw(img)
    for _ in range(26):                                                         # flakes down to old paint and bare wood
        x, y = rng.randrange(S), rng.randrange(S)
        w, h = rng.randint(1, 4), rng.randint(2, 8)
        d.ellipse((x, y, x + w, y + h), fill=rng.choice((176, 184, 226, 230)))
    for x in (6, 122, 134, 250):
        for y in range(10, S, 41):
            d.point((x, y + rng.randint(-2, 2)), fill=110)
    for _ in range(7):                                                          # long runs of dirt
        x = rng.randrange(S)
        y = rng.randrange(S)
        d.line((x, y, x + rng.randint(-1, 1), y + rng.randint(30, 90)), fill=178, width=1)
    v = np.asarray(img.filter(ImageFilter.GaussianBlur(0.5)), dtype=np.float32) / 255 + grain(33, 0.02, (S, S))
    save_grey("paintboard", v)


# ---- pictures ----

GREEN = (38, 58, 48)
NEONS = [(232, 70, 60), (70, 150, 235), (240, 196, 70), (90, 220, 130), (236, 120, 190), (240, 240, 232)]


def glow(base, layer, radius):
    """Adds a lit layer and its halo to a dark picture."""
    halo = layer.filter(ImageFilter.GaussianBlur(radius))
    a = np.asarray(base, dtype=np.float32) + np.asarray(halo, dtype=np.float32) * 0.9 + np.asarray(layer, dtype=np.float32)
    return Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))


def neon_sign(d, rng, x0, y0, x1, y1):
    """One beer sign: a ring, a word bar, a bottle or a framed word, in tube colours."""
    col = rng.choice(NEONS)
    other = rng.choice(NEONS)
    kind = rng.randrange(5)
    cx, cy, w, h = (x0 + x1) / 2, (y0 + y1) / 2, x1 - x0, y1 - y0
    if kind == 0:
        r = min(w, h) / 2 - 3
        d.ellipse((cx - r, cy - r, cx + r, cy + r), outline=col, width=5)
        centred(d, cx, cy, rng.choice(("ALE", "BEER", "LITE")), font(int(r * 0.62)), other)
    elif kind == 1:
        d.rounded_rectangle((x0 + 3, y0 + h * 0.2, x1 - 3, y1 - h * 0.2), 10, outline=col, width=5)
        centred(d, cx, cy, rng.choice(("COLD BEER", "ON TAP", "LAGER", "DRAFT")), font(int(h * 0.26)), other)
    elif kind == 2:
        d.rounded_rectangle((cx - w * 0.13, y0 + h * 0.34, cx + w * 0.13, y1 - 4), 6, outline=col, width=5)
        d.line((cx - w * 0.05, y0 + h * 0.34, cx - w * 0.05, y0 + 5, cx + w * 0.05, y0 + 5, cx + w * 0.05, y0 + h * 0.34), fill=col, width=5)
        d.arc((x0 + 3, y0 + h * 0.3, x1 - 3, y1 + h * 0.3), 200, 340, fill=other, width=4)
    elif kind == 3:
        centred(d, cx, cy - h * 0.14, rng.choice(("KEG", "OLD", "HARLAN", "STAG")), font(int(h * 0.36), SERIF), col)
        centred(d, cx, cy + h * 0.24, rng.choice(("CITY", "MILL", "PILS", "BREW")), font(int(h * 0.28)), other)
        d.line((x0 + 6, y1 - 6, x1 - 6, y1 - 6), fill=col, width=4)
    else:
        pts = [(x0 + 6, cy), (cx, y0 + 6), (x1 - 6, cy), (cx, y1 - 6), (x0 + 6, cy)]
        d.line(pts, fill=col, width=5)
        centred(d, cx, cy, rng.choice(("BAR", "POOL", "OPEN")), font(int(h * 0.26)), other)


def bar_window(name, seed):
    """A long round-ended window in a dark green surround, black inside and crowded with beer signs, as at Jack's."""
    rng = random.Random(seed)
    W, H = 1024, 512
    img = Image.new("RGB", (W, H), GREEN)
    d = ImageDraw.Draw(img)
    d.rectangle((0, 0, W - 1, H - 1), outline=(24, 38, 32), width=10)
    box = (44, 44, W - 44, H - 44)
    d.rounded_rectangle(box, (H - 88) // 2, fill=(14, 13, 15))
    lit = Image.new("RGB", (W, H), (0, 0, 0))
    ld = ImageDraw.Draw(lit)
    n = 4
    x = 150
    for i in range(n):
        w = rng.randint(150, 200)
        y0 = rng.randint(96, 150)
        if rng.random() < 0.8:      # one in five is dark: unplugged, or the tube went
            neon_sign(ld, rng, x, y0, x + w, y0 + rng.randint(190, 250))
        x += w + rng.randint(8, 34)
    mask = Image.new("L", (W, H), 0)
    ImageDraw.Draw(mask).rounded_rectangle(box, (H - 88) // 2, fill=255)
    lit = Image.composite(lit, Image.new("RGB", (W, H), (0, 0, 0)), mask)
    halo = Image.composite(lit.filter(ImageFilter.GaussianBlur(26)), Image.new("RGB", (W, H), (0, 0, 0)), mask)
    a = np.asarray(img, dtype=np.float32) + np.asarray(halo, dtype=np.float32) * 0.8 + np.asarray(lit.filter(ImageFilter.GaussianBlur(1.5)), dtype=np.float32)
    img = Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))
    d = ImageDraw.Draw(img)
    for i in range(1, 5):           # mullions, dark against the signs
        xx = 44 + i * (W - 88) // 5
        d.line((xx, 44, xx, H - 44), fill=(26, 30, 28), width=9)
    d.rounded_rectangle(box, (H - 88) // 2, outline=(20, 30, 26), width=14)
    d.rounded_rectangle((36, 36, W - 36, H - 36), (H - 72) // 2, outline=(60, 84, 70), width=4)
    # a sky-grey smear of reflection and the dirt along the bottom
    refl = Image.new("L", (W, H), 0)
    ImageDraw.Draw(refl).polygon([(120, 60), (420, 60), (250, 440), (60, 440)], fill=34)
    img = Image.composite(Image.new("RGB", (W, H), (150, 158, 160)), img, Image.composite(refl.filter(ImageFilter.GaussianBlur(30)), Image.new("L", (W, H), 0), mask))
    img = dirty(img.resize((512, 256), Image.LANCZOS), seed)
    img.save(OUT / (name + ".png"))


def bar_window_inside():
    """The same window from the stools: grey daylight through dirty glass, the backs of the signs and their flex."""
    rng = random.Random(5)
    W, H = 1024, 512
    img = Image.new("RGB", (W, H), (44, 33, 26))
    d = ImageDraw.Draw(img)
    box = (44, 44, W - 44, H - 44)
    sky = Image.new("RGB", (W, H), (150, 154, 150))
    sd = ImageDraw.Draw(sky)
    sd.rectangle((0, 300, W, H), fill=(104, 104, 100))          # the street and the far kerb
    sd.rectangle((0, 286, W, 300), fill=(122, 122, 118))
    mask = Image.new("L", (W, H), 0)
    ImageDraw.Draw(mask).rounded_rectangle(box, (H - 88) // 2, fill=255)
    img = Image.composite(sky.filter(ImageFilter.GaussianBlur(5)), img, mask)
    d = ImageDraw.Draw(img)
    x = 150
    for i in range(4):
        w = rng.randint(150, 200)
        y0 = rng.randint(96, 150)
        h = rng.randint(190, 250)
        d.rounded_rectangle((x + 10, y0 + 10, x + w - 10, y0 + h - 10), 16, outline=(34, 30, 30), width=9)
        d.rectangle((x + w * 0.3, y0 + h - 22, x + w * 0.7, y0 + h + 4), fill=(30, 28, 28))     # transformer
        d.line((x + w * 0.5, y0 + h, x + w * 0.5 + rng.randint(-30, 30), H - 50), fill=(26, 24, 24), width=4)
        d.line((x + w * 0.5, y0 + 10, x + w * 0.5, 50), fill=(40, 38, 38), width=2)             # chain
        x += w + rng.randint(8, 34)
    for i in range(1, 5):
        xx = 44 + i * (W - 88) // 5
        d.line((xx, 44, xx, H - 44), fill=(36, 28, 22), width=10)
    d.rounded_rectangle(box, (H - 88) // 2, outline=(30, 22, 18), width=16)
    img = dirty(img.resize((512, 256), Image.LANCZOS), 6, 0.05, 0.12)
    img.save(OUT / "win_bar_in.png")


def bar_door():
    """The street door: dark green, a small diamond light, a brass kick plate gone dull, the paint worn round the handle."""
    W, H = 256, 512
    img = Image.new("RGB", (W, H), (36, 56, 46))
    d = ImageDraw.Draw(img)
    d.rectangle((0, 0, W - 1, H - 1), outline=(22, 34, 28), width=8)
    d.rectangle((26, 30, W - 26, 230), outline=(26, 42, 34), width=5)
    d.rectangle((26, 262, W - 26, H - 96), outline=(26, 42, 34), width=5)
    cx, cy = W // 2, 128
    d.polygon([(cx, cy - 58), (cx + 40, cy), (cx, cy + 58), (cx - 40, cy)], fill=(22, 20, 20), outline=(120, 104, 60))
    d.polygon([(cx, cy - 40), (cx + 10, cy - 18), (cx - 16, cy + 6)], fill=(170, 80, 50))      # the glow of the room
    d.rectangle((14, H - 84, W - 14, H - 12), fill=(112, 98, 62), outline=(70, 62, 40), width=3)
    d.ellipse((W - 78, 250, W - 22, 320), fill=(52, 66, 58))                                    # worn by hands
    d.rounded_rectangle((W - 56, 240, W - 40, 330), 6, fill=(128, 116, 78), outline=(60, 52, 34))
    d.rectangle((40, 346, 150, 392), fill=(206, 198, 170))                                      # a notice
    f = font(15)
    centred(d, 95, 360, "NO ONE", f, (40, 36, 34))
    centred(d, 95, 378, "UNDER 21", f, (40, 36, 34))
    for y in range(H - 80, H - 16, 7):
        d.line((20, y, W - 20, y + random.Random(y).randint(-3, 3)), fill=(96, 84, 54), width=1)
    dirty(img.resize((128, 256), Image.LANCZOS), 9, 0.05, 0.10).save(OUT / "door_bar.png")


def framed(name, seed, draw, frame=(46, 34, 26), mat=(196, 186, 160), size=(256, 256)):
    """A picture behind glass in a dark wood frame, faded and a little fly-specked."""
    W, H = size[0] * 2, size[1] * 2
    img = Image.new("RGB", (W, H), frame)
    d = ImageDraw.Draw(img)
    d.rectangle((0, 0, W - 1, H - 1), outline=(26, 20, 16), width=6)
    d.rectangle((30, 30, W - 30, H - 30), fill=mat, outline=(24, 18, 14), width=4)
    draw(img, d, (62, 62, W - 62, H - 62))
    refl = Image.new("L", (W, H), 0)
    ImageDraw.Draw(refl).polygon([(W * 0.55, 30), (W * 0.8, 30), (W * 0.45, H - 30), (W * 0.2, H - 30)], fill=26)
    img = Image.composite(Image.new("RGB", (W, H), (230, 230, 220)), img, refl.filter(ImageFilter.GaussianBlur(12)))
    dirty(img.resize(size, Image.LANCZOS), seed, 0.04, 0.08).save(OUT / (name + ".png"))


def mill_photo(img, d, box):
    """The paper mill in its good years: sheds, a stack, the millrace in front. Sepia."""
    x0, y0, x1, y1 = box
    d.rectangle(box, fill=(176, 160, 128))
    d.rectangle((x0, y0 + (y1 - y0) * 0.62, x1, y1 - 44), fill=(120, 106, 84))
    for i, (a, b, h) in enumerate(((0.05, 0.4, 0.3), (0.36, 0.62, 0.42), (0.6, 0.95, 0.26))):
        bx0, bx1 = x0 + (x1 - x0) * a, x0 + (x1 - x0) * b
        top = y0 + (y1 - y0) * (0.62 - h)
        d.rectangle((bx0, top, bx1, y0 + (y1 - y0) * 0.62), fill=(98, 84, 66))
        for k in range(int((bx1 - bx0) // 26)):
            for r in range(int(((y1 - y0) * h) // 34)):
                d.rectangle((bx0 + 8 + k * 26, top + 10 + r * 34, bx0 + 20 + k * 26, top + 30 + r * 34), fill=(150, 136, 108))
    sx = x0 + (x1 - x0) * 0.5
    d.polygon([(sx - 10, y0 + 30), (sx + 10, y0 + 30), (sx + 16, y0 + (y1 - y0) * 0.24), (sx - 16, y0 + (y1 - y0) * 0.24)], fill=(88, 74, 58))
    d.ellipse((sx - 4, y0 + 2, sx + 70, y0 + 40), fill=(196, 182, 152))
    d.rectangle((x0, y1 - 44, x1, y1), fill=(196, 186, 160))
    centred(d, (x0 + x1) / 2, y1 - 22, "HARLAN PAPER CO.  1926", font(22, SERIF), (70, 58, 44))


def league(img, d, box):
    """The bowling league, some year in the seventies: two rows of men, the colour gone orange."""
    x0, y0, x1, y1 = box
    d.rectangle(box, fill=(150, 112, 84))
    d.rectangle((x0, y0, x1, y0 + (y1 - y0) * 0.3), fill=(126, 96, 78))
    rng = random.Random(3)
    for row in range(2):
        n = 6 - row
        for i in range(n):
            cx = x0 + (x1 - x0) * (i + 0.5 + row * 0.5) / 6
            cy = y0 + (y1 - y0) * (0.34 + row * 0.22)
            shirt = rng.choice(((170, 150, 110), (120, 64, 54), (84, 92, 110)))
            d.rectangle((cx - 24, cy + 18, cx + 24, cy + 110), fill=shirt)
            d.ellipse((cx - 15, cy - 14, cx + 15, cy + 20), fill=(196, 150, 122))
            d.pieslice((cx - 16, cy - 18, cx + 16, cy + 10), 180, 360, fill=rng.choice(((60, 44, 34), (90, 76, 60), (150, 140, 128))))
    d.rectangle((x0, y1 - 40, x1, y1), fill=(206, 196, 168))
    centred(d, (x0 + x1) / 2, y1 - 20, "MILLRACE KEGLERS  '74", font(20), (60, 48, 40))


def beer_mirror(img, d, box):
    """A brewery mirror: gilt lettering on dark glass, the silvering going at the edges."""
    x0, y0, x1, y1 = box
    d.rectangle(box, fill=(52, 60, 58))
    d.rectangle((x0 + 10, y0 + 10, x1 - 10, y1 - 10), outline=(170, 140, 70), width=5)
    cx = (x0 + x1) / 2
    centred(d, cx, y0 + (y1 - y0) * 0.26, "CORBIN", font(60, SERIF), (196, 164, 84))
    centred(d, cx, y0 + (y1 - y0) * 0.5, "Lager", font(64, SERIF), (206, 70, 56))
    centred(d, cx, y0 + (y1 - y0) * 0.76, "ON DRAUGHT", font(30), (196, 164, 84))
    rng = random.Random(11)
    for _ in range(60):
        x, y = rng.choice((rng.randint(x0, x0 + 40), rng.randint(x1 - 40, x1))), rng.randint(y0, y1)
        d.ellipse((x, y, x + rng.randint(2, 9), y + rng.randint(2, 9)), fill=(30, 34, 34))


def chalkboard(img, d, box):
    """What is on, in chalk, mostly rubbed out and written over."""
    x0, y0, x1, y1 = box
    d.rectangle((x0 - 32, y0 - 32, x1 + 32, y1 + 32), fill=(34, 44, 40))
    rng = random.Random(8)
    for _ in range(18):
        x, y = rng.randint(x0 - 20, x1 - 60), rng.randint(y0 - 20, y1)
        d.ellipse((x, y, x + rng.randint(60, 160), y + rng.randint(14, 40)), fill=(48, 58, 54))
    lines = ["DRAFT   1.50", "BOTTLE  2.00", "SHOT+BEER 3", "POOL  .50", "THURS  DARTS", "NO TABS  -HANK"]
    f = font(40)
    for i, t in enumerate(lines):
        d.text((x0 - 6 + rng.randint(-6, 8), y0 - 14 + i * (y1 - y0 + 30) / 6 + rng.randint(-4, 4)), t, font=f, fill=(212, 212, 200) if i != 5 else (220, 190, 110))


def backbar():
    """A length of back bar: three shelves of bottles against a mirror gone grey, in a dark wood surround."""
    rng = random.Random(19)
    W, H = 1024, 512
    img = Image.new("RGB", (W, H), (52, 36, 26))
    d = ImageDraw.Draw(img)
    d.rectangle((22, 22, W - 22, H - 12), fill=(96, 104, 104))
    for i in range(40):                                                 # the silvering, and the room in it
        x = rng.randint(22, W - 60)
        d.rectangle((x, 22, x + rng.randint(20, 120), H - 12), fill=(96 + rng.randint(-10, 14),) * 2 + (104 + rng.randint(-10, 10),))
    img = img.filter(ImageFilter.GaussianBlur(9))
    d = ImageDraw.Draw(img)
    cols = [(88, 52, 26), (40, 70, 44), (150, 110, 50), (190, 190, 180), (60, 40, 30), (120, 40, 34), (30, 44, 70), (170, 150, 90)]
    for row, base in enumerate((176, 336, 496)):
        d.rectangle((22, base - 6, W - 22, base + 8), fill=(40, 28, 20))
        x = 34 + rng.randint(0, 20)
        while x < W - 60:
            if rng.random() < 0.12:
                x += rng.randint(30, 70)                                # a gap where one was finished
                continue
            w, h = rng.randint(22, 34), rng.randint(84, 128)
            col = rng.choice(cols)
            neck = rng.randint(7, 11)
            d.rectangle((x, base - 6 - h * 0.62, x + w, base - 6), fill=col)
            d.polygon([(x, base - 6 - h * 0.62), (x + w, base - 6 - h * 0.62), (x + w / 2 + neck / 2, base - 6 - h * 0.8), (x + w / 2 - neck / 2, base - 6 - h * 0.8)], fill=col)
            d.rectangle((x + w / 2 - neck / 2, base - 6 - h, x + w / 2 + neck / 2, base - 6 - h * 0.8), fill=col)
            d.rectangle((x + w / 2 - neck / 2, base - 6 - h, x + w / 2 + neck / 2, base - h), fill=(30, 26, 24))
            if rng.random() < 0.75:
                lab = rng.choice(((214, 204, 176), (190, 60, 50), (40, 40, 44), (206, 176, 80)))
                d.rectangle((x + 2, base - 6 - h * 0.5, x + w - 2, base - 6 - h * 0.18), fill=lab)
            d.line((x + 3, base - 6 - h * 0.6, x + 3, base - 10), fill=tuple(min(255, c + 50) for c in col), width=2)
            x += w + rng.randint(3, 12)
    d.rectangle((0, 0, W - 1, H - 1), outline=(34, 24, 18), width=22)
    d.line((W // 2, 0, W // 2, H), fill=(40, 28, 20), width=16)
    d.rectangle((W // 2 + 40, 60, W // 2 + 150, 110), fill=(150, 160, 130))      # the first dollar, taped up
    d.rectangle((70, 40, 250, 104), fill=(206, 198, 170))
    centred(d, 160, 72, "NO CREDIT", font(28), (60, 40, 34))
    img = Image.blend(img, img.convert("L").convert("RGB"), 0.45).point(lambda v: int(v * 0.8))          # dim, dusty, smoked
    dirty(img.resize((512, 256), Image.LANCZOS), 20, 0.04, 0.1).save(OUT / "shelf_backbar.png")


def dartboard():
    W = 512
    img = Image.new("RGB", (W, W), (58, 44, 34))
    d = ImageDraw.Draw(img)
    rng = random.Random(4)
    for x in range(0, W, 64):
        d.line((x, 0, x, W), fill=(44, 33, 26), width=3)
    c = W // 2
    d.ellipse((c - 216, c - 216, c + 216, c + 216), fill=(24, 22, 22))
    for i in range(20):
        a0 = i * 18 - 9
        d.pieslice((c - 180, c - 180, c + 180, c + 180), a0, a0 + 18, fill=(28, 26, 26) if i % 2 else (196, 184, 150))
        d.pieslice((c - 180, c - 180, c + 180, c + 180), a0, a0 + 18, outline=(120, 120, 120))
    for r, w in ((180, 12), (112, 12)):
        for i in range(20):
            a0 = i * 18 - 9
            d.arc((c - r, c - r, c + r, c + r), a0, a0 + 18, fill=(150, 44, 40) if i % 2 else (50, 110, 70), width=w)
    d.ellipse((c - 26, c - 26, c + 26, c + 26), fill=(50, 110, 70))
    d.ellipse((c - 11, c - 11, c + 11, c + 11), fill=(150, 44, 40))
    for _ in range(140):            # years of misses in the backboard
        a, r = rng.random() * 6.28, rng.randint(200, 250)
        d.point((c + math.cos(a) * r, c + math.sin(a) * r), fill=(20, 16, 14))
    dirty(img.resize((256, 256), Image.LANCZOS), 12, 0.05, 0.1).save(OUT / "poster_darts.png")


def notice():
    """A sheet taped to the steel door, as at Jack's: printed once, rained on since."""
    img = Image.new("RGB", (256, 256), (214, 176, 96))
    d = ImageDraw.Draw(img)
    centred(d, 128, 60, "DELIVERIES", font(34), (50, 40, 30))
    centred(d, 128, 104, "RING BELL", font(34), (50, 40, 30))
    centred(d, 128, 164, "upstairs is", font(26), (60, 48, 36))
    centred(d, 128, 198, "PRIVATE", font(34), (120, 40, 34))
    for x, y in ((0, 0), (216, 0), (0, 226), (216, 226)):
        d.rectangle((x, y, x + 40, y + 30), fill=(196, 190, 170))
    dirty(img.resize((128, 128), Image.LANCZOS), 14, 0.05, 0.14).save(OUT / "poster_bar_notice.png")


def light_decals():
    """Painted light and painted wear, see-through: the warm pool under a lamp, neon haze on plaster, a floor worn dark."""
    yy, xx = np.mgrid[0:S, 0:S].astype(np.float32)
    rr = np.sqrt((xx - S / 2) ** 2 + (yy - S / 2) ** 2) / (S / 2)
    fall = np.clip(1 - rr, 0, 1) ** 1.8
    pool = np.zeros((S, S, 4), dtype=np.float32)
    pool[..., 0], pool[..., 1], pool[..., 2] = 255, 208, 138
    pool[..., 3] = fall * 255 * 0.34
    Image.fromarray(pool.astype(np.uint8), "RGBA").save(OUT / "neon_pool.png")
    haze = np.zeros((S, S, 4), dtype=np.float32)
    haze[..., 0], haze[..., 1], haze[..., 2] = 96, 120, 255
    haze[..., 3] = fall * 255 * 0.42
    Image.fromarray(haze.astype(np.uint8), "RGBA").save(OUT / "neon_haze.png")
    lamp = np.zeros((S, S, 4), dtype=np.float32)
    lamp[..., 0], lamp[..., 1], lamp[..., 2] = 255, 226, 170
    lamp[..., 3] = np.clip(fall ** 1.6 * 1.25, 0, 1) * 255 * 0.8
    Image.fromarray(lamp.astype(np.uint8), "RGBA").save(OUT / "neon_lamp.png")
    for k, (lines, seed) in enumerate(((("COLD BEER TO GO",), 61), (("POOL - DARTS",), 62)), 1):
        img = Image.new("RGBA", (1024, 128), (0, 0, 0, 0))
        dd = ImageDraw.Draw(img)
        centred(dd, 512, 60, lines[0], font(84, SERIF), (206, 170, 70, 255))
        a = np.asarray(img, dtype=np.float32)
        flake = np.asarray(Image.fromarray(((noise(seed, 24) + 1) * 127).astype(np.uint8)).resize((1024, 128), Image.BICUBIC), dtype=np.float32) / 255
        a[..., 3] *= np.clip(flake * 2.2 - 0.35, 0.12, 1) * 0.8
        Image.fromarray(a.astype(np.uint8), "RGBA").resize((512, 64), Image.LANCZOS).save(OUT / ("ghost_bar_%d.png" % k))
    n = (noise(51, 6) + 1) / 2 * 0.6 + (noise(52, 14) + 1) / 2 * 0.4
    edge = np.clip(1 - np.maximum(np.abs(xx - S / 2), np.abs(yy - S / 2)) / (S / 2), 0, 1)
    wear = np.zeros((S, S, 4), dtype=np.float32)
    wear[..., 0], wear[..., 1], wear[..., 2] = 40, 30, 24
    wear[..., 3] = np.clip(edge * 3.2, 0, 1) * np.clip(n * 1.5 - 0.25, 0, 1) * 255 * 0.5
    Image.fromarray(wear.astype(np.uint8), "RGBA").save(OUT / "wear_floor.png")


def sheet(names):
    raw = ROOT / "Tools" / "Town" / "raw"
    raw.mkdir(exist_ok=True)
    tiles = [Image.open(OUT / (n + ".png")).convert("RGB") for n in names]
    W = sum(max(256, t.width) + 8 for t in tiles)
    out = Image.new("RGB", (W, 272), (40, 40, 40))
    x = 4
    for t in tiles:
        t = t.resize((int(t.width * 256 / t.height), 256)) if t.height != 256 else t
        out.paste(t, (x, 8))
        x += max(256, t.width) + 8
    out.save(raw / "_bar.jpg", quality=88)
    return raw / "_bar.jpg"


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    glassblock(); tin(); paintboard()
    bar_window("win_bar_1", 101); bar_window("win_bar_2", 202); bar_window_inside(); bar_door()
    framed("poster_bar_mill", 1, mill_photo)
    framed("poster_bar_league", 2, league)
    framed("poster_bar_mirror", 3, beer_mirror, frame=(120, 96, 50), mat=(40, 46, 44))
    framed("poster_bar_board", 4, chalkboard, frame=(92, 70, 48), mat=(34, 44, 40))
    dartboard(); notice(); backbar(); light_decals()
    names = ["glassblock", "tin", "paintboard", "win_bar_1", "win_bar_2", "win_bar_in", "door_bar", "poster_bar_mill",
             "poster_bar_league", "poster_bar_mirror", "poster_bar_board", "poster_darts", "poster_bar_notice", "shelf_backbar"]
    print("wrote", len(names), "to", OUT, "and", sheet(names))


if __name__ == "__main__":
    main()
