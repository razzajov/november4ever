"""Quick look at finished props: blender -b -P bake_preview.py -- <out.png> names...  (front three-quarter and back three-quarter, flat light)"""
import bpy, math, sys
from pathlib import Path
from mathutils import Vector
A = Path(__file__).resolve().parents[2].parent / "Assets" / "Town" / "Props"
a = sys.argv[sys.argv.index("--") + 1:]; out, names = a[0], a[1:]
tiles = []
for n in names:
    for side in (1, -1):
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.ops.import_scene.fbx(filepath=str(A / (n + ".fbx")))
        objs = [o for o in bpy.context.scene.objects if o.type == "MESH"]
        img = bpy.data.images.load(str(A / (n + ".png")))
        mat = bpy.data.materials.new("m"); mat.use_nodes = True; t = mat.node_tree.nodes.new("ShaderNodeTexImage"); t.image = img
        mat.node_tree.links.new(t.outputs[0], mat.node_tree.nodes["Principled BSDF"].inputs["Base Color"])
        for o in objs:
            o.hide_render = o.name.endswith("LOD1")
            o.data.materials.clear(); o.data.materials.append(mat)
        vis = [o for o in objs if not o.hide_render]
        pts = [o.matrix_world @ Vector(c) for o in vis for c in o.bound_box]
        mn = Vector([min(p[i] for p in pts) for i in range(3)]); mx = Vector([max(p[i] for p in pts) for i in range(3)]); c = (mn + mx) / 2; r = (mx - mn).length / 2
        sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sc.display.shading.light = "FLAT"; sc.display.shading.color_type = "TEXTURE"
        sc.view_settings.view_transform = "Standard"; sc.render.resolution_x = sc.render.resolution_y = 320
        cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
        cam.location = c + Vector((0.6 * side, 1.0 * side, 0.45)).normalized() * r * 3.4   # Blender +Y is the front of the file
        cam.rotation_euler = (c - cam.location).to_track_quat("-Z", "Y").to_euler()
        p = str(Path(out).with_suffix("")) + f"_{n}_{side}.png"; sc.render.filepath = p; bpy.ops.render.render(write_still=True); tiles.append(p)
W = 320; cols = 4; rows = (len(tiles) + cols - 1) // cols
sheet = bpy.data.images.new("s", W * cols, W * rows); import numpy as np
px = np.zeros((W * rows, W * cols, 4), np.float32)
for i, p in enumerate(tiles):
    im = bpy.data.images.load(p); q = np.array(im.pixels[:], np.float32).reshape(W, W, 4)
    r_, c_ = rows - 1 - i // cols, i % cols; px[r_ * W:(r_ + 1) * W, c_ * W:(c_ + 1) * W] = q
sheet.pixels = px.ravel(); sheet.filepath_raw = out; sheet.file_format = "PNG"; sheet.save()
