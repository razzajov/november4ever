# The Millrace (bar): base interior evaluation 3 (stage 1, second version of the layout)

Evaluator: independent. I did not build it and did not judge the first version. Working tree as found (not a git checkout, so no commit to name). Evidence, in the order used: the 19 shots at 12:00 in `Docs/Interiors/bar/` and `interiors.txt`, looked at before anything else. Then the playbook (stage 1), `EVALUATION.md`, `README.md`, `Docs/Architecture/bar/reading.md`, `Bar`, `BarOpenings`, `MillraceFront`, `BarBooth`, `BarTable` and `BarDado` in `Assets/Town/Runtime/MillraceFront.cs`, `Room` and `Shell` in `BuildingInteriors.cs`, the interior set-up in `BuildingBuilder.cs`, the prop sizes in `PropBuilder.cs`, the bar lines of `Docs/Interiors/base/verify.txt`, the `bar` mood in `daylight.json`, the bar lines in the files for hank, nadia and dot, and last the first-round evaluations `bar-1.md` and `bar-2.md`. I did not read `bar-4.md`.

Limits, stated plainly:
- I took no shots of my own and ran nothing (no Unity here). "No console errors; simulation tests pass" is **not checked**. There are no shots after dark, no walk-through, and no shot looking back at the door.
- The six `booth` and `pool` shots are stamped 21:53; the other thirteen, `interiors.txt`, `verify.txt` and the code are stamped 22:03. Everything I can check in those six (booth positions, table direction, anchor positions) agrees with the code as it stands, but they may be from one render earlier.
- Route widths are worked out by me from the code. Measurements below are in the room's own terms: **x** from the bar-room side wall (0) to the stair-side wall (15.5 m), **z** from the back wall of the room (0) to the inside of the street wall (9.2 m).
- By the owner's choice ("fix the layout, keep the look"), materials, the street front and the lamp fitting were not to change, and the game sending every local to `bar` is game code outside this job. Neither lowered a score.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A two-room saloon you can read from the shots alone: bar down the side wall with a full back bar, booths on the middle wall, loose tables between, pool room through a wide opening on a post, stair strip, service strip behind. Still a square bar room with a 0.1 m "party wall", one toilet door and no heat |
| One building | 4 | Street front and room cut from one list and agree; the recess outside is the glass-block box inside; the steel door lands in the stair strip. The roof chimney still comes down on open pool-room floor, the cigarette machine covers nearly half the glass block, and both windows are one picture from inside |
| Built in | 4 | The bar with elbow, arm rail and foot rail, a 5.25 m back bar, panelling and rail on every wall, post and header, tin ceiling and beam, fixed booths, the ledge, two doors in the back wall. No heat of any kind, and no door or window has any depth |
| Specific (stage 1 level) | 4 | A mill-town workingmen's bar and this one: the Harlan Paper photograph, Corbin Lager, NO CREDIT on the back bar, "no tabs, Hank" on the board, the PRIVATE door at the dead end of the working side, a stool end by the jukebox for Dot |
| Light (sources only) | 4 | Three lamps spaced along the bar, one over the booths, one inside the door, one at the pool-room window, the long lamp along the pool table, neon and the television. Nothing is marked dead, and the glass block is not marked as daylight |
| Works in play | 4 | All six anchors reachable, five of six cameras clear, the arrival shows the bar, the taps are off the line between bartender and customer, the pool table can be played. But a stool stands on the customer's anchor, and the stool and booth anchors are standing places, not seats |
| Serves the game | 4 | The room now has the places the files ask for: Dot's end of the bar by the jukebox, the till end for Hank, the PRIVATE door for his ledger, a window booth, the pool table for the bad Saturday. No anchor at the till stool or the window booth |
| **Average** | **4.00** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met, with no margin** | Every score is a 4. One criterion slipping to 3 would fail it on the average |
| **Result** | **PASS** | |

Lived in is not scored because it is a stage 2 criterion. Surface finish, small dressing and lighting mood are listed at the end as carry-overs and did not lower any score.

This is a bare pass. It is the layout that passes. Defects 1 to 5 below are cheap, are in this job's own file, and should be fixed before stage 2 dresses the room, because dressing will be placed against them.

## What it reads as having been built as

My note, written from the shots and `interiors.txt` alone, before any document or code:

