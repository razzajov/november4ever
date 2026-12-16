# Base interior evaluation AD: Wash-O-Mat (laundromat)

Evaluator: independent (AD). Shots: `Docs/Interiors/base/1200_laundromat_*.jpg` from commit 5816bfe, 12:00 only.
Playbook: `Docs/playbooks/interior.md` (branch claude/project-thread-83kkdm), stage 1.
Order of work: shots first (verdict on what it was built as written before any docs), then the playbook, then `Docs/Architecture/laundromat/reading.md`, then the code (`BuildingInteriors.cs` Room, Shell, StairHall, Laundromat; `BuildingBuilder.cs` interior setup; `TownWild.cs` back wall, back glass, fire escape, dryer vents; `InteriorLighting.cs`; the `laundromat` mood in `daylight.json`). Earlier evaluations were not read.

Known limits noted, not double-penalised: doorways and aisles are 1.4 to 1.9 m because the walking agent has radius 0.5; shots are noon only, so nothing here judges night.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A dryer bulkhead with a service corridor behind, a washer island on a curb, a straight aisle from the shop door to the back door, and the stair hall to the flat walled off with its own street door. A real laundromat plan in a real shop shell. |
| One building | 4 | Front windows, sills, door and the mirrored WASH neon all agree inside and out. The dryer vents outside line up with the header duct inside. But the back window is clear glass from inside and a glowing white panel from the alley. |
| Built in | 4 | Bulkhead, curb and chase, troffer grid, sills and reveals, radiator, skirting, ducts, water heater, mop sink, soap and change machines. A real skeleton. A few pieces don't read as what they are (the plywood blank, the clock). |
| Specific | 3 | Reads as "a seventies coin laundry", not as Deb's or Riley's. The traces meant to be specific (book, tunics, the taped sign) are hard to make out or invisible. |
| Light | 3 | Even, cool and usable. The dead troffers render as flat black holes, not unlit grey diffusers, and the promised pools don't show on the floor. Corners are barely dimmer than the middle. |
| Works in play | 4 | Every anchor is reachable and the camera stays clear or pulls in only slightly (1.44 to 1.48 m). From the door you see straight down the aisle to the back door. The chairs anchor's seated view is mostly the folding table's top. |
| Serves the game | 3 | It sets a waiting-room mood and gives people places to stand, sit and lean. Nothing in the shots tells you anything about a local that you could act on. |

- **Average:** 25 / 7 = **3.57** (the seven stage 1 dimensions; "lived in" is stage 2 and left out).
- **Gate:** 4 or more on "a real plan", "one building" and "works in play": **met** (4, 4, 4). Nothing below 3: **met**. Average 4 or more: **not met**.
- **Result: FAIL** (average 3.57, short of 4.0).

## What it reads as (written from the shots, before any docs)

A two-storey red-brick main-street commercial block: a shop on the ground floor with two windows either side of a single glazed door, flats above, and a separate panelled street door at the right-hand end for the stairs up (`1200_laundromat_front.jpg`). The ground floor was obviously a shop first and a coin laundry second. Inside, the front wall is bare shop brick with deep sills. Across the room hangs a later suspended tile ceiling. A stud bulkhead across the back holds the stacked dryers, and a doorway through it leads to a bare-brick, board-floored back passage and an alley door (`inside_stand`, `chairs_ots`, `back_inside`). The right-hand wall is a different, paler plaster from the green left wall, which reads as a later partition (the stair). That is the right reading: a 1920s taxpayer shop made into a laundromat. The reading doc confirms it almost word for word.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, mostly.** Take out the washers, table, chairs and phone, and you still have:
- a brick shop front with real deep-sill windows and a radiator;
- a tile ceiling hung under a higher plaster one;
- a stud bulkhead with eight dryer openings, a filled bay and a doorless doorway, and behind it a service corridor with ducts, a water heater and a mop sink;
- a partitioned stair hall;
- an island curb in the floor.

A builder would recognise that as a converted shop. What weakens it with the furniture out: the side walls are plain flat planes with nothing in them (no pipes, no conduit you can see, no switch plates, no outlets for 11 washers). Also, the public floor's only time-layer cues are the ceiling and the worn patch at the door.

