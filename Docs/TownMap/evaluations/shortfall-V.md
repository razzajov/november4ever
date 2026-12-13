# Evaluation V: town map, shortfall pass round 3

```
JOB: town map / Harlan Mills, the whole town as built (shortfall pass, round 3)
     branch claude/project-thread-n9mpf2, HEAD 7dbb3d9, changes 0e75b97..7dbb3d9
EVALUATOR: V, working alone. shortfall-U.md was not looked for or read. Gate 1, the three questions
           and every rubric score were fixed before I opened any earlier evaluation. The "Previous
           round" section was added afterwards and no score was changed.
```

## EVIDENCE

- All 88 stills in `Docs/TownMap/town-shortfall/`, each opened in full: 3 aerials, 32 street shots (`town_*`), 20 alley shots (`alley_*`), 17 edge and landmark shots (`outer_*`), 14 close views (`close_*`), `works_town_00_lot_002` and `35_back_flats_tyler_inside` (an interior, not judged). Six of them were also cropped and enlarged to check small things (the weir, the mill gate, the forecourt, the Pell Street lots, the Rexall gap, the east field).
- Camera and hour: the worker's fixed cameras as listed in `town.txt`, eye height about 1.7 m on most, game hour 16:30 on a weekday in November, overcast and fog.
- `town.txt`, `verify.txt` (RESULT: PASS, 217 anchors, 511 vehicles on tyre contacts, widest gap 4.7 cm), `simcli.txt` (601 passed, 0 failed), `warnings.txt` (none).
- Data, queried with python: `Docs/Town/harlan_mills.json` (lots, loss events, trees, areas, edges, privacy ladder, stats) and `Assets/StreamingAssets/Data/town/harlan_mills_lots.json` (alleys and their things, area dressing, vehicles); `Docs/Town/walk_times.txt`; `Tools/Town/build_lots.py` for how the forecourt was dressed.
- Design notes: `layers.md`, `reading.md`, `street-pass.md`, `needs.md`. Pegs: `pegs/_board.jpg`, `pegs.md`, pegs 04, 07 and 10 at full size. `Docs/Town/review/skeleton.png` and `Docs/Town/harlan_mills_map.png`.
- Changes: `git log --first-parent 0e75b97..7dbb3d9`.
- **Limits.** I cannot run Unity. Everything is judged from stills and data. Nothing was seen in motion, so walking pace, pop-in and LOD changes are not judged. I took no shots myself: these are the worker's cameras and the worker's render. The fog is the game's art target, so distant things are judged on whether they read at the distance a walker meets them, not on crispness.
- **What the evidence does not show.** No emptied house lot is shot from closer than about 20 m. The water tower up Pell, the war memorial up Court and Kraus's barn along east Mill Street are in the data's sight lines but in no still. The burger pad and the lunch-trade lot on Mill Street, and the bank seat and path by the weir, are in no still.

## GATE 1: hard checks (town-map.md part 8)

