# Autopilot-Leitfaden: der ganze Talk in einem Fenster

Folien und Demo laufen in **einem** Edge-Fenster: der Comic als Titel → Folien 2–4 → Demo (5 Teile) → Folien 5–7.
**Du bestimmst jeden Schritt:** Nach jedem Punkt, jeder Hervorhebung und jedem Satz wartet der Autopilot auf deinen
Klick. Zeit für Fragen ist also immer. Einmal klickst du in der App selbst: „Ja, veröffentlichen“ in Demo 5.
Claude Desktop und PowerPoint werden nicht gebraucht. Englische Fassung: [`autopilot-guide.en.md`](autopilot-guide.en.md).

> Die Texte unter **Sagen** kommen aus `tools/MiniReports.Autopilot/Script.cs`, die Folien aus `slides.js`.
> Dieselben Texte zeigt der Teleprompter im Terminal. Ein Test prüft, dass dieser Leitfaden zum Code passt.
> `docs/talk/controlling-the-ai-chaos.pptx` bleibt als eingefrorener Notfall-Plan und wird nicht mehr gepflegt.

## Aufbau für den Online-Talk (zwei Monitore)

- **Monitor A (geteilt):** Hier öffnet sich Edge im Vollbild. Im Videocall nur **diesen Bildschirm** teilen.
- **Monitor B (nur für dich):** das Terminal mit dem **Teleprompter**. Schrift groß stellen (Strg + +).
- Benachrichtigungen aus (Windows „Nicht stören“, Teams/Slack stumm).
- Edge auf dem falschen Monitor? Win + Umschalt + ← / →, dann F11.

## Vorher (ca. 2 Minuten)

```powershell
cd C:\Development\mini-reports
pwsh scripts/demo-reset.ps1     # frische Datenbank: 3 veröffentlichte Berichte + 1 Entwurf, keine KI-Entwürfe
pwsh scripts/demo-check.ps1     # muss mit "Alles grün (11 Checks)." enden
```

Web-App und Claude Desktop müssen dabei geschlossen sein.

## Start

```powershell
pwsh scripts/demo-autopilot.ps1               # deutsch
pwsh scripts/demo-autopilot.ps1 -Language en  # englisch, auch die App
pwsh scripts/demo-autopilot.ps1 -Speed 0.8    # Animationen ruhiger (das Tempo der Schritte bestimmst du)
```

Edge zeigt sofort den **Comic mit Titel und Untertitel**. Der Talk-Timer läuft ab hier.

## Bedienung

| Eingabe | Wirkung |
|---|---|
| Mausklick (irgendwo), →, PageDown, Enter (auch Presenter-Fernbedienung) | nächster Schritt |
| ←, PageUp | einen Schritt zurück – **nur auf Folien**; in der Demo nicht, Entwurf und Veröffentlichen lassen sich nicht rückgängig machen |
| Leertaste | Pause / weiter (hält Animationen an) |
| Esc | Autopilot beenden |

- Ein **grüner pulsierender Punkt** unten rechts heißt: Der Autopilot wartet auf dich. Mehr sieht das Publikum nicht.
- Wohin der nächste Klick führt, zeigt nur dein Teleprompter.
- Doppelt gedrückt? Kein Problem: Eine Sekunde nach jedem Schritt werden weitere Eingaben ignoriert.
- Während eine Animation läuft, werden Klicks ignoriert.

## Teleprompter (Monitor B)

Das Terminal zeigt bei jedem Schritt:

- oben den Teil (z. B. „Folie 3 · … · Schritt 4/9“) und die **Uhr**: verstrichene Zeit und Plan, z. B.
  `03:40 · Plan: bis 03:15 (+0:25)`,
- groß **SAGEN:** – den Text für jetzt,
- was die Folie bzw. das Publikum gerade zeigt,
- grau **Danach:** – den nächsten Text als Vorschau,
- gelb **▶ WEITER** mit dem Namen des nächsten Teils, wenn ein Teil zu Ende ist.

## Sprechtext Schritt für Schritt

### Folie 1 · Titelbild (Plan: bis 00:45)

- *Folie zeigt:* Titelbild: der Comic mit Titel und Untertitel  
  **Sagen:** Kommt euch das bekannt vor? Überall Agents, die gleichzeitig etwas wollen – einer fragt sogar „Delete all?“, zum Glück mit „No“. Mittendrin ein Mensch, die Hand auf „Stay calm“. Die Frage ist nicht, ob wir Agents nutzen, sondern wo der Mensch die Hand auf dem Knopf hat.

