# Evaluation W: town map, shortfall round 4

```
JOB: town-map / Harlan Mills whole town, shortfall round 4 (HEAD ffcb65b, branch claude/project-thread-n9mpf2)
VERDICT: return
AVERAGE: 4.00 (36 / 9). Filled is 3, and the pass line needs 4 there.
```

I could not run Unity. Everything below is judged from the stills in `Docs/TownMap/town-shortfall/` and from the
plan and build data. That breaks principle 5 of `EVALUATION.md` (the evaluator takes its own shots): the shots are
the maker's fixed cameras, so where a camera does not look, I say "not shown" instead of guessing.

Scores were fixed before I opened any earlier evaluation. The "Previous round" section was added afterwards and
no score was changed. I did not look for or read `shortfall-X.md`.

## EVIDENCE

- All 102 stills in `Docs/TownMap/town-shortfall/`, each opened in full (16:30 on a weekday, 16 locals outdoors,
  457 vehicles settled, 30 blocks, per `town.txt`). Plus `town.txt`, `verify.txt`, `simcli.txt`, `warnings.txt`.
- Plan: `Docs/Town/harlan_mills.json`, `Docs/Town/harlan-mills-town-plan.md`, `Docs/Town/walk_times.txt`,
  `Docs/Town/review/skeleton.png`.
