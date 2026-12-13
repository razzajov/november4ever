"""Harlan Mills town plan: one source for the layout JSON, the top-down map and the walk-time check.

Run:  python plan_town.py
Writes next to it: harlan_mills.json, harlan_mills_map.png, walk_times.txt, plus the review pictures in review/.
Needs: pip install pillow shapely numpy

Grid: metres, x east, z north, Mill Street's built centre at 0,0 running along x.
A street is a polyline (`points`). Its `axis` is the direction it mostly runs: "x" for east-west, "z" for
north-south. A place's `at` is the world coordinate along that axis (x on an east-west street, z on a
north-south one), so places keep their old numbers when a street bends.

The plan has three parts:
  plan_town.py   the town: water, works, hill, streets, named places, edges, walks and checks (this file)
  plan_backs.py  what fills the blocks: alleys, lots, buildings, backs, gaps, trees and ground
  plan_draw.py   the map and the review pictures

How the town is shaped, in the order it happened (see harlan-mills-town-plan.md for the history):
  1. The water. The Corbin River runs south down the west side and bows east where a rock ledge made a fall.
  2. The works. Harlan dammed the ledge; the paper mill took the same spot. The railway followed the river,
     and Depot Road, the old wagon road to the dam, follows both. Mill Street runs from the mill gate east.
  3. The hill. The ground climbs north from Mill Street to a wooded ridge. Below Linden Street the company's
     grid holds; above it the streets follow the contours.
  4. Then two thirds of the people left. The gaps cluster where the poorest housing was: the south-east.
"""
import heapq
import json
import math
import os
import sys

from shapely.geometry import LineString, Point, Polygon
from shapely.ops import unary_union

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
WALK = 1.4  # m/s, an unhurried adult walk

# ---------------------------------------------------------------- districts
# Outlines are loose: they say whose rules apply, not where the kerbs are.

DISTRICTS = [
    {"id": "core", "name": "Core Strip", "outline": [[-110, -45], [110, -45], [112, 128], [-110, 128]],
     "look": "Two- and three-storey brick shopfronts with flats above, half of them dark. Awnings, painted signs, the bus shelter.",
     "laid_out": "1880s to 1900s, lot by lot. Small, uneven frontages; no two the same.",
     "filler": {"shops": 0.45, "vacant_shops": 0.25, "tenements": 0.15, "houses": 0.05, "vacant_lots": 0.10}},
    {"id": "flats", "name": "Low-Rent Flats", "outline": [[-110, -45], [110, -45], [110, -8], [300, -8], [300, -400], [-110, -400]],
     "look": "Company doubles in rows with a few three-storey brick walk-ups among them, basement windows at the sidewalk, chain-link, a corner market on every other block.",
     "laid_out": "West of Pell in one summer by the company surveyor: the only true grid in town. East of Pell a 1920s addition, set out 8 m off.",
     "filler": {"tenements": 0.55, "houses": 0.15, "shops": 0.10, "vacant_shops": 0.05, "vacant_lots": 0.15}},
    {"id": "rail", "name": "Rail and Industrial Edge", "outline": [[-700, -560], [-110, -560], [-110, 250], [-700, 250]],
     "look": "Corrugated sheds, loading docks, razor wire, the rail yard, the overpass and the mill's stack over everything.",
     "laid_out": "Never laid out. Parcels taken as the works needed them, along the river, the tracks and Depot Road.",
     "filler": {"warehouses": 0.50, "vacant_lots": 0.30, "shops": 0.10, "houses": 0.10}},
    {"id": "ridge", "name": "North Ridge and Park", "outline": [[-700, 250], [-110, 250], [-110, 128], [112, 128], [112, -8], [300, -8], [330, 420], [-700, 420]],
     "look": "Older timber Victorians with porches, bare maples and oaks, the park, the church and the woods at the top.",
     "laid_out": "1890s onward, one house at a time, following the contours.",
     "filler": {"houses": 0.85, "vacant_lots": 0.05, "shops": 0.05, "tenements": 0.05}},
]

# ---------------------------------------------------------------- streets
# road_width is kerb to kerb, sidewalk_width is each side. `why` is the story line for every bend and break.

STREETS = [
    {"id": "mill_west", "name": "Mill Street", "district": "rail", "axis": "x",
     "points": [[-104, 0], [-258, 0], [-326, -9.5]], "road_width": 8, "sidewalk_width": 2.5, "layer": "L2",
     "why": "Mill Street was laid from the mill gate. West of the crossing it bends 8 degrees to meet the gate square, so from anywhere on the Core Strip the stack stands dead centre at the end of the street."},
    {"id": "mill", "name": "Mill Street", "district": "core", "axis": "x", "points": [[-104, 0], [104, 0]], "road_width": 8, "sidewalk_width": 3.5,
     "layer": "L2", "why": "Laid dead straight from the mill gate in 1886 so that the stack stands at the end of it. The company wanted every shopkeeper to look up and see who paid them.",
     "note": "The built Core Strip. Positions on it are unchanged."},
    {"id": "mill_east", "name": "Mill Street", "district": "flats", "axis": "x", "points": [[104, 0], [168, 0], [230, 6]], "road_width": 8, "sidewalk_width": 2.5, "layer": "L1",
     "why": "East of Pell, Mill Street stops being the company's street and takes the line of the old Corbin turnpike, which was there first."},
    {"id": "corbin_road", "name": "Corbin Road", "district": "flats", "axis": "x", "points": [[230, 6], [300, 20], [380, 34]], "road_width": 7, "sidewalk_width": 0, "layer": "L1",
     "why": "The county turnpike is older than the town. It leaves at its own angle, climbing east up the valley of Tanner Run.",
     "note": "Gravel shoulders, no sidewalk. The built map ends by the last streetlight. The county road runs on: Birchwood House at about 3.8 km, the town line just past it, Corbin Falls 40 minutes by bus."},
    {"id": "garrow", "name": "Garrow Street", "district": "flats", "axis": "z", "points": [["@ridge", -104], [-104, -330]], "road_width": 7, "sidewalk_width": 2.5, "layer": "L3",
     "why": "The surveyor's west line, set on St. Brigid's door: straight from the steeple at the top to the school at the bottom."},
    {"id": "court", "name": "Court Street", "district": "core", "axis": "z", "points": [[2, 170], [2, -330]], "road_width": 7, "sidewalk_width": 3, "layer": "L3",
     "why": "The stem of the T: from the Flats up across Mill Street to the war memorial at the park gate."},
    {"id": "pell", "name": "Pell Street", "district": "flats", "axis": "z", "points": [[104, 0], [104, -338]], "road_width": 7, "sidewalk_width": 2.5, "layer": "L3",
     "why": "The surveyor's east line, set on the high point of the ridge where the water tower was later built. Everything east of it came a generation later.",
     "note": "Runs downhill south from Mill Street. Its top, by Mill, is where the Marshes, the Kesslers, the Ameses and Ruth Okafor live."},
    {"id": "alder", "name": "Alder Road", "district": "ridge", "axis": "z", "points": [[104, 0], [104, 100], ["@ridge", 132]], "road_width": 7, "sidewalk_width": 2.5, "layer": "L4",
     "why": "Pell's line carried up the hill as far as the old farm gate, then the farm lane's slant to the top. Rick sold his house on it after the divorce."},
    {"id": "lowell", "name": "Lowell Street", "district": "flats", "axis": "z", "points": [[230, 6], [254, -338]], "road_width": 7, "sidewalk_width": 2, "layer": "L5",
     "why": "The east line of the 1920s addition, which was squared to the turnpike and not to the company grid, so it leans four degrees. Past it the town was going to grow, and never did: only kerb stubs point into the field."},
    {"id": "depot", "name": "Depot Road", "district": "rail", "axis": "z",
     "points": [[-236, 252], [-222, 150], [-215, 60], [-214, 0], [-217, -60], [-226, -130], [-248, -220], [-270, -292]],
     "road_width": 7, "sidewalk_width": 1.5, "layer": "L1",
     "why": "The wagon road to Harlan's dam, older than every street it crosses. It follows the river and the railway, not the grid, and the grid meets it at odd angles."},
    {"id": "ridge", "name": "Ridge Avenue", "district": "ridge", "axis": "x",
     "points": [[-160, 258], [-120, 272], [-60, 284], [30, 290], [100, 287], [150, 281], [190, 272], [242, 260]], "road_width": 7, "sidewalk_width": 3, "layer": "L4",
     "why": "Follows the contour along the shoulder of the ridge, so it never quite meets the grid streets square."},
    {"id": "linden", "name": "Linden Street", "district": "ridge", "axis": "x", "points": [[-104, 170], ["@alder", 170]], "road_width": 7, "sidewalk_width": 3, "layer": "L3",
     "why": "The last street of the grid. North of it the hill wins."},
    {"id": "spring", "name": "Spring Street", "district": "core", "axis": "x", "points": [[-104, 88], [104, 88]], "road_width": 6.5, "sidewalk_width": 2, "layer": "L3",
     "why": "Cut through in 1902 when the Core filled up, along the line of the spring that fed the first houses. Halves the deep blocks between Mill and Linden."},
    {"id": "orchard", "name": "Orchard Street", "district": "ridge", "axis": "x",
     "points": [[104, 52], [160, 60], [214, 62], [250, 45], ["@corbin_road", 268]], "road_width": 6.5, "sidewalk_width": 2, "layer": "L4",
     "why": "Laid over the Harlan family's orchard after 1900. It curls round the slope and drops back to Corbin Road."},
    {"id": "laurel", "name": "Laurel Street", "district": "ridge", "axis": "x",
     "points": [["@alder", 185], [175, 196], [222, 214], [242, 260]], "road_width": 6.5, "sidewalk_width": 2, "layer": "L4",
     "why": "The managers' street. It follows the contour round the shoulder of the hill to meet Ridge Avenue at the top."},
    {"id": "hill_lane", "name": "Kraus Lane", "district": "ridge", "axis": "z",
     "points": [[242, 260], [258, 200], [264, 130], [250, 45]], "road_width": 4.5, "sidewalk_width": 0, "layer": "L1", "surface": "gravel",
     "why": "The farm track down to the Kraus farm, older than the streets either side of it. Gravel, no kerbs: the edge of the town on the hill."},
    {"id": "tanner", "name": "Tanner Street", "district": "flats", "axis": "x", "points": [["@depot", -113], [-104, -120], [104, -120]], "road_width": 7, "sidewalk_width": 2.5, "layer": "L3",
     "why": "West of Garrow it keeps the line of the cart track to the freight sheds, which was there before the grid, so it kinks at Garrow. Stops dead at the railway fence. The footbridge carries it over the tracks to the old mill siding. Named for the tannery that stood on Tanner Run."},
    {"id": "tanner_east", "name": "Tanner Street", "district": "flats", "axis": "x", "points": [[104, -128], ["@lowell", -119]], "road_width": 7, "sidewalk_width": 2.5,
     "layer": "L5", "why": "The 1920s addition was set out from a different stake and squared to the turnpike: Tanner jogs 8 m where it crosses Pell and then runs four degrees off, so the blocks east of Pell are wedges."},
    {"id": "ash", "name": "Ash Street", "district": "flats", "axis": "x", "points": [["@depot", -238], [-104, -230], [104, -230]], "road_width": 7, "sidewalk_width": 2.5, "layer": "L3",
     "why": "Like Tanner, it kinks at Garrow onto an older track down to the coal sidings. Stops at the railway fence. There is a gap in the fence and a worn path across the tracks to the flood plain."},
    {"id": "ash_east", "name": "Ash Street", "district": "flats", "axis": "x", "points": [[104, -238], ["@lowell", -229]], "road_width": 7, "sidewalk_width": 2.5,
     "layer": "L5", "why": "Jogs 8 m at Pell like Tanner, and runs at the addition's own bearing."},
    {"id": "furnace", "name": "Furnace Street", "district": "flats", "axis": "x", "points": [["@depot", -284], [-190, -312], [-104, -330], [104, -330]], "road_width": 6, "sidewalk_width": 2,
     "layer": "L3", "why": "The last street the surveyor could fit above the wet ground. West of Garrow it gives up the grid and follows the edge of the bottoms round to Depot Road. Named for the mill's boiler ash that was tipped here to make it."},
    {"id": "furnace_east", "name": "Furnace Street", "district": "flats", "axis": "x", "points": [[104, -338], ["@lowell", -329]], "road_width": 6, "sidewalk_width": 2,
     "layer": "L5", "why": "The emptiest street in town. Kerbs, hydrants and two streetlights for houses that are mostly gone."},
    {"id": "tower_lane", "name": "Tower Lane", "district": "ridge", "axis": "z", "points": [["@ridge", 100], [106, 326]], "road_width": 4, "sidewalk_width": 0, "layer": "L4",
     "why": "Gravel lane from Ridge Avenue up through the woods to the water tower, on Pell Street's line, so the tower closes the view north up Pell and Alder.",
     "surface": "gravel"},
]

EDGES = [
    {"street": "corbin_road", "at": [380, 34], "kind": "exit", "what": "The last streetlight, then Corbin Road running out between scrub fields and a line of pylons into the fog. Walking on goes out the county road: Birchwood House, then the town line sign (leaving), then Corbin Falls. Handle the walk as a fade with time passing, with a choice of where to stop."},
    {"street": "depot", "at": [-236, 252], "kind": "exit", "what": "The Route 9 on-ramp up the embankment to the bypass. On foot it is the hard shoulder and a thumb out: leaving."},
    {"street": "mill_west", "at": [-326, -9.5], "kind": "dead_end", "what": "The chained gates of the paper mill in their little square. The stack behind them, dead on the street's line."},
    {"street": "depot", "at": [-270, -292], "kind": "dead_end", "what": "Pruitt Salvage's gate and fence, and past it the flood plain."},
    {"street": "tanner", "at": ["@depot", -120], "kind": "dead_end", "what": "The railway fence. The footbridge climbs over the tracks."},
    {"street": "ash", "at": ["@depot", -230], "kind": "dead_end", "what": "The railway fence, with a gap and a worn path over the tracks to the flood plain."},
    {"street": "furnace", "at": [-104, -330], "kind": "edge", "what": "South edge: the ground drops to the bottoms and Tanner Run's ditch; beyond it the old branch line's embankment and the wooded south side of the valley."},
    {"street": "lowell", "at": [254, -338], "kind": "edge", "what": "South-east corner. The street peters out into meadow and the line of pylons."},
    {"street": "ridge", "at": [-160, 258], "kind": "edge", "what": "West end of Ridge Avenue: it turns into a dirt track into the woods, under the Route 9 embankment."},
    {"street": "tower_lane", "at": [106, 326], "kind": "dead_end", "what": "The water tower's fence in its clearing in the woods."},
    {"area": "mainline", "at": [-330, 520], "kind": "exit_hidden", "what": "The tracks north and south out of town. Walking them, or a freight out of the yard, is a dangerous way out (design question)."},
]

# ---------------------------------------------------------------- places
# kind: building (fronts a street), spot (a point on a sidewalk) or area (an open outline, below).
# interior: a tier-1 public hub template. home: a tier-2 home shell. Neither means facade only.
# Keep ids: diner, library, laundromat, bench, bus_stop, flats_tyler, flats_elena, hardware, annex, player_home_door.

P = []


def place(**kw):
    kw.setdefault("kind", "building")
    kw.setdefault("public", False)
    kw.setdefault("enterable", False)
    P.append(kw)


# Core Strip (Mill Street positions exactly as built today)
place(id="flats_tyler", name="Garrow Street flats", district="core", street="mill", at=-86, side="north", frontage=16, depth=12, storeys=3,
      home="tenement_two_bed", residents=["Tyler Brandt", "Deb Brandt", "Cody Brandt"], anchor="flats_tyler_door",
      note="Brick walk-up on the corner of Garrow and Mill. The Corolla sits dead in the back lot. Hallway light out since September.")
