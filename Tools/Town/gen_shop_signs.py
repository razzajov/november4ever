"""Every shop sign in town as its own generated picture, so each business has a face: the diner's chipped enamel,
the laundromat's yellowed plastic lightbox, Kessler's gold letters on green. ComfyUI must be running.

    python Tools/Town/gen_shop_signs.py [--force] [names...]     # writes signpic_<slug>.png, 512 by 128
    python Tools/Town/gen_shop_signs.py --trim                   # cut every sign again from its raw picture
    python Tools/Town/gen_shop_signs.py --sheet                  # Tools/Town/raw/_shop_signs.jpg

The slug is the sign's text in lower case with everything but letters and digits turned to "_", which is how
BuildingBuilder finds the picture for a sign. A sign with no picture falls back to plain lettering.
Look at the sheet after generating: a sign whose words came out wrong gets a new seed here and --force.
Two signs were mended by hand after generating, because the generator would not spell them: KESSLER'S had its S
repeated, and CONSOLIDATED had an I set in from MILLS. Regenerating either with --force loses that; mend it again.
Take the shared GPU lock first (Tools/Town/gpu_textures.ps1 shows how) unless this thread already holds it.
"""
import re, sys
from pathlib import Path
from PIL import Image, ImageDraw

sys.path.insert(0, str(Path(__file__).resolve().parent))
import gen_textures as G

FRAME = ("One long horizontal shop sign board photographed straight on, the board fills the whole frame from edge to edge, "
         "nothing else in the picture. %s The sign reads exactly \"%s\" (letter by letter: %s), spelled correctly, with no other words. "
         "The lettering is modest in size and centred, taking up only the middle two thirds of the board's length; "
         "the left end and the right end of the board are blank.")

# text: (what the sign is like, seed)
SIGNS = {
    "LAMPLIGHT DINER": ("A 1950s porcelain enamel diner sign, cream background with a red border, bold red and dark blue lettering, a small painted oil lamp at one end, chipped enamel and rust around the bolts.", 301),
    "WASH-O-MAT": ("A 1970s backlit plastic laundromat sign box, white plastic gone yellow, rounded turquoise and orange lettering, a few soap bubbles, one cracked corner.", 302),
    "KESSLER'S HARDWARE": ("An old hand-painted wooden hardware store sign, dark green board, gold serif letters with a black drop shadow, the paint flaking with age.", 403),
    "CORBIN COUNTY ANNEX": ("A plain government office sign, dark brown panel with sober brushed aluminium capital letters, a little streaked by rain.", 404),
    "SAVINGS AND LOAN": ("A bank sign of raised bronze capital letters fixed to a grey granite band, dignified, the bronze dulled and streaked green.", 405),
    "HARLAN MILLS PUBLIC LIBRARY": ("A public library sign of weathered bronze serif capital letters on pale limestone, rain streaks under each letter.", 406),
    "RIALTO": ("An old cinema marquee sign, deep red with a border of small round light bulbs, most of them dead, tall cream art deco letters, faded and dusty.", 207),
    "THE MILLRACE": ("A bar sign, black painted board with cream saloon-style lettering and a small painted water wheel, worn, smoke-stained.", 308),
    "COUNTY TRANSIT": ("A municipal bus yard sign, blue sheet metal with plain white capital letters and one white stripe, scuffed and faded.", 409),
    "DALE'S AUTO AND PARTS": ("A hand-painted sheet metal garage sign, off-white with red and black block letters and a small painted wrench, oily fingerprints and rust at the edges.", 410),
    "TRI-COUNTY FREIGHT": ("An industrial sign of faded blue stencilled capital letters on a pale grey metal panel, rust streaks, rivets.", 411),
    "SUNNY'S CORNER MARKET": ("A corner shop sign, bright yellow vinyl gone dull, cheerful red rounded letters, a small smiling sun, sun-faded with peeling corners.", 212),
    "HARLAN MILLS CONSOLIDATED SCHOOL": ("A school sign of plain cast metal capital letters on a brick-red painted board, tidy but old.", 413),
    "ST. BRIGID'S": ("A church notice sign, white painted wood with black old-style lettering and a small plain cross, the paint cracked.", 214),
    "HALLORAN'S": ("The sign of a long-closed five and dime store, a faded red band with raised gold letters that have lost most of their gilt, dusty, stained.", 315),
    "BIRCHWOOD HOUSE": ("A care home sign, pale sage green board with soft white rounded lettering and a small white birch leaf, clean but dated.", 416),
    "FOR LEASE": ("A real estate sign, white board with red capital letters and a thin red border, cheap, sun-faded.", 421),
    "FOR SALE": ("A real estate sign, white board with dark blue capital letters and a thin blue border, cheap, weathered.", 422),
    "CLOSED": ("A sheet of plywood painted white with the word brushed on by hand in black paint, drips, uneven.", 323),
    "NO TRESPASSING": ("A warning sign, white metal with stern red capital letters, rust spots and a bullet dent.", 424),
    "PAWN": ("A pawn shop sign, black board with big yellow block letters and three gold balls, garish, faded.", 225),
    "TV REPAIR": ("A 1960s television repair shop sign, pale blue with slanted red retro lettering and a little cartoon television, badly faded.", 426),
    "BARBER": ("A barber shop sign, white board with red and blue striped ends like a barber pole and navy capital letters, old-fashioned.", 227),
    "TAX SERVICE": ("A cheap office sign, white plastic with plain dark green letters, dull, slightly crooked.", 428),
    "DISCOUNT": ("A discount store sign, red plastic with big white and yellow letters, loud, cracked and sun-bleached.", 429),
    "CHECKS CASHED": ("A cheque cashing shop sign, green board with bright yellow capital letters, harsh, grimy.", 430),
    "SHOE REPAIR": ("An old cobbler's sign, brown painted wood with cream hand lettering and a small painted boot, worn smooth.", 331),
    "LIQUOR": ("A liquor store sign, dark red with large white letters outlined in dead neon tubing, dusty.", 232),
    "VACUUM REPAIR": ("A 1970s appliance repair shop sign, orange and brown plastic panel with white rounded lettering, yellowed.", 433),
    "THRIFT": ("A charity thrift shop sign, lilac painted board with friendly hand-painted white lettering, amateur, peeling.", 234),
}


