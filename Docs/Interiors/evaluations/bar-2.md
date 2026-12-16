# The Millrace: base interior evaluation 2 (stage 1)

Evaluator: independent, working tree as found (not a git checkout, so no commit to name). Evidence: the 19 shots at 12:00 in `Docs/Interiors/bar/` and `interiors.txt`, read before anything else. Then the playbook (stage 1), `EVALUATION.md`, `README.md`, `Docs/Architecture/bar/reading.md`, `Bar`, `BarOpenings`, `MillraceFront`, `BarBooth` and `BarTable` in `MillraceFront.cs`, `Room`, `Shell` and `ShopWindows` in `BuildingInteriors.cs` and `BuildingBuilder.cs`, `StandSpot` in `GameRoot.cs`, the bar lines in `Docs/Interiors/base/verify.txt`, the two reference photographs in `Docs/LookPass/refs/`, and the files for hank, nadia and dot.

Not done: I took no shots of my own and ran nothing (no Unity here), so "no console errors" and "simulation tests pass" are unchecked. Measurements below are worked out from the code, in the room's own coordinates (x across the front, z back from the street).

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Two rooms joined by a wide opening on a post, a walled stair strip, a back strip held for toilets and stock: a real two-unit saloon. But the bar room is a 9.65 m by 9.2 m square, not the long narrow room the reading names, with about 4.2 m of empty floor down its middle |
| One building | 4 | Street front and room cut their openings from one list, the recessed entry really intrudes into the room as a glass-block box, and the steel door lands in the stair strip. Both long windows show the same picture from inside though they differ outside, and nothing can be seen through any opening either way |
| Built in | **3** | Plenty of fittings (panelling and rail, post and header, tin ceiling, beam, foot rail, ledge), but the one that matters is wrong: a 3.8 m bar standing 2.85 m off the wall with a 2.35 m back bar, and the toilet door is a picture |
| Specific (stage 1 level) | 4 | A mill-town dive, not any bar: the mill photograph, the league shelf, a stool at the till for Hank, the jukebox for Dot, the window booth. Hank's back room, his cellar stairs and Nadia's bins have no place |
| Light (sources only) | **3** | Six lamps, the pool lamp, neon and the television are marked. The pool lamp hangs crosswise to its table, two bar lamps hang 0.4 m apart, and four daylight fixtures sit in solid wall |
| Works in play | **3** | Every anchor is reachable and routes are wide. But the arrival camera is pulled in to 0.57 m, every local at the Millrace is sent to one spot behind the bar, and the pool table is 0.2 m from the stair wall |
| Serves the game | **3** | The room has places for Dot, Hank, Brooke and Dale, but the game uses none of them, so in play it sets a mood and no more |
| **Average** | **3.43** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | Works in play is 3, and the average is under 4 |
| **Result** | **FAIL** | |

Lived in is not scored because it is a stage 2 criterion. Surface finish, small dressing and lighting mood are also left to stage 2 and listed as carry-overs at the end.

## What it reads as having been built as

My note, written from the shots alone, before any docs or code:

*"A two-storey brick walk-up with its ground floor closed in behind painted board: THE MILLRACE. Centre door set back under a shingled awning, a long round-ended window full of beer signs either side, a grey steel door at the far left, a pale panel at the far right, a fire escape. Inside, one large dark room with a pressed-tin ceiling and waist-high panelling. From the door you look straight down an empty floor to the back wall: a door with a sign over it, an arcade game, a jukebox, a COLD BEER neon. The bar is off to the right, cut by the edge of the frame; a row of high-backed booths is on the left against a wall, and past a post on the far left there is a second room with a pool table, a cue rack and a dartboard. The bar is an island: floor at both ends, a long way out from a wall that has one small bottle shelf in the middle of it. The pool room's far wall has a step in it."*

