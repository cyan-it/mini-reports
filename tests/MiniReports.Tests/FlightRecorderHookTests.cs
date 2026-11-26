using System.Diagnostics;
using System.Text.Json;
using MiniReports.Core.Data;

namespace MiniReports.Tests;

/// <summary>Runs the real hook script with pwsh, the way Claude Code does: JSON on stdin, project dir in an env var.</summary>
public sealed class FlightRecorderHookTests : IDisposable
{
    private static readonly string Script =
        Path.Combine(RepoPaths.FindRoot(AppContext.BaseDirectory), ".claude", "hooks", "flight-recorder.ps1");

    private readonly string _projectDir = Directory.CreateTempSubdirectory("hooktest-").FullName;

    public void Dispose() => Directory.Delete(_projectDir, recursive: true);

    private string LogFile => Path.Combine(_projectDir, ".agent-log", "events.jsonl");

    private int RunHook(string stdin) =>
        RunHook(stdin, new ProcessStartInfo("pwsh", ["-NoProfile", "-NonInteractive", "-File", Script]));

    private int RunHook(string stdin, ProcessStartInfo start)
    {
        start.RedirectStandardInput = true;
        start.RedirectStandardOutput = true;
        start.RedirectStandardError = true;
        start.UseShellExecute = false;
        // Claude Code sends UTF-8 on stdin, whatever the console code page is.
        start.StandardInputEncoding = new System.Text.UTF8Encoding(false);
        start.Environment["CLAUDE_PROJECT_DIR"] = _projectDir;

        using var process = Process.Start(start)!;
        process.StandardInput.Write(stdin);
        process.StandardInput.Close();
        Assert.True(process.WaitForExit(TimeSpan.FromSeconds(15)), "hook took too long");
        return process.ExitCode;
    }

    private List<JsonElement> LoggedEvents() =>
        File.ReadAllLines(LogFile).Select(l => JsonDocument.Parse(l).RootElement).ToList();

    private static string Payload(object payload) => JsonSerializer.Serialize(payload);

    [PwshFact]
    public void Bash_call_is_logged_with_command_as_summary()
    {
        var exit = RunHook(Payload(new
        {
            session_id = "abc123",
            hook_event_name = "PreToolUse",
            tool_name = "Bash",
            tool_input = new { command = "dotnet test", description = "Run tests" },
        }));

        Assert.Equal(0, exit);
        var e = Assert.Single(LoggedEvents());
        Assert.Equal("PreToolUse", e.GetProperty("hook_event_name").GetString());
        Assert.Equal("Bash", e.GetProperty("tool_name").GetString());
        Assert.Equal("dotnet test", e.GetProperty("summary").GetString());
        Assert.Equal("abc123", e.GetProperty("session_id").GetString());
        Assert.True(DateTimeOffset.TryParse(e.GetProperty("ts").GetString(), out _));
    }

    [PwshFact]
    public void File_tools_are_summarised_by_path_even_with_huge_content()
    {
        RunHook(Payload(new
        {
            session_id = "s",
            hook_event_name = "PostToolUse",
            tool_name = "Write",
            tool_input = new { file_path = "src/Big.cs", content = new string('x', 100_000) },
            tool_response = new { success = true },
        }));

        var line = Assert.Single(File.ReadAllLines(LogFile));
        Assert.True(line.Length < 1000, $"line is {line.Length} chars");
        Assert.Equal("src/Big.cs", JsonDocument.Parse(line).RootElement.GetProperty("summary").GetString());
    }

    [PwshFact]
    public void Non_ascii_text_survives_as_utf8()
    {
        // The real bug only shows in a console with a legacy code page (e.g. chcp 850), which the test host doesn't have.
        RunHook(Payload(new { session_id = "s", hook_event_name = "UserPromptSubmit", prompt = "Umsatz für Q3 – Größe 🤖" }));

        Assert.Equal("Umsatz für Q3 – Größe 🤖", Assert.Single(LoggedEvents()).GetProperty("summary").GetString());
    }

    [PwshFact]
    public void Long_prompts_are_truncated_to_200_characters()
    {
        RunHook(Payload(new { session_id = "s", hook_event_name = "UserPromptSubmit", prompt = new string('p', 1000) }));

        var summary = Assert.Single(LoggedEvents()).GetProperty("summary").GetString()!;
        Assert.Equal(201, summary.Length);
        Assert.EndsWith("…", summary);
    }

