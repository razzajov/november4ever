"""Hand fixes on the generated yard vehicles (shortfall evaluations Q and R), run once after car_lowpoly.py:
    blender -b -P vehicle_fixes.py -- backhoe      the broken upright slabs behind the cab cut away, a folded backhoe arm,
                                                   two stabiliser legs and a small bucket built on in the model's own yellow
    blender -b -P vehicle_fixes.py -- car_blocks   car_1 with its wheels cut off, to stand on blocks (car_blocks.fbx);
                                                   its texture is rusted and faded by props/vehicle_paint.py
Works in place on Assets/Town/Props/<name>.fbx (car_blocks is written new from car_1.fbx).
"""
import bpy, bmesh, sys
import numpy as np
from pathlib import Path
from mathutils import Vector
A = Path(__file__).resolve().parents[2].parent / "Assets" / "Town" / "Props"
job = sys.argv[sys.argv.index("--") + 1:][0]


def load(name):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(A / (name + ".fbx")))
    return [o for o in bpy.context.scene.objects if o.type == "MESH"]


def save(name, objs):
    for o in bpy.context.scene.objects: o.select_set(o in objs)
    bpy.ops.export_scene.fbx(filepath=str(A / (name + ".fbx")), use_selection=True, object_types={"MESH"}, add_leaf_bones=False, bake_anim=False,
                             mesh_smooth_type="FACE", path_mode="STRIP", embed_textures=False, apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True)


def world_bounds(objs):
    co = np.array([list(o.matrix_world @ v.co) for o in objs for v in o.data.vertices])
    return co.min(0), co.max(0)


def cut(o, test):
    """Delete the faces whose world centre passes test(x, y, z)."""
    bm = bmesh.new(); bm.from_mesh(o.data)
    kill = [f for f in bm.faces if test(*(o.matrix_world @ f.calc_center_median()))]
    bmesh.ops.delete(bm, geom=kill, context="FACES")
    bm.to_mesh(o.data); bm.free()
    return len(kill)


def yellow_uv(o):
    """A spot of the model's own texture that is its paint: the UV of the face whose colour is most like the body."""
    me = o.data; uv = me.uv_layers.active.data
    # The texture is not to hand in Blender's data reliably; the paint is the most common UV region on the top faces.
    best = None
    for p in me.polygons:
        if p.normal.z > 0.9:
            best = uv[p.loop_start].uv.copy(); break
    return best or Vector((0.5, 0.5))


def boxes(o, parts, uvpt):
    """Add boxes (centre, size, in the object's local space) to o, every corner on the one UV point."""
    bm = bmesh.new(); bm.from_mesh(o.data)
    uvl = bm.loops.layers.uv.active
    inv = o.matrix_world.inverted()
    for (c, s) in parts:
        made = bmesh.ops.create_cube(bm, size=1.0)
        for v in made["verts"]:
            v.co = inv @ (Vector(c) + Vector((v.co.x * s[0], v.co.y * s[1], v.co.z * s[2])))
        faces = {f for v in made["verts"] for f in v.link_faces}
        for f in faces:
            for l in f.loops: l[uvl].uv = uvpt
    bm.to_mesh(o.data); bm.free()


