# Mini-Reports – project rules for Claude

Demo app for the talk "AI drafts, humans decide". .NET 11 (Runtime Async on), Blazor Server,
EF Core + SQLite, MCP server (stdio), xUnit.

## Workflow (non-negotiable)

1. **Spec first.** Every feature lives in `specs/NNN-feature/` (`spec.md`, `plan.md`, `tasks.md`).
2. **Human gate.** Before planning or implementing a feature, its spec must be reviewed with the
   `spec-review` skill and the human must have answered exactly **"approved"**. The spec then says
   `**Status**: Approved`. If not: do not run `/speckit-plan`, `/speckit-tasks`, `/speckit-implement`
   and do not write code for it. Say what is still open instead.
3. **Test-first.** For each behaviour:
   1. write the test,
   2. run `dotnet test` and **show the failing output**,
   3. implement the smallest change that makes it pass,
   4. run `dotnet test` again and show it green.
4. **Keep the build green.** Never end a task with a failing build or failing tests.
5. **Small commits.** One commit per task step. Tests land before or together with the code they cover.
   Message style: `test: ...`, `feat: ...`, `docs: ...`, `chore: ...`.

## Domain rules

- AI may only create reports as **Draft** with `CreatedBy = ai` (`ReportService.CreateAiDraft`).
- Publishing is only possible from the web UI. `ReportPublisher` and `ReportDefinition.Publish` are
  `internal` to `MiniReports.Core`, visible to `MiniReports.Web` and `MiniReports.Tests` only.
  Never add `InternalsVisibleTo` for `MiniReports.Mcp`.
- There is no delete, anywhere. Do not add MCP tools that publish, update or delete.

## Commands

```powershell
dotnet build
dotnet test
dotnet run --project src/MiniReports.Web                 # UI on https://localhost:7180
dotnet run --project src/MiniReports.Web -- --reset-db   # recreate and re-seed the database
```

## Code style

- Simple and readable over abstract. No repositories, no mediators, no JS libraries.
- File-scoped namespaces, nullable enabled, `async` all the way down.
