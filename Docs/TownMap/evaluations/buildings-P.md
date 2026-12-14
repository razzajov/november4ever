JOB: town map / whole built town after the buildings pass (commit 7b41ba3, branch claude/project-thread-geg8x1; HEAD 85e819c only deletes warmup.jpg). The pass covers back doors on six places, the works family of industrial buildings, depth on St. Brigid's and Dale's garage front.

EVALUATOR: P, working alone. I scored every gate-1 check and every rubric row before reading any earlier evaluation. I did not change any score after reading them.

DATE: 2026-12-13

EVIDENCE:
- Docs/TownMap/town-buildings/: all 64 fixed-camera shots, each looked at in full. That is 3 town_air_, 30 town_<block> (28 blocks plus flats_w2_over_the_fence; loose_edge has no shot), 20 alley_ and 11 outer_. Also town.txt, verify.txt, simcli.txt and warnings.txt.
- Docs/Architecture/works/: reading.md, works.txt, works_row and plain_row, works_00, 00_back, 02 and 06, and the in-town shots town_03_lot_037, town_07_lot_216, town_12_lot_253, town_bus_depot and town_warehouse.
- Docs/Architecture/st_brigids/: reading.md and church_corner, church_side, church_door and church_far.
- Docs/Architecture/garage/: reading.md, garage_street and garage_corner.
- Docs/BackDoors/: all six 34_ yard shots, plus the diner, library and flats_tyler 35_ inside shots.
- Data: Docs/Town/harlan_mills.json (back_doors, areas, stats, edges), Docs/Town/walk_times.txt.
- Pegs: Docs/TownMap/pegs/_board.jpg and 07_johnsonburg-mill-ends-street.jpg.
- Game hour: town.txt does not state one. All shots are the same flat overcast day. There are no dusk or night shots.
- **Limit:** I cannot run Unity. This is judged from stills and data. Nothing here was seen in motion or at walking pace, and I could not check that the same seed gives the same building.

VERDICT: **return.** The average is 33 / 9 = **3.67**, below the pass line of 4. Filled is 3, and it must be 4.

---

## Gate 1: hard checks

| Check | Result | Evidence |
| --- | --- | --- |
| Builds; verify passes | PASS | verify.txt: RESULT: PASS. 2,658 meshes, NavMesh built in 4.5 s. |
| Simulation unaffected | PASS | simcli.txt: 427 passed, 0 failed. |
| Every anchor present and reachable | PASS | 217 anchors, all ok or reachable. end_lowell needs 2 legs (7.4 min). |
| Back doors work | PASS | All 6 report ok, with in-to-out 11 to 23 m and out-to-alley within plan. Keyed ones say what the way round costs (41 to 288 m). The annex's in-to-out is 23.0 m against 12.2 m straight, nearly double. Worth a look, but it is not a fail. |
| Doors and footprints unmoved | PASS (as reported) | verify: 25 doors, 11 entrances, 10 enterable places. Anchor positions match the plan's keep list. |
| Console warnings | PASS with note | warnings.txt: one fence piece on a street was dropped (lot_057 near 242, 261). It is harmless, but the lots file is wrong there. |
| Every square metre is a lot, street or named open space | PASS | stats.unowned_m2 = 0. 40 named open grounds. |
| Bare ground over 10 m | PASS with note | bare_worst_m is 25.1 m at (203, -270), an empty lot dated as a loss. Working yards are at most 11.4 m. At eye level the schoolyard (town_flats_w2_over_the_fence) and the mill forecourt (outer_substation) are huge flat asphalt planes. They are named, but they read as bare. |
| Landmarks close a street view | PASS | outer_mill_street_west (stack, dead centre), outer_court_south (waterworks), outer_pell_south (salt shed), outer_garrow_south (tannery chimney), outer_ridge_church. Weakest: outer_garrow_north_spire, where the spire is a faint grey sliver in fog beside a pole. |
| Each side ends differently | PASS | West: mill, river and coal piles (town_air_from_south_west). South: tannery, waterworks and salt shed. East: fenced fields and Corbin Road (outer_east_fields, town_loose_orchard). North: ridge woods and cemetery (town_air_from_north). |
| Triangle budgets, works | PASS | works.txt: 650 to 1,300 per seed, inside 600 to 2,500. |
| Triangle budget, St. Brigid's and Dale's | NOT EVIDENCED | No measured count for either. The readings only claim "up to 6,000" and "about 400". |
| Works: ten seeds, no two alike, one type | PASS | works_row: sawtooth, barrel, monitor, gable, brick and tin, offices on 3 of 10. |
| Same seed gives the same building | NOT EVIDENCED | Cannot run. |
| Windows and doors set back | FAIL on the backs | The six Mill Street backs (34_back_diner, hardware, laundromat, library, annex and flats_tyler yards) show windows as flush black cards. Black slanted parallelograms hang off them, which read as broken shadow or decal geometry, not reveals. works_00 has flat, untextured white doors. |
| Nothing floats; no gaps | NOTE | Three props read as floating at eye level: the corrugated box on thin legs in town_loose_mill_west, the clapboard slab on legs in town_rail_1 (probably semi-trailers) and the black box on one post in outer_under_overpass (a billboard back). None is a geometry gap, but each reads as one. |
| Night: windows light, signs work | NOT EVIDENCED | No dusk or night shots. |
| Repetition within sight of itself | FAIL | Same alley kit in 14 of 20 alley shots: twin gravel ruts with a grass spine, a pole in the left third, a board fence and a garage (e.g. alley_core_n2w, alley_flats_w1, alley_flats_e1, alley_library_block, alley_laurel_top, alley_rail_2, alley_rail_3). Same back-door kit on 5 of 6 backs. Same tuft prop in rows (town_east_3, alley_east_3). |
| Life on the street | FAIL (not built) | No person in any of the 64 shots. Only parked cars. Noted, not scored. |
| Dead-straight lines | NOTE | town_air_from_south_east: the town's south and east perimeter roads are ruler-straight for well over 250 m against a flat ploughed field. |

