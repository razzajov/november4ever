# Pilot block, built in Unity: evaluation B

JOB: town-map / pilot block (Annex block: south of Mill Street, Garrow Street to Court Street, x -98..-4.5, z -114..-7.5)
EVALUATOR: B, working alone, without seeing evaluator A's scores.
EVIDENCE: all 22 after shots in `Docs/TownMap/pilot/after/` (fixed cameras, overcast fog light); 7 before shots from the same cameras (00, 01, 03, 15, 20, 22, 25); `pilot.txt`, `verify.txt`, `warnings.txt`; the drawing (`before_after_pilot_block.png`, `layers.md`); `harlan_mills_lots.json` (26 lots, 82 fence runs, 76 trees, 3 alleys) and the plan entries in `Docs/Town/harlan_mills.json`; fence and tree code (`LotFences.cs`, `LotTrees.cs`); pegs 04, 05 and 08. I took no shots of my own and saw no video. The judgement is on stills from the worker's fixed cameras.
VERDICT: **FAIL, return.** The rubric average is 3.67, under the pass line of 4. This is a big step up from the town as it was, and most of the yards are worth keeping. It is not yet good enough to be the gold example: at eye level the fences, hedges, alley surfaces and lawns read as machine-made and too neat, which is the exact reason Jov has rejected work before.

---

## 1. Hard checks (playbook part 8 and EVALUATION gate 1) that can be judged on a built block

| Check | Result | Evidence |
| --- | --- | --- |
| Every square metre is a lot, a street or a named open space | **PASS, with a gap in the data** | I sampled the block rect every 0.5 m. 26 lot outlines plus the 3 alleys cover it, with no overlaps, except 150 m² at x -52..-39.5, z -19.5..-7.5. That is the Annex car park (anchor `annex_car_park`, the asphalt with three cars in 00 and 03). It is a named place, so it passes, but the lots file does not own it. |
| No bare ground more than 10 m across, outside named open spaces | **FAIL (marginal)** | I estimated the largest empty circle from buildings, items and trees in the data. Several lived-in yards are over 10 m: lot 331 about 15.7 m (open grass by Water Alley, visible in 00 bottom-right of the middle band), 316 about 13.5 m, 317 about 12.5 m, 318 about 11.8 m, 315 about 11 m. Shot 30 shows lot 316 as one long empty lawn with one small bed and a clothes pole. The empty lots (321, 323, 327) are dated losses and are allowed to be open under `layers.md`. |
| Every bend, jog, dead end and gap tagged with its layer | PASS | The block has no bends. Each gap lot carries event, year, "was" and evidence in the plan (321: snow roof 2001; 323: lunch trade 1998, tile floor; 327: burger lot 1979, pad and sign pole). The lots file drops these fields, so the built data cannot be traced on its own. |
| Trees and ground surfaces drawn as layers | PASS | 76 trees, by species and size: ailanthus 35, mulberry 21, sumac 9, box elder 8, maples 3. 12 ground kinds: lawn, rough grass, walks, gravel, beds, tile floor, pads, vegetable garden and others. |
| Before and after at one scale, plus a one-block close-up | PASS | `before_after_pilot_block.png`, plus 22 matched camera pairs. |
| Anchors unmoved and reachable; walk times | PASS | `verify.txt`: 196 anchors, RESULT: PASS. All three alleys are PathComplete from the diner door (117, 137 and 159 m). |
| Simulation tests pass; `plan_town.py` runs clean; Mill Street lot widths agreed with the shop-front thread | NOT EVIDENCED | None of these is in the material given. They must be shown before roll-out. |
| No console errors | PARTIAL | `warnings.txt` only rules out warnings that start with "Town:". There is no full console log. |
| Triangle budget | FLAG | The block adds 411,806 triangles and 146 meshes (4,866,287 to 5,278,093), about 16k triangles per lot. If the rest of the town costs the same, roll-out adds many millions. No budget is stated. It must be measured before roll-out. |
| Dead-straight lines | FAIL in spirit | Annex Alley and Water Alley run 106 m dead straight, axis-aligned, with ruler edges (00). Every fence sits exactly on a lot line at a level 1.8 m height (14, 31). 19 of 23 buildings have a yaw of exactly 0, 90 or 180 degrees. Straight alleys are true to the company grid (peg 04), but the level, unbroken fence tops and the ruler kerbs of the alleys are not. |
| Repetition within sight | FAIL | Two identical blue sedans stand side by side (12). Chain-link is 52 of the 82 fence runs, all with the same clean mesh (04, 17, 20, 32). There are woodpiles on 5 lots and wash lines on 11. Four households in the one block are "laid-off millwright, heats with wood" (306, 310, 317, 331). |

