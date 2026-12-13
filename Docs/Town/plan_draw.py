"""Draws the Harlan Mills plan: the full map, the skeleton diagram, and the review pictures (before and after at one
scale, and a one-block close-up). Called by plan_town.py."""
import math
import os

from PIL import Image, ImageDraw, ImageFont
from shapely.geometry import LineString, Point, Polygon

HERE = os.path.dirname(os.path.abspath(__file__))
REVIEW = os.path.join(HERE, "review")

FONTS = {
    False: ["C:/Windows/Fonts/arial.ttf", "/usr/share/fonts/truetype/dejavu/DejaVuSans.ttf", "DejaVuSans.ttf"],
    True: ["C:/Windows/Fonts/arialbd.ttf", "/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", "DejaVuSans-Bold.ttf"],
    "i": ["C:/Windows/Fonts/ariali.ttf", "/usr/share/fonts/truetype/dejavu/DejaVuSans-Oblique.ttf", "DejaVuSans-Oblique.ttf"],
}


def font(size, style=False):
    for n in FONTS[style]:
        try:
            return ImageFont.truetype(n, size)
        except OSError:
            pass
    return ImageFont.load_default()


# colours
C = {
    "paper": (231, 229, 222), "beyond": (200, 200, 182), "woods": (150, 160, 140), "wood_dot": (112, 124, 104), "field": (214, 208, 178), "hedge": (120, 128, 100),
    "meadow": (205, 206, 182), "flood": (196, 200, 176), "water": (128, 150, 164), "water_edge": (96, 116, 130), "bank": (178, 172, 150),
    "far_bank": (140, 150, 132), "ballast": (160, 152, 140), "rail": (60, 55, 50), "road": (98, 98, 102), "walk": (186, 184, 178),
    "alley": {"patched_asphalt": (150, 146, 140), "gravel": (176, 164, 140), "cinder": (130, 120, 112), "dirt": (170, 150, 120)},
    "lot": {"core": (224, 210, 196), "core_side": (222, 216, 200), "flats": (214, 210, 216), "flats_east": (218, 216, 210),
            "rail": (214, 208, 196), "rail_cottages": (216, 210, 200), "ridge": (206, 216, 196)},
    "vacant": (222, 222, 200), "fence": (150, 146, 140), "bld": (92, 86, 82), "bld_public": (150, 60, 50), "bld_home": (78, 92, 140),
    "bld_named": (110, 110, 112), "out": (126, 118, 108), "garden": (150, 168, 120), "item": (160, 150, 136), "car": (90, 100, 110),
    "tree": (96, 112, 84), "tree_edge": (70, 82, 60), "scrub": (130, 140, 104), "park": (176, 190, 160), "cemetery": (170, 178, 156),
    "area": (196, 190, 180), "mill": (128, 116, 110), "yard": (184, 176, 164), "path": (120, 100, 80), "text": (28, 26, 24),
}


class Canvas:
    def __init__(self, X0, X1, Z0, Z1, S, margin=30, legend=0):
        self.X0, self.X1, self.Z0, self.Z1, self.S, self.M = X0, X1, Z0, Z1, S, margin
        W, H = int((X1 - X0) * S) + 2 * margin + legend, int((Z1 - Z0) * S) + 2 * margin
        self.img = Image.new("RGB", (W, H), C["paper"])
        self.d = ImageDraw.Draw(self.img)
        self.map_w = int((X1 - X0) * S) + 2 * margin

    def p(self, x, z):
        return (self.M + (x - self.X0) * self.S, self.M + (self.Z1 - z) * self.S)

    def poly(self, g, fill=None, outline=None, width=1):
        if g is None or g.is_empty:
            return
        if g.geom_type in ("MultiPolygon", "GeometryCollection"):
            for q in g.geoms:
                if q.geom_type == "Polygon":
                    self.poly(q, fill, outline, width)
            return
        if g.geom_type != "Polygon":
            return
        pts = [self.p(*c) for c in g.exterior.coords]
        if len(pts) > 2:
            self.d.polygon(pts, fill=fill, outline=outline, width=width)
        for hole in g.interiors:
            self.d.polygon([self.p(*c) for c in hole.coords], fill=C["paper"])

    def line(self, pts, fill, width=1):
        self.d.line([self.p(*c) for c in pts], fill=fill, width=max(1, int(width)), joint="curve")

    def dashed(self, pts, fill, width=1, on=6, off=5):
        L = LineString(pts)
        d = 0
        step = on / self.S
        gap = off / self.S
        while d < L.length:
            a = L.interpolate(d)
            b = L.interpolate(min(L.length, d + step))
            self.d.line([self.p(a.x, a.y), self.p(b.x, b.y)], fill=fill, width=max(1, int(width)))
            d += step + gap

    def circle(self, x, z, r, fill, outline=None):
        cx, cy = self.p(x, z)
        rr = max(1, r * self.S)
        self.d.ellipse([cx - rr, cy - rr, cx + rr, cy + rr], fill=fill, outline=outline)

    def text(self, x, z, s, f, fill=C["text"], anchor="mm", angle=0, halo=None):
        cx, cy = self.p(x, z)
        if angle and abs(angle) > 2:
            w = int(f.getlength(s)) + 12
            h = f.size + 10
            t = Image.new("RGBA", (w, h), (0, 0, 0, 0))
            td = ImageDraw.Draw(t)
            if halo:
                for dx in (-1, 0, 1):
                    for dy in (-1, 0, 1):
                        td.text((w / 2 + dx, h / 2 + dy), s, font=f, fill=halo, anchor="mm")
            td.text((w / 2, h / 2), s, font=f, fill=fill, anchor="mm")
            t = t.rotate(angle, expand=True, resample=Image.BICUBIC)
            self.img.paste(t, (int(cx - t.width / 2), int(cy - t.height / 2)), t)
        else:
            if halo:
                for dx in (-1, 0, 1):
                    for dy in (-1, 0, 1):
                        self.d.text((cx + dx, cy + dy), s, font=f, fill=halo, anchor=anchor)
            self.d.text((cx, cy), s, font=f, fill=fill, anchor=anchor)


