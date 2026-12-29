# Python Conventions

**Document role**: Managed coding-agent reference
**Sync destination**: `.agents/conventions/python.md`
**Local editing**: Do not customize this synced copy

Repository rules, configured tools, and nearby code take precedence. For
command-line work, also use `.agents/conventions/scripts.md`.

## Compatibility and Dependencies

- Target the minimum Python version declared by `requires-python`, CI, or tool
  configuration. Do not use newer syntax or standard-library APIs incidentally.
- Use the repository's formatter, linter, type checker, test runner, and
  dependency manager; do not introduce replacements without a task requirement.
- Change dependencies and lock files through the project's existing mechanism.

## Correctness and API Boundaries

- Keep import time free of I/O, network calls, argument parsing, or other
  surprising side effects.
- Treat exported/package public names, including deliberate `__all__` entries,
  as compatibility surfaces.
- Avoid mutable default arguments.
- Preserve exception causes with `raise ... from err` when translating errors;
  libraries should raise rather than print-and-continue or call `sys.exit()`.
- Manage files, locks, connections, and temporary resources with context
  managers and specify text encodings explicitly.
- Do not use `assert` for input validation or security checks.
- Pass argument lists to `subprocess` without `shell=True`, parameterize SQL,
  and never load untrusted data with `pickle` or `eval`.

## Scripts and Validation

Executable command-line interfaces also follow `scripts.md`; do not duplicate
its argument, exit-code, dry-run, or output rules here. Run only the repository's
configured checks relevant to the changed Python surface.

## References

- [Python language and standard library](https://docs.python.org/3/)
- [Python packaging guide](https://packaging.python.org/)
