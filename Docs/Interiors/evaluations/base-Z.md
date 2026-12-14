# Base interiors, evaluation Z: Wash-O-Mat and Kessler's Hardware (stage 1)

Evaluator Z, independent. Branch `claude/project-thread-geg8x1`; shots from `33fcc5f`. Order of work:

1. I looked at all 37 shots in `Docs/Interiors/base/` (12:00 only), plus `interiors.txt` and `verify.txt`, and wrote down what each building reads as.
2. I read the playbook (`origin/claude/project-thread-83kkdm:Docs/playbooks/interior.md`), then `Docs/Architecture/laundromat/reading.md` and `Docs/Architecture/hardware/reading.md`.
3. I read the code: `BuildingInteriors.cs` (`Room`, `Shell`, `StairHall`, `Laundromat`, `Hardware`, `BackGlass`, `DryerVents`, `BackWindows`), the front bays, `DoorLeaf` and `BackWall` in `BuildingBuilder.cs`, the back dressing and `BackOfPlace` in `TownWild.cs`, the propped flag in `TownDoor.cs`, and the two moods in `daylight.json`.
4. I scored.
5. Only then did I open an earlier evaluation (X), for the format.

Known limits, noted but not penalised twice:

- Doorways and aisles are 1.4 to 1.9 m because the navigation agent has radius 0.5.
- Noon shots only, so night light and the busy and empty hours cannot be judged.
- The thin poles from the washer island's chase to the ceiling, in most Wash-O-Mat shots, were removed after the shots (`d12bc36`). They are not counted.
- `laundromat_back_outside` shows the propped back door shut while `laundromat_back_inside` shows it open. `TownDoor` swings a propped door open over time, so this is the capture, not the building.

## Verdicts

| | Wash-O-Mat | Kessler's Hardware |
| --- | --- | --- |
| A real plan | **4** | **4** |
| One building | **5** | **4** |
| Built in | 5 | 5 |
| Specific | 3 | 4 |
| Light | 4 | 4 |
| Works in play | **4** | **4** |
| Serves the game | 3 | 3 |
| Average | 28/7 = **4.00** | 28/7 = **4.00** |
| Gate (4+ on plan, one building, play) | met | met |
| Nothing below 3 | met | met |
| **Result** | **PASS** (on the line) | **PASS** (on the line) |

Both pass with no margin. A one-point drop anywhere fails either building. The weak dimensions are specific and serves the game at the Wash-O-Mat, and serves the game at Kessler's. Both are stage 2 matters, and stage 2 must lift specific and light to 4.

## What each building reads as (written from the shots, before reading anything)

**Wash-O-Mat.** The ground floor shop of a two-storey red-brick main-street block, with rooms over it reached by a separate brown street door at the right-hand end. It was turned into a coin laundry long ago.

- Shop front: a glass door between two shop windows, with the WASH neon in the right-hand one.
- Inside: a grid tile ceiling with troffers (two dead) and one dark gap where a tile is missing. White tile floor. Exposed red brick on the inside of the front wall, a green west wall and a cream east wall.
- Across the back is a stud wall with dryers set into it, a grey blank panel where one is missing, and a doorless doorway in line with the front door. It leads into a narrow passage with board floor and bare brick, containing the duct header, a water heater with flue, a soap shelf, a back window and the back door.
- On the floor: washers down the west wall, a back-to-back washer island on a curb, a steel folding table with a shelf, chairs under the west window and on the east wall, a red vending machine, a payphone, a corkboard, a radiator under the east window, and a wall box.

From the first inside shot I could say what it was built as (a 1920s shop) and what it is now.

**Kessler's Hardware.** An old main-street hardware store on the ground floor of a two-storey grey-brick block, under a green awning, with a brown street door at the left-hand end for the flat above.

