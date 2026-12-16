# Corbin County Annex: stage 1 (base interior) evaluation 6

Evaluator: independent, tree at `df3eb07`. Evidence: the 34 shots in `Docs/Interiors/annex/` (12:00 only) and `interiors.txt`, then the playbook (`interior.md`, stage 1), `Docs/Architecture/annex/reading.md`, the `Annex`, `AnnexPlan`, `AnnexChair`, `Room`, `Shell`, `Troffer`, `FrontGlass` and `BackGlass` code in `BuildingInteriors.cs`, the civic front in `BuildingBuilder.cs`, the `annex` mood in `daylight.json`, and the files of chloe, alicia, may, nadia, vic, dale, walt and sam.

## Verdicts

| Criterion | Score | Why |
| --- | --- | --- |
| A real plan | 4 | Reads as a purpose-built small county office from the shots alone: vestibule screen, a hall straight through, a clerk's counter with glass, a records vault, a glazed deputy's room, a board room. Held back from 5 because the stair to a whole second floor is hidden behind the clinic at the end of a cross corridor. From the hall, nothing shows that this is a two-storey building. |
| One building | 4 | The front bays (`FrontGlass` follows the civic inset: 1.5 m of glass, sill 0.9 m) and the back windows (shared `BackGlass`, sills 1.0 m and 1.2 m) are computed by the same code inside and out. The office and board-room windows show Mill Street, the same white van and the Lo-Mart. The back elevation shows lit rooms, a dumpster that also appears through the deputy's window, and a shut upper floor with a boarded window. The street look-in could not be checked because `annex_front` failed. |
| Built in | 4 | Well over five fittings: the counter with plinth and security glass, the vestibule screen with transom and leftover hinges, the concrete vault with a steel door, the deputy's partition glazed above the dado, the drinking fountain, the clinic sink run with a boxed pipe, the dog-leg stair with well and chain, radiators, troffers and skirting. Several read poorly on screen (see defects 3, 7 and 8). |
| Specific | 4 | One deputy's desk in a glass box, a twice-weekly clinic in a converted office, Chloe's window, the board table with name cards and a public lectern: this annex, not any office. |
| Light (sources only, mood is stage 2) | 3 | Sources are marked: troffers with two dead, window fittings, a vault pendant. But the deputy's "desk lamp" is a light with no lamp (defect 4), and the hall reads flat and bright because of its white floor. The fittings vary; the result on screen is mostly even. |
| Works in play | 3 | Routes are wide and every anchor is reached, but the three seated working anchors (Chloe, Alicia, May) have nothing to sit on. Five of ten cameras are pulled in, two of them by door leaves (`annex_board` to 0.97 m, `annex_inside`, `annex_deputy`, `annex_clinic_patient`, `annex_waiting`), and `behind_b` was skipped. |
| Serves the game | 4 | The plan gives play to act on: the glass that shows whether Alicia is in, the bench where Nadia's wait is public, the chained stair to the shut floor, the vault the Kessler deed comes out of, and the clinic tucked away where people can avoid it. It loses a point because the locals' own lines ask for seats that are not there (defect 1). |
| **Average** | **3.71** | |
| **Gate** (4+ on plan, one building, works in play; average 4+; nothing below 3) | Fails on "works in play" (3) and on the average (3.71) | |
| **Result** | **FAIL** | |

"Lived in" is a stage 2 criterion and is not scored here.

## What the building reads as

I wrote this before reading any docs: *a purpose-built 1960s–70s small county government office. A tiled public hall runs front to back, with the clerk's counter behind a glass screen and the office and records vault behind it. There is a board or meeting room, a health department exam room and a sheriff's deputy substation office. The back elevation reads as two-storey concrete.*

That matches the reading's story almost exactly: a 1962 county satellite office on the double-loaded civic plan. The plan carries the identity. The counter, the vault door and the deputy's glazed box were each enough on their own. The one thing I did not take from the inside shots was the upper floor: I only learned it was two storeys from the back elevation.

## Furniture-out test

**Take out all the furniture. Is it still a real room?** Yes, mostly. Without desks and chairs there is still:
- the vestibule screen with its missing doors;
- a 4.2 m hall running from the street door to the back door;
- the counter with its glass and gates;
- the deputy's partition glazed above the dado;
- a concrete vault with a steel door;
- a clinic with a sink run and a boxed pipe;
- a cross corridor;
- a dog-leg stair rising into a dark well.

Those are all walls and fittings, so this is a building and not a box. It is weakest at the stair, which belongs to the empty plan but cannot be seen from any place a player stands. With the furniture out, the board room becomes the one plain rectangle.

## Defects, ranked

1. **No seats at the seated working anchors.**
   - The office has no chair or stool anywhere. That covers Chloe's place at the counter (the code comment says "a clerk on a stool"), the two clerks' desks, Alicia's desk and May's desk. The only seats in the building are `AnnexChair` in the board room and the two `waiting_chairs` benches.
   - The locals' own lines need seats that are missing: Chloe's "I saved you the good stool" and "Sit, sit", a chair for Vic at Alicia's desk, and "the man in the chair" in May's clinic.
   - Shots: `1200_annex_deputy_seat.jpg`, `1200_annex_clinic_seat.jpg`, `1200_annex_counter_stand.jpg`, `1200_annex_seat.jpg`.
