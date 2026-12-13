# Street pass, evaluator B

```
JOB: town map / street pass (the whole of Harlan Mills drawn from the plan's own streets), branch tip 6dda8f2
```

## EVIDENCE

Unity runs on another machine, so I could not take my own shots from the fixed cameras. That goes against EVALUATION.md principle 5 and is the main limit of this review. Everything below comes from the committed evidence plus my own analysis of the data.

- **Images looked at** (all in `Docs/TownMap/town/`): `town_air_from_south_west`, `town_air_from_south_east`, `town_air_from_north`; `town_core_nw`, `town_core_ne`, `town_core_n2w`, `town_pilot`, `town_library_block`, `town_east_2`, `town_east_3`, `town_rail_1`, `town_rail_2`, `town_orchard_low`, `town_depot_north`, `town_laurel_top`, `town_flats_w2`, `town_flats_e2`, `town_park_block`; `alley_core_nw`, `alley_east_2`, `alley_rail_2`, `alley_orchard_hill`, `alley_depot_north`, `alley_flats_w1`, `alley_laurel_top`; `outer_lowell_north`, `outer_ridge_church`, `outer_depot_road_south`, `outer_under_overpass`; `door_dales_garage_door`. I also compared the gold pilot's `pilot/after/04_low_air_back_yards.jpg` and the pegs' `_board.jpg`. The fog is the build's single overcast daytime setting; `town.txt` records no hour.
- **Logs**: `verify.txt` (written at the tip, RESULT: PASS, 198 anchors), `town.txt`, `pilot.txt`, `anchor_trace.txt`, `console.txt` and `simcli.txt` (both from the twentieth build, 3912ca9, not the tip), and `Docs/Town/walk_times.txt`. The shots come from mixed builds: `town_core_nw.jpg` was last changed in the nineteenth build (6113c62), and a few shots were changed again after 3912ca9.
- **My own analysis** (scripts in /tmp, not committed):
  - a top-down render of `harlan_mills_lots.json` plus the layout, showing street ground, lots, buildings, fences, trees, alleys and areas;
  - shapely coverage of lots, streets, alleys and areas over the town's hull;
  - a bare-ground distance transform at 0.5 m, counting buildings, wings, items, trees, fences, hard and planted ground and place footprints as filled;
  - tree counts per area;
  - anchor positions and fryer-walk distances compared with the pre-street-pass `verify.txt` (dab175d, the parent of the first street-pass commit d716da4);
  - a read of `TownAreas.cs` `Areas()` to see which area kinds get built.
- **No calibration was possible.** `/mnt/project-files/visual-refs/_verdicts/` does not exist.

## GATE 1: hard checks