---

## Gate 2: rubric (town-map part 9)

| Dimension | Score | Why, with shots |
| --- | --- | --- |
| Has a reason | 4 | Marks trace to layers. The six back doors each have a sentence and a keyed rule in harlan_mills.json ("propped open with a brick for the dryer heat", "the dead Corolla"). The works have a story line and are placed on the rail side and west end only (town_rail_2, town_loose_depot, town_bus_depot). The tannery, waterworks and salt shed end the south streets for a reason. Shot for shot, a few things have no evident cause: the floating-looking trailers, and the asphalt plain in front of the school. |
| True to the pegs | 3 | At eye level it is a plausible rust-belt town: porches, poles, wires and fog (town_flats_e1, town_pilot, town_core_n2e). Beside the pegs it is not the same place. The pegs are valley towns hemmed by wooded hills, with a dense, piped, many-volumed mill (peg 07). Here the town sits on open rolling ground with big flat fields (town_air_from_south_east), and the mill is one clean brick box and a stack (town_air_from_south_west). The works sheds have none of the rust streaks or patching their own reading cites from pegs 07 and 10 (works_02, works_06, town_12_lot_253). |
| Learnable | 4 | Mill Street west closes on the stack (outer_mill_street_west). Garrow north rises to the steeple (outer_ridge_church, church_far). The water tower is on the ridge (town_air_from_south_east). The rail side reads as its own place, with corrugated sheds, gravel and the bus yard (town_loose_depot, outer_depot_road_south). I can give directions without the map. |
| Filled | 3 | The data is full (unowned 0 m2; 2,748 things in yards). At eye level the middles are "filled by pattern", the rubric's 3. Alley after alley is the same garage, board fence, chain link, pole and ruts kit (alley_core_n2w, alley_flats_w1, alley_flats_e1, alley_library_block, alley_rail_2, alley_rail_3). The east blocks are tree-and-tuft fields (alley_east_3, town_east_3). The schoolyard is a near-empty asphalt plain (town_flats_w2_over_the_fence). Real variety exists (tyres, trampoline and slide in town_flats_e2; wash line in town_library_block; Kessler's yard in alley_kessler_closed_end), but it is seasoning on a repeated base. |
| Distinct districts | 4 | Core: brick and buff two-to-three-storey shops (town_core_nw, outer_mill_street_west). Flats: frame porches (town_pilot, town_flats_e1). Rail: corrugated and block works on gravel with trailers (town_rail_2, town_loose_depot, garage_street). Ridge: iron fences, stone church, bigger houses (town_laurel_top, town_loose_tower_lane). Flats west and Flats east are still hard to tell apart (town_flats_w1 against town_flats_e1). |
| Edges | 4 | Each side ends differently (see gate 1). It loses a point to the eye-level edge material. The far tree walls are flat grey cones (town_loose_lowell, outer_pell_south, outer_court_south). The east farm field is fenced with chain link and barbed wire like a works yard (outer_east_fields, town_loose_orchard). |
| Shows its losses | 4 | Loss clusters east of Pell, as the plan says: 31 of 59 lots vacant, with stumps, scrub and an empty lot beside a dumpster (town_east_2, town_east_3, alley_east_3). Boarded windows (town_depot_north, alley_orchard_low). FOR RENT in Mill Street. The tannery ruin (outer_garrow_south). The paint-ghost HOTEL ROOMS BY THE WEEK on a works side (works_00_back, garage_street). It falls short of 5 because the industrial buildings, the thing that lost most, look newly built. |
| Works at eye level | 3 | Streets are believable, and some views close well (outer_mill_street_west, outer_ridge_church, alley_kessler_closed_end). Against that, the shot-level defects:<br>• Four fixed cameras look into a pole or sign post (town_rail_2, town_loose_furnace, outer_east_fields, outer_ridge_church).<br>• The Mill Street backs, now the face of the back-door routes, are flat boxes with black window cards and black slanted artifacts (34_back_* yards, alley_core_nw right side).<br>• Floating-looking props (town_loose_mill_west, town_rail_1, outer_under_overpass).<br>• Alleys are straight tunnels to fog. |
| Serves the game | 4 | The back doors make route choice a choice about people. Tyler can take the flats' back stair and Lamplight Alley to the diner's staff door without passing a Mill Street window. Elena can leave by the library's staff door down Library Lane. Without keys the way round is 107 to 288 m (verify.txt). walk_times.txt traces public and back routes for the top trips. It falls short of 5 because no shot shows anyone, so who-sees-whom is only on paper. |

