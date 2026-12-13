# The Millrace (bar): base interior evaluation 4 (stage 1, second version of the layout)

Evaluator: independent. I did not build it and did not judge the first version. Working tree as found (not a git checkout, so no commit to name). Evidence, in the order used: the 19 shots at 12:00 in `Docs/Interiors/bar/` and `interiors.txt`, looked at before anything else. Then the playbook (stage 1), `EVALUATION.md`, `README.md`, `Docs/Architecture/bar/reading.md`, `BarOpenings`, `MillraceFront`, `Bar(Room r)`, `BarBooth` and `BarTable` in `Assets/Town/Runtime/MillraceFront.cs`, `Room` and `Shell` in `BuildingInteriors.cs`, the room set-up in `BuildingBuilder.cs`, `HomeFurniture` in `TownGenerator.cs` (what "loose" means), the prop sizes in `PropBuilder.cs`, the bar's lot in `harlan_mills.json`, the bar lines in `Docs/Interiors/base/verify.txt`, the files for hank and dot, and last the first-round evaluations `bar-1.md` and `bar-2.md`. I did not read `bar-3.md`.

Limits, stated plainly:
- I took no shots of my own and ran nothing (no Unity or dotnet here). "No console errors; simulation tests pass" is **not checked**. Nobody has shown a walk through the room, a set after dark, or a view back at the door.
- Six of the 19 shots (the three `bar_booth` and three `bar_pool`) are stamped 21:53; the other thirteen and `interiors.txt` are 22:03. I found nothing in those six that disagrees with the code as it stands, but they are from an earlier run.
- `verify.txt` gives reachability only. Widths below are worked out by me from the code, in the room's own coordinates: x across the front (the bar-side wall at -7.75, the far wall at +7.75, the door at 0), z back from the street (front wall at -0.25, the room's back wall at -9.45).
- As instructed: materials, the street front and the lamps were kept on purpose and are not marked down, and the game sending everyone to `bar` is not this job's.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Now a believable double-fronted saloon: a 5.6 m bar and a 5.25 m back bar down the side wall, booths on the middle wall, a second room through a wide opening on a post, a stair strip, a held-back service strip. The back of house is still two pictures of doors, and the "wall between two units" is 0.1 m thick |
| One building | 4 | Street front and room cut from one list and agree; the recessed entry is the glass-block box you walk round inside; the painted lettering is now under the right windows. No reveals, both long windows are one picture from inside, and the roof chimney still comes down on open floor |
| Built in | 4 | Bar with rails, full back bar with cornice, panelling and rail on every wall, post and header, tin ceiling and boxed beam, entry box, fixed booths, drinks ledge. Still no heat of any kind, no frame depth anywhere, and a 9 m beam with no post |
| Specific (stage 1 level) | 4 | A mill-town workingmen's bar with an owner: the Harlan Paper photograph, the league shelf, "NO TABS - HANK", the PRIVATE door at his end. An OPEN neon faces the pool table, not the street |
| Light (sources only) | 4 | Three bar lamps now properly spaced, the pool lamp runs with its table, neon, television and glass block all read. Nothing is dead, every fitting is the same, and the glass block is not marked as daylight |
| Works in play | 4 | Every first-round blocker is gone: five of six cameras clear, the door view is the bar, the bartender and customer face each other with nothing between, the pool table has room. But the stool "out in the aisle" stands 0.37 m from `bar_counter`, and none of this has been walked |
| Serves the game | **3** | It sets the mood and now has the bones. It still does not give the two people this bar is about their places: no anchor on Dot's stool or on the one beside it, no stool or anchor for Hank by the till, no heater. This was on the first round's must-change list and was not done |
| **Average** | **3.86** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | The three gated criteria are 4 and nothing is below 3, but the average is under 4 |
| **Result** | **FAIL** (narrowly; the list to pass is short) | |

Lived in is not scored because it is a stage 2 criterion. Surface finish, small dressing and lighting mood are listed at the end as carry-overs and lowered no score.

## What it reads as having been built as

My note, written from the shots alone before reading any document:

