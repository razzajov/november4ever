# Corbin County Annex, base interior: evaluation 2

Stage 1 (base interior), playbook `Docs/playbooks/interior.md` (branch `claude/project-thread-83kkdm`). Tree at c4e86e1. Shots: `Docs/Interiors/annex/`, 34 at 12:00. Evaluator 2, independent of annex-1.

## Verdicts

| Criterion | Score | Why |
| --- | --- | --- |
| A real plan | 4 | A recognisable post-war civic office on the double-loaded plan: vestibule screen, a hall straight through, a public counter in one side with clerks behind, a vault, a glazed deputy's room, an office turned clinic, and a board room. With the furniture out it still reads as a county office. Held back from 5 by a board room that reads as a waiting room and a hall wider than any 1962 builder would have made it. |
| One building | 4 | The back windows and door come from the same list inside and out (`BackGlass`, `BackHoles`), and `back_outside` looks in on the deputy's door and the clinic's blue curtain in the right windows. The front windows come from the same bays (`_windowBays`, `FrontGlass`). Held back by the front wall's inside face, which is the weathered outside stone with rust streaks, and because no shot looks in from the street (`annex_front` failed). |
| Built in | 4 | Counter with plinth and security glass, vestibule screen and transom, a concrete vault with a steel door and shelving, a glazed partition above the dado, a drinking fountain, a sink run with boxed pipes, convectors under every front window, troffers in a tile ceiling, and skirting. Several of these read poorly on screen (see the defects). The stair is in the code but in no shot. |
| Light (sources only, stage 1) | 4 | The sources are clear and agreed: troffers by room, one dead in the office (`counter_stand`) and one over the stair, front and back windows, a bulb in the vault. The deputy's "desk lamp" is a light with no lamp. Mood is left to stage 2. |
| Specific | 4 | Each named use has a place: Chloe's window, Alicia behind glass, May's clinic, Nadia's bench, the board room for Sam's bus loop, the vault for the Kessler deed. One mismatch: May's and Alicia's files put the counter "through the wall" from the clinic, but here the clinic is across a 4.2 m hall. |
| Works in play | **3** | Every anchor is reachable and the doors are wide (a known limit). But at the main anchor, where the game sends everyone, the speaking grille is an opaque black square at face height, right between Chloe and the customer, from both sides. Seated, Chloe looks into the counter top. The vault anchor stares at the back of the door leaf. The waiting anchor stands facing a blank wall, not on the bench. Two black mullions split the first view in two. |
| Serves the game | 4 | From the office you can see whether the deputy is in. The bench, the clinic and the board room each hold a scene the files already need. |
| Lived in | n/a | Stage 2 |

**Average (7 scored): 27 / 7 = 3.86**

**Gate:** "a real plan" 4 (pass), "one building" 4 (pass), "works in play" 3 (**fail**). Average 3.86 < 4 (**fail**). Nothing below 3 (pass).

**Result: FAIL**

## What it reads as (written from the shots, before reading any docs)

The shots show a mid-century county or municipal services office, purpose-built, on one floor in use inside a two-storey stone or concrete shell. Glass doors with PUSH plates and an inner glass screen form a draught lobby. A tiled public hall runs straight through to a steel back door. Down one side is a long timber counter with a glass screen, and behind it an open clerks' office with carpet, filing cabinets and CRTs. In the back corner of that office is a vault, its heavy black door open. Next to the vault is a small glass-fronted office with a window to the car park; it reads as the sheriff's or deputy's room. Across the hall are a room with an exam couch and a curtain on a rail, which reads as a clinic, and a carpeted room with rows of beam seating and a table at the far end, which reads as a meeting or hearing room, though it could pass for a second waiting room. The building's own reading (`reading.md`) agrees with all of this. The vault and the glazed teller-style counter also hint at a small bank, but the deputy's room and the hall plan tip it to civic.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

Yes, mostly. Without the props you still have the vestibule screen across the hall, the long counter with its glass and gate, the concrete vault box with its steel door, the deputy's partition glazed above a dado, the clinic's sink run with boxed pipes, the fountain recess, convectors under sills, and a tile ceiling with troffers laid out room by room. That is a real civic ground floor, not a box. Two rooms go thin with the furniture out. The board room becomes an empty carpeted rectangle: it has no dais and no built bench for the board, and the "county seal" is a notice board. The clinic is a plain office with a sink. That is honest to its story, but it carries little on its own.

## Defects, ranked

