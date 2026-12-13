# Corbin County Annex: base interior evaluation 9 (stage 1)

Evaluator: independent, tree at 570c847. Evidence: the 38 shots at 12:00 in `Docs/Interiors/annex/` and `interiors.txt`, looked at first. Then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/annex/reading.md`, and `Annex`, `AnnexPlan`, `AnnexChair`, `AnnexDesk`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass` and `BackGlass` in `BuildingInteriors.cs`. Also `TownDoor.cs` (how propped leaves stand), `InteriorShots.cs` (how the camera is placed), the `annex` mood in `daylight.json`, and the files for chloe, alicia, may, nadia, vic, dale, walt and sam.

Limits of the evidence:
- I did not take the shots myself. I used the ones in the folder.
- No shot has a person in it. Nobody is seen sitting, standing at a window or walking a route.
- The file times differ. `1200_annex_front.jpg` is from 19:03, the three `car_park` shots from 19:31, the three `board` shots and `behind_a` from 19:39. The rest, and `interiors.txt`, are from 19:49. The board shots agree with the code. The front shot may be from an older build.
- `TownBatch.Verify` was given to me as passing. The `verify.txt` files in the repo are older and do not list the new anchors, so I could not read that result myself.
- Noon only. Nothing after dark.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A post-war civic office you can name from the shots alone: vestibule, hall straight through, clerk's counter, vault, board room. The hall still reads as a hospital corridor, and two small rooms have double doors |
| One building | 4 | The back wall is the same wall inside and out, window for window. The street seen from the office matches the street. There is no shot of the front from the street, and the front shot is stale |
| Built in | 4 | Counter with glass and posts, spindle gates, vestibule screen and transom, vault frame and door, glazed partition, sink run, convectors, sills, skirting, troffers. The fountain and the vault door are weak, and the stair cannot be seen |
| Specific (stage 1 level) | 4 | A county satellite office, not any office: deeds windows, a deputy behind glass, a nurse's room with a couch and a scale, a board table with name cards and a flag. The deed books look like shop stock |
| Light (sources only) | 4 | Windows, troffers lit and dead, the vault bulb and the desk lamp are all there and visible. Two office troffers are dead where the reading says one |
| Works in play | **3** | The talking positions now face each other and frame well. But at `annex_deputy` the camera is outside the building and the log calls it clear, three more cameras are pulled in, and no shot shows a local in a seat |
| Serves the game | 4 | From her window Chloe sees the bench, the board room doors and whether Alicia is in. Each named errand has a place. The shut stair, the "cuts" story, is in no shot |
| **Average** | **3.86** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | Works in play is 3, and the average is under 4 |
| **Result** | **FAIL (return)** | |

Lived in, traces of named people, wear and lighting mood are stage 2. They are not scored and not counted against it.

This is a narrow fail. With defect 1 fixed and defect 2 answered by shots, Works in play would be 4 and the average 4.0.

## What it reads as having been built as

My note, written from the shots before I read any doc: *"A small county or town office built for the purpose in the 1950s or 60s. A public tiled hall runs from a glazed vestibule straight to a steel back door. On one side is a clerk's office behind a long glazed counter, with a walk-in records vault and a private office at the back. On the other side are a meeting room and a nurse's room. The vault door and the teller-style glass made me think of a small bank for a moment."*

That matches the reading: a 1962 county annex on the double-loaded civic plan. The plan carries the building. The shots that tell it:
- `1200_annex_waiting_stand.jpg`: the whole hall, the counter down one side, the vestibule screen with its transom, the street doors.
- `1200_annex_inside_stand.jpg`: the same hall from the front, ending at the back door.
- `1200_annex_counter_stand.jpg`: the clerks' office through the glass, desks facing the public, files down the far wall.
- `1200_annex_vault_ots.jpg`: the vault opening off the office, with the deputy's glazed partition beside it.
- `1200_annex_board_stand.jpg`: the board's table across the room, five chairs and name cards.

The time layers are thin in the shots. The carpet over the office floor shows (`1200_annex_counter_stand.jpg`). The security glass does not read as later than the counter. The removed vestibule doors and the locked stair are in no shot that shows them.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, for most of it.** With the desks, chairs, couch and tables gone, these stay:
- the vestibule screen and transom;
- the counter with its glass, posts and paper slot, and the gates with their posts;
- the concrete vault with its steel frame, door and shelving;
- the deputy's partition, glazed above the dado;
- the clinic's sink run, the boxed pipe and the curtain rail;
- convectors and sills under the front windows, framed back windows with sills;
- skirting, the tile ceiling and its troffers, the bulkhead over the counter.

You would still say "public office with a counter and a vault". Where it thins out:
- The board room becomes a carpeted box with two windows and two convectors. The table, the flag and the lectern are all furniture.
- The hall becomes a white-tiled passage 4.2 m wide with one recess. Nothing fixed says "public hall": no directory, no wall clock, no fixed bench, no dado.
- The stair, the largest fixed thing in the reading, is sealed behind a full partition. In play it is a picture of a door.

