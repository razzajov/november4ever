# Playbook: designing a town map

Status: method written by the lead. Not yet run. The first run makes the gold example.
Who runs it: a lead-level designer. This is a design job, not a batch job.
Pegs: `visual-refs/town-map/`
One job is: one town plan, designed in 2D, passed by evaluation, then proven with one pilot block
Tools on this project: `Docs/Town/plan_town.py` (writes `harlan_mills.json`, the map picture and `walk_times.txt`)

This playbook teaches the method. It does not contain the design. The designer who runs it makes the design decisions and owns them. Nobody is asked to approve them: independent evaluators judge the result (part 9).

## 1. Why this exists

A map is not a picture of streets. It is the argument for why this town exists, drawn so that a person can walk it and feel the argument without being told. When a map is designed as a pattern (a grid, with things placed on it) it comes out the way ours has: ruler-straight, hollow in the middle of every block, floating on a flat plane, the same everywhere.

Towns are not drawn. They **accumulate**. Something made people settle (water, a crossing, a seam of coal). Work arrived and bent everything toward itself. Streets were added in batches by different people in different decades, and the batches do not line up. Then, in a town like ours, things were taken away. A map designed by replaying that sequence looks real because it is made the way real ones are.

For this game the map does a second job. People are the content, so the map decides **who you run into, who sees you, and where you can be alone.** A street layout is a social machine.

## 2. Locked: the method, in order

Do the steps in this order. Each one constrains the next. Skipping ahead to drawing streets is the standard mistake.

### Step 1. Start from the people, not the land

Before any geography, write down what the map has to do.

1. **List the trips.** From the locals' files and schedules: who goes from where to where, how often, at what hour. Home to work, work to the bar, the school run, the bus. Mark the ten most travelled.
2. **List the meetings the game wants.** Where should people cross paths by accident? Where should they be able to avoid each other? Where does a private conversation happen?
3. **Set the size in minutes, not metres.** Decide how long the longest walk should take, and the typical one. A town for 40 people the player must come to know should be crossable in about ten minutes, with most daily trips under four.
4. **Decide the privacy ladder.** Every town has fully public places (main street), half-public ones (a porch, a shop doorway, the laundromat), back places (alleys, yards) and hidden ones (under a bridge, the river bank). The map needs all four, and routes between them.

Output: one page, `needs.md`.

### Step 2. Study real towns and measure them

1. Choose **two or three real towns** of the same kind, size and region. Not famous ones.
2. For each, collect a whole-town aerial, a close aerial of four to six blocks, the working edge (mill, rail, docks), the water's edge, and ground photos of backs, alleys and the edge of town.
3. **Measure, do not eyeball.** Block length and width and how much they vary. Alley width. Lot width and depth. How much of a lot is building, yard, outbuilding. Street widths. Spacing of street trees.
4. **Read the joins.** Where does the street pattern change direction, and what caused it? Where do streets stop? Where is the leftover ground?
5. **Read the gaps.** What is missing, and where do the missing things cluster?

Output: `reading.md` with the numbers. These numbers replace the starting ranges in part 3.

### Step 3. Write the town's biography as layers

Write five to seven dated layers, each one sentence, each of which **adds, bends or removes** something on the ground. For example: first settlement and why here; the works arrive; the railway; the boom and the company housing; the money moves uphill; the bypass; the closure and the leaving.

Take the layers from the town's written history if it has one. Do not invent a history that contradicts it.

Output: `layers.md`. Every later mark on the map must trace to one of these layers. This is the single most important document in the job.

### Step 4. Fix the skeleton so the town can be learned

A player must be able to hold the town in their head after one walk. Design that first, as a diagram, before any real geometry. Use the five things people actually navigate by:

