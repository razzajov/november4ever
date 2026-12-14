# Corbin County Annex: base interior evaluation 8 (stage 1)

Evaluator: independent, tree at c9d6a3e.

**Evidence:**
- First, before reading any doc: the 37 shots at 12:00 in `Docs/Interiors/annex/` and `interiors.txt`.
- Then:
  - the playbook (stage 1) and `EVALUATION.md`;
  - `Docs/Architecture/annex/reading.md`;
  - `Annex`, `AnnexPlan`, `AnnexChair`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass` and `BackGlass` in `BuildingInteriors.cs`;
  - the files for chloe, alicia, may, nadia, vic, dale, walt and sam.
- I took it as given that `TownBatch.Verify` passes: every anchor is on the NavMesh, every door is clear, and the back door trip works.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A post-war county office you can name from the shots alone. Without furniture, the board room and the deputy's room are plain boxes, and the hall reads as a hospital corridor |
| One building | 4 | The back windows, the front bays and the street seen through them all agree. The street front still cannot be checked from outside, and the stone door surround shows inside the vestibule |
| Built in | 4 | It has a real skeleton: the counter and glass, the gates, the vestibule screen, the vault, the glazed partition, the sink run, the convectors, the troffers and the locked stair door. The vault door, the fountain and the sink still read as other things |
| Specific (stage 1 level) | 4 | Plainly a county satellite office with a clerk, a deputy, a nurse and a board. The deed books look like library stock and the clinic cabinets look like a shop counter |
| Light (sources only) | 4 | The windows, the lit and dead troffers, the vault bulb and the deputy's lamp are all there and visible. Mood is left to stage 2 |
| Works in play | **3** | The anchor in use today (`annex`) is good. But in both private rooms the occupant's camera is crushed to under 1 m, and from the visitor's chair Alicia's face is behind a CRT, against the window |
| Serves the game | 4 | Alicia can see the counter through her open doors. Nadia's bench is in Chloe's view. The back door by the clinic fits Sam's drop-off for Walt. The board room is set up for the bus loop hearing |
| **Average** | **3.86** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | Works in play is 3, and the average is under 4 |
| **Result** | **FAIL** | |

Lived in, traces of named people, wear and lighting mood are stage 2. They are not scored or penalised here.

## What it reads as having been built as

My note, written before I read any doc: *"A small postwar county office building, built as a county office. A long public hall has a glazed clerk's counter with a gate down one side, a records vault behind the counter office, a deputy's office, a small nurse's exam room, and a hearing room with a lectern. It is all under a dropped tile ceiling."*

That is the reading's building: a 1962 county annex on the double-loaded civic plan.

What tells you so in the shots:
- the vestibule screen with its transom (`waiting_stand`);
- the hall straight through to the steel back door (`inside_stand`);
- the long walnut counter with security glass, posts and staff gates (`counter_ots`);
- the clerks' desks facing the counter, with filing cabinets down the outside wall (`counter_stand`);
- the vault opening off the office (`vault_ots`);
- the glazed deputy partition;
- the board's table, the flag and rows of stacking chairs (`board_ots`).

The time layers that read are the carpet tiles over the office floor, the security glass on an older counter, and the clinic's sink and boxed pipe. Two do not read:
- The "1962 asphalt tile" in the hall looks like new white ceramic.
- The removed vestibule doors are only small hinge blocks.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Mostly yes.** These are fixed and would survive:
- the vestibule screen;
- the counter with its glass, posts and gates;
- the concrete vault with its steel door;
- the deputy's partition, glazed above the dado;
- the sink run with its boxed pipe;
- the convectors under the front windows;
- the troffer ceiling;
- the fountain recess;
- the locked stair door.

Together they still say "county office".

Where it is weak:
- Emptied, the board room is a carpeted box with two windows. Only the flag and the table say what it is for, and both are furniture.
- The deputy's room is a box with a glazed front and a window.
- The hall, a 4.2 m strip of white tile, reads as a hospital or school corridor more than a public hall.

## Defects, ranked

1. **In both private rooms the occupant's camera has no room.** `annex_clinic` is pulled in to 0.86 m and `annex_deputy` to 0.94 m (`interiors.txt`).
   - May's anchor is 0.85 m from the back wall, and Alicia's is 0.95 m.
   - So `1200_annex_clinic_ots.jpg` is nearly the same picture as `1200_annex_clinic_stand.jpg`, and `1200_annex_deputy_ots.jpg` nearly the same as `1200_annex_deputy_stand.jpg`.
   - With a body in front of a camera 0.9 m behind it, the over-the-shoulder view is mostly shoulder. Alicia and May are both lives a player can wake up in.
   - This is worse than evaluation 5, whose tightest camera was 0.97 m. The board camera is now clear, but these two are tighter.
   - **Fix:** bring both seats at least 1.5 m off the back wall.
     - For Alicia: pull her desk and chair into the room. If 3.6 m is not deep enough, deepen the deputy's room within the 15 percent allowance (move `zB`).
     - For May: put her writing table on the side wall, not the back wall, so her chair can sit further forward.
2. **From the visitor's chair you talk to the back of a monitor, with a window behind it.** In `1200_annex_deputy_visitor_seat.jpg` the `office_desk`'s CRT sits dead centre between the two chairs, at Alicia's face height. Its back renders as a torn, see-through shell.
   - In `1200_annex_deputy_visitor_stand.jpg` and `1200_annex_deputy_visitor_ots.jpg` her chair is also centred on the window (`xd` is the room's middle plus 0.3, and the desk is at `dwx` plus 0.15), so she is backlit against the only daylight.
   - This is the room where Vic brings his photographs.
   - **Fix:** move the desk or the window so the window is to one side of her, as was done for May. Put the monitor at a corner of the desk, or use a desk without one built in and place a monitor to the side.
3. **The CRT backs are hollow all over the office.** The public sees them from the counter. Shots: `1200_annex_counter_stand.jpg`, `1200_annex_counter_seat.jpg` and `1200_annex_counter_ots.jpg` (the clerks' desks), `1200_annex_vault_ots.jpg` (bottom centre) and `1200_annex_deputy_visitor_seat.jpg`.
   - **Fix:** close the back of the `office_desk` model, or render it double-sided.
4. **The vault still does not read as a vault.**
   - The door is a grooved grey slab with a small handle and no wheel or bolt work. It reads as a steel cabinet (`1200_annex_vault_stand.jpg`, `1200_annex_vault_seat.jpg`, `1200_annex_vault_ots.jpg`).
   - The deed books are a saturated retail "books" picture in red and teal, more like supermarket or library stock (`1200_annex_vault_seat.jpg`).
   - The vault's ceiling is the office's acoustic tile, with the bare bulb hanging from it (`1200_annex_vault_seat.jpg`).
   - **Fix:** add a wheel and bolt work to the door. Make a muted ledger texture (tan, black and green canvas spines with labels). Give the vault a concrete soffit.
5. **The clinic's fittings read as other things.**
   - The sink run uses the `counter` material, so it reads as a red shop counter.
   - The tap reads as a dark post, and the basin cannot be seen (`1200_annex_clinic_patient_stand.jpg`, `1200_annex_clinic_patient_seat.jpg`).
   - The locked fridge is a grey cube with a black handle, like a safe (`1200_annex_clinic_stand.jpg`, `1200_annex_clinic_seat.jpg`).
   - **Fix:** use a pale laminate cabinet run, a basin that shows and a gooseneck tap, and a fridge whose hasp and padlock read at 3 m.
6. **A consultation with the doors wide open onto the waiting chairs.** In `1200_annex_clinic_stand.jpg` and `1200_annex_clinic_seat.jpg`, May looks past her patient, through both open leaves, straight at the corridor's row of chairs. The patient sits with their back to whoever is waiting. Walt's "planning" talk would happen in full view.
   - **Fix:** either one leaf closed and the other ajar during clinic hours, or move the corridor chairs off the line of the clinic door.
7. **The drinking fountain still reads as a grey box.** Shots: `1200_annex_back_inside.jpg` (right), `1200_annex_inside_stand.jpg` and `1200_annex_inside_seat.jpg` (right, by the end of the counter).
   - **Fix:** a stainless bowl and spout hung on the wall in its recess, with no box under it.
8. **The hall floor is the wrong time.** It reads as new white ceramic, not 1962 asphalt tile (`1200_annex_inside_stand.jpg`, `1200_annex_waiting_stand.jpg`, `1200_annex_inside_seat.jpg`). That is the hall's main time layer, and it is not visible.
   - **Fix:** smaller, mottled tile in a darker colour, with a border along the walls.
9. **One building: the front is still unchecked.**
   - `1200_annex_front.jpg` is 36 minutes older than the rest of the set (19:03 against 19:39). It is taken from inside the vestibule, and it shows the exterior stone door surround inside, next to the green plaster.
   - The `car_park` shots look across the street at the diner, not at the Annex.
   - **Fix:** shoot the front from the pavement. End the stone at the outer face of the wall and plaster the reveal inside.
10. **Smaller points.**
    - The clinic's curtain rail floats with no hangers (`1200_annex_clinic_stand.jpg`, `1200_annex_clinic_seat.jpg`).
    - The shut stair, the "cuts" story, is a plain door that no shot clearly shows. The padlock and the county's notice need to read from the corridor mouth (`1200_annex_stand.jpg`).
    - The lectern stands in the sightline of a front-row seat on one side (`1200_annex_board_ots.jpg`).
    - The same `office_desk`, with the same CRT and paper stack, appears four times within one view of the office and the deputy's room (`1200_annex_counter_stand.jpg`, `1200_annex_deputy_stand.jpg`).
11. **The reading has its sides mirrored for the front.**
    - The reading says the counter is "the long opening on the left" from the street door, and that the two left-hand front windows light the clerk's office.
    - In `1200_annex_inside_stand.jpg`, looking from the street door down the hall, the counter is on the right. The back view (`1200_annex_back_outside.jpg`) and the code agree that the office is on the west side.
    - **Fix:** correct the text in `reading.md`.

## Credit where it is due

- **The two private conversations now face each other.** Alicia's desk faces her door, with a visitor's chair across it (`1200_annex_deputy_stand.jpg`, `1200_annex_deputy_visitor_ots.jpg`). May has no desk between her and the patient, and the patient's chair faces hers (`1200_annex_clinic_stand.jpg`, `1200_annex_clinic_patient_ots.jpg`). This was the top defect last time, and the layout itself is now right.
- **The clinic is a clinic first.** It is organised round the couch, the curtain, the scale, the sink and the patient, and it is no longer a twin of the deputy's room (`1200_annex_clinic_patient_ots.jpg`).
- **The staff gates now read as gates:** rails and spindles between posts (`1200_annex_counter_ots.jpg`, `1200_annex_waiting_ots.jpg`).
- **Chloe has her stools and an open clerk's side.** There is knee space, a paper shelf and end panels (`1200_annex_ots.jpg`). Her seated view over the counter to the hall works (`1200_annex_seat.jpg`).
- **The lectern is off the board's table,** and the board camera is no longer pulled in (`1200_annex_board_ots.jpg`, `interiors.txt`).
- **Inside and outside agree.**
  - The back windows match: the deputy's door, poster and CRT show through the left window (`1200_annex_back_outside.jpg`), at the sills used inside.
  - The white van and the red brick seen through the office's front window (`1200_annex_counter_stand.jpg`, `1200_annex_waiting_stand.jpg`) are the same van and street as in `1200_annex_car_park_stand.jpg`.
- **The best thing:** Alicia's view through her open doors (`1200_annex_deputy_stand.jpg`). It runs across the office to the counter, the stools and the hall glass. The deputy can see who is at Chloe's window, and the office can see whether she is in. That is the building serving the people.

## Fixes in priority order

1. Put Alicia and May at least 1.5 m off their back walls, so their over-the-shoulder cameras clear (defect 1).
2. Clear the line between Alicia and her visitor: monitor to one side, window off her head (defect 2).
3. Close the backs of the CRTs on `office_desk` (defect 3).
4. Make the vault read as a vault: wheel and bolt work, ledger spines, concrete soffit (defect 4).
5. Make the clinic's fittings read: a cabinet run, a basin and tap, a padlocked fridge. Give the consult some privacy (defects 5 and 6).
6. The fountain, the hall floor, a fresh front shot from the street, and the reading's left and right (defects 7, 8, 9 and 11).

Fixes 1 and 2 alone should lift works in play to 4. That gives an average of 4.0, which would pass the gate.