| Check | Result | Evidence |
| --- | --- | --- |
| needs.md, reading.md, layers.md exist | pass | present; needs.md has the privacy ladder |
| Skeleton redrawable from memory | pass | see question 2 |
| Every bend, jog, dead end and gap tagged with a layer | **partial** | Depot Road's curve, the four-degree east streets, Alder, Ridge, Orchard and Laurel all trace to a layer. Two leftovers do not (next row). |
| Every square metre is a lot, a street or a named open space | **fail** | 14,930 m² inside the town's hull belong to none of them. The worst pieces: **7,748 m² between Depot Road and the mainline**, from Mill Street south to Furnace (x −277..−219, z −279..−7), 38 m across with 13 trees; and **4,647 m² south of Coal and Lumber** on the north side of Mill Street west (x −211..−110, z 7..79), 38 m across with 104 scattered trees. |
| No bare ground over 10 m across outside named open spaces | **fail** | The Depot Road strip above is 38 m across. Inside occupied lots, the lawn left open measures: lot_468 (186, 174) 18.7 m; lot_455 (236, 94) 18 m; lot_091 (−90, 232) 16 m; lot_465 (132, 176) 13 m; lot_096 (84, 276) 12 m. These are the big hill lots on Laurel, Orchard and Ridge. Vacant lots of 12 to 15 m have a written loss, so I accept them. |
| Each landmark closes at least one street view | pass, weakened | The stack closes Mill Street west (`town_core_nw`). A water tower closes Pell (`town_east_3`) and Court south (`town_flats_e2`). The church spire closes Garrow north (`town_depot_north`). But see defect D2: there are four identical water towers. |
| Each district differs from each other in at least four grain settings | not verified at eye level | Data only. The "rail" block shots (`town_rail_1`, `town_rail_2`) are on Garrow and show the same frame houses as the East shots. |
| Each side of town ends differently | **fail** | West: river and mill. North: the ridge, the cemetery and the water tower. East (`east_fields`, `kraus_farm`) and south (`south_meadow`, `branch_bank`) are the same flat rough grass. All five woods areas (north_woods 9.2 ha, south_hill 11.7 ha, far_bank 46 ha, river_woods 3.3 ha, spoil_woods 2.8 ha) have **0 trees**, apart from 30 in spoil_woods. `Areas()` has no case for woods, field, meadow, flood_plain, ruin, ponds or embankment, so they render as coloured ground (all three air shots). |
| Ten most travelled trips traced, walk times in range | pass | `Docs/Town/walk_times.txt`: public and back routes for the ten trips, all within −11 % to +14 %. |
| Main pairs have a public route and a back route | pass | same file; all 21 alleys are PathComplete (`pilot.txt`) |
| Every rung of the privacy ladder in every district | pass in data | needs.md / `privacy_ladder`. Not checked at eye level. |
| Trees and ground surfaces drawn as layers | pass | `trees`, `streets.ground`, per-lot `ground` |
| Before and after at one scale, plus a one-block close-up | pass | three air views and the pilot set |
| plan_town.py clean; keep_anchors unmoved | pass | all 13 keep anchors are within 0.0 m of pre-street-pass. verify: PASS, 198/198 reachable. |
| Built stretch of Mill Street unmoved; named places keep street, side and order | pass (data) | Mill Street from x −104 to 104 sits at z 0 as before |
| **Bus stops unmoved** | **fail** | Compared with dab175d: `stop_park` moved **40.0 m** along Linden (−17.4 → 22.6), and Linden did not move. `stop_pell` moved **39.4 m** (86.6, −225.8 → 122.9, −241.0), `stop_depot` 10.5 m and `stop_school` 8.4 m. `bus_stop` is unmoved. |
| Walk times between named places within 15 % | **fail, narrowly** | The plan's pair table passes. But fryer-to-place walks in `verify.txt` against dab175d give: cemetery +21 % (374 → 453 m), cemetery_memorial +18 %, Dale's garage −16 to −17 % (5 anchors), end_tower_lane −16 %, exit_corbin_road +23 %. That is 9 of 160 anchors over 15 %. |
| Simulation tests pass | pass, not at tip | 422/422 on 3912ca9; not rerun on 6dda8f2 |
| Compiles, no console errors | pass | 0 "error CS"; the only error lines are licensing |
| Mill Street lot widths agreed with the shop-front thread | not checked | |

By the rule in EVALUATION.md, Gate 1 fails, so the job stops there. I scored Gate 2 anyway because the task asks for it and the worker needs both.

## GATE 2: rubric (town-map, part 9)

| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | **3** | The plan's streets now really bend: Depot Road along the river, Orchard and Laurel on the contour, the four-degree east survey, Mill Street dropping to the gates. But some of what you can point at has no history behind it: four water towers that exist because every "landmark" area builds one, two unclaimed strips beside Depot Road, and the five woods drawn as flat brown ground. |
| True to the pegs | **3** | At street level it is close to peg 08: poles and wires, porches near the road, bare trees, fog (`town_east_2`, `town_pilot`). From above it is a game map: a neat grid on a flat plain, with no wooded hillside walling the pocket (peg 01) and fields running to the horizon. The pegs' "avoid" list names exactly this: "a town that stops at a line on flat ground." |
| Learnable | **4** | Mill Street is the spine. Garrow, Court and Pell run north–south, Depot Road follows the river, and the Ridge arc closes the top. Directions are easy to give. Held back from 5 because "head for the water tower" could mean any of four. |
| Filled | **3** | Block middles are lots, fences, sheds and alleys, which is right. But there is 1.5 ha of unclaimed ground (38 m across) on the walk from the core to the rail district, lawns up to 18.7 m across on the hill lots, and 70 ha of "woods" with nothing in them. The park (140 × 82 m) is named but is a near-empty rectangle (`town_park_block`: dead grass with card shrubs). |
| Distinct districts | **3** | The core reads as brick and two storeys (`town_core_nw`, `core_ne`). The rail, East and Flats blocks look alike from their own streets: the same frame houses, sidewalk, poles and parked cars (`town_rail_1` against `town_east_2` and `town_library_block`). The "rail" shots show no rail. |
| Edges | **2** | Only the west (river, mill, stack) and the north (the climb to Ridge, the cemetery) end in a way of their own. East and south are the same flat rough-grass field that runs off into fog (`outer_lowell_north`, `town_air_from_south_east`). Nothing is built in the woods. |
| Shows its losses | **4** | 60 vacant lots, each with a written cause, clustered where floods and the county would have taken them (south and east); "For Lease" fronts on Mill Street; Halloran's closed. Losing a point because `tannery_ruin` (kind "ruin") gets no geometry and the flood losses can't be read from above. |
| Works at eye level | **3** | The streets are believable, with retaining walls and steps where the ground climbs (`town_depot_north`, `town_pilot`) and a closing landmark on several. But every alley shot runs dead straight into fog with nothing closing it (`alley_core_nw`, `alley_east_2`, `alley_rail_2`, `alley_orchard_hill`, `alley_laurel_top`, `alley_flats_w1`). St. Brigid's, the north landmark, is a flat three-storey box with a sign (`outer_ridge_church`). The overpass is a single beam with no piers in view (`outer_under_overpass`). |
| Serves the game | **4** | Every main pair has a back route. Tyler and Elena can meet or avoid each other by choosing Mill Street or the alleys behind it (question 3). Alleys run behind every housing block and are all walkable. |

