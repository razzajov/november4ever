"""What fills the blocks of Harlan Mills: alleys, lots, buildings, backs, gaps, trees and ground.

Called by plan_town.py. Every square metre of town land ends up as a street, an alley, a named open space or a lot,
and every lot has a front (what faces the street) and a back (what the owner does where nobody is looking).

How lots are made (Step 6 of Docs/playbooks/town-map.md, "design lots, not blocks"):
  1. Town land, minus streets, alleys and named areas, falls into pieces.
  2. Each named place claims its own lot first, as deep as its building plus a yard.
  3. The block's front streets claim strips at right angles to themselves, so lots are long and narrow and
     corner lots face the front street (as they do in the measured towns).
  4. Side streets, then alleys, take what is left. Leftover ground goes to the nearest lot.
  5. Each edge's strip is cut into lots of the district's width, from the reading.
Everything random is seeded, so the plan is the same every run.
"""
import math
import random

import numpy as np
from shapely.geometry import LineString, MultiPolygon, Point, Polygon, box
from shapely.ops import unary_union

CELL = 0.5          # metres; the lot raster
SEED = 1108

# ---------------------------------------------------------------- the grain of each district (Step 7)
# Measured ranges from Docs/TownMap/reading.md. lot_w: frontage; setback: front wall from the property line;
# bld_d: building depth; side_gap: gap between building and lot line (each side, at most).

GRAIN = {
    "core": dict(lot_w=(5.5, 9.5), setback=(0, 0), bld_d=(10, 14), side_gap=(0, 0), storeys=(2, 3),
                 kinds=["shop", "shop", "shop", "shop_flats", "walkup"], street_trees=None,
                 backs=["parking", "service_yard", "bins_and_stairs", "loading", "gravel_patch"]),
    "core_side": dict(lot_w=(9, 13), setback=(2, 4.5), bld_d=(10, 13), side_gap=(1, 2.5), storeys=(2, 2),
                      kinds=["house", "double", "house", "shop_flats"], street_trees=(9, 15),
                      backs=["yard", "yard_garage", "garden", "parking"]),
    "flats": dict(lot_w=(8, 11.5), setback=(2, 4.5), bld_d=(10, 13), side_gap=(0.8, 2.2), storeys=(2, 3),
                  kinds=["double", "double", "walkup", "row", "house"], street_trees=None,
                  backs=["washline_yard", "yard_shed", "car_on_blocks", "kennel_yard", "garden", "yard_garage", "yard_garage", "scrub_yard"]),
    "flats_east": dict(lot_w=(10, 13.5), setback=(3, 5.5), bld_d=(9, 12), side_gap=(1.2, 3), storeys=(1, 2),
                       kinds=["house", "house", "double"], street_trees=None,
                       backs=["yard_shed", "scrub_yard", "car_on_blocks", "washline_yard", "pool_yard", "yard_garage"]),
    "rail": dict(lot_w=(18, 44), setback=(0, 6), bld_d=(14, 28), side_gap=(2, 6), storeys=(1, 2),
                 kinds=["shed", "warehouse", "shed", "cottage"], street_trees=None,
                 backs=["apron", "scrap", "stacked_pallets", "weeds"]),
    "rail_cottages": dict(lot_w=(7, 8.5), setback=(1.5, 2.5), bld_d=(7, 8), side_gap=(0.8, 1.2), storeys=(1, 2),
                          kinds=["cottage"], street_trees=None, backs=["washline_yard", "yard_shed", "garden"]),
    "ridge": dict(lot_w=(15, 22), setback=(6, 10), bld_d=(11, 15), side_gap=(2.5, 5), storeys=(2, 3),
                  kinds=["victorian", "victorian", "foursquare"], street_trees=(9, 14),
                  backs=["garden_garage", "woodpile_garden", "lawn_trees", "carriage_house"]),
}

# ---------------------------------------------------------------- blocks, alleys and their stories
# `at` is a point inside the block. `fronts` are the streets the long lots face; anything else is a side street.
# Alleys are drawn from street to street; `grain` overrides the district's for this block.

