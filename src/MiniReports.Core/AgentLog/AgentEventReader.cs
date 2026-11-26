using System.Text.Json;

namespace MiniReports.Core.AgentLog;

/// <summary>One line of <c>.agent-log/events.jsonl</c>, written by <c>.claude/hooks/flight-recorder.ps1</c>.</summary>
public sealed record AgentEvent(
    DateTimeOffset Timestamp, string HookEventName, string? ToolName, string? Summary, string? SessionId, string? TestOutcome = null);

public enum ToolKind { Edit, Read, Bash, Other }

public sealed record AgentLogSnapshot(
    bool FileExists,
    IReadOnlyList<AgentEvent> Latest,
    int TotalEvents,
    int SkippedLines,
    IReadOnlyDictionary<string, int> ToolCalls,
    IReadOnlyDictionary<ToolKind, int> ByKind,
    AgentRunSummary Summary);

/// <summary>The big numbers for the projector. A test run is a shell call the hook tagged with <c>test_outcome</c>.</summary>
public sealed record AgentRunSummary(
    int ToolCalls, int Reads, int Edits, int ShellCalls, int TestRuns, TimeSpan Duration, int RedToGreen);

public static class AgentEventReader
{
    public const int DefaultLatest = 200;

    public static AgentLogSnapshot Read(string path, int latest = DefaultLatest)
    {
        if (!File.Exists(path))
            return Parse([], latest) with { FileExists = false };

        // The hook may be appending right now: open with shared read/write access.
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
        using var reader = new StreamReader(stream);
        var lines = new List<string>();
        while (reader.ReadLine() is { } line)
            lines.Add(line);

        return Parse(lines, latest);
    }

    public static AgentLogSnapshot Parse(IEnumerable<string> lines, int latest = DefaultLatest)
    {
        var events = new List<AgentEvent>();
        var skipped = 0;

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;
            if (TryParse(line) is { } e)
                events.Add(e);
            else
                skipped++;
        }

        // Each tool call produces a Pre and a Post event; count the Pre ones so every call counts once.
        var toolCalls = events
            .Where(e => e.HookEventName == "PreToolUse" && e.ToolName is not null)
            .GroupBy(e => e.ToolName!)
            .ToDictionary(g => g.Key, g => g.Count());

        var byKind = Enum.GetValues<ToolKind>().ToDictionary(
            kind => kind,
            kind => toolCalls.Where(t => KindOf(t.Key) == kind).Sum(t => t.Value));

        var newestFirst = events.OrderByDescending(e => e.Timestamp).Take(latest).ToList();
        return new AgentLogSnapshot(true, newestFirst, events.Count, skipped, toolCalls, byKind, Summarize(events, byKind));
    }

    private static AgentRunSummary Summarize(List<AgentEvent> events, Dictionary<ToolKind, int> byKind)
    {
        var testOutcomes = events.Where(e => e.TestOutcome is not null).OrderBy(e => e.Timestamp).Select(e => e.TestOutcome).ToList();
        var duration = events.Count == 0 ? TimeSpan.Zero : events.Max(e => e.Timestamp) - events.Min(e => e.Timestamp);

        // Each streak of failed runs that is followed by a passed run counts once.
        var redToGreen = 0;
        var red = false;
        foreach (var outcome in testOutcomes)
        {
            if (outcome == "failed")
                red = true;
            else if (outcome == "passed" && red)
            {
                redToGreen++;
                red = false;
            }
        }

        return new AgentRunSummary(
            byKind.Values.Sum(), byKind[ToolKind.Read], byKind[ToolKind.Edit], byKind[ToolKind.Bash],
            testOutcomes.Count, duration, redToGreen);
    }

    public static ToolKind KindOf(string toolName) => toolName switch
    {
        "Edit" or "Write" or "MultiEdit" or "NotebookEdit" => ToolKind.Edit,
        "Read" or "Grep" or "Glob" => ToolKind.Read,
        "Bash" or "PowerShell" => ToolKind.Bash,
        _ => ToolKind.Other,
    };

    private static AgentEvent? TryParse(string line)
    {
        try
        {
            using var doc = JsonDocument.Parse(line);
            var root = doc.RootElement;
            if (!DateTimeOffset.TryParse(root.GetProperty("ts").GetString(), out var ts))
                return null;

            return new AgentEvent(
                ts,
                root.GetProperty("hook_event_name").GetString() ?? "",
                StringOrNull(root, "tool_name"),
                StringOrNull(root, "summary"),
                StringOrNull(root, "session_id"),
                StringOrNull(root, "test_outcome"));
        }
        catch (Exception e) when (e is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            return null;
        }
    }

    private static string? StringOrNull(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
}