if job == "backhoe":
    objs = load("backhoe")
    lo, hi = world_bounds(objs)
    L = hi[0] - lo[0]
    # Which end is the loader bucket: the end whose low geometry reaches further out.
    co = np.array([list(o.matrix_world @ v.co) for o in objs for v in o.data.vertices])
    low = co[co[:, 2] < 0.6]
    front_is_plus = abs(low[:, 0].max() - hi[0]) < abs(low[:, 0].min() - lo[0])
    rear = lo[0] if front_is_plus else hi[0]
    back = 1 if not front_is_plus else -1          # +1: the rear is toward +x
    zcab = lo[2] + (hi[2] - lo[2]) * 0.55
    for o in objs:
        n = cut(o, lambda x, y, z: (x - rear) * -back < L * 0.2 and z > lo[2] + 1.45)
        print("CUT", o.name, n)
    # The backhoe: a swing post at the rear, the boom folded up and over, the dipper hanging down, the small bucket
    # tucked in; two stabiliser legs either side. Sizes from a 1990s loader-backhoe, the model being ~7 m long.
    r0 = rear - back * 0.25
    parts = [
        ((r0 + back * 0.15, 0, lo[2] + 1.15), (0.45, 0.7, 0.6)),                            # swing post
        ((r0 + back * 0.55, 0, lo[2] + 2.25), (0.28, 0.32, 2.2)),                           # boom, up
        ((r0 + back * 0.25, 0, lo[2] + 3.25), (0.9, 0.3, 0.3)),                             # boom knuckle, folded forward
        ((r0 - back * 0.25, 0, lo[2] + 2.45), (0.24, 0.26, 1.7)),                           # dipper, hanging down
        ((r0 - back * 0.1, 0, lo[2] + 1.45), (0.55, 0.55, 0.45)),                           # bucket
    ]
    for s in (-1, 1):
        parts.append(((r0 - back * 0.05, s * 1.05, lo[2] + 0.75), (0.22, 0.22, 1.3)))       # stabiliser legs
        parts.append(((r0 - back * 0.05, s * 1.15, lo[2] + 0.08), (0.4, 0.45, 0.12)))       # their feet
    for o in objs:
        boxes(o, parts if "LOD0" in o.name else parts[:5], yellow_uv(o))
    save("backhoe", objs)
    print("DONE backhoe")
elif job == "car_blocks":
    objs = load("car_1")
    lo, hi = world_bounds(objs)
    L = hi[0] - lo[0]
    longx = (hi[0] - lo[0]) > (hi[1] - lo[1])
    for o in objs:
        def wheel(x, y, z):
            a, b = (x, y) if longx else (y, x)
            ca = (lo[0] + hi[0]) / 2 if longx else (lo[1] + hi[1]) / 2
            half = (L if longx else hi[1] - lo[1]) / 2
            wa = [ca - half + 0.95, ca + half - 0.95]
            return any((a - w) ** 2 + (z - lo[2] - 0.32) ** 2 < 0.36 ** 2 for w in wa) and z < lo[2] + 0.68
        print("WHEELS CUT", o.name, cut(o, wheel))
        o.name = o.name.replace("car_1", "car_blocks"); o.data.name = o.name
    save("car_blocks", objs)
    print("DONE car_blocks")
