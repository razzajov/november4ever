# Sunny's Corner Market: base interior evaluation 2 (stage 1)

Evaluator: independent, tree at 26ab4af. Evidence: the 24 shots at 12:00 in `Docs/Interiors/bodega/` and `interiors.txt`, read before any doc. Then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/bodega/reading.md`, `Bodega`, `Counter`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass`, `WindowSills` and `Radiator` in `BuildingInteriors.cs`, the shop front bays in `BuildingBuilder.cs`, the `bodega` entry in `harlan_mills.json` and `daylight.json`, and the files for sunny, priya, cody, tyler, luis and tess. `Docs/Interiors/base/verify.txt` (RESULT: PASS, all eight bodega anchors reachable) was relied on as given.

Limits of this evidence. I did not take my own shots. There are no after-dark shots, no walk-through, and no shot of the side or back of the building. There are no pegs for this place in the repo (`visual-refs/interiors/` is absent), so nothing was compared side by side with a photo.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Reads from the shots alone as a corner shop under a flat: counter by the door, coolers on a back partition, stock behind, a private door to the stair. The stockroom reads as a corridor and the shop floor is half empty |
| One building | 4 | Same bays, sills and glass in and out; the rack and counter show from the street and the street shows from the counter. The door bay is rough render inside, and the door says PUSH on both faces |
| Built in | 4 | Counter with return, back counter, stair wall and door, cased opening, soffit, sills, radiators, tin ceiling with hung lights. The rack is a photo of another shop and the mop sink is a grey block |
| Specific (stage 1 level) | **3** | Two stools and a sweets rack say "these people". But there is no dairy case, no milk, no shutter and no stockroom door, and all four are in the files |
| Light (sources only) | 4 | Windows, four hung strips, cooler glow and a stock bulb are placed, and the counter is dimmer than the floor. The dead strip does not read as dead |
| Works in play | 4 | Wide routes, every anchor reachable, no camera through a wall, and the counter shot frames a face against the rack. Four of seven cameras are pulled in, and the first view from the door misses the counter |
| Serves the game | 4 | Priya's stool beside her father, the homework stool across from her, the private door and the rack behind Sunny all point at people. The dairy case, which the player can fix, is not there |
| **Average** | **3.86** | 27 / 7 |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | The three gated criteria are 4 and nothing is below 3, but the average is under 4 |
| **Result** | **FAIL (return)** | One point short. Defects 1 to 3 are enough to close it |

Lived in is not scored. Traces of named people, wear and lighting mood are stage 2 and were not penalised.

Hard checks (gate 1), as far as the evidence goes: `reading.md` exists and names the plan type (pass, though it names no real building or peg). Openings match the exterior (pass, from code and shots). Real wall thickness, 0.25 m (pass). Anchors reachable (pass, from `verify.txt`). Camera through walls at anchors (pass in the stills; the walk was not seen). Five built-in elements (pass). Two time layers (pass: tin ceiling against hung lights, coolers and soffit). Light sources marked (pass).

## What it reads as having been built as

My note, written from the shots before any doc: *"The ground floor of an old two-storey brick corner building, built as a shop with a flat above that has its own street door. Inside it is a neighbourhood convenience store: till and cigarettes by the front window, a wall of drinks coolers under a boxed soffit on a back partition, and a narrow stock passage behind it."*

That matches the reading: a 1920s corner grocery under a flat, stair in its own hall, stockroom across the back, counter by the door, coolers added in the 1980s. The plan reads. What does not read is the age. Only the embossed ceiling says 1920s (`1200_bodega_ots.jpg`), and the "lino over old boards" looks like new white ceramic tile (`1200_bodega_inside_stand.jpg`).

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, just.** With the gondolas, coolers, cash machine, chest, stools and rack gone, these stay:
- the stair hall's wall with its panelled door near the street;
- the stockroom partition with its cased opening;
- the boxed soffit where the coolers stood;
- the panelled counter with its return, and the back counter;
- two shop windows with deep sills and a radiator under each;
- the tin ceiling with four lights hung below it on rods;
- skirting, and the concrete floor change at the stockroom.

That is still a shop under a flat, not a box. Three weaknesses:
- The shop floor is one clear span of 9.3 m under a flat, with no beam, post or chimney breast. A 1920s brick building would show how the upper floor is carried.
- The stockroom becomes a bare passage 2.3 m deep with a block in one corner. Nothing in it is built in except the sink.
- There are no pipes, no fuse board, no door closer and no shutter. The radiators have nothing feeding them but a stub.

