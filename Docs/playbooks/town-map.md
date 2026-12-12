# Playbook: town map

Status: lead job, first run. There is no pilot or gold example yet: this run makes them. It is not a batch job and is not handed to a junior worker.
Pegs: `visual-refs/town-map/`
One job is: the plan of Harlan Mills redrawn in 2D and passed by independent evaluation, then one pilot block built
Tools: `Docs/Town/plan_town.py` (writes `harlan_mills.json`, `harlan_mills_map.png`, `walk_times.txt`)

## 1. Why this exists

The plan today is six ruler-straight streets each way on a flat plane. Every block is about 100 by 110 m with one ring of buildings 12 m deep round its edge, which leaves a bare square of roughly 70 by 90 m in the middle of each. The river is a rectangle, the railway is a strip, and nothing closes the view beyond the last houses.

A real mill town is shaped by three things, in this order: **the water, the works, and the hill.** The river bends, the mill sits where the fall is, the railway follows the river, the main street runs from the mill gate, and the grid is laid out afterwards in pieces that do not quite line up. Company housing is packed tight near the works. The managers went uphill and upwind. If the plan follows that logic, the town explains itself as you walk it, and the history in the town plan becomes visible on the ground.

The map is also where the game's people live. Back lots and alleys are where you overhear, cut through and get seen. A plan with no backs has no private side.

## 2. Locked

**Stage A: the drawing. No Unity work until it passes evaluation.** The design decisions are already made in `Docs/Town/redesign-brief.md`. Build those.

1. **Pegs.** Aerial and map views of **two or three real paper or steel mill towns** of 1,500 to 6,000 people on a river with a railway, in Pennsylvania, upstate New York or West Virginia. For each: one whole-town aerial, one close aerial of four to six blocks showing the alleys and back lots, one of the mill and rail edge, one of the river bank. Plus ground-level photos of alleys, back yards and the edge of town. Record where each is from.
2. **Reading.** Write `visual-refs/town-map/reading.md`, measured from the aerials:
   - Block length and width, and how much they vary
   - Alley width and where alleys run
   - Lot width and depth; how much of a lot is building, yard, outbuilding
   - How the grid meets the river, the railway and the hill: where it bends, breaks or stops
   - Where the gaps are: demolished lots, parking, yards, scrub
   - Tree cover: street trees, yard trees, the wooded edges, the river bank
   - What ends the view down each kind of street
3. **Change the plan in `plan_town.py`,** not by editing the JSON or the picture. Run it. Its overlap and walk-time checks must pass.
4. **These do not move** (people, saves and the built street depend on them): every name in `keep_anchors`; the built Core Strip stretch of Mill Street between Garrow and Pell; every named place's street, side and order along it; door anchors; the bus loop's stops and order.
5. **These must change:**
   - **Block interiors.** Every block gets a rear alley and back-to-back lots, with each lot's back given a use.
   - **The river** meanders, has a bank with a width, and the millrace is drawn.
   - **The railway** curves with the river. Depot Road follows it.
   - **The grid breaks** in at least three believable places: a bend, an offset junction, a street that stops at the tracks, a diagonal older than the grid.
   - **Block sizes vary.**
   - **Edges** on all four sides: what the town turns into when it stops.
   - **Trees** as a layer of the plan, by district.
   - **Views:** the mill stack, the water tower and the steeple each close at least one street view.
6. **Draw it.** The map picture must show the new layers: alleys, lot lines, back-lot uses, trees, banks, edges. Produce a **before and after pair at the same scale**, and one close-up of a single block, before and after.
7. **Two independent evaluators pass the drawing** against part 9 and the brief. Nothing is built until then. Jov is not asked.

**Stage B: the pilot block.**

8. Build one block in Unity from the approved plan: the block south of Mill Street between Garrow and Court, backs included.
9. Review shots from the alley, from each surrounding street, and the top-down map.
10. Two independent evaluators pass it. The lead then writes the `block-interior` and `tree-planting` playbooks from what worked, and the rest of the town becomes batch jobs.

**Working with the other threads.** The shop-front thread owns `BuildingBuilder`, the facades and the question of re-lotting Mill Street into narrow fronts. Agree lot widths with it before drawing Mill Street's lots, and do not edit its files.

## 3. Ranges

Starting values. Replace each with what the reading measures.

