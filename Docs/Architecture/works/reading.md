# Reading: the works (corrugated sheds, freight houses, garages)

Family job under `Docs/playbooks/architecture.md`. Builder: `Assets/Town/Runtime/WorksBuilder.cs` (style `warehouse`). The plain shed it replaces (`BuildingBuilder.Warehouse`) stays as the fallback and the "before" (`BuildingBuilder.PlainWorks`).

**Story line.** Built for the rail and the mill between 1890 and 1950, brick first and tin after, every one cut about since by whoever rented it: arches bricked up, a roll door sawn into the old wall, a block office stuck on the front, sheets patched in a different colour.

## Where they are (town schedule, works only)

From `harlan_mills_lots.json` and the layout: 13 lot sheds along the rail side and the west end (lot_002, 011, 012, 037, 041, 042, 043, 216, 218, 220, 244, 247, 253; 10 to 25 m wide, 7 to 43 m deep, 3.7 to 7.3 m to the eaves; brick_brown, corrugated_grey, corrugated_rust), the County bus yard (`bus_depot`, siding_grey, 24 m deep), and Tri-County Freight (`warehouse`, siding_grey, 30 m deep, 9 m high, a break room you can walk into, built as a shell with a notch). Dale's (style shop) and St. Brigid's (civic) are separate jobs.

## Real buildings (pegs)

1. Pennsylvania Railroad freight station, Washington, PA (1871). Long brick shed, gable to the track, segmental-arched freight doors in a row, a wooden platform at car-floor height.
2. Lansdale Freight Station, Lansdale, PA (1903). Stone shed whose deep overhangs were torn off in the 1990s; the freight doors rotted at the sills. The time layer: what goes first is the roof edge and the doors.
3. P&LE locomotive erecting shop, McKees Rocks, PA (1903). Brick, 24 bays by 4, round-arched windows in piers, a corbelled cornice. The pier-and-arch rhythm for the brick sheds.
4. Port Ambridge building, Ambridge, PA (1903, American Bridge). Steel and concrete, glazed sawtooth roof, very long. The sawtooth top.
5. Johnsonburg paper mill, Mill Street ends (`visual-refs/07_johnsonburg-mill-ends-street.jpg`). Brick and tin side by side, sheds butted on to older brick, pipe and conveyors over the street.
6. Johnsonburg tracks and scrub (`visual-refs/10_johnsonburg-tracks-and-scrub.jpg`). Low tin sheds along the rails, rust streaks from every fixing, weeds to the wall.
7. The rail-yard target look (`visual-refs/05-rail-yard.png`): gabled corrugated sheds, rust running down from the eaves, roll doors, fog.

Photos 1 to 4 to be fetched on the PC (this container cannot reach Wikimedia) into `visual-refs/architecture/works/`.

## Measurements

- A corrugated sheet is about 0.8 m wide, 2.4 to 3 m long; a roll door 3.4 to 4.6 m wide and 3.6 to 4.6 m high; a freight-house arch 3 to 3.6 m wide.
- Eaves 4 to 9 m; gable pitch on tin sheds 12 to 20 degrees (rise a quarter to a third of the half-span), on brick 25 to 30 degrees.
- Brick piers 0.5 m wide, 10 to 15 cm proud; a corbelled band two courses deep at the eaves, 15 to 20 cm out.
- A monitor clerestory is a quarter to a third of the span wide and about a metre of glass high.
- A block office: 3.4 to 5 m wide, one storey (3 to 3.6 m), flat tar roof, aluminium window, steel door.

## Anatomy, bottom to top

Stands on a concrete base course (brick) or a 0.6 m concrete kick wall (tin) that the sheets stop on. Ground floor: one or more big doors, a steel man door with a light over it, and on brick sheds tall windows between piers. Above: high strip windows on tin, the corbel band on brick. Top: a gable to the street (the usual), a monitor, a sawtooth, a barrel (a 1940s quonset), a mono-pitch with a false front, or a flat roof behind a stepped brick parapet.

## Depth list (from the main wall face)

| Element | Built |
| --- | --- |
| Windows set back | 17 cm (glass), 12 cm (plywood), bricked infill 5 cm |
| Big doors set back | 14 to 17 cm; a sliding door hangs 6 to 12 cm proud on its track |
| Man door | 12 cm back, jambs 3.5 cm proud, a lintel 5 cm proud, on tin a canopy 65 cm out |
| Arch headers over brick openings | 4 cm proud, rising 16 to 32 cm at the crown |
| Piers | 12 cm |
| Corbel band | 14 then 20 cm |
| Base course / kick wall | 5 to 7 cm |
| Roll-door hood | 35 cm |
| Eaves and verges | 15 cm brick, 35 cm tin |
| Parapet coping | 7 cm |
| Block office | stands 3.2 to 5 m forward of the shed, on a concrete apron |

## The four sides

Front: the dress. Sides: blank but for a few high windows (most bays left blank; some boarded or bricked), piers on brick, a patched sheet on tin, a ghost sign on one brick side. Back: a shut steel door and perhaps one roll door, nothing else. The lean-to and stock stay with `WorksFront` (TownWild).

## Time layers

Original openings; arches bricked up (a different brick, set back); a modern roll door cut into an old arch, with a steel lintel and yellow bollards; boarded windows and a boarded door where a roll door was (its hood still up); tin sheets replaced in the other colour; the block office added in the sixties.

## Attachments

Gutters and a downpipe at the front corners (gable tops), a scupper and downpipe (parapet), caged wall lights over each man door, roof vents and a stove flue or a brick boiler chimney, a louvred vent in the gable.

## How it meets the ground

Base course or kick wall, the apron in front of an office, bollards at the roll doors, the dock (`WorksFront`) against the shed's own front.

## What the seed changes, and what never does

Changes: the top; the big doors' kind; the windows' state; the office and apron; the age marks. Never: the doors and the footprint, a base at the foot, something against the sky, a blank back, sides plainer than the front.

## Budget

600 to 2,500 triangles. Measured by `TownWorksSheet.Shoot` (`works.txt`).
