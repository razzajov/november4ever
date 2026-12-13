# Jobs and playbooks

How work on November Forever is split up, handed over and judged. Read this before taking or giving any job.

The short version: **a job is only handed to a worker after someone more senior has done it once, had it approved, and written down how.** The work is then judged by someone other than the person who made it.

## Roles

Roles are about what a thread is trusted to decide, not who it is. One thread may hold different roles on different days, but never two roles on the same job.

| Role | Level | Decides | Produces |
| --- | --- | --- | --- |
| **Lead** | most capable | Design, what "good" means, when a pilot is good enough | Peg boards, pilots, pilot packs, the rubric |
| **Writer** | middle | How to explain a proven method | Playbooks, job cards, the cold-run report |
| **Worker** | any | The open choices named in the playbook | One finished job |
| **Evaluator** | at least one level above the maker of what it judges | Pass or return | A scored review with named defects |
| **Integrator** | middle | Merge order | Merged work, re-shot cameras, a clean PC |

Jov is above all of these, and **is not asked to make calls.** The lead makes the design decisions and an independent evaluator judges the result. Jov is shown work once it has passed. Whatever Jov then says about it, good or bad, is filed and becomes the standard the evaluators are calibrated to. The one thing still asked of Jov is the word to merge.

## The flow

1. **Pegs.** The lead gathers real reference photos or video and signs off the board.
2. **Pilot.** The lead builds one: one block, one prop, one clip, one street of sound. An independent evaluator must pass it, at the full bar in `EVALUATION.md`. It then becomes the **gold example**.
3. **Pilot pack.** The lead writes down what was done (see `WRITING-A-PLAYBOOK.md`). This is the only thing the lead must write.
4. **Playbook.** The writer turns the pilot pack into a playbook using `TEMPLATE.md`. The lead may write it instead.
5. **Cold run.** A worker who has seen nothing else runs one job from the playbook. If the result does not pass evaluation, the **playbook** is fixed, not the job. Repeat until a cold run passes.
6. **Job cards.** The writer cuts the remaining work into cards.
7. **Batch.** Workers run cards in parallel. Evaluators judge each one. The integrator lands them and checks the whole.

No passed pilot, no playbook. No passed cold run, no batch.

## The job card

Every job is handed over in exactly this form.

```
JOB: <type> / <id>              e.g. block-interior / flats-B3
GOAL: one sentence a player would recognise
PLAYBOOK: Docs/playbooks/<type>.md
GOLD EXAMPLE: path to the approved pilot's pictures or video
PEGS: visual-refs/<topic>/
INPUTS: data and files to start from
TOUCH ONLY: the files or data rows this job may change
DELIVER: files, plus what the evaluator needs (see the playbook)
STOP AND ASK IF: listed surprises, or two failed attempts
CLEAN UP: branch pushed, worktree removed, no test folders left on the PC
```

A card never contains design decisions that are not already in the playbook. If writing a card needs a new decision, it goes back to the lead.

## Rules for workers

- Follow the Locked section in order. If a step does not work, report it. Do not improvise around it.
- Write the story line before building anything.
- Make the Your Call choices yourself and be ready to say why.
- Compare your result with the gold example and the pegs before you hand it in. If it is clearly worse, say so instead of handing it in as done.
- You do not grade your own work. You hand it to evaluation.
- Two returned attempts ends the job. The card goes back to the writer with what was tried.
- Report in this form: what was delivered; each hard check with yes or no; the three choices you are proudest of; anything odd.

## The order the town is built in

1. **Map.** `town-map.md`. Nothing else starts until the plan has passed.
2. **Architecture with base interiors.** `architecture.md` and stage 1 of `interior.md`, together, lot by lot from the map.
3. **Finished interiors.** Stage 2 of `interior.md`, with `set-dressing.md`, `smalls.md` and `prop.md`, one thread per place, only on bases that have passed.

## Files in this folder

| File | What it is |
| --- | --- |
| `README.md` | This page |
| `TEMPLATE.md` | The nine-part shape every playbook has |
| `WRITING-A-PLAYBOOK.md` | For leads and writers: the pilot pack, writing, and the cold run |
| `EVALUATION.md` | How work is judged, and how evaluators are kept honest |
| `objects-which-route.md` | Which of three ways to make a 3D object, and budgets |
| `prop.md` | A generated prop from real photo to standing in a room |
| `smalls.md` | A kit of hand-sized objects on one texture (design draft, needs the diner pilot) |
| `set-dressing.md` | Putting things on surfaces so a room reads as used (design draft, needs the diner pilot) |
| `architecture.md` | One building type or one landmark building |
| `interior.md` | Rooms in two stages: the base interior, then the finished one |
| `town-map.md` | How a town map is designed: the method, in twelve steps (lead job) |
| `peg-board.md` | A board of real reference for one topic |
| `body-notes.md` | How one local stands, walks, waits and sits |
| `review-shots.md` | Before-and-after sheet from the fixed cameras |
| `smoke-test.md` | Proving a pull request runs |
| `merge-and-clean.md` | Landing a pull request and clearing the PC |
| `used/<type>.md` | Signature details already used, so neighbours do not repeat |
