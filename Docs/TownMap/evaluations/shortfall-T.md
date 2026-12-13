# Evaluation T: town map, shortfall pass round 2 (HEAD 9dd2d0f)

```
JOB: town map / Harlan Mills, the whole town as built (shortfall pass, round 2)
EVALUATOR: T, working alone. I did not read shortfall-S.md. Gate 1, the three questions and every
           rubric score below were written before I read shortfall-Q.md and shortfall-R.md. The
           "Previous round" section was added afterwards, and no score was changed.
EVIDENCE: all 85 stills in Docs/TownMap/town-shortfall/, each looked at in full with the Read tool
          (3 aerials, 30 town_*, 21 alley_*, 16 close_*, 18 outer_*, works_town_00_lot_002,
          35_back_flats_tyler_inside); town.txt, verify.txt (RESULT: PASS, 217 anchors), simcli.txt
          (427 passed, 0 failed), warnings.txt (none in verify, works or shots logs).
          Data: Docs/Town/harlan_mills.json, Assets/StreamingAssets/Data/town/harlan_mills_lots.json
          (427 lots, 65 vacant, 21 alleys, 7,813 trees; queried with Python, not read whole),
          Docs/Town/walk_times.txt, Docs/TownMap/layers.md.
          Pegs: Docs/TownMap/pegs/_board.jpg and pegs.md.
          Changes: git log 0e75b97..9dd2d0f, mainly 3dfb570 (losses, trees, districts, schoolyard,
          forecourt, weir) and 2e04e76 (yard vehicles).
          Camera: the fixed shot script, eye height about 1.7 m; game hour 16:30 on a weekday in
          November, overcast and fog.
LIMIT: I could not run Unity. Everything here is judged from stills and data. Nothing was seen in
       motion, so walking pace, pop-in and LOD changes are not judged.
```

## GATE 1: hard checks

| Check | Result | Evidence |
| --- | --- | --- |
| needs.md, reading.md (real towns named and measured), layers.md exist | PASS | Docs/TownMap/. layers.md also dates fifteen loss events, each with lots and evidence |
| Skeleton redrawable from memory | PASS | See question 2 |
| Every bend, jog, dead end and gap tagged with a layer | PASS (data) | layers.md "marks added" table; `event`, `lost_year` and `evidence` on vacant lots. Spot-checked, not exhaustively |
| Every square metre is a lot, a street or a named open space | PASS (data) | 427 lots; commons are named verges and railway or highway margins |
| No bare ground over 10 m outside named open spaces | **FAIL at eye level** | The commit says "no lawn is left more than about 10 m clear". The stills disagree. `outer_mill_forecourt`: the whole lower two-thirds is unmarked asphalt with nothing on it for about 40 m. `town_loose_depot` (right half) and `town_rail_3` (right half) show gravel yards bare for 20 m or more. `town_orchard_hill` (right) shows a lawn about 25 m deep with one tree in it. The schoolyard is a named open space, so it is exempt, but it reads the same way (`town_schoolyard_court`, `town_flats_w2_over_the_fence`). The working yards are lots with a use, so this fails on the eye-level reading, not on the letter. |
| Each landmark closes at least one street view | PASS | Mill stack at the end of Mill Street (`outer_mill_street_west`) and of Garrow (`town_flats_w1`). St. Brigid's up Garrow (`town_depot_north`, `outer_ridge_church`). Waterworks at the foot of Court (`outer_court_south`, `town_flats_e2`). Tannery chimney at the foot of Garrow (`outer_garrow_south`). Salt shed at the foot of Pell (`outer_pell_south`). The spire up Garrow from the south is faint (`outer_garrow_north_spire`) |
| Districts differ in at least four grain settings | PASS | Data, and visible: brick Core, company doubles with chain link, hipped East bungalows, iron fences on the Ridge, rail sheds and ballast |
| Each side of town ends differently | PASS (data), weak in stills | See the Edges row |
| Ten most travelled trips traced; walk times in range | PASS | walk_times.txt: longest 948 to 974 m; daily trips 0.3 to 4.9 min |
| Public and back route for the main pairs | PASS | All ten traced trips have both, with lengths |
| Privacy ladder in every district | PASS (data) | Not every rung is convincing on screen. The river bank, the hidden rung on the west, is a bare grass strip (`outer_river_weir`) |
| Trees and ground drawn as layers | PASS | Trees by kind and size per lot; ground per lot |
| plan_town clean; anchors, bus stops unmoved; walks within 15 percent; sim tests | PASS | verify RESULT: PASS; SimCli 427/0; walk changes -11 to +14 percent |
| Unity logs clean | PASS | warnings.txt: none |
| Vehicles on their wheels (asked for this round) | **FAIL** | `close_school_bus`: the bus hangs clear of the ballast. There is daylight under both wheels and no contact shadow, although town.txt says SettleVehicles set down 488 vehicles. `close_backhoe`: the front bucket sinks into the paving |
| Repetition within sight of itself (EVALUATION.md) | FLAG | `outer_depot_road_south`: the same blue sedan twice within about 15 m (left foreground and centre). The commit says no identical model stands within 60 m of another |

