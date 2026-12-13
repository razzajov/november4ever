# Pilot block, built: evaluation A

JOB: town map / pilot block, built in Unity (the Annex block: south of Mill Street, Garrow Street to Court Street, x -98..-4.5, z -114..-7.5)
EVIDENCE: all 22 after shots in `Docs/TownMap/pilot/after/`, 7 before shots (00, 01, 03, 12, 15, 20, 22, 25), `pilot.txt`, `verify.txt`, `warnings.txt`, `harlan_mills_lots.json` (26 lots, 82 fences, 76 trees, 3 alleys), the plan entries for these lots in `Docs/Town/harlan_mills.json`, the drawing (`harlan_mills_map.png`, `before_after_pilot_block.png`) and the pegs `04_johnsonburg-blocks-and-alleys` and `05_tyrone-downtown-backs`. I measured bare ground myself from the lots file: buildings and wings placed with the generator's own frame, items, and tree trunks. I could not run Unity or the SimCli tests here.
VERDICT: **FAIL. Return.**

The block is a big step up from what stood there. Before, a hollow grass square was ringed by brick boxes (before/00, 01, 03). Now it is a real block, and it matches the drawing lot for lot. But the backs are too straight, too even and too clean, and that is exactly what Jov has rejected before. A pilot becomes the gold example, and these faults would be copied into 400 more lots.

---

## 1. Hard checks (playbook part 8, the ones that can be judged on a built block)

| Check | Result | Evidence |
| --- | --- | --- |
| Every square metre is a lot, a street or a named open space | **PASS** | The 26 lots and 3 alleys cover the block with no overlap. Only 150 m² is left over (x -52..-39.5, z -19.5..-7.5), and that is the Annex car park, a named place (`annex_car_park`). |
| No bare ground more than 10 m across, outside named open spaces | **PASS, just** | My largest empty circle in a lived-in yard is 8.8 m (lot 318), then 8.4 m (lots 329 and 331) and 8.2 m (lot 315). The empty Mill Street lots 323 and 327 are 9.5 m. All are under 10 m. But the yard in 30_over_the_fence_west reads as a long empty lawn, because the ground itself is featureless (see defect 3). |
| Every bend, jog, dead end and gap tagged with its layer | **PASS** | All three gaps on Mill Street carry an event, a year, what was there and the evidence: 321 (snow roof, 2001), 323 (lunch trade, 1998) and 327 (burger lot, 1979). The block and the alleys are tagged L3. The evidence is only partly built for 321 (defect 4). |
| Trees and ground surfaces as layers | **PASS** | There are 76 trees by species and size: weed trees in neglected yards, and three big trees where the drawing puts them (at -80.6/-91.9, -25.9/-65.5 and -11.5/-89.3). Ground types include lawn, rough grass, weeds, tile floor, concrete pad, gravel, cinder and patched asphalt. |
| Before and after at one scale, plus a close-up | **PASS** | 22 camera positions are shot before and after. |
| Every rung of the privacy ladder | **PASS** | Public: the Mill Street fronts (24). Half-public: porches and the Annex car park (03, 20). Back: three alleys and the yards (13–16). Hidden: The Cut behind the garages (13, 14). |
| The most important pairs of places have a public route and a back route | **PASS** | All three alleys are PathComplete from the diner door (`pilot.txt`). The Cut joins Tanner Street to the back of Mill Street without using Garrow Street or Court Street. |
| Anchors unmoved, named places reachable | **PASS** | `verify.txt`: 196 anchors, RESULT: PASS. The anchors for the Annex, the Annex car park and the clinic are all reachable. |
| Simulation tests pass | **NOT EVIDENCED** | No SimCli output is included, and I could not run it here (no .NET). |
| Compiles, no console errors in play | **NOT EVIDENCED** | `warnings.txt` only filters for warnings that start "Town:". There is no full console log. |
| Mill Street lot widths agreed with the shop-front thread | **NOT EVIDENCED** | The widths (6, 9.5, 6, 7, 8 and 9.5 m) are in range, but no agreement is recorded. |

From the general gate in EVALUATION.md:
- **Dead-straight lines: FAIL.** Water Alley and Annex Alley are each one straight segment 106 m long (two points each in `alleys`). All 82 fence runs line up exactly with the street grid. House yaw varies by at most 1.6°. The alley fences run unbroken for 40 m or more (14, 16).
- **Repetition: borderline.** There is a wash line on 12 of the 18 house lots and a garage on the alley on 14. The same board fence with black slots appears on both sides of 14 and again in 15 and 16.

## 2. Rubric (playbook part 9)

