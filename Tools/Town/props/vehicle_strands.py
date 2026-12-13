"""Find and remove the thin loose strands under the vehicle models (evaluation R: "a stray thin curved line hanging
between the wheels" on every pipeline vehicle).
    blender -b -P vehicle_strands.py -- [--fix] names...       (Assets/Town/Props/<name>.fbx, in place with --fix)
A strand is a connected piece of the mesh that is long and has next to no thickness: its smallest bounding size is
under 4 cm while its longest is over 25 cm, or it has fewer than 24 faces and lies wholly under the sill (below 0.45 m).
"""
import bpy, bmesh, sys
from pathlib import Path
A = Path(__file__).resolve().parents[2].parent / "Assets" / "Town" / "Props"
args = sys.argv[sys.argv.index("--") + 1:]
fix = "--fix" in args
names = [a for a in args if not a.startswith("--")]
for n in names:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.fbx(filepath=str(A / (n + ".fbx")))
    total = 0
    for o in [o for o in bpy.context.scene.objects if o.type == "MESH"]:
        bm = bmesh.new(); bm.from_mesh(o.data); bm.faces.ensure_lookup_table()
        seen, kill = set(), []
        for f in bm.faces:
            if f.index in seen: continue
            stack, isl = [f], []
            seen.add(f.index)
            while stack:
                g = stack.pop(); isl.append(g)
                for e in g.edges:
                    for h in e.link_faces:
                        if h.index not in seen: seen.add(h.index); stack.append(h)
            co = [o.matrix_world @ v.co for g in isl for v in g.verts]
            lo = [min(c[i] for c in co) for i in range(3)]; hi = [max(c[i] for c in co) for i in range(3)]
            size = sorted(hi[i] - lo[i] for i in range(3))
            if (size[0] < 0.04 and size[2] > 0.25 and len(isl) < 400) or (len(isl) < 24 and hi[2] - min(c[2] for c in co) < 0.3 and hi[2] < 0.45):
                kill += isl
        print("STRANDS", n, o.name, len(kill), "faces")
        total += len(kill)
        if fix and kill:
            bmesh.ops.delete(bm, geom=list(set(kill)), context="FACES")
            bm.to_mesh(o.data)
        bm.free()
    if fix and total:
        for o in bpy.context.scene.objects: o.select_set(o.type == "MESH")
        bpy.ops.export_scene.fbx(filepath=str(A / (n + ".fbx")), use_selection=True, object_types={"MESH"}, add_leaf_bones=False, bake_anim=False,
                                 mesh_smooth_type="FACE", path_mode="STRIP", embed_textures=False, apply_scale_options="FBX_SCALE_ALL", bake_space_transform=True)
        print("FIXED", n)
