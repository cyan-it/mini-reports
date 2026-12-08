using System.Text.Json;
using Microsoft.Playwright;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace MiniReports.Autopilot;

/// <summary>
/// The talk "Controlling the (AI) Chaos" as one run (spec 004, US 6 and US 9): the comic title, slides 2–4, the five
/// demo parts, slides 5–7. Captions and speaker texts come from <see cref="Script"/> in the talk language; every beat
/// ends at the presenter's click. The demo only drives the browser or the real MCP server.
/// </summary>
public sealed class DemoRun(Director d, Task<McpClient> mcp)
{
    private static readonly JsonSerializerOptions IndentedJson = new(JsonSerializerDefaults.Web) { WriteIndented = true };

    private IPage Page => d.Page;
    private string Lang => d.Language;
    private int? _draftId;

    public async Task PlayAsync()
    {
        // The app sits behind the slides, so the demo starts without a visible page load.
        await d.GoToAsync("talk?tab=1");
        d.StartTalkClock();

        await SlidesAsync(["slide1", "slide2", "slide3", "slide4"], final: false);
        await d.Js("apSlides.hide()");

        await d.PlayAsync(Parts.Get("spec"), SpecAsync);
        await d.PlayAsync(Parts.Get("review"), ReviewAsync);
        await d.PlayAsync(Parts.Get("loop"), AgentLoopAsync);
        await d.PlayAsync(Parts.Get("draft"), AiDraftAsync);
        await d.PlayAsync(Parts.Get("human"), HumanDecidesAsync);

        await SlidesAsync(["slide5", "slide6", "slide7"], final: true);
    }

    /// <summary>
    /// A block of slides, one beat per step. ← goes back one step (also to the previous slide of the block).
    /// The last slide of the talk stays for questions until Esc.
    /// </summary>
    private async Task SlidesAsync(string[] parts, bool final)
    {
        await d.Js("ap.progress(null)");
        var beats = parts.SelectMany(Script.OfPart).ToList();
        var i = 0;
        var forward = true;
        while (i < beats.Count)
        {
            var beat = beats[i];
            try
            {
                await d.ShowSlideAsync(Parts.Get(beat.Part).Slide!.Value, beat.Step!.Value, forward);
            }
            catch (PlaywrightException e) when (!Page.IsClosed)
            {
                // A broken slide effect must never end the talk: say the text anyway and go on.
                var log = Teleprompter.LogDetails($"{beat.Id}: {e}");
                d.Teleprompter.Status($"Slide not drawn ({beat.Id}), details: {log}");
            }
            await d.SayAsync(beat.Id);

            var last = i == beats.Count - 1;
            if (last && final)
            {
                d.Teleprompter.Status(Material.LinksReminder(Lang) + (Lang == "en"
                    ? " Then answer questions; Esc in the browser window ends the autopilot."
                    : " Dann Fragen beantworten; Esc im Browserfenster beendet den Autopiloten."));
                while (await d.StopAsync(null, canGoBack: true) != PresenterAction.Back)
                {
                    if (d.ExitRequested || Page.IsClosed || d.Headless)
                        return;
                }
                i--;
                forward = false;
                continue;
            }

            var label = Script.IsLastOfPart(beat) ? d.NextPartLabel(Parts.Get(beat.Part)) : null;
            if (await d.StopAsync(label, canGoBack: i > 0) == PresenterAction.Back)
            {
                i--;
                forward = false;
            }
            else
            {
                i++;
                forward = true;
            }
        }
    }

