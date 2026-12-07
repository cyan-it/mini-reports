using System.IO.Pipelines;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MiniReports.Core.Domain;
using MiniReports.Mcp;
using ModelContextProtocol.Client;
using ModelContextProtocol.Protocol;

namespace MiniReports.Tests;

/// <summary>
/// Talks to the real MCP server over the real protocol (in-process pipes instead of stdio),
/// so these tests see exactly what Claude sees: tool names, descriptions, schemas, annotations, results.
/// </summary>
public sealed class McpToolTests : IAsyncLifetime
{
    private static readonly string[] ReadOnlyTools = ["list_report_definitions", "get_report_result", "query_orders"];

    private readonly TestDb _testDb = new();
    private IHost _host = null!;
    private McpClient _client = null!;

    public async Task InitializeAsync()
    {
        var clientToServer = new Pipe();
        var serverToClient = new Pipe();

        var builder = Host.CreateApplicationBuilder();
        builder.Services.AddMiniReports(db => db.UseSqlite(_testDb.Connection), webUrl: "https://localhost:7171");
        builder.Services.AddMcpServer(McpServerSetup.ConfigureServer)
            .WithStreamServerTransport(clientToServer.Reader.AsStream(), serverToClient.Writer.AsStream())
            .WithMiniReportsTools();
        _host = builder.Build();
        await _host.StartAsync();

        _client = await McpClient.CreateAsync(
            new StreamClientTransport(clientToServer.Writer.AsStream(), serverToClient.Reader.AsStream()));
    }

    public async Task DisposeAsync()
    {
        await _client.DisposeAsync();
        await _host.StopAsync();
        _host.Dispose();
        _testDb.Dispose();
    }

    private async Task<IList<McpClientTool>> ListToolsAsync() => await _client.ListToolsAsync();

    private async Task<(CallToolResult Result, JsonElement Json)> CallAsync(string tool, Dictionary<string, object?> args)
    {
        var result = await _client.CallToolAsync(tool, args);
        var text = result.Content.OfType<TextContentBlock>().Single().Text;
        var json = result.IsError == true ? default : JsonDocument.Parse(text).RootElement;
        return (result, json);
    }

    private static string ErrorText(CallToolResult result) =>
        string.Join(" ", result.Content.OfType<TextContentBlock>().Select(c => c.Text));

    // ---- Metadata: what the AI is allowed to do, and how well it is told ----

    [Fact]
    public async Task Server_exposes_exactly_four_tools()
    {
        var names = (await ListToolsAsync()).Select(t => t.Name).Order().ToList();

        Assert.Equal(["create_report_draft", "get_report_result", "list_report_definitions", "query_orders"], names);
    }

    [Fact]
    public async Task Autopilot_tool_list_shows_the_four_real_tools_and_no_publish_tool()
    {
        var tools = await ListToolsAsync();

        var text = Autopilot.ToolList.Describe(tools.Select(t => (t.Name, t.ProtocolTool.Annotations?.ReadOnlyHint == true)), "de");

        Assert.All(["list_report_definitions", "get_report_result", "query_orders", "create_report_draft"], name => Assert.Contains(name, text));
        Assert.Contains("4 Werkzeuge", text);
        Assert.Contains("Kein Werkzeug zum Veröffentlichen, Ändern oder Löschen.", text);
    }

    [Fact]
    public async Task There_is_no_tool_to_publish_update_or_delete()
    {
        var names = (await ListToolsAsync()).Select(t => t.Name).ToList();

        Assert.DoesNotContain(names, n => n.Contains("publish") || n.Contains("delete") || n.Contains("update") || n.Contains("remove"));
    }

    [Fact]
    public async Task Read_only_tools_are_annotated_read_only_and_non_destructive()
    {
        var tools = (await ListToolsAsync()).Where(t => ReadOnlyTools.Contains(t.Name)).ToList();

        Assert.Equal(3, tools.Count);
        Assert.All(tools, t =>
        {
            var a = t.ProtocolTool.Annotations!;
            Assert.True(a.ReadOnlyHint, $"{t.Name} ReadOnly");
            Assert.False(a.DestructiveHint, $"{t.Name} Destructive");
            Assert.True(a.IdempotentHint, $"{t.Name} Idempotent");
            Assert.False(a.OpenWorldHint, $"{t.Name} OpenWorld");
            Assert.False(string.IsNullOrWhiteSpace(a.Title));
        });
    }

