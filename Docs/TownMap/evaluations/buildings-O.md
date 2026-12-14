JOB: town map / the whole built town after the buildings pass (commit 7b41ba3, branch claude/project-thread-geg8x1). The pass added back doors on six places, the works family (WorksBuilder), depth on St. Brigid's and Dale's garage front.
EVALUATOR: O, working alone. I did not look for the other evaluator's work. I scored every gate-1 check and every rubric row before reading rollout1-K to N and round6-summary. I did not change any score after reading them.
DATE: 2026-12-13

EVIDENCE
- **Town shots:** all 64 in Docs/TownMap/town-buildings/, each looked at in full: 20 alley_, 11 outer_, 3 town_air_ and 30 town_<block>. They are fixed cameras at 1.7 m over the street, in the build's fog and flat light. town.txt gives no game hour. Also read: town.txt, verify.txt, simcli.txt and warnings.txt.
  - HEAD is 85e819c. It differs from 7b41ba3 only in deleting warmup.jpg, so the evidence is the same.
- **Works:** reading.md and works.txt. Looked at works_row, plain_row, works_00, works_00_back, works_03, works_06, works_07 and works_08_back. Also looked at seven in-town shots: town_00_lot_002, town_03_lot_037, town_05_lot_042, town_08_lot_218, town_10_lot_244, town_12_lot_253, town_bus_depot and town_warehouse.
  - I did not open the remaining six seed fronts, nine seed backs and six in-town works shots one by one. works_row shows all ten seeds together.
- **St. Brigid's:** reading.md and all 5 shots.
- **Dale's garage:** reading.md and both shots.
- **Back doors:** verify.txt, all 6 yard shots (34_) and 2 of the 6 inside shots (35_diner, 35_flats_tyler).
- **Data:** Docs/Town/harlan_mills.json (stats, back_doors, views, loss_events) and Docs/Town/walk_times.txt.
- **Pegs:** Docs/TownMap/pegs/_board.jpg and /mnt/project-files/visual-refs/05-rail-yard.png.
- **Limit:** I could not run Unity. Everything is judged from stills and data. I could not walk it, see it in motion, see it at dusk, or take my own shots. Where a shot is blocked or clipped, I say so and do not guess at what it hides.

VERDICT: **return.** The average is 3.67, below the pass line of 4. Nothing is below 3. Has a reason, filled and serves the game are each 4.

## Gate 1: hard checks (town-map part 8, plus the architecture checks this pass touches)

| Check | Result | Evidence |
| --- | --- | --- |
| needs.md, reading.md and layers.md exist | PASS | Docs/TownMap/ |
| Skeleton can be redrawn from memory | PASS | See question 2 below |
| Every bend, jog, dead end and gap is tagged with its layer | PASS (from the plan, not re-audited) | loss_events and views in harlan_mills.json stats |
| Every square metre is a lot, a street or a named open space | PASS | stats: unowned_m2 0. flats_w2 now has the school building (town_flats_w2_over_the_fence) |
| No bare ground over 10 m outside named open spaces | PASS, with a note | Lived-in lots: 0. 12 working yards are open by more than 10 m; the widest is 11.4 m. At eye level, the bus-yard gravel (town_loose_depot) and the asphalt at the substation (outer_substation) read as wide bare ground |
| Each landmark closes at least one street view | PASS | 11 sight lines in stats. Confirmed in shots: mill stack (town_flats_w1, outer_mill_street_west), steeple (town_depot_north), tannery chimney (outer_garrow_south), waterworks (outer_court_south, town_flats_e2), salt shed (outer_pell_south). outer_garrow_north_spire is weak: the spire is a few pixels in the fog |
| Each district differs from each other in 4 or more grain settings | PASS on data (grain_differences); weaker at eye level | See "distinct districts" |
| Each side of town ends differently | PASS | River and mill on the west (town_air_from_south_west), fields on the east (outer_lowell_north, town_loose_orchard), tannery and salvage on the south (outer_garrow_south, town_rail_3), ridge and woods on the north (town_loose_ridge), overpass (outer_under_overpass) |
| Ten trips traced; walk times in range | PASS | walk_times.txt: the longest corner-to-corner walk is 974 m (about 11.6 min); Tyler's and Elena's trips are under 4 min; changes are within 15 % (worst +14 % and -11 %) |
| Public route and back route for the main pairs | PASS | walk_times.txt: Lamplight to Kessler's is 84 m by the street or 163 m by the back way. The 6 back doors are keyed for staff or residents; verify.txt gives the way round without keys as 41 to 288 m |
| Privacy ladder in every district | PASS (data) | privacy_ladder in harlan_mills.json |
| Trees and ground drawn as layers | PASS | Alley surfaces differ by district: asphalt (alley_core_nw), gravel two-track (alley_core_n2w), dirt (alley_east_2) |
| Before and after at one scale, plus a close-up | PASS for the works | plain_row against works_row |
| Plan runs clean, anchors unmoved, TownBatch.Verify | PASS | verify.txt: 217 anchors reachable, 6 back doors ok, RESULT: PASS |
| Simulation tests | PASS | simcli.txt: 427 passed, 0 failed |
| No console errors / town warnings | PASS, with a note | warnings.txt: one fence piece on lot_057 stands on a street at (242, 261) and was left out |
| Works: triangle budget, 600 to 2,500 each | PASS | works.txt: 650 to 1,300 |
| Works: ten seeds, no two alike, all one type | PASS | works_row: sawtooth, monitor, barrel, gable and parapet tops; brick, corrugated and siding |
| St. Brigid's: within 6,000 triangles | NOT EVIDENCED | No triangle count for the church anywhere. Dale's "about 400" is also not measured |
| Doors, anchors and footprints unchanged | PASS | verify.txt |
| Evidence complete and usable | PARTIAL | These shots see nothing useful: town_00_lot_002 (camera inside a brown untextured wedge), 35_back_flats_tyler_inside (camera in a door jamb). These shots have a pole or sign post in the middle of the frame: town_loose_furnace, outer_east_fields, town_rail_2, outer_ridge_church |
| Whole town triangles | Noted, not judged | 11.13 M triangles (10.63 M at LOD0). Editor render 4.3 ms a frame |

