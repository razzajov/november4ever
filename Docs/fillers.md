# The rest of the town

Harlan Mills has about eighteen hundred people and forty-two of them are written. The others are **fillers**: the yard men, the freight shifts, whoever is at the next stool. They make the streets, the Lamplight and the Millrace look lived in at the right hours, and they are deliberately nothing more than that.

## What a filler is

- A name, an age, a job, a look, a home and a routine. One line about them (`card`) that nothing in the game uses yet.
- An address. `home` is a lot id from the town's lots file (`lot_241`, or `lot_241/2` for the second door of a double) or a flats door. Forty-nine have a house of their own and sixteen live four to a flats door. They leave by that door, walk back to it, go in and are gone. Nobody else can open it. Houses are matched loosely to what the town plan says of each household: nobody is put in a house the plan gives to named people, and the retired go where the plan has someone retired or widowed.
- Each day is decided fresh from the seed, the date and the weekday: some nights the Millrace, more nights straight home. Everyone gets home every day.
- **No history, no memory, no feelings about anyone.** Nothing about them is saved.
- **The player cannot talk to them.** There is no talk prompt and no text box. Pressing talk at one gets a single line back ("Six to two, then I'm nobody's problem.") and that is the end of it.
- They say hello to people they pass, by name if they know them. They order by name of the dish. Now and then they remark on the weather or the late freight. Every line is fixed text from `fillers.json`.
- **They never call the model**, and the locals' own life (meetings, gossip, overhearing) does not see them.
- The only personality is in the lines: each has a `manner` (gruff, sunny, dry, shy, weary, proper, loud) that picks their hello and their way of ordering, and many have one or two lines of their `own`.

The 42 locals stay the only people a player can have anything with. If a filler should become one, their name and card are the start of a local's file: a writing job.

## What they do

Worked out by `Sim/Fillers.cs` from the seed, the day and the weekday, so the same day always goes the same way, a Tuesday differs from a Saturday, and a sleep or a long wait costs nothing. A filler's day runs 04:00 to 04:00.

| Do | What happens |
| --- | --- |
| `eat` | Walk in, order at the counter, wait, eat what was ordered, pay, leave |
| `drink` | Order, drink, order again for each round, sometimes a smoke outside in between |
| `shop` | Along the shelves, pay, leave carrying |
| `laundry` | Load a machine, wait, fold |
| `read` | A table in the library |
| `work` | At a spot until a time. `out_of_sight` means through a gate: seen going in and coming out |
| `round` | A list of spots in turn, a few minutes at each: the mail, the street sweeper |
| `stand`, `sit` | Somewhere out of doors for a while |
| `stroll` | Up Mill Street and back past a few doors, pausing at some |
| `bus` | Wait in the shelter, then gone until evening |

A routine entry is skipped when the place is shut, when it is full, or when they are running too late. So:

- **Opening hours** are `daylight.json` `rooms.hours`, the same hours the lights and the player's doors keep. Nobody is ever inside a shut place.
- **Room.** Each venue has a `room`. Locals due there are counted first and fillers only get what is left, so a busy lunch of locals has no fillers in it at all.
- **The tides** are the town plan's: the yard and Tri-County Freight change shift at 06:00, 14:00 and 22:00, and the Lamplight and the Millrace fill either side of that.

## In the world

`Game/GameRoot.Fillers.cs` gives a body only to fillers within `show_within` metres of the camera, at most `max_bodies` at once, and takes it away past `hide_beyond`. Nobody appears in plain view close up: they come out of a door, or turn up while the camera is elsewhere. `Game/FillerActor.cs` walks them on the NavMesh, opens doors ahead of them (no keys), and sits them at spots listed as seats.

**Looks are stand-ins.** `look.base` is one of the existing character prefabs, tinted and resized. Close up they are recognisably the locals' models in other colours. Bodies of their own are a character-pipeline job, which needs its pilot and playbook first.

## Data

`Assets/StreamingAssets/Data/fillers.json`. Adding a person is a row under `people`; adding a kind of day is a role. The file is checked on load: a wrong role, venue or manner switches the fillers off and says why in the debug view. No file at all is a town without fillers.

A filler may not share a first name with a local or with anyone the locals' files speak of. The tests check both.

## Trying it

```
cd Tools/SimCli
dotnet run -- fillers          # head counts by the hour for one day
dotnet run -- fillers stosh    # one person's whole day, with what they say
dotnet run -- test             # all offline checks
```

`NovemberForever.exe -nf-fillershots` plays a day by itself and writes screenshots and a log to a `fillershots` folder next to the game.

## Not done

- Bodies of their own (above).
- Carrying a bag, and sitting on stools and in booths. Like the locals, fillers stand at the counter. The sim marks `carry` and `sit`, waiting on the action clips and seat anchors.
- Their orders do not reach the fryer shift. `Fillers.Day` has every order with its time, ready for it.
- Fillers use any door on their route. Once staff back doors have key areas, `FillerActor` should path with no keys.
