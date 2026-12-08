using System.Text.RegularExpressions;
using MiniReports.Autopilot;
using MiniReports.Core.Data;
using MiniReports.Web;

namespace MiniReports.Tests;

/// <summary>
/// The talk as one run (spec 004, Amendments 1–3): parts, the bilingual speaker script, the presenter's control,
/// the talk clock, the honest tool list and the app words the autopilot relies on.
/// </summary>
public sealed class AutopilotScriptTests
{
    private static readonly string Repo = RepoPaths.FindRoot(AppContext.BaseDirectory);

    // ---- Parts ----

    [Fact]
    public void The_talk_opens_with_the_comic_then_slides_then_the_demo_then_slides()
    {
        Assert.Equal(
            ["slide1", "slide2", "slide3", "slide4", "spec", "review", "loop", "draft", "human", "slide5", "slide6", "slide7"],
            Parts.All.Select(p => p.Id));
        Assert.Equal([1, 2, 3, 4, 5, 6, 7], Parts.All.Where(p => p.Kind == PartKind.Slide).Select(p => p.Slide!.Value));
        Assert.Equal(5, Parts.All.Count(p => p.Kind == PartKind.Demo));
    }

    [Fact]
    public void The_comic_title_is_one_step_without_zooms()
    {
        Assert.Single(Script.OfPart("slide1"));
        Assert.Equal("slide1", Script.All[0].Part);
    }

    [Fact]
    public void The_talk_ends_on_the_quote_with_a_spoken_thank_you()
    {
        var last = Script.All[^1];

        Assert.Equal(3, Script.OfPart("slide7").Count);
        Assert.Equal("s7.quote", last.Id);
        Assert.EndsWith("Danke!", last.Say.De);
        Assert.EndsWith("Thank you!", last.Say.En);
        Assert.DoesNotContain(Script.All, b => b.Id == "s7.thanks");
    }

    // ---- Where to find the material (US 13) ----

    [Fact]
    public void Repo_address_matches_the_links_for_the_chat()
    {
        var links = File.ReadAllText(Path.Combine(Repo, "docs", "talk", "links.md"));

        Assert.Equal("github.com/cyan-it/mini-reports", Material.Repo);
        Assert.Contains($"https://{Material.Repo}", links);
    }

    [Fact]
    public void Slides_take_the_repo_address_from_the_autopilot_not_from_a_copy()
    {
        var js = File.ReadAllText(Path.Combine(Repo, "tools", "MiniReports.Autopilot", "slides.js"));

        Assert.Contains("window.__apRepo", js);
        Assert.DoesNotContain("cyan-it", js);
    }

    [Fact]
    public void Teleprompter_reminds_the_presenter_to_post_the_links()
    {
        Assert.Equal("Jetzt die Links aus docs/talk/links.md in den Chat kopieren.", Material.LinksReminder("de"));
        Assert.Equal("Now paste the links from docs/talk/links.md into the chat.", Material.LinksReminder("en"));
    }

    // ---- The constitution in the talk (US 14) ----

    [Fact]
    public void Toader_and_the_first_gate_mention_the_constitution()
    {
        Assert.Contains("Simona Toader hat gezeigt: Spec Kit beginnt mit einer Constitution", Script.Get("s3.specs").Say.De);
        Assert.Contains("Simona Toader showed that Spec Kit starts with a constitution", Script.Get("s3.specs").Say.En);
        Assert.StartsWith("Erstes Tor: die Spec und ihr Review, geprüft gegen unsere Constitution.", Script.Get("s4.gate1").Say.De);
        Assert.StartsWith("First gate: the spec and its review, checked against our constitution.", Script.Get("s4.gate1").Say.En);
    }

    [Fact]
    public void Slides_show_the_constitution_on_the_stair_and_the_spec_card()
    {
        var js = File.ReadAllText(Path.Combine(Repo, "tools", "MiniReports.Autopilot", "slides.js"));

        Assert.Contains("Spec Kit: Constitution → Spec → Agent", js);
        Assert.Contains("Spec Kit: constitution → spec → agent", js);
        Assert.Contains("Constitution: „AI drafts, humans decide“", js);
        Assert.Contains("Constitution: “AI drafts, humans decide”", js);
    }

    [Fact]
    public void Planned_times_follow_the_speaker_guide_schedule()
    {
        string End(string id) => Parts.Get(id).PlannedEnd.ToString(@"mm\:ss");

        Assert.Equal("00:45", End("slide1"));
        Assert.Equal("01:45", End("slide2"));
        Assert.Equal("03:15", End("slide3"));
        Assert.Equal("06:30", End("slide4"));
        Assert.Equal("06:30", End("human"));
        Assert.Equal("07:45", End("slide5"));
        Assert.Equal("09:00", End("slide6"));
        Assert.Equal("10:00", End("slide7"));
    }

    [Fact]
    public void Every_part_has_a_german_and_an_english_title()
    {
        Assert.All(Parts.All, p =>
        {
            Assert.False(string.IsNullOrWhiteSpace(p.Title.De), p.Id);
            Assert.False(string.IsNullOrWhiteSpace(p.Title.En), p.Id);
        });
        Assert.Equal("Slide 5 · Where does the human sit?", Parts.Get("slide5").Title.In("en"));
    }

