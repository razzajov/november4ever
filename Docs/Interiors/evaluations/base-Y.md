# Base interiors, evaluation Y: Wash-O-Mat and Kessler's Hardware (stage 1)

Evaluator Y, independent. Branch `claude/project-thread-geg8x1`; shots from `33fcc5f`. Order of work:

1. I looked at all 37 shots in `Docs/Interiors/base/` (12:00 only), plus `interiors.txt` and `verify.txt`, and wrote down what each building reads as before reading anything.
2. I read the playbook (`origin/claude/project-thread-83kkdm:Docs/playbooks/interior.md`), stage 1 criteria and pass rule.
3. I read both `reading.md` files, then the code: `BuildingInteriors.cs` (`Room`, `Shell`, `StairHall`, `BackGlass`, `DryerVents`, `BackWindows`, `Troffer`, `Laundromat`, `Hardware`), the back wall and `DoorLeaf` in `BuildingBuilder.cs`, the planned back glass and vents in `TownWild.cs`, and the `laundromat` and `hardware` moods in `daylight.json`.
4. I scored.
5. Only then did I open evaluation X, for the format. I did not change a score after reading it, except where it pointed me to a fact I then checked in code (the back door, below).

Known limits, noted but not penalised twice:

- Doorways and aisles are about 1.4 to 1.9 m because the navigation agent has radius 0.5.
- Noon shots only: night light, busy and empty hours cannot be judged.
- The thin poles rising from the washer island to the ceiling (`laundromat_inside_*`, `laundromat_stand`, `_ots`, `_seat`, `laundromat_table_ots`) were removed after the shots (`d12bc36`). Not counted.
- Both `back_outside` shots show the back door shut while `back_inside` shows it open. I checked: `InteriorShots.cs` shuts the leaf for the outside shot and re-poses it afterwards (`back.Pose(back.Propped ? 100f : 0f)`). A capture artefact, not counted.

## Verdicts

| | Wash-O-Mat | Kessler's Hardware |
| --- | --- | --- |
| A real plan | **4** | **4** |
| One building | **5** | **4** |
| Built in | 5 | 5 |
| Specific | 3 | 3 |
| Light | 3 | 4 |
| Works in play | **4** | **4** |
| Serves the game | 3 | 3 |
| Average | 27/7 = **3.86** | 27/7 = **3.86** |
| Gate (4+ on plan, one building, play) | met | met |
| Nothing below 3 | met | met |
| **Result** | **FAIL** (average) | **FAIL** (average) |

Both bases are sound buildings. Both clear the gate and have no score under 3, and both fall one point short of the 4.00 average. What holds them back is not the structure. It is that the room does not yet say who uses it: specific and serves the game are 3 for both, and the Wash-O-Mat's light is 3. One more point anywhere passes either building. The cheapest points are the Wash-O-Mat's light and either building's specific.

## What each building reads as (written from the shots, before reading anything)

**Wash-O-Mat.** A ground-floor shop in a two-storey red-brick main-street block, with a separate street door at the right-hand end to rooms above, refitted as a coin laundry.

- A suspended tile ceiling with troffers (one dead), white tile floor.
- A washer island on a low curb, a wall of washers down the green west wall, and a built-in bank of stacked dryers across the back. One dryer slot is boarded with grey ply.
- A doorway in the dryer wall to a service corridor behind it, with bare brick, boards, duct runs, a water heater and a mop sink.
- A folding table, waiting chairs, a red vending machine, a pay phone, a corkboard.
- The inside of the front wall is the same brick as the outside, and the radiator under the window is older than the fit-out.

It reads first as "laundromat" and only second as "old shop converted". The conversion is clear. What the room was before is legible mainly from the exterior.

**Kessler's Hardware.** An old double-fronted main-street hardware store, kept rather than modernised. It has:

- wood floor, plaster ceiling with a cornice, and a long counter across the back facing the shop;
- a panelled back wall carrying a drawer bank with pulls, shelving to the ceiling and a rolling ladder;
- two gondolas, a pot-bellied stove with its flue through the ceiling and an armchair beside it;
- display platforms in the windows with tins and snow shovels, and a salt pallet by the door;
- schoolhouse pendants plus later fluorescent strips on chains;
- behind a partition, a cinder-block stockroom with racking, a back door, and an office desk with a CRT and a filing cabinet under the back window.

You can tell it was built as a hardware store, and when.

## Scores in words

