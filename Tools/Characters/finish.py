"""Game export for November Forever locals. Run after the pipeline's rig stage:

  "C:/Program Files/Blender Foundation/Blender 5.2/blender.exe" -b --factory-startup --python Tools/Characters/finish.py -- Tyler Elena

Writes Assets/Characters/Models/<Name>_rigged.fbx (mesh + shared skeleton, no embedded textures: the pipeline's own
FBX embeds the 4K originals) and <Name>.png (the 256px colour map; normal and ORM maps are left out for the flat 2008 look).
"""
import bpy, shutil, sys
from pathlib import Path
from mathutils import Matrix, Vector

HERE = Path(__file__).resolve().parent
OUT = HERE / "out"
DEST = HERE.parent.parent / "Assets" / "Characters" / "Models"
DEST.mkdir(parents=True, exist_ok=True)

for name in sys.argv[sys.argv.index("--") + 1:]:
    bpy.ops.wm.open_mainfile(filepath=str(OUT / name / f"{name}_rigged.blend"))
    arm = next(o for o in bpy.data.objects if o.type == "ARMATURE")
    meshes = [o for o in bpy.data.objects if o.type == "MESH" and o.find_armature() == arm]
    # Unity's Humanoid avatar expects a T-pose rest and the shared skeleton rests in an A-pose. Pose the arms level,
    # bake that into the mesh and make it the new rest pose. Same bones, same names, same weights.
    arm.data.pose_position = "POSE"
    for pb in arm.pose.bones:
        pb.matrix_basis.identity()
    bpy.context.view_layer.update()
    for bname in ("LeftArm", "LeftForeArm", "RightArm", "RightForeArm"):
        pb = arm.pose.bones[bname]
        d = (pb.tail - pb.head).normalized()
        target = Vector((1.0 if pb.head.x > 0 else -1.0, 0.0, 0.0))
        q = d.rotation_difference(target).to_matrix().to_4x4()
        pb.matrix = Matrix.Translation(pb.head) @ q @ Matrix.Translation(-pb.head) @ pb.matrix
        bpy.context.view_layer.update()
    for o in meshes:
        bpy.ops.object.select_all(action="DESELECT")
        o.hide_set(False); o.select_set(True); bpy.context.view_layer.objects.active = o
        for m in [m for m in o.modifiers if m.type == "ARMATURE"]:
            bpy.ops.object.modifier_apply(modifier=m.name)
    bpy.ops.object.select_all(action="DESELECT")
    arm.hide_set(False); arm.select_set(True); bpy.context.view_layer.objects.active = arm
    bpy.ops.object.mode_set(mode="POSE")
    bpy.ops.pose.armature_apply(selected=False)
    bpy.ops.object.mode_set(mode="OBJECT")
    for o in meshes:
        o.modifiers.new("Armature", "ARMATURE").object = arm
    arm.data.pose_position = "REST"
    bpy.ops.object.select_all(action="DESELECT")
    for o in [arm, *meshes]:
        o.hide_set(False); o.select_set(True)
    bpy.context.view_layer.objects.active = arm
    fbx = DEST / f"{name}_rigged.fbx"
    bpy.ops.export_scene.fbx(filepath=str(fbx), use_selection=True, object_types={"ARMATURE", "MESH"},
                             add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE",
                             path_mode="STRIP", embed_textures=False)
    shutil.copy2(OUT / name / f"TEX_{name}_D.png", DEST / f"{name}.png")
    tris = sum(len(p.vertices) - 2 for o in meshes for p in o.data.polygons)
    print(f"FINISH {name}: {fbx.name} {fbx.stat().st_size // 1024} KB, {tris} tris, {len(arm.data.bones)} bones")