*"What looks wrong: the middle of the main room is empty. The bar is short and floats. The wall behind it is mostly bare. Two stools are standing in each other. Two lamps over the bar are almost touching. The lamp over the pool table runs across the table, not along it. The pool camera sits on the end of the table. The seated shots at the bar look at the underside of the bar top. I cannot see where the toilets are or how you would get out the back."*

That matches the reading on the main points: a saloon of about 1910, a bar room and a second room that became the pool room, a stair strip to the rooms above behind the steel door (the step in the pool room wall), and toilets and stock behind the back wall. The two rooms, the opening and the stair strip read from the shots without help, which is to the plan's credit.

Where the shots and the reading part company:
- The reading calls it "the long narrow saloon, doubled", with "the bar down one long wall". The bar room as built is 9.65 m wide and 9.2 m deep. It is not long and not narrow, and the bar is not on a wall.
- The reading says "a cabinet along the wall" for the back bar. It is 2.35 m of a 9.2 m wall.
- The code comment says three booths down the middle wall. Two are built (the loop stops at the back wall); a third is under the street window.
- The code comment says the pool table's "long side runs front to back". It runs across the room.

Beside the reference (`bar_broadalbin_hotel.jpg`): the tin ceiling, the dropped beam, the blue neon on a pale wall, the pictures over the tables and the colour of the light all come from that photograph and are close. The bar does not. In the photograph the bar runs most of the room's length, the working aisle is about a metre, and the back bar fills the wall behind it. The street front beside `bar_jacks_south_side.jpg` is very close.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes for the shell, not yet for the bar.**

With the booths, stools, tables, pool table, games and jukebox gone, this is left:
- two rooms, 9.65 m and 4.25 m wide, joined at the street end by a 3.4 m opening hung on a post under a header;
- the pool room widening to 5.75 m behind a stair strip 1.4 m by 6.25 m, which is why its side wall steps;
- a back wall 2.3 m short of the back of the building;
- the entry coming into the room as a box with glass-block cheeks, 0.85 m deep;
- a glass-block panel in the front corner and two high windows seen from behind;
- panelling to 1.15 m with a rail on every wall, a pressed-tin ceiling at 2.95 m, one boxed beam;
- the bar with its foot rail and arm rail, the back bar, the drinks ledge.

You would know it was a bar and that the second room was added to it or taken into it. That is more than a box.

What does not survive the test:
- **The bar itself.** Empty, the bar room is a square with a 3.8 m counter standing 2.85 m out from the side wall, a working aisle 1.8 to 2.0 m wide behind it, and a 2.35 m shelf unit on a 9.2 m wall. No builder set a saloon bar out that way. It reads as a counter put into a hall. The reading admits it is "short for a room this size".
- **The back wall.** One flat picture of a door. Nothing in the room says how stock or kegs reach the bar, and there is no door for staff.
- **The openings from inside.** The windows are a picture 3.5 cm behind a 4 cm skin, with no reveal, frame or sill, in a wall that is 25 cm thick outside.
- **Heat.** A November bar with no radiator, stove, flue or pipe anywhere.

## Checks from the code

Openings, front wall, street side and room side (both from `BarOpenings`, building 16 m wide, door at the middle):

| Opening | Across the front | Sill to head | Outside | Inside |
| --- | --- | --- | --- | --- |
| Glass block | 0.5 to 1.9 m from the bar-room end | 0.9 to 2.5 m | Block panel | Same hole, block seen, cigarette machine half across it |
| Long window (bar room) | 2.85 to 5.65 m | 1.18 to 2.46 m | `win_bar_2`, three signs | Same hole, `win_bar_in` |
| Entry | 7.05 to 8.95 m | 0 to 2.5 m | Door set back 0.85 m | Same recess, seen as a box |
| Long window (pool room) | 10.25 to 13.1 m | 1.22 to 2.5 m | `win_bar_1`, four signs | Same hole, `win_bar_in` |
| Steel door | 14.55 to 15.5 m | 0 to 2.1 m | Steel door | Not in the room: inside the stair strip (14.35 to 15.75 m) |

