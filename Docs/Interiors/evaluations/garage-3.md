# Dale's Auto and Parts: base interior evaluation 3 (stage 1, second judged version)

Evaluator: independent. I did not build it, did not judge the first version, and did not read `garage-4.md`. Evidence, in this order: the 34 shots at 12:00 in `Docs/Interiors/garage/` (30 anchor shots, `front`, and the four `extra_*`), the two street shots in `Docs/Architecture/garage/shots/`, and `interiors.txt`, all looked at before any document. Then the playbook (stage 1), `EVALUATION.md`, `README.md`, the base interior reading in `Docs/Architecture/garage/reading.md`, `dale.json`, `GaragePlan`, `GarageRoom` and `PartsRack` in `BuildingInteriors.cs`, the garage branches of the ground floor bays in `BuildingBuilder.cs`, the garage line in `Dress` in `BuildingFacade.cs`, `GarageDress` in `TownWild.cs`, the pump line in `TownGenerator.cs`, and the `dales_garage` lines in `Docs/Interiors/base/verify.txt`. Last, `garage-1.md` and `garage-2.md`, to check what was fixed.

Limits of the evidence:
- I could not run Unity here, so I took no shots of my own. Everything visual is judged from the shots in the folder.
- All shots are at 12:00. Nothing after dark was judged. That is a stage 2 matter.
- There is no walk-through recording. For walking I rely on the ten `reachable` lines in `verify.txt` (RESULT: PASS) and the dimensions in code.
- Simulation tests (973 of 973), the console (clean but for a Unity CDN timeout) and the probe under the half-open door are as reported to me. I did not run them.
- `visual-refs/` is not in this tree, so nothing was compared with a peg.
- `extra_halfdoor_inside.jpg` was taken from inside the floor car's body. A black shape covers the lower left half of the frame, including most of the opening it was meant to show.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Office and parts counter behind plate glass at one end, two overhead doors, parts room behind the office, a back addition under a beam that now carries the joists. It reads from the shots alone. The toilet is a door on a sealed 12 square metre box, and the overhead doors are roller curtains with sectional-door tracks |
| One building | 4 | Door, office glass, strip and both overhead doors are the same openings inside and out, and the views through them agree in both directions. But the dark band painted along the foot of the front runs straight across the open bay and the street door |
| Built in | 4 | The shop has a full skeleton, the bench is now built in, and the two back rooms have fixed things of their own. Three runs of shelving are still a flat photograph, and the toilet is a painted door. A strong 4 |
| Specific (stage 1 level) | 4 | The tab book between the two counter anchors, the cot seen through two doorways, the pickup seat, the door half up, Stan's tool board with two tools gone. The three cars are one model in one green, and the till faces the customers |
| Light (sources only) | 4 | Office glass, the strip and the half-open door are real daylight with fixtures. Battens lit, a tube short and dead, one hung low over the bench, the lamp by the cot, a dead fitting over it. Mood is left to stage 2 |
| Works in play | 4 | All ten anchors reachable, routes far over 0.9 m, a loop through the parts room, and every anchor now looks at something. Four of nine cameras are still pulled in (the counter to 1.14 m), and the cot's camera stands outside his room |
| Serves the game | 5 | From the tab book Dale sees the yard gate. From the shop he sees the road under the door. A customer at the counter sees the lamp-lit end of the room he sleeps in. There is a seat to hang around on while he works |
| **Average** | **4.14** | 29 over 7 |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met** | |
| **Result** | **PASS** | Defect 1 should be fixed and the front re-shot before stage 2 starts. It is a small change and does not need judging again |

Lived in, surface finish, wear, small dressing, traces of named people, lighting mood and night shots are stage 2. They are not scored and nothing was taken off for them.

## What it reads as having been built as

My note, written from the shots before reading any document:

*"A one-storey painted block service garage with a stepped false front and a sign. From the street, left to right: a dead pump, two bays of plate glass, a steel door marked PUSH under a tin canopy, a blank bay with a high strip of glass, then two roller doors, the nearer one half up with a green car's nose and two orange lift posts showing under it.*

