# Feature Specification: Autopilot demo

**Feature Branch**: `main` (small commits, approved by the presenter)
**Created**: 2026-12-07
**Status**: Approved (2026-12-07)
**Input**: "For the presentation I'd like to have a demo of the app that will more or less run 'on its own'
and not need to click or type anything. If we have some 'fanciness' via effects or whatever that would be a
nice extra."

## Goal

Today the demo (see `docs/demo-runbook.md`) needs the presenter to press keys, scroll, switch windows, type a
prompt into Claude Desktop and click "Veröffentlichen". That is three fragile places on stage. The presenter
wants to start one command, then talk while the app walks through the three demo moments by itself, with some
visual effects that make each step easy to follow from the back of the room.

Primary users:

- **Presenter**: starts the autopilot, talks over it, can pause/skip if needed.
- **Audience**: follows a moving "cursor", captions and highlights without the presenter pointing.

Not changed: domain model, publishing rules, MCP tool set (no publish/update/delete tools),
`InternalsVisibleTo`, database schema, seed data. The existing manual demo keeps working unchanged.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - One command runs the whole demo (Priority: P1)

**Independent Test**: After `scripts/demo-reset.ps1`, run `pwsh scripts/demo-autopilot.ps1`; a browser window
opens full screen and plays all scenes to the end without any input.

**Acceptance Scenarios**:

