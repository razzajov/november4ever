"""Harlan Mills town plan: one source for the layout JSON, the top-down map and the walk-time check.

Run:  python plan_town.py   (writes harlan_mills.json, harlan_mills_map.png, walk_times.txt next to it)

Grid: metres, x east, z north, Mill Street's current centre at 0,0 running along x.
`at` on a place is the world coordinate along its street's axis (x for an east-west street, z for north-south).
"""
import heapq
import json
import math
import os
import sys

from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
WALK = 1.4  # m/s, an unhurried adult walk

# ---------------------------------------------------------------- districts

DISTRICTS = [
    {"id": "core", "name": "Core Strip", "outline": [[-110, -25], [110, -25], [110, 140], [-110, 140]],
     "look": "Two- and three-storey brick shopfronts with flats above, half of them dark. Awnings, painted signs, the bus shelter.",
     "filler": {"shops": 0.45, "vacant_shops": 0.25, "tenements": 0.15, "houses": 0.05, "vacant_lots": 0.10}},
    {"id": "flats", "name": "Low-Rent Flats", "outline": [[-110, -25], [110, -25], [110, 0], [240, 0], [240, -345], [-110, -345]],
     "look": "Three-storey brick walk-ups, basement windows at the sidewalk, chain-link, a corner market on every other block.",
     "filler": {"tenements": 0.55, "houses": 0.15, "shops": 0.10, "vacant_shops": 0.05, "vacant_lots": 0.15}},
    {"id": "rail", "name": "Rail and Industrial Edge", "outline": [[-400, -345], [-110, -345], [-110, 250], [-400, 250]],
     "look": "Corrugated sheds, loading docks, razor wire, the rail yard, the overpass and the mill's stack over everything.",
     "filler": {"warehouses": 0.50, "vacant_lots": 0.30, "shops": 0.10, "houses": 0.10}},
    {"id": "ridge", "name": "North Ridge and Park", "outline": [[-110, 140], [110, 140], [110, 0], [240, 0], [270, 350], [-110, 350]],
     "look": "Older timber Victorians with porches, bare maples, the park, the church and the care home at the top.",
     "filler": {"houses": 0.85, "vacant_lots": 0.05, "shops": 0.05, "tenements": 0.05}},
]

# ---------------------------------------------------------------- streets
# One entry per straight segment. Widths: road_width is kerb to kerb, sidewalk_width is each side.

STREETS = [
    {"id": "mill_west", "name": "Mill Street", "district": "rail", "start": [-330, 0], "end": [-104, 0], "road_width": 8, "sidewalk_width": 2.5},
    {"id": "mill", "name": "Mill Street", "district": "core", "start": [-104, 0], "end": [104, 0], "road_width": 8, "sidewalk_width": 3.5,
     "note": "The existing Core Strip street. Positions on it are unchanged."},
    {"id": "mill_east", "name": "Mill Street", "district": "flats", "start": [104, 0], "end": [230, 0], "road_width": 8, "sidewalk_width": 2.5},
    {"id": "corbin_road", "name": "Corbin Road", "district": "flats", "start": [230, 0], "end": [300, 0], "road_width": 7, "sidewalk_width": 0,
     "note": "Gravel shoulders, no sidewalk. The built map ends at x 300 by the last streetlight. The county road runs on: Birchwood House at about 3.8 km, the town line just past it, Corbin Falls 40 minutes by bus."},
    {"id": "garrow", "name": "Garrow Street", "district": "flats", "start": [-104, 280], "end": [-104, -330], "road_width": 7, "sidewalk_width": 2.5},
    {"id": "court", "name": "Court Street", "district": "core", "start": [2, 170], "end": [2, -330], "road_width": 7, "sidewalk_width": 3},
    {"id": "pell", "name": "Pell Street", "district": "flats", "start": [104, 0], "end": [104, -330], "road_width": 7, "sidewalk_width": 2.5,
     "note": "Runs downhill south from Mill Street. Its top, by Mill, is where the Marshes, the Kesslers, the Ameses and Ruth Okafor live."},
    {"id": "alder", "name": "Alder Road", "district": "ridge", "start": [104, 280], "end": [104, 0], "road_width": 7, "sidewalk_width": 2.5,
     "note": "Pell Street's line carried north up the ridge. Rick sold his house on it after the divorce."},
    {"id": "lowell", "name": "Lowell Street", "district": "flats", "start": [230, 0], "end": [230, -330], "road_width": 7, "sidewalk_width": 2},
    {"id": "depot", "name": "Depot Road", "district": "rail", "start": [-214, 240], "end": [-214, -300], "road_width": 7, "sidewalk_width": 1.5},
    {"id": "ridge", "name": "Ridge Avenue", "district": "ridge", "start": [-104, 280], "end": [230, 280], "road_width": 7, "sidewalk_width": 3},
    {"id": "linden", "name": "Linden Street", "district": "ridge", "start": [-104, 170], "end": [104, 170], "road_width": 7, "sidewalk_width": 3},
    {"id": "tanner", "name": "Tanner Street", "district": "flats", "start": [-214, -120], "end": [230, -120], "road_width": 7, "sidewalk_width": 2.5},
    {"id": "ash", "name": "Ash Street", "district": "flats", "start": [-214, -230], "end": [230, -230], "road_width": 7, "sidewalk_width": 2.5},
    {"id": "furnace", "name": "Furnace Street", "district": "flats", "start": [-104, -330], "end": [230, -330], "road_width": 6, "sidewalk_width": 2},
    {"id": "tower_lane", "name": "Tower Lane", "district": "ridge", "start": [230, 280], "end": [230, 318], "road_width": 4, "sidewalk_width": 0,
     "note": "Gravel lane up to the water tower."},
]

