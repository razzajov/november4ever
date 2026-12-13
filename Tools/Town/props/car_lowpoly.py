"""Game car from the full-detail mesh plus the four clean views.

    blender -b -P car_lowpoly.py -- <car> <turn> <tris> <texture px> <length m> <out fbx base> [mesh tag]

Same standing and squaring as car_guide.py, so the clean_* views (drawn over its renders) line up exactly.
Throws away what nobody can see, keeps the car's left half (the side the concept showed), reduces that and mirrors it,
then paints a new texture: each texel takes the view that faces it and can see it, else the full mesh's own colour.
"""
import bpy, bmesh, math, re, sys
import numpy as np
from pathlib import Path
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree
HERE = Path(__file__).resolve().parent
src = (HERE / "finish_props.py").read_text(encoding="utf-8")
exec(re.search(r"def upright\(.*?(?=\ndef )", src, re.S).group(0))
a = sys.argv[sys.argv.index("--") + 1:]
car, turn, tris, size, length, out = a[0], float(a[1]), int(a[2]), int(a[3]), float(a[4]), a[5]
tag = a[6] if len(a) > 6 else "raw"            # a car_mesh.py tag: that mesh already stands straight, nose toward -Y
views = HERE / "out" / car / "views"
# Read off view_left.png (1024 px): front and rear wheel centre x, y and tyre radius; sill height as a share of the car's
# height (the underside below it is replaced by one dark panel); the paint tone to bring every view to (sRGB 0..1).
CARS = {
    "car_1": dict(wheels=((203, 593, 67), (743, 592, 68)), sill=0.19, hang=-0.02, paint=(0.17, 0.26, 0.40)),
    "car_2": dict(wheels=((200, 591, 66), (747, 597, 66)), sill=0.19, paint=(0.66, 0.61, 0.48)),
    "car_3": dict(wheels=((176, 594, 74), (743, 609, 75)), sill=0.27, hang=0.03, bed=(0.52, 0.97), flat_back=(0.46, 0.70), paint=(0.56, 0.19, 0.19)),
    "car_4": dict(wheels=((207, 597, 70), (770, 597, 70)), sill=0.20, hang=-0.02, paint=(0.62, 0.64, 0.66)),
    "car_5": dict(wheels=((205, 666, 80), (785, 666, 82)), sill=0.195, paint=(0.80, 0.78, 0.70)),
    # full: the two sides differ (the bus door), so the whole body is kept instead of one mirrored half
    "bus": dict(wheels=((245, 632, 56), (720, 633, 56)), sill=0.157, paint=(0.76, 0.75, 0.69), full=True),
    "car_6": dict(wheels=((212, 593, 67), (749, 594, 68)), sill=0.195, paint=(0.15, 0.26, 0.20)),
    # The yard vehicles (2026-12-13), read off vehicle_views.py's _measure.png. hang = sill keeps what reaches the
    # ground ahead of or behind the wheels (the backhoe's bucket, a trailer's jack stand).
    "backhoe": dict(wheels=((378, 650, 96), (735, 645, 107)), sill=0.24, hang=0.24, paint=(0.72, 0.62, 0.30)),
    "cruiser": dict(wheels=((212, 590, 67), (755, 590, 68)), sill=0.19, hang=-0.02, paint=(0.80, 0.80, 0.79)),
    "camper": dict(wheels=((632, 670, 45), (735, 670, 45)), sill=0.20, hang=0.20, paint=(0.82, 0.82, 0.80)),
    "utility_trailer": dict(wheels=((512, 665, 63), (655, 665, 63)), sill=0.20, hang=0.20, paint=(0.62, 0.62, 0.60)),
    "boat_trailer": dict(wheels=((512, 635, 62), (663, 635, 62)), sill=0.24, hang=0.24, paint=(0.60, 0.60, 0.58)),
    "forklift": dict(wheels=((437, 720, 88), (875, 730, 80)), sill=0.08, hang=0.08, paint=(0.66, 0.58, 0.30)),
    "motorcycle": dict(wheels=((170, 610, 130), (825, 620, 125)), sill=0.1, hang=0.1, paint=(0.20, 0.20, 0.21), full=True),
    "box_truck": dict(wheels=((155, 675, 68), (742, 690, 72)), sill=0.19, hang=0.05, paint=(0.80, 0.80, 0.78)),
    "tow_truck": dict(wheels=((153, 818, 66), (822, 812, 70)), sill=0.15, hang=0.03, paint=(0.16, 0.19, 0.27)),
}
C = dict(CARS[car]); FULL = C.get("full", False); PART = 1 if FULL else 2
if tag != "raw": C.pop("flat_back", None)                        # only the single-picture mesh had the lumpy tailgate


