# Dale's Auto and Parts: base interior evaluation 4 (stage 1, second judged version)

Evaluator: independent. I did not build it, did not judge the first version and did not read `garage-3.md`. Evidence, in the order I used it: the 27 shots at 12:00 and the four `extra_*.jpg` in `Docs/Interiors/garage/`, the two street shots in `Docs/Architecture/garage/shots/`, and `interiors.txt`, all looked at before any document. Then the playbook (stage 1), `EVALUATION.md`, `README.md`, the base interior reading in `Docs/Architecture/garage/reading.md`, `dale.json`, `GaragePlan`, `GarageRoom` and `PartsRack` in `BuildingInteriors.cs`, the garage branches of the ground floor bays in `BuildingBuilder.cs`, the garage line in `Dress` in `BuildingFacade.cs`, `GarageDress` in `TownWild.cs`, the pump line in `TownGenerator.cs`, the `garage` mood in `daylight.json`, and the ten `dales_garage` lines in `Docs/Interiors/base/verify.txt`. Last, `garage-1.md` and `garage-2.md`, to check what was fixed.

Limits of the evidence:
- I could not run Unity here. Every visual judgement is from the maker's shots. I took none of my own and walked nothing.
- All shots are at 12:00. Nothing after dark was judged (stage 2 carry-over).
- `visual-refs/` is not in this tree and the reading says the garage photos are still to be fetched, so nothing was compared with a peg.
- Reachability, the simulation tests (973 of 973), the console and the probe under the half-open door are taken from `verify.txt` (`RESULT: PASS`) and the job notes. I did not run them.
- No shot shows the lockers, hooks and hot plate shelf in Dale's room, the compressor corner, or the street door from inside at floor level. Those are judged from code.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A 1950s block service garage that reads from the shots alone: office and parts counter behind plate glass, two overhead doors, parts room behind the office, a back addition under a beam that the joists now bear on. The toilet is still a 12 square metre sealed void behind a picture of a door, and the "tyre store" still opens off the stock room |
| One building | 4 | Office glass, street door, high strip and both overhead doors are the same openings inside and out, and the views through all four agree both ways. The painted foot band of the front runs straight across the half-open overhead door as a knee-high black wall |
| Built in | 5 | Beam, piers, pipe column, slab joint, joists and deck, door tracks on straps, drains, air line with drops and reel, unit heater and flue, panel and conduit, lift, slop sink, a built bench with its tool board, the steel-framed strip, real shelving behind the counter and down the parts room. Carried by the shop; the wall shelving is still a picture |
| Specific (stage 1 level) | 4 | The tab book between the two counter anchors, the pickup seat on blocks, the door half up, the cot at the end of a line through three rooms, the car across the back. The three cars are one model in one green |
| Light (sources only) | 4 | Every source is marked and visible: office glass, the strip, grey light under the half-open door, eight battens (lit, a tube out, dead, one hung low over the bench), the lamp by the cot, a dead fitting in his room. Mood is stage 2 |
| Works in play | 4 | All ten anchors reachable, routes far over 0.9 m, every anchor now faces something worth seeing, no camera under 1.1 m. Four of nine cameras are still pulled in, and the main anchor stands about 0.9 m off the flank of the floor car |
| Serves the game | 4 | From the seat you watch him work with the road showing under the door; from the tab book he sees the yard gate; from the customers' side you can see that someone sleeps at the back. The spot the game sends everyone to shows mostly a car door at seated height |
| **Average** | **4.14** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met** | |
| **Result** | **PASS** | With defect 1 to be fixed and re-shot on landing. It is a few lines in `GarageDress` and does not need another evaluation |

Lived in is not scored: it is a stage 2 criterion. Surface finish, wear, small dressing, lighting mood and night shots are carry-overs at the end and nothing was taken off for them.

## What it reads as having been built as

My note, written from the shots before reading any document:

