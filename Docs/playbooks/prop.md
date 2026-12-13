# Playbook: generated prop

Status: draft. Written from the scripts and notes of the look-pass props in `Tools/Town/props/`. Not yet run end to end from this page: cold run pending.
Gold example: `Docs/LookPass/p3_props_indoor_1_before_after.jpg` (to be replaced by the best single prop to pass evaluation)
Pegs: `visual-refs/props/<name>/`
One job is: one prop, from real photo to standing in a room in Unity
Expected effort: about an hour, most of it waiting for the GPU. If you are past two hours, stop and report.

First read `objects-which-route.md`. If the thing fits in one hand or is mostly flat panels, this is the wrong playbook.

## 1. Why this exists

Harlan Mills is told through its things. A jukebox with a cracked selector, a coffee machine with a burnt ring under it: these say how long a place has been open and how well it is doing, without a line of dialogue. A prop that looks new, generic or computer-smooth tells the player nobody has ever touched it. The job is not "a jukebox". It is "the Millrace's jukebox".

## 2. Locked

Everything runs on the PC in `D:\Projects\November-Forever`. ComfyUI must be running. Work files go in `Tools/Town/props/out/` and are not committed.

1. **Pegs.** Put 3 to 6 real photos of this kind of object in `visual-refs/props/<name>/`. Real, used, American, 1975 to 2005. At least one must show the back or side. No renders, no other games, no stock photos of new products.
2. **Add the prop to the table.** In `Tools/Town/props/props.py`, add one line to `PROPS`: name, height in metres, triangles, texture size, seed, description. Follow the lines already there.
3. **Write the config.** `python Tools/Town/props/props.py toml`
4. **Concept picture.** Run the asset pipeline up to the concept stage: `powershell -File Tools\Town\gpu_run.ps1 D:\Projects\November-Forever\Tools\Town\props\project.toml --to concept`. To run a single prop instead of the whole table, use the option given in `D:\Projects\Asset-Pipeline\README.md`; do not guess it. Then `python Tools/Town/props/props.py sheet concept` and open `out/_concepts.jpg`. Hold it beside the pegs. If it does not look like a cousin of the photos, change the description or seed and rerun. Do not go on with a concept you would not show Jov.
5. **First mesh.** The same command with `--to cleanup`.
6. **Guide views.** `blender -b -P Tools/Town/props/view_guides.py -- raw <name>` makes straight-on front, left, back, right and top pictures at one scale.
7. **Paint the views.** `python Tools/Town/props/view_paint.py --seeds 1 2 <name>`, look at the candidates in `out/<name>/views/`, then `python Tools/Town/props/view_paint.py --pick --choose front=<n> left=<n> back=<n> <name>`. This is where wear goes on. See part 4.
8. **Four-view mesh.** `python Tools/Town/props/view_mesh.py <name>`
9. **Reduce and bake.** `blender -b -P Tools/Town/props/view_bake.py -- gen <name> <tris> <texture px>` writes `Assets/Town/Props/<name>.fbx` and `.png`.
10. **Check sheet.** `blender -b -P Tools/Town/props/bake_preview.py -- out/<name>_preview.png <name>`. Front and back, flat light. Look at the back. Backs are where these go wrong.
11. **Into Unity.** `powershell -File Tools\Town\unity_run.ps1 TownPropImport.ImportAll props_import`. It must print exit 0.
12. **See it in place.** Open the room or street it belongs in and take two shots from the player's eye height: one at 2 m, one at 8 m. A prop is not finished until it has been seen where it lives, beside something of known size.

Rules that never bend:

- The scripts take the GPU lock (`.gpu-busy`) and the Unity lock (`.unity-busy`) themselves. Never delete a lock you did not create. If one is held for more than 90 minutes, report it.
- Do not edit `project.toml` by hand. It is written by `props.py`.
- Do not touch a prop named in `HANDMADE` in `finish_props.py`.
- Commit only `props.py`, the `.fbx`, the `.png` and what Unity generates for them.

## 3. Ranges

| Thing | Range | Notes |
| --- | --- | --- |
| Triangles | See the budget table in `objects-which-route.md` | Use the low end unless the silhouette needs more |
| Texture | 256 px; 512 only above person size | |
| Height | Measured from a peg, never guessed | Check against a door (2.0 m) or a person (1.7 m) in the photo |
| Wear, share of surface visibly worn | 15 to 40 percent | Under 15 reads new. Over 40 reads as wreckage unless the story says so |
| Lean or sag | 0 to 3 degrees | Most things stand a little off true |
| Colour | Pulled toward grey and brown | Nothing in town is a bright primary colour |