EDGES = [
    {"street": "corbin_road", "at": [300, 0], "kind": "exit", "what": "The last streetlight. Walking on goes out the county road: Birchwood House, then the town line sign (leaving), then Corbin Falls. Handle the walk as a fade with time passing, with a choice of where to stop."},
    {"street": "depot", "at": [-214, 240], "kind": "exit", "what": "The Route 9 on-ramp up to the bypass. On foot it is the hard shoulder and a thumb out: leaving."},
    {"street": "mill_west", "at": [-330, 0], "kind": "dead_end", "what": "The chained gates of the paper mill. Chain-link along the river beyond."},
    {"street": "depot", "at": [-214, -300], "kind": "dead_end", "what": "Pruitt Salvage's gate and fence."},
    {"street": "furnace", "at": [-104, -330], "kind": "edge", "what": "Furnace Street is the south edge: scrub, a drainage creek and fog beyond a low fence."},
    {"street": "lowell", "at": [230, -330], "kind": "edge", "what": "South-east corner. An empty field east of Lowell Street, fenced."},
    {"street": "ridge", "at": [-104, 280], "kind": "edge", "what": "North-west corner. The cemetery wall and the ridge dropping away behind."},
    {"street": "tower_lane", "at": [230, 318], "kind": "dead_end", "what": "The water tower's fence."},
    {"area": "mainline", "at": [-258, 350], "kind": "exit_hidden", "what": "The tracks north and south out of town. Walking them, or a freight out of the yard, is a dangerous way out (design question)."},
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
      enterable=True, public=True, interior="bodega", hours="06:00-midnight daily", staff=["Sunny (owner)"],
      note="Corner of Garrow and Tanner, two minutes from Tyler's door. Loosies under the counter, lottery, milk at a mark-up.")
place(id="school", name="Harlan Mills Consolidated School", district="flats", street="ash", at=-52, side="south", frontage=56, depth=24, storeys=2,
      public=True, hours="Mon-Fri 08:00-15:00", note="Kindergarten to eighth grade. Cody, 11. Yard backs onto Furnace Street. Facade.")
place(id="stop_school", name="Ash and Garrow stop", district="flats", street="ash", at=-80, side="south", kind="spot", prop="bus_shelter", public=True)
place(id="stop_pell", name="Ash and Pell stop", district="flats", street="ash", at=120, side="south", kind="spot", prop="bus_shelter", public=True)

# North Ridge and Park
place(id="stop_park", name="Park gate stop", district="ridge", street="linden", at=20, side="north", kind="spot", prop="bus_shelter", public=True,
      note="By the war memorial at the park's south gate.")
place(id="church", name="St. Brigid's", district="ridge", street="ridge", at=-60, side="north", frontage=18, depth=30, storeys=2,
      public=True, hours="Mass Sunday 10:00, open for funerals", note="Steeple visible from most of town. Cemetery beside it.")
place(id="ridge_lookout", name="Ridge lookout", district="ridge", street="ridge", at=200, side="south", kind="spot", prop="bench", public=True,
      note="Bench at the east end of Ridge Avenue looking down over the whole town: the stack, the yard floodlights, the Lamplight sign.")

