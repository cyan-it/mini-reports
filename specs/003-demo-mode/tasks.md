# Tasks: Demo mode for the talk

**Input**: [spec.md](./spec.md), [plan.md](./plan.md)
**Tests**: Mandatory (test-first, see `CLAUDE.md`).

## Phase 1: Flight Recorder data (US2)

- [ ] T001 [US2] Tests: hook writes `test_outcome` passed/failed for `dotnet test` (Bash + PowerShell), omits it otherwise
- [ ] T002 [US2] Implementation: hook script
- [ ] T003 [US2] Tests: run summary (counts, shell/test runs, duration, red→green), `RepoPaths.RecordedRunFile`
- [ ] T004 [US2] Implementation: `AgentEventReader` summary, `RepoPaths`

## Phase 2: Talk documents and labels (US1, US3)

- [ ] T005 [US1] Tests: Markdown rendering, missing file, raw HTML escaped, review badges + counts, unknown format → no counts
- [ ] T006 [US1] Implementation: `TalkDocuments` with Markdig
- [ ] T007 [US3] Tests: German labels (status, creator, AI draft, grouping, published by)
- [ ] T008 [US3] Implementation: `Labels`

## Phase 3: UI (US1–US3, manual check)

- [ ] T009 [US2] Flight Recorder: source switch, tiles, colored timeline, live highlight, German
- [ ] T010 [US1] `/talk` with tabs, keys 1/2/3, `?tab=`, projector CSS, dark mode
- [ ] T011 [US3] Report list: 2 s polling, KI-Entwurf badge, 5 s highlight, inline publish; detail page German + "veröffentlicht von: Mensch"

## Phase 4: MCP prompt (US5)

- [ ] T012 [US5] Tests: Q3/Region/Completed draft via real MCP client; descriptions mention the Q<n> and revenue rules
- [ ] T013 [US5] Implementation: tool descriptions

## Phase 5: Scripts (US4)

- [ ] T014 [US4] `scripts/demo-reset.ps1`
- [ ] T016 [US4] Tests + implementation: `scripts/mcp-server.ps1` launcher, `.mcp.json`
- [ ] T015 [US4] `scripts/demo-check.ps1`, run it, all green