- **A real plan.**
  - The Wash-O-Mat follows the textbook layout: a bulkhead dryer wall with a service chase behind it, an island on a curb, perimeter washers, a folding table. But the earlier shop layer barely reads from inside. The lino worn through at the door reads as a doormat (`laundromat_chairs_stand`, `_chairs_ots`). The missing ceiling tile does not stand out in any shot. So it gets 4, not 5.
  - Kessler's plan is right in type. But the counter is centred on the drawer wall, not on the door. The walk from the door ends at the stockroom doors and the counter's end (`hardware_inside_stand`), not at the till. From Jonah's place the door is mostly hidden behind the right-hand gondola (`hardware_stand`). A shopkeeper's counter that cannot see the door is wrong for the type. The stockroom is a 2.9 m strip used as both stockroom and office, so it reads as a corridor (`hardware_behind_b`). 4.
- **One building.**
  - The Wash-O-Mat earns 5:
    - From the street, the east window shows the stacked dryers, the red vending machine and the chairs, and the west window shows washers against the green wall (`laundromat_front`).
    - From inside, the same windows show the reversed WASH neon and the Annex across the street (`laundromat_chairs_ots`).
    - The four vent hoods outside line up with the header duct inside (`laundromat_back_outside`, `laundromat_behind_a`).
    - The back window is a real opening, seen from both sides (`laundromat_behind_b`).
  - Kessler's matches at the front: the OPEN neon is reversed, the van and the awning show through the windows, and the flat door is at the correct end (`hardware_stand`, `hardware_ots`). But the back window cannot be confirmed from outside: `hardware_back_outside` is framed on the door and the bins. The cinder-block lining inside, against grey brick outside, is acceptable as an inner skin but unexplained. 4.
- **Built in.**
  - The Wash-O-Mat has a real skeleton: the bulkhead with its door-less doorway, the curb and chase, the grid ceiling with troffers, sills and reveals, the radiator, the stair hall's stud wall, the duct header with elbows, the water heater and flue, the mop sink. 5.
  - Kessler's has the drawer wall with its pulls, the ladder on its rail, the counter with its plinth and brass rule, the cornice running over the partition, the stove flue, the window platforms, the pendants on rods and the strips on chains. 5.
- **Specific.** Both read as "a type of business", not as these people.
  - None of the written traces read in the shots. Deb's word-search book is a small red slab on a grey table (`laundromat_table_stand`), and her tunics are a stack of blue boxes. The out-of-order sign is not visible in any shot.
  - Brandon's four tins are untextured grey octagons with no visible slip (`hardware_counter_stand`, `_seat`). Arnie's ledger and the lawyer's envelope are smeared paper textures (`hardware_back_seat`).
  - The stove and the armchair do the most for Kessler's. 3 each.
- **Light.**
  - The Wash-O-Mat at noon is flat and even. The white tile floor bounces everything, and there is no dim corner under the dead troffers (`laundromat_inside_ots`, `laundromat_ots`). It is cool and tired but has no mood. 3.
  - Kessler's is warm and patchy, with a dead pendant, daylight at the windows and a darker stockroom. Faces would read. 4.
- **Works in play.**
  - Every anchor is reachable (`verify.txt`) and the aisles are clear. In the Wash-O-Mat, a laundry cart sits in the camera's foreground at the machines anchor (`laundromat_machines_ots`).
  - At Kessler's the camera is pulled in by the room itself at `hardware` and `hardware_back` (1.44 m and 1.52 m). At Arnie's desk the camera faces a block wall from about 1.5 m (`hardware_back_stand`, `_ots`), which is a poor framing for a conversation.
  - 4 each.
- **Serves the game.**
  - The Wash-O-Mat is a place to wait and talk, and the folding table and chairs give it shape. Nothing in it tells you something about a local that you could act on. 3.
  - Kessler's split between Jonah's counter and Arnie's desk out of sight behind the partition is the right structure for the story. But the desk's evidence does not read, so the structure does not pay off yet. 3.

## Furniture-out test: "Take out all the furniture. Is it still a real room?"

**Wash-O-Mat: yes.** Without the machines and chairs you still have:

- a brick-fronted shop with a dropped grid ceiling under a higher plaster one;
- a stud bulkhead across the back with a row of dryer-sized holes and a door-less doorway lined up on the back door;
- a service corridor with bare brick, boards, a duct header going out through four holes in the back wall, a water heater on a plinth and a mop sink;
- the boxed stair hall along the east side, its wall carrying the change machine;
- a curb in the floor where the island stood.

