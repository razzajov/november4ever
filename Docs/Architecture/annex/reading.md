# Corbin County Annex: base interior reading

**Story line.** This is the county's satellite office, built in stone in 1962, when the county still opened offices instead of closing them. It closes at the end of February. Chloe's counter faces the hall. The deputy's desk is behind glass at the back. The nurse's clinic is an old office with a sink put in. The stair goes up to a floor that has been shut since the cuts.

## The real plan it follows

The small post-war civic office, on the standard double-loaded plan used for county annexes, small post offices and township halls of the 1950s and 60s:
- a **vestibule** with an inner glass screen against the cold;
- a **hall straight through** from the street door to a door at the back for the car park;
- the **public counter** as a wide opening in one side of the hall, with the clerks' office behind it;
- **offices and a board room** off the hall;
- a **records vault** of poured concrete with a steel door, for deeds and court papers;
- a **stair** to the upper floor.

The building is 18 m by 12 m, two storeys, stone, on Mill Street's south side, with a car park behind.

## Rooms and sizes

All rooms are on the ground floor. The ceiling is 3.1 m, of acoustic tile throughout.

| Room | Size (inside) | Notes |
| --- | --- | --- |
| Vestibule | 4.2 m x 1.2 m | Inner screen of aluminium and glass; its inner doors were taken off when the ramp went in, and the hinges are still on the frame |
| Hall | 4.2 m wide, front to back (11.5 m) | Asphalt tile |
| Clerk's office | 6.6 m x 8.3 m, behind the counter | Carpet tiles over asphalt tile |
| Records vault | 2.8 m x 2.9 m | Concrete walls 0.3 m thick |
| Deputy's room | 3.6 m x 3.2 m | Glazed above the dado to the office |
| Clinic | 3.6 m x 3.8 m | Sheet vinyl |
| Stair hall | 2.9 m x 3.8 m | Dog-leg stair with a half landing |
| Corridor to the clinic and stair | 6.6 m x 2.1 m | |
| Board room | 6.6 m x 5.6 m | Carpet |

## Doors and windows, matched to the outside

Sides are given as seen from the street.
- **Street door**: the civic door in the middle bay. The hall is on the same line.
- **Front windows**: four, two each side of the door. Sill 0.9 m, head 2.7 m, glass 1.5 m wide, the same as the civic bays outside (`BuildingBuilder`; `FrontGlass` now matches the civic inset). The two on the left light the clerk's office and the two on the right the board room. Each has a convector under it.
- **Back door**: at the end of the hall, for anyone, out to the car park.
- **Back windows**: two, both real openings in the wall inside and out (`BackGlass`, `AnnexPlan`):
  - one over the deputy's desk, sill 1.0 m;
  - one in the clinic, sill 1.2 m.
- **Inside doors**:
  - a pair of waist-high gates through the counter for staff;
  - a pair each to the board room, the deputy's room and the clinic;
  - the open steel door of the vault.

  Every inside door someone walks through is 1.5 to 1.7 m, wider than the playbook's 0.9 m, because the town's walking agent is 1 m across.

## How you move through it

From the street door, through the vestibule, and straight down the hall to the back door. The counter is the long opening on the left. The waiting bench and the drinking fountain are at the back. The board room doors are on the right, and past them the corridor runs off to the clinic and the stair. Staff go through the gates at the back end of the counter. The deputy's door and the vault door are on the office's back wall.

Anchors:
- `annex`: Chloe at her window at the counter, facing the hall;
- `annex_counter`: the public side of that window;
- `annex_waiting`: by the bench at the back of the hall, looking up to the counter;
- `annex_deputy`: Alicia at her desk under the back window;
- `annex_clinic`: May at her desk;
- `annex_clinic_patient`: by the couch;
- `annex_board`: the back of the board room, where the public sits;
- `annex_vault`: at the vault door, where a deed is pulled.

The game still sends everyone at the Annex to `annex`. The others are there for when it can tell them apart.

## Built in

1. The walnut counter at 0.92 m: kick plinth, brass edge, and the security glass on it (a see-through pane, `glass_pane`), with a paper slot along the bottom.
2. The vestibule's aluminium and glass screen, with a transom.
3. The records vault: concrete walls, a steel door with its wheel and handle, and steel shelving with the deed books.
4. The deputy's partition, glazed above the dado, and her gun locker.
5. The drinking fountain, recessed into the hall wall.
6. The clinic's sink on a run of cabinets, with its pipes boxed up the corner.
7. The dog-leg stair with its half landing and handrail. Its well is open over the whole stair hall into the dark of the shut floor, and a chain with a county notice hangs across its foot.
9. In the board room: the board's table with five chairs behind it facing the room, name cards, a lectern for public comment, and steel stacking chairs in rows.
8. Convectors under the front windows, sills at 0.9 m, and the acoustic tile ceiling with its troffers.

## Light

- **Daylight**: the four front windows and the two back windows.
- **Troffers**:
  - three down the hall;
  - four in the office, one of them dead;
  - one each in the deputy's room, the clinic and the corridor;
  - four in the board room;
  - one, dead, over the stair.
- **Other lights**: a bare bulb on a cord in the vault, and the deputy's desk lamp.
- **Mood**: `annex` in `daylight.json`, a cool office white.

## Time layers

1. **1962**: the stone shell, the vestibule screen, the walnut counter, the vault, the asphalt tile, the acoustic tile ceiling, the drinking fountain and the convectors.
2. **1990s**: carpet tiles in the office. An office at the back became the clinic, with a sink and boxed pipes.
3. **2002**: security glass on the counter.
4. **Now**: the vestibule's inner doors are gone, and the floor upstairs is shut, so the stair goes up to nothing that is in use.

## Who uses it

From the locals' files:
- Chloe works the counter all day. Dale brings her the county letter unopened. Vic pays in exact money for his filings. Howard, Ruth and Jo stand at that counter too.
- Alicia has the deputy's desk at the back: papers to serve, reports, the phone. Vic brings his photographs to her there.
- May runs the clinic on Tuesday and Thursday afternoons: a sink, a scale and a locked fridge. Walt's follow-up is there, and so are Hana's and Andre's visits.
- Nadia's probation check-in is every other Thursday. She waits on the bench.
- The county board meets in the board room about Sam's bus loop.
- The deed to the Kessler building is pulled from the vault.
