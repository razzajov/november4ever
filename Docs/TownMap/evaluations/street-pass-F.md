# Evaluation F: the street pass, whole town (independent)

```
JOB: town map / street pass, Harlan Mills whole town (branch tip 7f0144e; build, shots and checks at 3025693)
```

## EVIDENCE

- **Shots.** I took no shots of my own. Unity runs on another machine, and this is a limit of this evaluation. I looked at every image cited here, all taken at 3025693 from the fixed cameras logged in `Docs/TownMap/town/town.txt`:
  - block views: town_core_nw, town_core_ne, town_core_n2w, town_pilot, town_library_block, town_flats_w1, town_flats_w2, town_flats_w2_over_the_fence, town_east_2, town_east_3, town_rail_1, town_rail_2, town_rail_3, town_depot_north, town_orchard_hill, town_orchard_low, town_laurel_top, town_park_block, town_loose_depot, town_loose_mill_west, town_loose_ridge
  - alley views: alley_core_nw, alley_flats_w1, alley_east_2, alley_kessler_closed_end, alley_library_block, alley_rail_1, alley_rail_2
  - outer views: outer_mill_street_west, outer_east_fields, outer_pell_south, outer_under_overpass, outer_court_south, outer_lowell_north, outer_ridge_church, outer_garrow_south, outer_depot_road_south
  - air views and crops: town_air_from_south_west, town_air_from_south_east, town_air_from_north, far_landmarks_crops
  - door: door_diner_door
  - pilot: pilot/after/00_plan_from_above, pilot/after/04_low_air_back_yards
  - plan drawings: Docs/Town/review/skeleton.png
  - pegs: Docs/TownMap/pegs/_board.jpg
- **Game hour.** The shots carry no game hour in their logs. All of them show the same flat overcast daylight with fog.
- **Logs.** verify.txt, build25_checks.txt, build24_checks.txt, simcli.txt, console.txt, warnings.txt, pilot.txt, triangles.txt.
- **Pre-street-pass walks.** `git show dab175d:Docs/TownMap/town/verify.txt`.
- **My own analysis** (python, scripts in /tmp/evalF, not committed):
  - walk distance and anchor moves against dab175d, re-derived from both verify files;
  - named places' street, side and order against `git show dab175d:Assets/StreamingAssets/Data/town/harlan_mills.json`;
  - street bearings and straight runs from the game layout;
  - ownership coverage: lots, areas and paved ground within the 30 block rects of the game's lots file;
  - largest empty circle per lot, from the plan's footprints, items and trees;
  - a top-down render of the game's ground, lots and buildings;
  - a rerun of `plan_town.py` on an exported copy of HEAD (output: "no problems");
  - a read of the generator code that places the mill stack (`Assets/Town/Runtime/TownAreas.cs`, `Mill`).
- **Calibration.** `/mnt/project-files/visual-refs/_verdicts/` does not exist, so I could not calibrate against Jov's past verdicts. Pegs used: `Docs/TownMap/pegs/` (the same ten as `visual-refs/town-map/`).

## GATE 1: hard checks (playbook part 8)

