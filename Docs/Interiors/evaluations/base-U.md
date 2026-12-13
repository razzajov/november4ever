# Base interiors, evaluation U: Wash-O-Mat and Kessler's Hardware (stage 1)

Evaluator U, independent. Branch `claude/project-thread-geg8x1` at `bb638e7`. Order of work: I looked at all 37 shots at 12:00 in `Docs/Interiors/base/` and read `interiors.txt` and `verify.txt`, and I wrote down what each building reads as. Then I read the playbook (`origin/claude/project-thread-83kkdm:Docs/playbooks/interior.md`), the two readings and the code: `BuildingInteriors.cs` (`Room`, `Shell`, `StairHall`, `Laundromat`, `Hardware`, `BackGlass`, `DryerVents`, `BackWindows`), the front bays in `BuildingBuilder.cs`, the back dressing in `TownWild.cs`, and `daylight.json`. I scored before opening `Docs/Interiors/evaluations/`.

Known limits, noted but not penalised twice: the openings are 1.4 to 1.9 m wide because the walking agent has a radius of 0.5 m; there are only shots at 12:00, so nothing after dark is judged.

## Verdicts

| | Wash-O-Mat | Kessler's Hardware |
| --- | --- | --- |
| A real plan | **4** | **4** |
| One building | **4** | **4** |
| Built in | 5 | 5 |
| Specific | 3 | 4 |
| Light | 3 | 4 |
| Works in play | **4** | **4** |
| Serves the game | 3 | 4 |
| Average | 26/7 = **3.71** | 29/7 = **4.14** |
| Gate (4+ on plan, one building, play) | met | met |
| Nothing below 3 | met | met |
| **Result** | **FAIL** (average under 4) | **PASS** |

The Wash-O-Mat is a sound base that still falls short on the average. Its plan, its match with the outside and its fittings are good. It is a generic laundromat under flat, even light, though, and nothing built in it points at a person. Kessler's has come up a long way. You now walk in facing the counter and the drawer wall. It has a warm mood of its own, and the split between Jonah's counter and Arnie's desk out back gives the place a story. It passes, narrowly. The stockroom and the register (defects H1 and H2) should be fixed before stage 2 starts.

## What each building reads as (written from the shots, before reading anything)

**Wash-O-Mat.** A two-storey red-brick shop block on Main Street with rooms above. The ground floor is a coin laundry fitted into what was once a shop. Inside: a dropped tile ceiling with troffers, stacked dryers built into a wall across the back, a row of washers down the west wall, and an island of washers back to back on a low curb with a tall dark chase between the rows. There is a red-fronted folding counter, chairs, a soda machine, a payphone and a notice board. A doorway through the dryer wall leads to a narrow service passage with bare boards and brick, the dryer backs and ducts, a water heater and a propped back door. A separate brown street door at the east end of the front must be the stair to the flat. From the street, the left window shows the green wall and the payphone, and the right window shows the WASH neon, the red counter and the chairs. Outside and inside clearly agree.

**Kessler's.** An old main-street hardware store, double-fronted, in a grey-brick two-storey block, with a flat upstairs behind its own brown door. You come in on a plank floor between two short green gondolas, facing a long wooden counter. Behind the counter is a wall of small drawers with stock shelving above it to the ceiling and a rolling ladder. There is a pot-bellied stove with an armchair, display platforms behind the windows, schoolhouse pendants and fluorescent strips on rods, paint shelving down one side and a red tool chest. A panelled partition with double doors leads to a block-walled stockroom running the full width, with racking, a desk and a filing cabinet under a small high window, and a steel back door to the yard. It reads as a family hardware store at once.

The readings agree with both of these.

## "Take out all the furniture. Is it still a real room?"

**Wash-O-Mat: yes.** Without the washers, dryers, chairs, carts and vending machine, you still have:

- a brick shell with a 2.85 m tile grid hung under a 3.36 m plaster ceiling, with one tile missing over a joist and two stained;
- a stud bulkhead across the back, with dryer openings, a plywood blank, and a doorless doorway with the hinges still on its jamb;
- a concrete curb and plumbing chase in the floor;
- a boxed stair hall down the east side;
- a cold radiator under the window, and deep sills and reveals;
- behind the bulkhead, a corridor with a header duct and four stubs out through the wall, a water heater with its flue, a mop sink and a soap shelf.