## Defects, ranked

1. **There is no dairy case and no milk.** The story line is a shop that "sells milk at a mark-up until midnight". Sunny's file turns on the dairy case: it clicks, it dies, it costs 300 dollars of milk, and fixing it is one way the player helps him. Priya says "Milk's in the cooler on the floor. The case died." The base has four identical drinks coolers full of soda and nothing else. Shots: `1200_bodega_coolers_ots.jpg`, `1200_bodega_coolers_stand.jpg`, `1200_bodega_inside_stand.jpg`. Fix: make one unit an open dairy case (different shape, older, its own light), in view from the counter and the door. Leave floor space beside it for the ice cooler that stage 2 will need.
2. **The stockroom is a corridor with shop shelves, and it has no door.** Sunny's file has the player hear his voice "through the stockroom door". The base has a 1.9 m opening with nothing in it, so the one private place in the shop is open to the whole floor. Its shelving is the same lit retail picture as the gondolas, so it reads as a second sales aisle, not steel stock shelving with cases. The "EMPLOYEES ONLY" plate is blank. The mop sink is a solid grey block with a bent pipe. The bare bulb is above the anchor and is in no shot. Shots: `1200_bodega_stock_ots.jpg`, `1200_bodega_stock_stand.jpg`, `1200_bodega_stock_seat.jpg`, `1200_bodega_coolers_ots.jpg` (right edge). Fix: hang a door propped open (`HangDoor` takes `propped`), use plain steel shelving with cartons, give the sink a rim and a basin, and move the bulb to where the camera can see it.
3. **No shutter on the front.** The files use it three times: the slur sprayed "across the shutter", "the shutter half down" at closing, "the shutter up" on Sunday. The front has an awning and no shutter box, guides or rolled curtain, outside or in. Shots: `1200_bodega_front.jpg`, `1200_bodega_priya_stand.jpg`. Fix: a shutter housing over the door and windows, with guide rails, agreed with the exterior.
4. **The cigarette rack is a photograph of a different shop.** The picture shows shelves, a counter top and a panelled counter front, hung flat on the wall in a dark frame. It reads as a framed photo of a kiosk, with a second counter inside it. Shots: `1200_bodega_counter_stand.jpg`, `1200_bodega_counter_seat.jpg`, `1200_bodega_homework_stand.jpg`. This is the wall behind Sunny in every conversation, and the loosies are his central secret. Fix: a picture of packs only, or real shallow shelves with pack fronts.
5. **The door bay is rough render on the inside.** Around and above the shop door, floor to ceiling, the wall is a pale stippled slab, not the room's plaster. It reads as the back of the outside wall. There is no transom, head or closer. The door says PUSH on its inside face as well as its street face. Shots: `1200_bodega_priya_stand.jpg`, `1200_bodega_priya_ots.jpg`, `1200_bodega_ots.jpg`, against `1200_bodega_front.jpg`. Fix: plaster the bay, add a frame, a transom and a closer arm (Tyler mended the closer, so it will be wanted in stage 2), and make the inside plate say PULL.
6. **The first view from the door misses the counter.** From `bodega_inside` you look straight at the coolers. The counter is cut by the left edge, and Sunny's place by the till is at or beyond the edge of the frame. Shots: `1200_bodega_inside_stand.jpg`, `1200_bodega_inside_seat.jpg`, `1200_bodega_inside_ots.jpg`. The playbook asks for the most important thing in the room in the first view. Fix: turn the anchor some 30 degrees toward the counter, or bring the till end of the counter nearer the door line.
7. **The shop floor is too empty for a corner shop.** Two short gondolas (2.85 m) stand in a 9.3 m by 7.0 m room. The stair wall, 7 m long, carries one magazine rack. The side wall between the counter return and the coolers is bare. Shots: `1200_bodega_stand.jpg`, `1200_bodega_priya_stand.jpg`, `1200_bodega_homework_ots.jpg`. The wide aisles are accepted because of the 1 m walking agent. Bare walls are not excused by that: wall shelving 0.35 m deep costs no route. Fix: shelving along the stair wall from the private door to the stockroom opening, and something on the wall beside the coolers.
8. **The dead strip does not read as dead, and one light has no fitting.** The reading says the back strip on the stair side is dead. In the shots all four panels are pale and bright; nobody would pick the dead one. Shots: `1200_bodega_inside_ots.jpg`, `1200_bodega_priya_ots.jpg`, `1200_bodega_ots.jpg`. The cooler glow is a point light hung in the air in front of the row, and it makes a hot patch on the partition between the second and third coolers. Shot: `1200_bodega_coolers_ots.jpg`. The fittings also read as modern flat panels on rods, not 1980s tube strips. Fix: a dark diffuser for the dead one, the cooler light inside the soffit or the units, and a tube shape for the strips.
9. **The coolers stand apart.** There are gaps of about 0.3 m between the units, with their dark sides and the lit wall showing. A built-in row under a soffit is packed tight. Shots: `1200_bodega_coolers_ots.jpg`, `1200_bodega_coolers_seat.jpg`, `1200_bodega_coolers_stand.jpg`. Fix: close the row up, or put filler panels between.
10. **The stair-side window is blocked from both sides.** Inside, the cash machine and the ice cream chest stand against it. Outside, the ice chest and the vending machine stand in front of it. From the street you see little through it, and from inside you see the back of a red machine. Shots: `1200_bodega_front.jpg`, `1200_bodega_priya_stand.jpg`, `1200_bodega_stand.jpg`. Fix: move the cash machine to the stair wall, or the vending machine to the pier.
11. **Four of seven cameras are pulled in.** `bodega` and `bodega_priya` to 1.23 m, `bodega_stock` to 1.28 m (all by the shell), `bodega_inside` to 1.44 m by the door leaf. None goes through a wall and the frames hold up. But `bodega` is where the game sends everyone today. Source: `interiors.txt`; shots `1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`, `1200_bodega_stock_ots.jpg`. Fix: move the two counter anchors 0.3 m off the back counter, and the stock anchor 0.5 m further from the stair wall.
12. **Small things.**
    - The homework stool stands at a flat panelled front with a 4 cm overhang, so whoever sits there has nowhere to put their knees. `1200_bodega_homework_ots.jpg`, `1200_bodega_homework_seat.jpg`.
    - The till's clock reads 10:08 in shots taken at 12:00. `1200_bodega_stand.jpg`, `1200_bodega_priya_ots.jpg`.
    - The lottery terminal is a dark box with an orange square, and nothing marks where Luis wires money. `1200_bodega_counter_stand.jpg`.
    - The PRIVATE plate on the Gills' door is blank. `1200_bodega_stand.jpg`.
    - There is no back or side door, so every delivery crosses the shop. The reading says so honestly. It is plausible, but it is unusual for a shop with a stockroom across the back.