# Corbin Road
place(id="last_streetlight", name="The last streetlight", district="flats", street="corbin_road", at=296, side="south", kind="spot", public=True,
      note="Edge of the built town. Past it Corbin Road runs on into fields and fog: Birchwood House, then the town line, then Corbin Falls.")

# ---------------------------------------------------------------- areas (open outlines)

AREAS = [
    {"id": "park", "name": "Memorial Park", "district": "ridge", "kind": "park", "outline": [[-70, 184], [70, 184], [70, 266], [-70, 266]],
     "contents": ["basketball court with chain nets (south-west corner)", "bandstand (centre)", "war memorial at the south gate, at the head of Court Street",
                  "six benches on the paths", "bare maples", "a drinking fountain shut off for winter"],
     "walkable": True, "gates": [[2, 184], [0, 266], [-70, 225], [70, 225]]},
    {"id": "cemetery", "name": "St. Brigid's cemetery", "district": "ridge", "kind": "cemetery", "outline": [[-40, 290], [60, 290], [60, 345], [-40, 345]],
     "walkable": True, "gates": [[-35, 290]], "contents": ["rows of headstones under the ridge", "a memorial to the mill's dead"]},
    {"id": "rail_yard", "name": "Corbin and Northern rail yard", "district": "rail", "kind": "rail_yard", "outline": [[-300, 62], [-226, 62], [-226, 175], [-300, 175]],
     "walkable": False, "anchor": "rail_yard", "contents": ["six sidings", "boxcars and hoppers", "the yard office by the gate", "floodlight masts", "the yard engine"]},
    {"id": "mainline", "name": "Mainline tracks", "district": "rail", "kind": "tracks", "outline": [[-268, -450], [-248, -450], [-248, 350], [-268, 350]],
     "walkable": False, "contents": ["two tracks north-south through town, freights at about 05:10, 11:15, 16:50 and 23:30"]},
    {"id": "papermill", "name": "Harlan Paper Company mill (closed)", "district": "rail", "kind": "industrial", "outline": [[-400, -90], [-338, -90], [-338, 70], [-400, 70]],
     "walkable": False, "contents": ["the long machine hall", "the brick stack, 45 m, the tallest thing in town", "the dry millrace channel", "loading docks"]},
    {"id": "river", "name": "Corbin River", "district": "rail", "kind": "water", "outline": [[-440, -450], [-405, -450], [-405, 350], [-440, 350]], "walkable": False},
    {"id": "salvage", "name": "Pruitt Salvage yard", "district": "rail", "kind": "yard", "outline": [[-300, -320], [-222, -320], [-222, -245], [-300, -245]], "walkable": False},
    {"id": "overpass", "name": "Route 9 bypass overpass", "district": "rail", "kind": "overpass", "outline": [[-420, 184], [-130, 184], [-130, 196], [-420, 196]],
     "walkable": False, "contents": ["concrete deck 7 m up on piers either side of Depot Road", "trucks heard more than seen"]},
    {"id": "schoolyard", "name": "School yard", "district": "flats", "kind": "yard", "outline": [[-78, -322], [-26, -322], [-26, -262], [-78, -262]],
     "walkable": False, "contents": ["blacktop, a hoop, a fence"]},
    {"id": "water_tower", "name": "Water tower", "district": "ridge", "kind": "landmark", "outline": [[222, 318], [250, 318], [250, 340], [222, 340]],
     "walkable": False, "contents": ["HARLAN MILLS in faded letters", "a locked ladder"]},
    {"id": "back_lot", "name": "Back lot behind the Garrow Street flats", "district": "core", "kind": "lot", "outline": [[-94, 20.5], [-78, 20.5], [-78, 34], [-94, 34]],
     "walkable": True, "contents": ["the dead '97 Corolla", "bins", "a washing line"], "note": "Reached from Garrow Street."},
]

# ---------------------------------------------------------------- places off the built map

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


def st(sid):
    for s in STREETS:
        if s["id"] == sid:
            return s
    raise KeyError(sid)


def horizontal(s):
    return s["start"][1] == s["end"][1]


def half(s):
    return s["road_width"] / 2 + s["sidewalk_width"]


