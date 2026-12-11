"""Raw car mesh from the four views car_views.py made, with ComfyUI's Pixal3DMultiViewConditioning.

    python car_mesh.py <car> [--swap] [--seed N]      -> out/<car>/<car>_raw4.glb

Takes the asset pipeline's own mesh workflow and swaps its single-picture input for the four-view one, so the pipeline
folder stays untouched. Needs the GPU lock. --swap exchanges left and right.
"""
import argparse, shutil, sys, time
from pathlib import Path
sys.path.insert(0, "D:/Projects/Asset-Pipeline")
from assetpipe import comfy as cf
import numpy as np
from PIL import Image
from scipy import ndimage
from car_views import OUT, PIPE, client
import props as P


MODEL = "pixal3d_multiview_int8_convrot.safetensors"     # huggingface.co/Comfy-Org/Pixal3D, diffusion_models, 5.2 GB


def lifted(path, k):
    """Near-black tyres and glass vanish against the black canvas: lift the car's shadows, leave the canvas black."""
    im = Image.open(path).convert("RGB")
    if k == 1.0: return im
    px = np.asarray(im, dtype=np.float32) / 255
    on = ndimage.binary_fill_holes(px.max(2) > 0.02)
    on = ndimage.binary_opening(on, iterations=2)
    return Image.fromarray((np.where(on[..., None], 0.10 + 0.90 * px ** (1 / k), 0) * 255).clip(0, 255).astype(np.uint8))


def workflow(cl, car, seed, swap=False, fov=20.0, views=("front", "left", "back", "right"), lift=1.0):
    t = cf.load_template(PIPE / "workflows/trellis2_pixal3d.api.json")
    node = {"clip_vision_model": ["15", 0], "fov": fov}
    for i, v in enumerate(views):
        src = {"left": "right", "right": "left"}.get(v, v) if swap else v
        f = OUT / car / "views" / f"view_{src}.png"
        tmp = f.with_name(f"{car}_{f.name}"); lifted(f, lift).save(tmp)         # ComfyUI's upload folder is flat
        t[str(900 + i)] = {"class_type": "LoadImage", "inputs": {"image": cl.upload_image(tmp)}}
        node[v] = [str(900 + i), 0]; tmp.unlink()
    t["910"] = {"class_type": "Pixal3DMultiViewConditioning", "inputs": node}
    t["314"]["inputs"]["on_false"] = ["910", 0]; t["315"]["inputs"]["on_false"] = ["910", 1]
    t["314"]["inputs"]["on_true"] = ["910", 0]; t["315"]["inputs"]["on_true"] = ["910", 1]
    # The four-view input has its own model. The single-picture one runs without an error but mixes up front and back.
    have = cl._get("/object_info/UNETLoader")["UNETLoader"]["input"]["required"]["unet_name"][0]
    if MODEL not in have: raise SystemExit("missing ComfyUI model: diffusion_models/" + MODEL)
    for n in t.values():
        if n["class_type"] == "UNETLoader" and "pixal3d" in n["inputs"]["unet_name"]: n["inputs"]["unet_name"] = MODEL
    cf.set_inputs(t, "PrimitiveBoolean", value=False); cf.set_seed(t, seed)
    cf.set_inputs(t, "Save3DAdvanced", filename_prefix=f"assetpipe/november_town/{car}_raw4")
    keep, stack = set(), [k for k, n in t.items() if n["class_type"] == "Save3DAdvanced"]
    while stack:                                                             # only what the saved mesh needs
        k = stack.pop()
        if k in keep: continue
        keep.add(k); stack += [x[0] for x in t[k]["inputs"].values() if isinstance(x, list) and x and str(x[0]) in t]
    return {k: n for k, n in t.items() if k in keep}


if __name__ == "__main__":
    ap = argparse.ArgumentParser(); ap.add_argument("car"); ap.add_argument("--swap", action="store_true")
    ap.add_argument("--seed", type=int); ap.add_argument("--tag", default="raw4")
    ap.add_argument("--views", nargs="+", default=["front", "left", "back", "right"]); ap.add_argument("--lift", type=float, default=1.0); a = ap.parse_args()
    cl = client(); t0 = time.time()
    pid = cl.queue(workflow(cl, a.car, a.seed or P.PROPS[a.car][3], a.swap, views=a.views, lift=a.lift))
    e = cl.wait(pid); g = [f for f in cl.output_files(e) if f.suffix == ".glb"]
    src = g[-1] if g else cl.find_by_prefix(f"assetpipe/november_town/{a.car}_raw4", {".glb"})
    dst = OUT / a.car / f"{a.car}_{a.tag}.glb"; shutil.copy2(src, dst)
    print("made", dst, dst.stat().st_size // 1000000, "MB in", int(time.time() - t0), "s")
