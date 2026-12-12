"""Fills the lots made by plan_backs: buildings, backs, gaps, fences, trees, ground, walk links, views and checks.

Each lot's contents follow from who is in front (the district's grain and the lot's kind), never from scatter.
"""
import math

import numpy as np
from shapely.geometry import LineString, Point, Polygon, box
from shapely.ops import unary_union

import plan_backs as PB

# What stood on an empty lot, by grain. Loss leaves evidence (Step 8).
WAS = {
    "core": ["a shop, burned in 1994; the neighbour's painted side wall is exposed", "a shoe shop, pulled down after the roof went", "a bank's drive-through, never used"],
    "core_side": ["a house, demolished by the county"],
    "flats": ["a company double, demolished; the front steps are still there", "a walk-up, condemned and pulled down", "a double that burned"],
    "flats_east": ["a house, demolished; steps to nothing", "a house, foundations in the grass", "a house that was never finished being sold"],
    "rail": ["a feed store", "a coal dealer's shed", "a garage"],
    "rail_cottages": ["a cottage that burned"],
    "ridge": ["a carriage house, collapsed"],
}
VACANT_USE = {
    "core": ["gap_parking", "gap_fenced"],
    "core_side": ["grass_lot"],
    "flats": ["grass_lot", "rubble_lot", "side_garden"],
    "flats_east": ["grass_lot", "foundation_lot", "steps_to_nothing", "scrub_lot"],
    "rail": ["weeds_lot", "rubble_lot", "parked_trailers"],
    "rail_cottages": ["scrub_lot"],
    "ridge": ["overgrown_lot"],
}
FENCE = {"core": "brick_wall", "core_side": "board", "flats": "chain_link", "flats_east": "chain_link", "rail": "chain_link_wire",
         "rail_cottages": "picket", "ridge": "hedge"}
# Street trees by street: spacing range in metres, or None. Planted trees follow money and age.
STREET_TREES = {"ridge": (9, 14), "laurel": (9, 14), "orchard": (10, 15), "linden": (9, 13), "alder": (10, 14), "spring": (11, 16),
                "court": "court_pits"}
TREE_KIND = {"ridge": "maple", "laurel": "oak", "orchard": "maple", "linden": "maple", "alder": "maple", "spring": "linden_tree"}


