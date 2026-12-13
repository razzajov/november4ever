JOB: town map / rollout part 1 (thirteenth build, fe9b57f): the pilot block's rules on nine blocks (core_nw, core_ne, core_n2w, pilot, library_block, flats_w1, flats_e1, flats_w2, flats_e2), plus Spring Street (z=88). Evaluator K, working alone.

EVIDENCE:
- Docs/TownMap/town/: all 9 block shots and 3 air views, each looked at in full. The block shots are the build's fixed cameras at eye level (1.7 m over the street), lit and fogged as in play. No game hour is stated in town.txt.
- Docs/TownMap/pilot/after/: all 33 frozen pilot cameras looked at in full, plus pilot.txt.
- Text: town.txt, verify.txt, warnings.txt, console.txt, simcli.txt, triangles.txt.
- Data: Assets/StreamingAssets/Data/town/harlan_mills_lots.json (9 blocks, 160 lots, 10 alleys, 743 fences, 961 trees), Docs/Town/harlan_mills.json (streets, edges, stats), layers.md, needs.md, pegs/pegs.md and _board.jpg, peg 04, visual ref 02-core-strip-sidewalk.png.
- My own checks on the lots file: share of each block rect covered by lot outlines; lots and buildings in each block; house bearings.
- I did not read the pilot evaluations. When I tried to open them after scoring, auto mode blocked the read, so "compared with gold" below is against the pilot cameras themselves.

GATE 1 (hard checks)
- Compiles, no console errors: PASS. 0 "error CS". The only error line in each log is Unity licensing failing to refresh its token.
- Simulation unaffected: PASS. SimCli 422 checks pass, 0 fail.
- Anchors reachable, walk times: PASS. All 196 anchors resolve. Every named trip is under 6 min on foot from the fryer.
- Alleys walkable: PASS. All 10 alleys report PathComplete.
- No "Town:" warnings: PASS.
- Triangle budget: noted, not judged. 6.59 M triangles for the whole town, 4.26 M of them outside the nine blocks. Density per block is 2,300 to 3,000 per 100 m2, except flats_w2 at 1,076.
- Every square metre is a lot, a street or a named open space: FAIL in flats_w2. Lot outlines cover 93 to 96 % of eight of the nine block rects; the remainder in each is about an alley's width (pilot 89 %, with two alleys and The Cut). flats_w2 is covered only 63 %: 3,118 m2 belongs to no lot and has no alley. Its named school lot (lot_332, 1,571 m2) has no building in the lots file.
- Fixed camera for every block: FAIL for flats_w2. town.txt says "lifted to 3 m, stepped back 18 m, STILL BLOCKED". town_flats_w2.jpg shows a brick wall running along Ash Street, not the block.
- Bare ground over 10 m: the plan's worst case is 25 m, at (203, -270), outside the nine. Inside the nine, the open ground I can see is vacant lots, which are left open on purpose and are tagged.

GATE 2 (rubric, town-map part 9)

| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | 4 | Every street, alley and vacant lot in the nine traces to a dated layer or loss event (Spring Street to L3 1902, the Voss shed wall on Garrow to L2, the vacant lots to their events). flats_w2 is the exception: a third of it has no owner and no story. |
| True to the pegs | 3 | At eye level it sits close to peg 08 and visual ref 02: porches close to the walk, poles and wires, brick rows, fog. From above, the nine read as one ruler grid with Court Street dead straight for 500 m (town_air_from_north), and the north and east horizons are the edge of a flat plane, not wooded hill. |
| Learnable | 4 | Mill Street, Court and Garrow are clear spines. The stack, steeple and water tower show in the air views, the Voss shed and the tannery ruin mark Garrow, and the "5c CIGARS" wall marks the backs. |
| Filled | 4 | The pilot and the Flats blocks are full of yards, sheds, garages, wash lines, cars and gardens (00_plan_from_above, 04, 17, 32, 38). Eight blocks are 93 to 96 % lots. flats_w2 is 63 % and unseen. |
| Distinct districts | 4 | The Core has brick two- and three-storey shops that touch, with blank walls. The Flats have frame porch houses with low front walls. The rail side has the Voss shed. Flats west and Flats east are hard to tell apart in their block shots. |
| Edges | 3 | No eye-level camera looks at an edge. From the air the south edge past Furnace Street is flat mown grass, not the planned drop, ditch, embankment and wooded hill (town_air_from_south_west). A flat slab floats on the east horizon, and the ground plane stops in a straight line at the top of town_air_from_north. |
| Shows its losses | 4 | FOR LEASE signs, a boarded shop front, the tannery ruin with a ghost stair, FOR RENT UPSTAIRS, empty lots with scrub, and a paved car park where a shop stood. Each is different, and they cluster where layers.md says they should. |
| Works at eye level | 4 | Most views close on something: the tannery chimney on Garrow, the brick backs of Mill Street, the Voss shed. Fences hide and reveal yards (30, 31, 38). Two views fail: core_n2w ends on a blank grey industrial shed, and flats_w2 is a wall. |
| Serves the game | 4 | The ten alleys give back ways that differ from the street ways in who sees you. Lamplight Alley, The Cut and Water Alley make avoiding someone a real choice, and needs.md traces each trip both ways. No life yet, which is outside this job. |

