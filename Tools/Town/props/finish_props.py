"""Turn the pipeline's cleaned prop meshes into game files.

    "C:/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b -P Tools/Town/props/finish_props.py -- [out_dir] [names...]

For every prop in props.py with out/<name>/<name>_clean.glb:
  - stands it up and squares it (the mesh arrives tipped and turned the way the concept picture saw it),
    long side along X, the side the picture showed facing -Y, then adds the quarter turns listed in YAW;
  - centres it, feet on the ground, at the height props.py gives;
  - writes <out_dir>/<name>.fbx and <name>.png (the colour map), and a check picture out/<name>/<name>_check.png
    showing a three-quarter view from the front (left) and the top (right, front at the top).
out_dir defaults to Assets/Town/Props. Run `props.py sheet check` afterwards and look before trusting the fronts.
"""
import bpy, math, os, shutil, sys
import numpy as np
from pathlib import Path
from mathutils import Matrix, Vector

HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import props as P

# Quarter turns (degrees, anticlockwise seen from above) after squaring up, found by looking at the check sheet.
YAW = {
    "bus_seat": 180,
}
# Sized by length, not height: metres along the long side.
LONG = {"car_1": 4.5, "car_2": 4.6, "car_3": 5.2, "car_4": 4.3, "car_5": 4.6, "car_6": 4.4, "bus": 10.6, "boxcar": 12.5}

# Models that came out worse than a hand-built piece (trees are also far too heavy for how many the town plants): left out, the town keeps the built one.
SKIP = {"shrub", "car_lift", "fryer", "ac_unit", "pallets", "tree", "tree_2"}
# Boxy furniture the generator crumpled: built by hand in furniture.py instead. Left as they are, not deleted.
HANDMADE = {"grocery_shelf", "laundry_cart", "register", "washer", "dryer", "fridge", "filing_cabinet", "lockers", "lunch_table", "bus_seat", "cooler",
            "vending", "water_cooler", "arcade", "crates", "oil_drum"}
sys.path.insert(0, str(Path(__file__).resolve().parent))
from home_furniture import HOME as _HOME          # the homes' furniture, home_furniture.py
HANDMADE |= set(_HOME)

argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
out_dir = Path(argv[0]) if argv else HERE.parents[2] / "Assets" / "Town" / "Props"
names = argv[1:] or list(P.PROPS)
out_dir.mkdir(parents=True, exist_ok=True)


def upright(obj):
    """The mesh arrives as the concept picture saw it: tipped toward the camera and turned to a three-quarter view.
    Finds the turn that stands it up and squares it. Made things are mostly flat faces that are either level or
    plumb, so the true up is the direction most of the surface is parallel or square to; the same idea about the
    vertical then squares the sides. Returns a 4x4 matrix."""
    me = obj.data
    n = np.empty(len(me.polygons) * 3); me.polygons.foreach_get("normal", n); n = n.reshape(-1, 3)
    a = np.empty(len(me.polygons)); me.polygons.foreach_get("area", a)
    a = a / max(a.sum(), 1e-9)

    def score(u):
        ang = np.degrees(np.arccos(np.clip(np.abs(n @ u), 0, 1)))
        return float((a * (np.exp(-(ang / 7.0) ** 2) + np.exp(-((90 - ang) / 7.0) ** 2))).sum())

    def direction(tilt, around):
        t, r = math.radians(tilt), math.radians(around)
        return np.array([math.sin(t) * math.cos(r), math.sin(t) * math.sin(r), math.cos(t)])

    best, best_s = (0.0, 0.0), -1
    for tilt in range(0, 52, 2):
        for around in range(0, 360, 10 if tilt else 360):
            sc = score(direction(tilt, around)) * (1 - 0.25 * tilt / 50)
            if sc > best_s: best, best_s = (tilt, around), sc
    for tilt in np.arange(max(0, best[0] - 2), best[0] + 2.01, 0.5):
        for around in np.arange(best[1] - 10, best[1] + 10.01, 1.0):
            sc = score(direction(tilt, around)) * (1 - 0.25 * tilt / 50)
            if sc > best_s: best, best_s = (float(tilt), float(around)), sc
    up = Vector(direction(*best))
    stand = up.rotation_difference(Vector((0, 0, 1))).to_matrix().to_4x4()

    m = np.array(stand.to_3x3())
    n2 = n @ m.T
    side = np.abs(n2[:, 2]) < 0.35
    best_yaw, best_ys = 0.0, -1
    if side.any():
        heading = np.degrees(np.arctan2(n2[side, 1], n2[side, 0]))
        for yaw in np.arange(0, 90, 1.0):
            off = (heading + yaw + 45) % 90 - 45
            sc = float((a[side] * np.exp(-(off / 7.0) ** 2)).sum())
            if sc > best_ys: best_yaw, best_ys = float(yaw), sc
    # Long things (cars, the bus, benches) are squared by their footprint instead: rounded bodywork has few
    # faces that point straight along or across, so the faces vote badly, but the long axis is plain.
    co = np.empty(len(me.vertices) * 3); me.vertices.foreach_get("co", co)
    flat = (co.reshape(-1, 3) @ m.T)[:, :2]
    flat = flat - flat.mean(0)
    vals, vecs = np.linalg.eigh(np.cov(flat.T))
    if vals[1] > vals[0] * 2.0:
        best_yaw = -math.degrees(math.atan2(vecs[1, 1], vecs[0, 1]))
    turn = Matrix.Rotation(math.radians(best_yaw), 4, "Z") @ stand
    return turn, best[0]