FAR = 800                                                        # triangles of the far-away version


def only(*os):
    bpy.ops.object.select_all(action="DESELECT")
    for o in os: o.select_set(True)
    bpy.context.view_layer.objects.active = os[0]


def arr(me, coll, attr, n, t=np.float64):
    x = np.empty(len(coll) * n, dtype=t); coll.foreach_get(attr, x); return x.reshape(-1, n) if n > 1 else x


# ---- the full mesh, standing, nose toward -Y, exactly as in car_guide.py
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(HERE / "out" / car / f"{car}_{tag}.glb"))
hi = next(x for x in bpy.context.scene.objects if x.type == "MESH")
hi.data.transform(hi.matrix_world); hi.parent = None; hi.matrix_world = Matrix()
if tag == "raw": hi.data.transform(upright(hi)[0])
co = arr(hi.data, hi.data.vertices, "co", 3)
if tag == "raw": hi.data.transform(Matrix.Rotation(math.radians((90 if np.ptp(co[:, 0]) > np.ptp(co[:, 1]) else 0) + turn), 4, "Z"))
co = arr(hi.data, hi.data.vertices, "co", 3); lo, up = co.min(0), co.max(0)
mid = (lo + up) / 2; L = up[1] - lo[1]
me = hi.data; me.calc_loop_triangles()
tv = arr(me, me.loop_triangles, "vertices", 3, np.int32); tl = arr(me, me.loop_triangles, "loops", 3, np.int32)
uvh = arr(me, me.uv_layers.active.data, "uv", 2)
bvh = BVHTree.FromPolygons([Vector(c) for c in co], tv.tolist())
himg = next(n.image for m in me.materials for n in m.node_tree.nodes if n.type == "TEX_IMAGE"
            and any(l.from_node == n and "Base Color" in l.to_socket.name for l in m.node_tree.links))
hw, hh = himg.size; hpx = np.array(himg.pixels[:], dtype=np.float32).reshape(hh, hw, -1)[..., :3]

# ---- visible from anywhere a person could stand?
cen = co[tv].mean(1); nrm = np.cross(co[tv[:, 1]] - co[tv[:, 0]], co[tv[:, 2]] - co[tv[:, 0]]); nrm /= np.linalg.norm(nrm, axis=1, keepdims=True) + 1e-12
dirs = [Vector((math.cos(math.radians(az)) * math.cos(math.radians(el)), math.sin(math.radians(az)) * math.cos(math.radians(el)), math.sin(math.radians(el))))
        for el in (-4, 12, 40, 75) for az in range(0, 360, 30)]
seen = np.zeros(len(tv), bool)
keep_half = (cen[:, 0] > mid[0] - 0.01 * L) | FULL
for i in np.nonzero(keep_half)[0]:
    c = Vector(cen[i]); n = Vector(nrm[i])
    for d in dirs:
        if n.dot(d) > 0.05 and bvh.ray_cast(c + n * 2e-4 * L + d * 2e-4 * L, d)[0] is None:
            seen[i] = True; break
print("visible faces", seen.sum(), "of", keep_half.sum())

