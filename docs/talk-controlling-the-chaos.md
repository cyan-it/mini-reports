# Talk: Controlling the (AI) Chaos

Slides are in German. The title and the speakers' quotes stay in English. Subtitle: **Wo der Mensch in der
KI-getriebenen Entwicklung hingehört**

10 minutes. Based on Update Conference Prague 2026 (12.–13. November). Mini-Reports is the proof:
*"I came back from Prague and turned four talks into one small app."*

Slides: `docs/talk/controlling-the-ai-chaos.pptx` (7 slides). The German presenter guide with the spoken text,
timings and Q&A is `docs/talk/sprecherleitfaden.md`; the speaker notes in the deck are generated from it. The
timings there supersede the rough flow below (the takeaway slide was dropped; the three takeaways are said on
the closing slide). The demo part reuses
[demo-runbook.md](demo-runbook.md) in a shorter cut; the background for each demo step is in
[talking-points.md](talking-points.md).

## Sources

| Session | What it adds | In Mini-Reports |
|---|---|---|
| **Simona Toader**, *Building Software with AI Done Right* | The hook: GitHub commits went from 20M to 1.2B per week. Spec templates, test-first agents, a skill catalog, push protection | specs + spec-review skill, red → green |
| **David Golverdingen**, *Adoption is the hard part* | Jevons paradox: more efficiency means more output, not less work. Humans review plans and the skill enforces it. Governance: an AI tool used by more than 2 people must be reported. Metadata decides answer quality | approval gate, MCP tool descriptions |
| **Kajetan Duszyński**, *Open the World to Your Agents (MCP)* | "The server/domain sets the limits, not the model." Tools count as destructive by default. AI drafts, humans publish | no publish tool, `internal` Publish, annotations |
| **Christophe Nasarre**, *Inside the Agent Loop* | Flight recorder, hooks: you can't control what you can't see | Flight Recorder page |
| **Susanne B. L. Hou**, *Focus in a Fragmented World* | The mental side: attention and focus when agents work in parallel | – |
| *Optional:* Richard Campbell, *After the AI Hype*; Christian Schabetsberger, *CRAcking Compliance* | Opening line "what's real"; regulation also tries to control the chaos (SBOMs, reporting duties) | – |

Before presenting: check the figures and quotes against the recordings
(<https://now.updateconference.net/event/ucp26/videolist>); the notes are bullet points.

## Flow

### 0:00–1:00 · The chaos

- *"20 million commits a week became 1.2 billion."* (Toader)
- Jevons paradox: AI doesn't save us work, it creates more output that someone has to judge. (Golverdingen)
- The bottleneck moved from writing to **deciding**.

### 1:00–3:00 · How the industry tries to get control

A ladder from soft to hard controls:

1. Instructions and skills: a team skill catalog (Toader)
2. Specs before code: Spec Kit (Toader)
3. Verification: agents run failing tests first (Toader)
4. Capability design: "the domain sets the limits, not the model" (Duszyński)
5. Observability: the agent flight recorder (Nasarre)
6. Governance: "used by more than 2 people → report it" (Golverdingen)

Message: **prompts are requests, architecture is enforcement.** Use several layers.

### 3:00–6:00 · Demo: four talks, one app

- Spec → review (30 s, screenshot): 3 blockers, and "looks good" doesn't count, only **approved** does.
- Agent loop (45 s, Flight Recorder tiles): 33 tool calls, red → green 3×.
- Live (~1.5 min): "Umsatz Q3 nach Region" → AI draft → a human publishes. Then ask it to publish: no tool
  exists. Capability beats policy.

### 6:00–8:30 · Where humans sit, and what it does to us

- **Spectrum:** everywhere (approve every step, ends in rubber-stamping) · **at the gates** (intent, merge,
  publish) · nowhere (fully hands-off). The talk's position: at the gates, as in the Prague talks (Golverdingen:
  humans review plans; Duszyński: "AI drafts, humans publish").
- **What AI does to our heads** (slide 6, each row a trap → what helps):
  - Context switching (Hou): parallel agents interrupt constantly → focus islands, batch the questions.
  - Rubber-stamp fatigue: after the 20th good result you only skim → small diffs, read the tests first.
  - From author to editor: feels like losing control → judging is the work; discarding a draft is no failure.

### 8:30–10:00 · Takeaways and closing

1. Specify before you generate.
2. Make the gates explicit: a word, a button, a failing test.
3. Enforce with architecture, not prompts.
4. Make the agent observable.
5. Humans don't step out of the loop, they step up to the decisions.

Closing line: *"We won't control AI by slowing it down. We control it by deciding where it stops and a human
begins."*
