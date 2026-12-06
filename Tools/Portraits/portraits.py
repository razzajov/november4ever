"""Portrait style test driver for ComfyUI (local API).

  python portraits.py bases            # base (neutral) portrait per character x style
  python portraits.py moods [filter]   # 7 mood edits from each base (Qwen Image Edit 2509)
  python portraits.py sheets           # contact sheets per character x style

Outputs land in Assets/Portraits/StyleTest~ (the trailing ~ keeps Unity from importing candidates).
"""
import json, sys, time, shutil, urllib.request, urllib.parse, uuid
from pathlib import Path

COMFY = "http://127.0.0.1:8188"
COMFY_OUT = Path("C:/New-Comfy-UI/output")
COMFY_IN = Path("C:/New-Comfy-UI/input")
OUT = Path(__file__).resolve().parents[2] / "Assets" / "Portraits" / "StyleTest~"
W, H = 896, 1120

CHARACTERS = {
    "Tyler": ("a 19 year old fry cook from a small American rust-belt town: skinny lanky young man, "
              "narrow tired face, slightly hollow cheeks, short messy brown hair, faint patchy stubble, "
              "dark brown eyes with faint shadows under them, wearing a faded olive-grey zip-up hoodie over a dark t-shirt"),
    # Matches the 3D model (Tools/Characters/concepts/Elena.png) and locals/tyler-and-elena.md
    "Elena": ("a 27 year old library assistant from a small American rust-belt town: slim woman with an oval face, "
              "a calm slightly guarded look, dark brown hair centre-parted and tied back tight in a low bun, "
              "brown eyes, thin dark-framed rectangular glasses, no makeup, slightly pale, "
              "wearing a muted rust-brown knitted button cardigan over a pale cream collared blouse buttoned to the neck"),
}

FRAMING = ("Tight shoulders-up portrait, head and shoulders filling the frame, body turned slightly three-quarter, "
           "eyes looking at the viewer, neutral tired expression with mouth closed. "
           "Plain blurred pale grey foggy overcast background, flat soft overcast daylight, no text, no border.")

STYLES = {
    "A_photo": ("Bleak candid photograph taken on a cheap 2008 compact digital camera, desaturated washed-out colours, "
                "cold grey-green cast, slight sensor noise, flat overcast light, unglamorous documentary realism, ordinary person. "),
    "B_painterly": ("Expressive painterly portrait in gouache and oil, bold visible brush strokes, simplified planes of the face, "
                    "strong light and dark shapes, muted desaturated November palette of greys, ochres and dull greens, "
                    "rough unfinished edges, realistic adult proportions, sombre mood, concept art for a grounded drama game. "),
    "C_ink": ("High-contrast graphic novel portrait, heavy black ink shadows and confident brush-pen linework, "
              "flat muted colour washes in a limited palette of grey, dull olive and ochre, halftone grain, "
              "realistic adult proportions, gritty grounded noir comic style, not manga, not cartoonish. "),
}

# The eight moods from the design doc. "neutral" is the base image itself.
MOODS = {
    "guarded": "slightly wary and guarded: eyes narrowed just a little, lips pressed together, chin a touch lower",
    "smirk": "a faint dry smirk: one corner of the closed mouth lifted very slightly, deadpan eyes",
    "irritated": "mildly irritated: brows lowered a little, mouth a flat line, a tired annoyed look",
    "distracted": "distracted: head unchanged, only the eyes glancing away to the side past the viewer, face relaxed and blank",
    "sigh": "a weary sigh: eyes closed, face relaxed and slack, lips slightly parted as if breathing out, calm and not crying",
    "warm": "quietly warm: a very small soft closed-mouth smile, relaxed eyes",
    "hurt": "quietly hurt: eyes lowered, eyebrows raised very slightly in the middle, mouth closed, holding it in, dry eyes",
}


def post(path, data):
    req = urllib.request.Request(COMFY + path, json.dumps(data).encode(), {"Content-Type": "application/json"})
    return json.load(urllib.request.urlopen(req))


