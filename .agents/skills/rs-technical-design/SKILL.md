---
name: rs-technical-design
description: Investigates and writes a scoped technical design for a substantial proposed change. Use when explicitly asked for a technical design or specification, or when a change spans multiple components, public contracts, persistence, migration, security, concurrency, compatibility, or difficult rollback.
---

# Technical Design

Follow the applicable `AGENTS.md` files and `.agents/project.md` when it exists,
then read `.agents/guidelines/documentation.md` for the design threshold,
destination, status, and template-ownership rules.

Do not implement the proposed change unless implementation is also requested.

## Workflow

1. Inspect the scope, acceptance criteria, current contracts, and relevant
   requirements.
2. When a design is warranted, use the TSD reference as appropriate and create
   the project-owned design according to the documentation guidance.
3. Separate verified current state from the proposal and unresolved decisions.
   Check the design against applicable requirements and report blockers before
   implementation.