A note on the data, not scored: `luis.json` calls Sunny "her" and puts the shop "on Mill Street". Sunny's own file says he is a man and the shop is on Tanner at Garrow.

## Credit where it is due

- **The front agrees with itself.** Through the left window from the street you see the counter and the cigarette rack. Through the right you see the coolers. From the counter you see the awning's edge and the houses across the road. The neon LOTTO reads backwards from inside, as a real one does. Shots: `1200_bodega_front.jpg`, `1200_bodega_counter_seat.jpg`, `1200_bodega_priya_stand.jpg`. `FrontGlass` uses the builder's own bays, so this agreement is by construction.
- **The counter is planned for people.** One person behind it can see the door, the till and over both gondolas (`1200_bodega_stand.jpg`). Priya's stool is behind it beside her father, and the homework stool is across the corner from her. The staff way in is past the window radiator, which fits Priya's line "you can sit there, it's warm".
- **The customer's view is the right picture.** `1200_bodega_counter_ots.jpg` frames the till, the place where Sunny stands, the rack behind him and the street in the window.
- **The counter is dimmer than the floor.** No strip hangs over it, which suits Priya's line that the light is better on the bus.
- **The sweets are at a child's height** on the customer's side (`1200_bodega_counter_seat.jpg`).
- **The soffit and the hung lights under tin** are a real second time layer that shows in every wide shot.

## What would lift it to a pass

In priority order:
1. Add the dairy case, with milk, in view from the counter.
2. Make the stockroom a stockroom: a door, stock shelving, a real sink, a bulb you can see.
3. Add the shutter to the front.
4. Replace the cigarette rack picture.
5. Plaster and frame the door bay; PULL on the inside.
6. Turn the `bodega_inside` view toward the counter.
7. Shelve the stair wall.
8. Make the dead strip look dead and house the cooler light.

Items 1 to 3 should move Specific to 4, which brings the average to 4.0. Items 4 to 8 give the margin.
