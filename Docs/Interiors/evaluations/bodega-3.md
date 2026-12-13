# Sunny's Corner Market: base interior evaluation 3 (stage 1)

Evaluator: independent, tree at f082546. Evidence: the 22 shots at 12:00 in `Docs/Interiors/bodega/` and `interiors.txt`, read first and on their own. Then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/bodega/reading.md`, `Bodega`, `Counter`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass` and `WindowSills` in `BuildingInteriors.cs`, the shop front in `BuildingBuilder.cs` and `BuildingFacade.cs` (`ShopDoorBay`, `Storefront`, `ShopWindows`), the place entry in `harlan_mills.json`, the `bodega` mood in `daylight.json`, `Docs/Interiors/base/verify.txt`, and the files for sunny, priya, cody, tyler, luis and tess. I took no shots of my own and did not run the game. Measurements below are worked out from the code.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A corner grocery under a flat that you can read from the shots alone: counter by the door, coolers on the stockroom partition, a private door to the stair. The stockroom is a bare corridor and nothing but the front door leads outside |
| One building | **3** | The two display windows, the sill, the transoms and the views in and out agree well. But the glass panel beside the shop door is a window from the street and a plaster wall from inside |
| Built in | 4 | Counter with return, back counter and cigarette rack, cased opening with swing doors, soffit, dairy case, sills, radiators, dado rail, tin ceiling with hung lights. The stockroom's fittings are in no shot and the Gills' door is a picture |
| Specific (stage 1 level) | 4 | The clicking dairy case, the two stools at the end of the counter, the cigarette wall and the shutter are all Sunny's. The price list on the wall is the Wash-O-Mat's, and Sunny's side of the counter is a solid panel |
| Light (sources only) | 4 | Windows, five hung fittings with one dead, the cooler glow, the dairy case lamp and a stockroom bulb are all in the code, and the mood is in `daylight.json`. The stockroom bulb is in no shot, and the fittings read as modern flat panels |
| Works in play | 4 | Every anchor is reachable, and both counter conversations face each other. The till stands directly between Sunny and the customer, the door view misses the counter, and the front aisle is 0.78 m |
| Serves the game | 4 | You can see the dairy case from the door, the cigarettes are behind Sunny's head, and Priya's stool faces the homework stool across the counter. A player could act on each of these |
| **Average** | **3.86** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | One building is 3, and the average is under 4 |
| **Result** | **FAIL (return)** | A narrow fail. Defect 1 alone decides it |

Lived in is not scored because it is a stage 2 criterion. Traces of named people, wear and lighting mood are also left to stage 2. The unbuilt stair hall and flat, the width of the aisles and openings, and the door picture, awning and sign outside are not penalised.

## What it reads as having been built as

My note, written from the shots before I read any doc: *"The ground floor of an old two-storey brick corner building, built as a shop with a flat over it. One square sales room behind a glazed front, a narrow store room across the back behind a partition, and a private door in the side wall to a stair with its own street door. Drinks coolers under a boxed bulkhead and hung lights under a pressed tin ceiling were added later."*

That matches the reading: a 1920s corner grocery under a flat, with the stair hall down one side and the stockroom across the back. The plan reads well in `1200_bodega_inside_ots.jpg`, `1200_bodega_ots.jpg` and `1200_bodega_priya_stand.jpg`. The counter is by the door and the window, where one person can watch the door, the till and the aisles. The gondolas are low enough to see over. The swing doors and the soffit show that the back wall is a partition with something behind it.

Two of the three time layers show. The tin ceiling with lights hung under it is clear in every wide shot, and so is the soffit. "Lino over the old boards" does not show. The floor reads as new white tile, and no board is visible anywhere.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes.** With the gondolas, coolers, stools, cash machine, chest, rack and till gone, these remain:
- the front wall with two sill-height windows, their reveals and a radiator under each;
- the L-shaped panelled counter, the back counter and the cigarette rack;
- the partition with its cased opening, swing doors and sign plate;
- the soffit, which then hangs over a gap that says "coolers go here";
- the enamel dairy case, which is built as part of the room;
- the stair wall with its dado rail and framed private door;
- the tin ceiling and the five fittings on rods;
- the concrete-floored stockroom.