def label_along(cv, pts, s, f, at=0.5, fill=(255, 255, 255), halo=None):
    L = LineString(pts)
    if L.length < 10:
        return
    a = L.interpolate(max(0, L.length * at - 3))
    b = L.interpolate(min(L.length, L.length * at + 3))
    ang = math.degrees(math.atan2(b.y - a.y, b.x - a.x))
    if ang > 90:
        ang -= 180
    if ang < -90:
        ang += 180
    m = L.interpolate(L.length * at)
    cv.text(m.x, m.y, s, f, fill=fill, angle=ang, halo=halo)


COVER = {"lawn": (196, 208, 176), "rough_grass": (204, 206, 178), "weeds": (196, 196, 164), "goldenrod": (204, 202, 164),
         "gravel_patch": (206, 200, 190), "parking_pad": (190, 188, 184), "apron": (196, 192, 184), "cinder_yard": (190, 182, 176), "mud": (186, 170, 150), "ruts": (178, 170, 158)}
ITEM_COL = {
    "built": (118, 108, 98), "garden": (146, 166, 116), "car": (88, 98, 110), "white": (246, 246, 244), "water": (150, 170, 176),
    "junk": (164, 150, 132), "wood": (150, 124, 96), "scrub": (150, 160, 118), "rust": (150, 104, 84), "plain": (170, 162, 150),
    "dark": (70, 68, 66), "stone": (214, 212, 206), "slab": (200, 196, 188),
}
ITEM_KIND = {}
for _k in ("garage", "carriage_house", "shed", "outside_stair", "kennel", "dog_run", "porch", "rear_addition", "grape_arbor", "cold_frame", "dumpster"):
    ITEM_KIND[_k] = "built"
for _k in ("vegetable_garden", "flower_bed", "rose_bed", "compost"):
    ITEM_KIND[_k] = "garden"
for _k in ("parked_car", "car_on_blocks", "pickup", "boat_on_trailer", "trailer"):
    ITEM_KIND[_k] = "car"
for _k in ("washline", "plastic_chairs", "fridge", "mattress"):
    ITEM_KIND[_k] = "white"
for _k in ("above_ground_pool", "trampoline", "birdbath"):
    ITEM_KIND[_k] = "water"
for _k in ("woodpile", "pallets", "crates", "picnic_table", "bench", "garden_bench", "swing_set", "chopping_block", "hoarding", "charred_timbers"):
    ITEM_KIND[_k] = "wood"
for _k in ("scrub",):
    ITEM_KIND[_k] = "scrub"
for _k in ("scrap_pile", "burn_barrel", "oil_drums", "grease_drum", "truck_parts", "shopping_cart", "hydrant"):
    ITEM_KIND[_k] = "rust"
for _k in ("junk", "tyres", "rubble", "tarp_pile", "silt_fan", "kids_toys"):
    ITEM_KIND[_k] = "junk"

for _k in ("storage_unit", "pigeon_loft", "chicken_coop", "rabbit_hutch", "loading_dock", "coal_bin", "oil_tank"):
    ITEM_KIND[_k] = "built"
for _k in ("towed_car", "tow_truck", "box_truck", "backhoe", "bus", "camper", "motorcycle"):
    ITEM_KIND[_k] = "car"
for _k in ("wreck_stack", "pipe_rack", "rail_stub", "guardrail_stack", "mower_row", "kegs"):
    ITEM_KIND[_k] = "rust"
for _k in ("log_pile", "sleeper_stack", "ladders", "hay_targets", "beehives"):
    ITEM_KIND[_k] = "wood"
for _k in ("tyre_stack", "tyres"):
    ITEM_KIND[_k] = "dark"
for _k in ("stone_blanks", "riprap", "ballast_heap"):
    ITEM_KIND[_k] = "stone"
for _k in ("hay_bale", "fire_ring", "bedstead", "bathtub", "shingle_pile"):
    ITEM_KIND[_k] = "junk"
for _k in ("floor_slab", "tile_floor", "wheelchair_ramp", "concrete_pad", "concrete_walk", "drive_strips", "house_outline", "patio", "bare_fill", "linoleum", "column_stubs",
           "back_wall", "office_front", "scale_pit", "cellar_hatch", "ghost_stair_wall", "tarred_wall", "moved_fence", "gatepost", "carriage_step", "chimney_base", "flood_hollow"):
    ITEM_KIND[_k] = "slab"

_HEIGHTS = {}


