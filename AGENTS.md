# ReservaPlazas

Modular monolith on .NET 10 with Aspire: `src/Modules/Events`, `src/Modules/Reservations`, shared kernel, API and AppHost. Architecture rules are enforced by `tests/ReservaPlazas.ArchitectureTests`.

## Workflow

Start any change beyond a one-line fix with `/ship`. It sizes the change, grills, plans, builds task by task in sub-agents, verifies, reviews and opens the PR. Run it with no argument to resume. Its configuration (sensors, limits) is in `.ship.md`; models are chosen per run, not stored.

- Commit with the repo's own git identity. No AI attribution anywhere: no co-author trailer, no "Generated with" line, no session link in commits or PRs.
- Open a pull request to the base branch and fix its checks until they pass. Never merge it yourself.

## Agent skills

### Issue tracker

Local markdown under `.scratch/`. See `docs/agents/issue-tracker.md`.

The skills under `.github/skills/` (all except `ship`) are vendored from `mattpocock/skills` at commit `558baad`, MIT licensed (`.github/skills/MATTPOCOCK-LICENSE`). The only local change is one sentence in `code-review/SKILL.md`, which lets the caller pass a reviewer model. If the plugin is installed globally later, delete the vendored copies to avoid duplicates.