Gate 1 passes, so gate 2 was scored.

## Gate 2: rubric (town-map part 9)

| Dimension | Score | Why, with shots |
| --- | --- | --- |
| Has a reason | 4 | **Works:** they stand where the reading puts them, along the rail and the west end. The County Transit yard (town_bus_depot, town_loose_depot), Tri-County Freight (town_warehouse) and Corbin Towing in a quonset (town_10_lot_244) each say what the ground is for.<br>**Losses** cluster by event: the south-east Flats are emptied (town_east_3, alley_east_3), the tannery is a ruin (outer_garrow_south), Pruitt Salvage is at the south edge (town_rail_3, town_loose_furnace).<br>**Back doors** trace to the people in them: "propped open with a brick for the dryer heat".<br>**Not 5:** some things have no cause I can find: a white sign board on legs inside a fence (alley_rail_1), red untextured cubes in the yard off Cinder Lane 3 (alley_rail_3), and a "HOTEL rooms by the week" ghost sign on a sawtooth works shed (works_00_back). |
| True to the pegs | 3 | **At street level** it belongs with peg 08 and visual ref 02: porches close to the walk, poles and wires, fog (town_pilot, town_flats_e1, town_orchard_hill).<br>**The core** does not reach peg 06. Mill Street is a short run of 2- and 3-storey boxes with plain flat tops (town_core_nw, outer_mill_street_west), not a continuous corbelled brick row.<br>**The works are too clean** beside visual ref 05: no rust streaks under the eaves, no patched sheets, no stains (works_03, works_06, town_12_lot_253, town_bus_depot). The reading promises "rust streaks from every fixing", and the shots do not show it.<br>**From the air** (town_air_from_north) it is a dense, even carpet of houses, not peg 01's town laid along a valley. |
| Learnable | 4 | **Spines:** Mill Street east to west, Garrow and Court north to south, the rail and river on the west.<br>**Landmarks** close views both ways on Garrow: the steeple north (town_depot_north) and the tannery chimney south (outer_garrow_south).<br>**Other markers:** the mill stack down Mill Street and Garrow (town_flats_w1); the waterworks closing Court (outer_court_south); the water tower in the air views.<br>**Gains this pass:** St. Brigid's now reads as a church from down the street (church_far). The County Transit and Tri-County Freight signs give the rail side two places to name.<br>**Not 5:** outer_garrow_north_spire loses the spire in the fog at its full length. |
| Filled | 4 | Yards, garages, sheds, tyres, wash lines and cars fill the blocks (alley_core_ne, alley_flats_e1, alley_orchard_low, town_library_block). The school block now has its building. The works lots have docks, offices and aprons (town_12_lot_253, works_07).<br>**Where it falls back to pattern:**<br>- Every back yard on Mill Street is the same set of steel door, light, bins and dumpster on a concrete path (34_back_* all six).<br>- The scrub tufts are one prop, scattered evenly over open ground (alley_east_3, town_east_3, alley_pilot). |
| Distinct districts | 3 | **Clear at a glance:**<br>- Rail: gravel, sheds, roll doors (town_rail_2, town_loose_depot).<br>- Ridge: iron fences, big trees (town_laurel_top, alley_laurel_top).<br>- Core: shopfronts (town_core_nw).<br>**Not clear:** the frame-house districts are interchangeable. town_core_n2e, town_pilot, town_flats_e1, town_library_block and town_east_2 are the same composition: walk centred, street to the right, the same house kit and siding colours on the left. Only the fence type tells them apart. |
| Edges | 4 | Each side ends differently and believably: river and mill west, ploughed fields east, tannery ruin and salvage south, wooded ridge and cemetery north, the Route 9 overpass in the north-west.<br>**Not 5:**<br>- The backdrop is one layer of flat grey triangle "card" conifers on every side (town_loose_lowell, outer_court_south, outer_pell_south, outer_garrow_south).<br>- outer_east_fields is a fence and fog with a pole in front of it. |
| Shows its losses | 4 | **Visible losses:**<br>- Boarded windows on houses (town_core_n2w, town_depot_north, alley_orchard_low).<br>- An emptied south-east (town_east_3).<br>- A salvage yard (town_rail_3).<br>- A ruin with its stack (outer_garrow_south).<br>- A "FOR RENT" shopfront (outer_mill_street_west).<br>- A boarded opening on a works shed (works_08_back).<br>Loss clusters where layers.md says it should. Not 5, because the works and Dale's show no decline: their paint is unbroken. |
| Works at eye level | 3 | **Good:** street views mostly close on something, and the alleys now change surface by district.<br>**Weak, from the street:**<br>- *Backs:* the new back walls read as flat panels at the very place this pass was meant to improve. Black window rectangles with no visible setback. Every back has floating black slanted "shadow" shapes with no object to cast them: 34_back_library_yard has three beside the windows, and they also appear in 34_back_hardware_yard, 34_back_laundromat_yard, 34_back_annex_yard and alley_core_nw.<br>- *Alleys:* still straight, one width, the same pole at the same place in every frame (alley_flats_w1, _e1, _e2, _east_2, _east_3, _pilot, _library_block).<br>- *Billboard backs:* boxes on legs read as floating crates (town_loose_mill_west, outer_under_overpass, town_rail_1).<br>- *A hole:* town_03_lot_037 shows sky through a notch at the top of a works wall and an open doorway with no door. |
| Serves the game | 4 | The back doors make route choice a choice about people. Tyler's back stair to the lot with the dead Corolla, the diner's kitchen door onto Lamplight Alley and the library's staff door down Library Lane give staff and residents a way out that others cannot take; without keys it is 107 to 288 m round (verify.txt). Kessler's, the Lamplight and the Wash-O-Mat now share one alley at the back (34_back_diner_yard, 34_back_hardware_yard, 34_back_laundromat_yard).<br>**Not 5:** nothing at the backs says who works there. The six back doors are the same steel door with the same light, so the player cannot tell the diner's back from the hardware's. |

