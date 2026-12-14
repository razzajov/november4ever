# Tri-County Freight breakroom: base interior evaluation 6 (stage 1, third judging)

Evaluator: independent, on the tree as handed over (no git in this checkout, so no commit id). Evidence: the 43 shots at 12:00 in `Docs/Interiors/breakroom/` (36 anchor shots, of which the three `1200_warehouse_*` are byte-identical to the three `1200_breakroom_*`, plus `extra_plan.jpg`, `extra_kenway.jpg`, `extra_office.jpg`, `extra_door.jpg`, `extra_hatch.jpg`, `extra_table2.jpg` and `extra_backwindow.jpg`), all looked at before anything else. Then `interiors.txt`, the playbook (stage 1), `EVALUATION.md`, `Docs/Architecture/breakroom/reading.md`, `Breakroom` (lines 1822 to 2003), `Counter`, `FrontGlass`, `WindowSills`, `Radiator`, `AnnexDesk`, `AnnexChair` and `ShopStrip` in `BuildingInteriors.cs`, the prop sizes in `PropBuilder.cs`, the `breakroom*` and `warehouse*` lines of `Docs/Interiors/base/verify.txt`, the place rows in `harlan_mills.json`, `world.json` and `work.json`, and the files for ken, tasha, hana, luis, wes and devon. Last, evaluations 1 to 4. I did not read `breakroom-5.md`.

Limits of this evidence:
- I could not take my own shots (no Unity here). I judged the maker's shots and measured every position from the code.
- Taken as reported by the build machine, not checked by me: Verify PASS with 240 anchors, tests 973 of 973, console clean, the capsule walk to Ken's chair, the rays from Ken's eye to the lockers, the `lunch_table` footprint (1.20 m by 1.45 m with chairs). Where my measure from the code differs from a reported figure I say so (defect 6).
- No local is drawn in any shot (the place is switched off in the data), and there are no night shots.
- `visual-refs/` is not in this checkout, so nothing was compared with pegs. No gold example is named in the playbook.

Not scored, by instruction: which anchor the game picks, the `visible: false` flag, the 1.8 m inside doorway, loose furniture being out of the bake, and the shed's shell and street front.

Positions below are in the room's own measure: x from the brick wall (0) to the locker wall (8.5), z from the back wall (0) to the street wall (6.5). Line numbers are in `Assets/Town/Runtime/BuildingInteriors.cs`.

## Verdicts

| Criterion | Score | Why, in one line |
| --- | --- | --- |
| A real plan | 4 | Read blind, for the fourth time by a fresh evaluator, as the clock-in room of a freight shed with the dispatcher's office glazed into its corner. The reading still names a type, not a building |
| One building | 4 | From the street each window shows what is really behind it, and from inside the van and pallets are where the street shot has them. The floor doors and the toilet door still sit on the wall face with no reveal |
| Built in | 4 | Brick wall with lintel and double doors, block-and-glass office with hatch, shelf and slot, a pair of framed leaves, boxed column, kitchenette, time clock and racks, sprinkler main, sills, radiator. The clock and the PA horn are still plain boxes after four requests |
| Specific (stage 1 level) | 4 | Card racks with empty slots, the hard-hat doors, the union board, the keys, one dispatch desk for two shifts: a union freight depot, not any staff room. Still four lockers for forty people |
| Light (sources only) | 4 | Two front windows, three twin strips (one tube out), the cupboard lamp and the machine's glow are built and seen; the office window shows racking and two far lamps. One strip now touches the sprinkler main |
| Works in play | 4 | The way to Ken's chair is 0.9 m or more at every point, measured from the code and walked by a capsule. Every talk is face to face, eight of eleven cameras are clear. Not higher: the hatch's over-the-shoulder shot is still half fridge, and nobody has been shown seated or walking |
| Serves the game | 4 | Ken sees the street door through his doorway, the floor doors through the hatch and now the lockers through the screen; Hana and Luis face each other on real chairs; a form goes through a real hatch |
| **Average** | **4.00** | |
| **Gate** (4+ on plan, one building, works in play; nothing below 3; average 4+) | **Met** | With nothing to spare |
| **Result** | **PASS** | Narrow. The short list under "Before stage 2" is small and should go in before the room is dressed |