Average: 34 / 9 = 3.78. Nothing is below 3. The three required rows (has a reason, filled, serves the game) are each 4. **The average misses 4.**

Pilot question: "Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"
- **At eye level, mostly no.** The pilot's backs and alleys (13 to 17, 32, 38) are crooked, fenced, patched and used. core_nw and flats_e1 have wear and depth.
- **Three things would draw the same words from Jov:**
  - From the air: one grid bearing, a 500 m straight spine, and a flat ground plane with a straight edge.
  - "Boxy": blank flat-roofed boxes close two views (the core_n2w shed, the flats_w2 wall).
  - "Too neat": the same kit repeats along every Flats front. Each house has the same concrete-block front wall with three steps, the same octagonal shrub and the same block-textured siding (21, 27, 34, 35, 39, 40, flats_e2). 59 of the 82 houses and doubles sit exactly square (yaw 0) on identical setbacks.

**I expect Jov would reject the air views and Linden Street, and accept the pilot's backs.**

Answers to the three questions:
1. **Point at any bend, gap or block. Why is it like that?**
   - The empty lot beside the white house on Court Street is a loss event, with its scrub and year.
   - The jog at Pell is the 1920s survey stake, 8 m out (L5).
   - The blank wall on Garrow is Voss Coal (L2).
   - Spring Street was cut through the deep Core blocks in 1902 (L3).
   - The only answer I cannot give is for flats_w2's unlotted third.
2. **Draw the town.** Without the map: the river and the rail on the west, the mill gates at the west end of Mill Street, and Mill Street east to the crossing bend. Court and Garrow run straight south to Furnace Street and north up the hill to Linden and Ridge, with the steeple and the water tower on the ridge. The Flats are south, in three rows of blocks cut by Tanner and Ash. Done.
3. **Two locals who know each other: Tyler and Elena.**
   - Tyler lives in the Garrow Street flats (-86, 6.5) and walks 68 m east on Mill Street to the Lamplight. His back way is the back stair, the back lot and Lamplight Alley.
   - Elena walks from the library (44, -6.5) to her flat at (84, -6.5) on Mill Street's south side.
   - They meet on Mill Street at the Wash-O-Mat (-15.5) or the bus shelter (16.6), which both use.
   - Tyler can avoid her by taking Lamplight Alley behind the shops.
   - Elena can avoid the Lamplight's window by leaving the library by the staff door, down Library Lane and the passage behind the S&L.

COMPARED WITH GOLD (the pilot cameras): worse overall, equal where the pilot's rules reached.
- The pilot block is still the best ground in town.
- core_nw, core_ne, flats_e1 and flats_e2 are close to it at street level.
- core_n2w, flats_w2 and the air views fall below it.
- The seam with the twelve generic blocks shows only from above, but it is stark: town_air_from_south_east shows the old blocks with walk-ups round an open grass middle, next to the rolled-out blocks full of yards. At eye level the fog hides it. The full rollout pass should remove it.

