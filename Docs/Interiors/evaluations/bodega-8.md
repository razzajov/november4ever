# Sunny's Corner Market: base interior evaluation 8 (stage 1)

Evaluator: independent, tree at 08329a6. Evidence: the 24 shots at 12:00 in `Docs/Interiors/bodega/` and `interiors.txt`, looked at before any doc. Then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/bodega/reading.md`, `Bodega`, `ShopStrip`, `Counter`, `Stool`, `Room`, `Shell`, `FrontGlass` and `WindowSills` in `BuildingInteriors.cs`, `ShopDoorBay` and `DoorLites` in `BuildingFacade.cs`, the bay loop in `BuildingBuilder.cs`, the place and street entries in `harlan_mills.json`, the `bodega` mood in `daylight.json`, and the files for sunny, priya, cody, tyler, luis and tess.

Limits of the evidence:
- I could not take my own shots here. I used the shots in the folder. They are all at 12:00, so nothing after dark was judged.
- There is no walk-through. For walking I rely on the stated `TownBatch.Verify` pass (all seven anchors reachable) and on the code's dimensions.
- Four shots (`1200_bodega_coolers_seat.jpg` and the three `1200_bodega_stock_*.jpg`) carry an earlier time stamp (20:39) than the rest (21:02). They agree with the code at this commit, so I used them.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Counter by the door, coolers on a stockroom partition, a stair hall down one side: it reads from the shots alone. But the stair hall takes the street corner, the stockroom is a corridor with no back door, and the shop floor is half empty |
| One building | 4 | From the street you see the cigarette rack, the till and the coffee machine through the glass; from inside you see the awning, the piers and the neon backwards. One side light, not the two the reading says, and the door says PUSH on both faces |
| Built in | 4 | Counter with return and back counter, cigarette rack, soffit, dairy case, cased opening with swing doors, sills, radiators, dado rail, tin ceiling, strips on rods. The stockroom has almost none of it on show |
| Specific (stage 1 level) | 4 | Two stools facing each other across the counter end, sweets at a child's height, a dim counter: these are from the files. The clerk's side of the counter is a blank panel, and the lottery terminal is a dark box |
| Light (sources only) | 4 | Five strips with one dead and one half out, the soffit tube, the dairy case lamp and a stockroom bulb are all in code, and the mood exists. The stockroom bulb is in no shot |
| Works in play | 4 | Wide aisles, a clear line from door to coolers, and the across-the-counter framing is good. Three of seven cameras are pulled in, and the cash machine fills a third of the first view |
| Serves the game | 4 | Sunny can see the door, both aisles and both private doors from his spot; Priya and whoever she is teaching sit face to face. The window Cody watches trains from has no place to stand |
| **Average** | **4.00** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met** | On the line: every score is exactly 4 |
| **Result** | **PASS, with no margin** | Defects 1 to 5 should be fixed before stage 2 dresses the room |

Lived in, traces of named people, wear and lighting mood are stage 2. They are not scored and nothing was taken off for them.

Hard checks from the playbook, part 8:
- `reading.md` exists and names the plan: pass.
- Windows and doors match the outside: pass for the two front windows and the shop door (same `_windowBays` and `DoorLites` as the front). The reading says two side lights; one is built.
- Room fits inside the walls with real thickness: pass (0.25 m walls, 2.1 m hall, 9.3 m shop, 2.4 m stockroom, 7.1 m shop depth in a 12 by 10 m footprint).
- Anchors present and reachable, routes 0.9 m: pass, on the stated Verify run.
- Camera does not pass through walls: pass, by pulling in at three anchors.
- Five built-in elements: pass. Two time layers: pass (tin ceiling and dado rail; strips, soffit and coolers; cash machine).
- Light sources marked: pass.
- Console errors and simulation tests: not checked by me.

## What it reads as having been built as

My note, written before I read any doc: *"A small neighbourhood grocery on the ground floor of a two-storey brick block, older than its fittings: a pressed tin ceiling with strip lights hung under it later. Shop glass along the street side, the counter in the corner by the window with cigarettes behind it, drinks coolers along the back partition under a boxed soffit, two low shelf units, and a narrow stockroom behind the coolers. Two more doors in the far end wall go somewhere private."*

That is close to the reading: a 1920s corner grocery under a flat. What I could not tell from the shots is that there is a flat and a stair. The stair hall shows inside only as one closed door with a white plate (`1200_bodega_stand.jpg`, `1200_bodega_priya_stand.jpg`). That is fair while the flat is a later job.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, for the shop. Barely, for the stockroom.**

With the gondolas, coolers, cash machine, magazine rack, stools and ice cream chest gone, the shop still has:
- the L-shaped panelled counter with its back counter and cigarette rack;
- the boxed soffit and the white dairy case;
- the partition with its cased opening and swing doors;
- the stair hall wall with the private door and the dado rail;
- two deep sills with radiators under them, and the side light by the door;
- the tin ceiling with five strips on rods.

That still says "old corner shop, refitted in the eighties".

The stockroom keeps a concrete floor, a mop sink and a bulb. None of the three is in a shot. What the shots show is a corridor 2.3 m wide with a shop shelf on one wall (`1200_bodega_stock_stand.jpg`).

## Defects, ranked

1. **The corner of the Corner Market is a blank stair hall.** Garrow Street is at x = -104 and the building runs from x = -96 to -84. The Gills' door is at offset -4.5, so the stair hall is the end nearest Garrow, and the shop and counter are at the far end beside a neighbour's yard. A corner grocery puts the shop on the corner, with glass or a door to the side street, and the flat's door at the inner end. In `1200_bodega_front.jpg` the blade sign and the side road are at the right, with the flat's brown door under them. Inside, that whole end is the plain wall in `1200_bodega_stand.jpg`. Fix with the exterior's owner: move the Gills' door to the other end (the template already mirrors), or give the hall a window to Garrow and say so in the reading.
2. **The stockroom reads as a corridor with shop shelving.** It is 9.3 m by 2.3 m with no back door and no window. Its "steel shelving" is the retail `shelf_grocery` picture, lit and faced up like a sales aisle, in a black box (`1200_bodega_stock_stand.jpg`, `1200_bodega_stock_seat.jpg`). The mop sink and the bare bulb are behind and above the camera, so all three stock shots show neither (`1200_bodega_stock_ots.jpg`). Fix: steel racking with cases, not shop shelves. Turn the `bodega_stock` anchor to face the mop sink end, or move the bulb down the room, so the shots show the fittings. Decide with the exterior's owner whether a 1920s shop with a stockroom across the back really has no back door; if it stays, the reading should say why, not just "the plan has none".
3. **The shop floor is half empty.** Two gondolas about 2 m long stand in a 9.3 m by 7.0 m room. There is a clear field of white floor some 3 m wide in front of the counter and another in front of the coolers (`1200_bodega_inside_stand.jpg`, `1200_bodega_counter_ots.jpg`, `1200_bodega_homework_ots.jpg`, `1200_bodega_coolers_ots.jpg`). The 1 m agent explains 1.6 m aisles. It does not explain this. A shop that lives on a mark-up fills its walls. Fix: a third gondola or a longer pair, and wall shelving on the stair wall between the notice board and the private door, keeping every route at 1.6 m.
4. **The cash machine crowds the first view.** It stands 1.2 m from the door's centre line. From the door anchor it fills the lower left third of the frame (`1200_bodega_inside_ots.jpg`). Fix: move it along the front wall toward the magazine rack, or onto the stair wall by the private door.
5. **Three of seven cameras are pulled in.** `bodega` and `bodega_priya` to 1.23 m, `bodega_stock` to 1.28 m (`interiors.txt`). The two behind the counter still frame well (`1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`). The stockroom one has a door leaf across the left of the frame (`1200_bodega_stock_ots.jpg`). Fix: move Sunny and Priya 0.2 to 0.3 m toward the counter (they stand 0.5 m back from it now), and move the stock anchor further in from the doors.
6. **The clerk's side of the counter is a blank panelled wall.** Sunny sells loosies "from under the counter" and Priya keeps her books there. From behind, the counter has no shelf, no knee space and no drawer (`1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`, `1200_bodega_priya_seat.jpg`). Fix: open the clerk's face with a shelf under the top, and knee space at Priya's stool.
7. **The lottery terminal reads as a dark box with an orange square.** It is the largest thing on the counter and the nearest to the door (`1200_bodega_counter_stand.jpg`, `1200_bodega_counter_seat.jpg`, `1200_bodega_inside_stand.jpg`). From Sunny's side it is a featureless grey block (`1200_bodega_ots.jpg`). Fix: a sloped face, a screen and a slip tray, or order a prop.
8. **The soffit is a blank slab.** It runs from 2.0 m to the ceiling and is the biggest surface in the room (`1200_bodega_coolers_ots.jpg`, `1200_bodega_ots.jpg`). The reading says it carries "lights and pipes"; none show. Fix: a pipe run or two down to the cases, an access hatch, a vent grille.
9. **The shop door is the same picture on both faces.** It says PUSH from the street (`1200_bodega_front.jpg`) and PUSH from inside (`1200_bodega_ots.jpg`, `1200_bodega_priya_stand.jpg`). From inside it is an opaque grey panel, though the reading counts "the glass of the door" as daylight. This belongs to the shop front job; pass it on.
10. **The reading and the build disagree in small ways.** The reading says side lights "either side" of the door; `ShopDoorBay` makes one, and one is what shows (`1200_bodega_front.jpg`, `1200_bodega_counter_ots.jpg`). The reading does not list the ice cream chest, which is built against the stair wall (`1200_bodega_stand.jpg`), and the code comment puts it "under the window". Fix the reading and the comment.
11. **Cody's window has no place.** Sunny's file has Cody logging trains "from your window when it is raining". The only window on the shop side is behind the counter's open end, over a radiator, with the lottery terminal in front (`1200_bodega_counter_ots.jpg`, `1200_bodega_homework_ots.jpg`). The other is behind the magazine rack. Nothing is wrong yet, but stage 2 will want a spot. A small point.
12. **The private door is a flat picture on the wall,** with a frame but no reveal (`1200_bodega_stand.jpg`). Fine while it stays shut. It must become a real opening when the flat is built.

## Credit where it is due

- **Inside and outside agree where it counts.** `1200_bodega_front.jpg` shows the cigarette rack through the left window, the coffee machine and counter through the side light, and the private door through the LOTTO window. From inside, the neon reads backwards, and the awning, piers and the houses opposite are where they should be (`1200_bodega_priya_stand.jpg`, `1200_bodega_counter_ots.jpg`).
- **Sunny's spot does what a shopkeeper's spot should.** `1200_bodega_stand.jpg` takes in the shop door, both gondolas, the stockroom doors, the private door, the dairy case and the cash machine in one look, over shelves kept at 1.4 m for that reason.
- **The counter end is built for the scene the files ask for.** Priya's stool and the homework stool face each other across 0.6 m of counter (`1200_bodega_homework_ots.jpg`, `1200_bodega_priya_ots.jpg`). The sweets rack is at a child's height on the customer's face (`1200_bodega_inside_seat.jpg`).
- **The time layers show without dressing.** Pressed tin above, eighties battens on rods below it, one dead and one half lit (`1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`), an old dado rail on the stair wall, an old white dairy case beside three newer black coolers (`1200_bodega_coolers_ots.jpg`).
- **The first view from the door is the right one:** counter, cigarettes, stool, coolers (`1200_bodega_inside_stand.jpg`).

## Fixes, in priority order

1. Settle the corner with the exterior's owner: put the shop, not the stair, on Garrow, or justify and window the hall (defect 1).
2. Make the stockroom a stockroom: racking and cases, fittings in view of the anchor, and a decision on the back door (defect 2).
3. Fill the shop floor and the stair wall with shelving, keeping 1.6 m routes (defect 3).
4. Move the cash machine out of the door view, and bring the three pulled-in anchors off their walls (defects 4 and 5).
5. Open the clerk's side of the counter, and give the lottery terminal a shape (defects 6 and 7).
6. Break up the soffit (defect 8). Correct the reading and the code comment (defect 10).
7. Pass the door picture to the shop front job (defect 9).

This pass has no margin. One criterion dropping to 3 would fail the average. If fix 1 changes the plan's hand or the hall, the base should be judged again before stage 2 starts.
