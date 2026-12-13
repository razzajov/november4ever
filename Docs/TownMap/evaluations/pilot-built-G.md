# Pilot block, built: evaluation G (eighth build)

JOB: town map / pilot block, built in Unity: the Annex block, south of Mill Street, from Garrow Street to Court Street (x -98..-4.5, z -114..-7.5).
EVALUATOR: G, working alone. I scored every row from the evidence before reading any earlier evaluation. After scoring I read E and F only, to check which of their faults are fixed (section 6). I did not read H.
DATE: 2026-12-13
BUILD: commit a0c7978 (runtime and lots as at 36e5ca6; a0c7978 adds the shots and checks).

EVIDENCE:
- All 33 after shots in `Docs/TownMap/pilot/after/`, from the worker's fixed cameras in overcast fog, and `after/pilot.txt`. Before shots 00 and 20 looked at for comparison. Cameras were frozen after the seventh build, except 37, 38 and 40, which were moved off parked cars.
- `verify.txt`, `warnings.txt`, `console.txt`, `simcli.txt`, `triangles.txt`, `van_04.txt`, `mill-street-lots.md`.
- The data: `harlan_mills_lots.json` (26 lots, 105 fence runs, 85 trees, 3 alleys), `lots_by_hand.json` (18 households plus lot 321) and the lot records in `Docs/Town/harlan_mills.json`. I counted yard things, fence lengths, terrace lifts and the loss stories myself.
- Pegs 04 (Johnsonburg blocks and alleys) and 08 (Westernport street in snow).

I took no shots of my own, ran no Unity build and saw no video. All judgement is on the worker's stills.

VERDICT: **FAIL. Return to the lead.** The rubric average is 3.67, under the pass line of 4. Has a reason, filled and serves the game each reach 4, and nothing is below 3, so the job fails on the average alone. The extra EVALUATION.md scores also fail it: lived in is 3 (4 required). This build finally puts several households on screen (the barber on Garrow, Rose Galati's Madonna and ALTERATIONS board, the roofer's sign and ladder, the hutches), which is the most important change since the households were written. What still fails is the street face: the new terraces are pale, crisp, unweathered concrete with hard box steps and some broken geometry, the foundation shrubs are one faceted model in pairs at nearly every door, and the alleys and the ruin are close to what failed last time.

---

## 1. Hard checks that can be judged on a built block

