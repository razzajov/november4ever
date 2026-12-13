# The Millrace: base interior reading

**Story line.** A workingmen's saloon from about 1910, across from the mill it was named for. Hank has owned it for thirty years and lives over it. Nadia has been behind the bar since May. Dot is on the same stool at four sharp. The bar's future is being decided this fortnight.

The room was built by another job ("Rebuild the bar from a real reference", `Assets/Town/Runtime/MillraceFront.cs`) after photographs: Jack's Bar for the street front, the Broadalbin Hotel bar for the inside. Its first judging as a base interior failed (bar-1, bar-2). Jov chose to fix the layout and keep the look, so the layout below is the second version: the same materials, front, lamps and fittings, moved.

## The real plan it follows

A double-fronted saloon: two shop units side by side, with a wall between them. Each room is deeper than a single long saloon is wide, so the bar room is broad, not narrow:
- the **bar room**, with the bar down one long wall and the back bar and mirror behind it, booths down the other wall, the door at the street end;
- the **second room** through a wide opening at the street end, first a "ladies' entrance" dining room, later the pool room;
- **toilets and stock** across the back, behind a wall;
- a **stair to the rooms above** in its own strip down one side, with its own steel street door.

The building is 16 m by 12 m, two storeys, on the north side of Mill Street West.

## Rooms and sizes

| Room | Size (inside) | Notes |
| --- | --- | --- |
| Bar room | 9.0 m x 9.2 m | From the far side wall to the middle wall |
| Pool room | 4.9 m x 9.2 m, widening to 6.3 m behind the stair | Through an opening 3.4 m wide at the street end |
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
- **The stock room door**, marked PRIVATE, in the back wall at the end of the working side of the bar: painted, shut. Hank's ledger, the deliveries and the cellar stair are behind it.
- **No back door and no back windows** in the room. The back 2.3 m of the building is behind a wall.

## How you move through it

In at the middle of the front, and you are turned to the bar. The middle wall is beside you with its opening to the pool room. The bar runs 5.6 m down the far side wall with a short elbow at the street end, and you get behind it round that end; the back end is shut by a lift-up flap and a gate. It stands 1.7 m off the back bar, not the 1 m of a real one, because the town's walking agent is 1 m across. Two booths stand on the middle wall and one under the street window, with two loose tables on the floor between the booths and the stools. The jukebox, a game and the toilet door are along the back wall. In the pool room the table runs front to back under its lamp, with 1.7 m either side.

Anchors:
- `bar`: behind the bar, facing the room (Hank or Nadia), with the taps to one side of the line to `bar_counter`;
- `bar_counter`: the customer's side, standing at the bar in the gap where a stool was pulled away;
- `bar_stool`: Dot's stool, the second from the back, and `bar_stool_next` beside it;
- `bar_till`: Hank's stool, the last one, by the till;
- `bar_booth` and `bar_booth_across`: the two benches of the first booth on the middle wall. That booth is loose furniture, not part of the walking mesh, so its seats can be reached;
- `bar_pool`: at the street end of the pool table;
- `bar_inside`: just in from the door, turned to the bar.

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
10. The gas heater on the back wall with its flue up through the tin.
11. Boxed frames round the toilet door and the stock room door.
12. The lift-up flap and gate at the back end of the bar.

## Time layers

- **About 1910:** the two rooms, the tin ceiling, the panelling, the back bar.
- **1950s to 1970s:** the booths, the glass block in place of a window, the front closed in with board, the pool table in what was the dining room.
- **1980s on:** the television on a bracket, the cigarette machine, the arcade games, the neon.
- **Now:** one sheet of the front replaced and never painted; the extinguisher nobody has checked.

## Light

- **Daylight:** almost none. The two long windows are blacked. The glass block at the far corner lets in a little, and has its own light fitting.
- **Lamps:** six small shaded lamps hung where there was a joist, three of them over the bar; a long lamp over the pool table; neon beer signs on the back wall and in the pool room; the television.
- The room has its own `bar` mood in `daylight.json`.

## Known limits

- The toilets, the stock room and Hank's stair are not built. They are a wall, two painted doors and an empty strip.
- The working side of the bar is wider than life, for the walking agent.
- The roof's chimney stack has no breast under it in the pool room: it would stand in the pool table. That belongs with the street front.
- The cigarette machine stands in front of part of the glass block.
- The stools, the pool table and the games are placed as props, not as loose furniture.
