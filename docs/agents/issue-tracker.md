# Issue tracker: Local Markdown

Plans and tickets for this repo live as markdown files in `.scratch/`, which is git-ignored. Durable decisions go to `GLOSSARY.md` and `docs/adr/`, which are committed.

## Conventions

- One feature per directory: `.scratch/<feature>/`
- `/ship` writes the spec and its tickets together as `.scratch/<feature>/plan.md`, and its state as `.scratch/<feature>/progress.md`. The plan is the spec that `code-review` reads.
- Skills that expect Pocock's separate layout use `.scratch/<feature>/spec.md` and `.scratch/<feature>/issues/<NN>-<slug>.md`.
- Because `.scratch/` is not in git, worktrees do not contain it. Pass absolute paths into `.scratch/` to sub-agents.

## When a skill says "publish to the issue tracker"

Create a new file under `.scratch/<feature>/`, creating the directory if needed.

## When a skill says "fetch the relevant ticket"

Read the file at the referenced path. The user will normally pass the path or the task number directly.
