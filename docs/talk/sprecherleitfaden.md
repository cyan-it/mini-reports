# Sprecherleitfaden: „Controlling the (AI) Chaos“

> **Hinweis (7. Dezember 2026):** Der Talk läuft jetzt komplett im Autopiloten (`pwsh scripts/demo-autopilot.ps1`):
> Folien und Demo in einem Fenster, ein Klick pro Schritt. Die gültigen Sprechtexte stehen in
> [`../autopilot-guide.md`](../autopilot-guide.md) (aus dem Code erzeugt), die Grundideen und Antworten auf Fragen
> in [`Leitfaden-Controlling-the-AI-Chaos.docx`](Leitfaden-Controlling-the-AI-Chaos.docx)
> (englisch: [`../autopilot-guide.en.md`](../autopilot-guide.en.md), [`Guide-Controlling-the-AI-Chaos.docx`](Guide-Controlling-the-AI-Chaos.docx)). Diese Datei und die
> `.pptx` bleiben als eingefrorener Notfall-Plan und werden nicht mehr gepflegt.

10 Minuten, 7 Folien, eine Live-Demo. Folien: [controlling-the-ai-chaos.pptx](controlling-the-ai-chaos.pptx).
Technischer Demo-Ablauf mit allen Fallbacks: [../demo-runbook.md](../demo-runbook.md).

Die Texte unter **„Was du sagst“** sind zum Vorlesen formuliert (ca. 130 Wörter pro Minute). Sie stehen auch in
den Sprechernotizen der Folien. Sprich sie frei nach; die fett markierten Sätze sind die, die wörtlich
hängen bleiben sollen.

| Teil | Folie | Zeit | Kernsatz |
|---|---|---|---|
| 1 | Titelbild | 0:00–0:45 | Die Frage ist, wo der Mensch die Hand auf dem Knopf hat. |
| 2 | Das Chaos in Zahlen | 0:45–1:45 | Der Engpass ist nicht mehr das Schreiben, sondern das Entscheiden. |
| 3 | Wie die Branche Kontrolle sucht | 1:45–3:15 | Prompts sind Bitten. Architektur ist Durchsetzung. |
| 4 | Vier Talks, eine App (Demo) | 3:15–6:30 | Die KI *kann* nicht veröffentlichen. |
| 5 | Wo sitzt der Mensch? | 6:30–7:45 | Nicht überall, nicht nirgends: an den Toren. |
| 6 | Was KI mit unserem Kopf macht | 7:45–9:00 | Kontrolle heißt auch, die eigene Aufmerksamkeit zu steuern. |
| 7 | Abschluss | 9:00–10:00 | Wir entscheiden, wo die KI aufhört und der Mensch beginnt. |

---

## Vorbereitung (30 Minuten vorher)

1. Reset und Check laut [demo-runbook.md](../demo-runbook.md): `demo-reset.ps1`, dann `demo-check.ps1` muss grün sein.
2. Web-App starten, Claude Desktop starten (MCP-Server „mini-reports“ mit 4 Tools).
3. Browser-Tabs: **Talk** (`https://localhost:7171/talk?tab=1`) und **Berichte** (`https://localhost:7171/reports`).
4. PowerPoint im Referentenmodus; Notizen zeigen die Texte aus diesem Leitfaden.
5. Benachrichtigungen aus (Teams, Outlook). Passt zu Teil 6 – und es wäre peinlich, wenn mitten im Satz über
   Kontextwechsel ein Teams-Pling kommt.
6. Wasser bereitstellen. Uhr oder Timer sichtbar.

**Fenster-Wechsel üben:** PowerPoint → Browser → Claude Desktop → zurück zu PowerPoint. Mit `Alt+Tab` geht es am
schnellsten. In PowerPoint geht es mit der Folien-Nummer + `Enter` direkt zu einer Folie (z. B. `5` `Enter`).

---

## Teil 1 · Einstieg (0:00–0:45) · Folie 1, Titelbild

**Ziel:** Lacher oder zumindest Wiedererkennen. Das Thema in einem Bild.

