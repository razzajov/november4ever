"""Dolores: Walt's small green oxygen cylinder on a two-wheeled cart. Modelled from primitives, 2008 low-poly look.

  blender -b --factory-startup --python Tools/Characters/props/dolores.py

Writes Tools/Characters/out/props/Dolores.fbx and Dolores.png (256px colour map of flat, slightly noisy swatches). Copy both to Assets/Characters/Props, then
run the Unity menu "November Forever/Characters/Build Props" (batch: NovemberForever.Characters.PropBuilder.BuildAll)
to get the prefab at Resources "Props/dolores".

Origin is on the floor under the axle, front is -Y (Blender) = +Z in Unity, so the cart faces the way its owner walks
when it trails behind on the right. An empty named "Handle" marks the grip: parent it to a hand, or pull from it.
"""
import bpy, bmesh, math, random
from pathlib import Path
from mathutils import Vector, Matrix

ROOT = Path(__file__).resolve().parents[3]
OUT = ROOT / "Tools" / "Characters" / "out" / "props"   # staged; copied to Assets/Characters/Props once checked
OUT.mkdir(parents=True, exist_ok=True)
TEX = 256
GRID = 4                     # 4 x 4 swatches

# swatch index -> base colour (linear-ish sRGB 0..1), muted November palette
SW = {
    "tank":   (0.24, 0.38, 0.27),   # faded oxygen green
    "label":  (0.78, 0.76, 0.68),   # paper label band, yellowed
    "valve":  (0.55, 0.47, 0.30),   # dull brass
    "metal":  (0.50, 0.51, 0.52),   # regulator / hubs
    "frame":  (0.22, 0.23, 0.24),   # powder-coated cart frame
    "rubber": (0.08, 0.08, 0.08),   # tyres, grip
    "gauge":  (0.85, 0.85, 0.82),   # gauge face
}
KEYS = list(SW)


