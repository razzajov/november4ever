# Base interiors, evaluation X: Wash-O-Mat and Kessler's Hardware (stage 1)

Evaluator X, independent. Branch `claude/project-thread-geg8x1`; shots from `8bc2aab`. Order of work:

1. I looked at all 37 shots in `Docs/Interiors/base/` (12:00 only), plus `interiors.txt` and `verify.txt`, and wrote down what each building reads as.
2. I read the playbook (`origin/claude/project-thread-83kkdm:Docs/playbooks/interior.md`) and the two readings.
3. I read the code: `BuildingInteriors.cs` (`Room`, `Shell`, `StairHall`, `Laundromat`, `Hardware`, `BackGlass`, `DryerVents`, `BackWindows`), the interior frame and `BackWall` in `BuildingBuilder.cs`, `Upstairs`/`UpstairsStrip`, the two entries in `harlan_mills.json`, and the `laundromat` and `hardware` moods in `daylight.json`.
4. I scored.
5. Only then did I skim evaluation V, for the format and for what changed.

Known limits, noted but not penalised twice:

- Doorways and aisles are 1.4 to 1.9 m because the navigation agent has radius 0.5.
- Noon shots only, so night light and the busy and empty hours cannot be judged.
- `back_outside` is shot with the back door shut by the capture, so the Wash-O-Mat's propped door shows shut from outside.
- The white slab across two of Brandon's tins (`hardware_stand`, `_ots`, `_seat`, `_counter_*`) was fixed after the shots (`7cbb1bd`). It is not counted.

## Verdicts

| | Wash-O-Mat | Kessler's Hardware |
| --- | --- | --- |
| A real plan | **5** | **4** |
| One building | **5** | **4** |
| Built in | 5 | 5 |
| Specific | 3 | 4 |
| Light | 3 | 4 |
| Works in play | **4** | **4** |
| Serves the game | 3 | 3 |
| Average | 28/7 = **4.00** | 28/7 = **4.00** |
| Gate (4+ on plan, one building, play) | met | met |
| Nothing below 3 | met | met |
| **Result** | **PASS** (just) | **PASS** (just) |

Both pass on the line, with no slack. Either one loses its pass if any single score above drops by a point. The weakest dimensions are still the same: the Wash-O-Mat's light, specific and serves the game, and Kessler's plan and serves the game. Stage 2 should start on both, carrying the open defects below. In stage 2, specific and light are scored again and must reach 4.

## What each building reads as (written from the shots, before reading anything)

**Wash-O-Mat.** A ground-floor shop in a two-storey red-brick main-street block, with rooms over it reached by a separate brown street door at the right-hand end, turned into a coin laundry decades ago.

- The public floor has a suspended grid ceiling with troffers (one dead) under a higher old ceiling.
- Stacked dryers are built into a stud wall across the back. A plain doorway through it leads into a narrow service passage of bare boards and bare brick.
- In the passage: the dryers' round ducts going into a header and out through the back wall, a water heater with flue, a mop sink, a soap shelf, a lint bin, a back window and the back door to the alley.
- On the floor: an island of back-to-back washers on a curb, with a chase between the rows, and washers down the left wall.
- Also on the floor: a steel folding table with a shelf under it, chairs on the right-hand wall and under a front window, a red vending machine, a payphone, a corkboard, a radiator under the window, and a plain box on the wall that could be a change machine or a fuse box.

I could say what it was built as and what it is now from the first inside shot.

**Kessler's Hardware.** An old main-street hardware store in a grey-brick two-storey block with a flat above, reached by its own brown street door at the left-hand end, under a green awning. It has plank floors and a plaster ceiling with a pale cornice, and warm, dim light from schoolhouse pendants and strips on chains.

- From the door, two green gondolas frame the walk to a panelled counter across the back. Behind the counter is a wall of small drawers with stocked shelves above to the ceiling and a rolling ladder.
- On the floor: a stove with its flue to the ceiling, and display platforms in the windows. A rock salt pallet by the door reads as white boards.
- Panelled double doors at the right end of the counter lead into a long, narrow, block-lined stockroom. It holds racking, cartons on a pallet, brooms, and a steel desk with an old monitor and a filing cabinet under a small back window, plus the delivery door.

