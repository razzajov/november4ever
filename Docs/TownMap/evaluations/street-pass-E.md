```
JOB: town map / Harlan Mills, whole town from the plan's own streets (street pass), evaluator E
```

## EVIDENCE

Unity runs on another machine, so I could not take new shots. Everything below is judged from the shots, logs and data committed at 7f0144e (taken at 3025693). This is a limit: principle 5 of EVALUATION.md (the evaluator takes its own shots) is not met, and nothing was seen in motion or at night.

- Shots I looked at (daytime fog, player-height cameras as logged in `Docs/TownMap/town/town.txt`): `town_air_from_south_west`, `town_air_from_south_east`, `town_air_from_north`; `town_core_nw`, `town_core_ne`, `town_core_n2w`, `town_pilot`, `town_library_block`, `town_flats_w1`, `town_flats_w2`, `town_flats_e2`, `town_east_1`, `town_east_2`, `town_east_3`, `town_orchard_hill`, `town_laurel_top`, `town_depot_north`, `town_park_block`, `town_rail_1`, `town_rail_2`, `town_rail_3`, `town_loose_mill_west`, `town_loose_furnace`, `town_loose_depot`, `town_loose_ridge`; `alley_core_nw`, `alley_flats_w1`, `alley_east_2`, `alley_kessler_closed_end`, `alley_rail_2`; `outer_east_fields`, `outer_court_south`, `outer_mill_street_west`, `outer_under_overpass`, `outer_garrow_north_spire`, `outer_ridge_church`, `outer_lowell_north`, `outer_substation`, `outer_pell_south`, `outer_depot_road_south`; `far_landmarks_crops`.
- Plan picture `Docs/Town/harlan_mills_map.png`; pegs `Docs/TownMap/pegs/_board.jpg` (Johnsonburg, Tyrone, Westernport).
- Logs: `verify.txt`, `build25_checks.txt`, `simcli.txt`, `console.txt`, `warnings.txt`, `Docs/Town/walk_times.txt`. Old walks: `git show dab175d:Docs/TownMap/town/verify.txt`, compared with my own script.
- My own data checks, on `Assets/StreamingAssets/Data/town/harlan_mills_lots.json` and the game layout: unowned ground inside the block rects, and the largest empty circle in every lived-in lot (buildings, yard items, and trees at canopy radius 4 / 2.2 / 1.2 m for big / small / scrub count as cover; 0.5 m raster).
- No `visual-refs/_verdicts/` folder exists, so there was no calibration against Jov's past verdicts. That is a second limit.

## GATE 1: hard checks (part 8)

