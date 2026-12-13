# Pilot block, built: evaluation C

JOB: town map / pilot block, built in Unity: the Annex block, south of Mill Street, from Garrow Street to Court Street (x -98..-4.5, z -114..-7.5).
EVALUATOR: C, working alone. I scored the photographs before reading evaluations A and B.
DATE: 2026-12-13

EVIDENCE:
- All 22 after shots in `Docs/TownMap/pilot/after/`, plus `pilot.txt`.
- 7 before shots from the same cameras: 00, 01, 10, 20, 22, 24, 32.
- `verify.txt`, `warnings.txt`, `console.txt`, `simcli.txt`, `mill-street-lots.md`.
- The drawing: `before_after_pilot_block.png` and `layers.md`.
- `harlan_mills_lots.json`: 26 lots, 81 fence runs, 82 trees, 3 alleys.
- The code: `LotFences.cs` (the hedge builder), and how `ruts` is defined in `TownGenerator.Lots.cs` and `build_lots.py`.
- Pegs 04 (Johnsonburg blocks and alleys) and 08 (Westernport street).

I took no shots of my own, ran no Unity build and saw no video. All judgement is on the worker's stills from the fixed cameras. I measured bare ground and fence runs myself from the lots file.

VERDICT: **FAIL. Return, and escalate to the lead.** The rubric average is 3.56, under the pass line of 4. This is the second time a build of this pilot has failed. EVALUATION.md says that a pilot that fails twice goes back to the lead for a different approach, not a third polish.

---

## 1. Hard checks that can be judged on a built block

| Check | Result | Evidence |
| --- | --- | --- |
| Every square metre is a lot, a street or a named open space | **PASS** | I sampled the block every 0.5 m. The 26 lots and 3 alleys cover it with no gaps, except 150 m² at x -52..-39.5, z -19.5..-7.5. That piece is the Annex car park, a named place (anchor `annex_car_park`, the asphalt with three cars in 00 and 03). |
| No bare ground more than 10 m across, outside named open spaces | **PASS** | My own largest-empty-circle estimate, counting buildings, wings, yard things and tree trunks, is 7.3 m at most (lot 331), then 7.0 m (lots 315, 316, 318). The worker's figures (`open_m`, at most 6.5) are a little lower, but both are well under 10 m. Lot 316 in 30 still reads as a broad, even lawn at eye level. |
| Every bend, jog, dead end and gap tagged with its layer | **PASS (in the plan)** | Each Mill Street gap has a ruin or loss with its own ground: 321 has a back wall, hoarding and rubble; 323 has tile showing through the gravel; 327 has a pad and a sign-pole stump. The `event` and `lost_year` fields stay in `harlan_mills.json`. The lots file does not carry them. |
| Trees and ground surfaces drawn as layers | **PASS** | 82 trees by species, following neglect: 37 ailanthus, 21 mulberry, 9 sumac and 8 box elder. Ground is layered per lot: lawn, rough grass, worn, dirt, ruts, beds, walks, tile, pads. |
| Before and after at one scale, plus a one-block close-up | **PASS** | `before_after_pilot_block.png`, plus 22 matched camera pairs. |
| Anchors unmoved and reachable; walk times | **PASS** | `verify.txt` reports 196 anchors and RESULT: PASS. All three alleys are PathComplete (117, 137 and 159 m from the diner door). |
| Compiles, no console errors | **PASS** | `console.txt`: 0 C# compile errors. The only error line is Unity licensing failing to refresh its token, and the runs exited 0. |
| Simulation tests pass | **PARTIAL** | 422 passed and 0 failed, but on the **third** pilot checkout (650c2db). The photographs come from the fourth run. Rerun on the checkout that is shot. |
| Mill Street lot widths agreed with the shop-front thread | **PARTIAL** | `mill-street-lots.md` shows the widths (6 to 9.5 m filler, gaps kept, at least 3 m clear behind each back wall) against that thread's numbers. It is the worker's own table, not a confirmation from the thread. |
| Dead-straight lines (EVALUATION gate 1) | **FAIL in spirit** | Kerbs and both long alleys run the full block straight. `layers.md` accounts for that: one surveyor, one summer. It does not account for the fences: five fence runs are each one straight line of 42 to 45 m (lot 315: 44.6 m; 330: 44.0; 331: 42.8; 317: 42.3 twice). Shot 16 (right side) shows one of them as a level, unbroken wall of boards down the alley. |
| Repetition within sight (EVALUATION gate 1) | **FAIL** | 11 of the 18 house lots have a wash line, 13 of the 18 have a garage on the alley, and 5 lots have woodpiles (8 piles). In 00 nearly every middle yard has the same worn path from the back door to the alley. One tree model with even, binary forks shows in 15, 17 and 31. Four households are "laid-off millwright, heats with wood" (306, 310, 317, 331). |
| Triangle budget | **FLAG** | `pilot.txt`/`verify.txt` against `before/pilot.txt`: 4,866,287 to 5,295,776 triangles, which is +429,489 for one block, about 16.5k per lot. No budget is stated, and it must be set before the block is copied about 20 times. |

