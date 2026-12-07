# Autopilot-Leitfaden: Sprechtext, Probe und Auftritt

Die Demo läuft von selbst, aber **du bestimmst das Tempo**: Nach jeder Szene hält der Autopilot an und wartet,
bis du weitermachst. Du klickst außerdem einmal selbst: „Ja, veröffentlichen“ in Szene 5.
Claude Desktop wird nicht gebraucht.

> Die Texte unter **Sagen** kommen aus `tools/MiniReports.Autopilot/Script.cs`. Dieselben Texte zeigt der
> Teleprompter im Terminal. Wer sie ändert, ändert sie dort; ein Test prüft, dass dieser Leitfaden passt.

## Aufbau für den Online-Talk (zwei Monitore)

- **Monitor A (geteilt):** Hier öffnet sich Edge im Vollbild. Im Videocall nur **diesen Bildschirm** teilen.
- **Monitor B (nur für dich):** das Terminal mit dem **Teleprompter**. Schrift im Terminal groß stellen (Strg + +).
- Benachrichtigungen aus (Windows „Nicht stören“, Teams/Slack stumm).
- Edge öffnet sich auf dem Hauptbildschirm: Monitor A in den Windows-Anzeigeeinstellungen als Hauptbildschirm
  setzen, oder das Fenster mit Win + Umschalt + ← / → hinüberschieben und F11 drücken.

## Vorher (ca. 2 Minuten)

```powershell
cd C:\Development\mini-reports
pwsh scripts/demo-reset.ps1     # frische Datenbank: 3 veröffentlichte Berichte + 1 Entwurf, keine KI-Entwürfe
pwsh scripts/demo-check.ps1     # muss mit "Alles grün (11 Checks)." enden
```

Web-App und Claude Desktop müssen dabei geschlossen sein.

## Start

```powershell
pwsh scripts/demo-autopilot.ps1               # Normaltempo
pwsh scripts/demo-autopilot.ps1 -Speed 0.8    # noch ruhiger
```

Edge zeigt zuerst den **Startbildschirm** („Bereit – Klick oder → zum Start“). Du kannst in Ruhe anfangen zu reden.

**Sagen (Startbildschirm):** Ich zeige euch jetzt in fünf Minuten, wie bei uns eine KI mitarbeitet – und wo sie aufhören muss.

Dann **Klick oder →**.

## Bedienung

| Eingabe | Während einer Szene | Am Stopp „Weiter ▶ …“ (oben rechts) |
|---|---|---|
| Mausklick (irgendwo) | nichts | nächste Szene |
| → / PageDown / Enter (auch Presenter-Fernbedienung) | Rest der Szene überspringen, zum Stopp | nächste Szene |
| Leertaste | Pause / weiter | – |
| Esc | Autopilot beenden | Autopilot beenden |

Doppelt gedrückt? Kein Problem: Eine Sekunde nach jedem Wechsel werden weitere Eingaben ignoriert.

## Teleprompter (Monitor B)

Das Terminal zeigt bei jedem Schritt:

- oben die Szene,
- groß **SAGEN:** – den Text für jetzt,
- darunter, was das Publikum als Untertitel sieht,
- grau **Danach:** – den nächsten Text als Vorschau,
- am Stopp gelb **▶ WEITER: Klick / → / PageDown / Enter**.

## Sprechtext Schritt für Schritt

### Szene 1 · Spec (ca. 40 s)

- *Bild:* Titelkarte, dann die Spec „Report comparison“.  
  *Untertitel:* Eine schwache Spec: vier Sätze, kein einziges Akzeptanzkriterium.  
  **Sagen:** So fangen viele Features an: ein paar Sätze im Ticket. Das hier ist unsere Spec für einen Berichtsvergleich – vier Sätze, sonst nichts.

- *Bild:* Gelbe Markierung auf *see the differences*.  
  *Untertitel:* „see the differences“ – welche Unterschiede genau?  
  **Sagen:** „See the differences“ – welche denn? Die Definitionen der Berichte oder ihre Zahlen?

- *Bild:* Markierung auf *look nice*.  
  *Untertitel:* „look nice“ – wer entscheidet das?  
  **Sagen:** „Look nice“ – das kann niemand testen. Weder ein Mensch noch eine KI.

- *Bild:* Markierung auf *easy to use*.  
  *Untertitel:* „easy to use“ – woran messen wir das?  
  **Sagen:** „Easy to use“ ist auch kein Kriterium, sondern ein Wunsch.

- *Bild:* Markierung auf *the AI could help with comparisons too*.  
  *Untertitel:* „the AI could help“ – was genau darf die KI?  
  **Sagen:** Und dann: die KI könnte auch helfen. Das ist die gefährlichste Zeile – darf sie lesen, schreiben, veröffentlichen?

