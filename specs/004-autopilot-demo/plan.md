# Implementation Plan: Autopilot demo

**Spec**: [spec.md](./spec.md) (Approved 2026-12-07)

## Approach

A separate console project drives a real browser with Playwright and talks to the real MCP server. The app
(`MiniReports.Web`) does not change; all effects are injected into the autopilot's own browser window.

| Concern | Where | Decision |
|---|---|---|
| Project | `tools/MiniReports.Autopilot` | Console app, `Microsoft.Playwright` 1.55.0 + `ModelContextProtocol` 2.4.0 (client). Referenced by the tests only, never by the app. Added to `MiniReports.slnx` under `/tools/`. |
| Browser | `Program.cs` | Playwright with `Channel = "msedge"`: Edge ships with Windows, so **no browser download** is needed (better than the ~150 MB in the spec). Headed, `--start-fullscreen`, no viewport emulation, `IgnoreHTTPSErrors` for the dev certificate, automation infobar removed. Default timeout 10 s (US 3.1). |
| Options | `AutopilotOptions.cs` | `--url` (default `https://localhost:7171`), `--speed` (0.25–4, default 1), `--check` (start the browser headless, load the effects, exit 0: used by `demo-check.ps1`). Test aids, not demo behaviour: `--headless` (1920×1080, ends 4 s after the end screen) and `--screenshots <dir>` (one PNG per caption). Pure, unit-tested. |
| Scenes and pacing | `Scenes.cs`, `Pacing.cs` | Fixed scene list with default lengths from the spec (30/45/60/45/45 s). `Pacing.Scale` divides every wait by the speed factor. Pure, unit-tested. |
| Draft request | `DraftRequest.cs` | Most recent Q3 that has already ended (today > 30 Sep → this year, else last year), `status = Completed`, `grouping = Region`, German name. Pure, unit-tested; an MCP test sends these exact arguments through the real tool. |
| MCP client | `Program.cs` | `StdioClientTransport` running `pwsh scripts/mcp-server.ps1`, the same launcher Claude Desktop uses. Connected in the background at start-up so scene 4 doesn't wait for it. |
| Effects | `tools/MiniReports.Autopilot/effects.js` (+ CSS inside) | Plain JS, no library, injected with `AddInitScriptAsync`. Overlay root with `pointer-events: none` so the presenter's real click still reaches the page. Cursor (CSS transition), click ripple, caption bar, scene title card, spotlight (box-shadow cut-out following the element), text marker (Range rects, no DOM change), pulse (Web Animations API), count-up tiles, chat panel for the prompt and tool call, confetti (canvas), end screen, pause badge. Keys `Space`, `→`, `Esc` are forwarded to C# via `ExposeFunctionAsync`. |
| Director | `Director.cs` | Waits that respect pause/skip, click = move cursor + ripple + Playwright click, scene runner with try/catch → German caption "Szene n übersprungen: …" and next scene. |
| Publish wait | `DemoRun.cs` | Waits on the row `tr:has(a[href="reports/{id}"])` of **this run's** draft id until it shows "veröffentlicht von: Mensch" (published) or the "Veröffentlichen" button again (cancelled). No timeout. The autopilot never clicks "Ja, veröffentlichen". |
| Start script | `scripts/demo-autopilot.ps1` | Reuses a running app on 7171, else builds the solution, starts the built web app with `--urls https://localhost:7171` and stops it in `finally`. With a running app it builds only the autopilot and MCP projects (the app locks its own bin). Then runs the autopilot. `-Speed` is passed through. |
| Check | `scripts/demo-check.ps1` | New check "Autopilot: Browser startet" (`--check`). |
| Runbook | `docs/demo-runbook.md` | Short German section "Autopilot". |

## Risks

- Playwright 1.55 driving a newer Edge: CDP is stable, checked manually; fallback is the manual demo.
- Blazor re-renders could undo DOM changes; the effects therefore draw overlays instead of changing app DOM,
  except the count-up, which restores the exact original text at the end.
