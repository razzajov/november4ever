"""
The streets and the ground of the whole town, as data, from the plan (Docs/TownMap/street-pass.md).

Called by build_lots.py, which adds the result to the lots file as "streets". The generator draws it when the layout
says streets_from_lots: road, kerb and sidewalk surfaces from the plan's street lines, the ground of every area that is
not a plain rectangle, the land under everything else, kerb faces and the drops at banks, the wear and paint on the
streets, and the things that stand along them. Everything is in plan metres; heights are above the terrain.
"""

import math
import random

import shapely
import shapely.errors
from shapely.geometry import LineString, MultiLineString, Point, Polygon, box
from shapely.ops import nearest_points, unary_union

R2 = lambda v: round(float(v), 2)

# Areas the generator still dresses and grounds itself: plain rectangles it has always drawn.
GRID_AREAS = {"park", "lot", "car_park", "apron"}
GRID_AREA_IDS = {"schoolyard"}

# What each kind of plan area is underfoot, and how high it lies against the land (lot level).
AREA_GROUND = {
    "water": ("water", -1.0), "ponds": ("water", -0.7),
    "tracks": ("gravel", 0.05), "rail_yard": ("gravel", 0.05), "industrial": ("asphalt_old", 0.05),
    "industrial_margin": ("cinder", 0.06), "yard": ("gravel", 0.06), "tip": ("cinder", 0.08),
    "waste": ("weeds", None), "woods": ("leaves", None), "field": ("rough_grass", None), "meadow": ("rough_grass", None),
    "flood_plain": ("rough_grass", -0.4), "bank": ("weeds", None), "ball_field": ("ground", None), "open": ("rough_grass", None),
    "allotments": ("soil", None), "embankment": ("rough_grass", None), "ruin": ("gravel", None), "landmark": ("ground", None),
    "cemetery": ("ground", None), "overpass": (None, None),
}


def tris_of(geom, seg=4.0):
    """Triangles of a polygon or multipolygon, its edges cut to seg metres first so it lies on the terrain without cracks."""
    out = []
    polys = [geom] if geom.geom_type == "Polygon" else [g for g in getattr(geom, "geoms", []) if g.geom_type == "Polygon"]
    tiles = []
    for p in polys:
        if p.is_empty or p.area < 0.05:
            continue
        x0, z0, x1, z1 = p.bounds
        if max(x1 - x0, z1 - z0) <= 48:
            tiles.append(p)
            continue
        # Large ground is cut into 48 m tiles first: smaller pieces triangulate reliably and lie better on the hills.
        t = 48.0
        gx = math.floor(x0 / t)
        while gx * t < x1:
            gz = math.floor(z0 / t)
            while gz * t < z1:
                piece = p.intersection(box(gx * t, gz * t, gx * t + t, gz * t + t))
                tiles += [g for g in getattr(piece, "geoms", [piece]) if g.geom_type == "Polygon" and g.area > 0.05]
                gz += 1
            gx += 1
    for p in tiles:
        p = shapely.segmentize(p.simplify(0.03), seg)
        try:
            tri = shapely.constrained_delaunay_triangles(p)
        except shapely.errors.GEOSException:
            try:
                tri = shapely.constrained_delaunay_triangles(p.buffer(0.002).buffer(-0.002))
            except shapely.errors.GEOSException:
                print("  could not lay ground at %.1f, %.1f (%.1f m2)" % (p.centroid.x, p.centroid.y, p.area))
                continue
        for t in tri.geoms:
            if t.area < 0.005:
                continue
            c = list(t.exterior.coords)[:3]
            out += [R2(v) for pt in c for v in pt]
    return out


def lines_of(g):
    if g.is_empty:
        return []
    if g.geom_type == "LineString":
        return [g]
    if g.geom_type == "MultiLineString":
        return list(g.geoms)
    return [x for x in getattr(g, "geoms", []) if x.geom_type == "LineString"] + \
           [y for x in getattr(g, "geoms", []) if x.geom_type == "MultiLineString" for y in x.geoms]


def walls_of(line_geom, y0, y1, mat, step=4.0):
    """Upright faces along a line, from y0 up to y1, cut into short runs."""
    out = []
    for ln in lines_of(shapely.line_merge(line_geom) if line_geom.geom_type == "MultiLineString" else line_geom):
        ln = shapely.segmentize(ln, step)
        c = list(ln.coords)
        for i in range(len(c) - 1):
            if math.dist(c[i], c[i + 1]) < 0.05:
                continue
            out.append({"a": [R2(c[i][0]), R2(c[i][1])], "b": [R2(c[i + 1][0]), R2(c[i + 1][1])], "y0": R2(y0), "y1": R2(y1), "mat": mat})
    return out


