# Implementation Plan: Demo mode for the talk

**Spec**: [spec.md](./spec.md) (Approved 2026-11-26)

## Approach

Small additions next to the existing code. No new projects, no domain or schema change.

| Concern | Where | Decision |
|---|---|---|
| Test outcome in the log | `.claude/hooks/flight-recorder.ps1` | Optional `test_outcome` on `PostToolUse` of Bash/PowerShell when the command contains `dotnet test`; detected from the summary line in `tool_response` (stdout/stderr/output, or the whole response as text). |
| Run summary (tiles) | `MiniReports.Core/AgentLog/AgentEventReader.cs` | `AgentEvent` gets `TestOutcome`; `AgentLogSnapshot` gets `Summary` (calls, reads, edits, shell, test runs, duration, red→green). Pure function, unit-tested. |
| Recorded run path | `MiniReports.Core/Data/RepoPaths.cs` | `RecordedRunFile()` → `demo/recorded-run.jsonl`. |
| Markdown | `MiniReports.Web/Talk/TalkDocuments.cs` | **Markdig** (server-side, NuGet), `DisableHtml()`. The review renderer walks the Markdig AST: top-level list items under `### Blockers` / `### Major` / `### Minor` get a class and a text badge; counts come from the same walk. |
| German labels | `MiniReports.Web/Labels.cs` | Plain static switch expressions (Entwurf/Veröffentlicht, KI/Mensch, groupings). |
| Talk page | `Components/Pages/Talk.razor` | `[SupplyParameterFromQuery] tab`; tabs are links to `talk?tab=N`. Keys 1/2/3: ~10 lines in `wwwroot/talk.js` that click the matching tab link (no interop, no library). |
| Flight Recorder | `Components/AgentRunView.razor` + page | Shared component (`Compact` parameter) used by `/flight-recorder` and tab 3. Source switch = two buttons. New rows: `@key` + CSS animation class (3 s) only in Live mode after the first load. |
| Report list | `Components/Pages/Reports.razor` | `PeriodicTimer` 2 s (same pattern as Flight Recorder). Rows keyed by id; AI drafts not in the initial id set get a 5 s highlight animation. Inline confirm per row, publish via `ReportPublisher`. |
| Dark mode | `App.razor` | Bootstrap 5.3 color modes: tiny inline script sets `data-bs-theme` from `prefers-color-scheme`. |
| MCP prompt | `MiniReports.Mcp/ReportTools.cs`, `ToolModels.cs` | Sharpen descriptions (one call is enough, Q<n> rule, revenue = Completed). Test via the real MCP client in `McpToolTests`. |
| Scripts | `scripts/demo-reset.ps1`, `scripts/demo-check.ps1` | Reset deletes `data/minireports.db*` and truncates the log. Check runs the web app on `http://localhost:5299` (`--urls`), and the MCP server via the SDK-less JSON-RPC handshake over stdio. |

Tests reference `MiniReports.Web` (new project reference) for `TalkDocuments` and `Labels`.

## Risks

- Markdig needs a NuGet restore (network once).
- Blazor CSS animations replay only for newly created elements; `@key` makes that reliable.
