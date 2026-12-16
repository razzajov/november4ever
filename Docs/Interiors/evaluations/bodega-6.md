# Sunny's Corner Market: base interior evaluation 6 (stage 1)

Evaluator: independent, tree given as 4c21242. Evidence: the 24 shots at 12:00 in `Docs/Interiors/bodega/` and `interiors.txt`, looked at before any doc. Then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/bodega/reading.md`, and `Bodega`, `Counter`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass` and `WindowSills` in `BuildingInteriors.cs`, `ShopDoorBay` and `DoorLites` in `BuildingFacade.cs`, the bay loop and room set-up in `BuildingBuilder.cs`, the prop sizes in `PropBuilder.cs`, the `bodega` mood in `daylight.json`, the plan entry in `harlan_mills.json`, and the files for sunny, priya, cody, tyler, luis and tess. `Docs/Interiors/base/verify.txt` was taken as given: all eight bodega anchors reachable. I took no shots of my own and did not run the game. Distances below are worked out from the code and the anchor positions in `interiors.txt`.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A corner shop under a flat, readable from the shots alone: counter by the door, coolers on the back partition, stock behind, a shut door to the stair. The stockroom reads as a corridor with a supermarket shelf in it |
| One building | 4 | The two windows, the door and the side light are the same openings as outside, and the street view in and out agrees. The shop door is opaque and says PUSH on both faces, and the reading claims two side lights where one exists |
| Built in | 4 | Counter with return, back counter and rack, soffit, dairy case, cased opening, private door, dado rail, sills, radiators, tin ceiling, shutter. Three of them are blank boxes, and the hung lights read as modern flat panels |
| Specific (stage 1 level) | 4 | The lottery neon, the cigarette rack, sweets at a child's height and two stools facing across the counter end make it this shop. Nothing marks the money wire or the phone cards, and the terminal is unreadable |
| Light (sources only) | **3** | Sources are marked and one is dead, but there are five equal hung fittings in one room, the dead one is in the wrong place for Priya's file, the stockroom bulb is in no shot, and the soffit glow has no fitting |
| Works in play | 4 | The counter conversations are well set at 1.6 to 2 m, face to face, with the till to one side. The first over-the-shoulder view on entry is half blocked, three cameras are pulled in, and two routes pinch under the agent's width |
| Serves the game | 4 | The homework end, the stockroom door Sunny phones behind and the private door to the stair all give the player something to act on. The light at the counter contradicts the one thing Priya says about it |
| **Average** | **3.86** | 27 over 7 |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | The three named criteria are at 4 and nothing is below 3, but the average is under 4 |
| **Result** | **FAIL** | By one point, on the light sources |

Lived in is not scored. Wear, traces of named people and lighting mood are left to stage 2 and were not penalised.

## What it reads as having been built as

My note, written from the shots before reading any doc: *"A small corner grocery on the ground floor of a two-storey brick block, with a flat above reached by its own street door. One sales room with plate glass either side of the shop door, the counter in the front corner by the window, a bank of drink coolers under a boxed bulkhead on the back partition, and a narrow stock passage behind a pair of doors."*

That matches the reading: the 1900 to 1930 corner store under a flat. The plan reads well. `1200_bodega_front.jpg` shows the shop door, glass both sides and the flat's own door in the end bay. `1200_bodega_ots.jpg` shows the whole plan in one frame from Sunny's place: coolers, dairy case, stock doors, stair wall with its private door, the door and the windows. What reads less well is the age. Only the tin ceiling and the panelled counter say 1920s, and the tin reads close to an ordinary tile ceiling in most shots.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, with one weak room.** With the gondolas, chest, cash machine, stools and coolers gone, the shop still has:
- the counter with its return and the back counter with the rack over it;
- the soffit along the back partition, which still says "a row of coolers stood here";
- the cased opening with its pair of doors;
- the stair wall with a framed door near the street and a length of old dado rail;
- two shop windows with deep sills and a radiator under each, the side light, the door;
- the tin ceiling with fittings hung under it.

That is still a shop. The stockroom is not still a stockroom. Without its shelf and crates it is a 2.3 m wide blank passage with a concrete floor. The mop sink and the bare bulb are in code but in no shot (`1200_bodega_stock_ots.jpg`, `_stand`, `_seat`), because the anchor stands under the bulb with its back to the sink.

## Defects, ranked

