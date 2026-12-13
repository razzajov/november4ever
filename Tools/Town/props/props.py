"""The town's generated props: one table, used for every step.

    python Tools/Town/props/props.py toml            # write project.toml for the asset pipeline
    python Tools/Town/props/props.py sheet concept   # contact sheet of the concept images -> out/_concepts.jpg
    python Tools/Town/props/props.py names           # asset names, space separated

Pipeline (ComfyUI running, GPU lock held):
    cd D:\\Projects\\Asset-Pipeline
    python -m assetpipe run D:\\Projects\\November-Forever\\Tools\\Town\\props\\project.toml --to cleanup
Then `blender -b -P Tools/Town/props/finish_props.py` writes Assets/Town/Props/<name>.fbx + .png, and the Unity
menu "November Forever/Town/Import Props" turns them into prefabs listed in the TownKit.

Structures (buildings, shelters, fences, poles) stay hand-built in code. Only things with too much shape to box
out by hand come from here.
"""
import os, sys
from pathlib import Path

HERE = Path(__file__).resolve().parent
OUT = Path(os.environ.get("NF_PROPS_OUT") or HERE / "out")       # the work files (several GB, not in git) may live elsewhere

STYLE = ("A single object alone, seen in three-quarter view from slightly above. A prop model from a 2008 open-world "
         "video game set in a run-down American small town in late autumn: realistic proportions, low-polygon 3D model "
         "with slightly angular edges, simple low-resolution photo-sourced textures, muted desaturated colours, worn, "
         "weathered and a little grimy, flat overcast lighting with no strong highlights, no cast shadow, no ground, "
         "the whole object in frame with space around it, plain flat light grey background, no text, no logos, no people.")

