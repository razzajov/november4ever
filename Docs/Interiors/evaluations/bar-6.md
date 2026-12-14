# The Millrace (bar): base interior evaluation 6 (stage 1, third judged version)

Evaluator: independent. I did not build it and did not judge either earlier version. Working tree as found (not a git checkout, so no commit to name). Evidence, in the order used: the 32 shots at 12:00 in `Docs/Interiors/bar/` (30 anchor shots, `1200_bar_front.jpg`, `extra_back_to_door.jpg`, `extra_pool_room.jpg`) and `interiors.txt`, looked at before anything else. Then the playbook (stage 1), `EVALUATION.md`, `README.md`, `Docs/Architecture/bar/reading.md`, `BarOpenings`, `MillraceFront`, `Bar(Room r)`, `BarDado`, `BarBooth` and `BarTable` in `Assets/Town/Runtime/MillraceFront.cs`, `Room.Loose`, `Room.LooseProp` and `Room.Anchor` in `BuildingInteriors.cs`, `HomeFurniture` in `TownGenerator.cs`, the camera rig in `InteriorShots.cs`, the prop sizes in `PropBuilder.cs`, the `bar` mood in `daylight.json`, the bar lines of `Docs/Interiors/base/verify.txt`, the reference `Docs/LookPass/refs/bar_broadalbin_hotel.jpg`, the bar lines in the files for hank and dot, and last `bar-1.md` to `bar-4.md`. I did not read `bar-5.md`.

Limits, stated plainly:
- I took no shots of my own and ran nothing (no Unity here). All 32 shots, `interiors.txt` and `verify.txt` carry one time stamp, so this is one run of the current build. `verify.txt` ends `RESULT: PASS`. "973 of 973 simulation tests pass, no console errors except a Unity CDN timeout" is the build machine's report, passed to me, not something I checked.
- Nobody has shown a walk to the anchors or a local on a seat. There is no set after dark; that is carried to stage 2 as instructed.
- Measurements are worked out by me from the code, in the room's own terms: **x** from the bar-side wall (0) to the stair-side wall (15.5 m), **z** from the room's back wall (0) to the inside of the street wall (9.2 m).
- By the owner's choice ("fix the layout, keep the look") the materials, the street front, the window pictures and the lamps were kept and lowered no score. The roof chimney belongs to the street-front job. Which anchor the game sends a local to is game code outside this job.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A double-fronted saloon you can read from the shots alone: bar and full back bar down the side wall, way in round the street end, flap at the back end, booths on the middle wall, pool room through a wide opening on a post, stair strip, service strip. The bar room is still a 9 m square, the "wall between two units" is 0.1 m, and the house has one toilet door |
| One building | 4 | Front and room cut from one list and agree in every shot; the recess outside is the glass-block box inside; the steel door lands in the stair strip; the lettering is under the right windows. The long windows have no reveal, and the cigarette machine stands across nearly half the glass block |
| Built in | 4 | Bar with elbow, arm rail and foot rail, 5.25 m back bar with cornice, panelling and rail on every wall, post and header, tin ceiling and beam, entry box, fixed booths, ledge, and now a gas heater with its flue, a lift-up flap and gate, and boxed frames at both back doors. No depth at the windows, no post under a 9 m beam |
| Specific (stage 1 level) | 4 | This bar, not any bar: Dot's stool second from the back between the heater and the jukebox, Hank's the last one by the till, NO CREDIT, "NO TABS - HANK", the PRIVATE door at the dead end of the working side. The two door signs are blank, and OPEN still faces the pool table |
| Light (sources only) | 4 | Three lamps spaced along the bar, one over the booths, one inside the door, one at the pool-room window, the long lamp along the table, neon, television, and the glass block now marked as daylight. Nothing is marked dead |
| Works in play | 4 | Nine anchors, all reachable, eight of nine cameras clear, the door view is the whole bar, the customer stands in a real gap in the stools facing the bartender with nothing between, every seat anchor is on a seat. But five anchors sit inside loose furniture and none has been walked, and a tap tower stands dead ahead of the stool beside Dot's |
| Serves the game | 4 | The places the files ask for now exist by name: Dot's stool and the one beside it, Hank's stool by the till, a booth with two facing benches, the pool table, a heater to sit by. No place yet at the corner of the bar or in a window booth |
| **Average** | **4.00** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met** | Every score is 4. There is no margin on the average, but each 4 stands on its own: none is a 3 rounded up |
| **Result** | **PASS** | |