A builder would recognise this as a laundry fitted into an old shop.

**Kessler's: yes.** What stays:

- the counter with its plinth, brass rule and key machine;
- the drawer wall to 3 m with its ladder rail;
- the display platforms and sills;
- the stove on its tin mat, with its flue;
- the panelled partition with framed double doors, with the cornice running straight on above it;
- the stair hall with its cupboard and fuse board.

That is a period shop with a later stockroom. The weak part is the stockroom: without its racking, desk and filing cabinet it is a 13.5 x 2.9 m corridor with a dead end at the east end (`hardware_behind_a`). It reads more like a hallway than a stockroom.

## Scores with evidence

### Wash-O-Mat

- **A real plan: 4.** This is the standard conversion: dryers in a bulkhead loaded from the shop and serviced from a corridor behind, a washer island on a curb with a chase, washers down one wall, a folding counter, chairs, and the stair to the rooms above behind its own street door (`StairHall`). The route is straight: door, aisle, the bulkhead doorway, the propped back door (verify: 10.5 m against 10.3 m straight). It is not a 5 because, from the floor, the "built as a 1920s shop" layer is faint: only the worn patch at the door, the missing tile and the radiator show it. And the 1.3 m black chase slab (`BuildingInteriors.cs` line 508) reads as a low wall dividing the room rather than as plumbing between machines (`laundromat_inside_stand`, `laundromat_inside_ots`).
- **One building: 4.** The front windows come from the same bays inside and out (`_windowBays` / `FrontGlass`), and `laundromat_front` shows through the glass exactly what the inside shots place there. From inside, the Annex across the street is visible (`laundromat_chairs_ots`). The back window is now a real opening: `laundromat_behind_b` shows the yard and a car through it, and `laundromat_back_outside` has the lit window on the side of the door opposite the four vent hoods, as `BackGlass` and `DryerVents` say. Points lost:
  - the WASH neon and PUSH sign read the right way round from inside (`laundromat_chairs_stand`, `laundromat_machines_stand`);
  - the reading calls the shop door "the front's double door", but every shot shows a single leaf;
  - the change machine is said to be "set into the stud wall", but it is a box hung proud of the wall (`laundromat_table_stand`).
- **Built in: 5.** It has a full skeleton: bulkhead, hinges, curb and chase, tile grid, troffers, missing tile, conduit, header duct with round risers (now ducts, not beams), water heater and flue, mop sink, soap shelf, radiator, sills, skirting, fuse board, cupboard and stair box.
- **Specific: 3.** It reads as a type of business. Nothing built points at Deb, Riley, Rick or Chloe apart from the ceiling stain under the flat.
- **Light: 3.** The light is varied but flat. Two troffers are dead and the corridor has a single bulb, but the public floor is an even white wash with a near-white floor. There is no pool of light and no dim corner at noon (`laundromat_inside_ots`, `laundromat_ots`, `laundromat_chairs_ots`), although the reading promises "corners under the dead troffers stay dim".
- **Works in play: 4.** All five anchors are reachable. Four cameras are clear; at the door the open leaf pulls the camera in to 1.44 m. `laundromat_machines` now looks down the washer aisle to the street, a good conversation frame. The cart is out of the main aisle. Points lost: the `laundromat_table` seated view is the side of a 1.0 m counter at eye level (`laundromat_table_seat`), and the chase slab blocks half the first view from the door.
- **Serves the game: 3.** It sets a mood and gives each named activity a place: the chairs, the folding counter, the payphone, the back way out. Nothing in it tells you something about a local you could act on.

### Kessler's Hardware

- **A real plan: 4.** It is a double-fronted old hardware store, with the counter across the back facing the door, the drawer wall and ladder, gondolas either side of the walk, the stove, the window platforms, a later panelled stockroom with a delivery door, and the flat's stair behind its own street door. You can tell what it was built as. Points lost:
  - the stockroom is a full-width 2.9 m strip. Racking and Arnie's desk fill only the part between the back door and the window, and the east end is empty (`hardware_behind_a`, `hardware_behind_b`);
  - the floor is sparse for a hardware store: two 1.9 m gondolas in an 11.75 m shop, with open boards around the stove (`hardware_inside_ots`, `hardware_ots`);
  - the staff way to the back door runs 24.0 m against 12.7 m straight, round the counter's far end and back along the stockroom.
