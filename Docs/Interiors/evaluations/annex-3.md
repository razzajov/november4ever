# Corbin County Annex: base interior evaluation (stage 1), evaluator 3

Tree: `48dc814` ("PC build: Annex base interior, third round"). Shots: `Docs/Interiors/annex/`, 34 at 12:00. Method: shots first, then the playbook (`interior.md`, stage 1), then `Docs/Architecture/annex/reading.md`, then the code (`Annex`, `AnnexPlan`, `Room`, `Shell`, `Troffer`, `FrontGlass`, `BackGlass` in `BuildingInteriors.cs`; the civic front in `BuildingBuilder.cs`; `annex` in `daylight.json`; the locals' files). I did not read the other evaluations.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | A small post-war civic office you can read without labels: vestibule, hall through to a back door, a long public counter with the office behind, a vault, side rooms. The board room and the stair are the weak parts. |
| One building | 4 | The back windows match inside and out, the sills differ as planned (1.0 m and 1.2 m), and the board room looks out onto Mill Street. The front could not be checked from the street, and the upper floor exists only in code. |
| Built in | 4 | It has a real skeleton: counter, security glass and gates, vestibule screen and transom, vault, glazed partition, fountain, sink run with boxed pipe, radiators, troffers. Several of these do not read as what they are in the shots. |
| Specific | 4 | This is a county office, not just any office: Chloe's window, the deputy's radio and gun locker, the nurse's couch, the chained stair. The deputy's and nurse's desks are the same prop with the same things on them. |
| Light (sources only; mood is stage 2) | 4 | Front and back daylight, troffers by room, one dead in the office and one over the stair, a vault bulb and a desk lamp. At noon the hall is flat. |
| Works in play | **3** | Usable, but the building's main conversation happens through misted security glass. The first view is split by two posts. The patient anchor faces a blank wall at under a metre. |
| Serves the game | 3 | The bones carry the story (counter, deputy behind glass, clinic in a back room). The most telling part, the stair to the shut floor, cannot be seen from any anchor. |
| Lived in | n/a | Stage 2 |
| **Average** | **3.71** | 26 / 7 |

**Gate (stage 1):** 4 or more on a real plan (4, met), one building (4, met) and works in play (**3, not met**). Average 4 or more (**3.71, not met**). Nothing below 3 (met).

**Result: FAIL.** It fails narrowly on works in play, and that drags the average down. The plan itself is close to passing.

## What the building reads as (written from the shots, before reading the docs)

This is a purpose-built small government office of the 1960s or 70s, the kind a county or township puts up in a market town. You come in through a glazed entrance with push doors into a long, tiled public hall. Down one side runs a wood-panelled counter with a glass screen, and behind it is a carpeted clerks' office with desks, a run of filing cabinets and a steel-doored records room. Off the other side are a meeting room with rows of seating facing a table, a corridor with chairs to an exam room (couch, curtain, anatomy chart, sink), and a small office behind glass with a radio set by the window. At the end of the hall there is a bench, a notice board and a plain steel back door to a car park. The outside at the back shows two storeys and a boarded window upstairs, so I would guess the upper floor is out of use. The exam room reads as a public-health room in the county building. It does not read clearly as an office that was converted later, but that is a stage 2 cue.

The reading matches the design almost exactly. That is the strongest point of this base.

## The furniture-out test

**"Take out all the furniture. Is it still a real room?"** Yes, for most of the plan. Strip the props and you still have:
- the vestibule screen with its transom;
- a 4.2 m hall on the street door's line;
- a walnut counter on a kick plinth with mullioned glass and a staff gate;
- a poured-concrete vault with a steel door;
- the deputy's partition, glazed above the dado;
- a recessed fountain;
- the clinic's sink run with its boxed riser;
- radiators under every front window;
- a troffer ceiling;
- a dog-leg stair with a chain across it.

That is unmistakably a civic office. The exceptions:
- **The board room** becomes an empty box with two windows and a flag. Nothing built in says a board sits here: no raised end, no fixed bench, no table that belongs to the room.
- **The clinic** becomes "an office with a sink". That is what the story says it is, so it passes.
- **The stair**, which carries "the floor upstairs is shut", is not seen from any anchor. As built in code, it could not be climbed (defect 3).

## Defects, ranked

1. **The counter's security glass reads as frosted or misted, and it is where the building's main conversations happen.** (`1200_annex_counter_stand.jpg`, `1200_annex_counter_seat.jpg`, `1200_annex_stand.jpg`, `1200_annex_seat.jpg`.) From the public side the whole office is washed white. From Chloe's stool the hall is a milky blur. Every exchange with Chloe, Vic, Dale and the rest is across this pane, and the game currently sends every local at the Annex to `annex`, behind it. Clear security glass would show the person behind it plainly. This is the main reason works in play is 3. (The pane material may count as stage 2, but readability of the person you are talking to belongs to stage 1.)
2. **The first view from the door is split by two black posts.** (`1200_annex_inside_stand.jpg`, `1200_annex_inside_seat.jpg`.) The vestibule screen's door jambs stand dead centre. The glass between them does not read, so they look like two free-standing poles in the hall. The counter, which is the most important thing, is visible but pushed to the right edge. `inside_ots` is blocked by a door leaf (a known limit, not penalised again). The playbook asks that the door view show the most important thing. This one half does.
3. **The stair could not be built as coded.** (No shot; from `Annex()`, stair block.) Rise 0.18 and run 0.28 give 8 treads up to a half landing at about 1.62 m. The tile ceiling stays solid at 3.1 m over the landing and over the top of the first flight. That leaves about 1.5 m of headroom on the landing and under 1.3 m over the first treads of the second flight. The ceiling well (`wz0 = zl + 3*Run` to `zCl`) covers only the upper part of the second flight. A real dog-leg needs the opening over the landing and the whole upper flight. The flight also stops about 0.4 m (more than two risers) below the underside of the floor above, not "a riser short". The stair is the only inside evidence of the second storey, so it should be right, and an anchor should see it.
4. **The board room has no place for the board.** (`1200_annex_board_stand.jpg`, `1200_annex_board_seat.jpg`, `1200_annex_board_ots.jpg`.) There is a bare folding-height table against the end wall with nothing behind it. The public sits on airport-style beam seating (the `waiting_chairs` prop) rather than stacking chairs, and the end seats of each beam show torn, jagged backs. This is the only room that fails the furniture-out test. The board's end needs a fixed element: a dais, a rail, or at least the board's own chairs.
5. **The patient anchor faces a blank wall at arm's length.** (`1200_annex_clinic_patient_stand.jpg`, `1200_annex_clinic_patient_seat.jpg`.) The anchor at (-25.8, -16.7), facing 90, looks at the stair partition: an anatomy chart on a pale square, and a corner of the couch. You cannot see May, the sink or the door. Turned round, or moved along the couch, it would frame the conversation (compare `1200_annex_clinic_patient_ots.jpg`, which is a good view).
6. **The vault reads as a library aisle, not a deed vault.** (`1200_annex_vault_stand.jpg`, `1200_annex_vault_seat.jpg`, `1200_annex_vault_ots.jpg`.)
   - The `books` panels are bright paperback spines, red, teal and orange, like a shop or library shelf. The reading and code call for deed books in canvas spines.
   - The steel door, swung back, reads as a grey filing-cabinet slab with drawer lines. No wheel or bolt work shows.

   The vault is the most specific built-in the Annex has, so it should look like one.
7. **Some built-ins are coded but do not read in the shots.**
   - The staff gate looks like a stable door with a second pair of leaves above it (`1200_annex_counter_ots.jpg`). The deputy's doors, seen through the open top of the gate opening, line up with the gate leaves.
   - The drinking fountain looks like a grey box on a leg (`1200_annex_back_inside.jpg` right, `1200_annex_counter_ots.jpg` far left).
   - The clinic sink and boxed pipe are only half-legible as a red-brown cabinet run (`1200_annex_clinic_ots.jpg`).
8. **The deputy's and nurse's desks are the same prop with the same things on them.** (`1200_annex_deputy_ots.jpg` against `1200_annex_clinic_ots.jpg`; also `deputy_stand` against `clinic_stand`.) Same desk, CRT, keyboard and paper stack, both centred under a back window, both anchors facing the window. The dressing itself is stage 2. But the stage 1 choice to give both rooms the same layout weakens "specific". A nurse's desk would sit against a side wall, facing into the room and the patient.
9. **`reading.md` has the sides mirrored.** It says that from the street the counter is "on the left" and the board room doors "on the right". The build and every hall shot (`1200_annex_inside_stand.jpg`, `1200_annex_waiting_stand.jpg`) have the counter on the right as you walk in and the board room on the left. This is a documentation error, but the reading is supposed to be the plan of record.
10. **The outside at the back does not look like the 1962 stone building the reading describes.** (`1200_annex_back_outside.jpg`.) The back wall reads as board-formed concrete with rust streaks. There is a cantilevered railed platform at first-floor level with no stair down. This belongs to the exterior owner, but it is the only view that proves the building has two storeys, and it should agree with the front, which no shot shows. The back windows themselves do match the inside: the deputy's doors and the clinic's blue curtain are visible through them. That is a point in favour.

## Notes against the known limits (not penalised twice)

- The wide doorways (1.5 to 1.9 m) for the 0.5 m nav radius are noted in the reading and accepted.
- `annex_front` failed (the camera ended up at the door), so "looking in from the street" could not be scored. One building is capped at 4 partly for this.
- `annex_car_park` faces away from the building and was not used for scoring.
- `annex_inside_ots` is blocked by `Leaf_L`. I used `inside_stand` and `inside_seat` for the first view.
- No anchor faces the stair, so it was judged from the code (defect 3).
- Several cameras were pulled in by `Place_annex`: the board at 0.97 m, the clinic at 2.36 m, the waiting bench at 1.94 m. Only the board's 0.97 m is tight enough to matter.

## To pass

Make the counter glass clear enough to read a face through, and pull the first view's focus onto the counter by moving the posts or the anchor. Fix the stair well and headroom, and give one anchor a view of the stair. Give the board room a fixed board end. Turn the patient anchor. With defects 1, 2 and 5 fixed, works in play would reach 4, and with 3 and 4 the average would clear 4.