BLOCKS = [
    {"id": "core_nw", "at": [-51, 44], "name": "Lamplight block", "fronts": ["mill", "spring"], "layer": "L3",
     "alleys": [{"who_sees_you": "the Lamplight's kitchen staff on their breaks (Tyler at about 10:00 and 14:00), and anyone at the Wash-O-Mat's back door", "id": "lamplight_alley", "name": "Lamplight Alley", "points": [[-104, 37.5], [2, 37.5]], "width": 5, "surface": "patched_asphalt",
                 "what": "Service alley behind the north side of Mill Street: back doors, bins, the grease drum, staff smoking. Tyler's back lot opens off it."}],
     "story": "The Lamplight, the Wash-O-Mat and the Garrow Street flats back onto one alley, so whoever works Mill Street's north side meets everyone else's back door."},
    {"id": "core_ne", "at": [53, 44], "name": "Kessler's block", "fronts": ["mill", "spring"], "layer": "L3",
     "alleys": [{"who_sees_you": "Jonah, in Kessler's back room with the door open, evenings; Chloe from her stair", "id": "kessler_alley", "name": "Kessler Alley", "points": [[2, 37.5], [104, 37.5]], "width": 4.5, "surface": "patched_asphalt",
                 "what": "Continues Lamplight Alley east past Kessler's back room, where Jonah plays guitar in the evenings with the door open."}],
     "story": "Kessler's has owned half this block since the 1920s; its back is a yard of stacked lumber and the stair up to Chloe's flat."},
    {"id": "core_n2w", "at": [-51, 129], "name": "Spring Street west", "fronts": ["spring", "linden"], "layer": "L3", "grain": "core_side",
     "alleys": [{"who_sees_you": "old men in their garages on Saturday; nobody on a weekday", "id": "cherry_alley", "name": "Cherry Alley", "points": [[-104, 129], [2, 129]], "width": 4, "surface": "gravel", "what": "Garages and grape arbors behind the shopkeepers' houses. The quiet way from Garrow Street to the park side of Court."}],
     "story": "Houses of the Mill Street shopkeepers when the shops paid: two storeys, small porches, a garage on the alley."},
    {"id": "core_n2e", "at": [55, 130], "name": "Spring Street east", "fronts": ["spring", "linden"], "layer": "L3", "grain": "core_side",
     "alleys": [{"who_sees_you": "the Novaks' dog, then the Novaks", "id": "plum_alley", "name": "Plum Alley", "points": [[2, 129], ["@alder", 129]], "width": 4, "surface": "gravel", "what": "Behind the Novaks' side of Linden: boats under tarps, a fish-cleaning bench, a dog that knows everyone."}],
     "story": "The Novaks' side of Linden: rail yard foremen's houses, neat fronts and backs full of fishing gear and a boat under a tarp."},
    {"id": "pilot", "at": [-51, -60], "name": "Annex block", "fronts": ["mill", "tanner"], "layer": "L3",
     "alleys": [{"who_sees_you": "two kitchen windows, and whoever has a garage door open", "id": "the_cut", "name": "The Cut", "points": [[-51.5, -37], [-51.5, -82]], "width": 3, "surface": "cinder",
                 "what": "A garage lane one car wide between the backs of the Garrow Street and Court Street houses, from Annex Alley down to Water Alley. The Tanner Street children use it to reach Mill Street's back without walking Garrow or Court."},
                {"who_sees_you": "county staff smoking at the Annex's back door, 10:15 and 15:00; nobody after 17:00", "id": "annex_alley", "name": "Annex Alley", "points": [[-104, -37], [2, -37]], "width": 5, "surface": "patched_asphalt",
                 "what": "Behind Mill Street's south side: the Annex's back lot, the Annex dumpster, the shops' delivery doors and the bodega's bins."},
                {"who_sees_you": "whoever is hanging washing; the garages hide most of it", "id": "water_alley", "name": "Water Alley", "points": [[-104, -82], [2, -82]], "width": 4, "surface": "cinder",
                 "what": "A cinder alley behind the Tanner Street doubles: their garages and wash lines down the south side, a few garages with the doors gone, two long side yards on the north."}],
     "story": "The block where the shops' backs meet the first company houses: parking and bins along Annex Alley, then a strip of houses facing Garrow and Court, then the Tanner Street doubles with their wash lines on Water Alley."},
    {"id": "library_block", "at": [53, -60], "name": "Library block", "fronts": ["court", "pell"], "layer": "L3",
     "alleys": [{"who_sees_you": "Linda Ames from her kitchen, Ruth Okafor from her porch: the best-watched alley in town", "id": "library_lane", "name": "Library Lane", "points": [[53, -24], [53, -120]], "width": 4.5, "surface": "gravel",
                 "what": "Runs from behind the library down to Tanner Street, between the backs of the Court Street and Pell Street houses. The back way from the Flats to Mill Street that does not pass the Lamplight's window."}],
     "story": "The top of Pell is where the old families who stayed live: the Marshes, the Kesslers, the Ameses, the Okafors across the street. Their backs face each other across Library Lane."},
    {"id": "flats_w1", "at": [-51, -175], "name": "Garrow and Court, Tanner to Ash", "fronts": ["tanner", "ash"], "layer": "L3", "grain": "flats",
     "alleys": [{"who_sees_you": "wash-line talk in the mornings; Sunny's customers cutting through", "id": "coke_alley", "name": "Coke Alley", "points": [[-104, -178], [2, -178]], "width": 4, "surface": "cinder", "what": "Named for the coke ash it was surfaced with. Wash lines both sides; Sunny's customers cut through it to Court Street."}],
     "story": "Company doubles, every one built from the same plan in 1903, every one changed since: siding, porches enclosed, a second door knocked through."},
    {"id": "flats_e1", "at": [53, -175], "name": "Court and Pell, Tanner to Ash", "fronts": ["tanner", "ash"], "layer": "L3", "grain": "flats",
     "alleys": [{"who_sees_you": "the deputy, whose cruiser is parked in it", "id": "slag_alley", "name": "Slag Alley", "points": [[2, -175], [104, -175]], "width": 4, "surface": "cinder", "what": "Behind May Vang's and the deputy's: the one alley where people watch who goes by, because the deputy parks his cruiser in it."}],
     "story": "May Vang's house and the deputy's are on the Court Street end; the rest are rented from Vic Darrow."},
    {"id": "flats_w2", "at": [-51, -280], "name": "School block", "fronts": ["ash", "furnace"], "layer": "L3", "grain": "flats",
     "alleys": [],
     "story": "The school takes the middle of the block. The houses either side of it look onto the yard fence."},
    {"id": "flats_e2", "at": [53, -280], "name": "Court and Pell, Ash to Furnace", "fronts": ["ash", "furnace"], "layer": "L3", "grain": "flats",
     "alleys": [{"who_sees_you": "almost nobody: half the houses are gone", "id": "ember_alley", "name": "Ember Alley", "points": [[2, -283], [104, -283]], "width": 4, "surface": "dirt", "what": "Dirt, rutted, grass down the middle. The empty lots on Furnace Street open straight onto it."}],
     "story": "Loss starts here: the east end of Furnace Street is empty lots in a row."},
    {"id": "east_1", "at": [167, -63], "name": "Pell and Lowell, Mill to Tanner", "fronts": ["mill_east", "tanner_east"], "layer": "L5", "grain": "flats_east",
     "alleys": [{"id": "turnpike_alley", "name": "Turnpike Alley", "points": [["@pell", -70], ["@lowell", -64]], "width": 4, "surface": "gravel",
                 "what": "On the line of the old turnpike's back hedge. Mill Street's last shops and oldest houses have long yards down to it; the Tanner Street houses back onto it from the other side.",
                 "who_sees_you": "Halloran's old stockroom window, boarded; two dogs"}],
     "story": "The 1920s addition, set out from a different stake. Mill Street's last shops back onto Turnpike Alley; below that the houses were never finished being sold."},
    {"id": "east_2", "at": [167, -183], "name": "Pell and Lowell, Tanner to Ash", "fronts": ["tanner_east", "ash_east"], "layer": "L5", "grain": "flats_east",
     "alleys": [{"who_sees_you": "Dot Hanrahan, who misses nothing", "id": "tenth_alley", "name": "Tenth Alley", "points": [["@pell", -183], ["@lowell", -180]], "width": 4, "surface": "dirt", "what": "Two ruts and a grass strip. Dot Hanrahan's wash line is the only thing on it that moves."}],
     "story": "Half gone. Dot Hanrahan's and Brandon Pike's houses on Ash, neighbours on both sides demolished."},
    {"id": "east_3", "at": [167, -288], "name": "Pell and Lowell, Ash to Furnace", "fronts": ["ash_east", "furnace_east"], "layer": "L5", "grain": "flats_east",
     "alleys": [{"who_sees_you": "nobody; kids at night", "id": "eleventh_alley", "name": "Eleventh Alley", "points": [["@pell", -288], ["@lowell", -284]], "width": 4, "surface": "dirt", "what": "Hardly an alley any more: a path through scrub between kerbs that never had houses. Where kids go to drink."}],
     "story": "The emptiest block in town: kerbs, hydrants, front steps to nothing. Three houses still lived in, two of them side by side."},
    {"id": "orchard_low", "at": [178, 30], "name": "Mill Street east and Orchard", "fronts": ["mill_east", "orchard"], "layer": "L1", "grain": "core_side",
     "alleys": [{"who_sees_you": "nobody: the way out of town that is not watched", "id": "halloran_alley", "name": "Halloran Alley", "points": [[104, 28], [170, 32], [236, 34], ["@hill_lane", 60]], "width": 4, "surface": "gravel", "what": "Bends with the old turnpike's back line. Behind Halloran's dead five and dime and up to Kraus Lane: the way out of town nobody watches."}],
     "story": "Where the turnpike came into town before there was a town: the oldest houses, at odd angles to the shops."},
    {"id": "orchard_hill", "at": [190, 120], "name": "Orchard and Laurel", "fronts": ["orchard", "laurel"], "layer": "L4", "grain": "ridge",
     "alleys": [{"who_sees_you": "gardeners over hedges in daylight", "id": "orchard_lane", "name": "Orchard Lane", "points": [["@alder", 118], [160, 124], [214, 130], ["@hill_lane", 140]], "width": 3.5, "surface": "gravel",
                 "what": "Carriage lane between the big houses: garages that were stables, woodpiles, compost."}],
     "story": "The managers' houses, each built to outdo the last, on the slope where the Harlans' orchard was. Two apple trees are left."},
    {"id": "laurel_top", "at": [172, 236], "name": "Laurel and Ridge", "fronts": ["laurel", "ridge"], "layer": "L4", "grain": "ridge",
     "alleys": [{"who_sees_you": "nobody; the hedges are eight feet high", "id": "laurel_lane", "name": "Laurel Lane", "points": [["@alder", 236], [170, 238], [215, 242], ["@hill_lane", 230]], "width": 3.5, "surface": "gravel", "what": "Carriage lane under the bank of Ridge Avenue. It crosses the foot of the Voss terraces, where the old garden steps climb to the overlook."}],
     "story": "The top of the hill: Harlan House's neighbours, one of them boarded up."},
    {"id": "depot_north", "at": [-165, 190], "name": "Below the church", "fronts": ["garrow", "depot"], "layer": "L2", "grain": "rail",
     "alleys": [{"id": "sexton_lane", "name": "Sexton's Lane", "points": [[-144, 156], [-146, 200], [-150, 236]], "width": 3.5, "surface": "dirt",
                 "what": "A dirt lane behind the Garrow Street cottages, from Voss's back fence up to the bypass bank. The sexton kept his mower in a shed on it.",
                 "who_sees_you": "nobody on the west side: it is the back of a body shop's yard"}],
     "story": "The last cottages on Garrow before the church, with a body shop and a roofer's yard behind them on Depot Road. The bypass bank cuts off the top."},
    {"id": "rail_1", "at": [-161, -61], "name": "Freight block", "fronts": ["depot", "garrow"], "layer": "L2", "grain": "rail",
     "alleys": [{"id": "cinder_lane_1", "name": "Cinder Lane", "points": [[-146, -44], ["@tanner", -146]], "width": 3.5, "surface": "cinder",
                 "what": "A dead-end lane off Tanner Street behind the Garrow cottages, ending at the Rialto's fire exit. The freight sheds' back fence is its other side.",
                 "who_sees_you": "the Tri-County night man, if he is out for a smoke"}], "story": "Tri-County's sheds face the tracks; the Rialto's blank back faces Mill Street, and the cottages turn theirs to all of it. Nobody planned this block: the grid met Depot Road and gave up."},
    {"id": "rail_2", "at": [-171, -177], "name": "Below the freight block", "fronts": ["depot", "garrow"], "layer": "L2", "grain": "rail",
     "alleys": [{"id": "cinder_lane_2", "name": "Cinder Lane", "points": [["@tanner", -146], ["@ash", -146]], "width": 3.5, "surface": "cinder",
                 "what": "Cinder Lane carries on between the cottages' back gates and the towing yard's fence. The cottage children's street.",
                 "who_sees_you": "every cottage kitchen window, and the towing yard's dog"}], "story": "A plumbing supply gone bust, a towing yard, and a triangle of ground where Ash Street meets Depot Road at the wrong angle."},
    {"id": "rail_3", "at": [-170, -270], "name": "Furnace Street west", "fronts": ["depot", "garrow", "furnace"], "layer": "L2", "grain": "rail",
     "alleys": [{"id": "cinder_lane_3", "name": "Cinder Lane", "points": [["@ash", -146], ["@furnace", -150]], "width": 3.5, "surface": "cinder",
                 "what": "The last stretch of Cinder Lane, down to Furnace Street: Pruitt's overflow wrecks along one side.",
                 "who_sees_you": "nobody after dark; Pruitt's has no lights"}], "story": "Furnace Street was pushed through to Depot Road for the coal trucks. A row of cottages on Garrow, a scrapyard's overflow, the Pruitt bungalow by the salvage gate."},
    {"id": "park_block", "at": [-85, 225], "name": "Round the park", "fronts": ["garrow", "alder", "ridge", "linden"], "layer": "L4", "grain": "ridge",
     "alleys": [], "story": "The park is the middle; houses face it from Garrow and Alder and look down on it from Ridge Avenue."},
]