def pad_texture(obj, src, dst):
    """The generator's colour map is thousands of scraps on black. Seen small or far off, the black bleeds into the
    scraps and the model looks dirty and torn. Spread each scrap's edge colour out over the black around it."""
    img = bpy.data.images.load(str(src))
    w, h = img.size
    px = np.array(img.pixels[:], dtype=np.float32).reshape(h, w, 4)
    bpy.data.images.remove(img)
    uv = np.empty(len(obj.data.loops) * 2, dtype=np.float32)
    obj.data.uv_layers.active.data.foreach_get("uv", uv)
    uv = uv.reshape(-1, 2)
    used = np.zeros((h, w), dtype=bool)
    for poly in obj.data.polygons:                           # mark the texels each triangle covers
        pts = uv[poly.loop_start:poly.loop_start + poly.loop_total] % 1.0
        for k in range(1, len(pts) - 1):
            tri = np.array([pts[0], pts[k], pts[k + 1]]) * (w, h)
            x0, y0 = np.floor(tri.min(0)).astype(int) - 1; x1, y1 = np.ceil(tri.max(0)).astype(int) + 1
            x0, y0, x1, y1 = max(0, x0), max(0, y0), min(w, x1), min(h, y1)
            if x1 <= x0 or y1 <= y0: continue
            gx, gy = np.meshgrid(np.arange(x0, x1) + 0.5, np.arange(y0, y1) + 0.5)
            (ax, ay), (bx, by), (cx, cy) = tri
            den = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
            if abs(den) < 1e-9: continue
            l1 = ((by - cy) * (gx - cx) + (cx - bx) * (gy - cy)) / den
            l2 = ((cy - ay) * (gx - cx) + (ax - cx) * (gy - cy)) / den
            used[y0:y1, x0:x1] |= (l1 >= -0.08) & (l2 >= -0.08) & (l1 + l2 <= 1.08)
    rgb = px[..., :3] * used[..., None]
    known = used.astype(np.float32)
    for _ in range(48):                                      # grow outward one texel at a time
        if known.min() > 0: break
        acc = np.zeros_like(rgb); cnt = np.zeros_like(known)
        for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
            acc += np.roll(rgb, (dy, dx), (0, 1)); cnt += np.roll(known, (dy, dx), (0, 1))
        grow = (known == 0) & (cnt > 0)
        rgb[grow] = acc[grow] / cnt[grow][:, None]
        known[grow] = 1
    if known.min() == 0:
        rgb[known == 0] = rgb[known > 0].mean(0)
    out = bpy.data.images.new("padded", w, h, alpha=False)
    full = np.concatenate([rgb, np.ones((h, w, 1), dtype=np.float32)], axis=-1)
    out.pixels = full.ravel(); out.filepath_raw = str(dst); out.file_format = "PNG"; out.save()
    bpy.data.images.remove(out)


