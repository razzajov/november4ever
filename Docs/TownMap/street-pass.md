# The street pass: the game draws the plan's town

## Why

The plan (`Docs/Town/harlan_mills.json`) passed its evaluation with streets that follow the land: Depot Road on the river,
Lowell and the east cross streets four degrees off the grid, Alder's slant, Ridge, Laurel and Orchard on the contours,
Spring Street through the Core, the mainline and the river curving with the valley. The game's layout file
(`Assets/StreamingAssets/Data/town/harlan_mills.json`) still holds the first, straight grid, and the generator can only
draw axis-aligned rectangles: its ground is a grid of rects, its roads are rect zones, its tracks run due north.

Rolling the plan's lots onto that grid failed twice (`evaluations/rollout1-K..N`): lots sat on the real roads, alleys
led nowhere, and the twelve outer blocks had to stay generic, so the new blocks stood beside the old boxes. Every
review since has scored the yards at 4 and the streets, alleys and seams at 3. The yards are not the problem.

## The approach

The ground becomes data, like the lots already are. `Tools/Town/build_lots.py` writes, beside the lots:

- **Street surfaces** from the plan's street polylines: road, kerb and sidewalk polygons with their heights, unioned
  so junctions are one surface, triangulated and cut to 4 m edges so they lie on the terrain without cracks.
- **Kerb faces** along every road edge, broken at kerb cuts (driveways, garages on the street, the bus depot apron).
- **Street wear**: slabs stained, heaved, cracked and patched by the upkeep of the lot they front; weeds in the joints
  by neglected lots; asphalt mends and manholes; lane and crossing paint where the town would have paid for it.
- **Street things**: poles and wires, streetlights, hydrants, sign posts, bins, parked cars, each at a plan position.
- **Area ground** from the plan's area polygons: grass, gravel, cinder, water, woods floor, fields, with heights.
- **Tracks** as polylines (the mainline and sidings curving with the valley), drawn rail by rail along the line.
- **Ground under everything else**: the whole map less the streets and areas, at lot level.

The layout file is written from the plan (`Tools/Town/plan_to_layout.py`): streets as polylines, every place with its
plan centre, door and facing, areas as polygons, edges where the plan ends its streets. Fields the game added to the
layout (styles, walls, signs, interiors, rooms, doors, anchors) are kept.

The generator, given a layout that says `streets_from_lots`, builds its ways from polyline segments in any direction,
places each named building and spot from its plan frame, and draws ground, kerbs, wear and street things from the data
instead of from rect zones. Without that flag it builds the old town as before, so nothing breaks while this lands.

## Fixed points

- `keep_anchors` (diner, library, laundromat, the two flats, player home and spawn, the bench, the bus stop) do not
  move: they are on Mill Street, Court and Garrow, which the plan does not move.
- Every other anchor exists and is reachable. Named places on moved streets move with their street, to the plan's
  position; the plan's walk times are within 15 percent of the old town's (`Docs/Town/walk_times.txt`).
- The simulation runs without graphics and does not read street geometry: SimCli must still pass 422 of 422.

## Order

1. Layout from the plan; generator reads polylines and plan frames; ground, kerbs and street things from data.
   All 21 blocks exported. Build, verify, shots.
2. Tracks, river and areas as polygons: rail yard, mill, salvage, overpass, cemetery, water tower in their plan places.
3. Street wear and kerb cuts; alleys given the plan's jogs and closed ends.
4. Two independent reviews of the whole town. The phone map draws polylines.

## Decisions recorded in the fix round (after reviews A and B)

- **Walk times outside 15 percent, accepted.** Measured from the fryer against dab175d, the last build before the street pass.
  - The cemetery is 21 percent further and the memorial 18 percent. The plan moved the cemetery up the hill behind St. Brigid's: its anchor now stands inside the gate at the top of the cemetery path, 52 m north of the old anchor, which stood on Ridge at the gate. The walk uses the park's south and north gates and Ridge, and no shorter public way exists. No daily schedule goes there.
  - exit_corbin_road is 23 percent further, because the plan puts the county line further east.
  - Dale's garage is 16 to 17 percent nearer, and end_tower_lane 16 percent nearer: the plan's streets are shorter there.
  - All the walks in the plan's own walk_times table, and every trip between named places on a schedule, are within 15 percent.
- **Bus stops.** stop_park, stop_school, stop_pell and stop_depot are back on their old street, side and spot.
- **Back doors (the Lamplight's kitchen door, the library staff door and the others in the plan's back_doors).** These need a second door in a building's wall, and BuildingBuilder is the architecture thread's. They are handed to that thread, which starts when this map merges; the plan's back_doors list is its brief. Until then, the alleys are reached from the street ends and through the yard gates.
- **Alley ends.** Nine alleys have one end fenced, each with a gate the neighbours still use (build_lots.py, ALLEY_CLOSED_ENDS, with the reason for each). Lamplight, Annex, Library Lane and the Cut stay open at both ends, because they are the back routes the schedules use.
- **Hills.** The layout's terrain has rises (Tanner Hill to the south, the far bank's bluff west of the river, the north woods behind Ridge, a gentle farm ridge east) and the branch embankment. These are not faded at the map's edge, so each side ends differently.
