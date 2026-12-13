# Town shortfall, round 4: evaluator X

```
JOB: town map / Harlan Mills, the whole town as built (shortfall pass, round 4)
     branch claude/project-thread-n9mpf2, HEAD ffcb65b, changes 0e75b97..ffcb65b
EVALUATOR: X, working alone. shortfall-W.md was not looked for or read.
VERDICT: escalate. The numbers pass (average 4.11, nothing below 4). See "Verdict" for the one reason.
```

**How this was judged.** From stills and data only. I cannot run Unity, so I took no shots of my own
(EVALUATION.md principle 5 is not met: these are the maker's fixed cameras and the maker's render) and saw
nothing in motion. A thing that is in the data but in no still gets no credit at eye level, and I say so where
it matters. The fog is the game's art target: I judged whether things read at the distance a walker meets
them, and marked nothing down for far things being soft. Gate 1, the three questions and every rubric score
were fixed before I opened any earlier evaluation. The "Previous round" section was added afterwards and
changed no score.

## EVIDENCE

- All 102 stills in `Docs/TownMap/town-shortfall/`, each opened in full with the Read tool: 3 aerials,
  35 street shots (`town_*`), 20 alley shots, 22 edge and landmark shots (`outer_*`), 20 close views
  (`close_*`, seven of them the new `close_loss_*`), `works_town_00_lot_002` and `35_back_flats_tyler_inside`
  (an interior, not judged). Three were also cropped and enlarged: the mill gate, the forecourt, the Rexall gap.
- Camera and hour: the fixed cameras listed in `town.txt`, eye height about 1.7 m on most, 16:30 on a weekday
  in November, overcast, fog.
- `town.txt`, `verify.txt` (RESULT: PASS, 217 anchors, 6 back doors, 457 vehicles on tyre contacts, widest gap
  4.7 cm), `simcli.txt` (601 passed, 0 failed), `warnings.txt` (none).
- Data, queried with python: `Docs/Town/harlan_mills.json` (areas and their features, lines, edges, lots, loss
  events, stats, privacy ladder, grain differences) and `Assets/StreamingAssets/Data/town/harlan_mills_lots.json`
  (lots and their items, ground covers, fences, area dressing, street things, alley things);
  `Docs/Town/walk_times.txt`; the game layout `Assets/StreamingAssets/Data/town/harlan_mills.json`;
  `Assets/Town/Runtime/TownAreas.cs` for which area kinds are drawn.
- Notes: `layers.md`, `needs.md`, `reading.md`, `street-pass.md`. Pegs: `pegs.md`, `_board.jpg`, peg 07 at full
  size. `Docs/Town/harlan_mills_map.png`.
- Changes: `git log --first-parent 0e75b97..ffcb65b` (20 commits; round 4 is a74bb71 and ffcb65b).

## GATE 1: hard checks (town-map.md part 8)

