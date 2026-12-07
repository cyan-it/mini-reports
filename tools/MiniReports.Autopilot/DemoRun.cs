using System.Text.Json;
using Microsoft.Playwright;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace MiniReports.Autopilot;

/// <summary>
/// The five scenes of spec 004 between a start screen and the end screen. Each scene only drives the browser or the
/// real MCP server; captions and speaker texts come from <see cref="Script"/>. After every scene the presenter decides
/// when to go on.
/// </summary>
public sealed class DemoRun(Director d, Task<McpClient> mcp)
{
    private static readonly JsonSerializerOptions IndentedJson = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private IPage Page => d.Page;
    private int? _draftId;

    public async Task PlayAsync()
    {
        await d.GoToAsync("talk?tab=1");
        await d.Js("ap.startScreen('Mini-Reports', 'Live-Demo · KI-Entwürfe, menschliche Entscheidungen')");
        d.Teleprompter.Show(Script.Get("start"), Script.Get("start").Caption);
        await d.ScreenshotLaterAsync("start");
        await d.StopAsync($"Szene 1 · {Scenes.All[0].Title}");
        await d.Js("ap.startScreen(null)");

        Func<Task>[] bodies = [SpecAsync, ReviewAsync, AgentLoopAsync, AiDraftAsync, HumanDecidesAsync];
        for (var i = 0; i < Scenes.All.Count; i++)
        {
            await d.PlayAsync(Scenes.All[i], bodies[i]);
            await d.StopAsync(i + 1 < Scenes.All.Count ? $"Szene {i + 2} · {Scenes.All[i + 1].Title}" : "Abschluss");
        }

        var end = Script.Get("end");
        d.Teleprompter.Show(end, end.Caption);
        await d.Js("ap.endScreen('AI drafts, humans decide.', 'Die KI entwirft. Der Mensch entscheidet.')");
    }

    // ---- Scene 1 · Spec ----
    private async Task SpecAsync()
    {
        await d.TitleCardAsync(Scenes.All[0], "So fangen viele Features an");
        await d.BeatAsync("spec.intro");

        var spec = Page.Locator("article.markdown");
        foreach (var (phrase, beat) in ((string, string)[])[
            ("see the differences", "spec.differences"), ("look nice", "spec.nice"),
            ("easy to use", "spec.easy"), ("the AI could help with comparisons too", "spec.ai")])
        {
            await d.MarkAsync(spec, phrase);
            await d.BeatAsync(beat);
        }
        await d.BeatAsync("spec.outro");
    }

    // ---- Scene 2 · Review ----
    private async Task ReviewAsync()
    {
        await d.ClickAsync(Page.Locator("[data-talk-tab=\"2\"]"));
        await Page.WaitForSelectorAsync(".review-counts .severity-blocker");
        await d.TitleCardAsync(Scenes.All[1], "Ein Skill prüft die Spec gegen eine feste Checkliste");
        await d.SayAsync("review.intro");
        foreach (var severity in (string[])["blocker", "major", "minor"])
        {
            await d.PulseAsync(Page.Locator($".review-counts .severity-{severity}"));
            await d.WaitAsync(1.5);
        }
        await d.WaitAsync(Script.Get("review.intro").Seconds);

        var blockers = Page.Locator("li.finding-blocker");
        var count = await blockers.CountAsync();
        for (var i = 0; i < count; i++)
        {
            var title = (await blockers.Nth(i).Locator("strong").First.InnerTextAsync()).TrimEnd(':');
            await d.SpotlightAsync(blockers.Nth(i));
            await d.BeatAsync($"review.blocker{Math.Min(i + 1, 3)}", i + 1, count, title);
        }
        await d.SpotlightAsync(null);
        await d.Js("window.scrollTo({ top: 0, behavior: 'smooth' })");
        await d.BeatAsync("review.gate");
    }

