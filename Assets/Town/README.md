# Town

All of Harlan Mills is generated from data when the scene starts. The scene `Scenes/CoreStrip.unity` holds one object, `Town`, and no geometry. (The scene keeps its old name so nothing that loads it has to change.)

## Change the town

The layout is `Assets/StreamingAssets/Data/town/harlan_mills.json`. Edit that file directly and press play. It was first written by `Tools/Town/build_layout.py` from the town plan, but it has since gained things the plan does not have (the locals' houses, the room templates, the bus, the off-map places), so **do not run `build_layout.py` again: it would wipe them.** Same file and seed always give the same town.

- `streets`: straight streets on a grid, each with a road and sidewalk width. Where streets meet, the junction builds itself.
- `places`: named buildings and sidewalk spots, by street, position along it (`at`) and `side`. `enterable` gives a real room; `interior` picks its template (`diner`, `library`, `laundromat`, `hardware`, `annex`, `bodega`, `bar`, `garage`, `breakroom`, `care_home`, `empty`). `doors` adds extra doors with their own anchor names. `room_width` makes only a small room enterable inside a big shell.
- `districts`: outlines with a filler mix. Frontage with no named place is filled with seeded shops, walk-ups, houses, warehouses and vacant lots in that mix. Anything left over is fenced.
- `areas`: the park, cemetery, rail yard, tracks, mill, river, overpass and yards.
- `edges`: `exit` lets a road run on into the fog behind an unseen wall. Any other loose end gets a chained gate.
- `anchors`: extra named points. `atmosphere`: fog, sky, ambient, sun.
- `terrain`: the lie of the land, in metres above the river flats. `profile_z` is the climb from south to north as `[z, height]` points; `rise_x` is the strip over which the ground climbs from the flats in the west to that full height; `tilt_east` drops the east side; `hills` adds or digs round bumps; `ripple` is gentle unevenness. Leave `terrain` out and the town is flat. The plan stays a flat grid: streets, places and areas are still given in x and z only, and nothing else in this file changes with the heights.
- `bus`: the county bus. `route` is the loop's corners along street centre lines in driving order, `stops` the shelters it pulls in at. Shelters must stand on the kerb the bus drives along (it keeps right).
- `pockets`: places that are not on the map, built far off in the fog on their own ground: `care_home` (Birchwood House and a stretch of Corbin Road) and `bus_room` (the inside of the bus). Nobody can walk there; the game moves people in and out.

Adding a place is a data edit. A new interior template, building style or prop kind is one function in `BuildingBuilder` or `PropBuilder`; a new kind of area is one in `TownAreas`.

## Use it from the game

Load `CoreStrip.unity` additively, then look up children of the `TownAnchors` object by name. Each place gives `<id>` (where its person stands: inside for a room, at the door for a facade) and `<id>_door` (the sidewalk outside), plus any anchor name the plan gives it (`sam_home_door`, `flats_chloe_door`, `hardware_back`, ...). Rooms add `<id>_inside` and template extras such as `diner_counter` or `library_desk_front`. Also: `park`, `park_gate`, `park_court`, `park_bandstand`, `park_bench`, `cemetery`, `back_lot`, `annex_car_park`, `rail_yard` (the apron inside the yard gate), `bus` (the kerb where the bus pulls in at the Mill Street shelter), and `exit_<street>` / `end_<street>` at the ends of the map. An anchor's forward is the way a person there faces.

The NavMesh is built at the same moment, on the default Humanoid agent. Roads, sidewalks, rooms, the park, the cemetery and the small yards are walkable. Lots, the rail yard, the tracks and the mill are not.

## Doors

Every way into a room is a real door that swings open ahead of whoever walks up to it and shuts again behind them: the front of each enterable place, the Annex clinic, and the care home's wing and rooms. Openings wider than 1.42 m get a pair of leaves (the Carnegie library's pair, in `Docs/LookPass/refs/library_oakmont_carnegie.jpg`), narrower ones a single leaf hinged on the left as seen from outside. The leaf carries the opening's door picture (`door_shop`, `door_civic`, `door_flat`, `door_house_N`) on both faces, with a pull at the free edge.

