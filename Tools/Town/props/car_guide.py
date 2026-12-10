"""Straight-on guide renders of a car's first (single-picture) mesh, so the four views agree on shape and perspective.

    blender -b -P car_guide.py -- <car> [turn]    -> out/<car>/views/guide_{front,left,back,right}.png

Stands <car>_raw.glb up and squares it (finish_props.upright), nose toward -Y after `turn` extra degrees, and renders
it through the camera Pixal3DMultiViewConditioning assumes: 20 degree lens, level, longest side 1/1.1 of the frame.
"""
import bpy, math, re, sys
import numpy as np
from pathlib import Path
from mathutils import Matrix, Vector
HERE = Path(__file__).resolve().parent
src = (HERE / "finish_props.py").read_text(encoding="utf-8")
exec(re.search(r"def upright\(.*?(?=\ndef )", src, re.S).group(0))

argv = sys.argv[sys.argv.index("--") + 1:]
car, turn = argv[0], float(argv[1]) if len(argv) > 1 else 0.0
folder = HERE / "out" / car / "views"; folder.mkdir(exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=str(HERE / "out" / car / f"{car}_raw.glb"))
o = next(x for x in bpy.context.scene.objects if x.type == "MESH")
o.data.transform(o.matrix_world); o.matrix_world = Matrix()
o.data.transform(upright(o)[0])
co = np.empty(len(o.data.vertices) * 3); o.data.vertices.foreach_get("co", co); co = co.reshape(-1, 3)
quarter = 90 if np.ptp(co[:, 0]) > np.ptp(co[:, 1]) else 0
o.data.transform(Matrix.Rotation(math.radians(quarter + turn), 4, "Z")); o.data.update()
o.data.vertices.foreach_get("co", c2 := np.empty(co.size)); co = c2.reshape(-1, 3)
mid = Vector((co.max(0) + co.min(0)) / 2); L = float(np.ptp(co[:, 1])); print("SIZE", np.ptp(co, axis=0) / L)
sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"
sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "TEXTURE"; sc.view_settings.view_transform = "Standard"; sc.view_settings.exposure = 0.9
sc.render.resolution_x = sc.render.resolution_y = 1024; sc.render.film_transparent = True
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.angle = math.radians(20); dist = 1.1 * L / 2 / math.tan(math.radians(10))
for v, d in (("front", (0, -1, 0)), ("left", (1, 0, 0)), ("back", (0, 1, 0)), ("right", (-1, 0, 0))):
    d = Vector(d); cam.location = mid + d * dist; cam.rotation_euler = (-d).to_track_quat("-Z", "Z" if False else "Y").to_euler()
    sc.render.filepath = str(folder / f"guide_{v}.png"); bpy.ops.render.render(write_still=True)