def rect_quad(c, d, n, u0, u1, v0, v1):
    """A quad in a street's frame: along d from u0 to u1, across n from v0 to v1, about point c. As two triangles."""
    p = lambda u, v: (c[0] + d[0] * u + n[0] * v, c[1] + d[1] * u + n[1] * v)
    a, b, e, f = p(u0, v0), p(u1, v0), p(u1, v1), p(u0, v1)
    return [R2(x) for pt in (a, b, e, a, e, f) for x in pt]


def blot(c, d, n, rh, sw, rng):
    """A stain on part of a slab: an uneven patch, not the whole square."""
    cu, cv = rng.uniform(-0.4, 0.4), rng.uniform(rh + 0.4, rh + sw - 0.4)
    ru, rv = rng.uniform(0.25, 0.7), rng.uniform(0.2, min(0.6, sw / 2 - 0.1))
    pts = []
    for k in range(9):
        t = k * math.pi * 2 / 9
        f = rng.uniform(0.7, 1.0)
        u, v = cu + math.cos(t) * ru * f, cv + math.sin(t) * rv * f
        pts.append((c[0] + d[0] * u + n[0] * v, c[1] + d[1] * u + n[1] * v))
    ctr = (c[0] + d[0] * cu + n[0] * cv, c[1] + d[1] * cu + n[1] * cv)
    out = []
    for k in range(9):
        out += [R2(x) for pt in (ctr, pts[k], pts[(k + 1) % 9]) for x in pt]
    return out


def seg_quad(c, d, n, u0, v0, u1, v1, w):
    """A thin strip from (u0, v0) to (u1, v1) in a street's frame."""
    p0 = (c[0] + d[0] * u0 + n[0] * v0, c[1] + d[1] * u0 + n[1] * v0)
    p1 = (c[0] + d[0] * u1 + n[0] * v1, c[1] + d[1] * u1 + n[1] * v1)
    dx, dz = p1[0] - p0[0], p1[1] - p0[1]; L = math.hypot(dx, dz) or 1
    ox, oz = -dz / L * w / 2, dx / L * w / 2
    a, b, e, f = (p0[0] - ox, p0[1] - oz), (p1[0] - ox, p1[1] - oz), (p1[0] + ox, p1[1] + oz), (p0[0] + ox, p0[1] + oz)
    return [R2(x) for pt in (a, b, e, a, e, f) for x in pt]


def inscribed_rect(poly, step=2.0):
    """A large axis rectangle inside a polygon, for dressing code that only knows rectangles."""
    x0, z0, x1, z1 = poly.bounds
    best, best_a = None, 0.0
    cx, cz = poly.representative_point().coords[0]
    for fx in [i / 10 for i in range(1, 10)]:
        for fz in [i / 10 for i in range(1, 10)]:
            px, pz = x0 + (x1 - x0) * fx, z0 + (z1 - z0) * fz
            if not poly.contains(Point(px, pz)):
                continue
            # Grow a rectangle about this point, one side at a time, while it stays inside.
            r = [px - 0.5, pz - 0.5, px + 0.5, pz + 0.5]
            grew = True
            while grew:
                grew = False
                for k, dv in ((0, -step), (1, -step), (2, step), (3, step)):
                    t = list(r); t[k] += dv
                    if poly.contains(box(*t)):
                        r = t; grew = True
            a = (r[2] - r[0]) * (r[3] - r[1])
            if a > best_a:
                best, best_a = r, a
    return [R2(v) for v in best] if best else None


def street_shapes(plan, layout):
    """The centre lines (run on past the exits into the fog), half widths, road, full sidewalk band and sidewalk."""
    overrun = layout.get("overrun", 120)
    streets = [s for s in plan["streets"] if len(s.get("points", [])) >= 2]
    centre = {}
    for s in streets:
        pts = [tuple(p) for p in s["points"]]
        for e in plan["edges"]:
            if e.get("street") != s["id"] or e.get("kind") != "exit":
                continue
            at = tuple(e["at"])
            for end in (0, -1):
                if math.dist(pts[end], at) < 1.0:
                    a, b = (pts[1], pts[0]) if end == 0 else (pts[-2], pts[-1])
                    L = math.dist(a, b)
                    far = (b[0] + (b[0] - a[0]) / L * overrun, b[1] + (b[1] - a[1]) / L * overrun)
                    pts = [far] + pts if end == 0 else pts + [far]
        centre[s["id"]] = LineString(pts)
    widths = {s["id"]: (s["road_width"] / 2, max(0.0, s.get("sidewalk_width", 0))) for s in streets}

    road = unary_union([centre[s["id"]].buffer(widths[s["id"]][0], cap_style=2, join_style=2, mitre_limit=3) for s in streets])
    road = road.buffer(1.5, join_style=1).buffer(-1.5, join_style=1)          # kerb returns at the corners
    walk_full = unary_union([centre[s["id"]].buffer(sum(widths[s["id"]]), cap_style=2, join_style=2, mitre_limit=3)
                             for s in streets if widths[s["id"]][1] > 0])
    walk_full = walk_full.buffer(1.0, join_style=1).buffer(-1.0, join_style=1)
    walk = walk_full.difference(road)
    return streets, centre, widths, road, walk_full, walk


