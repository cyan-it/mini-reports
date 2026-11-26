# Tasks: Mini-Reports baseline

**Input**: [spec.md](./spec.md), [plan.md](./plan.md)
**Tests**: Mandatory (test-first, see `CLAUDE.md`). Every "Tests" task is done and seen failing
before its "Implementation" task.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: can run in parallel (different files, no dependencies)
- **[Story]**: user story from spec.md (US1–US6)

## Phase 1: Setup

- [x] T001 Project rules: `CLAUDE.md`, `.specify/memory/constitution.md`, `.gitignore`, `global.json`, `Directory.Build.props`
- [x] T002 Solution `MiniReports.slnx` with `src/MiniReports.Core`, `src/MiniReports.Web`, `src/MiniReports.Mcp`, `tests/MiniReports.Tests`; build green

## Phase 2: Foundational

- [x] T003 Tests: Runtime Async stack-trace test in `tests/MiniReports.Tests/RuntimeAsyncTests.cs` (show it red with `UseRuntimeAsync=false`, green with the default)
- [x] T004 Tests: `ReportDefinition` rules in `tests/MiniReports.Tests/ReportDefinitionTests.cs` (new AI draft is Draft/ai, publish sets timestamp, publishing twice throws, `Publish` not public)
- [x] T005 Implementation: domain types in `src/MiniReports.Core/Domain/`
- [x] T006 Tests: `DatabasePath` and `Seeder` in `tests/MiniReports.Tests/SeederTests.cs`
- [x] T007 Implementation: `MiniReportsDbContext`, `DatabasePath`, `Seeder`, `Database.EnsureReady/Reset` in `src/MiniReports.Core/Data/`

## Phase 3: US1 + US2 – browse reports, view results (P1)

- [x] T008 [US1][US2] Tests: `ReportService` list order, get/not found, filters (each dimension, open-ended dates), grouping (month order, amount order), totals, empty result
- [x] T009 [US1][US2] Implementation: `src/MiniReports.Core/Reports/ReportService.cs`

## Phase 4: US3 – publish a draft (P1)

- [x] T010 [US3] Tests: `ReportPublisher` publishes drafts, rejects published, unknown id; type is not public
- [x] T011 [US3] Implementation: `src/MiniReports.Core/Reports/ReportPublisher.cs` (internal, `InternalsVisibleTo` Web + Tests only)
- [x] T012 [US1][US2][US3] UI: report list, report detail with table + SVG bar chart, two-step Publish, `--reset-db` (manual check)

## Phase 5: US4 – AI drafts via MCP (P1)

- [x] T013 [US4] Tests: `OrderQueryService` limit/total/truncated; `ReportService.CreateAiDraft` validation
- [x] T014 [US4] Implementation: `OrderQueryService`, `CreateAiDraft`
- [x] T015 [US4] Tests: MCP tools – exactly four tools, annotations, every parameter described, behaviour, errors, Mcp assembly cannot see publish
- [x] T016 [US4] Implementation: `src/MiniReports.Mcp` (Program + `ReportTools`), `.mcp.json`

## Phase 6: US5 – Agent Flight Recorder (P2)

- [x] T017 [US5] Tests: `AgentEventReader` parse, skip malformed, newest first, latest N, counters/buckets
- [x] T018 [US5] Implementation: `src/MiniReports.Core/AgentLog/AgentEventReader.cs`
- [x] T019 [US5] Tests: hook script via `pwsh` (valid payloads, garbage input, truncation, exit 0)
- [x] T020 [US5] Implementation: `.claude/hooks/flight-recorder.ps1`, hooks in `.claude/settings.json`
- [x] T021 [US5] UI: Flight Recorder page with 2 s polling and counters (manual check)

## Phase 7: US6 – spec-driven gate (P2)

- [x] T022 [P] [US6] `.claude/skills/spec-review/SKILL.md`
- [x] T023 [P] [US6] `specs/002-demo-feature/spec.md` (weak on purpose, not implemented)

## Phase 8: Polish

- [x] T024 `README.md` (setup, reset, Claude Desktop config, live demo script)
- [x] T025 `docs/talking-points.md`
- [x] T026 End-to-end check: clean build, all tests, web app starts, MCP server answers `tools/list` over stdio

## Dependencies

- Phase 1 → Phase 2 → everything else.
- US3 and US4 depend on T009 (`ReportService`). US5 and US6 are independent of the app code.
- Within each pair, the Tests task comes first and must be seen failing.
