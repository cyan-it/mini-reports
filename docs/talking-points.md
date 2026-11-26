# Talking points: AI drafts, humans decide

One idea per demo step. Each has a one-liner to say, what to point at, and likely audience questions.

## The thread through the whole talk

AI is good at producing drafts: specs, code, reports. Value and risk come from what happens to those
drafts. So we design the **boundaries**: where a human must decide, and how we *see* what the AI did.

| Step | Draft by AI | Decided by |
|---|---|---|
| 1–3 Spec | review findings, spec edits | human types **approved** |
| 4 Code | tests and implementation | failing → passing tests, human reviews commits |
| 5–6 Data | report draft via MCP | human clicks **Publish** |
| all | – | flight recorder makes it observable |

---

## 1. The weak spec

**Idea:** Most bad software starts with an ambiguous request, not with bad code. An agent builds
whatever you ask for, quickly, so ambiguity turns into wrong code faster.

- Say: *"Give this to an agent and you get code in two minutes. The wrong code."*
- Point at: no acceptance criteria, "look nice", "AI could help" (a permission question in disguise).
- Q: *"Isn't writing specs waterfall?"* → It's one page and ten minutes, and the agent helps write it.
  The gate is about decisions, not documents.

## 2. Spec review skill

**Idea:** Use AI as a **reviewer** before it is a builder. A skill is a reusable, versioned instruction
set that lives in the repo (`.claude/skills/spec-review/SKILL.md`), so the whole team gets the same checklist.

- Point at: severity levels, every finding ends with a *question*, often with a proposed default.
- Point at the gate: *"Looks good, just implement it"* is refused. Only **approved** counts.
- Say: *"The rule is written into the skill and into CLAUDE.md. A guardrail you can read and review in a PR."*
- Q: *"Can't the model ignore it?"* → Prompts are soft guardrails. That's why steps 4–6 add hard
  ones: tests, compile-time boundaries, missing tools. Defense in depth.

## 3. Answer and approve

**Idea:** The human contribution is **judgment**, not typing. Answering six questions takes two minutes
and decides the design.

- Point at: the answers end up *in the spec* (not just in chat), so the decision is recorded and
  versioned in git.
- Say: *"Approval is an explicit act with a word, not a vibe."*

## 4. Test-first implementation + flight recorder

**Idea 1, test-first:** Tests are the spec in executable form. Red first proves the test can fail,
so green means something. The agent can check itself; you review a diff *and* a passing suite.

- Point at: the red `dotnet test` output before any implementation; `git log` with tests landing first.
- Q: *"Does the agent cheat by weakening tests?"* → It can. That's why you review test diffs first,
  and why small commits matter.

**Idea 2, harnessing / observability:** You can't trust what you can't see. Hooks are deterministic:
the harness runs them on every event, whatever the model "decides". The flight recorder is ~50 lines of
PowerShell and a Blazor page.

- Point at screen 2: reads before edits (exploration), the red/green rhythm in the bash calls,
  counters per tool.
- Say: *"Hooks run on every tool call. The model can't skip them."*
- Design notes: the hook **always exits 0** and has a 5 s timeout. Observability must never break the
  thing it observes. Payloads are truncated (no file contents in logs), and the log is local and git-ignored.
- Q: *"Could a hook block dangerous commands?"* → Yes, a PreToolUse hook can deny a call. We only
  record here, but it's the same mechanism.

## 5. MCP: AI creates a draft

**Idea:** MCP turns your system into tools an AI can use. **Metadata is the interface**: names,
descriptions, schemas and annotations decide how well the AI uses the tools.

- Point at: the AI picked `status: Completed` for revenue and the right Q3 dates because the tool
  description says so (`ReportTools.cs`). Enum values are in the JSON schema; wrong values get an
  error that lists the valid ones (`EnumArgumentFilter`).
- Point at the annotations: read-only tools vs the draft tool (`Destructive = false, Idempotent = false`).
  Clients use them for permission prompts.
- Then *"now publish it"*: no tool exists. **Capability beats policy**: don't tell the AI it must not
  publish; don't give it a way to.
- Q: *"Annotations are hints. Can't a malicious server lie?"* → Yes. Annotations help honest clients
  decide. The real boundary is what the server can do at all.

## 6. Human publishes

**Idea:** The boundary is enforced **in the domain**, not just in the MCP layer. `Publish` is
`internal`; only the web project can see it. Writing a publish call in the MCP project does not compile.

- Point at: Draft + 🤖 ai badges (provenance), the two-step Publish with confirmation, the publish timestamp.
- Optional live moment: in `ReportTools.cs` type `new ReportPublisher(...)` → compile error.
- Say: *"The AI did 90% of the work. The 10% that carries responsibility stays with a person."*

## Bonus: .NET 11 Runtime Async

If someone asks about the stack: the whole app runs with Runtime Async (`Directory.Build.props`).
`RuntimeAsyncTests` shows live stack traces with real method names instead of `MoveNext` state machines,
and goes red with `-p:UseRuntimeAsync=false`.

## Closing line

*"AI drafts, humans decide. Specs, code and data each get a gate, and we can see everything the agent did."*