def walkable_grid_rects(plan, layout, walk_full=None):
    """The rectangles the generator grounds walkable areas on (park, back lot, car parks), stretched to the sidewalks
    as its Snap does. Nothing else may lie on them: a lot's ground there is not walkable and would close them off."""
    if walk_full is None:
        walk_full = street_shapes(plan, layout)[4]
    layout_areas = {a["id"]: a for a in layout.get("areas", [])}
    out = {}
    for a in plan["areas"]:
        o = a.get("outline")
        if not o or len(o) < 3 or not (a["kind"] in GRID_AREAS or a["id"] in GRID_AREA_IDS):
            continue
        r = list(Polygon(o).buffer(0).bounds)
        if layout_areas.get(a["id"], {}).get("walkable"):
            # The park keeps the plan's own railings, with its gates walked to (gate_paths): stretched to the far
            # sidewalks it would swallow the houses and verges round it.
            if a["kind"] != "park":
                r = snap(r, walk_full, 12.0)
            out[a["id"]] = box(*r)
    return out


def gate_paths(plan, layout, walk=None, road=None):
    """A walkable path from each gate of a walkable area out to the sidewalk, where the area's own ground stops short
    of the street (the cemetery lies up the hill behind its gate on Ridge)."""
    if walk is None or road is None:
        _, _, _, road, _, walk = street_shapes(plan, layout)
    outlines = {a["id"]: Polygon(a["outline"]).buffer(0) for a in plan["areas"] if len(a.get("outline") or []) >= 3}
    out = {}
    for a in layout.get("areas", []):
        P = outlines.get(a["id"])
        if P is None or not a.get("walkable") or not a.get("gates"):
            continue
        if a.get("kind") in GRID_AREAS or a["id"] in GRID_AREA_IDS:
            P = box(*P.bounds)                                   # the generator rails the rectangle round it
        paths = []
        for gx, gz in a["gates"]:
            g = Point(gx, gz)
            if P.buffer(-1.0).contains(g) or g.distance(walk) > 12.0:
                continue                                         # a gate onto back yards: no path is cut through them
            s0 = nearest_points(g, walk)[1]
            # Straight on from the sidewalk through the gate, as a path is laid; across to the nearest edge if that misses.
            r0 = nearest_points(g, road)[1]                      # away from the road, through the gate
            dx, dz = gx - r0.x, gz - r0.y
            dl = math.hypot(dx, dz)
            e = None
            if dl > 0.3 and g.distance(e0 := nearest_points(g, P.buffer(-1.5))[1]) < 60:
                ray = LineString([(gx, gz), (gx + dx / dl * 120, gz + dz / dl * 120)]).intersection(P.buffer(-1.5))
                if not ray.is_empty:
                    e = min((Point(c) for gg in getattr(ray, "geoms", [ray]) for c in gg.coords), key=g.distance)
            if e is None:
                e = nearest_points(g, P.buffer(-1.5))[1]
            pts = [(s0.x, s0.y)] + ([(gx, gz)] if g.distance(s0) > 0.5 and g.distance(e) > 0.5 else []) + [(e.x, e.y)]
            paths.append(LineString(pts).buffer(1.3, cap_style=2, join_style=2))
        if paths:
            out[a["id"]] = unary_union(paths)
    return out


def kept_clear(plan, layout):
    """Ground no lot may lie on: the walkable grid rectangles and the gate paths."""
    _, _, _, road, walk_full, walk = street_shapes(plan, layout)
    return list(walkable_grid_rects(plan, layout, walk_full).values()) + list(gate_paths(plan, layout, walk, road).values())


SIDEWALK_MAT = {"core": "concrete", "flats": "sidewalk_flats", "ridge": "sidewalk_ridge", "rail": "sidewalk_rail"}


