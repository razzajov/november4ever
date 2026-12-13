# The Millrace (bar): base interior evaluation 1 (stage 1)

Evaluator: independent, did not build it. Evidence, in the order used: the 19 shots at 12:00 in `Docs/Interiors/bar/` and `interiors.txt` (looked at before anything else), then the playbook (stage 1), `EVALUATION.md`, `README.md`, `Docs/Architecture/bar/reading.md`, `MillraceFront`, `BarOpenings`, `Bar(Room r)`, `BarBooth` and `BarTable` in `Assets/Town/Runtime/MillraceFront.cs`, `Room` in `BuildingInteriors.cs`, the prop sizes in `PropBuilder.cs`, the bar's lot in `harlan_mills.json`, the `bar` mood in `daylight.json`, the bar lines of `Docs/Interiors/base/verify.txt`, and the files for hank, nadia and dot.

Limits of this evaluation, stated plainly:
- I did not take my own shots. I judged the delivered 12:00 set. There are no shots after dark, and none that look back at the door from inside the room.
- I did not run Unity or the simulation tests, so "no console errors; simulation tests pass" is **not checked**.
- `verify.txt` gives reachability only. Route widths below are worked out by me from the code, with the room at 15.5 m by 9.2 m inside (walls 0.25 m, lot 16 m by 12 m, door at the middle).

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | **3** | A believable two-room bar, but not the "long narrow saloon" the reading names: the bar room is 9.65 m by 9.2 m, nearly square, with a 3.8 m bar floating 2.85 m off its wall and a bare floor 5 m wide down the middle. The back of house is one painted door |
| One building | 4 | The room and the street front cut from one list, and the shots agree: window, recessed door, window, glass block at the cigarette-machine corner, steel door to a walled stair strip. A roof chimney comes down through the pool room with no breast, and the "POOL - DARTS" lettering is under the wrong window |
| Built in | 4 | Bar with arm and foot rail, back bar, fixed booths, panelling and rail round every wall, the middle wall with post and beam, tin ceiling with boxed beam, the entry box with glass-block cheeks, the drinks ledge. No heat of any kind, no frames or reveals to windows or the toilet door, no pipes, and the back bar is 2.35 m of bookcase on a 9 m wall |
| Specific (stage 1 level) | 4 | A mill-town workingmen's bar and not just any bar: the Harlan Paper photograph, Corbin Lager, the league picture and trophies, "no credit", the cigarette machine. Hank's stool by the till and the heater his file names are not there |
| Light (sources only) | 4 | Lamps, pool lamp, neon, television and the glass block are all placed and read in the shots. Two of the three bar lamps hang 0.4 m apart, nothing is dead, and the back bar has no light of its own |
| Works in play | **3** | Every anchor is reachable and every route is over 0.9 m, but the camera on arrival is pulled in to 0.57 m, the first view from the door does not show the bar, a tap tower stands exactly between the bartender and the customer, and nobody at a stool or booth anchor is actually on a seat |
| Serves the game | **3** | Sets the mood well. It does not yet give the story its places: no stool by the till for Hank, no back room, the stool anchor is behind the stools, and every schedule still sends people to `bar`, behind the counter |
| **Average** | **3.57** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | A real plan is 3, works in play is 3, and the average is under 4 |
| **Result** | **FAIL** | |

Lived in is not scored because it is a stage 2 criterion. Surface finish, small dressing and lighting mood are listed at the end as carry-overs and did not lower any score.

## What it reads as having been built as

My note, written from the shots alone before reading any document:

*"A two-storey brick corner block, ground floor closed in with painted board, flats over it with a fire escape. From the street, left to right: a steel side door, a long blacked window full of beer signs, a recessed green door between white glass-block cheeks under a small awning, an unpainted board, a second long blacked window, and something pale at the far right behind the van. Inside it is a dive bar in two rooms. The door lets you into the larger room about a third of the way along its front. Straight ahead is a wide bare floor and, 9 m away, the back wall with a jukebox, an arcade game and one brown door with a sign over it, which I take to be the toilets or the back way. The bar is off to the right, short, standing well out from the end wall, with a small bottle shelf and a television behind it and a cigarette machine and a glass-block window in the front corner. On the left a thin wall with a post and a beam over a wide opening divides off a narrower pool room: pool table, cue rack, darts, a round table. Booths stand along the dividing wall and under the front window. Pressed-tin ceiling at one height with one beam.*

*What looks wrong: the middle of the big room is empty; from the door you look at a jukebox, not at the bar; two ceiling lamps hang almost touching beside the beam; from behind the bar a black block fills the middle of the view; the back wall and the pool room's dart wall are a paler, flatter surface than the other walls; the stools at the bar overlap; the pool table's far end looks jammed against a wall and its mesh is torn at the corners; I can find only one inside door for a whole bar; and the outside says 'POOL - DARTS' under the right-hand window while the pool room is on the left."*

