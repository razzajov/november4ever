# Town

The street is generated from data when the scene starts. The scene `Scenes/CoreStrip.unity` holds one object, `Town`, and no geometry.

## Change the street

Edit `Assets/StreamingAssets/Data/town/core_strip.json` and press play. Same file and seed always give the same street.

- `street`: length, road and sidewalk widths, how far it visibly runs on into the fog.
- `places`: named buildings and sidewalk spots. `x` is metres along the street (west negative), `side` is `north` (+Z) or `south`. `enterable` gives a real room; `interior` picks its template (`diner`, `library`, `empty`). `doors` adds extra doors with their own anchor names.
- `fill`: empty frontage is filled with seeded facade buildings, alleys and vacant lots, plus poles, wires, streetlights, parked cars and clutter.
- `anchors`: extra named points.
- `atmosphere`: fog, sky, ambient, sun.

Adding a place is a data edit. Adding a new interior template or prop kind is one function in `BuildingBuilder` or `PropBuilder`.

## Use it from the game

Load `CoreStrip.unity` additively, then look up children of the `TownAnchors` object by name. Each place gives `<id>` (where its person stands: inside for a room, at the door for a facade) and `<id>_door` (the sidewalk outside). Rooms add `<id>_inside` and template extras such as `diner_counter` or `library_desk_front`. An anchor's forward is the way a person there faces.

The NavMesh is built at the same moment, on the default Humanoid agent. Road, sidewalks and rooms are walkable. Invisible walls close both ends of the street.

`TownRoot.WorldFile` can point at the simulation's world file so its street size and place positions override this layout by id. It is off by default.

## Replace grey boxes with art

`Resources/TownKit.asset` is the swap point. List a prefab under a piece id and it replaces the generated piece: prop kinds (`car`, `bench`, `pole`, ...) or `place:<id>` for a hand-built building. List a material under a palette key (`brick_red`, `asphalt`, ...) to replace a generated surface.

## Check it

```
Unity -batchmode -projectPath . -executeMethod NovemberForever.Town.Editor.TownBatch.Verify -townOut Logs/town
```

Builds the street, checks every required anchor is on the NavMesh and reachable from the diner, and writes screenshots and `verify.txt`. Exit code 0 means pass.

## Textures

Surfaces are 256 px tiles in `Resources/TownTextures/<kind>.png`, generated with ComfyUI by `python Tools/Town/gen_textures.py` (ComfyUI must be running; `--force <kind>` regenerates one, `--process` only refits the raws). Each is a light, colour-neutral tile; the palette tint in `TownPalette` sets the colour, so one brick image serves every brick wall. A kind with no file falls back to the texture drawn in code by `TownTextures`.

