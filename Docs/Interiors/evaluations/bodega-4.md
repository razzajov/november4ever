# Sunny's Corner Market: base interior evaluation 4 (stage 1)

Evaluator: independent, tree at f082546. Evidence: the 22 shots at 12:00 in `Docs/Interiors/bodega/` and `interiors.txt`, looked at first and on their own. Then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/bodega/reading.md`, `Bodega`, `Counter`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass`, `WindowSills` and `Radiator` in `BuildingInteriors.cs`, the shop front bays and room sizing in `BuildingBuilder.cs`, the plan in `harlan_mills.json`, the `bodega` mood in `daylight.json`, `poster_prices.png`, and the files for sunny, priya, cody, tyler, luis and tess. `Docs/Interiors/base/verify.txt` was relied on for reachability (all eight bodega anchors reachable). I took no shots of my own: these are the fixed-camera shots at this commit. I did not read `bodega-1.md` or `bodega-2.md`.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | The corner shop under a flat reads from the shots alone: side stair behind a wall, counter by the door, stockroom across the back. But there is no way out at the back, and the shop floor is thinly fitted for a grocery |
| One building | 4 | The bays, glass, sills, awning, neon and the Gills' two doors agree inside and out by construction, and the street view through the glass shows the same counter. Only one outside shot exists, and the stair hall is an empty space behind its wall |
| Built in | 4 | Panelled counter, back counter and rack, stair wall with a cased private door and dado rail, cased swing doors, cooler soffit, sills, a radiator, tin ceiling, hung lights. The signs are blank plates and there is no counter flap |
| Specific (stage 1 level) | 4 | Two stools facing each other across the counter end, sweets at a child's height and the old dairy case are these people's shop. A Wash-O-Mat rules poster hangs on the wall, and the lottery terminal is a blank box |
| Light (sources only) | 4 | Two windows, five hung strips (one dead), the cooler and dairy glow and a stockroom bulb are all placed. The bulb is in no shot and the second window is blocked from both sides |
| Works in play | 4 | Every anchor reachable, aisles wide, Sunny and the customer face each other. Four of seven cameras are pulled in (none under 1.2 m), the till sits on the line of talk, and the first view from the door misses the counter |
| Serves the game | 4 | The counter end is set up for Priya drilling Tyler and Cody, Sunny sees the door and both aisles, and the private door says the family lives over the shop |
| **Average** | **4.0** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met, with no margin** | |
| **Result** | **PASS (narrow)** | Fix defects 1 to 4 before stage 2 dressing starts |

Lived in, traces of named people, wear and lighting mood are stage 2 and are not scored.

## What it reads as having been built as

My note, written from the shots before I read any doc: *"A two-storey brick shop-with-flat-over, built as a corner grocery. One deep shop room behind plate glass and an awning, the counter at the front window down one side wall, a cooler row under a boxed bulkhead, double swing doors to a back stockroom, and a separate street door for the flat upstairs."*

That is the reading's plan. The side stair behind its wall, with a street door outside (`1200_bodega_front.jpg`) and a panelled door inside (`1200_bodega_stand.jpg`), is what tells you it is a shop under a home. The counter position tells you one person runs it (`1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`). The time layers show: tin ceiling, strips hung under it, coolers under a later soffit, an ATM by the door.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes.** Take out the gondolas, coolers, ATM, ice cream chest, stools, magazine rack and till. What is left:
- the panelled L-shaped counter and the back counter with its rack;
- the stair wall with the private door, its frame and the dado rail;
- the stockroom partition with the cased swing doors;
- the soffit over the cooler row;
- the plate windows with sills, reveals and a radiator;
- the pressed tin ceiling with strips hung below it.

That is still a shop with a back room and someone's stair behind a wall. The weak part is the stockroom. With its shelf picture and two pallets gone it is a 2.3 m corridor with nothing visible in it (`1200_bodega_stock_stand.jpg`).

## Defects, ranked