*Inside, the building runs back from the street in two halves. One half is a high workshop under a steel deck on dark joists: two roller doors seen from inside with their tracks, a two-post lift against the side wall with a car up on it, a second car on the floor parked crooked with its nose to the half-open door, a third across the back, a deep beam on block piers with one yellow-footed pipe column across the middle of the hall, and behind that beam a different floor, a long wooden bench with a tool board, a red roll cab, a sink, and a brown door. A strip of high window, tyre stacks and a maroon bench seat stand on the office side at the front. The other half is lower, under ceiling tiles: a long panelled counter with a till and a red book, steel shelving behind it, a pop machine and waiting chairs under the glass, a rates board and a notice. A doorway behind the counter leads to a stock room of steel racking, and through that an open brown door leads to a block cell with a cot, a crate and a lamp.*

*From the street door I see the counter running away from me, the racking behind it, and the rates on the wall. The way into the workshop is an opening in the block wall at the end of the room, beside the door.*

*What looks wrong: the three cars are the same green saloon. A black band about knee high runs across the bottom of the open roller door, inside and out, and across the foot of the street door. The till's keys face the customer. The lifted car hangs at about waist height, too low to stand under. One extra shot is half covered by a black shape. The cell has three rails of bare brackets on the wall and a lamp that is a cube on a stick. The view from the cot spot over the shoulder is half door wall."*

That matches the reading: a two-bay block garage of about 1955, taken over by Stan in 1965, office and parts counter at one end, parts room behind, a 1970s addition where the old back wall became a beam, and the old tyre store that Dale sleeps in. I named the plan, the addition and the private room without help. The bare brackets are the reading's empty tyre-rack rails, which is a fair thing for them to be.

Where the plan is still weaker:
- The toilet is a 3.3 m by 3.6 m sealed box behind a picture of a door (`BuildingInteriors.cs` 1513 to 1519, 1542). The reading owns up to it.
- The "old tyre store" opens only into the far corner of the parts room, with the toilet between it and the shop. The rails on its wall now say tyres, but tyres would have been carried through the stock room.
- The office side is still half the building: 10.75 m of it for a garage whose own reading says "3 to 4 m of plate glass". It reads as a parts store, which the sign allows.
- The inside openings are 1.8 m. I was told this is on purpose for the 1 m walking agent, and I took nothing off. The opening from shop to office now has hinges on both jambs for a pair of doors, which makes sense of the width.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes for the shop and the office. Yes, just, for the two back rooms. The toilet is not a room.**

Shop: take out the cars, drums, tyres, roll cab and seat, and what stays is two overhead doors with tracks and spring boxes, a drain in each bay, the two-post lift, the beam on its two block piers with the pipe column under it and the joists bearing on it, the change of slab behind it, the air line round the walls with its drops and hose reel, the compressor, the unit heater on its flue, the panel and conduit, the slop sink, Stan's bench with its vice, tool board and sockets on conduit, the steel-framed strip of glass, and a block wall with two steel-framed openings and six hinges. Nobody could take that for anything but a garage that was pushed back once.

Office: the counter is fixed, so it stays, with the racking behind it, the key board and phone, the plate glass on painted sills with real heads under the tiles, the gas wall heater on its flue, and a tile ceiling nearly a metre under the shop's deck. Still a parts office.

Parts room: without its racking it is a block box with three framed openings, but the 1955 wall line now crosses it as a boxed beam, a pier and a joint in the slab. That is enough to say this room straddles the old building and the addition. Thin, but real.

Dale's room: three rails of empty rack arms along the back wall, a surface-run socket with its conduit, a dead ceiling fitting, one door leaf of a pair, a hook rail. It says store first and somebody's room second, which is the right order.

## First-round defects: fixed or not