    // ---- Talk clock ----

    [Fact]
    public void Talk_clock_shows_elapsed_time_and_the_planned_end_of_the_part()
    {
        Assert.Equal("03:12 · Plan: bis 06:30", TalkClock.Format(TimeSpan.FromSeconds(192), Parts.Get("review"), "de"));
        Assert.Equal("03:12 · plan: until 06:30", TalkClock.Format(TimeSpan.FromSeconds(192), Parts.Get("review"), "en"));
    }

    [Fact]
    public void Talk_clock_says_how_far_behind_plan_the_presenter_is()
    {
        Assert.Equal("02:05 · Plan: bis 01:45 (+0:20)", TalkClock.Format(TimeSpan.FromSeconds(125), Parts.Get("slide2"), "de"));
    }

    // ---- Script ----

    [Fact]
    public void Every_beat_has_a_unique_id_a_known_part_and_texts_in_both_languages()
    {
        Assert.Equal(Script.All.Count, Script.All.Select(b => b.Id).Distinct().Count());
        Assert.All(Script.All, b =>
        {
            Assert.NotNull(Parts.Get(b.Part));
            foreach (var lang in (string[])["de", "en"])
            {
                Assert.False(string.IsNullOrWhiteSpace(b.Caption.In(lang)), $"{b.Id} caption {lang}");
                Assert.InRange(b.Say.In(lang).Length, 10, 330); // one to three sentences
            }
            Assert.NotEqual(b.Say.De, b.Say.En);
        });
    }

    [Fact]
    public void Placeholders_match_in_both_languages()
    {
        Assert.All(Script.All, b => Assert.Equal(
            Regex.Matches(b.Caption.De, @"\{\d\}").Select(m => m.Value).Order(),
            Regex.Matches(b.Caption.En, @"\{\d\}").Select(m => m.Value).Order()));
    }

    [Fact]
    public void Beats_follow_the_order_of_the_parts()
    {
        var order = Parts.All.Select(p => p.Id).ToList();
        var indexes = Script.All.Select(b => order.IndexOf(b.Part)).ToList();

        Assert.Equal(indexes.Order(), indexes);
        Assert.Equal(order, Script.All.Select(b => b.Part).Distinct());
    }

    [Fact]
    public void Slide_beats_reveal_steps_one_by_one_and_demo_beats_have_no_step()
    {
        foreach (var part in Parts.All)
        {
            var steps = Script.All.Where(b => b.Part == part.Id).Select(b => b.Step).ToList();
            if (part.Kind == PartKind.Slide)
                Assert.Equal(Enumerable.Range(1, steps.Count).Cast<int?>(), steps);
            else
                Assert.All(steps, s => Assert.Null(s));
        }
    }

    [Fact]
    public void Every_slide_in_slides_js_has_as_many_steps_as_the_script()
    {
        var js = File.ReadAllText(Path.Combine(Repo, "tools", "MiniReports.Autopilot", "slides.js"));

        foreach (var part in Parts.All.Where(p => p.Kind == PartKind.Slide))
        {
            var steps = Script.All.Count(b => b.Part == part.Id);
            Assert.Matches(new Regex($@"\b{part.Slide}: \{{ steps: {steps},"), js);
        }
    }

    [Fact]
    public void Get_finds_a_beat_by_id_and_rejects_unknown_ids()
    {
        Assert.Equal("review.gate", Script.Get("review.gate").Id);
        Assert.Throws<KeyNotFoundException>(() => Script.Get("nope"));
    }

    [Fact]
    public void Next_beat_preview_skips_the_optional_cancel_beat()
    {
        Assert.True(Script.Get("human.cancelled").Optional);
        Assert.Equal("human.tools", Script.Next(Script.Get("human.published"))?.Id);
        Assert.Null(Script.Next(Script.All[^1]));
    }

    [Fact]
    public void Last_beat_of_a_part_is_known_so_the_teleprompter_can_name_the_next_part()
    {
        Assert.True(Script.IsLastOfPart(Script.Get("spec.outro")));
        Assert.False(Script.IsLastOfPart(Script.Get("spec.intro")));
    }

    [Theory]
    [InlineData("de", "autopilot-guide.md")]
    [InlineData("en", "autopilot-guide.en.md")]
    public void Guide_contains_every_speaker_text_word_for_word(string lang, string file)
    {
        var guide = File.ReadAllText(Path.Combine(Repo, "docs", file));

        Assert.All(Script.All, b => Assert.Contains(b.Say.In(lang), guide));
    }

    // ---- Options and language ----

    [Fact]
    public void Language_defaults_to_german_and_can_be_english()
    {
        Assert.Equal("de", AutopilotOptions.Parse([]).Language);
        Assert.Equal("en", AutopilotOptions.Parse(["--language", "en"]).Language);
        Assert.Throws<ArgumentException>(() => AutopilotOptions.Parse(["--language", "fr"]));
    }