1. **A Wash-O-Mat poster hangs in Sunny's shop.** `poster_prices` on the stair wall beside the private door is the laundromat's rules sheet. The texture reads "WASH-O-MAT, washers take quarters". The heading is legible in play. Shots: `1200_bodega_stand.jpg`, `1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`, `1200_bodega_priya_stand.jpg`, `1200_bodega_priya_seat.jpg`. Fix: remove it at stage 1 (line 1293 of `BuildingInteriors.cs`), or give the shop its own sheet.
2. **The lottery terminal is a blank dark box with an orange face.** It reads as a placeholder or a microwave. It is the largest thing on the counter after the till, and Sunny's and Luis's files both turn on it. Luis's Friday wire and phone card have no place at all. Shots: `1200_bodega_counter_stand.jpg`, `1200_bodega_counter_seat.jpg`, `1200_bodega_stand.jpg`, `1200_bodega_homework_ots.jpg`. Fix: build a terminal with a screen, keypad and ticket slot, and a small wire-and-phone-card stand at the same end.
3. **The till is on the line between Sunny and the customer.** `bodega` and `bodega_counter` share the same z, and the register is 0.1 m off it. From the customer's side the back of the till and its pole display fill the centre of the frame where Sunny's chest will be. From Sunny's side it covers the customer. Shots: `1200_bodega_counter_stand.jpg`, `1200_bodega_counter_seat.jpg`, `1200_bodega_stand.jpg`, `1200_bodega_seat.jpg`. Fix: slide the till about 0.4 m toward the door end, or both anchors the other way.
4. **The first view from the door does not show the counter.** `bodega_inside` looks straight at the coolers. The counter corner is at the left edge and Sunny's spot is about 70 degrees off the view. The playbook asks for the most important thing in the first view. Shots: `1200_bodega_inside_stand.jpg`, `1200_bodega_inside_seat.jpg`, `1200_bodega_inside_ots.jpg`. Fix: turn the inside anchor 25 to 35 degrees toward the counter, or bring the counter's door end 0.5 m nearer the door.
5. **The shop floor is thin for a grocery, and the grocery shelving is in the stockroom.** The shop has two gondolas of 2.4 m in a room of 9.3 m by 7.0 m, and 7 m of bare stair wall with a board, a rail and a rack. The stockroom carries a long retail shelf picture with a lit strip and price rails. So the shop looks under-stocked and the stockroom looks like an aisle. Shots: `1200_bodega_inside_stand.jpg`, `1200_bodega_priya_stand.jpg`, `1200_bodega_stock_ots.jpg`, `1200_bodega_stock_stand.jpg`, `1200_bodega_stock_seat.jpg`. Fix: put shallow wall shelving on the stair wall between the notice board and the private door (the passage stays 0.9 m or more), and give the stockroom plain steel racking with cases.
6. **No way out at the back.** The plan has no back door and no back window, and the reading only states it. A 1920s shop with a full-width stockroom nearly always has a yard door for deliveries and ash. The stockroom is a dead end 9.3 m long with its only door at one end. Shots: `1200_bodega_stock_ots.jpg`, and `interiors.txt` ("no back door"). Fix: with the exterior owner, add a back door to the stockroom, or show a bricked-up one inside and out as a time layer.
7. **The signs are blank plates.** EMPLOYEES ONLY over the swing doors is a plain grey board, and PRIVATE on the Gills' door is a plain white strip. Shots: `1200_bodega_inside_ots.jpg`, `1200_bodega_inside_stand.jpg`, `1200_bodega_coolers_ots.jpg`, `1200_bodega_stand.jpg`. Fix: lettered plates.
8. **The cooler row is three separate fridges with gaps.** Each has a bare black side, and lit wall shows between them. The dairy case holds blank white and orange blocks and does not read as milk. Shots: `1200_bodega_coolers_ots.jpg`, `1200_bodega_coolers_stand.jpg`, `1200_bodega_inside_stand.jpg`. Fix: butt the coolers together or close the gaps with filler panels. Give the cartons a milk face.
9. **The staff side is open to the door.** The counter stops 1.5 m short of the front wall with no flap or gate, right where customers come in. Shots: `1200_bodega_counter_ots.jpg`, `1200_bodega_ots.jpg`. Fix: a hinged flap shown raised, or a low gate. The agent's 1 m still fits.
10. **The second front window does no work.** Inside, the ice cream chest and the ATM stand in front of it and hide its radiator. Outside, the vending machine and ice chest cover it. Shots: `1200_bodega_priya_stand.jpg`, `1200_bodega_stand.jpg`, `1200_bodega_front.jpg`. Fix: move the ice cream chest off the window, and ask the shop-front job to shift the vending machine.
11. **Four of seven cameras are pulled in.** `bodega` and `bodega_priya` to 1.23 m, `bodega_stock` to 1.28 m, `bodega_inside` to 1.44 m by the door leaf (`interiors.txt`). The shots still frame well (`1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`), so this is a note. `bodega` is the one anchor the game uses today, so move it 0.2 to 0.3 m toward the counter.
12. **Evidence gaps.** No shot shows the stockroom bulb or the mop sink. Both are behind or above the `bodega_stock` camera (code lines 1339 to 1344). The door leaf is opaque dark from inside, so the reading's "glass of the door" gives no daylight (`1200_bodega_ots.jpg`). The door picture belongs to the shop-front job. Fix on this side: turn `bodega_stock` to face the sink end, or move the bulb to mid room.

## Credit where due

- **The counter end.** Priya's stool behind and the homework stool in front, 1.6 m apart and face to face, with nothing between them. This is the best choice in the room. Shots: `1200_bodega_homework_ots.jpg`, `1200_bodega_inside_ots.jpg`.
- **Sunny's view.** From his spot he sees the door, the till, both aisles end on, the cooler row and over the 1.4 m gondolas. Shot: `1200_bodega_ots.jpg`.
- **The soffit over the coolers** stops short of the stockroom doors and reads as a later fit-out. Shot: `1200_bodega_coolers_ots.jpg`.
- **Inside and outside agree.** The neon reads backwards from inside, the awning and the street show through the counter window, and the counter, rack and till show from the street. Shots: `1200_bodega_counter_ots.jpg`, `1200_bodega_priya_stand.jpg`, `1200_bodega_front.jpg`.
- **The sweets rack** at a child's height on the counter front, and the odd old dairy case at the end of the row. Shots: `1200_bodega_counter_ots.jpg`, `1200_bodega_coolers_ots.jpg`.
- **One dead strip** and the tin ceiling above the hung lights give two clear time layers. Shot: `1200_bodega_inside_ots.jpg`.

## Fixes, in priority order

1. Remove or replace the Wash-O-Mat poster (defect 1).
2. Build the lottery terminal properly and give the wire and phone cards a place (defect 2).
3. Take the till off the line between `bodega` and `bodega_counter` (defect 3).
4. Turn `bodega_inside` so the first view holds the counter (defect 4).
5. Shelve the stair wall, and refit the stockroom as a stockroom (defect 5).
6. Settle the back door with the exterior owner (defect 6).
7. Letter the two signs (defect 7).
8. Close the cooler gaps and face the milk (defect 8).
9. Add a counter flap or gate (defect 9).
10. Clear the second window, and nudge `bodega` forward (defects 10 and 11).
11. Retake the stockroom shots so the bulb and sink show (defect 12).

The pass has no margin. One point lost on any criterion fails the average. Items 1 to 4 are small and should land before stage 2.