- *Bild:*   
  *Untertitel:* „Sieht gut aus“ kann niemand testen. Also: erst ein Review.  
  **Sagen:** Wenn eine KI mit so einer Spec loslegt, rät sie. Deshalb kommt bei uns vor jedem Code ein Review.

⏸ **Stopp: „Weiter ▶ Szene 2 · Review“** – Klick, →, PageDown oder Enter, wenn du fertig bist.

### Szene 2 · Review (ca. 50 s)

- *Bild:* Cursor klickt Tab 2, Titelkarte; die Zähler 3 Blocker · 4 Major · 2 Minor pulsieren nacheinander.  
  *Untertitel:* Ein Skill prüft die Spec gegen eine feste Checkliste.  
  **Sagen:** Das Review macht ein Skill mit einer festen Checkliste aus neun Punkten. Ergebnis: drei Blocker, vier Major, zwei Minor.

- *Bild:* Spotlight auf den ersten Blocker.  
  *Untertitel:* Blocker 1 von 3: Acceptance criteria  
  **Sagen:** Erster Blocker: Was wird überhaupt verglichen – die Definitionen oder die Ergebnisse? Ohne Antwort kann das niemand bauen.

- *Bild:* Spotlight auf den zweiten Blocker.  
  *Untertitel:* Blocker 2 von 3: Data impact  
  **Sagen:** Zweiter Blocker: Wird ein Vergleich gespeichert? Davon hängt ab, ob wir eine neue Tabelle brauchen.

- *Bild:* Spotlight auf den dritten Blocker.  
  *Untertitel:* Blocker 3 von 3: Security / permissions  
  **Sagen:** Dritter Blocker: Was darf die KI hier? Jedes neue MCP-Tool muss bei uns rein lesend bleiben.

- *Bild:* Seite scrollt nach oben.  
  *Untertitel:* ⛔ Die KI plant erst, wenn ein Mensch „approved“ schreibt.  
  **Sagen:** Und jetzt das Wichtigste: Die KI plant erst, wenn ich wörtlich „approved“ schreibe. „Sieht gut aus“ oder „passt“ zählt nicht.

⏸ **Stopp: „Weiter ▶ Szene 3 · Agent Loop“** – Klick, →, PageDown oder Enter, wenn du fertig bist.

### Szene 3 · Agent Loop (ca. 75 s)

- *Bild:* Cursor klickt Tab 3, Titelkarte; die Kacheln zählen hoch.  
  *Untertitel:* Ein aufgezeichneter Lauf: Hooks protokollieren jeden Tool-Aufruf.  
  **Sagen:** Nach dem Approve hat der Agent gebaut. Hooks haben jeden Schritt mitgeschrieben: 33 Tool-Aufrufe in knapp zehn Minuten.

- *Bild:* Spotlight auf die Kachel „Rot → Grün“.  
  *Untertitel:* Rot → Grün: erst der fehlschlagende Test, dann der Code.  
  **Sagen:** Dreimal Rot nach Grün: Der Agent schreibt zuerst einen Test, sieht ihn scheitern, und erst dann den Code.

- *Bild:* Cursor klickt „Vollansicht öffnen“, die Zeitachse erscheint.  
  *Untertitel:* Die Zeitachse zeigt Test-first schwarz auf weiß.  
  **Sagen:** In der Zeitachse sieht man das Schritt für Schritt. Wir gehen die Testläufe von alt nach neu durch.

- *Bild:* Spotlight auf einen roten Testlauf (kommt mehrmals, abwechselnd mit grün).  
  *Untertitel:* ❌ Tests rot – jetzt erst der Code  
  **Sagen:** Rot: Der neue Test schlägt fehl. So soll es sein.

- *Bild:* Spotlight auf einen grünen Testlauf.  
  *Untertitel:* ✅ Tests grün  
  **Sagen:** Grün: Jetzt ist der Code da.

- *Bild:*   
  *Untertitel:* Vertrauen durch Beobachtbarkeit, nicht durch Hoffnung.  
  **Sagen:** Ich muss dem Agenten nicht blind vertrauen. Ich kann nachsehen, was er getan hat.

⏸ **Stopp: „Weiter ▶ Szene 4 · KI-Entwurf“** – Klick, →, PageDown oder Enter, wenn du fertig bist.

### Szene 4 · KI-Entwurf (ca. 45 s)

- *Bild:* Titelkarte, dann die Berichte-Liste.  
  *Untertitel:* Die Berichte-Liste. Sie aktualisiert sich alle 2 Sekunden.  
  **Sagen:** Jetzt die eigentliche App: Berichte. Drei sind veröffentlicht, einer ist ein Entwurf – alle von Menschen.

- *Bild:* Rechts fährt das Claude-Fenster herein, der Prompt wird getippt.  
  *Untertitel:* Der Autopilot spielt Claude: echter MCP-Server, echter Tool-Aufruf.  
  **Sagen:** Rechts spielt der Autopilot den Chat mit Claude. Der Prompt ist ganz normal: „Erstelle einen Bericht: Umsatz Q3 nach Region“.

