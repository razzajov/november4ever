# The Millrace (bar): base interior evaluation 5 (stage 1, third judged version)

Evaluator: independent. I did not build it and did not judge either earlier version. Working tree as found (not a git checkout, so no commit to name). Evidence, in the order used: the 32 shots at 12:00 in `Docs/Interiors/bar/` (30 anchor shots, the street front, `extra_back_to_door.jpg`, `extra_pool_room.jpg`) and `interiors.txt`, looked at before anything else. Then the playbook (stage 1), `EVALUATION.md`, `README.md`, `Docs/Architecture/bar/reading.md`, `BarOpenings`, `Bar(Room r)`, `BarDado`, `BarBooth` and `BarTable` in `Assets/Town/Runtime/MillraceFront.cs`, `Room.Anchor`, `Loose` and `LooseProp` in `BuildingInteriors.cs`, the prop sizes in `PropBuilder.cs`, the camera heights in `InteriorShots.cs`, the bar lines of `Docs/Interiors/base/verify.txt`, the bar lines in the files for hank, nadia and dot, and last `bar-1.md` to `bar-4.md`. I did not read `bar-6.md`.

Limits, stated plainly:
- I took no shots of my own and ran nothing (no Unity here). I judged the delivered 12:00 set. All 32 shots, `interiors.txt` and `verify.txt` carry one time stamp (22:29), so they are one run.
- "No console errors; simulation tests pass" is **as reported to me** (973 of 973 on the build machine; one Unity CDN timeout in the console), not checked by me. `verify.txt` ends `RESULT: PASS` and lists all nine bar anchors and `bar_door` as reachable.
- Nobody has shown a walk through the room or a local sitting on a seat. Widths below are worked out by me from the code.
- Measurements are in the room's own terms: **x** from the bar-side wall (0) to the stair-side wall (15.5 m), **z** from the room's back wall (0) to the inside of the street wall (9.2 m).
- As instructed: the owner chose "fix the layout, keep the look", so materials, the street front, the window pictures and the lamps were not marked down. The roof chimney belongs to the street-front job. Which anchor the game sends a local to is game code outside this job. None of these lowered a score.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A double-fronted saloon you can read from the shots alone: bar and full back bar down the side wall, booths on the middle wall, loose tables between, a second room through a wide opening on a post, a stair strip, a held-back service strip. The "wall between two units" is still 0.1 m thick, the bar room is still a 9 m square under one unpropped beam, and the toilets are one door |
| One building | 4 | Street front and room cut from one list and the shots agree, left to right and sill for sill; the recess outside is the tiled, glass-block box inside (`extra_back_to_door.jpg`); the steel door lands in the stair strip. The windows have no reveals, and the cigarette machine stands over half of the one opening that passes daylight |
| Built in | 4 | Bar with arm rail, foot rail, flap and gate; back bar with cornice; panelling and rail on every wall; post and header; tin ceiling and boxed beam; entry box; fixed booths; drinks ledge; boxed door frames; and now a gas heater with its flue through the tin. No window has a reveal or sill, and the bar's "elbow" is a 0.17 m stub |
| Specific (stage 1 level) | 4 | A mill-town workingmen's bar with an owner: Harlan Paper Co. 1926, Corbin Lager, NO CREDIT, "no tabs, Hank", the PRIVATE door at the dead end of the working side, the heater at Dot's end beside the jukebox, a stool at the till |
| Light (sources only) | 4 | Three lamps spaced along the bar, one over the booths, one inside the door, one in the pool room, the long lamp along the pool table, neon, the television, and the glass block now has its own fixture. Nothing is marked dead and the back bar has no light of its own |
| Works in play | 4 | Nine anchors, all reachable, eight of nine cameras clear, and the seats are now seats: Dot's stool, the next stool, Hank's stool at the till, both benches of a booth, and a clear gap in the stools for the talk across the bar. A tap tower stands dead ahead of the next-stool anchor, and no walk or seated local has been shown |
| Serves the game | 4 | The room now gives the story its places: the stool next to Dot's, Hank's stool by the till, the heater Nadia tells you to stand by, the PRIVATE door Hank does not come out of, a booth with two sides. The window booth ("a Coke for an hour by the window") has no anchor |
| **Average** | **4.00** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met, with no margin** | Every score is a 4 |
| **Result** | **PASS** | |

