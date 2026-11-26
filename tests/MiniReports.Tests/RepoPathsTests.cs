using MiniReports.Core.Data;

namespace MiniReports.Tests;

public sealed class RepoPathsTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("minireports-").FullName;

    public void Dispose() => Directory.Delete(_root, recursive: true);

    [Fact]
    public void Finds_repo_root_by_walking_up_to_the_solution_file()
    {
        File.WriteAllText(Path.Combine(_root, "MiniReports.slnx"), "<Solution />");
        var deep = Directory.CreateDirectory(Path.Combine(_root, "src", "App", "bin", "Debug")).FullName;

        Assert.Equal(_root, RepoPaths.FindRoot(deep));
        Assert.Equal(Path.Combine(_root, "data", "minireports.db"), RepoPaths.DatabaseFile(envOverride: null, deep));
        Assert.Equal(Path.Combine(_root, ".agent-log", "events.jsonl"), RepoPaths.AgentLogFile(deep));
        Assert.Equal(Path.Combine(_root, "demo", "recorded-run.jsonl"), RepoPaths.RecordedRunFile(deep));
    }

    [Fact]
    public void Falls_back_to_start_directory_when_no_solution_is_found()
    {
        Assert.Equal(_root, RepoPaths.FindRoot(_root));
    }

    [Fact]
    public void Environment_override_wins()
    {
        var custom = Path.Combine(_root, "custom.db");

        Assert.Equal(custom, RepoPaths.DatabaseFile(envOverride: custom, _root));
    }
}
