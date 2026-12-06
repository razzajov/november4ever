"""Add a nasal oxygen cannula to a local's cleaned mesh (Walt). The mesh generator cannot make a tube this thin,
so it is modelled here: prongs under the nose, a tube along each cheek, over and behind each ear, joined under the
chin, then one line down into the jacket. Run between the pipeline's cleanup and rig stages, then redo the rig:

  blender -b --factory-startup --python Tools/Characters/add_cannula.py -- Walt_st
  python -m assetpipe run <project.toml> Walt_st --from rig --to motion --force

Edits out/<Name>/<Name>_clean.glb in place (the original is kept as <Name>_clean_before_cannula.glb).
The path is given relative to the head (front is -Y) and snapped just outside the skin, so it follows the face.
The tube's UVs all point at one pale texel of the hair, so it needs no texture space of its own.
"""
import bpy, bmesh, math, shutil, sys
from pathlib import Path
from mathutils import Vector
from mathutils.bvhtree import BVHTree

OUT = Path(__file__).resolve().parent / "out"
RADIUS = 0.0045      # thicker than real tubing so it still reads at game distance
LIFT = 0.006         # gap between skin and tube centre
SIDES = 5


def side_path(s, top):
    """Points for one side, s = +1 or -1, as (x, y, depth below the head top). Front is -Y. Measured on Walt."""
    pts = [(0.000, -0.125, 0.186),  # prong under the nose
           (0.022, -0.120, 0.188), (0.048, -0.105, 0.186), (0.072, -0.080, 0.178),  # along the cheek
           (0.092, -0.045, 0.168), (0.103, -0.005, 0.158),  # in front of the ear
           (0.108, 0.020, 0.130), (0.106, 0.040, 0.120),   # over the ear
           (0.104, 0.060, 0.135), (0.098, 0.062, 0.160),   # behind the ear
           (0.085, 0.050, 0.195), (0.068, 0.025, 0.225),   # down behind the jaw
           (0.040, -0.040, 0.255), (0.000, -0.060, 0.265)] # under the chin
    return [Vector((x * s, y, top - d)) for x, y, d in pts]


def smooth(points, n=3):
    """Catmull-Rom through the points, n segments per span."""
    out = []
    P = [points[0]] + points + [points[-1]]
    for i in range(1, len(P) - 2):
        p0, p1, p2, p3 = P[i - 1], P[i], P[i + 1], P[i + 2]
        for k in range(n):
            t = k / n
            out.append(0.5 * ((2 * p1) + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (-p0 + 3 * p1 - 3 * p2 + p3) * t ** 3))
    out.append(points[-1])
    return out


def stick(points, bvh, center):
    """Put each control point LIFT outside the nearest skin, whether it was inside or floating."""
    out = []
    for p in points:
        loc, nrm, _, _ = bvh.find_nearest(p)
        away = p - center; away.z = 0
        if nrm.dot(away) < 0:
            nrm = -nrm
        out.append(loc + nrm.normalized() * LIFT)
    return out


def snap(points, bvh, center):
    """Push any point that is inside the skin, or nearer than LIFT, out to LIFT along the surface normal."""
    out = []
    for p in points:
        loc, nrm, _, _ = bvh.find_nearest(p)
        if loc is None:
            out.append(p); continue
        away = p - center; away.z = 0
        if nrm.dot(away) < 0:
            nrm = -nrm
        out.append(p if (p - loc).dot(nrm) >= LIFT else loc + nrm.normalized() * LIFT)
    return out


def tube(bm, pts, uv_layer, uv):
    rings = []
    for i, p in enumerate(pts):
        t = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized()
        a = t.cross(Vector((0, 0, 1)))
        if a.length < 1e-4:
            a = t.cross(Vector((1, 0, 0)))
        a.normalize(); b = t.cross(a).normalized()
        rings.append([bm.verts.new(p + (a * math.cos(k * 2 * math.pi / SIDES) + b * math.sin(k * 2 * math.pi / SIDES)) * RADIUS)
                      for k in range(SIDES)])
    for r0, r1 in zip(rings, rings[1:]):
        for k in range(SIDES):
            f = bm.faces.new((r0[k], r0[(k + 1) % SIDES], r1[(k + 1) % SIDES], r1[k]))
            for l in f.loops:
                l[uv_layer].uv = uv
    for r in (rings[0], rings[-1]):
        f = bm.faces.new(r)
        for l in f.loops:
            l[uv_layer].uv = uv


for name in sys.argv[sys.argv.index("--") + 1:]:
    glb = OUT / name / f"{name}_clean.glb"
    keep = OUT / name / f"{name}_clean_before_cannula.glb"
    if not keep.exists():
        shutil.copy2(glb, keep)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(keep))
    o = [o for o in bpy.data.objects if o.type == "MESH"][0]
    bpy.context.view_layer.objects.active = o; o.select_set(True)
    me = o.data
    M = o.matrix_world
    vs = [M @ v.co for v in me.vertices]
    top = max(v.z for v in vs)
    head = [v for v in vs if v.z > top - 0.22]
    center = Vector((sum(v.x for v in head) / len(head), sum(v.y for v in head) / len(head), top - 0.13))

    # pale texel: the UV of the highest vertex (top of the white hair)
    uvl = me.uv_layers.active.data
    topv = max(range(len(me.vertices)), key=lambda i: me.vertices[i].co.z if o.matrix_world.is_identity else (M @ me.vertices[i].co).z)
    uv = next(uvl[li].uv.copy() for li in range(len(me.loops)) if me.loops[li].vertex_index == topv)

    bm = bmesh.new(); bm.from_mesh(me)
    bvh = BVHTree.FromBMesh(bm)
    Mi = M.inverted()
    uv_layer = bm.loops.layers.uv.active
    for s in (1, -1):
        pts = snap(smooth(stick([Mi @ p for p in side_path(s, top)], bvh, Mi @ center)), bvh, Mi @ center)
        tube(bm, pts, uv_layer, uv)
    # one line from under the chin down into the jacket
    drop = [Vector((0.0, -0.06, top - 0.265)), Vector((0.01, -0.07, top - 0.30)), Vector((0.02, -0.08, top - 0.34)),
            Vector((0.03, -0.10, top - 0.38))]
    tube(bm, snap([Mi @ p for p in smooth(drop)], bvh, Mi @ Vector((0, 0, top - 0.33))), uv_layer, uv)
    added = len(bm.faces) - len(me.polygons)
    bm.to_mesh(me); bm.free(); me.update()
    bpy.ops.export_scene.gltf(filepath=str(glb), export_format="GLB", use_selection=True, export_animations=False)
    print(f"CANNULA {name}: +{added} faces, head top {top:.3f}, uv {tuple(round(c, 3) for c in uv)}")
