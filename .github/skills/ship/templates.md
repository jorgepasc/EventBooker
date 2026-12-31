# Templates for /ship

## plan.md

Path: `.scratch/<feature>/plan.md`. This is the spec the `code-review` Spec axis reads, so write requirements it can check. Use the terms in `GLOSSARY.md`. No file paths or code snippets: they go stale.

```markdown
# <feature>

## Goal
What changes for the user, in two or three sentences.

## Decisions
Settled in the grill. Link ADRs that were written.

## Seams
The public boundaries tests go through. Fewest possible, ideally one.
- <seam>: what it catches, what it misses

## Out of scope
What this does not do.

## Pull requests
In order. Each is merged before the next one starts.

| PR | Tasks | Merge | Why grouped, and why this merge mode |
|---|---|---|---|
| 1 <title> | 01, 02 | auto or human | <one line> |

## Tasks

### 01 <title>
- test: tdd | after | none
- risk: normal | high
- blocked by: -
- acceptance:
  - <observable behaviour, checkable by a command or a test>
```

## progress.md

Path: `.scratch/<feature>/progress.md`. The orchestrator's recovery map: rewrite it as it goes.

```markdown
# <feature> progress
Status: planning | planned | building | reviewing | landing | waiting | done
Worktree: .worktrees/<feature>   Base: <ref>
Models: builder=<...> escalation=<...> reviewer=<...>
Next: <the single next action>

## Pull requests
- [ ] 1 <title>, tasks 01-02, merge <auto|human> (not started | building <branch> | waiting #<n> | merged #<n>)

## Tasks
- [ ] 01 <title> (not started | in-progress | built <sha> | done #<n> | parked: <why>)

## Rulings
- <decision> / <why> / <cost if wrong>

## Deferred
- <finding left unfixed, and why>

## Known red on base
- <command that already failed before this work, if any>
```

## Builder brief

Pass pointers, not content. Use the model you chose for the builder role.

```text
You are building one task in an isolated worktree.

Worktree: <absolute path>      Branch: <branch>
Plan:     <absolute path to plan.md>   Your task: <NN>
Read first: the plan, GLOSSARY.md, docs/adr/ entries touching your area, AGENTS.md.

Test mode: <tdd | after | none>
- tdd: call the `tdd` skill. Red before green, one slice at a time, only at the seams in the plan.
- after: implement, then add tests at the plan's seam.
- none: implement; add no new tests.
The seams are already agreed. Do not ask the user about them.

Do only this task. Do not touch other tasks, and do not fix unrelated failures.
Run these until all pass: <sensors.fast commands>
Then commit in the worktree with a short imperative message that says why. No co-author trailer, no "Generated with" line. Use the repo's git identity as configured.
Report in at most five lines: what you did, the commit SHA, and anything the plan did not cover.
```

## Pull request

Title: what it achieves, in the imperative.

```markdown
## What it does
Two or three sentences, in the terms of `GLOSSARY.md`. With several tasks, one line on each, with its commit.

## How to read it
The files in the order that makes sense, with one line on each.

## Verified
Sensor results, review result, and whether GitHub ran any check.

## Deferred
What was left out and why, or "Nothing".

## Reverting
One line on how reversible it is.
```

## Fix-round brief

```text
The task <NN> sensors are red. Same worktree and plan as before.
Failing output (last 40 lines):
<output>
Fix the cause, not the symptom. Re-run the sensors, commit when green, report in three lines.
```

## Fixer brief (review findings)

```text
Fix these review findings in the worktree, then re-run <sensors.full commands> and commit.
Worktree: <path>   Plan: <path>
Spec findings (must fix):
<list>
Standards findings (must fix):
<list>
Judgement calls (fix only if cheap and clearly right, otherwise say which you skipped):
<list>
Report in at most five lines.
```
