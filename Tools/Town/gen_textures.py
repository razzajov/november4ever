"""Generate the town's surface textures with ComfyUI (Z-Image Turbo) and fit them to the 2008 budget.

    python Tools/Town/gen_textures.py                 # generate anything missing, then process all
    python Tools/Town/gen_textures.py brick siding    # only these kinds
    python Tools/Town/gen_textures.py --force brick   # regenerate even if the raw image exists
    python Tools/Town/gen_textures.py --process       # reprocess raws without calling ComfyUI

Raw 1024 px images go to Tools/Town/raw (gitignored by size, safe to delete). Finished 256 px tiles go to
Assets/Town/Resources/TownTextures/<kind>.png, where the palette picks them up by name; a kind with no
file falls back to the code-generated texture.

Each tile is made seamless ("blend" cross-fades the edges; "rows" and "columns" cut to whole courses of brick,
boards or planks and mirror the other way), then has its average colour divided out so the palette tint still sets
the colour and one brick image serves red, brown, tan and grey walls.
"""
import json, sys, urllib.parse, urllib.request
from pathlib import Path
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
PIPE = Path(r"D:\Projects\Asset-Pipeline")
RAW = Path(__file__).resolve().parent / "raw"
OUT = ROOT / "Assets" / "Town" / "Resources" / "TownTextures"
SIZE = 256

STYLE = ("flat even overcast lighting, no shadows, no perspective, no objects, fills the entire frame edge to edge, "
         "uniform pattern, weathered, grimy, slightly desaturated, photographic game texture")

# kind: (prompt, seam method, chroma kept 0..1, seed, share of the image used)
KINDS = {
    "asphalt": ("top-down orthographic close-up photo of a badly neglected asphalt road surface, heavy alligator "
                "cracking everywhere, many dark crooked cracks, coarse grey aggregate, small potholes, dark oil stains, "
                "high contrast", "blend", 0.9, 31, 1.0),
    "slab": ("top-down orthographic photo of old plain poured concrete pavement surface, stains, pitting, "
             "hairline cracks, chewing gum spots, no joints, no lines", "blend", 0.9, 12, 1.0),
    "brick": ("straight-on orthographic photo of an old brick wall, small bricks in running bond, even horizontal "
              "courses, uneven brick tones from brick to brick, worn pale mortar, evenly weathered all over, "
              "no large stains", "rows", 1.0, 23, 1.0),
    "siding": ("straight-on orthographic photo of old white painted horizontal wooden clapboard siding on a house, "
               "even horizontal boards, peeling paint, dirt streaks", "rows", 0.8, 14, 1.0),
    "shingle": ("straight-on orthographic photo of old dark asphalt roof shingles, even horizontal rows, worn, "
                "patches of moss", "rows", 0.9, 15, 1.0),
    "grass": ("top-down orthographic photo of dead patchy late autumn grass and bare dirt, scattered brown fallen "
              "leaves, mud", "blend", 0.9, 16, 1.0),
    "stucco": ("straight-on orthographic close-up photo of a neglected rough stucco plaster wall, dark water stains "
               "running down, many cracks, flaking and patched areas, grime, high contrast", "blend", 0.9, 37, 1.0),
    "tar": ("top-down orthographic photo of an old flat tar and gravel roof surface, tar patches, seams, puddle "
            "stains", "blend", 0.9, 18, 1.0),
    "metal": ("straight-on orthographic photo of an old painted sheet metal surface, chipped paint, scratches, "
              "small rust spots and rust streaks", "blend", 0.9, 19, 1.0),
    "wood": ("straight-on orthographic photo of old weathered vertical wooden planks, grey worn wood grain, "
             "nail heads, narrow gaps between planks", "columns", 0.9, 20, 1.0),
    "plain": ("straight-on orthographic photo of an old painted flat wall surface, faded matte paint, faint dirt "
              "streaks, scuffs, subtle stains", "blend", 0.9, 21, 1.0),
}


def comfy():
    sys.path.insert(0, str(PIPE))
    from assetpipe import comfy as c
    return c


def generate(kind, force):
    raw = RAW / (kind + ".png")
    if raw.exists() and not force:
        return raw
    c = comfy()
    client = c.Comfy()
    if not client.alive():
        raise SystemExit("ComfyUI is not running at http://127.0.0.1:8188")
    prompt_text, _, _, seed, _ = KINDS[kind]
    wf = c.load_template(PIPE / "workflows" / "zimage_concept.api.json")
    c.set_positive_prompt(wf, "Seamless tileable texture. " + prompt_text + ". " + STYLE)
    c.set_seed(wf, seed)
    c.set_inputs(wf, "SaveImage", filename_prefix="november_town/" + kind)
    entry = client.wait(client.queue(wf), log=lambda *_: None)
    for node in entry.get("outputs", {}).values():
        for item in node.get("images", []):
            q = urllib.parse.urlencode({"filename": item["filename"], "subfolder": item.get("subfolder", ""), "type": item.get("type", "output")})
            RAW.mkdir(parents=True, exist_ok=True)
            with urllib.request.urlopen(client.url + "/view?" + q, timeout=120) as r:
                raw.write_bytes(r.read())
            print("generated", kind)
            return raw
    raise RuntimeError("no image came back for " + kind)


