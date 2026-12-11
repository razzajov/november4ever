"""Hand-built furniture: the boxy pieces the model generator crumples into lumps.

    "C:/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b -P Tools/Town/props/furniture.py -- [out_dir] [names...]
    python Tools/Town/props/furniture.py [out_dir] [names...]        (with the bpy module installed: pip install bpy)

Each piece is a few boxes, side profiles pushed out along X, and cylinders, all on one texture drawn here: flat
colours, panel lines, drawn knobs and labels, a little noise and grime. Front faces +Y, which the FBX export turns
into Unity's +Z like every other town piece. Writes <out_dir>/<name>.fbx and <name>.png (out_dir defaults to
Assets/Town/Props), then a check picture to Tools/Town/props/out/furniture/<name>.png. finish_props.py leaves these
names alone (HANDMADE), so running the generator again will not bring the lumps back.
Afterwards: Unity menu "November Forever/Town/Import Props".
"""
import math, random, sys
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw

HERE = Path(__file__).resolve().parent
SS = 4                                     # drawing is done 4x larger, then shrunk: smooth edges


# ---------------------------------------------------------------- drawing

def rgb(c, k=1.0):
    return tuple(max(0, min(255, int(round(v * k)))) for v in c)


class Canvas:
    """A panel picture in 0..1 coordinates, y down from the top."""

    def __init__(self, w, h, base):
        self.w, self.h = w, h
        self.base = base
        self.im = Image.new("RGB", (w * SS, h * SS), rgb(base))
        self.d = ImageDraw.Draw(self.im)

    def P(self, x, y):
        return (x * self.w * SS, y * self.h * SS)

    def rect(self, x0, y0, x1, y1, fill=None, outline=None, width=1):
        self.d.rectangle([*self.P(x0, y0), *self.P(x1, y1)], fill=fill and rgb(fill), outline=outline and rgb(outline), width=int(width * SS))

    def ellipse(self, x0, y0, x1, y1, fill=None, outline=None, width=1):
        self.d.ellipse([*self.P(x0, y0), *self.P(x1, y1)], fill=fill and rgb(fill), outline=outline and rgb(outline), width=int(width * SS))

    def circle(self, cx, cy, r, fill=None, outline=None, width=1):
        """r in pixels of the finished panel, so circles stay round on non-square panels."""
        rx, ry = r / self.w, r / self.h
        self.ellipse(cx - rx, cy - ry, cx + rx, cy + ry, fill, outline, width)

    def poly(self, pts, fill):
        self.d.polygon([self.P(x, y) for x, y in pts], fill=rgb(fill))

    def line(self, pts, fill, width=1):
        self.d.line([self.P(x, y) for x, y in pts], fill=rgb(fill), width=max(1, int(width * SS)))

    def panel(self, x0, y0, x1, y1, fill, k=0.06, width=1):
        """A raised panel: lit top and left edge, shaded bottom and right."""
        self.rect(x0, y0, x1, y1, fill)
        self.line([(x0, y1), (x0, y0), (x1, y0)], rgb(fill, 1 + k * 2), width)
        self.line([(x0, y1), (x1, y1), (x1, y0)], rgb(fill, 1 - k * 4), width)

    def groove(self, x0, y0, x1, y1, fill, width=1):
        """A sunk seam or door edge."""
        self.line([(x0, y1), (x0, y0), (x1, y0)], rgb(fill, 0.55), width)
        self.line([(x0, y1), (x1, y1), (x1, y0)], rgb(fill, 1.12), width)

    def finish(self, noise=5.0, grime=0.0, seed=0, edge=0.0):
        im = self.im.resize((self.w, self.h), Image.LANCZOS)
        a = np.asarray(im).astype(np.float32)
        rng = np.random.default_rng(seed)
        h, w = a.shape[:2]
        # Fine grain plus a few soft blotches: worn, never clean CG.
        a += rng.normal(0, noise, (h, w, 1))
        low = rng.normal(0, 1, (max(2, h // 8), max(2, w // 8))).astype(np.float32)
        low = np.asarray(Image.fromarray(((low * 30) + 128).clip(0, 255).astype(np.uint8)).resize((w, h), Image.BICUBIC)).astype(np.float32) - 128
        a += low[..., None] * (noise / 30.0)
        if grime:
            ys = np.linspace(0, 1, h)[:, None, None]
            g = np.clip((ys - 0.6) / 0.4, 0, 1) * grime
            a = a * (1 - g * 0.35) + np.array([70, 58, 44]) * g * 0.35
        if edge:
            yy, xx = np.mgrid[0:h, 0:w]
            d = np.minimum(np.minimum(xx, w - 1 - xx), np.minimum(yy, h - 1 - yy)).astype(np.float32)
            a *= (1 - edge * np.clip(1 - d / 2.5, 0, 1))[..., None]
        return Image.fromarray(a.clip(0, 255).astype(np.uint8))


# ---------------------------------------------------------------- atlas

class Atlas:
    PAD = 4

    def __init__(self, size):
        self.size = size
        self.images = {}
        self.regions = {}

    def add(self, key, img):
        self.images[key] = img

    def plain(self, key, color, px=32, noise=5.0, grime=0.0, seed=1, top=1.08, side=0.86):
        """A flat colour in three lights: key (fronts), key.t (tops), key.s (sides and backs)."""
        for suffix, k in (("", 1.0), (".t", top), (".s", side)):
            c = Canvas(px, px, rgb(color, k))
            self.add(key + suffix, c.finish(noise, grime, seed))

    def pack(self):
        S, pad = self.size, self.PAD
        order = sorted(self.images, key=lambda k: -self.images[k].size[1])
        out = Image.new("RGB", (S, S), (90, 90, 90))
        x = y = row = 0
        for k in order:
            im = self.images[k]
            w, h = im.size
            if x + w + 2 * pad > S:
                x, y, row = 0, y + row, 0
            if y + h + 2 * pad > S:
                raise RuntimeError("atlas full at %s" % k)
            out.paste(im.resize((w + 2 * pad, h + 2 * pad), Image.NEAREST), (x, y))
            out.paste(im, (x + pad, y + pad))
            # UV rectangle half a texel inside, so mips never reach a neighbour
            u0, u1 = (x + pad + 0.5) / S, (x + pad + w - 0.5) / S
            v0, v1 = 1 - (y + pad + h - 0.5) / S, 1 - (y + pad + 0.5) / S
            self.regions[k] = (u0, v0, u1, v1)
            x += w + 2 * pad
            row = max(row, h + 2 * pad)
        self.image = out
        return out


# ---------------------------------------------------------------- geometry

def V(*a):
    return np.array(a, dtype=np.float64)


class Mesh:
    def __init__(self, atlas):
        self.atlas = atlas
        self.faces = []                        # (points, uv01, key, smooth)

    def face(self, pts, uv, key, smooth=False):
        self.faces.append(([V(*p) for p in pts], uv, key, smooth))

    def quad(self, bl, br, tr, tl, key, smooth=False, uv=((0, 0), (1, 0), (1, 1), (0, 1))):
        self.face([bl, br, tr, tl], uv, key, smooth)

    def _pick(self, key, face):
        """A plain colour picks its own light for tops and sides."""
        if key is None:
            return None
        light = {"top": ".t", "left": ".s", "right": ".s", "back": ".s", "bottom": ".s"}.get(face, "")
        return key + light if key + light in self.atlas.images else key

    def box(self, x0, y0, z0, x1, y1, z1, key, bottom=False, **faces):
        """faces: front back left right top bottom -> panel key, or None to leave the face out."""
        def k(name):
            return faces[name] if name in faces else self._pick(key, name)
        q = [
            ("front", (x1, y1, z0), (x0, y1, z0), (x0, y1, z1), (x1, y1, z1)),
            ("back", (x0, y0, z0), (x1, y0, z0), (x1, y0, z1), (x0, y0, z1)),
            ("right", (x1, y0, z0), (x1, y1, z0), (x1, y1, z1), (x1, y0, z1)),
            ("left", (x0, y1, z0), (x0, y0, z0), (x0, y0, z1), (x0, y1, z1)),
            ("top", (x1, y1, z1), (x0, y1, z1), (x0, y0, z1), (x1, y0, z1)),
        ]
        if bottom or "bottom" in faces:
            q.append(("bottom", (x1, y0, z0), (x0, y0, z0), (x0, y1, z0), (x1, y1, z0)))
        for name, *pts in q:
            kk = k(name)
            if kk:
                self.quad(*pts, kk)

    def profile(self, x0, x1, pts, key, edges=None, cap=None, caps=(True, True)):
        """A side outline (y, z), anticlockwise seen from +X, pushed out from x0 to x1.
        edges: {index: key} for the faces between point i and i+1 (default: key in its own light)."""
        edges = edges or {}
        n = len(pts)
        ys = [p[0] for p in pts]; zs = [p[1] for p in pts]
        y_lo, y_hi, z_lo, z_hi = min(ys), max(ys), min(zs), max(zs)
        for i in range(n):
            (ya, za), (yb, zb) = pts[i], pts[(i + 1) % n]
            if i in edges:
                kk = edges[i]
            else:
                ny, nz = zb - za, -(yb - ya)
                kk = self._pick(key, "top" if nz > abs(ny) * 1.2 else ("front" if ny > 0 else "back") if abs(ny) >= abs(nz) else "bottom")
            if kk:
                self.quad((x1, ya, za), (x0, ya, za), (x0, yb, zb), (x1, yb, zb), kk)
        ck = cap or self._pick(key, "right")
        uv = lambda y, z, flip: (((y_hi - y) if flip else (y - y_lo)) / max(1e-6, y_hi - y_lo), (z - z_lo) / max(1e-6, z_hi - z_lo))
        if caps[1]:
            self.face([(x1, y, z) for y, z in pts], [uv(y, z, False) for y, z in pts], ck)
        if caps[0]:
            rev = pts[::-1]
            self.face([(x0, y, z) for y, z in rev], [uv(y, z, True) for y, z in rev], ck)

    def cyl(self, axis, c, r, a0, a1, seg, side, cap=None, caps=(True, True), r1=None):
        """A cylinder (or cone, with r1) along axis x, y or z, from a0 to a1 along it, centred on c."""
        basis = {"x": (V(0, 1, 0), V(0, 0, 1), V(1, 0, 0)), "y": (V(0, 0, 1), V(1, 0, 0), V(0, 1, 0)), "z": (V(1, 0, 0), V(0, 1, 0), V(0, 0, 1))}[axis]
        a, b, n = basis
        c = V(*c)
        r1 = r if r1 is None else r1
        ring = lambda h, rr: [c + n * h + rr * (math.cos(2 * math.pi * i / seg) * a + math.sin(2 * math.pi * i / seg) * b) for i in range(seg)]
        lo, hi = ring(a0, r), ring(a1, r1)
        for i in range(seg):
            j = (i + 1) % seg
            u0, u1 = i / seg, (i + 1) / seg
            self.quad(lo[i], lo[j], hi[j], hi[i], side, smooth=True, uv=((u0, 0), (u1, 0), (u1, 1), (u0, 1)))
        cap = cap or side
        disc = [(0.5 + 0.5 * math.cos(2 * math.pi * i / seg), 0.5 + 0.5 * math.sin(2 * math.pi * i / seg)) for i in range(seg)]
        if caps[1]:
            self.face(hi, disc, cap)
        if caps[0]:
            self.face(lo[::-1], disc[::-1], cap)

    def to_blender(self, name):
        import bpy, bmesh
        me = bpy.data.meshes.new(name)
        bm = bmesh.new()
        uvl = bm.loops.layers.uv.new("UVMap")
        for pts, uv, key, smooth in self.faces:
            u0, v0, u1, v1 = self.atlas.regions[key]
            vs = [bm.verts.new(p.tolist()) for p in pts]
            f = bm.faces.new(vs)
            f.smooth = smooth
            for loop, (u, v) in zip(f.loops, uv):
                loop[uvl].uv = (u0 + (u1 - u0) * u, v0 + (v1 - v0) * v)
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
        bmesh.ops.triangulate(bm, faces=bm.faces, quad_method="BEAUTY", ngon_method="BEAUTY")
        bm.to_mesh(me)
        bm.free()
        obj = bpy.data.objects.new(name, me)
        bpy.context.scene.collection.objects.link(obj)
        return obj


# ---------------------------------------------------------------- the pieces
# Each takes an Atlas and returns a Mesh. Sizes in metres, origin at the floor in the middle, front +Y.

BEIGE = (196, 186, 160)
OFFWHITE = (205, 203, 192)
STEEL = (150, 152, 152)
DARK = (46, 46, 48)
CHROME = (172, 174, 176)


def register(A):
    A.plain("beige", (184, 172, 146), grime=0.3)
    A.plain("dark", (60, 58, 56))
    c = Canvas(96, 64, (178, 166, 140))                   # the sloped keyboard
    for r in range(4):
        for k in range(6):
            col = (226, 222, 210) if k < 4 else ((176, 64, 52) if r == 3 else (92, 116, 140))
            c.panel(0.08 + k * 0.145, 0.12 + r * 0.2, 0.08 + k * 0.145 + 0.11, 0.12 + r * 0.2 + 0.14, col, width=1)
    A.add("keys", c.finish(4, seed=2))
    c = Canvas(64, 24, (40, 44, 40))                       # the customer display
    c.rect(0.08, 0.2, 0.92, 0.8, (34, 52, 40))
    for i, ch in enumerate([1, 1, 0, 1, 1]):
        c.rect(0.14 + i * 0.15, 0.32, 0.24 + i * 0.15, 0.68, (90, 150, 104) if ch else (40, 62, 46))
    A.add("display", c.finish(3, seed=3))
    c = Canvas(96, 32, (176, 164, 138))                    # the cash drawer
    c.groove(0.04, 0.12, 0.96, 0.9, (176, 164, 138))
    c.rect(0.4, 0.42, 0.6, 0.58, (70, 66, 60))
    c.circle(0.85, 0.5, 2.5, (150, 140, 110))
    A.add("drawer", c.finish(4, grime=0.4, seed=4))
    m = Mesh(A)
    m.box(-0.2, -0.2, 0, 0.2, 0.2, 0.11, "beige", front="drawer")
    m.profile(-0.19, 0.19, [(0.19, 0.11), (0.19, 0.14), (-0.04, 0.25), (-0.19, 0.25), (-0.19, 0.11)], "beige", edges={1: "keys"}, caps=(True, True))
    m.box(-0.17, 0.0, 0.25, -0.05, 0.12, 0.29, "beige")                         # receipt printer hump
    m.box(-0.02, -0.15, 0.25, 0.04, -0.09, 0.36, "dark")                       # display post
    m.box(-0.12, -0.17, 0.36, 0.12, -0.07, 0.45, "dark", front="display", back="display")
    return m


def _porthole(c, cx, cy, r, body):
    c.circle(cx, cy, r + 3, rgb(body, 0.75))
    c.circle(cx, cy, r + 2, (168, 170, 172))
    c.circle(cx, cy, r - 1, (120, 122, 124))
    c.circle(cx, cy, r - 3, (52, 58, 62))
    c.circle(cx - r * 0.25 / c.w, cy - r * 0.3 / c.h, r * 0.45, (70, 78, 84))


def washer(A):
    body = (206, 202, 186)
    A.plain("white", body, grime=0.4)
    A.plain("steel", STEEL)
    A.plain("chrome", CHROME)
    c = Canvas(128, 160, body)
    c.rect(0, 0.92, 1, 1, (90, 90, 88))                    # kick plate
    c.groove(0.06, 0.04, 0.94, 0.88, body)
    _porthole(c, 0.5, 0.42, 40, body)
    c.rect(0.12, 0.8, 0.36, 0.84, (110, 108, 100))         # soap drawer pull
    A.add("washer_front", c.finish(5, grime=0.5, seed=11))
    c = Canvas(128, 24, (120, 122, 124))                   # coin console
    c.rect(0.06, 0.25, 0.3, 0.75, (60, 62, 64))
    for i in range(3):
        c.rect(0.42 + i * 0.13, 0.3, 0.5 + i * 0.13, 0.7, (200, 196, 180))
    c.rect(0.86, 0.3, 0.92, 0.7, (40, 40, 40))
    A.add("washer_console", c.finish(4, seed=12))
    m = Mesh(A)
    m.box(-0.35, -0.37, 0, 0.35, 0.37, 0.98, "white", front="washer_front")
    m.profile(-0.35, 0.35, [(-0.1, 0.98), (-0.2, 1.1), (-0.37, 1.1), (-0.37, 0.98)], "steel", edges={0: "washer_console"})
    m.cyl("y", (0, 0.37, 0.98 * 0.58), 0.25, 0, 0.04, 12, "chrome", cap="washer_front_glass", caps=(False, True))
    c = Canvas(64, 64, (60, 66, 70))
    c.circle(0.5, 0.5, 30, (150, 152, 154)); c.circle(0.5, 0.5, 26, (56, 62, 66)); c.circle(0.4, 0.38, 11, (80, 88, 94))
    A.add("washer_front_glass", c.finish(3, seed=13))
    return m


def dryer(A):
    body = (204, 200, 186)
    A.plain("white", body, grime=0.4)
    A.plain("chrome", CHROME)
    c = Canvas(128, 256, body)
    c.rect(0, 0.95, 1, 1, (86, 86, 84))
    for y0, y1 in ((0.03, 0.44), (0.53, 0.94)):
        c.groove(0.06, y0, 0.94, y1, body)
        _porthole(c, 0.5, (y0 + y1) / 2, 44, body)
    c.rect(0, 0.455, 1, 0.52, (126, 128, 130))             # coin strip between
    for i, x in enumerate((0.1, 0.6)):
        c.rect(x, 0.47, x + 0.26, 0.505, (58, 60, 62))
        c.rect(x + 0.3, 0.475, x + 0.33, 0.5, (30, 30, 30))
    A.add("dryer_front", c.finish(5, grime=0.4, seed=21))
    c = Canvas(64, 64, (60, 66, 70))
    c.circle(0.5, 0.5, 30, (150, 152, 154)); c.circle(0.5, 0.5, 26, (56, 62, 66)); c.circle(0.4, 0.38, 11, (82, 90, 96))
    A.add("glass", c.finish(3, seed=22))
    m = Mesh(A)
    m.box(-0.45, -0.4, 0, 0.45, 0.4, 1.95, "white", front="dryer_front")
    for z in (1.95 * (1 - 0.235), 1.95 * (1 - 0.735)):
        m.cyl("y", (0, 0.4, z), 0.33, 0, 0.05, 14, "chrome", cap="glass", caps=(False, True))
    return m


def fridge(A):
    s = (164, 166, 166)
    A.plain("steel", s, grime=0.3)
    A.plain("chrome", (190, 192, 194))
    c = Canvas(160, 256, s)
    for x in range(0, 160, 3):                             # brushed grain
        c.line([(x / 160, 0), (x / 160, 1)], rgb(s, 1.02 if (x // 3) % 2 else 0.98), 1)
    c.rect(0, 0.9, 1, 1, (60, 60, 60))
    for y in np.arange(0.915, 0.99, 0.02):
        c.line([(0.06, y), (0.94, y)], (36, 36, 36), 1)
    c.groove(0.02, 0.02, 0.495, 0.885, s, 2)
    c.groove(0.505, 0.02, 0.98, 0.885, s, 2)
    c.rect(0.1, 0.08, 0.3, 0.12, (220, 220, 214))          # a temperature label
    c.rect(0.36, 0.7, 0.44, 0.72, rgb(s, 0.8))             # a dent
    A.add("fridge_front", c.finish(4, grime=0.35, seed=31))
    m = Mesh(A)
    m.box(-0.65, -0.4, 0, 0.65, 0.4, 2.0, "steel", front="fridge_front")
    for x in (-0.1, 0.06):
        m.box(x, 0.4, 0.95, x + 0.04, 0.46, 1.55, "chrome")
        m.box(x, 0.4, 1.5, x + 0.04, 0.44, 1.53, "chrome")
    return m


def filing_cabinet(A):
    b = (186, 176, 150)
    A.plain("beige", b, grime=0.3)
    A.plain("chrome", CHROME)
    c = Canvas(64, 192, b)
    c.rect(0, 0.97, 1, 1, rgb(b, 0.6))
    for i in range(4):
        y0 = 0.02 + i * 0.2375
        c.groove(0.05, y0, 0.95, y0 + 0.225, b, 1)
        c.rect(0.4, y0 + 0.04, 0.6, y0 + 0.07, (226, 220, 200), outline=(130, 126, 110))   # label holder
    A.add("filing_front", c.finish(5, grime=0.4, seed=41))
    m = Mesh(A)
    m.box(-0.23, -0.31, 0, 0.23, 0.31, 1.32, "beige", front="filing_front")
    for i in range(4):
        z = 1.32 * (1 - (0.02 + i * 0.2375 + 0.1))
        m.box(-0.07, 0.31, z - 0.02, 0.07, 0.34, z + 0.01, "chrome")
    return m


def lockers(A):
    g = (122, 134, 120)
    A.plain("green", g, grime=0.3)
    A.plain("dark", (40, 40, 40))
    A.plain("chrome", CHROME)
    c = Canvas(160, 240, g)
    for i in range(4):
        x0 = 0.015 + i * 0.2475
        c.groove(x0, 0.01, x0 + 0.235, 0.99, g, 1)
        for v in range(5):
            y = 0.05 + v * 0.022
            c.rect(x0 + 0.05, y, x0 + 0.185, y + 0.01, (40, 44, 40))
            y = 0.86 + v * 0.022
            c.rect(x0 + 0.05, y, x0 + 0.185, y + 0.01, (40, 44, 40))
        c.rect(x0 + 0.06, 0.2, x0 + 0.175, 0.23, (214, 210, 196), outline=(90, 90, 84))     # number plate
        if i == 2:
            c.line([(x0 + 0.03, 0.6), (x0 + 0.12, 0.64), (x0 + 0.2, 0.61)], rgb(g, 0.7), 1)  # a dent
    A.add("locker_front", c.finish(5, grime=0.5, seed=51))
    m = Mesh(A)
    m.box(-0.6, -0.22, 0, 0.6, 0.18, 0.1, "dark")
    m.box(-0.6, -0.22, 0.1, 0.6, 0.22, 1.8, "green", front="locker_front")
    for i in range(4):
        x = -0.6 + 1.2 * (0.015 + i * 0.2475 + 0.2)
        m.box(x - 0.015, 0.22, 0.95, x + 0.015, 0.25, 1.1, "chrome")
    return m


def lunch_table(A):
    A.plain("laminate", (150, 150, 144))
    A.plain("edge", (70, 70, 70))
    A.plain("steel", (96, 98, 100))
    chairs = [(120, 120, 116), (64, 84, 110), (150, 120, 70), (110, 110, 104)]
    for i, col in enumerate(chairs):
        A.plain("chair%d" % i, col, seed=60 + i)
    m = Mesh(A)
    tx, ty, th = 0.6, 0.38, 0.74
    m.box(-tx, -ty, th - 0.035, tx, ty, th, "laminate", bottom=True, front="edge.s", back="edge.s", left="edge.s", right="edge.s")
    for sx in (-1, 1):
        for sy in (-1, 1):
            m.box(sx * (tx - 0.06) - 0.025, sy * (ty - 0.06) - 0.025, 0, sx * (tx - 0.06) + 0.025, sy * (ty - 0.06) + 0.025, th - 0.035, "steel")
    # four stacking chairs pushed in, two each side, slightly askew
    rnd = random.Random(7)
    for i, (cx, side) in enumerate(((-0.32, 1), (0.34, 1), (-0.3, -1), (0.3, -1))):
        cx += rnd.uniform(-0.04, 0.04)
        cy = side * (ty + 0.04 + rnd.uniform(0, 0.08))
        _chair(m, cx, cy, side, "chair%d" % i)
    return m


def _chair(m, cx, cy, side, key):
    """A plastic stacking chair whose seat is centred at (cx, cy); side +1 sits on the +Y side facing -Y."""
    w, d, sh = 0.21, 0.21, 0.45
    y_front = cy - side * d                    # nearer the table
    y_back = cy + side * d
    ya, yb = min(y_front, y_back), max(y_front, y_back)
    m.box(cx - w, ya, sh - 0.04, cx + w, yb, sh, key, bottom=True)
    for sx in (-1, 1):
        for y in (ya + 0.03, yb - 0.03):
            m.box(cx + sx * (w - 0.03) - 0.012, y - 0.012, 0, cx + sx * (w - 0.03) + 0.012, y + 0.012, sh - 0.04, "steel")
    # back: a slightly leaning plate behind the seat
    yb0 = y_back - side * 0.02
    lean = side * 0.06
    pts = [(yb0, sh), (yb0 + lean, 0.86), (yb0 + lean + side * 0.03, 0.86), (yb0 + side * 0.03, sh)]
    if side < 0:
        pts = pts[::-1]
    m.profile(cx - w + 0.01, cx + w - 0.01, pts, key)


def bus_seat(A):
    fab = (52, 62, 92)
    c = Canvas(64, 64, fab)                                 # worn transit moquette
    rnd = random.Random(3)
    for _ in range(90):
        x, y = rnd.random(), rnd.random()
        col = rnd.choice([(96, 84, 60), (80, 92, 126), (38, 44, 64), (110, 60, 60)])
        c.rect(x, y, x + 0.05, y + 0.03, col)
    A.add("fabric", c.finish(6, seed=71))
    c = Canvas(64, 64, rgb(fab, 0.82))
    for _ in range(90):
        x, y = rnd.random(), rnd.random()
        c.rect(x, y, x + 0.05, y + 0.03, rnd.choice([(80, 70, 50), (66, 76, 104), (32, 36, 52)]))
    A.add("fabric.s", c.finish(6, seed=72))
    A.plain("shell", (118, 120, 122))
    A.plain("chrome", CHROME)
    A.plain("dark", (40, 40, 42))
    m = Mesh(A)
    w = 0.47
    # moulded grey shell under the cushion and behind the back
    m.box(-w, -0.2, 0.36, w, 0.26, 0.42, "shell", bottom=True)
    m.box(-w + 0.02, -0.18, 0.42, -0.01, 0.25, 0.48, "fabric", left="fabric.s", right="fabric.s", back="fabric.s")
    m.box(0.01, -0.18, 0.42, w - 0.02, 0.25, 0.48, "fabric", left="fabric.s", right="fabric.s", back="fabric.s")
    for x0, x1 in ((-w + 0.02, -0.01), (0.01, w - 0.02)):
        m.profile(x0, x1, [(-0.17, 0.48), (-0.10, 0.48), (-0.18, 0.98), (-0.25, 0.98)], "fabric", edges={0: "fabric.s", 1: "fabric", 2: "fabric.s", 3: "fabric.s"}, cap="fabric.s")
    m.profile(-w, w, [(-0.25, 0.42), (-0.18, 0.42), (-0.26, 1.0), (-0.3, 1.0)], "shell")
    # grab rail along the top of the back, with a post at each end
    m.cyl("x", (0, -0.27, 1.03), 0.018, -w + 0.05, w - 0.05, 6, "chrome", caps=(False, False))
    for x in (-w + 0.05, w - 0.05):
        m.cyl("z", (x, -0.27, 0), 0.018, 0.98, 1.05, 6, "chrome", caps=(False, True))
    # pedestal and floor foot
    m.box(-0.04, -0.06, 0, 0.04, 0.02, 0.36, "dark")
    m.box(-0.2, -0.14, 0, 0.2, 0.1, 0.02, "dark")
    return m


def cooler(A):
    frame = (36, 36, 38)
    A.plain("black", frame)
    A.plain("chrome", CHROME)
    c = Canvas(192, 288, frame)
    c.rect(0.02, 0.01, 0.98, 0.1, (214, 214, 204))          # lit header, blank
    c.rect(0.04, 0.025, 0.96, 0.085, (232, 230, 220))
    rnd = random.Random(5)
    drinks = [(130, 52, 46), (64, 92, 120), (72, 108, 70), (176, 150, 76), (120, 74, 44), (96, 64, 40), (150, 140, 120)]
    for half, (x0, x1) in enumerate(((0.03, 0.49), (0.51, 0.97))):
        c.rect(x0, 0.12, x1, 0.93, (70, 80, 84))               # dim inside, seen through glass
        for row in range(6):
            y1 = 0.24 + row * 0.13
            c.rect(x0, y1, x1, y1 + 0.008, (150, 152, 150))     # shelf lip
            x = x0 + 0.012
            can_row = row % 3 == 2
            while x < x1 - 0.045:
                col = rnd.choice(drinks)
                if can_row:                                         # short cans
                    c.rect(x, y1 - 0.045, x + 0.034, y1, col)
                    c.rect(x, y1 - 0.045, x + 0.034, y1 - 0.038, (180, 182, 180))
                    x += 0.042
                else:                                               # bottles: body, shoulder, neck, cap
                    bh = rnd.choice((0.085, 0.095))
                    c.rect(x, y1 - bh * 0.62, x + 0.03, y1, col)
                    c.rect(x, y1 - bh * 0.62, x + 0.03, y1 - bh * 0.5, (206, 200, 186))   # label
                    c.poly([(x, y1 - bh * 0.62), (x + 0.03, y1 - bh * 0.62), (x + 0.021, y1 - bh * 0.85), (x + 0.009, y1 - bh * 0.85)], col)
                    c.rect(x + 0.009, y1 - bh, x + 0.021, y1 - bh * 0.85, rgb(col, 0.8))
                    c.rect(x + 0.008, y1 - bh - 0.006, x + 0.022, y1 - bh, (200, 200, 196))
                    x += 0.04
        # glass sheen and the door frame
        c.poly([(x0 + 0.05, 0.12), (x0 + 0.16, 0.12), (x0 + 0.05, 0.4)], (110, 122, 128))
        c.rect(x0, 0.11, x1, 0.935, None, outline=(28, 28, 30), width=3)
    c.rect(0.02, 0.95, 0.98, 1, (30, 30, 30))
    A.add("cooler_front", c.finish(4, grime=0.2, seed=81))
    m = Mesh(A)
    m.box(-0.65, -0.37, 0, 0.65, 0.37, 2.0, "black", front="cooler_front")
    for x in (-0.06, 0.04):
        m.box(x, 0.37, 0.9, x + 0.025, 0.41, 1.45, "chrome")
    return m


def vending(A):
    red = (150, 46, 40)
    A.plain("red", red, grime=0.3)
    A.plain("dark", (36, 36, 38))
    c = Canvas(160, 320, red)
    c.rect(0.05, 0.04, 0.68, 0.78, (172, 58, 48))                     # big front panel
    for i in range(6):                                                 # bands of colour, no brand
        c.poly([(0.05, 0.1 + i * 0.12), (0.68, 0.02 + i * 0.12), (0.68, 0.07 + i * 0.12), (0.05, 0.15 + i * 0.12)], (196, 84, 64) if i % 2 else (140, 40, 36))
    c.circle(0.36, 0.38, 34, (214, 206, 190)); c.circle(0.36, 0.38, 28, (176, 60, 50))
    c.rect(0.05, 0.04, 0.68, 0.78, None, outline=(110, 34, 30), width=2)
    c.rect(0.72, 0.04, 0.95, 0.78, (52, 50, 50))                      # selection column
    for i in range(7):
        y = 0.07 + i * 0.075
        c.rect(0.75, y, 0.92, y + 0.055, (220, 214, 196))
        c.rect(0.76, y + 0.01, 0.8, y + 0.045, rnd_col(i))
    c.rect(0.76, 0.62, 0.84, 0.66, (24, 24, 24))                      # coin slot
    c.rect(0.76, 0.69, 0.91, 0.75, (90, 90, 92))                      # coin return
    c.rect(0.12, 0.83, 0.62, 0.94, (30, 30, 30))                      # delivery flap
    c.rect(0.14, 0.845, 0.6, 0.86, (64, 64, 66))
    A.add("vending_front", c.finish(5, grime=0.45, seed=91))
    m = Mesh(A)
    m.box(-0.45, -0.4, 0.04, 0.45, 0.38, 1.83, "red", front="vending_front")
    m.box(-0.43, -0.38, 0, 0.43, 0.36, 0.04, "dark")
    m.box(-0.47, 0.38, 0.04, 0.47, 0.43, 0.08, "red")                  # door edge proud of the cabinet
    m.box(-0.47, 0.38, 1.79, 0.47, 0.43, 1.83, "red")
    m.box(0.43, 0.38, 0.08, 0.47, 0.43, 1.79, "red")
    m.box(-0.47, 0.38, 0.08, -0.43, 0.43, 1.79, "red")
    return m


def rnd_col(i):
    return [(170, 52, 44), (220, 200, 90), (70, 120, 70), (60, 90, 140), (150, 90, 50), (200, 200, 196), (120, 70, 110)][i % 7]


def water_cooler(A):
    w = (214, 212, 204)
    A.plain("white", w, grime=0.4)
    A.plain("grey", (110, 110, 110))
    c = Canvas(64, 128, w)
    c.rect(0.1, 0.06, 0.9, 0.4, rgb(w, 0.9))
    c.rect(0.15, 0.3, 0.85, 0.36, (90, 90, 90))                       # drip tray
    c.rect(0.25, 0.12, 0.42, 0.2, (176, 60, 54))                       # hot tap
    c.rect(0.58, 0.12, 0.75, 0.2, (60, 96, 160))                       # cold tap
    for y in np.arange(0.55, 0.9, 0.05):
        c.line([(0.2, y), (0.8, y)], rgb(w, 0.8), 1)
    A.add("cooler_body", c.finish(5, grime=0.5, seed=101))
    c = Canvas(64, 64, (120, 160, 196))                                 # the bottle: water, light through it
    for i in range(4):
        c.rect(0, 0.12 + i * 0.22, 1, 0.16 + i * 0.22, (150, 186, 214))
    c.rect(0, 0, 1, 0.06, (170, 200, 220))
    A.add("bottle", c.finish(3, seed=102))
    A.plain("cap", (60, 100, 170))
    m = Mesh(A)
    m.box(-0.15, -0.15, 0, 0.15, 0.15, 0.98, "white", front="cooler_body")
    m.box(-0.14, 0.15, 0.62, 0.14, 0.2, 0.66, "grey")                  # drip tray lip
    m.cyl("z", (0, 0, 0), 0.135, 1.04, 1.3, 10, "bottle", cap="bottle", caps=(False, False))
    m.cyl("z", (0, 0, 0), 0.135, 1.3, 1.36, 10, "bottle", r1=0.07, caps=(False, False))
    m.cyl("z", (0, 0, 0), 0.07, 0.98, 1.04, 10, "bottle", r1=0.135, caps=(False, False))
    m.cyl("z", (0, 0, 0), 0.03, 1.36, 1.4, 6, "cap", caps=(False, True))
    return m


def arcade(A):
    side = (30, 30, 32)
    A.plain("black", side)
    c = Canvas(96, 96, (20, 24, 26))                                      # screen, off
    c.rect(0.08, 0.08, 0.92, 0.92, (34, 40, 44))
    c.poly([(0.15, 0.12), (0.45, 0.12), (0.15, 0.5)], (52, 60, 66))
    A.add("screen", c.finish(3, seed=111))
    c = Canvas(96, 32, (44, 44, 48))                                      # control panel, no artwork
    c.circle(0.22, 0.5, 6, (20, 20, 20)); c.circle(0.22, 0.5, 4, (160, 40, 36))
    for i, col in enumerate(((170, 44, 40), (200, 180, 60), (60, 100, 160))):
        c.circle(0.52 + i * 0.13, 0.42 + (i % 2) * 0.16, 4.5, col)
    c.rect(0.9, 0.2, 0.94, 0.4, (200, 196, 186))
    A.add("controls", c.finish(4, grime=0.3, seed=112))
    c = Canvas(96, 128, (34, 34, 36))                                     # coin door
    c.rect(0.25, 0.1, 0.75, 0.55, (70, 70, 72))
    for x in (0.35, 0.58):
        c.rect(x, 0.2, x + 0.08, 0.4, (180, 60, 50))
        c.rect(x + 0.03, 0.24, x + 0.05, 0.36, (20, 20, 20))
    A.add("coin_door", c.finish(5, grime=0.5, seed=113))
    c = Canvas(96, 40, (190, 184, 168))                                   # marquee, light off
    c.rect(0, 0, 1, 1, None, outline=(40, 40, 40), width=3)
    c.rect(0.08, 0.3, 0.92, 0.7, (166, 158, 140))
    A.add("marquee", c.finish(4, seed=114))
    c = Canvas(64, 160, side)                                             # the side: black with a worn edge strip
    A.add("arcade_side", c.finish(4, grime=0.3, seed=115, edge=0.0))
    A.plain("joy", (24, 24, 24))
    A.plain("ball", (160, 40, 36))
    m = Mesh(A)
    # outline from the back, along the floor, up the front, then over the top
    pts = [(-0.4, 0), (0.3, 0), (0.3, 0.86), (0.42, 0.9), (0.42, 0.97), (0.22, 1.02), (0.12, 1.45), (0.28, 1.47), (0.28, 1.72), (-0.4, 1.75)]
    edges = {1: "coin_door", 3: "black", 4: "controls", 5: "screen", 6: "black.t", 7: "marquee", 8: "black.t", 9: "black.s"}
    m.profile(-0.35, 0.35, pts, "black", edges=edges, cap="arcade_side")
    m.cyl("z", (-0.2, 0.33, 0), 0.008, 0.95, 1.02, 5, "joy", caps=(False, False))
    m.cyl("z", (-0.2, 0.33, 0), 0.022, 1.02, 1.05, 6, "ball")
    return m


def _painted(name, view, box, size, file="g2_%s_1.png"):
    """A piece of a painted view (view_paint.py), for the props the four-view mesh could not hold together."""
    sys.path.insert(0, str(HERE)); import props as P
    im = Image.open(P.OUT / name / "views" / (file % view)).convert("RGB").crop(box).resize(size, Image.LANCZOS)
    g = im.convert("L").convert("RGB")
    return Image.blend(im, g, 0.15)


def crates(A):
    """Cardboard boxes wrapped on a pallet, from the painted front view. Built by hand: the generated meshes came out torn twice."""
    A.add("stack", _painted("crates", "front", (84, 56, 952, 832), (256, 224)))
    A.add("stack_top", _painted("crates", "front", (100, 70, 520, 400), (128, 128)))
    A.add("pallet", _painted("crates", "front", (60, 820, 960, 900), (256, 48)))
    A.plain("wood", (120, 92, 66))
    m = Mesh(A)
    m.box(-0.55, -0.55, 0, 0.55, 0.55, 0.14, "wood", front="pallet", back="pallet", left="pallet", right="pallet")
    m.box(-0.52, -0.52, 0.14, 0.52, 0.52, 1.1, "stack", top="stack_top", front="stack", back="stack", left="stack", right="stack")
    return m


def oil_drum(A):
    """A 55 gallon drum from the painted views: the front wrapped round twice, the painted lid on top, two rolling rings."""
    A.add("drum", _painted("oil_drum", "front", (310, 90, 740, 930), (256, 256)))
    A.add("lid", _painted("oil_drum", "top", (212, 212, 812, 812), (128, 128)))
    A.plain("ring", (40, 52, 70))
    m = Mesh(A)
    r, h, seg = 0.295, 0.9, 16
    c = (0, 0, 0)
    for i in range(seg):
        a0, a1 = 2 * math.pi * i / seg, 2 * math.pi * (i + 1) / seg
        u0, u1 = (i % (seg // 2)) / (seg // 2), (i % (seg // 2) + 1) / (seg // 2)
        p0 = (r * math.sin(a0), r * math.cos(a0)); p1 = (r * math.sin(a1), r * math.cos(a1))
        m.quad((p1[0], p1[1], 0), (p0[0], p0[1], 0), (p0[0], p0[1], h), (p1[0], p1[1], h), "drum", smooth=True, uv=((1 - u1, 0), (1 - u0, 0), (1 - u0, 1), (1 - u1, 1)))
    m.cyl("z", c, r, h, h, seg, "drum", cap="lid", caps=(False, True))
    for z in (0.3, 0.6):
        m.cyl("z", c, r + 0.012, z - 0.012, z + 0.012, seg, "ring", caps=(False, False))
    m.cyl("z", c, r + 0.006, h - 0.02, h, seg, "ring", caps=(False, False))
    return m


def grocery_shelf(A):
    """A two-sided gondola shelf, each shelf's stock cut from the picked front view. Built by hand: the generated meshes came out sheared twice."""
    x0, y0, x1, y1, H = 41, 256, 973, 697, 1.6
    band = lambda fa, fb, h: _painted("grocery_shelf", "front", (x0, int(y0 + fa * (y1 - y0)), x1, int(y0 + fb * (y1 - y0))), (512, h), "view_%s.png")
    A.plain("steel", (196, 198, 196))
    A.plain("stock_top", (70, 62, 54))
    A.add("kick", band(0.88, 1.0, 32))
    levels = ((0.07, 0.27), (0.27, 0.48), (0.48, 0.67), (0.67, 0.88))
    for i, (fa, fb) in enumerate(levels):
        A.add("stock%d" % i, band(fa + 0.01, fb - 0.015, 64))
    m = Mesh(A)
    L = 1.7
    m.box(-L, -0.45, 0, L, 0.45, 0.19, "steel", front="kick", back="kick")
    m.box(-L, -0.03, 0.19, L, 0.03, H, "steel")                                    # the spine
    for x in (-L - 0.03, L):
        m.box(x, -0.45, 0, x + 0.03, 0.45, H - 0.05, "steel")                       # end uprights
    for i, (fa, fb) in enumerate(levels):
        zlo, zhi = H * (1 - fb), H * (1 - fa)
        for s_ in (1, -1):
            ya, yb = sorted((0.03 * s_, 0.45 * s_))
            m.box(-L, ya, zlo, L, yb, zlo + 0.025, "steel")                        # shelf board
            ya, yb = sorted((0.04 * s_, 0.40 * s_))
            side = "front" if s_ > 0 else "back"
            other = "back" if s_ > 0 else "front"
            m.box(-L + 0.02, ya, zlo + 0.025, L - 0.02, yb, zhi - 0.03, "stock_top", **{side: "stock%d" % i, other: None})
    for s_ in (1, -1):
        ya, yb = sorted((0.03 * s_, 0.45 * s_))
        m.box(-L, ya, H * (1 - 0.07), L, yb, H * (1 - 0.07) + 0.025, "steel")       # top shelf
    return m


def laundry_cart(A):
    """A canvas basket on a chrome frame, from the picked views. Built by hand: the generated meshes tore twice."""
    f = "view_%s.png"
    A.add("basket", _painted("laundry_cart", "front", (205, 92, 902, 738), (256, 256), f))
    A.add("basket_side", _painted("laundry_cart", "left", (348, 102, 840, 738), (192, 256), f))
    A.add("basket_top", _painted("laundry_cart", "top", (41, 154, 922, 861), (192, 192), f))
    A.plain("chrome", (150, 152, 156))
    A.plain("tyre", (38, 38, 40))
    m = Mesh(A)
    bx, by = 0.42, 0.3
    m.box(-bx, -by, 0.3, bx, by, 0.92, "basket", front="basket", back="basket", left="basket_side", right="basket_side", top="basket_top", bottom=True)
    r = 0.012
    for x in (-bx - 0.02, bx + 0.02):
        for y in (-by - 0.02, by + 0.02):
            m.cyl("z", (x, y, 0), r, 0.12, 0.94, 6, "chrome", caps=(False, False))
            m.cyl("z", (x, y, 0), 0.016, 0.07, 0.12, 6, "chrome", caps=(False, True))    # caster fork
            m.cyl("y", (x, 0, 0.065), 0.06, y - 0.018, y + 0.018, 10, "tyre")           # wheel
    for z in (0.28, 0.94):
        for y in (-by - 0.02, by + 0.02):
            m.cyl("x", (0, y, z), r, -bx - 0.02, bx + 0.02, 6, "chrome", caps=(False, False))
        for x in (-bx - 0.02, bx + 0.02):
            m.cyl("y", (x, 0, z), r, -by - 0.02, by + 0.02, 6, "chrome", caps=(False, False))
    m.cyl("y", (bx + 0.1, 0, 1.04), r, -by, by, 6, "chrome")                            # push handle
    m.cyl("x", (0, by, 0.94), r, bx, bx + 0.1, 6, "chrome", caps=(False, False))
    m.cyl("x", (0, -by, 0.94), r, bx, bx + 0.1, 6, "chrome", caps=(False, False))
    m.cyl("z", (bx + 0.1, by, 0), r, 0.94, 1.04, 6, "chrome", caps=(False, False))
    m.cyl("z", (bx + 0.1, -by, 0), r, 0.94, 1.04, 6, "chrome", caps=(False, False))
    return m


PIECES = {
    "grocery_shelf": grocery_shelf, "laundry_cart": laundry_cart,
    "register": register, "washer": washer, "dryer": dryer, "fridge": fridge, "filing_cabinet": filing_cabinet,
    "lockers": lockers, "lunch_table": lunch_table, "bus_seat": bus_seat, "cooler": cooler, "vending": vending,
    "water_cooler": water_cooler, "arcade": arcade, "crates": crates, "oil_drum": oil_drum,
}


# ---------------------------------------------------------------- run

def check_render(obj, tex, path):
    import bpy
    from mathutils import Vector
    sc = bpy.context.scene
    sc.render.engine = "CYCLES"; sc.cycles.samples = 24; sc.cycles.device = "CPU"
    sc.render.resolution_x = sc.render.resolution_y = 400
    sc.view_settings.view_transform = "Standard"
    w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.55, 0.55, 0.57, 1)
    mat = bpy.data.materials.new("m"); mat.use_nodes = True
    nt = mat.node_tree; bsdf = nt.nodes["Principled BSDF"]; bsdf.inputs["Roughness"].default_value = 0.9
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(str(tex)); t.interpolation = "Closest"
    nt.links.new(t.outputs[0], bsdf.inputs["Base Color"])
    obj.data.materials.clear(); obj.data.materials.append(mat)
    pts = [obj.matrix_world @ Vector(c) for c in obj.bound_box]
    mn = Vector((min(v.x for v in pts), min(v.y for v in pts), min(v.z for v in pts)))
    mx = Vector((max(v.x for v in pts), max(v.y for v in pts), max(v.z for v in pts)))
    ctr = (mn + mx) / 2; r = (mx - mn).length / 2
    cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
    cam.location = ctr + Vector((0.75, 1.0, 0.55)).normalized() * r * 3.1
    cam.rotation_euler = (ctr - cam.location).to_track_quat("-Z", "Y").to_euler()
    sun = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); sun.data.energy = 2.5; sc.collection.objects.link(sun)
    sun.rotation_euler = (math.radians(40), 0, math.radians(30))
    sc.render.filepath = str(path)
    bpy.ops.render.render(write_still=True)


def main(argv):
    import bpy
    out_dir = Path(argv[0]) if argv and not argv[0] in PIECES else HERE.parents[2] / "Assets" / "Town" / "Props"
    names = [a for a in argv if a in PIECES] or list(PIECES)
    check_dir = HERE / "out" / "furniture"
    check_dir.mkdir(parents=True, exist_ok=True)
    out_dir.mkdir(parents=True, exist_ok=True)
    for name in names:
        bpy.ops.wm.read_factory_settings(use_empty=True)
        atlas = Atlas(512)
        mesh = PIECES[name](atlas)
        atlas.pack().save(out_dir / (name + ".png"))
        obj = mesh.to_blender(name)
        bpy.ops.object.select_all(action="DESELECT"); obj.select_set(True); bpy.context.view_layer.objects.active = obj
        bpy.ops.export_scene.fbx(filepath=str(out_dir / (name + ".fbx")), use_selection=True, object_types={"MESH"},
                                 add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE", path_mode="STRIP",
                                 embed_textures=False, apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True)
        tris = len(obj.data.polygons)
        d = obj.dimensions
        check_render(obj, out_dir / (name + ".png"), check_dir / (name + ".png"))
        print("%-15s %5.2f wide %5.2f deep %5.2f high  %4d tris" % (name, d.x, d.y, d.z, tris))


if __name__ == "__main__":
    main(sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else sys.argv[1:])