Lived in is not scored (stage 2). Surface finish, wear, lettering, prop textures, small dressing, lighting mood and night shots are carry-overs, listed at the end.

This is a pass on measurement, not on charm. Every fault that failed the earlier judgings is fixed where it was. What holds each score at 4 is a short list of things that have been asked for since the first judging and not done (defects 2, 3, 7, 8), and two small collisions the last fixes caused (defects 4 and 5). None of them stops the room working.

## Gate 1, hard checks (stage 1)

| Check | Result |
| --- | --- |
| `reading.md` exists and names the real plan it follows | Pass, weakly, as at every judging: a type ("the employees' room of a mid-century freight house"), no named building, plan or photo |
| Every window and door matches the exterior | Pass. `FrontGlass` reads the outside's own bays; sill 0.7 m both sides; `1200_warehouse_front.jpg` agrees with the inside shots in both directions |
| Fits inside the exterior with real wall thickness | Pass. 8.5 m by 6.5 m inside a 9 m by 7 m notch |
| Every named anchor present and reachable | Pass as reported (all `breakroom*` and `warehouse*` lines of `verify.txt` say reachable) |
| Walking routes at least 0.9 m | **Pass.** The way to `breakroom_dispatch`, measured from the code: 0.995 m desk front to door wall, 0.94 m to the leaf's face, 1.55 m round the desk's end, 1.04 m past the cabinet, 0.915 m between the desk and the sill. Every other route to an anchor is 1.2 m or more |
| Camera does not pass through walls or furniture | Pass. Three of eleven pulled in (`breakroom_dispatch` 0.83 m, `warehouse_inside` 1.62 m, `breakroom_table` 1.91 m). `breakroom_hatch` is listed clear but its shot is half filled by the fridge (defect 1) |
| At least five built-in elements | Pass (ten listed, all found) |
| At least two time layers | Pass (1900 brick, 1960s block room and office, 1980s ceiling and machines) |
| Light sources marked | Pass |
| No console errors; simulation tests pass | Pass as reported |

## What it reads as having been built as

My note, written from the shots and the top-down view before I read anything: *"A works canteen built in grey block inside the front of a big tin shed: a steel PUSH door between two wide windows, a radiator under one. Tile ceiling, strip lights on rods, a red sprinkler pipe across it. One long side wall is old brown brick with grey steel double doors with push bars under a black lintel and a yellow sign, so that is the way to the shed floor; next to them, toward the street window, a time clock between two card racks, and further back a notice board. Across the back from the brick: a counter with sink, tap, microwave and coffee machine under cupboards with a lamp beneath, a double steel fridge, a red drinks machine. The other back corner is walled off as a small office: a wide doorway facing the street with a green sign over it and two door leaves stood open inside, a block wall to the waist with glass over beside the doorway, a hatch with a shelf in its side wall toward the drinks machine, a desk with a CRT facing the room, a chair behind it, a filing cabinet in the corner, a key board, and a dark steel window behind the chair showing racking and two small far lamps. A black and yellow column at the office corner. On the wall opposite the brick: four lockers, two things on hooks, a brown door hard in the corner. Two tables of four, one near the kitchen and one by the far window. I come in on open floor, the first table ahead to the brick side, the office doorway with the desk in it diagonally ahead past the column, the machine glowing beyond. Whoever sits at that desk watches the street door."*

What I listed as wrong, also before reading:
- the over-the-shoulder shot at the hatch has the fridge door filling its right half, as if the camera were scraping along it;
- a dark cube and a grey square with one stroke over the office front that I could not name; a grey slab and a yellow slab on the hooks;
- the strip light over the far table ends against the red sprinkler pipe;
- the filing cabinet stands over the end of the office window's sill;
- every sign plate is blank, and PUSH is on both faces of the street door;
- the two tables are the same table twice;
- the brown door is jammed between the hooks and the window;
- the floor is clean white tile, evenly bright.

