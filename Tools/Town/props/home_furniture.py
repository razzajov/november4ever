"""Furniture for the locals' homes, built by hand like furniture.py: beds, kitchens, chairs that do not match,
recliners gone shiny on the arms, the oxygen concentrator by Walt's chair, the salon chair in Linda's kitchen.

    python Tools/Town/props/home_furniture.py [out_dir] [names...]       (with the bpy module: pip install bpy)
    "C:/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b -P Tools/Town/props/home_furniture.py -- [out_dir] [names...]

References are in Docs/HomeRefs (refs.md says which photo each piece follows). Nothing here is new and nothing is
clean: veneer worn through at the edges, cushions sat flat, a quilt pulled up crooked. Front faces +Y, origin on the
floor in the middle. A name ending _1, _2 ... is a variant of one piece (the town kit picks between them by place).
Writes <out_dir>/<name>.fbx and .png, and a check picture to Tools/Town/props/out/furniture/<name>.png.
"""
import math, random, sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import furniture as F
from furniture import Canvas, Mesh, rgb

R = random.Random


# ---------------------------------------------------------------- pictures

def wood(A, key, base, seed, px=(64, 64), grain=0.06, knots=1, grime=0.25):
    """Veneer or old pine: long grain lines, a knot or two, darker where hands go."""
    for suffix, k in (("", 1.0), (".t", 1.07), (".s", 0.84)):
        c = Canvas(px[0], px[1], rgb(base, k))
        r = R(seed)
        for i in range(int(px[1] * 0.8)):
            y = r.random()
            c.line([(0, y), (1, y + r.uniform(-0.03, 0.03))], rgb(base, k * r.uniform(1 - grain * 2, 1 + grain)), 1)
        for _ in range(knots):
            x, y = r.random(), r.random()
            c.ellipse(x - 0.04, y - 0.015, x + 0.04, y + 0.015, rgb(base, k * 0.7))
        A.add(key + suffix, c.finish(5, grime=grime, seed=seed + len(suffix), edge=0.25))


def fabric(A, key, base, seed, pattern="plain", accent=None, px=64, grime=0.3, worn=0.0):
    """Upholstery and bedding. pattern: plain, plaid, floral, stripe, check, quilt. worn: a shiny flattened patch."""
    accent = accent or rgb(base, 0.7)
    for suffix, k in (("", 1.0), (".t", 1.06), (".s", 0.82)):
        b = rgb(base, k)
        c = Canvas(px, px, b)
        r = R(seed)
        if pattern == "plaid":
            for i in range(6):
                t = i / 6 + r.uniform(0, 0.03)
                c.rect(t, 0, t + 0.06, 1, rgb(accent, k))
                c.rect(0, t, 1, t + 0.06, rgb(accent, k * 0.9))
                c.line([(t + 0.1, 0), (t + 0.1, 1)], rgb(b, 1.25), 1)
        elif pattern == "stripe":
            for i in range(8):
                c.rect(i / 8, 0, i / 8 + 0.04, 1, rgb(accent, k))
        elif pattern == "check":
            for i in range(8):
                for j in range(8):
                    if (i + j) % 2 == 0:
                        c.rect(i / 8, j / 8, (i + 1) / 8, (j + 1) / 8, rgb(accent, k))
        elif pattern == "floral":
            for _ in range(26):
                x, y = r.random(), r.random()
                for a in range(5):
                    dx, dy = 0.03 * math.cos(a * 1.26), 0.03 * math.sin(a * 1.26)
                    c.ellipse(x + dx - 0.02, y + dy - 0.02, x + dx + 0.02, y + dy + 0.02, rgb(accent, k * r.uniform(0.9, 1.1)))
                c.ellipse(x - 0.012, y - 0.012, x + 0.012, y + 0.012, rgb((200, 180, 90), k))
                c.line([(x, y + 0.03), (x + 0.04, y + 0.08)], rgb((80, 100, 60), k), 1)
        elif pattern == "quilt":
            cols = [accent, rgb(base, 1.15), (150, 120, 96), (110, 128, 140), (170, 150, 110)]
            for i in range(6):
                for j in range(6):
                    c.rect(i / 6, j / 6, (i + 1) / 6, (j + 1) / 6, rgb(r.choice(cols), k))
                    c.groove(i / 6, j / 6, (i + 1) / 6, (j + 1) / 6, rgb(base, k))
        if worn:
            c.ellipse(0.25, 0.3, 0.75, 0.8, rgb(b, 1 + worn))
        A.add(key + suffix, c.finish(6, grime=grime, seed=seed + 3 + len(suffix)))


def drawers(A, key, base, rows, cols=1, seed=0, knob=(150, 130, 90), px=(96, 64), doors=False):
    """A drawer or cupboard front: grooves round each panel, a knob or pull, wear round the pulls."""
    c = Canvas(px[0], px[1], base)
    r = R(seed)
    for j in range(rows):
        for i in range(cols):
            x0, x1 = 0.03 + i * 0.94 / cols, 0.03 + (i + 1) * 0.94 / cols - 0.02
            y0, y1 = 0.04 + j * 0.92 / rows, 0.04 + (j + 1) * 0.92 / rows - 0.03
            c.panel(x0, y0, x1, y1, rgb(base, r.uniform(0.96, 1.04)), k=0.05)
            cx, cy = ((x1 - 0.06) if (doors and i % 2 == 0) else (x0 + 0.06) if doors else (x0 + x1) / 2), (y0 + 0.12 if doors else (y0 + y1) / 2)
            c.ellipse(cx - 0.05, cy - 0.08, cx + 0.05, cy + 0.08, rgb(base, 0.8))       # hand-worn round the pull
            c.circle(cx, cy, 2.2, knob)
    A.add(key, c.finish(5, grime=0.35, seed=seed + 1, edge=0.3))


def books(A, key, seed, px=(128, 96), rows=4):
    """Shelves of spines: mostly paperbacks, a few leaning, gaps, a stack lying down."""
    c = Canvas(px[0], px[1], (60, 46, 34))
    r = R(seed)
    cols = [(120, 40, 36), (40, 60, 90), (190, 170, 120), (60, 90, 60), (200, 196, 180), (150, 110, 60), (90, 50, 70), (30, 30, 34)]
    for j in range(rows):
        y0, y1 = j / rows + 0.02, (j + 1) / rows - 0.03
        x = 0.02
        while x < 0.97:
            if r.random() < 0.08:
                x += r.uniform(0.04, 0.12); continue
            w = r.uniform(0.018, 0.04)
            h = r.uniform(0.6, 0.95) * (y1 - y0)
            col = r.choice(cols)
            c.rect(x, y1 - h, x + w, y1, col)
            c.line([(x + w * 0.5, y1 - h + 0.01), (x + w * 0.5, y1 - h + 0.03)], rgb(col, 1.4), 1)
            x += w + 0.002
        c.rect(0, y1, 1, y1 + 0.03, (88, 66, 46))
    A.add(key, c.finish(4, grime=0.2, seed=seed + 1))


