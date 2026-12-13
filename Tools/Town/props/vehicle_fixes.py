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