def contours(cv, T):
    """Height lines every `contour_step` metres, from the plan's own height function."""
    import numpy as np
    key = (cv.X0, cv.X1, cv.Z0, cv.Z1)
    step = 4.0
    if key not in _HEIGHTS:
        xs = np.arange(cv.X0, cv.X1 + step, step)
        zs = np.arange(cv.Z1, cv.Z0 - step, -step)
        _HEIGHTS[key] = np.array([[T["height"](float(x), float(z)) for x in xs] for z in zs], dtype="float32")
    h = _HEIGHTS[key]
    W, H = int((cv.X1 - cv.X0) * cv.S), int((cv.Z1 - cv.Z0) * cv.S)
    big = np.asarray(Image.fromarray(h).resize((int(h.shape[1] * step * cv.S), int(h.shape[0] * step * cv.S)), Image.BILINEAR))[:H, :W]
    lv = np.floor(big / T["TERRAIN"]["contour_step"])
    edge = np.zeros(lv.shape, bool)
    edge[:, :-1] |= lv[:, :-1] != lv[:, 1:]
    edge[:-1, :] |= lv[:-1, :] != lv[1:, :]
    idx = (np.floor(big / 20.0)[:, :-1] != np.floor(big / 20.0)[:, 1:])
    heavy = np.zeros(lv.shape, bool)
    heavy[:, :-1] |= idx
    heavy[:-1, :] |= np.floor(big / 20.0)[:-1, :] != np.floor(big / 20.0)[1:, :]
    ov = np.zeros(edge.shape + (4,), "uint8")
    ov[edge] = (110, 84, 60, 105)
    ov[heavy] = (96, 64, 44, 190)
    layer = Image.fromarray(ov, "RGBA")
    cv.img.paste(layer, (cv.M, cv.M), layer)
    cv.d = ImageDraw.Draw(cv.img)


def draw_features(cv, a):
    for f in a.get("features", []):
        k = f["kind"]
        if k == "building":
            cv.poly(Polygon(f["outline"]), fill=(92, 80, 76), outline=(40, 36, 34))
        elif k in ("yard", "car_park", "pad"):
            cv.poly(Polygon(f["outline"]), fill={"yard": (176, 170, 160), "car_park": (150, 148, 146), "pad": (170, 150, 132)}[k], outline=(120, 114, 108))
        elif k in ("tank", "bins", "pile", "ruin"):
            cv.poly(Polygon(f["outline"]), fill={"tank": (140, 96, 76), "bins": (70, 66, 64), "pile": (150, 130, 104), "ruin": (150, 140, 130)}[k], outline=(70, 60, 54))
        elif k == "car":
            cv.poly(Polygon(f["outline"]), fill=(88, 98, 110), outline=(40, 44, 50))
        elif k in ("rails", "siding"):
            cv.line(f["points"], C["rail"], width=max(1, 0.7 * cv.S))
        elif k == "fence":
            cv.dashed(f["points"], (70, 70, 70), width=1, on=5, off=2)
            if f.get("hole"):
                cv.circle(f["hole"][0], f["hole"][1], 2.0, None, outline=(200, 40, 30))
        elif k == "wall":
            cv.line(f["points"], (110, 104, 98), width=max(1, 0.6 * cv.S))
        elif k in ("gate", "bench", "post"):
            cv.circle(f["at"][0], f["at"][1], 1.2 if k != "post" else 0.8, {"gate": (200, 60, 40), "bench": (120, 90, 60), "post": (60, 60, 64)}[k])


