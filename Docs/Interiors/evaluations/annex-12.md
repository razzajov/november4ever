# Corbin County Annex: base interior evaluation 12 (stage 1)

Evaluator: independent, tree at 58997b4. Evidence, in the order I used it:

1. The 39 shots at 12:00 in `Docs/Interiors/annex/` and `interiors.txt`. I wrote the "reads as" note below from these alone.
2. Then `Docs/playbooks/interior.md` (stage 1), `Docs/playbooks/EVALUATION.md` and `Docs/Architecture/annex/reading.md`.
3. Then `Annex`, `AnnexPlan`, `AnnexChair`, `AnnexDesk`, `Stool`, `Room`, `Shell`, `Troffer`, `FrontGlass` and `BackGlass` in `Assets/Town/Runtime/BuildingInteriors.cs`.
4. The files for chloe, alicia, may, nadia, vic, dale, walt and sam in `Assets/StreamingAssets/Data/locals/` and `Docs/locals/`.

Relied on, not re-run: `TownBatch.Verify` passes on this build (`Docs/Interiors/base/verify.txt`). All eleven annex anchors are reachable, every door is clear and the back door trip is ok. I took no shots of my own. The shots are the maker's fixed cameras, with no locals placed.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | You can name the building from the shots alone: vestibule, hall straight through, glazed counter, vault, board room. But every inside door is a pair 1.5 to 1.9 m wide, and the ceiling is one height in every room |
| One building | 4 | The back is exemplary: both back windows and the back door agree inside and out, down to the gravel patch. The street front is still not shown from outside in any shot |
| Built in | 4 | A real skeleton: counter with glass and slot, screen with transom, vault with frame and wheel door, glazed partition, gates, radiators, sills, troffers. The fountain, sink, scale and fridge misread |
| Specific (stage 1 level) | 4 | Plainly a county satellite office, with a stool at Chloe's window, name cards on the board's table and a gun locker by the deputy's door. The deed books look like shop stock, and one notice board is used three times |
| Light (sources only) | 4 | Six windows, troffers lit and dead, the vault's bare bulb and the deputy's lamp are all marked and all visible in the shots |
| Works in play | 4 | Verify passes, the main anchor is clean, and both desk conversations now face each other. Four of eleven cameras are pulled in, and May's is half blocked by the curtain. This is the thinnest 4 |
| Serves the game | 4 | Chloe can see Alicia's door and the bench where Nadia waits. The board room is laid out for Sam's bus loop and the vault holds the Kessler deed |
| **Average** | **4.00** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met** | With no margin on any of them |
| **Result** | **PASS** | Narrow. Defects 1 and 2 should be fixed before stage 2 dresses the rooms |

Lived in, traces of named people, wear and lighting mood are stage 2. They are not scored or penalised here.

Hard checks (gate 1): `reading.md` exists and names the plan it follows. Back openings match by shot and by shared code (`BackGlass`). Front openings match by shared code (`FrontGlass`) and by the street seen through them, but not by an outside shot. The shell sits inside 0.25 m walls. Anchors and routes: pass, by Verify. Camera: it never goes through a wall, but see defect 1. Built-in elements: more than five. Time layers: three are visible. Light sources: marked. Door widths are outside the playbook's 0.75 to 0.9 m range, on purpose (defect 2).

## What it reads as having been built as

My note, written from the shots before I read any doc:

*"A small county office from about the 1960s, in an older-looking masonry shell. A tiled public hall runs straight from a glazed vestibule to a steel back door. One side is a long service counter under security glass, with the clerks' room and a walk-in records vault behind it. Off the hall are a board room with a flag, a deputy's or officer's room and a nurse's exam room. It was built to serve the public over a counter and to keep records."*

That matches the reading: a 1962 stone county annex on the double-loaded civic plan. The plan carries the reading by itself:

- From inside the street door you see the counter down the right side and the back door straight ahead (`1200_annex_inside_stand.jpg`).
- From the back you see the screen with its transom and the street doors beyond (`1200_annex_waiting_stand.jpg`).
- From the counter you see the clerks' desks, the open vault door with its wheel, and the street through the front windows (`1200_annex_counter_stand.jpg`).

What I could not tell from the shots: that the upper floor is shut. The locked stair door is only a far-off door in the corridor (`1200_annex_stand.jpg`).

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes, for the building as a whole.** With every loose piece gone, these stay: the vestibule screen, the hall, the counter with its glass, posts and gates, the concrete vault with its steel door, the glazed partition, the sink run with its boxed pipe, the four radiators and sills, the troffer ceiling and the locked stair door. That is still a county office.