| Check | Result | Evidence |
| --- | --- | --- |
| needs.md, reading.md, layers.md exist | PASS | All three present. reading.md names and measures Johnsonburg, Tyrone and Westernport with Luke. |
| Skeleton redrawable from memory | PASS | Question 2 below. |
| Every bend, jog, dead end and gap tagged with a layer | PASS (data) | Every street has `layer` and `why`; 21 of 21 alleys have a layer; all 65 emptied lots carry `event`, `lost_year`, `was` and `evidence`. |
| Every square metre is a lot, a street or a named open space | PASS (data) | `stats.unowned_m2 = 0`. |
| No bare ground over 10 m outside named open spaces | PASS, on the plan's reading | Lived-in house lots open by more than 10 m: 0. 28 emptied lots and 12 working yards are open by more than 10 m (widest 25.1 m, the unsold hay lot at 203, -270); each names what the ground is and why. I accept that: an empty lot with a stated use is what the playbook's Step 6 asks for. At eye level three named spaces still show ground bare for 15 m or more: the mill forecourt (`outer_mill_forecourt`), the Voss yard's bank on Garrow (`town_depot_north`, left half) and the gravel in front of the salvage fence (`town_rail_3`, right half). They are named, so the check passes; they are defects 1 and 6. |
| Each landmark closes a street view | PASS | 11 sight lines in `stats.views`. Seen: the stack (`outer_mill_gate`, faint in `outer_mill_street_west`), the steeple (`outer_garrow_north_spire`, `town_depot_north`, `outer_ridge_church`, `town_loose_mill_west`), the tannery chimney (`outer_garrow_south`, `town_flats_w1`), the waterworks (`outer_court_south`, `town_flats_e2`), the salt shed (`outer_pell_south`). Three are data only (see Evidence). |
| Districts differ in at least four grain settings | PASS | `grain_differences`: lowest pair is 6 (core / flats). |
| Each side of town ends differently | PASS | West: mill, river, wooded far bank. North: ridge woods and the bypass. East: verge, wire fence, hedgerow, hay and plough. South: the bottoms, the branch embankment with its poles, Tanner Hill. All four are now in stills. |
| Ten trips traced; walk times in range | PASS | walk_times.txt, "Problems: none". Longest 948 m (11.3 min); daily trips 0.3 to 4.9 min. |
| Public and back route for the main pairs | PASS | 11 walked trips each have both; six back doors are built and reachable (`verify.txt`). |
| Every privacy rung in every district | PASS (data) | Four rungs in four districts, each naming things that exist. |
| Trees and ground as layers | PASS | 9,996 trees with kind, size and reason; 72 ground records. |
| Before and after, one-block close-up | PASS | `Docs/Town/review/before_after_map.png`, `before_after_pilot_block.png`. |
| Anchors, bus stops, walk times within 15 percent, simulation | PASS | Verify PASS; walk changes -11 to +14 percent; SimCli 601/601; no warnings. I did not re-run `plan_town.py` (it writes files). |
| Mill Street lot widths agreed with the shop-front thread | PASS (carried) | `pilot/mill-street-lots.md`. Not re-checked against that thread. |
| Vehicles on their wheels (asked for this round) | PASS | `verify.txt` wheel check; confirmed in `close_school_bus`, `close_pickup`, `close_box_truck`, `close_camper`, `close_utility_trailer`, `close_car_slope`, `close_tow_truck`, `close_backhoe`. |

Gate 1 passes.

Not a part 8 check, for the lead: the town is 13.0 million triangles, and the emptiest block is the densest (`east_3`, 5,846 per 100 m2), which is the tall-grass cover. No budget is stated for the town, so nothing is marked down.

## The three questions

1. **"Point at any bend, gap or block. Why is it like that?"**
   - Mill Street bends 8 degrees at the crossing: the mill's survey met the turnpike's (L2).
   - Tanner and Ash jog 8 m at Pell: the 1926 addition was staked from a different pin (L5).
   - West Furnace swings 20 degrees: cut for coal trucks to a road that was already there (L3).
   - Kessler Alley stops at a board gate with a house behind it (`alley_kessler_closed_end`): one of nine fenced ends, each with a reason in `build_lots.py`.
   - The gap in Ridge Avenue's south side: the Voss house, burned 1987.
   - The empty kerbs on Pell below Ash: Darrow's condemned rentals (2005) on the west, the 1991 fire and the 1997 shutdown on the east.

   I found no mark whose honest answer is "to look less regular". I found one whose answer is "to fill space": the mill forecourt's bays full of "the day shift's cars" (`outer_mill_forecourt`, `outer_substation`). The mill has been shut for nine years and its gates are chained (layers.md L7, the plan's `edges`, the plan's own `mill_lot`: "painted lines nearly gone, saplings through the asphalt"). That is defect 1.
