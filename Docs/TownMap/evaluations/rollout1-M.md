JOB: town map / rollout part 1, sixteenth build (second round): pilot rules on core_nw, core_ne, core_n2w, pilot, library_block, flats_w1, flats_e1, flats_w2, flats_e2, plus Spring Street (z=88)

EVIDENCE:
- Docs/TownMap/town/: 9 block views (eye height on the fronting street), town_flats_w2_over_the_fence, 8 alley views, 3 air views (from south-west, south-east and north); console.txt, warnings.txt, verify.txt, simcli.txt, triangles.txt, town.txt, pilot.txt, floating_slab.txt. The fixed cameras rendered all of these at the game's overcast daytime fog. They are the worker's renders. I took no shots myself (there is no Unity on this machine), so this judgement rests on the fixed cameras alone.
- Docs/TownMap/pilot/after/: all 33 shots (plan from above, 4 air, 7 alley, 9 street, 12 yard/detail) and pilot.txt.
- Data: Assets/StreamingAssets/Data/town/harlan_mills_lots.json (9 blocks, 160 lots, 787 fences, 951 trees, 10 alleys), Docs/Town/harlan_mills.json (schoolyard area features, streets, views), Docs/Town/plan_fill.py (how setback and turn are chosen), Docs/TownMap/layers.md, needs.md.
- Pegs: Docs/TownMap/pegs/_board.jpg, 04_johnsonburg-blocks-and-alleys, 08_westernport-street-in-snow; /mnt/project-files/visual-refs/02-core-strip-sidewalk.png.

GATE 1: hard checks
| Check | Result |
| --- | --- |
| Compiles, no console errors | PASS. 0 "error CS". The only error line is Unity licensing failing to refresh its token. |
| Simulation unaffected | PASS. SimCli reports 422 passed and 0 failed. |
| Anchors unmoved, all reachable | PASS. verify.txt: 196 anchors, RESULT: PASS. All 10 alleys reach PathComplete. |
| No warnings from the town builder | PASS. No "Town:" lines. |
| Every square metre a lot, street or named open space | PASS. The schoolyard is a named area (areas[19]). The four empty lots on Furnace Street (lot_207 to lot_210) are dated loss lots with an owner. |
| Bare ground over 10 m outside named open space | PASS on the data. In picture, see defect 3: the schoolyard is legal but reads as bare. |
| Floating slab gone from the air views | PASS. The air cameras now clip at 850 m and no Birchwood slab shows. |
| Spring Street shown | NOT EVIDENCED. No camera stands on Spring Street (z=88). See defect 8. |
| Triangle budget | No town budget is set. The whole town is 6.43 M triangles (5.96 M at LOD0). flats_w2 has 1187 per 100 m2, about half the rest. Noted only. |

Gate 1 passes.

GATE 2: rubric (playbook part 9)
| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | 4 | Almost every mark traces to a layer: the Cut, the dated empty lots, the tannery ruin closing Garrow, the garage rows each with its own story. Two things trace to a die roll instead. Setback and a ±3.5° turn are random per house inside a row that layers.md says was built "from one plan in one summer". The building line wobbles house by house for no reason. |
| True to the pegs | 3 | It is a plausible town. Beside peg 04 the houses stand too far apart and the side gaps are too even. Beside peg 08 and visual-ref 02, every sidewalk is spotless pale slab with an unbroken white kerb, which no photo shows. |
| Learnable | 4 | There is a true grid with one alley per block and Mill Street as the spine. From the air, the steeple, stack and water tower place you. At eye level the fog hides them, so every street view ends in grey. |
| Filled | 4 | The pilot's plan from above shows every yard used differently: sheds, coops, cars, wash lines, firewood, gardens. Alleys now show sheds and garages where the garages were removed. The schoolyard is one 52 x 60 m sheet of blacktop with a faint court, and that holds this back. |
| Distinct districts | 3 | The Core (brick shop fronts, flat roofs) differs from the Flats. Inside the Flats, the eye-level views of flats_w1, flats_e1, flats_e2 and the pilot can be swapped: two-storey gabled double, porch, low wall or chain-link, then the same pale walk. The new face treatments (block wall on Tanner, brick wall on Court and Ash, chain-link on Garrow) differ only in the bottom metre. |
| Edges | 3 | Out of scope for these blocks, but the air views show the town meeting a flat green plain on the east and south with no transition (town_air_from_south_east, right half). |
| Shows its losses | 4 | The tannery ruin, the empty double on Court Street, steps to nothing, rubble and grass lots each have their own owner and year, plus FOR RENT signs and the tenants-left-owing lot. You can say what left and roughly when. |
| Works at eye level | 3 | The pilot's yards and its over-the-fence west view reward looking. All eight alley views, though, are the same picture: a dead-straight strip running to a vanishing point in fog, with a pole near the middle and nothing closing it. Street views close only on fog. |
| Serves the game | 4 | The back ways exist and are walkable (10 alleys reach PathComplete, and needs.md traces the trips). The pilot's named households (the barber, the alterations, the antlers, the Mendozas' radio) give reasons to look at a particular house. Outside the pilot, the fronts are generic households, so the pull drops. |

