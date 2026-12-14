# Base interiors, evaluation T: Wash-O-Mat and Kessler's Hardware (stage 1)

Evaluator T, independent. Branch `claude/project-thread-geg8x1` at `2653cd5`. I looked at the shots in `Docs/Interiors/base/` first, then read the playbook (`origin/claude/project-thread-83kkdm:Docs/playbooks/interior.md`), the two readings and the code (`BuildingInteriors.cs`: `Room`/`Flip`, `Shell`, `StairHall`, `Laundromat`, `Hardware`, `BackGlass`, `DryerVents`, `BackWindows`; `BuildingBuilder.cs` front bays and interior frame; `TownWild.cs` back walls and `BackOfPlace`; `InteriorLighting.cs`; `daylight.json`). I did not read the earlier evaluations before scoring.

## Verdicts

| | Wash-O-Mat | Kessler's Hardware |
| --- | --- | --- |
| A real plan | **4** | **4** |
| One building | **4** | **3** |
| Built in | **4** | **4** |
| Specific | 3 | 3 |
| Light | 3 | 3 |
| Works in play | **4** | **3** |
| Serves the game | 3 | 3 |
| Average | 25/7 = **3.57** | 23/7 = **3.29** |
| Gate (4+ on plan, one building, play) | met | **not met** (one building 3, play 3) |
| Nothing below 3 | met | met |
| **Result** | **FAIL** (average under 4) | **FAIL** (gate and average) |

The Wash-O-Mat is a good base. It fails only on the average, because specific, light and serves the game sit at 3. Kessler's is a step behind. The counter can't be seen from the door, the middle of the floor is empty, the camera is tight behind the counter, and the outside says OPEN while the inside is shut.

## What each building was built as (from the shots, before reading anything)

**Wash-O-Mat.** I read it as a 1920s two-storey brick shop with rooms upstairs, turned into a coin laundry later. The evidence: a suspended tile ceiling hung inside a brick shell with brick inside the front wall; a stud wall across the back with stacked dryers built into it; a doorless doorway through that wall into a narrow back passage of bare boards and brick; and a cream stud wall down the east side that is not an outside wall. The front shows a second, brown street door at the east end, so that wall is the stair to the flat. From the yard you see four lint-stained vent hoods on the back wall. The reading says the same thing.

**Kessler's.** I read it as an old general hardware store: plank floor, a plaster ceiling with a cornice, a wall of stock to the ceiling behind a long wooden counter with a rolling ladder, a pot-bellied stove in the floor, and a panelled partition with double doors to a block-walled stockroom. It reads as a hardware store at once. It does **not** read as "one long room", which is what the reading claims. Seen from the door it is a broad, shallow hall: a single run of shelving on the left, the stove on the right, and an empty floor running to a blank panelled wall.

## "Take out all the furniture. Is it still a real room?"

**Wash-O-Mat: yes, clearly.** Remove the washers, dryers, chairs, carts and vending machine and you still have:

- a brick shop with a dropped tile ceiling hung under the old plaster, with one tile gone so the joist shows;
- a stud bulkhead across the back, with a row of dryer-sized openings, a plywood blank where a dryer once stood, and a doorway whose door came off (the hinges are still on the jamb);
- a 1.7 m service corridor behind it with a header duct, four stubs through the wall, a water heater and its flue, and a mop sink;
- a concrete curb with a plumbing chase in the middle of the floor;
- a boxed stair hall down the east side, with its cupboard and fuse board opening onto the corridor;
- a radiator under the front window.

Nobody would take that for anything but a laundry fitted into an old shop.

**Kessler's: mostly yes, but weaker.** The counter, the 3 m wall of shelves and drawers with its rail and ladder, the display platforms in the windows, the stove and flue, and the panelled partition with the cornice running over it all stay. That is a period shop with a stockroom. Take the one gondola run out, though, and the shop floor is an 11.75 x 7.4 m hall that is wider than it is deep. The counter is down one side, and the walk from the door leads to a blank wall. Without its racking, the stockroom is a 13.5 x 3.9 m box with one window and the back of the stair hall.

## Scores with evidence

### Wash-O-Mat