Lived in is not scored because it is a stage 2 criterion. Surface finish, small dressing, lighting mood and night shots are listed at the end as carry-overs and lowered no score.

This is a pass on the layout and on the places for people. No criterion is close to a 5, and none is a 3. Defects 1 to 4 below are cheap, are in this job's own file, and should be done before stage 2 dresses the room.

## What it reads as having been built as

My note, written from the shots and `interiors.txt` alone, before any document or code:

*"A two-storey brick walk-up with its ground floor closed in behind pale painted board over a green base: THE MILLRACE, with a BAR blade sign on the corner and a fire escape. From the street, left to right: a grey steel door with a notice on it, a long round-ended blacked window full of beer signs with POOL - DARTS lettered under it, a green door set back between white tiled cheeks under a shingled awning, an unpainted sheet of board, a second long window with COLD BEER TO GO under it, and the end of the building hidden by a van. Inside, a dark bar in two rooms under one pressed-tin ceiling. You come in at the middle of the street wall through a box that stands into the room. Turned to the right you see the whole bar: long, down the end wall, with a wall of bottles behind it under a cornice, a television in the back corner, a brown framed door behind the back end, a till at the street end, and a red machine and a glass-block window in the street corner. Five red stools, one gap. A black heater with a pipe to the ceiling stands on the back wall just past the bar, then a jukebox, a calendar, a COLD BEER neon, an arcade game and a second framed door with a sign over it. Two round tables with chairs on the floor. High-backed booths against a wall hung with framed pictures on the other side, and one under the street window. Past a timber post, a second narrower room: a pool table lengthways under a long lamp, a ledge with stools on the dividing wall, a dartboard, a chalkboard, a second arcade game, a cue rack in a step of the far wall, a round table."*

*"What looks wrong: an OPEN neon hangs inside the pool room facing the pool table, not the street. Sitting at the third stool a tap tower fills the middle of the view. The seated shots at the bar look at the bar's front panel with the top at eye level, and half the frame is black. The booth shots look at the back of the empty bench opposite. The pool table's legs are ragged. The dividing wall looks as thin as a door at the post. The windows are flat black pictures with no frame or sill. There are two identical arcade games. Every lamp is the same lamp, all lit. The bottles and glasses on the bar are cones and blocks. No shot shows the street wall of the pool room. I cannot tell how the bartender gets behind the bar from the shots: the back end has a low section, the street end stops short of the red machine."*

Against the reading: it names a double-fronted saloon of about 1910, a bar room 9.0 by 9.2 m, a second room that became the pool room, a stair strip behind the steel door, toilets and stock behind the back wall. I read all of that unprompted except the service strip, which the room shows only as two doors. The code agrees with the reading on sizes to within 0.1 m (bar room 9.05 m, pool room 4.85 m widening to 6.35 m behind the stair strip, bar 5.6 m, opening 3.26 m clear of the post, ceiling 2.95 m).

Small disagreements between the reading, the comments and the code:
- The reading says the bar stands 1.7 m off the back bar. It is 1.6 m top to top and 1.47 m at the sink.
- The reading's known limits say the stools are "placed as props, not as loose furniture". The code places them with `LooseProp`.
- The comment over the bar still says "you get behind it round either end"; the back end is now shut by the flap. The file's header comment still describes the first layout ("tables along the far wall").

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes. It is a saloon with its bar, and you could say where the bartender, the regulars and the heat were.**

With the stools, loose tables, pool table, games, jukebox and cigarette machine gone, this is left:
- two rooms, 9.05 m and 4.85 m wide and 9.2 m deep, joined at the street end by a 3.4 m opening hung on a post under a header;
- the pool room stepping out to 6.35 m behind a walled stair strip, which is why there is a steel door on the street;
- a back wall 2.3 m short of the back of the building, with a framed toilet door in the pocket behind the last booth and a framed PRIVATE door at the dead end of the working side;
- the entry standing 0.85 m into the room as a tiled box;
- a 5.6 m bar with arm rail and foot rail, shut at the back end by a lift-up flap and gate, standing off a 5.25 m back bar with a cornice;
- a gas heater on the back wall with its flue up through the tin;
- two booths fixed to the middle wall and one under each street window;
- panelling to 1.15 m with a rail on every wall, pressed tin at 2.95 m, a boxed beam across the bar room;
- the drinks ledge, the cue rack, the trophy shelf, the coat hooks.

