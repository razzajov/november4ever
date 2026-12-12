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
        (2, "landlord's unit, tenants come and go", ["none", "broken_board"], 0.15, ["bins", "mattress"],
         ["junk", "shopping_cart", "burn_barrel"], ["scrub", "scrub"], 0.15),
        (2, "widow, forty years in the house", ["picket", "chain_link", "hedge"], 0.9, ["back_steps", "flower_bed", "clothes_pole"],
         ["washline", "flower_bed", "birdbath", "vegetable_garden"], ["shed", "rose_bed"], 0.4),
        (1, "dog people", ["chain_link"], 0.45, ["dog_chain", "bins"], ["dog_run", "kennel", "plastic_chairs"], ["kennel", "tarp_pile"], 0.3),
        (1, "burns wood", ["board", "none"], 0.6, ["chopping_block", "back_steps"], ["woodpile", "tarp_pile", "washline"], ["woodpile", "shed"], 0.4),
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
        (2, "doctor or lawyer, drives to the county seat", ["stone_wall", "hedge"], 0.95, ["grill", "garden_bench"],
         ["flower_bed", "birdbath", "picnic_table"], ["shed"], 0.9),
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
        (1, "burns wood", ["board"], 0.6, ["chopping_block"], ["woodpile", "washline"], ["woodpile", "shed"], 0.2),
    ],
}
# One particular fact per household, so that no two of a kind read alike.
PARTICULARS = {
    "flats": ["since 1961", "moved in when the mill was hiring", "third family in five years", "her mother's house before her", "bought it for back taxes",
              "two brothers who do not speak", "night shift, sleeps days", "keeps pigeons", "grandchildren every weekend", "on disability since the calender accident",
              "up for sale since the spring", "takes in a lodger from the yard", "drives to the county seat for work", "hunts; a deer hangs in the garage in season",
              "church every morning", "plays the radio loud", "fixes lawnmowers for cash", "raising a daughter's kids"],
    "side": ["over the shop for thirty years, then bought this", "sells bait from the porch in summer", "the upstairs is let", "widowed last winter",
             "two generations of yard foremen", "the last piano teacher in town", "retired from the Annex", "does taxes at the kitchen table"],
    "ridge": ["a mill manager's widow", "the superintendent's house, once", "bought in 1998 for the price of a car", "divided into four flats in the eighties",
              "the funeral director", "two retired teachers", "the last doctor, part time now", "heirs in Ohio who never come", "a roofer and his crew's trucks",
              "her father ran No. 2 machine", "the judge's house, empty rooms", "an antiques dealer with nothing to sell here"],
    "shop": ["rent paid late", "owner upstairs", "three tenants in ten years", "a church group uses the back room", "the sign is from the last business",
             "upstairs windows papered over", "open three days a week"],
    "works": ["two trucks left of nine", "pays in cash", "a nephew minds it", "the bank is waiting", "busy only in salt season", "open by phone call"],
    "cottage": ["forty years on the railway", "born in the cottage next door", "pays by the week", "minds the neighbour's stove", "walks the tracks for coal"],
}
MANY = {"parked_car": 99, "trailer": 99, "pallets": 6, "scrub": 99, "rubble": 4, "garage": 99, "tyres": 2, "junk": 2, "vegetable_garden": 2, "woodpile": 2,
        "flower_bed": 2, "crates": 2, "charred_timbers": 2, "washline": 2, "cold_frame": 2, "oil_drums": 2, "hedge_remnant": 99}
# Ground a lot is known by when its middle is open on purpose. A yard like this is named open ground, not bare ground.
OPEN_NAMES = {"lawn": "mown lawn", "parking_pad": "parking", "gravel_patch": "gravel yard", "apron": "working apron", "cinder_yard": "cinder yard",
              "rough_grass": "rough grass, cut by the borough twice a year", "weeds": "waste ground", "goldenrod": "meadow of goldenrod"}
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
GROUND_COVERS = {"gravel_patch", "parking_pad", "apron", "rough_grass", "lawn", "weeds", "mud", "cinder_yard", "goldenrod"}
BUILT = {"garage", "carriage_house", "alley_house", "shed", "rear_addition", "porch", "loading_dock"}

