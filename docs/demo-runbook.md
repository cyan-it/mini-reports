# Demo-Runbook: „AI drafts, humans decide“

10 Minuten, 3 Demo-Momente, **ein** Live-Schritt (Moment 3). Alles läuft lokal auf dem Laptop.

| Zeit | Moment | Was das Publikum sieht | Live? |
|---|---|---|---|
| ca. 2 min | 1 · Spec → Review | schwache Spec, Review mit 3 Blocker / 4 Major / 2 Minor | nein |
| ca. 2 min | 2 · Agent Loop | aufgezeichneter Lauf: Tests rot → grün, 3 × | nein |
| ca. 3 min | 3 · KI-Entwurf → Mensch veröffentlicht | Bericht per MCP, Badge „KI-Entwurf“, Veröffentlichen | **ja** |

---

## 10 Minuten vorher: Reset und Check

Web-App und Claude Desktop müssen **geschlossen** sein (sonst ist die Datenbank gesperrt).

```powershell
cd C:\Development\mini-reports
git switch main
pwsh scripts/demo-reset.ps1     # DB löschen (wird beim Start neu befüllt), Live-Log leeren
pwsh scripts/demo-check.ps1     # muss mit "Alles grün (11 Checks)." enden, dauert ca. 30 s
```

Wenn ein Check rot ist: Meldung lesen. Häufigste Ursachen:

- **Build/Tests rot**: `git status` – liegt etwas Unfertiges herum? `git stash`, dann erneut.
- **Keine KI-Entwürfe in der Datenbank – rot**: Reset vergessen, oder die App lief beim Reset noch.
- **Port 5299 belegt**: ein alter Check läuft noch; Terminal schließen, erneut.

Danach starten:

```powershell
dotnet run --project src/MiniReports.Web       # UI auf https://localhost:7171
```

Dann **Claude Desktop** starten (MCP-Server „mini-reports“, Konfiguration siehe README,
Befehl `pwsh … scripts/mcp-server.ps1`).

## Vorher öffnen

Browser (Zoom 100 %, Vollbild mit F11; Benachrichtigungen aus):

1. Tab **Talk**: <https://localhost:7171/talk?tab=1>
2. Tab **Berichte**: <https://localhost:7171/reports>

Außerdem:

- **Claude Desktop**: neuer, leerer Chat. Im Tool-Menü prüfen, dass „mini-reports“ mit **4 Tools** verbunden ist.
  Alternative: Claude Code im Repo-Ordner, `/mcp` zeigt „mini-reports“ mit 4 Tools.