## 2. Rubric (playbook part 9)

| Dimension | Score | Evidence |
| --- | --- | --- |
| Has a reason | 4 | In 03 and 00, the back of Mill Street, the gravel gap lots, the 1979 sign pole and pad (327) and the tile floor showing through the gravel (323) each trace to a dated layer. The Hrabak driver's lot (328) is a shop building with no yard and no stated reason. |
| True to the pegs | 3 | Beside peg 04 (Johnsonburg blocks), 00 is the right kind of block, but too sparse. The middle band holds only 7 houses on 45 m-deep side lots, with wide lawns and little tree cover, where the peg is crowded with outbuildings and trees. |
| Learnable | 4 | The three alleys can be told apart: Annex Alley is wide patched asphalt behind the shops (10, 11). The Cut is a narrow board-fenced corridor (13, 14). But Water Alley (15, 16) looks very like The Cut at eye level. |
| Filled | 4 | Compared with the hollow before shot (before/00), every lot now has a use and things in it (00, 04, 17). Several yards still show over 10 m of plain lawn (30). |
| Distinct districts | 4 | The commercial back strip (03, 12: gravel, car parks, blank brick) is plainly different from the company-house yards (04, 15). Only one block is built, so this is the most the pilot can show. |
| Edges (here: the block's four faces) | 3 | Mill Street (24), Tanner (20, 21), Garrow (22) and Court (23) differ a little. Garrow and Court both read as house sides with board and picket fences, and none of them has a strong identity. |
| Shows its losses | 4 | Gap parking, the rubble lot, FOR LEASE and FOR RENT shops (03, 24), garages with the door gone or the roof sagging, and a leaning broken-board fence (15). But the rubble lot (321), the block's main loss, is never shown at eye level, and the visible FURNITURE ghost sign is on lot 328, not on the lost furniture store (321). |
| Works at eye level | 3 | 04, 15, 16 and 17 are believable and have things to notice. But every alley view ends in fog or a blank beige box with nothing closing it (10, 13, 14, 16). The Cut (14) is a corridor of level board walls with black slots. 31 is a fence filling the frame. |
| Serves the game | 4 | The Cut is a real back way that only "two kitchen windows" see, set against Garrow and Court, which are public. Annex Alley has the county staff's smoking times. The yards hint at people (chickens and rabbit hutches in 00, the camper, the satellite dish). But no local from the cast lives on this block, and most household facts cannot be seen. |

**Average: 33 / 9 = 3.67. Nothing is below 3, and the three named dimensions (has a reason, filled, serves the game) are each 4. The average is under 4, so: FAIL.**

Two extra scores, because this job has a story line and EVALUATION.md requires 4 or more on these for such jobs:
- **Specific: 3.** The yards say "a type of person": four wood-burning millwrights, three landlord's units, three renting young families, two forty-year widows. Of the facts, only about half put something in the yard: rabbits, chickens, the camper, the dish, the oil tank and the firewood do. "Cuts hair in the kitchen", "plays the radio loud", "porch light on all night" and "drives forty minutes" leave nothing to see.
- **Lived in: 3.** The clutter is there (04, 17), but it is even. There are no worn paths from back door to garage or gate, no mud at gates, no leaves in the yards, and fences and pickets look new (20, 22, 31).

Either score would fail the job on its own.

## 3. The pilot question

> "Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"

**Yes, I expect so, mainly for "too straight" and "too neat", and in places for "boxy" and "flat".** The content of the yards is a real answer to the earlier "empty" complaints: 04, 15 and 17 look like places where somebody lives. The surfaces those things sit on, and the lines that divide them, still look ruled:

- **Too straight:** in 14 and 16 the fence tops are dead level for the whole alley. Every fence sits exactly on a lot line. Alley edges are ruler kerbs. The grass strip down the middle of the cinder alleys is evenly spaced rectangles (13, 14, 16).
- **Too neat:** chain-link is bright clean diamond mesh at about three times real scale, reading as garden trellis (17, 20, 32). Pickets are fresh white (22). Board fences have no weathering or patching variety at eye level (31). Lawns are one even texture with no paths worn in (30).
- **Boxy:** the hedges are stepped green boxes (32). That is how `Hedge()` builds them, as two stacked slabs per run. Garages and wings are plain boxes.
- **Flat:** the yards are level, with no cross-fall, even though round 6 asked for it. The ground has no dips, puddles or mud (30, 00).

Jov would likely say the before and after is a big improvement, then point at 14, 30 and 32.

## 4. Defects, most serious first

| # | Defect | Where (shot) | What to change | Blocks roll-out? |
| --- | --- | --- | --- | --- |
| 1 | Missing fence boards are drawn as opaque black strips (`trim_dark` quads in `LotFences.Board`), not as real gaps. You cannot see through them, and they read as rendering errors. | 14 (both sides), 15 left, 30 right | Leave a real gap: skip the board and show the yard behind, or use a darker plank with the yard visible through a slot. | **Blocks.** It is cheap to fix, but it would be copied to every block. |
| 2 | Fences are too neat and too straight: level tops, one 1.8 m height, exactly on lot lines. Chain-link is 52 of 82 runs, all one clean, oversized, bright mesh. | 14, 16, 17, 20, 31, 32, 04 | Vary height and sag along a run. Let posts lean and step on uneven ground. Galvanise and rust the mesh at real scale (about 5 cm) and darken it. Cut chain-link to about a third of runs and add mixed and patched runs (wire on old posts, plywood repairs). | **Blocks.** This is Jov's stated reason. |
| 3 | Hedges are stepped rectangular boxes. | 32 (lot 309 gate) | Break the silhouette: rounded or irregular tops, see-through bare stems in November, gaps, overgrowth onto the alley. | **Blocks** (gold example). |
| 4 | Yard ground is flat and uniform: one lawn texture, no worn paths, no mud at gates, no leaf litter, no cross-fall. | 30, 31, 00 | Add desire paths from back door to garage, gate and wash line. Add bare patches where cars park and kids play, leaf drifts against fences, a little fall across each lot, and puddles in the alleys. | **Blocks.** |
| 5 | Bare lawn over 10 m in lived-in yards. | 30 (lot 316); lots 317, 318, 331 in 00 | Give these yards what their household would have: a garden gone to stalks, a car on blocks, a burn barrel, a dog run, a tree that seeded itself. | **Blocks** (hard check). |
| 6 | Alley surfaces look generated: hard-edged rectangular patches in Annex Alley's asphalt, and a centre grass strip made of evenly spaced rectangles. | 10; 13, 14, 16 | Make the patches irregular polygons with feathered edges, and make the centre strip continuous but ragged, wider and narrower. Let weeds creep in from the fence lines. | **Blocks** (gold example). |
| 7 | Garages on the east side of The Cut (lots 330, 331, yaw 180) turn their doors south into their own yards, though the data says `door: alley`. The Cut is lined by a blank side wall. | 13 (left wall) | Turn them 90 degrees to face The Cut. Add a check in `build_lots.py` that a garage marked `door: alley` faces its alley. | Fix during roll-out (make it a check). |
| 8 | No alley view closes on anything. All of them dissolve into fog or a blank beige box. | 10, 13, 14, 15, 16 | Close each alley on something singular: a pole with a transformer, a lean-to, a tree hanging over, the tannery chimney if it lines up. The plan says Garrow closes on the tannery chimney; alleys need their own enders. | Fix during roll-out. Note it in the playbook as a block-level step. |
| 9 | Identical car models and colours parked side by side, and the same blue sedan all over the block. | 12; 00 | Vary model and colour per lot, and give each car age and damage. | Fix during roll-out. |
| 10 | Trees look machine-made: perfect binary forks (`LotTrees.Branch`), scrub as bundles of straight sticks, and sumac heads as red cones that read as candles. | 15 (right tree), 31, 11 (left), 16 (left) | Add crookedness, broken limbs and uneven fork angles. Make scrub stems lean and differ in length. Make sumac heads soft, dark-red clusters. | Fix during roll-out (it affects the whole town, so fix it early). |
| 11 | Household kinds repeat inside one block (4 wood-burning millwrights, 3 landlord's units, 3 young renting families, 2 forty-year widows). Half the facts leave nothing in the yard. | 00 and the data for lots 305 to 331 | Cap each kind at 2 per block. Every fact must put at least one thing on the lot or the house (barber chair seen through the kitchen window, radio on the porch rail, porch light on). | Fix during roll-out (data writing), but needed for *specific* ≥ 4. |
| 12 | Lot 328 ("a man who drives for Hrabak") is a two-storey shop building with no yard things. The plan's open porch was dropped between the plan and the lots file. The Annex car park in front of it is in no lot. The FURNITURE ghost sign is on this building, while the data's lost furniture store is lot 321. | 03, 00 | Restore the porch. Give him what a long-haul driver leaves (a parked tractor unit, or nothing kept up, said on purpose). Make the car park the Annex's lot. Move the ghost sign, or make 321's surviving back wall carry it. | Fix during roll-out. |
| 13 | Annex Alley's text promises "the bodega's bins", but the bodega is at z -127, across Tanner Street, 90 m from the alley. This is the same kind of error as the Rialto one fixed in round 6. | data (`annex_alley.what`) | Correct the text, or name a real neighbour. | Fix during roll-out. |
| 14 | Tanner Street front yards are bare of personal things: empty porches, no foundation shrubs, no chairs or flags. | 20, 21 | Give porches their owners' things and add foundation shrubs, as in peg 08. | Fix during roll-out. |
| 15 | The backs of the Mill Street shops are clean blank brick, with little service clutter (no grease drums, meters, back stairs, AC units or wiring). | 12, 03 | Add service-back things per shop use. The walls themselves belong to the other thread. | Fix during roll-out. |
| 16 | Triangle cost of +412k per block is unbudgeted. | `pilot.txt` | Measure trees, fences and props separately, set a per-block budget and add LODs. | Must be measured before roll-out. |
| 17 | Minor: a pale see-through box at the far end of The Cut (probably a fog stand-in); the shot meant to look over a fence into a yard (31) sees only the fence. | 13, 31 | Check what the box is. Re-aim 31 so the evidence shows a yard, which also needs some fences lower than eye height. | Fix during roll-out. |

**Best thing, worth keeping and copying:** the yard content where it works. In 04 there are the kids' slide, a blue tarp, a stack of tyres and a car behind the chain-link. In 17 there is lumber leaning on a brick garage under a sagging wash line. In 15 there is a leaning broken-board panel. And the three alleys differ in surface and purpose. Against the before shots (00, 01 and 03: a hollow grass rectangle ringed by apartment boxes), this is the right direction.

## 5. In the drawing or data but missing from the built block

- **Cross-fall and ground relief.** Round 6 said the pilot must have "a little cross-fall". The yards are level, and the lots file has 2D ground only. (The Annex building's `ground_fall_m: 0.6` is in the plan but not visible.)
- **Lot 328's open porch.** It is in the plan's items but missing from the lots file and the built block.
- **The Annex car park as a lot.** It is in the town and anchors, but not in the lots file.
- **Loss fields** (`event`, `lost_year`, `was`, `evidence`). They are in the plan but not carried into the lots file, so the game cannot name what a vacant lot was.
- **The rubble lot's story at eye level.** Lot 321's back wall, hoarding and rubble (the 2001 furniture store) are in the data and show as marks in 00, but no eye-level shot covers it, so whether it reads as the furniture store's ruin is unproven.
- **"Garages and wash lines down the south side" of Water Alley as a row.** Both are in the data and visible from above (00). Shot 32, which is labelled as the garages on Water Alley, shows a hedge and gate, not the row of garages, so the row is not proven at eye level.
- **The Cut's "whoever has a garage door open".** Two of the four garages on its east side do not open onto it (defect 7).
- **Annex Alley's "bodega's bins".** They cannot be there; the bodega is on another block (defect 13).
- **Specimen and big trees.** The drawing shows three large canopies (lot 305's silver maple, one mid-block, one by Water Alley). They are built as bare trees, which is right for November. Only one reads as big in the air shots (02), so 00 shows almost no tree presence against peg 04.

## Compared with gold

There is no gold yet; this pilot would become it. Against the pegs, it is worse than peg 04 for density and tree cover, and worse than peg 08 for front-yard life and weathered fences.
