using Microsoft.EntityFrameworkCore;
using MiniReports.Core.Data;
using MiniReports.Core.Domain;
using MiniReports.Core.Orders;

namespace MiniReports.Core.Reports;

/// <summary>Reading reports and computing their results. Used by both the web UI and the MCP server.</summary>
public class ReportService(MiniReportsDbContext db, TimeProvider? time = null)
{
    private readonly TimeProvider _time = time ?? TimeProvider.System;

    public async Task<IReadOnlyList<ReportDefinition>> ListAsync() =>
        await db.Reports.AsNoTracking().OrderByDescending(r => r.CreatedAtUtc).ToListAsync();

    public Task<ReportDefinition?> GetAsync(int id) =>
        db.Reports.AsNoTracking().FirstOrDefaultAsync(r => r.Id == id);

    public async Task<ReportResult?> GetResultAsync(int id)
    {
        var report = await GetAsync(id);
        return report is null ? null : await RunAsync(report.Filters, report.Grouping);
    }

    public async Task<ReportResult> RunAsync(ReportFilters filters, Grouping grouping)
    {
        // Filter in SQL, aggregate in memory: SQLite can't sum decimals, and it's ~200 rows.
        var orders = await db.Orders.AsNoTracking()
            .Include(o => o.Customer)
            .Matching(filters)
            .ToListAsync();

        var rows = orders
            .GroupBy(o => KeyOf(o, grouping))
            .Select(g => new ReportRow(g.Key, g.Count(), g.Sum(o => o.Amount)));

        rows = grouping == Grouping.Month
            ? rows.OrderBy(r => r.Key, StringComparer.Ordinal)
            : rows.OrderByDescending(r => r.TotalAmount);

        return new ReportResult(rows.ToList(), orders.Count, orders.Sum(o => o.Amount));
    }

    /// <summary>
    /// The only public way to create a report. It is always a Draft created by "ai";
    /// callers cannot choose status or creator. Publishing is a separate, human-only step.
    /// </summary>
    public async Task<ReportDefinition> CreateAiDraftAsync(string name, string? description, ReportFilters filters, Grouping grouping)
    {
        name = name.Trim();
        description = description?.Trim() ?? "";
        Validate(name, description, filters, grouping);

        var report = ReportDefinition.Create(name, description, filters, grouping, Creator.Ai, _time.GetUtcNow().UtcDateTime);
        db.Reports.Add(report);
        await db.SaveChangesAsync();
        return report;
    }

    private static void Validate(string name, string description, ReportFilters filters, Grouping grouping)
    {
        if (name.Length == 0)
            throw new ReportValidationException("A report name is required.");
        if (name.Length > ReportRules.MaxNameLength)
            throw new ReportValidationException($"The name must be at most {ReportRules.MaxNameLength} characters.");
        if (description.Length > ReportRules.MaxDescriptionLength)
            throw new ReportValidationException($"The description must be at most {ReportRules.MaxDescriptionLength} characters.");
        if (filters.From > filters.To)
            throw new ReportValidationException($"The 'from' date ({filters.From:yyyy-MM-dd}) must not be after the 'to' date ({filters.To:yyyy-MM-dd}).");
        if (!Enum.IsDefined(grouping))
            throw new ReportValidationException($"Unknown grouping. Valid values: {string.Join(", ", Enum.GetNames<Grouping>())}.");
        if (filters.Region is { } region && !Enum.IsDefined(region))
            throw new ReportValidationException($"Unknown region. Valid values: {string.Join(", ", Enum.GetNames<Region>())}.");
        if (filters.Category is { } category && !Enum.IsDefined(category))
            throw new ReportValidationException($"Unknown category. Valid values: {string.Join(", ", Enum.GetNames<Category>())}.");
        if (filters.Status is { } status && !Enum.IsDefined(status))
            throw new ReportValidationException($"Unknown status. Valid values: {string.Join(", ", Enum.GetNames<OrderStatus>())}.");
    }

    private static string KeyOf(Order order, Grouping grouping) => grouping switch
    {
        Grouping.Region => order.Region.ToString(),
        Grouping.Category => order.Category.ToString(),
        Grouping.Status => order.Status.ToString(),
        Grouping.Month => order.OrderDate.ToString("yyyy-MM"),
        Grouping.Customer => order.Customer.Name,
        _ => throw new ArgumentOutOfRangeException(nameof(grouping), grouping, null),
    };
}