- Plank floor, plaster ceiling with a pale cornice, warm dim light from schoolhouse pendants and strips on chains.
- From the door, two green gondolas frame the walk to a panelled counter across the back. Behind the counter is a wall of small drawers with stock shelves above to the ceiling and a rolling ladder.
- Panelled double doors left of the counter lead into a long, narrow stockroom lined in painted block, with racking, cartons, brooms, a back door to the yard, and a steel desk, filing cabinet and old monitor under a small window at the far end.
- On the floor: a black stove with its flue to the ceiling and an armchair, display platforms in both windows, a pallet of sacks, a red tool chest, and pails hung over the gondolas that read as floating boxes.

It reads as a family hardware store from before the war, with a later stockroom partition.

## "Take out all the furniture. Is it still a real room?"

**Wash-O-Mat: yes.** Without the washers, dryers, chairs, table, carts and vending machine, this is left:

- a brick shop front with a door between two windows, sills, reveals and a cold radiator;
- a stud bulkhead across the back with a row of dryer-sized openings, a plywood blank and a doorless doorway that still has hinges on its jamb;
- the curb and the supply chase of the island;
- a dropped grid ceiling with troffers under the old plaster, with a tile missing and a conduit run;
- the service corridor with its header duct, the risers and four stubs to the vents outside, the water heater, the mop sink and the soap shelf, on old boards against bare brick;
- the stair hall's wall behind the second street door.

That is a laundromat fitted into a 1920s shop, and could be nothing else.

**Kessler's: yes.** Without the gondolas, armchair, tool chest, desk, racking and pallet, this is left:

- the counter with its plinth and brass rule;
- the drawer wall with its rail and rolling ladder;
- the stove on its mat, with its flue through the plaster;
- the panelled partition with framed double doors and the cornice running straight on above it;
- the window platforms, sills and reveals;
- the pendants on rods and the strips on chains;
- the paint wall on the stair hall's partition.

That is a period hardware store. The stockroom without its racking and desk would be a bare 2.9 m by 13.5 m block-lined strip.

## Scores with evidence

### Wash-O-Mat

- **A real plan: 4.** This is the standard taxpayer-block conversion:
  - a dryer bulkhead serviced from a corridor behind it, with the ducts out through the back wall;
  - an island on a curb with its chase;
  - a dropped ceiling under the old plaster;
  - a separate street door and boxed stair for the rooms above.

  The way through is straight: door, aisle, bulkhead doorway, back door (10.5 m in to out against 10.3 m straight, `verify.txt`).

  It is not a 5, for two reasons:
  - The vending machine stands across the face of the last dryer by the stair wall. The last dryer spans about 7.34 to 8.26 m from the west wall, and the machine about 8.05 to 8.85 m, 0.1 m off the bulkhead (`inside_stand`, `inside_ots`). The fit-out was not planned round it.
  - The "private" service corridor is also the public's way to the back door, through a doorless 1.4 m hole on the main aisle. That is plausible but makes the back of house read as a corridor anyone uses.
- **One building: 5.** Inside and outside agree in every shot that can test it:
  - From the street, the stacked dryers, the red vending machine and the chairs show through the WASH window, and the green wall and payphone through the left one (`front`).
  - From inside, the WASH neon reads backwards. The yellow news box and the bin outside are the ones in `front` (`chairs_stand`, `chairs_seat`), and the Annex is across the street from the west window (`chairs_ots`, `machines_stand`).
  - At the back, the lit window is left of the door and the four vent hoods are right of it, outside (`back_outside`). Inside, the window is on the same side, and the header duct runs into the wall where the hoods are (`behind_a`, `behind_b`). Both are drawn from the same `BackGlass` and `DryerVents`.
- **Built in: 5.** The room has a skeleton:
  - in the public room: the bulkhead with its framed doorway and hinges, the plywood blank, the curb and chase, the tile grid with live and dead troffers, the missing tile, the conduit, sills and reveals, the radiator and skirting;
  - in the corridor: the header duct with a riser off every dryer, the stubs, the water heater and flue, the mop sink and the soap shelf.
