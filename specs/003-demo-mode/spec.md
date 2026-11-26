# Feature Specification: Demo mode for the talk

**Feature Branch**: `main` (small commits, approved by the presenter)
**Created**: 2026-11-26
**Status**: Approved (2026-11-26)
**Input**: "Prepare the app so the 10-minute demo is fast, readable on a projector, and can't go wrong.
Don't change the domain or architecture."

## Goal

The presenter has a 10-minute slot with three demo moments (spec review, agent loop, live MCP draft)
and only one live step. The app must show each moment in one click, be legible from the back of a
meeting room, and be resettable and checkable in a minute before the talk.

Primary users:

- **Presenter**: clicks through the talk page, switches tabs with the keyboard, triggers the live step.
- **Audience**: reads the screen from a distance; must see "AI drafted" vs. "human published" instantly.

Not changed: domain model, publishing rules, MCP tool set (no publish/update/delete tools),
`InternalsVisibleTo`, database schema.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Talk Mode page (Priority: P1)

The presenter opens `/talk` and sees three large tabs: **1 · Spec**, **2 · Review**, **3 · Agent Loop**.

**Independent Test**: Open `/talk`, press 1/2/3, see the matching tab.

**Acceptance Scenarios**:

1. **Given** `specs/002-demo-feature/spec.md` exists, **When** the presenter opens tab 1, **Then** the spec is
   rendered from Markdown to HTML (headings, lists, tables, code).
2. **Given** `specs/002-demo-feature/review.md` exists, **When** tab 2 is open, **Then** the review is rendered,
   each finding under *Blockers*, *Major* and *Minor* carries a colored severity badge (blocker red, major
   orange, minor blue, with text, not color alone), and a summary at the top shows the counts per severity.
3. **Given** a Markdown file is missing, **When** its tab is opened, **Then** a clear German message names
   the missing file (e.g. "Datei noch nicht vorhanden: specs/002-demo-feature/review.md"), no error page.
4. **Given** focus is not in an input field, **When** the presenter presses `1`, `2` or `3`, **Then** the
   matching tab is shown. Clicking a tab does the same.
5. **Given** tab 3, **Then** it shows the Flight Recorder (US 2) inline as a compact view (same component:
   tiles plus the latest 15 events, same source switch) and a link **"Vollansicht öffnen"** to `/flight-recorder`.
7. **Given** the presenter refreshes the page, **Then** the active tab is kept (`/talk?tab=1|2|3`).
6. Font size is at least 1.25 rem for body text, contrast meets WCAG AA, and the page follows the OS
   light/dark setting (`prefers-color-scheme`). Dark mode applies app-wide.

---

### User Story 2 - Flight Recorder for the projector (Priority: P1)

**Independent Test**: Open `/flight-recorder` with `demo/recorded-run.jsonl` present; tiles and timeline show
that run. Switch to Live; events from `.agent-log/events.jsonl` appear.

**Acceptance Scenarios**:

1. **Given** the page opens, **Then** the source is **"Aufgezeichneter Lauf"** (`demo/recorded-run.jsonl`);
   a switch offers **"Live"** (`.agent-log/events.jsonl`).
2. **Given** a source, **Then** big tiles show: total tool calls, reads, edits, **"Shell / Tests"** (all shell
   calls, subtitle "davon n Testläufe"), duration
   (first to last event, `mm:ss` or `h:mm:ss`), and **"Rot → Grün"**: the number of test runs that failed and
   were later followed by a passing test run (each failing streak that turns green counts once).
3. **Given** events, **Then** a timeline (newest first) shows each tool call with a color per category
   (read, edit, bash/test, other, prompt) and a text label.
4. **Given** Live mode, **When** a new event arrives (polled every 2 s), **Then** it is highlighted briefly
   (3 s) and then looks like the others. The recorded run is static and never highlights.
5. **Given** the selected file is missing or empty, **Then** a German hint says which file and how it gets
   filled; unreadable lines are skipped and counted, as today.
