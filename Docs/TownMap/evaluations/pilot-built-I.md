# Pilot block, built: evaluation I

JOB: town map / pilot block, built in Unity, eleventh build: the Annex block, south of Mill Street, from Garrow Street to Court Street (x -98..-4.5, z -114..-7.5).
EVALUATOR: I, working alone. I scored every rubric row from the photographs and data before reading any earlier evaluation. I then read G and H (the eighth build) only for section 5. I did not read J.
DATE: 2026-12-13

EVIDENCE:
- All 33 after shots in `Docs/TownMap/pilot/after/` (00 to 04, 10 to 17, 20 to 28, 30 to 40), each looked at in full, plus `pilot.txt`.
- Before shots 00 and 20 from the same cameras, for comparison.
- `verify.txt`, `warnings.txt`, `console.txt`, `simcli.txt`, `triangles.txt`, `van_04.txt`, `mill-street-lots.md`.
- `harlan_mills_lots.json` (26 lots, 108 fence runs, 82 trees, 3 alleys), `lots_by_hand.json` (19 lots written by hand), the lot_321 entry in `Docs/Town/harlan_mills.json`.
- Code read where a shot needed explaining: the roof sag in `HouseBuilder.cs` (lines 56 to 67), alley cracks and weeds in `TownGenerator.Lots.cs`.
- Pegs 04 (Johnsonburg blocks and alleys) and 08 (Westernport street in snow).

I took no shots of my own, ran no Unity build and saw no video. All judgement is on the fixed-camera stills. I measured lot coverage, fence run lengths, tree clearance from fences and yard-thing counts myself from the lots file.

Known and outside this job, noted but not scored against the map: the blank white street-name plates (33, 34, 37, 39), no people or traffic in any frame, fog density, and the hard dark rectangles on the roadway (25), which come from the street code.

VERDICT: **FAIL. Return, to the lead.** The playbook average is 3.67, under the pass line of 4. Nothing is below 3, and has a reason, filled and serves the game are each 4, so it fails on the average. The EVALUATION.md scores fail it too: lived in is 3 where a job with a story line needs 4, and that average is 3.29. The households are now real and several can be read from the sidewalk, which is the best thing in the pilot. What fails is the surface: clean pale terraces and sidewalks, one faceted shrub model, cone-shaped weed tufts, roofs that ripple, a torn terrace wall, and alleys that are still the same ruled picture four times. This pilot has failed many more than two times, so by EVALUATION.md it is the lead's decision, not another polish.

---

## 1. Hard checks that can be judged on a built block

| Check | Result | Evidence |
| --- | --- | --- |
| Every square metre is a lot, a street or a named open space | **PASS** | Sampled every 0.5 m. The 26 lots and 3 alleys cover the block except 150 m² at x -51.75..-39.75, z -19.25..-7.75, which is the Annex car park, a named place (asphalt with three cars in 00 and 03). |
| No bare ground more than 10 m across, outside named open spaces | **PASS** | Largest `open_m` is 6.5 m (lot 316, Rose Galati). At eye level 30 still reads as one broad level lawn down to the far house. |
| Every bend, jog, dead end and gap tagged with its layer | **PASS** | lot_321 now tells one story in all three files: the furniture store whose roof came in under snow in February 2001 (`harlan_mills.json` `was`, `lots_by_hand.json`, `mill-street-lots.md`). 323 and 327 keep their own ground. |
| Trees and ground surfaces drawn as layers | **PASS** | 82 trees, following neglect (35 ailanthus, 21 mulberry, 9 sumac, 6 box elder) with a few planted (7 silver maple, 2 pear, a sour cherry). Ground per lot: lawn, rough grass, weeds, worn, dirt, ruts, beds, terraces. No tree trunk stands within 0.5 m of a fence line. |
| Before and after at one scale, plus a one-block close-up | **PASS** | Matched before and after pairs for the 22 original cameras; 00 is the close-up. Shots 26 to 28 and 33 to 40 have no before, which is fine because they are new views. |
| Anchors unmoved and reachable; walk times | **PASS** | `verify.txt`: 196 anchors reachable. `pilot.txt`: all three alleys PathComplete (117, 137, 159 m from the diner door). |
| Compiles, no console errors | **PASS** | `console.txt`: 0 C# compile errors; the only error line is Unity licensing failing to refresh its token. `warnings.txt`: no "Town:" warnings. |
| Simulation tests pass | **PASS** | `simcli.txt`: 422 passed, 0 failed, on the eleventh pilot checkout (aecc029), the one photographed. |
| Mill Street lot widths agreed with the shop-front thread | **PARTIAL** | `mill-street-lots.md` meets that thread's numbers, but it is still the worker's own table, not a line from the thread. |
| Dead-straight lines (EVALUATION gate 1) | **FAIL in spirit** | Fence runs are now owner lengths (longest board run 13.2 m; the lot 309 hedge is 27.2 m). But at eye level the owner lengths along Water Alley line up into one level wall (16, right), and each alley is still one straight 106 m line with fences parallel to it (13 to 16). |
| Repetition within sight (EVALUATION gate 1) | **FAIL** | Better in the yards: garages on 9 lots, wash lines on 7, woodpiles on 4. Worse on the fronts: 14 of 18 house lots have a terrace wall with notched steps; one faceted shrub model at the door on most of them (33, 34, 35, 37, 40); the pale block cladding with random light blocks on at least eight houses (25, 32, 34, 35, 37, 38, 40); the same straw cone weed tuft in every unmown yard (10, 11, 21, 27, 36, 39). |
| Triangle budget | **FLAG** | `triangles.txt`: the block is 297,402 at LOD0, down from 311,891 in the eighth build, but parked kit cars are still about 120k of it (about 7,000 each, more than the houses beside them). No per-block budget is set. |