Room by room it is weaker:

- **Clerk's office and hall:** yes. The counter and the vault make them.
- **Deputy's room:** just about. The glazed partition and the locker hold it. Otherwise it is a square with a window.
- **Clinic:** just about. The sink run and the curtain rail hold it.
- **Board room:** no. Without the table, the chairs and the flag it is a carpeted box with two windows and two radiators. Nothing fixed says "board room": no dais, no rail, no seal on the wall.
- **Vault:** half. The walls, floor and door are right. The ceiling is the office's acoustic tile (`1200_annex_vault_seat.jpg`).

## Defects, ranked

1. **May's camera is blocked by the curtain.** The camera at `annex_clinic` is pulled in to 1.17 m by the back wall, and the bunched curtain sits 0.3 m to one side of her chair and just behind it. It fills the right half of the frame. Shot: `1200_annex_clinic_ots.jpg`; note in `interiors.txt`. Fix: bunch the curtain at the foot end of the couch, away from her chair, or move her chair 0.4 m further from the couch.
2. **Every inside door is a pair far wider than a 1962 office door.** The deputy's is 1.9 m on a 3.5 m room and the clinic's is 1.7 m on a 3.7 m room. The open leaves reach 0.9 m into each room and frame every view in it. Shots: `1200_annex_deputy_stand.jpg`, `1200_annex_deputy_seat.jpg`, `1200_annex_clinic_stand.jpg`, `1200_annex_clinic_patient_ots.jpg`. The reading says this is for the 1 m walking agent. That is a rule for the lead to settle, not something to hide. Fix here: a single leaf about 1.1 m wide, hung to fold back flat against the side wall, with a fixed glazed side panel making up the opening.
3. **The private rooms are too shallow for the visitor's camera.** At `annex_clinic_patient` and `annex_deputy_visitor` the camera stands outside the room and looks in through the doorway. It works only while the doors are propped open. Shots: `1200_annex_clinic_patient_ots.jpg`, `1200_annex_deputy_visitor_ots.jpg`. Three more cameras are pulled in: `annex_deputy` to 1.30 m, `annex_inside` to 1.44 m and `annex_waiting` to 1.94 m. `behind_b` was skipped. Fix: use the playbook's 15 percent and make both rooms about 4.1 m deep, or move each desk 0.3 m toward the door so the sitter has 1.5 m behind.
4. **One ceiling height everywhere.** The acoustic tile runs at 3.1 m through the hall, the offices, the clinic and the concrete vault. The playbook lists this as a sign of a dead base. Shots: `1200_annex_vault_seat.jpg`, `1200_annex_board_ots.jpg`, `1200_annex_inside_stand.jpg`. Fix: give the vault a bare concrete ceiling at about 2.4 m, and drop the vestibule's ceiling to the transom head.
5. **The deed books read as shop stock.** The `books` picture is bright red, teal and yellow in small spines, like a supermarket shelf or a children's library. Deed books are large, tall and nearly all one colour. This is what you see first through the vault door. Shots: `1200_annex_vault_stand.jpg`, `1200_annex_vault_seat.jpg`, `1200_annex_vault_ots.jpg`, and from the hall in `1200_annex_inside_stand.jpg`. Fix: a picture of tall buff and red canvas volumes with number labels, eight to ten per shelf.
6. **The drinking fountain reads as a box on a post.** From the hall it looks like a letter box on a stick. From the back door it looks like a bin with a dark lid. Shots: `1200_annex_inside_stand.jpg`, `1200_annex_inside_seat.jpg`, `1200_annex_back_inside.jpg`. Fix: deepen the recess, round the bowl, add a spout and take the body down to the floor as a wall-hung cabinet, not a thin leg.
7. **Clinic fittings misread.**
   - The sink run is in the red shop `counter` material, so it reads as a shop counter (`1200_annex_clinic_patient_stand.jpg`, `1200_annex_clinic_patient_seat.jpg`).
   - The beam scale reads as a coat stand or a cross (`1200_annex_clinic_stand.jpg`, `1200_annex_clinic_seat.jpg`).
   - The locked fridge is a pale cube with a small black mark (`1200_annex_clinic_stand.jpg`, `1200_annex_clinic_ots.jpg`).

   Fix: white or pale green steel cabinets with a stainless bowl; a platform, column and sliding weights on the scale; a door line, handle and visible hasp on the fridge.
