"""Four matching straight-on views of a car, from its three-quarter concept picture.

    python car_views.py try  <car> [--seeds 1 2 3] [--views left front back]   candidates in out/<car>/views/
    python car_views.py pick <car> left=<file> front=<file> back=<file>        -> out/<car>/views/view_{front,left,back,right}.png

`try` edits the concept with Qwen-Image-Edit (ComfyUI) into flat side, front and rear elevations.
`pick` cuts the picked ones out and puts all four on square black canvases at one scale, the way ComfyUI's
Pixal3DMultiViewConditioning wants them. The right side is the left side mirrored, so the two always agree.
Left means the car's own left: its nose points to the left of the picture.
Needs the GPU lock (.gpu-busy) like every other ComfyUI run.
"""
import argparse, json, shutil, sys
from pathlib import Path
import numpy as np
from PIL import Image, ImageOps

HERE = Path(__file__).resolve().parent
sys.path.insert(0, "D:/Projects/Asset-Pipeline")
from assetpipe import comfy as cf

PIPE = Path("D:/Projects/Asset-Pipeline")
OUT = HERE / "out"
KEEP = (" Keep exactly the same vehicle: the same shape, proportions, paint colour, windows, trim, wheels and lights."
        " Flat orthographic technical elevation with no perspective, camera level with the middle of the vehicle."
        " The whole vehicle in frame, centred, with empty space all around. Even flat shadowless lighting."
        " Plain flat light grey background, no ground, no shadow. Opaque black windows.")
VIEWS = {
    "left": "Turn the camera to show the exact side view of this vehicle, a perfect side profile with the front bumper at the left of the picture"
            " and the rear at the right. Both wheels are seen as perfect circles. The front grille and the tailgate are not visible.",
    "front": "Turn the camera to show the exact front view of this vehicle, seen head-on from straight ahead. The grille, both headlights and the"
             " windscreen face the camera symmetrically. The sides of the vehicle are not visible.",
    "back": "Turn the camera to show the exact rear view of this vehicle, seen from straight behind. The back end, both tail lights, the rear"
            " bumper and the rear window face the camera symmetrically. The front and the sides of the vehicle are not visible.",
}


# `clean` starts from car_guide.py's renders instead: shape and perspective already right, only the surface is redrawn.
CLEAN = ("Redraw the vehicle in this picture as a clean, finished game model. Keep the outline, camera, position, size and every part exactly"
         " where they are. Smooth flat body panels with crisp straight door gaps and panel lines, no ripples, no dents, no smears."
         " Plain even faded paint. Evenly lit, no reflections, no shadow."
         " All windows are plain opaque near-black glass. Plain light grey background. ")
PART = {"left": "Exact side view. Round black tyres with plain steel wheels.",
        "front": "Exact front view, symmetrical. Crisp grille, two headlights, amber indicators, steel bumper with a blank number plate.",
        "back": "Exact rear view, symmetrical. A plain smooth closed back end, one upright red tail light at each outer corner, a plain"
                " straight steel bumper with a blank number plate, one dark rear window. No tow hitch, no machinery below the bumper."}


