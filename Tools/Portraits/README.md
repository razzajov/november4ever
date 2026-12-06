# Portraits

Style: expressive painterly (style `B_painterly`), picked by Jov on 2026-12-06 over bleak photo and graphic ink.
Eight moods per local: neutral, guarded, smirk, irritated, distracted, sigh, warm, hurt.
The game loads `Assets/Portraits/Resources/Portraits/<id>/<mood>.png` (512 px square, about 260 KB each).

## Adding a local

ComfyUI must be running on port 8188. Everything runs locally: Z-Image Turbo for the base face,
Qwen Image Edit 2509 with the 4-step Lightning LoRA for the expressions. One thread per local can run this;
`local.py` waits on the shared `.gpu-busy` lock in the repo root and releases it when its batch ends.

1. Add the local to `looks.json` under their id: `look` is one sentence of age, job, build, face, hair,
   accessories and clothes. Copy it from `locals/<id>.json` and the 3D concept in `Tools/Characters/concepts.toml`
   so the portrait matches the model. Do not add traits the brief does not state. Optional keys override one mood's
   wording (`smirk` and `warm` should carry the local's appeal) and `box` overrides the crop.
2. `python local.py bases <id>` makes three neutral candidates. Look at `StyleTest~/<id>/bases_grid.jpg`.
3. `python local.py moods <id> <seed of the face you picked>` makes eight moods, two takes each.
   Look at `StyleTest~/<id>/moods_grid.jpg`. To redo some moods, delete their files and add the mood names to the command.
4. `python local.py install <id> [mood=seed ...]` crops and saves the eight PNGs to
   `Assets/Portraits/Resources/Portraits/<id>/`. The first take is used unless you name another. Check `final.jpg`.
5. Commit only your own paths: `Assets/Portraits/Resources/Portraits/<id>` and your entry in `looks.json`.

Appeal rule: grounded, real-world attractive, never glamour or advert. It shows most in warm and smirk.

## What goes wrong

- Strong mood words age the face and add tears. Keep the wording mild and say "no added wrinkles, dry face".
- "distracted" tends to turn the whole head, and hair can restyle itself. Try another seed.
- The edit model adds whatever the prompt names. Mentioning glasses gave Tyler glasses; add "He wears no glasses" to the mood text if that happens.
- A look that says "in a small town" paints a street behind the face. Keep the place out of the look.
- The graphic ink style aged faces the most; the photo style held identity best.

`StyleTest~` is ignored by Unity (trailing `~`). `v1` inside it is the first three-style comparison.
