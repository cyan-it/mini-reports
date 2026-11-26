using Microsoft.EntityFrameworkCore;
using MiniReports.Core.Data;
using MiniReports.Core.Domain;
using MiniReports.Core.Orders;

namespace MiniReports.Core.Reports;

/// <summary>Reading reports and computing their results. Used by both the web UI and the MCP server.</summary>
public class ReportService(MiniReportsDbContext db)
{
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