2. **Cameras crowded by door leaves and partitions.**
   - `annex_board` is pulled in to 0.97 m.
   - Door leaves pull in three cameras: `annex_inside` (Leaf_L, 1.44 m), `annex_deputy` (Leaf_L, 1.78 m) and `annex_clinic_patient` (Leaf_R, 1.29 m).
   - `annex_waiting` is pulled in to 1.94 m, and `behind_b` was skipped.
   - Shots: `1200_annex_board_ots.jpg`, `1200_annex_inside_ots.jpg`, `1200_annex_clinic_patient_ots.jpg`, `1200_annex_deputy_ots.jpg`, plus `interiors.txt`. The doors that swing into these sightlines are a plan problem, separate from the known limit on doorway width.
3. **The counter gates read as stacked doors.** The gates are standard `door_flat` leaves with vision panels, cut to 1.0 m. The deputy's full-height pair stands directly behind them, so from the hall you see a half pair of doors in front of a whole one. Real counter gates are plain flap or half-height panelled gates. Shots: `1200_annex_counter_ots.jpg`, `1200_annex_waiting_ots.jpg`, `1200_annex_ots.jpg`.
4. **Phantom desk lamp in the deputy's room.** `r.Light("lamp", ...)` adds a light with no lamp model. The result is a warm glow on the wall by the window with no visible source. The only object near it is the black radio box with its aerial, which reads as the lamp's stand. Shots: `1200_annex_deputy_ots.jpg`, `1200_annex_deputy_stand.jpg`, `1200_annex_deputy_seat.jpg`.
5. **The upper floor and stair cannot be seen from inside.**
   - The stair is behind the clinic, at the far end of the cross corridor, and no shot shows it.
   - From the code, the geometry is sound: 0.18 m rise and 0.28 m run, a full-width half landing, a well open over the stair hall, a handrail and a chain.
   - On a building whose upper floor was county offices, the public stair would normally rise from the hall or the vestibule. Here the hall gives no sign of the shut floor, which is half of the reading's story line.
   - Shots: `1200_annex_stand.jpg`, `1200_annex_inside_stand.jpg` (the corridor ends on a blank wall).
6. **The working desks face the wall.** Alicia's desk anchor (yaw 180) puts her back to her door and to the office glass. May's (yaw 180) puts her back to the couch and the patient. A deputy faces the door, and a nurse turns to the patient. This undercuts the reading's "so the office can see whether she is in". Shots: `1200_annex_deputy_ots.jpg`, `1200_annex_clinic_ots.jpg`.
7. **The drinking fountain reads as a box.** The reading calls it recessed, but the recess is a 0.05 m strip, so the stainless block looks like a low bin or a pedestal box. Shots: `1200_annex_back_inside.jpg`, `1200_annex_inside_stand.jpg`.
8. **The clinic's fittings read wrongly.** The tap and the white dispenser box above it read together as a table lamp on the cabinet. The beam scale reads as a coat stand, and the sink basin cannot be seen. Shots: `1200_annex_clinic_patient_stand.jpg`, `1200_annex_clinic_patient_ots.jpg`, `1200_annex_clinic_ots.jpg`.
9. **The vault does not read as a vault.** The steel door has no wheel, although the reading promises "wheel and handle". The deed books use the saturated rainbow `books` picture, which reads as library or shop stock, not canvas-spined deed volumes. Shots: `1200_annex_vault_stand.jpg`, `1200_annex_vault_seat.jpg`, `1200_annex_vault_ots.jpg`.
10. **The floor contradicts the reading.**
    - The hall and the clinic share the same bright, large-format white tile.
    - The reading gives 1962 asphalt tile for the hall and sheet vinyl for the clinic.
    - The white tile is also why the hall looks evenly lit.
    - This is mostly a stage 2 surface, but the reading claims it as a stage 1 time layer.
    - Shots: `1200_annex_inside_stand.jpg`, `1200_annex_waiting_stand.jpg`, `1200_annex_clinic_ots.jpg`.
11. **Radiators instead of convectors.** The reading calls the front-window heaters convectors, but the code draws cast-iron column radiators. Small, but the reading and the build disagree. Shot: `1200_annex_board_ots.jpg`.

Known limits, noted and not counted against the score: doorways of 1.5 to 1.9 m for the 0.5 m agent radius; 12:00 shots only; the failed `annex_front` shot; `annex_car_park` is an outdoor anchor facing away; no anchor faces the stair.

## To pass

- Put chairs or stools at Chloe's window, on the public side of the counter, at both clerks' desks, at Alicia's desk (with a visitor chair) and at May's desk (with a patient chair).
- Turn Alicia and May toward their doors and their visitors.
- Hang the paired doors so their leaves stay out of the anchors' camera lines, and recheck `annex_board`.
- Then rescore "works in play". Defects 3 to 5 would lift "built in" and "a real plan" toward 5.