- Build data: `Assets/StreamingAssets/Data/town/harlan_mills_lots.json`, queried with python (items counted inside
  each plan area's outline; loss evidence counted per event).
- Build code, read only to confirm what the stills show: `Assets/Town/Runtime/TownAreas.cs`, `Tools/Town/build_lots.py`.
- Pegs: `Docs/TownMap/pegs/` (board, 01, 06, 07). Notes: `layers.md`, `reading.md`, `street-pass.md`, `needs.md`.
- Changes: `git log --first-parent 0e75b97..ffcb65b` (a74bb71 round 4, ffcb65b its evidence).

## GATE 1: hard checks

| # | Check | Result | Evidence |
| --- | --- | --- | --- |
| 1 | `needs.md`, `reading.md`, `layers.md` exist | pass | All three present; `reading.md` has measurements and names its towns. |
| 2 | Skeleton can be redrawn | pass | `Docs/Town/review/skeleton.png`: a cross with a long top, four districts, three tall marks. I redraw it in question 2 below. |
| 3 | Every bend, jog, dead end and gap tagged with a layer | pass | Plan streets, areas and lots carry `layer` and `why`; 14 closed alley ends each have a reason. One tag is wrong in itself (the Rexall fire, defect 4). |
| 4 | Every square metre is a lot, a street or a named open space | pass | Plan stats `unowned_m2: 0`. |
| 5 | No bare ground over 10 m outside named open spaces | pass, with a warning | Plan stats: lived-in house lots 0 over 10 m; 12 working yards (widest 11.4 m) and 28 empty lots (worst 25.1 m), each with an `open_ground` note. I could not measure the built map. The check exempts named open spaces, and that is where the bare ground now is (defect 1). |
| 6 | Each landmark closes a street view | **fail in the build, 10 of 11** | The plan's sight line "Kraus's hay barn, from Mill Street looking east from the bus shelter" closes on nothing: the barn is not built. `close_farm_fence_1` looks west from (293.9, -2.6) straight across the barn's outline (x 258 to 274, z -9 to 4) and shows an empty ploughed field. The other ten closers stand. |
| 7 | Districts differ in at least four grain settings | pass | Plan `grain_differences`: 6 to 8 per pair. |
| 8 | Each side ends differently | pass | 11 plan edges, all different; seen in the stills (rubric row "Edges"). |
| 9 | Ten trips traced, walk times in range | pass | `walk_times.txt`: 12 trips; largest drift +14 % (Sunny's to the footbridge) and -11 % (shelter to St. Brigid's); "Problems: none". |
| 10 | Public route and back route for the key pairs | pass on paper | 12 trips each traced both ways. One back route has lost its cover in the build (the Voss cut, defect 2). |
| 11 | Every privacy rung in every district | pass on paper | Plan `privacy_ladder`. Two of the hidden rung's five places are undressed in the build (defect 1). |
| 12 | Trees and ground as layers | pass | 129 street trees, alley surface by district, ground cover by loss event. |
| 13 | Before and after at one scale, one-block close-up | pass | `Docs/Town/review/before_after_map.png`, `before_after_pilot_block.png`. |
| 14 | Project checks | pass | `verify.txt`: 217 anchors reachable, 6 back doors, RESULT PASS. `simcli.txt`: 601 passed, 0 failed. `warnings.txt`: none. Walk times within 15 %. I did not run `plan_town.py` myself. |
| 15 | Mill Street lot widths agreed with the shop-front thread | pass | `Docs/TownMap/pilot/mill-street-lots.md`: every lot marked as agreeing. |

Gate 1 has one failure (check 6). `EVALUATION.md` says to stop there; I scored the rubric anyway because the job
asked for every row.

## GATE 2: rubric

| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | 4 | Bends, jogs, closed ends and the emptied south-east all trace to a dated layer, but four marks do not: the Rexall fire's two lots stand 54 m apart with Kessler's Hardware between them, the 1972 flood lots carry stoops and cellar holes the plan says are gone, a three-floor furniture store left a house stoop (`close_loss_walk`), and a yard shut since about 2000 is stocked like a going concern (`close_box_truck`). |
| True to the pegs | 4 | `outer_mill_street_west` and `town_pilot` sit comfortably beside pegs 06 and 07 (stack over the row, company doubles), and the alleys match the backs in the board; `outer_river_weir`, `outer_footbridge` and the flat green walls in `town_park_block` are game-map objects. |
| Learnable | 4 | The cross and its closers work at walking distance (stack west in `outer_mill_street_west`, steeple north in `outer_garrow_north_spire`, tannery chimney, waterworks and salt shed south in `outer_garrow_south`, `outer_court_south`, `outer_pell_south`); the east arm has no closer, and the one place meant to show the whole town shows none of it (`outer_overlook_view`). |
| Filled | 3 | The 30 blocks are full and differently used lot by lot (`town_flats_w2_over_the_fence`, `alley_east_3`, `town_rail_3`), but seven named grounds totalling about 41,000 m2 are bare ground with 39 planned features unbuilt (`outer_under_bypass`, `outer_overlook_view`, `close_farm_fence_1`, and by data the wood yard, the Kraus farm, the ball field and the park bank). |
| Distinct districts | 5 | One glance is enough in every street and alley shot: brick fronts over patched asphalt (`town_core_nw`), company doubles over cinder (`town_pilot`, `alley_flats_w1`), hipped foursquares over oiled gravel with thickets (`town_flats_e2`, `alley_east_3`), sheds and ash lanes (`town_rail_3`), Victorians with iron fences, carriage lanes and green-stained walks (`town_core_n2w`, `alley_laurel_top`). |
| Edges | 4 | Each side ends its own way and mostly believably (`town_loose_orchard`, `outer_east_fields`, `outer_tanner_hill`, `outer_pell_south`, `town_loose_ridge`, `outer_under_overpass`, `outer_far_bank`); the west edge's centrepiece, Harlan's dam, reads as white shards on dark glass (`outer_river_weir`), and the east edge has lost its barn and its farm. |
| Shows its losses | 4 | You can see what left, from where and roughly when (`town_air_from_south_east`, `close_loss_teardown` with its 2003 board, `close_loss_foreclosure` with its 2005 sign, `close_loss_fire`, regrowth sized by age), but 44 of 65 empty lots end in the same four-step concrete stoop with one rusted rail, so six events read as one. |
| Works at eye level | 4 | Most street ends close on something and the fences and passages do hide and reveal (`alley_kessler_closed_end`, `town_flats_w2_over_the_fence`, `town_library_block`); the two designed viewpoints fail (`outer_overlook_view`, `outer_church_steps_view`) and the park is met as a ruler-straight green wall (`town_park_block`). |
| Serves the game | 4 | Alleys, closed ends with gates, back doors and 12 traced trips give real choices about who sees you; it stops short of 5 because the places where being unseen matters most are the bare ones (under the bypass, the overlook), the Voss cut is open to Garrow Street, and Tyler's back lot is not shown (`town_tyler_back_lot` is a board fence). |

Average 36 / 9 = 4.00. Nothing below 3. "Has a reason" 4, "serves the game" 4, **"filled" 3**: the pass line is not met.

### The three questions

1. **Point at any bend, gap or block. Why is it like that?** Most answers are honest. Pell Street's jog is the join
   between two surveys (L5). Depot Road bends because it was the road to the depot before there was a grid (L1).
   Furnace Street swings round the works ground (L3). The south-east is empty in a clump because the mill's two
   shutdowns, the 2003 blight grant and Darrow's foreclosures all fell on the same cheap blocks. One answer fails:
   the Rexall gap. The plan says one fire "took the drugstore and the shop beside it in one night", but its two
   lots are lot_143 (x about 80, formerly a photographer's studio) and lot_148 (x about 26, formerly the Corner
   Lunch), 54 m apart with standing buildings between, and neither was the drugstore.
2. **Close the map. Draw the town.** River, mill and mainline down the west side, the stack at the west end of
   Mill Street. Mill Street runs east through the Core to the turnpike. Three north-south streets cross it:
   Garrow (steeple at the top, tannery chimney at the bottom), Court (park gate at the top, waterworks at the
   bottom), Pell and Alder (water tower at the top, salt shed at the bottom). North is the Ridge: church, park,
   tower, cemetery, woods, then the bypass. South is the Flats, falling to Tanner Hill and the branch bank. East
   is Lowell Street, Kraus's fields and Corbin Road leaving. I can draw it.
3. **Two locals who know each other.** Tyler lives over Garrow and Mill; Elena over Pell and Mill. Both go home
   along Mill Street past the Lamplight, the library bench and the bus shelter, and that is where they meet. Tyler
   can avoid her by the back stair, the back lot and Lamplight Alley. Elena can avoid him by the library's staff
   door, Kessler Alley and Alder Road. There is an answer, so this is not the reason for return.

### The pilot question

"Would Jov reject this as flat, boxy, too straight and too neat?" The streets, yards and alleys: no. These
places: yes, on sight. `outer_under_bypass` (a smooth bare bank and gridded piers), `outer_overlook_view` (a bare
slope and a box), `town_park_block` and `outer_church_steps_view` (flat dark-green walls ruled to the horizon),
`outer_river_weir` (boxes for stones), `outer_footbridge` (a blank slab), `outer_mill_gate` (a flat board wall).

## COMPARED WITH GOLD

Against the pegs and the pilot block as it stands inside this build (`town_pilot`, `alley_pilot`). I did not open
the pilot folder's own shots.

- **Equal to the pilot:** the house blocks and their alleys across all five districts. The roll-out did not thin
  out as it spread, which is the usual failure.
- **Better than the pilot:** the vehicles (`close_car_on_blocks`, `close_tow_truck`, `close_camper`,
  `close_school_bus`) and the loss lots as a set.
- **Worse than the pilot:** every named ground that is not a block. The pilot's standard is "this yard is this
  person's". Under the bypass, the overlook, the wood yard, the Kraus farm and the ball field are nobody's.

## DEFECTS, ranked by score gain

**1. Seven named grounds are bare; 39 planned features are not built.** Gain: Filled 3 to 4 or 5, Serves the game
4 to 5, Edges and Learnable (east closer), and gate 1 check 6.

The plan writes each of these places in detail. The build does not read it: `Tools/Town/build_lots.py` exports an
area's `features` for the paper mill only (about lines 2793 to 2803), and `TownAreas.cs` has no builder for the
kinds `waste`, `open` or `ball_field`, and builds `yard` only for the school and the salvage yard.

| Place | Shot | Built now | The plan says |
| --- | --- | --- | --- |
| Under the bypass (1,004 m2) | `outer_under_bypass`, `close_backhoe` | Smooth grass bank, plain piers, 0 items | Brown corduroy couch facing the tracks, fire ring of kerb stones with cans, pier sprayed to head height (RIP DANNY), mattress and IGA trolley |
| Overlook, the burned Voss lot (3,759 m2) | `outer_overlook_view` | Grass slope, gravel path, one box, 2 brambles; no bench in the data | Cellar hole and stone front steps, three terrace walls gone to sumac, the lowest wall on Laurel Street, the Rotary's 1990 bench at the lip |
| Kraus's hay barn (in the east fields) | `close_farm_fence_1` | Ploughed field | Grey boards, roof half down, faded Mail Pouch sign; the closer for Mill Street east |
| Kraus farm (20,920 m2) | `close_farm_fence_2` | Stubble, fence, 30 trees | 1840s brick farmhouse, bank barn with KRAUS in the slates, farmyard with diesel tank and hay wagon |
| Wood yard (9,074 m2) | not shown | 2 trees, 0 items | Gantry crane frozen mid-yard on 90 m rails, three rows of grey pulpwood, bark heap in fireweed, debarker, headgate, scale house |
| Ball field (4,056 m2) | not shown | 0 items | Bent backstop, infield gone to plantain, two benches, the Mill League scoreboard face down |
| Park bank (2,072 m2) | `outer_church_steps_view` | 0 items | (no features listed; give it the rock, steps and scrub the church steps stand on) |

Fix: export `features` for every area in `build_lots.py` and add builders for the missing kinds. Dress under the
bypass on dry bare dirt, not grass (nothing grows under a deck). Add one fixed shot each for the wood yard, the
ball field and the farmyard. Also fix the white van that passes through the loader in `close_backhoe`.

**2. The Voss yard contradicts the plan, and the back route through it is exposed.** Gain: Has a reason 4 to 5,
Serves the game, Shows its losses.

The plan: "Voss Coal and Lumber (closed)", shut the year after the mill, with a 60 m open lumber shed whose blank
back wall on Garrow Street has VOSS painted on it, a weighbridge office with the door kicked in, six sleeper coal
bins, a charred trestle, a 1951 planing mill, nettles, and a hole in the Garrow fence. The back route `voss_cut`
(116 m, used by trips 3 and 9) is unseen "because the lumber shed hides it from Garrow Street". The build
(`close_box_truck`; no shot faces the Garrow side) has none of those buildings. It has four lumber racks, four
pallet stacks, two pipe racks, stone blanks, three coal heaps, drums and a box truck, tagged "the Voss yard's
stock", and one board fence along Garrow from z 128 to 156 only. So a dead yard looks open for business, and from
z 58 to 122 anyone on Garrow Street sees straight across the cut.

Fix: build the shed on its plan outline (x -123 to -111, z 58 to 122) with VOSS on the Garrow wall, the office,
bins, trestle and planing mill; swap the stock for slack, nettles and fallen racking; cut the fence hole; move the
box truck onto level ground or out. Add a fixed shot down the cut and one of the VOSS wall from Garrow Street.

**3. The two designed viewpoints do not deliver, and the park is a flat wall.** Gain: Works at eye level 4 to 5,
Learnable 4 to 5.

- `outer_overlook_view`: the plan promises the stack (632 m), the floodlights (476 m), the tannery chimney (691 m)
  and Tanner Hill (803 m). The still shows the Laurel Street roofs and grey. I do not mark the fog down; the
  plan's claim is what is wrong, since nothing in this build reads past about 330 m. Either give the four tall
  things a far silhouette pass from this one spot, or rewrite the claim to what the fog allows (the Ridge roofs
  stepping down, the Core as shapes, the stack as a ghost) and make the foreground carry the place (defect 1).
- `outer_church_steps_view`: the plan promises the war memorial (91 m), Court Street down to the waterworks, the
  stack and Tanner Hill. The still shows two flat green walls and a path running to a crest that hides the lower
  park, the memorial and the street. No steps or rock are in frame. Lower the crest or raise the head of the
  steps until the memorial and the park gate show, and put the steps in the foreground.
- `town_park_block` and `outer_church_steps_view`: the park boundary is a ruler-straight, flat-topped, dark-green
  slab. Replace it with iron railings on a low stone kerb (it is the Ridge) with a broken, overgrown hedge behind,
  gaps where people cut through.
- `town_war_memorial_court` (300 m) and `outer_ridge_from_core` (176 m) do not show the memorial. No shot shows
  it closing Court Street at any distance. Add a fixed shot from Court at Linden, about 90 m out.

**4. Loss evidence is uniform, and in places against the plan.** Gain: Shows its losses 4 to 5, Has a reason 4 to 5.

- 44 of 65 empty lots carry the identical `front_steps` (four concrete steps, one rusted rail): every lot of the
  1972 flood (4 of 4), both shutdowns (9 of 9, 7 of 7), the blight grant (7 of 7), Darrow (8 of 8), the furnace
  fire (3 of 3) and the side fires (3 of 3). Seen in `close_loss_fire`, `close_loss_cellar`, `close_loss_flood`,
  `close_loss_foreclosure`, `close_loss_teardown`, `close_loss_walk`. Vary it by era and event: two to five
  steps, brick, stone or concrete, rail left, right or gone, steps tipped or half buried; a borough teardown
  takes the steps away; a fire leaves them cracked and black.
- Flood lots (`close_loss_flood`): the plan's evidence is "willows thirty years tall ... and no trace of a
  cellar". The build gives all four a stoop and a mailbox post, and two a cellar hole with a fence. Remove them;
  leave silt, willows and one kerb cut.
- lot_321 (`close_loss_walk`): a three-floor furniture store whose roof came in under snow in 2001 has a house
  stoop and a mailbox post. Give it a shop's remains: a tiled entry, a party-wall scar with floor lines, a sign
  bracket.
- The 1926 lots (`close_loss_never`): the plan says "one hay field under the stakes, cut by Kraus's tenant". The
  still shows stakes and a bale among saplings and unmown clumps. Mow it as one field with the stakes in the
  stubble; no saplings.
- The Rexall fire (`town_rexall_gap`): make the two lots adjoin, or split it into two events with their own
  dates. Put the safe on the lot that was the drugstore. From the library bench the painted wall and the ghost
  stair do not read; enlarge them or move the camera to where a player would stand.
- `close_loss_fire` is spoiled by the lens sitting inside a car; `town.txt` already flags it. Retake.

**5. Harlan's dam, the footbridge and the mill front are game-map objects.** Gain: True to the pegs 4 to 5, Edges 4 to 5.

- `outer_river_weir`: the fall is a flat pale band, the white water is hard-edged white triangles scattered on
  dark water, the stones are boxes, and a plain plank wall fills the foreground. Build a stepped stone face with
  a dark wet sheet over it, one foam strip with a ragged alpha edge along the foot, rounded and half-sunk
  stones, and drop the plank wall to a broken rail.
- `outer_footbridge`, `outer_mill_fence_hole`: the plan says "a steel footbridge over the mainline". The build is
  a dark blank slab wedge. Give it open stair stringers, lattice or mesh sides and a see-through deck edge so
  the sky shows through it. The fence hole reads as a missing panel; curl the mesh back and wear a path to it.
- `outer_mill_gate`: reads shut, but as a flat grey board wall. The plan says "Chained". Hang two leaves of
  gate with a visible chain and padlock, setts under them, the company sign frame with its letters gone.
- `outer_mill_forecourt`: the boxcar's mesh is crumpled and spiky at walking distance. Rebuild or replace it.
- `town.txt` still labels `outer_mill_gate` "guard hut, barrier and light mast" and `outer_mill_forecourt` "time
  clock, the shift's cars, the forklift, the mast". The mill has been shut since 1999; correct the labels.

**6. Repeats within sight of each other.** Gain: holds True to the pegs and eye level at 4.
The same yellow-and-rust pickup is in `town_core_n2e`, `town_depot_north`, `town_rail_2`,
`town_schoolyard_court`, `alley_rail_1` and `close_loss_flood` (red in `town_war_memorial_court`). Cap any one
vehicle skin at one per district and vary colour and rust. Every cinder alley has the same painted rut strips;
vary width, wander and puddles.

**7. Tyler's back lot is hidden and one item short.** `town_tyler_back_lot` shows a board fence. The Corolla, bins
and dumpster are in the code but in no shot, and the plan's wash line is not built. Add the wash line and a shot
from inside the lot. This is one of the first two locals' own places.

**8. Small things, by shot.**
- `alley_core_n2w`, `alley_core_n2e`, `alley_pilot`: clean new concrete strips beside gravel. Stain, crack and break them.
- `alley_flats_e1`: a tree trunk passes through a house eave. Move the tree.
- `town_rail_1`: a straight thin grass ribbon in the ballast. Break it into tufts.
- `town_loose_furnace`: a white line artefact on the kerb edge. `town_loose_hill_lane`: white fence blocks on the asphalt edge.
- `outer_tanner_hill`: the allotments are one dark bed, one bean tepee, one shed, though the data has 22 items. Split into plots with paths.
- `outer_pell_south`: the bottoms in the foreground are smooth flat grass (the south meadow has no dressing). Add rushes, standing water and a tyre.
- `works_town_00_lot_002` (D and R Auto Body): a blank fence and shed over bare gravel. Add the cars waiting on it.
- `close_car_slope`: the car's nose hangs over the kerb. `town_orchard_low`: a man stands in the carriageway.

## BEST THING

The alleys. Twenty-one of them, a different surface in each district, 14 closed ends each with its own reason, and
every one ends on something: a gate and a house in `alley_kessler_closed_end`, a carriage house in
`alley_laurel_top`, salvage stacks in `alley_rail_3`. They are what makes the districts readable in one glance
and what gives the routes a second way home. Keep them as they are and copy their standard ("this ground is
someone's, and you can tell whose") to the named grounds in defect 1.

## VERDICT

**return**

The town's blocks, streets, alleys, districts and losses are at or above the pass line, and the simulation and
walk checks are clean. It is returned for one thing with several faces: the plan's named places outside the
blocks were written but not built. That leaves "filled" at 3, fails one landmark sight line in gate 1, and takes
the dressing out of exactly the places the game needs for being alone or unseen. Defects 1 and 2 are a single
pipeline fix (read every area's `features`) plus builders, and would on my reading lift Filled to 4 or 5 and
close gate 1. Defects 3 to 5 are what stands between 4.0 and a comfortable pass.

---

## Previous round

Added after every score above was written. I could read both `shortfall-U.md` (round 3, pass at 4.11) and
`shortfall-V.md` (round 3, escalate at 4.11), both on HEAD 7dbb3d9. No score was changed.

### Scores side by side

| Dimension | U | V | W |
| --- | --- | --- | --- |
| Has a reason | 4 | 4 | 4 |
| True to the pegs | 4 | 4 | 4 |
| Learnable | 5 | 5 | 4 |
| Filled | 4 | 4 | 3 |
| Distinct districts | 4 | 4 | 5 |
| Edges | 4 | 4 | 4 |
| Shows its losses | 3 | 4 | 4 |
| Works at eye level | 4 | 4 | 4 |
| Serves the game | 5 | 4 | 4 |
| Average | 4.11 | 4.11 | 4.00 |

Why I come out lower on two rows although round 4 fixed a great deal: round 4 added the cameras U asked for
(defect 9: the overlook, the church steps, under the bypass, the footbridge, the fence hole, the back lot), and
those new stills show places that are bare. U and V could not see them and gave no credit or debit; I can, and
I also counted what is built inside each named area. The town did not get worse. More of it is in evidence.

### Fixed since U and V

- **The closed mill dressed as a working one** (U 1, V 1). The shift's cars, forklift, time clock and raised
  barrier are gone. The hut is boarded, sumac comes through the asphalt, the stack stands behind
  (`outer_mill_gate`, `outer_mill_forecourt`, `outer_substation`). Half done: see "still there".
- **The weir in the wrong place** (U 3). Harlan's dam is now on the plan's line above the mill (a74bb71), and it
  no longer reads as painted parking bays.
- **Regrowth as old woodland, one cover on every emptied lot, tufts on a grid** (U 2, V 2). Ground cover now
  goes by event (burnt ground, silt, graded fill, hay), regrowth is sized by years, and I saw no ruled tuft grid.
  The one close shot per event that both asked for exists (`close_loss_fire`, `_cellar`, `_flood`,
  `_foreclosure`, `_never`, `_teardown`, `_walk`). Shows its losses is at 4 with me because of this.
- **A payphone and a newspaper box on nearly every street** (U 4). Now 4 payphones and 3 newspaper boxes in the
  whole town.
- **A vehicle standing in the tracks of nearly every alley** (U 4, V 5). No alley lists a parked car any more
  (0 of 21); vehicles are on pads and in yards, and I noted none in the wheel tracks in the alley stills.
- **The strip floating over the field east of Lowell** (U 6, V 4). Not present in `outer_lowell_north` or
  `outer_east_fields`.
- **The rank of twelve identical trailers** on lot_033 (U 7, V 9). Six in the data now.
- **Bare gravel in front of the salvage yard** (V 6, U "still there"). `town_rail_3` now reads as a stocked
  salvage front with its tow truck.
- **Missing cameras** (U 9). Added: `town_water_tower_alder`, `town_war_memorial_court`, `outer_overlook_view`,
  `outer_church_steps_view`, `outer_under_bypass`, `outer_footbridge`, `outer_mill_fence_hole`,
  `town_tyler_back_lot`. The water tower does close Alder Road, faintly.
- **The pickup across the front walk** on lot_090 (U 8, V 8). The lot lists no vehicle now. The shot
  (`close_car_terrace`) was removed in ffcb65b rather than retaken, so this is fixed by data, not seen.

### Still there

- **The weir does not read as falling water** (V 3, and S and T before). Fourth round named. New form: a flat
  pale band, hard white triangles, box stones (`outer_river_weir`). My defect 5.
- **The mill gate is a flat board wall** (V 1 asked for two chained mesh gates, setts, the flagpole and the
  company board). Shut, but none of those are there (`outer_mill_gate`). My defect 5.
- **The park's ruler-straight green wall** (U 8, V 11, S before) in `town_park_block`, and now also in
  `outer_church_steps_view`. My defect 3.
- **The Rexall wall and ghost stair cannot be read** (U 2, V 10) in `town_rexall_gap`. My defect 4.
- **The yellow pickup with red rust blotches** (U 7, V 7): still in `town_core_n2e`, `town_depot_north`,
  `town_rail_2`, `town_schoolyard_court`, plus `alley_rail_1` and `close_loss_flood`. My defect 6.
- **The bottoms and the gardens as plain planes** (U 5). `south_meadow`, `flood_plain` and `ball_field` still
  have no dressing at all. The allotments now have 4 sheds, 5 sets of bean poles and a scarecrow in the data,
  but `outer_tanner_hill` still shows one dark bed, one tepee and one shed. Part of my defects 1 and 8.
- **The tree through the eave** at the head of Slag Alley (U 8, V 11) in `alley_flats_e1`.
- **`works_town_00_lot_002`** is still a fence and a shed over bare gravel (S, U, V).
- **Three sight lines with no proof** (U gate 1, V evidence): the water tower now has its shot; the war memorial
  has one that does not show it; the hay barn has none because it is not built (my gate 1 check 6).

### New this round

- **The Voss yard stocked as a going concern** (my defect 2). This came from an evaluator's fix. V's defect 6
  asked for "the grey board fence along Garrow with the lath stacks and the coal truck showing over it" at
  z 131 to 150. The build did exactly that (the fence runs z 128 to 156) and stocked the yard. The plan says the
  yard shut the year after the mill and that a 60 m shed, not stock, stands on Garrow. It is the same fault as
  round 3's "day shift's cars", which U and V both traced to an earlier evaluator's fix: a fix written to fill
  a frame, not checked against the plan. I have checked mine: each fix in defects 1, 2, 4 and 5 quotes the
  plan's own words for what belongs there.
- **One stoop on 44 of 65 emptied lots, and steps and cellar holes on the flood lots** (my defect 4). Came with
  the per-event evidence. The events now differ by ground and by one object, and are tied back together by the
  same four concrete steps in every close shot.
- **The dam as white shards** (my defect 5). Came with moving it to the plan's line.
- **The crumpled boxcar** on the forecourt (`outer_mill_forecourt`) and **the van through the loader**
  (`close_backhoe`). Came with clearing and re-dressing those grounds.
- **Stale labels** in `town.txt` for `outer_mill_gate` and `outer_mill_forecourt`, which still describe the
  working mill.
- **Newly visible, almost certainly not new:** the bare overlook, the bare ground under the bypass, the church
  steps view that shows neither steps nor memorial, the footbridge as a slab, the back lot behind a fence, and
  the plan's unbuilt features in the wood yard, the Kraus farm, the ball field and the Voss yard. U and V named
  the lack of stills; neither checked whether the things were built. They are my defect 1 and the reason for
  the return.

### What this says about the loop

Four rounds have each fixed what the last evaluators named, and the worker has done that faithfully. Round 4's
real gap is of a different kind: it is not dressing that is wrong, it is a part of the plan that never reached
the build because the exporter reads the plan's `features` for the paper mill only (the schoolyard, salvage
yard, park and back lot are built from hand-written tables, and the other eight areas with features get
nothing or generic stock). A hard check would catch it for
good: for every plan area, count the features in the plan against the items built inside its outline, and fail
on any area with features and nothing built. I suggest adding that to Verify before the next round.