def draw_world(cv, T, out, geo, areas, backs, detail=1.0):
    """Everything but the legend, onto a canvas."""
    B = backs["B"]
    by_id = {a["id"]: a for a in T["AREAS"]}
    S = cv.S
    cv.d.rectangle([0, 0, cv.map_w, cv.img.height], fill=C["beyond"])
    for aid, col in (("far_bank", C["far_bank"]), ("north_woods", C["woods"]), ("river_woods", C["woods"]), ("south_hill", C["woods"]), ("spoil_woods", (160, 166, 140)),
                     ("east_fields", C["field"]), ("south_meadow", C["meadow"]), ("flood_plain", C["flood"])):
        cv.poly(areas[aid], fill=col)
    cv.poly(areas["branch_bank"], fill=(170, 172, 146), outline=(120, 120, 100))
    cv.line(T["BRANCH"]["points"], (150, 140, 120), width=max(1, 1.2 * S))
    cv.poly(areas["riverbank"], fill=C["bank"])
    cv.poly(areas["river"], fill=C["water"], outline=C["water_edge"])
    fills = {"park": C["park"], "cemetery": C["cemetery"], "rail_yard": C["ballast"], "industrial": (168, 160, 152), "yard": C["yard"],
             "landmark": (150, 150, 160), "lot": (196, 188, 172), "ball_field": (186, 196, 160), "tip": (170, 170, 150), "waste": (186, 176, 160),
             "open": (190, 200, 170), "allotments": (170, 180, 136), "ruin": (176, 164, 150), "ponds": (120, 126, 120), "car_park": (160, 158, 156), "apron": (176, 172, 166)}
    for a in T["AREAS"]:
        if a["kind"] in fills:
            cv.poly(areas[a["id"]], fill=fills[a["kind"]], outline=(120, 116, 110))
    # the settling ponds: three squares, one still wet
    sp = areas["settling_ponds"]
    minx, minz, maxx, maxz = sp.bounds
    for k in range(3):
        x0 = minx + 3 + k * (maxx - minx - 4) / 3
        cv.poly(Polygon([(x0, minz + 6), (x0 + (maxx - minx) / 3 - 5, minz + 5), (x0 + (maxx - minx) / 3 - 5, maxz - 8), (x0, maxz - 7)]),
                fill=(60, 70, 76) if k == 0 else (150, 144, 130), outline=(90, 90, 84))
    for a in T["AREAS"]:
        draw_features(cv, a)
    # weir, races, creek
    cv.line(T["WEIR"]["points"], (230, 230, 225), width=T["WEIR"]["width"] * S)
    for ln in (T["MILLRACE"], T["TAILRACE"]):
        cv.line(ln["points"], C["water_edge"], width=ln["width"] * S)
        cv.line(ln["points"], C["water"], width=max(1, (ln["width"] - 2) * S))
    cr = T["CREEK"]
    cv.line(cr["points"], C["water"], width=max(2, cr["width"] * S))
    # tracks
    rw = T["RAILWAY"]
    cv.poly(areas["mainline"], fill=C["ballast"])
    R = LineString(rw["points"])
    for off in (-rw["gauge_gap"] / 2, rw["gauge_gap"] / 2):
        o = R.parallel_offset(off, "left", join_style=2)
        if o.geom_type == "LineString":
            cv.line(list(o.coords), C["rail"], width=max(1, 0.9 * S))
    yard = areas["rail_yard"]
    minx, minz, maxx, maxz = yard.bounds
    for k in range(6):
        x = minx + 6 + k * 6.2
        seg = LineString([(x - 4, minz + 2), (x + 2, maxz - 2)]).intersection(yard)
        if not seg.is_empty and seg.geom_type == "LineString":
            cv.line(list(seg.coords), C["rail"], width=max(1, 0.6 * S))
    # lots: ground first
    for l in backs["lots"]:
        g = Polygon(l["outline"])
        col = C["vacant"] if l.get("vacant") else C["lot"].get(l["grain"], C["lot"]["core"])
        cv.poly(g, fill=col)
    for l in backs["lots"]:
        for it in l.get("items", []):
            if it["kind"] in COVER:
                cv.poly(Polygon(it["geom"]), fill=COVER[it["kind"]])
    if S >= 1.5:
        fence_col = {"none": None, "chain_link": (150, 150, 150), "chain_link_wire": (120, 120, 124), "picket": (236, 234, 226), "board": (128, 100, 76),
                     "broken_board": (150, 128, 104), "hedge": (96, 122, 84), "iron": (50, 50, 54), "stone_wall": (130, 126, 120),
                     "brick_wall": (140, 84, 70), "hoarding": (150, 124, 96)}
        for l in backs["lots"]:
            col = fence_col.get(l.get("fence"), (150, 146, 140))
            if col:
                ring = l["outline"] + [l["outline"][0]]
                if l.get("fence") == "broken_board":
                    cv.dashed(ring, col, width=1, on=7, off=5)
                else:
                    cv.line(ring, col, width=2 if (l.get("fence") in ("hedge", "stone_wall", "brick_wall") and S >= 2) else 1)
    # alleys and streets
    for a in B.alleys:
        cv.poly(B.alley_polys[a["id"]], fill=C["alley"].get(a.get("surface"), C["alley"]["gravel"]))
    for s in T["STREETS"]:
        cv.poly(T["street_poly"](s), fill=C["walk"] if s["sidewalk_width"] > 0 else C["road"])
    for s in T["STREETS"]:
        col = (150, 140, 120) if s.get("surface") == "gravel" else C["road"]
        cv.poly(T["road_poly"](s), fill=col)
    cv.poly(LineString([(2, 4), (2, 166)]).buffer(2.2, cap_style=2), fill=(128, 96, 84))
    # things in the yards
    for l in backs["lots"]:
        for it in l.get("items", []):
            k = it["kind"]
            if k in COVER:
                continue
            pg = Polygon(it["geom"])
            if k == "alley_house":
                cv.poly(pg, fill=C["bld"], outline=(40, 38, 36))
            elif k in ("foundation", "cellar_hole"):
                cv.poly(pg, fill=(196, 190, 176), outline=(90, 80, 72), width=max(1, int(S * 0.5)))
            elif k == "front_steps":
                cv.poly(pg, fill=(226, 224, 218), outline=(120, 116, 110))
            else:
                cat = ITEM_KIND.get(k, "plain")
                cv.poly(pg, fill=ITEM_COL[cat], outline=(80, 74, 68) if cat in ("built", "stone", "slab", "car", "rust", "dark") and S >= 3 or cat == "built" else None)
    # buildings
    places = {p["id"]: p for p in T["P"]}
    for l in backs["lots"]:
        b = l.get("building")
        if not b:
            continue
        g = Polygon(b["footprint"])
        if b.get("place"):
            p = places[b["place"]]
            col = C["bld_public"] if p.get("enterable") else (C["bld_home"] if p.get("home") else C["bld_named"])
        else:
            col = C["bld"]
        cv.poly(g, fill=col, outline=(40, 38, 36))
    for p in T["P"]:
        g = geo[p["id"]]
        if g["rect"] and not any(l.get("place") == p["id"] for l in backs["lots"]):
            col = C["bld_public"] if p.get("enterable") else (C["bld_home"] if p.get("home") else C["bld_named"])
            cv.poly(Polygon(g["rect"]), fill=col, outline=(40, 38, 36))
    # back ways
    for l in backs["links"]:
        if l["kind"] == "alley":
            continue
        col = {"path": C["path"], "mud_path": (140, 116, 90), "steps": (60, 60, 60), "bridge": (50, 50, 60)}[l["kind"]]
        if l["kind"] == "bridge":
            cv.line(l["points"], col, width=max(2, 2.4 * S))
            cv.line(l["points"], (200, 200, 200), width=max(1, 1.2 * S))
        elif l["kind"] == "steps":
            cv.line(l["points"], col, width=max(2, 2.4 * S))
        else:
            cv.dashed(l["points"], col, width=max(1, 0.8 * S), on=4, off=3)
    # Route 9 on top, with its piers
    r9 = T["ROUTE9"]
    cv.poly(areas["overpass"], fill=(190, 190, 186), outline=(90, 90, 90))
    cv.line(r9["ramp"], (170, 170, 168), width=6 * S)
    L9 = LineString(r9["points"])
    d = 0
    while d < L9.length:
        q = L9.interpolate(d)
        if q.y < 230:
            cv.circle(q.x, q.y, 1.4, (80, 80, 80))
        d += 24
    for pl in T["PYLONS"]:
        L = LineString(pl["points"])
        cv.dashed(pl["points"], (110, 110, 110), width=1, on=3, off=4)
        d = 0
        while d <= L.length:
            q = L.interpolate(d)
            x, y = cv.p(q.x, q.y)
            r = max(2, 2.5 * S)
            cv.d.rectangle([x - r, y - r, x + r, y + r], outline=(70, 70, 70), width=1)
            d += pl["spacing"]
    for x, z in T["CREEK"]["culverts"]:
        cv.circle(x, z, 2.5, None, outline=(60, 80, 90))
    contours(cv, T)
    # trees
    sizes = {"big": 4.2, "wood": 3.8, "small": 2.2, "scrub": 1.5, "thin": 1.6, "hedge": 2.2}
    for t in backs["trees"]:
        if t["kind"] == "stump":
            cv.circle(t["x"], t["z"], 0.7, (190, 170, 140), outline=(90, 70, 50))
            continue
        r = sizes.get(t["size"], 2)
        if t["size"] == "wood":
            r *= 0.8 + ((t["x"] * 7.3 + t["z"] * 3.1) % 1.0) * 0.5
        if t["kind"] in ("dead_pear",):
            cv.circle(t["x"], t["z"], r, None, outline=(90, 80, 70))
            continue
        col = C["tree"] if t["size"] in ("big", "wood") else C["scrub"]
        if t["kind"] in ("hemlock", "spruce", "yew", "cedar"):
            col = (70, 92, 76)
        if t["kind"] in ("bramble", "fireweed_clump"):
            col = (140, 130, 104)
        cv.circle(t["x"], t["z"], r, col, outline=C["tree_edge"] if S >= 2 else None)
    # the marks you see from anywhere
    stack = by_id["papermill"]["stack"]
    cv.circle(stack[0], stack[1], 3.2, (70, 44, 38), outline=(20, 20, 20))
    ch = geo["church"]
    cv.circle(ch["rect"][0][0] * 0.5 + ch["rect"][1][0] * 0.5 - ch["face"][0] * -3, ch["rect"][0][1] * 0.5 + ch["rect"][1][1] * 0.5 + 3, 2.2, (40, 40, 40))
    tw = areas["water_tower"].centroid
    cv.circle(tw.x, tw.y, 5, (150, 150, 165), outline=(40, 40, 40))
    for aid in ("tannery_ruin", "waterworks", "salt_shed", "east_fields"):
        lm = by_id[aid]["landmark"]
        cv.circle(lm[0], lm[1], 2.4, (120, 60, 50) if aid == "tannery_ruin" else (90, 90, 100), outline=(20, 20, 20))