## 2. Rubric (playbook part 9)

| Dimension | Score | Evidence |
| --- | --- | --- |
| Has a reason | 4 | Lots now say who holds them and why: the barber's sign and pole (33, lot 317), FOR RENT UPSTAIRS on the landlord's double (21, 34), the Madonna shell and ALTERATIONS board (40, lot 316), the antlers over Walt Hornick's door (37), the stepped party wall of the 2001 store (26). The terraces are caused by the fall toward Tanner Street. Not a 5 because the terrace wall, the shrub and the cladding are the generator's habit, not anyone's choice. |
| True to the pegs | 3 | Beside peg 08 the fronts now have the right parts: low walls at the sidewalk, steps up, porches with things on them, a Madonna. But the materials are new: pale even sidewalk slabs, crisp unweathered block and concrete walls (35, 39), crystal shrubs. Beside peg 04 the block has far less tree canopy and the Tanner row has near-equal footprints and setbacks (00, bottom row). |
| Learnable | 4 | 03 reads in one look: shops and car park, Annex Alley, side-facing houses split by The Cut, Water Alley, the Tanner row. At eye level, The Cut (13, 14) and Water Alley (15, 16) are still the same picture. |
| Filled | 4 | Against the hollow square in before/00, every piece of 00 is somebody's and in use, and the yards differ (hutches, coop, camper, car on blocks, vegetable garden). 30 still looks down an open level lawn. |
| Distinct districts | 4 | The Mill Street backs (brick, flat roofs, stair huts, gravel and concrete pads, 12) read plainly apart from the gabled company houses with porches and fenced yards (04, 17). As far as one block can show. |
| Edges | 3 | An inner block has no town edge. Its four street faces differ a little: Court Street has a brick wall along the sidewalk (23), Garrow has terraces and the barber (33), Tanner has porches (27). |
| Shows its losses | 4 | The block's main loss is now photographed at eye level (26): the stepped party wall with tie rods, a heap, an ailanthus, a hoarding. The gaps show from Mill Street (24, left; 03). The landlord's double and the empty double on Court carry FOR RENT boards (21, 39). Not a 5 because 329, "empty since August, grass knee-high", is mown, and the ruin stands on mown lawn with small cone-shaped heaps rather than a broken slab. |
| Works at eye level | 3 | The fronts now have porches with life left on them (27, 33, 36, 37, 40) and the backs still work (04, 17). But 31 is still a frame of board fence, 30 is still an open lawn, every alley view ends in the same ruled corridor, the Annex Alley cracks are black zigzag strokes drawn on the asphalt (10), and the weed tufts read as cut-off paper cones. |
| Serves the game | 4 | The barber's porch is a place where men wait and see who passes on Garrow Street (33). Gap lot 327, Annex Alley, The Cut and Water Alley give an unseen back way from Mill Street to Tanner Street, against the public way down Garrow past that porch. No cast local lives in the block, and nothing is lit or moving at the porches the data names (309's porch light, 306's wood stove). |