*"A two-storey brick walk-up with the ground floor closed in behind painted board: THE MILLRACE. A recessed green door in the middle between white glass-block cheeks under a sagging shingled awning, a long round-ended blacked window full of beer signs either side, an unpainted sheet of board by the door, a grey steel door at the left end with a notice on it, a blade sign BAR, a fire escape over the right end. Inside, a dark bar in two rooms under one pressed-tin ceiling. You come in at the middle of the street wall. The bar runs along the end wall to your right, long, with a turn at the street end, a back bar with bottle shelves nearly its whole length, a television up in the back corner and a brown door beside it. A red machine and a glass-block window are in the street corner by the bar's turn. Stools along the bar, one pulled out. Two round tables with chairs stand on the floor, and high-backed booths stand against a wall on the other side of the room and under the street window. The back wall has a blue COLD BEER neon, a jukebox, a calendar, an arcade game and a second door with a sign over it. Past a post at the end of the booth wall there is a second, narrower room: a pool table lengthways under a long lamp, a drinks ledge on the dividing wall, a dartboard, a chalkboard, a trophy shelf, a cue rack, another arcade game, and a step in the far wall."*

*"What looks wrong: an OPEN neon hangs inside the pool room on the dividing wall, facing the pool table and not the street. The pool table's legs and corners are torn. From behind the bar the far door is half hidden by the arcade game. Standing at the bar, a stool is right at my feet. The seated shots at the bar and the stool look at the bar's front panel, not over it. The dividing wall looks paper thin at its end. I see no radiator, stove or heater anywhere. Every hanging lamp is the same lamp. The back wall is paler than the others. I cannot see what is behind me at the door in any shot."*

Against the reading: it says a double-fronted saloon of about 1910, a bar room 9.0 by 9.2 m and a second room that became the pool room, a stair strip behind the steel door, toilets and stock behind the back wall. I read all of that unprompted except the service strip, which nothing in the room shows beyond two doors. The reading no longer claims a "long narrow saloon"; it says the room is broad, which is honest. The code agrees with the reading on sizes to within 0.1 m (bar room 9.05 m, pool room 4.85 m widening to 6.35 m, bar 5.6 m, opening 3.26 m clear of the post).

Small disagreements between the reading, the comments and the code:
- The reading says the bar stands 1.7 m off the back bar. It is 1.6 m top to top, and 1.47 m at the sink.
- The reading says you get behind the bar "round that end" (the street end). The code comment says "round either end", and there is in fact a 0.92 m gap between the bar's back end and the back wall (defect 7).
- The file's header comment still describes the first layout ("tables along the far wall").

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes. This time the bar itself survives the test, which it did not in the first version.**

With the stools, loose tables, pool table, games, jukebox and cigarette machine gone, this is left:
- two rooms, 9.05 m and 4.85 m wide and 9.2 m deep, joined at the street end by an opening hung on a post under a header;
- the pool room stepping out to 6.35 m behind a walled stair strip, which is why the steel door is on the street;
- a back wall 2.3 m short of the back of the building, with a toilet door in the booth corner and a PRIVATE door at the dead end of the working side of the bar;
- the entry coming 0.85 m into the room as a box with glass-block cheeks;
- a 5.6 m bar with an elbow at the street end, an arm rail and a foot rail, standing off a 5.25 m back bar with a cornice;
- two booths fixed to the middle wall and one under each street window;
- panelling to 1.15 m with a rail on every wall, a pressed-tin ceiling at 2.95 m, a boxed beam across the bar room;
- the drinks ledge, the cue rack, the trophy shelf, the coat hooks.

You would know it was a saloon, where the bartender stood, where the regulars sat, and that the second room was once something else. A builder could have built it.

What the test still exposes:
- **No heat.** A bar in permanent November with no radiator, stove, heater, flue or pipe. Both first-round evaluators said so. Unchanged.
- **A chimney with nothing under it.** The street front still builds a brick stack on the roof over the pool room. Under it is bare floor. Unchanged.
- **Openings with no depth.** Both back-wall doors are a flat picture 6 cm proud of the plaster in a 2.5 cm trim. The two long windows are a picture 4 cm behind the inside face of a 0.25 m wall, with no reveal, frame or sill. Unchanged.
- **The middle wall is 0.1 m thick.** The reading calls it the wall between two shop units, under a second storey. Its end shows at the opening as a 0.16 m post.
- **The bar room is still square.** The furniture fills it well now, but empty it is 9 m by 9 m with one beam and no post.

## Checks from the code

Openings in the street wall, from `BarOpenings`, building 16 m wide, door at the middle, room inside 0.25 m walls:

