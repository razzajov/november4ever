# Tri-County Freight breakroom: base interior evaluation 2 (stage 1)

Evaluator: independent, on the tree as handed over (no git in this copy, so no commit id). Evidence: the 38 shots at 12:00 in `Docs/Interiors/breakroom/` (36 anchor shots, of which the three `warehouse_*` are byte-for-byte the three `breakroom_*`, plus `extra_from_door.jpg` and `extra_office.jpg`) and `interiors.txt`, all looked at before anything else. Then the playbook (stage 1), `Docs/Architecture/breakroom/reading.md`, `Docs/Architecture/works/reading.md`, `Breakroom`, `Room`, `Shell`, `FrontGlass`, `WindowSills`, `AnnexDesk` in `BuildingInteriors.cs`, the front bays and room set-up in `BuildingBuilder.cs`, the `partRoom` notch in `TownGenerator.cs`, `HomeFurniture` (how loose furniture is kept out of the bake), the `lunch_table` model and prefab, the warehouse and breakroom lines of `Docs/Interiors/base/verify.txt`, the `breakroom` mood in `daylight.json`, and the files for ken, tasha, hana and luis.

Limits of this evidence: I could not take my own shots (no Unity here), so I judged the maker's. There are no night shots and no shot of a local standing or sitting anywhere (the place is switched off in the data), so "works in play" is judged from the shots plus measurements taken from the code and the table model. `visual-refs/` is not in this copy, so nothing was compared with pegs.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Read blind as the staff room of a freight depot with the dispatcher's glazed office in its corner. The office door is drawn open across its own hatch, and a lunch table stands in the street doorway |
| One building | 4 | Both front windows and the street door are the outside's own openings and the room sits in the notch with 0.25 m walls. The old brick wall leaves no trace outside, its doors are stuck on its face, and the floor behind the office window is black at noon |
| Built in | 4 | Brick wall with lintel and double doors, block-and-glass office, hatch, boxed column, kitchenette, time clock and racks, sprinkler main, sills, radiator. A real skeleton, with three pieces that misread |
| Specific (stage 1 level) | 4 | Time clock with half-empty card racks, hard-hat sign over the floor doors, union board, one dispatch desk for two shifts: a union freight depot, not any staff room. Four lockers for forty people |
| Light (sources only) | 4 | Two windows, three strips (one tube out), the cupboard light and the machine's glow are all built and visible. Mood left to stage 2 |
| Works in play | **3** | Cameras are clear and every conversation is face to face, but both table seats are between two chairs, the arrival anchor is on the end of the second table, and that table stands 0.65 m inside the street door |
| Serves the game | 4 | From the street door you see Ken through his doorway; the desk has a visitor's side where the memo lies; Hana and Luis face each other; the player clocks in at a real clock |
| **Average** | **3.86** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Not met** | Works in play is 3, and the average is under 4 |
| **Result** | **FAIL** | |

Lived in is not scored (stage 2). Surface finish, wear, prop textures, small dressing, lighting mood and night shots are carry-overs, listed at the end.

## Gate 1, hard checks

