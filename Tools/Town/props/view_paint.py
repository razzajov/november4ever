"""Paints real-looking surfaces over the straight-on guide pictures view_guides.py made.

    python view_paint.py [--seeds 1 2] [--views front left ...] [--tag paint] names...   -> out/<name>/views/<tag>_<view>_<seed>.png
    python view_paint.py --pick [--tag paint] [--choose front=2 ...] names...            -> out/<name>/views/view_<view>.png on black

Qwen-Image-Edit (ComfyUI) redraws each guide. Every guide is cropped to the prop first, so a narrow piece still gets the
full picture size, and pasted back where it was. Takes the GPU lock (.gpu-busy) itself.
PIECES says what each piece is and, per view, what to show; `same` names views that reuse another one mirrored.
"""
import argparse, json, shutil, sys, time
from pathlib import Path
import numpy as np
from PIL import Image, ImageOps
HERE = Path(__file__).resolve().parent
sys.path.insert(0, "D:/Projects/Asset-Pipeline")
from assetpipe import comfy as cf
import props as P
from paint_prompts import PIECES

PIPE = Path("D:/Projects/Asset-Pipeline")
LOCK = Path("D:/Projects/November-Forever/.gpu-busy")
ME = "look pass thread"
VIEWS = ("front", "left", "back", "right", "top")
KEEP_SAT = {"register", "washer", "dryer", "fridge", "filing_cabinet", "lockers", "lunch_table", "bus_seat", "cooler", "vending", "water_cooler", "arcade"}
WHERE = {"front": "the exact front view", "left": "the exact side view", "back": "the exact rear view", "right": "the exact side view",
         "top": "the exact view from straight above"}
HOLD = (" Keep the outline, camera, position, size and every part exactly where they are in the picture: nothing moves, nothing is added outside the"
        " outline. Straight-on elevation, no perspective change. Flat even overcast light, no strong shadows, no bright reflections, muted"
        " desaturated colours. Plain light grey background, no floor. The wear is subtle and believable, as on a real object kept in use for twenty"
        " years: light scuffs, faint grime in corners and along the bottom, small chips; no heavy rust, no drawn cracks or scribbled lines across"
        " flat surfaces, no drips.")


class Gpu:
    def __enter__(self):
        while True:
            if not LOCK.exists(): LOCK.write_text(ME); time.sleep(2)
            if LOCK.exists() and LOCK.read_text().strip() == ME: return self
            time.sleep(15)

    def __exit__(self, *a): LOCK.unlink(missing_ok=True)


def client(): return cf.Comfy("http://127.0.0.1:8188", "C:/New-Comfy-UI/output")


def frame(guide):
    """The square crop round the prop: (x0, y0, side)."""
    x0, y0, x1, y1 = guide.getchannel("A").point(lambda v: 255 if v > 20 else 0).getbbox()
    side = int(max(x1 - x0, y1 - y0) * 1.1); cx, cy = (x0 + x1) // 2, (y0 + y1) // 2
    return cx - side // 2, cy - side // 2, side


def cropped(guide, box, size=1024, bg=(205, 205, 205)):
    x, y, s = box
    im = Image.new("RGB", (s, s), bg); im.paste(guide, (-x, -y), guide)
    return im.resize((size, size), Image.LANCZOS)


def prompt(name, view):
    p = PIECES[name]
    say = p.get(view) or p.get("side" if view in ("left", "right") else "", "")
    look = p.get("look", "Turn this rough computer model into a real photograph of")
    return "%s %s. This is %s. %s%s" % (look, p["what"], WHERE[view], say, HOLD)


def paint(names, seeds, views, tag, denoise):
    cl = client(); jobs = []
    with Gpu():
        for n in names:
            folder = P.OUT / n / "views"
            for v in views or VIEWS:
                if v in PIECES[n].get("same", {}): continue
                guide = Image.open(folder / f"guide_{v}.png").convert("RGBA")
                tmp = folder / f"{n}_{tag}_{v}.png"; cropped(guide, frame(guide)).save(tmp); up = cl.upload_image(tmp); tmp.unlink()
                for s in seeds:
                    t = cf.load_template(PIPE / "workflows/qwen_edit_style_ref.api.json")
                    cf.set_inputs(t, "LoadImage", image=up); t["12"]["inputs"].update(steps=8, denoise=denoise)
                    cf.set_positive_prompt(t, prompt(n, v)); cf.set_seed(t, s)
                    cf.set_inputs(t, "SaveImage", filename_prefix=f"assetpipe/november_town/{n}_{tag}_{v}")
                    jobs.append((folder / f"{tag}_{v}_{s}.png", cl.queue(t)))
        for f, pid in jobs:
            got = [g for g in cl.output_files(cl.wait(pid, log=lambda *a: None)) if g.suffix == ".png"][-1]
            shutil.copy2(got, f); print("made", f.parent.parent.name, f.name, flush=True)


