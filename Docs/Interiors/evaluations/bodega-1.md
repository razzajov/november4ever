# Sunny's Corner Market: base interior evaluation 1 (stage 1)

Evaluator: independent, tree at 26ab4af. Evidence: the 22 shots at 12:00 in `Docs/Interiors/bodega/` and `interiors.txt`, looked at before any doc. Then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/bodega/reading.md`, `Bodega`, `Counter`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass` and `WindowSills` in `BuildingInteriors.cs`, the shop front bays in `BuildingBuilder.cs`, the `bodega` mood in `daylight.json`, the plan entry in `harlan_mills.json`, and the files for sunny, priya, cody, tyler, luis and tess. `Docs/Interiors/base/verify.txt` was relied on for reach (all eight bodega anchors reachable). I did not run the game or take my own shots. There are no shots after dark, none of the back or side of the building from outside, and no pegs for this place in the repo to compare against.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | The corner shop under a flat reads from the shots alone: side counter by the door, coolers on a back partition, stockroom behind, the family's door. The shop floor is under-furnished, with a bare 7 m wall |
| One building | 4 | Same bays, same 0.7 m sills, same door, awning and street seen from inside, neon backwards inside, the flat's street door and the PRIVATE door agree. The door says PUSH on both faces, and the back and side could not be checked |
| Built in | 4 | Tin ceiling, cooler soffit, cased opening, L counter with back counter and rack, sills, radiators, hung strips. The private door is a flat picture, and the mop sink is in no shot |
| Specific (stage 1 level) | 4 | Two stools at the counter's end, sweets at a child's height, the loosie rack, the door to the flat. But the till is buried in the lottery terminal, there is no milk, and Luis has no wire point |
| Light (sources only) | **3** | Windows, four strips, cooler glow and a stock bulb are there. The strip the reading marks dead is lit, all four strips are bright, and the counter has no source of its own |
| Works in play | 4 | All anchors reachable, wide routes, both counter conversations face each other, the main counter camera is clear. Four of seven cameras are pulled in, to 1.23 m at worst |
| Serves the game | 4 | Sunny sees the door, the aisles and the family's door from his spot, with the cigarettes at his back. The homework end works. Nothing yet for the wire or the tab |
| **Average** | **3.86** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | The three gated scores are 4 and nothing is below 3, but the average is under 4 |
| **Result** | **FAIL (return)** | Close. Defects 1 to 4 are small fixes and would carry it |

Lived in is not scored because it is a stage 2 criterion. Wear, traces of named people and lighting mood are also left to stage 2 and were not penalised.

## What it reads as having been built as

My note, written from the shots before I read any doc: *"A corner convenience store on the ground floor of an old two-storey brick building with a flat above. One shop room with the counter down the side wall by the front window, drinks coolers across the back under a boxed soffit, two low shelf units, and a narrow stockroom behind the cooler wall. A separate brown door on the street and a matching door inside say somebody lives upstairs."*

That matches the reading: a 1920s corner grocery under a flat, stair hall down one side, stockroom across the back, counter by the door, coolers added later. The plan reads without help. The pressed tin ceiling with strips hung under it (`1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`) says "old shop, refitted" at a glance. The soffit over the coolers (`1200_bodega_coolers_ots.jpg`) and the cased opening beside it (`1200_bodega_inside_stand.jpg`) say "partition added in front of a back room". What does not read is the floor: the reading's "lino over the old boards" looks like new white ceramic tile in every shot.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, mostly.** With the gondolas, coolers, stools, chest, cash machine, rack and props gone, these remain:
- the stair hall's wall with the framed PRIVATE door;
- the stockroom partition with its cased opening;
- the boxed soffit, which still says "a row of cases stood here";
- the L counter with its return, the back counter and the cigarette rack;
- the two shop windows with deep sills and a radiator under each;
- the tin ceiling and the four hung strips;
- the mop sink and bare bulb in the stockroom.