A builder could have built it, and it shows three periods without any furniture: the two rooms, tin and panelling; the booths, glass block and boarded front; the television bracket and the gas heater.

What the test still exposes:
- **The middle wall is 0.1 m thick.** It is described as the wall between two shop units under an upper floor. Its end shows at the opening as a 0.16 m post (`1200_bar_booth_ots.jpg`, `1200_bar_pool_ots.jpg` right edge).
- **Windows with no depth.** The two long windows are a picture 0.5 cm behind the inside face of a 0.25 m wall: no reveal, no frame, no sill board (`extra_back_to_door.jpg`, `1200_bar_booth_across_stand.jpg`).
- **The back of house is still two pictures of doors,** now in boxed frames. One door stands for all the toilets.
- **The bar room is a 9 m square with one beam and no post under it.**
- **The first booth on the middle wall is not fixed, as far as the walking mesh knows** (defect 3).

## Checks from the code

Openings in the street wall, from `BarOpenings`, building 16 m wide, door at the middle, room inside 0.25 m walls:

| Opening | x in the room | Sill to head | Outside | Inside |
| --- | --- | --- | --- | --- |
| Glass block | 0.25 to 1.65 m | 0.9 to 2.5 m | Block panel (behind the van in `1200_bar_front.jpg`) | Same hole, now with a daylight fixture at x 0.95. The cigarette machine stands across 0.1 to 0.9 m |
| Long window, bar room | 2.6 to 5.4 m | 1.18 to 2.46 m | `win_bar_2`, COLD BEER TO GO under it | Same hole, `win_bar_in`, a booth under it |
| Entry | 6.8 to 8.7 m | 0 to 2.5 m | Door set back 0.85 m | The same recess, as a box |
| Long window, pool room | 10.0 to 12.85 m | 1.22 to 2.5 m | `win_bar_1`, POOL - DARTS under it | Same hole, `win_bar_in`, a booth under it |
| Steel door | 14.3 to 15.25 m | 0 to 2.1 m | Steel door | Not in the room: inside the stair strip (14.1 to 15.5 m) |

Position, size and sill agree for every opening, by construction, and the street shot and `extra_back_to_door.jpg` bear it out. No back door and no back windows, inside or out.

Anchors (all nine, and `bar_door`, are "reachable" in `verify.txt`):

| Anchor | Where (x, z) | What it is on | Tightest point on the way | Camera |
| --- | --- | --- | --- | --- |
| `bar_inside` | 7.15, 6.1: 2.25 m in from the entry box, turned to the bar | Floor | 0.94 m off the corner of the first booth | Clear |
| `bar` | 1.7, 4.86: behind the bar | Duckboard | 1.9 m round the street end; 1.47 m past the sink | Pulled in to 1.61 m |
| `bar_counter` | 3.5, 4.86: 0.58 m off the arm rail | The gap where the fifth stool was | Stools 0.84 m and 0.88 m either side; 1.47 m between stools and tables | Clear |
| `bar_stool` | 3.26, 2.43 | The second stool from the back, exactly | Same aisle | Clear |
| `bar_stool_next` | 3.56, 3.17 | The third stool, the one pulled 0.24 m out | Same aisle | Clear |
| `bar_till` | 3.26, 5.71 | The last stool, 0.3 m short of the register | Same aisle | Clear |
| `bar_booth` | 8.35, 5.09 | The street-end bench of the first booth | 1.74 m between tables and booths | Clear |
| `bar_booth_across` | 8.35, 3.71 | The bench opposite, facing it | Same | Clear |
| `bar_pool` | 11.38, 5.95: 0.95 m off the street end of the table | Floor | 3.26 m through the opening | Clear |

The bartender and the customer face each other 1.8 m apart with nothing between: taps at z 3.3 and 1.4, register at z 6.0. No route between the door and an anchor is under 0.9 m; the narrowest places are 0.95 m between the two loose tables' chairs and 1.04 m between the back table's chair and the jukebox. Round the pool table: 1.4 m on the ledge side, 1.7 m on the stair side, 2.4 m behind it.