# ---------------------------------------------------------------- pieces

def _legs(m, x, y, h, key, t=0.035, inset=0.04):
    for sx in (-1, 1):
        for sy in (-1, 1):
            cx, cy = sx * (x - inset), sy * (y - inset)
            m.box(cx - t / 2, cy - t / 2, 0, cx + t / 2, cy + t / 2, h, key)


def _bed(A, w, d, quilt, frame, seed, metal=False, rumpled=0.6):
    """A bed with the covers pulled up crooked over a hump, pillows not quite square."""
    m = Mesh(A)
    r = R(seed)
    hb = 0.95 if not metal else 0.9
    if metal:
        for x in (-w / 2, w / 2 - 0.03):
            m.cyl("z", (x + 0.015, -d / 2 + 0.02, 0), 0.016, 0, hb, 6, "frame", caps=(False, True))
            m.cyl("z", (x + 0.015, d / 2 - 0.02, 0), 0.016, 0, 0.6, 6, "frame", caps=(False, True))
        for z in (0.35, hb - 0.05, hb - 0.3):
            m.cyl("x", (0, -d / 2 + 0.02, z), 0.012, -w / 2, w / 2, 6, "frame", caps=(False, False))
        for z in (0.35, 0.55):
            m.cyl("x", (0, d / 2 - 0.02, z), 0.012, -w / 2, w / 2, 6, "frame", caps=(False, False))
        for i in range(1, 6):
            x = -w / 2 + i * w / 6
            m.cyl("z", (x, -d / 2 + 0.02, 0), 0.008, 0.35, hb - 0.05, 5, "frame", caps=(False, False))
    else:
        m.box(-w / 2, -d / 2, 0, w / 2, -d / 2 + 0.05, hb, "frame", front="headboard")
        m.box(-w / 2, d / 2 - 0.05, 0, w / 2, d / 2, 0.5, "frame")
        m.box(-w / 2, -d / 2 + 0.05, 0.12, -w / 2 + 0.03, d / 2 - 0.05, 0.3, "frame")
        m.box(w / 2 - 0.03, -d / 2 + 0.05, 0.12, w / 2, d / 2 - 0.05, 0.3, "frame")
    m.box(-w / 2 + 0.03, -d / 2 + 0.05, 0.22, w / 2 - 0.03, d / 2 - 0.05, 0.42, "mattress")
    # the covers: a profile along the bed with a hump where someone left them, hanging over the sides
    hump = rumpled * 0.12
    zs = [0.43, 0.47 + hump * 0.4, 0.5 + hump, 0.48 + hump * 0.6, 0.47, 0.46]
    ys = [-d / 2 + 0.45, -d / 2 + 0.7, -d / 2 + 1.0, -d / 2 + 1.3, d / 2 - 0.25, d / 2 - 0.02]
    pts = [(ys[0], 0.4)] + list(zip(ys, zs)) + [(ys[-1], 0.25)]
    pts = [(y, z) for y, z in pts]
    xa, xb = -w / 2 - 0.02 + r.uniform(-0.03, 0.03), w / 2 + 0.02 + r.uniform(-0.03, 0.03)
    m.profile(xa, xb, [(y, z) for y, z in reversed(pts)], "quilt", cap="quilt.s")
    # sheet turned down at the top, pillows
    m.box(-w / 2 + 0.02, -d / 2 + 0.4, 0.42, w / 2 - 0.02, -d / 2 + 0.5, 0.46, "sheet")
    np_ = 2 if w > 1.2 else 1
    for i in range(np_):
        cx = (i - (np_ - 1) / 2) * w / 2 + r.uniform(-0.04, 0.04)
        m.profile(cx - min(0.3, w / 2 - 0.08), cx + min(0.3, w / 2 - 0.08), [(-d / 2 + 0.38, 0.42), (-d / 2 + 0.36, 0.5), (-d / 2 + 0.24, 0.55), (-d / 2 + 0.1, 0.5), (-d / 2 + 0.08, 0.42)], "sheet")
    return m


def bed_double_1(A):
    """Flowered quilt over a sag, a dark veneer headboard: Deb's, Dot's, the Novaks'."""
    wood(A, "frame", (92, 62, 42), 101)
    drawers(A, "headboard", (96, 64, 44), 1, 3, seed=102, px=(128, 48))
    fabric(A, "quilt", (176, 150, 140), 103, "floral", accent=(150, 80, 84))
    fabric(A, "mattress", (210, 204, 190), 104, "stripe", accent=(170, 176, 190))
    fabric(A, "sheet", (214, 212, 200), 105)
    return _bed(A, 1.4, 2.0, "quilt", "frame", 106)


def bed_double_2(A):
    """A pieced quilt someone's mother made, a plain pine bed."""
    wood(A, "frame", (150, 116, 78), 111)
    wood(A, "headboard", (146, 112, 74), 112, px=(128, 48))
    fabric(A, "quilt", (120, 110, 96), 113, "quilt", accent=(140, 60, 50))
    fabric(A, "mattress", (210, 204, 190), 114, "stripe", accent=(170, 176, 190))
    fabric(A, "sheet", (200, 200, 190), 115)
    return _bed(A, 1.4, 2.0, "quilt", "frame", 116, rumpled=0.9)


def bed_single_1(A):
    """A white iron bed with a plaid blanket: a back bedroom, a care-home hand-me-down."""
    F.Atlas.plain(A, "frame", (204, 200, 186), grime=0.5)
    fabric(A, "quilt", (70, 86, 70), 121, "plaid", accent=(140, 50, 44))
    fabric(A, "mattress", (210, 204, 190), 122, "stripe", accent=(170, 176, 190))
    fabric(A, "sheet", (206, 204, 194), 123)
    return _bed(A, 0.95, 1.95, "quilt", "frame", 124, metal=True)


def bed_single_2(A):
    """A boy's bed, navy comforter kicked half off."""
    wood(A, "frame", (120, 86, 56), 131)
    wood(A, "headboard", (118, 84, 54), 132, px=(96, 48))
    fabric(A, "quilt", (46, 58, 92), 133, "stripe", accent=(70, 84, 120))
    fabric(A, "mattress", (210, 204, 190), 134, "stripe", accent=(170, 176, 190))
    fabric(A, "sheet", (190, 192, 186), 135)
    return _bed(A, 0.95, 1.95, "quilt", "frame", 136, rumpled=1.0)