DEFECTS
1. **flats_w2: a third of the block is no one's ground, and the school has no building.**
   - Where: block rect x -98 to -4.5, z -325 to -236. Lot outlines cover 63 % (5,204 of 8,322 m2). lot_332, Harlan Mills Consolidated School, 1,571 m2, has an empty buildings list.
   - Fix: carry the school building, its yard, hoop and bike rack into lot_332 from the plan. Lot the remaining 3,118 m2 as either an alley-fronting garage row or the school's playing field, named and with a layer. Rerun build_lots.py.
2. **flats_w2 has no usable camera.**
   - Where: town_flats_w2, from (-33.3, 5.1, -234.8). "STILL BLOCKED"; the shot is the long brick wall on the north side of Ash Street.
   - Fix: put the camera on Garrow Street at (-99, 1.7, -300) looking north along the block's west face, or on Furnace Street at (-51, 1.7, -328) looking north into the block. Reshoot before this block is judged.
3. **The Flats front yards repeat the same kit and line up too neatly.**
   - Where: Tanner Street fronts (pilot shots 21, 27, 34), Garrow (35, 40), Court (39), and Ash Street in town_flats_e2. Each house has the same block-texture front wall with three steps, the same octagonal shrub, the same setback, and yaw exactly 0 for 59 of 82 houses.
   - Fix: give each block face its own front treatment by its L3 summer, from a mix of no wall, a board edge, a chain link to the walk, and a sloped lawn with no wall. Allow at most one shrub type per face. Vary setbacks by 0.5 to 2 m and turn about one house in four by 0.5 to 2 degrees, as layers.md already promises for "one house in eight rebuilt".
4. **Linden Street closes on a blank grey industrial shed.**
   - Where: town_core_n2w, looking west along Linden from (-51, 31, 165). Low grey sheds with cars parked behind a fence fill the end of the view on the north side; it reads as the rail side, not the Ridge's foot.
   - Fix: plan the lots north of Linden between Garrow and Court as L4 hill houses with planted maples, or move whatever the shed is. Make sure the view west along Linden ends on something from layers.md (the Route 9 embankment, or the woods at the west end of Ridge).
5. **The south and north-east edges read as a flat plane that stops at a line.**
   - Where: town_air_from_south_west, the flat mown ground south of Furnace Street (z < -330), and the flat slab floating on the east horizon. town_air_from_north, the straight edges of the ground plane at both top corners.
   - Fix: build the plan's south edge (terrain.south_hill and the edge "furnace"): the drop to the bottoms, Tanner Run's ditch, the branch embankment and trees on the rise from z -444. Drop the floating slab onto the terrain or remove it. Add a hill or tree band past the outer blocks so no air view shows the plane's edge. Then add an eye-level camera on Furnace Street looking south.
6. **Court Street reads as a 500 m ruler from the air.**
   - Where: town_air_from_north, Court Street from Linden to Furnace Street.
   - Fix: layers.md breaks the range on purpose, so the fix is not to bend the street. Stagger it instead:
     - Vary street-tree gaps (8 to 15 m, with missing trees).
     - Put the 1920s 8 m jog at Pell where it shows.
     - Let Spring Street and Tanner meet Court with a visible change of width or kerb.
     - Make sure the war memorial and the waterworks actually close the two ends, so the eye stops.
7. **Flats west and Flats east are hard to tell apart at eye level.**
   - Where: town_flats_e1 (Court) against town_flats_w1 and the pilot's Tanner shots. Same house types and the same fences.
   - Fix: give the company Flats (west of Pell) one house type per block face, as layers.md says, so each face reads as built in one summer. Keep the mixed types for east of Pell.

BEST THING: the pilot's backs. Water Alley, The Cut, the garage row and the yard with the hutches (13 to 17, 32, 38) are fenced, crooked, worn and specific, and they give the player somewhere to not be seen. That is the map serving the game. core_nw's Mill Street, with its boarded shop front and FOR LEASE, is the best rolled-out street.

VERDICT: **return.** Average 3.78 against a pass line of 4. The other two conditions are met: nothing below 3, and has a reason, filled and serves the game are each 4. Fix defects 1 to 4 and reshoot flats_w2. Defect 5 can wait for the street pass, but say so when this is passed on.

Known and outside this job, noted not scored: blank street-name plates, no people or traffic, fog density, the twelve generic blocks.
