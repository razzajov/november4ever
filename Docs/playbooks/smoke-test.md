# Playbook: smoke test

Status: ready to cold run. Mechanical job: no creative parts.
One job is: one pull request proven to run
Expected effort: 10 minutes

## Why

Work has been merged without ever being run in Unity. This test is the minimum that makes "it works" a fact.

## Locked

1. On the PC, in `D:\Projects\November-Forever`, check out the pull request's branch merged with current `main`.
2. Open the project in Unity. Wait for the import to finish. **Zero compile errors.**
3. Run the simulation checks: `cd Tools/SimCli` then `dotnet run -- test`. All pass.
4. Enter play. Start a new game.
5. Walk the route the change touches. If it is a place, walk in, around and out. If it is a system, use it once start to finish.
6. Talk to one local. Open the phone. Open the map.
7. Leave play. Read the console: **no red errors**. Note any new yellow warnings.
8. Take one screenshot in play that shows the change.

## Report

```
PR: <number>
Compiled: yes / no
Sim tests: passed n of n
Walked: <what you did, in one or two sentences>
Console: clean / <errors, pasted>
Screenshot: <file>
Anything odd: <or "nothing">
```

Any "no", failed test or red error is a fail. Report it and stop. Do not fix it yourself unless the card says so.