1. **The speaking grille blocks the main conversation.** At the `annex` anchor (Chloe) and `annex_counter` (the customer), the grille is an opaque black square at about 1.4 to 1.5 m, at the middle of each window. It sits right over the other person's face from both sides. Every visitor is sent to this anchor, so this is the conversation the building exists for. It should be a small round perforated disc, or lower down. Shots: `1200_annex_stand.jpg`, `1200_annex_counter_stand.jpg`, `1200_annex_seat.jpg` (where it floats at the top of frame).
2. **Seated, Chloe cannot see over her own counter.** The counter top is 1.05 m on both sides, so the seated clerk's eye is level with it and the view is mostly counter face. A real clerk's side drops to desk height (about 0.75 m) or the clerk stands. Shot: `1200_annex_seat.jpg`.
3. **The inside of the front wall is the outside.** In the board room and the clerks' office, the front wall's inside face is the street-side stone, with horizontal coursing and rust drips under the ceiling. Every other wall is painted. Shots: `1200_annex_board_stand.jpg`, `1200_annex_board_ots.jpg`, `1200_annex_counter_stand.jpg`.
4. **The vault anchor faces the door leaf.** It is meant to be "looking in at the deed books", but in both standing and seated views about 60 percent of the frame is the back of the black door slab, and the books cannot be seen. Shots: `1200_annex_vault_stand.jpg`, `1200_annex_vault_seat.jpg`.
5. **The vault door does not read as a vault door.** It is a flat matte-black slab with two bar handles, like a wardrobe or fridge, with no visible thickness, bolt-work or wheel. The concrete walls read as a gridded partition. Shots: `1200_annex_vault_ots.jpg`, `1200_annex_vault_stand.jpg`.
6. **The counter gate looks like doubled doors.** The waist-high gates use the full door texture squashed to 1 m, so the vision panels sit at knee height. A pair of full-height brown leaves stands directly behind and above them, so the end of the counter reads as two door pairs stacked. Shots: `1200_annex_counter_ots.jpg`, `1200_annex_waiting_stand.jpg`, `1200_annex_ots.jpg`.
7. **The waiting anchor is not where people wait.** It stands about 0.8 m out from the bench and faces the fountain on a bare wall, so the "waiting" views show no seat at all. Nadia's check-in scene should sit on the bench. Shots: `1200_annex_waiting_stand.jpg`, `1200_annex_waiting_seat.jpg`, `1200_annex_waiting_ots.jpg`.
8. **The first view is cut in half.** From inside the door, the vestibule screen's two full-height black jamb mullions split the hall view into three strips. The door leaf blocks `annex_inside_ots` (a known limit), and the camera pulls in to 0.08 m. Shots: `1200_annex_inside_stand.jpg`, `1200_annex_inside_seat.jpg`.
9. **The board room is not a board room.** A bare narrow table stands across the far end with no chairs behind it for the board, and a notice board takes the place of the county seal. The flag reads as a sign on a stick. The public sits on airport beam seating, and the end seat of each run has torn mesh. The camera pulls in to 0.97 m. Shots: `1200_annex_board_stand.jpg`, `1200_annex_board_seat.jpg`, `1200_annex_board_ots.jpg`, `1200_annex_behind_a.jpg`.
10. **The drinking fountain reads as a lectern.** It is a box on a single post in the middle of a blank wall, between two thin fins that read as pipes. Shot: `1200_annex_waiting_stand.jpg`.
11. **The stair is never seen.** `reading.md` and `Annex()` build a dog-leg stair at the end of the corridor, but no anchor or shot shows it. It is unverified, along with the claim that it stops short under the tile ceiling without a well. A stair is the one built-in item the playbook names that would make a skeleton here. Shots: none (the corridor is glimpsed in `1200_annex_inside_stand.jpg`).
12. **The clinic curtain is a flat board.** A single narrow blue panel hangs off the rail in front of the window corner and reads as a board, not cloth. Shots: `1200_annex_clinic_ots.jpg`, `1200_annex_clinic_patient_ots.jpg`.
13. **The deputy's desk lamp is light without a lamp.** `Light("lamp")` is placed, but no lamp is modelled, so the light comes from nothing. Shot: `1200_annex_deputy_ots.jpg`.
14. **The clinic is across the hall, not through the wall.** May's and Alicia's files say the counter is "through the wall" from the clinic, but the plan puts the clinic across the 4.2 m hall. Either the plan or the files should change. Shots: `1200_annex_ots.jpg`, `1200_annex_inside_stand.jpg`.
15. **Two desks are the same prop.** The deputy's desk and the clinic desk use one desk, CRT and paper stack, placed the same way under a back window, so the two rooms read alike. Shots: `1200_annex_deputy_stand.jpg`, `1200_annex_clinic_stand.jpg`.

Known limits noted and not penalised again: wide doorways (agent radius 0.5), 12:00 shots only, the failed `annex_front` street shot, `annex_car_park` facing away across Mill Street, and the `inside_ots` door leaf.

## What would make it pass

Fix defects 1, 2, 4 and 7 (the anchors and the counter's sightlines) to bring "works in play" to 4. Fix 3 (plaster on the inside of the front wall) to secure "one building". The plan itself is sound and should not be redrawn.
