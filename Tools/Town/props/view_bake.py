"""Paints a prop from its straight-on views (view_paint.py) onto a fresh texture.

    blender -b -P view_bake.py -- game <name> [texture px]
        the hand-built furniture: keeps the mesh in Assets/Town/Props as it is, lays out new texture space and paints it
    blender -b -P view_bake.py -- gen <name> <tris> [texture px] [tag]
        a generated prop: reduces out/<name>/<name>_<tag>.glb (view_mesh.py's four-view mesh) to <tris> triangles,
        adds a far version over 2,500, lays out texture space and paints it

Writes Assets/Town/Props/<name>.fbx and .png. Texture space: each face goes with the side it faces most (front, sides,
back, top, bottom) and is laid flat from that side, so a panel stays one piece; the front gets the most room.
Colour: each texel takes the views that face it and can see it, weighted toward the straightest. What no view sees keeps
the old texture (furniture) or the generator's own colour (generated props), brought to the views' tone.
"""
import bpy, bmesh, math, sys
import numpy as np
from pathlib import Path
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree
HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import props as P

ASSETS = HERE.parents[2] / "Assets" / "Town" / "Props"
a = sys.argv[sys.argv.index("--") + 1:]
mode, name = a[0], a[1]
if mode == "game":
    tris, size, tag = 0, int(a[2]) if len(a) > 2 else 512, ""
    OWN = False
else:
    tris, size, tag = int(a[2]), int(a[3]) if len(a) > 3 else 512, a[4] if len(a) > 4 else "mv1"
OWN = "own" in a[5:]                                               # keep the four-view mesh's own colours: for views that came out of line
views_dir = P.OUT / name / "views"
FAR_OVER, FAR = 2500, 700
# view: (camera direction from the middle, picture right, picture up), front toward -Y as in view_guides.py
CAMS = {"front": ((0, -1, 0), (1, 0, 0), (0, 0, 1)), "left": ((1, 0, 0), (0, 1, 0), (0, 0, 1)), "back": ((0, 1, 0), (-1, 0, 0), (0, 0, 1)),
        "right": ((-1, 0, 0), (0, -1, 0), (0, 0, 1)), "top": ((0, 0, 1), (1, 0, 0), (0, 1, 0))}
# how much texture room a side gets, against the front
ROOM = {"front": 1.0, "left": 0.7, "right": 0.7, "top": 0.7, "back": 0.45, "bottom": 0.2}
SIDES = {"front": (0, -1, 0), "back": (0, 1, 0), "left": (1, 0, 0), "right": (-1, 0, 0), "top": (0, 0, 1), "bottom": (0, 0, -1)}


def only(*os):
    bpy.ops.object.select_all(action="DESELECT")
    for o in os: o.select_set(True)
    bpy.context.view_layer.objects.active = os[0]


def arr(coll, attr, n, t=np.float64):
    x = np.empty(len(coll) * n, dtype=t); coll.foreach_get(attr, x); return x.reshape(-1, n) if n > 1 else x


def joined():
    ms = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    only(*ms)
    if len(ms) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active
    o.data.transform(o.matrix_world); o.parent = None; o.matrix_world = Matrix()
    return o


def image(path, alpha=False):
    """Pixels as floats, row 0 at the bottom like UVs. Colour stays in sRGB numbers, as stored."""
    im = bpy.data.images.load(str(path)); im.colorspace_settings.name = "Non-Color"
    w, h = im.size; px = np.array(im.pixels[:], dtype=np.float32).reshape(h, w, -1)
    bpy.data.images.remove(im)
    return px[..., 3] if alpha else px[..., :3]


def erode(m, n):
    for _ in range(n):
        m = m & np.roll(m, 1, 0) & np.roll(m, -1, 0) & np.roll(m, 1, 1) & np.roll(m, -1, 1)
    return m


def sample(img, u, v):
    h, w = img.shape[:2]; x = np.clip(u * w - .5, 0, w - 1.001); y = np.clip(v * h - .5, 0, h - 1.001)
    x0, y0 = x.astype(int), y.astype(int); fx, fy = (x - x0)[:, None], (y - y0)[:, None]
    return (img[y0, x0] * (1 - fx) + img[y0, x0 + 1] * fx) * (1 - fy) + (img[y0 + 1, x0] * (1 - fx) + img[y0 + 1, x0 + 1] * fx) * fy


