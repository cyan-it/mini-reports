# Feature Specification: Autopilot demo

**Feature Branch**: `main` (small commits, approved by the presenter)
**Created**: 2026-12-07
**Status**: Approved (2026-12-07; Amendments 1–4 approved 2026-12-07, Amendment 5 approved 2026-12-08; Amendment 6 approved 2026-12-08)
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

## Amendment 1 (after the first rehearsal, 2026-12-07)

**Input**: "Sometimes it was a bit too fast for me. I will need a clear guide of what to say. Also maybe to change
a Scene I should be triggered to click so that I have some control."

Changes against the approved version (details in US 4 and US 5; US 1.2, US 1.4 and the scene lengths in US 2
change accordingly):

- **Presenter-paced scene changes (US 4)**: the autopilot no longer moves to the next scene by itself. At the end
  of each scene it stops and shows a "Weiter" prompt; the presenter triggers the next scene.
- **Slower beats**: the steps from one highlighted point to the next get about 50 % longer (marks, blockers,
  red/green items, the three checks in scene 5).
- **Online talk**: no projector; the presenter shares one of two monitors (the demo) in a video call. The other
  monitor shows the terminal with the teleprompter.
- **Speaker script (US 5)**: a clear word-for-word "what to say" for every beat, in the guide and optionally
  live in the terminal.

### User Story 4 - Presenter decides when the next scene starts (Priority: P1)

**Acceptance Scenarios**:

1. **Given** the autopilot has started, **Then** it first shows a start screen "Bereit – Klick oder → zum Start"
   and waits; scene 1 starts only when the presenter triggers it.
2. **Given** a scene has played all its beats, **Then** the autopilot stops, keeps the last state on screen and
   shows a discreet prompt "Weiter ▶ Szene n+1 · <Titel>" (bottom right, not covering the content); it waits
   without timeout.
3. **Given** the "Weiter" prompt, **When** the presenter clicks the mouse anywhere, or presses `→`, `PageDown` or
   `Enter` (what common presenter remotes send), **Then** the next scene starts. A click at that moment only
   advances; it never reaches the app underneath.