Lived in is not scored because it is a stage 2 criterion. Surface finish, small dressing, lighting mood and night shots are listed at the end as carry-overs and lowered no score.

## What it reads as having been built as

My note, written from the shots and `interiors.txt` alone, before any document or code:

*"A two-storey brick walk-up, ground floor closed in behind pale painted board over a green base: THE MILLRACE, with a BAR blade sign. From the street, left to right: a grey steel door with a notice, a long round-ended blacked window full of beer signs with POOL - DARTS lettered under it, a green door set back between white glass-block cheeks under a small shingled awning, an unpainted sheet of board, a second long window with COLD BEER TO GO under it, and something pale at the far end behind a van. Fire escape over that end. Inside, a dark bar in two rooms under one pressed-tin ceiling. You come in at the middle of the street wall through a box of glass block. The bar runs down the far end wall, long, with a wall of bottles behind it its whole length, a television up in the back corner and a brown door beside it; the back end of the bar is closed to the wall by a lower flap. Five red stools with a gap in them. In the street corner beyond the bar a red machine and a glass-block window. On the back wall a dark heater with a black flue up to the ceiling, a jukebox, an arcade game, a blue COLD BEER neon, and in the corner a second door with a plate over it. High-backed booths stand on the wall opposite the bar and under the street window, two loose tables with chairs on the floor between. Past a post, through a wide opening by the door, a narrower second room: a pool table lengthways under a long lamp, a drinks ledge with two stools, a dartboard, a chalked price board, a trophy shelf, a cue rack in an alcove, a second arcade game."*

*"What looks wrong: an OPEN neon hangs inside the pool room facing the table. From the stool next to the one near the back, a black tap tower is straight in front of me. The seated shots at the bar look at the bar's front panel, not over it. The pool table's legs are torn. The dividing wall is paper thin where it ends at the post. The long windows are flat pictures with no depth. The plates on both inside doors are blank. Every lamp is the same lamp. The back walls are paler than the side walls. The red machine half hides the glass block."*

Against the reading: it says a double-fronted saloon of about 1910 with a broad bar room, a second room that became the pool room, toilets and stock behind the back wall, and a stair strip behind the steel door. I read all of it unprompted except the service strip, which the room shows only as two doors. The sizes in the code agree with the reading to 0.1 m (bar room 9.05 m, pool room 4.85 m widening to 6.35 m, bar 5.6 m, opening 3.4 m). One number is off: the reading says the bar stands 1.7 m off the back bar; it is 1.6 m top to top and 1.47 m at the sink.

Beside the reference (`bar_broadalbin_hotel.jpg`): the long bar on the wall with the back bar behind it, the tin ceiling with the dropped beam, the pictures over the tables on the far wall and the blue neon on pale plaster are all recognisably that photograph. The working aisle is wider than the photograph's, for a reason the reading gives. The room is broader than the photograph's. The reading no longer claims otherwise.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes.** With the stools, loose tables, pool table, games, jukebox and cigarette machine gone, this is left:
- two rooms, 9.05 m and 4.85 m wide and 9.2 m deep, joined at the street end by an opening hung on a post under a header;
- the pool room stepping out to 6.35 m behind a walled stair strip, which is why there is a steel door on the street;
- a back wall 2.3 m short of the back of the building, with a framed toilet door in the pocket behind the last booth and a framed PRIVATE door at the dead end of the working side;
- the entry standing 0.85 m into the room as a box with glass-block cheeks;
- a 5.6 m bar with an elbow, arm rail and foot rail, closed to the back wall by a flap and gate, standing off a 5.25 m back bar under a cornice;
- booths fixed to the middle wall and under both street windows;
- a gas heater on the back wall with its flue up through the tin;
- panelling to 1.15 m with a rail on every wall, a pressed-tin ceiling at 2.95 m, a boxed beam across the bar room;
- the drinks ledge, the cue rack, the trophy shelf, the coat hooks.

You would know it was a saloon, which side the bartender worked, how he got there, where the regulars sat, how it was heated, and that the second room was once something else. A builder could have built it. The first version failed this test at the bar itself; the second passed it without heat and with the bar open at both ends; both are now answered.

