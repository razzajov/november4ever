# Playbook: set dressing

Status: design draft. The dressing data and the code that reads it are built in the diner pilot. No worker jobs until that pilot is approved and a cold run passes.
Gold example: the Lamplight Diner, once approved
Pegs: `visual-refs/dressing/<place>/`
One job is: every surface in one room (or one kind of surface across a building)
Expected effort: half a day for a room

First read `objects-which-route.md`. Dressing uses objects from `smalls.md` and `prop.md`. If an object you need does not exist, that is a separate job: ask for it, do not improvise one.

## 1. Why this exists

This is the job that turns a room with furniture into a place people use. It is also where the room starts to talk about its people. A table tells you whether someone just left, whether anyone has cleared it, whether the place is keeping up. In a game where people are the content, a dirty table that stays dirty because Tyler is alone on shift is a piece of story the player reads without being told.

So dressing is not decoration scattered at random. It is evidence. Every surface answers: who was here, how long ago, and who has not got round to dealing with it.

## 2. Locked

1. **Pegs first.** At least six real photos of this kind of place in use: not the brochure shot, the ordinary Tuesday. For the diner: tables mid-meal, tables just left, the counter, the pass, the till, the coffee station.
2. **Read the pegs surface by surface.** For each kind of surface write what is on it, how many, and where it sits: against the wall, at the window end, in reach of the seat. This note goes in the pegs folder as `reading.md`. It is the most important step and the one most often skipped.
3. **Dressing is data.** Each kind of surface gets an entry in `Assets/StreamingAssets/Data/dressing.json`: what is always there, and what is there in each state. Nothing is placed by hand in a scene.
4. **Three layers per surface.**
   - **Fixed.** What lives there all the time. Diner table: napkin dispenser, salt, pepper, ketchup, sugar, menus. These go where a real server puts them, usually pushed to the wall or window end.
   - **State.** What changes with use. *Set* (ready for a customer), *in use* (someone is eating), *left* (they have gone, nothing cleared), *wiped* (cleared, still damp, nothing reset).
   - **Trace.** One small thing left by a particular person or moment: a folded newspaper, a child's crayon drawing on the place mat, a tip in coins.
5. **States follow the simulation.** A table is *in use* when a local or townsperson is sitting at it, *left* when they go, and stays *left* until someone on shift clears it. An understaffed hour should look understaffed.
6. **Nothing is square.** Every item gets a small random turn and shift from the seeded generator, within the ranges below. No two items are parallel unless a person lined them up.
7. **Place for the seat, not the camera.** Things are where the person sitting there would have put them: the mug by the right hand, the plate pushed away when finished.
8. **See it in play** from the door, from a seat and walking past, at a busy hour and a dead hour.

## 3. Ranges

| Thing | Range | Notes |
| --- | --- | --- |
| Fixed items per table | 4 to 7 | Not the same count on every table |
| Shift from the ideal spot | 1 to 5 cm | |
| Turn | Any angle for round things; 3 to 25 degrees off square for boxy and flat things | A menu exactly square to the table edge looks placed by a machine |
| Tables in each state at a quiet hour | Most *set*, 1 or 2 *left*, 0 or 1 *in use* | |
| Tables in each state at a busy hour | Half *in use*, 1 to 3 *left*, the rest *set* or *wiped* | |
| Something missing | 1 table in 4 lacks one fixed item | No ketchup, because the next table borrowed it. That table has two |
| Traces | 1 for every 3 or 4 surfaces | More than that and it becomes a prop shop |
| Bare surface | No table, counter or shelf in view is completely empty unless the story says so | An empty surface in a used room is the failure this playbook exists to fix |

## 4. Your call

- **What hour of what kind of day is this room at its most itself?** Dress that first, then the others.
- **Which table is the regulars' table,** and what shows it?
- **What has the place run short of?** Mismatched replacements, one menu for two tables, a hand-written "no pie today".
- **Where does mess gather that nobody deals with?** The end of the counter, the shelf under the till, the windowsill.
- **What did the last person at each *left* table leave behind,** and what does it say about them?

## 5. Story line first

One sentence for the room, and one for each trace. Take them from the locals' files: who eats here, who works here, at what hours.

- "The Lamplight at ten past nine: the breakfast rush has gone, Tyler has not come out from the fryer, and three tables still have their plates."
- "Booth two: Walt's. The paper is folded to the crossword and the pen has been left for tomorrow."
- "The counter end by the till: Dolores's glasses, a stack of unpaid supplier invoices under the sugar."

If a named local sits here regularly, their trace must agree with their file. Check before inventing.

These examples show the voice only. They have not been checked against the locals' files. Yours must be.

## 6. Menu plus one

**Menu:** whatever is in this place's smalls kit and prop list. Use what the pegs show, in the numbers the pegs show.

**Plus one:** each room gets one thing that is not in the kit and came from a peg or a local's file. If it needs making, it becomes a smalls job.

**Used list:** `used/set-dressing.md`. No trace is repeated anywhere in town. A crossword left on a table happens once.

## 7. Good, and dead

**Dead** looks like:

- Every table identical: the same five things in the same five places.
- Everything centred and square.
- Things spread evenly over the surface instead of gathered where a hand would leave them.
- All tables clean and set, at every hour.
- So much clutter that nothing can be read.
- Mess with no author: plates on a table where the chairs are tucked in and nobody could have sat.
- Dressing that ignores the people: a full breakfast on Walt's table at an hour his file says he is at the yard.

**The gold example is the bar, not the template.** A bar, a kitchen or a library desk dressed by this playbook should look nothing like the diner.

**One range may be broken** with a reason from the story line.

## 8. Hard checks

- [ ] `reading.md` exists for the pegs
- [ ] All dressing is in `dressing.json`; nothing hand-placed in a scene
- [ ] No surface in view is completely empty (unless listed, with a reason)
- [ ] No two tables carry the same set of items in the same positions
- [ ] No boxy or flat item within 3 degrees of square, unless listed with a reason
- [ ] Nothing floats, sinks into, or hangs off its surface
- [ ] States change in play: sit a local down and stand them up, and the table goes *in use* then *left*
- [ ] Each trace matches the named local's file
- [ ] Frame rate in the room is unchanged from before (the kit is one material: it should cost almost nothing)
- [ ] Simulation tests still pass

## 9. Life test and rubric

The evaluator takes its own shots from the door, from a seat, and a 30-second walk through, at a busy hour and a dead hour, and reads the story lines.

| Dimension | 1 | 3 | 5 |
| --- | --- | --- | --- |
| True to the pegs | A film-set diner | Right things, wrong habits | Things sit where they sit in the photos |
| Lived in | Showroom | Clutter present, evenly spread | You can tell which tables were just used and which have been waiting |
| Irregular | Copy and paste | Varied, but by an obvious rule | Every table is its own small scene |
| Specific | Any diner | A struggling diner | This diner, today, with these people in it or just gone |
| Reads in play | Noise | The room reads as a diner | From the door you can see who has been here and what state the place is in |
| Serves the game | Decoration | Mood | It tells you something about a local that you could act on or ask about |

Pass: nothing below 3, average 4 or more, and 4 or more on lived in, specific and serves the game.

The question the evaluator must answer in words: **"Without any dialogue, what can I tell about the people here from the surfaces alone?"** If the answer is "nothing", it is returned.

## Known mistakes

To be filled from the pilot.