Gate 1 fails on two checks: bare ground at eye level and a floating vehicle. As asked, I scored Gate 2 in full anyway.

## The three questions

1. **"Point at any bend, gap or block. Why is it like that?"**
   - Garrow ends on the tannery chimney: the tannery is L1, and the grid was aimed past it.
   - The 8 m jog at Pell: the L5 survey stake.
   - West Furnace swings 20 degrees: L3, the coal trucks meeting Depot Road.
   - The blank brick side wall on Court above Mill (`outer_ridge_from_core`): L7, a lost neighbour.
   - The lone chimney beside the small house on Lowell (`outer_lowell_north`): L7.
   - East_3 is mostly empty: the 1997 and 2001 shutdowns and the never-sold 1926 lots.

   Every one has an answer in layers.md. Two things on screen do not. The east_3 grove stands at even spacing on mown-looking grass (`alley_east_3`). The school bus is parked against an overpass pier on the ballast beside a running track (`close_school_bus`). Neither has a reason beyond "a rule put it there".
2. **"Close the map. Draw the town."** River on the west, flowing south. The mill on the weir with its stack. Tracks and the rail yard between the mill and the town. The bypass on piers across the north-west. Mill Street runs east from the mill gate to Corbin Road, with the Core along it. Garrow, Court and Pell run south into the Flats down to Furnace Street, then the gardens, the waterworks, the salt shed and Tanner Hill. East of Pell the 1926 addition runs to Lowell, mostly empty, then Kraus's fields. North, above Linden, is the Ridge: park, Ridge Avenue, St. Brigid's at the west end, the water tower in the woods. Drawn without looking. Pass.
3. **"Pick two locals who know each other. Trace how each gets home. Where could they meet, and where could one avoid the other?"** Tyler lives in the Garrow Street flats on the north side of Mill Street (door at x -86). Elena lives in the flats on the south side at x 84. Both walk along Mill Street: Tyler 44 m to the diner, Elena 40 m to the library. They cross at the bus shelter, where Tyler hangs about at 16:30, or at the library bench. Tyler can avoid her by his back stair and Lamplight Alley (`alley_core_nw`) to the diner's staff door. Elena can avoid him by the library's staff door and Library Lane (`alley_library_block`). The alleys are fenced on both sides, so the back way really is less seen. Pass.

## GATE 2: rubric (town-map.md part 9)

