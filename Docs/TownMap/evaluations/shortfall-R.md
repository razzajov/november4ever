# Evaluation R: town map, shortfall pass (HEAD a417c39)

```
JOB: town map / Harlan Mills, whole town as built (shortfall pass after buildings-O/P)
EVALUATOR: R, working alone. Did not read shortfall-Q.md. Scores below were written
           before reading buildings-O.md and buildings-P.md; the "Previous round" section
           was added afterwards and no score was changed.
```

## EVIDENCE

- All 82 stills in `Docs/TownMap/town-shortfall/`, each looked at in full: 3 aerials, 27 `town_*` street shots, 20 `alley_*` shots, 16 `close_*` shots, 11 `outer_*` shots, `works_town_00_lot_002`, `35_back_flats_tyler_inside`.
- Game hour 16:30, weekday in November (town.txt). Fixed cameras from the shot script, eye height about 1.7 m.
- `town.txt`, `verify.txt` (RESULT: PASS), `simcli.txt` (427 passed, 0 failed), `warnings.txt` (no warnings in verify, works or shots logs).
- Data: `Docs/Town/harlan_mills.json` (stats, views, privacy_ladder, grain_differences, edges), `Assets/StreamingAssets/Data/town/harlan_mills_lots.json` (427 lots, 21 alleys, 2,563 fences, 10,194 trees, 27 area_dress items) queried with Python, `Docs/Town/walk_times.txt`.
- Pegs: `Docs/TownMap/pegs/_board.jpg` and `pegs.md`.
- Changes: `git log 0e75b97..a417c39` (51364c2 districts, ab6b7d3 alleys/schoolyard/forecourt, 570f432 camera rule, 9f5813f vehicles settled, f2d2dac pipeline yard vehicles, a417c39 evidence).
- **Limit:** I could not run Unity. Everything is judged from stills and data. Nothing was seen in motion, so walking pace, pop-in and LOD changes are not judged.

## GATE 1: hard checks

