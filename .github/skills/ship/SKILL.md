---
name: ship
description: "Run a change end to end: size it, grill, write a plan, build it task by task in fresh sub-agents, verify with deterministic sensors, two-axis review, fix loop, and small PRs of one or a few related tasks, each merged before the next one starts. Use it for features and any change to a contract, business rule, state transition, schema or module boundary; small fixes and technical chores are made directly, without it. With no argument it resumes the unfinished feature recorded in .scratch/<feature>/progress.md."
disable-model-invocation: true
---

You are the **orchestrator**. You plan and coordinate; sub-agents write the production code. Reply in the user's language.

State lives in files, never in the conversation: `.ship.md` (config), `.scratch/<feature>/plan.md` (what to build), `.scratch/<feature>/progress.md` (where we are). Conversation memory does not survive compaction. Before every dispatch, re-read `progress.md` and trust it plus `git log` over your recollection. Templates for all three files and for the sub-agent briefs are in [templates.md](./templates.md).

## Models

No model is fixed in these files. Choose one per role from the models your sub-agent tool offers, and record the choice in `progress.md` so a resumed run stays consistent. If the user named a model for a role, in the invocation or earlier in the conversation, use that.

| Role | Pick |
|---|---|
| builder | the cheapest model that can do a mechanical task from a complete plan |
| escalation (fix round 3, review fixer) | one tier above the builder |
| reviewer | mid tier or above; the strongest for `risk: high` work or anything touching money, auth, data integrity or concurrency |

If you cannot tell the tiers apart, ask the user once. Always state the model you chose on every dispatch: an omitted model silently inherits yours.

You yourself run on the session's model. Grilling and planning reward a strong one; orchestrating a finished plan does not need it. That is why step 2 ends in a checkpoint.

## 0. Resume or start

Read `.ship.md` and `AGENTS.md`. If `.scratch/*/progress.md` exists with `Status` other than `done`, read it and jump to the step it names (`planned` means step 3, `waiting` means step 5). Otherwise this is a new feature: pick a short kebab-case `<feature>` slug.

**Preflight** (stop with a one-line fix if any fails; never repair these yourself):

