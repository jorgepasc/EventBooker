# ReservaPlazas

Modular monolith on .NET 10 with Aspire: `src/Modules/Shows`, `src/Modules/Reservations`, shared kernel, API and AppHost. Architecture rules belong in `tests/ReservaPlazas.ArchitectureTests`, which has no tests yet: until it does, nothing enforces them.

Before touching domain code, read `GLOSSARY.md` (the words), `docs/domain.md` (modules, rules, concurrency) and `docs/adr/` (why). They describe the agreed design, which is not built yet.

## Verify

A change to code or build files is done when `pwsh ./verify.ps1` exits 0. Use `pwsh ./verify.ps1 -Fast` while working; the full run adds the integration tests and needs Docker. If it fails, fix the cause: don't skip or weaken a test, or edit `verify.ps1`, to make it pass.

Run `pwsh ./scripts/install-hooks.ps1` once per clone. The `pre-push` hook then runs `verify.ps1 -Fast` before every push.

## Workflow

Make small changes directly, without `/ship`: small fixes and technical chores (packages, config, tooling, docs, local refactors) that don't change a contract, business rule, state transition, schema or module boundary. Several files is fine. Verify as above, and leave the result uncommitted unless the user asks for a commit or PR.

Use `/ship` for everything else: features, and anything that touches that list. Only the user can start it, so if a change needs it, say why and ask them to run it. If you can't tell, ask one question. It sizes the change, grills, plans, builds task by task in sub-agents, verifies, reviews and opens small PRs of one or a few related tasks, each merged into `develop` before the next starts. Run it with no argument to resume. Its configuration (sensors, limits) is in `.ship.md`; models are chosen per run, not stored.

- Commit with the repo's own git identity. No AI attribution anywhere: no co-author trailer, no "Generated with" line, no session link in commits or PRs.
- When work goes through `/ship` or the user asks for a PR, open it to the base branch and fix its checks until they pass. Merge only a `/ship` PR the user approved as `merge: auto`, under the conditions in the skill, or one the user tells you to merge.

## Agent skills

### Issue tracker

Local markdown under `.scratch/`. See `docs/agents/issue-tracker.md`.

The skills under `.github/skills/` (all except `ship`) are vendored from `mattpocock/skills` at commit `558baad`, MIT licensed (`.github/skills/MATTPOCOCK-LICENSE`). The only local change is one sentence in `code-review/SKILL.md`, which lets the caller pass a reviewer model. If the plugin is installed globally later, delete the vendored copies to avoid duplicates.