| Dimension | Score | Evidence |
| --- | --- | --- |
| Has a reason | 4 | In 00_plan_from_above the black-and-white tile shows through the gravel in lot 323 (Brody's Shoes, 1998), lot 327 has its burger-franchise pad, and an alley house stands on The Cut. Almost every mark traces to the plan, but the gap in lot 321 at the Court Street corner (00, 02) doesn't read as a three-storey store that came down. |
| True to the pegs | 3 | Laid beside the Johnsonburg peg 04, 00_plan_from_above has the same anatomy: house to the street, garage on the alley. But Johnsonburg's backs are mixed dirt, gravel pads and worn grass, and here there is one carpet of lawn per lot, bright new chain link and a black-asphalt alley. Those would stand out (00, 30, 17, 11). |
| Learnable | 4 | 03_air_from_mill_street shows the stack at a glance: shops, car park, Annex Alley, houses facing the side streets, Water Alley, the Tanner Street row. But The Cut and Water Alley look the same at eye level (13 against 15). |
| Filled | 4 | 00_plan_from_above has no hollow middle, and lots differ by who lives there: chickens (314), a camper (318), a pickup and ladders (312), a vegetable garden (330), rubble (321). But every house lot follows the same recipe of garage on the alley plus wash line, on the same lawn. |
| Distinct districts | 4 | In 01 and 03, the core strip (brick, flat roofs, gravel and asphalt) and the Flats (gabled siding, fenced yards) read apart in one glance. |
| Edges | 3 | Hard to test on an interior block. The block's own street edges (20, 22, 23) are believable but unremarkable. |
| Shows its losses | 4 | 03_air_from_mill_street shows the Mill Street gaps as teeth, each with its own ground. 02_air_from_south_east shows the snow-roof lot as a weedy lawn with a 2.2 m garden-height "back wall", not the ruin of a three-floor store. |
| Works at eye level | 3 | 20, 21 and 25 are believable streets, a long way from the brick canyon in before/20, and 14 closes on a building at the Mill Street end. But 10, 11, 15 and 16 are ruler-straight alleys with weed strips evenly dashed down the middle like road markings, 31 is a board fence filling the frame, and 30 is an empty lawn. |
| Serves the game | 4 | The three alleys give back routes with a stated "who sees you" (Annex smokers at 10:15 and 15:00, kitchen windows over The Cut). The Cut is the children's short cut, and every route is walkable (`pilot.txt`). |

**Average: 33 / 9 = 3.67.** Without Edges, 30 / 8 = 3.75. Has a reason, Filled and Serves the game are each 4, and nothing is below 3.
**FAIL by the playbook's pass line,** which needs an average of 4 or more. Two dimensions sit at 3 for the faults Jov has named: True to the pegs and Works at eye level.

### The three questions in words
1. *Point at any bend, gap or block. Why is it like that?* Yes for the gaps and lots: each Mill Street gap names its year and what stood there, and each yard names its household. The straightness has a stated cause in layers.md (one surveyor, one summer). But that covers the street lines, not alley fences, weed strips and lawns that look laid with a ruler.
2. *Close the map. Draw the town.* For this block, yes: shops on Mill Street, one alley, side-facing houses split by The Cut, a second alley, then the Tanner Street row.
3. *Two locals who know each other.* Tyler's flat is on the north side of Mill Street (-86, +6.5). From Tanner Street, a local can reach Mill Street's back by The Cut and Annex Alley unseen by the street, or go openly up Garrow Street. They would meet on Annex Alley behind the Annex. The routes work.

## 3. The extra pilot question

**"Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"**

**Yes, in the backs; probably not on the streets.** From the street (20, 21, 22, 23, 25) it is no longer boxy. Houses have porches, additions, bays and sagging ridgelines, setbacks vary by up to 4 m, and the materials differ. That is a clear answer to the old brick boxes in before/20 and before/25.

From the alleys and yards, which are this job's own work, it would be rejected for "too straight and too neat":
- The alleys are dead-straight and even. A green weed strip runs down the middle in evenly spaced dashes that read as lane markings (13, 14, 15, 16). Annex Alley is clean new black asphalt with sharp rectangles cut out of it (10, 11).
- The fences are long, straight and the same. Chain link is bright and new (04, 15, 17). Board fences carry flat black "missing board" slots that repeat like a texture (14, 15). Hedges are cubes (32).
- Every yard is one even green lawn, with no worn path from back door to garage, no dirt or gravel pad and no bare patch (30, 32, 00). In November the grass is the same colour as a kept lawn in June.
- From above, the lot lines and houses are square to the metre (00).

## 4. Defects, most serious first

1. **The alleys are too straight and too even.** Shots 10, 11, 13, 14, 15, 16. In `TownGenerator.Lots.cs` `AlleyDress`, the weed strip is a chain of quads of 2.5–9 m with gaps of 0.5–5 m, at near-constant width and right on the centre line. At eye level it reads as road paint. Annex Alley's "patched asphalt" is an unbroken new black surface with gravel rectangles (west end in 11 has no patching at all).
   *Fix:* bend each alley's edge line a little (break it into several points, as with the fence lines and the kerbs where the yards meet it). Make the weed strip continuous with soft, ragged edges, and let it fade where cars turn into garages. Give the asphalt grey wear with cracked edges breaking into the cinder, and let the patches overlap. Use a finer cinder texture, because the stones are fist-sized in the foreground of 14 and 16. **Blocks roll-out.**
2. **The fences are new, clean and repeated.** Shots 04, 14, 15, 16, 17, 31, 32. Chain link is 52 of 82 runs, always bright galvanised with a large diamond mesh. The board fence's missing boards are flat `trim_dark` quads that read as painted black slots (14 left, 15 left). Hedges are solid green boxes (32).
   *Fix:* dull and rust the chain link by upkeep, with a finer mesh, some sag and the odd bent post. Show missing boards as real gaps you can see through, or as a replacement board in a different colour. Give hedges an irregular top and sides, thin and brown in November, and cut the share of chain link along the alleys. **Blocks roll-out.**
3. **The yard ground is one even carpet.** Shots 30, 32, 00, 04. Each lot is one lawn or rough-grass triangle pair, and the "upkeep" only changes the tint.
   *Fix:* add trodden paths from the back door to the garage and wash line, bare earth under swings and by back steps, gravel or dirt pads where a car or the camper stands (318, 312), leaf drifts along fences, and a duller, browner November lawn. **Blocks roll-out**, because every lot in town will inherit it.
4. **Lot 321's loss is underbuilt.** Shots 00, 02, 03 (Mill Street and Court Street corner). The plan says "the back wall still standing, a hoarding on the street" of a three-floor furniture store. What is built is a 2.2 m by 6 m wall in the middle of the lot (`YardThings.cs` `back_wall`, size.y = 2.2) and a 4 m hoarding on a 12.5 m frontage. It reads as a weedy lawn. Separately, "FURNITURE EASY TERMS" shows on the building behind the car park in 03, two lots west of where the furniture store stood. If that is the facade thread's ghost sign it is on the wrong wall. *Fix:* build a full-height party or back wall with the ghost stair and floor lines, run the hoarding across the full frontage, and check the sign's lot. **Fix during roll-out** (data plus one item).
5. **The doubles read as single houses.** Shots 20, 22, 25. The plan calls the Tanner Street, Garrow Street and Court Street houses "doubles" (lots 306–317, 329–331), and the lots file gives each two doors. But the facades show one door, and `build_lots.py` line 359 lays a front walk to only the first door (`main["doors"][:1]`). *Fix:* give each door its own walk, and agree two front doors and two mailboxes with the facade thread. **Fix during roll-out.**
6. **Everything is square to the grid.** Shot 00. Fences are 82 of 82 axis-aligned, house yaw varies by 1.6° at most, and lot lines are exact. The surveyor's grid explains the street lines but not 60 years of owners. *Fix:* let back fences and garages wander 0.3–1 m and 1–4°, and move one neighbour's fence over (the plan's own "neighbour's fence moved over"). **Fix during roll-out**, but it is part of what makes defect 1 read as neat.
7. **The sumac scrub reads as candles.** Shots 04, 16, 15. Red cone tips stand on bare sticks. *Fix:* make the fruit heads smaller and darker, or drop them. **Fix during roll-out.**
8. **The burger-lot sign pole is a whole sign frame.** Shot 03, lot 327. The evidence says "the stump of a sign pole", but a 5.5 m pole with an empty frame is built. *Fix:* use a 1–2 m cut stump, or keep the frame and change the text. **Fix during roll-out.**
9. **Process: three hard checks have no evidence:** simulation tests, the full console log, and the Mill Street lot-width agreement. *Fix:* attach SimCli output, an unfiltered error count from the batch log, and the agreement note. **Blocks roll-out** (cheap).

**BEST THING:** the Mill Street gaps with their own ground: the tile floor through the gravel of the 1998 shoe shop and the 1979 burger pad (00, 03). So are the garages on the alley, whose state comes from the household (door gone, leaning, padlocked, painted last year). These should be copied.

**COMPARED WITH GOLD:** there is no gold yet. Against the before shots it is far better in every one. Against the Johnsonburg peg 04 it is worse in the backs: the ground there is mixed, and fences and garages sit off-square.

## 5. In the drawing but missing or weak in the built block

- **The ruin on the Court Street corner (lot 321).** The drawing and the plan have a ruin with its back wall and hoarding. The built block shows a low wall and a short panel (defect 4).
- **Doubles.** "The Tanner Street doubles" in the block's story are built as one-door houses (defect 5).
- **Trees on the corner lot.** The drawing shows about five tree canopies on the Court Street corner lot. The data has one small ailanthus and some scrub, and 00 shows almost nothing there.
- **"Patched" asphalt.** The drawing gives Annex Alley its own lighter, patched surface. At the west end (11) it is unbroken black.
- **The sign-pole stump** on lot 327 is a full frame (defect 8).
- **Cross-fall.** The plan gives 0.3–0.7 m of ground fall per lot, and round 6 asked for "a little cross-fall". It can't be seen in any shot.
- **The bodega's bins.** Annex Alley's text promises them, but the bodega stands south of Tanner Street (-91.9, -127.6), not on this alley. The text should change, not the build.

Everything else in the drawing is where it should be, and the lots match it to within a metre:
- **Mill Street row:** 322 to 327, the car park and the house on the alley (328).
- **Middle rows:** four Garrow Street lots and three Court Street lots, with lot lines at z -51, -59 and -70 (west) and -51 and -62 (east).
- **Tanner Street row:** ten lots, with the hedged lot 309.
- **Alleys:** the three alleys and their widths.
- **Big trees:** the three big trees.