- **Hang one** from any builder: `BuildingBuilder.DoorLeaf(mb, centre, yaw, width, height, mat)`, in building space, centre at the middle of the doorway on the floor and in the middle of the wall; yaw 0 for a wall facing +Z, 90 for one facing +X. It goes through `mb.Matrix` but not `mb.Warp`. Leave the opening empty in the mesh, about 0.1 m wider and 0.05 m taller than the door. In a furnished room, `r.HangDoor(x, z, yaw, width, height)`. The first door a building hangs on its front wall is its entrance. `TownGenerator.Building` turns each into a `TownDoor` (`TownDoor.Make` builds one anywhere).
- **Nobody's route changes.** Leaves are left out of the NavMesh bake, so paths run straight through. A door opens for any `DoorUser` in its doorway or heading at it (someone standing beside it does not hold it open), and swings away from them. A shut leaf is solid to the player and the camera; a moving or open one is not, so it never shoves or snags anybody. The player and every visible local carry a `DoorUser`.
- **Locked after hours.** A place's front door is locked to the player while `rooms.hours` in `daylight.json` says it is shut (the hours its lights follow); walking into it says when it opens. Locals have keys. The player's own workplace and home are never locked to them, and a locked door always opens from inside.
- **Art:** a `door` piece in the TownKit replaces the generated leaf: model it 1 m by 1 m, hinge edge on the origin, running along +X, face toward +Z.

`TownBatch.Verify` checks every door can be walked straight through and every enterable place has one.

## Hills

`TownTerrain.Height(x, z)` is the ground at any point once the town is built. Roads, sidewalks, lots, fences and the park are cut fine and laid over it. Buildings, props and anchors stay level and are set down on it, so **an anchor's y is no longer the curb height: use the anchor's own position, never a fixed y.** Cars, benches and dumpsters tilt to the slope. Under each building that can be entered the ground is levelled to the height outside its door, and blended back over 4 m, so floors meet the sidewalk. Building walls run 8 m below the floor to cover the downhill side. The generator runs a short first pass to find those rooms before it builds.

## The bus and the off-map places

`TownBus.Current` is the bus in the street. It drives the loop by itself and waits `stop_seconds` at each shelter. The simulation owns who rides, what it costs and when it runs: read `AtStop` and `NextStop`, listen to `Arrived` and `Departed`, set `Hold` to keep it at a stop, `Running` to park it, call `JumpTo(stopId)` when loading a save.

Off-map anchors start with the pocket's id and are never used by the walking code: `birchwood` (the front desk), `birchwood_door`, `_inside`, `_desk_front`, `_dayroom`, `_tv`, `_piano`, `_table`, `_window`, `_east_wing`, `_room_1` to `_room_3` (each with `_door`), `_stop`, `_bench`, `_car_park`, `_bus`; and `busroom`, `busroom_door`, `_driver`, `_fare_box`, `_seat_1` to `_seat_15`. To ride, put the player on a `busroom_seat_N` while the street bus drives, then at the far stop's door.

## Replace grey boxes with art

`Resources/TownKit.asset` is the swap point. List a prefab under a piece id and it replaces the generated piece: prop kinds (`car`, `bench`, `pole`, ...) or `place:<id>` for a hand-built building. List a material under a palette key (`brick_red`, `asphalt`, ...) to replace a generated surface.

## Check it

```
Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownBatch.Verify -townOut Logs/town
```

Builds the town, checks every anchor the layout promises is on the NavMesh and reachable from the diner, and writes screenshots, a top-down map and `verify.txt`. Exit code 0 means pass.

## Textures, signs and models

Everything here is made by scripts in `Tools/Town` and saved into `Resources/TownTextures` or `Props`. Set `NF_TOWN_TEX_OUT` to send textures to another folder, such as a scratch project.