def slug(text):
    return "signpic_" + re.sub(r"[^a-z0-9]+", "_", text.lower()).strip("_")


def board(name):
    """Save the sign from its raw picture, cut down to the board itself: the generator often leaves sky or wall
    round it, which would show as a pale box on the building."""
    import numpy as np
    a = np.asarray(Image.open(G.RAW / (name + ".png")).convert("RGB"), dtype=np.float32) / 255.0
    h, w, _ = a.shape
    # Whatever pale, even colour sits along the top and bottom edges is sky or wall, not sign.
    x0, y0, x1, y1 = 0, 0, w, h
    for _ in range(2):
        part = a[y0:y1, x0:x1]
        edge = np.concatenate([part[:6].reshape(-1, 3), part[-6:].reshape(-1, 3)])
        back = np.median(edge, axis=0)
        if back.min() < 0.62 or np.abs(back - back.mean()).max() > 0.06:
            break
        differs = np.abs(part - back).max(axis=2) > 0.14
        rows = np.where(differs.mean(axis=1) > 0.45)[0]
        cols = np.where(differs.mean(axis=0) > 0.35)[0]
        if len(rows) < part.shape[0] * 0.3 or len(cols) < part.shape[1] * 0.5:
            break
        y0, y1, x0, x1 = y0 + rows[0], y0 + rows[-1] + 1, x0 + cols[0], x0 + cols[-1] + 1
    a = a[y0:y1, x0:x1]
    grey = a.mean(axis=2, keepdims=True)
    a = grey + (a - grey) * 0.8
    Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).resize((512, 128), Image.LANCZOS).save(G.OUT / (name + ".png"))


def sheet():
    found = [(t, G.OUT / (slug(t) + ".png")) for t in SIGNS if (G.OUT / (slug(t) + ".png")).exists()]
    cols = 3
    img = Image.new("RGB", (cols * 520, ((len(found) + cols - 1) // cols) * 150), (40, 40, 40))
    d = ImageDraw.Draw(img)
    for i, (t, p) in enumerate(found):
        x, y = (i % cols) * 520 + 4, (i // cols) * 150 + 4
        img.paste(Image.open(p).convert("RGB"), (x, y + 14))
        d.text((x, y), t, fill=(255, 230, 90))
    G.RAW.mkdir(parents=True, exist_ok=True)
    img.save(G.RAW / "_shop_signs.jpg", quality=90)
    print("wrote", G.RAW / "_shop_signs.jpg", "-", len(found), "of", len(SIGNS))


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    if "--sheet" in sys.argv:
        return sheet()
    if "--trim" in sys.argv:                                  # redo the cut from the raw pictures, no generating
        for text in SIGNS:
            if (G.RAW / (slug(text) + ".png")).exists():
                board(slug(text))
        return sheet()
    force = "--force" in sys.argv
    for text, (look, seed) in SIGNS.items():
        name = slug(text)
        if args and name not in args and text not in args:
            continue
        if (G.OUT / (name + ".png")).exists() and not force:
            continue
        spelled = " ".join("space" if ch == " " else ch for ch in text)
        G.PICTURES[name] = (FRAME % (look, text, spelled), (1536, 384), (512, 128), seed)
        G.picture(name, force)
        board(name)
    sheet()


if __name__ == "__main__":
    main()
