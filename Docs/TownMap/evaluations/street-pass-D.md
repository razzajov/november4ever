# Evaluation D: the street pass, whole town (independent)

```
JOB: town map / Harlan Mills, the whole town built from the plan's streets (street pass), shots and checks at 9b2363b, tip 7b1deb4
EVIDENCE: the maker's fixed cameras, 9b2363b, one overcast hour as rendered (Docs/TownMap/town/*.jpg and Docs/TownMap/pilot/after/*.jpg):
  30 block views, 17 alley views, 10 outer views, 3 air views, 4 door close-ups, 6 pilot views. I looked at every image cited below.
  Logs: verify.txt, build23_checks.txt, simcli.txt, console.txt, town.txt, anchor_trace.txt; dab175d:Docs/TownMap/town/verify.txt.
  My own analysis of Assets/StreamingAssets/Data/town/harlan_mills_lots.json (coverage, bare ground) and a top-down render of it.
  LIMITS: Unity runs on another machine, so I took no shots of my own, saw no motion, and could not choose the hour or a camera
  (for example Mill Street looking west at the stack has no shot). I did not run plan_town.py (the repo is read-only for me and the
  script writes files). visual-refs/_verdicts/ does not exist, so I could not calibrate against Jov's past verdicts.
```

## GATE 1: hard checks (playbook part 8)