place(id="diner", name="Lamplight Diner", district="core", street="mill", at=-42, side="north", frontage=16, depth=10, storeys=2,
      enterable=True, public=True, interior="diner", hours="05:30-21:00, shut Mondays. Rick unlocks at 04:45 for the rail yard men.",
      staff=["Rick Kowalczyk (manager)", "Tyler (fryer, 06:00-14:00)", "Riley (dishwasher)"],
      doors=[{"anchor": "rick_home_door", "offset": 6.5, "what": "Street door and stair to Rick's one-bedroom over the diner"}],
      home="tenement_one_bed", residents=["Rick Kowalczyk (upstairs)"],
      note="Owned by Glen Lowry in the city. Needs a second storey for Rick's flat (built today as one storey). An alley behind it.")
place(id="laundromat", name="Wash-O-Mat", district="core", street="mill", at=-14, side="north", frontage=12, depth=10, storeys=2,
      enterable=True, public=True, interior="laundromat", hours="06:00-23:00 daily, unattended", anchor="laundromat_door",
      doors=[{"anchor": "player_home_door", "offset": 4.2, "what": "Stair door to the room above (Riley)"}], home="room_above_shop", residents=["Riley (upstairs)"],
      note="Change machine Marcus fixes with a butter knife. One washer eats quarters.")
place(id="bus_stop", name="Mill Street bus shelter", district="core", street="mill", at=14, side="north", kind="spot", prop="bus_shelter", public=True,
      note="Across from the library, so people also call it the library shelter. Main stop of the loop, Sam's layover, and where the Corbin Falls runs and the 21:40 leave.")
place(id="hardware", name="Kessler's Hardware", district="core", street="mill", at=42, side="north", frontage=14, depth=12, storeys=2,
      enterable=True, public=True, interior="hardware", hours="Mon-Sat 08:00-17:30", staff=["Jonah Kessler", "Arnie Kessler (counts the drawer at 08:30)"],
      anchor="hardware_door", extra_anchors=["hardware_back (back room, Jonah's guitar 19:00-22:30, not public)"],
      doors=[{"anchor": "flats_chloe_door", "offset": -6.0, "what": "Stairs round the back to Chloe's one-bedroom over the shop"}],
      home="tenement_one_bed", residents=["Chloe Ames (upstairs, rents from the Kesslers)"])
place(id="sam_house", name="Whitlow's (downstairs)", district="core", street="mill", at=62, side="north", frontage=10, depth=10, storeys=2,
      home="small_house", residents=["Sam Whitlow (downstairs half)"], anchor="sam_home_door",
      note="Two-family frame house past Kessler's. Radio always on.")
place(id="annex", name="Corbin County Annex", district="core", street="mill", at=-30, side="south", frontage=18, depth=12, storeys=2,
      enterable=True, public=True, interior="annex", hours="Counter Mon-Fri 08:30-16:30 (Chloe 08:15-17:00). Clinic room two afternoons a week.",
      staff=["Chloe Ames (clerk)", "a county nurse on clinic days", "the probation officer every other Thursday 08:30"],
      anchor="annex_door", note="Car park on its west side (annex_door). Registration, tax, permits, filings, assistance forms; the clinic room (Walt, Deb); probation (Nadia); the county board meets upstairs (day 9). Folds into Corbin Falls at the end of February.")
place(id="savings_loan", name="Harlan Mills Savings and Loan", district="core", street="mill", at=20, side="south", frontage=14, depth=12, storeys=2,
      public=True, hours="Mon-Fri 09:00-16:00", note="Stone front, brass doors. Rick's bank meeting on day 5. Facade unless a scene needs the lobby.")
place(id="library", name="Harlan Mills Public Library", district="core", street="mill", at=44, side="south", frontage=18, depth=12, storeys=1,
      enterable=True, public=True, interior="library", hours="Mon-Sat 09:00-17:00 (three days a week from January, per the county letter)",
      staff=["Elena Marsh (assistant, in practice runs it)", "Ruth Okafor (head librarian, two days)"], anchor="library_door")
place(id="bench", name="Bench by the library", district="core", street="mill", at=57, side="south", kind="spot", prop="bench", public=True,
      note="Elena's tea at 07:45, Tyler after his shift, Deb's menthol at 16:00, Chloe and Elena's lunch.")
place(id="flats_elena", name="Pell Street flats", district="core", street="mill", at=84, side="south", frontage=16, depth=12, storeys=3,
      home="tenement_two_bed", residents=["Elena Marsh", "Walt Marsh (second floor, on oxygen)"], anchor="flats_elena_door",
      note="Corner of Pell and Mill, the top of Pell Street. Walt's window looks down Pell.")
place(id="rialto", name="The Rialto", district="core", street="mill_west", at=-130, side="south", frontage=20, depth=24, storeys=2,
      note="Shut cinema. Marquee with letters missing. Facade.")

# Pell Street, top end (residential; Pell runs downhill south from Mill)
place(id="ames_house", name="Linda Ames's house", district="flats", street="pell", at=-28, side="west", frontage=10, depth=10, storeys=2,
      home="small_house", residents=["Linda Ames (hair out of the kitchen)"], note="Next door to the Marshes' corner. Chloe grew up here.")
place(id="kessler_house", name="The Kessler house", district="flats", street="pell", at=-52, side="west", frontage=11, depth=11, storeys=2,
      home="victorian", residents=["Arnie Kessler", "Jonah Kessler"], anchor="kessler_house_door", note="Three doors down from the Marshes.")
place(id="okafor_house", name="Ruth Okafor's house", district="flats", street="pell", at=-22, side="east", frontage=8, depth=12, storeys=2,
      home="victorian", residents=["Ruth Okafor", "Nadia Okafor (back bedroom)"], anchor="okafor_house_door",
      note="Narrow house at the top of Pell, across from the Marshes. Ruth's Buick at the kerb.")

# Mill Street east
place(id="dani_flat", name="Mill Street flat over the old shoe shop", district="flats", street="mill_east", at=130, side="north", frontage=10, depth=10, storeys=2,
      home="room_above_shop", residents=["Dani Reyes"], anchor="flats_dani_door",
      note="Shopfront closed since Dani was in high school, papered windows. Narrow stair to her studio.")

# Rail and Industrial Edge
place(id="bar", name="The Millrace", district="rail", street="mill_west", at=-197, side="north", frontage=16, depth=12, storeys=2,
      enterable=True, public=True, interior="bar", hours="16:00 until about 01:45", staff=["Hank (owner)", "Nadia Okafor (bar)"], anchor="bar_door",
      note="Dive bar at Mill and Depot, named for the old mill channel. Pool table, jukebox, ticking heater. Fills when the yard shift ends.")
place(id="marcus_duplex", name="Duplex by the crossing", district="rail", street="mill_west", at=-236, side="south", frontage=14, depth=11, storeys=2,
      home="small_house", residents=["Marcus Bell (downstairs)", "Devon (downstairs)"], anchor="flats_marcus_door",
      note="The freights shake the cups. Twenty metres from the tracks.")
place(id="level_crossing", name="Mill Street crossing", district="rail", street="mill_west", at=-258, side="north", kind="spot", public=True,
      note="Two mainline tracks cross Mill Street. Bells and barriers when a freight comes through.")
place(id="mill_gate", name="Harlan Paper Company gates", district="rail", street="mill_west", at=-324.8, side="north", kind="spot", public=True,
      note="Chained gates at the west end of Mill Street. The end of Nadia's daily run.")
place(id="bus_depot", name="County bus yard", district="rail", street="depot", at=60, side="east", frontage=30, depth=24, storeys=1,
      public=False, anchor="bus_depot", note="Corrugated shed and a fenced yard. Sam signs on at 05:45. The memo board.")
place(id="rail_yard_gate", name="Rail yard gate", district="rail", street="depot", at=112, side="west", kind="spot", public=True,
      note="Corbin and Northern yard office and gate. Marcus 05:40-14:00. He shouts across the road to Dale.")
place(id="dales_garage", name="Dale's Auto and Parts", district="rail", street="depot", at=112, side="east", frontage=22, depth=16, storeys=1,
      enterable=True, public=True, interior="garage", hours="Mon-Sat 08:00-18:00", staff=["Dale"], home="small_house", residents=["Dale (back room)"],
      note="Across the road from the yard gate. Parts, one lift, and a tab on half the town.")
place(id="warehouse", name="Tri-County Freight", district="rail", street="depot", at=-70, side="east", frontage=44, depth=30, storeys=2,
      enterable=True, public=True, interior="breakroom", hours="Shifts 06:00-14:00, 14:00-22:00, 22:00-06:00",
      note="Rail-to-truck warehouse, the biggest employer left. Only the breakroom is a room.")
place(id="footbridge", name="Tanner Street footbridge", district="rail", street="depot", at=-120, side="west", kind="spot", public=True,
      note="Steel footbridge over the mainline to the old mill siding. Goes nowhere now. A good place to watch a freight go under.")
place(id="salvage_gate", name="Pruitt Salvage", district="rail", street="depot", at=-280, side="west", kind="spot", public=True,
      hours="Mon-Fri 09:00-16:00", note="Scrap and wrecks behind a fence. Used parts, at a price.")
place(id="stop_depot", name="Depot Road stop", district="rail", street="depot", at=-20.2, side="east", kind="spot", prop="bus_shelter", public=True)

# Low-Rent Flats
place(id="bodega", name="Sunny's Corner Market", district="flats", street="tanner", at=-90, side="south", frontage=12, depth=10, storeys=2,
      enterable=True, public=True, interior="bodega", hours="06:00-midnight daily", staff=["Sunny Gill (owner)", "Priya Gill (after school)"],
      doors=[{"anchor": "gill_home_door", "offset": -4.5, "what": "Side door and stair to the Gills' flat above the shop"}], home="tenement_two_bed", residents=["Sunny Gill", "Priya Gill"],
      note="Corner of Garrow and Tanner, two minutes from Tyler's door. Loosies under the counter, lottery, milk at a mark-up.")
place(id="school", name="Harlan Mills Consolidated School", district="flats", street="ash", at=-52, side="south", frontage=56, depth=24, storeys=2,
      public=True, hours="Mon-Fri 08:00-15:00", note="Kindergarten to eighth grade. Cody, 11. Yard backs onto Furnace Street. Facade.")
place(id="stop_school", name="Ash and Garrow stop", district="flats", street="ash", at=-80, side="north", kind="spot", prop="bus_shelter", public=True)
place(id="stop_pell", name="Ash and Pell stop", district="flats", street="ash", at=84, side="north", kind="spot", prop="bus_shelter", public=True)

# North Ridge and Park
place(id="stop_park", name="Park gate stop", district="ridge", street="linden", at=-20, side="north", kind="spot", prop="bus_shelter", public=True,
      note="By the war memorial at the park's south gate.")
place(id="church", name="St. Brigid's", district="ridge", street="ridge", at=-104, side="north", frontage=18, depth=30, storeys=2,
      public=True, hours="Mass Sunday 10:00, open for funerals", note="At the head of Garrow Street, so its steeple closes the view all the way up from the school. Cemetery beside it, running up into the woods.")
place(id="ridge_lookout", name="Ridge lookout", district="ridge", street="ridge", at=200, side="south", kind="spot", prop="bench", public=True,
      note="Bench on the overlook, the one gap in Ridge Avenue's south side, where the Voss house burned. Looks down toward the mill over the Laurel Street roofs: the top of the stack, the rail yard floodlights, the tannery chimney, Tanner Hill. The houses on Laurel Street hide Mill Street's doors; no one place sees the whole town. The top of the church steps looks straight down Court Street to the waterworks.")


# Homes added with the later batches of locals (ids as the game already uses them)
place(id="rectory", name="St. Brigid's parish house", district="ridge", street="ridge", at=-84, side="north", frontage=10, depth=10, storeys=2,
      home="small_house", residents=["Father Manny Santos"], anchor="rectory_door", note="Next door to the church, up the bank from Ridge Avenue.")
place(id="ishida_house", name="The Ishida house", district="ridge", street="ridge", at=40, side="north", frontage=12, depth=10, storeys=2,
      home="victorian", residents=["Ken Ishida"], anchor="ishida_house_door")
place(id="harlan_house", name="Harlan House", district="ridge", street="ridge", at=74, side="north", frontage=20, depth=16, storeys=3,
      home="victorian", residents=["Evelyn Harlan (the last of the Harlans)"], anchor="harlan_house_door", note="The founder's family house, at the top of Alder Road.")
place(id="darrow_house", name="The Darrow house", district="ridge", street="ridge", at=150, side="north", frontage=16, depth=12, storeys=2,
      home="victorian", residents=["Vic Darrow", "Brooke Darrow"], anchor="darrow_house_door")
place(id="novak_house", name="The Novak house", district="ridge", street="linden", at=60, side="south", frontage=14, depth=11, storeys=2,
      home="small_house", residents=["Ed Novak", "Kyle Novak"], anchor="novak_house_door")
place(id="finch_house", name="The Finch house", district="ridge", street="linden", at=-50, side="south", frontage=11, depth=10, storeys=2,
      home="small_house", residents=["Howard Finch"], anchor="finch_house_door")
place(id="jo_home", name="The Petrakis house", district="flats", street="court", at=-80, side="east", frontage=10, depth=10, storeys=1,
      home="small_house", residents=["Jo Petrakis"], anchor="jo_home_door")
place(id="tran_house", name="The Tran house", district="flats", street="court", at=-40, side="east", frontage=9, depth=10, storeys=1,
      home="small_house", residents=["Tess Tran"], anchor="tran_house_door")
place(id="vang_flat", name="The house on Court Street (May Vang upstairs)", district="flats", street="court", at=-145, side="east", frontage=10, depth=10, storeys=2,
      home="room_above_shop", residents=["May Vang"], anchor="vang_flat_door")
place(id="deputy_house", name="The county's house on Court Street", district="flats", street="court", at=-185, side="east", frontage=9, depth=10, storeys=1,
      home="small_house", residents=["Alicia Moreno (deputy)"], anchor="deputy_house_door")
place(id="darrow_rental", name="Vic Darrow's rental on Garrow Street", district="flats", street="garrow", at=-170, side="east", frontage=10, depth=10, storeys=2,
      home="small_house", residents=["Hana Cho"], anchor="flats_hana_door")
place(id="pell_walkup", name="Vic Darrow's walk-up on Pell Street", district="flats", street="pell", at=-90, side="west", frontage=12, depth=12, storeys=3,
      home="tenement_one_bed", residents=["Luis Ortega"], anchor="flats_luis_door")
place(id="greene_house", name="The Greene house", district="flats", street="tanner", at=50, side="south", frontage=10, depth=10, storeys=2,
      home="small_house", residents=["Andre Greene", "Tasha Greene"], anchor="greene_house_door")
place(id="pike_house", name="The Pike house", district="flats", street="ash_east", at=170, side="north", frontage=10, depth=10, storeys=1,
      home="small_house", residents=["Brandon Pike"], anchor="pike_house_door", note="One of the last houses lived in at the empty east end of the Flats.")
place(id="hanrahan_house", name="The Hanrahan house", district="flats", street="ash_east", at=140, side="north", frontage=9, depth=9, storeys=1,
      home="small_house", residents=["Dot Hanrahan"], anchor="hanrahan_house_door", note="The house Mickey built. Neighbours on both sides gone.")
place(id="pruitt_house", name="The Pruitt bungalow", district="rail", street="depot", at=-266, side="east", frontage=10, depth=9, storeys=1,
      home="small_house", residents=["Gene Pruitt"], anchor="pruitt_house_door", note="Across Depot Road from the salvage gate.")
place(id="halloran", name="Halloran's Five and Dime (closed)", district="core", street="mill_east", at=143, side="north", frontage=12, depth=12, storeys=2,
      public=True, note="Shut. A grand front on a street that no longer deserves it.")
place(id="overpass", name="Under the Route 9 overpass", district="rail", street="depot", at=176, side="east", kind="spot",
      note="Wes lives here. Dry dirt under the deck, a couch, spray paint on the piers.")

