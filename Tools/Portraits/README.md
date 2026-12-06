# Portraits

Style: expressive painterly (style `B_painterly`), picked by Jov on 2026-12-06 over bleak photo and graphic ink.
Eight moods per local: neutral, guarded, smirk, irritated, distracted, sigh, warm, hurt.
The game loads `Assets/Portraits/Resources/Portraits/<id>/<mood>.png` (512 px square, about 260 KB each).

## Adding a local

ComfyUI must be running on port 8188. Everything runs locally: Z-Image Turbo for the base face,
Qwen Image Edit 2509 with the 4-step Lightning LoRA for the expressions.

1. Add the local's look to `CHARACTERS` in `portraits.py`. Copy hair, glasses and clothes from the 3D concept
   in `Tools/Characters/concepts.toml` so the portrait matches the model.
2. `python portraits.py bases` makes two neutral candidates per style in `Assets/Portraits/StyleTest~/bases`.
3. Copy the best one to `StyleTest~/picked/<Name>_B_painterly.png`.
4. `python portraits.py moods <Name>_B_painterly` makes the seven other moods by editing only the expression.
5. `python portraits.py sheets` builds a contact sheet. Look at every mood next to neutral.
6. Redo any mood that drifted (see `redo.py`: new seed, tighter wording). Also run neutral through the edit model,
   so all eight share the same finish.
7. Crop all eight with the same box to 512 px square and save under `Resources/Portraits/<id>/`.

## What goes wrong

- Strong mood words age the face and add tears. Keep the wording mild and say "no added wrinkles, dry face".
- "distracted" tends to turn the whole head, and hair can restyle itself. Try another seed.
- The graphic ink style aged faces the most; the photo style held identity best.

`StyleTest~` is ignored by Unity (trailing `~`). `v1` inside it is the first three-style comparison.
