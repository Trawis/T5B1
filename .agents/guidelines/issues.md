# Issue Guidance

**Document role**: Managed coding-agent guidance
**Sync destination**: `.agents/guidelines/issues.md`

This is the canonical Repo Seed issue contract. GitHub Issue Forms mirror it;
API/CLI-created issues must follow it even when the forms are bypassed.

## Type Labels

Every issue has exactly one canonical type label:

- `type: bug`: existing behavior is incorrect.
- `type: feature`: implementation-ready new behavior/capability.
- `type: tech-debt`: internal source/architecture improvement without intended
  behavior change.
- `type: chore`: maintenance around the product code, such as dependencies,
  CI/build/release configuration, repository upkeep, or documentation.

Use `tech-debt` for product-source structural work and `chore` for tooling,
configuration, dependency, or documentation maintenance. Do not replace these
portable labels with GitHub native issue types.

Verify hosted labels before applying them; repository files do not prove a
label exists.

## Issue Structure

Normal feature, tech-debt, and chore issues use:

```md
## Summary

Short explanation of the problem or change.

## Goal

What should be true after this work is complete?

## Suggested approach

Optional, only when useful and evidence-based.

## Done when

- Observable or testable acceptance condition.
```

`Suggested approach` is optional. Add Context, Dependencies, Risks, or other
sections only when that issue benefits; do not force them onto every ticket.

Bug reports use Summary, Steps to Reproduce, Expected Behavior, Actual
Behavior, and Environment; Additional Context is optional.

Do not use title prefixes such as `[BUG]` and do not add priority labels by
default. Documentation maintenance is a `type: chore`.

## Substantial Work

When broad product work benefits from sequencing, define bounded vertical
slices that each deliver an independently exercisable user or player outcome
across the necessary layers. Start with a playable core loop or representative
mechanic for games, including success, failure and feedback. State dependencies,
exclusions where useful, and observable acceptance conditions for each slice.
Validate a slice's behavior before accepting it or expanding its scope;
distinguish prototypes and deferred validation from accepted functionality.

Preserve approved product scope and sequencing. Necessary enabling
infrastructure, migrations and genuinely atomic changes are valid; simple
changes need no extra planning ceremony.

## Triage and Decisions

Before creating a new issue, check current implementation and existing open/
closed issues and pull requests for the same outcome. Do not create a duplicate
merely because wording differs.

Settle a decision that blocks implementation before work starts. Record
alternatives and the selected outcome in the relevant issue rather than
creating a separate issue type.

Legacy labels on historical issues are not automatically deleted or proof of
current policy. Reconcile hosted labels deliberately with the repository's
maintainer tooling when requested.

For repository-grounded drafting, duplicate checks, evidence gathering, and
hosted-write boundaries, use `rs-issue-authoring`; do not duplicate that
workflow here.