- **One building: 4.** The two windows and the door match the front. Through the glass you see the OPEN neon, the van and the street (`hardware_stand`, `hardware_ots`), the platforms stand under the 0.7 m sill, and the stair hall sits behind the brown door. The back window over the desk is now see-through: the yard, the fence and the red pickup show in `hardware_back_stand` and `hardware_back_ots`. The back door opens onto the same path, dumpster and fence as `hardware_back_outside`. Points lost: the OPEN neon and the PUSH sign read correctly from inside (`hardware_stand`), and the van still hides the front (`hardware_front`). The back window itself is out of frame in `hardware_back_outside`, so its match rests on the inside view and `BackGlass`.
- **Built in: 5.** The counter has its plinth, brass rule, key machine and till. There are the drawer wall with its pulls, the rail and ladder, platforms, sills and reveals, the stove with its tin mat and flue, the partition with double doors, the cornice, pendants on rods and strips on chains, the stair hall with its cupboard and fuse board, and the block lining in the stockroom.
- **Specific: 4.** It reads as this family's store, not just any hardware shop: the armchair pulled up to the stove, the ladder parked at the drawers, the tool chest at the end of the counter for Walt's tools, and the old CRT on a desk in the back. What holds it back: one stock photo (`shelf_hardware`) covers every shelf face and repeats visibly (`hardware_counter_stand`: the same three bays side by side), and much of it reads as bottles and boxes rather than hardware.
- **Light: 4.** It now has its own warm `hardware` mood (fixture 5.5, fill 1.5, warm 1.00/0.90/0.74). The middle pendant and the strip over the stove are dead. The ceiling falls off to brown, and the stockroom is dimmer than the shop. It has a mood, and the counter is still readable (`hardware_ots`, `hardware_counter_ots`).
- **Works in play: 4.** All four anchors are reachable. From the door, the first view is the walk between the gondolas ending at the counter and the drawer wall, the most important thing in the room (`hardware_inside_stand`, `hardware_inside_seat`). Behind the counter the camera is pulled in to 1.44 m, better than before, and the view out over the shop to the windows works for Jonah (`hardware_ots`). Points lost:
  - `hardware_back` faces the block wall at about 1 m, so the standing and seated views are a window and a CRT (`hardware_back_stand`, `hardware_back_seat`);
  - three of the four anchors have the camera pulled in;
  - the back-door detour noted under the plan.
- **Serves the game: 4.** The plan itself puts Jonah at the counter, in full view of the door, and Arnie at a desk behind a partition where Jonah can't see him. That is the secret sale built into the floor plan, and something a player can act on: who you talk to, and where.

## Hard checks (stage 1)

| Check | Wash-O-Mat | Kessler's |
| --- | --- | --- |
| `reading.md` names the real plan | Pass (taxpayer block, 1950s to 70s self-service fit-out) | Pass (double-fronted independent hardware store, 1910s to 30s) |
| Windows and doors match the exterior | Pass. Two-sided signs and the "double door" wording are small faults | Pass. The back window is confirmed from inside only |
| Fits inside the exterior with real wall thickness | Pass (0.25 m walls) | Pass |
| Anchors present and reachable; routes at least 0.9 m | Pass (5 of 5) | Pass (4 of 4) |
| Camera does not pass through walls | Pass (pulled in at 1 anchor) | Pass (pulled in at 3 anchors, no clipping) |
| At least five built-in elements | Pass (over 15) | Pass (over 12) |
| At least two time layers | Pass (1920s shell; 1970s bulkhead and tiles; later the blank, the tile, the wear) | Pass, thin ("since" is dead lamps and the racking) |
| Light sources marked and agreed | Pass (`laundromat` mood) | Pass (`hardware` mood, now its own) |
| No console errors; tests pass | Verify passes; no console log was supplied | Same |

## Defects, most important first

### Wash-O-Mat (what stops the pass)