⏸ Danach (nur auf dem Teleprompter): **Folie 2 · Das Chaos in Zahlen**

### Folie 2 · Das Chaos in Zahlen (Plan: bis 01:45)

- *Folie zeigt:* 60× zählt hoch: von 20 Mio. auf 1,2 Mrd. Commits pro Woche  
  **Sagen:** Ich war im November auf der Update Conference in Prag. Simona Toader hat dort gezeigt: Die Commits pro Woche auf GitHub sind von 20 Millionen auf 1,2 Milliarden gestiegen. Sechzigmal so viel – und niemand von uns liest sechzigmal so schnell.

- *Folie zeigt:* Jevons-Paradoxon  
  **Sagen:** David Golverdingen hat dazu ein altes Prinzip mitgebracht, das Jevons-Paradoxon: Wird etwas effizienter, verbrauchen wir mehr davon, nicht weniger. Als Dampfmaschinen sparsamer wurden, stieg der Kohleverbrauch.

- *Folie zeigt:* KI spart uns keine Arbeit: mehr Output, den jemand beurteilen muss  
  **Sagen:** Bei KI ist es genauso: Sie spart uns keine Arbeit, sie erzeugt mehr Output – und jemand muss den beurteilen.

- *Folie zeigt:* Der Engpass ist nicht mehr das Schreiben. Sondern das Entscheiden.  
  **Sagen:** Der Engpass ist nicht mehr das Schreiben. Sondern das Entscheiden.

⏸ Danach (nur auf dem Teleprompter): **Folie 3 · Wie die Branche Kontrolle sucht**

### Folie 3 · Wie die Branche Kontrolle sucht (Plan: bis 03:15)

- *Folie zeigt:* Leere Treppe: von weich nach hart  
  **Sagen:** Was tut die Branche dagegen? Ich habe aus den Talks sechs Ansätze mitgenommen und sie als Treppe sortiert, von weich nach hart.

- *Folie zeigt:* Stufe 1: Anweisungen & Skills (Toader)  
  **Sagen:** Erste Stufe: Anweisungen und Skills, also Regeln, die der Agent lesen soll.

- *Folie zeigt:* Stufe 2: Specs vor Code (Toader)  
  **Sagen:** Zweite Stufe: Specs vor dem Code, zum Beispiel mit GitHubs Spec Kit. Erst aufschreiben, was gebaut wird, dann darf der Agent loslegen. Simona Toader hat gezeigt: Spec Kit beginnt mit einer Constitution, den Grundregeln des Projekts, an denen jede Spec geprüft wird. Unsere erste Regel lautet: AI drafts, humans decide.

- *Folie zeigt:* Stufe 3: Governance (Golverdingen)  
  **Sagen:** Dritte Stufe: Governance. Golverdingens Regel: Wird ein KI-Tool von mehr als zwei Leuten genutzt, muss es gemeldet werden.

- *Folie zeigt:* Klammer: weich – Absprachen  
  **Sagen:** Das ist alles wichtig. Aber es sind Absprachen – und ein Modell kann eine Anweisung ignorieren.

- *Folie zeigt:* Stufe 4: Tests zuerst (Toader)  
  **Sagen:** Ab hier wird es hart. Tests zuerst: Der Agent muss erst einen roten Test sehen, bevor Code entsteht.

- *Folie zeigt:* Stufe 5: Fähigkeiten begrenzen (Duszyński)  
  **Sagen:** Fähigkeiten begrenzen. Kajetan Duszyński hat es so gesagt: “The server sets the limits, not the model.”

- *Folie zeigt:* Stufe 6: Beobachtbarkeit (Nasarre)  
  **Sagen:** Und Beobachtbarkeit: Christophe Nasarre hat gezeigt, wie man mit Hooks jeden Schritt eines Agents mitschreibt.

- *Folie zeigt:* Klammer: hart – im System verankert. Prompts sind Bitten. Architektur ist Durchsetzung.  
  **Sagen:** Prompts sind Bitten. Architektur ist Durchsetzung. Man braucht beides, in Schichten.

⏸ Danach (nur auf dem Teleprompter): **Folie 4 · Vier Talks, eine App**

### Folie 4 · Vier Talks, eine App (Plan: bis 06:30)

- *Folie zeigt:* Vier Talks, eine App: Mini-Reports  
  **Sagen:** Ich wollte wissen, ob das in der Praxis trägt. Also habe ich die Ideen aus vier Talks in eine kleine App gebaut: Mini-Reports. Eine KI darf dort Berichte entwerfen, aber nur ein Mensch darf sie veröffentlichen.