## Defects, ranked

1. **The dryer backs look like open drums from the corridor.** Seen from the service side, each dryer shows a dark round hole with a rusty rim, as if the porthole goes straight through or the model has no back. The point of the corridor is to show the dryers' service side (lint traps, panels, ducts). Here it reads as holes in the wall. `1200_laundromat_behind_a.jpg`, `1200_laundromat_behind_b.jpg`.
2. **The back window disagrees inside and out.** Inside the corridor it is clear glass with the yard and a car beyond. From the alley it is a flat, bright white panel with a crack texture, glowing at noon as if lit from within, and you can't see in. This is the one break in "one building". `1200_laundromat_back_outside.jpg` against `1200_laundromat_behind_b.jpg`.
3. **The dead troffers are pure black rectangles.** An unlit fluorescent diffuser is pale grey-white. Black panels read as missing tiles or holes, and they compete with the one real missing tile. `1200_laundromat_inside_stand.jpg`, `1200_laundromat_inside_seat.jpg`, `1200_laundromat_stand.jpg`, `1200_laundromat_machines_ots.jpg`.
4. **The light is flat.** The room is lit evenly front to back. The pools of light from each troffer that the code and reading ask for don't show on the floor, and the dryer corners under the dead fittings are barely darker. `1200_laundromat_inside_ots.jpg`, `1200_laundromat_chairs_ots.jpg`, `1200_laundromat_table_ots.jpg`.
5. **The plywood blank doesn't read as a filled dryer bay.** It is a full-height grey vertical-board panel, taller and narrower-looking than the dryer stacks beside it, with no frame matching the dryer openings. It reads as a closet door or a chase panel. `1200_laundromat_inside_stand.jpg`, `1200_laundromat_chairs_ots.jpg`, `1200_laundromat_ots.jpg`.
6. **Deb's traces on the folding table are illegible.** The "word-search book tented with a pen" reads as a red-brown folded card. The basket of blue tunics reads as a grey box with a blue lid. The basket on the shelf is a plain grey block. Nothing tells you who sits here. `1200_laundromat_table_stand.jpg`, `1200_laundromat_table_seat.jpg`, `1200_laundromat_chairs_seat.jpg`.
7. **The paper sign on the broken washer can't be seen** in any shot along the washer wall. The "clock" on the stair-hall wall is a plain brown square that reads as a vent or junction box. `1200_laundromat_machines_ots.jpg`, `1200_laundromat_table_stand.jpg`.
8. **The chairs anchor sits face-to-side with the table.** The seated view is the laminate top and a grey box at about 1 m. Two people at the chairs and the table talk across a work surface at elbow height. It works, but it's cramped and the shot shows nothing of the room. `1200_laundromat_chairs_seat.jpg`.
9. **The payphone's hood is oversized.** From the side it reads as a fridge-deep cabinet against the green wall. `1200_laundromat_machines_stand.jpg`, `1200_laundromat_machines_seat.jpg`.
10. **The chase at the island end is a free-standing dark grey post.** From the door it sits at the end of the island like a stray column, not the end of a pipe chase between two rows. `1200_laundromat_inside_stand.jpg`, `1200_laundromat_inside_seat.jpg`.
11. **The side walls are bare.** The wall behind the west washers and the stair-hall partition have no visible supply pipes, drain standpipes, outlets or conduit. A row of washers against a wall with no plumbing is the clearest "box" tell left. `1200_laundromat_machines_ots.jpg`, `1200_laundromat_stand.jpg`.
12. **A doc mismatch.** `reading.md` calls the shop door "the front's double door". Inside and out it is a single leaf with a PUSH plate. Inside and outside agree with each other; the reading is wrong. `1200_laundromat_front.jpg`, `1200_laundromat_machines_ots.jpg`.

## Summary

The plan and the shell are strong and pass the stage 1 gate on plan, one building and play. It fails on the average: the light is flat and the dead fittings render black, the corridor's dryer backs break the illusion, the back window disagrees with the outside, and none of the specific traces read on screen. Fixing defects 1 to 4 would probably lift "light" and "one building". Making 6 and 7 legible would lift "specific" and "serves the game" enough to reach the 4.0 average.
