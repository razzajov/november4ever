# Counter sitting in the game: the pilot

People sit on the Lamplight's counter stools and the Millrace's bar stools: the written locals, the background townsfolk and the player. All other seats stay shut. Everything here was shot and measured in a built game (`-nf-autoplay -nf-stools`), through the player's own camera unless a sheet says otherwise. Full log, every strip frame included: `stools.txt`.

| Sheet | What |
|---|---|
| counter_before_after_lamplight / _millrace | the same build with the old counters and the new, 07:30, from just inside the door and from the right |
| rows_lamplight / rows_millrace | who sits there at 05:30, 07:30, 12:30 / 16:00, 20:30 |
| townsfolk_on_stools | background townsfolk on the same stools |
| five_builds_lamplight / _millrace | Tyler (the player), Elena, Rick, Deb, Cody placed in a row, with close views |
| strip_*_sit_down_30fps, strip_*_get_up_30fps | the player getting on and off, every frame |
| strip_*_turned_camera | the same from a turned player's camera |

## Measured in the built town

| | Seat | Counter top | Edge ahead of the stool's centre |
|---|---|---|---|
| Lamplight, 11 stools | 0.68 m | 1.05 m | 0.30 m (was 0.42) |
| Millrace, 5 stools at the bar | 0.74 m used: the cushion is dished, 0.72 in the middle and 0.78 at the rim | 1.13 m | 0.29, 0.29, 0.35, 0.40 and 0.59 m |

The stool 0.59 m out is too far to lean on the bar from, so whoever has it keeps both hands in the lap. The reach is felt for at each stool (`TownSeats.Seat.ReachNow`), not taken from the table.

## Five builds, worst over 4 seconds

Gaps in metres. "Lap" is the wrist's distance from the point on top of the thigh it is sent to.

| | Head looks down | Elbow | Wrist | Lap | Foot |
|---|---|---|---|---|---|
| Tyler | 4 to 13 degrees | 0.019 | 0.002 | - | 0.000 |
| Elena | 6 to 13 | 0.012 | 0.002 | 0.000 | 0.015 |
| Rick | 7 to 13 | 0.000 | 0.000 | 0.015 | 0.000 |
| Deb | 7 to 15 | 0.019 | 0.002 | - | 0.048 |
| Cody | 8 to 17 | 0.017 | 0.004 | 0.056 | 0.031 |

## The player getting on and off

On in 1.5 s, off in 1.5 s, at both counters. The biggest change in any one frame: 9.7 degrees (mean over the bones), hips 4.4 cm, camera 3.6 cm. The lower foot stays within 1.4 cm of where it stands.

## Not perfect

- Heads look about 10 degrees lower than in the lab, where they were level to within 5 to 8. Both are measured against the model at rest; the cause of the difference is not found. It reads as looking at the counter.
- Cody's lap hand is 5 to 6 cm above the thigh at the wrist: a child's arm on an adult's stool does not reach. The hand is turned down to the leg.
- Standing people crowd close behind the stools at busy hours. That is where the schedules put them, not part of this work.
- Nobody holds a cup or eats while sitting here yet: the stool pose has no arm clips to go with it.