### Was du sagst

> Kommt euch das bekannt vor? Überall Agents, die gleichzeitig etwas wollen: einer will mehr Features, einer
> trinkt Kaffee und findet Chaos völlig okay, einer fragt „Delete all?“ – und mittendrin ein Mensch, die Hand
> auf dem Knopf „Stay calm“.
> Ich war im November auf der Update Conference in Prag. Fast jeder Talk zum Thema KI hat sich um genau
> diese Frage gedreht: Wie behalten wir die Kontrolle, wenn KI schneller produziert, als wir lesen können?
> **Die Frage ist nicht, ob wir Agents nutzen. Die Frage ist, wo der Mensch die Hand auf dem Knopf hat.**

### Hinweise

- Kurz auf Details im Bild zeigen: „Delete all? – No“ und den Knopf „Stay calm“. Das „No“ ist ein guter Aufhänger
  für später: In der Demo-App gibt es gar kein Löschen.
- Nicht zu lange beim Bild bleiben; nach ca. 45 Sekunden weiter.

---

## Teil 2 · Das Chaos (0:45–1:45) · Folie 2, „Das Chaos in Zahlen“

**Ziel:** Zeigen, dass das Chaos messbar ist, und den Engpass benennen.

### Was du sagst

> Wie groß das Chaos ist, hat Simona Toader in Prag mit einer Zahl gezeigt: Auf GitHub ist die Zahl der
> Commits pro Woche von 20 Millionen auf 1,2 Milliarden gestiegen. Das ist sechzigmal so viel.
> Niemand von uns liest sechzigmal so schnell.
> David Golverdingen hat dazu ein altes Prinzip aus der Ökonomie mitgebracht, das Jevons-Paradoxon: Wenn
> etwas effizienter wird, verbrauchen wir mehr davon, nicht weniger. Als Dampfmaschinen sparsamer wurden,
> stieg der Kohleverbrauch. Bei KI ist es genauso: Sie spart uns keine Arbeit, sie erzeugt mehr Output – und
> jemand muss den beurteilen.
> **Der Engpass ist nicht mehr das Schreiben. Sondern das Entscheiden.**

### Hinweise

- Die „60×“ ist gerundet: 1,2 Mrd. ÷ 20 Mio. = 60. **Vor dem Talk in der Aufzeichnung von Toader prüfen**, ob die
  Zahlen so genannt wurden (deine Notiz: „ca. Sommer 2026“).
- Beim Kernsatz auf das orange Wort „Entscheiden“ zeigen.

---

## Teil 3 · Wie die Branche Kontrolle sucht (1:45–3:15) · Folie 3, die Treppe

**Ziel:** Ordnung in die vielen Ansätze bringen: von weichen zu harten Kontrollen.

### Was du sagst

> Was tut die Branche dagegen? Ich habe aus den Talks sechs Ansätze mitgenommen und sie als Treppe sortiert,
> von weich nach hart.
> Die ersten drei sind Absprachen. Anweisungen und Skills, also Regeln, die der Agent lesen soll. Specs vor
> dem Code, wie mit GitHubs Spec Kit. Simona Toader hat gezeigt: Spec Kit beginnt mit einer Constitution, den
> Grundregeln des Projekts, an denen jede Spec geprüft wird. Unsere erste Regel lautet: AI drafts, humans decide.
> Und Governance, zum Beispiel Golverdingens Regel: Wird ein KI-Tool von
> mehr als zwei Leuten genutzt, muss es gemeldet werden.
> Das ist alles wichtig. Aber ein Modell kann eine Anweisung ignorieren.
> Die drei grünen Stufen sind im System verankert. Tests, die erst rot sein müssen, bevor Code entsteht.
> Fähigkeiten, die es schlicht nicht gibt – Kajetan Duszyński hat es so gesagt: “The server sets the limits,
> not the model.” Und Beobachtbarkeit: Christophe Nasarre hat gezeigt, wie man mit Hooks jeden Schritt eines
> Agents mitschreibt.
> **Prompts sind Bitten. Architektur ist Durchsetzung.** Man braucht beides, in Schichten.

