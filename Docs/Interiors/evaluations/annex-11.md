# Corbin County Annex: base interior evaluation 11 (stage 1)

Evaluator: independent, tree at 58997b4.

Evidence, in the order I used it:
1. The 39 shots at 12:00 in `Docs/Interiors/annex/` and the camera notes in `interiors.txt`. I wrote my first read (below) before opening any doc.
2. `Docs/playbooks/interior.md` (stage 1), `Docs/playbooks/EVALUATION.md`, `Docs/Architecture/annex/reading.md`.
3. Code: `Annex`, `AnnexPlan`, `AnnexChair`, `AnnexDesk`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass`, `BackGlass` in `Assets/Town/Runtime/BuildingInteriors.cs`, and the civic bays in `BuildingBuilder.cs`.
4. The locals' files for chloe, alicia, may, nadia, vic, dale, walt and sam.
5. `Docs/Interiors/base/verify.txt` (RESULT: PASS; all annex anchors reachable; back door trip ok). I relied on it and did not rerun it.

Limits on the evidence:
- I did not take my own shots. These are the build's fixed-camera shots. There are no after-dark shots and no walk-through video.
- Thirty shots are stamped 20:00. Nine are older: `car_park_*` (19:31), `behind_a` and `board_*` (19:39), `back_inside` and `seat` (19:49). They agree with the code as far as I can tell, but I could not confirm they were taken on this exact tree.
- No shot shows the Annex's street front from outside. `1200_annex_front.jpg` is taken from inside the vestibule, and the three `car_park` shots face away from the building.
- The stair is in no shot.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | The shots alone say "1960s county office": vestibule, hall straight through, counter, vault, rooms off the hall. Double doors on two 3.6 m rooms and a clinic that opens straight onto the waiting chairs are not what a builder would build |
| One building | 4 | The back wall agrees inside and out, window by window and sill by sill. The front agrees in code and in the views out, but no shot checks it from the street |
| Built in | 4 | Counter with glass and slot, gates, vestibule screen and transom, vault with a wheel door, glazed partition, sink run with boxed pipe, convectors, sills, skirting. One flat ceiling everywhere, even in the vault, and the fountain reads as a bin |
| Specific (stage 1 level) | 4 | Each room is laid out for its person: Chloe's stool and knee space, Alicia facing her door with a visitor's chair, May with no desk between her and the patient. The deed books and the clinic "through the wall" do not match the files |
| Light (sources only) | 4 | Windows, troffers lit and dead, the vault bulb and the desk lamp are all marked and all show. Every lit room has the same fitting, and the board room has four of four bright |
| Works in play | 4 | The anchor the game uses today, and its public side, are clean. Four cameras are pulled in, the curtain blocks the clinic's over-the-shoulder view, and the way into the deputy's room is tight |
| Serves the game | 4 | Chloe can see who waits and whether Alicia is in; the bench puts Nadia in view; the vault and the board room are ready for the Kessler deed and Sam's bus loop |
| **Average** | **4.00** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met** | With no margin. One criterion one point lower and it fails |
| **Result** | **PASS** | A bare pass. Fix defects 1 to 4 before stage 2 dresses these rooms |

Lived in, traces of named people, wear and lighting mood are stage 2. I did not score or penalise them.

## What it reads as having been built as

My note, written from the shots before reading any doc:

*"A small-town government office of the 1950s or 60s. A glazed vestibule opens onto a tiled public hall that runs straight to a steel back door. On one side is a clerk's office behind a long counter with a glass screen, with a records vault and a glazed private office at the back. On the other side are a meeting room and, down a side corridor, a nurse's exam room."*

That matches the reading: a 1962 county annex on the double-loaded plan. The plan can be read without help:
- vestibule screen with transom: `1200_annex_waiting_stand.jpg`, `1200_annex_waiting_ots.jpg`;
- hall straight through to the back door: `1200_annex_inside_stand.jpg`, `1200_annex_back_inside.jpg`;
- counter, glass, paper slot, gates: `1200_annex_counter_ots.jpg`, `1200_annex_ots.jpg`;
- vault off the clerk's office: `1200_annex_counter_stand.jpg`, `1200_annex_vault_ots.jpg`;
- board room with the board's table facing rows of chairs: `1200_annex_board_ots.jpg`.

What I did not get from the shots: that there is a stair, or an upper floor in use or shut. Only `1200_annex_back_outside.jpg` shows a second storey, with one window boarded.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes for the hall and the clerk's office. Only just for the three small rooms.**

What stays when the furniture goes:
- the vestibule screen and transom;
- the counter, its glass and its gates;
- the concrete vault, its steel door and its shelving;
- the glazed partition with its dado;
- the sink run and the boxed pipe in the clinic;
- the convectors and sills under four front windows, and the two back windows;
- the troffers and the locked stair door.

That is still a county office.

What falls back to a box:
- **The board room.** A carpeted rectangle with two windows and two convectors. The table, the flag and the lectern are all furniture (`1200_annex_board_stand.jpg`).
- **The deputy's room.** A window, a pair of doors and half-glazed walls. Good, but the gun locker is its only fitting (`1200_annex_deputy_ots.jpg`).
- **The corridor.** Bare walls and one door (`1200_annex_stand.jpg`).

## Defects, ranked

1. **Double doors on small rooms.** The deputy's room is 3.6 m wide and has a 1.9 m pair. The clinic is 3.7 m wide and has a 1.7 m pair. Each pair is about half its wall. The reading says why: the walking agent is 1 m across. It is still a plan no 1962 builder would have built, and it shows in every shot of those rooms. Shots: `1200_annex_deputy_stand.jpg`, `1200_annex_deputy_seat.jpg`, `1200_annex_clinic_stand.jpg`, `1200_annex_clinic_patient_ots.jpg`. Change: one leaf of 0.9 to 1.0 m in a real frame, or a leaf and a half. Solve the agent's width some other way, for example by leaving a propped leaf out of the bake.

2. **The clinic is open to the waiting chairs.** Its pair stands open in hours, and the corridor bench faces straight in from about 3 m. From May's chair, the patient sits with four waiting seats behind them (`1200_annex_clinic_stand.jpg`, `1200_annex_clinic_seat.jpg`). Walt hides his oxygen from his own daughter, and May suspects Hana of rationing. This room needs a door that is shut, or a bench that does not look in. Change: shut the clinic door by default, or move the bench along the wall so it is off the door's line.

3. **The clinic's over-the-shoulder camera is blocked.** `interiors.txt` has `annex_clinic` pulled in to 1.17 m. In `1200_annex_clinic_ots.jpg` the drawn-back curtain fills about a fifth of the frame, top to bottom, beside May's shoulder. Change: draw the curtain back to the wall end of the rail, or move May's chair 0.3 m toward the sink, and take the shot again.

4. **The way into the deputy's room is tight.** The visitor's chair stands on the door's centre line, 0.8 m inside it (`1200_annex_deputy_visitor_ots.jpg`, `1200_annex_deputy_stand.jpg`). On the code's numbers that leaves about 0.7 m each side between the chair and an open leaf, under the playbook's 0.9 m. Alicia has to pass it to reach her own seat. The chair is loose furniture, so the NavMesh check does not see it. Also on the numbers, the leaves cannot swing shut behind a seated visitor. Change: move the chair 0.3 m off the centre line toward the hall wall, and pull it 0.2 m nearer the desk.

5. **Four of eleven cameras are pulled in, and one view was skipped.** `annex_clinic` 1.17 m, `annex_deputy` 1.30 m, `annex_inside` 1.44 m, `annex_waiting` 1.94 m, and `behind_b` skipped (`interiors.txt`). The two worst are the staff seats, which sit 1.15 m from the back wall. `1200_annex_deputy_ots.jpg` still reads well. This matters the day the player wakes up as Alicia or May. Change: nothing more for the deputy; fix the clinic as in defect 3.

6. **The vault is half a vault.** The door now has its wheel and bars and reads as a vault door (`1200_annex_vault_stand.jpg`, `1200_annex_counter_stand.jpg`). But:
   - the deed books are the bright red, teal and yellow `books` picture, which reads as paperbacks or shop stock, not canvas-spined ledgers (`1200_annex_vault_stand.jpg`, `1200_annex_vault_seat.jpg`, `1200_annex_inside_stand.jpg`, where they glow through the counter glass);
   - the ceiling over the bare bulb is acoustic tile (`1200_annex_vault_seat.jpg`);
   - the wall above the shelves is the office's green paint (`1200_annex_vault_stand.jpg`).

   Change: a ledger picture in buff, grey and oxblood; a concrete ceiling at a lower height than the office; concrete on all four walls.

7. **One ceiling at one height everywhere.** 3.1 m of tile in the hall, the office, the small rooms, the corridor and the vault. The playbook lists this under "dead base". Only the vestibule bulkhead and the counter head break it (`1200_annex_inside_stand.jpg`, `1200_annex_waiting_seat.jpg`). Change: the vault as above, and a lower ceiling in the cross corridor or the vestibule.

8. **The drinking fountain reads as a bin or a box on a post.** No bowl, no spout, and it stands proud of the wall between two thin cheeks rather than in a recess. Shots: `1200_annex_back_inside.jpg` (right), `1200_annex_inside_stand.jpg` (before the gate). Change: a real recess in the wall thickness, a sloped steel bowl and a bubbler.

9. **The street front is not shown.** `1200_annex_front.jpg` is from inside the vestibule with a screen mullion through the middle of the frame. `1200_annex_car_park_stand.jpg`, `_seat.jpg` and `_ots.jpg` show the diner across the street. So "looking in from the street" is untested. Change: add a fixed camera on the far pavement facing the front, and one at the street door looking in.

10. **The stair is invisible.** The reading makes it a main fixed element and the sign of the cuts. It sits behind a partition at the end of the side corridor, with no anchor and no shot. From the hall you see one more brown door (`1200_annex_stand.jpg`). A stair to a floor of public offices would also normally be near the entrance, not behind the clinic. Change: at the least, a shot of the locked door with its padlock and notice; better, a glazed panel or an open first flight with a chain, so the shut floor can be seen from the hall.

11. **Everything stands dead square.** Every desk and chair is at 0 or 90 degrees; `AnnexChair` and `AnnexDesk` round the angle. The playbook asks for most large pieces 1 to 5 degrees off. Shots: `1200_annex_board_ots.jpg`, `1200_annex_counter_stand.jpg`. Change: let the loose pieces take a small angle.

12. **Small mismatches with the files and the reading.**
    - May's file puts Chloe "through the wall from the clinic". In the plan the clinic is across the hall and down a corridor. Alicia's "through the wall" is right.
    - The reading calls the hall floor asphalt tile and the clinic floor sheet vinyl. Both are the same clean white tile (`1200_annex_inside_stand.jpg`, `1200_annex_clinic_patient_stand.jpg`).
    - The code comment says one hall troffer is ticking. All three are plainly lit.
    - The sink cabinets are in the red shop `counter` material and read as a shop counter (`1200_annex_clinic_patient_seat.jpg`).

## Credit where it is due

- **The back wall is one building.** `1200_annex_back_outside.jpg` shows the deputy's room with its green lamp through the left window and the clinic through the right, at two different sills (1.0 m and 1.2 m), with the steel door between. From inside, `1200_annex_deputy_visitor_stand.jpg` and `1200_annex_clinic_patient_stand.jpg` look out on the same yard, fence and dumpster.
- **The front windows agree in code.** `FrontGlass` uses the same inset as the civic bays in `BuildingBuilder`: 1.5 m of glass at a 0.9 m sill. The van and the brick front seen from the clerk's office (`1200_annex_counter_stand.jpg`) are the ones in `1200_annex_car_park_stand.jpg`.
- **The private-desk conversations now work.** Alicia faces her door with the visitor between her lamp and her screen (`1200_annex_deputy_seat.jpg`). May has no desk in the way (`1200_annex_clinic_seat.jpg`). The two rooms no longer look alike.
- **Chloe's place is right.** Stools, open knee space and a paper shelf on her side (`1200_annex_ots.jpg`). From her seat she sees the hall, the bench and the corridor (`1200_annex_stand.jpg`).
- **The gates are real gates.** Rails and spindles you can see through, between posts (`1200_annex_counter_ots.jpg`).
- **The board room is set for a meeting.** Five chairs behind the table with name cards, two rows with an aisle, the lectern to one side, and the camera clear (`1200_annex_board_ots.jpg`, `1200_annex_board_stand.jpg`).
- **Time layers show.** Carpet tiles meet the hall tile at the gate, the security glass sits on a walnut counter, and the hinges are still on the vestibule frame (`1200_annex_ots.jpg`, `1200_annex_front.jpg`).

## Fixes, in priority order

1. Replace the pairs on the deputy's room and the clinic with believable single doors (defect 1).
2. Give the clinic its privacy: door shut by default, or the bench off its line (defect 2).
3. Clear the clinic's over-the-shoulder camera of the curtain (defect 3).
4. Move the deputy's visitor chair off the door line so the route is 0.9 m (defect 4).
5. Make the vault a vault inside: ledgers, concrete ceiling and walls (defects 6 and 7).
6. Add street-front and stair shots to the fixed set, so the next evaluation can check them (defects 9 and 10).
7. Rebuild the fountain; angle the loose furniture; tidy the small mismatches (defects 8, 11, 12).

Items 1 to 4 should be done before stage 2 starts, because they move doors and furniture that the dressing will sit on.