6. The hook records the outcome of test runs: for `PostToolUse` of a `Bash` or `PowerShell` tool call whose
   command runs `dotnet test`, it adds `test_outcome` = `passed` / `failed`, detected from the `dotnet test`
   summary line in the tool response ("Passed!" / "Bestanden!" → passed, "Failed!" / "Fehler!" → failed;
   failed wins if both appear). It still never blocks or fails the agent; if the outcome can't be determined,
   the field is omitted.
7. The **"Rot → Grün"** count relies on `test_outcome`; events without it are not test results.

---

### User Story 3 - Report list shows the live MCP moment (Priority: P1)

**Independent Test**: With the list open, create a draft via MCP; it appears within ~2 s with a "KI-Entwurf"
badge and a highlight; publish it in the UI; the badge becomes "Veröffentlicht".

**Acceptance Scenarios**:

1. **Given** the list is open, **When** a report is added by another process (MCP), **Then** it appears within
   about 2 s without a reload (polling; no SignalR).
2. **Given** a report with `CreatedBy = ai` and `Status = Draft`, **Then** it shows a prominent
   **"KI-Entwurf"** badge.
3. **Given** a draft appears that was not in the list when the page was loaded, **Then** its row is highlighted
   for 5 s.
4. **Given** a draft (any creator), **When** the presenter clicks **"Veröffentlichen"**, **Then** a short
   inline confirmation appears (**"Wirklich veröffentlichen?"** – *Ja, veröffentlichen* / *Abbrechen*);
   on confirm it is published via `ReportPublisher` (unchanged rules), the badge changes to
   **"Veröffentlicht"** and the record shows **"veröffentlicht von: Mensch"**.
5. **Given** "veröffentlicht von: Mensch": there is no `PublishedBy` field; the label is derived from the
   domain rule that only humans can publish (web UI only). No schema change.
6. **Given** publishing races (already published in another tab), **Then** the existing German message is
   shown and nothing changes.
7. UI labels on the nav menu, list, detail page, `/talk` and the Flight Recorder are German
   (Berichte, Status, Erstellt von, Gruppierung, …).
   Enum values are shown with German labels (Mensch / KI, Entwurf / Veröffentlicht).

---

### User Story 4 - Reset and health check (Priority: P1)

**Acceptance Scenarios**:

1. **Given** any state, **When** `scripts/demo-reset.ps1` runs, **Then** it deletes the SQLite DB file (and its
   `-wal`/`-shm` files) so the next start of the web app or MCP server re-seeds it via `EnsureReady` (unchanged
   seed: 3 published human reports + 1 human draft, no AI drafts; no code change), empties
   `.agent-log/events.jsonl`, and leaves `demo/recorded-run.jsonl` untouched. It exits non-zero with a message
   if a step fails (e.g. DB file locked because the app is still running).
2. **Given** `scripts/demo-check.ps1` runs, **Then** it builds, runs tests, starts its own web app instance on a
   separate local port (`http://localhost:5299`, so an already running demo app on 7171 is not disturbed),
   checks HTTP 200 for `/talk`, `/flight-recorder` and `/reports`, starts the MCP server over stdio and checks
   that `tools/list` returns exactly the four known tools, stops both processes, and prints a ✅/❌ line per
   check. Exit code 0 only if all checks pass. It only reads; it never creates a draft.
3. Both scripts only touch localhost and files in the repo.
4. **MCP server does not lock the build output** (added 2026-11-26, re-approved). `.mcp.json` starts
   `scripts/mcp-server.ps1`, which copies `src/MiniReports.Mcp/bin/Debug/net11.0` into a temp folder, sets
   `MINIREPORTS_DB` to the repo DB, runs the server over stdio and deletes the copy on exit.
   **Given** a connected MCP server, **When** `dotnet build` or `dotnet test` runs, **Then** it succeeds.
   Test: an integration test starts the launcher, gets the four tools via `initialize` + `tools/list` over
   stdio, and checks that `MiniReports.Core.dll` in `bin` is not locked while it runs. Out of scope:
   auto-rebuild; without a build the launcher fails with a clear message.

