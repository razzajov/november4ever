# Pilot block, built: evaluation F (sixth build, lots written by hand)

JOB: town map / pilot block, built in Unity: the Annex block, south of Mill Street, from Garrow Street to Court Street (x -98..-4.5, z -114..-7.5).
EVALUATOR: F, working alone. I scored every rubric row from the photographs and the data before reading evaluations C and D. I did not read evaluation E.
DATE: 2026-12-13

EVIDENCE:
- All 25 after shots in `Docs/TownMap/pilot/after/` (commit 07703ca), from the worker's fixed cameras in overcast fog. I looked at each one, and enlarged the porches in 20, 21, 22 and 27 and the yards in 01.
- Before shots from the same cameras: 00, 13 and 20 (all 22 exist; there are no before shots of 26, 27 and 28 because those cameras are new).
- `after/pilot.txt`, `verify.txt`, `warnings.txt`, `console.txt`, `simcli.txt`, `van_04.txt`, `mill-street-lots.md`.
- The data: `harlan_mills_lots.json` (26 lots, 51 fence runs, 83 trees, 3 alleys) and `lots_by_hand.json` (18 households).
- The pegs: `04_johnsonburg-blocks-and-alleys` and `08_westernport-street-in-snow`.
- The git log from 106dd54 (lots written by hand) to 07703ca.

I took no shots of my own, ran no Unity build and saw no video. I measured bare ground myself from the lots file with a 0.5 m grid, counting each building at its true footprint (the data gives the front wall, not the centre), its wings, every yard thing, and tree trunks.

VERDICT: **FAIL. Return to the lead.** The rubric average is 3.67, under the pass line of 4, and serves the game is 3, under the required 4. It is clearly the best build of this pilot so far. The front yards now have ground, height and households, and the cinder alleys are right. What fails is what the player sees first and what the households were written for: the street faces are still clean and even, the porch things read as coloured boxes, and almost none of the 18 written lives can be read from the street or the alley.

---

## 1. Hard checks

| Check | Result | Evidence |
| --- | --- | --- |
| Every square metre is a lot, a street or a named open space | **PASS** | 26 lots and 3 alleys cover the block. The one piece outside a lot (x -52..-39.5, z -19.5..-7.5) is `annex_car_park`, a named place, the asphalt with three cars in 00 and 03. |
| No bare ground more than 10 m across, outside named open spaces | **PASS on the house lots, borderline behind the shops** | House lots: 9.0 m at most, across the line between the vacant lot 329 and lot 330. The worker's own per-lot `open_m` is at most 6.5 m. Mill Street: 11.0 m of empty gravel at (-87, -26), behind the shops on 322 and 324 and across the gap lot 323, with only one parked car on it. That is a lot with a use (parking), so I do not fail it, but it is the open patch in 00 top left and it would be bare at eye level. |
| Every gap tagged with its layer | **PASS** | 321 (2001), 323 (1998) and 327 (1979) each have a date and their own ground (`mill-street-lots.md`). 321 is now photographed (26). |
| Trees and ground surfaces drawn as layers | **PASS** | 83 trees, mostly weed species: 36 ailanthus, 23 mulberry, 9 sumac, 8 box elder, 6 planted. Ground per lot: rough grass, worn, weeds, ruts, gravel, pad, tile, beds. |
| Anchors unmoved and reachable | **PASS** | `verify.txt`: 196 anchors, RESULT: PASS. All three alleys PathComplete (117, 137 and 159 m from the diner door). |
| Compiles, no console errors | **PASS** | `console.txt`: 0 "error CS". The only error line is Unity licensing failing to refresh its token; the batch exited 0. |
| Simulation tests pass | **PASS** | `simcli.txt`: 422 passed, 0 failed, on 88e3b36. The three commits after that (465ad95, 8b0f2cd, 07703ca) change only shot cameras and documents, so the run stands for the build that was photographed. |
| Mill Street lot widths agreed with the shop-front thread | **PARTIAL** | `mill-street-lots.md` lays the widths against that thread's numbers and they agree. It is still the worker's own table, not a line from that thread. |
| Before and after at one scale | **PASS** | 22 matched camera pairs, plus three new cameras (26, 27, 28). |
| Dead-straight lines (EVALUATION gate 1) | **FAIL in spirit** | The alleys are single 106 m segments, which the company survey (L3) earns. The fences are not earned: five runs are still one straight line of 42 to 45 m (lot 315: 44.7 m broken board; 330: 44.0 m chain link; 331: 42.8 m board; 317: 42.3 m twice). Shot 16's right side is one level board wall to the fog. The new retaining walls on Tanner Street (20, 21, 27) add a third ruled line beside the kerb and the slab edge, the full block long. |
| Repetition within sight (EVALUATION gate 1) | **FAIL (borderline)** | Still 14 garages and 11 wash lines on 18 house lots. A thin bare sapling stands in nearly every Tanner Street front yard (20, 21, 27). The same small blue box (a meter or mailbox) sits beside every front door at the same height (20, 21, 27). Every roof is the same dark grey with the same dark square on it (00, 01, 02). The tree model still forks evenly (15, 31). |
| Triangle budget | **FLAG** | 4.87 M before, 5.31 M after: about +446k for one block, about 17k per lot. There is still no budget, and it must be set before the block is copied. |
| Life on the street | **NOT MEASURED** | No person, moving car, smoke or lit porch light in any of the 25 frames. Not counted by the worker. |

