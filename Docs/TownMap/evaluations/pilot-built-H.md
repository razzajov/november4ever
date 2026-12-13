# Pilot block, built: evaluation H (eighth build)

JOB: town map / pilot block, built in Unity: the Annex block, south of Mill Street, from Garrow Street to Court Street (x -98..-4.5, z -114..-7.5).
EVALUATOR: H, working alone. I scored every row before reading any earlier evaluation. After scoring I read E only, to check which of its defects are fixed. I did not read F or G, and read only the headings of C.
DATE: 2026-12-13
BUILD: commit a0c7978 on claude/project-thread-n9mpf2. The code and data are as at 36e5ca6; a0c7978 changes only shots and the text evidence (checked with `git diff --stat 36e5ca6 a0c7978`).

EVIDENCE:
- All 33 after shots in `Docs/TownMap/pilot/after/`, from the fixed cameras in overcast fog (00 to 04 from the air, 10 to 40 at eye level), and the before shots 00 and 20 for comparison. Cameras frozen since the seventh build except 37, 38 and 40, which were moved off parked cars.
- `pilot.txt`, `verify.txt`, `warnings.txt`, `console.txt`, `simcli.txt`, `triangles.txt`, `van_04.txt`, `mill-street-lots.md`.
- Data: `harlan_mills_lots.json` (26 lots, 105 fence runs, 85 trees, 3 alleys) and `lots_by_hand.json` (18 households and the ruin lot). I counted fence run lengths, yard things, terrace lifts and open ground from it.
- Pegs: `04_johnsonburg-blocks-and-alleys`, `08_westernport-street-in-snow` and `pegs.md`.

I took no shots of my own, ran no Unity build and saw no video. All judgement is on the fixed cameras' stills.

