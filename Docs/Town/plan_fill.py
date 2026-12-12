"""Fills the lots made by plan_backs: who lives there, what they built, what they lost, trees, ground, back ways, views.

Nothing here is scatter. Each lot gets a household (who is behind the front door), and the yard follows from the
household: its fence, how well it is kept, what stands by the back door, in the middle and on the back fence.
Loss is a list of dated events, each taking a cluster of neighbouring lots and leaving its own evidence.
Buildings and things are never clipped to fit: one that does not fit its lot is made smaller or left out.
"""
import math

import numpy as np
from shapely.geometry import LineString, Point, Polygon
from shapely.ops import unary_union
from shapely.strtree import STRtree

import plan_backs as PB
import plan_people as PP

# ---------------------------------------------------------------- households
# (weight, who, fences, upkeep 0..1, by the back door, middle of the yard, on the back fence, chance of a garage)
HOUSEHOLDS = {
    "flats": [
        (3, "retired mill hand", ["chain_link", "chain_link", "picket"], 0.85, ["back_steps", "bench", "bins"],
         ["vegetable_garden", "washline", "grape_arbor", "cold_frame"], ["shed", "compost"], 0.5),
        (3, "young family, renting", ["none", "broken_board", "chain_link"], 0.4, ["kids_toys", "bins", "plastic_chairs"],
         ["trampoline", "washline", "swing_set", "above_ground_pool"], ["tarp_pile", "scrub"], 0.2),
        (2, "man with trucks", ["chain_link", "none"], 0.3, ["truck_parts", "dog_chain", "bins"],
         ["car_on_blocks", "pickup", "burn_barrel", "tyres"], ["scrap_pile", "kennel"], 0.6),
        (2, "landlord's unit, tenants come and go", ["none", "broken_board"], 0.15, ["bins", "mattress", "plastic_chairs", "kids_toys", "fridge"],
         ["junk", "shopping_cart", "burn_barrel", "parked_car", "washline", "tarp_pile"], ["scrub", "tarp_pile", "tyres"], 0.15),
        (2, "widow, forty years in the house", ["picket", "chain_link", "hedge"], 0.9, ["back_steps", "flower_bed", "clothes_pole"],
         ["washline", "flower_bed", "birdbath", "vegetable_garden"], ["shed", "rose_bed"], 0.4),
        (1, "dog people", ["chain_link"], 0.45, ["dog_chain", "bins"], ["dog_run", "kennel", "plastic_chairs"], ["kennel", "tarp_pile"], 0.3),
        (1, "laid-off millwright, heats with wood", ["board", "none"], 0.6, ["chopping_block", "back_steps"], ["woodpile", "tarp_pile", "washline"], ["woodpile", "shed"], 0.4),
        (1, "scrapper", ["broken_board", "chain_link"], 0.2, ["fridge", "bins"], ["scrap_pile", "shopping_cart", "car_on_blocks"], ["scrap_pile", "junk"], 0.3),
        (1, "yard man's family", ["chain_link", "board"], 0.65, ["grill", "back_steps", "bins"],
         ["picnic_table", "washline", "boat_on_trailer", "swing_set"], ["shed", "woodpile"], 0.6),
    ],
    "side": [
        (3, "shopkeeper's house, kept up", ["picket", "board", "hedge"], 0.8, ["back_steps", "grill", "bins"],
         ["picnic_table", "flower_bed", "washline", "vegetable_garden"], ["shed", "compost"], 0.7),
        (2, "yard foreman, fishes", ["chain_link", "board"], 0.7, ["grill", "bins"], ["boat_on_trailer", "picnic_table", "woodpile"], ["shed", "woodpile"], 0.7),
        (2, "cut into two flats", ["none", "chain_link"], 0.35, ["bins", "plastic_chairs", "outside_stair"],
         ["parked_car", "washline", "junk"], ["tarp_pile", "scrub"], 0.3),
        (1, "widower, lets it go", ["hedge", "picket"], 0.3, ["back_steps"], ["birdbath", "scrub", "garden_bench"], ["shed", "scrub"], 0.4),
    ],
    "ridge": [
        (3, "old family, three generations", ["hedge", "iron", "stone_wall"], 0.85, ["back_steps", "garden_bench"],
         ["rose_bed", "vegetable_garden", "birdbath", "sundial", "cold_frame"], ["compost", "woodpile"], 0.8),
        (1, "one of the last professional households", ["stone_wall", "hedge"], 0.95, ["grill", "garden_bench"],
         ["flower_bed", "birdbath", "picnic_table"], ["shed"], 0.9),
        (2, "retired from the mill office", ["hedge", "picket", "iron"], 0.8, ["back_steps", "bench"],
         ["vegetable_garden", "washline", "flower_bed", "birdbath"], ["shed", "compost"], 0.8),
        (1, "schoolteacher's family", ["picket", "hedge", "board"], 0.7, ["kids_toys", "grill"],
         ["swing_set", "picnic_table", "trampoline", "vegetable_garden"], ["shed", "woodpile"], 0.7),
        (2, "gone to seed: one old person in six bedrooms", ["iron", "hedge"], 0.25, ["back_steps"],
         ["scrub", "garden_bench", "birdbath"], ["scrub", "compost"], 0.5),
        (1, "contractor who bought it cheap", ["board", "chain_link"], 0.55, ["grill", "plastic_chairs"],
         ["pickup", "above_ground_pool", "trampoline", "tarp_pile"], ["woodpile", "pallets"], 0.8),
        (1, "boarded up, the bank's", ["iron"], 0.05, ["mattress"], ["scrub", "scrub"], ["scrub"], 0.3),
    ],
    "shop": [
        (3, "shop below, flats above", ["brick_wall", "none"], 0.5, ["bins", "outside_stair"], ["parked_car", "crates", "washline"], ["dumpster", "pallets"], 0.1),
        (2, "empty shop, dark above", ["none", "chain_link"], 0.15, ["pallets"], ["junk", "scrub", "shopping_cart"], ["scrub", "mattress"], 0.0),
        (2, "office or agency", ["none"], 0.6, ["bins"], ["parked_car", "parked_car"], ["parked_car"], 0.0),
        (1, "food business", ["board", "none"], 0.45, ["bins", "grease_drum"], ["crates", "parked_car", "plastic_chairs"], ["dumpster"], 0.0),
    ],
    "works": [
        (2, "haulier", ["chain_link_wire"], 0.5, ["pallets", "oil_drums"], ["trailer", "pallets", "pickup", "trailer"], ["trailer", "tyres"], 0.0),
        (2, "scrap and parts dealer", ["board", "chain_link_wire"], 0.3, ["oil_drums", "tyres"], ["scrap_pile", "car_on_blocks", "scrap_pile", "tyres"], ["scrap_pile", "junk"], 0.0),
        (2, "body shop or small works", ["chain_link_wire", "none"], 0.45, ["oil_drums", "bins"], ["parked_car", "car_on_blocks", "pallets", "pickup"], ["dumpster", "tyres"], 0.0),
        (2, "empty shed, owner in another state", ["chain_link_wire", "none"], 0.1, ["pallets"], ["scrub", "junk", "rubble", "scrub"], ["scrub", "tyres"], 0.0),
    ],
    "cottage": [
        (2, "railway pensioner", ["picket", "chain_link"], 0.8, ["back_steps", "bench"], ["vegetable_garden", "washline", "cold_frame"], ["shed", "compost"], 0.2),
        (2, "rented by the week", ["none", "broken_board"], 0.25, ["bins", "mattress"], ["junk", "burn_barrel", "washline"], ["scrub", "tarp_pile"], 0.1),
        (1, "laid-off millwright, heats with wood", ["board"], 0.6, ["chopping_block"], ["woodpile", "washline"], ["woodpile", "shed"], 0.2),
        (1, "brakeman's widow", ["picket", "hedge"], 0.85, ["back_steps", "flower_bed"], ["washline", "birdbath", "flower_bed"], ["shed", "rose_bed"], 0.1),
        (2, "freight shed hand and family", ["chain_link", "board"], 0.55, ["kids_toys", "bins", "grill"], ["swing_set", "washline", "picnic_table"], ["shed", "tarp_pile"], 0.3),
    ],
}
MANY = {"parked_car": 99, "trailer": 99, "pallets": 6, "scrub": 99, "rubble": 4, "garage": 99, "tyres": 2, "junk": 2, "vegetable_garden": 2, "woodpile": 2,
        "flower_bed": 2, "crates": 2, "charred_timbers": 2, "washline": 2, "cold_frame": 2, "oil_drums": 2, "hedge_remnant": 99}
# Ground a lot is known by when its middle is open on purpose. A yard like this is named open ground, not bare ground.
OPEN_NAMES = {"lawn": "mown lawn", "parking_pad": "parking", "gravel_patch": "gravel yard", "apron": "working apron", "cinder_yard": "cinder yard",
              "rough_grass": "rough grass", "weeds": "weeds through old gravel", "goldenrod": "meadow of goldenrod", "ruts": "a working lane"}
ODD = [("corner shop, shut; a faded bread sign", 1, (0.0, 1.0)), ("Odd Fellows hall, brick, two tall storeys", 2, (1.0, 2.5)),
       ("Slovak church, small, a tin cupola", 2, (3.0, 5.0)), ("corner bar, glass block windows", 2, (0.0, 0.5)), ("a doctor's old office, flat roof", 1, (2.0, 4.0))]
FAMILY = {"core": "shop", "core_side": "side", "flats": "flats", "flats_east": "flats", "rail": "works", "rail_cottages": "cottage", "ridge": "ridge"}

# metres: width along the fence, depth into the yard
SIZE = {
    "bins": (1.6, 0.9), "back_steps": (1.4, 1.2), "grill": (0.9, 0.7), "kids_toys": (2.2, 1.8), "dog_chain": (1.0, 1.0), "bench": (1.6, 0.6),
    "washline": (5.0, 0.5), "clothes_pole": (0.6, 0.6), "vegetable_garden": (4.2, 5.5), "flower_bed": (3.0, 1.2), "birdbath": (0.8, 0.8),
    "grape_arbor": (2.6, 3.6), "trampoline": (3.4, 3.4), "above_ground_pool": (4.6, 4.6), "car_on_blocks": (1.9, 4.4), "truck_parts": (2.4, 2.0),
    "kennel": (1.6, 1.4), "dog_run": (2.0, 5.0), "burn_barrel": (0.8, 0.8), "mattress": (1.4, 2.0), "woodpile": (3.6, 1.1),
    "chopping_block": (0.8, 0.8), "tarp_pile": (2.4, 2.0), "scrap_pile": (3.4, 2.8), "fridge": (0.8, 0.8), "shopping_cart": (0.9, 0.6),
    "shed": (2.6, 3.0), "compost": (1.6, 1.6), "boat_on_trailer": (2.2, 5.6), "swing_set": (3.0, 2.0), "picnic_table": (1.8, 1.6),
    "rose_bed": (3.6, 1.4), "cold_frame": (2.0, 1.2), "sundial": (0.8, 0.8), "pickup": (2.0, 5.4), "parked_car": (1.9, 4.5),
    "grease_drum": (0.8, 0.8), "outside_stair": (1.3, 4.6), "pallets": (2.4, 2.4), "crates": (1.6, 1.2), "dumpster": (2.0, 1.6),
    "trailer": (2.6, 12.0), "oil_drums": (2.0, 1.4), "tyres": (1.8, 1.6), "rubble": (3.6, 2.8), "junk": (2.8, 2.2), "front_steps": (1.6, 1.4),
    "hydrant": (0.5, 0.5), "sale_sign": (0.8, 0.3), "charred_timbers": (3.0, 2.0), "plastic_chairs": (1.6, 1.2), "garden_bench": (1.6, 0.6),
    "scrub": (3.6, 2.8), "hedge_remnant": (5.0, 1.6), "hoarding": (1.0, 0.3), "survey_stake": (0.4, 0.4), "silt_fan": (4.0, 3.0), "cellar_hole": (5.0, 6.0),
}
# Ground, not things: they colour a yard but do not fill it.
GROUND_COVERS = {"gravel_patch", "parking_pad", "apron", "rough_grass", "lawn", "weeds", "mud", "cinder_yard", "goldenrod", "ruts"}
BUILT = {"garage", "carriage_house", "alley_house", "shed", "rear_addition", "porch", "loading_dock", "storage_unit"}
SIZE.update(PP.P_SIZE)
SIZE.update(PP.ROW_SIZE)
MANY.update({"towed_car": 99, "wreck_stack": 99, "tyre_stack": 99, "stone_blanks": 99, "storage_unit": 99, "pipe_rack": 99, "log_pile": 99, "light_pole": 3,
             "sleeper_stack": 6, "bus": 4, "pickup": 3, "car_on_blocks": 99, "kegs": 3, "parked_car": 99, "trailer": 99, "pallets": 99, "ballast_heap": 3, "riprap": 4})


def fmt(text, rng):
    """{1961-1975} becomes a year in that range; {a|b|c} becomes one of them."""
    import re

    def one(m):
        body = m.group(1)
        if "|" in body:
            return rng.choice(body.split("|"))
        a, b = body.split("-")
        return str(rng.randint(int(a), int(b)))
    return re.sub(r"\{([^}]*)\}", one, text)

# ---------------------------------------------------------------- loss, as dated events (Step 8)
# Each event takes `clusters` groups of `size` neighbouring lots and leaves the same evidence on all of them.
EVENTS = [
    dict(id="rexall_fire", year=1994, grains=["core"], streets=["mill", "mill_east"], clusters=1, size=(2, 2), leaves=["gap_fenced", "gap_parking"],
         cause="the Rexall fire of March 1994, which took the drugstore and the shop beside it in one night",
         evidence=["the neighbour's painted side wall, with the ghost of a staircase on it", "a plywood hoarding, and behind it the drugstore's safe, too heavy to steal"]),
    dict(id="burger_lot", year=1979, grains=["core"], streets=["mill", "mill_east", "mill_west"], clusters=1, size=(1, 1), leaves=["gap_parking"],
         cause="cleared in 1979 for a hamburger franchise that never came; the chain went under the same winter",
         evidence=["a kerb cut, a concrete pad and the stump of a sign pole"]),
    dict(id="snow_roof", year=2001, grains=["core"], streets=["mill", "mill_west", "mill_east"], clusters=1, size=(1, 1), leaves=["rubble_lot"],
         cause="the roof came in under snow in February 2001 and the borough pulled the front down",
         evidence=["the back wall still standing, a hoarding on the street"]),
    dict(id="lunch_trade", year=1998, grains=["core"], streets=["mill_west", "mill"], clusters=1, size=(2, 3), leaves=["gap_gravel", "gap_parking"],
         cause="pulled down by the borough in 1998, after the mill's first shutdown took the lunch trade",
         evidence=["black and white shop-floor tile showing through the gravel", "a cellar hatch in the pavement, welded shut", "the next shop's side wall, tarred where the party wall was"]),
    dict(id="never_sold", year=1926, grains=["flats_east"], streets=["furnace_east", "ash_east"], clusters=2, size=(3, 4), leaves=["never_built"],
         cause="staked out in the 1926 addition and never sold",
         evidence=["kerb, hydrant and a surveyor's iron pin; no house ever stood here", "a kerb cut for a drive that was never poured", "the old field hedge, older than the kerb",
                   "a lot-number stake, re-set by the Kraus estate in the sixties"], never=True),
    dict(id="flood_1972", year=1972, grains=["flats_east", "flats"], streets=["furnace_east", "furnace"], clusters=1, size=(3, 4),
         leaves=["silt_lot"], cause="Tanner Run came up in the June 1972 flood; the lowest houses were bought out and cleared",
         evidence=["willows thirty years tall where the yards were, and no trace of a cellar", "rank grass and a line of willows; a kerb with no drive behind it",
                   "a hollow that holds water every spring", "a gatepost with the flood's high-water mark cut in it by somebody"]),
    dict(id="furnace_fire", year=1991, grains=["flats_east", "flats"], streets=["furnace_east", "furnace"], clusters=1, size=(4, 5),
         leaves=["foundation_lot", "steps_to_nothing"], cause="the Furnace Street fire of January 1991: a kerosene heater, a row of frame houses, one night",
         evidence=["scorched foundation block and front steps", "front steps and a chimney base, black on one side", "a foundation full of sumac; a strip of melted siding still in the grass",
                   "a concrete walk and a burned stump of a porch post", "a cellar hole with a bedstead in it"], fire=True),
    dict(id="first_shutdown", year=1997, grains=["flats_east"], streets=None, clusters=3, size=(2, 4), leaves=["steps_to_nothing", "foundation_lot"],
         cause="left empty in the first shutdown, stripped for copper, and pulled down by the county in 1997",
         evidence=["front steps, a cellar full of bricks, the gas pipe capped at the kerb", "a foundation and a furnace too heavy to carry off",
                   "three steps and an iron rail", "the outline of two rooms in block; a lilac by where the door was", "a walk, a water meter lid, a clothes pole still standing"]),
    dict(id="second_shutdown", year=2001, grains=["flats_east"], streets=None, clusters=4, size=(2, 4), leaves=["steps_to_nothing", "grass_lot", "foundation_lot"],
         cause="walked away from when the mill shut for good; the bank never came for it and the county took it down in 2001",
         evidence=["a concrete walk from the kerb to nothing; the neighbour's siding shows where the porch roof met it", "front steps with a house number still on the riser",
                   "a driveway apron and two strips of concrete into the grass", "a mailbox on a post at the kerb, the door hanging",
                   "a square of different grass where the house was", "a chain-link gate with no fence either side"]),
    dict(id="blight_grant", year=2003, grains=["flats_east", "flats"], streets=None, clusters=4, size=(2, 4), leaves=["grass_lot", "steps_to_nothing"],
         cause="demolished under the county's 2003 blight grant after years empty",
         evidence=["graded flat and seeded; the front steps left because they were concrete", "straw-coloured grass over fill that has settled in the shape of the cellar",
                   "a county stake with a faded tag", "the kerb painted with a demolition number", "two maples that were in the front yard, and nothing behind them"]),
    dict(id="darrow", year=2005, grains=["flats"], streets=None, clusters=6, size=(1, 2), leaves=["grass_lot", "side_garden", "rubble_lot"],
         cause="one of Vic Darrow's rentals, condemned in 2003 and pulled down in 2005",
         evidence=["the outline of the cellar in the grass", "a strip of the kitchen linoleum in the weeds", "the front walk, and DARROW on a tin sign wired to a post",
                   "fill that never took seed; a gas meter left standing", "a bathtub nobody hauled away", "two steps and a pile of asphalt shingles"]),
    dict(id="side_fires", year=1999, grains=["core_side"], streets=None, clusters=3, size=(1, 1), leaves=["side_garden", "grass_lot"],
         cause="burned in 1999 and not rebuilt; the neighbour bought the lot for back taxes",
         evidence=["a fence moved over to take it in", "a scorched maple still alive on one side", "a foundation capped and made into a patio"]),
    dict(id="rail_closures", year=2000, grains=["rail"], streets=None, clusters=5, size=(1, 2), leaves=["weeds_lot", "parked_trailers", "rubble_lot"],
         cause="shut within three years of the mill and scrapped for its steel",
         years=[(1997, "lost the mill's custom in the first shutdown, shut in 1997 and was cut up for scrap"), (2000, "shut in 2000, a year after the mill; the steel went to a dealer in Corbin Falls"),
                (1999, "closed the week the mill did, in 1999; the roof was sold off it"), (2002, "hung on until 2002 on county work, then was auctioned in lots and pulled down"),
                (1998, "burned in 1998, insured, and was not rebuilt"), (2001, "the owner retired in 2001 and found no buyer; the borough had it down as unsafe"),
                (1996, "moved to the county seat in 1996 and took the building's steel with it"), (2000, "bankrupt in 2000; the receiver sold everything that would unbolt")],
         evidence=["a concrete floor slab with anchor bolts sticking up", "a loading dock with no building behind it", "a floor slab and a scale pit full of water",
                   "a slab, a row of column stubs, and the name in tile at the office door", "a slab and a siding switch stand, rusted solid",
                   "a floor drain and a hydraulic lift's piston, standing alone", "a slab painted with bay numbers", "a brick office front, roofless, and the slab behind it"]),
    dict(id="cottage_fire", year=1983, grains=["rail_cottages"], streets=None, clusters=1, size=(2, 2), leaves=["foundation_lot"],
         cause="one of two cottages that burned together in 1983", evidence=["a chimney base in the brambles", "a stone doorstep and a cellar full of ash and bottles"], fire=True),
    dict(id="hollis_house", year=2006, grains=["ridge"], streets=None, clusters=1, size=(1, 1), leaves=["overgrown_lot"],
         cause="the Hollis house, empty from 1995, taken down in 2006 after the porch fell", evidence=["stone gateposts and a carriage step at the kerb"]),
]
WAS = PP.WAS
HOLDER = {"never_sold": "still in the Kraus estate's name", "darrow": "Vic Darrow still owns the ground and pays nothing on it",
          "first_shutdown": "the county took it at tax sale; nobody bid", "second_shutdown": "the county's, by default", "blight_grant": "the county land bank",
          "rail_closures": ["a holding company with a post box in another state", "the railway, which took the ground back for unpaid siding rent",
                            "a scrap dealer in Corbin Falls, who bought it for the steel and kept the land by accident", "the county, by tax sale",
                            "nobody the borough can find", "the last owner's widow, in a home in Corbin Falls", "a bank that has been merged three times since",
                            "the borough, which wants a buyer and has no askers"], "furnace_fire": "the families never rebuilt; the borough holds most of it for taxes",
          "flood_1972": "the borough, bought with the flood money and never to be built on", "rexall_fire": "the Rexall's owner's heirs",
          "burger_lot": "a bank in the county seat, which has forgotten it", "snow_roof": "the borough, by lien", "lunch_trade": "the borough holds it for taxes",
          "side_fires": "the neighbour, for back taxes", "cottage_fire": "the railway, which never re-let the ground", "hollis_house": "the Hollis heirs, who pay the taxes and do not come"}