# What each car is, said to the redraw so faded or stained guides still come out in one even paint.
KIND = {
    "car_1": "The vehicle is a 1990s four-door family sedan in plain dark blue paint with black rubber bumpers.",
    "car_2": "The vehicle is a boxy 1980s station wagon in plain beige paint with black bumpers.",
    "car_3": "The vehicle is an old pickup truck in plain dark red paint.",
    "car_4": "The vehicle is a small plain 1990s four-door car in light silver-grey paint with black rubber bumpers.",
    "car_5": "The vehicle is a boxy old van in plain cream white paint with a black roof rack.",
    "bus": "The vehicle is a small-town county transit bus in plain off-white paint with one dark green stripe under the windows and a dark"
           " green lower skirt, black bumpers.",
    "car_6": "The vehicle is a late 1990s four-door sedan in plain dark green paint with black rubber bumpers.",
}
# The yard vehicles (2026-12-13): what each is, and per view what it shows where it is not a car.
KIND.update({
    "backhoe": "The vehicle is a 1990s backhoe loader tractor in plain faded yellow paint: front loader bucket down, small glass cab, big black rear tyres, the digging arm folded at the back.",
    "tow_truck": "The vehicle is a classic 1990s wrecker tow truck: a dark navy blue cab, a black steel bed with tool boxes, a black boom rising over the rear with a hook on a chain, black tyres on grey steel wheels.",
    "box_truck": "The vehicle is a 1990s box truck: a white cab with a tall plain white rectangular cargo box behind it.",
    "cruiser": "The vehicle is a late 1990s police patrol sedan: white with black front doors and black hood, a light bar on the roof, a push bar in front.",
    "camper": "The vehicle is a 1980s travel trailer caravan: a white aluminium box with rounded front corners and one faded brown stripe, a tow hitch on a jack stand.",
    "utility_trailer": "The vehicle is a small enclosed grey sheet-metal cargo trailer on one axle with a tow hitch on a jack stand.",
    "boat_trailer": "The vehicle is a small aluminium fishing boat with an outboard motor tilted up, on a galvanised steel boat trailer with one axle and a tow hitch.",
})
OWN = {
    "backhoe": {"front": "Exact front view, symmetrical. The wide loader bucket across the bottom, the engine hood, the glass cab above, two headlights.",
                "back": "Exact rear view, symmetrical. The folded digging arm and its small bucket up against the back of the cab, two stabiliser legs raised, big black rear tyres at the sides."},
    "tow_truck": {"back": "Exact rear view, symmetrical. The black steel bed and tool boxes, the black boom rising above with its hook on a chain, red tail lights low at the corners."},
    "box_truck": {"back": "Exact rear view, symmetrical. The tall plain white cargo box with a closed roll-up door, red tail lights low at the corners, a steel bumper."},
    "camper": {"front": "Exact front view, symmetrical. The rounded white front of the trailer with one small dark window, the A-frame tow hitch on its jack stand below.",
               "back": "Exact rear view, symmetrical. The flat white back of the trailer, one small dark window, red tail lights low at the corners, a spare wheel."},
    "utility_trailer": {"front": "Exact front view, symmetrical. The grey V-nose of the box, the A-frame tow hitch on its jack stand below.",
                        "back": "Exact rear view, symmetrical. The closed grey ramp door with two hinges, red tail lights low at the corners."},
    "boat_trailer": {"front": "Exact front view, symmetrical. The pointed bow of the boat on the trailer, the winch post, the tow hitch on its jack stand below.",
                     "back": "Exact rear view, symmetrical. The flat stern of the boat with the outboard motor tilted up, the trailer's two wheels and lights below."},
}
BACK = ("Exact rear view, symmetrical. A smooth closed boot lid or tail door, plain red tail lights at the outer corners, a straight"
        " black bumper, one blank light grey number plate, one dark rear window. No tow hitch, no machinery below the bumper.")


# The bus is not the same on both sides (the door), so it gets its own right side instead of a mirrored left.
BUS = {
    "front": "Exact front view, symmetrical. A large black windscreen, an empty black destination board above it, rectangular headlights with"
             " amber indicators, a straight black bumper with a blank number plate. No machinery below the bumper.",
    "left": "Exact side view of the driver's side, no door. Five large passenger windows of opaque black glass with thin frames. Round black tyres with"
            " plain steel wheels. Nothing hangs below the body.",
    "right": "Exact side view of the door side: a narrow folding two-leaf door with black glass at the front, right at the nose, then five large passenger windows"
             " of opaque black glass with thin frames. Round black tyres with plain steel wheels. Nothing hangs below the body.",
    "back": "Exact rear view, symmetrical. One black rear window, a plain closed engine cover, a red tail light at each lower corner, a straight black"
            " bumper with a blank light grey number plate. No machinery below the bumper.",
}


def clean(car, seeds, views, denoise=0.8):
    cl = client(); folder = OUT / car / "views"
    jobs = []
    for v in views:
        g = Image.open(folder / f"guide_{v}.png"); bg = Image.new("RGB", g.size, (200, 200, 200)); bg.paste(g, (0, 0), g)
        tmp = folder / f"{car}_guide_{v}.png"; bg.save(tmp); up = cl.upload_image(tmp); tmp.unlink()
        for s in seeds:
            t = cf.load_template(PIPE / "workflows/qwen_edit_style_ref.api.json")
            cf.set_inputs(t, "LoadImage", image=up); t["12"]["inputs"]["steps"] = 8
            t["12"]["inputs"]["denoise"] = denoise          # below 1 it cannot wander off the guide's outline
            cf.set_positive_prompt(t, CLEAN + KIND[car] + " " + (BUS[v] if car == "bus" else OWN[car][v] if v in OWN.get(car, {}) else BACK if v == "back" and car != "car_3" and car not in OWN else PART[v])); cf.set_seed(t, s)
            cf.set_inputs(t, "SaveImage", filename_prefix=f"assetpipe/november_town/{car}_clean_{v}")
            jobs.append((f"{v}_{s}_{int(denoise * 100)}", cl.queue(t)))
    for name, pid in jobs:
        f = [f for f in cl.output_files(cl.wait(pid)) if f.suffix == ".png"][-1]
        shutil.copy2(f, folder / f"clean_{name}.png"); print("made", name, flush=True)


def client():
    return cf.Comfy("http://127.0.0.1:8188", "C:/New-Comfy-UI/output")