- *Folie zeigt:* Tor 1: Spec + Review – Mensch schreibt „approved“  
  **Sagen:** Erstes Tor: die Spec und ihr Review, geprüft gegen unsere Constitution. Geplant wird erst, wenn ein Mensch „approved“ schreibt.

- *Folie zeigt:* Tor 2: Agent-Loop, test-first – rot → grün  
  **Sagen:** Zweites Tor: der Agent-Loop, test-first. Erst rot, dann grün, und ein Mensch prüft die Commits.

- *Folie zeigt:* Tor 3 (live): KI-Entwurf per MCP – kein Tool zum Veröffentlichen  
  **Sagen:** Drittes Tor, live: Die KI legt per MCP einen Entwurf an. Ein Werkzeug zum Veröffentlichen hat sie nicht.

- *Folie zeigt:* Tor 4 (live): Mensch veröffentlicht – “AI drafts, humans publish.”  
  **Sagen:** Viertes Tor, auch live: Ein Mensch klickt auf „Veröffentlichen“. Duszyński: “AI drafts, humans publish.”

- *Folie zeigt:* Band: Flight Recorder – jeder Tool-Aufruf wird mitgeschrieben  
  **Sagen:** Und darunter läuft die ganze Zeit ein Flight Recorder mit: Jeder Tool-Aufruf wird per Hook mitgeschrieben. Ich zeige es euch.

⏸ Danach (nur auf dem Teleprompter): **Demo 1 · Spec**

### Demo 1 · Spec (Plan: bis 06:30)

- *Bild:* Titelkarte „Demo 1 · Spec“, dann die Spec „Report comparison“.  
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

⏸ Danach (nur auf dem Teleprompter): **Demo 2 · Review**

### Demo 2 · Review (Plan: bis 06:30)

- *Bild:* Cursor klickt Tab 2, Titelkarte; die Zähler 3 Blocker · 4 Major · 2 Minor pulsieren.  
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

⏸ Danach (nur auf dem Teleprompter): **Demo 3 · Agent Loop**

### Demo 3 · Agent Loop (Plan: bis 06:30)

- *Bild:* Cursor klickt Tab 3, Titelkarte; die Kacheln zählen hoch.  
  *Untertitel:* Ein aufgezeichneter Lauf: Hooks protokollieren jeden Tool-Aufruf.  
  **Sagen:** Nach dem Approve hat der Agent gebaut. Hooks haben jeden Schritt mitgeschrieben: 33 Tool-Aufrufe in knapp zehn Minuten.

- *Bild:* Spotlight auf die Kachel „Rot → Grün“.  
  *Untertitel:* Rot → Grün: erst der fehlschlagende Test, dann der Code.  
  **Sagen:** Dreimal Rot nach Grün: Der Agent schreibt zuerst einen Test, sieht ihn scheitern, und erst dann den Code.

- *Bild:* Cursor klickt „Vollansicht öffnen“, die Zeitachse erscheint.  
  *Untertitel:* Die Zeitachse zeigt Test-first schwarz auf weiß.  
  **Sagen:** In der Zeitachse sieht man das Schritt für Schritt. Wir gehen die Testläufe von alt nach neu durch.

- *Bild:* Spotlight auf einen roten Testlauf. **Kommt mehrmals, ein Klick pro Testlauf**, abwechselnd mit grün.  
  *Untertitel:* ❌ Tests rot – der neue Test schlägt fehl, wie geplant  
  **Sagen:** Rot: Der neue Test schlägt fehl. So soll es sein.

- *Bild:* Spotlight auf einen grünen Testlauf.  
  *Untertitel:* ✅ Tests grün  
  **Sagen:** Grün: Jetzt ist der Code da.

- *Bild:*   
  *Untertitel:* Vertrauen durch Beobachtbarkeit, nicht durch Hoffnung.  
  **Sagen:** Ich muss dem Agenten nicht blind vertrauen. Ich kann nachsehen, was er getan hat.

⏸ Danach (nur auf dem Teleprompter): **Demo 4 · KI-Entwurf**

### Demo 4 · KI-Entwurf (Plan: bis 06:30)

- *Bild:* Titelkarte, dann die Berichte-Liste.  
  *Untertitel:* Die Berichte-Liste. Sie aktualisiert sich alle 2 Sekunden.  
  **Sagen:** Jetzt die eigentliche App: Berichte. Drei sind veröffentlicht, einer ist ein Entwurf – alle von Menschen.