# ---- the mesh, front toward -Y
bpy.ops.wm.read_factory_settings(use_empty=True)
if mode == "game":
    bpy.ops.import_scene.fbx(filepath=str(ASSETS / (name + ".fbx")))
    low = joined(); low.data.transform(Matrix.Rotation(math.pi, 4, "Z"))
    old_img = image(ASSETS / (name + ".png")); old_uv_name = low.data.uv_layers.active.name
    hi = low
else:
    bpy.ops.import_scene.gltf(filepath=str(P.OUT / name / f"{name}_{tag}.glb"))
    hi = joined()
    m = hi.data; nodes = [n for mt in m.materials if mt and mt.use_nodes for n in mt.node_tree.nodes if n.type == "TEX_IMAGE"]
    himg = nodes[0].image if nodes else None
    low = hi.copy(); low.data = hi.data.copy(); bpy.context.scene.collection.objects.link(low)

co = arr(hi.data.vertices, "co", 3); lo, up = co.min(0), co.max(0); mid = (lo + up) / 2; L = float((up - lo).max())
dist = 1.1 * L / 2 / math.tan(math.radians(10)); f = 1 / math.tan(math.radians(10))
me = hi.data; me.calc_loop_triangles()
htv = arr(me.loop_triangles, "vertices", 3, np.int32); htl = arr(me.loop_triangles, "loops", 3, np.int32)
bvh = BVHTree.FromPolygons([Vector(c) for c in co], htv.tolist())
if mode == "gen":
    huv = arr(me.uv_layers.active.data, "uv", 2)
    hpx = (np.array(himg.pixels[:], dtype=np.float32).reshape(himg.size[1], himg.size[0], -1)[..., :3]) if himg else None

# ---- reduce a generated mesh: drop crumbs, smooth the generator's ripples a little, then decimate
if mode == "gen":
    only(low)
    bm = bmesh.new(); bm.from_mesh(low.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=2e-4 * L)
    seen, islands = set(), []
    for v in bm.verts:
        if v in seen: continue
        isl, st = [], [v]; seen.add(v)
        while st:
            x = st.pop(); isl.append(x)
            for e in x.link_edges:
                w = e.other_vert(x)
                if w not in seen: seen.add(w); st.append(w)
        c = np.array([x.co for x in isl]); islands.append((isl, c.min(0), c.max(0)))
    # Crumbs, and small pieces standing off on their own (stray bits the views carried over), go.
    big = max(islands, key=lambda t: len(t[0])); keep = [big]
    drop = []
    for isl, lo_, hi_ in islands:
        if isl is big[0]: continue
        ext = float((hi_ - lo_).max())
        gap = float(np.maximum(0, np.maximum(big[1] - hi_, lo_ - big[2])).max())
        if len(isl) < 60 or ext < 0.02 * L or (gap > 0.03 * L and ext < 0.5 * L): drop += isl
    print("dropped pieces", len(drop))
    bmesh.ops.delete(bm, geom=drop, context="VERTS"); bm.to_mesh(low.data); bm.free()
    # Anything outside the prop's own outline in the front or side picture is a stray bit: cut it away.
    bm = bmesh.new(); bm.from_mesh(low.data); bm.faces.ensure_lookup_table(); cut = []
    for v, (d, r, upv) in CAMS.items():
        if v not in ("front", "left") or OWN or not (views_dir / f"mask_{v}.png").exists(): continue
        m = image(views_dir / f"mask_{v}.png")[..., 0] > 0.5
        for _ in range(5): m = m | np.roll(m, 1, 0) | np.roll(m, -1, 0) | np.roll(m, 1, 1) | np.roll(m, -1, 1)
        d, r, upv = np.array(d, float), np.array(r, float), np.array(upv, float); cam = mid + d * dist
        C = np.array([f.calc_center_median() for f in bm.faces]); rel = C - cam; z = -(rel @ d)
        u = 0.5 + 0.5 * f * (rel @ r) / z; w = 0.5 + 0.5 * f * (rel @ upv) / z
        h_, w_ = m.shape; inside = m[np.clip((w * h_).astype(int), 0, h_ - 1), np.clip((u * w_).astype(int), 0, w_ - 1)]
        cut += [bm.faces[i] for i in np.nonzero(~inside)[0]]
    cut = list(set(cut)); print("cut outside the outline", len(cut))
    if len(cut) > 0.12 * len(bm.faces):                             # the mesh and the pictures do not line up well enough to trust it
        print("too much to cut, left whole"); cut = []
    bmesh.ops.delete(bm, geom=cut, context="FACES"); bm.to_mesh(low.data); bm.free()
    for u in list(low.data.uv_layers): low.data.uv_layers.remove(u)
    low.data.materials.clear()
    if "outward" in a[5:]:                                          # a double skin (inside and out): keep the faces that look outward
        bm = bmesh.new(); bm.from_mesh(low.data); bm.faces.ensure_lookup_table(); ctr = Vector(mid)
        inner = [f for f in bm.faces if f.normal.dot(f.calc_center_median() - Vector((ctr.x, ctr.y, f.calc_center_median().z))) < 0 and abs(f.normal.z) < 0.7]
        top_in = [f for f in bm.faces if abs(f.normal.z) >= 0.7 and f.normal.z * (f.calc_center_median().z - ctr.z) < 0]
        print("inward faces", len(inner) + len(top_in)); bmesh.ops.delete(bm, geom=inner + top_in, context="FACES"); bm.to_mesh(low.data); bm.free()
    if "remesh" in a[5:]:                                           # torn or doubled shells the decimator cannot cope with: one clean skin first
        rm = low.modifiers.new("r", "REMESH"); rm.mode = "VOXEL"; rm.voxel_size = L / 160; bpy.ops.object.modifier_apply(modifier="r")
    sm = low.modifiers.new("s", "SMOOTH"); sm.factor = 0.5; sm.iterations = 3; bpy.ops.object.modifier_apply(modifier="s")
    for _ in range(6):
        n = len(low.data.polygons) if all(len(p.vertices) == 3 for p in low.data.polygons) else sum(len(p.vertices) - 2 for p in low.data.polygons)
        if n <= tris * 1.02: break
        d = low.modifiers.new("d", "DECIMATE"); d.ratio = max(tris / n, 0.0005); d.use_collapse_triangulate = True
        bpy.ops.object.modifier_apply(modifier="d")
    # flat areas the decimator leaves wavy: a light planar pass, asked for with 'flat'
    if "flat" in a[5:]:                                             # only where it holds up: on some meshes it tears holes
        d = low.modifiers.new("p", "DECIMATE"); d.decimate_type = "DISSOLVE"; d.angle_limit = math.radians(1.0); bpy.ops.object.modifier_apply(modifier="p")
    bm = bmesh.new(); bm.from_mesh(low.data); bmesh.ops.triangulate(bm, faces=bm.faces[:]); bm.to_mesh(low.data); bm.free()

