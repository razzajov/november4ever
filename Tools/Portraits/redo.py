"""One-off fixes for moods that drifted. Usage: python redo.py"""
import portraits as P
TAIL = (" Keep the same person, same face shape, same hair exactly as it is, same clothes, same framing, same background, "
        "same lighting and exactly the same art style and rendering technique. The expression is subtle and understated. "
        "Keep the same young age and smooth skin. Completely dry face and dry cheeks.")
FIX = {
    "neutral": "Change only the facial expression of this person to tired and neutral: face at rest, mouth closed, looking at the viewer.",
    "distracted": "Change only the eyes of this person so the pupils look far off to the left side, away from the viewer, with a blank absent face at rest. Do not turn the head.",
    "hurt": "Change only the facial expression of this person to quietly stung: eyes lowered to the ground, mouth closed and slightly tight, brows almost at rest.",
}
for key in ["Tyler_B_painterly", "Elena_B_painterly"]:
    for mood, prompt in FIX.items():
        for seed in (21, 22):
            dest = P.OUT / key / "redo" / f"{mood}_s{seed}.png"
            if not dest.exists():
                P.run(P.qwen_edit(f"nf_portraits/{key}.png", prompt + TAIL, seed, f"nf_portraits/{key}_redo_{mood}"), dest)
                print("ok", key, mood, seed, flush=True)
