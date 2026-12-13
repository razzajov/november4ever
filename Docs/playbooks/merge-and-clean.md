# Playbook: merge and clean

Status: ready to cold run. Mechanical job: no creative parts.
One job is: one pull request landed and its leftovers removed
Expected effort: 15 minutes

## Why

Stray copies of the game pile up on the PC and pull requests overlap. One clean landing at a time keeps `main` trustworthy and `D:\Projects` readable.

## Locked

1. Confirm the pull request has: a peg board link (if visual), a review sheet (if visual), a passed smoke test, a passed evaluation, and **Jov's approval to merge**. If any is missing, stop and say which.
2. Merge current `main` into the branch. If files conflict, stop and hand back to whoever made the change.
3. Re-run the smoke test after merging `main`. A test from before the merge does not count.
4. Merge the pull request.
5. If another open pull request touches the same files, tell its owner it must be re-shot and re-tested.
6. On the PC, for this piece of work only:
   - Remove its git worktree with `git worktree remove`, after `git status` shows nothing uncommitted in it.
   - Check any test folder it made in `D:\Projects` for files that exist nowhere else. If there are none, remove the folder. If there are some, list them and ask.
   - Leave `D:\Projects\November-Forever` on `main`, up to date.
7. Never delete a folder you cannot tie to this piece of work. Never delete anything with uncommitted or unpushed work in it. List it and ask.

## Report

```
PR: <number> merged at <time>
Smoke test after merge: passed
Removed: <worktrees and folders>
Left in place, needs a decision: <folders, with why>
Other PRs affected: <numbers>
```