Together they still say "corner shop". The weaknesses:
- The stair wall is flat. Its door is a picture on the wall with a frame round it, not a leaf in an opening.
- The stockroom, with the shelving and crates out, is an empty corridor. Its mop sink and bulb are the only fixed things, and no shot shows them.
- The floor carries no trace of the older building.

## Defects, ranked

1. **The glass beside the shop door exists outside and not inside.** `ShopDoorBay` builds a see-through display window between the shop door and the next pier. By the code it runs from x 1.85 to 2.78, from a 0.62 m sill to the window head. `Bodega` plasters the inside of the front wall round the two bay windows and the door only, so that glass is covered. From the street you look through it at the lottery terminal and the counter (`1200_bodega_front.jpg`, left of the door). From inside, the same stretch is blank plaster from the door frame to the next window (`1200_bodega_ots.jpg`, `1200_bodega_stand.jpg`, `1200_bodega_priya_stand.jpg`, right of the door). This fails the hard check "every window and door matches the exterior". Its sill is also 0.62 m against 0.7 m for the bay windows.
2. **The till stands in the line between Sunny and the customer.** The register is at `km + 0.1` on the counter. `bodega` and `bodega_counter` are both at `km`. In `1200_bodega_counter_stand.jpg` the till and its pole display sit dead centre, where Sunny's chest and chin will be. In `1200_bodega_counter_seat.jpg` it hides him completely. This is the main conversation in the building.
3. **The Wash-O-Mat's price list hangs in Sunny's shop.** `poster_prices` on the stair wall is the laundromat's sign: "WASH-O-MAT, washers take quarters". The title is readable in `1200_bodega_ots.jpg` and `1200_bodega_priya_stand.jpg`.
4. **The view from the door misses the counter.** `bodega_inside` faces the coolers. In `1200_bodega_inside_stand.jpg` and `1200_bodega_inside_seat.jpg` only the corner of the counter is in frame, and the till and Sunny's place are out of it. `1200_bodega_inside_ots.jpg` just catches the till at the left edge. The playbook asks that the first view show the most important thing in the room, and here that is Sunny.
5. **The front aisle is 0.78 m.** The ice cream chest's back edge is 0.9 m from the front wall, and the front gondola's face is 1.68 m from it. That leaves 0.78 m for a metre of length, under the 0.9 m minimum and under the 1 m agent. It is the direct way from the Gills' private door to the counter. The other route, by the stair wall and the middle aisle, is clear, so every anchor is still reachable. No shot shows this strip. `1200_bodega_priya_stand.jpg` shows the chest and the gondola end from across the shop.
6. **Sunny's side of the counter is a solid panelled box.** `Counter` draws one closed box. Sunny sells loose cigarettes "from under the counter", and Priya found the bank statement "in the drawer under the till". There is no shelf, drawer or knee space. Shots: `1200_bodega_seat.jpg`, `1200_bodega_priya_seat.jpg`, `1200_bodega_ots.jpg`.
7. **The seated views are half panelling.** At seat height the counter front fills the lower half of the frame on both sides: `1200_bodega_homework_seat.jpg`, `1200_bodega_seat.jpg`, `1200_bodega_priya_seat.jpg`. The homework stool sits against a flush panel with a 4 cm overhang, so a child doing sums there has nowhere to put his knees.
8. **The stockroom shows none of what the reading claims.** The mop sink and the bare bulb are at the stair end, behind the `bodega_stock` camera. `1200_bodega_stock_ots.jpg`, `1200_bodega_stock_stand.jpg` and `1200_bodega_stock_seat.jpg` show a bare corridor with no light fitting. The "steel shelving" is the shop's lit retail picture (`shelf_grocery`), so the back room reads as another aisle. The camera is also pulled in to 1.28 m.
9. **Two counter fittings misread.** The lottery terminal is a plain grey box with an orange face. It reads as a microwave or a safe (`1200_bodega_counter_stand.jpg`), and from Sunny's side as a blank cube filling a quarter of the frame (`1200_bodega_stand.jpg`, `1200_bodega_seat.jpg`). The "coffee" is an espresso machine (`1200_bodega_homework_stand.jpg`), where a dollar-a-cup shop would have a pot on a hot plate. The money wire machine that Luis and Priya use is nowhere.
10. **The ice cream chest stands against a radiator.** Under the stair-side window the chest covers the radiator and touches it, so one of the two radiators is in no shot. See `1200_bodega_priya_stand.jpg`, where the chest sits under the LOTTO window. A freezer would not be put against the heat.
11. **The hung lights read as the wrong fitting.** The reading says "fluorescent strips hung below the tin on rods". The shots show thin flat panels, 1.2 m by 0.6 m, each on two rods (`1200_bodega_ots.jpg`, `1200_bodega_inside_ots.jpg`). They read as newer flat panels, not as 1980s tubes. There are five in the shop with four lit, which is above the playbook's range of one to four with at most half bright.
12. **Small points.**
    - A paler patch surrounds the shop door inside, up to the window head. The hole in the plaster is larger than the door (`1200_bodega_ots.jpg`, `1200_bodega_stand.jpg`).
    - The coolers stand 0.3 m apart with the partition showing between them, under a soffit that says they were built in as one run (`1200_bodega_coolers_ots.jpg`, `1200_bodega_coolers_stand.jpg`).
    - Four of the seven cameras are pulled in, to between 1.23 m and 1.44 m (`interiors.txt`). The shots still read, so this is noted and not marked down.
    - A 9.3 m stockroom with no door or window to the outside is unusual for this type. The town plan gives the place no back door, so it is recorded here and not marked down.