| Opening | x in the room | Sill to head | Outside | Inside |
| --- | --- | --- | --- | --- |
| Glass block | 0.25 to 1.65 m | 0.9 to 2.5 m | Block panel | Same hole. The cigarette machine stands across 0.1 to 0.9 m of it |
| Long window, bar room | 2.6 to 5.4 m | 1.18 to 2.46 m | `win_bar_2` | Same hole, `win_bar_in` |
| Entry | 6.8 to 8.7 m | 0 to 2.5 m | Door set back 0.85 m | The same recess, as a box |
| Long window, pool room | 10.0 to 12.85 m | 1.22 to 2.5 m | `win_bar_1`, "POOL - DARTS" under it | Same hole, `win_bar_in` |
| Steel door | 14.3 to 15.25 m | 0 to 2.1 m | Steel door | Not in the room: inside the stair strip (14.1 to 15.5 m) |

Position, size and sill agree for every opening, by construction. No back door and no back windows, inside or out.

Anchors (all six, and `bar_door`, are "reachable" in `verify.txt`):

| Anchor | Where (x, z) | Tightest point on the way | Camera |
| --- | --- | --- | --- |
| `bar_inside` | 7.75, 5.9: 2.45 m in from the entry box, turned to the bar | None. 0.55 m off the end of the first booth | Clear |
| `bar` | 1.45, 5.2: behind the bar | 1.9 m round the elbow at the street end; 1.47 m past the sink | Pulled in to 1.35 m |
| `bar_counter` | 4.0, 5.2: 1.08 m off the arm rail | 1.4 m between the stools and the loose tables | Clear |
| `bar_stool` | 3.75, 2.35: 0.49 m behind the second stool | Same | Clear |
| `bar_booth` | 7.15, 4.6: 0.57 m off the open end of the first booth | 1.6 m between the loose tables and the booths | Clear |
| `bar_pool` | 11.4, 5.95: 0.95 m off the street end of the table | 3.26 m through the opening | Clear |

No route between the door and an anchor is under 0.9 m. Round the pool table: 1.4 m on the ledge side, 1.7 m on the stair side, 2.4 m behind it. Built-in elements: more than five. Time layers: three, visible.

Hard checks: reading exists and names its sources, pass. Openings match, pass. Fits inside real walls, pass. Anchors present and reachable with routes of 0.9 m or more, pass. Camera through walls on a walk, **not tested** (five of six clear at rest, one pulled in). Five built-in elements, pass. Two time layers, pass. Light sources marked, pass (seven fixtures; the room has its own mood in `daylight.json`). Console and simulation tests, **not checked**.

## First-round defects, one by one

From `bar-1.md`:

| # | Defect | Now |
| --- | --- | --- |
| 1 | Tap tower between bartender and customer | **Fixed.** Towers at z 3.7 and 1.8; the two anchors face each other at z 5.2. `1200_bar_stand.jpg`, `1200_bar_counter_stand.jpg` |
| 2 | First view from the door is not the bar | **Fixed.** `bar_inside` faces the bar; the whole bar and back bar fill the frame. `1200_bar_inside_stand.jpg` |
| 3 | Arrival camera jammed; `bar` and `bar_pool` pulled in | **Mostly fixed.** `bar_inside` and `bar_pool` are clear. `bar` is pulled in further than before (1.35 m, was 1.71 m) because the working side is narrower |
| 4 | Not the plan the reading names; 3.8 m floating bar; 5 m of bare floor | **Fixed.** 5.6 m bar on the side wall, 5.25 m back bar, middle wall moved 0.6 m, two loose tables on the floor, reading rewritten |
| 5 | Back of house is one painted door | **Partly.** A second door, PRIVATE, is at the end of the working side. Both are still flat pictures; still one toilet door |
| 6 | Nobody sits where the file says | **Not fixed.** `bar_stool` is still behind a stool and `bar_booth` still in the aisle at the table end. No anchor at the till |
| 7 | Pool table cannot be used | **Fixed.** Turned front to back with 1.4 m or more all round |
| 8 | Two bar lamps 0.4 m apart | **Fixed.** Now at z 1.8, 3.6 and 6.1, clear of the beam. Nothing marked dead; the back bar still has no light |
| 9 | Chimney with nothing under it | **Not fixed** |
| 10 | Lettering under the wrong window | **Not a defect now.** "POOL - DARTS" is under the pool-room window in `1200_bar_front.jpg` |
| 11 | Two stools overlap; a booth missing | **Fixed.** Stools are 0.75 m or more apart. Two booths on the middle wall is now what the reading says |
| 12 | No frames or reveals; middle wall 0.1 m | **Not fixed** |
| 13 | Street door 1.4 m wide | Shared constant, not this job's |

From `bar-2.md`, where different:

