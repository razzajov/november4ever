# Stark events

The harsh, sudden things that happen in a town like Harlan Mills: a death, an accident on the yard, a layoff, a fire, an arrest, an overdose, a crash on the ramp, a red tag on the meter, an ice storm, a death nobody can explain. They are rare, they are not on fixed days, and each one changes who is where and what people feel about each other.

The game decides all of it. The model is never asked whether something happens, to whom, or what follows. It only meets an event as facts in a local's prompt, under the heading in `news_heading`, when the player talks to someone who knows.

Code: `Assets/NovemberForever/Sim/Stark.cs` and `ResidentSim.Away.cs`. Data: `Assets/StreamingAssets/Data/stark.json`. Checks: `Tools/SimCli/StarkTests.cs`.

## How a day is decided

Each day is rolled once from the town seed (`daily_chance`, percent). A day that comes up picks a kind by weight and a time inside the kind's window, then looks for someone it could happen to at that moment (`who`: job, age, where they are standing, whether they are on shift). If nobody fits, nothing happens and it does not try again. The same seed gives the same events on the same days. A different seed gives different ones.

What keeps them rare and keeps the written game intact:

- Nothing before `first_day`. At least `quiet_days` between two events, and around Hal's written death. At least `grave_quiet_days` after a death before chance can kill again.
- Children are never the one it happens to.
- `never` (Hal): chance does not touch them at all. Hal still dies on day 9 as his own story says, and that death now runs through here, so the town brings food and holds the funeral.
- `keep` (Rick, Deb, Cody): can be hurt or shaken, never killed.
- Until `cast_safe_until_day`, nobody the played life depends on can die or be taken out of town. Hospital and lockup count as taken out of town.
- A local whose own story still has dated beats ahead cannot die by chance.
- There is no chance death of the player. The player can be caught in town-wide events and can be standing there when something happens.

Over forty seeds this comes to roughly one event a fortnight for the whole town.

## What an event does

An outcome can put someone in the churchyard, in County General, in the county lockup, out of work at home in the middle of the day, or on someone else's floor after a fire. `ResidentSim.WhereIs` answers with that first, so schedules, meetings, gossip, plans, texts and asking to stay all respect it. A text to someone dead or without their phone stays on the thread and the model is not called.

The people closest know at once, and so does anyone standing there. Everyone else learns when they meet someone who knows (the ordinary half-hour meetings in `TownLife`), and after `all_know_after_days` the whole town knows. The player learns by being there, by a text from someone close, or by standing next to someone who knows.

Aftermath beats (`after`) run on their own clock: `bring` (someone turns up with food, and feelings move), `blame` (the town settles on someone, fairly or not), `gather` (a funeral or a wake with a place and time, where who came is remembered).

## What is left to see

The event itself is never staged. What it leaves behind is. An outcome lists `marks`, each with a `prop`, where it is (`home`, `place`, `gather` or `town`), how long it lasts (`days`, or `until` back, flags or gather) and an optional `seen` line the player gets the first time they stand there.

| Prop | Where it turns up |
| --- | --- |
| `boarded_door` | The burned-out door, with soot above it, until the household moves back. |
| `flowers` | On the step of someone who died for a week, and on the ramp barrier after a fatal crash. |
| `wreath` | On the door where the funeral is, on the day. |
| `tape` | Across the siding after a yard accident, and at the mill gate after the unexplained death. |
| `glass` | Swept glass and a scrape on the ramp after a crash. |
| `red_tag` | A meter box with a red tag beside the door after a shutoff. |
| `power_out` | The whole town: no street lamps, lit windows or room lights until the power is back. |

`StarkEvents.Marks()` works this out from the events each time, so nothing extra is saved. `GameRoot.Aftermath.cs` draws each prop from grey boxes at the place's door or anchor, and `DayNight.PowerOn` turns the lights off. A real model can replace a grey-box prop under the same name later.

## Goals

Some events ask something of the player, with a deadline. The game checks them. They are met by being somewhere or by a conversation the game validates, never by the model saying so.

- **Attend.** When the player knew the person, being at the funeral is asked. Going and staying away are both remembered by the family.
- **Check on.** In the ice storm, one old person who thinks well of the player is alone with the power out. Get to their door before morning or they are found cold and end up in County General.
- **Tell.** The unexplained death. The seed picks who did it, who the town blames instead, and two witnesses who each hold a piece and only give it up above a trust threshold. The deputy charges someone at the deadline. Bring both pieces to the deputy in time and it is the right person. Otherwise the scapegoat is taken to the county lockup and stays there.

Open goals are in `g.Stark.OpenGoals()`. Today they reach the player through the journal only. There is no goals screen yet.

## Adding or changing an event

It is a writing task. Add a kind to `stark.json` with a weight, a time window, who it can happen to, and one or more outcomes with their lines (`watch`, `self`, `near`, `far`, `witness`, `heard`, `text`) and `after` beats. `StarkDef.Problem` checks every id, place and line when the tests run. Set a weight to 0 to keep a kind in the file but out of chance. Set `enabled` to false to turn the whole thing off.

## Trying it

From `Tools/SimCli`:

- `dotnet run -- stark 90 7` plays 90 days of seed 7 with no model and prints what happened.
- `dotnet run -- stark unexplained_death 7` forces one kind on day 16 and prints the chain. Optional: `[who] [outcome]`.
- `dotnet run -- starktest` runs only the stark checks. `dotnet run -- test` runs everything.

The older checks run with stark events off (`StarkEvents.OffByDefault`), so a written fortnight is tested exactly as written. The stark checks turn them on per session.

## Not done yet

- Nothing here has been run inside Unity. `LocalActor` hiding a local who is away, the aftermath props and the power cut are written against the existing town code but have never been seen on screen. Expect to nudge sizes and offsets.
- The props are grey boxes, not models.
- The 3D world has no churchyard, hospital or lockup to walk into. Those places are off-map. The funeral is at the church.
- No goals screen and no deputy conversation UI beyond the ordinary choice the game offers when the player holds something to tell.