def get(path):
    return json.load(urllib.request.urlopen(COMFY + path))


LOCK = Path(__file__).resolve().parents[2] / ".gpu-busy"
ME = "portraits thread"


def gpu_lock():
    """Shared rule with the 3D characters thread: one GPU user at a time. Wait if someone else holds .gpu-busy."""
    while LOCK.exists() and not LOCK.read_text(errors="ignore").startswith(ME):
        time.sleep(20)
    LOCK.write_text(ME)


def gpu_unlock():
    if LOCK.exists() and LOCK.read_text(errors="ignore").startswith(ME):
        LOCK.unlink()


def run(graph, dest: Path):
    """Queue a graph, wait for it, copy its first output image to dest."""
    pid = post("/prompt", {"prompt": graph, "client_id": uuid.uuid4().hex})["prompt_id"]
    while True:
        h = get("/history/" + pid)
        if pid in h and h[pid].get("status", {}).get("completed") is not None:
            entry = h[pid]
            if entry["status"].get("status_str") == "error":
                raise RuntimeError(json.dumps(entry["status"])[:1500])
            for out in entry["outputs"].values():
                for im in out.get("images", []):
                    src = COMFY_OUT / im["subfolder"] / im["filename"]
                    dest.parent.mkdir(parents=True, exist_ok=True)
                    shutil.copy(src, dest)
                    return dest
            raise RuntimeError("no image output")
        time.sleep(1.5)


def zimage(prompt, seed, prefix):
    return {
        "1": {"class_type": "UNETLoader", "inputs": {"unet_name": "z_image_turbo_bf16.safetensors", "weight_dtype": "default"}},
        "2": {"class_type": "CLIPLoader", "inputs": {"clip_name": "qwen_3_4b.safetensors", "type": "lumina2", "device": "default"}},
        "3": {"class_type": "VAELoader", "inputs": {"vae_name": "ae.safetensors"}},
        "4": {"class_type": "CLIPTextEncode", "inputs": {"text": prompt, "clip": ["2", 0]}},
        "5": {"class_type": "ConditioningZeroOut", "inputs": {"conditioning": ["4", 0]}},
        "6": {"class_type": "ModelSamplingAuraFlow", "inputs": {"shift": 3.0, "model": ["1", 0]}},
        "7": {"class_type": "EmptySD3LatentImage", "inputs": {"width": W, "height": H, "batch_size": 1}},
        "8": {"class_type": "KSampler", "inputs": {"seed": seed, "steps": 9, "cfg": 1.0, "sampler_name": "euler", "scheduler": "simple",
                                                   "denoise": 1.0, "model": ["6", 0], "positive": ["4", 0], "negative": ["5", 0], "latent_image": ["7", 0]}},
        "9": {"class_type": "VAEDecode", "inputs": {"samples": ["8", 0], "vae": ["3", 0]}},
        "10": {"class_type": "SaveImage", "inputs": {"filename_prefix": prefix, "images": ["9", 0]}},
    }