# name: (height m, triangles, texture px, seed, prompt)
# A name's part before the first underscore-digit is the town piece it fills: car_1..car_5 are all "car".
PROPS = {
    # ---- vehicles ----
    "car_1": (1.42, 1800, 512, 111, "An early 1990s American four-door family sedan with plain faded dark blue paint. Clean and intact with even paint, no rust, no dirt, no dents, no damage. Every window is flat opaque black glass that hides the inside. Plain grey steel wheels with black tyres, all doors closed."),
    "car_2": (1.46, 1800, 512, 112, "A 1980s American station wagon, boxy, with plain faded beige paint. Clean and intact with even paint, no rust, no dirt, no dents, no damage. Every window is flat opaque black glass that hides the inside. Plain grey steel wheels with black tyres, all doors closed."),
    "car_3": (1.78, 1800, 512, 113, "An old 1980s American pickup truck, single cab, long empty bed, plain faded dark red paint. Clean and intact with even paint, no rust, no dirt, no dents, no damage. Every window is flat opaque black glass that hides the inside. Plain grey steel wheels with black tyres, all doors closed."),
    "car_4": (1.40, 1800, 512, 114, "A small cheap 1990s three-door hatchback car with plain faded silver-grey paint. Clean and intact with even paint, no rust, no dirt, no dents, no damage. Every window is flat opaque black glass that hides the inside. Plain grey steel wheels with black tyres, all doors closed."),
    "car_5": (1.95, 1800, 512, 115, "A boxy 1990s work van with no side windows behind the front doors, plain off-white paint, a ladder rack on the roof. Clean and intact with even paint, no rust, no dirt, no dents, no damage. Every window is flat opaque black glass that hides the inside. Plain grey steel wheels with black tyres, all doors closed."),
    "car_6": (1.44, 1800, 512, 116, "A late 1990s American four-door sedan with plain faded dark green paint. Clean and intact with even paint, no rust, no dirt, no dents, no damage. Every window is flat opaque black glass that hides the inside. Plain grey steel wheels with black tyres, all doors closed."),
    # The yards' working vehicles (Jov, 2026-12-13: "some vehicles like that crane or digger is just a bunch of boxes").
    # Made the way the cars were: concept, single-picture mesh, four straight views, four-view mesh, car_lowpoly.py.
    "backhoe": (3.4, 2600, 256, 131, "A 1990s yellow backhoe loader tractor: a wide front loader bucket lowered to the ground, a small square glass cab in the middle, big black rear tyres and smaller front tyres, the digging arm at the back folded up tight over the rear. Plain faded yellow paint, clean and intact with even paint, no dirt, no rust, no damage. Every window is flat opaque black glass. No text, no logos."),
    "tow_truck": (2.8, 2800, 256, 152, "A classic 1990s American wrecker tow truck, side view from the front three-quarter: a dark navy blue medium-duty truck cab with a long hood, behind it a short black steel wrecker bed with tall tool boxes on both sides, a single heavy black boom rising from the middle of the bed and angling back over the rear with a steel hook on a chain, a folded wheel-lift under the rear bumper, an amber light bar on the cab roof, black tyres on grey steel wheels. Plain even paint, clean and intact, no rust, no dirt. Every window is flat opaque black glass. No text, no logos."),
    "box_truck": (3.3, 2400, 256, 133, "A 1990s American box truck: a white cab-over-engine delivery truck cab with a tall plain white rectangular cargo box behind it, a roll-up door at the back, dual rear wheels. Clean and intact with even paint, no rust, no dirt, no damage. Every window is flat opaque black glass. Grey steel wheels, black tyres. No text, no logos."),
    "cruiser": (1.5, 2200, 256, 134, "A late 1990s American police patrol car: a full-size four-door sedan painted plain white with black front doors and a black hood, a light bar across the roof with red and blue lenses, a push bar on the front bumper. Clean and intact with even paint, no rust, no dirt, no damage. Every window is flat opaque black glass. Black steel wheels, black tyres. No text, no logos, no badges."),
    "camper": (2.9, 2200, 256, 135, "A 1980s American travel trailer caravan, a white aluminium box with rounded front corners and one faded brown stripe along the side, a small door and two windows on the side, an A-frame tow hitch at the front on a jack stand, one axle with two wheels. Clean and intact with even paint, no rust, no damage. Every window is flat opaque black glass. No text, no logos."),
    "utility_trailer": (2.2, 1600, 256, 136, "A small enclosed cargo utility trailer from the 1990s: a plain grey sheet-metal box on a single axle with two wheels, a flat front with a V-nose, a rear ramp door, an A-frame tow hitch at the front on a jack stand. Clean and intact, no rust, no damage. No text, no logos."),
    "boat_trailer": (1.9, 2000, 256, 137, "A small 1980s aluminium fishing boat with an outboard motor tilted up, sitting on a galvanised steel boat trailer with one axle and two wheels and an A-frame tow hitch on a jack stand, a faded blue tarp half over the boat. Clean and intact, no rust, no damage. No text, no logos."),
    "forklift": (2.2, 1800, 256, 138, "A 1990s industrial forklift truck in plain faded yellow paint, an open overhead guard over the seat, the mast upright at the front with its two forks lowered to the ground, a heavy counterweight at the back, small black solid tyres. Clean and intact with even paint, no dirt, no damage. No text, no logos."),
    "motorcycle": (1.15, 1500, 256, 139, "A 1980s American cruiser motorcycle parked on its side stand, black tank and fenders, chrome engine and exhaust, wide handlebars, a worn brown leather seat. Clean and intact, no damage. No text, no logos."),
    "bus": (3.1, 3000, 512, 21, "A small-town county transit bus from the 1990s, boxy, white with one wide dark green stripe along the side, dirty, large dark side windows, one folding front door, black wheels."),
    "boxcar": (4.3, 1500, 512, 22, "A railway freight boxcar on its wheel trucks, rusty brown-red corrugated steel sides, sliding door closed, faded and streaked with rust, seen from the side at a three-quarter angle."),
    # ---- street ----
    "bench": (0.88, 500, 256, 31, "A public park bench with worn wooden slats and black cast iron ends."),
    "bin": (0.95, 900, 256, 32, "A municipal street litter bin, round dark green steel with a domed lid and a side opening, dented and dirty."),
    "hydrant": (0.72, 1000, 256, 33, "A fire hydrant, faded chipped red paint with rust."),
    "mailbox": (1.25, 400, 256, 34, "A street mail collection box, dark blue painted steel with a rounded top and a pull-down door, on four short legs, scratched and faded, no lettering."),
    "dumpster": (1.45, 600, 256, 35, "A large steel dumpster, dark green chipped paint, rust streaks, two black plastic lids closed, on small wheels."),
    "newspaper_box": (1.15, 400, 256, 36, "A coin-operated newspaper vending box on a pedestal, faded yellow steel with a glass front window, scratched."),
    "payphone": (2.05, 600, 256, 37, "A street pay telephone on a steel pedestal with a small half-open aluminium enclosure around the phone, scratched and dirty."),
    "tree": (7.5, 800, 512, 38, "A bare leafless deciduous street tree in November, thick grey-brown trunk and a few heavy bare branches, no leaves at all, no twigs thinner than a finger, simple and chunky."),
    "tree_2": (6.2, 800, 512, 39, "A bare leafless old maple tree in November, short thick dark trunk that forks low into several heavy bare limbs, no leaves at all, simple and chunky."),
    "shrub": (1.1, 500, 256, 40, "A scruffy half-dead evergreen hedge bush, dull dark green and brown, roughly box shaped."),
    "trash_bags": (0.65, 400, 256, 41, "A small heap of three full black plastic rubbish bags and one squashed cardboard box."),
    "gravestone": (0.95, 300, 256, 42, "An old weathered grey granite gravestone with a rounded top, patches of lichen, blank face with no inscription."),
    "picnic_table": (0.76, 1500, 256, 43, "A wooden park picnic table with attached bench seats, grey weathered planks."),
    "ac_unit": (0.85, 1200, 256, 44, "An outdoor air conditioning condenser unit, a beige steel box with a round fan grille on top and louvred sides, rusty at the base."),
    "vending": (1.83, 400, 256, 45, "A soft drink vending machine, tall steel box, faded red front panel with a column of buttons and a delivery slot, scratched, no brand name."),
    "ice_machine": (0.95, 400, 256, 46, "An outdoor bagged-ice freezer chest as found outside a convenience store, a tall white steel box with two insulated doors, dirty, no lettering."),
    "gas_pump": (1.9, 500, 256, 47, "An old 1980s petrol station fuel pump, a tall white and red steel cabinet with a mechanical number display and a black hose and nozzle on the side, faded and rusty."),
    "tyre_stack": (0.9, 400, 256, 48, "A stack of four old worn black car tyres."),
    "oil_drum": (0.9, 300, 256, 49, "A dented 55 gallon steel oil drum, faded blue paint with rust."),
    "pallets": (1.0, 1500, 256, 50, "A stack of six weathered wooden shipping pallets."),
    "crates": (1.1, 1200, 256, 51, "A neat stack of plain brown cardboard shipping boxes on a wooden pallet, wrapped in clear plastic film."),
    # ---- laundromat ----
    "washer": (1.1, 400, 256, 61, "A coin-operated commercial front-loading washing machine from a laundromat, steel and off-white panels, a round glass door, a coin slot on top panel, scuffed."),
    "dryer": (1.95, 500, 256, 62, "A commercial double-stack tumble dryer from a laundromat, a tall off-white steel cabinet with two large round glass doors one above the other, scuffed."),
    "laundry_cart": (0.95, 1500, 256, 63, "A laundromat rolling laundry cart, a white canvas basket on a chrome frame with four small wheels."),
    # ---- diner and kitchen ----
    "jukebox": (1.5, 1500, 256, 64, "A 1980s diner jukebox, a wood-effect and chrome cabinet with a curved glass top, lights off, worn."),
    "register": (0.45, 300, 256, 65, "An old beige electronic cash register with a keypad and a small raised display."),
    "coffee_machine": (0.55, 1200, 256, 66, "A diner drip coffee maker in stainless steel with two glass coffee pots on its warming plates."),
    "fryer": (1.15, 1500, 256, 67, "A commercial restaurant deep fat fryer, a stainless steel floor cabinet with two oil wells and two wire baskets, greasy."),
    "stove": (1.5, 500, 256, 68, "A commercial restaurant flat-top griddle range in stainless steel with an oven door below and a steel backsplash shelf above, greasy and well used."),
    "fridge": (2.0, 400, 256, 69, "A commercial upright stainless steel kitchen refrigerator with two solid doors, dented."),
    # ---- shops ----
    "grocery_shelf": (1.6, 3000, 256, 171, "One straight free-standing supermarket gondola shelf unit, long and narrow, about two metres long, shelves on both long sides fully stocked with rows of tins, boxes and packets in dull colours, white steel frame."),
    "cooler": (2.0, 500, 256, 72, "A convenience store upright drinks cooler with two glass doors, shelves inside filled with rows of bottles and cans, black frame."),
    "hardware_shelf": (2.0, 3000, 256, 73, "A double-sided hardware store shelving unit, grey steel shelves stocked with paint tins, boxes of nails, coiled rope and hand tools."),
    "magazine_rack": (1.5, 2500, 256, 74, "A shop magazine and newspaper rack, tiered steel wire shelves full of faded magazines."),
    "atm": (1.5, 2000, 256, 75, "A small free-standing cash machine kiosk as found in a corner shop, a grey steel cabinet with a small dark screen and a keypad."),
    # ---- bar ----
    "bar_stool": (0.78, 300, 256, 81, "A bar stool with a round worn red vinyl seat on four dark wooden legs with a foot ring."),
    "pool_table": (0.82, 600, 256, 82, "A worn pub pool table with faded green cloth, dark wood sides and thick legs, no balls and no cues."),
    "back_bar": (2.2, 2500, 256, 83, "A dark wooden back-bar shelving unit from an old tavern, three shelves crowded with liquor bottles, a cloudy mirror behind them."),
    "tv": (1.15, 400, 256, 84, "An old 1990s cathode-ray tube television with a dark grey plastic case and a dark screen, sitting on a small cheap wooden stand."),
    "arcade": (1.75, 400, 256, 85, "An old upright arcade game cabinet with a dark screen, black sides and a worn control panel, no artwork."),
    # ---- offices and clinic ----
    "office_desk": (1.15, 3000, 256, 91, "A grey steel office desk from the 1980s with a beige cathode-ray computer monitor, a keyboard and a stack of paper folders on top."),
    "waiting_chairs": (0.82, 500, 256, 92, "A row of four joined waiting room chairs, moulded dull orange plastic seats on a single black steel beam frame."),
    "filing_cabinet": (1.32, 300, 256, 93, "A four-drawer steel office filing cabinet, beige, scratched."),
    "exam_table": (0.95, 500, 256, 94, "A doctor's examination table, a padded dull green vinyl top with a raised head end on a beige steel cabinet base, a strip of white paper along it."),
    "water_cooler": (1.4, 300, 256, 95, "An office water cooler, a white plastic stand with a large upturned clear blue water bottle on top."),
    "plant": (1.3, 500, 256, 96, "A tired indoor rubber plant with a few big dull green leaves in a plain brown plastic pot."),
    "lockers": (1.8, 1000, 256, 97, "A bank of four tall narrow steel staff lockers, dull grey-green, dented, with vents and small handles."),
    "lunch_table": (0.86, 600, 256, 98, "A cheap breakroom table with a grey laminate top and steel legs with four mismatched plastic stacking chairs pushed in around it."),
    # ---- garage ----
    "tool_chest": (1.3, 1200, 256, 101, "A mechanic's rolling tool chest, a tall red steel cabinet of many drawers on castor wheels, oily and scratched."),
    "workbench": (1.35, 1800, 256, 102, "A garage workbench, a heavy wooden top on a steel frame with a bench vice, a few tools and oil cans on it, and a pegboard of tools standing at the back."),
    "car_lift": (1.9, 1800, 512, 103, "An old dark green 1990s sedan car raised about one metre off the ground on a two-post hydraulic garage lift with two thick blue steel posts."),
    # ---- care home, homes and bus ----
    "armchair": (0.98, 400, 256, 111, "A worn old high-backed armchair, faded floral brown fabric, wooden feet."),
    "sofa": (0.85, 500, 256, 112, "A worn three-seat sofa, faded mustard-brown fabric with a sagging middle cushion."),
    "hospital_bed": (0.85, 600, 256, 113, "A nursing home bed, a single mattress with a pale blue blanket and one white pillow on a beige steel frame with side rails and small wheels, head end slightly raised."),
    "wheelchair": (0.93, 2500, 256, 114, "A plain folding hospital wheelchair with a black vinyl seat and back, chrome frame, large solid grey wheels."),
    "bus_seat": (1.05, 300, 256, 115, "A transit bus double passenger seat, two joined seats with a worn dark blue patterned fabric and a grey steel grab handle on the top corner, on a steel leg."),
    "card_catalog": (1.3, 300, 256, 116, "An old library card catalogue cabinet, dark oak with many small drawers with brass pulls, on short legs."),
    "piano": (1.25, 1800, 256, 117, "An old upright piano in scuffed dark brown wood with the keyboard lid closed, and a matching wooden piano stool pushed up to it."),
}

