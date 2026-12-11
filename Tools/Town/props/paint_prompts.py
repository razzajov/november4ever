"""What view_paint.py tells the painter about each piece."""
LR = {"right": "left"}

PIECES = {
    "register": dict(what="an old 1980s beige plastic electronic cash register",
        front="Yellowed scuffed plastic, grimy between worn cream, blue and red keys, the printed legends half rubbed off, a black display head with dim green"
              " digits, a steel cash drawer with a keyhole, paint chipped at the edges.",
        side="Yellowed scuffed plastic side with a seam line, scratches and a row of small vent slots.", back="Yellowed plastic back with vent slots, a screwed cover plate and a faded rating sticker.",
        top="Yellowed plastic, worn cream, blue and red keys with grime between them, a roll of receipt paper under the printer cover."),
    "washer": dict(what="an old coin-operated commercial front-loading washing machine from a run-down laundromat", same=LR,
        front="Off-white enamel with scuffs, chips and yellowing, a heavy stainless steel round door ring with a latch and dark scratched glass, a small warning sticker"
              " peeling at one corner, dirt along the bottom, a black rubber kick plate.",
        side="Plain off-white enamel sheet steel side, long scratches, faint dents, a little dirt along the bottom edge.",
        back="Plain galvanised steel back panel with screws, a vent grille, hose connections, dust.",
        top="Off-white enamel lid with detergent stains and scratches, behind it a brushed steel control panel with a coin slot, three worn push buttons and a small instruction label."),
    "dryer": dict(what="an old coin-operated double-stack tumble dryer from a run-down laundromat", same=LR,
        front="Off-white enamel with scuffs and chips, two big round doors with worn stainless rings and dark scratched glass, a brushed steel coin panel between them with"
              " coin slots, coin return and small worn instruction labels, lint and grime at the edges, a dark scuffed kick plate.",
        side="Plain off-white enamel sheet steel side, scratches, shallow dents, an old sticker residue, dirt at the bottom.",
        back="Galvanised steel back panel with screws and a round exhaust duct opening, dust and lint.", top="Dusty off-white enamel sheet steel top with stains."),
    "fridge": dict(what="an old commercial stainless steel two-door kitchen refrigerator", same=LR,
        front="Brushed stainless steel doors with greasy fingerprints round the long handles, small dents, scratches, a faded temperature chart taped at the upper left, black door"
              " gaskets in the gap, a black louvred grille along the bottom thick with grease and dust.",
        side="Brushed stainless steel side panel, vertical grain, shallow dents, dull smears and splashes, grime along the bottom.",
        back="Galvanised steel back with screws, dust and a compressor grille at the bottom.", top="Dusty galvanised steel top panel with greasy stains."),
    "filing_cabinet": dict(what="an old four-drawer beige steel office filing cabinet", same=LR,
        front="Beige baked enamel worn through to bare steel round the chrome pulls, yellowed paper cards in the label holders, scratches, a lock at the top corner,  scuffs at the"
              " foot.",
        side="Beige baked enamel steel side with scratches, a shallow dent, a patch of old tape residue, scuffs and scuffs at the bottom.",
        back="Plain beige steel back with spot weld marks and scuffs.", top="Beige enamel top with ring stains from coffee cups and scratches."),
    "lockers": dict(what="a bank of four old grey-green steel staff lockers", same=LR,
        front="Grey-green enamel chipped to bare metal at the door edges and latches, punched louvres at top and bottom, small number plates, dents, the torn remains of stickers on one"
              " door, scuff marks and rust along the bottom, a dark plinth.",
        side="Only the narrow plain side of the locker bank: one flat grey-green enamel steel panel with long scratches and a dent. No doors, no louvres, no handles on this side.", back="Only the plain flat back of the locker bank: grey-green sheet steel with spot welds and scuffs. No doors, no louvres, no handles.", top="Dusty grey-green steel top."),
    "lunch_table": dict(what="a cheap breakroom table with a speckled grey laminate top and steel tube legs, with four mismatched plastic stacking chairs",
        front="Moulded plastic chair backs, one faded blue, one grey, with scuffs and scratches, dull chrome legs with small rust spots, a black table edge strip.",
        side="Moulded plastic chairs seen from the side, dull chrome legs with small rust spots, a black table edge strip.",
        back="Moulded plastic chair backs, one faded mustard yellow, one grey, with scuffs and scratches, dull chrome legs with small rust spots.",
        top="Speckled grey laminate table top with coffee ring stains, burn marks and scratches, worn at the corners; plastic chair seats in faded blue, grey and mustard yellow."),
    "bus_seat": dict(what="an old double passenger seat from a city bus", same=LR,
        front="Worn dark blue transit moquette fabric with a small faded red and yellow fleck pattern, shiny and threadbare in the middle, piped seams, a scuffed grey moulded shell, a"
              " scratched steel grab rail, a dirty black steel pedestal.",
        side="Worn dark blue patterned fabric cushions on a scuffed grey plastic shell, a scratched steel rail, a dirty black steel pedestal.",
        back="The scuffed grey moulded plastic back shell with scratches, pen marks and a few rivets, a steel grab rail above, a dirty black steel pedestal.",
        top="Worn dark blue transit moquette with a small faded fleck pattern, threadbare in the middle, a steel rail."),
    "cooler": dict(what="an old convenience store drinks cooler with two glass doors", same=LR,
        front="Rows of real soda bottles and cans with plain coloured labels on wire shelves behind slightly dirty glass, dim cool light inside, black aluminium door frames worn at"
              " the long steel handles, a yellowed blank plastic light box on top, a dusty black grille along the bottom, a small paper price sticker on the glass.",
        side="Only the narrow plain side of the cabinet: one flat black painted steel panel with scratches and dust. No doors, no glass, no bottles on this side.", back="Only the plain flat back of the cabinet: dusty black painted sheet steel with a small vent grille low down. No doors, no glass, no bottles.", top="Thick dust on black painted steel."),
    "vending": dict(what="an old 1980s red soda vending machine with no brand name", same=LR,
        front="Sun-faded red plastic front panel with a worn cream ring and diagonal stripes, scratches and a column of square plastic selection buttons with faded coloured"
              " labels, a steel coin slot, bill acceptor and coin return, a dark delivery flap with a worn steel edge, dents, rust and dirt along the bottom.",
        side="Faded red painted steel side panel, long scratches, shallow dents, scuffs at the bottom edge.", back="Dusty dull red steel back with a compressor grille and a rating plate.",
        top="Dusty faded red steel top."),
    "water_cooler": dict(what="an old office water cooler with an upturned blue plastic water bottle",
        front="Yellowed white plastic cabinet with scuffs, a red and a blue tap over a stained grey drip tray, vents below, a clear blue ribbed water bottle on top half full of water.",
        side="Yellowed white plastic side with scuffs and a seam, a clear blue ribbed water bottle on top half full of water.",
        back="Yellowed white back with a black condenser grille, a clear blue ribbed water bottle on top.", top="The blue bottle from above on a yellowed white plastic cabinet."),
    "arcade": dict(what="an old upright arcade game cabinet, switched off, no artwork and no words", same=LR,
        front="A yellowed blank marquee panel, a dark dusty glass screen in a black bezel, a worn control panel with a red ball-top joystick and scuffed coloured buttons, black"
              " laminate chipped at the edges to bare chipboard, a steel coin door with two coin slots and red reject buttons, scuffs and dirt at the foot.",
        side="Black laminate side panel with deep scratches, chips at the edges showing chipboard, a faded rubbed patch, sticker residue, kick marks at the bottom, a T-moulding edge.",
        back="Plain black painted plywood back with a vent and a lock.", top="Dusty black laminate top."),
}