## 2. Rubric (playbook part 9)

| Dimension | Score | Evidence |
| --- | --- | --- |
| Has a reason | 4 | In 03 the 1979 burger lot (327) shows as a gravel gap with its pole stump, beside the Annex car park. In 04 and 17 the yard things follow the household: the roofer's truck and ladders (312), hutches (313), the coop (314), the camper (318). But the same wash line, garage and path recipe in most yards (00) has no reason beyond the recipe. |
| True to the pegs | 3 | Laid beside peg 04, 00 has the right anatomy (house to the street, outbuilding on the alley, three alleys). But at eye level, 20 and 22 are far tidier than peg 08: clean slab sidewalks, fresh white pickets, a pair of identical 1 m walks to every door, and no porch life. |
| Learnable | 4 | 03 reads in one look: shops and car park, Annex Alley, side-facing houses split by The Cut, Water Alley, the Tanner Street row. Water Alley (15) and The Cut (13) still look alike at eye level. |
| Filled | 4 | Against the hollow grass square in before/00 and before/10, every piece of 00 is somebody's and in use. The middle yards are still long strips with things set along the edges, and 30 looks down one of them as an open lawn. |
| Distinct districts | 4 | In 03 and 12 the Mill Street backs (brick, flat roofs, roof huts, gravel, car parks) read plainly apart from the gabled, sided company houses and their fenced yards (04, 15). This is as far as one block can show. |
| Edges | 3 | An inner block has no town edge to show. Its four street faces (20, 22, 23, 24) are believable but alike: Garrow and Court both read as house sides behind board and picket fences. |
| Shows its losses | 3 | The Mill Street teeth show only from the air (00, 03). From eye level, 24 reads as an unbroken row of fronts with FOR LEASE signs. The block's biggest loss, the 2001 store ruin on lot 321, is still in no photograph. Both earlier evaluators asked for that shot. |
| Works at eye level | 3 | The backs are now good: 04 (tyres, slide, tarp, van behind chain link), 16 (a ragged grass crown between wheel ruts) and 17 (brick garage, lumber, a sagging line, firewood under a tarp). But the street faces are tidy and ruled (20, 22, 25). 31 is a board fence filling the frame with a tree growing out of its top. 32 is a row of hedge blocks. Annex Alley (10, 11) is smooth new asphalt with hard-edged black hexagon patches. |
| Serves the game | 4 | The gap lot (327) is unfenced and opens onto Annex Alley, so there is an unseen back way from Mill Street through The Cut and Water Alley toward Tanner Street. The Cut points straight at the school, which stands about 150 m further south on the same line (The Cut at x -51.5, the school at x -51.1). Board fences against chain link set who can see in. No local from the cast lives here, and half the household facts leave nothing to see. |

**Average: 32 / 9 = 3.56. FAIL by the pass line.** Nothing is below 3, and has a reason, filled and serves the game are each 4, but the average is under 4.

