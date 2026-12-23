# Documentation Guidance

**Document role**: Managed coding-agent guidance
**Sync destination**: `.agents/guidelines/documentation.md`

## Authority

- `README.md` and `CHANGELOG.md` are project-owned entry points.
- `docs/project/` contains authoritative live project documentation.
- `docs/templates/` contains managed reference templates, not requirements.
- Untouched scaffolds, placeholders, drafts, and inferred content are not
  authoritative until confirmed.
- Accepted FSD/GDD documents govern intended product/game behavior.
- Architecture describes verified current technical state.
- An accepted technical design governs only its scoped change.

Never edit managed templates to customize a project. Keep current truth in live
project-owned documentation rather than only in a design or old discussion.

## Put Information in the Right Place

- setup, commands, configuration, public usage: `README.md`
- meaningful release changes: `CHANGELOG.md`
- accepted application behavior: `docs/project/fsd.md`
- accepted gameplay intent: `docs/project/gdd.md`
- current technical structure, runtime, data, deployment, risks:
  `docs/project/architecture.md`
- user-visible workflows/troubleshooting: `docs/project/user-guide.md`
- substantial proposed technical change:
  `docs/project/designs/<short-name>.md`

Update only documents affected by verified behavior. Do not create documents as
busywork.

The FSD, GDD, architecture, and user guide are on-demand. Scaffold one only
when the project needs it. If a stable entry point becomes too large, keep its
overview and move detail under the matching `docs/project/` subfolder; do not
create empty folders preemptively.

## Technical Designs

Create a technical design only when the change has substantial cross-component
or public-contract impact, persistence/migration, security, concurrency,
deployment/compatibility risk, high uncertainty, or difficult rollback.
Routine fixes and localized refactors need none.

Use `Proposed`, `Accepted`, `Implemented`, `Superseded`, or `Rejected`
status. After implementation, update architecture/current docs so the design is
not the only record of as-built truth.

## Template Ownership

Scaffolded Markdown uses source/hash provenance:

- unchanged recognized provenance may be upgraded;
- changed/mismatched provenance is project-owned and preserved;
- unrecognized provenance is project-owned and preserved.

Do not infer that an unrecognized file is an old Repo Seed scaffold. Compare
manually when needed and preserve verified project content.

## Style

- Describe verified current behavior and omit unknown claims.
- Prefer concise prose and links over duplicated code or documentation.
- Keep agent process narration, decorative formatting, and historical rationale
  out of current-state docs unless the document exists for that history.
- Preserve the repository's established language, formatting, and punctuation.
- Changelog entries should state what changed, not the agent's reasoning.

For evidence-driven population of existing project docs, use
`rs-documentation-bootstrap`; do not duplicate that workflow here.