- **A real plan: 4.** It follows a real conversion plan: the bulkhead with dryers loaded from the shop and serviced from behind, the washer island on a curb with a chase, the dropped ceiling, and the stair hall behind the second street door (`StairHall`, now actually built; the flight rises along the east wall). The way through is straight: door, aisle, the doorway in the bulkhead, then the propped back door (verify: 13.1 m against 10.3 m straight). Points lost: every opening is 1.4 m wide (`DoorWidth`), against the playbook's 0.75 to 0.9 m. The dryer risers are square beams at 45 degrees, and in `behind_a` they read as roof rafters under a sloping ceiling. The stair's top tread (19 x 0.18 = 3.42 m) rises above the 3.36 m ceiling into a solid floor with no stairwell opening.
- **One building: 4.** Both sides draw the front windows from the same bays (`_windowBays`/`FrontGlass`). In `chairs_stand` and `chairs_ots` the view out of the shop windows is the Annex across the street, which is the same street as in `front`. The propped back door shows the same path and yard as `back_outside`. `BackGlass` and `DryerVents` are shared by inside and out, and they agree: the window is east of the door and the vents are west, seen from both sides. Points lost: the back window is an opaque dark panel from both sides, so at noon in `behind_b` you cannot see the yard through it while the door beside it shows the yard. The WASH neon and the PUSH sign read the right way round from inside, so they are two-sided signs that can't exist.
- **Built in: 4.** There are well over the five built-in elements required: bulkhead, curb and chase, tile grid with troffers, sills and reveals, radiator, change machine set into the wall, fuse board, header duct and stubs, water heater and flue, mop sink, soap shelf, skirting. The corridor has a real skeleton. The public floor's walls are plain apart from the radiator and the change machine.
- **Specific: 3.** It reads as a type of business, not as these people. The only things that point to people are the stain under Riley's bathroom, the cold radiator and the plywood blank. Nothing in the base marks Deb's place at the folding counter or Rick's hour with the towels. Stage 2 can carry that, but the score is for what is built now.
- **Light: 3.** It has its own `laundromat` mood in `daylight.json` (06:00 to 22:00, cool white, 0.5 flicker). Two of the six troffers are dead, as the reading says (one by the vending machine at the back, one at the front by the payphone, visible in `inside_stand`). The corridor has one bare bulb throwing a pool on the brick. The public floor is still lit evenly, and the noon and 8 pm interiors look almost the same. The one real mood is the night front: a lit box on a dark street.
- **Works in play: 4.** All five anchors are reachable. Three cameras are clear; `laundromat_inside` is pulled to 1.44 m by the door leaf. Aisles are 1.3 m or more. Points lost: the laundry cart (`ix1 + 0.75, iz1 + 0.55`) fills the lower right of the first view from the door. `laundromat_machines` stands 1.15 m from the west wall facing it, so its standing and seated views (`machines_stand`, `machines_seat`) are washer lids and green paint.
- **Serves the game: 3.** It sets a mood, and the corridor gives the place a private back way out. Nothing in the base tells you something about a local you could act on.

### Kessler's Hardware

- **A real plan: 4.** The parts are a real old hardware store: counter and drawer wall with a rolling ladder, the stove, window platforms, a later partitioned stockroom with a delivery door, and a stair hall to the flat behind its own street door. The mirroring is right: the stair hall is behind the brown door at the west end, the counter is on the east, and the back door is 4.5 m left of the middle as seen from the street (`back_inside`). Points lost: it is not the "one long room with gondolas down the middle" that the reading describes. There is one short run of two `hardware_shelf` units on the paint-wall side, and the walk from the door ends at a blank partition. Doors are 1.4 m at the back and 1.7 m for the stockroom pair.
- **One building: 3.** It matches by code, but the shots barely show it. The front windows and both street doors come from the same bays. The display platforms stand under the 0.7 m sill. From the counter, the right-hand window shows the street (`counter_ots`). The propped back door shows the yard, the dumpster and the fence (`back_inside`). Against that:
  - the back window over Arnie's desk is an opaque navy panel at noon (`back_stand`, `back_seat`), and it is not in `back_outside` at all, so its match rests on `BackGlass` alone;
  - at 8 pm the OPEN neon is lit in the window of a shop that closed at 18:00 (`2000_hardware_front`), so the street says open while the inside is dark and locked;
  - PUSH reads the right way round from inside (`hardware_stand`);
  - a parked van hides most of `front`, so "looking in from the street" cannot be judged.