There are two more scores, because EVALUATION.md requires 4 or more on these for a job with a story line:
- **Specific: 3.** The yards say "a type of person". The kinds repeat: four millwrights heating with wood, three landlord's units, three young renting families, three retired mill hands and two forty-year widows. "Cuts hair in the kitchen", "plays the radio loud", "porch light on all night" and "drives forty minutes" put nothing on the lot.
- **Lived in: 3.** There is wear now: worn paths and ruts (00, 16), leaf drifts at the fence feet (14, 15, 16) and broken boards (14). But it is even, the same in every back yard, and absent from every front (20, 22, 25).

Either score fails the job on its own.

### The playbook's three questions
1. **"Point at any bend, gap or block. Why is it like that?"** For the lots and gaps, yes: each names who holds it and what it was. For the dead-straight fence runs and the identical paired front walks, the honest answer is "that is what the generator does".
2. **"Close the map. Draw the town."** For this block, yes, from 03: shops, alley, split middle, alley, Tanner Street row.
3. **"Two locals who know each other."** Tyler lives at the Garrow Street flats on the north side of Mill Street (-86, +6.5). His way south to the school and its bus stop (-51, -235; -77, -226) can go public, down Garrow Street, or private, through gap lot 327, Annex Alley, The Cut and Water Alley, coming out at the alley end on Garrow or Court Street, a few metres short of Tanner Street. Two people could meet behind the Annex on Annex Alley, and one could avoid the other by taking The Cut. That answer is there.

## 3. The extra pilot question

> "Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"

**Yes. I expect it would be rejected, mainly for "too neat" and "too straight" on the streets, for "boxy" on the hedges, and for "flat" throughout.** The backs alone (04, 14, 16, 17) might now survive Jov. The block as a whole would not, because the first thing a player sees of it is the street.

- **Too neat:** The street fronts are clean and new: even slab sidewalks with no heave or patch, crisp kerbs, white pickets that look freshly painted (22), and empty porches and lawns (20, 25). In the data, every Tanner Street house has the same pair of 1 m concrete walks dead square to the kerb (00, bottom row). Chain link is still bright and oversized (15, 17).
- **Too straight:** Annex Alley's edges are ruled, and its patches are hard-edged polygons (10, 11). Fence runs are 42 to 45 m straight with level tops (16, right). Lot lines and fences are all square to the grid (00). Only 14 shows fence tops stepping and boards leaning.
- **Boxy:** The hedge at lot 309 is a row of chunky blocks, one of them brown (32). Garages, sheds and the Mill Street back extensions are plain boxes (12, 17).
- **Flat:** Nothing on the lots shows the ground. The anchors put a fall of about 2.5 m over 40 m along Court Street (tran_house at y 9.87, z -40; jo_home at y 7.38, z -80). Yet no shot shows a retaining wall, a yard raised above the sidewalk, steps up to a front walk, or a yard dropping toward the alley. The yards read as one level sheet (30, 01, 02).

## 4. Defects, most serious first

