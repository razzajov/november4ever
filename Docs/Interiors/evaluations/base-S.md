# Base interiors, stage 1: evaluation S

JOB: interior stage 1 / laundromat (Wash-O-Mat) and hardware (Kessler's Hardware)
Evaluator: S, fresh thread, judging only from files (playbook on `claude/project-thread-83kkdm`, the two readings, `Docs/Interiors/base/*`, and `BuildingInteriors.cs`, `BuildingBuilder.cs`, `TownWild.cs` on `claude/project-thread-geg8x1`). I wrote the scores below before I opened earlier evaluators' notes.

EVIDENCE: every 1200_ shot of both places (17 hardware, 20 laundromat). For checks I also looked at 2000_ laundromat inside_ots, chairs_ots, behind_b, front and back_outside, and 2000_ hardware ots and inside_ots. I read `interiors.txt` and `verify.txt` (RESULT: PASS; all 13 laundromat and hardware anchors reachable; both back doors ok). The simulation test run is reported as 427 of 427 passed. I took that from the brief; I did not run it.

Note on back doors: both back_outside shots show the back door shut, while back_inside shows it open. That is not a disagreement between inside and outside. `InteriorShots.cs` (line 200) poses the door shut for the behind_ and back_outside shots, then restores `Propped`.

---

## Wash-O-Mat

### Take out all the furniture. Is it still a real room?

Yes. With the washers, chairs, carts and vending machine gone, you still have a 1920s brick shop that was converted into a laundromat. The front wall is brick inside, with two deep-revealed shop windows and a cold column radiator under the east one. A 1970s tile grid hangs about half a metre below the old plaster, with troffers in it, one tile missing and two stained. Across the back is a stud bulkhead with eight dryer openings, a plywood blank and a doorway whose hinges are still on the jamb. The washer island's concrete curb and pipe chase are still on the floor. A boxed stair hall takes one side. Behind the bulkhead is a bare-brick, bare-board service corridor with the header duct, a water heater and flue, a mop sink and a fuse board. A builder would recognise this plan. Where it falls short: the dryer wall is short (only four stacks, with as much blank stud as dryer), and the island is a stub of three machines a side. The conversion looks less intensive than real ones, which pack the bulkhead edge to edge.

### Rubric

| Dimension | Score | Why |
| --- | --- | --- |
| A real plan | 4 | The taxpayer-block plan is real: dryer bulkhead with a service corridor behind, island on a curb with a chase, dropped ceiling, separate street door to the stair. You can tell what it was built as and what it became (inside_ots, ots, behind_a/b). It is not a 5 because the bulkhead holds only 4 dryer stacks over about 4 m of an 8.9 m wall. East of the doorway it is plywood and stud (table_ots, inside_stand), so the room's main fitting reads half-built. Also, the stair in the hall climbs straight into the solid floor slab (see defects). |
| One building | 4 | The front windows come from the same bays as the facade (`_windowBays`, sill 0.7 on both sides). The back window and the four dryer vents come from shared functions (`BackGlass`, `DryerVents`), and back_outside agrees: window on one side of the door, four hoods on the other. The walls are 0.25 m thick (`xi0 = -hw + Wall`). From inside you see the WASH neon and the Annex across the street through the glass (chairs_ots). It loses a point for small fakes. The neon reads the right way round from inside (`PanelBack` draws a second copy facing in). Every door opening is 1.4 m (`DoorWidth`), including the flat's street door, which looks oversized for a stair door on the front. |
| Built in | 5 | The room has a skeleton: bulkhead with frames and hinges, curb and chase, tile grid with troffers and a missing tile over dark joists, conduit across the tiles, header duct and risers, water heater with flue and pipes, mop sink with tap pipe, radiator, sills and reveals, skirting, change machine, fuse board, under-stair cupboard. That is well over the 5 to 10 the ranges call for, and they are in the right places. |
| Specific | 3 | It is a type of business, the small-town coin laundry. Nothing in the base says Deb, Riley or Tyler yet (fair for stage 1, but the rubric still asks). The payphone and the bench facing the street are generic fittings. |
| Light | 3 | Varied but flat. Six troffers with two dead, and a single bulb in the corridor. The 8 pm shots of the public floor are almost identical to noon (2000 vs 1200 inside_ots, chairs_ots): an even white wash with no pool and no dark corner. The corridor window gives no daylight at noon; it reads as a dark slab (1200 behind_b). |
| Works in play | 4 | All five anchors are reachable, and the camera is clear at four of them; at the door it pulls in to 1.44 m on the open leaf. Aisles are 1.3 m or more. The door view runs straight down the aisle to the bulkhead doorway and the propped back door (inside_stand), which is the right first view. Points lost: the `laundromat_machines` stand and seat views are three washer tops and a blank green wall (machines_stand, machines_seat), and a laundry cart stands across the main aisle, filling the lower right of the door view (inside_stand, inside_seat). |
| Serves the game | 3 | It sets a mood, waiting with your back to the street, and gives the named activities their places (Deb on the folding counter, the chairs). Nothing in the base tells you something about a local you could act on. |

Average: (4 + 4 + 5 + 3 + 3 + 4 + 3) / 7 = 26 / 7 = **3.71**

### Hard checks (stage 1)

| Check | Result | Evidence |
| --- | --- | --- |
| `reading.md` exists and names the real plan | Pass | Names the two-storey taxpayer block and the standard self-service conversion. |
| Every window and door matches the exterior in position, size and sill | Pass | Front glass from the shared `_windowBays`, sill 0.7 on both sides. Back window `BackGlass` 1.0 to 2.2 m, drawn by both `BackWindows` and TownWild. Vents from `DryerVents`, used inside and out. Front and back_outside shots agree with the inside views. |
| Fits inside the exterior with real wall thickness | Pass | Room bounds inset by `Wall = 0.25` (BuildingBuilder.cs line 507). |
| Every named anchor present and reachable; routes at least 0.9 m | Pass | verify.txt lists `laundromat`, `_inside`, `_machines`, `_table`, `_chairs` and the door anchors as reachable. Aisles are 1.3 m or more per the reading and code. |
| Camera does not pass through walls or furniture on a walk to every anchor | Pass | interiors.txt: four clear, one pulled in by the door leaf. |
| At least five built-in elements | Pass | 14 or more (see Built in). |
| At least two time layers | Pass | Three: 1920s shell, plaster, boards and radiator; 1970s bulkhead, island, tiles and lino; later dryer blank, missing tile, stains, conduit and worn lino. All are visible in the shots. |
| Light sources marked and agreed with the lighting work | Pass (marking) / cannot tell (agreement) | Marked in reading.md and emitted as `LocalLight` fixtures (`Troffer`, `r.Light("pendant")`, `BackWindows`). Nothing in the files records that the lighting work agreed to them. |
| No console errors; simulation tests pass | Pass, on the evidence given | verify.txt RESULT: PASS. The 427 of 427 sim tests are reported, not run by me. No console log was supplied. |

### Verdict: **RETURN**

The three required dimensions pass (4, 4, 4) and nothing is below 3, but the average is 3.71, under 4.

---

## Kessler's Hardware

### Take out all the furniture. Is it still a real room?

It is still a room, and you could tell it was a shop, but it would not tell you it was a 1920s hardware store. Here is what is left without the furniture: plaster ceiling with a thin cornice, floorboards, the display platforms behind the windows, the stove with its tin mat and flue, the counter, a shelf wall with its rail and ladder, a 1970s panelled partition with double doors, and a boxed stair hall. All of that is real. The proportions are wrong for the type the reading claims, though. The reading claims "one long room ... a long counter down one side". The sales floor is 11.75 m across the front and only 7.4 m deep. The counter runs front to back for about 3.3 m (`cz0 = zk + 1.6` to `cz1 = Z1 - 2.5`) and sits short and boxy at one end of a wide, shallow room. The "wall of drawers and shelves" is a photo panel of modern blister-packed stock to 3 m, with a band of bare concrete above it. Without the stock picture there is no drawer wall at all, only a dark box. Empty, it reads as a plausible shop, not a remembered type.

### Rubric

| Dimension | Score | Why |
| --- | --- | --- |
| A real plan | 3 | A plausible room. It has the right elements (counter with goods behind, ladder, stove, stockroom behind a partition, platforms in the windows, stair to the flats), but not the plan they belong to. The room is wide and shallow, and the counter is a 3.3 m stub (hardware_stand and ots look across it to the door from about 2 m away). Instead of gondolas down the middle there is one double gondola, and half the floor is empty between it and the partition (inside_stand, inside_ots). The stockroom is a 13.5 m by 3.9 m strip holding one rack, a desk and a filing cabinet (back_ots, behind_b). |
| One building | 4 | The front windows share the facade's bays, and the platforms sit under the 0.7 m sill (counter_ots). The back window is `BackGlass` (1.4 to 2.4 m, past the lumber rack) on both sides. The upstairs street door leads to the stair hall. Walls are 0.25 m. Points lost: the back wall is grey brick outside (back_outside) but lined inside with oversized concrete block (`block_inside` tiled at 2.5 m; back_stand, back_ots). The back window is an opaque blue-black slab at noon (back_stand, back_seat), so looking out does not feel like the same building's yard. The OPEN neon reads the right way round from inside (counter_ots). |
| Built in | 4 | Plenty is built: counter with brass rule, key machine, shelf wall, ladder rail and ladder, platforms, stove with mat and flue, panelled partition with double doors and the cornice run over it, cornice, pendants on rods, strips on chains, boxed stair with cupboard and fuse board, racking. But several read as placeholders in play. The key machine is a plain black cube on the counter (hardware_stand, ots, counter_stand). The "small drawers" are a picture. The cornice is a 14 cm strip. |
| Specific | 3 | It is a type of business. The split between Jonah's counter and Arnie's desk behind the partition is a good plan-level idea, but the desk corner itself is a generic office set (back_ots). The tool chest for Walt's tools is a red mechanic's roll-cab, not a shelf of used tools (counter_ots). |
| Light | 3 | At noon the front windows give daylight to the counter end. There is a dead pendant and a dead strip, and a single strip in the stockroom. Varied, but with no mood, and the back window lets in no day. At 8 pm the shop is closed and dark by design, yet the strip tubes and pendant shades still glow white in the dark room (2000 hardware_ots, inside_ots). The emissive "light" material ignores the place being shut. |
| Works in play | 4 | Anchors are reachable (verify.txt), aisles are 1.3 m or more, and the cameras are clear or pulled in. Points lost: Jonah's over-the-shoulder camera is pulled in to 0.97 m by the building (interiors.txt), so behind the counter is tight for the main conversation spot. The first view from the door (inside_stand, inside_seat, inside_ots) is a blank panelled wall and empty boards, with the counter off the right edge. The playbook requires the first view to show the most important thing. In counter_seat the roll-cab fills a third of the frame. |
| Serves the game | 3 | It sets a mood, and the partition between father and son is the right idea for the story. But nothing in the base yet lets the player notice and act on it. Arnie's corner is a desk and a CRT in an empty strip. |

Average: (3 + 4 + 4 + 3 + 3 + 4 + 3) / 7 = 24 / 7 = **3.43**

### Hard checks (stage 1)

| Check | Result | Evidence |
| --- | --- | --- |
| `reading.md` exists and names the real plan | Pass | Names the 1910s to 1930s independent hardware store. As argued above, the build does not follow its proportions. |
| Every window and door matches the exterior in position, size and sill | Pass | Front glass from `_windowBays`, sill 0.7. Back window from `BackGlass` (clamped past the lumber rack, 1.4 to 2.4 m), drawn both sides. Upstairs street door into the stair hall via `StairHall`. The back window is off frame in back_outside, so this rests on the code. |
| Fits inside the exterior with real wall thickness | Pass | Same 0.25 m inset. |
| Every named anchor present and reachable; routes at least 0.9 m | Pass | verify.txt: `hardware`, `_counter`, `_back`, `_inside`, door anchors all reachable. Staff back door ok. |
| Camera does not pass through walls or furniture | Pass | interiors.txt: none pass through. `hardware` is pulled in to 0.97 m (tight, but not through). |
| At least five built-in elements | Pass | 10 or more. |
| At least two time layers | Pass, narrowly | 1920s (plaster, cornice, boards, counter, stove, pendants) and 1970s (partition, strips on chains). The third layer, "since", is only dead lamps plus the tinting machine, which the reading also lists under the 1970s. |
| Light sources marked and agreed with the lighting work | Pass (marking) / cannot tell (agreement) | Marked in reading.md and emitted as `LocalLight` fixtures. Nothing records the lighting work's agreement. Lamps glow when closed (see Light). |
| No console errors; simulation tests pass | Pass, on the evidence given | Same as above. |

### Verdict: **RETURN**

A real plan is 3, below the 4 stage 1 requires, and the average is 3.43.

---

## The stair halls (no shot faces them; judged from `StairHall`)

Both halls are boxed in correctly behind their own street doors, with a cupboard and a fuse board opening off the back. In both, though, the flight climbs into a solid ceiling. `StairHall` lays `ceil(r.Ceil / Rise)` steps (Rise 0.18, Run 0.28). With `Ceil` = 3.36 that is 19 steps, and the top tread is at 3.42 m. The `Shell` ceiling slab runs unbroken over the whole footprint from 3.36 to 3.56 m. There is no stairwell opening and no landing, so the top tread sits inside the slab. Nobody walks it yet, but it is "a plan no builder would have built", and it will show the first time a camera or the upstairs work goes in. Both halls also have no light fitting, and the street door opening is the shared 1.4 m.

---

## Defects that cost points, most important first

1. **Hardware: the plan does not follow the type it names.** In `Hardware()`, make the counter long: start it about 1.2 m from the partition (`cz0 = zk + 1.2`) and run it to about 1.5 m from the front (`cz1 = Z1 - 1.5`). Either keep a 1.2 m staff gap at one end only and reach the back of the counter through the stockroom doors, or lift a flap in the counter (a hinged section near its front end) so the NavMesh joins through it. Put a second gondola run down the middle of the empty floor between the first run and the stove line. If the frontage really is 13.5 m, say in reading.md that this is a double-width store and plan for it. Two counters or a counter-plus-gondola layout are fine, but leave no empty half.
2. **Hardware: the drawer wall is a photo of modern shelving.** Replace the `shelf_hardware` panel behind the counter with built boxes: a lower bank of small wooden drawers (a grid of `wood` boxes with `metal` pulls, 0.15 to 1.2 m), open pigeonhole shelves above to about 3.0 m, and the ladder rail at the top. Remove the bare concrete band above the shelving, which shows on counter_stand and counter_ots. This is base, not dressing; it is the room's main built-in.
3. **Hardware: the door view misses the counter.** With the longer counter from defect 1, check that the counter is in frame at `hardware_inside` (stand and OTS). If it still is not, put the stove and armchair to the left of the walk and open the right side, so the eye goes door, then counter, then Jonah.
4. **Both: back windows read as blank slabs by day.** Inside, `BackWindows` uses `glass`. At noon it renders as an opaque blue-black panel (hardware back_stand and back_seat, laundromat 1200 behind_b). Use a glass that shows the yard or the sky, or put a bright exterior quad behind it, so the window gives the daylight the reading claims.
5. **Laundromat: the dryer wall is half-built.** In `Laundromat()`, the loop places dryers only from `X0 + 0.9 + dw/2` and keeps them 0.7 + dw/2 clear of the doorway. The east half (the doorway to the stair wall) gets only the plywood blank and the vending machine. Fill both sides of the doorway with stacked dryers, keeping one blank. If the vending machine must stay, move it to the front by the payphone. Extend the header duct and the vents to match: either more than four vents, or say why only four.
6. **Both: the stair climbs into a solid ceiling.** In `StairHall`, cut the `Shell` ceiling slab over the top 2.5 m of the flight (a stairwell opening), or stop the flight one riser short and add a landing. Hang one bare-bulb fitting in each hall.
7. **Laundromat: the night light is the same as the day light.** The 2000 inside_ots and chairs_ots match noon. Leave the front troffers lit and dim or kill one at the back, so the waiting chairs sit in a pool and the bulkhead end goes darker. Let the street side go dark blue through the glass.
8. **Hardware: fittings glow when the shop is shut.** The "light" material on strips and pendant shades stays emissive at 8 pm in a dark, closed room (2000 hardware_ots and inside_ots). Switch closed fittings to an unlit material when the place is closed.
9. **Hardware: block lining inside a brick back wall.** `BackLining(r, "block_inside", 2.5f, ...)` gives oversized blocks inside a grey brick wall (back_outside). Use painted brick at brick scale, or plaster, to match the 1920s shell.
10. **Hardware: the key machine is a black cube.** The `metal_dark` box at `cx0 + 0.15 ... 1.32` reads as a placeholder (hardware_stand, ots). Give it a shape (base, clamp, wheel) or make it a named prop.
11. **Laundromat: the machines anchor views a blank wall.** `laundromat_machines` faces the washer wall from 1.15 m. At standing and seated height the view is washer tops and paint (machines_stand, machines_seat). Turn the anchor to look along the row toward the front window, or put the clock and price poster on that stretch of wall.
12. **Both: oversized doors.** `DoorWidth` = 1.4 m for every opening, including the flats' street doors and the single-leaf back doors, against the playbook's 0.75 to 0.9 m. Draw the shop doors as a pair of 0.7 m leaves, narrow the flats' street doors to 0.9 m (nobody walks them yet), and make the back doors pairs or reduce the agent radius.
13. **Both: neon reads the right way round from inside.** `PanelBack(neon, ...)` in BuildingBuilder.cs line 345 draws a second, unmirrored copy facing in. From inside it should read backwards: flip its u.
14. **Laundromat: the duct risers read as rafters.** In behind_a the `Beam` risers from each dryer to the header duct look like sloping roof timbers. Make them vertical runs up from the dryer tops, then a short elbow into the header.

## Best thing

The Wash-O-Mat's service corridor: bare brick and boards behind the dryer bulkhead, with the lint-furred dryer backs, the header duct, the water heater, the mop sink and the fuse board, and its window and vents sharing code with the outside. It is the clearest case in either building of a room whose skeleton tells you what it was converted from and how. Copy this method of one function feeding both the inside and the outside (`BackGlass`, `DryerVents`).

## Verdict

- **Wash-O-Mat: RETURN.** Plan 4, one building 4, works in play 4, nothing below 3, but the average is 3.71. Defects 4, 5, 6, 7 and 11 should lift it.
- **Kessler's Hardware: RETURN.** A real plan is 3, below the required 4, and the average is 3.43. Defects 1, 2 and 3 come first.

---

## Afterwards: earlier evaluators' defects (checked after scoring)

I wrote all the scores above before opening base-Q.md and base-R.md. This section only records whether the defects they named are fixed.

- **Fixed:** the stair halls are now built behind both upstairs doors (`StairHall` is called whenever `Doors.Count > 1`, with `Flip`). The back-door openings now show the alley (`Shell` cuts the back wall round the door). Kessler's stockroom racking is built (min/max of door and window). The laundromat chairs anchor now faces out to the street.
- **Not fixed:** Jonah's camera is still pulled in to 0.97 m (my Works in play). Kessler's door view still misses the counter (my defect 3). The laundromat's light is still the same at noon and 8 pm (my defect 7). The back windows are still dark slabs at noon (my defect 4). Kessler's fittings still glow when the shop is closed (my defect 8). `1200_hardware_front` is still blocked by the van.
- **One I missed, confirmed in code:** `WindowSills(r)` is called only in `Laundromat()`, not in `Hardware()`. Kessler's front windows have no inside sill or reveal; the 0.5 m platforms stop 0.2 m short of the 0.7 m sill with nothing between. Add a 15th defect: call `WindowSills(r)` in `Hardware()` before the platforms. This does not change my scores or verdicts.
