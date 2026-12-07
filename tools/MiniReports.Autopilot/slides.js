// Slides of the talk "Controlling the (AI) Chaos" (spec 004, US 6), drawn by the autopilot in its own browser window.
// Same content as docs/talk/controlling-the-ai-chaos.pptx; images are served by the autopilot under /__autopilot/.
// apSlides.show(n, step, animate) is idempotent: elements with data-s="k" are visible from step k on, data-lit="k"
// lights up from step k on. Going back re-renders a smaller step without animation.
(() => {
    if (window.apSlides) return;
    const speed = window.__apSpeed || 1;
    const ms = n => n / speed;
    const A = '/__autopilot/';

    const css = `
#ap-slides { position: fixed; inset: 0; z-index: 2147482500; overflow: hidden; color: #f8fafc;
  font-family: 'Segoe UI', system-ui, sans-serif; opacity: 0; transition: opacity .6s; pointer-events: none;
  background: radial-gradient(circle at 15% 10%, #3b1d6e 0, transparent 45%), radial-gradient(circle at 90% 90%, #6b1d4f 0, transparent 45%), #0f0c1d; }
#ap-slides.show { opacity: 1; }
#ap-slides.still * { transition: none !important; animation: none !important; }
.sl { position: absolute; inset: 0; padding: 6vh 6vw; display: flex; flex-direction: column; transition: opacity .7s, transform .7s; }
.sl.out { opacity: 0; transform: scale(.97); }
.sl h1 { font-size: clamp(2rem, 4.2vw, 4.6rem); font-weight: 800; margin: 0 0 3vh; letter-spacing: -.01em;
  background: linear-gradient(90deg, #fff, #d8b4fe 60%, #f9a8d4); -webkit-background-clip: text; background-clip: text; color: transparent; }
.sl .num { position: absolute; right: 2.5vw; bottom: 2.5vh; font-size: 1.1rem; opacity: .45; }
[data-s] { opacity: 0; transform: translateY(24px); transition: opacity .7s, transform .7s cubic-bezier(.2,.9,.3,1.1); }
[data-s].on { opacity: 1; transform: none; }
.src { font-size: clamp(.9rem, 1.1vw, 1.2rem); opacity: .65; margin-top: 1.2vh; font-style: italic; }
.punch { margin-top: auto; text-align: center; font-size: clamp(1.8rem, 3.2vw, 3.6rem); font-weight: 800; line-height: 1.2; }
.punch em { font-style: normal; color: #fb923c; }
.ap-card { background: rgba(255,255,255,.06); border: 1px solid rgba(255,255,255,.14); border-radius: 22px; padding: 3.5vh 2.2vw;
  box-shadow: 0 20px 50px rgba(0,0,0,.35); backdrop-filter: blur(6px); }

body:has(#ap-slides.show) .ap-gate { top: 2.5vh; font-size: 1.1rem; padding: .45em .9em; opacity: .92; }

/* 1 · Titelbild */
.s1 { padding: 0; align-items: center; justify-content: center; }
.s1-frame { position: relative; width: min(100vw, 150vh); aspect-ratio: 1536 / 1024; transition: transform 1.4s cubic-bezier(.45,0,.2,1); }
.s1-frame img { width: 100%; height: 100%; display: block; border-radius: 6px; }
.s1-sub { position: absolute; left: 0; right: 0; bottom: 4vh; text-align: center; font-size: clamp(1.6rem, 2.8vw, 3.2rem); font-weight: 800;
  text-shadow: 0 4px 24px rgba(0,0,0,.9); }
.s1-sub small { display: block; font-size: .45em; font-weight: 500; opacity: .9; margin-top: .6vh; }
.s1-sub { background: linear-gradient(transparent, rgba(10,8,25,.92) 35%); padding: 8vh 0 1vh; bottom: 0; }

/* 2 · Das Chaos in Zahlen */
.s2-grid { display: grid; grid-template-columns: 1.1fr 1fr; gap: 3vw; align-items: stretch; }
.s2 .big { font-size: clamp(5rem, 12vw, 13rem); font-weight: 900; line-height: .9; color: #fb923c; text-shadow: 0 0 40px rgba(251,146,60,.4); }
.s2 .lbl { font-size: clamp(1.4rem, 2vw, 2.2rem); font-weight: 700; margin-top: 1vh; }
.s2 .bars { margin-top: 2.5vh; display: grid; gap: 1vh; font-size: clamp(1rem, 1.3vw, 1.4rem); }
.s2 .bar { height: 2.6vh; border-radius: 8px; background: linear-gradient(90deg, #a78bfa, #f472b6); width: 1.6%; transition: width 2.2s cubic-bezier(.3,0,.2,1); }
.s2 .bar.grow { width: 100%; }
.s2 h2 { font-size: clamp(1.8rem, 2.6vw, 3rem); margin: 0 0 2vh; color: #c4b5fd; }
.s2 p { font-size: clamp(1.3rem, 1.8vw, 2.1rem); line-height: 1.35; margin: 0 0 2vh; }

/* 3 · Treppe */
.s3-stairs { position: relative; flex: 1; display: grid; grid-template-columns: repeat(6, 1fr); gap: 1.2vw; align-items: end; margin-bottom: 2vh; }
.stair { border-radius: 16px 16px 6px 6px; padding: 2vh 1vw; transform-origin: bottom; display: flex; flex-direction: column; gap: .6vh;
  font-size: clamp(.95rem, 1.25vw, 1.45rem); line-height: 1.25; box-shadow: 0 16px 40px rgba(0,0,0,.35); }
.stair[data-s] { transform: scaleY(.2) translateY(40px); }
.stair[data-s].on { transform: none; }
.stair b { font-size: 1.15em; } .stair .n { font-size: 2.2em; font-weight: 900; opacity: .9; }
.stair .who { margin-top: auto; font-size: .85em; opacity: .8; font-style: italic; }
.stair.soft { background: linear-gradient(180deg, #b45309, #78350f); }
.stair.hard { background: linear-gradient(180deg, #15803d, #14532d); }
.s3-brackets { display: grid; grid-template-columns: 1fr 1fr; gap: 1.2vw; font-size: clamp(1.1rem, 1.6vw, 1.8rem); font-weight: 700; text-align: center; }
.s3-brackets div { border-top: 4px solid; padding-top: 1vh; }
.s3-brackets .soft { border-color: #f59e0b; color: #fcd34d; } .s3-brackets .hard { border-color: #22c55e; color: #86efac; }
.s3-axis { position: absolute; left: 0; top: 0; font-size: 1.3rem; opacity: .75; }
.s3 .punch { margin-top: 2vh; }

/* 4 · Vier Talks, eine App */
.s4-row { display: grid; grid-template-columns: repeat(4, 1fr); gap: 1.6vw; flex: 1; align-items: center; }
.gate { position: relative; height: 100%; max-height: 46vh; display: flex; flex-direction: column; gap: 1.4vh; font-size: clamp(1rem, 1.35vw, 1.55rem); }
.gate .ic { font-size: 3.2em; line-height: 1; }
.gate b { font-size: 1.3em; }
.gate .tor { color: #86efac; font-weight: 700; }
.gate .who { margin-top: auto; opacity: .75; font-style: italic; }
.gate .live { position: absolute; top: 1.6vh; right: 1.2vw; background: #dc2626; color: #fff; font-weight: 800; font-size: .8em; padding: .2em .6em;
  border-radius: 8px; animation: s4-live 1.4s ease-in-out infinite; }
@keyframes s4-live { 50% { box-shadow: 0 0 0 8px rgba(220,38,38,.25); } }
.s4-band { margin-top: 3vh; display: flex; gap: 1.5vw; align-items: center; font-size: clamp(1.1rem, 1.6vw, 1.8rem); padding: 2vh 2vw;
  border-radius: 18px; background: linear-gradient(90deg, rgba(56,189,248,.18), rgba(167,139,250,.18)); border: 1px solid rgba(56,189,248,.4); }
.s4-band .ic { font-size: 2em; }

/* 5 · Wo sitzt der Mensch? */
.s5-line { position: relative; flex: 1; display: grid; grid-template-columns: 1fr 1.25fr 1fr; gap: 2vw; align-items: center; }
.s5-line::before { content: ''; position: absolute; left: 4%; right: 4%; top: 50%; height: 6px; border-radius: 3px;
  background: linear-gradient(90deg, #ef4444, #22c55e 50%, #ef4444); opacity: .5; }
.pos { position: relative; text-align: center; padding: 3vh 1.5vw; filter: grayscale(1) brightness(.6); transition: filter .8s, transform .8s, box-shadow .8s;
  font-size: clamp(1rem, 1.4vw, 1.6rem); }
.pos b { display: block; font-size: 1.8em; margin-bottom: 1vh; }
.pos .what { font-weight: 700; color: #fcd34d; margin-bottom: 1vh; }
.pos.lit { filter: none; }
.pos.middle.lit { transform: scale(1.08); box-shadow: 0 0 0 4px #22c55e, 0 0 60px rgba(34,197,94,.5); }
.pos.middle.lit .what { color: #86efac; }

/* 6 · Was KI mit unserem Kopf macht */
.s6-table { display: grid; grid-template-columns: 1fr 1fr; gap: 1.4vh 2vw; font-size: clamp(.95rem, 1.3vw, 1.5rem); line-height: 1.3; }
.s6-head { font-weight: 800; font-size: 1.3em; letter-spacing: .05em; text-transform: uppercase; }
.s6-head.trap { color: #fca5a5; } .s6-head.help { color: #86efac; }
.s6-table .ap-card { padding: 1.4vh 1.4vw; display: flex; gap: 1vw; align-items: center; }
.s6-table .ap-card .ic { font-size: 1.8em; }
.s6-table .trap.ap-card { border-color: rgba(248,113,113,.45); } .s6-table .help.ap-card { border-color: rgba(74,222,128,.45); }
.s6-table small { display: block; opacity: .7; font-style: italic; }
.s6 .punch { margin-top: 2vh; font-size: clamp(1.6rem, 2.6vw, 3rem); }

/* 7 · Abschluss */
.s7-grid { flex: 1; display: grid; grid-template-columns: 1.3fr 1fr; gap: 4vw; align-items: center; }
.s7-quote { font-size: clamp(2rem, 3.4vw, 3.9rem); font-weight: 800; line-height: 1.2; }
.s7-quote em { font-style: normal; color: #f9a8d4; }
.s7-thanks { font-size: clamp(2.4rem, 4.5vw, 5rem); font-weight: 900; margin-top: 4vh; color: #fb923c; }
.s7-chat { display: grid; gap: 4vh; }
.s7-msg { display: flex; gap: 1.2vw; align-items: center; font-size: clamp(1.2rem, 1.8vw, 2.1rem); }
.s7-msg img { width: clamp(70px, 7vw, 130px); }
.s7-msg .bubble { padding: 1.6vh 1.4vw; border-radius: 20px; background: rgba(255,255,255,.1); border: 1px solid rgba(255,255,255,.2); }
.s7-msg.human { flex-direction: row-reverse; text-align: right; }
.s7-msg.human .bubble { background: rgba(34,197,94,.2); border-color: rgba(34,197,94,.5); font-weight: 700; }
`;

    const deck = {
        1: { steps: 4,
            html: `<div class="s1-frame"><img src="${A}titelbild.png" alt=""></div>
                   <div class="s1-sub" data-s="4">Wo der Mensch in der KI-getriebenen Entwicklung hingehört
                     <small>Dimitris Garofalakis · Impulse von der Update Conference Prague 2026</small></div>`,
            // Zoom into the details of the picture: "Delete all? → No", then the "Stay calm" button.
            onStep(el, step) {
                const [x, y, s] = { 2: [0.79, 0.17, 2.6], 3: [0.64, 0.86, 2.6], 4: [0.5, 0.42, 0.92] }[step] ?? [0.5, 0.5, 1];
                el.querySelector('.s1-frame').style.transform = `translate(${(0.5 - x) * s * 100}%, ${(0.5 - y) * s * 100}%) scale(${s})`;
            } },
        2: { steps: 4,
            html: `<h1>Das Chaos in Zahlen</h1>
                   <div class="s2-grid">
                     <div class="ap-card" data-s="1"><div class="big"><span class="count">60</span>×</div>
                       <div class="lbl">mehr Commits pro Woche auf GitHub</div>
                       <div class="bars"><div>20 Mio.</div><div class="bar"></div><div>1,2 Mrd. (ca. Sommer 2026)</div><div class="bar grow-me"></div></div>
                       <div class="src">Simona Toader, „Building Software with AI Done Right“</div></div>
                     <div class="ap-card" data-s="2"><h2>⚙️ Jevons-Paradoxon</h2>
                       <p>Wird etwas effizienter, wird mehr davon verbraucht, nicht weniger.</p>
                       <p data-s="3">KI spart uns keine Arbeit: Sie erzeugt mehr Output, den jemand beurteilen muss.</p>
                       <div class="src">David Golverdingen, „Adoption is the hard part“</div></div>
                   </div>
                   <div class="punch" data-s="4">Der Engpass ist nicht mehr das Schreiben. Sondern das <em>Entscheiden</em>.</div>`,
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
            html: `<h1>Wie die Branche Kontrolle sucht</h1>
                   <div class="s3-stairs">
                     <div class="s3-axis" data-s="1">weich → hart</div>
                     ${[['1', 'Anweisungen & Skills', 'Skill-Katalog, CLAUDE.md', 'Toader', 2, 'soft', 44],
                        ['2', 'Specs vor Code', 'Spec Kit: erst Spezifikation, dann Agent', 'Toader', 3, 'soft', 52],
                        ['3', 'Governance', 'Tool von >2 Personen genutzt → melden', 'Golverdingen', 4, 'soft', 60],
                        ['4', 'Tests zuerst', 'Agent lässt erst rote Tests laufen', 'Toader', 6, 'hard', 70],
                        ['5', 'Fähigkeiten begrenzen', '“The server sets the limits, not the model.”', 'Duszyński', 7, 'hard', 80],
                        ['6', 'Beobachtbarkeit', 'Hooks und Flight Recorder für den Agent-Loop', 'Nasarre', 8, 'hard', 90]]
                        .map(([n, t, d, w, s, k, h]) => `<div class="stair ${k}" data-s="${s}" style="height:${h}%"><span class="n">${n}</span><b>${t}</b><span>${d}</span><span class="who">${w}</span></div>`).join('')}
                   </div>
                   <div class="s3-brackets"><div class="soft" data-s="5">weich: Absprachen</div><div class="hard" data-s="9">hart: im System verankert</div></div>
                   <div class="punch" data-s="9">Prompts sind Bitten. <em>Architektur ist Durchsetzung.</em></div>` },
        4: { steps: 6,
            html: `<h1>Vier Talks, eine App: Mini-Reports</h1>
                   <div class="s4-row">
                     ${[['📝', 'Spec + Review', 'Tor: Mensch schreibt „approved“', 'Toader · Golverdingen', 2, false],
                        ['🔁', 'Agent-Loop, test-first', 'Tor: rot → grün, Commits prüfen', 'Toader', 3, false],
                        ['🤖', 'KI-Entwurf per MCP', 'Tor: kein Tool zum Veröffentlichen', 'Duszyński', 4, true],
                        ['🧑', 'Mensch veröffentlicht', 'Tor: Klick auf „Veröffentlichen“', 'Duszyński: “AI drafts, humans publish.”', 5, true]]
                        .map(([i, t, g, w, s, live]) => `<div class="ap-card gate" data-s="${s}">${live ? '<span class="live">LIVE</span>' : ''}<span class="ic">${i}</span><b>${t}</b><span class="tor">${g}</span><span class="who">${w}</span></div>`).join('')}
                   </div>
                   <div class="s4-band" data-s="6"><span class="ic">✈️</span><span><b>Flight Recorder:</b> Jeder Tool-Aufruf wird per Hook mitgeschrieben. 33 Aufrufe, 3 × rot → grün. <i>Nasarre</i></span></div>` },
        5: { steps: 5,
            html: `<h1>Wo sitzt der Mensch?</h1>
                   <div class="s5-line">
                     <div class="ap-card pos" data-s="1" data-lit="2"><b>Überall</b><div class="what">Jeden Schritt freigeben</div><div>Skaliert nicht und endet im Abnicken.</div></div>
                     <div class="ap-card pos middle" data-s="1" data-lit="4"><b>An den Toren</b><div class="what">Absicht · Merge · Veröffentlichen</div><div>Der Mensch entscheidet dort, wo Verantwortung entsteht.</div></div>
                     <div class="ap-card pos" data-s="1" data-lit="3"><b>Nirgends</b><div class="what">„Hands-off“</div><div>Agents planen, bauen und mergen allein. Schnell, bis niemand mehr weiß, was passiert ist.</div></div>
                   </div>
                   <div class="punch" data-s="5">Nicht überall. Nicht nirgends. <em>An den Toren.</em></div>` },
        6: { steps: 8,
            html: `<h1>Was KI mit unserem Kopf macht</h1>
                   <div class="s6-table">
                     <div class="s6-head trap" data-s="1">Die Falle</div><div class="s6-head help" data-s="1">Was hilft</div>
                     <div class="ap-card trap" data-s="2"><span class="ic">🔀</span><span><b>Kontextwechsel</b> <small>Susanne B. L. Hou</small>Mehrere Agents arbeiten parallel, jede Rückfrage reißt dich aus dem Gedanken.</span></div>
                     <div class="ap-card help" data-s="3"><span class="ic">🏝️</span><span>Fokus-Inseln: Denkzeit und Prüfzeit trennen, Rückfragen gebündelt abarbeiten.</span></div>
                     <div class="ap-card trap" data-s="4"><span class="ic">😴</span><span><b>Abnick-Müdigkeit</b> Nach dem 20. guten Ergebnis liest man nur noch quer.</span></div>
                     <div class="ap-card help" data-s="5"><span class="ic">🔎</span><span>Kleine Diffs, zuerst die Tests lesen, vorher festlegen, was geprüft wird.</span></div>
                     <div class="ap-card trap" data-s="6"><span class="ic">✍️</span><span><b>Vom Autor zum Lektor</b> Weniger selbst schreiben, mehr beurteilen. Das fühlt sich erst wie Kontrollverlust an.</span></div>
                     <div class="ap-card help" data-s="7"><span class="ic">⚖️</span><span>Urteilen ist die Arbeit. Einen Entwurf zu verwerfen ist kein Scheitern.</span></div>
                   </div>
                   <div class="punch" data-s="8">Kontrolle heißt auch, die eigene <em>Aufmerksamkeit</em> zu steuern.</div>` },
        7: { steps: 4,
            html: `<div class="s7-grid">
                     <div><div class="s7-quote" data-s="3">„Wir beherrschen KI nicht, indem wir sie bremsen. Sondern indem wir entscheiden, <em>wo sie aufhört und der Mensch beginnt.</em>“</div>
                       <div class="s7-thanks" data-s="4">Danke! Fragen?</div></div>
                     <div class="s7-chat">
                       <div class="s7-msg" data-s="1"><img src="${A}robot.png" alt=""><div class="bubble">Darf ich jetzt veröffentlichen?</div></div>
                       <div class="s7-msg human" data-s="2"><img src="${A}user.png" alt=""><div class="bubble">Nein. Aber danke für den Entwurf.</div></div>
                     </div>
                   </div>`,
            onStep(el, step, animate) {
                if (step === 4 && animate) window.ap?.confetti();
            } },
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
                currentEl.innerHTML = slide.html + (n > 1 ? `<div class="num">${n}</div>` : '');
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