# Corbin Road
place(id="last_streetlight", name="The last streetlight", district="flats", street="corbin_road", at=296, side="south", kind="spot", public=True,
      note="Edge of the built town. Past it Corbin Road runs on into fields and fog: Birchwood House, then the town line, then Corbin Falls.")


# ---------------------------------------------------------------- water, works and the lines that are not streets
# Lines with a width. `points` run downstream for water, north to south for the railway.

RIVER = {"id": "river", "name": "Corbin River",
         "points": [[-470, 560, 40], [-458, 420, 42], [-440, 280, 45], [-428, 170, 52], [-420, 85, 58], [-412, 20, 40],
                    [-418, -60, 34], [-440, -150, 36], [-470, -250, 40], [-512, -360, 42], [-560, -480, 44], [-600, -580, 45]],
         "why": "Flows south. It bows east where a rock ledge crosses it at z 80: that ledge was the fall, so that is where Harlan dammed it and the mill stands. Below the mill it swings away west and leaves the flood plain."}

WEIR = {"id": "weir", "name": "Harlan's dam", "points": [[-450, 83], [-389, 77]], "width": 4,
        "what": "Low stone weir on the ledge. Above it the water is wide, flat and black; below it shallow and stony and loud."}

MILLRACE = {"id": "millrace", "name": "The millrace", "points": [[-397, 118], [-386, 92], [-374, 50], [-369, 0], [-372, -50], [-384, -98]], "width": 5,
            "what": "Stone-lined channel from the headgate above the weir, under the machine hall to the wheel pits. Dry but for rain since the turbines stopped. The bar is named for it."}

TAILRACE = {"id": "tailrace", "name": "The tailrace", "points": [[-384, -98], [-398, -122], [-422, -150]], "width": 6,
            "what": "Where the race came back out under an arch to the river. Still runs a trickle; the loudest water in town after the weir."}

RAILWAY = {"id": "mainline", "name": "Corbin and Northern mainline", "width": 12, "tracks": 2, "gauge_gap": 4.2,
           "points": [[-330, 560], [-312, 380], [-292, 240], [-270, 100], [-260, 0], [-266, -100], [-296, -200], [-342, -300],
                      [-394, -400], [-444, -500], [-480, -580]],
           "why": "One long shallow S-curve: it follows the river down the valley, kept just above flood level. The yard fans out on the inside of the curve north of Mill Street."}

ROUTE9 = {"id": "route9", "name": "Route 9 bypass", "width": 14,
          "points": [[-720, 100], [-560, 125], [-430, 150], [-300, 172], [-200, 190], [-152, 230], [-132, 320], [-128, 440]],
          "ramp": [["@depot", 252], [-200, 244], [-168, 222]],
          "why": "Built in the 1970s to take the through traffic off Mill Street. It crosses the river and the tracks on piers and runs north on an embankment that cuts across the old street ends at the top of the town."}

PYLONS = [
    {"id": "pylons_east", "points": [[300, -560], [300, -300], [300, -60], [306, 140], [318, 420]], "spacing": 160,
     "what": "A transmission line strides north past the east end of town and over Corbin Road. Seen from the last streetlight."},
    {"id": "pylons_flood", "points": [[-332, -142], [-372, -260], [-420, -400], [-470, -560]], "spacing": 150,
     "what": "A second line follows the flood plain south from the mill's old substation."},
]

BRANCH = {"id": "branch", "name": "The old branch line", "width": 11,
          "points": [[-352, -318], [-300, -372], [-230, -418], [-120, -438], [20, -440], [150, -434], [290, -412], [400, -372], [470, -350]],
          "why": "Left the mainline below the mill and climbed Tanner Run's valley to the quarries. Abandoned 1958."}

CREEK = {"id": "tanner_run", "name": "Tanner Run", "width": 3,
         "points": [[470, -330], [400, -350], [330, -372], [296, -398], [262, -392], [236, -404], [190, -396], [150, -410], [96, -400], [50, -412],
                    [0, -402], [-50, -414], [-110, -404], [-160, -412], [-214, -398], [-262, -372], [-304, -352], [-346, -366], [-400, -372], [-470, -386], [-516, -384]],
         "culverts": [[-262, -372], [-320, -356]],
         "why": "Comes down the valley the turnpike climbs, skirts the south edge of town in a ditch and goes under Depot Road and the tracks in culverts to the river. The tannery that named Tanner Street stood on it."}



def _meander(pts, keep=()):
    """A ditch does not run in ruler segments. Between the surveyed points it wanders: uneven loops, tighter where it is flat."""
    import random, zlib
    out = [pts[0]]
    for i, (a, b) in enumerate(zip(pts, pts[1:])):
        r = random.Random(zlib.crc32(("run%d" % i).encode()))
        L = math.hypot(b[0] - a[0], b[1] - a[1])
        nx, nz = -(b[1] - a[1]) / L, (b[0] - a[0]) / L
        n = max(2, int(L / r.uniform(11, 19)))
        side = r.choice([-1, 1])
        for k in range(1, n):
            f = (k + r.uniform(-0.3, 0.3)) / n
            amp = side * r.uniform(1.5, 6.5) if r.random() < 0.8 else 0.0
            side = -side if r.random() < 0.7 else side
            out.append([a[0] + (b[0] - a[0]) * f + nx * amp, a[1] + (b[1] - a[1]) * f + nz * amp])
        out.append(b)
    for it in range(2):                       # round the corners, but leave the culverts where they are
        sm = [out[0]]
        for a, b in zip(out, out[1:]):
            sm += [[a[0] * 0.75 + b[0] * 0.25, a[1] * 0.75 + b[1] * 0.25], [a[0] * 0.25 + b[0] * 0.75, a[1] * 0.25 + b[1] * 0.75]]
        sm.append(out[-1])
        out = sm
    return [[round(x, 1), round(z, 1)] for x, z in out]


CREEK["surveyed"] = CREEK["points"]
CREEK["points"] = _meander(CREEK["points"])

# ---------------------------------------------------------------- areas (open outlines)
# `outline` is given, or made from a line (`from_line`) or a band between two lines (`band`) when the plan loads.

