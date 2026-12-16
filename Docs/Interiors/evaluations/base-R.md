# Evaluation: base interiors (stage 1), Wash-O-Mat and Kessler's Hardware

JOB: interior, stage 1 / laundromat and hardware
EVALUATOR: R (independent, fresh thread, judged from files only)
EVIDENCE: every 1200_ shot of both places in `Docs/Interiors/base/` (inside, each anchor stand/seat/ots, back_inside, behind_a/b, back_outside, front); 2000_ shots `laundromat_front`, `laundromat_inside_stand`, `laundromat_table_ots`, `hardware_front`, `hardware_inside_stand`; `interiors.txt`, `verify.txt` (RESULT: PASS); the two `reading.md` files. Geometry checked in `BuildingInteriors.cs` (`Laundromat`, `Hardware`, `StairHall`, `Shell`, `BackLining`, `BackGlass`), `BuildingBuilder.cs` (room frame, `UpstairsStrip`), `TownWild.cs` (back dressing) and `Docs/Town/harlan_mills.json` (door offsets).
Rule: playbook `interior.md`, part 8 (stage 1 hard checks) and part 9 (rubric; stage 1 needs 4+ on a real plan, one building, works in play; average 4+; nothing below 3).

VERDICT: **RETURN, both places.** Neither meets the stage 1 pass rule. Both fail "one building" (2) and "a real plan" (3), for the same root cause in both: the stair to the flat upstairs was never built.

---

## The cause both places share (read this first)

Both readings describe a boxed stair hall behind the second street door: Riley's at the Wash-O-Mat, Chloe's at Kessler's. **Neither stair hall exists in the build.**

- `Laundromat()` builds the hall only `if (p.Doors[1] > r.MidX)`. `Hardware()` builds it only `if (p.Doors[1] < r.MidX)`. With the town data (laundromat offset +4.2, hardware offset -6.0) and the building's 180-degree turn onto Mill Street, the second door is at building x = -4.2 (laundromat) and +6.0 (hardware). That is the opposite side to the one each test checks, so both tests are false.
- The anchors prove it. `laundromat_chairs` is at world x -18.5. That puts `laundX1` at the full inside wall (5.75), so no hall was cut. `hardware` (Jonah) is at 36.6. That puts `X1` at the full 6.75, and `shopX0` stays at `X0`.
- The shots show the result:
  - `1200_laundromat_ots`: Riley's street door is a dark leaf in the inside face of the front brick wall, about 1.5 m from the payphone wall. It opens straight onto the laundromat floor.
  - `1200_hardware_counter_stand` and `1200_hardware_counter_ots`: Chloe's street door is a door-sized **pure black hole** in the front wall, just past the end of the counter. It is in Jonah's staff space, 0.6 m from his anchor.
- The readings' x coordinates also disagree with the build. The laundromat reading gives the shop door as -1.5 and Riley's door as 4.2; the build has +1.5 and -4.2. The hardware reading gives Chloe's door as -6.0; the build has +6.0. Room sizes in both readings take off a stair hall that is not there. The Wash-O-Mat is really about 11.5 m wide, not 8.9 m. Kessler's is 13.5 m, not 11.75 m.

A flag flip will not fix this. At Kessler's, Chloe's door is at the same end as the counter, the drawer wall and the ladder. A 1.7 m stair hall there collides with all three. Either the counter run moves to the other end, or the stair does. At the Wash-O-Mat, the door is at the end with the washer wall and the payphone. A 2.4 m hall there takes the washer wall, so those have to move to the chairs side, or the hall has to be narrower.

## The second shared fault: the back doors open onto a painted wall

`Shell()` draws the back wall as one quad across the full width at `Z0 + 0.01`, with no hole. `BackLining()` then draws brick or block 1 mm in front of it, cut round the door. So from inside, the back-door opening shows the plain Shell wall, not the alley:

- `1200_laundromat_back_inside`: a flat green panel fills the doorway. `1200_laundromat_inside_stand`, looking straight down the aisle through the bulkhead doorway to the back door the reading calls "propped open": the same green rectangle, no daylight.
- `1200_hardware_back_inside`: the door leaf stands open, and the opening behind it is a flat beige panel.

