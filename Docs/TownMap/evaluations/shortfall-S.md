# Evaluation S: town map, shortfall pass round 2

JOB: town map / Harlan Mills, shortfall pass round 2 (HEAD 9dd2d0f, changes 0e75b97..9dd2d0f)
EVALUATOR: S, working alone. Shortfall-T not looked for or read.

## EVIDENCE

- Every still in `Docs/TownMap/town-shortfall/` was opened in full: 3 aerials, 30 street shots (`town_*`, `works_town_00_lot_002`), 21 alley shots (`alley_*`), 17 edge and landmark shots (`outer_*`), 15 close views (`close_*`) and `35_back_flats_tyler_inside` (an interior from an earlier run, not judged).
- Game hour in every shot is 16:30 on a weekday in November (town.txt), from the fixed cameras listed in town.txt.
- `town.txt`, `verify.txt`, `simcli.txt`, `warnings.txt`.
- Data: `Docs/Town/harlan_mills.json` (stats, views, edges, privacy ladder, grain differences, loss events) queried with python; `Docs/Town/walk_times.txt`; `layers.md`, `needs.md`, `pegs/pegs.md` and `pegs/_board.jpg`.
- Changes: `git log 0e75b97..9dd2d0f`.
- **Limits.** I cannot run Unity. Everything is judged from stills and data, so nothing was seen in motion and the walking-pace view was not checked. I took no shots myself. The shots are the worker's fixed cameras, rendered by the worker's run.

## GATE 1: hard checks (part 8)

| Check | Result | Evidence |
| --- | --- | --- |
| needs.md, reading.md, layers.md exist | PASS | All three are present. reading.md names Johnsonburg, Tyrone and Westernport/Luke. |
| Skeleton redrawable from memory | PASS | I drew it after closing everything (see question 2). |
| Every bend, jog, dead end and gap tagged with a layer | PASS (data) | layers.md tables; `layer` on the marks in the json. |
| Every square metre is a lot, a street or a named open space | PASS (data) | `stats.unowned_m2 = 0`; 40 open grounds named. |
| No bare ground over 10 m outside named open spaces | PASS (data), with a note | `lots_open_by_more_than_10m`: lived-in house lots 0. The 28 empty lots are loss lots, each named. 12 working yards, widest 11.4 m. Worst circle is 25.1 m on an empty lot at (203, -270). At eye level the large asphalt aprons (`outer_mill_forecourt`, `outer_substation`, `town_flats_w2_over_the_fence`) read as bare, but they are named places. |
| Each landmark closes at least one street view | PASS | 11 sight lines in `stats.views`. Seen in shots: the stack (`outer_mill_street_west`, `outer_mill_gate`, `town_flats_w1`), the steeple (`town_depot_north`, `outer_garrow_north_spire`, `town_loose_mill_west`), the tannery chimney (`outer_garrow_south`), the waterworks (`outer_court_south`), the salt shed (`outer_pell_south`). |
| Districts differ in at least 4 grain settings | PASS | `grain_differences`: the lowest pair is 6 (core / flats). |
| Each side of town ends differently | PASS (plan), weak at eye level | West: mill, river and weir. North: bypass and ridge woods. East: Corbin Road into fields. South: meadow, Tanner Hill and salvage. At eye level the south and east ends look alike (see Edges). |
| Ten most travelled trips traced, walk times in range | PASS | walk_times.txt: "Problems: none". Every daily trip is under 4 minutes except the school run (4.0). |
| Public and back route for the important pairs | PASS | Twelve pairs in walk_times.txt. Trips 3 and 9 have back routes only 2 m longer, so there the choice is about who sees you, not about distance. |
| Every privacy rung in every district | PASS | `privacy_ladder`: four rungs in each of four districts, all named. |
| Trees and ground drawn as layers | PASS | 9,996 trees, 129 of them street trees, 22 stumps. Ground covers are in the lots file. |
| Before and after, one-block close-up | Not re-checked | Not in this round's folder. Carried from earlier rounds. |
| plan_town.py clean, anchors unmoved, verify, walk times within 15 %, simulation | PASS | verify.txt `RESULT: PASS`, 217 anchors reachable. SimCli 427/427. warnings.txt has none. Largest walk-time change is Flats to Rail, +14 %. |
| Mill Street lot widths agreed with the shop-front thread | Not verifiable here | Carried. |