def bunk_bed(A):
    """Two pine bunks for two brothers in one small room; a ladder at the foot."""
    wood(A, "frame", (150, 112, 70), 141)
    fabric(A, "low", (46, 58, 92), 142, "stripe", accent=(70, 84, 120))
    fabric(A, "high", (120, 40, 40), 143, "plaid", accent=(40, 40, 50))
    fabric(A, "mattress", (210, 204, 190), 144, "stripe", accent=(170, 176, 190))
    m = Mesh(A)
    w, d, H = 0.98, 2.0, 1.62
    for x in (-w / 2, w / 2 - 0.06):
        for y in (-d / 2, d / 2 - 0.06):
            m.box(x, y, 0, x + 0.06, y + 0.06, H, "frame")
    for z0 in (0.18, 1.08):
        m.box(-w / 2, -d / 2, z0, w / 2, d / 2, z0 + 0.06, "frame", top="mattress")
        m.box(-w / 2 + 0.04, -d / 2 + 0.06, z0 + 0.06, w / 2 - 0.04, d / 2 - 0.06, z0 + 0.2, "mattress")
    m.profile(-w / 2 + 0.02, w / 2 - 0.02, [(d / 2 - 0.08, 0.38), (d / 2 - 0.08, 0.27), (-d / 2 + 0.5, 0.27), (-d / 2 + 0.5, 0.42), (-0.1, 0.46)], "low")
    m.profile(-w / 2 + 0.02, w / 2 - 0.02, [(d / 2 - 0.08, 1.28), (d / 2 - 0.08, 1.17), (-d / 2 + 0.5, 1.17), (-d / 2 + 0.5, 1.33), (0.2, 1.36)], "high")
    for z in (1.4, 1.55):
        m.box(-w / 2, -d / 2, z, w / 2, -d / 2 + 0.04, z + 0.06, "frame")
        m.box(w / 2 - 0.04, -d / 2, z, w / 2, d / 2 - 0.5, z + 0.06, "frame")
    for z in (0.35, 0.6, 0.85):
        m.box(w / 2 - 0.02, d / 2 - 0.45, z, w / 2 + 0.03, d / 2 - 0.1, z + 0.04, "frame")
    return m


def dresser(A):
    """A six-drawer veneer dresser, one drawer pull gone, the top worn pale."""
    wood(A, "body", (104, 70, 46), 151)
    drawers(A, "front", (100, 68, 44), 3, 2, seed=152)
    m = Mesh(A)
    m.box(-0.6, -0.24, 0.06, 0.6, 0.24, 0.84, "body", front="front")
    m.box(-0.62, -0.26, 0.84, 0.62, 0.26, 0.87, "body")
    _legs(m, 0.6, 0.24, 0.06, "body", 0.05, 0.03)
    return m


def wardrobe(A):
    """A freestanding wardrobe, doors that do not quite shut."""
    wood(A, "body", (110, 76, 50), 161)
    drawers(A, "front", (108, 74, 48), 1, 2, seed=162, px=(96, 160), doors=True)
    m = Mesh(A)
    m.box(-0.5, -0.29, 0.08, 0.5, 0.29, 1.92, "body", front="front")
    m.box(-0.53, -0.31, 1.92, 0.53, 0.31, 1.98, "body")
    m.box(-0.5, -0.29, 0, 0.5, 0.29, 0.08, "body")
    return m


def nightstand(A):
    """A bedside table with a drawer, a cup ring on top."""
    wood(A, "body", (98, 66, 44), 171)
    drawers(A, "front", (96, 64, 42), 2, seed=172, px=(48, 48))
    m = Mesh(A)
    m.box(-0.22, -0.2, 0.08, 0.22, 0.2, 0.58, "body", front="front")
    _legs(m, 0.22, 0.2, 0.08, "body", 0.035, 0.02)
    return m


def _counter(A, top, door, seed):
    fabric(A, "top", top, seed, "check" if seed % 2 else "plain", accent=rgb(top, 0.9), grime=0.2)
    drawers(A, "doors", door, 2, 2, seed=seed + 1, px=(96, 96), doors=True)
    drawers(A, "drawer", door, 1, 2, seed=seed + 2, px=(96, 24))
    F.Atlas.plain(A, "kick", (40, 36, 34))


def kitchen_base(A):
    """A run of base cupboards: dark oak-look doors, a laminate top with a burn mark."""
    _counter(A, (196, 186, 160), (96, 64, 40), 181)
    m = Mesh(A)
    m.box(-0.6, -0.3, 0, 0.6, 0.26, 0.1, "kick")
    m.box(-0.6, -0.3, 0.1, 0.6, 0.3, 0.7, "doors", front="doors")
    m.box(-0.6, -0.3, 0.7, 0.6, 0.3, 0.87, "doors", front="drawer")
    m.box(-0.61, -0.31, 0.87, 0.61, 0.33, 0.91, "top")
    return m


def kitchen_sink(A):
    """Base cupboards with a steel sink, a mixer tap and a dish rack full of what was washed last."""
    _counter(A, (196, 186, 160), (96, 64, 40), 191)
    F.Atlas.plain(A, "steel", (168, 170, 170))
    F.Atlas.plain(A, "basin", (110, 112, 112))
    rack = Canvas(64, 48, (190, 190, 186))
    r = R(193)
    for i in range(6):
        x = 0.1 + i * 0.14
        rack.ellipse(x - 0.06, 0.1, x + 0.06, 0.9, r.choice([(220, 216, 204), (120, 140, 170), (200, 190, 150), (170, 80, 60)]))
    A.add("rack", rack.finish(4, seed=194))
    m = Mesh(A)
    m.box(-0.6, -0.3, 0, 0.6, 0.26, 0.1, "kick")
    m.box(-0.6, -0.3, 0.1, 0.6, 0.3, 0.87, "doors", front="doors")
    m.box(-0.61, -0.31, 0.87, -0.36, 0.33, 0.91, "top")
    m.box(0.36, -0.31, 0.87, 0.61, 0.33, 0.91, "top")
    m.box(-0.36, 0.16, 0.87, 0.36, 0.33, 0.91, "steel")
    m.box(-0.36, -0.31, 0.87, 0.36, -0.2, 0.91, "steel")
    m.box(-0.34, -0.2, 0.72, 0.34, 0.16, 0.74, "basin")
    m.box(-0.36, -0.2, 0.74, -0.34, 0.16, 0.9, "steel"); m.box(0.34, -0.2, 0.74, 0.36, 0.16, 0.9, "steel")
    m.box(-0.34, -0.2, 0.74, 0.34, -0.18, 0.9, "steel"); m.box(-0.34, 0.14, 0.74, 0.34, 0.16, 0.9, "steel")
    m.cyl("z", (0, -0.25, 0.91), 0.02, 0, 0.28, 6, "steel")
    m.cyl("y", (0, 0, 1.18), 0.015, -0.25, -0.05, 6, "steel")
    m.box(0.38, -0.2, 0.91, 0.58, 0.15, 1.12, "rack", top="rack", back="rack", left="rack", right="rack")
    return m