**Average: (4+3+4+3+4+4+4+3+4) / 9 = 33 / 9 = 3.67.** Nothing is below 3. Has a reason and serves the game are 4; **filled is 3, below the required 4.** It fails on the average and on filled.

### The new buildings, judged on their own (architecture playbook part 9; informs the town scores)

- **Works:** a real improvement on the plain boxes (plain_row against works_row).
  - Varied tops: sawtooth, barrel, monitor, gable.
  - Roll-door hoods, block offices on aprons, bollards, piers and arched heads on brick (works_06).
  - Back plainer than the front (works_00_back).
  - Fails "lived in": no rust runs, no patched sheets in another colour, no bricked-up arch that reads at distance, spotless walls. The reading promises all of these.
  - works_00's doors and sawtooth glazing are flat white, which reads as missing material.
  - The shape test passes: covered in grey, they are still sheds.
  - The question I could not answer: town_03_lot_037 shows a siding wall with a hole through it and sky through a notch in the top. Either the camera is inside a shell, or the wall is a skin with no building behind it. It needs checking.
- **St. Brigid's:**
  - Real depth: buttresses with weatherings, a deep portal reveal, hood moulds and water staining under every course (church_door, church_corner).
  - The best-built object in the town, and it closes Garrow (church_far).
  - The tower barely stands forward of the nave (the reading says 0.6 m). From the street the front reads as one flat plane with a spire on top (outer_ridge_church).
  - The time layers (1950s steps, notice board) are small.
- **Dale's:**
  - A believable 1950s garage: stepped false front, piers, canopy, office glass with a car on the lift inside, the old pump and the tyres (garage_corner).
  - Clean stucco with a single foot band of grime. The oil, slush and rust the reading names barely show.
- **Back doors:**
  - Function is good (verify).
  - The look is one kit stamped six times: grey steel door, black hood with a lamp, a balcony fire escape, a dumpster or three bins (34_back_annex, _library, _laundromat, _hardware, _diner).
  - The walls behind are flush boxes with black window cards and black slanted shapes.
  - Inside, the flats_tyler shot (35_back_flats_tyler_inside) is a camera jammed against a door leaf. It shows nothing.

