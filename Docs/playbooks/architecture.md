# Playbook: architecture

Status: draft. Written from the two buildings jobs that Jov has already seen: the lived-in frame houses (`HouseBuilder.cs`) and the Carnegie library front (`LibraryFront.cs`). Cold run pending.
Gold examples: `Docs/LookPass/p5_homes_before_after.jpg` (a family) and `Docs/LookPass/p4_library_before_after.jpg` (a landmark)
Pegs: `visual-refs/architecture/<type or place>/`
One job is: **one building type** (a family: every brick shopfront, every walk-up) **or one named building** (a landmark: the Rialto, St. Brigid's)
Expected effort: one to two days. This is the largest job type and is not for the least experienced worker.

## 1. Why this exists

Most of what the player looks at, most of the time, is the outside of buildings. Today most of them are plain bays on a box: flat wall, window holes, flat roof. That is the "plane geometry" complaint, and no amount of texture fixes it, because the problem is the shape.

Real buildings are not boxes with pictures on. They are **layers of depth, layers of time, and four different sides.** A 1905 brick block got a new shopfront in the fifties, vinyl over the cornice in the eighties, and a sheet of plywood last year. Its front was built to impress, its side was built cheap, and its back was never meant to be seen. The town's whole history, in the town plan, is written on its walls if we build them this way.

Buildings also carry people. Whose light is on, which shop is dark, which porch has a chair on it: the architecture is where the player first reads who lives where and how they are doing.

## 2. Locked

**Before any single building: decide the town's architecture from the map.** Architecture is designed after the town map has passed (`town-map.md`), never before, because the map says what each lot is. For every district, take from the map its lot widths, building types, heights and how full it is, then write `visual-refs/architecture/town-schedule.md`: one line per lot or run of lots saying what stands there, how many storeys, when it was built and what has happened to it since. Named places first, then the rest. This schedule decides which families and landmarks are needed and in what order. Build what the most people see first: the main street, then the homes of the named locals, then the rest.

**Exterior and interior are designed together.** For any building the player can enter, the same thread builds the outside and the base interior (`interior.md`, stage 1), so that openings and wall thickness agree. Finishing the interior is a later job.

Buildings are built in code from the town data, never modelled by hand in a scene. A **family** is a builder that draws many different buildings of one type from a seed, like `HouseBuilder.cs`. A **landmark** is one named building drawn after one real one, like `LibraryFront.cs`.

1. **Pick real buildings, by address.** A family needs 5 to 8 real examples of the type from mill towns in western Pennsylvania or similar. A landmark needs **one** real building, photographed from the front, both sides if visible, the back if you can find it, and at least two close details. Record where each is.
2. **Do a reading before any code.** Write `visual-refs/architecture/<name>/reading.md` with:
   - **Measurements.** Frontage, depth, storey heights, number of bays. Count bricks or use a door (about 2.0 m) to scale.
   - **Anatomy, bottom to top.** What it stands on; the ground floor; the upper floors; how it ends at the top.
   - **Depth list.** Everything that stands forward of or back from the main wall, and by how much (see part 3).
   - **The four sides.** What the side and back look like. If the photos do not show them, find a similar building that does.
   - **Time layers.** What is original, what was added or replaced, and roughly when.
   - **Attachments.** Everything fixed on afterwards: pipes, meters, wires, signs, aerials, vents, lights.
   - **How it meets the ground.** Steps, cellar hatch, kerb, weeds, where the pavement has cracked.
3. **Lead review of the reading.** For a landmark, and for the first building of any family, the lead reads it before code is written. A wrong reading cannot be rescued later.
4. **Build in its own file.** `Assets/Town/Runtime/<Name>Builder.cs` or `<Name>Front.cs`, called from `BuildingBuilder` the way the house and library builders are. Do not rewrite the plain bay builder: it stays as the fallback and as the "before".
5. **Keep the contract with the town.** Front faces +Z on the plane z = 0; x runs along the frontage; y = 0 is sidewalk level. Door positions, door anchors, plinth height and the footprint come from the plan and **must not move**. People walk to these. Anything can change except where the doors are and how much ground it covers.
6. **Seeded, not random.** All variation comes from the building's own seed, so the same building is the same every time the town is built.
7. **Use the town's materials.** Wall, roof and trim materials come from the palette and kit. A new material is a separate request.
8. **Rebuild and look.** `powershell -File Tools\Town\unity_run.ps1 TownBatch.Verify verify` rebuilds the street and checks every anchor is present and reachable. Then `TownLook.Shoot` for the street pictures.
9. **Walk it.** In play, walk past on the near pavement, the far pavement, and round the back through the alley. Go in and out of every door.

## 3. Ranges

These are the numbers that stop a wall being flat. Every one of them is something the plain bays lack.

**Depth, measured from the main wall face**

| Element | Range | Notes |
| --- | --- | --- |
| Window set back into the wall | 10 to 25 cm | The single biggest fix. A window flush with the wall is a sticker |
| Door set back | 15 cm to 1.2 m | Shop doors are often recessed in a splayed entry |
| Sills and lintels standing forward | 3 to 10 cm | |
| Cornice or parapet cap overhang | 15 to 60 cm | |
| Base course or plinth standing forward | 3 to 12 cm | |
| Piers between bays | 5 to 20 cm | |
| Shopfront fascia and awning | 0.3 to 1.5 m | |
| Porch, stoop, bay window, fire escape | 0.9 to 2.5 m | |

**Irregularity**

| Thing | Range | Notes |
| --- | --- | --- |
| Out of plumb | 0.5 to 1.5 degrees | As the houses do now |
| Sag in a roof ridge, porch roof or long lintel | 5 to 45 cm over the run | More on timber, almost none on masonry |
| Window sizes within one wall | Within 8 percent of each other | Replaced windows never quite match |
| Roofline height between neighbours | Differs by 0.3 to 1.5 m | A street with one continuous roofline is dead |
| Frontage widths within a row | Vary by 10 to 30 percent | |
| Setback from the pavement line within a row | 0 to 60 cm | |

**Time and state**

| Thing | Range | Notes |
| --- | --- | --- |
| Time layers per building | 2 to 4 | Original, plus at least one later change |
| Boarded, bricked-up or blocked openings | 0 to 30 percent, by the district's vacancy in the town plan | |
| Attachments per storey of frontage | 2 to 6 | Downpipe, meter, lamp, wires, sign bracket, vent |
| Sides finished differently from the front | Always | Cheaper material, fewer openings, no ornament |

**Budget:** to be fixed in the pilot. As a starting point, 600 to 2,500 triangles for an ordinary building and up to 6,000 for a landmark. Depth comes from a few well-chosen ledges and recesses, not from fine detail.

## 4. Your call

- **What was this building when it was new, and what is it now?** The gap between those is the design.
- **Who changed it, when, and how cheaply?**
- **What is at the top?** The silhouette against a grey sky is what the player sees from down the street. Parapet, gable, chimney, water tank, aerial, a sign frame with no sign.
- **What is the back like?** Now that blocks have alleys, the back is seen. Lean-tos, back stairs, a blocked-up door, bins, a different brick.
- **Which windows are lived behind?** Curtains, a blind half down, a box fan, a plant, a blanket for a curtain, nothing at all.
- **For a family: what varies and what never does?** Decide which five or six things the seed changes so that no two neighbours look alike but all are clearly the same kind of building.

## 5. Story line first

One sentence per landmark, or per family plus one for each named building in it. Take it from the town plan's history and the locals' files.

- "The Garrow Street walk-ups: built by the paper company for mill hands, three storeys of the same flat forty times over, each one altered by whoever could afford to."
- "The Rialto, 1928: the last thing in town built to be beautiful, dark since the bypass, the marquee letters taken one at a time for other signs."

These examples show the voice only. They have not been checked against the town plan beyond its history section. Yours must be.

## 6. Menu plus one

**Types Harlan Mills needs**, each a family job unless marked: brick shopfront with flats over; company walk-up; frame house (done); managers' Victorian; corrugated shed and loading dock; corner market; gas station (landmark-ish); church (landmark); cinema (landmark); bank (landmark); school (landmark); the mill itself (landmark, the largest).

**Parts to draw on**, from real buildings of the period:

- Tops: corbelled brick cornice, pressed-metal cornice, stepped parapet, false front, gable with return, mansard
- Openings: segmental brick arch, stone lintel, paired windows, bay window, transom over a door, glass-block infill, a window made smaller with a brick or plywood surround
- Shopfronts: recessed entry with angled glass, tiled stall riser, roller shutter, later aluminium frontage, sign board over an older painted sign
- Sides and backs: blank party wall with a painted ghost sign, a scar where a neighbour was demolished, fire escape, back porch stack, coal chute, lean-to
- Later layers: vinyl or aluminium siding over part, asphalt "brick" sheet, a satellite dish, window air conditioners, security grilles, plywood
- At the ground: stoop, cellar hatch, area railings, bollard, patched pavement

**Plus one:** one feature from your pegs that is not on this list.

**Used list:** `used/architecture.md`. Signature features of landmarks are not reused elsewhere in town.

## 7. Good, and dead

**Good.** In the houses: the ridge sags, the porch posts lean, the siding changes colour partway, the windows do not match. In the library: you can name the real building it came from, and it has a base, a body and a top.

**Dead** looks like:

- A box with window pictures on it. Nothing stands forward or back.
- One wall treatment wrapped round all four sides.
- A flat top: no cornice, no parapet, nothing against the sky.
- Evenly spaced identical windows from edge to edge.
- A row where every building is the same height and width.
- Wear applied as a texture while the shape stays perfect.
- Old and new not distinguished: everything the same age.
- Every variation at once on every building, so the street is noise. Most buildings in a row are quiet. One or two are odd.
- Real proportions lost: storeys too low, doors too wide, a three-storey block no taller than the house beside it.

**It must not be a copy of the gold examples.** A brick shopfront should borrow the houses' method and none of their features.

**One range may be broken** with a reason from the story line.

## 8. Hard checks

- [ ] `reading.md` exists, with measurements, and names the real buildings
- [ ] Doors, door anchors, plinth and footprint unchanged; `TownBatch.Verify` passes with every anchor reachable
- [ ] Every window and door is set back from the wall face
- [ ] The top is not a flat edge: something caps or breaks it
- [ ] Sides and back differ from the front
- [ ] At least two time layers can be pointed to
- [ ] For a family: ten buildings drawn from ten seeds, side by side, no two alike and all one type
- [ ] Neighbouring rooflines differ in height
- [ ] Within the triangle budget; no new materials without approval
- [ ] The same seed gives the same building
- [ ] No gaps on sloping ground; nothing floats
- [ ] Night: windows light as before, signs still work
- [ ] No console errors; simulation tests pass

## 9. Life test and rubric

The evaluator takes its own shots: from the far pavement, from 40 m down the street, from the alley behind, and at dusk. For a family it looks at the row of ten. It sets them beside the pegs and the reading.

| Dimension | 1 | 3 | 5 |
| --- | --- | --- | --- |
| True to the pegs | A game building | The right type | You could find its relatives on a real street in a real mill town |
| Depth | A flat wall with pictures | Some ledges and recesses | Light and shadow fall on it as on a real front, even in flat November light |
| Lived in | Finished yesterday | Dirty | It has been altered, repaired and neglected, in that order |
| Irregular | Ruler and grid | Varied by formula | Off true the way old buildings are, and each one differently |
| Specific | Any town | A rust-belt town | Harlan Mills: it carries a piece of the town's history you could read off it |
| Reads in play | Wallpaper as you walk past | A believable street | The silhouette is recognisable from down the street; you could give directions by it |
| Of the era | Too clean, too detailed, or too modern | Fits | Sits with the houses and library as one town |
| Serves the game | Scenery | Mood | It tells you who lives or works there and how they are doing |

Pass: nothing below 3, average 4 or more, and 4 or more on depth, lived in and reads in play.

The question the evaluator must answer in words: **"Cover the textures in your mind. Is the shape alone still a real building?"** If the grey shape is a box, it is returned.

## Known mistakes

- Moving a door to suit the design. The people walk to the doors in the plan.
- Solving flatness with a busier texture.
- Building a beautiful front and leaving the side and back as plain boxes.
- Making a landmark from several buildings averaged together. A landmark comes from one.
- Checking only the street picture and not walking round the back.
