# Corbin County Annex: base interior evaluation 5 (stage 1)

Evaluator: independent, tree at df3eb07. Evidence: the 34 shots at 12:00 in `Docs/Interiors/annex/` and `interiors.txt`, then the playbook (stage 1), `Docs/Architecture/annex/reading.md`, `Annex`, `AnnexPlan`, `AnnexChair`, `Room`, `Shell`, `Troffer`, `FrontGlass` and `BackGlass` in `BuildingInteriors.cs`, the civic front in `BuildingBuilder.cs`, the `annex` mood in `daylight.json`, and the files for chloe, alicia, may, nadia, vic, dale, walt and sam.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A double-loaded post-war civic office you can read from the shots alone, but the hall reads as a corridor, and the deputy's room and the clinic are the same room twice |
| One building | 4 | The back windows, the front bays and the street view all agree inside and out. The stair stops about five risers short, under a ceiling painted black instead of a real well, and the street front could not be checked |
| Built in | 4 | The counter with its glass, the vestibule screen and transom, the vault, the glazed partition, the sink run, the convectors, the troffers and a real dog-leg stair. Several of them read as something else in the shots |
| Specific (stage 1 level) | 4 | Clearly a county satellite office, not just any office. Chloe has no stool and the clerk's side of the counter is a plank wall |
| Light (sources only) | 4 | Windows, troffers lit and dead, the vault bulb and the deputy's lamp are all marked and visible. Mood is left to stage 2 |
| Works in play | **3** | Usable, but the two private-desk conversations happen to someone's back, four of the ten cameras are pulled in (one to 0.97 m) and the lectern blocks the board table |
| Serves the game | 4 | The glass lets Chloe see whether Alicia is in, Nadia waits on the shared bench in Chloe's view, the board room is set up for Sam's bus loop, and the chained stair says "cuts" |
| **Average** | **3.86** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | Works in play is 3, and the average is under 4 |
| **Result** | **FAIL** | |

Lived in is not scored because it is a stage 2 criterion. Traces of named people and lighting mood are also left to stage 2.

## What it reads as having been built as

My note, written before I read any docs: *"A small purpose-built county service building from the 1960s or 70s. A tiled public hall or corridor runs through it, with a clerk's office behind a glazed counter, a records vault off that office, a meeting room with the flag, a deputy's office and a nurse's exam room. There is a back door to a car park, and it is two storeys outside."*

That matches the reading almost exactly: a 1962 stone county annex on the double-loaded plan. The plan reads well. The vestibule screen with its transom (`waiting_stand`, `waiting_seat`), a hall straight through to the steel back door (`inside_stand`), the long counter with security glass and paper slot (`counter_ots`, `annex_stand`), the vault opening off the clerk's office (`vault_ots`), the glazed deputy partition beside it, and the board room with the flag and the board's table facing rows of chairs (`board_stand`) all tell you what the building is for. Only the time layers are weak in the shots. The carpet tiles over the office floor show, but the "asphalt tile" hall looks like new white ceramic, and the removed inner doors are only four hinge blocks.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Mostly yes.** These are fixed elements, and they survive with the furniture gone:
- the vestibule screen;
- the counter with its glass and gates;
- the concrete vault with its steel door and frame;
- the glazed partition with its dado;
- the sink run with the boxed pipe;
- the convectors under every front window;
- the troffer ceiling;
- the dog-leg stair.

Together they still say "county office". The weaknesses:
- Without furniture, the board room becomes a generic carpeted room with two windows. Only the flag and the board's table give its use away, and both are furniture.
- The deputy's room is a box with a window, a door and a metal cabinet.
- The deputy's room and the clinic are near copies. Each is a square room with one window centred on the back wall and a desk centred under it facing the glass.
- The stair, the best piece of fixed structure, cannot be seen in any shot. In code it ends at a ceiling painted black.

## Defects, ranked