def walk_by_district(streets, centre, widths, walk, curb):
    """The sidewalk, laid in each district's own way: the core's kept slab, the Flats' older grey, Ridge's mossy slab,
    tarmac on the rail side. Where two streets' sidewalks meet, the busier district's wins (core, then Flats)."""
    rank = {"core": 0, "flats": 1, "ridge": 2, "rail": 3}
    left, pieces = walk, {}
    for s in sorted(streets, key=lambda s: rank.get(s.get("district"), 9)):
        band = centre[s["id"]].buffer(sum(widths[s["id"]]) + 1.5, cap_style=2, join_style=2, mitre_limit=3)
        g = left.intersection(band)
        if g.is_empty:
            continue
        mat = SIDEWALK_MAT.get(s.get("district"), "concrete")
        pieces[mat] = unary_union([pieces[mat], g]) if mat in pieces else g
        left = left.difference(band)
    if not left.is_empty:
        pieces["concrete"] = unary_union([pieces["concrete"], left]) if "concrete" in pieces else left
    return [{"mat": m, "y": R2(curb), "tris": tris_of(g), "walk": True} for m, g in pieces.items()]


def build_streets(plan, layout, lots_out, door_ways, lots_out_alleys=()):
    curb = layout.get("curb_height", 0.15)
    lot_y = curb - 0.03
    rng = random.Random(1108)

    streets, centre, widths, road, walk_full, walk = street_shapes(plan, layout)
    streetscape = unary_union([road, walk])

    # ---- Areas ----
    layout_areas = {a["id"]: a for a in layout.get("areas", [])}
    area_ground, area_rects, grid_rects = [], {}, []
    grid = walkable_grid_rects(plan, layout, walk_full)
    for a in plan["areas"]:
        o = a.get("outline")
        if not o or len(o) < 3:
            continue
        P = Polygon(o).buffer(0)
        if a["kind"] in GRID_AREAS or a["id"] in GRID_AREA_IDS:
            g = grid.get(a["id"]) or box(*P.bounds)
            grid_rects.append(g)
            area_rects[a["id"]] = [R2(v) for v in g.bounds]
            continue
        mat, y = AREA_GROUND.get(a["kind"], ("rough_grass", None))
        area_rects[a["id"]] = inscribed_rect(P.difference(streetscape.buffer(1.0)) if a["kind"] != "water" else P)
        if mat is None:
            continue
        if a["kind"] in ("field", "meadow"):
            # A grass verge and the ditch line between the road and the plough: nobody ploughs to the kerb.
            P = P.difference(streetscape.buffer(4.5))
        area_ground.append((a["id"], a["kind"], P, mat, lot_y if y is None else y))
    # Later areas in the plan lie on earlier ones; streets lie on all of them.
    claimed = unary_union([streetscape] + grid_rects)
    pieces = []
    for aid, kind, P, mat, y in reversed(area_ground):
        g = P.difference(claimed)
        if g.is_empty:
            continue
        pieces.append((aid, kind, g, mat, y))
        claimed = unary_union([claimed, g])
    pieces.reverse()

    # ---- The land under everything else, at lot level, less the rooms that can be entered ----
    bx, bz = layout.get("bounds_x", [-460, 440]), layout.get("bounds_z", [-470, 380])
    world = box(bx[0] - 200, bz[0] - 200, bx[1] + 200, bz[1] + 200)
    enter = []
    lp = {p["id"]: p for p in layout.get("places", [])}
    for p in plan["places"]:
        q = lp.get(p["id"], {})
        if not (p.get("footprint") and q.get("enterable") and p.get("door") and p.get("facing") and p.get("center")):
            continue
        # Only under the building the game raises there (its frontage and depth back from the door's front line),
        # so no hole opens beside a building smaller than the plan's footprint.
        fx, fz = p["facing"]; fl = math.hypot(fx, fz) or 1.0
        fx, fz = fx / fl, fz / fl
        cx, cz = p["center"]; dx, dz = p["door"]
        # The game stands the building on its footprint's front edge (PlanFrame), not on the door, which may sit
        # on a step a metre out from it; the hole follows the building.
        k = max((x - cx) * fx + (z - cz) * fz for x, z in p["footprint"])
        kd = (dx - cx) * fx + (dz - cz) * fz                   # the door, on its step out front: the hole runs out to it,
        ext = max(0.0, kd - k) + 0.3                            # so no lot ground lies across the threshold
        mx, mz = cx + fx * k, cz + fz * k                       # the middle of the front
        tx, tz = -fz, fx
        hw, dp = q.get("frontage", 14) / 2, q.get("depth", 10)
        rect = Polygon([(mx - tx * hw + fx * ext, mz - tz * hw + fz * ext), (mx + tx * hw + fx * ext, mz + tz * hw + fz * ext),
                        (mx + tx * hw - fx * dp, mz + tz * hw - fz * dp), (mx - tx * hw - fx * dp, mz - tz * hw - fz * dp)])
        enter.append(rect.buffer(-0.1))
    # The alleys: walkable ground of their own, at sidewalk level, under the gravel and old asphalt the lots lay on them.
    alley_ground = {}
    for a in lots_out_alleys:
        g = LineString(a["points"]).buffer(a["width"] / 2 + 0.25, cap_style=2).difference(streetscape)
        mat = "asphalt_old" if a.get("surface") == "patched_asphalt" else "gravel"
        alley_ground[mat] = unary_union([alley_ground[mat], g]) if mat in alley_ground else g
    paths = gate_paths(plan, layout, walk, road)
    for aid, g in paths.items():
        g = g.difference(claimed)
        alley_ground["gravel"] = unary_union([alley_ground["gravel"], g]) if "gravel" in alley_ground else g
    alleys_u = unary_union(list(alley_ground.values())) if alley_ground else Polygon()
    land = world.difference(claimed).difference(alleys_u).difference(unary_union(enter) if enter else Polygon())

    walkable_areas = {a["id"] for a in plan["areas"] if a.get("walkable") or layout_areas.get(a["id"], {}).get("walkable")}
    land_piece = {"mat": "ground", "y": R2(lot_y), "tris": tris_of(land, 6.0), "walk": False}
    ground = [{"mat": "asphalt", "y": 0.0, "tris": tris_of(road), "walk": True}] + \
        walk_by_district(streets, centre, widths, walk, curb) + [land_piece]
    for mat, g in alley_ground.items():
        ground.append({"mat": mat, "y": R2(curb), "tris": tris_of(g, 3.0), "walk": True})
    for aid, kind, g, mat, y in pieces:
        ground.append({"mat": mat, "y": R2(y), "tris": tris_of(g, 5.0), "area": aid, "walk": aid in walkable_areas})
    # The strip a snapped rectangle leaves short of the sidewalk (Snap stops half a metre off it) is walked over.
    gaps = [r.buffer(0.7, join_style=2).intersection(walk_full.buffer(0.7, join_style=2)).difference(r).difference(streetscape)
            for r in grid.values()]
    gaps = unary_union([g for g in gaps if not g.is_empty]) if gaps else Polygon()
    if not gaps.is_empty:
        ground.append({"mat": "ground", "y": R2(lot_y), "tris": tris_of(gaps, 2.0), "walk": True})
        land = land.difference(gaps)
        land_piece["tris"] = tris_of(land, 6.0)

    # ---- Upright faces: kerbs where road meets sidewalk, and drops where low ground meets the land ----
    walls = []
    kerb_line = road.boundary.intersection(walk_full.buffer(0.05))
    cuts = kerb_cuts(lots_out, road, walk, centre, widths)
    if cuts:
        cut_u = unary_union([c.buffer(0.01) for c in cuts])
        walls += walls_of(kerb_line.intersection(cut_u), -0.05, curb, "concrete_old", 3.0)   # the drive's worn lip
        kerb_line = kerb_line.difference(cut_u)
    walls += walls_of(kerb_line, -0.05, curb, "curb", 3.0)
    # Road edges with no sidewalk drop from the land to the road.
    bare = road.boundary.difference(walk_full.buffer(0.05))
    walls += walls_of(bare, -0.05, lot_y, "dirt", 4.0)
    for aid, kind, g, mat, y in pieces:
        if y < lot_y - 0.04:
            edge = g.boundary.intersection(land.buffer(0.05))
            walls += walls_of(edge, y - 0.05, lot_y, "dirt" if kind not in ("water", "ponds") else "stone", 4.0)

    # Kerb cuts: the sidewalk ramps down to the road where a drive crosses it.
    for c in cuts:
        ground.append({"mat": "concrete_old", "y": R2(curb + 0.004), "tris": tris_of(c.intersection(walk), 2.0), "walk": False})

    paint = street_paint(streets, centre, widths, road, walk, lots_out, curb, rng)
    things = street_things(plan, layout, streets, centre, widths, road, walk, lots_out, door_ways, curb, rng)
    return {"ground": [g for g in ground if g["tris"]], "walls": walls, "paint": paint, "things": things,
            "area_rects": {k: v for k, v in area_rects.items() if v}}