What the test still exposes:
- **The middle wall is 0.1 m thick,** for a wall said to stand between two shop units under an upper floor. Its end is on show at the opening.
- **The long windows have no depth.** A picture 0.5 cm off the inside face of a 0.25 m wall, with no reveal, jamb or sill.
- **The beam** spans 9.05 m with no post.
- **The back of house** is two framed pictures of doors and one toilet door for the house. For a base, with the reading listing it as a known limit, that is acceptable. It is the first thing I would build next.
- **The bar room is square.** The plan and the furniture now make sense of it, but empty it is 9 m by 9 m.

## Checks

Openings in the street wall, both sides from `BarOpenings` (building 16 m wide, door at the middle, room inside 0.25 m walls):

| Opening | x in the room | Sill to head | Outside | Inside |
| --- | --- | --- | --- | --- |
| Glass block | 0.25 to 1.65 m | 0.9 to 2.5 m | Block panel | Same hole, with a daylight fixture. The cigarette machine stands across 0.1 to 0.9 m |
| Long window, bar room | 2.6 to 5.4 m | 1.18 to 2.46 m | `win_bar_2`, COLD BEER TO GO under it | Same hole, `win_bar_in` |
| Entry | 6.8 to 8.7 m | 0 to 2.5 m | Door set back 0.85 m | The same recess, as a box (`extra_back_to_door.jpg`) |
| Long window, pool room | 10.0 to 12.85 m | 1.22 to 2.5 m | `win_bar_1`, POOL - DARTS under it | Same hole, `win_bar_in` |
| Steel door | 14.3 to 15.25 m | 0 to 2.1 m | Steel door | Not in the room: inside the stair strip (14.1 to 15.5 m) |

Anchors (all nine, and `bar_door`, "reachable" in `verify.txt`; cameras from `interiors.txt`):

| Anchor | Where (x, z) | What is there | Camera |
| --- | --- | --- | --- |
| `bar_inside` | 7.15, 6.1 | 2.25 m in from the entry box, turned to the bar, 0.9 m off the first booth | Clear |
| `bar` | 1.7, 4.86 | Behind the bar, 1.1 m off the back bar, facing `bar_counter` 1.8 m away | Pulled in to 1.61 m (was 1.35 m) |
| `bar_counter` | 3.5, 4.86 | In the gap where the fifth stool is left out, 0.58 m off the arm rail, stools 0.82 and 0.85 m either side | Clear |
| `bar_stool` | 3.26, 2.43 | On the second stool from the back | Clear |
| `bar_stool_next` | 3.56, 3.17 | On the third stool, the one pulled out | Clear |
| `bar_till` | 3.26, 5.71 | On the last stool, 0.29 m along from the register | Clear |
| `bar_booth` | 8.35, 5.09 | On the street-side bench of the first booth, facing across the table | Clear |
| `bar_booth_across` | 8.35, 3.71 | On the bench opposite, 1.38 m away, facing back | Clear |
| `bar_pool` | 11.4, 5.95 | 0.95 m off the street end of the table | Clear |

Routes, narrowest found: 1.34 m between the pushed-back chair of the second loose table and the window booth (the line from the door to the bar), 1.47 m between the stools and the first loose table, 1.65 m between the loose tables and the booths, 1.9 m round the street end of the bar, 1.47 m past the sink, 3.26 m through the opening, 1.4 m and 1.7 m either side of the pool table. Nothing under 0.9 m.

Hard checks:

| Check | Result |
| --- | --- |
| `reading.md` exists and names the plan it follows | Pass |
| Every window and door matches the exterior | Pass, by construction and in the shots |
| The room fits inside the exterior with real wall thickness | Pass for the shell (0.25 m). The inside wall is 0.1 m |
| Every named anchor present and reachable; routes at least 0.9 m | Pass in `verify.txt`. Five of the nine are on loose furniture, which the bake leaves out (defect 1) |
| Camera does not pass through walls or furniture | Pass at the anchors (eight clear, one pulled in, none through). On a walk: not shown |
| At least five built-in elements | Pass (the reading lists twelve; I can see ten in the shots) |
| At least two time layers | Pass (three read in the shots) |
| Light sources marked and agreed | Pass: six lamps, the pool lamp, the glass block. The room has its own mood in `daylight.json` |
| No console errors; simulation tests pass | Pass as reported from the build machine. Not re-run by me |

## Earlier defects, one by one