def kitchen_wall(A):
    """Wall cupboards, hung at 1.45 m: same doors as the base, a little paler where the steam goes."""
    drawers(A, "doors", (104, 70, 44), 1, 2, seed=201, px=(96, 64), doors=True)
    wood(A, "body", (98, 66, 42), 202)
    m = Mesh(A)
    m.box(-0.6, -0.17, 0, 0.6, 0.17, 0.72, "body", front="doors")
    return m


def range_home(A):
    """A white enamel gas range, four burners, the oven door's handle polished by use."""
    w = (214, 210, 196)
    F.Atlas.plain(A, "white", w, grime=0.5)
    c = Canvas(96, 96, w)
    c.groove(0.06, 0.25, 0.94, 0.9, w)
    c.rect(0.25, 0.4, 0.75, 0.62, (60, 60, 64))
    c.rect(0.1, 0.27, 0.9, 0.3, (170, 170, 168))
    for i in range(4):
        c.circle(0.18 + i * 0.21, 0.1, 4, (50, 50, 52))
    A.add("front", c.finish(5, grime=0.6, seed=211))
    t = Canvas(96, 96, (40, 40, 42))
    for cx, cy in ((0.27, 0.27), (0.73, 0.27), (0.27, 0.73), (0.73, 0.73)):
        t.circle(cx, cy, 16, (70, 70, 72)); t.circle(cx, cy, 9, (30, 30, 30))
    A.add("hob", t.finish(4, seed=212))
    m = Mesh(A)
    m.box(-0.38, -0.32, 0, 0.38, 0.32, 0.91, "white", front="front", top="hob")
    m.box(-0.38, -0.34, 0.91, 0.38, -0.26, 1.1, "white")
    return m


def fridge_home(A):
    """An almond top-freezer fridge, magnets and a school photo, a dent in the door."""
    a = (214, 204, 178)
    F.Atlas.plain(A, "body", a, grime=0.4)
    c = Canvas(96, 192, a)
    c.groove(0.03, 0.02, 0.97, 0.3, a, 1.5)
    c.groove(0.03, 0.31, 0.97, 0.98, a, 1.5)
    c.rect(0.08, 0.12, 0.12, 0.26, (150, 140, 120)); c.rect(0.08, 0.36, 0.12, 0.6, (150, 140, 120))
    r = R(221)
    for _ in range(7):
        x, y = r.uniform(0.25, 0.85), r.uniform(0.34, 0.75)
        c.rect(x, y, x + r.uniform(0.08, 0.2), y + r.uniform(0.05, 0.12), r.choice([(230, 228, 216), (200, 190, 140), (150, 170, 200), (210, 120, 100)]))
        c.circle(x + 0.03, y + 0.01, 2, r.choice([(200, 40, 40), (40, 90, 170), (230, 190, 40)]))
    A.add("front", c.finish(5, grime=0.4, seed=222))
    m = Mesh(A)
    m.box(-0.37, -0.34, 0, 0.37, 0.34, 1.68, "body", front="front")
    return m


def kitchen_table(A):
    """A small table under an oilcloth, the cloth's corner hanging over, a mug ring, the salt."""
    fabric(A, "cloth", (190, 184, 164), 231, "check", accent=(160, 118, 104), grime=0.35)
    wood(A, "leg", (130, 96, 62), 232)
    F.Atlas.plain(A, "salt", (220, 218, 210))
    m = Mesh(A)
    m.box(-0.55, -0.4, 0.7, 0.55, 0.4, 0.74, "leg")
    m.box(-0.57, -0.42, 0.74, 0.57, 0.42, 0.745, "cloth")
    m.box(-0.57, 0.42, 0.6, 0.57, 0.425, 0.745, "cloth"); m.box(-0.57, -0.425, 0.6, 0.57, -0.42, 0.745, "cloth")
    _legs(m, 0.55, 0.4, 0.7, "leg", 0.045)
    m.cyl("z", (0.1, 0.05, 0.745), 0.022, 0, 0.09, 6, "salt")
    m.cyl("z", (0.16, 0.02, 0.745), 0.022, 0, 0.09, 6, "leg")
    return m


def _chair_wood(m, seat, back, h=0.46):
    m.box(-0.21, -0.2, h - 0.04, 0.21, 0.22, h, seat)
    for x in (-0.18, 0.15):
        for y in (-0.17, 0.18):
            m.box(x, y, 0, x + 0.035, y + 0.035, h - 0.04, back)
    for x in (-0.19, 0.155):
        m.box(x, -0.2, h, x + 0.035, -0.17, h + 0.5, back)
    m.box(-0.2, -0.205, h + 0.36, 0.2, -0.165, h + 0.48, back)
    for x in (-0.09, 0.0, 0.09):
        m.box(x, -0.195, h, x + 0.02, -0.175, h + 0.36, back)


def kitchen_chair_1(A):
    """Spindle-back pine, the varnish gone on the seat."""
    wood(A, "seat", (156, 116, 74), 241)
    wood(A, "back", (140, 104, 66), 242)
    m = Mesh(A)
    _chair_wood(m, "seat", "back")
    return m


def kitchen_chair_2(A):
    """Chrome and red vinyl, from a dinette set the rest of which went years ago; the seat split and taped."""
    fabric(A, "vinyl", (150, 52, 46), 251, grime=0.3, worn=0.2)
    F.Atlas.plain(A, "chrome", (170, 172, 174))
    F.Atlas.plain(A, "tape", (150, 150, 146))
    m = Mesh(A)
    m.box(-0.21, -0.2, 0.42, 0.21, 0.22, 0.48, "vinyl")
    m.box(0.02, 0.0, 0.48, 0.12, 0.16, 0.482, "tape")
    for x in (-0.19, 0.19):
        m.cyl("z", (x, 0.18, 0), 0.012, 0, 0.42, 6, "chrome", caps=(False, False))
        m.cyl("z", (x, -0.18, 0), 0.012, 0, 0.9, 6, "chrome", caps=(False, True))
    m.box(-0.2, -0.22, 0.62, 0.2, -0.16, 0.86, "vinyl")
    return m


