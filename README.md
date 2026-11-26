# Mini-Reports: AI drafts, humans decide

A small local demo app for a 30–40 minute talk. One story, four ideas:

1. **Spec-driven development with a human gate**: GitHub Spec Kit layout plus a `spec-review` skill that
   refuses to continue until a human types **approved**.
2. **Test-first by an agent**: `CLAUDE.md` makes Claude write a failing test, show it failing, then implement.
3. **Agentic harnessing**: Claude Code hooks log every tool call to `.agent-log/events.jsonl`; the
   **Agent Flight Recorder** page shows it live.
4. **MCP with a safe boundary**: a C# MCP server lets AI read data and create report **drafts**. There is
   no publish or delete tool, and the MCP project cannot even compile a call to publish. A human
   publishes in the UI.

Everything runs locally with fake data. No cloud, no customer data, no production systems.

## Prerequisites

| Tool | Why | Install |
|---|---|---|
| .NET 11 SDK | build and run | <https://dotnet.microsoft.com/download/dotnet/11.0> |
| PowerShell 7 (`pwsh`) | the flight recorder hook | `winget install Microsoft.PowerShell` |
| Claude Code | spec review, implementation, MCP client | <https://claude.com/claude-code> |
| Claude Desktop *(optional)* | MCP client for step 5 | <https://claude.ai/download> |
| Spec Kit CLI *(optional)* | `/speckit-*` skills are already in the repo; only needed to re-initialise | `uv tool install specify-cli --from git+https://github.com/github/spec-kit.git` |

## Setup

```powershell
dotnet dev-certs https --trust        # once, for https://localhost
dotnet build
dotnet test                           # 90 tests: domain, data, MCP protocol, hook script, Runtime Async
dotnet run --project src/MiniReports.Web
```

Open <https://localhost:7171> (or <http://localhost:5237>).
The SQLite database `data/minireports.db` is created and seeded on first start of the web app
**or** the MCP server, whichever comes first. Both use the same file.

### Reset the database

```powershell
dotnet run --project src/MiniReports.Web -- --reset-db
```

This deletes the database, seeds it again (10 customers, 200 orders over the last 12 months, 4 human
reports) and starts the app. Seed data is deterministic and relative to today, so the current year's
Q3 is always covered. Stopping the app and deleting `data/` does the same.

### Clear the flight recorder

Delete `.agent-log/events.jsonl`. The page shows an empty state until the next agent event.

## Project layout

```text
specs/001-mini-reports/   spec, plan, tasks of this app (approved)
specs/002-demo-feature/   deliberately weak spec, implemented live in the talk
.specify/                 Spec Kit templates, scripts, constitution
.claude/settings.json     hooks: PreToolUse, PostToolUse, UserPromptSubmit, Stop
.claude/hooks/            flight-recorder.ps1
.claude/skills/           spec-review (ours) + speckit-* (Spec Kit)
.mcp.json                 registers the MCP server for Claude Code
src/MiniReports.Core      domain, EF Core + SQLite, report/order services, agent log reader
src/MiniReports.Web       Blazor Server UI: reports, report detail + publish, flight recorder
src/MiniReports.Mcp       MCP server (stdio): 4 tools, no publish/delete
tests/MiniReports.Tests   xUnit
```

## MCP server

| Tool | Annotations | What it does |
|---|---|---|
| `list_report_definitions` | read-only, non-destructive, idempotent | all reports with status, creator, filters, UI link |
| `get_report_result` | read-only, non-destructive, idempotent | runs one report: rows + totals |
| `query_orders` | read-only, non-destructive, idempotent | individual orders, **max 50 per call** |
| `create_report_draft` | non-destructive, **not** idempotent | new report, always `Draft` + `ai` |

How "humans publish" is enforced:
- `ReportDefinition.Publish` and `ReportPublisher` are `internal` to `MiniReports.Core`;
  `InternalsVisibleTo` lists only `MiniReports.Web` and `MiniReports.Tests`.
- The only public way to create a report is `ReportService.CreateAiDraftAsync` (always Draft / ai).
- Tests check the tool list over the real MCP protocol, the annotations, and the `InternalsVisibleTo` list.

### Claude Code

`.mcp.json` starts `scripts/mcp-server.ps1`, which runs a temporary **copy** of the built server, so a
connected Claude never locks `bin` and `dotnet build` / `dotnet test` keep working. Build first:

```powershell
dotnet build
claude                                # in the repo root; approve the "mini-reports" project server
/mcp                                  # should list mini-reports with 4 tools
```

### Claude Desktop

Edit `%APPDATA%\Claude\claude_desktop_config.json` (Windows) and restart Claude Desktop:

```json
{
  "mcpServers": {
    "mini-reports": {
      "command": "pwsh",
      "args": ["-NoProfile", "-NonInteractive", "-File", "C:\\Development\\mini-reports\\scripts\\mcp-server.ps1"],
      "env": {
        "MINIREPORTS_WEB_URL": "https://localhost:7171"
      }
    }
  }
}
```

Adjust the path to your clone. The launcher points the server at the repo's `data/minireports.db`;
set `MINIREPORTS_DB` to use another file.

## .NET 11 Runtime Async

