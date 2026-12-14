# Reading: Dale's Auto and Parts (landmark)

Landmark job under `Docs/playbooks/architecture.md`. One building, so no seed sheet. Builders: the front bays in `BuildingBuilder.Build` (interior `garage`), the false front, piers and canopy in `TownWild.GarageDress`. The inside is `BuildingInteriors.GarageRoom`, and the front now follows it.

**Story line.** A block service garage put up around 1955 across from the yard gate on Depot Street, when the county road still brought cars past. The pumps came out in the 80s, all but one dead pump left on its island because pulling it cost more than leaving it. Dale's father kept the bays, and Dale kept the tab book.

## Real buildings (pegs)

1. The small-town service garage type of western Pennsylvania and the National Road (US 40) towns, 1940s and 50s: a painted block or stucco box, a stepped false front carrying the name, an office with plate glass by the door, two or three overhead doors.
2. The rail-yard target look (`visual-refs/05-rail-yard.png`) for colour and weather: grey paint, rust, fog.

Photos to be fetched on the PC into `visual-refs/architecture/garage/` once Jov gives the OK.

## Measurements

- An overhead door is 2.7 to 3.0 m wide and 2.7 to 3.3 m high. A service bay is 3.6 to 4.2 m wide.
- An office front is 3 to 4 m of plate glass on a block knee wall 0.45 to 0.6 m high.
- The false front stands 0.5 to 1.2 m above the roof, with metal coping and raking braces behind it.
- Block piers are 0.3 to 0.4 m wide and 10 to 15 cm proud.

## Depth list (from the main wall face)

- Canopy over the office door: 1.3 m out.
- Piers and coping: 0.13 to 0.16 m out.
- Roll doors: 0.02 m out, framed by a dark head trim.
- Office glass and the high strip glass: set in the wall, as the shop bays are.
- Foot band: 0.04 m.

## The four sides

The front faces Depot Street. The sides and back are plain wall with stains and downpipes (`RearDress`). The back of the false front is bare block with braces, which you can see from the yard road uphill.

## Time layers

The paint band at the foot is darkened by slush and oil, grime splashes up the block above it, run-off streaks hang under the coping and rust bleeds from the canopy rods. The roll doors are the newest thing on it. The one dead pump out front is the loss.

## Budget

About 400 triangles for the dress, on top of the shop shell's. This is well inside a landmark's 6,000.

---

# Base interior reading

**Story line inside.** A two-bay block garage of about 1955 that Stan Kowalczyk took over as Stan's Auto in 1965, with a back addition from the seventies when there was work for it. Dale runs it alone now. The tab book is on the parts counter. Since Lorraine left he has slept on a cot in the old tyre store behind the parts room, which he says is to keep an eye on the stock.

## The real plan it follows

The small-town block service garage of the 1950s:
- the **office** at one end of the front, behind plate glass, with the street door in it and a **parts counter** across it;
- the **shop** the rest of the front, an overhead door to each bay;
- the **parts room** behind the office, reached from behind the counter and from the shop;
- a **toilet** off the shop;
- a **store** in the back corner, which is now Dale's room.

The shop was 9 m deep when built. The back 6.4 m was added in the 1970s: the old back wall came out and a steel beam on block piers and one pipe column stands where it was. The slab behind the beam is a different pour.

The plan is one function (`GaragePlan`) that the front and the room both read, so the roll doors, the blank bay and the office glass are where the inside says they are.

## Rooms and sizes

| Room | Size (inside) | Notes |
| --- | --- | --- |
| Shop | 10.6 m x 15.5 m | Two bays and a walkway. Steel deck on bar joists at 3.85 m |
| Office | 10.75 m x 5.2 m | Tile ceiling at 2.9 m. Counter across it, 1.8 m behind for Dale |
| Parts room | 10.75 m x 6.5 m | Steel shelving round the walls and one run down the middle |
| Dale's room | 7.3 m x 3.6 m | The old tyre store. Cot, locker, hot plate |
| Toilet | 3.3 m x 3.6 m | Behind a door off the shop. Not built inside |

