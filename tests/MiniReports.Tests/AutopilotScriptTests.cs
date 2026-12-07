using System.Text.RegularExpressions;
using MiniReports.Autopilot;
using MiniReports.Core.Data;

namespace MiniReports.Tests;

/// <summary>
/// The talk as one run (spec 004, Amendments 1 and 2): parts, the speaker script, the presenter's control,
/// the talk clock and the honest tool list.
/// </summary>
public sealed class AutopilotScriptTests
{
    private static readonly string Repo = RepoPaths.FindRoot(AppContext.BaseDirectory);

    // ---- Parts ----

    [Fact]
    public void The_talk_runs_slides_1_to_4_then_the_demo_then_slides_5_to_7()
    {
        Assert.Equal(
            ["start", "slide1", "slide2", "slide3", "slide4", "spec", "review", "loop", "draft", "human", "slide5", "slide6", "slide7"],
            Parts.All.Select(p => p.Id));
        Assert.Equal([1, 2, 3, 4, 5, 6, 7], Parts.All.Where(p => p.Kind == PartKind.Slide).Select(p => p.Slide!.Value));
        Assert.Equal(5, Parts.All.Count(p => p.Kind == PartKind.Demo));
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

    // ---- Talk clock ----

    [Fact]
    public void Talk_clock_shows_elapsed_time_and_the_planned_end_of_the_part()
    {
        Assert.Equal("03:12 · Plan: bis 06:30", TalkClock.Format(TimeSpan.FromSeconds(192), Parts.Get("review")));
    }

    [Fact]
    public void Talk_clock_says_how_far_behind_plan_the_presenter_is()
    {
        Assert.Equal("02:05 · Plan: bis 01:45 (+0:20)", TalkClock.Format(TimeSpan.FromSeconds(125), Parts.Get("slide2")));
    }

    // ---- Script ----

    [Fact]
    public void Every_beat_has_a_unique_id_a_known_part_a_caption_and_something_to_say()
    {
        Assert.Equal(Script.All.Count, Script.All.Select(b => b.Id).Distinct().Count());
        Assert.All(Script.All, b =>
        {
            Assert.NotNull(Parts.Get(b.Part));
            Assert.False(string.IsNullOrWhiteSpace(b.Caption), b.Id);
            Assert.False(string.IsNullOrWhiteSpace(b.Say), b.Id);
            Assert.InRange(b.Say.Length, 10, 320); // one to three sentences
        });
    }

    [Fact]
    public void Beats_follow_the_order_of_the_parts()
    {
        var order = Parts.All.Select(p => p.Id).ToList();
        var indexes = Script.All.Select(b => order.IndexOf(b.Part)).ToList();

        Assert.Equal(indexes.Order(), indexes);
        Assert.Equal("start", Script.All[0].Id);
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
    public void Last_beat_of_a_part_is_known_so_the_stop_can_name_the_next_part()
    {
        Assert.True(Script.IsLastOfPart(Script.Get("spec.outro")));
        Assert.False(Script.IsLastOfPart(Script.Get("spec.intro")));
    }

    [Fact]
    public void Guide_contains_every_speaker_text_word_for_word()
    {
        var guide = File.ReadAllText(Path.Combine(Repo, "docs", "autopilot-guide.md"));

        Assert.All(Script.All, b => Assert.Contains(b.Say, guide));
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
        control.EnterStop(canGoBack: true);   // a short beat: the next stop comes right away
        time.Advance(0.3);
        Assert.Equal(PresenterAction.None, control.Handle("next"));   // second press of the double press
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
        var honest = ToolList.Describe([("list_report_definitions", true), ("create_report_draft", false)]);
        var dishonest = ToolList.Describe([("list_report_definitions", true), ("publish_report", false)]);

        Assert.Contains("Kein Werkzeug zum Veröffentlichen, Ändern oder Löschen.", honest);
        Assert.DoesNotContain("Kein Werkzeug", dishonest);
        Assert.Contains("publish_report", dishonest);
    }
}