| Check | Result | Notes |
| --- | --- | --- |
| needs.md, reading.md (towns named, measured), layers.md exist | pass | Johnsonburg, Tyrone and Westernport are measured, and each mark is tied to a layer. |
| Skeleton can be redrawn from memory | pass | See question 2. |
| Every bend, jog, dead end and gap tagged with a layer | pass (plan) | `layer` in the plan; layers.md lists each mark added later. |
| Every square metre a lot, street or named open space | pass | My check found 36 m² of unowned ground inside the 30 block rects, all in slivers of under 20 m². |
| No bare ground over 10 m outside named open spaces | **fail by my measure** | The plan reports 0 lived-in house lots open by more than 10 m. My circle test finds 138 of 323 lived-in, non-named lots open by more than 10 m. The worst are lot_216 (22.8 m, Pruitt overflow yard), lot_336 (17.5 m, widow's lot at about (-5,-249)), lot_100 (17.5 m, Ridge, (90,238)) and lot_203 (17.0 m, (57.5,-252)). The plan's test counts a birdbath or flower bed as breaking a circle. Ground with only a birdbath in its middle is still bare at eye level. Empty lots (28 open on purpose) are left out of this count. |
| Each landmark closes at least one street view (sight line drawn) | **partial** | The steeple closes Garrow north (`town_depot_north`, `outer_garrow_north_spire`). The tannery chimney closes Garrow south (`town_flats_w1`). The waterworks closes Court south (`town_flats_e2`, `outer_court_south`). The salt shed closes Pell south (`outer_pell_south`). **The mill stack does not close Mill Street west** (`outer_mill_street_west`, `far_landmarks_crops` left). The plan puts it at (-372, 0), on Mill Street's axis, 0.0° off. The generator puts it at the mill rect's `xMax-9, yMin+109` (`TownAreas.cs` `Mill()`), so it ignores the layout's `stack` field. build25_checks.txt itself says it stands 58 m south of the line and barely shows. |
| Each district differs in at least four grain settings | pass | `grain_differences` gives 6 to 8. The shots agree: brick Core, frame Flats, iron fences and big trees on the Ridge, sheds on the rail side. |
| Each side ends differently | pass | West: mill and river. North: woods and bypass. East: fields. South: embankment and Tanner Hill. |
| Ten most travelled trips traced; walk times in range | pass | `walk_times.txt` |
| Important pairs have a public and a back route | **fail in the build** | The plan traces back routes, but trips 1, 2, 3, 4 and 6 leave by `back_door_diner`, `back_door_laundromat`, `back_door_hardware` and `back_door_library`. None of those exists in the game layout (`places[].doors` has only the front doors), and `sl_passage` is not in the game data. In play, every Core back route starts on Mill Street. |
| Every rung of the privacy ladder in every district | pass (plan) | All four rungs are named in the data. Under the bypass, the alleys and the closed alley ends are visible in shots. |
| Trees and ground surfaces drawn as layers | pass | |
| Before and after at one scale, plus a one-block close-up | pass | `pilot/before`, `pilot/after` |
| plan_town.py clean; keep_anchors unmoved | pass | Keep anchors moved 0.0 m from dab175d (my check). |
| Bus stops unmoved | pass | stop_depot 0.9 m; the others 0.0 m. |
| Named places keep street, side and order | not fully verifiable | Church 45 m, rectory 43 m, Pruitt house 48 m and salvage gate 52 m all moved from dab175d. They follow the plan's moved streets, which the job allows. |
| Walk times between named places within 15 percent | **fail (narrow)** | Measured from the fryer: dales_garage -17%, dales_garage_door -17%, dales_garage_inside -17%, dales_garage_bay and office -16%. Dale's is a named place and the walk is shorter. The street-pass notes accept this, but it is outside the stated line. exit_corbin_road +23% and end_tower_lane -16% are street ends, not places. Only fryer-to-X walks are measured, not every pair. |
| Simulation tests pass | pass | 422 of 422. |
| No console errors | pass | The only errors are 3 Unity licensing lines. One warning: lot_057 fence piece on Ridge Avenue's end, left out. |
| Mill Street lot widths agreed with the shop-front thread | pass | `pilot/mill-street-lots.md` |

Gate 1 is not clean. The missing stack sight line and the missing back doors carry into the rubric. The bare-ground disagreement and the Dale's walk are narrow, but they are real against the letter of part 8.

## GATE 2: rubric (part 9)

| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | 4 | Nearly every mark traces to a layer: Depot Road on the river, the 8° bend at the crossing, the Pell jog, Alder's slant, the contour streets, the losses clustered east of Pell. The rail-side works do not: they are generic boxes, and their placement in the build says nothing about which works they were. |
| True to the pegs | 3 | The Flats and the alleys sit well beside pegs 04 and 08: frame houses, porches, poles, garages on gravel alleys. Peg 07 shows the mill crowding the street. Here the mill, freight sheds and salvage yard are blank brick and corrugated boxes behind long board walls on flat gravel (`town_rail_2`, `town_rail_3`, `outer_substation`, `town_loose_furnace`). The valley sides read as low, far mounds (`town_air_from_south_east`), not the close wooded walls of pegs 01 to 03 and 09. |
| Learnable | 4 | One east-west spine and two north-south ones; river and tracks to the west, hill to the north, fields to the east, hill to the south. Garrow is closed by the steeple and the chimney, Court by the memorial and the waterworks. Mill Street, the spine, has no landmark at its west end, which costs the 5. |
| Filled | 4 | Every piece of ground is owned (36 m² of slivers unowned), and yards are used differently by household: trampoline, swing set, wash lines, garages, sheds. Many lived-in yards are still open lawn wider than 10 m (my count is 138). |
| Distinct districts | 4 | From one view you can tell the brick Core (`town_core_nw`), the frame Flats (`town_pilot`), the Ridge with iron fences and big trees (`town_laurel_top`), the rail side (`town_loose_depot`) and the emptied east (`town_east_3`). The Core's side streets and the Flats overlap somewhat. |
| Edges | 4 | Each side ends differently: mill and river, wooded ridge, fields with farm fence, embankment and Tanner Hill. The east edge at eye level is a wire fence and a flat field fading into fog (`outer_east_fields`), with nothing in the backdrop. |
| Shows its losses | 4 | East of Pell is visibly emptied (`town_east_2`, `town_east_3`, `town_air_from_south_east`). Mill Street has its gaps. The dated loss events in layers.md hold up. Roughly when cannot always be read on the ground at fog distance. |
| Works at eye level | 3 | Garrow, Court, Pell and Ridge views close on something. Alleys have jogs, closed ends and changes of surface (`alley_kessler_closed_end`, `alley_flats_w1`, `alley_east_2`). But the main street's west view ends in grey (`outer_mill_street_west`). The rail side is long, unbroken flat walls (`town_rail_3`: a board wall about 80 m long on bare gravel). `town_rail_1`'s fixed camera faces the blank back of a sign 1 m away. |
| Serves the game | 3 | The Flats have real alley back ways, and the rail edge has its yards. The Core's back routes, which are what needs.md asks for (Tyler's back door, the library staff door, the passage behind the S&L), do not exist in the build. Everyone using the Lamplight, the Wash-O-Mat, Kessler's and the library goes in and out by the Mill Street door. In play, the route choice in the Core is mostly one street. |