| Element | What it is | Rule of thumb |
| --- | --- | --- |
| **Paths** | The few routes everyone uses | One or two spines that carry most trips. Make them unmistakable |
| **Edges** | Lines you cannot easily cross: river, railway, embankment, steep slope | Use them to give the town sides |
| **Districts** | Areas you know you are "in" | Three to five, each recognisable in a single glance by building type, street width and trees |
| **Nodes** | Places where paths meet and people gather | Three to six. The most travelled trips should pass through at least one |
| **Landmarks** | Tall or singular things seen from a distance | Three or four, each visible from many places and each **closing the view down at least one street** |

Then give the town **cardinal meanings**: each direction should mean something (toward work, toward money, toward the way out). When "uphill" and "downhill" mean something socially, a player navigates by feeling.

Output: a one-page diagram with nothing on it but spines, edges, districts, nodes and landmarks. If a stranger cannot redraw it from memory after 30 seconds, simplify it.

### Step 5. Lay the town down in the order it was built

Now draw, replaying the biography. One layer at a time, each fitted to what is already there.

1. **Land and water.** Slopes, the river with real bends and a bank that has width, flood ground, any stream. Nothing man-made yet.
2. **The reason for the town.** The mill, mine or crossing, placed where the land makes it make sense.
3. **The first road.** It goes from the reason to the outside world by the easiest ground. It is never straight for long. It usually survives as the oddest-angled street in town.
4. **The railway,** which takes the flattest line, usually along the water.
5. **The main street,** which forms where the first road is busiest.
6. **The street grids, in separate batches.** Each batch has its own lot size and bearing and was laid out by someone who did not care much about the last one. **Where two batches meet, they meet badly:** streets jog, stop, or leave a triangle of ground. Do not smooth these joins. They are what makes it read as real.
7. **Infill.** Alleys, outbuildings, later buildings squeezed into leftover ground.
8. **The modern cut.** A bypass, an overpass, a car park: something from the car age that ignores the old pattern.
9. **Subtraction.** Take away what the town lost. See Step 8.

At every step ask: **why would anyone have built this here, then?** If there is no answer, do not draw it.

### Step 6. Design lots, not blocks

The block is not the unit of a town. The **lot** is. A block is only what is left between streets, and it is always completely divided into lots, each with an owner and a use. That is why real blocks have no empty middle.

1. For each district, set the lot width and depth from the reading.
2. Divide every block entirely into lots. Usually two rows back to back, often with an alley between.
3. Give every lot a **front** (what faces the street) and a **back** (what the owner does where nobody is looking). The back depends on who is in front: a family, a shop, a workshop, nobody.
4. Some lots are empty. An empty lot is still a lot: it has edges, a past and a current use (parking, dumping, a short cut).

A map is finished at this step only when you can point anywhere inside the town and say whose ground it is.

### Step 7. Give each district its own grain

For each district, set and write down: lot size; building type and height; how far buildings sit from the street; street width; trees or none; what the backs are; how full or empty it is. Two districts must differ in at least four of these, so that the player knows which one they are in from a single view.

### Step 8. Show what was lost

A declining town is not evenly thinned. Loss **clusters**: the newest, cheapest, furthest housing goes first; the main street loses teeth; the oldest core and the richest street hold on longest. Decide where the emptiness is concentrated and why, and leave the evidence: streets and kerbs with no houses, steps leading to nothing, a side wall exposed by a demolished neighbour.

### Step 9. Design every edge

Decide, for each side, **what the town turns into when it stops.** Each side should end differently: water, woods, fields, an embankment, a road running out. The player should never meet a line where the world simply ends, and never a uniform wall. Plan what is seen in the distance from each edge: this is the backdrop, and it is part of the map.

### Step 10. Plant it and surface it as layers of the plan

Trees and ground are not decoration added later. They are layers of the plan, decided by district and by history.

- **Trees:** planted trees follow money and age (lined streets where people could afford them, none where they could not). Wild growth follows neglect (along fences, in empty lots, beside tracks and water). Set species, spacing and gaps from the reading and the season.
- **Ground:** mark where the surface changes and why: patched road, gravel alley, old brick showing through, mud paths where people cut corners, concrete aprons, ballast, rough grass.