# ---- generated props, redrawn over their first mesh before the four-view mesh is made ----
GEN_LOOK = "Turn this rough, crumpled 3D scan into a clean, solid real photograph of"
GEN_HOLD = (" Every surface is smooth and firm where it should be flat, edges crisp and straight, no crumples, no melted or rippled areas,"
            " no loose bits floating beside it.")
PIECES.update({
    "bench": dict(look=GEN_LOOK, what="an old public park bench with weathered grey-brown wooden slats and black cast iron ends", same=LR,
        front="Five straight wooden slats for the seat and back, worn and greyed, iron bolts, two ornate cast iron ends standing on the ground." + GEN_HOLD,
        side="Exact flat side elevation seen square on from the end: one black cast iron end frame in profile with the cut ends of the wooden slats, no perspective, the bench does not turn." + GEN_HOLD,
        back="The back of the backrest: straight weathered slats and the cast iron frame." + GEN_HOLD, top="Weathered slats from above, the iron arms at each end." + GEN_HOLD),
    "bin": dict(look=GEN_LOOK, what="a round municipal street litter bin of dark green painted steel with a domed lid and a side opening", same=LR,
        front="A round dark green steel can with vertical ribs, small dents and scuffed paint, a flat-topped dome lid with a gap under it for the opening." + GEN_HOLD,
        side="The round green can from the side, a hinge on the lid." + GEN_HOLD, back="The plain round green can from straight behind, symmetrical, nothing sticking out at the sides." + GEN_HOLD, top="The domed green lid from above." + GEN_HOLD),
    "hydrant": dict(look=GEN_LOOK, what="an American fire hydrant in faded chipped red paint", same=LR,
        front="A thick cast iron barrel, a big pumper nozzle cap facing forward with a five-sided nut, a domed bonnet with a nut on top, a flange and bolts at the base, paint chipped." + GEN_HOLD,
        side="A side hose nozzle with a chain, the round barrel." + GEN_HOLD, back="The plain round back of the barrel." + GEN_HOLD, top="The domed bonnet and nut from above." + GEN_HOLD),
    "mailbox": dict(look=GEN_LOOK, what="a USPS-style blue street mail collection box with a rounded top on four short legs, no lettering", same=LR,
        front="Dark blue painted steel, a pull-down handle door near the top, a flat front panel, scuffs and faded paint, no words." + GEN_HOLD,
        side="The tall rounded-top side panel in dark blue steel, smooth and flat, the legs." + GEN_HOLD, back="The plain flat back of the blue box and its legs, one even dark blue paint, no logo, no emblem, no eagle, no words at all." + GEN_HOLD,
        top="The rounded top from above, dark blue." + GEN_HOLD),
    "newspaper_box": dict(look=GEN_LOOK, what="a coin-operated newspaper vending box on a pedestal, faded yellow painted steel, no lettering", same=LR,
        front="A window door showing folded newspapers inside behind scratched plastic, a coin slot plate, a handle, faded yellow paint, no words." + GEN_HOLD,
        side="A flat faded yellow steel side panel with a few scratches." + GEN_HOLD, back="A flat faded yellow steel back panel." + GEN_HOLD, top="A flat faded yellow top." + GEN_HOLD),
    "payphone": dict(look=GEN_LOOK, same={"left": "right"}, what="a street pay telephone on a steel post, in a small brushed aluminium half-enclosure, no words",
        front="A black handset hanging on the left, a chrome keypad, a coin slot and coin return, a small instruction card with no readable words, scratched aluminium hood." + GEN_HOLD,
        side="The narrow side of the aluminium hood, the armoured cord, the steel post." + GEN_HOLD, back="The plain flat back of the aluminium box and the post." + GEN_HOLD,
        top="The aluminium hood from above." + GEN_HOLD),
    "dumpster": dict(look=GEN_LOOK, what="a large steel commercial dumpster in chipped dark green paint with two black plastic lids, on small wheels", same=LR,
        front="Flat green steel sides with vertical reinforcing ribs, chipped paint and rust streaks, a pocket for a forklift, two black plastic lids closed, swivel castors." + GEN_HOLD,
        side="The sloped end of the green dumpster with a pocket bar, chipped paint." + GEN_HOLD, back="The long flat back with ribs, chipped green paint." + GEN_HOLD,
        top="Two closed black plastic lids side by side, scuffed." + GEN_HOLD),
    "gas_pump": dict(look=GEN_LOOK, what="an old 1980s gas station fuel pump, a red and white steel cabinet",
        front="A white front panel with a mechanical number display of three rows, a red frame round it, worn paint, a black rubber hose and nozzle hanging on the right, a black base." + GEN_HOLD,
        side="The red steel side with the nozzle holster and the black hose." + GEN_HOLD, back="The plain red back of the cabinet." + GEN_HOLD,
        right="Exact flat side elevation of the plain red right-hand side panel of the cabinet seen square on, no display, no hose, no nozzle on this side." + GEN_HOLD, top="The red top of the cabinet from above." + GEN_HOLD),
})
