"""Turn the town plan into the layout file the town generator reads.

    python Tools/Town/build_layout.py [output.json]

Reads Docs/Town/harlan_mills.json (the design, owned by the town plan) and writes
Assets/StreamingAssets/Data/town/harlan_mills.json. Positions, sizes, ids and anchors come from the plan
untouched. This script only adds what the plan does not say: how each named building looks (LOOKS below),
a few small walkable yards, the seed, and the weather. Run it again whenever the plan changes.
"""
import json, re, sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[2]
PLAN = ROOT / "Docs" / "Town" / "harlan_mills.json"
OUT = ROOT / "Assets" / "StreamingAssets" / "Data" / "town" / "harlan_mills.json"

# id: looks for a named place. style is shop, house, civic or warehouse.
LOOKS = {
    "flats_tyler": dict(style="civic", wall="brick_brown"),
    "diner": dict(style="shop", wall="brick_tan", sign="LAMPLIGHT DINER", awning="awning_red", height=7.2),
    "laundromat": dict(style="shop", wall="brick_red", sign="WASH-O-MAT", door_offset=-1.5),
    "hardware": dict(style="shop", wall="brick_grey", sign="KESSLER'S HARDWARE", awning="awning_green"),
    "sam_house": dict(style="house", wall="siding_grey"),
    "annex": dict(style="civic", wall="stone", sign="CORBIN COUNTY ANNEX"),
    "savings_loan": dict(style="civic", wall="stone", sign="SAVINGS AND LOAN"),
    "library": dict(style="civic", wall="brick_red", sign="HARLAN MILLS PUBLIC LIBRARY", height=4.4),
    "flats_elena": dict(style="civic", wall="brick_red"),
    "rialto": dict(style="shop", wall="stucco", sign="R  A L T O", vacant=True, height=9.5),
    "ames_house": dict(style="house", wall="siding_cream"),
    "kessler_house": dict(style="house", wall="siding_green"),
    "okafor_house": dict(style="house", wall="siding_blue"),
    "dani_flat": dict(style="shop", wall="brick_brown", vacant=True),
    "bar": dict(style="shop", wall="brick_brown", sign="THE MILLRACE"),
    "marcus_duplex": dict(style="house", wall="siding_white"),
    "bus_depot": dict(style="warehouse", wall="siding_grey", sign="COUNTY TRANSIT", height=6.5, feature="bus"),
    "dales_garage": dict(style="shop", wall="stucco", sign="DALE'S AUTO AND PARTS", height=4.6),
    "warehouse": dict(style="warehouse", wall="siding_grey", sign="TRI-COUNTY FREIGHT", height=9.0, room_width=9, room_depth=7),
    "bodega": dict(style="shop", wall="brick_tan", sign="SUNNY'S CORNER MARKET", awning="awning_green"),
    "school": dict(style="civic", wall="brick_red", sign="HARLAN MILLS CONSOLIDATED SCHOOL"),
    "church": dict(style="civic", wall="stone", sign="ST. BRIGID'S", feature="steeple", height=9.0),
}
# Spots that get more than an anchor.
SPOT_PROPS = {"level_crossing": "crossing", "last_streetlight": "streetlight", "footbridge": "footbridge"}

# Places where the player can sit and let time pass. The plan's own "wait" marks are kept too.
WAIT = {"bench", "bus_stop", "diner", "library", "laundromat", "bar", "ridge_lookout", "stop_depot", "stop_school",
        "stop_pell", "stop_park", "park"}

# Small walkable yards the plan describes in words.
EXTRA_AREAS = [
    dict(id="annex_car_park", name="Annex car park", kind="car_park", outline=[[-52, -19.5], [-39.5, -19.5], [-39.5, -7.5], [-52, -7.5]], walkable=True, anchor="annex_car_park"),
    dict(id="rail_yard_apron", name="Rail yard gate apron", kind="apron", outline=[[-233, 107], [-222, 107], [-222, 117], [-233, 117]], walkable=True, anchor="rail_yard"),
]

PLACE_KEYS = ["id", "name", "district", "street", "at", "side", "kind", "frontage", "depth", "storeys", "enterable",
              "public", "interior", "prop", "doors", "anchor"]
BUILT_INTERIORS = {"diner", "library"}


def clean_anchor(text):
    return re.match(r"[a-z0-9_]+", text).group(0)


def main():
    plan = json.loads(PLAN.read_text(encoding="utf-8"))
    out = {
        "id": plan["id"], "name": plan["name"], "seed": 1108, "curb_height": 0.15, "overrun": 120,
        "bounds_x": [-460, 440], "bounds_z": [-470, 380],
        "streets": [{k: s[k] for k in ("id", "name", "district", "start", "end", "road_width", "sidewalk_width")} for s in plan["streets"]],
        "districts": [{k: d[k] for k in ("id", "name", "outline", "filler")} for d in plan["districts"]],
        "edges": [{k: e[k] for k in ("street", "area", "at", "kind") if k in e} for e in plan["edges"]],
        "places": [], "areas": [],
    }
    for p in plan["places"]:
        q = {k: p[k] for k in PLACE_KEYS if k in p}
        q["doors"] = [{"anchor": d["anchor"], "offset": d["offset"]} for d in p.get("doors", [])]
        if p.get("extra_anchors"):
            q["extra_anchors"] = [clean_anchor(a) for a in p["extra_anchors"]]
        if q.get("interior") not in BUILT_INTERIORS and q.get("enterable"):
            q["interior"] = "empty"          # the room is there; its furniture is a later job
        q.update(LOOKS.get(p["id"], {}))
        if p.get("wait") or p["id"] in WAIT:
            q["wait"] = True
        if p["id"] in SPOT_PROPS:
            q["prop"] = SPOT_PROPS[p["id"]]
        out["places"].append(q)
    for a in plan["areas"] + EXTRA_AREAS:
        b = {k: a[k] for k in ("id", "name", "kind", "outline", "walkable", "gates", "anchor") if k in a}
        if a.get("wait") or a["id"] in WAIT:
            b["wait"] = True
        if a["id"] == "rail_yard":
            b.pop("anchor", None)            # people stand on the apron inside the gate, not on the tracks
        out["areas"].append(b)
    out["anchors"] = [{"id": "player_spawn", "x": -9.8, "z": 6.2, "facing": 180},
                      {"id": "bus", "x": 14, "z": 2.7, "y": 0, "facing": 90}]   # where Sam's bus pulls in
    out["fill"] = {"enabled": True, "poles": True, "streetlights": True, "cars": 4, "clutter": True}
    out["atmosphere"] = {"fog": [0.70, 0.72, 0.71], "sky": [0.80, 0.81, 0.80], "ambient": [0.60, 0.61, 0.62],
                         "fog_density": 0.011, "sun_intensity": 0.55}
    target = Path(sys.argv[1]) if len(sys.argv) > 1 else OUT
    target.parent.mkdir(parents=True, exist_ok=True)
    target.write_text(json.dumps(out, indent=1), encoding="utf-8")
    print("wrote", target, "-", len(out["streets"]), "streets,", len(out["places"]), "places,", len(out["areas"]), "areas")


if __name__ == "__main__":
    main()
