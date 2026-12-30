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

## Tasks

### 01 <title>
- test: tdd | after | none
- risk: normal | high
- blocked by: -
- parallel-ok: no
- acceptance:
  - <observable behaviour, checkable by a command or a test>
```

## progress.md

Path: `.scratch/<feature>/progress.md`. The orchestrator's recovery map: rewrite it as it goes.

```markdown
# <feature> progress
Status: planning | planned | building | reviewing | landing | done
Checkout: <absolute path>   Branch: <current branch>   Starting commit: <sha>   Base: <ref>
Models: builder=<...> escalation=<...> reviewer=<...>
Next: <the single next action>

## Pre-existing changes
- <staged, unstaged and untracked paths, status and separate index/working-tree content fingerprints; preserve throughout>

## Tasks
- [ ] 01 <title> (not started | in-progress | done <sha> | parked: <why>)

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
You are building one task in the current shared checkout. No other agent may edit or commit there at the same time.

Checkout: <absolute path>      Branch: <current branch>
Plan:     <absolute path to plan.md>   Your task: <NN>
Pre-existing changes: <recorded baseline from progress.md>
Read first: the plan, GLOSSARY.md, docs/adr/ entries touching your area, AGENTS.md.

Test mode: <tdd | after | none>
- tdd: call the `tdd` skill. Red before green, one slice at a time, only at the seams in the plan.
- after: implement, then add tests at the plan's seam.
- none: implement; add no new tests.
The seams are already agreed. Do not ask the user about them.

Do only this task. Do not touch other tasks, and do not fix unrelated failures. Preserve all pre-existing staged, unstaged, and untracked changes; do not stash, reset, clean, overwrite, stage, or commit them. If a task needs a pre-existing changed file, stop and report the conflict.
Run these until all pass: <sensors.fast commands>
Then commit only task files explicitly by path, without disturbing unrelated staged changes, with a short imperative message that says why. Verify the commit and pre-existing changes. No co-author trailer, no "Generated with" line. Use the repo's git identity as configured.
Report in at most five lines: what you did, the commit SHA, and anything the plan did not cover.
```

## Fix-round brief

```text
The task <NN> sensors are red. Same checkout, branch, pre-existing changes, and plan as before. Preserve those changes and do not edit or commit concurrently with anyone else.
Failing output (last 40 lines):
<output>
Fix the cause, not the symptom. Re-run the sensors, commit when green, report in three lines.
```

## Fixer brief (review findings)

```text
Fix these review findings in the checkout, then re-run <sensors.full commands> and commit only the fix files. Preserve the recorded pre-existing changes; do not edit or commit concurrently with anyone else.
Checkout: <path>   Branch: <current branch>   Plan: <path>
Spec findings (must fix):
<list>
Standards findings (must fix):
<list>
Judgement calls (fix only if cheap and clearly right, otherwise say which you skipped):
<list>
Report in at most five lines.
```
