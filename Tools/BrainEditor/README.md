# Brain Editor

A local page for editing the locals' brains: who they are, their secrets and schedules, the prompt wording, the town and the model settings. No Unity needed.

## Run it

Double-click `run.cmd` (or `dotnet run -c Release` in this folder). It opens http://localhost:8717/ in the browser. Close the window to stop it. `--port 9000` picks another port, `--no-open` skips the browser.

## What it edits

The game's own files under `Assets/StreamingAssets/Data`, and nothing else. There is no second copy.

| In the editor | File | Picked up by the game |
|---|---|---|
| Locals | `locals/<id>.json` | at the start of every conversation |
| Conversation prompt, Memory prompt, Small wording | `prompts/conversation.txt`, `summary.txt`, `wording.json` | at the start of every conversation |
| Town, clock and places | `world.json` | when the game starts |
| The player's life | `player.json` | when the game starts |
| Language model | `llm.json` | when the game starts |

The API key stays in `.env.local`. The editor only says whether it was found. It refuses to save a key into `llm.json`.

## Try it

The panel on the right runs the game's real conversation code (the same source files, compiled into this tool) on what is on screen, saved or not.

- **Prompt preview**: the exact system prompt for a local at a chosen trust, warmth, day and time, and which secrets are shared, guarded or left out. No model call.
- **Test conversation**: the local speaks first, then you type or click a suggested reply. Shows the line, the tags, what the game's checks changed, the raw model reply and timing. "End and show what they remember" runs the memory step. These are real, paid model calls. Nothing touches the saved game.

## Saving

Save checks everything first and writes nothing if anything is wrong: required fields, trust and warmth 0 to 100, schedule times and places, placeholders the prompt needs, and finally the game's own loader. If a file changed on disk since it was opened, the editor folds those changes in and keeps yours on top, field by field, so a save never drops something another tool added. It only asks when the same field changed in both places. Fields the form has no box for are kept and shown under "Other fields". The first save of `world.json` or `llm.json` re-indents the file; the content is the same.

"New local" creates `locals/<id>.json` from a blank template. The local stays out of the game until "In the game" is ticked, which adds them to the list in `world.json`. A new local also needs a character and portrait before they can appear in the 3D town.

## How it is built

`Server.cs` is a small local web server (this PC only) that links `Assets/NovemberForever/Sim/*.cs`, the same way `Tools/SimCli` does. `index.html` is the whole page. Previews and tests run against a throwaway copy of the data folder in the temp directory with the unsaved edits laid over it.