Credit where it is due:
- The view in from the street is the best thing here. `1200_bodega_front.jpg` shows the cigarette rack, the counter and the lottery terminal through one window, and the dairy case, a gondola and the Gills' private door through the other, under a LOTTO sign that reads backwards from inside (`1200_bodega_priya_stand.jpg`).
- The bay windows agree with the outside: same bays, a 0.7 m sill, the transom lights and the awning seen through them (`1200_bodega_counter_ots.jpg`, `1200_bodega_homework_ots.jpg`).
- The counter is planned for people. Sunny faces the shop and the customer faces him. Priya's stool and the homework stool face each other across the end of the counter, 1.6 m apart (`1200_bodega_homework_ots.jpg`, `1200_bodega_priya_ots.jpg`).
- The dairy case is its own old white piece, different from the three coolers, at the end of the row where you see it from the door (`1200_bodega_inside_ots.jpg`, `1200_bodega_coolers_ots.jpg`). It is Sunny's first trouble made into a thing you can see.
- The dead fitting is over the back aisle on the stair side, as the reading says (`1200_bodega_inside_ots.jpg`).
- `TownBatch.Verify` passes at this commit, and all seven bodega anchors are reachable.

## What would lift it to a pass

1. Open the door's side glass inside. Add its opening to the plaster holes in `Bodega`, give it a sill and reveal, and agree one sill height with the owner of the front. This alone lifts One building to 4 and the average to 4.0.
2. Move the till about 0.5 m toward the door end, or move the two anchors toward the return, so Sunny's face is clear from `bodega_counter`.
3. Replace the Wash-O-Mat price list with something of Sunny's.
4. Pull the ice cream chest off the radiator and clear of the front gondola, so the front aisle is at least 0.9 m.
5. Open Sunny's side of the counter: a shelf and a drawer under the till, and knee space at Priya's stool. Give the shop side an overhang at the homework stool.
6. Turn `bodega_stock` to face the mop sink and the bulb, or move them into view, and give the stockroom plain steel shelving.
7. Turn or move `bodega_inside` so the first view takes in the till.
8. Make the lottery terminal and the coffee read as what they are, and add the wire machine.
