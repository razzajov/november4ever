JOB: town map / rollout part 1 (thirteenth build, fe9b57f): the pilot block's rules applied to core_nw, core_ne, core_n2w, pilot, library_block, flats_w1, flats_e1, flats_w2, flats_e2, plus Spring Street (z = 88)
EVALUATOR: L, working alone. I did not read the other rollout evaluations. I tried to open pilot-built-I and pilot-built-J after scoring and was refused, so the comparison below is with the frozen pilot shots, not with earlier verdicts.

## EVIDENCE

- `Docs/TownMap/town/`: 9 block shots, one per block, each a sidewalk-height view along the fronting street, plus 3 air views (from south-west, south-east and north). Game hour is the build's default overcast day. I looked at all 12 in full.
- `Docs/TownMap/pilot/after/`: all 33 frozen pilot cameras (00 to 40), looked at in full.
- Logs: town.txt, verify.txt, warnings.txt, console.txt, simcli.txt, triangles.txt, pilot.txt.
- Data: `Assets/StreamingAssets/Data/town/harlan_mills_lots.json` (9 blocks, 160 lots, 743 fences, 961 trees, 10 alleys), `Docs/TownMap/pilot/lots_by_hand.json`, `Docs/Town/harlan_mills.json` (blocks, lots, areas, stats), `Docs/Town/harlan-mills-town-plan.md`, `Docs/TownMap/layers.md`, `Docs/TownMap/needs.md`.
- Pegs: `Docs/TownMap/pegs/_board.jpg`, `04_johnsonburg-blocks-and-alleys.jpg`, `pegs.md`; visual ref `/mnt/project-files/visual-refs/02-core-strip-sidewalk.png`.
- My own measurements, from a script over the lots file: lot cover and building cover per block, the largest empty circle per block, and the lots and areas in flats_w2.

| Block | Lot cover of block | Building cover | Tris per 100 m2 | Largest empty circle and what it is |
| --- | --- | --- | --- | --- |
| core_nw | 93% | 15% | 2546 | 20 m at the Garrow Street flats (a named place built elsewhere) |
| core_ne | 94% | 18% | 2732 | 17 m at the hardware store (named) |
| core_n2w | 94% | 19% | 2305 | 12 m |
| pilot | 89% | 19% | 3025 | 18 m at the Annex (named) |
| library_block | 95% | 12% | 2622 | 19 m at the library (named) |
| flats_w1 | 96% | 11% | 2977 | 13 m |
| flats_e1 | 96% | 10% | 2644 | 20 m at x 88, z -137 (lots 188 to 197 are cleared Darrow and blight-grant lots) |
| flats_w2 | 63% | 5% | **1076** | **55 m: the schoolyard, x -78 to -26, z -322 to -262, about 3,100 m2** |
| flats_e2 | 96% | 14% | 2388 | 15 m |

## GATE 1: hard checks

| Check | Result |
| --- | --- |
| Compiles, no console errors | PASS. 0 "error CS". The only error line is Unity licensing failing to refresh its token. |
| Simulation unaffected | PASS. SimCli 422 of 422. |
| Every anchor reachable, walk times | PASS. All 196 anchors are ok or reachable, and all 10 alleys are PathComplete. Fryer to library is 1.4 min. |
| Unowned ground | PASS on paper (plan `unowned_m2: 0`). The schoolyard is a named area, not a lot. |
| Bare ground over 10 m outside named open spaces | PASS on paper. Every open area over 10 m is a named building's footprint, a dated empty lot, or the schoolyard. |
| Named open space built as planned | **FAIL.** The plan's `schoolyard` has a half court, a plywood hoop, four-square grids and a hopscotch. `TownAreas.cs` (case "yard") builds only a fence and one hoop on bare ground, so 3,100 m2 sits flat and empty in the middle of a company block. That is the "open grass in the middle of blocks" the pegs tell us to avoid. |
| Every block shot taken from a fixed camera | **FAIL.** town.txt says of flats_w2: "lifted to 3 m, stepped back 18 m, STILL BLOCKED". `town_flats_w2.jpg` shows the school's brick wall on the left half and the Ash Street fronts of flats_e2 on the right. flats_w2 has no picture at all. |
| Triangle budget | Not judged. No per-block budget is set. 6.59 M triangles for the whole town (6.11 M at LOD0) and 3.77 ms in a batch editor render are recorded, not judged. The pilot draws 3x the triangles per m2 of flats_w2. |
| Before and after, plus a one-block close-up | Partial. The pilot has 33 cameras. Each rollout block has one street-front shot and no alley, back-yard or over-the-fence shot. |

Gate 1 has two failures, and both are narrow. I went on to Gate 2 so the return carries everything at once.

## GATE 2: rubric (town-map.md part 9), for the nine blocks

| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | 4 | Every empty lot names its event (rexall_fire, blight_grant, darrow, side_fires), every block has a story line in the plan, and Spring Street is traced to L3 (1902). The schoolyard's emptiness traces to the builder, not to a layer. |
| True to the pegs | 3 | At eye level it is a plausible rust-belt street (poles, wires, porches, retaining walls). From above, the nine blocks are near-equal rectangles on one bearing with buildings covering 10 to 19% of the ground. Peg 04's blocks are visibly denser and alley-fed, so the rollout is the generic version of the peg. |
| Learnable | 4 | Mill Street, Court and Garrow as spines, alleys mid-block and the Lamplight node read at once. You could give directions without a map. |
| Filled | **3** | On paper, lots cover 93 to 96% of eight blocks. But flats_w2 is 63% lots, with a bare schoolyard and no picture. And no alley or back-yard view of the eight generated blocks was taken, so "differently used" is shown only in the data, never where the player stands. The flats blocks build on 10 to 11% of the ground. |
| Distinct districts | 4 | The Mill Street brick rows (core_nw, core_ne) and the Flats doubles behind block-and-concrete retaining walls (flats_e2, pilot) are told apart in one glance. core_n2w and library_block are less distinct from the Flats. |
| Edges | 3 | Out of scope for this job and unchanged. The air views show the south-east and south-west ending on flat green planes (`town_air_from_south_west.jpg`, right half and a floating flat plane on the right horizon). |
| Shows its losses | 4 | The losses cluster where the plan says: four blight-grant lots side by side in flats_w1, Darrow's lots in flats_e1 and flats_e2, the Rexall gap on Mill Street, and the tannery ruin (pilot 26). The library_block shot shows a weedy cleared lot beside a lived-in house. |
| Works at eye level | 3 | All nine block shots use the same framing: a straight sidewalk vanishing into fog, with nothing closing the view (core_nw, core_ne, flats_e1, flats_e2, library_block). The plan's sight lines (steeple up Garrow, memorial up Court, tannery chimney) are not shown in any rollout shot. The pilot's cameras do reveal and hide (30, 32, 38). |
| Serves the game | 4 | Alleys and back ways exist and are walkable: Lamplight Alley, Annex Alley, Water Alley, Coke, Slag and Ember. needs.md traces a public and a back route for each trip, and the Lamplight back door and Garrow flats back stair are real. |

**Average: 32 / 9 = 3.56.** That is below 4, and "Filled" is 3 where 4 is required.

### The three questions

1. **"Point at any bend, gap or block. Why is it like that?"**
   - The 8 m jog of Tanner and Ash at Pell is L5.
   - The empty run on Furnace Street East is Darrow's rentals (2005).
   - The four bare lots in flats_w1 are the 2003 blight grant.
   - The schoolyard is not explained. The plan explains it (a blacktop with a worn key), but the build shows a fenced field, so the honest answer for what the player sees is "the builder skipped it".
2. **"Close the map. Draw the town."** I can. River and mill on the west. Mill Street east-west with the Lamplight at its middle. Court and Garrow running south through the Flats to Furnace. The ridge, church and park to the north. Pell as the seam to the 1926 addition.
3. **"Pick two locals who know each other."**
   - Tyler goes from the Garrow Street flats, along Lamplight Alley, to the kitchen door, so he never passes the window. Elena goes from her flat east on Mill Street past the bench to the library.
   - They meet on Mill Street between the shelter and the Wash-O-Mat, and at the 17:00 Wash-O-Mat-to-library trip.
   - Tyler avoids her by staying on the alley. She avoids him by using the passage behind the S&L and the library staff door.
   - The answer exists.

## COMPARED WITH GOLD (the frozen pilot)

**Worse.**

- The pilot was written lot by lot (`lots_by_hand.json`) and its 33 cameras prove the backs: Water Alley wash lines, hutches, garages, the over-the-fence views.
- The eight generated blocks show only fronts. They come out thinner: flats_w2 has 1076 tris per 100 m2 against the pilot's 3025, and the flats blocks have 10 to 11% building cover against the pilot's 19%.
- Their street-front views look like the pilot's Tanner Street (good). Nothing shows that their middles are as good.

## THE SEAM WITH THE OLD TOWN

It is a problem from the air and at Pell Street.

- `town_air_from_south_east.jpg` shows the generic blocks east of Pell as flat-roofed walk-up boxes standing in open grass. This is exactly the hollow, boxy middle the pegs forbid, and it sits right against flats_e1 and flats_e2.
- From the ground the seam reads as a change of district, which the plan wants at Pell. But the old blocks' emptiness is grass, not dated loss.
- It is not scored here, but it will be the first thing Jov sees from any high view.

## JOV'S QUESTION

