# Base interiors, evaluation AB: Wash-O-Mat and Kessler's Hardware (stage 1)

Evaluator AB, independent. Branch `claude/project-thread-geg8x1`; shots from `a20fef3` (sixth round). How I worked:

1. When I started, the working tree was still at `581d49c`. I waited until `git log -1` showed `a20fef3` and did not pull myself.
2. I looked at all 37 shots in `Docs/Interiors/base/` (12:00 only), plus `interiors.txt` and `verify.txt`. I wrote down what each building reads as before reading anything.
3. I read the playbook (`origin/claude/project-thread-83kkdm:Docs/playbooks/interior.md`). Then I read `Docs/Architecture/laundromat/reading.md` and `Docs/Architecture/hardware/reading.md`.
4. I read the code:
   - in `BuildingInteriors.cs`: `Room`, `Shell`, `StairHall`, `Laundromat`, `Hardware`, `BackGlass`, `DryerVents` and `BackWindows`;
   - in `BuildingBuilder.cs`: the front bays and the neon;
   - in `TownWild.cs`: the back dressing, the fire escape and `BackOfPlace`;
   - in `daylight.json`: the two moods.
5. I scored.
6. Only then did I open one earlier evaluation (Z), for the format.

Known limits, noted but not penalised twice:

- Doorways and aisles are 1.4 to 1.9 m wide because the navigation agent has radius 0.5.
- The shots are at noon only. Night light, and the busy and empty hours, cannot be judged.

## Verdicts

| | Wash-O-Mat | Kessler's Hardware |
| --- | --- | --- |
| A real plan | **4** | **4** |
| One building | **4** | **4** |
| Built in | 4 | 4 |
| Specific | 3 | 4 |
| Light | 3 | 4 |
| Works in play | **4** | **4** |
| Serves the game | 3 | 4 |
| Average | 25/7 = **3.57** | 28/7 = **4.00** |
| Gate (4+ on plan, one building, play) | met | met |
| Nothing below 3 | met | met |
| **Result** | **FAIL** (average) | **PASS** (on the line) |

The Wash-O-Mat meets the gate but fails on the average. Its plan and its link to the outside are sound. The base has three weak points:

- Light: a flat, even fluorescent noon, with the dead troffers reading as holes.
- Specific: Deb's things do not read as anyone's.
- Serves the game: nothing in the room gives you something about a local to act on.

Kessler's passes with no margin. A one-point drop anywhere fails it.

## What each building reads as (written from the shots, before reading anything)

**Wash-O-Mat.** A two-storey red-brick main-street block with a coin laundry on the ground floor. It was clearly a shop first.

- **Outside:** a glass door between two shop windows, the WASH neon in the right-hand one, and a separate brown door at the right-hand end for the rooms above.
- **Front wall inside:** bare brick, two windows with sills and a radiator.
- **The rest of the shell:** a green west wall, and a cream east wall that is a later stud wall, the stair hall's.
- **Ceiling:** a dropped grid with troffers, some of them dark.
- **The back:** a stud bulkhead across the back holds the stacked dryers. Next to them is a grey ribbed panel where one dryer is missing. A doorless doorway lines up with the front door and leads into a narrow corridor with board floor and bare brick. The corridor has a duct header overhead, a water heater with its flue, a lint bin, shelves, a back window and the back door.
- **On the floor:** a back-to-back washer island on a curb, washers down the west wall, a steel folding table, chairs, a red vending machine, a payphone, a corkboard and a wall box.

It reads as a 1920s shop turned into a laundromat.

**Kessler's Hardware.** The ground floor of a two-storey grey-brick block under a green awning, with a brown street door at the left-hand end for the flat above. It reads as an old family hardware store.

- **The shell:** plank floor, plaster ceiling with a cornice, warm and dimmer than the laundromat.
- **The main shop:** a panelled counter across the back facing the door. Behind it is a wall of small drawers, with stock shelves above to the ceiling and a rolling ladder.
- **The floor:** green gondolas frame the walk from the door, and something hangs over them. There is a black pot stove with its flue to the ceiling, an armchair, a pallet of sacks by the door, display platforms with paint tins and shovels in the windows, and a red tool chest.
- **The stockroom:** panelled double doors lead into a long, narrow stockroom lined in painted block. It has racking, cartons on a pallet, brooms and the back door. A steel desk with a CRT and a filing cabinet stand under a small barred-looking window at the far end.

