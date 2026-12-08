# Autopilot guide: the whole talk in one window

Slides and demo run in **one** Edge window: the comic as the title → slides 2–4 → demo (5 parts) → slides 5–7.
**You control every step:** after each point, each highlight and each sentence the autopilot waits for your click, so
there is always time for questions. Once you click in the app yourself: “Yes, publish” in demo 5.
Claude Desktop and PowerPoint are not needed. German version: [`autopilot-guide.md`](autopilot-guide.md).

> The texts under **Say** come from `tools/MiniReports.Autopilot/Script.cs`, the slides from `slides.js`.
> The teleprompter in the terminal shows the same texts. A test checks that this guide matches the code.
> `docs/talk/controlling-the-ai-chaos.pptx` stays as a frozen fallback and is no longer maintained.

## Set-up for the online talk (two monitors)

- **Monitor A (shared):** Edge opens here in full screen. In the video call, share **only this screen**.
- **Monitor B (just for you):** the terminal with the **teleprompter**. Make the font large (Ctrl + +).
- Notifications off (Windows “Do not disturb”, Teams/Slack muted).
- Edge on the wrong monitor? Win + Shift + ← / →, then F11.

## Before (about 2 minutes)

```powershell
cd C:\Development\mini-reports
pwsh scripts/demo-reset.ps1     # fresh database: 3 published reports + 1 draft, no AI drafts
pwsh scripts/demo-check.ps1     # must end with "Alles grün (11 Checks)."
```

The web app and Claude Desktop must be closed while you do this.

## Start

```powershell
pwsh scripts/demo-autopilot.ps1 -Language en               # English, including the app
pwsh scripts/demo-autopilot.ps1 -Language en -Speed 0.8    # calmer animations (you set the pace of the steps)
```

Edge shows the **comic with title and subtitle** right away. The talk clock starts here.

## Controls

| Input | Effect |
|---|---|
| Mouse click (anywhere), →, PageDown, Enter (presenter remotes too) | next step |
| ←, PageUp | one step back – **slides only**; not in the demo, the draft and publishing can't be undone |
| Space | pause / resume (stops animations) |
| Esc | end the autopilot |

- A **green pulsing dot** bottom right means the autopilot is waiting for you. That's all the audience sees.
- Where the next click leads is shown on your teleprompter only.
- Pressed twice? No problem: for one second after every step further input is ignored.
- Clicks are ignored while an animation runs.

## Teleprompter (monitor B)

At every step the terminal shows:

- at the top the part (e.g. “Slide 3 · … · step 4/9”) and the **clock**: elapsed time and plan, e.g.
  `03:40 · plan: until 03:15 (+0:25)`,
- in large type **SAY:** – the text for now,
- what the slide or the audience currently shows,
- in grey **Next:** – the next text as a preview,
- in yellow **▶ NEXT** with the name of the next part when a part ends.

## Speaker script step by step

### Slide 1 · Title (plan: until 00:45)

- *Slide shows:* Title: the comic with title and subtitle  
  **Say:** Does this look familiar? Agents everywhere, all wanting something at once – one even asks “Delete all?”, luckily ticked “No”. In the middle a human, hand on “Stay calm”. The question isn't whether we use agents, but where the human keeps a hand on the button.

⏸ Next (teleprompter only): **Slide 2 · The chaos in numbers**

### Slide 2 · The chaos in numbers (plan: until 01:45)

- *Slide shows:* 60× counts up: from 20 million to 1.2 billion commits per week  
  **Say:** In November I was at the Update Conference in Prague. Simona Toader showed that GitHub commits per week went from 20 million to 1.2 billion. Sixty times as many – and none of us reads sixty times faster.

- *Slide shows:* Jevons paradox  
  **Say:** David Golverdingen brought an old principle to the table, the Jevons paradox: when something becomes more efficient, we use more of it, not less. When steam engines got more efficient, coal consumption went up.

- *Slide shows:* AI doesn't save us work: more output that someone has to judge  
  **Say:** AI is the same: it doesn't save us work, it creates more output – and someone has to judge it.

- *Slide shows:* The bottleneck is no longer writing. It's deciding.  
  **Say:** The bottleneck is no longer writing. It's deciding.

⏸ Next (teleprompter only): **Slide 3 · How the industry seeks control**

### Slide 3 · How the industry seeks control (plan: until 03:15)

- *Slide shows:* Empty staircase: from soft to hard  
  **Say:** What is the industry doing about it? I took six approaches from the talks and sorted them as a staircase, from soft to hard.

- *Slide shows:* Step 1: instructions & skills (Toader)  
  **Say:** Step one: instructions and skills – rules the agent is supposed to read.

