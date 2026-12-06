"""Remove floating scraps the mesh generator sometimes leaves beside a character (they steal the arm weights).
Run between the pipeline's cleanup and rig stages, then redo the rig:

  blender -b --factory-startup --python Tools/Characters/drop_debris.py -- Elena
  python -m assetpipe run <project.toml> Elena --only rig --force

Edits out/<Name>/<Name>_clean.glb in place (the original is kept as <Name>_clean_before_debris.glb).
A scrap = geometry more than about 5 cm away from the main body (grouped on a 5 cm grid).
"""
import bpy, bmesh, shutil, sys
from pathlib import Path
from mathutils import Vector

CELL = 0.05
OUT = Path(__file__).resolve().parent / "out"

for name in sys.argv[sys.argv.index("--") + 1:]:
    glb = OUT / name / f"{name}_clean.glb"
    keep = OUT / name / f"{name}_clean_before_debris.glb"
    if not keep.exists():
        shutil.copy2(glb, keep)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=str(keep))
    removed = 0
    for o in [o for o in bpy.data.objects if o.type == "MESH"]:
        bm = bmesh.new(); bm.from_mesh(o.data)
        # the decimated mesh is hundreds of unwelded pieces, so group by position instead of by shared edges:
        # 5 cm cells, flood-filled through neighbouring cells; the biggest group is the character
        cell = lambda co: (int(co.x // CELL), int(co.y // CELL), int(co.z // CELL))
        cells = {}
        for v in bm.verts:
            cells.setdefault(cell(v.co), []).append(v)
        group, groups = {}, []
        for c0 in cells:
            if c0 in group:
                continue
            gid = len(groups); groups.append(0); stack = [c0]; group[c0] = gid
            while stack:
                x, y, z = stack.pop(); groups[gid] += len(cells[(x, y, z)])
                for dx in (-1, 0, 1):
                    for dy in (-1, 0, 1):
                        for dz in (-1, 0, 1):
                            n = (x + dx, y + dy, z + dz)
                            if n in cells and n not in group:
                                group[n] = gid; stack.append(n)
        main = max(range(len(groups)), key=groups.__getitem__)
        doomed = [f for f in bm.faces if all(group[cell(v.co)] != main for v in f.verts)]
        removed = len(groups) - 1
        islands = groups
        bmesh.ops.delete(bm, geom=doomed, context="FACES")
        bm.to_mesh(o.data); bm.free()
        print(f"DEBRIS {name}: {len(islands)} pieces, removed {removed} scraps ({len(doomed)} faces), size {[round(d, 3) for d in o.dimensions]}")
    bpy.ops.object.select_all(action="SELECT")
    bpy.ops.export_scene.gltf(filepath=str(glb), export_format="GLB", use_selection=True, export_animations=False)