def snap(r, walk_full, most):
    """The generator's Snap: each side of a walkable rectangle runs out to a sidewalk within reach of it."""
    x0, z0, x1, z1 = r
    def reach(strip_of):
        for k in range(1, int(most * 2) + 1):
            if strip_of(k * 0.5).intersects(walk_full):
                return k * 0.5
        return None
    d = reach(lambda t: box(x0 - t, z0 + 0.5, x0 - t + 0.5, z1 - 0.5))
    if d is not None: x0 -= d - 0.5
    d = reach(lambda t: box(x1 + t - 0.5, z0 + 0.5, x1 + t, z1 - 0.5))
    if d is not None: x1 += d - 0.5
    d = reach(lambda t: box(x0 + 0.5, z0 - t, x1 - 0.5, z0 - t + 0.5))
    if d is not None: z0 -= d - 0.5
    d = reach(lambda t: box(x0 + 0.5, z1 + t - 0.5, x1 - 0.5, z1 + t))
    if d is not None: z1 += d - 0.5
    return [x0, z0, x1, z1]


def frontage_upkeep(lots_out):
    """Each lot's polygon and upkeep, for wear on the sidewalk in front of it."""
    return [(Polygon(o["outline"]).buffer(0), o.get("upkeep", 0.5), bool(o.get("vacant"))) for o in lots_out]