- *Bild:* Rechts fährt das Claude-Fenster herein, der Prompt wird getippt.  
  *Untertitel:* Der Autopilot spielt Claude: echter MCP-Server, echter Tool-Aufruf.  
  **Sagen:** Rechts spielt der Autopilot den Chat mit Claude. Der Prompt ist ganz normal: „Erstelle einen Bericht: Umsatz Q3 nach Region“.

- *Bild:* Der Tool-Aufruf mit seinen Argumenten erscheint. Hier wird noch nichts gesendet – erst erklären, dann klicken.  
  *Untertitel:* Tool-Aufruf create_report_draft: Q3, abgeschlossene Bestellungen, nach Region.  
  **Sagen:** Daraus wird ein Tool-Aufruf mit klaren Argumenten: Juli bis September, nur abgeschlossene Bestellungen, nach Region. Die KI hat genau vier Tools – drei lesen, eins legt Entwürfe an.

- *Bild:* Der echte MCP-Server antwortet, „✓ Entwurf #… angelegt“.  
  *Untertitel:* ✓ Entwurf angelegt – Status Draft, erstellt von ai.  
  **Sagen:** Der MCP-Server antwortet: Entwurf angelegt, Status Draft, erstellt von ai.

- *Bild:* Die neue Zeile 🤖 KI-Entwurf leuchtet auf, Spotlight darauf.  
  *Untertitel:* 🤖 KI-Entwurf – erscheint ohne Neuladen. Veröffentlichen kann die KI nicht.  
  **Sagen:** Da ist er, markiert als KI-Entwurf. Veröffentlichen kann die KI nicht – dafür gibt es kein Tool.

⏸ Danach (nur auf dem Teleprompter): **Demo 5 · Mensch entscheidet**

### Demo 5 · Mensch entscheidet (Plan: bis 06:30)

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

- *Bild:* Das Chatfenster zeigt die **echte** Antwort von `tools/list`: vier Werkzeuge, keins zum Veröffentlichen.  
  *Untertitel:* Die echte Werkzeugliste des MCP-Servers: kein Werkzeug zum Veröffentlichen.  
  **Sagen:** Und wenn ich Claude bitte, selbst zu veröffentlichen? Hier ist die echte Werkzeugliste des Servers: vier Werkzeuge, keins zum Veröffentlichen. Die KI hat 90 Prozent der Arbeit gemacht – die 10 Prozent mit Verantwortung bleiben beim Menschen.

⏸ Danach (nur auf dem Teleprompter): **Folie 5 · Wo sitzt der Mensch?**

### Folie 5 · Wo sitzt der Mensch? (Plan: bis 07:45)

- *Folie zeigt:* Drei Positionen auf einer Linie, noch grau  
  **Sagen:** Die Demo zeigt eine Haltung. Man kann den Menschen an drei Stellen hinsetzen.

- *Folie zeigt:* Links: Überall – jeden Schritt freigeben  
  **Sagen:** Links: überall. Der Mensch gibt jeden einzelnen Schritt frei. Klingt sicher, skaliert aber nicht – nach dem zwanzigsten Dialog klickt man nur noch auf „Ja“.

- *Folie zeigt:* Rechts: Nirgends – „Hands-off“  
  **Sagen:** Rechts: nirgends. Komplett hands-off – Agents planen, bauen und mergen allein. Das ist schnell. Aber wenn etwas schiefgeht, weiß niemand, was passiert ist.

- *Folie zeigt:* Mitte: An den Toren – Absicht · Merge · Veröffentlichen  
  **Sagen:** In Prag habe ich vor allem die Mitte gesehen. Bei David Golverdingen werden Pläne von Menschen reviewt, und Kajetan Duszyński hat es in vier Wörtern gesagt: “AI drafts, humans publish.”

- *Folie zeigt:* Nicht überall. Nicht nirgends. An den Toren.  
  **Sagen:** Nicht überall, nicht nirgends: an den Toren. Bei der Absicht, beim Merge und beim Veröffentlichen – dort, wo Verantwortung entsteht.

⏸ Danach (nur auf dem Teleprompter): **Folie 6 · Was KI mit unserem Kopf macht**

### Folie 6 · Was KI mit unserem Kopf macht (Plan: bis 09:00)

- *Folie zeigt:* Zwei Spalten: Die Falle · Was hilft  
  **Sagen:** Bleibt die Frage, was das mit uns selbst macht. Drei Fallen, die ich bei mir selbst merke.