It reads as a family hardware store from before the war, with a later stockroom partition.

## "Take out all the furniture. Is it still a real room?"

**Wash-O-Mat: yes.** Without the machines, chairs, carts and table, this is left:

- the dryer bulkhead, with its openings, the plywood blank and the doorless doorway with its hinges;
- the curb and chase with its risers;
- the dropped grid, with its missing tile, stain and conduit;
- the sills, reveals and radiator;
- the corridor, with its header duct, a riser per dryer, the four stubs to the vent hoods outside, the water heater and flue, the mop sink and the soap shelf;
- the boxed stair hall behind the second street door.

That is a laundromat built into a 1920s shop and nothing else.

**Kessler's: yes.** Without the gondolas, armchair, tool chest, desk and racking, this is left:

- the counter with its plinth and brass rule;
- the drawer wall with its rail and ladder;
- the window platforms;
- the stove, its mat and its flue;
- the panelled partition with framed double doors, and the cornice running straight on over it;
- the pendants and strips.

That is a period hardware store. What is left is also a wide, mostly empty plank floor in an 11.75 m shop (defect 2). The stockroom would be a bare 2.9 m by 13.5 m strip.

## Scores with evidence

### Wash-O-Mat

- **A real plan: 5.** It follows the textbook conversion plan:
  - a dryer bulkhead serviced from a corridor behind, its ducts out through the back wall;
  - a washer island on a curb with its chase;
  - a dropped ceiling under the old plaster;
  - a separate street door and boxed stair for the rooms above.

  The way through is straight: door, aisle, bulkhead doorway, back door (10.5 m in to out against 10.3 m straight, `verify.txt`). The folding table is now a table on legs with a shelf under it (`table_ots`), so V's main objection is gone. I could say what it was built as before reading anything. The big open floor between the island and the table is a known agent limit, not a plan fault.
- **One building: 5.** Looking in and looking out agree in every shot that tests it:
  - From the street, the vending machine and chairs show through the WASH window, and the green wall and payphone through the left one (`front`).
  - From inside, the WASH neon now reads backwards. The yellow news box and bin outside it are the ones in `front` (`chairs_stand`, `chairs_seat`). The Annex is across the street from the west window (`chairs_ots`, `stand`).
  - At the back, the lit window is left of the door and the four vent hoods are right of it, outside (`back_outside`). Inside, the window is on the same side, and the header duct runs into the wall where the hoods are (`behind_a`, `behind_b`).
- **Built in: 5.** The room has a skeleton, in every shot:
  - in the public room: the bulkhead with its framed doorway and hinges, curb and chase with risers, tile grid with live and dead troffers, missing tile and stain, conduit, sills and reveals, radiator, skirting;
  - in the corridor: the header duct with risers and stubs, water heater and flue, mop sink and soap shelf;
  - the stair hall.
- **Specific: 3.** Deb's word search and tunics are now on the table (`table_stand`, `table_seat`). They read as a red notebook with a pen and a stack of blue slabs. Without the reading you would not know they were tunics, or whose. The out-of-order sign is in no shot. It is still a type of business with one faint trace.
- **Light: 3.** The fittings are marked:
  - four troffers lit and two dead;
  - one bulb in the corridor;
  - two front windows and one back window.

  The fill is lower than in V. The walls now fall off between troffers (`table_stand`, `chairs_ots`). But the floor is still an even white over white tile (`inside_stand`, `inside_ots`, `ots`), and no corner is dim. It is varied, but it has no mood.
- **Works in play: 4.** All five anchors are reachable, with aisles of 1.3 m or more. The cameras are clear except `laundromat_inside`, which the door leaf pulls in to 1.44 m. The first view from the door is the island, the dryer wall and the back way out, and it shows the most important thing in the room (`inside_stand`). The table anchor now sits at a real table height (`table_seat`). It is not a 5 because `laundromat_seat` is a wall of washer fronts at arm's length, and `chairs_seat` and `chairs_stand` face a near-blank corner.
- **Serves the game: 3.** It sets the waiting mood and gives a back way out. Deb's things on the table hint that she has been here or is coming back. But they are not legible enough to act on.

### Kessler's Hardware

