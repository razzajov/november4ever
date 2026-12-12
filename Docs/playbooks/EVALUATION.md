# Evaluation

How finished jobs are judged. The aim is that anything an evaluator passes, Jov would also pass. Everything here follows from that.

## Principles

1. **The maker never gives the final grade.** Workers self-check, then a separate evaluator decides.
2. **The evaluator is at least one level above the maker,** and starts in a fresh thread.
3. **The evaluator judges the result, not the explanation.** It gets the output, the pegs, the gold example, the rubric and the worker's story lines. It does not get the worker's account of how hard it was or why it should pass.
4. **Judged where the player sees it.** In the game, from the player's camera, in the fog and light of the hour it will be seen, and in motion when it moves. Never from a beauty angle.
5. **The evaluator gathers its own evidence.** It takes the shots or video itself from the fixed cameras. A worker's own screenshots can flatter.
6. **Compare, do not just score.** Side by side against the peg and against the gold example. "Which of these two is closer to the photo?" is answered more reliably than "is this a 4?".
7. **Calibrated to Jov.** An evaluator is only trusted on a job type after it agrees with Jov's past verdicts on that kind of work.

## The three gates

A job must pass all three, in this order. Stop at the first failure.

### Gate 1. Hard checks (automatic where possible)

Pass or fail. From the playbook's part 8. Examples of checks that should be scripts, not opinions:

| Check | How |
| --- | --- |
| Compiles, no console errors in play | Unity batch run |
| Simulation unaffected | `Tools/SimCli` tests |
| Triangle and texture budgets | Importer report |
| Bare ground | Largest empty circle on the top-down map, in metres |
| Dead-straight lines | Longest unbroken straight edge in the street shot's roofline and kerb |
| Foot slide in a clip | Stance-foot drift per cycle, as already measured for the walk |
| Loop pop | Pose difference between last and first frame |
| Repetition | Same prop or detail within sight of itself, from the used list |
| Life on the street | Moving things and sound sources counted from a fixed camera at set hours |

### Gate 2. Rubric (the evaluator)

Each dimension is scored 1 to 5. The playbook gives a 1, 3 and 5 for its job type; the general meaning is below.

| Dimension | The question | 1 | 3 | 5 |
| --- | --- | --- | --- | --- |
| **True to the pegs** | Put beside the reference photo, does it belong to the same world? | Could be any game | Right kind of thing, generic version | You could name which photo it came from |
| **Lived in** | Is there wear, mess and history? | Clean, new, placed | Some dirt and clutter, evenly applied | Wear is where use would put it |
| **Irregular** | Is anything too straight, too even, too square, too repeated? | Grid and ruler everywhere | Varied but in an obvious pattern | Nothing draws the eye as machine-made |
| **Specific** | Does it say something true about a particular person or past? | Nobody lives here | A type of person | One person, and you can say what about them |
| **Reads in play** | From the player's camera, at walking pace, in fog, does it hold up? | Falls apart or disappears | Fine but unremarkable | You would slow down to look |
| **Of the era** | Does it fit the 2008 look: low-poly, flat light, desaturated? | Wrong style or over-detailed | Fits, with a few things out of place | Indistinguishable from the rest of the game at its best |
| **Serves the game** | Does it make the people matter more? | Decoration | Sets a mood | Gives the player a reason to notice or seek out someone |

For motion and sound, the same dimensions apply with these readings: *lived in* becomes weight and habit; *irregular* becomes no visible loop and no two bodies in step; *reads in play* is judged on video.

**To pass:** no dimension below 3, and an average of 4 or more. *Specific* and *lived in* must each be 4 or more on any job that has a story line.

### Gate 3. The whole (the integrator)

Single jobs can each pass while the street is monotonous. After every few jobs land in one area, the integrator records a two-minute walk through it and scores the same rubric for the area as a whole, with extra weight on *irregular*. A failing area sends back the jobs that repeat each other, even though each passed alone.

## What the evaluator writes

```
JOB: <type> / <id>
EVIDENCE: the shots or video taken, with camera and game hour
GATE 1: each hard check, pass or fail
GATE 2: each dimension, score, and one sentence of why
COMPARED WITH GOLD: better / equal / worse, and where
DEFECTS: each one located ("third yard from the corner") with what to change
BEST THING: the choice most worth keeping or copying
VERDICT: pass | return | escalate
```

- **Return** goes back to the worker with the defects. Two returns ends the job.
- **Escalate** when the evaluator is unsure, when the job passes the numbers but feels wrong, or when it fails the numbers but feels right. These go to the lead and are the most valuable cases for improving the rubric.
- A defect without a location and a fix is not accepted as a defect.

## Pilots are held to a higher bar

A pilot becomes the gold example that every later job is measured against, and Jov does not approve it first. So a pilot is judged by **two evaluators working separately**, both at the top level, and must pass both. They are also asked one extra question: "Jov has rejected rebuilt work several times for being flat, boxy, too straight and too neat. Would this be rejected for the same reasons?" A pilot that fails twice goes back to the lead for a different approach, not a third polish.

## Keeping evaluators honest

### The Jov set

Every time Jov approves or rejects something, the picture or video, the verdict and Jov's words are filed under `visual-refs/_verdicts/<topic>/`. This is the ground truth. It already has a lot of rejected work to learn from.

### Calibration

Before an evaluator judges a job type, it scores ten items from the Jov set for that kind of work without seeing the verdicts.

- Agrees on nine or ten: trusted.
- Agrees on fewer: the rubric's descriptions for that job type are rewritten using the misses, and calibration is run again.

### Spot checks

- Jov is not asked to review. Jov sees finished, passed work in the game and in the result posts, and reacts if and when Jov chooses.
- Every reaction from Jov is treated as a spot check, whether or not it was asked for.
- The lead settles escalations. If the lead cannot, the more cautious option is taken and the case is noted for Jov to overrule later.
- **If Jov rejects something that passed,** evaluation of that job type stops. The case joins the Jov set, the rubric is fixed, calibration is rerun, and everything of that type passed since Jov last looked is judged again.

### Drift

- The pass rate per job type is watched. Nearly everything passing first time means the bar or the evaluator has gone soft. Nearly nothing passing means the playbook is not teaching the job.
- Evaluators do not see each other's scores on the same job.
- The gold example may be replaced. When a worker's job is plainly better than the pilot, the lead promotes it, and the bar rises.