| Row | Score | Why |
| --- | --- | --- |
| **Has a reason** | 4 | layers.md is excellent: fifteen dated loss events, each with lots and evidence, and the causes stand in the street. Examples: the tannery ruin (`outer_garrow_south`), the waterworks (`outer_court_south`), the blank side wall (`outer_ridge_from_core`), the lone chimney (`outer_lowell_north`) and the bypass embankment (`outer_under_overpass`). It is held from 5 by things a rule placed. The east_3 grove stands at even spacing (`alley_east_3`, `town_east_3`). The school bus sits against an overpass pier on ballast (`close_school_bus`). The backhoe is parked on paving next to the benches under the bypass (`close_backhoe`). The pickup stands on a front lawn across the front walk (`close_car_terrace`). |
| **True to the pegs** | 3 | It is the right kind of town but the generic version. The stack closing Mill Street matches peg 07 (`outer_mill_street_west`), and the church at the top of Garrow matches peg 08's tower (`town_depot_north`). But the pegs are walled in by steep wooded hills that close every street (06, 08, 09). Here the hills almost never show above the roofline from a street, and the aerials show a town on a plain among ploughed fields (`town_air_from_south_west`, `town_air_from_south_east`). The river, the town's reason, is a flat dark sheet with a white line far off (`outer_river_weir`). Kerbs and sidewalks are ruler-straight new concrete everywhere. |
| **Learnable** | 4 | One spine (Mill Street), and landmarks close the views where the data says (see Gate 1). I could give a stranger directions. Not 5: the Flats and East residential streets can be swapped in fog (`town_flats_e1` against `town_east_1`), and the water tower is only seen from the schoolyard (`town_flats_w2_over_the_fence`). |
| **Filled** | 3 | Lots are owned, and many yards say something: the trampoline and slide (`town_flats_e2`), wash lines (`town_library_block`), the deputy's cruiser by the swings (`close_cruiser`), the camper behind chain link (`close_camper`). But large ground is still filled by one pattern or not at all. Emptied east_3 is a grove of trees on even turf (`alley_east_3`, `town_east_3`, `alley_east_2` left). The schoolyard is a sheet of asphalt with a few small props (`town_schoolyard_court`, `town_flats_w2_over_the_fence`). The mill forecourt is about 40 m of bare asphalt round one forklift (`outer_mill_forecourt`). The gravel yards are bare (`town_loose_depot`, `town_rail_3`). And every non-core alley is the same picture: gravel or dirt twin tracks, a grass crown, dead straight to a pole at the vanishing point (`alley_library_block`, `alley_flats_w1`, `alley_flats_e1`, `alley_flats_e2`, `alley_east_1`, `alley_east_2`, `alley_east_3`, `alley_orchard_low`, `alley_orchard_hill`, `alley_laurel_top`, `alley_rail_2`, `alley_rail_3`). That is "middles filled by pattern". |
| **Distinct districts** | 4 | Brick Core with patched asphalt alleys (`town_core_nw`, `alley_core_nw`). Company doubles with chain link and cinder lanes (`town_flats_w1`, `alley_flats_w1`). Hipped East bungalows with dirt alleys (`close_hipped_east_2`, `alley_east_2`). Iron fences and conifers on the Ridge (`town_laurel_top`, `alley_laurel_top`). Ballast and sheds on the rail side (`town_rail_1`, `alley_rail_1`). Roof colours differ by district (`town_pilot` red company roofs). Not 5: alley surface is now the main tell outside the Core, and from a street in fog the Flats and East are close. |
| **Edges** | 3 | Each side is different in the data, but at eye level three sides end alike or end on nothing. The east ends on furrowed field and wire fence in four shots: `town_loose_orchard`, `outer_east_fields`, `close_farm_fence_1`, `close_farm_fence_2`. Furnace Street's east end (`town_loose_lowell`) is the same field behind a board fence. The south ends are one composition twice: T-junction, one brick or shed building, fogged woods, flat grass (`outer_court_south`, `outer_pell_south`). Tanner Hill, the south wall, is not in its own shot: `outer_tanner_hill` is taken from inside a tree, at the waterworks. The west, the river, is a flat sheet beside a bare grass strip and a sheer wall (`outer_river_weir`), and the far bank is a fogged brown slope (`outer_far_bank`). The north works: the bypass on piers and the embankment (`outer_under_overpass`, `close_utility_trailer`). |
| **Shows its losses** | 3 | Where loss happened is right in the data: east of Pell 31 of 59 house lots are gone, the Ridge has lost 1 of 59, and the losses cluster in east_2 and east_3. Some single losses read well: the blank side wall (`outer_ridge_from_core`), the chimney standing alone (`outer_lowell_north`), the tannery ruin (`outer_garrow_south`), "FIVE AND DIME" lettering on a gone shop (`town_orchard_low`). But the emptied east blocks still read as parkland, not lost houses. `alley_east_3` and `town_east_3` show mature trees on turf, with the new steps, foundation lips and gateposts too low and too pale to find from the alley or the sidewalk. From above, the evidence is one stamped kit per lot (`town_air_from_south_east`, middle): the same pale outline, rubble pile and gatepost in a grid. The data confirms it, for example lot_349, lot_419 and lot_421 each have foundation_lip about 7.5 x 8.5 m, rubble 2.8 x 3.6 m and one gatepost. You can see that something left. You cannot see the fifteen different events layers.md describes. |
| **Works at eye level** | 3 | Views close on landmarks, and some shots are genuinely good: `outer_ridge_church`, `town_depot_north`, `town_pilot`, `alley_kessler_closed_end`, `close_camper`. But too many frames break. The school bus floats (`close_school_bus`). The backhoe's arm reads as a yellow goalpost, and its bucket sinks into the paving (`close_backhoe`). The tow truck's bed is a black tangle (`close_tow_truck`). Shrubs are green cubes on bare stick legs: `close_hipped_east_2` foreground, `close_cruiser` left, `alley_core_n2e` right, `alley_orchard_low` right, `outer_lowell_north` foreground. Two close shots show nothing of their subject: `close_box_truck` is a brick wall, and `outer_tanner_hill` is a tree trunk across the waterworks. Every alley runs dead straight to its vanishing point. |
| **Serves the game** | 4 | The route structure is real. Every main trip has a back way through fenced alleys and keyed staff doors. Locals stand where their 16:30 schedules put them (Tyler at the shelter, Deb on the library bench, Luis behind the walk-up, `town_core_n2w`, `town_pilot`, `outer_ridge_church`). The back ways in the stills look like places you would take to avoid someone (`alley_core_nw`, `alley_library_block`, `alley_rail_3`). Not 5: the hidden rung is weak on screen. The river bank and weir offer nowhere to sit or hide (`outer_river_weir`). Nothing shows a window or porch overlooking a back way, so you cannot see who would see you. |

