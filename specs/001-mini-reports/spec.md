# Feature Specification: Mini-Reports baseline

**Feature Branch**: `001-mini-reports`
**Created**: 2026-11-26
**Status**: Approved (2026-11-26)
**Input**: "Build a small local demo app called Mini-Reports for the talk *AI drafts, humans decide*.
AI may create report drafts; only a human may publish them. Every agent tool call is visible."

## Goal

Give a presenter a small, believable reporting app that shows, in one story, how AI can do real work
(drafting reports, writing code) while a human keeps the decisions that matter (approving specs,
publishing reports). Everything runs on one laptop with fake data.

Primary users:

- **Report reader / publisher (human)**: browses reports, inspects results, publishes drafts.
- **AI assistant (via MCP)**: reads reports and orders, proposes new reports as drafts.
- **Presenter**: watches what the coding agent does in real time.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Browse reports and see who made them (Priority: P1)

A human opens the app and sees all report definitions with their status (Draft / Published) and who
created them (human / ai).

**Why this priority**: Everything else in the demo builds on seeing reports and their provenance.

**Independent Test**: Start the app on a freshly seeded database; the list shows the seeded reports
with correct badges.

**Acceptance Scenarios**:

1. **Given** a freshly seeded database, **When** the user opens the report list, **Then** every report
   is shown with name, status badge, creator badge and creation date, newest first.
2. **Given** a report created by the AI, **When** it appears in the list, **Then** it is visibly marked
   as `ai` and `Draft`.

---

### User Story 2 - View a report result (Priority: P1)

A human opens a report and sees the aggregated result as a table and a simple bar chart, plus the
filters and grouping the report uses.

**Why this priority**: A draft is only useful if the human can judge it before publishing.

**Independent Test**: Open a seeded report; table totals match a manual sum over the seeded orders.

**Acceptance Scenarios**:

1. **Given** a report grouped by region for a date range, **When** the user opens it, **Then** the table
   shows one row per region with order count and total amount, plus a grand total row, and the chart
   shows one bar per row.
2. **Given** a report whose filters match no orders, **When** the user opens it, **Then** a clear
   "No orders match these filters" message is shown instead of an empty table and chart.
3. **Given** a report id that does not exist, **When** the user navigates to it, **Then** a "Report not
   found" message with a link back to the list is shown.

---

### User Story 3 - Publish a draft (human only) (Priority: P1)

A human reviews a draft and publishes it. Publishing is a deliberate, two-step action in the UI.

**Why this priority**: This is the core message of the talk: AI drafts, humans decide.

**Independent Test**: Create a draft, publish it from the UI, reload; status is Published.

**Acceptance Scenarios**:

1. **Given** a draft report, **When** the user clicks **Publish** and confirms, **Then** the report status
   becomes Published, the publish time is recorded and the button disappears.
2. **Given** a draft report, **When** the user clicks **Publish** and cancels, **Then** nothing changes.
3. **Given** a published report, **When** the user opens it, **Then** no Publish button is shown.
4. **Given** a published report, **When** a publish is attempted anyway (e.g. two browser tabs), **Then**
   the operation is rejected with a message and the report stays unchanged.

---

### User Story 4 - AI explores data and creates a draft via MCP (Priority: P1)

A user asks an AI assistant (Claude Code or Claude Desktop), e.g. "Create a report of Q3 revenue by
region". The assistant uses the Mini-Reports MCP server to look at existing reports and orders, then
creates a new report definition. The new report is always a Draft created by `ai`.

**Why this priority**: Demonstrates the safe boundary: the AI can act, but only up to "draft".

**Independent Test**: Call the draft tool directly; the stored report has Status=Draft, CreatedBy=ai,
and appears in the UI list.

**Acceptance Scenarios**:

1. **Given** the MCP server is connected, **When** the assistant lists its tools, **Then** it sees exactly
   four tools: list report definitions, get report result, query orders, create report draft. Each has
   a clear description, documented parameters and read-only / non-destructive annotations.
2. **Given** valid name, filters and grouping, **When** the assistant creates a draft, **Then** it is
   stored as Draft / ai and the tool returns the new id and the URL of the report in the UI.
3. **Given** invalid input (unknown region, unknown grouping, start date after end date, empty name),
   **When** the assistant creates a draft, **Then** nothing is stored and the tool returns an error
   that names the problem and lists the valid values.
4. **Given** a broad order query, **When** the assistant queries orders, **Then** at most 50 rows are
   returned together with the total match count and a "truncated" flag.
5. **Given** the assistant is asked to publish or delete a report, **When** it looks for a way to do so,
   **Then** no such tool exists, and it can only point the user to the UI.

---

### User Story 5 - Agent Flight Recorder (Priority: P2)