- **Specific: 3.** The base carries traces of Deb on the table, but they read as a stack of four blue slabs and a red board with a black bar (`table_stand`, `table_seat`). The out-of-order sign on a washer is in no shot. It is a type of business, not these people.
- **Light: 4.** The fittings are marked:
  - four troffers lit and two dead, with the dead panels visible (`inside_stand`, `ots`);
  - one bulb in the corridor;
  - two front windows and one back window.

  The low fill makes walls and upper corners fall away between troffers (`table_stand`, `chairs_ots`). The mood is cold and tired, and faces would read. It is the softest 4 in this table, because the white tile floor still reads evenly bright from the door (`inside_stand`, `inside_ots`).
- **Works in play: 4.** All five anchors are reachable, with aisles of 1.3 m or more. The cameras are clear except at `laundromat_inside`, where the door leaf pulls the camera in to 1.44 m. The first view from the door is the island, the dryer wall and the way out (`inside_stand`). It is not a 5 because `laundromat_seat` faces washer fronts at arm's length, and `chairs_seat` faces a near-blank wall and window.
- **Serves the game: 3.** It sets the waiting mood, gives seats for a conversation, and gives a back way out. Nothing in the room tells you something about a local that you could act on.

### Kessler's Hardware

- **A real plan: 4.** This is a double-fronted store:
  - a counter across the back facing the door;
  - a drawer wall and ladder behind the counter;
  - window platforms, and the stove with its armchair;
  - a partitioned stockroom with a delivery door;
  - a stair hall behind the second street door.

  The stockroom doors are now on the back door's side, and the staff route is 13.0 m in to out against 12.7 m straight (`verify.txt`).

  It is not a 5, for two reasons:
  - The stockroom is a 2.9 m corridor, and Arnie's desk is simply its far end, with nothing to close it off (`behind_b`, `back_ots`).
  - The sales floor is thin: two gondolas and one side run in an 11.75 m shop, with an open band right of the right-hand gondola (`inside_ots`, `counter_ots`).
- **One building: 4.**
  - The OPEN neon reads backwards from inside, and the van and the awning's edge are seen through the windows as in `front` (`stand`, `ots`).
  - The back door shows the yard, the dumpster and the fence (`back_inside`).

  Points lost:
  - The back wall is painted concrete block inside (`back_stand`, `back_ots`, `back_inside`) but grey brick outside (`back_outside`). The reading does not explain the lining.
  - The back window over the desk is not in the frame of `back_outside`, so its match outside rests on `BackGlass`.
  - The van hides most of `front`.
- **Built in: 5.** The sales floor has a skeleton:
  - the counter with its plinth, pilasters and brass rule;
  - four rows of drawers with pulls, the shelf wall to 3 m, the rail and the ladder;
  - the stove with its mat and flue;
  - the panelled partition with framed double doors and the cornice over it;
  - window platforms, sills and reveals;
  - the pendants on rods and the strips on chains;
  - the paint wall.

  The stockroom is thinner: a block lining, one run of racking and a strip light.
- **Specific: 4.** The base carries these people:
  - Jonah's till turned toward him;
  - Brandon's tins put by;
  - Walt's red chest at the counter's end (`counter_ots`);
  - the armchair by the stove;
  - Arnie's ledger at a desk out of sight of the shop.

  It reads as this family's store, not just any hardware store. It is not a 5 because the traces are plain cylinders and slabs at play distance.
- **Light: 4.** The room has its own warm, dim mood:
  - the middle pendant is dead, and so is the strip by the stove;
  - the windows are bright against a darker back;
  - the stockroom is darker still;
  - faces at the counter would read (`ots`, `counter_ots`, `inside_stand`).

  At noon there is no clear pool of light at the counter or the stove.
- **Works in play: 4.** All four anchors are reachable, and the first view from the door is the counter and the drawer wall framed by the gondolas (`inside_stand`, `inside_seat`). Points lost:
  - At `hardware` and `hardware_back`, the building's own collider pulls the camera in (`interiors.txt`).
  - Behind the counter, the stove's flue stands in the middle of Jonah's view of the door, reading as a post (`stand`, `seat`).
  - `hardware_back` faces the back wall at close range (`back_stand`).