| Thing | Range | Notes |
| --- | --- | --- |
| Block, long side | 100 to 150 m | |
| Block, short side | 55 to 80 m | Two lots back to back plus an alley |
| Alley width | 3.5 to 6 m | Unpaved or badly patched |
| House lot width | 6 to 10 m | Company housing at the narrow end |
| Lot depth | 25 to 36 m | |
| Shop lot width | 5 to 8 m | To be agreed with the shop-front thread |
| Vacant or demolished lots | By district, from the town plan's filler mix | Never evenly spaced: they cluster |
| Street bearing off the main grid | 2 to 12 degrees where it breaks | |
| Junction offset | 4 to 15 m | |
| Largest bare ground inside the town | Under 10 m across | Except the park, the school yard, the rail yard and listed vacant lots |
| Street trees | 8 to 15 m apart, with gaps | Ridge streets lined; the Flats almost none |
| Walk times between named places | Within 15 percent of today's | From `walk_times.txt` |

## 4. Your call

- **Where the river bends, and why the mill is where it is.**
- **Which streets are older than the grid,** and so run at their own angle.
- **Where the grid's separate pieces meet badly.**
- **What is in the middle of each block.** Not the same answer everywhere: yards and wash lines in the Flats, garages and gardens on the ridge, loading yards and scrap by the tracks, parking and bins behind Mill Street.
- **Where the gaps are, and what stood there.**
- **Where a person can cut through,** and what they pass on the way.
- **What each edge of town is:** woods, river, fields, the bypass embankment, the road out.
- **Which three or four places in town have a long view,** and what it is of.

## 5. Story line first

One sentence for the town, one per district, and one for every place the grid breaks. From the history in `harlan-mills-town-plan.md`.

- "Depot Road is older than the streets it crosses: it was the wagon road to the first mill, and it still follows the river instead of the grid."
- "The Flats were laid out in one summer by the company surveyor, which is why they are the only straight part of town."

These show the voice only. Check yours against the town plan.

## 6. Menu plus one

Things real mill towns have that the plan lacks: a millrace and tailrace; a dam or weir; a mill pond or its drained bed; a footbridge over the tracks; a street that dead-ends at the railway fence; steps where a street is too steep to drive; a retaining wall; a triangle of leftover ground where two grids meet; a row of garages in an alley; a company-built row all alike beside privately built houses all different; a pocket of allotments; a ball field on the flood plain; a coal or ash tip grown over; a culverted stream that surfaces in someone's yard; a bypass embankment cutting across the old street ends.

**Plus one:** something from your pegs that is not on this list.

## 7. Good, and dead

**Dead** looks like:

- The same grid with wiggles added. The streets bend but for no reason.
- Every block interior filled with the same pattern.
- Random scatter in place of logic: trees and sheds sprinkled evenly.
- A meandering river that the town ignores.
- Breaking the grid so much that the town is hard to learn. The player must still be able to hold it in their head: one main street, the works at one end, the hill at the other.
- Edges that are a wall of trees all the way round.
- A plan that moves the places people already know.

## 8. Hard checks

- [ ] `reading.md` exists, with measurements, and names the real towns
- [ ] `plan_town.py` runs clean; overlap check passes
- [ ] Every `keep_anchors` name is where it was; named places keep street, side and order
- [ ] Walk times within 15 percent
- [ ] No bare ground over 10 m across inside the town, outside the listed exceptions
- [ ] Every block has an alley or another stated use for its interior
- [ ] At least three places where the grid breaks, each with a story line
- [ ] River, railway and road have at least one curve each
- [ ] All four edges of town defined
- [ ] Trees present as a plan layer in every district
- [ ] Before and after map at the same scale, and a one-block close-up pair
- [ ] Simulation tests pass with the new `harlan_mills.json`

## 9. Life test and rubric

Judged first on the drawing, then on the pilot block from the fixed cameras.

| Dimension | 1 | 3 | 5 |
| --- | --- | --- | --- |
| True to the pegs | A game map | A plausible grid town | Laid over a real mill town's aerial, it would not look out of place |
| Has a reason | Shapes are arbitrary | Some features explained | Water, works and hill explain every bend and break |
| Filled | Hollow blocks | Interiors filled by pattern | Every block's middle is different and has a use |
| Irregular | Ruler and grid | Varied by formula | Irregular the way a town grown over 150 years is |
| Learnable | Confusing | Navigable with the map | You could give directions without it |
| Edges | Stops at a line | A tree wall | Each side of town ends differently and believably |
| Serves the game | A board to walk on | Pleasant to walk | Has shortcuts, private backs and long views that change how you meet people |

Pass: nothing below 3, average 4 or more, and 4 or more on filled and has a reason.

The question the evaluator must answer in words: **"Point at any bend, gap or block on this map. Why is it like that?"** If the honest answer is "to look less regular", it is returned.
