# Pilot block, built: evaluation E (sixth build, hand-written lots)

JOB: town map / pilot block, built in Unity: the Annex block, south of Mill Street, from Garrow Street to Court Street (x -98..-4.5, z -114..-7.5).
EVALUATOR: E, working alone. I read A to D for context only, and no other evaluation of this build.
DATE: 2026-12-13
BUILD: commit 07703ca (lots and runtime as at 88e3b36; the two later commits move only the cameras of 21, 22, 24 and 28).

EVIDENCE:
- All 25 after shots in `Docs/TownMap/pilot/after/`, from the worker's fixed cameras in overcast fog, plus `pilot.txt`. 22 of them have before shots from the same cameras; 26, 27 and 28 are new cameras.
- `verify.txt`, `warnings.txt`, `console.txt`, `simcli.txt`, `van_04.txt`, `mill-street-lots.md`.
- The data: `harlan_mills_lots.json` (26 lots, 51 fence runs, 83 trees, 3 alleys) and `lots_by_hand.json` (19 households). I counted yard things, fence lengths, house storeys and yaws, walks and terrace lifts from it.
- The pegs: `04_johnsonburg-blocks-and-alleys` and `08_westernport-street-in-snow`.
- `git diff 88e3b36 07703ca`, to check what changed after SimCli ran.

I took no shots of my own, ran no Unity build and saw no video. All judgement is on the worker's stills. Note that four cameras (21, 22, 24, 28) were moved "after looking at them". The stated reason, getting parked cars and a news box out of the lens, is fair, but it means those four frames were chosen by the maker. The move made 24 worse as evidence: it now looks at a blank side wall and no longer shows the Mill Street gaps.

VERDICT: **FAIL. Return to the lead.** The rubric average is 3.56, under the pass line of 4, and serves the game is 3, under the required 4. The hand-written lots are a real step: the Tanner Street fronts now have terraces, steps, porches with things and some one-storey houses, and every household is one named person. But the change went almost entirely into the street fronts and the data. The alleys, the fences along them, the hedge, the trees and the ruin are the same as or close to what the last two rounds failed, and most of what makes each household particular is too small or too hidden to read from the player's camera.

---

## 1. Hard checks that can be judged on a built block