    [Fact]
    public void English_run_asks_for_revenue_q3_by_region()
    {
        var args = DraftRequest.Arguments(new DateOnly(2026, 12, 7), "en");

        Assert.Equal("Create a report: revenue Q3 by region", DraftRequest.Prompt("en"));
        Assert.Equal("Erstelle einen Bericht: Umsatz Q3 nach Region", DraftRequest.Prompt("de"));
        Assert.Equal("Revenue Q3 2026 by region", args["name"]);
        Assert.Equal(new DraftFilters("2026-07-01", "2026-09-30", "Completed"), args["filters"]);
    }

    // ---- The app's words (US 11.4) ----

    [Theory]
    [InlineData("de")]
    [InlineData("en")]
    public void Autopilot_clicks_and_waits_for_the_same_words_the_app_shows(string lang)
    {
        var app = UiText.For(lang);
        var autopilot = AppTexts.For(lang);

        Assert.Equal(app.Publish, autopilot.Publish);
        Assert.Equal(app.ConfirmPublish, autopilot.ConfirmPublish);
        Assert.Equal($"{app.PublishedBy}: {Labels.PublishedBy(PublishedReport(), lang)}", autopilot.PublishedByHuman);
        Assert.Equal(app.BackToReports, autopilot.BackToReports);
        Assert.Equal(app.T("Berichte", "Reports"), autopilot.ReportsHeading);
    }

    private static Core.Domain.ReportDefinition PublishedReport()
    {
        var now = new DateTime(2026, 12, 7, 10, 0, 0, DateTimeKind.Utc);
        var report = Core.Domain.ReportDefinition.Create("r", "", new Core.Domain.ReportFilters(), Core.Domain.Grouping.Region, Core.Domain.Creator.Ai, now);
        report.Publish(now);
        return report;
    }

    // ---- Presenter control ----

    private sealed class ManualTime : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 12, 7, 10, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
        public void Advance(double seconds) => Now = Now.AddSeconds(seconds);
    }

    private static (PresenterControl Control, ManualTime Time) AtStop(bool canGoBack)
    {
        var time = new ManualTime();
        var control = new PresenterControl(time);
        control.EnterStop(canGoBack);
        time.Advance(2);
        return (control, time);
    }

    [Theory]
    [InlineData("next")]
    [InlineData("click")]
    public void At_a_stop_next_and_click_advance(string input)
    {
        Assert.Equal(PresenterAction.Advance, AtStop(canGoBack: false).Control.Handle(input));
    }

    [Fact]
    public void Back_works_on_slides_only()
    {
        Assert.Equal(PresenterAction.Back, AtStop(canGoBack: true).Control.Handle("back"));
        Assert.Equal(PresenterAction.None, AtStop(canGoBack: false).Control.Handle("back"));
    }

    [Fact]
    public void Input_while_an_animation_runs_is_ignored()
    {
        var (control, time) = AtStop(canGoBack: true);
        control.LeaveStop();
        time.Advance(2);

        Assert.Equal(PresenterAction.None, control.Handle("next"));
        Assert.Equal(PresenterAction.None, control.Handle("click"));
        Assert.Equal(PresenterAction.None, control.Handle("back"));
    }

    [Fact]
    public void A_double_press_never_skips_a_step()
    {
        var (control, time) = AtStop(canGoBack: true);

        Assert.Equal(PresenterAction.Advance, control.Handle("next"));
        control.LeaveStop();
        control.EnterStop(canGoBack: true);
        time.Advance(0.3);
        Assert.Equal(PresenterAction.None, control.Handle("next"));
        Assert.Equal(PresenterAction.None, control.Handle("back"));
        time.Advance(1);
        Assert.Equal(PresenterAction.Advance, control.Handle("next"));
    }

    [Fact]
    public void Pause_and_exit_always_work()
    {
        var (control, _) = AtStop(canGoBack: false);

        Assert.Equal(PresenterAction.TogglePause, control.Handle("pause"));
        Assert.Equal(PresenterAction.Exit, control.Handle("exit"));
        Assert.Equal(PresenterAction.None, control.Handle("unknown"));
    }

    // ---- Tool list (US 8.3) ----

    [Fact]
    public void Tool_list_only_claims_there_is_no_publish_tool_when_that_is_true()
    {
        var honest = ToolList.Describe([("list_report_definitions", true), ("create_report_draft", false)], "de");
        var dishonest = ToolList.Describe([("list_report_definitions", true), ("publish_report", false)], "de");

        Assert.Contains("Kein Werkzeug zum Veröffentlichen, Ändern oder Löschen.", honest);
        Assert.DoesNotContain("Kein Werkzeug", dishonest);
        Assert.Contains("publish_report", dishonest);
    }

    [Fact]
    public void Tool_list_speaks_english_in_the_english_run()
    {
        var text = ToolList.Describe([("list_report_definitions", true), ("create_report_draft", false)], "en");

        Assert.Contains("tools/list → 2 tools:", text);
        Assert.Contains("(read only)", text);
        Assert.Contains("(creates drafts)", text);
        Assert.Contains("No tool to publish, change or delete.", text);
    }
}