# ---- texture layout: faces by the side they face, each side laid flat from there
lme = low.data
if mode == "game":
    old_uv = arr(lme.uv_layers[old_uv_name].data, "uv", 2)
lme.uv_layers.new(name="paint"); lme.uv_layers.active = lme.uv_layers["paint"]
bm = bmesh.new(); bm.from_mesh(lme); bm.faces.ensure_lookup_table(); lay = bm.loops.layers.uv["paint"]
names = list(SIDES); dirs = np.array([SIDES[k] for k in names], float)
for k, face in enumerate(bm.faces):
    n = np.array(face.normal); s = names[int(np.argmax(dirs @ n))]
    _, r, upv = CAMS.get(s, ((0, 0, -1), (1, 0, 0), (0, -1, 0)))
    r, upv = np.array(r, float), np.array(upv, float); k2 = ROOM[s] ** 0.5 / L; off = names.index(s) * 3.0
    for loop in face.loops:
        p = np.array(loop.vert.co) - mid
        loop[lay].uv = (off + (p @ r) * k2, (p @ upv) * k2)
bm.to_mesh(lme); bm.free()
only(low); bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.select_all(action="SELECT")
bpy.ops.uv.pack_islands(rotate=False, scale=True, margin=4 / size)
bpy.ops.object.mode_set(mode="OBJECT")