elif job == "backhoe2":
    # Round 3 (evaluation T): the arm of upright boxes read as a goalpost and the loader bucket sank into the paving.
    # The boxes of round 2 are taken off (every corner on one UV point), the loader bucket is lifted to stand on the ground
    # level with the tyres, and the backhoe is built again folded for the road: the boom leaning forward over the swing
    # post, the dipper folded back down under it, the bucket curled in, all in the model's own yellow.
    import math
    objs = load("backhoe")
    for o in objs:
        bm = bmesh.new(); bm.from_mesh(o.data)
        uvl = bm.loops.layers.uv.active
        kill = [f for f in bm.faces if len({(round(l[uvl].uv.x, 5), round(l[uvl].uv.y, 5)) for l in f.loops}) == 1]
        bmesh.ops.delete(bm, geom=kill, context="FACES")
        loose = [v for v in bm.verts if not v.link_faces]
        bmesh.ops.delete(bm, geom=loose, context="VERTS")
        bm.to_mesh(o.data); bm.free()
        print("BOXES OFF", o.name, len(kill))
    lo, hi = world_bounds(objs)
    L = hi[0] - lo[0]
    co = np.array([list(o.matrix_world @ v.co) for o in objs for v in o.data.vertices])
    low = co[co[:, 2] < lo[2] + 0.6]
    front_is_plus = abs(low[:, 0].max() - hi[0]) < abs(low[:, 0].min() - lo[0])
    back = 1 if not front_is_plus else -1
    rear = lo[0] if front_is_plus else hi[0]
    front = hi[0] if front_is_plus else lo[0]
    # The tyres' bottom: the lowest point in the middle 60 % of the length (the loader bucket is at the very front).
    mid = co[np.abs(co[:, 0] - (lo[0] + hi[0]) / 2) < L * 0.3]
    tyre = mid[:, 2].min()
    # The loader bucket: what is in the front 18 % and below the axles; lift it to the tyres' bottom.
    def in_bucket(p):
        return (p[0] - front) * back > -L * 0.18 * 1 and (p[0] - front) * back <= 0.05 and p[2] < tyre + 0.9 if back == -1 else (front - p[0]) < L * 0.18 and p[2] < tyre + 0.9
    bpts = np.array([p for p in co if in_bucket(p)])
    dz = tyre - bpts[:, 2].min() if len(bpts) else 0.0
    print("TYRE", tyre, "BUCKET LIFT", dz)
    if abs(dz) > 0.005:
        for o in objs:
            inv = o.matrix_world.inverted()
            for v in o.data.vertices:
                w = o.matrix_world @ v.co
                if in_bucket(w):
                    v.co = inv @ (w + Vector((0, 0, dz)))
    lo2, hi2 = world_bounds(objs)

    def beam(o, a, b, w, t, uvpt):
        """A box from point a to point b (world), w wide across the machine and t thick, all corners on one UV point."""
        bm = bmesh.new(); bm.from_mesh(o.data)
        uvl = bm.loops.layers.uv.active
        inv = o.matrix_world.inverted()
        a, b = Vector(a), Vector(b)
        ax = (b - a); ln = ax.length; ax.normalize()
        side = Vector((0, 1, 0)); up = ax.cross(side).normalized()
        made = bmesh.ops.create_cube(bm, size=1.0)
        for v in made["verts"]:
            p = (a + b) / 2 + ax * (v.co.x * ln) + side * (v.co.y * w) + up * (v.co.z * t)
            v.co = inv @ p
        for f in {f for v in made["verts"] for f in v.link_faces}:
            for l in f.loops: l[uvl].uv = uvpt
        bm.to_mesh(o.data); bm.free()

    z0 = tyre
    r0 = rear - back * 0.35                                   # the swing post, just in from the rear
    P = lambda dx, z: (r0 - back * dx, 0.0, z0 + z)           # dx: metres toward the cab from the post
    post_top = P(0.0, 1.25)
    knuckle = P(1.25, 3.0)                                    # the boom leans forward over the cab's back
    wrist = P(0.35, 1.05)                                     # the dipper folds back down, tucked under the boom
    for o in objs:
        uvpt = yellow_uv(o)
        beam(o, P(-0.15, 0.55), P(0.15, 0.55), 0.7, 0.9, uvpt)                  # swing frame
        beam(o, post_top, knuckle, 0.32, 0.36, uvpt)                             # boom
        beam(o, knuckle, wrist, 0.26, 0.28, uvpt)                                # dipper
        beam(o, wrist, P(-0.25, 0.75), 0.55, 0.42, uvpt)                         # bucket, curled in
        if "LOD0" in o.name:
            for s in (-1, 1):
                beam(o, (r0 - back * 0.05, s * 0.95, z0 + 1.0), (r0 + back * 0.25, s * 1.2, z0 + 0.12), 0.2, 0.2, uvpt)   # stabiliser legs, down
                beam(o, (r0 + back * 0.12, s * 1.2, z0 + 0.06), (r0 + back * 0.38, s * 1.2, z0 + 0.06), 0.42, 0.12, uvpt)  # their feet
    save("backhoe", objs)
    print("DONE backhoe2")
elif job == "car_blocks2":
    # Round 3 (evaluation T): a front wheel was still on. Every wheel and tyre is cut: whatever is below the sill line
    # inside each wheel arch, front and back, both sides, whatever the wheels' real places are.
    objs = load("car_blocks")
    lo, hi = world_bounds(objs)
    longx = (hi[0] - lo[0]) > (hi[1] - lo[1])
    co = np.array([list(o.matrix_world @ v.co) for o in objs for v in o.data.vertices])
    a_ = co[:, 0] if longx else co[:, 1]
    ca, half = (a_.min() + a_.max()) / 2, (a_.max() - a_.min()) / 2
    # Where the wheels are: the low points (under 0.25 m) clustered at each end.
    lowp = a_[co[:, 2] < lo[2] + 0.25]
    ends = [lowp[lowp < ca].mean() if (lowp < ca).any() else ca - half + 0.9, lowp[lowp > ca].mean() if (lowp > ca).any() else ca + half - 0.9]
    print("WHEELS AT", ends)
    for o in objs:
        def wheel(x, y, z):
            a = x if longx else y
            return any(abs(a - w) < 0.5 for w in ends) and z < lo[2] + 0.62
        print("CUT", o.name, cut(o, wheel))
    save("car_blocks", objs)
    print("DONE car_blocks2")
