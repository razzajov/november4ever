# Tri-County Freight breakroom: base interior evaluation 5 (stage 1)

Evaluator: independent, third judging. I did not make the work and did not read `breakroom-6.md`.

Evidence: the 36 shots at 12:00 and the 7 extra views in `Docs/Interiors/breakroom/` (three `warehouse_*` shots are the same files as `breakroom_*`), all opened before anything else was read. Then `interiors.txt`, `Docs/Interiors/base/verify.txt`, the playbook (stage 1), `Docs/Architecture/breakroom/reading.md`, `Breakroom`, `AnnexDesk`, `AnnexChair` and `ShopStrip` in `BuildingInteriors.cs`, the prop sizes in `PropBuilder.cs`, the `breakroom` mood in `daylight.json`, the files for ken, tasha, hana, luis, devon and wes, and evaluations 1 to 4. There is no Unity here, so I took no shots of my own. Clearances are measured from the code and checked against the build machine's reported figures.

Positions are in the room's own measure: x from the brick wall (0) to the locker wall (8.5), z from the back wall (0) to the street wall (6.5). Line numbers are in `Assets/Town/Runtime/BuildingInteriors.cs`.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Read blind as the clock-in room of a freight shed with the dispatcher's office glazed into its corner, and the top-down view confirms it. The reading still names a type, not a building, and the toilet door is packed into the corner against the window |
| One building | 4 | From the street each window shows what is really behind it, and from inside the van and the pallets are where the street shot has them. The floor doors and the toilet door still sit on the wall face with no reveal |
| Built in | 4 | Brick wall with lintel and double doors, block-and-glass office with hatch, shelf and slot, a pair of door leaves, boxed column, kitchenette, time clock and racks, sprinkler main, sills, radiator. The clock and the PA horn are still plain boxes |
| Specific (stage 1 level) | 4 | Card racks with empty slots, the hard-hat doors, the union board, the truck keys, one dispatch desk for two shifts: a union freight depot. Still four lockers for forty people |
| Light (sources only) | 4 | Two front windows, three twin strips (one tube out), the cupboard lamp and the machine's glow are all built and seen. The back window shows racking and two far lamps |
| Works in play | 4 | The way to Ken's chair is now 0.94 m at its narrowest and was walked with a capsule. Every talk is face to face and on a real seat. Held from higher by the hatch's over-the-shoulder shot, which is still half fridge, and the 0.83 m camera at Ken's chair |
| Serves the game | 4 | Ken sees the street door through his doorway, the floor doors through the hatch and the lockers through his own door leaf. Hana and Luis face each other on real chairs. A form goes through a real hatch |
| **Average** | **4.00** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met** | With nothing to spare |
| **Result** | **PASS** | Narrow. Defects 1 and 2 are a few numbers each and should go in before stage 2 dresses the office corner |

Lived in is not scored (stage 2). Dressing, wear, lettering and night light are carry-overs, listed at the end.

## Blind read, before any docs

*"A staff room at the front of a freight or warehouse shed. Block walls on three sides and an old brick wall on the fourth, with double steel doors and push bars through the brick to the works. A street door marked PUSH between two big windows, a radiator under one. A kitchenette along the back: counter, sink, cupboards with a light under them, a double fridge, a red drinks machine. In the back corner a small office, block to the waist and glass above, with a wide doorway, two door leaves hooked open, a desk facing the room, a filing cabinet, a board of keys and a window on to dark racking. A pass hatch with a shelf in the office's side wall, next to the drinks machine. A striped steel column at the office corner. Lockers, two coats on hooks and a brown door on the far wall. Two lunch tables with four chairs each. A time clock between two card racks beside the double doors. A sprinkler pipe and strip lights under a tile ceiling.*

*Moving through it: in at the street door on to open floor. Tables left and right. Straight on to the fridge and the machine, left to the double doors and the clock, right past the second table to the lockers and the office door. Into the office and round the far end of the desk to the chair.*

*What looks wrong: the hatch over-the-shoulder shot is half filled by the side of the fridge. The brown door on the far wall is a house door in a block shed, and I could not tell where it goes. The grey cube and the blank panel above the office read as a junction box and a board. The two coats are slabs. The two tables are the same table. The window sill in the office runs into the filing cabinet. The white floor is new."*