# ---- every texel: where it is on the mesh
lme.calc_loop_triangles()
lc = arr(lme.vertices, "co", 3); lt = arr(lme.loop_triangles, "vertices", 3, np.int32); ll = arr(lme.loop_triangles, "loops", 3, np.int32)
luv = arr(lme.uv_layers["paint"].data, "uv", 2)
pos = np.zeros((size, size, 3)); nor = np.zeros((size, size, 3)); best = np.full((size, size), -9.0)
tri_of = np.full((size, size), -1, np.int32); bar = np.zeros((size, size, 3))
for t in range(len(lt)):
    p = luv[ll[t]] * size; P3 = lc[lt[t]]
    n = np.cross(P3[1] - P3[0], P3[2] - P3[0]); n = n / (np.linalg.norm(n) + 1e-12)
    x0, y0 = np.maximum(np.floor(p.min(0)).astype(int) - 2, 0); x1, y1 = np.minimum(np.ceil(p.max(0)).astype(int) + 2, size)
    if x1 <= x0 or y1 <= y0: continue
    gx, gy = np.meshgrid(np.arange(x0, x1) + .5, np.arange(y0, y1) + .5)
    (ax, ay), (bx, by), (cx, cy) = p; den = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
    if abs(den) < 1e-12: continue
    l1 = ((by - cy) * (gx - cx) + (cx - bx) * (gy - cy)) / den; l2 = ((cy - ay) * (gx - cx) + (ax - cx) * (gy - cy)) / den; l3 = 1 - l1 - l2
    edge = np.sqrt(abs(den)) * np.minimum(np.minimum(l1, l2), l3)
    cur = best[y0:y1, x0:x1]; hit = (edge > -1.6) & (edge > cur) & (cur < 0)
    if not hit.any(): continue
    cur[hit] = np.minimum(edge[hit], 1)
    q = l1[..., None] * P3[0] + l2[..., None] * P3[1] + l3[..., None] * P3[2]
    pos[y0:y1, x0:x1][hit] = q[hit]; nor[y0:y1, x0:x1][hit] = n
    tri_of[y0:y1, x0:x1][hit] = t; bar[y0:y1, x0:x1][hit] = np.stack([l1, l2, l3], -1)[hit]
ys, xs = np.nonzero(best > -5); Q, N = pos[ys, xs], nor[ys, xs]
print("texels", len(Q), "of", size * size)

# ---- what is there already: the old texture, or the generator's colour
if mode == "game":
    tt, bb = tri_of[ys, xs], bar[ys, xs]
    uv_old = (old_uv[ll[tt]] * bb[..., None]).sum(1) % 1.0
    own = sample(old_img, uv_old[:, 0], uv_old[:, 1])
else:
    own = np.full((len(Q), 3), 0.5)
    if hpx is not None:
        hh, hw = hpx.shape[:2]
        for i in range(len(Q)):
            h, _, fi, _ = bvh.find_nearest(Vector(Q[i]))
            tri = co[htv[fi]]; v0, v1, v2 = tri[1] - tri[0], tri[2] - tri[0], np.array(h) - tri[0]
            d00, d01, d11, d20, d21 = v0 @ v0, v0 @ v1, v1 @ v1, v2 @ v0, v2 @ v1; de = d00 * d11 - d01 * d01 or 1e-12
            b, c = (d11 * d20 - d01 * d21) / de, (d00 * d21 - d01 * d20) / de
            u = (huv[htl[fi]] * np.array([[1 - b - c], [b], [c]])).sum(0)
            own[i] = hpx[int(u[1] * hh) % hh, int(u[0] * hw) % hw]

# ---- the views
acc = np.zeros_like(own); wsum = np.zeros(len(Q)); seen_any = np.zeros(len(Q), bool)
for v, (d, r, upv) in CAMS.items():
    fp = views_dir / f"view_{v}.png"
    if not fp.exists() or (mode == "gen" and OWN): continue
    px = image(fp)
    g = views_dir / f"mask_{v}.png"
    mask = image(g)[..., 0] if g.exists() else image(views_dir / f"guide_{v}.png", alpha=True)
    mask = erode(mask > 0.5, 3 if mode == "game" else 5).astype(np.float32)[..., None]
    d, r, upv = np.array(d, float), np.array(r, float), np.array(upv, float); cam = mid + d * dist
    rel = Q - cam; z = -(rel @ d); u = 0.5 + 0.5 * f * (rel @ r) / z; vv = 0.5 + 0.5 * f * (rel @ upv) / z
    face = N @ d; ok = face > 0.25
    for i in np.nonzero(ok)[0]:
        to = Vector(cam - Q[i]); ln = to.length; to /= ln
        if bvh.ray_cast(Vector(Q[i]) + to * 0.004 * L + Vector(N[i]) * 0.001 * L, to, ln)[0] is not None: ok[i] = False
    ok &= sample(mask, u, vv)[:, 0] > 0.5
    col = sample(px, u, vv)
    if mode == "gen": ok &= col.max(1) > 0.02                         # blacked-out backdrop (view_paint.py pick)
    wt = np.where(ok, np.clip((face - 0.25) / 0.75, 0, 1) ** 4 + 1e-4, 0)
    acc += col * wt[:, None]; wsum += wt; seen_any |= ok
    print(v, "paints", int(ok.sum()))