The reading's plan matches my note item for item. Nothing had to be explained to me.

## Furniture-out test

*Take out all the furniture. Is it still a real room?*

**Yes.** With the two tables, the desk and chair, the cabinet, the lockers, the fridge and the machine gone, this is left:
- a brick wall older than the other three, with steel double doors cut through it under an I-beam lintel, a time clock with its two card racks beside them, and a union board;
- a block office partitioned into the back corner: block to the waist and glass over on the street side, a framed doorway with a pair of leaves hooked open, a glazed hatch with a shelf and a paper slot in its side wall, a six-pane steel window on a dark floor of racking, a key board;
- a boxed and striped steel column where the office corner meets the shed's frame;
- a counter with sink, tap and cupboards, run from the brick wall along the back;
- a red sprinkler main with heads under a tile ceiling, strip lights on rods;
- two deep-silled windows, a radiator and a steel door on the street; a toilet door on the end wall.

Nobody would take that for a shop or a house. It says "the room where a works shift clocks in, with the dispatcher glazed into the corner", and brick against block says it was built inside something older. That is a room with a skeleton, not a box.

What is weak with the furniture gone:
- The quarter by the far wall (between the street door, the toilet door and the office front) has only the toilet door and a coat rail fixed in it, as at every judging.
- The floor doors and the toilet door have no depth (defect 3).
- The office shares the room's ceiling at the room's height, and its sprinkler cover stops at its front wall.

## The earlier defects, checked against the new shots and code

| Earlier defect (evaluation / number) | Now | Measured |
| --- | --- | --- |
| The way to Ken's chair 0.75 m (3/1, 4/1; 0.83 m at 1/5) | **Fixed** | Line 1906: `kx = r.X1 - 2.3f` (6.2). Line 1907: desk at z 1.45, so it covers x 5.45 to 6.95, z 1.075 to 1.825. Door wall face at z 2.82: 0.995 m. Leaf face at 2.765: 0.94 m. Desk end to the side wall: 1.55 m (reported 1.51). Desk back corner to the cabinet: 1.04 m. Desk back edge to the sill at 0.16: 0.915 m. The leaf's handle (line 1901) is at x 7.91, a metre past the desk's end, so it is not in the neck. `extra_kenway.jpg` and `extra_plan.jpg` show the way open. The closed end is 0.20 m to the first leaf and 0.05 m to the hatch shelf, on purpose |
| Solid leaf across the glazed screen (3/2, 4/2) | **Fixed** | Lines 1890 to 1901: both leaves are solid to 1.0 m and open framing above. From Ken's chair (6.2, 0.86) the lines to the lockers cross the screen at x 7.20 to 7.71, between the leaf's stiles (7.19 and 7.91). `1200_breakroom_dispatch_stand.jpg` and `extra_office.jpg` show the lockers through the leaf; `extra_door.jpg` and `1200_breakroom_lockers_ots.jpg` show the screen clear from the room. The framing has no glass in it; at stage 1 it reads as a half-glazed door, which is what was asked for |
| Hatch jammed against the machine; long reach (3/3, 4/3) | **Fixed, one part left** | Line 1866: hatch z 1.0 to 1.8, shelf from 0.95 (line 1871). Line 1942: machine at x 3.77 to 4.67, face at z 0.85: 0.43 m off the hatch wall, 0.23 m from the shelf's corner. Line 1927: anchor at (4.35, 1.4), 0.53 m from the shelf's edge. `extra_hatch.jpg` and `1200_breakroom_hatch_stand.jpg` read as a hatch with a machine beside it. The over-the-shoulder shot is not cured: defect 1 |
| Table 2 hard against the window (3/7, 4/4) | **Fixed** | Line 1962: `t2z = r.Z1 - 1.55f` (4.95). See defect 6 for the figure |
| `breakroom_desk_front` and the strip follow the desk (3/1) | **Done** | Lines 1926 and 1979: z 2.35 and z 1.45. The visitor is 0.525 m from the desk's edge with the doorway behind |
| The reading's "time clock beside you" (4/8) | **Fixed** | The reading now says about four metres along from the door |
| Openings with no reveal (1/10, 2/6, 3/5, 4/5) | **Not fixed** | Lines 1839 to 1841 (floor doors at `r.X0 + 0.05f`), 1952 (toilet door at `r.X1 - 0.05f`), 1844 (door lights still dark). Listed in the reading as a known limit. Defect 3 |
| Clock, PA horn, coats read as boxes (1/11, 2/8, 3/4, 4/6) | **Not fixed** | Lines 1980 to 1982, 1949, 1950. `extra_door.jpg` top left. Defect 2 |
| Four lockers and sixteen cards for forty; Ken's standing desk (1/12, 2/10, 3/6, 4/7) | **Not fixed** | Line 1947. Listed in the reading as left to dressing. Defect 7 |
| Toilet door jammed between the coat rail and the window (3/6, 4 small) | **Not fixed** | Line 1951: frame z 5.35 to 6.35; rail ends at 5.35 (line 1948); sill ends at 6.34 |
| Reading names no real building (every judging) | **Not fixed** | Defect 8 |
| Brick wall has no trace outside | Not this job | The works builder's shell |
| Fixed at the second judging and still fixed: seats on chairs, the street door clear, `warehouse_inside` on open floor, `breakroom` out of the passage, the card rack clear of the jamb, the counter run to the brick, the office window showing racking | **Still fixed** | Lines 1964 to 1967, 2002, 1850, 1930, 1914 to 1919 |