While a coding agent works in the repo, the presenter shows a page that lists every agent event
(prompt submitted, tool about to run, tool finished, agent stopped) live, with simple counters.

**Why this priority**: Makes agent behaviour observable; strong demo value, but the app works without it.

**Independent Test**: Append lines to the event log file; the page shows them within a few seconds
without a manual reload.

**Acceptance Scenarios**:

1. **Given** the agent runs tools, **When** each hook fires, **Then** one line per event is appended to
   the event log with timestamp, event name, tool name, short input summary and session id.
2. **Given** the page is open, **When** new events are appended, **Then** they appear at the top of the
   timeline within ~2 seconds, without reloading.
3. **Given** events exist, **When** the page renders, **Then** it shows counts of tool calls per tool and
   a split of edits vs reads vs bash vs other.
4. **Given** the log file does not exist yet, **When** the page opens, **Then** it shows "No agent events
   recorded yet" and the expected file path.
5. **Given** a malformed line in the log, **When** the page reads the file, **Then** the line is skipped
   and the rest is shown.

---

### User Story 6 - Spec-driven workflow with a human gate (Priority: P2)

A developer writes a feature spec, runs the `spec-review` skill, gets findings with severities and
questions, answers them, and only after typing "approved" may the agent proceed to plan/implement.

**Why this priority**: Process part of the demo; independent of the running app.

**Independent Test**: Run the skill on `specs/002-demo-feature/spec.md`; it reports blockers and refuses
to implement until "approved" is given.

**Acceptance Scenarios**:

1. **Given** the weak demo spec, **When** the skill runs, **Then** it reports findings grouped as
   blocker / major / minor, each with a concrete question.
2. **Given** findings were reported, **When** the human asks to implement without saying "approved",
   **Then** the agent declines and restates what is still open.
3. **Given** the human answers "approved", **When** asked to implement, **Then** the agent proceeds
   (plan, tasks, test-first implementation).

### Edge Cases

- Report filters with no matching orders → explicit empty state, totals are 0.
- Date range given only on one side (only start, or only end) → open-ended range.
- Grouping by month across a year boundary → months sorted chronologically, labelled `YYYY-MM`.
- Two processes (web app and MCP server) use the database at the same time → both work; a draft
  created via MCP appears in the UI on next page load.
- Very long names/descriptions from the AI → rejected with a length error (name ≤ 100, description ≤ 500).
- Publish clicked twice / in two tabs → second attempt is rejected, no error page.
- Event log grows large → the page only shows the latest 200 events; counters cover the whole file.
- Hook payloads with huge inputs (e.g. a full file in a Write) → summary truncated to 200 characters.
- Hook script throws or `pwsh` is slow → the agent is never blocked; the event is simply lost.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: The system MUST seed ~10 fake customers and ~200 fake orders spread over the last
  12 months, with amount, status, region and product category. Seeding MUST be deterministic for a
  given anchor date.
- **FR-002**: The system MUST seed a handful of report definitions created by `human` (mostly
  Published, at least one Draft) so the list is not empty.
- **FR-003**: A report definition MUST have: name, description, filters (optional date range, optional
  region, optional category, optional status), grouping (region, category, status, month or customer),
  status (Draft | Published), creator (human | ai), created time, and publish time (when published).
- **FR-004**: A report result MUST aggregate matching orders per group: order count and total amount,
  plus a grand total.
- **FR-005**: The UI MUST provide a report list, a report detail page (table + bar chart) and an
  Agent Flight Recorder page.
- **FR-006**: The Publish action MUST only be offered for drafts and MUST require confirmation.
- **FR-007**: Publishing MUST only be possible from the web UI. The domain layer MUST NOT expose a
  publish operation to the MCP server, and there MUST be no delete operation at all.
- **FR-008**: Reports created through MCP MUST always be stored as Draft with creator `ai`,
  regardless of any input.
- **FR-009**: The MCP server MUST expose exactly: `list_report_definitions`, `get_report_result`,
  `query_orders`, `create_report_draft`, each with a rich description, described parameters and
  explicit annotations (read-only tools: read-only + non-destructive; draft tool: non-destructive +
  non-idempotent).
- **FR-010**: `query_orders` MUST return at most 50 rows and report the total match count.
- **FR-011**: The web app and the MCP server MUST share one local SQLite database file.
- **FR-012**: The repo MUST configure Claude Code hooks for PreToolUse, PostToolUse, UserPromptSubmit
  and Stop that append one JSON line per event to `.agent-log/events.jsonl`. The hook MUST always
  exit successfully and finish quickly.
- **FR-013**: The repo MUST contain a `spec-review` skill that reviews a spec against a fixed checklist,
  outputs severity-ranked findings with questions, and refuses to proceed to implementation until the
  human explicitly answers "approved".