You could tell it had been a laundromat, and roughly when it was fitted out.

**Kessler's: yes.** Without the gondolas, chair, salt and stock you still have:

- a wood-floored, plaster-ceilinged shop with a cornice, and a panelled partition with double doors that the cornice runs over;
- the drawer wall with its ladder rail, the counter across the back, the stove's flue through the ceiling;
- raised platforms in both windows, and pendants plus later strips;
- a block-walled stockroom with a back door and a window.

It is a real room. The plan's weak point (the counter off the door's axis) is just as visible empty.

## Defects, ranked

1. **Wash-O-Mat light is even and has no mood.** The white floor and walls are lit flat, and the dead troffers leave no dim area. The 0.6 fill does not show in the result. Needs real falloff at the bulkhead corners and under the dead troffers, and a darker floor tone. Shots: `1200_laundromat_inside_ots.jpg`, `1200_laundromat_ots.jpg`, `1200_laundromat_table_ots.jpg`.
2. **Kessler's named traces do not read.**
   - Brandon's tins are blank grey octagonal prisms with no label or slip.
   - Arnie's ledger and envelope are indistinct paper smears. The envelope, which carries the story, cannot be picked out.
   - Shots: `1200_hardware_counter_stand.jpg`, `1200_hardware_counter_seat.jpg`, `1200_hardware_seat.jpg`, `1200_hardware_back_seat.jpg`.
3. **Wash-O-Mat named traces do not read.**
   - Deb's word-search is a tiny red slab and her tunics are stacked blue boxes.
   - The taped sign on the dead washer is not visible from any anchor.
   - The lino worn through to the boards reads as a doormat.
   - Shots: `1200_laundromat_table_stand.jpg`, `1200_laundromat_table_seat.jpg`, `1200_laundromat_chairs_stand.jpg`.
4. **Kessler's counter is off the door's axis.** The walk from the door ends at the stockroom doors and the counter's end, and from Jonah's place the door is hidden behind the right gondola. Shots: `1200_hardware_inside_stand.jpg`, `1200_hardware_stand.jpg`.
5. **Kessler's stockroom reads as a corridor.** It is 2.9 m deep, with one long racking unit of a single repeated photo panel (oil jugs and belts tiled three times). The office desk is at the far end of the same strip. Shots: `1200_hardware_behind_b.jpg`, `1200_hardware_back_inside.jpg`.
6. **Arnie's anchor faces a wall at about 1.5 m,** with the camera pulled in by the room. As a place to talk to Arnie it frames a desk and a window, not the person. Shots: `1200_hardware_back_stand.jpg`, `1200_hardware_back_ots.jpg`.
7. **The way through the bulkhead does not show daylight.** From the shop door, the "straight way out" through the bulkhead doorway shows a grey door slab against brick, not the yard through the propped back door. Shots: `1200_laundromat_inside_stand.jpg`, `1200_laundromat_inside_seat.jpg`.
8. **The pay phone hood is a hollow shell.** From the machines aisle it reads as an open-sided dark box with the handset lost inside. Shots: `1200_laundromat_machines_stand.jpg`, `1200_laundromat_machines_seat.jpg`.
9. **The dryer backs show a porthole.** In the service corridor, the back of each dryer shows a round porthole and drum, as if the front face were repeated on the back. It should show a back panel with a duct collar. Shot: `1200_laundromat_behind_b.jpg`.
10. **The change machine is a featureless black box** on the stair wall. It reads as a fuse box, and the corkboard area has a second unexplained wooden box high up. Shots: `1200_laundromat_chairs_stand.jpg`, `1200_laundromat_table_stand.jpg`.
11. **The galvanised pails read as dark grey boxes.** They are hung on a rod directly under each fluorescent strip, so at a glance they look like they hang off the light fittings. Shots: `1200_hardware_inside_ots.jpg`, `1200_hardware_inside_stand.jpg`.
12. **A laundry cart crowds the camera.** At `laundromat_machines` its rails cut across the bottom of the frame. Shot: `1200_laundromat_machines_ots.jpg`.
13. **The till clock reads 10:08 at noon.** This is a stage 2 detail. Shots: `1200_hardware_stand.jpg`, `1200_hardware_seat.jpg`.
14. **Kessler's back window cannot be confirmed from outside.** `back_outside` is framed off it. A reframed shot would settle one building at the back. Shot: `1200_hardware_back_outside.jpg`.
