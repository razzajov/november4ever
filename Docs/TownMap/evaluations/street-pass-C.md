# Evaluation C: the street pass (the whole town, Harlan Mills)

```
JOB: town-map / street pass (the game draws the plan's whole town), evaluated at 9b2363b (branch tip 7b1deb4)
EVALUATOR: C (independent; did not see evaluator D's report)
VERDICT: RETURN
```

## EVIDENCE

Unity runs on another machine, so I could not take new shots. I judged the worker's shots, all logged in `Docs/TownMap/town/town.txt` at 9b2363b, with the camera positions listed there. **Limit:** no game hour is logged for any shot. All are in the same overcast daylight fog. I could not check night, motion, or the views no camera was pointed at, such as west down Mill Street to the stack.

**Images I looked at and cite**
- **Air:** `town_air_from_south_west`, `town_air_from_south_east`, `town_air_from_north`.
- **Blocks:** `town_core_nw`, `town_core_ne`, `town_core_n2w`, `town_core_n2e`, `town_pilot`, `town_library_block`, `town_flats_w1`, `town_flats_e1`, `town_flats_w2`, `town_flats_w2_over_the_fence`, `town_east_1`, `town_east_2`, `town_east_3`, `town_orchard_low`, `town_orchard_hill`, `town_laurel_top`, `town_depot_north`, `town_park_block`, `town_rail_1`, `town_rail_2`, `town_rail_3`.
- **Loose blocks:** `town_loose_depot`, `town_loose_mill_west`, `town_loose_furnace`, `town_loose_lowell`, `town_loose_orchard`, `town_loose_ridge`, `town_loose_tower_lane`, `town_loose_hill_lane`.
- **Alleys:** `alley_core_nw`, `alley_flats_e1`, `alley_east_2`, `alley_kessler_closed_end`, `alley_depot_north`.
- **Outer views:** `outer_ridge_church`, `outer_garrow_south`, `outer_court_south`, `outer_pell_south`, `outer_east_fields`, `outer_lowell_north`, `outer_under_overpass`, `outer_depot_road_south`, `outer_substation`.
- **Doors:** `door_bar_door`.
- **Pilot, for the gold comparison:** `pilot/after/00_plan_from_above`, `pilot/after/12_backs_of_mill_street`.
- **Pegs:** `pegs/_board.jpg` (the ten pegs in `visual-refs/town-map/`).

`/mnt/project-files/visual-refs/_verdicts/` does not exist, so I could not calibrate against Jov's past verdicts as EVALUATION.md asks. That is a second limit.

**Logs:** `verify.txt` (and the copy at `dab175d`), `build23_checks.txt`, `simcli.txt`, `console.txt`, `town.txt`, `pilot.txt`, `anchor_trace.txt`, `floating_slab.txt`.

**My own checks**, all run in a scratch copy under /tmp, with nothing written to the repo:
- **Top-down render:** of `harlan_mills_lots.json`, covering lots, buildings, alleys, street ground and trees.
- **Coverage raster at 1 m:** of lots, street surfaces, alleys and area rectangles over the 30 block rectangles. I then tested the gaps against the plan's area polygons with shapely.
- **Plan regeneration:** ran `Docs/Town/plan_town.py` on a clean `git archive` of HEAD and compared its output with the committed plan.
- **Lots regeneration:** ran `Tools/Town/build_lots.py` on the committed plan and compared its output byte for byte with the committed lots file.
- **Item queries:** looked up the lots and items behind the oddities in the shots.

## GATE 1: hard checks (part 8)

