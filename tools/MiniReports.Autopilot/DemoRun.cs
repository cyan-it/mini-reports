using System.Text.Json;
using Microsoft.Playwright;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace MiniReports.Autopilot;

/// <summary>The five scenes of spec 004 and the end screen. Each scene only drives the browser or the real MCP server.</summary>
public sealed class DemoRun(Director d, Task<McpClient> mcp)
{
    private static readonly JsonSerializerOptions IndentedJson = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private IPage Page => d.Page;
    private int? _draftId;

    public async Task PlayAsync()
    {
        await d.PlayAsync(Scenes.All[0], SpecAsync);
        await d.PlayAsync(Scenes.All[1], ReviewAsync);
        await d.PlayAsync(Scenes.All[2], AgentLoopAsync);
        await d.PlayAsync(Scenes.All[3], AiDraftAsync);
        await d.PlayAsync(Scenes.All[4], HumanDecidesAsync, pad: false);
        await d.Js("ap.endScreen('AI drafts, humans decide.', 'Die KI entwirft. Der Mensch entscheidet.')");
    }

    // ---- Scene 1 · Spec ----
    private async Task SpecAsync()
    {
        await d.GoToAsync("talk?tab=1");
        await d.TitleCardAsync(Scenes.All[0], "So fangen viele Features an");
        await d.CaptionAsync("Eine schwache Spec: vier Sätze, kein einziges Akzeptanzkriterium.");
        await d.WaitAsync(4);

        var spec = Page.Locator("article.markdown");
        foreach (var phrase in (string[])["see the differences", "look nice", "easy to use", "the AI could help with comparisons too"])
        {
            await d.MarkAsync(spec, phrase);
            await d.WaitAsync(2.5);
        }
        await d.CaptionAsync("„Sieht gut aus“ kann niemand testen. Also: erst ein Review.");
        await d.WaitAsync(5);
    }

    // ---- Scene 2 · Review ----
    private async Task ReviewAsync()
    {
        await d.ClickAsync(Page.Locator("[data-talk-tab=\"2\"]"));
        await Page.WaitForSelectorAsync(".review-counts .severity-blocker");
        await d.TitleCardAsync(Scenes.All[1], "Ein Skill prüft die Spec gegen eine feste Checkliste");
        await d.CaptionAsync("Jeder Befund hat einen Schweregrad und eine konkrete Frage an den Menschen.");

        foreach (var severity in (string[])["blocker", "major", "minor"])
        {
            await d.PulseAsync(Page.Locator($".review-counts .severity-{severity}"));
            await d.WaitAsync(1.2);
        }

        var blockers = Page.Locator("li.finding-blocker");
        var count = await blockers.CountAsync();
        for (var i = 0; i < count; i++)
        {
            var title = await blockers.Nth(i).Locator("strong").First.InnerTextAsync();
            await d.SpotlightAsync(blockers.Nth(i));
            await d.CaptionAsync($"Blocker {i + 1} von {count}: {title.TrimEnd(':')}");
            await d.WaitAsync(4.5);
        }
        await d.SpotlightAsync(null);
        await d.Js("window.scrollTo({ top: 0, behavior: 'smooth' })");
        await d.CaptionAsync("⛔ Die KI plant erst, wenn ein Mensch „approved“ schreibt.", "cta");
        await d.WaitAsync(6);
    }

    // ---- Scene 3 · Agent Loop ----
    private async Task AgentLoopAsync()
    {
        await d.ClickAsync(Page.Locator("[data-talk-tab=\"3\"]"));
        await Page.WaitForSelectorAsync(".run-tiles");
        await d.TitleCardAsync(Scenes.All[2], "Der Agent arbeitet – und alles wird aufgezeichnet");
        await d.CaptionAsync("Ein aufgezeichneter Lauf: Hooks protokollieren jeden Tool-Aufruf.");
        await Page.Locator(".run-tile .value").First.EvaluateAsync(
            "(_, els) => ap.countUp(els, 2500)", await Page.Locator(".run-tile .value").ElementHandlesAsync());
        await d.WaitAsync(2);

        await d.SpotlightAsync(Page.Locator(".run-tile.cat-green"));
        await d.CaptionAsync("Rot → Grün: erst der fehlschlagende Test, dann der Code.");
        await d.WaitAsync(5);
        await d.SpotlightAsync(null);

        await d.ClickAsync(Page.Locator("a[href=\"flight-recorder\"]"));
        await Page.WaitForSelectorAsync(".run-timeline");
        await d.CaptionAsync("Die Zeitachse zeigt Test-first schwarz auf weiß.");
        await d.WaitAsync(2);

        // Oldest first, so the story reads red → green → red → green.
        var results = Page.Locator(".timeline-item.cat-fail, .timeline-item.cat-pass");
        var count = await results.CountAsync();
        for (var i = count - 1; i >= 0; i--)
        {
            var item = results.Nth(i);
            var passed = (await item.GetAttributeAsync("class") ?? "").Contains("cat-pass");
            await d.SpotlightAsync(item);
            await d.CaptionAsync(passed ? "✅ Tests grün" : "❌ Tests rot – jetzt erst der Code");
            await d.WaitAsync(2.2);
        }
        await d.SpotlightAsync(null);
        await d.CaptionAsync("Vertrauen durch Beobachtbarkeit, nicht durch Hoffnung.", "cta");
        await d.WaitAsync(4);
    }