def kitchen_chair_3(A):
    """A painted chair, white over green showing through at the edges."""
    c = Canvas(32, 32, (206, 204, 192))
    r = R(261)
    for _ in range(12):
        x, y = r.random(), r.random()
        c.rect(x, y, x + 0.12, y + 0.05, (96, 126, 92))
    A.add("seat", c.finish(5, grime=0.4, seed=262, edge=0.5))
    A.add("back", c.finish(5, grime=0.3, seed=263, edge=0.5))
    m = Mesh(A)
    _chair_wood(m, "seat", "back")
    return m


def _armchair(m, w, d, seat, arm, back_h=0.95, recline=0.0):
    m.box(-w / 2, -d / 2, 0.05, w / 2, d / 2, 0.42, seat)                               # base
    m.box(-w / 2 + 0.16, -d / 2 + 0.2, 0.42, w / 2 - 0.16, d / 2 - 0.02, 0.52, seat)    # cushion
    for s in (-1, 1):
        x0, x1 = sorted((s * w / 2, s * (w / 2 - 0.16)))
        m.profile(x0, x1, [(d / 2, 0.42), (d / 2 - 0.02, 0.66), (d / 2 - 0.1, 0.7), (-d / 2, 0.66), (-d / 2, 0.42)], arm)
    yb = -d / 2
    m.profile(-w / 2 + 0.14, w / 2 - 0.14, [(yb + 0.24, 0.42), (yb + 0.2 - recline, back_h), (yb + 0.06 - recline, back_h + 0.03), (yb, 0.42)], seat)
    for sx in (-1, 1):
        for sy in (-1, 1):
            m.box(sx * (w / 2 - 0.08) - 0.025, sy * (d / 2 - 0.08) - 0.025, 0, sx * (w / 2 - 0.08) + 0.025, sy * (d / 2 - 0.08) + 0.025, 0.05, "foot")


def recliner_1(A):
    """Brown velour recliner gone shiny on the arms and the head, the footrest lever on the side."""
    fabric(A, "seat", (110, 82, 60), 271, worn=0.15)
    fabric(A, "arm", (104, 78, 58), 272, worn=0.35)
    F.Atlas.plain(A, "foot", (40, 34, 30))
    m = Mesh(A)
    _armchair(m, 0.92, 0.95, "seat", "arm", 1.05, recline=0.06)
    m.box(0.46, 0.1, 0.3, 0.48, 0.14, 0.5, "foot")
    return m


def recliner_2(A):
    """Green vinyl recliner with a crack on the seat mended with tape and a crocheted throw over the back."""
    fabric(A, "seat", (70, 84, 62), 281, worn=0.2)
    fabric(A, "arm", (66, 80, 60), 282, worn=0.4)
    fabric(A, "throw", (190, 170, 130), 283, "check", accent=(160, 90, 70))
    F.Atlas.plain(A, "foot", (40, 34, 30))
    m = Mesh(A)
    _armchair(m, 0.9, 0.95, "seat", "arm", 1.05, recline=0.06)
    m.box(-0.3, -0.54, 0.6, 0.3, -0.44, 1.12, "throw")
    return m


def _couch(m, w, d, key, arm, cushions=3, seed=0):
    r = R(seed)
    m.box(-w / 2, -d / 2, 0.08, w / 2, d / 2, 0.42, key)
    for i in range(cushions):
        x0 = -w / 2 + 0.17 + i * (w - 0.34) / cushions
        x1 = x0 + (w - 0.34) / cushions - 0.01
        sag = r.uniform(0, 0.05)
        m.box(x0, -d / 2 + 0.22, 0.42, x1, d / 2 - 0.02, 0.55 - sag, key)
        m.profile(x0, x1, [(-d / 2 + 0.24, 0.55 - sag), (-d / 2 + 0.16 + r.uniform(-0.02, 0.02), 0.88 - sag), (-d / 2 + 0.05, 0.86), (-d / 2 + 0.04, 0.5)], key)
    m.box(-w / 2 + 0.15, -d / 2, 0.42, w / 2 - 0.15, -d / 2 + 0.06, 0.86, key)
    for s in (-1, 1):
        x0, x1 = sorted((s * w / 2, s * (w / 2 - 0.17)))
        m.profile(x0, x1, [(d / 2, 0.42), (d / 2 - 0.02, 0.64), (d / 2 - 0.12, 0.68), (-d / 2, 0.66), (-d / 2, 0.42)], arm)
    for sx in (-1, 1):
        for sy in (-1, 1):
            m.box(sx * (w / 2 - 0.08) - 0.025, sy * (d / 2 - 0.08) - 0.025, 0, sx * (w / 2 - 0.08) + 0.025, sy * (d / 2 - 0.08) + 0.025, 0.08, "foot")


def couch_1(A):
    """Brown and orange plaid, three cushions sat into three different shapes."""
    fabric(A, "body", (120, 92, 64), 291, "plaid", accent=(170, 110, 60))
    fabric(A, "arm", (114, 88, 60), 292, "plaid", accent=(160, 104, 56), worn=0.2)
    F.Atlas.plain(A, "foot", (40, 34, 30))
    m = Mesh(A)
    _couch(m, 2.0, 0.9, "body", "arm", 3, 293)
    return m


def couch_2(A):
    """A floral sofa under a fitted cover that has slipped, an afghan folded on the arm."""
    fabric(A, "body", (170, 154, 130), 301, "floral", accent=(140, 90, 90))
    fabric(A, "arm", (164, 148, 126), 302, "floral", accent=(134, 86, 86), worn=0.15)
    fabric(A, "afghan", (150, 70, 60), 303, "check", accent=(200, 170, 90))
    F.Atlas.plain(A, "foot", (40, 34, 30))
    m = Mesh(A)
    _couch(m, 1.9, 0.88, "body", "arm", 2, 304)
    m.box(0.62, -0.3, 0.64, 0.95, 0.25, 0.74, "afghan")
    return m


def couch_3(A):
    """Brown leatherette, a split in one cushion, a blanket pushed into the corner: slept on."""
    fabric(A, "body", (78, 56, 42), 311, worn=0.25)
    fabric(A, "arm", (74, 54, 40), 312, worn=0.4)
    fabric(A, "blanket", (60, 70, 96), 313, "plaid", accent=(120, 120, 130))
    F.Atlas.plain(A, "foot", (30, 26, 24))
    m = Mesh(A)
    _couch(m, 2.0, 0.92, "body", "arm", 3, 314)
    m.box(-0.85, -0.2, 0.55, -0.4, 0.3, 0.7, "blanket")
    return m