Average 32 / 9 = **3.56**. Nothing is below 3, and the gating rows (reason, filled, serves) are each 4. **The average fails the pass line of 4.**

COMPARED WITH GOLD (the pilot block, pilot/after):
- **Equal:** core_nw, core_ne and the library block's Court face reach the pilot's level on Mill Street and Court Street.
- **Worse:** flats_w1, flats_e1 and flats_e2 at eye level. They carry the pilot's recipe without its hand-written households. The pilot's 33 shots find something specific in almost every yard. The rollout's 9 block views find a generic double each time.
- **Much worse:** flats_w2. The schoolyard is the emptiest ground in the nine blocks.

THE THREE QUESTIONS
1. **"Point at any bend, gap or block. Why is it like that?"**
   - The Cut is the children's short cut through the Annex block.
   - Ember Alley is dirt because the south Flats were the poorest.
   - The empty Furnace Street lots are Vic Darrow's condemned rentals, down in 2005.
   - Two things have no honest answer except "to look less regular". plan_fill.py gives each house a random setback (plus 1.5 to 3.5 m on a quarter of houses) and turns three in ten by up to ±3.5° "squared to its own lot line". The lot lines are square to the street, so that reason does not hold.
   - In data, 77 of 143 buildings are exactly square and the rest wobble by up to 3°. The turn is too small to see and has no cause.
   - Answered, with this caveat.
2. **"Close the map. Draw the town."**
   - Yes. Mill Street runs east to west with the Core either side. Garrow and Court are the long north–south lines, with Pell beyond. Spring, Tanner, Ash and Furnace are the cross streets, with one alley through the middle of each block. The Cut runs north–south in the pilot. The school takes the middle of the block between Ash and Furnace on the west.
3. **"Pick two locals who know each other. Trace how each gets home. Where could they meet, and where could one avoid the other?"**
   - Tyler goes from the Lamplight back door, along Lamplight Alley, to the Garrow Street flats, a 147 m back way that never passes the diner window.
   - Elena goes from the Wash-O-Mat across at Court Street, through the passage behind the S&L, to the library staff door.
   - They meet on Mill Street at the Wash-O-Mat, or at the Lamplight door at 14:00.
   - Tyler avoids Elena by taking Lamplight Alley instead of the Mill Street sidewalk. All of these are on the ground and pathable.

JOV'S QUESTION: would this be rejected for being flat, boxy, too straight and too neat?
**Partly yes.** The pilot block would mostly survive. The rollout blocks would draw the same words in four places:
- **Too neat:** every street view has the same spotless sidewalk (large pale slabs, a crisp white kerb, a few leaf decals). The front walls on Tanner, Court and Ash are one clean course run lot to lot at the same height.
- **Too straight:** all eight alley views are ruler lines with parallel gravel shoulders running into fog. Nothing leans into them and nothing closes them.
- **Flat:** the schoolyard is a black plane, and the court lines are near invisible in fog.
- **Boxy:** from the air, and at several street ends, the generic outer blocks show as flat-roofed tan and grey cubes beside the new blocks.

