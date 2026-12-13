# Dale's Auto and Parts: base interior evaluation 1 (stage 1)

Evaluator: independent, tree at c5b748b. Evidence: the 25 shots at 12:00 in `Docs/Interiors/garage/` and `interiors.txt`, looked at before any doc, and the two older street shots in `Docs/Architecture/garage/shots/`. Then the playbook (stage 1), `EVALUATION.md`, `README.md`, the base interior reading in `Docs/Architecture/garage/reading.md`, `dale.json`, `GaragePlan`, `GarageRoom`, `Room`, `Shell`, `Counter`, `ShopStrip`, `FrontGlass` and `WindowSills` in `BuildingInteriors.cs`, the bay loop, `Bay` and `ShopWindows` in `BuildingBuilder.cs`, `Dress` and `ShopTop` in `BuildingFacade.cs`, `GarageDress` in `TownWild.cs`, the place entry in `harlan_mills.json`, the `garage` mood in `daylight.json`, and the nine `dales_garage` lines in `Docs/Interiors/base/verify.txt`.

Limits of the evidence:
- I could not take my own shots here. I used the shots in the folder. All are at 12:00, so nothing after dark was judged.
- There is no walk-through. For walking I rely on the nine `reachable` lines in `verify.txt` and on the code's dimensions.
- `visual-refs/` is not in this tree and the reading says the garage photos have not been fetched, so nothing was compared with a peg.
- No shot shows the cot, the lockers, the compressor, the opening between shop and office, the street door from inside the shop side, or the high strip of glass from inside. Those are judged from code.
- The two street shots in `Docs/Architecture/garage/shots/` are stale: they show the roll doors on the left of the door and glass into the shop. Only `1200_dales_garage_front.jpg` shows the front as built now.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Office and parts counter at one end behind plate glass, two overhead doors, parts room behind the office, a back addition under a steel beam: it reads from the shots alone. The office side is twice the size of the type, the beam carries nothing, and every inside opening is 1.8 m wide |
| One building | **3** | Door, glass, strip and roll doors come from one function and sit where the outside puts them. But the office glass runs 0.28 m up past the office ceiling, the front still wears the generic shopfront kit with a "1908" date stone on a 1955 garage, and the high strip is a painted sash outside and a dark slab inside |
| Built in | 4 | The shop has a real skeleton: beam, piers, pipe column, slab joint, door tracks, air line, unit heater, panel, lift, drains. The parts room and Dale's room have almost nothing, the bench wall is bare, and all the shelving is one flat picture |
| Specific (stage 1 level) | 4 | The tab book between the two counter anchors, the cot you can see from the customers' side, the hot plate, the car waiting since spring, the pop machine. No bay door half up, and three cars from one model |
| Light (sources only) | 4 | Eight battens with one dead and two a tube short, the lamp by the cot, two office windows, and a `garage` mood in the data. The shop's one stated daylight source does not exist. A thin 4 |
| Works in play | 4 | All nine anchors reachable, every route well over 0.9 m, and the talk across the counter frames well. Six of eight cameras are pulled in, one to 0.93 m, and two anchors face a wall or a shelf. A thin 4 |
| Serves the game | 4 | From the counter Dale sees the yard gate; from the cot he sees the street door; a customer sees the cot. The shop, where the game puts him all day, has no view of the road he shouts across |
| **Average** | **3.86** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | One building is 3, and the average is under 4 |
| **Result** | **FAIL** | Defects 1 to 3 are what stand between this and a pass |

Lived in, wear, small dressing, traces of named people and lighting mood are stage 2. They are not scored and nothing was taken off for them.

Hard checks (gate 1):
- `reading.md` exists and names the plan: pass, though it names a type and no one real building, and has no photos yet.
- Every window and door matches the exterior in position, size and sill: **fail** on the office glass head (defect 1) and the strip (defect 3). Position, width and sill all match.
- The room fits inside the exterior with real wall thickness: pass (0.25 m shell, 21.5 m by 15.5 m inside a 22 m by 16 m plan).
- Anchors present and reachable, routes 0.9 m: pass, by Verify and by the dimensions in the table below.
- Camera through walls: not seen in any shot. Pulled in at six anchors.
- Five built-in elements: pass. Two time layers: pass in the shop.
- Light sources marked: pass, except the strip.
- Console errors and simulation tests: not run here.