def trial(car, seeds, views, lora):
    cl = client(); folder = OUT / car / "views"; folder.mkdir(parents=True, exist_ok=True)
    src = cl.upload_image(OUT / car / f"{car}_concept.png")
    jobs = []
    for v in views:
        for s in seeds:
            t = cf.load_template(PIPE / "workflows/qwen_edit_style_ref.api.json")
            cf.set_inputs(t, "LoadImage", image=src)
            if lora:
                t["15"] = {"class_type": "LoraLoaderModelOnly", "inputs": {"model": ["2", 0],
                           "lora_name": "Qwen-Edit-2509-Multiple-angles.safetensors", "strength_model": lora}}
                t["3"]["inputs"]["model"] = ["15", 0]
            t["12"]["inputs"]["steps"] = 8
            cf.set_positive_prompt(t, VIEWS[v] + KEEP); cf.set_seed(t, s)
            cf.set_inputs(t, "SaveImage", filename_prefix=f"assetpipe/november_town/{car}_{v}")
            jobs.append((f"{v}_{s}{'L' if lora else ''}", cl.queue(t)))
    for name, pid in jobs:
        f = [f for f in cl.output_files(cl.wait(pid)) if f.suffix == ".png"][-1]
        shutil.copy2(f, folder / f"try_{name}.png"); print("made", name, flush=True)


def cut(path, whole=False):
    """RGB + alpha, cropped to the car. Background removal runs in ComfyUI (BiRefNet)."""
    cl = client()
    t = {"1": {"class_type": "LoadImage", "inputs": {"image": cl.upload_image(path)}},
         "2": {"class_type": "LoadBackgroundRemovalModel", "inputs": {"bg_removal_name": "birefnet.safetensors"}},
         "3": {"class_type": "RemoveBackground", "inputs": {"bg_removal_model": ["2", 0], "image": ["1", 0]}},
         "4": {"class_type": "MaskToImage", "inputs": {"mask": ["3", 0]}},
         "5": {"class_type": "SaveImage", "inputs": {"images": ["4", 0], "filename_prefix": "assetpipe/november_town/mask"}}}
    m = [f for f in cl.output_files(cl.wait(cl.queue(t))) if f.suffix == ".png"][-1]
    im = Image.open(path).convert("RGB"); a = Image.open(m).convert("L").resize(im.size)
    im.putalpha(a)
    if whole: return im
    return im.crop(a.point(lambda v: 255 if v > 128 else 0).getbbox())


def pick(car, chosen, size=1024):
    folder = OUT / car / "views"
    if all(Path(p).name.startswith("clean_") for p in chosen.values()):      # already framed by the guide renders: leave in place
        done = {}
        for v, p in chosen.items():
            im = cut(folder / p, whole=True).resize((size, size), Image.LANCZOS)
            done[v] = Image.new("RGB", (size, size)); done[v].paste(im, (0, 0), im)
        return save(folder, done, size)
    cuts = {v: cut(p if Path(p).exists() else folder / p) for v, p in chosen.items()}
    # One scale for all: every view shows the same car height, and the longest (the side) spans 1/1.1 of the frame.
    h = round(size / 1.1 * cuts["left"].height / cuts["left"].width)
    done = {}
    for v, im in cuts.items():
        im = im.resize((round(im.width * h / im.height), h), Image.LANCZOS)
        c = Image.new("RGB", (size, size)); c.paste(im, ((size - im.width) // 2, (size - h) // 2), im)
        done[v] = c
        print(v, "width / length = %.3f" % (im.width / (size / 1.1)))
    save(folder, done, size)


def save(folder, done, size):
    if "right" not in done: done["right"] = ImageOps.mirror(done["left"])
    for v, c in done.items():
        c.save(folder / f"view_{v}.png")
    sheet = Image.new("RGB", (size * 2, size // 2))
    for i, v in enumerate(("front", "left", "back", "right")):
        sheet.paste(done[v].resize((size // 2, size // 2)), (i * size // 2, 0))
    sheet.save(folder / "views_sheet.png")


if __name__ == "__main__":
    ap = argparse.ArgumentParser(); ap.add_argument("cmd", choices=("try", "clean", "pick")); ap.add_argument("car"); ap.add_argument("rest", nargs="*")
    ap.add_argument("--seeds", type=int, nargs="+", default=[1, 2, 3]); ap.add_argument("--views", nargs="+", default=list(VIEWS))
    ap.add_argument("--lora", type=float, default=0.0)
    ap.add_argument("--denoise", type=float, default=0.8)
    a = ap.parse_args()
    if a.cmd == "try": trial(a.car, a.seeds, a.views, a.lora)
    elif a.cmd == "clean": clean(a.car, a.seeds, a.views, a.denoise)
    else: pick(a.car, dict(r.split("=", 1) for r in a.rest))
