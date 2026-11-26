using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MiniReports.Core.Data;
using MiniReports.Mcp;

var builder = Host.CreateApplicationBuilder(args);

// stdout is the MCP protocol channel: all logging goes to stderr.
builder.Logging.AddConsole(options => options.LogToStandardErrorThreshold = LogLevel.Trace);
builder.Logging.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);

var databaseFile = RepoPaths.DatabaseFile();
var webUrl = Environment.GetEnvironmentVariable("MINIREPORTS_WEB_URL") ?? McpServerSetup.DefaultWebUrl;

builder.Services.AddMiniReports(db => db.UseSqlite($"Data Source={databaseFile}"), webUrl);
builder.Services.AddMcpServer(McpServerSetup.ConfigureServer)
    .WithStdioServerTransport()
    .WithMiniReportsTools();

using (var db = MiniReportsDbContext.Open(databaseFile))
    MiniReportsDatabase.EnsureReady(db, DateOnly.FromDateTime(DateTime.Today));

await builder.Build().RunAsync();