**Average 29 / 9 = 3.2.** Edges is below 3. Has a reason and Filled are below 4. This **does not reach the pass line**.

### The three questions

1. **"Point at any bend, gap or block. Why is it like that?"**
   - Depot Road's curve follows the river and the mainline. The east streets are four degrees off because a later survey platted them. Orchard and Laurel bend with the contour. Mill Street dips at x −258 to reach the mill gates. Most marks have an honest answer.
   - Three do not. (a) The 38 m strip between Depot Road and the mainline: its only answer is "nothing was put there". (b) The three extra water towers: their only answer is "the code builds one for any landmark". (c) The core alleys: Lamplight and Kessler make one 208 m ruler line across Court at z 37.5, and so do Annex, Water and Coke. The street-pass plan promised "alleys given the plan's jogs and closed ends", and that was not delivered in the core.
   - None of these is "to look less regular". The failure is the opposite: places left blank or generic.
2. **"Close the map. Draw the town."** Yes. A river on the west with the mill and the stack in it. Depot Road curving beside it. A two-by-three grid of Garrow, Court and Pell crossed by Mill, Spring, Linden, Tanner, Ash and Furnace. Mill Street runs out west to the gates and east into Corbin Road. The park sits above Linden. Ridge arcs across the top with the church and the cemetery. Orchard and Laurel curl over the north-east hill. It is easy, perhaps too easy: most of the drawing is a ruled grid.
3. **"Two locals who know each other."**
   - Tyler: the flats at (−86, 6.5), north side of Mill Street, to the diner at (−42, 6.5). Elena: the flats at (84, −6.5), south side, to the library at (44, −6.5). Both walk Mill Street.
   - **Meeting places:** the bus shelter at (16.6, 4.7), between them on Mill Street; the laundromat; Kessler's.
   - **Avoiding:** Elena can go along Annex Alley (z −37) behind the south row. Tyler can use the diner's back door and Lamplight Alley (z 37.5). The walk_times table gives Lamplight to the library as 86 m public against 209 m by the back way.
   - So the question has an answer, though their homes and jobs are all on one 170 m stretch.

## COMPARED WITH GOLD

**Worse.** The pilot (`pilot/after/04_low_air_back_yards.jpg`) shows deep yards, cars in yards, an alley with fences of mixed heights and garages, and roofs crowding to the horizon. The whole-town blocks match it from the street. But the town around those blocks is flat and empty in a way the pilot's frame never shows: fields, an untreed ridge, a cemetery laid out as a grid of white paths on a flat lawn (`town_air_from_north`). The pilot's alley reads as a place; the town's alleys read as corridors.

## Pilot question: would Jov reject this for being flat, boxy, too straight and too neat?

**Yes, on the air views and the edges. At street level, probably not.**