- *Slide shows:* Step 2: specs before code (Toader)  
  **Say:** Step two: specs before code, for example with GitHub's Spec Kit. First write down what gets built, then the agent may start. Simona Toader showed that Spec Kit starts with a constitution: the project's ground rules that every spec is checked against. Our first rule is: AI drafts, humans decide.

- *Slide shows:* Step 3: governance (Golverdingen)  
  **Say:** Step three: governance. Golverdingen's rule: if more than two people use an AI tool, it has to be reported.

- *Slide shows:* Bracket: soft – agreements  
  **Say:** All of that matters. But they are agreements – and a model can ignore an instruction.

- *Slide shows:* Step 4: tests first (Toader)  
  **Say:** From here on it gets hard. Tests first: the agent has to see a red test before any code is written.

- *Slide shows:* Step 5: limit capabilities (Duszyński)  
  **Say:** Limit capabilities. Kajetan Duszyński put it like this: “The server sets the limits, not the model.”

- *Slide shows:* Step 6: observability (Nasarre)  
  **Say:** And observability: Christophe Nasarre showed how hooks record every step an agent takes.

- *Slide shows:* Bracket: hard – built into the system. Prompts are requests. Architecture is enforcement.  
  **Say:** Prompts are requests. Architecture is enforcement. You need both, in layers.

⏸ Next (teleprompter only): **Slide 4 · Four talks, one app**

### Slide 4 · Four talks, one app (plan: until 06:30)

- *Slide shows:* Four talks, one app: Mini-Reports  
  **Say:** I wanted to know whether this holds up in practice. So I built the ideas from four talks into a small app: Mini-Reports. An AI may draft reports there, but only a human may publish them.

- *Slide shows:* Gate 1: spec + review – a human writes “approved”  
  **Say:** First gate: the spec and its review, checked against our constitution. Planning only starts when a human writes “approved”.

- *Slide shows:* Gate 2: agent loop, test-first – red → green  
  **Say:** Second gate: the agent loop, test-first. Red first, then green, and a human checks the commits.

- *Slide shows:* Gate 3 (live): AI draft via MCP – no tool to publish  
  **Say:** Third gate, live: the AI creates a draft via MCP. It has no tool to publish.

- *Slide shows:* Gate 4 (live): a human publishes – “AI drafts, humans publish.”  
  **Say:** Fourth gate, also live: a human clicks “Publish”. Duszyński: “AI drafts, humans publish.”

- *Slide shows:* Band: flight recorder – every tool call is recorded  
  **Say:** And underneath, a flight recorder runs the whole time: every tool call is recorded by a hook. Let me show you.

⏸ Next (teleprompter only): **Demo 1 · Spec**

### Demo 1 · Spec (plan: until 06:30)

- *Screen:* Title card “Demo 1 · Spec”, then the spec “Report comparison”.  
  *Caption:* A weak spec: four sentences, not a single acceptance criterion.  
  **Say:** This is how many features start: a few sentences in a ticket. Here is our spec for a report comparison – four sentences, nothing else.

- *Screen:* Yellow marker on *see the differences*.  
  *Caption:* “see the differences” – which differences exactly?  
  **Say:** “See the differences” – which ones? The report definitions or their numbers?

- *Screen:* Marker on *look nice*.  
  *Caption:* “look nice” – who decides that?  
  **Say:** “Look nice” – nobody can test that. Neither a human nor an AI.

- *Screen:* Marker on *easy to use*.  
  *Caption:* “easy to use” – how do we measure that?  
  **Say:** “Easy to use” isn't a criterion either, it's a wish.

- *Screen:* Marker on *the AI could help with comparisons too*.  
  *Caption:* “the AI could help” – what exactly may the AI do?  
  **Say:** And then: the AI could help too. That's the most dangerous line – may it read, write, publish?

- *Screen:*   
  *Caption:* Nobody can test “looks good”. So: a review first.  
  **Say:** If an AI starts with a spec like this, it guesses. That's why every piece of code starts with a review here.

⏸ Next (teleprompter only): **Demo 2 · Review**

### Demo 2 · Review (plan: until 06:30)

- *Screen:* Cursor clicks tab 2, title card; the counters 3 blocker · 4 major · 2 minor pulse.  
  *Caption:* A skill checks the spec against a fixed checklist.  
  **Say:** A skill does the review, with a fixed checklist of nine items. Result: three blockers, four major, two minor.

- *Screen:* Spotlight on the first blocker.  
  *Caption:* Blocker 1 of 3: Acceptance criteria  
  **Say:** First blocker: what is compared at all – the definitions or the results? Without an answer nobody can build it.

