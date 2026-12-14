# Tri-County Freight breakroom: base interior evaluation 3 (stage 1)

Evaluator: independent, on the tree as handed over (no git in this copy, so no commit id). This is the second judging round; `breakroom-1.md` and `breakroom-2.md` both failed it at 3.86 on works in play.

Evidence: the 40 shots at 12:00 in `Docs/Interiors/breakroom/` (34 anchor shots, of which the three `1200_warehouse_*` are byte-for-byte the three `1200_breakroom_*`, plus `extra_plan.jpg`, `extra_door.jpg`, `extra_hatch.jpg`, `extra_office.jpg`, `extra_table2.jpg`, `extra_backwindow.jpg`) and `interiors.txt`, all looked at before anything else. Then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/breakroom/reading.md`, `Breakroom`, `Room`, `Counter`, `FrontGlass`, `WindowSills`, `Radiator`, `AnnexDesk` and `AnnexChair` in `BuildingInteriors.cs`, `HomeFurniture` in `TownGenerator.cs`, the prop sizes in `PropBuilder.cs`, the player's capsule in `GameRoot.cs`, the breakroom and warehouse lines of `Docs/Interiors/base/verify.txt`, the place rows in `harlan_mills.json`, `world.json` and `work.json`, and the files for ken, tasha, hana and luis.

Limits of this evidence: I could not take my own shots (no Unity here), so I judged the maker's, and checked every position by measuring from the code. The build machine's figures are taken as given: Verify PASS with 240 anchors, all `breakroom*` and `warehouse*` anchors reachable, tests 973 of 973, console clean, the `lunch_table` model 1.20 m by 1.45 m with its chairs. There are no night shots and no shot of a local standing or sitting (the place is switched off in the data). `visual-refs/` is not in this copy, so nothing was compared with pegs. Not scored, by instruction: which anchor the game picks, the `visible: false` flag, the 1.8 m inside doorway, the shed's shell and street front, and loose furniture being out of the bake.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Read blind as the clock-in room of a freight shed with the dispatcher's office in its corner, and the plan view confirms it. The office's open door leaf now stands across most of its own glazed screen, and the hatch is jammed against the drinks machine |
| One building | 4 | Both front windows and the street door are the outside's own openings, and what shows through each from the street is what is behind it. The floor doors and the toilet door still sit on the wall face with no reveal |
| Built in | 4 | Brick wall with lintel and double doors, block-and-glass office with hatch, a pair of door leaves, boxed column, a kitchenette that now runs to the wall, time clock and racks, sprinkler main, sills, radiator. The clock and the PA horn are still boxes |
| Specific (stage 1 level) | 4 | Card racks with empty slots, the hard-hat doors, the union board, the paperwork hatch, the keys in the office: a union freight depot, not any staff room. Four lockers for forty people |
| Light (sources only) | 4 | Two windows, three strips with one tube out, the cupboard lamp and the machine's glow are all built and seen. The office's back window now shows racking and two far lamps |
| Works in play | 4 | Every blocking fault from rounds 1 and 2 is gone: both seats are on chairs, the arrival anchor is on open floor, the street door is clear, the hatch is clear, eight of eleven cameras are clear. A thin 4: the only way to Ken's own chair is now 0.75 m at the desk corner, and nobody has been shown seated or walking |
| Serves the game | 4 | From the door you see Ken's desk in his doorway; Hana and Luis face each other across a table; a form goes through a hatch you can see Ken through; the player clocks in at a real clock |
| **Average** | **4.00** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met** | With nothing to spare |
| **Result** | **PASS** | Narrow. Defect 1 must be fixed before stage 2 dresses the office; it is one number |

Lived in is not scored (stage 2). Surface finish, wear, lettering, small dressing, lighting mood and night shots are carry-overs, listed at the end.

## Gate 1, hard checks

| Check | Result |
| --- | --- |
| `reading.md` exists and names the real plan | Pass, weakly: it names a type ("the employees' room of a mid-century freight house") but still no building, photo or drawing |
| Every window and door matches the exterior | Pass: `FrontGlass` reads the outside's own bays (2.3 m of glass at a 0.7 m sill, either side of a centred door); `1200_warehouse_front.jpg` and the inside shots agree in both directions |
| Fits inside the exterior with real wall thickness | Pass: 8.5 m by 6.5 m inside a 9 m by 7 m notch |
| Every named anchor present and reachable | Pass (Verify, all eleven) |
| Walking routes at least 0.9 m | Pass everywhere in the main room (narrowest 1.3 m). **One miss, measured:** 0.75 m between Ken's desk and the office's front wall, on the only way to `breakroom_dispatch` (defect 1). The bake does not see it because the desk is loose |
| Camera does not pass through walls or furniture | Pass: three of eleven pulled in (`breakroom_dispatch` 0.83 m, `warehouse_inside` 1.62 m, `breakroom_table` 1.91 m), none in a way that hurts a shot |
| At least five built-in elements | Pass: ten |
| At least two time layers | Pass: 1900 brick, 1960s block room and office, later tile ceiling and machines |
| Light sources marked | Pass |
| No console errors; tests pass | Pass, as reported |

Earlier evaluations in this folder passed a base with one loose-furniture route under 0.9 m and asked for it before stage 2 (`annex-11.md`, defect 4). I have held this room to the same line, not a softer one, and say so plainly: by the letter of the check the route to Ken's chair fails by 15 cm.

## What it reads as having been built as

My note, written from the shots before I read anything: *"The staff room of a freight shed, built in grey block inside the front of a big tin shed: a steel PUSH door between two wide windows. About 8 m by 6 m, tile ceiling with strip lights on rods and a red sprinkler pipe across it. One side wall is old brown brick with grey steel double doors under a black lintel and a yellow sign, and beside them, by the street window, a time clock between two card racks: that is the way to the floor, and this is where the shift clocks in. Across the back, from the brick: a notice board, a counter with sink, coffee machine, microwave and cupboards over, a big steel fridge, a red drinks machine. In the back corner a block office with a green sign over a wide doorway, a desk with a CRT facing out, a filing cabinet, a key board, a dark window with racking behind it, and a hatch with a shelf in its side wall, tight beside the drinks machine. A black and yellow column at the office corner. On the far wall four lockers, two hanging things and a brown door, hard in the corner by the window. Two tables of four, one near the middle and one by the far window. I would come in, have open floor in front of me, the first table ahead to the brick side, and Ken's desk visible through his doorway past the column. Wrong: from inside the office there are two brown doors flat on the walls either side of the doorway, and the right-hand one stands in front of the glass screen, which from the room side shows as a grey slab behind the glass; the hatch shelf runs into the side of the drinks machine; a dark cube and a grey square over the office that I cannot name; every sign blank; the far quarter of the room by the lockers is empty."*

That is the reading's plan item for item. Nothing in it had to be explained to me.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes.** Take out the two tables, the desk and chair, the cabinet, the lockers, the fridge and the machine, and this is left:
- a brick wall of a different age from the other three, with steel double doors cut through it under an I-beam lintel, and a time clock between two card racks beside them;
- a block office partitioned into the back corner: block to the waist and glass over on the street side, a pair of door leaves hooked open in a framed doorway, a glazed hatch with a shelf and a paper slot in its side wall, a six-pane window on the warehouse floor in its back wall, a key board;
- a boxed and striped steel column where the office corner meets the shed's frame;
- a counter with sink, tap and cupboards from the brick wall along the back;
- a red sprinkler main with heads under the tile ceiling, strip lights on rods;
- two deep-silled windows and a steel door on the street, a radiator under one window, a toilet door on the end wall.

Nobody would take that for a shop or a house. It says "the room where a works shift clocks in, with the dispatcher glazed into the corner", and the brick against the block says it was built inside something older.

What is weak with the furniture gone:
- The quarter by the far wall (between the street door, the toilet door and the office front) has only the toilet door and a coat rail fixed in it.
- One open door leaf covers most of the office's glass screen, so the fixed thing that explains the plan is half blinded (defect 2).
- The floor doors, the toilet door and the back window still have no depth (defect 5).
- The office has the room's ceiling at the room's height.

## The earlier defects, checked against the new shots and the code

Positions are in the room's own measure: x from the brick wall (0) to the locker wall (8.5), z from the back wall (0) to the street wall (6.5). Line numbers are in `Assets/Town/Runtime/BuildingInteriors.cs`.

| Earlier defect | Now | Measured |
| --- | --- | --- |
| Seat anchors between two chairs (1.4, 2.1) | **Fixed** | Lines 1959 and 1960: `t1x + 0.33`, `t1z -/+ 0.45`, that is (3.03, 2.70) and (3.03, 3.60), each on one chair, facing each other. `1200_breakroom_table_seat.jpg` and `_across_seat.jpg` have one chair back dead ahead. The reading now says chairs, not benches |
| Second table in the street door; `warehouse_inside` on it (1.1, 2.2) | **Fixed** | Line 1955: the table is at (6.0, 5.15), turned 6 degrees, footprint x 5.4 to 6.6. The door is x 3.55 to 4.95, so the table is 0.45 m past the jamb. `warehouse_inside` (4.25, 5.0) is 1.13 m from it. `extra_plan.jpg`, `extra_door.jpg` and `1200_warehouse_inside_*` show open floor |
| `breakroom` and `warehouse` in the passage (1.6, 2.2) | **Fixed** | Lines 1957 and 1958: (3.6, 4.4), 0.6 m off the first table's street-side corner. The way from the door to the kitchenette and the hatch keeps 1.3 m between this spot and the second table, and 1.66 m between the first table and the column |
| Office door leaf across the hatch, shelf through the leaf (1.2, 2.3) | **Fixed** | Line 1866: the hatch is now z 0.9 to 1.8 (0.9 m wide), its shelf ends at 1.85, the leaf starts at 1.92. `1200_breakroom_hatch_stand.jpg` shows the desk, the cabinet and the keys through a clear hatch. From (4.15, 1.35) the line to Ken's chair crosses the hatch at z 1.13 |
| One 0.92 m leaf in a 1.8 m frame (1.3, 2.4) | **Fixed**, with a side effect | Lines 1888 to 1894: a pair of 0.9 m leaves, one folded along the hatch wall, one flat on the screen. See new defect 2 |
| Ken's chair tight; 0.83 m way to it (1.5) | **Partly fixed, and the pinch has moved** | The chair is 0.86 m from the back wall (was 0.72), the camera pulls in to 0.83 m (was 0.69), the cabinet is in the back corner (line 1915). But the desk moved 0.15 m toward the street and a leaf now lies on the front wall: see new defect 1 |
| `breakroom_desk_front` 0.33 m from the desk (2.11) | **Fixed** | Line 1919: z 2.5, 0.475 m from the desk's edge at 2.025 |
| Card rack in the door jamb (1.7, 2.7) | **Fixed** | Line 1850: `tc = r.Z1 - 0.9f`. The rack starts at z 4.95; the jamb ends at 4.78. `1200_breakroom_clock_stand.jpg` shows two whole racks |
| Counter 0.5 m short of the brick (1.8, 2.9) | **Fixed** | Line 1923: `k0 = r.X0 + 0.02f`. `1200_breakroom_counter_ots.jpg` shows counter and cupboards meeting the brick |
| Warehouse floor black at noon (1.9, 2.5) | **Partly fixed** | Lines 1906 to 1912: racking frames, two cartons and two lamps behind the office's back window. `extra_backwindow.jpg` and `1200_breakroom_desk_front_stand.jpg` now read as a window on a dim floor. It is all drawn within 3 mm of the glass, so it has no depth, and the two wired lights in the floor doors (line 1844) are still dark squares |
| Openings with no reveal (1.10, 2.6) | **Not fixed** | Floor doors at `r.X0 + 0.05f` (lines 1839, 1840), toilet door at `r.X1 - 0.05f` (line 1945), back window at `r.Z0 + 0.052f` (line 1903) |
| Clock, PA horn, coats read as boxes (1.11, 2.8) | **Not fixed** | Lines 1973 to 1975 and 1942, 1943. `extra_door.jpg`, upper left: a dark cube and a grey square |
| Four lockers and about sixteen cards for forty people (1.12, 2.10) | **Not fixed**; the reading now lists it as a known limit for the dressing pass | Line 1940 |
| Ken's standing desk (1.12) | **Not fixed**; listed as a known limit | `ken.json` line 302 |
| Brick wall has no outside (1.13, 2.6) | Not this job (the works builder's shell) | |
| Reading names no real building (gate 1, both rounds) | **Not fixed** | |

## Defects, ranked

1. **The only way to Ken's chair is 0.75 m wide at the desk corner. New, caused by two of the fixes together.** The desk (line 1900, `AnnexDesk(r, kx, r.Z0 + 1.65f, ...)`) is 1.5 m by 0.75 m, so it covers x 5.55 to 7.05, z 1.275 to 2.025. Its street-side corner at x 7.05 is exactly on the line of the doorway's jamb (`dd1` = 7.05). The office's front wall is at z 2.82, and the second door leaf lies on it from x 7.10 to 8.00 with its face at z 2.765 (lines 1891, 1892). So to get from the doorway round the desk to the chair you pass a neck of 0.795 m (desk corner to jamb), then 0.745 m (desk edge to leaf). The other side of the desk is 0.30 m (desk to the first leaf) and has the hatch shelf in it. In round 1 this neck was 0.945 m; the desk has since moved 0.15 m toward the street and the leaf added 0.055 m. The walker is 1 m across and the player's capsule is 0.7 m (`GameRoot.cs` line 119), so the player just fits and a local has to rub the desk. Verify says reachable only because the desk is loose. This is Ken's seat every night and Tasha's every day. Seen in `extra_plan.jpg` (the desk's corner against the doorway's edge) and `1200_breakroom_dispatch_stand.jpg`. Fix: put the desk back at `r.Z0 + 1.45f` on line 1900 and leave the chair and `breakroom_dispatch` at 0.86 (the seat tucks 0.2 m between the pedestals, as a chair does). The neck becomes 0.945 m to the leaf. Move `breakroom_desk_front` (line 1919) to `r.Z0 + 2.35f` and the strip light (line 1972) to `r.Z0 + 1.45f` with it.
2. **The open door leaf covers most of the dispatcher's glass screen. New, caused by the pair of leaves.** The screen's glass runs x 7.17 to 8.50 (line 1880). The second leaf is drawn flat against its inside from x 7.10 to 8.00 (lines 1891 to 1893), so 0.83 m of 1.33 m of glass is behind a solid door. From the room the screen shows a grey slab behind the glass (`extra_door.jpg`, `extra_table2.jpg`, left of the office doorway); from Ken's side a brown door stands in front of the glass with a 0.5 m strip left beside it (`1200_breakroom_dispatch_stand.jpg`, `extra_office.jpg`). From his chair the lines to the lockers and to the toilet door cross the screen at x 7.57 and 7.18, both behind the leaf. He still has the street door through his doorway and the floor doors through the hatch, so the plan's main point survives, but the reading's "glazed so the dispatcher sees who comes in" is half undone by the room's own door. Fix, without touching the opening: make both leaves half-glazed (a `glass_pane` light from 1.0 m to 2.0 m in each leaf in place of the solid `door_flat` above the waist), which also suits a 1960s works office; or take the second leaf off and leave hinge cuts on the `dd1` jamb.
3. **The hatch is jammed against the drinks machine. New, caused by moving the hatch.** The hatch now starts at z 0.9 (line 1866) and its shelf at 0.85 (line 1871). The machine (line 1935, 0.9 m by 0.8 m at x 4.55, z 0.45) has its face at z 0.85 and its side 0.1 m from the hatch wall. So the shelf's end meets the machine's front corner, and in `extra_hatch.jpg`, `1200_breakroom_hatch_seat.jpg` and `_stand.jpg` it reads as a shelf running into the machine. `breakroom_hatch` (line 1920) is at (4.15, 1.35), 0.5 m in front of the machine and across the fridge's right door, so whoever hands in a form stands where the next person buys a drink. A little of that is right for this room; touching is not. Fix: `hz0 = r.Z0 + 1.1f` (a 0.7 m hatch, 0.2 m clear of the machine's face). The anchor follows by itself to z 1.45, and the line to Ken still crosses the hatch.
4. **The clock and the PA horn over the office are still boxes** (lines 1973 to 1975). Asked for in both earlier rounds. `extra_door.jpg`, `1200_breakroom_desk_front_ots.jpg`: I read a junction box and a blank panel again. Fix: a round rimmed face (`r.Prism`, 12 sides, laid on the wall) for the clock; a flared prism for the horn (`r.Prism` with `topRadius` larger than `radius`).
5. **The doors in the brick wall and the toilet door still have no reveal** (lines 1836 to 1841, 1945 to 1948). The leaves stand 5 cm in front of the wall face. `1200_breakroom_clock_ots.jpg`, `1200_breakroom_lockers_ots.jpg`. Fix: where the wall thickness allows it, set the leaf 0.1 m behind the face with a reveal box each side; the lintel already does this for the head of the floor doors. The two wired lights in the floor doors (line 1844) want a lit pane behind them, as the office window now has.
6. **The far wall is packed into the corner while the quarter in front of it is empty.** The coat rail ends at z 5.35 exactly where the toilet door's frame starts (lines 1941, 1946), and the frame's other side at z 6.35 meets the window sill's end (6.34). `1200_breakroom_lockers_ots.jpg`: a door hard in the corner against the window reveal. Four lockers stand for forty people (line 1940). Fix: this is the place for a second bank of lockers (first bank to `gz + 0.62f`, a second at `gz + 1.84f`, which fills z 2.92 to 5.34 up to the toilet door's frame), with the hooks moved to the block beside the street door. It can wait for stage 2 if the lead prefers, as the reading says, but then the toilet door should move 0.15 m off the window.
7. **Two chairs of the second table cannot be sat in.** The table at z 5.15 (line 1955) puts its street-side chair backs at about z 5.88, and the window sill stands out to 6.34: 0.46 m. Not an anchor, and the playbook asks for furniture that blocks something slightly, so this is small. Fix if wanted: `t2z = r.Z1 - 1.6f`, which still leaves 1.2 m to the office front and more than 1 m to `warehouse_inside`.
8. **`reading.md` still names no real building, plan or photograph.** Two evaluations have said so. One named freight house or depot employees' room would settle it.

Credit where it is due:
- Every fault that failed rounds 1 and 2 was fixed where it was, by position, without touching the plan.
- Every conversation is face to face and measured: 0.9 m across the lunch table on two real chairs; across Ken's desk with the CRT off the line between the faces (x 6.55 to 6.95 against x 6.3); through the hatch.
- Ken's sight lines hold in the code: the street door through his doorway (crossing the office front at x 5.56, inside the 5.25 to 7.05 opening) and the floor doors through the hatch (crossing at z 1.42, inside 0.9 to 1.8, through the 0.27 m paper slot at seated eye height).
- Whoever stands at `breakroom_desk_front` has the open doorway behind them, so the camera there is clear in a 2.8 m room.
- The first view (`extra_door.jpg`) is open floor, the column, Ken's desk in his doorway and the machine glowing beyond.
- From the street each window shows what is behind it (`1200_warehouse_front.jpg`): lockers and the toilet door through one, the kitchenette, the brick and the floor doors through the other.

## Anchors, measured

| Anchor | Room x, z | Facing | Nearest thing | Camera |
| --- | --- | --- | --- | --- |
| `warehouse_inside` | 4.25, 5.0 | back wall | second table, 1.13 m | pulled in to 1.62 m by the street door |
| `warehouse`, `breakroom` | 3.6, 4.4 | toward the first table | first table's corner, 0.6 m | clear |
| `breakroom_table` | 3.03, 2.70 | street | on a chair | pulled in to 1.91 m by the fridge |
| `breakroom_table_across` | 3.03, 3.60 | back wall | on a chair | clear |
| `breakroom_counter` | 1.36, 1.5 | counter | counter front, 0.86 m | clear |
| `breakroom_hatch` | 4.15, 1.35 | hatch | shelf 0.73 m, machine face 0.5 m | clear |
| `breakroom_dispatch` | 6.3, 0.86 | street | on Ken's chair; back wall 0.86 m | pulled in to 0.83 m |
| `breakroom_desk_front` | 6.3, 2.5 | Ken | desk edge 0.475 m | clear |
| `breakroom_lockers` | 7.1, 3.9 | lockers | lockers' face 0.9 m, second table 0.7 m | clear |
| `breakroom_clock` | 0.95, 5.6 | time clock | radiator 0.7 m | clear |

## Compared with gold

No gold example is named in the playbook yet, so none was used.

## Best thing

Still the brick wall: the double doors under their lintel and sign, the time clock between two card racks with empty slots, the union board. One wall says the building is older than the room, where the work is, and that people here are counted in and out. The best fix of this round is the lunch table: two people on two real chairs, 0.9 m apart, with the kitchenette behind one and the street behind the other.

## Before stage 2

- Defect 1 (the desk, one number) is required. Re-shoot `breakroom_dispatch` and `breakroom_desk_front`.
- Defects 2 and 3 should go in with it; each is a few lines and neither changes the plan.
- When the lead switches the place on, shoot a local seated at each table anchor and at Ken's chair, and one walking from the street door to Ken's chair. Nobody has yet seen a body in this room.

## Carry-overs to stage 2 (not scored)

- Lettering: DISPATCH, HARD HATS BEYOND THIS POINT, the safety board; the lockers' stickers are gibberish ("BANT BSEER").
- The lino reads as new white ceramic; block, brick and ceiling are clean and even.
- The microwave, the monitor and the keyboard are plain blocks; the coat and the vest are slabs; the office chair is a blue slab from the front.
- The cupboard lamp burns out the wall behind the coffee machine; the dead tube does not show as dead by day.
- No night shots. This room's hour is three in the morning.
- Ken's standing desk, more lockers and cards, Luis's note on a locker, Tasha's binder, the memo on the desk, the dollar the machine ate.

VERDICT: pass (narrow; defect 1 before stage 2)