def qwen_edit(image_name, prompt, seed, prefix):
    return {
        "1": {"class_type": "UNETLoader", "inputs": {"unet_name": "qwen_image_edit_2509_fp8_e4m3fn.safetensors", "weight_dtype": "default"}},
        "2": {"class_type": "LoraLoaderModelOnly", "inputs": {"model": ["1", 0], "lora_name": "Qwen-Image-Edit-2509-Lightning-4steps-V1.0-bf16.safetensors", "strength_model": 1.0}},
        "3": {"class_type": "ModelSamplingAuraFlow", "inputs": {"model": ["2", 0], "shift": 3.0}},
        "4": {"class_type": "CFGNorm", "inputs": {"model": ["3", 0], "strength": 1.0}},
        "5": {"class_type": "CLIPLoader", "inputs": {"clip_name": "qwen_2.5_vl_7b_fp8_scaled.safetensors", "type": "qwen_image", "device": "default"}},
        "6": {"class_type": "VAELoader", "inputs": {"vae_name": "qwen_image_vae.safetensors"}},
        "7": {"class_type": "LoadImage", "inputs": {"image": image_name}},
        "9": {"class_type": "TextEncodeQwenImageEditPlus", "inputs": {"clip": ["5", 0], "vae": ["6", 0], "image1": ["7", 0], "prompt": prompt}},
        "10": {"class_type": "TextEncodeQwenImageEditPlus", "inputs": {"clip": ["5", 0], "vae": ["6", 0], "image1": ["7", 0], "prompt": ""}},
        "11": {"class_type": "VAEEncode", "inputs": {"pixels": ["7", 0], "vae": ["6", 0]}},
        "12": {"class_type": "KSampler", "inputs": {"model": ["4", 0], "positive": ["9", 0], "negative": ["10", 0], "latent_image": ["11", 0],
                                                    "seed": seed, "steps": 4, "cfg": 1.0, "sampler_name": "euler", "scheduler": "simple", "denoise": 1.0}},
        "13": {"class_type": "VAEDecode", "inputs": {"samples": ["12", 0], "vae": ["6", 0]}},
        "14": {"class_type": "SaveImage", "inputs": {"images": ["13", 0], "filename_prefix": prefix}},
    }


def bases(seeds=(11, 12)):
    for name, desc in CHARACTERS.items():
        for style, sp in STYLES.items():
            for s in seeds:
                dest = OUT / "bases" / f"{name}_{style}_s{s}.png"
                if dest.exists():
                    continue
                run(zimage(f"{sp}Portrait of {desc}. {FRAMING}", s, f"nf_portraits/base_{name}_{style}"), dest)
                print("ok", dest.name, flush=True)


def moods(filt=""):
    for base in sorted((OUT / "picked").glob("*.png")):
        if filt and filt not in base.name:
            continue
        key = base.stem  # e.g. Tyler_A_photo
        (COMFY_IN / "nf_portraits").mkdir(exist_ok=True)
        shutil.copy(base, COMFY_IN / "nf_portraits" / base.name)
        d = OUT / key
        d.mkdir(exist_ok=True)
        shutil.copy(base, d / "neutral.png")
        for mood, desc in MOODS.items():
            dest = d / f"{mood}.png"
            if dest.exists():
                continue
            prompt = (f"Change only the facial expression of this person to {desc}. "
                      "Keep the same person, same face shape, same hair, same clothes, same framing, same background, "
                      "same lighting and exactly the same art style and rendering technique. "
                      "The expression is subtle and understated, like a real person and not an actor. "
                      "Keep the same young age and the same smooth skin: no added wrinkles, no crow's feet, no deep creases, no tears.")
            run(qwen_edit(f"nf_portraits/{base.name}", prompt, 5, f"nf_portraits/{key}_{mood}"), dest)
            print("ok", key, mood, flush=True)


def sheets():
    from PIL import Image, ImageDraw
    order = ["neutral"] + list(MOODS)
    for d in sorted(p for p in OUT.iterdir() if p.is_dir() and (p / "neutral.png").exists()):
        tw, th, pad = 448, 560, 26
        sheet = Image.new("RGB", (tw * 4, (th + pad) * 2), (24, 24, 24))
        dr = ImageDraw.Draw(sheet)
        for i, m in enumerate(order):
            f = d / f"{m}.png"
            if not f.exists():
                continue
            x, y = (i % 4) * tw, (i // 4) * (th + pad)
            sheet.paste(Image.open(f).convert("RGB").resize((tw, th), Image.LANCZOS), (x, y))
            dr.text((x + 8, y + th + 6), m, fill=(230, 200, 60))
        sheet.save(OUT / f"sheet_{d.name}.jpg", quality=90)
        print("sheet", d.name)


if __name__ == "__main__":
    cmd = sys.argv[1]
    if cmd == "bases":
        bases()
    elif cmd == "moods":
        moods(sys.argv[2] if len(sys.argv) > 2 else "")
    elif cmd == "sheets":
        sheets()