def draw_labels(cv, T, out, geo, areas, backs, small=False):
    B = backs["B"]
    f_st = font(12 if not small else 16, True)
    f_al = font(10 if not small else 14, "i")
    f_pl = font(10 if not small else 14, True)
    f_ar = font(13 if not small else 16, True)
    f_di = font(22, True)
    done = set()
    for s in T["STREETS"]:
        key = s["name"]
        at = {"mill": 0.3, "mill_west": 0.55, "depot": 0.62, "garrow": 0.72, "court": 0.78, "pell": 0.5, "alder": 0.45, "ridge": 0.55}.get(s["id"], 0.5)
        if key in done and s["id"] not in ("mill_west", "mill_east"):
            continue
        done.add(key)
        label_along(cv, s["points"], s["name"].upper(), f_st, at=at, fill=(255, 255, 255))
    for a in B.alleys:
        label_along(cv, a["points"], a["name"], f_al, at=0.62, fill=(60, 44, 30), halo=(236, 230, 214))
    short = {"flats_tyler": "Garrow St flats", "flats_elena": "Pell St flats", "bus_stop": "shelter", "diner": "Lamplight", "laundromat": "Wash-O-Mat",
             "hardware": "Kessler's", "annex": "Annex", "library": "Library", "savings_loan": "S&L", "bar": "Millrace", "rialto": "Rialto",
             "warehouse": "Tri-County Freight", "dales_garage": "Dale's", "bus_depot": "bus yard", "bodega": "Sunny's", "school": "School",
             "church": "St. Brigid's", "marcus_duplex": "Marcus", "halloran": "Halloran's", "harlan_house": "Harlan House",
             "pell_walkup": "Darrow walk-up", "darrow_rental": "Darrow rental", "vang_flat": "Vang", "deputy_house": "deputy", "sam_house": "Whitlow's",
             "dani_flat": "Dani", "okafor_house": "Okafor", "ames_house": "Ames", "jo_home": "Petrakis", "rectory": "parish house"}
    boxes = []
    for p in sorted(T["P"], key=lambda q: 0 if q.get("enterable") else 1):
        g = geo[p["id"]]
        if p["id"] not in short and not p.get("home"):
            continue
        name = short.get(p["id"]) or p["name"].replace("The ", "").replace(" house", "").replace("'s house", "")
        x, z = g["center"]
        px, py = cv.p(x, z)
        w, h = f_pl.getlength(name) / 2 + 2, f_pl.size / 2 + 1
        for dy in (0, -h * 2, h * 2, -h * 4, h * 4, -h * 6, h * 6):
            box = (px - w, py + dy - h, px + w, py + dy + h)
            if not any(box[0] < b[2] and b[0] < box[2] and box[1] < b[3] and b[1] < box[3] for b in boxes):
                boxes.append(box)
                cv.d.line([(px, py), (px, py + dy)], fill=(40, 40, 40), width=1) if dy else None
                for ox in (-1, 0, 1):
                    for oy in (-1, 0, 1):
                        cv.d.text((px + ox, py + dy + oy), name, font=f_pl, fill=(240, 238, 232), anchor="mm")
                cv.d.text((px, py + dy), name, font=f_pl, fill=(20, 20, 20), anchor="mm")
                break
    names = {"park": "MEMORIAL PARK", "cemetery": "cemetery", "rail_yard": "rail yard", "papermill": "THE MILL (closed)", "river": None,
             "wood_yard": "wood yard", "coal_lumber": "Voss Coal & Lumber", "salvage": "Pruitt Salvage", "flood_plain": "the flood plain",
             "ball_field": "ball field", "ash_tip": "ash tip", "south_meadow": "the bottoms", "east_fields": "Kraus farm fields",
             "north_woods": "THE RIDGE WOODS", "far_bank": "THE FAR BANK", "under_bypass": "under the bypass", "schoolyard": "yard",
             "water_tower": "water tower", "overlook": "the overlook", "tannery_ruin": "tannery ruin", "waterworks": "old waterworks", "salt_shed": "salt shed",
             "allotments": "gardens", "south_hill": "TANNER HILL", "settling_ponds": "settling ponds", "substation": "substation", "branch_bank": None}
    for a in T["AREAS"]:
        n = names.get(a["id"])
        if not n:
            continue
        c = areas[a["id"]].representative_point()
        x, z = c.x, c.y
        if a["id"] == "north_woods":
            x, z = 40, 390
        if a["id"] == "far_bank":
            x, z = -560, 0
        if a["id"] == "east_fields":
            x, z = 370, -200
        if a["id"] == "flood_plain":
            x, z = -420, -250
        if a["id"] == "south_hill":
            x, z = 60, -520
        if a["id"] == "south_meadow":
            x, z = -40, -384
        if cv.X0 <= x <= cv.X1 and cv.Z0 <= z <= cv.Z1:
            cv.text(x, z, n, f_ar, fill=(40, 40, 36), halo=(236, 234, 228))
    label_along(cv, [(p[0], p[1]) for p in T["RIVER"]["points"]], "Corbin River", f_ar, at=0.72, fill=(30, 50, 66), halo=None)
    label_along(cv, T["CREEK"]["points"], "Tanner Run", f_al, at=0.4, fill=(30, 50, 66), halo=(236, 234, 228))
    label_along(cv, T["ROUTE9"]["points"], "ROUTE 9 BYPASS", f_st, at=0.35, fill=(40, 40, 40))
    label_along(cv, T["BRANCH"]["points"], "old branch line (embankment)", f_al, at=0.55, fill=(50, 44, 30), halo=(236, 234, 228))
    if not small:
        f_h = font(10, "i")
        for sp in out["terrain"]["spot_heights"]:
            x, z = sp["at"]
            cv.text(x + 4, z - 9, "%d m" % round(sp["metres"]), f_h, fill=(110, 60, 30), halo=(240, 236, 226), anchor="lm")
            cv.circle(x, z - 9, 0.8, (110, 60, 30))
    cv.text(-412, 92, "weir", f_al, fill=(20, 30, 40), halo=(236, 234, 228))
    cv.text(-356, 44, "millrace", f_al, fill=(20, 30, 40), halo=(236, 234, 228))
    for name, x, z in [("CORE STRIP", -52, 62), ("THE FLATS", 60, -150), ("RAIL AND MILL", -330, -60), ("THE RIDGE", 196, 160)]:
        if cv.X0 <= x <= cv.X1 and cv.Z0 <= z <= cv.Z1 and not small:
            cv.text(x, z, name, f_di, fill=(80, 60, 50), halo=(240, 238, 232))


