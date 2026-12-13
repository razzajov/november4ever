"""A low side render of a prop, to look under it: blender -b -P side_look.py -- <name> <out.png>"""
import bpy, math, sys
from pathlib import Path
from mathutils import Vector
A = Path(__file__).resolve().parents[2].parent / "Assets" / "Town" / "Props"
n, out = sys.argv[sys.argv.index("--") + 1:][:2]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=str(A / (n + ".fbx")))
objs = [o for o in bpy.context.scene.objects if o.type == "MESH"]
for o in objs:
    if o.name.endswith("LOD1"): o.hide_render = True
sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sc.display.shading.light = "FLAT"; sc.display.shading.color_type = "OBJECT"
sc.render.resolution_x, sc.render.resolution_y = 1600, 700
for o in objs: o.color = (0.8, 0.3, 0.3, 1)
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
bb = [o.matrix_world @ Vector(c) for o in objs if not o.hide_render for c in o.bound_box]
mid = sum(bb, Vector()) / len(bb); L = max((p - mid).length for p in bb)
cam.location = mid + Vector((0, -2.2 * L, -0.05 * L)); cam.rotation_euler = (math.radians(92), 0, 0)
sc.world = bpy.data.worlds.new("w"); sc.world.color = (1, 1, 1)
sc.render.filepath = out; bpy.ops.render.render(write_still=True)