## Defects, ranked

None of these fails the room. 1 to 5 are positions or a few lines each.

1. **The over-the-shoulder shot at the hatch is still half fridge.** Left over from 4/3, which asked for this shot to be checked again.
   - `breakroom_hatch` is at (4.35, 1.4) facing the hatch wall (line 1927). The camera sits behind the walker, along z 1.4 or a little to one side, at about x 2.4 to 3.0. The fridge's face (line 1941, x 2.45 to 3.75) is at z 0.85. So the camera rides half a metre or less off the fridge's doors for its whole length.
   - `interiors.txt` says "camera clear", and nothing is crossed. But in `1200_breakroom_hatch_ots.jpg` the right 45 percent of the frame is fridge door at point-blank range. The seat and stand shots are good.
   - The anchor is also square in front of the machine: centre 0.55 m off its face, inside its width. Whoever hands in a form stands where the next person buys a drink. I accept that as the room's friction; it now has air.
   - Fix: move the anchor to `gx - 0.75f`, `r.Z0 + 1.65f` (still inside the hatch's 1.0 to 1.8, clear of the column at 2.76) and turn it to about yaw 100, so the walker comes at the hatch from the open floor and the camera behind is near z 2.0, off the fridge. Shoot it again. If the camera's shoulder is on the other side, mirror the turn; the test is the shot.
2. **The clock and the PA horn over the office are still boxes.** Asked for at all four earlier evaluations (lines 1980 to 1982). `extra_door.jpg` and `1200_breakroom_desk_front_ots.jpg`, top left: I read a junction box and a blank plate, like every evaluator before me. They are items 8 of the reading's own built-in list. Fix: a round rimmed face for the clock (`r.Prism`, 12 sides, laid on the wall, with two hands); a flared prism for the horn. The coat and vest slabs (lines 1949, 1950) may wait for stage 2.
3. **The floor doors and the toilet door still have no reveal.** Asked for at all four earlier evaluations. The floor doors' leaves stand 0.05 m in front of the brick with a 0.09 m frame (lines 1836 to 1841); the toilet door the same (lines 1952 to 1956); the two wired lights are dark screens (line 1844). Doors "cut through" the old wall read as doors fixed to it (`1200_breakroom_clock_ots.jpg`, `1200_breakroom_lockers_ots.jpg`). The reading lists it as a known limit, which is honest but is not a fix. Fix, if the shell's wall thickness allows: set each leaf 0.10 m behind the wall face with a reveal box each side, and a dim lit pane behind each door light, as the office window now has.
4. **The strip light over the second table ends in the sprinkler main. New, from moving that table.** `ShopStrip(r, t2x, t2z, ...)` (line 1978) is 1.26 m long along z, so with `t2z` at 4.95 its channel runs z 4.32 to 5.58 at 0.14 to 0.20 m under the ceiling. The main (lines 1970, 1971) is a 0.04 m pipe centred at z 4.30, 0.14 m under the ceiling: it fills z 4.26 to 4.34. The strip's end is 2 cm inside the pipe, at x 5.91 to 6.09. Before the table moved the strip started at z 4.52. Seen in `extra_table2.jpg` and `1200_breakroom_table_ots.jpg` (the right-hand strip's end on the pipe). Fix: `sz = r.Z0 + 4.1f` on line 1970. The pipe is then 0.18 m clear of this strip and 0.28 m clear of the first table's (which ends at z 3.78), and still clear of the horn (to z 3.12).
5. **The filing cabinet stands through the end of the office window's sill.** From the fix at the second judging, not caught since. The cabinet (line 1922, 0.46 m by 0.62 m in `PropBuilder`, turned 270) covers x 7.84 to 8.46, z 0.07 to 0.53, and is 1.32 m tall. The sill (line 1920) runs to x 8.05, stands out to z 0.16, at 0.90 to 0.95 m. They share 0.21 m by 0.09 m. Seen in `extra_kenway.jpg`, `extra_backwindow.jpg` (bottom left) and `1200_breakroom_desk_front_stand.jpg`: the sill runs into the cabinet's side. Measured from the size table, not the model, so check it on the build machine. Fix: `r.Prop("filing_cabinet", r.X1 - 0.35f, r.Z0 + 0.42f, 270)`. The desk's back corner is then 0.98 m from it.
6. **Table 2 against the sill: the reported 0.79 m does not match the code.** With the table at z 4.95, half its 1.45 m footprint, and a 6 degree turn, the street-side chair backs are at z 5.68 to 5.74. The sill's edge (`WindowSills`, `r.Z1 - 0.16f`) is at 6.34. That is 0.60 to 0.66 m. 0.79 m is the distance to the wall under the sill. Either way a chair can be pulled out, no anchor is there and no route passes behind, so it is not a route failure; `extra_plan.jpg` agrees with my figure. No change needed. Correct the figure where it is quoted.
7. **Four lockers and sixteen cards for forty people; a sitting desk for Ken.** Not fixed since the first judging; the reading leaves both to dressing. A second bank of lockers is base furniture, and the wall where the hooks are (z 4.65 to 5.35, line 1948) takes one, with the hooks moved to the block by the street door. That would also fill the room's empty quarter and unjam the toilet door (line 1951: move it 0.15 m off the window while there). `ken.json` has "a decade at a standing desk"; a standing-height shelf under the back window would make the office his. The lead may rule that these wait; then the reading should say who ruled it.
8. **The reading still names no real building.** Five evaluations have now said so. One named freight house or depot employees' room, or one photograph, that the plan follows. The shed's own reading has named pegs.

