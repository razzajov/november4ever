"""Lettered pictures for the town, drawn here so the words are spelled right: faded painted advertisements for
blank brick walls (ghost_N), lit signs for shop windows (neon_*), and the posters that carry words.

    python Tools/Town/gen_signs.py            # writes into Assets/Town/Resources/TownTextures
    NF_TOWN_TEX_OUT=<folder> overrides where they go, as in gen_textures.py.

Ghost and neon pictures have transparency and are drawn with the Town/Decal shader. Nothing here names a real brand.
"""
import os, random
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageChops

ROOT = Path(__file__).resolve().parents[2]
OUT = Path(os.environ.get("NF_TOWN_TEX_OUT") or ROOT / "Assets" / "Town" / "Resources" / "TownTextures")
FONTS = Path("C:/Windows/Fonts")
SLAB, FAT, SERIF, PLAIN = "RockwellNova-ExtraBold.ttf", "impact.ttf", "georgiab.ttf", "arialbd.ttf"


def font(name, size):
    try:
        return ImageFont.truetype(str(FONTS / name), size)
    except OSError:
        return ImageFont.truetype(str(FONTS / "arialbd.ttf"), size)


def fit(draw, text, name, width, height):
    size = height
    while size > 8:
        f = font(name, size)
        box = draw.textbbox((0, 0), text, font=f)
        if box[2] - box[0] <= width and box[3] - box[1] <= height:
            return f
        size -= 2
    return font(name, 8)


def centred(draw, text, f, cx, cy, fill):
    box = draw.textbbox((0, 0), text, font=f)
    draw.text((cx - (box[0] + box[2]) / 2, cy - (box[1] + box[3]) / 2), text, font=f, fill=fill)


