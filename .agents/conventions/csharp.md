# C# / .NET Conventions

**Document role**: Managed coding-agent reference
**Sync destination**: `.agents/conventions/csharp.md`
**Local editing**: Do not customize this synced copy

Repository rules, `.editorconfig`, analyzers, and nearby code take precedence.
Use only language/runtime features supported by the project's `LangVersion` and
target frameworks. Unity guidance, when selected, adds to this file.

## Local Defaults

Use these only when the repository has no conflicting style:

| Area | Default |
|---|---|
| Usings | Outside the namespace; `System` first; alphabetized |
| Namespace | File-scoped |
| New-file indentation | Tabs, width 4 |
| Private fields | `_camelCase` |
| Interfaces | `I` prefix |
| Async methods | `Async` suffix |

- Give simple enum types an `Enum` suffix and a zero value such as `None` or
  `Unknown`; start real values at `1`. Never renumber persisted or serialized
  enum values.
- A single-statement guard may omit braces, but put the action on the next line.
  Multi-statement blocks use braces. Never place `return`, `throw`, `break`,
  or `continue` on the condition line.
- Do not introduce nullable-reference, language-version, formatting, or public
  API migrations incidentally.

## Correctness and Compatibility

- Keep nullable annotations accurate. Do not silence warnings with `!` unless
  the value is provably non-null and the reason is not evident from the code.
- Preserve serialized names, public members, and externally consumed contracts
  unless the task deliberately changes them.
- Preserve stack traces with `throw;` when rethrowing.
- Use structured logging placeholders rather than interpolation where the
  configured logging framework supports them.

## Resources and Async

- Dispose owned `IDisposable`/`IAsyncDisposable` resources with `using` or
  `await using`; do not dispose caller- or container-owned objects.
- Pass `CancellationToken` through I/O or long-running async call chains when
  cancellation is part of the surrounding API.
- Await tasks. Avoid `async void` except event handlers and do not block async
  code with `.Result` or `.Wait()`.
- Follow the project's `ConfigureAwait` policy rather than introducing one.

## Validation

Use the repository's configured build, tests, analyzers, and formatter. Do not
run `dotnet format` or change analyzer policy unless the project already uses
it for the affected work.

## References

- [C# coding conventions](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/coding-style/coding-conventions)
- [.NET code analysis](https://learn.microsoft.com/en-us/dotnet/fundamentals/code-analysis/overview)