## "Take out all the furniture. Is it still a real room?"

**Wash-O-Mat: yes.** With the washers, dryers, chairs, table, carts, vending machine and payphone gone, this is left:

- a brick shop front with sills, reveals and a radiator;
- a stud bulkhead with a row of dryer-sized openings, a blank and a framed doorway;
- the island's curb and chase;
- a dropped tile ceiling under the old plaster, with troffers and a missing tile;
- a service corridor on old boards against bare brick, with the header duct, its stubs through the wall, the water heater and the mop sink;
- the stair hall's wall behind the second street door.

No builder would make this for anything but a laundromat fitted into an old shop. It is a real room. This is the strongest part of the Wash-O-Mat.

**Kessler's: yes.** With the gondolas, armchair, chest, pallet, desk and racking gone, this is left:

- the counter;
- the drawer wall with its rail and ladder;
- the stove and flue;
- the window platforms;
- the panelled partition with its framed double doors and the cornice running on above it;
- pendants and strips;
- the paint wall.

That is a period hardware store. The stockroom without its racking and desk is only a bare block-lined strip, 2.9 m by 13.5 m.

## Scores with evidence

### Wash-O-Mat

- **A real plan: 4.** This is the standard taxpayer-block conversion:
  - the dryer bulkhead with a service corridor and the ducts out through the back wall;
  - the island with its chase;
  - the dropped ceiling;
  - a separate street door and boxed stair to the room above.

  The door, the aisle, the bulkhead doorway and the back door are on one line (10.5 m against 10.3 m straight, `verify.txt`). The dryer behind the vending machine is gone this round (`laundromat_inside_stand`, `laundromat_inside_ots`).

  It is not a 5, for two reasons:
  - The end of the island's chase is a black upright slab that stands proud of the washers. It is the first thing in the doorway view, and it reads as a monolith, not as a pipe chase (`laundromat_inside_stand`, `laundromat_inside_seat`, `laundromat_inside_ots`).
  - The "private" corridor is the public's way to the back door.
- **One building: 4.** The two sides agree:
  - The front windows come from the same bays as the facade (`FrontGlass` against `_windowBays`). From the street you see the vending machine and chairs through the WASH window, and the green wall and payphone through the left one (`laundromat_front`).
  - From inside, the neon reads backwards, and the news box and bin outside are the ones in `front` (`laundromat_chairs_stand`, `laundromat_chairs_seat`).
  - At the back, the lit window is left of the door and the vent hoods are right of it, from the same `BackGlass` and `DryerVents` as inside (`laundromat_back_outside`, `laundromat_behind_a`, `laundromat_behind_b`).

  Points lost:
  - The front door's PUSH card reads PUSH from inside, on a door you pull from inside (`laundromat_machines_stand`, `laundromat_chairs_ots`).
  - The fire escape over the back door is a landing with two bare rails and no rungs (`laundromat_back_outside`).
- **Built in: 4.** There is a skeleton:
  - the bulkhead with its framed doorway and hinges;
  - the tile grid with troffers;
  - the missing tile and the conduit;
  - sills, reveals, a radiator and skirting;
  - the corridor's ducts, water heater, mop sink and shelf.

  Points lost:
  - Some fittings do not read as what they are. The dryer blank reads as a ribbed service door (`laundromat_ots`, `laundromat_inside_stand`). The change machine reads as a fuse box (`laundromat_table_stand`).
  - From the corridor, the dryer backs show round porthole shapes, as if they were more dryer doors (`laundromat_behind_a`).
- **Specific: 3.** Deb's corner does not read as anyone's:
  - The tented word-search book reads as a small red roof (`laundromat_table_stand`, `laundromat_table_seat`).
  - The basket of tunics reads as a tub of blue water (`laundromat_table_stand`, `laundromat_chairs_ots`).
  - The out-of-order sign on a washer is in no shot.

  It is a type of business, not these people.
