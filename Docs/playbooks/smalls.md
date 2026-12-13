# Playbook: smalls kit

Status: design draft. The tool (`Tools/Town/props/smalls.py`) is built in the diner pilot, on the model of `furniture.py`. No worker jobs until that pilot is approved and a cold run passes.
Gold example: the Lamplight Diner table kit, once approved
Pegs: `visual-refs/dressing/<place>/`
One job is: one kit of 8 to 15 hand-sized objects for one kind of place, on one shared texture
Expected effort: half a day for a kit

First read `objects-which-route.md`.

## 1. Why this exists

A room reads as used because of the small things on its surfaces. Ketchup, a napkin dispenser, a stack of saucers, a full ashtray: nobody looks at any one of them, but when they are missing the room is a showroom. There will be hundreds of these on screen, so they must be nearly free to draw, which means very few triangles and one shared texture per kit. They are built by hand from simple shapes because the generator cannot make a clean bottle or plate, and does not need to.

## 2. Locked

1. **Order from the pegs.** Open the place's pegs and list every hand-sized thing on the surfaces. Count them. That list, most common first, is the kit. Do not add things that are not in the photos.
2. **Measure.** Real sizes in centimetres for each item, from the real object or a catalogue. A ketchup bottle is about 21 cm tall and 6 cm across. A diner plate is about 26 cm. Guessed sizes are the first thing that makes a table look wrong.
3. **Build each item from the simplest shape that gives its outline.**
   - Round things (bottles, mugs, plates, glasses, shakers): one side profile spun around its axis, **8 sides**. 6 for anything under 5 cm across.
   - Boxy things (napkin dispenser, menu holder, cash tray): boxes.
   - Flat things (menus, receipts, napkins, coins, beer mats): one or two flat faces with the picture doing the work.
   - No bevels, no inner faces nobody sees, no bottoms on things that never get picked up.
4. **One texture sheet per kit, 512 px.** Every item in the kit shares it. Flat colours, a label shape, a little grime, drawn by the script. One material for the whole kit.
5. **Make states, not just objects.** For each thing that changes with use, make the versions: plate clean / plate with food / plate with scraps; mug empty / mug full; ketchup full / ketchup nearly out; ashtray clean / ashtray full. A state is usually the same mesh with a different patch of the sheet.
6. **Origin at the middle of the base, standing on zero,** so anything can be dropped on a surface.
7. **Write the files.** `Assets/Town/Props/Smalls/<kit>.fbx` (all items as named objects) and `<kit>.png`.
8. **Check sheet.** Every item in a row beside a 1.7 m figure's hand and a plate, flat light.
9. **Into Unity,** then lay the whole kit out on its real surface and take a shot from a seated eye height (1.2 m) and a standing one (1.7 m).

## 3. Ranges

| Thing | Range | Notes |
| --- | --- | --- |
| Triangles per item | 12 to 150 | Plate about 30, mug about 60, bottle about 80 |
| Items per kit | 8 to 15, plus states | |
| Sides on round things | 6 or 8 | Never more. The slight angles are the 2008 look |
| Size | Real size, up to 10 percent larger | Slightly oversized smalls read better at game distance |
| Variants of the commonest item | 2 or 3 | Two ketchup bottles at different levels; mugs in two colours |

## 4. Your call

- **Which brand-less version of each thing does this place buy?** The cheap catering-supply kind, or something with a past.
- **What does not match?** No real diner has a full set of anything. Which mug is the odd one, which shaker has the wrong lid.
- **What is nearly finished, chipped, sticky or refilled from a bigger bottle?**
- **What belongs to one person?** A regular's own mug behind the counter. Dolores's reading glasses by the till.

## 5. Story line first

One sentence for the kit, and one each for up to three items that carry something.

- "The Lamplight's tables: everything was bought once, decades ago, and has been replaced things one at a time ever since, never with the same pattern."
- "The sugar pourers: glass, with a few grains of rice inside against the damp, the way it has always been done here."

These examples show the voice only. They have not been checked against the locals' files. Yours must be.

## 6. Menu plus one

The menu is the list from step 1, so it is different for every place. For a diner table it is roughly: ketchup, mustard, salt, pepper, sugar pourer, napkin dispenser, laminated menu, plate, side plate, mug, saucer, water glass, knife, fork, spoon, paper place mat, check, coins, coffee pot, creamer jug, syrup jug.

**Plus one:** one object that is in the pegs or a local's file and would not be on anyone's generic list for this kind of place.

**No real brands or logos.** Shapes and colours that suggest them are fine.

## 7. Good, and dead

**Dead** looks like:

- Smooth, many-sided bottles and plates that look newer and sharper than the room they are in.
- A perfectly matching set.
- Everything full, clean and unused.
- Right shapes at the wrong size: mugs like buckets, plates like saucers.
- One of each thing, so every table is the same table.

## 8. Hard checks

- [ ] Every item is in the pegs
- [ ] Triangles per item within range; whole kit on one 512 px sheet and one material
- [ ] Sizes within 10 percent of the measured real thing
- [ ] Every item stands on zero at its base centre
- [ ] States made for every item that changes with use
- [ ] No brands or readable logos
- [ ] Seen on its real surface in Unity from 1.2 m and 1.7 m

## 9. Life test and rubric

Judged as a kit laid out on its surface, never one item alone.

| Dimension | 1 | 3 | 5 |
| --- | --- | --- | --- |
| True to the pegs | A generic "restaurant set" | The right things | The same things, in the same cheap versions, as the photos |
| Lived in | All new and full | Some variation in fill and wear | Chips, stains, levels and mismatches where use would put them |
| Specific | Any diner anywhere | A cheap small-town diner | The Lamplight and nowhere else |
| Reads in play | Clutter you cannot identify | Identifiable from a seat | Identifiable from the doorway; the table reads as "diner" at a glance |
| Of the era | Too smooth or detailed | Fits | Sits with the furniture as if made together |

Pass: nothing below 3, average 4 or more.

## Known mistakes

To be filled from the pilot.
