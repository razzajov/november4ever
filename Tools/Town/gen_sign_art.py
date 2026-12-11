"""The elaborate signs: each business's main sign as a shaped, pictorial piece cut out of its background, and a
tall blade sign that hangs out over the sidewalk. ComfyUI must be running.

    python Tools/Town/gen_sign_art.py [--force] [sign text or picture name ...]
    python Tools/Town/gen_sign_art.py --cut       # key and trim again from the raw pictures, no generating
    python Tools/Town/gen_sign_art.py --sheet     # Tools/Town/raw/_sign_art.jpg

Writes signcut_<slug>.png (512 by 256) and signblade_<slug>.png (192 by 512), both with see-through surroundings,
where <slug> is the sign's text as in gen_shop_signs.py. BuildingBuilder uses them when they exist and falls back
to the flat board (signpic_) and then to plain lettering. Each is generated on a flat key colour, green unless the
sign itself is green, which is then removed. Look at the sheet: wrong words get a new seed here and --force.
"""
import re, sys
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw, ImageFilter

sys.path.insert(0, str(Path(__file__).resolve().parent))
import gen_textures as G
from gen_shop_signs import slug as flat_slug

KEYS = {"green": ("bright green", (0, 1, 0)), "magenta": ("bright magenta pink", (1, 0, 1))}
FRAME = ("A single old American shop sign, a real physical object photographed straight on in flat overcast light, "
         "isolated and centred on a plain solid %s background that surrounds the whole sign, no wall, no building, no shadow. "
         "%s The large lettering reads exactly \"%s\" (%s), spelled correctly.%s No other words anywhere. "
         "Worn, weathered, 1950s to 1980s small-town character.")