*"A two-storey brick walk-up, ground floor closed in with pale painted board over a green base: THE MILLRACE. Left to right from the street: a grey steel door with a notice on it, a long blacked window full of beer signs with 'POOL - DARTS' lettered under it, a green door set back between white glass-block cheeks under a small shingled awning, an unpainted sheet of board, a second long window with 'COLD BEER TO GO' under it, then the end of the building hidden by a van. Fire escape above. Inside it is a dark dive bar in two rooms under one pressed-tin ceiling. The big room has a long bar down the end wall with a full wall of bottles behind it, six red stools, a cigarette machine and a glass-block window in the front corner, and a brown door and a television at the back end. Opposite the bar a wall with framed pictures carries two high-backed booths; a third booth is under the street window. Two loose tables stand in the middle. On the back wall: a jukebox, an arcade game, a COLD BEER neon, and a door with a sign over it in the corner. The door from the street comes in as a box of glass block. Past a timber post there is a second, narrower room with a pool table under a long lamp, a drinks ledge, a second arcade game, a dartboard, a price board and a blue OPEN neon.*

*What looks wrong: I count two inside doors and cannot tell where either goes; there is no back way out. From behind the bar a black block sits on the counter at the right. The OPEN sign is on an inside wall facing the pool table. A stool stands right under the camera at the counter. The seated shots at the bar look at the bar's front panel. The front windows are flat black pictures with no depth. The pool table's legs look torn. The bar is open at both ends. Nothing in the room would keep it warm."*

Against the reading: bar room, second room that became the pool room, toilets and stock behind the back wall, stair strip behind the steel door, all there, and I read the first two unprompted. The reading no longer claims a "long narrow saloon"; it says a double-fronted one whose bar room is broad, and that is what is built. The two doors I could not place are the toilets (back wall, in the pocket behind the second booth) and PRIVATE (back wall, at the working end of the bar). Both answers are reasonable once you know; a sign you can read on each would settle it in the shots.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes. This time the bar survives the test, and the room would still be a saloon with a second room taken into it. What it would not be is a room with a back of house, or a room anyone heated.**

With the stools, loose tables, pool table, games, jukebox and cigarette machine gone, this is left:
- the bar, 5.6 m with a stub elbow, panelled front, arm rail and foot rail, 1.65 m off a back bar that runs 5.25 m of the wall under a cornice;
- booths fixed to the middle wall (two) and under both street windows;
- the middle wall, the post and the header over a 3.4 m opening;
- the stair strip, which notches the pool room and leaves an alcove behind it;
- the entry standing 0.85 m into the room as a glass-block box;
- panelling and rail to 1.15 m on every wall, the tin ceiling at 2.95 m, the boxed beam half way back;
- the glass-block panel, the two blacked windows, the drinks ledge, the cue rack, the trophy shelf.

What the test still exposes:
- **The back wall.** Two flat `door_flat` pictures in a 2.5 cm trim, 3 cm proud of the plaster. No recess, no leaf, no threshold. One toilet door for the house.
- **Heat.** A bar in permanent November with no radiator, stove, flue or pipe. Hank's file: "the heater ticking".
- **Depth at the openings.** The long windows are a picture 0.5 cm off the inside face of a 25 cm wall: no reveal, sill or frame. The middle wall, said to be the wall between two shop units under a second storey, is 10 cm.
- **The beam.** It spans 9.05 m from the side wall to the middle wall with no post under it.
- **The bar is open at both ends.** There is 0.95 m between its back end and the back wall, so a customer can walk round to the PRIVATE door. The code comments disagree with each other ("round either end", "the dead end of the working side") and with the reading ("round that end").

## Checks from the code

Openings in the front wall. Both sides come from `BarOpenings` (building 16 m, door at the middle):

| Opening | x | Sill to head | Outside | Inside |
| --- | --- | --- | --- | --- |
| Glass block | -7.5 to -6.1 | 0.9 to 2.5 | Block panel | Same hole; cigarette machine half across it |
| Long window, bar room | -5.15 to -2.35 | 1.18 to 2.46 | `win_bar_2`, "COLD BEER TO GO" below | Same hole, `win_bar_in` |
| Entry | -0.95 to 0.95 | 0 to 2.5 | Door set back 0.85 m | Same recess, seen as a box |
| Long window, pool room | 2.25 to 5.1 | 1.22 to 2.5 | `win_bar_1`, "POOL - DARTS" below | Same hole, `win_bar_in` |
| Steel door | 6.55 to 7.5 | 0 to 2.1 | Steel door | Not in the room: inside the stair strip (6.35 to 7.75) |