*"A long, low, one-storey garage in tan stucco with a stepped false front carrying the sign. From the street, left to right: a dead red pump, two bays of plate glass with a pop machine and shelves of cartons behind them, a steel PUSH door under a flat black canopy, a bay of wall with a slit of high glass and tyres and a drum under it, then two roll doors, the nearer one half up with a green car and an orange lift post showing under it. Inside it is two buildings under one roof. A low tiled office with a long panelled counter, a till and a red book, chairs under the glass, shelving of cartons behind the counter. A doorway behind the counter leads to a stock room with a run of steel shelving down the middle, and through that a door with one brown leaf to a small block room with a cot, a lamp on a crate and empty rails on the wall: somebody sleeps here. A block wall with a steel-framed opening separates all that from a high shop with a steel deck on dark joists, a deeper beam on block piers with one yellow-footed column across the middle, two roll doors with tracks back under the roof, a two-post lift with a car up on it, a car on the floor nose to the half-open door, a third across the back, a long wooden bench with a tool board, a red roll cab, a sink and a brown door in the corner. From the street door: the end of the counter and the shelves behind it; the shop is through an opening to one side.*

*What looks wrong: there is a black wall about knee high across the bottom of the half-open roll door, inside and out, so no car could ever have come through it. All three cars are the same green saloon. From the main standing spot the frame is mostly the side of a car. The rails in the cot room read as black bars floating off the wall. One extra shot has a big black shape across a third of the frame, as if the camera were inside a car. The shelves on the end wall of the stock room are a flat picture with a strip of tin roof along the top."*

That matches the reading: Stan's two-bay block garage of about 1955, the office and parts counter at one end, parts room behind, the 1970s addition where the back wall became a beam, the tyre store Dale sleeps in. I named every room and the addition without help. The half-open door, the strip and the bench seat, which the first round asked for, all read at once.

Where the plan is still weak:
- The toilet is 3.3 m by 3.6 m of plan behind a flat door (`GarageRoom` lines 1513 to 1519, 1542). The reading owns it as a known limit. It is far too big for one WC.
- The "old tyre store" opens only into the far corner of the parts room, with the toilet between it and the shop. The empty rack rails now say tyres, but nothing says how tyres got there. A blocked doorway in the toilet-side wall would settle it.
- The office side is still half the building. Believable as a parts store; noted, not marked down again.
- All four inside openings are 1.8 m cased holes. Given as deliberate (the walking agent is 1 m across), so not counted against the plan. The shop-to-office opening now has hinges on both jambs for the pair that is gone, which makes it honest.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes for the shop, the office and, now, the parts room. Dale's room only just. The toilet is not a room at all.**

Shop: with the cars, the roll cab, the drums, the tyres and the pickup seat gone, what is left is two overhead doors with their tracks and spring boxes, one of them half up; a drain in each bay; the two-post lift; bar joists front to back bearing on a steel beam, the beam on two block piers and a pipe column, and a different pour behind it; the air line round the walls with its drop and reel; the unit heater on its flue; the panel and conduit; the slop sink; the long bench with its vice, tool board and sockets; the steel-framed strip of wired glass; and a block wall to the roof with two steel-framed openings and the toilet door. That is a garage that was built in the fifties and pushed back later, and nothing else.

Office: the counter is fixed and stays, with the plate glass now stopping under the tile ceiling on real sills, the gas wall heater and its vent, the cased opening behind the counter and the opening to the shop. Still the front office of a garage.

Parts room: the first round called this a blank box. It now keeps the pier, the boxed beam under the tiles and the joint in the slab where the 1955 wall stood, plus three framed openings. If the shelving counts as fixed (it is steel racking built shelf by shelf), it is plainly a stock room. Without the racking it is a room with a history but no stated use.

Dale's room: the tyre-rack rails on the back wall, the surface-run socket, the dead ceiling fitting and the one door leaf survive. That is just enough to say "a store somebody has moved into", which is the right thing for it to say.

## What changed since the first round

