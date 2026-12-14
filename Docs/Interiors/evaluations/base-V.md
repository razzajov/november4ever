# Base interiors, evaluation V: Wash-O-Mat and Kessler's Hardware (stage 1)

Evaluator V, independent. Branch `claude/project-thread-geg8x1` at `bb638e7`. Order of work:

1. I looked at all 37 shots in `Docs/Interiors/base/` (12:00 only), plus `interiors.txt` and `verify.txt`, and wrote down what each building reads as.
2. I read the playbook (`origin/claude/project-thread-83kkdm:Docs/playbooks/interior.md`) and the two readings.
3. I read the code: `BuildingInteriors.cs` (`Room`, `Shell`, `StairHall`, `Laundromat`, `Hardware`, `BackGlass`, `DryerVents`, `BackWindows`), the interior frame in `BuildingBuilder.cs`, the back dressing in `TownWild.cs`, and `daylight.json`.
4. I scored.
5. Only then did I skim evaluations S and T.

Known limits, noted but not penalised twice:

- Every opening someone walks through is 1.4 to 1.9 m wide, because the navigation agent has a radius of 0.5 m.
- There are only noon shots, so night light and opening hours cannot be judged.
- The `back_outside` shots are taken with the back door shut on purpose (`InteriorShots.cs` poses it at 0 and re-props it afterwards). So the Wash-O-Mat's door looking shut from outside is a feature of the capture, not of the building.

## Verdicts

| | Wash-O-Mat | Kessler's Hardware |
| --- | --- | --- |
| A real plan | **4** | **4** |
| One building | **4** | **4** |
| Built in | 5 | 4 |
| Specific | 3 | 3 |
| Light | 3 | 4 |
| Works in play | **4** | **4** |
| Serves the game | 3 | 3 |
| Average | 26/7 = **3.71** | 26/7 = **3.71** |
| Gate (4+ on plan, one building, play) | met | met |
| Nothing below 3 | met | met |
| **Result** | **FAIL** (average under 4) | **FAIL** (average under 4) |

Both bases are now sound in the three gate dimensions. Both fail only on the average: specific and serves the game are 3 for both buildings, and the Wash-O-Mat's light is also 3. Kessler's has made the bigger step since T. Its counter now faces the door, it has a built drawer wall, built gondolas, a warm light mood of its own, and a back window you can see through.

## What each building reads as (written from the shots, before reading anything)

**Wash-O-Mat.** A two-storey red-brick main-street shop with rooms over it, turned into a coin laundry later. Brown second street door at the right-hand end of the front, so there is a stair to the flat. Inside: a suspended tile ceiling hung well below the old ceiling, with brick showing inside the front wall above the window heads. Stacked dryers built into a stud wall across the back, and a doorway through it into a narrow service passage of bare boards and bare brick. In that passage: round ducts to the back wall, a water heater with flue, a mop sink and the back door. An island of back-to-back washers on a curb, with a chase between the rows. A row of washers down the left wall. A folding counter, chairs, a vending machine, a payphone and a notice board. It reads at once as a laundromat fitted into an old shop.

**Kessler's Hardware.** An old main-street hardware store in a grey-brick two-storey block with a flat over it, reached by its own brown street door. It has a plank floor and a plaster ceiling. From the door the walk between two green gondolas leads straight to a wooden counter across the back. Behind the counter: a wall of small drawers with shelving to the ceiling and a rolling ladder. There is a pot-bellied stove with an armchair on the open floor, display platforms in the windows, and double doors beside the counter into a long block-lined stockroom with a desk under a window and a delivery door. It reads as a 1920s hardware store kept going by a family.

## "Take out all the furniture. Is it still a real room?"

**Wash-O-Mat: yes.** Remove the washers, dryers, chairs, carts and machines and this is still left:

- the dryer bulkhead, with its row of openings, the plywood blank and the doorless doorway with its hinges;
- the curb and chase;
- the dropped tile grid, with its missing tile, stain and conduit;
- the sills, reveals and radiator;
- the service corridor, with its header duct, a riser per dryer, the four stubs through the wall, the water heater and flue, and the mop sink;
- the boxed stair hall behind the second street door.