def place_geometry(p):
    """Centre, footprint rect (x0,z0,x1,z1), door point and the way the front faces."""
    s = st(p["street"])
    h = half(s)
    if horizontal(s):
        z0 = s["start"][1]
        sign = 1 if p["side"] == "north" else -1
        front = z0 + sign * h
        if p["kind"] == "spot":
            pt = [p["at"], z0 + sign * (s["road_width"] / 2 + s["sidewalk_width"] * 0.6)]
            return {"center": pt, "door": pt, "rect": None}
        w, d = p["frontage"], p["depth"]
        rect = (p["at"] - w / 2, min(front, front + sign * d), p["at"] + w / 2, max(front, front + sign * d))
        return {"center": [p["at"], front + sign * d / 2], "door": [p["at"], front - sign * 1.0], "rect": rect}
    x0 = s["start"][0]
    sign = 1 if p["side"] == "east" else -1
    front = x0 + sign * h
    if p["kind"] == "spot":
        pt = [x0 + sign * (s["road_width"] / 2 + s["sidewalk_width"] * 0.6), p["at"]]
        return {"center": pt, "door": pt, "rect": None}
    w, d = p["frontage"], p["depth"]
    rect = (min(front, front + sign * d), p["at"] - w / 2, max(front, front + sign * d), p["at"] + w / 2)
    return {"center": [front + sign * d / 2, p["at"]], "door": [front - sign * 1.0, p["at"]], "rect": rect}


def street_rect(s):
    h = half(s)
    (ax, az), (bx, bz) = s["start"], s["end"]
    return (min(ax, bx) - (0 if horizontal(s) else h), min(az, bz) - (h if horizontal(s) else 0),
            max(ax, bx) + (0 if horizontal(s) else h), max(az, bz) + (h if horizontal(s) else 0))


def overlap(a, b, pad=0.0):
    return a[0] < b[2] - pad and b[0] < a[2] - pad and a[1] < b[3] - pad and b[1] < a[3] - pad


def intersections():
    """Every point where two segments meet, with its kind."""
    pts = {}
    for i, a in enumerate(STREETS):
        for b in STREETS[i + 1:]:
            if horizontal(a) == horizontal(b):
                # collinear joins (Mill Street segments, Mill/Corbin Road)
                for pa in (a["start"], a["end"]):
                    for pb in (b["start"], b["end"]):
                        if pa == pb:
                            pts.setdefault(tuple(pa), set()).update([a["id"], b["id"]])
                continue
            hs, vs = (a, b) if horizontal(a) else (b, a)
            z = hs["start"][1]
            x = vs["start"][0]
            hx0, hx1 = sorted([hs["start"][0], hs["end"][0]])
            vz0, vz1 = sorted([vs["start"][1], vs["end"][1]])
            if hx0 <= x <= hx1 and vz0 <= z <= vz1:
                pts.setdefault((x, z), set()).update([a["id"], b["id"]])
    out = []
    for (x, z), ids in sorted(pts.items()):
        arms = 0
        for sid in ids:
            s = st(sid)
            through = tuple(s["start"]) != (x, z) and tuple(s["end"]) != (x, z)
            arms += 2 if through else 1
        names = sorted({st(i)["name"] for i in ids})
        if len(names) == 1:
            kind = "continuation"
        else:
            kind = {4: "crossroads", 3: "tee", 2: "corner"}.get(arms, "junction")
        out.append({"at": [x, z], "streets": sorted(ids), "names": names, "kind": kind})
    return out


# ---------------------------------------------------------------- walk graph


LOOP_TURNS = [(14, 0), (104, 0), (104, -230), (-214, -230), (-214, 0), (2, 0), (2, 170), (-104, 170), (-104, 280), (104, 280), (104, 0), (14, 0)]


def build_graph(extra_points):
    """Nodes: segment ends, intersections and extra points projected onto their street. Edges along streets."""
    on = {s["id"]: set() for s in STREETS}
    for s in STREETS:
        on[s["id"]].add(tuple(s["start"]))
        on[s["id"]].add(tuple(s["end"]))
    for it in intersections():
        for sid in it["streets"]:
            on[sid].add(tuple(it["at"]))
    for sid, pt in extra_points:
        on[sid].add(tuple(pt))
    g = {}
    for sid, pts in on.items():
        s = st(sid)
        key = (lambda q: q[0]) if horizontal(s) else (lambda q: q[1])
        seq = sorted(pts, key=key)
        for a, b in zip(seq, seq[1:]):
            d = math.dist(a, b)
            g.setdefault(a, []).append((b, d))
            g.setdefault(b, []).append((a, d))
    return g


def shortest(g, a, b):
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
    return (p["at"], s["start"][1]) if horizontal(s) else (s["start"][0], p["at"])


# ---------------------------------------------------------------- checks

