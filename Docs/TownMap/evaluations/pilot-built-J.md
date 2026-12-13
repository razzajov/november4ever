# Pilot block, built: evaluation J (eleventh build)

JOB: town map / pilot block, built in Unity: the Annex block, south of Mill Street, from Garrow Street to Court Street (x -98..-4.5, z -114..-7.5).
EVALUATOR: J, working alone. I scored every row before reading any earlier evaluation. After scoring I read H only, to check which of its faults are fixed. I did not read I, and read only the headings of C.
DATE: 2026-12-13
BUILD: commit 89421df on claude/project-thread-n9mpf2 ("Pilot block, eleventh build: shots and checks"); the text evidence names the build as aecc029.

EVIDENCE:
- All 33 after shots in `Docs/TownMap/pilot/after/`, from the frozen cameras in overcast fog: 00 to 04 from the air, 10 to 32 at eye level along the streets, alleys and fences, 33 to 40 at eye level on single households. Before shots 00 and 20 for comparison.
- `pilot.txt`, `verify.txt`, `warnings.txt`, `console.txt`, `simcli.txt`, `triangles.txt`, `van_04.txt`, `mill-street-lots.md`.
- Data: `lots_by_hand.json` (18 households and the ruin lot), `harlan_mills_lots.json`, and `layers.md` for the causes.
- Pegs: the board in `Docs/TownMap/pegs/`, mainly 04 (Johnsonburg blocks and alleys), 06 (Johnsonburg main street row) and 08 (Westernport street in snow).
- The game hour of the shots is not stated in `pilot.txt`; the light is flat overcast in every frame.

I took no shots of my own, ran no Unity build and saw no video. All judgement is on the fixed cameras' stills.

VERDICT: **RETURN, to the lead.** The playbook average is 3.56 and the EVALUATION.md average is 3.43, both under 4. Lived in is 3, and a job with a story line needs 4. The block is far better than the before shots. Every lot is someone's, the backs are used differently, and several households now read from the sidewalk: the barber's board and pole, the antlers over Walt Hornick's door, the satellite dish, the hutches on legs, the alterations board. But at eye level it is still a ruled place. The streets, kerbs, sidewalks and both alleys are dead straight and end in white fog. The sidewalks are clean slabs of one grey. Seventeen of eighteen fronts still stand on a retaining wall with notched steps. The pale block cladding is on about half the houses. Several geometry faults show in the frames: torn terrace ends, warped roofs, a doubled roof, and hexagonal shrubs. This pilot has failed far more than twice, so under EVALUATION.md the lead decides what happens next. Another round of polish is not the answer.

## 1. Hard checks that can be judged on a built block

| Check | Result | Evidence |
| --- | --- | --- |
| Compiles, no console errors in play | **Pass.** No C# compile errors. The only error line in each log is Unity licensing failing to refresh a token, and both runs exited 0. | `console.txt` |
| No "Town:" warnings | **Pass.** None. | `warnings.txt` |
| Simulation unaffected | **Pass.** 422 SimCli checks passed, 0 failed. | `simcli.txt` |
| Anchors unmoved and reachable | **Pass.** RESULT: PASS. All 196 anchors are present, and every one on the NavMesh is reachable. All three alleys are PathComplete (117 to 159 m from the diner door). | `verify.txt`, `pilot.txt` |
| Mill Street lot widths agreed with the shop-front thread | **Pass.** Lots 322 to 326 are 6 to 9.5 m wide, touch where they stand side by side, are 13 m deep or less, and leave 14 m or more clear behind. The three gaps (1979, 1998, 2001) are kept. | `mill-street-lots.md`, 24 |
| Every square metre is a lot, a street or a named open space | **Pass.** Plan 00 is divided completely into lots, alleys and streets. The before plan's hollow middle is gone. | 00 after against 00 before |
| No bare ground more than 10 m across | **Borderline, not measured.** No script was run. By eye on 00, the empty lawn between the garden bed and the fence in 30 and the yard behind the hutches in 38 are each about 10 m of plain mown grass. These are owned yards, but they read bare at eye level. | 00, 30, 38 |
| Triangle budget | **No budget set, so this cannot pass or fail.** The block is 297k triangles at LOD0, and about 120k of that is kit cars at about 7,000 each. A single parked car has more triangles than the house beside it. | `triangles.txt` |
| Dead-straight lines | **Fail at eye level.** Tanner, Garrow and Court have unbroken straight kerbs and sidewalk edges from the camera to the fog in 20, 21, 22, 23, 27 and 28. The Cut and Water Alley run straight to the fog in 13 to 16. `layers.md` gives a reason for the company grid's long straight lines (one surveyor, one summer). That excuses the plan, but not the evenness of the kerb, slab and fence lines at eye level. | 13 to 16, 20 to 23, 27, 28 |
| Repetition within sight of itself | **Fail.** In 21, 27, 34 and 36 the same retaining wall, notched steps and planted tuft repeat at every house. The pale block cladding with random light blocks is on 17, 25, 32, 34, 35, 38 and 40. The same cone-shaped grass tufts stand in rows in 10, 11, 27, 36 and 39. | as listed |
| Life on the street | Not judged here. No people or traffic in any frame; that belongs to the residents and traffic threads. Noted only. | all |