No one would take that for anything but a laundromat built into an old shop.

**Kessler's: yes, a little more thinly.** Remove the gondolas, the armchair and the tool chest, and the counter, the drawer wall with its rail and ladder, the window platforms, the stove and flue, the panelled partition with its double doors and the cornice all remain. That is a period hardware store. The sales floor would then be a wide, nearly empty plank floor. Even with the furniture in, it carries only two 1.9 m gondolas (see defect 3).

## Scores with evidence

### Wash-O-Mat

- **A real plan: 4.** It follows the standard conversion plan: a dryer bulkhead serviced from a corridor behind, a washer island with a chase, a dropped ceiling, and a separate street door for the stair. The way through is straight: door, then aisle, then bulkhead doorway, then back door (`inside_stand`; verify gives 10.5 m in to out against 10.3 m straight). It is not a 5, for two reasons:
  - The folding counter is a 1.05 m high, solid red-laminate cabinet (`Counter()` tops out at 1.05 m). It reads as a service or reception counter, not a folding table (`inside_stand`, `table_ots`, `table_seat`).
  - The bulkhead holds four dryer stacks to the left of the doorway and only a plywood blank to the right of it.
- **One building: 4.** These match from both sides:
  - The front bays are shared (`FrontGlass` and `_windowBays`). Looking in (`front`), the WASH neon, the red vending machine and the chairs sit where they are inside. Looking out (`chairs_ots`) you see the Annex across Mill Street.
  - The back window is now a real opening, and the yard shows through it (`behind_b`). It sits on the far side of the door from the four vent hoods, outside (`back_outside`) as well as in.
  - The vent hoods (outside at 2.3 to 2.6 m) line up with the header duct (2.55 m).

  It is not a 5 because the WASH neon reads the right way round from inside (`chairs_stand`, `chairs_ots`, `chairs_seat`), so it is a two-sided sign that cannot exist.
- **Built in: 5.** The room has a skeleton: bulkhead, curb and chase, tile grid with dead and live troffers, a missing tile over a joist, conduit, sills and reveals, the radiator with its feed pipe, the change machine set into the stud wall, skirting, header duct with round risers and elbows, water heater and flue, mop sink, soap shelf, and the boxed stair hall. That is well over the range, and in the right places.
- **Specific: 3.** It reads as a type of business. Nothing in the base marks Deb's place at the folding counter, Riley upstairs (apart from the stain the reading mentions, which is hard to see), or Rick's towels.
- **Light: 3.** The fittings are marked: four lit troffers and two dead, one bulb in the corridor, two front windows and one back window. The mood is cool, with flicker. At noon, though, the public floor is an even white wash over white tile. The dead troffers show as dark panels, but there is no dim corner under them (`inside_ots`, `ots`, `chairs_ots`). It is varied, not moody.
- **Works in play: 4.** All five anchors are reachable, with aisles of 1.3 m or more. The cameras are clear except `laundromat_inside`, which is pulled in to 1.44 m by the door leaf. `laundromat_machines` now looks down the washer aisle to the bench and the street (`machines_stand`), and the cart no longer blocks the first view. Points lost: `laundromat_table` puts you 0.55 m from the side of a 1.05 m counter, so the seated view is a red wall (`table_seat`). The folding counter is too tall to fold at sitting down, or for Deb to perch on comfortably.
- **Serves the game: 3.** It sets a mood: waiting, facing the room or the street. It also gives the place a private back way out. Nothing built tells you something about a local you could act on.

### Kessler's Hardware