# ---------------------------------------------------------------- loss, as dated events (Step 8)
# Each event takes `clusters` groups of `size` neighbouring lots and leaves the same evidence on all of them.
EVENTS = [
    dict(id="rexall_fire", year=1994, grains=["core"], streets=["mill", "mill_east"], clusters=1, size=(2, 2), leaves=["gap_fenced", "gap_parking"],
         cause="the Rexall fire of March 1994, which took the drugstore and the shop beside it in one night",
         evidence="the neighbour's painted side wall, with the ghost of a staircase on it"),
    dict(id="drive_through", year=1979, grains=["core"], streets=["mill", "mill_east", "mill_west"], clusters=1, size=(1, 1), leaves=["gap_parking"],
         cause="cleared by the Savings and Loan in 1979 for a drive-through lane that shut in 1996",
         evidence="a concrete island and the stump of a sign"),
    dict(id="snow_roof", year=2001, grains=["core"], streets=["mill", "mill_west", "mill_east"], clusters=1, size=(1, 1), leaves=["rubble_lot"],
         cause="the roof came in under snow in February 2001 and the borough pulled the front down",
         evidence="the back wall still standing, a hoarding on the street"),
    dict(id="lunch_trade", year=1998, grains=["core"], streets=["mill_west", "mill"], clusters=1, size=(2, 3), leaves=["grass_lot", "gap_parking"],
         cause="pulled down by the borough in 1998, after the mill's first shutdown took the lunch trade",
         evidence="tiled shop-floor showing through the grass"),
    dict(id="flood_1972", year=1972, grains=["flats_east", "flats"], streets=["furnace_east", "furnace"], clusters=1, size=(3, 4),
         leaves=["silt_lot"], cause="Tanner Run came up in the June 1972 flood; the lowest houses were bought out and cleared",
         evidence="a fan of grey silt and no trace of a cellar"),
    dict(id="furnace_fire", year=1991, grains=["flats_east", "flats"], streets=["furnace_east", "furnace"], clusters=1, size=(4, 5),
         leaves=["foundation_lot", "steps_to_nothing"], cause="the Furnace Street fire of January 1991: a kerosene heater, a row of frame houses, one night",
         evidence="scorched foundations and front steps", fire=True),
    dict(id="first_shutdown", year=1997, grains=["flats_east"], streets=None, clusters=3, size=(2, 4), leaves=["steps_to_nothing", "foundation_lot"],
         cause="left empty in the first shutdown, stripped for copper, and pulled down by the county in 1997",
         evidence="front steps, a cellar full of bricks, the gas pipe capped at the kerb"),
    dict(id="second_shutdown", year=2001, grains=["flats_east"], streets=None, clusters=4, size=(2, 4), leaves=["steps_to_nothing", "grass_lot", "foundation_lot"],
         cause="walked away from when the mill shut for good; the bank never came for it and the county took it down in 2001",
         evidence="a concrete walk from the kerb to nothing; the neighbour's siding shows where the porch roof met it"),
    dict(id="blight_grant", year=2003, grains=["flats_east", "flats"], streets=None, clusters=4, size=(2, 4), leaves=["grass_lot", "steps_to_nothing"],
         cause="demolished under the county's 2003 blight grant after years empty", evidence="graded flat and seeded; the front steps left because they were concrete"),
    dict(id="never_sold", year=1926, grains=["flats_east"], streets=["furnace_east", "ash_east"], clusters=2, size=(3, 4), leaves=["never_built"],
         cause="staked out in the 1926 addition and never sold", evidence="kerb, hydrant and a surveyor's iron pin; no house ever stood here", never=True),
    dict(id="darrow", year=2008, grains=["flats"], streets=None, clusters=6, size=(1, 2), leaves=["grass_lot", "side_garden", "rubble_lot"],
         cause="one of Vic Darrow's rentals, condemned in 2006 and pulled down in 2008", evidence="the outline of the cellar in the grass"),
    dict(id="side_fires", year=1999, grains=["core_side"], streets=None, clusters=3, size=(1, 1), leaves=["side_garden", "grass_lot"],
         cause="burned in 1999 and not rebuilt; the neighbour bought the lot for back taxes", evidence="a fence moved over to take it in"),
    dict(id="rail_closures", year=2000, grains=["rail"], streets=None, clusters=5, size=(1, 2), leaves=["weeds_lot", "parked_trailers", "rubble_lot"],
         cause="shut within three years of the mill and scrapped for its steel", evidence="a concrete floor slab with bolts sticking up"),
    dict(id="cottage_fire", year=1983, grains=["rail_cottages"], streets=None, clusters=2, size=(1, 1), leaves=["foundation_lot"],
         cause="a cottage that burned in 1983", evidence="a chimney base in the brambles", fire=True),
    dict(id="pruett_house", year=2009, grains=["ridge"], streets=None, clusters=1, size=(1, 1), leaves=["overgrown_lot"],
         cause="the Pruett house, empty from 1995, taken down in 2009 after the porch fell", evidence="stone gateposts and a carriage step at the kerb"),
]
WAS = {"core": ["a shop with flats over it", "a shoe shop", "a five-and-dime", "a lunch counter"], "core_side": ["a frame house"],
       "flats": ["a company double", "a three-storey walk-up", "a company double"], "flats_east": ["a frame house", "a double"],
       "rail": ["a feed store", "a coal dealer's shed", "a machine shop", "a truck garage"], "rail_cottages": ["a railway cottage"], "ridge": ["a twelve-room house"]}

