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
    "devon": "a handsome cheerful 29 year old Black American rail yard worker, a big friendly heavy-set man: a wide round full face with full cheeks and a soft jawline, a bit of a double chin, dark brown skin, a big gap-toothed grin showing a clear gap between his front teeth, warm brown eyes crinkled with laugh lines, a broad nose, clean-shaven, short dark twists on top faded at the sides, a thick neck and heavy broad shoulders, a thin silver chain, a grown man with an adult face, wearing a bright orange knit beanie pushed back, a grey hoodie under a red and black buffalo-check flannel jacket",
    "ed": "a jolly 58 year old American rail yard foreman, barrel-chested and heavy: a broad round red face, a big bushy white walrus moustache covering the upper lip, bright blue eyes with enormous laugh lines, a bulbous nose, full cheeks, a double chin, clean-shaven chin, wearing a brown tweed flat cap, a grey quarter-zip pullover under a navy quilted work jacket with a fleece collar",
    "kyle": "a good-looking boy-next-door 24 year old American man, a grown man with an adult face, like a young actor in an indie film: a long face with a defined jaw and a little light stubble, thick light brown hair a bit too long and pushed back off the forehead, hazel green eyes with a bright catchlight, a slightly long straight nose with a small bump, a dimpled chin, an easy relaxed mouth, fair skin with a few faint freckles, clearly in his mid twenties, not a teenager, wearing a black knit watch cap on the back of his head, a faded green hoodie under a tan corduroy jacket with a cream sherpa collar",
    "tasha": "a striking 30 year old Black American woman, strong and direct, beautiful in a grounded way: dark brown skin, high sharp cheekbones, a sharp defined jaw, very direct dark brown eyes with a bright catchlight, a small gap in her left eyebrow, a straight nose, full lips with no lipstick, natural black hair pulled up into a high round puff, small gold hoop earrings, a pen tucked behind one ear, wearing a black turtleneck under an olive green parka",
    "andre": "a very handsome 23 year old Black American man, like a young actor in an indie film: a long lean face, deep brown skin, no hat, a close fade haircut with a crisp shaved part line on one side, a thin neat moustache and no beard, long-lashed dark brown eyes with a bright catchlight, a wide easy closed-mouth smile, high cheekbones, a slim straight nose, a long neck and wide shoulders, wearing a grey hoodie under a faded maroon varsity jacket",
}

KEEP = {
    "gene": "the grey moustache, the ruddy weathered skin",
    "hal": "the bald head, the white fringe, the big ears, the bright pale blue eyes",
    "evelyn": "the white hair knot, the pearl earrings, the clear grey eyes",
    "wes": "the black beanie, the scar on the lip, the light grey-blue eyes",
    "brandon": "the beard, the line-up, the dark brown skin, the warm brown eyes",
    "devon": "the orange beanie, the twists, the dark brown skin, the warm brown eyes",
    "ed": "the white walrus moustache, the flat cap, the bright blue eyes, the red face",
    "kyle": "the light brown hair, the hazel eyes, the dimpled chin, the freckles",
    "tasha": "the high puff of hair, the gold hoops, the gap in the eyebrow, the direct dark eyes",
    "andre": "the fade and shaved part, the thin moustache, the long lashes, the deep brown skin",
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