AREAS = [
    {"id": "park", "name": "Memorial Park", "district": "ridge", "kind": "park", "outline": [[-70, 184], [70, 184], [70, 266], [-70, 266]],
     "contents": ["basketball court with chain nets (south-west corner)", "bandstand (centre)", "war memorial at the south gate, at the head of Court Street",
                  "six benches on the paths", "bare maples and oaks in loose groups", "a drinking fountain shut off for winter",
                  "steps up the bank from the north gate to Ridge Avenue"],
     "features": [
         {"kind": "building", "id": "bandstand", "what": "The bandstand: eight posts and a tin roof, the floor boards soft, last band in 1989", "outline": [[-5, 222], [0, 219], [5, 222], [5, 228], [0, 231], [-5, 228]], "storeys": 1, "layer": "L2"},
         {"kind": "pad", "id": "park_court", "what": "Basketball court, cracked blacktop, chain nets on both hoops; the only place in town with teenagers on it after four", "outline": [[-64, 190], [-36, 190], [-36, 205], [-64, 205]], "layer": "L4"},
         {"kind": "building", "id": "war_memorial", "what": "The war memorial at the south gate: a granite block with four bronze plates, one newer than the others", "outline": [[0, 187], [4, 187], [4, 190], [0, 190]], "storeys": 1, "layer": "L3"},
         {"kind": "pad", "id": "park_cross_path", "what": "Asphalt path from the south gate to the bandstand and on to the bank steps", "outline": [[0.8, 190], [3.2, 190], [3.2, 219], [0.8, 219]], "layer": "L2"},
         {"kind": "pad", "id": "park_east_path", "what": "Path from the Pell Street gate to the bandstand", "outline": [[5, 224], [70, 224], [70, 226], [5, 226]], "layer": "L2"},
         {"kind": "pad", "id": "park_west_path", "what": "Path from the Garrow Street gate to the bandstand", "outline": [[-70, 224], [-5, 224], [-5, 226], [-70, 226]], "layer": "L2"},
         {"kind": "pad", "id": "park_north_path", "what": "Path from the bandstand to the steps up the bank", "outline": [[-1, 231], [1, 231], [1, 266], [-1, 266]], "layer": "L2"},
         {"kind": "bench", "id": "park_bench_1", "what": "Bench facing the court", "at": [-34, 198], "layer": "L4"},
         {"kind": "bench", "id": "park_bench_2", "what": "Bench by the memorial, the one the old men use", "at": [8, 193], "layer": "L3"},
         {"kind": "bench", "id": "park_bench_3", "what": "Bench on the east path, a slat missing", "at": [30, 228], "layer": "L3"},
         {"kind": "bench", "id": "park_bench_4", "what": "Bench on the west path", "at": [-40, 222], "layer": "L3"},
         {"kind": "bench", "id": "park_bench_5", "what": "Bench under the big oak, initials cut in it", "at": [44, 250], "layer": "L3"},
         {"kind": "bench", "id": "park_bench_6", "what": "Bench by the north gate", "at": [4, 260], "layer": "L3"},
         {"kind": "post", "id": "park_fountain", "what": "Drinking fountain, shut off for winter, a paper cup in the bowl", "at": [-8, 214], "layer": "L3"},
         {"kind": "pad", "id": "park_ball_dirt", "what": "A worn dirt diamond where the children play kickball", "outline": [[38, 196], [52, 202], [46, 216], [32, 210]], "layer": "L7"},
         {"kind": "post", "id": "park_flagpole", "what": "Flagpole by the memorial", "at": [-2, 192], "layer": "L3"}],
     "walkable": True, "gates": [[2, 184], [0, 266], [-70, 225], [70, 225]]},
    {"id": "cemetery", "name": "St. Brigid's cemetery", "district": "ridge", "kind": "cemetery",
     "outline": [[-92, 300], [-68, 303], [-64, 331], [16, 339], [18, 392], [-94, 388]],
     "walkable": True, "gates": [[-92, 302]], "contents": ["rows of headstones climbing into the woods", "a memorial to the mill's dead", "dark yews and a cedar among the graves"]},
    {"id": "rail_yard", "name": "Corbin and Northern rail yard", "district": "rail", "kind": "rail_yard",
     "outline": [[-261, 62], [-222, 62], [-232, 175], [-276, 175]],
     "walkable": True, "anchor": "rail_yard", "contents": ["six sidings fanning off the mainline", "boxcars and hoppers", "the yard office by the gate", "floodlight masts", "the yard engine"]},
    {"id": "mainline", "name": "Mainline tracks", "district": "rail", "kind": "tracks", "from_line": "mainline",
     "walkable": False, "contents": ["two tracks on a long S-curve, freights at about 05:10, 11:15, 16:50 and 23:30", "weeds through the ballast", "birch and sumac along the fences"]},
    {"id": "papermill", "name": "Harlan Paper Company mill (closed)", "district": "rail", "kind": "industrial",
     "outline": [[-394, 76], [-336, 74], [-300, 60], [-281, 24], [-277, -6], [-280, -60], [-292, -120], [-312, -168], [-420, -168], [-412, -100], [-400, -20]],
     "minus_streets": True, "walkable": False, "layer": "L2",
     "why": "The mill fills all the ground between the river and the railway, from the weir down to the tailrace: the race decided how long it was and the tracks how wide.",
     "contents": ["the long machine halls over the race", "the brick stack, 45 m, on Mill Street's line", "the dry millrace channel", "loading docks onto the old siding", "the gate square at the end of Mill Street"],
     "stack": [-372, 0],
     "features": [
         {"kind": "building", "id": "machine_hall_2", "what": "No. 2 machine hall, built over the race in 1886; saw-tooth roof, half the glass gone", "outline": [[-392, 18], [-352, 18], [-352, 70], [-392, 70]], "storeys": 3, "layer": "L2"},
         {"kind": "building", "id": "boiler_house", "what": "Boiler house at the foot of the stack", "outline": [[-386, -13], [-360, -13], [-360, 13], [-386, 13]], "storeys": 3, "layer": "L2"},
         {"kind": "building", "id": "machine_hall_1", "what": "No. 1 machine hall, 1924, steel frame and brick, the longest building in the county", "outline": [[-396, -98], [-356, -98], [-356, -18], [-396, -18]], "storeys": 3, "layer": "L3"},
         {"kind": "building", "id": "finishing", "what": "Finishing plant and warehouse, the part that ran nine years longer than the rest; a newer metal shed", "outline": [[-408, -160], [-336, -160], [-330, -108], [-404, -108]], "storeys": 2, "layer": "L7"},
         {"kind": "building", "id": "beater_room", "what": "Beater room joining the two halls, roof fallen in", "outline": [[-352, 22], [-336, 22], [-336, 56], [-352, 56]], "storeys": 2, "layer": "L2"},
         {"kind": "building", "id": "mill_office", "what": "The mill office by the gate: two storeys of yellow brick, clock stopped, windows boarded", "outline": [[-328, 2], [-312, 3], [-313, 21], [-329, 20]], "storeys": 2, "layer": "L3"},
         {"kind": "building", "id": "gatehouse", "what": "Gatehouse and time office, where 600 men clocked in", "outline": [[-331, -19], [-323, -18], [-322, -26], [-330, -27]], "storeys": 1, "layer": "L3"},
         {"kind": "building", "id": "machine_shop", "what": "Machine shop and stores", "outline": [[-340, -92], [-318, -90], [-314, -44], [-336, -46]], "storeys": 2, "layer": "L3"},
         {"kind": "building", "id": "pump_house", "what": "River pump house on the bank", "outline": [[-404, -14], [-398, -14], [-398, 0], [-404, 0]], "storeys": 1, "layer": "L2"},
         {"kind": "yard", "id": "gate_square", "what": "The gate square: setts, a flagpole, the chained gates", "outline": [[-334, -18], [-322, -2], [-322, -16], [-330, -28], [-346, -24], [-346, -4]], "layer": "L2"},
         {"kind": "car_park", "id": "mill_lot", "what": "The workers' car park: 200 bays, painted lines nearly gone, saplings through the asphalt, one light still on a timer", "outline": [[-320, 54], [-290, 44], [-283, 8], [-308, 6], [-312, 26]], "layer": "L6"},
         {"kind": "pad", "id": "chip_pad", "what": "Chip pile pad: a concrete apron the size of a ball field, stained brown", "outline": [[-350, -8], [-336, -8], [-316, -38], [-322, -42], [-350, -42]], "layer": "L3"},
         {"kind": "tank", "id": "liquor_tanks", "what": "Three rusted liquor tanks", "outline": [[-350, 62], [-338, 62], [-338, 72], [-350, 72]], "layer": "L3"},
         {"kind": "siding", "id": "mill_siding", "what": "The mill siding: two tracks off the mainline, rails still down, a boxcar left on it", "points": [[-271, 96], [-288, 40], [-298, -20], [-306, -80], [-322, -150]], "layer": "L2"},
         {"kind": "fence", "id": "mill_fence", "what": "Chain-link and barbed wire along the tracks, with the hole everybody knows by the footbridge", "points": [[-336, 74], [-300, 60], [-281, 24], [-277, -6], [-280, -60], [-292, -120], [-312, -168]], "hole": [-290, -112], "layer": "L7"},
     ]},
    {"id": "river", "name": "Corbin River", "district": "rail", "kind": "water", "from_line": "river", "walkable": False},
    {"id": "riverbank", "name": "The river bank", "district": "rail", "kind": "bank", "from_line": "river_bank", "walkable": True,
     "contents": ["mud, stones and drift", "sycamores and willows leaning over the water", "a fisherman's path below the weir", "tyres and a shopping cart"]},
    {"id": "flood_plain", "name": "The flood plain", "district": "rail", "kind": "flood_plain", "band": ["mainline", "river", -112, -560],
     "walkable": True,
     "why": "When the river swung west below the mill it left a strip of low ground between the water and the tracks. It floods most springs, so nothing was ever built on it.",
     "contents": ["the old ball field with a backstop and no bases", "an ash tip from the mill's boilers, grown over with birch", "a line of pylons", "a worn path from the gap in the fence at the end of Ash Street"]},
    {"id": "ball_field", "name": "Mill League field", "district": "rail", "kind": "ball_field",
     "outline": [[-392, -228], [-340, -214], [-322, -262], [-350, -292], [-394, -280]], "walkable": True,
     "contents": ["a rusted backstop", "no bases", "a bench with no seat boards"],
     "features": [
         {"kind": "wall", "id": "backstop", "what": "The backstop: pipe frame and rusted chain-link, bent in at one corner", "points": [[-388, -272], [-384, -280], [-376, -284]], "layer": "L3"},
         {"kind": "pad", "id": "infield", "what": "The infield, gone to plantain; the base paths still show as lines of paler grass", "outline": [[-382, -276], [-364, -270], [-358, -252], [-376, -258]], "layer": "L3"},
         {"kind": "bench", "id": "dugout_bench", "what": "Home bench, two posts and no seat boards", "at": [-372, -284], "layer": "L3"},
         {"kind": "bench", "id": "visitors_bench", "what": "Visitors' bench, fallen over", "at": [-390, -262], "layer": "L3"},
         {"kind": "pile", "id": "scoreboard", "what": "The Mill League scoreboard, face down in the grass in left field", "outline": [[-348, -246], [-342, -246], [-342, -243], [-348, -243]], "layer": "L7"}]},
    {"id": "ash_tip", "name": "The ash tip", "district": "rail", "kind": "tip",
     "outline": [[-430, -312], [-392, -304], [-376, -346], [-404, -380], [-440, -358]], "walkable": True,
     "contents": ["a low hill of boiler ash and clinker", "birch scrub grown over it", "kids' tracks"]},
    {"id": "salvage", "name": "Pruitt Salvage yard", "district": "rail", "kind": "yard",
     "outline": [[-264, -240], [-271, -268], [-280, -300], [-330, -300], [-312, -262], [-298, -240]], "walkable": False, "contents": ["wrecks stacked two high in rows", "the office trailer by the gate", "a crusher that last ran in 2005", "a dog on a chain"],
     "features": [
         {"kind": "building", "id": "salvage_office", "what": "Pruitt's office: a single-wide on blocks, hubcaps nailed along the side", "outline": [[-296, -248], [-284, -248], [-284, -244], [-296, -244]], "storeys": 1, "layer": "L7"},
         {"kind": "gate", "id": "salvage_gate", "what": "The gate on Ash Street, a chain and a PRUITT sign painted on a car hood", "at": [-270, -258], "layer": "L7"},
         {"kind": "pile", "id": "wreck_row_1", "what": "A row of wrecks two high, noses to the lane, the oldest a 1961 Rambler", "outline": [[-290, -262], [-276, -262], [-278, -268], [-292, -268]], "layer": "L7"},
         {"kind": "pile", "id": "wreck_row_2", "what": "Second row: pickups mostly, doors gone for parts", "outline": [[-300, -274], [-280, -274], [-282, -280], [-302, -280]], "layer": "L7"},
         {"kind": "pile", "id": "wreck_row_3", "what": "Third row, sunk to the axles, sumac through the engine bays", "outline": [[-312, -286], [-284, -286], [-285, -292], [-315, -292]], "layer": "L7"},
         {"kind": "pile", "id": "tyre_hill", "what": "A hill of tyres with water standing in them", "outline": [[-322, -296], [-312, -296], [-311, -289], [-318, -288]], "layer": "L7"},
         {"kind": "building", "id": "crusher", "what": "The car crusher, hydraulic lines cut, last run in 2005", "outline": [[-306, -266], [-300, -266], [-300, -258], [-306, -258]], "storeys": 1, "layer": "L7"},
         {"kind": "pile", "id": "engine_blocks", "what": "Engine blocks on pallets under a tarp", "outline": [[-300, -254], [-294, -254], [-294, -250], [-300, -250]], "layer": "L7"},
         {"kind": "post", "id": "salvage_dog", "what": "The dog's stake and a worn circle of dirt around it", "at": [-281, -252], "layer": "L7"}]},
    {"id": "overpass", "name": "Route 9 bypass", "district": "rail", "kind": "overpass", "from_line": "route9",
     "walkable": False, "contents": ["concrete deck on piers over the river, the tracks and Depot Road", "then an embankment north across the top of the town", "trucks heard more than seen"]},
    {"id": "under_bypass", "name": "Under the bypass", "district": "rail", "kind": "waste", "outline": [[-218, 176], [-170, 186], [-158, 204], [-216, 198]],
     "walkable": True, "contents": ["dry dirt under the deck", "a couch", "spray paint on the piers", "bottles"],
     "features": [
         {"kind": "pile", "id": "bypass_couch", "what": "A brown corduroy couch facing the tracks, dry because the deck is over it", "outline": [[-196, 188], [-193.8, 188.4], [-194, 189.4], [-196.2, 189]], "layer": "L7"},
         {"kind": "pile", "id": "bypass_fire", "what": "A fire ring of kerb stones, cans in the ash", "outline": [[-192, 191], [-190.4, 191], [-190.4, 192.6], [-192, 192.6]], "layer": "L7"},
         {"kind": "building", "id": "bypass_pier_1", "what": "Bridge pier, sprayed to head height: names, a year, RIP DANNY", "outline": [[-206, 186], [-203.5, 186], [-203.5, 190], [-206, 190]], "storeys": 3, "layer": "L6"},
         {"kind": "building", "id": "bypass_pier_2", "what": "Bridge pier, the dry side", "outline": [[-182, 191], [-179.5, 191], [-179.5, 195], [-182, 195]], "storeys": 3, "layer": "L6"},
         {"kind": "pile", "id": "bypass_mattress", "what": "A mattress and a shopping trolley from the IGA in Corbin", "outline": [[-176, 196], [-173.5, 196], [-173.5, 198], [-176, 198]], "layer": "L7"}]},
    {"id": "coal_lumber", "name": "Voss Coal and Lumber (closed)", "district": "rail", "kind": "yard",
     "outline": [[-184, 44], [-108, 44], [-108, 150], [-150, 158], [-184, 150], [-184, 97], [-219, 97], [-218, 79], [-184, 79]], "minus_streets": True, "walkable": True, "layer": "L2",
     "why": "The coal and lumber yard stood between Depot Road and the first houses because the coal came off the railway. Shut the year after the mill; the Voss house on the ridge burned in 1987.",
     "contents": ["coal bins of railway sleepers", "a long open lumber shed with a sagging roof", "a weighbridge office", "nettles", "a hole in the Garrow Street fence the yard men use"],
     "features": [
         {"kind": "building", "id": "lumber_shed", "what": "Open lumber shed, 60 m, roof sagging in the middle, its blank back wall on Garrow Street with VOSS painted on it", "outline": [[-123, 58], [-111, 58], [-111, 122], [-123, 122]], "storeys": 2, "layer": "L2"},
         {"kind": "building", "id": "weigh_office", "what": "Weighbridge office at the Depot Road gate, door kicked in", "outline": [[-184, 92], [-176, 92], [-176, 100], [-184, 100]], "storeys": 1, "layer": "L2"},
         {"kind": "bins", "id": "coal_bins", "what": "Six coal bins of railway sleepers, two still half full of slack", "outline": [[-180, 108], [-150, 108], [-150, 122], [-180, 122]], "layer": "L2"},
         {"kind": "building", "id": "trestle", "what": "Coal trestle off the yard spur, timbers charred", "outline": [[-184, 128], [-152, 138], [-154, 144], [-186, 134]], "storeys": 1, "layer": "L2"},
         {"kind": "building", "id": "planing_mill", "what": "Planing mill, brick, the newest thing in the yard (1951)", "outline": [[-170, 50], [-140, 50], [-140, 70], [-170, 70]], "storeys": 1, "layer": "L3"},
         {"kind": "pile", "id": "slab_pile", "what": "A pile of slab wood under brambles", "outline": [[-146, 82], [-132, 84], [-134, 98], [-148, 96]], "layer": "L7"},
         {"kind": "pad", "id": "weighbridge", "what": "The weighbridge deck, steel plate rusted through at one corner", "outline": [[-174, 84], [-164, 84], [-164, 88], [-174, 88]], "layer": "L2"},
         {"kind": "pile", "id": "nettle_bed", "what": "A bed of nettles shoulder high over the old sawdust heap", "outline": [[-168, 126], [-152, 128], [-150, 140], [-166, 136]], "layer": "L7"},
         {"kind": "pile", "id": "sleeper_stack", "what": "Stacked sleepers from bins nobody rebuilt", "outline": [[-146, 106], [-138, 106], [-138, 112], [-146, 112]], "layer": "L7"},
         {"kind": "pile", "id": "coal_slack", "what": "A fan of coal slack washed out of the bins, nothing growing on it", "outline": [[-166, 122], [-152, 123], [-150, 128], [-168, 127]], "layer": "L2"},
         {"kind": "car", "id": "voss_truck", "what": "A 1958 Diamond T coal truck on its rims, VOSS still readable on the door", "outline": [[-134, 128], [-131.4, 128], [-131.4, 135], [-134, 135]], "layer": "L7"},
         {"kind": "pile", "id": "pallet_ruin", "what": "What is left of the lath stacks, grey and fused", "outline": [[-134, 140], [-124, 140], [-124, 146], [-134, 146]], "layer": "L7"},
         {"kind": "gate", "id": "voss_gate", "what": "Depot Road gate, chained but lifted off one hinge", "at": [-210, 88], "layer": "L7"},
         {"kind": "gate", "id": "voss_hole", "what": "The hole in the Garrow Street fence at Spring Street, with a path worn across the yard", "at": [-111.5, 88], "layer": "L7"},
     ]},
    {"id": "wood_yard", "name": "The wood yard", "district": "rail", "kind": "yard",
     "outline": [[-392, 80], [-336, 76], [-276, 100], [-286, 168], [-404, 150]], "walkable": False,
     "why": "Where the pulpwood came off the railway and was stacked before it went into the mill. An empty plain of concrete and bark now.",
     "contents": ["cracked concrete and old bark", "a gantry crane frozen in place", "the headgate of the race at the river end"], "layer": "L2",
     "features": [
         {"kind": "rails", "id": "crane_rails", "what": "Gantry crane rails, 90 m, the crane rusted at the river end", "points": [[-396, 132], [-300, 148]], "layer": "L3"},
         {"kind": "rails", "id": "crane_rails_2", "what": "The second crane rail", "points": [[-394, 108], [-296, 124]], "layer": "L3"},
         {"kind": "building", "id": "gantry", "what": "The gantry crane, frozen mid-yard", "outline": [[-380, 108], [-372, 109], [-374, 136], [-382, 135]], "storeys": 3, "layer": "L3"},
         {"kind": "pile", "id": "bark_heap", "what": "Bark heap grown over with fireweed", "outline": [[-360, 86], [-336, 84], [-326, 98], [-348, 104]], "layer": "L7"},
         {"kind": "pile", "id": "log_rows", "what": "Three rows of pulpwood that were never used, grey and sprouting fungus", "outline": [[-356, 140], [-304, 148], [-302, 160], [-358, 152]], "layer": "L7"},
         {"kind": "building", "id": "debarker", "what": "Debarking drum house", "outline": [[-334, 104], [-316, 107], [-318, 120], [-336, 117]], "storeys": 2, "layer": "L3"},
         {"kind": "building", "id": "headgate", "what": "Headgate house where the race leaves the river", "outline": [[-401, 114], [-394, 114], [-394, 122], [-401, 122]], "storeys": 1, "layer": "L2"},
         {"kind": "building", "id": "scale_house", "what": "Scale house at the yard's rail spur", "outline": [[-296, 100], [-288, 102], [-290, 110], [-298, 108]], "storeys": 1, "layer": "L3"},
     ]},
    {"id": "annex_car_park", "name": "Annex car park", "district": "core", "kind": "car_park", "outline": [[-52, -19.5], [-39.5, -19.5], [-39.5, -7.5], [-52, -7.5]],
     "walkable": True, "anchor": "annex_car_park", "contents": ["eight bays, two marked COUNTY", "a bin for the clinic's sharps"]},
    {"id": "rail_yard_apron", "name": "Rail yard gate apron", "district": "rail", "kind": "apron", "outline": [[-236, 107], [-224.5, 107], [-224.5, 117], [-236, 117]],
     "walkable": True, "anchor": "rail_yard"},
    {"id": "river_woods", "name": "The river woods", "district": "rail", "kind": "woods",
     "outline": [[-436, 176], [-300, 196], [-306, 300], [-318, 440], [-440, 440]], "walkable": False,
     "why": "North of the bypass the valley side between the river and the tracks was never cleared.",
     "contents": ["bare sycamore, ash and box elder", "a path the fishermen use up to the pool above the weir"]},
    {"id": "spoil_woods", "name": "The spoil bank", "district": "rail", "kind": "woods",
     "outline": [[-286, 262], [-238, 262], [-168, 232], [-156, 262], [-146, 330], [-140, 440], [-312, 440]], "walkable": False, "layer": "L6",
     "why": "When the bypass was cut through in the 1970s the spoil was tipped between the embankment and the tracks. Birch and poplar took it within ten years.",
     "contents": ["birch and poplar on tipped clay", "a rusted grader blade", "the bypass's storm drain outfall"]},
    {"id": "schoolyard", "name": "School yard", "district": "flats", "kind": "yard", "outline": [[-78, -322], [-26, -322], [-26, -262], [-78, -262]],
     "walkable": False, "contents": ["blacktop, a hoop, a fence"],
     "features": [
         {"kind": "pad", "id": "school_court", "what": "A half court painted on the blacktop, the key nearly worn away", "outline": [[-62, -300], [-42, -300], [-42, -284], [-62, -284]], "layer": "L4"},
         {"kind": "post", "id": "school_hoop", "what": "The hoop: no net, the backboard a sheet of plywood", "at": [-52, -300.5], "layer": "L4"},
         {"kind": "pad", "id": "four_square", "what": "Two four-square grids and a hopscotch in yellow paint", "outline": [[-74, -282], [-66, -282], [-66, -270], [-74, -270]], "layer": "L4"},
         {"kind": "pad", "id": "us_map", "what": "A map of the states painted by the class of 1994, half of them faded out", "outline": [[-40, -280], [-30, -280], [-30, -270], [-40, -270]], "layer": "L4"},
         {"kind": "bins", "id": "school_dumpster", "what": "The kitchen's dumpster by the back door", "outline": [[-34, -266], [-30.5, -266], [-30.5, -263.5], [-34, -263.5]], "layer": "L4"},
         {"kind": "fence", "id": "school_fence", "what": "Chain-link, 2.4 m, with a gap cut at the Furnace Street corner", "points": [[-78, -262], [-78, -322], [-26, -322], [-26, -262]], "hole": [-76, -322], "layer": "L4"},
         {"kind": "pile", "id": "tetherball", "what": "Two tetherball poles set in tyres, no balls", "outline": [[-72, -312], [-68, -312], [-68, -308], [-72, -308]], "layer": "L4"},
         {"kind": "pad", "id": "bus_bay", "what": "The bus bay, yellow kerb, where two buses wait at 15:05", "outline": [[-48, -320], [-28, -320], [-28, -314], [-48, -314]], "layer": "L4"},
         {"kind": "bench", "id": "school_bench", "what": "A bench by the door for children waiting to be fetched", "at": [-56, -264.5], "layer": "L4"},
         {"kind": "pile", "id": "portable", "what": "A portable classroom brought in 1978 and never taken away, used for storage", "outline": [[-74, -298], [-66, -298], [-66, -288], [-74, -288]], "layer": "L5"}]},
    {"id": "water_tower", "name": "Water tower", "district": "ridge", "kind": "landmark", "outline": [[94, 328], [118, 328], [118, 348], [94, 348]],
     "walkable": False, "contents": ["HARLAN MILLS in faded letters", "a locked ladder"], "why": "On the top of the ridge on Pell Street's line, so it closes the view north up Pell and Alder."},
    {"id": "back_lot", "name": "Back lot behind the Garrow Street flats", "district": "core", "kind": "lot", "outline": [[-94, 20.5], [-78, 20.5], [-78, 34], [-94, 34]],
     "walkable": True, "contents": ["the dead '97 Corolla", "bins", "a washing line"],
     "features": [{"kind": "car", "id": "dead_corolla", "what": "Tyler's '97 Corolla, dead since March: a flat tyre, leaves on the windscreen", "outline": [[-92.6, 27.5], [-90.7, 27.5], [-90.7, 32.0], [-92.6, 32.0]]},
                  {"kind": "bins", "id": "back_lot_bins", "what": "Four bins against the flats' back wall", "outline": [[-88.5, 21.0], [-84.5, 21.0], [-84.5, 22.0], [-88.5, 22.0]]},
                  {"kind": "wall", "id": "back_lot_washline", "what": "The flats' one washing line, from the back stair to a pole", "points": [[-82, 22], [-80, 32.5]]}], "note": "Reached from Garrow Street and from Lamplight Alley."},
    {"id": "south_meadow", "name": "The bottoms", "district": "flats", "kind": "meadow",
     "outline": [[-104, -335], [104, -335], [104, -343], [258, -334], [282, -400], [270, -416], [-160, -424], [-250, -396], [-272, -300], [-190, -317]], "walkable": True,
     "why": "Below Furnace Street the ground drops to Tanner Run's ditch. Too wet to build on, so it was left as rough meadow.",
     "contents": ["rough meadow and goldenrod stalks", "paths worn down to the ditch", "a dumped mattress"]},
    {"id": "east_fields", "name": "Kraus farm fields", "district": "flats", "kind": "field",
     "outline": [[236, 2], [276, 22], [460, 50], [460, -430], [282, -400], [260, -336]], "walkable": False,
     "why": "The town was meant to grow east over the Kraus farm. It never did; the fields went to scrub, then to hay again.",
     "landmark": [266, -2],
     "features": [{"kind": "building", "id": "kraus_hay_barn", "what": "Kraus's roadside hay barn: grey boards, the roof half down, a faded Mail Pouch sign facing town", "outline": [[258, -9], [274, -8], [274, 4], [258, 3]], "layer": "L1"}],
     "contents": ["stubble and scrub fields", "hedgerows of hawthorn and ash", "the pylons", "a collapsed hay barn"]},
    {"id": "kraus_farm", "name": "The Kraus farm", "district": "ridge", "kind": "field",
     "outline": [[276, 22], [460, 50], [460, 180], [340, 150], [300, 140]], "walkable": False, "layer": "L1",
     "why": "The farm the town was laid out on, and never finished buying. The house and the big barn stand above Corbin Road where the turnpike starts to climb; one Kraus is left, and he rents the hay ground.",
     "features": [
         {"kind": "building", "id": "kraus_house", "what": "The Kraus farmhouse: brick, 1840s, older than every house in town", "outline": [[318, 58], [332, 61], [330, 71], [316, 68]], "layer": "L1"},
         {"kind": "building", "id": "kraus_big_barn", "what": "The bank barn, slate roof, KRAUS and a date in lighter slates", "outline": [[344, 74], [370, 80], [367, 93], [341, 87]], "layer": "L1"},
         {"kind": "yard", "id": "kraus_yard", "what": "The farmyard: mud, a diesel tank, a hay wagon", "outline": [[314, 44], [374, 56], [370, 76], [312, 64]], "layer": "L1"},
     ],
     "contents": ["a brick farmhouse", "a bank barn", "a muddy yard and a hay wagon", "one light on at night"]},
    {"id": "north_woods", "name": "The ridge woods", "district": "ridge", "kind": "woods",
     "outline": [[-126, 322], [-97, 322], [-96, 394], [20, 396], [24, 341], [84, 334], [92, 327], [120, 327], [138, 329],
                 [196, 319], [238, 303], [250, 276], [280, 210], [300, 140], [340, 150], [460, 180], [460, 440], [-128, 440], [-134, 330], [-150, 262]], "walkable": False,
     "why": "The slope above Ridge Avenue was too steep to build. The company kept it as its water catchment, so it was never cleared.",
     "contents": ["bare oak, maple and beech", "a few hemlocks", "the tower clearing", "a deer path down to the end of Laurel Street"]},
    {"id": "overlook", "name": "The overlook", "district": "ridge", "kind": "open", "outline": [[150, 276], [222, 258], [221, 226], [200, 212], [181, 205], [158, 214], [149, 240]], "minus_streets": True,
     "walkable": True, "layer": "L7",
     "why": "The Voss house stood here on the edge of Ridge Avenue's shelf until it burned in 1987, with its orchard garden on the double lot beside it and terraces running down to Laurel Street. Nobody rebuilt. It is the one gap in Ridge Avenue's south side, and the mill, the yard and the emptied south-east are in it.",
     "features": [
         {"kind": "ruin", "id": "voss_cellar", "what": "The Voss house's cellar hole and stone front steps", "outline": [[184, 263], [200, 260], [199, 252], [183, 255]], "layer": "L4"},
         {"kind": "wall", "id": "voss_terraces", "what": "Three stone terrace walls down the bank, the garden gone to sumac", "points": [[178, 240], [200, 236], [219, 240]], "layer": "L4"},
         {"kind": "wall", "id": "voss_terrace_2", "what": "The lowest terrace wall, on Laurel Street", "points": [[182, 214], [200, 219], [218, 229]], "layer": "L4"},
         {"kind": "bench", "id": "overlook_bench", "what": "A bench at the lip, put there by the Rotary in 1990", "at": [206, 256], "layer": "L7"},
     ],
     "contents": ["a bench", "the Voss house's stone steps and cellar hole", "sumac on the slope below", "the stack, the rail yard floodlights, the tannery chimney and Tanner Hill in view; Mill Street and the steeple are hidden by the houses on Laurel Street"]},
    {"id": "tannery_ruin", "name": "The tannery ruin", "district": "flats", "kind": "ruin", "outline": [[-122, -352], [-92, -350], [-90, -372], [-120, -376]],
     "walkable": True, "layer": "L1",
     "why": "The tannery that named Tanner Street stood on Tanner Run at the foot of what became Garrow Street. Its square brick chimney is still up, and closes the view south down Garrow.",
     "contents": ["a square brick chimney, 14 m", "vat pits full of leaves", "a wall with a window in it"], "landmark": [-104, -362]},
    {"id": "waterworks", "name": "The old waterworks", "district": "flats", "kind": "landmark", "outline": [[-12, -364], [15, -362], [16, -343], [-11, -344]],
     "walkable": False, "layer": "L3",
     "why": "The company's pumping station at the foot of Court Street, where the spring water was lifted to the tower. Stone, with a tall arched window that faces straight up the street.",
     "contents": ["a stone pump house with an arched window", "a dry reservoir basin behind it"], "landmark": [2, -352]},
    {"id": "salt_shed", "name": "County salt shed", "district": "flats", "kind": "landmark", "outline": [[99, -404], [126, -400], [123, -378], [97, -381]],
     "walkable": False, "layer": "L6",
     "why": "The county built its road-salt dome on the cheap ground at the foot of Pell Street. Brandon Pike's crew loads here.",
     "contents": ["a tall timber salt dome", "a plough blade", "a stockpile under a tarp"], "landmark": [110, -390]},
    {"id": "park_bank", "name": "The park bank", "district": "ridge", "kind": "open", "outline": [[-70, 266], [70, 266], [70, 292], [-70, 292]], "minus_streets": True,
     "walkable": True, "layer": "L0",
     "why": "The rock bank between the park and Ridge Avenue, too steep to build or mow. The borough owns it; the church steps climb it.",
     "contents": ["sumac and bramble on a rock bank", "the church steps with their pipe rail", "a view straight down Court Street from the top step", "sledging tracks in snow"]},
    {"id": "kraus_paddock", "name": "Kraus's top pasture", "district": "ridge", "kind": "field",
     "outline": [[246, 262], [262, 200], [268, 130], [255, 46], [276, 22], [300, 140], [280, 210], [252, 276]], "minus_streets": True, "walkable": False, "layer": "L1",
     "why": "East of Kraus Lane the ground was always the farm's. The lane is the edge of the town on the hill: houses on one side, a sagging wire fence and pasture on the other.",
     "contents": ["rough pasture", "a wire fence on leaning posts", "a water trough", "the pylons beyond"]},
    {"id": "allotments", "name": "The Furnace Street gardens", "district": "flats", "kind": "allotments",
     "outline": [[26, -343], [90, -343], [92, -372], [60, -378], [24, -368]], "walkable": True, "layer": "L3",
     "why": "The company let its hands dig the wet ground below Furnace Street for vegetables in 1917, and never took it back. Nine plots are still worked, by the same six old men; the rest is bean poles and bindweed.",
     "contents": ["nine worked plots and a dozen gone wild", "tool sheds made of doors", "a standpipe", "bean poles left up all winter", "a scarecrow in a Harlan Paper jacket"],
     "features": [
         {"kind": "building", "id": "shed_a", "what": "A shed made of four doors", "outline": [[30, -350], [33, -350], [33, -347], [30, -347]], "storeys": 1, "layer": "L7"},
         {"kind": "building", "id": "shed_b", "what": "A shed with a stovepipe", "outline": [[52, -372], [55.5, -372], [55.5, -369], [52, -369]], "storeys": 1, "layer": "L7"},
         {"kind": "building", "id": "shed_c", "what": "A shed, padlocked", "outline": [[84, -352], [87, -352], [87, -348.5], [84, -348.5]], "storeys": 1, "layer": "L7"},
         {"kind": "building", "id": "shed_d", "what": "A fallen shed", "outline": [[70, -374], [73, -373], [72, -370], [69, -371]], "storeys": 1, "layer": "L7"},
         {"kind": "wall", "id": "plot_1", "what": "plot lines of string and stakes", "points": [[38, -345], [36, -369]], "layer": "L3"},
         {"kind": "wall", "id": "plot_2", "what": "plot line", "points": [[50, -345], [48, -371]], "layer": "L3"},
         {"kind": "wall", "id": "plot_3", "what": "plot line", "points": [[62, -345], [61, -376]], "layer": "L3"},
         {"kind": "wall", "id": "plot_4", "what": "plot line", "points": [[76, -345], [77, -374]], "layer": "L3"},
         {"kind": "wall", "id": "plot_5", "what": "the cross path", "points": [[26, -357], [91, -359]], "layer": "L3"},
         {"kind": "gate", "id": "standpipe", "what": "The standpipe, lagged with rags", "at": [58, -358], "layer": "L3"},
     ]},
    {"id": "branch_bank", "name": "The old branch line", "district": "flats", "kind": "embankment", "from_line": "branch",
     "walkable": True, "layer": "L2",
     "why": "A branch of the Corbin and Northern ran up Tanner Run's valley to the quarries until 1958. Its embankment still stands 4 m above the bottoms and is the south wall of the town; the rails are gone and people walk it.",
     "contents": ["a grassed embankment 4 m high", "a path along the top", "a stone culvert where Tanner Run goes under", "brambles on the slopes"]},
    {"id": "south_hill", "name": "Tanner Hill", "district": "flats", "kind": "woods",
     "outline": [[-250, -452], [-60, -460], [140, -456], [320, -430], [460, -400], [460, -600], [-340, -600]], "walkable": False, "layer": "L0",
     "why": "The south side of Tanner Run's valley: a steep wooded hill that was never built on. Every street that runs south ends looking at it.",
     "contents": ["bare oak and hickory", "a quarry scar", "the power line's cut"]},
    {"id": "settling_ponds", "name": "The settling ponds", "district": "rail", "kind": "ponds",
     "outline": [[-398, -186], [-336, -180], [-330, -206], [-396, -214]], "walkable": True, "layer": "L3",
     "why": "The mill's waste settled here before it went back to the river. Three square ponds, two dry and cracked, one still holding black water.",
     "contents": ["three square ponds behind earth banks", "a rusted pipe gantry from the mill", "cattails"]},
    {"id": "substation", "name": "Mill substation", "district": "rail", "kind": "landmark",
     "outline": [[-344, -122], [-322, -120], [-320, -140], [-342, -142]], "walkable": False, "layer": "L3",
     "why": "Where the power line down the flood plain starts. Still live: it feeds the yard and half the Flats.",
     "contents": ["transformers behind a fence", "a hum", "DANGER signs"]},
    {"id": "far_bank", "name": "The far bank", "district": "rail", "kind": "woods", "west_of": "river",
     "walkable": False, "why": "A steep wooded hillside straight up from the water. Nobody ever built on the west side. It is the west wall of the world.",
     "contents": ["solid bare woodland", "one rock outcrop above the weir", "the Route 9 bridge"]},
]