- *Screen:* Spotlight on the second blocker.  
  *Caption:* Blocker 2 of 3: Data impact  
  **Say:** Second blocker: is a comparison saved? That decides whether we need a new table.

- *Screen:* Spotlight on the third blocker.  
  *Caption:* Blocker 3 of 3: Security / permissions  
  **Say:** Third blocker: what may the AI do here? Every new MCP tool has to stay read-only.

- *Screen:* The page scrolls to the top.  
  *Caption:* ⛔ The AI only plans once a human writes “approved”.  
  **Say:** And now the most important part: the AI only plans once I literally write “approved”. “Looks good” or “fine” doesn't count.

⏸ Next (teleprompter only): **Demo 3 · Agent loop**

### Demo 3 · Agent loop (plan: until 06:30)

- *Screen:* Cursor clicks tab 3, title card; the tiles count up.  
  *Caption:* A recorded run: hooks log every tool call.  
  **Say:** After the approval the agent built it. Hooks recorded every step: 33 tool calls in just under ten minutes.

- *Screen:* Spotlight on the “red → green” tile.  
  *Caption:* Red → green: the failing test first, then the code.  
  **Say:** Three times red to green: the agent writes a test first, sees it fail, and only then writes the code.

- *Screen:* Cursor clicks “open full view”, the timeline appears.  
  *Caption:* The timeline shows test-first in black and white.  
  **Say:** The timeline shows it step by step. Let's go through the test runs from oldest to newest.

- *Screen:* Spotlight on a red test run. **Comes several times, one click per test run**, alternating with green.  
  *Caption:* ❌ Tests red – the new test fails, as planned  
  **Say:** Red: the new test fails. That's how it should be.

- *Screen:* Spotlight on a green test run.  
  *Caption:* ✅ Tests green  
  **Say:** Green: now the code is there.

- *Screen:*   
  *Caption:* Trust through observability, not through hope.  
  **Say:** I don't have to trust the agent blindly. I can look at what it did.

⏸ Next (teleprompter only): **Demo 4 · AI draft**

### Demo 4 · AI draft (plan: until 06:30)

- *Screen:* Title card, then the report list.  
  *Caption:* The report list. It refreshes every 2 seconds.  
  **Say:** Now the actual app: reports. Three are published, one is a draft – all by humans.

- *Screen:* The Claude window slides in on the right, the prompt is typed.  
  *Caption:* The autopilot plays Claude: real MCP server, real tool call.  
  **Say:** On the right the autopilot plays the chat with Claude. The prompt is completely normal: “Create a report: revenue Q3 by region”.

- *Screen:* The tool call with its arguments appears. Nothing is sent yet – explain first, then click.  
  *Caption:* Tool call create_report_draft: Q3, completed orders, by region.  
  **Say:** This becomes a tool call with clear arguments: July to September, completed orders only, by region. The AI has exactly four tools – three read, one creates drafts.

- *Screen:* The real MCP server answers, “✓ Draft #… created”.  
  *Caption:* ✓ Draft created – status Draft, created by ai.  
  **Say:** The MCP server answers: draft created, status Draft, created by ai.

- *Screen:* The new 🤖 AI draft row lights up, spotlight on it.  
  *Caption:* 🤖 AI draft – appears without a reload. The AI cannot publish.  
  **Say:** There it is, marked as an AI draft. The AI cannot publish – there's no tool for that.

⏸ Next (teleprompter only): **Demo 5 · A human decides**

### Demo 5 · A human decides (plan: until 06:30)

- *Screen:* Title card; the cursor opens the draft, spotlight on the filters.  
  *Caption:* A human checks the numbers: filters …  
  **Say:** Now it's my turn. First the filters: is the period right, is the status right?

- *Screen:* Spotlight on the bars.  
  *Caption:* … distribution …  
  **Say:** Then the distribution: does it look plausible?

- *Screen:* Spotlight on the table.  
  *Caption:* … and totals.  
  **Say:** And the totals. Only when they add up do I publish.

- *Screen:* Back to the list, the cursor clicks “Publish”. Green frame “Your click” around **“Yes, publish”**. **You click with the real mouse** – no time limit.  
  *Caption:* Now a human decides: click “Yes, publish”.  
  **Say:** Everything so far ran automatically. The AI can't make this click – so I make it. Now click “Yes, publish”.

- *Screen:* Confetti, badge “Published”, “published by: human”.  
  *Caption:* Published – by a human. The AI only drafted.  
  **Say:** Published – and the list says: by a human.

- *Screen:* Only if you clicked “Cancel”.  
  *Caption:* Not published – that's a decision too.  
  **Say:** Not published – that's a decision too, and it stays with the human.