def kerb_cuts(lots_out, road, walk, centre, widths):
    """Where a drive or a garage on the street side crosses the sidewalk to the road."""
    cuts = []
    near = walk.buffer(0.5)
    for o in lots_out:
        P = Polygon(o["outline"]).buffer(0)
        if not P.buffer(1.0).intersects(walk):
            continue
        drives = [Polygon(it["geom"]).buffer(0) for it in o.get("items", [])
                  if it["kind"] in ("parking_pad", "drive_strips", "garage") and "geom" in it]
        drives += [Polygon([(g["tris"][i], g["tris"][i + 1]) for i in range(0, 6, 2)]).buffer(0)
                   for g in o.get("ground", []) if g["kind"] in ("parking_pad", "drive_strips", "concrete_pad") and len(g["tris"]) >= 6]
        for dv in drives:
            if dv.is_empty or dv.distance(walk) > 3.0:
                continue
            q = nearest_points(dv, walk)[1]
            r = nearest_points(q, road)[1]
            dx, dz = q.x - r.x, q.y - r.y
            L = math.hypot(dx, dz) or 1.0
            nx, nz = dx / L, dz / L
            tx, tz = -nz, nx
            w = 1.6
            poly = Polygon([(r.x - tx * w, r.y - tz * w), (r.x + tx * w, r.y + tz * w),
                            (r.x + tx * w + nx * 4, r.y + tz * w + nz * 4), (r.x - tx * w + nx * 4, r.y - tz * w + nz * 4)])
            cuts.append(poly.intersection(walk.buffer(0.1)))
            break
    return [c for c in cuts if not c.is_empty]