Gate 1 passes. Outside part 8 but plainly broken in the evidence: the **school bus floats about half a metre above the ballast** (`close_school_bus`), even though 2e04e76 says all vehicles are settled.

## GATE 2: rubric (scored before I read any earlier evaluation)

| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | **4** | layers.md and the loss table give every jog, kink, dead end and empty lot a dated cause, and many causes can be seen. Garrow ends on the tannery chimney (`outer_garrow_south`), Mill Street ends on the mill gate and stack (`outer_mill_gate`), Kessler Alley is gated where the yards stopped (`alley_kessler_closed_end`), and Sexton's Lane runs along the bypass bank (`alley_depot_north`). It falls short of 5 because some ground is explained in the data but looks arbitrary in the picture: the plowed field ruled straight against Lowell Street's kerb (`town_air_from_south_east`), and the bare green plain with coal heaps south-west of the mill (`town_air_from_south_west`). |
| True to the pegs | **3** | The street-level pegs come through well: wires everywhere, porches close to the road, the stack over the end of an ordinary street (`outer_mill_street_west` against peg 07), the steeple closing Garrow (`town_depot_north` against peg 08). The lead peg is a town in a pocket walled by wooded hillsides, and that does not come through. In the aerials the hills are bare, smooth brown planes and the town sits on flat ground with flat fields to the east and south (`town_air_from_north` foreground, `town_air_from_south_east`, `outer_far_bank`). The river is a flat dark sheet with a straight grass bank and the weir is a thin white line (`outer_river_weir`). It is a plausible town, but laid over peg 01 it would stand out at once. |
| Learnable | **4** | Mill Street is the spine, with Garrow and Court as its two cross lines. Uphill means the Ridge and money, west means the mill and the rail, south-east means the emptied Flats. Each long street ends on a different landmark. I could give a stranger directions without the map. It falls short of 5 because the residential streets look much alike between landmarks (`town_flats_e1`, `town_orchard_low` and `town_east_1` could be swapped). |
| Filled | **4** | Block middles are fences, garages, sheds, campers, wash lines and alley houses, each different (`alley_core_ne`, `alley_pilot`, `alley_flats_e1`, `alley_rail_3`, `close_camper`). Data: 2,748 things in yards and 0 lived-in yards open over 10 m. Empty ground is concentrated in the loss lots, where it belongs. It falls short of 5 because the big working aprons are open asphalt with a few objects on them (`outer_mill_forecourt`, `outer_substation`), and `town_park_block` is a long green hoarding along open grass. |
| Distinct districts | **4** | Core: brick fronts, asphalt alleys with dumpsters (`town_core_nw`, `alley_core_nw`). Ridge: iron fences, conifers and three-storey houses (`town_laurel_top`, `alley_laurel_top`). Rail: corrugated sheds and ballast (`town_rail_2`, `town_loose_depot`). The Flats, the hipped-foursquare blocks east of Court and the lower Orchard blocks share one look at street level and the same gravel two-track alley with a grass median (`alley_flats_w1`, `alley_rail_2`, `alley_orchard_low`, `alley_east_1`). From one glance in those parts you know you are "in the houses", but not which houses. |
| Edges | **3** | In the plan each side ends differently. At eye level the east edge is a farm wire fence, then a flat plowed field into fog (`outer_east_fields`, `close_farm_fence_1`, `town_loose_orchard`). From the air the field meets Lowell Street on a ruled line (`town_air_from_south_east`), which is exactly the "town that stops at a line on flat ground" the pegs say to avoid. The south ends of Court and Pell are both flat meadow with one lone building in fog (`outer_court_south`, `outer_pell_south`), and Tanner Hill, which layers.md says every south street looks at, does not show in either. The west river edge is the weakest picture in the set (`outer_river_weir`). The north edge (bypass, Sexton's Lane, the salvage yard on Depot Road) is good. |
| Shows its losses | **4** | Loss clusters where the biography says it should. East of Pell, Furnace and Eleventh read as emptied: foundation outlines, walks to nothing, thickets and old trees in the lots (`town_east_3`, `alley_east_3`, `town_air_from_south_east`). 15 dated events, each with physical evidence. It falls short of 5 because Mill Street's missing teeth (the Rexall gap, the burger pad, the lunch-trade lot) appear in no shot. `town_core_nw` and `outer_mill_street_west` show unbroken frontage, so on the main spine you cannot see what left. |
| Works at eye level | **4** | Most streets close on something: the steeple, the stack, the chimney, the waterworks, a house at the end of Linden (`town_core_n2e`), the Kessler gate. Fences hide and reveal backs (`alley_core_ne`, `alley_pilot`). Grades show on the hill (`close_car_slope`, `town_depot_north`). It falls short of 5 because nearly every alley is dead straight with a pole centred on the vanishing point (`alley_core_nw`, `alley_core_n2w`, `alley_flats_e1`, `alley_east_2`, `alley_east_3`, `alley_rail_2`), and several fixed shots face a blank fence or wall (`town_loose_lowell`, `works_town_00_lot_002`, `close_box_truck`). |
| Serves the game | **4** | Routes are a choice about people: the back ways run by back doors and alleys and say who sees you, and Tyler's smoke-break alley, the library staff door and the S&L passage let people avoid each other off Mill Street. At 16:30 the locals stand where the schedules put them (Tyler at the shelter, Deb on the library bench, Wes and Manny at the Wash-O-Mat). It falls short of 5 because two of the ten trips (yard gate, Dale's) have back routes that save nothing, and this could not be judged in motion. |