def coffee_table(A):
    """A low table with a TV Guide, the remote, a mug and a full ashtray."""
    wood(A, "wood", (110, 76, 48), 321)
    c = Canvas(128, 64, (112, 78, 50))
    for i in range(60):
        y = i / 60
        c.line([(0, y), (1, y)], rgb((112, 78, 50), 0.95 + (i % 3) * 0.03), 1)
    c.rect(0.08, 0.15, 0.34, 0.8, (210, 200, 170)); c.rect(0.1, 0.2, 0.32, 0.35, (170, 60, 50))    # magazine
    c.rect(0.45, 0.4, 0.62, 0.52, (40, 40, 42))                                                     # remote
    c.circle(0.78, 0.35, 7, (200, 196, 186)); c.circle(0.78, 0.35, 5, (90, 70, 50))                  # mug ring
    c.circle(0.85, 0.72, 6, (60, 60, 62))
    A.add("top", c.finish(4, grime=0.25, seed=322, edge=0.3))
    m = Mesh(A)
    m.box(-0.55, -0.28, 0.38, 0.55, 0.28, 0.43, "wood", top="top")
    m.box(-0.5, -0.24, 0.1, 0.5, 0.24, 0.12, "wood")
    _legs(m, 0.55, 0.28, 0.38, "wood", 0.05)
    return m


def end_table(A):
    """A side table, a lamp's ring of dust and a stack of letters."""
    wood(A, "wood", (100, 70, 46), 331)
    m = Mesh(A)
    m.box(-0.25, -0.25, 0.55, 0.25, 0.25, 0.59, "wood")
    m.box(-0.22, -0.22, 0.15, 0.22, 0.22, 0.17, "wood")
    _legs(m, 0.25, 0.25, 0.55, "wood", 0.04)
    return m


def bookcase(A):
    """A pine bookcase, sagging shelves full and books stacked flat across the tops."""
    wood(A, "body", (134, 98, 62), 341)
    books(A, "books", 342)
    m = Mesh(A)
    m.box(-0.42, -0.15, 0, 0.42, 0.15, 1.8, "body", front="books")
    m.box(-0.44, -0.16, 1.8, 0.44, 0.17, 1.83, "body")
    for x in (-0.44, 0.4):
        m.box(x, -0.16, 0, x + 0.04, 0.17, 1.8, "body")
    return m


def tv_cabinet(A):
    """A deep CRT television on a laminate stand with the VCR and the cable box, tapes stacked on the floor shelf."""
    F.Atlas.plain(A, "tv", (52, 50, 50))
    s = Canvas(64, 48, (30, 34, 36))
    s.rect(0.08, 0.08, 0.92, 0.92, (44, 52, 56))
    s.poly([(0.1, 0.1), (0.45, 0.1), (0.1, 0.5)], (64, 72, 76))
    A.add("screen", s.finish(3, seed=351))
    wood(A, "stand", (70, 50, 36), 352)
    v = Canvas(64, 32, (36, 36, 38))
    v.rect(0.05, 0.1, 0.95, 0.45, (28, 28, 30)); v.rect(0.6, 0.2, 0.75, 0.3, (60, 180, 90))
    v.rect(0.05, 0.55, 0.95, 0.9, (40, 40, 42)); v.rect(0.1, 0.65, 0.4, 0.8, (20, 20, 20))
    A.add("decks", v.finish(3, seed=353))
    m = Mesh(A)
    m.box(-0.45, -0.22, 0, 0.45, 0.22, 0.05, "stand")
    m.box(-0.45, -0.22, 0.5, 0.45, 0.22, 0.55, "stand")
    for x in (-0.45, 0.42):
        m.box(x, -0.22, 0.05, x + 0.03, 0.22, 0.5, "stand")
    m.box(-0.3, -0.15, 0.25, 0.3, 0.18, 0.4, "tv", front="decks")
    m.box(-0.33, -0.2, 0.55, 0.33, 0.24, 1.05, "tv", front="screen")
    m.box(-0.24, -0.38, 0.6, 0.24, -0.2, 0.98, "tv")
    return m


def lamp_table(A):
    """A table lamp: a ginger-jar base, a pleated shade gone yellow, a little crooked."""
    F.Atlas.plain(A, "base", (150, 120, 84))
    F.Atlas.plain(A, "shade", (226, 210, 168), grime=0.2)
    m = Mesh(A)
    m.cyl("z", (0, 0, 0), 0.08, 0, 0.26, 8, "base", r1=0.06)
    m.cyl("z", (0, 0, 0), 0.012, 0.26, 0.38, 5, "base")
    m.cyl("z", (0.01, 0, 0), 0.17, 0.36, 0.6, 10, "shade", r1=0.11, caps=(False, False))
    return m


def lamp_floor(A):
    """A brass floor lamp with a fabric shade, bent a little from being knocked."""
    F.Atlas.plain(A, "brass", (150, 126, 70))
    F.Atlas.plain(A, "shade", (220, 202, 160), grime=0.2)
    m = Mesh(A)
    m.cyl("z", (0, 0, 0), 0.16, 0, 0.03, 10, "brass")
    m.cyl("z", (0, 0, 0), 0.014, 0.03, 1.5, 5, "brass")
    m.cyl("z", (0.02, 0, 0), 0.24, 1.38, 1.62, 12, "shade", r1=0.15, caps=(False, False))
    return m


def radiator(A):
    """A cast iron radiator under the window, silver paint over brown, a towel drying on it."""
    F.Atlas.plain(A, "iron", (150, 146, 136), grime=0.5)
    fabric(A, "towel", (90, 120, 140), 361, "stripe", accent=(200, 200, 190))
    m = Mesh(A)
    n = 12
    for i in range(n):
        x = -0.48 + i * 0.08
        m.box(x, -0.08, 0.08, x + 0.06, 0.08, 0.68, "iron")
    m.box(-0.5, -0.06, 0.1, 0.46, 0.06, 0.16, "iron"); m.box(-0.5, -0.06, 0.6, 0.46, 0.06, 0.66, "iron")
    m.box(-0.1, -0.1, 0.4, 0.25, 0.1, 0.69, "towel")
    return m