That agrees with the reading on every point of the plan. The brown door is the toilet; nothing in the room says so yet (lettering, stage 2).

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes.** With the tables, the desk, the chair, the cabinet, the lockers, the fridge and the machine gone, what is left is:
- the old brick wall with the double doors under a steel lintel and the hard-hat sign;
- the time clock and its two card racks, and the union board;
- the office in the corner: block to the waist, glass above, the doorway with its pair of leaves, the hatch with shelf and paper slot, the window on the floor, the board of keys;
- the boxed and striped column;
- the kitchenette: counter, sink, cupboards, the light under them;
- the sprinkler main and its heads, the strip lights, the radiator and the sills, the toilet door.

That still says "men clock in here and are sent out to a floor by someone behind glass". The weak part is the far quarter in front of the locker wall. Without the lockers it is a blank block wall with a door in its corner.

## Gate 1, hard checks (stage 1)

| Check | Result |
| --- | --- |
| `reading.md` exists and names the real plan or building | Pass, weakly. It names a type ("the employees' room of a mid-century freight house"), no building or photo. Third time said |
| Every window and door matches the exterior | Pass. `FrontGlass` reads the outside's own bays; the street shot and the inside shots agree in both directions |
| Fits inside the exterior with real wall thickness | Pass. 8.5 m by 6.5 m inside a 9 m by 7 m notch |
| Every named anchor present and reachable; routes at least 0.9 m | Pass. All twelve reachable in `verify.txt`. Narrowest route measured from the code is 0.915 m (desk back edge to the sill) and 0.94 m (desk front to the leaf on the screen) |
| Camera does not pass through walls or furniture | Pass by pulling in: `breakroom_dispatch` to 0.83 m, `warehouse_inside` to 1.62 m, `breakroom_table` to 1.91 m |
| At least five built-in elements | Pass (ten) |
| At least two time layers | Pass (brick, block, tile ceiling and machines) |
| Light sources marked | Pass |
| No console errors; tests pass | Pass, as reported (973 of 973, console clean) |

## Earlier defects, checked against the new shots and code

From evaluations 3 and 4 (evaluations 1 and 2 were answered in the round before):

| Earlier defect | Now | Evidence |
| --- | --- | --- |
| Way to Ken's chair 0.75 m (3.1, 4.1) | **Fixed** | Desk at `kx = r.X1 - 2.3f`, `r.Z0 + 1.45f` (lines 1906, 1907). It covers x 5.45 to 6.95, z 1.075 to 1.825. Desk front to the door wall (z 2.82) 0.995 m; to the leaf's face (z 2.765) 0.94 m; desk end to the side wall 1.55 m; desk back corner to the cabinet 1.04 m; desk back edge to the sill 0.915 m. These agree with the build machine's 0.99, 0.94, 1.51, 1.04 and 0.92. `extra_plan.jpg` and `extra_kenway.jpg` show the open end |
| Solid leaf across the glazed screen (3.2, 4.2) | **Fixed** | Both leaves are solid to 1.0 m and open framing above (lines 1890 to 1901). `1200_breakroom_dispatch_ots.jpg`, `_seat.jpg` and `_stand.jpg` show the lockers through the leaf's upper frame |
| Hatch wedged against the machine (3.3, 4.3) | **Fixed**, one part not | Hatch from z 1.0, shelf from 0.95 (lines 1866, 1871); machine at `gx - 0.88f` (line 1942), 0.41 m off the hatch wall. `extra_hatch.jpg` shows clear air. Anchor now 0.53 m from the shelf (line 1927). The over-the-shoulder shot is **not fixed**: see defect 1 |
| Table 2 hard against the window (3.7, 4.4) | **Fixed** | `t2z = r.Z1 - 1.55f` (line 1962); 0.79 m behind the chairs, about 1.1 m to the column |
| Reading's loose line on the time clock (4.8) | **Fixed** | "about four metres along from the door" |
| Openings with no reveal; dark door lights (3.5, 4.5) | **Not fixed** | Lines 1836 to 1846 and 1952 to 1955 unchanged. Now listed in the reading as a known limit |
| Clock and PA horn are boxes (3.4, 4.6) | **Not fixed** | Lines 1980 to 1982 unchanged. Fourth time said |
| Four lockers for forty; sitting desk for Ken (3.6, 4.7) | **Not fixed** | Left to dressing in the reading |
| Reading names no real building (3.8, 4.8) | **Not fixed** | |
| Coat rail touches the toilet door's frame; the frame meets the sill's end (3.6, 4 small) | **Not fixed** | Hooks end at z 5.35 (line 1948), frame starts at 5.35 (line 1953) |