4. **Given** a scene is playing, **When** the presenter presses `→`, `PageDown` or `Enter`, **Then** the rest of
   the scene is skipped and the "Weiter" prompt appears (the presenter is never thrown more than one scene ahead).
   `Space` still pauses/resumes. Mouse clicks during a scene do nothing (so a stray click can't skip).
5. **Given** scene 5 waits for "Ja, veröffentlichen", **Then** that click is the trigger; after the confetti
   the "Weiter" prompt leads to the end screen.
6. **Given** any advance (start, next scene, skip to the end of a scene), **Then** further `→`/`PageDown`/`Enter`/
   clicks are ignored for 1 s, so a double press never skips a scene.
7. **Given** scene 4 has shown the prompt and the tool call with its arguments, **Then** it stops with
   "Weiter ▶ Tool-Aufruf senden" before calling the MCP server, so the presenter can explain the call first.
   This is the only stop inside a scene.

### User Story 5 - Speaker script (Priority: P1)

**Acceptance Scenarios**:

1. **Given** `docs/autopilot-guide.md`, **Then** for every beat (every caption) it lists, in order: what the
   audience sees, the caption text, and **one to three sentences to say** (German, word for word, can be read
   out as is), plus the action that ends the scene ("Klick / →").
2. **Given** the autopilot is running, **Then** the terminal window (on the presenter's second monitor, not
   shared) shows a teleprompter: scene, the sentences to say for the current beat in clear lines, the caption the
   audience sees, the next beat as a preview, and at a stop "▶ WEITER: Klick / → / PageDown / Enter".
   The audience never sees it in the browser window. If the output is redirected (tests), it prints plain lines.
3. **Given** the speaker text, **Then** it lives in one place in the code (one list of beats with caption and
   speaker text) and the guide is checked against it by a unit test, so guide and run can't drift apart.

## Amendment 2 (after the second rehearsal, 2026-12-07)

**Input**: "Merge the PowerPoint presentation and this app run-through. Probably in the ps1 file, since PowerPoint
can't do all the cool stuff. Let me click for each new step/highlight with explanation in the app. I want to control
the tempo and allow for potential questions."

### User Story 6 - The whole talk in one window (Priority: P1)

The talk "Controlling the (AI) Chaos" (`docs/talk/controlling-the-ai-chaos.pptx`, 7 slides,
`docs/talk/sprecherleitfaden.md`) and the demo become one run in the autopilot's Edge window:
start screen → slides 1–4 → demo scenes 1–5 → slides 5–7 → end.

**Acceptance Scenarios**:

1. **Given** `scripts/demo-autopilot.ps1`, **Then** the run plays the slides and the demo scenes in that order in
   the same full-screen window; there is no switching to PowerPoint.
2. **Given** a slide, **Then** it shows the same texts and images as the deck (German; title and the speakers'
   quotes in English; only the Prague speakers named on the deck), laid out for 16:9 and readable in a screen share.
3. **Given** a slide with several points (e.g. the six stairs on slide 3, the three rows on slide 6), **Then** the
   points appear one per step with an animation (see open question C1 for the effects).
4. **Given** the speaker texts in `sprecherleitfaden.md`, **Then** each slide step has its text in the beat list
   (`Script`), shown on the teleprompter and in `docs/autopilot-guide.md`, like the demo beats.
5. **Given** the end of slide 7, **Then** it stays on screen for questions until `Esc` (it replaces the old end screen).

### User Story 7 - One click per step (Priority: P1)

**Acceptance Scenarios**:

1. **Given** any beat (a slide point, a highlight, a caption in the demo), **Then** the autopilot shows it, runs its
   animation, and then **waits for the presenter** (click, `→`, `PageDown`, `Enter`) before the next beat. There
   are no timed waits between beats any more.
2. **Given** the presenter waits (questions), **Then** nothing moves on by itself, for as long as needed.
3. **Given** the "Weiter ▶" prompt (US 4.2), **Then** it becomes a small, quiet hint (e.g. a pulsing dot bottom
   right) because it now appears after every beat; the full prompt is only shown between parts.
4. **Given** the 1 s debounce (US 4.6), **Then** it still applies after every step.
5. **Given** scene 5, **Then** the publish click is still the presenter's own click on "Ja, veröffentlichen".

### User Story 8 - Questions and honesty (Priority: P1)

**Acceptance Scenarios**:

1. **Given** a slide, **When** the presenter presses `←` or `PageUp`, **Then** the slide goes one step back (also to
   the previous slide). **Given** a demo scene, **Then** `←`/`PageUp` do nothing: the live state (draft, publish)
   can't be undone, and publishing stays irreversible.
2. **Given** scene 3, **Then** each red or green test run in the timeline is its own step (one click per run).
3. **Given** the draft has been published, **Then** a further step shows the MCP server's **real** `tools/list`
   answer (four tools, none that publishes, changes or deletes) instead of a faked chat reply to
   "Veröffentliche den Bericht".
4. **Given** the run, **Then** the teleprompter shows the elapsed talk time and the planned time of the current part
   (from the speaker guide's schedule).
5. **Given** `-Speed`, **Then** it only changes how fast animations run (clicks set the pace).

## Open questions (Amendment 2)

- None.

## Resolved questions (Amendment 2 review, 2026-12-07)

- C1 Slides → rebuilt as HTML in the autopilot, same content and images as the deck, step-wise reveals and effects.
- C2 Source of truth → the autopilot (`Script` + slide content). The `.pptx` stays as a frozen fallback and is not
  updated; `sprecherleitfaden.md` gets a note pointing to `docs/autopilot-guide.md` and the Word guide.
- C3 Going back → on slides yes (`←`/`PageUp`); in the demo no, publishing can't be undone (US 8.1).
- C4 Red/green timeline → one click per test run (US 8.2).
- C5 "Veröffentliche den Bericht" → show the real `tools/list` of the MCP server (US 8.3).
- C6 Talk clock → yes (US 8.4).
- C7 `-Speed` → kept, animations only (US 8.5).

## Amendment 3 (after the third rehearsal, 2026-12-07)

**Input**: "a) The comic should be the head title, not a second page. It also does some zooms before going to the
next slide. Why is that? Do we need it? b) Use impeccable and ask it for improvements layout wise and implement them!
c) I'd like a purely English version too, documentation as well."

### User Story 9 - The comic is the title (Priority: P1)

1. **Given** the run starts, **Then** the first screen is the comic with the talk title and subtitle (today's
   slide 1, end state); there is no separate gradient start screen before it.
2. **Given** the title, **Then** there are no zooms; one click goes on to slide 2. The speaker text still mentions
   "Delete all? → No" and "Stay calm".

### User Story 10 - Layout polish from the impeccable critique (Priority: P2)

The critique of 2026-12-07 (`.impeccable/critique/`) lists 12 layout improvements for `slides.js` and `effects.js`
(presenter controls visible to the audience, slide 5 line through card text, caption/pill palette and width, slide 6
density, text wrapping, slide 3 axis label, page number vs. dot, start/end screen background, spotlight, slide 4
cards, slide 1 subtitle gradient, second confetti on slide 7). **All 12** are implemented, in the overlay and slides
only. While the autopilot waits, the audience only sees the small waiting dot; the next part ("Weiter ▶ …") is shown
on the teleprompter only (replaces US 4.2 and US 7.3). The publish click is the only confetti moment.

### User Story 11 - English version (Priority: P1)

