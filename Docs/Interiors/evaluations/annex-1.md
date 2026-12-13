# Corbin County Annex: base interior, evaluation 1

Stage 1 (base interior). Tree at c4e86e1. Evidence: the 34 shots in `Docs/Interiors/annex/` (12:00 only) and `interiors.txt`, then `Docs/Architecture/annex/reading.md`, the `Annex`, `AnnexPlan`, `Shell`, `Troffer`, `FrontGlass` and `BackGlass` code in `Assets/Town/Runtime/BuildingInteriors.cs`, the civic front in `BuildingBuilder.cs`, the `annex` mood in `daylight.json`, and the locals' files (chloe, alicia, may, nadia, vic, dale, walt, sam).

## Verdicts

| Criterion | Score | Why |
| --- | --- | --- |
| A real plan | 4 | Before I read anything, it read as a purpose-built small county office: a hall straight through, a public counter, a records vault, a back office, a board room. The furniture-out test passes. Points off: a stair that stops at the ceiling (code), and a counter that is a solid block. |
| One building | 4 | The back windows agree from both sides: from the car park you can see the deputy's door and the clinic curtain, and the sills differ as written (1.0 m and 1.2 m). From inside, the front windows look out on Mill Street and the Wash-O-Mat. Points off: the inside face of the front wall is the weathered outside stone, rain streaks and all. The front could not be checked from the street. |
| Built in | 4 | Counter with security glass and speaking grilles, vestibule screen with transom, concrete vault with steel door and shelving, a deputy's partition glazed above the dado, a recessed fountain between fins, a clinic sink run with boxed pipe, radiators and sills under the front windows, troffers, and skirting. Clearly more than five. |
| Specific (as a plan) | 4 | A room for every activity in the files: Chloe's window, Alicia's desk behind glass with a radio and gun locker, May's clinic with sink, fridge and couch, a bench for Nadia, a board room for Sam's meeting, the vault for the Kessler deed. Traces of the people themselves are stage 2. |
| Light (where it comes from) | 3 | Sources are planned: windows front and back, troffers with one dead in the office and one over the stair, a vault bulb. But the deputy's "lamp" is light with no lamp, a bright pool on the wall from nothing (`deputy_stand`, `deputy_ots`). At noon the hall and board room are flat and even. Mood is stage 2, so that alone costs nothing. |
| Works in play | 3 | Usable, but the main conversation is compromised. The game sends everyone to `annex`, and from there an opaque black grille hangs at face height across the counter, behind hazy glass. Several anchors face the wrong thing: the waiting anchor faces a blank wall, 0.8 m off its bench; the vault anchor faces the back of the vault door. The camera is pulled in at 5 of 10 anchors. |
| Serves the game | 4 | The plan stages the relationships: Chloe behind glass with the public on the other side; Alicia's glazed room, so the office can see whether she is in; the clinic by the back door for Walt's drop-off; the vault where the Kessler file is pulled. |
| Lived in | n/a | Stage 2 |

**Average:** 26 / 7 = **3.71**

**Gate:** a real plan 4 (needs 4: met), one building 4 (needs 4: met), works in play 3 (needs 4: **not met**). Nothing is below 3. Average 3.71 (needs 4: **not met**).

**Result: FAIL**

## What it reads as (written before reading any docs)

A small, single-purpose county services office from the 1960s, built for its job rather than converted. You come in through a glass vestibule into a long tiled hall that runs straight through to a steel back door. Down one side runs a walnut public counter with security glass, and behind it a carpeted clerks' office with filing cabinets, a records vault with an open steel door and ledger shelving, and a deputy's office glazed to the clerks. Across the hall is a board room with stacking chairs facing a table, and at the back a cross corridor leads to a small nurse's exam room. The drop ceiling, troffers and wood-panelled counter date it plainly. From the car park the building is two storeys, with the upper floor's windows dark or boarded, which suggests the top is out of use. Reading the docs afterwards confirmed all of this. The one thing the shots never showed is the stair.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

Yes, mostly. Even empty, the hall, the counter with its glass, the vestibule screen, the concrete vault with its door opening, the glazed dado partition, the gated staff opening, the fountain recess, and the clinic's sink run with its boxed pipe all say "county office, 1962". Someone would know what the building was for without a single desk in it. Two things weaken that:

- The **stair** is the only way up to a second floor the exterior clearly has. In code it climbs into the tile ceiling, with no well, no door and no gate at the bottom (`BuildingInteriors.cs`, the comment "it stops a riser short of the floor above, where its well will be"). It is never seen in any shot. A stair to a closed floor needs a door at the top or a locked gate at the foot, and an opening in the ceiling. As built, it is a stair no builder would build.
- The **inside of the front wall** in the board room and clerks' office is not plastered or painted. It is the outside stone, rain streaks and all (`board_stand`, `board_seat`, `board_ots`, and the right-hand wall in `counter_stand`). `Shell` lines the side and back walls but not the front. Empty, that wall reads as outside.

## Defects, ranked