| Check | Result | Note |
| --- | --- | --- |
| `needs.md`, `reading.md` (real towns named, numbers), `layers.md` exist | PASS | Johnsonburg, Tyrone, Westernport measured. |
| Skeleton can be redrawn from memory | PASS | See question 2 below. |
| Every bend, jog, dead end, gap tagged with a layer | PASS | Plan: 23 of 23 streets, 21 of 21 blocks, 21 of 21 alleys and 427 of 427 lots carry `layer`. Edges are tagged by text (`what`), not by layer id. |
| Every m² inside the town is a lot, a street or a named open space | PASS (minor slivers) | Of 345,107 m² of block rectangles, 4,270 m² is not covered by lots, streets, alleys or area bounding boxes. Testing those gaps against the area polygons leaves only margin slivers: about 630 m² at (-309, -312), 300 m² at (-236, -303) and 199 m² at (-127, 305). The plan's own count is `unowned_m2: 0`. |
| No bare ground over 10 m outside named open spaces | PASS on data | Plan: lived-in lots 0; working yards up to 11.4 m; 28 empty lots left open on purpose, each with a stated reason; worst 25.1 m, at the empty lot (203, -270). At eye level, the named schoolyard (`town_flats_w2_over_the_fence`) reads as about 50 m of bare asphalt; see D5. |
| Each landmark closes a street view, sight line drawn | PASS on paper, PARTIAL in game | The plan draws 11 sight lines. In the shots: the church closes Garrow north (`outer_ridge_church`); the tannery chimney closes Garrow south (`outer_garrow_south`); the waterworks closes Court south (`outer_court_south`); the salt shed closes Pell south (`outer_pell_south`). The stack from Mill Street (330 to 429 m) and Kraus's barn (256 m) were not shot. Both Mill Street shots (`town_core_nw`, `town_core_ne`) end in blank fog. See D4. |
| Each district differs in at least four grain settings | PASS on data | `grain_differences`: 6 to 8 per pair. At eye level, Ridge and Flats read alike and the rail works read as houses (D2, D6). |
| Each side of town ends differently | PASS | West: river, mill and weir. North: wooded ridge, bypass, cemetery. East: fields. South: Tanner Hill, the branch bank, meadow, and the ruin, waterworks and salt shed. The east side is weak (D3). |
| Ten most travelled trips traced; walk times in range | PASS | `trips` in the plan; longest daily trips are under 4 minutes; mill gates to the last streetlight is about 7.4 minutes. |
| Important pairs have a public and a back route | PARTIAL | The alleys exist and reach. But none of the six `back_doors` is built, so every core back route (Lamplight to Kessler's, to the Wash-O-Mat, to the library; Tyler's back stair) starts at a front door on Mill Street (D1). |
| Every privacy rung in every district | PASS | `privacy_ladder` names a real street, alley, area or link on all 16 rungs. |
| Trees and ground surfaces as layers | PASS | 10,581 trees by kind; 50 ground pieces by material; wear by lot upkeep. |
| Before and after at one scale, plus a one-block close-up | PASS (pilot) | `pilot/before` and `pilot/after` at one scale with `00_plan_from_above`. No town-wide before and after was supplied. |
| `plan_town.py` runs clean | PASS, with a defect | It exits 0 with "no problems". But it does **not** reproduce the committed `Docs/Town/harlan_mills.json`: it writes stop_depot, stop_school, stop_pell and stop_park at the old wrong positions and sides, puts mill_gate 1.2 m off, and makes `rail_yard.walkable = false`. The committed plan was hand-edited in 5eab4c8 (D8). `build_lots.py` on the committed plan reproduces the lots file byte for byte. |
| Every `keep_anchors` name unmoved | PASS | `build23_checks.txt`: none moved more than 0.1 m from dab175d. Confirmed against `git show dab175d:…/verify.txt`. |
| Built stretch of Mill Street unmoved | PASS | Diner, laundromat, library, hardware, bench, shelter, S&L and Annex coordinates are identical to dab175d. |
| Named places keep their street, side and order | PASS | For example, Ridge Avenue west to east is still church, rectory, Ishida, Harlan, Darrow. The church moved 45 m west but stayed on Ridge's north side and first in order. |
| Bus stops unmoved | FAIL (minor) | bus_stop, bus, stop_park, stop_school and stop_pell match dab175d. stop_depot moved 5.2 m along Depot Road, from (-209.8, -17.6) to (-210.4, -12.4). |
| Walk times between named places within 15 percent | FAIL | cemetery +22%, cemetery_memorial +18%, exit_corbin_road +23%, end_tower_lane -16%, and Dale's five anchors -16 to -17%. Dale's to the Lamplight is daily trip 9 in needs.md, so the claim that every scheduled trip is within 15% does not hold for it. Shorter is the harmless direction, but the check is two-sided. |
| Simulation tests pass | PASS | SimCli 422 of 422 at 9b2363b. |
| No console errors | PASS | Only Unity licensing token lines; no "Town:" lines. |
| Mill Street lot widths agreed with the shop-front thread | UNVERIFIED | Nothing in the evidence records the agreement. |

