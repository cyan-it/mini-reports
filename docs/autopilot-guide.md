# Autopilot-Leitfaden: Probe und Auftritt

Die Demo läuft von selbst (ca. 4 Minuten). Du redest dazu und klickst **einmal**: „Ja, veröffentlichen“ in Szene 5.
Claude Desktop wird nicht gebraucht.

## Vorher (ca. 2 Minuten)

1. Web-App und Claude Desktop schließen (sonst ist die Datenbank gesperrt).
2. Terminal im Repo:

   ```powershell
   cd C:\Development\mini-reports
   pwsh scripts/demo-reset.ps1     # frische Datenbank: 3 veröffentlichte Berichte + 1 Entwurf, keine KI-Entwürfe
   pwsh scripts/demo-check.ps1     # muss mit "Alles grün (11 Checks)." enden
   ```

3. Bildschirm: Beamer als Hauptbildschirm (dort öffnet sich das Fenster), Benachrichtigungen aus,
   Maus griffbereit.

## Start

```powershell
pwsh scripts/demo-autopilot.ps1          # Normaltempo, ca. 4 min
pwsh scripts/demo-autopilot.ps1 -Speed 1.5   # knapper Slot, ca. 2:40 min
```

Das Skript baut, startet die Web-App (oder benutzt eine laufende) und öffnet Edge im Vollbild.
Unten links zeigt eine Pille „Autopilot ● ● ● ● ● 2/5 Review“, wo du gerade bist.

| Taste | Wirkung |
|---|---|
| Leertaste | Pause / weiter (Pille zeigt „⏸ Pause“) – z. B. für eine Frage aus dem Publikum |
| → | Szene überspringen |
| Esc | Autopilot beenden (Web-App wird gestoppt, falls das Skript sie gestartet hat) |

## Ablauf und was du sagst

### Szene 1 · Spec (30 s)

**Zu sehen:** Titelkarte, dann die Spec „Report comparison“. Vier Stellen werden gelb markiert:
*see the differences*, *look nice*, *easy to use*, *the AI could help with comparisons too*.

**Sagen:** „So fangen viele Features an: vier Sätze. Was heißt *look nice*? Das kann niemand testen.
Wenn eine KI damit loslegt, rät sie.“

### Szene 2 · Review (45 s)

**Zu sehen:** Der Cursor klickt auf Tab 2. Die Zähler **3 Blocker · 4 Major · 2 Minor** pulsieren nacheinander,
dann steht jeder Blocker kurz im Spotlight. Am Ende: „⛔ Die KI plant erst, wenn ein Mensch *approved* schreibt.“

**Sagen:** „Ein Skill prüft die Spec gegen eine feste Checkliste. Jeder Befund endet mit einer Frage an mich.
Und erst wenn ich *approved* schreibe – nicht *looks good* – darf die KI planen.“

### Szene 3 · Agent Loop (60 s)

**Zu sehen:** Tab 3, die Kacheln zählen hoch (33 Tool-Aufrufe, 09:36 Dauer, 3 × Rot → Grün), die Kachel
„Rot → Grün“ leuchtet. Dann die Vollansicht: die Zeitachse läuft von alt nach neu, jedes
**❌ Tests rot** und **✅ Tests grün** steht kurz im Spotlight.

**Sagen:** „Das ist ein echter, aufgezeichneter Lauf. Hooks protokollieren jeden Tool-Aufruf. Man sieht
Test-first: erst rot, dann der Code, dann grün – dreimal. Vertrauen durch Beobachtbarkeit, nicht durch Hoffnung.“

### Szene 4 · KI-Entwurf (45 s)

**Zu sehen:** Die Berichte-Liste. Rechts fährt ein Claude-Fenster herein („gespielt vom Autopilot“), der Prompt
„Erstelle einen Bericht: Umsatz Q3 nach Region“ wird getippt, darunter der Tool-Aufruf `create_report_draft`
mit seinen Argumenten. Dann „✓ Entwurf #5 angelegt“, und in der Liste erscheint die Zeile **🤖 KI-Entwurf**.

**Sagen:** „Das ist der echte MCP-Server, derselbe, den Claude Desktop benutzt – der Autopilot spielt nur den
Chat. Die KI hat vier Tools: drei lesen, eins legt Entwürfe an. Veröffentlichen gibt es nicht.“

### Szene 5 · Mensch entscheidet (45 s + dein Klick)

**Zu sehen:** Der Cursor öffnet den Entwurf: Filter, Balken und Summen im Spotlight („Ein Mensch prüft die Zahlen“).
Zurück in der Liste klickt er „Veröffentlichen“ – und **hält an**. Ein grüner Rahmen „Ihr Klick“ zeigt auf
**„Ja, veröffentlichen“**, die Bildunterschrift sagt „Jetzt entscheidet ein Mensch“.

**Tun:** Mit der echten Maus auf **„Ja, veröffentlichen“** klicken. Kein Zeitlimit – lass dir Zeit für die Pointe.

**Sagen (vor dem Klick):** „Bis hierhin lief alles automatisch. Diesen Klick kann die KI nicht machen. Es gibt
kein Tool dafür, und der Code dafür ist für den MCP-Server unsichtbar.“

**Danach:** Konfetti, Badge „Veröffentlicht“, „veröffentlicht von: Mensch“.
Klickst du stattdessen **„Abbrechen“**: „Nicht veröffentlicht – auch das ist eine Entscheidung.“ Auch gut.

### Abschluss

**Zu sehen:** „AI drafts, **humans decide.**“ – bleibt stehen, bis du **Esc** drückst.

## Wenn etwas schiefgeht

| Problem | Was passiert / was du tust |
|---|---|
| Ein Schritt klappt nicht | Gelbe Zeile „Szene n übersprungen: …“, der Autopilot macht mit der nächsten Szene weiter. Einfach weiterreden. |
| Szene 4 schlägt fehl (MCP) | Szene 5 wird auch übersprungen. Esc, dann Moment 3 von Hand (siehe `demo-runbook.md`) oder Screenshots `05`/`06`. |
| Fenster nicht im Vollbild | F11 drücken. |
| Du verlierst den Faden | Leertaste (Pause), sammeln, Leertaste. |
| Gar nichts startet | Esc / Terminal schließen, Demo von Hand nach `demo-runbook.md`. |

## Nach der Probe

Die Probe hinterlässt einen veröffentlichten KI-Bericht. Vor dem Auftritt deshalb immer:

```powershell
pwsh scripts/demo-reset.ps1
pwsh scripts/demo-check.ps1
```
