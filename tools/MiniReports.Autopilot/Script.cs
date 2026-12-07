namespace MiniReports.Autopilot;

/// <summary>
/// One step of the demo: the caption the audience sees, what the presenter says (teleprompter and
/// docs/autopilot-guide.md) and how long it stays at speed 1. Captions may contain {0}, {1}, … placeholders.
/// Kind "cta" shows the caption in the accent colour (the punchlines).
/// </summary>
public sealed record Beat(string Id, int Scene, string Caption, string Say, double Seconds, bool Optional = false, string Kind = "info");

/// <summary>The speaker script (spec 004, US 5): the single source for captions and speaker text, in playing order.</summary>
public static class Script
{
    public static readonly IReadOnlyList<Beat> All =
    [
        new("start", 0, "Bereit – Klick oder → zum Start",
            "Ich zeige euch jetzt in fünf Minuten, wie bei uns eine KI mitarbeitet – und wo sie aufhören muss.", 0),

        // Scene 1 · Spec
        new("spec.intro", 1, "Eine schwache Spec: vier Sätze, kein einziges Akzeptanzkriterium.",
            "So fangen viele Features an: ein paar Sätze im Ticket. Das hier ist unsere Spec für einen Berichtsvergleich – vier Sätze, sonst nichts.", 6),
        new("spec.differences", 1, "„see the differences“ – welche Unterschiede genau?",
            "„See the differences“ – welche denn? Die Definitionen der Berichte oder ihre Zahlen?", 5),
        new("spec.nice", 1, "„look nice“ – wer entscheidet das?",
            "„Look nice“ – das kann niemand testen. Weder ein Mensch noch eine KI.", 5),
        new("spec.easy", 1, "„easy to use“ – woran messen wir das?",
            "„Easy to use“ ist auch kein Kriterium, sondern ein Wunsch.", 5),
        new("spec.ai", 1, "„the AI could help“ – was genau darf die KI?",
            "Und dann: die KI könnte auch helfen. Das ist die gefährlichste Zeile – darf sie lesen, schreiben, veröffentlichen?", 6),
        new("spec.outro", 1, "„Sieht gut aus“ kann niemand testen. Also: erst ein Review.",
            "Wenn eine KI mit so einer Spec loslegt, rät sie. Deshalb kommt bei uns vor jedem Code ein Review.", 7),

        // Scene 2 · Review
        new("review.intro", 2, "Ein Skill prüft die Spec gegen eine feste Checkliste.",
            "Das Review macht ein Skill mit einer festen Checkliste aus neun Punkten. Ergebnis: drei Blocker, vier Major, zwei Minor.", 8),
        new("review.blocker1", 2, "Blocker {0} von {1}: {2}",
            "Erster Blocker: Was wird überhaupt verglichen – die Definitionen oder die Ergebnisse? Ohne Antwort kann das niemand bauen.", 7),
        new("review.blocker2", 2, "Blocker {0} von {1}: {2}",
            "Zweiter Blocker: Wird ein Vergleich gespeichert? Davon hängt ab, ob wir eine neue Tabelle brauchen.", 7),
        new("review.blocker3", 2, "Blocker {0} von {1}: {2}",
            "Dritter Blocker: Was darf die KI hier? Jedes neue MCP-Tool muss bei uns rein lesend bleiben.", 7),
        new("review.gate", 2, "⛔ Die KI plant erst, wenn ein Mensch „approved“ schreibt.",
            "Und jetzt das Wichtigste: Die KI plant erst, wenn ich wörtlich „approved“ schreibe. „Sieht gut aus“ oder „passt“ zählt nicht.", 8, Kind: "cta"),

        // Scene 3 · Agent Loop
        new("loop.intro", 3, "Ein aufgezeichneter Lauf: Hooks protokollieren jeden Tool-Aufruf.",
            "Nach dem Approve hat der Agent gebaut. Hooks haben jeden Schritt mitgeschrieben: 33 Tool-Aufrufe in knapp zehn Minuten.", 7),
        new("loop.redgreen", 3, "Rot → Grün: erst der fehlschlagende Test, dann der Code.",
            "Dreimal Rot nach Grün: Der Agent schreibt zuerst einen Test, sieht ihn scheitern, und erst dann den Code.", 7),
        new("loop.timeline", 3, "Die Zeitachse zeigt Test-first schwarz auf weiß.",
            "In der Zeitachse sieht man das Schritt für Schritt. Wir gehen die Testläufe von alt nach neu durch.", 5),
        new("loop.red", 3, "❌ Tests rot – jetzt erst der Code",
            "Rot: Der neue Test schlägt fehl. So soll es sein.", 3.5),
        new("loop.green", 3, "✅ Tests grün",
            "Grün: Jetzt ist der Code da.", 3.5),
        new("loop.outro", 3, "Vertrauen durch Beobachtbarkeit, nicht durch Hoffnung.",
            "Ich muss dem Agenten nicht blind vertrauen. Ich kann nachsehen, was er getan hat.", 7, Kind: "cta"),

        // Scene 4 · KI-Entwurf
        new("draft.list", 4, "Die Berichte-Liste. Sie aktualisiert sich alle 2 Sekunden.",
            "Jetzt die eigentliche App: Berichte. Drei sind veröffentlicht, einer ist ein Entwurf – alle von Menschen.", 6),
        new("draft.prompt", 4, "Der Autopilot spielt Claude: echter MCP-Server, echter Tool-Aufruf.",
            "Rechts spielt der Autopilot den Chat mit Claude. Der Prompt ist ganz normal: „Erstelle einen Bericht: Umsatz Q3 nach Region“.", 2),
        new("draft.tool", 4, "Tool-Aufruf create_report_draft: Q3, abgeschlossene Bestellungen, nach Region.",
            "Daraus wird ein Tool-Aufruf mit klaren Argumenten: Juli bis September, nur abgeschlossene Bestellungen, nach Region. Die KI hat genau vier Tools – drei lesen, eins legt Entwürfe an.", 0),
        new("draft.result", 4, "✓ Entwurf angelegt – Status Draft, erstellt von ai.",
            "Der MCP-Server antwortet: Entwurf angelegt, Status Draft, erstellt von ai.", 4),
        new("draft.created", 4, "🤖 KI-Entwurf – erscheint ohne Neuladen. Veröffentlichen kann die KI nicht.",
            "Da ist er, markiert als KI-Entwurf. Veröffentlichen kann die KI nicht – dafür gibt es kein Tool.", 8),

        // Scene 5 · Mensch entscheidet
        new("human.filters", 5, "Ein Mensch prüft die Zahlen: Filter …",
            "Jetzt bin ich dran. Erst die Filter: Stimmt der Zeitraum, stimmt der Status?", 6),
        new("human.chart", 5, "… Verteilung …",
            "Dann die Verteilung: Sieht das plausibel aus?", 6),
        new("human.totals", 5, "… und Summen.",
            "Und die Summen. Erst wenn das passt, veröffentliche ich.", 6),
        new("human.click", 5, "Jetzt entscheidet ein Mensch: Klick auf „Ja, veröffentlichen“.",
            "Bis hierhin lief alles automatisch. Diesen Klick kann die KI nicht machen – also mache ich ihn. Jetzt auf „Ja, veröffentlichen“ klicken.", 0, Kind: "cta"),
        new("human.published", 5, "Veröffentlicht – von einem Menschen. Die KI hat nur entworfen.",
            "Veröffentlicht – und in der Liste steht: von einem Menschen.", 7, Kind: "cta"),
        new("human.cancelled", 5, "Nicht veröffentlicht – auch das ist eine Entscheidung.",
            "Nicht veröffentlicht – auch das ist eine Entscheidung, und sie bleibt beim Menschen.", 5, Optional: true),
        new("end", 6, "AI drafts, humans decide.",
            "AI drafts, humans decide: Die KI entwirft, der Mensch entscheidet. Danke!", 0),
    ];

    public static Beat Get(string id) =>
        All.FirstOrDefault(b => b.Id == id) ?? throw new KeyNotFoundException($"No beat '{id}' in the script.");

    /// <summary>The beat that normally follows (for the teleprompter preview); optional beats are skipped.</summary>
    public static Beat? Next(Beat beat) =>
        All.SkipWhile(b => b != beat).Skip(1).FirstOrDefault(b => !b.Optional);
}