Gate 1 has two small failures: the walk times and the stop_depot move. Each is explicable, and neither alone would stop the job. They feed the verdict together with gate 2.

## GATE 2: rubric (town-map, part 9)

| Dimension | Score | Why |
| --- | --- | --- |
| **Has a reason** | 4 | Every street, block, alley and lot carries a layer, and the bends I pointed at have real causes: Mill Street's 8° bend at the crossing (L2), West Furnace's 20° swing (L3), the 8 m jog at Pell (L5), Ridge on the contour (L4). The south-east emptiness is the 1997 and 2001 shutdowns. Short of 5 because things on the ground contradict their reasons: auto body, welding and monument shops built as two-storey sided houses (D2), dead trailers that read as floating decks (D7), and "scrub fields and pylons" on Corbin Road that are a ploughed plane (D3). |
| **True to the pegs** | 3 | It is a plausible town. Laid over peg 01 or 04, the core of alleyed blocks with garages on the backs would sit fine. The rest would stand out: a five-by-five square grid, a ruler-straight east boundary against flat fields, and woods drawn as uniform leafy polygon umbrellas, whereas pegs 01 and 09 show bare November hardwood. Peg 07's stack standing over an ordinary street is never shown from a street. |
| **Learnable** | 4 | A river on the west with the mill. Mill Street as the one spine. Garrow, Court and Pell straight down into the Flats. The ridge with the park and church on the north, fields east, Tanner Hill south. I could give directions without the map. Not 5: at eye level the fog swallows the landmarks that should orient you on the main spine (D4), and Garrow, Court and Pell in the Flats look the same (`town_flats_w1`, `town_flats_e1`, `town_east_2`). |
| **Filled** | 4 | Every block is divided wholly into lots, with yards carrying wash lines, garages, woodpiles, cars and hutches by household. The alleys have garages, gates and junk. Only margin slivers are unowned. Not 5: the empty south-east lots read as rows of identical cone shrubs (`town_east_3`), the schoolyard is a 50 m asphalt sheet before a blank box (`town_flats_w2_over_the_fence`), and lot_033 is a grid of twelve identical "trailers" (`town_loose_mill_west`). |
| **Distinct districts** | 3 | The Core is plainly brick shops (`town_core_nw`), and the rail edge has the bus garage and Dale's roll-up doors (`outer_depot_road_south`). But the rail works use the house builder (D2), so Depot Road south reads as a residential street (`town_rail_2`). Linden and the Ridge (`town_core_n2e`, `town_orchard_hill`) use the same house kit, setback and sidewalk as the Flats (`town_flats_w1`). Iron fences on the Ridge (`town_laurel_top`, `town_loose_tower_lane`) are the main tell. Every district has the same 2.5 m concrete sidewalk. |
| **Edges** | 3 | Each side does end differently on paper and from the air. But the east, the side Corbin Road leaves by, is a flat ploughed texture to the horizon, with no hedge, fence, pylon or farm track at eye level (`outer_east_fields`, `town_loose_orchard`, `town_loose_lowell`, `town_air_from_south_east`). That is the "town that stops at a line on flat ground" the pegs warn against. The south is better: board fences in front of a hill in the fog (`town_rail_3`, `town_loose_furnace`). |
| **Shows its losses** | 4 | Loss clusters where the layers say: the south-east of the Flats (pink in my top-down), Mill Street's paved gaps, the rail-side closures. Each lot names its event and year, and the evidence is placed: graded pads with steps (`town_east_1`), boarded windows (`town_core_n2w`). Not 5, because the evidence often fails to read: the dead trailers look like decks, and the empty lots look alike (rows of cone weeds). |
| **Works at eye level** | 3 | The streets are believable. The outer views close well: church, chimney, waterworks, salt shed. The alleys are the best of it: fences, gates and slopes that hide and reveal (`alley_kessler_closed_end`, `alley_depot_north`, `alley_flats_e1`). Against that, both Mill Street views end in grey. The bypass is a thin flat beam with no pier in frame (`outer_under_overpass`). The school shows a blank wall (`town_flats_w2`). Floating planks lie on the ballast at the crossing (`town_rail_1`). The sidewalks are one perfect slab grid in every district. |
| **Serves the game** | 4 | Twenty-one alleys. Nine closed ends with gates the neighbours use. Back places (the back lot, under the bypass, the overlook, the coal yard) that exist and can be reached. Two-route trips traced in the data. Short of 5, and at risk: without the six back doors, the Lamplight, Wash-O-Mat, library and Garrow flats back routes all begin in full view on Mill Street. That is the town's main avoid-each-other mechanic (D1). |