def street_paint(streets, centre, widths, road, walk, lots_out, curb, rng):
    """Lines where the borough painted them, mends in the asphalt, and the sidewalk as the lots in front of it keep it."""
    out = {}
    add = lambda mat, y, t: out.setdefault((mat, y), []).extend(t)
    junctions = []
    for s in streets:
        for t in streets:
            if s["id"] < t["id"]:
                x = centre[s["id"]].intersection(centre[t["id"]])
                for g in getattr(x, "geoms", [x]):
                    if g.geom_type == "Point":
                        junctions.append(g)
    jz = unary_union([j.buffer(12) for j in junctions]) if junctions else Polygon()
    for s in streets:
        rh, sw = widths[s["id"]]
        line = centre[s["id"]]
        L = line.length
        # A centre line on the town's through streets, dashed, worn thin.
        if rh * 2 >= 7 and s["id"] in ("mill", "mill_west", "mill_east", "corbin_road", "depot", "tanner", "ash", "court", "garrow"):
            u = 4.0
            while u < L - 4:
                a, b = line.interpolate(u), line.interpolate(u + 3)
                if not jz.contains(a) and rng.random() > 0.12:
                    d = (b.x - a.x, b.y - a.y); n = (-d[1] / 3, d[0] / 3)
                    add("road_line", 0.012, rect_quad((a.x, a.y), (d[0] / 3, d[1] / 3), n, 0, 3, -0.06, 0.06))
                u += 9.0
        # Mends: long patches in the wheel tracks, more where nobody has paid for the street in years.
        u = rng.uniform(4, 14)
        while u < L - 6:
            a, b = line.interpolate(u), line.interpolate(min(L, u + 1))
            d = (b.x - a.x, b.y - a.y); dl = math.hypot(*d) or 1
            d = (d[0] / dl, d[1] / dl); n = (-d[1], d[0])
            v = rng.choice([-1, 1]) * rng.uniform(0.6, max(0.7, rh - 1.0))
            ln, wd = rng.uniform(1.2, 4.5), rng.uniform(0.5, 1.3)
            add("asphalt_mend", 0.006, rect_quad((a.x, a.y), d, n, 0, ln, v - wd / 2, v + wd / 2))
            if rng.random() < 0.4:
                add("crack", 0.007, rect_quad((a.x, a.y), d, n, ln, ln + rng.uniform(2, 6), v - 0.02, v + 0.02))
            u += rng.uniform(8, 22)
        # Manholes on the crown.
        u = 19.0
        while u < L:
            a = line.interpolate(u)
            r = 0.42
            pts = [(a.x + r * math.cos(k * math.pi / 5), a.y + r * math.sin(k * math.pi / 5)) for k in range(10)]
            for k in range(10):
                add("metal_dark", 0.008, [R2(v) for pt in (pts[k], pts[(k + 1) % 10], (a.x, a.y)) for v in pt])
            u += 47.0
    # The sidewalk, slab by slab, as the lot it fronts keeps it.
    fronts = frontage_upkeep(lots_out)
    for s in streets:
        rh, sw = widths[s["id"]]
        if sw < 1.0:
            continue
        line = centre[s["id"]]
        L = line.length
        for side in (1, -1):
            u = 0.75
            while u < L - 0.75:
                a, b = line.interpolate(u), line.interpolate(min(L, u + 0.5))
                d = (b.x - a.x, b.y - a.y); dl = math.hypot(*d) or 1
                d = (d[0] / dl, d[1] / dl); n = (-d[1] * side, d[0] * side)
                mid = Point(a.x + n[0] * (rh + sw / 2), a.y + n[1] * (rh + sw / 2))
                if not walk.contains(mid):
                    u += 1.5; continue
                up, vac = 0.6, False
                for P, upk, v in fronts:
                    if P.distance(mid) < sw + 1.0:
                        up, vac = upk, v; break
                neglect = 1.0 - (0.3 if vac else up)
                roll = rng.random()
                y = R2(curb + 0.004)
                if roll < 0.05 + 0.22 * neglect:
                    add("walk_stain", y, blot((a.x, a.y), d, n, rh, sw, rng))     # darker where rain and leaves sat
                elif roll < 0.08 + 0.30 * neglect:
                    add("concrete_old", y, rect_quad((a.x, a.y), d, n, -0.72, 0.72, rh + 0.08, rh + sw - 0.05))
                elif roll < 0.09 + 0.32 * neglect:
                    add("concrete_patch", y, rect_quad((a.x, a.y), d, n, -0.72, 0.72, rh + 0.08, rh + sw - 0.05))   # a slab replaced
                if rng.random() < 0.06 + 0.25 * neglect:                   # a crack, wandering across
                    v0 = rh + 0.1
                    u0 = rng.uniform(-0.5, 0.5)
                    while v0 < rh + sw - 0.3:
                        v1 = min(rh + sw - 0.1, v0 + rng.uniform(0.3, 0.7)); u1 = u0 + rng.uniform(-0.25, 0.25)
                        add("crack", R2(curb + 0.006), seg_quad((a.x, a.y), d, n, u0, v0, u1, v1, 0.018))
                        v0, u0 = v1, u1
                if rng.random() < 0.10 + 0.55 * neglect:                   # grass coming up in the joint, in tufts
                    for _ in range(rng.randint(1, 1 + int(4 * neglect))):
                        v = rng.uniform(rh + 0.2, rh + sw - 0.2); ln = rng.uniform(0.12, 0.45)
                        add("moss", R2(curb + 0.005), rect_quad((a.x, a.y), d, n, 0.72, 0.78, v, v + ln))
                u += 1.5
    return [{"mat": k[0], "y": k[1], "tris": v} for k, v in out.items()]


def pilot_views():
    """The pilot's fixed review cameras: nothing parked or stood in the first 14 m of what each one looks at."""
    import re
    from pathlib import Path
    cs = Path(__file__).resolve().parents[2] / "Assets/Town/Editor/TownPilotShots.cs"
    if not cs.exists():
        return []
    out = []
    num = r"(-?[\d.]+)f"
    for m in re.finditer(r"Eye\(cam, new Vector3\(%s, %s, %s\), new Vector3\(%s, %s, %s\)" % ((num,) * 6), cs.read_text()):
        x, y, z, tx, ty, tz = (float(v) for v in m.groups())
        if y > 6:
            continue                                  # an air view
        dx, dz = tx - x, tz - z; L = math.hypot(dx, dz) or 1
        far = (x + dx / L * 14, z + dz / L * 14)
        out.append(LineString([(x, z), far]).buffer(3.0))
    return out


