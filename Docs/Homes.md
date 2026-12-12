# The locals' homes

Every local with a home in town gets a real inside to it: you walk in off the street, up the stairs, into their
kitchen. No loading, no fade. Each home is one data file, laid out by hand from a reference photograph, and building
one is a writing task, not a programming task.

- Data: `Assets/StreamingAssets/Data/town/homes/<place>.json`, one per home. `flats_tyler.json` is the worked example.
- Furniture sizes: `homes/_kit.json` (table below). The pieces are made by `Tools/Town/props/home_furniture.py`.
- Code: `Assets/Town/Runtime/HomePlan.cs` (the format) and `HomeInteriors.cs` (the building).
- References: project files `home-refs/`, with sources and licences in `Docs/Homes-refs.md`.

## Making a home

1. **Reference first.** Find a real photograph of a room like theirs (Flickr or Openverse, CC licensed) and save it
   to `home-refs/`. Lay the home out from it, not from memory. Add it to `refs` and to `Docs/Homes-refs.md`.
2. **Make the place enterable.** In `town/harlan_mills.json` set the place's `"enterable": true` and
   `"interior": "home"`. Nothing else in that file needs to change.
3. **Write `homes/<place>.json`**: rooms, doorways, things, pictures, spots (format below).
4. **Check the plan:** `python Tools/Town/home_plan.py <place>` draws each level to `Tools/Town/raw/home_<place>_L<n>.png`:
   rooms, doorways, the stair, the front windows and street door, every piece at its real size with its front marked
   in red, pictures, rugs and where each person stands. Fix overlaps and tight squeezes here; it takes a second.
5. **Look at it in Unity:** menu *November Forever/Town/Home Shots*, or
   `Unity -batchmode -projectPath . -executeMethod NovemberForever.EditorTools.HomeShots.Run -homes <place> -homeOut Logs/homes`.
   Every room from two corners, the doorway and the front, at noon and at night.
6. Run `TownBatch.Verify` before a pull request, so the NavMesh still bakes through every doorway.

## Where things are

Distances are metres, measured inside the building's walls:

- **x** runs from the inside of the **left** wall as you stand in the street facing the building, to the right.
- **z** runs from the inside of the **front** wall (the street side) going back.
- **Levels:** 0 the ground floor, 1 the first floor up, and so on; -1 a basement. Each storey's height comes from the
  building, so a room only says which level it is on.
- **Yaw** (which way something faces): 0 toward the street, 180 toward the back, 90 toward the right, -90 the left.
- Sides of a room: `front`, `back`, `left`, `right`.

The plan drawing has the street at the top and x from the left, the same way round as the file.

## The file

```json
{
  "place": "flats_tyler",
  "who": ["deb", "tyler", "cody"],
  "refs": ["home-refs/pgh_kitchen_long.jpg"],
  "note": "What the home is like and why, in a few sentences.",
  "rooms": [ ... ], "openings": [ ... ], "things": [ ... ], "panels": [ ... ],
  "spots": { "tyler": { "room": "boys", "at": [2.6, 2.4], "yaw": -90 } }
}
```

Any key starting with `_` is ignored: use `"_": "..."` to say what a thing is for.

**rooms**: `id`, `level`, `x: [from, to]`, `z: [from, to]`, `floor`, `wall`, and optionally:
- `open`: sides with no wall at all (a landing is open toward its stair).
- `stair`: `{ "to": 1, "toward": "back", "rail": "right", "runner": "stair_runner", "treads": "boards_dark" }`. The
  steps (18 cm rise, 28 cm run) fill the `toward` end of the room, the top step against that wall; the room's walls
  run up to the ceiling of the level it climbs to, and the space above it on that level is left open. Put a landing
  room on the upper level beyond that wall, with `"open": ["front"]` (or whichever side faces the stair). A stair
  always climbs: for a basement, put the stair room in the basement climbing to 0.
- `lights`: `[{ "kind": "ceiling" | "pendant" | "bare" | "strip", "at": [x, z], "y": height }]`. Left out, one ceiling
  light in the middle (a bare bulb over a stair). Table and floor lamps and the TV light themselves.
- `window`: the front windows seen from inside, `home_pane_1` to `home_pane_5` (nets, drapes, net and drapes, a blind,
  bare). Left out, picked. Windows come from the building's front; rooms on the front wall get them automatically.
- `ceiling`: room height, when lower than the storey allows.
- `skirting`: colour of the skirting board, `""` for none.

Rooms on the same level that touch share a partition (each builds its half). Building walls are papered over on the
inside. Space no room covers is simply not built: the neighbours' flats, a cupboard you never open.

**openings**: `{ "between": ["landing", "flat_hall"], "along": 1.2, "door": "door_flat" }`. The two rooms must touch
along a side. `along` is from the start of the shared stretch (its left or front end) to the doorway's middle; left
out, the middle. `door`: `door_flat`, `door_house_1`, `door_house_2`, or `none` for an open archway. Doorways are 1.4 m
clear by default: **keep them 1.4** wherever a local must walk through, or the NavMesh will not bake through them.