| # | Defect | Where | What to change | Blocks roll-out? |
| --- | --- | --- | --- | --- |
| 1 | The street faces are too neat. The sidewalk is uniform, kerbs are clean, every lot has two identical 1 m walks at right angles to the kerb, the pickets are fresh, and the front yards are empty. | 20, 21, 22, 25 and 00 (Tanner Street row); `front_walk` strips in lots 306–314 | Vary walks per lot: one shared walk, a cracked or missing one, gravel, stepping stones, a walk out of square. Heave and patch slabs, put grass in the joints and leaves in the gutter. Grey and break some pickets. Add porch contents and foundation shrubs by household. | **Blocks.** It is the first view of every block, and it is Jov's "too neat". |
| 2 | Nothing shows the slope. The ground falls about 6 in 100 from Mill Street toward Tanner Street, but yards, fences and walks sit on one smooth plane. | 01, 02, 30, 22 | Terrace the street yards 0.3–1 m above the sidewalk, with a low block or stone retaining wall and two or three steps where the fall is greatest. Let the back yards drop to the alley, with fence tops stepping down. | **Blocks.** Jov's "flat". |
| 3 | Hedges still read as stacked blocks. | 32 (lot 309 gate) | The clumps (`LotFences.Hedge`, five-sided prisms) are too big and too regular. Use more, smaller clumps with see-through bare stems below, uneven tops and real gaps. | **Blocks.** Cheap to fix, and it would be copied everywhere. |
| 4 | The alleys still look generated. Annex Alley is smooth asphalt with hard black hexagon patches. On the cinder alleys the grass is separate hexagon and oval blobs. Fence runs are 42–45 m straight with level tops. | 10, 11 (asphalt); 13, 14, 15 (blobs); 16, right (fence) | Give patches ragged, feathered outlines laid along the wheel tracks and edges, and grey the asphalt with crack lines. Use 16's continuous ragged crown on all cinder alleys. Break long fence runs into lengths per owner, with a step, a lean, a different board and a gate. | **Blocks.** |
| 5 | The yard recipe repeats: a wash line on 11 of 18 house lots, a garage on 13 of 18, a back-door-to-alley path in nearly every yard. The household kinds repeat too. | 00 (middle rows), the data | Cap each yard thing and each household kind at about 2 per block face. Make every fact leave a thing (a barber chair seen through the kitchen window, a radio on the porch rail, the porch light on). Run some paths to a neighbour's gate instead of the alley. | **Blocks.** Specific must reach 4, and this is the recipe every block copies. |
| 6 | Chain link is still 51 of 81 runs, bright and oversized. | 15, 17, 04 | Mesh at real scale, darker and rusted by upkeep, some sag and a bent post. Fewer chain-link runs along the alleys. | **Blocks** (gold example). |
| 7 | The block's main loss (lot 321, the store roof that came in under snow in 2001) is not photographed at eye level. | none of the 22 shots | Add a fixed camera on Court Street at the Mill Street corner, looking at the hoarding and back wall. | **Blocks** (cheap; it is evidence). |
| 8 | Evidence gaps: SimCli was run on the third checkout, not the one photographed. The triangle cost of +429k per block is unbudgeted. The Mill Street agreement is self-reported. | `simcli.txt`, `pilot.txt`, `mill-street-lots.md` | Rerun SimCli on the shot checkout. Set a per-block triangle budget and measure trees, fences and props apart. Get one line of confirmation from the shop-front thread. | **Blocks** (cheap). |
| 9 | A tree trunk comes up through the top of a board fence. The shot meant to look over a fence sees only fence. | 31 | In `LotTrees`, keep trunks at least 0.5 m off fence lines. Re-aim 31, or lower the fence there. | Fix during roll-out, but add the check now. |
| 10 | Trees are one model with even binary forks. | 15 (right), 17, 31, 16 (top right) | Vary the angles, break some limbs and lean the trunks. | Fix during roll-out. |
| 11 | Lot 312's house is 5.06 × 18.54 m, unlike every other house (10–14 m deep). The pickup's tailgate sits exactly on its back wall (truck z -93.61..-88.21, wall at -93.61), and the ruts run 0.5 m under the house. | data, lot 312 | Bring the depth into the 10–14 m range of the row and leave a metre behind the truck. | Fix during roll-out. |
| 12 | A pale see-through box still stands at the far end of The Cut. | 13 | Find what it is and remove it, or make it solid. | Fix during roll-out. |
| 13 | The garages on The Cut now have `door_side` in the data, but 13 (left) still shows a blank wall with a window and no door to the alley. | 13 | Check after the next build. | Fix during roll-out. |

The parked cars in 12 look as if they touch, but the data puts them 0.9 m apart, so that is not a defect.

**Lot 312's gravel pad (the change made after the shots):** the data supports it as fixed. The ground under the pickup is a `ruts` strip, which `TownGenerator.Lots.cs` draws with the gravel texture. It spans x -73.55..-76.74 under a truck at x -74.13..-76.13, and its edge is 0.76 m clear of the lot line at x -77.5, where lot 313's chain link runs. It has not been photographed since the change.