| Check | Result |
| --- | --- |
| `reading.md` exists and names the real plan | Pass, weakly: it names a type ("the employees' room of a mid-century freight house") but no building, photo or plan |
| Every window and door matches the exterior | Pass: `FrontGlass` reads the outside's own bays (glass 2.3 m wide, sill 0.7 m, both sides of a centred door) |
| Fits inside the exterior with real wall thickness | Pass: 8.5 m by 6.5 m inside a 9 m by 7 m notch, 0.25 m walls, ceiling 3.05 m under a 3.8 m notch |
| Every named anchor present and reachable; routes at least 0.9 m | Pass on the bake (`verify.txt`, all twelve reachable). Routes measured from the code are 1.45 m or more everywhere. But the bake leaves out the loose tables, and three anchors sit in or on them (defects 1 and 2) |
| Camera does not pass through walls or furniture | Pass: three of eleven pulled in, none badly (Ken's own chair 0.69 m, which no player stands behind) |
| At least five built-in elements | Pass: ten |
| At least two time layers | Pass: brick, block, tile ceiling |
| Light sources marked and agreed | Pass: fixtures in code, a `breakroom` mood in `daylight.json` |
| No console errors; tests pass | Pass, as reported (973 of 973) |

## What it reads as having been built as

My note, written before I read any docs: *"The staff room of a warehouse or freight depot, a block room built into the front of a big tin shed. Street door between two windows. One side wall is old brick with grey steel double doors with push bars under a black lintel and a yellow sign: the way to the floor. A time clock with two card racks beside them. Across the back a kitchenette, a fridge, a red drinks machine. In the back corner a small office in block and glass with a green sign over a wide doorway, a desk and computer, a dark window behind the chair, a hatch with a shelf in its side wall, and a yellow-and-black column at its corner. Lockers and a brown door on the far wall. Two lunch tables. From the door: the column and the office doorway with the desk in it, the machine and fridge beyond, a table under my feet. Wrong: the office door stands open inside, right behind the hatch glass, and the hatch shelf goes through it; the office window is black; a grey box and a yellow box hang by the lockers; a dark cube sits over the office; the tables' chairs do not line up with where the seat shots are taken from."*

That is the reading's plan almost item for item, so the plan does its job: time clock by the way to the floor, dispatcher glazed in the corner, kitchenette on the back wall. I did not need the reading to tell me what the room is.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes.** Without the tables, desk, lockers, fridge and machine, what is left is: a brick wall with a steel lintel and a pair of doors cut through it; a block room built against that wall; a corner office in block to the waist with wired glass over, a hatch with a shelf, a framed doorway and a sign; a boxed steel column; a counter with a sink and cupboards; a time clock and card racks; a sprinkler main; two windows with deep sills, a radiator, a street door and a toilet door. Nobody would take that for a shop or a house. It says "works staff room with a foreman's office" on fixed elements alone, and the brick against the block says it was built inside something older.

What weakens it with the furniture gone:
- The office door leaf standing through its own hatch shelf is fixed, and it is the one thing no builder would have left (defect 3).
- The kitchen counter stops 0.5 m short of the brick wall and leaves a slot nobody can use (defect 9).
- The office and the room share one ceiling at one height, and the office's back window shows nothing.

## Defects, ranked

Positions are in the room's own measure: x from the brick wall (0) to the locker wall (8.5), z from the back wall (0) to the street wall (6.5).

1. **Both seats at the first table are between two chairs.** `breakroom_table` and `breakroom_table_across` are at the table's centre line (`t1x`), 0.72 m out. The `lunch_table` model has two chairs a side centred 0.33 m either side of that line, with seats 0.22 to 0.66 m out and backs at 0.62 to 0.74 m. A sitter at the anchor is in the 0.15 to 0.25 m gap between two chairs, on the line of their backs. These are the only two seats in the room, and they are where Hana and Luis spend three in the morning. Seen in `1200_breakroom_table_across_seat.jpg` and `1200_breakroom_table_seat.jpg` (the two far chairs sit either side of the camera's centre line; your own side is the same). Fix: move both anchors to one chair each, the same side so they face each other: `t1x + 0.33`, `t1z - 0.45` and `t1x + 0.33`, `t1z + 0.45`. The reading calls them benches; the model has chairs. Correct the reading.
2. **The arrival anchor is on the end of the second table, and that table stands in the street doorway.** `warehouse_inside` is at x 4.25, z 5.0. The second table is centred at x 3.7, z 5.2, turned 9 degrees, and its top is 1.2 m long, so its end is at x 4.25: the anchor is on the table's edge, and a walker 1 m across standing there is half inside it. The bake does not see this because loose furniture is left out of it. The table and its chairs also reach to 0.65 m from the street wall and cover the left half of the 1.4 m doorway, so everyone who comes in sidesteps a table. Seen in `1200_warehouse_inside_ots.jpg` (the table's rusted end is under the camera) and `extra_from_door.jpg` (the table fills the bottom of the first view). The layout was drawn for a table 1.9 m by 1.6 m (the size listed in `PropBuilder`); the model is 1.2 m by 1.45 m. Fix: move the second table and its strip light in front of the other window (to about x 5.7, z 5.2, still at 9 degrees), which clears the door's line, keeps 1.5 m to the office wall and 2.2 m to the toilet door, and leaves `warehouse_inside` where it is; or keep the table and move the anchor to x 5.0. Do not push it toward the first table: their chairs would be 0.4 m apart. For the same reason `breakroom` and `warehouse` (`t1x + 1.5`) stand 0.9 m beyond the first table's end in open floor, not "at the end of the table": bring them to `t1x + 1.1`.
3. **The office door stands open through its own hatch.** The leaf (0.92 m, hinged at `dd0`) is drawn folded back along the inside of the hatch wall from z 1.9 to 2.82. The hatch runs from z 1.1 to 2.55 and its inside shelf stands 0.22 m off the wall. So the leaf covers the last 0.65 m of the 1.45 m hatch glass, and the shelf passes through the leaf. Seen in `1200_breakroom_hatch_stand.jpg` and `_seat.jpg` (the door fills the left half of the hatch, its knob at shelf level), `extra_office.jpg` and `1200_breakroom_dispatch_stand.jpg` (the shelf runs into the leaf). This is the place "where a form is handed in". Fix: end the hatch at `gz - 1.15` instead of `gz - 0.35` (a hatch 0.65 m wide, clear of the leaf, shelf shortened with it) and move `breakroom_hatch` to its new middle; or hang the leaf on the other jamb and stop the shelf at the wall face on the inside.
4. **A 0.92 m leaf in a 1.8 m frame.** The width is the walker's and is not in question. What reads wrong is one ordinary door leaning in a doorway twice its width, with nothing to say how the opening was ever shut, beside a hatch whose only reason is a door that is kept shut. Seen in `1200_breakroom_desk_front_ots.jpg`. Fix, maker's choice, without narrowing the opening: a pair of 0.9 m leaves, both hooked back; or no leaf at all and the hinge cuts left on the jamb, as a door taken off.
5. **The warehouse floor is black at midday.** The office's back window is a dark `glass` picture and the double doors' lights are dark screens. The reading promises "racking, a light a long way down it"; the shots show plain black (`1200_breakroom_desk_front_stand.jpg`, `_seat.jpg`). At 12:00 Tasha is dispatching a working day shift on the other side of that glass, and the black says the depot is shut. The floor is not part of this job, but the picture in the window is. Fix: a lit picture of racking behind the office window and a lit pane in each door light, set back 0.3 m behind the glass so it has depth, dimmer at night.
6. **The brick wall has no outside, and its doors sit on its face.** The reading's main time layer is a 1900 brick wall the block room was built against. From the street the room's front and the shed either side are one run of grey siding (`1200_warehouse_front.jpg`): nothing shows where a brick wall would meet the front. Inside, the door leaves are 5 cm in front of the brick and the frame stands 9 cm proud, so doors "cut through" a wall read as doors fixed to it (`1200_breakroom_clock_ots.jpg`). The front window's frame also butts straight on to the brick at the corner. Fix: with the works builder, show the brick wall's end on the front as a 0.4 m brick pier at the notch's edge; inside, set the leaves 0.12 m behind the brick face with brick reveals.
7. **The left card rack overlaps the double doors' frame.** The rack starts at `tc - 0.65`, which is exactly the door jamb's edge (`fd1`), and the jamb is 8 cm wide, so the rack and its cards lie over the frame, under the lintel's end. Seen in `1200_breakroom_clock_stand.jpg` and `_seat.jpg`. Fix: move the time clock and both racks 0.25 m toward the street (`tc = r.Z1 - 0.9f`).
8. **Three fixed things read as boxes.** The PA horn is a dark cube and the clock a grey square over the office (`1200_breakroom_desk_front_ots.jpg`, `extra_from_door.jpg`): I took them for a junction box and a panel. The vest and coat on the hooks are a yellow box and a grey box (`1200_breakroom_lockers_stand.jpg`). Fix: a flared prism for the horn, a round face with a rim for the clock; the vest and coat can wait for stage 2 but should not be shipped as slabs.
9. **The counter stops 0.5 m short of the brick wall.** `k0 = r.X0 + 0.5f` leaves a dead slot between the counter's end and the wall (`1200_breakroom_counter_ots.jpg`, right of the counter). Fix: run the counter and cupboards to the wall, or put something that belongs in the slot (a bin, a water heater on the wall above).
10. **Four lockers and eighteen card slots for forty people.** One 1.2 m bank on the far wall. Luis's file has a note left on his locker. Fix: a second bank where the coat hooks are (the wall between the office and the toilet door takes exactly two), with the hooks moved to the block beside the street door.
11. **`breakroom_desk_front` is 0.33 m from the desk's edge.** A walker 1 m across cannot stand there without overlapping the loose desk, and may be pushed about by it. Fix: 0.5 m from the edge (`r.Z0 + 2.4f`), which still leaves the doorway behind them.

