# Town shortfall, round 3: evaluator U

```
JOB: town map / Harlan Mills, built town, shortfall pass round 3 (branch claude/project-thread-n9mpf2, HEAD 7dbb3d9)
EVIDENCE: Docs/TownMap/town-shortfall/ : all 91 stills, each opened in full (3 air, 34 street, 19 alley,
          19 outer, 16 close and works), town.txt, verify.txt, simcli.txt, warnings.txt. Game hour 16:30,
          a weekday in November, cameras as listed in town.txt.
          Data: Docs/Town/harlan_mills.json, Assets/StreamingAssets/Data/town/harlan_mills_lots.json (queried),
          Docs/Town/walk_times.txt, Docs/Town/review/skeleton.png, Docs/Town/harlan_mills_map.png.
          Pegs: Docs/TownMap/pegs/ (board, 01, 04 opened; 06 to 10 from the board).
          Notes: layers.md, needs.md, reading.md, street-pass.md. Commits 0e75b97..7dbb3d9 (17).
VERDICT: pass, narrowly (average 4.11). One point is flagged for the lead under "Verdict".
```

**How this was judged.** From stills and data only. I could not run Unity, so I did not take my own shots
(EVALUATION.md principle 5 is not met: these are the maker's fixed cameras) and nothing was seen in motion.
Where a thing is in the data but in no still, I have not given credit for it at eye level, and I say so.
Fog is the game's art target. I judged whether things read at the distance a player on foot meets them, and
marked nothing down for distant things being soft. All scores below were fixed before I opened any earlier
evaluation; the "Previous round" section was added afterwards and changed no score.

## Gate 1. Hard checks (town-map.md part 8)

| # | Check | Result | Evidence |
| --- | --- | --- | --- |
| 1 | `needs.md`, `reading.md` (measured, towns named), `layers.md` exist | pass | All three present; reading names Johnsonburg, Tyrone, Westernport and gives numbers |
| 2 | Skeleton can be redrawn from memory | pass | `review/skeleton.png`; redrawn in words under question 2 |
| 3 | Every bend, jog, dead end and gap tagged with its layer | pass | 23 of 23 streets, 21 of 21 alleys, 427 of 427 lots, 21 of 21 blocks carry a layer; every street has a `why`; 65 of 65 empty lots carry an event, a year and evidence. Note: 48 of 72 `ground` entries have no `why` |
| 4 | Every square metre is a lot, a street or a named open space | pass | `stats.unowned_m2` = 0 (the plan's own count, not recomputed) |
| 5 | No bare ground over 10 m across outside named open spaces | pass on a reading | 0 lived-in lots open by more than 10 m. 28 empty lots and 12 working yards are (worst 25.1 m at 203, -270), each with an `open_ground` note. An empty lot is not a named open space, so this passes only because Step 8 asks for the emptiness and because, as built, those lots are under dead grass, goldenrod and trees, not bare (`town_east_3`, `close_hipped_east_2`) |
| 6 | Each landmark closes a street view, sight line drawn | pass on the drawing | 11 of 11 `views` close. Stills confirm five: stack (`outer_mill_street_west`, `outer_mill_gate`), steeple (`outer_garrow_north_spire`, `town_depot_north`, `outer_ridge_church`), tannery chimney (`town_flats_w1`, `outer_garrow_south`), waterworks (`outer_court_south`, `town_flats_e2`), salt shed (`outer_pell_south`). No still shows the water tower closing Pell or Alder, the war memorial closing Court, or the hay barn closing Mill Street east |
| 7 | Districts differ in at least four grain settings | pass | `grain_differences`: 6 to 8 for every pair |
| 8 | Each side ends differently | pass | West river and far bank, north ridge woods and bypass, east fields, south bottoms, branch bank and Tanner Hill; all four in stills |
| 9 | Ten trips traced; walk times in range | pass | `walk_times.txt`: longest 959 m (11.4 min), most daily trips under 4 min, "Problems: none" |
| 10 | Public and back route for the important pairs | pass | 11 of 12 traced trips have both; the bus trip has none by design |
| 11 | Every rung of the privacy ladder in every district | pass | `privacy_ladder`: 2 to 5 entries on every rung of all four districts |
| 12 | Trees and ground drawn as layers | pass | 9,996 trees each with a `why`; 72 ground entries |
| 13 | Before and after at one scale, one-block close-up | pass | `Docs/Town/review/before_after_map.png`, `before_after_pilot_block.png` |
| 14 | Project: plan runs clean, anchors and Mill Street unmoved, bus stops unmoved, walks within 15 percent, sim passes | pass | Verify `RESULT: PASS`, 217 anchors reachable, 6 back doors ok; walks -11 to +14 percent; SimCli 601 of 601; warnings none. I did not rerun `plan_town.py` |
| 15 | Mill Street lot widths agreed with the shop-front thread | pass | `pilot/mill-street-lots.md`, all rows "yes". I did not check that thread's files for edits |

Outside part 8, for the lead:

- **Two ranges are broken, the playbook allows one.** `layers.md` itself calls the long straight streets
  "the second range this plan breaks" (Garrow 605 m, Court 500 m) after the block length. At eye level both
  runs are closed at each end (`outer_garrow_north_spire`, `outer_garrow_south`), so I did not mark it down.
- **Repetition** (EVALUATION.md gate 1 example, same prop within sight of itself): fails in two places, see
  defect 7.
- **Triangles:** 13.0 million for the town. Not a town-map check; noted only.

Gate 1 passes. Gate 2 follows.

## Gate 2. Rubric (town-map.md part 9)

| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | **4** | Every street, alley, lot, tree and loss in the plan names its layer, and the stills show it (the chimney ending Garrow in `outer_garrow_south`, the bypass over Sexton's Lane in `alley_depot_north`); but this round's dressing added marks with no layer or against one: a concrete weir below the mill's own race intake (`outer_river_weir`), a day shift's cars at gates the plan says are chained (`outer_mill_forecourt`), a payphone and a newspaper box on nearly every street |
| True to the pegs | **4** | `outer_mill_street_west` is peg 07 and `town_core_nw` is peg 06; the alleys are peg 04 seen from the ground; the plan beside peg 01 has the same mill in the bend, yard, viaduct and walled pocket. It stands out a little by its near-square company blocks and by the clean, unbroken Flats sidewalks (`town_flats_e1`, `town_east_1`) |
| Learnable | **5** | A cross (Mill and Court), uphill is north and money, the stack is west, and each long street ends on its own thing at both ends; I could direct a stranger from the stills alone |
| Filled | **4** | Block middles are full and differently used in all 19 alley stills (wash lines, a camper, a pool, tyres, lumber, arbors); what holds it at 4 is the named open ground drawn as plain planes (`outer_pell_south`, `outer_tanner_hill`, `town_air_from_south_west`) and dead grass laid on a visible grid (`town_orchard_hill`, `town_east_3`) |
| Distinct districts | **4** | Core brick, company doubles, the thinned east Flats, sheds and ballast, Ridge iron fences and old green walks are each known in one glance, and the alleys differ by surface; mid-block Garrow, Court and the north Core side streets are still close cousins (`town_library_block` against `town_core_n2e`) |
| Edges | **4** | Four different, believable ends (`outer_far_bank`, `town_loose_ridge`, `town_loose_orchard`, `outer_court_south`); marked down for a strip that floats over the field east of Lowell (`outer_lowell_north`, `outer_east_fields`), a weir that reads as a car park, and the bare bottoms |
| Shows its losses | **3** | Where is plain (the emptied south-east in `town_air_from_south_east`, the tannery, FOR RENT on Mill Street); what and when are not: regrowth dated 3 to 17 years is drawn as thick-trunked old woodland (`alley_east_3`, `town_east_3`), the written evidence is not legible in any still that faces it (`town_orchard_hill`, `town_rexall_gap`), and the mill, the town's one great loss, is dressed as a working plant |
| Works at eye level | **4** | Views close (steeple, stack, chimney, waterworks, the yellow house ending Linden in `town_core_n2e`), slopes and fences reveal and hide (`close_car_slope`, `alley_depot_north`, `town_flats_w2_over_the_fence`); held at 4 by repeats and machine-made tells listed in defects 4, 7 and 8 |
| Serves the game | **5** | Eleven daily trips each have a street way and a back way with who sees you on every leg, six back doors are built and keyed, and yards advertise people (ALTERATIONS in `town_pilot`, FIREWOOD in `close_hipped_flats_e1`, NOTARY in `town_laurel_top`). Judged from data and stills, not in play |

**Sum 37, average 4.11.** Nothing below 3. Has a reason 4, filled 4, serves the game 5. The pass line is met.

### The three questions

**1. "Point at any bend, gap or block. Why is it like that?"**
Bends, gaps and blocks all answer with a cause. Depot Road bends because it followed the river before there was
a grid. Tanner and Ash jog 8 m at Pell because the 1926 addition was set out from a different stake. The gap in
Ridge Avenue's south side is the Voss house, burned 1987. West Furnace swings 20 degrees to meet a road that was
already there. None answers "to look less regular".
The same question put to three things added this round does not get a cause. The weir at z -48: the code says
it is there because "the river, the reason for the town, was in no picture". The cars on the forecourt: because
earlier evaluators called it bare asphalt. A payphone on Laurel Street: no answer. These are "to look less
empty", which is the same fault in other clothes. They are dressing, not bends, gaps or blocks, so the question
as written is passed; they are why "has a reason" is 4 and not 5.

**2. "Close the map. Draw the town."**
A cross. Mill Street runs east to west: west over the level crossing to the mill gate with the stack dead on its
line, east past Pell and Lowell to become Corbin Road and run out between fields. Court Street crosses it at
the bus shelter: north uphill to the war memorial and the park gate, south downhill to the waterworks. Garrow
is one block west (steeple at the top, tannery chimney at the bottom), Pell one block east (water tower at the
top, salt shed at the bottom). West of Garrow: Depot Road slanting with the river, the rail yard north of the
crossing under the bypass, the tracks, the mill, the river, the wooded far bank. North: Linden along the foot of
the park, Ridge Avenue curving along the shelf above it, woods. South: Tanner, Ash, Furnace, then the bottoms,
the old branch bank and Tanner Hill. East of Pell the streets jog and thin out to Lowell and Kraus's fields.
Drawn without the map open.

**3. "Pick two locals who know each other. Trace how each gets home."**
Tyler and Elena. Tyler's way home from the Lamplight is 44 m west along the north sidewalk to the Garrow Street
flats. Elena's from the library is 40 m east along the south sidewalk to the Pell Street flats. Their street
ways point apart, so they meet only where one enters the other's half: at the Wash-O-Mat (both use it; Elena
at 17:00), or at the shelter and the bench, which stand between the two doors (at 16:30 Tyler is at the shelter
27 m from the library door). To avoid her, Tyler takes the back stair, the back lot and Lamplight Alley to the
diner's kitchen door and is never on Mill Street (145 m against 72). To avoid the Lamplight's window, Elena
leaves by the staff door, the passage behind the Savings and Loan and Court Street, and is on Mill Street for
16 m. There is an answer.

### The pilot question

*"Jov has rejected rebuilt work for being flat, boxy, too straight and too neat. Would this be rejected for the
same reasons?"*
Not on Mill Street, on the hill or in any alley: those are the best stills here. Yes, in named places:
the bottoms as a mown lawn (`outer_pell_south`), the allotments as one brown rectangle (`outer_tanner_hill`),
the flood plain as a plane (`town_air_from_south_west`), the forecourt (`outer_mill_forecourt`), the weir
(`outer_river_weir`), the park's 100 m ruler hedge (`town_park_block`) and the unmarked Flats sidewalks
(`town_flats_e1`). About eight of 91 stills, all at the edges and open grounds.

## Compared with gold

No gold example exists for a whole built town; this run would make it. Against the pegs: equal in the Core and
the alleys, worse on the open ground south and west of the houses. Against the plan, which is the source of
truth: the streets, lots, alleys, landmarks and edges are built as drawn; the weir and the mill forecourt are
built against it.

## Defects, ranked by score gain

1. **The closed mill is dressed as a working one.** *Shows its losses +1, has a reason toward 5.*
   Where: the forecourt south of the gate, cars at x -316, z -118 to -53 (`outer_mill_forecourt`, twelve cars
   nose-in, a forklift, a time clock); the gate at -321, -16 with its barrier arm raised and a glazed guard hut
   (`outer_mill_gate`); `outer_substation`. The plan says "The chained gates of the paper mill" and "painted
   lines nearly gone, saplings through the asphalt, one light still on a timer"; `build_lots.py` says "the day
   shift's cars".
   Fix: draw the plan. Chain-link gates shut and chained across the gate square, the arm down or gone, the hut
   boarded. Clear the bays to two or three vehicles with a reason (a security pickup, a dumped car on its rims).
   Fill the asphalt with what nine years does: saplings through cracks in clumps, heaved slabs, faded bays, a
   fallen light mast, pallets gone grey. That fills the ground without contradicting layer 7.

2. **Regrowth is drawn as old woodland, and the evidence is lost in it.** *Shows its losses +1, filled toward 5.*
   Where: Pell and Furnace East, x 100 to 250, z -340 to -240 (`town_east_3`, `alley_east_3`, `alley_east_2`).
   The data has 413 stems there, almost all sumac, ailanthus and box elder tagged scrub or small with "7 years'
   growth" or "11 years' growth"; the stills show trunks half a metre through with heavy boughs, which says
   sixty years, not eleven. The Hollis lot on Alder Road (lot_460, lost 2006, `town_orchard_hill`) is a field of
   knee-high tufts on a visible grid after two summers, and its gateposts and carriage step are not in a still
   that faces its whole kerb. The Rexall gap (`town_rexall_gap`) shows a van between two walls; no hoarding,
   painted wall or ghost stair can be made out.
   Fix: give sumac, ailanthus and box elder their own thin multi-stem models, with height and stem width set by
   the years in `why` (3 years waist-high whips, 11 years 4 to 5 m at wrist to arm thickness, 17 years 8 m).
   Keep thick trunks for the few "one big tree left on the block". Break the grass grid: scatter tufts by noise,
   leave bare patches over the cellar fill, mow the kerb strip where the data says so. Put each lot's evidence
   within 3 m of the walk and taller than the grass. Add one close still per loss event to prove each reads.

3. **The weir is in the wrong place, of the wrong stuff, and reads as a car park.** *Has a reason to 5, edges
   toward 5.*
   Where: built at -417, -48 as "a straight concrete sill bank to bank" (`outer_river_weir`: a dark ramp with
   white diagonal stripes like parking bays). The plan's "Harlan's dam" is a low stone weir on the rock ledge at
   (-450, 83) to (-389, 77), above the mill, with the race's headgate above it at (-397, 118). The built one
   sits 125 m downstream, between the race's intake and its tailrace, where it could not feed the race.
   Fix: build it on the plan's line. Stone, on a ledge, crest not straight, the pond wide and black above, rock
   and broken white water below, the headgate and the dry race leaving above it. Take the still from the wood
   yard's river end or the pump house.

4. **Street furniture and alley cars are spread evenly.** *Has a reason to 5, eye level toward 5.*
   Where: 33 payphones on 18 of 23 streets and 38 newspaper boxes on 19, including Laurel, Orchard, Lowell and
   Furnace East. Seen: a payphone on Pell by Tanner (`town_east_1`) and at Garrow's south end
   (`outer_garrow_south`); newspaper boxes on Ridge Avenue (`town_laurel_top`, `town_loose_ridge`) and on upper
   Garrow (`town_depot_north`). And 17 of 21 alleys have one or two cars, standing in the middle of the lane in
   `alley_flats_w1`, `alley_flats_e1`, `alley_flats_e2`, `alley_east_1`, `alley_east_2`, `alley_rail_1`,
   `alley_rail_2`, `alley_rail_3`.
   Fix: payphones where 2008 still had them: the Millrace, the shelter, the Wash-O-Mat, Sunny's, the depot; four
   to six in all, one of them dead. Newspaper boxes on Mill Street and at the bus stops only. In alleys, pull
   cars onto garage aprons and into yards, leave about one alley in three with none, and keep the lane clear
   except where a household's fact puts something in it.

5. **The south and west open grounds are plain planes.** *Filled to 5, edges and eye level toward 5; it is also
   the Flats' hidden rung.*
   Where: the bottoms from Pell's end, x 100, z -350 (`outer_pell_south`: mown stripes, nothing on them); the
   Furnace Street gardens, x 24 to 92, z -378 to -343 (`outer_tanner_hill`: one brown rectangle; the plan has
   nine worked plots, a dozen gone wild, four sheds, bean poles, a standpipe, a scarecrow); the flood plain
   (`town_air_from_south_west`: a green plane with grey cones). `area_dress` is empty for `south_meadow`,
   `flood_plain`, `allotments` and `ball_field`.
   Fix: dress them from their own `contents` and `features`: rough tussock and goldenrod stalks, the worn paths
   down to the ditch, the dumped mattress, Tanner Run as a cut with alders; plot lines, sheds, poles and the
   scarecrow in the gardens; the backstop, the ash tip's birch and the children's tracks on the plain.

6. **A strip floats over the field east of Lowell.** *Edges to 5.*
   Where: from Lowell at about z -140 looking north, a ruler-straight tan slab with a dark underside crosses the
   field above the hedgerow (`outer_lowell_north`); looking east from the same spot a green band cuts the
   hedgerow trunks in two, their feet showing below it (`outer_east_fields`). The likely source is the
   `east_fields` `cover_tris` verge, drawn as triangles up to 337 m long that cannot follow the ground.
   Fix: cut that cover to 4 m edges and drape it on the terrain, as the streets already are.

7. **The same vehicles and the same trailer, within sight of themselves.** *Eye level toward 5.*
   Where: the yellow pickup with loud red rust blotches is in `town_core_n2e`, `town_library_block`,
   `town_depot_north`, `town_rail_2`, `town_schoolyard_court`, `alley_orchard_hill`, and two stand side by side
   in `outer_mill_forecourt`. The red van is in `alley_flats_w1`, `alley_rail_2`, `outer_mill_gate`,
   `outer_ridge_from_core`, `outer_ridge_church`, `town_loose_tower_lane`. Lot_033 on Garrow north of Mill has
   twelve identical white box trailers in a neat rank (`town_loose_mill_west`); the lot is "nobody the borough
   can find", so it reads as a running rental yard, not an abandoned one.
   Fix: quieten the rust paint to edges and sills and cap it at a few trucks; do not let one model and paint
   repeat inside 60 m; cut the trailers to three or four, mixed, askew, one on a flat tyre.

8. **Smaller things, each located.**
   - A pickup stands across the front walk and in front of the door at -94.9, 201.2, lot_090 on Garrow
     (`close_car_terrace`). Move it to the side yard or the kerb.
   - At the head of Slag Alley the tree by the corner house appears to pass through its eave
     (`alley_flats_e1`); the same on Linden at a porch roof (`town_core_n2w`). Keep trunks a crown's radius off
     walls.
   - Cracks are drawn as zigzag scribbles (`alley_core_nw`, `alley_core_ne`, `alley_pilot`,
     `alley_orchard_low`). Use long wandering cracks with short branches.
   - Hedges are flat-sided slabs: 100 m dead straight along Linden by the park (`town_park_block`), 2.5 m tall
     on Sexton's Lane (`alley_depot_north`). Break the line, vary height, leave gaps.
   - Gravel uses a cobble picture with stones a hand or more across (`town_rail_1`, `town_core_ne`,
     `alley_kessler_closed_end`). Halve the scale for ballast and gravel.
   - Sleepers appear about three times too far apart (`town_rail_1`).
   - Orange flat patches at fence feet read as placeholders (`alley_flats_w1`, `town_schoolyard_court`).
   - Canopy cards show straight edges against the sky at about 40 m (`town_loose_ridge`, top left).
   - Flats sidewalks are unmarked for whole blocks (`town_flats_e1`, `town_east_1`) though `street-pass.md`
     says slabs are heaved and stained by the upkeep of the lot in front.
   - 48 of 72 `ground` entries have no `why`.

9. **Evidence missing, so not credited.** No still shows: the water tower closing Pell or Alder, the war
   memorial closing Court from below, the overlook's view, the view from the church steps, the couch under the
   bypass, the footbridge, the hole in the mill fence, Tyler's back lot with the Corolla, the park's bandstand.
   Fix: add these nine fixed cameras.

## Best thing

The alleys. Nineteen stills and no two alike: patched asphalt and fire escapes behind Mill Street, grass down
the middle of Cherry and Plum, cinder and leaning boards in the Flats, a carriage lane between iron fences on
the Ridge, and Sexton's Lane with the bypass hanging over it. Each surface, fence and thing has a household
behind it in the data, and the trips use them. This is the part to copy for everything else: the bottoms, the
forecourt and the emptied lots should be made the way the alleys were, from who is there and what happened,
not from a need to fill a frame.

## Verdict

**Pass, narrowly.** Gate 1 passes. Gate 2: 4.11, nothing below 3, the three required rows at 4, 4 and 5.

The margin: one point lost on "has a reason" would return it. I held it at 4 because the plan's own marks all
trace to a layer and the faults are in this round's dressing. **For the lead:** defects 1 and 3 are not polish.
Each puts something on the ground that contradicts `layers.md` (layer 7 and layer 1), in the two places the
town's story turns on, and each was added to answer an evaluator rather than a layer. I recommend both are
fixed before this town is treated as the gold example, pass or not.

## Previous round

Added after every score above was written. I was able to read `shortfall-S.md` (3.78, return) and
`shortfall-T.md` (3.44, return), both on HEAD 9dd2d0f. No score was changed. I did not look for or read
`shortfall-V.md`.

### Scores side by side

| Dimension | S | T | U |
| --- | --- | --- | --- |
| Has a reason | 4 | 4 | 4 |
| True to the pegs | 3 | 3 | 4 |
| Learnable | 4 | 4 | 5 |
| Filled | 4 | 3 | 4 |
| Distinct districts | 4 | 4 | 4 |
| Edges | 3 | 3 | 4 |
| Shows its losses | 4 | 3 | 3 |
| Works at eye level | 4 | 3 | 4 |
| Serves the game | 4 | 4 | 5 |
| Average | 3.78 | 3.44 | 4.11 |

Pegs, edges, filled and eye level rose because of things that changed on the ground (below). **Learnable and
serves the game rose from 4 to 5 on evidence that is largely the same as in round 2.** Both S and T wrote "I
could give a stranger directions", which is the rubric's wording for 5, and scored 4; I scored what the
wording says. The lead should know the pass rests on that: with those two rows at 4 my sum is 35 and the
average 3.89, which is a return. I stand by the scores, and I am saying where they are thinnest.

### Fixed since S and T

- **Vehicles float or do not read** (S 5, T 4). The school bus is on its tyres on the gravel under the piers
  (`close_school_bus`). The backhoe's arm is folded and its bucket sits on the pad (`close_backhoe`). The
  wrecker has an A-frame boom that reads (`close_tow_truck`). The car on blocks has no wheels and grey blocks
  (`close_car_on_blocks`). Verify now measures tyre contact: widest gap 4.7 cm.
- **Alleys share one template** (S 3, T 3). Fixed. Cinder in the Flats, ash on Cinder Lane, oiled gravel east
  of Pell, broken asphalt ribbons on the hill, a carriage lane on the Ridge (`alley_flats_w1`, `alley_rail_3`,
  `alley_east_2`, `alley_orchard_hill`, `alley_laurel_top`). Poles stand to one side in most.
- **East and south edges end alike; Tanner Hill never shown** (S 1, T 6). Fixed in the main. Lowell has a
  verge, a ditch, a hedgerow and a farm lane (`town_loose_lowell`, `outer_east_fields`). Tanner Hill's woods
  stand behind the waterworks and the tannery (`outer_court_south`, `outer_garrow_south`). The branch bank
  with its poles crosses the end of Pell (`outer_pell_south`). `outer_tanner_hill` is retaken clear.
- **Hills do not wall the town** (S 2, T 8). The far bank, the ridge and Tanner Hill are planted solid and
  read as dark walls in fog (`outer_far_bank`, `town_loose_ridge`, `outer_tanner_hill`).
- **The mill bank is not a place** (T 5). Riprap, a worn path and a slab to sit on are in the data
  (`area_dress` for `riverbank`); the riprap shows at the left of `outer_river_weir`.
- **Shrubs as cubes on stick legs** (T 7). Hedges now reach the ground as lumped bushes, some dead brown
  (`close_hipped_east_2`, `outer_lowell_north`).
- **Shots that miss their subject** (S 6, T 10). `town_loose_lowell`, `close_box_truck` and
  `outer_tanner_hill` now show their subjects. `works_town_00_lot_002` is still a fence across the frame.
- **Turf on emptied lots** (T 1, part). The lawn is replaced by dead grass and goldenrod, and the data now
  varies the evidence by event (59 kinds of thing on 65 lots; no shared kit).
- **Repeated blue sedan** (T 9). Not seen twice in one frame this round.

### Still there

- **The emptied east blocks do not read as lost houses** (T 1, and by T's account Q, R, O and P before; S
  scored this row 4 and did not raise it). The form has changed: it is no longer a park on turf, it is an old wood on a hay
  meadow, and the evidence is still not legible from the walk (`town_east_3`, `alley_east_3`). My defect 2.
- **Mill Street's own losses** (S 4). A new camera exists (`town_rexall_gap`) but shows a van in a gap, not
  the painted wall or the ghost stair.
- **The pickup across the front walk** at -94.9, 201.2 (S 5, T 4) (`close_car_terrace`), although 8049e7d
  says cars were kept off walks.
- **Bare gravel yards** (T 2): the salvage yard's forecourt (`town_rail_3`), the bus yard (`town_loose_depot`),
  Voss's ground on Depot Road (`outer_depot_road_south`).
- **The plain south-west of the mill** (S 2). Settling ponds and a chip pad were added close to the mill, but
  from `town_air_from_south_west` the flood plain is still a plane.
- **The overpass deck as a thin plank** (T, from Q 10) in `outer_under_overpass`.

### New this round

- **The forecourt is full of a day shift's cars at a closed mill** (my defect 1). This came from an
  evaluator's own fix: T's defect 2 asked for "the day shift's cars nose-in along the mill wall (it is 16:30,
  so the shift is on)". The mill has been shut for nine years. S's fix for the same ground ("a closed mill's
  forecourt should show that half of it has not been driven on in years") was the right one.
- **The weir is built below the mill as a concrete sill** (my defect 3). Also from evaluators' fixes: S asked
  for "a stepped concrete sill", T for "a concrete sill" brought "into the near half of the frame". Neither
  checked `lines.weir` in the plan, which has a stone dam on the ledge above the mill.
- **A car or two in 17 of 21 alleys, mostly mid-lane** (my defect 4). Came with the alley fix.
- **A strip floating over the field east of Lowell** (my defect 6). Came with the Lowell edge fix.
- **Dead grass on a visible grid** (`town_orchard_hill`, `town_east_3`). Came with the turf fix.
- **The blotch-rust pickup and the red van everywhere, and a rank of twelve identical trailers** (my defect 7).
  The new paints moved the repeat from the blue sedan to these.
- **Not raised before, probably not new:** a payphone and a newspaper box on nearly every street (my
  defect 4); the bottoms and the gardens as plain planes (my defect 5).

### What this says about the loop

Three rounds have each fixed what the last evaluators named, and two of this round's worst marks are the
evaluators' own fixes carried out faithfully against `layers.md`. A fix proposed by an evaluator should be
checked against the plan before it is built, by the evaluator who writes it and by the worker who takes it.
I have checked mine: defects 1, 3 and 5 quote the plan's own text for what belongs there.