# sign text: (key colour, shape and look, small extra line or "", seed)
MAIN = {
    "LAMPLIGHT DINER": ("green", "A 1950s diner sign shaped like a wide arrow curving down to the right, cream porcelain enamel with a red border ringed by small round light bulbs, a painted glowing oil lamp on the left, the first word in flowing red script and the second in tall dark blue block letters, chipped and rusty at the edges.", "OPEN 6 AM", 301),
    "WASH-O-MAT": ("green", "A 1970s laundromat sign box with rounded ends, backlit yellowed white plastic, big bubbly turquoise and orange letters, a cluster of soap bubbles rising off the top edge, one cracked panel.", "COIN LAUNDRY", 302),
    "KESSLER'S HARDWARE": ("magenta", "A hardware store sign with an arched top, dark green painted wood with a gold pinstripe border, gold serif letters with black shadows, a painted crossed hammer and wrench in the arch, flaking paint.", "SINCE 1931", 303),
    "RIALTO": ("green", "A cinema marquee sign, a tall art deco fan-shaped crest above a wide red band, cream letters edged with rows of light bulbs, most bulbs dead or missing, faded and dusty.", "", 304),
    "THE MILLRACE": ("green", "A tavern sign, a black oval board with a carved gilt rope border, cream saloon lettering curving around a painted wooden water wheel in the middle, smoke-darkened.", "BAR AND GRILL", 305),
    "DALE'S AUTO AND PARTS": ("green", "A garage sign of white sheet metal with a red arrow along the bottom and a round emblem on the left holding a painted spark plug, red and black block letters, oily and rusted at the bolts.", "", 306),
    "SUNNY'S CORNER MARKET": ("green", "A corner shop sign, a long yellow panel with a big smiling cartoon sun rising above its top edge on the left, fat red rounded letters with a white outline, sun-bleached vinyl peeling at the corners.", "", 307),
    "HALLORAN'S": ("green", "The sign of a long-closed five and dime store, a deep red band with a scalloped gold top edge and a gold star at each end, raised gold letters that have lost their gilt, dusty and stained.", "5 AND 10", 308),
    "COUNTY TRANSIT": ("green", "A bus company sign, a blue shield-shaped metal panel with a white stripe and a small white bus silhouette above two words in plain white capital letters, scuffed.", "", 809),
    "TRI-COUNTY FREIGHT": ("green", "A trucking company sign, a faded blue lozenge-shaped metal panel with three overlapping white rings as an emblem, stencilled white capitals, rust streaks and rivets.", "", 310),
    "BIRCHWOOD HOUSE": ("magenta", "A care home sign on two short posts, a pale sage green board with a gently curved top, white rounded lettering, a painted white birch tree at the left, tidy but dated.", "", 311),
    "ST. BRIGID'S": ("green", "A church sign board with a pointed gothic arch top, white painted wood with a thin black border, black old-style lettering under a small plain cross, cracked paint.", "", 312),
    "PAWN": ("green", "A pawn shop sign, a black panel with big yellow block letters and three gold balls hanging beneath it on a bracket, garish and faded.", "", 321),
    "TV REPAIR": ("green", "A 1960s television repair sign shaped like an old television set with two antenna rods on top, pale blue, slanted red retro lettering across the screen, badly faded.", "", 322),
    "BARBER": ("green", "A barber shop sign, a white oval board with navy capital letters, a red white and blue striped barber pole standing at each end.", "", 323),
    "DISCOUNT": ("green", "A discount store sign shaped like a jagged starburst, red plastic with huge white and yellow letters, loud, cracked and sun-bleached.", "", 324),
    "LIQUOR": ("green", "A liquor store sign, a dark red panel with a big arrow of light bulbs along the top pointing right, tall white letters outlined in dead neon tubing, dusty.", "", 325),
    "SHOE REPAIR": ("green", "A cobbler's sign, a brown painted wooden board with a large painted boot at the left end, the two words in cream hand lettering in one straight line beside it, worn smooth with age.", "", 826),
    "VACUUM REPAIR": ("green", "A 1970s appliance repair shop sign, an orange and brown panel with rounded corners, white rounded lettering and a painted upright vacuum cleaner at the left, yellowed.", "", 827),
    "THRIFT": ("green", "A charity thrift shop sign, a lilac painted board cut with a wavy edge, friendly hand-painted white lettering with a small painted heart, amateur and peeling.", "", 328),
    "CHECKS CASHED": ("magenta", "A cheque cashing shop sign, a green panel with a big yellow dollar-sign emblem in a circle at the left, bright yellow block capitals, harsh and grimy.", "", 329),
    "TAX SERVICE": ("magenta", "A small office sign, a white plastic panel with a dark green stripe along the bottom and plain dark green letters, dull, one corner cracked.", "", 330),
}

# sign text: (key colour, word on the blade, look, seed)
BLADE = {
    "LAMPLIGHT DINER": ("green", "DINER", "red porcelain enamel with a rounded top, cream letters, a ring of small light bulbs round the edge and an arrow at the bottom pointing down", 401),
    "WASH-O-MAT": ("green", "LAUNDRY", "yellowed white plastic lightbox with rounded ends, turquoise letters, an orange bubble at the top", 402),
    "KESSLER'S HARDWARE": ("magenta", "HARDWARE", "dark green painted wood with gold letters and a small painted hammer at the top, flaking", 403),
    "RIALTO": ("green", "RIALTO", "an art deco cinema blade, red with cream letters, a stepped crown at the top, edged with dead light bulbs", 404),
    "THE MILLRACE": ("green", "BAR", "black with cream letters, a small neon beer glass outline at the top, the tubing dead and dusty", 405),
    "DALE'S AUTO AND PARTS": ("green", "AUTO", "white sheet metal with red letters and a red arrow at the bottom, rust streaks", 406),
    "SUNNY'S CORNER MARKET": ("green", "MARKET", "yellow with red rounded letters, a small smiling sun at the top, faded", 407),
    "PAWN": ("green", "PAWN", "black with yellow letters and three gold balls at the bottom", 421),
    "LIQUOR": ("green", "LIQUOR", "dark red with white letters in dead neon tubing and an arrow of light bulbs at the bottom", 925),
    "BARBER": ("green", "BARBER", "white with navy letters, red white and blue stripes at the top and bottom", 423),
    "DISCOUNT": ("green", "SALE", "red plastic with white letters and a yellow starburst at the top, cracked", 424),
    "TV REPAIR": ("green", "TV", "pale blue with red retro letters and a small cartoon television at the top, faded", 422),
    "THRIFT": ("green", "THRIFT", "lilac painted board with white hand lettering and a painted heart at the top", 428),
    "CHECKS CASHED": ("magenta", "CASH", "green with yellow block letters and a yellow dollar sign at the top", 429),
}
BLADE_FRAME = ("A single tall narrow vertical blade sign that hangs out from a building, a real physical object photographed straight on in flat "
               "overcast light, isolated and centred on a plain solid %s background that surrounds the whole sign, no wall, no bracket, no shadow. "
               "The sign is %s. Its letters are stacked one above another down the sign and read exactly \"%s\" (%s) from top to bottom. "
               "No other words. Worn and weathered.")