VERDICT: **RETURN, to the lead.** The playbook average is 3.67 and the EVALUATION.md average is 3.43, both under 4, and lived in is 3 where a job with a story line needs 4. This is a clear step up from the sixth build: fence runs are broken into owner lengths, garages and wash lines are down to half the yards, the terraces now rise with three and four steps, and for the first time several households can be read from the sidewalk (the barber's sign and pole, the firewood sign, the alterations board, the Madonna shell). But the street fronts have become a new pattern of their own: the same block retaining wall, the same notched steps and the same pair of faceted shrubs at almost every house. Every street and alley still closes on white fog, nothing in any frame moves or is lit, and several of the written households still do not read. This pilot has failed more than twice, so by EVALUATION.md it goes to the lead for a decision, not to a ninth polish.

---

## 1. Hard checks that can be judged on a built block

| Check | Result | Evidence |
| --- | --- | --- |
| Every square metre is a lot, a street or a named open space | **PASS** | 00: 26 lots and 3 alleys, every piece of ground in use. The large gravel at top left of 00 belongs to the Mill Street lots and the two gap lots (323, 327) used as parking. |
| No bare ground more than 10 m across, outside named open spaces | **PASS** | `open_m` is at most 6.5 m (lot 316). |
| Every bend, jog, dead end and gap tagged with its layer | **PASS** | The block has no bends. The Mill Street gaps keep year and cause in `mill-street-lots.md`; the ruin (321) has a cause in `lots_by_hand.json` ("Kostecki's Hardware burned in March 1998"). Note that `mill-street-lots.md` dates lot 321 to 2001 and 323 to 1998, while `lots_by_hand.json` dates 321's fire to 1998. One of the two is wrong. |
| Trees and ground drawn as layers | **PASS** | 85 trees, weed species in yards, fruit trees kept by households; ground layers per lot including worn paths, dirt at back steps and alley ruts. |
| Before and after at one scale, plus close-up | **PASS** | 22 matched pairs; 26 to 28 and 33 to 40 are new cameras without a before. |
| Anchors unmoved and reachable | **PASS** | `verify.txt`: 196 anchors, RESULT: PASS. Alleys PathComplete at 117, 137 and 159 m from the diner door. |
| Compiles, no console errors | **PASS** | `console.txt`: 0 "error CS". The only error line is Unity licensing; both runs exited 0. |
| Simulation unaffected | **PASS** | `simcli.txt`: 422 passed, 0 failed, on 36e5ca6, which is the code of the shot build. |
| Mill Street lot widths agreed with the shop-front thread | **PARTIAL** | The worker's own table agrees with PR 34's numbers. There is still no line from that thread. |
| (gate 1) Dead-straight lines | **FAIL in spirit** | Fence runs are now short (longest 13.2 m apart from the 27.2 m hedge on 309; none over 30 m), which fixes the worst of it. But each alley is still one ruled line about 106 m long with its fences parallel to it (13, 14, 15, 16 are four near-identical vanishing-point frames), every kerb is a single straight line, and every house is square to its street. |
| (gate 1) Repetition | **FAIL** | A retaining wall on 16 of 18 house lots, nearly all reading as the same grey block wall with the same notched steps (20, 21, 27, 33, 34, 35, 36, 37, 39, 40). The same faceted green shrub stands either side of the door at most fronts (33, 34, 35, 37, 40). A red cooler sits on four porches (27, 36, 37, and 35 by the steps). The light grey block cladding with random pale blocks covers at least eight houses (25, 32, 34, 35, 37, 38, 40). |
| (gate 1) Life on the street | **FAIL** | Zero people and zero moving things in 33 frames. No chimney smoke, even at Dale Kostelnik's (306), who heats with wood. No lit window or porch light, even at Helen Dudash's (309), whose porch light is "on all night". |
| Triangle budget | **FLAG** | The block is now measured (311,891 at LOD0, with a category split), which is new and useful. There is still no budget, and 39% of the block is kit cars at about 7,000 triangles each. |

## 2. Rubric (playbook part 9)

| Dimension | Score | Evidence |
| --- | --- | --- |
| Has a reason | 4 | Almost everything on the lots traces to a written household: the barber's sign and chairs (317, shot 33), the firewood sign (306, 34), the alterations board and Madonna shell (316, 40), the FOR RENT signs on the landlord's doubles (307, 329), the ruin (321, 26). What still has no reason beyond the generator is the identical terrace and shrub pair on nearly every front, and the even rhythm of the Tanner row in 00. |
| True to the pegs | 3 | Beside peg 08 the street section is right (low wall, steps, yard, porch, poles), and beside peg 04 the plan now has garages, sheds and worn paths at the backs. But peg 08's street closes on a wooded hill and a tower, its walls and porches differ house to house, and its shrubs are ragged. Here every street ends in white fog, the fronts are one recipe, and the shrubs are green crystals. A plausible town, not one that would pass beside the photo. |
| Learnable | 4 | 03 reads in one look: shops and Annex, car park, Annex Alley, side houses split by The Cut, Water Alley, the Tanner row. The barber's sign and the firewood sign now give a stranger something to be directed by. The Cut and Water Alley (13 to 16) are still hard to tell apart at eye level, and no street view at eye level shows a landmark. |
| Filled | 4 | Every piece of 00 is someone's and differently used: car on blocks, coop, hutches, gardens, camper, tarps, junk, worn paths. Garages are down to 9 of 18 yards and wash lines to 7. The Mill Street backs (12) are still mostly bare gravel and a clean concrete pad. |
| Distinct districts | 4 | The flat-roofed brick and gravel backs of Mill Street (03, 12, 24) are plainly apart from the porched houses (20, 33 to 40). Garrow (22, 33) and Court (23, 28, 39) still look alike. |
| Edges (the block's four faces) | 3 | Tanner is the front, Mill Street the shop face. Garrow and Court are both house sides, a board fence and a block wall. From the air (01) the town beyond the block ends on flat mown green with no hill, which is outside this job but is what every long view at eye level runs into. |
| Shows its losses | 4 | Mill Street's teeth read in 03 and 24 (FOR LEASE, a gap parked on). The ruin (26) now has rubble heaps and saplings on its parapet. The empty double (329, 39) and FOR RENT boards (21, 34) show who left. But the ruin is still one free-standing wall on mown lawn, and 329's "knee-high grass" is the same short lawn as its neighbours. |
| Works at eye level | 3 | 04, 17, 30 and 32 are good: worn ground, garages, a garden bed, a gate in a hedge. 33, 34 and 40 now say who lives there. But 31 is still a frame filled by a 2 m fence, every street and alley view (10, 11, 13 to 16, 20 to 22, 27, 28) closes on fog with nothing in it, and walking the fronts gives the same wall, steps and shrubs at each house. |
| Serves the game | 4 | The block now gives the player reasons to stop: the barber's porch with chairs where men wait (33), firewood for sale (34), the alterations card (40). The back route (Annex Alley, The Cut, Water Alley) is seen only from the yards and the shop backs; the front route passes the barber's porch, which is a witness. No one is on that porch in any frame, and the radio, the hutches and the satellite dish still do not read. |

**Average: 33 / 9 = 3.67. RETURN.** Nothing is below 3, and has a reason, filled and serves the game are each 4, but the average is under 4.

EVALUATION.md general rubric, for the extra pilot bar:

| Dimension | Score | Why |
| --- | --- | --- |
| True to the pegs | 3 | Right kind of street, generic version: the fronts are one recipe and no view closes on hill, stack or tower as in pegs 07 and 08. |
| Lived in | 3 | The backs carry wear where use puts it (ruts, dirt at back steps, tarps, junk, a worn path to the garden). The fronts have stains and moss now, but evenly: every wall has the same staining, the sidewalks are clean slabs with the same leaf decals, the vacant lot's grass is mown, and nothing is lit or smoking. |
| Irregular | 3 | Varied but in an obvious pattern: wall, notched steps, two shrubs, porch, at nearly every house; alleys and kerbs ruled; houses square to the street. |
| Specific | 4 | Several frames now say one person: the barber (33), the firewood seller (34), the seamstress with the Madonna shell (40), the landlord's FOR RENT doubles. The Mendozas' radio (35), Marge Kovac's grandson's hutches (38) and the chicken plant men's dish (36) still do not read. |
| Reads in play | 3 | Fine but unremarkable at walking pace in fog. Nothing makes the player slow down except the barber's sign. |
| Of the era | 4 | Low-poly, flat light, desaturated, fog right. Out of place: the kit cars are far more detailed than the houses, and the faceted shrubs read as crystals. |
| Serves the game | 4 | As above. |

**Average: 24 / 7 = 3.43.** Lived in is 3, under the 4 a job with a story line needs.

### The playbook's three questions

1. **"Point at any bend, gap or block. Why is it like that?"** For the lots, the Mill Street gaps, the ruin and most yards, there is a written answer. For the identical retaining wall and shrub pair at almost every front, the ruled alleys and the even spacing of the Tanner row in 00, the honest answer is still "that is what the generator does".
2. **"Close the map. Draw the town."** For this block, yes: Mill Street shops and the Annex on the north, the paved Annex Alley behind them, The Cut running south between the side houses, Water Alley across, the Tanner row facing south, Garrow on the west and Court on the east.
3. **"Two locals who know each other."** Dale Kostelnik (306, Tanner) and Joe Pavlik (317, Garrow), both millwrights laid off in 2003. Dale walks to the barber openly along Tanner and up Garrow, past Walt Hornick's antlers (318), and is seen by everyone on Joe's porch. If Dale wants to avoid Joe (say, after Joe's prices went up or a loan went unpaid), he goes out his back gate into Water Alley and up The Cut to Mill Street, seen only from back yards and the Annex car park. They would meet by chance at the head of The Cut on Annex Alley, behind the Annex, or on Joe's porch. That is a real answer on paper. No frame shows anyone in either place.

## 3. The extra pilot question

> "Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"

**Yes for "too neat" and "too straight", less so for "flat" and "dead".** Jov would probably call 04, 17 and 32 good back yards. Walking the fronts (20, 27, 33 to 37, 40) Jov would see the same grey block wall, the same notched steps and the same two crystal shrubs at nearly every house, on sidewalks of clean equal slabs, and call it too neat. The alleys (13 to 16) are four versions of one ruled corridor into fog: too straight. Boxy: the firewood stack (34) is a striped cube, the hutches (38) sit beside a red box with red spikes I could not name, the ruin (26) is one slab. Flat is mostly fixed on the fronts (lifts 0.2 to 0.95 m with steps), though back yards are still level.

## 4. Defects, most serious first

| # | Defect | Where | What to change | Blocks roll-out? |
| --- | --- | --- | --- | --- |
| 1 | **The fronts are one recipe.** Retaining wall on 16 of 18 house lots, nearly all reading as the same pale block wall with notched steps, with the same faceted shrub either side of the door. | 20, 21, 27, 33, 34, 35, 36, 37, 39, 40; `terrace()` in `build_lots.py`, `shrubs` in `lots_by_hand.json` | Let at least a third of the lots have no wall: a grass bank down to the sidewalk, a bare dirt slope, a railroad-tie edge, a wall of a different height that leans or has lost its cap. Vary steps (concrete, timber, none, a worn path up the bank). Drop foundation shrubs from most lots and make the rest ragged, overgrown or dead, never a symmetric pair. | **Blocks.** It would be copied to every residential block, and it is Jov's "too neat". |
| 2 | **Every view closes on fog.** No street or alley view at eye level ends on a hill, the stack, the church tower or the water tower, though all exist in 01 and 02. | 10, 11, 13 to 16, 20, 21, 22, 27, 28 | Raise fog distance or give distant landmarks and the hillside a fog-proof silhouette so the hill and stack show grey at the end of Tanner and Garrow, as in pegs 07 and 08. Close each alley on something near: a garage across the end, a leaning pole, a tree over the lane. | **Blocks.** Playbook part 4 asks for landmarks closing street views; none do at eye level. |
| 3 | **Nothing is alive.** No person, moving thing, smoke or light in 33 frames, including on the barber's porch, at the wood stove house and at the house whose porch light is on all night. | 33 (317), 34 (306), 309 (no shot); all frames | Put at least two locals on fixed schedules in shot (men waiting on 317's porch at the shot hour), smoke from 306's chimney, 309's porch light lit, a curtain moving or a TV glow at one window. | **Blocks.** The life-on-the-street check fails, and serves the game depends on it. |
| 4 | **Several households still do not read.** The Mendozas' radio is not visible; the dish on the chicken plant house is a black disc on the wall; the hutches are two small cages beside a red box with red spikes; the firewood stack is a striped cube; the antlers are two thin outlines on the gable. | 35 (308), 36 (311), 38 (313), 34 (306), 37 (318) | A boombox on the porch rail with a cord to the window; the dish on a pole or the porch roof, angled; hutches as a run of three wire-fronted boxes on legs, with the red object either named or removed; firewood as stacked split logs with a tarp; antlers bigger, darker, over the door. | **Blocks.** Specific is the job's reason to exist. |
| 5 | **The alleys are ruled corridors.** Each alley is one straight line, about 106 m, with fences parallel; 13, 14, 15 and 16 are the same picture. Water Alley's right side in 16 still reads as one level board wall. | 13 to 16; alley geometry in `harlan_mills_lots.json` | Let fences stand off the alley by different amounts, a garage pushed to the alley edge, a widening where people turn, a puddle in a rut, a lower or missing fence section in 16, a pole that leans. | **Blocks.** Asked for in every round. |
| 6 | **Over the fence, still fence.** 31 is filled by a 2 m board fence. | 31 | Lower a section, add a gap or gate, or re-aim the camera so the player sees a yard over the top as the shot's name promises. | Fix during roll-out; it is one camera and one fence. |
| 7 | **The ruin is a stage flat on lawn.** One free-standing brick wall with saplings on top, on mown grass with small cone-shaped heaps that read as teeth or traffic cones. | 26 (lot 321) | Bond the wall to lot 322's side so it reads as a party wall; replace the lawn with broken slab, brick heaps with flat tops, knee-high scrub and an ailanthus. Fix the 1998 against 2001 date clash between `mill-street-lots.md` and `lots_by_hand.json`. | Fix during roll-out, early: it is the block's main loss. |
| 8 | **The vacant double does not look vacant, and its terrace is torn.** "Grass knee-high" in the data, mown on screen; the retaining wall at the right of 39 has a diagonal tear where the grass texture runs down the wall face and the wall end is cut at an angle. | 39 (lot 329), and the wall ends in 40 | Long grass and leaves on 329, a closed blind, mail on the step. Fix the terrace end geometry and UVs in `terrace()`. | **Blocks** (the geometry fault would repeat on every terrace end). |
| 9 | **The clipped hedge is still faceted clumps.** Now two colours of the same clump in a row. | 32 (lot 309) | One continuous lumpy mass with an uneven top, or overlapping clumps of mixed size with a gap. | Fix during roll-out (town-wide). |
| 10 | **Repeated props and cladding.** A red cooler on four porches; the pale block cladding with random light blocks on at least eight houses; the Tanner row in 00 has near-equal footprints and setbacks. | 27, 35, 36, 37 (cooler); 25, 32, 34, 35, 37, 38, 40 (cladding); 00 bottom row | One cooler at most per block. Cut the block cladding to two houses and use insul-brick, asbestos shingle and plain siding for the rest. Push one Tanner house forward to the sidewalk and leave one gap or double wide lot. | **Blocks** (cheap, and it would multiply). |
| 11 | **Doubled roof on The Cut.** A sagging ridge with chimney above a flat dark eave roof. | 13 (right) | Check whether a wing is drawn onto the alley house or the sag clips. Pass to the house thread. | Out of scope; report it again. |
| 12 | **Cars eat the budget.** 39% of the block's triangles are kit cars at about 7,000 each, more detailed than the houses beside them. | `triangles.txt`; 20, 21, 25 | Set a per-block budget; use a low-LOD car set or decimate the kit cars to about 1,500. | Blocks before roll-out (process, cheap). |
| 13 | **Blank white street-name plates.** | 33, 34, 37, 39 | Belongs to the street-furniture thread. Noted only. | Not this job. |

**BEST THING:** the household signs at the sidewalk. Joe Pavlik's "HAIRCUTS $5 WALK IN" board with the barber pole by the door (33) and Rose Galati's alterations board beside the Madonna shell (40) are the first frames in eight builds where a stranger walking by learns who lives there and has a reason to knock. That method, one large telling thing per household at the sidewalk, should be copied to every block.

**COMPARED WITH GOLD:** there is no gold yet. Against the before shots (00, 20) it is far better in every frame. Against peg 08 it has the right street section and porches but not the closing hill, the varied fronts or the ragged shrubs. Against peg 04 it now has the garages, sheds and worn backs, but the house row is too even.

## 5. The earlier blocking defects

Checked against evaluation E (sixth build), after scoring.

| E's defect | Now | Evidence |
| --- | --- | --- |
| E1: households do not read at eye level | **Partly fixed.** The barber (33), firewood sign (34), alterations board and Madonna (40), FOR RENT boards (21, 34) and ladders (36, at 312 next door) now read. The radio (35), dish (36), hutches (38) and antlers (37) still do not, or only barely. Eight household cameras were added, as E asked. | 33 to 40 |
| E2: alleys untouched; octagon patches; 44.65 m level fence; views close on nothing | **Partly fixed.** Annex Alley's patches are now ragged dark patches along the ruts (10, 11). No fence run is over 13.2 m except the hedge. But the alleys are still ruled and every alley view still ends in fog, and 16's right side still reads as one level board wall. | 10, 11, 13 to 16; fence data |
| E3: fronts are new concrete | **Partly fixed.** Walls now carry stains and moss and some caps are cracked (27, 39, 40). The wear is even, the sidewalks are still clean equal slabs, and the walls are one recipe (defect 1 above). | 27, 33 to 40 |
| E4: terraces do not follow the ground | **Mostly fixed on the fronts.** Lifts are 0.2 to 0.95 m with three or four steps on the high lots (35, 39, 40). Back yards are still level. | `lift` values; 35, 39, 40 |
| E5: clipped hedge is blocks | **Not fixed.** Now two colours of the same clump. | 32 |
| E6: yard recipe repeats (garage 14 of 18, wash line 11 of 18) | **Fixed.** Garages on 9 lots, wash lines on 7; the renters and the chicken plant men have none. | `harlan_mills_lots.json`; 00 |
| E7: the ruin is a stage flat | **Partly fixed.** Rubble heaps and saplings on the parapet added. Still free-standing on mown lawn, not bonded to 322. | 26 |
| E8: over the fence, still fence; trunk through fence top | **Partly fixed.** The trunk is gone. The frame is still all fence. | 31 |
| E9: trees fork evenly | **Not fixed.** Even two-way forks still dominate. | 15 (right), 26, 30 |
| E10: doubled roof on lot 317's alley house | **Not fixed.** | 13 |
| E11: no budget; cameras moved by the maker; 24 lost the gaps | **Partly fixed.** Cameras frozen since the seventh build except 37, 38 and 40, moved off parked cars for a stated reason. 24 again shows the Mill Street gaps. The block is now measured, but there is still no budget. | `triangles.txt`; 24 |

**Summary of the change:** the eighth build fixed most of what E said about the yards (recipe, fence runs, terrace height) and made the first readable households. It did not touch the clipped hedge, the trees, the doubled roof or the view ends, and its fix for the fronts became a new repeated pattern. The block now fails mainly on three things a player sees in the first minute: the same front at every house, fog where a hill should be, and nobody home.
