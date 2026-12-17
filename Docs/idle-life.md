# Idle life

Locals used to stand at their spot until their schedule block ended. Now, in a quiet minute, they:

- **Potter.** Take a short turn (a few steps, same floor, no doors) away from their spot, stand there looking about for a few seconds, and walk back. Not when they are sitting, leaning on a wall, on a fixed shift block, waiting for the player, keeping away from the player or in a conversation. About two thirds of the town does this; who is fixed per local.
- **Mutter.** Say something to themselves that fits what the schedule says they are doing (smoking, waiting for the bus, reading, at the till and so on), or the weather. At most one chance per local every 12 game minutes, and only shown when the player is within 7 m and nothing else is on screen.
- **Pass a word.** Two awake locals at one place with no written lines for each other trade a line of small talk and a reply. They turn to face each other. No model call, and bystanders do not react to it.

All of the words and numbers are in `Assets/StreamingAssets/Data/idle.json`. Adding a line is a writing task. Code: `Sim/IdleLife.cs` (what is said, headless), `Game/LocalActor.Idle.cs` (the walking), `Game/GameRoot.Idle.cs` (whether it is heard). Checks: `Tools/SimCli/IdleTests.cs`.

Not yet judged in the 3D game: the walking and the subtitles need a look in Unity.