**Average: 33 / 9 = 3.67. FAIL by the pass line.** Nothing is below 3, and has a reason, filled and serves the game are each 4, but the average is under 4.

### EVALUATION.md dimensions

Required for a pilot with a story line (specific and lived in must each be 4 or more).

| Dimension | Score | Why |
| --- | --- | --- |
| True to the pegs | 3 | As above. |
| Lived in | 3 | **Fails the job on its own.** The backs have wear where use puts it (ruts with a grass crown, 13 to 16; dirt at the back steps, 00; lumber against the garage, 17). The fronts mostly do not: walls, caps, steps and sidewalk are clean on 21, 33, 35, 39. Only 40 and the tie walls of 27 and 36 are stained. Lot 307 (upkeep 0.07) and lot 329 (vacant) look nearly as kept as Stan Wozniak's (0.94). |
| Irregular | 3 | Varied but in an obvious pattern: a level terrace wall with a notched step on nearly every front, houses square to the street, the same shrub and the same weed cone, alleys parallel and straight. The roofs are irregular in the wrong way: the sag code (`HouseBuilder.cs`, 0.22 to 0.45 m with a wobble) makes ridges ripple like cloth (13 right, 14, 25, 30, 37, 38). |
| Specific | 4 | From the sidewalk I can name 317 (a man who cuts hair), 316 (a devout woman who takes in sewing), 307 (a half-empty rental), 318 (a hunter), 311 (several men, a big dish, a cooler), 306 (sells firewood). Not a 5: the firewood is a striped cube and its sign is too small to read (34), the radio is barely visible (35), and the hutches are two small cages beside an unexplained red box (38). |
| Reads in play | 3 | Holds up in the fog at walking pace. You would slow down at 33 and 40, perhaps 37, not elsewhere. |
| Of the era | 3 | Low poly, flat light, desaturated. Out of place: crystal shrubs, drawn zigzag cracks, cone tufts, and 7,000-triangle cars beside 2,000-triangle houses. |
| Serves the game | 4 | As above. |

**Average: 23 / 7 = 3.29.**

### The playbook's three questions

1. **"Point at any bend, gap or block. Why is it like that?"** For the lots, the gaps and the terraces, yes: each has an owner, a date or the slope behind it. For the ripple in every roof, the pair of crystal shrubs, the cone tufts and the identical notched steps, the honest answer is "that is what the generator does".
2. **"Close the map. Draw the town."** For this block, yes, from 03: Mill Street shops with two gaps and a car park, Annex Alley, two rows of side-facing houses split by The Cut, Water Alley, the Tanner Street row with terraces.
3. **"Two locals who know each other."** Tyler lives at the Garrow Street flats north of Mill Street (-86, 6.5) and works the diner fryer 25 m away; Elena lives at her flat on Mill Street (84, -6.5) and works at the library 40 m from it. Both walk Mill Street, so they meet in public outside the diner and the Annex. The block gives the back choice: going south toward the bodega at Garrow and Tanner (-92, -128), Tyler can go down Garrow Street, past the barber's porch where the men waiting see him, or slip through gap lot 327, along Annex Alley, down The Cut and out along Water Alley, seen only over back fences. Someone avoiding him takes The Cut while he takes Garrow. That answer is there.

## 3. The extra pilot question

> "Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"

**Yes, I expect so, mainly for "too neat" and "boxy" on the street fronts, and "too straight" in the alleys.** "Flat" is now mostly answered: the terraces lift the yards 0.3 to 0.95 m above the sidewalk with steps (21, 25, 35, 39).

- **Too neat:** pale, even sidewalk slabs on every street (20, 22, 27, 39); clean block and concrete terrace walls (21, 35, 39); vacant and neglected lots as tidy as kept ones (39).
- **Boxy:** the terrace walls are long pale boxes with box steps cut in (21, 25, 35); the foundation shrubs are faceted hexagonal prisms (34, 37, 40); the clipped hedge at 309 is now flat green slabs (32); garages and sheds are plain boxes (17, 32).
- **Too straight:** each alley is one ruled line with parallel fences, and the views at 13, 14, 15 and 16 are interchangeable.
- **New and likely to be called out:** rippling roofs (14, 38), which read as a rendering fault, not as age.

