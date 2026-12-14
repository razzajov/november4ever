# Corbin County Annex: base interior evaluation (stage 1), evaluator 4

Tree at 48dc814. Evidence: the 34 shots in `Docs/Interiors/annex/` (12:00 only), `interiors.txt`, `Docs/Architecture/annex/reading.md`, the `Annex`/`AnnexPlan`/`Shell`/`Troffer`/`FrontGlass`/`BackGlass` code in `BuildingInteriors.cs`, the civic front and `BackWall` in `BuildingBuilder.cs`, the `annex` mood in `daylight.json`, and the files of chloe, alicia, may, nadia, vic, dale, walt and sam. I looked at the shots before reading any document.

## Verdicts

Stage 1 asks for the plan, the shell, the built-in fittings, the large furniture, where light comes from, and places for people. Traces of named people and lighting mood belong to stage 2, so "Lived in" is not scored. "Light" is scored only on sources and on being able to see people. "Specific" and "Serves the game" are scored only on whether each local's activity has a place that suits it.

| Criterion | Score | Gate |
| --- | --- | --- |
| A real plan | 4 | needs 4: met |
| One building | 4 | needs 4: met |
| Built in | 4 | |
| Specific (places for these people) | 3 | |
| Light (sources, can see who you talk to) | 3 | |
| Works in play | **3** | needs 4: **not met** |
| Serves the game | 3 | |
| **Average** | **3.43** | needs 4: **not met** |
| Lowest | 3 | nothing below 3: met |

Averaged over only the four core stage-1 rows (plan, one building, built in, works in play), the result is 3.75. That fails as well.

**Result: FAIL.** "Works in play" is below 4 and the average is below 4. The plan and the shell are close to passing. What fails it is the main conversation spot and the first view from the door, along with a few unconvincing fittings.

## What it reads as (written before reading any document)

From the shots alone, this is a small post-war public office, a county or municipal services building. You come into a wide tiled public hall. On one side is a long wooden counter with security glass, and behind it a clerks' office with carpet, steel desks and a wall of filing cabinets. A notice board and a bench of linked chairs are at the back of the hall, with a steel back door to a car park. Off the hall are a small examination room (a couch with a curtain, a desk under the window and a sink run), a glazed officer's room with a radio set and a steel locker, a records room full of shelving behind a heavy open door, and a meeting room with rows of stacking chairs facing one table. From the car park it is a plain two-storey civic block with a dumpster, bollards and a pallet. You can tell what it was built as. The reading's story (1962 county satellite office, with a nurse's room added later) fits what I saw.

Two things I could not read from the shots: the stair (no anchor faces it) and the corridor's purpose. From the hall the corridor looks like a dead-end bay with a chair in it (`1200_annex_stand.jpg`).

## Furniture-out test: "Take out all the furniture. Is it still a real room?"

Mostly yes. With the desks, chairs and cabinets gone you would still have:
- the vestibule screen and its transom;
- the counter built into the hall wall, with its glass, paper slot and staff gates;
- the glazed deputy partition at dado height;
- the concrete vault with its steel door;
- the clinic's sink run and boxed pipes;
- the recessed fountain;
- convectors under sills that match the outside;
- a dog-leg stair;
- a tile ceiling with troffers, some of them dead.

That is a building somebody built for a purpose.

Two rooms are weak:
- **The board room** becomes an empty green box with four windows and a flagpole. Nothing in it is built in: no dais, no fixed board bench, no seal. The board's table is the only sign of its purpose, and it has no chairs for the board.
- **The clerk's office** is 6.6 m x 8.3 m. Without its desks it is a large carpeted rectangle. Only the counter wall and the vault and deputy wall give it structure.

## Defects, ranked

