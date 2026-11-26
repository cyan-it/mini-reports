using System.Diagnostics;
using MiniReports.Core.Data;

namespace MiniReports.Tests;

/// <summary>Runs scripts/demo-reset.ps1 against a fake repo folder.</summary>
public sealed class DemoResetScriptTests : IDisposable
{
    private static readonly string Script =
        Path.Combine(RepoPaths.FindRoot(AppContext.BaseDirectory), "scripts", "demo-reset.ps1");

    private readonly string _root = Directory.CreateTempSubdirectory("demoreset-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    private string PathOf(string relative) => Path.Combine(_root, relative);

    private void Write(string relative, string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(PathOf(relative))!);
        File.WriteAllText(PathOf(relative), content);
    }

    private (int ExitCode, string Output) RunReset()
    {
        var start = new ProcessStartInfo("pwsh", ["-NoProfile", "-NonInteractive", "-File", Script, "-RepoRoot", _root])
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
        };
        start.Environment.Remove(RepoPaths.DatabaseEnvVar);
        using var process = Process.Start(start)!;
        var output = process.StandardOutput.ReadToEnd() + process.StandardError.ReadToEnd();
        Assert.True(process.WaitForExit(TimeSpan.FromSeconds(30)), "reset took too long");
        return (process.ExitCode, output);
    }

    [PwshFact]
    public void Deletes_the_database_clears_the_live_log_and_keeps_the_recorded_run()
    {
        Write("data/minireports.db", "db");
        Write("data/minireports.db-wal", "wal");
        Write("data/minireports.db-shm", "shm");
        Write(".agent-log/events.jsonl", "{\"a\":1}\n");
        Write("demo/recorded-run.jsonl", "{\"recorded\":1}\n");

        var (exit, output) = RunReset();

        Assert.Equal(0, exit);
        Assert.False(File.Exists(PathOf("data/minireports.db")), output);
        Assert.False(File.Exists(PathOf("data/minireports.db-wal")));
        Assert.False(File.Exists(PathOf("data/minireports.db-shm")));
        Assert.Equal("", File.ReadAllText(PathOf(".agent-log/events.jsonl")));
        Assert.Equal("{\"recorded\":1}\n", File.ReadAllText(PathOf("demo/recorded-run.jsonl")));
    }

    [PwshFact]
    public void Works_on_a_fresh_clone_without_database_or_log()
    {
        var (exit, _) = RunReset();

        Assert.Equal(0, exit);
        Assert.Equal("", File.ReadAllText(PathOf(".agent-log/events.jsonl")));
    }

    [PwshFact]
    public void Locked_database_fails_with_a_hint_to_stop_the_app()
    {
        Write("data/minireports.db", "db");
        using var locked = new FileStream(PathOf("data/minireports.db"), FileMode.Open, FileAccess.Read, FileShare.None);

        var (exit, output) = RunReset();

        Assert.NotEqual(0, exit);
        Assert.Contains("Web-App und MCP-Server beenden", output);
    }
}