class Fill:
    def __init__(self, B):
        self.B = B
        self.T = B.T
        self.items = []
        self.trees = []
        self.ground = []
        self.links = []
        self.views = []

    # -- a lot's local frame: u along the front, v into the lot
    def frame(self, lot):
        poly = lot["poly"]
        if not lot.get("edge"):
            c = poly.centroid
            return (c.x, c.y), (1.0, 0.0), (0.0, 1.0), 0, 0
        L = LineString(lot["edge"])
        t0, t1 = lot["t"]
        t0 = max(0.0, t0)
        t1 = min(L.length, t1)
        a = L.interpolate(t0)
        b = L.interpolate(t1)
        tx, tz = b.x - a.x, b.y - a.y
        n = math.hypot(tx, tz) or 1.0
        tx, tz = tx / n, tz / n
        nx, nz = -tz, tx
        c = poly.centroid
        if (c.x - a.x) * nx + (c.y - a.y) * nz < 0:
            nx, nz = -nx, -nz
        # project the lot onto the frame to get its width and depth
        us, vs = [], []
        for x, z in poly.exterior.coords:
            us.append((x - a.x) * tx + (z - a.y) * tz)
            vs.append((x - a.x) * nx + (z - a.y) * nz)
        # move the origin to the lot's own front-left corner, so a lot that sits behind another still fills from its own front
        u0, v0 = min(us), max(0.0, min(vs))
        o = (a.x + tx * u0 + nx * v0, a.y + tz * u0 + nz * v0)
        return o, (tx, tz), (nx, nz), max(us) - min(us), max(vs) - v0

    def rect(self, o, t, n, u0, u1, v0, v1):
        def P(u, v):
            return (o[0] + t[0] * u + n[0] * v, o[1] + t[1] * u + n[1] * v)
        return Polygon([P(u0, v0), P(u1, v0), P(u1, v1), P(u0, v1)])

    def add(self, lot, kind, geom, **kw):
        g = geom.intersection(lot["poly"]) if geom.geom_type != "Point" else geom
        if g.is_empty or (g.geom_type in ("Polygon", "MultiPolygon") and g.area < 0.5):
            return None
        it = {"kind": kind, "geom": g, "lot": lot["id"]}
        it.update(kw)
        lot.setdefault("items", []).append(it)
        self.items.append(it)
        return it

    def tree(self, x, z, kind, size, why, lot=None):
        self.trees.append({"x": round(x, 1), "z": round(z, 1), "kind": kind, "size": size, "why": why, "lot": lot})

    # -- the lots
    def fill_lots(self):
        B = self.B
        places = {p["id"]: p for p in self.T["P"]}
        # a few lots per block keep one big survivor tree
        for i, lot in enumerate(B.lots):
            lot["id"] = "lot_%03d" % i
        for i, lot in enumerate(B.lots):
            rng = PB._rng("lot", i)
            grain = lot.get("grain") or ("core" if lot["kind"] == "named" and places[lot["place"]]["district"] == "core" else None)
            if not grain:
                c = lot["poly"].centroid
                grain = B.grain_for(None, ("street", lot.get("street") or ""), (c.x, c.y))
            lot["grain"] = grain
            o, t, n, w, depth = self.frame(lot)
            lot["width"] = round(w, 1)
            lot["depth"] = round(depth, 1)
            lot["fence"] = FENCE.get(grain, "chain_link")
            g = PB.GRAIN[grain]
            c = lot["poly"].centroid
            # empty on purpose?
            vac = PB.VACANCY.get(grain, 0.1)
            dd = math.dist((c.x, c.y), PB.LOSS_CENTRE)
            if grain in ("flats", "flats_east"):
                vac = vac + (0.85 - vac) * max(0.0, 1 - dd / PB.LOSS_RADIUS)
            if lot["kind"] == "named":
                lot["vacant"] = False
            elif lot["kind"] == "alley":
                lot["vacant"] = rng.random() < 0.5
            else:
                lot["vacant"] = rng.random() < vac
            if lot["kind"] == "named":
                p = places[lot["place"]]
                fp = Polygon(self.B.geo[p["id"]]["rect"])
                lot["building"] = {"place": p["id"], "kind": p.get("home") or p.get("interior") or "named", "storeys": p.get("storeys", 2),
                                   "footprint": fp}
                rear = max((x - o[0]) * n[0] + (z - o[1]) * n[1] for x, z in fp.exterior.coords)
                lot["back"] = self.back_kind(lot, grain, rng, p)
                self.fill_back(lot, o, t, n, w, depth, rear, rng)
                continue
            if lot["kind"] == "alley":
                # lots that only reach an alley: garages, sheds, gardens
                # measured in Johnsonburg: about one alley lot in five carries a small house facing the alley
                use = rng.choice(["garage_row", "garden_plot", "shed_yard", "parking_pad", "alley_house"])
                lot["back"] = use
                lot["use"] = use
                self.fill_alley_lot(lot, o, t, n, w, depth, rng)
                continue
            if depth < 9 or w < 3.2:
                # too shallow or narrow to build on: a verge or a side strip, owned by the borough or the neighbour
                lot["vacant"] = True
                lot["kind"] = "verge"
                lot["use"] = "verge"
                lot["was"] = "never built on: a strip left between the street and what is behind it"
                self.fill_vacant(lot, o, t, n, w, depth, rng, "grass_lot")
                continue
            if lot["vacant"]:
                use = rng.choice(VACANT_USE.get(grain, ["grass_lot"]))
                lot["use"] = use
                lot["was"] = rng.choice(WAS.get(grain, ["a building"]))
                self.fill_vacant(lot, o, t, n, w, depth, rng, use)
                continue
            # a building at the front
            sb = rng.uniform(*g["setback"])
            gap = min(rng.uniform(*g["side_gap"]), max(0.0, (w - 4) / 2))
            bd = min(rng.uniform(*g["bld_d"]), max(4.0, depth - sb - 2))
            if grain == "rail":
                bw = min(w - 2 * gap, rng.uniform(14, 40))
                u0 = rng.uniform(gap, max(gap, w - gap - bw))
            else:
                u0, bw = gap, w - 2 * gap
            kind = rng.choice(g["kinds"])
            fp = self.rect(o, t, n, u0, u0 + bw, sb, sb + bd).intersection(lot["poly"])
            if fp.is_empty or fp.area < 12:
                lot["vacant"] = True
                lot["use"] = "grass_lot"
                lot["was"] = "nothing: too small to build on"
                self.fill_vacant(lot, o, t, n, w, depth, rng, "grass_lot")
                continue
            if fp.geom_type != "Polygon":
                fp = max(fp.geoms, key=lambda q: q.area)
            st = rng.randint(*g["storeys"])
            lot["building"] = {"kind": kind, "storeys": st, "footprint": fp, "setback": round(sb, 1)}
            lot["back"] = self.back_kind(lot, grain, rng, None)
            self.fill_back(lot, o, t, n, w, depth, sb + bd, rng)

    def back_kind(self, lot, grain, rng, place):
        g = PB.GRAIN[grain]
        if place and place.get("interior") in ("diner",):
            return "service_yard"
        if place and place.get("kind") == "building" and grain == "core":
            return rng.choice(["service_yard", "bins_and_stairs", "parking"])
        return rng.choice(g["backs"])

    def touches_alley(self, lot):
        return lot["poly"].buffer(0.6).intersects(self.B.alleys_u)

    def fill_back(self, lot, o, t, n, w, depth, rear, rng):
        """Items behind the building, from the back fence forward, so the yard reads from the alley."""
        back = lot["back"]
        yard = depth - rear
        if yard < 2:
            return
        alley = self.touches_alley(lot)
        v_end = depth - 0.4
        u_mid = w / 2

        def R(u0, u1, v0, v1):
            return self.rect(o, t, n, u0, u1, v0, v1)

        def P(u, v):
            return Point(o[0] + t[0] * u + n[0] * v, o[1] + t[1] * u + n[1] * v)

        v = v_end
        if back in ("yard_garage", "garden_garage", "carriage_house") and yard > 8 and w > 3.4:
            gw = min(w - 0.8, rng.choice([3.4, 3.6, 6.2, 6.6]) if back == "yard_garage" else rng.uniform(6, 8))
            gd = rng.uniform(5.8, 7.0)
            u0 = rng.choice([0.4, max(0.4, w - gw - 0.4)])
            self.add(lot, "garage" if back != "carriage_house" else "carriage_house", R(u0, u0 + gw, v - gd, v),
                     door="alley" if alley else "yard", state=rng.choice(["ok", "ok", "door gone", "roof sagging"]))
            v -= gd + 1.0
        elif back in ("yard_shed", "woodpile_garden", "washline_yard", "kennel_yard", "car_on_blocks", "scrub_yard", "garden", "pool_yard",
                      "lawn_trees") and yard > 6 and w > 3:
            sw = min(w - 1, rng.uniform(2.2, 3.2))
            u0 = rng.choice([0.4, max(0.4, w - sw - 0.4)])
            self.add(lot, "shed", R(u0, u0 + sw, v - rng.uniform(2.0, 3.0), v), state=rng.choice(["ok", "leaning", "tarp roof"]))
            v -= 3.6
        if lot["grain"] in ("core",):
            if back in ("parking", "service_yard"):
                cars = int(max(0, (yard - 3) // 5.5))
                for k in range(min(cars, 3)):
                    if w > 2.6:
                        self.add(lot, "parked_car", R(u_mid - 1.0, u_mid + 1.0, rear + 1.5 + k * 5.5, rear + 6 + k * 5.5))
                self.add(lot, "bins", R(0.3, min(w - 0.3, 2.6), rear + 0.4, rear + 1.6))
                if back == "service_yard":
                    self.add(lot, "grease_drum", P(min(w - 0.8, 1.2), rear + 2.4))
            elif back == "bins_and_stairs":
                self.add(lot, "outside_stair", R(max(0.3, w - 1.5), w - 0.3, rear, rear + 5.5))
                self.add(lot, "bins", R(0.3, min(w - 0.3, 2.6), rear + 0.4, rear + 1.6))
                if yard > 8:
                    self.add(lot, "gravel_patch", R(0.3, w - 0.3, rear + 6, min(v, rear + 14)))
            elif back == "loading":
                self.add(lot, "loading_dock", R(0.3, w - 0.3, rear, rear + 3))
            elif back == "gravel_patch":
                self.add(lot, "gravel_patch", R(0.3, w - 0.3, rear + 1, v))
        elif lot["grain"] in ("rail",):
            self.add(lot, "apron" if back == "apron" else ("scrap_pile" if back == "scrap" else ("pallets" if back == "stacked_pallets" else "weeds")),
                     R(0.5, w - 0.5, rear + 0.5, v))
        else:
            # houses: wash line across the middle of the yard, a garden, a car, a kennel, a pool, scrub on the back fence
            mid = (rear + v) / 2
            if back in ("washline_yard",) or (back in ("yard_shed", "scrub_yard") and rng.random() < 0.5):
                self.add(lot, "washline", LineString([(P(0.8, rear + 2).x, P(0.8, rear + 2).y), (P(w - 0.8, min(v - 0.5, rear + 9)).x, P(w - 0.8, min(v - 0.5, rear + 9)).y)]).buffer(0.35))
            if back in ("garden", "woodpile_garden", "garden_garage") and v - rear > 6:
                self.add(lot, "vegetable_garden", R(0.8, min(w - 0.8, 6), mid - 2, mid + 2), state="bean poles still up")
            if back == "car_on_blocks" and w > 3:
                self.add(lot, "car_on_blocks", R(u_mid - 0.9, u_mid + 0.9, mid - 2.3, mid + 2.3))
            if back == "kennel_yard":
                self.add(lot, "kennel", R(0.5, 2.2, rear + 2, rear + 3.6))
            if back == "pool_yard" and w > 5:
                self.add(lot, "above_ground_pool", P(u_mid, mid).buffer(2.3), state="drained, cover full of leaves")
            if back == "woodpile_garden":
                self.add(lot, "woodpile", R(0.4, min(w - 0.4, 4.5), v - 1.2, v))
            if back in ("scrub_yard",) or lot["grain"] in ("flats", "flats_east"):
                # self-seeded scrub along the back fence
                for k in range(int(w // 3)):
                    if rng.random() < 0.55:
                        q = P(1 + k * 3 + rng.uniform(-0.5, 0.5), depth - 0.8)
                        self.tree(q.x, q.y, rng.choice(["ailanthus", "sumac", "box_elder"]), "scrub", "self-seeded on the back fence", lot["id"])
            if lot["grain"] == "ridge":
                for k in range(rng.randint(1, 2)):
                    q = P(rng.uniform(2, max(2.1, w - 2)), rng.uniform(rear + 3, max(rear + 3.1, v - 2)))
                    self.tree(q.x, q.y, rng.choice(["maple", "oak", "beech", "spruce"]), "big", "planted when the house was built", lot["id"])

    def fill_alley_lot(self, lot, o, t, n, w, depth, rng):
        def R(u0, u1, v0, v1):
            return self.rect(o, t, n, u0, u1, v0, v1)
        use = lot["use"]
        if use == "alley_house" and w >= 6.5 and depth >= 9:
            fp = R(0.8, min(w - 0.8, 8.5), 1.0, min(depth - 1.5, 8.5)).intersection(lot["poly"])
            if not fp.is_empty and fp.geom_type == "Polygon" and fp.area > 25:
                lot["building"] = {"kind": "alley_house", "storeys": 1 if rng.random() < 0.5 else 2, "footprint": fp, "setback": 1.0}
                lot["vacant"] = False
                return
            use = lot["use"] = "shed_yard"
        elif use == "alley_house":
            use = lot["use"] = "garage_row"
        if use == "garage_row":
            u = 0.3
            while u + 3.3 < w:
                self.add(lot, "garage", R(u, u + 3.3, 0.5, min(depth - 0.3, 6.5)), door="alley", state=rng.choice(["ok", "door gone", "roof sagging", "ok"]))
                u += 3.5
        elif use == "garden_plot":
            self.add(lot, "vegetable_garden", R(1, w - 1, 1, min(depth - 1, 12)), state="allotment, staked for winter")
            self.add(lot, "shed", R(0.4, 2.6, max(1, depth - 3), depth - 0.4))
        elif use == "shed_yard":
            self.add(lot, "shed", R(0.4, min(w - 0.4, 3.2), 0.5, 3.0))
            self.add(lot, "junk", R(1, w - 1, 4, min(depth - 1, 10)))
        else:
            self.add(lot, "parking_pad", R(0.5, w - 0.5, 0.5, min(depth - 0.5, 6)))

    def fill_vacant(self, lot, o, t, n, w, depth, rng, use):
        def R(u0, u1, v0, v1):
            return self.rect(o, t, n, u0, u1, v0, v1)
        if use in ("gap_parking", "parked_trailers"):
            self.add(lot, "gravel_patch", R(0.2, w - 0.2, 0.2, depth - 0.2), surface="gravel")
            for k in range(int(w // 2.8)):
                if rng.random() < 0.6:
                    self.add(lot, "parked_car", R(0.4 + k * 2.8, 2.2 + k * 2.8, 2, 6.5))
        elif use in ("foundation_lot", "steps_to_nothing"):
            self.add(lot, "foundation", R(1, w - 1, 2, min(depth - 2, 11)))
            self.add(lot, "front_steps", R(w / 2 - 0.8, w / 2 + 0.8, 0, 1.4))
        elif use == "rubble_lot":
            self.add(lot, "rubble", R(1, w - 1, 2, min(depth - 2, 14)))
        elif use == "side_garden":
            self.add(lot, "vegetable_garden", R(1, w - 1, 3, min(depth - 3, 16)), state="the neighbour took it over")
        elif use in ("scrub_lot", "overgrown_lot", "weeds_lot"):
            self.add(lot, "scrub", R(0.5, w - 0.5, 0.5, depth - 0.5))
        else:
            self.add(lot, "rough_grass", R(0.3, w - 0.3, 0.3, depth - 0.3))
        # scrub and a tree of heaven on most empty lots
        if rng.random() < 0.7:
            q = Point(o[0] + t[0] * rng.uniform(1, max(1.1, w - 1)) + n[0] * rng.uniform(depth * 0.5, depth - 1),
                      o[1] + t[1] * rng.uniform(1, max(1.1, w - 1)) + n[1] * rng.uniform(depth * 0.5, depth - 1))
            if lot["poly"].contains(q):
                self.tree(q.x, q.y, "ailanthus", "small", "came up in the rubble", lot["id"])

    # -- street trees, banks, tracks, woods, park
    def plant(self):
        T = self.T
        rng = PB._rng("trees")
        for sid, rule in STREET_TREES.items():
            s = self.B.streets[sid]
            L = T["line_of"](s)
            off = s["road_width"] / 2 + 0.9
            for side in (1, -1):
                if rule == "court_pits":
                    # a few thin trees in pavement pits on Court between Mill and the park, two of them dead
                    ds = [L.project(Point(2, z)) for z in (24, 52, 110, 140)]
                    for k, d in enumerate(ds):
                        q = L.interpolate(d)
                        self.tree(q.x + side * off, q.y, "honey_locust" if k % 3 else "dead_pear", "thin",
                                  "planted in pits in the 1978 downtown scheme", None)
                    continue
                d = rng.uniform(2, 6)
                while d < L.length - 2:
                    q = L.interpolate(d)
                    q2 = L.interpolate(min(d + 0.5, L.length))
                    tx, tz = q2.x - q.x, q2.y - q.y
                    nn = math.hypot(tx, tz) or 1
                    x, z = q.x - tz / nn * off * side, q.y + tx / nn * off * side
                    if rng.random() > 0.15 and not self.B.named_u.contains(Point(x, z)):   # gaps where one came down
                        self.tree(x, z, TREE_KIND.get(sid, "maple"), "big", "planted on the street when the houses were new", None)
                    d += rng.uniform(*rule)
        # river bank: sycamores and willows leaning over the water
        bank = self.B.areas["riverbank"]
        L = LineString([(x + w / 2 + 3.5, z) for x, z, w in T["RIVER"]["points"]])
        d = 0
        while d < L.length:
            q = L.interpolate(d)
            if -500 < q.y < 420:
                self.tree(q.x, q.y, rng.choice(["sycamore", "willow", "sycamore"]), "big", "on the bank", None)
            d += rng.uniform(9, 22)
        # the tracks: birch and sumac in a ragged strip along the fence
        R = LineString(T["RAILWAY"]["points"])
        for side in (1, -1):
            d = 0
            while d < R.length:
                q = R.interpolate(d)
                q2 = R.interpolate(min(d + 1, R.length))
                tx, tz = q2.x - q.x, q2.y - q.y
                nn = math.hypot(tx, tz) or 1
                off = 8 + rng.uniform(0, 3)
                x, z = q.x - tz / nn * off * side, q.y + tx / nn * off * side
                if rng.random() < 0.6 and -480 < z < 400 and not self.B.streets_u.contains(Point(x, z)):
                    self.tree(x, z, rng.choice(["birch", "sumac", "ailanthus"]), "small", "self-seeded along the railway fence", None)
                d += rng.uniform(4, 9)
        # park and cemetery: loose groups; woods: solid
        for aid, groups, kinds in (("park", 7, ["maple", "oak", "maple"]), ("cemetery", 5, ["yew", "cedar", "oak"]),
                                   ("ball_field", 0, []), ("ash_tip", 4, ["birch"]), ("under_bypass", 0, [])):
            poly = self.B.areas[aid]
            minx, minz, maxx, maxz = poly.bounds
            for gi in range(groups):
                cx, cz = rng.uniform(minx + 6, maxx - 6), rng.uniform(minz + 6, maxz - 6)
                for k in range(rng.randint(2, 5)):
                    x, z = cx + rng.uniform(-9, 9), cz + rng.uniform(-9, 9)
                    if poly.contains(Point(x, z)):
                        self.tree(x, z, rng.choice(kinds), "big", "planted in groups" if aid != "ash_tip" else "birch on the ash tip", None)
        for aid in ("north_woods", "far_bank", "river_woods"):
            poly = self.B.areas[aid]
            minx, minz, maxx, maxz = poly.bounds
            minx = max(minx, -760)
            x = minx
            while x < maxx:
                z = minz
                while z < maxz:
                    px, pz = x + rng.uniform(-3, 3), z + rng.uniform(-3, 3)
                    if poly.contains(Point(px, pz)):
                        self.tree(px, pz, rng.choice(["oak", "maple", "beech", "oak", "hemlock"]), "wood", "the woods", None)
                    z += rng.uniform(8, 12)
                x += rng.uniform(8, 12)
        # hedgerows on the east fields
        for line in ([(290, 30), (300, -200), (296, -420)], [(300, -150), (460, -120)], [(296, -330), (460, -300)]):
            L = LineString(line)
            d = 0
            while d < L.length:
                q = L.interpolate(d)
                self.tree(q.x, q.y, rng.choice(["hawthorn", "ash", "hawthorn"]), "hedge", "hedgerow on the field line", None)
                d += rng.uniform(4, 8)

    # -- ground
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
        for a in T["AREAS"]:
            surf = {"rail_yard": "ballast", "mainline": "ballast", "wood_yard": "cracked_concrete", "coal_lumber": "cinder",
                    "under_bypass": "dry_dirt", "south_meadow": "rough_meadow", "east_fields": "stubble", "flood_plain": "rough_meadow",
                    "ball_field": "worn_grass", "ash_tip": "ash_and_birch", "salvage": "oil_stained_dirt", "schoolyard": "blacktop",
                    "back_lot": "gravel", "riverbank": "mud_and_stones", "papermill": "cracked_concrete"}.get(a["id"])
            if surf:
                self.ground.append({"kind": "area", "surface": surf, "area": a["id"]})

    # -- walk links: alleys, paths, steps, the footbridge, short cuts
    def walk(self):
        T = self.T
        L = []
        for a in self.B.alleys:
            L.append({"id": a["id"], "kind": "alley", "points": a["points"], "who_sees_you": "back windows and yards"})
        depot = self.B.streets["depot"]
        p_tan = T["axis_point"](depot, -120)[0]
        p_ash = T["axis_point"](depot, -230)[0]
        ridge = self.B.streets["ridge"]
        L += [
            {"id": "park_paths", "kind": "path", "points": [[2, 176.5], [2, 225], [0, 266], [0, 271]], "why": "Court Street's line carried through the park to the north gate"},
            {"id": "park_cross", "kind": "path", "points": [[-98, 225], [-70, 225], [2, 225], [70, 225], [T["axis_point"](self.B.streets["alder"], 225)[0][0] - 6, 225]]},
            {"id": "church_steps", "kind": "steps", "points": [[0, 271], [0, T["axis_point"](ridge, 0)[0][1]]],
             "why": "The bank between the park and Ridge Avenue is too steep for a path: forty concrete steps with a pipe rail."},
            {"id": "footbridge", "kind": "bridge", "points": [list(p_tan), [-252, -118], [-292, -112], [-318, -108]],
             "why": "Tanner Street's footbridge over the mainline to the old mill siding and the flood plain."},
            {"id": "ash_gap", "kind": "path", "points": [list(p_ash), [-272, -232], [-300, -236], [-340, -250]],
             "why": "A gap in the railway fence at the end of Ash Street and a worn path over the tracks to the ball field."},
            {"id": "river_path", "kind": "path", "points": [[-326, -9.5], [-340, -30], [-350, -110], [-372, -160], [-400, -230], [-418, -300]],
             "why": "Fishermen's path from the mill gate square down past the tailrace to the flood plain."},
            {"id": "bottoms_path", "kind": "path", "points": [[-40, -333], [-30, -360], [20, -392]], "why": "Worn down from Furnace Street to Tanner Run's ditch."},
        ]
        # short cuts across empty lots in the south-east: desire lines between a street and the alley behind
        for lot in self.B.lots:
            if lot.get("vacant") and lot["grain"] == "flats_east" and lot.get("street") and lot["width"] >= 7 and lot["depth"] > 20:
                o, t, n, w, depth = self.frame(lot)
                if PB._rng("cut", lot["id"]).random() < 0.45:
                    a = (o[0] + t[0] * w / 2 - n[0] * 4, o[1] + t[1] * w / 2 - n[1] * 4)
                    b = (o[0] + t[0] * w * 0.3 + n[0] * (depth + 2), o[1] + t[1] * w * 0.3 + n[1] * (depth + 2))
                    L.append({"id": "cut_" + lot["id"], "kind": "mud_path", "points": [list(a), list(b)], "why": "A short cut worn across an empty lot"})
                    self.ground.append({"kind": "path", "surface": "mud_path", "lot": lot["id"]})
        PB._LINKS[:] = L
        self.links = L

    # -- views closed by landmarks (Step 4)
    def sight_lines(self):
        T = self.T
        stack = next(a for a in T["AREAS"] if a["id"] == "papermill")["stack"]
        church = self.B.geo["church"]["center"]
        tower = self.B.areas["water_tower"].centroid
        checks = [
            ("mill stack", stack, "Mill Street, looking west from the Lamplight", [-42, 0], [-1, 0]),
            ("mill stack", stack, "Mill Street, looking west from the library bench", [57, 0], [-1, 0]),
            ("St. Brigid's steeple", church, "Garrow Street, looking north from the school", [-104, -230], [0, 1]),
            ("St. Brigid's steeple", church, "Garrow Street, looking north from Tyler's door", [-104, 0], [0, 1]),
            ("water tower", [tower.x, tower.y], "Pell Street, looking north from Ash Street", [104, -230], [0, 1]),
            ("water tower", [tower.x, tower.y], "Alder Road, looking north from Mill Street", [104, 0], [0, 1]),
            ("war memorial and park gate", [2, 184], "Court Street, looking north from Tanner Street", [2, -120], [0, 1]),
        ]
        out = []
        for name, target, label, frm, look in checks:
            dx, dz = target[0] - frm[0], target[1] - frm[1]
            dist = math.hypot(dx, dz)
            ang = math.degrees(math.atan2(dx * look[1] - dz * look[0], dx * look[0] + dz * look[1]))
            out.append({"landmark": name, "from": label, "at": frm, "target": [round(target[0], 1), round(target[1], 1)],
                        "metres": round(dist), "off_axis_deg": round(ang, 1), "closes_view": abs(ang) <= 4.0})
        self.views = out

    # -- checks
    def checks(self):
        B = self.B
        problems = []
        lots_u = unary_union([l["poly"] for l in B.lots])
        covered = unary_union([B.streets_u, B.alleys_u, B.named_u, B.areas["mainline"], lots_u]).buffer(0.6)
        unowned = B.town.difference(covered)
        big = [g for g in PB._pts(unowned) if g.area > 25]
        self.unowned = sum(g.area for g in big)
        if big:
            problems.append("unowned ground: %d pieces, %.0f m2, largest at %s" % (len(big), self.unowned,
                            [round(v) for v in max(big, key=lambda g: g.area).representative_point().coords[0]]))
        # bare ground: largest empty circle inside lots, counting buildings, outbuildings, items, trees and fences
        self.bare_grid()
        edt = self.edt()
        minx, minz, res = self.grid[1], self.grid[2], self.grid[3]
        i, j = np.unravel_index(np.argmax(edt), edt.shape)
        dmax = float(edt[i, j]) * 2
        self.bare_worst = (round(minx + (j + 0.5) * res, 1), round(minz + (i + 0.5) * res, 1), round(dmax, 1))
        if dmax > 10:
            problems.append("bare ground %.1f m across at %s" % (dmax, self.bare_worst[:2]))
        for v in self.views:
            pass
        landmarks = {}
        for v in self.views:
            landmarks.setdefault(v["landmark"], False)
            landmarks[v["landmark"]] |= v["closes_view"]
        for k, ok in landmarks.items():
            if not ok:
                problems.append("landmark closes no street view: " + k)
        return problems

    def bare_grid(self):
        from shapely import contains_xy
        B = self.B
        res = 0.5
        minx, minz, maxx, maxz = B.town.bounds
        W, H = int((maxx - minx) / res) + 1, int((maxz - minz) / res) + 1
        free = np.zeros((H, W), bool)

        def window(g):
            gb = g.bounds
            i0, i1 = max(0, int((gb[1] - minz) / res) - 1), min(H, int((gb[3] - minz) / res) + 2)
            j0, j1 = max(0, int((gb[0] - minx) / res) - 1), min(W, int((gb[2] - minx) / res) + 2)
            if i1 <= i0 or j1 <= j0:
                return None
            X, Z = np.meshgrid(minx + (np.arange(j0, j1) + 0.5) * res, minz + (np.arange(i0, i1) + 0.5) * res)
            return (slice(i0, i1), slice(j0, j1)), contains_xy(g, X, Z)

        self.window = window
        for l in B.lots:
            if l.get("use") in ("gap_parking", "parked_trailers") or l["grain"] == "rail":
                continue     # paved yards and the rail parcels are working ground, not bare ground
            w = window(l["poly"])
            if w:
                free[w[0]] |= w[1]
        solid = [l["building"]["footprint"] for l in B.lots if l.get("building")]
        solid += [it["geom"] for it in self.items if it["kind"] not in ("rough_grass",)]
        for g in solid:
            w = window(g.buffer(0.01) if g.geom_type != "Polygon" else g)
            if w:
                free[w[0]] &= ~w[1]
        for t in self.trees:
            self.block_tree(free, t, minx, minz, res)
        for l in B.lots:
            ring = np.array(l["poly"].exterior.coords)
            for (ax, az), (bx, bz) in zip(ring, ring[1:]):
                n = int(math.hypot(bx - ax, bz - az) / (res / 2)) + 1
                k = np.arange(n + 1) / n
                jj = ((ax + (bx - ax) * k - minx) / res).astype(int)
                ii = ((az + (bz - az) * k - minz) / res).astype(int)
                ok = (ii >= 0) & (ii < H) & (jj >= 0) & (jj < W)
                free[ii[ok], jj[ok]] = False
        self.grid = (free, minx, minz, res)

    def block_tree(self, free, t, minx, minz, res):
        j, i = int((t["x"] - minx) / res), int((t["z"] - minz) / res)
        r = {"big": 4, "wood": 4, "small": 2, "scrub": 2, "thin": 1, "hedge": 2}.get(t["size"], 2)
        free[max(0, i - r):i + r + 1, max(0, j - r):j + r + 1] = False

    def edt(self):
        from scipy.ndimage import distance_transform_edt
        free, minx, minz, res = self.grid
        return distance_transform_edt(free) * res

    def fix_bare(self, rounds=30):
        """Where a yard still has more than 10 m of nothing, give it the thing that yard's owner would put there."""
        B = self.B
        self.bare_grid()
        free, minx, minz, res = self.grid
        for _ in range(rounds):
            edt = self.edt()
            if edt.max() * 2 <= 9.5:
                return
            work = edt.copy()
            added = 0
            while work.max() * 2 > 9.5 and added < 400:
                i, j = np.unravel_index(np.argmax(work), work.shape)
                x, z = minx + (j + 0.5) * res, minz + (i + 0.5) * res
                work[max(0, i - 24):i + 25, max(0, j - 24):j + 25] = 0
                lot = next((l for l in B.lots if l["poly"].contains(Point(x, z))), None)
                if lot is None:
                    continue
                added += 1
                rng = PB._rng("fix", round(x), round(z))
                g = lot["grain"]
                new = []
                if g == "ridge":
                    self.tree(x, z, rng.choice(["maple", "oak", "beech", "spruce"]), "big", "a yard tree", lot["id"])
                    new.append(self.add(lot, rng.choice(["flower_bed", "hedge_clump", "birdbath"]), Point(x + 3, z + 2).buffer(1.2)))
                elif lot.get("vacant"):
                    self.tree(x, z, rng.choice(["ailanthus", "sumac"]), "small", "came up in the empty lot", lot["id"])
                    new.append(self.add(lot, rng.choice(["dumped_mattress", "tyres", "rubble"]), Point(x + 2.5, z).buffer(1.0)))
                elif g in ("flats", "flats_east", "rail_cottages", "core_side"):
                    k = rng.choice(["vegetable_garden", "junk", "kids_toys", "tarp_pile", "burn_barrel", "tree"])
                    if k == "tree":
                        self.tree(x, z, rng.choice(["maple", "box_elder", "mulberry"]), "big", "one big survivor tree", lot["id"])
                    else:
                        new.append(self.add(lot, k, Point(x, z).buffer(1.6)))
                else:
                    new.append(self.add(lot, rng.choice(["gravel_patch", "tarp_pile", "bins", "garden_bench"]), Point(x, z).buffer(1.6)))
                for it in new:
                    if it:
                        w = self.window(it["geom"])
                        if w:
                            free[w[0]] &= ~w[1]
                self.block_tree(free, self.trees[-1], minx, minz, res) if self.trees and self.trees[-1].get("lot") == lot["id"] else None
            if added == 0:
                return


def finish(B):
    F = Fill(B)
    F.fill_lots()
    F.plant()
    F.surface()
    F.walk()
    F.sight_lines()
    F.fix_bare()
    problems = B.problems + F.checks()

    def coords(g):
        if g.geom_type == "Point":
            return [round(g.x, 2), round(g.y, 2)]
        if g.geom_type in ("MultiPolygon", "GeometryCollection"):
            g = max([q for q in g.geoms if q.geom_type == "Polygon"], key=lambda q: q.area)
        return [[round(x, 2), round(z, 2)] for x, z in list(g.exterior.coords)[:-1]]

    lots_out = []
    for l in B.lots:
        o = {k: l[k] for k in ("id", "kind", "block", "grain", "street", "width", "depth", "fence", "vacant") if k in l}
        if l.get("alley"):
            o["alley"] = l["alley"]
        if l.get("place"):
            o["place"] = l["place"]
        o["outline"] = coords(l["poly"])
        if l.get("building"):
            b = dict(l["building"])
            b["footprint"] = coords(b["footprint"])
            o["building"] = b
        for k in ("back", "use", "was"):
            if l.get(k):
                o[k] = l[k]
        o["items"] = [{k: (coords(v) if k == "geom" else v) for k, v in it.items() if k != "lot"} for it in l.get("items", [])]
        lots_out.append(o)
    blocks = [{k: b[k] for k in ("id", "name", "fronts", "layer", "story") if k in b} for b in PB.BLOCKS]
    vac = {}
    for l in B.lots:
        if l["kind"] in ("alley", "verge"):
            continue
        g = l["grain"]
        a, v = vac.get(g, (0, 0))
        vac[g] = (a + 1, v + (1 if l.get("vacant") else 0))
    stats = {
        "lots": len(B.lots),
        "vacant_by_grain": {k: "%d of %d" % (v, a) for k, (a, v) in sorted(vac.items())},
        "trees": len(F.trees),
        "street_trees": sum(1 for t in F.trees if t["why"].startswith("planted on the street")),
        "alleys": len(B.alleys),
        "bare_worst_m": F.bare_worst,
        "unowned_m2": round(F.unowned),
        "views": ["%s from %s: %s (%.1f deg off)" % (v["landmark"], v["from"], "closes" if v["closes_view"] else "misses", v["off_axis_deg"]) for v in F.views],
    }
    return {"problems": problems, "blocks": blocks, "alleys": B.alleys, "lots": lots_out, "trees": F.trees, "ground": F.ground,
            "views": F.views, "stats": stats, "links": F.links, "B": B, "F": F}