1. **The first over-the-shoulder view on entry is half blocked.** At `bodega_inside` the camera sits over the cash machine. Its grey top fills the lower left of the frame and the near gondola fills the lower right. The counter, the thing the view is for, is a small shape in the middle. `interiors.txt` calls this camera "clear". Shot: `1200_bodega_inside_ots.jpg` (compare `1200_bodega_inside_stand.jpg`, which is good). Fix: move the cash machine off the camera's line (to the stair-wall end of the front window, or against the stair wall), or turn the anchor so the camera backs onto the door.
2. **The lights are the wrong fitting, too many and all alike.** The reading says fluorescent strips hung on rods. What is built is the `Troffer`, a 0.6 by 1.2 m flat panel, hung on two rods. In the shots it reads as a modern flat LED panel, which is wrong for a 1980s layer and for the 2008 look. There are five in one room, four lit and equal, against the playbook's range of 1 to 4 with at most half bright. Shots: `1200_bodega_ots.jpg`, `1200_bodega_inside_ots.jpg`, `1200_bodega_priya_ots.jpg`, `1200_bodega_counter_ots.jpg`. Fix: twin-tube strip fittings (long, narrow, tubes showing or a wraparound diffuser), fewer of them, on rods or chains.
3. **The dead light is in the wrong place.** Priya's file: "You are doing calculus on the bus because the light is better than at the counter". The build hangs a lit fitting right over the counter, 0.85 m from her stool, and puts the dead one at the back on the stair side where it tells nothing. Shots: `1200_bodega_counter_ots.jpg` (lit fitting over the counter), `1200_bodega_stand.jpg` (dead one far left at the back). Fix: light the till and leave the homework end of the counter poorly lit; the dead or failing tube belongs there.
4. **Two light sources have no fitting to see.** The glow under the soffit is a bare light with no tube or fixture; it shows as a hot patch on the wall above the coolers (`1200_bodega_coolers_ots.jpg`, `1200_bodega_ots.jpg`). The stockroom bulb is directly over the `bodega_stock` anchor, so no shot shows it and the room reads as unlit (`1200_bodega_stock_stand.jpg`). Fix: a tube under the soffit lip; move the stock anchor or the bulb so the bulb is in view.
5. **The stockroom shelf is a shop display.** The back wall carries 5.2 m of `shelf_grocery`, the same picture as the gondolas: priced, faced-up retail stock under shelf lights, on a black box. In a dim stockroom it reads as a supermarket aisle. Shots: `1200_bodega_stock_ots.jpg`, `1200_bodega_stock_stand.jpg`, `1200_bodega_stock_seat.jpg`. Fix: open steel shelving with cases and outers, and put the mop sink where the camera sees it.
6. **Two routes pinch below the walking agent.** Worked from the code and prop sizes: the ice cream chest leaves 0.76 m between its corner and the gondola ends, and the cash machine leaves about 0.9 m to the front gondola. The agent is 1 m across, and the playbook's floor is 0.9 m. The passage "left along the stair wall for the Gills' private door" is therefore cut at the chest, and the front aisle to that door is at the limit. No anchor is in that corner, so Verify does not see it. Shots: `1200_bodega_stand.jpg` and `1200_bodega_priya_stand.jpg` (chest between the gondola ends; cash machine in front of the near gondola). Fix: shorten the gondolas at the stair end or move the chest; move the cash machine (also fixes defect 1). Then add an anchor at the private door so Verify covers it.
7. **Three fittings are blank boxes.** The lottery terminal is a grey box with a plain orange square on it (`1200_bodega_counter_stand.jpg`, `1200_bodega_counter_seat.jpg`, `1200_bodega_inside_stand.jpg`). PRIVATE and EMPLOYEES ONLY are plain white rectangles with no lettering (`1200_bodega_coolers_ots.jpg`, top right; `1200_bodega_stand.jpg`, door at the right). Priya's "don't touch the lottery machine, it bites" needs a machine you can recognise. Fix: a terminal shape with a screen, keypad and slip tray; lettered signs.
8. **The stockroom's "swing doors" are two house doors.** A pair of brown panelled doors with a round knob and a small light each, 1.9 m across (`1200_bodega_coolers_ots.jpg`, `1200_bodega_stock_ots.jpg`). They read as the doors to a flat, not staff doors, and from across the shop they are hard to tell from the private door (`1200_bodega_ots.jpg`: two brown doors on the far side). Fix: flush doors with push plates and kick plates, or plastic strip curtain, in a different colour from the Gills' door.
9. **The coolers stand apart.** Three reach-ins share 4.8 m, so there is about 0.3 m of wall and shadow between each, and each shows a black side panel. A real bank is butted tight. Shots: `1200_bodega_coolers_ots.jpg`, `1200_bodega_coolers_stand.jpg`. Fix: butt them and put the spare width at one end, or fit four.
10. **The shop door is opaque and says PUSH on both faces.** From inside it is a blue-grey slab; the reading counts "the glass of the door" as daylight (`1200_bodega_stand.jpg`, `1200_bodega_priya_stand.jpg`, against `1200_bodega_front.jpg`). The door picture belongs to the shop-front job, so this is passed on, not scored hard: the inside face needs PULL and glass you can see the street through.
11. **Sunny's side of the counter is a blank wall.** From behind, the counter is the same panelling as the front, with no shelf, drawer or knee space, though the loosies come "from under the counter". Seated, it fills half the frame. Shots: `1200_bodega_seat.jpg`, `1200_bodega_priya_seat.jpg`, `1200_bodega_ots.jpg`. Fix: open shelves and a cash drawer line on the staff face. (What sits on them is stage 2.)
12. **Small points.**
    - The reading says side lights "either side of the door". The door sits hard against its bay's pier, so `ShopDoorBay` makes one, on the counter side. Correct the reading.
    - Nothing at the counter marks the money wire or the phone cards (Luis, every Friday). A fixed sign or a second small terminal would do at stage 1.
    - Three cameras are pulled in: `bodega` and `bodega_priya` to 1.23 m, `bodega_stock` to 1.28 m. The frames are still good (`1200_bodega_ots.jpg` is the best view of the shop), so this is noted, not charged.
    - The `bodega_stock` anchor stands in the stockroom doorway.
    - The stockroom side of the partition has no skirting (`1200_bodega_stock_stand.jpg`, left wall).
    - The cash machine's back is within a few centimetres of the radiator and sill under that window; check they do not intersect.

