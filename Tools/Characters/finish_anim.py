"""Game export for SkinTokens-rigged locals with their Kimodo clips. Run after the pipeline's motion stage
(plain Python, no Blender needed):

  python Tools/Characters/finish_anim.py Tyler_st:Tyler Elena_st:Elena

For each <asset>:<Name> it copies the pipeline's out/<asset>/<asset>_anim.fbx (mesh, rig, one take per clip, no embedded
textures) to Assets/Characters/Models/<Name>_anim.fbx and the 256px colour map to <Name>.png.

The pipeline's own FBX is used as is on purpose: re-exporting the saved .blend from Blender 5.2 lost every clip but
one (actions come back without their slots bound). Bones therefore keep SkinTokens' names (bone_0..N); the shared
humanoid names for each are in out/<asset>/manifest.json under stages.rig.info.humanoid, and written next to the
model as <Name>_bones.json for game code that needs a head or hand bone.
"""
import json, shutil, sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
OUT = HERE / "out"
DEST = HERE.parent.parent / "Assets" / "Characters" / "Models"
DEST.mkdir(parents=True, exist_ok=True)

for spec in sys.argv[1:]:
    asset, name = spec.split(":")
    man = json.loads((OUT / asset / "manifest.json").read_text(encoding="utf-8"))
    fbx = DEST / f"{name}_anim.fbx"
    shutil.copy2(man["stages"]["motion"]["outputs"]["fbx"], fbx)
    outs = man["stages"]["cleanup"]["outputs"]
    shutil.copy2(outs.get("tex_D") or outs["texture"], DEST / f"{name}.png")
    (DEST / f"{name}_bones.json").write_text(json.dumps(man["stages"]["rig"]["info"]["humanoid"], indent=1), encoding="utf-8")
    print(f"FINISH {name}: {fbx.name} {fbx.stat().st_size // 1024} KB, clips {list(man['stages']['motion']['info']['clips'])}")