| First-round defect | Now |
| --- | --- |
| Office glass taller than the office ceiling (garage-1 no. 1) | **Fixed.** `Dress` returns early for the garage (`BuildingFacade.cs` 53), so the glass stops at 2.7 m with a head under the 2.9 m tiles (`1200_dales_garage_counter_ots.jpg`) |
| Generic 1908 shopfront kit on a 1955 garage (garage-1 no. 2) | **Fixed.** Plain block front with the false front only (`1200_dales_garage_front.jpg`, `garage_street.jpg`) |
| High strip not a window, no daylight (garage-1 no. 3, garage-2 no. 3) | **Fixed.** A real opening with a pane, a steel frame and a `window` fixture (`BuildingBuilder.cs` 320, `BuildingInteriors.cs` 1705 to 1715; `extra_shop_front_wall.jpg`, `extra_halfdoor_inside.jpg`) |
| Both overhead doors shut, against Dale's file (garage-1 no. 4) | **Fixed,** with a new fault: see defect 1 below |
| Pump in front of an overhead door (garage-2 no. 4) | **Fixed.** It stands at the office end (`TownGenerator.cs` 614; `1200_dales_garage_front.jpg`) |
| Every shelf one flat photograph (garage-1 no. 5, garage-2 no. 5) | **Mostly fixed.** Real racking behind the counter and down the middle of the parts room (`PartsRack`). Three wall runs are still the photograph: defect 5 |
| Parts room and Dale's room have no skeleton (garage-1 no. 6) | **Fixed** to the level described above |
| Two toy benches on a bare wall (garage-1 no. 7, garage-2 no. 6) | **Fixed.** One 4.3 m built bench with vice, tool board, sockets and a low tube (`1200_dales_garage_bench_ots.jpg`, `extra_bench.jpg`) |
| Anchors facing a wall, cot anchor facing out of its room (garage-2 no. 1) | **Fixed.** Cot, parts, bench and bay each look at their subject |
| Camera behind the counter at 0.93 m (garage-2 no. 2) | **Improved** to 1.14 m. Still pulled in: defect 7 |
| Six of eight cameras pulled in (garage-1 no. 8) | **Improved** to four of nine (`interiors.txt`) |
| Joists parallel to the beam (garage-1 no. 10, garage-2 no. 7) | **Fixed.** Joists run front to back and bear on the beam (line 1549) |
| Lift post in the side wall (garage-1 no. 11, garage-2 no. 15) | **Half fixed.** The lift moved 0.35 m off the wall. The car is still at 1.06 m: defect 4 |
| Three cars of one model (garage-1 no. 12, garage-2 no. 14) | **Not fixed:** defect 2. The floor car is now parked crooked, which helps |
| Counter open at one end, stool in the doorway (garage-1 no. 13) | Stool moved to the till. The counter still stops 3.2 m short with no flap: defect 9 |
| No view of the way to the shop from the door (garage-2 no. 11) | **Fixed enough.** `_inside` is turned to 150 and `extra_office_to_shop.jpg` shows the opening with the cars beyond |
| Nowhere to hang around (garage-2 no. 13) | **Fixed.** The pickup bench seat on blocks with `dales_garage_seat` |
| Tyre store not off the shop, nothing says tyres (garage-2 no. 8) | Rails added. Position unchanged |
| Toilet a sealed void (garage-2 no. 9) | **Not fixed.** Stated as a known limit |
| Nothing shuts (garage-2 no. 10) | Unchanged, apart from hinges for a missing pair. Accepted as explained to me |
| Office floor wearing the shop's oil spots (garage-2 carry-over) | **Fixed.** The office has its own lino |
| 1955 against "the year you were born" | **Fixed in the reading:** built about 1955, Stan took it over in 1965 |
| Stale comments about back windows | **Fixed** |

## Defects, ranked