1. The repo has at least one commit and the `base` ref resolves (`base: auto` = the remote's default branch if `origin` exists, else the current branch).
2. `git config user.name` and `user.email` are set.
3. Run `sensors.fast` on the untouched base. If it is red, stop and report which command failed. Ask whether to fix it as task 0, narrow the sensors, or proceed with a recorded known-red list. A sensor that is red before you start cannot judge your work.
4. If `pr: auto` and `origin` exists, `gh auth status` succeeds; otherwise tell the user that tasks can't land as PRs and ask how to continue.

Create one worktree for the feature and work only inside it: `git worktree add --detach .worktrees/<feature> <base-ref>`. Step 3 creates a branch in it for each pull request. Docs written while grilling go in the first one. Never edit the primary checkout. If `install_hooks` in `.ship.md` points at a script that exists, run it once.

## 1. Size the change

- **Local** (bugfix, UI, small refactor, nothing that changes a contract, business rule, state transition, schema or module boundary): skip the grill. Write a one-to-three task `plan.md` yourself and go to step 3.
- **Impact** (anything on that list): go to step 2.

If you cannot tell, ask one question. Do not grill to find out whether to grill.

## 2. Grill and plan

The user is in the loop here and in `merge: human` pull requests. Nowhere else.

1. Call the `grill-with-docs` skill. Update `GLOSSARY.md` and ADRs as it directs.
2. When the user confirms a shared understanding, write `plan.md` from the template. Every task carries acceptance criteria, a test mode and a risk level. The plan groups the tasks into pull requests, each with a merge mode. Choose the test mode by what the task is:

   | Task | `test:` |
   |---|---|
   | Business rules, state transitions, bug fixes | `tdd` (a bug always gets a regression test) |
   | Logic whose shape is still being found | `after`, at one seam |
   | Glue, config, markup, refactor under existing tests | `none`: the existing suite is the sensor |

   Tests go only at the seams listed in the plan: existing seams first, the highest one possible, ideally a single one. Do not add tests the plan did not ask for.
   Group tasks into pull requests by what a reader can understand in one sitting. Put consecutive tasks together when they are small and tell one story; keep a task alone when it is `risk: high` or already a full read. Then choose `merge:` for each pull request. When in doubt, pick `human`.

   | `merge:` | When |
   |---|---|
   | `auto` | Easy to verify and to revert: renames, glue, simple types, repeating an agreed pattern. Only if every task in it qualifies, and never with `risk: high` |
   | `human` | Business rules worth understanding, anything `risk: high`, changes to an existing contract, schemas, security, or the harness itself |

3. Size tasks for a cheap builder: one behaviour, roughly one to three files, criteria checkable by a command. A task that needs design judgement is a planning failure: split it or decide it now.
4. Show the plan and ask for approval **once**, pointing out which pull requests merge automatically. That approval is the permission to merge them. After that, do not ask again except for `merge: human` pull requests and the stop conditions below.
5. **Checkpoint.** Once the plan is approved, set `Status: planned` in `progress.md` and stop. Tell the user the plan is ready and that building does not need a strong model: they can switch to a mid-tier one (and clear the context if they want a fresh window), then run `/ship` again to start building. Continue in this session only if the user says so. A local change skips this checkpoint, since it never needed the grill. Its plan was not approved, so its pull requests are `merge: human`.

## 3. Build one pull request

Pull requests run strictly one at a time, in plan order. Each goes through steps 3, 4 and 5 and is merged before the next one starts, so every branch starts from the base branch and no pull request depends on another open one. Build its tasks in order, honouring `Blocked by`, with at least one commit per task so the history shows them one by one.

1. In the worktree, with a clean `git status`: `git fetch origin`, then `git switch --no-track -c feat/<feature>-<N>-<slug> origin/<base>`, where `<N>` is the pull request's number in the plan. If `progress.md` already names a branch for it, use that one. Repeat points 2 to 5 for each of its tasks.
2. Set the task `in-progress` in `progress.md`.
3. Dispatch a **builder** sub-agent with a fresh context and the builder model you chose. Use the builder brief in the templates, passing pointers (plan path, task id, worktree path, standards files) and no pasted spec. Its job:
   - `test: tdd`: call the `tdd` skill and work red to green at the plan's seams.
   - `test: after`: implement, then add tests at the plan's seam.
   - `test: none`: implement without new tests.

   It runs `sensors.fast` and commits when green. Seams are already agreed in the plan, so it must not ask the user about them.
4. Do not trust the report: re-run `sensors.fast` in the worktree yourself and confirm `git status` is clean and the commit exists.
5. **Red** means a fix round. Send the builder only the failing output, with the last 40 lines at most. Rounds 1 and 2 stay on the same model. Round 3 uses the escalation model. After `limits.fix_rounds` rounds, park the task in `progress.md` and stop for the user.

## 4. Verify and review the pull request

1. Run `sensors.full` in the worktree.
2. Call the `code-review` skill with the fixed point at the merge-base with the base ref and the sections of `plan.md` for its tasks as the spec, passing the reviewer model you chose for its sub-agents.
3. Spec-axis findings must be fixed. Standards-axis breaches of documented rules must be fixed; the smell baseline is judgement, so fix only what is cheap and clear and list the rest under `Deferred` in `progress.md`.
4. Dispatch **one** fresh fixer sub-agent on the escalation model for all findings together, then re-run `sensors.full` and re-review only the fix diff. Stop after `limits.review_rounds` rounds and carry anything left into `Deferred`.

## 5. Land the pull request

1. Push the branch and open the pull request to the base branch, using the template.
2. Watch the checks with `gh pr checks --watch`. On failure, send a fresh builder the failing log as a pointer, push the fix, and stop when green or after `limits.ci_rounds` rounds. If the repo reports no checks, `sensors.full` is the only gate: say so in the pull request.
3. **`merge: auto`**: merge only if all of this is true.
   - `sensors.full` passed on the exact commit being merged, and that commit contains the current `origin/<base>`. If the base moved, merge it into the branch and run `sensors.full` again.
   - Every reported check passed, and GitHub reports the pull request as mergeable.
   - The review left no Spec finding or documented-rule breach unresolved.
   - The diff does only what its tasks say. Changes to `AGENTS.md`, `.ship.md`, `.github/` or the sensors are allowed only where their acceptance criteria name them.

   Then run `gh pr merge <number> --merge --match-head-commit <sha>`. Never use `--admin` or otherwise bypass a check. If anything is not true, treat it as `merge: human` and say why. Never turn `human` into `auto` yourself.
4. **`merge: human`**: set `Status: waiting` and stop. Tell the user what changed, in which order to read it, and what deserves their judgement. They merge it, or tell you to merge that pull request. On resuming, check `gh pr view`:
   - `MERGED`: continue.
   - Open with comments or requested changes: address them on the same branch, repeat step 4 for the new diff, and wait again.
   - Open with nothing new: say that it is still waiting, and stop.
   - Closed without merging: ask what to do.
5. Once merged, set it and its tasks `done` with the GitHub number, and return to step 3 for the next one. Delete its local branch after switching away from it: `git branch -d <branch>`. If `-d` refuses and `gh pr view` confirms `MERGED`, use `-D`.
6. After the last pull request, write the final summary at the top of `progress.md`, run `git worktree remove .worktrees/<feature>`, and set `Status: done`.

## Stop and ask

Only for: an irreversible or destructive operation; a security-sensitive change (auth, secrets, permissions); a side effect beyond pushing your own branches, opening their PRs and merging those approved as `merge: auto` (any other merge, a direct push to a shared branch, publishing, deleting a remote ref); a plan so broken that every path forward is a guess; a round cap reached.

Everything else you decide, and log in `progress.md` as `Ruling: <decision> / <why> / <cost if wrong>`.

## Rules

- **Identity:** commit with the repo's own `git config` identity. Never pass `-c user.name` or `-c user.email`, and never author as someone else.
- **No AI attribution:** no `Co-authored-by` trailer, no "Generated with" line, no session link in any commit or PR body.
- Do not fix unrelated failures that already existed on the base. Record them in `progress.md`.
- Keep your own notes to one line per task. Detail belongs in the commit, the plan and the files, not your context.