The pilot's own yards (shots 17, 30, 32, 38) are not neat and should be the model.

DEFECTS
1. **Spotless sidewalks, every street view.** Seen in town_core_nw, core_ne, core_n2w, pilot, library_block, flats_w1, flats_e1, flats_e2 and pilot shots 20, 21, 27 and 33 to 40. The slabs are uniform, light grey and unbroken, with a white kerb.
   - **Fix:** drive sidewalk wear from the fronting lot's upkeep.
   - Darken the base about 20 to 25% to match visual-ref 02.
   - Per lot face, replace 1 to 3 slabs with heaved, cracked, tar-patched or newer-concrete tiles.
   - Put grass in the joints on lots with upkeep under 0.5.
   - Add drip and rust stains under porches and poles, and break or lower the kerb at every driveway and garage cut.
2. **The alleys are ruler-straight tunnels with no closure.** All 8 town/alley_*.jpg and pilot 10, 11, 13 to 16. In data each alley is a 2-point line from x=-104 to 2 or 2 to 104, with fixed width and parallel shoulders.
   - **Fix:** keep the surveyed centre line, which is L3 and has a reason.
   - Let each lot's alley edge differ: a garage set on the line, a fence 0.5 to 1.5 m out or in, a gate left open, a bin or trailer into the shoulder, and a change of surface where one owner paved his stretch.
   - Make every alley view close on something:
     - kessler_alley, slag_alley and ember_alley looking east should end on the far side of Pell, where the 1920s survey is 8 m out of line (L5). Put the garage or fence of the offset alley across the view.
     - Westward views should end on Voss's shed wall or the Garrow Street cottages' fences (L2).
3. **The schoolyard (flats_w2) is a flat black plane.** Seen in town_flats_w2 and _over_the_fence. The yard is about 52 x 60 m inside the fence at (-78..-26, -262..-322). The court is 20 x 16 m and the lines barely read in fog. The yard has 3 trees and half the triangle density of any other block.
   - **Fix:** paint the court, four-square and hopscotch in high-contrast faded yellow and white so they read at 40 m in fog.
   - Patch and crack the blacktop with tar seams and weeds along the fence foot.
   - Add a drain grate with a puddle, a storage shed or portable classroom against the back wall, the bike rack and bench from the data, wind-blown litter caught in the chain link, and the cut hole at (-76, -322) so it is visible from the Furnace Street camera.
4. **One dried-grass tuft prop, repeated and set out in open ground.** It reads as placed inverted cones. Seen in alley_flats_w1 (a field of dozens on the right), alley_pilot, pilot 10 and 11 (in rows), 26 (round the ruin), 37 and 39 (in fronts), and the flats_w2 fence foot.
   - **Fix:** use 3 or 4 variants (crossed alpha quads, low clump, tall stalk) with random scale and lean.
   - Place them against fences, foundations, poles and kerbs, where a mower cannot reach, not scattered in mid-lawn.
   - Cap them at about 12 within any 20 m.
5. **The company rows do not read as built in one summer.** In data (plan_fill.py, building()), setback is rng.uniform per house, a quarter get 1.5 to 3.5 m extra, and three in ten turn ±3.5°. The flats_e2 north face mixes odd, double, house, house, double, double, double and odd. That contradicts layers.md: "each side of each company block is one house type built in one summer, about one in eight rebuilt".
   - **Fix:** give each block face one building line, one house type and one roof pitch, chosen per face.
   - Break that line only on the 1-in-8 rebuilt lots, and say which event caused each.
   - Drop the random turn, or give each turned house a stated cause (built on an older cellar, a corner lot squared to a cart track).
   - This also makes faces differ from one another, which lifts "distinct districts".
6. **Flats block faces are interchangeable at eye level.** Compare town_flats_w1, town_flats_e1, town_flats_e2 and pilot 21.
   - **Fix:** besides the one-type-per-face rule above, give each face one thing at head height that no other face has:
     - Ash: a run of enclosed porches.
     - Garrow: front-gabled doubles close together with no yards (peg 04, left column).
     - Court: the brick wall plus street trees.
     - Tanner: the block-wall terraces as now.