- *Folie zeigt:* Falle 1: Kontextwechsel (Susanne B. L. Hou)  
  **Sagen:** Erstens: Kontextwechsel. Susanne Hou hatte in Prag einen ganzen Talk über Fokus. Mit Agents wird das extremer: Drei laufen parallel, und jede Rückfrage reißt mich aus dem Gedanken.

- *Folie zeigt:* Hilft: Fokus-Inseln  
  **Sagen:** Was hilft, sind Fokus-Inseln: Zeit zum Denken und Zeit zum Prüfen trennen, Rückfragen gesammelt abarbeiten.

- *Folie zeigt:* Falle 2: Abnick-Müdigkeit  
  **Sagen:** Zweitens: Abnick-Müdigkeit. Nach dem zwanzigsten guten Ergebnis liest man nicht mehr richtig hin.

- *Folie zeigt:* Hilft: kleine Diffs, zuerst die Tests lesen  
  **Sagen:** Dagegen helfen kleine Diffs, zuerst die Tests lesen, und vorher festlegen, was ich prüfe.

- *Folie zeigt:* Falle 3: Vom Autor zum Lektor  
  **Sagen:** Drittens: Wir werden vom Autor zum Lektor. Weniger selbst schreiben, mehr beurteilen – das fühlt sich erst wie Kontrollverlust an.

- *Folie zeigt:* Hilft: Urteilen ist die Arbeit  
  **Sagen:** Aber Urteilen ist die Arbeit. Und einen Entwurf wegzuwerfen ist kein Scheitern.

- *Folie zeigt:* Kontrolle heißt auch, die eigene Aufmerksamkeit zu steuern.  
  **Sagen:** Kontrolle heißt auch, die eigene Aufmerksamkeit zu steuern.

⏸ Danach (nur auf dem Teleprompter): **Folie 7 · Abschluss**

### Folie 7 · Abschluss (Plan: bis 10:00)

- *Folie zeigt:* Roboter fragt: „Darf ich jetzt veröffentlichen?“  
  **Sagen:** Wenn ihr drei Dinge mitnehmt: Erst spezifizieren, dann generieren. Tore sichtbar machen – ein Wort, ein Button, ein roter Test. Und Grenzen mit Architektur durchsetzen, nicht mit Prompts.

- *Folie zeigt:* Mensch antwortet: „Nein. Aber danke für den Entwurf.“  
  **Sagen:** Und so sieht das im besten Fall aus: Der Agent fragt „Darf ich jetzt veröffentlichen?“ – und der Mensch sagt: „Nein. Aber danke für den Entwurf.“

- *Folie zeigt:* Zitat: Wir beherrschen KI nicht, indem wir sie bremsen …  
  **Sagen:** Wir beherrschen KI nicht, indem wir sie bremsen. Sondern indem wir entscheiden, wo sie aufhört und der Mensch beginnt. Danke!

Die letzte Folie bleibt für Fragen stehen. **Esc** beendet den Autopiloten.

## Wenn etwas schiefgeht

| Problem | Was passiert / was du tust |
|---|---|
| Ein Demo-Schritt klappt nicht | Gelbe Zeile „… übersprungen: …“, dann der nächste Teil. Weiterreden. |
| Demo 4 schlägt fehl (MCP) | Demo 5 wird auch übersprungen. Geschichte erzählen, Screenshots `demo\screenshots\05`/`06` zeigen. |
| Du verlierst den Faden | Teleprompter lesen; nichts läuft ohne deinen Klick weiter. |
| Eine Frage zu einer früheren Folie | ← (nur innerhalb der Folienblöcke 1–4 bzw. 5–7). |
| Gar nichts startet | Terminal schließen, `controlling-the-ai-chaos.pptx` öffnen, Demo von Hand nach `demo-runbook.md`. |

## Links für den Chat

Am Ende (oder bei der ersten Frage nach der Spec) den deutschen Block aus
[`docs/talk/links.md`](talk/links.md) in den Meeting-Chat kopieren: Spec, Review, Skill, Regeln, Code der Tore und
die Quellen aus Prag. Die Repo-Links funktionieren erst, wenn das Repo öffentlich ist.

## Nach der Probe

Jede Probe hinterlässt einen KI-Bericht. Vor dem Auftritt deshalb immer:

```powershell
pwsh scripts/demo-reset.ps1
pwsh scripts/demo-check.ps1
```