"Would this be rejected for the same reasons: flat, boxy, too straight, too neat?"

**Partly yes.**

- **At street level, no.** Porches, retaining walls, uneven fronts, leaning wires and tired yards are not neat, and the Flats fronts match the pilot.
- **Too straight, yes.**
  - Every block shot is a ruler-straight sidewalk into fog.
  - `town_air_from_north.jpg` shows Court Street as one unbroken line through the whole town, with identical block rectangles either side. The plan breaks the 250 m rule on purpose and says so, but the air view gives the eye nothing that says so.
- **Boxy, yes,** on Mill Street. The core rows are flat-topped brick boxes with straight parapets (core_nw, pilot 24). From the air at the seam, the walk-ups east of Pell are plain boxes.
- **Flat, yes,** at flats_w2's schoolyard and at the south-east and south-west edges.

## DEFECTS

1. **flats_w2, the schoolyard (x -78 to -26, z -322 to -262): about 3,100 m2 of flat empty ground.**
   - Fix: in `Assets/Town/Runtime/TownAreas.cs`, case "yard", build the plan's `features` for `schoolyard`: blacktop over the whole yard, the half court `school_court` (-62..-42, -300..-284) with a worn key, `four_square` and the hopscotch paint, and the hoop at (-52, -300.5).
   - Add a bike rack and a bench by the school's back door. Add scrub and a broken section of the chain-link where the yard meets lot_341's broken board fence at (-86..-78, -280.5).
2. **flats_w2 has no picture.** The camera is blocked by the school.
   - Fix: in `TownBlockShots`, put the flats_w2 camera on Furnace Street at about (-52, 1.7, -330), looking north over the schoolyard fence.
   - Add a second camera on Garrow at (-101, 1.7, -300), looking east along lot_341.
3. **No back or alley view of the eight generated blocks.**
   - Fix: add one alley camera per block, using the pilot's pattern (cameras 10 to 17 and 30 to 38):
     - Lamplight Alley at (-50, 1.7, 37.5) looking east
     - Kessler Alley at (50, 1.7, 37.5) looking west
     - Cherry Alley at (-50, 1.7, 129)
     - Library Lane at (53, 1.7, -70) looking south
     - Coke Alley at (-50, 1.7, -178)
     - Slag Alley at (50, 1.7, -175)
     - Ember Alley at (50, 1.7, -283)
   - Re-evaluate "Filled" on those shots.
4. **Flats yards are thin (10 to 11% building cover in flats_w1 and flats_e1, against 19% in the pilot).**
   - Fix: in `Tools/Town/build_lots.py` / `plan_people.py`, give every lived-in flats lot an alley-end outbuilding (garage, shed or coop) on the alley line, as the pilot's Water Alley lots have.
   - Start with flats_e1's Slag Alley side (lots 192 to 198) and flats_w1's Coke Alley side (lots 353 to 361).
5. **Block shots close on fog, not on landmarks.**
   - Fix: point the street shots down the plan's sight lines:
     - core_nw looking west on Mill Street to the stack, from (-10, 1.7, 1)
     - flats_w1 looking north on Garrow to St. Brigid's steeple, from (-101, 1.7, -224)
     - flats_e1 looking south on Court to the waterworks, from (2, 1.7, -130)
   - If the landmark does not show through the fog at that distance, report it as a fog or landmark-height defect, not a camera one.
6. **The Mill Street core rows are boxy** (core_nw south face lots 291 to 295 and core_ne lots 141 to 150, all flat parapets at one height).
   - Fix: vary the parapet line per lot. Give 1 in 3 a stepped or corniced parapet, set 2 back half a metre, and give one a gable-ended second storey. Keep the lot widths, which are agreed with the shop-front thread.
7. **The seam east of Pell** (generic walk-ups in open grass, seen in `town_air_from_south_east.jpg`). Not scored, but it should be scheduled.
   - Fix: make east_1 to east_3 the first blocks of the street pass, since the 1926 addition's loss events (first_shutdown, second_shutdown, never_sold) are already written for them.
8. **Floating flat plane on the right horizon of `town_air_from_south_west.jpg`.**
   - Fix: find the terrain or ground tile at the far east (beyond Kraus's pasture). Drop it to terrain height or replace it with the planned hill backdrop.

## BEST THING

The losses are dated and clustered, not sprinkled. The four 2003 blight-grant lots in a row on Coke Alley, Darrow's run on Furnace Street East and the Rexall gap on Mill Street each carry their own year and their own evidence.

## VERDICT: return

The nine blocks are close. Two narrow Gate 1 failures (the bare schoolyard and the missing flats_w2 picture) and missing back views hold "Filled" at 3, and the average is 3.56. Fix defects 1 to 5 and re-shoot. I expect this to pass if the alley cameras show back yards like the pilot's.