Position, size and sill agree for every opening. The room sits inside 0.25 m walls. No back door or back windows inside; `interiors.txt` reports none outside.

Anchors (all six, and `bar_door`, "reachable" in `verify.txt`):

| Anchor | Where (x, z) | Tightest point on the way | Camera (`interiors.txt`) | Note |
| --- | --- | --- | --- | --- |
| `bar_inside` | 0, -3.55, turned to the bar | Open | Clear | 0.55 m from the end of the first middle-wall booth |
| `bar` | -6.3, -4.25 | 1.4 m between the elbow and the cigarette machine; 1.47 m past the sink | Pulled in to 1.35 m | Expected in a 1.65 m aisle |
| `bar_counter` | -3.75, -4.25 | Open | Clear | **A loose stool at (-3.81, -4.62), 0.37 m away** |
| `bar_stool` | -4.0, -7.1 | 1.5 m between stools and the back table | Clear | Standing 0.49 m behind a stool, not on one |
| `bar_booth` | -0.6, -4.85 | 1.6 m between booth ends and table chairs | Clear | In the aisle at the open end, facing the wall |
| `bar_pool` | 3.63, -3.5 | 2.4 m through the opening | Clear | 0.95 m off the street end of the table |

No fixed thing leaves a route under 0.9 m. The narrowest I found: 0.92 m between the back end of the bar top and the back wall panelling (staff only), about 1.0 m between the back table's chair and the jukebox, 1.06 m between the ledge stool and the pool table.

Hard checks:

| Check | Result |
| --- | --- |
| `reading.md` exists and names the plan it follows | Pass |
| Every window and door matches the exterior | Pass |
| The room fits inside the exterior with real wall thickness | Pass for the shell; the wall thickness is not shown at any opening inside |
| Every named anchor present and reachable; routes at least 0.9 m | Pass, with the stool at `bar_counter` and the loose booth noted below |
| Camera does not pass through walls or furniture | Pass at the anchors (one pulled in, none through). On a walk: not shown |
| At least five built-in elements | Pass (nine or more) |
| At least two time layers | Pass (three read in the shots) |
| Light sources marked and agreed | Lamps and pool lamp marked; glass block not marked; agreement with the lighting work not shown |
| No console errors; simulation tests pass | **Not checked** |

## First-round defects, one by one

From `bar-1.md`:

| # | Defect | Now |
| --- | --- | --- |
| 1 | Tap tower between bartender and customer | **Fixed.** Taps at z -5.75 and -7.65, the two anchors at -4.25, the register at -3.45. `1200_bar_stand.jpg` and `1200_bar_counter_stand.jpg` show a clear line |
| 2 | First view from the door is not the bar | **Fixed** for the arrival anchor (`1200_bar_inside_stand.jpg`). Walking straight in, the bar is still 45 degrees to one side |
| 3 | Arrival camera jammed; pool camera pulled in | **Fixed.** `bar` is tighter than before (1.35 m), which a normal aisle costs |
| 4 | Not the plan the reading names; short floating bar, 5 m bare floor | **Fixed.** Bar on the wall, long, with a full back bar; two tables on the floor; the reading now describes what is built |
| 5 | Back of house is a painted door | **Partly.** Now two painted doors, one of them a staff door at the bar end. Still pictures |
| 6 | Nobody sits where the files say | **Not fixed.** Stool anchor still behind the stools, booth anchor still in the aisle, still no stool or anchor for Hank by the till |
| 7 | Pool table cannot be used | **Fixed.** Front to back, 1.4 m and 1.66 m either side |
| 8 | Two lamps 0.4 m apart | **Fixed** (1.8 m and 2.5 m apart, clear of the beam). No back-bar light, nothing dead: not done |
| 9 | Chimney with nothing under it | **Not fixed.** The stack (x 4.6 to 5.3, z -4.7 to -4.0) is over open floor at the street end of the pool table |
| 10 | Lettering under the wrong window | **Fixed** by the new layout |
| 11 | Overlapping stools; missing booth | **Fixed** |
| 12 | No frames or reveals; 0.1 m middle wall | **Not fixed** |
| 13 | Street door 1.4 m wide | Shared constant, unchanged, not this job's |

