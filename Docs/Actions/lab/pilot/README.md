# Sitting pilot: the counter stool (lab only)

Lab work in Blender, not in the game. Nothing here is in the locals' controllers yet. Five bodies (Tyler, Elena, Rick, Deb, Cody), the Lamplight counter: stool seat 0.76 m, counter top 1.00 m.

## What was done

1. **Head level in the retarget.** A new `head_level` clip option in the asset pipeline (`motion_retarget.py`) rotates Head fully and Neck by half so the clip's mean head pitch equals the target. The living movement stays: about ±4–7° of nod around level.
2. **Contacts solved after the clip** (`contacts_reference.py`, plain vector maths meant to port to `BodyHold.Late`):
   - the back rounds from the two lowest spine joints, 2° at a time, only until both elbows can reach the counter edge (cap 25°); the head is turned back by the same amount so it stays level;
   - if a shoulder is still too high for the upper arm to reach, the collarbone drops it by up to 20°;
   - the elbow goes onto the counter plane at upper-arm length, the forearm lies flat on the top, the hand follows the forearm slightly down;
   - variant B puts the other hand on the thigh;
   - one foot goes on the ring and the other toward the floor; the side is chosen per local.
3. **Variant B**: one forearm on the counter, the other hand in the lap, the body turned 20°. This makes neighbours differ.
4. **Tyler strip** at 30 fps:
   - walk up along the counter and turn at the get-on point;
   - slide on and sit with `sitdown_c`. Its on-the-spot turn is cut (frames 53–86, with the clip's turn undone at the root).
   - settle into the counter pose, hold it, then get up with `standup_b` (frames 16–52);
   - the feet stay planted on the floor during both transitions;
   - the contacts blend in and out as a pose mix (solved pose against clip pose), never as a part-weighted solve, because a part-weighted solve wobbles.

## Sheets

| File | What |
|---|---|
| before_counter_3q / _side | the clip as retargeted: head down 11–47°, forearms hovering 0.14–0.23 m above the top |
| after_both_forearms_3q / _side | variant A |
| after_one_forearm_turned_3q / _side | variant B |
| stool068_both_forearms_side | variant A on 0.68 m (the height TownSeats gives the Lamplight stool today) |
| strip_overview_every4 | the whole Tyler strip, every 4th frame |
| strip_sit_down_30fps / strip_get_up_30fps | every frame around the lowering and the rise |

## Numbers (from numbers.txt)

All gaps are in metres. "Elbow gap" is the distance of the elbow joint above the counter top, less the forearm's radius.

| Body | Head pitch before | Head pitch after | Elbow gap before (R) | Elbow gap A (R / L) | Wrist gap A | Ring foot | Floor foot gap |
|---|---|---|---|---|---|---|---|
| Tyler | 31–40° | −5…+4° | 0.16 | 0.006 / 0.017 | 0.000 | 0.000 | 0.026 |
| Elena | 17–28° | −7…+5° | 0.04 | 0.044 / 0.066 | 0.014 | 0.000 | 0.034 |
| Rick | 11–21° | −5…+4° | 0.21 | 0.060 / 0.110 | 0.012 | 0.000 | 0.009 |
| Deb | 22–31° | −6…+4° | 0.18 | 0.067 / 0.102 | 0.017 | 0.000 | 0.133 |
| Cody | 38–47° | −5…+4° | 0.14 | 0.051 / 0.088 | 0.017 | 0.011 | 0.341 |

- **The wrists and forearms land** on every body: the wrist is within 0–17 mm of the top.
- **Elbows rest on Tyler only.** The shorter-armed bodies (Rick, Deb, Cody) keep the elbow 5–11 cm up, with the forearm sloping down onto the top.
- **The floor foot reaches the floor only on the tall bodies.** Deb and Cody are short: at 0.76 m the floor foot hangs 13 and 34 cm up. For them the foot should go on the ring as well, or on the stool's own footrest.
- **The 0.68 m stool**, which is what TownSeats has now, closes most of the gap:
  - Tyler's lean drops from 26° to 16°;
  - elbows 0–3 cm on every body except Deb's left (5 cm);
  - floor foot 0 on Tyler, Elena and Rick.

### The transition strip (Tyler)

| Part | Frames | Time | Median change per frame | Largest change per frame |
|---|---|---|---|---|
| walk (for reference) | 37 | 1.23 s | 4.5° | 22.8° |
| stop and turn | 12 | 0.40 s | 12.5° | 26.5° |
| blend into sitdown_c | 6 | 0.20 s | 8.1° | 27.4° (shared with the get-up blend) |
| sit down (lowering) | 34 | 1.13 s | 4.1° | 25.6° |
| settle and hold | 54 | 1.80 s | 0.2° | 18.2° (in the 0.4 s settle) |
| blend into standup_b | 8 | 0.27 s | — | 27.4° |
| get up | 37 | 1.23 s | 2.9° | 24.7° |
| back to idle | 12 | 0.40 s | 1.8° | 2.6° |

"Change per frame" is the mean, over all bones, of the change in each bone's world rotation. The hips' height never changes by more than 3 mm in one frame, and the largest hips travel in a frame is 3 cm against 5.4 cm in the walk. No transition frame jumps by more than the walk's own largest step, so there is no pop.

Sit-down, from stopping to settled: 0.4 + 0.2 + 1.13 + 0.4 ≈ 2.1 s. Get-up: 0.27 + 1.23 + 0.4 ≈ 1.9 s.

## The geometry finding

The forearms can only rest because the counter top here **overhangs to 0.30 m** in front of the stool centre. In the town, BuildingBuilder puts the counter's front 0.48 m ahead (stools at zc + 0.8), with the box solid to the floor.

At 0.48 m nobody's elbows reach, even with the 25° lean cap. The town needs one of these:

- a counter top that overhangs about 0.18 m over a recessed front panel, so the knees fit under it (recommended);
- or stools about 0.18 m closer to the counter, if the panel has room for the knees.

## Open points for the game port

- Port the solve to C# in `BodyHold.Late` with per-local choices: variant, ring side, yaw, and whether the floor foot goes to the ring for short locals.
- Short locals (Deb, Cody): two feet on the ring.
- Variant B's lap hand looks right on Tyler and Elena. On Rick and Cody it sits 8–10 cm above the thigh, so it needs a hip-relative target.