def street_things(plan, layout, streets, centre, widths, road, walk, lots_out, door_ways, curb, rng):
    """Poles with their wires, streetlights, parked cars and the sidewalk clutter, each where the old generator would put
    them along a straight street, but along the plan's lines and clear of junctions, doors, walks and bus stops."""
    fill = layout.get("fill", {})
    things = []
    junction = []
    for s in streets:
        for t in streets:
            if s["id"] != t["id"]:
                x = centre[s["id"]].intersection(centre[t["id"]].buffer(sum(widths[t["id"]]) + 1.5))
                if not x.is_empty:
                    junction.append(x.buffer(sum(widths[s["id"]]) + 1.5))
    jz = unary_union(junction) if junction else Polygon()
    keep_clear = unary_union([w.buffer(0.6) for w in door_ways] + [jz] + pilot_views())
    stops = []
    for p in plan["places"]:
        if p.get("door"):
            keep_clear = keep_clear.union(Point(p["door"]).buffer(2.0))
        lpl = next((q for q in layout.get("places", []) if q["id"] == p["id"]), {})
        if lpl.get("prop") == "bus_shelter" and p.get("door"):
            stops.append(Point(p["door"]))
    # Where a street runs out past the last lots, between fields, the streetlights stop: the borough lit only where
    # people lived. The poles carry on.
    built = unary_union([Polygon(l["outline"]).buffer(0) for l in lots_out]).buffer(35.0) if lots_out else Polygon()
    used = []

    def free(x, z, r=1.3):
        if keep_clear.contains(Point(x, z)):
            return False
        for (ux, uz) in used:
            if abs(ux - x) < r and abs(uz - z) < r:
                return False
        return True

    def frame(line, u):
        L = line.length
        a, b = line.interpolate(max(0, u - 0.5)), line.interpolate(min(L, u + 0.5))
        d = (b.x - a.x, b.y - a.y); dl = math.hypot(*d) or 1
        d = (d[0] / dl, d[1] / dl)
        c = line.interpolate(u)
        return (c.x, c.y), d

    def yaw_of(n):
        # The generator's Yaw(n): facing back along -n, in degrees about up, 0 = +z.
        return R2(math.degrees(math.atan2(-n[0], -n[1])) % 360)

    for s in streets:
        rh, sw = widths[s["id"]]
        line = centre[s["id"]]
        L = line.length
        if rh * 2 < 6:
            continue
        y = R2(curb) if sw >= 1 else R2(curb - 0.03)
        curb_v = rh + (0.5 if sw >= 1 else 0.9)
        chain = "%s_poles" % s["id"]
        if fill.get("poles", True):
            u = 12.0
            while u < L:
                c, d = frame(line, u)
                n = (d[1], -d[0])
                x, z = c[0] + n[0] * curb_v, c[1] + n[1] * curb_v
                if free(x, z, 0.8) and not road.contains(Point(x, z)):
                    things.append({"kind": "pole", "x": R2(x), "z": R2(z), "y": y, "yaw": yaw_of(n), "chain": chain, "collide": sw >= 1})
                    used.append((x, z))
                u += 34.0
        if fill.get("streetlights", True):
            u = 27.0
            while u < L:
                c, d = frame(line, u)
                n = (-d[1], d[0])
                x, z = c[0] + n[0] * curb_v, c[1] + n[1] * curb_v
                if free(x, z, 0.8) and not road.contains(Point(x, z)) and built.contains(Point(x, z)):
                    things.append({"kind": "streetlight", "x": R2(x), "z": R2(z), "y": y, "yaw": yaw_of(n), "collide": sw >= 1})
                    used.append((x, z))
                u += 44.0
        # Parked cars, kept out of junctions and away from bus stops.
        cars = fill.get("cars", 0)
        if cars and sw >= 1:
            mean = 100.0 / cars
            for side in (1, -1):
                if rh * 2 < 7 and side == -1:
                    continue
                u = rng.random() * mean
                while u < L - 3:
                    c, d = frame(line, u)
                    n = (-d[1] * side, d[0] * side)
                    x, z = c[0] + n[0] * (rh - 1.02), c[1] + n[1] * (rh - 1.02)
                    if u > 3 and not jz.contains(Point(x, z)) and all(st.distance(Point(x, z)) > 9 for st in stops):
                        things.append({"kind": "car", "x": R2(x), "z": R2(z), "y": 0.0, "yaw": R2((yaw_of(n) + rng.uniform(-1.5, 1.5)) % 360), "collide": True})
                    u += 6.2 + rng.random() * max(1.0, mean * 2 - 12.4)
        # Sidewalk clutter on the streets wide enough for it.
        if fill.get("clutter", True) and sw >= 2:
            def at(kind, u, side):
                if u < 1 or u > L - 1:
                    return
                c, d = frame(line, u)
                n = (-d[1] * side, d[0] * side)
                x, z = c[0] + n[0] * (rh + 0.5), c[1] + n[1] * (rh + 0.5)
                if free(x, z):
                    things.append({"kind": kind, "x": R2(x), "z": R2(z), "y": R2(curb), "yaw": yaw_of(n), "collide": True})
                    used.append((x, z))
            u = 9.0
            while u < L:
                at("sign_post", u, 1); at("sign_post", u + 13, -1); u += 27.0
            for start, step, kind in ((31, 73, "hydrant"), (47, 89, "newspaper_box"), (66, 131, "payphone"), (21, 57, "bin")):
                u = float(start)
                while u < L:
                    at(kind, u, 1 if (int(u / step) & 1) == 0 else -1)
                    u += step
    return things