# ---- the left half, reduced
bm = bmesh.new(); bm.from_mesh(me); bm.faces.ensure_lookup_table()
poly_of = arr(me, me.loop_triangles, "polygon_index", 1, np.int32)
vis = np.zeros(len(me.polygons), bool); vis[poly_of[seen]] = True
from mathutils.kdtree import KDTree                              # keep a margin round it, so no cracks open at the borders
pc = np.array([f.calc_center_median() for f in bm.faces]); pn = np.array([f.normal for f in bm.faces]); vi = np.nonzero(vis)[0][::3]
kd = KDTree(len(vi))
for i in vi: kd.insert(pc[i], int(i))
kd.balance(); grow = vis.copy()
H = up[2] - lo[2]; W = up[0] - mid[0]; sill = lo[2] + C["sill"] * H; dist = 1.1 * L / 2 / math.tan(math.radians(10))
for i in np.nonzero(~vis & ((pc[:, 0] > mid[0] - 0.01 * L) | FULL))[0]: grow[i] = kd.find(pc[i])[2] < 0.035 * L
# wheels and everything under the floor go: replaced below by round wheels and one dark panel
WH = []
if FULL: pc[:, 0] = mid[0] + np.abs(pc[:, 0] - mid[0])            # the cuts below are written for the left side: do both alike
for (px, py, pr) in C["wheels"]:
    x = mid[0] + W * 0.9
    for _ in range(3):                                           # the picture's scale depends on how near the tyre's face is
        sc = 2 * math.tan(math.radians(10)) * (dist - (x - mid[0])) / 1024
        cy, cz, r = mid[1] - (512 - px) * sc, mid[2] + (512 - py) * sc, pr * sc
        q = np.hypot(co[:, 1] - cy, co[:, 2] - cz) < r * 0.85
        x = np.percentile(co[q & (co[:, 0] > mid[0] + W * 0.5), 0], 97)
    WH.append((x, cy, cz, r)); rr = np.hypot(pc[:, 1] - cy, pc[:, 2] - cz)
    bed = (pc[:, 0] < x - 0.3 * r) & (pn[:, 2] > 0.3) & (pc[:, 2] > cz)          # a truck bed's wheel boxes stay
    grow &= ~((rr < r * 1.03) & (pc[:, 0] > x - 0.75 * r) & ~bed)
    grow &= ~((rr < r * 1.12) & (pc[:, 0] > mid[0] + 0.4 * W) & (pc[:, 2] < cz))          # tread lugs and the tyre's inner side
grow &= ~((pc[:, 2] < sill) & (pc[:, 0] < mid[0] + W * 0.66) & (pc[:, 1] > WH[0][1] - WH[0][3] * 0.8) & (pc[:, 1] < WH[1][1] + WH[1][3] * 0.8))
grow &= pc[:, 2] > lo[2] + (C["sill"] - C.get("hang", 0.0)) * H                # fins and pipes hanging below the bumpers
print("wheels", [[round(float(v / L), 3) for v in w] for w in WH])
bmesh.ops.delete(bm, geom=[f for f in bm.faces if not grow[f.index]], context="FACES")
bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=3e-4 * L)
if not FULL: bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=Vector(mid), plane_no=(1, 0, 0), clear_inner=True, dist=1e-5)
seenv, drop = set(), []                                         # loose crumbs
for v in bm.verts:
    if v in seenv: continue
    isl, st = [], [v]; seenv.add(v)
    while st:
        x = st.pop(); isl.append(x)
        for e in x.link_edges:
            w = e.other_vert(x)
            if w not in seenv: seenv.add(w); st.append(w)
    c = np.array([x.co for x in isl]); small = np.ptp(c, axis=0).max()
    if len(isl) < 400 or small < 0.03 * L or (c[:, 2].max() < sill + 0.04 * H and small < 0.3 * L): drop += isl
bmesh.ops.delete(bm, geom=drop, context="VERTS")
for v in bm.verts:
    if abs(v.co.x - mid[0]) < 1e-4 * L and not FULL: v.co.x = mid[0]
if "flat_back" in C:                                             # press a lumpy tailgate flat, between these shares of the height
    z0, z1 = (lo[2] + k * H for k in C["flat_back"])
    g = [v for v in bm.verts if z0 < v.co.z < z1 and v.co.x < mid[0] + 0.80 * W and v.co.y > up[1] - 0.10 * L]
    plane = np.percentile([v.co.y for v in g], 90); n = 0
    for v in g:
        if v.co.y > plane - 0.018 * L: v.co.y = plane; n += 1
    print("tailgate flattened", n, "of", len(g), "at", round((up[1] - plane) / L, 3))