| Check | Result | Evidence |
| --- | --- | --- |
| Every square metre is a lot, a street or a named open space | **PASS** | 26 lot outlines and 3 alley strips, unchanged; the only other ground is the named `annex_car_park`. 00 shows no unowned ground. |
| No bare ground more than 10 m across, outside named open spaces | **PASS** | `open_m` is at most 6.5 m (lot 316). At eye level 30 still reads as one open lawn with a bed in it, but under 10 m. |
| Every bend, jog, dead end and gap tagged with its layer | **PARTIAL** | Each gap has a year and cause in `harlan_mills.json`. But lot 321 now has two stories. The plan says "a furniture store, three floors; the roof came in under snow in February 2001" (`event: snow_roof`, `lost_year: 2001`), and `mill-street-lots.md` calls it "the 2001 ruin". The lots file and `lots_by_hand.json` say "Kostecki's Hardware burned in March 1998". 1998 is already the year of Brody's Shoes on lot 323, from a different cause. The block's main loss must have one story. |
| Trees and ground surfaces drawn as layers | **PASS** | 85 trees: 36 ailanthus, 21 mulberry, 9 sumac, 6 box elder (neglect), plus 9 silver maples, 2 pears, a maple and a sour cherry planted by households. Ground layered per lot, and a terrace layer on 15 house lots. |
| Before and after at one scale, plus a close-up | **PASS** | 22 matched camera pairs; 26 to 28 and 33 to 40 are new cameras that show new things. |
| Anchors unmoved and reachable; walk times | **PASS** | `verify.txt`: 196 anchors, RESULT: PASS. All three alleys PathComplete (117, 137 and 159 m from the diner door; `after/pilot.txt`). |
| Compiles, no console errors | **PASS** | `console.txt`: 0 "error CS" in both logs. The only error line is Unity licensing failing to refresh its token; both runs exited 0. `warnings.txt`: no "Town:" lines. |
| Simulation tests pass | **PASS** | `simcli.txt`: 422 passed, 0 failed, on 36e5ca6, the checkout that was shot (a0c7978 adds only evidence). |
| Mill Street lot widths agreed with the shop-front thread | **PARTIAL** | `mill-street-lots.md` agrees with PR 34's numbers, but it is still the worker's own table, not a line from that thread. |
| (EVALUATION gate 1) Dead-straight lines | **PARTIAL** | Fixed in the data: the longest board or chain-link run is now 13.2 m (lot 331). The lot 309 hedge is one 27.2 m run. At eye level 16 (right) still reads as one level grey board wall down Water Alley into the fog, because the owner lengths are all the same height and plane. Kerbs and alleys are straight by L3, which is earned. Every terrace wall runs dead level along the lot front (20, 21, 27). |
| (EVALUATION gate 1) Repetition | **FAIL (borderline)** | Yard recipe fixed: garages on 8 of 18 house lots (was 14), wash lines on 6 of 18 (was 11). New repetition at the front: one faceted shrub model, in pairs, at 9 houses (33, 34, 35, 37, 40 show it at nearly every door), and the same red cooler on three porches (lots 310, 311, 318; seen in 27, 36, 37). The hedge on 309 is still one clump shape repeated (32). |
| Triangle budget | **FLAG** | `triangles.txt`: the block is 311,891 triangles at LOD0, 39% of it parked cars (one car_1 is about 7,000 triangles, more than a local's 3k to 8k). It is now measured and broken down, which is new and good, but no budget is set. |

## 2. Rubric (playbook part 9)

| Dimension | Score | Evidence |
| --- | --- | --- |
| Has a reason | 4 | Now visible at eye level, not only in the data: the barber pole and "HAIRCUTS $5 WALK IN" board at Joe Pavlik's (33, lot 317), the Madonna shell and ALTERATIONS board at Rose Galati's (40, lot 316), "CALL GARY" and the ladder at Gary Fetsko's (36, lot 312), the hutches along Marge Kovac's fence (38, lot 313), the satellite dish on the chicken-plant men's porch roof (36, lot 311), FOR RENT UPSTAIRS at the landlord's double (21, 34). The terraces follow the fall (lifts 0.3 to 0.75 m). It loses the fifth point on the two stories for the 321 ruin and on the shrub pairs and red coolers that come from a rule, not a person. |
| True to the pegs | 3 | The Tanner and Garrow fronts now have peg 08's street section: low wall at the sidewalk, steps, yard, porch, and even its yard Madonna (40). But peg 08's walls are stained, its shrubs are loose and dark, and its sidewalk is broken and dirty. Here the walls and steps are pale clean blocks with crisp edges (35, 36, 37), the shrubs are faceted crystals (37, 40), and the sidewalks are even slabs with the same pentagon stains (20, 27, 40). Chain link is still oversized and bright (13, 15, 38). A plausible town, still a game version of it. |
| Learnable | 4 | 03 reads in one look: shops and the Annex with its car park, Annex Alley, side houses split by The Cut, Water Alley, the Tanner row. 11 closes on the yellow house. The Cut (13, 14) and Water Alley (15, 16) still look alike at eye level. |
| Filled | 4 | In 00 every piece of ground is someone's and used differently: the Camaro on blocks (310), the ruts and truck (312), the garden and cold frame (330), the gravel gap lots on Mill Street. The middle yards are still strips with things along the edges, and 30 still looks down one open lawn. |
| Distinct districts | 4 | The Mill Street backs (brick, flat roofs, roof huts, gravel, car parks; 03, 12, 24) read plainly apart from the terraced, porched frame houses (20, 33, 34). One block cannot show more. |
| Edges (the block's four faces) | 3 | Tanner (20, 27) and now Garrow (33, 37, 40) are clearly fronts, with porches and signs. Court (23, 28) is still mostly a block wall and a board fence beside a house side, and Mill Street (24) is a row of brick fronts. Believable, but Garrow and Court differ only in what sits behind similar walls. |
| Shows its losses | 4 | The ruin on 321 is at eye level (26): a stepped brick wall with braces and a door, scrub ailanthus, a hoarding. FOR LEASE and FOR RENT signs (24, 21, 34, 39) and the empty double on Court (39, lot 329) add to the Mill Street teeth seen in 03 and at the left of 24. Not a 5: the ruin's ground is mown lawn with small green cone-shaped rubble pieces and a red crate (26), the hoarding is new boards, and lot 329's "grass knee-high" and shut-off notice do not show (39: the same short grass as its neighbours). |
| Works at eye level | 3 | The fronts are now worth walking past, and the household shots (33, 36, 38, 40) are the best street frames of this pilot. But the terrace walls are crisp boxes, and on lot 329 (39) the wall faces tear: a diagonal gap, a misaligned panel and grass texture showing through. Wall caps and walk slabs float at the joins in 27 (front right). Annex Alley's new cracks are black zigzag decals that read as drawn on (10, bottom). 31 is still a frame of fence. 30 is still a level lawn. 32 is still a row of hedge boulders. 16 is still a level wall into fog. |
| Serves the game | 4 | The block now gives the player people to seek out from the street: a five-dollar haircut on Garrow (33), alterations next door (40), a roofer to call (36), firewood for sale (34), rabbits a boy keeps (38). Garrow Street becomes a place where you would stop and talk, and the porches that face it watch the open route south while The Cut and Water Alley stay out of their sight. No local from the cast lives here or passes in any frame, and the radio (35) and antlers (37) still do not read, so not a 5. |

**Average: 33 / 9 = 3.67. FAIL.** Nothing is below 3, and has a reason, filled and serves the game are each 4, but the average is under 4.

### EVALUATION.md dimensions

These are required for a pilot with a story line (specific and lived in must each be 4 or more).

| Dimension | Score | Why |
| --- | --- | --- |
| True to the pegs | 3 | As above: peg 08's street section, without its wear, shrubs or broken sidewalk. |
| Lived in | 3 | **Fails the job on its own.** The backs keep wear where use puts it (ruts with a grass crown in 13 to 16, worn paths and dirt at back doors in 00, lumber against the garage in 17). The fronts do not: walls, caps, steps and sidewalk slabs are unstained and unbroken on almost every lot (20, 27, 35, 36, 37). Only 40 has stained walls. Lot 307 at upkeep 0.07 and lot 329, empty since August, look as kept as Helen Dudash's at 0.82. |
| Irregular | 3 | Varied, but in an obvious pattern: a shrub pair at each door, a level wall along each lot front with a box step cut in it, houses square to the street, equal-height owner lengths of board fence in a row (16). |
| Specific | 4 | Fixed since the last build. From the sidewalk I can now say who lives at 317 (a man who cuts hair), 316 (a woman who takes in alterations and is devout), 312 (a roofer working cash) and 313 (a boy with rabbits). Not a 5 because the radio (35), the antlers (37, two faint outlines on the porch roof), the firewood sign (34, red on red, unreadable) and the trucker's boots (328, the only house lot with no things) still say nothing. |
| Reads in play | 3 | Fine in the fog and light at walking pace. The fronts hold up; the alleys are long corridors into fog. You would slow down at 33 and 40, not elsewhere. |
| Of the era | 3 | Low poly, flat light, desaturated, which is right. Out of place: faceted crystal shrubs (37, 40), the drawn zigzag cracks (10), and 7,000-triangle kit cars beside low-poly houses. |
| Serves the game | 4 | As above. |

### The playbook's three questions

1. **"Point at any bend, gap or block. Why is it like that?"** For every lot, gap and front yard, yes: each traces to a household or a dated loss, and now most can be seen. Two honest answers are still "that is what the generator does": the shrub pair at every door and the level wall along every front. Lot 321's answer depends on which file you read.
2. **"Close the map. Draw the town."** For this block, yes: Mill Street shops and the Annex with its car park, Annex Alley, the side houses on Garrow and Court split by The Cut, Water Alley, the Tanner Street row.
3. **"Two locals who know each other."** Tyler's flat is at (-86, +6.5) north of Mill Street; Elena's is at (84, -6.5) on the south side, near the library. Tyler going south to the school (-51, -235) can walk openly down Garrow Street, past Joe Pavlik's porch, where men wait for haircuts and see who goes by, and past Rose Galati's window. Or he can go through gap lot 327, along Annex Alley, down The Cut and out along Water Alley, seen only from the backs of the Mill Street shops and the Annex car park. Elena, walking west from her flat to the Annex or the diner, stays on Mill Street. They could meet at the Annex car park, where Annex Alley meets Mill Street, and Tyler could avoid her by taking The Cut. The barber's porch is the witness on the public route. That answer is there.

## 3. The extra pilot question

> "Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"

**Yes, I expect so, mainly for "too neat" and "boxy" on the street fronts.** It would be rejected less firmly than earlier builds. Shown 33 or 40, Jov may well say the street has people in it now. Shown 35, 36, 37 or 39, Jov would stop at the concrete.

- **Too neat:** the terrace walls, caps and steps are new pale concrete or clean block with crisp arrises (35, 36, 37). The sidewalk is even slabs with the same small pentagon stains and leaf decals repeated (20, 27, 40). Vacant and low-upkeep lots look as kept as the best-kept ones (39, 34).
- **Boxy:** steps are stacked rectangular blocks cut into the wall (21, 35, 36). Foundation shrubs are faceted crystals (37, 40). The hedge at 309 is a row of boulders (32). The ruin's rubble is small cones and a crate (26).
- **Too straight:** each front wall runs dead level along the lot line with no lean, bulge or step down along the street (21, 27). The board fence along Water Alley still reads as one level wall (16). The alleys close on fog (10, 13, 15, 16).
- **Flat:** answered at the front, where the yards stand 0.3 to 0.75 m above the sidewalk. The back yards still read as one level sheet (30, 01), and no fence steps down toward an alley.

## 4. Faults to fix, most serious first

| # | Fault | Where | What to change | Blocks roll-out? |
| --- | --- | --- | --- | --- |
| 1 | **The fronts are new concrete and some of it is broken geometry.** Pale, crisp walls, caps and box steps; even, clean sidewalk slabs; vacant and low-upkeep lots as tidy as the rest. Wall faces tear on lot 329 (a diagonal gap, a misaligned panel, grass texture through the wall), and caps and walk slabs float at the joins on Tanner. | 35, 36, 37 (clean walls); 39 (lot 329, torn wall); 27 (front right, floating slabs); 20, 27, 40 (sidewalk) | Fix the terrace mesh joins first (wall ends meeting step cuts and side walls). Then stain, moss and chip the walls and caps by upkeep (as already done on 40), lean or crack a section on lots under 0.3, heave and patch some sidewalk slabs with grass in the joints, and make `broken` and `worn` walks read as such. | **Blocks.** It is the first view of every residential block, and the torn wall is a visible bug. |
| 2 | **One faceted shrub model in pairs at nearly every door, and the same red cooler on three porches.** | 33, 34, 35, 37, 40 (shrubs); 27, 36, 37 (cooler; lots 310, 311, 318); 32 (hedge boulders, lot 309) | Give shrubs several loose, darker, irregular shapes, plant them by household (none at the renters' or the vacant double, an overgrown yew at Helen Dudash's), and break the pair symmetry. Vary the cooler or give each porch its own thing. Rebuild the 309 hedge as smaller, mixed clumps with bare stems and a gap. | **Blocks** (cheap; every block would copy it). |
| 3 | **The ruin on lot 321 has two stories and the wrong ground.** The plan says a furniture store whose roof came in under snow in February 2001; the lots file and `lots_by_hand.json` say Kostecki's Hardware burned in March 1998. On screen it is a stepped wall on mown lawn with green cone rubble and a new board hoarding. | 26; `harlan_mills.json` lot_321 `was`; `lots_by_hand.json` lot_321 `household`; `mill-street-lots.md` | Pick one story and write it in all three files. Then give the lot the store's floor: cracked slab with weeds, a basement edge, a scar and flashing line on the neighbour's wall, a real rubble heap of brick and joists, and a grey, tagged hoarding with a gap. If it burned, char the wall top. | **Blocks.** It is the block's main loss and a story-line contradiction. |
| 4 | **The alleys still look generated.** Annex Alley's new cracks are black zigzag decals that read as drawn on, and its patches are still dark blots. Chain link is still a large pale diamond mesh. The board fence on Water Alley reads as one level wall. Every alley view ends in fog. | 10, 11 (Annex Alley); 13, 15, 17, 38 (chain link); 16 right (lot 315 fence) | Replace the zigzag decals with thin, branching, low-contrast cracks and patches laid along the wheel tracks. Halve the mesh scale and darken it by upkeep. Vary owner lengths of board fence in height, lean and colour, with a gate and a step. Close each alley on something near: a garage across the end, a leaning tree, a pole with a transformer. | **Blocks.** Asked for in every round. |
| 5 | **Some households still do not read, and two cameras still show nothing.** The radio (35, lot 308), the antlers (37, lot 318), the firewood sign (34, lot 306, red lettering too small to read), the camper and coop (no shot), lot 329's knee-high grass and shut-off notice (39), and lot 328, which has no things at all. 31 is still a frame of fence; 30 is still an open, level lawn. | 34, 35, 37, 39; 30, 31; data for 306, 308, 318, 328, 329 | Make the telling thing big enough to read at 10 to 15 m: a radio on the rail with a cord into the window, antlers on the gable over the door, a FIREWOOD $60 board in dark paint on white. Give 329 long grass and a notice on the door. Give 328 his boots and a truck-cab-shaped absence (an oil stain on an empty pad). Re-aim 31 or let something show over the fence; let 30's yard drop toward the alley. | **Blocks.** Specific is only just 4 and serves the game depends on it. |
| 6 | **Faults from earlier rounds still standing.** The garage on The Cut still shows a blank wall with one window (13 left). The roof on The Cut still looks doubled (13 right). Trees still fork evenly (15 right, 26). | 13, 15, 26 | Turn the garage door to The Cut or correct `door_side`. Pass the doubled roof to the house thread. Vary fork angles, break a limb, lean a trunk. | Fix during roll-out. |
| 7 | **Process.** No triangle budget, with parked kit cars at about 7,000 triangles each making 39% of the block. The Mill Street agreement is still self-reported. | `triangles.txt`, `mill-street-lots.md` | Set a per-block budget (for example 200k at LOD0) and meet it with a lower-poly car model or an LOD at 20 m. Get one line from the shop-front thread. | **Blocks** (cheap). |

**Outside this job:** the blank white plates on posts (33, 34, 37, 39) come from PropBuilder `sign_post` in the street-furniture thread, and the hard rectangular dark patches on the roadway at the corner (25) come from the street code. Both should be reported to their threads. The cars in 12 that seem to touch are 0.9 m apart in the data (lot 325); not a fault.

**BEST THING:** shots 33 and 40, Garrow Street: Joe Pavlik's barber pole and "HAIRCUTS $5 WALK IN" board, and next door Rose Galati's Madonna shell and ALTERATIONS board. This is the first time a household written in `lots_by_hand.json` reads from the sidewalk as one person, and it is exactly what the gold example should teach. The stained walls in 40 show how every other front wall should look. Keep too the cinder alleys with ruts and a ragged grass crown (14, 15, 16), and the backs in 04 and 17.

**COMPARED WITH GOLD:** there is no gold yet. Far better than the before shots in every frame. Against peg 08, it has the right street section and now one of its details (the yard Madonna), but not its wear, its dark loose shrubs or its broken sidewalk. Against peg 04, it is still thinner in big trees.

## 5. What would raise each score below 4

- **True to the pegs (3 to 4):** faults 1 and 2: stained, chipped walls and caps by upkeep, broken and patched sidewalk, loose dark foundation planting, finer and darker chain link. Then lay 21 beside peg 08.
- **Edges (3 to 4):** give Court Street its own face, different from Garrow: for example the landlord's side of the block, with the vacant double (329) gone to seed, a gravel parking strip, a side porch with a satellite dish and a sagging fence, against Garrow's kept porches and signs. Show it in 23 and 28.
- **Works at eye level (3 to 4):** faults 1, 4 and 5: fix the torn terrace geometry, close the alley views on near things, re-aim 31, and let the back yards fall toward the alleys so 30 is no longer a level lawn.
- **Lived in (3 to 4, EVALUATION.md):** fault 1, with wear set by upkeep so lots 307 and 329 look neglected and lot 309 looks kept.
- **Irregular (3 to 4, EVALUATION.md):** break the shrub pairs and the level front walls (faults 1 and 2), and the even fence run along Water Alley (fault 4).
- **Reads in play (3 to 4, EVALUATION.md):** fault 5, so that every porch on Tanner has something to slow down for, not only 33 and 40.
- **Of the era (3 to 4, EVALUATION.md):** replace the crystal shrubs and drawn crack decals; bring the cars down to the polygon level of the houses.

## 6. Were the faults in E and F fixed?

I read E and F only after scoring.

| Fault (E, F) | Now | Evidence |
| --- | --- | --- |
| E1 / F1: the households do not reach the screen | **Mostly fixed.** Barber pole and sign (317), Madonna and ALTERATIONS (316), CALL GARY and ladder (312), hutches (313), dish (311) and FOR RENT (307, 329) all read. Radio (308), antlers (318) and the firewood lettering (306) still do not; camper and coop are in no shot. | 33, 36, 38, 40 (fixed); 34, 35, 37 (not) |
| E3 / F2: the fronts are new concrete; clean slabs and caps | **Not fixed, except on lot 316.** 40's walls are stained. Elsewhere walls, caps, steps and sidewalk are clean, and lot 329's wall now has torn geometry. | 40 (fixed); 35, 36, 37, 39 (not) |
| F3: the front yards repeat a recipe (sapling, blue box, roof square) | **Partly fixed.** The saplings are gone from most front yards. A new recipe has replaced them: a faceted shrub pair at each door and the red cooler on three porches. Blue boxes remain on some porches (34, 36). | 20, 33 to 37 |
| E4: terraces do not follow the ground | **Fixed at the front.** Lifts are now 0.3 to 0.75 m with two or three steps; back yards still level. | 21, 33, 39 (fixed); 30 (not) |
| E7 / F4: the ruin is a stage flat | **Not fixed.** Braces and small cone rubble added; still a lone wall on mown lawn behind a new hoarding. Its story now contradicts the plan. | 26 |
| E2 / F5: 42 to 45 m level fence runs | **Fixed in the data, not on screen.** No board or chain-link run is over 13.2 m, but 16 still reads as one level wall. | data; 16 right |
| E2 / F6: Annex Alley octagon patches | **Partly fixed.** The octagons are gone; the new zigzag crack decals read as drawn on. | 10, 11 |
| E5: clipped hedge reads as blocks | **Not fixed.** Now green and brown boulders. | 32 |
| E6 / F9: garage and wash line in most yards | **Fixed.** 8 and 6 of 18 house lots. | 00, data |
| E8 / F7: 31 sees only fence; trunk through the fence | **Half fixed.** The trunk no longer comes through the top. The frame is still all fence. | 31 |
| E9 / F8: trees fork evenly; garage on The Cut blank; doubled roof | **Not fixed.** | 13, 15 |
| E11: cameras moved by the maker; 24 lost the gaps | **Fixed.** Cameras frozen since the seventh build except three moved off parked cars; 24 shows the gap lot at the left. | 24 |
| E11 / F10: no triangle budget; self-reported agreement | **Partly fixed.** The block is now measured by category (`triangles.txt`), but no budget is set and the agreement is still the worker's own. | `triangles.txt`, `mill-street-lots.md` |

**Summary:** the biggest fault of the last two rounds, the households that existed only in the data, is largely fixed, and that change moved has a reason and serves the game to 4 and specific to 4. What remains is the surface of the street front (clean, boxy, a shrub recipe, a torn wall), the ruin, and the alleys. These are a matter of weathering, modelling and fixing what is already placed, not of a new approach. Note that EVALUATION.md sends a pilot that has failed twice back to the lead for a different approach; this pilot has now failed more than twice, so the lead should decide whether this goes back for a targeted pass on faults 1 to 5 or is escalated.