# ---------------------------------------------------------------- the lie of the land (L0)
# Height in metres above the river at the weir. The town's own slope is the one the game already uses
# (profile along z, flattening toward the river); the valley sides are added here so every edge has a height.

OUTER_KINDS = ("tracks", "overpass", "water", "bank", "woods", "field", "meadow", "flood_plain", "embankment")

TERRAIN = {
    "profile_z": [[-440, -3.0], [-400, -4.0], [-345, 0.0], [-230, 2.0], [-120, 6.0], [0, 12.0], [60, 15.0], [170, 27.0], [280, 31.0], [335, 35.0], [440, 72.0]],
    "ridge_scarp": {"along": "ridge", "rise": 8.0, "lip_south_of_street": 14, "foot_south_of_street": 30, "gentle_foot_south_of_street": 100,
                    "bank_zones_x": [[-62, 62]], "blend": 40,
                    "why": "Ridge Avenue runs along a shelf 8 m above the slope below it. Above the park the shelf ends in a rock bank, 8 m in 16; that is why the park needs steps. The Voss lot stands on the edge of the shelf, above the two-storey houses of the lower hill, which is why it is an overlook. Everywhere else the rise was graded out down to Linden Street when the streets were cut, so Garrow, Alder, Laurel and Kraus Lane climb at about 12 in 100."},
    "river_flat": {"from_x": -300, "to_x": -100, "low": 0.12},
    "tilt_east": {"from": 110, "to": 250, "drop": 6.0, "south_of": 0},
    "far_bank": {"rise_per_m": 0.5, "max": 75},
    "south_hill": {"from_z": -444, "rise_per_m": 0.42, "max": 70},
    "east_valley": {"from_x": 280, "rise_per_m": 0.05},
    "contour_step": 4,
    "note": "Mill Street stands about 12 m above the river, Linden Street 27 m, Ridge Avenue 39 m on its shelf, the water tower 44 m. Named buildings that stand on a slope (Dale's, the bus yard, Tri-County) carry their fall in `ground_fall_m`: they are cut into the bank at the back. The Flats fall 12 m from Mill Street to Furnace Street, then the ground drops 4 m more to Tanner Run.",
}


def _interp(table, v):
    if v <= table[0][0]:
        return table[0][1]
    for (a, ha), (b, hb) in zip(table, table[1:]):
        if v <= b:
            return ha + (hb - ha) * (v - a) / (b - a)
    return table[-1][1]


def _smooth(t):
    t = max(0.0, min(1.0, t))
    return t * t * (3 - 2 * t)


def river_x(z):
    P = RIVER["points"]
    return _interp([[p[1], p[0]] for p in reversed(P)], z)


_RIDGE = [[-160, 258], [-120, 272], [-60, 284], [30, 290], [100, 287], [150, 281], [190, 272], [242, 260]]   # Ridge Avenue's line