# ---------------------------------------------------------------- the rail edge and other land without a grid
# Parcels west of Garrow are not cut into regular lots. Each is one owner's ground, named, with its use.

PARCELS = [
    {"id": "bar_lot", "near": [-197, 20], "owner": "Hank Sorensen", "use": "the Millrace and its gravel lot behind, where the yard men park", "layer": "L2"},
    {"id": "depot_cottages", "near": [-205, 180], "owner": "four owners", "use": "the oldest workers' cottages in town, a row of five set to Depot Road's angle", "grain": "rail_cottages", "layer": "L2"},
]

# Lots that are empty on purpose (Step 8). Loss clusters: the south-east first, Mill Street's teeth, then here and there.
VACANCY = {
    "core": 0.10, "core_side": 0.05, "flats": 0.12, "flats_east": 0.55, "rail": 0.35, "rail_cottages": 0.2, "ridge": 0.03,
}
# Extra loss by distance from the middle of town toward the south-east corner.
LOSS_CENTRE = (230, -338)
LOSS_RADIUS = 200


def _rng(*key):
    import zlib
    return random.Random(zlib.crc32(repr((SEED,) + tuple(key)).encode()))   # stable across runs, unlike hash()


# ---------------------------------------------------------------- small geometry


def _pts(g):
    if g.is_empty:
        return []
    if isinstance(g, MultiPolygon):
        return list(g.geoms)
    if g.geom_type == "GeometryCollection":
        return [q for q in g.geoms if q.geom_type == "Polygon"]
    return [g]