def legend(cv, T, out, backs, x0):
    d = cv.d
    f_t, f_s, f_b = font(34, True), font(13), font(15, True)
    y = 30
    d.text((x0, y), "HARLAN MILLS", font=f_t, fill=C["text"]); y += 46
    d.text((x0, y), "Town plan v2, top down. 1 px = %.1f m." % (1 / cv.S), font=f_s, fill=(40, 40, 40)); y += 30
    rows = [(C["bld_public"], "Public interior you can enter"), (C["bld_home"], "Home of a local"), (C["bld_named"], "Named building, facade"),
            (C["bld"], "Other building"), (C["out"], "Garage, shed, outbuilding"), (C["garden"], "Garden"), (C["vacant"], "Empty lot (what stood there is in the data)"),
            (C["alley"]["cinder"], "Alley (cinder, gravel, dirt, patched)"), (C["road"], "Road"), (C["walk"], "Sidewalk"), (C["tree"], "Tree"),
            (C["scrub"], "Scrub and self-seeded trees"), (C["woods"], "Woods"), (C["field"], "Fields"), (C["water"], "Water")]
    for col, txt in rows:
        d.rectangle([x0, y, x0 + 20, y + 16], fill=col, outline=(0, 0, 0))
        d.text((x0 + 30, y + 8), txt, font=f_s, fill=C["text"], anchor="lm")
        y += 24
    y += 10
    d.text((x0, y), "Edges", font=f_b, fill=C["text"]); y += 22
    for t in ["West: the mill, the river, the far bank rising 75 m", "North: the ridge woods and the bypass embankment",
              "East: the last streetlight, Kraus's fields, pylons", "South: the gardens, Tanner Run, the old branch line", "  on its bank, and Tanner Hill behind"]:
        d.text((x0, y), "- " + t, font=f_s, fill=C["text"]); y += 19
    y += 10
    d.text((x0, y), "Long views", font=f_b, fill=C["text"]); y += 22
    for t in ["West down Mill Street: the stack", "North up Garrow Street: St. Brigid's steeple", "North up Pell Street and Alder Road: the water tower",
              "North up Court Street: the war memorial and the park", "South down Garrow: the tannery chimney", "South down Court: the waterworks window", "South down Pell: the salt dome",
              "From the overlook bench: " + ", ".join(w.replace("the ", "") for w in out["stats"]["overlook_sees"][:4])]:
        d.text((x0, y), "- " + t, font=f_s, fill=C["text"]); y += 19
    y += 10
    st = out["stats"]
    d.text((x0, y), "Numbers", font=f_b, fill=C["text"]); y += 22
    for t in ["%d lots, %d alleys, %d trees" % (st["lots"], st["alleys"], st["trees"]),
              "Empty lots by grain: " + ", ".join("%s %s" % (k.replace("_", " "), v) for k, v in st["vacant_by_grain"].items() if k in ("core", "flats", "flats_east")),
              "Open middles over 10 m across: %d lots, each named (lawn, apron, meadow)" % st["open_grounds_named"],
              "Houses turned off square: %d. Alley houses: %d" % (st["houses_turned_off_square"], st["alley_houses"]),
              "Built share of lived-in house lots: %d%%" % st["built_share_percent_of_lived_in_house_lots"],
              "Losses: " + ", ".join("%s %d" % (k.replace("_", " "), v) for k, v in list(st["loss_events"].items())[:5]),
              "  " + ", ".join("%s %d" % (k.replace("_", " "), v) for k, v in list(st["loss_events"].items())[5:10]),
              "Brown lines: height, every 4 m. Dashed: paths and short cuts.", "Bus loop %d m (was %d m)" % (out["walk_times"]["bus_loop_metres"], out["walk_times"]["bus_loop_before"])]:
        d.text((x0, y), t, font=f_s, fill=C["text"]); y += 19
    # scale and north
    bx, by = cv.p(cv.X0 + 20, cv.Z0 + 20)
    d.rectangle([bx, by - 6, bx + 100 * cv.S, by], fill=C["text"])
    d.text((bx + 50 * cv.S, by - 16), "100 m (about 70 s on foot)", font=f_s, fill=C["text"], anchor="mm")
    nx, ny = cv.p(cv.X1 - 30, cv.Z1 - 40)
    d.polygon([(nx, ny - 20), (nx - 9, ny + 6), (nx + 9, ny + 6)], fill=C["text"])
    d.text((nx, ny + 18), "N", font=f_b, fill=C["text"], anchor="mm")


