# Pilot block, built: evaluation D (after the rework)

JOB: town map / pilot block, built in Unity: the Annex block, south of Mill Street, from Garrow Street to Court Street (x -98..-4.5, z -114..-7.5).
EVIDENCE:
- All 22 after shots in `Docs/TownMap/pilot/after/`, taken from the worker's fixed cameras in overcast fog. I took no shots of my own and saw no video.
- 7 before shots: 00, 01, 10, 13, 20, 22 and 30.
- The run outputs: `pilot.txt`, `verify.txt`, `warnings.txt`, `console.txt`, `simcli.txt` and `mill-street-lots.md`.
- The drawing: `before_after_pilot_block.png` and `layers.md`.
- The pegs: `04_johnsonburg-blocks-and-alleys`, `08_westernport-street-in-snow` and `pegs.md`.
- The data: `harlan_mills_lots.json` at commit 27af403, with 26 lots, 81 fence runs, 82 trees and 3 alleys. I checked coverage, open ground, building sizes, fences, garages, cars and the pad on lot 312 against it.
- The code: `build_lots.py` (`wear`, vehicle pads), `LotFences.cs` (`Nudge`, `Hedge`) and the commit log.

I scored the photographs before reading evaluations A and B.

VERDICT: **FAIL. Return to the lead.** This is the pilot's second failed judgment, so under EVALUATION.md it goes back to the lead for a different approach, not a third polish. The rework fixed most of what was asked, and it is much closer than before. What is left is the rhythm of the whole block at eye level, not a list of props:
- the Tanner Street row repeats,
- the alleys are ruled corridors that close on nothing,
- the clipped hedge is still blocks,
- the households are written from a template.

---

## 1. Hard checks that can be judged on a built block

| Check | Result | Evidence |
| --- | --- | --- |
| Every square metre is a lot, a street or a named open space | **PASS** | I unioned the 26 lot outlines and the 3 alley strips over the block. They leave 150 m² at x -52..-39.5, z -19.5..-7.5, which is `annex_car_park`, a named place in `plan_town.py` (the asphalt with three cars in 03). There are no overlaps. |
| No bare ground more than 10 m across, outside named open spaces | **PASS** | `open_m` in the lots file is at most 6.5 m (lots 315, 316 and 331). The last round's 11–16 m lawns are gone. At eye level, 30 still *reads* as a long lawn, but there is a bed, a clothes pole and a path in it. |
| Every bend, jog, dead end and gap tagged with its layer | **PASS** | The block has no bends. The alleys are L3, the company grid. The three Mill Street gaps each have a year and a cause (321: 2001, 323: 1998, 327: 1979; `mill-street-lots.md`). The lots file marks them `rubble_lot` and `gap_parking`. |
| Trees and ground surfaces as layers | **PASS** | There are 82 trees, mostly weed species (37 ailanthus, 21 mulberry, 9 sumac, 8 box elder), with 6 planted. The ground layers are lawn, rough grass, weeds, worn path, dirt, ruts, gravel, tile floor, concrete pad and beds, each with a layer order. |
| Every rung of the privacy ladder | **PASS** | Public: the Mill Street fronts (24). Half-public: the porches on Tanner and the Annex car park (20, 03). Back: the three alleys (10–16). Hidden: the yards behind board fences off The Cut (14, 31). |
| Public route and back route | **PASS** | `pilot.txt` shows all three alleys PathComplete from the diner door (117, 137 and 159 m). Tanner Street to the back of Mill Street works by The Cut and Annex Alley without using Garrow or Court. |
| `plan_town.py` / anchors unmoved / named places reachable | **PASS** | `verify.txt`: 196 anchors, RESULT: PASS. |
| Compiles, no console errors | **PASS** | `console.txt`: 0 "error CS". The only error line is Unity licensing failing to refresh its token, and the batch exited 0. |
| Simulation tests pass | **PASS, on an older checkout** | `simcli.txt`: 422 passed, 0 failed, on 650c2db. Three commits since then (e293d49, aef7070, 27af403) changed lot data and runtime code, so re-run on the final commit before roll-out. |
| Mill Street lot widths agreed with the shop-front thread | **PASS** | `mill-street-lots.md`: filler shops are 6.0–8.0 m wide and touching, with 14–16.7 m clear behind. Trivially, lot 325's depth is 13.1 m in the data against the 13 m cap. |
| Before and after at one scale, plus a close-up | **PASS** | 22 matched camera pairs and `before_after_pilot_block.png`. |
| (EVALUATION gate 1) Dead-straight lines | **FAIL in spirit** | Annex Alley and Water Alley are each a single two-point segment 106 m long. All 81 fence runs are axis-aligned in the data; the renderer nudges posts by up to ±0.38 m. All 14 garages sit at multiples of 90°. The board fence along Water Alley (16, right) and the fence in 31 read as one level wall. The straight alley lines are true to L3. The level, unbroken walls along them are not. |
| (EVALUATION gate 1) Repetition | **FAIL (borderline)** | There is a wash line on 11 of the 18 house lots and a garage on 14. Ten Tanner Street houses are all two-storey front-gable doubles, 5.7–6.3 m tall, each with a front walk to the pavement (00, 21, 25). The household lines repeat: "laid-off millwright, heats with wood" 4 times, "landlord's unit, tenants come and go" 3 times, "young family, renting" 3 times, "widow, forty years in the house" twice. |
| Triangle budget | **FLAG** | 5,295,776 triangles in all, about +430k over the town before this block. There is no budget, and it must be measured before roll-out multiplies it. |