2. **"Close the map. Draw the town."** Done from memory. A cross with a long top. The Corbin River runs south down the west side with the wooded far bank behind it; the mill and its stack sit on the weir; the mainline and the yard lie between mill and town; the bypass crosses the north-west on piers. Mill Street runs east from the mill gate, bends at the crossing, carries the Core past the Lamplight, the shelter and the library, and leaves as Corbin Road past the last streetlight into Kraus's fields. Garrow, Court and Pell cross it. North they climb past Spring and Linden to the park and Ridge Avenue: St. Brigid's at the top of Garrow, the war memorial at the top of Court, the water tower on Pell's line. South they drop through the Flats (Tanner, Ash, Furnace) and end on the tannery chimney, the waterworks and the salt shed, with the old branch embankment and Tanner Hill behind. East of Pell is the 1926 addition, 8 m out of line, emptied to the south-east, ending at Lowell. West is work, north is up and money, south is down and poor, east is leaving. Pass.
3. **"Tyler and Elena: how each gets home, where they meet, where one avoids the other."** Tyler lives in the Garrow Street flats on the north side of Mill Street (door at x -86), 44 m west of the Lamplight. Elena lives on the south side at x 84, 40 m east of the library. Both walk Mill Street, and between their doors are the Wash-O-Mat (both use it: trips 6 and 10), the shelter where Tyler hangs about at 16:30, and the library bench. That is where they meet by accident. Tyler avoids her by his back stair, the back lot and Lamplight Alley to the diner's kitchen door (145 m against 72 m), fenced on the Mill Street side (`alley_core_nw`). Elena avoids him by the library's staff door, the passage behind the S&L and Court Street, never setting foot on Mill Street (trip 4's back way, 217 m against 86 m). Pass.

## GATE 2: rubric (town-map.md part 9)

| Row | Score | Why |
| --- | --- | --- |
| **Has a reason** | **4** | The data is at 5: every street has a cause, every emptied lot a dated event with what stood there and what it left, every tree a reason and an age ("17 years' growth since the house went"), every yard a household. Much of it stands in the street: Garrow ends on the tannery ruin (`outer_garrow_south`), Court on the waterworks (`outer_court_south`), Kessler Alley on its gate (`alley_kessler_closed_end`), Sexton's Lane runs under the bypass bank (`alley_depot_north`). Held at 4 by things a rule or a fill pass placed against the story: a day shift's cars, a forklift and a raised barrier at a mill shut nine years (`outer_mill_forecourt`, `outer_mill_gate`, `outer_substation`); a vehicle standing in the wheel tracks of every house alley (16 of 21 alleys list `parked_car`; `alley_east_1`, `alley_east_2`, `alley_flats_w1`, `alley_flats_e1`, `alley_flats_e2`, `alley_rail_1`, `alley_rail_2`, `alley_rail_3`); a pickup on a terrace that only steps reach (`close_car_terrace`). |
| **True to the pegs** | **4** | Same world as the street pegs: brick row and wires on Mill Street (`town_core_nw`, `outer_mill_street_west` against peg 06), the stack and mill halls over the end of an ordinary street (`outer_mill_gate` against peg 07), porches close to the road with a tower and a hill closing the view (`outer_garrow_north_spire`, `town_pilot` against peg 08), ballast, rails and scrub (`town_rail_1`, `close_car_on_blocks` against peg 10). The wooded hill now stands behind the street ends (`outer_court_south`, `outer_garrow_south`, `outer_tanner_hill`), which is the lead peg's main point. The plan's blocks, alleys and alley houses match peg 04. Held at 4 by the river, the town's reason: a flat dark slab whose weir reads as painted parking bays (`outer_river_weir`), and by kerbs and walks that are new, even concrete everywhere. |
| **Learnable** | **5** | One spine and three cross streets, each end closed by its own thing, and each direction means something. From any Core or Flats corner I can say which way the mill, the church and the bottoms are, and the stills confirm the landmarks stand where the skeleton says (`outer_mill_gate`, `outer_ridge_church`, `outer_garrow_south`, `outer_court_south`, `outer_pell_south`). I could give a stranger directions without the map. |
| **Filled** | **4** | Lived-in ground is someone's and differently used: wash line and chain link (`town_library_block`), trampoline and slide (`town_flats_e2`), camper behind the fence (`alley_pilot`, `close_camper`), grape frames and pool (`alley_flats_e2`), garages, sheds and alley houses on every lane. 0 lived-in yards open by more than 10 m. The schoolyard now reads as a schoolyard (`town_schoolyard_court`, `town_flats_w2_over_the_fence`). Held at 4 because the large named spaces are still sheets (`outer_mill_forecourt` lower two-thirds, `town_rail_3` right, `town_depot_north` left), the emptied lots are all covered by one regular grid of identical grass tufts (`town_orchard_hill`, `town_east_3`, `alley_east_3`), and the alley kit is one list (bins, a parked car, a boat under a tarp) on almost every house alley. |
| **Distinct districts** | **4** | Core: brick fronts, patched asphalt alleys with fire escapes and dumpsters (`town_core_nw`, `alley_core_nw`, `alley_core_ne`). Ridge: three storeys, iron fences, conifers, a strip of broken asphalt in cobble (`town_loose_tower_lane`, `town_laurel_top`, `alley_laurel_top`). Company Flats: doubles in rows, chain link, oiled gravel (`town_pilot`, `town_flats_w1`). East Flats: hipped 1920s houses among empty lots (`close_hipped_flats_e1`, `close_hipped_east_2`, `town_east_2`). Rail: sheds, ballast, ash lanes against barbed wire (`town_rail_2`, `alley_rail_1`, `alley_rail_3`). The alleys are now told apart by surface and fence. Not 5: the house streets north of Mill Street (`town_core_n2e`) and in the Flats (`town_flats_e1`) differ mainly by their trees, so one glance there says "houses", not which. |
| **Edges** | **4** | Each side now ends on its own thing and it shows: the wooded far bank over the water (`outer_far_bank`); the bypass on piers and the ridge woods (`outer_under_overpass`, `close_school_bus`, `town_loose_ridge`); verge, sagging wire, hedgerow and hay with the streetlights stopping (`town_loose_orchard`, `close_farm_fence_2`, `town_loose_hill_lane`); the salt shed, the embankment with its telegraph poles and Tanner Hill (`outer_pell_south`, `outer_tanner_hill`). Nowhere does a street run to an open horizon. Held at 4 by faults in how three edges are drawn: a strip of grass floats across the hedgerow trunks and fence posts (`outer_east_fields`), a ruler-straight raised strip runs 100 m across Kraus's field (`outer_lowell_north`), the ridge woods' canopy shows as hard-edged translucent polygons at about 50 m (`town_loose_ridge`), and the weir does not read as falling water (`outer_river_weir`). |
| **Shows its losses** | **4** | Loss is clustered where the biography puts it, and the playbook's own list is on the ground: kerbs and walks with no houses (`town_east_3`), steps to nothing beside the borough's sign (`town_east_2`, right), a chimney base in the thicket (`town_east_3`, left), a gap on Mill Street with a van in it and the neighbour's side wall (`town_rexall_gap`), a bare car on blocks in birch by the tracks (`close_car_on_blocks`), the tannery ruin (`outer_garrow_south`). 15 dated events, 65 lots, each with its own evidence item. Held at 4, and not far from 3, by three things. The emptied lots share one cover and one tree: the fire lots and the shutdown lots on either side of Eleventh Alley look the same (`alley_east_3`), and the thing that tells them apart is one small object 20 to 40 m off. The trees read decades older than the dates: "17 years' growth" sumac and locust are drawn as leaning trunks half a metre thick. And the biggest loss in town, the mill, reads as open (defect 1). You can see that houses left and from where. You cannot see roughly when, or that the mill did. |
| **Works at eye level** | **4** | Views close: the stack over the gate, the steeple up Garrow, the church filling the end of the street (`outer_ridge_church`), the chimney and the hill, the waterworks, a house across the end of Kessler Alley, the bypass ramp over Sexton's Lane. Fences hide and reveal: board on the Core's backs, chain link in the Flats, iron on the Ridge, barbed wire on the yards. The hill shows as slope (`close_car_slope`, `town_depot_north`). Vehicles stand on their wheels and read as what they are. Not 5: the frames that fail are at places that matter (the weir, the mill gate and forecourt, the east edge's floating strip), the tall grass is a visible grid, and every alley still runs dead straight, now usually to a parked vehicle. |
| **Serves the game** | **4** | Route choice is about people and it is built: 11 trips have a public and a back way with lengths and who sees you; six back doors work and four are keyed, so going round without a key costs 41 to 308 m (`verify.txt`); the Core's back ways are fenced from the street (`alley_core_nw`), the Flats' are open to the yards (`alley_flats_e2`), the rail lanes are walled both sides (`alley_rail_3`). Locals stand where 16:30 puts them (`town_pilot`, `town_core_n2w`, `outer_ridge_church`). Hidden places exist in stills: under the bypass (`close_school_bus`), the back lot, the ruin. Not 5: none of this was seen in play, no still shows anyone on a back way, the river bank's hidden rung is not shown, and the mill gate, the end of Nadia's daily run, is a blank board fence with a van parked at it (`outer_mill_gate`). |

**Average: 37 / 9 = 4.11.** Nothing below 4. Has a reason, Filled and Serves the game are each 4. The pass line is met on the numbers.

### The attention points, answered directly

- **Emptied lots: do they read as lost houses?** On Pell at 20 to 25 m, yes: three concrete steps, a dated sign, a tin sign on posts, a chimney base (`town_east_2`, `town_east_3`). From an alley or from 40 m, they read as an old wood in rough grass (`alley_east_3`). **Do they differ by what took them?** In the data, fully. At eye level, only by one small object each; cover, tree size and tree spacing are the same for a 1991 fire, a 1997 shutdown and a 2005 condemnation.
- **Alleys.** Good, and the best change of the round. Five surfaces by district, fenced and open ends, and each Core alley has its own event. Still straight, and now with a vehicle in the tracks of nearly every one.
- **Back yards.** Good. They say who lives there.
- **Schoolyard.** Reads as a schoolyard: full court, hoops, flag, portable, staff cars, bike rack. Large and clean but no longer a bare sheet.
- **Mill forecourt and gate.** Dressed, but as a working mill. The forecourt is still mostly plain asphalt in frame, and the gate is a blank fence with no chained gates, no setts and no flagpole.
- **River and weir.** The weakest pictures in the set. The far bank reads as a wooded hillside in fog. The water is a flat slab and the weir reads as a kerb and painted bays.
- **Edges.** Each side differs and none ends on a line. Three drawing faults (above).
- **Vehicles.** On their wheels, measured and seen. They read as real: the box truck, camper, pickup, cargo trailer, yellow bus, loader-backhoe with its bucket down and legs out, the bare car on blocks, the old wrecker (its bed is a flat black silhouette, acceptable in fog). Faults: the rust paint on the pickups (yellow with red blotches, seen in five shots), and a thin loop hanging under most models.

### Pilot question

"Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"

For the streets with houses on them, the yards and the alleys: no. For four places: probably yes.
- **Flat:** the river and weir (`outer_river_weir`), the forecourt (`outer_mill_forecourt`).
- **Too neat:** the tall grass in ruled rows (`town_orchard_hill`, `town_east_3`); a row of identical box trailers side by side (`town_loose_mill_west`).
- **Too straight:** the raised strip across the field (`outer_lowell_north`); the alleys.

## COMPARED WITH GOLD

No whole town has been promoted. Against the pilot block (`town_pilot`, `alley_pilot`): **equal** on house streets and yards, and the alleys elsewhere now match it; **worse** on open ground (the forecourt, the emptied lots' cover) and on water. Against the lead peg (01): **closer than before** on the setting, since the hills are wooded and stand behind the street ends; **worse** on the river. Against the board's "avoid" list: nothing on it is now plainly broken except "too neat, too clean" on the emptied lots and the kerbs.

## DEFECTS (ranked by score gain)

1. **The closed mill is dressed as a working one.** Where: the forecourt south of the gate, x -316, z -118 to -52 (`outer_mill_forecourt`, `outer_substation`): about a dozen clean cars nose-in in fresh bays, a forklift in its lane, pallets and stock by the dock. The gate at the west end of Mill Street (`outer_mill_gate`): the barrier arm is up, the guard hut is glazed, a van is parked in the lane in front of it, a pole stands on the stack's sight line, and the fence across the end is a blank board wall with no gates in it. layers.md L7, the plan's `edges` ("the chained gates of the paper mill in their little square") and the plan's own mill features (`mill_lot`: "painted lines nearly gone, saplings through the asphalt, one light still on"; `mill_office`: "clock stopped, windows boarded"; `gate_square`: "setts, a flagpole, the chained gates") all say the opposite. `build_lots.py` (`fill_bare_ground`) fills the bays with "the day shift's cars". Rows: Has a reason to 5, Shows its losses toward 5, Serves the game (Nadia's run ends here).
   Fix:
   - Build what the plan already says. Two tall mesh gates on Mill Street's line, chained, with the company name on an arch or board; setts and the flagpole in the square; the barrier arm down or snapped; the hut's glass boarded.
   - Empty the bays. Leave two or three abandoned cars on flat tyres with leaves against them, or give the cars a stated present-day owner (for example Tri-County Freight renting one fenced corner, with its sign). Take out the forklift, or leave it dead under a tarp.
   - Age the asphalt: bay lines nearly gone, birch and ailanthus saplings through the cracks along the hall wall, moss and leaf drift where nothing drives, one lit mast. That also fixes the bare sheet without inventing a shift.
   - Move the pole and the parked van off the centre of `outer_mill_gate` so the stack closes the street cleanly.
2. **Emptied lots share one cover and one tree.** Where: east of Pell both sides of Eleventh Alley (`alley_east_3`, `town_east_3`), the Hollis lot on Alder (`town_orchard_hill`, right). The tall grass is identical tufts in rows; "big" sumac, locust and box elder are drawn as mature forest trunks, leaning, whatever the species or the year. Rows: Shows its losses to 5, Filled to 5, Works at eye level.
   Fix:
   - Break the grid: jitter tuft position, height and yaw, clump them, leave bare and trodden patches and a worn short cut across each block.
   - One cover per event, which the data already names: graded fill with thin grass for the 2003 lots; bramble and sumac inside the foundation for the fire lots; hay stubble and stakes for the unsold 1926 lots; rank grass and willows on the flood lots; mown lawn where the neighbour moved the fence.
   - Size trees by species and by `lost_year`: sumac 3 to 5 m, many stems, each under 12 cm; locust and box elder after 17 years no thicker than 25 cm; only trees that stood in the old yards may be thick. Stop the uniform lean.
   - Add one fixed shot per event from the sidewalk at 8 to 10 m, so the next judge can see the evidence.
3. **The river and the weir do not read as water falling.** Where: `outer_river_weir` (the crest is a thin kerb, the apron's white strokes read as parking bays, the pond is a matt slab with dark blotches), `outer_far_bank` (flat slab). Rows: Edges to 5, True to the pegs toward 5, Works at eye level.
   Fix:
   - A concrete sill with a visible drop of 1 to 2 m, a continuous ragged white band along its foot, and lighter, broken water below against dark, smooth water above.
   - Replace the parallel strokes with irregular foam streaks that fade downstream.
   - Put the race intake and its rack, the riprap and the bank seat in the frame, and give the pond a faint band of reflected far bank.
4. **Drawing faults at the east and north edges.** Where: Lowell Street's east side at z -150 (`outer_east_fields`): a grass strip floats above the ploughed ground and cuts the hedgerow trunks and fence posts in two. Lowell looking north (`outer_lowell_north`, right): a straight raised strip runs from mid-frame to the fog across the field. East end of Ridge Avenue (`town_loose_ridge`, top left) and the far bank from the weir (`outer_river_weir`, top right): the woods' canopy shows as translucent polygons with hard straight edges. Rows: Edges to 5, Works at eye level.
   Fix:
   - Lay the verge and hedge-bank pieces on the terrain's height at every vertex, or cut them from the field mesh, so nothing overlaps.
   - Find the field layer whose edge stands proud and bury or bevel it.
   - Give the canopy cards a ragged alpha-tested edge and fade them in with distance; no card should show a straight side against the sky.
5. **Every house alley has a vehicle standing in its tracks and the same kit.** Where: `alley_east_1`, `alley_east_2`, `alley_flats_w1`, `alley_flats_e1`, `alley_flats_e2`, `alley_rail_1`, `alley_rail_2`, `alley_rail_3`, `alley_orchard_low`, `alley_orchard_hill`. Data: 16 of 21 alleys list `parked_car` (Kessler has a box truck instead), 8 list `boat_tarp`, and every alley outside the Core lists bins. Rows: Has a reason to 5, Distinct districts, Works at eye level.
   Fix:
   - Park on a garage apron or a yard pad beside the lane, nose in, not in the tracks. Leave one alley in three with no car.
   - Draw the kit from the households on the lane, as the yards already are.
   - Let two or three alleys close on something else: a garage built out to the line, a jog at Pell (L5).
6. **Bare gravel where the plan promises a boundary or stock.** Where: Garrow Street's west side at z 131 to 150, the Voss yard's corner (`town_depot_north`, left half): a plain gravel bank meets the sidewalk with no fence, though the plan has a Garrow Street fence with a hole in it. Depot Road's west side in front of Pruitt Salvage (`town_rail_3`, right half): 20 m or more of empty gravel. Rows: Filled to 5, Has a reason.
   Fix: the grey board fence along Garrow with the lath stacks and the coal truck showing over it; at the salvage, a row of wrecks for sale nose-out to the road, a price board, tyre ruts.
7. **Rust paint on the pickups.** Where: `town_core_n2e`, `town_library_block`, `town_schoolyard_court`, `town_rail_2`, `town_depot_north` (yellow with red blotches), `outer_mill_forecourt` (green with red). It is the most saturated thing in each frame and the same truck five times. Fix: brown streaks at sills, arches and bed seams over a faded body colour; limit the rusted variant to yards.
8. **Pickup across a front walk on a terrace.** Where: lot_090, (-94.9, 201.2) (`close_car_terrace`). Only steps reach the terrace. The round's commit says cars were kept off walks. Fix: put it at the kerb below or on the alley side.
9. **A row of identical box trailers.** Where: lot_033 on Garrow north of Mill Street (`town_loose_mill_west`, left); the data has 12 on the lot. Fix: two or three kinds, uneven gaps, one on blocks with no wheels, one with a door hanging, saplings between them.
10. **The Rexall wall's ghost stair cannot be read from the bench.** Where: lot_143, across Mill Street from the library bench (`town_rexall_gap`): the wall facing the gap is plain dark brown with a stepped top. Fix: lighter plaster patches, a diagonal stair scar and floor lines on that wall, with the faded painted sign above them.
11. **Small things.**
    - A thin loop hangs under most vehicle models (`close_car_slope`, `close_pickup`, `close_school_bus`, `close_camper`). Remove the stray mesh piece.
    - A tree trunk passes through the eave of the house at the west mouth of Slag Alley (`alley_flats_e1`, top left). Move the tree 2 m.
    - The bypass deck over Depot Road is a thin slab with no pier in view (`outer_under_overpass`), while `close_school_bus` shows proper piers and beams. Give the deck a girder depth of 1.5 m and a parapet.
    - `town_park_block`: a flat dark green wall runs 60 m along the park. Break it into hedge lengths with gaps, or make it the rock bank.
    - `works_town_00_lot_002`: a board fence with no posts or gate fills the frame. Add posts, a gate and a leaning panel, and re-aim the camera.

## BEST THING

The south ends of the three long streets. Garrow closes on the tannery ruin and its chimney with Tanner Hill behind (`outer_garrow_south`), Court on the waterworks (`outer_court_south`), Pell on the salt shed under the embankment's telegraph poles (`outer_pell_south`). Three streets, three different endings, each with a date, and the hill the pegs asked for. Close second: loss put at the walk where a walker meets it, the borough's sign and three steps to nothing on Pell (`town_east_2`). That is the standard for defect 2.

## VERDICT: escalate

The numbers pass: 4.11, nothing below 4, and the three required rows at 4. I escalate, not pass, for one reason. This town would become the gold example, and at its centre the build contradicts the town's own history: the mill that shut nine years ago has a day shift parked at it, a raised barrier and no chained gates (defect 1). The same answer would have to be given to question 1 for that mark: "to fill space". It is a small, located fix, and so is defect 4 (three drawing faults at the edges). My recommendation to the lead: have defects 1 and 4 fixed, retake `outer_mill_gate`, `outer_mill_forecourt`, `outer_substation`, `outer_east_fields`, `outer_lowell_north` and `town_loose_ridge`, and pass it on those six frames without another full round. Defects 2 and 3 are what would lift the average well clear of the line.

---

## Previous round (read after scoring; no score changed)

I could read both `shortfall-S.md` (3.78, return) and `shortfall-T.md` (3.44, return). I come out higher, at 4.11. Row by row against S and T: Has a reason 4 (4, 4); True to the pegs 4 (3, 3); Learnable 5 (4, 4); Filled 4 (4, 3); Distinct districts 4 (4, 4); Edges 4 (3, 3); Shows its losses 4 (4, 3); Works at eye level 4 (4, 3); Serves the game 4 (4, 4). The rises are where round 3 did real work: the hills, the edges and the alleys.

### Fixed since S and T

- **Floating school bus** (S 5, T 4, T gate 1). On its tyres (`close_school_bus`). Verify now measures every vehicle and fails over 5 cm, as T asked: 511 settled, widest gap 4.7 cm.
- **Backhoe as a goalpost, bucket in the paving** (T 4). Now a folded loader-backhoe with bucket down and legs out (`close_backhoe`).
- **Tow truck bed a black tangle** (T 4). A clear deck and A-frame now (`close_tow_truck`), though still flat black.
- **Car on blocks** (S 5, T 4). Bare, no wheels, sitting on its blocks (`close_car_on_blocks`).
- **Hills do not wall the town; Tanner Hill never shown** (S 1 and 2, T 6 and 8). Wooded and visible behind the street ends (`outer_court_south`, `outer_garrow_south`, `town_flats_w1`), and `outer_tanner_hill` is clear of the tree.
- **South ends alike** (S 1, T 6). Pell now ends on the salt shed under the embankment and its poles; Court on the waterworks; they no longer swap.
- **East edge a ruled plough line** (S 1). Verge, hedgerow, hay and a farm fence now (`town_loose_orchard`, `close_farm_fence_2`, `town_loose_hill_lane`). It brought new faults (below).
- **Alleys share one template** (S 3, T 3). Surfaces now differ by district: patched asphalt, gravel two-track, oiled gravel, broken asphalt in cobble, ash against barbed wire (`alley_core_ne`, `alley_core_n2w`, `alley_flats_e1`, `alley_laurel_top`, `alley_rail_3`).
- **Mill Street's losses in no shot** (S 4). The Rexall gap is shot (`town_rexall_gap`). The gap and the side wall read; the ghost stair does not (defect 10).
- **Emptied lots read as a park with one stamped kit** (T 1, S noted). Evidence is now by event and stands at the walk: the dated sign and steps, the tin sign, the chimney base (`town_east_2`, `town_east_3`). Turf replaced by tall grass. Half fixed: see "still there".
- **Schoolyard a bare sheet** (S 7, T 2). Court, hoops, chalk, portable, cars: it reads.
- **Repeated blue sedan** (T 9). Car paints vary now; I saw no pair of the same car in one frame.
- **Shrubs as cubes on stilts** (T 7). Now lumpy clumps with twigs (`close_hipped_east_2`, `outer_lowell_north`). Still blocky, no longer on legs.
- **Blocked shots** (S 6, T 10). `close_box_truck`, `outer_tanner_hill` and `town_loose_lowell` now show their subjects.

### Still there

- **The river is a flat sheet and the weir is not a place** (S 2, T 5). The camera moved and a sill and riprap were added, but the picture now reads as a car park by a kerb (defect 3). This is the third round it has been named.
- **The pickup across the front walk** (S 5, T 4) at lot_090 (`close_car_terrace`), although the commit says cars were kept off walks.
- **The forecourt is still mostly bare asphalt in frame** (S 7, T 2), now with the wrong story on top (defect 1).
- **The emptied lots still read alike from an alley** (T 1): one cover, and mature trunks at even spacing (`alley_east_3`). The kit differs by event now; the ground and trees do not (defect 2).
- **Alleys dead straight to the vanishing point** (S 3, T 3). The pole is no longer the only thing there; a vehicle is.
- **Bare gravel yards** (T 2): `town_rail_3` right half unchanged; `town_loose_depot` now has an office trailer and a truck.
- **Overpass deck as a thin plank** (named by Q, carried by T) in `outer_under_overpass`.
- **The green wall along the park** (S, Filled row) in `town_park_block`.
- **`works_town_00_lot_002`** is still a fence across the frame (S 6).

### New this round

- **The mill dressed as working** (defect 1). The two evaluators pulled opposite ways on the forecourt: S asked for a closed mill's forecourt that "has not been driven on in years"; T asked for "the day shift's cars nose-in" because "it is 16:30, so the shift is on". The worker followed T. S was right: the plan and layers.md say the mill is shut. I record this because the fault came from an evaluator's fix, not from the worker's design.
- **A vehicle and the same kit in every house alley** (defect 5). T asked for "a parked car or boat, bins at each gate" along each alley, and every alley got all three.
- **Tall grass in ruled rows** on the emptied lots (defect 2), new with the cover that replaced the turf.
- **Floating grass strip, raised field strip, hard-edged canopy polygons** (defect 4), new with the hedgerow and the wooded hills.
- **Rust paint on the pickups** (defect 7), new with the twelve car paints.
- **Not named before, though probably not new:** the bare Voss bank on Garrow (`town_depot_north`), the row of identical trailers (`town_loose_mill_west`), the loop under the vehicle models.