| # | Defect | Now |
| --- | --- | --- |
| 1 | Everyone is sent to `bar` | Game code, outside this job. Still true |
| 5 | Pool lamp hung across its table | **Fixed.** `1200_bar_pool_stand.jpg` |
| 6 | Pool anchor against the table | **Fixed.** 0.95 m off the end, camera clear |
| 7 | The "stool out in the aisle" never made | **Made, and it is in the wrong place:** see defect 1 below |
| 9 | Four daylight fixtures in solid wall | **Fixed** by leaving them out for this building. The glass block still gets no daylight fixture |
| 11 | Both long windows the same picture inside | **Not fixed** (kept with the look) |
| 12 | Seated shots at the bar show the bar front | **Not fixed.** `1200_bar_counter_seat.jpg`, `1200_bar_stool_seat.jpg` |
| 13 | Beam spans the room with no post | **Not fixed.** Small |

## Defects, ranked

1. **A stool stands on the customer's anchor.** The fifth stool from the back end is the one "right out in the aisle" (nudge 0.62): it lands at x 3.94, z 4.83. `bar_counter` is at x 4.0, z 5.2, which is 0.37 m from the stool's centre. The stool is loose furniture, so the walking agent will be pushed off the anchor, and the player stands with a stool against the left leg, 1.08 m back from the rail. Shots: `1200_bar_counter_ots.jpg` (the nearest stool, bottom centre), `1200_bar_counter_stand.jpg`. Fix: put the 0.62 nudge on the third stool, away from both anchors, and move `bar_counter` to about x 3.45 (0.55 m off the rail) at z 5.25, in the gap between the fifth and sixth stools. That also brings the two speakers from 2.55 m apart to 2.0 m.
2. **The stool and booth anchors are not seats.** `bar_stool` (x 3.75, z 2.35) is 0.49 m behind the second stool, so Dot "on the same stool" stands behind it, and the seated shot looks at the bar's front panel with the top at eye level (`1200_bar_stool_seat.jpg`, `1200_bar_counter_seat.jpg`). `bar_booth` (x 7.15, z 4.6) is in the aisle at the open end of the first booth, facing the wall (`1200_bar_booth_stand.jpg`); a local there also takes a third of the 1.6 m aisle. Fix: put `bar_stool` on the stool (x 3.26, z 2.43) at stool height 0.78 m; put `bar_booth` on a bench, facing across the table, with a second anchor on the bench opposite; add an anchor at the sixth stool, by the till, for Hank, and one in the window booth (nadia's file has a regular "by the window").
3. **A chimney with nothing under it, and no heat anywhere.** The roof stack stands over x 12.35 to 13.05, z 4.75 to 5.45: open pool-room floor at the street-end corner of the pool table, where a loose table now stands (x 12.65, z 5.9). Nothing in either room gives heat. Fix both at once inside the room, without touching the front: build a breast 0.7 m square, floor to ceiling, at that spot with a blocked stove hole and a gas heater on a pipe in front of it, and move the loose table 1 m toward the window booth. If a breast in the floor is not wanted, the stack has to move 0.95 m to sit on the stair wall (x 13.3 to 14.0), which is a change to the front and so for whoever owns it. Add a second heater or a radiator on the 1.2 m of street wall between the bar's elbow and the window booth (x 2.9 to 4.1).
4. **Doors and windows have no depth.** The toilet door (back wall, x 7.78 to 8.82) and the PRIVATE door (back wall, x 0.68 to 1.72) are `door_flat` pictures 6.5 cm off the wall. The two long windows are `win_bar_in` pictures 0.5 cm behind the inside face. Shots: `1200_bar_stool_ots.jpg` (PRIVATE door), `1200_bar_stand.jpg` (toilet door, right), `1200_bar_booth_ots.jpg` and `1200_bar_ots.jpg` (windows). Fix: set each door 0.1 m back in a boxed frame with a head, and a threshold strip; set each window picture back to the glass line with boxed reveals and a sill board at 1.18 and 1.22 m. A second toilet door beside the first, or a sign that says both, would end the "one door for a whole bar" reading.
5. **The darts cannot be thrown.** The board is on the back wall of the alcove behind the stair (x 14.4). The two empty kegs and the case stand at x 14.1 to 14.85, z 1.8 to 2.75, which is 2.0 to 2.7 m straight out from the board: on the throwing line. The "bench along the far wall" is 0.55 m long (z 1.45 to 2.0), and the cue rack, a neon sign and a poster overlap on the 2.85 m of wall beside it. Shots: `1200_bar_pool_stand.jpg` (left edge), `1200_bar_pool_ots.jpg`. Fix: stand the empties in the corner against the stair-strip wall (x 15.1, z 2.5) or by the PRIVATE door, leave 2.4 m clear in front of the board, and give the bench a real length or drop it.
6. **The middle wall is 0.1 m thick.** It is described as the wall between two shop units under an upper floor. Its end is on show at the opening (`1200_bar_booth_ots.jpg`, `1200_bar_inside_ots.jpg`). Fix: 0.25 to 0.3 m, taken from the pool room (4.85 m becomes about 4.7 m, still 1.55 m on the stair side of the table), with the post and header to match.
7. **The bar does not close at its back end.** There is 0.92 m between the end of the bar top (z 0.95) and the back wall, which opens the working side and the PRIVATE door to anyone coming from the jukebox, and is too narrow for the 1 m walking agent to use. The reading says the way in is the street end only. Fix: run the bar to the back wall, or close the gap with a lift-up flap (one more built-in thing).
8. **The cigarette machine covers nearly half the glass block.** Machine at x 0.1 to 0.9; block at x 0.25 to 1.65. It is the one opening that passes daylight. Shots: `1200_bar_inside_stand.jpg`, `1200_bar_counter_ots.jpg`. Fix: stand the machine on the back wall between the bar's end and the jukebox (x 3.9 to 4.8), and mark the glass block as a daylight source.
9. **The bartender's camera is pulled in to 1.35 m.** `bar` is 0.88 m in front of the back bar. The shot still reads (`1200_bar_ots.jpg`), and a player who wakes as Nadia will have it for whole shifts. Fix: move `bar` 0.25 m toward the bar top; the lighting or camera work may want its own exception here.
10. **Light sources.** Nothing is marked dead, though the playbook asks which are. The glass block is not a daylight fixture. The back bar has no light of its own. An OPEN neon is on the pool-room face of the middle wall (z 3.2 to 4.2), facing the pool table (`1200_bar_pool_ots.jpg`, `1200_bar_pool_stand.jpg`). Fix: mark one lamp dead (the one at the pool-room window is the least missed), light the back bar from under its cornice, and move OPEN to the glass block or the door.
11. **The arrival over-the-shoulder camera sits in the pool-room opening,** so the left quarter of the first frame is the post and the back of the first booth (`1200_bar_inside_ots.jpg`). Small. Fix: move `bar_inside` 0.4 m toward the bar.
12. **Evidence missing.** No shots after dark, none looking back at the door from either room, no walk. The booth and pool shots are ten minutes older than the rest. Fix: one complete re-shoot from the current build, with a night set and a door shot per room, and the console and simulation checks reported.