That is still a shop, and still this kind of shop. The weaknesses:
- The shop floor would be a clean white rectangle. There is no pier, beam, boxed pipe or change of floor to break it.
- The stair wall is 7 m of blank plaster with one flat door on it.
- The stockroom is a bare passage. Its one fixed fitting (the mop sink) is behind the camera in all three stock shots.
- The stair hall is a void behind the wall. That is allowed for now, but it means the plan's best feature is carried by one door.

## Defects, ranked

1. **The till is inside the lottery terminal.** In code the `register` prop sits at `km + 0.65`, which is inside the footprint of the 0.44 m `plain_dark` lottery box (`kz1 - 0.55` to `kz1 - 0.12`). Only the top 10 cm of the till shows, as a small grey lid with a green "10:08" display on a black cube. The shop's counter has no readable till, and the lottery machine reads as a black box with an orange panel. Shots: `1200_bodega_stand.jpg`, `1200_bodega_ots.jpg`, `1200_bodega_counter_stand.jpg`, `1200_bodega_counter_seat.jpg`, `1200_bodega_homework_ots.jpg`. Fix: move the till to the customer anchor's line (about `km`), keep the lottery terminal at the door end, and make the terminal lower and smaller so a seated Priya can see the door (`1200_bodega_seat.jpg` shows it hiding the door).
2. **The dead strip is not dead.** The reading says the back strip on the stair side is dead. The code tests `z < r.MidZ`, but the back row is at `zS + 2.6`, which is 5.0 m from the back wall, and the room's middle is at 4.75 m. So no strip is dead, and all four are equally bright. Shots: `1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`, `1200_bodega_inside_ots.jpg`. Fix: pick the dead one by row, not by the room's middle.
3. **The cigarette rack reads as a picture of another shop.** The `shelf_cigarettes` picture includes a worn white counter front along its bottom, inside a dark frame, hung 0.3 m above a real counter. It reads as a framed photograph, or a hatch into a different room. It is behind Sunny's head in every conversation. Shots: `1200_bodega_counter_stand.jpg`, `1200_bodega_counter_seat.jpg`, `1200_bodega_homework_stand.jpg`, `1200_bodega_homework_seat.jpg`. Fix: crop the picture to the shelves only, or build the rack as real shelves with packs, down to the back counter's top.
4. **No milk.** The story line opens with "sells milk at a mark-up until midnight", Tyler comes in for milk, and Sunny's file has a dairy case that needs fixing. All four coolers are the same soda case. Shots: `1200_bodega_coolers_stand.jpg`, `1200_bodega_coolers_seat.jpg`, `1200_bodega_coolers_ots.jpg`. Fix: make one case, the one nearest the counter, a dairy case.
5. **The counter has no light of its own.** The strips hang over the gondolas and the main aisle. The nearest is about 2.4 m from where Sunny stands. The counter shots are the dimmest in the set, at noon, with the window beside them. Shots: `1200_bodega_homework_stand.jpg`, `1200_bodega_homework_seat.jpg`, `1200_bodega_counter_stand.jpg`. Fix: agree one source at the till with the lighting work (a short strip over the counter, or a lit rack). Priya's file has "the light on till midnight"; this is where that light should be.
6. **The shop floor is under-furnished, and everything is square.** Two 2.8 m gondolas and a sweets rack are all the groceries in a 9.3 m by 7.0 m shop. The stair wall carries one magazine rack. Nothing is angled or pulled out: gondolas, chest, cash machine, rack and stools are all dead square, and the four coolers stand at even 0.35 m gaps. Shots: `1200_bodega_inside_ots.jpg`, `1200_bodega_stand.jpg`, `1200_bodega_priya_stand.jpg`, `1200_bodega_coolers_ots.jpg`. Fix: put wall shelving on the stair wall between the PRIVATE door and the stock opening (shorten the gondolas by its depth to keep the passage), close the coolers up into a run with one odd gap, and turn the loose pieces a few degrees.
7. **The shop door says PUSH on both faces.** It reads PUSH from the street (`1200_bodega_front.jpg`) and PUSH, unmirrored, from inside (`1200_bodega_stand.jpg`, `1200_bodega_priya_stand.jpg`). One side should say PULL. A closer at the head of the door would also suit: Tyler fixed it.
8. **The lottery window is blocked from both sides.** Outside, the ice machine and the vending machine cover most of the window that carries the LOTTO neon (`1200_bodega_front.jpg`). Inside, the cash machine and the ice cream chest stand at the same window (`1200_bodega_priya_stand.jpg`). Tess letters this window. Fix: move the vending machine to the pier by the flat's door, or the neon to the counter window.
9. **Small fittings misread.** The ice cream chest is a plain grey block (`1200_bodega_stand.jpg`, `1200_bodega_priya_ots.jpg`). The EMPLOYEES ONLY and PRIVATE signs are blank pale rectangles (`1200_bodega_inside_stand.jpg`, `1200_bodega_stand.jpg`). The stockroom's "steel shelving" is a lit retail shelf picture with a blank black end (`1200_bodega_stock_stand.jpg`, `1200_bodega_stock_ots.jpg`).
10. **Four of seven cameras are pulled in.** `bodega` and `bodega_priya` to 1.23 m by the wall behind the counter, `bodega_stock` to 1.28 m, `bodega_inside` to 1.44 m by the door leaf (`interiors.txt`). None is bad in its shot, but `bodega` is the anchor every local uses today. Moving Sunny's and Priya's marks 0.2 m toward the counter would help.
11. **Nowhere for the wire or the cans.** Luis wires money "from Sunny's counter" on a machine that "is in English", and Cody counts cans in tens. There is no wire terminal or form shelf, and the clear stretch of counter is between the till box and the return. This is small at stage 1, but the wire machine is a fixed fitting. Shots: `1200_bodega_counter_ots.jpg`, `1200_bodega_homework_ots.jpg`.
12. **The homework stool is low.** The seat is 0.72 m at a 1.05 m counter. From the seat the counter edge sits at eye line (`1200_bodega_homework_seat.jpg`). Raise both stools to about 0.78 m.
13. **Not checked.** The back and the Tanner Street side from outside (no shots), the shop after dark, and the upper storey over the shop.