**BEST THING:** the back yards and The Cut and Water Alley as places. 04, 16 and 17 are the first shots of this project that look like someone's back yard in November: ruts with a grass crown, a slide and tyres, lumber against a brick garage, firewood under a tarp, a sagging line. The worn paths from back doors (00) and the gap lots with their own ground (323's tile, 327's pad and stump) should be kept.

**COMPARED WITH GOLD:** there is no gold yet. Against the before shots it is far better in every view. Against peg 04 it is sparser and has less tree cover. Against peg 08 the fronts are cleaner and emptier.

## 5. The earlier blocking defects

Evaluator A (pilot-built-A.md):

| A's blocking defect | Now | Photograph |
| --- | --- | --- |
| A1. The alleys are too straight and even. The weed strip reads as road paint and Annex Alley is clean asphalt. | **Partly fixed.** The crown is now continuous and ragged in 16. In 13, 14 and 15 it is still separate blobs, hexagonal in 13. Annex Alley is still smooth asphalt with hard black polygon patches. The alleys are still one straight segment each. | 16 (fixed); 13, 14, 15, 10, 11 (not fixed) |
| A2. The fences are new, clean and repeated, with black slots for missing boards and box hedges. | **Partly fixed.** The black slots are gone, and 14 shows stepped, leaning boards with real gaps. Chain link is still bright and oversized and is still 51 of 81 runs. The hedges are still blocks. | 14 (fixed); 15, 17, 32 (not fixed) |
| A3. The yard ground is one even carpet. | **Partly fixed.** There are worn paths, dirt, ruts and leaf drifts now (00, 04, 16), and the November grass is browner. The ground still has no relief or cross-fall, and lot 316 still reads as an even lawn. | 00, 04 (fixed); 30 (not fixed) |
| A9. Process: no SimCli, no console log, no lot-width agreement. | **Mostly fixed.** `console.txt` and `simcli.txt` now exist, but SimCli was run on the previous checkout, and the agreement is self-reported. | `simcli.txt`, `mill-street-lots.md` |

Evaluator B (pilot-built-B.md):

| B's blocking defect | Now | Photograph |
| --- | --- | --- |
| B1. Missing fence boards are drawn as opaque black strips. | **Fixed.** | 14, 15, 30 |
| B2. Fences are too neat and straight: level tops, exactly on lot lines, oversized clean chain link. | **Partly fixed.** 14 now has stepped heights and leaning boards. 16's right side is still one level 45 m board run. Chain link is unchanged. | 14 (fixed); 16, 17 (not fixed) |
| B3. Hedges are stepped boxes. | **Not fixed.** The code now builds clumps, but at eye level they still read as blocks. | 32 |
| B4. Yard ground is flat and uniform: no paths, no mud, no leaves, no cross-fall. | **Partly fixed.** Paths, dirt, ruts and leaf drifts are there. Cross-fall and puddles are not. | 00, 16 (fixed); 30, 01 (not fixed) |
| B5. Bare lawn over 10 m in lived-in yards. | **Fixed.** I measure 7.3 m at most. 30 still looks open at eye level. | 00, 30 |
| B6. Alley surfaces look generated: rectangular patches and dashed rectangles of grass. | **Partly fixed.** The rectangles are now hexagons and ovals, still hard-edged and still separate except on Water Alley's west run. | 10, 11, 13 (not fixed); 16 (fixed) |
| B16. Triangle cost unbudgeted (must be measured before roll-out). | **Not fixed.** It is now +429k, up from +412k. | `pilot.txt` |

The worker answered the earlier reports point by point. Most of what is fixed is in the back yards, where it was asked for. The earlier reports treated the street fronts and the repeated households as things to fix during roll-out (A judged the streets acceptable; B put bare front yards and repeated kinds at that level). With the backs improved, those, together with the missing ground relief, are now the main reasons this would be rejected. A third polish of the same generator is unlikely to clear them all, so this should go to the lead as EVALUATION.md requires for a pilot that has failed twice.
