# The Millrace: base interior reading

**Story line.** A workingmen's saloon from about 1910, across from the mill it was named for. Hank has owned it for thirty years and lives over it. Nadia has been behind the bar since May. Dot is on the same stool at four sharp. The bar's future is being decided this fortnight.

The room was built by another job ("Rebuild the bar from a real reference", `Assets/Town/Runtime/MillraceFront.cs`) after photographs: Jack's Bar for the street front, the Broadalbin Hotel bar for the inside. This reading describes that room as built, so that it can be judged as a base interior. Nothing in it was changed for this reading.

## The real plan it follows

The long narrow saloon, doubled. A mill-town bar of this age took two shop units side by side:
- the **bar room**, with the bar down one long wall and the back bar and mirror behind it, booths down the other wall, the door at the street end;
- the **second room** through a wide opening at the street end, first a "ladies' entrance" dining room, later the pool room;
- **toilets and stock** across the back, behind a wall;
- a **stair to the rooms above** in its own strip down one side, with its own steel street door.

The building is 16 m by 12 m, two storeys, on the north side of Mill Street West.

## Rooms and sizes

| Room | Size (inside) | Notes |
| --- | --- | --- |
| Bar room | 9.6 m x 9.1 m | From the far side wall to the middle wall |
| Pool room | 4.2 m x 9.1 m, widening to 5.6 m behind the stair | Through an opening 3.4 m wide at the street end |
| Stair strip | 1.4 m x 6.25 m | Walled off, behind the steel street door. Hank's rooms are a later job |
| Toilets and stock | 15 m x 2.3 m | Behind the back wall. Not built: one painted door leads to them |

The ceiling is pressed tin at 2.95 m, hung lower than the storey, dark with smoke. A boxed beam crosses the bar room half way back.

## Doors and windows, matched to the outside

The front wall's openings come from one list (`BarOpenings`) that both the street front and the room cut from, so they are the same holes:
- **Glass block panel** at the far end of the front, 1.4 m wide, sill at 0.9 m.
- **Two long windows**, either side of the door, sills at about 1.2 m, blacked inside and crowded with beer signs. The room sees their backs.
- **The entry**, 1.9 m wide in the middle of the front, the recessed door.
- **The steel door** at the other end of the front, outside only. It opens to the stair strip.
- **The toilet door** in the back wall of the bar room: painted, shut.
- **No back door and no back windows** in the room. The back 2.3 m of the building is behind a wall.

## How you move through it

In at the middle of the front. The middle wall is on one side of you with its opening to the pool room, and the bar room is ahead and to the other side. The bar runs down the far side wall, 2.85 m out from it, with a short elbow at the street end. You get behind it round either end. Booths stand down the middle wall, facing the bar across the aisle, and one more is under the street window. The jukebox, a game and the toilet door are along the back wall.

Anchors:
- `bar`: behind the bar, at its middle, facing the room (Hank or Nadia);
- `bar_counter`: the customer's side, facing the bar;
- `bar_stool`: at the stools toward the back end;
- `bar_booth`: at the first booth on the middle wall;
- `bar_pool`: beside the pool table.

The game still sends everyone at the Millrace to `bar`.

## Built in

1. The bar: panelled front, a top with an arm rail, a foot rail on posts, an elbow at the street end.
2. The back bar: a cabinet along the wall, shelves against a mirror, a cornice.
3. Waist-high panelling with a rail round every wall.
4. The middle wall, its post and the beam over the opening.
5. The pressed tin ceiling and the boxed beam.
6. Booths fixed to the middle wall and under the windows.
7. The drinks ledge down the pool room side of the middle wall.
8. The cue rack, the trophy shelf, the coat hooks on the stair wall.
9. The stair strip's walls.

## Time layers

- **About 1910:** the two rooms, the tin ceiling, the panelling, the back bar.
- **1950s to 1970s:** the booths, the glass block in place of a window, the front closed in with board, the pool table in what was the dining room.
- **1980s on:** the television on a bracket, the cigarette machine, the arcade games, the neon.
- **Now:** one sheet of the front replaced and never painted; the extinguisher nobody has checked.

## Light

- **Daylight:** almost none. The two long windows are blacked and the glass block is at the far corner.
- **Lamps:** six small shaded lamps hung where there was a joist, three of them over the bar; a long lamp over the pool table; neon beer signs on the back wall and in the pool room; the television.
- The room has its own `bar` mood in `daylight.json`.

## Known limits

- The toilets, the stock room and Hank's stair are not built. They are a wall, a painted door and an empty strip.
- The bar is under 4 m long, short for a room this size.
- The stools, the pool table and the games are placed as props, not as loose furniture.
