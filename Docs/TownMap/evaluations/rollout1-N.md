JOB: town map / rollout part 1, sixteenth build (77d30d7), second round. Nine blocks: core_nw, core_ne, core_n2w, pilot, library_block, flats_w1, flats_e1, flats_w2, flats_e2. Evaluator N, working alone.

EVIDENCE:
- Docs/TownMap/town/: 9 block views (town_*.jpg), town_flats_w2_over_the_fence.jpg, 8 alley views (alley_*.jpg), 3 air views (town_air_*.jpg). All read in full. Fixed cameras as logged in town.txt (eye height 1.7 m on the sidewalk, alley cameras at the block's west or south end looking down the alley). Daytime overcast and fog, the game's standing light.
- Docs/TownMap/pilot/after/: all 33 shots read in full (plan from above, 3 air, 7 alley, 9 street, 2 over the fence, 8 household close-ups, 1 low air of back yards), plus pilot.txt.
- Logs: town.txt, triangles.txt, verify.txt, console.txt, warnings.txt, simcli.txt, floating_slab.txt.
- Data: Assets/StreamingAssets/Data/town/harlan_mills_lots.json, analysed with a script (160 lots, 787 fences, 951 trees, 10 alleys; building yaw, setback, item kinds, open_m). Also Docs/TownMap/pilot/lots_by_hand.json, Docs/Town/harlan-mills-town-plan.md, Docs/TownMap/layers.md, Docs/TownMap/needs.md, and build_lots.py, read only to find out what `open_m` measures.
- Pegs: Docs/TownMap/pegs/_board.jpg, 04_johnsonburg-blocks-and-alleys.jpg, 08_westernport-street-in-snow.jpg; /mnt/project-files/visual-refs/02-core-strip-sidewalk.png.
- Not taken myself: I used the build's own fixed-camera shots and took no new ones. This is a limit of this evaluation (EVALUATION.md principle 5).
- Not read: rollout1-K.md and rollout1-L.md. Auto mode blocked my request to open them after I had scored, so I cannot say which of their defects are fixed. See "Previous round" at the end.

GATE 1: hard checks
| Check | Result |
| --- | --- |
| Compiles, no console errors | PASS. 0 "error CS". The only error line, in all three logs, is Unity licensing failing to refresh its token. |
| Simulation unaffected | PASS. SimCli 422/422. |
| Anchors, walk times, named places | PASS. verify.txt RESULT: PASS, all anchors reachable, 10/10 alleys PathComplete. |
| Triangle budget | PASS with a note. 6.43 M whole town, 5.96 M LOD0. The nine blocks run 2,300 to 2,950 per 100 m2 (flats_w2 1,187, which is mostly schoolyard). No town budget is written down, and the editor frame is 5.3 ms. |
| Bare ground over 10 m outside named open space | PASS on paper, weak in the measure. `open_m` is the largest empty circle inside one lot, at most 7.9 m. But lots are 8 to 12 m wide, so the check can never fail. Where neighbouring yards are split only by low chain link, they read at eye level as one lawn (pilot/after/30_over_the_fence_west, 00_plan_from_above middle row). 26 occupied lots have no `open_m` at all. The schoolyard (about 90 x 60 m of asphalt) is a named open space, so the check lets it through. |
| Dead-straight lines | FAIL in spirit (the range break is declared in layers.md, but only for streets). All 10 alleys are two-point straight lines of one width, end to end, about 100 m. Every kerb and sidewalk is ruler-straight, with an even slab grid and no kerb cuts. |
| Repetition | FAIL. The same crossed-quad "scrub cone" appears dozens of times in open lawn (library_block, flats_w2 fence line, alley_flats_w1, alley_pilot). The same faceted foundation shrub appears in town_pilot and pilot/after 33, 35 and 40. All 8 alley views have the same composition. |
| Life on the street | Not scored (no people or traffic is a known gap). |

GATE 2: rubric (town-map part 9)
| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | 4 | Losses are dated and clustered (lots 207 to 210, the SE corner of flats_e2, match L7). Fronts differ by block face. Households are written one fact each, and the alley outbuildings trace to who lives there. The even scatter of scrub across lawns and the 0 to 3 degree "turns" have no cause you can see. |
| True to the pegs | 3 | Right kind of town. Next to peg 04 the yards lack the big yard trees and tight house spacing. Next to peg 08 the streets lack the curve, the mixed roof forms and a hill or tower closing the view. A plausible town, the generic version. |
| Learnable | 4 | The grid with Mill, Garrow and Court as spines is easy to give directions in. But the 8 alleys are indistinguishable, and most street views end in fog rather than a landmark. |
| Filled | 4 | Back halves are full of garages, sheds, coops, cars, wash lines and junk, and alleys are lined with outbuildings. The middle row of yards in the pilot plan and the schoolyard still read as open ground. |
| Distinct districts | 3 | The brick Core reads at a glance from the Flats. library_block, flats_e1, flats_w1 and flats_e2 are the same doubles in the same palette, told apart only by the front treatment. |
| Edges | 3 | Mostly outside this job. From the air the nine blocks sit on a flat plane, and the generic blocks around them are blank tan boxes (town_air_from_south_east, left). |
| Shows its losses | 4 | Steps to nothing, a rubble lot, a tin sign, a bathtub, gap parking, the ruin wall on Court, FOR LEASE and FOR RENT. You can read what left and roughly where. |
| Works at eye level | 3 | Front treatments and over-fence glimpses work in the pilot. In the rollout, 8 of 9 street views and all 8 alley views are one-point perspectives into grey with nothing closing them. The flats_w2 view is a fence in front of a black plain. |
| Serves the game | 4 | Every block has a back alley route. Public and back ways exist for the main trips (needs.md), and many yards say something about one household. |

Average 32/9 = 3.56. Nothing below 3. Has a reason, Filled and Serves the game are each 4. It fails on the average.

The three questions:
1. "Point at any bend, gap or block." The vacant cluster at the SE corner of flats_e2 comes from the 1997/2001 shutdowns east of Pell, and the ruin on Court from the Rexall fire: good. The 1 to 3 degree house turns and the scrub cones scattered across lawns: the honest answer is "to look less regular". That is exactly what the playbook returns.
2. "Draw the town." Yes. The skeleton is a grid with two spines and Mill Street, and it can be redrawn.
3. Tyler and Elena. Tyler goes from the Garrow Street flats (-86, 6.5) along Mill Street, or by the back stair and Lamplight Alley. Elena goes from (84, -6.5) along Mill Street past the library, or by Library Lane and Kessler Alley. They meet on Mill Street at the shelter and the Wash-O-Mat. Either can avoid the other by the alleys. Answered.

COMPARED WITH GOLD (pilot/after): worse. The pilot's own shots have house-level stories (barber sign, antlers, the Madonna shell, the alterations sign, the hutches) and a varied over-the-fence view. The eight other blocks reach the pilot's density of outbuildings in their alleys, but not its specificity at the front. Their street views are thinner: library_block's front yards are bare lawn with scrub cones, and flats_e1 and flats_w1 have nothing at the front but a fence. The pilot itself has two broken shots (see defects 9 and 10).

THE JOV QUESTION: "Would this be rejected for being flat, boxy, too straight and too neat?" Yes, for "too straight" and "too neat". It is no longer flat (the terrain falls from 31 m to 0, and the yards are full) or boxy at house level. But:
- Every alley and kerb is a ruler line to a vanishing point.
- The house "turns" are 0 to 3 degrees. 14 of 25 houses and most doubles are at exactly 0, so the rows still read as ranks.
- The sidewalks are spotless pale slabs in a perfect grid.
- The schoolyard is a flat black sheet.
- From the air the generic blank boxes beside the nine blocks look like an unfinished model.

The seam: yes, it is a problem. It cannot be seen from the sidewalk inside the nine blocks except at block ends (town_core_n2w's right side: a long dark wall and blank beige boxes). In all three air views and at every street end it reads as two different games.

DEFECTS
1. All 8 alleys, for example alley_flats_e1 (Slag Alley) and alley_core_nw (Lamplight Alley): straight, of one width, with nothing at the end. Fix:
   - Give each alley one cause-led irregularity from its layer: a garage built 0.5 to 1 m over the line, a pinch where a lot's fence was moved over (the `moved_fence` item exists once; use it), and a widening at a garage apron.
   - Close each alley's far end on something: a garage across a T-end, a shed, a fence with a gate, or a landmark down the line.
   - Move half the alley cameras to look the other way or from mid-alley, so the set does not repeat one composition.
2. House turns too small to read, every street in the nine blocks (data: 14 of 25 houses and most doubles at yaw exactly 0, the largest 5.2 degrees). Fix: give the "one in eight rebuilt" houses (layers.md) a 3 to 6 degree turn and a different setback and roof form (side-gable, hip, or a flat-roof addition). Keep the company originals square, so the variation has a reason and is visible.
3. The flats_w2 schoolyard (town_flats_w2.jpg, _over_the_fence.jpg): a near-black, untextured plain of about 90 x 60 m, its lines barely visible, one hoop, and pyramid-shaped scrub at the fence. Fix:
   - Use the street asphalt's lighter, patched material, with cracks and crack-seal lines and a puddle at the low corner.
   - Paint four-square, hopscotch and a faded court that read at 40 m, and put a hoop at each end of the court.
   - Add a backstop, a bike rack by the door and a dumpster at the back wall.
   - Replace the fence-line scrub cones with leaf litter and weeds in a strip along the chain link.
   - Break the asphalt with a grass or dirt strip where the old ball field was.
4. Scrub cones, wherever there is lawn (town_library_block foreground, alley_flats_w1 right, alley_pilot right, pilot/after 26 and 39): identical crossed quads spread evenly over open lawn. Fix: move scrub to where neglect puts it (fence bases, foundations, behind garages, vacant lots), vary size by 0.5 to 1.5x and tilt it, and halve the count on kept lawns (upkeep > 0.6).
5. Sidewalks and kerbs in every street view: spotless, an even slab grid, a constant width, and no driveways where lots have garages. Fix:
   - Add a kerb cut and a concrete apron at each lot whose garage or parked car is reached from the street.
   - Heave or sink about 1 slab in 15 by 2 to 4 cm and darken its joints.
   - Put weeds in the joints next to vacant and low-upkeep lots, and add a few patched or asphalt-filled squares.
6. The seam between the nine blocks and the generic blocks (town_air_from_south_east left, town_air_from_north edges, town_core_n2w right): blank untextured tan cubes sit next to detailed blocks. Fix, until the street pass: give the generic boxes the facade material and roof of their district, or hide them from the air cameras the way the off-map pocket was. At minimum, keep them out of the block cameras.
7. Street views close on nothing (town_core_ne, town_flats_e1, town_flats_e2, town_core_nw). Each ends in fog. town_pilot ends on a blank grey tower, and town_core_n2w on a blank beige warehouse. Fix: check sight lines to the steeple, the stack and the chimney from each block camera. Where a street must end in fog, put a near-closing object at 80 to 150 m: a T-junction house front, a tree mass, a pole cluster, or the hill.
8. Retaining-wall tops show green and dark triangle slivers (town_pilot.jpg bottom right, pilot/after 37 and 39 wall faces). The lawn mesh pokes through the wall cap, or the wall-face decal z-fights. Fix: clip the lawn ground polygon to the inside face of the wall, and lift the decal 1 cm off the wall face or drop it.
9. pilot/after/28_court_street_fronts.jpg: the camera is inside a parked car, with its roof frame and mirrors filling the shot. Fix: add a clearance test to the shot script (a sphere cast of 0.5 m at the camera, then step back along the street until it is clear) and reshoot.
10. pilot/after/31_over_the_fence_east.jpg: the shot is all board fence and sees nothing over it. Fix: raise that camera to 2.3 m, or move it to a gate or a chain-link run, and reshoot.
11. Faceted shrubs (town_pilot right, pilot/after 33, 35, 40): one low-poly octahedron-like mesh, repeated. Fix: two or three irregular shrub meshes, non-uniform scale, random yaw, and a lean on some.
12. Districts in the Flats are interchangeable (library_block, flats_e1, flats_w1, flats_e2). Fix: give the 1920s addition faces east of Court (flats_e1, flats_e2) a different house type and roof (hipped foursquares, brick or asbestos-shingle, as layers.md L5 implies). Leave the west Flats as the company doubles, so a glance tells you which side of Court you are on.

BEST THING: the per-face front treatments, and the alley outbuildings tied to households. Brick terraces on the pilot's Mill face, gravel strips on core_ne, chain link on the Garrow Flats, a picket and board mix on Linden, and on the alleys sheds, coops, tyres, a tarp-roofed shed and a van behind a fence. alley_library_block (Library Lane: tyres, broken board fence, a leaning panel, a rust chain-link gate) is the best rollout image and closest to the peg.

VERDICT: return. The average is 3.56, below the 4 pass line, and the Jov question is answered yes for "too straight" and "too neat". This is the second round, and EVALUATION.md says two returns end the job. Unless the second evaluator differs, it goes to the lead, not to a third polish. The lead should look first at defects 1, 2, 3 and 6. They are cheap and cause-led, and they are what Jov's past rejections named.

Previous round (rollout1-K, rollout1-L): not read. Auto mode blocked my request to open these files after scoring, so I cannot say which of their defects are fixed. The lead should compare the defect list above with theirs.

Known and not scored: blank street-name plates, no people or traffic, fog density, the generic outer blocks, and the school's blank back wall.
