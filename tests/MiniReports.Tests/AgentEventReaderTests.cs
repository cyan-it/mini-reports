using MiniReports.Core.AgentLog;

namespace MiniReports.Tests;

public sealed class AgentEventReaderTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("agentlog-").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private static string Line(string ts, string hook, string? tool = null, string? summary = null) =>
        $$"""{"ts":"{{ts}}","hook_event_name":"{{hook}}","tool_name":{{(tool is null ? "null" : $"\"{tool}\"")}},"summary":{{(summary is null ? "null" : $"\"{summary}\"")}},"session_id":"s1"}""";

    private static string TestRun(string ts, string outcome) =>
        $$"""{"ts":"{{ts}}","hook_event_name":"PostToolUse","tool_name":"Bash","summary":"dotnet test","session_id":"s1","test_outcome":"{{outcome}}"}""";

    [Fact]
    public void Parses_events_newest_first()
    {
        var snapshot = AgentEventReader.Parse(
        [
            Line("2026-11-26T10:00:00Z", "UserPromptSubmit", summary: "add a feature"),
            Line("2026-11-26T10:00:01Z", "PreToolUse", "Read", "src/Program.cs"),
            Line("2026-11-26T10:00:02Z", "PostToolUse", "Read", "src/Program.cs"),
        ]);

        Assert.Equal(3, snapshot.TotalEvents);
        Assert.Equal("PostToolUse", snapshot.Latest[0].HookEventName);
        Assert.Equal("UserPromptSubmit", snapshot.Latest[^1].HookEventName);
        Assert.Equal("add a feature", snapshot.Latest[^1].Summary);
        Assert.Equal("s1", snapshot.Latest[0].SessionId);
        Assert.Equal(new DateTimeOffset(2026, 11, 26, 10, 0, 2, TimeSpan.Zero), snapshot.Latest[0].Timestamp);
    }

    [Fact]
    public void Skips_malformed_and_blank_lines()
    {
        var snapshot = AgentEventReader.Parse(
        [
            Line("2026-11-26T10:00:00Z", "Stop"),
            "{ not json",
            "",
            """{"ts":"not a date","hook_event_name":"Stop"}""",
            Line("2026-11-26T10:00:01Z", "Stop"),
        ]);

        Assert.Equal(2, snapshot.TotalEvents);
        Assert.Equal(2, snapshot.SkippedLines);
    }

    [Fact]
    public void Shows_only_the_latest_n_but_counts_everything()
    {
        var lines = Enumerable.Range(0, 300)
            .Select(i => Line($"2026-11-26T10:{i / 60:00}:{i % 60:00}Z", "PreToolUse", "Bash", $"cmd {i}"));

        var snapshot = AgentEventReader.Parse(lines, latest: 200);

        Assert.Equal(200, snapshot.Latest.Count);
        Assert.Equal(300, snapshot.TotalEvents);
        Assert.Equal("cmd 299", snapshot.Latest[0].Summary);
        Assert.Equal(300, snapshot.ToolCalls["Bash"]);
    }

    [Fact]
    public void Counts_each_tool_call_once_using_PreToolUse_events()
    {
        var snapshot = AgentEventReader.Parse(
        [
            Line("2026-11-26T10:00:00Z", "PreToolUse", "Edit"),
            Line("2026-11-26T10:00:01Z", "PostToolUse", "Edit"),
            Line("2026-11-26T10:00:02Z", "PreToolUse", "Edit"),
            Line("2026-11-26T10:00:03Z", "PreToolUse", "Read"),
            Line("2026-11-26T10:00:04Z", "Stop"),
        ]);

        Assert.Equal(2, snapshot.ToolCalls["Edit"]);
        Assert.Equal(1, snapshot.ToolCalls["Read"]);
        Assert.Equal(3, snapshot.ToolCalls.Values.Sum());
    }

    [Theory]
    [InlineData("Edit", ToolKind.Edit)]
    [InlineData("Write", ToolKind.Edit)]
    [InlineData("MultiEdit", ToolKind.Edit)]
    [InlineData("NotebookEdit", ToolKind.Edit)]
    [InlineData("Read", ToolKind.Read)]
    [InlineData("Grep", ToolKind.Read)]
    [InlineData("Glob", ToolKind.Read)]
    [InlineData("Bash", ToolKind.Bash)]
    [InlineData("PowerShell", ToolKind.Bash)]
    [InlineData("mcp__mini-reports__create_report_draft", ToolKind.Other)]
    [InlineData("WebFetch", ToolKind.Other)]
    public void Classifies_tools_into_edits_reads_bash_and_other(string tool, ToolKind expected)
    {
        Assert.Equal(expected, AgentEventReader.KindOf(tool));
    }

    [Fact]
    public void Kind_counters_cover_all_buckets()
    {
        var snapshot = AgentEventReader.Parse(
        [
            Line("2026-11-26T10:00:00Z", "PreToolUse", "Write"),
            Line("2026-11-26T10:00:01Z", "PreToolUse", "Grep"),
            Line("2026-11-26T10:00:02Z", "PreToolUse", "Glob"),
            Line("2026-11-26T10:00:03Z", "PreToolUse", "Bash"),
        ]);

        Assert.Equal(1, snapshot.ByKind[ToolKind.Edit]);
        Assert.Equal(2, snapshot.ByKind[ToolKind.Read]);
        Assert.Equal(1, snapshot.ByKind[ToolKind.Bash]);
        Assert.Equal(0, snapshot.ByKind[ToolKind.Other]);
    }

    [Fact]
    public void Missing_file_gives_an_empty_snapshot()
    {
        var snapshot = AgentEventReader.Read(Path.Combine(_dir, "nope.jsonl"));

        Assert.False(snapshot.FileExists);
        Assert.Empty(snapshot.Latest);
        Assert.Equal(0, snapshot.TotalEvents);
    }

    [Fact]
    public void Reads_the_file_while_the_hook_has_it_open_for_writing()
    {
        var path = Path.Combine(_dir, "events.jsonl");
        using var writer = new StreamWriter(new FileStream(path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite));
        writer.WriteLine(Line("2026-11-26T10:00:00Z", "PreToolUse", "Read", "a.cs"));
        writer.Flush();

        var snapshot = AgentEventReader.Read(path);

        Assert.True(snapshot.FileExists);
        Assert.Equal(1, snapshot.TotalEvents);
    }

    [Fact]
    public void Summary_counts_calls_by_kind_and_test_runs()
    {
        var snapshot = AgentEventReader.Parse(
        [
            Line("2026-11-26T10:00:00Z", "UserPromptSubmit", summary: "go"),
            Line("2026-11-26T10:00:01Z", "PreToolUse", "Read"),
            Line("2026-11-26T10:00:02Z", "PreToolUse", "Grep"),
            Line("2026-11-26T10:00:03Z", "PreToolUse", "Edit"),
            Line("2026-11-26T10:00:04Z", "PreToolUse", "Bash", "dotnet test"),
            TestRun("2026-11-26T10:00:05Z", "failed"),
            Line("2026-11-26T10:00:06Z", "PreToolUse", "PowerShell", "git status"),
            Line("2026-11-26T10:00:07Z", "PreToolUse", "mcp__x__y"),
        ]);

        var summary = snapshot.Summary;
        Assert.Equal(6, summary.ToolCalls);
        Assert.Equal(2, summary.Reads);
        Assert.Equal(1, summary.Edits);
        Assert.Equal(2, summary.ShellCalls);
        Assert.Equal(1, summary.TestRuns);
        Assert.Equal("failed", snapshot.Latest.Single(e => e.TestOutcome is not null).TestOutcome);
    }

    [Fact]
    public void Duration_spans_first_to_last_event()
    {
        var snapshot = AgentEventReader.Parse(
        [
            Line("2026-11-26T10:00:00Z", "UserPromptSubmit"),
            Line("2026-11-26T10:12:34Z", "Stop"),
            Line("2026-11-26T10:05:00Z", "PreToolUse", "Read"),
        ]);

        Assert.Equal(new TimeSpan(0, 12, 34), snapshot.Summary.Duration);
    }

    [Fact]
    public void Empty_log_has_an_all_zero_summary()
    {
        var summary = AgentEventReader.Parse([]).Summary;

        Assert.Equal(0, summary.ToolCalls);
        Assert.Equal(TimeSpan.Zero, summary.Duration);
        Assert.Equal(0, summary.RedToGreen);
    }

    [Theory]
    [InlineData("", 0)]
    [InlineData("passed passed", 0)]
    [InlineData("failed", 0)]
    [InlineData("failed passed", 1)]
    [InlineData("failed failed passed", 1)]
    [InlineData("failed passed failed passed", 2)]
    [InlineData("passed failed passed failed", 1)]
    public void Red_to_green_counts_each_failing_streak_that_turns_green_once(string outcomes, int expected)
    {
        var lines = outcomes.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select((outcome, i) => TestRun($"2026-11-26T10:00:{i:00}Z", outcome));

        Assert.Equal(expected, AgentEventReader.Parse(lines).Summary.RedToGreen);
    }
}