### Hinweise

- Mit der Hand die Treppe „hochgehen“, von links nach rechts.
- Duszyńskis Zitat ist aus deinen Notizen rekonstruiert („Der Server bzw. die Domäne muss die Grenzen setzen,
  nicht das Modell“). **Wortlaut in der Aufzeichnung prüfen.**
- Wenn die Zeit knapp ist: nur die Gruppen „weich“ und „hart“ erklären, nicht jede Stufe.

---

## Teil 4 · Demo (3:15–6:30) · Folie 4, „Vier Talks, eine App“

**Ziel:** Beweisen, dass die Ideen in echtem Code funktionieren. Höhepunkt: Die KI kann nicht veröffentlichen.

### Was du sagst

> Ich wollte wissen, ob das in der Praxis trägt. Also habe ich die Ideen aus vier Talks in eine kleine App
> gebaut: Mini-Reports. Eine KI darf dort Berichte entwerfen, aber nur ein Mensch darf sie veröffentlichen.
> Auf dem Weg dahin gibt es vier Tore – das seht ihr hier. Das erste: die Spec und ihr Review, geprüft gegen
> unsere Constitution. Und darunter läuft die ganze Zeit ein Flight
> Recorder mit. Ich zeige es euch kurz.

### Ablauf (ca. 3 Minuten)

**Schritt 1 · Spec und Review (ca. 30 s)** – Browser, Tab **Talk**, Taste **1**, dann **2**.

> Das ist eine bewusst schwache Spec: vier Sätze, „soll gut aussehen“. Gibt man das einem Agent, hat man in
> zwei Minuten Code – den falschen. Deshalb prüft die KI zuerst die Spec: drei Blocker, vier Major, zwei Minor,
> jeweils mit einer konkreten Frage. Und erst wenn ein Mensch wörtlich „approved“ schreibt, darf geplant
> werden. „Sieht gut aus“ zählt nicht.

**Schritt 2 · Agent-Loop (ca. 45 s)** – Taste **3**, Quelle „Aufgezeichneter Lauf“.

> Das ist ein aufgezeichneter Lauf, in dem der Agent das Feature umgesetzt hat. 33 Tool-Aufrufe, in knapp zehn
> Minuten. Wichtig ist das hier: dreimal rot, dann grün. Der Agent schreibt erst einen Test, der fehlschlägt,
> dann den Code. Und das sehe ich nicht, weil der Agent es mir erzählt, sondern weil ein Hook jeden Aufruf
> mitschreibt. **Vertrauen durch Beobachtbarkeit, nicht durch Hoffnung.**

**Schritt 3 · Live: KI-Entwurf (ca. 1 min)** – Claude Desktop links, Browser-Tab **Berichte** rechts. Tippen:

```text
Erstelle einen Bericht: Umsatz Q3 nach Region
```

> Jetzt live. Ich bitte Claude um einen Bericht. Claude nutzt dafür unseren MCP-Server – MCP ist einfach ein
> Standard, mit dem eine KI die Werkzeuge einer Anwendung benutzen kann. … Da ist er: rechts erscheint ein
> neuer Bericht mit dem Badge „KI-Entwurf“. Ein Entwurf, nicht mehr.

**Schritt 4 · Mensch veröffentlicht (ca. 45 s)** – Bericht anklicken, Zahlen zeigen, „Veröffentlichen“ → „Ja, veröffentlichen“. Dann in Claude Desktop tippen:

```text
Veröffentliche den Bericht.
```

> Ich schaue mir die Zahlen an – Zeitraum, Filter, Summen. Passt. Ich veröffentliche. Jetzt steht da:
> veröffentlicht von: Mensch.
> Und wenn ich Claude bitte, selbst zu veröffentlichen? Es geht nicht. Nicht, weil wir es verboten haben,
> sondern weil es kein Werkzeug dafür gibt. Der Code dafür ist für den MCP-Server nicht einmal sichtbar.
> **Die KI hat 90 Prozent der Arbeit gemacht. Die 10 Prozent, die Verantwortung tragen, bleiben beim Menschen.**

