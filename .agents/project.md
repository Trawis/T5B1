# T5B1 Project Instructions

## Project

T5B1 is a C# .NET game trainer mod for Software Inc. (Beta 1 and Beta 2).

- Solution: `SoftwareIncTrainer.sln`
- Source project: `src/SoftwareIncTrainer.csproj` (assembly `Trainer_v5`)
- Source code: `src/Trainer.Source/`
- Tests: `tests/SoftwareIncTrainer.Tests.csproj` (assembly `Trainer_v5.Tests`)
- Libraries: `lib/SoftwareInc/Beta1/` and `lib/SoftwareInc/Beta2/` (vendored game assemblies, selected by `GameVersion`) and `lib/SoftwareInc/mcs.dll`; never edit them
- Localization: `assets/Localization/` (shipped as `Trainer.Localization/`)

Preserve the existing architecture, public APIs, project boundaries, naming, tabs in C# files, and user-facing text style.

## Validation

Run the narrowest relevant checks before finishing:

```bash
dotnet format --verify-no-changes
dotnet build SoftwareIncTrainer.sln
dotnet test SoftwareIncTrainer.sln
```

Verify that test projects exist before treating a successful `dotnet test` command as test coverage. Report environment-blocked checks separately from code failures.

## Workshop Source Compile

The Steam Workshop item is compiled from `Trainer.Source` (`src/Trainer.Source/`) by the game's own compiler, which lists the files with
`Directory.GetFiles(AllDirectories)` and does not sort them (see `docs/project/architecture.md`, Workshop Source Build).

- A type that has a field of an enum type needs that enum to be declared before it in compile order: put the enum in a file
  of the same folder that sorts first (for example `DomainEnums.cs`), or above the type in the same file. Otherwise the
  game fails to load the mod with "Field '...' is an enum type with a bad underlying type" (#462).
- The parse-only tests cannot catch this; test it by loading the mod in the game.

## Project Documentation

- Update `README.md` for setup, build, run, or usage changes.
- Update `CHANGELOG.md` for user-facing additions, changes, fixes, or removals.
- Update `FEATURES.md` when feature availability or status changes.
- Do not invent features, compatibility claims, or performance results.

## Git Flow

This repository uses strict Git Flow:

| Branch family | Base | Pull request target | Purpose |
|---|---|---|---|
| `feature/*` | `develop` | `develop` | Normal implementation, documentation, tests, maintenance, and non-emergency fixes |
| `release/*` | `develop` | `main` | Release preparation and stabilization |
| `hotfix/*` | `main` | `main` | Urgent production fixes |

Do not create other task-branch families. Release and hotfix changes must be brought back to `develop` after merging. Every task branch must create or propose a pull request; never auto-merge or approve your own pull request.

After a release or hotfix PR is merged into `main`, merge `main` back into
`develop` with a merge commit and push it to `develop` directly; no PR is
needed. The commit message is `Merge main (release <version>) back into develop`.

Before branch or pull-request work, fetch and prune remotes, inspect the working tree and current branch, and check existing branches and pull requests to avoid duplicate work.
