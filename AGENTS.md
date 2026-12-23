# AGENTS.md

Repository-level instructions for coding agents.

**Document role**: Managed coding-agent instructions
**Sync destination**: `AGENTS.md`

## Start Here

1. Follow the current user request.
2. Read `.agents/project.md` when it exists.
3. Before editing, read applicable child `AGENTS.md` files along affected paths.
4. Load only task-relevant project requirements, conventions, guidelines, and
   skills. Do not scan `docs/project/` or skill directories by default.

Precedence: current user request, closest applicable child instructions,
`.agents/project.md`, this file, then supporting guidance. Report material
conflicts.

## Ownership

- `docs/project/` is project-owned live documentation. `docs/templates/` is
  managed reference material, not live requirements.
- `.agents/project.md`, child `AGENTS.md`, explicitly referenced
  `.agents/custom/` files, project docs, workflows, and other unmapped paths
  stay project-owned.
- Repo Seed managed files, including this file, `CLAUDE.md`, selected
  `.agents/` guidance/conventions/skills, templates, and `scripts/sync-docs.py`,
  are updated through Repo Seed rather than customized in place.
- `.repo-seed-state.json` is managed ownership state. Never edit it manually.
- Untouched scaffolds, placeholders, drafts, and inferred content are not
  authoritative requirements.
- Prefer source files over generated output. Update affected project-owned docs
  when verified behavior or setup changes.

## Working Rules

- Inspect the affected implementation and nearby tests before editing. Follow
  established local patterns and make the smallest safe change that satisfies
  the task.
- Avoid unrelated cleanup, renaming, reformatting, dependency churn, or
  architectural changes.
- Preserve public contracts, schemas, authentication, deployment/infrastructure,
  licensing, telemetry, and production dependencies unless the task requires a
  change to them.
- Keep comments/docstrings only when they convey required information not
  evident from the code. Preserve required annotations, directives, and license
  notices.
- Add permanent tests only for meaningful behavior or regression risk not
  already covered. Do not test prose, formatting, trivial code, or incidental
  implementation details merely to increase coverage.
- Review, diagnosis, research, and planning are read-only unless a change is
  requested.
- Never expose secrets, conceal failures, or run destructive actions without
  authorization. Ask before broad refactors or repository restructuring unless
  explicitly requested.

## Task-Specific Guidance

Use relevant native repository skills when supported. Load only what the task
needs:

- language/script work: `.agents/conventions/`
- Git/branches/commits/pull requests/releases: `.agents/guidelines/git.md`
- CI/CD/deployment: `.agents/guidelines/ci-cd.md`
- substantial documentation/design: `.agents/guidelines/documentation.md`
- issue creation/triage/labels: `.agents/guidelines/issues.md`

Explicit acceptance criteria and current project requirements define task scope.
Report conflicts before implementing rather than silently choosing a direction.

## Validation and Completion

Run the narrowest relevant configured checks. Before completion, review the
final diff for scope, correctness, ownership, and accidental changes. Report
what was actually changed and validated, what was skipped or blocked, and
remaining risks. Never claim an action or check succeeded unless observed.
