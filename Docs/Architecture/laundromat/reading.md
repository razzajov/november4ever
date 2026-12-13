# Wash-O-Mat: base interior reading

**Story line.** A 1920s brick shop with rooms over it, made into a laundromat in the seventies and not touched much since: the public floor is all machines and waiting, and the only private part is the corridor behind the dryers.

## The real plan it follows

The two-storey "taxpayer" block found on every small-town main street: a ground floor shop about 12 m wide and 10 m deep, rooms above, and the stair to those rooms behind its own street door beside the shop door. When these shops became self-service laundromats (from the late 1950s), the standard fit-out was:

- dryers built into a stud **bulkhead** across the back wall, loaded from the shop and serviced from a **corridor behind** (lint traps, gas and ducts), with the ducts run out through the back wall;
- washers in a row on one wall and an **island** of washers back to back on a low curb, with the supply and drain pipes in a **chase** between them;
- a **folding table**, a row of chairs, a change machine, a soap vending machine, a pay phone;
- a **suspended tile ceiling** under the old plaster, to hide the new wiring and pipes, with fluorescent troffers in it.

That is what is built here.

## Rooms and sizes

| Room | Size (inside) | Ceiling |
| --- | --- | --- |
| Public floor | 8.9 m x 7.0 m | 2.85 m tile ceiling, dropped from the 3.36 m plaster |
| Service corridor behind the dryers | 11.5 m x 1.7 m | 3.36 m, the old plaster, exposed |
| Stair hall to Riley's room (closed for now) | 2.4 m x 8.3 m | the flight stops a riser short of the floor above, where its stairwell will be cut when Riley's room is built |

The walls are the exterior's 0.25 m brick. The bulkhead is 0.8 m deep (the depth of a dryer).

## Doors and windows, matched to the outside

Left and right are as you face the building from Mill Street.


- **Shop door**: the front's double door, 1.5 m left of the middle. You come in facing the aisle that runs straight to the doorway in the bulkhead and, through it, the propped back door.
- **Street door to the room upstairs**: the front's second door, at the right-hand end. It opens into the stair hall, not the shop; the stair hall's stud wall is the right-hand wall of the laundry.
- **Front windows**: the two shop windows of the front bays, sill 0.7 m, head 2.7 m, with deep painted sills and reveals inside. The tile ceiling at 2.85 m clears their heads.
- **Back door**: in the middle of the back wall, propped open with a brick for the dryer heat. The doorway in the bulkhead is on the same line, so the way out is straight.
- **Back window**: one, a real opening, in the corridor 3.1 m right of the door (1 m wide, sill 1.0 m, head 2.2 m). The back wall is built round the same opening outside and in (`BuildingBuilder.BackGlass`, `BackWall`), so you see the yard through it.
- **Dryer vents**: the four vent hoods on the back wall outside, 1.6 to 4.3 m left of the door, are where the header duct in the corridor goes out through the wall (`BuildingBuilder.DryerVents`, used inside and out).

A note on door widths: the bulkhead doorway and the back door are 1.4 m, wider than the playbook's 0.75 to 0.9 m, because the town's walking agent is 1 m across and a narrower opening does not bake as a way through.

## How you move through it

Door, then straight down the aisle between the washer island and the folding counter to the bulkhead doorway, the corridor and the back door. West of the island, a second aisle runs between the island and the wall of washers. Every aisle is 1.3 m or more; the doorway in the bulkhead is 1.4 m, as wide as the back door, because the walking agent is 1 m across and a narrower opening does not bake as a way through. The anchors:

- `laundromat`: at the island, on the side of the walk from the door, watching a machine;
- `laundromat_machines`: in the aisle along the left-hand wall of washers, looking down it to the street;
- `laundromat_table`: at the folding counter (Deb sits on it with a word search);
- `laundromat_chairs`: in front of the chairs on the stair hall's wall, facing out over the room;
- `laundromat_inside`: just inside the door.

## Built in

1. The dryer bulkhead, with a doorway whose door came off (the hinges are still on the jamb).
2. The washer island on its concrete curb, with the supply and drain chase between the rows.
3. The folding table: a laminate top on steel legs, a shelf under it for baskets. The chase between the island's rows stops at the washers' lids, with the supply pipes rising out of it to the ceiling.
4. The boxed stair to the room upstairs, with the under-stair cupboard and the fuse board opening onto the corridor.
5. The suspended tile ceiling and its grid, with troffers.
6. The header duct, each dryer's round duct rising off its back and elbowing into the header, and the four stubs through the back wall.
7. The water heater on its plinth with its flue, the mop sink, a shelf for soap and bleach.
8. Window sills and reveals; skirting; the change machine set into the stud wall; a steam radiator under the window right of the door.

## Light

- **Daylight**: the two front windows, and the corridor's one back window.
- **Troffers**: six in the tile ceiling, two of them dead (one at the back by the vending machine, one at the front by the payphone). Four lit.
- **Mood**: `laundromat` in `daylight.json`: cool white, tired tubes, a low fill so the corners under the dead troffers stay dim and the windows tell noon from night.
- **Corridor**: one bare bulb on a flex, left of the doorway.

## Time layers

1. **1920s**: brick shell, plaster ceiling at 3.36 m, floorboards, the steam radiator, the stair to the rooms above.
2. **1970s conversion**: the dryer bulkhead, the island, the tile ceiling, lino over the boards of the public floor only. The corridor kept its bare boards and unpainted brick.
3. **Since**: a dryer taken out and its hole filled with plywood; a tile missing, showing the dark plaster and a joist; tiles stained under the room upstairs; lino worn through to the boards at the door; a conduit run across the tiles to the sign; the radiator cold since the dryers started heating the place.

## What does not work

One dryer is gone, two tubes are dead, the radiator is cold, and the bulkhead doorway has no door.

## Who uses it

From the locals' files: Riley lives above it. Deb (Tyler's mother) washes her work tunics here and sits on the folding table with a word search; Tyler waits on a load of Cody's school clothes; Rick folds the diner's towels here at half past two; Elena is quiet here on day 4, and Chloe sits with her in full make-up for nobody. All of that happens on the public floor; the corridor is the back way out.

What is built in for them: at Deb's end of the folding table, her word-search book left face down with a pen in it and a pile of her folded work tunics. On the washer wall, one machine with a paper sign taped across its door that nobody has taken down.