## What it reads as having been built as

My note, written before I read any docs: *"A one-storey block service garage with a parts counter. From the street: two plate-glass bays, a steel door under a tin canopy, a slit of high window, then roll doors. Inside the door a long panelled counter runs away from you down a low tiled room, with a pop machine and waiting chairs under the glass. A doorway behind the counter leads to a stock room of steel shelving, and through that another door to a small back room with a shelf and a warm lamp. A block wall separates all this from a high shop with a steel deck roof, two roll doors, a two-post lift with a car up on it, a car on the floor, a third car across the back, a beam on block piers across the middle, benches and a red tool chest on the back wall. What looks wrong: the windows run straight into the ceiling with no head; the 'shelves' behind the counter are a photograph hung on the wall, with a tin roof and a lamp in the photograph; the same photograph is on every shelf; the two benches are the same bench twice against a bare wall; the front has '1908' over the sign."*

That matches the reading closely: Stan's two-bay garage of about 1955, office and parts counter at one end, parts room behind, a 1970s addition, the tyre store Dale sleeps in. The plan reads without help, and the back addition reads too (`1200_dales_garage_ots.jpg`, `1200_dales_garage_stand.jpg`: beam, pier, column, the light strip of newer slab).

Where it is weaker as a plan:
- The office side is half the building. The reading's own measurement is "3 to 4 m of plate glass"; this office is 10.75 m wide with 7.3 m of glass and a 7.5 m counter, and the parts room behind it is 70 square metres. As an auto parts store that is believable, but it leaves 22 m of frontage with two working bays and a blank third.
- The beam "where the 1955 back wall stood" runs the same way as the bar joists, so it holds up nothing. The joists span side wall to office wall and never needed that back wall.
- The 1955 back wall line passes through the middle of the parts room and leaves no mark there: no beam, no pier, no change of floor.
- The "old tyre store" opens only into the parts room, with the toilet between it and the shop. Tyres would have been carried through the stock room.
- Every inside opening is 1.8 or 1.9 m wide (playbook: 0.75 to 0.9 m). The opening from shop to office has three hinges for "the door that is gone", on one jamb of a 1.8 m opening. No single leaf is that wide.
- The toilet is 3.3 m by 3.6 m behind a picture of a door.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**The shop and the office, yes. The two back rooms, no.**

Shop: with the cars, benches, drums and tyres gone you still have two overhead doors with their tracks back under the roof, a drain in each bay, the lift, the beam on two block piers with a pipe column and a different pour behind it, bar joists and steel deck, the air line round the walls with its drop and reel, the unit heater on its flue, the panel and conduit, and a block wall with two steel-framed openings and the toilet door. That is a garage and nothing else.

Office: the counter is fixed, so it stays. With it are the plate glass on painted sills, the gas wall heater on its flue, the cased opening behind the counter and the lower tile ceiling. Still a parts office. Its fault is the glass disappearing into that ceiling.

Parts room: take out the shelving and it is a blank block box, 10.75 m by 6.5 m, with three holes in its walls and one tube. Nothing fixed says stock room.

Dale's room: a blank block box with a door leaf, a hook rail and a shelf. A bare box is right for a store, but nothing says tyre store either, and nothing fixed says a man lives here (no socket for the hot plate, no pipe, no boarded window).

## Dimensions checked in code

Building x runs along the front, z back from it. Inside: x -10.75 to 10.75, z -15.75 to -0.25. The office wall is at x -0.14 to 0.

