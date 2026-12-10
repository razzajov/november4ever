"""Generate the town's surface textures with ComfyUI (Z-Image Turbo) and fit them to the 2008 budget.

    python Tools/Town/gen_textures.py                 # generate anything missing, then process all
    python Tools/Town/gen_textures.py brick siding    # only these kinds
    python Tools/Town/gen_textures.py --force brick   # regenerate even if the raw image exists
    python Tools/Town/gen_textures.py --process       # reprocess raws without calling ComfyUI
    python Tools/Town/gen_textures.py --sheet         # contact sheet of every finished texture -> Tools/Town/raw/_sheet.jpg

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
import os
OUT = ROOT / "Assets" / "Town" / "Resources" / "TownTextures"
if os.environ.get("NF_TOWN_TEX_OUT"):          # write somewhere else, such as a scratch Unity project
    OUT = Path(os.environ["NF_TOWN_TEX_OUT"])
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
    "block": ("straight-on orthographic photo of a painted concrete cinder block wall, even horizontal courses of large "
              "rectangular blocks in running bond, thin mortar lines, scuffed and stained", "rows", 0.8, 41, 1.0),
    "ashlar": ("straight-on orthographic photo of an old civic building wall of large smooth-cut limestone blocks in even "
               "horizontal courses, thin joints, soot streaks and water stains", "rows", 0.8, 42, 1.0),
    "corrugated": ("straight-on orthographic photo of old corrugated sheet metal wall cladding, even vertical ribs, "
                   "faded paint, rust streaks running down, dents", "columns", 0.9, 43, 1.0),
    "floorboards": ("top-down orthographic photo of an old worn wooden plank floor, long narrow boards running left to "
                    "right, scuffed varnish, dark gaps between boards", "rows", 0.9, 44, 1.0),
    "panelling": ("straight-on orthographic photo of dark varnished vertical wood wall panelling in an old tavern, "
                  "narrow vertical boards, worn and scratched", "columns", 0.9, 45, 1.0),
    "bark": ("straight-on orthographic close-up photo of rough grey-brown tree bark with deep vertical furrows",
             "blend", 0.9, 46, 1.0),
    "gravel": ("top-down orthographic photo of dirty grey crushed stone gravel, railway ballast, a few dead leaves",
               "blend", 0.9, 47, 1.0),
    "dirt": ("top-down orthographic photo of bare packed mud and dirt with small stones, tyre marks and puddle stains",
             "blend", 0.9, 48, 1.0),
    "water": ("top-down orthographic photo of the surface of a slow dark murky river, small ripples, dull grey "
              "reflections, a little scum and a few floating leaves", "blend", 0.9, 49, 1.0),
    "carpet": ("top-down orthographic close-up photo of old worn thin office carpet, short loop pile, flattened, "
               "faint stains", "blend", 0.9, 50, 1.0),
    "ceiling": ("straight-on orthographic photo of a suspended ceiling of square white acoustic tiles in a metal grid, "
                "pinholes, a few yellow water stains", "blend", 0.9, 51, 1.0),
    "lino": ("top-down orthographic photo of an old checkerboard linoleum floor of square cream and dull green tiles, "
             "scuffed, worn through in places, dirty joints", "blend", 1.0, 52, 1.0),
    "books": ("straight-on orthographic photo of library bookshelves packed full of old hardback books, several "
              "even horizontal shelves, spines in dull reds, greens, browns and blues", "rows", 1.0, 53, 1.0),
    "blind": ("straight-on orthographic photo of closed off-white venetian blinds, even horizontal slats, dusty, "
              "one or two slats bent", "rows", 0.9, 54, 1.0),
    "glass": ("straight-on orthographic photo of a dirty dark window pane reflecting a flat grey overcast sky, "
              "faint streaks and dust, nothing visible behind it", "blend", 0.9, 55, 1.0),
    "plain": ("straight-on orthographic photo of an old painted flat wall surface, faded matte paint, faint dirt "
              "streaks, scuffs, subtle stains", "blend", 0.9, 21, 1.0),
}


PICTURE_STYLE = ("Straight-on orthographic photo, no perspective, flat even overcast daylight, no shadows, cropped tight so the "
                 "subject fills the entire frame edge to edge with nothing around it, weathered, slightly desaturated, "
                 "run-down American small town, photographic game texture")

# Pictures used whole on one panel (a window, a door, a poster). name: (prompt, generated size, saved size, seed)
WINDOW = "The glass panes of an old double-hung sash window with off-white painted wooden glazing bars, "
PICTURES = {
    "win_1": (WINDOW + "dark room behind, the glass faintly reflecting grey sky, dusty.", (832, 1024), (128, 256), 61),
    "win_2": (WINDOW + "closed yellowed net curtains behind the glass.", (832, 1024), (128, 256), 62),
    "win_3": (WINDOW + "faded brown curtains half drawn, dark room behind.", (832, 1024), (128, 256), 63),
    "win_4": (WINDOW + "a dim warm lamp glow through thin closed curtains, late afternoon.", (832, 1024), (128, 256), 64),
    "win_5": (WINDOW + "a roller blind pulled most of the way down, a potted plant on the sill inside.", (832, 1024), (128, 256), 65),
    "win_blind_1": (WINDOW + "closed off-white venetian blinds behind the glass, one slat bent.", (832, 1024), (128, 256), 66),
    "win_blind_2": (WINDOW + "closed beige vertical blinds behind the glass, dusty.", (832, 1024), (128, 256), 67),
    "win_board": ("A window opening boarded over with a sheet of weathered grey plywood, screw heads, water stains, a strip of old torn poster.", (832, 1024), (128, 256), 68),
    "shop_1": ("A small-town shop display window seen from the street, dusty plate glass, a sparse display of second-hand goods on a faded cloth, dark shop behind.", (1024, 832), (256, 256), 71),
    "shop_2": ("A small-town shop display window seen from the street, plate glass with a few faded paper sale posters taped inside, shelves of dull goods behind.", (1024, 832), (256, 256), 72),
    "shop_3": ("A small-town shop display window seen from the street, half-closed dusty venetian blinds behind the plate glass, a dead plant on the sill.", (1024, 832), (256, 256), 73),
    "shop_4": ("A small-town barber or repair shop window seen from the street, plate glass, a dim interior with a chair and a counter, grey sky reflection.", (1024, 832), (256, 256), 74),
    "shop_vacant_1": ("An empty closed-down shop window seen from the street, plate glass covered on the inside with yellowed newspaper sheets.", (1024, 832), (256, 256), 75),
    "shop_vacant_2": ("An empty closed-down shop window seen from the street, plate glass smeared with whitewash swirls, an empty dark room behind.", (1024, 832), (256, 256), 76),
    "door_house_1": ("A wooden house front door, six raised panels, faded dark green paint, peeling at the bottom, a brass knob and a letter slot.", (640, 1024), (128, 256), 81),
    "door_house_2": ("A wooden house front door, white paint gone grey, three small glass panes across the top, a dull metal knob, scuffed kick marks.", (640, 1024), (128, 256), 82),
    "door_flat": ("A plain street door to upstairs flats, dark brown painted wood with one small wired-glass pane, a row of three doorbell buttons beside the handle, scratched.", (640, 1024), (128, 256), 83),
    "door_civic": ("A heavy public building entrance door, dark varnished oak with a large glass pane in the upper half, a brass push plate and a long handle.", (640, 1024), (128, 256), 84),
    "door_shop": ("A shop entrance door, aluminium frame with one tall glass pane, a horizontal push bar, a small faded paper sign taped inside the glass, dark interior.", (640, 1024), (128, 256), 85),
    "door_steel": ("A grey painted steel service door, flat, dented, with a small handle, rust at the bottom edge.", (640, 1024), (128, 256), 86),
    "rollup": ("A closed roll-up steel garage door, even horizontal slats, faded grey paint, scrapes and a little rust.", (1024, 1024), (256, 256), 87),
    "poster_menu": ("A diner wall menu board, a black felt letter board in a wooden frame with rows of small white plastic letters and prices.", (832, 1024), (256, 256), 91),
    "poster_notice": ("A cork community notice board in a wooden frame, crowded with pinned paper flyers, handwritten cards and a faded poster.", (1024, 832), (256, 256), 92),
    "poster_prices": ("A laundromat wall sign, white plastic with red and blue printed rules and prices in neat rows, yellowed with age.", (832, 1024), (256, 256), 93),
    "poster_health": ("A faded clinic wall poster showing a simple diagram of the human body with small labels, curled corners.", (832, 1024), (256, 256), 94),
    "poster_calendar": ("A wall calendar hanging from a nail, a faded landscape photograph on the top half and a month grid of days below.", (832, 1024), (256, 256), 95),
    "poster_beer": ("An old framed tavern wall mirror with a painted beer advertisement border, tarnished, in a dark wooden frame.", (1024, 832), (256, 256), 96),
    "shelf_hardware": ("Hardware store wall shelving packed with small boxes of screws, paint brushes, tape rolls, tools on hooks and spray cans, grey steel shelves.", (1024, 1024), (256, 256), 101),
    "shelf_paint": ("Hardware store shelves filled with rows of paint tins of all sizes with dull coloured labels, grey steel shelves.", (1024, 1024), (256, 256), 102),
    "shelf_grocery": ("Convenience store wall shelving packed with tins, cereal boxes, bags of crisps and bottles in dull colours, white steel shelves.", (1024, 1024), (256, 256), 103),
    "shelf_cigarettes": ("The shelves behind a corner shop counter, rows of cigarette packets in a rack, a few lottery tickets and small bottles.", (1024, 512), (256, 128), 104),
    "shelf_parts": ("Auto parts garage wall shelving with oil bottles, boxed filters, belts hanging on hooks and jars of bolts, greasy steel shelves.", (1024, 1024), (256, 256), 105),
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


def picture(name, force):
    """Generate one whole picture and save it at its small size. No tiling, no colour balancing."""
    prompt_text, gen, out, seed = PICTURES[name]
    raw = RAW / (name + ".png")
    if not raw.exists() or force:
        c = comfy()
        client = c.Comfy()
        if not client.alive():
            raise SystemExit("ComfyUI is not running at http://127.0.0.1:8188")
        wf = c.load_template(PIPE / "workflows" / "zimage_concept.api.json")
        c.set_positive_prompt(wf, PICTURE_STYLE + ". " + prompt_text)
        c.set_seed(wf, seed)
        c.set_inputs(wf, "EmptySD3LatentImage", width=gen[0], height=gen[1])
        c.set_inputs(wf, "SaveImage", filename_prefix="november_town/" + name)
        entry = client.wait(client.queue(wf), log=lambda *_: None)
        got = False
        for node in entry.get("outputs", {}).values():
            for item in node.get("images", []):
                q = urllib.parse.urlencode({"filename": item["filename"], "subfolder": item.get("subfolder", ""), "type": item.get("type", "output")})
                RAW.mkdir(parents=True, exist_ok=True)
                with urllib.request.urlopen(client.url + "/view?" + q, timeout=120) as r:
                    raw.write_bytes(r.read())
                got = True
        if not got:
            raise RuntimeError("no image came back for " + name)
        print("generated", name)
    img = Image.open(raw).convert("RGB")
    w, h = img.size
    img = img.crop((w // 24, h // 24, w - w // 24, h - h // 24))      # generators leave a soft border
    a = np.asarray(img, dtype=np.float32) / 255.0
    grey = a.mean(axis=2, keepdims=True)
    a = grey + (a - grey) * 0.8                                        # sit with the rest of the town
    img = Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).resize(out, Image.LANCZOS)
    OUT.mkdir(parents=True, exist_ok=True)
    img.save(OUT / (name + ".png"))
    print("processed", name)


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


def sheet():
    from PIL import ImageDraw
    names = [n for n in list(KINDS) + list(PICTURES) if (OUT / (n + ".png")).exists()]
    cols, cell = 10, 200
    img = Image.new("RGB", (cols * cell, ((len(names) + cols - 1) // cols) * cell), (30, 30, 30))
    draw = ImageDraw.Draw(img)
    for i, n in enumerate(names):
        im = Image.open(OUT / (n + ".png")).convert("RGB")
        im.thumbnail((cell - 4, cell - 18))
        x, y = (i % cols) * cell, (i // cols) * cell
        img.paste(im, (x + 2, y + 16))
        draw.text((x + 3, y + 2), n, fill=(255, 255, 0))
    RAW.mkdir(parents=True, exist_ok=True)
    img.save(RAW / "_sheet.jpg", quality=88)
    print("wrote", RAW / "_sheet.jpg")


def main():
    if "--sheet" in sys.argv:
        sheet()
        return
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    force = "--force" in sys.argv
    only_process = "--process" in sys.argv
    kinds = args or list(KINDS) + list(PICTURES)
    for kind in kinds:
        if kind in PICTURES:
            if only_process and not (RAW / (kind + ".png")).exists():
                continue
            picture(kind, force)
            continue
        if kind not in KINDS:
            raise SystemExit("unknown kind: " + kind)
        if not only_process:
            generate(kind, force)
        process(kind)


if __name__ == "__main__":
    main()