From `bar-3.md` and `bar-4.md` (which between them carry everything still open from `bar-1.md` and `bar-2.md`):

| Defect | Now |
| --- | --- |
| A stool stands on `bar_counter` (bar-3 #1, bar-4 #2) | **Fixed.** The fifth stool is left out and the anchor stands in its gap, 0.58 m off the rail. `1200_bar_counter_ots.jpg`, `1200_bar_counter_stand.jpg` |
| Stool and booth anchors are not seats; no place for Hank; one stool anchor only (bar-1 #6, bar-3 #2, bar-4 #1) | **Fixed.** `bar_stool`, `bar_stool_next` and `bar_till` are each on a stool top to within 1 cm; `bar_booth` and `bar_booth_across` are on the two benches, facing. See defect 1 for what this leaves |
| No heat (all four) | **Fixed.** Gas heater on the back wall at x 3.0 to 3.9 with a flue to the ceiling, beside Dot's end of the bar. `1200_bar_stool_ots.jpg`, `1200_bar_inside_stand.jpg` |
| Chimney with no breast (bar-1 #9, bar-3 #3, bar-4 #8) | **Not fixed.** Belongs to the street-front job; listed in the reading as a known limit. Not scored here |
| Doors and windows have no depth (bar-1 #12, bar-3 #4, bar-4 #5, #10) | **Half.** Both back doors now sit in boxed frames 0.125 m deep. They are still pictures, the toilets are still one door, both plates are blank. The windows are unchanged |
| The darts cannot be thrown (bar-3 #5, bar-4 #4) | **Fixed.** Kegs and case are in the corner against the stair-strip wall (x 15.2, z 2.1 to 2.6), 0.6 m clear of the lane to the board at x 14.4 |
| Middle wall 0.1 m (bar-1 #12, bar-3 #6, bar-4 #10) | **Not fixed** |
| The bar is open at its back end (bar-3 #7, bar-4 #6) | **Fixed.** Lift-up flap, gate and hinge from the bar's end to the back wall. `1200_bar_counter_ots.jpg`, `1200_bar_stool_ots.jpg`. The reading agrees; one code comment does not (defect 9) |
| Cigarette machine over the glass block (bar-3 #8) | **Not fixed.** Now a declared limit in the reading |
| Bartender's camera pulled in to 1.35 m (bar-3 #9) | **Eased** to 1.61 m. `1200_bar_ots.jpg` reads well |
| Nothing dead; glass block not daylight; OPEN faces the pool table (bar-3 #10, bar-4 #9, #12) | **One of three.** The glass block has a `window` fixture. Nothing is dead (lamps kept on purpose). OPEN has not moved |
| Arrival camera sits in the opening (bar-3 #11) | **Eased.** `bar_inside` moved 0.6 m toward the bar. A booth back still fills the left edge of `1200_bar_inside_ots.jpg` |
| Evidence: mixed runs, no view back at the door (bar-3 #12) | **Fixed** for the day set: one run, with `extra_back_to_door.jpg` and `extra_pool_room.jpg`. No walk |
| A fixed booth declared loose (bar-4 #3) | **Still loose,** now for a second reason: its benches carry anchors. See defect 1 |
| Leftover 0.55 m bench in the alcove (bar-4 #13) | **Gone.** The box there is now the case on the kegs |
| Beam with no post (bar-2 #13, bar-4 #11) | **Not fixed** |
| Both long windows one picture inside (bar-2 #11) | Kept with the look. Carried to stage 2 |
| Street door 1.4 m wide (bar-1 #13) | Shared constant. For the lead |

## Defects, ranked

None of these fails a gate. Defects 1 and 2 should be settled before stage 2 dresses the bar top and the booth.

1. **Five anchors sit inside loose furniture, and nobody has been shown reaching one.** `bar_stool`, `bar_stool_next` and `bar_till` are at the centres of `LooseProp` stools (`Bar(Room r)`, the three anchor lines after `_inside`). `bar_booth` and `bar_booth_across` are in the middle of the first booth on the middle wall (x 7.72 to 8.97, z 3.45 to 5.35), which is built inside `r.Loose(...)`. Loose pieces are left out of the NavMesh bake but keep their collider and a non-carving obstacle (`HomeFurniture`). So `verify.txt` says "reachable" because the bake cannot see the furniture, while a 1 m walking agent and the player's own body are both stopped by it. A fixed, wall-hung booth with 1.47 m backs is also not loose furniture; the reading lists it under "built in" and under loose furniture in the same document. Putting anchors on seats is what both earlier evaluators asked for and is right. What is missing is proof. Fix: (a) in this file, replace the comment on the `r.Loose(() => BarBooth(...))` line, which still gives the old reason ("the lamp inside the door and this booth closed the way into the bar room"), with the real one, and say in the reading that these five are seat anchors a body cannot walk onto; (b) for the lead, since it is game code: a local due at a seat anchor needs to be placed on it, not walked into it; (c) before stage 2, one capture of a local at each of the five.
2. **A tap tower stands dead ahead of the stool beside Dot's.** The first tower is at `tapZ = midZ - 1.3f`, which is z 3.3; `bar_stool_next` is at z 3.17. The tower is 0.44 m wide and its handles reach 1.58 m, about 1 m in front of the face. This is the stool Dot's fortnight puts the player on. Shot: `1200_bar_stool_next_stand.jpg` (the tower is the centre of the frame). The bartender at `bar` is still in view, 42 degrees to the right, so it does not block a conversation; it blocks the view the player will have most. Fix: `tapZ = midZ - 1.0f` and the second tower at `tapZ - 1.65f`, which puts them at z 3.6 and 1.95, between the third and fourth stools and between the first and second. The line between `bar` and `bar_counter` (z 4.86) stays clear by 1.0 m.
3. **The middle wall is 0.1 m thick.** `r.Box("wall_smoke", wx, 0, z0, wx + 0.1f, ceil, wz)` and the post and header after it. Shots: `1200_bar_booth_ots.jpg` (the wall's end beside the pool table), `1200_bar_pool_ots.jpg` (right). Fix: 0.25 m, taken from the pool room (`wx` to `wx + 0.25f`, `px0 = wx + 0.25f`, post and header to match). The pool table re-centres itself and keeps 1.35 m on the ledge side.
4. **The long windows have no reveal.** `mb.PanelBack("win_bar_in", ..., r.Z1 - 0.005f)`, twice. Shots: `extra_back_to_door.jpg`, `1200_bar_booth_across_stand.jpg`. Fix: keep the picture, set it back 0.15 m to the glass line, box the jambs and head, and put a sill board at 1.18 m and 1.22 m.
5. **The cigarette machine covers 0.65 m of the 1.4 m glass block,** the one opening that passes daylight and now has a fixture behind it. `r.Prop("vending", r.X0 + 0.5f, r.Z1 - 0.65f, 90)`. Shots: `1200_bar_counter_ots.jpg`, `1200_bar_till_ots.jpg`. Fix: stand it on the back wall under the COLD BEER neon at x 4.5 (`r.X0 + 4.5f, z0 + 0.45f`, yaw 0) and move the jukebox 0.2 m to x 5.7.
6. **OPEN faces the pool table.** `neon_open` and its haze on the pool-room face of the middle wall, z 3.2 to 4.2. Shots: `1200_bar_pool_ots.jpg`, `1200_bar_pool_stand.jpg`, `extra_pool_room.jpg`. Fix: hang it on the inside of the glass block, or change the picture for a beer sign. Position, not look.
7. **The back of house is still two pictures, and the plates are blank.** PRIVATE (back wall, x 0.68 to 1.72) and the toilets (back wall, x 7.78 to 8.82). Shots: `1200_bar_stool_ots.jpg`, `1200_bar_booth_stand.jpg`. Fix: a `HangDoor` leaf in each frame, a second toilet door or one plate that says both, and lettering that can be read. The lettering can wait for stage 2.
8. **The beam has no post.** `r.Box("ceiling_tin", r.X0, ceil - 0.3f, midZ - 0.14f, wx, ceil, midZ + 0.14f)`, 9.05 m clear. Fix: one iron column under it at x 5.65 (`bx + 3.15f`), in line with the two loose tables and out of the 1.47 m aisle along the stools, with the second loose table moved 0.2 m toward the street.
9. **Text that no longer matches.** The file's header comment ("tables along the far wall"); "you get behind it round either end" above the bar; "one is right out in the aisle" above the stools (the 0.62 nudge is the stool that is left out; the most any stool is out is 0.24 m); the reading's "1.7 m off the back bar" (1.6 m). Fix the words.
10. **Two places the files name have no anchor.** "The corner of the bar" and "the end of the bar" (hank's file, two regulars) and a booth by the window. Fix: `bar_corner`, standing at the elbow at about x 3.4, z 6.9, facing the bar. The window booth can wait until booths can be sat in (defect 1).
11. **The seated shots at the stools are not a stool's view.** The rig takes "seat" at 1.15 m everywhere; the bar top is at 1.12 m and a stool seat at 0.78 m, so `1200_bar_stool_seat.jpg`, `1200_bar_stool_next_seat.jpg`, `1200_bar_till_seat.jpg` and `1200_bar_counter_seat.jpg` show the bar's front panel. The standing shots at 1.6 m are nearer the truth and they read. For the lead: the rig is shared, and a stool anchor wants about 1.45 m.

For the street-front job, not scored here: the roof stack stands over x 12.35 to 13.05, z 4.75 to 5.45, which is open pool-room floor off the street corner of the table.

Credit where it is due:
- Everything the last two evaluations put on their lists to pass that belonged to this file was done: seats, the stool off the anchor, the dart lane, heat, the flap, frames at the doors, one clean run of shots with a view back at the door.
- The stool row is the best decision in the room. Dot is second from the back, between the ticking heater and the jukebox she feeds, with a pulled-out stool beside her for the player; Hank is last, by the till, where he sees the door; the customer who is only passing through stands in the gap between them. That is three files turned into a plan.
- `1200_bar_inside_stand.jpg` is the first view a bar should give: the whole bar, the back bar, the television, the PRIVATE door, a table and chairs in the foreground.
- `1200_bar_ots.jpg` gives whoever wakes behind the bar the whole house at a glance: the door, both rooms, every booth.
- One list of openings for both sides of the wall, and the entry box, remain the model for keeping outside and inside one building.
- The flap and gate close the working side honestly, and are a built-in thing no furniture could stand for.

## Why this passes

The three gated criteria were held at 3 in the first round by layout faults, and at a bare 4 in the second by a stool on the main conversation, anchors that were not seats, no heat, an open back end and a blocked dart lane. Those are gone. What is left is depth at the windows and the middle wall, a machine in front of a window, a sign facing the wrong way, and one thing that is not the room's to prove alone: that a body can be put on a seat. None of it needs the plan to change, and none of it would be made worse by dressing, provided defects 1 and 2 are settled first.

I looked for a criterion that should be a 3 and did not find one. *Works in play* is the nearest: it would be a 3 if `verify.txt` did not show all nine anchors reachable, or if the customer's place at the bar were still obstructed. I looked for a 5 as well. *Serves the game* is the nearest, and it stays at 4 because nothing in play uses these places yet.

## Carry-overs for stage 2 (not scored)

- No shots after dark, and no busiest or emptiest hour.
- The seated shots at the bar and behind it are very dark (`1200_bar_seat.jpg`, `1200_bar_counter_seat.jpg`, `1200_bar_stool_seat.jpg`).
- Tap towers, bottles and glasses are blocks, cones and prisms; from the stools a tower is a black box with three coloured bricks on it (`1200_bar_stool_stand.jpg`).
- The pool table mesh is torn at its legs and corners (`1200_bar_pool_seat.jpg`, `1200_bar_pool_stand.jpg`); a `prop.md` matter.
- The cigarette machine is a red soft-drink machine.
- The back walls of both rooms are paler and flatter than the side walls (`1200_bar_inside_stand.jpg`, `1200_bar_pool_stand.jpg`).
- The cap of the first booth's back burns orange under its lamp (`1200_bar_booth_ots.jpg`, `1200_bar_booth_across_ots.jpg`).
- Every lamp is the same fitting at the same brightness, none is dead, and the glow cards read as flat discs from the side (`1200_bar_ots.jpg`). The bar room has five lit lamps against the playbook's one to four.
- No mirror reads in the back bar; nothing of Dot at her stool; no ledger, licence or Coke and lime of Hank's.
- A bottle stands on the bar top on the line between `bar` and `bar_counter` (`1200_bar_stand.jpg`, centre). It is below the face, but dressing should keep that line clear.
- On the far wall of the alcove the cue tips and the neon overlap; on the back wall the calendar runs into the neon's glow.
- Inside, both long windows are the same picture.
- The locals' schedules still name only `bar`. The other eight anchors do nothing until the data uses them.