- **Built in: 4.** The counter has its brass rule, key machine and kick plinth. The shelf and drawer wall runs to 3 m with its ladder rail. There are the platforms, the stove with its tin mat and flue, the panelled partition with framed double doors, the cornice, pendants on rods and strips on chains, the stair hall with its cupboard and fuse board, and block lining in the stockroom.
- **Specific: 3.** It reads as a type of business. The armchair by the stove is the one human touch in the base. "Arnie's desk" is a stock desk and filing cabinet under a window.
- **Light: 3.** The fittings are marked: three pendants with the middle one dead, three strips with the one over the staff aisle dead, one stockroom strip, and the window. There is no `hardware` mood, so it falls back to the default cool white. By day the shop is lit fairly evenly. After closing, the tube and globe meshes (`light` material) still glow white in a dark shop (`2000_hardware_inside_ots`).
- **Works in play: 3.** It is usable: all four anchors are reachable, and the counter and stockroom shots work. Against that:
  - from the door, the counter (Jonah's place, the most important thing in the room) is outside the frame. It is about 4.75 m to the right and 1 to 4.5 m forward, so it sits 46 to 76 degrees off the line of sight. The first view is shelves, the stove and a blank panelled wall (`inside_stand`, `inside_seat`, `inside_ots`), which breaks playbook 2.5;
  - behind the counter the camera is pulled in to 0.97 m by the building (`interiors.txt`);
  - the delivery route from the back door runs 22.7 m against 12.7 m straight.
- **Serves the game: 3.** The split between Jonah's counter and Arnie's back room is the right idea, and the reading states it. In the base it is only a desk in a stockroom.

## Hard checks (stage 1)

| Check | Wash-O-Mat | Kessler's |
| --- | --- | --- |
| `reading.md` exists and names the real plan or building | Pass (the main-street shop with rooms over it, plus the standard 1950s to 70s laundromat fit-out) | Pass (independent hardware store, 1910s to 30s) |
| Every window and door matches the exterior in position, size and sill | Pass. Front bays are shared; the back door, back window and vents come from shared code and agree in the shots. The back window is opaque, though, and the 1.4 m doors are outside the range | Pass by code, partly confirmed in shots. The back window does not appear in `back_outside`, and the front is hidden by a van |
| Fits inside the exterior with real wall thickness | Pass. 0.25 m walls (`xi0 = -hw + Wall`). The stair's top tread at 3.42 m pokes through the 3.36 m ceiling (unseen) | Pass, with the same stair note |
| Every named anchor present and reachable; routes at least 0.9 m | Pass (verify.txt: all five reachable; aisles 1.3 m or more) | Pass (all four reachable; staff aisle 1.85 m) |
| Camera does not pass through walls or furniture | Pass at the anchors (pulled in, not through). A full walk is not shown | Pass at the anchors. `hardware` is pulled to 0.97 m, and `behind_a` looks straight into a wall corner. A full walk is not shown |
| At least five built-in elements | Pass (12 or more) | Pass (10 or more) |
| At least two time layers | Pass (1920s shell and plaster; 1970s bulkhead, tile ceiling and lino; since then the plywood blank, missing tile, stain, worn lino and conduit) | Pass, thinly (1920s; 1970s partition and strips; "since" is only dead lamps, and the reading lists the tinting machine under both 1970s and "since") |
| Light sources marked and agreed with the lighting work | Pass (fixtures plus a `laundromat` mood and hours) | Partial. Fixtures and hours (07:30 to 18:00) are set, but there is no mood of its own, and the neon and tube meshes ignore closing time |
| No console errors; simulation tests pass | Tests pass (427 of 427, as reported) and Verify `RESULT: PASS`. Console errors: cannot tell, no log was supplied | Same |

## Defects that cost points, most important first

### Kessler's Hardware

1. **The counter is not in the first view from the door.** `hardware_inside` faces north up the walk, and the counter sits 46 to 76 degrees to the right. Either turn the door anchor's camera about 35 degrees toward the counter, or re-plan so the walk from the door ends at the counter. One way: run the counter across the back of the shop, in front of the partition, with the stockroom doors behind it. (Works in play.)
2. **The shop floor is empty and shallow, and the reading claims otherwise.** It is 11.75 m wide by 7.4 m deep, with one two-unit gondola run against the paint side and open floor in the middle. Either add a second run and a central table or bin island at the stove's front, or move the partition back (`zk = Z0 + 4.0`, so the stockroom is 3.9 m deep) to make the shop deeper and narrower. Then rewrite the reading's "one long room ... gondolas down the middle" to match what is built. (Real plan, works in play.)
3. **The OPEN neon and the `light` meshes ignore opening hours.** At 8 pm the window says OPEN and the strips and globes glow in a dark, closed shop. Drive the neon panel and the lit meshes from `RoomOpen`, as the spot lights already are. (One building, light.)
4. **The back window is opaque and its outside is unconfirmed.** The `glass` quad in `BackWindows` and `glass_screen` in `TownWild` draw a dark pane with no view. Make it see-through, like the front windows' `Fill.OpenWindow`, or give it a view card of the yard. Add an exterior shot that frames x = 46.8 (`back_outside` crops it). (One building, light.)
5. **The camera is tight behind the counter.** `hardware` is pulled to 0.97 m by `Place_hardware`. Move the counter (`cx0 = X1 - 2.9`) 0.3 to 0.4 m toward the floor; the playbook allows rooms 15 percent over life size for this. (Works in play.)
6. **The stockroom racking's picture has sky in it.** The top of the `shelf_parts` texture shows sky and a corrugated roof edge (`back_inside`, `back_ots`). The same strip shows on the low drawer panel behind the counter (`counter_stand`). Crop the texture. (Built in.)
7. **The doors are oversized.** The back door is 1.4 m and the stockroom pair 1.7 m, against 0.75 to 0.9 m. The reason given is the 1 m walking agent. Shrink the agent's radius for interiors instead of widening real openings. (Real plan.)
8. **There is no `hardware` lighting mood.** The default is cool white, and the schoolhouse globes and the reading's warm old shop want warm light with falloff toward the paint wall and stockroom. Add a mood with a lower fill. (Light.)
9. **The sign and door read the wrong way from inside.** PUSH reads correctly from inside (`PanelBack` uses the same unmirrored texture). The inside of the door should say PULL or nothing. (One building.)
10. **Smaller issues:**
    - check that the pallets at design `X0 + 0.9, zk - 0.9` leave the under-stair cupboard door and the fuse board 0.9 m clear (no shot shows it);
    - `behind_a` is a picture of a wall corner, so reframe it;
    - the left gondola's end panel is a torn generated mesh (`inside_ots`). That is a prop problem, but it is the first thing on the left from the door.

### Wash-O-Mat

1. **The back window is opaque.** At noon it is a dark pane beside a propped door that shows the yard (`behind_b`, `back_inside`). It needs the same fix as Kessler's item 4. (One building, light.)
2. **The public floor is lit evenly, and the shop looks the same at noon and 8 pm.** Let the lit troffers fall off. For example, drop the fill so the chairs' corner under the dead troffer goes dim, and keep the corridor clearly darker than the floor. (Light.)
3. **`laundromat_machines` faces a blank wall at 1.15 m.** Turn it to look along the row of washers toward the front, or into the room, so a conversation there has a background. (Works in play, serves the game.)
4. **The laundry cart spoils the first view.** At `ix1 + 0.75, iz1 + 0.55` it fills the view from the door and stands at the head of the main aisle. Park it against the end of the island or by the washers. (Works in play.)
5. **The dryer risers read as rafters.** They are 0.12 m square `Beam`s running diagonally from the dryer backs to the header, and in `behind_a` they look like a sloping roof. Use round ducts (`Prism`) that rise vertically and elbow into the header. (Real plan, built in.)
6. **The doors are oversized.** The back door and bulkhead doorway are 1.4 m. Same fix as Kessler's item 7. (Real plan.)
7. **Two-sided signs.** The WASH neon and the PUSH sign read correctly from inside. Mirror the inside faces, and make the door's inside face say PULL. (One building.)
8. **The stair has no stairwell.** Nineteen treads reach 3.42 m against a 3.36 m ceiling, and the flight runs into a solid floor. That is invisible while the hall is closed, but the stair should stop one riser short and meet an opening before anyone builds the room above. (Real plan, cannot be seen yet.)
9. **Nothing built for a named person.** Nothing in the base points to Deb's place at the folding counter or Riley upstairs, apart from the ceiling stain. A folding counter worn pale at Deb's end and the scuffed bottom of Riley's door seen from the corridor would lift specific and serves the game without waiting for stage 2. (Specific, serves the game.)

## What would make each pass

- **Wash-O-Mat:** raise any three of specific, light and serves the game to 4, without dropping anything else. Light is the easiest (defect 2 plus a working back window). Specific and serves the game can come up together from one or two built traces of Deb and Riley (defect 9).
- **Kessler's:**
  - fix the doorway view, the empty floor and the camera behind the counter (defects 1, 2 and 5) to bring works in play to 4;
  - tie the neon and lit meshes to opening hours, and give the back window glass you can see through and an exterior shot (defects 3 and 4), to bring one building to 4;
  - that only brings the total to 25 of the 28 needed, so specific, light and serves the game all have to reach 4 as well (or one reach 5 and another 4). A warm mood of its own is the cheapest start (defect 8).