- **Light: 3.** The fittings are marked in the code and in `daylight.json` (cool, low fill, flicker). At noon, though, the room reads evenly lit:
  - The white tile floor is uniformly bright from every angle (`laundromat_inside_stand`, `laundromat_ots`, `laundromat_machines_ots`).
  - The dead troffers read as black holes in the ceiling, not as unlit tubes (`laundromat_stand`, `laundromat_inside_stand`).

  The corners fall off only a little (`laundromat_table_stand`). It is varied, not moody.
- **Works in play: 4.**
  - All five anchors are reachable, and the aisles are 1.3 m or more.
  - The cameras are clear, except at `laundromat_inside`, where the door leaf pulls the camera in to 1.44 m.
  - The first view from the door shows the island, the dryers and the way out.

  Points lost:
  - `laundromat_chairs` faces the street (yaw 0), 90 degrees off the chairs it is named for. The seated view is a near-blank wall, with one chair at the frame's edge (`laundromat_chairs_seat`).
  - At `laundromat_table`, the basket blocks the middle of the seated view across the table (`laundromat_table_seat`).
- **Serves the game: 3.** It sets the waiting mood, and gives a back way out and seats for a talk. Nothing in it tells you something about Deb, Riley or Rick that you could act on.

### Kessler's Hardware

- **A real plan: 4.** This is a double-fronted store:
  - a counter across the back facing the door;
  - a drawer wall with a rolling ladder;
  - gondolas either side of the walk;
  - window platforms;
  - the stove and chair;
  - a panelled 1970s stockroom with a delivery door beside the stockroom doors (13.0 m against 12.7 m straight, `verify.txt`).

  It is not a 5, for three reasons:
  - The counter is a solid wooden box on both faces, with no knee space, shelving or drawers on Jonah's side (`hardware_seat`).
  - The stockroom is a corridor with Arnie's desk at its end (`hardware_behind_b`, `hardware_back_ots`).
  - The stove's flue goes straight up the middle of the shop into the flat above.
- **One building: 4.** The two sides agree:
  - The OPEN neon reads backwards from inside, and the van and awning are seen through the windows as in `front` (`hardware_stand`, `hardware_ots`).
  - The back door shows the yard, the fence and the dumpster (`hardware_back_inside`).
  - The back window comes from the same `BackGlass` as the wall outside, clear of the lumber rack.

  Points lost:
  - The back wall is block inside and brick outside (`hardware_back_stand` against `hardware_back_outside`).
  - The back window is not in the frame of `hardware_back_outside`.
  - The PUSH card again reads PUSH from inside (`hardware_ots`).
- **Built in: 4.** The pieces are there:
  - the counter's plinth and brass rule;
  - four rows of drawers with pulls;
  - the ladder rail and ladder;
  - the cornice running over the partition;
  - framed double doors;
  - pendants on rods and strips on chains;
  - window platforms, sills and reveals;
  - the stove on its mat.

  Points lost: the stockroom is thin (a lining, racking and one strip), and the stair cupboard and fuse board are in no shot (`hardware_behind_a`).
- **Specific: 4.** The base carries traces of these people:
  - Brandon's four tins at the counter's end;
  - the till turned toward Jonah;
  - Walt's red chest;
  - the armchair by the stove;
  - rock salt for November;
  - Arnie's desk out of sight with a ledger and a white envelope with a red frank.

  At play distance the tins and envelope are plain shapes, so it is not a 5.
- **Light: 4.** The room has a warm, dim mood of its own:
  - the windows are bright against a darker back, and the stockroom is darker still;
  - one pendant and one strip are dead;
  - faces at the counter would read (`hardware_ots`, `hardware_counter_ots`, `hardware_inside_stand`).

  There is no distinct pool at the counter or the stove at noon.