low_me = bpy.data.meshes.new(car); bm.to_mesh(low_me); bm.free()
low = bpy.data.objects.new(car, low_me); bpy.context.scene.collection.objects.link(low); only(low)
low_me.materials.clear()
for u in list(low_me.uv_layers): low_me.uv_layers.remove(u)
sm = low.modifiers.new("s", "SMOOTH"); sm.factor = 0.5; sm.iterations = 6
pin = low.vertex_groups.new(name="p"); pin.add([v.index for v in low_me.vertices if v.co.x > mid[0] + 1e-6 or FULL], 1, "REPLACE"); sm.vertex_group = "p"
bpy.ops.object.modifier_apply(modifier="s")
for _ in range(6):
    n = sum(len(p.vertices) - 2 for p in low.data.polygons)
    if n <= (tris / PART - 640 / PART) * 1.01: break
    d = low.modifiers.new("d", "DECIMATE"); d.ratio = max((tris / PART - 640 / PART) / n, 0.0005); d.use_collapse_triangulate = True
    bpy.ops.object.modifier_apply(modifier="d")
for v in low.data.vertices:
    if abs(v.co.x - mid[0]) < 2e-3 * L and not FULL: v.co.x = mid[0]
bm = bmesh.new(); bm.from_mesh(low.data)
for side, (x, cy, cz, r) in [(sd, w) for sd in ((1, -1) if FULL else (1,)) for w in WH]:                                          # tyre, shoulder, rim lip, dish, hub; open at the back
    n, rings = 20, []
    for rad, dx in ((0.96, -0.62), (1.0, -0.56), (1.0, -0.10), (0.93, 0.0), (0.62, 0.0), (0.54, -0.07), (0.22, -0.10), (0.18, -0.02)):
        rings.append([bm.verts.new((mid[0] + side * (x + dx * r - mid[0]), cy + rad * r * math.cos(2 * math.pi * k / n), cz + rad * r * math.sin(2 * math.pi * k / n))) for k in range(n)])
    for q0, q1 in zip(rings, rings[1:]):
        for k in range(n): bm.faces.new((q0[k], q0[(k + 1) % n], q1[(k + 1) % n], q1[k])[::side])
    bm.faces.new(rings[-1][::side])
xc = mid[0] - W * 0.66 if FULL else mid[0]
y0, y1 = lo[1] + 0.14 * L, up[1] - 0.14 * L                        # the underside
bm.faces.new([bm.verts.new((px, py, sill)) for px, py in ((xc, y0), (xc, y1), (mid[0] + W * 0.66, y1), (mid[0] + W * 0.66, y0))])
bmesh.ops.triangulate(bm, faces=bm.faces[:]); bm.to_mesh(low.data); bm.free()
low.data.update()
print("half tris", len(low.data.polygons))

# ---- new texture layout for the half
bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
bpy.ops.mesh.normals_make_consistent(inside=False) if False else None
bpy.ops.uv.smart_project(angle_limit=math.radians(60), island_margin=0.004, area_weight=0.5, scale_to_bounds=False)
bpy.ops.object.mode_set(mode="OBJECT")
m = low.data; m.calc_loop_triangles()
lc = arr(m, m.vertices, "co", 3); lt = arr(m, m.loop_triangles, "vertices", 3, np.int32); ll = arr(m, m.loop_triangles, "loops", 3, np.int32)
luv = arr(m, m.uv_layers.active.data, "uv", 2)
pos = np.zeros((size, size, 3)); nor = np.zeros((size, size, 3)); best = np.full((size, size), -9.0)
for t in range(len(lt)):
    p = luv[ll[t]] * size; P3 = lc[lt[t]]
    n = np.cross(P3[1] - P3[0], P3[2] - P3[0]); n = n / (np.linalg.norm(n) + 1e-12)
    x0, y0 = np.maximum(np.floor(p.min(0)).astype(int) - 2, 0); x1, y1 = np.minimum(np.ceil(p.max(0)).astype(int) + 2, size)
    gx, gy = np.meshgrid(np.arange(x0, x1) + .5, np.arange(y0, y1) + .5)
    (ax, ay), (bx, by), (cx, cy) = p; den = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
    if abs(den) < 1e-9: continue
    l1 = ((by - cy) * (gx - cx) + (cx - bx) * (gy - cy)) / den; l2 = ((cy - ay) * (gx - cx) + (ax - cx) * (gy - cy)) / den; l3 = 1 - l1 - l2
    inside = np.minimum(np.minimum(l1, l2), l3); edge = np.sqrt(abs(den)) * inside      # roughly texels outside
    cur = best[y0:y1, x0:x1]; hit = (edge > -1.6) & (edge > cur) & (cur < 0)
    if not hit.any(): continue
    cur[hit] = np.minimum(edge[hit], 1)
    q = l1[..., None] * P3[0] + l2[..., None] * P3[1] + l3[..., None] * P3[2]
    pos[y0:y1, x0:x1][hit] = q[hit]; nor[y0:y1, x0:x1][hit] = n