## Doors and windows, matched to the outside

- **Street door**: the building's own, in the fourth bay, opening into the office.
- **Office glass**: the two bays beyond the door, the same glass as outside (`FrontGlass`), sills at 0.7 m.
- **Two overhead doors**: the first and second bays, 3.1 m wide and 3.3 m high, seen from inside with their tracks. The first is shut. The second is half up, as Dale keeps it when he is working: a real opening to chest height, so the shop sees the road and the road sees his legs.
- **High strip of wired glass**: the third bay, between the overhead doors and the office, 2.3 to 2.9 m up. A real opening, glazed, with a steel frame inside.
- **The front is plain block.** The town's shopfront kit (cornice, piers, transom) is off for the garage, so the office glass stops at 2.7 m, under the 2.9 m tile ceiling.
- **No back windows.** The back wall is blank block outside and in, as the architecture reading has it.
- **Inside**: a cased opening from the office to the shop (the door is gone, the hinges are not); one from the shop to the parts room; one from behind the counter to the parts room; Dale's door from the parts room, one leaf of an old pair, open back against his wall; the toilet door off the shop, shut.
- **No back door.** Parts and cars come in at the front.

## How you move through it

In at the street door. The counter is ahead and to one side, with Dale's side toward the parts room. The opening to the shop is beside you in the block wall. In the shop the walkway runs down the office wall from the front to the benches at the back, 4 m wide, with the two bays beside it. The parts room joins the shop and the back of the counter, so there is a loop. Dale's room is the far corner of the parts room, the most private place in the building.

Every opening is 1.8 m wide or more because the town's walking agent is 1 m across.

Anchors:
- `dales_garage`: Dale in the shop, at the wing of the car on the floor;
- `dales_garage_seat`: the pickup bench seat against the office wall, where you sit while he works;
- `dales_garage_bay`: by the lift, looking up at the car on it;
- `dales_garage_bench`: at the benches on the back wall;
- `dales_garage_office`: the customer's side of the counter;
- `dales_garage_counter`: behind the counter, at the tab book;
- `dales_garage_parts`: at the end of the middle run in the parts room, looking down the aisle;
- `dales_garage_cot`: just in at Dale's door, the cot ahead.

The game still sends everyone at the garage to `dales_garage`.

## Built in

1. The block wall between shop and office, with steel-framed openings.
2. The steel beam, block piers and pipe column where the 1955 back wall stood, and the change of slab.
3. Bar joists running front to back over the shop, bearing on the beam, with steel deck over; the tile ceiling over the office side. The old wall's line carries through the parts room as a boxed beam, a pier and a joint in the slab.
4. Overhead door tracks up the jambs and back under the roof, on hanger straps.
5. The compressor and its air line round the walls, with drops and a hose reel.
6. The gas unit heater hung from the roof with its flue; the gas wall heater in the office.
7. The electrical panel and conduit.
8. The two-post lift; a floor drain in each bay.
9. The parts counter; steel shelving, key board and wall phone behind it.
12. Stan's long bench on the back wall with its vice, tool board, sockets and conduit.
13. The empty tyre-rack rails in Dale's room, and the surface-run socket for his hot plate.
10. The slop sink by the toilet door; the parts washer.
11. Steel shelving in the parts room (the middle run built shelf by shelf) and along the office wall in the shop.

## Time layers

- **1955:** the front 9 m, the office, the two bays.
- **1970s:** the back addition, the beam, the lift, the panelled counter.
- **1980s on:** fluorescent battens, the vending machine.
- **The last five years:** the cot in the tyre store; a car across the back that has waited on a part since spring.

## Light

- **Daylight:** the office glass, the high strip in the third bay, and under the half-open second door. The back of the shop and Dale's room have none.
- **Lamps:** five twin-tube battens in the shop (one dead over the back, one with a tube out by the walkway, one hung low over the bench); two in the office (one with a tube out); one in the parts room; a lamp on a crate by the cot.

## Known limits

- The overhead doors do not move. Nobody walks in under the half-open one.
- The toilet is a door only.