Average: 33 / 9 = **3.67**. Nothing is below 3, but the average is under 4, and *serves the game* is under 4.

### The three questions

1. **"Point at any bend, gap or block. Why is it like that?"** The Pell jog is the 1926 addition staked 8 m off. The bend at the crossing is where two surveys met. Alder's slant keeps the old farm lane. The emptied south-east blocks went in the two shutdowns. The east-of-Pell perimeter road and the fenced field are the never-sold 1926 lots. All of these have honest answers. The one I could not answer: why the mill stack stands at the back of the mill and not at the end of Mill Street, where the plan puts it. The answer is "the generator placed it relative to a rectangle", which is the kind of answer the question exists to catch. Most rail-side yards also cannot be told apart at eye level, so their stories stay in the data.
2. **"Close the map. Draw the town."** I can. The river runs north-south on the west with the mill on the dam, and the tracks run beside it. Depot Road follows the tracks. Mill Street runs east from the mill gate across the crossing, through the Core, past the library to the fields. Garrow and Court run north up to Linden, the park and Ridge Avenue: church at the top of Garrow, water tower at the top of Pell and Alder. South of Mill Street the Flats run down to Furnace Street, then the gardens, Tanner Run, the branch embankment and Tanner Hill. Lowell is the east edge. The bypass cuts across the north-west.
3. **"Pick two locals who know each other: Tyler and Elena."** Tyler goes from the Garrow Street flats (-86, 6.5), 44 m along Mill Street's north side, to the Lamplight. Elena lives in the flats beside the library at (84, -6.5) on the south side. They meet at the shelter and bench on Mill Street. Mill Street is the only way between their two ends of the Core, and every errand in between (the Wash-O-Mat, Kessler's, the library) also opens onto it. Avoiding each other should happen through Lamplight Alley and the passage behind the S&L. Lamplight Alley exists and is reached from Garrow or Court, so Tyler can leave home by the alley. But neither the diner's kitchen door nor the library's staff door exists, so at work neither can leave without passing the shop fronts. There is an answer, but in the build it is half an answer.

### Pilot question

**"Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?"**

The housing, no. Houses are turned off square, set back by different amounts, and have porches, additions, yard clutter and mended fences. Alleys have tyre ruts, patches and closed ends. Those views would not be called boxy or neat.

The rail and mill side, the far edges and the Mill Street spine, yes, I think so. The mill is two flat brick boxes with blind window strips. Freight, the bus depot and Dale's are plain extruded sheds. Salvage is a long, square board wall around bare gravel (`town_rail_3`, `town_loose_furnace`). The church is a flat slab with a cone on top (`outer_ridge_church`). The streets are dead straight with uniform kerbs and sidewalks everywhere (`town_core_nw`, `town_east_2`), with the same slab grid and the same streetlight on every street. From the air, the east-of-Pell perimeter road is a ruler-straight right angle lined with evenly parked cars (`town_air_from_south_east`). The rail side is where the town's reason is. Jov would meet it on the walk to the yard gate, and it is the flattest part of the build.

## COMPARED WITH GOLD