Against the reading: the two-room arrangement, the recessed entry, the service strip behind the back wall and the stair strip behind the steel door are all there and I read most of them unprompted. What I did not read, and what the shots do not show, is "the long narrow saloon, doubled". A saloon of that type is a narrow room with the bar running most of its length. This is a square room with a short bar in one corner of it.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, it is still a bar. It is not yet a room whose plan tells you what the building was.**

With the stools, pool table, round table, games, jukebox and cigarette machine gone, these stay, and together they still say "old bar":
- the bar itself with its rails, and the back bar;
- the booths fixed to the middle wall and under both windows;
- waist-high panelling and rail on every wall;
- the middle wall, its post and the beam over the 3.4 m opening;
- the pressed-tin ceiling and the boxed beam;
- the entry, a glass-block box standing 0.85 m into the room;
- the glass-block panel, the two blacked windows, the drinks ledge, the cue rack.

What the test exposes:
- The bar room's floor is already empty with the furniture in. Between the arm rail and the booth ends there are 5.05 m of bare boards, 9 m deep (`1200_bar_inside_stand.jpg`, `1200_bar_inside_ots.jpg`). Remove the furniture and nothing changes there.
- The bar is a 3.8 m counter in a 9.2 m room, 2.85 m out from the side wall, with a 2.0 m working aisle behind it. A working bar aisle is about 0.9 m. It reads as a counter placed in a box, not a bar the room was built round.
- The back bar, which should be the room's centrepiece, is 2.35 m long and looks like a bookcase in the middle of a long dark wall (`1200_bar_counter_ots.jpg`, `1200_bar_stool_ots.jpg`). The reading says "a cabinet along the wall, shelves against a mirror". There is no mirror.
- The whole back of house is a flat wall with a picture of a door on it. No second toilet door, no way from behind the bar to the stock, no rear door. Hank's file has him "in the back room of the Millrace with the ledger and the deliveries".
- The ceiling is one height everywhere apart from the two beams.
- A bar in permanent November has no radiator, stove, heater or pipe anywhere. Hank's file: "the heater ticking".

## Defects, ranked

1. **A tap tower stands exactly between the bartender and the customer.** `bar` and `bar_counter` are both at the middle of the room's depth (`midZ`), and the first tap tower is built at `tapZ = midZ`: a black box 0.44 m wide reaching 1.42 m, handles to 1.58 m. This is the main conversation in the place. Shots: `1200_bar_stand.jpg` (the box fills the centre), `1200_bar_seat.jpg` (the view is only the box, the register and the counter edge), `1200_bar_counter_stand.jpg` (the tower is dead centre where the bartender's chest would be). Fix: move the taps off the line between the two anchors, toward the back end, or move both anchors 1 m toward the street.
2. **The first view from the door does not show the bar.** `bar_inside` faces straight back (0). The bartender's place is about 60 degrees to the right, out of frame. The view is bare floor, a booth back, the arcade game and the jukebox (`1200_bar_inside_stand.jpg`, `1200_bar_inside_seat.jpg`). The playbook's rule is that the first view shows the most important thing in the room. Fix: either turn the arrival to face the bar, or better, re-plan so the bar runs down the wall ahead of the door (see defect 4).
3. **The arrival camera is jammed.** `bar_inside` is 0.75 m inside the door, so the camera is pulled in to 0.57 m by the door leaf (`interiors.txt`; `1200_bar_inside_ots.jpg` is nearly first person). Two more of the six are pulled in: `bar` to 1.71 m by the shell and `bar_pool` to 1.22 m (anchor 0.9 m from the drinks ledge). Fix: move `bar_inside` at least 2.2 m in from the door, clear of the leaf; move `bar_pool` to the open side of the table.
4. **The plan is not the plan the reading names.** The bar room is 9.65 m wide by 9.2 m deep. The bar is 3.8 m long (the reading admits "short for a room this size"), stands 2.85 m off the side wall, and leaves a floor 5.05 m wide between it and the booths. Fix, in the plan and not with furniture: run the bar down most of the side wall (6 m or more of a 9.2 m wall), bring it to about 1.5 m off that wall with a full-length back bar and mirror, and either narrow the bar room by moving the middle wall or put fixed things on the floor that a real bar would have (a second row of booths or tables, a stove, a column under the beam).
5. **The back of house is a painted door.** One `door_flat` picture 0.9 m wide in a 2.5 cm trim, flat on the back wall, stands for toilets, stock and deliveries (`1200_bar_inside_stand.jpg`, back wall). No frame depth, no second toilet door, no service door near the bar, no rear exit in a 15 m strip. Fix: at least a framed recess with two toilet doors, and a staff door at the bar end of the back wall that Hank's "back room" schedule can use. It does not have to be enterable.
6. **Nobody sits where the file says they sit.** `bar_stool` is 0.6 m behind the row of stools and 0.7 m from the nearest one, so Dot "on the same stool" is in the aisle (`1200_bar_stool_seat.jpg` shows stool tops in front of the seated camera). `bar_booth` is in the aisle at the open end of the booth, facing the wall, on the line of the front door (`1200_bar_booth_stand.jpg`: a table and a picture, no bench you could be on). Hank's "stool by the till" does not exist: the register is on the bar with nothing on the working side. Fix: put the stool anchor on a stool, a booth anchor on a bench facing across the table with a second anchor opposite, and a stool and anchor for Hank at the till end.
7. **The pool table cannot be used.** The prop is 2.6 m by 1.45 m with its long side along x, so it lies across the 4.25 m room, not "front to back" as the comment says. Its far end is under 0.2 m from the stair wall and its near end is 1.1 m from the ledge; the round table's chair is about 0.5 m from its street side (`1200_bar_pool_stand.jpg`, `1200_bar_pool_ots.jpg`). A cue needs about 1.4 m. Fix: turn it 90 degrees, or move it back into the part of the room that widens behind the stair.
8. **Two bar lamps hang 0.4 m apart, beside the beam.** The second and third lamps are at `midZ + 0.2` and `bz1 - 0.6`, which is 0.4 m apart now that the bar is short, and the second is 6 cm clear of the boxed beam with its glow clipping it (`1200_bar_ots.jpg` top centre, `1200_bar_counter_ots.jpg`, `1200_bar_stool_ots.jpg`). Fix: space the three evenly along the bar, or drop one. While there: give the back bar its own light, and mark one fitting dead.
9. **A chimney with nothing under it.** The front builds a brick stack on the roof 2.7 to 3.4 m in from the steel-door end and 4.0 to 4.7 m back from the front. Below that point is open floor in the pool room, between the pool table and the round table. No breast, no blocked fireplace, no flue. Fix: build the breast in the pool room (it is also the missing heat and a time layer), or move the stack over the middle wall.
10. **The lettering is under the wrong window.** "POOL - DARTS" (`ghost_bar_2`) is painted under the bar-room window and "COLD BEER TO GO" (`ghost_bar_1`) under the pool-room window (`1200_bar_front.jpg`). Swap them.
11. **Two stools overlap, and one booth is missing.** The second and third stools from the back end are 0.45 m apart centre to centre at 0.38 m wide (`1200_bar_counter_ots.jpg`, `1200_bar_stool_ots.jpg`). The code and its comment promise three booths on the middle wall; the loop breaks after two, leaving 1.4 m of wall before the toilet door (`1200_bar_booth_ots.jpg`).
12. **Windows and the toilet door have no frames inside.** The long windows are pictures flush with the plaster in a 0.25 m wall: no reveal, no sill, no frame (`1200_bar_ots.jpg` left, `1200_bar_booth_ots.jpg` left). The middle wall, said to be the wall between two shop units under a second storey, is 0.1 m thick.
13. **The street door is 1.4 m wide** (the shared `DoorWidth`), against the playbook's 0.75 to 0.9 m. Shared constant, so a note for the lead and not this job's alone.