- **Flat:** all three air shots show the town sitting on a featureless plain. 70 ha of "woods" are drawn as brown ground, and east and south run off as uniform fields.
- **Boxy:** St. Brigid's is an office block with a sign. The four water towers are one model. The overpass is a slab.
- **Too straight:** Garrow, Court and Pell each run more than 500 m dead straight. Every alley in the core is a single ruled line, and every alley shot ends in a vanishing point.
- **Too neat:** the sidewalks are the same clean light-grey slab on every street, with stamped stains; the cemetery is a grid.
- At eye level the houses, porches, wires and retaining walls answer the "boxy" complaint well enough, and `town_depot_north` and `town_pilot` would likely pass.

## DEFECTS

Each defect has a location and a fix.

1. **D1. Woods, fields and meadows are not built.**
   - **Where:** north_woods, south_hill, far_bank, river_woods, spoil_woods (0 trees in four of the five); east_fields, kraus_farm, south_meadow, flood_plain. `TownAreas.cs` `Areas()` has no case for these kinds.
   - **Fix:** add a `woods` builder that fills the area polygon (not the inscribed rect) with dense trees, at least 150 per ha, with scrub at the edge and conifers mixed in on the north slopes. Add field and meadow dressing: hedge or fence lines along the outline, a few trees on the boundaries, and a track. Raise the terrain under south_hill and far_bank so the pocket is walled, as in peg 01.
2. **D2. Four identical water towers.**
   - **Where:** water_tower (~105, 330), waterworks, salt_shed and substation are all kind `landmark`, and line 88 (`case "landmark": WaterTower(r)`) builds a tower for each. Visible as two or three towers in `town_air_from_north`, `town_air_from_south_east` and `town_east_2`.
   - **Fix:** switch on the area id or a new `landmark` subtype. Waterworks gets a low brick pump house and settling tanks. The salt shed gets a gabled shed with a salt pile. The substation gets a fenced gravel pad with transformers and poles. Keep one tower, at `water_tower`.
3. **D3. Unclaimed strip between Depot Road and the mainline.**
   - **Where:** x −277..−219, z −279..−7, 7,748 m², 38 m across.
   - **Fix:** make it a named area or lots in the plan, then rebuild. For example a railway embankment with scrub and a fenced right-of-way, with coal, team-track and siding lots facing Depot Road. Tag each to the rail layer in layers.md.
4. **D4. Unclaimed ground south of Coal and Lumber.**
   - **Where:** x −211..−110, z 7..79, north side of Mill Street west, 4,647 m², 38 m across.
   - **Fix:** extend Coal and Lumber's yard or add Mill Street fronts there: a closed feed store, a parked-on gap, the back of the Rialto block. Say in the plan which layer left it.
5. **D5. Bus stops moved.**
   - **Where:** `stop_park` is 40 m east of where it was on Linden, which did not move. `stop_pell` is 39 m off.
   - **Fix:** put `stop_park` back at (−17.4, 174.2) in `Docs/Town/harlan_mills.json` and rerun `plan_to_layout.py`. If `stop_pell` has to move with its street, write the decision into the design doc and the street-pass plan, and re-check the bus timetable against the longer loop (2,130 m against 2,048 m).
6. **D6. Walk to the cemetery is 21 % longer.**
   - **Where:** fryer to cemetery 374 → 453 m; to the memorial +18 %. Ridge's contour carries the cemetery gate west.
   - **Fix:** either add the gate or path from Linden and the park's north gate (0, 266) up to the cemetery that the pre-pass town had, or record the change as accepted in the design doc. Dale's garage at −17 % is a gain and can be noted.
7. **D7. Core alleys are ruler lines.**
   - **Where:** Lamplight and Kessler (z 37.5, x −104..104, one line through Court), Cherry and Plum (z 129), Annex (z −37), Water (z −82), Coke (z −178), Slag (z −175), Ember (z −283). Every alley shot ends in fog.
   - **Fix:** apply the promised plan jogs. For example, offset Kessler from Lamplight by 2 to 3 m at Court, where the two halves were laid out separately. Close at least one end of each core alley with a garage, or with a fence where a lot bought the alley end. Give Water Alley its dog-leg round the ruin.
8. **D8. St. Brigid's reads as an office block.**
   - **Where:** the church on Ridge, (−105, 280.6), `outer_ridge_church`.
   - **Fix:** give the church place a nave-and-tower style: long gabled nave with the gable end to Ridge, lancet windows, a tower with a spire at one corner, steps up from the street. Take the sign off the facade and put a notice board at the gate.
9. **D9. Overpass has no visible structure.**
   - **Where:** `outer_under_overpass`, Depot Road at z ≈ 177.
   - **Fix:** add piers either side of Depot Road and the tracks, an abutment wall with stains, and a guard rail on the deck edge.
