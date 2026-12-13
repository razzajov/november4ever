# Wash-O-Mat, base interior (stage 1): evaluation AC

Evaluator AC, independent. Shots: `Docs/Interiors/base/1200_laundromat_*.jpg` from commit 5816bfe, 12:00 only. Method: looked at every shot and wrote down what the building reads as before reading anything; then the playbook (`Docs/playbooks/interior.md` on `claude/project-thread-83kkdm`), `Docs/Architecture/laundromat/reading.md`, `BuildingInteriors.cs` (Room, Shell, StairHall, Laundromat, BackGlass, DryerVents, BackWindows), `BuildingBuilder.cs` (front bays, interior set-up, BackWall), `TownWild.cs` (planned back glass, dryer vents), `InteriorLighting.cs` and the `laundromat` mood in `daylight.json`. Earlier evaluations not read.

Known limits, noted and not penalised: doorways and aisles are 1.4 to 1.9 m because the walking agent has radius 0.5; only noon shots exist, so night and the lighting's day-to-night range are not judged.

## Verdicts

| Criterion | Score | Why |
| --- | --- | --- |
| A real plan | 5 | Before reading anything I wrote down "a 1920s two-storey brick shop with rooms above, converted to a laundromat". The dryer bulkhead with a service corridor behind, the washer island on a curb with a chase, the wall of washers and the dropped tile ceiling are the standard fit-out, and the old shell shows through it. |
| One building | 4 | Front windows, shop door, the stair's own street door, the back door, the back window and the four dryer vents all agree with the inside in position and height. The vent hoods outside (2.3 to 2.62 m) match the stubs inside (2.55 m). Docked for the back window, which has no glass and reads as a flat white panel from the yard. |
| Built in | 4 | Bulkhead with door jamb and leftover hinges, plywood blank, curb and chase, header duct with each dryer's riser, water heater with flue, mop sink, steam radiator, deep sills and reveals, skirting, tile grid with troffers, missing tile, conduit. Many more than five. Some read as plain boxes: the change machine and the water heater. |
| Specific | 3 | A type of business, clearly. The traces of named people that are meant to make it these people (Deb's word-search book, her tunics) cannot be read in the shots. |
| Light | 3 | Varied on paper (two dead troffers, pools, a corridor bulb), but at noon the public floor is lit almost evenly, and the back corners by the dryers do not go grey. The corridor is dim and works. |
| Works in play | 4 | Every anchor is reachable and the aisles are clear. Three of five cameras are clear; two are pulled in (by the door leaf and by the building). The folding-table seat has nothing to sit on. |
| Serves the game | 3 | Sets a mood: waiting, machines and a payphone. Nothing in the base tells you something about a local you could act on, because Deb's corner does not read. |
| **Average** | **3.71** | 26 / 7 (lived in is a stage 2 criterion and is left out) |
| **Gate** (4+ on real plan, one building, works in play; nothing below 3) | Met | 5, 4, 4; lowest score 3 |
| **Result** | **FAIL** | The average is below 4. |

## What it reads as (written before reading any docs)

The ground floor of a two-storey 1920s brick block on the main street: a shop with rooms above (four upper windows), and a second, plain street door at the right-hand end that must lead upstairs. It became a self-service laundromat, probably in the sixties or seventies. A suspended tile ceiling was hung under the old height, and the exposed brick front wall and the steam radiator under the window are left from the original shop. The dryers are built into a partition across the back, with a service corridor and the back door behind it. It reads as the town's laundromat, cheap and fluorescent. It does not yet read as any particular person's place.

The reading (`reading.md`) says the same thing, almost word for word. That is the strongest result in this evaluation.

## Furniture-out test: take out all the furniture. Is it still a real room?

Yes. Without the washers, dryers, chairs and table, what is left is a brick shop with two shop windows and a single door. The stair hall's stud wall boxes off one end. A stud bulkhead runs across the back with dryer-sized openings, one plywood blank, and a doorless doorway in line with the back door. Behind that is a 1.7 m corridor with a duct header that goes out through the back wall at four places matching the vents outside, a water heater on a plinth, and a mop sink. A concrete curb with a pipe chase stands in the middle of the floor, and a tile ceiling with a missing tile hangs under the old plaster. Even empty, the curb, the chase and the dryer openings say "laundromat". The weakness is the stair hall: from inside it is a blank painted wall that gives no sign of the stair behind it.

## Defects, most serious first

1. **Light is nearly even at noon.** The two dead back troffers do not make the corners by the dryers any dimmer than the middle. The floor is the same brightness under lit and dead panels, and the bulkhead face is as bright as the front. The pools described in `reading.md` do not show. `1200_laundromat_inside_stand.jpg`, `1200_laundromat_inside_ots.jpg`, `1200_laundromat_stand.jpg`, `1200_laundromat_ots.jpg`.
2. **Deb's traces cannot be read.** The word-search book reads as a red cardboard tent or a roof-shaped wedge. The basket of blue tunics reads as a grey metal bin with a blue sheet in it, and the draped tunic reads as a blue panel hanging off a box. This is what holds Specific and Serves the game at 3. `1200_laundromat_table_stand.jpg`, `1200_laundromat_table_seat.jpg`, `1200_laundromat_chairs_seat.jpg`, `1200_laundromat_chairs_stand.jpg`.
3. **Dryer backs show door rings in the service corridor.** On the corridor side of the bulkhead, the dryers show round rusted rims like the loading doors, so the back of the dryer model reads as a front. A service corridor should show lint-trap panels, gas cocks and the ducts. `1200_laundromat_behind_a.jpg`, `1200_laundromat_behind_b.jpg`.
4. **The back window has no glass.** Neither `BackWindows` (inside) nor `TownWild`'s planned-glass framing (outside) draws a pane. From the yard, the opening shows the white cracked bulkhead partition behind it as a flat, glowing white rectangle, unlike any other window on the block. `1200_laundromat_back_outside.jpg`, `1200_laundromat_behind_b.jpg`.
5. **The straight way out does not read from the door.** `reading.md` says you come in facing the aisle to the bulkhead doorway and "through it, the propped back door". Through the doorway the shots show a grey door leaf and brick, with no yard and no daylight. `1200_laundromat_inside_stand.jpg`, `1200_laundromat_inside_ots.jpg`, `1200_laundromat_inside_seat.jpg`.
6. **The folding-table seat has no seat.** The seated camera at `laundromat_table` sits just above a 0.9 m standing-height table with no stool or chair, and nothing shows that Deb sits on the table. `1200_laundromat_table_seat.jpg`.
7. **The change machine reads as a fuse box.** The grey box with a dark square on the stair-hall wall looks like an electrical panel, and the green soap machine beside it reads as the change machine. `1200_laundromat_table_stand.jpg`, `1200_laundromat_table_ots.jpg`.
8. **The payphone is oversized and on a post.** A deep hood on a pedestal stands against the west wall, like a street kiosk moved indoors. It dominates the front corner at standing height. `1200_laundromat_machines_stand.jpg`, `1200_laundromat_machines_seat.jpg`, `1200_laundromat_chairs_ots.jpg`.
9. **The chase end at the front of the island reads as a free-standing dark post**, not as pipework between the two rows of washers. `1200_laundromat_inside_stand.jpg`, `1200_laundromat_inside_seat.jpg`.
10. **Two of five cameras are pulled in.** The camera at `laundromat_inside` is pulled in to 1.44 m by the door leaf (`Leaf_R`), and the one at `laundromat_chairs` to 1.48 m by the building. The view from the door is tight on the island. `interiors.txt`, `1200_laundromat_inside_stand.jpg`, `1200_laundromat_chairs_stand.jpg`.
11. **The corridor boards look new.** They are even, bright pine, not floorboards from the 1920s left bare for fifty years, which weakens the time layer they are meant to carry. `1200_laundromat_back_inside.jpg`, `1200_laundromat_behind_a.jpg`.
12. **The reading and the shots disagree on the shop door.** `reading.md` calls it "the front's double door"; outside and inside it is a single leaf. `1200_laundromat_front.jpg`, `1200_laundromat_machines_stand.jpg`.
13. **Minor, exterior:** the fire-escape platform at the back has no ladder or stair down. `1200_laundromat_back_outside.jpg`.

Fixing 1 and 2 would most likely raise Light, Specific and Serves the game to 4, which would pass. Defects 3 to 5 are what stand between One building and Built in and a 5.