def detail_facing(obj, toward):
    """How much is going on in the side of the object seen from the given direction (+1: from +Y, -1: from -Y):
    doors, screens, shelves and drawers make edges; a plain back makes few."""
    sc = bpy.context.scene
    ws = [v.co for v in obj.data.vertices]
    mn = Vector((min(w.x for w in ws), min(w.y for w in ws), min(w.z for w in ws)))
    mx = Vector((max(w.x for w in ws), max(w.y for w in ws), max(w.z for w in ws)))
    c = (mn + mx) / 2
    cam = bpy.data.objects.new("probe", bpy.data.cameras.new("probe")); sc.collection.objects.link(cam)
    cam.data.type = "ORTHO"; cam.data.ortho_scale = max(mx.x - mn.x, mx.z - mn.z) * 1.05
    cam.location = c + Vector((0, 20 * toward, 0))
    cam.rotation_euler = (c - cam.location).to_track_quat("-Z", "Y").to_euler()
    sc.camera = cam
    sc.render.resolution_x = sc.render.resolution_y = 160
    path = str(P.OUT / ("_probe_%d.png" % (toward + 1))); sc.render.filepath = path
    bpy.ops.render.render(write_still=True)
    bpy.data.objects.remove(cam, do_unlink=True)
    img = bpy.data.images.load(path)
    px = np.array(img.pixels[:], dtype=np.float32).reshape(160, 160, 4)[..., :3]
    bpy.data.images.remove(img); os.remove(path)
    grey = px.mean(axis=2)
    inside = np.abs(px - px[2, 2]).max(axis=2) > 0.04           # not the backdrop
    core = inside & np.roll(inside, 3, 0) & np.roll(inside, -3, 0) & np.roll(inside, 3, 1) & np.roll(inside, -3, 1)
    if core.sum() < 50:
        return 0.0
    gx = np.abs(grey - np.roll(grey, 1, 1)); gy = np.abs(grey - np.roll(grey, 1, 0))
    return float((gx + gy)[core].mean())


def setup_render():
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"
    sh = sc.display.shading
    sh.light = "FLAT"; sh.color_type = "TEXTURE"
    sc.render.resolution_x, sc.render.resolution_y = 512, 256
    sc.render.image_settings.file_format = "PNG"
    sc.render.film_transparent = False
    sc.world = sc.world or bpy.data.worlds.new("W")
    sh.background_type = "VIEWPORT"; sh.background_color = (0.55, 0.55, 0.57)


def render_check(obj, path):
    sc = bpy.context.scene
    ws = [obj.matrix_world @ v.co for v in obj.data.vertices]
    mn = Vector((min(w.x for w in ws), min(w.y for w in ws), min(w.z for w in ws)))
    mx = Vector((max(w.x for w in ws), max(w.y for w in ws), max(w.z for w in ws)))
    c = (mn + mx) / 2; size = max(mx.x - mn.x, mx.y - mn.y, mx.z - mn.z) * 1.15
    shots = []
    q = Vector((-14, 14, 9))
    for tag, loc, rot in (("front", c + q, None), ("top", c + Vector((0, 0, 20)), (0, 0, 0))):
        cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam)
        cam.data.type = "ORTHO"; cam.data.ortho_scale = size; cam.location = loc; cam.rotation_euler = rot if rot else (c - loc).to_track_quat("-Z", "Y").to_euler()
        sc.camera = cam
        sc.render.resolution_x = sc.render.resolution_y = 256
        p = str(path) + "_" + tag + ".png"; sc.render.filepath = p
        bpy.ops.render.render(write_still=True); shots.append(p)
        bpy.data.objects.remove(cam, do_unlink=True)
    a, b = bpy.data.images.load(shots[0]), bpy.data.images.load(shots[1])
    w = 256
    pa, pb = list(a.pixels), list(b.pixels)
    out = bpy.data.images.new("check", w * 2, w)
    px = [0.0] * (w * 2 * w * 4)
    for y in range(w):
        px[y * w * 8: y * w * 8 + w * 4] = pa[y * w * 4:(y + 1) * w * 4]
        px[y * w * 8 + w * 4:(y + 1) * w * 8] = pb[y * w * 4:(y + 1) * w * 4]
    out.pixels = px; out.filepath_raw = str(path); out.file_format = "PNG"; out.save()
    for s in shots:
        os.remove(s)


