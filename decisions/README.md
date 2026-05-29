# Decisions

Architecture decisions for this project. Each file captures a single decision and the reasoning behind it.

## File Naming

- **Active:** `kebab-name.md`
- **Superseded:** `kebab-name.superseded.md`

## Statuses

Statuses live inside the file, not in the filename (except `.superseded`).

- **Proposed** — under consideration
- **Accepted** — in effect
- **Deprecated** — no longer recommended, but not replaced
- **Superseded** — replaced by another decision

## Superseding a Decision

1. Rename the old file to `kebab-name.superseded.md`
2. Update only its `Status` line to: `Superseded by [new-decision-name](new-decision-name.md)`
3. Create the new decision file with `Supersedes [old-decision-name](kebab-name.superseded.md)` in its `Status` line
4. Do not edit any other content in the old file

## Template

Use the `adr` snippet in VS Code to fill this automatically.

```markdown
# Decision Title

**Date:** YYYY-MM-DD HH:MM ±HHMM
**Status:** Accepted

## Decision

- What was decided.

## Why

- Reason one
- Reason two
```