Credit where it is due:
- Every conversation in the room is face to face: across Ken's desk, across the lunch table, through the hatch. The desk is turned to the room, with the visitor's place in line with the doorway.
- Ken's sight lines are real. From his chair he sees the street door through his doorway and the floor doors through the hatch (`1200_breakroom_dispatch_seat.jpg`, `_stand.jpg`), which is the reason the type of plan exists.
- The time clock, the two racks with empty slots and the hard-hat sign over the floor doors are the best thing here: one wall tells you forty people pass through and where they go.
- Looking in from the street, each window shows what is really behind it (`1200_warehouse_front.jpg`): lockers and the toilet door on one side, the kitchenette and the brick on the other.
- Eight of eleven cameras are clear, and no pull-in matters.

## Compared with gold

No gold example is named in the playbook yet, so none was used.

## Best thing

The brick wall with the time clock, card racks, union board and the double doors under their lintel and sign. Keep it as it is, apart from defects 6 and 7.

## What would lift it to a pass

All four are small, and none changes the plan:
- Put the two seat anchors on chairs (defect 1).
- Clear the street door's line and take the arrival anchor off the table (defect 2).
- Stop the office door and the hatch occupying the same place (defect 3), and make the wide doorway honest (defect 4).
- Put light behind the office window and the door lights (defect 5).

With those done and re-shot, including a local seated at each table anchor and standing at `warehouse_inside`, works in play should reach 4 and the average with it.

## Carry-overs to stage 2 (not scored)

- The cupboard light burns out the wall behind the coffee machine; the room is otherwise evenly bright.
- The microwave is a plain black box; the counter front and cupboards are bare slabs; the safety board and the DISPATCH sign have no lettering.
- Floor, block and ceiling are clean and new; the "one tube out" is hard to see by day.
- No night shots were supplied. This room's hour is three in the morning.

VERDICT: return
