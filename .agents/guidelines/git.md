# Git and Pull Request Guidance

**Document role**: Managed coding-agent guidance
**Sync destination**: `.agents/guidelines/git.md`

Repository instructions, contribution rules, and hosted settings take
precedence. Use this guidance only when the task actually involves Git or pull
requests.

## Branch Model Preflight

Before branch creation/switching, commit/push, or PR targeting, identify the
repository's branch model and naming rules from local instructions,
`CONTRIBUTING.md`, current branches, and hosted state only as needed. Editing
files alone does not require this investigation.

Do not infer GitHub Flow merely from a `main`/`master` default branch. If
inspection cannot resolve the model, use the hosted default branch and the
fallback naming below, and report that fallback.

| Model | Feature base / normal PR target |
|---|---|
| GitHub Flow | `main` or `master` |
| GitFlow | `develop` or `dev` |
| Unknown | hosted default branch |

Do not create a missing long-lived branch implicitly.

## Branches and Pull Requests

- Follow established naming. Without one, use
  `feature/<issue-number>-<short-kebab-description>` when an issue exists,
  otherwise `feature/<short-kebab-description>`.
- An issue is not mandatory. Search existing work before creating duplicate
  issue/branch/PR work.
- Stack a branch on a prerequisite only when the project permits it. Merge the
  prerequisite first, then update/retarget the dependent branch and verify its
  remaining diff.
- Keep commits focused.
- Default PR titles to plain imperative text without issue-number prefixes,
  Conventional Commit prefixes, emojis, or trailing punctuation. Put
  `Closes #123` in the body only when the PR fully resolves it.
- Commit, push, open/update a PR, merge, or delete a branch only when the task
  authorizes that action.
- Never force-push a long-lived/shared protected branch, bypass protection,
  auto-merge without authorization, or approve your own PR.
- Do not add assistant/model attribution to repository history unless the host
  explicitly requires a specific trailer.

## Merging

Use the repository's documented method when it differs. Repo Seed defaults:

| Merge | Method |
|---|---|
| feature into GitHub Flow main or GitFlow develop | Squash |
| GitFlow release/hotfix into main | Merge commit |
| main back into develop after release/hotfix | Merge commit |
| hotfix into an open release branch | Merge commit |

Do not squash/rebase across the GitFlow `develop`/`main` boundary. Resolve a
shared branch's conflicts by merging its base rather than rewriting history.

When an authorized merge completes, delete its feature/release/hotfix branch
unless project policy or the task says to keep it. Never delete long-lived
`main`, `master`, `develop`, or `dev` branches.

## Commit Messages

Use the repository's existing convention. Without one, use an imperative
subject (preferably <=72 characters) with no trailing period; add a short body
when the reason is not obvious.

## Releases

Release, tag, or publish only with explicit authorization or through an
established authorized workflow. Keep tags immutable.

- GitHub Flow: release from a reviewed `main`/`master` commit using the
  project's established trigger. Do not invent a release branch.
- GitFlow release: branch `release/<version>` from `develop`, allow only
  stabilization/version/changelog work, merge to `main`, tag, then merge
  `main` back to `develop`.
- GitFlow hotfix: branch from `main`, merge/tag there, then merge `main` back
  to `develop` or the open release branch as project policy requires.

Follow [CI/CD versioning and release guidance](ci-cd.md#versioning) for version
selection, artifact validation, provenance, permissions, and deployment.

Before opening a PR, recheck source/target branches. If hosted tooling is
unavailable, report the intended operation rather than claiming it occurred.