def seamless_blend(a):
    """Cross-fade each edge into the opposite side so the tile wraps."""
    h, w, _ = a.shape
    m = w // 6
    out = a.copy()
    ramp = np.linspace(0, 1, m)[None, :, None]
    left, right = a[:, :m].copy(), a[:, w - m:].copy()
    out[:, :m] = right * (1 - ramp) + left * ramp
    out = out[:, : w - m]
    ramp = np.linspace(0, 1, m)[:, None, None]
    top, bottom = out[:m].copy(), out[h - m:].copy()
    out[:m] = bottom * (1 - ramp) + top * ramp
    return out[: h - m]


def seamless_mirror(a):
    top = np.concatenate([a, a[:, ::-1]], axis=1)
    return np.concatenate([top, top[::-1]], axis=0)


def course_period(grey):
    """Height in pixels of one course of a horizontally banded pattern, from the row profile's autocorrelation."""
    profile = grey.mean(axis=1)
    profile = profile - np.convolve(profile, np.ones(61) / 61, mode="same")
    h = len(profile)
    best, best_score = None, -1e9
    for p in range(h // 40, h // 5):
        score = float((profile[:-p] * profile[p:]).mean())
        if score > best_score:
            best, best_score = p, score
    return best


def seamless_rows(a):
    """For courses of brick, boards and shingles: cut to a whole, even number of courses so the pattern wraps
    top to bottom, soften that join, then mirror left to right."""
    h = a.shape[0]
    p = course_period(a.mean(axis=2))
    n = (h // p) // 2 * 2
    a = a[: n * p]
    h = a.shape[0]
    band = max(2, p // 3)
    ramp = np.linspace(0, 1, band)[:, None, None]
    wrapped = np.roll(a, band, axis=0)[:band]              # rows that sit just above the top after wrapping
    a = a.copy()
    a[:band] = a[:band] * ramp + (a[:band] * 0.5 + wrapped * 0.5) * (1 - ramp)
    half = a[:, : h // 2] if a.shape[1] >= h // 2 else a
    return np.concatenate([half, half[:, ::-1]], axis=1)


def process(kind):
    raw = RAW / (kind + ".png")
    if not raw.exists():
        return False
    _, method, chroma, _, share = KINDS[kind]
    a = np.asarray(Image.open(raw).convert("RGB"), dtype=np.float32) / 255.0
    edge = a.shape[0] // 16                      # trim the border, where generators leave vignettes
    a = a[edge:-edge, edge:-edge]
    # Remove only the gross brightness gradient, so stains survive but repeats do not read as light and dark tiles.
    small = Image.fromarray((a.mean(axis=2) * 255).astype(np.uint8)).resize((3, 3), Image.BILINEAR).resize((a.shape[1], a.shape[0]), Image.BICUBIC)
    drift = np.asarray(small, dtype=np.float32) / 255.0
    a = a * (drift.mean() / np.maximum(drift, 0.05))[:, :, None]
    if method == "rows":
        a = seamless_rows(a)
    elif method == "columns":
        a = np.rot90(seamless_rows(np.rot90(a, 1)), -1)
    else:
        a = seamless_blend(a)
    # Divide out the average colour: the palette tint supplies the colour, the texture keeps its variation.
    grey = a.mean(axis=2, keepdims=True)
    mean_colour = a.reshape(-1, 3).mean(axis=0)
    balanced = a / np.maximum(mean_colour, 0.02) * mean_colour.mean()
    a = grey + (balanced - grey) * chroma
    a = a * (0.72 / max(a.mean(), 1e-3))
    a = 0.72 + (a - 0.72) * 1.6                  # the downsize and the fog both eat contrast
    a = np.where(a < 0.75, a, 0.75 + 0.25 * np.tanh((a - 0.75) / 0.25))
    img = Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).resize((SIZE, SIZE), Image.LANCZOS)
    if kind == "slab":                           # sidewalk joints: 2 x 2 slabs per tile
        px = np.asarray(img, dtype=np.float32)
        for at in (0, SIZE // 2):
            px[at:at + 2, :] *= 0.55; px[:, at:at + 2] *= 0.55
            px[at + 2:at + 5, :] *= 0.85; px[:, at + 2:at + 5] *= 0.85
        img = Image.fromarray(px.astype(np.uint8))
    OUT.mkdir(parents=True, exist_ok=True)
    img.save(OUT / (kind + ".png"))
    print("processed", kind)
    return True


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    force = "--force" in sys.argv
    only_process = "--process" in sys.argv
    kinds = args or list(KINDS)
    for kind in kinds:
        if kind not in KINDS:
            raise SystemExit("unknown kind: " + kind)
        if not only_process:
            generate(kind, force)
        process(kind)


if __name__ == "__main__":
    main()