def _seg_dist(px, pz, ax, az, bx, bz):
    """Distance and parameter of points (arrays) to segment ab."""
    dx, dz = bx - ax, bz - az
    L2 = dx * dx + dz * dz
    t = np.clip(((px - ax) * dx + (pz - az) * dz) / L2, 0, 1)
    qx, qz = ax + t * dx, az + t * dz
    return np.hypot(px - qx, pz - qz), t


def _edge_frame(coords, px, pz):
    """For a polyline edge: distance from each point, arclength of the foot, and whether the foot is inside the ends."""
    best_d = np.full(px.shape, np.inf)
    best_s = np.zeros(px.shape)
    inside = np.zeros(px.shape, bool)
    s0 = 0.0
    n = len(coords) - 1
    for i in range(n):
        (ax, az), (bx, bz) = coords[i], coords[i + 1]
        L = math.hypot(bx - ax, bz - az)
        if L < 1e-6:
            continue
        d, t = _seg_dist(px, pz, ax, az, bx, bz)
        # foot strictly inside the segment, or at an interior joint
        raw = ((px - ax) * (bx - ax) + (pz - az) * (bz - az)) / (L * L)
        ok = (raw >= (-0.02 if i > 0 else 0.0)) & (raw <= (1.02 if i < n - 1 else 1.0))
        better = d < best_d
        best_d = np.where(better, d, best_d)
        best_s = np.where(better, s0 + t * L, best_s)
        inside = np.where(better, ok, inside)
        s0 += L
    return best_d, best_s, inside, s0