- **Works in play: 4.** All anchors are reachable. The first view from the door is the counter and the drawer wall framed by the gondolas (`hardware_inside_stand`).

  Points lost:
  - The building's own collider pulls the camera in at `hardware` (1.44 m) and `hardware_back` (1.52 m) (`interiors.txt`).
  - At seated height behind the counter, the eye is level with the top, so a seated Jonah sees nothing but the top (`hardware_seat`).
  - The flue stands in Jonah's line to the door (`hardware_stand`).
- **Serves the game: 4.** The split of the place carries the story. Jonah faces the door at the counter. Arnie's desk is behind a partition and a pair of doors, out of his son's sight, with an envelope placed by itself at the front edge (`hardware_back_seat`). That is a thing a player can notice and ask about. It is a soft 4: the desk prop's CRT and crumpled pink papers compete with the envelope (`hardware_back_ots`).

## Defects, most important first

1. **Wash-O-Mat, light: the noon is flat.** The white floor is evenly bright, and the dead troffers read as black holes, not unlit tubes. The room has no pools and no dim corner a person would choose (`laundromat_inside_stand`, `laundromat_ots`, `laundromat_stand`, `laundromat_machines_ots`). (Light.)
2. **Wash-O-Mat: Deb's traces do not read.** The word search is a red roof shape and the tunics are a tub of blue. The out-of-order sign is in no shot (`laundromat_table_stand`, `laundromat_table_seat`, `laundromat_chairs_ots`). (Specific, serves the game.)
3. **Wash-O-Mat: the chase end of the island is a black slab** standing proud of the washers. It is dead centre in the first view from the door (`laundromat_inside_stand`, `laundromat_inside_seat`, `laundromat_inside_ots`). Cap it at lid height, or show it as pipes behind a panel. (Real plan.)
4. **Wash-O-Mat: `laundromat_chairs` faces the street, not the way the chairs face.** Anyone sitting there faces a blank wall, with the chairs beside them (`laundromat_chairs_seat`, `laundromat_chairs_stand`). (Works in play.)
5. **Kessler's: the pails still read as dark boxes hanging off the strip lights.** The rods, hangers and bails do not show at play distance, and the pails share the strips' line (`hardware_inside_stand`, `hardware_inside_seat`, `hardware_inside_ots`, `hardware_counter_ots`). (Built in.)
6. **Kessler's: the counter is a solid box on Jonah's side,** with no shelves, drawers or knee space. Seated, he sees only the top (`hardware_seat`, `hardware_stand`). (Real plan, works in play.)
7. **Kessler's: the envelope competes with the desk prop's own clutter,** the CRT and the crumpled pink papers (`hardware_back_ots`, `hardware_back_stand`). (Serves the game.)
8. **Wash-O-Mat: the dryer backs show porthole shapes in the corridor** (`laundromat_behind_a`). (Built in.)
9. **Kessler's: the back wall is block inside and brick outside,** and the back window is not in the frame of `hardware_back_outside`. (One building.)
10. **Both: the PUSH card reads PUSH on the inside of the front door** (`laundromat_machines_stand`, `laundromat_chairs_ots`, `hardware_ots`). (One building, minor.)
11. **Minor:**
    - The laundromat's fire escape has no rungs on its drop ladder (`laundromat_back_outside`).
    - The dryer blank reads as a service door and the change machine as a fuse box (`laundromat_ots`, `laundromat_table_stand`).
    - The till shows 10:08 at noon (`hardware_stand`).
    - One stock photo repeats four times across the drawer wall, and the parts photo repeats along the stockroom racking (`hardware_counter_stand`, `hardware_behind_b`). This is stage 2.
    - The stockroom's dead end is bare olive wall, with no stair cupboard or fuse board visible (`hardware_behind_a`).

## What would pass the Wash-O-Mat

Its average needs three more points. The cheapest path is light, specific and serves the game, each from 3 to 4:

- Make the dead troffers read as unlit tubes, not holes.
- Drop the floor's brightness away from the troffers.
- Make Deb's book and tunics read as a book and clothes, and put the out-of-order sign where a camera sees it.
- Turn `laundromat_chairs` to face out of the chairs.
