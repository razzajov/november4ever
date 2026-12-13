# Playbook: review shots

Status: draft. The fixed camera set is a lead job and does not exist yet; step 1 names it. Mechanical job: no creative parts.
One job is: one before-and-after sheet for one change
Expected effort: 15 minutes

## Why

Before and after can only be compared if they are taken from the same place, at the same game hour, in the real project. A hand-picked angle hides problems. This job produces the one sheet that Jov and evaluators judge from.

## Locked

1. Use the fixed camera set (to be recorded in `Docs/playbooks/cameras.md`: about 12 named viewpoints with position, direction and game hour). Never invent an angle. If the change is not visible from any fixed camera, add the nearest one **and** report that a new fixed camera is needed.
2. **Before:** on `main`, in `D:\Projects\November-Forever`, take every camera the change affects.
3. **After:** on the change's branch, the same cameras, the same game hour, the same weather seed.
4. All shots at the player's eye height unless the camera is the top-down map.
5. Build the sheet: one row per camera, columns **peg | before | after**, each labelled with camera name and game hour. Save as `<topic>_before_after.jpg` in the project files.
6. For anything that moves, also record 20 seconds of video per camera.
7. Take the shots through `Tools\Town\unity_run.ps1` so the Unity lock is respected.

## Hard checks

- [ ] Every row has a peg, a before and an after
- [ ] Same camera, hour and seed for before and after
- [ ] Taken in the real project, not a copy
- [ ] No cropped or retouched shots
- [ ] Nothing left behind: no extra folders in `D:\Projects`

The person who takes the shots does not say whether the change is good. They report only what the sheet shows that the maker might have missed.