def main_parts(alpha):
    """The prop's outline without the stray crumbs the first mesh left floating beside it."""
    from scipy import ndimage
    m = np.asarray(alpha) > 20
    lab, n = ndimage.label(m)
    if n > 1:
        sizes = ndimage.sum(m, lab, range(1, n + 1)); keep = np.isin(lab, 1 + np.nonzero(sizes >= sizes.max() * 0.03)[0])
        m &= keep
    return Image.fromarray(np.where(m, np.asarray(alpha), 0).astype(np.uint8))


def pick(names, tag, choose, size=1024):
    """Back into the guide's frame, cut by the guide's own outline, on black."""
    for n in names:
        folder = P.OUT / n / "views"; done = {}; conf = PIECES[n]
        for v in VIEWS:
            if v in conf.get("same", {}): continue
            guide = Image.open(folder / f"guide_{v}.png").convert("RGBA"); x, y, s = frame(guide)
            want = choose.get(v, conf.get('seed', {}).get(v, 1))
            if str(want) == "guide":                                      # the painter drifted off the straight view: keep the plain render
                im = cropped(guide, (x, y, s), size=s, bg=(0, 0, 0))
            else:
                f = folder / f"{tag}_{v}_{want}.png"
                im = Image.open(f).convert("RGB").resize((s, s), Image.LANCZOS)
            if n not in KEEP_SAT:                                      # the painter's colours run a little hot for the fog
                g = im.convert("L").convert("RGB"); im = Image.blend(im, g, 0.18)
                # Where the painter's outline came out a little inside the guide's, its grey backdrop shows: black it out,
                # so the bake takes those texels from a neighbouring view instead.
                px = np.asarray(im).astype(np.int16); edge = np.concatenate([px[:8].reshape(-1, 3), px[-8:].reshape(-1, 3), px[:, :8].reshape(-1, 3), px[:, -8:].reshape(-1, 3)])
                bg = np.median(edge, 0); near = np.abs(px - bg).max(2) < 14
                from scipy import ndimage                              # only along the outline: a white panel inside stays
                ga = np.asarray(guide.getchannel("A").crop((x, y, x + s, y + s)).resize((s, s))) > 20
                near &= ~ndimage.binary_erosion(ga, iterations=max(4, s // 60))
                im = Image.fromarray(np.where(near[..., None], 0, px).astype(np.uint8))
            full = Image.new("RGB", guide.size); full.paste(im, (x, y))
            a = main_parts(guide.getchannel("A")); a.save(folder / f"mask_{v}.png")
            out = Image.new("RGB", guide.size); out.paste(full, (0, 0), a); done[v] = out
        for v, other in conf.get("same", {}).items():
            done[v] = ImageOps.mirror(done[other]) if {v, other} == {"left", "right"} else done[other].copy()
            m = Image.open(folder / f"mask_{other}.png"); (ImageOps.mirror(m) if {v, other} == {"left", "right"} else m).save(folder / f"mask_{v}.png")
        for v, im in done.items(): im.save(folder / f"view_{v}.png")
        print("picked", n)


if __name__ == "__main__":
    ap = argparse.ArgumentParser(); ap.add_argument("names", nargs="+"); ap.add_argument("--seeds", type=int, nargs="+", default=[1])
    ap.add_argument("--views", nargs="+"); ap.add_argument("--tag", default="paint"); ap.add_argument("--denoise", type=float, default=1.0)
    ap.add_argument("--pick", action="store_true"); ap.add_argument("--choose", nargs="*", default=[]); a = ap.parse_args()
    if a.pick: pick(a.names, a.tag, dict(c.split("=") for c in a.choose))
    else: paint(a.names, a.seeds, a.views, a.tag, a.denoise)