1. **Given** `scripts/demo-autopilot.ps1 -Language en`, **Then** slides, captions, title cards, chat panel, tool list
   text, stop prompt and teleprompter are English; the MCP prompt is "Create a report: revenue Q3 by region" and the
   draft is named "Revenue Q3 <year> by region". German stays the default.
2. **Given** the English run, **Then** the speaker texts are English and live in the same beat list (one entry per
   beat with German and English text), so both languages always have the same steps.
3. **Given** the documentation, **Then** there is an English autopilot guide (`docs/autopilot-guide.en.md`, generated
   and test-checked like the German one) and an English Word guide (`docs/talk/Guide-Controlling-the-AI-Chaos.docx`).
4. **Given** the English run, **Then** the app UI is English too: the web app reads its UI language from the
   setting `MINIREPORTS_LANG` (`de` default, `en`), which `demo-autopilot.ps1 -Language en` sets when it starts the
   app. All labels that spec 003 made German get an English counterpart; no domain, data or MCP change.
   If an app is already running on 7171 in the other language, the script says so and stops instead of mixing
   languages.

## Open questions (Amendment 3)

- None.

## Resolved questions (Amendment 3 review, 2026-12-07)

- D1 Zooms on the comic → dropped; the comic is the title page.
- D2 Critique items → all 12.
- D3 Presenter prompt → the audience only sees the waiting dot; the next part is on the teleprompter only.
- D4 App UI in English → yes, `MINIREPORTS_LANG=en` set by `demo-autopilot.ps1 -Language en`; German default.

## Amendment 4 (after the fourth rehearsal, 2026-12-07)

**Input**: "I'd skip the 'Thank you questions' part in the end."

### User Story 12 - The talk ends on the quote (Priority: P2)

1. **Given** slide 7, **Then** it has three steps: the robot asks, the human answers, the quote. There is no
   "Danke! Fragen?" / "Thank you! Questions?" step and no such text on the slide (this deviates from the deck, US 6.2).
2. **Given** the quote step, **Then** it is the last step of the talk and stays on screen until `Esc` (replaces US 6.5);
   the teleprompter shows that it is the end and that questions can follow.
3. **Given** the speaker text of the quote, **Then** it ends with a short thank-you to say ("Danke!" / "Thank you!"),
   so the presenter still closes the talk; only the slide text is gone.

## Open questions (Amendment 4)