**Average: 32 / 9 = 3.56.** Nothing is below 3, and has a reason, filled and serves the game are each 4. The average is below 4, so this fails the pass line.

### The three questions

1. **"Point at any bend, gap or block. Why is it like that?"** Each one I pointed at has a cause, not "to look less regular":
   - **West Furnace Street's 20° swing:** coal trucks had to meet Depot Road at its own angle (L3).
   - **The 8 m jog where Tanner and Ash cross Pell:** the 1926 addition was staked from a different survey stake (L5).
   - **Mill Street's bend at the crossing:** two surveys met there (L2).
   - **Ridge Avenue and Laurel bending:** they follow the contour (L4).
   - **The empty south-east of the Flats:** the cheapest, newest houses went first, in the 1997 and 2001 shutdowns and the 2003 blight grant (L7).
   - **The blank 64 m wall on Garrow's west side:** the Voss coal shed (L2).

   The weakness is the opposite of arbitrariness. The company grid is almost too reasoned: one surveyor and one summer explain why six streets are ruler-straight for 500 to 600 m. That is a defensible break of the range, but it is also why the town reads neat (see the pilot question).
2. **"Close the map. Draw the town."** Yes. I can draw it:
   - the river on the west edge, with the mill and stack on it at the west end of Mill Street;
   - Depot Road and the tracks curving beside the river, with the bypass crossing their north end;
   - Mill Street east-west through the middle, becoming Corbin Road;
   - Garrow, Court and Pell running north-south across it;
   - Tanner, Ash and Furnace stepping down south to Tanner Hill and the branch embankment, jogging at Pell;
   - Lowell as the east edge, with fields beyond;
   - north of Mill Street, Spring and Linden, the park, then Ridge Avenue arcing along the top with the church and cemetery on the west and the water tower and overlook on the east.
3. **"Pick two locals who know each other. Where could they meet, and where could one avoid the other?"** Tyler and Elena.
   - **Tyler** lives at the Garrow Street flats at the corner of Garrow and Mill (-86, 6.5) and works the fryer at the Lamplight, 44 m east on Mill Street's north side.
   - **Elena** lives at the Pell Street flats (84, -6.5) and walks about 40 m west on the south side to the library (44, -6.5).
   - **Where they meet:** on Mill Street. Most likely at the bench and shelter outside the library (bench at 57, shelter at 16.6), which Tyler passes after 14:00 and Elena uses at 07:45 and at lunch.
   - **How Tyler avoids her:** from the Lamplight he can leave Mill Street for Lamplight Alley (z 37.5) behind the north side and run east along it and Kessler Alley. Kessler's east end is fenced, with a gate.
   - **How Elena avoids him:** she can go behind the south side by Library Lane (x 53, running south) or Annex Alley (z -37).
   - **The catch:** with no back doors, Tyler must first step out of the Lamplight's front door onto Mill Street, in view of the bench, before he can reach the alley. The answer exists, but the game currently loses its first and best moment.