def draw_all(T, out, geo, areas, backs):
    os.makedirs(REVIEW, exist_ok=True)
    # 1. the full map
    cv = Canvas(-720, 460, -600, 440, 2.0, legend=440)
    draw_world(cv, T, out, geo, areas, backs)
    draw_labels(cv, T, out, geo, areas, backs)
    legend(cv, T, out, backs, cv.map_w + 10)
    cv.img.save(os.path.join(HERE, "harlan_mills_map.png"))
    # 2. before and after at one scale (the old map's own window: x -450..320, z -460..360 at 2 px/m)
    before_path = os.path.join(REVIEW, "map_v1.png")
    if os.path.exists(before_path):
        old = Image.open(before_path).convert("RGB")
        old = old.crop((40, 40, 40 + 770 * 2, 40 + 820 * 2))
        new = Canvas(-450, 320, -460, 360, 2.0, margin=0)
        draw_world(new, T, out, geo, areas, backs)
        draw_labels(new, T, out, geo, areas, backs)
        pair = Image.new("RGB", (old.width + new.img.width + 30, max(old.height, new.img.height) + 70), (255, 255, 255))
        pair.paste(old, (0, 70))
        pair.paste(new.img, (old.width + 30, 70))
        dd = ImageDraw.Draw(pair)
        dd.text((20, 20), "BEFORE: plan v1", font=font(30, True), fill=C["text"])
        dd.text((old.width + 50, 20), "AFTER: plan v2, same window and scale (1 px = 0.5 m)", font=font(30, True), fill=C["text"])
        pair.save(os.path.join(REVIEW, "before_after_map.png"))
        # 3. the pilot block close-up: Garrow to Court, Mill to Tanner, 6 px/m
        X0, X1, Z0, Z1 = -118, 14, -132, 14
        oc = old.crop((int((X0 + 450) * 2), int((360 - Z1) * 2), int((X1 + 450) * 2), int((360 - Z0) * 2)))
        oc = oc.resize((oc.width * 3, oc.height * 3), Image.NEAREST)
        nb = Canvas(X0, X1, Z0, Z1, 6.0, margin=0)
        draw_world(nb, T, out, geo, areas, backs)
        draw_labels(nb, T, out, geo, areas, backs, small=True)
        pair = Image.new("RGB", (oc.width + nb.img.width + 30, max(oc.height, nb.img.height) + 70), (255, 255, 255))
        pair.paste(oc, (0, 70))
        pair.paste(nb.img, (oc.width + 30, 70))
        dd = ImageDraw.Draw(pair)
        dd.text((20, 20), "BEFORE: the Annex block", font=font(28, True), fill=C["text"])
        dd.text((oc.width + 50, 20), "AFTER: the Annex block (pilot), 1 px = 17 cm", font=font(28, True), fill=C["text"])
        pair.save(os.path.join(REVIEW, "before_after_pilot_block.png"))
    # 4. close-ups of each part of town, drawn at 3.5 px to the metre
    for name, (X0, X1, Z0, Z1) in {"crop_rail_and_mill": (-350, -100, -340, 270), "crop_flats_and_south_edge": (-112, 292, -450, -100),
                                    "crop_core_and_ridge": (-122, 292, -20, 352)}.items():
        cc = Canvas(X0, X1, Z0, Z1, 3.5, margin=0)
        draw_world(cc, T, out, geo, areas, backs)
        draw_labels(cc, T, out, geo, areas, backs)
        cc.img.save(os.path.join(REVIEW, name + ".png"))
    draw_skeleton(T, out, geo, areas, backs)