1. **Given** a reset database and a built solution, **When** the presenter runs `scripts/demo-autopilot.ps1`,
   **Then** it starts the web app (if not already running on https://localhost:7171), opens a dedicated browser
   window full screen and plays the scenes of US 2 in order.
2. **Given** the run is playing, **Then** no click or keystroke is needed until the end screen.
3. **Given** the last scene ended, **Then** an end screen stays visible ("AI drafts, humans decide.") until the
   presenter closes the window or presses `Esc`; the script then stops the processes it started itself.
4. **Given** the presenter presses `Space`, **Then** the run pauses/resumes; `→` skips to the next scene.
   Both keys are optional; without them the run is fully hands-off (except the publish click, US 2.5).

---

### User Story 2 - Scenes (Priority: P1)

Default scene lengths (at `-Speed 1`): Spec 30 s, Review 45 s, Agent Loop 60 s, KI-Entwurf 45 s,
Mensch entscheidet 45 s (excluding the wait for the presenter's click), about 4 min in total.
`scripts/demo-autopilot.ps1 -Speed <factor>` scales all waits (e.g. `-Speed 1.5` is 1.5× faster).

1. **Scene 1 · Spec**: `/talk?tab=1`, caption "Eine schwache Spec", slow auto-scroll through the spec;
   the phrases "look nice" and "AI could help too" get a marker highlight.
2. **Scene 2 · Review**: tab 2; the counter badges **3 Blocker · 4 Major · 2 Minor** pulse one after another,
   then each blocker finding is highlighted in turn while the page scrolls. Caption: "Die KI plant erst nach
   *approved* von einem Menschen."
3. **Scene 3 · Agent Loop**: tab 3 (recorded run), tiles count up from 0 to their values; then
   `/flight-recorder` full view, the timeline scrolls and each **❌ Tests rot → ✅ Tests grün** pair is
   highlighted. Caption: "Test-first, aufgezeichnet von den Hooks."
4. **Scene 4 · KI-Entwurf**: `/reports`. A caption/overlay shows the prompt
   "Erstelle einen Bericht: Umsatz Q3 nach Region" being "typed", then the autopilot itself calls the real MCP
   server over stdio (`create_report_draft`, the most recent Q3 that has already ended – same rule as
   spec 003 US 5 –, Status Completed, Grouping Region) and the overlay shows the tool call and
   its arguments. The new row with **🤖 KI-Entwurf** appears through the existing 2 s polling and highlight.
5. **Scene 5 · Mensch entscheidet**: a visible fake cursor moves to the draft, opens the detail page, pauses on
   filters/table/bars ("Ein Mensch prüft die Zahlen."), then goes back to the list, clicks
   **"Veröffentlichen"** on the draft so the inline confirmation shows, and **stops**. Caption:
   "Jetzt entscheidet ein Mensch." The cursor points at **"Ja, veröffentlichen"**. The autopilot never clicks
   it; it waits (no timeout) until the presenter clicks it. After publishing: badge "Veröffentlicht", "veröffentlicht von: Mensch", a short celebratory effect.
6. **End screen**: "AI drafts, humans decide." over the app.

**Acceptance Scenarios**:

1. **Given** each scene, **Then** a caption bar (German, ≥ 1.5 rem, readable on a projector, light and dark
   mode) states what is happening.
2. **Given** the autopilot "clicks" something, **Then** a visible cursor moves there first and a click ripple
   is shown, so the audience sees *where* the action happens.
3. **Given** scene 5 is waiting, **When** the presenter clicks **"Ja, veröffentlichen"**, **Then** the
   autopilot detects the "Veröffentlicht" badge for its draft and continues. If the presenter clicks
   **"Abbrechen"**, the autopilot shows the caption "Nicht veröffentlicht – auch das ist eine Entscheidung."
   and goes on to the end screen.
4. **Given** scene 4, **Then** the draft is created through the real MCP server (same tool, same rules as Claude
   Desktop), not by writing to the database directly, and the overlay says honestly that the autopilot plays
   the client's part ("Autopilot spielt Claude: Tool-Aufruf create_report_draft").
5. **Given** the effects (cursor, click ripple, captions, marker highlights, pulsing badges, count-up tiles,
   one confetti burst after publishing), **Then** they are added by the autopilot only (injected into its own browser window);
   the app itself has no new scripts, styles or JS libraries, and opening the app normally shows no effects.

---

### User Story 3 - Reliable on stage (Priority: P1)

**Acceptance Scenarios**:

1. **Given** a step fails (element not found within 10 s, MCP server does not answer, app not reachable),
   **Then** the autopilot does not crash the window: it shows a caption "Szene n übersprungen: <Grund>" and
   continues with the next scene; the console logs the reason.
2. **Given** the database already contains an AI draft from an earlier run, **Then** the autopilot still works:
   it publishes the draft it created in this run (by id returned from the MCP call), never an older one.
3. **Given** `scripts/demo-check.ps1`, **Then** it gains a check that the autopilot prerequisites are present
   (browser installed for the automation) without playing the demo.

## Edge cases

- App already running on 7171 → reuse it, do not start a second instance, do not stop it at the end.
- Screen smaller than 1920×1080 → scenes still work; scrolling adapts to page height.
- Recorded run missing (`demo/recorded-run.jsonl`) → scene 3 skipped with caption (US 3.1).
- Database locked / MCP server fails → scene 4 and 5 skipped with caption, end screen still shown.
- Run twice without reset → a second AI draft is created; earlier ones stay (no delete exists).
- Presenter is distracted at scene 5 → the autopilot keeps waiting; nothing is published automatically.

## Error handling

- Every scene failure → German caption on screen, reason in console, next scene.
- Script exit code 0 when the run reached the end screen, ≠ 0 if the browser could not start at all.
- Processes started by the script are always stopped on exit (also on Ctrl+C).

## Security / permissions

- Publishing stays a web-UI action through `ReportPublisher`, and **the click that publishes is made by the
  presenter**, never by the autopilot (US 2.5). The autopilot gets no new API, no `InternalsVisibleTo`, no MCP
  publish tool.
- The MCP server is used exactly as Claude Desktop uses it (stdio, four tools).
- Runs only against localhost. No network access at run time.

## Data impact

- No schema or seed change. Each run adds one AI report and publishes it (as the manual demo does).
- Each run adds one AI draft; it is published only if the presenter clicks.
- New tracked files: `tools/MiniReports.Autopilot` (Playwright for .NET console project, not referenced by the app),
  its injected effect assets, `scripts/demo-autopilot.ps1`, a short German section in `docs/demo-runbook.md`.
- One-time Playwright browser download (~150 MB) during setup, outside the repo; no network at run time.

## Test approach

- Unit tests (xUnit) for pure logic: scene list/order and timings, MCP draft arguments (Q3 2026, Completed,
  Region), "publish only the draft created in this run".
- Unit tests also cover the `-Speed` scaling and the "most recent ended Q3" date range.
- Manual: one full run on the presenter's laptop and projector resolution; `demo-check.ps1` prerequisite check.
- `docs/demo-runbook.md` gets a short German section "Autopilot" (start, keys, the one click, fallback).

## Out of scope

- Recording a video of the run (the presenter can screen-record it as a fallback).
- Driving Claude Desktop itself or calling a real LLM.
- Sound, voice-over, slide control.
- Changes to the app's pages, styles or behaviour.
- Loop / kiosk mode (automatic restart).
- Auto-publishing by the autopilot.

## Open questions

- None.

## Resolved questions (spec review, 2026-12-07)

- Who clicks "Veröffentlichen"? → The autopilot opens the confirmation and waits for the presenter's click,
  without timeout (US 2.5).
- Browser automation → Playwright for .NET, separate project `tools/MiniReports.Autopilot`, not referenced by
  the app.
- Pacing → fixed default scene lengths (~4 min total) plus `-Speed` parameter.
- Quarter in scene 4 → most recent Q3 that has already ended (spec 003 US 5 rule), not hard-coded.
- Pause/skip keys → keep (`Space`, `→`).
- Loop mode → out of scope.
- Effects → cursor, click ripple, captions, highlights, pulsing badges, count-up tiles, one confetti burst.
- Runbook → short German "Autopilot" section in `docs/demo-runbook.md`.