- *Screen:* The chat window shows the **real** `tools/list` answer: four tools, none to publish.  
  *Caption:* The MCP server's real tool list: no tool to publish.  
  **Say:** And if I ask Claude to publish by itself? Here is the server's real tool list: four tools, none to publish. The AI did 90 percent of the work – the 10 percent that carry responsibility stay with the human.

⏸ Next (teleprompter only): **Slide 5 · Where does the human sit?**

### Slide 5 · Where does the human sit? (plan: until 07:45)

- *Slide shows:* Three positions on a line, still grey  
  **Say:** The demo shows a stance. You can put the human in three places.

- *Slide shows:* Left: everywhere – approve every step  
  **Say:** Left: everywhere. The human approves every single step. Sounds safe, but doesn't scale – after the twentieth dialog you just click “Yes”.

- *Slide shows:* Right: nowhere – “hands-off”  
  **Say:** Right: nowhere. Completely hands-off – agents plan, build and merge on their own. That's fast. But when something goes wrong, nobody knows what happened.

- *Slide shows:* Middle: at the gates – intent · merge · publish  
  **Say:** In Prague I mostly saw the middle. At David Golverdingen's, humans review the plans, and Kajetan Duszyński said it in four words: “AI drafts, humans publish.”

- *Slide shows:* Not everywhere. Not nowhere. At the gates.  
  **Say:** Not everywhere, not nowhere: at the gates. At the intent, at the merge and at publishing – where responsibility arises.

⏸ Next (teleprompter only): **Slide 6 · What AI does to our heads**

### Slide 6 · What AI does to our heads (plan: until 09:00)

- *Slide shows:* Two columns: the trap · what helps  
  **Say:** That leaves the question of what this does to us. Three traps I notice in myself.

- *Slide shows:* Trap 1: context switching (Susanne B. L. Hou)  
  **Say:** First: context switching. Susanne Hou gave a whole talk on focus in Prague. With agents it gets more extreme: three run in parallel, and every question pulls me out of my thoughts.

- *Slide shows:* Helps: focus islands  
  **Say:** What helps are focus islands: separate thinking time from review time, and answer questions in batches.

- *Slide shows:* Trap 2: rubber-stamp fatigue  
  **Say:** Second: rubber-stamp fatigue. After the twentieth good result you stop reading properly.

- *Slide shows:* Helps: small diffs, read the tests first  
  **Say:** Small diffs help, reading the tests first, and deciding beforehand what I'll check.

- *Slide shows:* Trap 3: from author to editor  
  **Say:** Third: we go from author to editor. Writing less ourselves, judging more – at first that feels like losing control.

- *Slide shows:* Helps: judging is the work  
  **Say:** But judging is the work. And throwing away a draft is not failure.

- *Slide shows:* Control also means steering your own attention.  
  **Say:** Control also means steering your own attention.

⏸ Next (teleprompter only): **Slide 7 · Closing**

### Slide 7 · Closing (plan: until 10:00)

- *Slide shows:* Robot asks: “May I publish now?”  
  **Say:** If you take three things home: specify first, then generate. Make gates visible – a word, a button, a red test. And enforce limits with architecture, not with prompts.

- *Slide shows:* Human answers: “No. But thanks for the draft.”  
  **Say:** And this is what it looks like at its best: the agent asks “May I publish now?” – and the human says: “No. But thanks for the draft.”

- *Slide shows:* Quote: we don't master AI by slowing it down …  
  **Say:** We don't master AI by slowing it down. We master it by deciding where it stops and the human begins. Thank you!

The last slide stays up for questions. **Esc** ends the autopilot.

## If something goes wrong

| Problem | What happens / what you do |
|---|---|
| A demo step fails | A yellow line “… skipped: …”, then the next part. Keep talking. |
| Demo 4 fails (MCP) | Demo 5 is skipped too. Tell the story, show the screenshots `demo\screenshots\05`/`06`. |
| You lose your thread | Read the teleprompter; nothing moves on without your click. |
| A question about an earlier slide | ← (only within the slide blocks 1–4 and 5–7). |
| Nothing starts at all | Close the terminal, open `controlling-the-ai-chaos.pptx`, run the demo by hand following `demo-runbook.md`. |

## Links for the call chat

At the end (or at the first question about the spec), paste the English block from
[`docs/talk/links.md`](talk/links.md) into the meeting chat: spec, review, skill, rules, the code behind the gates and
the sources from Prague. The repo links only work once the repo is public.

## After a rehearsal

Every rehearsal leaves an AI report behind. So before the talk, always:

```powershell
pwsh scripts/demo-reset.ps1
pwsh scripts/demo-check.ps1
```
