# Sunny's Corner Market: base interior evaluation 5 (stage 1)

Evaluator: independent, tree at 4c21242. Evidence: the 24 shots at 12:00 in `Docs/Interiors/bodega/` and `interiors.txt`, looked at before any doc. Then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/bodega/reading.md`, and `Bodega`, `Counter`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass` and `WindowSills` in `BuildingInteriors.cs`, `ShopDoorBay` and `DoorLites` in `BuildingFacade.cs`, the interior set-up in `BuildingBuilder.cs`, the `bodega` plan in `harlan_mills.json`, the `bodega` mood in `daylight.json`, and the files for sunny, priya, cody, tyler, luis and tess. `TownBatch.Verify` was not rerun; I relied on `Docs/Interiors/base/verify.txt` (RESULT: PASS, all eight bodega anchors reachable).

Not checked: the pegs (no `visual-refs/interiors/bodega/` in this tree), the side and back walls from outside (the only outside shot is `1200_bodega_front.jpg`), night, and a walk in play. No locals are in the shots, so sight lines to faces are worked out from the anchors, not seen.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A corner grocery you can read from the shots alone: counter by the door, coolers under a soffit on the back partition, stockroom behind. The stockroom is a dead-end corridor and the sales floor is under-fitted |
| One building | 4 | The front agrees both ways: the counter, cigarette rack and LOTTO sign show from the street, and the awning and street show from inside. The shop door is opaque from inside, and the side and back could not be checked |
| Built in | 4 | Panelled counter with return, back counter and rack, cooler soffit, cased stock opening, the Gills' door, sills, radiators, a length of dado rail, tin ceiling, hung lights. No cornice, and the stockroom's fittings are in no shot |
| Specific (stage 1 level) | 4 | Two stools face each other across the counter end, the old white dairy case stands apart from the coolers, sweets sit at a child's height. Luis's money wire has no place, and three fittings are still coloured blocks |
| Light (sources only) | 4 | Two front windows, five hung panels with one dead, cooler and dairy-case glow are all marked and visible. The stockroom bulb is in no shot, and the panels read as modern flat panels |
| Works in play | 4 | Wide routes, all anchors reachable, clean framing at the counter both ways. Three of seven cameras are pulled in, including the one anchor the game uses today |
| Serves the game | 4 | Sunny's spot sees the door, both aisles and the coolers. The counter end is set up for Priya and Cody. The private door says the family lives over the shop |
| **Average** | **4.0** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met** | Narrowly: every score is exactly 4 |
| **Result** | **PASS** | With the fixes below carried into the next touch of this base |

Lived in is not scored because it is a stage 2 criterion. Traces of named people, wear and lighting mood are also left to stage 2.

## What it reads as having been built as

My note, written before I read any doc: *"A ground-floor corner shop built as a shop, in a two-storey brick building with a flat over it. One open sales floor behind plate glass, an L-shaped counter in the front corner by the door, a wall of drinks coolers under a boxed bulkhead at the back, and a narrow stockroom behind that wall. It looks like an old shell with a 1980s refit: hung light panels under an older patterned ceiling."*

That matches the reading: a 1920s corner grocery under a flat, coolers added in the 1980s. The plan reads well in `1200_bodega_inside_stand.jpg`, `1200_bodega_stand.jpg` and `1200_bodega_coolers_ots.jpg`. Two things did not read from the shots. I did not see a stair hall: inside, it is one brown door on a long plain wall (`1200_bodega_stand.jpg`). And I read the ceiling as embossed tile, not certainly as pressed tin, because it meets the walls with no cornice.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, for the shop floor.** With the coolers, gondolas, ice cream chest, cash machine and stools gone, these stay:
- the panelled counter with its return, the back counter and the cigarette rack;
- the boxed soffit over an empty run of wall, which still says "coolers stood here";
- the white dairy case, which is built from the room's own boxes;
- the stockroom partition with its cased opening and pair of doors;
- the stair hall's wall with the private door, the notice board and the piece of dado rail;
- the sills and reveals, a radiator under each window, the tin ceiling and the hung lights.

That is still a small grocery, and still two periods.

**Only just, for the stockroom.** Without its shelf and cases it is a bare corridor 2.3 m deep with a mop sink and a bulb, no door out and no window. Neither the sink nor the bulb is in any shot.

## Defects, ranked

