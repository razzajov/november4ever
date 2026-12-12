# Harlan Mills: what the map has to do

Step 1 of `Docs/playbooks/town-map.md`. Written from the 43 locals' schedules in `Assets/StreamingAssets/Data/locals/`, before any geography.

## The most travelled trips

Counted from every schedule change of place in a normal day, both directions together.

| # | Trip | Who | When |
| --- | --- | --- | --- |
| 1 | Lamplight to Kessler's | Chloe, Jonah, Marcus | 07:15 to 18:00, all day |
| 2 | Lamplight to the Wash-O-Mat | Chloe, Elena, Hana, Rick, Tess | 06:15, 14:30, 18:00 |
| 3 | Lamplight to the yard gate | Devon, Ed, Kyle, Marcus | 05:35 to 05:40, back at 14:00 |
| 4 | Lamplight to the library | Andre, Evelyn, Kyle, Nadia, Tess | 09:30 to 15:00 |
| 5 | Kessler's to the Kessler house on Pell | Arnie, Jonah | four times a day, last at 22:30 |
| 6 | Wash-O-Mat to the library | Cody, Dani, Elena, Tasha, Wes | 17:00 |
| 7 | The shelter to Birchwood House (bus) | Deb, Dani | 07:00 home, 21:40 out |
| 8 | Sunny's to the park | Hana, Ingrid, Luis, Wes | 07:30, 15:30, 18:00 |
| 9 | Dale's to the Lamplight | Dale | four times a day |
| 10 | Garrow Street flats to the Wash-O-Mat and the Lamplight | Tyler, Deb, Cody | 05:20, 15:00, 18:30 |

Also every day: Sam home to the depot (05:45, 22:45); Father Manny between the church and the parish house; Ken from the Ishida house to the park three times; Alicia between the Court Street house, the mill gates and the Millrace at night; the bar's crowd from the yard at 14:00 and 22:00.

**What this says:** the Lamplight is the centre of gravity. Nine of the ten trips touch the Core Strip. The two daily tides are the **yard men walking east up Mill Street at dawn** and back west at 14:00, and the **night aides** going out by bus at 21:40 and back at 07:00. The map must make the Core Strip the node everything passes through, and give the rail edge and the Flats their own way into it.

## Meetings the game wants

- **By accident, on the public spine:** anyone on Mill Street between the Lamplight and the library. Most of the town passes the bench and the shelter.
- **At the change of shift:** the yard men and Tyler at the Lamplight door at 05:30 and 14:00; Deb and Dani coming off the 07:00 bus as Tyler goes to work.
- **Where people can avoid each other:** the Flats need a back way between home and Mill Street that does not pass the Lamplight window: an alley. Nadia's run to the mill gates should have a choice of the street or the tracks.
- **Private conversations:** behind the Lamplight (Tyler's smoke breaks), under the bypass (Wes), the river bank below the weir, the park after dark, the ridge lookout.

## Size in minutes

The plan today is right and stays: **about 10 minutes** across (mill gates to the last streetlight 7.4 min, salvage gate to the ridge lookout 11.6 min), and almost every daily trip under 4 minutes. The redesign keeps every named walk within 15 percent. Alleys may make some trips shorter by the back way; the street route keeps the old time.

## The privacy ladder

| Rung | Core | Flats | Rail edge | Ridge |
| --- | --- | --- | --- | --- |
| Public | Mill Street, the shelter, the bench | Tanner and Ash Streets, Sunny's | Mill Street at the crossing, the yard gate | Linden Street, the park, the church steps |
| Half public | Shop doorways, the Wash-O-Mat, the Lamplight counter | Front steps and stoops | The Millrace, Dale's forecourt | Porches |
| Back | Lamplight Alley behind Mill Street: bins, back doors, staff smoking | Named back alleys: yards, wash lines, garages | The coal yard, the depot apron | Carriage lanes behind the big houses |
| Hidden | The back lot with the dead Corolla | The empty south-east blocks; the bottoms below Furnace Street | Under the bypass; the river bank; the flood plain | The woods above Ridge Avenue; the lookout |

## The trips, traced

Step 11. `plan_town.py` traces each of the ten trips (and Nadia's run, and one Ridge walk) twice and writes them to `Docs/Town/walk_times.txt` and to `trips` in `harlan_mills.json`: the public way by street, and the back way, which leaves by the back door where there is one and keeps off the built stretch of Mill Street. Each leg of a back way says who can see you on it.

| Trip | Public way | Back way |
| --- | --- | --- |
| Lamplight to Kessler's | 84 m on Mill Street | 159 m: kitchen door, Lamplight Alley, Kessler Alley, Kessler's back room |
| Lamplight to the Wash-O-Mat | 28 m | 103 m by the two back doors and the alley |
| Lamplight to the yard gate | 284 m: Mill Street, Depot Road | 292 m: the alley, Garrow Street, the hole in Voss's fence, across the dead coal yard |
| Lamplight to the library | 86 m | 209 m: the alley, Court Street, the passage behind the S&L, the library's staff door. Never on Mill Street |
| Kessler's to the Kessler house | 114 m | 189 m: Kessler Alley and round by Alder Road |
| Wash-O-Mat to the library | 58 m | 106 m: across at Court Street, the passage behind the S&L, the staff door |
| The shelter to Birchwood House | by bus | none: they wait in full view of the Lamplight's window |
| Sunny's to the park | 382 m up Court Street | 409 m: Water Alley, the children's cut through the Annex block, Annex Alley, then Court Street |
| Dale's to the Lamplight | 284 m | 292 m by the coal yard |
| Garrow Street flats to the Wash-O-Mat | 72 m | 147 m: the back stair, the back lot, the alley |
| Nadia's run to the mill gates | 453 m | 528 m by the alleys; or the long way by Tanner Street, the footbridge, the hole in the mill fence and the old siding |
| Harlan House to the overlook | 132 m on Ridge Avenue | 188 m: Tower Lane, the water tower, the woods path |

The privacy ladder above is also in the data (`privacy_ladder`), each rung naming streets, alleys, paths and areas that exist; the plan fails if a rung is empty or names something that is not there.
