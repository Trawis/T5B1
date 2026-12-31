---
name: rs-code-review
description: Reviews repository changes against applicable project rules and governing issue or acceptance criteria. Use for repository-grounded change reviews and acceptance reviews.
---

# Code Review

Follow applicable `AGENTS.md` and `.agents/project.md` when present. Load
only relevant conventions. Reviews are read-only unless fixes or hosted
writes are separately authorized.

For a branch or range review, verify the comparison base and changed files.
Cite documented rules for standards findings, separately from defects.

When a governing issue or explicit acceptance criteria exist:

- Read the complete issue and relevant discussion, not just the PR body.
- Mark each criterion satisfied, unsatisfied or unverifiable, with evidence.
  Distinguish intentional, justified scope decisions from omissions and
  unrelated work; report conflicts with current repository evidence.
- Apply the validation rules in `AGENTS.md` when judging evidence. Passing
  builds, irrelevant tests or zero-test runs do not establish behavior.
  An unverifiable criterion is a validation gap, not a defect.

Report concrete findings first, then acceptance coverage when applicable,
checks run and remaining validation gaps.