    // ---- Scene 3 · Agent Loop ----
    private async Task AgentLoopAsync()
    {
        await d.ClickAsync(Page.Locator("[data-talk-tab=\"3\"]"));
        await Page.WaitForSelectorAsync(".run-tiles");
        await d.TitleCardAsync(Scenes.All[2], "Der Agent arbeitet – und alles wird aufgezeichnet");
        await d.SayAsync("loop.intro");
        await Page.Locator(".run-tile .value").First.EvaluateAsync(
            "(_, els) => ap.countUp(els, 2500)", await Page.Locator(".run-tile .value").ElementHandlesAsync());
        await d.WaitAsync(Script.Get("loop.intro").Seconds - 2.5);

        await d.SpotlightAsync(Page.Locator(".run-tile.cat-green"));
        await d.BeatAsync("loop.redgreen");
        await d.SpotlightAsync(null);

        await d.ClickAsync(Page.Locator("a[href=\"flight-recorder\"]"));
        await Page.WaitForSelectorAsync(".run-timeline");
        await d.BeatAsync("loop.timeline");

        // Oldest first, so the story reads red → green → red → green.
        var results = Page.Locator(".timeline-item.cat-fail, .timeline-item.cat-pass");
        for (var i = await results.CountAsync() - 1; i >= 0; i--)
        {
            var item = results.Nth(i);
            var passed = (await item.GetAttributeAsync("class") ?? "").Contains("cat-pass");
            await d.SpotlightAsync(item);
            await d.BeatAsync(passed ? "loop.green" : "loop.red");
        }
        await d.SpotlightAsync(null);
        await d.BeatAsync("loop.outro");
    }

    // ---- Scene 4 · KI-Entwurf ----
    private async Task AiDraftAsync()
    {
        await d.GoToAsync("reports");
        await d.TitleCardAsync(Scenes.All[3], "Die KI legt einen Bericht an – über MCP");
        await d.BeatAsync("draft.list");

        await d.Js("ap.chat.open()");
        await d.SayAsync("draft.prompt");
        await d.WaitAsync(1);
        await Page.EvaluateAsync("text => ap.chat.type(text)", DraftRequest.Prompt);
        await d.WaitAsync(Script.Get("draft.prompt").Seconds);

        var args = DraftRequest.Arguments(DateOnly.FromDateTime(DateTime.Today));
        await Page.EvaluateAsync("([name, args]) => ap.chat.tool(name, args)",
            new object[] { "create_report_draft", JsonSerializer.Serialize(args, IndentedJson) });
        await d.SayAsync("draft.tool");
        await d.StopAsync("Tool-Aufruf senden");

        var client = await mcp.WaitAsync(TimeSpan.FromSeconds(30));
        var result = await client.CallToolAsync("create_report_draft", args);
        var text = string.Join(" ", result.Content.OfType<TextContentBlock>().Select(c => c.Text));
        if (result.IsError == true)
            throw new InvalidOperationException($"MCP-Fehler: {text}");
        _draftId = JsonDocument.Parse(text).RootElement.GetProperty("id").GetInt32();
        d.Teleprompter.Status($"KI-Entwurf #{_draftId} über MCP angelegt.");

        await Page.EvaluateAsync("text => ap.chat.result(text)", $"✓ Entwurf #{_draftId} angelegt · Status Draft · erstellt von ai");
        await d.SayAsync("draft.result");
        var row = Page.Locator(Selectors.ReportRow(_draftId.Value));
        await row.WaitForAsync();
        await d.WaitAsync(Script.Get("draft.result").Seconds);
        await d.Js("ap.chat.close()");

        await d.SpotlightAsync(row);
        await d.BeatAsync("draft.created");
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

        await d.SpotlightAsync(Page.Locator("dl"));
        await d.BeatAsync("human.filters");
        await d.SpotlightAsync(Page.Locator(".bar-chart"));
        await d.BeatAsync("human.chart");
        await d.SpotlightAsync(Page.Locator("table").First);
        await d.BeatAsync("human.totals");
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
        await d.SayAsync("human.click");
        d.Teleprompter.Status("Warte auf deinen Klick auf „Ja, veröffentlichen“ (oder „Abbrechen“) …");

        var published = await WaitForHumanAsync(row);

        await d.Js("ap.attention(null)");
        await d.Js("ap.cursorTo(innerWidth / 2, innerHeight * 1.2)");
        if (published)
        {
            await d.SpotlightAsync(row);
            await d.Js("ap.confetti()");
            await d.BeatAsync("human.published");
        }
        else
        {
            await d.BeatAsync("human.cancelled");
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