---

### User Story 5 - Reliable MCP prompt (Priority: P2)

**Acceptance Scenarios**:

1. **Given** the prompt "Erstelle einen Bericht: Umsatz Q3 nach Region" (or "Create a report: revenue Q3 by
   region"), **Then** the tool descriptions make it clear that one `create_report_draft` call is enough,
   that "Q<n>" without a year means the most recent Q<n> that has already ended, that "Umsatz"/"revenue"
   means `status = Completed` (as in the seeded revenue reports), and how to set `from`/`to`
   (Q3 2026 → 2026-07-01 to 2026-09-30) and `grouping = Region`.
2. A test verifies that a `create_report_draft` call with those arguments stores exactly those filters,
   `Status = Completed`, `Grouping.Region`, `Draft`, `CreatedBy = ai`, and that the result covers only
   completed Q3 orders.
3. The single-call behaviour of the client model is checked manually once (it can't be unit-tested).

## Edge cases

- Review file with no findings in a severity → count 0, section still fine.
- Review headings not in the expected format → render as plain Markdown, counts show "–".
- Log with only prompts/no tool calls → tiles show 0, duration from prompt events.
- Test outcome `failed` with no later `passed` → not counted in "Rot → Grün".
- Report list polled while publishing → no duplicate rows, no lost confirmation state.

## Error handling

- Missing files → German hint on the page, never an exception page.
- Reset while app is running (DB locked) → script stops with a clear message, exit code ≠ 0.
- Check script → every failed check is listed red with the reason; started processes are always stopped.

## Security / permissions

- No new MCP tools; no change to who may publish. Publishing stays in the web UI via `ReportPublisher`.
- Rendering Markdown from repo files only (fixed paths, no user input); raw HTML in Markdown is disabled.
- `demo/recorded-run.jsonl` is sanitized: no absolute paths outside the repo, no secrets.

## Data impact

- No schema change, no seed change. Hook log lines gain an optional `test_outcome` field; old lines stay readable.
- New tracked files: `scripts/demo-reset.ps1`, `scripts/demo-check.ps1`. This feature only *reads*
  `demo/recorded-run.jsonl`.

## Test approach

- Unit tests (xUnit): review severity parser, Markdown rendering of the two files (missing file case),
  flight-recorder summary (counts, duration, red→green), hook `test_outcome` (existing hook test style),
  MCP filter mapping for Q3/Region, German label helpers.
- Manual / script: `demo-check.ps1` for HTTP and MCP `tools/list`; one manual MCP prompt run.

## Out of scope

- SignalR push, authentication, i18n framework (labels are plain German strings).
- Any change to domain rules, publishing, deleting, or the MCP tool set.
- Feature 002 (report comparison) itself; it has its own spec.
- Creating `demo/recorded-run.jsonl`, `demo/screenshots/` and `docs/demo-runbook.md` (parts 4 and 6 of the
  demo prep, done after this feature).

## Open questions

- None.

## Resolved questions (spec review, 2026-11-26)

- Seed keeps the human draft "Cancellations by category" → keep, seed unchanged.
- "Umsatz"/"revenue" → `Status = Completed`.
- "Q<n>" without a year → most recent Q<n> that has already ended.
- Test outcome detection → `dotnet test` summary line, Bash + PowerShell, omitted if unclear; one "Shell / Tests" tile.
- Reset → delete DB file(s); `EnsureReady` re-seeds on next start.
- Health check → own instance on `http://localhost:5299`, read-only.
- MCP server locked `bin` (found during T001) → launcher script, US 4.4, re-approved 2026-11-26.
- Minors (reviewer chose the proposals): compact tab 3 + link, tab in URL, highlight 3 s / 5 s,
  German + dark mode app-wide, parts 4/6 files moved to out of scope.