## COMPARED WITH GOLD (the pilot block, `pilot/after`)

- **Housing blocks:** equal. The yards and alleys shot here are as dense, as specific and as irregular as the pilot's Water Alley block (`pilot/after/00_plan_from_above`): one owner per lot, things where their owner would put them.
- **The town's outer ring and rail side:** worse. The pilot never had to show a field, a wood, a works or an overpass. Here those are the weakest views (fields, polygon woods, house-shaped workshops, the beam overpass).
- **Mill Street:** equal to the pilot's `12_backs_of_mill_street` from behind. From the street the view ends in fog.

## Pilot question: would Jov reject this for being flat, boxy, too straight and too neat?

**Partly yes, and on the parts a player sees first.**

- **Flat:** the east fields, Corbin Road out of town and the schoolyard are flat textured planes running to the fog (`outer_east_fields`, `town_loose_orchard`, `town_flats_w2_over_the_fence`). The dead trailers are flat brown slabs on the ground (`town_loose_mill_west`, `town_rail_1`).
- **Boxy:**
  - The rail-side works are boxes with house roofs (`town_loose_depot`).
  - The school's back is a blank pink box.
  - The rail-side stock is coloured boxes.
  - The south edge has long box fences with dead-straight tops 60 m long (`town_rail_3`, `town_loose_furnace`).
- **Too straight:** in the hill streets the ground slopes, and Ridge and Laurel curve. But every company-grid street is a ruler line between two identical kerbs and an identical 2.5 m slab sidewalk (all `town_*` street shots), and the plan admits six streets run straight for 200 to 600 m. From the air (`town_air_from_south_east`) the east boundary is one straight kerb against a field.
- **Too neat:** the sidewalks have no heave, gaps, grass or missing slabs at district scale (the wear decals are small). The empty lots carry evenly placed cone shrubs. The woods are evenly spaced, identical umbrella trees with leaves (`town_loose_ridge`, `town_air_from_north`).

What would *not* be rejected: the yards, the alleys, the gates and closed ends, the slope in `town_depot_north` and `alley_depot_north`, the porches and fences in `town_pilot`, and the landmark-closed outer views. The rejectable surface is the ground plane between buildings (sidewalks and fields) and the non-house structures.

## DEFECTS

Each defect has a location and a fix.

1. **D1. No back doors, so the core back routes start on Mill Street.**
   - **Where:** plan `back_doors`: diner (-42, 0 to 37.5), laundromat (-14), flats_tyler (-86), hardware, library staff door, Annex. None is in the layout or the navmesh. Per pilot.txt, Lamplight Alley is 119 m from the diner door; through the kitchen door it would be about 38 m.
   - **Fix:** write each back door into the layout through `plan_to_layout.py` as a door with an anchor. Cut the opening in BuildingBuilder (the architecture thread's file, so hand it the list) and add a NavMeshLink. Then have verify measure the needs.md back ways (Lamplight to Kessler's 159 m, to the Wash-O-Mat 103 m, to the library 209 m) within 15%. Do not call the map done for gameplay until these exist.