## Defects, ranked

1. **At the deputy's anchor the camera is outside the building, and the log says "clear".** `1200_annex_deputy_ots.jpg` is taken from the car park. The stone back wall fills the right half of the frame, and the room is seen through the window. `interiors.txt` reports `annex_deputy ... camera clear`. Cause, from code: the anchor is 1.15 m from the back wall, the camera wants to be 2.4 m behind, and the line from head to camera passes through the window opening, which has nothing solid in it (`BackWindows` draws frame and rail only). The same seat in the clinic is pulled in by the wall (`annex_clinic`, 1.17 m) only because May's window is off to one side. This breaks the hard check "the camera does not pass through walls". Whoever plays Alicia sits at this desk. Fix: make the back window glass solid to the camera, in the game and in the shot tool, then re-shoot. Check the log line changes to "pulled in".
2. **No shot shows a person, and every seat anchor is off its seat.** From code, each anchor is 0.15 to 0.25 m in front of the chair it belongs to:
   - `annex` is 0.25 m in front of Chloe's stool and 0.26 m from the counter's edge;
   - `annex_deputy` and `annex_clinic` are 0.25 m in front of their chairs;
   - `annex_clinic_patient` is 0.2 m and `annex_deputy_visitor` 0.15 m in front of theirs.

   A local standing on the anchor stands in the seat. A local sitting on it sits ahead of the seat. The stool is loose furniture that stops the player, so a player Chloe may not be able to stand on her own anchor. `annex` is where every local goes today. The playbook's step 10 is "sit a local at each seat, watch from the camera", and no shot does this: `1200_annex_seat.jpg` and `1200_annex_ots.jpg` are empty. Fix: put each seat anchor on its seat, or move the seat. Then shoot `annex`, `annex_counter`, `annex_deputy_visitor` and `annex_clinic_patient` with locals in place.
3. **Three more cameras are pulled in, and one is skipped.** `annex_clinic` to 1.17 m and `annex_waiting` to 1.94 m by the back wall, `annex_inside` to 1.44 m by a street door leaf, `behind_b` skipped at 1.05 m (`interiors.txt`). The results are usable (`1200_annex_clinic_ots.jpg`, `1200_annex_waiting_ots.jpg`). `1200_annex_inside_ots.jpg` has the screen's mullions across the first view of the building. In `1200_annex_clinic_patient_ots.jpg` the right third of the frame is blank corridor wall. Fix: move `annex_inside` 0.6 m further into the hall. Move `annex_waiting` 0.5 m up the hall. Put `annex_clinic_patient` 0.3 m further into the room so the camera is inside the door.
4. **The stair and its locked door are in no shot.** The reading counts the stair hall as built-in item 7 and as the "now" time layer. No anchor looks down the cross corridor, so the padlocked door, the notice and the extinguisher are unseen. In code the door is a flat picture on a full partition, and the stair behind it stops at 2.88 m under a ceiling painted dark. That is honest enough behind a locked door, but then the reading should not claim the stair as something the player meets. Fix: add a shot down the corridor from the hall. Give the door a real frame and a recessed leaf. Either cut the stair from the reading's built-in list or let the player see it through a pane in the door.
5. **The vault does not match the reading.** The reading says "a steel door with its wheel and handle". The door is a grey slab with four bars and a small block (`1200_annex_vault_seat.jpg`, `1200_annex_vault_stand.jpg`). There is no wheel. The deed books are a bright red, teal and blue picture that reads as shop or library stock, not canvas-backed county volumes (`1200_annex_vault_ots.jpg`). Inside the concrete vault the ceiling is the office's acoustic tile (`1200_annex_vault_seat.jpg`). Fix: add the wheel and bolt work on the door's face. Use a dull buff and oxblood ledger picture with numbered spines. Give the vault a concrete ceiling below the tile line.
6. **The office has two dead troffers, the reading says one.** In `1200_annex_counter_seat.jpg` and `1200_annex_counter_stand.jpg` both front troffers in the clerks' office are dark. From code, the dead test (`x < hc - 4 && z > zG1 + 1`) is true for both front fittings, because both are more than 4 m west of the hall's centre. The code comment also says "one ticking in the hall", which the reading does not list. Fix: make the test pick one fitting, or change the reading, so the marked sources agree with the lighting work.
7. **The drinking fountain reads as a box on a post.** `1200_annex_inside_stand.jpg` (right wall, near the back) and `1200_annex_back_inside.jpg` (bottom right, where it looks like a bin). The recess is two fins 0.1 m deep, and the basin stands 0.36 m proud of it. Fix: set it into a real recess 0.3 m deep with a tiled back, round the basin's front, and add a spout.
8. **The clinic's fittings are hard to name.** The sink run is the red shop-counter material (`1200_annex_clinic_patient_stand.jpg`, `1200_annex_clinic_patient_seat.jpg`). The fridge is a white cube with a dark fleck for its hasp (`1200_annex_clinic_ots.jpg`, bottom left). The beam scale reads as a cross on a stand (`1200_annex_clinic_seat.jpg`, `1200_annex_clinic_stand.jpg`). Fix: white or pale green steel cabinets. A fridge with a door line, a handle and a hasp large enough to see. A scale with a platform, a column and a beam with a sliding weight at eye height.
9. **The hall still reads as a corridor.** `1200_annex_inside_stand.jpg` and `1200_annex_waiting_stand.jpg`: bright white square tile, bare walls, the only seats in a recess at the far end. The reading's 1962 asphalt tile is not what the floor looks like. The surface is stage 2 work, but the claim of a time layer is stage 1. Fix now: a darker 9-inch tile in two tones, and one fixed public thing at the front of the hall, such as a directory board or a writing shelf opposite the counter.
10. **Small rooms have pairs of doors.** The deputy's room has a 1.9 m pair and the clinic a 1.7 m pair, each on a room 3.6 m wide (`1200_annex_deputy_seat.jpg`, `1200_annex_clinic_seat.jpg`). The reading gives the reason: the walking agent is 1 m across. It still reads as a hospital, not a 1962 office. With the leaves standing open, the corridor chairs look straight at the couch (`1200_annex_clinic_seat.jpg`). Fix, if the agent allows: one 1.0 m leaf and a fixed sidelight in each, and hang the clinic's leaf so it screens the couch.
11. **The front could not be judged from the street.** `1200_annex_front.jpg` is taken inside the vestibule with a mullion across the lens, and it is 46 minutes older than the last run. It shows the stone surround and the green plaster together, which looks right, but it is not a street view. Fix: a shot from the pavement opposite at 12:00, with the hall lights and the counter visible through the door and windows.
12. **The deputy is seen against her window.** In `1200_annex_deputy_visitor_seat.jpg` Alicia's head would be in front of the bright window, with the radio's aerial beside it and the back of her screen filling the left third. The desk lamp helps. Mood is stage 2, but the placing is stage 1. Fix: move the radio to the screen end of the desk, and check a seated Alicia from this chair in the re-shoot.
13. **Small mismatch with the files.** May's file puts the clinic "through the wall" from Chloe's counter. In the plan it is across the hall at the back. Alicia's "through the wall" is right. Either change the line in May's file or leave it and note it.