def blotches(size, seed, scale):
    rnd = random.Random(seed)
    small = Image.new("L", (max(2, size[0] // scale), max(2, size[1] // scale)))
    small.putdata([rnd.randint(0, 255) for _ in range(small.size[0] * small.size[1])])
    return small.resize(size, Image.BICUBIC)


# name: (ground colour or None, letter colour, [(text, font, share of height)], seed)
GHOSTS = {
    "ghost_1": ((36, 52, 66), (226, 220, 200), [("KESSLER'S", SLAB, 0.42), ("HARDWARE  PAINT  GLASS", FAT, 0.22)], 1),
    "ghost_2": (None, (232, 228, 214), [("FURNITURE", SERIF, 0.44), ("EASY TERMS", SLAB, 0.24)], 2),
    "ghost_3": ((120, 44, 36), (236, 226, 196), [("5c CIGARS", FAT, 0.46), ("CANDY  SODA  NEWS", SLAB, 0.2)], 3),
    "ghost_4": (None, (230, 226, 212), [("GARAGE", FAT, 0.5), ("TIRES  BATTERIES", SLAB, 0.2)], 4),
    "ghost_5": ((30, 30, 32), (228, 208, 120), [("HOTEL", SLAB, 0.46), ("ROOMS BY THE WEEK", SERIF, 0.2)], 5),
    "ghost_6": ((208, 200, 178), (40, 40, 44), [("HARLAN MILLS", SERIF, 0.3), ("SAVINGS & LOAN", SLAB, 0.26), ("EST. 1911", SERIF, 0.14)], 6),
}


def ghost(name):
    ground, ink, lines, seed = GHOSTS[name]
    w, h = 512, 256
    img = Image.new("RGB", (w, h), ground or ink)
    paint = Image.new("L", (w, h), 0)
    d = ImageDraw.Draw(paint)
    if ground:
        d.rectangle([4, 4, w - 5, h - 5], fill=150)
        d.rectangle([14, 14, w - 15, h - 15], outline=235, width=4)
    letters = Image.new("L", (w, h), 0)
    dl = ImageDraw.Draw(letters)
    total = sum(s for _, _, s in lines) + 0.08 * (len(lines) - 1)
    y = h * (1 - total) / 2
    for text, fname, share in lines:
        f = fit(dl, text, fname, w - 70, int(h * share))
        centred(dl, text, f, w / 2, y + h * share / 2, 255)
        y += h * (share + 0.08)
    if ground:
        img.paste(Image.new("RGB", (w, h), ink), mask=letters)
        paint = ImageChops.lighter(paint, letters.point(lambda v: v * 235 // 255))
    else:
        paint = letters.point(lambda v: v * 225 // 255)
    # Weather: big patches worn right off, fine grain everywhere, mortar lines showing through.
    big = blotches((w, h), seed, 48).point(lambda v: 40 if v < 50 else min(255, 40 + (v - 50) * 4))
    fine = blotches((w, h), seed + 50, 3).point(lambda v: 120 + v // 2)
    mortar = Image.new("L", (w, h), 255)
    dm = ImageDraw.Draw(mortar)
    for row in range(0, h, 11):
        dm.line([0, row, w, row], fill=90, width=2)
        for x in range((row // 11 % 2) * 16, w, 32):
            dm.line([x, row, x, row + 11], fill=110, width=2)
    for layer in (big, fine, mortar):
        paint = ImageChops.multiply(paint, layer)
    paint = paint.point(lambda v: v * 200 // 255)
    img.putalpha(paint)
    return img


# name: (size, [(text, font, colour, share)], frame colour or None)
NEONS = {
    "neon_open": ((256, 128), [("OPEN", PLAIN, (255, 70, 60), 0.62)], (80, 150, 255)),
    "neon_beer": ((256, 128), [("COLD BEER", PLAIN, (255, 190, 70), 0.5)], None),
    "neon_lotto": ((256, 128), [("LOTTO", PLAIN, (110, 255, 150), 0.56)], (255, 90, 200)),
    "neon_eat": ((256, 128), [("EAT", PLAIN, (255, 90, 70), 0.7)], None),
    "neon_wash": ((256, 128), [("WASH", PLAIN, (120, 200, 255), 0.6)], (255, 255, 255)),
}


def neon(name):
    (w, h), lines, frame = NEONS[name]
    tube = Image.new("RGBA", (w, h), (0, 0, 0, 0))
    d = ImageDraw.Draw(tube)
    if frame:
        d.rounded_rectangle([14, 14, w - 15, h - 15], radius=20, outline=frame + (255,), width=5)
    y = h * (1 - sum(s for *_, s in lines)) / 2
    for text, fname, colour, share in lines:
        f = fit(d, text, fname, w - 64, int(h * share))
        box = d.textbbox((0, 0), text, font=f)
        pos = (w / 2 - (box[0] + box[2]) / 2, y + h * share / 2 - (box[1] + box[3]) / 2)
        d.text(pos, text, font=f, fill=(0, 0, 0, 0), stroke_width=4, stroke_fill=colour + (255,))
        d.text(pos, text, font=f, fill=(0, 0, 0, 0))                  # hollow letters: a tube round the outline
        y += h * share
    # Punch the insides back out, then add the glow.
    alpha = tube.getchannel("A")
    inner = Image.new("L", (w, h), 0)
    di = ImageDraw.Draw(inner)
    y = h * (1 - sum(s for *_, s in lines)) / 2
    for text, fname, colour, share in lines:
        f = fit(di, text, fname, w - 64, int(h * share))
        box = di.textbbox((0, 0), text, font=f)
        di.text((w / 2 - (box[0] + box[2]) / 2, y + h * share / 2 - (box[1] + box[3]) / 2), text, font=f, fill=255)
        y += h * share
    alpha = ImageChops.subtract(alpha, inner.filter(ImageFilter.MinFilter(3)))
    tube.putalpha(alpha)
    glow = tube.filter(ImageFilter.GaussianBlur(7))
    glow.putalpha(glow.getchannel("A").point(lambda v: min(255, v * 2)))
    out = Image.alpha_composite(glow, tube)
    core = Image.new("RGBA", (w, h), (255, 255, 255, 0))
    core.putalpha(alpha.filter(ImageFilter.MinFilter(3)).point(lambda v: v * 170 // 255))
    return Image.alpha_composite(out, core)


def board(size, ground, frame, title, title_colour, rows, ink, seed, title_font=SLAB, row_font=PLAIN):
    w, h = size
    img = Image.new("RGB", size, frame)
    d = ImageDraw.Draw(img)
    d.rectangle([10, 10, w - 11, h - 11], fill=ground)
    f = fit(d, title, title_font, w - 50, int(h * 0.15))
    centred(d, title, f, w / 2, 22 + h * 0.08, title_colour)
    top = 30 + h * 0.17
    step = (h - top - 22) / max(1, len(rows))
    rf = font(row_font, int(min(step * 0.62, h * 0.075)))
    for i, row in enumerate(rows):
        left, right = row if isinstance(row, tuple) else (row, "")
        y = top + i * step
        d.text((28, y), left, font=rf, fill=ink)
        if right:
            box = d.textbbox((0, 0), right, font=rf)
            d.text((w - 28 - (box[2] - box[0]), y), right, font=rf, fill=ink)
    grime = blotches(size, seed, 24).point(lambda v: 215 + v * 40 // 255)
    return ImageChops.multiply(img, Image.merge("RGB", (grime, grime, grime)))


def posters():
    yield "poster_menu", board((256, 256), (24, 26, 26), (92, 60, 36), "TODAY", (236, 232, 220), [
        "MEATLOAF PLATE", "OPEN FACE TURKEY", "PATTY MELT", "GRILLED CHEESE", "SOUP OF THE DAY", "PIE  -  ASK", "COFFEE  -  FREE REFILL"],
        (226, 224, 214), 11, row_font=FAT)
    yield "poster_prices", board((256, 256), (236, 234, 224), (170, 30, 30), "WASH-O-MAT", (170, 30, 30), [
        "WASHERS TAKE QUARTERS", "DRYERS TAKE QUARTERS", "CHANGE AT THE MACHINE", "NO DYEING", "DO NOT OVERLOAD", "NOT RESPONSIBLE FOR", "ITEMS LEFT OVERNIGHT"],
        (30, 60, 130), 12)
    yield "poster_beer", board((256, 256), (232, 226, 206), (50, 40, 30), "COLD BEER", (40, 36, 32), [
        "", "ON TAP", "", "NO TABS", "AFTER MIDNIGHT"], (120, 30, 24), 13, row_font=SLAB)


def chainlink():
    """One tile of wire mesh, see-through between the wires. Tiles both ways."""
    big = 512
    img = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    d = ImageDraw.Draw(img)
    step = big // 8
    for k in range(-8, 17):
        d.line([k * step, 0, k * step + big, big], fill=(150, 154, 152, 255), width=9)
        d.line([k * step, 0, k * step - big, big], fill=(132, 136, 136, 255), width=9)
    return img.resize((128, 128), Image.LANCZOS)


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    made = []
    chainlink().save(OUT / "chainlink.png"); made.append("chainlink")
    for name in GHOSTS:
        ghost(name).save(OUT / (name + ".png")); made.append(name)
    for name in NEONS:
        neon(name).save(OUT / (name + ".png")); made.append(name)
    for name, img in posters():
        img.save(OUT / (name + ".png")); made.append(name)
    # A sheet to look at, over brick red so the see-through ones read.
    tiles = [Image.open(OUT / (n + ".png")).convert("RGBA") for n in made]
    sheet = Image.new("RGB", (4 * 520, ((len(tiles) + 3) // 4) * 270), (112, 62, 50))
    for i, t in enumerate(tiles):
        t.thumbnail((512, 256))
        sheet.paste(t, ((i % 4) * 520 + 4, (i // 4) * 270 + 4), t)
    raw = ROOT / "Tools" / "Town" / "raw"; raw.mkdir(exist_ok=True)
    sheet.save(raw / "_signs.jpg", quality=88)
    print("wrote", len(made), "pictures to", OUT, "and", raw / "_signs.jpg")


if __name__ == "__main__":
    main()