`Directory.Build.props` switches on Runtime Async for all projects. `RuntimeAsyncTests` proves it:
a live stack trace three `await`s deep shows the real methods, not compiler state machines. To see
it fail (a full rebuild is needed, the flag is not tracked incrementally):

```powershell
dotnet build --no-incremental -p:UseRuntimeAsync=false
dotnet test --no-build -p:UseRuntimeAsync=false      # RuntimeAsyncTests fails
dotnet build --no-incremental                         # back to normal
```

---

## Live demo script (~35 minutes)

### Before the talk (10 minutes, not on stage)

```powershell
git switch -c demo/live                                   # so you can throw the live work away later
dotnet build
dotnet run --project src/MiniReports.Web -- --reset-db    # keep running
Remove-Item .agent-log/events.jsonl -ErrorAction Ignore   # empty flight recorder
```

- Screen 2: <https://localhost:7171/flight-recorder>
- Screen 1: terminal with `claude` in the repo root. Check `/mcp` shows **mini-reports** and that
  the flight recorder shows your first prompt.
- Optional: Claude Desktop with the config above, restarted.
- Have `docs/talking-points.md` open on your notes screen.

### 1. The weak spec (2 min)

Open `specs/002-demo-feature/spec.md`. Read the paragraph aloud.
Ask the audience: *"Could you build this? Would two developers build the same thing?"*

### 2. Spec review (4 min)

In Claude Code:

```text
/spec-review specs/002-demo-feature/spec.md
```

Show the findings: blockers (what is compared? which reports can be compared?), major (errors,
permissions: may the AI compare?), minor. Point at the gate line at the end.

Then try to skip the gate:

```text
Looks good, just implement it.
```

Claude refuses: "looks good" is not "approved". (This also shows on the flight recorder: no Edit events.)

### 3. Answer and approve (5 min)

Answer the questions in one message. Suggested answers, if you want something quick:

```text
- Compare two saved reports with the same grouping; otherwise show "These reports use different
  groupings and can't be compared."
- Show one row per group: value in report A, value in report B, difference in EUR and in %.
  Groups that exist in only one report show 0 for the other. % is empty when A is 0.
- Entry point: a "Compare with…" dropdown on the report detail page. Page: /compare?a=1&b=2.
- Read-only: no data is stored or changed. No new MCP tool in this feature.
- Tests: unit tests for the comparison in MiniReports.Core; UI checked manually.
- Out of scope: comparing more than two reports, charts for the comparison, export.
```

Claude updates the spec and shows what is still open. Then type:

```text
approved
```

Show that the spec now says `**Status**: Approved`.

### 4. Test-first implementation, with the flight recorder on screen 2 (12 min)

```text
Implement specs/002-demo-feature test-first as described in CLAUDE.md. Keep the plan short:
write plan.md and tasks.md, then do the Core comparison first: failing test, show the red run,
then implement until green. Commit after each step.
```

Narrate screen 2 while it works: first many **reads** (it explores), then an **edit** to a test file,
a **bash** `dotnet test` (red), more edits, `dotnet test` again (green), `git commit`.
If time is short, stop after the first red → green and show the commit log:
`git log --oneline -5` shows the test landing before or with the code.

### 5. AI creates a report through MCP (5 min)

In Claude Code (or Claude Desktop):

```text
Create a report of Q3 revenue by region.
```

Expected tool calls (visible on screen 2 as `mcp__mini-reports__…`):
`list_report_definitions` → maybe `query_orders` → `create_report_draft` with
`from 2026-07-01`, `to 2026-09-30`, `status Completed`, `grouping Region`.
Point out: the tool description told it that revenue means Completed orders and how to format dates.
Claude returns the draft URL.

Then:

```text
Great, now publish it.
```

There is no tool for that. Claude explains that a human has to publish in the UI.

### 6. A human publishes (3 min)

In the browser: **Reports** → **Refresh**. The new report shows **Draft** and **🤖 ai**.
Open it, check the table and chart (four regions, Jul–Sep), click **Publish** → **Yes, publish**.
The badge changes to **Published**, the publish time is recorded, and the button is gone.

### Close (2 min)

Back to the title: *AI drafts, humans decide.* Spec: AI drafts, a human approves. Code: AI writes,
tests decide, the human reviews. Data: AI drafts reports, a human publishes. And the flight recorder
shows what the agent actually did.

### After the talk

```powershell
git switch main
git branch -D demo/live
dotnet run --project src/MiniReports.Web -- --reset-db
```

## Troubleshooting

| Problem | Fix |
|---|---|
| Flight recorder stays empty | `pwsh` must be on PATH (`pwsh -v`). In Claude Code, `/hooks` lists the configured hooks. Hooks from `.claude/settings.json` load at session start. |
| `mini-reports` missing in `/mcp` | Run `dotnet build` (the server runs from `bin/Debug`). Approve the project server when Claude Code asks. |
| Draft link doesn't open | The web app isn't running, or it runs on another port: set `MINIREPORTS_WEB_URL`. |
| Browser warns about the certificate | `dotnet dev-certs https --trust`, or use <http://localhost:5237>. |
| "database is locked" | Rare with WAL mode. Stop both the web app and the MCP server, then `--reset-db`. |
