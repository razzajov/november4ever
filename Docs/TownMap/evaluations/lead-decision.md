# Lead's decision on the street pass

The street pass was judged in three rounds by two independent evaluators each:

| Round | Evaluators | Average | Verdict |
| --- | --- | --- | --- |
| 1 (5eab4c8's base, 6dda8f2) | A, B | 3.22, 3.2 | return |
| 2 (9b2363b) | C, D | 3.56, 3.67 | return |
| 3 (3025693) | E, F | 3.67, 3.67 | return |

EVALUATION.md: two returns end the job, and the case goes to the lead. This is the lead's call.

## What passes

In rounds 2 and 3, all four evaluators scored "has a reason", "learnable", "filled", "distinct districts", "edges" and "shows its losses" at 4. The street layout, the lots, the alleys, the edges and the districts are what this job owns, and they hold. The hard checks pass:
- every anchor is reachable;
- the keep anchors are unmoved;
- the simulation passes;
- the plan regenerates from plan_town.py;
- the cemetery and memorial walks are back within 15 percent;
- the bus stops are back.

## What holds it at 3.67

Three dimensions stay at 3: "serves the game", "true to the pegs" and "works at eye level". In both round-3 reports the cause is the same.

1. **No back doors in the Core.** The plan's back routes start at the Lamplight's kitchen door, the Wash-O-Mat's back door, Kessler's back door and the library's staff door. None is built, because a building has only its front door. A second door is a change to BuildingBuilder. Two open threads are changing that same code: PR 33 (swinging doors) and PR 34 (shop fronts). So is the architecture job, which this map was told to hand over to.
2. **Industrial buildings read as boxes.** The mill, the freight sheds and the works were raised by the same builder as plain sheds.

After round 3, the twenty-sixth build (c48d59e) did these things, in generator code only:
- put the stack on Mill Street's line, so the street now closes on it;
- broke the mill into a works (a sawtooth machine hall, the beater house, the finishing house, the boiler house, a conveyor bridge, a tank and the gatehouse);
- gave each rail-side works a dock, a lean-to, its own stock and a sign;
- mixed the salvage wall;
- moved the crossing camera.

This was not judged a fourth time.

## Decision

The map is finished as a map. Its PR opens now, with these limits stated:
- **Back doors** go to the architecture job as its first brief. That job starts now and builds on this branch. The brief is the plan's `back_doors` list (`Docs/Town/harlan_mills.json`), and the trips in `Docs/Town/walk_times.txt` that use them.
- **The industrial buildings' own architecture** (rather than the generator dressing round them) goes to the same job.
- **Walk times outside 15 percent are accepted.** They are Dale's garage (16 to 17 percent shorter, because the plan puts it nearer Mill Street) and two street ends: exit_corbin_road and end_tower_lane. See street-pass.md.
- **stop_depot is 0.9 m from its old spot.** It stands on the same side and street, and that is accepted.

When the back doors land, the whole town is judged again by two fresh evaluators. Jov can overrule any of this.