### Step 11. Lay the routes back over it

Return to `needs.md` and check the design against it.

1. Trace the ten most travelled trips. Each should pass something worth passing.
2. For the most important pairs of places, there should be **two routes: a public one and a back one,** differing in length and in who sees you. A choice of route is a choice about people.
3. Mark where routes cross. Those are where chance meetings happen. Are they the meetings the game wants?
4. Mark the long views: from where can the player see a landmark, a district, the whole town?
5. Mark at least one place for each rung of the privacy ladder in each district.

Adjust the map until the routes work. It is normal to move a street here.

### Step 12. Test on paper before anything is built

Run every check in part 8 on the drawing. Produce a before and after at the same scale and a one-block close-up. Send the drawing to evaluation. Only when it passes is one pilot block built in the engine, shot from eye level, and evaluated again. Then the rest becomes batch jobs with their own playbooks.

## 3. Ranges

Starting values for a small North American industrial town. **Replace each with what Step 2 measures.**

| Thing | Range | Notes |
| --- | --- | --- |
| Longest walk across town | 8 to 12 minutes | At 1.4 m/s |
| Most daily trips | Under 4 minutes | |
| Spines | 1 or 2 | More and none of them is a spine |
| Districts | 3 to 5 | |
| Landmarks | 3 or 4 | Each closing at least one street view |
| Block, long side | 100 to 150 m | |
| Block, short side | 55 to 80 m | Two lots back to back, plus an alley |
| Alley width | 3.5 to 6 m | |
| House lot | 6 to 10 m wide, 25 to 36 m deep | Narrowest near the works |
| Shop lot | 5 to 8 m wide | |
| Where street batches meet: change of bearing | 2 to 12 degrees | |
| Where street batches meet: junction offset | 4 to 15 m | |
| Straight run of any street before something changes | Rarely over 250 m | A bend, a jog, a change of width, or a landmark closing the view |
| Unowned ground inside the town | None | Every square metre is someone's lot, a street, or a named open space |
| Street trees where planted | 8 to 15 m apart, with gaps | |

## 4. Your call

The design decisions are the designer's. These are the ones that matter most.

- **What is the one reason this town is here,** and where on the land does that put its heart?
- **What does each direction mean?**
- **Which street is the oldest,** and so the one that refuses the grid?
- **How many separate batches of streets are there, who laid each out, and where do they collide?**
- **What are the three or four things you can see from anywhere?**
- **Where did the money go, and where did it never arrive?**
- **Where has the town emptied, and what is left standing in the emptiness?**
- **What is at each edge?**
- **Where does a person go to not be seen?**
- **What is the one view of the whole town,** and where do you have to stand to get it?

## 5. Story line first

`layers.md` from Step 3 is the story. In addition, every place the pattern breaks gets one sentence saying which layer caused it.

- "The road by the tracks is older than the streets it crosses, which is why none of them meet it square."
- "The streets east of here were added a generation later by a different surveyor, eight metres out of line, and nobody ever fixed the jog."

These show the voice only.

## 6. Menu plus one

Things real industrial towns have that designed maps forget: a millrace and weir; a drained pond; a footbridge over the tracks; a street that dead-ends at a fence; public steps where a street is too steep; a retaining wall; a triangle of leftover ground where two grids meet; a row of garages in an alley; a company-built row all alike beside private houses all different; allotments; a ball field on flood ground; a tip grown over with scrub; a stream that goes into a pipe and comes out in someone's yard; an embankment cutting across old street ends; a main street with gaps like missing teeth; a grand building on a street that no longer deserves it.

**Plus one:** at least one feature taken from your own pegs that is not on this list.

## 7. Good, and dead

**Good** means every mark has a cause, the town can be drawn from memory, and no two parts of it could be swapped without someone noticing.

**Dead** looks like:

