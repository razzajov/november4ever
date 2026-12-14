# Evaluation: base interiors (stage 1), Wash-O-Mat and Kessler's Hardware

Evaluator Q. Judged only from the files: the playbook (`interior.md` on `claude/project-thread-83kkdm`), the two readings, the shots in `Docs/Interiors/base/`, `interiors.txt`, `verify.txt`, and the code in `BuildingInteriors.cs`, `BuildingBuilder.cs`, `TownWild.cs`, `TownGenerator.cs` and the place data in `harlan_mills.json`.

```
JOB: interior stage 1 / laundromat, hardware
EVIDENCE: all 37 shots at 1200 (20 laundromat, 17 hardware), plus 2000 laundromat_front, laundromat_inside_ots,
          laundromat_table_ots, hardware_front, hardware_inside_ots. Fixed cameras from the shot set; I did not run the game.
VERDICT: return (both)
```

## The main finding: neither stair hall was built

Both readings describe a boxed stair hall behind the second street door (Riley's room over the Wash-O-Mat, Chloe's flat over Kessler's). Neither exists in the game.

- **Cause.** `TownGenerator` turns the file's door offsets (east is positive) into building x, where +x is the **left** side as you face the building from the street. On these north-side buildings that flips the sign. So the Wash-O-Mat's upstairs door (file +4.2, world x -9.8) is at building x **-4.2**, and Kessler's flat door (file -6.0, world x 36.0) is at building x **+6.0**.
  - `Laundromat()` only builds the hall when `p.Doors[1] > r.MidX`, and `Hardware()` only when `p.Doors[1] < r.MidX`. Both tests are false, so `StairHall` is never called.
  - The templates were laid out for the hall on the wrong side, and the readings are mirrored: the laundromat's "west wall of washers" is really against the east wall, and Kessler's counter is on your **left** from the door, not your right.
- **What you see.** Each upstairs street door opens straight into the shop as a black hole in the front wall.
  - Wash-O-Mat: right edge of `1200_laundromat_stand` and `1200_laundromat_ots`, beside the payphone. This is `player_home_door`, the player's own front door.
  - Kessler's: behind Jonah's counter, left of `1200_hardware_counter_stand` and `1200_hardware_counter_ots`, next to the rolling ladder.
- **Knock-on effects.**
  - Both shops come out wider than the readings say: the Wash-O-Mat is about 11.5 m across, not 8.9 m, and Kessler's about 13.5 m, not 11.75 m.
  - Built-in item 4 of the laundromat reading and item 6 of the hardware reading (the stair, its under-stair cupboard and the fuse board) are missing.
  - Kessler's "paint wall on the stair's partition" stands against the outside wall.

This one fault alone fails "one building" for both places.

---

## Wash-O-Mat

### Rubric (stage 1)

| Dimension | Score | Evidence |
| --- | --- | --- |
| A real plan | 4 | The 1970s self-service fit-out reads at once: dryers built into a bulkhead with a doorway, a service corridor behind with lint ports and risers to a header duct, the washer island on a curb with the chase, and the dropped tile ceiling (`1200_laundromat_inside_ots`, `_behind_a`, `_behind_b`, `_ots`). It loses a point because the stair hall from the reading is missing, and the folding counter's end is set right in the door-to-doorway line (`_inside_stand`). |
| One building | 2 | The front windows and the back window and vents do match: the same shared functions draw them inside and out, and `_back_outside` shows the window west of the door and four vent hoods east of it. But the upstairs street door opens into the shop as a black void (`_stand`, `_ots`). The back door, which the data and the reading call propped open, is shut in `_back_outside`, and from inside the opening shows a flat pale panel (`_back_inside`). |
| Built in | 4 | It has a real skeleton: the bulkhead with the door's hinges left on the jamb, the plywood blank where a dryer was, the curb and chase, the header duct and risers, the water heater and flue, the mop sink, the radiator under the front window, sills and reveals, skirting, the troffer grid and the missing tile (`_behind_a`, `_behind_b`, `_table_stand`, `_inside_stand`). The boxed stair is the missing piece. |
| Specific | 3 | A type of business, well observed: the corridor, the lint, the chairs facing the vending machine. Nothing in the base yet says Riley lives overhead, because the stair and his door are missing. |
| Light | 3 | The sources vary: two dead troffers, two front windows, the corridor window and the bare bulb. But the public floor is evenly bright from wall to wall, and 8 pm looks almost the same as noon (`1200_` vs `2000_laundromat_inside_ots`, `_table_ots`). No dark corner reads in any shot. |
| Works in play | 3 | Usable. Every anchor is reachable (`verify.txt`), the aisles are 1.3 m or wider, and the camera is clear at four of the five anchors (`interiors.txt`). But the seated shot at `laundromat_table` is the counter's side and nothing else (`_table_seat`). `laundromat_machines` stand and seat frame the blank green wall over the washer tops (`_machines_stand`, `_machines_seat`). And on the way in, the counter's end blocks the straight view to the bulkhead doorway. |
| Serves the game | 3 | It sets a mood, and the corridor makes a believable private back way. Nothing in the base yet tells you something about a local that you could act on. |

Average 22/7 = **3.14**. "One building" is 2.

### Take out all the furniture. Is it still a real room?

Mostly yes, on the public floor and in the corridor. With the machines, chairs and carts gone you still have a dryer bulkhead with a doorless doorway, a service corridor of bare brick and boards with the ducts running out through the wall, a curb with a pipe chase, a tile ceiling hung under the old plaster with a tile missing, and lino worn through to the boards at the door. That is a converted shop, and you can tell it was one.

The front corner shows it is not yet a real building: the upstairs street door opens onto nothing inside the laundry, with no stair, no hall and no cupboard. The room is a real laundromat inside a building whose second door leads nowhere.

---

## Kessler's Hardware

### Rubric (stage 1)

| Dimension | Score | Evidence |
| --- | --- | --- |
| A real plan | 3 | The type reads: counter with a brass rule, a wall of drawers and shelves to 3 m, a rolling ladder on a rail, a stove with its flue, gondolas, window platforms and a panelled stockroom partition (`1200_hardware_counter_stand`, `_stand`, `_inside_stand`). But without the stair hall the shop is about 13.5 m wide and 7.4 m deep, a wide shallow box rather than "one long room". From the door the first view is the bare panelled partition and the flue pipe, not the counter (`_inside_stand`). The stockroom is an empty 3.9 m strip (`_behind_b`). |
| One building | 2 | The front windows match, and so does the back window over Arnie's desk (shared `BackGlass`, sill 1.4 m, `_back_stand`). But Chloe's flat door opens as a black void behind the counter (`_counter_stand`, `_counter_ots`). And with the back door's inner leaf open, the opening shows a flat grey panel instead of the yard (`_back_inside`). |
| Built in | 4 | Counter, drawer wall and ladder rail, display platforms, stove on its mat with the flue through the ceiling, the partition with its double doors and frame, the cornice running across over the partition, the pendants on rods and the strips on chains (`_stand`, `_counter_ots`, `_inside_ots`). Missing: the stair, the stockroom racking (see defects) and any inside sill or reveal at the front windows. |
| Specific | 3 | A type of business. Arnie's desk alone in the back room under the window, away from Jonah's counter, is the one choice that points at these people (`_back_ots`). |
| Light | 3 | There is a dead pendant and a dead strip, and the stockroom has one strip, but the noon shop is lit fairly flat (`_stand`, `_inside_stand`). At 8 pm the shop is closed and dark, which is right, but the tube and globe materials still glow and the OPEN neon is lit in the window (`2000_hardware_inside_ots`, `2000_hardware_front`). |
| Works in play | 3 | Usable. The anchors are reachable (`verify.txt`). But at `hardware` (Jonah's place) the camera is pulled in to 0.97 m by the building (`interiors.txt`). The stove's flue pipe stands dead centre in Jonah's view of the shop (`_stand`, `_ots`) and fills the foreground of the customer's over-the-shoulder shot (`_counter_ots`). The seated shot at the counter is just the counter's side (`_counter_seat`). |
| Serves the game | 3 | Jonah's counter and Arnie's back room are kept apart, which supports the secret sale. The rest sets a mood but gives you nothing to act on. |

Average 21/7 = **3.00**. "A real plan" is 3 and "one building" is 2.

### Take out all the furniture. Is it still a real room?

Only partly. What stays is a counter and a wall of drawers with a ladder down one side, a stove and flue, window platforms, and a panelled partition with double doors under a cornice. That is the bones of an old hardware store.

But the gondolas are props, so without them the sales floor is a wide empty box, wider than it is deep. The stockroom is a bare strip of block wall with one window. There is a black hole in the front wall behind the counter where Chloe's stair should start. It reads as an old shop's front half put into the wrong-sized building.

---

## Gate 1: stage 1 hard checks

| Check | Wash-O-Mat | Kessler's |
| --- | --- | --- |
| `reading.md` exists and names the real plan | **Pass** (the taxpayer block and the 1950s–70s self-service fit-out). But its sizes and east/west sides are wrong against the build. | **Pass** (the 1910s–30s independent hardware store). Its sides and width are wrong against the build. |
| Every window and door matches the exterior | **Fail.** The upstairs street door has no stair hall behind it and opens into the shop. The back door is shown shut though the data says propped. | **Fail.** The flat's street door opens into the staff side behind the counter. The open back door shows a grey panel, not the yard. |
| Fits inside the exterior with real wall thickness | **Pass** (room is inset by the 0.25 m wall on all sides in `BuildingBuilder.Build`). | **Pass** (same). |
| Every named anchor present and reachable; routes at least 0.9 m | **Pass** (all five reachable in `verify.txt`; aisles 1.3 m and up). | **Pass** (all four reachable; staff aisle about 1.9 m). |
| Camera does not pass through walls or furniture on a walk to every anchor | **Cannot tell.** All anchors are clear or pulled in by the door leaf, but no walk was recorded. | **Cannot tell.** No pass-through at the anchors, but `hardware` is pulled in to 0.97 m, `1200_hardware_behind_a` is a camera against a wall, and no walk was recorded. |
| At least five built-in elements | **Pass** (more than ten). | **Pass** (about eight). |
| At least two time layers | **Pass** (tile ceiling under plaster; lino over boards; dryer blanked with plywood; missing tile). | **Pass, thin** (the 1970s partition and strips under the 1920s cornice and pendants). The "since" layer is only dead lamps, and the tinting machine is listed under both the 1970s and "since". |
| Light sources marked and agreed with the lighting work | **Cannot tell.** They are marked in the reading and as fixtures in the code, but nothing records an agreement. | **Cannot tell** (same). |
| No console errors; simulation tests pass | **Cannot tell.** `verify.txt` gives RESULT: PASS for navigation; no console log or SimCli result is in the files. | **Cannot tell** (same). |

Gate 1 fails for both on the door check, so by the playbook's order this is a return before the rubric is reached. I scored the rubric anyway so the maker knows what else needs work.

## Gate 2: pass or fail

The stage 1 rule is: 4 or more on a real plan, one building and works in play; an average of 4 or more; and nothing below 3.

- **Wash-O-Mat: FAIL.** One building 2, works in play 3, average 3.14.
- **Kessler's Hardware: FAIL.** A real plan 3, one building 2, works in play 3, average 3.00.

## Defects, most important first

1. **No stair hall in either building; the upstairs street doors open into the shops.**
   - *Where:* `BuildingInteriors.cs`, `Laundromat()`: `if (p.Doors.Count > 1 && p.Doors[1] > r.MidX) hallX = StairHall(...)`. `Hardware()`: `if (p.Doors.Count > 1 && p.Doors[1] < r.MidX) shopX0 = StairHall(...)`. Door x is already in building space, where +x is the street viewer's left, so both tests are false for these north-side places.
   - *Fix:* always build the hall on whichever side `Doors[1]` is on (`StairHall` already works out its own side). Mirror each template's side-dependent placements to match.
     - Laundromat: washers on the outer wall; chairs, vending and change machine on the hall's stud wall.
     - Hardware: counter, drawer wall and ladder on the outer wall; paint wall on the hall's partition. Or move the counter so the flat's door does not open behind it.
   - *Then:* re-shoot `laundromat_stand`/`_ots` and `hardware_counter_stand`/`_ots` to show a closed stud wall with the stair behind, and re-run `verify.txt`.
2. **Both readings are mirrored and wrong on size.**
   - Wash-O-Mat: the reading puts the washers on the "west wall", but they are on the east wall. The public floor is about 11.5 m wide today, not 8.9 m.
   - Kessler's: the reading says "counter on your right", but it is on your left. The shop is about 13.5 m wide, not 11.75 m.
   - After fix 1, rewrite both readings from the built geometry, in one convention (say which: file east, or the street viewer's left and right).
3. **Wash-O-Mat back door is shut, though the data and reading say it is propped open with a brick** (`back_door.propped: true`).
   - `1200_laundromat_back_outside` shows a closed leaf. `1200_laundromat_back_inside` shows the opening filled by a flat pale panel.
   - Make the leaf stand open by default and put the brick at its foot, so the straight line from the shop door through the bulkhead doorway ends in daylight.
4. **Kessler's back door opening shows a flat grey panel with the inner leaf open** (`1200_hardware_back_inside`), so you cannot see the yard.
   - Find the panel (most likely an outside door face or lining drawn across the opening) and cut it away, so the open door shows the alley.
5. **Kessler's stockroom racking is never built.**
   - In `Hardware()` the racking runs from `bdx + 1.4` to `wx - 1.4`. With the back door at building x +4.5 and the window at about -4.8, `rk1 < rk0`, so the `if` skips it. `1200_hardware_behind_b` shows a bare block wall.
   - Build the racking between the window and the back door on whichever side has room (from about -3.4 to +3.1 here), and stand it 1 to 3 degrees off square.
6. **Kessler's stove flue blocks the conversation views.**
   - The flue at `dx + 1.2` stands in the middle of Jonah's view across the counter (`1200_hardware_stand`, `_ots`) and fills the customer's over-the-shoulder shot (`1200_hardware_counter_ots`).
   - Move the stove about 1 m toward the front window, or shift the counter anchors along the counter so the flue is out of the line between them.
7. **Kessler's camera is cramped at Jonah's place** ("camera pulled in to 0.97 m by Place_hardware", `interiors.txt`).
   - Widen the staff aisle by 0.3 to 0.4 m (move the counter, `cx0 = r.X1 - 2.9`, out to about `X1 - 3.3`), or turn the anchor a few degrees so the camera sits along the aisle instead of against the drawer wall.
8. **The first view from Kessler's door is the bare partition and the flue** (`1200_hardware_inside_stand`).
   - The counter, the store's most important thing, is only a sliver at the left edge.
   - Once the hall is on the correct side and the counter is re-sided, check that the counter and the drawer wall fill at least a third of the first view.
9. **Wash-O-Mat folding counter stands across the line from the door to the bulkhead doorway** (`1200_laundromat_inside_stand`).
   - Its red end panel is the first big thing you see and hides the doorway.
   - Shift it about 0.5 m toward the chairs, or turn it so its long side faces the door, so the view from the door reaches the dryers and the doorway clear.
10. **The laundromat is evenly lit, and its noon and 8 pm interiors look the same.**
    - `1200_` vs `2000_laundromat_inside_ots` and `_table_ots`. Every lit troffer gives the same pool, and there is no dark corner.
    - For stage 1, mark one deliberately dim zone in the reading (the dead troffer by the vending machine, say) and check that it reads darker in the shot.
11. **Kessler's closed at 8 pm still shows lit fittings.**
    - The strip and globe materials glow at full brightness (`2000_hardware_inside_ots`) and the OPEN neon is lit (`2000_hardware_front`).
    - Switch the emissive materials and the neon off with the opening hours.
12. **Seated and standing shots at three anchors frame only a counter face or a wall** (`1200_laundromat_table_seat`, `_machines_stand`, `_machines_seat`, `1200_hardware_counter_seat`).
    - For talk, turn each anchor's camera 20 to 40 degrees so it sees past the counter or machine to the room.
13. **Kessler's front windows have no inside sill or reveal** (`WindowSills` is not called in `Hardware()`).
    - The platforms stand at 0.5 m, against a 0.7 m sill outside. Add the sill and reveal boxes above the platforms.
14. **Evidence gaps.**
    - `1200_hardware_front` is blocked by a parked van, so it does not show the shop door and windows. Re-shoot it from a clear spot.
    - `1200_hardware_behind_a` is a camera pressed against a wall.
    - Add a recorded walk to every anchor, a console log and the SimCli result, so the hard checks marked "cannot tell" can be decided.

## Best thing

The Wash-O-Mat's service corridor (`1200_laundromat_behind_a`, `_behind_b`): dryer backs with lint-choked ports, risers climbing to a header duct that leaves through the same four holes seen from the alley, bare boards and brick, the water heater and mop sink, and the one window. It is the clearest case in either building of inside and outside agreeing, and of a room that would still be real with nothing in it. Keep it and copy the approach.

## Escalation note

Neither building is one that passes the numbers but feels wrong, or the other way round. Both fail on a concrete geometry fault that a script could catch. I recommend adding a hard check to Gate 1: every street door's anchor must lead into a room that has a floor and walls behind it.