STREET_TREES = {"ridge": "maple", "laurel": "oak", "orchard": "maple", "linden": "maple", "alder": "maple", "spring": "linden_tree"}
TREE_R = {"big": 3.0, "wood": 3.0, "small": 1.5, "scrub": 1.0, "thin": 0.5, "hedge": 1.5, "stump": 0.0}
HEIGHTS = {"mill stack": 45, "St. Brigid's steeple": 30, "water tower": 32, "war memorial and park gate": 5, "tannery chimney": 14,
           "waterworks window": 9, "salt dome": 12}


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
            hh = rng.choices(fam, weights=[h[0] for h in fam])[0]
            lot["hh"] = hh
            lot["household"] = "%s; %s" % (hh[1], rng.choice(PARTICULARS[FAMILY[grain]]))
            lot["fence"] = rng.choice(hh[2])
            lot["upkeep"] = round(min(1.0, max(0.0, hh[3] + rng.uniform(-0.12, 0.12))), 2)
            lot["vacant"] = False
        # pass 2: which lots can carry a building at all. A piece that cannot is nobody's lot: it belongs to a neighbour.
        for lot in B.lots:
            if lot["kind"] in ("front", "side"):
                small = lot["fr"][4] < 9 or lot["fr"][3] < 3.2 or lot["poly"].area < 60
                lot["res"] = None if small else self.building(lot, lot["fr"], PB._rng("bld", lot["n"]))
        self.merge_pieces()
        # pass 3: what was lost, event by event
        self.lose_lots()
        # pass 4: what stands there now
        for lot in B.lots:
            rng = PB._rng("fill", lot["n"])
            fr = lot["fr"]
            if lot["kind"] == "named":
                self.fill_named(lot, fr, rng)
            elif lot["kind"] == "common":
                self.fill_common(lot, rng)
            elif lot["kind"] in ("alley", "leftover"):
                self.fill_alley_lot(lot, fr, rng)
            elif lot["vacant"]:
                self.fill_vacant(lot, fr, rng)
            else:
                self.fill_built(lot, fr, rng)

    def merge_pieces(self):
        """Odd pieces join the lot they share most fence with, and take its household. What touches no lot is the borough's."""
        B = self.B
        odd = [l for l in B.lots if l["kind"] in ("front", "side") and l.get("res") is None]
        for l in sorted(odd, key=lambda q: q["poly"].area):
            hosts = [m for m in B.lots if m is not l and (m["kind"] == "named" or (m["kind"] in ("front", "side") and m.get("res") is not None))
                     and m["poly"].distance(l["poly"]) < 0.6]
            best, blen = None, 0.0
            for m in hosts:
                shared = m["poly"].buffer(0.5).intersection(l["poly"].boundary).length
                if shared > blen:
                    best, blen = m, shared
            if best is not None and blen >= 3.0 and l["poly"].area < 1500:
                merged = unary_union([best["poly"], l["poly"]]).buffer(0.3).buffer(-0.3)
                best["poly"] = merged if merged.geom_type == "Polygon" else max(PB._pts(merged), key=lambda q: q.area)
                best["side_yard"] = round(best.get("side_yard", 0) + l["poly"].area)
                best.setdefault("side_polys", []).append(l["poly"])
                B.lots.remove(l)
            else:
                l["kind"] = "common"

    def fill_common(self, lot, rng):
        """Ground no house could stand on and no neighbour took: a verge, a bank, a wedge. It has one owner and one use."""
        c = lot["poly"].representative_point()
        H = self.T["height"]
        steep = abs(H(c.x, c.y + 6) - H(c.x, c.y - 6)) > 3.5
        g = lot["grain"]
        lot["household"] = "the borough" if g != "rail" else "the railway"
        lot["fence"] = "none"
        lot["upkeep"] = 0.2
        if steep:
            lot["use"], lot["was"] = "bank", "never built on: too steep. The borough cuts it once a year."
        elif g == "rail":
            lot["use"], lot["was"] = "railway_margin", "never built on: railway ground outside the fence, cinders and sleepers"
        else:
            lot["use"], lot["was"] = "verge", "never built on: a strip left between the street and what is behind it"
        self.add(lot, "rough_grass" if g != "rail" else "cinder_yard", lot["poly"])
        self.fence_growth(lot, rng, max(1, int(lot["poly"].length / 45)), ["sumac", "box_elder", "ailanthus", "bramble"] if g != "ridge" else ["sumac", "bramble", "maple"])

    def lose_lots(self):
        B = self.B
        pool = [l for l in B.lots if l["kind"] in ("front", "side") and not l.get("side_yard")]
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
                    l["vacant"] = True
                    l["event"] = ev["id"]
                    l["lost_year"] = ev["year"]
                    l["use"] = rng.choice(ev["leaves"])
                    if ev.get("never"):
                        l["was"] = "nothing: " + ev["cause"]
                    else:
                        l["was"] = "%s; %s" % (PB._rng("was", l["id"]).choice(WAS[l["grain"]]), ev["cause"])
                    l["evidence"] = ev["evidence"]
                    l["fire"] = bool(ev.get("fire"))
                    l["household"] = "nobody: the borough holds it for taxes" if not ev.get("never") else "nobody: still in the Kraus estate's name"
                    if l["use"] == "side_garden":
                        l["household"] = "the neighbour, who fenced it in"
                    l["upkeep"] = 0.1
                    l["fence"] = "none" if l["use"] not in ("gap_fenced", "side_garden") else ("hoarding" if l["use"] == "gap_fenced" else "chain_link")
                    taken.append(l["id"])
            self.events.append({"id": ev["id"], "year": ev["year"], "cause": ev["cause"], "evidence": ev["evidence"], "lots": taken})

    def building(self, lot, fr, rng, kind_override=None):
        """A footprint that fits whole inside the lot, or None."""
        g = PB.GRAIN[lot["grain"]]
        w, depth = fr[3], fr[4]
        grain = lot["grain"]
        sb = rng.uniform(*g["setback"])
        gap = rng.uniform(*g["side_gap"])
        if grain == "core":
            bw = w
        elif grain == "rail":
            bw = min(w - 2 * gap, rng.uniform(14, 36))
        else:
            cap = {"flats": (6.0, 10.5), "flats_east": (6.0, 9.5), "core_side": (6.5, 11.0), "rail_cottages": (5.0, 7.0), "ridge": (9.5, 15.0)}[grain]
            bw = min(w - 2 * gap, rng.uniform(*cap))
        # Tyrone's houses run 8 to 20 m on the long side: most are near the middle, one in five is a long one built on behind
        bd = rng.uniform(*g["bld_d"]) * (rng.uniform(1.25, 1.6) if grain not in ("core", "rail") and rng.random() < 0.2 else rng.uniform(0.8, 1.1))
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
                if grain == "ridge" and lot.get("street") not in ("ridge", "linden", "garrow", "alder"):
                    # three storeys only where the managers built, on Ridge Avenue and round the park; the hill below is two-storey foursquares
                    st, kind = 2, "foursquare"
                return {"kind": kind, "storeys": st, "footprint": fp, "setback": round(sb, 1), "turned_deg": round(rot, 1)}, sb + bd, u, bw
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
        if corner and grain in ("flats", "flats_east", "core_side") and rng.random() < 0.2:
            what, st, _ = rng.choice(ODD)
            b["kind"], b["storeys"], b["what"] = "odd", st, what
            lot["household"] = what
            lot["hh"] = HOUSEHOLDS["shop"][1 if "shut" in what or "old office" in what else 0]
            lot["upkeep"] = 0.3
        lot["building"] = b
        lot.setdefault("solid", []).append(b["footprint"])
        house = grain not in ("core", "rail") and b["kind"] != "odd"
        if house and b["setback"] >= 1.8 and rng.random() < 0.75:
            self.put(lot, fr, "porch", u + rng.uniform(-0.2, 0.2) * bw, b["setback"] - 0.9, rng, rot=b["turned_deg"], size=(bw * rng.uniform(0.5, 1.0), 1.7),
                     state=rng.choice(["open", "enclosed with storm windows", "sagging", "open"]))
        rear_in = rear
        if house and depth - rear > 9 and rng.random() < 0.55:
            ad = rng.uniform(2.6, 5.5)
            aw = bw * rng.uniform(0.4, 0.7)
            side = rng.choice([-1, 1])
            if self.put(lot, fr, "rear_addition", u + side * (bw - aw) / 2, rear + ad / 2 + 0.03, rng, rot=b["turned_deg"], size=(aw, ad),
                        what=rng.choice(["kitchen ell", "bathroom added on in the fifties", "enclosed back porch", "a second flat built on behind"])):
                rear_in = rear + ad
        if grain not in ("rail", "core"):
            self.add(lot, "lawn" if lot["upkeep"] > 0.55 else "rough_grass", lot["poly"])
        if grain == "rail":
            self.fill_works(lot, fr, rng, rear, u, bw)
        else:
            self.fill_back(lot, fr, rng, rear, rear_in, u, bw)
        if grain == "ridge" and b["setback"] > 5:
            cu = rng.uniform(2, w - 2)
            for k in range(rng.randint(0, 3)):
                self.lot_tree(lot, fr, cu + rng.gauss(0, 2.5), rng.uniform(1.5, b["setback"] - 2), rng.choice(["maple", "spruce", "beech", "oak"]), "big",
                              "planted in the front yard when the house was built")
        if lot.get("side_yard"):
            lot["side_yard_note"] = "took the odd piece next door as a side yard (%d m2)" % lot["side_yard"]
            for sp in lot.get("side_polys", []):
                c = sp.representative_point()
                kind = rng.choice(list(lot["hh"][5]) + ["vegetable_garden", "parked_car"])
                wd = SIZE.get(kind, (2, 2))
                self.add(lot, kind, Polygon([(c.x - wd[0] / 2, c.y - wd[1] / 2), (c.x + wd[0] / 2, c.y - wd[1] / 2), (c.x + wd[0] / 2, c.y + wd[1] / 2), (c.x - wd[0] / 2, c.y + wd[1] / 2)]))

    def fill_works(self, lot, fr, rng, rear, u_b, bw):
        """A working yard is laid out by its work: a row parked on one fence, stacks by the loading door, a heap in a back corner, the middle kept clear to turn in."""
        hh = lot["hh"]
        w, depth = fr[3], fr[4]
        up = lot["upkeep"]
        self.add(lot, "apron" if up >= 0.3 else "weeds", lot["poly"])
        # by the loading door
        for k, kind in enumerate(hh[4]):
            sz = SIZE.get(kind, (2, 2))
            self.put(lot, fr, kind, u_b + (k - 0.5) * (sz[0] + 0.6), rear + 0.8 + sz[1] / 2, rng, rot=rng.uniform(-4, 4))
        # the row: whatever this yard has most of, nose to the fence, with gaps where one is out or was sold
        row = hh[5][0]
        sz = SIZE.get(row, (2.4, 5))
        side = rng.choice([0, 1])
        lanes = [sz[1] / 2 + 0.8 if side == 0 else w - sz[1] / 2 - 0.8]
        if w > 26:
            lanes.append(w - sz[1] / 2 - 0.8 if side == 0 else sz[1] / 2 + 0.8)
        if w > 44:
            lanes.append(w / 2)                   # a big yard parks a double row down the middle and drives round it
        for li, uu in enumerate(lanes):
            v = max(rear + 4, 3) if depth - rear > sz[1] + 6 else 2.0
            n = 0
            while v + sz[0] < depth - 1 and n < 14:
                if rng.random() < (0.72 if li == 0 else 0.5):
                    self.put(lot, fr, row if li == 0 else rng.choice(hh[5]), uu, v + sz[0] / 2, rng, rot=90 + rng.uniform(-3, 3))
                    n += 1
                v += sz[0] + rng.uniform(0.5, 1.2)
        # the heap in the far back corner
        heap = hh[6][0]
        cu = w - 3 if side == 0 else 3
        for k in range(rng.randint(2, 4)):
            self.put(lot, fr, heap if k < 2 else hh[5][-1], cu + rng.gauss(0, 2.2), depth - 2.5 - abs(rng.gauss(0, 2.5)), rng, rot=rng.uniform(0, 180))
        self.fence_growth(lot, rng, 3 if up < 0.3 else 1, ["ailanthus", "birch", "sumac"])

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
        lot["fence"] = rng.choice(lot["hh"][2])
        if lot["grain"] in ("core", "rail"):
            self.add(lot, "gravel_patch", lot["poly"])
        else:
            self.add(lot, "lawn" if (p["id"] in ("church", "rectory", "school", "library") or lot["upkeep"] > 0.55) else "rough_grass", lot["poly"])
        # 3 m behind every named back wall stays clear, for the back door and the people who stand at it
        self.fill_back(lot, fr, rng, rear, rear + 3.0, u, bw, named=True)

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
                    v_end = depth - 2.2 - hd - 1.0
            elif r < hh[7] + (0.25 if alley else 0.0) or grain == "ridge" and r < 0.9:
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
        # ground
        if grain in ("core", "rail"):
            self.add(lot, "gravel_patch" if up < 0.5 else "parking_pad", self.rect(fr, w / 2, (rear + depth) / 2, w - 0.4, depth - rear - 0.4))
        elif up > 0.55:
            self.add(lot, "lawn", lot["poly"])
        else:
            self.add(lot, "rough_grass", lot["poly"])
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

    def fill_alley_lot(self, lot, fr, rng):
        """Ground that only reaches an alley: garages, a house on the alley, a garden plot, a yard of junk."""
        w, depth = fr[3], fr[4]
        r = rng.random()
        lot["household"] = "let by the lot in front"
        c = lot["poly"].representative_point()
        if lot["kind"] == "leftover":
            lot["use"] = "leftover_triangle"
            lot["household"] = "the borough"
            lot["was"] = "never built on: a triangle left where two batches of streets met"
            self.add(lot, "rough_grass", lot["poly"])
            self.fence_growth(lot, rng, max(2, int(lot["poly"].length / 40)), ["box_elder", "sumac", "ailanthus"])
            return
        if r < 0.3 and w >= 7.5 and depth >= 9.5:
            hw, hd = min(w - 1.6, rng.uniform(6.0, 8.0)), min(depth - 2.5, rng.uniform(6.5, 8.0))
            it = self.put(lot, fr, "alley_house", w / 2 + rng.uniform(-0.5, 0.5), 1.2 + hd / 2, rng, rot=0, size=(hw, hd), storeys=rng.choice([1, 2]), faces="alley",
                          what="a small house facing the alley, with its own number and no front yard")
            if it:
                lot["use"] = "alley_house"
                lot["alley_house"] = True
                lot["household"] = rng.choice(["a grown son and his girlfriend", "a widow who sold the front house", "a lodger from the yard"])
                self.put(lot, fr, "bins", w / 2 + hw / 2 - 1, 0.6, rng)
                self.put(lot, fr, "washline", w / 2, 2.5 + hd + 1.5, rng)
                self.add(lot, "rough_grass", lot["poly"])
                self.fence_growth(lot, rng, 1, ["mulberry", "sumac"])
                return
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

    def fill_vacant(self, lot, fr, rng):
        """An empty lot is read from what took the building. Evidence sits where the house was (the front); dumping where a
        car can back in (the alley); growth along the old lot lines; the middle is open."""
        w, depth = fr[3], fr[4]
        use = lot["use"]
        mid = w / 2
        alley = self.alley_end(lot, fr)
        house_at = self.at(fr, mid, min(depth * 0.4, 9.0))
        wild = ["ailanthus", "sumac", "box_elder"]
        if use == "gap_parking":
            self.add(lot, "gravel_patch", lot["poly"], surface="broken asphalt and gravel")
            u = 1.6
            while u < w - 1.2:                       # nose in to the neighbour's wall, as people park
                if rng.random() < 0.6:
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
            self.put(lot, fr, "front_steps", mid + rng.uniform(-1, 1), rng.uniform(2.5, 4.0), rng, rot=0)
            if use == "foundation_lot":
                fw, fd = min(w - 2.0, rng.uniform(6.5, 8.5)), min(depth - 6, rng.uniform(8, 11))
                if fw > 4 and fd > 5:
                    self.put(lot, fr, "foundation", mid, 4.8 + fd / 2, rng, rot=0, size=(fw, fd),
                             state="scorched block walls, knee high, full of leaves" if lot.get("fire") else "block walls, knee high, a cellar full of bricks and leaves")
                self.heap(lot, rng, self.at(fr, mid, 4.8 + fd + 2), ["charred_timbers", "tree:sumac:scrub", "burn_barrel"] if lot.get("fire") else ["rubble", "tree:ailanthus:small"], 2, 1.5)
            else:
                self.heap(lot, rng, house_at, ["tree:ailanthus:small", "tree:box_elder:small", "tree:sumac:scrub"], rng.randint(2, 4), 2.5)
            if alley and rng.random() < 0.6:
                self.heap(lot, rng, alley, ["mattress", "tyres", "junk", "fridge"], rng.randint(1, 3), 1.8)
            self.fence_growth(lot, rng, rng.randint(1, 3), wild, "came up on the old lot line")
        elif use == "silt_lot":
            self.add(lot, "rough_grass", lot["poly"])
            self.put(lot, fr, "silt_fan", mid, depth * 0.7, rng)
            self.fence_growth(lot, rng, rng.randint(2, 3), ["willow", "box_elder"], "willows that came after the flood")
        elif use == "never_built":
            self.add(lot, "goldenrod", lot["poly"])
            self.put(lot, fr, "hydrant", rng.uniform(1, w - 1), 0.5, rng) if rng.random() < 0.3 else None
            self.put(lot, fr, "survey_stake", 0.6, 0.6, rng)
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
            self.put(lot, fr, "shed", w - 2.0, min(depth - 2, 12), rng)
            self.put(lot, fr, "vegetable_garden", mid, 7, rng, rot=0)
            self.put(lot, fr, "picnic_table", mid + rng.uniform(-2, 2), 14, rng)
            self.lot_tree(lot, fr, 2.0, min(depth - 3, 20), "apple", "big", "planted by the neighbour when he took the lot")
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
        seen, out = set(), []
        for x, z in zip(X[ok], Z[ok]):
            k = (int(x // min_d), int(z // min_d))
            if k in seen:
                continue
            seen.add(k)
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
            for x, z in self.scatter(poly, 1 / 105.0, 5.5, rng):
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
            {"id": "pilot_cut", "kind": "path", "points": [[-60, -37], [-58, -60], [-61, -82]], "who_sees_you": "two kitchen windows",
             "why": "A gap between two house lots that the Tanner Street children wore into a path: from Water Alley up to Annex Alley, so the Flats reach Mill Street's back without walking Garrow or Court."},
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
        for lot in B.lots:
            if lot.get("vacant") and lot["grain"] in ("flats_east", "flats") and lot.get("street") and lot["width"] >= 7 and lot["depth"] > 20 and self.touches_alley(lot):
                if PB._rng("cut", lot["id"]).random() < 0.3:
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
            ("St. Brigid's steeple", church, 30), ("the school roof", [-52, -290], 11), ("the library roof", [44, -10], 10),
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

    def name_open_ground(self):
        """Nothing is added to pass the bare-ground check. Where a lot's middle is open by more than 10 m, the lot must say
        what that ground is (a mown lawn, a working apron, a meadow) and why it is open; then it is named open ground."""
        B = self.B
        self.bare_grid()
        edt = self.edt()
        free, minx, minz, res = self.grid
        tree = STRtree([l["poly"] for l in B.lots])
        self.open_grounds = []
        self.truly_bare = []
        work = edt.copy()
        while work.max() * 2 > 10:
            i, j = np.unravel_index(np.argmax(work), work.shape)
            d = float(work[i, j]) * 2
            x, z = float(minx + (j + 0.5) * res), float(minz + (i + 0.5) * res)
            r = int(work[i, j] / res)
            work[max(0, i - r):i + r + 1, max(0, j - r):j + r + 1] = 0
            p = Point(x, z)
            lot = next((B.lots[k] for k in tree.query(p) if B.lots[k]["poly"].contains(p)), None)
            if lot is None:
                continue
            cover = next((it["kind"] for it in lot.get("items", []) if it["kind"] in GROUND_COVERS), None)
            if cover is None:
                self.truly_bare.append((round(x), round(z), round(d, 1), lot["id"]))
                continue
            if "open_ground" not in lot:
                if lot.get("vacant"):
                    why = "nothing has stood here since %d; growth keeps to the old lot lines" % lot.get("lost_year", 0)
                elif lot["grain"] == "rail":
                    why = "kept clear to turn a truck in"
                elif lot["grain"] == "ridge":
                    why = "a big lot under one lawn, as built"
                elif lot["kind"] == "common":
                    why = "nobody's to use"
                else:
                    why = "the far end of a deep yard, beyond what the household uses"
                lot["open_ground"] = {"what": OPEN_NAMES[cover], "why": why, "across_m": round(d, 1)}
                self.open_grounds.append(lot["id"])
            else:
                lot["open_ground"]["across_m"] = max(lot["open_ground"]["across_m"], round(d, 1))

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
        if sum(1 for l in B.lots if l.get("alley_house")) < 4:
            problems.append("fewer than four alley houses")
        return problems


def finish(B):
    F = Fill(B)
    ramp = LineString([B.resolve_point(q) for q in B.T["ROUTE9"]["ramp"]]).buffer(6)
    F.roads = unary_union([B.T["road_poly"](s) for s in B.streets.values()] + [B.alleys_u, ramp, B.areas["overpass"]]).buffer(0.2)
    F.fill_lots()
    F.plant()
    F.surface()
    F.walk()
    F.sight_lines()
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
        for k in ("open_ground", "side_yard_note"):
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
        "bare_test": "largest circle inside any lot with no building, thing or tree in it; fences and ground covers do not count. Nothing is placed to pass it: a lot whose middle is open by more than 10 m names that ground and says why (open_ground)",
        "unowned_m2": round(F.unowned),
        "views": ["%s from %s: %s (%.1f deg off, clears the ground by %.0f m)" % (v["landmark"], v["from"], "closes" if v["closes_view"] else "misses",
                                                                                 v["off_axis_deg"], v["clears_ground_by_m"]) for v in F.views],
        "open_grounds_named": len(F.open_grounds),
        "overlook_sees": [s["what"] for s in F.overlook["sees"] if s["visible"]],
        "church_steps_see": [s["what"] for s in F.steps_view["sees"] if s["visible"]],
    }
    return {"problems": problems, "blocks": blocks, "alleys": B.alleys, "lots": lots_out, "trees": F.trees, "ground": F.ground,
            "views": F.views, "overlook": F.overlook, "steps_view": F.steps_view, "loss_events": F.events, "stats": stats, "links": F.links, "B": B, "F": F}
