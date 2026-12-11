# CI/CD Guidance

**Document role**: Managed coding-agent guidance
**Sync destination**: `.agents/guidelines/ci-cd.md`

Use this guidance for workflows, releases, deployments, or infrastructure automation.

## Boundaries

- Change CI/CD only when the task explicitly requires it.
- Preserve the provider, triggers, permissions, gates, environments, and secret references.
- Make the narrowest relevant workflow or job change.
- Do not add publishing, deployment, infrastructure, or broad write permissions implicitly.
- Never print secrets or guess secret names.
- Do not weaken required checks or approvals.

Start with checkout, dependency restore and the checks relevant to the project.
Build or publish only when needed. Add deployment only when its target, trigger,
credentials, rollback and validation are documented.

## Dependency Automation

When configuring Dependabot, prefer weekly routine version checks unless the
project needs another cadence. Set `labels: ["type: chore"]` for each relevant
update entry after verifying that the hosted label exists; otherwise Dependabot's
default labeling can introduce labels outside the canonical catalog. Preserve
project-owned configuration, other ecosystems and security-update settings.
See [issue guidance](issues.md) for the canonical labels.

Successful version-update runs do not establish that security alerts or updates
are enabled; keep necessary version exclusions narrow and documented.

## Versioning

For projects with a versioned public interface, default to
[Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html), unless an
established project or ecosystem policy differs. Unversioned projects need
not adopt SemVer. Record the compatibility contract, canonical version source
and release policy in project-owned guidance (e.g. `.agents/project.md`).

For stable versions (`MAJOR.MINOR.PATCH`), choose the increment from the
highest-impact change since the relevant previous release, not issue labels
or commit counts. For example, starting at `2.4.1`:

| Change | Next version |
| --- | --- |
| Incompatible public interface change | `3.0.0` |
| Compatible public functionality or deprecation | `2.5.0` |
| Compatible bug fix only | `2.4.2` |

Substantial internal improvements may justify a minor release; routine
maintenance need not trigger a release. For initial development (`0.y.z`),
the public interface is not yet stable; `1.0.0` establishes it. Optional
pre-release suffixes (e.g. `2.5.0-alpha.1`, `2.5.0-beta.1`, `2.5.0-rc.1`)
rank below the corresponding normal release. Build metadata (e.g.
`2.5.0+build.42`) does not affect precedence. Follow the specification for
identifier syntax and ordering.

- Follow the project's release cadence; do not automatically bump every PR.
  Coordinate version and changelog changes against the current release baseline
  before merging.
- Record meaningful changes in the changelog and document migration steps
  for breaking changes when applicable. Keep the canonical version, changelog,
  release tag, artifact version and release notes consistent.
- Publish only when authorized by the task or established release workflow.
  See [Git release guidance](git.md#releases) for branch and tag conventions.
  Do not introduce mandatory versioning tools or CI enforcement.

## Builds and Releases

- Build from the reviewed source commit using declared runtime and tool versions,
  dependency lockfiles where supported, and pinned external inputs. Prefer full
  commit SHAs for third-party GitHub Actions when immutability matters.
- Keep release versions, tags and published artifacts immutable. Publish a new
  version for corrections instead of replacing existing release contents.
- Record the source commit, version, build inputs and artifact SHA-256. Verify
  archive contents and checksums before publishing; publish the checksum with
  the artifact. Use signed provenance or attestations when the project requires
  them; a checksum from the same publisher is not independent authentication.
- Prefer publishing the artifact that passed validation rather than rebuilding
  it with different inputs. Application-specific acceptance, installation,
  upgrade and deployment checks remain the consuming project's responsibility.
- Use existing suitable utilities, such as the optional archive verifier in
  [project-tools](https://github.com/Trawis/project-tools), where available.
  Do not introduce a mandatory shared pipeline or runtime dependency.

## Runners and Permissions

- Default to GitHub-hosted runners for GitHub Actions. Use self-hosted runners
  only by explicit project opt-in for trusted workloads; isolate them from
  untrusted pull requests, credentials and production infrastructure. Runner
  labels select eligible runners, not automatic failover.
- Keep validation read-only wherever possible. Grant publishing and deployment
  permissions only to the jobs that need them, on trusted refs and with the
  configured approval gates. Do not execute untrusted PR code with release
  credentials or a privileged `pull_request_target` context.
- Scope secrets to the jobs and environments that require them. Prefer
  short-lived credentials where supported. Never publish secrets in artifacts
  or logs.

## Validation

- Check workflow syntax when possible.
- Run equivalent local and CI checks with the project's configured tooling
  when practical. Distinguish existing failures from introduced failures.
- Recheck triggers, paths, permissions, environments, and branch targets.
- State which behavior still needs hosted verification.

Update project documentation when a change affects build commands, releases, deployment, secrets, environments, or approval steps.