| Check | Result | Evidence |
| --- | --- | --- |
| `needs.md`, `reading.md`, `layers.md` exist, real towns named | PASS | `Docs/TownMap/`; reading names Johnsonburg, Tyrone, Westernport |
| Skeleton redrawable from memory | PASS | I can: river and mill west; Mill Street the east-west spine from mill gate to Corbin Road; Garrow and Court/Pell running south into the Flats; rail yard and bypass north-west; ridge with church, park and water tower north; Tanner Hill and the branch embankment south; fields east past Lowell |
| Every bend, jog, dead end, gap tagged with a layer | PASS (data) | `layer` tags in the plan; layers.md "marks added" table. Spot-checked, not exhaustively |
| Every square metre is lot, street or named open space | PASS | `stats.unowned_m2 = 0`; 427 lots |
| No bare ground over 10 m outside named open spaces | PASS on the worker's script, FLAGGED | The plan says 0 lived-in lots are open by more than 10 m. My rough rescan of the lots file disagrees on a few Ridge and Orchard lots (lot_100 about 16 m, lot_456 and lot_458 about 15 m). The scan treats buildings as rectangles with my guess at the yaw sign, so it may be wrong. But `town_orchard_hill` shows a lawn wider than 15 m with nothing on it, right of frame, so the doubt is real. Needs one independent script |
| Each landmark closes a street view | PASS | 11 sight lines in `stats.views`. Seen in stills: steeple (`town_depot_north`, `outer_garrow_north_spire`), mill stack (`town_flats_w1`, `outer_mill_street_west`), waterworks (`outer_court_south`), salt shed (`outer_pell_south`), tannery chimney (`outer_garrow_south`), church (`outer_ridge_church`) |
| Districts differ in 4 or more grain settings | PASS | `grain_differences` 6 to 8 for every pair |
| Each side ends differently | PASS | Mill gates and river (W), bypass and on-ramp (NW), ridge woods (N), Tanner Hill and embankment (S), fields and Corbin Road (E) |
| Ten trips traced, walk times in range | PASS | `walk_times.txt`: longest 974 m (11.6 min), daily trips 0.3 to 4.5 min, "Problems: none" |
| Public route and back route for main pairs | PASS | All 10 traced trips have both |
| Privacy ladder in every district | PASS (data) | `privacy_ladder` has all four rungs for core, flats, rail and ridge |
| Trees and ground drawn as layers | PASS | trees by kind, ground per lot |
| Before/after at one scale, one-block close-up | PASS | `Docs/Town/review/before_after_map.png`, `before_after_pilot_block.png` |
| plan_town clean, anchors, bus stops, walk times within 15%, sim tests | PASS | verify RESULT: PASS, all anchors reachable; worst walk change +14% (Sunny's to footbridge); SimCli 427/0 |
| Unity logs clean | PASS | `warnings.txt` none |

Gate 1 passes on the scripts the project has. The bare-ground check is flagged, not failed. An independent largest-empty-circle script should be run before the next pass. Gate 2 was scored in full as asked.

## GATE 2: rubric (town-map part 9)

| Row | Score | Why |
| --- | --- | --- |
| **Has a reason** | 4 | `layers.md` is thorough and the strongest marks show their causes on screen: the stack at the end of Garrow (`town_flats_w1`), the Voss blank wall and cut bank on Garrow (`town_depot_north`), and the gated end of Kessler Alley (`alley_kessler_closed_end`). It falls short of 5 because several large things on screen have no visible cause. The 70 m bare schoolyard (`town_flats_w2_over_the_fence`) has no cause, and neither do the two posts and lumber standing in Depot Road (`town_rail_2`) or the evenly spaced trees across the emptied east blocks (`alley_east_3`). |
| **True to the pegs** | 3 | It is a plausible rust-belt town, but the generic version. The pegs are a town walled in by steep wooded hills (01, 09) with a continuous brick main-street row (06). The aerials here show a town on flat ground among broad ploughed fields (`town_air_from_south_west`, `town_air_from_south_east`), and the hills are faint grey in the fog. The river cannot be seen in any aerial. Mill Street (`town_core_nw`, `outer_mill_street_west`) is mixed brick and frame rather than one brick build. The alleys and garages do match peg 04. |
| **Learnable** | 4 | One spine (Mill Street), and the landmarks close the views where they should. The steeple stands dead ahead up Garrow in two shots, the stack at the end of Mill Street and Garrow, the waterworks at the end of Court. I could give a stranger directions. Not 5, because the residential streets in the Flats and East look alike in fog (`town_flats_e1`, `town_east_2`, `town_orchard_low` could be swapped). |
| **Filled** | 3 | The block middles are owned and fenced, and the yards have specific things: a trampoline and slide (`town_flats_e2`), the deputy's swing set and cruiser (`close_cruiser`), wash lines (`town_library_block`). But a lot of open ground in the stills is filled by one pattern: flat grass, bare trees at even spacing and tan crumpled weed cards. You see it in `alley_east_3` (both sides), `town_east_3` (left), `alley_east_1` (left half), `town_orchard_hill` (right lawn) and `town_park_block` (left). The schoolyard is a 70 m sheet of asphalt with a handful of small props (`town_flats_w2`, `town_flats_w2_over_the_fence`). The mill forecourt is mostly bare asphalt around one forklift (`outer_substation`). That is "middles filled by pattern". |
| **Distinct districts** | 4 | You can now tell the alleys apart: core patched asphalt with dumpsters (`alley_core_nw`), company cinder with ruts (`alley_flats_w1`, `alley_library_block`), East dirt (`alley_east_2`, `alley_flats_e2`), rail ash with drums (`alley_rail_1`). Ridge iron railings (`town_laurel_top`, `alley_laurel_top`) and the hipped East bungalows (`close_hipped_east_2`) work too. Not 5: the four core alleys are one formula (centre asphalt strip, cobble verges, pole and dumpster in the middle: `alley_core_nw`, `_ne`, `_n2w`, `_n2e`), and the Flats streets look much like the East streets. |
| **Edges** | 4 | Each side is different and most are believable: the mill gates, the bypass on piers (`outer_under_overpass`), the salvage yard and embankment (`town_rail_3`, `town_loose_furnace`), the fields past Lowell (`outer_east_fields`), and Corbin Road running out (`town_loose_orchard`). Weak spots: the east edge is the very thing `pegs.md` says to avoid, a town that "stops at a line on flat ground". The ploughed-field texture reads as corrugated sheet (`close_farm_fence_1`, `close_farm_fence_2`). The ridge woods are rows of identical Y-shaped cards (`town_loose_ridge`). |
| **Shows its losses** | 3 | The data is rich (15 loss events, 65 vacant lots, steps to nothing, foundation lots), and some of it shows: the closed Five and Dime sign (`town_orchard_low`), the brick-walled gap on Mill Street (`town_core_ne`), boarded windows. At eye level, though, the emptied south-east reads as a park with trees (`alley_east_3`, `town_east_3`). No shot shows a foundation, cellar hole, front steps to nothing or an exposed side wall. You can see that something is gone, but not what left or roughly when. |
| **Works at eye level** | 3 | The streets are believable. The views close on landmarks, and the slopes do real work (`town_depot_north` cut bank, `close_car_slope`). But the stills are still full of things that break the eye: two posts and a lumber pile standing in the traffic lane (`town_rail_2`), a pure-white untextured tree (`town_loose_furnace`, right), black hard-edged puddle and patch polygons (`town_east_1` road, `alley_core_nw`, `alley_pilot`, `alley_rail_1`, `alley_flats_e2`), crumpled tan weed cards that look like cardboard cones (`alley_east_3`, `alley_orchard_low`, `town_loose_mill_west`, `town_flats_w2`), long straight black sticks in a tree (`town_loose_lowell`), an unlit pure-black box behind a fence (`alley_flats_e1`, left), and the vehicle problems below. |
| **Serves the game** | 4 | The route structure is real: every main trip has a back way through alleys and back doors, there are keyed staff doors, and the privacy ladder is complete. The 16:30 placements put people where they would be seen (Tyler at the shelter, Deb on the library bench, Luis in the yard behind the walk-up). The back ways in the stills (`alley_core_nw` behind the diner, `alley_library_block`) look like places you would choose to avoid someone. Not 5, because nothing in the stills shows a route choice changing who sees you (no overlooking windows or porch-sitters on the back ways). |

**Average: 32 / 9 = 3.56.**
Fails the pass line: below 4 on average, and **Filled = 3** where at least 4 is required. Nothing is below 3.

### Pilot question
"Jov has rejected rebuilt work for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"
Partly, yes. It is no longer too straight or too neat at street level. But "flat" still fits the aerials (a plain, not a valley) and the large open grass and asphalt areas. "Boxy" still fits the car on blocks (two boxes, `close_car_on_blocks`), the hedges drawn as slabs (`alley_depot_north`, `alley_east_1`) and the weed cards.

### The three questions
1. **Point at any bend, gap or block: why is it like that?** The jog at Pell (the L5 survey stake, 8 m out), Furnace Street swinging 20 degrees to Depot Road (coal trucks), Garrow ending on the tannery chimney (L1). These all have real answers. The evenly treed open grass of east_3 and the 70 m schoolyard have no answer except "that is what was left". These are not pattern-for-its-own-sake, but they are not explained on screen either.
2. **Draw the town.** Done from memory (see Gate 1). It holds.
3. **Tyler and Elena.** Tyler goes from the Garrow Street flats (north side of Mill, west) to the diner along Mill Street, 44 m. Elena goes from the flats over Pell/Mill (east) to the library, 40 m. Both live on Mill Street, so they can meet at the bus shelter, the Wash-O-Mat or the library bench. Tyler can avoid Elena by taking Lamplight Alley from the flats' back door to the diner's back door, and she never has to come west of Court. That works.

## COMPARED WITH GOLD

Gold is the built pilot block (`town_pilot`, `alley_pilot`). The rest of the town is **equal** to it on streets and **worse** at the open edges of the east and south-east, where the pilot's density gives way to treed lawns. The core alleys are now nearly a copy of `alley_pilot`, which is good for the core but makes the four core alleys repeat each other.

## DEFECTS (ranked by how much fixing each would raise the score)

1. **Emptied east and south-east blocks read as parkland, not as loss.** Where: `alley_east_3` (both sides), `town_east_3` (left), `alley_east_1` (left half). Rows: Filled, Shows its losses, Has a reason. Fix: on the vacant lots of east_1 to east_3, show the actual loss data at eye level. Put a concrete foundation outline or a cellar hole with rubble on each `foundation_lot`, front steps and a walk to nothing on each `steps_to_nothing` lot, and a gravel pad or driveway apron on lots that were houses. Cut the even trees down to scrub along the old fence lines only. Give each empty lot one cause you can see: a for-sale sign, dumped tyres, a mown strip a neighbour took over.
2. **Schoolyard and mill forecourt are large bare asphalt sheets.** Where: `town_flats_w2_over_the_fence` (the whole middle of frame) and `outer_substation` (left half). Rows: Filled, Works at eye level. Fix: break up the school asphalt into a painted basketball court, a hopscotch and four-square block, a grass strip with worn dirt goal mouths and a fenced kindergarten corner. Put teacher cars parked nose-in along the building. Bring the portable and the backstop into the shot. On the forecourt, add the rest of the claimed dressing (time clock, guard hut, barrier, light mast) to the camera's side, plus tyre-scrubbed oil stains and a row of employee cars.
3. **Vehicles that do not read as real vehicles.** Rows: Works at eye level, Of the era.
   - `close_boat_trailer`: the boat is a shattered grey-black mass with a noisy camouflage texture, and a park bench clips its front-right corner. Remake it from a cleaner concept: a simple aluminium V-hull with a single colour band and an outboard. Keep it clear of other props.
   - `close_car_on_blocks`: still two plain boxes on cinder blocks, though commit 9f5813f says "a car on blocks is a wreck on blocks, not two boxes". It is parked on a steep concrete slope. Use the sedan model with the wheels removed, hood up, on four block stacks, and on flat ground.
   - `close_tow_truck`: reads as a white box truck with a boom poking out of the roof. The tyres are painted grey-white with no black rubber, the front wheel is too big for its arch, and the hollow inside of the rear wheel shows. Remake the body as a flatbed or a wrecker with the boom over a short bed, and give it black tyres.
   - `close_backhoe`: it is a wheel loader with no backhoe arm, and there are broken upright yellow slabs behind the cab. Rename it as a loader and remove the slabs, or make a real backhoe arm.
   - `outer_substation` forklift: the cab reads as crushed and the texture as camouflage. Repaint it flat yellow with a black guard.
   - Every pipeline vehicle has a stray thin curved line hanging between its wheels (`close_pickup`, `close_school_bus`, `close_camper`, `close_tow_truck`, `close_car_slope`). Delete that strand in `car_lowpoly.py`.
   - `close_school_bus` is the white and green town bus, not a school bus. Either label it the transit bus or add a yellow school bus.
   - The good ones to keep as the standard: `close_pickup`, `close_cruiser`, `close_camper`, `close_utility_trailer`.
4. **Hard-edged black puddles and patches, and crumpled weed cards.** Where: `town_east_1` (black octagon mid-road), `alley_core_nw` and `alley_pilot` (black patch polygons), `alley_rail_1` (black octagon in the rut), `alley_flats_e2` (black teardrop). The tan "cardboard cone" weed clumps are in `alley_east_3`, `alley_orchard_low`, `alley_depot_north`, `town_loose_mill_west` and `town_flats_w2`. Row: Works at eye level. Fix: give the puddles a soft alpha edge and a grey reflective tint at most 15% darker than the asphalt. Replace the weed clumps with crossed alpha grass cards in brown and grey-green, kept to fence bases.
5. **Things in the road and broken trees.** Where: `town_rail_2` (two tall posts and a lumber pile in the eastbound lane, middle of frame), `town_loose_furnace` (pure-white tree, right of frame), `town_loose_lowell` (two long straight black sticks out of the tree, upper centre), `alley_flats_e1` (unlit pure-black box, left). Row: Works at eye level. Fix: test that props stay off the carriageway (no prop inside the street polygon). Fix the tree material that falls back to white, and the branch cards that render as single lines. Give the black box a material.
6. **The four core alleys repeat each other.** Where: `alley_core_nw`, `alley_core_ne`, `alley_core_n2w`, `alley_core_n2e`. Each has the same centre strip, cobble verges, pole and dumpster in the middle, and concrete aprons. Row: Distinct districts, Irregular. Fix: vary per alley. One alley paved kerb to kerb with loading docks, one with a brick strip showing, one blocked halfway by a parked delivery van, one with a garage row on one side only.
7. **The east edge stops on flat ground, and the fields read as corrugated sheet.** Where: `close_farm_fence_1`, `close_farm_fence_2`, `outer_east_fields`, `town_air_from_south_east`. Row: Edges, True to the pegs. Fix: let the ground start to rise toward Corbin Road's valley side within 100 m of Lowell, and put a hedgerow or tree line on it. Replace the furrow normal map with a low-contrast stubble texture.
8. **Hills and woods do not wall the town as in the pegs.** Where: `town_air_from_south_west` (open plain in the foreground), `town_loose_ridge` (rows of identical Y-trees). Row: True to the pegs. Fix: raise Tanner Hill and the ridge so they rise above the roofline from street level, and replace the Y-shaped card trees with two or three varied bare-tree and conifer cards mixed.

## BEST THING

Landmarks close the views exactly where `stats.views` says, and you can see it at eye level. The steeple dead ahead up Garrow (`town_depot_north`, `outer_garrow_north_spire`), the stack at the end of Garrow (`town_flats_w1`) and the waterworks at the foot of Court (`outer_court_south`). Together with the slope and cut bank in `town_depot_north`, this is the part of the town that already feels like the pegs, and the part to copy.

## VERDICT: return

Average 3.56. Filled is 3 where 4 is needed. True to the pegs, Shows its losses and Works at eye level are each 3. Defects 1 to 3 together are worth the most: they would lift Filled and Shows its losses to 4 and Works at eye level to 4, which with no other change gives 3.89. Defect 4 or 5 is needed as well to reach 4.0.

---

## Previous round (read after scoring; no score changed)

I read buildings-O.md and buildings-P.md (both 33/9 = 3.67, return) only after the scores above were written.

**Where R differs from O and P.** R comes out a little lower (3.56).
- Shows its losses: both O and P gave 4, R gives 3. At eye level the emptied south-east reads as parkland, and no foundation or steps-to-nothing is visible in any still.
- Distinct districts: O gave 3, P and R give 4. The new roofs and wall palettes, and the alley surfaces by district, are visible now.
- Filled: P and R give 3, O gave 4. The reason is the same in all three: the east blocks and the schoolyard.

### Fixed since the last round
- **Frame-house districts look alike** (O 4, P): **partly fixed.** There are hipped bungalows and dormered foursquares east of Court (`close_hipped_east_2`, `close_hipped_flats_e1`) and their own wall palettes. In fog, the Flats and East street shots are still close (`town_flats_e1` against `town_east_2`).
- **One alley kit everywhere** (P 1, O 5): **mostly fixed.** Alleys now differ by district: core patched asphalt with dumpsters, cinder with ruts, East dirt, rail ash with drums. The yards step back off the line, and the poles move. The four core alleys now repeat each other instead (defect 6).
- **Glossy blue-black ruts in Ember, Tenth and Eleventh** (O, P): **fixed.** They are matte brown dirt now (`alley_flats_e2`, `alley_east_2`, `alley_east_3`), apart from one black teardrop patch in `alley_flats_e2`.
- **Floating trailers and billboard boxes** (O 3, P 6): **fixed.** The trailers stand on wheels (`town_loose_mill_west`, `town_rail_1`, `outer_under_overpass`).
- **Works-style chain link round the farm fields** (P 7): **fixed.** It is farm wire on split posts now (`close_farm_fence_1`, `close_farm_fence_2`, `town_loose_orchard`).
- **No people; no game hour** (P gate 1, O 6): **fixed.** Hour 16:30 is stated, and locals stand at their schedule places (`town_core_n2w`, `town_pilot`, `town_orchard_low`, `outer_ridge_church`).
- **Unusable shots** `town_00_lot_002` and `35_back_flats_tyler_inside` (O 6, P 2): **fixed.** The first now shows a works gable over a board fence, the second the hall and the stair.
- **Poles in the middle of frame**: **fixed** in `town_loose_furnace`, `outer_east_fields` and `outer_ridge_church`.
- **Tufts scattered evenly** (O, P 8): **partly fixed.** They are in clumps at fences and corners now, but the clump prop itself reads as tan cardboard cones (defect 4).

### Still there
- **East blocks as tree-and-tuft fields** (O, P): `alley_east_3`, `town_east_3`. This is R's defect 1.
- **Schoolyard as an asphalt plain** (O, P 4): a bike rack, benches, a flagpole and some court paint were added, but at eye level it is still about 70 m of empty asphalt (`town_flats_w2_over_the_fence`). The mill forecourt is the same: it has a forklift and pallets now, but the guard hut, time clock and light mast are not in the shot. This is R's defect 2.
- **`town_rail_2`.** Previously "sign post dead centre". The camera moved, but two tall posts and a lumber pile still stand in the traffic lane in the middle of the frame. This is R's defect 5.
- **Flat grey cone tree-walls at the south edge** (O, P 7): still faint behind `outer_court_south` and `outer_pell_south`. The ridge woods (`town_loose_ridge`) are now repeated Y-shaped cards.
- **Flat ground and fields instead of a valley** (O, P under "true to the pegs"): unchanged (`town_air_from_south_west`, `town_air_from_south_east`).
- **Works weathering, St. Brigid's, Dale's and the Mill Street backs** (O 1 and 2, P 2 and 3): not re-shot in this pass, so not re-judged here. The commits after the base do not touch them.

### New this round
- **Pipeline yard vehicles that do not read as vehicles.**
  - The boat trailer is a shattered mass with a bench clipping it (`close_boat_trailer`).
  - The tow truck is a box truck with a boom through the roof and grey tyres (`close_tow_truck`).
  - The "backhoe" is a loader with broken upright slabs (`close_backhoe`).
  - The forklift has a camouflage texture (`outer_substation`).
  - All pipeline models have a stray strand hanging between the wheels.
  - The vehicles are now on their wheels, which is what the round asked for. The ones copied from the cars (pickup, cruiser, camper, utility trailer) are good.
- **`close_car_on_blocks` is still two boxes**, although commit 9f5813f says it no longer is. It is also parked on a steep concrete slope.
- **The "school bus" is the town bus** (`close_school_bus`).
- **A pure-white tree** (`town_loose_furnace`) and **straight black sticks out of a tree** (`town_loose_lowell`).
- **Hard-edged black puddle and patch polygons** in the roads and alleys (`town_east_1`, `alley_core_nw`, `alley_pilot`, `alley_rail_1`).
- **An unlit black box** behind a fence (`alley_flats_e1`).