## 2. Rubric (playbook part 9)

| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | 4 | Every lot has a written household, every gap has a dated loss (the 1979 pad, the 1998 tile, the 2001 ruin), and the square block and long straight streets trace to L3 in `layers.md`. But not every mark shows its cause on screen: the even house row on Tanner and the identical walls are pattern, not history. |
| True to the pegs | 3 | It is a plausible Pennsylvania mill-town block. Against peg 04, the real lots are narrower and the houses stand closer together, with deep cluttered backs and trees over the alleys. Here the houses stand apart on lawns, and the sidewalks and walls look newer than in peg 08. |
| Learnable | 4 | A plain block: Mill Street's brick backs to the north, the Cut north to south, Water Alley east to west, house fronts on three streets, Sunny's corner market at the end of Tanner (27). Anyone could give directions through it. |
| Filled | 4 | From above (00, 04), every back is someone's and is used differently: a car on blocks, a vegetable garden, hutches, a camper, junk, parked cars, garages off the alley. At eye level, 30 and 38 still show wide plain lawns with a few things set apart. |
| Distinct districts | 3 | Mill Street's flat-roofed brick (12, 24) and the frame houses (20, 33 to 40) differ by building type, and the walk-ups across Tanner (20, 21) are a third grain. All of it shares one street section, one sidewalk and one kerb, so the districts differ mainly by building type. |
| Edges | 3 | A single block has no town edge in view. The block's own edges (Mill Street backs, the ruin, the coal-shed wall on Garrow in 22) are believable. The far edges are lost in fog in every eye-level frame. |
| Shows its losses | 4 | The ruin's back wall standing over a rubble heap (26), the gaps on Mill Street (24, 03), FOR RENT boards (21, 34, 39), the vacant double on Court. You can tell what left and roughly when. But 39, written as "grass knee-high", is mown on screen. |
| Works at eye level | 3 | The streets are believable, and fences hide and reveal well in 17, 32 and 38. But every street and alley view ends in fog, not on a building or the hill. 31 is all fence. The front-yard terrace in 39 is visibly torn, and the warped roofs read as broken meshes. |
| Serves the game | 4 | The barber's porch with chairs (33) is a place people gather. The tall board fences and the two alleys give a back route next to the public front route, so the choice of route is a choice about who sees you. Porches face the sidewalk at speaking distance. |

**Average: 32 / 9 = 3.56. RETURN.** Nothing is below 3, and has a reason, filled and serves the game are each 4, but the average is under 4.

### The playbook's three questions

