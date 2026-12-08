"""Portraits from an AI photo reference (batch 1: Gene, Hal, Evelyn, Wes, Brandon): AI photo reference -> painterly repaint -> moods (local.py).

  python photo_ref.py refs <id> [seeds...]          photoreal reference faces (AI-made, no real person)
  python photo_ref.py repaint <id> <ref_seed> [seeds...]  repaint a reference into the portrait style -> base_s<seed>.png
  python photo_ref.py moods <id> <base_seed> [moods...]
  python photo_ref.py install <id> [mood=seed ...]
"""
import sys, shutil
from pathlib import Path
from PIL import Image
sys.path.insert(0, r"D:\Projects\November-Forever\Tools\Portraits")
import portraits as P
P.ME = "batch1 portraits"
import local as L

PHOTO = ("Candid natural-light portrait photograph, 85mm lens, shallow depth of field, realistic skin texture, "
         "overcast window light, plain pale grey studio backdrop. ")
FRAME = ("Tight shoulders-up portrait, head and shoulders filling the frame with a little space above the head, "
         "body turned slightly three-quarter, eyes looking at the camera, calm neutral expression with mouth closed. No text.")

REFS = {
    "gene": "a 55 year old American scrapyard owner, a plain solid working man, not handsome but likeable: a broad square face, heavy jaw, a short nose that was once broken, small deep-set pale grey eyes under heavy brows, crow's feet, a weathered outdoor face with ruddy cheeks, a thick neatly trimmed grey moustache, a short grey crew cut, clean-shaven chin, a thick neck, wearing a grey hooded sweatshirt under a brown canvas work coat with a dark brown corduroy collar",
    "hal": "an 88 year old retired American mill foreman in a care home, very old and frail but still sharp: a long bony face, deep wrinkles and liver spots, a big bald head with a thin fringe of white hair around the sides, very large ears, very bright pale blue eyes with a spark of humour, a long straight nose, thin lips, clean-shaven, a thin neck, wearing a brown knitted cardigan with leather buttons over a red and grey checked flannel shirt buttoned to the neck",
    "evelyn": "a 79 year old American woman from an old wealthy family, handsome rather than pretty, elegant and composed: a long narrow face, high sharp cheekbones, a strong aquiline nose, very clear pale grey eyes, finely lined pale skin, thin lips with a touch of muted rose lipstick, white hair pulled back smoothly into a low knot, small pearl earrings, wearing a cream silk blouse buttoned to the neck under a dark brown mink fur coat",
    "wes": "a strikingly handsome 22 year old American man, like a young actor in an indie film: a lean angular face, high cheekbones, a strong defined jaw with light stubble, straight dark brows, light grey-blue eyes with a bright catchlight, a straight nose, full lips with a thin pale scar through the upper lip, dark blond hair buzzed very short, pale windburned skin, wearing a black knit beanie pushed back, a grey hoodie under a brown duck canvas work jacket",
    "brandon": "a strikingly handsome 28 year old Black American man, warm and gentle, like a leading man in an indie film: a wide open friendly face, dark brown skin, warm dark brown eyes with a bright catchlight, a broad nose, full lips, a short neat black beard, close-cropped black hair with a sharp line-up, a thick strong neck and big shoulders, wearing a navy hooded sweatshirt under a heavy tan canvas work jacket with a brown corduroy collar",
}

KEEP = {
    "gene": "the grey moustache, the ruddy weathered skin",
    "hal": "the bald head, the white fringe, the big ears, the bright pale blue eyes",
    "evelyn": "the white hair knot, the pearl earrings, the clear grey eyes",
    "wes": "the black beanie, the scar on the lip, the light grey-blue eyes",
    "brandon": "the beard, the line-up, the dark brown skin, the warm brown eyes",
}


def refs(lid, seeds):
    d = P.OUT / lid
    d.mkdir(parents=True, exist_ok=True)
    P.gpu_lock()
    try:
        for s in seeds:
            dest = d / f"ref_s{s}.png"
            if not dest.exists():
                P.run(P.zimage(f"{PHOTO}Portrait of {REFS[lid]}. {FRAME}", s, f"nf_portraits/{lid}_ref"), dest)
                print("ok", dest.name, flush=True)
    finally:
        P.gpu_unlock()
    L.grid(sorted(d.glob("ref_s*.png")), d / "refs_grid.jpg", cols=4)


def repaint(lid, ref_seed, seeds):
    d = P.OUT / lid
    (P.COMFY_IN / "nf_portraits").mkdir(exist_ok=True)
    name = f"nf_portraits/{lid}_ref.png"
    Image.open(d / f"ref_s{ref_seed}.png").convert("RGB").resize((P.W, P.H)).save(P.COMFY_IN / name)
    prompt = ("Repaint this exact photo in a different medium, keeping exactly the same person, the same face shape, "
              f"the same features, {KEEP[lid]}, the same age, the same clothes, the same framing and pose. "
              "Flattering soft light on the face. Plain blurred pale grey foggy background. Style: " + L.STYLE)
    P.gpu_lock()
    try:
        for s in seeds:
            dest = d / f"base_s{s}.png"
            if not dest.exists():
                P.run(P.qwen_edit(name, prompt, s, f"nf_portraits/{lid}_repaint"), dest)
                print("ok", dest.name, flush=True)
    finally:
        P.gpu_unlock()
    L.grid(sorted(d.glob("base_s*.png")), d / "bases_grid.jpg", cols=4)


if __name__ == "__main__":
    cmd, lid = sys.argv[1], sys.argv[2]
    if cmd == "refs":
        refs(lid, [int(a) for a in sys.argv[3:]])
    elif cmd == "repaint":
        repaint(lid, sys.argv[3], [int(a) for a in sys.argv[4:]])
    elif cmd == "moods":
        L.moods(lid, sys.argv[3], sys.argv[4:])
    elif cmd == "install":
        L.install(lid, dict(a.split("=") for a in sys.argv[3:]))