**Average: 31 / 9 = 3.44.** Nothing is below 3. Has a reason is 4 and Serves the game is 4, but **Filled is 3** (4 needed) and the average is below 4. **Fails the pass line.**

### Pilot question
"Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"

Yes, in parts:
- **Flat:** the aerials (a plain, not a valley), the river, the forecourt and the schoolyard.
- **Boxy:** the cube-on-stilts shrubs and the backhoe's frame.
- **Too straight:** every alley and every kerb runs dead straight to the horizon.
- **Too neat:** the emptied lots, each with the same kit on mown-looking turf.

The streets with houses on them would probably survive (`town_pilot`, `town_core_n2e`, `outer_ridge_church`).

## COMPARED WITH GOLD

There is no promoted gold town. Against the pilot block (`town_pilot`, `alley_pilot`), the rest of the town is **equal on streets with houses** and **worse on open ground** (east_3, the schoolyard, the forecourt, the yards) and at the edges. The plan itself is ahead of the build: almost every defect below is the build not showing what the data already says.

## DEFECTS (ranked by how much fixing each would raise the score)

1. **The emptied east blocks read as a park, not as lost houses.** Where: `alley_east_3` (both sides), `town_east_3` (left), `alley_east_2` (left), `town_air_from_south_east` (middle). Rows: Shows its losses, Filled, Works at eye level. Fix:
   - Make the evidence findable at 1.7 m. Front steps three risers tall (0.5 to 0.7 m) at the sidewalk edge. A concrete walk from the kerb ending at them. The foundation lip 0.3 to 0.5 m proud, in grey block darker than the turf, not pale.
   - Vary the kit by event, which the data already names. The 1997 lots get cellar holes full of brick. The 2001 lots get a walk to nothing. The 2003 blight-grant lots get graded gravel with only the steps left. Darrow's 2005 lots get the tin sign and cellar outlines. The 1926 lots get hay with stakes. Not one shared foundation, rubble and gatepost on every lot.
   - Replace the lawn texture on vacant lots with knee-high dead grass and goldenrod cards. Put sumac and ailanthus thickets over the old footprints and leave the big trees only on old back fence lines. Add driveway aprons and kerb cuts at the street.
2. **Large bare paved and gravel ground.** Where: `outer_mill_forecourt` (lower two-thirds), `town_schoolyard_court` and `town_flats_w2_over_the_fence` (middle), `town_loose_depot` and `town_rail_3` (right halves), `town_orchard_hill` (right lawn). Rows: Filled, Works at eye level, Gate 1 bare ground. Fix:
   - Forecourt: painted bays with the day shift's cars nose-in along the mill wall (it is 16:30, so the shift is on), stacked bales or chip piles, a rail spur set in the paving, oil stains, and weeds at the fence base.
   - Schoolyard: chalk and hopscotch near the door, a four-square box, cracked tarmac with grass in the cracks, and a strip of worn dirt along the fence. Bring the portable and the bike rack nearer the camera side.
   - Gravel yards: stock, skips, a parked truck, and tyre tracks.
   - Orchard Hill lawn: whatever the lot data says is there.
3. **Every non-core alley is one picture.** Where: the twelve alleys listed in the Filled row, all with twin tracks, a grass crown and a dead-straight run to a pole. Rows: Filled, Works at eye level, True to the pegs. Fix:
   - Give each alley an event along its length: a garage built out to the line that pinches it, a parked car or boat, bins at each gate, a pile of brush, a jog where two surveys meet (L5 at Pell).
   - Vary the surface along the length (a concrete apron at each garage, a patch of brick, mud at a low spot).
   - Let at least one alley bend or step in width.
