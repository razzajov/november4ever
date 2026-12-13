"""
Writes the game's layout file from the town plan (Docs/TownMap/street-pass.md).

    python Tools/Town/plan_to_layout.py

The plan (Docs/Town/harlan_mills.json) owns where things are: street lines, where each named place stands and which
way it faces, the outlines of the areas, the railway and the bypass, and where the streets end. The layout
(Assets/StreamingAssets/Data/town/harlan_mills.json) keeps what the game added on top: how each place is built (style,
wall, sign, interior, rooms, extra doors and anchors), the fill, the atmosphere, the bus, the pockets and the terrain.
Running it twice gives the same file.
"""

import json
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PLAN = ROOT / "Docs" / "Town" / "harlan_mills.json"
LAYOUT = ROOT / "Assets" / "StreamingAssets" / "Data" / "town" / "harlan_mills.json"


def r2(v):
    return round(float(v), 2)


def main():
    plan = json.loads(PLAN.read_text())
    raw = LAYOUT.read_text()
    layout = json.loads(raw)

    # Streets: the plan's lines. Start and end stay, for code that only knows a straight street.
    old = {s["id"]: s for s in layout["streets"]}
    streets = []
    for s in plan["streets"]:
        pts = [[r2(x), r2(z)] for x, z in s["points"]]
        e = dict(old.get(s["id"], {}))
        e.update({"id": s["id"], "name": s["name"], "district": s.get("district", e.get("district", "")),
                  "start": pts[0], "end": pts[-1], "points": pts,
                  "road_width": s["road_width"], "sidewalk_width": s.get("sidewalk_width", 0)})
        streets.append(e)
    layout["streets"] = streets

    # Places: the plan's position and facing; the game's description of the building.
    pp = {p["id"]: p for p in plan["places"]}
    for p in layout["places"]:
        q = pp.get(p["id"])
        if not q:
            continue
        p["street"], p["at"], p["side"] = q["street"], q["at"], q["side"]
        for k in ("center", "door", "facing", "footprint"):
            if q.get(k) is not None:
                v = q[k]
                p[k] = [[r2(a), r2(b)] for a, b in v] if k == "footprint" else [r2(x) for x in v]

    # Back doors: the plan says where each stands and who may use it; the game builds it in the back wall.
    backs = {b["place"]: b for b in plan.get("back_doors", [])}
    for p in layout["places"]:
        b = backs.get(p["id"])
        if b and b.get("door"):
            from shapely.geometry import LineString as _L, Point as _P
            line = _L(b["points"])
            out = line.length - line.project(_P(b["door"]))
            e = {"id": b["id"], "at": [r2(b["door"][0]), r2(b["door"][1])], "who": b.get("who", "anyone"),
                 "to": [r2(b["points"][-1][0]), r2(b["points"][-1][1])], "to_metres": r2(out)}
            if b.get("propped"):
                e["propped"] = True
            p["back_door"] = e
        else:
            p.pop("back_door", None)

    # Areas: the plan's outlines, with what the game knows about each kept (gates, anchors, waiting spots).
    la = {a["id"]: a for a in layout["areas"]}
    lines = {}
    for k, l in plan.get("lines", {}).items():
        for x in (l if isinstance(l, list) else [l]):
            lines[x.get("id", k)] = x
            lines[k] = x
    areas = []
    for a in plan["areas"]:
        e = dict(la.get(a["id"], {}))
        e.update({"id": a["id"], "name": a["name"], "kind": a["kind"], "outline": [[r2(x), r2(z)] for x, z in a["outline"]]})
        e.setdefault("walkable", bool(a.get("walkable", False)))
        line = lines.get(a.get("from_line") or "")
        if line:
            e["line"] = [[r2(p[0]), r2(p[1])] for p in line["points"]]
            if line.get("width"):
                e["line_width"] = line["width"]
            if line.get("tracks"):
                e["tracks"] = line["tracks"]
        if a.get("stack"):
            e["stack"] = a["stack"]
        areas.append(e)
    layout["areas"] = areas

    # Where the streets end, as the plan has it; the hidden railway exit is the game's own.
    edges = [{"street": e["street"], "at": [r2(e["at"][0]), r2(e["at"][1])], "kind": e["kind"]} for e in plan["edges"] if e.get("street")]
    edges += [e for e in layout.get("edges", []) if e.get("area")]
    layout["edges"] = edges

    # Anchors the game set on a street that the plan has moved go with the street: the nearest point of its line.
    from shapely.geometry import LineString, Point
    on_street = {"corbin_falls": "corbin_road"}
    lines_by_id = {s["id"]: LineString(s["points"]) for s in plan["streets"]}
    for a in layout.get("anchors", []):
        sid = on_street.get(a.get("id"))
        if sid in lines_by_id:
            q = lines_by_id[sid].interpolate(lines_by_id[sid].project(Point(a["x"], a["z"])))
            a["x"], a["z"] = r2(q.x), r2(q.y)

    layout["streets_from_lots"] = True
    LAYOUT.write_text(json.dumps(layout, indent=1, ensure_ascii=False) + ("\n" if raw.endswith("\n") else ""))
    print("%s: %d streets, %d places, %d areas, %d edges, streets_from_lots" % (LAYOUT.name, len(streets), len(layout["places"]), len(areas), len(edges)))


if __name__ == "__main__":
    main()