Small things, no action needed for a pass:
- `breakroom_desk_front` stands in the office doorway by design. While someone is at the desk, the way round to Ken's chair is the 0.47 m between them and the jamb. Earlier evaluators accepted this and so do I; watch it when two locals are sent into the office at once.
- There is no place to stand at the vending machine other than the hatch anchor. Ken's and Hana's files both use the machine. If the lead wants the machine used while the hatch is in use, it needs its own anchor at about (3.9, 1.5); that is a naming decision for the lead, not this job.
- The office has no sprinkler head and no pipe; the main stops being visible at the office front. A drop through the partition would finish it.
- The two lunch tables are the same model with the same chair colours in the same places (`extra_door.jpg`). Stage 2.

Credit where it is due:
- The last round was fixed as a whole corner, as evaluation 4 asked, and by measure: the desk, the chair, both anchors, the strip, the hatch, the machine and the leaves were all moved together, and the top-down and `extra_kenway.jpg` shots were added to show it.
- The way to Ken's chair is now better than the rule at every point, and the closed end of the desk tucks 5 cm short of the hatch shelf, so a form through the hatch lands at the end of his desk.
- Ken's sight lines, measured from his chair: the street door through his doorway (crossing the office front at x 5.51, inside 5.25 to 7.05); the whole width of the floor doors through the hatch (crossing at z 1.21 to 1.52, inside 1.0 to 1.8, clear of the machine and the fridge); the lockers through the screen and the open leaf. The plan's reason for being is true in the geometry.
- Every route in the main room is generous: 2.1 m between the tables on the line of the street door, 2.1 m in front of the floor doors, 1.8 m between the counter and the first table, 1.26 m between the second table and the office front.
- Every conversation is face to face: across the lunch table on two real chairs 0.9 m apart, across Ken's desk with the CRT off the line between the faces, through the hatch.
- From the street each window shows what is behind it (`1200_warehouse_front.jpg`).

