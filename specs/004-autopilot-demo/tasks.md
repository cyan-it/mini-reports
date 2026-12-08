# Tasks: Autopilot demo

**Input**: [spec.md](./spec.md), [plan.md](./plan.md)
**Tests**: Mandatory (test-first, see `CLAUDE.md`).

## Phase 1: Pure logic (US1, US2)

- [x] T001 Project `tools/MiniReports.Autopilot`, solution and test reference
- [x] T002 Tests + implementation: `AutopilotOptions` (url, speed range, check), `Pacing`, `Scenes` (order, lengths, ~4 min)
- [x] T003 Tests + implementation: `DraftRequest` (most recent ended Q3, Completed, Region), sent through the real MCP tool

## Phase 2: Browser (US2, US3, manual check)

- [x] T004 `effects.js`: overlay, cursor, ripple, caption, title card, spotlight, marker, pulse, count-up, chat panel, confetti, end screen, keys
- [x] T005 `Director` + scenes 1–5 + end screen, skip-on-failure, publish wait on this run's draft only
- [x] T006 `scripts/demo-autopilot.ps1`, one full manual run

## Phase 3: Stage readiness (US3)

- [x] T007 `demo-check.ps1`: autopilot browser check, run it, all green
- [x] T008 `docs/demo-runbook.md`: German section "Autopilot"

## Phase 4: Amendment 1 – presenter control and speaker script (US4, US5)

- [x] T009 Tests + implementation: `PresenterControl` (gate/scene input mapping, 1 s debounce)
- [x] T010 Tests + implementation: `Script` beat list (caption + speaker text per beat, guide consistency), scene lengths
- [x] T011 Gates (start screen, between scenes, scene 4 before the MCP call), `effects.js` prompt + click catcher, slower beats
- [x] T012 Terminal teleprompter
- [x] T013 `docs/autopilot-guide.md` as speaker script, runbook section updated; headless verification run

## Phase 5: Amendment 2 – the whole talk, one click per step (US6–US8)

- [x] T014 Tests + implementation: `Parts` (order, kinds, planned windows), `TalkClock`, `PresenterControl` back/no-back and stops after every beat
- [x] T015 Tests + implementation: `Script` with slide beats and part ids, guide consistency; `ToolList` against the real MCP server
- [x] T016 Slide images from the deck, `slides.js`, Playwright routing
- [x] T017 `DemoRun`/`Director`: slides blocks with ←, demo beats as stops, quiet hint, tools/list step, slide 7 as the end, teleprompter clock
- [x] T018 Guide regenerated, speaker guide note, runbook; headless verification run

## Phase 6: Amendment 3 – comic title, polish, English (US9–US11)

- [x] T019 Tests + implementation: comic as title (no start part, slide 1 one step), bilingual beats/parts, `--language`, English draft request and tool list
- [x] T020 Tests + implementation: app UI language (`UiText`, `Labels`), autopilot uses the app's words
- [x] T021 `slides.js`/`effects.js`: English texts and the 12 critique items
- [x] T022 `demo-autopilot.ps1 -Language`, guides (de/en), English Word guide, runbook; headless runs in both languages

## Phase 7: Amendment 4 – end on the quote (US12)

- [x] T023 Tests + implementation: slide 7 without the thank-you step, quote is the last step with a spoken thank-you; guides regenerated

## Phase 8: Amendment 5 – where to find the material (US13)

- [x] T024 Tests + implementation: repo address in one place (checked against links.md), footer on the quote step, teleprompter reminder

## Phase 9: Amendment 6 – the constitution in the talk (US14)

- [ ] T025 Tests + implementation: constitution on stair 2 (slide 3) and the "Spec + Review" card (slide 4), speaker texts `s3.specs`/`s4.gate1`, guides regenerated, `sprecherleitfaden.md`