From `bar-2.md`, where different: everyone sent to `bar` (outside this job); daylight fixtures in solid wall (**fixed**, the bar no longer calls `ShopWindows`, but the glass block got no fixture in exchange); pool lamp across the table (**fixed**); pool anchor on the table (**fixed**); both windows one picture inside (**not fixed**, kept look); seated shots at the bar look at the bar front (**not fixed**, follows from defect 6); beam with no post (**not fixed**).

## Defects, ranked

1. **The regulars still have no seats, and Hank has no place.** `Bar(Room r)`, the three `r.Anchor` lines for `_stool`, `_booth` and `_counter`. `bar_stool` (-4.0, -7.1) is 0.49 m out from the second stool from the back, standing. There is one stool anchor, and Dot's fortnight turns on "if the player is on the next stool". `bar_booth` stands at the open end of the booth looking at a picture (`1200_bar_booth_stand.jpg`). Hank is "on his stool by the till" in four lines of his file; the till is at the street end of the bar and nothing marks a place by it. `1200_bar_stool_seat.jpg` and `1200_bar_counter_seat.jpg` show what a seated talk looks like today: the bar's front panel. Fix: put `bar_stool` on a stool top (x about -4.45) and add `bar_stool_b` on the stool beside it; add `bar_till` on the last stool at the street end, 0.3 m from the register (or a stool on the working side there, as his file can be read either way); put `bar_booth` on a bench with `bar_booth_b` across the table. Re-shoot the seat views from those.
2. **A stool stands on the customer's spot.** The fifth stool (`nudge[4] = 0.62`, the one "right out in the aisle") lands at (-3.81, -4.62). `bar_counter` is at (-3.75, -4.25), 0.37 m away, and the walking agent is 0.5 m in radius. It is the place the main conversation in the room is meant to happen. Loose props are left out of the NavMesh bake, so "reachable" in `verify.txt` does not see it. `1200_bar_counter_ots.jpg` shows the stool; it is the nearest one to the camera. Fix: give the big nudge to the third stool (z about -6.3), or move both bar anchors 0.8 m toward the street.
3. **A fixed booth is declared loose so that the room passes reachability.** The first booth on the middle wall (x -0.03 to 1.22, z -6.0 to -4.1) is built inside `r.Loose(...)` with the comment "the lamp inside the door and this booth closed the way into the bar room". A booth with 1.47 m backs fixed to a wall is not loose furniture. Out of the bake, the NavMesh runs through it and locals only avoid it by a non-carving obstacle. It also stands 0.55 m in front of `bar_inside`. Fix: move the first booth 0.6 m toward the back (there is 1.43 m spare before the toilet pocket; the pocket still keeps 0.83 m plus the open side) or move `bar_inside` 0.5 m toward the bar, then bake the booth like the other three. If the lamp inside the door really blocks the bake, that is a fault in the lamp's collider, to be fixed there.
4. **The dartboard cannot be thrown at.** The board is on the back wall of the alcove behind the stair, at x 6.65. The throwing line, 2.37 m out, is at z -7.08. The crate (x 6.55 to 6.85, z -7.12 to -6.7) and the two kegs (7.1, -6.95 and 7.0, -7.42) stand on it, and the cue rack is on the side wall of the same 1.5 m alcove. The price board in the same room says "THURS DARTS". `1200_bar_pool_stand.jpg`, left edge. Fix: move the empties to the PRIVATE door end of the bar room or against the stair wall's street half, or hang the board on the back wall at about x 5.2 where the lane runs down the clear side of the pool table.
5. **The back of house is still two pictures.** PRIVATE (x -7.07 to -6.03) and the toilet door (x 0.03 to 1.07), both on the back wall at z -9.45. Fix: set each in a recess 0.15 m or more deep with a real frame and a `HangDoor` leaf; make the toilets two doors or one door to a lobby; put a readable sign on each. They need not open.
6. **The bar is open at its back end.** 0.95 m between the bar and the back wall, leading the public to the PRIVATE door. Fix: a hinged flap and gate at the back end (a good built-in, and a time layer), or run the bar to the wall and keep the street end as the only way in. Then make the two code comments and the reading agree.
7. **No heat.** Fix: one cast-iron radiator under the bar-room street window beside the booth, or a gas heater on the back wall between the jukebox and the PRIVATE door, with its pipe. Hank's file asks for one that ticks.
8. **The chimney has no breast.** Fix: a breast 0.7 m wide against the stair wall at z -4.7 to -4.0 in the pool room, with a blocked opening (it is the missing heat's older layer), and move the roof stack 0.95 m to sit over it; or move the stack over the middle wall.
9. **The OPEN neon faces the pool table.** `neon_open` is on the pool-room face of the middle wall (z -6.25 to -5.25). An OPEN sign hangs in a street window. Fix: move it to the back of the pool-room window, or change it for a beer sign. (Position, not look.)
10. **No reveals at the windows; the middle wall is 0.1 m.** Fix: set `win_bar_in` back 0.15 m with a board sill and jambs; thicken the middle wall to 0.25 m, or give it brick piers at the post and the back wall so it reads as a party wall that was opened up.
11. **The beam has no post.** 9.05 m clear. Fix: one iron column under it at about x -2.9, between the two loose tables. It also gives the middle of the floor something fixed.
12. **The glass block is not a light source for the lighting.** The bar skips `ShopWindows` and adds no fixture of its own at the block, so the one opening that passes daylight is not marked. No fitting is marked dead, and the bar room has five lit lamps against the playbook's "1 to 4, at most half bright". The lamps were kept on purpose, so this is a note: mark the glass block, and mark one lamp dead in stage 2.
13. **A leftover in the alcove.** The "bench along the far wall" (`r.X1 - 0.45f ... z0 + 2.0f ... sz - 1.5f`) now comes out 0.55 m long, wedged beside the kegs under the poster and the neon. It was sized for the old stair strip. Fix: remove it or give it a length.
14. **Both long windows are the same picture inside** (`win_bar_in`), though they differ outside. Kept look; carried to stage 2.
15. **The street door is 1.4 m wide** (shared `DoorWidth`). For the lead.

Credit where it is due:
- The rework did what the owner asked. The bar is now the thing the room is built round: `1200_bar_inside_stand.jpg` is a bar you would recognise, and `1200_bar_counter_ots.jpg` is the best shot in the set.
- One list of openings for both sides, and the entry box, remain the model for how to keep outside and inside one building.
- The talk across the bar now works: taps to one side, register to the other, a lamp over the customer.
- The stair strip earns its keep: it explains the steel door, where Hank lives, and the alcove.
- The toilet door tucked in the pocket behind the last booth is how such rooms are.

## What must change to pass

1. Seats for the people the room is about: stool, next stool, Hank's place by the till, a booth bench (defect 1). This was asked for in the first round.
2. Take the stool off `bar_counter`, and bake the first booth as the fixed thing it is (defects 2 and 3).
3. Clear the dart lane (defect 4).
4. Give the two back doors depth and the room a heater (defects 5 and 7). The flap at the back end of the bar (defect 6) is the cheapest good built-in on offer.
5. Re-shoot all the views in one run, add a view back at the door from each room and a set after dark, and report the console and simulation checks and a walk to every anchor.

None of this touches the look, the front or the lamps.

## Carry-overs for stage 2 (not scored)

- The glow cards round each lamp read as flat discs (`1200_bar_ots.jpg`, `1200_bar_stand.jpg`).
- The seated shots at the bar are very dark (`1200_bar_seat.jpg`, `1200_bar_counter_seat.jpg`, `1200_bar_stool_seat.jpg`).
- Tap towers, bottles and glasses are blocks and cones; from behind, the tap tower is a black box (`1200_bar_ots.jpg`, right).
- The pool table mesh is torn at its legs and corners (`1200_bar_pool_seat.jpg`); a `prop.md` matter.
- The cigarette machine is a red soft-drink machine.
- The back walls of both rooms are paler and flatter than the side walls (`1200_bar_inside_stand.jpg`, `1200_bar_pool_stand.jpg`).
- No mirror reads in the back bar; nothing of Dot at her stool; no ledger or licence of Hank's.
- Every lamp is the same fitting at the same brightness; the wear streaks are evenly spaced.
- On the far wall of the alcove the cue tips, the neon and a poster crowd one another at 2.0 m.
- The locals' schedules still name only `bar`. The other anchors do nothing until the data uses them.
