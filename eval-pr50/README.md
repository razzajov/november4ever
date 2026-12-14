# Evidence for PR 50 (claude/project-thread-gpncol at 0647860)

Evidence branch only, not for merging. Gathered on Overkill on 2026-12-14 (local time, W. Europe).

## Build
- Commit built: `0647860eeb219ec06860772a7c43d7929fb3e0ab`, from a fresh git worktree with a fresh Library import (nothing copied).
- Unity 6000.5.9f1, `NovemberForever.EditorTools.BuildTools.BuildWindows`.
- Result: `Build result: Succeeded, errors 0`; 0 `error CS` lines, 36 `warning CS` lines (`build-summary.txt`).

## SimCli
`dotnet run -- test` in `Tools/SimCli` (the untracked `SimCli.csproj` was copied from the game folder): **994 checks passed, 0 failed** (`simcli-summary.txt`).

## Run 1: `-nf-autoplay -nf-actions`, windowed 1600x900
- `autoplay/`: all 92 pictures (`a001`..`a092`, PNG converted to JPG, 1280 px wide, quality 85), `actions.txt`, and the autoplay `log.txt`.
- `logs/autoplay-Player.log`: no exceptions or errors.
- `video/autoplay-actions.mp4`: the whole run (98 s), from the window's client area.

## Run 2: `-nf-newgame`, no autoplay, windowed 1600x900
`video/newgame-idle-walk-run-sit.mp4` (7:29). Times are from the video's start:

| Time | What |
|---|---|
| 0:00-0:20 | Loading screen |
| 0:20-1:48 | Standing idle, no input (about 88 s). Mill Street, 05:02, normal player camera. A key attempt at 1:02 did not reach the game (window not focused), so this stretch is true idle. |
| 1:48-1:54 | W held: walk |
| 1:54-2:00 | Shift+W held: run |
| 2:00-2:06 | Released: standing |
| ~2:00-3:53 | **Another thread's game window (a smoke test from the NF-actions worktree) opened over the top-left of the capture.** The player in this game is idle under it. |
| 3:58-4:08 | Map opened (M) and closed, to find a seat |
| 4:10-4:40 | Walk into the Lamplight Diner and out again. E there is "Clock in" (work menu), so sitting was not tried there. The other thread's window shows again briefly at about 4:29. |
| 4:40-7:05 | Walking east on Mill Street to the bus shelter by the hardware store |
| 7:06 | E: sit on the bus-shelter bench ("E Get up / WASD Get up" shown). The shelter's side panel hides most of the seated body from the camera. |
| 7:15 | W: get up and walk off |
| 7:29 | Game closed |

- `logs/newgame-Player.log`: no exceptions or errors. The game was closed by killing the process, so the log has no shutdown lines.

## How it was recorded
- Video: ffmpeg `ddagrab` (desktop duplication) cropped to the game's client area, 30 fps, then re-encoded to h264 1280x720, 30 fps, CRF 28. `gdigrab` could not see the D3D12 window's content.
- Keys: Win32 `SendInput` scancodes to the focused game window (the Input System reads them).
- Both runs used the worktree's own `StreamingAssets/Data` at 0647860.
