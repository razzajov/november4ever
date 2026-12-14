# Tri-County Freight breakroom: base interior evaluation 4 (stage 1, second judging)

Evaluator: independent, on the tree as handed over (no git in this checkout, so no commit id). Evidence: the 42 shots at 12:00 in `Docs/Interiors/breakroom/` (36 anchor shots, of which the three `warehouse_*` are byte-identical to the three `breakroom_*`, plus `extra_plan.jpg`, `extra_door.jpg`, `extra_hatch.jpg`, `extra_office.jpg`, `extra_table2.jpg` and `extra_backwindow.jpg`), all looked at before anything else. Then `interiors.txt`, the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/breakroom/reading.md`, `Breakroom` (lines 1822 to 1996), `Room`, `AnnexDesk`, `AnnexChair`, `ShopStrip`, `Counter`, `FrontGlass`, `WindowSills` and `Radiator` in `BuildingInteriors.cs`, `HomeFurniture` in `TownGenerator.cs`, the prop sizes in `PropBuilder.cs`, the player's capsule in `GameRoot.cs`, the `breakroom*` and `warehouse*` lines of `Docs/Interiors/base/verify.txt`, the `freight` job in `work.json`, and the files for ken, tasha, hana and luis. Last, evaluations 1 and 2.

Limits of this evidence:
- I could not take my own shots (no Unity here). I judged the maker's shots and measured every position from the code.
- Taken as reported by the build machine, not checked by me: Verify PASS with 240 anchors, tests 973 of 973, console clean, the `lunch_table` footprint (1.20 m by 1.45 m with chairs), the seat anchors within 0.07 m of a chair seat, and the rays across the hatch.
- No local is drawn in any shot (the place is switched off in the data), and there are no night shots.
- `visual-refs/` is not in this checkout, so nothing was compared with pegs. No gold example is named in the playbook.

Not scored, by instruction: which anchor the game picks, the `visible: false` flag, the 1.8 m inside doorway, loose furniture being out of the bake, and the shed's shell and street front.

Positions below are in the room's own measure: x from the brick wall (0) to the locker wall (8.5), z from the back wall (0) to the street wall (6.5).

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Read blind as the clock-in room of a freight shed with the dispatcher's office glazed into its corner. One office door leaf is now hooked open across most of the office's only glazed screen, and the reading still names a type, not a building |
| One building | 4 | From the street each window shows what is really behind it, and from inside the van and pallets are where the street shot has them. The floor doors, the toilet door and the back window still sit on the wall face with no reveal |
| Built in | 4 | Brick wall with lintel and double doors, block-and-glass office with hatch, shelf and slot, boxed column, kitchenette now run to the wall, time clock and racks, sprinkler main, sills, radiator. The clock and the PA horn are still plain boxes |
| Specific (stage 1 level) | 4 | Card racks with empty slots, the hard-hat doors, the union board, one dispatch desk for two shifts: a union freight depot. Still four lockers for forty people, and a sitting desk for a man whose file has a standing one |
| Light (sources only) | 4 | Two front windows, three twin strips (one tube out), the cupboard lamp and the machine's glow are built and visible. The office's back window now shows racking and two far lamps |
| Works in play | **3** | The three failures of the first judging are fixed and every talk in the room is face to face. But the only way to Ken's chair is now a 0.75 m gap, narrower than at the first judging, and the hatch is wedged behind the fridge and the machine |
| Serves the game | 4 | Ken sees the street door through his doorway and the floor doors through the hatch; Hana and Luis face each other on real chairs; the player clocks in at a real clock and hands a form through a real hatch |
| **Average** | **3.86** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | Works in play is 3, and the average is under 4 |
| **Result** | **FAIL** (return) | |

Lived in is not scored (stage 2). Surface finish, wear, lettering, prop textures, small dressing, lighting mood and night shots are carry-overs, listed at the end.

The number is the same as last time, but the room is not. Three of the four things that failed it are properly fixed. It now fails on one measured position, defect 1, which the fixes themselves caused. With defect 1 cured and walked, works in play is a 4 and the gate is met at 4.0.

## Gate 1, hard checks (stage 1)

| Check | Result |
| --- | --- |
| `reading.md` exists and names the real plan it follows | Pass, weakly, as before: a type ("the employees' room of a mid-century freight house"), no named building, plan or photo |
| Every window and door matches the exterior | Pass. `FrontGlass` reads the outside's own bays; sill 0.7 m both sides; `1200_warehouse_front.jpg` agrees with the inside shots |
| Fits inside the exterior with real wall thickness | Pass. 8.5 m by 6.5 m inside a 9 m by 7 m notch |
| Every named anchor present and reachable | Pass on the bake as reported (all `breakroom*` and `warehouse*` reachable). The bake does not see the loose desk, so it does not see defect 1 |
| Walking routes at least 0.9 m | **Fail at one place:** 0.75 m on the only way to `breakroom_dispatch` (defect 1). Every other route measures 1.3 m or more |
| Camera does not pass through walls or furniture | Pass. Three of eleven pulled in: `breakroom_dispatch` to 0.83 m (was 0.69), `warehouse_inside` to 1.62 m, `breakroom_table` to 1.91 m |
| At least five built-in elements | Pass (ten listed, all found) |
| At least two time layers | Pass (1900 brick, 1960s block room, 1980s ceiling and machines) |
| Light sources marked | Pass |
| No console errors; simulation tests pass | Pass as reported (973 of 973, console clean) |

## What it reads as having been built as

My note, written from the shots and the top-down view before I read anything: *"A staff room built in concrete block inside the front of a big tin shed. A glass street door with a push bar sits between two wide windows, a radiator under one. One long side wall is brick, older than the rest, with grey steel double doors with push bars under a black lintel and a yellow sign: the way on to the warehouse floor. Between those doors and the window, a time clock with a card rack either side, and further back a notice board. Across the back wall a kitchenette: counter with sink, coffee machine and microwave under cupboards with a light beneath, then a double fridge, then a red drinks machine. The back corner on the other side is walled off as a small office: block to the waist, a wide doorway facing the street with a green sign over it, a hatch with a shelf in its side wall next to the red machine, a desk and CRT facing out, a filing cabinet, a key board, and a dark steel window in its back wall showing shelving and two small lamps a long way off. A black and yellow column stands at the office corner. On the wall opposite the brick: four lockers, coat hooks, a brown door, probably a toilet. Two lunch tables with four chairs each, one near the kitchen, one under the far window. Red sprinkler pipe and strip lights under a tile ceiling. I would come in at the street door on to open floor, with a table to either side ahead of me, the brick wall and clock to one hand, the office doorway with the desk in it diagonally ahead, the machine glowing beyond the column."*

What I listed as wrong, also before reading:
- two brown doors stand open inside the office, and one of them is flat against what looks like a glass screen, so from the room that screen shows a dark grey slab instead of the office;
- the red machine is jammed against the end of the hatch shelf, and the over-the-shoulder shot at the hatch is half filled by the side of the fridge;
- the desk fills the office doorway from one jamb almost to the other, and in the top-down view the way round its end to the chair looks narrower than a person;
- a dark cube and a grey square with one stroke hang over the office front, and I could not name them; a grey slab and a yellow slab hang by the lockers;
- every sign board is blank;
- the two tables are the same table twice, with the same chair colours in the same places;
- the floor reads as clean white tile, evenly bright.

The reading's plan matches my note item for item. That is the third blind read to do so, and it is the best evidence for "a real plan".

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes.** With the tables, desk, chair, cabinet, lockers, fridge and machine gone, this is left:
- a brick wall older than the other three, with steel double doors cut through it under an I-beam lintel, and a time clock with its two card racks beside them;
- a block office partitioned into the back corner, block to the waist and glass over on the street side, with a paperwork hatch, shelf and slot on the kitchen side and a pair of door leaves hooked open;
- a boxed and striped steel column where the office corner meets the shed's frame;
- a counter with sink and cupboards across the back, now run to the brick wall;
- a red sprinkler main with heads, strip lights on rods, a tile ceiling;
- two deep-silled windows, a radiator and a street door on the front, a toilet door on the end wall;
- a window from the office on to a dark floor of racking.

Nobody would take that for a shop or a house. It says "the room where a works shift clocks in, with the dispatcher's office in it", and the brick against the block says it was built inside something older.

What weakens it with the furniture gone:
- The fixed door leaf parked across the glazed screen (defect 2). It is the one thing a builder would not have left.
- The floor doors, the toilet door and the back window have no depth (defect 5).
- The locker quarter of the room has nothing fixed in it but a toilet door and a coat rail, as at the first judging.

## The earlier defects, checked against the new shots and code

| Earlier defect (evaluation 1 number / evaluation 2 number) | Now | Evidence |
| --- | --- | --- |
| Second table in the street door; `warehouse_inside` in the table (1 / 2) | **Fixed** | Table 2 is at x 6.0, z 5.15, turned 6 degrees (line 1956). Its nearest edge is 0.6 m to the side of the door opening and 1.1 m from `warehouse_inside` at x 4.25, z 5.0. `1200_warehouse_inside_*.jpg` and `extra_plan.jpg` show open floor inside the door |
| Office door leaf across the hatch, shelf through the leaf (2 / 3) | **Fixed** | Hatch now z 0.9 to 1.8 (line 1866), shelf to 1.85, leaf from 1.92. `1200_breakroom_hatch_stand.jpg` and `_seat.jpg` look straight through to the office. See defect 3 for what the move cost |
| One leaf in a 1.8 m frame (3 / 4) | **Fixed**, with a side effect | A pair of 0.9 m leaves, both hooked open (lines 1888 to 1894). The second leaf causes defect 2 |
| Seat anchors between chairs (4 / 1) | **Fixed** | `t1x + 0.33`, `t1z` plus and minus 0.45 (lines 1959, 1960); `1200_breakroom_table_seat.jpg` has a chair back dead ahead. The reading now says chairs, not benches |
| Ken's chair tight, 0.83 m way round the desk (5 / none) | **Not fixed, and worse** | The cabinet is out of the way and the camera is better (0.83 m), but the way round is now 0.75 m. Defect 1 |
| `breakroom` and `warehouse` in the main passage (6 / part of 2) | **Fixed** | Now at x 3.6, z 4.4 (lines 1957, 1958), off the first table's street-side corner, 1.2 m or more off every line between doors, with 1.3 m between whoever stands there and table 2 |
| Card rack in the floor doors' jamb (7 / 7) | **Fixed** | `tc = r.Z1 - 0.9f` (line 1850). Rack starts 0.17 m clear of the jamb; `1200_breakroom_clock_stand.jpg` shows two equal racks |
| Counter 0.5 m short of the brick (8 / 9) | **Fixed** | `k0 = r.X0 + 0.02f` (line 1923); `1200_breakroom_counter_ots.jpg` |
| Back window flat black (9 / 5) | **Partly fixed** | The office window now shows rack frames, two cartons and two far lamps (lines 1907 to 1912; `extra_backwindow.jpg`). The two lights in the floor doors are still dark screens (line 1844) |
| Openings with no depth (10 / part of 6) | **Not fixed** | Floor doors at `r.X0 + 0.05f` (lines 1839, 1840), toilet door at `r.X1 - 0.05f` (line 1945). The reading now lists it as a known limit. Defect 5 |
| Clock, horn, coats read as boxes (11 / 8) | **Not fixed** | Lines 1973 to 1975 and 1942, 1943; `extra_door.jpg` top left, `1200_breakroom_lockers_seat.jpg`. Defect 6 |
| Ken's standing desk; four lockers for forty (12 / 10) | **Not fixed** | Listed in the reading as left to the dressing pass. Defect 7 |
| Brick wall has no trace outside (13 / 6) | Not this job | The shell is the works builder's |
| `breakroom_desk_front` 0.33 m from the desk (none / 11) | **Fixed** | Now 0.475 m from the desk's edge (line 1919) |

Nine fixed, one partly, three not, one not this job. The three that failed works in play last time (the table in the door, the seats, the hatch) are all in the fixed column.

## Defects, ranked

1. **The only way to Ken's chair is 0.75 m wide, and it got narrower.** New, caused by two fixes meeting.
   - The desk is 1.5 m by 0.75 m, centred at x 6.3, z 1.65 (`kx = r.X1 - 2.2f`, line 1899; `AnnexDesk(r, kx, r.Z0 + 1.65f, 0, 1, true)`, line 1900). It covers x 5.55 to 7.05, z 1.275 to 2.025.
   - The office doorway runs from x 5.25 to 7.05, so the desk's end is exactly in line with the door's jamb. The door wall's inside face is at z 2.82, and the second leaf, hooked flat against it, starts at x 7.10 and stands out to z 2.77 (line 1891).
   - So to reach the chair you come in at the door and turn round the desk's corner at x 7.05, z 2.025. From that corner to the jamb is 0.785 m, and to the leaf 0.747 m.
   - The other end is shut: 0.15 m between the desk and the hatch shelf, 0.30 m between the desk and the first leaf.
   - The playbook's rule is 0.9 m. The walker is 1 m across. The player's capsule is 0.70 m across plus 0.03 m of skin each side (`GameRoot.cs` line 119), which is 0.76 m: at or over the gap.
   - `verify.txt` says reachable because the desk is loose furniture and is not in the bake. The desk still has a collider and an obstacle.
   - At the first judging this way was 0.83 m and evaluation 1 named a 0.9 m way to the chair as one of four conditions for a pass. The desk was then moved 0.15 m toward the street to give the chair room, and a second leaf was added on the door wall. Each was asked for; together they closed the gap.
   - Seen in `extra_plan.jpg` (the desk's end level with the end of the door wall, a gap narrower than the desk is deep), `1200_breakroom_desk_front_ots.jpg` (the desk starts at the jamb) and `1200_breakroom_dispatch_ots.jpg`.
   - This is the chair the room exists for: Ken's three schedule blocks and Tyler's `freight` job (boss: ken) both centre on it.
   - Fix, maker's choice, then walk a local and the player to the chair and back:
     - move the desk, the chair and `breakroom_dispatch` 0.15 m toward the back wall (desk at `r.Z0 + 1.5f`, chair and anchor at `r.Z0 + 0.72f`, lines 1900, 1901, 1918) and `breakroom_desk_front` to `r.Z0 + 2.4f` (line 1919). That gives 0.90 m to the leaf and 0.95 m to the wall, and costs about 0.14 m of camera at Ken's chair; or
     - make the office 0.2 m deeper (`gz = r.Z0 + 3.1f`, line 1831, with `hz1` kept at `r.Z0 + 1.8f`), which gives 0.95 m and keeps the camera, but moves the column, the lockers and the hooks with it and leaves 1.3 m between the office front and table 2.
2. **A door leaf is hooked open across the office's glazed screen.** New, from the fix for the single leaf.
   - The screen is the glass over the waist-high block from x 7.17 to 8.5 on the office's street wall (line 1880). The second leaf is a solid door from x 7.10 to 8.00 flat against its inside (lines 1891, 1892). It covers 0.83 m of the 1.33 m of glass.
   - The reading says the office is "block to the waist and wired glass above, so the dispatcher sees who comes in". From Ken's chair the lockers and the toilet door are now behind his own door. From the room the screen shows a dark grey slab (`extra_door.jpg`, far left; `1200_breakroom_lockers_ots.jpg`; `extra_table2.jpg`), which I took for a board until I read the code.
   - Ken's two main sight lines, to the street door and to the floor doors, do not use the screen and are intact.
   - Fix: make both leaves half-glazed (wired glass from 1.0 m up, as the screen), so the leaf parked on the screen is see-through; or hang no leaf on that jamb and leave hinge cuts, as a door taken off. Do not narrow the opening.
3. **The hatch is wedged into the corner behind the machine and the fridge.** New, from moving the hatch off the door leaf.
   - The hatch shelf starts at z 0.85 (line 1871). The vending machine is at x 4.10 to 5.00, z 0.05 to 0.85 (line 1935), so its front is on the same line as the shelf's end and the shelf butts against the last 0.12 m of the machine's face (`extra_hatch.jpg`, `1200_breakroom_table_across_stand.jpg`). Reported as touching, not crossing, and I accept that; it still reads as two things merged.
   - `breakroom_hatch` is at x 4.15, z 1.35 (`gx - 0.95f`, line 1920): 0.5 m in front of the join between the fridge and the machine, and 0.73 m from the shelf's edge, a long reach to hand in a form. Whoever stands there blocks the machine.
   - The over-the-shoulder shot there is listed "camera clear" but the right 45 percent of it is the side of the fridge (`1200_breakroom_hatch_ots.jpg`). The seat and stand shots are good.
   - A machine shoved in beside a hatch twenty years later is a fair story, and the playbook wants things "blocking something slightly". It needs 0.1 m of air to read as that.
   - Fix: start the hatch at `r.Z0 + 1.0f` (line 1866; a hatch 0.8 m wide, shelf from 0.95), and move the anchor to `gx - 0.75f`. Check the hatch's over-the-shoulder shot again; if the fridge still fills it, turn the anchor 10 to 15 degrees toward the street.
4. **Table 2 is hard against the window.** Minor, from moving it out of the door. Turned 6 degrees at z 5.15 (`t2z = r.Z1 - 1.35f`, line 1955), its street-side chair backs are about 0.41 m from the sill. Nobody is sent to those seats and no route passes behind them, but a sitter could not pull a chair out. Fix: `t2z = r.Z1 - 1.5f`, which still leaves 1.35 m to the office front.
5. **Openings with no depth.** Not fixed since the first judging. The floor doors' leaves stand 0.05 m proud of the brick with a 0.09 m frame (lines 1836 to 1841), the toilet door the same on the end wall (lines 1945 to 1948), and the door lights are dark screens (line 1844). Doors "cut through" a wall read as doors fixed to it (`1200_breakroom_clock_ots.jpg`, `1200_breakroom_lockers_ots.jpg`). The office's back window is now acceptable because the racking behind it gives it depth. Fix: a 0.10 to 0.15 m reveal box round the floor doors and the toilet door, the leaf at the back of it; a dim lit pane in each door light by day.
6. **Three fixed things still read as boxes.** Not fixed. The clock over the screen is a white square with one stroke, and the PA horn a grey cube 0.22 m deep (lines 1973 to 1975; `extra_door.jpg` and `1200_breakroom_desk_front_ots.jpg`, top left). The vest and coat are a yellow slab and a grey slab (lines 1942, 1943; `1200_breakroom_lockers_seat.jpg`). Fix: a round face with a rim for the clock and a flared prism for the horn now; the coats may go to stage 2 but should not ship as slabs.
7. **Four lockers and sixteen cards for forty people; a sitting desk for Ken.** Not fixed, and listed in the reading as left to dressing. A second bank of lockers is furniture of the base, not dressing, and the wall between the lockers and the toilet door (z 4.65 to 5.35, where the hooks are, line 1941) takes one. `ken.json` has "a decade at a standing desk": a standing-height shelf under the back window would make the office his.
8. **The reading names no real building.** As at both earlier judgings. The shed's own reading has named pegs; this one has a type. Fix: name one real freight house or depot employees' room, or one photo, that the plan follows. One line in the reading is also loose: the time clock is not "beside you" at the street door, it is 4.3 m along on the brick wall.

Small things, no action needed for a pass:
- The two lunch tables are the same model with the same chair colours in the same places (`extra_door.jpg`). A stage 2 matter, but it shows at stage 1.
- `breakroom_desk_front` stands in the office doorway by design, with 0.55 m and 0.25 m either side. While someone is at the desk, nobody else gets in or out, Ken included. Both earlier evaluators accepted this and so do I; it should be watched when two locals are sent to the office at once.
- The coat rail's end touches the toilet door's frame at z 5.35 (lines 1941, 1946).

Credit where it is due:
- The fixes were done as asked and measured, not approximated: the seat anchors are on chair centres, the rack is clear of the jamb by a real margin, the counter runs to the wall, the arrival anchor has open floor all round it.
- Every route but one is generous: 2.1 m in front of the floor doors, 1.8 m between the counter and the first table, 1.7 m between that table and the column, 1.4 m and more to the lockers and the toilet door.
- Ken's sight lines survive the changes. Measured from his chair: the street door through his doorway, and the whole width of the floor doors through the hatch (crossing the hatch wall between z 1.25 and 1.59, inside the 0.9 to 1.8 opening, clear of the machine, the fridge and the first leaf).
- The back window is now the best small thing in the office: rack frames, two cartons and two lamps a long way down a dark shed (`extra_backwindow.jpg`).
- Push bars on the room side of the floor doors and the street door: both open the way a fire officer would want.
- The top-down shot was worth adding. It is what showed defect 1.

## Compared with gold

No gold example is named in the playbook yet, so none was used.

## Best thing

Still the brick wall: the double doors under their lintel and hard-hat sign, the time clock and its two racks with empty slots, the union board. One wall says the building is older than the room, where the work is, and that people here are counted in and out. Keep it as it is, apart from defect 5.

## What would lift it to a pass

- Give the way to Ken's chair 0.9 m (defect 1), and show it walked: a local and the player from the street door to `breakroom_dispatch` and out again. This alone moves works in play to 4 and the average to 4.0.
- Take the solid leaf off the glazed screen, or glaze it (defect 2).
- Give the hatch 0.1 m of air from the machine and bring its anchor within reach of the shelf (defect 3).

None of these changes the plan. All three are positions and one door, and all three come from the last round of fixes meeting each other in the same 3.4 m by 2.9 m corner. Check that corner as a whole after the next change, from the top-down view.

## Carried over to stage 2 (not scored)

- Lettering on every sign: DISPATCH, HARD HATS BEYOND THIS POINT, the safety board; the lockers' sticker text is gibberish ("BANT BSEER").
- The floor reads as new white tile; block, brick and ceiling are clean and even.
- The cupboard lamp burns out the wall behind the coffee machine; the rest of the room is evenly bright, and the top-down view shows one soft pool in the middle of the floor.
- Microwave, sink, monitor and keyboard are plain blocks; the counter front and cupboards are bare slabs.
- The dead tube by the windows does not show as dead at noon. No night shots were delivered, and this room's hour is three in the morning.
- The two tables need to differ.
- Luis's note on a locker, Tasha's binder, the memo face up on the desk, the dollar the machine ate.

VERDICT: return