1. **The stockroom is a dead-end corridor, and its shelving is shop shelving.** It has no outside door and no window, so every delivery crosses the whole shop floor to the far corner. The reading admits this. A grocery of this type nearly always had a back or side door. The shelf along its back wall uses the same lit retail picture as the gondolas, with a light strip along the top, so it reads as a display aisle, not steel stock racking. The mop sink and the bare bulb are both behind the camera in all three shots, so no shot shows a light source or a built-in thing in this room. Shots: `1200_bodega_stock_ots.jpg`, `1200_bodega_stock_stand.jpg`, `1200_bodega_stock_seat.jpg`. Fix: add a plain delivery door in the back wall, agreed with the exterior's owner (or record in the reading why this building never had one). Use plain steel racking with cases on it. Move the `bodega_stock` anchor or turn it so the sink and the bulb are in view.
2. **The sales floor is under-fitted.** The whole stock of a grocery is two gondolas 2.6 m long, three coolers, a dairy case and a chest. The stair wall, 7 m long, carries a notice board, one door and the chest. There is no wall shelving anywhere in the shop. The result is a lot of empty white floor between the counter, the gondolas and the coolers. Sunny sells bread, noodles, phone cards and light bulbs; there is nowhere for them. Shots: `1200_bodega_stand.jpg`, `1200_bodega_priya_stand.jpg`, `1200_bodega_inside_stand.jpg`, `1200_bodega_counter_ots.jpg`. Fix: run wall shelving along the stair wall from the stockroom corner to the chest, and from the chest toward the private door, keeping the 1.5 m passage. Consider a third short gondola or a bread rack at the end of the main aisle.
3. **Three of seven cameras are pulled in, including the main anchor.** `bodega` and `bodega_priya` are pulled to 1.23 m by the shell, because both stand 1.5 m from the side wall with the back counter and the rack behind them. `bodega_stock` is pulled to 1.28 m, and a door leaf fills the left third of its frame. The framing at `bodega` is clean, but every local is sent to this anchor today, so it is the camera the player will use most. Shots: `1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`, `1200_bodega_stock_ots.jpg`, and `interiors.txt`. Fix: widen the staff aisle by 0.3 to 0.4 m (move the counter run toward the shop; the main aisle is 2.4 m and can spare it), or move the two anchors 0.3 m toward the counter.
4. **Luis's money wire has no place, and the staff side of the counter is blank.** His file has him at "the money-wire counter" every Friday while Priya fills in the form because "the machine is in English". There is no wire machine, no form shelf and no phone-card rack. The counter's staff face is the same solid panelling as its public face, with no shelf or drawer, though Sunny sells loosies "from under the counter" and Priya found a statement "in the drawer under the till". Shots: `1200_bodega_ots.jpg`, `1200_bodega_priya_ots.jpg`, `1200_bodega_counter_stand.jpg`. Fix: give the staff face an open shelf and a drawer under the till. Put the wire terminal and a small writing ledge on the counter between the till and the return, where Priya's stool is.
5. **Three fittings are still coloured blocks.** The lottery terminal is a dark box with an orange square on it, and reads as a microwave or an old television. The cigarette rack is flat squares of six colours. The dairy case holds rows of blank white and orange slabs. All three are named in the locals' files (the lottery machine "bites", cigarettes are a third of the till, the dairy case clicks). Shots: `1200_bodega_counter_stand.jpg`, `1200_bodega_homework_stand.jpg`, `1200_bodega_inside_stand.jpg`, `1200_bodega_coolers_ots.jpg`. Fix: order a lottery terminal prop, or at least give it a screen, a slip tray and a sloped front. Give the cartons and the milk a printed face. If these are left for stage 2, say so in the reading.
6. **The lights read as modern flat panels, and the code and the reading disagree about what they are.** The reading says "fluorescent strips hung on rods". The code calls `Troffer`, which is documented as a recessed panel for a tile ceiling, and hangs it 0.45 m below a tin ceiling. In the shots each one is a thin slab 3 cm deep on two rods, which looks like a 2015 LED panel, not a 1980s tube fitting. Shots: `1200_bodega_ots.jpg`, `1200_bodega_inside_ots.jpg`, `1200_bodega_counter_ots.jpg`. Fix: make them twin-tube battens or wraparound fittings with some depth and visible tubes or a ribbed diffuser, on chains or rods.
7. **The tin ceiling has no cornice.** Pressed tin always ends in a cove or a cornice strip. Here the pattern runs straight into the wall, and into the top of the soffit, so the oldest layer of the room reads as a printed texture. Shots: `1200_bodega_coolers_ots.jpg`, `1200_bodega_counter_ots.jpg`, `1200_bodega_inside_stand.jpg`. Fix: a cove strip 0.12 to 0.15 m deep round the shop floor, cut where the soffit meets it.
8. **The stockroom doors are two house doors with blank plates.** The "swing doors" are panelled leaves with knobs, more like a pair of front doors than staff doors. The EMPLOYEES ONLY plate above them and the PRIVATE plate on the Gills' door are blank white rectangles. Shots: `1200_bodega_coolers_ots.jpg`, `1200_bodega_stand.jpg`, `1200_bodega_stock_ots.jpg`. Fix: flush doors with push plates and kick plates and no knobs. Letter the two plates.
9. **The shop door is opaque from inside.** From the shop it is a flat grey-blue slab with a PUSH paper on it. No street shows through it, though the reading counts "the glass of the door" as daylight. The same PUSH also faces the street. Shots: `1200_bodega_stand.jpg`, `1200_bodega_priya_stand.jpg`, `1200_bodega_front.jpg`. This belongs to the shop front job. I did not mark it down beyond a note. Fix: pass it to that job, or correct the reading.
10. **The floor reads as new white ceramic tile, not lino over boards.** It is clean, bright and gridded in every shot, and it is the largest surface in the room. Shots: `1200_bodega_inside_stand.jpg`, `1200_bodega_counter_ots.jpg`. Wear is stage 2, but the material itself is stage 1. Fix: a duller, larger or patterned lino, with a seam or two.
11. **The way along the front past the cash machine is tight.** From the code, the cash machine stands about 0.85 to 0.95 m from the corner of the front gondola. That is the route from the shop door to the Gills' private door. I could not measure it in a shot. Nearest view: `1200_bodega_priya_stand.jpg`. Fix: check it in play; if under 0.9 m, slide the cash machine 0.3 m toward the stair side or shorten the front gondola.
12. **The shop may be on the wrong side of its own corner.** In `1200_bodega_front.jpg` the blade sign and the open side are at the stair-hall end, and a neighbour's yard is at the counter end. If that end is the Garrow corner, the stair hall holds the corner and the shop has no window to the side street, which is not how a corner grocery was laid out. I could not confirm this from the one outside shot. Fix: the exterior's owner to confirm which end is the corner. If it is the stair end, record the reason in the reading.