There is no promoted gold example for the whole town. Against the pilot block's own shots (`pilot/after`), the town's housing blocks are equal: the yards and alleys carry the pilot's quality outward. The industrial ground and the edges are worse than the pilot: they never got the pilot's lot-by-lot treatment.

## DEFECTS

1. **The mill stack does not close Mill Street west.** Located in `Assets/Town/Runtime/TownAreas.cs`, `Mill()`: the stack is put at `(r.xMax - 9, r.yMin + 109)`. Fix: read the area's `stack` field from the layout (the plan's (-372, 0)) and put the Prism there, so the stack stands on the street's axis. Then re-shoot `outer_mill_street_west` from the Lamplight and the bench. If the mill hall blocks it at that point, move the hall, not the stack, because the plan's view list depends on the stack.
2. **No back doors in the Core.** Located at the diner, laundromat, hardware and library (game layout `places[].doors`), and `sl_passage`, which is absent from the game data. Fix: build the plan's `back_doors` list (a second door in the back wall, a step, a bin and a light) and the S&L passage as an alley segment, then re-run the trips with the game's NavMesh. This is the change that moves *serves the game* to 4. If the architecture thread owns BuildingBuilder, this job cannot pass until that thread lands the back doors.
3. **Rail-side works are blank boxes.** Located at Tri-County Freight and the shed opposite (`town_rail_2`), the bus depot and the trailer on blocks (`town_loose_depot`), Pruitt Salvage (`town_rail_3`, `town_loose_furnace`), and the brown container beside Mill Street west (`town_loose_mill_west`). Fix: give each works its business on the ground as the lots data already says: loading docks, roll doors with dents, a lean-to, stock piled against the walls, a signboard, a break in the fence where the gate is. Replace the salvage yard's continuous board wall with mixed tin, board and chain link panels and stacked wrecks showing above it.
4. **The mill itself is two flat boxes.** Located at the mill hall and the brown building at the end of Mill Street west (`town_air_from_south_west`, `outer_substation`). Fix: break the hall into the plan's building list (each with its own layer): sawtooth or gabled roofs at different heights, a conveyor bridge, a water tower or tank, and the gate house at the street. Peg 07 is the target.
5. **The bare-ground test is too lenient.** Located in `plan_town.py`'s `bare_test` (`stats.bare_test`). Fix: measure the largest circle that touches no building, tree canopy or item larger than about 1 m. Report the lived-in lots over 10 m, such as lot_336 (-5, -249), lot_100 (90, 238) and lot_203 (57.5, -252), and give each a reason (vegetable plot, wood pile, a second tree, an annexed side garden) or accept them in writing as one more range broken.
6. **The `town_rail_1` fixed camera faces the back of a billboard.** Located at (-251, 1.7, -5) on Mill Street west at the crossing. Fix: move the sign off the camera line or move the camera 6 m east. As it stands, the crossing has no usable shot.
7. **The east edge is blank at eye level.** Located at `outer_east_fields`, the end of Mill Street east and the fields beyond Lowell. Fix: put the plan's backdrop on that horizon (Kraus's barn, the pylons, a hedge line, the far ridge) so the fog has a shape to show.
8. **The church is a flat slab.** Located at St. Brigid's (-108, 296), `outer_ridge_church`. Fix: give it depth: a projecting tower base, buttresses, steps that climb the rock bank, side walls with windows. It is the landmark that closes Garrow north, so it is seen often.
9. **Dale's garage walks are 16 to 17 percent shorter.** Located at dales_garage, dales_garage_door, dales_garage_inside, dales_garage_bay and dales_garage_office. Fix: either move Dale's 4 to 5 m north along Depot Road, or have the lead record this as the one accepted break, with the schedule test that shows it harmless.
10. **Every street has the same sidewalk and kerb.** Located on all streets (`town_core_nw`, `town_east_2`, `town_orchard_hill`). Fix: let the district grain set the street surface. The Ridge can have brick or a grass strip with older slabs, the Flats a narrower walk with no strip, and the rail side no sidewalk on one side, a gravel shoulder and broken kerbs.

## BEST THING

The alleys. Each one has its own surface and its own end (`alley_flats_w1`'s tyre ruts, `alley_east_2`'s dirt and grass with big trees, `alley_kessler_closed_end` ending on a gate and a house). Garages, mended fences and wash lines along them follow who lives on the lot. Closing Garrow and Court on a landmark at both ends is also worth keeping and copying.