def draw_skeleton(T, out, geo, areas, backs):
    """Step 4: nothing but spines, edges, districts, nodes and landmarks."""
    cv = Canvas(-520, 420, -480, 420, 1.0, margin=40, legend=360)
    d = cv.d
    for aid, col in (("river", (150, 176, 196)),):
        cv.poly(areas[aid], fill=col)
    dist_col = {"core": (226, 196, 170), "flats": (200, 196, 214), "rail": (206, 200, 186), "ridge": (196, 214, 190)}
    for dd in T["DISTRICTS"]:
        g = Polygon(dd["outline"]).intersection(Polygon([[-470, -380], [300, -380], [300, 360], [-470, 360]]))
        cv.poly(g, fill=dist_col[dd["id"]])
    cv.line(T["RAILWAY"]["points"], (60, 55, 50), width=5)
    cv.line(T["ROUTE9"]["points"], (90, 90, 90), width=7)
    # the spines: Mill Street and Court Street
    for sid in ("mill_west", "mill", "mill_east", "corbin_road"):
        cv.line(T["STREETS"][[s["id"] for s in T["STREETS"]].index(sid)]["points"], (180, 40, 30), width=9)
    cv.line([[2, -330], [2, 184]], (180, 40, 30), width=6)
    for s in T["STREETS"]:
        if s["id"] not in ("mill_west", "mill", "mill_east", "corbin_road", "court"):
            cv.line(s["points"], (120, 120, 120), width=2)
    f = font(16, True)
    fs = font(13)
    for name, x, z in [("CORE", -10, 60), ("FLATS (down, poor)", 60, -200), ("RAIL AND MILL (work)", -320, -80), ("RIDGE (up, old money)", 120, 220)]:
        cv.text(x, z, name, f, fill=(60, 40, 30), halo=(246, 244, 240))
    nodes = [("the shelter and the Lamplight", 0, 0), ("the crossing and the Millrace", -230, 0), ("Sunny's corner", -104, -120),
             ("the park gate", 2, 180), ("the yard gate", -218, 112)]
    for n, x, z in nodes:
        cv.circle(x, z, 9, (240, 200, 40), outline=(0, 0, 0))
        cv.text(x + 12, z - 14, n, fs, anchor="lm", halo=(246, 244, 240))
    stack = next(a for a in T["AREAS"] if a["id"] == "papermill")["stack"]
    ch = geo["church"]["center"]
    tw = areas["water_tower"].centroid
    for n, (x, z), frm in [("STACK", stack, [57, 0]), ("STEEPLE", ch, [-104, -300]), ("WATER TOWER", (tw.x, tw.y), [104, -300])]:
        cv.dashed([frm, [x, z]], (30, 30, 30), width=1, on=5, off=5)
        cv.d.polygon([cv.p(x - 7, z - 7), cv.p(x + 7, z - 7), cv.p(x, z + 9)], fill=(30, 30, 30))
        cv.text(x, z + 20, n, f, halo=(246, 244, 240))
    cv.text(214, 240, "overlook: the mill and the south-east", fs, halo=(246, 244, 240))
    cv.circle(206, 256, 5, (0, 0, 0))
    cv.text(1, 300, "church steps: down Court Street", fs, halo=(246, 244, 240))
    cv.circle(1, 275, 5, (0, 0, 0))
    barn = next(a for a in T["AREAS"] if a["id"] == "east_fields")["landmark"]
    cv.dashed([[104, 0], barn], (30, 30, 30), width=1, on=5, off=5)
    cv.text(barn[0] + 6, barn[1] - 16, "barn", fs, anchor="lm", halo=(246, 244, 240))
    x0 = cv.map_w + 10
    y = 40
    d.text((x0, y), "THE SKELETON", font=font(26, True), fill=C["text"]); y += 40
    for t in ["A cross with a long top. Mill Street runs", "west to the mill and east out of town;", "Court Street runs north up to the park", "and south down to the waterworks.", "",
              "West is work. North is up and old money.", "South is down and poor. East is leaving.", "",
              "Edges: the river and tracks (west),", "the ridge woods and the bypass (north),", "fields (east), the bottoms (south).", "",
              "Three things you see from anywhere,", "each closing a long street view:", "the stack, the steeple, the water tower.", "",
              "Nodes (yellow) are where the daily", "trips cross."]:
        d.text((x0, y), t, font=fs, fill=C["text"]); y += 19
    cv.img.save(os.path.join(REVIEW, "skeleton.png"))