- None. *(Proposal in 12.3: keep a spoken thank-you in the teleprompter text; say if you'd rather drop that too.)*

## Amendment 5 (2026-12-08)

**Input**: "Are the links visible in the talk somewhere?" → the presenter chose the suggested combination: a small
repo footer on the last step plus a teleprompter reminder to post `docs/talk/links.md` in the call chat.

### User Story 13 - Where to find the material (Priority: P3)

1. **Given** the quote step on slide 7 (the last step, US 12), **Then** a small, calm footer line appears at the bottom
   of the slide: "Folien, Spec & Code: github.com/cyan-it/mini-reports" / "Slides, spec & code:
   github.com/cyan-it/mini-reports". It is plain text (no QR code, nothing clickable), smaller than the quote and does
   not compete with it.
2. **Given** the quote step, **Then** the teleprompter shows a reminder: "Jetzt die Links aus docs/talk/links.md in den
   Chat kopieren." / "Now paste the links from docs/talk/links.md into the chat."
3. **Given** the repo address, **Then** it exists in one place in the autopilot code, and a test checks that it matches
   the repo address used in `docs/talk/links.md`.

Out of scope: a separate links slide, QR codes, links during the demo.

## Open questions (Amendment 5)

- None.

## Amendment 6 (2026-12-08)

**Input**: "I would like to add a reference to the concept of a Constitution.md that was also in one of the speeches
into the presentation."

Background: Simona Toader showed GitHub's Spec Kit (stair 2 on slide 3), which starts every project with a
`constitution.md`: the project's non-negotiable rules that every spec and plan is checked against. Mini-Reports has one
(`.specify/memory/constitution.md`, principle I "AI drafts, humans decide"); `docs/talk/links.md` already links it.

### User Story 14 - The constitution in the talk (Priority: P3)

1. **Given** stair 2 on slide 3, **Then** its detail line reads "Spec Kit: Constitution → Spec → Agent" /
   "Spec Kit: constitution → spec → agent" (replaces "erst Spezifikation, dann Agent"); the speaker stays "Toader".
   No new stair, no new step; slide 3 keeps 9 steps.
2. **Given** the speaker text of beat `s3.specs`, **Then** it gets two more sentences (German / English):
   "Simona Toader hat gezeigt: Spec Kit beginnt mit einer Constitution, den Grundregeln des Projekts, an denen jede
   Spec geprüft wird. Unsere erste Regel lautet: AI drafts, humans decide." / "Simona Toader showed that Spec Kit
   starts with a constitution: the project's ground rules that every spec is checked against. Our first rule is:
   AI drafts, humans decide."
3. **Given** the "Spec + Review" card on slide 4, **Then** it shows one extra small line above the gate:
   "Constitution: „AI drafts, humans decide“" / "Constitution: “AI drafts, humans decide”". No new step; slide 4 keeps
   6 steps. The speaker text of beat `s4.gate1` starts with "Erstes Tor: die Spec und ihr Review, geprüft gegen
   unsere Constitution." / "First gate: the spec and its review, checked against our constitution." (rest unchanged).
4. **Given** the change, **Then** `docs/autopilot-guide.md`, `docs/autopilot-guide.en.md` (generated, test-checked) and
   `docs/talk/sprecherleitfaden.md` (Teil 3 and Teil 4) carry the same sentences.

Edge case: the longer stair 2 detail line must still fit on its stair at 1920×1080 and in a screen share (wraps, no
overflow); checked manually in both languages.

Test approach: a unit test checks that the `s3.specs` and `s4.gate1` speaker texts mention the constitution in both
languages and that `slides.js` contains the new stair 2 and card texts; the existing guide test keeps the guides in
sync; manual look at slides 3 and 4 in `de` and `en`.

Out of scope: a constitution slide or demo step, showing the file during the demo, the `.pptx` (frozen, C2), the
Word guides.

## Open questions (Amendment 6)

- None.

## Resolved questions (Amendment 6 review, 2026-12-08)

- E1 Attribution → Simona Toader showed it; credit her.
- E2 Placement → stair 2 on slide 3 plus a short mention on slide 4's "Spec + Review" card.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - One command runs the whole demo (Priority: P1)

**Independent Test**: After `scripts/demo-reset.ps1`, run `pwsh scripts/demo-autopilot.ps1`; a browser window
opens full screen and plays all scenes to the end without any input.

**Acceptance Scenarios**:

1. **Given** a reset database and a built solution, **When** the presenter runs `scripts/demo-autopilot.ps1`,
   **Then** it starts the web app (if not already running on https://localhost:7171), opens a dedicated browser
   window full screen and plays the scenes of US 2 in order.
2. **Given** the run is playing, **Then** within a scene no input is needed; between scenes the presenter
   triggers the next one (US 4).
3. **Given** the last scene ended, **Then** an end screen stays visible ("AI drafts, humans decide.") until the
   presenter closes the window or presses `Esc`; the script then stops the processes it started itself.
4. **Given** the presenter presses `Space`, **Then** the run pauses/resumes; `→` behaves as in US 4.3/4.4.

---

### User Story 2 - Scenes (Priority: P1)

Scene lengths (at `-Speed 1`, until the "Weiter" prompt, approximate because they follow the beats): about
5 min in total, excluding the presenter's stops. `-Speed <factor>` scales all waits (e.g. `-Speed 0.8` is slower).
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

- No schema or seed change. Each run adds one AI draft; it is published only if the presenter clicks.
- New tracked files: `tools/MiniReports.Autopilot` (Playwright for .NET console project, not referenced by the app),
  its injected effect assets, `scripts/demo-autopilot.ps1`, a short German section in `docs/demo-runbook.md`.
- No browser download: the autopilot uses the installed Microsoft Edge; no network at run time.
- Amendment 1: `docs/autopilot-guide.md` becomes the speaker script (US 5); no data impact.

## Test approach

- Unit tests (xUnit) for pure logic: scene list/order and timings, MCP draft arguments (Q3 2026, Completed,
  Region), "publish only the draft created in this run".
- Unit tests also cover the `-Speed` scaling and the "most recent ended Q3" date range.
- Manual: one full run on the presenter's laptop and projector resolution; `demo-check.ps1` prerequisite check.
- Amendment 1: unit tests for the beat list (every beat has caption and speaker text, scene lengths), the
  key/click mapping (`→`/`PageDown`/`Enter`/click → next, during a scene → end of scene, `Space` → pause),
  and guide ↔ beat list consistency. Manual: a second rehearsal with a presenter remote, if available.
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

## Resolved questions (Amendment 1 review, 2026-12-07)

- A1 Trigger → mouse click anywhere, `→`, `PageDown`, `Enter` (all four).
- A2 Slower → the steps between highlighted points (marks, blockers, red/green items, scene 5 checks) ~50 % longer.
- A3 Teleprompter → online talk with screen sharing, two monitors: teleprompter in the terminal on the unshared one.
- A4 Stops inside a scene → yes, one: in scene 4 before the MCP call (US 4.7).
- A5 Start screen → yes (US 4.1).
- Double press → ignored for 1 s after every advance (US 4.6).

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