    // ---- Demo 1 · Spec ----
    private async Task SpecAsync()
    {
        await d.TitleCardAsync(Parts.Get("spec"), new("So fangen viele Features an", "This is how many features start"));
        await d.BeatAsync("spec.intro");

        // The spec of feature 002 is English in both runs, so the phrases are too.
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

    // ---- Demo 2 · Review ----
    private async Task ReviewAsync()
    {
        await d.ClickAsync(Page.Locator("[data-talk-tab=\"2\"]"));
        await Page.WaitForSelectorAsync(".review-counts .severity-blocker");
        await d.TitleCardAsync(Parts.Get("review"), new("Ein Skill prüft die Spec gegen eine feste Checkliste", "A skill checks the spec against a fixed checklist"));
        await d.SayAsync("review.intro");
        foreach (var severity in (string[])["blocker", "major", "minor"])
        {
            await d.PulseAsync(Page.Locator($".review-counts .severity-{severity}"));
            await d.WaitAsync(1.2);
        }
        await d.StopAsync(null, canGoBack: false);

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

    // ---- Demo 3 · Agent Loop ----
    private async Task AgentLoopAsync()
    {
        await d.ClickAsync(Page.Locator("[data-talk-tab=\"3\"]"));
        await Page.WaitForSelectorAsync(".run-tiles");
        await d.TitleCardAsync(Parts.Get("loop"), new("Der Agent arbeitet – und alles wird aufgezeichnet", "The agent works – and everything is recorded"));
        await d.SayAsync("loop.intro");
        await Page.Locator(".run-tile .value").First.EvaluateAsync(
            "(_, els) => ap.countUp(els, 2500)", await Page.Locator(".run-tile .value").ElementHandlesAsync());
        await d.StopAsync(null, canGoBack: false);

        await d.SpotlightAsync(Page.Locator(".run-tile.cat-green"));
        await d.BeatAsync("loop.redgreen");
        await d.SpotlightAsync(null);

        await d.ClickAsync(Page.Locator("a[href=\"flight-recorder\"]"));
        await Page.WaitForSelectorAsync(".run-timeline");
        await d.BeatAsync("loop.timeline");

        // Oldest first, so the story reads red → green → red → green; one click per test run.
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

    // ---- Demo 4 · AI draft ----
    private async Task AiDraftAsync()
    {
        await d.GoToAsync("reports");
        await Page.GetByRole(AriaRole.Heading, new() { Name = d.App.ReportsHeading }).WaitForAsync();
        await d.TitleCardAsync(Parts.Get("draft"), new("Die KI legt einen Bericht an – über MCP", "The AI creates a report – via MCP"));
        await d.BeatAsync("draft.list");

        await d.Js("ap.chat.open()");
        await d.SayAsync("draft.prompt");
        await d.WaitAsync(0.8);
        await Page.EvaluateAsync("text => ap.chat.type(text)", DraftRequest.Prompt(Lang));
        await d.StopAsync(null, canGoBack: false);

        var args = DraftRequest.Arguments(DateOnly.FromDateTime(DateTime.Today), Lang);
        await Page.EvaluateAsync("([name, args]) => ap.chat.tool(name, args)",
            new object[] { "create_report_draft", JsonSerializer.Serialize(args, IndentedJson) });
        await d.SayAsync("draft.tool");
        await d.StopAsync(Lang == "en" ? "send the tool call" : "Tool-Aufruf senden", canGoBack: false);

        var client = await mcp.WaitAsync(TimeSpan.FromSeconds(30));
        var result = await client.CallToolAsync("create_report_draft", args);
        var text = string.Join(" ", result.Content.OfType<TextContentBlock>().Select(c => c.Text));
        if (result.IsError == true)
            throw new InvalidOperationException($"MCP: {text}");
        _draftId = JsonDocument.Parse(text).RootElement.GetProperty("id").GetInt32();
        d.Teleprompter.Status(Lang == "en" ? $"AI draft #{_draftId} created via MCP." : $"KI-Entwurf #{_draftId} über MCP angelegt.");

        await Page.EvaluateAsync("text => ap.chat.result(text)", Lang == "en"
            ? $"✓ Draft #{_draftId} created · status Draft · created by ai"
            : $"✓ Entwurf #{_draftId} angelegt · Status Draft · erstellt von ai");
        await d.SayAsync("draft.result");
        var row = Page.Locator(Selectors.ReportRow(_draftId.Value));
        await row.WaitForAsync();
        await d.StopAsync(null, canGoBack: false);
        await d.Js("ap.chat.close()");

        await d.SpotlightAsync(row);
        await d.BeatAsync("draft.created");
        await d.SpotlightAsync(null);
    }

    // ---- Demo 5 · A human decides ----
    private async Task HumanDecidesAsync()
    {
        if (_draftId is not { } id)
            throw new InvalidOperationException(Lang == "en" ? "no AI draft from demo 4" : "kein KI-Entwurf aus Demo 4");

        await d.TitleCardAsync(Parts.Get("human"), new("Die KI entwirft. Ein Mensch prüft und entscheidet.", "The AI drafts. A human checks and decides."));
        await d.ClickAsync(Page.Locator($"a[href=\"reports/{id}\"]"));
        await Page.WaitForSelectorAsync(".bar-chart");

        await d.SpotlightAsync(Page.Locator("dl"));
        await d.BeatAsync("human.filters");
        await d.SpotlightAsync(Page.Locator(".bar-chart"));
        await d.BeatAsync("human.chart");
        await d.SpotlightAsync(Page.Locator("table").First);
        await d.BeatAsync("human.totals");
        await d.SpotlightAsync(null);

        await d.ClickAsync(Page.GetByText(d.App.BackToReports));
        var row = Page.Locator(Selectors.ReportRow(id));
        await row.WaitForAsync();
        await d.WaitAsync(1);
        await d.ClickAsync(row.GetByRole(AriaRole.Button, new() { Name = d.App.Publish, Exact = true }));

        var confirm = row.GetByRole(AriaRole.Button, new() { Name = d.App.ConfirmPublish, Exact = true });
        await confirm.WaitForAsync();
        await d.PointAtAsync(confirm);
        await confirm.EvaluateAsync("el => ap.attention(el)");
        await d.SpotlightAsync(row);
        await d.SayAsync("human.click");
        d.Teleprompter.Status(Lang == "en"
            ? "Waiting for your click on “Yes, publish” (or “Cancel”) …"
            : "Warte auf deinen Klick auf „Ja, veröffentlichen“ (oder „Abbrechen“) …");

        var published = await WaitForHumanAsync(row, confirm);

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

        // US 8.3: no faked answer to "publish it yourself" – the server's real tool list instead.
        var client = await mcp.WaitAsync(TimeSpan.FromSeconds(30));
        var tools = await client.ListToolsAsync();
        await d.Js("ap.chat.open()");
        await Page.EvaluateAsync("text => ap.chat.result(text)",
            ToolList.Describe(tools.Select(t => (t.Name, t.ProtocolTool.Annotations?.ReadOnlyHint == true)), Lang));
        await d.BeatAsync("human.tools");
        await d.Js("ap.chat.close()");
    }

    /// <summary>
    /// No timeout: the autopilot never publishes. True when the row shows "published by: human";
    /// false when the confirmation has been gone for 1.5 s without publishing (cancel).
    /// </summary>
    private async Task<bool> WaitForHumanAsync(ILocator row, ILocator confirm)
    {
        var confirmGoneSince = (DateTime?)null;
        while (true)
        {
            await d.PollAsync();
            if (await row.GetByText(d.App.PublishedByHuman).CountAsync() > 0)
                return true;
            if (await confirm.CountAsync() > 0)
                confirmGoneSince = null;
            else if ((confirmGoneSince ??= DateTime.UtcNow) < DateTime.UtcNow.AddSeconds(-1.5))
                return false;
        }
    }
}