def check():
    problems = []
    geo = {p["id"]: place_geometry(p) for p in P}
    rects = [(p["id"], geo[p["id"]]["rect"]) for p in P if geo[p["id"]]["rect"]]
    for i, (ia, ra) in enumerate(rects):
        for ib, rb in rects[i + 1:]:
            if overlap(ra, rb, 0.01):
                problems.append("buildings overlap: %s and %s" % (ia, ib))
        for s in STREETS:
            if overlap(ra, street_rect(s), 0.01):
                problems.append("building %s sits on %s" % (ia, s["id"]))
        for a in AREAS:
            xs = [q[0] for q in a["outline"]]; zs = [q[1] for q in a["outline"]]
            if overlap(ra, (min(xs), min(zs), max(xs), max(zs)), 0.01) and a["kind"] not in ("tracks", "overpass"):
                problems.append("building %s overlaps area %s" % (ia, a["id"]))
    for a in AREAS:
        if a["kind"] in ("tracks", "overpass", "water"):
            continue
        xs = [q[0] for q in a["outline"]]; zs = [q[1] for q in a["outline"]]
        r = (min(xs), min(zs), max(xs), max(zs))
        for s in STREETS:
            if overlap(r, street_rect(s), 0.01):
                problems.append("area %s overlaps street %s" % (a["id"], s["id"]))
    for p in P:
        s = st(p["street"])
        lo, hi = sorted([s["start"][0], s["end"][0]] if horizontal(s) else [s["start"][1], s["end"][1]])
        if not lo <= p["at"] <= hi:
            problems.append("place %s is off the end of %s" % (p["id"], s["id"]))
        want = ("north", "south") if horizontal(s) else ("east", "west")
        if p["side"] not in want:
            problems.append("place %s has side %s on %s" % (p["id"], p["side"], s["id"]))
    ids = [p["id"] for p in P]
    for keep in ["diner", "library", "laundromat", "bench", "bus_stop", "flats_tyler", "flats_elena", "hardware", "annex"]:
        if keep not in ids:
            problems.append("missing kept id " + keep)
    return problems, geo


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


def walk_report():
    byid = {p["id"]: p for p in P}
    extra = []

    def pt(ref):
        if isinstance(ref, tuple):
            s = st(ref[0])
            q = (ref[1], s["start"][1]) if horizontal(s) else (s["start"][0], ref[1])
            extra.append((ref[0], q))
            return q
        p = byid[ref]
        q = on_street_point(p)
        extra.append((p["street"], q))
        return q

    pairs = [(label, pt(a), pt(b)) for label, a, b in WALKS]
    g = build_graph(extra)
    rows = []
    for label, a, b in pairs:
        d = shortest(g, a, b)
        rows.append({"walk": label, "metres": round(d), "minutes": round(d / WALK / 60, 1)})
    loop = 0.0
    turns = LOOP_TURNS
    for a, b in zip(turns, turns[1:]):
        loop += math.dist(a, b)
    return rows, round(loop)


# ---------------------------------------------------------------- map