Credit where it is due:
- One list of openings for both sides is the right way to do it, and it works. Positions, widths and sills are identical by construction, and the shots bear it out.
- The entry is the best thing here: the recess seen from the street is the same glass-block box you walk round inside (`1200_bar_front.jpg` against `1200_bar_ots.jpg`).
- The stair strip behind its own steel door explains the notch in the pool room and where Hank lives.
- All routes are wide enough. Narrowest I could find between a door and an anchor: 1.1 m past the pool table's near end. Round the street end of the bar 1.4 m, round the back end 2.0 m.
- All six anchors plus `bar_door` are "reachable" in `verify.txt`.

## What must change to pass

1. Re-plan the bar room so it is the saloon the reading names: a long bar and full back bar down the side wall, a normal working aisle, and no 5 m bare floor (defect 4). Make the back of house more than one painted door (defect 5).
2. Make the bar conversation and the arrival work: taps off the sight line, the bar in the first view, `bar_inside` clear of the door leaf (defects 1 to 3).
3. Put people on seats: stool, booth and Hank's place by the till (defect 6).
4. Turn or move the pool table, fix the doubled lamp, and give the chimney a breast (defects 7 to 9).
5. Re-shoot, adding a shot that looks back at the door from inside each room, and a set after dark. Run and report the console and simulation checks.

## Carry-overs for stage 2 (not scored here)

- The back wall and the pool room's dart wall read as a paler, flatter surface than the other walls (`1200_bar_inside_stand.jpg`, `1200_bar_pool_stand.jpg`, `1200_bar_counter_ots.jpg` left).
- The pool table mesh is torn at its corners (`1200_bar_pool_seat.jpg`); a `prop.md` matter.
- Tap towers, bottles and glasses are plain blocks and prisms; the cigarette machine is a red soft-drink machine.
- No mirror in the back bar, no fake licence pinned behind it (Hank's file), nothing of Dot at her stool.
- Every lamp is the same fitting at the same brightness; the wear streaks are evenly spaced.
- The schedules for the locals still name only `bar`. The new anchors do nothing until the data uses them.