- **A real plan: 4.** The plan works:
  - the counter across the back facing the door;
  - the drawer wall and ladder behind it;
  - the window platforms and the stove with its armchair;
  - a partitioned stockroom with a delivery door, and a stair hall behind the second street door.

  You can tell what it was built as. It is not a 5, for three reasons:
  - The sales floor is still thin: two 1.9 m gondolas and one side run in an 11.75 m shop, and a wide open band to the right of the right-hand gondola (`inside_ots`).
  - The stockroom doors are at the opposite end from the back door, so staff walk 25.3 m to go out where 12.7 m would do (`verify.txt`; it was 24.0 in V).
  - Arnie's "office" is the far end of a 2.9 m corridor-stockroom, with nothing to close it off (`behind_b`).
- **One building: 4.**
  - The OPEN neon now reads backwards from inside, and the van and awning edge are seen out of the window as in `front` (`stand`, `ots`).
  - The back door shows the yard, the dumpster and the fence (`back_inside`).

  Points lost:
  - The back window over the desk is still not in the frame of `back_outside`, so its outside match rests on `BackGlass`.
  - The back door's jamb shows dark brick in a block-lined wall (`back_inside`).
  - The inside face of the front wall is the facade's grey face brick (`stand`, `ots`). That is wrong for a plastered 1920s shop with a cornice.
  - The van still hides most of `front`.
- **Built in: 5.** The shop has a skeleton:
  - the counter with its plinth, pilasters and brass rule, and the key machine;
  - four rows of drawers with pulls, the shelf wall to 3 m, the rail and the ladder;
  - the stove with its mat and flue, now clear of the strip;
  - the panelled partition with framed double doors and the cornice over it;
  - the window platforms, sills and reveals;
  - the pendants on rods and the strips on chains.

  The stockroom is thinner: block lining, racking, a ceiling strip.
- **Specific: 4.** The base now carries people:
  - Jonah's till turned to him, with the mug and day book;
  - Brandon's tins put by;
  - Walt's tools in the red chest at the counter's end (`counter_ots`);
  - the armchair by the stove;
  - the ledger on Arnie's desk.

  Together with the stove they say "this family's store", not just any hardware store. It is not a 5 because most of the traces read as plain blocks and cylinders at play distance.
- **Light: 4.** It has its own warm, dim mood:
  - the middle pendant is dead, and so is the strip by the stove;
  - the stockroom is darker;
  - faces at the counter are readable (`ots`, `counter_ots`, `inside_stand`).

  At noon the floor is still fairly even, with no clear pool at the counter or the stove.
- **Works in play: 4.** All four anchors are reachable, and the first view from the door is the counter and the drawer wall framed by the gondolas (`inside_stand`, `inside_seat`). Points lost:
  - The camera behind the counter is pulled in to 1.44 m by the building's own collider (`Place_hardware`), and the stove flue and a gondola end split Jonah's view of the door (`stand`, `seat`).
  - The staff route is 25.3 m.
  - `hardware_back` faces the back wall about a metre away (`back_stand`).
- **Serves the game: 3.** The split is right: Jonah at the counter facing the door, Arnie's desk out of sight, the stove chair for loiterers. But the one trace you could act on, the lawyer's envelope under the ledger, cannot be seen in `back_stand`, `back_ots` or `back_seat`. Walt's chest reads as a tool chest, not as tools for sale.

## Defects, most important first