def height(x, z):
    T = TERRAIN
    rf = T["river_flat"]
    w = rf["low"] + (1 - rf["low"]) * _smooth((x - rf["from_x"]) / (rf["to_x"] - rf["from_x"]))
    base = _interp(T["profile_z"], z)
    h = base * w if base > 0 else base * min(1.0, w + 0.3)
    te = T["tilt_east"]
    if z < te["south_of"]:
        h -= te["drop"] * _smooth((x - te["from"]) / (te["to"] - te["from"])) * min(1.0, -z / 120.0)
    sc = T["ridge_scarp"]
    s = _interp(_RIDGE, x) - z                      # metres south of Ridge Avenue
    if z > 150:
        wz = max(1 - _smooth(max(0.0, max(a - x, x - b)) / sc["blend"]) for a, b in sc["bank_zones_x"])
        foot = sc["gentle_foot_south_of_street"] + (sc["foot_south_of_street"] - sc["gentle_foot_south_of_street"]) * wz
        t = (s - sc["lip_south_of_street"]) / float(foot - sc["lip_south_of_street"])
        # the shelf dies out west of Garrow, where the ridge turns down to the river
        h += sc["rise"] * ((1 - _smooth(t)) * wz + (1 - max(0.0, min(1.0, t))) * (1 - wz)) * _smooth((x + 205) / 45.0)
    rx = river_x(z)
    if x < rx - 28:
        h = max(h, min(T["far_bank"]["max"], (rx - 28 - x) * T["far_bank"]["rise_per_m"]))
    elif x < rx + 24:
        h = min(h, 0.0) - 1.5 * _smooth(1 - abs(x - rx) / 24.0)
    sh = T["south_hill"]
    if z < sh["from_z"] and x > rx + 40:
        h = max(h, (min(sh["max"], (sh["from_z"] - z) * sh["rise_per_m"]) - 3) * _smooth((x - rx - 40) / 140.0))
    if x > T["east_valley"]["from_x"]:
        h += (x - T["east_valley"]["from_x"]) * T["east_valley"]["rise_per_m"]
    return h

OFFMAP = [
    {"id": "care_home", "name": "Birchwood House", "where": "Corbin Road, about 3.8 km east of the Mill Street shelter: fifty minutes on foot, ten by bus",
     "kind": "enterable", "interior": "care_home (day room, east wing corridor, break room)", "public": False,
     "hours": "Staffed around the clock. Nights 22:00-07:00, one aide per wing. Visitors 10:00-20:00.",
     "staff": ["Deb Brandt (nights, east wing)", "Dani Reyes (nights, east wing)", "Mrs. Lindqvist (night supervisor)"],
     "note": "Old county farmhouse with a 1970s wing, alone on the county road. Inside the town line, which is just past it. Hal Pruitt in room 9."},
    {"id": "corbin_falls", "name": "Corbin Falls", "where": "40 minutes east by bus", "kind": "elsewhere",
     "note": "County seat: hospital, the main county office, the GED test centre, the coach to the city, Ray Brandt. Never built; reached by bus and returned from."},
    {"id": "city", "name": "The city", "where": "about three hours by coach from Corbin Falls", "kind": "elsewhere", "note": "Never built. Going there is leaving."},
]

# ---------------------------------------------------------------- bus

BUS = {
    "fare": 2.50,
    "driver": "Sam Whitlow",
    "vehicle_place_id": "bus",
    "depot": "bus_depot",
    "loop": ["bus_stop", "stop_pell", "stop_school", "stop_depot", "stop_park", "bus_stop"],
    "loop_route": ["Mill Street east", "Pell Street south", "Ash Street west", "Depot Road north", "Mill Street east",
                   "Court Street north", "Linden Street west", "Garrow Street north", "Ridge Avenue east", "Alder Road south", "Mill Street west"],
    "loop_minutes": 12,
    "timetable": [
        "05:45 Sam signs on at the depot.",
        "06:30 first bus out Corbin Road to Birchwood House, back to the Mill Street shelter at about 07:00 with the night shift.",
        "07:00 loop.",
        "07:30 Corbin Falls run (back about 08:50).",
        "09:10 Corbin Falls run (back about 10:30).",
        "10:35 late-morning loop (Walt and Ruth Okafor aboard).",
        "11:00 to 15:00 loops on the hour; lunch at the Lamplight counter at 12:00; layover at the Mill Street shelter.",
        "15:05 school loop.",
        "16:15 Corbin Falls run (back about 17:35, the return completes a loop).",
        "18:00, 19:00, 20:00 loops.",
        "21:40 last bus, out to Birchwood House, then the depot.",
    ],
    "corbin_falls_runs": {"departs": ["07:30", "09:10", "16:15"], "fare": 2.50, "minutes": 40, "from": "bus_stop",
                          "note": "Same county bus, same fare per ride (per Sam's file). In Corbin Falls you change to the city coach."},
    "note": "The county is reviewing the loop (Sam's story): from January it may run mornings and evenings only.",
}

HOME_SHELLS = {
    "room_above_shop": "A room or studio up a narrow stair over a shop: Riley, Dani.",
    "tenement_one_bed": "Walk-up one-bedroom: Rick over the diner, Chloe over Kessler's.",
    "tenement_two_bed": "Walk-up two-bedroom: the Brandts on Garrow, the Marshes on Pell.",
    "small_house": "Frame house or half of a two-family: Sam, Marcus and Devon, Linda Ames, Dale's back room.",
    "victorian": "Narrow timber house with a front parlour: the Kesslers, Ruth Okafor.",
    "basement_studio": "One room half below the sidewalk, for later locals in the Flats.",
}

INTERIORS = [
    ["diner", "Lamplight Diner", "built"],
    ["library", "Harlan Mills Public Library", "built"],
    ["laundromat", "Wash-O-Mat", "to build"],
    ["hardware", "Kessler's Hardware, shop and back room", "to build"],
    ["annex", "Corbin County Annex: counter, clinic waiting room, meeting room upstairs", "to build"],
    ["bodega", "Sunny's Corner Market", "to build"],
    ["bar", "The Millrace", "to build"],
    ["garage", "Dale's Auto and Parts", "to build"],
    ["breakroom", "Tri-County Freight breakroom", "to build"],
    ["care_home", "Birchwood House day room and east wing", "to build (off the built map)"],
    ["bus", "Sam's bus, a moving room", "to build"],
]


# ---------------------------------------------------------------- geometry helpers

STREET_BY_ID = {}


def st(sid):
    return STREET_BY_ID[sid]


def pts(s):
    return s["points"]


def horizontal(s):
    return s["axis"] == "x"


def half(s):
    return s["road_width"] / 2 + s["sidewalk_width"]


def _ax(s):
    return 0 if horizontal(s) else 1


def axis_point(s, at):
    """The point on street s whose axis coordinate is `at`, and the unit tangent there (pointing along increasing axis)."""
    k = _ax(s)
    P = pts(s)
    best = None
    for a, b in zip(P, P[1:]):
        lo, hi = sorted([a[k], b[k]])
        if lo - 1e-6 <= at <= hi + 1e-6 and hi > lo:
            t = (at - a[k]) / (b[k] - a[k])
            q = [a[0] + t * (b[0] - a[0]), a[1] + t * (b[1] - a[1])]
            dx, dz = b[0] - a[0], b[1] - a[1]
            n = math.hypot(dx, dz)
            tan = [dx / n, dz / n]
            if tan[k] < 0:
                tan = [-tan[0], -tan[1]]
            best = (q, tan)
            break
    if best is None:
        raise ValueError("%s has no point at %s" % (s["id"], at))
    return best


def side_normal(s, tan, side):
    """Unit normal pointing to the given side (north/south on an x street, east/west on a z street)."""
    n = [-tan[1], tan[0]]          # left of the tangent
    want = {"north": (1, 1), "south": (1, -1), "east": (0, 1), "west": (0, -1)}[side]
    if n[want[0]] * want[1] < 0:
        n = [-n[0], -n[1]]
    return n


def snap_onto(s, at):
    """The point on street s at `at`, also added to s as a vertex, so the two lines share it exactly."""
    q, _ = axis_point(s, at)
    q = [round(q[0], 3), round(q[1], 3)]
    P = s["points"]
    k = _ax(s)
    for i, (a, b) in enumerate(zip(P, P[1:])):
        if min(math.dist(q, a), math.dist(q, b)) < 1e-3:
            return list(a) if math.dist(q, a) < 1e-3 else list(b)
        lo, hi = sorted([a[k], b[k]])
        if lo <= at <= hi:
            P.insert(i + 1, q)
            break
    return list(q)


def resolve_tokens():
    """Turn ["@street", at] into real points, in dependency order."""
    def is_tok(q):
        return isinstance(q, list) and len(q) == 2 and isinstance(q[0], str) and q[0].startswith("@")

    pending = list(STREETS)
    for _ in range(10):
        left = []
        for s in pending:
            ok = True
            for q in s["points"]:
                if is_tok(q) and q[0][1:] not in STREET_BY_ID:
                    ok = False
            if not ok:
                left.append(s)
                continue
            s["points"] = [snap_onto(st(q[0][1:]), q[1]) if is_tok(q) else q for q in s["points"]]
            s["start"], s["end"] = s["points"][0], s["points"][-1]
            STREET_BY_ID[s["id"]] = s
        pending = left
        if not pending:
            break
    if pending:
        raise ValueError("unresolved street points: %s" % [s["id"] for s in pending])
    for e in EDGES:
        if is_tok(e["at"]):
            e["at"] = [round(c, 2) for c in axis_point(st(e["at"][0][1:]), e["at"][1])[0]]
    ROUTE9["ramp"] = [[round(c, 2) for c in axis_point(st(q[0][1:]), q[1])[0]] if is_tok(q) else q for q in ROUTE9["ramp"]]
    for s in STREETS:
        s["start"], s["end"] = s["points"][0], s["points"][-1]


def line_of(s):
    return LineString(pts(s))


def street_poly(s, w=None):
    return line_of(s).buffer(half(s) if w is None else w, cap_style=2, join_style=2, mitre_limit=3)


def road_poly(s):
    return street_poly(s, s["road_width"] / 2)


def width_line(points3, extra=0.0):
    """A polygon from a centreline with a width at each point ([x, z, w])."""
    left, right = [], []
    for i, (x, z, w) in enumerate(points3):
        a = points3[max(i - 1, 0)]
        b = points3[min(i + 1, len(points3) - 1)]
        dx, dz = b[0] - a[0], b[1] - a[1]
        n = math.hypot(dx, dz)
        nx, nz = -dz / n, dx / n
        h = w / 2 + extra
        left.append((x + nx * h, z + nz * h))
        right.append((x - nx * h, z - nz * h))
    return Polygon(left + right[::-1]).buffer(0)


def poly_coords(g):
    if g.geom_type == "MultiPolygon":
        g = max(g.geoms, key=lambda q: q.area)
    return [[round(x, 1), round(z, 1)] for x, z in list(g.exterior.coords)[:-1]]


def place_geometry(p):
    """Centre, footprint corners, door point and the unit vector the front faces."""
    s = st(p["street"])
    h = half(s)
    q, tan = axis_point(s, p["at"])
    n = side_normal(s, tan, p["side"])
    if p["kind"] == "spot":
        off = s["road_width"] / 2 + s["sidewalk_width"] * 0.6
        pt = [q[0] + n[0] * off, q[1] + n[1] * off]
        return {"center": pt, "door": pt, "rect": None, "face": [-n[0], -n[1]], "tan": tan}
    w, d = p["frontage"], p["depth"]
    f = [q[0] + n[0] * h, q[1] + n[1] * h]
    c = [f[0] + n[0] * d / 2, f[1] + n[1] * d / 2]
    corners = []
    for su, sv in ((-1, 0), (1, 0), (1, 1), (-1, 1)):
        corners.append([f[0] + tan[0] * su * w / 2 + n[0] * sv * d, f[1] + tan[1] * su * w / 2 + n[1] * sv * d])
    door = [f[0] - n[0] * 1.0, f[1] - n[1] * 1.0]
    return {"center": c, "door": door, "rect": corners, "face": [-n[0], -n[1]], "tan": tan}


def area_polys():
    """Shapely polygon for every area, building the ones made from lines."""
    river = width_line(RIVER["points"])
    bank = width_line(RIVER["points"], extra=7).difference(river)
    lines = {
        "river": river,
        "river_bank": bank,
        "mainline": LineString(RAILWAY["points"]).buffer(RAILWAY["width"] / 2, cap_style=2),
        "route9": LineString(ROUTE9["points"]).buffer(ROUTE9["width"] / 2, cap_style=2),
        "branch": LineString(BRANCH["points"]).buffer(BRANCH["width"] / 2, cap_style=2),
    }
    out = {}
    for a in AREAS:
        if "outline" in a:
            out[a["id"]] = Polygon(a["outline"]).buffer(0)
        elif "from_line" in a:
            out[a["id"]] = lines[a["from_line"]]
        elif "band" in a:
            east, west, z0, z1 = a["band"]
            box = Polygon([[-900, z0], [400, z0], [400, z1], [-900, z1]])
            rail = LineString(RAILWAY["points"])
            # everything between the river's bank and the railway fence, inside the z range
            region = Polygon([p for p in rail.coords if z1 <= p[1] <= z0] + [(-900, z1), (-900, z0)]).buffer(0)
            out[a["id"]] = region.intersection(box).difference(width_line(RIVER["points"], extra=7)).difference(
                lines["mainline"].buffer(4)).buffer(0)
            region = out[a["id"]]
            if region.geom_type == "MultiPolygon":
                out[a["id"]] = max(region.geoms, key=lambda g: g.area)
        elif "west_of" in a:
            P = RIVER["points"]
            west = [(x - w / 2 - 7, z) for x, z, w in P]
            out[a["id"]] = Polygon(west + [(-900, P[-1][1]), (-900, P[0][1])]).buffer(0)
    roads = unary_union([street_poly(s) for s in STREETS])
    for a in AREAS:
        if a.get("minus_streets"):
            g = out[a["id"]].difference(roads).buffer(0)
            out[a["id"]] = max(g.geoms, key=lambda q: q.area) if g.geom_type == "MultiPolygon" else g
            a["outline"] = poly_coords(out[a["id"]])
        if "outline" not in a:
            a["outline"] = poly_coords(out[a["id"]])
    return out


# ---------------------------------------------------------------- junctions and the walk graph

def meet(A, B):
    """Points where two lines meet, allowing a few centimetres for ends that were computed onto another line."""
    g = A.intersection(B)
    qs = [g] if g.geom_type == "Point" else [q for q in getattr(g, "geoms", []) if q.geom_type == "Point"]
    if not qs and A.distance(B) < 0.05:
        from shapely.ops import nearest_points
        qs = [nearest_points(A, B)[1]]
    return qs


def intersections():
    out = []
    for i, a in enumerate(STREETS):
        for b in STREETS[i + 1:]:
            for q in meet(line_of(a), line_of(b)):
                x, z = round(q.x, 2), round(q.y, 2)
                names = sorted({a["name"], b["name"]})
                arms = 0
                for s in (a, b):
                    ends = [tuple(s["start"]), tuple(s["end"])]
                    at_end = any(math.dist(e, (x, z)) < 0.5 for e in ends)
                    arms += 1 if at_end else 2
                kind = "continuation" if len(names) == 1 else {4: "crossroads", 3: "tee", 2: "corner"}.get(arms, "junction")
                out.append({"at": [x, z], "streets": sorted([a["id"], b["id"]]), "names": names, "kind": kind})
    return out


def walk_lines():
    """Every line a person walks along: streets, plus the alleys and paths from plan_backs."""
    lines = [(s["id"], line_of(s)) for s in STREETS]
    import plan_backs
    for l in plan_backs.walk_links():
        lines.append((l["id"], LineString(l["points"])))
    return lines


def build_graph(lines, extra_points):
    on = {lid: [] for lid, _ in lines}
    geo = dict(lines)
    for lid, L in lines:
        on[lid] += [Point(c) for c in (L.coords[0], L.coords[-1])] + [Point(c) for c in L.coords[1:-1]]
    for i, (ia, A) in enumerate(lines):
        for ib, B in lines[i + 1:]:
            for q in meet(A, B):
                on[ia].append(q)
                on[ib].append(q)
    for lid, pt in extra_points:
        on[lid].append(Point(pt))
    g = {}

    def key(q):
        return (round(q.x, 1), round(q.y, 1))

    for lid, qs in on.items():
        L = geo[lid]
        seq = sorted({key(q): L.project(q) for q in qs}.items(), key=lambda kv: kv[1])
        for (ka, da), (kb, db) in zip(seq, seq[1:]):
            d = db - da
            if d < 1e-6:
                continue
            g.setdefault(ka, []).append((kb, d))
            g.setdefault(kb, []).append((ka, d))
    return g