| Check | Result | Evidence |
| --- | --- | --- |
| Every square metre is a lot, a street or a named open space | **PASS** | The lot outlines are unchanged from round 4: 26 lots and 3 alley strips, leaving only the named `annex_car_park`. 00 shows no unowned ground. |
| No bare ground more than 10 m across, outside named open spaces | **PASS** | `open_m` is at most 6.5 m (lots 315 and 316). At eye level 30 still reads as one lawn with a bed in it, but it is a lawn with a reason (Rose Galati's wash line runs its length). |
| Every bend, jog, dead end and gap tagged with its layer | **PASS** | The block has no bends. The three Mill Street gaps keep their year and cause (321: 2001, 323: 1998, 327: 1979; `mill-street-lots.md`). Lot 329 is now vacant with a cause ("empty since August, the tenants left owing"). |
| Trees and ground surfaces drawn as layers | **PASS** | 83 trees, mostly weed species; ground layers per lot (lawn, rough grass, worn, dirt, ruts, gravel, tile, pad, beds), and now a terrace layer per front yard. |
| Before and after at one scale, plus a close-up | **PASS** | 22 matched camera pairs. Three new cameras (26, 27, 28) have no before, which is fine because they show new things. |
| Anchors unmoved and reachable | **PASS** | `verify.txt`: 196 anchors, RESULT: PASS. All three alleys PathComplete (117, 137, 159 m from the diner door). |
| Compiles, no console errors | **PASS** | `console.txt`: 0 "error CS". The only error line is Unity licensing failing to refresh its token; the runs exited 0. |
| Simulation tests pass | **PASS** | `simcli.txt`: 422 passed, 0 failed, on 88e3b36. I checked the diff to 07703ca: it touches only `TownPilotShots.cs` camera positions and the evidence files, so the result stands for the shot build. This fixes the caveat in C and D. |
| Mill Street lot widths agreed with the shop-front thread | **PARTIAL** | `mill-street-lots.md` checks the widths against PR 34's numbers and they agree. It is still the worker's own table, not a line from that thread. |
| (EVALUATION gate 1) Dead-straight lines | **FAIL in spirit** | The same five fence runs are each one straight line of 42 to 45 m (lot 315: 44.65 m along Water Alley; 330: 44.0; 331: 42.8; 317: 42.3 twice). 16 (right) shows the lot 315 run as one level grey wall into the fog, even though its kind is now `broken_board`. All three alleys are still single two-point segments (Annex and Water Alley 106 m). Every house yaw is 180, 90 or -90 within 1.6 degrees. The alley lines are earned by L3. The level walls along them are not. |
| (EVALUATION gate 1) Repetition | **FAIL (borderline)** | Household kinds no longer repeat: this part is fixed. Yard things still do: a garage on 14 of 18 house lots, a wash line on 11 of 18, unchanged from round 4. Doubles with `walk: concrete` still get two identical parallel 1 m walks to the sidewalk (lots 313, 314 and others; visible as paired steps in 21 and 27). The clipped hedge on lot 309 is one clump shape repeated about 15 times in a row (32, right). |
| Triangle budget | **FLAG** | `pilot.txt` 5,312,346 against `before/pilot.txt` 4,866,287: +446k for one block, up from +430k. No budget exists. It must be set before this block is copied about 20 times. |

## 2. Rubric (playbook part 9)

| Dimension | Score | Evidence |
| --- | --- | --- |
| Has a reason | 4 | Every lot now names a household and its things follow from it: Bobby Sedlak's Camaro on blocks with tyres (310), Gary Fetsko's ladders on the porch (312, seen in 27), Stan Wozniak's coop and best-kept yard (314), the shut-off vacant double (329), the 2001 ruin with its own back wall (26). What still has no reason beyond the generator is the garage-and-wash-line pattern in most yards (00) and the two-walks-per-double rule. |
| True to the pegs | 3 | The terraced fronts behind low walls, porches and poles in 20, 21 and 27 are taken straight from peg 08, and that is the closest any build has come. But peg 08 has worn, stained walls, foundation shrubs, deep column porches and mixed roof forms; here the walls, caps, steps and sidewalk slabs are uniform pale new concrete with crisp edges, and the roofs are still a march of front gables (21). Beside peg 04, 00 is still thin in tree cover and outbuildings are too regular. |
| Learnable | 4 | 03 still reads in one look: shops and Annex, car park, Annex Alley, side houses split by The Cut, Water Alley, the Tanner row. The Cut (13, 14) and Water Alley (15, 16) are still hard to tell apart at eye level. |
| Filled | 4 | Every piece of 00 is someone's and in use. The front yards, which were empty strips before, now carry terraces, walks, shrubs, painted rocks and porch things. The long back yards are still strips with things set along their edges. |
| Distinct districts | 4 | The brick, flat-roofed, gravel Mill Street backs (03, 12) read plainly apart from the terraced, porched company houses (20, 21, 27). One block cannot show more. |
| Edges (the block's four faces) | 3 | Tanner (20, 21, 27) is now clearly the front face. Garrow (22) and Court (23, 28) still read alike: house sides, a board fence, a block wall. Mill Street (24) now shows only a blank brick side wall and a sidewalk. |
| Shows its losses | 4 | The ruin on lot 321 is finally photographed (26): a stepped brick party wall with ghost floor lines and a door, beside a hoarding. The vacant double (329) and FOR SALE and FOR LEASE signs (24, 03) add to the gap teeth in 03. But the ruin wall stands alone in a mown lawn with a few clean blocks, where 23 years after a roof collapse there would be rubble, scrub and a wall still bonded to its neighbour. |
| Works at eye level | 3 | The fronts are now good to walk past: 20, 21 and 27 have steps up from the sidewalk, low walls of different kinds, a porch with a red cooler and a ladder. The backs are as good as round 4 (04, 15, 17). But Annex Alley (10, 11) is unchanged: smooth asphalt with hard octagon patches and nothing closing the view. 16 is still a level wall into fog. 31 is still a frame of fence with a tree trunk growing out of its top. 32 is still a row of clipped blocks. 13 still shows a doubled roof on lot 317's alley house. |
| Serves the game | 3 | The data now gives the player people to seek out: men waiting on Joe Pavlik's porch for a five-dollar haircut (317), firewood for sale at Dale Kostelnik's (306), the radio that is never off at the Mendozas' (308). These are exactly the kind of thing that makes a street social. But almost none of it reads from the player's camera. The porch things in 20, 22 and 27 are small coloured boxes and one chair; the barber pole, the sign, the radio, the antlers, the camper and the satellite dish appear in no eye-level shot. No local from the cast lives here or passes through in any frame. |

**Average: 32 / 9 = 3.56. FAIL.** Nothing is below 3, and has a reason and filled are 4, but serves the game is 3 (4 required) and the average is under 4.

EVALUATION.md also requires 4 or more on these for a job with a story line:
- **Specific: 3.** In the data it is a 5: each lot is one person with a year, a job and a habit. On screen it is a 3: from the sidewalk I cannot tell the Rusnaks' porch from the Mendozas' or say who cuts hair. Only Gary's ladders (27) and Bobby's car on blocks (00) say one person's thing at a glance.
- **Lived in: 4.** The backs keep their wear where use puts it (ruts, worn paths to garages, dirt at back steps, sagging garage roofs). The fronts now have porch clutter. They lose a point on clean concrete: every retaining wall, step and sidewalk slab is unstained and unbroken, even on lots whose data says `walk: broken`.
- **Irregular: 3.** Varied, but in an obvious pattern: one fence wall per alley, houses square to the street, a garage at the back of almost every yard, clipped hedge clumps of one size, trees with the same even forks (15, 31).

### The playbook's three questions
1. **"Point at any bend, gap or block. Why is it like that?"** For the lots, the gaps and now each front yard, yes: each traces to a household or a dated loss. For the 44 m level fence along Water Alley, the paired walks on every double and the garage in nearly every yard, the honest answer is still "that is what the generator does".
2. **"Close the map. Draw the town."** For this block, yes: shops and Annex, Annex Alley, side houses split by The Cut, Water Alley, the Tanner row.
3. **"Two locals who know each other."** Tyler's flat is at (-86, +6.5) north of Mill Street; Elena works at the library. Tyler can go south openly down Garrow Street, or behind the fences by the gap at 327, Annex Alley, The Cut and Water Alley. Anyone on Joe Pavlik's porch (317, facing Garrow) sees the open route; the alley route is seen only from the Annex car park and the backs of the Mill Street shops. That is a real choice on paper, and the barber's porch now gives it a witness. Nothing in the photographs shows the witness.

## 3. The extra pilot question

> "Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"

**Yes, I expect so, though less firmly than rounds 2 and 4.** Shown 21 or 27, Jov would likely say the street has come a long way. Shown the block as a whole, Jov would very likely stop at the same frames as before.

- **Too neat:** the new terraces are made of new concrete. Walls, caps, steps and sidewalk slabs in 20, 21 and 27 are one clean pale grey with hard edges and no heave, stain, moss or crack. The pad behind the shops (12) is spotless.
- **Too straight:** Water Alley (16) is a 106 m corridor with one level board wall down its right side, closing on fog. Annex Alley (10, 11) is the same with chain link. Fence runs of 42 to 45 m are unchanged. Every house is square to its street.
- **Boxy:** the clipped hedge on lot 309 (32) is a row of faceted green blocks. The retaining walls read as low concrete boxes. The ruin (26) is one flat wall slab standing on grass.
- **Flat:** the terraces lift the front yards only 0.15 to 0.35 m, chosen per lot from the hand data and not from the ground's fall. They read as a kerb, not a slope. No back yard drops toward an alley and no fence steps down.

## 4. Defects, most serious first

| # | Defect | Where | What to change | Blocks roll-out? |
| --- | --- | --- | --- | --- |
| 1 | **The households do not read at eye level.** The best writing in the job is invisible: the barber pole and waiting chairs (317), the firewood sign (306), the radio (308), the antlers (318), the camper (318), the dish (311), the coop (314) and the hutches (313) appear in no eye-level shot. Porch things are small coloured boxes. | 20, 22, 27; data for lots 306, 308, 311, 313, 314, 317, 318 | Make each household's one telling thing big enough to read at 15 m: chairs lined up on 317's porch with the pole by the door, a hand-lettered FIREWOOD $60 board at 306's wall, the dish on 311's porch roof. Add a fixed camera on Garrow at 317 and one in Water Alley at 313 and 314 to prove it. | **Blocks.** Specific and serves the game both depend on it, and it is what the gold example is for. |
| 2 | **The alleys were not touched.** Annex Alley is still smooth asphalt with hard octagon patches; Water Alley is still walled by one level 44.65 m fence (lot 315); no alley view closes on anything. | 10, 11, 12 (patches); 16 (fence); 10, 13, 14, 15, 16 (fog at the end) | Break every alley-side fence into owner lengths with a gate, a garage gable, a gap, a lean-to and a step. Replace the octagon patches with ragged patches along the wheel tracks. Close each alley on something: a garage built across the end, a transformer pole, a tree leaning over. | **Blocks.** Asked for by A, B, C and D. |
| 3 | **The fronts are new concrete.** The terraces were the right idea (they are in peg 08), but walls, caps, steps and slabs are uniform, clean and crisp, and `walk: broken` lots show unbroken walks. | 20, 21, 27, 23 | Stain and moss the walls by upkeep, crack and heave some slabs, drop a cap stone, let grass and leaves into the joints. Make `broken` and `worn` walks look it. Plant foundation shrubs by household, as in peg 08. | **Blocks.** It is the first view of every residential block, and Jov's "too neat". |
| 4 | **The terraces do not follow the ground.** Lift is 0.15 to 0.35 m, set per lot and not from the street's fall (about 2.5 m over 40 m on Court Street). Back yards have no fall. | 21, 27, 23; `lift` in `lots_by_hand.json` and `terrace()` in `build_lots.py` | Derive the lift from the terrain height at the house against the sidewalk, so lots uphill stand 0.6 to 1.2 m up with three or four steps and lots downhill sit nearly level. Step fence tops down the side lot lines. | **Blocks.** Jov's "flat". |
| 5 | **The clipped hedge is still blocks.** About 15 equal faceted clumps in a row. | 32 (lot 309, right and front) | One continuous lumpy mass with uneven top and bulges, or smaller overlapping clumps of mixed size, with a gap where a dog got through. | **Blocks** (cheap; it would be copied town-wide). |
| 6 | **Yard recipe repeats.** Garage on 14 of 18 house lots and wash line on 11 of 18, unchanged since round 4; two identical concrete walks on each double with `walk: concrete`. | 00 (middle and south rows), 21 | Cap garages and wash lines at about half the lots and let the household decide: the renters (305, 315) have no garage, the three men (311) have a car on the grass. On doubles, let one door's walk be a worn path off the other. | **Blocks.** |
| 7 | **The ruin is a stage flat.** One brick wall stands alone on mown grass with a few clean blocks and a new board hoarding. | 26 | Bond the wall to the neighbour on lot 322 so it reads as the shared party wall. Replace the lawn with rubble, broken slab and knee-high scrub with an ailanthus. Weather and tag the hoarding. | Fix during roll-out (it is the block's main loss, so early). |
| 8 | **Over the fence, still fence.** 31 is a frame of 1.8 m boards with a trunk growing out of the top. | 31 | Keep trunks 0.5 m off fence lines in `LotTrees`. Re-aim 31 or lower a section so the player sees into a yard. | Fix during roll-out, add the trunk check now. |
| 9 | **Trees fork evenly.** | 15 (right), 31, 26 | Uneven fork angles, a broken limb, a lean. | Fix during roll-out (early: it is town-wide). |
| 10 | **Doubled roof on lot 317's alley house.** A sagging ridge with a chimney sits above a flat dark eave roof. | 13 (right) | Check whether a wing is drawn onto the alley house or the sag clips. Pass to the house thread. | Out of scope; report it. Raised by D and not fixed. |
| 11 | **Evidence and budget.** +446k triangles for one block with no budget. Four cameras moved by the maker after looking. 24 no longer shows the Mill Street gaps. | `pilot.txt`; 21, 22, 24, 28 | Set a per-block budget and measure fences, trees, terraces and props apart. Restore a Mill Street camera that shows the teeth. Freeze camera positions before the next build is shot. | **Blocks** (process, cheap). |

**BEST THING:** the hand-written households in `lots_by_hand.json`. Each lot is one person with a year, a job and a habit, and most leave something on the ground: Joe Pavlik cutting hair for men who wait on the porch, Dale Kostelnik's firewood at sixty dollars a face cord, Helen Dudash's closed-in porch with its light on all night. This is the right method for every later block. In the build, the best frames are 27 (terrace, steps, Gary's ladders on the porch) and still 04 and 17 from the backs.

**COMPARED WITH GOLD:** there is no gold yet. Against the before shots it is far better in every frame. Against round 4 it is clearly better on the fronts (20, 21, 25, 27) and the same in the alleys and over the fences. Against peg 08 it now has the right street section (wall, step, yard, porch) but not the wear, the shrubs or the mixed roofs. Against peg 04 it is still thinner in trees.

## 5. The structural complaints from earlier rounds

| Earlier complaint | Now | Evidence |
| --- | --- | --- |
| D1 / C1: the Tanner row repeats; fronts too neat; two identical walks to every door; empty porches | **Partly fixed.** Three houses are now one storey (310, 314, 318), two are set back 2 m (313, 314), widths vary, walks are of seven kinds in the data, and porches carry things. But 21 still reads as a row of two-storey front gables, all square to the street; doubles with concrete walks keep two identical walks; and the new concrete is clean. | 21, 25, 27; data |
| C2: nothing shows the slope | **Partly fixed.** Front yards are terraced behind low walls with steps (20, 21, 27). The lift is 0.15 to 0.35 m and does not follow the fall, and back yards are still level. | 21, 27; `lift` values |
| D2 / C4 / A1 / B6: alleys are ruled corridors; hard patches; level fences; views close on nothing | **Not fixed.** Same octagon patches on Annex Alley, same level 44.65 m board run on Water Alley, same fog at every alley end. The cinder alleys' grass crown is continuous and ragged now in 13 to 16, which is the one improvement. | 10, 11, 16, 13 to 15 |
| D3 / C3 / B3: clipped hedge reads as blocks | **Not fixed.** | 32 |
| D4 / C5: households from a template | **Fixed in the data; partly on screen.** Each household is one person and none repeat. Few of their things read at eye level. | `lots_by_hand.json`; 20, 22, 27 |
| C5: wash line and garage in most yards | **Not fixed.** 11 and 14 of 18, as before. | 00; data |
| C6 / B2: chain link bright, oversized, the majority of runs | **Partly fixed.** 29 of 51 runs now (was 51 of 81). The mesh is still large and pale in 15 and 17. | 15, 17; data |
| D5 / C9: over the fence, only fence; trunk through the fence top | **Partly fixed.** 30 now looks into a yard with a reason. 31 is unchanged, trunk included. | 30, 31 |
| D6 / C13: garages on The Cut turn their backs | **Cannot judge.** The data now carries `door_side` on 330 and 331, but no shot looks at those garages from The Cut. | 13; data |
| D7 / C7: the ruin not photographed, reads as a gravel yard | **Partly fixed.** Photographed in 26 and now a standing wall with ghost lines, but free-standing on mown grass. | 26 |
| D8 / C10: trees fork evenly | **Not fixed.** | 15, 31 |
| D9: backs and fronts clean | **Partly fixed.** Porches now carry things. The pad behind the shops is still spotless, and the new concrete is clean. | 12, 20, 27 |
| D10 / C8: SimCli on an older checkout; no triangle budget | **SimCli fixed** (88e3b36, and only cameras changed after). **Budget not fixed** (+446k). | `simcli.txt`, git diff, `pilot.txt` |
| D11: doubled roof on The Cut | **Not fixed.** | 13 |
| The van in 04 straddling a fence | **Accepted as diagnosed.** The probe in `van_04.txt` puts the van 1.1 m inside lot 312 and the fence in front of it from that camera. In 04 the van does read as behind the chain link, not through it. | 04, `van_04.txt` |

**Summary of the change:** the new approach fixed what it set out to fix, the households and the street fronts, and the fronts are the best they have been. It left alone everything that was not a front yard: the alleys, the fence runs along them, the hedge, the trees, the ruin's ground and the yard recipe. Those are the same frames that failed rounds 2 and 4, and with the households now written, the gap between what the data says and what the camera sees is the biggest single reason this fails serves the game and specific. The next build should take the alleys and the visibility of each household as seriously as this one took the fronts.