1. **The foot band crosses the open bay and the street door.** `GarageDress` in `TownWild.cs` line 1204 builds the painted band at the foot of the front as one box, 0.45 m high and 0.04 m thick, from one end of the building to the other. It therefore stands across the mouth of the half-open second bay, across the foot of the first roll door, and across the bottom of the street door. In the open bay it leaves a slot from 0.45 m to 1.45 m: a car could not be driven in, and from inside the shop the opening ends in a black board (`1200_dales_garage_seat_seat.jpg`, `1200_dales_garage_seat_stand.jpg`, `1200_dales_garage_ots.jpg`, right edge). From the street the same band runs under the door curtain and across the PUSH door (`1200_dales_garage_front.jpg`, `garage_corner.jpg`). The grime panel on line 1206 (0.45 m to 1.4 m, the full width) hangs across the same openings and the office glass; I could not see it in the shots, so check it. Fix: build the band and the grime panel bay by bay from `GaragePlan`, leaving out the two roll-door bays and the width of the street door, and return the band 0.04 m into each jamb. Re-shoot `front`, `seat_*`, `garage_corner.jpg` and `extra_halfdoor_inside.jpg`.
2. **Three cars, one model, one green, all in sight of each other.** `r.Prop("car", ...)` three times at `BuildingInteriors.cs` 1591, 1592 and 1594. In `extra_shop_front_wall.jpg`, `1200_dales_garage_seat_ots.jpg` and `1200_dales_garage_ots.jpg` all three are in one frame. This fails the repetition check in `EVALUATION.md` gate 1 and is the first thing a player will see as machine-made. Dale "knows every car in town by its sound"; here every car is the same one. Fix: the floor car and the lifted car of different kinds or at least different paint (Ruth Okafor's Buick and a Tri-County pickup are both in his file), and the one "waiting on a part since spring" with its bonnet up or a wheel off on stands, so that it reads as waiting.
3. **The overhead doors are two kinds of door at once.** The curtain is slatted roller shutter (`rollup`, `BuildingBuilder.cs` 336 to 344), which coils on a drum at the head. The inside has sectional-door tracks running 3.5 m back under the roof on hanger straps, and a spring shaft box (`BuildingInteriors.cs` 1562 to 1571). At the half-open door the tracks are empty where the top half of a sectional door would be lying (`1200_dales_garage_seat_ots.jpg`, `extra_halfdoor_inside.jpg`). Fix, either: keep the tracks, and in bay two lay two door sections in them from `Z1 - 0.1` to about `Z1 - 1.9` at 3.4 m; or drop the horizontal tracks and build a 0.4 m coil housing at each head, fatter over bay two.
4. **The car on the lift is at waist height.** Line 1591 lifts it to 1.06 m with the carriages at 1.0 to 1.4 m (`1200_dales_garage_bay_stand.jpg`, `1200_dales_garage_bay_seat.jpg`). The comment says "working height", and the `_bay` anchor is described as "looking up at the car on it", but nobody could stand under it. The posts and cross bar stop at 2.9 to 3.0 m, so the car cannot simply be raised. Fix: car at about 1.5 m, carriages and arms with it, posts and cross bar to 3.3 m (the joists are at 3.57 m and the door tracks end short of the lift). Or set it at 0.5 m with a wheel off.
5. **Three runs of shelving are still the flat photograph,** with its strip of corrugated roof along the top: along the office wall in the shop (lines 1649 to 1650; `1200_dales_garage_bay_ots.jpg`, left edge), and on two walls of the parts room (lines 1728 to 1731). The parts room ones close the view down the aisle (`1200_dales_garage_parts_stand.jpg`, `_seat`), show through the door behind the counter beside real racking (`1200_dales_garage_office_stand.jpg`), and fill the right of the cot's over-the-shoulder shot (`1200_dales_garage_cot_ots.jpg`). Fix: use `PartsRack` for all three, or at least for the end wall of the aisle and the run beside Dale's door.
6. **The till faces the customer.** `r.Prop("register", km + 1.3f, ..., 0, 1.05f)` at line 1673. From the customers' side you read its keys (`1200_dales_garage_office_stand.jpg`); from Dale's stool you see its vents and back (`1200_dales_garage_counter_ots.jpg`, `1200_dales_garage_counter_seat.jpg`). Fix: yaw 180.
7. **The camera behind the counter is at 1.14 m.** Dale's side is 1.9 m deep less 0.25 m of racking, and `_counter` stands 0.7 m off the counter (lines 1669, 1680, 1785; `interiors.txt`). The shot still frames well (`1200_dales_garage_counter_ots.jpg`), but this is the tab-book anchor. Fix: `kz0 = Z1 - 3.0`, `kz1 = Z1 - 2.4`. The customers keep 2.4 m.
8. **The cot's camera is in the parts room.** `_cot` is 1.1 m inside his door at yaw 170 (line 1766), so the over-the-shoulder camera looks through the doorway and half the frame is the door wall and a blurred shelf (`1200_dales_garage_cot_ots.jpg`). The standing and seated shots are good. Fix: move the anchor about 1.5 m along the room toward the lockers (near `X1 - 3.5`, `Z0 + 2.0`) and turn it to the cot, so that the camera has the length of the room behind it.
9. **Dale's side of the counter is open to anyone.** The counter runs from the end wall to 3.2 m short of the shop wall with no return or flap (line 1669; `1200_dales_garage_inside_ots.jpg`). Fix: a short return with a lift-up flap, leaving 1.4 m.
10. **The toilet is a painted door on a sealed 12 square metre box** (lines 1513 to 1519). For the lead: shrink it to about 1.6 m by 2.2 m and give the rest to a tyre store that opens off the shop, or leave it as the stated limit.
11. **Evidence.** `extra_halfdoor_inside.jpg` must be taken again from the walkway, clear of the car. The reading's "Built in" list is numbered 9, 12, 13, 10, 11.

Credit where it is due:
- **Best thing: the line through three rooms, and it survived the rebuild.** From the customers' side of the counter you see past the till, through the parts room, through his open door, to the lamp-lit wall by the cot (`1200_dales_garage_office_stand.jpg`, `1200_dales_garage_office_ots.jpg`). A player can work out where Dale sleeps without being told. Keep it whatever moves.
- **The half-open door does what his file says.** From the seat and from Dale's spot you see the road and a pickup going by (`1200_dales_garage_seat_ots.jpg`); from the street you see the lift and the nose of the car he is working on (`garage_corner.jpg`). Once the band is out of it, this is the shop's best feature.
- **One plan function for both sides.** The pop machine, the counter and the chairs seen through the glass from the street (`1200_dales_garage_front.jpg`) are where the inside has them, and from the tab book the view is the yard across Depot Road with its box cars (`1200_dales_garage_counter_stand.jpg`).
- **The addition reads and now makes structural sense:** beam, piers, pipe column, joists bearing on it, the other slab behind (`extra_shop_front_wall.jpg`).
- **Stan's bench:** one long bench with outlines on the tool board where two tools are gone, and a tube hung low over it (`extra_bench.jpg`).
- Routes: a 3.5 m walkway, 1.8 m openings, a loop through the parts room, all ten anchors reachable.

## Hard checks (stage 1)

| Check | Result |
| --- | --- |
| `reading.md` exists and names the real plan | Yes, for the type. No one named building, no pegs fetched |
| Every window and door matches the exterior in position, size and sill | Yes for all five kinds of opening. The foot band then crosses two of them (defect 1) |
| Fits inside the exterior with real wall thickness | Yes: 0.25 m shell, 21.5 m by 15.5 m inside 22 m by 16 m, deck at 3.85 m |
| Every named anchor present and reachable, routes 0.9 m | Yes: `verify.txt` lines 23, 68 and 169 to 176, RESULT: PASS |
| Camera does not pass through walls or furniture | None seen at an anchor. Pulled in at four of nine (2.33, 1.90, 1.36 and 1.14 m) |
| At least five built-in elements | Yes, in every room that is built |
| At least two time layers | Yes: 1955 front, 1970s addition, later battens and machine, the cot |
| Light sources marked | Yes, including the strip and the half-open door |
| No console errors, simulation tests pass | As reported: 973 of 973, one CDN timeout. Not run by me |
| Repetition (`EVALUATION.md` gate 1) | **Fails on the cars** (defect 2) and on the remaining shelf photograph (defect 5) |

## The extra question

*Jov has rejected work for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?*

The shop, no: it has depth, steel, a crooked car and a hole to the street. The risk is the three identical cars, which is the kind of thing that gets a place sent back on sight, and the flat shelf photograph where it is still used. The office is square and neat, but that is finish, and belongs to stage 2.

## Carry-overs for stage 2 (not scored)

- The office lino reads as new white ceramic. It wants wear at the street door and along the customers' side of the counter.
- The oil spots in the bays are an even scatter of round blobs. They belong under the engines and at the lift pads. The newer slab at the back reads as paving squares.
- Every wall is the same clean painted block. Hand marks at the openings, soot over the unit heater and the wall heater, tyre scuffs under the rails in his room, a heat stain over the hot plate.
- The shop at noon is evenly grey. The strip and the half-open door should be the pale patches, and the back under the dead batten left dark.
- The cot lamp is a glowing cube with a blown-out wall behind it. The hot plate, pan and radio are black boxes. The tab book is a red slab. The tools on the board are plain bars.
- Traces from the file: unopened county envelopes, the tab book in marks only he can read, Stan's name somewhere it was never painted out, Big Stan's keys on the key board, the radio, the rates board (Dale does not read: whose hand lettered it?).
- Night shots with the bay lights off and only the lamp by the cot, and a walk-through.
- Outside this job, but needed before stage 2 is judged: Dale's schedule still resolves to `dales_garage` for sleep, supper and the counter. The named places now exist for it.