# Pieces whose shape is too thin for a box collider.
THIN = {"tree", "tree_2", "payphone"}


def piece(name):
    """car_3 -> car, tree_2 -> tree, bar_stool -> bar_stool."""
    head, _, tail = name.rpartition("_")
    return head if tail.isdigit() and head else name


def toml():
    lines = [
        "# Written by props.py. Do not edit by hand.",
        "[project]", 'name = "november_town"', 'output = "out"', "",
        "[tools]", 'blender = "C:/Program Files/Blender Foundation/Blender 5.2/blender.exe"', "",
        "[comfy]", 'url = "http://127.0.0.1:8188"', 'output_dir = "C:/New-Comfy-UI/output"', "",
        "[concept]", 'workflow = "D:/Projects/Asset-Pipeline/workflows/zimage_concept.api.json"', 'style = "%s"' % STYLE, "",
        "[mesh]", 'workflow = "D:/Projects/Asset-Pipeline/workflows/trellis2_pixal3d.api.json"', 'model = "pixal3d"', "",
        "[defaults]", 'type = "prop"', 'rig = "none"', "",
    ]
    for name, (height, tris, tex, seed, prompt) in PROPS.items():
        lines += ["[assets.%s]" % name, 'prompt = "%s"' % prompt.replace('"', "'"), "height = %s" % height,
                  "tris = %d" % tris, "texture_size = %d" % tex, "seed = %d" % seed, ""]
    (HERE / "project.toml").write_text("\n".join(lines), encoding="utf-8")
    print("wrote project.toml with", len(PROPS), "props")


