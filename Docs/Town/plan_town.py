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
     "look": "Three-storey brick walk-ups and company doubles, basement windows at the sidewalk, chain-link, a corner market on every other block.",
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
     "points": [[-104, 0], [-258, 0], [-326, -9.5]], "road_width": 8, "sidewalk_width": 2.5,
     "why": "Mill Street was laid from the mill gate. West of the crossing it bends 8 degrees to meet the gate square, so from anywhere on the Core Strip the stack stands dead centre at the end of the street."},
    {"id": "mill", "name": "Mill Street", "district": "core", "axis": "x", "points": [[-104, 0], [104, 0]], "road_width": 8, "sidewalk_width": 3.5,
     "note": "The built Core Strip. Positions on it are unchanged."},
    {"id": "mill_east", "name": "Mill Street", "district": "flats", "axis": "x", "points": [[104, 0], [168, 0], [230, 6]], "road_width": 8, "sidewalk_width": 2.5,
     "why": "East of Pell, Mill Street stops being the company's street and takes the line of the old Corbin turnpike, which was there first."},
    {"id": "corbin_road", "name": "Corbin Road", "district": "flats", "axis": "x", "points": [[230, 6], [300, 20], [380, 34]], "road_width": 7, "sidewalk_width": 0,
     "why": "The county turnpike is older than the town. It leaves at its own angle, climbing east up the valley of Tanner Run.",
     "note": "Gravel shoulders, no sidewalk. The built map ends by the last streetlight. The county road runs on: Birchwood House at about 3.8 km, the town line just past it, Corbin Falls 40 minutes by bus."},
    {"id": "garrow", "name": "Garrow Street", "district": "flats", "axis": "z", "points": [["@ridge", -104], [-104, -330]], "road_width": 7, "sidewalk_width": 2.5,
     "why": "The surveyor's west line, set on St. Brigid's door: straight from the steeple at the top to the school at the bottom."},
    {"id": "court", "name": "Court Street", "district": "core", "axis": "z", "points": [[2, 170], [2, -330]], "road_width": 7, "sidewalk_width": 3,
     "why": "The stem of the T: from the Flats up across Mill Street to the war memorial at the park gate."},
    {"id": "pell", "name": "Pell Street", "district": "flats", "axis": "z", "points": [[104, 0], [104, -338]], "road_width": 7, "sidewalk_width": 2.5,
     "note": "Runs downhill south from Mill Street. Its top, by Mill, is where the Marshes, the Kesslers, the Ameses and Ruth Okafor live."},
    {"id": "alder", "name": "Alder Road", "district": "ridge", "axis": "z", "points": [[104, 0], [104, 100], ["@ridge", 132]], "road_width": 7, "sidewalk_width": 2.5,
     "why": "Pell's line carried up the hill as far as the old farm gate, then the farm lane's slant to the top. Rick sold his house on it after the divorce."},
    {"id": "lowell", "name": "Lowell Street", "district": "flats", "axis": "z", "points": [[230, 6], [230, -338]], "road_width": 7, "sidewalk_width": 2,
     "why": "The east line of the 1920s addition. Past it the town was going to grow, and never did."},
    {"id": "depot", "name": "Depot Road", "district": "rail", "axis": "z",
     "points": [[-236, 252], [-222, 150], [-215, 60], [-214, 0], [-217, -60], [-226, -130], [-248, -220], [-270, -292]],
     "road_width": 7, "sidewalk_width": 1.5,
     "why": "The wagon road to Harlan's dam, older than every street it crosses. It follows the river and the railway, not the grid, and the grid meets it at odd angles."},
    {"id": "ridge", "name": "Ridge Avenue", "district": "ridge", "axis": "x",
     "points": [[-160, 258], [-120, 272], [-60, 284], [30, 290], [100, 287], [150, 281], [190, 272], [242, 260]], "road_width": 7, "sidewalk_width": 3,
     "why": "Follows the contour along the shoulder of the ridge, so it never quite meets the grid streets square."},
    {"id": "linden", "name": "Linden Street", "district": "ridge", "axis": "x", "points": [[-104, 170], ["@alder", 170]], "road_width": 7, "sidewalk_width": 3,
     "why": "The last street of the grid. North of it the hill wins."},
    {"id": "spring", "name": "Spring Street", "district": "core", "axis": "x", "points": [[-104, 88], [104, 88]], "road_width": 6.5, "sidewalk_width": 2,
     "why": "Cut through in 1902 when the Core filled up, along the line of the spring that fed the first houses. Halves the deep blocks between Mill and Linden."},
    {"id": "orchard", "name": "Orchard Street", "district": "ridge", "axis": "x",
     "points": [[104, 52], [160, 60], [214, 62], [250, 45], ["@corbin_road", 268]], "road_width": 6.5, "sidewalk_width": 2,
     "why": "Laid over the Harlan family's orchard after 1900. It curls round the slope and drops back to Corbin Road."},
    {"id": "laurel", "name": "Laurel Street", "district": "ridge", "axis": "x",
     "points": [["@alder", 185], [175, 196], [222, 214], [242, 260]], "road_width": 6.5, "sidewalk_width": 2,
     "why": "The managers' street. It follows the contour round the shoulder of the hill to meet Ridge Avenue at the top."},
    {"id": "hill_lane", "name": "Kraus Lane", "district": "ridge", "axis": "z",
     "points": [[242, 260], [258, 200], [264, 130], [250, 45]], "road_width": 4.5, "sidewalk_width": 0, "surface": "gravel",
     "why": "The farm track down to the Kraus farm, older than the streets either side of it. Gravel, no kerbs: the edge of the town on the hill."},
    {"id": "tanner", "name": "Tanner Street", "district": "flats", "axis": "x", "points": [["@depot", -120], [104, -120]], "road_width": 7, "sidewalk_width": 2.5,
     "why": "Stops dead at the railway fence. The footbridge carries it over the tracks to the old mill siding. Named for the tannery that stood on Tanner Run."},
    {"id": "tanner_east", "name": "Tanner Street", "district": "flats", "axis": "x", "points": [[104, -128], [230, -128]], "road_width": 7, "sidewalk_width": 2.5,
     "why": "The 1920s addition was set out from a different stake: Tanner jogs 8 m where it crosses Pell."},
    {"id": "ash", "name": "Ash Street", "district": "flats", "axis": "x", "points": [["@depot", -230], [104, -230]], "road_width": 7, "sidewalk_width": 2.5,
     "why": "Stops at the railway fence. There is a gap in the fence and a worn path across the tracks to the flood plain."},
    {"id": "ash_east", "name": "Ash Street", "district": "flats", "axis": "x", "points": [[104, -238], [230, -238]], "road_width": 7, "sidewalk_width": 2.5,
     "why": "Jogs 8 m at Pell like Tanner."},
    {"id": "furnace", "name": "Furnace Street", "district": "flats", "axis": "x", "points": [[-104, -330], [104, -330]], "road_width": 6, "sidewalk_width": 2},
    {"id": "furnace_east", "name": "Furnace Street", "district": "flats", "axis": "x", "points": [[104, -338], [230, -338]], "road_width": 6, "sidewalk_width": 2,
     "why": "The emptiest street in town. Kerbs, hydrants and two streetlights for houses that are mostly gone."},
    {"id": "tower_lane", "name": "Tower Lane", "district": "ridge", "axis": "z", "points": [["@ridge", 100], [106, 326]], "road_width": 4, "sidewalk_width": 0,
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
    {"street": "furnace", "at": [-104, -330], "kind": "edge", "what": "South edge: rough meadow down to Tanner Run's ditch, the ball field on the flood plain beyond."},
    {"street": "lowell", "at": [230, -338], "kind": "edge", "what": "South-east corner. The street peters out into meadow and the line of pylons."},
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
place(id="mill_gate", name="Harlan Paper Company gates", district="rail", street="mill_west", at=-326, side="north", kind="spot", public=True,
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
place(id="stop_depot", name="Depot Road stop", district="rail", street="depot", at=-15, side="west", kind="spot", prop="bus_shelter", public=True)

# Low-Rent Flats
place(id="bodega", name="Sunny's Corner Market", district="flats", street="tanner", at=-90, side="south", frontage=12, depth=10, storeys=2,
      enterable=True, public=True, interior="bodega", hours="06:00-midnight daily", staff=["Sunny Gill (owner)", "Priya Gill (after school)"],
      doors=[{"anchor": "gill_home_door", "offset": -4.5, "what": "Side door and stair to the Gills' flat above the shop"}], home="tenement_two_bed", residents=["Sunny Gill", "Priya Gill"],
      note="Corner of Garrow and Tanner, two minutes from Tyler's door. Loosies under the counter, lottery, milk at a mark-up.")
place(id="school", name="Harlan Mills Consolidated School", district="flats", street="ash", at=-52, side="south", frontage=56, depth=24, storeys=2,
      public=True, hours="Mon-Fri 08:00-15:00", note="Kindergarten to eighth grade. Cody, 11. Yard backs onto Furnace Street. Facade.")
place(id="stop_school", name="Ash and Garrow stop", district="flats", street="ash", at=-80, side="south", kind="spot", prop="bus_shelter", public=True)
place(id="stop_pell", name="Ash and Pell stop", district="flats", street="ash_east", at=120, side="south", kind="spot", prop="bus_shelter", public=True)

# North Ridge and Park
place(id="stop_park", name="Park gate stop", district="ridge", street="linden", at=20, side="north", kind="spot", prop="bus_shelter", public=True,
      note="By the war memorial at the park's south gate.")
place(id="church", name="St. Brigid's", district="ridge", street="ridge", at=-104, side="north", frontage=18, depth=30, storeys=2,
      public=True, hours="Mass Sunday 10:00, open for funerals", note="At the head of Garrow Street, so its steeple closes the view all the way up from the school. Cemetery beside it, running up into the woods.")
place(id="ridge_lookout", name="Ridge lookout", district="ridge", street="ridge", at=200, side="south", kind="spot", prop="bench", public=True,
      note="Bench at the east end of Ridge Avenue looking down over the whole town: the stack, the yard floodlights, the Lamplight sign.")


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
    {"id": "pylons_flood", "points": [[-330, -110], [-372, -260], [-420, -400], [-470, -560]], "spacing": 150,
     "what": "A second line follows the flood plain south from the mill's old substation."},
]

CREEK = {"id": "tanner_run", "name": "Tanner Run", "width": 3,
         "points": [[460, -10], [380, -60], [320, -160], [292, -280], [262, -380], [180, -402], [40, -404], [-120, -398], [-230, -384],
                    [-330, -370], [-430, -368], [-494, -380]],
         "culverts": [[262, -380], [-230, -384], [-330, -370]],
         "why": "Comes down the valley the turnpike climbs, skirts the south edge of town in a ditch and goes under Depot Road and the tracks in culverts to the river. The tannery that named Tanner Street stood on it."}

# ---------------------------------------------------------------- areas (open outlines)
# `outline` is given, or made from a line (`from_line`) or a band between two lines (`band`) when the plan loads.

AREAS = [
    {"id": "park", "name": "Memorial Park", "district": "ridge", "kind": "park", "outline": [[-70, 184], [70, 184], [70, 266], [-70, 266]],
     "contents": ["basketball court with chain nets (south-west corner)", "bandstand (centre)", "war memorial at the south gate, at the head of Court Street",
                  "six benches on the paths", "bare maples and oaks in loose groups", "a drinking fountain shut off for winter",
                  "steps up the bank from the north gate to Ridge Avenue"],
     "walkable": True, "gates": [[2, 184], [0, 266], [-70, 225], [70, 225]]},
    {"id": "cemetery", "name": "St. Brigid's cemetery", "district": "ridge", "kind": "cemetery",
     "outline": [[-92, 300], [-30, 307], [16, 311], [18, 364], [-94, 360]],
     "walkable": True, "gates": [[-92, 302]], "contents": ["rows of headstones climbing into the woods", "a memorial to the mill's dead", "dark yews and a cedar among the graves"]},
    {"id": "rail_yard", "name": "Corbin and Northern rail yard", "district": "rail", "kind": "rail_yard",
     "outline": [[-261, 62], [-222, 62], [-232, 175], [-276, 175]],
     "walkable": False, "anchor": "rail_yard", "contents": ["six sidings fanning off the mainline", "boxcars and hoppers", "the yard office by the gate", "floodlight masts", "the yard engine"]},
    {"id": "mainline", "name": "Mainline tracks", "district": "rail", "kind": "tracks", "from_line": "mainline",
     "walkable": False, "contents": ["two tracks on a long S-curve, freights at about 05:10, 11:15, 16:50 and 23:30", "weeds through the ballast", "birch and sumac along the fences"]},
    {"id": "papermill", "name": "Harlan Paper Company mill (closed)", "district": "rail", "kind": "industrial",
     "outline": [[-392, 74], [-338, 72], [-334, -22], [-342, -104], [-398, -104], [-400, -20]],
     "walkable": False, "contents": ["the long machine hall over the race", "the brick stack, 45 m, on Mill Street's line", "the dry millrace channel", "loading docks onto the old siding", "the gate square at the end of Mill Street"],
     "stack": [-372, 0],
     "buildings": [
         {"id": "machine_hall_north", "what": "No. 2 machine hall, over the race", "outline": [[-390, 16], [-354, 16], [-354, 66], [-390, 66]], "storeys": 3},
         {"id": "boiler_house", "what": "Boiler house at the foot of the stack", "outline": [[-384, -12], [-360, -12], [-360, 12], [-384, 12]], "storeys": 3},
         {"id": "finishing_hall", "what": "Finishing hall, the last part to close", "outline": [[-392, -96], [-350, -96], [-350, -16], [-392, -16]], "storeys": 2},
         {"id": "mill_office", "what": "The mill office by the gate, windows boarded", "outline": [[-350, 4], [-340, 4], [-340, 20], [-350, 20]], "storeys": 2},
         {"id": "warehouse_dock", "what": "Paper warehouse on the old siding", "outline": [[-346, -90], [-338, -90], [-338, -30], [-346, -30]], "storeys": 1}]},
    {"id": "river", "name": "Corbin River", "district": "rail", "kind": "water", "from_line": "river", "walkable": False},
    {"id": "riverbank", "name": "The river bank", "district": "rail", "kind": "bank", "from_line": "river_bank", "walkable": True,
     "contents": ["mud, stones and drift", "sycamores and willows leaning over the water", "a fisherman's path below the weir", "tyres and a shopping cart"]},
    {"id": "flood_plain", "name": "The flood plain", "district": "rail", "kind": "flood_plain", "band": ["mainline", "river", -112, -560],
     "walkable": True,
     "why": "When the river swung west below the mill it left a strip of low ground between the water and the tracks. It floods most springs, so nothing was ever built on it.",
     "contents": ["the old ball field with a backstop and no bases", "an ash tip from the mill's boilers, grown over with birch", "a line of pylons", "a worn path from the gap in the fence at the end of Ash Street"]},
    {"id": "ball_field", "name": "Mill League field", "district": "rail", "kind": "ball_field",
     "outline": [[-392, -228], [-340, -214], [-322, -262], [-350, -292], [-394, -280]], "walkable": True,
     "contents": ["a rusted backstop", "no bases", "a bench with no seat boards"]},
    {"id": "ash_tip", "name": "The ash tip", "district": "rail", "kind": "tip",
     "outline": [[-430, -312], [-392, -304], [-376, -346], [-404, -380], [-440, -358]], "walkable": True,
     "contents": ["a low hill of boiler ash and clinker", "birch scrub grown over it", "kids' tracks"]},
    {"id": "salvage", "name": "Pruitt Salvage yard", "district": "rail", "kind": "yard",
     "outline": [[-264, -240], [-271, -268], [-280, -300], [-330, -300], [-312, -262], [-298, -240]], "walkable": False},
    {"id": "overpass", "name": "Route 9 bypass", "district": "rail", "kind": "overpass", "from_line": "route9",
     "walkable": False, "contents": ["concrete deck on piers over the river, the tracks and Depot Road", "then an embankment north across the top of the town", "trucks heard more than seen"]},
    {"id": "under_bypass", "name": "Under the bypass", "district": "rail", "kind": "waste", "outline": [[-218, 176], [-170, 186], [-158, 204], [-216, 198]],
     "walkable": True, "contents": ["dry dirt under the deck", "a couch", "spray paint on the piers", "bottles"]},
    {"id": "coal_lumber", "name": "Voss Coal and Lumber (closed)", "district": "rail", "kind": "yard",
     "outline": [[-182, 30], [-122, 30], [-122, 142], [-150, 156], [-182, 150]], "walkable": False,
     "why": "The coal and lumber yard stood between Depot Road and the first houses because the coal came off the railway. Shut since the mill shut.",
     "contents": ["coal bins of railway sleepers", "a long open lumber shed with a sagging roof", "a weighbridge office", "nettles"]},
    {"id": "wood_yard", "name": "The wood yard", "district": "rail", "kind": "yard",
     "outline": [[-392, 80], [-336, 76], [-276, 100], [-286, 168], [-404, 150]], "walkable": False,
     "why": "Where the pulpwood came off the railway and was stacked before it went into the mill. An empty plain of concrete and bark now.",
     "contents": ["cracked concrete and old bark", "a gantry crane frozen in place", "the headgate of the race at the river end"]},
    {"id": "annex_car_park", "name": "Annex car park", "district": "core", "kind": "car_park", "outline": [[-52, -19.5], [-39.5, -19.5], [-39.5, -7.5], [-52, -7.5]],
     "walkable": True, "anchor": "annex_car_park", "contents": ["eight bays, two marked COUNTY", "a bin for the clinic's sharps"]},
    {"id": "rail_yard_apron", "name": "Rail yard gate apron", "district": "rail", "kind": "apron", "outline": [[-236, 107], [-224.5, 107], [-224.5, 117], [-236, 117]],
     "walkable": True, "anchor": "rail_yard"},
    {"id": "river_woods", "name": "The river woods", "district": "rail", "kind": "woods",
     "outline": [[-436, 176], [-300, 196], [-306, 300], [-318, 440], [-440, 440]], "walkable": False,
     "why": "North of the bypass the valley side between the river and the tracks was never cleared.",
     "contents": ["bare sycamore, ash and box elder", "a path the fishermen use up to the pool above the weir"]},
    {"id": "schoolyard", "name": "School yard", "district": "flats", "kind": "yard", "outline": [[-78, -322], [-26, -322], [-26, -262], [-78, -262]],
     "walkable": False, "contents": ["blacktop, a hoop, a fence"]},
    {"id": "water_tower", "name": "Water tower", "district": "ridge", "kind": "landmark", "outline": [[94, 328], [118, 328], [118, 348], [94, 348]],
     "walkable": False, "contents": ["HARLAN MILLS in faded letters", "a locked ladder"], "why": "On the top of the ridge on Pell Street's line, so it closes the view north up Pell and Alder."},
    {"id": "back_lot", "name": "Back lot behind the Garrow Street flats", "district": "core", "kind": "lot", "outline": [[-94, 20.5], [-78, 20.5], [-78, 34], [-94, 34]],
     "walkable": True, "contents": ["the dead '97 Corolla", "bins", "a washing line"], "note": "Reached from Garrow Street and from Lamplight Alley."},
    {"id": "south_meadow", "name": "The bottoms", "district": "flats", "kind": "meadow",
     "outline": [[-98, -335], [104, -335], [104, -343], [276, -343], [276, -440], [-160, -440], [-215, -380], [-232, -330], [-160, -333]], "walkable": True,
     "why": "Below Furnace Street the ground drops to Tanner Run's ditch. Too wet to build on, so it was left as rough meadow.",
     "contents": ["rough meadow and goldenrod stalks", "paths worn down to the ditch", "a dumped mattress"]},
    {"id": "east_fields", "name": "Kraus farm fields", "district": "flats", "kind": "field",
     "outline": [[276, 22], [460, 50], [460, -560], [300, -560], [276, -380]], "walkable": False,
     "why": "The town was meant to grow east over the Kraus farm. It never did; the fields went to scrub, then to hay again.",
     "contents": ["stubble and scrub fields", "hedgerows of hawthorn and ash", "the pylons", "a collapsed hay barn"]},
    {"id": "north_woods", "name": "The ridge woods", "district": "ridge", "kind": "woods",
     "outline": [[-210, 270], [-160, 270], [-120, 290], [-96, 300], [-96, 366], [20, 368], [24, 312], [80, 302], [92, 324], [120, 324], [140, 300],
                 [196, 290], [250, 276], [280, 210], [300, 140], [340, 160], [380, 440], [-210, 440]], "walkable": False,
     "why": "The slope above Ridge Avenue was too steep to build. The company kept it as its water catchment, so it was never cleared.",
     "contents": ["bare oak, maple and beech", "a few hemlocks", "the tower clearing", "a deer path down to the end of Laurel Street"]},
    {"id": "far_bank", "name": "The far bank", "district": "rail", "kind": "woods", "west_of": "river",
     "walkable": False, "why": "A steep wooded hillside straight up from the water. Nobody ever built on the west side. It is the west wall of the world.",
     "contents": ["solid bare woodland", "one rock outcrop above the weir", "the Route 9 bridge"]},
]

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
    for a in AREAS:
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
            if a["kind"] in ("tracks", "overpass", "water", "bank", "woods", "field", "meadow", "flood_plain"):
                continue
            if ra.intersection(areas[a["id"]]).area > 0.05:
                problems.append("building %s overlaps area %s" % (ia, a["id"]))
    for a in AREAS:
        if a["kind"] in ("tracks", "overpass", "water", "bank", "woods", "field", "meadow", "flood_plain"):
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
            "pylons": PYLONS, "creek": CREEK}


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
        "edges": EDGES,
        "places": [],
        "areas": AREAS,
        "blocks": backs["blocks"],
        "alleys": backs["alleys"],
        "lots": backs["lots"],
        "trees": backs["trees"],
        "ground": backs["ground"],
        "views": backs["views"],
        "off_map": OFFMAP,
        "bus": BUS,
        "home_shells": HOME_SHELLS,
        "interiors": [{"id": i, "name": n, "state": s} for i, n, s in INTERIORS],
        "world_places": world_places(),
        "walk_times": {"speed_m_per_s": WALK, "routes": rows, "bus_loop_metres": loop, "bus_loop_before": BASELINE_LOOP},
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