report = []
for name in names:
    if name in HANDMADE:
        continue
    if name in SKIP:
        for ext in (".fbx", ".png"):
            (out_dir / (name + ext)).unlink(missing_ok=True)
        continue
    if name not in P.PROPS:
        print("unknown prop", name); continue
    folder = P.OUT / name
    glb = folder / (name + "_clean.glb")
    if not glb.exists():
        print("no mesh yet for", name); continue
    bpy.ops.wm.read_factory_settings(use_empty=True)
    setup_render()
    bpy.ops.import_scene.gltf(filepath=str(glb))
    meshes = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    for o in list(bpy.context.scene.objects):
        if o.type != "MESH":
            bpy.data.objects.remove(o, do_unlink=True)
    bpy.ops.object.select_all(action="DESELECT")
    for o in meshes:
        o.select_set(True)
    bpy.context.view_layer.objects.active = meshes[0]
    if len(meshes) > 1:
        bpy.ops.object.join()
    obj = bpy.context.view_layer.objects.active
    bpy.ops.object.parent_clear(type="CLEAR_KEEP_TRANSFORM")
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)

    turn, tilt = upright(obj)
    obj.data.transform(turn)
    obj.data.update()
    xs = [v.co.x for v in obj.data.vertices]; ys = [v.co.y for v in obj.data.vertices]
    quarter = 0
    if max(ys) - min(ys) > (max(xs) - min(xs)) * 1.02:
        quarter = 90                                       # long side along X
    cam = Matrix.Rotation(math.radians(quarter), 4, "Z") @ turn @ Vector((0, -1, 0, 0))
    if cam.y > 0:
        quarter += 180                                     # the side the picture showed faces -Y
    obj.data.transform(Matrix.Rotation(math.radians(quarter), 4, "Z"))
    obj.data.update()
    # The picture's side is often an end, not the front. The front is the long side with more to look at.
    front, back = detail_facing(obj, -1), detail_facing(obj, 1)
    flipped = back > front * 1.2
    # Leave the front facing +Y: after the FBX export and Unity's axis conversion that is Unity's +Z, the way
    # every town piece faces. (The check picture is therefore taken from behind and to one side.)
    obj.data.transform(Matrix.Rotation(math.radians((0 if flipped else 180) + YAW.get(name, 0)), 4, "Z"))
    obj.data.update()
    xs = [v.co.x for v in obj.data.vertices]; ys = [v.co.y for v in obj.data.vertices]; zs = [v.co.z for v in obj.data.vertices]
    height = P.PROPS[name][0]
    scale = height / max(1e-6, max(zs) - min(zs))
    if name in LONG:
        scale = LONG[name] / max(1e-6, max(xs) - min(xs)); height = (max(zs) - min(zs)) * scale
    obj.data.transform(Matrix.Translation((-(max(xs) + min(xs)) / 2, -(max(ys) + min(ys)) / 2, -min(zs))))
    obj.data.transform(Matrix.Scale(scale, 4))
    obj.data.update()
    obj.name = obj.data.name = name
    for poly in obj.data.polygons:
        poly.use_smooth = True

    render_check(obj, folder / (name + "_check.png"))
    bpy.ops.object.select_all(action="DESELECT"); obj.select_set(True); bpy.context.view_layer.objects.active = obj
    bpy.ops.export_scene.fbx(filepath=str(out_dir / (name + ".fbx")), use_selection=True, object_types={"MESH"},
                             add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE", path_mode="STRIP",
                             embed_textures=False, apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True)
    tex = folder / ("TEX_%s_D.png" % name)
    if tex.exists():
        pad_texture(obj, tex, out_dir / (name + ".png"))
    sx = (max(xs) - min(xs)) * scale; sy = (max(ys) - min(ys)) * scale
    report.append("%-16s %5.2f wide  %5.2f deep  %5.2f high  tipped %4.1f  front %.3f back %.3f%s  %5d tris" % (name, sx, sy, height, tilt, front, back, " FLIPPED" if flipped else "", sum(len(p.vertices) - 2 for p in obj.data.polygons)))

(P.OUT / "_sizes.txt").write_text("\n".join(report), encoding="utf-8")
print("\n".join(report))
print("finished", len(report), "props ->", out_dir)