elif job == "tow2":
    # Round 3 (evaluation T: the bed is a black tangle). The generated bed and boom behind the cab are cut away above the
    # chassis, and a plain wrecker's bed is built in their place: a flat black deck with a headboard and low rails, an
    # A-frame with its boom raked back over the deck, the cable and hook, the wheel-lift folded under the tail, and a
    # toolbox each side. The cab is at +x (its hood is the low end), the tail at -x.
    objs = load("tow_truck")
    img = bpy.data.images.load(str(A / "tow_truck.png"))
    W_, H_ = img.size
    px = np.array(img.pixels[:]).reshape(H_, W_, 4)[..., :3]
    lum = px.mean(-1)
    lum[:8, :] = 9; lum[-8:, :] = 9; lum[:, :8] = 9; lum[:, -8:] = 9
    yy, xx = np.unravel_index(np.argmin(lum), lum.shape)
    black = Vector(((xx + 0.5) / W_, (yy + 0.5) / H_))
    print("BLACK UV", black, lum.min())
    lo, hi = world_bounds(objs)
    xcab = lo[0] + (hi[0] - lo[0]) * 0.69                      # the back of the cab
    for o in objs:
        print("CUT", o.name, cut(o, lambda x, y, z: (x < xcab and z > 1.0) or z > 2.6))

    def beam(o, a, b, w, t, uvpt):
        bm = bmesh.new(); bm.from_mesh(o.data)
        uvl = bm.loops.layers.uv.active
        inv = o.matrix_world.inverted()
        a, b = Vector(a), Vector(b)
        ax = (b - a); ln = ax.length; ax.normalize()
        side = Vector((0, 1, 0)) if abs(ax.y) < 0.9 else Vector((1, 0, 0))
        up = ax.cross(side).normalized(); side = up.cross(ax).normalized()
        made = bmesh.ops.create_cube(bm, size=1.0)
        for v in made["verts"]:
            v.co = inv @ ((a + b) / 2 + ax * (v.co.x * ln) + side * (v.co.y * w) + up * (v.co.z * t))
        for f in {f for v in made["verts"] for f in v.link_faces}:
            for l in f.loops: l[uvl].uv = uvpt
        bm.to_mesh(o.data); bm.free()

    x0, x1 = lo[0] + 0.05, xcab
    for o in objs:
        full = "LOD0" in o.name
        beam(o, (x0, 0, 1.07), (x1, 0, 1.07), 2.3, 0.16, black)                       # deck
        beam(o, (x1 - 0.1, 0, 1.15), (x1 - 0.1, 0, 2.05), 2.2, 0.14, black)            # headboard
        if full:
            for s in (-1, 1):
                beam(o, (x0, s * 1.12, 1.27), (x1 - 0.2, s * 1.12, 1.27), 0.06, 0.08, black)          # low rails
                for xr in np.linspace(x0 + 0.1, x1 - 0.3, 5):
                    beam(o, (xr, s * 1.12, 1.15), (xr, s * 1.12, 1.3), 0.06, 0.06, black)
                beam(o, (x1 - 2.2, s * 1.05, 0.62), (x1 - 0.9, s * 1.05, 0.62), 0.32, 0.42, black)    # toolboxes
        apex = (x1 - 2.4, 0, 3.5)
        for s in (-1, 1):
            beam(o, (x1 - 0.9, s * 0.95, 1.15), apex, 0.14, 0.14, black)                 # the A-frame legs
            beam(o, (x0 + 1.1, s * 0.95, 1.15), apex, 0.12, 0.12, black)
        tip = (x0 - 0.35, 0, 3.0)
        beam(o, (x1 - 1.6, 0, 1.45), tip, 0.24, 0.26, black)                             # the boom, raked back
        if full:
            beam(o, tip, (x0 - 0.35, 0, 1.55), 0.025, 0.025, black)                      # cable
            beam(o, (x0 - 0.35, 0, 1.55), (x0 - 0.35, 0, 1.3), 0.12, 0.16, black)        # hook block
            beam(o, (x0 + 0.3, 0, 0.62), (x0 - 0.75, 0, 0.5), 0.22, 0.18, black)         # wheel-lift arm
            beam(o, (x0 - 0.75, -0.85, 0.5), (x0 - 0.75, 0.85, 0.5), 0.16, 0.16, black)  # its crossbar
    save("tow_truck", objs)
    print("DONE tow2")