## Credit where due

- **Sunny's spot is planned, not placed.** From `bodega` he sees the shop door, down both gondola aisles end-on, the coolers and the stock doors, over gondolas kept to 1.4 m. `1200_bodega_stand.jpg` is the best shot in the set and the choice most worth copying.
- **The counter end is built for two conversations.** Priya's stool and the homework stool face each other 1.6 m apart across the counter, 0.85 m from Sunny. That is "Fractions at the counter" laid out in plan (`1200_bodega_homework_ots.jpg`, `1200_bodega_priya_ots.jpg`).
- **The customer's view is right.** From `bodega_counter` the till sits to one side and the cigarette rack is behind where Sunny's head will be (`1200_bodega_counter_stand.jpg`).
- **The old dairy case is its own thing,** white and open-fronted beside black glass-door coolers, so Sunny's worry about it has an object (`1200_bodega_coolers_ots.jpg`).
- **Inside and outside agree at the front.** The rack and the counter show through the glass from the street, the LOTTO sign reads forwards outside and backwards inside, and the awning shows green above the street from the counter (`1200_bodega_front.jpg`, `1200_bodega_counter_ots.jpg`, `1200_bodega_stand.jpg`).
- **The time layers show without being told:** tin ceiling and panelled counter, then soffit, coolers and hung lights, then the cash machine. One light is dead, and it is the right one, at the back.
- **The first view from the door is the counter** (`1200_bodega_inside_stand.jpg`).

## Fixes, in priority order

1. Stockroom: a delivery door (with the exterior's owner) or a written reason for none; steel racking, not a lit display shelf; turn or move `bodega_stock` so the sink and bulb show (defect 1).
2. Wall shelving along the stair wall, and one more piece on the floor, so it is a grocery and not a hall with two shelves (defect 2).
3. Give the `bodega` and `bodega_priya` cameras their full length: widen the staff aisle or shift the anchors (defect 3).
4. A place for the money wire and phone cards; a shelf and drawer on the staff face of the counter (defect 4).
5. Real fittings for the lottery terminal, the cartons and the milk, or a line in the reading leaving them to stage 2 (defect 5).
6. Light fittings of the period, and make the reading and the code use the same word for them (defect 6).
7. A cornice under the tin ceiling (defect 7).
8. Flush staff doors, lettered plates (defect 8).
9. A lino that reads as lino (defect 10).
10. Check the cash machine gap in play (defect 11).
11. Pass the opaque door and the corner question to the shop front and exterior owners (defects 9 and 12).

None of these breaks the gate. Fixes 1 to 3 should be done before stage 2 dressing starts, because they move walls, large furniture and anchors.