**Average: 34 / 9 = 3.78.** Nothing is below 3. Has a reason, filled and serves the game are each 4. The average is below 4, so the job does not pass.

### The three questions

1. **"Point at any bend, gap or block. Why is it like that?"** Tanner Street jogs 8 m at Pell because the 1926 addition was surveyed from a different stake (L5). Garrow ends on the tannery chimney because the tannery stood on the run before the grid (L1). The emptied blocks east of Pell are the newest, cheapest housing, gone at the 1997 and 2001 shutdowns and the 2003 blight grant (L7). I found no mark whose honest answer is "to look less regular". The nearest is the ruled edge of the plowed field at Lowell Street. It does have a reason ("nothing east of Lowell was ever staked"), but it does not look like one.
2. **"Close the map. Draw the town."** Done from memory. The river runs south on the west side, with the mill and stack at the weir and the rail yard along the river. Mill Street runs east from the mill gate, bends at the crossing and carries the Core. Garrow and Court run north and south across it. To the north the ground climbs to Linden, the park and the war memorial, then Ridge Avenue with St. Brigid's and the water tower. To the south are the Flats (Tanner, Ash, Furnace), with the school by Furnace. Pell marks the jog into the 1920s addition, which is emptied to the south-east and ends at Lowell and the fields. Tanner Hill is to the south, and the Route 9 bypass crosses the north-west over Depot Road.
3. **"Tyler and Elena: how each gets home, where they meet, where one avoids the other."** Tyler lives over the shop on Garrow and Mill (north side, 44 m to the diner). Elena lives on the south side of Mill Street near the library (40 m). Both walk Mill Street, so they meet by accident at the shelter and the library bench between their doors. Tyler can avoid her by Lamplight Alley behind the north side. Elena can avoid him by the S&L passage and the library's staff door on the south side, never touching Mill Street. That is an answer.