# ---------------------------------------------------------------- building the plan


class Backs:
    def __init__(self, T, geo, areas):
        self.T = T
        self.geo = geo
        self.areas = areas
        self.problems = []
        self.streets = {s["id"]: s for s in T["STREETS"]}
        self.street_polys = {sid: T["street_poly"](s) for sid, s in self.streets.items()}
        self.alleys = []
        self.lots = []
        self.trees = []
        self.ground = []
        self.links = []

    # -- alleys
    def resolve_point(self, q):
        if isinstance(q[0], str):
            s = self.streets[q[0][1:]]
            return [round(c, 3) for c in self.T["axis_point"](s, q[1])[0]]
        return q

    def make_alleys(self):
        for b in BLOCKS:
            for a in b["alleys"]:
                a = dict(a)
                a["points"] = [self.resolve_point(q) for q in a["points"]]
                a["block"] = b["id"]
                a["layer"] = b.get("layer", "L3")
                self.alleys.append(a)
        self.alley_polys = {a["id"]: LineString(a["points"]).buffer(a["width"] / 2, cap_style=2) for a in self.alleys}

    # -- town land
    def land(self):
        T = self.T
        town = Polygon([[-460, 262], [-240, 262], [-152, 244], [-140, 275], [-126, 322], [-97, 322], [-96, 300], [-68, 303], [-64, 331], [16, 339], [24, 341], [84, 334], [92, 327],
                        [120, 327], [138, 329], [196, 319], [238, 303], [252, 276],
                        [276, 200], [276, -345], [-98, -336], [-232, -330], [-300, -312], [-460, -120]])
        rail = T["LineString"](T["RAILWAY"]["points"])
        OUT = tuple(k for k in T["OUTER_KINDS"] if k not in ("tracks", "overpass"))
        outer = [a["id"] for a in T["AREAS"] if a["kind"] in OUT]
        cut = unary_union([self.areas[k] for k in outer])
        emb = T["LineString"](T["ROUTE9"]["points"]).buffer(T["ROUTE9"]["width"] / 2 + 4, cap_style=2).intersection(box(-400, 228, 400, 500))
        town = town.difference(cut).difference(emb).buffer(0)
        self.town = town
        streets = unary_union(list(self.street_polys.values()))
        alleys = unary_union(list(self.alley_polys.values())) if self.alley_polys else Polygon()
        inner = [a for a in T["AREAS"] if a["kind"] not in T["OUTER_KINDS"]]
        named = unary_union([self.areas[a["id"]] for a in inner])
        tracks = self.areas["mainline"]
        self.named_inside = named.intersection(town)
        land = town.difference(streets).difference(alleys).difference(named).difference(tracks)
        self.streets_u, self.alleys_u, self.named_u = streets, alleys, named
        pieces = []
        k = 0
        for p in _pts(land):
            if p.area <= 1:
                continue
            c = p.representative_point()
            near = rail.interpolate(rail.project(c))
            if c.x < near.x and c.y < 176:
                # between the tracks and the river everything is the works' ground: no lots (reading.md, "The gaps")
                k += 1
                aid = "works_ground_%d" % k
                north = c.y > 60
                T["AREAS"].append({"id": aid, "name": "Wood yard margin" if north else "Mill ground by the tracks", "district": "rail", "kind": "industrial_margin",
                                   "outline": [[round(x, 2), round(z, 2)] for x, z in list(p.simplify(0.5).exterior.coords)[:-1]], "walkable": True, "layer": "L2",
                                   "why": "Cinder and ballast between the mill's buildings and the railway fence: the mill's own ground, where the sidings ran.",
                                   "contents": ["cinder, ballast and old sleepers", "birch and sumac along the fence", "a rail or two still down"]})
                self.areas[aid] = p
                self.named_u = self.named_u.union(p)
                continue
            pieces.append(p)
        return pieces

    def block_of(self, piece):
        if not hasattr(self, "faces"):
            from shapely.ops import polygonize
            lines = unary_union([self.T["line_of"](s) for s in self.streets.values()])
            self.faces = []
            for f in polygonize(lines):
                spec = next((b for b in BLOCKS if f.contains(Point(b["at"]))), None)
                self.faces.append((f, spec))
        c = piece.representative_point()
        for f, spec in self.faces:
            if f.contains(c) and spec is not None:
                return spec
        # ground the streets do not close round (the bypass cut the top off): the block whose marker is in or beside the piece
        near = piece.buffer(25)
        for spec in BLOCKS:
            if near.contains(Point(spec["at"])):
                return spec
        return None

    def district_of(self, pt):
        for d in self.T["DISTRICTS"]:
            if Polygon(d["outline"]).contains(Point(pt)):
                return d["id"]
        return "rail"

    # -- edges of a piece
    def piece_edges(self, piece):
        ring = list(piece.exterior.coords)
        labels = []
        for a, b in zip(ring, ring[1:]):
            m = Point((a[0] + b[0]) / 2, (a[1] + b[1]) / 2)
            lab = None
            for sid, sp in self.street_polys.items():
                if sp.distance(m) < 0.3:
                    lab = ("street", sid)
                    break
            if lab is None:
                for aid, ap in self.alley_polys.items():
                    if ap.distance(m) < 0.3:
                        lab = ("alley", aid)
                        break
            labels.append(lab)
        # merge runs, handling wrap-around
        n = len(labels)
        if n == 0:
            return []
        start = 0
        for i in range(n):
            if labels[i] != labels[i - 1]:
                start = i
                break
        edges = []
        cur, pts = None, []
        for k in range(n):
            i = (start + k) % n
            if labels[i] != cur:
                if cur is not None and len(pts) > 1:
                    edges.append((cur, pts))
                cur, pts = labels[i], [ring[i]]
            pts.append(ring[i + 1])
        if cur is not None and len(pts) > 1:
            edges.append((cur, pts))
        return [(lab, pts) for lab, pts in edges if lab is not None and LineString(pts).length > 3]

    # -- lots
    def split_piece(self, piece, block, pidx):
        T = self.T
        rng = _rng("piece", pidx, round(piece.centroid.x), round(piece.centroid.y))
        minx, minz, maxx, maxz = piece.bounds
        xs = np.arange(minx + CELL / 2, maxx, CELL)
        zs = np.arange(minz + CELL / 2, maxz, CELL)
        if len(xs) == 0 or len(zs) == 0:
            return
        PX, PZ = np.meshgrid(xs, zs)
        from shapely import contains_xy
        mask = contains_xy(piece, PX, PZ)
        px, pz = PX[mask], PZ[mask]
        if px.size == 0:
            return
        owner = np.full(px.shape, -1)
        edges = self.piece_edges(piece)
        fronts = set(block["fronts"]) if block else {"depot", "mill_west"}
        dist_c = block.get("grain") if block else None
        lots = []

        def claim(sel, lot):
            idx = len(lots)
            lots.append(lot)
            owner[sel & (owner < 0)] = idx

        frames = []
        for lab, coords in edges:
            d, s, inside, L = _edge_frame(coords, px, pz)
            frames.append((lab, coords, d, s, inside, L))
        # 1. named places claim their lots
        for p in T["P"]:
            g = self.geo[p["id"]]
            if not g["rect"]:
                continue
            fp = Polygon(g["rect"])
            if not fp.intersects(piece.buffer(0.5)):
                continue
            # the stretch of its street that the building actually stands on: a long piece can meet the same street more than once
            cands = sorted([f for f in frames if f[0] == ("street", p["street"])], key=lambda f: LineString(f[1]).distance(fp))
            for lab, coords, d, s, inside, L in cands[:1]:
                ln = LineString(coords)
                ts = [ln.project(Point(c)) for c in g["rect"]]
                t0, t1 = min(ts), max(ts)
                gap = rng.uniform(0.3, 1.5)
                depth = p["depth"] + p.get("yard", rng.uniform(8, 16))
                sel = inside & (s >= t0 - gap) & (s <= t1 + gap) & (d <= depth + 2.5)
                claim(sel, {"place": p["id"], "street": p["street"], "edge": coords, "t": (t0 - gap, t1 + gap), "kind": "named"})
                break
        # 2. fronts, 3. side streets, 4. alleys
        order = []
        for k, (lab, coords, d, s, inside, L) in enumerate(frames):
            if lab[0] == "street":
                rank = 0 if (lab[1] in fronts or not fronts) else 1
            else:
                rank = 2
            order.append((rank, k))
        for rank in (0, 1, 2):
            ks = [k for r, k in order if r == rank]
            if not ks:
                continue
            free = owner < 0
            # nearest edge of this rank, among those whose strip contains the cell
            D = np.stack([np.where(frames[k][4], frames[k][2], np.inf) for k in ks])
            pick = np.argmin(D, axis=0)
            ok = np.isfinite(D.min(axis=0)) & free
            for j, k in enumerate(ks):
                lab, coords, d, s, inside, L = frames[k]
                sel = ok & (pick == j)
                if not sel.any():
                    continue
                self.cut_edge(lab, coords, s, sel, owner, lots, block, rank, rng, claim)
        # 5. leftovers join the nearest owned cell's lot
        if (owner < 0).any() and (owner >= 0).any():
            o = np.where(owner >= 0)[0]
            l = np.where(owner < 0)[0]
            for chunk in np.array_split(l, max(1, len(l) // 2000 + 1)):
                dd = (px[chunk, None] - px[None, o]) ** 2 + (pz[chunk, None] - pz[None, o]) ** 2
                owner[chunk] = owner[o[np.argmin(dd, axis=1)]]
        if (owner < 0).all():
            lots.append({"kind": "leftover", "edge": None, "street": None, "t": (0, 0), "grain": "rail",
                         "story": "a triangle of leftover ground where two batches of streets met"})
            owner[:] = 0
        made = []
        for i, lot in enumerate(lots):
            sel = owner == i
            if not sel.any():
                continue
            poly = self.cells_to_poly(px[sel], pz[sel], piece)
            if poly is None or poly.area < 6:
                continue
            lot["poly"] = poly
            lot["block"] = block["id"] if block else None
            lot["piece"] = pidx
            made.append(lot)
        # slivers too small to build on join the neighbour they share most boundary with (a side yard, not a lot)
        changed = True
        while changed and len(made) > 1:
            changed = False
            for l in sorted(made, key=lambda q: q["poly"].area):
                if l["poly"].area >= 70 or l["kind"] == "named":
                    continue
                best, blen = None, 0.0
                for m in made:
                    if m is l:
                        continue
                    shared = m["poly"].buffer(0.3).intersection(l["poly"].boundary).length
                    if shared > blen:
                        best, blen = m, shared
                if best is None or blen < 1.0:
                    continue
                merged = unary_union([best["poly"], l["poly"]]).buffer(0.05).buffer(-0.05)
                best["poly"] = merged if merged.geom_type == "Polygon" else max(_pts(merged), key=lambda q: q.area)
                made.remove(l)
                changed = True
                break
        # whatever the raster missed joins the lot it shares most boundary with, so no ground is left unowned
        if made:
            rest = piece.buffer(0).difference(unary_union([l["poly"].buffer(0) for l in made]).buffer(0.3, join_style=2).buffer(0))
            for part in _pts(rest):
                if part.area < 4 or part.area / max(part.length, 1e-6) < 0.4:
                    continue          # hairline cracks between lots are fence lines, not ground
                best, blen = None, 0.0
                for l in made:
                    shared = l["poly"].buffer(0.5).intersection(part.boundary).length
                    if shared > blen:
                        best, blen = l, shared
                if best is not None:
                    merged = unary_union([best["poly"], part.buffer(0.32, join_style=2).intersection(piece)]).buffer(0.05).buffer(-0.05)
                    best["poly"] = max(_pts(merged), key=lambda q: q.area) if merged.geom_type != "Polygon" else merged
        self.lots.extend(made)

    def cut_edge(self, lab, coords, s, sel, owner, lots, block, rank, rng, claim):
        """Cut one edge's strip into lots of the district's width, around the lots already claimed."""
        ss = s[sel]
        lo, hi = float(ss.min()), float(ss.max())
        mid = LineString(coords).interpolate((lo + hi) / 2)
        dist = self.grain_for(block, lab, (mid.x, mid.y))
        g = GRAIN[dist]
        if lab[0] == "alley":
            wmin, wmax = 6, 12
        else:
            wmin, wmax = g["lot_w"]
        span = hi - lo
        cuts = [lo]
        t = lo
        while hi - t > wmax:
            t += rng.uniform(wmin, wmax)
            if hi - t < wmin:
                break
            cuts.append(t)
        cuts.append(hi + 0.01)
        for a, b in zip(cuts, cuts[1:]):
            part = sel & (s >= a) & (s < b)
            if part.any():
                claim(part, {"street": lab[1] if lab[0] == "street" else None, "alley": lab[1] if lab[0] == "alley" else None,
                             "edge": coords, "t": (a, b), "kind": "front" if rank == 0 else ("side" if rank == 1 else "alley"),
                             "grain": dist})

    def grain_for(self, block, lab, pt):
        d = self.district_of(pt)
        if lab[0] == "street" and lab[1] in ("mill", "mill_west") and d == "core":
            return "core"
        if block and block.get("grain") == "rail" and lab[0] == "street" and lab[1] == "garrow":
            return "rail_cottages"      # the grid's last row of houses, backing onto the freight sheds
        if block and block.get("grain"):
            return block["grain"]
        if d == "core":
            return "core" if lab[0] == "street" and lab[1] == "mill" else "core_side"
        if d == "flats" and pt[0] > 104:
            return "flats_east"
        return d

    def cells_to_poly(self, xs, zs, piece):
        h = CELL / 2
        boxes = []
        # row runs
        order = np.lexsort((xs, zs))
        xs, zs = xs[order], zs[order]
        i = 0
        n = len(xs)
        while i < n:
            j = i
            while j + 1 < n and zs[j + 1] == zs[i] and abs(xs[j + 1] - xs[j] - CELL) < 1e-6:
                j += 1
            boxes.append(box(xs[i] - h, zs[i] - h, xs[j] + h, zs[i] + h))
            i = j + 1
        g = unary_union(boxes).buffer(0.01).buffer(-0.01).simplify(0.35)
        g = g.intersection(piece)
        parts = _pts(g)
        if not parts:
            return None
        return max(parts, key=lambda q: q.area)


def build(T, geo, areas):
    B = Backs(T, geo, areas)
    B.make_alleys()
    pieces = B.land()
    for i, piece in enumerate(pieces):
        B.split_piece(piece, B.block_of(piece), i)
    import plan_fill
    return plan_fill.finish(B)


_LINKS = []
_ALLEY_NAMES = {a["id"]: a["name"] for b in BLOCKS for a in b["alleys"]}


def walk_links():
    return _LINKS