STREET_TREES = {"ridge": "maple", "laurel": "oak", "orchard": "maple", "linden": "maple", "alder": "maple", "spring": "linden_tree"}
TREE_R = {"big": 3.0, "wood": 3.0, "small": 1.5, "scrub": 1.0, "thin": 0.5, "hedge": 1.5, "stump": 0.0}
HEIGHTS = {"mill stack": 45, "St. Brigid's steeple": 30, "water tower": 32, "war memorial and park gate": 5, "tannery chimney": 14,
           "waterworks window": 9, "salt dome": 12, "Kraus's hay barn": 9}


class Fill:
    def __init__(self, B):
        self.B = B
        self.T = B.T
        self.items = []
        self.trees = []
        self.ground = []
        self.links = []
        self.views = []
        self.events = []
        self.dropped = 0

    # -- a lot's local frame: u along the front, v into the lot
    def frame(self, lot):
        poly = lot["poly"]
        if not lot.get("edge"):
            c = poly.centroid
            minx, minz, maxx, maxz = poly.bounds
            return (minx, minz), (1.0, 0.0), (0.0, 1.0), maxx - minx, maxz - minz
        L = LineString(lot["edge"])
        t0, t1 = lot["t"]
        a = L.interpolate(max(0.0, t0))
        b = L.interpolate(min(L.length, t1))
        tx, tz = b.x - a.x, b.y - a.y
        n = math.hypot(tx, tz) or 1.0
        tx, tz = tx / n, tz / n
        nx, nz = -tz, tx
        c = poly.centroid
        if (c.x - a.x) * nx + (c.y - a.y) * nz < 0:
            nx, nz = -nx, -nz
        us, vs = [], []
        for x, z in poly.exterior.coords:
            us.append((x - a.x) * tx + (z - a.y) * tz)
            vs.append((x - a.x) * nx + (z - a.y) * nz)
        u0, v0 = min(us), max(0.0, min(vs))
        o = (a.x + tx * u0 + nx * v0, a.y + tz * u0 + nz * v0)
        return o, (tx, tz), (nx, nz), max(us) - min(us), max(vs) - v0

    @staticmethod
    def rect(fr, u, v, w, d, rot=0.0):
        """A w by d rectangle centred at (u, v) in the lot's frame, turned `rot` degrees."""
        o, t, n = fr[0], fr[1], fr[2]
        c, s = math.cos(math.radians(rot)), math.sin(math.radians(rot))
        pts = []
        for du, dv in ((-w / 2, -d / 2), (w / 2, -d / 2), (w / 2, d / 2), (-w / 2, d / 2)):
            uu, vv = u + du * c - dv * s, v + du * s + dv * c
            pts.append((o[0] + t[0] * uu + n[0] * vv, o[1] + t[1] * uu + n[1] * vv))
        return Polygon(pts)

    @staticmethod
    def at(fr, u, v):
        o, t, n = fr[0], fr[1], fr[2]
        return (o[0] + t[0] * u + n[0] * v, o[1] + t[1] * u + n[1] * v)

    def add(self, lot, kind, geom, **kw):
        """Things are never clipped. One that does not sit inside its lot, clear of what is there, is left out."""
        poly = lot["poly"]
        if kind in GROUND_COVERS:
            geom = geom.intersection(poly)
            if geom.is_empty or geom.area < 2:
                return None
            if geom.geom_type != "Polygon":
                geom = max(PB._pts(geom), key=lambda q: q.area, default=None)
                if geom is None:
                    return None
        else:
            if not poly.buffer(0.15).contains(geom):
                self.dropped += 1
                return None
            for g in lot.setdefault("solid", []):
                if g.intersects(geom) and g.intersection(geom).area > 0.05:
                    self.dropped += 1
                    return None
            n = lot.setdefault("count", {}).get(kind, 0)
            if n >= MANY.get(kind, 1) and kind not in BUILT and kind not in ("foundation", "front_steps", "hoarding", "alley_house"):
                return None                       # one trampoline is a family; three is a mistake
            lot["count"][kind] = n + 1
            lot["solid"].append(geom)
        it = {"kind": kind, "geom": geom, "lot": lot["id"]}
        it.update({k: v for k, v in kw.items() if v is not None})
        lot.setdefault("items", []).append(it)
        self.items.append(it)
        return it

    def put(self, lot, fr, kind, u, v, rng, rot=None, size=None, **kw):
        w, d = size or SIZE.get(kind, (1.5, 1.5))
        if rot is None:
            rot = rng.uniform(-12, 12) if kind not in ("washline",) else rng.uniform(-25, 25)
        return self.add(lot, kind, self.rect(fr, u, v, w, d, rot), **kw)

    def tree(self, x, z, kind, size, why, lot=None):
        t = {"x": round(x, 1), "z": round(z, 1), "kind": kind, "size": size, "why": why}
        if lot:
            t["lot"] = lot
        self.trees.append(t)

    def lot_tree(self, lot, fr, u, v, kind, size, why):
        x, z = self.at(fr, u, v)
        p = Point(x, z)
        if not lot["poly"].contains(p):
            return False
        r = 1.2 if size in ("big", "wood") else 0.5
        for g in lot.get("solid", []):
            if g.distance(p) < r:
                return False
        self.tree(x, z, kind, size, why, lot["id"])
        return True

    # ------------------------------------------------------------ the lots
    def fill_lots(self):
        B = self.B
        self.places = {p["id"]: p for p in self.T["P"]}
        layer_of = {b["id"]: b.get("layer") for b in PB.BLOCKS}
        # pass 1: frames, grain, who lives there
        for i, lot in enumerate(B.lots):
            lot["id"] = "lot_%03d" % i
            lot["n"] = i
            rng = PB._rng("lot", i)
            grain = lot.get("grain")
            if lot["kind"] == "named":
                grain = None
            if not grain:
                c = lot["poly"].representative_point()
                grain = B.grain_for(next((b for b in PB.BLOCKS if b["id"] == lot.get("block")), None), ("street", lot.get("street") or ""), (c.x, c.y))
            lot["grain"] = grain
            lot["layer"] = layer_of.get(lot.get("block")) or "L2"
            fr = self.frame(lot)
            lot["fr"] = fr
            lot["width"], lot["depth"] = round(fr[3], 1), round(fr[4], 1)
            fam = HOUSEHOLDS[FAMILY[grain]]
            face = (lot.get("block"), lot.get("street"))
            seen = self.__dict__.setdefault("kinds_on_face", {}).setdefault(face, [])
            # the same kind of household is not next door to itself, nor more than twice on one side of one block
            ok = [h for h in fam if h[1] != (seen[-1] if seen else None) and seen.count(h[1]) < 2] or [h for h in fam if h[1] != (seen[-1] if seen else None)] or fam
            hh = rng.choices(ok, weights=[h[0] for h in ok])[0]
            if lot["kind"] in ("front", "side"):
                seen.append(hh[1])
            lot["hh"] = hh
            lot["household"] = hh[1]
            if lot["kind"] == "named" and lot["poly"].area < 60:
                lot["kind"] = "common"           # a sliver cut off from a named lot by a lane is the lane's verge, not the place
            lot["fence"] = rng.choice(hh[2])
            lot["upkeep"] = round(min(1.0, max(0.0, hh[3] + rng.uniform(-0.12, 0.12))), 2)
            lot["vacant"] = False
        # a named place stands whole on its own lot: where its walls cross a lot line, the line moves
        for lot in B.lots:
            if lot["kind"] == "named":
                fp = Polygon(B.geo[lot["place"]]["rect"])
                if fp.intersection(lot["poly"]).area < fp.area * 0.995:
                    for m in B.lots:
                        if m is not lot and m["poly"].intersects(fp):
                            cut = m["poly"].difference(fp.buffer(0.4))
                            m["poly"] = cut if cut.geom_type == "Polygon" else max(PB._pts(cut), key=lambda q: q.area)
                    grown = unary_union([lot["poly"], fp.buffer(0.4)]).difference(self.roads)
                    lot["poly"] = grown if grown.geom_type == "Polygon" else max(PB._pts(grown), key=lambda q: q.area)
        # pass 2: which lots can carry a building at all. A piece that cannot is nobody's lot: it belongs to a neighbour.
        for lot in B.lots:
            if lot["kind"] in ("front", "side"):
                small = lot["fr"][4] < 9 or lot["fr"][3] < 3.2 or lot["poly"].area < 60
                lot["res"] = None if small else self.building(lot, lot["fr"], PB._rng("bld", lot["n"]))
        self.merge_pieces()
        # pass 3: what was lost, event by event; then who is left, one by one
        self.lose_lots()
        self.people()
        # pass 4: what stands there now
        for lot in B.lots:
            rng = PB._rng("fill", lot["n"])
            fr = lot["fr"]
            if lot["kind"] == "named":
                self.fill_named(lot, fr, rng)
            elif lot["kind"] == "common":
                self.fill_common(lot, rng)
            elif lot["kind"] == "yard":
                self.fill_works(lot, rng, lot["biz"])
            elif lot["kind"] in ("alley", "leftover"):
                self.fill_alley_lot(lot, fr, rng)
            elif lot["vacant"]:
                self.fill_vacant(lot, fr, rng)
            else:
                self.fill_built(lot, fr, rng)
        self.verify_people()
        self.alley_promises()
        self.field_hedge()

    def field_hedge(self):
        """The unsold 1926 lots are still one hay field under the stakes. The Kraus farm's old hedge crosses them on its own line,
        older than the lot lines; the mower goes round a few islands of sumac where a stone pile or a wet spot stopped the plough."""
        groups = {}
        for l in self.B.lots:
            if l.get("use") == "never_built":
                groups.setdefault(l.get("block"), []).append(l)
        for blk, lots in groups.items():
            rng = PB._rng("field", blk)
            u = unary_union([l["poly"] for l in lots])
            minx, minz, maxx, maxz = u.bounds
            for a, b in (((minx, minz + (maxz - minz) * rng.uniform(0.55, 0.8)), (maxx, minz + (maxz - minz) * rng.uniform(0.15, 0.4))),
                         ((minx + (maxx - minx) * rng.uniform(0.3, 0.6), minz), (minx + (maxx - minx) * rng.uniform(0.5, 0.8), maxz))):
                L = LineString([a, b])
                d = rng.uniform(0, 4)
                while d < L.length:
                    q = L.interpolate(d)
                    x, z = q.x + rng.gauss(0, 0.8), q.y + rng.gauss(0, 0.8)
                    lot = next((l for l in lots if l["poly"].contains(Point(x, z))), None)
                    if lot is not None and rng.random() < 0.82:
                        self.tree(x, z, rng.choice(["hawthorn", "hawthorn", "wild_cherry", "ash", "bramble"]), rng.choice(["hedge", "hedge", "big"]),
                                  "the Kraus farm's field hedge, older than the lot lines it crosses", lot["id"])
                    d += rng.choice([3, 4, 5, 7, 14]) * rng.uniform(0.8, 1.2)
            for l in lots:
                for k in range(max(1, int(l["poly"].area / 380))):
                    x, z = self.inside_point(l, rng)
                    kind = rng.choice(["sumac", "hawthorn", "bramble"])
                    for j in range(rng.randint(3, 7)):
                        px, pz = x + rng.gauss(0, 1.8), z + rng.gauss(0, 1.8)
                        if l["poly"].contains(Point(px, pz)):
                            self.tree(px, pz, kind, rng.choice(["scrub", "small"]), "an island the hay mower goes round: a stone pile under it", l["id"])

    def verify_people(self):
        """Nobody is described by a thing that is not there. A missing thing is tried anywhere on the lot; failing that, the description changes."""
        d0 = self.dropped
        softer = {"man with trucks": "works away, home at weekends", "yard foreman, fishes": "yard foreman", "dog people": "keeps to themselves",
                  "contractor who bought it cheap": "bought it cheap and means to fix it", "laid-off millwright, heats with wood": "heats with coal", "scrapper": "odd jobs",
                  "young family, renting": "young couple, renting", "freight shed hand and family": "freight shed hand"}
        for lot in self.B.lots:
            if lot.get("vacant") or lot["kind"] not in ("front", "side") or lot["grain"] in ("rail",) or not lot.get("building"):
                continue
            rng = PB._rng("verify", lot["n"])
            kinds = set(it["kind"] for it in lot.get("items", []))
            kind = lot["household"].split("; ")[0]
            wants = [(PP.KIND_MUST.get(kind), "kind"), (lot.get("extra"), "fact")]
            for need, why in wants:
                if not need or need == "porch":
                    continue
                if need in kinds or (need == "garage" and "carriage_house" in kinds):
                    continue
                sz = SIZE.get(need, (3.4, 6.0) if need == "garage" else (1.5, 1.5))
                bx = lot["poly"].bounds
                done = None
                for tries in range(80):
                    x, z = rng.uniform(bx[0], bx[2]), rng.uniform(bx[1], bx[3])
                    ww, dd = sz if tries % 2 == 0 else (sz[1], sz[0])
                    done = self.add(lot, need, Polygon([(x - ww / 2, z - dd / 2), (x + ww / 2, z - dd / 2), (x + ww / 2, z + dd / 2), (x - ww / 2, z + dd / 2)]))
                    if done:
                        break
                if done:
                    continue
                if why == "fact":
                    self.plain_fact(lot, rng)
                else:
                    rest = lot["household"].split("; ", 1)
                    lot["household"] = softer.get(kind, kind) + ("; " + rest[1] if len(rest) > 1 else "")
        self.dropped = d0

    def alley_promises(self):
        """What an alley's description says stands along it must stand along it."""
        B = self.B
        self._keep_dropped = self.dropped
        for aid, wants in PP.ALLEY_THINGS.items():
            ap = B.alley_polys.get(aid)
            if ap is None:
                continue
            lots = [l for l in B.lots if l["kind"] in ("front", "side", "named") and not l.get("vacant") and l.get("building") and l["poly"].distance(ap) < 0.8]
            for kind, n in wants:
                if kind == "dumpster":
                    lots = [l for l in lots if l["kind"] == "named"]
                have = [l for l in lots if any(it["kind"] == kind for it in l.get("items", []))]
                sz = SIZE.get(kind, (3.4, 6.0) if kind == "garage" else (1.5, 1.5))
                for l in lots:
                    if len(have) >= n:
                        break
                    if l in have:
                        continue
                    rng = PB._rng("promise", aid, kind, l["n"])
                    from shapely.ops import nearest_points
                    q = nearest_points(l["poly"], ap)[0]
                    c = l["poly"].centroid
                    dx, dz = c.x - q.x, c.y - q.y
                    nn = math.hypot(dx, dz) or 1.0
                    for tries in range(40):
                        off = max(sz) / 2 + 0.8 + rng.uniform(0, 2.5 + tries * 0.1)
                        x, z = q.x + dx / nn * off + rng.gauss(0, 2.0 + tries * 0.1), q.y + dz / nn * off + rng.gauss(0, 2.0 + tries * 0.1)
                        ww, dd = sz if tries % 2 == 0 else (sz[1], sz[0])
                        g = Polygon([(x - ww / 2, z - dd / 2), (x + ww / 2, z - dd / 2), (x + ww / 2, z + dd / 2), (x - ww / 2, z + dd / 2)])
                        if self.add(l, kind, g, **({"door": "alley", "state": "door gone" if len(have) % 3 == 0 else rng.choice(["sound", "leaning", "padlocked"])} if kind == "garage" else {})):
                            have.append(l)
                            break
                if len(have) < n:
                    B.problems.append("%s promises %d lots with a %s; only %d have one" % (aid, n, kind, len(have)))
                if aid == "water_alley" and kind == "garage":          # "a few garages with the doors gone"
                    gs = sorted((it for l in lots for it in l.get("items", []) if it["kind"] == "garage"), key=lambda it: it["geom"].centroid.x)
                    for k, it in enumerate(gs):
                        if k % 3 == 1:
                            it["state"] = "door gone"
        self.dropped = self._keep_dropped

    def merge_pieces(self):
        """Pieces no house fits on. A strip along a side street is the corner lot's own ground: corner lots were platted wide.
        A piece big enough to be somebody's is its own lot, reached from the alley, or a working yard on the rail side.
        What touches no lot is the borough's."""
        B = self.B
        from shapely.ops import polylabel
        odd = [l for l in B.lots if l["kind"] in ("front", "side") and l.get("res") is None]
        for l in sorted(odd, key=lambda q: q["poly"].area):
            area = l["poly"].area
            try:
                r = l["poly"].exterior.distance(polylabel(l["poly"], tolerance=1.0))
            except Exception:
                r = 0.0
            if l["grain"] == "rail" and area >= 250 and r >= 5:
                l["kind"] = "yard"
                continue
            if l["grain"] not in ("ridge", "rail", "core") and area >= 250 and r >= 4.2:
                l["kind"] = "alley"
                continue
            hosts = [m for m in B.lots if m is not l and (m["kind"] == "named" or (m["kind"] in ("front", "side") and m.get("res") is not None))
                     and m["poly"].distance(l["poly"]) < 0.6]
            best, blen = None, 0.0
            for m in hosts:
                shared = m["poly"].buffer(0.5).intersection(l["poly"].boundary).length
                if shared > blen:
                    best, blen = m, shared
            if best is not None and blen >= 3.0 and area < 1500:
                merged = unary_union([best["poly"], l["poly"]]).buffer(0.3).buffer(-0.3)
                best["poly"] = merged if merged.geom_type == "Polygon" else max(PB._pts(merged), key=lambda q: q.area)
                best["side_yard"] = round(best.get("side_yard", 0) + area)
                best.setdefault("side_polys", []).append(l["poly"])
                B.lots.remove(l)
            else:
                l["kind"] = "common"

    def near_bypass(self, pt, d=46):
        if not hasattr(self, "_r9"):
            self._r9 = self.T["LineString"](self.T["ROUTE9"]["points"])
            self._rail = self.T["LineString"](self.T["RAILWAY"]["points"])
        return self._r9.distance(Point(pt)) < d

    def thicket(self, lot, rng, clumps, kinds, why, sizes=("scrub", "small", "small")):
        """Growth that came up on open ground nobody uses: in clumps round where the first seed took, not in a spread."""
        from shapely import contains_xy
        minx, minz, maxx, maxz = lot["poly"].bounds
        tries, done = 0, 0
        while done < clumps and tries < clumps * 30:
            tries += 1
            x, z = rng.uniform(minx, maxx), rng.uniform(minz, maxz)
            if not lot["poly"].contains(Point(x, z)):
                continue
            done += 1
            kind = rng.choice(kinds)
            for k in range(rng.randint(3, 9)):
                px, pz = x + rng.gauss(0, 2.6), z + rng.gauss(0, 2.6)
                pt = Point(px, pz)
                if lot["poly"].contains(pt) and all(g.distance(pt) > 0.6 for g in lot.get("solid", [])):
                    self.tree(px, pz, kind, rng.choice(sizes), why, lot["id"])

    def fill_common(self, lot, rng):
        """Ground no house could stand on and no neighbour took: a verge, a bank, a wedge. It has one owner and one use."""
        c = lot["poly"].representative_point()
        H = self.T["height"]
        steep = abs(H(c.x, c.y + 6) - H(c.x, c.y - 6)) > 3.5
        g = lot["grain"]
        area = lot["poly"].area
        fr = lot["fr"]
        lot["fence"] = "none"
        lot["upkeep"] = 0.2
        if self.near_bypass((c.x, c.y)) and c.y > 150:
            lot["household"] = "the state highway department"
            lot["use"], lot["was"] = "highway_margin", "taken with the bypass: ground beside the piers and the bank, inside the state's wire fence, mown by nobody"
            self.add(lot, "rough_grass", lot["poly"])
            for kind in ("riprap", "guardrail_stack", "drain_outfall", "riprap"):
                self.heap(lot, rng, self.inside_point(lot, rng), [kind], 1, 0.5)
            self.thicket(lot, rng, max(2, int(area / 170)), ["sumac", "sumac", "ailanthus", "bramble"], "sumac on the highway's ground, never cut")
            return
        lot["household"] = "the borough" if g != "rail" else "the railway"
        if steep:
            lot["use"], lot["was"] = "bank", "never built on: too steep. The borough cuts it once a year."
        elif g == "rail":
            lot["use"], lot["was"] = "railway_margin", "never built on: railway ground outside the fence, where a siding ran until the sixties"
        else:
            lot["use"], lot["was"] = "verge", "never built on: a strip left between the street and what is behind it"
        self.add(lot, "rough_grass" if g != "rail" else "cinder_yard", lot["poly"])
        if g == "rail" and area > 250:
            for k in range(max(1, int(area / 450))):
                self.heap(lot, rng, self.inside_point(lot, rng), ["sleeper_stack", "sleeper_stack", "ballast_heap", "rail_stub"], rng.randint(1, 3), 2.0)
            self.thicket(lot, rng, max(2, int(area / 150)), ["birch", "birch", "sumac", "ailanthus"], "birch on the old siding's cinders")
        elif area > 250:
            self.thicket(lot, rng, max(2, int(area / 160)), ["sumac", "bramble", "box_elder"] if g != "ridge" else ["sumac", "bramble", "maple"], "nobody mows it")
        self.fence_growth(lot, rng, max(1, int(lot["poly"].length / 45)), ["sumac", "box_elder", "ailanthus", "bramble"] if g != "ridge" else ["sumac", "bramble", "maple"])

    def inside_point(self, lot, rng):
        minx, minz, maxx, maxz = lot["poly"].bounds
        inner = lot["poly"].buffer(-3)
        if inner.is_empty:
            c = lot["poly"].representative_point()
            return (c.x, c.y)
        for k in range(40):
            x, z = rng.uniform(minx, maxx), rng.uniform(minz, maxz)
            if inner.contains(Point(x, z)):
                return (x, z)
        c = inner.representative_point()
        return (c.x, c.y)

    def people(self):
        """Who is behind each door. A kind of household plus one fact; a fact about the last or the only of something is used once in the town."""
        B = self.B
        used, by_block = {}, {}
        biz_left = list(PP.BUSINESSES)
        yards_left = list(PP.YARDS)
        for lot in B.lots:
            rng = PB._rng("who", lot["n"])
            if lot["kind"] == "yard":
                biz = yards_left.pop(rng.randrange(len(yards_left))) if yards_left else dict(PP.YARDS[0])
                lot["biz"], lot["household"], lot["upkeep"], lot["fence"], lot["use"] = biz, biz["name"], biz["upkeep"], biz["fence"], "working_yard"
                continue
            if lot["kind"] not in ("front", "side") or lot["vacant"]:
                continue
            fam = FAMILY[lot["grain"]]
            if fam == "works":
                pref = [b for b in biz_left if b["blocks"] and lot.get("block") in b["blocks"]]
                pool = pref or [b for b in biz_left if not b["blocks"]] or biz_left
                biz = pool[rng.randrange(len(pool))] if pool else dict(PP.BUSINESSES[2])
                if biz in biz_left:
                    biz_left.remove(biz)
                lot["biz"], lot["household"], lot["upkeep"], lot["fence"] = biz, biz["name"], biz["upkeep"], biz["fence"]
                continue
            tags = PP.TAGS.get(lot["hh"][1], set())
            lot["tags"] = tags
            pool = [q for q in PP.P[fam] if q[1] <= tags and not (q[2] & tags) and used.get(q[0], 0) < q[3]]
            blk = by_block.setdefault(lot.get("block") or lot.get("street") or ("no block", lot["grain"]), set())
            fresh = [q for q in pool if q[0] not in blk]
            if not fresh:
                self.plain_fact(lot, rng)          # nothing left that would not repeat on this block: a plain fact, with its own year
                continue
            q = rng.choice(fresh)
            used[q[0]] = used.get(q[0], 0) + 1
            blk.add(q[0])
            lot["household"] = "%s; %s" % (lot["hh"][1], fmt(q[0], rng))
            lot["extra"] = q[4]
            if "fence" in q[0] and lot["fence"] == "none":
                lot["fence"] = "chain_link"

    def lose_lots(self):
        B = self.B
        pool = [l for l in B.lots if l["kind"] in ("front", "side") and not l.get("side_yard") and l["poly"].area >= 220]
        was_left = {g: list(v) for g, v in WAS.items()}
        for ev in EVENTS:
            rng = PB._rng("event", ev["id"])
            taken = []
            for c in range(ev["clusters"]):
                elig = [l for l in pool if not l["vacant"] and l["grain"] in ev["grains"] and (ev["streets"] is None or l.get("street") in ev["streets"])]
                if not elig:
                    break
                if ev["grains"][0] in ("flats", "flats_east"):
                    # loss is thickest in the south-east, the last ground built on and the first let go
                    wts = [math.exp(-math.dist(l["poly"].centroid.coords[0], PB.LOSS_CENTRE) / 110.0) for l in elig]
                else:
                    wts = [1.0] * len(elig)
                seed = rng.choices(elig, weights=wts)[0]
                n = rng.randint(*ev["size"])
                sc = seed["poly"].centroid
                near = sorted([l for l in elig if l.get("block") == seed.get("block") and l.get("street") == seed.get("street")],
                              key=lambda l: l["poly"].centroid.distance(sc))[:n]
                for l in near:
                    left = sum(1 for q in pool if q.get("block") == l.get("block") and not q["vacant"])
                    if left <= 3:
                        break                      # every block keeps its last few households: someone is always still there
                    if l.get("street") in ("court", "garrow") and l["poly"].centroid.y > -120 and any(
                            q["vacant"] for q in pool if q.get("block") == l.get("block") and q.get("street") == l.get("street")):
                        break                      # the two spines above Tanner Street stayed lived in: one gap to a block face, no more
                    l["vacant"] = True
                    l["event"] = ev["id"]
                    l["lost_year"] = ev["year"] if "years" not in ev else ev["years"][len(taken) % len(ev["years"])][0]
                    l["use"] = rng.choice(ev["leaves"])
                    if ev.get("never"):
                        l["was"] = "nothing: " + ev["cause"]
                    else:
                        wl = was_left[l["grain"]]
                        what = wl.pop(PB._rng("was", l["id"]).randrange(len(wl))) if (l["grain"] in ("core", "rail") and wl) else PB._rng("was", l["id"]).choice(WAS[l["grain"]])
                        l["was"] = "%s; %s" % (what, ev["cause"] if "years" not in ev else ev["years"][len(taken) % len(ev["years"])][1])
                    l["evidence"] = ev["evidence"][len(taken) % len(ev["evidence"])]
                    l["fire"] = bool(ev.get("fire"))
                    hd = HOLDER.get(ev["id"], "the borough holds it for taxes")
                    l["household"] = "nobody: " + (hd if isinstance(hd, str) else hd[len(taken) % len(hd)])
                    if l["use"] == "side_garden":
                        l["household"] = "the neighbour, who fenced it in"
                    l["upkeep"] = 0.1
                    l["fence"] = "none" if l["use"] not in ("gap_fenced", "side_garden") else ("hoarding" if l["use"] == "gap_fenced" else "chain_link")
                    taken.append(l["id"])
            e = {"id": ev["id"], "year": ev["year"], "cause": ev["cause"], "evidence": ev["evidence"], "lots": taken}
            if "years" in ev:
                e["years"] = sorted(set(y for y, _ in ev["years"]))
                e["note"] = "one closure after another, 1996 to 2002; each lot carries its own year"
            self.events.append(e)

    def building(self, lot, fr, rng, kind_override=None):
        """A footprint that fits whole inside the lot, or None."""
        g = PB.GRAIN[lot["grain"]]
        w, depth = fr[3], fr[4]
        grain = lot["grain"]
        sb = rng.uniform(*g["setback"])
        gap = rng.uniform(*g["side_gap"])
        long_shed = grain == "rail" and rng.random() < 0.6
        if grain == "core":
            bw = w
        elif grain == "rail":
            bw = min(w - 2 * gap, rng.uniform(10, 15) if long_shed else rng.uniform(16, 30))
        else:
            cap = {"flats": (6.0, 10.5), "flats_east": (6.0, 9.5), "core_side": (6.5, 11.0), "rail_cottages": (5.0, 7.0), "ridge": (9.5, 15.0)}[grain]
            bw = min(w - 2 * gap, rng.uniform(*cap))
        # Tyrone's houses run 8 to 20 m on the long side: most are near the middle, one in five is a long one built on behind
        bd = rng.uniform(*g["bld_d"]) * (rng.uniform(1.25, 1.6) if grain not in ("core", "rail") and rng.random() < 0.2 else rng.uniform(0.8, 1.1))
        if long_shed:
            bd = min(depth * 0.62, rng.uniform(28, 46))       # a freight shed is long and narrow, end-on to the road, with a siding door down one side
        if grain not in ("core", "rail") and rng.random() < 0.25:
            sb += rng.uniform(1.5, 3.5)       # an older house, set back before the building line was agreed
        rot = 0.0
        if grain not in ("core",) and rng.random() < 0.3:
            rot = rng.uniform(-3.5, 3.5)       # one house in three was squared to its own lot line, not the street
        u = w / 2 if grain in ("core",) else rng.uniform(gap + bw / 2, max(gap + bw / 2, w - gap - bw / 2))
        roads = self.roads
        for k in range(6):
            if bw < 4.6 or bd < 5.5:
                return None
            fp = self.rect(fr, u, sb + bd / 2, bw, bd, rot)
            inside = fp.intersection(lot["poly"]).area / fp.area
            hs = [self.T["height"](x, z) for x, z in fp.exterior.coords]
            if max(hs) - min(hs) > (2.8 if grain != "rail" else 6.5):       # a works shed is cut into the bank at the back; a house is not
                sb += 2.5          # too steep to stand on here: set it further back, or do without
                if sb > 16:
                    return None
                continue
            if inside > 0.985 and not fp.intersects(roads):
                st = rng.randint(*g["storeys"])
                kind = kind_override or rng.choice(g["kinds"])
                note = None
                if grain in ("flats", "rail_cottages"):
                    # the company built each side of each block from one plan in one summer. One house in eight has been rebuilt since.
                    fr_ = PB._rng("row", lot.get("block"), lot.get("street"))
                    row_kind = fr_.choice(["double", "double", "double", "row", "walkup"] if grain == "flats" else ["cottage"])
                    row_st = fr_.choice([2, 2, 3] if grain == "flats" and row_kind != "double" else ([2] if grain == "flats" else [1, 2]))
                    if rng.random() < 0.12:
                        kind, st, note = "house", rng.choice([1, 2]), rng.choice(["rebuilt after a fire in the sixties", "a ranch house put up on the old cellar in 1974", "the foreman's house, built bigger from the start"])
                    else:
                        kind, st = row_kind, row_st
                if grain == "ridge" and lot.get("street") not in ("ridge", "linden", "garrow", "alder"):
                    # three storeys only where the managers built, on Ridge Avenue and round the park; the hill below is two-storey foursquares
                    st, kind = 2, "foursquare"
                out = {"kind": kind, "storeys": st, "footprint": fp, "setback": round(sb, 1), "turned_deg": round(rot, 1)}
                if note:
                    out["note"] = note
                return out, sb + bd, u, bw
            if grain == "core" and inside > 0.9:
                fp2 = fp.intersection(lot["poly"]).difference(roads)
                fp2 = max(PB._pts(fp2), key=lambda q: q.area, default=None)
                # a party-wall shop takes the shape of its lot; that is a whole building, not a sliver
                if fp2 is not None and fp2.area > 45 and fp2.minimum_rotated_rectangle.area < fp2.area * 1.25:
                    return {"kind": kind_override or rng.choice(g["kinds"]), "storeys": rng.randint(*g["storeys"]), "footprint": fp2, "setback": 0.0,
                            "turned_deg": 0.0}, sb + bd, u, bw
            bw *= 0.9
            bd *= 0.93
            sb += 0.3
            u = w / 2
            rot = 0.0
        if grain in ("core", "rail"):
            return None
        # an awkward lot on a curve or a slope: the house goes where the lot is widest, however far back that is
        from shapely.ops import polylabel
        try:
            c = polylabel(lot["poly"], tolerance=1.0)
        except Exception:
            return None
        r = lot["poly"].exterior.distance(c)
        side = min(1.36 * r, 13.0)
        if side < 6.4:
            return None
        o, t, n = fr[0], fr[1], fr[2]
        cu, cv = (c.x - o[0]) * t[0] + (c.y - o[1]) * t[1], (c.x - o[0]) * n[0] + (c.y - o[1]) * n[1]
        fp = self.rect(fr, cu, cv, side, side * rng.uniform(0.85, 1.0), 0.0)
        hs = [self.T["height"](x, z) for x, z in fp.exterior.coords]
        if fp.intersection(lot["poly"]).area / fp.area < 0.985 or fp.intersects(roads) or max(hs) - min(hs) > 2.8:
            return None
        st = 2 if grain == "ridge" and c.y < 222 else rng.randint(*g["storeys"])
        return {"kind": "foursquare" if grain == "ridge" else rng.choice(g["kinds"]), "storeys": st, "footprint": fp, "setback": round(cv - side / 2, 1),
                "turned_deg": 0.0, "sited": "where the lot is widest"}, cv + side / 2, cu, side

    def fill_built(self, lot, fr, rng):
        w, depth = fr[3], fr[4]
        b, rear, u, bw = lot["res"]
        grain = lot["grain"]
        corner = sum(1 for sp in self.B.street_polys.values() if sp.distance(lot["poly"]) < 0.5) >= 2
        odd_left = self.__dict__.setdefault("odd_left", list(ODD))
        if corner and grain in ("flats", "flats_east", "core_side") and odd_left and rng.random() < 0.2:
            what, st, _ = odd_left.pop(rng.randrange(len(odd_left)))
            b["kind"], b["storeys"], b["what"] = "odd", st, what
            lot["household"] = what
            lot["hh"] = HOUSEHOLDS["shop"][1 if "shut" in what or "old office" in what else 0]
            lot["upkeep"] = 0.3
        lot["building"] = b
        if lot.get("street") and grain not in ("rail",) and self.B.street_polys[lot["street"]].distance(lot["poly"]) > 3.0 and self.touches_alley(lot):
            # cut off from its street by what was built in front: its door is on the alley now
            aid = min(self.B.alley_polys, key=lambda k: self.B.alley_polys[k].distance(lot["poly"]))
            lot["faces"] = "alley:" + aid
            b["what"] = "a small house behind the street, with its door and its number on %s" % PB._ALLEY_NAMES.get(aid, "the alley")
            lot["household"] = self.alley_tenant(rng)
            lot["hh"] = HOUSEHOLDS["flats"][3]
            lot["extra"] = None
            lot["alley_house"] = True
        lot.setdefault("solid", []).append(b["footprint"])
        house = grain not in ("core", "rail") and b["kind"] != "odd"
        wants_porch = "porch" in lot["household"]
        if house and b["setback"] >= 1.8 and (wants_porch or rng.random() < 0.75):
            lot["has_porch"] = self.put(lot, fr, "porch", u + rng.uniform(-0.2, 0.2) * bw, b["setback"] - 0.9, rng, rot=b["turned_deg"], size=(bw * rng.uniform(0.5, 1.0), 1.7),
                     state=rng.choice(["open", "enclosed with storm windows", "sagging", "open"])) is not None
        if wants_porch and not lot.get("has_porch"):
            self.plain_fact(lot, rng)
        rear_in = rear
        if grain == "core" and b["kind"] != "odd" and depth - rear > 10:
            # Mill Street's shops grew backwards: a one-storey store room, then a yard wall, then an outbuilding on the alley
            if rng.random() < 0.7:
                ad = rng.uniform(4.0, 8.5)
                aw = w * rng.uniform(0.45, 0.8)
                side = rng.choice([-1, 1])
                if self.put(lot, fr, "rear_addition", w / 2 + side * (w - aw) / 2 * 0.98, rear + ad / 2 + 0.03, rng, rot=0, size=(aw - 0.3, ad),
                            what=rng.choice(["one-storey store room, flat roof", "a kitchen and wash-house built on in brick", "stock room with a roller door", "the old bakehouse"])):
                    rear_in = rear + ad
            if depth - rear_in > 12 and rng.random() < 0.6:
                gw, gd = min(w - 0.8, rng.uniform(3.4, 5.5)), rng.uniform(4.5, 6.5)
                self.put(lot, fr, "garage", rng.choice([gw / 2 + 0.4, w - gw / 2 - 0.4]), depth - 0.6 - gd / 2, rng, rot=0, size=(gw, gd), door="alley",
                         state=rng.choice(["brick, a coal store once", "sheet iron, padlocked", "a delivery van's garage, the van long gone", "roof gone, used for bins"]))
        if house and depth - rear > 9 and rng.random() < 0.55:
            ad = rng.uniform(2.6, 5.5)
            aw = bw * rng.uniform(0.4, 0.7)
            side = rng.choice([-1, 1])
            if self.put(lot, fr, "rear_addition", u + side * (bw - aw) / 2, rear + ad / 2 + 0.03, rng, rot=b["turned_deg"], size=(aw, ad),
                        what=fmt(rng.choice(PP.REAR), rng)):
                rear_in = rear + ad
        if grain not in ("rail", "core"):
            self.add(lot, "lawn" if lot["upkeep"] > 0.55 else "rough_grass", lot["poly"])
        if grain == "rail":
            biz = lot.get("biz") or PP.BUSINESSES[2]
            b["kind"], b["what"] = biz["building"], biz["name"]
            self.fill_works(lot, rng, biz)
        else:
            self.fill_back(lot, fr, rng, rear, rear_in, u, bw)
        if grain == "ridge" and b["setback"] > 5:
            cu = rng.uniform(2, w - 2)
            for k in range(rng.randint(0, 3)):
                self.lot_tree(lot, fr, cu + rng.gauss(0, 2.5), rng.uniform(1.5, b["setback"] - 2), rng.choice(["maple", "spruce", "beech", "oak"]), "big",
                              "planted in the front yard when the house was built")
        if lot.get("side_yard") and grain != "rail":
            lot["side_yard_note"] = "a wide corner lot, as platted: it takes in the strip along the side street (%d m2 more than its neighbours)" % lot["side_yard"]
            kept = "own" in lot.get("tags", set()) and lot["upkeep"] > 0.5
            for sp in lot.get("side_polys", []):
                c = sp.representative_point()
                kind = rng.choice(list(lot["hh"][5]) + ["vegetable_garden"]) if kept else "parked_car"
                wd = SIZE.get(kind, (2, 2))
                self.add(lot, kind, Polygon([(c.x - wd[0] / 2, c.y - wd[1] / 2), (c.x + wd[0] / 2, c.y - wd[1] / 2), (c.x + wd[0] / 2, c.y + wd[1] / 2), (c.x - wd[0] / 2, c.y + wd[1] / 2)]))

    def fill_works(self, lot, rng, biz):
        """A working yard is laid out by its work: a gate, a lane from the gate to the door, the stock in rows off that lane,
        a heap in a back corner. What is open is the lane the trucks use, and it is no wider than they need."""
        fr = self.frame(lot)
        w, depth = fr[3], fr[4]
        o, t, n = fr[0], fr[1], fr[2]
        dropped = self.dropped                      # a row that runs off an odd-shaped yard just stops; that is not a thing left out
        self._restore = dropped
        dead = biz["state"] == "dead"
        lot["works"] = {"business": biz["name"], "state": biz["state"], "stock": biz["row"]}
        self.add(lot, "weeds" if dead else ("apron" if biz["upkeep"] >= 0.4 else "gravel_patch"), lot["poly"])
        b = lot.get("building")
        keep = None
        if b:
            fp = b["footprint"]
            us = [(x - o[0]) * t[0] + (z - o[1]) * t[1] for x, z in fp.exterior.coords]
            vs = [(x - o[0]) * n[0] + (z - o[1]) * n[1] for x, z in fp.exterior.coords]
            bu, bw, rear = (min(us) + max(us)) / 2, max(us) - min(us), max(vs)
            gate_u = bu + bw / 2 + 4.5 if bu < w / 2 else bu - bw / 2 - 4.5
            gate_u = min(max(gate_u, 3.5), w - 3.5)
            keep = fp.buffer(3.0)                       # the doors stay clear
        else:
            bu, bw, rear = w / 2, 0.0, 0.0
            gate_u = w * rng.uniform(0.35, 0.65)
            if w < SIZE.get(biz["row"], (2.4, 5))[1] + 1.2:      # too narrow for rows across: the lane keeps to one side
                gate_u = w - 3.2
        lane_len = min(depth - 2, max(rear + 8, depth * 0.75))
        lane = self.rect(fr, gate_u, lane_len / 2, 5.0, lane_len)
        self.add(lot, "ruts", lane, what=biz["open"])
        if biz["fence"] != "none":
            self.put(lot, fr, "gate", gate_u, 0.5, rng, rot=0, state="chained, the chain rusted to the post" if dead else "open in working hours")
        blocked = lane.buffer(0.3) if keep is None else unary_union([lane.buffer(0.3), keep])
        # by the loading door
        for k, kind in enumerate(biz.get("door", [])):
            sz = SIZE.get(kind, (2, 2))
            if b:
                self.put(lot, fr, kind, bu + (k - 0.5) * (sz[0] + 0.8), rear + 0.6 + sz[1] / 2, rng, rot=rng.uniform(-4, 4))
        # the stock, in rows end-on to the lane, double rows back to back, with gaps where something was sold or hauled off
        row = biz["row"]
        wr, lr = SIZE.get(row, (2.4, 5))
        aisle = 6.0 if lr < 7 else 8.5
        us, u, pair = [], lr / 2 + 0.7, False
        while u < w - lr / 2 - 0.5:
            us.append(u)
            u += (lr + 0.4) if pair else (lr + aisle)
            pair = not pair
        gap = 0.0 if row == "storage_unit" else 0.7
        for uu in us:
            v = 1.2 + rng.uniform(0, 1.5)
            while v + wr < depth - 0.6:
                g = self.rect(fr, uu, v + wr / 2, lr, wr, rng.uniform(-2.5, 2.5) if gap else 0.0)
                if not g.intersects(blocked):
                    if rng.random() < biz["p"]:
                        self.add(lot, row, g)
                    elif biz["state"] != "working" and rng.random() < 0.35:
                        c = g.centroid
                        for k in range(rng.randint(2, 5)):
                            pt = Point(c.x + rng.gauss(0, 1.2), c.y + rng.gauss(0, 1.2))
                            if lot["poly"].contains(pt):
                                self.tree(pt.x, pt.y, rng.choice(["ailanthus", "birch", "sumac"]), rng.choice(["scrub", "small"]), "came up where the stock was sold off", lot["id"])
                v += wr + gap + (rng.uniform(0.0, 0.6) if gap else 0.0)
        if not us:
            side = wr / 2 + 0.7 if gate_u > w / 2 else w - wr / 2 - 0.7
            v, first = 2.0, True
            while v + lr < depth - 0.6:
                g = self.rect(fr, side, v + lr / 2, wr, lr, rng.uniform(-2, 2))
                if not g.intersects(blocked) and (first or rng.random() < biz["p"]):
                    if self.add(lot, row, g):
                        first = False
                v += lr + 1.0
        # what else the business keeps: by the gate, or beside the door
        for k, kind in enumerate(biz.get("extra", [])):
            sz = SIZE.get(kind, (2, 2))
            if kind in ("light_pole", "sale_sign"):
                self.put(lot, fr, kind, min(max(gate_u + (3.6 if k % 2 == 0 else -3.6), 1), w - 1), 1.5 + 14 * (k // 2), rng, rot=0)
            else:
                for tries in range(6):
                    x, z = self.inside_point(lot, rng)
                    g = Polygon([(x - sz[0] / 2, z - sz[1] / 2), (x + sz[0] / 2, z - sz[1] / 2), (x + sz[0] / 2, z + sz[1] / 2), (x - sz[0] / 2, z + sz[1] / 2)])
                    if (keep is None or not g.intersects(keep)) and self.add(lot, kind, g):
                        break
        # the heap in a back corner
        for k, kind in enumerate(biz.get("heap", [])):
            cu = 3.0 if (k + lot["n"]) % 2 else w - 3.0
            for j in range(rng.randint(1, 3)):
                self.put(lot, fr, kind, cu + rng.gauss(0, 2.0), depth - 2.5 - abs(rng.gauss(0, 2.5)), rng, rot=rng.uniform(0, 180))
        self.fence_growth(lot, rng, 5 if dead else (3 if biz["state"] == "failing" else 1), ["ailanthus", "birch", "sumac"])
        if dead:
            self.thicket(lot, rng, max(1, int(lot["poly"].area / 500)), ["ailanthus", "birch"], "through the gravel since the gate was chained")
        self.dropped = dropped

    def fill_named(self, lot, fr, rng):
        p = self.places[lot["place"]]
        fp = Polygon(self.B.geo[p["id"]]["rect"])
        lot["building"] = {"place": p["id"], "kind": p.get("home") or p.get("interior") or "named", "storeys": p.get("storeys", 2), "footprint": fp}
        lot.setdefault("solid", []).append(fp)
        o, t, n = fr[0], fr[1], fr[2]
        us = [(x - o[0]) * t[0] + (z - o[1]) * t[1] for x, z in fp.exterior.coords]
        vs = [(x - o[0]) * n[0] + (z - o[1]) * n[1] for x, z in fp.exterior.coords]
        rear, u, bw = max(vs), (min(us) + max(us)) / 2, max(us) - min(us)
        if p.get("home"):
            fam = HOUSEHOLDS["flats" if lot["grain"] in ("flats", "flats_east", "core", "rail", "rail_cottages") else FAMILY[lot["grain"]]]
            if lot["grain"] == "core":
                fam = HOUSEHOLDS["shop"][:1]
            hh = rng.choices(fam, weights=[h[0] for h in fam])[0]
            lot["hh"] = hh
            lot["household"] = p["name"]
            lot["upkeep"] = round(hh[3], 2)
        elif p.get("interior") == "diner" or p["id"] in ("bodega",):
            lot["hh"] = HOUSEHOLDS["shop"][3]
            lot["household"] = p["name"]
            lot["back_door"] = True
        elif lot["grain"] == "core":
            lot["hh"] = HOUSEHOLDS["shop"][0 if p.get("enterable") else 2]
            lot["household"] = p["name"]
        else:
            lot["household"] = p["name"]
        hy = PP.HOME_YARDS.get(p["id"])
        if hy:
            lot["household"], lot["upkeep"], lot["fence"] = p["name"], hy[0], hy[1]
            lot["hh"] = (1, p["name"], [hy[1]], hy[0], hy[3], hy[4], hy[5], 0.0)
            lot["tags"] = set()
            self.add(lot, hy[2], lot["poly"])
            alley = self.alley_end(lot, fr)
            for kind, where, what in hy[6]:
                sz = SIZE.get(kind, (1.5, 1.5))
                done = None
                for tries in range(60):
                    if where == "alley" and alley and tries < 30:
                        x, z = alley[0] + rng.gauss(0, 2.5 + tries * 0.15), alley[1] + rng.gauss(0, 2.5 + tries * 0.15)
                    else:
                        bx = lot["poly"].bounds
                        x, z = rng.uniform(bx[0], bx[2]), rng.uniform(bx[1], bx[3])
                    for rot in (0, 90):
                        ww, dd = (sz if rot == 0 else (sz[1], sz[0]))
                        g = Polygon([(x - ww / 2, z - dd / 2), (x + ww / 2, z - dd / 2), (x + ww / 2, z + dd / 2), (x - ww / 2, z + dd / 2)])
                        if g.distance(fp) > 0.3:
                            done = self.add(lot, kind, g, what=what)
                        if done:
                            break
                    if done:
                        break
                if not done:
                    self.B.problems.append("%s: could not place %s" % (p["id"], kind))
            self.fill_back(lot, fr, rng, rear, rear + 3.0, u, bw, named=True)
            return
        ny = PP.NAMED_YARDS.get(p["id"])
        if p["id"] == "warehouse":
            lot["household"], lot["upkeep"], lot["fence"] = p["name"], PP.FREIGHT["upkeep"], PP.FREIGHT["fence"]
            self.fill_works(lot, rng, PP.FREIGHT)
            return
        if ny:
            # a named place keeps what its work leaves behind it, not a household's yard
            lot["hh"] = (1, p["name"], ["none", "chain_link"] if ny[0] != "lawn" else ["hedge", "iron", "none"], 0.6 if ny[0] in ("lawn", "parking_pad", "apron") else 0.3,
                         ny[1], ny[2], ny[3], 0.0)
            lot["upkeep"] = lot["hh"][3]
            lot["fence"] = rng.choice(lot["hh"][2])
            self.add(lot, ny[0], lot["poly"])
            self.fill_back(lot, fr, rng, rear, rear + 3.0, u, bw, named=True)
            return
        lot["tags"] = PP.TAGS.get(lot["hh"][1], set())
        lot["fence"] = rng.choice(lot["hh"][2])
        if lot["grain"] in ("core", "rail"):
            self.add(lot, "gravel_patch", lot["poly"])
        else:
            self.add(lot, "lawn" if lot["upkeep"] > 0.55 else "rough_grass", lot["poly"])
        # 3 m behind every named back wall stays clear, for the back door and the people who stand at it
        self.fill_back(lot, fr, rng, rear, rear + 3.0, u, bw, named=True)

    def plain_fact(self, lot, rng):
        tags = PP.TAGS.get(lot["hh"][1], set())
        key = "shop" if FAMILY[lot["grain"]] == "shop" else ("rent" if "rent" in tags else ("old" if "old" in tags else "other"))
        lot["household"] = "%s; %s" % (lot["hh"][1], fmt(PP.PLAIN[key], rng))
        lot["extra"] = None

    def touches_alley(self, lot):
        return lot["poly"].buffer(0.8).intersects(self.B.alleys_u)

    def fill_back(self, lot, fr, rng, rear, rear_in, u_b, bw, named=False):
        """The yard behind a building: by the back door, the middle, the back fence. What is there is the household's."""
        hh = lot["hh"]
        w, depth = fr[3], fr[4]
        grain = lot["grain"]
        up = lot["upkeep"]
        yard = depth - rear_in
        if yard < 2.5:
            return
        alley = self.touches_alley(lot)
        v_end = depth - 0.5
        # first, the things that make this household what it is: if they will not go in, the household is described more plainly
        must = PP.KIND_MUST.get(hh[1]) if not named else None
        ex = lot.get("extra")
        d0 = self.dropped
        for kind, is_fact in ((must, False), (ex, True)):
            if not kind or kind in ("garage", "porch") or yard < 3:
                continue
            sz = SIZE.get(kind, (1.5, 1.5))
            done = None
            if kind in ("sale_sign", "flagpole"):
                done = self.put(lot, fr, kind, rng.uniform(1, max(1.1, w - 1)), 1.0, rng, rot=0)
            for tries in range(14):
                if done:
                    break
                vv = rng.uniform(rear_in + 1.5 + sz[1] / 2, max(rear_in + 1.6 + sz[1] / 2, min(rear_in + 16, depth - 1 - sz[1] / 2)))
                done = self.put(lot, fr, kind, rng.choice([sz[0] / 2 + 0.6, w - sz[0] / 2 - 0.6]) if tries < 8 else rng.uniform(sz[0] / 2 + 0.5, max(sz[0] / 2 + 0.6, w - sz[0] / 2 - 0.5)), vv, rng,
                                rot=rng.uniform(-4, 4))
            if not done and is_fact:
                self.plain_fact(lot, rng)
        self.dropped = d0
        # the back fence first: a garage on the alley, a house on the alley, or the household's own back-fence thing
        if yard > 13 and w >= 4.2:
            r = rng.random()
            if alley and grain != "core" and yard > 24 and w >= 7.5 and r < 0.14:
                hw, hd = min(w - 1.6, rng.uniform(6.0, 7.5)), rng.uniform(6.5, 8.0)
                it = self.put(lot, fr, "alley_house", rng.uniform(hw / 2 + 0.8, w - hw / 2 - 0.8), depth - 1.2 - hd / 2, rng, rot=0, size=(hw, hd),
                              storeys=rng.choice([1, 2]), faces="alley",
                              what="a small house built on the back of the lot and facing the alley; let to a son, a widow or a lodger")
                if it:
                    lot["alley_house"] = True
                    it["household"] = self.alley_tenant(rng)
                    v_end = depth - 2.2 - hd - 1.0
            elif r < hh[7] + (0.25 if alley else 0.0) + (0.45 if lot["poly"].distance(self.B.narrow_lanes) < 0.8 else 0.0) or grain == "ridge" and r < 0.9 or lot.get("extra") == "garage":
                big = grain == "ridge" and rng.random() < 0.5
                gw = min(w - 1.0, rng.choice([3.4, 3.6, 6.2]) if not big else rng.uniform(6.5, 8.5))
                gd = rng.uniform(5.8, 7.0) if not big else rng.uniform(7, 9)
                side = rng.choice([gw / 2 + 0.5, w - gw / 2 - 0.5])
                it = self.put(lot, fr, "carriage_house" if big else "garage", side, depth - 0.8 - gd / 2, rng, rot=0, size=(gw, gd),
                              door="alley" if alley else "yard", state=rng.choice(["sound", "sound", "door gone", "roof sagging", "leaning"] if up < 0.7 else ["sound", "painted last year"]))
                if it:
                    v_end = depth - 0.8 - gd - 0.8
        for k, kind in enumerate(rng.sample(hh[6], min(len(hh[6]), 1 if w < 9 else 2))):
            if yard < 6:
                break
            sz = SIZE.get(kind, (2, 2))
            self.put(lot, fr, kind, rng.uniform(sz[0] / 2 + 0.5, max(sz[0] / 2 + 0.6, w - sz[0] / 2 - 0.5)), v_end - sz[1] / 2 - rng.uniform(0.2, 1.2), rng)
        # by the back door
        v0 = rear_in + 0.9
        for kind in rng.sample(hh[4], min(len(hh[4]), 2 if yard > 6 else 1)):
            sz = SIZE.get(kind, (1.5, 1.5))
            uu = u_b + rng.uniform(-0.45, 0.45) * bw
            if named:
                uu = u_b + rng.choice([-1, 1]) * rng.uniform(0.25, 0.48) * bw      # to one side of the back door, never in front of it
            self.put(lot, fr, kind, min(max(uu, sz[0] / 2 + 0.4), w - sz[0] / 2 - 0.4), v0 + sz[1] / 2 + rng.uniform(0, 1.0), rng)
        # the yard people use is the 12 m nearest the back door; beyond that it is lawn, a garden, or let go
        n_mid = rng.randint(1, 3) + (1 if w > 14 else 0)
        for kind in rng.sample(list(hh[5]), min(len(hh[5]), n_mid)):
            sz = SIZE.get(kind, (2, 2))
            far = kind in ("vegetable_garden", "car_on_blocks", "pickup", "boat_on_trailer", "scrap_pile", "above_ground_pool", "trampoline", "dog_run")
            vv = rng.uniform(rear_in + 3, max(rear_in + 3.2, min(rear_in + 12, v_end - 1))) if not far else rng.uniform(rear_in + 6, max(rear_in + 6.2, v_end - sz[1] / 2 - 0.5))
            uu = rng.choice([sz[0] / 2 + 0.7, w - sz[0] / 2 - 0.7]) if far or rng.random() < 0.5 else rng.uniform(sz[0] / 2 + 0.6, max(sz[0] / 2 + 0.7, w - sz[0] / 2 - 0.6))
            self.put(lot, fr, kind, uu, vv, rng, rot=rng.uniform(-6, 6))
        if ex == "garage" and not lot.get("count", {}).get("garage") and not lot.get("count", {}).get("carriage_house"):
            self.plain_fact(lot, rng)
        # the far end of a deep company lot: an orchard row or a second garden where someone still keeps it, a thicket where nobody does
        tags = lot.get("tags", set())
        far0 = rear_in + 13
        if grain not in ("core", "rail") and v_end - far0 > 8 and not named:
            r = rng.random()
            if up > 0.6 and "rent" not in tags:
                if r < 0.45:
                    side_u = rng.choice([1.8, w - 1.8])
                    v = far0 + rng.uniform(0, 2)
                    kind = rng.choice(["apple", "pear", "plum", "sour_cherry"])
                    while v < v_end - 1:
                        if rng.random() < 0.8:
                            self.lot_tree(lot, fr, side_u + rng.uniform(-0.4, 0.4), v, kind, "small", "a row of fruit trees down the back of the lot, planted in the fifties")
                        v += rng.uniform(4.0, 5.5)
                    lot["far_end"] = "a row of %s trees" % kind.replace("_", " ")
                elif r < 0.8:
                    v = far0 + 3
                    while v + 5 < v_end and v < far0 + 16:
                        self.put(lot, fr, "vegetable_garden", w / 2 + rng.uniform(-0.5, 0.5), v + 2.6, rng, rot=0, size=(min(w - 2.4, 5.5), 4.6))
                        v += 5.6
                    lot["far_end"] = "a second garden: potatoes and beans in rows"
            elif up < 0.45:
                x, z = self.at(fr, rng.uniform(1.5, max(1.6, w - 1.5)), rng.uniform(far0 + 2, max(far0 + 2.1, v_end - 2)))
                for k in range(rng.randint(4, 10)):
                    px, pz = x + rng.gauss(0, 2.4), z + rng.gauss(0, 3.2)
                    pt = Point(px, pz)
                    if lot["poly"].contains(pt) and all(g.distance(pt) > 0.6 for g in lot.get("solid", [])):
                        self.tree(px, pz, rng.choice(["sumac", "ailanthus", "box_elder", "mulberry"]), rng.choice(["scrub", "small"]), "the far end of the yard, let go to a thicket", lot["id"])
                lot["far_end"] = "a thicket where the garden was"
        # ground
        if not any(it["kind"] in GROUND_COVERS for it in lot.get("items", [])):
            if grain in ("core", "rail"):
                self.add(lot, "gravel_patch" if up < 0.5 else "parking_pad", lot["poly"])
            else:
                self.add(lot, "lawn" if up > 0.55 else "rough_grass", lot["poly"])
        # trees: money plants them in groups, neglect lets them seed along the fences
        if grain == "ridge":
            for gi in range(rng.randint(1, 2)):
                cu, cv = rng.uniform(2, w - 2), rng.uniform(rear_in + 5, max(rear_in + 5.1, v_end - 2))
                for k in range(rng.randint(1, 3)):
                    self.lot_tree(lot, fr, cu + rng.gauss(0, 3.5), cv + rng.gauss(0, 3.5),
                                  rng.choice(["maple", "oak", "beech", "spruce", "apple"]), "big", "planted when the house was built")
        elif grain != "core" and rng.random() < 0.3:
            self.lot_tree(lot, fr, rng.choice([2.0, w - 2.0]) + rng.uniform(-0.5, 0.5), rng.uniform(rear_in + 5, max(rear_in + 5.1, v_end - 2)),
                          rng.choice(["maple", "mulberry", "box_elder", "catalpa", "silver_maple"]), "big", "the one big tree left on the block")
        if grain != "core":
            self.fence_growth(lot, rng, 0 if up > 0.75 else (rng.randint(0, 1) if up > 0.45 else rng.randint(2, 4)), ["ailanthus", "sumac", "box_elder", "mulberry"])

    def fence_growth(self, lot, rng, clumps, kinds, why="self-seeded along the fence, where the mower does not reach"):
        """Wild growth comes up along lot lines, in clumps: a few stems together, then nothing for a while."""
        ring = lot["poly"].exterior
        inner = lot["poly"].buffer(-0.9)
        if inner.is_empty:
            return
        for c in range(clumps):
            d0 = rng.uniform(0, ring.length)
            kind = rng.choice(kinds)
            for k in range(rng.randint(2, 6)):
                q = ring.interpolate((d0 + rng.gauss(0, 2.2)) % ring.length)
                p = inner.exterior.interpolate(inner.exterior.project(q)) if inner.geom_type == "Polygon" else q
                x, z = p.x + rng.uniform(-0.4, 0.4), p.y + rng.uniform(-0.4, 0.4)
                pt = Point(x, z)
                if lot["poly"].contains(pt) and all(g.distance(pt) > 0.5 for g in lot.get("solid", [])):
                    self.tree(x, z, kind if rng.random() < 0.8 else rng.choice(kinds), rng.choice(["scrub", "scrub", "small"]), why, lot["id"])

    def heap(self, lot, rng, at, menu, n, spread=2.5):
        """Things dumped or kept together in one place: at an alley mouth, on an old house's footprint, by a gate."""
        for k in range(n):
            kind = rng.choice(menu)
            x, z = at[0] + rng.gauss(0, spread), at[1] + rng.gauss(0, spread)
            if kind.startswith("tree:"):
                _, tk, size = kind.split(":")
                p = Point(x, z)
                if lot["poly"].contains(p) and all(g.distance(p) > 0.5 for g in lot.get("solid", [])):
                    self.tree(x, z, tk, size, "came up in the rubble", lot["id"])
                continue
            w, d = SIZE.get(kind, (1.5, 1.5))
            a = math.radians(rng.uniform(0, 180))
            c, sn = math.cos(a), math.sin(a)
            self.add(lot, kind, Polygon([(x + du * c - dv * sn, z + du * sn + dv * c) for du, dv in ((-w / 2, -d / 2), (w / 2, -d / 2), (w / 2, d / 2), (-w / 2, d / 2))]))

    def alley_end(self, lot, fr):
        """The point of the lot nearest an alley, if it touches one."""
        if not self.touches_alley(lot):
            return None
        from shapely.ops import nearest_points
        p = nearest_points(lot["poly"].buffer(-1.5) if not lot["poly"].buffer(-1.5).is_empty else lot["poly"], self.B.alleys_u)[0]
        return (p.x, p.y)

    def alley_tenant(self, rng):
        left = self.__dict__.setdefault("tenants_left", list(PP.ALLEY_TENANTS))
        return left.pop(rng.randrange(len(left))) if left else "let by the month"

    def fill_alley_lot(self, lot, fr, rng):
        """Ground that only reaches an alley: garages, a house on the alley, a garden plot, a yard of junk."""
        w, depth = fr[3], fr[4]
        r = rng.random()
        lot["household"] = "let by the lot in front"
        c = lot["poly"].representative_point()
        if lot["kind"] == "leftover":
            if self.near_bypass((c.x, c.y), 70) or c.x < self._rail.interpolate(self._rail.project(c)).x:
                lot["kind"] = "common"
                self.fill_common(lot, rng)
                if lot.get("use") != "highway_margin":
                    lot["household"], lot["use"] = "the paper company's receivers", "mill_margin"
                    lot["was"] = "never a lot: the mill's ground between the tracks and the river"
                return
            lot["use"] = "leftover_triangle"
            lot["household"] = "the borough"
            lot["was"] = "never built on: a triangle left where two batches of streets met"
            self.add(lot, "rough_grass", lot["poly"])
            self.thicket(lot, rng, max(1, int(lot["poly"].area / 200)), ["box_elder", "sumac", "ailanthus"], "nobody mows it")
            self.fence_growth(lot, rng, max(2, int(lot["poly"].length / 40)), ["box_elder", "sumac", "ailanthus"])
            return
        if r < 0.3 and w >= 7.5 and depth >= 9.5:
            hw, hd = min(w - 1.6, rng.uniform(6.0, 8.0)), min(depth - 2.5, rng.uniform(6.5, 8.0))
            it = self.put(lot, fr, "alley_house", w / 2 + rng.uniform(-0.5, 0.5), 1.2 + hd / 2, rng, rot=0, size=(hw, hd), storeys=rng.choice([1, 2]), faces="alley",
                          what="a small house facing the alley, with its own number and no front yard")
            if it:
                lot["use"] = "alley_house"
                lot["alley_house"] = True
                lot["household"] = self.alley_tenant(rng)
                self.put(lot, fr, "bins", w / 2 + hw / 2 - 1, 0.6, rng)
                self.put(lot, fr, "washline", w / 2, 2.5 + hd + 1.5, rng)
                self.add(lot, "rough_grass", lot["poly"])
                self.fence_growth(lot, rng, 1, ["mulberry", "sumac"])
                return
        big = lot["poly"].area > 320 and depth > 18
        if r < 0.62:
            lot["use"] = "garage_row"
            u = 0.4
            while u + 3.3 < w:
                self.put(lot, fr, "garage", u + 1.65, 0.6 + 3.0, rng, rot=0, size=(3.3, min(6.0, depth - 1.0)), door="alley",
                         state=rng.choice(["sound", "door gone", "roof sagging", "sound", "padlocked"]))
                u += 3.5 if rng.random() < 0.75 else 7.2          # a gap where one fell down
            self.add(lot, "cinder_yard", lot["poly"])
            self.heap(lot, rng, self.at(fr, rng.uniform(1, max(1.1, w - 1)), min(depth - 1.5, 9)), ["tyres", "junk", "car_on_blocks"], 2, 1.5)
            self.fence_growth(lot, rng, 2, ["ailanthus", "sumac"])
        elif r < 0.82:
            lot["use"] = "garden_plot"
            lot["household"] = "an old man from the front street"
            self.add(lot, "rough_grass", lot["poly"])
            self.put(lot, fr, "shed", 1.8, max(2.0, depth - 2.2), rng)
            v = 2.0
            while v + 5.5 < depth - 1 and v < 22:              # beds in a row down the plot, as dug
                self.put(lot, fr, "vegetable_garden", w / 2 + rng.uniform(-0.6, 0.6), v + 2.8, rng, rot=0, size=(min(w - 2.2, 6.0), 5.0))
                v += 6.2
            self.put(lot, fr, "compost", w - 1.5, 1.5, rng)
        else:
            lot["use"] = "junk_yard"
            self.add(lot, "cinder_yard", lot["poly"])
            self.heap(lot, rng, self.at(fr, w / 2, 3), ["junk", "car_on_blocks", "tyres", "fridge", "burn_barrel", "scrap_pile"], 5, 3.0)
            self.fence_growth(lot, rng, 3, ["sumac", "ailanthus"])
        kinds = [it["kind"] for it in lot.get("items", [])]
        if lot["use"] == "garage_row" and kinds.count("garage") < 3:
            # an odd-shaped piece: the garages stand wherever one will fit within a car's length of the alley
            for tries in range(120):
                if kinds.count("garage") >= rng.randint(3, 5):
                    break
                bx = lot["poly"].bounds
                x, z = rng.uniform(bx[0], bx[2]), rng.uniform(bx[1], bx[3])
                ww, dd = (3.3, 6.0) if tries % 2 == 0 else (6.0, 3.3)
                g = Polygon([(x - ww / 2, z - dd / 2), (x + ww / 2, z - dd / 2), (x + ww / 2, z + dd / 2), (x - ww / 2, z + dd / 2)])
                if g.distance(self.B.alleys_u) < 7 and self.add(lot, "garage", g, door="alley", state=rng.choice(["sound", "door gone", "roof sagging", "padlocked"])):
                    kinds.append("garage")
        if lot["use"] == "garage_row" and kinds.count("garage") < 2:
            lot["use"] = "junk_yard"          # too narrow or too crooked for a garage: it became a place to leave things
        if lot["use"] == "junk_yard" and not any(k in kinds for k in ("junk", "car_on_blocks", "tyres", "fridge", "scrap_pile", "burn_barrel")):
            for tries in range(12):
                x, z = self.inside_point(lot, rng)
                self.heap(lot, rng, (x, z), ["junk", "tyres", "fridge", "scrap_pile"], 2, 1.0)
                if any(it["kind"] in ("junk", "tyres", "fridge", "scrap_pile") for it in lot.get("items", [])):
                    break
        left = self.__dict__.setdefault("back_lots_left", {k: list(v) for k, v in PP.BACK_LOTS.items()})[lot["use"]]
        if left:
            lot["household"] = left.pop(rng.randrange(len(left)))
            if "dahlias" in lot["household"]:
                for tries in range(10):
                    x, z = self.inside_point(lot, rng)
                    if self.add(lot, "flower_bed", Polygon([(x - 1.5, z - 0.6), (x + 1.5, z - 0.6), (x + 1.5, z + 0.6), (x - 1.5, z + 0.6)]), what="dahlias, lifted and the bed bare by November"):
                        break
        if big and lot["use"] == "garden_plot":
            big = False
            self.thicket(lot, rng, max(1, int(lot["poly"].area / 300)), ["plum", "sour_cherry", "apple"], "fruit trees at the end of the plot, unpruned", sizes=("small", "small"))
        if big:
            # a piece this size is used at the alley end and let go behind: cars up on blocks, then a thicket nobody has cut
            for k in range(max(1, int(lot["poly"].area / 260))):
                self.heap(lot, rng, self.inside_point(lot, rng), ["car_on_blocks", "tarp_pile", "woodpile", "trailer", "boat_on_trailer"], rng.randint(1, 2), 2.0)
            self.thicket(lot, rng, max(2, int(lot["poly"].area / 170)), ["sumac", "ailanthus", "mulberry", "box_elder"], "the back of the ground, let go")

    def fill_vacant(self, lot, fr, rng):
        """An empty lot is read from what took the building. Evidence sits where the house was (the front); dumping where a
        car can back in (the alley); growth along the old lot lines; the middle is open."""
        w, depth = fr[3], fr[4]
        use = lot["use"]
        mid = w / 2
        alley = self.alley_end(lot, fr)
        house_at = self.at(fr, mid, min(depth * 0.4, 9.0))
        wild = ["ailanthus", "sumac", "box_elder"]
        age = 2008 - lot.get("lost_year", 2000)
        # the evidence the lot is described by, on the ground
        for e in PP.EVIDENCE.get(lot.get("evidence"), []):
            if isinstance(e, str):
                _, tk, size = e.split(":")
                for tries in range(8):
                    if self.lot_tree(lot, fr, rng.uniform(1, max(1.1, w - 1)), rng.uniform(1.5, max(1.6, min(depth - 1, 14))), tk, size, "evidence: " + lot["evidence"]):
                        break
                continue
            kind, ew, ed, where = e
            ew, ed = min(ew, max(1.0, w - 1.2)) if where != "side" else ew, min(ed, max(1.0, depth - 4))
            for tries in range(14):
                jit = rng.uniform(-1, 1) * min(3.0, w / 4) * (1 + tries * 0.15)
                if where == "kerb":
                    uu, vv = mid + jit * 1.5, 0.3 + ed / 2
                elif where == "front":
                    uu, vv = mid + jit, 1.2 + ed / 2 + rng.uniform(0, 1.5)
                elif where == "house":
                    uu, vv = mid + jit * 0.6, min(depth * 0.4, 4.5 + ed / 2 + rng.uniform(0, 2)) + tries * 0.4
                elif where == "side":
                    uu, vv = (0.5 if tries % 2 == 0 else w - 0.5), 2.0 + ed / 2 + tries * 0.3
                else:
                    uu, vv = mid + jit, min(depth - 1.5 - ed / 2, depth * 0.6 + rng.uniform(0, 3))
                uu = min(max(uu, ew / 2 + 0.3), max(ew / 2 + 0.31, w - ew / 2 - 0.3))
                if self.put(lot, fr, kind, uu, vv, rng, rot=0, size=(ew, ed), evidence=True):
                    break
        if lot["grain"] == "rail":
            # a works that was scrapped leaves its floor; birch takes the cinders within two years and is a thicket in eight
            sw, sd = min(w - 5, rng.uniform(10, 18)), min(depth * 0.45, rng.uniform(14, 24))
            if sw > 5 and sd > 6:
                self.put(lot, fr, "floor_slab", rng.uniform(sw / 2 + 2, max(sw / 2 + 2.1, w - sw / 2 - 2)), 3 + sd / 2, rng, rot=0, size=(sw, sd), state=lot.get("evidence"))
            self.thicket(lot, rng, max(2, int(lot["poly"].area / 140)), ["birch", "birch", "ailanthus", "sumac", "poplar"], "birch through the cinders since the works was scrapped")
            if use == "parked_trailers":
                for uu in ([7.0] if w < 26 else [7.0, w - 7.0]):
                    v = 2.0
                    while v + 2.6 < depth - 1:
                        if rng.random() < 0.6:
                            self.put(lot, fr, "trailer", uu, v + 1.3, rng, rot=90 + rng.uniform(-3, 3))
                        v += 3.4
        if use in ("gap_parking", "gap_gravel"):
            self.add(lot, "gravel_patch", lot["poly"], surface="broken asphalt and gravel" if use == "gap_parking" else "gravel over the old cellar fill, weeds at the edges")
            u = 1.6
            while u < w - 1.2:                       # nose in to the neighbour's wall, as people park
                if rng.random() < (0.6 if use == "gap_parking" else 0.3):
                    self.put(lot, fr, "parked_car", u, 3.5 + rng.uniform(0, 1.0), rng, rot=rng.uniform(-5, 5))
                u += rng.uniform(2.7, 3.2)
            if alley:
                self.heap(lot, rng, alley, ["dumpster", "pallets", "junk"], 2, 1.5)
            self.fence_growth(lot, rng, 1, ["ailanthus"], "came up along the party wall")
        elif use == "gap_fenced":
            self.put(lot, fr, "hoarding", mid, 0.4, rng, rot=0, size=(max(1.0, w - 0.6), 0.3), what="plywood hoarding, posters ten deep")
            self.add(lot, "weeds", lot["poly"])
            self.heap(lot, rng, house_at, ["rubble", "charred_timbers", "rubble", "tree:ailanthus:small"], 5, 3.0)
        elif use in ("foundation_lot", "steps_to_nothing"):
            self.add(lot, "rough_grass", lot["poly"])
            on = [it["kind"] for it in lot.get("items", [])]
            if use == "steps_to_nothing" and "front_steps" not in on:
                if not self.put(lot, fr, "front_steps", mid + rng.uniform(-1.5, 1.5), 1.3, rng, rot=0, size=(1.6, 1.4)):
                    lot["use"] = "grass_lot"
            if use == "foundation_lot" and not any(k in on for k in ("foundation", "house_outline", "floor_slab", "cellar_hole")):
                if not self.put(lot, fr, "foundation", mid, min(depth * 0.4, 9.0), rng, rot=0, size=(min(7.0, w - 2.0), 9.0)):
                    lot["use"] = "weeds_lot"
            if use == "foundation_lot":
                self.heap(lot, rng, self.at(fr, mid, min(depth - 3, 15)), ["charred_timbers", "tree:sumac:scrub", "burn_barrel"] if lot.get("fire") else ["rubble", "tree:ailanthus:small"], 2, 1.5)
            else:
                self.heap(lot, rng, house_at, ["tree:ailanthus:small", "tree:box_elder:small", "tree:sumac:scrub"], rng.randint(2, 4), 2.5)
            if alley and rng.random() < 0.6:
                self.heap(lot, rng, alley, ["mattress", "tyres", "junk", "fridge"], rng.randint(1, 3), 1.8)
            self.fence_growth(lot, rng, rng.randint(1, 3), wild, "came up on the old lot line")
        elif use == "silt_lot":
            self.add(lot, "rough_grass", lot["poly"])
            for k in range(rng.randint(2, 4)):
                self.lot_tree(lot, fr, rng.uniform(1, w - 1), rng.uniform(depth * 0.3, depth - 2), "willow", "big", "a willow that came after the 1972 flood")
            self.fence_growth(lot, rng, rng.randint(2, 3), ["willow", "box_elder"], "willows that came after the flood")
        elif use == "never_built":
            self.add(lot, "goldenrod", lot["poly"])
            self.put(lot, fr, "survey_stake", 0.6, 0.6, rng)
            lot["open_space"] = "the Kraus lots: staked in 1926, never sold, and cut for hay by Kraus's tenant ever since"
            ang = rng.uniform(-8, 8)
            v = rng.uniform(6, 10)
            while v < depth - 3:                   # the year's last round bales, left where the baler dropped them
                if rng.random() < 0.7:
                    self.put(lot, fr, "hay_bale", rng.uniform(1.5, max(1.6, w - 1.5)), v, rng, rot=ang, size=(1.6, 1.6))
                v += rng.uniform(6, 10)
            if rng.random() < 0.3:
                self.put(lot, fr, "fire_ring", rng.uniform(2, max(2.1, w - 2)), rng.uniform(depth * 0.5, depth - 3), rng, size=(1.6, 1.6), what="a ring of kerb stones, beer cans, a car seat: where the kids go")
            if rng.random() < 0.2:
                self.put(lot, fr, "sale_sign", mid, 1.5, rng, what="LOTS FOR SALE, KRAUS, a phone number with five digits")
            # the Kraus farm's field hedge still crosses these lots on its own line, older than the stakes
            self.fence_growth(lot, rng, rng.randint(1, 2), ["hawthorn", "wild_cherry", "sumac"], "from the old field hedge")
        elif use == "rubble_lot":
            self.add(lot, "weeds", lot["poly"])
            self.heap(lot, rng, house_at, ["rubble", "rubble", "rubble", "tree:ailanthus:small", "junk"], 6, 3.5)
            self.fence_growth(lot, rng, 1, wild)
        elif use == "side_garden":
            self.add(lot, "lawn", lot["poly"])
            # what the neighbour did with a second lot is the neighbour's own idea
            plan = rng.choice([["vegetable_garden", "vegetable_garden", "cold_frame", "compost"], ["parked_car", "boat_on_trailer", "garage"], ["above_ground_pool", "picnic_table", "grill"],
                               ["swing_set", "trampoline", "kids_toys"], ["grape_arbor", "garden_bench", "rose_bed", "birdbath"], ["woodpile", "woodpile", "chopping_block", "shed"],
                               ["dog_run", "kennel", "shed"], ["camper", "parked_car", "shed"]])
            v = rng.uniform(4, 7)
            for kind in plan:
                sz = SIZE.get(kind, (3.4, 6.0) if kind == "garage" else (2, 2))
                self.put(lot, fr, kind, rng.uniform(sz[0] / 2 + 0.6, max(sz[0] / 2 + 0.7, w - sz[0] / 2 - 0.6)), v + sz[1] / 2, rng, rot=rng.uniform(-5, 5))
                v += sz[1] + rng.uniform(1.5, 4)
            if rng.random() < 0.6:
                self.lot_tree(lot, fr, rng.choice([2.0, w - 2.0]), min(depth - 3, rng.uniform(12, 24)), rng.choice(["apple", "pear", "maple"]), "big", "planted by the neighbour when he took the lot")
        elif use in ("weeds_lot", "overgrown_lot"):
            self.add(lot, "weeds", lot["poly"])
            self.heap(lot, rng, house_at, ["rubble", "scrub", "tyres"] if use == "weeds_lot" else ["scrub", "tree:maple:big", "tree:spruce:big"], 4, 4.0)
            self.fence_growth(lot, rng, rng.randint(2, 4), ["birch", "ailanthus"] if use == "weeds_lot" else ["sumac", "maple"])
        elif use == "parked_trailers":
            self.add(lot, "gravel_patch", lot["poly"])
            v = 2.0
            while v + 2.6 < depth - 1 and v < 40:
                if rng.random() < 0.7:
                    self.put(lot, fr, "trailer", 7.0, v + 1.3, rng, rot=90 + rng.uniform(-3, 3))
                v += 3.4
            self.fence_growth(lot, rng, 2, ["ailanthus", "birch"])
        else:   # grass_lot
            self.add(lot, "rough_grass", lot["poly"])
            if alley and rng.random() < 0.5:
                self.heap(lot, rng, alley, ["mattress", "tyres", "junk"], rng.randint(1, 2), 1.5)
            self.fence_growth(lot, rng, rng.randint(0, 2), wild, "came up on the old lot line")
        if lot["grain"] not in ("core", "rail") and use not in ("never_built", "side_garden", "silt_lot"):
            # what grows back is a matter of years: nothing much in three, clumps in seven, a thicket in fifteen
            n = int(lot["poly"].area / 210.0 * min(1.5, age / 8.0) + rng.random())
            if use == "grass_lot":
                n = n // 2                         # the county mows these, when it remembers
            if n:
                self.thicket(lot, rng, n, wild + ["sumac", "black_locust"], "%d years' growth since the house went" % age, sizes=("scrub", "small") if age < 9 else ("small", "small", "big"))

    # ------------------------------------------------------------ trees outside the lots
    def scatter(self, poly, per_m2, min_d, rng):
        from shapely import contains_xy
        minx, minz, maxx, maxz = poly.bounds
        minx, maxx, minz, maxz = max(minx, -720), min(maxx, 460), max(minz, -600), min(maxz, 440)
        if maxx <= minx or maxz <= minz:
            return []
        n = int((maxx - minx) * (maxz - minz) * per_m2 * 1.6)
        r = np.random.RandomState(rng.randint(0, 2 ** 31 - 1))
        X, Z = r.uniform(minx, maxx, n), r.uniform(minz, maxz, n)
        ok = contains_xy(poly, X, Z)
        # thick here, thin there: a wood is not a lattice. Spacing changes over the ground, and trees stand in twos and threes.
        ph = r.uniform(0, 6.28, 6)
        grid, out = {}, []
        for x, z in zip(X[ok], Z[ok]):
            f = 0.5 + 0.25 * math.sin(x / 31.0 + ph[0]) + 0.25 * math.sin(z / 23.0 + ph[1]) + 0.2 * math.sin((x + z) / 57.0 + ph[2])
            if r.uniform() > 0.35 + 0.65 * max(0.0, min(1.0, f)):
                continue
            d = min_d * (0.35 if r.uniform() < 0.22 else r.uniform(0.75, 1.5))
            k = (int(x // min_d), int(z // min_d))
            near = False
            for di in (-1, 0, 1):
                for dj in (-1, 0, 1):
                    for (px, pz) in grid.get((k[0] + di, k[1] + dj), ()):
                        if (px - x) ** 2 + (pz - z) ** 2 < d * d:
                            near = True
            if near:
                continue
            grid.setdefault(k, []).append((float(x), float(z)))
            out.append((float(x), float(z)))
        return out

    def plant(self):
        T, B = self.T, self.B
        rng = PB._rng("trees")
        polys = B.street_polys
        # street trees: planted where there was money, 9 to 17 m apart; some are stumps, and one run on each street is gone
        for sid, kind in STREET_TREES.items():
            s = B.streets[sid]
            L = T["line_of"](s)
            others = unary_union([p for k, p in polys.items() if k != sid] + [B.alleys_u])
            off = s["road_width"] / 2 + 0.9
            for side in (1, -1):
                gone0 = rng.uniform(0.15, 0.8) * L.length
                gone1 = gone0 + rng.uniform(35, 70)
                d = rng.uniform(3, 9)
                while d < L.length - 3:
                    q, q2 = L.interpolate(d), L.interpolate(min(d + 0.5, L.length))
                    tx, tz = q2.x - q.x, q2.y - q.y
                    nn = math.hypot(tx, tz) or 1
                    x, z = q.x - tz / nn * off * side, q.y + tx / nn * off * side
                    pt = Point(x, z)
                    r = rng.random()
                    if gone0 < d < gone1 or others.contains(pt) or B.named_u.contains(pt):
                        pass
                    elif r < 0.12:
                        self.tree(x, z, "stump", "stump", "a street tree cut down and never replaced")
                    elif r < 0.9:
                        self.tree(x + rng.uniform(-0.2, 0.2), z + rng.uniform(-0.2, 0.2), kind, rng.choice(["big", "big", "big", "small"]),
                                  "planted on the street when the houses were new")
                    d += rng.uniform(9, 17)
        ct = T["line_of"](B.streets["court"])
        for side in (1, -1):
            for k, zz in enumerate((24, 52, 110, 140)):
                q = ct.interpolate(ct.project(Point(2, zz + (3 if side > 0 else -4))))
                off = B.streets["court"]["road_width"] / 2 + 0.9
                self.tree(q.x + side * off, q.y, "honey_locust" if (k + side) % 3 else "dead_pear", "thin", "planted in pavement pits in the 1978 downtown scheme")
        # the river bank
        bank = LineString([(x + w / 2 + 3.5, z) for x, z, w in T["RIVER"]["points"]])
        d = 0
        while d < bank.length:
            q = bank.interpolate(d)
            if -590 < q.y < 430:
                self.tree(q.x + rng.uniform(-2, 3), q.y, rng.choice(["sycamore", "willow", "sycamore", "box_elder"]), rng.choice(["big", "big", "small"]), "on the river bank")
            d += rng.choice([5, 8, 12, 22, 30]) * rng.uniform(0.7, 1.3)
        # along the railway fence: clumps, not a line
        R = LineString(T["RAILWAY"]["points"])
        for side in (1, -1):
            d = rng.uniform(0, 30)
            while d < R.length:
                q, q2 = R.interpolate(d), R.interpolate(min(d + 1, R.length))
                tx, tz = q2.x - q.x, q2.y - q.y
                nn = math.hypot(tx, tz) or 1
                for k in range(rng.randint(2, 6)):
                    off = 8 + rng.uniform(0, 5)
                    dd = rng.uniform(-6, 6)
                    x, z = q.x + tx / nn * dd - tz / nn * off * side, q.y + tz / nn * dd + tx / nn * off * side
                    if -590 < z < 430 and not B.streets_u.contains(Point(x, z)):
                        self.tree(x, z, rng.choice(["birch", "sumac", "ailanthus", "birch"]), rng.choice(["small", "scrub"]), "self-seeded along the railway fence")
                d += rng.uniform(18, 60)
        # the creek: alder and willow where the ditch is wet
        cr = LineString(T["CREEK"]["points"])
        d = 0
        while d < cr.length:
            q = cr.interpolate(d)
            for k in range(rng.randint(1, 4)):
                self.tree(q.x + rng.uniform(-7, 7), q.y + rng.uniform(-6, 6), rng.choice(["alder", "willow", "alder"]), rng.choice(["small", "big", "small"]), "along Tanner Run")
            d += rng.uniform(10, 34)
        # the old branch line: brambles and birch on the slopes
        br = LineString(T["BRANCH"]["points"])
        d = 0
        while d < br.length:
            q = br.interpolate(d)
            self.tree(q.x + rng.uniform(-6, 6), q.y + rng.choice([-1, 1]) * rng.uniform(4, 7), rng.choice(["birch", "bramble", "bramble", "sumac"]), "scrub", "on the slope of the old branch line")
            d += rng.uniform(4, 16)
        # loose groups in the named open ground
        feats = {}
        for a in T["AREAS"]:
            fs = [Polygon(f["outline"]) for f in a.get("features", []) if f.get("outline")]
            feats[a["id"]] = unary_union(fs).buffer(1.5) if fs else None
        groups = [("park", 8, ["maple", "oak", "maple", "linden_tree"], "big", "planted in groups when the park was laid out"),
                  ("cemetery", 6, ["yew", "cedar", "oak"], "big", "among the graves"), ("ash_tip", 9, ["birch"], "small", "birch on the ash tip"),
                  ("overlook", 3, ["sumac"], "scrub", "on the slope below the cellar hole"), ("tannery_ruin", 3, ["box_elder", "ailanthus"], "small", "growing out of the vat pits"),
                  ("settling_ponds", 3, ["willow"], "small", "on the pond banks"), ("coal_lumber", 7, ["ailanthus", "birch", "bramble"], "small", "came up through the cinders"),
                  ("wood_yard", 6, ["birch", "fireweed_clump"], "scrub", "through the cracks in the concrete"), ("papermill", 9, ["ailanthus", "birch"], "small", "saplings through the mill's asphalt"),
                  ("flood_plain", 16, ["box_elder", "willow", "sycamore"], "big", "on the flood plain"), ("south_meadow", 12, ["willow", "hawthorn", "box_elder"], "small", "in the bottoms"),
                  ("salvage", 2, ["ailanthus"], "small", "between the wrecks"), ("under_bypass", 1, ["sumac"], "scrub", "at the edge of the deck's shadow"),
                  ("schoolyard", 1, ["maple"], "big", "the one tree in the school yard, by the fence")]
        for aid, n, kinds, size, why in groups:
            poly = B.areas[aid]
            minx, minz, maxx, maxz = poly.bounds
            minx, maxx, minz, maxz = max(minx, -700), min(maxx, 450), max(minz, -590), min(maxz, 430)
            for gi in range(n):
                cx, cz = rng.uniform(minx, maxx), rng.uniform(minz, maxz)
                for k in range(rng.randint(1, 6)):
                    x, z = cx + rng.gauss(0, 5), cz + rng.gauss(0, 5)
                    p = Point(x, z)
                    if poly.contains(p) and not (feats[aid] is not None and feats[aid].contains(p)) and not B.streets_u.contains(p):
                        self.tree(x, z, rng.choice(kinds), size, why)
        # the woods: thick, uneven, a few evergreens
        for aid, mix in (("north_woods", ["oak", "maple", "beech", "oak", "hemlock"]), ("far_bank", ["oak", "maple", "hemlock", "birch", "oak"]),
                         ("river_woods", ["sycamore", "ash", "box_elder", "maple"]), ("spoil_woods", ["birch", "poplar", "birch", "aspen"]), ("south_hill", ["oak", "hickory", "oak", "maple", "hemlock"])):
            poly = B.areas[aid].difference(B.streets_u.buffer(2)).difference(B.areas["water_tower"].buffer(6))
            for x, z in self.scatter(poly, 1 / 62.0, 5.0, rng):
                self.tree(x, z, rng.choice(mix), "wood", "the woods")
        # hedgerows on the Kraus fields: the old field lines, gappy
        for line in ([(262, 0), (290, -150), (300, -300), (296, -396)], [(292, -150), (460, -120)], [(300, -300), (460, -280)], [(280, 20), (330, 150)]):
            L = LineString(line)
            d = rng.uniform(0, 10)
            while d < L.length:
                q = L.interpolate(d)
                if rng.random() < 0.8:
                    self.tree(q.x + rng.uniform(-1.6, 1.6), q.y + rng.uniform(-1.6, 1.6), rng.choice(["hawthorn", "ash", "hawthorn", "wild_cherry"]),
                              rng.choice(["hedge", "hedge", "big"]), "hedgerow on an old field line")
                d += rng.choice([3, 4, 6, 9, 20]) * rng.uniform(0.8, 1.2)

    # ------------------------------------------------------------ ground
    def surface(self):
        T = self.T
        for s in T["STREETS"]:
            surf = s.get("surface")
            if not surf:
                if s["district"] == "flats" or s["id"] in ("tanner", "ash", "furnace", "tanner_east", "ash_east", "furnace_east", "pell", "lowell"):
                    surf = "patched_asphalt"
                elif s["id"] == "corbin_road":
                    surf = "asphalt_gravel_shoulders"
                elif s["id"] == "depot":
                    surf = "crumbling_asphalt"
                else:
                    surf = "asphalt"
            self.ground.append({"kind": "road", "surface": surf, "street": s["id"], "why": "by district"})
        self.ground.append({"kind": "road", "surface": "brick_showing", "street": "court", "range": [0, 170],
                            "why": "Court Street was bricked in 1909; the asphalt over it has worn through between Mill Street and the park."})
        for a in self.B.alleys:
            self.ground.append({"kind": "alley", "surface": a.get("surface", "gravel"), "alley": a["id"]})
        surf = {"rail_yard": "ballast", "mainline": "ballast", "wood_yard": "cracked_concrete_and_bark", "coal_lumber": "cinder_and_nettles",
                "under_bypass": "dry_dirt", "south_meadow": "rough_meadow", "east_fields": "stubble", "flood_plain": "rough_meadow",
                "ball_field": "worn_grass", "ash_tip": "ash_and_birch", "salvage": "oil_stained_dirt", "schoolyard": "blacktop",
                "back_lot": "gravel", "riverbank": "mud_and_stones", "papermill": "cracked_concrete", "overlook": "mown_grass_and_cellar_stone",
                "tannery_ruin": "brick_rubble_and_leaves", "branch_bank": "grass_and_cinder_ballast", "settling_ponds": "cracked_mud",
                "south_hill": "leaf_litter", "north_woods": "leaf_litter", "far_bank": "leaf_litter", "river_woods": "leaf_litter", "spoil_woods": "clay_and_birch_litter", "allotments": "dug_earth_and_bindweed",
                "park": "worn_grass_and_asphalt_paths", "cemetery": "mown_grass"}
        for a in T["AREAS"]:
            if surf.get(a["id"]):
                self.ground.append({"kind": "area", "surface": surf[a["id"]], "area": a["id"]})

    # ------------------------------------------------------------ back ways
    def walk(self):
        T, B = self.T, self.B
        ap = lambda sid, at: [round(c, 2) for c in T["axis_point"](B.streets[sid], at)[0]]
        L = []
        for a in B.alleys:
            L.append({"id": a["id"], "kind": "alley", "points": a["points"], "who_sees_you": a.get("who_sees_you", "back windows and yards"), "layer": a.get("layer")})
        ridge_at_0 = ap("ridge", 0)
        L += [
            {"id": "sl_passage", "kind": "path", "points": [ap("court", -24), [20, -24], [53, -24]], "who_sees_you": "the Savings and Loan's one camera, which has not worked since 2004",
             "why": "A paved passage behind the Savings and Loan from Court Street to the library's staff door and the top of Library Lane."},
            {"id": "flats_cut", "kind": "path", "points": [[-48, -120], [-50, -150], [-47, -178]], "who_sees_you": "the yards on either side",
             "why": "Between two doubles from Tanner Street down to Coke Alley; then by the alley to Sunny's or the school."},
            {"id": "park_paths", "kind": "path", "points": [[2, 176.5], [2, 225], [0, 266], [0, 271]], "who_sees_you": "anyone in the park",
             "why": "Court Street's line carried through the park to the north gate"},
            {"id": "park_cross", "kind": "path", "points": [[-104, 225], [-70, 225], [2, 225], [70, 225], ap("alder", 225)], "who_sees_you": "anyone in the park"},
            {"id": "church_steps", "kind": "steps", "points": [[0, 271], ridge_at_0], "who_sees_you": "the rectory windows",
             "why": "The bank between the park and Ridge Avenue is too steep for a path: forty concrete steps with a pipe rail."},
            {"id": "footbridge", "kind": "bridge", "points": [ap("depot", -113), [-240, -114], [-252, -117], [-290, -112], [-318, -108]], "who_sees_you": "the whole rail side: you are up in the air",
             "why": "Tanner Street's footbridge over the mainline to the old mill siding, by the hole in the mill fence."},
            {"id": "siding_path", "kind": "path", "points": [[-318, -108], [-306, -80], [-298, -20], [-300, -6], [-326, -9.5]], "who_sees_you": "nobody: inside the mill fence",
             "why": "Through the hole in the fence and up the old siding to the gate square: Nadia's run, and the kids' way in."},
            {"id": "ash_gap", "kind": "path", "points": [ap("depot", -238), [-296, -232], [-322, -240], [-340, -250]], "who_sees_you": "a train crew, four times a day",
             "why": "A gap in the railway fence at the end of Ash Street and a worn path over the tracks to the ball field."},
            {"id": "river_path", "kind": "path", "points": [[-318, -108], [-336, -150], [-360, -172], [-400, -226], [-430, -300], [-470, -370]], "who_sees_you": "nobody",
             "why": "Fishermen's path from the footbridge past the tailrace and the settling ponds and down the flood plain."},
            {"id": "voss_cut", "kind": "path", "points": [[-104, 88], [-111.5, 88], [-136, 90], [-160, 80], [-186, 86], ap("depot", 86)], "who_sees_you": "nobody: the lumber shed hides it from Garrow Street",
             "why": "The yard men's short cut from Spring Street through the hole in Voss's fence and across the dead coal yard to Depot Road."},
            {"id": "bottoms_path", "kind": "path", "points": [ap("court", -330), [2, -340], [-16, -352], [-18, -378], [-6, -402], [10, -438]], "who_sees_you": "nobody below the waterworks",
             "why": "Worn down past the waterworks to Tanner Run and up onto the old branch line."},
            {"id": "garrow_foot", "kind": "path", "points": [ap("garrow", -330), [-104, -346], [-112, -372], [-116, -404], [-118, -438]], "who_sees_you": "nobody",
             "why": "From the foot of Garrow Street through the tannery ruin, over the run on a plank, up the bank."},
            {"id": "branch_walk", "kind": "path", "points": [[-230, -418], [-120, -438], [20, -440], [150, -434], [290, -412]], "who_sees_you": "you can be seen from every back window on Furnace Street, and see into all of them",
             "why": "The top of the old branch embankment: dog walkers, kids, anyone who wants the long way round."},
            {"id": "salt_path", "kind": "path", "points": [ap("pell", -330), [104, -360], [92, -384], [110, -410], [150, -434]], "who_sees_you": "the county crew, in working hours",
             "why": "Past the salt shed to the embankment."},
            {"id": "woods_path", "kind": "path", "points": [ap("ridge", 104), [100, 312], [106, 326], [140, 318], [176, 296], ap("ridge", 200)], "who_sees_you": "nobody",
             "why": "Up Tower Lane's line to the water tower and back down through the ridge woods to the overlook: the Ridge's hidden walk."},
            {"id": "overlook_path", "kind": "path", "points": [ap("ridge", 200), [204, 262], [206, 256], [198, 238], [186, 238]], "who_sees_you": "nobody behind you; the whole town in front",
             "why": "From Ridge Avenue across the Voss lot to the bench, and down the old garden steps to Laurel Lane."},
            {"id": "under_bypass_path", "kind": "path", "points": [ap("depot", 190), [-200, 190], [-176, 194], [-150, 232], [-104, 250]], "who_sees_you": "nobody: under the deck",
             "why": "From Depot Road under the bypass and up the bank to the top of Garrow Street."},
        ]
        # short cuts worn across empty lots in the south-east: from the street to the alley behind
        cuts = []
        for lot in B.lots:
            if lot.get("vacant") and lot["grain"] in ("flats_east", "flats") and lot.get("street") and lot["width"] >= 7 and lot["depth"] > 20 and self.touches_alley(lot):
                c = lot["poly"].centroid
                # people wear one path across a run of empty lots, not one across each
                if PB._rng("cut", lot["id"]).random() < 0.45 and all(math.hypot(c.x - x, c.y - z) > 55 for x, z in cuts):
                    cuts.append((c.x, c.y))
                    fr = lot["fr"]
                    s = B.streets[lot["street"]]
                    a = self.at(fr, fr[3] * 0.5, -(s["road_width"] / 2 + s["sidewalk_width"]))
                    m = self.at(fr, fr[3] * 0.35, fr[4] * 0.5)
                    b = self.at(fr, fr[3] * 0.4, fr[4] + 2.2)
                    L.append({"id": "cut_" + lot["id"], "kind": "mud_path", "points": [[round(v, 1) for v in q] for q in (a, m, b)], "who_sees_you": "the houses either side, if anyone is in them",
                              "why": "A short cut worn across an empty lot"})
        PB._LINKS[:] = L
        self.links = L

    # ------------------------------------------------------------ views
    def sight_lines(self):
        T, B = self.T, self.B
        H = T["height"]
        by = {a["id"]: a for a in T["AREAS"]}
        stack = by["papermill"]["stack"]
        church = B.geo["church"]["center"]
        tower = B.areas["water_tower"].centroid
        checks = [
            ("mill stack", stack, "Mill Street, looking west from the Lamplight", [-42, 0], [-1, 0]),
            ("mill stack", stack, "Mill Street, looking west from the library bench", [57, 0], [-1, 0]),
            ("St. Brigid's steeple", church, "Garrow Street, looking north from the school", [-104, -230], [0, 1]),
            ("St. Brigid's steeple", church, "Garrow Street, looking north from Tyler's door", [-104, 0], [0, 1]),
            ("water tower", [tower.x, tower.y], "Pell Street, looking north from Ash Street", [104, -230], [0, 1]),
            ("water tower", [tower.x, tower.y], "Alder Road, looking north from Mill Street", [104, 0], [0, 1]),
            ("war memorial and park gate", [2, 184], "Court Street, looking north from Tanner Street", [2, -120], [0, 1]),
            ("tannery chimney", by["tannery_ruin"]["landmark"], "Garrow Street, looking south from Sunny's corner", [-104, -120], [0, -1]),
            ("waterworks window", by["waterworks"]["landmark"], "Court Street, looking south from Tanner Street", [2, -120], [0, -1]),
            ("salt dome", by["salt_shed"]["landmark"], "Pell Street, looking south from Ash Street", [104, -230], [0, -1]),
            ("Kraus's hay barn", by["east_fields"]["landmark"], "Mill Street, looking east from the bus shelter", [10, 0], [1, 0]),
        ]
        blds = []
        for l in B.lots:
            b = l.get("building")
            if b:
                c = b["footprint"].centroid
                blds.append((b["footprint"], H(c.x, c.y) + b.get("storeys", 2) * 3.2 + 2.0))
        btree = STRtree([g for g, _ in blds])

        def roofs_clear(a, tg, eye, top):
            line = LineString([a, tg])
            dist = line.length
            worst = 1e9
            for i in btree.query(line):
                g, top_b = blds[i]
                if not g.intersects(line):
                    continue
                c = g.intersection(line).centroid
                f = math.hypot(c.x - a[0], c.y - a[1]) / dist
                if f < 0.97:
                    worst = min(worst, eye + (top - eye) * f - top_b)
            return worst

        self.roofs_clear = roofs_clear
        out = []
        for name, target, label, frm, look in checks:
            dx, dz = target[0] - frm[0], target[1] - frm[1]
            dist = math.hypot(dx, dz)
            ang = math.degrees(math.atan2(dx * look[1] - dz * look[0], dx * look[0] + dz * look[1]))
            eye = H(frm[0], frm[1]) + 1.6
            top = H(target[0], target[1]) + HEIGHTS[name]
            clear = 1e9
            for k in range(1, int(dist // 5)):
                f = k * 5 / dist
                clear = min(clear, eye + (top - eye) * f - H(frm[0] + dx * f, frm[1] + dz * f))
            roofs = roofs_clear(frm, target, eye, top)
            out.append({"landmark": name, "from": label, "at": frm, "target": [round(target[0], 1), round(target[1], 1)], "metres": round(dist),
                        "off_axis_deg": round(ang, 1), "eye_height_m": round(eye, 1), "top_height_m": round(top, 1), "clears_ground_by_m": round(clear, 1),
                        "clears_roofs_by_m": None if roofs > 1e8 else round(roofs, 1), "closes_view": abs(ang) <= 4.0 and clear > 0 and roofs > 0})
        self.views = out
        # the two high places: what each sees, over the ground and over the roofs
        def lookout(name, eye_at, targets):
            eye = H(*eye_at) + 1.6
            seen = []
            for what, tg, th in targets:
                top = H(tg[0], tg[1]) + th
                dx, dz = tg[0] - eye_at[0], tg[1] - eye_at[1]
                dist = math.hypot(dx, dz)
                ok = all(eye + (top - eye) * (k * 4 / dist) >= H(eye_at[0] + dx * k * 4 / dist, eye_at[1] + dz * k * 4 / dist) for k in range(1, int(dist // 4)))
                ok = ok and roofs_clear(eye_at, tg, eye, top) > 0
                seen.append({"what": what, "metres": round(dist), "visible": bool(ok)})
            return {"name": name, "at": eye_at, "eye_height_m": round(eye, 1), "sees": seen}

        chim = by["tannery_ruin"]["landmark"]
        self.overlook = lookout("the overlook bench, on the burned Voss lot", [206, 256], [
            ("the mill stack", stack, 45), ("the rail yard floodlights", [-250, 120], 22), ("the roofs of Mill Street at Pell", [96, 8], 10),
            ("St. Brigid's steeple", church, 30), ("the school roof", [-52, -248], 11), ("the library roof", [44, -10], 10),
            ("the tannery chimney", chim, 14), ("the bypass bridge", [-300, 172], 12), ("Tanner Hill", [0, -520], 0)])
        self.steps_view = lookout("the top of the church steps, above the park", [1, 275], [
            ("the war memorial at the park gate", [2, 184], 5), ("the bus shelter on Mill Street", [10, 3], 3), ("the Lamplight's corner", [-22, 4], 8),
            ("the waterworks window at the foot of Court Street", by["waterworks"]["landmark"], 9), ("the mill stack", stack, 45), ("Tanner Hill", [0, -520], 0)])

    # ------------------------------------------------------------ checks
    def bare_grid(self):
        """Honest test: fences and ground covers do not fill a yard. Only buildings, things and trees do."""
        from shapely import contains_xy
        B = self.B
        res = 0.5
        minx, minz, maxx, maxz = B.town.bounds
        W, Hh = int((maxx - minx) / res) + 1, int((maxz - minz) / res) + 1
        free = np.zeros((Hh, W), bool)

        def window(g):
            gb = g.bounds
            i0, i1 = max(0, int((gb[1] - minz) / res) - 1), min(Hh, int((gb[3] - minz) / res) + 2)
            j0, j1 = max(0, int((gb[0] - minx) / res) - 1), min(W, int((gb[2] - minx) / res) + 2)
            if i1 <= i0 or j1 <= j0:
                return None
            X, Z = np.meshgrid(minx + (np.arange(j0, j1) + 0.5) * res, minz + (np.arange(i0, i1) + 0.5) * res)
            return (slice(i0, i1), slice(j0, j1)), contains_xy(g, X, Z)

        self.window = window
        for l in B.lots:
            w = window(l["poly"])
            if w:
                free[w[0]] |= w[1]
        solid = [l["building"]["footprint"] for l in B.lots if l.get("building")]
        solid += [it["geom"] for it in self.items if it["kind"] not in GROUND_COVERS]
        for g in solid:
            w = window(g.buffer(0.3))
            if w:
                free[w[0]] &= ~w[1]
        self.grid = (free, minx, minz, res)
        for t in self.trees:
            self.block_tree(t)

    def block_tree(self, t):
        free, minx, minz, res = self.grid
        j, i = int((t["x"] - minx) / res), int((t["z"] - minz) / res)
        r = int(TREE_R.get(t["size"], 1.0) / res)
        if 0 <= i < free.shape[0] and 0 <= j < free.shape[1]:
            free[max(0, i - r):i + r + 1, max(0, j - r):j + r + 1] = False

    def edt(self):
        from scipy.ndimage import distance_transform_edt
        return distance_transform_edt(np.pad(self.grid[0], 1, constant_values=False))[1:-1, 1:-1] * self.grid[3]

    def lot_open(self, lot, edt):
        """The widest circle inside this lot with no building, thing or tree in it: (metres across, x, z)."""
        w = self.window(lot["poly"])
        if not w:
            return 0.0, 0.0, 0.0
        free, minx, minz, res = self.grid
        vals = np.where(w[1], edt[w[0]], 0.0)
        i, j = np.unravel_index(np.argmax(vals), vals.shape)
        return float(vals[i, j]) * 2, float(minx + (w[0][1].start + j + 0.5) * res), float(minz + (w[0][0].start + i + 0.5) * res)

    def settle_yards(self):
        """A lived-in yard is not empty for ten metres in every direction. Where one came out so, it gets what such a yard has:
        the wash line down the middle of a kept yard, the tree that seeded itself in a neglected one, a specimen tree on a big lawn,
        the car in a shop's back yard. Empty lots are left open: that is what loss looks like."""
        B = self.B
        self.settled = 0
        dropped = self.dropped
        for rnd in range(14):
            self.bare_grid()
            edt = self.edt()
            n = 0
            for lot in B.lots:
                d, x, z = self.lot_open(lot, edt)
                if d <= 9.0 or (d <= 10 and (lot.get("works") or lot["kind"] not in ("front", "side", "named"))) or (lot.get("vacant") and (d <= 12 or lot.get("use") in ("never_built", "gap_parking", "gap_gravel", "gap_fenced"))):
                    continue
                if lot.get("vacant"):
                    rng = PB._rng("settle", lot["n"], rnd)
                    age = 2008 - lot.get("lost_year", 2000)
                    kind = rng.choice(["sumac", "ailanthus", "box_elder", "black_locust"])
                    for k in range(rng.randint(3, 7)):
                        self.tree(x + rng.gauss(0, 2.0), z + rng.gauss(0, 2.0), kind, rng.choice(["small", "scrub"] if age < 9 else ["small", "big"]), "%d years' growth since the lot was cleared" % age, lot["id"])
                    n += 1
                    continue
                rng = PB._rng("settle", lot["n"], rnd)
                g, up, tags = lot["grain"], lot.get("upkeep", 0.3), lot.get("tags", set())
                if lot.get("works"):
                    if d > 11:
                        biz = lot.get("biz") or PP.FREIGHT
                        k = rng.choice([biz["row"], biz["row"], "pallets", "oil_drums"])
                        ww, dd = SIZE.get(k, (2, 2))
                        for tries in range(6):
                            px, pz = x + rng.uniform(-1.5, 1.5) * (tries > 0), z + rng.uniform(-1.5, 1.5) * (tries > 0)
                            if tries % 2:
                                ww, dd = dd, ww
                            if self.add(lot, k, Polygon([(px - ww / 2, pz - dd / 2), (px + ww / 2, pz - dd / 2), (px + ww / 2, pz + dd / 2), (px - ww / 2, pz + dd / 2)]), what="stock that overflowed the rows"):
                                n += 1
                                break
                    continue
                n += 1
                # not dead centre: things stand off to one side, and never on a lot line
                c = lot["poly"].centroid
                edge = lot["poly"].exterior.distance(Point(x, z))
                if edge < 3.0:
                    k = (3.5 - edge) / (math.hypot(c.x - x, c.y - z) or 1.0)
                    x, z = x + (c.x - x) * min(1.0, k), z + (c.y - z) * min(1.0, k)
                a = rng.uniform(0, 6.28)
                off = rng.uniform(0.8, 2.4)
                if lot["poly"].exterior.distance(Point(x + math.cos(a) * off, z + math.sin(a) * off)) > 2.5:
                    x, z = x + math.cos(a) * off, z + math.sin(a) * off
                if lot["kind"] in ("front", "side", "named") and lot.get("building"):
                    fr = lot["fr"]
                    have = set(it["kind"] for it in lot.get("items", []))
                    own = [k for k in lot["hh"][5] if k not in have and k not in ("scrub", "junk") and SIZE.get(k, (9, 9))[0] < 6]
                    placed = None
                    if own and (g in ("core", "rail") or rng.random() < 0.6):
                        k = rng.choice(own)
                        ww, dd = SIZE.get(k, (2, 2))
                        placed = self.add(lot, k, Polygon([(x - ww / 2, z - dd / 2), (x + ww / 2, z - dd / 2), (x + ww / 2, z + dd / 2), (x - ww / 2, z + dd / 2)]))
                    if placed:
                        pass
                    elif g == "ridge":
                        t = fmt(rng.choice(PP.SPECIMEN), rng)
                        self.tree(x, z, t.split(" ", 1)[1].split(" on the")[0].split(" that")[0].split(" bought")[0].split(" older")[0].split(" planted")[0].replace(" ", "_"), "big", t, lot["id"])
                    elif g in ("core", "rail"):
                        self.tree(x, z, "ailanthus", "small", "an ailanthus through the gravel of the back yard", lot["id"])
                    elif up > 0.6 and g == "flats" and "washline" not in have and lot["kind"] != "named":
                        tx, tz = fr[2]
                        line = LineString([(x - tx * 3.2, z - tz * 3.2), (x + tx * 3.2, z + tz * 3.2)]).buffer(0.25, cap_style=2)
                        if not self.add(lot, "washline", line, what="the line runs down the yard from the back steps to a pole, as on the company's lots"):
                            self.tree(x, z, rng.choice(["apple", "pear"]), "big", "a fruit tree in the yard, unpruned", lot["id"])
                    else:
                        t = fmt(rng.choice(PP.YARD_TREE), rng)
                        self.tree(x, z, t.split(" ", 1)[1].split(" that")[0].split(" somebody")[0].split(" tree")[0].split(" grown")[0].split(" with")[0].replace(" ", "_"), "big", t, lot["id"])
                else:
                    kind = rng.choice(["sumac", "box_elder", "ailanthus"] if g != "ridge" else ["sumac", "maple", "bramble"])
                    for k in range(rng.randint(3, 6)):
                        self.tree(x + rng.gauss(0, 1.8), z + rng.gauss(0, 1.8), kind, rng.choice(["small", "scrub", "small"]), "a clump in the middle of ground nobody mows", lot["id"])
            self.settled += n
            if not n:
                break
        self.dropped = dropped

    def name_open_ground(self):
        """Any lot still open by more than 10 m says what that ground is and why: an empty lot, a truck lane."""
        B = self.B
        self.bare_grid()
        edt = self.edt()
        self.open_grounds = []
        self.truly_bare = []
        for lot in B.lots:
            d, x, z = self.lot_open(lot, edt)
            if d <= 10:
                continue
            cover = next((it["kind"] for it in lot.get("items", []) if it["kind"] in GROUND_COVERS), None)
            if cover is None:
                self.truly_bare.append((round(x), round(z), round(d, 1), lot["id"]))
                continue
            lot["open_ground"] = {"what": OPEN_NAMES[cover], "why": self.open_why(lot, Point(x, z)), "across_m": round(d, 1)}
            self.open_grounds.append(lot["id"])

    def open_why(self, lot, p):
        """Why this ground is open, from who has it; and what it lies between, so that no two read alike."""
        rng = PB._rng("open", lot["n"])
        tags, up = lot.get("tags", set()), lot.get("upkeep", 0.3)
        if lot.get("vacant"):
            why = "nothing has stood here since %d" % lot.get("lost_year", 0) if lot.get("event") != "never_sold" else "nothing ever stood here"
        elif lot.get("works"):
            why = lot["biz"]["open"] if lot.get("biz") else PP.FREIGHT["open"]
        elif lot["kind"] == "common":
            why = {"highway_margin": "the state's ground, fenced and never used", "railway_margin": "the railway's ground, used by nobody since the siding came up",
                   "mill_margin": "the mill's ground, used by nobody since the gates shut", "bank": "too steep to use"}.get(lot.get("use"), "a verge the borough cuts in June and September")
        elif lot["kind"] in ("alley", "leftover"):
            why = {"garage_row": "the cinder court in front of the garage doors", "garden_plot": "the part of the plot nobody digs now",
                   "junk_yard": "where a car can be backed in off the alley"}.get(lot.get("use"), "a corner the borough cuts when asked")
        elif lot["kind"] == "named" and not lot.get("tags"):
            why = "the yard behind %s, kept clear for its own use" % lot["household"]
        else:
            if lot["grain"] == "ridge":
                key = "ridge_kept" if up > 0.55 else "ridge_gone"
            elif lot["grain"] == "core":
                key = "shop"
            elif "rent" in tags:
                key = "rent"
            elif "work" in tags and up < 0.6:
                key = "work"
            else:
                key = "kept" if up > 0.6 else "let_go"
            why = fmt(rng.choice(PP.OPEN_WHY[key]), rng)
        near = sorted(((it["geom"].distance(p), it["kind"]) for it in lot.get("items", []) if it["kind"] not in GROUND_COVERS), key=lambda q: q[0])
        names = []
        for dd, k in near:
            k = k.replace("_", " ")
            if k not in names:
                names.append(k)
            if len(names) == 2:
                break
        if lot.get("building") and len(names) < 2:
            names.insert(0, "house" if lot["grain"] not in ("core", "rail") else "back wall")
        if len(names) >= 2:
            why += "; it lies between the %s and the %s" % (names[0], names[1])
        if lot.get("far_end"):
            why += "; at the far end, " + lot["far_end"]
        return why

    def checks(self):
        B = self.B
        problems = []
        lots_u = unary_union([l["poly"] for l in B.lots])
        covered = unary_union([B.streets_u, B.alleys_u, B.named_u, B.areas["mainline"], lots_u]).buffer(0.6)
        big = [g for g in PB._pts(B.town.difference(covered)) if g.area > 25]
        self.unowned = sum(g.area for g in big)
        if big:
            problems.append("unowned ground: %d pieces, %.0f m2, largest at %s" % (len(big), self.unowned,
                            [round(v) for v in max(big, key=lambda g: g.area).representative_point().coords[0]]))
        self.bare_grid()
        edt = self.edt()
        free, minx, minz, res = self.grid
        i, j = np.unravel_index(np.argmax(edt), edt.shape)
        dmax = float(edt[i, j]) * 2
        self.bare_worst = (round(float(minx + (j + 0.5) * res), 1), round(float(minz + (i + 0.5) * res), 1), round(dmax, 1))
        for x, z, d, lid in self.truly_bare:
            problems.append("bare ground %.1f m across at (%d, %d) in %s: no building, thing, tree or named ground" % (d, x, z, lid))
        if dmax > 40:
            problems.append("open ground %.1f m across at %s: too big to be a yard; make it a named open space" % (dmax, self.bare_worst[:2]))
        for l in B.lots:
            if l.get("side_yard") and not l.get("building"):
                problems.append("side yard without a house: " + l["id"])
        landmarks = {}
        for v in self.views:
            landmarks[v["landmark"]] = landmarks.get(v["landmark"], False) or v["closes_view"]
        problems += ["landmark closes no street view: " + k for k, ok in landmarks.items() if not ok]
        for lk in (self.overlook, self.steps_view):
            if sum(1 for q in lk["sees"] if q["visible"]) < 4:
                problems.append("%s sees fewer than four of its marks" % lk["name"])
        for l in B.lots:
            if l.get("vacant") and not (l.get("event") and l.get("was")):
                problems.append("empty lot without a story: " + l["id"])
            if not l.get("vacant") and not l.get("building") and not l.get("use"):
                problems.append("lot with neither a building nor a use: " + l["id"])
        for l in B.lots:
            if l["kind"] == "named":
                fp = l["building"]["footprint"]
                if fp.intersection(l["poly"]).area < fp.area * 0.97:
                    problems.append("%s does not stand on its own lot" % l["place"])
            if l.get("vacant") and not any(it["kind"] not in GROUND_COVERS for it in l.get("items", [])) and not any(t.get("lot") == l["id"] and t["why"].startswith("evidence") for t in self.trees):
                problems.append("empty lot %s has its evidence in words only" % l["id"])
        have = set(l.get("place") for l in B.lots)
        for pl in self.T["P"]:
            if B.geo[pl["id"]]["rect"] and pl["id"] not in have:
                problems.append("%s has no lot" % pl["id"])
        if sum(1 for l in B.lots if l.get("alley_house")) < 4:
            problems.append("fewer than four alley houses")
        return problems


def finish(B):
    F = Fill(B)
    ramp = LineString([B.resolve_point(q) for q in B.T["ROUTE9"]["ramp"]]).buffer(6)
    F.roads = unary_union([B.T["road_poly"](s) for s in B.streets.values()] + [B.alleys_u, ramp, B.areas["overpass"]]).buffer(0.2)
    lanes = [B.alley_polys[a["id"]] for a in B.alleys if a["width"] <= 3.2]
    B.narrow_lanes = unary_union(lanes) if lanes else Point(9e6, 9e6)       # a lane one car wide exists for its garages
    F.fill_lots()
    F.plant()
    F.surface()
    F.walk()
    F.sight_lines()
    F.settle_yards()
    F.name_open_ground()
    problems = B.problems + F.checks()

    def coords(g):
        if g.geom_type == "Point":
            return [round(g.x, 2), round(g.y, 2)]
        if g.geom_type in ("MultiPolygon", "GeometryCollection"):
            g = max([q for q in g.geoms if q.geom_type == "Polygon"], key=lambda q: q.area)
        return [[round(x, 2), round(z, 2)] for x, z in list(g.exterior.coords)[:-1]]

    lots_out = []
    built_area = 0.0
    res_area = 0.0
    for l in B.lots:
        o = {k: l[k] for k in ("id", "kind", "block", "layer", "grain", "street", "alley", "place", "width", "depth", "household", "upkeep", "fence",
                               "vacant", "use", "event", "lost_year", "was", "evidence") if l.get(k) is not None}
        o["outline"] = coords(l["poly"].simplify(0.45))
        for k in ("open_ground", "side_yard_note", "works", "far_end", "open_space", "faces"):
            if l.get(k):
                o[k] = l[k]
        if l.get("building"):
            b = dict(l["building"])
            b["footprint"] = coords(b["footprint"])
            o["building"] = b
        o["items"] = [{k: (coords(v) if k == "geom" else v) for k, v in it.items() if k != "lot"} for it in l.get("items", [])]
        lots_out.append(o)
        if l["grain"] not in ("rail", "core") and l["kind"] in ("front", "side", "named") and not l.get("vacant") and l.get("building"):
            res_area += l["poly"].area
            built_area += l["building"]["footprint"].area + sum(it["geom"].area for it in l.get("items", []) if it["kind"] in BUILT)
    blocks = [{k: b[k] for k in ("id", "name", "fronts", "layer", "story") if k in b} for b in PB.BLOCKS]
    lost, fences = {}, {}
    for l in B.lots:
        if l["kind"] in ("front", "side"):
            a, v = lost.get(l["grain"], (0, 0))
            lost[l["grain"]] = (a + 1, v + (1 if l.get("vacant") else 0))
        if l.get("building"):
            fences.setdefault(l["grain"], set()).add(l["fence"])
    turned = sum(1 for l in B.lots if l.get("building") and l["building"].get("turned_deg"))
    stats = {
        "lots": len(B.lots),
        "vacant_by_grain": {k: "%d of %d" % (v, a) for k, (a, v) in sorted(lost.items())},
        "loss_events": {e["id"]: len(e["lots"]) for e in F.events},
        "built_share_percent_of_lived_in_house_lots": round(100 * built_area / max(res_area, 1)),
        "houses_turned_off_square": turned,
        "fence_kinds_by_grain": {k: sorted(v) for k, v in sorted(fences.items())},
        "alley_houses": sum(1 for l in B.lots if l.get("alley_house")),
        "things_in_yards": len(F.items),
        "things_left_out_because_they_did_not_fit": F.dropped,
        "trees": len(F.trees),
        "street_trees": sum(1 for t in F.trees if t["why"].startswith("planted on the street")),
        "stumps": sum(1 for t in F.trees if t["kind"] == "stump"),
        "alleys": len(B.alleys),
        "back_ways": len([l for l in F.links if l["kind"] != "alley"]),
        "bare_worst_m": F.bare_worst,
        "bare_test": "largest circle inside each lot with no building, thing or tree in it; fences and ground covers do not count. A lived-in yard that came out open by more than 10 m was given what such a yard has (a wash line down the middle, a yard tree, a specimen tree on a Ridge lawn): yards_settled counts them. Empty lots are left open on purpose and are counted below; each says what the ground is and why (open_ground).",
        "yards_settled": F.settled,
        "unowned_m2": round(F.unowned),
        "views": ["%s from %s: %s (%.1f deg off, clears the ground by %.0f m)" % (v["landmark"], v["from"], "closes" if v["closes_view"] else "misses",
                                                                                 v["off_axis_deg"], v["clears_ground_by_m"]) for v in F.views],
        "open_grounds_named": len(F.open_grounds),
        "lots_open_by_more_than_10m": {
            "lived_in_house_lots": sum(1 for l in B.lots if l.get("open_ground") and l["kind"] in ("front", "side", "named") and not l.get("vacant") and l["grain"] not in ("rail", "ridge")),
            "ridge_lawns": sum(1 for l in B.lots if l.get("open_ground") and not l.get("vacant") and l["grain"] == "ridge" and l["kind"] != "common"),
            "working_yards": sum(1 for l in B.lots if l.get("open_ground") and l.get("works")),
            "empty_lots": sum(1 for l in B.lots if l.get("open_ground") and l.get("vacant")),
            "verges_banks_and_margins": sum(1 for l in B.lots if l.get("open_ground") and l["kind"] in ("common", "alley", "leftover")),
            "widest_in_a_lived_in_house_lot_m": max([l["open_ground"]["across_m"] for l in B.lots if l.get("open_ground") and l["kind"] in ("front", "side") and not l.get("vacant") and l["grain"] not in ("rail", "ridge")] or [0]),
            "widest_in_a_working_yard_m": max([l["open_ground"]["across_m"] for l in B.lots if l.get("open_ground") and l.get("works")] or [0]),
        },
        "overlook_sees": [s["what"] for s in F.overlook["sees"] if s["visible"]],
        "church_steps_see": [s["what"] for s in F.steps_view["sees"] if s["visible"]],
    }
    return {"problems": problems, "blocks": blocks, "alleys": B.alleys, "lots": lots_out, "trees": F.trees, "ground": F.ground,
            "views": F.views, "overlook": F.overlook, "steps_view": F.steps_view, "loss_events": F.events, "stats": stats, "links": F.links, "B": B, "F": F}
