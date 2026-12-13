# Evaluation: the street pass, evaluator A

```
JOB: town map / Harlan Mills, whole town built from the plan's streets (the street pass), branch tip 6dda8f2
EVALUATOR: A (independent; did not see evaluator B)
DATE: 2026-12-13
```

## EVIDENCE

Unity runs on another machine, so I could not take shots myself. Every picture below is a worker shot from the
fixed cameras that are committed to the repo. This breaks principle 5 ("the evaluator gathers its own evidence"). The
shots have no game hour; all of them show the same overcast fog. I checked everything else myself from the data.

- I looked at every image cited here. Town: the 3 air views; block views core_nw, core_ne, core_n2w, core_n2e, pilot,
  library_block, flats_w1, flats_e1, flats_w2, flats_w2_over_the_fence, flats_e2, east_1, east_2, east_3,
  orchard_low, orchard_hill, laurel_top, depot_north, rail_1, rail_2, rail_3, park_block; alleys core_nw, core_ne,
  pilot, library_block, flats_w1, east_2, orchard_hill, depot_north, rail_1, rail_3; all 4 outer views; doors
  diner_door and dales_garage_door. Pilot: after/00, 04, 24, 26.
- Pegs: visual-refs/town-map 01 (Johnsonburg whole town), 07 (mill ends the street), 09 (Westernport from the
  hill). There is no `visual-refs/_verdicts/`, so I could not calibrate against Jov's past verdicts.
- Logs: verify.txt (tip 6dda8f2, PASS, 198 anchors), console.txt, simcli.txt (422/422, run on 3912ca9),
  town.txt, triangles.txt, pilot.txt, anchor_trace.txt, followup_21_lowell.txt, floating_slab.txt.
- My own analysis, done with python on the committed data:
  - I drew a top-down map of `harlan_mills_lots.json` (street ground, area ground, lots, buildings at their front-centre
    frame, trees) with the plan's lots laid over it.
  - Lot coverage: plan lots against game lots.
  - Largest empty circle, inside the hull of the lots, on ground that is not a lot, a street, an alley, an area or a
    place footprint.
  - Trees counted inside each woods, field and embankment area.
  - Game street polylines against the plan's (all 23 match, Hausdorff under 1 m).
  - Anchor positions and walk distances in verify.txt at dab175d (the last build before the street pass) against the tip.
  - Places' street and side in the layout at 3eb07db against the tip.
  - Read `TownAreas.cs` to see what each area kind builds.

## GATE 1: hard checks (playbook part 8)