## 4. Your call

- **Whose is it, and how long have they had it?** This decides everything else.
- **Where has it been touched?** Wear goes where hands, feet, spills and weather go: handles, edges, the top of a machine where cups are put down, the kick strip at the bottom. Never evenly all over.
- **What has been done to it?** A repair, a replacement part that does not match, a sticker, a note taped on, something stored on top.
- **What is the one thing a player will remember?**

## 5. Story line first

Before step 2, write one sentence and put it in your report. It must come from the place's entry in the town plan or the locals' files.

- "The Millrace's jukebox: bought the year the mill was sold the first time, half the title cards hand-written since."
- "The Lamplight's coffee machine: the original, the left burner dead for years, so the left pot is always the cold one."

The sentence then drives the description in step 2 and the choices in step 7.

These examples show the voice only. They have not been checked against the locals' files. Yours must be.

## 6. Menu plus one

**Wear menu,** taken from real photos. Pick what the story supports:

- Edges rubbed to bare metal or wood
- Grime in corners and along the bottom
- Sun-faded top or one faded side
- Rust streaks below bolts and seams
- Chipped paint with an older colour beneath
- Dents at trolley and boot height
- Tape, cable ties or wire repairs
- A mismatched replacement panel, knob or leg
- Sticker ghosts and half-peeled labels
- Ring marks and spill stains on flat tops

**Plus one:** one detail not on this list that you can point to in a peg or in a local's file.

**Used list:** read `used/prop.md` first. Two props within sight of each other must not share the same signature detail. Add yours when done.

Words on objects are a known weak point: the painter garbles text. Either leave labels blank and worn, or keep them to shapes that read as text from two metres.

## 7. Good, and dead

**Good.** Look at the gold example and name what works: the silhouette reads from across the room; the wear is where use would put it; the back is finished; the colours sit with the room.

**Dead.** A prop that followed every step and still fails looks like this:

- Clean, even colour, like a product photo.
- Wear spread evenly like a filter.
- Edges melted and soft, corners rounded off, where the real thing is crisp.
- A good front and a smeared back.
- Right in the check sheet, wrong size in the room.
- A generic version of the thing, belonging to nobody.

**It must differ from the gold example** in at least three ways you can name. **One range in part 3 may be broken** if the story line calls for it. Say which and why.

## 8. Hard checks

- [ ] Triangles and texture size within budget
- [ ] Height within 5 percent of the measured peg
- [ ] Stands on the ground: no floating, no sinking, at the origin
- [ ] Front faces the way the kit expects (compare with a neighbour in the check sheet)
- [ ] Back and sides are painted, not smeared or blank
- [ ] `TownPropImport.ImportAll` exits 0 and the prefab is listed in the town kit
- [ ] Two in-place shots taken at 2 m and 8 m from eye height
- [ ] No console errors on entering play
- [ ] Work files not committed

## 9. Life test and rubric

The evaluator takes its own two in-place shots, and sets them beside the pegs and the story line.

| Dimension | 1 | 3 | 5 |
| --- | --- | --- | --- |
| True to the pegs | Could be from any game | The right kind of object | You can tell which photo it came from |
| Lived in | New | Dirty all over | Worn exactly where it is used |
| Irregular | Smooth, symmetrical, perfect | Some variation | Slightly off true in a believable way |
| Specific | Belongs to nobody | Belongs to a kind of place | Belongs to this place, and the story line shows |
| Reads in play | A blob at 8 m | Recognisable | Recognisable at 8 m and rewarding at 2 m |
| Of the era | Too detailed or too smooth | Fits | Indistinguishable from the best props already in the game |

Pass: nothing below 3, average 4 or more, and 4 or more on lived in and specific.

## Known mistakes

- The generator crumples flat-panelled things. If the first mesh has melted edges, stop: this belongs on the hand-built route.
- A front painted well and a back left to the generator's first guess. Always paint and check the back.
- Near-black parts vanish against the black canvas of the views and leave holes in the mesh. Lift the shadows in the view before meshing.
- Height taken from the concept picture instead of a real measurement.
- Checked only in the Blender sheet, never in the room.
