using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using MiniReports.Core.Data;
using MiniReports.Core.Orders;
using MiniReports.Core.Reports;
using ModelContextProtocol;
using ModelContextProtocol.Protocol;
using ModelContextProtocol.Server;

namespace MiniReports.Mcp;

/// <summary>Base URL of the Mini-Reports web UI, used to link drafts for human review.</summary>
public sealed record WebUi(string BaseUrl)
{
    public string ReportUrl(int id) => $"{BaseUrl.TrimEnd('/')}/reports/{id}";
}

/// <summary>Service and server setup shared by Program.cs and the tests.</summary>
public static class McpServerSetup
{
    public const string DefaultWebUrl = "https://localhost:7171";

    /// <summary>Enums travel as names ("North"), so the schema lists the valid values.</summary>
    public static readonly JsonSerializerOptions JsonOptions = CreateJsonOptions();

    public static IServiceCollection AddMiniReports(
        this IServiceCollection services, Action<DbContextOptionsBuilder> configureDb, string webUrl)
    {
        services.AddDbContext<MiniReportsDbContext>(configureDb);
        services.AddScoped<ReportService>();
        services.AddScoped<OrderQueryService>();
        services.AddSingleton(new WebUi(webUrl));
        return services;
    }

    public static IMcpServerBuilder WithMiniReportsTools(this IMcpServerBuilder builder) =>
        builder
            .WithTools([typeof(ReportTools)], JsonOptions)
            .WithRequestFilters(filters => filters.AddCallToolFilter(EnumArgumentFilter.Apply));

    public static void ConfigureServer(McpServerOptions options)
    {
        options.ServerInfo = new Implementation { Name = "mini-reports", Title = "Mini-Reports", Version = "1.0.0" };
        options.ServerInstructions =
            "Mini-Reports holds fake sales orders (last 12 months) and saved report definitions. " +
            "You can read reports, run them, look at individual orders, and create NEW reports as drafts. " +
            "You cannot publish, change or delete reports: a human reviews every draft and publishes it in the web UI. " +
            "When you create a draft, give the user the returned URL so they can review it.";
    }

    private static JsonSerializerOptions CreateJsonOptions()
    {
        var options = new JsonSerializerOptions(McpJsonUtilities.DefaultOptions);
        options.Converters.Add(new JsonStringEnumConverter());
        options.MakeReadOnly(populateMissingResolver: true);
        return options;
    }
}
