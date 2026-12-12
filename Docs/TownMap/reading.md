# Reading: three real mill towns, measured

Step 2 of `Docs/playbooks/town-map.md`. Towns: **Johnsonburg PA**, **Tyrone PA**, **Westernport MD with Luke and Piedmont**. Measured from OpenStreetMap extracts (2.6 km boxes, `pegs-raw/<town>/osm.json`) with the script approach in `Docs/Town/plan_town.py`'s units (metres), and by eye and ruler on the 0.22 m per pixel aerials. Tyrone has 2,159 mapped buildings, so building and lot numbers lean on Tyrone; alley numbers lean on Johnsonburg, where alleys are mapped.

## Numbers

| Thing | Johnsonburg | Tyrone | Westernport | Harlan Mills v2 |
| --- | --- | --- | --- | --- |
| Block, long side (street centre to street centre) | median 142 m (93 to 168) | median 136 m (84 to 179) | median 140 m (95 to 261) | 104 to 126 m |
| Block, short side between streets | median 93 m | median 66 m (47 to 129) | median 84 m | 98 to 110 m, 85 in the Core |
| Street to mid-block alley | 46 to 51 m, very regular | median 63 m | 35 to 89 m | 44 to 55 m |
| Alley width (aerial) | 3.5 to 5 m, unpaved or patched | 4 to 6 m | 4 m | 3.5 to 5 m |
| House footprint | about 8 by 12 m (aerial) | short side median 8 m (6 to 12), long side median 14 m (8 to 20) | 9 by 13 m | 8 to 11 by 9 to 13 m |
| House lot width (centre to centre of neighbours) | 10 to 12 m (aerial) | median 12 m, tight end 8 m, loose end 22 m | median 18 m | Flats 8 to 11.5, east Flats 10 to 13.5, Core side streets 9 to 13, Ridge 15 to 22 |
| House front from the kerb | 3 to 6 m | house centre is 17 m from the street centre line, so about 4 m of front yard | 3 to 5 m | 2 to 5.5 m; 6 to 10 m on the Ridge |
| Gap between houses | 2 to 4 m | 2 to 5 m | 3 to 8 m | 1.6 to 6 m |
| Built share of a housing block | about 30 percent (aerial) | median 27 percent (12 to 37) | lower | 24 percent on lived-in house lots (house, porch, addition, garage) |
| Main-street building | 6 to 9 m wide, 20 to 30 m deep, touching | 6 to 12 m wide, 18 to 35 m deep | 7 to 10 m wide | lots 5.5 to 9.5 m wide; depth is the architecture thread's call |
| Grid bearings in one town | 2 (0 and 42 degrees) plus valley roads | 4 (72, 81, 51, 63 degrees) | 2 plus river roads | 5: the company grid (0 and 90 degrees); the 1926 addition squared to the turnpike, not the grid (Lowell 4 degrees off north, its cross streets 3.5 degrees off east); Depot Road (3 to 17 degrees, bending with the river); the turnpike (79 to 84 degrees); the Ridge on contours. West Furnace Street swings 20 degrees to reach Depot Road |

## The joins

- **Johnsonburg:** the main grid is one pocket between the river and a hillside. A diagonal street along the tracks cuts across its west edge, leaving wedge-shaped blocks and a row of identical company houses set to the diagonal, not the grid. Streets on the east end at the foot of the slope with no turning circle.
- **Tyrone:** four grids at different bearings meet along the river and the railway. Where two meet there are triangles used for a gas station, a car park, a monument. Streets stop at the tracks; only three cross.
- **Westernport:** the river road is the spine and curves with the river; side streets climb the hill at right angles to it and give out, some turning into public steps (OSM has six stairways).

**Taken into the plan:** Depot Road as the diagonal older than the grid, with wedge lots along it; Tanner and Ash stopping at the railway fence; the 8 m offset of the 1920s addition at Pell; Ridge streets on the contours; steps from the park up to Ridge Avenue.

## The gaps

- Loss is not even. In all three the main street has paved gaps (car parks where buildings stood), while housing gaps cluster at the edges and next to the works.
- Tyrone's downtown: about one lot in five is surface parking; the neighbours' blank side walls face it.
- In Johnsonburg's housing blocks a missing house leaves a mown or overgrown lot that the neighbour has annexed: a garden, a parked boat, a second garage.
- Between tracks and river everything is yard, sheds or scrub: no housing.

**Taken into the plan:** Mill Street's gaps are paved and parked on; Flats gaps are side gardens, rubble or grass; the emptiest ground is the far south-east, furthest from the works that are left and the newest and cheapest houses; the rail edge is yards and sheds only.

## Trees

- Street trees: only on the better residential streets and the main street's later "improvement" plantings, 9 to 15 m apart, with many gaps. Workers' streets have none.
- Yard trees: one large tree in perhaps one yard in three; more in back yards than front.
- Wild growth: a continuous ragged strip along every track, river bank and unused fence line.
- Hills: solid woodland starts abruptly at the last back fence.

## What ends the view

- Along the main street: the mill (Johnsonburg), a church tower (Westernport), the hill (all three).
- Along cross streets: wooded hillside straight ahead, or the railway embankment.
- Nowhere does a street run out to an open horizon.

## The one thing from the pegs not on the playbook's menu

**Alley houses.** In Johnsonburg about one alley lot in five carries a small house that faces the alley, not a street. They are the cheapest addresses in town and the most private. Harlan Mills now has them: an `alley_house` item on the back of nine deep lots. `plan_town.py` fails if there are fewer than four.

## What the reading changed in the plan

- House lots widened from the first draft's 7 to 9 m to 8 to 11.5 m in the Flats and 10 to 13.5 m in the east Flats.
- Front yards deepened to 2 to 5.5 m.
- Garages on the alley made more common than sheds.
- Mill Street gaps changed from fenced grass to paved parking.
- Alley houses added.
- After the first evaluation: built share raised from 19 to 24 percent on lived-in lots (deeper houses, porches, rear additions, more alley garages), which is the middle of the measured 12 to 37.
- After the first evaluation: one house in three is turned a few degrees off its street (59 of them), as the aerials show wherever a house was squared to its own lot line.
- After the first evaluation: no street view runs to an open horizon. South down Garrow, Court and Pell now ends on the tannery chimney, the waterworks and the salt dome, with the old branch embankment and Tanner Hill behind them, as "What ends the view" above says it must.
- One thing kept against the reading: Harlan Mills' blocks are shorter on the long side (104 to 126 m against 136 to 142 m). The street positions are fixed by the walk times the locals' schedules depend on. This is the one range broken, for that reason.
- After the second evaluation: nothing is placed to fill space. Yard things sit within 12 m of the back door, on the alley or against a fence; wild growth comes in clumps along lot lines; dumping is at alley mouths. Peg 04 shows exactly this: lawn, a few things by the house, a garage on the alley. A lot whose middle is open by more than 10 m says what that ground is (`open_ground`).
- After the second evaluation: house long sides spread to 8 to 19 m (one in five has been built on behind), and one house in four stands 1.5 to 3.5 m further back than its neighbours.
- After the second evaluation: the Garrow Street cottage lots are cut to about 35 m by a back lane (Cinder Lane), as measured (25 to 36 m).
