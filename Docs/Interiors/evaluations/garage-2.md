# Dale's Auto and Parts: base interior evaluation 2 (stage 1)

Evaluator: independent, did not build it, did not read `garage-1.md`. Evidence: the 25 shots at 12:00 in `Docs/Interiors/garage/` (looked at before anything else) and `interiors.txt`, the two older street shots in `Docs/Architecture/garage/shots/`, then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/garage/reading.md`, `dale.json`, `GaragePlan` and `GarageRoom` in `BuildingInteriors.cs`, the garage branches of the ground floor bays and `Bay` in `BuildingBuilder.cs`, `GarageDress` in `TownWild.cs`, the `Outside` street props in `TownGenerator.cs`, and the `dales_garage` lines of `Docs/Interiors/base/verify.txt`.

Limits of this evaluation, stated plainly:
- I could not run Unity here, so I took no shots of my own. Everything visual is judged from the maker's shots, and four things no shot shows are judged from code only (marked below).
- Console errors and the simulation tests were not run by me.
- There are no pegs in this checkout (`visual-refs/` is absent) and the reading says the photos are still to be fetched, so nothing was compared against a photo.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Reads from the shots alone as a block service garage with an office, a parts counter and a back addition. The roof steel does not make structural sense, the "tyre store" cannot be reached from the shop, and the toilet is a sealed box |
| One building | 4 | Office glass, street door and both overhead doors are the same openings inside and out and the views through them agree. The high strip is a black slab from inside, and the dead pump now stands in front of an overhead door |
| Built in | 4 | The shop has a real skeleton: beam, piers, pipe column, joists, door tracks, air line, unit heater, lift, drains, panel. The other three rooms are block boxes whose main fitting is one flat photograph of shelves |
| Specific (stage 1 level) | 4 | The tab book on the counter, the hand-lettered rates, the key board, the pop machine and the car that has waited since spring are Dale's. Three identical saloons, no Big Stan, and his own room is in no shot |
| Light (sources only) | 4 | Battens lit, half lit and dead, the office glass and the cot lamp are all marked. The strip that the reading counts as the shop's daylight gives none and has no fixture |
| Works in play | **3** | Everything is reachable and the routes are wide, but six of eight cameras are pulled in (the counter to 0.93 m), four anchors face a flat surface at under 2 m, and the cot anchor faces out of its room |
| Serves the game | 4 | From behind the counter you look straight at the yard gate, and from the customer's side straight through to Dale's room. There is nowhere for the player to hang around while he works |
| **Average** | **3.86** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | Works in play is 3, and the average is under 4 |
| **Result** | **FAIL** | |

Lived in is not scored: it is a stage 2 criterion. Surface finish, wear, small dressing and lighting mood are carried over at the end.

## What it reads as having been built as

My note, written from the shots before reading any document:

*"A single-storey painted block garage on a street front. From the street, left to right: two bays of plate glass, a street door under a tin canopy, a blank bay with a high dark strip, then overhead doors. Inside there are two different buildings under one roof. The larger is a workshop hall with a steel deck on dark beams, two overhead doors seen from inside with their tracks, a two-post lift with a car up on it, a car on the floor, a third car across the back, a deeper beam on a block pier and a thin yellow-footed column across the middle of the hall, and a blank back wall with two small benches, a roll cab and a sink. The smaller is a tiled-ceiling office: a long panelled counter end-on to the door, a till and a red book on it, waiting chairs under the glass, a pop machine, a brown heater. Behind the counter an opening leads to a store room of shelving, and through that another opening with one brown door leaf leads to a back room with a shelf and two black boxes. From the street door I see the counter running away from me, the pop machine and a picture of shelves on the wall. I do not see the workshop or anyone's way to it.*

*What looks wrong: every shelf is the same flat photograph, with a strip of corrugated roof and sky along its top, and in the office it hangs on the wall above the floor like a poster. The two benches are the same small broken-looking object twice, lost on a huge blank wall. The three cars are one model. The office floor has the same oil spots as the workshop. The right-hand lift post is almost touching the side wall. From the parts-room spot and the bench spot all I can see is a flat surface. The room called the cot room shows me no cot."*

That matches the reading: a 1955 two-bay block garage, office and parts counter at one end, parts room behind, a 1970s back addition where the old wall became a beam. The plan reads. The addition reads too: the pier, the column, the deeper beam and the change of slab are all in `1200_dales_garage_ots.jpg`. That is the best thing in the job.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**The shop: yes. The other three rooms: barely.**

With every car, bench, drum, chair and shelf gone, the shop is still plainly a garage. It keeps the two overhead doors with their tracks and spring boxes, the lift, the drains, the air line with its drops and hose reel, the unit heater on its flue, the panel and conduit, the slop sink, the toilet door, and above all the beam on its piers with the pipe column and the strip of newer slab. You could tell it was built in 1955 and pushed back later.

The office keeps its counter, its plate glass with sills, the wall heater and a lower tile ceiling, which is enough to say "front office of a works", though nothing says it was ever shut off from the shop.

The parts room, emptied, is a block box with three wide holes in it and a tube light. Dale's room, emptied, is a block box with one hole, one door leaf and a plank shelf. Nothing in it says tyre store: no racks, no rack fixings, no marks. The toilet does not exist behind its door. So of five rooms in the plan, one is a real room without its furniture, one is passable, two are boxes and one is a picture of a door.

## Defects, ranked

1. **Three anchors show a wall, and one shows the wrong room.**
   - `dales_garage_cot` (code line 1718, yaw 0) stands 1.9 m in front of the cot and faces away from it, out through the door. The camera is pulled in to 1.94 m and sits over the cot. No shot of the 24 inside shows the cot, the crate lamp, the lockers or the jacket hooks, so the room that carries most of Dale's story has no evidence at all. Shots: `1200_dales_garage_cot_ots.jpg`, `_stand`, `_seat`. Fix: put the anchor just inside his door (about `X1 - 1.6`, `zP - 1.0`) at yaw 180 to 200 so the cot, lamp and lockers are the view, and re-shoot.
   - `dales_garage_parts` (line 1695) faces the middle shelf run from 1.55 m with a wall 1.4 m behind, camera pulled to 1.42 m. Standing and seated shots are a flat photograph edge to edge (`1200_dales_garage_parts_stand.jpg`, `_seat`). Fix: stand it at the end of the middle run looking down the aisle toward Dale's door (about `px + 1.2`, `zm + 1.6`, yaw 90).
   - `dales_garage_bench` (line 1736) stands between the two benches and looks at bare block (`1200_dales_garage_bench_stand.jpg`, `_seat`). Fix: one continuous bench (see defect 6) with the anchor at its vise, or turn the anchor 30 degrees to one bench.
   - `dales_garage_bay` (line 1735) is 1.7 m from the lifted car's rear bumper, which fills the seated shot (`1200_dales_garage_bay_seat.jpg`). Fix: move it to the side of the lift, beside the outer post on the bay-two side, facing under the car.
2. **The camera behind the counter is at 0.93 m.** Dale's side of the counter is 1.8 m deep and `dales_garage_counter` (line 1737) stands 0.95 m off the back wall (`interiors.txt`; `1200_dales_garage_counter_ots.jpg`). This is the tab-book anchor, the one conversation spot the place exists for. Fix: bring the counter 0.5 m toward the glass (`kz0 = Z1 - 2.9`, `kz1 = Z1 - 2.3`), which still leaves the customers 2.3 m, and stand the anchor 1.6 m off the back wall.
3. **The high strip of "wired glass" is not glass from inside, and gives no daylight.** Outside (`BuildingBuilder.cs` 316 to 321) it is `Fill.Glass`: a painted window picture with a `trim_dark` box behind it at z -0.16 to -0.10. Inside (`BuildingInteriors.cs` 1679) the block skin is cut round the same rectangle, so what the shop sees is the back of that dark box. `ShopWindows` hangs a `window` fixture only on the office bays, so the strip is not a light source either. The reading lists it as one of the shop's two sources of daylight. No shot looks at the inside of the shop's front wall, so this is from code. Fix: make the strip a see-through opening with a wired `glass_pane` in it, as the office glass is done at line 1672, add a `window` fixture for it, and take a shot from the bench looking at the front wall.
4. **The dead pump stands in front of an overhead door.** `TownGenerator.cs` 604 to 611 lines the `Outside` props for `dales_garage` (tyres, drum, tyres, pump) along the wall away from the door at 1.9, 3.05, 4.2 and 5.35 m. Since the plan moved the shop to that side, the pump lands about 0.5 m inside the jamb of the second overhead door, half a metre off the wall (`1200_dales_garage_front.jpg`: the pump overlaps the roll door). Inside, a car stands in that bay. Outside, it could not have been driven in. The reading also says the pump stands "on its island", which would be out by the kerb, not against the wall. Fix: keep the tyres and drum under the strip bay only (building x from about -3.3 to -0.5), and put the pump on a low concrete island at the kerb in front of the pier between the door bay and the strip bay, or in front of the office glass.
5. **Every shelf is one flat photograph, and it is the wrong photograph.** `shelf_parts` is used seven times in this building (lines 1631, 1654, 1686, 1687, 1689, 1691 and the tiling counts), always two or three copies side by side, so the same oil bottles and the same four fan belts repeat within sight of themselves in every shot of the office and the parts room (`1200_dales_garage_office_stand.jpg`, `1200_dales_garage_parts_ots.jpg`, `1200_dales_garage_cot_stand.jpg`). The picture has a corrugated roof edge and a band of grey sky along its top, so each run reads as a photo of an outdoor stall. Worst is line 1654: the "pegboard with belts and hoses" behind the counter is the same floor-shelving photo hung from 0.95 m to 2.4 m, so a bottom shelf of oil cans floats at waist height with no shelf under it. From the door (`1200_dales_garage_inside_stand.jpg`) it reads as a poster of a shop. This fails the Gate 1 repetition check. Fix for stage 1: build the shelving as real steel uprights and shelves at least on the middle run and behind the counter (boxes are enough), crop the roof and sky off the picture, use a second picture for alternate bays, and make the wall behind the counter an actual pegboard panel with a few belts on hooks.
6. **The back wall of the shop is two toy benches on 10 m of bare block.** Two copies of the same `workbench` prop, each about 1.1 m wide, 2 m apart, same yaw, with torn-looking geometry (`1200_dales_garage_bench_ots.jpg`). This is where Tyler fitted the alternator and where he will work Saturdays. Fix: one built-in bench 4 to 5 m long along the back wall (plank top on a steel angle frame, a vise at one end, a shelf under, a board of tools over it, the air drop that line 1619 already brings down beside it), with the roll cab pulled out at an angle. That gives the wall a fitting and the anchor something to look at.
7. **The roof steel would not have been built this way.** The "bar joists" (line 1548 to 1549) run parallel to the street, from the side wall to the office wall, and the beam that replaced the 1955 back wall (line 1550) runs the same way. A wall parallel to the joists carried none of them, so taking it out would need no beam, no piers and no column. The beam is the building's main time layer, so it should be doing work. Fix: run the joists front to back, bearing on the front wall, the beam and the back wall, at about 1.2 to 1.5 m centres. The beam, piers and pipe column then explain themselves, and the door tracks hang across the joists as they do in life.
8. **The "old tyre store" is not where a tyre store would be, and nothing in it says tyres.** Dale's room opens only into the far corner of the parts room (line 1529), about 12 m of walking and two openings from the bays, with the toilet between it and the shop. A tyre store opens off the shop. Fix, either: (a) keep the room, and add a blocked-up doorway in the toilet-side wall or call it the old stock room in the reading, or (b) swap it with the toilet so its original door was off the shop and has since been blocked. Either way put a run of empty steel tyre racks on one wall with a few tyres left in them. That is a built-in element and a time layer at once.
9. **The toilet is a door painted on a sealed 3.3 m by 3.6 m void** (lines 1512 to 1518, 1541). The reading owns up to it. It is still 12 square metres of plan with nothing in it, and too big for one WC. Fix: shrink it to about 1.6 m by 2.2 m and give the rest to Dale's room or to a real tyre store off the shop; build it later if the game needs it.
10. **Nothing shuts.** All four inside openings are 1.8 m wide steel-framed holes with no leaf except half of Dale's (lines 1500, 1522, 1529), against the playbook's 0.75 to 0.9 m door range. The reading gives the reason (a 1 m walking agent). The result is that a heated office with a gas wall heater stands permanently open to an unheated shop, and the parts stock is open on three sides. Fix: keep the widths if the agent needs them, but hang a propped-open door leaf or a pair on the office-to-shop opening (the hinges at line 1511 are already there), and a strip curtain or a leaf folded back on the shop-to-parts opening.
11. **No shot shows the way from the office to the shop.** The opening is 3.2 to 5.0 m back along the wall beside the street door (line 1500, `b0` to `b1`), behind and to the right of the from-the-door view (`1200_dales_garage_inside_*`), and the game sends Dale and everyone else to the shop. A first-time player comes in, sees an empty counter and no Dale. Fix: turn `dales_garage_inside` to about yaw 150 to 160 so the frame holds the counter end and the opening with the shop beyond it, and add a shot through the opening.
12. **Dale's schedule has no places yet.** "Asleep on the cot", "supper off the hot plate, bay lights off" and "at the counter" all resolve to `dales_garage`, standing by the car on the floor (reading, "The game still sends everyone at the garage to `dales_garage`"). The anchors exist, which is the stage 1 duty, but until they are wired the room does not work as his file says. Also his file has "bay door half up, radio on" while both doors are fixed shut. Carry to whoever owns the schedule wiring. If one door can be modelled a third open with daylight under it, do that in the base.
13. **Nowhere to hang around.** Dale's file bonds through "hanging around the garage while he works and handing him the right spanner". There is no stool, crate or drum to sit on by the bays and no visitor anchor. Fix: an upturned crate or a shop stool by the pipe column, with an anchor `dales_garage_visitor` facing the car on the floor.
14. **Three of the same car, dead square.** `car` is placed three times (lines 1589 to 1592), two at exactly 90 degrees. Two are the same green. Fix: vary the kind (a pickup for the Tri-County man is in his file), and park the floor car 2 or 3 degrees off the bay line.
15. **The outer lift post is against the side wall.** The post at `L1 - 1.45` is about 0.1 m off the wall and its foot plate runs into it (`1200_dales_garage_bay_stand.jpg`). Nobody could work that side of the car. Fix: move the lift 0.35 m toward bay two (the gap to the floor car is 1.0 m now, so move that car too) or narrow the lift to 1.3 m half-width.
16. **Minor.**
    - The second waste-oil drum (line 1633, z `zA + 1.42`) stands 0.4 m across the shop-to-parts opening (`a0 = Z0 + 7.7`). About 1.4 m stays clear, so it passes, but move it to `zA + 0.9`.
    - Stale comments say "benches under the high window" (line 1594) and "a cot under the window" (line 1697). There are no back windows.
    - Dale's file says his father opened the garage the year Dale was born, about 1965. The reading and the code comment say 1955. One of them should change.
    - The shell puts a 0.1 m dark skirting round a block workshop (`Shell`). A painted dado band would be truer than a skirting.

Credit where it is due:
- **One plan function drives both sides.** `GaragePlan` is read by the front and the room, so the glass, the door and the overhead doors cannot drift apart. `1200_dales_garage_front.jpg` shows the pop machine and the counter through the glass exactly where `1200_dales_garage_inside_ots.jpg` has them.
- **The counter looks at the yard gate.** `1200_dales_garage_counter_stand.jpg`: from the tab book Dale sees the street, the box cars and the gate where Marcus comes out at two.
- **The line through three rooms.** From the customer's side (`1200_dales_garage_office_stand.jpg`) you see past the counter, through the parts room, to the one door leaf and the shelf in Dale's room. A player can notice that someone lives back there without being told.
- **The addition.** Pier, column, beam and slab strip, all visible from the main anchor.
- **Routes.** The walkway is 4 m, every opening 1.8 m, all nine `dales_garage` anchors in `verify.txt` are reachable.

## Hard checks (stage 1)

| Check | Result |
| --- | --- |
| `reading.md` exists and names the real plan | Yes for the type. No named building and no pegs fetched |
| Every window and door matches the exterior | Office glass, door, overhead doors: yes. High strip: same rectangle, but opaque from inside (defect 3) |
| Fits inside the exterior with real wall thickness | Yes: 0.25 m walls, 3.85 m ceiling under a 4.6 m front |
| Every named anchor present and reachable, routes 0.9 m | Yes (`verify.txt` lines 23, 65, 163 to 169). Tightest clear width found is 1.0 m between the lift post and the floor car |
| Camera does not pass through walls or furniture | Not passed through, but pulled in at six of eight anchors, one to 0.93 m |
| At least five built-in elements | Yes in the shop (more than ten). Not in the parts room or Dale's room |
| At least two time layers | Yes: 1955 front, 1970s addition, later battens and machine, the cot |
| Light sources marked | Yes, except the strip |
| No console errors, simulation tests pass | Not run by me |

## The extra question

*Jov has rejected work for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?*

The shop, no. The office and parts room, probably yes: flat photographs for shelves, every large piece square to the walls, two identical benches, three identical cars, four identical doorways.

## What would lift it to a pass

Works in play must reach 4. That needs defects 1 and 2 fixed and re-shot: the cot, parts, bench and bay anchors turned to something worth seeing, and the counter moved so the camera behind it has room. Defect 11 (see the way to the shop from the door) and 13 (a place to hang around) belong with them.

To hold one building at 4 on a re-check, fix defects 3 and 4: real glass in the strip with a light fixture and a shot of it, and the pump off the overhead door.

To raise the average past 4 with any margin, fix 5 and 6 (real shelving behind the counter and on the middle run, one long built-in bench) and 7 (joists the right way round). Those lift built in to 5.

New shots wanted with the next version: the shop's front wall from inside, the office-to-shop opening from both sides, Dale's room facing the cot, and current street shots to replace the two old ones.

## Carry-overs to stage 2 (not scored here)

- The office floor uses the shop's `garage_floor` with the same oil spots. An office of 1955 would have tile or lino, worn at the door and along the customers' side of the counter.
- The oil spots in the bays are an even pattern of round blobs. They want to be under the engines and at the lift pads, not on a grid.
- Every wall in every room is the same clean painted block. Hand marks at the openings, tyre scuffs in the old store, a heat stain over the hot plate, soot over the unit heater.
- The light at noon is even grey everywhere in the shop. Once the strip is real glass it should be the one pale patch at the front, with the back under the dead batten left dark.
- The hot plate, pan and radio are black boxes that do not read (`1200_dales_garage_cot_ots.jpg`). The tab book is a red slab. Smalls.
- Big Stan, the 1979 wrecker, is nowhere in or outside the place that is built round him. That is not a base-interior matter, but the stage 2 thread should know there is no trace of him yet: keys on the board, a light bar on a shelf, a photograph.
- Nothing yet says a county letter, unopened paperwork since Lorraine, or forty households on a tab. A drawer, a spike of invoices, envelopes.