8. **The same notice board hangs in three rooms.** It is in the hall, in the deputy's room and behind the board's table, where the code comment says the county seal goes. Shots: `1200_annex_behind_a.jpg`, `1200_annex_deputy_ots.jpg`, `1200_annex_board_stand.jpg`. Fix: put the county seal, or a framed county map, behind the board. Keep the notice board for the hall.
9. **The board room has nothing built in.** See the furniture-out test. Shots: `1200_annex_board_stand.jpg`, `1200_annex_board_ots.jpg`. Fix: a low platform or a rail in front of the board's table, and the seal on the wall.
10. **The shut upper floor has no view.** The locked stair door, with its hasp, padlock and notice, is the building's main story beat. No anchor or shot faces it. It can only be glimpsed in `1200_annex_stand.jpg`. In code the door is a flat picture with a real frame, which is fine for a door nobody opens. Fix: add a shot from the corridor, and make sure the door is in view from the corridor bench.
11. **The hall and clinic floors read as new white ceramic.** The reading calls them 1962 asphalt tile and sheet vinyl. Both use the white `lino` grid. Shots: `1200_annex_inside_stand.jpg`, `1200_annex_waiting_stand.jpg`, `1200_annex_clinic_stand.jpg`. Wear is stage 2. The material itself is stage 1. Fix: a mottled grey-green or tan 9 inch tile in the hall and a plain sheet in the clinic.
12. **The reading says convectors; the build has cast-iron column radiators.** Shots: `1200_annex_board_ots.jpg`, `1200_annex_counter_stand.jpg`. Either suits the building. Fix: make the reading and the build say the same thing.
13. **The street front is not shown from the street.** The three `car_park` shots look away from the Annex, at the diner across Mill Street. `1200_annex_front.jpg` is taken through a screen mullion from inside the vestibule and is hard to read. So the front is judged from shared code and from the views out, not from a picture. Fix: one shot of the front from across the street, and one from the vestibule that is clear of the mullion.
14. **Seated at the main anchor, the counter top fills the lower 40 percent of the frame.** Shot: `1200_annex_seat.jpg`. Fix: take the seat shot at the stool's eye height (about 1.35 m), or confirm that a local seated there is seen from the over-the-shoulder camera only.

## Credit where it is due

- **The back wall is a model of agreement.** `1200_annex_back_outside.jpg` shows the deputy's room through the left window and the clinic through the right, at their own sill heights (1.0 m and 1.2 m), with the steel door between. `1200_annex_back_inside.jpg` shows the same yard and gravel patch through that door.
- **The views out are true.** The street seen from the clerk's window (`1200_annex_counter_stand.jpg`) is the street in `1200_annex_car_park_stand.jpg`. The houses and bare trees behind Alicia (`1200_annex_deputy_visitor_stand.jpg`) are the ones behind the clinic (`1200_annex_clinic_patient_stand.jpg`).
- **Both desk conversations are set up for faces.** Alicia sits with her back to the window, facing her door, with her screen at one end and a chair across from her (`1200_annex_deputy_visitor_seat.jpg`, `1200_annex_deputy_visitor_ots.jpg`). May has no desk between her and the patient (`1200_annex_clinic_patient_seat.jpg`).
- **Chloe's place works.** She has a stool, knee space and a paper shelf, and from there she can see the board room doors, the corridor, the bench and the notice board (`1200_annex_ots.jpg`, `1200_annex_stand.jpg`).
- **The gates now read as gates,** with rails and spindles between posts (`1200_annex_counter_ots.jpg`, `1200_annex_inside_stand.jpg`).
- **The vault door reads as a vault door,** with its wheel, bars and steel frame (`1200_annex_vault_stand.jpg`, `1200_annex_counter_stand.jpg`).
- **The lectern is off to one side.** From standing height the whole board, the name cards and the gavel block are in view (`1200_annex_board_stand.jpg`).
- **The dead troffer in the office is visible** as a grey panel among lit ones (`1200_annex_counter_stand.jpg`).

## Fixes, in priority order

1. Move the clinic curtain's bunch, or May's chair, so her camera is clear (defect 1).
2. Replace the wide pairs on the deputy's room and the clinic with one leaf and a fixed side panel, or have the lead rule on door widths (defect 2).
3. Give the two private rooms the depth the camera needs (defect 3).
4. Break the ceiling: a concrete vault ceiling and a lower vestibule (defect 4).
5. Replace the deed book picture (defect 5).
6. Rebuild the fountain and the three clinic fittings so they read (defects 6 and 7).
7. Put the seal behind the board and a platform or rail in front of it (defects 8 and 9).
8. Add shots of the locked stair door and of the street front (defects 10 and 13).
9. Change the hall and clinic floor materials; settle convector or radiator (defects 11 and 12).
