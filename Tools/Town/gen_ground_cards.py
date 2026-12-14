"""Two see-through pictures for the ground (shortfall evaluations Q and R):
    python Tools/Town/gen_ground_cards.py      -> Assets/Town/Resources/TownTextures/wear_grass.png, wear_puddle.png
wear_grass: a tuft of November grass and dead stems on a clear ground, drawn blade by blade, bent, straw and grey-green,
            for crossed cards (the old tuft was three solid fans that read as crumpled cardboard cones).
wear_puddle: standing water as a soft-edged irregular patch, dark grey and a little lighter at the middle where it
             takes the sky, laid flat on the ground (the old puddle was a hard black octagon standing above it).
Both 256 px, the "wear_" name gives them the town's decal material.
"""
import math, random
from pathlib import Path
from PIL import Image, ImageDraw, ImageFilter
OUT = Path(__file__).resolve().parents[2] / "Assets" / "Town" / "Resources" / "TownTextures"
S = 256


def grass():
    rng = random.Random(11)
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for i in range(170):
        x0 = S / 2 + rng.gauss(0, S * 0.18)
        h = rng.uniform(0.35, 0.97) * S
        bend = rng.uniform(-0.35, 0.35) * h
        straw = rng.random() < 0.6
        col = (rng.randint(150, 190), rng.randint(130, 160), rng.randint(85, 110)) if straw else (rng.randint(105, 130), rng.randint(110, 135), rng.randint(80, 100))
        w = rng.uniform(1.5, 4.0)
        pts = []
        for k in range(9):
            t = k / 8
            pts.append((x0 + bend * t * t, S - 1 - h * t))
        for k in range(8):
            ww = max(1, int(round(w * (1 - k / 9))))
            d.line([pts[k], pts[k + 1]], fill=col + (255,), width=ww)
        if rng.random() < 0.25:                                  # a seed head on a dead stem
            hx, hy = pts[-1]
            d.ellipse([hx - 3, hy - 7, hx + 3, hy + 2], fill=(150, 130, 100, 255))
    im = im.filter(ImageFilter.SMOOTH)
    im.save(OUT / "wear_grass.png")


def puddle():
    rng = random.Random(23)
    mask = Image.new("L", (S, S), 0)
    d = ImageDraw.Draw(mask)
    pts = []
    for i in range(24):
        a = i * 2 * math.pi / 24
        r = S * 0.36 * (0.75 + 0.35 * rng.random()) * (1 + 0.15 * math.sin(3 * a + 1.3))
        pts.append((S / 2 + math.cos(a) * r, S / 2 + math.sin(a) * r * 0.8))
    d.polygon(pts, fill=255)
    mask = mask.filter(ImageFilter.GaussianBlur(9))
    im = Image.new("RGBA", (S, S))
    px = im.load(); m = mask.load()
    for y in range(S):
        for x in range(S):
            a = m[x, y]
            c = math.hypot(x - S / 2, (y - S / 2) * 1.2) / (S * 0.4)
            v = int(48 + 26 * max(0.0, 1 - c))                    # dark water, lighter in the middle where it holds the sky
            px[x, y] = (v, v + 2, v + 6, int(a * 0.85))
    im.save(OUT / "wear_puddle.png")


def goldenrod():
    """Goldenrod gone to seed: straight brown stalks to the top of the card, each with a grey-buff plume bent to one side."""
    rng = random.Random(37)
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    for i in range(34):
        x0 = S / 2 + rng.gauss(0, S * 0.2)
        h = rng.uniform(0.55, 0.98) * S
        lean = rng.uniform(-0.12, 0.12) * h
        col = (rng.randint(88, 112), rng.randint(70, 86), rng.randint(52, 64))
        top = (x0 + lean, S - 1 - h)
        d.line([(x0, S - 1), top], fill=col + (255,), width=rng.choice([2, 2, 3]))
        side = rng.choice([-1, 1])
        for k in range(rng.randint(5, 9)):                          # the plume: short arching sprays off the top third
            t = rng.uniform(0.0, 0.3)
            sx, sy = top[0] - lean * t, top[1] + h * t
            ex, ey = sx + side * rng.uniform(6, 20), sy + rng.uniform(-4, 10)
            c2 = (rng.randint(150, 178), rng.randint(140, 160), rng.randint(115, 130), 255)
            d.line([(sx, sy), (ex, ey)], fill=c2, width=rng.choice([3, 4, 5]))
        for k in range(rng.randint(2, 5)):                          # a few dead leaves down the stalk
            t = rng.uniform(0.35, 0.9)
            lx, ly = x0 + lean * (1 - t), S - 1 - h * (1 - t)
            d.line([(lx, ly), (lx + rng.choice([-1, 1]) * rng.uniform(5, 11), ly + rng.uniform(2, 8))], fill=(80, 64, 48, 255), width=2)
    im = im.filter(ImageFilter.SMOOTH)
    im.save(OUT / "wear_goldenrod.png")