| Check | Result |
| --- | --- |
| needs.md, reading.md (three real towns named, measured), layers.md exist | **Pass** |
| Skeleton can be redrawn from memory | **Pass.** `Docs/Town/review/skeleton.png` is a cross with a long top, and I could redraw it (question 2) |
| Every bend, jog, dead end and gap tagged with its layer | **Pass on the plan.** `layers.md` and the plan's `layer` fields; plan_town.py reports no untagged mark |
| Every square metre a lot, a street or a named open space | **Pass, with a remainder.** Plan: `unowned_m2 0`. Game lots file: 3,669 m² of 341,161 m² inside the block rects (1.1%) is not lot, area or pavement. The largest piece is 729 m² at (-273, -279), beside the salvage gate, 20.6 m across |
| No bare ground over 10 m across outside named open spaces | **Fail (soft).** By my count from the plan's own footprints, 24 of 284 lived-in house lots have lawn or rough grass open by more than 10 m, the plan's `stats` say 0, and the rail-side yards look bare at eye level (details below the table) |
| Each landmark closes at least one street view, checked by sight line | **Fail for the stack.** The plan's sight line says it closes Mill Street west, but the game builds it 58 m off that line (details below the table) |
| Each district differs from each other in four or more grain settings | **Pass.** `grain_differences` gives 6 to 8 |
| Each side of town ends differently | **Pass** (details below the table) |
| Ten most travelled trips traced, walk times in range | **Pass.** Edge to edge 7.4 min, corner to corner 11.6 min, daily trips under 4 min |
| Important pairs have a public and a back route | **Fail in the game.** The plan traces both, but the back ways for trips 1, 2, 4 and 10 in `walk_times.txt` start at `back_door_*`, and no back door is built |
| Every privacy rung in every district | **Pass on the plan** (`privacy_ladder`) |
| Trees and ground drawn as layers | **Pass.** 10,621 trees and 15 ground materials in the lots file |
| Before and after at one scale, plus a one-block close-up | **Pass.** review/before_after_map.png, before_after_pilot_block.png, pilot/before and after 00_plan_from_above |
| plan_town.py runs clean | **Pass.** Rerun on a copy: "no problems" |
| keep_anchors unmoved | **Pass.** 0 moved more than 0.1 m from dab175d |
| Built stretch of Mill Street unmoved | **Pass.** Mill runs -104 to 104 at 90 degrees |
| Named places keep street, side and order | **Pass.** Only change: pike_house and hanrahan_house are on `ash_east`, which is Ash Street's 1926 segment. St. Brigid's moved 45 m along Ridge, same street and side |
| Bus stops unmoved | **Pass.** stop_depot 0.92 m, the rest 0.00 m |
| Walk times between named places within 15% | **Fail** (details below the table) |
| Simulation tests | **Pass.** 422 of 422 |
| Console | **Pass.** Only the Unity licensing line |
| Mill Street lot widths agreed with the shop-front thread | **Not verifiable** from the evidence I was given |
| Playbook part 7: "One range may be broken" | **Fail.** Two are broken (details below the table) |

**Bare ground, in detail.**
- The 24 lived-in lots include:
  - lot_468 (184, 182), 17.3 m;
  - lot_466 (153, 142), 15.0 m;
  - lot_455 (243, 102), 14.4 m;
  - lot_465 and lot_467 on Hill Lane and Alder, about 14 m;
  - lot_091 (-76, 239), 12.7 m.
- I count lawn and rough grass as open ground. The plan's count of 0 must use another rule, and the gap should be explained.
- At eye level the rail-side working yards read as bare gravel more than 10 m across:
  - Depot Road south (town_rail_3);
  - the trailer apron (town_loose_depot);
  - the gravel by Dale's (outer_depot_road_south).

**Landmarks, in detail.**
- Garrow north closes on the steeple (town_depot_north; far_landmarks_crops, right).
- Garrow south closes on the tannery chimney (town_flats_w1, outer_garrow_south).
- Court south closes on the waterworks (outer_court_south).
- Pell south closes on the salt shed (outer_pell_south).
- The mill stack does not close Mill Street west:
  - The plan's sight line puts it at (-372, 0), dead on the street's axis.
  - `TownAreas.Mill()` ignores the area's `stack` field and builds it at the papermill rect's `xMax - 9, yMin + 109`, which is about (-337, -58).
  - From the Lamplight's side of the street the view runs into grey fog (outer_mill_street_west; far_landmarks_crops, left). build25_checks.txt says so itself.
- No shot looks up Alder at the water tower. It shows only from the air and over the schoolyard (town_flats_w2_over_the_fence).

**Edges, in detail.** West is the river, the mill and the tracks. North is the woods and the bypass. East is fields behind a verge and fence. South is the waterworks, the woods and the branch bank.

**Walk times, in detail.**
- Dale's garage and its four sub-anchors are 16 to 17% shorter (308-321 m becomes 255-268 m).
- exit_corbin_road is 23% longer (365 m becomes 450 m).
- end_tower_lane is 16% shorter (567 m becomes 474 m).
- street-pass.md accepts these on the maker's say-so. Dale's is a named place on a schedule, so the check fails as written.