Credit where it is due:
- The re-plan did what both first-round evaluators asked. The bar is on its wall, long, with a back bar its length and the way in round the elbow. Nothing floats.
- The first view from the door is the best shot in the set: the whole bar, the back bar, the television, the PRIVATE door, the red machine and the glass block, with a table and chairs in the foreground (`1200_bar_inside_stand.jpg`).
- One list of openings for both sides of the wall is the right way to keep it one building. The recessed entry is the same box outside and in (`1200_bar_front.jpg` against `1200_bar_ots.jpg`).
- The pool room now works: table lengthways under its lamp, a cue's length on three sides, the ledge and stools where watchers stand (`1200_bar_pool_ots.jpg`).
- Dot's end of the bar is the back end, next to the jukebox she feeds. That is a plan decision taken from her file.

## Why this passes, and how narrowly

The three gate criteria each reach 4 because the faults that held them at 3 were layout faults and are gone: the bar, the empty floor, the arrival view and camera, the taps, the pool table. What is left is not layout. It is one misplaced stool, anchors that are not yet seats, a chimney breast and heat, and depth at the openings. None of it needs the plan to change again.

I would not argue with an evaluator who scored *works in play* at 3 for defects 1 and 2 together. On my reading they make the room "usable and mostly natural", not "stuck". If defect 1 is left in, I would score it 3 next time.

## Carry-overs for stage 2 (not scored)

- The pool table mesh is torn at its legs and corners (`1200_bar_pool_seat.jpg`); a `prop.md` matter.
- The cigarette machine is a red soft-drink machine. The taps, the black box by them, bottles and glasses are blocks and cones.
- The back bar shows no mirror, though the reading says shelves against a mirror.
- The back wall of the bar room and the dart wall are paler and flatter than the other walls.
- Every lamp is the same fitting at the same brightness; the glow cards read as flat discs from the side (`1200_bar_ots.jpg`).
- The seated shots at the bar are very dark.
- The calendar on the back wall runs into the corner of the COLD BEER neon (`1200_bar_ots.jpg`, right).
- Inside, both long windows are the same picture.
- Panelling and plaster carry little wear at hand and shoulder height.
- The data still names only `bar` for everyone at the Millrace. The other anchors do nothing until the schedules use them.