def shortest(g, a, b):
    a = (round(a[0], 1), round(a[1], 1))
    b = (round(b[0], 1), round(b[1], 1))
    dist = {a: 0.0}
    q = [(0.0, a)]
    while q:
        d, n = heapq.heappop(q)
        if n == b:
            return d
        if d > dist.get(n, 1e18):
            continue
        for m, w in g.get(n, []):
            nd = d + w
            if nd < dist.get(m, 1e18):
                dist[m] = nd
                heapq.heappush(q, (nd, m))
    return float("inf")


def on_street_point(p):
    s = st(p["street"])
    return axis_point(s, p["at"])[0]

# ---------------------------------------------------------------- walks

# Walk times before the redesign (plan v1, 2026-12-12). Every walk must stay within 15 percent of these,
# so the locals' schedules still work.
BASELINE = {
    "West to east edge: mill gates to the last streetlight": 622, "South to north: Furnace and Garrow to Ridge and Alder": 818,
    "Corner to corner: salvage gate to the ridge lookout": 974, "Corner to corner: school to the church": 606,
    "Core to Flats: shelter to Sunny's": 224, "Core to Flats: shelter to the Ash and Pell stop": 336, "Core to Rail: shelter to the Millrace": 211,
    "Core to Rail: shelter to the yard gate": 340, "Core to Ridge: shelter to the park gate": 182, "Core to Ridge: shelter to St. Brigid's": 442,
    "Flats to Rail: Sunny's to the footbridge": 124, "Rail to Ridge: the Millrace to the park gate": 369, "Tyler: flats to the diner": 44,
    "Tyler: diner to Dale's": 284, "Tyler: flats to Sunny's": 152, "Cody: school to the library": 326, "Elena: flats to the library": 40,
    "Marcus: duplex to the yard gate": 134, "Marcus: duplex to the Lamplight": 194, "Nadia: top of Pell to the Millrace": 323,
    "Nadia: her run, top of Pell to the mill gates": 452, "Chloe: over Kessler's to the Annex": 72, "Dani: her flat to the shelter": 116,
    "Sam: home to the depot": 336,
}
BASELINE_LOOP = 2048
TOLERANCE = 0.15

WALKS = [
    ("West to east edge: mill gates to the last streetlight", "mill_gate", "last_streetlight"),
    ("South to north: Furnace and Garrow to Ridge and Alder", ("garrow", -330), ("alder", 280)),
    ("Corner to corner: salvage gate to the ridge lookout", "salvage_gate", "ridge_lookout"),
    ("Corner to corner: school to the church", "school", "church"),
    ("Core to Flats: shelter to Sunny's", "bus_stop", "bodega"),
    ("Core to Flats: shelter to the Ash and Pell stop", "bus_stop", "stop_pell"),
    ("Core to Rail: shelter to the Millrace", "bus_stop", "bar"),
    ("Core to Rail: shelter to the yard gate", "bus_stop", "rail_yard_gate"),
    ("Core to Ridge: shelter to the park gate", "bus_stop", ("court", 170)),
    ("Core to Ridge: shelter to St. Brigid's", "bus_stop", "church"),
    ("Flats to Rail: Sunny's to the footbridge", "bodega", "footbridge"),
    ("Rail to Ridge: the Millrace to the park gate", "bar", ("court", 170)),
    ("Tyler: flats to the diner", "flats_tyler", "diner"),
    ("Tyler: diner to Dale's", "diner", "dales_garage"),
    ("Tyler: flats to Sunny's", "flats_tyler", "bodega"),
    ("Cody: school to the library", "school", "library"),
    ("Elena: flats to the library", "flats_elena", "library"),
    ("Marcus: duplex to the yard gate", "marcus_duplex", "rail_yard_gate"),
    ("Marcus: duplex to the Lamplight", "marcus_duplex", "diner"),
    ("Nadia: top of Pell to the Millrace", "okafor_house", "bar"),
    ("Nadia: her run, top of Pell to the mill gates", "okafor_house", "mill_gate"),
    ("Chloe: over Kessler's to the Annex", "hardware", "annex"),
    ("Dani: her flat to the shelter", "dani_flat", "bus_stop"),
    ("Sam: home to the depot", "sam_house", "bus_depot"),
]

# The bus loop, street by street from the Mill Street shelter. Unchanged in order; the distance follows the new lines.
LOOP = ["mill", "pell", "ash", "depot", "mill_west", "mill", "court", "linden", "garrow", "ridge", "alder", "mill"]


def junction(a, b, near=None):
    qs = meet(line_of(st(a)), line_of(st(b)))
    if near is not None:
        qs.sort(key=lambda q: q.distance(Point(near)))
    return qs[0]


def loop_length():
    start = Point(axis_point(st("mill"), 14)[0])
    cur = start
    total = 0.0
    for i, sid in enumerate(LOOP):
        L = line_of(st(sid))
        if i + 1 < len(LOOP):
            nxt = LOOP[i + 1]
            shared = [Point(e) for e in (st(sid)["start"], st(sid)["end"])
                      if min(math.dist(e, st(nxt)["start"]), math.dist(e, st(nxt)["end"])) < 0.5]
            end = shared[0] if shared else junction(sid, nxt, near=(cur.x, cur.y))
        else:
            end = start
        total += abs(L.project(end) - L.project(cur))
        cur = end
    return round(total)


def walk_report(include_links=True):
    byid = {p["id"]: p for p in P}
    extra = []

    def pt(ref):
        if isinstance(ref, tuple):
            q = axis_point(st(ref[0]), ref[1])[0]
            extra.append((ref[0], q))
            return q
        p = byid[ref]
        q = on_street_point(p)
        extra.append((p["street"], q))
        return q

    pairs = [(label, pt(a), pt(b)) for label, a, b in WALKS]
    lines = walk_lines() if include_links else [(s["id"], line_of(s)) for s in STREETS]
    g = build_graph(lines, extra)
    rows = []
    for label, a, b in pairs:
        d = shortest(g, a, b)
        base = BASELINE.get(label)
        rows.append({"walk": label, "metres": round(d), "minutes": round(d / WALK / 60, 1), "before": base,
                     "change": None if not base else round((d - base) / base, 3)})
    return rows


# ---------------------------------------------------------------- the ten trips, traced (Step 11)
# From Docs/TownMap/needs.md. Each is traced twice: the public way, by street; and the back way, which goes out of the
# back door where there is one and keeps off the built stretch of Mill Street (walking it costs four times its length).

TRIPS = [
    (1, "Lamplight to Kessler's", "diner", "hardware", "Chloe, Jonah, Marcus", "all day"),
    (2, "Lamplight to the Wash-O-Mat", "diner", "laundromat", "Chloe, Elena, Hana, Rick, Tess", "06:15, 14:30, 18:00"),
    (3, "Lamplight to the yard gate", "diner", "rail_yard_gate", "Devon, Ed, Kyle, Marcus", "05:35, back at 14:00"),
    (4, "Lamplight to the library", "diner", "library", "Andre, Evelyn, Kyle, Nadia, Tess", "09:30 to 15:00"),
    (5, "Kessler's to the Kessler house on Pell", "hardware", "kessler_house", "Arnie, Jonah", "four times a day, last at 22:30"),
    (6, "Wash-O-Mat to the library", "laundromat", "library", "Cody, Dani, Elena, Tasha, Wes", "17:00"),
    (7, "The shelter to Birchwood House", "bus_stop", None, "Deb, Dani", "07:00 home, 21:40 out"),
    (8, "Sunny's to the park", "bodega", ("court", 170), "Hana, Ingrid, Luis, Wes", "07:30, 15:30, 18:00"),
    (9, "Dale's to the Lamplight", "dales_garage", "diner", "Dale", "four times a day"),
    (10, "Garrow Street flats to the Wash-O-Mat", "flats_tyler", "laundromat", "Tyler, Deb, Cody", "05:20, 15:00, 18:30"),
    (11, "Nadia's run: top of Pell to the mill gates", "okafor_house", "mill_gate", "Nadia", "06:00"),
    (12, "The ridge: Harlan House to the overlook", "harlan_house", ("ridge", 204), "anyone who wants to be alone", "evening"),
]
# Back doors: a way out of a named building that does not use its front door. Used only by the back way.
BACK_DOORS = [
    # "door" is where the back door stands in the back wall (world x, z), placed where the room inside leaves a way to it:
    # the Lamplight's at the kitchen's far end past the fryers, Kessler's in the back room, the flats' at the end of a
    # passage beside the stair. The game builds the door there (BuildingBuilder.BackWall); the points run from the street
    # through the building to that door and out to the alley.
    {"id": "back_door_diner", "place": "diner", "who": "staff", "door": [-48.9, 17.5], "points": [[-42, 0], [-48.9, 17.5], [-48.9, 37.5]], "what": "The Lamplight's kitchen door onto Lamplight Alley, past the grease drum"},
    {"id": "back_door_laundromat", "place": "laundromat", "who": "anyone", "propped": True, "door": [-14, 17.5], "points": [[-14, 0], [-14, 37.5]], "what": "The Wash-O-Mat's back door, propped open with a brick for the dryer heat"},
    {"id": "back_door_flats_tyler", "place": "flats_tyler", "who": "residents", "door": [-84.3, 19.5], "points": [[-86, 0], [-84.3, 19.5], [-84.3, 37.5]], "what": "The flats' back stair into the back lot with the dead Corolla, and out to the alley"},
    {"id": "back_door_hardware", "place": "hardware", "who": "staff", "door": [37.5, 19.5], "points": [[42, 0], [37.5, 19.5], [37.5, 37.5]], "what": "Kessler's back room and lumber yard onto Kessler Alley"},
    {"id": "back_door_library", "place": "library", "who": "staff", "door": [44, -19.5], "points": [[44, 0], [44, -24], [53, -24]], "what": "The library's staff door to the top of Library Lane"},
    {"id": "back_door_annex", "place": "annex", "who": "anyone", "door": [-30.6, -19.5], "points": [[-30, 0], [-30.6, -19.5], [-30.6, -37]], "what": "Through the Annex car park to Annex Alley"},
]


def trace_trips():
    import plan_backs
    links = {l["id"]: l for l in plan_backs.walk_links()}
    names = {s["id"]: s["name"] for s in STREETS}
    for a in plan_backs._ALLEY_NAMES:
        names[a] = plan_backs._ALLEY_NAMES[a]
    byid = {p["id"]: p for p in P}

    def graph(back, doors=()):
        lines = [(s["id"], line_of(s)) for s in STREETS]
        if back:
            lines += [(l["id"], LineString(l["points"])) for l in links.values()]
            lines += [(b["id"], LineString(b["points"])) for b in BACK_DOORS if b["place"] in doors]
        extra = []
        ends = []
        for t in TRIPS:
            pair = []
            for ref in t[2:4]:
                if ref is None:
                    pair.append(None)
                elif isinstance(ref, tuple):
                    q = axis_point(st(ref[0]), ref[1])[0]
                    extra.append((ref[0], q))
                    pair.append(q)
                else:
                    q = on_street_point(byid[ref])
                    extra.append((byid[ref]["street"], q))
                    pair.append(q)
            ends.append(pair)
        on = {lid: [] for lid, _ in lines}
        geo = dict(lines)
        for lid, L in lines:
            on[lid] += [Point(c) for c in L.coords]
        for i, (ia, A) in enumerate(lines):
            for ib, B in lines[i + 1:]:
                for q in meet(A, B):
                    on[ia].append(q)
                    on[ib].append(q)
        for lid, pt in extra:
            on[lid].append(Point(pt))
        g = {}
        key = lambda q: (round(q.x, 1), round(q.y, 1))
        for lid, qs in on.items():
            L = geo[lid]
            seq = sorted({key(q): L.project(q) for q in qs}.items(), key=lambda kv: kv[1])
            for (ka, da), (kb, db) in zip(seq, seq[1:]):
                d = db - da
                if d < 1e-6:
                    continue
                # the back way: an alley or path costs its length, a street twice that, the built stretch of Mill Street four times
                cost = d * ((6.0 if lid == "mill" else 2.0 if lid in names and lid not in plan_backs._ALLEY_NAMES else 1.0) if back else 1.0)
                g.setdefault(ka, []).append((kb, d, cost, lid))
                g.setdefault(kb, []).append((ka, d, cost, lid))
        return g, ends

    def path(g, a, b):
        a, b = (round(a[0], 1), round(a[1], 1)), (round(b[0], 1), round(b[1], 1))
        dist, prev = {a: 0.0}, {}
        q = [(0.0, a)]
        while q:
            d, n = heapq.heappop(q)
            if n == b:
                break
            if d > dist.get(n, 1e18):
                continue
            for m, real, cost, lid in g.get(n, []):
                nd = d + cost
                if nd < dist.get(m, 1e18):
                    dist[m] = nd
                    prev[m] = (n, real, lid)
                    heapq.heappush(q, (nd, m))
        if b not in prev and a != b:
            return None
        legs = []
        n = b
        while n != a:
            p, real, lid = prev[n]
            if legs and legs[-1][0] == lid:
                legs[-1][1] += real
            else:
                legs.append([lid, real])
            n = p
        legs.reverse()
        return legs

    def describe(legs):
        out = []
        for lid, m in legs:
            if m < 1.5:
                continue
            l = links.get(lid) or next((b for b in BACK_DOORS if b["id"] == lid), None)
            row = {"along": names.get(lid) or (l.get("what") or l.get("why") or lid if l else lid), "id": lid, "metres": round(m)}
            if l and l.get("who_sees_you"):
                row["who_sees_you"] = l["who_sees_you"]
            out.append(row)
        return out

    gs, ends = graph(False)
    rows = []
    for t, (a, b) in zip(TRIPS, ends):
        gb, _ = graph(True, doors=[r for r in t[2:4] if isinstance(r, str)])
        row = {"rank": t[0], "trip": t[1], "who": t[4], "when": t[5]}
        if b is None:
            row["by_bus"] = "From the Mill Street shelter round the loop (Pell, Ash, Depot Road, Mill, Court, Linden, Garrow, Ridge, Alder) and out Corbin Road. On foot it is 0 m: they wait at the shelter, in view of the Lamplight's window and the library bench."
            rows.append(row)
            continue
        pub, back = path(gs, a, b), path(gb, a, b)
        pm = sum(m for _, m in pub)
        bm = sum(m for _, m in back)
        row["public"] = {"metres": round(pm), "minutes": round(pm / WALK / 60, 1), "legs": describe(pub),
                         "on_mill_street_m": round(sum(m for lid, m in pub if lid == "mill"))}
        same = [l for l, m in pub if m > 1.5] == [l for l, m in back if m > 1.5]
        row["back"] = None if same else {"metres": round(bm), "minutes": round(bm / WALK / 60, 1), "legs": describe(back),
                                         "on_mill_street_m": round(sum(m for lid, m in back if lid == "mill"))}
        # the same trip for someone who is not staff: no kitchen door, no staff door. They start from the alley mouth.
        staff = [d["place"] for d in BACK_DOORS if d["who"] == "staff" and d["place"] in t[2:4]]
        if staff and row["back"]:
            used = [d["id"] for d in BACK_DOORS if d["who"] == "staff" and any(lid == d["id"] for lid, m in back)]
            if used:
                row["back"]["staff_doors"] = used
                row["back"]["open_to"] = "only those who work there"
                gc, _ = graph(True, doors=[r for r in t[2:4] if isinstance(r, str) and r not in staff])
                bc = path(gc, a, b)
                cm = sum(m for _, m in bc)
                same_c = [l for l, m in pub if m > 1.5] == [l for l, m in bc if m > 1.5]
                row["back_for_customers"] = None if same_c else {
                    "metres": round(cm), "minutes": round(cm / WALK / 60, 1), "legs": describe(bc), "on_mill_street_m": round(sum(m for lid, m in bc if lid == "mill")),
                    "note": "By the front door and round by the nearest alley mouth: a customer cannot use the kitchen or the staff door."}
        rows.append(row)
    return rows