- **Explorer** mit `demo\screenshots\` (für die Fallbacks), minimiert.
- Fenster für Moment 3 nebeneinander anordnen: links Claude Desktop, rechts Browser-Tab **Berichte**.

Helles OS-Theme ist auf Beamern meist besser lesbar; die App folgt dem OS (hell/dunkel).

---

## Moment 1 · Spec → Review (nicht live)

1. Browser-Tab **Talk** (steht auf `?tab=1`). Taste **1** zeigt die Spec „Report comparison“:
   *vier Sätze, „look nice“, „AI could help too“*.
2. Taste **2**: Review. Oben die Zähler **3 BLOCKER · 4 MAJOR · 2 MINOR**, darunter jeder Befund mit
   farbigem Badge und konkreter Frage.
3. Pointe: „Die KI darf erst planen, wenn ein Mensch **approved** schreibt. *Looks good* zählt nicht.“

**Fallback:** `demo\screenshots\01-spec.png` und `02-review.png` zeigen. Oder die Dateien direkt öffnen:
`specs\002-demo-feature\spec.md` und `review.md`.

## Moment 2 · Agent Loop (nicht live)

1. Im Talk-Tab Taste **3**. Quelle steht auf **„Aufgezeichneter Lauf“**.
2. Kacheln erklären: **33** Tool-Aufrufe · **6** Lesen · **15** Bearbeiten · **12** Shell / Tests (davon 7 Testläufe) ·
   **09:36** Dauer · **3 × Rot → Grün**.
3. Optional „Vollansicht öffnen →“ und in der Zeitachse nach unten scrollen: abwechselnd
   **❌ Tests rot** und **✅ Tests grün**, dazwischen „Bearbeiten“ – das ist Test-first, aufgezeichnet von den Hooks.
4. Pointe: „Jeder Tool-Aufruf ist sichtbar. Vertrauen durch Beobachtbarkeit, nicht durch Hoffnung.“

**Fallback:** `demo\screenshots\03-agent-loop.png` und `04-flight-recorder.png`.
Falls der Tab leer ist („Kein aufgezeichneter Lauf“): `git checkout main -- demo/recorded-run.jsonl`, dann F5.

## Moment 3 · KI-Entwurf → Mensch veröffentlicht (LIVE)

1. Links Claude Desktop, rechts Browser-Tab **Berichte** (zeigt 3 veröffentlichte Berichte + 1 Entwurf von Menschen).
2. In Claude Desktop **genau diesen Prompt** tippen:

   ```text
   Erstelle einen Bericht: Umsatz Q3 nach Region
   ```

   (Englisch geht auch: `Create a report: revenue Q3 by region`)
3. Fragt Claude nach Erlaubnis für `create_report_draft`: den Aufruf einmalig erlauben
   (vorher einmal ausprobieren, wie der Dialog in deiner Version aussieht).
   Erwartet: **ein** Aufruf mit Zeitraum 2026-07-01 bis 2026-09-30, Status Completed, Gruppierung Region.
4. Rechts erscheint innerhalb von ca. 2 Sekunden eine neue Zeile **„🤖 KI-Entwurf“**, 5 Sekunden gelb hervorgehoben.
   Kein Neuladen nötig.
5. Auf den Namen klicken: Detailseite mit Filter, Tabelle und Balken. „Ein Mensch prüft die Zahlen.“
6. **„Veröffentlichen“** → **„Ja, veröffentlichen“**. Badge wird **„Veröffentlicht“**,
   darunter **„veröffentlicht von: Mensch“**.
7. Pointe: „Die KI *kann* nicht veröffentlichen. Es gibt kein Tool dafür, und der Code dafür ist für den
   MCP-Server unsichtbar.“

**Fallbacks:**

- Claude/MCP reagiert nicht: `demo\screenshots\05-berichte-ki-entwurf.png` und `06-ki-entwurf-detail.png` zeigen
  und die Geschichte erzählen. Plan B: Claude Code im Repo-Ordner öffnen, gleicher Prompt.
- Die Zeile erscheint nicht: **F5** im Berichte-Tab (die Liste pollt alle 2 s; F5 hilft bei getrennter Verbindung).
- Claude wählt falsche Filter (z. B. ohne „Completed“): **nicht** verstecken, sondern zeigen –
  „Genau deshalb entscheidet ein Mensch.“ Den Entwurf einfach nicht veröffentlichen.
- Claude erstellt zwei Entwürfe: einen veröffentlichen, den anderen als Beispiel stehen lassen – es gibt kein Löschen.

**Screenshots, die du selbst machen solltest** (brauchen Klicks oder Claude Desktop, das konnte ich nicht
automatisieren). Ablage in `demo\screenshots\`:

- `07-claude-desktop-tool-call.png`: Claude Desktop mit dem `create_report_draft`-Aufruf und seinen Argumenten.
- `08-nach-veroeffentlichen.png`: Berichte-Liste nach dem Veröffentlichen („Veröffentlicht“, „veröffentlicht von: Mensch“).

---

## Alternative: Autopilot (ganzer Talk in einem Fenster, du klickst jeden Schritt)

Statt PowerPoint und Demo von Hand: ein Befehl, danach laufen **der Comic als Titel, Folien 2–4, die Demo und
Folien 5–7** in einem Edge-Vollbildfenster. Nach jedem Schritt wartet der Autopilot auf deinen Klick
(→ / PageDown / Enter); ← geht auf Folien einen Schritt zurück. Claude Desktop wird **nicht** gebraucht.
Sprechtext, Bedienung und Teleprompter: **[`docs/autopilot-guide.md`](autopilot-guide.md)**
(englisch: [`docs/autopilot-guide.en.md`](autopilot-guide.en.md)).

```powershell
pwsh scripts/demo-reset.ps1                  # vorher, wie immer
pwsh scripts/demo-autopilot.ps1              # deutsch
pwsh scripts/demo-autopilot.ps1 -Language en # englisch – Talk und App
```

- **Dein Klick in der App:** In Demo 5 klickst du selbst auf **„Ja, veröffentlichen“**. Der Autopilot veröffentlicht nie.
- Danach zeigt er die **echte** Werkzeugliste des MCP-Servers: vier Werkzeuge, keins zum Veröffentlichen.
- Das Publikum sieht beim Warten nur einen grünen Punkt; wohin es weitergeht, steht auf deinem **Teleprompter**
  (Terminal auf dem Monitor, den du nicht teilst), zusammen mit der Talk-Uhr.
- Läuft die Web-App schon in der anderen Sprache, bricht das Skript mit einer Meldung ab: App beenden, neu starten.
- Der Talk endet mit dem Zitat auf Folie 7; es bleibt für Fragen stehen, bis du Esc drückst.
- Für die Fragen: Links zu Spec, Review, Skill, Code und Quellen zum Kopieren in den Chat stehen in
  [`docs/talk/links.md`](talk/links.md) (deutsch und englisch).

**Fallback:** Esc, dann `docs/talk/controlling-the-ai-chaos.pptx` und die Demo von Hand wie oben.

## Optional: das Ergebnis von Feature 002 zeigen

Die Implementierung aus dem aufgezeichneten Lauf liegt auf dem Branch `demo/feature-002-implemented`
(auf `main` fehlt sie absichtlich).

```powershell
git switch demo/feature-002-implemented
dotnet run --project src/MiniReports.Web
```

<https://localhost:7171/compare?a=1&b=5> vergleicht „Revenue by region“ (Id 1) mit dem live erstellten
KI-Entwurf (Id 5 nach einem frischen Reset). Danach `git switch main`.

## Nach dem Talk

```powershell
pwsh scripts/demo-reset.ps1
```
