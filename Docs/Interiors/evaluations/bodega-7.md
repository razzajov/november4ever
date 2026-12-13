# Sunny's Corner Market: base interior evaluation 7 (stage 1)

Evaluator: independent, tree at 08329a6. Evidence, in this order: the 24 shots at 12:00 in `Docs/Interiors/bodega/` and `interiors.txt`. Then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/bodega/reading.md`, and `Bodega`, `ShopStrip`, `Counter`, `Stool`, `Room`, `Shell`, `FrontGlass` and `WindowSills` in `BuildingInteriors.cs`, `ShopDoorBay` and `DoorLites` in `BuildingFacade.cs`, the room set-up in `BuildingBuilder.cs`, the `bodega` mood in `daylight.json`, the lot in `harlan_mills.json`, and the files for sunny, priya, cody, tyler, luis and tess. `TownBatch.Verify` was taken as given: all eight bodega anchors are on the NavMesh and reachable (`Docs/Interiors/base/verify.txt`).

Limits of the evidence:
- I did not take the shots myself. They are noon only. There is no after-dark set, no walk-through, and no shot of the side or back of the building.
- Four files are older than the rest: the three `stock` shots and `1200_bodega_coolers_seat.jpg` are stamped 20:39, `interiors.txt` 20:54, the other twenty shots 21:02. I could not tell whether the stockroom shots show this build.
- No pegs for this place are in the repo, so nothing was compared side by side with a photo.
- Ceiling height was judged by eye (about 3.3 m against the 2.0 m soffit lip). The code sets it to the ground storey height less 0.2 m.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | The corner store under a flat reads from the shots alone: stair hall down one side, counter by the door, coolers on the stockroom partition. The stockroom is a 2.3 m corridor with no way in for deliveries |
| One building | 4 | Two windows, door, both side lights, sills, awning and the reversed LOTTO neon all agree inside and out. The Gills' inside door is a picture on a wall, and the side and back were not shown |
| Built in | 4 | Tin ceiling, battens on rods, cooler soffit, sills and reveals, radiators, cased opening with swing doors, dado rail, panelled counter with a return, back counter and rack. No pipes, switches or fuse box, and the mop sink is never seen |
| Specific (stage 1 level) | 4 | A lottery-and-loosies corner market with a place for Priya and for whoever does sums. Sunny has no seat, his side of the counter is a solid box, and three key fittings are blank blocks |
| Light (sources only) | 4 | Windows, five battens (one dead, one with a tube out), the soffit tube, cooler and dairy glow are all visible and match the reading. The stockroom bulb is in no shot |
| Works in play | 4 | Every anchor reachable, counter and homework cameras clear and well framed. The camera at the door sits over the cash machine, three cameras are pulled in to about 1.25 m, and the stock anchor stands in its own doorway |
| Serves the game | 4 | Two stools face each other across the counter end within a step of Sunny, the dairy case is its own old machine, the private door is by the street, the stockroom is there for the phone call |
| **Average** | **4.00** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met** | By the narrowest margin: any one score dropping fails it |
| **Result** | **PASS** | Narrow. Defects 1 to 4 should be fixed before stage 2 dresses the room |

Lived in is not scored. Traces of named people, wear and lighting mood are left to stage 2.

## What it reads as having been built as

My note, written before I read any doc: *"A small corner grocery on the ground floor of a two-storey brick building with a flat over it. One sales room with a counter in the front corner by the door, a row of drinks coolers under a boxed soffit on the back partition, two low shelf units, and a long thin stockroom behind swing doors. A separate street door at one end of the front must go up to the flat."*

That matches the reading: a 1920s corner store under a flat, stair in its own hall, stockroom across the back, counter by the door, 1980s coolers. The plan reads without help. From Sunny's place you see the door, the till, both aisles and the Gills' door at once (`1200_bodega_ots.jpg`, `1200_bodega_stand.jpg`). From the door you see the counter, the cigarettes and the coolers (`1200_bodega_inside_stand.jpg`). The street door for the flat on the outside (`1200_bodega_front.jpg`) and the brown door in the far wall inside (`1200_bodega_priya_stand.jpg`) tell you there is a stair between them.

Two things read less well. The stockroom reads as a corridor, not a room (`1200_bodega_stock_ots.jpg`). And the 1920s layer shows only in the ceiling: the floor reads as new white tile, not lino over boards (`1200_bodega_inside_stand.jpg`).

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, for the shop.** With the gondolas, chest, cash machine, coolers, stools and papers gone, what stays is:
- the pressed tin ceiling with the battens hung below it on rods;
- the front wall with two windows, the door and its side lights, deep sills, reveals and a radiator under each window;
- the stair hall's wall with the panelled door and the dado rail;
- the partition with its cased opening and pair of swing doors;
- the boxed soffit with its tube, and the gap under it where coolers stood;
- the panelled counter with its return, and the back counter with the rack over it.

That is still a shop with a back room and someone's home behind a door. Nobody would take it for an office or a flat.

**Weaker for the stockroom.** Take out the shelving and the crates and it is a bare passage 9.3 m by 2.3 m with a concrete floor and, in code, a mop sink and a bulb that no shot shows. Nothing fixed says "stock": no delivery door, no window, no hatch.

## Defects, ranked

1. **The stockroom has no way in for goods and reads as a corridor.** `interiors.txt` says "no back door", and the reading accepts it: "deliveries come through the front". A 1920s grocery with a stockroom across the back had a back or side door, and this one stands on a corner. As built, every case of milk crosses the shop and passes through the swing doors. The room is 2.3 m deep and 9.3 m long, with shelving down one long wall. Shots: `1200_bodega_stock_ots.jpg`, `1200_bodega_stock_stand.jpg`, `1200_bodega_stock_seat.jpg`. Fix: give it a delivery door to the back or to Garrow Street, agreed with the exterior, or a bricked-up one as a time layer. Break the length with something fixed, such as a walk-in or the boiler.
2. **The camera at the door sits over the cash machine.** `bodega_inside` faces 125, so the over-the-shoulder camera lands above the cash machine at the front wall. Its grey top fills the lower left third of the frame, and the end of the front gondola fills the lower right. The notes call this camera "clear". Shot: `1200_bodega_inside_ots.jpg`. This is the first view of the shop. Fix: move the cash machine to the stair side of the window, or turn the anchor so the camera backs onto the door.
3. **Nothing is off square.** Every gondola, the chest, the cash machine, the papers and both stools are set dead parallel to the walls. Only one stack of crates in the stockroom is turned (8 degrees in code). Stage 1 asks for large furniture "pulled out, angled, blocking something slightly", most pieces 1 to 5 degrees off. Shots: `1200_bodega_stand.jpg`, `1200_bodega_priya_stand.jpg`, `1200_bodega_homework_ots.jpg`. Fix: skew the gondolas a degree or two, pull the chest off the wall, turn the cash machine and the stools.
4. **The stock anchor stands in the doorway, and the bulb and mop sink are never seen.** `bodega_stock` is 1.15 m inside the swing doors, on their centre line, so whoever stands there blocks the only way in. The camera is pulled to 1.28 m and a door leaf fills the left third of the frame. The bulb hangs directly over the anchor and the sink is behind the camera, so no shot shows either. Shots: `1200_bodega_stock_ots.jpg`, `1200_bodega_stock_seat.jpg`. Fix: move the anchor 2 m along the room, facing back toward the sink and the door, with the bulb ahead of it.
5. **Three fittings in the main frames are blank blocks.**
   - The lottery terminal is a dark cube with an orange square. From Sunny's side it is a plain grey box as big as the till (`1200_bodega_ots.jpg`, `1200_bodega_counter_stand.jpg`, `1200_bodega_counter_seat.jpg`).
   - The milk in the dairy case is rows of white and orange slabs, beside coolers with real bottles (`1200_bodega_coolers_ots.jpg`, `1200_bodega_stand.jpg`).
   - The PRIVATE and EMPLOYEES ONLY signs are blank plates (`1200_bodega_coolers_ots.jpg`, `1200_bodega_priya_stand.jpg`).

   Fix: a modelled terminal with a screen and slip tray, a milk picture or cartons with a printed face, and lettering on both signs.
6. **Sunny's side of the counter is a solid box, and he has nowhere to sit.** `Counter` builds one solid block with the same panelling on both faces. There is no shelf, drawer or kneehole on the staff side, though his file has loose cigarettes "from under the counter" and eighteen hours a day behind it. The only stool behind the counter is Priya's. Shots: `1200_bodega_priya_ots.jpg`, `1200_bodega_ots.jpg`, `1200_bodega_seat.jpg`. Fix: open the staff face with a shelf under the till, and give Sunny his own stool or chair.
7. **The Gills' inside door is a picture on the wall.** It is a `door_flat` panel with trim round it, not a leaf in an opening, and the hall behind it is solid. It holds up at a distance (`1200_bodega_stand.jpg`, `1200_bodega_priya_stand.jpg`). It is accepted for now because the flat is a later job, but it must become a real opening when the stair is built. Do not dress around it as if it were finished.
8. **The sweets rack shows groceries.** The rack down the counter front uses the `shelf_grocery` picture: boxes and bottles, the same as the gondolas and the stockroom. It reads as a third grocery shelf, not sweets at a child's height. Shots: `1200_bodega_inside_seat.jpg`, `1200_bodega_counter_seat.jpg`, `1200_bodega_homework_ots.jpg`. The same picture on the stockroom's "steel shelving" makes back stock look like a lit retail display (`1200_bodega_stock_stand.jpg`).
9. **The old floor does not show.** The reading claims lino over the old boards. The shop floor reads as new white ceramic tile, wall to wall (`1200_bodega_inside_stand.jpg`, `1200_bodega_homework_ots.jpg`). Surface wear is stage 2, but the time layer should be built in the base: a strip of boards at the threshold or behind the counter would do it.
10. **Small points on one building.** The door reads PUSH from inside as well as from the street (`1200_bodega_ots.jpg` against `1200_bodega_front.jpg`). The soffit is said to carry the coolers' pipes, and there are none (`1200_bodega_coolers_ots.jpg`). Three of seven cameras are pulled in to about 1.25 m by the wall behind the counter and the hall wall (`interiors.txt`); the frames are still good (`1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`).
11. **For the record, not scored against this job.** The game sends every local to `bodega`, which is Sunny's place behind the till. Until that changes, Tyler, Cody and Luis will stand behind the counter. The room is ready for the fix; the game is not.

## Credit where it is due

- **The counter end.** Priya's stool behind and the homework stool in front face each other across 0.6 m of counter, 0.85 m from where Sunny stands. Priya drilling Tyler on fractions with her father in earshot is built into the plan. Shots: `1200_bodega_homework_ots.jpg`, `1200_bodega_priya_ots.jpg`.
- **Sunny's view.** From his place he sees the door, the till, over both gondolas, the coolers and his own front door (`1200_bodega_stand.jpg`). The gondolas are kept to 1.4 m for that reason.
- **Inside and outside agree.** From the street you see the cigarette rack and the counter through one window and the private door through the other (`1200_bodega_front.jpg`). From inside you see the awning's underside, the street and the LOTTO neon in reverse (`1200_bodega_counter_ots.jpg`, `1200_bodega_priya_stand.jpg`). The windows have real reveals and sills at the outside height.
- **The dairy case is its own old machine,** white and open-fronted at the end of the cooler row. Sunny's file kills it one morning and Tyler mends it, so it needed to be a separate thing (`1200_bodega_coolers_ots.jpg`).
- **The light sources are honest.** Battens on rods under the tin, the back one on the stair side dead, one tube out over the counter, a tube under the soffit lip (`1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`, `1200_bodega_counter_ots.jpg`).
- **The counter frames well.** At `bodega_counter` the till is to one side, the cigarettes are behind where Sunny stands, and the camera is clear (`1200_bodega_counter_ots.jpg`).

## Fixes, in priority order

1. Give the stockroom a delivery door (or a blocked one) and something fixed that breaks its length. Agree it with the exterior.
2. Clear the first view: move the cash machine or turn `bodega_inside`, then retake `inside_ots`.
3. Put the large pieces off square and pull one or two off the walls.
4. Move `bodega_stock` out of the doorway so the bulb and the mop sink are in frame. Retake the three stock shots from this build.
5. Replace the three blank blocks: lottery terminal, milk, the two signs.
6. Open the staff side of the counter and give Sunny a seat.
7. Give the sweets rack and the stock shelving their own pictures.
8. Show the old boards somewhere in the base.
9. When the flat is built, make the private door a real opening.