1. **Wash-O-Mat: the public floor is still evenly white at noon.** The lower fill darkens the walls between troffers, but the floor under the dead troffers is as bright as the rest, and no corner is dim (`laundromat_inside_stand`, `laundromat_inside_ots`, `laundromat_ots`). This holds light at 3. (Light.)
2. **Kessler's: the sales floor is under-planned.** There are two 1.9 m gondolas and one side run in an 11.75 m shop, with a wide empty band right of the right-hand gondola toward the tool chest and stockroom doors (`hardware_inside_ots`, `hardware_counter_ots`). (Real plan.)
3. **Kessler's: the staff route to the back door is 25.3 m against 12.7 m straight, and has grown since V (24.0).** The stockroom doors are at the far end of the counter from the back door (`verify.txt`, `hardware_behind_b`). (Real plan, works in play.)
4. **Kessler's: Arnie's envelope is invisible.** It is a 0.38 by 0.12 m white sliver under the green ledger, and cannot be seen at the desk from any camera (`hardware_back_stand`, `hardware_back_ots`, `hardware_back_seat`). This is the trace the story turns on. (Serves the game, specific.)
5. **Wash-O-Mat: Deb's traces do not read as hers.** The tunics are a stack of four blue slabs, and the word search is a red board with a black bar. The out-of-order sign is in no shot (`laundromat_table_stand`, `laundromat_table_seat`, `laundromat_machines_ots`). (Specific, serves the game.)
6. **Wash-O-Mat: the chase risers read as poles.** Four bare dark rods run from the chase lid to the ceiling, with no valves or hoses to the washers. In the first view they read as a canopy frame or structural posts (`laundromat_inside_stand`, `laundromat_inside_ots`, `laundromat_stand`, `laundromat_table_ots`). (Built in.)
7. **Kessler's: the stockroom's dead end is unfinished.**
   - The end wall is flat dark olive.
   - The plywood on the cartons reads as a solid grey block.
   - The "brooms" are four bare sticks with no heads (`hardware_behind_a`).

   (Built in, minor.)
8. **Both: the inside face of the front wall is the facade's face brick.** That is grey brick at Kessler's (`hardware_stand`, `hardware_ots`) and red at the Wash-O-Mat (`laundromat_chairs_stand`). For 1920s shops with plaster ceilings and a cornice it should be plaster or painted brick. (One building, minor.)
9. **Kessler's: the back door's jamb shows dark brick in a block-lined wall** (`hardware_back_inside`). Also, the back window is still not in the frame of `hardware_back_outside`. (One building.)
10. **Kessler's: one stock photo repeats** on the drawer wall (`hardware_counter_stand`, `hardware_counter_seat`), the gondolas (`hardware_inside_stand`) and the stockroom racking (`hardware_behind_b`). This is mostly stage 2.
11. **Wash-O-Mat: the corridor's boards look new.** They are an even honey colour, like a living-room floor, in a space with a water heater and a mop sink (`laundromat_back_inside`, `laundromat_behind_a`, `laundromat_behind_b`). This is stage 2 wear, but it weakens the time layer.
12. **Minor:**
    - The Wash-O-Mat's change machine and clock are plain boxes and read as a fuse box and a vent (`laundromat_chairs_stand`, `laundromat_table_stand`).
    - The rock salt sacks read as white boards (`hardware_stand`).
    - The till shows 10:08 at noon (`hardware_stand`, `hardware_seat`).
    - The stockroom side of the partition is panelled like the shop side (`hardware_behind_b`).
    - The fire-escape posts over the Wash-O-Mat's back door end on the dryer vent hoods (`laundromat_back_outside`).
    - The payphone shroud seen side-on shows an open box (`laundromat_machines_stand`).

## Since V (skimmed after scoring)

Fixed:

- The neon signs now read backwards from inside, at both buildings. This is the main reason one building rises to 5 at the Wash-O-Mat.
- The Wash-O-Mat's folding table is a table on legs at 0.9 m with a basket shelf, which lifts a real plan to 5.
- The dead strip is off Kessler's flue. With the clash gone, built in rises to 5 there.
- Traces of named people are built in: Deb, Brandon, Jonah, Walt and Arnie. This lifts Kessler's specific to 4. At the Wash-O-Mat they are not yet legible, so it stays at 3.
- Kessler's register now faces Jonah.
- There is rock salt by the door, and the stockroom's dead end is stocked.
- The Wash-O-Mat's fill is lower.

Still open from V:

- the Wash-O-Mat's even floor light;
- Kessler's thin sales floor;
- the long staff route, now slightly longer;
- the repeated stock photo;
- the brick jamb in the block wall;
- the back window missing from the frame of `back_outside`.

## What would give each pass some margin

- **Wash-O-Mat:** let the floor under the dead troffers and in the far corners fall off (defect 1), and make Deb's things readable as tunics and a word search (defect 5). Light 4 and specific 4 would bring it to 30/7.
- **Kessler's:** make the envelope visible on the desk (defect 4), and add one more floor run or bin table and move the stockroom doors toward the back door (defects 2 and 3). Serves the game 4 and a real plan 5 would bring it to 30/7.