Position, size and sill agree for every opening. The room sits inside 0.25 m walls on all sides. No back door and no back windows, inside or out.

Anchors (all six "reachable" in `verify.txt`) and the clear width on the way to each:

| Anchor | Where | Tightest point on the route | Camera |
| --- | --- | --- | --- |
| `bar_inside` | 0.45 m inside the inner face of the entry recess | None | Pulled in to 0.57 m by the door leaf |
| `bar` | Behind the bar, 0.77 m off its back | 1.4 m between the elbow and the window booth; 1.8 m behind the bar | Pulled in to 1.71 m |
| `bar_counter` | 1.1 m off the bar top, between two stools | Open floor | Clear |
| `bar_stool` | 0.6 m out from the stools, standing | Open floor | Clear |
| `bar_booth` | 0.57 m off the open end of the first booth | Open floor | Clear |
| `bar_pool` | 0.2 m off the end of the pool table | 1.1 m between the drinks ledge and the table end | Pulled in to 1.22 m |

No route is under 0.9 m. Built-in elements: more than five. Time layers: three, visible (the pool room, the glass block and booths, the television and games).

## Defects, ranked

1. **Everyone at the Millrace stands on one spot behind the bar.** `StandSpot` sends a local due at place `bar` to the anchor `bar`, which is the bartender's place behind the counter. `bar_counter`, `bar_stool`, `bar_booth` and `bar_pool` are named by nothing in the data. So Dot (forty years on one stool), Hank ("on his stool by the till"), Brooke ("the corner of the bar"), Dale ("the end of the bar") and Nadia all arrive at the same point on the staff side. The reading says so in one line ("The game still sends everyone at the Millrace to `bar`"). The room cannot be said to work in play until customers stand or sit on the customers' side. Change: give each regular a spot from their file, and leave `bar` for whoever is tending.
2. **The arrival camera is in the door.** `bar_inside` is set 1.3 m in from the front wall by the general rule, but this entry is recessed 0.85 m, so the anchor is 0.45 m from the door and the camera is pulled in to 0.57 m (`interiors.txt`). It is the shot every visit starts with. Change: move the anchor about 1.5 m further into the room. Shots: `1200_bar_inside_ots.jpg`.
3. **The first view from the door is not the bar.** Straight ahead is the toilet door, the arcade game and the jukebox across 8 m of empty floor. The bar and whoever is behind it are at the right edge of the frame, cut off; the nearest thing is the blank back of a booth. Shots: `1200_bar_inside_stand.jpg`, `1200_bar_inside_seat.jpg`. Change with defect 4.
4. **The bar is the wrong size and in the wrong place.** 3.8 m long in a 9.2 m room, 2.85 m off the wall, with a 2 m working aisle and a 2.35 m back bar; beside it, bare wall. Between the stools and the booths there is 4.2 m of floor with nothing on it. Shots: `1200_bar_counter_ots.jpg`, `1200_bar_stool_ots.jpg`, `1200_bar_ots.jpg`, `1200_bar_inside_stand.jpg`. Change: run the bar most of the length of the side wall with a working aisle of about 1 m and the back bar the length of it, as in `bar_broadalbin_hotel.jpg`; then either narrow the bar room or put tables in the middle of it.
5. **The pool table is jammed against the stair wall, and its lamp is hung across it.** The table lies across the room (its long side toward the stair), so its far end is about 0.2 m from the stair strip wall and nobody can stand or shoot there. A table and chair stand 0.47 m off its street side. The lamp over it is built front to back, at right angles to the table. The code comment says the table runs front to back; turned that way both faults go. Shots: `1200_bar_pool_stand.jpg`, `1200_bar_pool_ots.jpg`.
6. **The pool anchor is against the table.** It is 0.2 m from the table's end with the drinks ledge 0.9 m behind, so the camera is pulled to 1.22 m and the standing shot looks down the felt from on top of it. Shots: `1200_bar_pool_stand.jpg`, `1200_bar_pool_seat.jpg`. Change: stand it at the long side, a cue's length off.
7. **Two stools stand in each other.** The second and third stools are 0.45 m apart centre to centre, with legs crossing. The "one right out in the aisle" the comment promises is a fifth stool that is never made. Shot: `1200_bar_counter_ots.jpg`.
8. **Two lamps over the bar hang 0.4 m apart,** the third 1.9 m away. It reads as a doubled fitting, not as "where there was a joist". Shots: `1200_bar_ots.jpg`, `1200_bar_stool_ots.jpg`.
9. **Four daylight fixtures in solid wall.** (From code.) The Millrace draws its own front, so `ShopWindows` finds no bays and falls back to a "window" fixture every 4 m along the front: at about 2.2, 6.1, 9.9 and 13.8 m across the front. None is at a window; the third is in the plane of the middle wall. The real windows are blacked, and the glass block, the one opening that would pass daylight, gets none. Change: mark the glass block and the door lite as the daylight, and drop the four.
10. **The toilets, stock room and stair are a picture, a wall and an empty strip.** The door is a flat `door_flat` picture 3 cm proud of the wall, with no reveal and no leaf. Hank's file puts him "in the back room of the Millrace with the ledger and the deliveries" every morning and gives him steep cellar stairs; Nadia reads a letter "on her break by the bins". None of those has a place, and there is no back door. For a base this can stand as a known limit, but the staff side needs at least a real door to the back from behind or beside the bar.
11. **Inside, both long windows are the same picture.** Outside, one has four signs and the other three. Inside, both show `win_bar_in` with four sign backs. Shots: `1200_bar_front.jpg` against `1200_bar_booth_ots.jpg` and `1200_bar_ots.jpg`.
12. **The seated shots at the bar are not a stool's view.** `bar_counter_seat` and `bar_stool_seat` are taken at chair height and look at the bar's front panel with the top at eye level. The stools are fixed props, and no anchor is on one. So whether a seated conversation across the bar frames a face has not been shown. Shots: `1200_bar_counter_seat.jpg`, `1200_bar_stool_seat.jpg`, `1200_bar_seat.jpg`.
13. **The beam spans 9.65 m with no post,** and stops at the middle wall. Small, but it is the one piece of structure in the bar room.