1. **"Point at any bend, gap or block. Why is it like that?"** The 9.5 m gap at lot 327 is the 1979 burger franchise that never came: a pad and a pole stump. The heap behind the standing wall at 321 is the furniture store whose roof came in under snow in February 2001. The Cut exists because the company surveyor's L3 grid had back alleys. The answer always traces to a layer, so this passes. But the evenness of the Tanner row (same setback, same wall, same steps) has no cause beyond the generator.
2. **"Close the map. Draw the town."** Yes, for the block: Mill Street along the top with the Annex and its car park; the Annex Alley behind the shops; the Cut running south from it; Water Alley crossing east to west; Garrow on the west with the coal-shed wall opposite; Court on the east; Tanner on the south with the brick walk-ups opposite and Sunny's market at the corner.
3. **"Pick two locals who know each other. Trace how each gets home. Where could they meet, and where could one avoid the other?"** Tyler (the fryer, flats at the Garrow end of Mill Street, -86, 6.5) and Elena (library, flats at 84, -6.5) both use Mill Street. They meet on its sidewalk by the laundromat and the bus stop, which are on the way for both. Elena can avoid the diner's frontage by walking the Annex Alley behind the south-side shops, which leaves the diner's windows out of sight. Tyler can avoid Mill Street altogether by going down Garrow and through the Cut and Water Alley, where the board fences hide him from the porches. Mill Street is the public route, and the alleys are the back routes, seen only by whoever is in a back yard. Note that neither of them lives in this block, so it is a through-route for both, not a home ground.

### EVALUATION.md general rubric

| Dimension | Score | Why |
| --- | --- | --- |
| True to the pegs | 3 | The right kind of thing, a generic version (see above). |
| Lived in | 3 | The alley ruts, worn yard paths and the car on blocks are wear where use would put it. But the houses look freshly painted, the sidewalks are clean slabs of one grey with evenly scattered leaf decals, and the moss and stains on the walls are applied evenly. |
| Irregular | 3 | The houses differ in height, colour and porch, but the block reads as an obvious pattern: square block, ruled alleys, the same front recipe, cone tufts in rows. |
| Specific | 4 | At least six households can be named from the sidewalk: the barber (33), Walt's antlers (37), the chicken plant dish (36), Marge's hutches (38), Rose's alterations board and Madonna (40), the FOR RENT house (39). The radio (35) and the firewood (34, still a striped block) do not read. |
| Reads in play | 3 | Fine but unremarkable at walking pace. Nothing at the end of a view makes you slow down, because fog closes every view. |
| Of the era | 4 | Low-poly, flat light, desaturated, 256-pixel look. The kit cars are over-detailed beside the houses, and the hexagonal shrubs are too crude even for 2008. |
| Serves the game | 4 | The porches, the barber's chairs and the back routes give reasons to seek someone out or to avoid them. |

**Average: 24 / 7 = 3.43.** Lived in is 3, under the 4 that a job with a story line needs.

## 3. The extra pilot question

"Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"

**Yes, on "too straight" and "too neat", though no longer on "dead" or "hollow".** From the air (01, 02, 04) it now looks like a real block. At eye level, where Jov will see it, the first things in 20, 21, 27 and 36 are a dead-straight clean sidewalk, a ruler kerb, and the same terrace-and-steps unit at every house, running into white fog. Jov's words "plane geometry" and "too neat" fit the sidewalks, walls and alleys. "Boring" is only partly fair now, because of the households, but those need the player to stop at a house before they show.

## 4. Defects, most serious first