def sheet(kind):
    from PIL import Image, ImageDraw
    suffix = {"concept": "_concept.png", "check": "_check.png"}[kind]
    cell, cols = 256, 10
    found = [(n, OUT / n / (n + suffix)) for n in PROPS if (OUT / n / (n + suffix)).exists()]
    rows = (len(found) + cols - 1) // cols
    img = Image.new("RGB", (cols * cell, max(1, rows) * cell), (40, 40, 40))
    draw = ImageDraw.Draw(img)
    for i, (n, p) in enumerate(found):
        im = Image.open(p).convert("RGB").resize((cell, cell))
        x, y = (i % cols) * cell, (i // cols) * cell
        img.paste(im, (x, y))
        draw.rectangle([x, y, x + 8 * len(n) + 6, y + 14], fill=(0, 0, 0))
        draw.text((x + 3, y + 1), n, fill=(255, 255, 0))
    out = OUT / ("_%ss.jpg" % kind)
    img.save(out, quality=88)
    print("wrote", out, "-", len(found), "of", len(PROPS))


if __name__ == "__main__":
    cmd = sys.argv[1] if len(sys.argv) > 1 else "toml"
    if cmd == "toml":
        toml()
    elif cmd == "sheet":
        sheet(sys.argv[2] if len(sys.argv) > 2 else "concept")
    elif cmd == "names":
        print(" ".join(PROPS))
