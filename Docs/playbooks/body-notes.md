# Playbook: body notes

Status: ready to cold run. No pilot needed: this is a writing job on the locals' files.
Gold example: the body notes for Tyler and Elena, to be written by the lead first
One job is: one local
Expected effort: 20 minutes

## 1. Why this exists

All 40 locals currently move the same way. Before anyone animates anything, each local needs a written body: how they stand, walk, wait and sit, and what their hands do. This turns animation into choosing and adjusting, and it means a player can recognise Walt from across the street by how he moves. It is characterisation, written the same way as the rest of their file.

## 2. Locked

1. Read the local's whole file (`locals/<name>.md` and `.json`) and their entries in `locals/_continuity.md`.
2. Add a `"body"` block to `Assets/StreamingAssets/Data/locals/<name>.json` with exactly these keys, each one or two plain sentences:
   - `posture`: how they stand when nobody is looking
   - `walk`: pace and manner, and what changes it
   - `waiting`: what they do at a bus stop or in a queue
   - `sitting`: how they sit, and where they choose to
   - `hands`: what their hands do when idle
   - `habit`: one repeated physical tell
   - `with_people`: how the body changes near someone they like, and someone they do not
   - `tired_or_low`: what changes when they are worn down
3. Add a matching short "Body" section to their `.md` file.
4. Everything must follow from something already in the file: age, job, injuries, history, temperament. Add nothing that contradicts it. Invent no new backstory.
5. Describe what can be seen. "Rubs his left knee before standing" can be animated. "Carries his grief in his shoulders" cannot.

## 3. Ranges

| Thing | Range |
| --- | --- |
| Length of each entry | 8 to 30 words |
| Walking pace | Stated against the town's normal 1.4 m/s: slower, normal or brisker |
| Habits | Exactly one. More and none of them will be noticed |

## 4. Your call

- The habit. It should be small, repeatable and theirs alone.
- What their body gives away that their words do not.
- How their job has shaped them: a fryer's burns and sore feet, a librarian's quiet movements, thirty-one years at a paper machine.

## 5. Story line first

One sentence: "what would you notice about this person from across the street, before you could see their face?"

## 6. Menu plus one

Things a body can say: favouring a leg; hands in pockets against the cold; never sitting with their back to the door; touching things straight; smoking and where they hold it; checking a phone that has not rung; standing too close or too far; a way of carrying a bag. **Plus one:** one thing from outside this list.

**Used list:** `used/body-notes.md`. No two locals share a habit. Family members may share one thing on purpose, and should say so.

## 7. Good, and dead

**Dead:** "Stands with good posture. Walks at a normal pace." Adjectives instead of actions. A habit taken from a stock list of quirks. Every old person stooped and every young person slouching.

## 8. Hard checks

- [ ] All eight keys present, each within length
- [ ] Every statement is something a camera could see
- [ ] Nothing contradicts the local's file or `_continuity.md`
- [ ] Habit not already on the used list
- [ ] JSON still loads: `dotnet run -- test` in `Tools/SimCli` passes

## 9. Life test

The evaluator reads the eight lines with the name removed, alongside three other locals' notes, and tries to say which local it is. If it cannot, the notes are too generic and are returned.