**Pilot question** (Jov has rejected work for being flat, boxy, too straight, too neat): yes in part. The street fronts and yards are past that. The edges, the river and the hills would draw the same rejection: flat planes of field and bare slope, a ruled field edge, a river that is a flat sheet, and alleys that all run ruler-straight to a centred pole.

## COMPARED WITH GOLD

There is no promoted gold for a whole town. Against the lead peg (01, Johnsonburg): **worse** on the setting, because the hills are bare and the river is flat and straight, where the peg has wooded walls and a bending river with width. **About equal** at street level on wires, porches and the stack closing the street. Against the board's "avoid" list: one grid bearing is avoided, open block middles are avoided and evenly spread trees are mostly avoided. "A town that stops at a line on flat ground" is **not** avoided on the east and south.

## DEFECTS (ranked by score gain)

1. **East and south edges stop on flat ground, and the south ends look alike.** This is worth Edges 3 to 4 and, together with defect 2, the pass. Locations: Lowell Street east side and Corbin Road (`town_air_from_south_east`, `outer_east_fields`, `close_farm_fence_1`, `town_loose_orchard`); the foot of Court and of Pell (`outer_court_south`, `outer_pell_south`).
   Fix:
   - Set the Kraus field back from Lowell behind a hedgerow of scrub and volunteer trees along a ditch, with the fence line broken and leaning.
   - Add a farm lane and a field gate, and make the ground rise toward the farm.
   - Make Tanner Hill's wooded slope rise visibly behind the waterworks and the salt shed: darker and denser, close enough that fog does not erase it at 60 to 120 m.
   - Show the branch-line embankment across the end of Pell so the two south ends close on different things.
2. **Hills and river do not match the lead peg.** Worth True to the pegs 3 to 4. Locations: the north-east hill and the foreground ground plane in `town_air_from_north`; the far bank in `outer_far_bank`; the river and weir in `outer_river_weir`; the open plain with coal heaps in `town_air_from_south_west`.
   Fix:
   - Plant the ridge top, Tanner Hill and the far bank solid with trees: mixed bare hardwood and conifer, dense enough to read as woods from the aerial and as a dark wall from the street.
   - Give the river a bank with width, stone and scrub, an irregular edge and a visible bend.
   - Make the weir a stepped concrete sill with white water below it, not a line.
   - Break up the green plain south-west of the mill with the settling ponds, the chip pad and scrub named in layers.md.
3. **Alleys share one template.** They are straight, a single width, have a pole centred on the vanishing point, and, outside the Core, the same gravel two-track with a grass median. Worth Distinct districts 4 to 5 and Works at eye level toward 5. Locations: `alley_flats_w1`, `alley_flats_e1`, `alley_rail_2`, `alley_orchard_low`, `alley_laurel_top`, `alley_east_2`, `alley_core_nw`, `alley_core_n2w`.
   Fix:
   - Offset the pole line to one side, and let it switch sides where a yard took the easement.
   - Give the Ridge carriage lanes brick or old asphalt with a crown, and the rail lanes cinder and ash with no median.
   - Let one alley per district kink or narrow where a garage was built out (with the cause recorded), so the alley's end is not a straight vanishing point.
4. **Mill Street's losses are invisible.** Worth Shows its losses 4 to 5. The Rexall gap (lot_143, lot_148), the burger pad (lot_327) and the lunch-trade lot (lot_323) appear in no shot. `town_core_nw` and `outer_mill_street_west` show unbroken frontage.
   Fix:
   - Make sure at least one gap, with the painted side wall and ghost stair, can be seen from the shelter or the bench, both of which most of the town passes.
   - Add a fixed shot of it.
5. **Vehicle placement errors.**
   - `close_school_bus`: the bus floats about 0.5 m above the ballast by the overpass pier. Fix: re-run SettleVehicles for it, or check whether its collider or ground sample hits the pier footing.
   - `close_car_terrace`: the pickup stands across the front walk at the top of the steps, with a yard tree against its flank. Fix: move it to a drive or the kerb.
   - `close_car_on_blocks`: the body reads as hovering above the blocks. Fix: lower it onto them.
