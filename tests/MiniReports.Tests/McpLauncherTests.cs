using MiniReports.Core.Data;
using ModelContextProtocol.Client;

namespace MiniReports.Tests;

/// <summary>
/// scripts/mcp-server.ps1 runs the MCP server from a temporary copy of its build output, so a connected Claude
/// never locks src/MiniReports.Mcp/bin and `dotnet build` keeps working.
/// </summary>
public sealed class McpLauncherTests : IDisposable
{
    private static readonly string Root = RepoPaths.FindRoot(AppContext.BaseDirectory);
    private static readonly string Launcher = Path.Combine(Root, "scripts", "mcp-server.ps1");

    // The build output this test run produced (plain `dotnet test` or `dotnet test --artifacts-path .artifacts`).
    private static readonly string BuildDir = AppContext.BaseDirectory.Contains(".artifacts")
        ? Path.Combine(Root, ".artifacts", "bin", "MiniReports.Mcp", "debug")
        : Path.Combine(Root, "src", "MiniReports.Mcp", "bin", "Debug", "net11.0");

    private readonly string _dir = Directory.CreateTempSubdirectory("mcplauncher-").FullName;

    public void Dispose() => Directory.Delete(_dir, recursive: true);

    private StdioClientTransport Transport(string buildDir) => new(new StdioClientTransportOptions
    {
        Name = "mini-reports",
        Command = "pwsh",
        Arguments = ["-NoProfile", "-NonInteractive", "-File", Launcher, "-BuildDir", buildDir],
        EnvironmentVariables = new Dictionary<string, string?> { [RepoPaths.DatabaseEnvVar] = Path.Combine(_dir, "test.db") },
    });

    [PwshFact]
    public async Task Server_started_by_the_launcher_lists_its_tools_and_leaves_bin_unlocked()
    {
        await using var client = await McpClient.CreateAsync(Transport(BuildDir));

        var tools = await client.ListToolsAsync();

        Assert.Equal(["create_report_draft", "get_report_result", "list_report_definitions", "query_orders"],
            tools.Select(t => t.Name).Order());
        // While the server runs, the build output can still be overwritten.
        using (new FileStream(Path.Combine(BuildDir, "MiniReports.Core.dll"), FileMode.Open, FileAccess.ReadWrite, FileShare.None)) { }
        Assert.True(File.Exists(Path.Combine(_dir, "test.db")), "server should use MINIREPORTS_DB");
    }

    [PwshFact]
    public async Task Launcher_without_a_build_fails_with_a_clear_message()
    {
        var missing = Path.Combine(_dir, "no-build");

        var error = await Assert.ThrowsAnyAsync<Exception>(async () =>
        {
            await using var client = await McpClient.CreateAsync(Transport(missing));
        });

        Assert.Contains("dotnet build", error.ToString());
    }
}