**things**: any piece from the kit (a variant by its full name, `couch_3`) or any town prop. Either
- against a wall: `"wall": "back", "along": 1.2` (to the piece's middle; negative counts from the far end),
  `"off": 0.04` gap, `"turn": 90` to turn it after backing it on; it faces into the room; or
- free standing: `"at": [x, z]` from the room's left and front sides to its middle, `"yaw"`.
- `"y"` to stand it on something (a lamp on a nightstand at 0.58) or hang it (`kitchen_wall` at 1.45, `shelf_wall` at about 1.5: every piece is imported standing on the floor), `"exact": true` to stop the small knock off square
  every piece gets otherwise. Nothing in a lived-in room is square to the wall.

**panels** (pictures): `"pic"`, `"room"`, `"wall"`, `"along"` (to the middle), `"y"` (bottom edge), `"w"`, `"h"`.
`"wall": "floor"` for a rug, with `"at"` and `"turn"`. A painted `door_flat` is how a door you never go through is
shown: the neighbours', a bathroom, a closet. Pictures made so far (Tools/Town/gen_home_tiles.py): `home_rug_rag`,
`home_rug_oriental`, `home_rug_remnant`, `home_rug_mat`, `home_photo_school`, `home_photo_wedding`, `home_photo_lake`,
`home_photo_soldier`, `home_calendar_feed`, `home_calendar_church`, `home_timetable_1`, `home_timetable_2`,
`home_train_poster`, `home_drawing_train`, `home_crucifix`, `home_mirror`, `home_hooks_brandt`, `home_hooks_1`,
`home_hooks_2`, `home_mailboxes_garrow`, `home_mailboxes_3`, `home_notice_rent`; and the town's `poster_*`, `door_*`.
New pictures go in `gen_home_tiles.py` (`home_` prefix).

**spots**: where each person who lives there stands when the schedule has them at home: anchor `home_<local>`. With
a spot, a local due home walks in through the street door and up the stairs to it, in plain view. Without one they
vanish at the door as before.

## Surfaces

Walls: `wall_cream`, `wall_nicotine`, `wall_blue`, `wall_pink`, `wall_mint`, `wall_white`, `paper_rose`, `paper_brown`,
`paper_sage`, `paper_yellow`, `paper_stripe`, `paper_stripe_blue`, `panelling`, `block_inside`.
Floors: `floorboards`, `boards_dark`, `boards_painted`, `carpet_brown`, `carpet_green`, `carpet_rust`, `carpet_blue`,
`lino`, `lino_check`, `lino_yellow`, `concrete_floor`. New ones: a tile in `gen_home_tiles.py`, a key in `TownPalette`.

## Furniture kit

Width is side to side as you face its front, depth front to back, height; metres.

| piece | width | depth | height |
|---|---|---|---|
| `bed_double_1` | 1.45 | 2.00 | 0.95 |
| `bed_double_2` | 1.43 | 2.00 | 0.95 |
| `bed_single_1` | 0.97 | 1.94 | 0.90 |
| `bed_single_2` | 0.99 | 1.95 | 0.95 |
| `bunk_bed` | 1.01 | 2.00 | 1.62 |
| `dresser` | 1.24 | 0.52 | 0.87 |
| `wardrobe` | 1.06 | 0.62 | 1.98 |
| `nightstand` | 0.44 | 0.40 | 0.58 |
| `kitchen_base` | 1.22 | 0.64 | 0.91 |
| `kitchen_sink` | 1.22 | 0.64 | 1.20 |
| `kitchen_wall` | 1.20 | 0.34 | 0.72 |
| `range_home` | 0.76 | 0.66 | 1.10 |
| `fridge_home` | 0.74 | 0.68 | 1.68 |
| `kitchen_table` | 1.14 | 0.85 | 0.84 |
| `kitchen_chair_1` | 0.42 | 0.42 | 0.96 |
| `kitchen_chair_2` | 0.42 | 0.44 | 0.90 |
| `kitchen_chair_3` | 0.42 | 0.42 | 0.96 |
| `recliner_1` | 0.94 | 0.95 | 1.08 |
| `recliner_2` | 0.90 | 1.01 | 1.12 |
| `couch_1` | 2.00 | 0.90 | 0.86 |
| `couch_2` | 1.90 | 0.88 | 0.87 |
| `couch_3` | 2.00 | 0.92 | 0.88 |
| `coffee_table` | 1.10 | 0.56 | 0.43 |
| `end_table` | 0.50 | 0.50 | 0.59 |
| `bookcase` | 0.88 | 0.33 | 1.83 |
| `tv_cabinet` | 0.90 | 0.62 | 1.05 |
| `lamp_table` | 0.34 | 0.32 | 0.60 |
| `lamp_floor` | 0.48 | 0.48 | 1.62 |
| `radiator` | 0.96 | 0.20 | 0.61 |
| `oxygen_concentrator` | 0.38 | 0.34 | 0.70 |
| `salon_chair` | 0.66 | 0.80 | 1.13 |
| `china_cabinet` | 1.14 | 0.48 | 1.97 |
| `futon` | 1.90 | 0.90 | 0.46 |
| `cot` | 0.73 | 1.90 | 0.50 |
| `boxes` | 1.02 | 0.50 | 0.72 |
| `clothes_pile` | 0.85 | 0.60 | 0.18 |
| `laundry_basket` | 0.60 | 0.42 | 0.42 |
| `sheet_chair` | 0.96 | 1.04 | 1.05 |
| `sheet_sofa` | 2.10 | 1.04 | 0.95 |
| `space_heater` | 0.46 | 0.26 | 0.62 |
| `desk_home` | 1.10 | 0.56 | 1.00 |
| `shelf_wall` | 1.00 | 0.20 | 0.22 |
