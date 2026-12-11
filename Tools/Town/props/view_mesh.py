"""Four-view mesh for props: car_mesh.py's Trellis.2 + Pixal3D multi-view workflow, run on out/<name>/views/view_*.png.

    python view_mesh.py [--tag mv1] [--seed N] names...      -> out/<name>/<name>_<tag>.glb
Takes the GPU lock. The mesh comes out standing, front toward -Y, like the views.
"""
import argparse, shutil, sys, time
from pathlib import Path
HERE = Path(__file__).resolve().parent
sys.path.insert(0, str(HERE))
import props as P
import car_mesh
from view_paint import Gpu, client

car_mesh.OUT = P.OUT

if __name__ == "__main__":
    ap = argparse.ArgumentParser(); ap.add_argument("names", nargs="+"); ap.add_argument("--tag", default="mv1"); ap.add_argument("--seed", type=int)
    a = ap.parse_args(); cl = client()
    with Gpu():
        for n in a.names:
            t0 = time.time()
            # Ahead of any painting already waiting in ComfyUI's queue.
            pid = cl._post_json("/prompt", {"prompt": car_mesh.workflow(cl, n, a.seed or P.PROPS[n][3]), "client_id": cl.client_id, "front": True})["prompt_id"]
            e = cl.wait(pid, log=lambda *x: None); g = [f for f in cl.output_files(e) if f.suffix == ".glb"]
            src = g[-1] if g else cl.find_by_prefix(f"assetpipe/november_town/{n}_raw4", {".glb"})
            dst = P.OUT / n / f"{n}_{a.tag}.glb"; shutil.copy2(src, dst)
            print("made", dst.name, dst.stat().st_size // 1000000, "MB in", int(time.time() - t0), "s", flush=True)
