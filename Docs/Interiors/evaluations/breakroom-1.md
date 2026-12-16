# Tri-County Freight breakroom: base interior evaluation 1 (stage 1)

Evaluator: independent, tree as delivered (no git in this checkout). Evidence: the 38 shots at 12:00 in `Docs/Interiors/breakroom/` (36 anchor shots, of which the three `warehouse_*` are byte-identical to the three `breakroom_*`, plus `extra_from_door.jpg` and `extra_office.jpg`) and `interiors.txt`, all looked at before anything else. Then the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/breakroom/reading.md`, `Docs/Architecture/works/reading.md`, `Breakroom`, `Room`, `Shell`, `FrontGlass`, `WindowSills`, `ShopStrip`, `AnnexDesk` and `AnnexChair` in `BuildingInteriors.cs`, the `partRoom` notch in `TownGenerator.cs`, `HomeFurniture` (loose furniture), the prop sizes in `PropBuilder.cs`, the place row in `harlan_mills.json`, the `breakroom` mood in `daylight.json`, the `warehouse*` and `breakroom*` lines of `Docs/Interiors/base/verify.txt`, and the files for ken, tasha, hana and luis.

I did not take my own shots (no Unity here), so this is judged on the delivered shots checked against the code. The pegs folder (`visual-refs/interiors/`) is not in this checkout, so nothing was compared with a photo. Not scored, by instruction: which anchor the game picks, the `visible: false` flag on the place, the 1.8 m inside doorway, and the warehouse floor beyond the double doors.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | The shots alone say "staff room at the front of a freight shed, with the dispatcher's office in the corner". The office door leaf stands across its own hatch, one 0.92 m leaf hangs in a 1.8 m frame, and the kitchen counter stops 0.5 m short of the wall |
| One building | 4 | Front windows, door, sills and the views in and out all agree, and the room sits in a real notch with 0.25 m walls. The floor doors, the toilet door and the office's back window are frames laid on the wall with no reveal, and the old brick wall has no trace outside |
| Built in | 4 | Brick wall and steel lintel, the glazed office with hatch, the boxed column, kitchenette, time clock and card racks, sprinkler main, radiator and sills. The clock, the PA horn and the coats read as plain boxes |
| Specific (stage 1 level) | 4 | A freight depot's clock-in room, not any canteen: card racks with empty slots, the hard-hat doors, the union board, the hatch. Ken's file gives him a standing desk and he has a sitting one; four lockers and about sixteen cards for "forty people" |
| Light (sources only) | 4 | Two front windows, three twin strips with one tube out, the lamp under the cupboards and the vending machine's glow are all built and visible. The "one light far off" in the office's back window is not there |
| Works in play | **3** | Usable, but the second table stands in the street door, the `warehouse_inside` anchor is inside that table, the two seat anchors are between chairs, and the hatch anchor looks at a door leaf |
| Serves the game | 4 | Ken at his desk sees the street door and the floor doors; the hatch, the desk front, the lockers, the counter and the machine each carry a scene that is already in the files |
| **Average** | **3.86** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | Works in play is 3, and the average is under 4 |
| **Result** | **FAIL** (return) | |

Lived in is not scored because it is a stage 2 criterion. Surface finish, wear, prop textures, small dressing, lighting mood and night shots are carried over, listed at the end.

## Gate 1, hard checks (stage 1)

| Check | Result |
| --- | --- |
| `reading.md` exists and names the real plan it follows | Partly. It names a type ("the employees' room of a mid-century freight house") but no building, plan or photo for the room. The shed's own reading has seven named pegs |
| Every window and door matches the exterior | Pass. `FrontGlass` reads the same bays as the front; sills at 0.7 m both sides; the shots agree |
| Fits inside the exterior with real wall thickness | Pass. 9 m by 7 m notch, 8.5 m by 6.5 m inside, 3.8 m notch for a ceiling of about 3 m |
| Every named anchor present and reachable | Pass in `verify.txt` (all eleven reachable). But the lunch tables are left out of the NavMesh bake, so "reachable" does not see defect 1 |
| Walking routes at least 0.9 m | **Fail** at the street door (defect 1), and 0.83 m at the way to Ken's chair (defect 5) |
| Camera does not pass through walls or furniture | Pass, by pulling in: `breakroom_dispatch` to 0.69 m, `breakroom_table` and `warehouse_inside` to 1.63 m |
| At least five built-in elements | Pass (ten listed, all found) |
| At least two time layers | Pass (1900 brick, 1960s block room, later tile ceiling and machines) |
| Light sources marked | Pass (three strips, two lamps, `daylight.json` has a `breakroom` mood) |
| No console errors; simulation tests pass | Pass as reported (973 of 973, PASS on the tip; one Unity CDN timeout) |

## What it reads as having been built as

My note, written before I read any docs: *"A big grey tin shed with a low office strip let into its front under a canopy: a steel door between two wide windows. Inside is one room, about 8 m by 6 m, block walls, tile ceiling, lino. An old brick wall runs down one side with steel double doors under a black lintel, a time clock and two card racks beside them, so those doors go to the shed floor and this is where the shift clocks in. Kitchenette across the back: cupboards, sink, coffee, a big fridge, a red drinks machine. A block office is partitioned into the back corner, with a hatch and shelf facing the kitchen side, a wide framed doorway facing the street, a desk and a CRT, a filing cabinet, and a dark six-pane window in its back wall. A black and yellow column stands at the office corner. Lockers and a brown door, probably a toilet, on the end wall. Two tables of four. From the door: the tables first, then the office doorway with the desk in it, the red machine glowing beyond."*

That matches the reading on every point, which is the best evidence for "a real plan". What I listed as wrong, also before reading:
- a brown door leaf standing in the hatch, with the hatch shelf going through it;
- a table and a blue chair right in front of the street door;
- the office window on the back wall flat black;
- every sign blank (green over the office door, yellow over the double doors, white by the street door), and the lockers' stickers in gibberish;
- a gap between the end of the kitchen counter and the brick wall;
- two hanging blocks, grey and yellow, beside the lockers that I could not name;
- a large empty square of floor between the street door, the lockers and the office.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes.** With the tables, the desk, the chair, the cabinet, the lockers, the fridge and the machine gone, this is left:
- a brick wall of a different age from the other three, with steel double doors cut through it under an I-beam lintel, and a time clock with its two card racks beside them;
- a block office partitioned into the back corner, block to the waist and glass over on the street side, with a paperwork hatch, shelf and slot on the other;
- a boxed and striped steel column where the office corner meets the shed's frame;
- a counter with a sink and cupboards across the back;
- a red sprinkler main with heads under the tile ceiling, strip lights on rods;
- two deep-silled windows and a steel door on the street, a radiator under one window;
- a toilet door on the end wall.

That still says "the room where a works shift clocks in, with the dispatcher's office in it". It is not a box. The weak points with the furniture gone:
- The locker half (about 3.3 m by 3.5 m between the street door, the end wall and the office front) has nothing fixed in it but the toilet door and a coat rail. It is the emptiest part of the room in the shots as well (`extra_from_door.jpg`, `1200_breakroom_lockers_ots.jpg`).
- The office doorway is a 1.8 m frame with one 0.92 m leaf. Empty, it reads as an opening no builder would have framed.
- The floor doors, the toilet door and the office's back window have no depth: each is a frame and a panel standing 5 cm proud of the wall face.

## Defects, ranked

1. **The second lunch table stands in the street door, and the `warehouse_inside` anchor is inside it.** `Breakroom`: `r.LooseProp("lunch_table", r.X0 + 3.7f, r.Z1 - 1.3f, 9)` puts a 1.9 m by 1.6 m table and chairs at x -0.55, 1.3 m in from the street wall. The door is at x 0. So the table's street-side chair is about 0.5 m inside the door and centred on it, and the way past it to the right is about 0.6 to 0.8 m, under the 0.9 m rule. `r.Anchor(p.Id + "_inside", dx, r.Z1 - 1.5f, 200)` then stands 0.2 m further in than the table's centre line, on its top. The tables are out of the NavMesh bake (`HomeFurniture`, an obstacle that does not carve), which is why `verify.txt` still says reachable. Shots: `1200_breakroom_table_ots.jpg` and `_stand.jpg` (table and blue chair across the foot of the PUSH door), `extra_office.jpg` (the same from Ken's side), `1200_warehouse_inside_seat.jpg` (a chair back fills the frame 0.4 m in front of the anchor). Fix: move the second table to about `r.X0 + 2.2f, r.Z1 - 1.9f` (under the brick-side window, by the radiator) so it is clear of the door by 1.5 m, keep its 9 degrees, move its strip light with it, and check `warehouse_inside` again.
2. **The office door leaf stands across the hatch, and the hatch shelf goes through it.** The leaf is folded back inside along the hatch wall from z `gz - T - 0.92` to `gz - T` at x `dd0 - 0.05`. The hatch runs to `hz1 = gz - 0.35`, so the leaf covers the street-side 0.65 m of the 1.45 m hatch, and the shelf (`gx + T + 0.22` on the office side) passes through the leaf at 1.0 m. `breakroom_hatch` is at `(hz0 + hz1) * 0.5f + 0.2f`, so whoever hands in a form there is facing the leaf, not Ken. Shots: `1200_breakroom_hatch_stand.jpg`, `_seat.jpg` and `_ots.jpg` (brown door fills the left half of the hatch), `extra_office.jpg` and `1200_breakroom_dispatch_stand.jpg` (shelf through the leaf), `1200_breakroom_ots.jpg`. Fix: hinge the leaf at the other jamb (`dd1`) so it folds back along the low glazed wall, or shorten the hatch to end before the leaf (`hz1 = gz - 1.1f`) and drop the `+ 0.2f` from the anchor.
3. **One 0.92 m leaf in a 1.8 m doorway.** The width is on purpose, but the leaf cannot close the opening, so the frame reads as a mistake (`1200_breakroom_desk_front_ots.jpg`, `1200_breakroom_dispatch_ots.jpg`). Fix: a pair of 0.9 m half-glazed leaves, both stood open, or a 0.9 m leaf with a fixed glazed panel filling the rest of the frame above a block dwarf wall, if that still bakes.
4. **The two seat anchors are not on chairs.** `breakroom_table` and `breakroom_table_across` are at `t1x`, the middle of the table's long sides, and the `lunch_table` prop has two separate chairs each side, not the benches the reading and the code comment name. A local sat there is between two chairs. Shots: `1200_breakroom_table_seat.jpg` and `1200_breakroom_table_across_seat.jpg` (two chair backs opposite, either side of centre). Fix: move both anchors about 0.45 m along x onto a chair, or give this table real benches.
5. **Ken's chair is tight.** `breakroom_dispatch` is 0.72 m from the back wall, and the camera is pulled in to 0.69 m (`interiors.txt`; `1200_breakroom_dispatch_ots.jpg`). The only way round the desk to the chair is between the desk corner (x `kx + 0.75`, z `r.Z0 + 1.875`) and the filing cabinet at `r.X1 - 0.35f, gz - T - 0.45f`: about 0.83 m. The other side is 0.37 m and has the hatch shelf in it. Fix: move desk, chair and both anchors 0.3 m toward the street, and stand the cabinet in the back corner beside the key board.
6. **`breakroom` and `warehouse`, the anchors the schedules use, stand in the room's main passage.** `t1x + 1.5f, t1z + 0.1f` is in the 1.3 m gap between the end of the first table and the office column, on the way from the street door to the kitchenette and the hatch. One person standing there leaves 0.3 m and 0.5 m either side. Shot: `1200_breakroom_stand.jpg`. Fix: move it 0.6 m toward the street, off the line between the column and the table end, or to the far side of the table by the floor doors.
7. **The "in" card rack is sunk into the floor doors' jamb.** `cz = tc - 0.65f` equals `fd1`, and the jamb is `fd1` to `fd1 + 0.08f` and deeper than the rack, so 8 cm of the rack and the ends of its cards are inside the jamb. Shots: `1200_breakroom_clock_seat.jpg` and `_stand.jpg` (left rack narrower than the right, hard against the black frame). Fix: `tc - 0.5f`.
8. **The kitchen counter stops 0.5 m short of the brick wall.** `k0 = r.X0 + 0.5f` leaves a dead slot at the end of a built-in counter, and the cupboards stop with it. Shot: `1200_breakroom_counter_ots.jpg` (dark gap at the right end). Fix: run counter and cupboards to the wall (`k0 = r.X0 + 0.03f`), or put something that belongs there in the slot (a bin, a mop sink) at stage 2.
9. **The office's back window is a flat black panel at noon.** The reading promises "racking, a light a long way down it". Shots: `1200_breakroom_desk_front_stand.jpg`, `_seat.jpg`, `1200_warehouse_inside_ots.jpg`. It reads as a blackboard with glazing bars. Fix: one small lit quad and a few dim uprights behind the glass, inside the wall's thickness, so it reads as a window on a dark floor. The same would help the two wired lights in the floor doors.
10. **Openings with no depth.** The floor doors (`r.X0 + 0.05f`), the toilet door (`r.X1 - 0.05f`) and the back window (`r.Z0 + 0.052f`) all stand proud of the wall instead of sitting in it. Shots: `1200_breakroom_clock_ots.jpg`, `1200_breakroom_lockers_ots.jpg`. Fix: a 10 to 15 cm reveal box round each, the leaf or glass at the back of it. The lintel already does this job well for the top of the floor doors.
11. **Fittings that read as boxes.** The clock over the office glass is a white square with one dark stroke (`extra_from_door.jpg`, upper left); the PA horn is a grey box (`1200_breakroom_desk_front_ots.jpg`, top left); the coat and hi-vis vest are two slabs (`1200_breakroom_lockers_seat.jpg`); the office chair is a blue slab from the front (`1200_breakroom_desk_front_stand.jpg`). Fix: a round face for the clock and a flared prism for the horn now; the rest can go to stage 2 props.
12. **Ken's desk against his file.** `ken.json` gives him "a decade at a standing desk". The office has only a sitting desk. Not a failure, since every beat says "the dispatch desk", but a standing-height dispatch shelf under the hatch or the back window would make the room his. Likewise four lockers and about sixteen time cards are thin for "forty people clock in here": a second bank of lockers on the empty end wall would fill the dead quarter of the room at the same time.
13. **The brick wall exists only inside.** The reading's best time layer, the 1900 freight house wall, has no counterpart on the grey-sided front (`1200_warehouse_front.jpg`). For whoever owns the shell: a strip of the same brick showing at the foot or the corner of the notch outside would make the story true from the street.

Credit where it is due:
- The front agrees with the inside in both directions. From the street (`1200_warehouse_front.jpg`) the left window shows the toilet door and the lockers and the right one the kitchenette, the brick and the floor doors; from inside (`1200_breakroom_table_stand.jpg`, `1200_breakroom_dispatch_seat.jpg`) the van and the pallets are where the street shot has them.
- The first view from the door (`extra_from_door.jpg`) puts Ken's desk in the office doorway, with the machine glowing past the column.
- Ken's sight lines are real: from his chair he has the street door through his doorway and the floor doors through the hatch (`1200_breakroom_dispatch_seat.jpg`, checked in the code).
- Nobody at `breakroom_desk_front` is hidden by the monitor, and the camera there is clear, standing in the doorway.

## Best thing

The brick wall with the floor doors, the lintel and the time clock. One wall tells you the building is older than the room, where the work is, and that people here are counted in and out. Worth copying wherever a later room has been built against an older one.

## Carried over to stage 2 (not scored)

- Lettering on every sign: DISPATCH, HARD HATS BEYOND THIS POINT, the safety board; PUSH is on the inside of the street door too.
- The lockers' sticker text is gibberish ("BANT BSEER").
- The lino reads as new white ceramic, and the block and brick are clean and even.
- Microwave, sink, monitor and keyboard are plain blocks.
- The dead tube by the windows does not show as dead at noon. No night shots were delivered, and this room is mostly used at three in the morning.
- Luis's note on a locker, Tasha's binder, the memo face up on the desk, the dollar the machine ate.

## What would lift it to a pass

- Move the second table out of the street door and re-check `warehouse_inside` (defect 1).
- Get the door leaf off the hatch and make the 1.8 m doorway closable (defects 2 and 3).
- Put the two seat anchors on seats (defect 4).
- Give Ken's chair 0.3 m more room and a 0.9 m way to it (defect 5), and take the `breakroom` anchor out of the passage (defect 6).

The plan, the shell and the fittings do not need rework. Everything above is positions and one door.
