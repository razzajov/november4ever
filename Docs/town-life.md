# The town's own life

Locals live with each other whether or not the player is looking, and it costs no model calls.

## How it works

`Assets/NovemberForever/Sim/TownLife.cs`, driven by the game clock, with no graphics needed.

- **Feelings.** Every local has their own feeling, 0 to 100, toward each local in their `people` list. It is not the same both ways. It starts from how they wrote about the person (kin and warm words up, cold words down), or from a `"bond"` number on the `people` entry when one is given.
- **Meetings.** Every 30 game minutes, people who know each other and are at the same place may talk. How it goes (nothing much, a good talk, a row, sitting with someone who is low, making up) is weighted by how each feels about the other, the mood each is in, whether one feels more than the other, and how differently they see the player. A row costs both, and the one on the receiving end more.
- **Meetups.** Each morning a few close adult pairs with a free hour in common arrange to meet somewhere public. Both really go there, so the player can find them. A plan with the player wins over it, and then the friend is left waiting: they think less of the one who did not come, and a little less of the player.
- **Word about the player.** When two people talk, the newest thing one learned about the player is passed on. Someone who thinks very well or very badly of the player says so, once, to people who take their word, and it moves those people by one point.
- **Memory.** What happened is one line in each local's own notes (the last four), and where they now stand with someone is shown once it has shifted. Both are in the prompt the next time the player talks to them.
- **Chance.** A seed is drawn when a game starts and saved. The same seed with the same play repeats; a new game, or anything the player does differently, sends it another way.

## Model use

- Locals talking among themselves never call the model. A bystander who knows the speaker notes the line as it was said.
- Bystanders reacting to the player's own conversations are capped per game day (`overhear_calls_per_day`).
- F3 shows calls and estimated tokens this session, and the last ten things that happened in town.

## Watching it (F8)

F8 in the game is observer mode: the camera comes off the player so you can watch the town live.

- **Free camera.** WASD flies, Space and C go up and down, Shift is faster, the mouse wheel sets the flying speed.
- **Follow someone.** Q and E go through every local by name, out of sight ones included. F follows whoever is in the middle of the screen, or lets go. The mouse swings round them and the wheel moves in and out. Moving with WASD lets go too.
- **The feed.** On the right: meetups, arrangements, rows, rows about the player, making up, sitting with someone low, being stood up, word passed about the player, moods turning, and lines locals say to each other out loud. Following someone shows only what they were part of, with who they are closest to and coolest toward; G switches to the whole town. Small talk is hidden until V.
- **Time.** - and = set 1x, 2x, 4x or 8x.
- T still opens the thoughts view, now on whoever is followed. M opens the map with everyone in sight marked. Esc or F8 goes back to the player.

Nobody walks over to the player or calls out to them while you watch. Locals say things to each other out loud near the camera instead of near the player, and that counts as them having talked, as it would if the player were standing there. Nothing else is changed by watching.

The feed is `Sim/TownWatch.cs` (`Session.Watch`), which runs without graphics. Its wording is `watch_lines` and `mood_words` in `town_life.json`. A kind with no line there is shown as the log has it. Moods that move over a sleep or a long wait are not reported one by one.

## Data

`Assets/StreamingAssets/Data/town_life.json` holds every number and every line of wording. Delete a key to get its default back.

`world.json` places can name `"at": "<anchor id>"` for somewhere the town has no spot for (the care home, the bus, a school in the next town). Locals due there walk to that anchor and go out of sight. A place with neither an anchor nor an `at` never sends anyone anywhere, and is logged.

## Trying it

```
cd Tools/SimCli
dotnet run -- town 7     # a week of the town with nobody playing
dotnet run -- test       # all offline checks
```

Stark events (deaths, accidents, layoffs, the ice storm and what follows them) ride on top of this and are described in `Docs/stark-events.md`.