| Thing | Where | Clear width or distance | Camera (`interiors.txt`) |
| --- | --- | --- | --- |
| Street door | x 0.2 to 1.6, into the office | 1.4 m | |
| `dales_garage_inside` | (1.9, -2.15), turned to the counter | Counter end 1.3 m away | Pulled in to 2.08 m |
| `dales_garage_office` | (6.0, -2.1), customers' side | 2.8 m between counter and glass | Pulled in to 2.01 m |
| `dales_garage_counter` | (6.0, -4.5), Dale's side | 1.76 m between counter and back wall; 3.2 m gap round the counter's end | Pulled in to 0.93 m |
| Office to parts room | x 6.55 to 8.45 in the office's back wall | 1.9 m; the stool stands 1.0 m in front of it, 1.07 m clear of the jamb | |
| `dales_garage_parts` | (4.0, -6.95), facing the middle run | 2.9 m aisle; 2.5 m aisle behind the run | Pulled in to 1.42 m |
| Parts room to Dale's room | x 8.25 to 10.05 | 1.8 m; shelving 0.3 m clear of the jamb | |
| `dales_garage_cot` | (8.9, -13.85), 1.0 m off the cot | Door leaf 1.2 m to one side | Pulled in to 1.94 m |
| Shop to office, shop to parts room | z -5.25 to -3.45, z -8.05 to -6.25 | 1.8 m each | |
| Shop walkway | x -3.67 to -0.14 | 3.5 m; 3.1 m at the shelving | |
| `dales_garage` | (-2.44, -6.95) | 2.1 m from the car on the floor | Clear |
| `dales_garage_bay` | (-9.17, -2.15) | 1.6 m from the lifted car's nose; 3 m across the front of bay two | Pulled in to 1.93 m |
| `dales_garage_bench` | (-4.3, -14.05) | 2.5 m between the back car and the benches | Clear |
| Lifted car to side wall | x -10.1 to -10.75 | 0.63 m; the outer post and its base plate are in the wall | |

Routes pass everywhere. Nothing is under 0.9 m.

## Defects, ranked