- **Serves the game: 3.** The split of the room is right: Jonah at the counter facing the door, Arnie's desk out of sight, the stove chair for loiterers. But the envelope, the trace the story turns on, reads as a grey tray with a white sheet. The desk prop's own CRT, keyboard and pink papers swamp it (`back_seat`, `back_ots`). You cannot act on what you cannot read.

## Defects, most important first

1. **Kessler's: the pails over the gondolas float.** Their rods and hangers are 1 cm thick and disappear at play distance. The pails read as dark boxes hanging in mid-air under the strips, and they crowd the top of the first view (`hardware_inside_stand`, `hardware_inside_ots`, `hardware_inside_seat`, `hardware_counter_ots`). This was added this round. (Built in, works in play.)
2. **Kessler's: Arnie's envelope is not legible.** On top of the papers now, but it reads as a grey board with a white sheet. The desk prop's CRT, keyboard and pink papers out-shout it (`hardware_back_seat`, `hardware_back_ots`, `hardware_back_stand`). (Serves the game.)
3. **Wash-O-Mat: the vending machine stands across the last dryer.** Its side overlaps the face of the dryer by the stair wall, 0.1 m off the bulkhead (`laundromat_inside_stand`, `laundromat_inside_ots`). Either drop that dryer for a stud panel or move the machine off the bulkhead. (Real plan.)
4. **Wash-O-Mat: Deb's traces do not read as hers.** The tunics are four blue slabs, and the word search is a red board with a bar. The out-of-order sign on a washer is in no shot (`laundromat_table_stand`, `laundromat_table_seat`, `laundromat_machines_ots`). (Specific, serves the game.)
5. **Kessler's: the stove reads as a black bollard with a pole.** It has no door, legs or collar that read at counter height, and the flue stands dead centre in Jonah's view of the door (`hardware_stand`, `hardware_seat`, `hardware_ots`). (Built in, works in play.)
6. **Wash-O-Mat: the tile floor is evenly bright from the door.** The walls fall off but the floor does not (`laundromat_inside_stand`, `laundromat_inside_ots`, `laundromat_ots`). (Light.)
7. **Kessler's: the back wall is block inside and brick outside** (`hardware_back_stand`, `hardware_back_inside` against `hardware_back_outside`). Also, the back window is not in the frame of `back_outside`. (One building.)
8. **Wash-O-Mat: the dryer backs in the corridor show round porthole shapes,** so from the service side they read as more dryer doors facing the corridor (`laundromat_behind_a`, `laundromat_behind_b`). (Built in, minor.)
9. **Kessler's: the stockroom's dead end is unfinished.** The end wall is flat dark olive with nothing on it, the plywood on the cartons reads as a solid grey block, and the brooms are bare sticks (`hardware_behind_a`). The stair cupboard and fuse board that the reading puts on the stockroom side are in no shot. (Built in, minor.)
10. **Both readings call the shop door a "double door",** but it is built as one 1.4 m leaf (`laundromat_front`, `laundromat_chairs_stand`, `hardware_ots`). This is a document fix.
11. **Minor:**
    - The Wash-O-Mat's change machine is a box proud of the wall, not set into it, and reads as a fuse box (`laundromat_chairs_stand`, `laundromat_table_stand`).
    - The payphone shroud seen side-on is an open box (`laundromat_machines_stand`, `laundromat_machines_seat`).
    - The till shows 10:08 at noon (`hardware_stand`, `hardware_seat`).
    - One stock photo repeats on the drawer wall, the gondolas and the racking (`hardware_counter_stand`, `hardware_inside_stand`, `hardware_behind_b`). This is stage 2.
    - The rock salt sacks still read as banded slabs (`hardware_stand`).

## What would give each pass some margin

- **Wash-O-Mat:** clear the last dryer (defect 3) to lift the plan to 5. Make Deb's things and the out-of-order sign readable in a shot (defect 4), so specific and serves the game reach 4. That would bring it to 31/7.
- **Kessler's:** give the pails visible hooks on a rail or chain, or hang them lower on the gondola ends (defect 1). Make the envelope the one clean, pale, long object on a cleared desk (defect 2). Give the stove a door and legs that read (defect 5). Serves the game 4 would bring it to 29/7.