Credit where it is due:
- One list of openings feeds both the street front and the room. That is the right way to keep them one building, and they agree to the centimetre.
- The recessed entry is honest: the set-back outside is the glass-block box inside (`1200_bar_stand.jpg`, `1200_bar_ots.jpg`).
- The stair strip explains the steel street door and gives the pool room an alcove where the empties and the cue rack go (`1200_bar_pool_ots.jpg`).
- The street front against its reference is the best thing here.

## What would lift it to a pass

- Put customers on the customers' side: wire the regulars to the stool, counter, booth and pool anchors, and keep `bar` for the bartender.
- Move `bar_inside` clear of the recess so the arrival camera is not pulled in.
- Rebuild the bar as the reference has it: long, on the wall, a 1 m working aisle, a back bar its full length. Then deal with the empty middle of the room, and make the bar what you see from the door.
- Turn the pool table front to back under its lamp, and move its anchor to the long side.
- Fix the two crossed stools and the doubled lamp, and move the daylight fixtures to the real openings.

## Carry-overs for stage 2 (not scored)

- The glow cards round each lamp read as flat discs from the side (`1200_bar_ots.jpg`, `1200_bar_stand.jpg`).
- The seated shots at the bar are very dark (`1200_bar_counter_seat.jpg`, `1200_bar_stool_seat.jpg`).
- The till, the taps and the bottles on the bar top are blocks and cones; the black box by the taps reads as a hole (`1200_bar_stand.jpg`).
- The back wall of the bar room is paler than every other wall, with no cause shown.
- The panelling and plaster carry almost no wear at hand and shoulder height.