def twigs_dense():
    """The far woods' crown card (shortfall evaluations U and V: the old card's haze had straight polygon edges that
    showed against the sky): a crown mass built from soft blobs broken by fine noise, so its edge is ragged all round
    and fades to nothing well inside the card; dark twigs drawn over it, a trunk fork at the foot."""
    rng = random.Random(53)
    big = S * 2
    mass = Image.new("L", (big, big), 0)
    d = ImageDraw.Draw(mass)
    for _ in range(60):
        cx, cy = rng.gauss(big * 0.5, big * 0.15), rng.gauss(big * 0.42, big * 0.14)
        r = rng.uniform(0.05, 0.14) * big
        d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=rng.randint(120, 220))
    mass = mass.filter(ImageFilter.GaussianBlur(big * 0.03))
    noise = Image.effect_noise((big, big), 90).filter(ImageFilter.GaussianBlur(2))
    m, nz = mass.load(), noise.load()
    out = Image.new("RGBA", (big, big), (0, 0, 0, 0))
    o = out.load()
    for y in range(big):
        for x in range(big):
            edge = min(x, y, big - 1 - x, big - 1 - y) / (big * 0.12)
            a = m[x, y] * min(1.0, edge) + (nz[x, y] - 128) * 0.9
            a = 0 if a < 70 else min(235, int((a - 70) * 1.6))
            if a:
                v = rng.randint(52, 70)
                o[x, y] = (v, v - 4, v - 8, a)
    dd = ImageDraw.Draw(out)
    for _ in range(140):                                     # twigs through and beyond the mass, ragging the edge further
        x0, y0 = rng.gauss(big * 0.5, big * 0.16), rng.gauss(big * 0.45, big * 0.16)
        ang = rng.uniform(0, math.tau); ln = rng.uniform(0.03, 0.09) * big
        dd.line([(x0, y0), (x0 + math.cos(ang) * ln, y0 + math.sin(ang) * ln)], fill=(48, 42, 38, 230), width=rng.choice([1, 2]))
    dd.line([(big * 0.5, big - 1), (big * 0.5, big * 0.7)], fill=(44, 38, 34, 255), width=7)
    out = out.resize((S, S), Image.LANCZOS)
    out.save(OUT / "twigs_dense.png")

def foam():
    """Broken water below the dam: a grey-white band with a ragged, soft edge and streaks trailing off it, for a long
    card laid on the water (shortfall evaluations W and X: the white water was hard white triangles)."""
    rng = random.Random(71)
    im = Image.new("L", (S, S), 0)
    d = ImageDraw.Draw(im)
    for _ in range(220):
        x, y = rng.uniform(0, S), rng.gauss(S * 0.3, S * 0.09)
        rr = rng.uniform(4, 14)
        d.ellipse([x - rr, y - rr * 0.6, x + rr, y + rr * 0.6], fill=rng.randint(120, 230))
    for _ in range(40):
        x = rng.uniform(0, S); y0 = rng.uniform(S * 0.3, S * 0.45); y1 = y0 + rng.uniform(S * 0.2, S * 0.5)
        d.line([(x, y0), (x + rng.uniform(-6, 6), y1)], fill=rng.randint(50, 110), width=rng.choice([2, 3, 4]))
    im = im.filter(ImageFilter.GaussianBlur(2.5))
    px = im.load()
    out = Image.new("RGBA", (S, S))
    o = out.load()
    for y in range(S):
        fade = max(0.0, 1.0 - max(0, y - S * 0.35) / (S * 0.6))
        for x in range(S):
            a = int(px[x, y] * fade)
            v = 200 + (px[x, y] >> 4)
            o[x, y] = (v - 12, v - 6, v, a)
    out.save(OUT / "wear_foam.png")



grass(); puddle(); goldenrod(); twigs_dense(); foam()
print("wrote", OUT / "wear_grass.png", OUT / "wear_puddle.png")