Navigation passes through, so a player walks through a wall. This is a fake opening, which the playbook names as a known mistake.

---

## Wash-O-Mat

**Story line (from reading):** a 1920s brick shop with rooms over it, made into a laundromat in the seventies.

**Take out all the furniture. Is it still a real room?** Mostly yes for the public floor. Take away the machines and the chairs and you still have a seventies laundromat conversion inside an older shell:
- the dryer bulkhead with its doorway (the door is gone, the hinges are still there);
- the service corridor behind it, with lint traps, risers, the header duct, the water heater and the mop sink;
- the concrete curb and chase of the island;
- the dropped tile ceiling, with a missing tile showing the old plaster and joist;
- the steam radiator under the window;
- the brick front wall with deep sills.

It is not a real *building*, though. The 1920s shop with a room above has no way up to that room, and the upstairs street door opens into the laundry.

| Dimension | Score | Evidence |
| --- | --- | --- |
| A real plan | 3 | `1200_laundromat_inside_stand` and `_ots`: the bulkhead, the island and the folding counter make a textbook self-service plan, and `behind_a/b` show a real service corridor. But the stair hall the plan depends on is missing (`1200_laundromat_ots`, the door in the front wall). |
| One building | 2 | Front windows agree both ways. From the street, the left window shows the change machine and the green wall, and the right window shows the WASH neon and the bench backs (`1200_laundromat_front`). From inside, the window, radiator and street appear in `table_stand`. The back window and the four dryer vents match the corridor (`back_outside` against `behind_b`). But two of the four doors are wrong from inside. The back door shows a green wall (`back_inside`), and Riley's door opens into the shop (`_ots`). |
| Built in | 4 | Bulkhead and doorway, the island curb and chase, the folding counter cabinet, the tile grid with troffers and a missing tile, the duct and risers, the water heater with its flue, the mop sink, the radiator, sills and skirting. Well over five. The stair, which would have been the strongest element, is missing. |
| Specific | 3 | A type of business, a seventies coin laundry. Nothing in the base yet says Deb, Riley or Rick (`chairs_ots`, `table_ots`). |
| Light | 3 | Two of six troffers are dead (`inside_stand`, `chairs_ots`), and the corridor has its bulb. But the public floor is evenly bright, and the inside at 20:00 is almost identical to 12:00 (`2000_laundromat_inside_stand` against `1200_`). The front windows add nothing you can see. |
| Works in play | 4 | All five anchors are reachable and the aisles are 1.3 m or more. The camera is clear at four anchors and pulled in only by the door leaf at `_inside` (`interiors.txt`). One point off: `laundromat_chairs` faces the wall over the chairs, so `chairs_stand` and `chairs_seat` are close-ups of a notice board and a green wall rather than a seated view of the room. |
| Serves the game | 3 | It sets a mood. Deb's folding counter and the chairs are places to be, but nothing yet tells you something about a local you could act on. |

Average 22/7 = **3.14**. One building 2 (needs 4), a real plan 3 (needs 4). **Fails.**

## Kessler's Hardware

**Story line (from reading):** a 1920s hardware store kept by three generations of Kesslers; the counter is Jonah's, the stockroom desk is Arnie's.

**Take out all the furniture. Is it still a real room?** The shop floor, yes, and convincingly. What is left is still clearly a pre-war hardware store:
- one long room with a high plaster ceiling and cornice;
- a counter run with the shelf wall behind it and the rolling-ladder rail;
- the stove with its flue going up through the ceiling;
- display platforms behind the shop windows;
- a seventies panelled partition with double doors, with the cornice running on above it.

The rest of the building is not real. The stockroom behind the partition is a 13.5 m by 3.9 m empty corridor of block wall (`1200_hardware_behind_b`). Chloe's street door is a black hole behind the counter.