## Anchors, measured

| Anchor | Room x, z | Facing | Nearest thing | Camera |
| --- | --- | --- | --- | --- |
| `warehouse_inside` | 4.25, 5.0 | back wall | second table, 1.1 m | pulled in to 1.62 m by the street door |
| `warehouse`, `breakroom` | 3.6, 4.4 | toward the first table | first table's corner, 0.6 m | clear |
| `breakroom_table` | 3.03, 2.70 | street | on a chair | pulled in to 1.91 m by the fridge |
| `breakroom_table_across` | 3.03, 3.60 | back wall | on a chair | clear |
| `breakroom_counter` | 1.21, 1.5 | counter | counter front, 0.86 m | clear |
| `breakroom_hatch` | 4.35, 1.4 | hatch | shelf 0.53 m, machine face 0.55 m | listed clear; half fridge (defect 1) |
| `breakroom_dispatch` | 6.2, 0.86 | street | on Ken's chair; desk edge 0.215 m ahead | pulled in to 0.83 m |
| `breakroom_desk_front` | 6.2, 2.35 | Ken | desk edge 0.525 m | clear |
| `breakroom_lockers` | 7.1, 3.9 | lockers | lockers' face 0.9 m, second table 0.6 m | clear |
| `breakroom_clock` | 0.95, 5.6 | time clock | radiator 0.7 m | clear |

## Compared with gold

No gold example is named in the playbook yet, so none was used.

## Best thing

Still the brick wall: the double doors under their lintel and hard-hat sign, the time clock between two racks with empty slots, the union board. One wall says the building is older than the room, where the work is, and that people here are counted in and out. The best thing of this round is the office corner: Ken at his desk now has the street door, the floor doors and the lockers, each through a different opening, and a visitor has to stand in his doorway to talk to him.

## Before stage 2

- Defect 1: move and turn the hatch anchor, and shoot its over-the-shoulder view again.
- Defects 4 and 5: one number each (the sprinkler main, the cabinet).
- Defect 2: the clock and the horn. Four evaluations have asked; it is ten lines.
- Defect 3 or a ruling from the lead that the reveals wait for the shell.
- When the lead switches the place on, shoot a local seated at each table anchor and at Ken's chair, and one walking from the street door round the desk to Ken's chair. Nobody has yet seen a body in this room.

## Carried over to stage 2 (not scored)

- Lettering on every sign: DISPATCH, HARD HATS BEYOND THIS POINT, the safety board; PUSH is on both faces of the street door; the lockers' sticker text is gibberish ("BANT BSEER").
- The floor reads as new white tile; block, brick and ceiling are clean and even.
- The cupboard lamp burns out the wall behind the coffee machine; the rest of the room is evenly bright. The dead tube by the windows does not show as dead at noon.
- No night shots. This room's hour is three in the morning.
- Microwave, sink, monitor and keyboard are plain blocks; the coat and the vest are slabs; the counter front and cupboards are bare.
- The two tables need to differ.
- Luis's note on a locker, Tasha's binder, the memo face up on the desk, the dollar the machine ate.

VERDICT: pass (narrow; the "Before stage 2" list first)