### Jov's question: flat, boxy, too straight, too neat?

**Yes, in three places.**
- **Boxy and flat:** the Mill Street backs that the back doors now send the player past (34_ shots, alley_core_nw), and the core rows' flat one-height parapets (outer_mill_street_west).
- **Too neat:** the works sheds look delivered yesterday. Every back yard is the same arrangement.
- **Too straight:** the alleys and the perimeter roads (town_air_from_south_east).

The streets of houses and the church would not draw those words.

### The three questions

1. **"Point at any bend, gap or block. Why is it like that?"**
   - The empty lots east of Pell: losses after the second shutdown (stats.loss_events).
   - The tannery chimney at Garrow's south end: L-era industry, burned.
   - The trailer yard by the crossing: the plan's rail closures.
   - The one I cannot answer from the shots: the schoolyard's 50 m of bare asphalt with almost nothing on it.
2. **"Close the map. Draw the town."**
   - River, mill, stack and rail yard on the west.
   - Mill Street running east from the mill gates through the brick core, the Lamplight in the middle and the library opposite.
   - Garrow and Court running south through the Flats to Furnace Street, ending at the tannery and the waterworks. Pell running south to the salt shed.
   - North, the hill up to Linden, the park, then Ridge with St. Brigid's and the water tower.
   - East, emptying blocks, then fields and Corbin Road out.
   - I can sketch it.
3. **"Two locals who know each other: Tyler and Elena."**
   - Tyler lives in the Garrow Street flats (-86, 6.5) and works the diner fryer, 44 m east on Mill Street's north side. Elena lives at (84, -6.5) and works at the library, 40 m west on the south side.
   - They meet on Mill Street: the bus shelter (16.6, 4.7) and the Wash-O-Mat are between them, and both use the bus.
   - Tyler can avoid her by going out his back stair to Lamplight Alley and in at the diner's staff door (back way 1.0 to 1.9 min). Elena can avoid the diner's window by leaving the library by the staff door to Library Lane.

---

## What must change to pass, ranked

1. **Break the alley kit (Filled; Works at eye level).**
   - Where: 14 of 20 alley_ shots, worst in alley_core_n2w, alley_flats_w1, alley_flats_e1, alley_library_block, alley_rail_2 and alley_rail_3.
   - Fix: give each alley its own surface and its own dominant back by district and layer:
     - Core: brick and asphalt, loading bays, a garage row.
     - Company Flats: cinders, coal sheds, a shared wash line.
     - East: grassed-over ruts, gaps where garages went.
     - Rail: ballast and stock.
   - Move the pole off a fixed lateral slot. Allow a bend, a width change or a closing building on at least half the alleys.
2. **Rebuild the six Mill Street backs, the faces the back doors were built for (Works at eye level; gate 1 set-back and repetition).**
   - Where: 34_back_diner_yard, 34_back_hardware_yard, 34_back_laundromat_yard, 34_back_library_yard, 34_back_annex_yard, 34_back_flats_tyler_yard, and the right side of alley_core_nw.
   - Fix:
     - Remove the black slanted parallelograms. They are a geometry or decal bug.
     - Set the back windows into the wall (10 to 25 cm).
     - Give each back its own lean-to, stair, coal hatch, AC unit, bricked opening or grease drum, as its own sentence in harlan_mills.json already says.
     - Do not repeat the balcony and hood kit on more than two of the six.
     - Reshoot 35_back_flats_tyler_inside so it shows the passage, not a door leaf.
3. **Age the works and Dale's (True to the pegs; Shows its losses).**
   - Where: works_02, works_06, town_12_lot_253, town_bus_depot, town_loose_depot, garage_street.
   - Fix: deliver what the works reading lists:
     - Rust runs from every eave and fixing.
     - Sheets replaced in the other colour.
     - A bricked arch in different brick.
     - Weeds to the wall.
     - Oil and slush on Dale's apron and foot.
   - Give works_00's doors and glazing a material.
   - Check town_03_lot_037's see-through wall.