1. **The light is flat and even.** The floor reads as one white wash at noon, with no dim corner under the dead troffers, despite what the reading says (`laundromat_inside_ots`, `laundromat_ots`, `laundromat_chairs_ots`). Lower the fill and darken the floor material a step so the dead troffers leave a real shadow. (Light.)
2. **Nothing built for a named person.** No worn end on the folding counter where Deb sits, nothing of Riley's at the stair door, nothing from Rick. One or two built traces would lift both specific and serves the game (`laundromat_table_stand`). (Specific, serves the game.)
3. **The chase reads as a wall.** It is a 1.3 m black slab standing 0.3 m above the washers. It dominates the view from the door and splits the room (`laundromat_inside_stand`, `laundromat_inside_seat`). Bring it down to about the height of the washer control panels, or break it up with pipes and valves. (Real plan, works in play.)
4. **The table seat is a dead frame.** At seated height, `laundromat_table` looks straight into the side of the 1.0 m counter (`laundromat_table_seat`). Either lower the counter to about 0.9 m, or treat the anchor as standing or perched only. (Works in play.)
5. **The change machine is hung on the wall, not set into it** (`laundromat_table_stand`, `laundromat_chairs_ots`). Recess it into the stud wall as the reading says. (Built in, one building.)
6. **The signs read the right way from inside.** The WASH neon and the PUSH sign read correctly through the glass (`laundromat_chairs_stand`, `laundromat_machines_stand`). (One building.)
7. **The payphone's hood is open at the side** and reads as a broken prop (`laundromat_machines_stand`, `laundromat_machines_seat`). This is a prop problem.
8. **The reading says "double door"** while the build has a single leaf (`laundromat_front`). Correct the reading.

### Kessler's Hardware (passes; fix before stage 2)

1. **H1: the register faces the customer.** The keypad and the green display face the customer's side (`hardware_counter_stand`, `hardware_counter_seat`), while Jonah sees its beige back (`hardware_ots`, `hardware_stand`). The cause is the `register` prop at yaw 0 (`BuildingInteriors.cs` line 608). It should be turned 180 degrees. The display also reads 10:08 in a 12:00 shot.
2. **H2: the stockroom is a corridor with an empty end.** The 13.5 x 2.9 m strip has racking only between the back door and the window. The rest is bare boards ending in a blank corner (`hardware_behind_a`, `hardware_behind_b`). A hardware stockroom would hold bulk stock: kegs, boxed goods, pallets, a bench. And `behind_a` should frame something. (Real plan.)
3. **The stock picture repeats.** The single `shelf_hardware` photo is tiled on the gondolas, the side wall and the drawer wall, with visible repeats (`hardware_counter_stand`), and the oil jugs in `shelf_parts` repeat three times along the racking (`hardware_behind_b`). Much of it reads as a pharmacy shelf. (Specific.)
4. **The sales floor is sparse.** Two short gondolas and open boards around the stove in an 11.75 m shop (`hardware_inside_ots`, `hardware_ots`). A bin table or a run of nail kegs at the front of the stove would make it read as crammed and old. (Real plan.)
5. **Arnie's anchor faces the wall at about 1 m** (`hardware_back_stand`, `hardware_back_seat`). Turn it so a conversation at the desk has the stockroom behind it. (Works in play.)
6. **Two-sided signs.** The OPEN neon and PUSH read correctly from inside (`hardware_stand`). (One building.)
7. **The props on the desk are melted.** The keyboard and papers are smeared generated meshes (`hardware_back_seat`). This is for stage 2 or prop work.
8. **The front is still hidden by the van** (`hardware_front`), so "looking in from the street" cannot be judged from the shots.

## What changed since the earlier evaluations (skimmed after scoring)

Compared with evaluation T (at `2653cd5`), these defects are fixed:

- both back windows now show the yard;
- `laundromat_machines` looks down the aisle to the street instead of at a wall;
- the laundry cart is out of the main aisle;
- the dryer risers are round ducts, not beams;
- Kessler's counter now runs across the back, facing the door, and is the first thing you see;
- Kessler's has its own warm mood;
- the camera behind the counter is pulled in to 1.44 m instead of 0.97 m.

Still open from T: the two-sided signs, flat light on the Wash-O-Mat floor, nothing built for Deb or Riley, the blank `hardware_behind_a`, and the long back-door route at Kessler's.

New in this evaluation:

- the register facing the wrong way;
- the empty half of the shallower stockroom;
- the chase slab;
- the dead frame from the table seat;
- the change machine hung on the wall rather than set into it.

My Wash-O-Mat scores are the same as S's and close to T's (3.71). Kessler's rises from 3.29 (T) to 4.14.