6. **Wasted or blocked shots** make parts of the town unjudgeable. Locations: `town_loose_lowell` (a board fence filling the frame), `works_town_00_lot_002` (a fence across the frame), `close_box_truck` (the truck behind a brick wall), `outer_tanner_hill` (a tree trunk in the lens).
   Fix: apply the clearance rule from 570f432 to these cameras as well, and re-aim them down the street or lane.
7. **Large working aprons read as empty asphalt.** Locations: `outer_mill_forecourt`, `outer_substation`, the schoolyard in `town_flats_w2_over_the_fence`.
   Fix: weeds through the cracks along the fence foot, a chained-off section, a dumpster, trailers parked nose-in at the wall, and patched asphalt in a different tone. A closed mill's forecourt should show that half of it has not been driven on in years.
8. **Same tree silhouette repeated** in the Flats streets and the east alleys (`town_east_2`, `town_east_3`, `alley_east_3`, `town_park_block`). Fix: more variants, or mirrored and scaled instances with different crown breaks.

## BEST THING

The landmark sight lines: every long street ends on its own singular thing (steeple, stack, chimney, waterworks, salt shed, water tower, hay barn). Together with a biography that dates every gap, this makes the town learnable and gives it a reason. `town_depot_north` (the cottages on their bank, Garrow climbing to St. Brigid's) is the shot most worth keeping as a standard.

## VERDICT: return

The average is 3.78 against a needed 4.0. The two 3s are Edges and True to the pegs. Both come from the same cause, the setting: the town sits on flat, bare planes and a flat river, not in a wooded valley. Fixing defects 1 and 2 would very likely lift both rows to 4 and pass the job.

## Previous round

**I could not read shortfall-Q.md or shortfall-R.md.** The attempt to open them was refused by the session's permission check, and I did not work around that. This section is therefore drawn only from the change log (`git log 0e75b97..9dd2d0f`, chiefly 3dfb570 and 2e04e76) set against what this round's shots show. It is not a comparison with Q's and R's defect lists. My scores above were set before the attempt and are unchanged. The lead can grant read access if a direct comparison is wanted.

- **Fixed, and visible in the shots:**
  - Emptied lots now carry evidence (`town_east_3`, `alley_east_3`, the foundation outlines in `town_air_from_south_east`).
  - The schoolyard and the mill forecourt are dressed (`town_schoolyard_court`, `town_flats_w2_over_the_fence`, `outer_mill_forecourt`).
  - The core alleys each have their own feature: the Kessler loading area and gate (`alley_core_ne`, `alley_kessler_closed_end`), the garage row on Plum (`alley_core_n2e`).
  - Districts are set apart by roof form and front fence (`close_hipped_flats_e1`, `close_hipped_east_2`, `town_laurel_top`).
  - A weir now exists below the mill.
  - The new edge and landmark shots exist: weir, far bank, Tanner Hill, the ridge from the core, mill gate, forecourt.
  - I saw no object other than a vehicle standing in a road.
  - The yard vehicles are new models (tow truck, backhoe arm, school bus, car on blocks).
- **Still there, judged from what the changes targeted:**
  - The weir and far bank were added, but the river still reads as a flat sheet (`outer_river_weir`, `outer_far_bank`).
  - Districts are set apart by roof and fence, but the alleys outside the Core still share one gravel two-track template.
  - The aprons are dressed, but they are still mostly bare asphalt.
- **New in this round:**
  - The school bus floats (`close_school_bus`).
  - The pickup stands across a front walk (`close_car_terrace`).
  - Several new or retaken cameras face a wall or fence (`close_box_truck`, `works_town_00_lot_002`, `town_loose_lowell`) or have a tree in the lens (`outer_tanner_hill`).