4. **Vehicles that float or do not read.** Rows: Works at eye level, Of the era, Gate 1.
   - `close_school_bus` floats. The repaint changed the model or its pivot, and SettleVehicles did not catch it. Settle by a raycast under each wheel against the real ground collider, and add a test that fails when any wheel is more than 5 cm clear. Also move the bus off the ballast beside the track to the bus depot apron.
   - `close_backhoe`: the arm is a vertical rectangle that reads as a forklift mast or goalpost, and the bucket sinks into the paving. Build the boom, stick and bucket as three hinged parts folded over the rear. Park it on dirt at a works site, not next to the benches.
   - `close_tow_truck`: the bed is a dark mangled mass. Give it a flat black deck with a clear A-frame boom and hook, and a cleaner 256 px texture.
   - `close_car_on_blocks`: a front wheel is still on, the blocks are bright new white, and the rust is camouflage blobs. Remove the wheel, darken and stain the blocks, and use streaky rust along the sills and wheel arches.
   - `close_car_terrace`: the pickup is parked on the lawn across the front walk. Move it to the side yard or the drive.
   - The ones to copy as the standard: `close_pickup`, `close_cruiser`, `close_camper`, `close_utility_trailer`, `close_car_slope`.
5. **The river and the weir are not a place.** Where: `outer_river_weir`, `outer_far_bank`. Rows: Edges, True to the pegs, Serves the game (the hidden rung). Fix:
   - Bring the weir into the near half of the frame. Build it as a concrete sill with a 1 to 2 m drop, a white foam band and a stepped apron, plus the millrace intake gate and its rack.
   - Put riprap, scrub and a worn fisherman's path on the mill bank instead of a mown strip against a sheer wall, and lighten the water near the fall.
   - Add one place to sit: a slab, an old pump house step, or a bench by the tailrace. That is the hidden rung the privacy ladder claims.
6. **The east and south edges end alike, and Tanner Hill is never shown.** Where: `town_loose_orchard`, `outer_east_fields`, `close_farm_fence_1` and `close_farm_fence_2` (east), `outer_court_south` and `outer_pell_south` (south), `outer_tanner_hill` (shot from inside a tree). Rows: Edges, True to the pegs. Fix:
   - East: give it a farm lane with Kraus's barn and silo in view, round bales, and a hedgerow on rising ground.
   - South: show the old branch embankment as a raised bank with scrub behind the gardens, and the allotment sheds. Raise Tanner Hill until it shows above the rooflines from Court.
   - Retake `outer_tanner_hill` clear of the tree.
7. **Shrubs as green cubes on stick legs.** Where: `close_hipped_east_2` (foreground), `close_cruiser` (left), `alley_core_n2e` (right), `alley_orchard_low` (right), `outer_lowell_north` (foreground). Rows: Works at eye level, Of the era. Fix: sink the shrub mesh to the ground with no visible stems, round the silhouette with 2 or 3 more faces, and vary height.
8. **Hills and woods do not wall the town.** Where: `town_air_from_south_west` (an open plain in front), `town_air_from_south_east` (furrowed field). Rows: True to the pegs, Learnable. Fix: steepen the valley sides so a dark wooded mass shows behind street ends, as in pegs 06 and 08. Or add a fog-tinted hill silhouette at the fog's far edge.
9. **Repeated cars.** Where: `outer_depot_road_south` (two blue sedans within about 15 m). The same blue sedan also stands in `town_core_nw`, `town_flats_e1`, `town_east_2`, `outer_mill_gate` and `outer_garrow_south`. Row: Works at eye level. Fix: check the 60 m rule the commit describes against the placed instances, and vary paint per instance.
10. **Evidence gaps.** `close_box_truck` shows a brick wall and only the top of the box, and `outer_tanner_hill` is blocked by a trunk. The wheels and the subject cannot be judged. Fix: apply the camera clearance rule to the close shots and the outer shots. A NO CLEAR PLACE result should move the camera, not keep it.

## BEST THING

Streets that end on something with a history: Garrow up to St. Brigid's (`town_depot_north`, `outer_ridge_church`), Mill Street to the stack (`outer_mill_street_west`), Court to the waterworks window (`outer_court_south`), and Garrow down to the tannery ruin (`outer_garrow_south`). `outer_ridge_church` in particular, a local in front, the church filling the end of the street and cars parked on the hill, is the best frame in the set. Close second: the dated loss table in layers.md, which is the right design. It only needs to reach the ground.