| Dimension | Score | Evidence |
| --- | --- | --- |
| A real plan | 3 | `1200_hardware_inside_stand`, `_stand` and `counter_ots` read immediately as a 1920s store, at a 4 to 5 level on the shop floor. But the stair hall is missing (`counter_stand`, the black opening), and the stockroom has none of its claimed racking (`behind_b`, `back_ots`). |
| One building | 2 | From inside, the front windows show the green awning and the reversed OPEN neon (`_stand`, `_ots`), which matches the outside. But Chloe's street door is a void in the front wall (`counter_stand`, `counter_ots`), and the back door opens onto a flat panel (`back_inside`). The street front cannot be checked: a parked van covers the shop windows in `1200_hardware_front`. |
| Built in | 4 | Counter, drawer and shelf wall to 3 m, ladder and rail, window platforms, stove with tin mat and flue, panelled partition with framed double doors, cornice, pendants on rods, strips on chains. The stockroom has nothing built in at all. |
| Specific | 3 | Jonah's armchair by the stove and the counter, and Arnie's desk under the back window (`back_ots`), point at people. But it is still "an old hardware store" more than "the Kesslers'". |
| Light | 3 | Three pendants with one dead, and strips on chains. At noon the shop is dimmer and warmer than the laundromat, but it is still fairly even, with no pool you would notice (`inside_stand`). The stockroom has one strip. The back window renders as flat dark blue at noon (`back_stand`). At 20:00 it is dark by design. |
| Works in play | 3 | All four anchors are reachable. But Jonah's over-the-shoulder camera is pulled in to 0.97 m by the building (`interiors.txt`), so it is cramped behind the counter. `behind_a` at the back door is two walls at arm's length: the camera is boxed in at the door. Chloe's door opens into the staff aisle. |
| Serves the game | 3 | The stove circle and the split between Jonah's counter and Arnie's back desk are good plan decisions for the story. With the stockroom empty and the desk alone against a block wall, they set a mood rather than give you anything to act on. |

Average 21/7 = **3.00**. One building 2, a real plan 3, works in play 3 (all three need 4). **Fails.**

---

## Gate 1: stage 1 hard checks

| Check | Wash-O-Mat | Kessler's |
| --- | --- | --- |
| `reading.md` exists and names the real plan it follows | Pass: the two-storey "taxpayer" block and the self-service fit-out. But its coordinates are sign-flipped and its stair hall does not exist. | Pass: the independent hardware store of 1910 to 1930. But its stair hall and stockroom racking do not exist. |
| Every window and door matches the exterior | **Fail.** Windows, back window and vents match. The back door shows the Shell wall from inside. Riley's street door opens into the shop. | **Fail.** Windows match from inside. The back door shows the Shell wall from inside. Chloe's street door is a black void behind the counter. The front is hidden by a van, so the street side cannot be checked. |
| Fits inside the exterior with real wall thickness | Pass: 0.25 m walls (`xi0 = -hw + Wall`). | Pass, same. |
| Every named anchor present and reachable; routes 0.9 m or more | Pass (`verify.txt`, aisles 1.3 m or more). | Pass (`verify.txt`). |
| Camera does not pass through walls or furniture on a walk to every anchor | Pass at every anchor. The walk itself was not recorded, so cannot tell for the walk. | Pass at every anchor (the camera is pulled in, not through, at `hardware`: 0.97 m). The walk was not recorded. `behind_a` shows a boxed-in camera at the back door. |
| At least five built-in elements | Pass (about 9). | Pass (about 8, all on the shop floor). |
| At least two time layers | Pass: tile ceiling under plaster (the missing tile shows it), lino over boards, a plywood blank where a dryer was. | Pass: panelled partition under the cornice, strips hung under the pendants. |
| Light sources marked and agreed with the lighting work | Cannot tell. They are marked in the reading and code (`r.Light`), but there is no record of agreement. | Cannot tell, same. |
| No console errors; simulation tests pass | Cannot tell. Only the navigation check (RESULT: PASS) is supplied; there is no console log or SimCli output. | Cannot tell, same. |

## Compared with gold

No gold interior exists yet (the playbook says the first room to pass becomes it), so there is nothing to compare against. Against each other: Kessler's shop floor is the stronger room, with a more specific plan and a better skeleton. The Wash-O-Mat is the more complete building, because its back-of-house corridor is real and Kessler's stockroom is empty.

## Defects, most important first