1. **Opaque black speaking grilles at face height on the counter glass.** The 0.14 m "metal" box sits dead centre in Chloe's eye line, about 0.25 m from her anchor, and fills the middle of the frame. It also sits between the two people at `annex` / `annex_counter`, the anchor the game sends everyone to, and reads as a black void, not a grille. Shots: `1200_annex_stand.jpg`, `1200_annex_seat.jpg`, `1200_annex_counter_stand.jpg`, `1200_annex_counter_ots.jpg`, `1200_annex_ots.jpg`.
2. **The stair goes up into the ceiling.** No well, no door at the top, no gate at the bottom, and it does not reach the upper floor the exterior shows. Not photographed: no anchor or shot covers the stair hall, which is itself a gap. Source: code, and `1200_annex_back_outside.jpg` for the second storey.
3. **The front wall's inside face is weathered exterior stone,** with rain-streak staining indoors, in the board room and the clerks' office. This is an inside/outside material mismatch on the biggest wall in two rooms. Shots: `1200_annex_board_stand.jpg`, `1200_annex_board_seat.jpg`, `1200_annex_board_ots.jpg`, `1200_annex_counter_stand.jpg`.
4. **The vault anchor faces the back of the vault door.** `annex_vault` (facing 215) looks straight into the swung-open door slab, so the deed books it is meant to "look in at" are hidden. The door also reads as a black wardrobe or fridge: flat slab, bar handles, the wheel too small to see. Shots: `1200_annex_vault_stand.jpg`, `1200_annex_vault_seat.jpg`; compare `1200_annex_vault_ots.jpg`, where the vault does read.
5. **The waiting anchor is off its bench and faces a blank wall.** `annex_waiting` is 0.8 m in front of the chairs, facing the fountain wall, so a seated local sits on nothing. Her view is a pipe and a fountain, not the counter or the clinic door. The camera is pulled in to 1.06 m. Shots: `1200_annex_waiting_stand.jpg`, `1200_annex_waiting_seat.jpg`, `1200_annex_waiting_ots.jpg`.
6. **The first view from the door is cut by the vestibule.** `annex_inside` sits 0.1 m behind the vestibule screen, so the propped leaves stand edge-on as two black bars down the middle of the frame, with black blocks in the seated foreground. The hall, counter and back door beyond are right; the anchor placement is not. (The `inside_ots` blockage is a known limit and not counted again.) Shots: `1200_annex_inside_stand.jpg`, `1200_annex_inside_seat.jpg`.
7. **The deputy's desk lamp is light with no lamp.** A bright warm pool falls on the wall right of the window with no fitting in the room. The radio set also overhangs the back corner of the desk and looks like it floats. Shots: `1200_annex_deputy_stand.jpg`, `1200_annex_deputy_seat.jpg`, `1200_annex_deputy_ots.jpg`.
8. **The counter is a solid walnut block on both faces.** The clerk's side has no work shelf, knee space or stool, so Chloe stands at a 1.05 m block all day with her desk 1.75 m behind her. The clerk's side looks like the public face. Shots: `1200_annex_ots.jpg`, `1200_annex_seat.jpg`.
9. **`reading.md` has its left and right reversed.** It says the counter is on the left walking in, the board room doors on the right, and, seen from the street, the clerks' office windows on the left. The shots and code put the counter on the right walking in (west) and the board room on the left (east), so from the street the clerks' office is on the right. The stage 1 reading must describe the built room. Shot: `1200_annex_inside_stand.jpg`.
10. **Camera collisions at half the anchors.** The camera is pulled in at board (0.97 m), clinic (2.36 m), clinic_patient (2.10 m), deputy (1.78 m, by a door leaf) and waiting (1.06 m), and `behind_b` was skipped. The board anchor is 1.0 m off the hall partition, which leaves no room behind it. Source: `interiors.txt`; `1200_annex_board_ots.jpg`.
11. **The board room table has no seats for the board,** and there is no county seal (the code comment promises one; the end wall carries a notice board). The public rows face an empty table. Shots: `1200_annex_board_stand.jpg`, `1200_annex_board_ots.jpg`.
12. **The `waiting_chairs` prop has torn chair-back geometry.** The end seats of every row show ragged mesh. Shots: `1200_annex_board_stand.jpg`, `1200_annex_board_seat.jpg`, `1200_annex_board_ots.jpg`.
13. **The clinic and the deputy's room repeat one composition:** the same desk, beige CRT and paper stack centred under the back window. Minor for stage 1, but they read as copies. Shots: `1200_annex_clinic_stand.jpg`, `1200_annex_deputy_stand.jpg`.
14. **Exterior: a fire-escape platform with no stair or ladder** at the back upper floor. The reading does not mention it. Shot: `1200_annex_back_outside.jpg`.

## Not penalised (known limits)

- The doorways are 1.5 to 1.9 m wide, because the navigation agent has radius 0.5.
- Shots are at 12:00 only, so there is no after-dark check.
- `annex_front` failed (the street camera ended up at the door), so the front was checked from inside and in code only: five bays, the door in the middle bay, four 1.5 m civic windows at a 0.9 m sill, which agrees with `FrontGlass`.
- `annex_car_park` is an outdoor anchor that faces away.
- `annex_inside_ots` is blocked by a door leaf.

## What would move it to a pass

- Make the grilles see-through, or move them off the line between the two anchors.
- Line the inside of the front wall.
- Give the stair a well and a door at the top, or a locked gate at its foot, and shoot it.
- Put `annex_waiting` on the bench facing the counter.
- Turn `annex_vault` so it looks past the door into the vault.
- Move `annex_inside` a metre into the hall.
- Add a lamp to the deputy's desk.
- Correct the handedness in `reading.md`.