- **FR-014**: The repo MUST contain `specs/002-demo-feature/spec.md` with a deliberately weak
  one-paragraph feature request that is NOT implemented.
- **FR-015**: The database MUST be resettable to the seeded state with one documented command.

### Key Entities

- **Customer**: fake company; name, region. ~10 records.
- **Order**: belongs to a customer; order date, amount (EUR), status (Open | Completed | Cancelled),
  region (North | South | East | West), category (Hardware | Software | Services | Training).
- **ReportDefinition**: name, description, filters, grouping, status, creator, timestamps.
- **ReportStatus**: Draft | Published. Only transition: Draft → Published.
- **Creator** (`CreatedBy`): human | ai.
- **Agent event**: one line in the event log; timestamp, hook event name, tool name, input summary,
  session id.

## Error Handling

| Situation | Behaviour |
|---|---|
| Invalid MCP tool input | No data change; tool returns an error result naming the field and listing valid values |
| Unknown report id (UI or MCP) | UI: "Report not found" page; MCP: error result "Report N not found" |
| Publish on a non-draft | Rejected in the domain; UI shows an inline message, report unchanged |
| Database file missing | Created and seeded automatically on first start of web app or MCP server |
| Event log missing / malformed lines | Empty state / line skipped |
| Hook script failure | Swallowed; exit code 0; agent continues |

## Security & Permissions

- Local demo only: the web app binds to localhost, the MCP server uses stdio (no network port).
- There is no login. Anyone with access to the UI acts as "the human". This is acceptable for the demo
  and explicitly out of scope to change.
- The AI's permissions are limited by **capability, not by policy**: the MCP server has no publish or
  delete tool, and the code it is built from cannot call the publish operation.
- `query_orders` is capped at 50 rows to limit how much data an AI can pull in one call.
- The event log may contain fragments of prompts and commands. It stays local and is git-ignored.
- No real customer data: all names and amounts are generated.

## Data Impact

- New local SQLite file (`data/minireports.db`), git-ignored, created on demand.
- AI can only **insert** report definitions (as drafts). It cannot update or delete anything.
- Humans can only change a report's status from Draft to Published. No deletes.
- New local log file `.agent-log/events.jsonl`, append-only, git-ignored.

## Test Approach

- Test-first: each behaviour gets a failing xUnit test before implementation; commits show tests
  landing before or together with the code.
- Domain/service tests against a real SQLite in-memory database: seeding, filtering, aggregation,
  draft creation rules, publish rules.
- MCP tests: call tool methods directly; verify the tool list (names, annotations, no publish/delete)
  via reflection; verify input validation errors and the row limit.
- Architecture test: the MCP assembly cannot reach the publish operation.
- Flight recorder: unit tests for parsing the event log and computing counters. The PowerShell hook
  is tested by piping sample JSON into it when `pwsh` is available (skipped otherwise).
- UI is verified manually through the demo script (no browser automation, to keep it small).

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: `dotnet build` and `dotnet test` succeed on a clean clone with only the .NET 11 SDK installed.
- **SC-002**: From a fresh clone, the presenter can reach a running UI with seeded data in under 2 minutes
  by following the README.
- **SC-003**: The prompt "Create a report of Q3 revenue by region" results in a new ai/Draft report
  visible in the UI, without the presenter touching the database.
- **SC-004**: New agent events appear on the Flight Recorder page within ~2 seconds.
- **SC-005**: The whole live demo script fits into 30–40 minutes.

## Out of Scope

- Authentication, users, roles, audit trail beyond `CreatedBy` and publish time.
- Editing or deleting reports; unpublishing.
- Creating reports manually in the UI (seeded human reports are enough for the story).
- The report comparison feature in `specs/002-demo-feature/` (implemented live during the talk).
- Export (CSV/PDF), scheduling, e-mail.
- Database migrations (the schema is created on start; reset = recreate).
- Browser/UI automation tests.
- Any cloud deployment or connection to real systems.

## Assumptions

- Single presenter on one Windows laptop with the .NET 11 SDK and PowerShell 7 (`pwsh`) installed.
- "Q3" means calendar Q3 (1 Jul – 30 Sep) of the current year; the seed data always covers it.
- Seed data is generated relative to the day the database is (re)created.

## Open Questions

None open. Resolved during review (2026-11-26):

1. PowerShell 7 is required for the hooks → installed (7.7.0 via winget).
2. Spec Kit → the real `specify` CLI is installed and initialised (Claude integration, PowerShell scripts).
3. "Q3" = calendar Q3 → yes (see Assumptions).
4. Log the prompt text on UserPromptSubmit → yes, truncated to 200 characters, local and git-ignored.
5. Target framework → .NET 11 with Runtime Async enabled (added by the reviewer).