## 4. Defects, most serious first

| # | Defect | Where | What to change | Blocks roll-out? |
| --- | --- | --- | --- | --- |
| 1 | **The fronts are clean and one recipe.** A terrace wall with notched steps on 14 of 18 house lots, mostly the same pale block or concrete; even, unstained sidewalk slabs; vacant 329 and neglected 307 as tidy as 314. | 21, 25, 33, 35, 39 (walls); 20, 22, 27, 39 (sidewalk); `terrace` in `build_lots.py` | Leave a third of lots with a grass or dirt bank to the sidewalk and no wall. Stain, moss and chip walls and caps by upkeep (as on 40), lean or crack a section under 0.3 upkeep, heave and patch some slabs with grass in the joints. Long grass and leaves on 329. | **Blocks.** First view of every residential block, and Jov's "too neat". |
| 2 | **The terrace wall on lot 329 is torn.** A diagonal tear down the wall face with grass texture showing through, a misaligned panel and a wall end cut at an angle. | 39 (right half), lot 329 | Fix the joins in the terrace mesh where the wall meets the step cuts and the side walls, and the UVs on the end faces. | **Blocks.** A visible bug that every terrace end would copy. Reported in both G and H. |
| 3 | **Roofs ripple.** The ridge sag of 0.22 to 0.45 m with a sine wobble makes ridges and eaves wave like cloth. | 13 (right), 14, 25, 30, 37, 38; `HouseBuilder.cs` line 56 | Cut sag to 0.03 to 0.12 m, drop the wobble on the ridge, and sag only between rafters on the oldest, lowest-upkeep houses. | **Blocks.** It would be on every house in town, and it reads as a fault. |
| 4 | **One shrub model, one weed model.** Faceted hexagonal shrubs at the door, often in pairs; straw-coloured cone tufts scattered across every unmown yard and alley edge; the 309 hedge as flat green slabs. | 33, 34, 35, 37, 40 (shrubs); 10, 11, 21, 27, 36, 39 (tufts); 32 (hedge) | Three or four loose, darker, irregular shrub shapes planted by household (none at renters, an overgrown yew at Helen Dudash's). Replace the cone tuft with crossed cards of bent grass at mixed heights. Make the hedge one lumpy mass with bare stems below and a gap. | **Blocks** (cheap, and copied everywhere). |
| 5 | **The alleys are the same ruled corridor.** Each is one straight line with parallel fences; Water Alley's owner lengths line up into one level wall; Annex Alley's cracks are black zigzag strokes; chain link is a large pale mesh. | 10, 11 (cracks); 13 to 16 (corridor); 16 right (fence); 15, 38 (mesh) | Thin, branching, low-contrast cracks. Let fences stand off the alley by different amounts, a garage hard on the edge, a turning widening, a puddle in a rut, one missing fence section in 16. Halve the mesh scale and darken it by upkeep. | **Blocks.** Asked for in every round. |
| 6 | **Some households still do not read.** Firewood as a striped cube with a sign too small to read; the radio hard to see; hutches as two small cages beside a red box with red spikes; 329's shut-off notice and knee-high grass absent. | 34 (306), 35 (308), 38 (313), 39 (329) | Split logs under a tarp; the sign in dark paint on white at 0.6 m lettering; a boombox on the rail with a cord into the window; a run of three wire-fronted hutches and remove or name the red box; long grass and a notice on 329's door. | **Blocks.** Specific is only just 4. |
| 7 | **Over the fence is still fence; the lawn is still open.** | 31; 30 (lot 316) | Lower a section or add a gate so the yard shows over the top, or re-aim 31. Let 316's lawn drop toward the alley with a bed or path across it. | Fix during roll-out. |
| 8 | **The ruin stands on lawn.** One free-standing wall on mown grass with small cone heaps. | 26 (lot 321) | Bond the wall to lot 322's side as a party wall, lay a broken slab with weeds, a flat-topped brick heap with joists, knee-high scrub. | Fix during roll-out, early. |
| 9 | **Repeated cladding.** Pale block cladding with random light blocks on at least eight houses. | 25, 32, 34, 35, 37, 38, 40 | Cut it to two houses per block; use insul-brick, asbestos shingle and plain siding for the rest. | Fix during roll-out (cheap). |
| 10 | **Old faults on The Cut.** The garage still shows a blank wall with a window to the alley; the house beyond looks doubled under its rippling roof. | 13 (left and right) | Turn the garage door to The Cut or correct `door_side`; recheck the roof after fault 3. | Fix during roll-out. |
| 11 | **Process.** Cars are 40% of the block's triangles; no per-block budget; the Mill Street agreement is self-reported. | `triangles.txt`, `mill-street-lots.md` | Set a budget (for example 200k at LOD0) and use a lower-poly car set or LOD at 20 m. Get one line from the shop-front thread. | **Blocks** (cheap). |

**Outside this job:** blank white street-name plates (33, 34, 37, 39), dark roadway rectangles (25), every view closing on fog, and no people or traffic. These belong to the street-furniture, street, look, resident and traffic threads.

**BEST THING:** the households written by hand in `lots_by_hand.json` and what they put on screen. 33 (HAIRCUTS $5 WALK IN, the pole, chairs on the porch) and 40 (the Madonna shell, the ALTERATIONS board, a rocker) are the first shots of this pilot that make you want to knock on a door. The method (a household sentence, then porch, walk, wall, things and what was removed) is what every later block should copy.

**COMPARED WITH GOLD:** there is no gold yet. Against the before shots it is far better in every view. Against peg 08 it now has the right parts (walls at the sidewalk, steps, porch things, a Madonna) but they are cleaner and harder-edged. Against peg 04 it has much less tree canopy.

## 5. Faults from evaluations G and H (eighth build): now

Read only after the scores above were fixed.

| Earlier fault | Now | Photograph or data |
| --- | --- | --- |
| G1 / H1. Fronts are new concrete and one recipe (wall on 16 of 18 lots, same block wall and notched steps). | **Partly fixed.** Wall now on 14 of 18; railroad-tie walls appear on 305 and 311 (27, 36) and brick on several. Walls and sidewalks are still clean and the notched step is still everywhere. | 21, 27, 35, 36, 39 |
| G1 / H8. Torn terrace wall on lot 329. | **Not fixed.** | 39 |
| G2 / H1. One faceted shrub model in pairs. | **Not fixed.** | 33, 34, 35, 37, 40 |
| G2 / H10. The same red cooler on three or four porches. | **Fixed.** In the data only lot 311 has a cooler. | 27, 36 |
| G2 / H9. The 309 hedge as faceted boulders. | **Changed, not fixed.** Now flat green slabs. | 32 |
| G3 / H7. Ruin has two stories and stands on lawn. | **Half fixed.** One story (2001 snow roof) in all three files. Still a free-standing wall on mown grass with cone heaps. | 26; `harlan_mills.json`, `lots_by_hand.json`, `mill-street-lots.md` |
| G4 / H5. Alleys look generated: zigzag cracks, pale large mesh, level board wall on Water Alley, ruled corridors. | **Not fixed.** Board runs are shorter in the data (13.2 m at most) but still read as one wall. | 10, 13 to 16, 38 |
| G5 / H4. Households that do not read: radio, antlers, firewood, hutches, dish, 329. | **Partly fixed.** Antlers now read over the door (37); the dish reads on the gable (36). Radio, firewood, hutches and 329 do not. | 34, 35, 36, 37, 38, 39 |
| G5 / H6. 31 is a frame of fence; 30 an open lawn. | **Not fixed.** | 30, 31 |
| G6 / H11. Garage blank to The Cut; doubled roof. | **Not fixed.** | 13 |
| H10. Pale block cladding on eight houses; equal Tanner footprints. | **Not fixed.** | 25, 32, 34, 35, 37, 38, 40; 00 |
| G7 / H12. No triangle budget; cars 39% of the block. | **Not fixed.** Block down 14k to 297k; cars still about 120k. | `triangles.txt` |
| H2, H3. Views close on fog; nothing alive. | Out of this job (look, residents, traffic threads). | |

Between the eighth and eleventh builds the changes are small: the cooler, the antlers, the ruin's story, some tie and brick walls, and a few thousand triangles. None of G's or H's blocking faults 1, 2, 4 or 5 is cleared, and the score is the same 3.67. A further polish of the same generator is unlikely to move it; the lead should decide whether the street-front surface (walls, shrubs, tufts, roofs) is fixed as one targeted job with its own pass bar, or the pilot is escalated.