**Broken ranges, in detail.**
- reading.md breaks the block long side ("the one range broken").
- layers.md also breaks the 250 m straight run: Garrow 605 m, Court 500 m, Pell 338 m, Linden, Spring and Mill 208 to 219 m, all dead straight at 0 or 90 degrees.

**Gate 1 does not pass cleanly.**
- The stack, the walk times, the back routes and the second broken range all fail as written.
- The bare-ground failure is soft.
- The playbook says to stop at the first failure. I go on to Gate 2 because the two-evaluator pilot process needs the scores, and the verdict does not depend on it.

## GATE 2: rubric (playbook part 9)

| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | **4** | The bends, jogs and gaps all trace to layers.md, but two things in the built town have no cause on the ground: the stack off its street, and the mill drawn as two boxes in its bounding rect instead of the plan's buildings. |
| True to the pegs | **3** | It is a plausible mill town, but set beside peg 01 or 02 the air views show a wide flat valley floor, plain box mill buildings and smooth bulging hills, not a grid squeezed into a wooded valley. |
| Learnable | **4** | There is a clear cross of Mill and Court, with Garrow and Pell closed at both ends by the steeple, chimney, waterworks and salt shed, but the main spine has no landmark at its west end. |
| Filled | **4** | Ground is 99% owned in the game data, and the pilot block and alleys are full of particular use, but the rail-side yards and some Ridge lawns open more than 10 m. |
| Distinct districts | **4** | You can tell where you are in one glance: brick shopfronts, frame houses with chain-link, iron fences and big trees on the Ridge, sheds on Depot Road. The Flats and the lower hill streets are the closest pair. |
| Edges | **4** | Each side ends differently, and the east now has a verge and a fence, but from the air the east field is one ploughed texture and the hills are smooth shapes. |
| Shows its losses | **4** | Loss clusters: the emptied south-east blocks show plainly in town_air_from_south_east, Mill Street's gaps are paved, and each empty lot has its own evidence, though the eye-level views of those blocks read as "trees on grass" more than as named losses. |
| Works at eye level | **3** | The cross streets close well and the alleys are good (alley_flats_w1, alley_kessler_closed_end), but the most-walked view, Mill Street west from the Lamplight, ends in fog; the rail edge is flat box views (town_rail_2, town_loose_depot); a parked trailer fills the fixed crossing shot (town_rail_1); and the doorway of the town's main room shows gravel (door_diner_door). |
| Serves the game | **3** | The alleys exist and the Flats have real back ways, but the four core trips where avoidance matters most (Lamplight to Kessler's, to the Wash-O-Mat, to the library, Garrow flats to the Wash-O-Mat) must start out the front door onto Mill Street, because no back door is built. |

**Average 33 / 9 = 3.67.** *Has a reason* 4, *filled* 4, *serves the game* 3. This misses the pass line: the average is under 4, and *serves the game* is under 4.

### The three questions

1. **"Point at any bend, gap or block. Why is it like that?"**
   - Mill Street's 8 degree bend at the crossing is where the railway survey and the turnpike met (L2).
   - Tanner, Ash and Furnace jog 8 m at Pell because the 1926 addition was staked from another point (L5).
   - Lowell and its cross streets lean 3.5 to 4 degrees because they were squared to the turnpike (L5).
   - West Furnace swings 20 degrees to meet Depot Road for the coal trucks (L3).
   - The empty south-east blocks are the two shutdowns and the blight grant, each dated (L7).
   - Garrow runs dead straight for 605 m because one company surveyor laid it in one summer (L3), declared as a broken range.
   - I found no street mark whose only reason is "to look less regular."
   - Two built things fail the question:
     - The mill stack stands 58 m south of the street it is meant to close. The code puts it at a fixed offset inside a rectangle, not where the plan puts it.
     - The mill buildings are two plain boxes set in the area's bounding rect. These are generator conveniences, not layers.
2. **"Close the map. Draw the town."**
   - Mill Street runs west to east: the chained mill gate, the crossing and the Millrace, the Lamplight and the shelter, then Corbin Road out to the fields.
   - Court Street crosses it, up to the park gate and the memorial with the church steps above, and down through the Flats to the waterworks.
   - Garrow is parallel on the west, from the steeple down to the tannery chimney. Pell is parallel on the east, from the water tower down to the salt shed.
   - Depot Road curves along the tracks and river on the west, under the bypass.
   - Ridge Avenue arcs across the top, with Laurel, Orchard and Hill Lane on the contours to the north-east.
   - Past Pell the 1926 streets lean slightly and empty out towards Lowell and the fields.
   - I could draw it without the map.
3. **"Pick two locals who know each other. Trace how each gets home. Where could they meet, and where could one avoid the other?"**
   - Tyler finishes at the Lamplight (-42, 15) and walks 44 m west along Mill Street's north side to the Garrow Street flats (-86, 6.5).
   - Elena leaves the library (44, -6.5) and walks 40 m east along the south side to the Pell Street flats (84, -6.5).
   - Their homeward paths never overlap. They meet on purpose or by chance between the Wash-O-Mat, the shelter and the library bench, the stretch both cross for errands, and at the 07:00 bus.
   - Tyler can avoid her by turning off Mill Street into Lamplight Alley and staying behind the north row. He gets there along Garrow, after 62 m in view on Mill Street, since there is no kitchen door.
   - Elena can avoid him by Library Lane behind the south row, after leaving by the front door for the same reason.
   - So there is an answer, but at the two doors that matter most the back way starts in full view.

## Pilot question: would Jov reject it as flat, boxy, too straight or too neat?

**Partly, yes.**
- The residential blocks would not be rejected. The pilot block from above (pilot/after 00) and the low air view of the back yards (04) are irregular, lived in and particular. The alleys hold up at eye level (alley_flats_w1, alley_east_2, alley_kessler_closed_end).
- **Flat.** The town sits on a broad, even plane in every air view. The east field is one striped texture (town_air_from_south_east, outer_east_fields). The rail edge is level gravel and asphalt with nothing standing on it (town_rail_3, town_loose_depot).
- **Boxy.** Several things are bare boxes:
  - the mill is two plain boxes (town_air_from_south_west);
  - the Depot Road works are plain sheds (town_rail_2, outer_depot_road_south);
  - the lot_046 trailers are slabs on posts (town_loose_mill_west, town_rail_1);
  - Pruitt's is a level board box (town_rail_3);
  - the bypass deck is a thin beam (outer_under_overpass).
- **Too straight.** Garrow, Court and Pell are 338 to 605 m long and dead straight on a true grid, with every block square, and the air views show it. The reason is written down. Jov has rejected "too straight" before and will see the grid before reading the reason.
- **Too neat.** Kerbs are continuous and every sidewalk is the same clean slab size, only tinted by district (every street shot).

## COMPARED WITH GOLD (the pilot block, Docs/TownMap/pilot/after)

- **Equal** on yards, alleys and the Flats street fronts. The roll-out carries the pilot's rules (town_pilot, town_library_block, alley_library_block).
- **Worse** on the industrial ground, the mill, the landmarks down the main street and the edges seen from the air. The pilot did not have to carry these.
- **Better** in that the north-south street ends now close on something at both ends.

## DEFECTS (each located, each with a fix)

1. **The mill stack is off Mill Street's axis, so the main spine has no landmark at its west end.**
   - Where: `Assets/Town/Runtime/TownAreas.cs`, `Mill(Rect r)`. The stack is placed at `r.xMax - 9, r.yMin + 109`, about (-337, -58). The layout's papermill area holds `"stack": [-372, 0]`, and the plan's view list counts on it.
   - Seen in: outer_mill_street_west; far_landmarks_crops (left); build25_checks.txt.
   - Fix: read the area's `stack` point and build the stack there. Make it about 45 m, per the plan.
   - Then add a fixed camera at the Lamplight door looking west, and require the stack's silhouette to show in it.
2. **The mill is two plain boxes in its bounding rect.**
   - Where: same function. The `Solid()` boxes are laid out by fractions of the rect, not by the plan's mill buildings and layers. Seen in town_air_from_south_west (left middle) and town_air_from_north (right).
   - Fix: build the mill's buildings from the plan, each with its own layer:
     - the machine halls with a saw-tooth or monitor roof;
     - the finishing plant;
     - the siding and chip pad;
     - a water tower or tank;
     - conveyor bridges.
3. **No back doors, so the core back ways start on Mill Street.**
   - Where: the plan's `back_doors`: the diner kitchen onto Lamplight Alley at (-42, 37.5), the Wash-O-Mat, the Garrow Street flats, Kessler's, the library staff door and the Annex. walk_times.txt trips 1, 2, 4 and 10 depend on them.
   - Fix: build at least the Lamplight kitchen door and the library staff door before this merges. Each needs a door, an anchor and a navmesh link, done with the architecture thread's agreement.
   - Alternatively, rewrite those trips' back ways and needs.md to start at the front door, and accept the lower score.
4. **Walk times outside 15 percent.**
   - Where: Dale's garage and its four sub-anchors, -16 to -17%; exit_corbin_road, +23%; end_tower_lane, -16% (build25_checks.txt).
   - Fix: put Dale's lot 5 to 10 m further up Depot Road, which keeps it across from the yard gate. Or have the lead amend the playbook's rule for end-of-street markers and record Dale's as the one exception.
   - Either way, the hard check should not fail on the maker's own acceptance.
5. **Gravel inside the Lamplight's open doorway.**
   - Where: door_diner_door. The lot's gravel cover shows across the threshold and under the stools, the first thing the player sees entering the most important room.
   - Fix: cut every named building's footprint out of the lot ground covers in `build_lots.py`, or carry the interior floor out to the door line.
6. **Parked trailers read as boxes on posts, and one blocks the crossing camera.**
   - Where: lot_046 trailers at (-251.6, -16.2) and (-251.6, -25.8), 12 m long. town_rail_1 is a 2 m view of a blank siding-clad box end; town_loose_mill_west shows a 30 m brown slab on stilts.
   - Fix: use a box-trailer model with axles, tyres (some flat), landing legs and rust. Angle them unevenly.
   - Move the rail_1 fixed camera, or move the first trailer, so the crossing and the tracks show.
7. **Rail edge views are flat planes and blank sheds.**
   - Where:
     - town_rail_2: Depot Road's east side, a windowless corrugated box;
     - town_loose_depot: a grey shed and a bare gravel apron;
     - town_rail_3: Pruitt's board enclosure with a level top round empty gravel;
     - outer_depot_road_south: the yard opposite Dale's.
   - Fix:
     - give each works shed a roll-up door, a man-door, a sign, a lean-to and stock against it;
     - break each board fence with sag, height changes, a gate and a missing panel;
     - put something high enough to show over Pruitt's fence (a wreck stack, a crane jib);
     - let ruts, puddles and weeds cut the gravel into lanes.
8. **Ridge and hill lawns open more than 10 m.**
   - Where: lot_468 (184, 182) 17 m; lot_466 (153, 142) 15 m; lot_455 (243, 102) 14 m; lot_465 (124, 144) and lot_467 (174, 149) 14 m; lot_091 (-76, 239) 13 m. Measured from the plan's footprints, items and trees, counting lawn and rough grass as open.
   - Fix: give each one what its household implies: a specimen tree, a garden, a woodpile, a play set or a parked car.
   - Reconcile `stats.lots_open_by_more_than_10m` with a measure that treats lawn as open, so the plan's self-check and the evaluators agree.
9. **The east field is one flat texture from the air.**
   - Where: east_fields (282..460, -399..12) in town_air_from_south_east, and outer_east_fields (a ploughed stripe behind chain-link with barbed wire).
   - Fix:
     - split the field with a headland, a hedgerow along the old lot lines and a second crop or stubble;
     - use a wire-and-post farm fence rather than security chain-link;
     - run the plan's pylon line across it;
     - let the terrain's farm ridge rise within 200 m of Lowell.
10. **Unowned remainder by the salvage gate.**
    - Where: 729 m², 20.6 m across, at (-273, -279), between the salvage yard area and the end of Depot Road in the game's lots file.
    - Fix: extend Pruitt's area or the road's turning apron to cover it, and give it one use (a turning circle, a dumped wreck).
11. **Kerbs and sidewalks too clean.**
    - Where: every street shot. Examples: town_core_nw, town_flats_w1, town_park_block.
    - Fix: by upkeep of the fronting lot, tilt and heave some slabs, replace some with asphalt or dirt, and let grass fill the joints in the Flats and east of Pell. Drop the kerb at drives, and let the kerb line wander slightly.

## BEST THING

The alleys and back yards. alley_flats_w1, alley_east_2, alley_kessler_closed_end and pilot/after 04_low_air_back_yards look like Johnsonburg's backs in peg 04:
- two gravel ruts with grass between;
- fences of every kind, mended in pieces;
- garages on the alley line;
- a closed end with a gate the neighbours still use;
- vans and cars parked where a household would park them.

The street ends closing on the tannery chimney, the steeple, the waterworks and the salt shed come second. They are worth copying to every long street.

## VERDICT: **return**

- The average is 3.67, and *serves the game* is 3. That misses the pass line: nothing below 3, an average of 4 or more, and 4 or more on *has a reason*, *filled* and *serves the game*.
- In Gate 1, the walk-times check, the landmark check for the mill stack and the one-range rule all fail as written.
- The changes that would move the score most are defects 1 and 3:
  - Put the stack where the plan's sight line puts it.
  - Build the Lamplight kitchen door and the library staff door.

  The first would lift *learnable* and *works at eye level*. The second would make the alley network the route choice the game was designed around, and would lift *serves the game*.

---

## Previous rounds

Written after scoring. Compared with street-pass-C.md and street-pass-D.md. My scores were not changed.

**Fixed**
- stop_depot is back: 0.92 m from dab175d, against 5.2 m in D2 and C8.
- The cemetery walk is back within 15 percent: 407 m and 477 m (D1).
- The school's rear wall now has two rows of windows (C5, D8, partly): town_flats_w2_over_the_fence.
- Rail-side workshops are no longer houses (C2): they are sheds and warehouses (town_rail_2, town_loose_depot).
- The barbed wire in alley_rail_1 now ends at its post (D9).
- The east edge has a grass verge and a fence between road and field (C3 and D7, partly): outer_east_fields.
- The Ridge reads differently from the Flats (C6): iron fences, big street trees and set-back houses (town_laurel_top, town_orchard_hill).
- Mill Street's west end now carries a far-landmark material. The steeple reads through fog at 440 m (C4 and D12, partly).

**Still present**
- No back doors (C1, D3). This is still the deciding defect (my 3).
- Walk times over 15 percent for Dale's garage, exit_corbin_road and end_tower_lane (D1). They are now recorded as accepted, but the check still fails (my 4).
- Gravel inside the diner doorway (D4): door_diner_door (my 5).
- Trailers read as slabs on posts (C7, D5). town_loose_mill_west and town_rail_1 are unchanged in kind (my 6).
- Mill Street still ends in fog to the west (C4, D12). The cause is now located: the stack is built 58 m off the axis (my 1).
- Long level board fences round empty gravel at the south end of Depot Road (C12, D8): town_rail_3 (my 7).
- One sidewalk kind with continuous kerbs (C9, D "too neat"). It is tinted by district but not broken (my 11).
- The bypass is still a thin beam with no pier in frame (C11): outer_under_overpass.
- Open lawns on hill lots (D10). The lots differ (lot_096 is now 11.7 m by my measure), but 24 lived-in lots are still over 10 m (my 8).
- The east field is still one ploughed texture from the air (C3, D7; my 9).
- Cone weeds in rows along the schoolyard fence (C13): town_flats_w2.
- Woods (C10, D13) are bare November trunks now (town_loose_ridge), but the north woods from the air are still an evenly spaced grid of the same tree (town_air_from_north, foreground).