**Average: 33 / 9 = 3.67.** Nothing is below 3. Has a reason, filled and serves the game are each 4. The average fails.

### Buildings in this pass, against architecture.md (noted, not separately scored)
- **Works:** a real step up from the 64-triangle plain boxes (plain_row against works_row).
  - Varied tops, bollards, block offices and roll-door hoods: the silhouettes read from down the street.
  - **Cover the textures in your mind:** the sawtooth, monitor and barrel shapes are still real buildings. The gable sheds (works_06, town_12_lot_253) are close to boxes with door pictures. The roll doors sit almost flush, the corbel band is barely visible, and windows are flat panels.
  - **Lived in:** "finished yesterday". No rust, streaks or patched sheets show at any distance, against visual ref 05.
- **St. Brigid's:** the most improved building.
  - Buttresses, hood moulds, a deep pointed portal, steps and water staining (church_corner, church_door).
  - **Against its reading:** the walls are smooth ashlar, not rough river stone. The drip stains repeat in identical rows on every course (church_side, church_door). From the street, the tower reads as a belfry sitting on the gable, not standing forward of the nave (church_street, outer_ridge_church).
- **Dale's:** stepped false front, piers, canopy, a sign and a bay interior seen through the glass (garage_corner).
  - **Against its story:** a red petrol pump stands on the forecourt, but the reading says "the pumps came out in the 80s". The stucco is spotless, although the reading promises slush and oil darkening at the foot. The roll doors are flush.