1. **The office glass is taller outside than the office is inside.** `Dress` in `BuildingFacade.cs` still runs for this building, and its dice give it a transom, so `ShopTop` puts the head of the two office windows at 3.18 m. `GarageRoom` puts the office's tile ceiling at 2.9 m. The ceiling slab crosses the glass 0.28 m below its head. From inside, the glass and mullions run straight up into the tiles with no head (`1200_dales_garage_counter_stand.jpg`, `1200_dales_garage_counter_ots.jpg`, `1200_dales_garage_inside_ots.jpg`); the head trim `WindowSills` builds is at 3.18 m, above the ceiling. From the street the top band of each window shows the ceiling's edge (`1200_dales_garage_front.jpg`). The daylight fixture from `ShopWindows` sits at 2.93 m, inside the ceiling slab, because it is given the shop's 3.85 m ceiling. Fix: make `ShopTop` return `windowTop` (2.7 m) for the garage, or drop `Dress` for it (defect 2 does both). Then the head and its trim are 0.2 m under the tiles and the fixture comes down to 2.45 m. If a dropped ceiling behind taller glass is wanted as a time layer, build it: a bulkhead stepping up to the glass, and a head at the real height.
2. **The front says 1908 and the inside says 1955.** The generic shopfront kit is still on for `dales_garage`: a gable with a "1908" date stone above the sign, a bracketed cornice, green piers and a green fascia over the roll doors (`1200_dales_garage_front.jpg`). `GarageDress` then adds the reading's stepped false front and block piers on top of it. The reading, Dale's file ("opened the garage the year you were born", he is 43) and the whole inside say a mid-century block garage. Fix: return early from `Dress` for `p.Interior == "garage"`, as it does for the bar and the library, so that `GarageDress` is the only front. `FrontGlass` reads the same flag, so inside and outside stay matched (the glass inset changes from 0.22 to 0.35 m on both). Re-shoot `garage_street.jpg` and `garage_corner.jpg`, which show the old mirror-image front.
3. **The high strip of wired glass is not a window.** Outside it is `Fill.Glass`: a picture of a two-light sash stretched to 2.8 m by 0.6 m (`1200_dales_garage_front.jpg`, right of the door). Inside, the block lining is cut round it and what shows in the hole is the back of a dark box. It has no frame or sill inside, lets in no light, and has no `window` fixture, though the reading lists it as the shop's daylight. No inside shot looks at it. Fix: build it as real glazing with a wired-glass pane and a steel frame on both faces, give it a fixture, and add a shot from the walkway looking at the front wall.
4. **Both overhead doors are shut for good, against Dale's file.** His working hours are "bay door half up, radio on", he shouts across Depot Road to Marcus at two, and Cody watches from the fence. The shop, where `dales_garage` puts him, has no opening to the road at all. Fix: build bay two's door half up (panel from 1.65 m to 3.3 m, the curtain rolled on its shaft), with the opening kept out of the walkable area by a chain or a parts crate if the street side must stay shut to walkers. That one change gives the shop its daylight, its view of the yard gate and its time of day. Shots: `1200_dales_garage_ots.jpg`, `1200_dales_garage_bay_ots.jpg`.
5. **Every shelf is one photograph, and behind the counter it reads as a framed picture.** `shelf_parts` is on six faces. The picture has a strip of corrugated roof and a lamp along its top, so the "pegboard" behind Dale is a photo of an outdoor stall hung on the block wall, twice, side by side (`1200_dales_garage_office_stand.jpg`, `1200_dales_garage_inside_stand.jpg`). In the parts room it is the whole frame at both heights (`1200_dales_garage_parts_stand.jpg`, `1200_dales_garage_parts_seat.jpg`) and the repeat is plain (`1200_dales_garage_parts_ots.jpg`). Fix: crop the roof and lamp out of the texture; behind the counter build what the reading names (a pegboard with a few belts and hoses as geometry, the key board, the phone) and take the board to the floor or the counter height so it is a fitting and not a picture; give the parts room uprights and shelf edges in geometry with at least two pictures. The texture itself can wait for stage 2; the roof strip and the hung-picture reading cannot.
6. **The parts room and Dale's room have no skeleton.** See the furniture-out test. Fix, parts room: carry the 1955 back wall line through it (a pier each side and a dropped beam or a joint in the slab at z -9.35), a pipe or conduit run, a floor-mounted shelf upright bolted down, a switch by each opening. Dale's room: a socket and surface conduit to the hot plate shelf, a bricked-up or boarded opening, the bolt holes or rails of the tyre racks, a bare bulb fitting that is dead (he uses the lamp).
7. **The bench wall is a blank wall with one prop twice.** Two identical `workbench` props stand 2 m apart with the same clutter in the same place, under 3 m of bare block (`1200_dales_garage_bench_stand.jpg`, `1200_dales_garage_bench_seat.jpg`, `1200_dales_garage_bench_ots.jpg`). The anchor faces that wall, so the shot at the bench is of nothing. The code comment says "benches under the high window"; there is no window. Fix: one fixed bench run built in (plank top on angle iron, a vice, a shelf and a tube over it, sockets on conduit), one loose bench at most, and turn the anchor 90 degrees so that the camera sees the bench and the shop behind it.
8. **Six of eight cameras are pulled in.** `dales_garage_counter` to 0.93 m, `dales_garage_parts` to 1.42 m, the rest about 2 m (`interiors.txt`). The counter one still frames well (`1200_dales_garage_counter_ots.jpg`). The parts one is 1.4 m off the wall facing a shelf 1.5 m away, and shows only the shelf. Fix: move `_counter` 0.2 m toward the counter, or make the space behind it 2.1 m; turn `_parts` to look along the aisle toward the opening behind the counter, and move it to the middle of the aisle.
9. **Openings are 1.8 to 1.9 m where the playbook says 0.75 to 0.9 m.** The reading gives the 1 m walking agent as the reason, but the street door bakes at 1.4 m. The hinges at the shop-to-office opening are for a leaf nobody could hang. Fix: 1.4 m, or have the lead rule on inside door widths as was asked for the annex; make the shop-to-office opening a pair (hinges both jambs) or narrow it.
10. **The beam is parallel to the joists.** `GarageRoom` runs the bar joists along x at 2.4 m centres and the "old back wall" beam along x as well. Fix: run the joists front to back so that they bear on the beam, which is then why the beam and its column are there.
11. **The lift is against the side wall.** The outer post and its base plate are inside the wall line and the lifted car is 0.63 m from the block (`1200_dales_garage_bay_stand.jpg`, `1200_dales_garage_bay_seat.jpg`). The car is at 1.06 m, which is neither down nor at working height. Fix: move the lift 0.4 m toward bay two and raise the car to about 1.7 m, or set it at 0.9 m with a wheel off.
12. **Three cars, one model, two of them the same green.** The lifted car and the one across the back are identical and in sight of each other (`1200_dales_garage_ots.jpg`, `1200_dales_garage_bay_ots.jpg`). Fix: a second car kind or a pickup; the one "waiting on a part since spring" should look it (bonnet up, a wheel off, on stands). Partly stage 2.
13. **Dale's side of the counter is open to everyone.** The counter stops 3.2 m short of the office wall with no flap or return, and the stool stands in line with the door to the parts room (`1200_dales_garage_cot_stand.jpg`, `1200_dales_garage_office_ots.jpg`). Fix: a short return with a lift-up flap, leaving 1.4 m; move the stool to the register end.
14. **Comments that describe a different building.** "A cot under the window" and "benches under the high window" in `GarageRoom`; the back wall is blank by the reading. Fix the comments, or add the boarded window to Dale's room as in defect 6.
15. **The game still sends everyone to `dales_garage`.** Dale asleep, at supper and at work all stand by the car on the floor. Stated in the reading as a known limit. It must be wired before stage 2 is judged, since "asleep on the cot" and "supper on the hot plate" are in his schedule.