| Check | Result |
| --- | --- |
| needs.md, reading.md (towns named, numbers), layers.md exist | PASS |
| Skeleton can be redrawn from memory | PASS. See question 2 |
| Every bend, jog, dead end, gap tagged with a layer | PASS for streets: all 23 game streets match the plan's polylines (Hausdorff under 1 m), and the plan tags each one. PARTIAL for the marks the layers explain: the tannery chimney (L1), Tanner Hill (L0) and the branch embankment (L2) are in the data but not built (see defects 3 to 5) |
| Every square metre is a lot, a street or a named open space | **FAIL.** 46 of the plan's 427 lots (33,000 m²) are not in the game's lots file. `build_lots.py build()` exports only lots that have a `block`. Missing: the whole north side of Ridge Avenue apart from the five named houses (lot_057 to lot_079); the rail-side yards west of Depot Road (lot_029 to lot_047: the Millrace and bus yard lots, Kovach Monument, County Line Tire, the ice plant, the dumpster, mulch and trailer yards, three empty lots); the highway margin lot_013; the borough verges lot_053 to lot_055, lot_080 and lot_081 |
| No bare ground over 10 m outside named open spaces | **FAIL.** Largest empty circles: 37.4 m at (-146, 25), north of Mill Street West where lot_033 and lot_034 should be, and 36.3 m at (-250, -132) between Depot Road and the mainline (lot_039 and lot_040). The Ridge north side is also bare, but the `north_woods` polygon hides it from this measure. Inside the 21 exported blocks no lot is open by more than 9.7 m: PASS there |
| Each landmark closes at least one street view | **FAIL in the build.** It works for the steeple at the top of Garrow (town_depot_north) and the stack at the west end of Mill Street (town_core_nw, faint). Garrow south should end on the tannery chimney and ends on nothing (town_rail_3). Court south should end on the waterworks and Pell south on the salt shed; both end on a copy of the water tower instead (town_flats_e2, town_east_3) |
| Each district differs in four grain settings | PASS (plan). The street views bear it out |
| Each side of town ends differently | **FAIL in the build.** The data names a different edge on each side. On screen every side is a flat, treeless plane: the woods have no trees, there is no hill, and the embankment is flat grass. See defects 4, 5 and 9 |
| Ten most travelled trips traced, walk times in range | PASS: the longest anchor is 7.3 min (end_lowell); daily trips are under 4 min |
| Important pairs have a public and a back route | **PARTIAL.** The alleys exist and are walkable. The back doors the back routes start from (plan `back_doors`) are not in the layout and are not built. pilot.txt: Lamplight Alley is 117 m from the diner door; through the planned kitchen door it is about 31 m |
| Every rung of the privacy ladder in every district | PASS in the data. The Ridge's hidden rung ("the woods above Ridge Avenue") exists only as a name: that ground has no trees |
| Trees and ground surfaces drawn as layers | PASS in the data (3,395 trees, 12 ground materials). The woods areas hold 0 trees (north_woods, south_hill, river_woods, far_bank) and spoil_woods holds 30 |
| Before/after at one scale plus a one-block close-up | PASS (pilot before/after, pilot after/00_plan_from_above) |
| plan_town.py runs clean | Not run. It writes the plan files, and this evaluation is read-only |
| keep_anchors unmoved | PASS. All twelve are at the same coordinates as at dab175d |
| Built stretch of Mill Street unmoved | PASS ((-104, 0) to (104, 0), 8 m) |
| Named places keep street, side and order | **FAIL.** stop_depot moved from the east to the west side of Depot Road. stop_school moved from the north to the south side of Ash. stop_pell moved from the north side of Ash to the south side of ash_east. pike_house and hanrahan_house moved from ash to ash_east |
| Bus stops unmoved | **FAIL.** bus_stop (Mill Street) is unmoved. stop_park moved 40.0 m, stop_pell 39.4 m, stop_depot 10.5 m and stop_school 8.4 m |
| Walk times within 15 percent | **FAIL, 9 of 192 anchors** (walked from the fryer, dab175d against the tip): cemetery +21% (374 to 453 m), cemetery_memorial +18%, exit_corbin_road +23%, end_tower_lane -16%, and Dale's five anchors -16 to -17% (308 to 256 m). The rail yard is at -13 to -14% |
| Simulation tests | PASS, 422/422 (run on 3912ca9; the two commits since change only the navmesh) |
| Mill Street lot widths agreed with the shop-front thread | Not judged (no evidence either way) |
| Compiles, no console errors | PASS. 0 "error CS"; the only error line is the Unity licensing token |
| Verify | PASS, 198 anchors reachable (6dda8f2) |
| Triangles | 9.46 M (all LODs), 8.98 M at LOD0. The playbook sets no budget, so this is noted only: the east blocks run 3,400 per 100 m² |

Gate 1 fails on bare ground, ownership, edges, landmarks, bus stops and walk times. Following EVALUATION.md
("stop at the first failure"), Gate 1 alone returns the job. I scored Gate 2 anyway, because the brief asks for it.

## GATE 2: rubric (playbook part 9)

| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | **3** | The streets are now exactly the plan's, and the plan explains every bend. But much of the town's argument is not on the ground. The mill-side yards and the Ridge's Victorians are missing. Every landmark area is built as the same water tower, which erases the waterworks, salt shed and substation. The tannery, Tanner Hill and the branch bank are absent. "Main features explained", not "any mark you point at" |
| True to the pegs | **3** | At eye level it sits with peg 06 and peg 08: patched walks, poles and wires, clapboard and brick in fog. At town scale it does not. Pegs 01 and 09 are towns pressed into a wooded valley. town_air_from_south_west and town_air_from_south_east show a town on an open plain with a hard rim. "A plausible town" |
| Learnable | **4** | The skeleton holds: Mill Street as the spine, Garrow and Court north–south, Depot Road and the river to the west, uphill to the north for money, the stack to the west and the steeple to the north. Four identical water towers (ridge, Court south, Pell south, substation) spoil "head for the water tower" |
| Filled | **3** | The 21 exported blocks are fully lotted to pilot standard: no lot open over 9.7 m, and every lot has a household or an empty-lot event. Outside them, 46 lots are missing, including the Ridge north side and the whole rail-side strip, and two pockets are 36 to 37 m across. "Middles filled", edges hollow |
| Distinct districts | **4** | You can tell them apart from one view each. Core: brick fronts and Mill Street (town_core_nw). Flats: company doubles, chain-link, gravel alleys (town_flats_w1, alley_flats_w1). East: thickets and empty lots (town_east_3). Ridge: iron railings and big houses (town_laurel_top). Rail: sheds and gravel yards (outer_depot_road_south). The Ridge is weakened by its missing north side |
| Edges | **2** | Every side ends as a flat textured plane. The woods are brown ground with no trees, Tanner Hill is not in the terrain (the south is the lowest ground), and the embankment is flat grass. In town_air_from_south_east the town ends at a kerb rectangle with field to the horizon; outer_lowell_north shows the same at eye level. The colours differ, but the world still stops at a line |
| Shows its losses | **4** | The loss is concentrated where layers.md puts it: the south-east thickets (town_air_from_south_east), FOR LEASE fronts and the ghost-stair ruin on Mill Street (pilot after/24, after/26), empty lots with evidence. The rail-side closures, eight dated lots, are among the missing lots, so that cluster cannot be seen |
| Works at eye level | **3** | The streets are believable, alleys are the strongest views, and the steeple closes Garrow. But south views close on the wrong object or on fog: water towers at Court and Pell, and nothing at Garrow. Weed clumps stand as evenly spaced identical cones (town_orchard_hill, town_park_block, town_east_3). The church reads as an office block (outer_ridge_church) |
| Serves the game | **3** | Public and back streets exist, and the alleys let the north and south sides of Mill Street avoid each other. The back doors that make back routes private and short are not built, so Tyler's smoke break behind the Lamplight is a 117 m walk round the block. "Pleasant to walk", and route choice only half works |

Average 29 / 9 = **3.22**. Edges is below 3. Has a reason, filled and serves the game are each below 4.
**It does not meet the pass line.**

### The three questions