| # | Defect | Where | What to change | Blocks roll-out? |
| --- | --- | --- | --- | --- |
| 1 | **The fronts are still one recipe.** 17 of 18 house lots stand on a retaining wall (only 313 has `terrace: false`). The wall types now vary (ties, brick, stone, block, concrete), but every one has the same height range, the same notched steps and the same cone tuft. | 21, 27, 34, 36, 39, 40; `terrace()` in `build_lots.py`, `wall` in `lots_by_hand.json` | Give at least six lots no wall: a grass bank down to the sidewalk, a bare worn slope with a dirt path, a front pushed out to the sidewalk line. On walled lots, let one wall lean, one lose its cap for a run, one be half the height. Vary steps: a single step, timber steps, none. | **Blocks.** It would be copied to every residential block. |
| 2 | **Torn terrace ends and warped roofs.** The wall at the right of 39 shows grass texture running down the wall face in a diagonal shard, and the wall end is cut at an angle. Several roofs have a wavy ridge that reads as a broken mesh rather than a sag: the house on the Cut (13, 14), the white house on Tanner (20), the house at the back of 30, the cottage in 37 and the one in 38. 13 also still has a dark flat eave roof under the sagging roof. | 39 (lot 329); 13, 14, 20, 30, 37, 38 | Fix the terrace end geometry and UVs in `terrace()`. Limit the sag to one or two houses and make it a straight drop at the middle of the ridge, not a wave. Remove the doubled eave on 13 (pass it to the house thread if it is theirs). | **Blocks** (the geometry fault repeats on every terrace end). |
| 3 | **The sidewalks and kerbs are new and ruled.** Equal clean slabs of one light grey, a perfect kerb, no heave, no patch, no weeds in joints, on every street. | 20, 21, 22, 23, 27, 28, 33, 34, 36 | Heave and crack one slab in five near trees, patch some with asphalt, let grass grow in the joints, darken the slab colour and vary it per lot, break the kerb at driveways, and let the kerb sink in places. | **Blocks.** It is the first thing in every street frame and it is Jov's "too neat". |
| 4 | **Every view closes on fog, and the alleys are ruled corridors.** No eye-level view ends on a building, a tree over the lane, the hill or a landmark. The Cut and Water Alley are single straight lines with parallel fences (13 to 16 are the same picture). | 10, 11, 13 to 16, 20 to 22, 27, 28 | Fog distance belongs to the look thread. What the map controls: put something near at each alley end (a garage built across the end of the Cut, a tree hanging over the lane, a leaning pole), set fences back from the alley by different amounts, widen the alley at one garage apron. | **Blocks** (part of the map's eye-level job). |
| 5 | **Repeated cladding and props.** The pale block cladding with random light blocks is on about half the houses. The faceted hexagonal shrubs are copies (33, 35, 40), and the same cone-shaped grass tufts stand in rows (10, 11, 27, 36, 39). | 17, 25, 32, 34, 35, 38, 40; 33, 35, 40; 10, 11, 27, 36, 39 | Keep the block cladding to two houses in the block, and use insul-brick, asbestos shingle and plain siding for the rest. Replace the hexagonal shrubs with ragged, uneven ones or remove them. Vary the tuft size and spacing, and put tufts only where mowing does not reach: against fences and walls, at post bases. | **Blocks** (cheap, and it would multiply). |
| 6 | **The vacant double does not look vacant.** Lot 329 is written as "grass knee-high"; on screen it is mown, with the same tufts as its neighbours. | 39 | Long grass across the whole front, leaves heaped against the porch, a closed blind, the shut-off notice on the door, flyers on the step. | Fix during roll-out. |
| 7 | **The ruin is still a stage flat on lawn.** One free-standing brick wall with saplings behind it, on mown grass, with small cone heaps. | 26 (lot 321) | Bond the wall to 322's side wall as a party wall with the ghost of a floor line; replace the lawn with broken slab, flat-topped brick heaps and knee-high scrub. | Fix during roll-out, early. It is the block's main loss. |
| 8 | **Over the fence, still fence.** 31 is filled by a 2 m board fence; the shot shows nothing behind it. | 31 | Lower a section, add a gate or gap, or move the camera so it sees a yard over the top as the shot's name promises. | Fix during roll-out. |
| 9 | **Two households still do not read.** The Mendozas' radio is not visible as a radio (35); Dale's firewood is a striped block, not stacked split wood (34). The red box in Marge's yard is unexplained (38). | 34 (306), 35 (308), 38 (313) | A boombox on the porch rail with a cord to the window; a face cord of split logs with a tarp over half; name or remove the red box. | Fix during roll-out. |
| 10 | **Cars eat the budget.** About 120k of 297k block triangles are kit cars at about 7,000 each. | `triangles.txt`; 20, 21, 25 | Set a per-block budget; use a low-LOD car set or decimate the kit cars to about 1,500. | Blocks before roll-out (process, cheap). |
| 11 | **Blank white street-name plates.** | 33, 34, 37, 39 | Belongs to the street-furniture thread. Noted only. | Not this job. |
| 12 | **No people or traffic; fog density and far landmarks.** | all | Residents, traffic and the look thread. Noted only. | Not this job. |

**BEST THING:** the households that read from the sidewalk. Joe Pavlik's "HAIRCUTS $5 WALK IN" board with the barber pole and porch chairs (33), Walt Hornick's antlers now large over the door (37), the dish on the chicken plant house (36), and Rose Galati's alterations board beside the Madonna shell (40). A passer-by learns who lives there and has a reason to knock. Copy this method, one telling thing per household at the sidewalk, to every block. The hedge on 309 (32) is now one uneven mass and should also be kept.

**COMPARED WITH GOLD:** there is no gold yet. Against the before shots (00, 20) it is far better in every frame: the hollow middle and the walk-up corridor are gone. Against peg 08 it has the right street section and porches, but not the varied fronts, the worn sidewalks or the hill closing the street. Against peg 04 it has the garages, sheds and worn backs, but the houses are too spread out and the lawns too clean.

## 5. The earlier blocking defects

Checked against evaluation H (eighth build), after scoring.

| H's defect | Now | Evidence |
| --- | --- | --- |
| H1: the fronts are one recipe | **Partly fixed.** Wall materials now vary (ties, brick, stone, block, concrete), the shrub pairs are mostly gone (several lots have 0 or 1), and 313 and 315 have no terrace. But 17 of 18 lots still have a wall with notched steps, and in 21, 27 and 36 it still reads as one recipe. | `lots_by_hand.json`; 21, 27, 36 |
| H2: every view closes on fog | **Not fixed.** Partly the look thread's; the map has still put nothing near at the alley ends. | 10, 11, 13 to 16, 20 to 22 |
| H3: nothing is alive | **Not fixed.** Out of this job; noted. | all |
| H4: households do not read | **Mostly fixed.** The dish (36), the antlers (37) and the hutches on legs (38) now read. The radio (35) and the firewood (34) still do not, and the red box at 38 is still there. | 34 to 38 |
| H5: the alleys are ruled corridors | **Partly fixed.** The surfaces now have two ruts with grass between and fences of mixed kinds. The geometry is still one straight line per alley, and 13 to 16 are still the same picture. | 13 to 16 |
| H6: over the fence, still fence | **Not fixed.** | 31 |
| H7: the ruin is a stage flat | **Not fixed.** | 26 |
| H8: the vacant double; torn terrace | **Not fixed.** Still mown, and the tear at the right of 39 is still there. | 39 |
| H9: the hedge is faceted clumps | **Fixed.** One continuous uneven hedge in 32. The foundation shrubs elsewhere are still hexagonal (33, 35, 40). | 32 |
| H10: repeated props and cladding | **Partly fixed.** Only 311 has a cooler in the data. The pale block cladding is still on about half the houses. The Tanner row in 00 still has near-equal footprints, with only 313 and 314 set back 2 m. | `lots_by_hand.json`; 00, 25, 32, 34, 35, 38, 40 |
| H11: doubled roof on The Cut | **Not fixed.** | 13 |
| H12: cars eat the budget | **Not fixed.** 297k against 312k in the eighth build; the cars are unchanged. | `triangles.txt` |
| H13: blank street plates | Not this job. | 33, 34, 37, 39 |

**Summary of the change:** since the eighth build, the households have improved most (three of the five that did not read now do), and the hedge is fixed. The fronts have been loosened at the level of materials, but not of form. The things H marked as blocking roll-out and the map controls (the front recipe, the torn terrace, the ruled alleys with nothing at their ends, the cladding) are mostly still there. Three builds later the scores have barely moved (H: 3.67 and 3.43; J: 3.56 and 3.43). Small fixes per build are no longer raising the score. That is the sign EVALUATION.md describes, so this goes to the lead for a different approach to the street fronts and sidewalks, not another round of fixes.
