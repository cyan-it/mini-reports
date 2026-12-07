using MiniReports.Autopilot;

namespace MiniReports.Tests;

/// <summary>The parts of the autopilot that don't need a browser: options, pacing, scenes, the MCP draft request.</summary>
public sealed class AutopilotTests
{
    // ---- Options ----

    [Fact]
    public void Options_default_to_the_demo_app_at_normal_speed()
    {
        var options = AutopilotOptions.Parse([]);

        Assert.Equal(new Uri("https://localhost:7171"), options.BaseUrl);
        Assert.Equal(1.0, options.Speed);
        Assert.False(options.Check);
    }

    [Fact]
    public void Options_read_url_speed_and_check()
    {
        var options = AutopilotOptions.Parse(["--url", "http://localhost:5299", "--speed", "1.5", "--check"]);

        Assert.Equal(new Uri("http://localhost:5299"), options.BaseUrl);
        Assert.Equal(1.5, options.Speed);
        Assert.True(options.Check);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("0.1")]
    [InlineData("5")]
    [InlineData("fast")]
    public void Options_reject_a_speed_outside_a_quarter_to_four(string speed)
    {
        var error = Assert.Throws<ArgumentException>(() => AutopilotOptions.Parse(["--speed", speed]));

        Assert.Contains("--speed", error.Message);
    }

    [Fact]
    public void Options_offer_headless_runs_with_screenshots_for_testing()
    {
        var defaults = AutopilotOptions.Parse([]);
        var options = AutopilotOptions.Parse(["--headless", "--screenshots", "shots"]);

        Assert.False(defaults.Headless);
        Assert.Null(defaults.ScreenshotDir);
        Assert.True(options.Headless);
        Assert.Equal("shots", options.ScreenshotDir);
    }

    [Fact]
    public void Options_reject_unknown_arguments()
    {
        Assert.Throws<ArgumentException>(() => AutopilotOptions.Parse(["--publish"]));
    }

    // ---- Pacing and scenes ----

    [Theory]
    [InlineData(1.0, 3000)]
    [InlineData(1.5, 2000)]
    [InlineData(0.5, 6000)]
    public void Pacing_divides_every_wait_by_the_speed(double speed, int expectedMs)
    {
        Assert.Equal(TimeSpan.FromMilliseconds(expectedMs), new Pacing(speed).Scale(TimeSpan.FromSeconds(3)));
    }

    [Fact]
    public void Scenes_play_in_the_order_of_the_spec()
    {
        Assert.Equal(
            ["Spec", "Review", "Agent Loop", "KI-Entwurf", "Mensch entscheidet"],
            Scenes.All.Select(s => s.Title));
        Assert.Equal([1, 2, 3, 4, 5], Scenes.All.Select(s => s.Number));
    }

    [Fact]
    public void Scene_lengths_follow_their_beats_and_add_up_to_about_five_minutes()
    {
        foreach (var scene in Scenes.All)
            Assert.True(scene.Length >= TimeSpan.FromSeconds(Script.All.Where(b => b.Scene == scene.Number).Sum(b => b.Seconds)));

        var total = Scenes.All.Aggregate(TimeSpan.Zero, (sum, s) => sum + s.Length);
        Assert.InRange(total, TimeSpan.FromMinutes(4), TimeSpan.FromMinutes(6));
    }

    // ---- Draft request (scene 4) ----

    [Theory]
    [InlineData("2026-12-07", 2026)]
    [InlineData("2026-10-01", 2026)]
    [InlineData("2026-09-30", 2025)] // Q3 2026 has not ended yet on its last day
    [InlineData("2027-03-15", 2026)]
    public void Uses_the_most_recent_q3_that_has_already_ended(string today, int expectedYear)
    {
        var (from, to) = DraftRequest.MostRecentEndedQ3(DateOnly.Parse(today));

        Assert.Equal(new DateOnly(expectedYear, 7, 1), from);
        Assert.Equal(new DateOnly(expectedYear, 9, 30), to);
    }

    [Fact]
    public void Draft_request_asks_for_completed_q3_revenue_by_region()
    {
        var args = DraftRequest.Arguments(new DateOnly(2026, 12, 7));

        Assert.Equal("Umsatz Q3 2026 nach Region", args["name"]);
        Assert.Equal("Region", args["grouping"]);
        Assert.Equal(new DraftFilters("2026-07-01", "2026-09-30", "Completed"), args["filters"]);
        Assert.False(string.IsNullOrWhiteSpace((string?)args["description"]));
    }

    // ---- Publish wait (scene 5) ----

    [Fact]
    public void Report_row_selector_matches_only_the_exact_report_id()
    {
        // Exact attribute match: report 5 must not match reports/15 or reports/50 from earlier runs.
        Assert.Equal("tr:has(a[href=\"reports/5\"])", Selectors.ReportRow(5));
    }
}