## Three questions

1. **Point at any bend, gap or block. Why is it like that?**
   - The empty south-east Flats (town_east_3) are the second shutdown and the blight grant.
   - The salvage yard at the end of Depot Road is Pruitt's (L-late).
   - The quonset on the rail side is a 1940s barrel shed, now Corbin Towing.
   - **What I cannot answer:** the red cubes in alley_rail_3; the white boards on posts behind fences (alley_rail_1, town_rail_2 sign blocking the camera); and why a rooming-house ghost sign sits on a sawtooth works shed.
2. **Close the map. Draw the town.**
   - The river and rail run on the west, with the mill and its stack at the west end of Mill Street.
   - Mill Street runs east past the Lamplight, the Annex, the library and Kessler's to the crossing bend and Corbin Road out to the fields.
   - Garrow and Court run south through the Flats to Furnace Street, the tannery ruin and the waterworks.
   - North, they climb to Linden, the park and Ridge, with St. Brigid's on Garrow's head and the water tower east.
   - Depot Road runs north and south along the rail: Dale's, the bus yard, the freight house and the overpass. Done.
3. **Tyler and Elena: how each gets home, and where they meet or avoid each other.**
   - Tyler: the Garrow flats to the Lamplight is 44 m on Mill Street. His back way is the back stair, the dead-Corolla lot and Lamplight Alley.
   - Elena: the library to her flat is 40 m on Mill Street's south side.
   - They meet at the bus shelter and the Wash-O-Mat, on the street both use.
   - She avoids the Lamplight's window by the library's staff door and Library Lane. He avoids the street by the alley.
   - This works on data. In the shots, the two backs they would use look the same.

## What must change to pass, ranked

1. **Back walls: remove the stray black shadow shapes and make each back its own.**
   - **Where:** 34_back_library_yard (three slanted black shapes beside the windows), 34_back_annex_yard (dark brick-patterned slants), 34_back_hardware_yard, 34_back_laundromat_yard, 34_back_diner_yard, and the backs seen from alley_core_nw.
   - **Fix:** take the fake-shadow decals off, or tie each to a real object that casts it (a fire-escape landing, an awning) and keep it inside that object's footprint.
   - Set the back windows 10 to 15 cm into the wall with a reveal.
   - Give each back door one thing from its place's line:
     - Lamplight: the grease drum and a milk crate seat.
     - Wash-O-Mat: the door propped open on a brick with lint at the dryer vent.
     - Kessler's: lumber racks and a pallet stack.
     - Library: a book drop and a staff bike.
     - Annex: the car-park dumpster only.
     - Flats: the back stair to the dead Corolla.
2. **Works: weather them to the reading.**
   - **Where:** works_03, works_06, town_12_lot_253, town_bus_depot, town_warehouse, town_10_lot_244.
   - **Fix:** rust runs below every eave and from every fixing on tin; one sheet in eight a different colour.
   - Darken the base 0.6 m where slush splashes.
   - Stand the roll doors 6 to 12 cm proud on a visible track, or set them back 15 cm with a dark reveal.
   - Make the corbel band on the brick sheds read at 30 m: two courses, a 14 to 20 cm step.
   - Do the same to Dale's: stains at the foot, oil under the bays.
   - Either take the petrol pump off or rewrite the line ("Dale kept one pump as a sign").
3. **Fix the broken pieces in view.**
   - town_03_lot_037: close the notch at the wall top and put a door, or a dark interior, in the opening.
   - alley_rail_3: replace the untextured red cubes with the stock their lot names, or texture them.
   - town_00_lot_002: find the brown untextured wedge and texture or remove it.
   - town_loose_mill_west, outer_under_overpass, town_rail_1: give billboard backs a frame of posts and braces, not a solid box.
   - "Spider" stick bushes on open gravel and lawn (garage_street, outer_depot_road_south, outer_ridge_church): turn them into upright scrub, or put them against a fence.