Hard checks:
- `reading.md` exists and names the plan it follows: **pass**.
- Every window and door matches the exterior: **pass**.
- Fits inside the exterior with real wall thickness: **pass** (0.25 m outer walls; the middle wall is the weak one).
- Every named anchor present and reachable, routes 0.9 m or more: **pass**.
- Camera does not pass through walls or furniture on a walk: **not shown**. At rest, eight of nine are clear and one is pulled in to 1.61 m.
- At least five built-in elements: **pass** (twelve listed, and I can see ten of them in the shots).
- At least two time layers: **pass** (three visible).
- Light sources marked: **pass** (six lamps, the pool lamp, the glass-block fixture; the room has its own `bar` mood).
- No console errors; simulation tests pass: **pass as reported**, not run by me.

Compared with gold: no gold example was named for this job, so none was compared.

## Earlier defects, one by one

From `bar-3.md` (which passed the second version at 4.00):

| # | Defect | Now |
| --- | --- | --- |
| 1 | A stool stands on the customer's anchor | **Fixed.** The fifth stool is gone and `bar_counter` stands in its gap, 0.58 m off the rail. `1200_bar_counter_ots.jpg` |
| 2 | Stool and booth anchors are not seats; none at the till or window booth | **Fixed** for the stool, the next stool, the till and both benches of a booth. The window booth still has no anchor |
| 3 | Chimney with nothing under it, and no heat | **Heat fixed:** gas heater on the back wall at x 3.0 to 3.9 with a flue (`1200_bar_stool_ots.jpg`, `1200_bar_inside_stand.jpg`). The chimney is the street-front job's |
| 4 | Doors and windows have no depth | **Half.** Both doors now sit about 0.1 m back in boxed frames 0.125 m proud of the wall. Still flat pictures, still one toilet door. Windows unchanged |
| 5 | Darts cannot be thrown | **Mostly fixed.** The empties are in the corner (x 15.0 to 15.4), 0.6 m off the line. The stair-strip wall is 0.48 m behind the throwing line (defect 5) |
| 6 | Middle wall 0.1 m | **Not fixed** |
| 7 | Bar open at its back end | **Fixed.** Lift-up flap, gate and hinge from the bar to the back wall |
| 8 | Cigarette machine over nearly half the glass block | **Not fixed.** Now written down as a known limit; the block has its fixture |
| 9 | Bartender's camera pulled in to 1.35 m | **Better:** 1.61 m. `1200_bar_ots.jpg` reads well |
| 10 | Nothing dead; glass block unmarked; back bar unlit; OPEN neon faces the pool table | Glass block **fixed**. The rest **not** |
| 11 | Arrival over-the-shoulder camera sits in the opening | **Better.** The anchor moved; the bar fills the frame, with booth backs in both lower corners (`1200_bar_inside_ots.jpg`) |
| 12 | Evidence missing or from two runs | **Mostly fixed.** One run, plus a view back at the door and one of the pool room. Still no walk and no set after dark |

From `bar-4.md` (which failed the second version at 3.86), where different:

| # | Defect | Now |
| --- | --- | --- |
| 1 | The regulars have no seats and Hank has no place | **Fixed.** This was the defect that failed it |
| 3 | A fixed booth is declared loose so the room passes reachability | **Still loose.** It now has a second reason (its benches carry the booth anchors), but the first reason is still in the comment. See defect 3 |
| 5 | The back of house is two pictures | **Half:** frames, no leaf, no second toilet door |
| 9 | OPEN neon faces the pool table | **Not fixed** |
| 10 | No reveals at the windows | **Not fixed** |
| 11 | The beam has no post | **Not fixed** |
| 13 | A 0.55 m leftover bench in the alcove | **Gone.** A case on the two kegs now |
| 14, 15 | Both windows one picture inside; street door 1.4 m wide | Kept look; shared constant. Not this job's |

The first version's defects (`bar-1.md`, `bar-2.md`) were all closed or carried into the lists above by the second version; I found none that has come back.

## Defects, ranked