Fixed, and confirmed in the shots or the code:
- The generic shopfront kit is off (`Dress` returns early for `garage`, `BuildingFacade.cs` line 53). No "1908", no cornice. The office glass stops under the 2.9 m ceiling with a head (`1200_dales_garage_counter_ots.jpg`, `garage_street.jpg`).
- The high strip is real glazing with a steel frame inside and a `window` fixture (`BuildingBuilder.cs` 316 to 321, `GarageRoom` 1705 to 1715; `extra_shop_front_wall.jpg`, `extra_halfdoor_inside.jpg`).
- Bay two's door is half up, a real opening, with a daylight fixture under it (`BuildingBuilder.cs` 327 to 339; `1200_dales_garage_seat_stand.jpg`, `garage_corner.jpg`).
- The joists run front to back and bear on the beam (line 1549).
- The bench is one built run with a vice, shelf, tool board, sockets and a low batten, and the anchor looks at it (`1200_dales_garage_bench_ots.jpg`, `extra_bench.jpg`).
- Behind the counter and down the middle of the parts room the shelving is geometry (`PartsRack`), no two bays alike (`1200_dales_garage_office_stand.jpg`, `1200_dales_garage_parts_stand.jpg`).
- The parts room has the old wall's pier, boxed beam and slab joint. Dale's room has rack rails, a socket and a dead fitting.
- The cot anchor faces the cot; the parts anchor looks down the aisle; the bay anchor is beside the lift (`1200_dales_garage_cot_stand.jpg`, `1200_dales_garage_parts_stand.jpg`, `1200_dales_garage_bay_stand.jpg`).
- The lift is 0.35 m off the side wall and the car on it is at working height.
- The pump stands at the office end, clear of the glass and the doors; the tyres and drum are under the strip bay (`1200_dales_garage_front.jpg`).
- There is a place to hang around: the pickup bench seat against the office wall with its own anchor, looking at the car on the floor and the road under the door (`1200_dales_garage_seat_stand.jpg`).
- The way from the office to the shop is shown (`extra_office_to_shop.jpg`).
- Cameras pulled in: four of nine, shortest 1.14 m (was six of eight, shortest 0.93 m).
- The dates are reconciled (built about 1955, Stan's from 1965), and the stale "under the window" comments are gone.

Not fixed, or only partly:
- Three cars of one model in one colour (defect 2).
- The toilet void and the tyre store's position (defects 5 and 6).
- The wall runs of shelving are still flat pictures, and `shelf_parts` on the parts room's end wall still has the strip of tin roof along its top (defect 7).
- The counter still has no flap or return (defect 9).
- The camera behind the counter moved from 0.93 m to 1.14 m only (defect 4).

## Defects, ranked

1. **A knee-high black wall crosses the half-open overhead door.** `GarageDress` paints the front's foot band as one box the full width of the building, `-hw` to `hw`, 0 to 0.45 m high (`TownWild.cs` line 1204), and the grime panel `wear_base` above it from 0.45 to 1.4 m the same way (line 1206). The band therefore stands across bay two's opening, which `BuildingBuilder.cs` 327 to 339 builds clear to the floor. The opening is 1.45 m high, so its bottom third is a black plate, and the grime decal hangs in the air across the rest. It shows from the street (`garage_corner.jpg`, `garage_street.jpg`, `1200_dales_garage_front.jpg`: the band runs unbroken under the raised curtain) and from inside (`1200_dales_garage_seat_stand.jpg`, `1200_dales_garage_seat_ots.jpg`, `1200_dales_garage_ots.jpg`, `extra_shop_front_wall.jpg`: a black upstand with the truck's wheels behind it). No car could have been driven over it, the oil-dark apron outside ramps up to a wall, and the reading's "the road sees his legs" is cut off at the knee. In `1200_dales_garage_front.jpg` the bottom of the street door also looks as black as the band either side of it; check whether the band crosses the door you walk through as well. Fix: build the band and `wear_base` bay by bay, as the piers already are, and leave out `x0 + 0.3` to `x1 - 0.3` of both roll bays (a foot band never crosses a vehicle door, open or shut) and the street door's width. If something must show why nobody walks in, use a chain across or the nose of the car. Re-shoot the two street shots and the seat shots.
2. **Three cars, one model, one green, all in sight of each other.** `r.Prop("car", ...)` three times (lines 1591, 1592, 1594). Every shop shot shows at least two (`1200_dales_garage_seat_ots.jpg` shows all three). This is the repetition check in `EVALUATION.md` (same prop within sight of itself), and it flattens the one piece of story the base carries: the car "waiting on a part since spring" looks exactly like the one that came in today. Fix: a second vehicle kind for one of them (a pickup for the Tri-County man is in Dale's file, and Ruth Okafor's Buick is in his mornings), a different colour on another, and the one across the back on stands with the bonnet up or a wheel off. The floor car being crooked is right; keep it.
3. **The main anchor's view is a car door.** `dales_garage` (line 1782) stands at `L2 + 2.0`, about 0.9 m off the flank of the floor car, facing it. At seated height the car fills two thirds of the frame (`1200_dales_garage_seat.jpg`) and at standing height a third (`1200_dales_garage_stand.jpg`). Until the game uses the other anchors this is where every conversation at the garage happens. Fix: move it 0.6 m toward the walkway and 0.8 m toward the front, at the car's front wing and turned 20 to 30 degrees toward the half-open door, so the frame holds Dale, the wing and the daylight under the door.
4. **Four of nine cameras are still pulled in.** `dales_garage_counter` to 1.14 m, `dales_garage_seat` to 1.36 m, `dales_garage_office` to 1.90 m, `dales_garage_bay` to 2.33 m (`interiors.txt`). The seat is against a wall by nature and the frames all work (`1200_dales_garage_counter_ots.jpg` is good), so this passes, but the tab-book anchor is the one the place exists for. Behind the counter there is 1.9 m less a 0.25 m rack (lines 1669, 1680, 1785). Fix: bring the counter 0.4 m toward the glass (`kz0 = Z1 - 2.9`), which leaves the customers 2.4 m, and keep the anchor 0.7 m behind it.
5. **The toilet is a sealed 3.3 m by 3.6 m void** behind a flat door (lines 1513 to 1519, 1542). Fix: shrink it to about 1.6 m by 2.2 m and give the rest to Dale's room or to a recess off the shop for the compressor; build the inside only if the game needs it.
6. **The tyre store is reached only through the stock room.** Fix: a blocked doorway (a patch of different block with a steel lintel left in) in the wall between Dale's room and the shop side, or in the toilet wall, so the store once opened toward the bays. It is one more time layer for one box.
7. **The wall runs of shelving are still flat pictures.** `shelf_hardware` in the shop along the office wall (line 1650) and on the parts room's back wall (1729), `shelf_parts` on its end wall (1731). The end wall one closes the view down the aisle from the parts anchor and still has the corrugated roof strip along its top (`1200_dales_garage_parts_stand.jpg`, `1200_dales_garage_parts_seat.jpg`, far end). Fix: use `PartsRack` for the end wall run, since it is the one the anchor looks at; crop the roof strip from the picture for the others. The rest can wait for stage 2.
8. **The over-the-shoulder camera at the cot stands outside the room.** `dales_garage_cot` is 1.0 m inside his door, so the camera sits back in the parts room against the end shelving, and half the frame is the block jamb and a shelf at the lens (`1200_dales_garage_cot_ots.jpg`). The seated and standing shots are good. Fix: move the anchor 0.5 m further in and turn it 10 degrees toward the lockers, so the camera is in the doorway and the frame holds the cot, the lamp and what he owns. No shot yet shows the lockers, hooks or hot plate shelf; add one.
9. **Dale's side of the counter is still open at its end.** The counter stops 3.2 m short of the shop wall with no return or flap (line 1669; `1200_dales_garage_inside_ots.jpg`). The gap is also the straight way from the shop to his side, so it works in use, but nothing marks where the public stops. Fix: a 0.9 m return with a lift-up flap left up, keeping 1.8 m clear for the agent.
10. **Minor.**
    - The empty tyre-rack rails read as black bars floating off the wall (`1200_dales_garage_cot_stand.jpg`). Add an upright at each end from floor to top rail, and leave one bald tyre in them.
    - `extra_halfdoor_inside.jpg` has a black shape across a third of the frame: the camera is inside or against a car whose inner faces are unlit. It is a shot fault, not a room fault, but replace the shot, since it is the only one taken to show the half-open door from inside.
    - The view from the street door (`1200_dales_garage_inside_*`) holds the counter and the shelves but the opening to the shop is only a sliver at the right edge of the over-the-shoulder shot. Turning `dales_garage_inside` 10 to 15 degrees further toward the shop wall would put the opening and the lifted car in the first view, as `extra_office_to_shop.jpg` shows it can be.
    - The shell's 0.1 m dark skirting runs round a block workshop. A painted dado band would be truer.

Credit where it is due:
- **Best thing: the half-open door with the pickup seat facing it.** From `dales_garage_seat` you sit against the office wall and watch the car on the floor, the lift beyond it and the road under the curtain (`1200_dales_garage_seat_stand.jpg`). That is "hanging around the garage while he works" and "at two he shouts across Depot Road" built as one place. Once the foot band is out of the opening it will be the picture of this building.
- **The line through three rooms** is kept: from the customers' side, past the till, through the parts room to the lit end of his room (`1200_dales_garage_office_stand.jpg`).
- **One plan function still drives both sides.** `GaragePlan` gives the front and the room the same bays, so the street shots show the pop machine, the cartons behind the counter, the shop's deck through the strip and the lift through the open door exactly where the inside has them, and from the tab book you look out at the yard (`1200_dales_garage_counter_stand.jpg`).
- **The addition explains itself now.** Joists on the beam, the beam on piers and a column, the line carried through the parts room.
- **Two ceilings and three kinds of light source,** and one room whose only light is a lamp on a crate.

## Hard checks (stage 1)

| Check | Result |
| --- | --- |
| `reading.md` exists and names the real plan | Yes for the type. No one named building and no pegs fetched yet |
| Every window and door matches the exterior in position, size and sill height | Yes for the wall openings: glass, street door, strip and both overhead doors come from `GaragePlan` and agree in the shots. The foot band laid across the half-open door (defect 1) is a fault of the front's dress, not a mismatch of openings, but it must go |
| Fits inside the exterior with real wall thickness | Yes |
| Every named anchor present and reachable; routes at least 0.9 m | Yes, by `verify.txt` (ten `dales_garage` anchors reachable, `RESULT: PASS`) and by the dimensions in code. Not walked by me |
| Camera does not pass through walls or furniture | None seen at the nine anchors. Pulled in at four, shortest 1.14 m |
| At least five built-in elements | Yes, well over, in the shop and the office; enough in the other two rooms |
| At least two time layers | Yes: 1955, the 1970s addition, the battens and machine, the cot |
| Light sources marked | Yes |
| No console errors; simulation tests pass | Reported: 973 of 973, console clean but for a Unity CDN timeout. Not run by me |

## What must change

To land: defect 1, with new street shots and seat shots. Nothing else blocks stage 2.

Worth doing in the same pass because they are small and each lifts a 4: defect 2 (vary the cars), defect 3 (move the main anchor), defect 7's end wall and defect 8.

## Carry-overs to stage 2 (not scored here)

- Wear: oil under the engines and at the lift pads and not an even scatter of round spots; hand marks at the openings; soot over the unit heater and the wall heater; water under the slop sink; tyre scuffs low on the walls of his room.
- The shop at noon is an even grey. The back under the dead batten should be left dark, with the strip and the door the two pale patches at the front.
- Small things: the tool board is rectangles, the hot plate, pan and radio are dark boxes, the tab book is a red slab, the heater in his room reads as a crate with an orange face.
- Traces from the file: unopened county envelopes in a drawer, the tab book in marks only he can read, the labour rates lettered in a hand that is not his, Stan's name somewhere it was never painted out, Big Stan's keys on the key board, the radio in the shop.
- Dale's room after five years on a cot, and the place after dark with the bay lights off and only the lamp by the cot.
- Night shots and a walk-through, which this evaluation did not have.
