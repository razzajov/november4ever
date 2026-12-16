# Corbin County Annex: base interior evaluation 7 (stage 1)

Evaluator: independent, tree at c9d6a3e.

Evidence, in this order:
- the 37 shots at 12:00 in `Docs/Interiors/annex/` and `interiors.txt`, looked at before any doc;
- the playbook (`Docs/playbooks/interior.md`, stage 1) and `Docs/playbooks/EVALUATION.md`;
- `Docs/Architecture/annex/reading.md`;
- `Annex`, `AnnexPlan`, `AnnexChair`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass` and `BackGlass` in `Assets/Town/Runtime/BuildingInteriors.cs`;
- the `annex` entries in `daylight.json`, and the `annex_car_park` anchor in `TownPockets.cs`;
- the locals' files for chloe, alicia, may, nadia, vic, dale, walt and sam.

Taken as given: `TownBatch.Verify` passes. Every anchor is on the NavMesh, every door is clear and the back-door trip works.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | The shots alone tell you it is a post-war county office on a double-loaded plan. But the hall still reads as a hospital corridor, and the deputy's room and the clinic are built from the same module: a square room with an open double door facing one back window |
| One building | 4 | The back windows agree inside and out in place, size and sill, and the street through the front windows matches the street outside. But the outside's stone door surround shows on the inside, there is still no street shot of the front, and the reading has left and right the wrong way round |
| Built in | 4 | It has a real skeleton: the counter with its glass and staff gates, the vestibule screen, the vault, the glazed partition, the sink run, convectors, troffers and a locked stair door. But the vault door, the fountain, the sink, the scale and the couch curtain all read as something else |
| Specific (stage 1 level) | 4 | A county satellite office laid out for the people in the files: Chloe's stool and knee space, Alicia facing her door with a chair for Vic, May facing her patient with no desk between them, and public rows for Sam |
| Light (sources only) | 4 | You can see the troffers, lit and dead, plus the vault bulb, the deputy's lamp, and daylight at the front and back windows. They match the reading and the `annex` mood. Mood itself is stage 2 |
| Works in play | 4 | All three conversations work now: the counter, the clinic and the board room. Only the deputy's desk is clumsy, because a CRT sits dead centre between Alicia and her visitor |
| Serves the game | 4 | Alicia's open door looks across the office to Chloe's window. Chloe's window looks over the waiting bench. May's open doors look onto the corridor chairs. The locked stair door says "cuts" |
| **Average** | **4.00** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met, exactly at the bar** | |
| **Result** | **PASS** | Passes only just. Fix defects 1 to 4 before stage 2 dresses the rooms |

I did not score Lived in, traces of named people, wear or lighting mood. Those are stage 2.

## What it reads as having been built as

My note, written before I read any doc: *"A purpose-built small county office from the 1960s or 70s. A public corridor runs from a glazed front lobby to a steel back door. Off it are a glass-screened clerk's counter with a back office and a records vault, a meeting room with a lectern, a small nurse's room and a deputy's office."*

That matches the reading: a 1962 county annex on the double-loaded civic plan.

What tells you what the building is for:
- the vestibule screen with its transom and the street doors beyond it (`waiting_stand`, `waiting_seat`);
- the hall running straight through to the steel back door (`inside_stand`);
- the long walnut counter with its security glass, posts and spindled staff gates (`counter_ots`, `annex_ots`);
- the vault opening off the clerk's office (`vault_ots`);
- the board room with its flag, five chairs facing the room, rows of chairs and a lectern (`board_ots`).

My one misreading was the hall. I took it for a corridor, not a public hall. At 4.2 m wide, with white tile and nothing on its walls but one notice board, it still looks like a hospital corridor (`inside_stand`, `waiting_stand`). The reading's 1962 asphalt-tile layer does not show. The floor looks like new ceramic.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, for the hall and the office. Less so for the back rooms.**

These stay when the furniture goes, and together they still say "county office":
- the vestibule screen with its transom and the hinge blocks of its missing doors;
- the counter with its glass, posts, paper shelf and gates;
- the concrete vault front with its steel door;
- the deputy's partition, glazed above the dado;
- the clinic's sink run with the boxed pipe;
- convectors under the front windows;
- the troffer ceiling;
- the stair hall partition with its padlocked door.

The weak spots:
- **The board room.** Empty, it is a carpeted room with front windows. The flag, the board's table and the lectern are all furniture.
- **The deputy's room and the clinic.** Each is a 3.6 m box with a 1.7 m double door opposite a single back window. Compare `deputy_stand` with `clinic_stand`. Only the sink run tells them apart.
- **The stair.** It is the building's biggest fixed element, and it is now fully shut behind the partition. Seen from the hall, only a distant dark door is left of it, in `annex_stand` and `annex_seat`. That is honest, but it is invisible.

## Defects, ranked

1. **A CRT sits dead centre between Alicia and her visitor.** The `office_desk` prop is placed square between the two anchors, so its monitor is on the line between their faces.
   - From the visitor's seat, the monitor's back fills the middle of the frame where Alicia's face should be (`1200_annex_deputy_visitor_seat.jpg`).
   - From Alicia's seat, its screen fills the place where the visitor's face should be (`1200_annex_deputy_seat.jpg`, `1200_annex_deputy_stand.jpg`).
   - The over-the-shoulder shot from the visitor only just clears it: the top of Alicia's chair back shows at the top of the monitor (`1200_annex_deputy_visitor_ots.jpg`).

   Fix: turn the monitor to the window side of the desk, at an angle, and leave the line between the two chairs clear. Or swap it for the radio set and papers.
2. **The CRT mesh is broken from behind.** Its back is open or inside out, and you can see through it to the chair behind. It looks crumpled from above. Shots: `1200_annex_deputy_visitor_seat.jpg`, `1200_annex_deputy_visitor_stand.jpg`, and the clerk's CRT in the foreground of `1200_annex_vault_ots.jpg`. Fix: close or double-side the back of the `office_desk` monitor, or replace the prop.
3. **The vault still does not read as a vault.**
   - The door is a grey slab with grooves and a block handle, with no wheel and no bolt work, though the reading promises "its wheel and handle". Shots: `1200_annex_vault_stand.jpg`, `1200_annex_vault_seat.jpg`, `1200_annex_vault_ots.jpg`.
   - Inside, the walls above the shelves are the building's painted green plaster, and the ceiling is acoustic tile with a pendant. It is not poured concrete. Shot: `1200_annex_vault_seat.jpg`.
   - The "deed books" are the saturated retail `books` picture. They read as supermarket or library stock. Shot: `1200_annex_vault_stand.jpg`.

   Fix: add a wheel and bolt bars to the door's inner face. Line the vault's back wall and ceiling with `concrete`. Give the deed books their own picture: tall, dull canvas spines with year labels.
4. **The clinic's fittings misread.**
   - The sink run uses the red `counter` material and reads as a shop counter. The tap reads as a post. Shots: `1200_annex_clinic_patient_stand.jpg`, `1200_annex_clinic_patient_seat.jpg`.
   - The beam scale reads as a coat stand (`1200_annex_clinic_stand.jpg`, `1200_annex_clinic_seat.jpg`).
   - The locked fridge is a plain pale cube (`1200_annex_clinic_stand.jpg`, left foreground).
   - The couch curtain is one 0.55 m blue panel hanging at the head end. It reads as a banner, not a curtain (`1200_annex_clinic_patient_ots.jpg`, `1200_annex_clinic_patient_stand.jpg`).

   Fix:
   - a white or grey laminate cabinet run with a gooseneck tap and a basin you can see;
   - a scale with a platform and a beam at chest height;
   - a fridge with a door line and the hasp at the front;
   - a curtain gathered in folds and wider than one panel.
5. **The deputy's room and the clinic are still the same room.** Both have a pair of 1.7 m doors standing open, a chair in the middle facing them, and one window behind (`1200_annex_deputy_stand.jpg` against `1200_annex_clinic_stand.jpg`, and `1200_annex_deputy_visitor_ots.jpg` against `1200_annex_clinic_patient_ots.jpg`). The 1.7 m pairs are there for the agent's width, which is fine, but nothing else separates the two. Fix: change one of them. For example, hang the deputy's pair as one wide leaf with a sidelight, or put the clinic's door off centre beside the sink run, so the two rooms differ in shape and not only in furniture.
6. **Everything is dead square.** Every desk, chair, stool, table and the lectern stands at 0, 90, 180 or 270 degrees, in every shot (`1200_annex_board_ots.jpg`, `1200_annex_counter_stand.jpg`, `1200_annex_deputy_visitor_ots.jpg`, `1200_annex_clinic_patient_ots.jpg`). `AnnexChairPiece` rounds the yaw to the nearest axis, so it cannot do anything else. Stage 1 item 7 and the ranges ask for most large pieces 1 to 5 degrees off square. Fix: let `AnnexChairPiece` take any yaw. Put the visitor's chair, the patient's chair, the clerks' chairs and a few stacking chairs a few degrees off.
7. **The outside's stone door surround shows inside.** From the hall side of the vestibule screen, the street door sits in a stone surround set into the green plaster (`1200_annex_front.jpg`). Fix: stop the plaster cut-out at the door frame, or give the door a painted inside casing. Also take a real street shot of the front. There is still none, so the front bays cannot be checked from outside.
8. **The reading has the sides the wrong way round.** `reading.md` says that from the street door "the counter is the long opening on the left" and the board room is on the right. In the build the counter is on the right as you walk in, and the board room doors are on the left (`1200_annex_inside_stand.jpg`). Fix the reading, including "the two on the left light the clerk's office".
9. **The drinking fountain still reads as a box.** From up the hall it is a small dark box on a stick (`1200_annex_inside_stand.jpg`, right, by the back wall). Close to, it is a grey block (`1200_annex_back_inside.jpg`, bottom right). Fix: a stainless bowl with a bubbler, in a shallow recess with a tiled back.
10. **The hall has no 1962 layer underfoot.** The `lino` reads as new white ceramic (`1200_annex_inside_stand.jpg`, `1200_annex_waiting_stand.jpg`), so the reading's asphalt tile is not visible. Fix: a mottled dark asphalt-tile material, 9 inch squares, with a contrasting border along the walls.
11. **The back facade has a fire-escape landing with no way down.** In `1200_annex_back_outside.jpg` a steel landing hangs at first-floor level. Its single post stops in mid-air over the ground-floor window head, and there is no ladder or stair. Fix: add a drop ladder or a stair, or take the landing off.
12. **Minor.**
    - The board's name cards are chunky white bricks (`1200_annex_board_stand.jpg`).
    - The gun locker stands in front of most of the deputy's west glazing, so the office sees less of her room than the reading says (`1200_annex_deputy_stand.jpg`, left).
    - The `car_park` anchor stands at the kerb looking across Mill Street. Neither the lot nor the Annex is in frame (`1200_annex_car_park_stand.jpg`).
    - May's and Alicia's files say the counter is "through the wall" from the clinic. In the plan, only the deputy's room is.

## Credit where due

- **The private conversations are fixed.**
  - May now sits with no desk between her and the patient, turned from her writing table. The patient's chair faces her, and both are framed cleanly (`1200_annex_clinic_patient_seat.jpg`, `1200_annex_clinic_patient_ots.jpg`).
  - Alicia now sits with her back to the window, facing her door, with a visitor's chair across the desk. That is exactly how a deputy sits (`1200_annex_deputy_visitor_ots.jpg`).
- **The board room is fixed.** The camera is clear, the lectern stands in front of the public rows facing the board, and from it the speaker sees all five seats (`1200_annex_board_stand.jpg`, `1200_annex_board_ots.jpg`).
- **Chloe has her place.** There are stools at the windows, the clerk's side of the counter is open with a paper shelf, and the staff gates read as gates with rails and spindles (`1200_annex_ots.jpg`, `1200_annex_counter_ots.jpg`).
- **The sightlines carry the story.**
  - From Alicia's chair you see through her doors and across the office to the counter (`1200_annex_deputy_seat.jpg`).
  - From Chloe's window you see the waiting bench where Nadia will sit (`1200_annex_seat.jpg`).
  - From May's chair you see the corridor chairs where Walt will wait (`1200_annex_clinic_seat.jpg`).
- **The back windows agree inside and out.** In `1200_annex_back_outside.jpg` the two openings have different sills: the left one is lower, the right one is higher. That matches the 1.0 m and 1.2 m sills inside. The deputy's room shows through the left window.
- **The street outside agrees.** The same white van and street show through the board room's and the office's front windows (`1200_annex_board_ots.jpg`, `1200_annex_counter_stand.jpg`) and in the `car_park` shots.

## Fixes, in priority order

1. Take the CRT off the line between Alicia and her visitor, and mend or replace the broken monitor mesh (defects 1 and 2).
2. Make the vault a vault: a wheel and bolt work on the door, concrete inside, and deed-book spines (defect 3).
3. Make the clinic's fittings read: the sink, the scale, the fridge and the curtain (defect 4).
4. Turn furniture a few degrees off square, starting with the four conversation chairs (defect 6).
5. Make the deputy's room and the clinic differ in their fixed shape (defect 5).
6. Fix the inside casing of the street door, take a street shot of the front, and correct the sides in `reading.md` (defects 7 and 8).
7. The fountain, the hall floor, the fire-escape landing and the minor points (defects 9 to 12). These can go with the stage 2 work, as long as they are not dressed over.