## Defects, ranked

1. **The hatch's over-the-shoulder shot is still half fridge.** Not fixed from evaluation 4. `breakroom_hatch` is at x 4.35, z 1.4, facing the hatch (line 1927). The fridge's front is at z 0.85 from x 2.45 to 3.75 (line 1941), so the camera behind the anchor looks along the fridge's face, 0.5 m off it. `interiors.txt` says "camera clear", but the right 44 percent of `1200_breakroom_hatch_ots.jpg` is the fridge's side. The seat and stand shots are good. Fix: move the anchor toward the street within the hatch, to `(hz0 + hz1) * 0.5f + 0.25f` (z 1.65; the hatch runs 1.0 to 1.8), and shoot it again. If the fridge still shows, turn the anchor a few degrees so the camera swings away from the back wall.
2. **The office window's sill runs into the filing cabinet.** Small, and caused by the cabinet's move to the back corner. The sill ends at x 8.05 and stands out to z 0.16 at 0.9 m high (line 1920). The cabinet (0.46 m by 0.62 m by 1.32 m, line 1922, at x 8.15, z 0.3, turned 270) covers x 7.84 to 8.46, z 0.07 to 0.53. So 0.2 m of sill is inside the cabinet, and the window's frame end is behind it. Seen in `extra_backwindow.jpg` (far left) and `1200_breakroom_desk_front_stand.jpg`. Fix: `r.Prop("filing_cabinet", r.X1 - 0.35f, r.Z0 + 0.47f, 270)`. That clears the sill and leaves about 0.97 m from the desk's back corner. Measure that corner again after the move.
3. **The clock and the PA horn are still boxes** (lines 1980 to 1982). Blind, I again read a junction box and a blank panel (`extra_door.jpg`, `1200_breakroom_desk_front_ots.jpg`, top left). Fix: a round rimmed face for the clock (`r.Prism`, 12 sides, laid on the wall) and a flared prism for the horn.
4. **The doors in the brick wall and the toilet door have no reveal** (lines 1836 to 1841, 1952 to 1955), and the door lights are dark screens (line 1844). Doors "cut through" a wall read as doors fixed to it (`1200_breakroom_clock_ots.jpg`, `1200_breakroom_lockers_ots.jpg`). Fix: where the wall allows, a 0.10 m reveal box each side with the leaf at the back of it; a dim lit pane behind each door light.
5. **The far wall is packed into its corner.** The hooks end where the toilet door's frame starts (z 5.35), and the frame's other side (6.35) meets the window sill's end. The toilet door is the brown panelled house door (`door_flat`, line 1952), which is out of place in a 1960s block works room (`1200_breakroom_lockers_ots.jpg`). Four lockers stand for forty people (line 1947). Fix: move the toilet door 0.15 m off the window (`wc = r.Z1 - 0.8f`) and shorten the hook rail to suit; a flush or steel leaf for the toilet. A second bank of lockers can wait for stage 2 if the lead agrees.
6. **`breakroom_dispatch` has 0.83 m of camera.** Unchanged, and accepted by evaluations 3 and 4. The chair is 0.86 m from the back wall (line 1925). The shots from it read well, so no change is asked for. It should be looked at again when a body sits there.
7. **Whoever stands at `breakroom_desk_front` shuts the office.** The anchor (x 6.2, z 2.35, line 1926) is in the 0.99 m strip between the desk and the door wall and in line with the doorway. A person there leaves about 0.45 m between themselves and the jamb at x 7.05, which is the way to Ken's chair. Accepted before and accepted now, because a small office works this way. Watch it when two locals are sent to the office at once.
8. **The reading names no real building, plan or photograph.** Said at every judging. One named freight house or depot employees' room settles it.

