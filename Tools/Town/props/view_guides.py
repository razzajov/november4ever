"""Straight-on guide pictures of props: front, left, back, right and top, all at one scale.

    blender -b -P view_guides.py -- game|raw <name> [names...]      -> out/<name>/views/guide_<view>.png, sheet row

game: the finished model in Assets/Town/Props (the hand-built furniture), as it stands in the town.
raw:  the generator's first full-detail mesh, stood up and squared and turned the way finish_props.py would
      (its turn is worked out on <name>_clean.glb and reused here). Add :90, :180 or :270 to a name to turn it further.
Same camera as car_guide.py, the one Pixal3DMultiViewConditioning expects: 20 degree lens, level, the longest side
1/1.1 of the frame. The front faces -Y here; left is the prop's own left.
"""
import bpy, math, re, sys
import numpy as np
from pathlib import Path
from mathutils import Matrix, Vector
HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import props as P
src = (HERE / "finish_props.py").read_text(encoding="utf-8")
for fn in ("upright", "detail_facing", "setup_render"):
    exec(re.search(r"def %s\(.*?(?=\n\n\n)" % fn, src, re.S).group(0))
import os
ASSETS = HERE.parents[2] / "Assets" / "Town" / "Props"
VIEWS = (("front", (0, -1, 0)), ("left", (1, 0, 0)), ("back", (0, 1, 0)), ("right", (-1, 0, 0)), ("top", (0, 0, 1)))


def joined():
    ms = [o for o in bpy.context.scene.objects if o.type == "MESH"]
    bpy.ops.object.select_all(action="DESELECT")
    for o in ms: o.select_set(True)
    bpy.context.view_layer.objects.active = ms[0]
    if len(ms) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active
    o.data.transform(o.matrix_world); o.parent = None; o.matrix_world = Matrix()
    return o


def size(o):
    co = np.empty(len(o.data.vertices) * 3); o.data.vertices.foreach_get("co", co); co = co.reshape(-1, 3)
    return co.min(0), co.max(0)


def standing(name):
    """The turn finish_props.py gives this prop, ending with the front toward -Y."""
    bpy.ops.wm.read_factory_settings(use_empty=True); setup_render()
    bpy.ops.import_scene.gltf(filepath=str(P.OUT / name / (name + "_clean.glb")))
    o = joined(); turn, _ = upright(o); o.data.transform(turn); lo, up = size(o)
    q = 90 if up[1] - lo[1] > (up[0] - lo[0]) * 1.02 else 0
    if (Matrix.Rotation(math.radians(q), 4, "Z") @ turn @ Vector((0, -1, 0, 0))).y > 0: q += 180
    o.data.transform(Matrix.Rotation(math.radians(q), 4, "Z"))
    if detail_facing(o, 1) > detail_facing(o, -1) * 1.2: q += 180
    return Matrix.Rotation(math.radians(q), 4, "Z") @ turn


def load(kind, name, extra):
    if kind == "game":
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.ops.import_scene.fbx(filepath=str(ASSETS / (name + ".fbx")))
        o = joined(); o.data.transform(Matrix.Rotation(math.pi, 4, "Z"))            # files face +Y
        mat = bpy.data.materials.new("m"); mat.use_nodes = True
        t = mat.node_tree.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(str(ASSETS / (name + ".png")))
        mat.node_tree.links.new(t.outputs[0], mat.node_tree.nodes["Principled BSDF"].inputs["Base Color"])
        mat.node_tree.nodes.active = t
        o.data.materials.clear(); o.data.materials.append(mat)
    elif kind.startswith("glb"):                                   # glb:<tag> - a mesh as it came, for checking
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.ops.import_scene.gltf(filepath=str(P.OUT / name / (name + "_" + kind[4:] + ".glb")))
        o = joined()
    else:
        m = standing(name)
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.ops.import_scene.gltf(filepath=str(P.OUT / name / (name + "_raw.glb")))
        o = joined(); o.data.transform(Matrix.Rotation(math.radians(extra), 4, "Z") @ m)
    return o


def render(o, folder, prefix="guide_"):
    lo, up = size(o); mid = Vector((lo + up) / 2); L = float((up - lo).max())
    sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"
    sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "TEXTURE"
    sh.show_cavity = True; sh.cavity_type = "BOTH"
    sc.view_settings.view_transform = "Standard"; sc.view_settings.exposure = 0.6
    sc.render.resolution_x = sc.render.resolution_y = 1024; sc.render.film_transparent = True
    sc.render.image_settings.file_format = "PNG"
    cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.angle = math.radians(20); dist = 1.1 * L / 2 / math.tan(math.radians(10)); cam.data.clip_end = dist * 3
    for v, d in VIEWS:
        d = Vector(d); cam.location = mid + d * dist
        cam.rotation_euler = (0, 0, 0) if v == "top" else (-d).to_track_quat("-Z", "Y").to_euler()      # top: front at the bottom
        sc.render.filepath = str(folder / f"{prefix}{v}.png"); bpy.ops.render.render(write_still=True)
    print("GUIDE", folder.parent.name, [round(float(x), 3) for x in up - lo])


if __name__ == "__main__":
    a = sys.argv[sys.argv.index("--") + 1:]
    for n in a[1:]:
        n, _, extra = n.partition(":")
        folder = P.OUT / n / "views"; folder.mkdir(parents=True, exist_ok=True)
        render(load(a[0], n, float(extra or 0)), folder, "check_" if a[0].startswith("glb") else "guide_")