k = np.clip(wsum / 0.02, 0, 1)[:, None]
painted = acc / np.maximum(wsum, 1e-9)[:, None]
sel = seen_any
if sel.sum() > 50:                                                 # the old colours, brought to the painted tone
    gain = np.clip(np.median(painted[sel], 0) / np.maximum(np.median(own[sel], 0), 0.02), 0.6, 1.6)
    if mode == "gen": gain = np.full(3, float(np.clip(np.median(painted[sel].mean(1)) / max(np.median(own[sel].mean(1)), 0.02), 0.6, 1.6)))   # brightness only: the generator's own hues are not the paint's
    own = np.clip(own * gain, 0, 1)
final = own * (1 - k) + painted * k
print("unseen texels", int((~seen_any).sum()))

tex = np.zeros((size, size, 3), np.float32); tex[ys, xs] = final; known = best > -5
for _ in range(64):
    if known.all(): break
    s3, c3 = np.zeros_like(tex), np.zeros((size, size), np.float32)
    for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
        s3 += np.roll(tex * known[..., None], (dy, dx), (0, 1)); c3 += np.roll(known, (dy, dx), (0, 1))
    gr = ~known & (c3 > 0); tex[gr] = s3[gr] / c3[gr][:, None]; known |= gr
tex[~known] = final.mean(0)
out = bpy.data.images.new("tex", size, size, alpha=False); out.colorspace_settings.name = "Non-Color"
out.pixels = np.concatenate([tex, np.ones((size, size, 1), np.float32)], -1).ravel()
out.filepath_raw = str(ASSETS / (name + ".png")); out.file_format = "PNG"; out.save()

# ---- clean up the layers, a far version if heavy, back to the town's way round (front +Y), save
for u in [u for u in lme.uv_layers if u.name != "paint"]: lme.uv_layers.remove(u)
if mode == "gen" and hi is not low: bpy.data.objects.remove(hi)
objs = [low]
ntri = len(lme.polygons)
if mode == "gen" and ntri > FAR_OVER:
    far = low.copy(); far.data = low.data.copy(); bpy.context.scene.collection.objects.link(far); only(far)
    dm = far.modifiers.new("d", "DECIMATE"); dm.ratio = FAR / ntri; dm.use_collapse_triangulate = True; bpy.ops.object.modifier_apply(modifier="d")
    low.name = low.data.name = name + "_LOD0"; far.name = far.data.name = name + "_LOD1"; objs.append(far)
else:
    low.name = low.data.name = name
mat = bpy.data.materials.new(name)
for o in objs:
    o.data.transform(Matrix.Rotation(math.pi, 4, "Z"))
    if mode == "gen":                                               # feet on the ground in the middle; size set by props.py's height
        pass
    o.data.materials.clear(); o.data.materials.append(mat)
if mode == "gen":
    c2 = arr(low.data.vertices, "co", 3); b0, b1 = c2.min(0), c2.max(0)
    sc = P.PROPS[name][0] / (b1[2] - b0[2])
    if name == "boxcar": sc = 12.5 / (b1[0] - b0[0])                  # sized by length, as finish_props.py did
    for o in objs: o.data.transform(Matrix.Scale(sc, 4) @ Matrix.Translation(-Vector(((b0[0] + b1[0]) / 2, (b0[1] + b1[1]) / 2, b0[2]))))
    for o in objs:
        only(o); bpy.ops.object.shade_smooth_by_angle(angle=math.radians(35))
only(*objs)
bpy.ops.export_scene.fbx(filepath=str(ASSETS / (name + ".fbx")), use_selection=True, object_types={"MESH"}, add_leaf_bones=False, bake_anim=False,
                         mesh_smooth_type="FACE", path_mode="STRIP", embed_textures=False, apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True)
print("BAKED", name, ntri, "tris", [round(x, 2) for x in low.dimensions], "far" if len(objs) > 1 else "")