- **A real plan: 4.** The counter runs across the back, facing the door, with the drawer wall and rolling ladder behind it. There are window platforms, a stove, a partitioned stockroom with a delivery door, and a stair hall behind the second street door. You can tell what it was built as. It is not a 5 because the sales floor is under-planned. There are only two 1.9 m gondolas and one run of side shelving in a shop 11.75 m wide, and a wide empty band of floor between the right-hand gondola, the stove and the double doors (`inside_ots`, `stand`). A store like this is packed.
- **One building: 4.**
  - The front bays and both street doors are shared with the facade.
  - The OPEN neon is in the right-hand window from outside and the left-hand window from inside. The van outside the window appears in the view out (`stand`, `ots`, `seat`).
  - The back door shows the yard, the dumpster and the fence (`back_inside`).
  - The back window over the desk is now a real opening showing the yard and the red pickup (`back_stand`, `back_ots`).

  Points lost:
  - The OPEN neon reads the right way round from inside, so it is two-sided.
  - The back window is not in the frame of `back_outside`, so its outside match rests on `BackGlass` alone.
  - The van still hides most of `front`.
  - The back door's reveal shows dark brick on one jamb only, inside block lining (`back_inside`).
- **Built in: 4.** The built-in elements: counter with kick plinth, brass rule, key machine and pilasters; 4 rows of real drawers with pulls; the shelf wall to 3 m with ladder rail and ladder; window platforms; sills and reveals; stove with tin mat and flue; panelled partition with framed double doors; cornice; pendants on rods; strips on chains; block lining; stair hall. The side walls and ceiling are plain. And the dead strip over the stove runs through the flue (defect 1), so the skeleton has a visible clash.
- **Specific: 3.** It is a family hardware store. The armchair by the stove, the old CRT and papers on the stockroom desk, and the tool chest at the end of the counter hint at people. But nothing yet says Jonah, Arnie or Walt rather than any such shop.
- **Light: 4.** It now has a `hardware` mood of its own: warm (1.0, 0.9, 0.74), dimmer fixtures, low flicker. There are three schoolhouse pendants (the middle one dead) and strips on chains (one dead). The shop reads warm and brown, with the stockroom darker, and faces would still be readable (`stand`, `ots`, `counter_ots`). It is not a 5: at noon the floor is still fairly evenly lit, with no real pool at the counter or the stove.
- **Works in play: 4.** All four anchors are reachable. The first view from the door is now the counter and the drawer wall framed by the gondolas, which is the right first view (`inside_stand`, `inside_seat`). Behind the counter, the camera is pulled in to 1.44 m (it was 0.97 m), and Jonah sees the door and both windows (`ots`). Points lost:
  - The staff route to the back door is 24.0 m against 12.7 m straight (`verify.txt`), because the stockroom doors are at the opposite end of the counter from the back door.
  - `behind_a` looks into a bare corner at the stair end of the stockroom.
- **Serves the game: 3.** The split is right: Jonah at the counter facing the door, Arnie's desk out of sight in the stockroom, the armchair by the stove for whoever loiters. But nothing built tells you something about a local you could act on.

## Defects, most important first

