# CI/CD Guidance

**Document role**: Managed coding-agent guidance
**Sync destination**: `.agents/guidelines/ci-cd.md`

Use this only for workflows, releases, deployments, or infrastructure
automation. Repository-specific policy and hosted settings take precedence.

## Boundaries

- Change CI/CD only when the task requires it. Preserve triggers, permissions,
  gates, environments, secret references, and unrelated jobs.
- Keep validation read-only where possible. Do not add publishing, deployment,
  infrastructure, or broad write permissions implicitly.
- Never print secrets, guess secret names, weaken required checks, or execute
  untrusted pull-request code with release credentials.
- Add deployment only when its target, trigger, credentials, approval/rollback,
  and validation are established by the project.

## Dependency Automation

When configuring Dependabot, preserve project-owned ecosystems and security
settings. Repo Seed's default for routine version checks is weekly; use
`labels: ["type: chore"]` only after verifying that hosted label exists.

A successful version-update job does not prove that vulnerability alerts or
security updates are enabled. Keep version exclusions narrow, documented, and
separate from security remediation.

## Versioning

For a project with a versioned public interface, default to
[Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html) unless its
established policy differs. Record the compatibility contract, canonical
version source, and release policy in project-owned guidance.

- Breaking public-interface change: major.
- Backward-compatible public functionality/deprecation: minor.
- Backward-compatible bug fix: patch.
- Do not infer a release from issue labels, commit count, or every merged PR.
- Keep canonical version, changelog, tag, artifact version, and release notes
  consistent. Document migration for breaking changes.
- Publish only when authorized by the task or an established release workflow.

## Builds and Releases

- Build from the reviewed source commit using declared tool/runtime versions,
  lockfiles where supported, and pinned external inputs.
- Keep tags and published artifacts immutable; publish a new version for a
  correction.
- Verify artifact contents and checksum before publishing. Record source commit,
  version, and relevant build inputs. Use stronger signed provenance when the
  project requires it.
- Prefer publishing the artifact that passed validation rather than rebuilding
  it with different inputs.
- Do not introduce a mandatory shared pipeline or runtime dependency.

## Runners and Permissions

- Default to hosted runners unless the project explicitly opts into isolated
  self-hosted runners for trusted workloads.
- Scope write permissions, secrets, publishing, and deployment credentials to
  the jobs and trusted refs that need them.
- Prefer short-lived credentials where supported; never expose credentials in
  logs or artifacts.

## Validation

Check workflow syntax when possible, run equivalent project-configured local
checks where practical, and recheck triggers, paths, permissions, environments,
and branch targets. Distinguish existing failures from introduced failures and
state what still needs hosted verification.

See [Git release guidance](git.md#releases) for branch/tag behavior and
[issue guidance](issues.md) for canonical labels.