1. **The two private-desk conversations are set up backwards.** May's desk and Alicia's desk both face their back windows. Both anchors (`annex_clinic` and `annex_deputy` at 180) look at the glass, and `annex_clinic_patient` (215) is "turned to May" but looks at her back and her monitor. There is no visitor or patient chair at either desk. Vic brings his photographs to Alicia's desk, and Walt has a follow-up at May's, but no visitor or patient has anywhere to sit, and the camera frames a window rather than a face. Shots: `1200_annex_clinic_patient_ots.jpg`, `1200_annex_clinic_patient_stand.jpg`, `1200_annex_deputy_ots.jpg`, `1200_annex_clinic_ots.jpg`.
2. **The stair is faked at the top.** In code, the dog-leg rises 16 risers to about 2.88 m, against a ground storey of about 3.8 m outside, so it is about five risers short, not "a riser short" as the comment says. It then meets a `plain_dark` quad painted onto the ceiling plane instead of a real opening through a slab. No anchor or shot shows it, so the building's main fixed element and its "shut floor" story are invisible in play. (Judged from code, as instructed.)
3. **The cameras are tight in four of the ten anchors.** `annex_board` is pulled to 0.97 m by the shell, because the anchor is 1.0 m from the hall partition. `annex_clinic_patient` is pulled to 1.29 m by a door leaf, `annex_inside` to 1.44 m and `annex_deputy` to 1.78 m, and `behind_b` was skipped. Shots: `1200_annex_board_ots.jpg`, `1200_annex_clinic_patient_ots.jpg`, `1200_annex_deputy_ots.jpg`, `interiors.txt`.
4. **The deputy's room and the clinic are the same room.** Each has the same `office_desk`, the same CRT and paper stack, centred under a window of the same size and facing it. Shots: `1200_annex_deputy_seat.jpg` against `1200_annex_clinic_seat.jpg`, and `1200_annex_deputy_stand.jpg` against `1200_annex_clinic_stand.jpg`. The clinic should be organised around the couch, the sink and the patient, not around a desk at the window.
5. **The staff gates read as shrunken doors.** The "waist-high gates" are `door_flat` leaves squashed to 1.0 m, with panels and vision lights. The deputy's full-height pair hangs 0.3 m behind them, so the gate reads as a stack of doors. Shots: `1200_annex_counter_ots.jpg`, `1200_annex_ots.jpg`, `1200_annex_inside_stand.jpg`.
6. **The board room lectern is pushed against the middle of the board's table.** It is 1.0 m from the table edge and hides the centre chair and the gavel from every public seat. Shots: `1200_annex_board_seat.jpg`, `1200_annex_board_stand.jpg`, `1200_annex_board_ots.jpg`. The public comment lectern belongs in the aisle, with space to stand at it.
7. **Chloe has no seat, and her side of the counter is solid.** Her file has her "doing your nails under the counter", and the reading's 0.92 m counter is "so a clerk on a stool is level". There is no stool, and the clerk's face of the counter is a plank wall with no knee space, shelf or drawers. Seated, the counter edge fills half the frame. Shots: `1200_annex_seat.jpg`, `1200_annex_ots.jpg`.
8. **Clinic fittings misread.** The tap and the white box above the sink read as a table lamp on a red shop counter (the `counter` material), and the locked fridge reads as a plain grey cube. Shots: `1200_annex_clinic_patient_stand.jpg`, `1200_annex_clinic_patient_seat.jpg`, `1200_annex_clinic_ots.jpg`.
9. **The vault does not read as a vault.**
   - The door is a 0.26 m grey slab with grooves and no wheel or bolt work, though the reading promises "its wheel and handle". From the counter it reads as a steel cabinet.
   - The deed books are a saturated, retail-looking "books" picture, closer to supermarket or library stock than canvas-spined deed books.
   - The vault's ceiling is the office's acoustic tile, not concrete.

   Shots: `1200_annex_counter_stand.jpg`, `1200_annex_vault_stand.jpg`, `1200_annex_vault_seat.jpg`, `1200_annex_vault_ots.jpg`.
10. **The drinking fountain reads as a box on a stick,** not a stainless fountain recessed into the wall. Shots: `1200_annex_counter_ots.jpg` (far left), `1200_annex_inside_stand.jpg`, `1200_annex_back_inside.jpg`.
11. **The hall reads as a corridor, not a public hall.** At 4.2 m wide, with white tile and the only waiting places at the far end, it looks like a hospital corridor (`1200_annex_inside_stand.jpg`, `1200_annex_waiting_stand.jpg`). The 1962 asphalt-tile layer that the reading claims is not visible: the floor looks like new ceramic.
12. **One building, minor points.** The front could not be checked from the street (known failure). `1200_annex_front.jpg` shows the stone door surround and the pale green plaster together from inside the vestibule, which needs a look once the street camera works. May's file puts the clinic "through the wall" from the counter, but in the plan it is across the hall and at the back. That is a small mismatch with the files.

Credit where it is due:
- The back windows are a model of agreement. `1200_annex_back_outside.jpg` shows the deputy's brown door and notice through the left window and the clinic's blue curtain through the right, at the same sills as inside.
- The front bays (1.5 m of glass at a 0.9 m sill, two on each side of the door) match `BuildingBuilder`'s civic inset.
- The street seen from the clerk's window matches `1200_annex_car_park_stand.jpg`.

## What would lift it to a pass

- Turn May and Alicia to face their rooms, or give each desk a side chair, so each conversation has a face and a visitor's place.
- Give the stair an anchor and a real opening, or end it honestly at a door or landing.
- Move the board anchor and the lectern off the partition and the table.
- Make the clinic a clinic first and an office second.