1. **A tap tower stands dead ahead of the next-stool anchor.** `bar_stool_next` is at z 3.17. The first tap tower (`tapZ = midZ - 1.3`) is at z 3.3: a black box 0.44 m wide reaching 1.42 m, handles to 1.58 m, 0.9 m in front of the seat. This is the seat Dot's file turns on ("who sit on the stool next to hers without asking"), and it is the player's. `1200_bar_stool_next_stand.jpg` and `1200_bar_stool_next_seat.jpg` show the tower in the centre of the frame; against that, `1200_bar_stool_stand.jpg` from Dot's own stool has the two towers at the edges and a clear view between. This is the first version's first defect come back in a smaller way: the bartender's own place is 1.7 m off to the right, so the talk across is diagonal and still works. Fix: move the first tower 0.45 m toward the street, to z 3.75 (`tapZ = midZ - 0.85`), between the third and fourth stools; move the napkin box with it.
2. **Nobody has been shown on a seat.** The three stool anchors are 0.34 m from the arm rail, inside the walking agent's 0.5 m radius, and the booth anchors are inside a booth that is out of the walking mesh. `verify.txt` says "reachable" but that does not show a local arriving and sitting, or the over-the-shoulder camera on the way. The playbook's step 10 is "Sit a local at each seat. Watch from the camera." Also, `InteriorShots` takes every `_seat` shot at 1.15 m, which is a chair; on a 0.78 m stool the eye is about 1.45 m. So the six seated shots at the bar (`1200_bar_stool_seat.jpg`, `_stool_next_seat`, `_till_seat`, `_counter_seat`, `_seat`) show the bar's front panel, not what a person on a stool sees. Fix: record one walk from `bar_door` to each of the nine anchors with a local placed at each seat, and have the shot tool take stool anchors at 1.45 m.
3. **The first booth on the middle wall is still built as loose furniture** (`r.Loose(() => BarBooth(...))`, x 7.72 to 8.97, z 3.45 to 5.35). The comment still gives the old reason: "the lamp inside the door and this booth closed the way into the bar room". A 1.47 m high-backed booth fixed to a wall is not something locals steer round like a chair, and a hanging lamp should not close a doorway in the bake. Fix: find what the lamp at x 7.45, z 6.9 puts into the bake and take it out there; then either bake the booth and stand the two anchors at the open (aisle) edge of each bench, or keep it loose for the seats' sake and say only that in the comment and the reading. Either way show it in the walk of defect 2.
4. **The OPEN neon is inside the pool room, facing the pool table.** `neon_open` on the pool-room face of the middle wall, z 3.2 to 4.2 (`1200_bar_pool_stand.jpg`, `extra_pool_room.jpg`). Three evaluations have said so. An OPEN sign hangs where the street can see it. Fix: move it to the inside of the glass block or over the entry box (position, not look), and leave the haze card behind a beer sign.
5. **The darts line is in the mouth of the alcove.** The board is on the back wall at x 14.4. The throwing line is at z 2.37; the stair strip's back wall is at z 2.85, so the thrower has 0.48 m behind the line, with the kegs 0.6 m to the side. Fix: swap `poster_darts` (x 14.4) with `poster_prices` (x 12.9), so the lane runs down the 1.7 m clear side of the pool table.
6. **The middle wall is 0.1 m thick.** Fix as both earlier evaluators gave it: 0.25 m, taken from the pool room (4.85 m becomes 4.7 m, still 1.55 m on the stair side of the table), with the post and header to match; or brick piers 0.3 m square at the post and at the back wall, so it reads as a party wall that was opened up.
7. **The windows have no reveals.** Fix, without touching the pictures: box each long window with jambs and a head 0.15 m deep and a sill board at 1.18 m and 1.22 m, and set `win_bar_in` back to the glass line.
8. **The toilets are one door.** Back wall, x 7.85 to 8.75. Fix: a second framed door beside it in the 1.27 m pocket is too tight, so make the one door a lobby door with a sign that says both, legible from the booths.
9. **The cigarette machine stands across half the glass block** (machine x 0.1 to 0.9, block x 0.25 to 1.65). It is the room's only daylight and now has a fixture behind it. The reading owns up to it. Fix: stand the machine on the back wall between the heater and the jukebox (x 4.0 to 4.9), or on the street wall between the bar's end and the window booth (x 2.9 to 4.1).
10. **The bar's "elbow" is a stub.** The return at the street end runs from x 2.05 to 2.78, which is 0.17 m past the bar's own back face. From the room it reads as a thicker end, not a turn (`1200_bar_till_ots.jpg`). Fix: take it to x 1.6, which still leaves 1.0 m to the back bar for the walking agent, or call it an end block in the reading.
11. **The window booth has no anchor.** Bar-room street window, booth at x 4.15 to 6.05. Nadia's file has a regular who "sat with a Coke for an hour by the window". Fix: one anchor on the bench that faces the bar, when the data wants it.
12. **Light sources: nothing is marked dead, and the back bar has no light.** The bar room has five lit lamps against the playbook's "1 to 4, at most half bright". The lamps were kept on purpose, so this is a note for stage 2: mark the lamp at the pool-room window dead, and light the back bar from under its cornice.
13. **The beam spans 9.05 m with no post.** Fix: one iron column under it at about x 5.65, z 4.6, in line with the two loose tables and between them, with the street-side table moved 0.3 m toward the street to clear it. That keeps both aisles (1.47 m by the stools, 1.74 m by the booths) untouched.
14. **The reading, the comments and the code disagree in four small places** (listed under "What it reads as"). Fix the words.