2. **D2. Rail-side workshops are built as houses.**
   - **Where:** lot_002 D and R Auto Body (-214, 144), 25 × 22 m, two storeys, green siding, which is the green "house" in `town_loose_depot`. Also:
     - lot_011 Lesko's Welding (-221, 39)
     - lot_037 the pallet maker (-227, -49)
     - lot_041 Kovach Monument Works (-244, -160)
     - lot_042 County Line Tire (-249, -194)
     - lot_043 the old ice plant (-257, -219)
     - lot_216 (-165, -309)
     - lot_218 Moyer's Body and Frame (-221, -289)
     - lot_244 Corbin Towing (-238, -218)
     - lot_253 A-1 Septic (-205, -32)

     All have `kind: shed`, `style: house`, residential siding colours and two storeys. This is why `town_rail_2` on Depot Road reads as the Flats.
   - **Fix:** give `kind: shed` buildings a works style in `build_lots.py`:
     - one storey, 5 to 7 m to the eaves, low-pitch or shed roof;
     - corrugated or block walls, one roll-up door on the lane, a man-door and a painted business sign;
     - house-coloured siding only on the office lean-to, if anything.
3. **D3. The east edge is a flat ploughed plane.**
   - **Where:** east_fields (282..460, -399..12) and either side of Corbin Road (`town_loose_orchard`, `outer_east_fields`, `town_loose_lowell`, `outer_lowell_north`, `town_air_from_south_east`). The plan's edge text promises "scrub fields and a line of pylons" on Corbin Road and the 1926 field hedge on Lowell. Neither shows.
   - **Fix:**
     - Turn most of the November ploughland to stubble or rough hay (`hay_field`), with mown and unmown strips.
     - Plant the old hedge and fence posts along Lowell's east verge and along field lines.
     - Run a pylon line diagonally across the fields; it is the car-age layer and closes the eastern view.
     - Add a farm track and Kraus's barn and sheds where the plan has them.
     - Let the terrain's "gentle farm ridge" show within 200 m of Lowell, so the view up Corbin Road ends on a rise, not fog.
4. **D4. Mill Street, the spine, ends in fog both ways.**
   - **Where:** `town_core_nw` (looking east from -52, 0) and `town_core_ne` (looking east from 49). The plan's closing landmarks are the mill stack, 330 m west of the Lamplight, and Kraus's barn, 256 m east of the shelter. At the shot's fog density nothing reads past about 200 m, and no shot looks west at the stack.
   - **Fix:**
     - Reduce fog density along Mill Street, or give the stack and the barn a lower fog factor (a fog-exempt silhouette material at about 50% fog), so both read as dark shapes at 300 to 430 m.
     - Alternatively, close Mill Street east with something nearer: the hill where Corbin Road rises past Lowell, or a lit sign.
     - Add a fixed camera looking west from the Lamplight door at the stack to the shot list, and require it to show.
5. **D5. The schoolyard and school read as a blank box on bare asphalt.**
   - **Where:** schoolyard (-78..-26, -322..-262), seen from Furnace Street in `town_flats_w2` and `town_flats_w2_over_the_fence`. The school's south elevation has no window or door.
   - **Fix:**
     - Give the school's rear wall a row of classroom windows, a fire door, a stair and downpipes.
     - Break the asphalt: a painted four-square and hopscotch, a bike rack, two staff cars by the building, a storage shed, puddles and frost-heave cracks, weeds along the fence line.
     - Add a cluster of trees or a bank at one corner.
6. **D6. The Ridge and Linden read like the Flats.**
   - **Where:** `town_core_n2e` (Linden at 55, 165) beside `town_flats_w1` (Garrow at -99, -175): the same house kit, setback and sidewalk. The plan's Ridge grain is three-storey houses, 6 to 10 m setbacks, planted maples and oaks, and stone walls. There are only 129 street trees in the whole town.
   - **Fix:** in `build_lots.py`, for `grain: ridge`:
     - plant street maples and oaks at 9 to 15 m with gaps on Linden, Ridge, Laurel and Alder;
     - push houses back to the plan's 6 to 10 m;
     - give the sidewalk a grass verge between kerb and walk;
     - use the stone wall and iron fence kinds on most fronts.
     - Conversely, narrow the Flats sidewalk and break it (see D9).
