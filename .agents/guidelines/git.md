# Git and Pull Request Guidance

**Document role**: Managed coding-agent guidance
**Sync destination**: `.agents/guidelines/git.md`

Follow repository-specific instructions and hosted settings first. This guidance
applies to agents, automation tools, and contributors using this pack.

## Branch Model Preflight

Before creating or switching branches, committing or pushing where branch
choice matters, or opening or targeting a pull request, resolve the
repository's branch model and branch-name convention. Editing files alone does
not require branch-model or hosted-state investigation.

Start with local information, and use only what you need:

- repository instructions, including applicable `AGENTS.md` files and
  `.agents/project.md`;
- the current branch and working tree when relevant;
- documented contribution rules such as `CONTRIBUTING.md`;
- existing local branch structure.

Consult remote or hosted information only when needed to resolve ambiguity.
Fetching or pruning remotes, inspecting protected branches, and reviewing
recent pull requests are not required when the model and target are clear.

If the base branch, PR target, current branch family, or branch-name convention
is unclear, resolve it before branch or PR work; if inspection cannot resolve
the model, use the unknown-model fallback below and report it. A wrong branch
family or wrong PR target is blocking. Do not create missing long-lived branches implicitly. Do not infer
GitHub Flow only because the hosted default branch is `main` or `master` when
the repository clearly uses `develop` or `dev`.

## Branch Models

- GitHub Flow: feature work starts from `main` or `master`. Normal PRs target
  `main` or `master`.
- GitFlow: feature work starts from `develop` or `dev`. Normal PRs target
  `develop` or `dev`. `main` is production. Release and hotfix branches follow
  repository-specific release rules; normal feature PRs must not target `main`.
- Unknown model: after inspection, branch from the hosted default branch with
  the default feature naming below and report the fallback.

## Branches, Commits, and Pull Requests

- Use the discovered branching model and naming conventions. Unless the
  repository specifies otherwise, use `feature/` for normal work, including
  fixes, docs and refactoring. Search existing issues before starting work.
  When an associated issue exists, use
  `feature/<issue-number>-<short-kebab-description>` (e.g.
  `feature/215-sync-improvements`); otherwise use
  `feature/<short-kebab-description>` (e.g. `feature/update-readme`). An issue
  is not mandatory. For multiple issues, use the primary issue number.
- Base dependent PRs on their prerequisites only when repository policy permits;
  merge prerequisites first, coordinate branch cleanup, then retarget/update and
  verify the remaining diff, especially after squash merges.
- Keep commits focused: one logical change each.
- Default to plain imperative PR titles (e.g. `Improve sync reliability`),
  preferably at most 72 characters, without issue numbers, Conventional
  Commit prefixes, emojis or trailing punctuation. Use the repository template
  and put issue references in the body: `Closes #123` only if fully resolved,
  otherwise a non-closing reference. Reference other relevant issues there too.
- Automated branches and PRs are exempt from these naming and title defaults;
  preserve their configured identities.
- Commit, push, open a PR, merge, or delete a branch only when the task asks
  for it.
- Never force-push a long-lived branch, bypass protection, auto-merge, or approve your own PR.
- Do not add AI attribution (assistant or model names, co-author trailers,
  "generated with" lines) to commit messages, PR descriptions, or release text.
  If the repository
  or the agent host requires an attribution trailer, use exactly that and
  nothing more.

## Merging

Merge only when the task asks for it. Pick the method by branch type:

| Merge | Method |
|---|---|
| `feature/*` into `develop` (GitFlow) or `main` (GitHub Flow) | Squash |
| `release/*` or `hotfix/*` into `main` | Merge commit |
| `main` back into `develop` after a release or hotfix | Merge commit |
| `hotfix/*` into an open `release/*` branch (GitFlow) | Merge commit |

- Never squash or rebase across the `develop` and `main` boundary. A merge
  commit keeps shared ancestry, so both branches stay in sync.
- Squash messages use the PR title and a short body. Follow the commit rules
  above; a host-generated PR-number suffix is acceptable.
- When asked to merge, also delete the merged feature, release, and hotfix
  branch unless the task says to keep it. Never delete `develop`,
  `dev`, `main`, or `master`.
- Resolve conflicts by merging the base branch into your branch. Do not rebase
  or force-push a shared branch.
- If the repository documents a different merge method, follow it.

## Commit Messages

- Write an imperative subject of at most 72 characters, with no trailing period.
- Add a blank line and a short body when the reason is not obvious.
- Reference issues in the body or PR, such as `Closes #123`.
- Follow the repository's existing prefix style. Do not add one it does not use.

## Releases

Follow the project's release policy and [versioning guidance](ci-cd.md#versioning).
Create release branches, bump versions, tag or publish only with explicit
authorization or through an established authorized release workflow. Normal
implementation work alone does not authorize a release.

Use the discovered production and development branch names. Default to
`v<version>` for release tags (e.g. `v2.5.0`); the `v` is not part of the
SemVer value. Follow established project or ecosystem tag conventions instead
when they differ.

- GitFlow release: branch `release/<version>` (e.g. `release/2.5.0`) from
  `develop`. Keep release branches version-based, not issue-based. Allow only
  stabilization fixes, the version bump, and the changelog. Open a PR to
  `main` and merge with a merge commit. Tag the merge commit, merge `main`
  back into `develop` with a merge commit, then delete the release branch.
- GitFlow hotfix: branch from `main` using
  `hotfix/<issue-number>-<short-kebab-description>` when an associated issue
  exists (e.g. `hotfix/228-fix-startup`), otherwise
  `hotfix/<short-kebab-description>`. Open a PR to `main` and merge with a
  merge commit. Tag the appropriate compatible patch release; do not treat a
  breaking change as a patch. Merge `main` back into `develop`, or into the
  open `release/*` branch if one exists.
- GitHub Flow: release from a reviewed `main` commit using the established
  release trigger (e.g. tag `v2.5.0` after validation). Add a release branch
  only if the repository already uses them.

Keep release tags immutable. Follow `ci-cd.md` for artifact validation, build
provenance and release permissions.

Before opening a PR, confirm the source and target branches still match the
discovered model. A wrong branch family or wrong PR target is blocking.

If hosted tooling is unavailable, report the intended source branch, target, title, and validation without claiming a PR exists.
