namespace MiniReports.Autopilot;

/// <summary>
/// One step of the talk: what the audience sees (the caption bar in the demo, a short description for slides), what the
/// presenter says (teleprompter and docs/autopilot-guide.md) and, for slides, which step of the slide it reveals.
/// Every beat ends at a stop (spec 004, US 7). Captions may contain {0}, {1}, … placeholders.
/// Kind "cta" shows the caption in the accent colour (the punchlines).
/// </summary>
public sealed record Beat(string Id, string Part, string Caption, string Say, int? Step = null, bool Optional = false, string Kind = "info");

/// <summary>
/// The speaker script: the single source for captions and speaker texts, in playing order. The slide texts follow
/// docs/talk/sprecherleitfaden.md ("Was du sagst"); the slides themselves are drawn by slides.js.
/// </summary>
public static class Script
{
    public static readonly IReadOnlyList<Beat> All =
    [
        new("start", "start", "Startbildschirm",
            "Hallo zusammen, schön, dass ihr da seid! Mit dem ersten Klick geht es los."),

        // ---- Folie 1 · Titelbild ----
        new("s1.chaos", "slide1", "Titelbild: Agents im Chaos, ein Mensch mittendrin",
            "Kommt euch das bekannt vor? Überall Agents, die gleichzeitig etwas wollen: Einer will mehr Features, einer trinkt Kaffee und findet Chaos völlig okay.", 1),
        new("s1.delete", "slide1", "Zoom auf „Delete all?“ – angekreuzt: No",
            "Einer fragt „Delete all?“ – zum Glück ist „No“ angekreuzt. Merkt euch das: In der Demo-App gibt es gar kein Löschen.", 2),
        new("s1.calm", "slide1", "Zoom auf den Knopf „Stay calm“",
            "Und mittendrin ein Mensch, die Hand auf dem Knopf „Stay calm“. In Prag hat sich fast jeder KI-Talk um genau diese Frage gedreht: Wie behalten wir die Kontrolle, wenn KI schneller produziert, als wir lesen können?", 3),
        new("s1.question", "slide1", "Untertitel: Wo der Mensch in der KI-getriebenen Entwicklung hingehört",
            "Die Frage ist nicht, ob wir Agents nutzen. Die Frage ist, wo der Mensch die Hand auf dem Knopf hat.", 4),

        // ---- Folie 2 · Das Chaos in Zahlen ----
        new("s2.commits", "slide2", "60× zählt hoch: von 20 Mio. auf 1,2 Mrd. Commits pro Woche",
            "Wie groß das Chaos ist, hat Simona Toader in Prag mit einer Zahl gezeigt: Die Commits pro Woche auf GitHub sind von 20 Millionen auf 1,2 Milliarden gestiegen. Sechzigmal so viel – und niemand von uns liest sechzigmal so schnell.", 1),
        new("s2.jevons", "slide2", "Jevons-Paradoxon",
            "David Golverdingen hat dazu ein altes Prinzip mitgebracht, das Jevons-Paradoxon: Wird etwas effizienter, verbrauchen wir mehr davon, nicht weniger. Als Dampfmaschinen sparsamer wurden, stieg der Kohleverbrauch.", 2),
        new("s2.output", "slide2", "KI spart uns keine Arbeit: mehr Output, den jemand beurteilen muss",
            "Bei KI ist es genauso: Sie spart uns keine Arbeit, sie erzeugt mehr Output – und jemand muss den beurteilen.", 3),
        new("s2.bottleneck", "slide2", "Der Engpass ist nicht mehr das Schreiben. Sondern das Entscheiden.",
            "Der Engpass ist nicht mehr das Schreiben. Sondern das Entscheiden.", 4),

        // ---- Folie 3 · Die Treppe ----
        new("s3.intro", "slide3", "Leere Treppe: von weich nach hart",
            "Was tut die Branche dagegen? Ich habe aus den Talks sechs Ansätze mitgenommen und sie als Treppe sortiert, von weich nach hart.", 1),
        new("s3.skills", "slide3", "Stufe 1: Anweisungen & Skills (Toader)",
            "Erste Stufe: Anweisungen und Skills, also Regeln, die der Agent lesen soll.", 2),
        new("s3.specs", "slide3", "Stufe 2: Specs vor Code (Toader)",
            "Zweite Stufe: Specs vor dem Code, zum Beispiel mit GitHubs Spec Kit. Erst aufschreiben, was gebaut wird, dann darf der Agent loslegen.", 3),
        new("s3.governance", "slide3", "Stufe 3: Governance (Golverdingen)",
            "Dritte Stufe: Governance. Golverdingens Regel: Wird ein KI-Tool von mehr als zwei Leuten genutzt, muss es gemeldet werden.", 4),
        new("s3.soft", "slide3", "Klammer: weich – Absprachen",
            "Das ist alles wichtig. Aber es sind Absprachen – und ein Modell kann eine Anweisung ignorieren.", 5),
        new("s3.tests", "slide3", "Stufe 4: Tests zuerst (Toader)",
            "Ab hier wird es hart. Tests zuerst: Der Agent muss erst einen roten Test sehen, bevor Code entsteht.", 6),
        new("s3.limits", "slide3", "Stufe 5: Fähigkeiten begrenzen (Duszyński)",
            "Fähigkeiten begrenzen. Kajetan Duszyński hat es so gesagt: “The server sets the limits, not the model.”", 7),
        new("s3.observe", "slide3", "Stufe 6: Beobachtbarkeit (Nasarre)",
            "Und Beobachtbarkeit: Christophe Nasarre hat gezeigt, wie man mit Hooks jeden Schritt eines Agents mitschreibt.", 8),
        new("s3.punch", "slide3", "Klammer: hart – im System verankert. Prompts sind Bitten. Architektur ist Durchsetzung.",
            "Prompts sind Bitten. Architektur ist Durchsetzung. Man braucht beides, in Schichten.", 9),

        // ---- Folie 4 · Vier Talks, eine App ----
        new("s4.intro", "slide4", "Vier Talks, eine App: Mini-Reports",
            "Ich wollte wissen, ob das in der Praxis trägt. Also habe ich die Ideen aus vier Talks in eine kleine App gebaut: Mini-Reports. Eine KI darf dort Berichte entwerfen, aber nur ein Mensch darf sie veröffentlichen.", 1),
        new("s4.gate1", "slide4", "Tor 1: Spec + Review – Mensch schreibt „approved“",
            "Erstes Tor: die Spec und ihr Review. Geplant wird erst, wenn ein Mensch „approved“ schreibt.", 2),
        new("s4.gate2", "slide4", "Tor 2: Agent-Loop, test-first – rot → grün",
            "Zweites Tor: der Agent-Loop, test-first. Erst rot, dann grün, und ein Mensch prüft die Commits.", 3),
        new("s4.gate3", "slide4", "Tor 3 (live): KI-Entwurf per MCP – kein Tool zum Veröffentlichen",
            "Drittes Tor, live: Die KI legt per MCP einen Entwurf an. Ein Werkzeug zum Veröffentlichen hat sie nicht.", 4),
        new("s4.gate4", "slide4", "Tor 4 (live): Mensch veröffentlicht – “AI drafts, humans publish.”",
            "Viertes Tor, auch live: Ein Mensch klickt auf „Veröffentlichen“. Duszyński: “AI drafts, humans publish.”", 5),
        new("s4.recorder", "slide4", "Band: Flight Recorder – jeder Tool-Aufruf wird mitgeschrieben",
            "Und darunter läuft die ganze Zeit ein Flight Recorder mit: Jeder Tool-Aufruf wird per Hook mitgeschrieben. Ich zeige es euch.", 6),

        // ---- Demo 1 · Spec ----
        new("spec.intro", "spec", "Eine schwache Spec: vier Sätze, kein einziges Akzeptanzkriterium.",
            "So fangen viele Features an: ein paar Sätze im Ticket. Das hier ist unsere Spec für einen Berichtsvergleich – vier Sätze, sonst nichts."),
        new("spec.differences", "spec", "„see the differences“ – welche Unterschiede genau?",
            "„See the differences“ – welche denn? Die Definitionen der Berichte oder ihre Zahlen?"),
        new("spec.nice", "spec", "„look nice“ – wer entscheidet das?",
            "„Look nice“ – das kann niemand testen. Weder ein Mensch noch eine KI."),
        new("spec.easy", "spec", "„easy to use“ – woran messen wir das?",
            "„Easy to use“ ist auch kein Kriterium, sondern ein Wunsch."),
        new("spec.ai", "spec", "„the AI could help“ – was genau darf die KI?",
            "Und dann: die KI könnte auch helfen. Das ist die gefährlichste Zeile – darf sie lesen, schreiben, veröffentlichen?"),
        new("spec.outro", "spec", "„Sieht gut aus“ kann niemand testen. Also: erst ein Review.",
            "Wenn eine KI mit so einer Spec loslegt, rät sie. Deshalb kommt bei uns vor jedem Code ein Review."),

        // ---- Demo 2 · Review ----
        new("review.intro", "review", "Ein Skill prüft die Spec gegen eine feste Checkliste.",
            "Das Review macht ein Skill mit einer festen Checkliste aus neun Punkten. Ergebnis: drei Blocker, vier Major, zwei Minor."),
        new("review.blocker1", "review", "Blocker {0} von {1}: {2}",
            "Erster Blocker: Was wird überhaupt verglichen – die Definitionen oder die Ergebnisse? Ohne Antwort kann das niemand bauen."),
        new("review.blocker2", "review", "Blocker {0} von {1}: {2}",
            "Zweiter Blocker: Wird ein Vergleich gespeichert? Davon hängt ab, ob wir eine neue Tabelle brauchen."),
        new("review.blocker3", "review", "Blocker {0} von {1}: {2}",
            "Dritter Blocker: Was darf die KI hier? Jedes neue MCP-Tool muss bei uns rein lesend bleiben."),
        new("review.gate", "review", "⛔ Die KI plant erst, wenn ein Mensch „approved“ schreibt.",
            "Und jetzt das Wichtigste: Die KI plant erst, wenn ich wörtlich „approved“ schreibe. „Sieht gut aus“ oder „passt“ zählt nicht.", Kind: "cta"),

        // ---- Demo 3 · Agent Loop ----
        new("loop.intro", "loop", "Ein aufgezeichneter Lauf: Hooks protokollieren jeden Tool-Aufruf.",
            "Nach dem Approve hat der Agent gebaut. Hooks haben jeden Schritt mitgeschrieben: 33 Tool-Aufrufe in knapp zehn Minuten."),
        new("loop.redgreen", "loop", "Rot → Grün: erst der fehlschlagende Test, dann der Code.",
            "Dreimal Rot nach Grün: Der Agent schreibt zuerst einen Test, sieht ihn scheitern, und erst dann den Code."),
        new("loop.timeline", "loop", "Die Zeitachse zeigt Test-first schwarz auf weiß.",
            "In der Zeitachse sieht man das Schritt für Schritt. Wir gehen die Testläufe von alt nach neu durch."),
        new("loop.red", "loop", "❌ Tests rot – jetzt erst der Code",
            "Rot: Der neue Test schlägt fehl. So soll es sein."),
        new("loop.green", "loop", "✅ Tests grün",
            "Grün: Jetzt ist der Code da."),
        new("loop.outro", "loop", "Vertrauen durch Beobachtbarkeit, nicht durch Hoffnung.",
            "Ich muss dem Agenten nicht blind vertrauen. Ich kann nachsehen, was er getan hat.", Kind: "cta"),

        // ---- Demo 4 · KI-Entwurf ----
        new("draft.list", "draft", "Die Berichte-Liste. Sie aktualisiert sich alle 2 Sekunden.",
            "Jetzt die eigentliche App: Berichte. Drei sind veröffentlicht, einer ist ein Entwurf – alle von Menschen."),
        new("draft.prompt", "draft", "Der Autopilot spielt Claude: echter MCP-Server, echter Tool-Aufruf.",
            "Rechts spielt der Autopilot den Chat mit Claude. Der Prompt ist ganz normal: „Erstelle einen Bericht: Umsatz Q3 nach Region“."),
        new("draft.tool", "draft", "Tool-Aufruf create_report_draft: Q3, abgeschlossene Bestellungen, nach Region.",
            "Daraus wird ein Tool-Aufruf mit klaren Argumenten: Juli bis September, nur abgeschlossene Bestellungen, nach Region. Die KI hat genau vier Tools – drei lesen, eins legt Entwürfe an."),
        new("draft.result", "draft", "✓ Entwurf angelegt – Status Draft, erstellt von ai.",
            "Der MCP-Server antwortet: Entwurf angelegt, Status Draft, erstellt von ai."),
        new("draft.created", "draft", "🤖 KI-Entwurf – erscheint ohne Neuladen. Veröffentlichen kann die KI nicht.",
            "Da ist er, markiert als KI-Entwurf. Veröffentlichen kann die KI nicht – dafür gibt es kein Tool."),

        // ---- Demo 5 · Mensch entscheidet ----
        new("human.filters", "human", "Ein Mensch prüft die Zahlen: Filter …",
            "Jetzt bin ich dran. Erst die Filter: Stimmt der Zeitraum, stimmt der Status?"),
        new("human.chart", "human", "… Verteilung …",
            "Dann die Verteilung: Sieht das plausibel aus?"),
        new("human.totals", "human", "… und Summen.",
            "Und die Summen. Erst wenn das passt, veröffentliche ich."),
        new("human.click", "human", "Jetzt entscheidet ein Mensch: Klick auf „Ja, veröffentlichen“.",
            "Bis hierhin lief alles automatisch. Diesen Klick kann die KI nicht machen – also mache ich ihn. Jetzt auf „Ja, veröffentlichen“ klicken.", Kind: "cta"),
        new("human.published", "human", "Veröffentlicht – von einem Menschen. Die KI hat nur entworfen.",
            "Veröffentlicht – und in der Liste steht: von einem Menschen.", Kind: "cta"),
        new("human.cancelled", "human", "Nicht veröffentlicht – auch das ist eine Entscheidung.",
            "Nicht veröffentlicht – auch das ist eine Entscheidung, und sie bleibt beim Menschen.", Optional: true),
        new("human.tools", "human", "Die echte Werkzeugliste des MCP-Servers: kein Werkzeug zum Veröffentlichen.",
            "Und wenn ich Claude bitte, selbst zu veröffentlichen? Hier ist die echte Werkzeugliste des Servers: vier Werkzeuge, keins zum Veröffentlichen. Die KI hat 90 Prozent der Arbeit gemacht – die 10 Prozent mit Verantwortung bleiben beim Menschen."),

        // ---- Folie 5 · Wo sitzt der Mensch? ----
        new("s5.intro", "slide5", "Drei Positionen auf einer Linie, noch grau",
            "Die Demo zeigt eine Haltung. Man kann den Menschen an drei Stellen hinsetzen.", 1),
        new("s5.everywhere", "slide5", "Links: Überall – jeden Schritt freigeben",
            "Links: überall. Der Mensch gibt jeden einzelnen Schritt frei. Klingt sicher, skaliert aber nicht – nach dem zwanzigsten Dialog klickt man nur noch auf „Ja“.", 2),
        new("s5.nowhere", "slide5", "Rechts: Nirgends – „Hands-off“",
            "Rechts: nirgends. Komplett hands-off – Agents planen, bauen und mergen allein. Das ist schnell. Aber wenn etwas schiefgeht, weiß niemand, was passiert ist.", 3),
        new("s5.gates", "slide5", "Mitte: An den Toren – Absicht · Merge · Veröffentlichen",
            "In Prag habe ich vor allem die Mitte gesehen. Bei David Golverdingen werden Pläne von Menschen reviewt, und Kajetan Duszyński hat es in vier Wörtern gesagt: “AI drafts, humans publish.”", 4),
        new("s5.punch", "slide5", "Nicht überall. Nicht nirgends. An den Toren.",
            "Nicht überall, nicht nirgends: an den Toren. Bei der Absicht, beim Merge und beim Veröffentlichen – dort, wo Verantwortung entsteht.", 5),

        // ---- Folie 6 · Was KI mit unserem Kopf macht ----
        new("s6.intro", "slide6", "Zwei Spalten: Die Falle · Was hilft",
            "Bleibt die Frage, was das mit uns selbst macht. Drei Fallen, die ich bei mir selbst merke.", 1),
        new("s6.trap1", "slide6", "Falle 1: Kontextwechsel (Susanne B. L. Hou)",
            "Erstens: Kontextwechsel. Susanne Hou hatte in Prag einen ganzen Talk über Fokus. Mit Agents wird das extremer: Drei laufen parallel, und jede Rückfrage reißt mich aus dem Gedanken.", 2),
        new("s6.help1", "slide6", "Hilft: Fokus-Inseln",
            "Was hilft, sind Fokus-Inseln: Zeit zum Denken und Zeit zum Prüfen trennen, Rückfragen gesammelt abarbeiten.", 3),
        new("s6.trap2", "slide6", "Falle 2: Abnick-Müdigkeit",
            "Zweitens: Abnick-Müdigkeit. Nach dem zwanzigsten guten Ergebnis liest man nicht mehr richtig hin.", 4),
        new("s6.help2", "slide6", "Hilft: kleine Diffs, zuerst die Tests lesen",
            "Dagegen helfen kleine Diffs, zuerst die Tests lesen, und vorher festlegen, was ich prüfe.", 5),
        new("s6.trap3", "slide6", "Falle 3: Vom Autor zum Lektor",
            "Drittens: Wir werden vom Autor zum Lektor. Weniger selbst schreiben, mehr beurteilen – das fühlt sich erst wie Kontrollverlust an.", 6),
        new("s6.help3", "slide6", "Hilft: Urteilen ist die Arbeit",
            "Aber Urteilen ist die Arbeit. Und einen Entwurf wegzuwerfen ist kein Scheitern.", 7),
        new("s6.punch", "slide6", "Kontrolle heißt auch, die eigene Aufmerksamkeit zu steuern.",
            "Kontrolle heißt auch, die eigene Aufmerksamkeit zu steuern.", 8),

        // ---- Folie 7 · Abschluss ----
        new("s7.ask", "slide7", "Roboter fragt: „Darf ich jetzt veröffentlichen?“",
            "Wenn ihr drei Dinge mitnehmt: Erst spezifizieren, dann generieren. Tore sichtbar machen – ein Wort, ein Button, ein roter Test. Und Grenzen mit Architektur durchsetzen, nicht mit Prompts.", 1),
        new("s7.answer", "slide7", "Mensch antwortet: „Nein. Aber danke für den Entwurf.“",
            "Und so sieht das im besten Fall aus: Der Agent fragt „Darf ich jetzt veröffentlichen?“ – und der Mensch sagt: „Nein. Aber danke für den Entwurf.“", 2),
        new("s7.quote", "slide7", "Zitat: Wir beherrschen KI nicht, indem wir sie bremsen …",
            "Wir beherrschen KI nicht, indem wir sie bremsen. Sondern indem wir entscheiden, wo sie aufhört und der Mensch beginnt.", 3),
        new("s7.thanks", "slide7", "Danke! Fragen?",
            "Danke! Habt ihr Fragen? (Diese Folie bleibt stehen; Esc beendet den Autopiloten.)", 4),
    ];

    public static Beat Get(string id) =>
        All.FirstOrDefault(b => b.Id == id) ?? throw new KeyNotFoundException($"No beat '{id}' in the script.");

    /// <summary>The beat that normally follows (for the teleprompter preview); optional beats are skipped.</summary>
    public static Beat? Next(Beat beat) =>
        All.SkipWhile(b => b != beat).Skip(1).FirstOrDefault(b => !b.Optional);

    public static bool IsLastOfPart(Beat beat) => Next(beat) is not { } next || next.Part != beat.Part;

    public static IReadOnlyList<Beat> OfPart(string part) => All.Where(b => b.Part == part).ToList();
}