def draw_map(geo, path):
    S = 2.0  # px per metre
    X0, X1, Z0, Z1 = -450, 320, -460, 360
    W, H = int((X1 - X0) * S), int((Z1 - Z0) * S)
    M = 40  # margin
    img = Image.new("RGB", (W + 2 * M + 420, H + 2 * M), (226, 226, 220))
    d = ImageDraw.Draw(img)

    def P2(x, z):
        return (M + (x - X0) * S, M + (Z1 - z) * S)

    def R(r, **kw):
        a = P2(r[0], r[3]); b = P2(r[2], r[1])
        d.rectangle([a, b], **kw)

    def font(size, bold=False):
        names = ["arialbd.ttf", "ArialNova-Bold.ttf"] if bold else ["arial.ttf", "ArialNova.ttf"]
        for n in names:
            try:
                return ImageFont.truetype(os.path.join("C:/Windows/Fonts", n), size)
            except OSError:
                pass
        return ImageFont.load_default()

    f_tiny, f_s, f_m, f_l, f_xl = font(11, True), font(13), font(15, True), font(22, True), font(34, True)
    tint = {"core": (214, 200, 186), "flats": (200, 196, 210), "rail": (205, 200, 188), "ridge": (196, 208, 192)}
    for dist in DISTRICTS:
        d.polygon([P2(*q) for q in dist["outline"]], fill=tint[dist["id"]])
    area_col = {"park": (150, 170, 130), "cemetery": (165, 178, 150), "rail_yard": (150, 140, 128), "tracks": (120, 110, 100),
                "industrial": (128, 118, 112), "water": (150, 170, 182), "yard": (170, 160, 150), "overpass": (175, 175, 175),
                "landmark": (150, 150, 160)}
    for a in AREAS:
        if a["kind"] == "overpass":
            continue
        d.polygon([P2(*q) for q in a["outline"]], fill=area_col.get(a["kind"], (160, 160, 160)), outline=(90, 90, 90))
    # tracks
    for x in (-262, -254):
        d.line([P2(x, -460), P2(x, 360)], fill=(60, 55, 50), width=3)
    for x in range(-296, -226, 12):
        d.line([P2(x, 70), P2(x, 170)], fill=(80, 72, 64), width=2)
    for s in STREETS:
        R(street_rect(s), fill=(176, 176, 172))
    for s in STREETS:
        rw = s["road_width"] / 2
        (ax, az), (bx, bz) = s["start"], s["end"]
        if horizontal(s):
            R((min(ax, bx), az - rw, max(ax, bx), az + rw), fill=(92, 92, 96))
        else:
            R((ax - rw, min(az, bz), ax + rw, max(az, bz)), fill=(92, 92, 96))
    # Corbin Road continues into the fog
    R((300, -3.5, 320, 3.5), fill=(140, 140, 145))
    # overpass on top
    for a in AREAS:
        if a["kind"] == "overpass":
            d.polygon([P2(*q) for q in a["outline"]], fill=(185, 185, 185), outline=(80, 80, 80))
    # buildings
    for p in P:
        g = geo[p["id"]]
        if not g["rect"]:
            continue
        col = (150, 60, 50) if p.get("enterable") else ((90, 100, 140) if p.get("home") else (120, 120, 120))
        R(g["rect"], fill=col, outline=(30, 30, 30))
    # spots
    for p in P:
        g = geo[p["id"]]
        if g["rect"]:
            continue
        cx, cy = P2(*g["center"])
        bus = p.get("prop") == "bus_shelter"
        col = (230, 190, 40) if bus else (30, 30, 30)
        rad = 6 if bus else 4
        d.ellipse([cx - rad, cy - rad, cx + rad, cy + rad], fill=col, outline=(0, 0, 0))
    # bus loop
    turns = LOOP_TURNS
    d.line([P2(x + 1.6, z + 1.6) for x, z in turns], fill=(230, 190, 40), width=3)
    # street names
    done = set()
    for s in STREETS:
        if s["name"] in done and s["id"] not in ("mill_west",):
            continue
        done.add(s["name"])
        (ax, az), (bx, bz) = s["start"], s["end"]
        if horizontal(s):
            x = (ax + bx) / 2
            if s["id"] == "mill":
                x = -70
            if s["id"] == "mill_west":
                x = -160
            tx, ty = P2(x, az)
            d.text((tx, ty - 7), s["name"].upper(), font=f_s, fill=(255, 255, 255), anchor="mm")
        else:
            z = (az + bz) / 2
            if s["id"] == "pell":
                z = -60
            if s["id"] == "garrow":
                z = -60
            if s["id"] == "court":
                z = -160
            if s["id"] == "depot":
                z = -170
            tx, ty = P2(ax, z)
            txt = Image.new("RGBA", (260, 22), (0, 0, 0, 0))
            ImageDraw.Draw(txt).text((130, 11), s["name"].upper(), font=f_s, fill=(255, 255, 255), anchor="mm")
            txt = txt.rotate(90, expand=True)
            img.paste(txt, (int(tx - 11), int(ty - 130)), txt)
    # place labels
    labels = {
        "diner": (0, 0), "laundromat": (0, 0), "hardware": (0, 0), "annex": (0, 0), "library": (0, 0),
        "flats_tyler": (-4, 0), "flats_elena": (0, 0), "bench": (0, 14), "bus_stop": (0, -16), "savings_loan": (0, 0),
        "sam_house": (0, 22), "rialto": (0, 0), "ames_house": (-52, 0), "kessler_house": (-60, 0), "okafor_house": (52, 0),
        "dani_flat": (0, 20), "bar": (0, 0), "marcus_duplex": (0, 0), "level_crossing": (0, -34), "mill_gate": (0, 22),
        "bus_depot": (0, 0), "rail_yard_gate": (-44, 0), "dales_garage": (0, 0), "warehouse": (0, 0), "footbridge": (-56, 0),
        "salvage_gate": (-40, 28), "stop_depot": (-30, 0), "bodega": (0, 0), "school": (0, 0), "stop_school": (0, 16),
        "stop_pell": (0, 16), "stop_park": (0, -14), "church": (0, 0), "ridge_lookout": (0, 16), "last_streetlight": (-30, 18),
    }
    short = {"flats_tyler": "Garrow St\nflats", "flats_elena": "Pell St\nflats", "bus_stop": "main shelter",
             "annex": "Annex", "library": "Library", "laundromat": "Wash-\nO-Mat", "hardware": "Kessler's", "diner": "Lamplight",
             "savings_loan": "S&L", "sam_house": "Sam", "bench": "bench", "rialto": "Rialto", "ames_house": "Ames",
             "kessler_house": "Kesslers", "okafor_house": "Okafors", "dani_flat": "Dani", "bar": "Millrace",
             "marcus_duplex": "Marcus", "level_crossing": "crossing", "mill_gate": "mill gates", "bus_depot": "bus\nyard",
             "rail_yard_gate": "yard gate", "dales_garage": "Dale's", "warehouse": "Tri-County\nFreight", "footbridge": "footbridge",
             "salvage_gate": "Pruitt Salvage", "stop_depot": "stop", "bodega": "Sunny's", "school": "School (K-8)",
             "stop_school": "stop", "stop_pell": "stop", "stop_park": "stop", "church": "St.\nBrigid's",
             "ridge_lookout": "lookout", "last_streetlight": "last light"}
    for p in P:
        g = geo[p["id"]]
        dx, dz = labels.get(p["id"], (0, 0))
        cx, cy = P2(*g["center"])
        fnt = f_tiny
        col = (255, 255, 255) if g["rect"] and not (dx or dz) else (20, 20, 20)
        d.multiline_text((cx + dx, cy + dz), short.get(p["id"], p["name"]), font=fnt, fill=col, anchor="mm", align="center", spacing=0)
    for a in AREAS:
        xs = [q[0] for q in a["outline"]]; zs = [q[1] for q in a["outline"]]
        cx, cy = P2((min(xs) + max(xs)) / 2, (min(zs) + max(zs)) / 2)
        if a["id"] == "rail_yard":
            cx, cy = P2(-263, 160)
        name = {"mainline": None, "back_lot": "back lot", "rail_yard": "Rail yard", "river": "Corbin River", "overpass": "Route 9 overpass", "papermill": "THE MILL (closed)",
                "salvage": None, "schoolyard": "yard", "water_tower": "water tower",
                "park": "MEMORIAL PARK", "cemetery": "cemetery"}.get(a["id"], a["name"])
        if not name:
            continue
        if a["id"] == "river":
            txt = Image.new("RGBA", (300, 24), (0, 0, 0, 0))
            ImageDraw.Draw(txt).text((150, 12), name, font=f_m, fill=(40, 60, 80), anchor="mm")
            txt = txt.rotate(90, expand=True)
            img.paste(txt, (int(cx - 12), int(cy - 150)), txt)
            continue
        if a["id"] == "overpass":
            cx, cy = P2(-330, 190)
        d.text((cx, cy), name, font=f_m, fill=(20, 20, 20), anchor="mm")
    # stack
    sx, sy = P2(-360, -40)
    d.ellipse([sx - 6, sy - 6, sx + 6, sy + 6], fill=(60, 40, 35))
    d.text((sx, sy + 16), "stack", font=f_s, fill=(20, 20, 20), anchor="mm")
    # district names
    for name, (x, z) in [("CORE STRIP", (-62, 60)), ("LOW-RENT FLATS", (150, -175)), ("RAIL AND\nINDUSTRIAL EDGE", (-330, -200)),
                         ("NORTH RIDGE\nAND PARK", (170, 210))]:
        tx, ty = P2(x, z)
        d.multiline_text((tx, ty), name, font=f_l, fill=(70, 60, 55), anchor="mm", align="center")
    # arrows out
    tx, ty = P2(318, 0)
    d.multiline_text((tx + 6, ty), "Corbin Road ->\nBirchwood House 3.8 km\ntown line\nCorbin Falls", font=f_s, fill=(20, 20, 20), anchor="lm")
    tx, ty = P2(-214, 248)
    d.text((tx, ty - 4), "Route 9 on-ramp", font=f_s, fill=(20, 20, 20), anchor="mm")
    # scale and north
    bx, by = P2(-430, -440)
    d.rectangle([bx, by - 6, bx + 100 * S, by], fill=(20, 20, 20))
    d.text((bx + 50 * S, by - 16), "100 m  (about 70 s on foot)", font=f_s, fill=(20, 20, 20), anchor="mm")
    nx, ny = P2(290, 340)
    d.polygon([(nx, ny - 20), (nx - 9, ny + 6), (nx + 9, ny + 6)], fill=(20, 20, 20))
    d.text((nx, ny + 18), "N", font=f_m, fill=(20, 20, 20), anchor="mm")
    # legend
    lx = W + 2 * M + 10
    ly = M
    d.text((lx, ly), "HARLAN MILLS", font=f_xl, fill=(20, 20, 20))
    ly += 46
    d.text((lx, ly), "Town plan, top down. 1 px = 0.5 m.", font=f_s, fill=(40, 40, 40))
    ly += 36
    items = [((150, 60, 50), "Public interior you can enter"), ((90, 100, 140), "Home of a local (home shell)"),
             ((120, 120, 120), "Named facade"), ((230, 190, 40), "Bus stop and the loop route"),
             ((30, 30, 30), "Named spot on a sidewalk"), ((92, 92, 96), "Road"), ((176, 176, 172), "Sidewalk")]
    for col, text in items:
        d.rectangle([lx, ly, lx + 20, ly + 16], fill=col, outline=(0, 0, 0))
        d.text((lx + 30, ly + 8), text, font=f_s, fill=(20, 20, 20), anchor="lm")
        ly += 26
    ly += 14
    d.text((lx, ly), "Unnamed frontage is filled with", font=f_s, fill=(40, 40, 40)); ly += 18
    d.text((lx, ly), "seeded facades per district mix.", font=f_s, fill=(40, 40, 40)); ly += 30
    d.text((lx, ly), "Ways out", font=f_m, fill=(20, 20, 20)); ly += 22
    for t in ["The bus to Corbin Falls (07:30, 09:10, 16:15)", "Walk out Corbin Road past the town line", "Route 9 on-ramp (hard shoulder)",
              "A freight out of the yard (to decide)", "With someone, in a car"]:
        d.text((lx, ly), "- " + t, font=f_s, fill=(20, 20, 20)); ly += 20
    img.save(path)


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