Credit where it is due:
- **The counter end is the best thing here.** Two stools face each other across the counter 1.6 m apart, with Sunny 0.85 m from Priya and the customer's place 2 m across from him, the till off to one side so faces are clear (`1200_bodega_homework_ots.jpg`, `1200_bodega_counter_ots.jpg`, `1200_bodega_counter_stand.jpg`). That is Cody's sums, Tyler's fractions and Priya correcting change, set up before any dressing.
- **Sunny's view.** From his place he sees the door, the cash machine, both aisles over the 1.4 m gondolas, the coolers and the stock doors (`1200_bodega_ots.jpg`, `1200_bodega_stand.jpg`).
- **Inside and outside agree.** The rack and counter show through the left window from the street, the LOTTO neon reads right outside and backwards inside, the window heads, transoms, sills and awning line up, and the street seen from the counter is the street (`1200_bodega_front.jpg`, `1200_bodega_counter_ots.jpg`, `1200_bodega_priya_stand.jpg`).
- **The old dairy case** at the stockroom end of the coolers, white and open-fronted beside the black glass doors, is a real time layer and is in Sunny's file (`1200_bodega_coolers_ots.jpg`).
- The soffit, the sills with radiators under them, and sweets at a child's height on the counter front (`1200_bodega_inside_seat.jpg`).

## What would lift it to a pass

In priority order. The first three alone should move Light to 4 and the average to 4.0.

1. Replace the hung flat panels with fluorescent strip fittings, and cut them to four or fewer.
2. Put the poor light at the homework end of the counter, as Priya's file says, and keep the till lit.
3. Give the soffit glow a visible tube, and bring the stockroom bulb into view.
4. Move the cash machine so the entry camera is clear and the front aisle is over 1 m.
5. Open the stair-wall passage past the ice cream chest to over 1 m, and add an anchor at the private door.
6. Restock the stockroom as a stockroom: steel shelving, cases, the mop sink in view.
7. Make the lottery terminal a recognisable machine and letter the two signs.
8. Make the stockroom doors staff doors, unlike the Gills' door.
9. Butt the coolers together.
10. Give the staff side of the counter shelves and a drawer line.
11. Pass to the shop-front job: glass in the shop door, PULL on the inside face. Correct the reading to one side light.