    [Fact]
    public async Task Draft_tool_is_annotated_non_destructive_and_non_idempotent()
    {
        var a = (await ListToolsAsync()).Single(t => t.Name == "create_report_draft").ProtocolTool.Annotations!;

        Assert.False(a.ReadOnlyHint);
        Assert.False(a.DestructiveHint);
        Assert.False(a.IdempotentHint);
        Assert.False(a.OpenWorldHint);
    }

    [Fact]
    public async Task Every_tool_and_every_parameter_is_described()
    {
        foreach (var tool in await ListToolsAsync())
        {
            Assert.True(tool.Description.Length >= 80, $"{tool.Name} needs a richer description");
            AssertPropertiesDescribed(tool.Name, tool.ProtocolTool.InputSchema);
        }
    }

    [Fact]
    public async Task Filter_enums_list_their_valid_values_in_the_schema()
    {
        var schema = (await ListToolsAsync()).Single(t => t.Name == "query_orders").ProtocolTool.InputSchema.GetRawText();

        Assert.All(Enum.GetNames<Region>(), name => Assert.Contains($"\"{name}\"", schema));
        Assert.All(Enum.GetNames<Category>(), name => Assert.Contains($"\"{name}\"", schema));
    }

    [Fact]
    public async Task Draft_tool_description_says_a_human_publishes()
    {
        var description = (await ListToolsAsync()).Single(t => t.Name == "create_report_draft").Description;

        Assert.Contains("draft", description, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("human", description, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Draft_tool_description_explains_quarters_revenue_and_one_call()
    {
        // The live demo prompt is "Erstelle einen Bericht: Umsatz Q3 nach Region". The model must get this right in one call.
        var description = (await ListToolsAsync()).Single(t => t.Name == "create_report_draft").Description!;

        Assert.Contains("Q1-Q4 without a year means the most recent such quarter that has already ended", description);
        Assert.Contains("Revenue (\"Umsatz\") means status Completed", description);
        Assert.Contains("One call is enough", description);
    }

    private static void AssertPropertiesDescribed(string tool, JsonElement schema)
    {
        if (!schema.TryGetProperty("properties", out var properties))
            return;

        foreach (var property in properties.EnumerateObject())
        {
            Assert.True(property.Value.TryGetProperty("description", out var d) && d.GetString()!.Length > 10,
                $"{tool}.{property.Name} has no description");
            AssertPropertiesDescribed(tool, property.Value);
        }
    }

    // ---- Behaviour ----

    [Fact]
    public async Task List_returns_seeded_reports_with_status_and_creator()
    {
        var (_, json) = await CallAsync("list_report_definitions", []);

        var reports = json.GetProperty("reports").EnumerateArray().ToList();
        Assert.Equal(4, reports.Count);
        Assert.All(reports, r => Assert.Equal("human", r.GetProperty("createdBy").GetString()));
        Assert.Contains(reports, r => r.GetProperty("status").GetString() == "Draft");
    }

    [Fact]
    public async Task Get_report_result_returns_rows_and_totals()
    {
        var (_, json) = await CallAsync("get_report_result", new() { ["reportId"] = 1 });

        Assert.Equal("Revenue by region", json.GetProperty("report").GetProperty("name").GetString());
        Assert.Equal(4, json.GetProperty("rows").GetArrayLength());
        Assert.True(json.GetProperty("totalAmountEur").GetDecimal() > 0);
    }

    [Fact]
    public async Task Get_report_result_for_unknown_id_is_an_error()
    {
        var (result, _) = await CallAsync("get_report_result", new() { ["reportId"] = 999 });

        Assert.True(result.IsError);
        Assert.Contains("999", ErrorText(result));
        Assert.Contains("not found", ErrorText(result), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Query_orders_is_capped_at_fifty_rows()
    {
        var (_, json) = await CallAsync("query_orders", new() { ["limit"] = 1000 });

        Assert.Equal(50, json.GetProperty("returned").GetInt32());
        Assert.Equal(200, json.GetProperty("totalMatching").GetInt32());
        Assert.True(json.GetProperty("truncated").GetBoolean());
    }

    [Fact]
    public async Task Query_orders_applies_filters()
    {
        var (_, json) = await CallAsync("query_orders", new()
        {
            ["filters"] = new { region = "North", category = "Software", from = "2026-07-01", to = "2026-09-30" },
        });

        Assert.All(json.GetProperty("orders").EnumerateArray(), o =>
        {
            Assert.Equal("North", o.GetProperty("region").GetString());
            Assert.Equal("Software", o.GetProperty("category").GetString());
        });
    }

    [Fact]
    public async Task Create_report_draft_stores_a_draft_by_ai()
    {
        var (result, json) = await CallAsync("create_report_draft", new()
        {
            ["name"] = "Q3 revenue by region",
            ["description"] = "Completed order revenue for July to September, per region.",
            ["filters"] = new { from = "2026-07-01", to = "2026-09-30", status = "Completed" },
            ["grouping"] = "Region",
        });

        Assert.NotEqual(true, result.IsError);
        var id = json.GetProperty("id").GetInt32();
        Assert.Equal("Draft", json.GetProperty("status").GetString());
        Assert.Equal("ai", json.GetProperty("createdBy").GetString());
        Assert.Equal($"https://localhost:7171/reports/{id}", json.GetProperty("url").GetString());

        using var db = _testDb.CreateContext();
        var stored = db.Reports.Single(r => r.Id == id);
        Assert.Equal(ReportStatus.Draft, stored.Status);
        Assert.Equal(Creator.Ai, stored.CreatedBy);
        Assert.Equal(new DateOnly(2026, 7, 1), stored.Filters.From);
        Assert.Equal(OrderStatus.Completed, stored.Filters.Status);
    }

    [Fact]
    public async Task Q3_revenue_by_region_draft_covers_only_completed_q3_orders()
    {
        var (_, created) = await CallAsync("create_report_draft", new()
        {
            ["name"] = "Umsatz Q3 2026 nach Region",
            ["filters"] = new { from = "2026-07-01", to = "2026-09-30", status = "Completed" },
            ["grouping"] = "Region",
        });

        var (_, result) = await CallAsync("get_report_result", new() { ["reportId"] = created.GetProperty("id").GetInt32() });

        using var db = _testDb.CreateContext();
        var expected = db.Orders
            .Where(o => o.Status == OrderStatus.Completed && o.OrderDate >= new DateOnly(2026, 7, 1) && o.OrderDate <= new DateOnly(2026, 9, 30))
            .AsEnumerable()
            .GroupBy(o => o.Region.ToString())
            .ToDictionary(g => g.Key, g => g.Sum(o => o.Amount));
        var rows = result.GetProperty("rows").EnumerateArray()
            .ToDictionary(r => r.GetProperty("group").GetString()!, r => r.GetProperty("totalAmountEur").GetDecimal());
        Assert.Equal(expected.OrderBy(e => e.Key), rows.OrderBy(r => r.Key));
        Assert.Equal(4, rows.Count);
    }

    [Fact]
    public async Task Autopilot_draft_request_stores_completed_q3_revenue_by_region_as_ai_draft()
    {
        var (result, json) = await CallAsync("create_report_draft", Autopilot.DraftRequest.Arguments(new DateOnly(2026, 12, 7)));

        Assert.NotEqual(true, result.IsError);
        using var db = _testDb.CreateContext();
        var stored = db.Reports.Single(r => r.Id == json.GetProperty("id").GetInt32());
        Assert.Equal(ReportStatus.Draft, stored.Status);
        Assert.Equal(Creator.Ai, stored.CreatedBy);
        Assert.Equal(Grouping.Region, stored.Grouping);
        Assert.Equal(new DateOnly(2026, 7, 1), stored.Filters.From);
        Assert.Equal(new DateOnly(2026, 9, 30), stored.Filters.To);
        Assert.Equal(OrderStatus.Completed, stored.Filters.Status);
        Assert.Null(stored.Filters.Region);
        Assert.Null(stored.Filters.Category);
    }

    [Fact]
    public async Task Create_report_draft_with_reversed_dates_is_an_error_and_stores_nothing()
    {
        var (result, _) = await CallAsync("create_report_draft", new()
        {
            ["name"] = "Broken",
            ["filters"] = new { from = "2026-09-30", to = "2026-07-01" },
            ["grouping"] = "Region",
        });

        Assert.True(result.IsError);
        Assert.Contains("'from' date", ErrorText(result));
        using var db = _testDb.CreateContext();
        Assert.DoesNotContain(db.Reports, r => r.CreatedBy == Creator.Ai);
    }

    [Fact]
    public async Task Create_report_draft_with_unknown_region_explains_the_valid_values()
    {
        var (result, _) = await CallAsync("create_report_draft", new()
        {
            ["name"] = "Atlantis revenue",
            ["filters"] = new { region = "Atlantis" },
            ["grouping"] = "Region",
        });

        // The AI must learn what was wrong and what is allowed, not just "an error occurred".
        Assert.True(result.IsError);
        Assert.Contains("Atlantis", ErrorText(result));
        Assert.Contains("North, South, East, West", ErrorText(result));
    }
}
