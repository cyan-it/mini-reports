using MiniReports.Autopilot;
using MiniReports.Core.Data;

namespace MiniReports.Tests;

/// <summary>Amendment 1: the speaker script (US 5) and the presenter's control over scene changes (US 4).</summary>
public sealed class AutopilotScriptTests
{
    // ---- Script ----

    [Fact]
    public void Every_beat_has_a_unique_id_a_caption_and_something_to_say()
    {
        Assert.Equal(Script.All.Count, Script.All.Select(b => b.Id).Distinct().Count());
        Assert.All(Script.All, b =>
        {
            Assert.False(string.IsNullOrWhiteSpace(b.Caption), b.Id);
            Assert.False(string.IsNullOrWhiteSpace(b.Say), b.Id);
            Assert.InRange(b.Say.Length, 10, 320); // one to three sentences
        });
    }

    [Fact]
    public void Beats_run_from_the_start_screen_through_the_five_scenes_to_the_end_screen()
    {
        var scenes = Script.All.Select(b => b.Scene).ToList();

        Assert.Equal(scenes.Order(), scenes);
        Assert.Equal("start", Script.All[0].Id);
        Assert.Equal([0, 1, 2, 3, 4, 5, 6], scenes.Distinct());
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
        Assert.Equal("end", Script.Next(Script.Get("human.published"))?.Id);
        Assert.Null(Script.Next(Script.Get("end")));
    }

    [Fact]
    public void Steps_between_highlighted_points_are_slower_than_in_the_first_rehearsal()
    {
        // Amendment 1, A2: about 50 % longer than before (marks 2.5 s, blockers 4.5 s, red/green 2.2 s, checks 4 s).
        Assert.True(Script.Get("spec.nice").Seconds >= 3.75);
        Assert.True(Script.Get("review.blocker1").Seconds >= 6.75);
        Assert.True(Script.Get("loop.red").Seconds >= 3.3);
        Assert.True(Script.Get("loop.green").Seconds >= 3.3);
        Assert.True(Script.Get("human.filters").Seconds >= 6);
    }

    [Fact]
    public void Guide_contains_every_speaker_text_word_for_word()
    {
        var guide = File.ReadAllText(Path.Combine(RepoPaths.FindRoot(AppContext.BaseDirectory), "docs", "autopilot-guide.md"));

        Assert.All(Script.All, b => Assert.Contains(b.Say, guide));
    }

    // ---- Presenter control ----

    private sealed class ManualTime : TimeProvider
    {
        public DateTimeOffset Now { get; set; } = new(2026, 12, 7, 10, 0, 0, TimeSpan.Zero);
        public override DateTimeOffset GetUtcNow() => Now;
        public void Advance(double seconds) => Now = Now.AddSeconds(seconds);
    }

    [Theory]
    [InlineData("next")]
    [InlineData("click")]
    public void At_a_stop_next_and_click_advance(string input)
    {
        var time = new ManualTime();
        var control = new PresenterControl(time);
        control.EnterStop();
        time.Advance(2);

        Assert.Equal(PresenterAction.Advance, control.Handle(input));
    }

    [Fact]
    public void During_a_scene_next_ends_the_scene_and_a_click_does_nothing()
    {
        var time = new ManualTime();
        var control = new PresenterControl(time);
        control.LeaveStop();
        time.Advance(2);

        Assert.Equal(PresenterAction.None, control.Handle("click"));
        Assert.Equal(PresenterAction.EndScene, control.Handle("next"));
    }

    [Fact]
    public void A_double_press_never_skips_a_scene()
    {
        var time = new ManualTime();
        var control = new PresenterControl(time);
        control.EnterStop();
        time.Advance(5);

        Assert.Equal(PresenterAction.Advance, control.Handle("next"));
        control.LeaveStop();
        time.Advance(0.3);
        Assert.Equal(PresenterAction.None, control.Handle("next"));   // second press of the double press
        time.Advance(1);
        Assert.Equal(PresenterAction.EndScene, control.Handle("next"));
        control.EnterStop();
        time.Advance(0.3);
        Assert.Equal(PresenterAction.None, control.Handle("click"));  // stop just appeared
    }

    [Fact]
    public void Pause_and_exit_always_work()
    {
        var control = new PresenterControl(new ManualTime());
        control.EnterStop();

        Assert.Equal(PresenterAction.TogglePause, control.Handle("pause"));
        Assert.Equal(PresenterAction.Exit, control.Handle("exit"));
        Assert.Equal(PresenterAction.None, control.Handle("unknown"));
    }
}
