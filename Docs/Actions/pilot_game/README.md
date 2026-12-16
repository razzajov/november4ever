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
| Millrace, 5 stools at the bar | 0.74 m used: the cushion is dished, 0.72 in the middle and 0.78 at the rim | 1.13 m | 0.29, 0.29, 0.35, 0.35 (was 0.59, moved in) and 0.40 m |

The reach is felt for at each stool (`TownSeats.Seat.ReachNow`), not taken from the table.

## Five builds, worst over 4 seconds at either counter

Gaps in metres. Head: degrees the face looks below the horizontal (minus is above it), measured in the world.

| | Head, mean | Head, range | Elbow | Wrist | Foot | Sits with |
|---|---|---|---|---|---|---|
| Tyler | -0.2 | -5.8 to 3.9 | 0.019 | 0.002 | 0.000 | both forearms down |
| Elena | -1.0, -1.2 | -5.8 to 2.2 | 0.013 | 0.002 | 0.015 | one forearm, a hand on her thigh (gap 0.000) |
| Rick | -0.3, -1.5 | -6.0 to 3.0 | 0.065 | 0.017 | 0.000 | both, turned 10 degrees |
| Deb | -0.9, -2.2 | -6.0 to 3.3 | 0.021 | 0.002 | 0.048 | both |
| Cody | -2.1, 0.9 | -5.9 to 4.4 | 0.048 | 0.023 | 0.026 | both, turned 10 degrees |

Two means: the Lamplight, then the Millrace.

**Why the heads read 10 degrees low before:** the ruler was wrong, not the heads. The check took the model's pose as imported for "level", and an `_anim.fbx` comes in posed as the first frame of the idle, where the chin is 11 to 14 degrees up. Level now comes from the skin's bind pose (CharacterBuilder.RestRotation). The seated pose itself was not changed.

**A free hand that cannot reach the leg:** when the wrist would stay more than 4.5 cm off the thigh or knee, that forearm goes on the counter too and the body turns 10 degrees, away from a neighbour who sits like that. Decided once as they settle. Cody (8 to 10 cm short), Rick (5 to 6), Ed and Gene do this.

## The player getting on and off

On in 1.5 s, off in 1.5 s, at both counters. The biggest change in any one frame: 9.7 degrees (mean over the bones), hips 4.4 cm, camera 4.6 cm. The lower foot stays within 1.4 cm of where it stands.

## Not perfect

- Rick, Cody, Ed and Gene have short arms for these stools: the far elbow stays 4 to 7 cm up and the forearm slopes down to the counter.
- A free hand up to 4.5 cm off the thigh is left there with the palm turned down (Devon, 3.8 cm).
- The standing idle holds every chin 11 to 14 degrees up (found while measuring the above). Not part of this work and not changed.
- Standing people crowd close behind the stools at busy hours. That is where the schedules put them, not part of this work.
- Nobody holds a cup or eats while sitting here yet: the stool pose has no arm clips to go with it.

## Run it yourself

Build of this commit, in PowerShell. Each run takes 2 to 7 minutes, quits by itself and needs no model key. The hours are built in. Pictures and the log go to `autoplay` beside the game (`fillershots` for the last one); move that folder away between runs, since each run writes into it.

```
cd D:\Projects\NF-actions\Builds\Stools
.\NovemberForever.exe -nf-autoplay -nf-stools -screen-width 1600 -screen-height 900 -screen-fullscreen 0 -logFile stools.log
.\NovemberForever.exe -nf-autoplay -nf-actions -screen-width 1600 -screen-height 900 -screen-fullscreen 0 -logFile actions.log
.\NovemberForever.exe -nf-fillershots -screen-width 1600 -screen-height 900 -screen-fullscreen 0 -logFile fill.log
```

- `-nf-stools` (`stools.txt`): both counters at 05:30, 07:30, 12:30, 16:00, 20:30; five builds at 14:30 and 16:00; the player on and off a stool, every frame.
- `-nf-actions` (`actions.txt`): everyone at 05:30, 07:30, 09:30, 12:30, 16:00, 19:30, 21:30, 02:00; seated people getting up at 13:45; the player on each kind of seat.
- `-nf-fillershots` (`log.txt`): the background townsfolk at 14 views through one day.
