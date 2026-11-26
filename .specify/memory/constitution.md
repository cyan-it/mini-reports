# Mini-Reports Constitution

## Core Principles

### I. AI drafts, humans decide
AI agents may propose (draft reports, draft code, draft specs). Decisions with consequences –
publishing a report, approving a spec – are made by a human. This is enforced by capability
(no publish tool, `internal` publish operation), not by convention.

### II. Spec before code, with a human gate (NON-NEGOTIABLE)
Every feature starts as `specs/NNN-feature/spec.md`. It is reviewed with the `spec-review` skill and
only planned or implemented after the human answered "approved".

### III. Test-first (NON-NEGOTIABLE)
Tests are written first and seen failing, then the code is written to make them pass.
The build stays green at the end of every task.

### IV. Observable agents
Every agent tool call is recorded locally (`.agent-log/events.jsonl`) and visible in the
Agent Flight Recorder page.

### V. Simplicity
Demo-sized: no unnecessary abstractions, no cloud, no real data. When in doubt, pick the simplest
option and write the decision down in `plan.md`.

## Constraints

- Runs locally only. Fake data only. No production systems.
- .NET 11, C#, Blazor Server, EF Core + SQLite, MCP C# SDK over stdio, xUnit.

## Governance

This constitution overrides other practices. Changes require a human-approved spec.

**Version**: 1.0.0 | **Ratified**: 2026-11-26 | **Last Amended**: 2026-11-26
