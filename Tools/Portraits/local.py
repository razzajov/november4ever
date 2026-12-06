"""One local's painterly portrait set, in three steps (look at the grid between steps).

  python local.py bases <id>                      # 3 neutral candidates -> StyleTest~/<id>/bases_grid.jpg
  python local.py moods <id> <base_seed>          # 8 moods x 2 takes   -> StyleTest~/<id>/moods_grid.jpg
  python local.py install <id> [mood=seed ...]    # crop + save to Assets/Portraits/Resources/Portraits/<id>/
                                                  # (default take is the first seed; override per mood)

Looks live in looks.json: {"<id>": {"look": "...", "smirk": "...", "warm": "...", "box": [x0,y0,x1,y1]}}
smirk/warm/box are optional. Holds the shared .gpu-busy lock while rendering.
"""
import json, shutil, sys
from pathlib import Path
from PIL import Image, ImageDraw
import portraits as P

HERE = Path(__file__).resolve().parent
RES = HERE.parents[1] / "Assets" / "Portraits" / "Resources" / "Portraits"
ORDER = ["neutral", "guarded", "smirk", "irritated", "distracted", "sigh", "warm", "hurt"]
BASE_SEEDS = (31, 32, 33)
MOOD_SEEDS = (41, 42)
STYLE = ("Expressive painterly portrait in gouache and oil, bold visible brush strokes, simplified planes of the face, "
         "strong light and dark shapes, muted desaturated November palette of greys, ochres and dull greens, "
         "rough unfinished edges, realistic adult proportions, quiet mood, healthy natural skin tones, "
         "concept art for a grounded drama game. ")
FRAMING = ("Tight shoulders-up portrait, head and shoulders filling the frame with a little space above the head, "
           "body turned slightly three-quarter, eyes looking at the viewer, calm neutral expression with mouth closed. "
           "Plain blurred pale grey foggy overcast background, flat soft overcast daylight, no text, no border.")
TAIL = (" Keep the same person, same face shape, same hair, same accessories, same clothes, same framing, same background, "
        "same lighting and exactly the same art style and brushwork. The expression is subtle and understated, like a real person. "
        "Keep the same age and the same skin, no added wrinkles, dry face. Do not turn the head.")
MOODS = {
    "neutral": "tired and neutral: face at rest, mouth closed, looking at the viewer",
    "guarded": "slightly wary and guarded: eyes narrowed just a little, lips pressed together, chin a touch lower",
    "smirk": "a faint dry smirk: one corner of the closed mouth lifting, eyes amused, charming",
    "irritated": "mildly irritated: brows lowered a little, mouth a flat line, a tired annoyed look",
    "distracted": "distracted: only the pupils glancing away to the side past the viewer, face blank and at rest",
    "sigh": "a weary sigh: eyes closed, face relaxed, lips slightly parted as if breathing out, calm",
    "warm": "a genuinely warm closed-mouth smile with soft bright eyes, at their most likeable and attractive",
    "hurt": "quietly stung: eyes lowered to the ground, mouth closed and slightly tight, brows almost at rest",
}
BOX = (150, 30, 790, 670)


def looks():
    return json.loads((HERE / "looks.json").read_text(encoding="utf-8"))


def grid(files, dest, tw=300, th=375, cols=8):
    rows = (len(files) + cols - 1) // cols
    s = Image.new("RGB", (tw * min(cols, len(files)), (th + 20) * rows), (24, 24, 24))
    d = ImageDraw.Draw(s)
    for i, f in enumerate(files):
        x, y = (i % cols) * tw, (i // cols) * (th + 20)
        s.paste(Image.open(f).convert("RGB").resize((tw, th), Image.LANCZOS), (x, y))
        d.text((x + 6, y + th + 4), f.stem, fill=(230, 200, 60))
    s.save(dest, quality=88)
    print("grid", dest)


def bases(lid):
    d = P.OUT / lid
    d.mkdir(parents=True, exist_ok=True)
    look = looks()[lid]["look"]
    P.gpu_lock()
    try:
        for s in BASE_SEEDS:
            dest = d / f"base_s{s}.png"
            if not dest.exists():
                P.run(P.zimage(f"{STYLE}Portrait of {look}, an ordinary resident of a small American rust-belt town. {FRAMING}", s, f"nf_portraits/{lid}_base"), dest)
                print("ok", dest.name, flush=True)
    finally:
        P.gpu_unlock()
    grid(sorted(d.glob("base_s*.png")), d / "bases_grid.jpg", cols=3)


def moods(lid, base_seed, only=()):
    d = P.OUT / lid
    L = looks()[lid]
    (P.COMFY_IN / "nf_portraits").mkdir(exist_ok=True)
    shutil.copy(d / f"base_s{base_seed}.png", P.COMFY_IN / "nf_portraits" / f"{lid}.png")
    shutil.copy(d / f"base_s{base_seed}.png", d / "base.png")
    P.gpu_lock()
    try:
        for mood in ORDER:
            if only and mood not in only:
                continue
            desc = L.get(mood, MOODS[mood])
            for s in MOOD_SEEDS:
                dest = d / f"{mood}_s{s}.png"
                if not dest.exists():
                    P.run(P.qwen_edit(f"nf_portraits/{lid}.png", f"Change only the facial expression of this person to {desc}." + TAIL,
                                      s, f"nf_portraits/{lid}_{mood}"), dest)
                    print("ok", lid, mood, s, flush=True)
    finally:
        P.gpu_unlock()
    files = [d / f"{m}_s{s}.png" for s in MOOD_SEEDS for m in ORDER if (d / f"{m}_s{s}.png").exists()]
    grid(files, d / "moods_grid.jpg")


def install(lid, picks):
    d = P.OUT / lid
    box = tuple(looks()[lid].get("box", BOX))
    out = RES / lid
    out.mkdir(parents=True, exist_ok=True)
    sheet = Image.new("RGB", (256 * 8, 256))
    for i, m in enumerate(ORDER):
        src = d / f"{m}_s{picks.get(m, MOOD_SEEDS[0])}.png"
        im = Image.open(src).convert("RGB").crop(box).resize((512, 512), Image.LANCZOS)
        im.save(out / f"{m}.png", optimize=True)
        sheet.paste(im.resize((256, 256)), (i * 256, 0))
    sheet.save(d / "final.jpg", quality=92)
    print("installed", out, sum(f.stat().st_size for f in out.glob("*.png")) // 1024, "KB")


if __name__ == "__main__":
    cmd, lid = sys.argv[1], sys.argv[2]
    if cmd == "bases":
        bases(lid)
    elif cmd == "moods":
        moods(lid, sys.argv[3], sys.argv[4:])
    elif cmd == "install":
        install(lid, dict(a.split("=") for a in sys.argv[3:]))