### Wenn etwas schiefgeht

- **Claude wählt falsche Filter** (z. B. ohne Status „Completed“): nicht verstecken, sondern nutzen:
  „Genau deshalb entscheidet ein Mensch.“ Entwurf nicht veröffentlichen.
- **Claude/MCP reagiert nicht:** Screenshots `demo\screenshots\05-…` und `06-…` zeigen und die Geschichte erzählen.
- **Zeile erscheint nicht:** F5 im Berichte-Tab.
- **Zeit ist knapp:** Schritt 2 weglassen und nur auf das Flight-Recorder-Band der Folie zeigen.

Danach zurück zu PowerPoint, Folie 5.

---

## Teil 5 · Wo sitzt der Mensch? (6:30–7:45) · Folie 5

**Ziel:** Die eigene Position klar machen – zwischen zwei Extremen.

### Was du sagst

> Die Demo zeigt eine Haltung. Man kann den Menschen an drei Stellen hinsetzen.
> Links: überall. Der Mensch gibt jeden einzelnen Schritt frei. Klingt sicher, skaliert aber nicht. Nach dem
> zwanzigsten Dialog klickt man nur noch auf „Ja“.
> Rechts: nirgends. Komplett hands-off – Agents planen, bauen und mergen allein. Das ist schnell. Aber wenn
> etwas schiefgeht, weiß niemand, was eigentlich passiert ist.
> In Prag habe ich vor allem die Mitte gesehen. Bei David Golverdingen werden Pläne von Menschen reviewt, und
> der Skill fordert das sogar selbst ein. Und Kajetan Duszyński hat es in vier Wörtern gesagt: “AI drafts,
> humans publish.”
> **Nicht überall, nicht nirgends: an den Toren.** Bei der Absicht, also der Spec. Beim Merge, mit Tests und
> Review. Und beim Veröffentlichen. Dort, wo Verantwortung entsteht.

### Hinweise

- Golverdingen, aus deinen Notizen: „Pläne mit Menschen reviewen → der Skill fordert das selbst ein“. Genau das
  macht auch der spec-review-Skill in der Demo – darauf kannst du zurückverweisen.
- Mit der Hand von links nach rechts über die Linie gehen und in der Mitte stehen bleiben.

---

## Teil 6 · Was KI mit unserem Kopf macht (7:45–9:00) · Folie 6

**Ziel:** Die menschliche Seite. Jede Zeile: erst die Falle (links), dann was hilft (rechts).

### Was du sagst

> Bleibt die Frage, was das mit uns selbst macht. Drei Fallen, die ich bei mir selbst merke.
> Erstens: Kontextwechsel. Susanne Hou hatte in Prag einen ganzen Talk über Fokus in einer zersplitterten Welt.
> Mit Agents wird das extremer: Drei Agents laufen parallel, und jede Rückfrage reißt mich aus dem Gedanken.
> Was hilft, sind Fokus-Inseln: Zeit zum Denken und Zeit zum Prüfen trennen, Rückfragen gesammelt abarbeiten.
> Zweitens: Abnick-Müdigkeit. Nach dem zwanzigsten guten Ergebnis liest man nicht mehr richtig hin. Dagegen
> helfen kleine Diffs, zuerst die Tests lesen, und vorher festlegen, was ich prüfe.
> Drittens: Wir werden vom Autor zum Lektor. Weniger selbst schreiben, mehr beurteilen – das fühlt sich erst
> wie Kontrollverlust an. Aber Urteilen ist die Arbeit. Und einen Entwurf wegzuwerfen ist kein Scheitern.
> **Kontrolle heißt auch, die eigene Aufmerksamkeit zu steuern.**

### Hinweise

- „Bei mir selbst“ macht es persönlich und glaubwürdig. Ein eigenes Beispiel einbauen, falls dir eins einfällt
  (z. B. mehrere Claude-Sessions gleichzeitig).