1. **Kessler's: the dead strip hangs through the stove flue.** In `Hardware()` the third strip sits at `x = sx`, the stove's x, at 2.75 m. The flue (`Prism` at `sx`, r 0.07 m) passes straight through the strip housing. From the counter it reads as a black cross, or a gallows, in front of the left window (`hardware_stand`, `hardware_ots`, `hardware_seat`). Move the strip off the flue line. (Built in, light.)
2. **Both: two-sided signs.** WASH (`laundromat_chairs_stand`, `_chairs_ots`, `_chairs_seat`) and OPEN (`hardware_stand`, `hardware_ots`) read correctly from inside. Mirror the inside face, or draw one face only. (One building.)
3. **Kessler's: sales floor under-planned.** Two 1.9 m gondolas and one side run in an 11.75 m-wide shop leave a large empty band between the right gondola, the stove and the stockroom doors (`hardware_inside_ots`, `hardware_stand`). Add a run, a bin table, or a nail and bolt island toward the stove. (Real plan.)
4. **Wash-O-Mat: the folding counter is a service counter.** It is 1.05 m high, a solid red cabinet 0.7 m deep. It should be about 0.9 m, a table-like top, perhaps with laundry-basket shelves under it. The seated anchor faces its side from 0.55 m (`laundromat_table_seat`, `laundromat_inside_stand`, `laundromat_table_ots`). (Real plan, works in play.)
5. **Wash-O-Mat: the public floor is evenly white at noon.** The dead troffers leave no dim area, and white tile bounces everything (`laundromat_inside_ots`, `laundromat_ots`, `laundromat_chairs_ots`). Lower the fill, or let the area under the dead troffers fall off. (Light.)
6. **Wash-O-Mat: the dryer backs in the corridor show the generated model's porthole and drum detail.** They do not show service panels with lint traps (`laundromat_behind_a`). A plain back panel per stack would finish the corridor. (Built in.)
7. **Kessler's: the staff route to the back door is nearly double the straight line** (24.0 m against 12.7 m, `verify.txt`). The stockroom doors are at the far end of the counter from the back door. Either swap the double doors to the stair end, or move the back door. (Works in play, real plan.)
8. **Kessler's: the same stock photo visibly repeats.**
   - On the drawer wall it tiles three times across (`hardware_counter_stand`, `hardware_counter_seat`).
   - On the stockroom racking the belt-and-bottles panel repeats three times in a row (`hardware_behind_b`).

   (Built in. This is mostly stage 2, but it is the first thing you see from the door.)
9. **Both: nothing built for a named person.** Nothing in the base points to Deb at the folding counter, Riley upstairs, Jonah's or Arnie's habits, or Walt's tools. A built trace each, worn ahead of stage 2, is what moves specific and serves the game (`laundromat_table_stand`, `hardware_back_stand`). (Specific, serves the game.)
10. **Wash-O-Mat: the payphone shroud is oversized and jammed against the west window's reveal** (`laundromat_machines_stand`, `laundromat_machines_seat`, `laundromat_seat`). (Works in play, real plan.)
11. **Kessler's: the back door's reveal shows dark brick on the left jamb only, inside block lining** (`hardware_back_inside`). The back window's reveal is brick inside a block wall too (`hardware_back_stand`). (One building, minor.)
12. **Kessler's: `behind_a` is a bare corner.** The stair-end of the stockroom shows nothing. The reading's under-stair cupboard and fuse board on the stockroom side are not visible in any shot (`hardware_behind_a`). (Evidence gap.)
13. **Minor:**
    - The till's display says 10:08 in a noon shot (`hardware_counter_stand`).
    - The Wash-O-Mat's back has a fire-escape landing with no ladder or stair down. That comes from the exterior's dice, not from this interior (`laundromat_back_outside`).

## Since T (skimmed after scoring)

Fixed or improved:

- Kessler's:
  - the counter is now across the back and facing the door, so the first view from the door is the counter;
  - the drawers are built;
  - the gondolas are built;
  - there is a warm `hardware` mood;
  - the camera behind the counter is at 1.44 m, not 0.97 m;
  - the back window is a real opening.
- Wash-O-Mat:
  - the back window shows the yard;
  - the dryer risers are round ducts with elbows, not rafters;
  - the cart is out of the first view;
  - `laundromat_machines` looks down the aisle.

Still open from T:

- two-sided signs;
- the Wash-O-Mat's even light;
- no built traces of named people (specific and serves the game);
- the long staff route at Kessler's;
- the empty floor at Kessler's (smaller than before, but still there).

## What would make each pass

- **Wash-O-Mat:** one more point anywhere except built in (which is already 5) brings it to 27/7, still under 4; it needs 28. The cheapest pair:
  - light to 4 (defect 5);
  - specific or serves the game to 4, with a built trace of Deb at a lowered folding counter (defects 4 and 9).
- **Kessler's:** two more points. These are the likeliest:
  - specific and serves the game to 4 with built traces of Jonah, Arnie and Walt (defect 9);
  - or a real plan to 5, by filling the floor (defect 3) and fixing the flue clash (defect 1), plus one of the above.