def swatch_uv(name):
    i = KEYS.index(name)
    cx, cy = (i % GRID + 0.5) / GRID, (i // GRID + 0.5) / GRID
    return cx, cy


def paint():
    img = bpy.data.images.new("Dolores", TEX, TEX)
    random.seed(7)
    px = [0.0] * (TEX * TEX * 4)
    cell = TEX // GRID
    for i, k in enumerate(KEYS):
        r, g, b = SW[k]
        x0, y0 = (i % GRID) * cell, (i // GRID) * cell
        for y in range(y0, y0 + cell):
            for x in range(x0, x0 + cell):
                n = 1 + (random.random() - 0.5) * 0.10 + math.sin(y * 0.7) * 0.015
                if k == "label" and (y - y0) % 9 < 2 and 8 < (x - x0) < cell - 8:
                    n *= 0.55                                   # printed lines on the label
                if k == "gauge" and abs((x - x0) - (y - y0)) < 2:
                    n *= 0.3                                    # gauge needle
                j = (y * TEX + x) * 4
                px[j:j + 4] = [min(1, r * n), min(1, g * n), min(1, b * n), 1.0]
    img.pixels = px
    img.filepath_raw = str(OUT / "Dolores.png")
    img.file_format = "PNG"
    img.save()
    return img


def add(bm, geom_fn, mat_name, xf):
    """Build a primitive into its own bmesh, transform it, map all its UVs into one swatch, merge into bm."""
    tmp = bmesh.new()
    geom_fn(tmp)
    bmesh.ops.transform(tmp, matrix=xf, verts=tmp.verts)
    cx, cy = swatch_uv(mat_name)
    uv = tmp.loops.layers.uv.verify()
    span = 0.8 / GRID / 2
    for f in tmp.faces:
        for l in f.loops:
            # spread a little so the noise shows, but stay inside the swatch
            co = l.vert.co
            l[uv].uv = (cx + span * math.sin(co.x * 31 + co.z * 7), cy + span * math.cos(co.y * 29 + co.z * 11))
    me = bpy.data.meshes.new("tmp")
    tmp.to_mesh(me); tmp.free()
    bm.from_mesh(me)
    bpy.data.meshes.remove(me)


def cyl(r, h, seg=10, cap=True):
    return lambda b: bmesh.ops.create_cone(b, cap_ends=cap, cap_tris=False, segments=seg, radius1=r, radius2=r, depth=h)


def cone(r1, r2, h, seg=10):
    return lambda b: bmesh.ops.create_cone(b, cap_ends=True, cap_tris=False, segments=seg, radius1=r1, radius2=r2, depth=h)


def box(sx, sy, sz):
    return lambda b: bmesh.ops.create_cube(b, size=1.0, matrix=Matrix.Diagonal((sx, sy, sz, 1)))


T = Matrix.Translation
RX = lambda a: Matrix.Rotation(math.radians(a), 4, "X")
RY = lambda a: Matrix.Rotation(math.radians(a), 4, "Y")

bpy.ops.wm.read_factory_settings(use_empty=True)
img = paint()
bm = bmesh.new()
bm.loops.layers.uv.verify()

TR, TB = 0.055, 0.075          # tank radius, tank base height
TH = 0.56                      # straight wall height
TY = -0.03                     # tank sits a little in front of the frame
# tank
add(bm, cyl(TR, TH, 12), "tank", T((0, TY, TB + TH / 2)))
add(bm, cone(TR, 0.022, 0.06, 12), "tank", T((0, TY, TB + TH + 0.03)))          # shoulder
add(bm, cyl(TR + 0.002, 0.12, 12, cap=False), "label", T((0, TY, TB + 0.30)))     # paper label band
# valve, regulator, gauge, tubing outlet
add(bm, cyl(0.016, 0.05, 8), "valve", T((0, TY, TB + TH + 0.085)))
add(bm, box(0.05, 0.035, 0.04), "metal", T((0, TY, TB + TH + 0.125)))
add(bm, cyl(0.022, 0.012, 10), "metal", T((0, TY - 0.024, TB + TH + 0.13)) @ RX(90))
add(bm, cyl(0.018, 0.004, 10), "gauge", T((0, TY - 0.031, TB + TH + 0.13)) @ RX(90))
add(bm, cyl(0.006, 0.04, 6), "metal", T((0.035, TY, TB + TH + 0.12)) @ RY(90))       # outlet barb
add(bm, cyl(0.010, 0.03, 6), "valve", T((0, TY, TB + TH + 0.16)))                     # valve key
# cart: base plate, two uprights, handle, retaining strap, axle, wheels, front foot
add(bm, box(0.15, 0.15, 0.012), "frame", T((0, TY, TB - 0.006)))
for x in (-0.075, 0.075):
    add(bm, box(0.016, 0.016, 0.90), "frame", T((x, 0.055, 0.50)) @ RX(-4))
    add(bm, box(0.016, 0.09, 0.016), "frame", T((x, 0.012, TB + 0.004)))            # plate to upright
    add(bm, box(0.016, 0.07, 0.014), "frame", T((x, 0.018, TB + 0.42)))              # strap arms
add(bm, box(0.17, 0.016, 0.016), "frame", T((0, 0.09, 0.95)))                        # top bar
add(bm, cyl(0.013, 0.12, 8), "rubber", T((0, 0.09, 0.95)) @ RY(90))                 # grip
add(bm, cyl(TR + 0.008, 0.025, 12, cap=False), "frame", T((0, TY, TB + 0.42)))       # strap round the tank
add(bm, cyl(0.007, 0.22, 6), "metal", T((0, 0.055, 0.07)) @ RY(90))                  # axle
for x in (-0.105, 0.105):
    add(bm, cyl(0.07, 0.03, 12), "rubber", T((x, 0.055, 0.07)) @ RY(90))            # tyre
    add(bm, cyl(0.035, 0.034, 8), "metal", T((x, 0.055, 0.07)) @ RY(90))            # hub
add(bm, box(0.10, 0.03, 0.03), "rubber", T((0, -0.09, 0.015)))                       # front foot
me = bpy.data.meshes.new("Dolores")
bm.to_mesh(me); bm.free()
obj = bpy.data.objects.new("Dolores", me)
bpy.context.scene.collection.objects.link(obj)
mat = bpy.data.materials.new("Dolores")
mat.use_nodes = True
tex = mat.node_tree.nodes.new("ShaderNodeTexImage"); tex.image = img
mat.node_tree.links.new(tex.outputs["Color"], mat.node_tree.nodes["Principled BSDF"].inputs["Base Color"])
me.materials.append(mat)
for p in me.polygons:
    p.use_smooth = False

handle = bpy.data.objects.new("Handle", None)
handle.location = (0, 0.09, 0.95)
handle.parent = obj
bpy.context.scene.collection.objects.link(handle)

tris = sum(len(p.vertices) - 2 for p in me.polygons)
for o in bpy.data.objects:
    o.select_set(True)
bpy.ops.export_scene.fbx(filepath=str(OUT / "Dolores.fbx"), use_selection=True, object_types={"MESH", "EMPTY"},
                         apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS", bake_space_transform=True,
                         axis_forward="-Z", axis_up="Y", path_mode="STRIP", embed_textures=False, add_leaf_bones=False)
print(f"DOLORES {tris} tris, size {tuple(round(v, 3) for v in obj.dimensions)} -> {OUT / 'Dolores.fbx'}")
