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

## Amendment 1 (approved 2026-12-07)

| Concern | Where | Decision |
|---|---|---|
| Speaker script | `Script.cs` | One ordered list of beats: id, scene, caption (may contain `{0}` placeholders), speaker text, seconds. Scenes call `SayAsync(id)` / `BeatAsync(id)`. Scene 5's "cancelled" beat is optional, so the preview skips it. A unit test checks that `docs/autopilot-guide.md` contains every speaker text verbatim. |
| Presenter control | `PresenterControl.cs` | Pure state machine: inputs `next` (→/PageDown/Enter), `click`, `pause`, `exit`. At a stop `next`/`click` advance; in a scene `next` ends the scene and `click` is ignored; 1 s debounce after every transition (`TimeProvider`, unit-tested). |
| Stops | `Director.GateAsync`, `effects.js` `ap.gate` / `ap.startScreen` | Prompt top right ("Weiter ▶ …") and a transparent full-screen click catcher only while waiting, so a click advances and never reaches the app. Scene padding is dropped; the stop replaces it, so `Scene.Length` becomes an estimate. Headless runs (tests) pass stops after 1 s; the publish click is never automatic. |
| Teleprompter | `Teleprompter.cs` | Redraws the terminal on every beat (clear + coloured blocks); plain lines when output is redirected. |

## Amendment 2 (approved 2026-12-07)

| Concern | Where | Decision |
|---|---|---|
| Parts | `Parts.cs` | Ordered list of the talk: start, slides 1–4, demo scenes Spec/Review/Agent Loop/KI-Entwurf/Mensch entscheidet, slides 5–7. Each part has a kind (slide or demo) and its planned window from the speaker guide's schedule. Replaces `Scenes`. |
| Beats | `Script.cs` | `Beat(Id, Part, Caption, Say, …)`; no `Seconds` any more – every beat ends at a stop. Slide beats carry the slide step they reveal. Speaker texts for slides come from `sprecherleitfaden.md` ("Was du sagst"), split into steps. |
| Stops | `PresenterControl`, `Director.StopAsync` | Every beat stops. Input `back` (←/PageUp) → `Back` only where allowed (slides). Clicks/keys while an animation runs are ignored. Quiet hint (pulsing dot) after a beat, the full "Weiter ▶" prompt between parts. Headless runs pass stops after 0.4 s. |
| Slides | `slides.js` + `slides/` assets | HTML slides drawn in the overlay (`ap.slide(n, step, animate)`), idempotent so `←` can re-render a smaller step without animation. Images extracted once from the deck into `tools/MiniReports.Autopilot/slides/`; served to the page through Playwright routing (`/__autopilot/…`), so the app itself is unchanged. |
| Tool list | `DemoRun`, `ToolList.cs` | After publishing, the real `tools/list` of the MCP server is shown in the chat panel; formatting is pure and unit-tested against the real server in-process. |
| Talk clock | `TalkClock.cs` | Elapsed time since the first slide and the planned end of the current part; pure, unit-tested; shown in the teleprompter header. |
| Docs | `docs/autopilot-guide.md`, `docs/talk/sprecherleitfaden.md` | The guide's speaker texts are regenerated from `Script`; the old speaker guide gets a note that the autopilot is the source and the `.pptx` is a frozen fallback. |

## Amendment 3 (approved 2026-12-07)

| Concern | Where | Decision |
|---|---|---|
| Comic as title | `Script`, `Parts`, `slides.js`, `DemoRun` | Part `start` and the start screen are removed; slide 1 has one step (comic + title + subtitle, no zoom). The talk clock starts when slide 1 shows. |
| Two languages | `Lang.cs`, `Script`, `Parts`, `slides.js`, `effects.js` | `Beat` and `Part` carry German and English text; `AutopilotOptions --language de|en`. The page gets `window.__apLang`; slides and overlay texts use a tiny `t(de, en)` helper. `DraftRequest`, `ToolList` take the language. |
| App UI language | `MiniReports.Web/UiText.cs`, razor pages, `Labels` | `UiText.Language` is set once at start-up from `MINIREPORTS_LANG` (`de` default). Razor literals become `UiText.T("de", "en")`; the strings the autopilot clicks or waits for are named properties (`UiText.Publish`, …) so a test can check the autopilot uses the same words. `Labels` get English counterparts. No domain/MCP change. |
| Script | `demo-autopilot.ps1 -Language en` | Sets `MINIREPORTS_LANG` for the app it starts; if an app is already running it checks the heading of `/reports` ("Berichte"/"Reports") and stops on a mismatch. |
| Polish | `slides.js`, `effects.js` | The 12 critique items (`.impeccable/critique/…`). The stop shows only the waiting dot; the next part goes to the teleprompter. |
| Docs | `docs/autopilot-guide.en.md`, `docs/talk/Guide-Controlling-the-AI-Chaos.docx` | Guide generated from `Script` per language, test-checked; English Word guide built like the German one. |