1. **"Point at any bend, gap or block. Why is it like that?"**
   - The bends have answers. Depot Road bends with the river (L1). Mill Street bends 8 degrees at the crossing where two
     surveys met (L2). Lowell is 4 degrees off the grid because the 1926 addition was squared to the turnpike (L5).
     Alder keeps the farm lane's slant (L4). The south-east is empty because the newest, cheapest housing went first (L7).
   - Some gaps have the wrong answer. Ask why the strip between Depot Road and the tracks at (-250, -132) is bare. The
     honest answer is not "a dead business" (the plan's lot_040 is a rubble lot): the exporter dropped lots with no block.
   - Ask why there is a water tower at the bottom of Court Street: a generator switch turns every landmark into one.
   - Neither answer is "to look less regular", but both are "because of the tool". The streets pass this question; the
     gaps and landmarks do not.
2. **"Close the map. Draw the town."**
   - I can. A rectangle of company grid, split by Mill Street (east–west). Garrow on the west and Court in the middle run
     north–south. Depot Road curves down the west side, with the tracks, mill and river beyond it. Corbin Road leaves
     north-east from Mill Street East.
   - The 1926 addition east of Pell is skewed. Alder slants up to the Ridge, where Ridge Avenue curves along the top past
     the park, the church and the cemetery. The overpass cuts the north-west corner.
   - The emptied south-east is in thickets.
   - Passes.
3. **"Pick two locals who know each other. Trace how each gets home. Where could they meet, and where could one avoid
   the other?"**
   - Tyler lives in the Garrow Street flats (door at (-86, 6.5), north side of Mill Street) and works the Lamplight fryer
     (door at (-42, 6.5)): 44 m along the north sidewalk.
   - Elena lives at (84, -6.5), on the south side, and works at the library (44, -6.5): 40 m along the south sidewalk,
     past the bench (57, -6.4).
   - They meet on Mill Street itself: the crossing at Court, the bus shelter (16.6, 4.7) and the Wash-O-Mat (-15.5, 6.5),
     where both do laundry at 14:30 and 18:00.
   - Either can avoid the other by staying on their own side and using their own alley. Lamplight Alley behind the north
     side (alley_core_nw) and Annex Alley and Library Lane behind the south side (alley_pilot, alley_library_block) never
     touch.
   - There is an answer, so this passes. But in the build the alleys can only be reached from the street ends, because
     the back doors are missing. Leaving the Lamplight unseen therefore means walking out of the front door first. That
     defeats the point of the back way.

## COMPARED WITH GOLD (the pilot block)

- **Equal** inside the 21 exported blocks. The block views carry the pilot's yards, fences, wear and households.
  town_flats_w1 and town_rail_1 read as the pilot does (pilot after/04).
- **Worse** at the town scale, which the pilot never had to answer for: the edges, the landmarks and the ground between
  the blocks.
- The street pass did what it set out to do. The streets are the plan's, and the old box roads beside the new blocks
  are gone.

## Pilot question: would Jov reject this as flat, boxy, too straight and too neat?

**At the town scale, yes. At street level, mostly no.**

- **Flat.** Every edge is a level plane. There is no hill to the south, the woods have no trees, the embankment is flat,
  and the air views read as a town laid on a table (town_air_from_south_west, town_air_from_north).
- **Boxy.**
  - Four copies of one water tower stand in for a pump house, a salt dome and a substation.
  - The mill is one brick box.
  - St. Brigid's is a three-storey block with a sign on it (outer_ridge_church).
  - Rail-side stock is plain red and grey boxes (alley_rail_3).
- **Too straight.**
  - The south-east corner is a crisp kerb rectangle against a field (town_air_from_south_east).
  - Ridge Avenue's empty north side is a straight strip of grass.
  - The cemetery is a ruled grid with straight white paths (town_air_from_north).
- **Too neat.**
  - Weed clumps are evenly spaced identical cones across empty lots (town_orchard_hill, town_park_block, town_east_3,
    alley_flats_w1).
  - The saplings under the bypass stand in rows in a fenced rectangle (outer_under_overpass).
- The street views would not be rejected on these grounds: the alleys, Mill Street and the Flats sidewalks are worn and
  uneven.

## DEFECTS (each located, each with a fix)

1. **46 plan lots never reach the game.**
   - Where: Ridge Avenue north side (lot_057 to lot_079) and the rail strip west of Depot Road from Mill Street to the
     salvage yard (lot_029 to lot_047), plus margins and verges.
   - Seen as: the empty north side behind the cemetery in town_air_from_north, and the green gap between the tracks and
     the houses in town_air_from_south_west.
   - Cause: `Tools/Town/build_lots.py` `build()` keeps only `l.get("block") in block_ids`.
   - Fix: export blockless lots too, for example as pseudo-blocks `ridge_north`, `rail_west` and `margins`, so they get
     yards, fences, trees and businesses. Then re-run verify and add an outer shot of Depot Road south of Mill Street.
2. **Every `landmark` area is built as the water tower.**
   - Where: `Assets/Town/Runtime/TownAreas.cs:88`, `case "landmark": WaterTower(r)`.
   - Affected: the waterworks (-11..14, -362..-345), the salt shed (99..122, -400..-381) and the substation
     (-342..-323, -140..-123). Each gets a tower with the town's name on it.
   - Seen in: town_flats_e2 and town_library_block (Court south), town_east_3 (Pell south), town_east_2 (two towers in
     one view).
   - Fix: switch on the area id or a new `landmark_kind`:
     - a brick pump house with its window facing up Court;
     - a salt dome with a ramp;
     - a fenced transformer yard.
     Keep `WaterTower` for `water_tower` only.
3. **The tannery ruin and chimney are not built.**
   - Area `tannery_ruin` (-122..-90, -376..-350) has no case in `TownAreas.Areas()`, so only its gravel ground exists.
   - Seen as: Garrow south ends on fog (town_rail_3), not the chimney that reading.md and layers.md promise.
   - Fix: add `Ruin()`: a brick stack about 20 m tall and two broken walls, with scrub.
4. **The woods have no trees.**
   - Trees inside each area: north_woods 0 (92,000 m²), south_hill 0 (117,000 m²), river_woods 0, far_bank 0,
     spoil_woods 30.
   - Seen as: flat brown planes in the foreground of town_air_from_north and on the left of town_air_from_south_west.
   - Fix: fill the woods areas in `build_lots.py` at real woodland density, starting abruptly at the last back fence as
     reading.md measured. Use cheap cards or impostors beyond about 150 m.
5. **Tanner Hill and the branch embankment are not in the terrain.**
   - `terrain.profile_z` is 0 at z = -345, the lowest ground in town. `branch_bank` is flat rough grass at y 0.12.
   - Fix:
     - raise the ground south of z -400 by 25 to 40 m as a wooded wall;
     - build the embankment as a 4 to 6 m bank along its line;
     - let Court, Pell and Garrow end looking at both.
6. **The back doors are missing.**
   - Plan `back_doors` (diner kitchen, Wash-O-Mat, Garrow Street flats back stair, Kessler's back room, library staff
     door, Annex) are not written into the layout's doors.
   - pilot.txt: Lamplight Alley is 117 m from the diner door; the kitchen door would make it about 31 m.
   - Fix:
     - write them as doors with anchors in `plan_to_layout.py`;
     - cut the opening and add a NavMeshLink as 6dda8f2 did for front doors;
     - have verify check the needs.md back-way lengths (for example, Lamplight to Wash-O-Mat 103 m) within 15 percent.
7. **Four bus stops moved and changed sides.**
   - stop_park 40 m, stop_pell 39 m (Ash north to Ash East south), stop_depot 10.5 m (east to west), stop_school 8.4 m
     (north to south).
   - Fix: put them back on their old side and position, or record each move as a decision in the design doc with the bus
     timetable re-checked. The playbook's "bus stops unmoved" does not allow it silently.
8. **Walk times over 15 percent.**
   - cemetery +21% and cemetery_memorial +18%: the gate moved about 50 m.
   - exit_corbin_road +23%.
   - end_tower_lane -16% and Dale's five anchors -16 to -17%.
   - Fix: open a cemetery gate from Ridge Avenue near the church, close to the old entrance. Record the shortened Dale's
     and Tower Lane walks as accepted, or move the anchors back. Re-run verify.
9. **The south-east and east rim is a hard line.**
   - Lowell Street and Furnace Street meet a featureless field (town_air_from_south_east, outer_lowell_north).
   - Fix: plant the 1926 addition's old field hedge (layers.md) along Lowell's east verge. Add the hay field's mown
     strips, fence posts, a farm track and the Kraus buildings, and let scrub cross the kerb line at the unsold lots.
10. **Evenly spaced cone weeds.**
    - Where: the empty lot on Alder (town_orchard_hill, right), the park edge on Linden (town_park_block, left), Pell's
      east-side lots (town_east_3, left), Coke Alley's open lot (alley_flats_w1, right).
    - Fix: cluster weeds along lot lines, fence bases and foundations, as reading.md's "wild growth comes in clumps"
      says. Vary their size and leave the middle as rough grass.
11. **The ground under the bypass is a planted grid.**
    - Saplings stand in rows inside a neat fenced rectangle, and the overpass deck floats with no pier in view
      (outer_under_overpass).
    - Fix: scrub in irregular clumps, a broken fence, piers in frame, and the litter and sleeping spot that needs.md's
      "under the bypass (Wes)" implies.
12. **St. Brigid's reads as an office block** (outer_ridge_church).
    - The flat three-storey front carries a sign, and a retaining wall to its left ends against the sky.
    - Fix: give it a church front: a gable, tall arched windows, wide steps down to Ridge Avenue and the tower centred.
      Close the ground at the wall's end.
13. **Gravel inside doorways.**
    - Both door close-ups show lot gravel as the floor just inside the door (door_diner_door, door_dales_garage_door).
    - Fix: lay the interior floor over the ground hole up to the threshold.
14. **Rail-side stock is plain boxes** (alley_rail_3, right: stacked red and grey blocks).
    - Fix: use the business's own props (tyres, pallets, pipe racks) from `plan_people.py`.
15. **Evidence gap.**
    - alley_rail_1 is shot through a chain-link fence and shows wires ending in mid-air on the right.
    - Fix: reshoot from inside Cinder Lane, and end each wire run at a pole.

## BEST THING

The alleys. Lamplight Alley (alley_core_nw), Kessler Alley (alley_core_ne), Library Lane (alley_library_block) and
Tenth Alley (alley_east_2) each have:

- their own surface (patched asphalt, gravel with a grass crown, dirt ruts);
- the backs of the people who own the lots: garages, wash lines, a car behind a shop;
- poles and wires running down the middle.

They are the most believable ground in the game and the best copy for the rest of the town. Second: the street pass
itself. All 23 streets now match the plan's polylines to under a metre, with every keep_anchor unmoved and SimCli green.

## VERDICT

**RETURN.** Gate 1 fails: bare ground over 10 m, unowned ground, edges, landmarks, bus stops and walk times. Gate 2
averages 3.22, with edges at 2 and has a reason, filled and serves the game at 3.

Fix defects 1 to 6 first. They are what keeps the town from its plan. Defects 7 and 8 need either a fix or a recorded
decision.

## Previous rounds

Read after the scores above were written and filed; nothing above was changed.

Sources: rollout1-K, rollout1-L, rollout1-M, rollout1-N and round1 to round6 summaries. I did not open street-pass-B.

| From | Defect | Now |
| --- | --- | --- |
| L7, M seam, N6 | Generic tan cubes beside the new blocks; the seam east of Pell | **Fixed.** All 21 blocks are built from the plan, and no generic box appears in any view |
| K5, L8 | Floating slab on the air horizon | **Fixed** (air cameras clipped at 850 m, floating_slab.txt) |
| K5 | South and north-east edges read as a flat plane that stops at a line | **Still present**, and now the main edge defect (my defects 4, 5 and 9): woods without trees, no Tanner Hill, a flat embankment |
| K4 | Linden closes on a blank grey shed | **Fixed.** town_core_n2w now ends on houses climbing the hill |
| L5, N7 | Street views close on fog, not on landmarks | **Partly fixed.** The steeple closes Garrow north (town_depot_north) and the stack closes Mill west (town_core_nw). Court and Pell south close on water-tower copies, and Garrow south on nothing (my defects 2 and 3) |
| M1, N5 | Spotless sidewalks, no kerb cuts | **Fixed.** Stains, cracks, patches, grass in the joints and kerb cuts (town_core_nw, town_flats_w1, door_diner_door) |
| M2, N1 | Alleys ruler-straight, one width, nothing at the end | **Partly fixed.** The surfaces now differ by alley (patched asphalt, a gravel crown, dirt ruts) and the shoulders are ragged (alley_pilot, alley_flats_w1). Most still fade into fog with nothing closing them (alley_core_nw, alley_east_2) |
| K1, L1, M3, N3 | Schoolyard a flat black plane | **Still present.** town_flats_w2 and its over-the-fence view are still a dark, near-featureless plane with faint lines |
| M4, N4 | Identical scrub cones spread evenly over lawn | **Still present** (my defect 10) |
| N11 | Faceted shrub repeated | **Still present** (town_pilot, left foreground) |
| M7, N9 | Camera inside a parked car | **Fixed.** Cameras now slide or step clear of cars (town.txt) |
| K2, L2 | flats_w2 had no usable camera | **Fixed** |
| L3 | No alley views | **Fixed.** 19 alley cameras |
| L4 | Flats yards thin | **Fixed** as far as the alley views show: garages, sheds, coops and wash lines on the alleys |
| L6 | Mill Street rows boxy, one parapet height | **Partly fixed.** town_core_nw and pilot after/24 show varied heights; the fronts are still flat slabs |
| M8 | No view of Spring Street | **Still present.** No camera stands on Spring Street |
| M9 | Dirt ruts render as glossy blue-black streaks | **Still present** (alley_east_2, alley_depot_north) |
| K6 | Court reads as a 500 m ruler | **Unchanged.** layers.md breaks that range on purpose; not re-scored |
| K3, K7, M5, M6, N2, N12 | Front-yard kit, one type per face, house turns, Flats west against Flats east | Not separately assessed in this round |
| N8 | Slivers on retaining-wall tops | Not visible in town_pilot; otherwise not checked |
| round6 "left for the roll-out" | Placeholder stock kinds in the rail yards | **Still present** (alley_rail_3, my defect 14) |