7. **The camera is inside a parked car in pilot/after/28_court_street_fronts.jpg.** Black arcs and torn roof panels fill the frame.
   - **Fix:** move the camera 2 m along the walk, or have the shot tool remove parked cars within 3 m of the camera.
8. **Spring Street has no evidence.** It was added this round, but no block view or alley view stands on it (z=88 between core_nw at 82.5 and core_n2w at 93.25).
   - **Fix:** add town_spring_street.jpg at eye height looking west from (0, 1.7, 88), and one looking east.
9. **The ruts in Ember Alley render as glossy blue-black streaks** (alley_flats_e2). They read as tar or water, not mud.
   - **Fix:** use a darker brown dirt material with soft edges for the ruts, and keep the asphalt-patch material off dirt alleys.

SEAM WITH THE GENERIC BLOCKS (not scored): **yes, it is a problem.**
- From town_air_from_south_west and _south_east, the flat-roofed tan and grey cubes along the east and south edges sit beside the new blocks and pull the eye.
- At eye level, the far ends of town_flats_e2 (grey boxes) and town_core_n2w (a blank beige mass) close on cubes, not houses.
- Until the street pass lands, fog or hold the air cameras so the cubes sit past the fog line. The eye-level views are then left closing on the nine blocks' own buildings.

KNOWN AND OUTSIDE THIS JOB (noted, not scored): blank street-name plates; no people or traffic; fog density; the generic outer blocks; the named buildings' own walls, including the school's blank back wall.

BEST THING: the back yards of the pilot block (pilot/after 17_water_alley_into_a_yard, 30_over_the_fence_west, 32_garages_on_water_alley, 38_hutches_from_water_alley). Every yard is someone's, used for that person's work and habits, and none is laid out like its neighbour. Copy that hand onto the Flats fronts and the alley edges.

VERDICT: **return.** The average is 3.56, below the pass line of 4. Defects 1 to 5 are the ones Jov would name: neat, straight, flat, and one random wobble in place of reasons.

PREVIOUS ROUND'S DEFECTS (read after scoring the above)
| From | Defect | Now |
| --- | --- | --- |
| K1 / L1 | flats_w2: unowned third, no school building, bare schoolyard | **Partly fixed.** The school stands. The yard is a named area with a fence, a hoop, court lines and parking bays. It still reads as an empty black plane in fog (my defect 3). |
| K2 / L2 | flats_w2 has no usable camera | **Fixed.** There are now a Furnace Street camera and an over-the-fence camera. |
| K3 | Flats fronts repeat one kit and line up too neatly | **Partly fixed.** Each face now has its own wall (block, brick or chain-link). The same octagonal shrub is still on Garrow and Tanner (pilot 33, 35, 40). The "turned slightly" is a random ±3.5° with no cause (my defect 5). |
| K4 | Linden Street closes on a blank grey shed | **Not fixed.** town_core_n2w still ends on a blank beige and grey mass with a long blank wall on the right. |
| K5 / L8 | Flat edges and the floating slab | **Slab fixed** (the air far clip is now 850 m). The flat-plane edges are unchanged; they are out of scope. |
| K6 | Court Street reads as a 500 m ruler from the air | **Not addressed.** No change is visible in town_air_from_north. |
| K7 / L-row | Flats west and Flats east look alike | **Not fixed** (my defect 6). |
| L3 | No alley or back view of the generated blocks | **Fixed.** There are 8 alley cameras. They show sheds, coops, garages and wash lines. |
| L4 | Flats yards thin, no outbuildings at the alley | **Fixed.** Sheds, coops and garages stand on the alley lines in every alley view. |
| L5 | Block shots close on fog, not on landmarks | **Not fixed.** The cameras still look along straight walks into fog, and no shot follows a planned sight line. |
| L6 | Mill Street parapets are boxy | **Little visible change.** town_core_nw and core_ne still show near-level flat parapets. |
| L7 | Seam east of Pell | **Unchanged.** It is scheduled for the street pass. |