    [PwshFact]
    public void Unknown_tools_are_summarised_as_compact_json()
    {
        RunHook(Payload(new
        {
            session_id = "s",
            hook_event_name = "PreToolUse",
            tool_name = "mcp__mini-reports__get_report_result",
            tool_input = new { reportId = 3 },
        }));

        Assert.Equal("""{"reportId":3}""", Assert.Single(LoggedEvents()).GetProperty("summary").GetString());
    }

    [PwshFact]
    public void Stop_events_are_logged_without_tool()
    {
        RunHook(Payload(new { session_id = "s", hook_event_name = "Stop", stop_hook_active = false }));

        var e = Assert.Single(LoggedEvents());
        Assert.Equal("Stop", e.GetProperty("hook_event_name").GetString());
        Assert.Equal(JsonValueKind.Null, e.GetProperty("tool_name").ValueKind);
    }

    [PwshFact]
    public void Events_are_appended()
    {
        RunHook(Payload(new { session_id = "s", hook_event_name = "Stop" }));
        RunHook(Payload(new { session_id = "s", hook_event_name = "Stop" }));

        Assert.Equal(2, File.ReadAllLines(LogFile).Length);
    }

    [PwshTheory]
    [InlineData("Bash", "Passed!  - Failed:     0, Passed:    42, Skipped:     0, Total:    42", "passed")]
    [InlineData("Bash", "Test run summary: Failed! - bin/Debug/MiniReports.Tests.dll", "failed")]
    [InlineData("Bash", "Bestanden!   : Fehler:     0, erfolgreich:    42", "passed")]
    [InlineData("Bash", "Fehler!   : Fehler:     1, erfolgreich:    41", "failed")]
    [InlineData("Bash", "Passed!  - one project\nFailed!  - other project", "failed")]
    [InlineData("PowerShell", "Passed!  - Failed:     0, Passed:    42", "passed")]
    public void Test_runs_get_their_outcome_from_the_summary_line(string tool, string stdout, string expected)
    {
        RunHook(Payload(new
        {
            session_id = "s",
            hook_event_name = "PostToolUse",
            tool_name = tool,
            tool_input = new { command = "dotnet test --nologo" },
            tool_response = new { stdout, stderr = "", interrupted = false },
        }));

        Assert.Equal(expected, Assert.Single(LoggedEvents()).GetProperty("test_outcome").GetString());
    }

    [PwshTheory]
    [InlineData("PostToolUse", "dotnet build", "Build succeeded. Passed!")]
    [InlineData("PostToolUse", "dotnet test", "error CS1002: ; expected")]
    [InlineData("PreToolUse", "dotnet test", null)]
    public void Test_outcome_is_omitted_when_not_a_finished_test_run_or_unclear(string hookEvent, string command, string? stdout)
    {
        RunHook(Payload(new
        {
            session_id = "s",
            hook_event_name = hookEvent,
            tool_name = "Bash",
            tool_input = new { command },
            tool_response = stdout is null ? null : new { stdout, stderr = "" },
        }));

        Assert.False(Assert.Single(LoggedEvents()).TryGetProperty("test_outcome", out _));
    }

    [PwshTheory]
    [InlineData("this is not json")]
    [InlineData("")]
    [InlineData("""{"hook_event_name": 42, "tool_input": "weird"}""")]
    public void Never_fails_the_agent_even_on_garbage_input(string stdin)
    {
        Assert.Equal(0, RunHook(stdin));
    }
}

/// <summary>Skips the test when PowerShell 7 is not installed.</summary>
public sealed class PwshFactAttribute : FactAttribute
{
    public PwshFactAttribute()
    {
        if (!Pwsh.IsAvailable) Skip = "pwsh (PowerShell 7) is not installed";
    }
}

public sealed class PwshTheoryAttribute : TheoryAttribute
{
    public PwshTheoryAttribute()
    {
        if (!Pwsh.IsAvailable) Skip = "pwsh (PowerShell 7) is not installed";
    }
}

internal static class Pwsh
{
    public static readonly bool IsAvailable = Check();

    private static bool Check()
    {
        try
        {
            using var p = Process.Start(new ProcessStartInfo("pwsh", ["-NoProfile", "-Command", "exit 0"])
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
            })!;
            return p.WaitForExit(TimeSpan.FromSeconds(15)) && p.ExitCode == 0;
        }
        catch (System.ComponentModel.Win32Exception)
        {
            return false;
        }
    }
}