    // ---- Scene 4 · KI-Entwurf ----
    private async Task AiDraftAsync()
    {
        await d.GoToAsync("reports");
        await d.TitleCardAsync(Scenes.All[3], "Die KI legt einen Bericht an – über MCP");
        await d.CaptionAsync("Die Berichte-Liste. Sie aktualisiert sich alle 2 Sekunden.");
        await d.WaitAsync(3);

        await d.Js("ap.chat.open()");
        await d.CaptionAsync("Der Autopilot spielt Claude: echter MCP-Server, echter Tool-Aufruf create_report_draft.");
        await d.WaitAsync(1);
        await Page.EvaluateAsync("text => ap.chat.type(text)", DraftRequest.Prompt);
        await d.WaitAsync(1);

        var args = DraftRequest.Arguments(DateOnly.FromDateTime(DateTime.Today));
        await Page.EvaluateAsync("([name, args]) => ap.chat.tool(name, args)",
            new object[] { "create_report_draft", JsonSerializer.Serialize(args, IndentedJson) });
        await d.WaitAsync(2);

        var client = await mcp.WaitAsync(TimeSpan.FromSeconds(30));
        var result = await client.CallToolAsync("create_report_draft", args);
        var text = string.Join(" ", result.Content.OfType<TextContentBlock>().Select(c => c.Text));
        if (result.IsError == true)
            throw new InvalidOperationException($"MCP-Fehler: {text}");
        _draftId = JsonDocument.Parse(text).RootElement.GetProperty("id").GetInt32();
        Console.WriteLine($"KI-Entwurf #{_draftId} über MCP angelegt.");

        await Page.EvaluateAsync("text => ap.chat.result(text)", $"✓ Entwurf #{_draftId} angelegt · Status Draft · erstellt von ai");
        var row = Page.Locator(Selectors.ReportRow(_draftId.Value));
        await row.WaitForAsync();
        await d.WaitAsync(2.5);
        await d.Js("ap.chat.close()");

        await d.SpotlightAsync(row);
        await d.CaptionAsync("🤖 KI-Entwurf – erscheint ohne Neuladen. Veröffentlichen kann die KI nicht.");
        await d.WaitAsync(6);
        await d.SpotlightAsync(null);
    }

    // ---- Scene 5 · Mensch entscheidet ----
    private async Task HumanDecidesAsync()
    {
        if (_draftId is not { } id)
            throw new InvalidOperationException("kein KI-Entwurf aus Szene 4");

        await d.TitleCardAsync(Scenes.All[4], "Die KI entwirft. Ein Mensch prüft und entscheidet.");
        await d.ClickAsync(Page.Locator($"a[href=\"reports/{id}\"]"));
        await Page.WaitForSelectorAsync(".bar-chart");

        await d.CaptionAsync("Ein Mensch prüft die Zahlen: Filter …");
        await d.SpotlightAsync(Page.Locator("dl"));
        await d.WaitAsync(4);
        await d.CaptionAsync("… Verteilung …");
        await d.SpotlightAsync(Page.Locator(".bar-chart"));
        await d.WaitAsync(4);
        await d.CaptionAsync("… und Summen.");
        await d.SpotlightAsync(Page.Locator("table").First);
        await d.WaitAsync(4);
        await d.SpotlightAsync(null);

        await d.ClickAsync(Page.GetByText("← Alle Berichte"));
        var row = Page.Locator(Selectors.ReportRow(id));
        await row.WaitForAsync();
        await d.WaitAsync(1.5);
        await d.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = "Veröffentlichen", Exact = true }));

        var confirm = row.GetByRole(AriaRole.Button, new() { Name = "Ja, veröffentlichen", Exact = true });
        await confirm.WaitForAsync();
        await d.PointAtAsync(confirm);
        await confirm.EvaluateAsync("el => ap.attention(el)");
        await d.SpotlightAsync(row);
        await d.CaptionAsync("Jetzt entscheidet ein Mensch: Klick auf „Ja, veröffentlichen“.", "cta");
        Console.WriteLine("Warte auf deinen Klick auf „Ja, veröffentlichen“ (oder „Abbrechen“) …");

        var published = await WaitForHumanAsync(row);

        await d.Js("ap.attention(null)");
        await d.Js("ap.cursorTo(innerWidth / 2, innerHeight * 1.2)");
        if (published)
        {
            await d.SpotlightAsync(row);
            await d.Js("ap.confetti()");
            await d.CaptionAsync("Veröffentlicht – von einem Menschen. Die KI hat nur entworfen.", "cta");
            await d.WaitAsync(6);
        }
        else
        {
            await d.CaptionAsync("Nicht veröffentlicht – auch das ist eine Entscheidung.");
            await d.WaitAsync(5);
        }
        await d.SpotlightAsync(null);
    }

    /// <summary>
    /// No timeout: the autopilot never publishes. True when the row shows "veröffentlicht von: Mensch";
    /// false when the confirmation has been gone for 1.5 s without publishing (Abbrechen).
    /// </summary>
    private async Task<bool> WaitForHumanAsync(ILocator row)
    {
        var confirmGoneSince = (DateTime?)null;
        while (true)
        {
            await d.PollAsync();
            if (await row.GetByText("veröffentlicht von: Mensch").CountAsync() > 0)
                return true;
            if (await row.GetByRole(AriaRole.Button, new() { Name = "Ja, veröffentlichen", Exact = true }).CountAsync() > 0)
                confirmGoneSince = null;
            else if ((confirmGoneSince ??= DateTime.UtcNow) < DateTime.UtcNow.AddSeconds(-1.5))
                return false;
        }
    }
}