Credit where it is due:
- **Best thing: the line of sight through the building.** From the cot, through his door and the door behind the counter, Dale sees the counter stool and the office glass (`1200_dales_garage_cot_stand.jpg`): "to keep an eye on the stock" is built. From the customers' side you see the lamp-lit end of his room through the same two doors (`1200_dales_garage_office_stand.jpg`). Keep this whatever else moves.
- One plan function for front and inside is the right way to do it. The roll doors, the blank bay and the office glass are where the inside says, and the street seen from behind the counter is the yard across Depot Road (`1200_dales_garage_counter_ots.jpg`).
- The shop reads as altered: beam, piers, column, the paler strip of slab.
- The two counter anchors face each other 2.4 m apart with the tab book between them.
- Two ceiling heights, and a room with no ceiling light at all.

## What must change to pass

1. Take the generic front kit off the garage, so that the date stone, cornice and green shopfront go and the office glass stops at 2.7 m under the 2.9 m ceiling with a real head (defects 1 and 2). Re-shoot the street views.
2. Make the high strip real glazing with a frame inside and a daylight fixture, and show it from inside (defect 3).
3. Open one overhead door halfway, or have the lead rule that the doors stay shut and change Dale's file to match (defect 4).
4. Take the roof and lamp out of the shelf picture and build the board behind the counter as a fitting (defect 5).
5. Give the parts room and Dale's room three or four fixed things each (defect 6), and build the bench in (defect 7).

Defects 8 to 14 would lift the thin 4s and should be done in the same pass.

## Carry-overs for stage 2

- Wear: oil on the slab where the cars stand and not in an even pattern of spots, hand marks at the openings, soot above the unit heater and the wall heater, water under the slop sink.
- The shelf pictures, the labour-rate board (Dale does not read: who lettered it, and is it Lorraine's hand?), the calendar year.
- Traces from the file: the unopened county envelopes in a drawer, the tab book in marks only he can read, Stan's name somewhere it was never painted out, the radio in the shop, Big Stan's keys on the key board, the service manual Tyler reads.
- Dale's room: what five years on a cot looks like. It is not yet in any shot.
- Lighting mood, and the place after dark with the bay lights off and only the lamp by the cot.
- A night set of shots and a walk-through, which this evaluation did not have.