1. **The security glass is milky, so the main conversation happens through fog.** From the public side, everything past the glass is washed out to grey-white haze. The band under the glass (the paper slot) is clear, which shows the haze is the glass material and not distance fog. From Chloe's side the whole hall is just as washed out. Chloe stands 0.7 m behind this pane at the anchor every Annex visit uses, so the player will see her through haze. This fails "you can still see who you are talking to" at the building's most important anchor. Shots: `1200_annex_counter_stand.jpg`, `1200_annex_counter_seat.jpg`, `1200_annex_stand.jpg`, `1200_annex_seat.jpg`.
2. **The first view from the door is blocked.** Two black, full-height uprights stand in the middle of the frame, just inside the vestibule screen. They look like the hooked-back vestibule leaves standing edge-on in the opening instead of folded against the screen. The same leaf (`Leaf_L`) pulls the `annex_inside` camera to 0.08 m. Behind the uprights, the counter is visible on the right, so the most important thing is in view, but only past the obstruction. (`inside_ots` is a known limit and is not counted again here. The obstruction is also in the stand and seat shots.) Shots: `1200_annex_inside_stand.jpg`, `1200_annex_inside_seat.jpg`.
3. **The stair, as coded, cannot be climbed.** The ceiling is 3.1 m and the half landing is at 1.62 m, which leaves 1.48 m of headroom. The well (`wz0 = zl + 3*Run`) only opens three treads up the second flight, so the landing and the first three upper treads (tops at 1.80, 1.98 and 2.16 m) are under solid ceiling. The second flight stops at 2.88 m under that 3.1 m ceiling. A real dog-leg's well opens over the landing and the whole upper flight. No shot shows the stair (known limit), so this is judged from `Annex()` only.
4. **The clinic is not "through the wall" from the counter.** May's file says Chloe works "at the counter in the Annex, through the wall from the clinic." In the build, the clinic is on the far side of the 4.2 m hall and behind the corridor. Chloe's window and the clinic share no wall. A relationship detail in the data is contradicted by the plan. Shots: `1200_annex_stand.jpg`, `1200_annex_waiting_stand.jpg`.
5. **The board room is not set up for a board meeting.** It has one bare table at the far end and no seating behind it for the board. The "county seal" in the code is a notice-board poster, and the flag reads as a stray pole. Sam's beat ("sitting where he can see you") needs a front for the board to sit at. The end seat of every stacking-chair bench also renders as a torn, ragged mesh. Shots: `1200_annex_board_stand.jpg`, `1200_annex_board_seat.jpg`, `1200_annex_board_ots.jpg`.
6. **The vault's deed books read as supermarket stock.** The `books` panel is bright red, teal and orange packaging on retail shelving, not rows of canvas-spined deed volumes. Inside the poured-concrete vault you also see the green office paint and the acoustic tile ceiling, so it reads as a stockroom, not a vault. The steel door reads as a grey slab with strips. The reading mentions a wheel, but the code has none. Shots: `1200_annex_vault_stand.jpg`, `1200_annex_vault_seat.jpg`, `1200_annex_vault_ots.jpg`.
7. **From the hall, the staff gates and the deputy's open door pair look like one broken door.** Through the opening above the waist-high gates, the deputy's door pair (swung open) sits directly over them. From the counter it reads as a half door pair with a second door pair stacked on top. Shots: `1200_annex_counter_ots.jpg`, `1200_annex_ots.jpg`.
8. **Door leaves block the cameras at the deputy's desk and in the board room.** At the deputy's desk, `Leaf_L` pulls the camera in to 1.78 m. In the board room the camera is pulled in to 0.97 m, so the public seat's over-the-shoulder view is cramped. Shots: `1200_annex_deputy_ots.jpg`, `1200_annex_board_ots.jpg`.
9. **The back windows have a doubled glazing bar.** `BackWindows` adds a `metal_dark` mid-bar on the inside plane, and the outside frame has its own transom at a different height, so two bars cross the glass. The `window` light fixture also throws a bright halo on the wall around the deputy's window. Shots: `1200_annex_deputy_seat.jpg`, `1200_annex_deputy_stand.jpg`, `1200_annex_clinic_seat.jpg`.
10. **The 1962 layer does not show in the hall floor.** The reading says asphalt tile. The `lino` renders as bright, clean, modern 30 cm white tiles, so the oldest time layer is invisible where the public walks. The carpet tiles over it in the office and the security glass do show as later layers. Shots: `1200_annex_waiting_stand.jpg`, `1200_annex_inside_stand.jpg`.
11. **Some built-in fittings read as boxes.**
    - The drinking fountain is a grey block at the back door, not a recess.
    - The nurse's beam scale reads as a floor lamp.

    Shots: `1200_annex_back_inside.jpg`, `1200_annex_clinic_ots.jpg`.
12. **The reading's handedness is wrong.** It puts the counter "on the left" and the clerk's windows "on the left" as seen from the street. The building is on the south side of Mill Street, so from the street the office (west) is on the right. The shots agree with the code, not the document. Shot: `1200_annex_inside_stand.jpg`. Document only; not counted against the room.

## What works (why plan and one building get 4)

- **The plan is a real type.** It has a vestibule with an inner screen, a hall straight through on the street door's line to a back door, and a counter in the hall wall with the office behind it. The vault, the glazed deputy room and the vault door all sit on the office's back wall. The board room is at the front with the street windows, and a cross corridor at the back leads to the clinic and the stair. You can tell what the building was built as.
- **Inside and outside agree where they can be checked.**
  - The back windows are shared openings (`BackGlass` is used by both `BackWall` and `Shell`). From the car park you can see the clinic's blue curtain and the deputy's room through the right and left windows. From the deputy's desk you can see the green dumpster and the parked car. The two sills differ (1.0 m and 1.2 m) on both sides. Shots: `1200_annex_back_outside.jpg`, `1200_annex_deputy_stand.jpg`.
  - The front windows come from the same bay calculation as the civic front: 1.5 m glass and a 0.9 m sill. From the board room you see the Wash-O-Mat across Mill Street (`1200_annex_board_ots.jpg`).
  - This could not be checked from the street in, because the `front` shot failed (known limit).
- **Everyone in the brief has a place to be:**
  - Chloe at the counter window;
  - the public side of the counter;
  - Nadia's bench, looking up the hall to the counter;
  - Alicia's desk under the back window, with a glazed partition so the office can see whether she is in;
  - May's desk and the couch;
  - Sam's seat at the back of the board room;
  - the vault door.

## Known limits noted, not penalised again

- Doors are 1.5 to 1.9 m wide (the agent's radius).
- Shots are 12:00 only.
- `annex_front` failed: the camera ended up at the door.
- `annex_car_park` is an outdoor anchor that faces away from the building.
- `annex_inside_ots` is blocked by a door leaf.
- No anchor faces the stair.