- **Surfaces and openings** are drawn, not generated: `python Tools/Town/gen_tiles.py` writes the brick, block, asphalt, sidewalk, siding, shingle, wood and floor tiles, and every window, door and shop front. Generated photographs were tried first and looked wrong: speckled brick, cracked roads, windows that looked pasted on. Tiles are pale and colour-neutral; `TownPalette` tints them and sets their size in metres. `gen_textures.py` (ComfyUI) still makes the few organic tiles (grass, bark, gravel, dirt) and the stocked-shelf and notice-board pictures.
- **Lettering drawn by hand** (`gen_signs.py`): worn painted advertisements for blank brick walls (`ghost_N`), lit window signs (`neon_*`), chain-link, and the posters with words on them.
- **The Millrace** has its own front and room (`MillraceFront.cs`), built after two photographs listed in `Docs/LookPass/refs/refs.md`. Its glass block, tin ceiling, painted board, beer-sign windows, door and framed pictures are drawn by `python Tools/Town/gen_bar.py`. `MillraceShots.Shoot` (`-barOut <folder>`) photographs it alone, outside and in. The strip behind its steel door is walled off and empty, kept for the stair up to Hank's rooms.
- **Shop signs** are generated per business, by the sign's own words. `gen_sign_art.py` makes the shaped, pictorial sign (`signcut_<slug>`, cut out of its background) and the tall blade that hangs over the sidewalk (`signblade_<slug>`); `gen_shop_signs.py` makes a flat board (`signpic_<slug>`) as the fallback; with none of these a building gets plain lettering. A new business: add its words to those tables, generate, and look at the sheet in `Tools/Town/raw` to check the spelling.
- **Models** (`Tools/Town/props`): `props.py` lists each prop with its size, triangle budget and description and writes the asset pipeline's project file; the pipeline makes a concept picture and a mesh; `finish_props.py` (Blender) stands the mesh up, squares it, turns its front forward, pads its texture and writes `Props/<name>.fbx` and `.png`; the menu **November Forever / Town / Import Props** (`TownPropImport.ImportAll`) turns those into prefabs listed in the kit. `car_1` to `car_6` are six variants of the piece `car`. Budgets under about 1000 triangles crumple anything with legs, shelves or openings. Props the generator makes badly (trees, shrubs, pallets, the fryer, the car lift) are built from boxes in `PropBuilder` instead. Boxy furniture it crumpled into lumps (register, washer, dryer, fridge, filing cabinet, lockers, breakroom table, bus seat, drinks cooler, vending machine, water cooler, arcade cabinet) is modelled by hand in `Tools/Town/props/furniture.py`, which writes the same `Props/<name>.fbx` and `.png`; `finish_props.py` leaves those names alone.

Transparent pictures (`ghost_`, `neon_`, `signcut_`, `signblade_`, `chainlink`) use the `Town/Decal` shader through `Resources/TownDecal.mat`.

## Surface depth

Floors, walls, roads and pavement have relief: the mortar, sidewalk joints, gaps between boards and clapboard laps sit behind the face of the surface. `python Tools/Town/gen_depth.py` draws a height map (`_h`) and a normal map (`_n`) for each relief tile into `Resources/TownTextures/Depth`, from the same layout `gen_tiles.py` draws, so joints line up with the colour. `TownPalette.Relief` lists those tiles and how deep each goes in metres (keep it in step with `RELIEF` in `gen_depth.py`); any palette key on one of them gets the `Town/Surface` shader (`Resources/TownSurface.shader`), which is URP's Simple Lit with the UV pushed through the height map before lighting. `MeshBuilder` writes tangents that follow its planar UVs.

`TownPalette.Depth` switches the whole town between off, normal maps only, one-step parallax and parallax occlusion (the default, up to 12 steps, faded flat by 30 m). F7 cycles it in the game. To compare and time the modes:

```
Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownDepthShots.Shoot -depthOut Logs/depth
python Tools/Town/depth_sheet.py Logs/depth
```

Parallax is a shading trick: silhouettes and the edges of walls stay flat, and it does nothing to geometry the player can stand on.