4. **Fill the schoolyard and the other asphalt plains (Filled; bare at eye level).**
   - Where: town_flats_w2_over_the_fence, town_flats_w2, outer_substation.
   - Fix: the school building is a flat box behind 50 m of near-empty tarmac. Add what the plan says the yard has, scaled so it reads in fog:
     - Painted games and a hoop.
     - A portable.
     - Parked cars and the bus bay.
     - A broken fence gap.
     - Cracks with weeds.
   - Give the mill forecourt stock, pallets and trucks.
5. **Reframe the blocked cameras, and give the street something alive (Works at eye level).**
   - Where: town_rail_2 (sign post dead centre), town_loose_furnace (pole), outer_east_fields (pole), outer_ridge_church (lamp post across the church).
   - Fix: slide each camera 2 to 3 m along the walk.
   - Separately, the town has no people. Life on the street is a gate-1 check that this round cannot pass.
6. **Ground the floating-looking props.**
   - Where: town_loose_mill_west, town_rail_1, outer_under_overpass.
   - Fix: give the trailers wheels and a dolly in contact with the ground, and the billboard two legs and a frame. Or drop the props to the ground.
7. **Edge materials (Edges).**
   - Where: town_loose_lowell, outer_pell_south, outer_court_south, outer_east_fields.
   - Fix:
     - Replace the flat cone tree-walls with the river-woods and ridge-woods tree kit.
     - Fence the Kraus fields with farm wire and posts, not works chain link and barbed wire.
     - Give the flat ploughed plane in town_air_from_south_east some fall and hedgerows.
8. **Reduce the tuft prop in rows.**
   - Where: town_east_3, alley_east_3, alley_pilot, the foot of the flats_w2 fence.
   - Fix: cluster tufts along fences and foundations only.
9. **Fix the lots-file fence on the street** (lot_057 near 242, 261; warnings.txt).

**Best thing:** St. Brigid's. Buttresses, deep portal, hood moulds and water staining that follows the courses (church_corner, church_door). From Garrow Street it closes the view up the hill (church_far, outer_ridge_church). It is the one building in town whose shape alone is a real building. Close second: the back-door data, where every door has a who, a why and a measured cost of going round.

---

## Previous round (read after scoring; scores unchanged)

Compared with rollout1-K, L, M, N and round6-summary:

- **Fixed:**
  - flats_w2 now has a working camera (two shots), and the school has a building. Earlier, K and L both had no picture.
  - Linden Street (town_core_n2w) no longer closes on a grey industrial shed (K defect 4).
  - The floating slab and straight ground-plane edge on the air horizons are gone. Hills and woods now ring the views (town_air_from_north, town_air_from_south_west; K defect 5, L defect 8).
  - Sidewalks now carry cracks, stains and patches (town_core_ne, town_laurel_top; M defect 1).
  - Alley and back views exist for every generated block (L defect 3).
  - Spring Street and the other blocks now have alley shots.
- **Still there:**
  - The schoolyard as a flat black plane (M defect 3; L defect 1). Now it can be seen, and it is still bare.
  - Alleys as straight tunnels to fog (M defect 2). The ruts are no longer ruler-straight, but the alley line and kit still are.
  - The repeated tuft prop in rows (M defect 4).
  - Blue-black glossy ruts (M defect 9; alley_flats_e2, alley_east_2).
  - Boxy one-height core parapets (L defect 6; outer_mill_street_west, alley_core_nw).
  - Flats west and Flats east hard to tell apart (K defect 7).
  - The straight perimeter roads from the air (K defect 6, in spirit).
  - No people (noted by every round).
- **New this round:**
  - The repeated back-door kit, and the black slanted artifacts on the back walls (34_ shots).
  - Works sheds with no wear despite their reading.
  - Untextured doors and glazing on works_00.
  - A possible see-through wall at lot_037.
  - Four cameras framed on a pole or post.
  - Floating-looking trailers and billboard.
  - The lot_057 fence warning.
  - The flats_tyler inside shot facing a door leaf.

Previous averages were 3.78 (K) and 3.56 (L, M, N). This round is 3.67, about level. The buildings pass added real depth to the church and real variety to the industrial edge. But it brought the backs into view without making them worth seeing, and that is what holds Filled and Works at eye level at 3.