Not counted against it, as told: the wide aisles and the 1.9 m stock opening (the 1 m walking agent), the unbuilt stair hall and flat, every local using the `bodega` anchor today, and the repeated crack in the wall texture (wear is stage 2).

## Credit where it is due

- **The counter is in the right place for the right reason.** From Sunny's mark he sees the door, both aisles end on, the coolers and the family's door in one look (`1200_bodega_stand.jpg`, `1200_bodega_ots.jpg`). The gondolas are 1.4 m high so he sees over them.
- **The end of the counter.** A stool each side of the return, facing each other across it, for Priya and whoever she is drilling (`1200_bodega_homework_ots.jpg`, `1200_bodega_priya_seat.jpg`). This is the most useful thing in the room for the game.
- **Inside and outside agree.** The counter and cigarette rack show through the left window from the street (`1200_bodega_front.jpg`). The awning, the transom lights and the houses across the road show from inside (`1200_bodega_counter_stand.jpg`, `1200_bodega_counter_ots.jpg`). The neon is backwards from inside, as a real one is.
- **Two time layers you can see:** the tin ceiling, and the strips and cooler soffit hung under it.
- **The sweets rack on the counter's front,** at a child's height (`1200_bodega_counter_ots.jpg`).

## What would lift it to a pass, in order

1. Separate the till from the lottery terminal, and shrink the terminal.
2. Make the marked strip dead, and agree a source at the till.
3. Crop or rebuild the cigarette rack so it reads as a rack on this wall.
4. Make one cooler a dairy case, and close the coolers into a run.
5. Shelve the stair wall, and knock the loose pieces off square.
6. PULL on the inside of the door; clear the lottery window.
7. Add the wire terminal, raise the stools, and take a stock shot that shows the mop sink.
