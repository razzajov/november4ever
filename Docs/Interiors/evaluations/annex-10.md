# Corbin County Annex: base interior evaluation 10 (stage 1)

Evaluator: independent, tree at 570c847. I did not take new shots; I judged the ones in the repo.

Evidence, in the order I used it:
1. The 38 shots at 12:00 in `Docs/Interiors/annex/` and the camera notes in `interiors.txt`. I wrote the "reads as" note below before opening any doc.
2. `Docs/playbooks/interior.md` (stage 1), `Docs/playbooks/EVALUATION.md`, `Docs/Architecture/annex/reading.md`.
3. `Annex`, `AnnexPlan`, `AnnexChair`, `AnnexDesk`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass` and `BackGlass` in `Assets/Town/Runtime/BuildingInteriors.cs`, and the civic bays in `BuildingBuilder.cs`.
4. The files for chloe, alicia, may, nadia, vic, dale, walt and sam.

Taken as given, not checked by me: `TownBatch.Verify` passes on this build (every annex anchor on the NavMesh, every door clear, the back door trip ok). The game sends every local to `annex` today; the other anchors are for later.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A double-loaded post-war civic office that I could name from the shots alone. Two small back rooms have 1.7 to 1.9 m pairs of doors, and the hall is a wide white corridor |
| One building | 4 | The back wall is the same inside and out, and the street seen through the front windows is the real street. No shot shows the front from the street, and the stair that explains the upper floor is sealed out of sight |
| Built in | 4 | Counter with glass and slot, vestibule screen with transom, concrete vault, glazed partition, gates, sink run, radiators, sills, troffers. The fountain and the vault door do not read as what they are |
| Specific (stage 1 level) | 4 | A county satellite office, with a clerk's knee space, a deputy's gun locker and radio, a nurse's locked fridge. The deed books look like shop stock |
| Light (sources only) | 4 | Windows, troffers lit and dead, the vault bulb and the desk lamp are all there to see. Two office troffers are dead, not the one the reading states |
| Works in play | **3** | The counter and both desk conversations now work. But the camera behind Alicia is outside the building, the camera behind May is pulled in to 1.17 m, and the patient's chair stands in the clinic doorway |
| Serves the game | 4 | Chloe can see who waits and whether Alicia is in; Dale's letter has a slot to go under; Vic has a chair across Alicia's desk; the board room is set for Sam's bus loop |
| **Average** | **3.86** | |
| **Gate** (4+ on a real plan, one building, works in play; nothing below 3; average 4+) | **Not met** | Works in play is 3, and the average is under 4 |
| **Result** | **FAIL (return)** | Close. One camera fault and a few small fixes away |

Lived in, traces of named people, wear and lighting mood are stage 2. I did not score them or mark anything down for them.

There is no gold example for interiors yet, so there is no comparison.

## What it reads as having been built as

My note from the shots alone, before any doc:

*"A small county or town office from about 1960, built for the purpose. A tiled public hall runs straight from a glazed vestibule at the street door to a steel door at the back. One side is a clerks' office behind a long timber counter with security glass, with a walk-in records vault and a private office behind it. The other side has a meeting room with a board table, an alcove with waiting chairs, and a nurse's exam room. For a moment the vault and the glazed counter made me think of a small bank."*

The reading says a 1962 stone county annex on the double-loaded civic plan. That is the same building. The plan carries it: the vestibule screen (`1200_annex_waiting_stand.jpg`), the hall to the back door (`1200_annex_inside_stand.jpg`), the counter with its glass (`1200_annex_counter_ots.jpg`), the vault off the clerks' office (`1200_annex_vault_ots.jpg`), the board table facing rows of chairs (`1200_annex_board_ots.jpg`).

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, for the building as a whole.** With every loose piece gone you still have:
- the vestibule screen and transom;
- the hall with its recess for the fountain;
- the long counter, its glass, posts and gates;
- the concrete vault with its steel frame and door;
- the deputy's partition, glazed above the dado;
- the clinic's sink run and boxed pipe;
- sills and radiators under four front windows, two back windows, a steel back door;
- the tile ceiling and its troffers.

That is still a county office. Room by room it is weaker:
- **The board room** becomes a carpeted box with two windows and two radiators. Everything that says "board" is furniture.
- **The deputy's room** keeps only the glazed partition, a window and the locker.
- **The clinic** keeps the sink run and the curtain rail. That is enough.
- **The stair** is the building's largest fixed element and nobody can see it. It is behind a full partition and a door that is a flat picture, in a room with no window.

## Hard checks (stage 1)

| Check | Result |
| --- | --- |
| `reading.md` exists and names the real plan | Pass |
| Windows and doors match the exterior | Pass at the back (shots and code). Pass at the front in code only (`FrontGlass` and `BuildingBuilder` both give 1.5 m of glass at a 0.9 m sill). No street shot |
| Fits inside the exterior with real wall thickness | Pass (0.25 m shell; 0.3 m vault walls) |
| Anchors present and reachable, routes 0.9 m | Pass, on the Verify result given to me |
| Camera does not pass through walls or furniture | **Fail** at `annex_deputy` (defect 1) |
| Five built-in elements | Pass |
| Two time layers | Pass (carpet tiles over the office floor, glass added to the counter, inner doors taken off, stair shut) |
| Light sources marked | Pass, with one mismatch (defect 5) |
| No console errors, tests pass | Not checked by me |

## Defects, ranked

1. **The camera behind Alicia is outside the building.** `1200_annex_deputy_ots.jpg` is taken from the car park, looking in through her window. The right half of the frame is the stone back wall and the window's bar cuts across the room. `interiors.txt` calls this "camera clear". It is not clear: the anchor is 1.15 m from the back wall, the camera sits 2 m behind it, and the window opening has nothing to stop it. Fix: give the back window glass a collider so the camera is pulled in, as it is in the clinic. Then check the shot again. Also fix the shot tool so that "clear" cannot mean "outside".

2. **The camera behind May is pulled in to 1.17 m.** Her anchor is also 1.15 m from the back wall. The shot survives (`1200_annex_clinic_ots.jpg`), but the curtain fills the right fifth of the frame and there is no room to spare. Three of the eleven cameras are pulled in (`annex_clinic` 1.17 m, `annex_inside` 1.44 m, `annex_waiting` 1.94 m) and `behind_b` was skipped. Fix: move May's chair and anchor about 0.4 m into the room, and the patient's chair with it (see 3).

3. **The patient's chair stands in the clinic doorway.** It is on the centre line of the door, 1.0 m inside it. Everyone who comes in walks into its back. See `1200_annex_clinic_ots.jpg`, `1200_annex_clinic_stand.jpg`, `1200_annex_clinic_seat.jpg`: the chair sits square between the two open leaves. Walt comes to this door on oxygen. Fix: put the patient's chair to one side of the door line, beside the couch, turned to May.

4. **Pairs of doors on two small rooms.** The deputy's room and the clinic are each about 3.6 m wide and have a 1.9 m and a 1.7 m pair of doors. No builder hangs double doors on a small office or an exam room. The leaves are as wide as the room's furniture (`1200_annex_deputy_seat.jpg`, `1200_annex_deputy_stand.jpg`, `1200_annex_clinic_ots.jpg`, `1200_annex_vault_ots.jpg`). The reading says why: the walking agent is 1 m across. That is a reason, but the player sees the doors, not the agent. Fix: one wide leaf (1.0 to 1.1 m) with a fixed glazed sidelight filling the rest of the opening, or a smaller agent radius indoors. Keep the pair only on the board room, where it is right.

5. **Two office troffers are dead, not one.** The reading says "four in the office, one of them dead". In code the test `x < hc - 4f` is true for both columns, so both front fittings are dead. `1200_annex_counter_seat.jpg` shows two lit panels and two dark ones; `1200_annex_counter_stand.jpg` and `1200_annex_deputy_seat.jpg` show a dark one each. The front half of the clerks' office has no lit fitting. Fix the test or change the reading. One dead is better.

6. **The deed books look like a shop shelf.** The `books` picture is bright red, teal and yellow, and soft. From the office it reads as tins on a market shelf (`1200_annex_vault_ots.jpg`); close up it reads as paperbacks (`1200_annex_vault_seat.jpg`, `1200_annex_vault_stand.jpg`). It is also the brightest thing in the building. Deed books are tall, buff or grey canvas, with a red label. The same picture shows through the office doorway in `1200_annex_inside_ots.jpg`. Fix: a deed-book picture in two dull colours.

7. **The vault is concrete only on the outside.** Inside, the wall above the shelves is the green plaster of the shell and the ceiling is acoustic tile (`1200_annex_vault_seat.jpg`). The door is a thick grey slab with four bars and a block for a handle. The reading promises "its wheel and handle"; there is no wheel. From the counter it reads as a steel cupboard (`1200_annex_counter_stand.jpg`, `1200_annex_counter_seat.jpg`). Fix: concrete on the inside faces and ceiling, and a wheel or a long lever on the door.

8. **The drinking fountain reads as a box on a post.** See `1200_annex_inside_stand.jpg`, `1200_annex_inside_seat.jpg` and `1200_annex_back_inside.jpg`. In the last it is a grey block with a black lid, like a bin. The recess is 0.1 m deep, so it does not read as let into the wall. Fix: a deeper recess, a bowl with a rim, a bubbler, and a tiled or steel back panel.

9. **The beam scale reads as a cross on a slab.** See `1200_annex_clinic_seat.jpg` and `1200_annex_clinic_stand.jpg`, left of the door. The sink run is in the red shop `counter` material and reads as a shop counter (`1200_annex_clinic_patient_seat.jpg`, `1200_annex_clinic_patient_stand.jpg`). Fix: give the scale a platform, a column and a short offset beam with a weight; make the cabinets white or grey.

10. **No shot shows the front of the building or the shut stair.** `1200_annex_front.jpg` is taken from inside the vestibule with a screen post down the middle of the frame. It shows nothing useful. The three `car_park` shots show the diner across the street, not the Annex. No anchor or shot looks at the locked stair door at the end of the corridor, which carries the "shut since the cuts" story. I had to take both from code. Fix: a street camera for the front, and move or add a view that takes in the corridor's east end.

11. **The camera behind Chloe sits over a clerk's desk.** `1200_annex_ots.jpg` has a desk top across the bottom quarter of the frame and a chair back in the corner. This is the one anchor the game uses today. It is clear enough to pass, but the desk at the middle window is on the camera's spot. Fix: move that desk 0.6 m toward the front or back it away another 0.5 m.

12. **The hall floor looks like new white ceramic.** The reading says 1962 asphalt tile. In every hall shot (`1200_annex_inside_stand.jpg`, `1200_annex_waiting_stand.jpg`, `1200_annex_stand.jpg`) the floor is the cleanest, brightest surface in the building. Wear is stage 2, but the material itself is a base choice. Fix: a darker, mottled 9-inch tile in two tones.

13. **Small points.**
    - The reading says "convectors" under the front windows. The code and `1200_annex_board_ots.jpg` show cast-iron column radiators. Pick one; a 1962 building would have convectors.
    - The partitions inside the deputy's room have no skirting (`1200_annex_deputy_visitor_stand.jpg`).
    - `annex_waiting` stands a metre in front of the bench. Nadia "waits on the bench". Add a seated anchor on it later.
    - Chloe is "through the wall" from both Alicia and May in their files. Alicia is through a glazed wall. May is across the hall. Change the plan or the words.

## Credit where it is due

- **The back wall is a model.** `1200_annex_back_outside.jpg` shows Alicia's lamp and open door through the left window and the clinic through the right, with the steel door between them. `1200_annex_back_inside.jpg`, `1200_annex_deputy_visitor_stand.jpg` and `1200_annex_clinic_patient_stand.jpg` show the same yard and houses from inside, at the same sills.
- **The counter is right.** Solid walnut face to the public, knee space, shelf and stools on the clerk's side, glass with a paper slot, posts that frame one window each (`1200_annex_ots.jpg`, `1200_annex_stand.jpg`, `1200_annex_counter_stand.jpg`). Chloe can do her nails under it.
- **The gates read as gates.** Rails and spindles, between posts, with the carpet showing through (`1200_annex_counter_ots.jpg`).
- **Both desk conversations face each other.** Alicia has her back to the window and a chair across the desk, with her screen at one end (`1200_annex_deputy_visitor_ots.jpg`, `1200_annex_deputy_seat.jpg`). May has no desk between her and the patient, and her face is against the wall, not the window (`1200_annex_clinic_patient_seat.jpg`).
- **Sight lines do story work.** From her stool Chloe sees the board room doors, the corridor and the bench (`1200_annex_seat.jpg`). From the office the glazed partition shows whether the deputy is in (`1200_annex_vault_ots.jpg`). From her desk Alicia sees the length of the clerks' office to the street (`1200_annex_deputy_stand.jpg`).
- **The lectern is off the board's centre line** and hides nobody at the table (`1200_annex_board_stand.jpg`, `1200_annex_board_ots.jpg`).
- **Closing the stair behind a locked door is honest.** It is better than a stair that stops at a painted ceiling in view.

## Fixes, in priority order

1. Stop the camera leaving through the deputy's window, and make the shot tool report it. Retake `deputy_ots`.
2. Move May's chair and anchor into the room; move the patient's chair off the door line.
3. Replace the pairs of doors on the deputy's room and the clinic with one wide leaf and a sidelight.
4. Make one office troffer dead, not two, or correct the reading.
5. New deed-book picture; concrete inside the vault; a wheel on the door.
6. Make the fountain, the beam scale and the sink cabinets read as themselves.
7. Add a street shot of the front and a view of the locked stair door.
8. Shift the clerk's desk out of the camera's spot behind Chloe.
9. Darker period floor tile in the hall; settle convectors against radiators; skirting in the deputy's room.

Fixes 1 and 2 alone should lift Works in play to 4, which meets the gate.