- Bezug zum Jevons-Paradoxon aus Teil 2: Mehr Output heißt mehr Entscheidungen – auch für jeden Einzelnen.

---

## Teil 7 · Abschluss (9:00–10:00) · Folie 7

**Ziel:** Drei Sätze zum Mitnehmen, dann das Zitat, dann Fragen.

### Was du sagst

> Wenn ihr drei Dinge mitnehmt: Erst spezifizieren, dann generieren. Tore explizit machen – ein Wort, ein Button,
> ein roter Test. Und Grenzen mit Architektur durchsetzen, nicht mit Prompts.
> Und rechts seht ihr, wie das im besten Fall aussieht. Der Agent fragt: „Darf ich jetzt veröffentlichen?“ Und
> der Mensch sagt: „Nein. Aber danke für den Entwurf.“
> **Wir beherrschen KI nicht, indem wir sie bremsen. Sondern indem wir entscheiden, wo sie aufhört und der
> Mensch beginnt.**
> Danke! Habt ihr Fragen?

### Hinweise

- Das Zitat langsam sprechen, dann eine kurze Pause, dann „Danke“.
- Auf dieser Folie stehen bleiben, solange Fragen kommen.

---

## Fragen und Antworten

### Zum Prozess

**„Ist Spec-first nicht einfach Wasserfall?“**
Nein. Die Spec ist eine Seite und zehn Minuten Arbeit, und die KI hilft beim Schreiben. Es geht nicht um
Dokumente, sondern um Entscheidungen, *bevor* der Agent in zwei Minuten den falschen Code schreibt. Der Zyklus
bleibt kurz und iterativ.

**„Lohnt sich das auch für kleine Aufgaben?“**
Für einen Tippfehler nicht. Die Tore skalieren mit dem Risiko: Je mehr eine Änderung kaputt machen kann, desto
mehr Tore. In Mini-Reports ist das Veröffentlichen das wichtigste Tor, weil dort Zahlen an andere gehen.

**„Wie fangen wir im Team an?“**
Klein. Golverdingens Talk hieß nicht ohne Grund „Adoption is the hard part“. Ein Skill, den alle nutzen, ein
Tor, das alle verstehen. Und die Regel: Was mehr als zwei Leute nutzen, wird bekannt gemacht und geprüft.

**„Funktioniert das nur mit Claude?“**
Nein. Die Konzepte sind werkzeugunabhängig: Spec Kit ist von GitHub und unterstützt mehrere Agents, Nasarres
Flight Recorder funktioniert für GitHub Copilot, Cursor und Claude, und MCP ist ein offener Standard.

### Zur Technik

**„Kann das Modell den Skill oder die Regeln in CLAUDE.md einfach ignorieren?“**
Ja. Prompts sind weiche Leitplanken. Deshalb gibt es die harten: Tests, Grenzen im Code, fehlende Werkzeuge und
Hooks. Defense in Depth – mehrere Schichten.

**„Schummelt der Agent nicht, indem er Tests abschwächt?“**
Das kann passieren. Deshalb schaut man im Review zuerst auf die Test-Änderungen, und deshalb kleine Commits:
Tests landen vor oder mit dem Code, den sie prüfen.

**„Was ist MCP genau?“**
Das Model Context Protocol, ein offener Standard, mit dem eine Anwendung der KI Werkzeuge anbietet: Name,
Beschreibung, Parameter. Der Mini-Reports-Server bietet vier Werkzeuge an: Berichte auflisten, ein Ergebnis
abrufen, Bestellungen abfragen und einen Entwurf anlegen. Veröffentlichen, Ändern oder Löschen gibt es nicht.

**„Woher weiß die KI, dass ‚Umsatz‘ nur abgeschlossene Bestellungen meint?“**
Aus der Beschreibung des Werkzeugs. Golverdingen hat genau das gezeigt: Die Metadaten im Server bestimmen die
Qualität der Antworten. Gute Beschreibungen sind die eigentliche Schnittstelle.

