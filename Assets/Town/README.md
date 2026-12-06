# Town

All of Harlan Mills is generated from data when the scene starts. The scene `Scenes/CoreStrip.unity` holds one object, `Town`, and no geometry. (The scene keeps its old name so nothing that loads it has to change.)

## Change the town

The layout is `Assets/StreamingAssets/Data/town/harlan_mills.json`. It is written by `python Tools/Town/build_layout.py` from the town plan in `Docs/Town/harlan_mills.json`: positions, sizes, ids and anchors come from the plan, and the script adds how each named building looks. Change the plan or the script, run the script, press play. Same file and seed always give the same town.

- `streets`: straight streets on a grid, each with a road and sidewalk width. Where streets meet, the junction builds itself.
- `places`: named buildings and sidewalk spots, by street, position along it (`at`) and `side`. `enterable` gives a real room; `interior` picks its template (`diner`, `library`, `empty`). `doors` adds extra doors with their own anchor names. `room_width` makes only a small room enterable inside a big shell.
- `districts`: outlines with a filler mix. Frontage with no named place is filled with seeded shops, walk-ups, houses, warehouses and vacant lots in that mix. Anything left over is fenced.
- `areas`: the park, cemetery, rail yard, tracks, mill, river, overpass and yards.
- `edges`: `exit` lets a road run on into the fog behind an unseen wall. Any other loose end gets a chained gate.
- `anchors`: extra named points. `atmosphere`: fog, sky, ambient, sun.

Adding a place is a data edit. A new interior template, building style or prop kind is one function in `BuildingBuilder` or `PropBuilder`; a new kind of area is one in `TownAreas`.

## Use it from the game

Load `CoreStrip.unity` additively, then look up children of the `TownAnchors` object by name. Each place gives `<id>` (where its person stands: inside for a room, at the door for a facade) and `<id>_door` (the sidewalk outside), plus any anchor name the plan gives it (`sam_home_door`, `flats_chloe_door`, `hardware_back`, ...). Rooms add `<id>_inside` and template extras such as `diner_counter` or `library_desk_front`. Also: `park`, `park_gate`, `park_court`, `park_bandstand`, `park_bench`, `cemetery`, `back_lot`, `annex_car_park`, `rail_yard` (the apron inside the yard gate), `bus` (the kerb where the bus pulls in at the Mill Street shelter), and `exit_<street>` / `end_<street>` at the ends of the map. An anchor's forward is the way a person there faces.

The NavMesh is built at the same moment, on the default Humanoid agent. Roads, sidewalks, rooms, the park, the cemetery and the small yards are walkable. Lots, the rail yard, the tracks and the mill are not.

## Replace grey boxes with art

`Resources/TownKit.asset` is the swap point. List a prefab under a piece id and it replaces the generated piece: prop kinds (`car`, `bench`, `pole`, ...) or `place:<id>` for a hand-built building. List a material under a palette key (`brick_red`, `asphalt`, ...) to replace a generated surface.

## Check it

```
Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownBatch.Verify -townOut Logs/town
```

Builds the town, checks every anchor the layout promises is on the NavMesh and reachable from the diner, and writes screenshots, a top-down map and `verify.txt`. Exit code 0 means pass.

## Textures

Surfaces are 256 px tiles in `Resources/TownTextures/<kind>.png`, generated with ComfyUI by `python Tools/Town/gen_textures.py` (ComfyUI must be running; `--force <kind>` regenerates one, `--process` only refits the raws). Each is a light, colour-neutral tile; the palette tint in `TownPalette` sets the colour, so one brick image serves every brick wall. A kind with no file falls back to the texture drawn in code by `TownTextures`.