- *Bild:* Der Tool-Aufruf mit seinen Argumenten erscheint. **Stopp: „Weiter ▶ Tool-Aufruf senden“** – erst erklären, dann Klick oder →.  
  *Untertitel:* Tool-Aufruf create_report_draft: Q3, abgeschlossene Bestellungen, nach Region.  
  **Sagen:** Daraus wird ein Tool-Aufruf mit klaren Argumenten: Juli bis September, nur abgeschlossene Bestellungen, nach Region. Die KI hat genau vier Tools – drei lesen, eins legt Entwürfe an.

- *Bild:* Der echte MCP-Server antwortet, „✓ Entwurf #… angelegt“.  
  *Untertitel:* ✓ Entwurf angelegt – Status Draft, erstellt von ai.  
  **Sagen:** Der MCP-Server antwortet: Entwurf angelegt, Status Draft, erstellt von ai.

- *Bild:* Die neue Zeile 🤖 KI-Entwurf leuchtet auf, Spotlight darauf.  
  *Untertitel:* 🤖 KI-Entwurf – erscheint ohne Neuladen. Veröffentlichen kann die KI nicht.  
  **Sagen:** Da ist er, markiert als KI-Entwurf. Veröffentlichen kann die KI nicht – dafür gibt es kein Tool.

⏸ **Stopp: „Weiter ▶ Szene 5 · Mensch entscheidet“** – Klick, →, PageDown oder Enter, wenn du fertig bist.

### Szene 5 · Mensch entscheidet (ca. 50 s)

- *Bild:* Titelkarte; Cursor öffnet den Entwurf, Spotlight auf die Filter.  
  *Untertitel:* Ein Mensch prüft die Zahlen: Filter …  
  **Sagen:** Jetzt bin ich dran. Erst die Filter: Stimmt der Zeitraum, stimmt der Status?

- *Bild:* Spotlight auf die Balken.  
  *Untertitel:* … Verteilung …  
  **Sagen:** Dann die Verteilung: Sieht das plausibel aus?

- *Bild:* Spotlight auf die Tabelle.  
  *Untertitel:* … und Summen.  
  **Sagen:** Und die Summen. Erst wenn das passt, veröffentliche ich.

- *Bild:* Zurück zur Liste, Cursor klickt „Veröffentlichen“. Grüner Rahmen „Ihr Klick“ um **„Ja, veröffentlichen“**. **Du klickst mit der echten Maus** – kein Zeitlimit.  
  *Untertitel:* Jetzt entscheidet ein Mensch: Klick auf „Ja, veröffentlichen“.  
  **Sagen:** Bis hierhin lief alles automatisch. Diesen Klick kann die KI nicht machen – also mache ich ihn. Jetzt auf „Ja, veröffentlichen“ klicken.

- *Bild:* Konfetti, Badge „Veröffentlicht“, „veröffentlicht von: Mensch“.  
  *Untertitel:* Veröffentlicht – von einem Menschen. Die KI hat nur entworfen.  
  **Sagen:** Veröffentlicht – und in der Liste steht: von einem Menschen.

- *Bild:* Nur wenn du „Abbrechen“ geklickt hast.  
  *Untertitel:* Nicht veröffentlicht – auch das ist eine Entscheidung.  
  **Sagen:** Nicht veröffentlicht – auch das ist eine Entscheidung, und sie bleibt beim Menschen.

⏸ **Stopp: „Weiter ▶ Abschluss“** – Klick, →, PageDown oder Enter, wenn du fertig bist.

### Abschluss

- *Bild:* „AI drafts, **humans decide.**“ – bleibt stehen, bis du **Esc** drückst.  
  **Sagen:** AI drafts, humans decide: Die KI entwirft, der Mensch entscheidet. Danke!

## Wenn etwas schiefgeht

| Problem | Was passiert / was du tust |
|---|---|
| Ein Schritt klappt nicht | Gelbe Zeile „Szene n übersprungen: …“, dann der Stopp. Weiterreden, Klick, weiter. |
| Szene 4 schlägt fehl (MCP) | Szene 5 wird auch übersprungen. Esc, dann Moment 3 von Hand (`demo-runbook.md`) oder Screenshots `05`/`06`. |
| Du verlierst den Faden | Leertaste (Pause), Teleprompter lesen, Leertaste. |
| Zu schnell / zu langsam | Beim nächsten Mal `-Speed 0.8` bzw. `-Speed 1.2`. |
| Edge auf dem falschen Monitor | Win + Umschalt + ← / →, dann F11. |
| Gar nichts startet | Terminal schließen, Demo von Hand nach `demo-runbook.md`. |

## Nach der Probe

Jede Probe hinterlässt einen KI-Bericht. Vor dem Auftritt deshalb immer:

```powershell
pwsh scripts/demo-reset.ps1
pwsh scripts/demo-check.ps1
```