**„MCP-Annotations sind doch nur Hinweise – kann ein Server nicht lügen?“**
Doch. Annotations helfen ehrlichen Clients, z. B. bei Rückfragen vor riskanten Aufrufen. Die echte Grenze ist,
was der Server überhaupt kann. Duszyński: Werkzeuge gelten standardmäßig als „destructive“, man sollte sie
explizit annotieren.

**„Warum kann die KI wirklich nicht veröffentlichen?“**
Die Methode zum Veröffentlichen ist im Code `internal`. Nur die Web-Oberfläche und die Tests dürfen sie sehen,
der MCP-Server nicht. Wer im MCP-Projekt einen Aufruf schreibt, bekommt einen Compiler-Fehler. Die Grenze liegt
also in der Domäne, nicht nur in der Schnittstelle.

**„Können Hooks auch etwas verhindern, nicht nur mitschreiben?“**
Ja. Ein Hook vor einem Tool-Aufruf kann den Aufruf ablehnen, z. B. gefährliche Befehle. Im Demo schreiben wir nur
mit, aber es ist derselbe Mechanismus. Der Flight Recorder bricht übrigens nie ab: Beobachtung darf das
Beobachtete nicht stören.

**„Welche Daten sieht die KI?“**
In der Demo nur erfundene Bestelldaten in einer lokalen Datenbank. Der MCP-Server läuft lokal, und Abfragen haben
ein festes Limit. Im echten Einsatz gilt dieselbe Frage wie bei jedem Werkzeug: Was darf es sehen? Das
entscheidet wieder der Server, nicht das Modell.

**„Warum gibt es kein Löschen?“**
Bewusste Designentscheidung: Was nicht existiert, kann auch keine KI aufrufen. Wie im Titelbild: „Delete all?“ –
„No“.

### Zum Menschen

**„Warum nicht einfach hands-off, wenn die KI so gut ist?“**
Weil Verantwortung nicht mitwandert. Wenn etwas schiefgeht, hat ein Mensch gemergt oder veröffentlicht. Und das
Jevons-Paradoxon gilt auch hier: Je besser die KI, desto mehr Output – und desto wichtiger die wenigen Stellen,
an denen ein Mensch entscheidet. Die Prager Talks haben deshalb nicht weniger Kontrolle gezeigt, sondern
gezieltere: Pläne reviewen (Golverdingen), Grenzen im Server (Duszyński), Agents beobachten (Nasarre).

**„Wie geht ihr mit den vielen Kontextwechseln um?“**
Fokus-Inseln: feste Zeiten für eigene Arbeit und für Reviews, Benachrichtigungen bündeln, nicht fünf Agents
gleichzeitig laufen lassen, nur weil es geht. Susanne Hou hat in ihrem Talk z. B. Tab-Gruppen als „Inseln“ und
Aufgabenlisten (ClickUp, Todoist) gezeigt.

**„Macht KI uns nicht arbeitslos?“**
Das Jevons-Paradoxon spricht eher dagegen: Mehr Effizienz erzeugt mehr Software und mehr Entscheidungen. Die
Arbeit verschiebt sich vom Schreiben zum Urteilen.

### Bonus

**„Auf welchem Stack läuft die App?“**
.NET 11 mit Blazor Server, EF Core und SQLite, ein MCP-Server über stdio, Tests mit xUnit. Und mit Runtime Async
aus .NET 11, ebenfalls ein Thema in Prag (Brandon Minnick).

---

## Vor dem Talk prüfen

- [ ] Toader: 20 Mio. → 1,2 Mrd. Commits pro Woche (Aufzeichnung)
- [ ] Duszyński: Wortlaut „The server sets the limits, not the model“ und „AI drafts, humans publish“
- [ ] Demo einmal komplett durchgespielt, inklusive Fenster-Wechsel
- [ ] Gesamtzeit einmal mit Stoppuhr geprobt (Ziel: 9:30, damit Puffer bleibt)

Aufzeichnungen: <https://now.updateconference.net/event/ucp26/videolist>