- A grid with wiggles added. The streets bend but nothing made them bend.
- Blocks with hollow middles, or middles all filled with the same pattern.
- Evenly scattered trees, sheds and empty lots: randomness in place of reasons.
- A river, railway or hill that the streets ignore.
- So much irregularity that the town cannot be learned. Break the pattern at the joins and the edges, never in the spines.
- The same edge on every side.
- Decline spread thinly and evenly.
- A map that looks interesting from above and is dull at eye level. Most of what makes a plan good is invisible in a top-down view: what closes a street, what you see over a fence.
- A beautiful plan in which the people's daily trips are long, dull or never cross.

**One range may be broken** with a reason from `layers.md`.

## 8. Hard checks

- [ ] `needs.md`, `reading.md` (with measurements and the real towns named) and `layers.md` exist
- [ ] The skeleton diagram can be redrawn from memory by someone shown it for 30 seconds
- [ ] Every bend, jog, dead end and gap is tagged with the layer that caused it
- [ ] Every square metre inside the town is a lot, a street or a named open space
- [ ] No bare ground more than 10 m across, outside named open spaces
- [ ] Each landmark closes at least one street view, checked by drawing the sight line
- [ ] Each district differs from each other one in at least four of the grain settings
- [ ] Each side of town ends differently
- [ ] The ten most travelled trips are traced; walk times are in range
- [ ] The most important pairs of places have a public route and a back route
- [ ] Every rung of the privacy ladder exists in every district
- [ ] Trees and ground surfaces are drawn as layers
- [ ] Before and after at one scale, plus a one-block close-up
- [ ] **On this project:** `plan_town.py` runs clean; every name in `keep_anchors` is unmoved; the built stretch of Mill Street is unmoved; named places keep their street, side and order; bus stops unmoved; walk times between named places within 15 percent; simulation tests pass
- [ ] **On this project:** lot widths on Mill Street are agreed with the thread that owns the shop fronts, and its files are not edited

## 9. Life test and rubric

There is no approval step by Jov. The drawing, and later the pilot block, are each judged by **two independent evaluators** at the top level, working separately, as `EVALUATION.md` requires for pilots. Both must pass it.

| Dimension | 1 | 3 | 5 |
| --- | --- | --- | --- |
| Has a reason | Shapes are arbitrary | Main features explained | Any mark you point at traces to a layer of the town's history |
| True to the pegs | A game map | A plausible town | Laid over a real town's aerial, it would not stand out |
| Learnable | Confusing | Navigable with the map open | You could give a stranger directions without it |
| Filled | Hollow blocks | Middles filled by pattern | Every piece of ground is someone's, and differently used |
| Distinct districts | One texture throughout | Districts differ by building type | You know where you are from one glance in any direction |
| Edges | The world stops at a line | One kind of edge all round | Each side ends differently and believably |
| Shows its losses | Evenly worn | Some empty lots | You can see what left, from where, and roughly when |
| Works at eye level | Only interesting from above | Streets are believable | Views close on something; fences, gaps and slopes reveal and hide |
| Serves the game | A board to walk on | Pleasant to walk | Route choices change who you meet and who sees you |

Pass: nothing below 3, average 4 or more, and 4 or more on has a reason, filled and serves the game.

The evaluator must answer three questions in words:

1. **"Point at any bend, gap or block. Why is it like that?"** If the honest answer is "to look less regular", it is returned.
2. **"Close the map. Draw the town."** If the evaluator cannot sketch the skeleton from memory, it is returned.
3. **"Pick two locals who know each other. Trace how each gets home. Where could they meet, and where could one avoid the other?"** If there is no answer, it is returned.

## Known mistakes

- Starting by drawing streets.
- Designing from above and never checking a single view at eye level.
- Treating the block as the unit, which leaves the middles empty.
- Smoothing the joins between batches of streets.
- Adding irregularity without a cause.
- Moving places the people's schedules depend on.
