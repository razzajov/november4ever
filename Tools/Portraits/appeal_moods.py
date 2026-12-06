"""Moods for the appeal take. Warm and smirk carry the most appeal. Neutral also goes through the edit model."""
import shutil
import portraits as P
TAIL = (" Keep the same person, same face shape, same hair, same glasses position, same clothes, same framing, same background, "
        "same lighting and exactly the same art style and brushwork. The expression is subtle and understated, like a real person. "
        "Keep the same young age and smooth skin, no added wrinkles, dry face. Do not turn the head.")
COMMON = {
    "neutral": "tired and neutral: face at rest, mouth closed, looking at the viewer",
    "guarded": "slightly wary and guarded: eyes narrowed just a little, lips pressed together, chin a touch lower",
    "irritated": "mildly irritated: brows lowered a little, mouth a flat line, a tired annoyed look",
    "distracted": "distracted: only the pupils glancing away to the side past the viewer, face blank and at rest",
    "sigh": "a weary sigh: eyes closed, face relaxed, lips slightly parted as if breathing out, calm",
    "hurt": "quietly stung: eyes lowered to the ground, mouth closed and slightly tight, brows almost at rest",
}
PER = {
    "Tyler2_B_painterly": {
        "smirk": "a shy half-smile he is trying to bite back: one corner of the closed mouth lifting, eyes amused, boyish and charming",
        "warm": "an open, easy, genuinely warm closed-mouth smile with bright soft eyes, at his most likeable and good-looking",
    },
    "Elena3_B_painterly": {
        "smirk": "a slow lopsided smile just starting on one side of her closed mouth, eyes amused and knowing, very attractive",
        "warm": "a slow, lopsided, genuinely warm closed-mouth smile with soft bright eyes, at her most beautiful",
    },
}
only = __import__("sys").argv[1:]
for key, extra in PER.items():
    d = P.OUT / key; d.mkdir(exist_ok=True)
    (P.COMFY_IN / "nf_portraits").mkdir(exist_ok=True)
    shutil.copy(P.OUT / "picked" / f"{key}.png", P.COMFY_IN / "nf_portraits" / f"{key}.png")
    for mood, desc in {**COMMON, **extra}.items():
        if only and mood not in only: continue
        for seed in (41, 42):
            dest = d / f"{mood}_s{seed}.png"
            if dest.exists(): continue
            P.run(P.qwen_edit(f"nf_portraits/{key}.png", f"Change only the facial expression of this person to {desc}." + TAIL, seed, f"nf_portraits/{key}_{mood}"), dest)
            print("ok", key, mood, seed, flush=True)