## VERDICT: return

Average 3.44. Filled is 3 where 4 is needed. True to the pegs, Edges, Shows its losses and Works at eye level are each 3. Gate 1 fails on bare ground at eye level and on the floating school bus. Defects 1 to 3 together would lift Filled, Shows its losses and Works at eye level to 4, which gives 3.78. Defect 5 or 6 is also needed to lift Edges and reach 4.0.

---

## Previous round (read after scoring; no score changed)

I read shortfall-Q.md and shortfall-R.md (both 32/9 = 3.56, return) only after the scores above were written. I come out lower, at 3.44. Q and R both gave Edges 3 and 4 respectively and Filled 4 and 3. I give Edges 3 and Filled 3. On the other rows my scores match theirs.

### Fixed since Q and R
- **Things in the carriageway** (Q 3d, R 5). The posts and lumber in Depot Road at `town_rail_2` are gone, and the road is clear.
- **White unlit tree** (Q 3c, R 5). `town_loose_furnace` shows normal trees now.
- **Crumpled-paper weed clumps** (Q 3a, R 4). Now crossed grass cards. They read as dead grass in `town_east_3`, `alley_rail_2` and `alley_depot_north`. The pairing is still regular in `town_flats_w2`.
- **Black octagon puddles standing proud** (Q 3b, R 4). Now flush decals. The road pothole in `town_east_1` still reads as a hard black octagon. The alley patches are grey and acceptable.
- **The boat** (Q 8, R 3). Retired. The forklift is now flat yellow (`outer_mill_forecourt`).
- **Car on blocks as two boxes** (Q 4, R 3). Now the sedan model on blocks, on flat gravel (`close_car_on_blocks`). See defect 4 for what is left.
- **"School bus" was the town bus** (R 3). It is yellow now, but it floats.
- **Tow truck with no boom** (Q 8, R 3). It has a boom now, but the bed reads as a black tangle.
- **River and weir never shot** (Q 6). Now shot (`outer_river_weir`, `outer_far_bank`), which shows the river is not yet a place (defect 5).
- **Core alleys four times the same picture** (Q 9, R 6). Partly fixed. Kessler has a parked truck and a loading area (`alley_core_ne`). Cherry has block walls (`alley_core_n2w`). Plum has the garage row (`alley_core_n2e`). The formula of centre asphalt strip, cobble verge and pole in the middle is still shared.
- **Forecourt not in shot** (R 2). Now shot: the time clock shelter, the cars and the forklift are there.

### Still there
- **Emptied east blocks read as parkland** (Q 1 and 2, R 1, and O and P before them). Steps, foundation lips and gateposts were added to the data and the render, but they are not findable at eye level. From above they are one stamped kit per lot. This is still the top defect. Four evaluators have now named it.
- **Schoolyard and forecourt as bare plains** (Q, R 2). More was added: court paint, staff cars, the portable, the second mast. The ground is still mostly empty.
- **South edges alike** (Q 5). `outer_court_south` and `outer_pell_south` are unchanged in composition.
- **Hills not walling the town; flat aerials** (Q 6, R 8). Unchanged.
- **Repeated blue sedan** (Q 7). Still in many street shots, and twice in `outer_depot_road_south`, despite the 60 m rule in the commit.
- **Overpass deck as a thin plank** (Q 10). Unchanged in `outer_under_overpass`, although `close_backhoe` and `close_utility_trailer` now show piers.

### New this round
- **Floating school bus** (`close_school_bus`). A regression: R saw the town bus on its wheels.
- **Backhoe arm as a vertical yellow frame, with the bucket in the paving** (`close_backhoe`).
- **Shrubs as cubes on stilts**, now visible in close shots (`close_hipped_east_2`, `close_cruiser`, `alley_orchard_low`).
- **One stamped loss kit per lot**, visible from the south-east aerial. This is new because the kit is new.
- **Pickup on the front lawn across the walk** (`close_car_terrace`).
- **Shots that miss their subject.** `outer_tanner_hill` is taken from inside a tree. `close_box_truck` is behind a wall.

My lower average comes from Edges and Filled. The real fixes this round removed broken things: the posts, the white tree, the boat, the paper cones. But the three things that hold the score down are all still there: the east lots, the bare plains, and the edges. The new alley twin-track formula now repeats across twelve alleys, and the new vehicles brought new eye-level faults.