def main():
    problems, geo = check()
    rows, loop = walk_report()
    out = {
        "id": "harlan_mills",
        "name": "Harlan Mills",
        "version": 1,
        "grid": "Metres. x east, z north. Mill Street's current centre is 0,0 and it runs along x. `at` is the world coordinate along the place's street (x on an east-west street, z on a north-south one).",
        "bounds": {"x": [-400, 300], "z": [-450, 350], "walkable_x": [-330, 300], "walkable_z": [-335, 345]},
        "keep_anchors": ["diner", "diner_door", "library", "library_door", "library_table", "laundromat_door",
                         "player_home_door", "player_spawn", "bus_stop", "bench", "flats_tyler_door", "flats_elena_door"],
        "districts": DISTRICTS,
        "streets": STREETS,
        "intersections": intersections(),
        "edges": EDGES,
        "places": [],
        "areas": AREAS,
        "off_map": OFFMAP,
        "bus": BUS,
        "home_shells": HOME_SHELLS,
        "interiors": [{"id": i, "name": n, "state": s} for i, n, s in INTERIORS],
        "world_places": world_places(),
        "walk_times": {"speed_m_per_s": WALK, "routes": rows, "bus_loop_metres": loop},
    }
    for p in P:
        q = dict(p)
        g = geo[p["id"]]
        q["center"] = [round(v, 1) for v in g["center"]]
        q["door"] = [round(v, 1) for v in g["door"]]
        out["places"].append(q)
    with open(os.path.join(HERE, "harlan_mills.json"), "w", encoding="utf-8") as fh:
        json.dump(out, fh, indent=1, ensure_ascii=False)
    with open(os.path.join(HERE, "walk_times.txt"), "w", encoding="utf-8") as fh:
        for r in rows:
            fh.write("%-60s %5d m  %4.1f min\n" % (r["walk"], r["metres"], r["minutes"]))
        fh.write("Bus loop: %d m\n" % loop)
        fh.write("Problems: %s\n" % (problems or "none"))
    draw_map(geo, os.path.join(HERE, "harlan_mills_map.png"))
    for r in rows:
        print("%-60s %5d m  %4.1f min" % (r["walk"], r["metres"], r["minutes"]))
    print("bus loop", loop, "m")
    print("PROBLEMS:" if problems else "no problems", *problems, sep="\n  ")
    return 1 if problems else 0


if __name__ == "__main__":
    sys.exit(main())
