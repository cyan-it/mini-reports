// Autopilot effects (spec 004). Injected by the autopilot into its own browser window only; the app never loads this.
// Everything is drawn in an overlay with pointer-events: none, so the presenter's real click still reaches the page,
// and the app's DOM is not changed (except the count-up, which puts the original text back).
(() => {
    if (window.ap) return;
    const speed = window.__apSpeed || 1;
    const ms = n => n / speed;
    const sleep = n => new Promise(r => setTimeout(r, ms(n)));

    const css = `
#ap-root { position: fixed; inset: 0; pointer-events: none; z-index: 2147483000; font-family: 'Segoe UI', system-ui, sans-serif; }
#ap-root * { box-sizing: border-box; }
.ap-caption { position: absolute; left: 50%; bottom: 3vh; transform: translate(-50%, 140%); max-width: 82vw;
  padding: .7em 1.4em; border-radius: 18px; font-size: clamp(1.5rem, 2.2vw, 2.4rem); font-weight: 600; line-height: 1.3;
  color: #fff; background: rgba(17, 24, 39, .86); backdrop-filter: blur(10px); box-shadow: 0 12px 40px rgba(0,0,0,.35);
  border: 1px solid rgba(255,255,255,.15); transition: transform .5s cubic-bezier(.2,.9,.3,1.2), opacity .4s; opacity: 0; text-align: center; }
.ap-caption.show { transform: translate(-50%, 0); opacity: 1; }
.ap-caption.cta { background: linear-gradient(135deg, rgba(190, 24, 93, .92), rgba(124, 58, 237, .92)); }
.ap-caption.warn { background: rgba(180, 83, 9, .92); }
.ap-pill { position: absolute; left: 1.2vw; bottom: 3vh; padding: .45em .9em; border-radius: 999px; font-size: 1rem;
  color: #fff; background: rgba(17, 24, 39, .7); display: flex; gap: .5em; align-items: center; }
.ap-pill[hidden] { display: none; }
.ap-pill .dot { width: .6em; height: .6em; border-radius: 50%; background: rgba(255,255,255,.3); }
.ap-pill .dot.done { background: #a78bfa; } .ap-pill .dot.now { background: #f472b6; box-shadow: 0 0 10px #f472b6; }
.ap-pill .paused { color: #fbbf24; font-weight: 700; }
.ap-cursor { position: absolute; left: 50vw; top: 110vh; width: 44px; height: 44px; transition: left .75s cubic-bezier(.5,0,.2,1), top .75s cubic-bezier(.5,0,.2,1);
  filter: drop-shadow(0 4px 6px rgba(0,0,0,.45)); }
.ap-ripple { position: absolute; width: 20px; height: 20px; margin: -10px 0 0 -10px; border-radius: 50%; border: 4px solid #f472b6;
  animation: ap-ripple .7s ease-out forwards; }
@keyframes ap-ripple { to { transform: scale(5); opacity: 0; } }
.ap-spot { position: absolute; border-radius: 14px; opacity: 0; transition: all .45s cubic-bezier(.3,.9,.3,1);
  box-shadow: 0 0 0 4px #f472b6, 0 0 28px 6px rgba(244,114,182,.7), 0 0 0 200vmax rgba(10, 10, 25, .5); }
.ap-spot.show { opacity: 1; }
.ap-mark { position: absolute; border-radius: 4px; background: rgba(250, 204, 21, .45); mix-blend-mode: multiply;
  border-bottom: 3px solid #eab308; animation: ap-sweep .6s ease-out forwards; clip-path: inset(0 100% 0 0); }
@media (prefers-color-scheme: dark) { .ap-mark { mix-blend-mode: screen; background: rgba(250, 204, 21, .35); } }
@keyframes ap-sweep { to { clip-path: inset(0 0 0 0); } }
.ap-attention { position: absolute; border-radius: 12px; border: 4px solid #22c55e; animation: ap-breathe 1.2s ease-in-out infinite; }
.ap-attention span { position: absolute; left: 50%; top: -2.6em; transform: translateX(-50%); white-space: nowrap; padding: .2em .8em;
  border-radius: 999px; background: #16a34a; color: #fff; font-weight: 700; font-size: 1.4rem; }
@keyframes ap-breathe { 50% { box-shadow: 0 0 0 14px rgba(34,197,94,.25), 0 0 40px rgba(34,197,94,.6); transform: scale(1.04); } }
.ap-title { position: absolute; inset: 0; display: grid; place-items: center; background: rgba(10, 10, 25, .55); backdrop-filter: blur(6px);
  opacity: 0; transition: opacity .45s; }
.ap-title.show { opacity: 1; }
.ap-title .card { text-align: center; color: #fff; transform: translateY(20px) scale(.96); transition: transform .6s cubic-bezier(.2,.9,.3,1.2); }
.ap-title.show .card { transform: none; }
.ap-title .num { font-size: 1.6rem; letter-spacing: .3em; text-transform: uppercase; color: #f9a8d4; }
.ap-title .name { font-size: clamp(3rem, 7vw, 6.5rem); font-weight: 800; line-height: 1.05;
  background: linear-gradient(90deg, #fff, #c4b5fd, #f9a8d4); -webkit-background-clip: text; background-clip: text; color: transparent; }
.ap-title .sub { font-size: 1.8rem; opacity: .85; margin-top: .4em; }
.ap-chat { position: absolute; right: 2vw; top: 22vh; width: min(560px, 42vw); border-radius: 18px; overflow: hidden; color: #111827;
  background: #fff; box-shadow: 0 24px 60px rgba(0,0,0,.4); transform: translateX(120%); transition: transform .6s cubic-bezier(.2,.9,.3,1.1);
  font-size: 1.25rem; }
.ap-chat.show { transform: none; }
.ap-chat header { padding: .7em 1em; background: linear-gradient(135deg, #d97757, #c2410c); color: #fff; font-weight: 700; }
.ap-chat header small { display: block; font-weight: 400; opacity: .9; font-size: .8em; }
.ap-chat .body { padding: 1em; display: flex; flex-direction: column; gap: .8em; }
.ap-chat .user { align-self: flex-end; background: #ede9fe; padding: .6em .9em; border-radius: 14px 14px 4px 14px; min-height: 2.2em; }
.ap-chat .user.typing::after { content: '▍'; animation: ap-blink .8s steps(1) infinite; }
@keyframes ap-blink { 50% { opacity: 0; } }
.ap-chat .tool { border: 2px solid #d97757; border-radius: 12px; padding: .6em .8em; background: #fff7ed; animation: ap-in .4s ease-out; }
.ap-chat .tool b { color: #c2410c; }
.ap-chat pre { margin: .4em 0 0; font-size: .85em; white-space: pre-wrap; color: #374151; }
.ap-chat .result { border-radius: 12px; padding: .6em .8em; background: #dcfce7; color: #14532d; font-weight: 600; animation: ap-in .4s ease-out; white-space: pre-line; }
.ap-dot { position: absolute; right: 1.6vw; bottom: 3.2vh; width: 18px; height: 18px; border-radius: 50%; background: #22c55e;
  box-shadow: 0 0 0 0 rgba(34,197,94,.6); animation: ap-dot 1.6s ease-out infinite; }
@keyframes ap-dot { 70% { box-shadow: 0 0 0 16px rgba(34,197,94,0); } 100% { box-shadow: 0 0 0 0 rgba(34,197,94,0); } }
@keyframes ap-in { from { opacity: 0; transform: translateY(10px); } }
.ap-end { position: absolute; inset: 0; display: grid; place-items: center; text-align: center; color: #fff; opacity: 0; transition: opacity 1.2s;
  background: radial-gradient(circle at 30% 20%, #7c3aed, transparent 55%), radial-gradient(circle at 75% 80%, #db2777, transparent 50%), #0f172a;
  background-size: 160% 160%; animation: ap-drift 12s ease-in-out infinite alternate; }
.ap-end.show { opacity: 1; }
@keyframes ap-drift { to { background-position: 100% 100%; } }
.ap-end h1 { font-size: clamp(3.5rem, 8vw, 8rem); font-weight: 800; margin: 0; letter-spacing: -.02em; }
.ap-end h1 em { font-style: normal; color: #f9a8d4; }
.ap-end p { font-size: 2.2rem; opacity: .9; margin: .4em 0 0; }
.ap-end small { position: absolute; bottom: 3vh; left: 0; right: 0; opacity: .5; font-size: 1rem; }
.ap-confetti { position: absolute; inset: 0; width: 100%; height: 100%; }
.ap-catch { position: absolute; inset: 0; pointer-events: auto; cursor: pointer; }
.ap-gate { position: absolute; right: 1.5vw; top: 12vh; padding: .6em 1.1em; border-radius: 16px; color: #fff; font-size: 1.5rem; font-weight: 700;
  background: linear-gradient(135deg, rgba(22, 163, 74, .95), rgba(13, 148, 136, .95)); box-shadow: 0 10px 30px rgba(0,0,0,.35);
  animation: ap-in .4s ease-out, ap-nudge 2.4s ease-in-out .4s infinite; }
.ap-gate small { display: block; font-size: .65em; font-weight: 500; opacity: .85; }
@keyframes ap-nudge { 50% { transform: translateX(-6px); } }
.ap-start h1 { background: linear-gradient(90deg, #fff, #c4b5fd, #f9a8d4); -webkit-background-clip: text; background-clip: text; color: transparent; }
`;

    let root, caption, pill, cursor, spot, spotEl = null, attention, attentionEl = null, marks = [], gate = null, start = null;

    function ensure() {
        if (root && document.body.contains(root)) return;
        const style = document.createElement('style');
        style.textContent = css;
        document.head.appendChild(style);
        root = document.createElement('div');
        root.id = 'ap-root';
        root.innerHTML = `<div class="ap-spot"></div><div class="ap-attention" hidden><span>Ihr Klick</span></div>
            <div class="ap-pill"></div><div class="ap-caption"></div>
            <svg class="ap-cursor" viewBox="0 0 24 24"><path d="M3 2l17 9.5-7.2 1.6L9.6 21z" fill="#fff" stroke="#111" stroke-width="1.6" stroke-linejoin="round"/></svg>`;
        document.body.appendChild(root);
        [spot, attention, pill, caption, cursor] = root.children;
        requestAnimationFrame(follow);
    }

    // Spotlight, marks and the attention ring follow their element while the page scrolls or re-renders.
    function follow() {
        if (spotEl) place(spot, spotEl, 10);
        if (attentionEl) place(attention, attentionEl, 8);
        for (const m of marks) {
            const rects = [...m.range.getClientRects()];
            rects.forEach((r, i) => {
                let box = m.boxes[i];
                if (!box) { box = m.boxes[i] = document.createElement('div'); box.className = 'ap-mark'; root.prepend(box); }
                Object.assign(box.style, { left: `${r.left - 2}px`, top: `${r.top}px`, width: `${r.width + 4}px`, height: `${r.height}px` });
            });
        }
        requestAnimationFrame(follow);
    }

    function place(box, el, pad) {
        const r = el.getBoundingClientRect();
        if (!el.isConnected || r.width === 0) { box.classList.remove('show'); return; }
        Object.assign(box.style, { left: `${r.left - pad}px`, top: `${r.top - pad}px`, width: `${r.width + 2 * pad}px`, height: `${r.height + 2 * pad}px` });
    }

    function easeScroll(target, duration) {
        const start = window.scrollY, delta = target - start, t0 = performance.now();
        return new Promise(resolve => {
            const step = now => {
                const t = Math.min(1, (now - t0) / ms(duration));
                window.scrollTo(0, start + delta * (t < .5 ? 2 * t * t : 1 - Math.pow(-2 * t + 2, 2) / 2));
                t < 1 ? requestAnimationFrame(step) : resolve();
            };
            requestAnimationFrame(step);
        });
    }

    window.ap = {
        caption(text, kind = 'info') {
            ensure();
            caption.classList.remove('show');
            setTimeout(() => {
                caption.className = `ap-caption ${kind}`;
                caption.textContent = text;
                if (text) requestAnimationFrame(() => caption.classList.add('show'));
            }, caption.textContent ? 250 : 0);
        },

        progress(current, titles, paused) {
            ensure();
            pill.hidden = !current;
            if (!current) return;
            pill.innerHTML = '<span>Autopilot</span>' + titles.map((t, i) =>
                `<span class="dot ${i + 1 < current ? 'done' : i + 1 === current ? 'now' : ''}" title="${t}"></span>`).join('') +
                `<span>${current}/${titles.length} ${titles[current - 1] ?? ''}</span>` +
                (paused ? '<span class="paused">⏸ Pause – Leertaste</span>' : '');
        },

        async titleCard(kicker, title, subtitle) {
            ensure();
            const el = document.createElement('div');
            el.className = 'ap-title';
            el.innerHTML = `<div class="card"><div class="num"></div><div class="name"></div><div class="sub"></div></div>`;
            el.querySelector('.num').textContent = kicker;
            el.querySelector('.name').textContent = title;
            el.querySelector('.sub').textContent = subtitle;
            root.appendChild(el);
            requestAnimationFrame(() => el.classList.add('show'));
            await sleep(1900);
            el.classList.remove('show');
            await sleep(450);
            el.remove();
        },

        async cursorTo(x, y) {
            ensure();
            cursor.style.left = `${x - 6}px`;
            cursor.style.top = `${y - 4}px`;
            await new Promise(r => setTimeout(r, 800));
        },

        ripple() {
            const r = document.createElement('div');
            r.className = 'ap-ripple';
            r.style.left = `${parseFloat(cursor.style.left) + 6}px`;
            r.style.top = `${parseFloat(cursor.style.top) + 4}px`;
            root.appendChild(r);
            setTimeout(() => r.remove(), 800);
        },

        async spotlight(el) {
            ensure();
            if (el) {
                const r = el.getBoundingClientRect();
                if (r.top < 80 || r.bottom > innerHeight - 140)
                    await easeScroll(Math.max(0, scrollY + r.top - innerHeight / 2 + Math.min(r.height, innerHeight / 2) / 2), 700);
            }
            spotEl = el;
            spot.classList.toggle('show', !!el);
        },

        // Marks the first occurrence of a phrase inside root (whitespace may differ, e.g. a line break in the Markdown).
        mark(rootEl, phrase) {
            ensure();
            const pattern = new RegExp(phrase.trim().split(/\s+/).map(w => w.replace(/[.*+?^${}()|[\]\\]/g, '\\$&')).join('\\s+'), 'i');
            const walker = document.createTreeWalker(rootEl, NodeFilter.SHOW_TEXT);
            for (let node; (node = walker.nextNode());) {
                const m = pattern.exec(node.nodeValue);
                if (!m) continue;
                const range = document.createRange();
                range.setStart(node, m.index);
                range.setEnd(node, m.index + m[0].length);
                marks.push({ range, boxes: [] });
                return true;
            }
            return false;
        },

        clearMarks() {
            for (const m of marks) m.boxes.forEach(b => b.remove());
            marks = [];
        },

        pulse(el) {
            el.animate([{ transform: 'scale(1)' }, { transform: 'scale(1.35)', filter: 'brightness(1.3)' }, { transform: 'scale(1)' }],
                { duration: ms(700), easing: 'ease-in-out', iterations: 2 });
        },

        // Counts "33" or "09:36" up from zero; changes only the existing text node and restores it exactly.
        async countUp(els, duration) {
            const tiles = [...els].map(el => {
                const node = [...el.childNodes].find(n => n.nodeType === Node.TEXT_NODE && n.nodeValue.trim());
                const text = node?.nodeValue ?? '';
                const clock = /^(\d+):(\d\d)$/.exec(text.trim());
                const target = clock ? +clock[1] * 60 + +clock[2] : /^\d+$/.test(text.trim()) ? +text.trim() : null;
                return { node, text, clock, target };
            }).filter(t => t.target !== null);
            const t0 = performance.now();
            await new Promise(resolve => {
                const step = now => {
                    const p = Math.min(1, (now - t0) / ms(duration)), eased = 1 - Math.pow(1 - p, 3);
                    for (const t of tiles) {
                        const v = Math.round(t.target * eased);
                        t.node.nodeValue = t.clock ? `${String(Math.floor(v / 60)).padStart(2, '0')}:${String(v % 60).padStart(2, '0')}` : String(v);
                    }
                    p < 1 ? requestAnimationFrame(step) : resolve();
                };
                requestAnimationFrame(step);
            });
            for (const t of tiles) t.node.nodeValue = t.text;
        },

        // Shows a running ring around the element the presenter has to click themselves.
        attention(el) {
            ensure();
            attentionEl = el;
            attention.hidden = !el;
        },

        chat: {
            el: null,
            open() {
                ensure();
                this.el?.remove();
                this.el = document.createElement('div');
                this.el.className = 'ap-chat';
                this.el.innerHTML = `<header>Claude <small>gespielt vom Autopilot · MCP-Server „mini-reports“</small></header><div class="body"></div>`;
                root.appendChild(this.el);
                requestAnimationFrame(() => this.el.classList.add('show'));
            },
            async type(text) {
                const bubble = document.createElement('div');
                bubble.className = 'user typing';
                this.el.querySelector('.body').appendChild(bubble);
                for (const ch of text) {
                    bubble.textContent += ch;
                    await sleep(45 + Math.random() * 60);
                }
                bubble.classList.remove('typing');
            },
            tool(name, args) {
                const card = document.createElement('div');
                card.className = 'tool';
                card.innerHTML = `🔧 Tool-Aufruf <b></b><pre></pre>`;
                card.querySelector('b').textContent = name;
                card.querySelector('pre').textContent = args;
                this.el.querySelector('.body').appendChild(card);
            },
            result(text) {
                const r = document.createElement('div');
                r.className = 'result';
                r.textContent = text;
                this.el.querySelector('.body').appendChild(r);
            },
            close() {
                const el = this.el;
                this.el = null;
                el?.classList.remove('show');
                setTimeout(() => el?.remove(), 700);
            },
        },

        confetti() {
            ensure();
            const canvas = document.createElement('canvas');
            canvas.className = 'ap-confetti';
            canvas.width = innerWidth * devicePixelRatio;
            canvas.height = innerHeight * devicePixelRatio;
            root.appendChild(canvas);
            const ctx = canvas.getContext('2d');
            ctx.scale(devicePixelRatio, devicePixelRatio);
            const colors = ['#f472b6', '#a78bfa', '#22c55e', '#facc15', '#38bdf8', '#fb923c'];
            const bits = Array.from({ length: 220 }, (_, i) => {
                const left = i % 2 === 0;
                return {
                    x: left ? 0 : innerWidth, y: innerHeight * .85,
                    vx: (left ? 1 : -1) * (6 + Math.random() * 12), vy: -(12 + Math.random() * 14),
                    size: 6 + Math.random() * 8, rot: Math.random() * 6, vr: (Math.random() - .5) * .4,
                    color: colors[i % colors.length],
                };
            });
            const t0 = performance.now();
            const step = now => {
                ctx.clearRect(0, 0, innerWidth, innerHeight);
                for (const b of bits) {
                    b.vy += .35; b.vx *= .99; b.x += b.vx; b.y += b.vy; b.rot += b.vr;
                    ctx.save(); ctx.translate(b.x, b.y); ctx.rotate(b.rot);
                    ctx.fillStyle = b.color; ctx.fillRect(-b.size / 2, -b.size / 4, b.size, b.size / 2);
                    ctx.restore();
                }
                now - t0 < 4500 ? requestAnimationFrame(step) : canvas.remove();
            };
            requestAnimationFrame(step);
        },

        // The presenter decides when to go on: a transparent layer turns any click into "click" for the autopilot, so it
        // never reaches the app underneath. Between parts a prompt names the next part; after every other beat only a
        // quiet pulsing dot shows that the autopilot waits (spec 004, US 7.3).
        gate(label, quiet) {
            ensure();
            gate?.forEach(el => el.remove());
            gate = null;
            if (!label && !quiet) return;
            const catcher = document.createElement('div');
            catcher.className = 'ap-catch';
            catcher.addEventListener('mousedown', e => { e.preventDefault(); e.stopPropagation(); window.autopilotKey?.('click'); });
            catcher.addEventListener('click', e => { e.preventDefault(); e.stopPropagation(); });
            const prompt = document.createElement('div');
            if (quiet) {
                prompt.className = 'ap-dot';
            } else {
                prompt.className = 'ap-gate';
                prompt.innerHTML = `Weiter ▶ <span></span><small>Klick · → · Bild ↓ · Enter</small>`;
                prompt.querySelector('span').textContent = label;
            }
            root.append(catcher, prompt);
            gate = [catcher, prompt];
        },

        startScreen(title, subtitle) {
            ensure();
            if (!title) {
                const el = start;
                start = null;
                el?.classList.remove('show');
                setTimeout(() => el?.remove(), 1200);
                return;
            }
            start = document.createElement('div');
            start.className = 'ap-end ap-start';
            start.innerHTML = `<div><h1></h1><p></p></div><small>Klick oder → zum Start</small>`;
            start.querySelector('h1').textContent = title;
            start.querySelector('p').textContent = subtitle;
            root.prepend(start);
            requestAnimationFrame(() => start.classList.add('show'));
        },

        endScreen(title, subtitle) {
            ensure();
            this.caption('');
            this.spotlight(null);
            this.attention(null);
            const el = document.createElement('div');
            el.className = 'ap-end';
            el.innerHTML = `<div><h1></h1><p></p></div><small>Esc beendet den Autopiloten</small>`;
            el.querySelector('h1').innerHTML = title.replace(/humans decide/, '<em>humans decide</em>');
            el.querySelector('p').textContent = subtitle;
            root.appendChild(el);
            requestAnimationFrame(() => el.classList.add('show'));
            cursor.style.top = '110vh';
        },
    };

    // Presenter keys (remotes send PageDown/PageUp or →/←): next, back (slides only), Space pauses, Esc ends. The autopilot exposes window.autopilotKey.
    window.addEventListener('keydown', e => {
        if (e.repeat) return;
        const key = { ' ': 'pause', ArrowRight: 'next', PageDown: 'next', Enter: 'next', ArrowLeft: 'back', PageUp: 'back', Escape: 'exit' }[e.key];
        if (!key || !window.autopilotKey) return;
        e.preventDefault();
        e.stopPropagation();
        window.autopilotKey(key);
    }, true);
})();