## VERDICT

**Return.** Nothing is below 3, but the average is 3.67, short of 4. *Serves the game* is 3, below the 4 it needs. Gate 1 also has the missing stack sight line and the missing back routes. The housing and alley work passes. The fixes are the industrial ground, the stack on the street's axis, and the back doors in the Core.

## Previous rounds

I read street-pass-C.md and street-pass-D.md only after the scores, defects and verdict above were written. I did not change the scores. Each status below is judged from this round's evidence at 3025693.

**Fixed**
- Cemetery walks over 15 percent (D1): cemetery is +9% and cemetery_memorial +13%, both within range.
- stop_depot 5.2 m off (C8, D2): now 0.9 m from dab175d.
- Plan hand-edited, not generated (C8): street-pass.md says the stops and mill gate are written into `plan_town.py`. I did not rerun it.
- Rail-side workshops built as houses (C D2): Depot Road now shows corrugated and block sheds (`town_rail_2`, `town_loose_depot`). They are boxy, but they are no longer houses (my defect 3).
- Ash tip as a black hexagon (D6): it is now a group of mounds (`town_air_from_south_west`).
- East edge with field to the kerb (C D3, D7): there is now a grass verge and a farm wire fence (`outer_east_fields`, `outer_lowell_north`). It is still blank beyond (my defect 7).
- Steeple lost in fog (C D4, D12, in part): the spire now reads at 440 m (`outer_garrow_north_spire`, `far_landmarks_crops` right).
- Barbed wire past its post (D9): in `alley_rail_1` the strands now end at the post.

**Partly fixed**
- Mill Street ends in fog (C D4, D12): the stack has a capped fog, but it is in the wrong place, so it still does not close the street (my defect 1). Mill Street east still ends in fog.
- Ridge reads like the Flats (C D6): iron fences, big trees and a greenish slab now set the Ridge apart (`town_laurel_top`, `town_orchard_hill`). Linden (`town_core_n2w`) is still close to the Flats.
- Dead trailers as floating decks (C D7, D5): they are now box trailers on legs (`town_loose_mill_west`, `town_loose_depot`, `outer_under_overpass`). They still read as boxes on stilts, and one blocks the `town_rail_1` camera (my defect 6).
- Long dead-straight board fences (C D12, D8): still 60 to 80 m runs with level tops around salvage and the south yards (`town_rail_3`, `town_loose_furnace`, `town_loose_lowell`). street-pass.md says the board fences are "mended in pieces", but at shot distance they read as one plane (my defect 3).
- Woods as leafy umbrellas (C D10, D13): the near woods are bare trunks now (`town_loose_ridge`, `town_air_from_north`). The far background is still rows of identical grey cones (`outer_court_south`, `outer_pell_south`, `town_loose_lowell`).
- Open ground in lived-in lots (D10): the plan now reports 0. My measure still finds 138 lived-in lots open by more than 10 m (my defect 5).

**Still present**
- No back doors (C D1, D3): none is in the game layout. This is still the deciding defect (my defect 2).
- Walk times outside 15 percent for Dale's (D1): -16 to -17%, accepted only in street-pass.md (my defect 9).
- Gravel inside open doorways (D4): `door_diner_door` still shows cobbled gravel on the diner floor inside the door. I noticed this while checking this list, after scoring. Fix: cut lot ground covers out of every named building's footprint, or carry the interior floor to the threshold.
- One sidewalk everywhere (C D9): the same slab grid and straight kerb on every street except a tint change on the Ridge and asphalt on Depot Road (my defect 10).
- Blank boxes (D8), now mostly on the rail side and the mill (my defects 3 and 4). The school's rear was not re-checked: `town_flats_w2` shows it only through fog and a fence.
- Thin bypass deck (C D11): in `outer_under_overpass` the deck is still a thin beam with no pier in frame.

**Agreement with earlier rounds.** Round D also averaged 3.67 and scored *serves the game* 3, and round C averaged 3.56. Three rounds in a row, the job is held back by the Core's back routes and the industrial ground, not the housing. Under EVALUATION.md ("two returns ends the job"; a pilot that fails twice goes back to the lead), the lead should decide whether the back doors can land in this job or whether the pass line for *serves the game* has to wait on the architecture thread.