New defects caused by this round's fixes: only defect 2, and it is small. The desk now stands 0.05 m from the hatch's inside shelf (shelf edge at x 5.40, desk end at 5.45), with the shelf 0.22 m above the desk top. From the hatch it reads as a dispatcher's desk pushed up under his hatch (`1200_breakroom_hatch_stand.jpg`), which is right. The office corner was checked as a whole from `extra_plan.jpg`, as evaluation 4 asked: leaf, hatch, shelf, desk, chair, cabinet and sill no longer share any space except the sill and the cabinet.

Credit where it is due:
- Defect 1 of the last round was fixed by moving the desk 0.2 m back and 0.1 m along. The plan, the doorway and the camera at Ken's chair were left alone.
- Leaving the glass out of the leaves is the cheapest honest answer to the covered screen. Ken's view of the lockers is back, and the leaves still read as half-glazed works doors.
- Every conversation is face to face: across the lunch table on two real chairs, across Ken's desk with the monitor off the line between the faces (monitor at x 6.45 to 6.85, faces at x 6.2), and through the hatch.
- The kitchenette wall now reads as one run: counter, fridge, machine, then 0.41 m of air and the hatch.
- The back window (`extra_backwindow.jpg`) is the best small thing in the office.
- From the street (`1200_warehouse_front.jpg`) the lockers and the toilet door show through one window, and the kitchenette, the brick and the floor doors through the other.

## Anchors, measured

| Anchor | Room x, z | Nearest thing | Camera |
| --- | --- | --- | --- |
| `warehouse_inside` | 4.25, 5.0 | second table, about 1.1 m | pulled in to 1.62 m by the street door |
| `warehouse`, `breakroom` | 3.6, 4.4 | first table's corner, 0.6 m | clear |
| `breakroom_table` | 3.03, 2.70 | on a chair | pulled in to 1.91 m by the fridge |
| `breakroom_table_across` | 3.03, 3.60 | on a chair | clear |
| `breakroom_counter` | 1.21, 1.5 | counter front, 0.9 m | clear |
| `breakroom_hatch` | 4.35, 1.4 | shelf 0.53 m, machine face 0.55 m | "clear", but see defect 1 |
| `breakroom_dispatch` | 6.2, 0.86 | on Ken's chair | pulled in to 0.83 m |
| `breakroom_desk_front` | 6.2, 2.35 | desk edge 0.525 m, door wall 0.47 m | clear |
| `breakroom_lockers` | 7.1, 3.9 | lockers' face 0.9 m, second table 0.5 m | clear |
| `breakroom_clock` | 0.95, 5.6 | clock face 0.75 m | clear |

## Compared with gold

No gold example is named in the playbook yet, so none was used.

## Best thing

Still the brick wall: the double doors under their lintel and sign, the time clock between two card racks with empty slots, the union board. One wall says the building is older than the room, where the work is, and that people here are counted in and out. The best fix of this round is the office corner: a desk you can walk round, under a hatch you can reach from the chair, behind a door you can see through.

## Before stage 2

- Defects 1 and 2: three numbers, then re-shoot `breakroom_hatch` and the office.
- Defect 3 has been asked for four times and is ten lines.
- When the lead switches the place on, shoot a local seated at each table anchor and at Ken's chair, and one walking from the street door to Ken's chair. A capsule has walked it; nobody has yet seen a body in this room.

## Carried over to stage 2 (not scored)

- Lettering: DISPATCH, HARD HATS BEYOND THIS POINT, the safety board, the toilet door. The lockers' sticker text is gibberish ("BANT BSEER").
- The floor reads as new white tile. Block, brick and ceiling are clean and even.
- The microwave, the monitor and the keyboard are plain blocks. The coat and the vest are slabs. The office chair is a blue slab from the front.
- The two lunch tables are the same model with the same chair colours in the same places.
- The cupboard lamp burns out the wall behind the coffee machine. The dead tube does not show as dead by day.
- No night shots. This room's hour is three in the morning.
- Ken's standing desk, more lockers and cards, Luis's note on a locker, Tasha's binder, the memo face up on the desk, the dollar the machine ate.

VERDICT: pass (narrow)