Credit where it is due:
- The people have their places. `bar_stool` is on the second stool from the back to the centimetre, with the heater behind her and the jukebox three steps away; `bar_stool_next` is the stool pulled a little out; `bar_till` is the last stool with the register at its elbow; the customer stands in the one gap in the row, straight across from the bartender. That is four lines of three locals' files turned into a plan.
- The first view from the door is still the best shot in the set: the whole bar, the back bar, the television, the heater and its flue, the till and the glass block (`1200_bar_inside_stand.jpg`).
- The flap and gate at the back end close the working side honestly, and put the PRIVATE door where only staff can reach it (`1200_bar_stool_ots.jpg`).
- The booth pair works as a conversation: each seated view is the bench opposite across the table, with the room down one side (`1200_bar_booth_seat.jpg`, `1200_bar_booth_across_seat.jpg`).
- One list of openings for both sides of the wall remains the model for keeping outside and inside one building. `extra_back_to_door.jpg` is the proof that was missing before.

## Why this passes

The second version split two evaluators at 4.00 and 3.86. What separated them was whether a bar with no seats for Dot and Hank, a stool on the customer's spot, no heat and an open back end could serve the game. Those four are fixed in this version, in the plan, and the shots show each of them. Nothing that was right has been broken. What is left is depth at the openings and the middle wall, one tap tower, one sign, and proof in motion. None of it needs the layout to change again.

I would score *works in play* 3 if the walk in defect 2 showed a local unable to take a stool or a booth bench, and the pass would then be lost. The walk should be made before stage 2 starts.

## Carry-overs for stage 2 (not scored)

- No shots after dark.
- The seated shots at the bar are very dark; the lower half of each frame is black (`1200_bar_seat.jpg`, `1200_bar_counter_seat.jpg`, `1200_bar_till_seat.jpg`).
- The glow cards round each lamp read as flat discs (`1200_bar_ots.jpg`, `1200_bar_inside_ots.jpg`). Every lamp is the same fitting at the same brightness.
- Tap towers, bottles and glasses are blocks and cones; from behind, the tap tower is a black box (`1200_bar_ots.jpg`, right).
- The pool table mesh is ragged at its legs and corners (`1200_bar_pool_seat.jpg`); a `prop.md` matter.
- The cigarette machine is a red soft-drink machine. Two identical arcade games stand 3 m apart either side of the middle wall.
- No mirror reads in the back bar. The PRIVATE and toilet signs are blank white plates.
- The back walls of both rooms are paler and flatter than the side walls (`1200_bar_inside_stand.jpg`, `1200_bar_pool_stand.jpg`).
- The calendar runs into the corner of the COLD BEER neon; on the far wall of the alcove the cue tips, a neon and a poster crowd one another at 2.0 m.
- Inside, both long windows are the same picture.
- Nothing of Dot at her stool, no ledger or licence of Hank's, little wear at hand and shoulder height.
- The locals' schedules still name only `bar`. The eight other anchors do nothing until the data and the game use them.