def oxygen_concentrator(A):
    """Walt's 'Dolores': a beige concentrator on casters. The clear line across the floor is drawn by the room (HomeBuilder Tubing)."""
    b = (206, 198, 178)
    F.Atlas.plain(A, "body", b, grime=0.3)
    c = Canvas(64, 96, b)
    c.rect(0.15, 0.08, 0.85, 0.3, (60, 70, 72)); c.rect(0.25, 0.13, 0.5, 0.24, (90, 170, 120))
    c.circle(0.7, 0.19, 4, (40, 40, 40)); c.rect(0.2, 0.45, 0.8, 0.9, rgb(b, 0.9))
    for i in range(8):
        c.line([(0.25, 0.5 + i * 0.05), (0.75, 0.5 + i * 0.05)], rgb(b, 0.7), 1)
    A.add("front", c.finish(4, grime=0.3, seed=371))
    F.Atlas.plain(A, "tube", (190, 205, 205))
    F.Atlas.plain(A, "wheel", (40, 40, 42))
    m = Mesh(A)
    m.box(-0.19, -0.16, 0.06, 0.19, 0.16, 0.66, "body", front="front")
    m.box(-0.04, -0.1, 0.66, 0.04, 0.1, 0.7, "wheel")
    for x in (-0.15, 0.15):
        for y in (-0.12, 0.12):
            m.cyl("x", (x, y, 0.03), 0.03, -0.012, 0.012, 6, "wheel")
    m.cyl("x", (0.0, 0.17, 0.4), 0.012, -0.03, 0.03, 6, "tube")             # the line itself is laid on the floor by the room
    return m


def salon_chair(A):
    """Linda's: an old hydraulic barber chair bought from a shop that closed, cracked burgundy vinyl, the pump pedal."""
    fabric(A, "vinyl", (110, 34, 40), 381, worn=0.3)
    F.Atlas.plain(A, "chrome", (176, 178, 180))
    F.Atlas.plain(A, "base", (40, 40, 42))
    F.Atlas.plain(A, "foot", (40, 40, 42))
    m = Mesh(A)
    m.cyl("z", (0, 0, 0), 0.3, 0, 0.05, 12, "base")
    m.cyl("z", (0, 0, 0), 0.07, 0.05, 0.42, 8, "chrome")
    m.box(0.12, 0.05, 0.08, 0.3, 0.12, 0.1, "chrome")
    _armchair(m, 0.62, 0.6, "vinyl", "vinyl", 1.1)
    for sx in (-1, 1):
        m.box(sx * 0.31 - 0.02, -0.3, 0.42, sx * 0.31 + 0.02, 0.3, 0.44, "chrome")
    m.box(-0.2, 0.32, 0.12, 0.2, 0.5, 0.15, "chrome")
    return m


def china_cabinet(A):
    """A mahogany china cabinet, the good plates on show, the wedding glasses, a Christmas plate left out."""
    wood(A, "body", (80, 42, 30), 391)
    c = Canvas(96, 128, (60, 40, 30))
    r = R(392)
    for j in range(3):
        y = 0.08 + j * 0.31
        c.rect(0.05, y, 0.95, y + 0.27, (90, 70, 56))
        c.rect(0.05, y + 0.27, 0.95, y + 0.29, (120, 96, 70))
        x = 0.1
        while x < 0.85:
            if r.random() < 0.6:
                c.ellipse(x, y + 0.03, x + 0.13, y + 0.26, r.choice([(220, 216, 204), (210, 200, 180), (170, 190, 210)]))
                c.ellipse(x + 0.03, y + 0.08, x + 0.1, y + 0.21, (120, 140, 170))
                x += 0.15
            else:
                c.rect(x, y + 0.15, x + 0.05, y + 0.27, (200, 210, 214)); x += 0.08
    c.line([(0.5, 0.0), (0.5, 1.0)], (40, 24, 18), 2)
    c.poly([(0.1, 0.05), (0.3, 0.05), (0.1, 0.4)], (110, 100, 96))
    A.add("glass", c.finish(4, grime=0.15, seed=393))
    drawers(A, "front", (82, 44, 32), 1, 2, seed=394, px=(96, 64), doors=True)
    m = Mesh(A)
    m.box(-0.55, -0.22, 0.08, 0.55, 0.22, 0.85, "body", front="front")
    m.box(-0.57, -0.24, 0.85, 0.57, 0.24, 0.88, "body")
    m.box(-0.52, -0.18, 0.88, 0.52, 0.18, 1.9, "body", front="glass")
    m.box(-0.56, -0.2, 1.9, 0.56, 0.21, 1.97, "body")
    _legs(m, 0.55, 0.22, 0.08, "body", 0.06, 0.02)
    return m


def futon(A):
    """A futon on a pine frame, folded flat, a sleeping bag on it: a basement studio, a back bedroom gone spare."""
    wood(A, "frame", (160, 124, 82), 401)
    fabric(A, "mat", (60, 64, 70), 402, worn=0.1)
    fabric(A, "bag", (40, 80, 70), 403, "stripe", accent=(60, 100, 90))
    m = Mesh(A)
    m.box(-0.95, -0.45, 0.12, 0.95, 0.45, 0.2, "frame")
    _legs(m, 0.95, 0.45, 0.12, "frame", 0.06, 0.03)
    m.box(-0.92, -0.42, 0.2, 0.92, 0.42, 0.36, "mat")
    m.profile(-0.8, 0.6, [(0.35, 0.36), (0.2, 0.44), (-0.2, 0.46), (-0.38, 0.36)], "bag")
    return m


def cot(A):
    """A folding army cot with a grey blanket: Dale's back room, Wes's coldest nights."""
    F.Atlas.plain(A, "frame", (70, 76, 58))
    fabric(A, "canvas", (110, 112, 86), 411)
    fabric(A, "blanket", (100, 100, 100), 412, "stripe", accent=(70, 70, 76))
    m = Mesh(A)
    for x in (-0.36, 0.34):
        m.box(x, -0.95, 0.38, x + 0.03, 0.95, 0.42, "frame")
    for y in (-0.8, 0.0, 0.8):
        m.box(-0.36, y, 0.0, -0.33, y + 0.03, 0.4, "frame"); m.box(0.34, y, 0.0, 0.37, y + 0.03, 0.4, "frame")
    m.box(-0.34, -0.95, 0.4, 0.34, 0.95, 0.42, "canvas")
    m.profile(-0.36, 0.36, [(0.9, 0.43), (0.2, 0.5), (-0.4, 0.48), (-0.6, 0.43)], "blanket")
    return m