# The privacy ladder (Step 11): every rung in every district, as ids that exist in this plan.
PRIVACY = {
    "core": {"public": ["street:mill", "place:bus_stop", "place:bench"], "half_public": ["place:laundromat", "place:diner"],
             "back": ["alley:lamplight_alley", "alley:kessler_alley", "alley:annex_alley"], "hidden": ["area:back_lot", "link:sl_passage", "alley:the_cut"]},
    "flats": {"public": ["street:tanner", "street:ash", "place:bodega"], "half_public": ["place:stop_school", "place:school", "lots: front porches and steps on Tanner and Ash"],
              "back": ["alley:coke_alley", "alley:slag_alley", "alley:library_lane", "alley:water_alley", "alley:the_cut"],
              "hidden": ["area:south_meadow", "area:tannery_ruin", "link:branch_walk", "block:east_3"]},
    "rail": {"public": ["place:level_crossing", "place:rail_yard_gate"], "half_public": ["place:bar", "place:dales_garage"],
             "back": ["area:coal_lumber", "link:voss_cut", "link:footbridge"], "hidden": ["area:under_bypass", "link:river_path", "link:siding_path", "area:flood_plain"]},
    "ridge": {"public": ["street:linden", "area:park", "place:church"], "half_public": ["place:stop_park", "place:rectory", "lots: porches on Linden, Laurel and Ridge"],
              "back": ["alley:orchard_lane", "alley:laurel_lane"], "hidden": ["area:overlook", "link:woods_path", "area:north_woods", "area:park_bank"]},
}


def check_privacy(backs):
    have = {"street": {s["id"] for s in STREETS}, "place": {p["id"] for p in P}, "area": {a["id"] for a in AREAS},
            "alley": {a["id"] for a in backs["alleys"]}, "link": {l["id"] for l in backs["links"]}, "block": {b["id"] for b in backs["blocks"]},
            "event": {e["id"] for e in backs["loss_events"] if e["lots"]}}
    bad = []
    for d, rungs in PRIVACY.items():
        for rung, refs in rungs.items():
            if not refs:
                bad.append("privacy ladder: %s has no %s place" % (d, rung))
            for r in refs:
                k, _, v = r.partition(":")
                if k in have and v not in have[k]:
                    bad.append("privacy ladder names something that is not in the plan: " + r)
    return bad


def check_grain():
    """Each district's lots differ from each other district's in at least four of the grain settings."""
    import plan_backs
    main = {"core": "core", "flats": "flats", "rail": "rail", "ridge": "ridge"}
    keys = ["lot_w", "setback", "bld_d", "side_gap", "storeys", "kinds", "street_trees", "backs"]
    bad, table = [], {}
    ids = list(main)
    for i, a in enumerate(ids):
        for b in ids[i + 1:]:
            n = sum(1 for k in keys if plan_backs.GRAIN[main[a]][k] != plan_backs.GRAIN[main[b]][k])
            table["%s / %s" % (a, b)] = n
            if n < 4:
                bad.append("districts %s and %s differ in only %d grain settings" % (a, b, n))
    return bad, table

# ---------------------------------------------------------------- checks

KEEP_IDS = ["diner", "library", "laundromat", "bench", "bus_stop", "flats_tyler", "flats_elena", "hardware", "annex"]
# Built Core Strip and named places as they were (street, side, order). Checked so nothing the people depend on moves.
FROZEN_CORE = {"flats_tyler": -86, "diner": -42, "laundromat": -14, "bus_stop": 14, "hardware": 42, "sam_house": 62, "annex": -30,
               "savings_loan": 20, "library": 44, "bench": 57, "flats_elena": 84}


def check(geo, areas):
    problems = []
    rects = [(p["id"], Polygon(geo[p["id"]]["rect"])) for p in P if geo[p["id"]]["rect"]]
    spolys = {s["id"]: street_poly(s) for s in STREETS}
    for i, (ia, ra) in enumerate(rects):
        for ib, rb in rects[i + 1:]:
            if ra.intersection(rb).area > 0.05:
                problems.append("buildings overlap: %s and %s" % (ia, ib))
        for sid, sp in spolys.items():
            if ra.intersection(sp).area > 0.05:
                problems.append("building %s sits on %s" % (ia, sid))
        for a in AREAS:
            if a["kind"] in OUTER_KINDS:
                continue
            if ra.intersection(areas[a["id"]]).area > 0.05:
                problems.append("building %s overlaps area %s" % (ia, a["id"]))
    for a in AREAS:
        if a["kind"] in OUTER_KINDS:
            continue
        for sid, sp in spolys.items():
            if areas[a["id"]].intersection(sp).area > 0.5:
                problems.append("area %s overlaps street %s" % (a["id"], sid))
    for p in P:
        s = st(p["street"])
        k = _ax(s)
        lo, hi = sorted([s["start"][k], s["end"][k]])
        if not lo <= p["at"] <= hi:
            problems.append("place %s is off the end of %s" % (p["id"], s["id"]))
        want = ("north", "south") if horizontal(s) else ("east", "west")
        if p["side"] not in want:
            problems.append("place %s has side %s on %s" % (p["id"], p["side"], s["id"]))
    ids = [p["id"] for p in P]
    for keep in KEEP_IDS:
        if keep not in ids:
            problems.append("missing kept id " + keep)
    byid = {p["id"]: p for p in P}
    for pid, at in FROZEN_CORE.items():
        if byid[pid]["street"] != "mill" or byid[pid]["at"] != at:
            problems.append("built Core Strip place moved: " + pid)
    for s in STREETS:
        if not s.get("layer") or not s.get("why"):
            problems.append("street without a layer or a why: " + s["id"])
    for a in AREAS:
        if a["id"] not in ("park", "cemetery", "rail_yard", "mainline", "river", "riverbank", "ball_field", "ash_tip", "salvage", "overpass",
                           "under_bypass", "schoolyard", "water_tower", "back_lot", "annex_car_park", "rail_yard_apron") and not a.get("why"):
            problems.append("area without a why: " + a["id"])
    if pts(st("mill")) != [[-104, 0], [104, 0]]:
        problems.append("the built stretch of Mill Street moved")
    return problems


def world_places():
    """New place ids in world.json's own shape, for whoever owns world.json to paste."""
    have = {"diner", "diner_door", "library", "library_table", "library_door", "bench", "bus_stop", "laundromat_door",
            "flats_tyler_door", "flats_elena_door", "player_home_door"}
    rows = []

    def add(pid, name, public, visible=True):
        if pid in have:
            return
        have.add(pid)
        row = {"id": pid, "name": name, "public": public}
        if not visible:
            row["visible"] = False
        rows.append(row)

    add("rick_home_door", "the flat over the Lamplight", False, False)
    add("hardware", "Kessler's Hardware", True)
    add("hardware_door", "the step outside Kessler's Hardware", True)
    add("hardware_back", "the back room at Kessler's", False)
    add("flats_chloe_door", "the flat above Kessler's Hardware", False, False)
    add("sam_home_door", "the house on Mill Street past Kessler's", False, False)
    add("annex", "the Corbin County Annex", True)
    add("annex_door", "the car park outside the Annex", True)
    add("kessler_house_door", "the Kessler house on Pell Street", False, False)
    add("okafor_house_door", "Ruth Okafor's house at the top of Pell Street", False, False)
    add("flats_dani_door", "the flat over the closed shop on Mill Street", False, False)
    add("bar", "the Millrace", True)
    add("bar_door", "the sidewalk outside the Millrace", True)
    add("flats_marcus_door", "the duplex by the Mill Street crossing", False, False)
    add("rail_yard", "the rail yard", False)
    add("rail_yard_gate", "the rail yard gate", True)
    add("dales_garage", "Dale's garage", True)
    add("bus_depot", "the county bus yard", False)
    add("bus", "Sam's bus", True)
    add("care_home", "Birchwood House", False, False)
    add("bodega", "Sunny's Corner Market", True)
    add("mill_gate", "the old mill gates", True)
    add("park", "Memorial Park", True)
    return rows

# ---------------------------------------------------------------- output


def lines_out():
    return {"river": RIVER, "weir": WEIR, "millrace": MILLRACE, "tailrace": TAILRACE, "railway": RAILWAY, "route9": ROUTE9,
            "pylons": PYLONS, "creek": CREEK, "branch": BRANCH}


def main():
    resolve_tokens()
    geo = {p["id"]: place_geometry(p) for p in P}
    areas = area_polys()
    problems = check(geo, areas)
    import plan_backs
    backs = plan_backs.build(globals(), geo, areas)
    problems += backs["problems"]
    rows = walk_report()
    street_rows = walk_report(include_links=False)
    loop = loop_length()
    for r, sr in zip(rows, street_rows):
        r["by_street"] = sr["metres"]
        if sr["change"] is not None and abs(sr["change"]) > TOLERANCE:
            problems.append("walk off by %+.0f%% by street: %s" % (sr["change"] * 100, r["walk"]))
    if abs(loop - BASELINE_LOOP) / BASELINE_LOOP > TOLERANCE:
        problems.append("bus loop %d m against %d before" % (loop, BASELINE_LOOP))
    trips = trace_trips()
    for t in trips:
        if t["rank"] in (3, 5, 8, 9, 10, 11, 12) and not t.get("back"):
            problems.append("no back way for trip %d: %s" % (t["rank"], t["trip"]))
    problems += check_privacy(backs)
    grades = {}
    for s in STREETS:
        L = line_of(s)
        worst, d = 0.0, 0.0
        while d + 20 <= L.length:
            a, b = L.interpolate(d), L.interpolate(d + 20)
            worst = max(worst, abs(height(a.x, a.y) - height(b.x, b.y)) / 20.0)
            d += 5
        grades[s["id"]] = round(worst * 100, 1)
        if worst > (0.16 if s["sidewalk_width"] > 0 else 0.2):
            problems.append("street %s climbs at %.0f in 100" % (s["id"], worst * 100))
    for l in backs["lots"]:
        b = l.get("building")
        if b:
            hs = [height(x, z) for x, z in b["footprint"]]
            b["ground_fall_m"] = round(max(hs) - min(hs), 1)
            if max(hs) - min(hs) > 3.0 and not b.get("place") and l["grain"] != "rail":
                problems.append("building on %s stands on %.1f m of fall" % (l["id"], max(hs) - min(hs)))
    gbad, gtable = check_grain()
    problems += gbad
    out = {
        "id": "harlan_mills",
        "name": "Harlan Mills",
        "version": 2,
        "grid": "Metres. x east, z north. Mill Street's built centre is 0,0 and it runs along x. Streets are polylines; `axis` says which coordinate `at` measures (x on an east-west street, z on a north-south one).",
        "bounds": {"x": [-720, 460], "z": [-600, 440], "walkable_x": [-460, 400], "walkable_z": [-460, 380]},
        "keep_anchors": ["diner", "diner_door", "library", "library_door", "library_table", "laundromat_door",
                         "player_home_door", "player_spawn", "bus_stop", "bench", "flats_tyler_door", "flats_elena_door"],
        "districts": DISTRICTS,
        "streets": STREETS,
        "intersections": intersections(),
        "lines": lines_out(),
        "terrain": dict(TERRAIN, spot_heights=[{"at": [x, z], "what": w, "metres": round(height(x, z), 1)} for w, x, z in [
            ("the river at the mill", -412, 0), ("the mill gate", -326, -9), ("the crossing", -258, 0), ("the Millrace", -197, 8), ("the Lamplight", -42, 0),
            ("the library bench", 57, -5), ("the last streetlight", 296, 18), ("Sunny's", -90, -126), ("the school", -52, -240),
            ("Furnace and Court", 2, -330), ("Tanner Run below Court", 0, -402), ("Furnace and Lowell", 253, -330), ("the park gate", 2, 184),
            ("the park's north gate", 0, 266), ("St. Brigid's", -104, 300), ("the overlook bench", 206, 256), ("the water tower", 106, 338),
            ("top of the far bank", -620, 0), ("Tanner Hill", 0, -560)]]),
        "edges": EDGES,
        "places": [],
        "areas": AREAS,
        "blocks": backs["blocks"],
        "alleys": backs["alleys"],
        "lots": backs["lots"],
        "trees": backs["trees"],
        "ground": backs["ground"],
        "views": backs["views"],
        "overlook": backs["overlook"],
        "steps_view": backs["steps_view"],
        "loss_events": backs["loss_events"],
        "off_map": OFFMAP,
        "bus": BUS,
        "home_shells": HOME_SHELLS,
        "interiors": [{"id": i, "name": n, "state": s} for i, n, s in INTERIORS],
        "world_places": world_places(),
        "walk_times": {"speed_m_per_s": WALK, "routes": rows, "bus_loop_metres": loop, "bus_loop_before": BASELINE_LOOP},
        "trips": trips,
        "back_doors": BACK_DOORS,
        "privacy_ladder": PRIVACY,
        "grain_differences": gtable,
        "steepest_grade_percent_by_street": grades,
        "stats": backs["stats"],
    }
    for p in P:
        q = dict(p)
        g = geo[p["id"]]
        q["center"] = [round(v, 2) for v in g["center"]]
        q["door"] = [round(v, 2) for v in g["door"]]
        q["facing"] = [round(v, 3) for v in g["face"]]
        if g["rect"]:
            q["footprint"] = [[round(v, 2) for v in c] for c in g["rect"]]
        out["places"].append(q)
    with open(os.path.join(HERE, "harlan_mills.json"), "w", encoding="utf-8") as fh:
        json.dump(out, fh, indent=1, ensure_ascii=False)
    with open(os.path.join(HERE, "walk_times.txt"), "w", encoding="utf-8") as fh:
        fh.write("%-58s %8s %8s %8s %7s\n" % ("walk", "before", "street", "any way", "change"))
        for r in rows:
            fh.write("%-58s %6d m %6d m %6d m %+6.0f%%\n" % (r["walk"], r["before"], r["by_street"], r["metres"], 100.0 * (r["by_street"] - r["before"]) / r["before"]))
        fh.write("Bus loop: %d m (before %d m)\n" % (loop, BASELINE_LOOP))
        fh.write("\nThe ten most travelled trips, traced (plus Nadia's run and the Ridge's hidden walk)\n")
        for t in trips:
            if t.get("by_bus"):
                fh.write("%2d. %s: by bus\n" % (t["rank"], t["trip"]))
                continue
            fh.write("%2d. %s\n    public %4d m (%.1f min): %s\n" % (t["rank"], t["trip"], t["public"]["metres"], t["public"]["minutes"],
                     ", ".join("%s %d m" % (l["along"] if len(l["along"]) < 40 else l["id"], l["metres"]) for l in t["public"]["legs"])))
            if t.get("back"):
                fh.write("    back   %4d m (%.1f min): %s\n" % (t["back"]["metres"], t["back"]["minutes"],
                         ", ".join("%s %d m" % (l["along"] if len(l["along"]) < 40 else l["id"], l["metres"]) for l in t["back"]["legs"])))
            else:
                fh.write("    back   none: the public way is the only sensible way\n")
        fh.write("Problems: %s\n" % (problems or "none"))
    import plan_draw
    plan_draw.draw_all(globals(), out, geo, areas, backs)
    for r in rows:
        print("%-58s %5d -> %5d m (any way %5d m)" % (r["walk"], r["before"], r["by_street"], r["metres"]))
    print("bus loop", loop, "m (before %d)" % BASELINE_LOOP)
    for k, v in backs["stats"].items():
        print(k, v)
    print("PROBLEMS:" if problems else "no problems", *problems, sep="\n  ")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
