# Tasks: Autopilot demo

**Input**: [spec.md](./spec.md), [plan.md](./plan.md)
**Tests**: Mandatory (test-first, see `CLAUDE.md`).

## Phase 1: Pure logic (US1, US2)

- [x] T001 Project `tools/MiniReports.Autopilot`, solution and test reference
- [x] T002 Tests + implementation: `AutopilotOptions` (url, speed range, check), `Pacing`, `Scenes` (order, lengths, ~4 min)
- [x] T003 Tests + implementation: `DraftRequest` (most recent ended Q3, Completed, Region), sent through the real MCP tool

## Phase 2: Browser (US2, US3, manual check)

- [x] T004 `effects.js`: overlay, cursor, ripple, caption, title card, spotlight, marker, pulse, count-up, chat panel, confetti, end screen, keys
- [x] T005 `Director` + scenes 1–5 + end screen, skip-on-failure, publish wait on this run's draft only
- [x] T006 `scripts/demo-autopilot.ps1`, one full manual run

## Phase 3: Stage readiness (US3)

- [x] T007 `demo-check.ps1`: autopilot browser check, run it, all green
- [x] T008 `docs/demo-runbook.md`: German section "Autopilot"