ys, xs = np.nonzero(best > -5); Q, N = pos[ys, xs], nor[ys, xs]; print("texels", len(Q), "of", size * size)

# ---- colour: the full mesh's own, then the views over it
own = np.zeros((len(Q), 3)); near = np.zeros((len(Q), 3))
for i in range(len(Q)):
    h, hn, f, _ = bvh.find_nearest(Vector(Q[i])); near[i] = h
    tri = co[tv[f]]; v0, v1, v2 = tri[1] - tri[0], tri[2] - tri[0], np.array(h) - tri[0]
    d00, d01, d11, d20, d21 = v0 @ v0, v0 @ v1, v1 @ v1, v2 @ v0, v2 @ v1; de = d00 * d11 - d01 * d01 or 1e-12
    b, c = (d11 * d20 - d01 * d21) / de, (d00 * d21 - d01 * d20) / de
    u = (uvh[tl[f]] * np.array([[1 - b - c], [b], [c]])).sum(0)
    own[i] = hpx[int(u[1] * hh) % hh, int(u[0] * hw) % hw]
dist = 1.1 * L / 2 / math.tan(math.radians(10)); f = 1 / math.tan(math.radians(10))
acc = np.zeros_like(own); wsum = np.zeros(len(Q))


def sample(img, u, v):
    h, w = img.shape[:2]; x = np.clip(u * w - .5, 0, w - 1.001); y = np.clip(v * h - .5, 0, h - 1.001)
    x0, y0 = x.astype(int), y.astype(int); fx, fy = (x - x0)[:, None], (y - y0)[:, None]
    return (img[y0, x0] * (1 - fx) + img[y0, x0 + 1] * fx) * (1 - fy) + (img[y0 + 1, x0] * (1 - fx) + img[y0 + 1, x0 + 1] * fx) * fy


ref = np.array(C["paint"])
COLOURED = (ref.max() - ref.min()) / ref.max() > 0.35             # else white, silver or beige: told by brightness, not hue


GREY = float(ref.sum() / np.linalg.norm(ref) / 3 ** .5)             # how close plain grey comes to the paint's hue: navy is close, red is far
HUE = (max(.93, GREY + (1 - GREY) * .35), max(.97, GREY + (1 - GREY) * .75))


def unit(c): return c / np.maximum(np.linalg.norm(c, axis=-1, keepdims=True), .02)


def red(c):
    """The tone the paint has in these colours."""
    mx = c.max(1); k = mx > 0.5 * np.percentile(mx, 90)
    if COLOURED:
        k = (unit(c) @ unit(ref) > HUE[1]) & (mx > 0.03)
        if k.sum() > 200: k &= mx > 0.5 * np.percentile(mx[k], 90)
    return np.median(c[k], axis=0) if k.sum() > 200 else np.median(c, axis=0)