4. **Make the frame-house districts tell apart at a glance.** This was raised in rollout1-K, M and N and is still there.
   - **Where:** town_core_n2e, town_pilot, town_flats_e1, town_library_block, town_east_2.
   - **Fix:** give the east-of-Court 1920s faces another house type and roof (hipped foursquares, asbestos shingle). Give the Ridge foot street trees in a line, and keep the company doubles to Garrow.
5. **Alleys: break the one composition.**
   - **Where:** alley_flats_w1, alley_flats_e1, alley_flats_e2, alley_east_2, alley_east_3, alley_library_block, alley_pilot. Each has the same pole at left-third, the same straight width and the same fog end.
   - **Fix:** close each alley's far end on something (Kessler's closed end shows how). Let garages and fences sit over or behind the line by 0.5 to 1.5 m with a cause, and stop poles landing in the same place in every frame.
   - Ember and Eleventh Alley ruts still render as glossy blue-black streaks (alley_flats_e2, alley_east_2): give them a matte brown dirt.
6. **Evidence and budgets.**
   - Reshoot town_00_lot_002, 35_back_flats_tyler_inside, town_loose_furnace, outer_east_fields, town_rail_2 and outer_ridge_church with a clearance test of at least 1 m around the camera.
   - Measure St. Brigid's and Dale's triangles and add them to the evidence.
   - Give a game hour in town.txt.
7. **St. Brigid's, smaller items.**
   - Bring the tower's lower stage forward of the gable so it reads as a tower from Garrow Street.
   - Break the repeated course-by-course drip pattern so no two courses stain alike.
   - Rough up the walling toward the river stone the reading names.

BEST THING: St. Brigid's. The buttresses, the deep portal and the hood moulds take light in flat November fog (church_corner, church_door). It closes Garrow Street north and gives the town its top (church_far, town_depot_north). The back-door route data is a close second: verify.txt proves a keyed back way for each of the six places, and walk_times.txt shows each one is a real choice.

## Previous round (read after scoring)

I read rollout1-K, L, M and N and round6-summary only after the scores above were set. I did not change any score.

| Earlier defect | Raised in | Now |
| --- | --- | --- |
| flats_w2 a third unlotted, school has no building, no usable camera | K | **Fixed.** The school building and lot are there, and the camera works (town_flats_w2, _over_the_fence) |
| Seam: blank tan cubes next to detailed blocks | M, N | **Fixed.** No untextured generic cubes in the air views or the block views. The rail side is now dressed works |
| Street views close on nothing | K, N | **Mostly fixed.** Stack, steeple, tannery, waterworks and salt shed close their streets. outer_garrow_north_spire is still weak in the fog |
| Linden closes on a blank grey shed | K | **Fixed.** town_core_n2w ends on houses and trees |
| Spotless sidewalks | M, N | **Partly fixed.** Cracks, stains, patches and gum spots now show (town_core_ne, town_laurel_top, town_east_2). The slab grid and kerb are still even everywhere |
| Alleys straight, one width, no closure, one composition | M, N | **Partly fixed.** Surfaces now differ by district, and Kessler Alley has a closed end. Width, straightness and the repeated pole-left framing remain |
| Ember Alley glossy blue-black ruts | M | **Still there,** and spread to Tenth and Eleventh Alleys and Sexton Lane |
| Schoolyard a black plain with scrub cones at the fence | M, N | **Partly fixed.** The building is in and faint lines show. The asphalt is still near-black and the cone scrub is still at the fence foot |
| One scrub tuft prop scattered evenly | M, N | **Still there** (alley_east_3, town_east_3, alley_pilot, flats_w2) |
| Faceted shrubs | N | **Still there** (alley_core_n2e, alley_orchard_hill, alley_orchard_low) |
| Frame-house districts interchangeable | K, M, N | **Still there** |
| Camera clearance (inside a car, blocked) | M, N | **Still there in a new form:** poles and posts in the middle of the frame, and one camera inside geometry |
| **New this pass** | | Black shadow decals on the backs. Identical back-door kit at all six places. Works with no weathering. Hole and notch on lot_037. Untextured red cubes and brown wedge. Stick-spider bushes. The petrol pump contradicts Dale's line. No church triangle count |
