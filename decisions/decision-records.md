# Decision Records

**Date:** 2026-04-01
**Status:** Accepted

## Decision

- Architecture decisions live in `decisions/` at the repo root
- Active decisions use `kebab-name.md`; superseded decisions use `kebab-name.superseded.md`
- Status lives inside the file: Proposed, Accepted, Deprecated, or Superseded
- Only the status line may be edited on an accepted decision — all other content is frozen
- When superseding: rename old file to `.superseded.md`, update its status line only, create the new file linking back to the old one
- VS Code snippet (`adr` prefix in `.vscode/decisions.code-snippets`) fills the template with auto-populated date and timezone offset
- `CLAUDE.md` at the repo root points here so AI assistants pick up context automatically

## Why

- Captures the reasoning behind decisions for future-self and AI assistants without re-explanation
- Lighter than full Nygard ADR format — Decision and Why sections only, no ceremony
- `.superseded` suffix makes stale decisions visible at a glance in the file explorer without opening files
- Immutability preserves an honest record of the reasoning that existed at the time of the decision
- `decisions/` at the repo root signals internal reasoning rather than user-facing documentation