def toned(c, g):
    """Brings the paint to the car's tone. Greys get only the brightness part of the change, so chrome and tyres stay neutral."""
    gain = ref / np.maximum(g, .02); lum = float(np.clip(ref.mean() / max(g.mean(), .02), .5, 1.4))
    sat = np.clip((unit(c) @ unit(ref) - HUE[0]) / (HUE[1] - HUE[0]), 0, 1)[:, None] if COLOURED else np.ones((len(c), 1))
    if COLOURED:                                                # amber lamps on a red car share its hue closely: tell them by the second colour
        ch, rh = c - c.min(1)[:, None], ref - ref.min()
        sat *= np.clip((ch @ rh / np.maximum(np.linalg.norm(ch, axis=1) * np.linalg.norm(rh), 1e-4) - .88) / .08, 0, 1)[:, None]
    c = c * (lum * 0.85 * (1 - sat) + np.clip(gain, .5, 5) * sat)
    return np.where(c > 0.7, 0.7 + 0.3 * np.tanh((c - 0.7) / 0.3), c)


for v, d, right in (("left", (1, 0, 0), (0, 1, 0)), ("front", (0, -1, 0), (1, 0, 0)), ("back", (0, 1, 0), (-1, 0, 0))) + ((("right", (-1, 0, 0), (0, -1, 0)),) if FULL else ()):
    im = bpy.data.images.load(str(views / f"view_{v}.png")); w, h = im.size
    px = np.array(im.pixels[:], dtype=np.float32).reshape(h, w, 4)[..., :3]
    d = np.array(d, float); r = np.array(right, float); cam = mid + d * dist
    rel = Q - cam; z = -(rel @ d); u = 0.5 + 0.5 * f * (rel @ r) / z; vv = 0.5 + 0.5 * f * rel[:, 2] / z
    face = N @ d; ok = face > 0.28
    flat = (v == "back") & ("flat_back" in C) & (face > 0.9) & (Q[:, 1] > up[1] - 0.05 * L)      # pressed flat: the old surface must not shadow it
    for i in np.nonzero(ok & ~flat)[0]:                                 # can this view see it?
        to = Vector(cam - near[i]); ln = to.length; to /= ln
        ht = bvh.ray_cast(Vector(near[i]) + to * 0.006 * L, to, ln)
        if ht[0] is not None: ok[i] = False
    col = sample(px, u, vv); ok &= col.max(1) > 0.012
    g = red(col[ok & (face > 0.8)] if v == "left" else col[ok])
    col = toned(col, g)
    wt = np.where(ok, np.clip((face - 0.28) / 0.72, 0, 1) ** 3, 0)
    acc += col * wt[:, None]; wsum += wt; print(v, "paints", ok.sum(), "paint tone", g.round(3))
def step(v, a, b): return np.clip((v - a) / (b - a), 0, 1)


# What no view sees (bonnet, roof, bed) comes out of the generator stained. Plain car: painted things get the paint, the rest stays grey.
og = red(own); mx = own.max(1)
pw = (step(mx, .3 * og.max(), .5 * og.max()) * (step(unit(own) @ unit(ref), *HUE) if COLOURED else 1))[:, None]
if car not in ("car_5", "cruiser"):                              # roof, bonnet and boot lid are always paint (the van has its rack there; the cruiser's hood is black, its roof white)
    flatv = (N[:, 2] > 0.93) & (Q[:, 2] > sill + 0.3 * H); pw[flatv] = 1
    if FULL: pw[(Q[:, 2] > lo[2] + 0.94 * H) & (N[:, 2] > 0.5)] = 1           # the bus roof and what stands on it
grey = own.mean(1); grey = np.where(grey < 0.3, np.minimum(grey, 0.07), grey)          # unseen glass and rubber: one dark tone
own = ref * pw + np.repeat(grey[:, None], 3, 1) * (1 - pw)
if "bed" in C:                                                  # inside the truck bed: plain paint, no smudges
    y0b, y1b = (lo[1] + q * L for q in C["bed"])
    own[(Q[:, 1] > y0b) & (Q[:, 1] < y1b) & (Q[:, 2] > sill + 0.05 * H) & (N[:, 0] < 0.5)] = ref * 0.8