Credit where it is due:
- **The two conversations are fixed.** Alicia faces her door with a chair across the desk and her screen at one end (`1200_annex_deputy_stand.jpg`, `1200_annex_deputy_visitor_stand.jpg`). May has no desk in the way: her chair is turned from a writing table to the patient's chair, with the couch and curtain on one side and the sink on the other (`1200_annex_clinic_patient_seat.jpg`, `1200_annex_clinic_stand.jpg`). The clinic is no longer a copy of the deputy's room.
- **The back wall is a model of agreement.** `1200_annex_back_outside.jpg` shows the deputy's lamp and open door through the left window and the clinic through the right one, at the sills used inside. The dumpster outside is the dark shape at the bottom of the clinic window in `1200_annex_clinic_patient_stand.jpg`.
- **The street agrees.** The white van and the diner in `1200_annex_car_park_stand.jpg` are what the clerks see through the front windows in `1200_annex_counter_stand.jpg`.
- **The gates read as gates.** Rails and spindles between posts (`1200_annex_ots.jpg`, `1200_annex_counter_ots.jpg`).
- **Chloe has a stool and knee room.** Two tall stools at an open-backed counter (`1200_annex_ots.jpg`). This fits "doing your nails under the counter".
- **The lectern is out of the way.** It stands to one side, and all five board seats and the name cards show from it (`1200_annex_board_stand.jpg`). `annex_board` is now "camera clear".
- **Chloe's window is the right seat.** From `1200_annex_ots.jpg` and `1200_annex_stand.jpg` she sees the bench where Nadia waits, the notice board, the board room doors and the way to the clinic. Through the partition she sees whether Alicia is in (`1200_annex_vault_ots.jpg`).

## What would lift it to a pass

In priority order:
1. Stop the camera leaving through the deputy's window (defect 1), and re-shoot. This alone is the difference between 3 and 4 on Works in play, if the next item holds up.
2. Put each seat anchor on its seat and shoot the four talking positions with locals in them (defect 2).
3. Ease the three pulled-in cameras (defect 3).
4. Add a corridor shot and a street-front shot, and regenerate every shot in one run so the times match (defects 4 and 11).
5. Make the reading and the build agree: the vault's wheel, the dead troffers, the stair (defects 4, 5 and 6).
6. Then the readable fittings: deed books, fountain, clinic cabinets, fridge and scale (defects 5, 7 and 8).
7. Last, the hall floor and the door pairs (defects 9 and 10). These would move A real plan toward 5 but are not needed to pass.