| Check | Result | Evidence |
| --- | --- | --- |
| needs.md, reading.md (towns named, measured), layers.md | pass | Johnsonburg, Tyrone, Westernport measured; seven layers plus a dated table of marks and fifteen loss events |
| Skeleton redrawable after 30 s | pass | Docs/Town/review/skeleton.png: a cross with a long top; I redrew it (question 2) |
| Every bend, jog, dead end, gap tagged with a layer | pass | every plan street, lot and loss carries `layer`/`event`; the long straight company streets are declared as the broken range |
| Every square metre a lot, street or named open space | pass, two small holes | my union of lots, street ground, alleys and area rects leaves 2,471 m2 of 292,285 m2 uncovered; only two pieces are over 10 m: (-88, 309), 16 m across, between St. Brigid's and the cemetery, and (-144, 241), 11 m, at the west end of Ridge |
| No bare ground over 10 m outside named open spaces | partial | my measure (buildings, wings, things, trees at 1.2 to 3 m radius, fences) finds 61 of 323 non-named lived-in lots with an empty circle over 10 m, 25 over 14 m. Most are borough verges, rail and highway margins and working yards, but some are houses: lot_104 (60, 178) 24 m, lot_096 (90, 280) 20 m, lot_471 (234, 224) 17 m. The plan's own stat says 0 lived-in lots are open by more than 10 m; the game's lots file does not bear that out |
| Each landmark closes a street view, by sight line | pass on paper, half shown in play | the plan's 11 sight lines all close. In the shots the steeple closes Garrow north (town_depot_north, outer_ridge_church), and the tannery chimney, the waterworks and the salt shed close Garrow, Court and Pell south. The stack (330 to 429 m), the water tower (338 to 568 m) and the steeple from the school (526 m) are beyond what the fog shows (about 150 to 200 m in every street shot), and no shot looks west down Mill Street |
| Districts differ in at least four grain settings | pass | grain_differences 6 to 8 for every pair; visible in the shots (sidewalk stock, fences, house types, trees) |
| Each side ends differently | pass | west river and mill; north woods and the bypass on piers; east fields and Corbin Road; south Tanner Hill, the branch embankment, tannery and salt shed |
| Ten most travelled trips traced; times in range | pass | `trips` in the plan; mill gate to the last streetlight 7.4 min; most daily trips under 4 min |
| Public and back route for the important pairs | partial | the routes exist in the plan, but six of the back ways start at a back door (the Lamplight's kitchen door, the library staff door and others) and none of those doors is built (street-pass.md hands them to the architecture thread). In play the alleys can be reached only from their street ends and yard gates |
| Every privacy rung in every district | pass on paper | privacy_ladder; the hidden rungs (under the bypass, back lot) are shot in outer_under_overpass |
| Trees and ground as layers | pass | trees 10,581 with reasons; ground by kind and district |
| Before and after at one scale, plus a one-block close-up | pass | Docs/Town/review/before_after_map.png, before_after_pilot_block.png, pilot/before and after |
| plan_town.py runs clean | not checked | I did not run it (see limits) |
| keep_anchors unmoved | pass | I compared all 12 against dab175d: none moved more than 0.1 m |
| Built stretch of Mill Street unmoved; named places keep street, side, order | pass | St. Brigid's moved 45 m west along Ridge but stays west of the rectory, on the same street and side |
| Bus stops unmoved | **fail (small)** | stop_depot is 5.2 m from where it stood at dab175d ((-209.8, -17.6) to (-210.4, -12.4)), although street-pass.md says it is back |
| Walk times between named places within 15 percent | **fail** | against dab175d: cemetery +22%, cemetery_memorial +18%, exit_corbin_road +23%, dales_garage and its four sub-anchors -16 to -17%, end_tower_lane -16%. The maker accepts these in street-pass.md with reasons; the check has no exception clause |
| Simulation tests pass | pass | SimCli 422 of 422; no "Town:" warnings; only the licensing line in the Unity logs |
| Mill Street lot widths agreed with the shop-front thread | pass | pilot/mill-street-lots.md, every lot agrees |

Gate 1 has one real failure: the walk times (nine anchors), plus the small bus stop slip. Reading EVALUATION.md, I should stop at the first gate that fails. The walk-time failures are reasoned, and none of them is on a daily schedule, so I scored Gate 2 anyway, so the lead can see the whole picture. The verdict does not depend on Gate 1 alone.

## GATE 2: rubric (playbook part 9)

| Dimension | Score | Why |
| --- | --- | --- |
| Has a reason | 4 | Almost any break I point at traces to a layer: the 8 degree bend at the crossing, the Pell jog, Furnace swinging 20 degrees, Ridge on the contours, gaps dated by event. A few marks read as having no cause: the brown slabs and the black hexagon (D5, D6). |
| True to the pegs | 3 | At street level it is a plausible Rust Belt town: the Flats streets and the alleys could sit beside pegs 04 and 08. From the air it sits on a wide, flat floor with hills far off and big featureless planes (a field, a car park, an ash tip), where pegs 01 to 03 press the town into a narrow valley with wooded slopes at the last fence. |
| Learnable | 4 | A cross with a long top, two north-south spines each closed by a landmark at both ends, the curve of Ridge across the top. I could give a stranger directions. Fog hides the stack and the water tower, which the skeleton depends on. |
| Filled | 4 | Every block is lots to the middle, and yards are used by who lives there (pilot 00, 04; alley shots). Ridge lawns, boarded Ridge houses, borough verges and rail margins still have 15 to 30 m of nothing. |
| Distinct districts | 4 | Core brick and shopfronts, Flats fences and porches, the emptied east in scrub, Ridge iron railings, pines and three-storey houses, rail yards with gravel and sheds. You can tell from one glance in most shots. The east Flats and the west Flats are close. |
| Edges | 4 | Each side ends differently and the reasons are written. The east edge is a single ploughed texture laid against the sidewalk with no verge, ditch or fence (outer_east_fields, loose_orchard), which does not look believable up close. |
| Shows its losses | 4 | Loss clusters south-east (east_2, east_3: scrub, stumps, steps to nothing), Mill Street has teeth missing, and the rail side has dead yards, each with a dated event. You can tell what left and roughly when. The evidence objects sometimes read as generic boxes. |
| Works at eye level | 3 | Good: the south ends close on the tannery, the waterworks and the salt shed; the steeple closes Garrow; the alleys reveal and hide over fences; Orchard and Depot North show slope. Weak: the long views end in plain grey fog, and the industrial and edge views are big blank planes and walls (flats_w2, rail_3, loose_furnace, substation). Gravel shows through the open doors of the diner, the laundromat and Dale's. |
| Serves the game | 3 | Twenty-one alleys are walkable, nine with working gates, and who sees you differs by route. But the back ways the schedules were designed around start at back doors that do not exist, so Tyler cannot step out of the Lamplight's kitchen into the alley or slip home without passing the front window. That choice is what this dimension is about. |

Average 33 / 9 = **3.67**. Below the pass line (average 4 or more, and 4 or more on *has a reason*, *filled* and *serves the game*): *serves the game* is 3.

### The three questions

1. **"Point at any bend, gap or block. Why is it like that?"** Mill Street's 8 degree bend at the crossing: two surveys met (L2). The 8 m jog in Tanner, Ash and Furnace at Pell: the 1926 addition was staked from a different point (L5). Lowell and the east cross streets 4 degrees off: squared to the turnpike (L5). West Furnace Street swinging 20 degrees: pushed through to meet Depot Road for the coal trucks (L3). The empty south-east blocks: the first and second shutdowns and the blight grant (L7, dated). Garrow running dead straight for 605 m: one company surveyor in one summer, declared as the broken range and closed by the steeple and the chimney. I found no break whose only reason is "to look less regular". The only marks I could not account for by looking are objects, not streets: the brown slabs (D5) and the black hexagon (D6).
2. **"Close the map. Draw the town."** Mill Street runs east-west from the chained mill gate and the stack, through the crossing with the Millrace, past the Lamplight and the shelter, out to Corbin Road and the fields. Court Street crosses it north-south, up to the park gate and memorial, with the church steps above, and down through the Flats to the waterworks. Garrow is parallel on the west, from St. Brigid's steeple down to the tannery chimney; Pell is parallel on the east, from the water tower down to the salt shed. Depot Road curves along the tracks on the west, under the bypass. Ridge Avenue arcs across the top. Past Pell the 1926 streets lean a little and empty out towards Lowell and the fields. I could draw it.
3. **"Two locals who know each other: how each gets home, where they meet, where one avoids the other."** Tyler works the fryer at the Lamplight (-42, 15) and lives in the Garrow Street flats on Mill Street's north side (-86, 6.5). Elena works at the library (44, -6.5) and lives in the flats on Mill Street's south side near Pell (84, -6.5). They meet on Mill Street between the shelter and the library bench, and at the 07:00 bus. To avoid her, Tyler can take Lamplight Alley (z 37.5) from Garrow to Court and never stand on Mill Street. Elena can leave by Library Lane behind the library. But neither of them can start the back way from inside, because there is no kitchen door and no staff door. They must go out the front door, in view of the street, and walk round to the alley mouth. There is an answer, but only half of it is built.

## Pilot question: would Jov reject it as flat, boxy, too straight or too neat?

**Partly yes.** At street level in the Flats, the Core side streets and the alleys, no: the houses are turned and set back unevenly, and the yards, fences and alley surfaces are messy in the right places (town_pilot, town_flats_e1, alley_core_ne, alley_library_block, alley_east_2).

These would draw the same words:

- **Flat.** The air views put the town on a broad plain with large single-texture planes: the ploughed fields in town_air_from_south_east, the black hexagon and the open green between river and track in town_air_from_south_west, and the mill car park in outer_substation. The east edge is a striped texture against a kerb (outer_east_fields).
- **Boxy.** The schoolyard's 60 m windowless back wall (town_flats_w2, town_flats_w2_over_the_fence). The Mill Street rears as stacked plain boxes (alley_core_nw, pilot 12). Long uniform board-fence enclosures round empty gravel (town_rail_3, town_loose_furnace, town_loose_lowell). Flat brown slabs (town_loose_mill_west, town_rail_1).
- **Too straight.** The company grid's 500 to 605 m straight lines and its square blocks are a deliberate, documented choice. The air views show them, and Jov has rejected "too straight" before. The answer to that is in layers.md, but Jov will see the grid before reading it.
- **Too neat.** The sidewalks are one clean slab size, and the kerbs are continuous almost everywhere outside the rail district.

## COMPARED WITH GOLD (the pilot block, Docs/TownMap/pilot/after)

- **Equal** on yards, alleys and the Flats street fronts: the roll-out carries the pilot's rules faithfully.
- **Worse** on the edges, the industrial ground and the landmark views, which the pilot did not have to carry: large planes, long blank fences, and stand-in slabs.
- **Better** in one place: the south street ends now close on something (outer_garrow_south, outer_court_south, outer_pell_south).

## DEFECTS (each located, each with a fix)

1. **Walk times outside 15 percent** (build23_checks.txt; verified against dab175d): cemetery 374 to 458 m, cemetery_memorial 422 to 497 m, exit_corbin_road 365 to 450 m, Dale's garage and its sub-anchors 308-321 to 255-268 m, end_tower_lane 567 to 474 m. *Fix:* give the cemetery a gate and path from Ridge near the old anchor (-35, 289) so the walk returns within 15 percent. For the rest, either move the anchors or have the lead amend the rule in the playbook for anchors that no schedule uses. Do not leave a hard check failing on the maker's own say-so.
2. **stop_depot is 5.2 m off its old spot** ((-209.8, -17.6) at dab175d, now (-210.4, -12.4)). *Fix:* put it back, or correct street-pass.md, which says it is back.
3. **No back doors** (plan `back_doors`: the diner's kitchen door onto Lamplight Alley at (-42, 37.5), the library staff door and four others). The back ways in needs.md start at them. *Fix:* build at least the Lamplight kitchen door and the library staff door before this merges, with the architecture thread's agreement, or rewrite the trips' back ways to start where play can actually start them.
4. **Gravel inside the open doorways** of the diner, the laundromat and Dale's (door_diner_door, door_laundromat_door, door_dales_garage_door): the lot's gravel cover runs under the building and shows where the floor should be. *Fix:* cut ground covers out of every named building footprint, or carry the interior floor to the threshold.
5. **Brown wooden-looking slabs** on gravel: a row of six west of Garrow by Mill Street (town_loose_mill_west, left), one 20 m slab on the ballast (town_rail_1), boards in Cinder Lane (alley_rail_3), one right of the sidewalk under the bypass (outer_under_overpass), one on the forecourt (town_loose_depot). If these are the rail-closure "floor slabs with bolts", they read as decks. *Fix:* use cracked concrete, flush with the ground, with bolt stubs, broken edges and weeds in the joints.
6. **Black hexagon slab with a dotted white edge** in the open ground south-west of the mill (town_air_from_south_west, foreground; probably the plan's ash_tip). *Fix:* give it a low mound, scrub and a blended edge, or the material the plan names for it.
7. **East edge as one texture**: Corbin Road and Lowell (outer_east_fields, town_loose_orchard, outer_lowell_north right side) have the ploughed field running to the sidewalk or the asphalt edge, with no verge, ditch, fence or hedgerow, and paired streetlights continue into open country. *Fix:* add a 2 to 4 m grass verge and a ditch, then a wire fence or hedgerow at the field. End the lights at "the last streetlight" the plan names. Break the field's stripes with a headland and a different crop or stubble.
8. **Blank boxes**: the school's windowless back wall about 60 m long (town_flats_w2); the Mill Street rears as plain boxes with no doors, stairs or meters (alley_core_nw, pilot/after 12); the board enclosures 60 to 80 m long round empty gravel (town_rail_3 right side, town_loose_furnace, town_loose_lowell). *Fix:* add windows, doors and downpipes to the school's rear; add back doors, fire stairs, meters and vents to the Mill Street rears; break each fence run with a gate, a missing board, a chain-link section, and stock showing over the top.
9. **Barbed wire floating past its post**: alley_rail_1, right side, three strands running past the last post into the air. *Fix:* end the strands at the post.
10. **Open ground in lived-in lots and borough strips** (my measure): verges along the park's south edge (lot_106, 107, 108 near (8 to 38, 182), 14 to 16 m), lot_082 (222, 242) 26 m, railway margin lot_009 (-228, 142) 30 m, boarded Ridge houses lot_104 (60, 178) 24 m and lot_096 (90, 280) 20 m, and Ridge lot_471 (234, 224) 17 m. *Fix:* give the verges what the borough leaves (no-mow scrub, a bench, a sign, a stump); give boarded houses what squats in a yard (a mattress, saplings, a tarp); rerun the bare test on the game's lots file, not only the plan.
11. **Hole at (-88, 309)**, 16 m, between St. Brigid's lot and the cemetery: the game's cemetery rect starts at z 339, while the plan's cemetery starts at z 300. *Fix:* make area_rects use the plan's outline.
12. **Fog eats the long-view landmarks**: the stack (330 m from the Lamplight), the water tower (338 to 568 m) and the steeple from the school (526 m). Every street shot greys out at about 150 to 200 m (town_core_nw, town_core_ne, town_flats_e1). *Fix:* take a fixed shot down Mill Street west from the Lamplight at the game's day hour. If the stack is not visible, use height fog or a shorter fade for tall silhouettes, so landmarks read as shapes while the streets stay foggy.
13. **The woods are a uniform wall of the same canopy blobs** (town_loose_ridge, town_loose_lowell, town_loose_hill_lane right). *Fix:* use bare November trunks in front, vary the crown sizes, thin the edge, and add an understory and fallen wood at the last fence.

## BEST THING

The alleys and the south street ends. Each alley is its own surface and use: patched asphalt behind Mill Street, cinders with a grass crown in the Flats, mud ruts in the emptied east, iron railings on Laurel Lane. Kessler Alley ends at a gated fence with a house behind it. Garrow, Court and Pell each end on one specific thing (the tannery chimney, the waterworks, the salt shed) with Tanner Hill behind. Keep and copy these.

## VERDICT: **return**

Average 3.67; *serves the game* 3; one Gate 1 hard check fails (walk times), plus the bus stop slip. The single change that would move the most is defect 3: the back doors. With the kitchen door and the staff door built, the alley network becomes the route choice the game was designed around, and *serves the game* goes to 4. The rest is finishing on the edges and the industrial ground (defects 4 to 8).

## Previous rounds

I read street-pass-A.md and street-pass-B.md only after the scores above were written. I did not change the scores. Each status below is judged from this round's evidence.

**Fixed**
- All plan lots reach the game (A1): 427 lots; Ridge north side and the rail strip are built. The unclaimed strips by the mainline and south of Coal and Lumber (B3, B4) are gone: my coverage check finds no hole over 16 m.
- Every landmark built as a water tower (A2, B2): the waterworks is a brick pump house, the salt shed is a gabled shed with a pile, the substation is a fenced yard.
- Tannery ruin and chimney (A3): built, and they close Garrow south (outer_garrow_south).
- Tanner Hill and the branch embankment in the terrain (A5): the hills now close the south views (town_rail_3, town_loose_furnace).
- St. Brigid's as an office block (A12, B8): it now has a gable front, a spire, lancet windows and a rose window, and it closes Garrow north.
- Rail shots showing no rail (B10): town_rail_1 is on the tracks, and rail_2 and rail_3 are on Depot Road.
- Uniform sidewalks (B12): the stock now differs by district (greenish Ridge slab, grey Flats, tarmac on the rail side).
- Evidence not from one commit (B13): everything is at 9b2363b.

**Partly fixed**
- Woods with no trees (A4, B1): the woods are planted, but as a uniform wall of the same canopy blobs (my defect 13). Fields and meadows still have no hedge or fence dressing at the road (my defect 7).
- South-east and east rim as a hard line (A9): the hills and woods are behind it, but at eye level the ploughed field still meets the kerb (my defect 7).
- Bus stops moved (A7, B5): three are back; stop_depot is still 5.2 m off (my defect 2).
- Under the bypass as a planted grid (A11, B9): the piers show in the air view and the rows of saplings are gone. In outer_under_overpass the deck is still a thin slab with no pier in frame.
- Ruler-straight core alleys with no closure (B7): nine alley ends are now fenced with working gates (alley_kessler_closed_end). The alleys are still single straight lines with no jog.
- Evenly spaced cone weeds (A10): they cluster more along lot lines, but Pell's east side still has scattered cones (town_east_3, left).
- Bare lawns on hill lots (B11): lot_096 (90, 280) is still about 20 m open (my defect 10).

**Still present**
- Back doors (A6): none is built (my defect 3, now the deciding defect).
- Walk times over 15 percent (A8, B6): the same nine anchors. They are now recorded as accepted in street-pass.md, but the hard check still fails (my defect 1).
- Gravel inside doorways (A13): diner, laundromat and Dale's (my defect 4).
- Rail-side stock as plain boxes (A14): still red and grey blocks in alley_rail_3.
- alley_rail_1 shot through a fence, with wires ending in mid-air (A15): unchanged (my defect 9).