## 2. Rubric (playbook part 9)

| Dimension | Score | Evidence |
| --- | --- | --- |
| Has a reason | 4 | Almost every mark now traces to someone: Gary Fetsko's ladder on his porch (27) and his van beside the fence (04); the second door on the doubles (22); the stepped walls because the ground falls toward Tanner Street (20, 21); each Mill Street gap with its year. The things that are left without a reason are the generator's: a sapling in every front yard, a blue box by every door, a garage and a wash line on most lots. |
| True to the pegs | 3 | Beside peg 08 the Tanner Street row now has the right parts: a low wall at the sidewalk, steps up, porches, mixed heights (21, 27). But it is cleaner than any photo: even light slabs with no heave or stain, crisp grey wall caps, white rails, no foundation shrubs. Beside peg 04 the block has the right anatomy (00), but almost no canopy: 5 big trees against peg 04's yards full of mature trees. |
| Learnable | 4 | 03 reads in one look: Mill Street shops and the Annex, the car park, Annex Alley, the side-facing houses split by The Cut, Water Alley, the Tanner row. At eye level Annex Alley (asphalt, 10, 11) is now plainly unlike the cinder alleys (13 to 16), and 11 closes on the yellow house. The Cut and Water Alley still look alike (13 against 15). |
| Filled | 4 | The hollow square of before/00 is gone. Every lot holds a house, a path, outbuildings and its own things (00, 04, 17). The largest bare patch on a house lot is 9 m. The middle yards are still long strips with things along the edges, and 30 looks down one as a lawn. |
| Distinct districts | 4 | Brick, flat roofs, roof huts and gravel behind Mill Street (03, 12) against gabled, sided, terraced houses (20, 25). One block cannot show more. |
| Edges (the block's four faces) | 4 | The four faces now differ: Mill Street is brick fronts, a ruin and gaps (24, 26); Tanner is the terraced porch row (20, 27); Garrow is house sides with a gravel drive and board fence (22); Court is a red double behind a block wall and chain-link front yards (23, 28). Garrow and Court are the closest pair. |
| Shows its losses | 3 | The ruin is finally on camera (26), the gaps show from the air (00, 03), FOR SALE and FOR LEASE signs are on Mill Street (24), and a patched siding panel shows on 23. But the ruin reads as one free-standing gable wall in a mown grass lot with clean brick cubes in front, not the back of a store that fell in. No shot shows the vacant lot 329 (shut-off notice, knee-high grass) or the empty upstairs of 307. On Tanner Street every house looks lived in and kept. |
| Works at eye level | 4 | The backs are good and now the fronts hold up too: 04, 14, 16 and 17 have ruts with a grass crown, leaning boards, tyres, a slide and lumber against a brick garage; 20, 21 and 27 have walls, steps and porches. Against that: 31 is still a frame of fence and nothing else; 24 is half a blank brick side wall; 13's left side is a blank shed wall; Annex Alley's patches are hard dark octagons (10, 11). |
| Serves the game | 3 | The routes work: Tanner Street in front of the porches against Water Alley and The Cut behind the fences, with board against chain link deciding who sees you. But the households, which were written to give the player someone to notice, mostly do not reach the screen. In the enlargements the porch things are coloured boxes: a blue cube, a yellow cube, a red cooler (20, 27). The ladder (312, in 27) and a chair (22) are the only things I can name. The barber pole (317), the firewood sign (306), the antlers and the camper (318), the chickens (314), the hutches (313), the dish (311), the Madonna (316) and the radio (308) appear in no eye-level shot. |

**Average: 33 / 9 = 3.67. FAIL.** Nothing is below 3, and has a reason and filled are 4, but serves the game is 3 and the average is under 4.

EVALUATION.md also requires 4 or more on these for a job with a story line:
- **Specific: 3.** In the data it is now 4 or better: 18 households, each a named person with a trade, a year and a habit, and far fewer repeated kinds than before. On screen it is still "a type of person". From the street I can tell one porch from another only by the colour of a box and the ladder.
- **Lived in: 3.** The backs have wear where use puts it (ruts, paths to the garage, leaves at the fence feet, a sagging line). The fronts do not: the sidewalks, wall caps, rails and front steps are clean and unbroken (20, 21, 27), and every front yard has the same even rough grass.
- **Irregular: 3.** Varied, but in an obvious pattern: a lot every 8 to 11 m, each with its own wall segment, its own set of steps and its own sapling, in step down the block (21).
- **Of the era: 4.** Low poly, flat light, fog, desaturated; it fits. The props on the porches are too primitive even for 2008: they read as untextured blocks.

### The playbook's three questions
1. **"Point at any bend, gap or block. Why is it like that?"** For the lots, gaps, walls and the doubles' second doors, yes: each names a household, a year or the slope. For the 42 to 45 m fence runs, the sapling in every front yard and the blue box at every door, the honest answer is "that is what the generator does".
2. **"Close the map. Draw the town."** For this block, yes: shops and the Annex, Annex Alley, side houses split by The Cut, Water Alley, the Tanner row.
3. **"Two locals who know each other."** Tyler's flat is on the north side of Mill Street at (-86, +6.5); Elena's is at (84, -6.5). Tyler can go south openly down Garrow Street, past the porches and in view of whoever sits on them, or through the gap behind the shops, Annex Alley, The Cut and Water Alley behind the fences. Anyone at the Annex door or in its car park sees the north end of The Cut. The answer is there on the plan. Nothing in the photographs yet makes the porches feel watched or the back way feel like a choice.

## 3. The extra pilot question

> "Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"

**Probably yes, mostly for "too neat", with "too straight" on Annex Alley and the fence runs and "boxy" on the porch things. No longer for "flat" at the front.**

- **Too neat:** the first view of the block from the street is 20, 21 and 27. The slabs are even and clean, the new retaining walls have identical pale caps, every porch rail is white and whole, and every lot has its own tidy set of steps. Nothing is broken, patched, heaved, stained or overgrown at the front.
- **Too straight:** Annex Alley has hard-edged dark octagon patches (10, 11). The board fence on the right of 16 runs level and unbroken into the fog.
- **Boxy:** the porch things are plain coloured cubes (20, 27). The foreground hedge in 32 reads as mossy boulders.
- **Flat:** answered at the front. The terraces, walls and steps (20, 21, 27) give the street real height. The back yards still read as one level sheet (30).

Shown before and after, Jov would say it is much better. I expect Jov would still stop at 21 and say it is too neat.

## 4. Faults to fix, most serious first

| # | Fault | Where | What to change | Blocks roll-out? |
| --- | --- | --- | --- | --- |
| 1 | **The households do not reach the screen.** 18 lives are written, but the porch and yard things that carry them are coloured boxes or out of every eye-level shot. | 20, 27 (blue and yellow cubes, red cooler); no shot of 306's sign, 308's radio, 311's dish, 313's hutches, 314's coop, 316's Madonna, 317's barber pole, 318's camper and antlers | Model each "thing" as itself at 2008 detail (a radio on the rail, a barber pole by the door, a hand-painted FIREWOOD $60 sign, a camper with flat tyres, antlers over the door). Make sure at least one thing per household is visible from the sidewalk or the alley, and add eye-level shots that prove it for at least six households. | **Blocks.** Serves the game and specific must reach 4, and this is what the households were written for. |
| 2 | **The fronts are clean.** Even light slabs, pristine wall caps, white rails, identical tidy steps on every lot. | 20, 21, 27, 28 (Tanner and Court fronts) | Heave, crack and patch the slabs, with grass in the joints and moss and stains on the wall caps. Lean a wall section, chip a step, leave one walk missing. Grey and break rails by upkeep (lot 307 at 0.07 should look it). Put shrubs against foundations, as in peg 08. | **Blocks.** It is the first view of every residential block. |
| 3 | **The front yards repeat a recipe.** A thin sapling in nearly every front yard, a blue box at the same height beside every door, a dark square on every roof. | 20, 21, 27 (saplings, boxes); 00, 01, 02 (roofs) | Plant front trees only where a household would (one or two on the row, one big old one). Vary or drop the box by the door. Vary roofing colour and wear by house, and put the roof square only where there is a reason (a vent, a patch). | **Blocks** (cheap; every block copies it). |
| 4 | **The ruin does not read as a store that fell in.** A free-standing gable wall in a mown grass lot, clean brick cubes in front, and a new-looking board hoarding. | 26 (lot 321) | Give it the store's floor: a cracked slab or tile with weeds through it, a basement edge or step, a scar and flashing line on the neighbour's side wall, a broken-down hoarding with a gap kids use, ailanthus coming through. Make the rubble a heap, not cubes. | **Blocks.** It is the block's main loss and the only one at eye level. |
| 5 | **Fence runs are still 42 to 45 m straight and level.** | 16 right (Water Alley); data for lots 315, 317, 330, 331 | Break each run into lengths by owner: a gate, a step in height, a lean-to built against it, a different fence for a few metres, a gap. | **Blocks.** |
| 6 | **Annex Alley patches are hard-edged dark octagons.** | 10, 11 | Ragged patches laid along the wheel tracks and edges, with crack lines, as on the cinder alleys. | **Blocks** (cheap). |
| 7 | **The "over the fence" camera sees only fence.** | 31 | Re-aim 31 at a yard you can see into, or let things show over the fence (a camper roof, a ladder, a wash line). | Fix during roll-out, but re-shoot now. |
| 8 | **Faults from the last round still standing.** The garage on The Cut shows a blank side wall with one window (13 left). The roof on The Cut still looks doubled, a sagging ridge over a lower dark roof (13 right). Trees still fork evenly (15, 31). | 13, 15, 31 | Turn the garage door to The Cut, or the data's `door: alley` is wrong. Pass the doubled roof to the house thread. Vary fork angles, break a limb, lean a trunk. | Fix during roll-out. |
| 9 | **The yard recipe still repeats.** 14 garages and 11 wash lines on 18 house lots. | 00, data | Cap each yard thing at about two per block face, unless the household says otherwise. | Fix during roll-out. |
| 10 | **Process.** No triangle budget (+446k for this block). The Mill Street agreement is still self-reported. Life on the street is not counted. | `pilot.txt`, `mill-street-lots.md` | Set a per-block budget and report trees, fences, props and houses separately. Get one line from the shop-front thread. | **Blocks** (cheap). |

**On the van in 04:** `van_04.txt` is convincing. The van stands 1.1 m inside lot 312, parallel to lot 313's chain link, and the camera looks at it through that fence. It is not a defect.

**BEST THING:** the terraced front yards with their low walls and steps (20, 21, 27), and the cinder alleys with ruts and a ragged grass crown (14, 15, 16). These are the first parts of the block that look like the pegs at eye level, and they should be kept and copied. Next to them, `lots_by_hand.json`: a block written as eighteen households is the right method.

**COMPARED WITH GOLD:** there is no gold yet. It is far better than before in every frame, and better than the build C and D judged. It is still sparser in trees than peg 04 and cleaner and emptier at the fronts than peg 08.

## 5. What would raise each score below 4

- **True to the pegs (3 to 4):** dirty and break the fronts (fault 2), add foundation shrubs and one or two big old yard trees per side, and roof colour and wear by house. Then put 21 beside peg 08.
- **Shows its losses (3 to 4):** a ruin with its floor, its scar and a broken hoarding (fault 4); one eye-level shot of the vacant lot 329 with its notice and long grass; the empty half of 307 dark and unkept against the lit half.
- **Serves the game (3 to 4):** the households on screen (fault 1), with at least one sign of each that you can see without stopping. Something that shows who is home: a lit window, a porch light on at Helen Dudash's, a car in or out, a radio you can see. Then 27 should make a player want to knock on one door.
- **Specific and lived in (3 to 4, from EVALUATION.md):** the same work as faults 1 and 2.
- **Irregular (3 to 4):** break the walls and walks out of step (fault 2), drop the repeated sapling and door box (fault 3), and break the long fences (fault 5).

## 6. Were the structural complaints of C and D fixed?

I read C and D only after scoring.

| Complaint (C, D) | Now | Evidence |
| --- | --- | --- |
| C2: nothing shows the slope; yards, walks and fences on one plane | **Fixed at the front.** Terraced yards behind low walls, steps up from the sidewalk, lifts per house. The back yards still read level. | 20, 21, 27 (fixed); 30 (not) |
| C1 / D1: the house row repeats; fronts neat; identical paired walks; empty porches | **Partly fixed.** One-storey houses (310, 314, 318), wider and set-back lots, walks of gravel, stones, broken or diagonal, porches with things. The row still reads in step, and the fronts are still clean. The porch things are boxes. | 21, 25, 27 |
| C5 / D4: households from a template, facts that leave nothing to see | **Fixed in the data, not on screen.** 18 distinct households; the repeated kinds are mostly gone. Few of their things can be seen. | `lots_by_hand.json`; 20, 27 |
| C4 / D2: alleys look generated; spaced blobs down the middle; level fences; views close on nothing | **Partly fixed.** The cinder alleys now have ruts and a continuous ragged crown (13 to 16). 11 closes on the yellow house. Annex Alley's patches are still hard octagons (10, 11). The 42 to 45 m fence runs are unchanged. | 13 to 16 (fixed); 10, 11, 16 right (not) |
| C3 / D3: the hedge is blocks | **Partly fixed.** The hedge behind the yard in 32 reads as a lumpy hedge now; the foreground clumps still read as boulders. | 32 |
| C6: chain link 51 of 81 runs, bright and oversized | **Partly fixed.** 29 of 51 runs. It reads dull and fine in 10, 13 and 15, still large in 17. | 17 |
| C7 / D7: the ruin on 321 not photographed / reads as a gravel yard | **Photographed, still weak.** Shot 26 now exists. It reads as a lone gable wall in a grass lot. | 26 |
| C8 / D10: SimCli on an older checkout; no triangle budget; self-reported agreement | **SimCli fixed** (run on the build that was shot, apart from camera moves). Budget and agreement not fixed. | `simcli.txt`, `pilot.txt` |
| C9 / D5: shot 31 sees only fence | **Not fixed.** | 31 |
| C10 / D8: trees fork evenly | **Not fixed.** | 15, 31 |
| C11: lot 312's house 18.5 m deep, truck against the wall | **Fixed.** Depth 11.5 m; the van stands clear (`van_04.txt`). | 04, data |
| C13 / D6: garages on The Cut turn a blank wall to it | **Not fixed.** | 13 left |
| D11: doubled roof on The Cut | **Not fixed.** | 13 right |

**Summary:** the two big structural complaints, the flat ground and the template households, are answered: the first on screen, the second only in the data. The street fronts and the households' visibility are now the main reasons this fails. They are a matter of modelling and dirtying what is already placed, not of a new approach to the block, so I would send it back for that work rather than start again.
