// Slides of the talk "Controlling the (AI) Chaos" (spec 004, US 6, US 9–11), drawn by the autopilot in its own browser
// window. Same content as docs/talk/controlling-the-ai-chaos.pptx, in German or English (window.__apLang); images are
// served by the autopilot under /__autopilot/.
// apSlides.show(n, step, animate) is idempotent: elements with data-s="k" are visible from step k on, data-lit="k"
// lights up from step k on, data-dim="k" steps back from step k on. Going back re-renders a smaller step without animation.
(() => {
    if (window.apSlides) return;
    const speed = window.__apSpeed || 1;
    const ms = n => n / speed;
    const t = (de, en) => window.__apLang === 'en' ? en : de;
    const A = '/__autopilot/';
    const EASE = 'cubic-bezier(.16,1,.3,1)';

    const css = `
#ap-slides { position: fixed; inset: 0; z-index: 2147482500; overflow: hidden; color: #f8fafc;
  font-family: 'Segoe UI', system-ui, sans-serif; opacity: 0; transition: opacity .6s; pointer-events: none;
  background: radial-gradient(circle at 15% 10%, #3b1d6e 0, transparent 45%), radial-gradient(circle at 90% 90%, #6b1d4f 0, transparent 45%), #0f0c1d; }
#ap-slides.show { opacity: 1; }
#ap-slides.still * { transition: none !important; animation: none !important; }
.sl { position: absolute; inset: 0; padding: 6vh 6vw; display: flex; flex-direction: column; transition: opacity .7s, transform .7s ${EASE}; }
.sl.out { opacity: 0; transform: scale(.97); }
.sl h1 { font-size: clamp(2rem, 4.2vw, 4.6rem); font-weight: 800; margin: 0 0 3vh; letter-spacing: -.02em; color: #f5f3ff; text-wrap: balance; }
.sl .num { position: absolute; right: 4.2vw; bottom: 2.6vh; font-size: 1.2rem; color: #c4b5fd; }
[data-s] { opacity: 0; transform: translateY(24px); transition: opacity .7s, transform .7s ${EASE}, filter .6s; }
[data-s].on { opacity: 1; transform: none; }
[data-s].on.dim { opacity: .38; filter: saturate(.3); }
.src { font-size: clamp(1rem, 1.15vw, 1.25rem); color: #c4b5fd; margin-top: 1.4vh; font-style: italic; }
.punch { margin-top: auto; text-align: center; font-size: clamp(1.8rem, 3.2vw, 3.6rem); font-weight: 800; line-height: 1.2; text-wrap: balance; }
.punch em { font-style: normal; color: #fb923c; }
.ap-card { background: #1c1533; border: 1px solid rgba(196,181,253,.22); border-radius: 22px; padding: 3.5vh 2.2vw;
  box-shadow: 0 18px 40px rgba(0,0,0,.35); }

/* 1 · Title: the comic */
.s1 { padding: 0; align-items: center; justify-content: center; }
.s1-frame { position: relative; width: min(90vw, 128vh); aspect-ratio: 1536 / 1024; }
.s1-frame img { width: 100%; height: 100%; display: block; border-radius: 8px; box-shadow: 0 24px 60px rgba(0,0,0,.5); }
.s1-sub { position: absolute; left: 0; right: 0; bottom: 0; padding: 4vh 6vw 2vh; text-align: center; text-wrap: balance;
  font-size: clamp(1.6rem, 2.6vw, 3rem); font-weight: 800; line-height: 1.15;
  background: linear-gradient(transparent, rgba(10,8,25,.9) 45%); }
.s1-sub small { display: block; font-size: .45em; font-weight: 500; color: #ddd6fe; margin-top: .8vh; }

/* 2 · The chaos in numbers */
.s2-grid { display: grid; grid-template-columns: 1.1fr 1fr; gap: 3vw; align-items: stretch; }
.s2 .big { font-size: clamp(5rem, 12vw, 13rem); font-weight: 900; line-height: .9; color: #fb923c; }
.s2 .lbl { font-size: clamp(1.4rem, 2vw, 2.2rem); font-weight: 700; margin-top: 1vh; text-wrap: balance; }
.s2 .bars { margin-top: 2.5vh; display: grid; gap: 1vh; font-size: clamp(1rem, 1.3vw, 1.4rem); }
.s2 .bar { height: 2.6vh; border-radius: 8px; background: linear-gradient(90deg, #a78bfa, #f472b6); width: 1.6%; transition: width 2.2s ${EASE}; }
.s2 .bar.grow { width: 100%; }
.s2 h2 { font-size: clamp(1.8rem, 2.6vw, 3rem); margin: 0 0 2vh; color: #c4b5fd; }
.s2 p { font-size: clamp(1.3rem, 1.8vw, 2.1rem); line-height: 1.35; margin: 0 0 2vh; }

/* 3 · Staircase */
.s3-stairs { position: relative; flex: 1; display: grid; grid-template-columns: repeat(6, 1fr); gap: 1.2vw; align-items: end; margin-bottom: 2vh; }
.stair { border-radius: 16px 16px 6px 6px; padding: 2vh 1vw; transform-origin: bottom; display: flex; flex-direction: column; gap: .6vh;
  font-size: clamp(.95rem, 1.25vw, 1.45rem); line-height: 1.25; box-shadow: 0 16px 40px rgba(0,0,0,.35); }
.stair[data-s] { transform: scaleY(.2) translateY(40px); }
.stair[data-s].on { transform: none; }
.stair b { font-size: 1.15em; text-wrap: balance; } .stair .n { font-size: 2.2em; font-weight: 900; }
.stair .who { margin-top: auto; font-size: .75em; color: rgba(255,255,255,.72); font-style: italic; }
.stair.soft { background: linear-gradient(180deg, #b45309, #78350f); }
.stair.hard { background: linear-gradient(180deg, #15803d, #14532d); }
.s3-brackets { display: grid; grid-template-columns: 1fr 1fr; gap: 1.2vw; font-size: clamp(1.1rem, 1.6vw, 1.8rem); font-weight: 700; text-align: center; }
.s3-brackets div { border-top: 4px solid; padding-top: 1vh; }
.s3-brackets .soft { border-color: #f59e0b; color: #fcd34d; } .s3-brackets .hard { border-color: #22c55e; color: #86efac; }
.s3 .punch { margin-top: 2vh; }

/* 4 · Four talks, one app */
.s4-row { display: grid; grid-template-columns: repeat(4, 1fr); gap: 1.6vw; align-items: start; margin-top: 5vh; }
.gate { position: relative; display: flex; flex-direction: column; gap: 1.4vh; font-size: clamp(1rem, 1.35vw, 1.55rem); }
.gate .ic { font-size: 3.2em; line-height: 1; }
.gate b { font-size: 1.3em; text-wrap: balance; }
.gate .tor { color: #86efac; font-weight: 700; text-wrap: balance; }
.gate .const { font-size: .85em; opacity: .85; text-wrap: balance; }
.gate .who { margin-top: 2vh; color: #c4b5fd; font-style: italic; }
.gate .live { position: absolute; top: 1.6vh; right: 1.2vw; background: #dc2626; color: #fff; font-weight: 800; font-size: .8em; padding: .2em .6em; border-radius: 8px; }
.s4-band { margin-top: auto; display: flex; gap: 1.5vw; align-items: center; font-size: clamp(1.1rem, 1.6vw, 1.8rem); padding: 2vh 2vw;
  border-radius: 18px; background: #16223a; border: 1px solid rgba(56,189,248,.4); }
.s4-band .ic { font-size: 2em; }

/* 5 · Where does the human sit? */
.s5-line { position: relative; flex: 1; display: grid; grid-template-columns: 1fr 1.25fr 1fr; gap: 2vw; align-items: center; }
.s5-line::before { content: ''; position: absolute; z-index: 0; left: 4%; right: 4%; top: 50%; height: 6px; border-radius: 3px;
  background: linear-gradient(90deg, #ef4444, #22c55e 50%, #ef4444); opacity: .5; }
.pos { position: relative; z-index: 1; text-align: center; padding: 3vh 1.5vw; filter: grayscale(1) brightness(.6);
  transition: filter .8s, transform .8s ${EASE}, box-shadow .8s; font-size: clamp(1rem, 1.4vw, 1.6rem); }
.pos b { display: block; font-size: 1.8em; margin-bottom: 1vh; }
.pos .what { font-weight: 700; color: #fcd34d; margin-bottom: 1vh; text-wrap: balance; }
.pos.lit { filter: none; }
.pos.middle.lit { transform: scale(1.06); box-shadow: 0 0 0 4px #22c55e, 0 18px 50px rgba(34,197,94,.35); }
.pos.middle.lit .what { color: #86efac; }

/* 6 · What AI does to our heads */
.s6-table { flex: 1; display: grid; grid-template-columns: 1fr 1fr; grid-template-rows: auto repeat(3, 1fr); align-content: center;
  gap: 1.6vh 2vw; font-size: clamp(1rem, 1.4vw, 1.6rem); line-height: 1.3; }
.s6-head { font-weight: 800; font-size: 1.2em; letter-spacing: .04em; text-transform: uppercase; }
.s6-head.trap { color: #fca5a5; } .s6-head.help { color: #86efac; }
.s6-table .ap-card { padding: 2vh 1.6vw; display: flex; gap: 1.2vw; align-items: center; }
.s6-table .ap-card .ic { font-size: 1.8em; }
.s6-table .trap.ap-card { border-color: rgba(248,113,113,.45); } .s6-table .help.ap-card { border-color: rgba(74,222,128,.45); }
.s6-table small { display: block; color: #c4b5fd; font-style: italic; margin-top: .4vh; }
.s6 .punch { margin-top: 3vh; font-size: clamp(1.6rem, 2.8vw, 3.2rem); }

/* 7 · Closing */
.s7-grid { flex: 1; display: grid; grid-template-columns: 1.3fr 1fr; gap: 4vw; align-items: center; }
.s7-quote { font-size: clamp(2rem, 3.4vw, 3.9rem); font-weight: 800; line-height: 1.2; text-wrap: balance; }
.s7-quote em { font-style: normal; color: #f9a8d4; }
.s7-chat { display: grid; gap: 4vh; }
.s7-msg { display: flex; gap: 1.2vw; align-items: center; font-size: clamp(1.2rem, 1.8vw, 2.1rem); }
.s7-msg img { width: clamp(70px, 7vw, 130px); }
.s7-msg .bubble { padding: 1.6vh 1.4vw; border-radius: 20px; background: #1c1533; border: 1px solid rgba(196,181,253,.3); text-wrap: balance; }
.s7-msg.human { flex-direction: row-reverse; justify-content: flex-start; }
.s7-repo { position: absolute; left: 0; right: 0; bottom: 4.5vh; text-align: center; font-size: clamp(1rem, 1.3vw, 1.4rem); color: #c4b5fd; letter-spacing: .01em; }
.s7-repo b { color: #f5f3ff; font-weight: 600; }
.s7-msg.human .bubble { background: #12301f; border-color: rgba(34,197,94,.5); font-weight: 700; }
`;

    const deck = {
        1: { steps: 1,
            html: () => `<div class="s1-frame"><img src="${A}titelbild.png" alt="">
                   <div class="s1-sub">${t('Wo der Mensch in der KI-getriebenen Entwicklung hingehört', 'Where humans belong in AI-driven development')}
                     <small>Dimitris Garofalakis · ${t('Impulse von der Update Conference Prague 2026', 'Takeaways from Update Conference Prague 2026')}</small></div></div>` },
        2: { steps: 4,
            html: () => `<h1>${t('Das Chaos in Zahlen', 'The chaos in numbers')}</h1>
                   <div class="s2-grid">
                     <div class="ap-card" data-s="1"><div class="big"><span class="count">60</span>×</div>
                       <div class="lbl">${t('mehr Commits pro Woche auf GitHub', 'more commits per week on GitHub')}</div>
                       <div class="bars"><div>${t('20 Mio.', '20 million')}</div><div class="bar"></div><div>${t('1,2 Mrd. (ca. Sommer 2026)', '1.2 billion (around summer 2026)')}</div><div class="bar grow-me"></div></div>
                       <div class="src">Simona Toader, „Building Software with AI Done Right“</div></div>
                     <div class="ap-card" data-s="2"><h2>${t('Jevons-Paradoxon', 'Jevons paradox')}</h2>
                       <p>${t('Wird etwas effizienter, wird mehr davon verbraucht, nicht weniger.', 'When something becomes more efficient, more of it gets used, not less.')}</p>
                       <p data-s="3">${t('KI spart uns keine Arbeit: Sie erzeugt mehr Output, den jemand beurteilen muss.', 'AI doesn’t save us work: it creates more output that someone has to judge.')}</p>
                       <div class="src">David Golverdingen, „Adoption is the hard part“</div></div>
                   </div>
                   <div class="punch" data-s="4">${t('Der Engpass ist nicht mehr das Schreiben. Sondern das <em>Entscheiden</em>.', 'The bottleneck is no longer writing. It’s <em>deciding</em>.')}</div>`,
            onStep(el, step, animate) {
                const bar = el.querySelector('.grow-me'), count = el.querySelector('.count');
                bar.classList.toggle('grow', step >= 1);
                if (step === 1 && animate) {
                    const t0 = performance.now();
                    const tick = now => {
                        const p = Math.min(1, (now - t0) / ms(2200));
                        count.textContent = Math.max(1, Math.round(60 * (1 - Math.pow(1 - p, 3))));
                        if (p < 1) requestAnimationFrame(tick);
                    };
                    requestAnimationFrame(tick);
                } else count.textContent = '60';
            } },
        3: { steps: 9,
            html: () => `<h1>${t('Wie die Branche Kontrolle sucht', 'How the industry seeks control')}</h1>
                   <div class="s3-stairs">
                     ${[['1', t('Anweisungen & Skills', 'Instructions & skills'), t('Skill-Katalog, CLAUDE.md', 'Skill catalogue, CLAUDE.md'), 'Toader', 2, 'soft', 44],
                        ['2', t('Specs vor Code', 'Specs before code'), t('Spec Kit: Constitution → Spec → Agent', 'Spec Kit: constitution → spec → agent'), 'Toader', 3, 'soft', 52],
                        ['3', 'Governance', t('Tool von >2 Personen genutzt → melden', 'Tool used by >2 people → report it'), 'Golverdingen', 4, 'soft', 60],
                        ['4', t('Tests zuerst', 'Tests first'), t('Agent lässt erst rote Tests laufen', 'Agent runs red tests first'), 'Toader', 6, 'hard', 70],
                        ['5', t('Fähigkeiten begrenzen', 'Limit capabilities'), '“The server sets the limits, not the model.”', 'Duszyński', 7, 'hard', 80],
                        ['6', t('Beobachtbarkeit', 'Observability'), t('Hooks und Flight Recorder für den Agent-Loop', 'Hooks and a flight recorder for the agent loop'), 'Nasarre', 8, 'hard', 90]]
                        .map(([n, ti, d, w, s, k, h]) => `<div class="stair ${k}" data-s="${s}" style="height:${h}%"><span class="n">${n}</span><b>${ti}</b><span>${d}</span><span class="who">${w}</span></div>`).join('')}
                   </div>
                   <div class="s3-brackets"><div class="soft" data-s="5">${t('weich: Absprachen', 'soft: agreements')}</div><div class="hard" data-s="9">${t('hart: im System verankert', 'hard: built into the system')}</div></div>
                   <div class="punch" data-s="9">${t('Prompts sind Bitten. <em>Architektur ist Durchsetzung.</em>', 'Prompts are requests. <em>Architecture is enforcement.</em>')}</div>` },
        4: { steps: 6,
            html: () => `<h1>${t('Vier Talks, eine App: Mini-Reports', 'Four talks, one app: Mini-Reports')}</h1>
                   <div class="s4-row">
                     ${[['📝', 'Spec + Review', t('Tor: Mensch schreibt „approved“', 'Gate: a human writes “approved”'), 'Toader · Golverdingen', 2, false, t('Constitution: „AI drafts, humans decide“', 'Constitution: “AI drafts, humans decide”')],
                        ['🔁', t('Agent‑Loop, test‑first', 'Agent loop, test‑first'), t('Tor: rot → grün, Commits prüfen', 'Gate: red → green, review commits'), 'Toader', 3, false],
                        ['🤖', t('KI-Entwurf per MCP', 'AI draft via MCP'), t('Tor: kein Tool zum Veröffentlichen', 'Gate: no tool to publish'), 'Duszyński', 4, true],
                        ['🧑', t('Mensch veröffentlicht', 'A human publishes'), t('Tor: Klick auf „Veröffentlichen“', 'Gate: click on “Publish”'), 'Duszyński: “AI drafts, humans publish.”', 5, true]]
                        .map(([i, ti, g, w, s, live, c]) => `<div class="ap-card gate" data-s="${s}">${live ? '<span class="live">LIVE</span>' : ''}<span class="ic">${i}</span><b>${ti}</b>${c ? `<span class="const">${c}</span>` : ''}<span class="tor">${g}</span><span class="who">${w}</span></div>`).join('')}
                   </div>
                   <div class="s4-band" data-s="6"><span class="ic">✈️</span><span><b>Flight Recorder:</b> ${t('Jeder Tool-Aufruf wird per Hook mitgeschrieben. 33 Aufrufe, 3 × rot → grün.', 'Every tool call is recorded by a hook. 33 calls, 3 × red → green.')} <i>Nasarre</i></span></div>` },
        5: { steps: 5,
            html: () => `<h1>${t('Wo sitzt der Mensch?', 'Where does the human sit?')}</h1>
                   <div class="s5-line">
                     <div class="ap-card pos" data-s="1" data-lit="2"><b>${t('Überall', 'Everywhere')}</b><div class="what">${t('Jeden Schritt freigeben', 'Approve every step')}</div><div>${t('Skaliert nicht und endet im Abnicken.', 'Doesn’t scale and ends in rubber-stamping.')}</div></div>
                     <div class="ap-card pos middle" data-s="1" data-lit="4"><b>${t('An den Toren', 'At the gates')}</b><div class="what">${t('Absicht · Merge · Veröffentlichen', 'Intent · merge · publish')}</div><div>${t('Der Mensch entscheidet dort, wo Verantwortung entsteht.', 'The human decides where responsibility arises.')}</div></div>
                     <div class="ap-card pos" data-s="1" data-lit="3"><b>${t('Nirgends', 'Nowhere')}</b><div class="what">${t('„Hands-off“', '“Hands-off”')}</div><div>${t('Agents planen, bauen und mergen allein. Schnell, bis niemand mehr weiß, was passiert ist.', 'Agents plan, build and merge on their own. Fast, until nobody knows what happened.')}</div></div>
                   </div>
                   <div class="punch" data-s="5">${t('Nicht überall. Nicht nirgends. <em>An den Toren.</em>', 'Not everywhere. Not nowhere. <em>At the gates.</em>')}</div>` },
        6: { steps: 8,
            html: () => `<h1>${t('Was KI mit unserem Kopf macht', 'What AI does to our heads')}</h1>
                   <div class="s6-table">
                     <div class="s6-head trap" data-s="1">${t('Die Falle', 'The trap')}</div><div class="s6-head help" data-s="1">${t('Was hilft', 'What helps')}</div>
                     <div class="ap-card trap" data-s="2" data-dim="4"><span class="ic">🔀</span><span><b>${t('Kontextwechsel', 'Context switching')}</b> ${t('Mehrere Agents arbeiten parallel, jede Rückfrage reißt dich aus dem Gedanken.', 'Several agents work in parallel, every question pulls you out of your thoughts.')}<small>Susanne B. L. Hou</small></span></div>
                     <div class="ap-card help" data-s="3" data-dim="4"><span class="ic">🏝️</span><span>${t('Fokus-Inseln: Denkzeit und Prüfzeit trennen, Rückfragen gebündelt abarbeiten.', 'Focus islands: separate thinking time from review time, answer questions in batches.')}</span></div>
                     <div class="ap-card trap" data-s="4" data-dim="6"><span class="ic">😴</span><span><b>${t('Abnick-Müdigkeit', 'Rubber-stamp fatigue')}</b> ${t('Nach dem 20. guten Ergebnis liest man nur noch quer.', 'After the 20th good result you only skim.')}</span></div>
                     <div class="ap-card help" data-s="5" data-dim="6"><span class="ic">🔎</span><span>${t('Kleine Diffs, zuerst die Tests lesen, vorher festlegen, was geprüft wird.', 'Small diffs, read the tests first, decide beforehand what gets checked.')}</span></div>
                     <div class="ap-card trap" data-s="6" data-dim="8"><span class="ic">✍️</span><span><b>${t('Vom Autor zum Lektor', 'From author to editor')}</b> ${t('Weniger selbst schreiben, mehr beurteilen. Das fühlt sich erst wie Kontrollverlust an.', 'Write less yourself, judge more. At first that feels like losing control.')}</span></div>
                     <div class="ap-card help" data-s="7" data-dim="8"><span class="ic">⚖️</span><span>${t('Urteilen ist die Arbeit. Einen Entwurf zu verwerfen ist kein Scheitern.', 'Judging is the work. Discarding a draft is not failure.')}</span></div>
                   </div>
                   <div class="punch" data-s="8">${t('Kontrolle heißt auch, die eigene <em>Aufmerksamkeit</em> zu steuern.', 'Control also means steering your own <em>attention</em>.')}</div>` },
        7: { steps: 3,
            html: () => `<div class="s7-grid">
                     <div><div class="s7-quote" data-s="3">${t('„Wir beherrschen KI nicht, indem wir sie bremsen. Sondern indem wir entscheiden, <em>wo sie aufhört und der Mensch beginnt.</em>“', '“We don’t master AI by slowing it down. We master it by deciding <em>where it stops and the human begins.</em>”')}</div>
                       </div>
                     <div class="s7-chat">
                       <div class="s7-msg" data-s="1"><img src="${A}robot.png" alt=""><div class="bubble">${t('Darf ich jetzt veröffentlichen?', 'May I publish now?')}</div></div>
                       <div class="s7-msg human" data-s="2"><img src="${A}user.png" alt=""><div class="bubble">${t('Nein. Aber danke für den Entwurf.', 'No. But thanks for the draft.')}</div></div>
                     </div>
                   </div>
                   <div class="s7-repo" data-s="3">${t('Folien, Spec & Code', 'Slides, spec & code')}: <b>${window.__apRepo ?? ''}</b></div>` },
    };

    let layer = null, current = 0, currentEl = null;

    function ensure() {
        if (layer && document.body.contains(layer)) return;
        const style = document.createElement('style');
        style.textContent = css;
        document.head.appendChild(style);
        layer = document.createElement('div');
        layer.id = 'ap-slides';
        document.body.appendChild(layer);
        current = 0;
        currentEl = null;
    }

    function apply(el, slide, step, animate) {
        el.querySelectorAll('[data-s]').forEach(e => e.classList.toggle('on', step >= +e.dataset.s));
        el.querySelectorAll('[data-lit]').forEach(e => e.classList.toggle('lit', step >= +e.dataset.lit));
        el.querySelectorAll('[data-dim]').forEach(e => e.classList.toggle('dim', step >= +e.dataset.dim));
        slide.onStep?.(el, step, animate);
    }

    window.apSlides = {
        show(n, step, animate) {
            ensure();
            const slide = deck[n];
            layer.classList.toggle('still', !animate);
            if (n !== current) {
                const old = currentEl;
                currentEl = document.createElement('div');
                currentEl.className = `sl s${n} out`;
                currentEl.innerHTML = slide.html() + (n > 1 ? `<div class="num">${n}</div>` : '');
                layer.appendChild(currentEl);
                apply(currentEl, slide, 0, false);
                if (old) { old.classList.add('out'); setTimeout(() => old.remove(), 800); }
                current = n;
                void currentEl.offsetWidth;
                currentEl.classList.remove('out');
                // Let the slide fade in before the first step animates.
                const el = currentEl;
                setTimeout(() => apply(el, slide, step, animate), animate ? ms(350) : 0);
            } else {
                apply(currentEl, slide, step, animate);
            }
            requestAnimationFrame(() => layer.classList.add('show'));
            if (!animate) setTimeout(() => layer.classList.remove('still'), 50);
        },

        hide() {
            if (!layer) return;
            layer.classList.remove('show');
        },
    };
})();