1. **Both: the stair halls are not built, and the upstairs street doors open into the shops.** Cause: the side tests in `Laundromat()` (`Doors[1] > r.MidX`) and `Hardware()` (`Doors[1] < r.MidX`) are both on the wrong side for the data. Fix: call `StairHall` whenever `p.Doors.Count > 1` (it already works out its own side), then re-plan what it displaces:
   - **Kessler's:** move the counter, drawer wall and ladder to the X0 end (or put the stair hall somewhere the counter is not). As built, the hall would land on top of them.
   - **Wash-O-Mat:** move the washer wall and payphone off the X0 end, or narrow the hall. Re-place the chairs, vending machine and change machine on the real hall wall.
   - Then re-run verify and re-shoot `laundromat_ots`, `hardware_counter_*` and `hardware_stand`.
2. **Both: the back-door opening shows a flat wall from inside** (`laundromat_back_inside`, `laundromat_inside_stand` through the bulkhead doorway, `hardware_back_inside`). `Shell()` draws the back wall quad full width over the opening, and `BackLining` cuts its hole only in the lining. Fix: cut the Shell back-wall quad round `p.BackDoor` the same way `BackLining` does, so the propped door shows the alley.
3. **Kessler's: the stockroom racking is never built.** `rk0 = bdx + 1.4 = 5.9` and `rk1 = wx - 1.4 = -6.2`, so `rk1 > rk0 + 1` is false. Door and window are on opposite sides from the ones the code assumes. Fix: take `min` and `max` of the two ends (or place the racking on the stretch of back wall between the door and the desk). Without stock, the 13.5 m stockroom in `behind_b` reads as an empty corridor.
4. **Both readings: correct them to match the build** (once defect 1 is fixed, to match the new build):
   - **Wash-O-Mat:** shop door +1.5 not -1.5; Riley's door -4.2 not 4.2; room widths; which wall the chairs are on.
   - **Kessler's:** Chloe's door +6.0 not -6.0; shop width 13.5 m; "steel racking in the stockroom" (not built); the "stair's partition" that carries the paint wall is in fact the X0 exterior wall.
5. **Kessler's: Jonah's camera is cramped.** At `hardware` the camera is pulled in to 0.97 m by the building (`interiors.txt`). Give the staff aisle behind the counter more depth from the end wall, or move the anchor toward the counter's middle, so the main local's talk camera does not sit against a wall.
6. **Wash-O-Mat: the chairs anchor faces the wall.** `laundromat_chairs` is at yaw 90, facing the chairs and the notice board from 1.25 m (`chairs_stand`, `chairs_seat`). The seated view is a green wall. Put the anchor on the bench and face it out into the room (yaw 270), so a seated local sees the machines and the door.
7. **Wash-O-Mat: the light does not change with the hour or the windows.** `1200_` and `2000_laundromat_inside_stand` are near identical. Let the front windows read at noon (a daylight fall-off from the front, with the back of the floor dimmer), so the troffers carry the night alone.
8. **Wash-O-Mat: the corridor brick is about twice the scale of the exterior brick** (`behind_a`, `behind_b` and `back_inside` against `back_outside`). The `BackLining(r, "brick_red", 3f, ...)` tile size is off. Fix it so the inside face of the back wall reads as the same wall.
9. **Both: the back windows render as flat dark-blue panels at noon** (`hardware_back_stand` and `_ots`, `laundromat_behind_b`). They show no light or view, so the one daylight source in each back room does not read as a window.
10. **Kessler's: the front shot is blocked.** In `1200_hardware_front` and `2000_hardware_front`, a parked van covers both shop windows, so "looking in from the street" cannot be judged. Move the shot or the van for the re-shoot. (Outside this job's scope, noted only: the OPEN neon is lit at 20:00 while the shop is closed.)

## Best thing

Kessler's shop floor, as seen from `1200_hardware_inside_stand` and `_stand`:
- the stove in the middle of the floor, its flue going straight up through the plaster;
- the counter run with the drawer wall and ladder rail;
- the seventies panelled partition with the cornice running on above it.

It reads as a real 1920s store with a later layer, and it is worth copying. The Wash-O-Mat's service corridor behind the dryers is the best piece of back-of-house in either building.

## Verdict

**Return both.** For each place, both of the following must be fixed and re-shot before re-evaluation:
- the stair hall built behind the second street door, with the furniture it displaces re-planned;
- the back-door opening cut through the Shell wall.

After that, Kessler's also needs its stockroom racking. Both readings need correcting to the build.
