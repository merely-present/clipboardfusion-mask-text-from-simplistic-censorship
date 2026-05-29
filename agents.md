# Agents Guide

Workflow notes for AI agents working in this repo.

## Constraints

- `main.cs` may only import: `System`, `System.*` (BCL)
- All names — variables, fields, methods, parameters, loop counters — must be
  descriptive and fully spelled out. No `i`, `j`, `tmp`, `src`, etc.
- Use docstrings on all methods and classes, even private ones. Use docstrings on variables where they are non-obvious.
- For multi-line comments, use `/* ... */` style to avoid confusion with XML doc comments.
- Conventional Commits for every commit message.
- **Do not amend the initial commit.** Make new commits for new work.
- **Never push.** All work stays local in this container.

## Workflow

1. Update `goal.md` only at the user's request.
2. Iterate until tests pass, then commit using a Conventional Commits message.
3. Add an entry under `decisions/` only when a real architectural choice is
   made that future-you would need explained.