## 2. Rubric (playbook part 9)

| Dimension | Score | Evidence |
| --- | --- | --- |
| Has a reason | 4 | In 03 and 00, every Mill Street gap has its own ground and date: the tile floor of the 1998 shoe shop, the 1979 pad, and the 2001 rubble lot at the Court Street end of 10. Every yard names a household whose things are on it: woodpiles on the wood-burners' lots, ladders and a pickup on 312, the oil tank on 331. |
| True to the pegs | 3 | Beside peg 04, 00 has the right anatomy: house to the street, yard, garage on the alley. But it is thinner in trees and outbuildings. The Tanner Street row in 21 and 25 is a march of near-identical gables, where peg 08 has mixed roof forms, porches with things on them and shrubs. |
| Learnable | 4 | 03 shows the whole block in one look: shops and Annex, car park, Annex Alley, side-facing houses split by The Cut, Water Alley, the Tanner row. But The Cut (13, 14) and Water Alley (15, 16) are still hard to tell apart at eye level. |
| Filled | 4 | The hollow square of before/00 and before/30 is gone. In 00 every lot holds a house, a worn path to a garage or gate, and its own clutter. 04 and 17 are full yards. |
| Distinct districts | 4 | In 01 and 03, the brick and gravel Mill Street strip reads plainly apart from the gabled, fenced house yards. One block cannot show more. |
| Edges (the block's four faces) | 3 | Mill Street (24), Tanner (20), Garrow (22) and Court (23) are believable. Garrow and Court read alike: house sides, picket and board fences. |
| Shows its losses | 4 | 03 shows the gap teeth on Mill Street with their pads. 23 shows boarded windows. FOR LEASE and FOR SALE appear in 24. 10 shows the rubble lot. That rubble lot reads as a gravel yard with a low block wall, not the remains of a three-storey store. |
| Works at eye level | 3 | 04, 15 and 17 make you slow down: tyres, a tarp, a kid's slide, a van behind rusting chain link, lumber leant on a brick garage under a wash line. But: every alley view dissolves into fog with nothing closing it (10, 13, 14, 15, 16); 31 is a frame of fence; 32 is a wall of clipped blocks; 21 and 25 are an even row. |
| Serves the game | 3 | The back routes exist and are walkable, and board against chain-link gives a real seen or unseen choice (15 against 14). But no shot gives the player a reason to look for a particular person. Of the visible household facts, the camper (318), the chickens (314), the rabbits (313) and the dish (311) appear in no eye-level shot. No door on the alleys belongs to anyone the player knows. |

**Average: 32 / 9 = 3.56. Serves the game is 3, below the required 4. FAIL** by the playbook's pass line (nothing below 3, average 4 or more, and 4 or more on has a reason, filled and serves the game).

EVALUATION.md also requires 4 or more on these for a job with a story line:
- **Lived in: 4.** The backs now have wear where use puts it: ruts under the pickup on 312, dirt by the back steps, paths to garages (00), rust on the chain link behind the shops (10, 12), a sagging garage roof and leaning boards (15). The fronts are still tidy (20, 22).
- **Specific: 3.** The yards say "a type of person", and the types are repeated from a list (see the repetition check). About half the facts leave nothing visible. Nothing in 20–25 tells one front porch from another.
- **Irregular: 3.** It is varied, but in an obvious pattern: one house type down Tanner, straight alleys walled by level fences, garages at right angles, and clipped hedge clumps of one size.

### The three questions in words
1. *Why is any bend, gap or block like that?* Each gap has a dated cause. The alley lines come from the company surveyor (L3). The yards come from their households. The straightness is earned. The evenness of the house row is not explained by any layer.
2. *Draw it from memory.* Yes: shops and Annex, alley, side houses split by The Cut, alley, the Tanner row.
3. *Two locals who know each other.* Tyler's flat is at (-86, +6.5) on the north side of Mill Street. The bodega and Gill's door are at (-91.9, -127.6) across Tanner Street. Tyler can walk openly down Garrow Street, or go by Annex Alley, The Cut and Water Alley behind the fences. Anyone at the Annex door or in its car park sees him at the north end of The Cut. The routes work on paper. Nothing in the photographs yet makes the back route feel like a choice.

## 3. The extra pilot question

> "Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"

**Yes, I think so, for "too straight" and "too neat", and in one place for "boxy". Less so for "flat".** The rework answered the things a reviewer points at up close:
- the black fence slots are gone,
- the chain link rusts and sags,
- the asphalt is grey and patched,
- paths and ruts are worn into the yards.

Jov looks at the whole frame first, though, and the whole frame is still ruled:
- **Too straight:** Water Alley (16) is a 106 m corridor with one level board wall down its right side. The Cut (13, 14) is the same with fences on both sides. Every alley ends in fog, with nothing to walk toward. From above (00), every fence, garage and lot line is square.
- **Too neat:** the Tanner row (21, 25) is ten two-storey front-gable doubles of the same height, in step, each with its front walk. The fronts are clean: empty porches, fresh pickets (22), crisp concrete walks. The pad behind the Mill Street shops (12) is spotless.
- **Boxy:** the widow's clipped hedge in 32 reads as stacked faceted blocks, one of them brown.
- **Flat:** there are dips and puddles in the alleys (14), but no visible fall across any yard, and the lawn texture in 30 is one sheet.

Shown before and after, Jov would very likely say this is much better. I still expect Jov to stop at 16, 21 and 32 and say "too straight, too neat".

## 4. Defects, most serious first

| # | Defect | Where | What to change | Blocks roll-out? |
| --- | --- | --- | --- | --- |
| 1 | **The house row repeats.** All 18 houses except the alley house are two storeys and 5.7–6.3 m tall, with yaw within 1.6° of square in the data. In the shots they are front-gable, and all but one have the same walk to the pavement. Down Tanner it reads as one house ten times. | 21, 25, 00 (south row), 20 | This is data, not the walls. Mix in 1½-storey and single-storey cottages and one taller three-bay house. Push one house hard to the pavement and set one well back. Give some lots a side drive in place of a front walk, and leave one lot a side yard or a vacant one. Turn one house side-on with its door down a side path. | **Blocks.** Every residential street copies it. |
| 2 | **The alleys are ruled corridors.** They are dead straight, which L3 earns. But one level fence runs the full length, the views close on nothing, and the grass down the middle is spaced ovals. | 16 (right fence), 13, 14, 15; 10 and 11 end in fog | Break every fence run along an alley: garage doors and gable ends, gates standing open, a section of different fence, a gap, a lean-to built against it, a step in height. Close each alley on something: a garage built across the far end, a pole with a transformer, a tree leaning over. Make the centre strip continuous and ragged (as already in 16), with weeds coming in from the fence feet. | **Blocks.** |
| 3 | **The clipped hedge is still blocks.** `Hedge()` makes 5-sided prisms. Clipped ones (upkeep > 0.7) are near-uniform, so they read as faceted boxes, one brown. | 32 (lot 309) | Even a clipped hedge should have a soft, merged top and side with uneven bulges. Use more, smaller, overlapping clumps, or one continuous lumpy mass. Keep brown as patches, not whole clumps. | **Blocks** (cheap). |
| 4 | **The households are a template.** The same four types repeat in one block. The things that would make a yard one person's are not seen at eye level. | Data for lots 305–331. No eye-level shot shows the camper (318), the coop (314), the hutches (313) or the dish (311). | Write each household as one person, at most two of a kind per block, each with something visible from the alley or the street. Add one or two eye-level shots that prove it. | **Blocks.** Specific must be 4 on a gold example. |
| 5 | **Seen over a fence, nothing.** Board fences are 1.8 m, so the player's camera sees only fence (31). The one open yard (30) reads as lawn. | 31, 30 | Lower or gap some back fences, let things show over them (a camper roof, a wash line, a ladder), and re-aim 31 at a yard you can actually see into. | Fix during roll-out. |
| 6 | **The garages on the east side of The Cut still turn their doors away.** On lots 330 and 331 (yaw 180) the fix was a window in the gable end. The Cut is still lined by a side wall. | 13 (left) | Turn the garages to face The Cut, as the data's `door: alley` says, or change the data. | Fix during roll-out. |
| 7 | **The ruin on lot 321 reads as a gravel yard** with a low block wall, not the remains of a three-storey furniture store. | 10 (left), 02 | Build a full-height party wall with floor lines and a ghost stair, and run the hoarding across the frontage. | Fix during roll-out. |
| 8 | **Trees branch in perfect forks**, and scrub stands as straight sticks. | 15 (right), 31, 11 | Uneven fork angles, a broken limb, a lean. | Fix during roll-out (early: it is town-wide). |
| 9 | **The backs and fronts are clean.** The concrete pad behind the Mill Street shops is spotless, with no stains, drums, meters or stairs. The porches on Tanner are empty. | 12, 20, 22 | Add service clutter for each shop's use and porch things for each household. The walls stay with the other thread. | Fix during roll-out. |
| 10 | **Not measured or re-run.** The triangle cost has no budget. SimCli was not run on the final commit. | `pilot.txt`, `simcli.txt` | Set a per-block budget and measure fences, trees and props separately. Re-run SimCli on 27af403. | **Blocks** (process, cheap). |
| 11 | **A roof looks doubled on The Cut.** A dark eave-height roof sits under a sagging ridge with a chimney: the alley house on lot 317, or a wing drawn onto it. | 13 (right) | Pass to the house thread: check whether a wing of building 0 is drawn on building 1, or whether the sag clips. | Out of scope. Report it to the house thread. |

The change I was told about: **the pad under the car on lot 312 is fixed, and the data supports it.** Commit 27af403 builds the pad from where the car was moved to (`it["moved"]`), buffers it 0.4 m and clips it 0.6 m inside the lot. In the lots file the pickup stands at (-75.13, -90.91), 2.0 × 5.4 m. Under it is a `ruts` pad over x -76.74..-73.55, z -94.1..-87.73, which covers the car. It is ruts, not gravel, because the lot's upkeep is 0.25. Its west edge is 0.76 m inside the line at x -77.5, where lot 313's chain link runs.

**BEST THING:** the yard clutter, where the household explains it. Lot 312's pickup, ladders and truck parts on ruts. The tyres, tarp and slide behind rusting chain link in 04. The lumber against the brick garage under a wash line in 17. And the Mill Street gaps that carry their date in the ground (03, 00).

**COMPARED WITH GOLD:** there is no gold yet. It is far better than the before shots in every frame. It is still worse than peg 04 for density and trees, and worse than peg 08 for variety along the house row and life on the porches.

## 5. The blocking defects from the last round (A and B)

| Earlier defect | Now | Evidence |
| --- | --- | --- |
| A1: Alleys too straight and too even (road-paint weed strip, new black asphalt with rectangle patches) | **Partly fixed** | The asphalt is now grey, worn and crumbled into gravel at the edges, with irregular patches (10). Water Alley's centre strip is continuous and ragged (16). The Cut and the east end of Water Alley still show spaced ovals down the middle (13, 14, 15). 11 has a hard hexagon patch. The lines are still single 106 m segments, and no view closes. |
| A2: Fences new, clean, repeated; black slots; box hedges | **Partly fixed** | The black slots are gone, and the boards step and lean (14 left, 15 left). Chain link is dull or rusty and sags (10, 12, 15). But it is still 51 of 81 runs with a large mesh (17). Along alleys the boards still read as one level wall (16, 31). The hedges are still blocky (32). |
| A3: Yard ground one even carpet | **Largely fixed** | Paths are worn from back doors to garages and lines, with dirt at the steps and ruts or gravel under cars (00, 04, the pad on lot 312). At eye level, 30 still reads mostly as one lawn, and no fall across the yards is visible. |
| A9: Process evidence missing (SimCli, console, lot widths) | **Fixed, with one caveat** | `simcli.txt` (422/0), `console.txt` and `mill-street-lots.md` are all present. SimCli was run on 650c2db, not the final commit. |
| B1: Missing boards as opaque black strips | **Fixed** | 14 and 15 show stepped and missing boards, with no black slots. |
| B2: Fences too neat and straight; chain link bright and oversized | **Partly fixed** | Posts are nudged off the line by up to ±0.38 m (`LotFences.Nudge`), heights now range from 0.85 to 1.8 m, and the chain link has weathered. In the data all runs are still axis-aligned, the mesh is still large (17), and the fence in 16 and 31 is still level and unbroken. |
| B3: Hedges as stepped boxes | **Not fixed in effect** | The code now builds clumps with bare whips, but the clipped hedge in 32 still reads as faceted blocks. |
| B4: Yard ground flat and uniform (no paths, mud, leaves, cross-fall) | **Partly fixed** | Paths, dirt, ruts and alley puddles (14) are there. No cross-fall and no leaf drifts are visible. |
| B5: Bare lawn over 10 m in lived-in yards | **Fixed** | The largest is now 6.5 m (`open_m` in the lots file). |
| B6: Alley surfaces generated (rectangle patches, dashed centre strip) | **Partly fixed** | Same evidence as A1: 10 and 16 are better, but 11 and 13–15 are not. |
| B7 and A's other items (not blocking then): the garages on The Cut, the ruin on lot 321, tree forks, repeated households | **Not fixed** | Covered as defects 4, 6, 7 and 8 above. |

**Summary of the change:** of the ten blocking items, 3 are fixed, 1 largely fixed, 5 partly fixed and 1 not fixed. The surface fixes worked. What still fails is structural: how the block repeats and lines up at eye level. That is why I send it back to the lead rather than for another polish.