| # | Check | Result | Evidence |
| --- | --- | --- | --- |
| 1 | `needs.md`, `reading.md` (measured, towns named), `layers.md` exist | pass | All three present; reading measures Johnsonburg, Tyrone and Westernport with Luke |
| 2 | Skeleton redrawable from memory | pass | Question 2 below |
| 3 | Every bend, jog, dead end and gap tagged with its layer | pass (data) | Streets, alleys and lots carry `layer`; all 65 empty lots carry `event`, `lost_year`, `was`, `evidence` |
| 4 | Every square metre is a lot, a street or a named open space | pass (data) | `stats.unowned_m2` = 0 (the plan's count, not recomputed) |
| 5 | No bare ground over 10 m outside named open spaces | pass on a reading | 0 lived-in lots open by more than 10 m. 28 empty lots (worst 25.1 m at 203, -270) and 12 working yards (worst 11.4 m) are, each with an `open_ground` note. As built the empty lots are under grass, goldenrod and regrowth, not bare (`town_east_3`, `close_loss_never`). At eye level four named spaces are still plain for 15 m or more: defects 4 and 6 |
| 6 | Each landmark closes a street view | pass | 11 of 11 in `stats.views`. Seen: stack (`outer_mill_street_west`, `outer_mill_gate`), steeple (`outer_garrow_north_spire`, `town_depot_north`, `outer_ridge_church`), tannery chimney (`town_flats_w1`, `outer_garrow_south`), waterworks (`outer_court_south`, `town_flats_e2`), salt shed (`outer_pell_south`, `town_east_3`), water tower (`town_water_tower_alder`, faint and right for 330 m of fog). The war memorial is not visible in `town_war_memorial_court` (300 m off, fog); the hay barn is in no still |
| 7 | Districts differ in at least four grain settings | pass | `grain_differences`: 6 to 8 for every pair |
| 8 | Each side ends differently | pass | West river and wooded far bank; north ridge woods and bypass; east fields; south gardens, salt shed, branch bank, Tanner Hill. All four in stills |
| 9 | Ten trips traced; walk times in range | pass | `walk_times.txt`: longest 959 m, daily trips 0.3 to 4.9 min, "Problems: none" |
| 10 | Public and back route for the main pairs | pass | 11 walked trips have both; the bus trip has none by design |
| 11 | Every privacy rung in every district | pass (data) | 2 to 5 entries on every rung of all four districts. As built, two hidden rungs are undressed: defect 4 |
| 12 | Trees and ground as layers | pass | 9,996 trees with kind, size and reason; 72 ground records |
| 13 | Before and after, one-block close-up | pass | `Docs/Town/review/before_after_map.png`, `before_after_pilot_block.png` |
| 14 | Project: anchors, Mill Street, bus stops, walks within 15 percent, simulation | pass | Verify PASS; walks -11 to +14 percent; SimCli 601 of 601; no warnings. I did not rerun `plan_town.py` (it writes files) |
| 15 | Mill Street lot widths agreed with the shop-front thread | pass (carried) | `pilot/mill-street-lots.md`; not rechecked against that thread |
| + | Vehicles on their wheels (asked for) | pass | Wheel check in `verify.txt`; seen in all ten vehicle close views |

Gate 1 passes. Two notes for the lead, outside part 8:

- `layers.md` itself calls the long straight streets "the second range this plan breaks". The playbook allows
  one. Both long runs are closed at both ends at eye level, so I did not mark it down.
- Repetition (EVALUATION.md's gate 1 example, the same prop within sight of itself) fails on the emptied lots:
  defect 3.

## The three questions

1. **"Point at any bend, gap or block. Why is it like that?"** Mill Street bends 8 degrees at the crossing
   because the mill's survey met the turnpike's. Tanner and Ash jog 8 m at Pell because the 1926 addition was
   staked from another pin. West Furnace swings 20 degrees to reach a road that was already there. Kessler
   Alley ends on a board gate with a house behind it (`alley_kessler_closed_end`). The gap in Ridge Avenue's
   south side is the Voss house, burned 1987. None answers "to look less regular". Pass. The same question put
   to some of this round's dressing gets a wrong answer rather than no answer: "why are there front steps and a
   mailbox on a lot the flood cleared in 1972?", "why are there house steps where a three-floor furniture store
   stood?". The honest answer is "one kit for every lost lot". That is why "has a reason" is 4.
2. **"Close the map. Draw the town."** The river runs south down the west side under a wooded bank; the dam is
   above the mill, the mill and its stack fill the ground between river and tracks, the rail yard fans north
   under the bypass. Mill Street runs east from the mill gate over the crossing, through the Core past the
   Lamplight, the shelter and the library, and leaves as Corbin Road past the last streetlight into Kraus's
   fields. Garrow, Court and Pell cross it: north uphill to the steeple, the war memorial and park, and the
   water tower, with Ridge Avenue along the shelf and woods behind; south downhill through Tanner, Ash and
   Furnace to the tannery chimney, the waterworks and the salt shed, then the branch bank and Tanner Hill. East
   of Pell the streets jog and thin out to Lowell. West is work, north is up and money, south is down, east is
   the way out. Drawn without the map. Pass.
3. **"Two locals who know each other."** Tyler and Elena. Tyler's door is on the north side of Mill Street at
   x -86, 44 m west of the Lamplight. Elena's is on the south side at x 84, 40 m east of the library. Between
   the two doors are the Wash-O-Mat, the shelter (Tyler stands there at 16:30) and the library bench: that is
   where they meet by accident. Tyler avoids her by the back stair, the back lot and Lamplight Alley to the
   diner's kitchen door (145 m against 72 m, fenced from the street: `alley_core_nw`). Elena avoids the
   Lamplight's window by the staff door, the passage behind the S&L and Court Street (217 m against 86 m).
   Pass.

## GATE 2: rubric (town-map.md part 9)

| Row | Score | Why |
| --- | --- | --- |
| **Has a reason** | **4** | In the plan any mark traces to a layer, and the street shows it: Garrow ends on the tannery (`outer_garrow_south`), Court on the waterworks (`outer_court_south`), Sexton's Lane runs under the bypass bank (`alley_depot_north`), the siding has trees in it and one boxcar (`outer_substation`, `outer_mill_forecourt`). The round 3 contradictions are gone: the mill is shut and the dam is on the plan's line. Held at 4 by built marks that contradict their own lot's history (the 1972 flood lots and the furniture store lot wear the house-loss kit: `close_loss_flood`, `close_loss_walk`) and by plan marks that are not built (the Hollis gateposts, the Voss cellar and terraces, everything under the bypass). Listed under "Where the build contradicts the plan" |
| **True to the pegs** | **4** | Same world as the street pegs: brick row and wires (`town_core_nw` against peg 06), porches close to the road with a tower and a hill closing the view (`outer_garrow_north_spire`, `outer_court_south` against peg 08), ballast, rail and scrub (`close_car_on_blocks`, `town_rail_1` against peg 10), paved gaps on the main street. Peg 07, the mill over the end of the street, is the generic version: blank halls and a blank slab wall where the peg has pipe bridges, signs and a gate (`outer_mill_gate`). Clean concrete walks run beside gravel alleys (`alley_core_ne`, `alley_core_n2w`, `alley_core_n2e`, `alley_pilot`), which no peg has |
| **Learnable** | **5** | One spine, three cross streets, each end closed by its own thing, each direction meaning something. The stills confirm the landmarks stand where the skeleton says. I could give a stranger directions without the map |
| **Filled** | **4** | Lived-in ground is someone's and differently used: wash line (`town_library_block`, `town_war_memorial_court`), trampoline and slide (`town_flats_e2`), FIREWOOD (`close_hipped_flats_e1`), camper (`alley_pilot`), lumber racks over the fence (`alley_rail_2`, `alley_depot_north`). The schoolyard reads as one (`town_schoolyard_court`). Held at 4 by named open ground that is a plain plane at eye level: under the bypass (`outer_under_bypass`), the overlook (`outer_overlook_view`), the car park (`outer_mill_forecourt`), the bottoms (`outer_pell_south`), the flood plain (`town_air_from_south_west`) |
| **Distinct districts** | **4** | Core brick and patched asphalt backs; company doubles with cinder alleys; the thinned 1920s east; sheds, ballast and barbed wire; Ridge iron fences and broken carriage lanes. Alleys are told apart in one glance (`alley_core_nw`, `alley_flats_w1`, `alley_east_3`, `alley_laurel_top`, `alley_rail_3`). Not 5: mid-block house streets north of Mill Street and in the Flats differ mainly by trees (`town_core_n2e` against `town_flats_e1` and `town_library_block`) |
| **Edges** | **4** | Four different, believable ends: wooded far bank over black water (`outer_far_bank`), ridge woods (`town_loose_ridge`), verge, wire, hedgerow and the streetlights stopping (`town_loose_orchard`, `close_farm_fence_2`, `outer_lowell_north`), gardens, salt shed, bank and hill (`outer_tanner_hill`, `outer_pell_south`). The floating strip and the hard-edged canopy cards of round 3 are gone. Held at 4 by the dam, which is the west edge's one object and does not read as falling water (`outer_river_weir`), by plough furrows drawn on both sides of the field fence (`outer_east_fields`, `town_loose_lowell`, `close_farm_fence_1`), and by the flood plain, still a plane and in no eye-level still |
| **Shows its losses** | **4** | What, where and roughly when now read on the house lots: a sooted chimney over a cellar hole (`close_loss_fire`), a brick-filled cellar and a mailbox (`close_loss_cellar`), the borough's DEMOLISHED 2003 board on a graded lot (`close_loss_teardown`), FOR SALE DARROW REALTY and a foundation lip (`close_loss_foreclosure`), survey stakes and a hay bale (`close_loss_never`). Regrowth is thin and sized by the years (`town_east_3`, `alley_east_3`). The mill reads shut: boarded hut, empty asphalt, saplings through it, trees in the siding. Not 5: the same steps with the same rail stand on 44 of 65 lots; the flood and the store lots are told wrongly; the mill gate is a blank wall with nothing on it that says whose it was or when; the Rexall gap shows a van between two walls (`town_rexall_gap`); the Voss lot is a mown slope (`outer_overlook_view`) |
| **Works at eye level** | **4** | Views close (stack, steeple, chimney, waterworks, salt shed, water tower, the house across the end of Kessler Alley). Fences, gaps and slopes reveal and hide (`alley_depot_north`, `town_flats_w2_over_the_fence`, `close_car_slope`, `outer_mill_fence_hole`). Streets, alleys and yards are at 4 to 5. The frames that fail are the special places: the gate (`outer_mill_gate`), the dam (`outer_river_weir`), under the bypass (`outer_under_bypass`), the overlook, the slab hedges and walls (`town_park_block`, `outer_church_steps_view`, `outer_footbridge`) |
| **Serves the game** | **4** | Eleven trips have a street way and a back way with who sees you; six back doors are built and four keyed (41 to 308 m round without a key); the Core's backs are fenced from the street, the Flats' are open to the yards; sixteen locals stand where 16:30 puts them. Not 5: the places `needs.md` names for private talk are the least built. Under the bypass (Wes) is a mown slope with no couch, fire or mattress; the overlook has no cellar, terraces or readable bench; the seat and path below the dam are in the data and in no still; the back lot's Corolla is behind the fence in `town_tyler_back_lot`. Nothing was seen in play |

**Sum 37, average 4.11.** Nothing below 4. Has a reason 4, filled 4, serves the game 4. The pass line is met on
the numbers.

### The attention points, answered directly

- **The closed mill.** It now reads as shut, which it did not last round. *Gate:* a continuous grey slab wall
  across the end of Mill Street, a boarded block hut, the stack behind. The chained gates are one chain-link
  panel about a metre wide, hidden behind a utility pole on the street's centre line; no chain, no setts, no
  flagpole and no company name can be made out (`outer_mill_gate`, enlarged). *Car park:* empty asphalt with
  cracks, saplings with sumac heads, a shelter, the boxcar on the siding. Right in kind, thin in frame: no bay
  lines, light or vehicles are visible in `outer_mill_forecourt`, though the data has five `faded_bays`, a
  `light_mast`, a pickup, a box truck and a car on flats. *Fence:* chain-link and barbed wire along the tracks,
  sagging, with a trodden gap by the footbridge (`outer_mill_fence_hole`): good. The rest of the perimeter is
  the same unbroken slab (`outer_substation`, `works_town_00_lot_002`).
- **Harlan's dam and the river.** On the plan's line now. The pond above is flat and black and the far bank is
  the best backdrop in the set (`outer_far_bank`). The fall itself is a flat white strip, and the white water is
  about sixty crisp pure-white triangles lying on the pool like scraps of paper (`outer_river_weir`). No rock
  ledge shows. The bank path and seat are not in frame; a blank concrete wall is.
- **Emptied lots.** They read as lost houses, and from the walk. They differ by what took them at the second
  look: chimney and char, brick fill, big trees, a borough board, a for-sale board, stakes and hay. At the
  first look six of the seven share one object, the same grey steps with the same rust rail on the right.
- **Alleys.** The best thing in the town. Twenty stills, five surfaces, no cars in the tracks.
- **Back yards.** Good. They say who lives there.
- **Schoolyard.** Reads as a schoolyard: court, hoops, four-square, flag, bike rack, portable, staff cars, a
  child running.
- **Edges.** Each side differs and none ends on a line.
- **Vehicles.** All on their wheels, on slopes too (`close_car_slope`, `close_box_truck`). They read as real:
  pickup, box truck, camper on blocks, cargo trailer, yellow bus, old wrecker, bare car on blocks. The
  "backhoe" is a wheel loader with outriggers and no digging arm, and a van stands nose-on against it
  (`close_backhoe`). A thin dark loop hangs under every model.

### Where the build contradicts the plan

| Place | The plan says | Built |
| --- | --- | --- |
| Mill gate (`edges`, `gate_square`, `mill_office`) | "The chained gates of the paper mill in their little square"; setts, a flagpole; the office "two storeys of yellow brick, clock stopped, windows boarded" | A slab wall across the street with a 1 m mesh panel; no setts or flagpole readable; no yellow brick office in `outer_mill_gate` |
| Flood lots lot_395 to lot_398 | 1972; "a gatepost with the flood's high-water mark", "no trace of a cellar", "a hollow that holds water every spring" | Front steps with a rail and a mailbox post on all four; a fenced cellar hole on lot_397 and lot_398; no gatepost (`close_loss_flood`) |
| Furniture store lot_321 (snow roof, 2001) | Three floors on Mill Street; "the back wall still standing, a hoarding on the street", rubble | House front steps and a mailbox post added; the plan's two rubble items dropped (`close_loss_walk`) |
| Hollis house lot_460 | "Stone gateposts and a carriage step" (`layers.md` and the plan's items) | Carriage step, steps, mailbox post; no gateposts in the built items |
| The overlook | "The Voss house's cellar hole and stone front steps", three stone terrace walls, "the garden gone to sumac", the Rotary's bench | A mown slope with a path and a pole (`outer_overlook_view`). The game layout carries the area with no features, and `TownAreas.cs` draws nothing for kind `open` |
| Under the bypass | A corduroy couch, a fire ring, a mattress and trolley, a pier "sprayed to head height" | A mown grass slope and bare piers (`outer_under_bypass`, `close_backhoe`). No `area_dress` for `under_bypass` |
| `town.txt` captions | The mill is shut | `outer_mill_gate` is still captioned "guard hut, barrier and light mast" and `outer_mill_forecourt` "the shift's cars, the forklift". The pictures are right; the captions are stale |

### Pilot question

"Jov has rejected rebuilt work for being flat, boxy, too straight and too neat. Would this be rejected for the
same reasons?"

On the streets, in the alleys and yards: no. In six frames: probably yes.
- **Flat:** the dam (`outer_river_weir`), the car park (`outer_mill_forecourt`), under the bypass
  (`outer_under_bypass`), the overlook (`outer_overlook_view`).
- **Boxy:** the gate wall (`outer_mill_gate`), the footbridge as a solid black wedge (`outer_footbridge`), the
  green slabs at the top of the church steps (`outer_church_steps_view`).
- **Too straight and too neat:** the park's 60 m slab hedge (`town_park_block`).

Six of 102, but two of them are the mill gate and the dam, which are the town's reason for being.

## COMPARED WITH GOLD

No whole town has been promoted; this would be it. Against the pilot block (`town_pilot`, `alley_pilot`):
**equal** on house streets, yards and alleys; **better** on the emptied lots than anything before; **worse** at
the mill gate, the dam and the two hidden places. Against the pegs: equal to pegs 06, 08 and 10; the generic
version of peg 07.

## DEFECTS, ranked by score gain

1. **The mill gate is a blank wall.** *Shows its losses to 5, true to the pegs and eye level toward 5, serves
   the game (Nadia's run ends here).*
   Where: the west end of Mill Street, x -322 to -326, z -10 to 4 (`outer_mill_gate`).
   Fix: build what `gate_square`, `mill_office` and `edges` already say. Two see-through mesh leaf gates about
   6 m wide in all, between brick piers on the street's centre line, with a chain and padlock big enough to
   see at 15 m and the company's name on a board or arch. Setts in the square as their own material. The bare
   flagpole in the middle. The yellow brick office with its stopped clock beside the gate. Because the gates
   are mesh, the yard and the stack's foot show through them. Move the utility pole 3 m off the centre line, or
   the camera 2 m, so the stack closes the street cleanly. Correct the two captions in `town.txt`.

2. **The dam does not read as falling water.** *Edges to 5, eye level and pegs toward 5.*
   Where: `lines.weir`, (-450, 83) to (-389, 77) (`outer_river_weir`).
   Fix: remove the white triangles. Give the fall a stone face: two or three courses of blocks with dark
   joints, the crest line broken where stones are gone. Put grey-white foam as a ragged band at the foot and a
   few long faint streaks fading within 8 m downstream. Show the ledge as rock slabs at the east end. Lower or
   break the mill's river wall where the path meets it, and re-aim the still so the seat and path are in it.

3. **One kit on the emptied lots, against the plan on six of them.** *Shows its losses to 5, has a reason to 5.*
   Where: `front_steps` on 44 of 65 empty lots, 33 of them with another within 30 m, 39 with the same rail;
   `mailbox_post` on 22. Lots 395 to 398, 321 and 460 as in the table above (`close_loss_flood`,
   `close_loss_walk`, and compare `close_loss_cellar`, `close_loss_teardown`, `close_loss_foreclosure`).
   Fix, in `build_lots.py`: emit the plan's own items first (gatepost, flood hollow, rubble, back wall) and add
   kit items only where the event allows them. No steps, mailbox or cellar on `flood_1972`; no house kit on
   core lots. Make four step variants (two, three and four risers; rail left, right, bent flat or gone; one
   cracked and tipped) and fail the run if two neighbouring lost lots share one.

4. **The two hidden places are not built.** *Serves the game to 5, filled to 5.*
   Where: under the bypass by Sexton's Lane, about (-200, 185) (`outer_under_bypass`); the overlook, cellar at
   (184 to 200, 252 to 263) (`outer_overlook_view`); Tyler's back lot (`town_tyler_back_lot`).
   Fix: carry each area's `features` from the plan into `area_dress` (the kinds `fire_ring` and `mattress`
   already exist in `YardThings.cs`). Under the deck: bare dirt and cinder where no rain falls, the couch
   facing the tracks, the fire ring, the mattress and trolley, sprayed names on pier 1. On the overlook: the
   cellar hole and stone steps, three stone terrace walls down the bank, sumac clumps, rough grass in place of
   lawn, the bench at the lip. Re-aim `town_tyler_back_lot` from inside the gate so the Corolla is in it. In
   the same frame as the bypass: lot_003's paving has a saw-tooth edge against the dirt, and a thin ramp
   ribbon with black dashes hangs in the sky top centre; drape the first on the ground and give the second
   piers and a parapet.

5. **Slab hedges, walls and the footbridge.** *Eye level and true to the pegs toward 5.*
   Where: the park hedge along Linden (`town_park_block`); the two green slabs at the top of the church steps
   (`outer_church_steps_view`); the mill's perimeter wall (`outer_substation`, `outer_mill_forecourt`,
   `works_town_00_lot_002`); the footbridge (`outer_footbridge`, `outer_mill_fence_hole`); folded-sheet hedges
   on Turnpike Alley and Lamplight Alley (`alley_east_1`, `alley_core_nw`).
   Fix: use the lumped hedge already on house lots (`close_hipped_east_2`), with gaps and uneven height. Mill
   wall as corrugated sheets on posts every 3 m, some leaning, one gone, rust streaks and weeds at the foot.
   Footbridge as an open steel stair with lattice sides and a handrail.

6. **The car park does not show its own dressing.** *Filled toward 5.* Where: `outer_mill_forecourt`. Raise the
   contrast of the bay lines to "nearly gone", not gone; stand the lit mast in the lot; put weeds along the
   cracks; take a second still from the lot's Mill Street corner so the three vehicles are in it.

7. **Concrete walks beside gravel alleys.** *True to the pegs toward 5.* Where: Kessler, Cherry, Plum and Annex
   Alleys (`alley_core_ne`, `alley_core_n2w`, `alley_core_n2e`, `alley_pilot`). Keep garage aprons and gate
   pads; remove the runs between them or break them into odd slabs.

8. **The Rexall gap still cannot be read from the bench.** Where: lot_143 and lot_148 (`town_rexall_gap`): a
   van between two brown walls. Paint the stair scar, floor lines and a faded sign on the wall that faces the
   gap, and bring the hoarding to the sidewalk line.

9. **Plough on both sides of the field fence; tufts in rows.** Where: east of Lowell (`outer_east_fields`,
   `town_loose_lowell`, `close_farm_fence_1`); the unsold lots (`close_loss_never`, tufts on stepped rows).
   Stand the fence on the edge of the ploughed ground; jitter the tufts.

10. **Vehicles and repeats.**
    - A dark loop hangs under every vehicle between the axles (`close_car_slope`, `close_pickup`,
      `close_box_truck`, `close_camper`, `close_school_bus`, `close_tow_truck`, `close_utility_trailer`).
      Remove the stray piece.
    - The van at (-183.5, 175.3) stands with no gap against the loader at (-179.9, 177.0) in lot_003
      (`close_backhoe`, `outer_under_bypass`). Move it 2 m.
    - The loader is called a backhoe and has no digging arm. Rename it or add the arm.
    - The yellow pickup with red rust blotches is in `town_core_n2e`, `town_depot_north`, `town_rail_2`,
      `town_war_memorial_court`, `town_schoolyard_court`, `close_loss_flood`, `alley_rail_1`. The red van is in
      `outer_ridge_church`, `outer_ridge_from_core`, `close_loss_cellar`, `close_loss_foreclosure`,
      `town_loose_tower_lane`, `town_rexall_gap`. Keep rust to sills and arches; no model and paint twice
      inside 60 m.

11. **Shots that miss or spoil their subject.** `close_loss_fire` is taken from inside a parked car (a red and
    a black sliver cross the frame). A pole stands on the landmark's line in `outer_mill_gate` and
    `outer_garrow_south`. `works_town_00_lot_002` is a wall across the frame. `outer_church_steps_view` is
    taken from behind the hedge, not from the top step. No still shows the flood plain, the ball field, the ash
    tip or the Ash Street gap at eye level.

12. **Small things, located.** A trunk passes through the eave at the west mouth of Slag Alley
    (`alley_flats_e1`, top left). Cracks drawn as zigzag scribbles (`alley_core_ne`, `alley_pilot`,
    `alley_orchard_low`). Gravel uses stones a hand across (`town_rail_1`, `alley_core_ne`). Sleepers too far
    apart, and laid on bare asphalt with no ballast on the mill siding (`outer_substation`). Orange flat
    patches at fence feet (`alley_flats_w1`, `town_schoolyard_court`). White dashes along kerb tops
    (`close_camper`, `town_loose_furnace`). A ruler-straight 1 m grass strip beside the mainline
    (`town_rail_1`). A row of white bollards on the road's edge on Hill Lane (`town_loose_hill_lane`).

## BEST THING

The emptied lots told by event, from the sidewalk. The borough's board and three steps on a graded lot
(`close_loss_teardown`), and the chimney still standing sooted over its cellar with the neighbour's garage and
boat on the same ground (`close_loss_fire`): each says what stood there, what took it and when, in one glance,
and each comes straight from the lot's line in the plan. That is the method to copy for the gate, the dam and
the two hidden places: read the plan's own words for the place and build those, nothing generic. Close second,
again: the alleys.

## VERDICT: escalate

Gate 1 passes. Gate 2 is 4.11 with nothing below 4 and the three required rows at 4, so the numbers pass.

I escalate, not pass, for one reason. This build becomes the gold example, and the pilot question gets "probably
yes" at the two places the town's story starts from: the mill gate is a blank slab wall and the dam is a white
strip with paper triangles. Round 3's fault there was a contradiction (a working mill, a weir in the wrong
place) and that is fixed. What is left is that the plan's own description of each place has still not been
built, and the same is true of the two hidden places the game needs for private talk.

For the lead: defects 1 to 4 are each located, each quotes the plan for its fix, and none needs a design
decision. If they are fixed and about twelve frames retaken (`outer_mill_gate`, `outer_mill_forecourt`,
`outer_river_weir`, `outer_under_bypass`, `outer_overlook_view`, `town_tyler_back_lot`, `close_loss_flood`,
`close_loss_walk`, and one new still each of the Hollis lot, the bank seat, the couch and the gate square), I
would pass it on those frames without another full round. If the lead judges that a town may be gold with
those four places open and listed, the numbers support a pass today.

---

## Previous round

Added after everything above was written. I read `shortfall-U.md` (pass, 4.11) in full and `shortfall-V.md`
(escalate, 4.11) down to its verdict; its own "Previous round" section was cut off in my reading and I did not
need it. Both judged HEAD 7dbb3d9. No score of mine was changed.

### Scores side by side

| Row | U | V | X |
| --- | --- | --- | --- |
| Has a reason | 4 | 4 | 4 |
| True to the pegs | 4 | 4 | 4 |
| Learnable | 5 | 5 | 5 |
| Filled | 4 | 4 | 4 |
| Distinct districts | 4 | 4 | 4 |
| Edges | 4 | 4 | 4 |
| Shows its losses | 3 | 4 | 4 |
| Works at eye level | 4 | 4 | 4 |
| Serves the game | 5 | 4 | 4 |
| Average | 4.11 | 4.11 | 4.11 |

The average has not moved, and the lead should know why. Round 4 fixed what U and V ranked first, and those
fixes are real. No row rose to 5 because each fix stopped at "no longer wrong" and did not reach "built as the
plan describes": the mill is shut but its gate is a wall; the dam is in the right place but drawn with
triangles; the lost lots have evidence but one kit. The rows are held at 4 by different defects than last
round, not the same ones.

### Fixed since U and V

- **The closed mill dressed as a working one** (U 1, V 1). Fixed in substance. The shift's cars, forklift,
  raised barrier and glazed hut are gone; the hut is boarded; the asphalt is empty with saplings through it;
  trees stand in the siding and one boxcar is left (`outer_mill_forecourt`, `outer_substation`,
  `outer_mill_gate`). The van parked at the gate is gone.
- **The weir in the wrong place** (U 3). Fixed: built on `lines.weir`, above the mill, with the flat black pond
  above it (`outer_river_weir`, `outer_far_bank`).
- **Regrowth drawn as old woodland; grass on a grid** (U 2, V 2). Fixed. Regrowth is thin, many-stemmed and
  sized by the years (`town_east_3`, `alley_east_3`); thick trunks are kept for the 1972 flood ground and old
  yard trees. A ground cover per loss event is in the data (burnt grass, block, silt grass, hay, thin dead
  grass) and shows. Evidence stands at the walk. Seven close stills, one per kind of loss, were added as both
  asked.
- **Payphones and newspaper boxes on every street** (U 4). Fixed: 4 payphones and 3 newspaper boxes in the
  data, down from 33 and 38.
- **A vehicle in the tracks of nearly every alley** (U 4, V 5). Fixed: no alley lists a parked car in its lane,
  and none shows in the twenty alley stills (Kessler keeps its truck at the far end).
- **The strip floating over the field east of Lowell; the raised strip across Kraus's field** (U 6, V 4).
  Fixed (`outer_east_fields`, `outer_lowell_north`): trunks and posts stand whole.
- **Canopy cards with straight edges** (U 8, V 4). Fixed: crowns are ragged and soft (`town_loose_ridge`,
  `outer_far_bank`).
- **Twelve identical trailers in a rank** (U 7, V 9). Fixed: six, mixed, askew (`town_loose_mill_west`).
- **The pickup across a front walk on lot_090** (U 8, V 8). Fixed in the data: lot_090 has no vehicle; 8 were
  left out on steep banks. The still was dropped.
- **Voss's corner on Garrow with no fence** (V 6). Fixed: a board fence (`town_depot_north`, left).
- **The gardens as one brown rectangle** (U 5). Partly fixed: plots, bean poles, sheds and a scarecrow are in
  `area_dress` and the first three show (`outer_tanner_hill`).
- **Missing cameras** (U 9). Eight of nine added: water tower, war memorial, overlook, church steps, under the
  bypass, footbridge, fence hole, back lot. Two of them show what is missing rather than what is there
  (defects 4 and 11).

### Still there

- **The gate has no gates, setts or flagpole, and a pole stands on the stack's line** (V 1, last two bullets).
  The commit says they were built; they do not read in `outer_mill_gate`. My defect 1.
- **The dam does not read as water falling** (V 3). The cause changed from painted bays to white triangles.
  My defect 2.
- **The Rexall wall's ghost stair cannot be read** (U 2, V 10). My defect 8.
- **The flood plain, the ball field and the bottoms as plain planes** (U 5). No `area_dress` for `flood_plain`,
  `ball_field` or `south_meadow`; `town_air_from_south_west` and the foreground of `outer_pell_south` are
  unchanged in kind.
- **The park's ruler hedge** (U 8, V 11). My defect 5.
- **The blotch-rust pickup and the red van in many frames** (U 7, V 7). The commit says the rust was toned
  down; it is still the loudest thing in seven frames. My defect 10.
- **The loop under every vehicle** (V 11). My defect 10.
- **The trunk through the eave on Slag Alley; zigzag cracks; hand-sized gravel; wide sleepers; orange patches
  at fence feet; the bypass deck as a thin slab over Depot Road** (U 8, V 11). All unchanged
  (`alley_flats_e1`, `alley_core_ne`, `town_rail_1`, `alley_flats_w1`, `outer_under_overpass`).
- **`works_town_00_lot_002` is a wall across the frame** (U, V 11).
- **Bare gravel in front of Pruitt Salvage** (V 6) (`town_rail_3`, right).
- **The couch under the bypass in no still** (U 9). Now known to be because it is not built.

### New this round

- **One kit of steps, rail and mailbox on the emptied lots**, including the 1972 flood lots and the furniture
  store, against the plan (my defect 3). It came with this round's rule that "the evidence stands within 3 m
  of the walk". U's note that round 3 had "59 kinds of thing on 65 lots; no shared kit" no longer holds at the
  kerb.
- **White triangles on the dam's pool** (my defect 2). Came with rebuilding the weir.
- **The new cameras show that the overlook and under the bypass are undressed** (my defect 4). The gap is old;
  the evidence is new.
- **Saw-tooth paving edge on lot_003 and a ramp ribbon in the sky** (`outer_under_bypass`).
- **Green slabs either side of the walk at the top of the church steps** (`outer_church_steps_view`).
- **`close_loss_fire` taken from inside a car.**
- **Concrete walks beside the Core's gravel alleys** (my defect 7). Probably not new; not raised before.
- **Stale captions in `town.txt`** for the gate and forecourt stills.

### What this says about the loop

U wrote that two of round 3's worst marks were evaluators' fixes built against the plan, and asked that every
fix be checked against the plan. Round 4 did that, and it worked: nothing built this round contradicts
`layers.md` in kind. The remaining fault is the mirror of it. The plan already describes the gate, the dam,
the overlook, the ground under the bypass and each flood lot in a sentence or more, and the build made a
generic version beside those sentences. The check to add to the run is the one the lost lots half have: for
every area and lot, each item and feature the plan names is either built or listed as left out with a reason,
and the run fails otherwise.