k = np.clip(wsum / 0.04, 0, 1)[:, None]
under = (Q[:, 2] <= sill + 1e-5 * L) & (np.abs(N[:, 2]) > 0.99) & (np.abs(Q[:, 2] - sill) < 1e-4 * L)
own[under] = 0.03; k[under] = 0
Qx = mid[0] + np.abs(Q[:, 0] - mid[0]) if FULL else Q[:, 0]
for x, cy, cz, r in WH:                                          # tread and the wheel's back edge: plain rubber
    rr = np.hypot(Q[:, 1] - cy, Q[:, 2] - cz); t = (Qx < x - 0.02 * r) & (Qx > x - 0.63 * r) & (rr > 0.9 * r) & (rr < 1.01 * r) & (np.abs(N[:, 0]) < 0.8)
    rim = (Qx > x - 0.3 * r) & (Qx < x + 0.02 * r) & (rr > 0.9 * r) & (rr < 1.02 * r)
    own[t | rim] = 0.085; k[t | rim] = 0
final = own * (1 - k) + acc / np.maximum(wsum, 1e-6)[:, None] * k
tex = np.zeros((size, size, 3), np.float32); tex[ys, xs] = final; known = best > -5
for _ in range(40):
    if known.all(): break
    s3, c3 = np.zeros_like(tex), np.zeros((size, size), np.float32)
    for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
        s3 += np.roll(tex * known[..., None], (dy, dx), (0, 1)); c3 += np.roll(known, (dy, dx), (0, 1))
    g = ~known & (c3 > 0); tex[g] = s3[g] / c3[g][:, None]; known |= g
tex[~known] = ref
im = bpy.data.images.new("t", size, size, alpha=False); im.pixels = np.concatenate([tex, np.ones((size, size, 1), np.float32)], -1).ravel()
im.filepath_raw = out + ".png"; im.file_format = "PNG"; im.save()

# ---- a far-away version on the same texture; mirror both, size, face the way the town wants (nose along X), save.
# Unity makes a LODGroup by itself from the _LOD0 / _LOD1 names.
far = low.copy(); far.data = low.data.copy(); bpy.context.scene.collection.objects.link(far); only(far)
bm = bmesh.new(); bm.from_mesh(far.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=2e-3 * L)
bm.to_mesh(far.data); bm.free()
for _ in range(5):
    n = len(far.data.polygons)
    if n <= FAR / PART * 1.03: break
    d = far.modifiers.new("d", "DECIMATE"); d.ratio = FAR / PART / n; d.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier="d")
for v in far.data.vertices:
    if abs(v.co.x - mid[0]) < 4e-3 * L and not FULL: v.co.x = mid[0]
e = bpy.data.objects.new("e", None); bpy.context.scene.collection.objects.link(e); e.location = Vector(mid)
for o in (low, far) if not FULL else ():
    mr = o.modifiers.new("m", "MIRROR"); mr.use_axis = (True, False, False); mr.mirror_object = e
    mr.use_clip = True; mr.merge_threshold = 1e-3 * L; only(o); bpy.ops.object.modifier_apply(modifier="m")
f0, r0 = WH                                                       # stand it on its wheels
pitch = Matrix.Rotation(-math.atan2((r0[2] - r0[3]) - (f0[2] - f0[3]), r0[1] - f0[1]), 4, "X")
low.data.transform(pitch); lo2 = arr(low.data, low.data.vertices, "co", 3); b0, b1 = lo2.min(0), lo2.max(0)
place = Matrix.Rotation(math.radians(90), 4, "Z") @ Matrix.Scale(length / (b1[1] - b0[1]), 4) @ Matrix.Translation(-Vector(((b0[0] + b1[0]) / 2, (b0[1] + b1[1]) / 2, b0[2])))
low.data.transform(place); far.data.transform(place @ pitch)
low.name = low.data.name = car + "_LOD0"; far.name = far.data.name = car + "_LOD1"
mat = bpy.data.materials.new(car); bpy.data.objects.remove(hi); bpy.data.objects.remove(e)
for o in (low, far):
    o.data.materials.append(mat); only(o); bpy.ops.object.shade_smooth_by_angle(angle=math.radians(38))
only(low, far)
bpy.ops.export_scene.fbx(filepath=out + ".fbx", use_selection=True, object_types={"MESH"}, add_leaf_bones=False, bake_anim=False,
                         mesh_smooth_type="FACE", path_mode="STRIP", embed_textures=False, apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True)
print("DONE", sum(len(p.vertices) - 2 for p in low.data.polygons), "tris, far", len(far.data.polygons), [round(x, 2) for x in low.dimensions])