def cut(name, key, size):
    """Remove the key colour, trim to the sign, and set it centred on a see-through canvas of the given size."""
    a = np.asarray(Image.open(G.RAW / (name + ".png")).convert("RGB"), dtype=np.float32) / 255.0
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    # The generator does not always give the exact colour asked for, so take the background from the corners.
    h0, w0 = r.shape
    corners = np.concatenate([a[:16, :16].reshape(-1, 3), a[:16, -16:].reshape(-1, 3), a[-16:, :16].reshape(-1, 3), a[-16:, -16:].reshape(-1, 3)])
    back_colour = np.median(corners, axis=0)
    dist = np.sqrt(((a - back_colour) ** 2).sum(axis=2))
    amount = 0.32 - dist                                   # near the background colour: positive
    alpha = 1 - np.clip((amount - 0.10) / 0.12, 0, 1)
    # The sign's shadow on the background is the same hue, only darker: match on hue as well.
    def chroma(c):
        return c / (c.max(axis=-1, keepdims=True) + 1e-3)
    same_hue = np.sqrt(((chroma(a) - chroma(back_colour)) ** 2).sum(axis=2)) < 0.30
    vivid = (a.max(axis=2) - a.min(axis=2)) / (a.max(axis=2) + 1e-3) > 0.30
    alpha = np.where(same_hue & vivid, 0.0, alpha)
    # Only background joined to the picture's edge goes: a green letter inside a sign stays.
    solid = alpha > 0.5
    img = Image.fromarray((~solid).astype(np.uint8) * 255)
    seed = Image.new("L", img.size, 0)
    d = ImageDraw.Draw(seed); w, h = img.size
    d.rectangle([0, 0, w - 1, h - 1], outline=255)
    reach = np.asarray(seed) > 0
    back = ~solid
    grown = reach & back
    for _ in range(4000):
        wider = np.zeros_like(grown)
        wider[1:] |= grown[:-1]; wider[:-1] |= grown[1:]; wider[:, 1:] |= grown[:, :-1]; wider[:, :-1] |= grown[:, 1:]
        wider = (wider | grown) & back
        if (wider == grown).all(): break
        grown = wider
    alpha = np.where(grown | (alpha < 0.5) & grown, 0.0, np.maximum(alpha, (~grown).astype(np.float32)))
    alpha = np.asarray(Image.fromarray((alpha * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(1.2)), dtype=np.float32) / 255
    alpha = np.clip((alpha - 0.35) / 0.4, 0, 1)
    rows, cols = np.where(alpha.max(axis=1) > 0.5)[0], np.where(alpha.max(axis=0) > 0.5)[0]
    if len(rows) < 8 or len(cols) < 8:
        raise RuntimeError("nothing left of " + name + " after keying")
    y0, y1, x0, x1 = rows[0], rows[-1] + 1, cols[0], cols[-1] + 1
    grey = a.mean(axis=2, keepdims=True); a = grey + (a - grey) * 0.82
    rgba = np.concatenate([a, alpha[..., None]], axis=-1)[y0:y1, x0:x1]
    piece = Image.fromarray((np.clip(rgba, 0, 1) * 255).astype(np.uint8), "RGBA")
    scale = min(size[0] / piece.width, size[1] / piece.height)
    piece = piece.resize((max(1, int(piece.width * scale)), max(1, int(piece.height * scale))), Image.LANCZOS)
    canvas = Image.new("RGBA", size, (0, 0, 0, 0))
    canvas.paste(piece, ((size[0] - piece.width) // 2, (size[1] - piece.height) // 2))
    # Colour under the see-through part: spread the sign's own edge colour, so no dark fringe shows when small.
    arr = np.asarray(canvas, dtype=np.float32) / 255
    known = arr[..., 3] > 0.5; rgb = arr[..., :3] * known[..., None]; k = known.astype(np.float32)
    for _ in range(12):
        acc = np.zeros_like(rgb); cnt = np.zeros_like(k)
        for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
            acc += np.roll(rgb, (dy, dx), (0, 1)); cnt += np.roll(k, (dy, dx), (0, 1))
        grow = (k == 0) & (cnt > 0); rgb[grow] = acc[grow] / cnt[grow][:, None]; k[grow] = 1
    arr[..., :3] = np.where(known[..., None], arr[..., :3], rgb)
    G.OUT.mkdir(parents=True, exist_ok=True)
    Image.fromarray((np.clip(arr, 0, 1) * 255).astype(np.uint8), "RGBA").save(G.OUT / (name + ".png"))


def spell(text):
    return " ".join("space" if ch == " " else ch for ch in text)


def jobs():
    for text, (key, look, extra, seed) in MAIN.items():
        name = flat_slug(text).replace("signpic_", "signcut_")
        more = (" A small line of lettering reads \"%s\"." % extra) if extra else ""
        yield text, name, key, FRAME % (KEYS[key][0], look, text, spell(text), more), (1344, 768), (512, 256), seed
    for text, (key, word, look, seed) in BLADE.items():
        name = flat_slug(text).replace("signpic_", "signblade_")
        yield text, name, key, BLADE_FRAME % (KEYS[key][0], look, word, spell(word)), (576, 1536), (192, 512), seed


def sheet():
    names = [j[1] for j in jobs() if (G.OUT / (j[1] + ".png")).exists()]
    mains = [n for n in names if n.startswith("signcut_")]; blades = [n for n in names if n.startswith("signblade_")]
    cols = 4
    rows = (len(mains) + cols - 1) // cols
    img = Image.new("RGB", (cols * 520, rows * 264 + 520 + 8), (112, 62, 50))
    for i, n in enumerate(mains):
        t = Image.open(G.OUT / (n + ".png")); img.paste(t, ((i % cols) * 520 + 4, (i // cols) * 264 + 4), t)
    for i, n in enumerate(blades):
        t = Image.open(G.OUT / (n + ".png")); img.paste(t, (i * 148 + 4, rows * 264 + 4), t)
    G.RAW.mkdir(parents=True, exist_ok=True)
    img.save(G.RAW / "_sign_art.jpg", quality=90)
    print("wrote", G.RAW / "_sign_art.jpg", "-", len(mains), "signs and", len(blades), "blades")


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    if "--sheet" in sys.argv:
        return sheet()
    only_cut, force = "--cut" in sys.argv, "--force" in sys.argv
    for text, name, key, prompt, gen, size, seed in jobs():
        if args and text not in args and name not in args:
            continue
        raw = G.RAW / (name + ".png")
        if only_cut:
            if raw.exists(): cut(name, key, size)
            continue
        if (G.OUT / (name + ".png")).exists() and not force:
            continue
        saved = G.PICTURE_STYLE
        try:
            G.PICTURE_STYLE = "Photograph"                # the shared style asks for a tight crop, which is wrong here
            G.PICTURES[name] = (prompt, gen, (64, 64), seed)
            G.picture(name, force)
        finally:
            G.PICTURE_STYLE = saved
        cut(name, key, size)
    sheet()


if __name__ == "__main__":
    main()
