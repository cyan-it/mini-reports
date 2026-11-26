# Tasks: Demo mode for the talk

**Input**: [spec.md](./spec.md), [plan.md](./plan.md)
**Tests**: Mandatory (test-first, see `CLAUDE.md`).

## Phase 1: Flight Recorder data (US2)

- [x] T001 [US2] Tests: hook writes `test_outcome` passed/failed for `dotnet test` (Bash + PowerShell), omits it otherwise
- [x] T002 [US2] Implementation: hook script
- [x] T003 [US2] Tests: run summary (counts, shell/test runs, duration, red→green), `RepoPaths.RecordedRunFile`
- [x] T004 [US2] Implementation: `AgentEventReader` summary, `RepoPaths`

## Phase 2: Talk documents and labels (US1, US3)

- [x] T005 [US1] Tests: Markdown rendering, missing file, raw HTML escaped, review badges + counts, unknown format → no counts
- [x] T006 [US1] Implementation: `TalkDocuments` with Markdig
- [x] T007 [US3] Tests: German labels (status, creator, AI draft, grouping, published by)
- [x] T008 [US3] Implementation: `Labels`

## Phase 3: UI (US1–US3, manual check)

- [x] T009 [US2] Flight Recorder: source switch, tiles, colored timeline, live highlight, German
- [x] T010 [US1] `/talk` with tabs, keys 1/2/3, `?tab=`, projector CSS, dark mode
- [x] T011 [US3] Report list: 2 s polling, KI-Entwurf badge, 5 s highlight, inline publish; detail page German + "veröffentlicht von: Mensch"

## Phase 4: MCP prompt (US5)

- [x] T012 [US5] Tests: Q3/Region/Completed draft via real MCP client; descriptions mention the Q<n> and revenue rules
- [x] T013 [US5] Implementation: tool descriptions

## Phase 5: Scripts (US4)

- [x] T014 [US4] `scripts/demo-reset.ps1`
- [x] T016 [US4] Tests + implementation: `scripts/mcp-server.ps1` launcher, `.mcp.json`
- [x] T015 [US4] `scripts/demo-check.ps1`, run it, all green