7. **D7. Dead trailers read as floating wooden decks.**
   - **Where:**
     - lot_033 "nobody the borough can find" at Garrow west of Mill (-150..-108, 0..60): twelve trailers in a grid (`town_loose_mill_west`, left).
     - Beside the ballast at the Mill Street crossing (`town_rail_1`, centre: a slab with one landing leg).
     - The bypass verge (`outer_under_overpass`, right).
     - The apron on Depot Road (`town_loose_depot`).
   - **Fix:** use a real flatbed or box-trailer model: frame rails, axles and tyres (some flat), landing gear, rust, a box body on some. Put no more than three or four on one lot, at uneven angles, with weeds through them. Twelve in a row reads as a placement pattern.
8. **D8. The committed plan is not what `plan_town.py` writes.**
   - **Where:** commit 5eab4c8 hand-edited `Docs/Town/harlan_mills.json` (four bus stops' position and side, mill_gate, `rail_yard.walkable`) without changing `plan_town.py`. Rerunning the generator silently moves the stops back to the positions both earlier reviews failed.
   - **Fix:** move those fixes into `plan_town.py` (the stop positions, sides and `walkable`), regenerate, and add a test that `plan_town.py`'s output equals the committed plan. Also put stop_depot back at (-209.8, -17.6), 5.2 m from where it is now.
9. **D9. One sidewalk everywhere.**
   - **Where:** every street shot: the same 2.5 m concrete slab grid, a straight kerb and small wear decals, on Mill Street, in the Flats, on the Ridge and on Depot Road.
   - **Fix:** tie the walk to grain and upkeep:
     - Core: newer concrete with tree pits.
     - Flats: heaved and tilted slabs (a few raised 2 to 4 cm, some missing and filled with asphalt or dirt) and grass in the joints.
     - East of Pell: broken walk, and in places no walk, just a worn path.
     - Ridge: walk behind a grass verge.
     - Depot Road: asphalt apron or cinder edge, no slabs.

     Let the kerb line itself wander a few centimetres and drop at driveways.
10. **D10. The woods are leafy polygon umbrellas in November.**
    - **Where:** north_woods and the ridge woods (`town_loose_ridge`, `town_air_from_north`), the woods behind Lowell (`town_loose_lowell`), and the background of `outer_court_south` and `outer_pell_south`.
    - **Fix:**
      - Use the town's own bare-branch deciduous trees in the woods, with conifers (hemlock, spruce) mixed in at 20 to 30% on the north slopes, and scrub and saplings at the wood edge.
      - Vary spacing in clumps and clearings.
      - Use cards or impostors past 150 m.
      - Keep the umbrella canopy only for evergreens, or not at all.
11. **D11. The bypass is a thin beam.**
    - **Where:** `outer_under_overpass` (Depot Road at z 173 to 230) and `town_air_from_south_west` (left).
    - **Fix:**
      - Deepen the deck to 1.5 to 2 m with a parapet and guard rail.
      - Put a pier pair in the view, either side of Depot Road and the tracks, with water stains and graffiti.
      - Make the abutment a concrete wall rather than a gravel wedge.
      - Add the litter and sleeping spot that needs.md gives Wes here.
12. **D12. Long dead-straight box fences on the south edge.**
    - **Where:** Pruitt Salvage and the yards at the south end of Depot Road and Furnace Street (`town_rail_3`, `town_loose_furnace`): 50 to 60 m of board fence with a perfectly level top, and nothing showing over it.
    - **Fix:** let the fence follow the ground and vary its height panel by panel, with sag, patches and one gap. Stack wrecks, a crane jib or a scrap pile high enough to show over it.
13. **D13. Cone weeds in rows on the empty lots.**
    - **Where:** east of Pell (`town_east_3`, left), the schoolyard fence (`town_flats_w2`), Alder (`town_orchard_hill`, right).
    - **Fix:** cluster wild growth along lot lines, foundations and fences with varied sizes, and use one more weed model. The middle stays rough grass with a worn diagonal path where people cut through.

## BEST THING

The **alleys with closed ends and gates**:
- `alley_kessler_closed_end`: a gate in a board fence with the house behind it, a shed, a brick yard wall.
- `alley_depot_north`: a sloping cinder lane with a hedge bank, chain-link and the bypass ramp below.

These are where the town is irregular for a reason, hides and reveals, and gives the player a choice of who sees them. Copy their logic to the street surfaces and the edges.

Runner-up: **each southern street closing on its own landmark**: the tannery chimney, the waterworks with its window facing up Court, the salt shed.

## VERDICT

**RETURN.**

- **Gate 1:** two small failures (walk times beyond 15% for the cemetery, the Corbin Road exit and Dale's; stop_depot 5.2 m off) and one process defect (D8).
- **Gate 2:** average 3.56, below the 4 needed. Nothing is below 3, and has a reason, filled and serves the game each scored 4.

The blocks and alleys are at the gold standard. To pass, fix:
- the ground plane between them: sidewalks (D9) and fields (D3);
- the non-house structures: works (D2), trailers (D7), school (D5), bypass (D11);
- Mill Street's view (D4);
- the back doors (D1), which the game's avoidance needs.

Most fixes are in `build_lots.py` and the area builders, not in the plan.

## Previous rounds

Read only after the scores above were written. The scores were not changed. Status of the defects raised by street-pass-A and street-pass-B, judged from the 9b2363b evidence:

**Fixed**
- **A1 (46 plan lots never built):** all 427 lots are now in the lots file, and the Ridge north side and the rail strip are built (`town_air_from_north`, my top-down).
- **A2 / B2 (every landmark built as a water tower):** the waterworks is a brick pump house (`outer_court_south`), the salt shed has its pile (`outer_pell_south`), the substation is a gantry and transformer yard (`outer_substation`).
- **A3 (tannery ruin not built):** built, closing Garrow south (`outer_garrow_south`).
- **A5 (Tanner Hill and the embankment missing):** hills are now in the terrain round the town (`town_rail_3`, the air views).
- **A12 / B8 (church reads as an office block):** St. Brigid's is now a gabled front with a spire and lancet windows (`outer_ridge_church`).
- **B3, B4 (unclaimed ground by Depot Road and south of Coal and Lumber):** my coverage check finds only margin slivers.
- **B10 (rail shots stood on Garrow):** the rail cameras are now on Depot Road and the crossing.
- **B13 (evidence from older commits):** every shot and log is from 9b2363b.

**Partly fixed**
- **A4 / B1 (woods and fields not built):** the woods are planted (6,305 trees), but as leafy polygon umbrellas (my D10). The fields are still bare ploughed planes (my D3).
- **A7 / B5 (bus stops moved):** four stops are back, but stop_depot is 5.2 m off. The fix was hand-edited into the plan, and `plan_town.py` would undo it (my D8).
- **A11 / B9 (bypass ground and overpass structure):** an embankment slope now stands under the bypass, but the deck is still a thin beam with no pier in frame (my D11).
- **B7 (core alleys are ruler lines):** nine alley ends are now closed with gates. Lamplight Alley is still one ruler line into fog (`alley_core_nw`).
- **B11 (bare hill lawns):** I did not re-measure the named lots. The open Alder lot in `town_orchard_hill` remains, though it is an empty lot.

**Still present**
- **A6 (back doors missing):** my D1. Handed to the architecture thread and not built.
- **A8 / B6 (walk times over 15 percent):** unchanged numbers, now recorded as accepted by the maker. Dale's to the Lamplight, a scheduled daily trip, is among them.
- **A9 (south-east and east rim is a hard line):** my D3.
- **A10 (evenly spaced cone weeds):** my D13.
- **A13 (gravel inside doorways):** still in `door_dales_garage_door`. The bar (`door_bar_door`) is fixed.
- **A14 (rail-side stock is plain boxes):** still red and grey boxes on the right of `alley_rail_3`.
- **A15 (alley_rail_1 shot through a fence, wires ending in mid-air):** unchanged. The shot is still taken through chain-link and wires still end in the air on the right.
- **B12 (sidewalks uniform across districts):** my D9.