10. **D10. Rail-district shots show no rail.**
    - **Where:** `town_rail_1`, `town_rail_2` and `town_rail_3` stand on Garrow and look like the East.
    - **Fix:** move the cameras to Depot Road facing the yard and tracks. For the rail blocks, set their grain to differ: narrower lots, cinder yards, company doubles, and the mainline's fence visible at each street end.
11. **D11. Hill lots have bare lawn 12 to 19 m across.**
    - **Where:** lot_468 (186, 174), lot_455 (236, 94), lot_091 (−90, 232), lot_465 (132, 176), lot_096 (84, 276).
    - **Fix:** give the yard generator a rule that a yard over 12 m deep gets an outbuilding or a garden and a row of trees on the back line. Or split these lots in the plan the way the older lots were split.
12. **D12. Sidewalks uniform across districts.**
    - **Where:** every street shot.
    - **Fix:** use concrete in the core, older broken slab and asphalt patches in the Flats and the rail district, and no sidewalk or a dirt edge on the upper Laurel and Ridge lanes and outer Lowell. Tie it to street upkeep in the data.
13. **D13. Evidence not from the tip.**
    - **Where:** SimCli and console are from 3912ca9; some shots are from 6113c62.
    - **Fix:** rerun SimCli and retake all shots at one commit, and write that commit in `town.txt`.

## BEST THING

The yards meet the street at the slope: `town_depot_north` and `town_pilot`. Houses step down Garrow on block bases, with retaining walls, front steps cut through the wall, porches and hedges. This is the land deciding the town, at walking height. It is the one view that could stand next to peg 08. Keep it and copy it wherever a street climbs.

## VERDICT

**return**

- Gate 1 fails on bare and unclaimed ground, edges, moved bus stops and one walk time.
- The Gate 2 average is 3.2, with Edges at 2.
- The core of the problem is not the street pass itself, which put the plan's streets in correctly. It is everything outside the lots, which is still undrawn: woods, fields, landmarks and leftover strips.

## Previous rounds

I read these after the scores above were written, and did not change the scores. Sources: rollout1-K, L, M and N. Each judgement below comes from this round's images.

**Fixed:**
- **The generic tan and grey boxes on the outer blocks, and the seam where they met the new blocks** (L7, M, N6). All 21 blocks are now built from the plan, and the air views show houses throughout.
- **No usable camera for flats_w2** (K2, L2). There is now a fixed camera on Furnace Street.
- **No alley views** (L3). There are now 19 alley shots.
- **Linden Street closing on a grey industrial shed** (K4). `town_core_n2w` now ends on houses.
- **Street views that end in fog, not on a landmark** (L5, N7). This is partly fixed: the stack closes Mill Street west, a water tower closes Pell and Court south, and the steeple closes Garrow north. The alleys still close on nothing.
- **Spotless sidewalks** (M1, N5). This is partly fixed. There are now stains, cracks, patches and kerb cuts (`door_dales_garage_door`). The base is still the same clean light grey on every street (D12).
- **The faceted retaining-wall caps** (N8). I could not see them in `town_pilot`.

**Still present:**
- **Ruler-straight alleys with no closure** (M2, N1). This is now D7.
- **The south and east edge as a flat plane that stops at a line** (K5). This is now D1, and it is worse at whole-town scale because the woods are not built. A grey pad still sits on the east field at the right of `town_air_from_south_west` (L8).
- **The schoolyard as a near-black flat plane** with faint lines and cone scrub at the fence (L1, M3, N3), in `town_flats_w2`.
- **The same scrub-cone prop scattered over open lawn** (M4, N4), in `town_park_block`, `alley_flats_w1`, `town_east_3` and `town_rail_1`.
- **Faceted octahedral shrubs** (N11), in `town_pilot`, front left.
- **The Flats and East faces looking interchangeable** (K7, M6, N12). This now extends to the "rail" blocks (D10).
- **Court Street reading as a 500 m ruler from the air** (K6). Garrow and Pell do too.
- **Glossy black ruts on the dirt alleys** (M9), in `alley_east_2`.

**Not rechecked:**
- The camera inside a parked car (M7, N9) and the shot all board fence (N10). Those pilot shots are outside this job.
- House turns (N2), and parapet variety on the Mill Street rows (L6). For L6, `town_core_nw` shows mixed heights, which is better.