def boxes(A):
    """Moving boxes, two still taped and one open with clothes coming out of it."""
    c = Canvas(64, 64, (176, 140, 96))
    c.rect(0, 0.45, 1, 0.55, (190, 176, 150))
    c.line([(0.2, 0.2), (0.6, 0.25)], (60, 50, 40), 2)
    A.add("box", c.finish(6, grime=0.2, seed=421, edge=0.4))
    fabric(A, "clothes", (90, 100, 120), 422, "check", accent=(160, 140, 110))
    m = Mesh(A)
    m.box(-0.45, -0.25, 0, 0.05, 0.25, 0.42, "box")
    m.box(-0.38, -0.22, 0.42, 0.0, 0.18, 0.72, "box")
    m.box(0.1, -0.2, 0, 0.55, 0.22, 0.38, "box", top=None)
    m.profile(0.08, 0.57, [(0.24, 0.3), (0.1, 0.46), (-0.1, 0.44), (-0.22, 0.3)], "clothes")
    return m


def clothes_pile(A):
    """Clothes on the floor and over a chair back, the week's worth."""
    fabric(A, "a", (60, 70, 90), 431, "plaid", accent=(120, 40, 40))
    fabric(A, "b", (150, 140, 120), 432)
    m = Mesh(A)
    m.profile(-0.35, 0.3, [(0.3, 0.0), (0.2, 0.14), (-0.05, 0.18), (-0.3, 0.0)], "a")
    m.profile(0.05, 0.5, [(0.1, 0.0), (0.0, 0.1), (-0.2, 0.08), (-0.25, 0.0)], "b")
    return m


def laundry_basket(A):
    """A plastic basket heaped with washing waiting to be folded."""
    F.Atlas.plain(A, "plastic", (110, 150, 170))
    fabric(A, "wash", (200, 196, 186), 441, "stripe", accent=(150, 160, 180))
    m = Mesh(A)
    m.box(-0.3, -0.21, 0, 0.3, 0.21, 0.3, "plastic", top=None)
    m.profile(-0.28, 0.28, [(0.19, 0.3), (0.1, 0.42), (-0.12, 0.4), (-0.19, 0.3)], "wash")
    return m


def sheet_chair(A):
    """An armchair under a dust sheet in one of Harlan House's shut rooms."""
    fabric(A, "sheet", (206, 202, 190), 451, grime=0.6)
    m = Mesh(A)
    m.profile(-0.48, 0.48, [(0.5, 0.0), (0.52, 0.5), (0.3, 0.62), (-0.2, 0.6), (-0.45, 1.05), (-0.5, 0.9), (-0.52, 0.0)], "sheet")
    return m


def sheet_sofa(A):
    """A sofa, or something sofa-shaped, under a dust sheet."""
    fabric(A, "sheet", (204, 200, 186), 461, grime=0.6)
    m = Mesh(A)
    m.profile(-1.05, 1.05, [(0.5, 0.0), (0.52, 0.45), (0.3, 0.55), (-0.25, 0.55), (-0.45, 0.95), (-0.5, 0.85), (-0.52, 0.0)], "sheet")
    return m


def space_heater(A):
    """A little oil-filled heater with its cord across the floor: Vic's house is kept at fifty-eight."""
    F.Atlas.plain(A, "body", (200, 196, 184), grime=0.3)
    m = Mesh(A)
    for i in range(7):
        x = -0.2 + i * 0.065
        m.box(x, -0.08, 0.1, x + 0.05, 0.08, 0.62, "body")
    m.box(-0.22, -0.13, 0.0, 0.24, 0.13, 0.06, "body")
    return m


def desk_home(A):
    """A small desk with a laptop open and its charger, bills under a mug, a lamp clipped to the edge."""
    wood(A, "wood", (120, 88, 58), 471)
    drawers(A, "front", (116, 84, 56), 3, seed=472, px=(48, 96))
    c = Canvas(96, 64, (124, 90, 60))
    c.rect(0.3, 0.2, 0.7, 0.7, (40, 40, 44)); c.rect(0.33, 0.24, 0.67, 0.66, (60, 64, 70))
    c.rect(0.05, 0.25, 0.25, 0.75, (226, 224, 214)); c.rect(0.08, 0.3, 0.27, 0.8, (214, 210, 196))
    c.circle(0.85, 0.4, 6, (180, 60, 50))
    A.add("top", c.finish(4, grime=0.2, seed=473))
    F.Atlas.plain(A, "screen", (40, 44, 50))
    m = Mesh(A)
    m.box(-0.55, -0.28, 0.72, 0.55, 0.28, 0.76, "wood", top="top")
    m.box(0.15, -0.26, 0.0, 0.53, 0.26, 0.72, "wood", front="front")
    m.box(-0.55, -0.26, 0.0, -0.51, 0.26, 0.72, "wood")
    m.profile(-0.16, 0.16, [(-0.05, 0.76), (-0.08, 1.0), (-0.1, 1.0), (-0.07, 0.76)], "screen")
    return m


def shelf_wall(A):
    """A plank shelf on brackets with whatever ends up on shelves: photos, a trophy, a clock, a candle."""
    wood(A, "plank", (130, 96, 64), 481)
    F.Atlas.plain(A, "frame", (60, 46, 36))
    F.Atlas.plain(A, "photo", (180, 170, 150))
    F.Atlas.plain(A, "gold", (190, 160, 80))
    m = Mesh(A)
    m.box(-0.5, -0.1, 0, 0.5, 0.1, 0.025, "plank")
    m.box(-0.4, -0.02, 0.025, -0.25, 0.02, 0.22, "frame", front="photo")
    m.box(-0.1, -0.05, 0.025, 0.0, 0.05, 0.2, "gold")
    m.box(0.15, -0.03, 0.025, 0.3, 0.03, 0.16, "frame", front="photo")
    return m


HOME = {f.__name__: f for f in (
    bed_double_1, bed_double_2, bed_single_1, bed_single_2, bunk_bed, dresser, wardrobe, nightstand,
    kitchen_base, kitchen_sink, kitchen_wall, range_home, fridge_home, kitchen_table, kitchen_chair_1, kitchen_chair_2,
    kitchen_chair_3, recliner_1, recliner_2, couch_1, couch_2, couch_3, coffee_table, end_table, bookcase, tv_cabinet,
    lamp_table, lamp_floor, radiator, oxygen_concentrator, salon_chair, china_cabinet, futon, cot, boxes, clothes_pile,
    laundry_basket, sheet_chair, sheet_sofa, space_heater, desk_home, shelf_wall)}


if __name__ == "__main__":
    argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:]
    F.PIECES.clear()
    F.PIECES.update(HOME)
    F.main(argv)
