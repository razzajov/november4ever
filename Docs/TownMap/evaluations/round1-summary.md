# Town plan drawing: evaluation round 1 (2026-12-12)

Two independent evaluators, working separately, judged plan v2 (commit bbcd906 state of `harlan_mills.json`) against `Docs/playbooks/town-map.md`. **Both returned it.**

| Dimension | A | B |
| --- | --- | --- |
| Has a reason | 3 | 3 |
| True to the pegs | 3 | 3 |
| Learnable | 5 | 5 |
| Filled | 3 | 3 |
| Distinct districts | 4 | 4 |
| Edges | 3 | 3 |
| Shows its losses | 4 | 4 |
| Works at eye level | 3 | 3 |
| Serves the game | 4 | 3 |
| Average | 3.6 | 3.4 |

Pass needs 4.0, with 4 or more on has a reason, filled and serves the game.

**Kept by both:** the skeleton (the T, the stack, steeple, tower and memorial each closing a street), Depot Road at its own angle, the jog at Pell, the Ridge, the Core's alleys.

**Defects both named, in the order to fix:**

1. The mill and rail side is blank coloured parcels: mill too small, wood yard and coal yard empty, huge "grass lots", one item per rail lot, 260 m of blank on Garrow's west side.
2. Lot fill is formula: one fence type per district, a short menu of backs, unrotated identical boxes, built share 19 percent against 27 measured, a hollow band behind Mill Street, yards over 10 m empty once see-through fences are ignored.
3. Vacant lots contradict themselves ("too small to build on" on 1.8 ha; random was/use pairs; nothing dated).
4. No height layer at all.
5. South and east edges are ruler lines on flat open ground; southward street views run to an open horizon; nothing named south of the bottoms.
6. One bearing for the whole grid; straight runs of 350 to 600 m.
7. Routes not proven: the ten trips are not traced, no back route measured, the yard gate has one route, the Ridge has no hidden place you can walk to.
8. The lookout's view is blocked by houses.
9. Mill Street shows only two gaps, both fenced grass.
10. Formula trees: dotted lines on alleys, 9 to 10 m street rhythm, a lattice east of Lowell, rows across the school yard.
11. Clipped sliver buildings (about 40).
12. East of Lowell contradicts Lowell's own story.
13. False claims in the notes: alley houses not in the data; streets not layer-tagged.
14. Tidy rectangles for the park, cemetery, ball field and ash tip.

## What was changed in answer (before round 2)

1. Mill and rail side: the mill has nine buildings, a siding, a car park, a chip pad, a gate square, settling ponds and a substation; the wood yard and Voss's coal yard have their sheds, bins, crane and piles; Voss's reaches Garrow Street; a row of cottages fronts Garrow's west side south of Mill Street.
2. Lot fill rewritten (`plan_fill.py`): every lot has a household, and its fence, upkeep and yard follow from it. Built share on lived-in lots is 26 percent. 62 houses are turned off square. The bare-ground test now ignores fences and ground covers and still passes at 10 m.
3. Loss is thirteen dated events; every empty lot names its event, year, what stood there and the evidence left.
4. Height: a height function, 4 m contour lines on the map, spot heights, and sight lines checked against the ground.
5. South edge: tannery ruin, waterworks, gardens, salt shed, Tanner Run, the old branch embankment, Tanner Hill. East: fields come up to Lowell Street; nothing is staked beyond it.
6. Bearings: the 1926 addition is squared to the turnpike; west Furnace Street swings to Depot Road. Garrow and Court stay straight and are closed at both ends (see layers.md).
7. Routes: twelve trips traced by street and by the back way in the data, with who sees you; back doors named; the privacy ladder checked against the plan.
8. The overlook is the burned Voss lot on the lip of the ridge bank; the plan computes what it sees over the roofs (six of nine marks).
9. Mill Street: seven gaps from four events.
10. Trees: street trees 9 to 17 m with stumps and a missing run each; clumps, not lines, on fences and tracks; woods scattered, not gridded.
11. Buildings are never clipped: one that does not fit is shrunk or the lot becomes a side yard.
12. See 5.
13. Notes corrected: alley houses are in the data and checked; every street and alley has a layer and a reason.
14. Park and cemetery kept as they are (the park is a grid block by design); the ball field and ash tip were already irregular.
