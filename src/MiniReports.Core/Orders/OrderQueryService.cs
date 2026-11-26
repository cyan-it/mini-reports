using Microsoft.EntityFrameworkCore;
using MiniReports.Core.Data;
using MiniReports.Core.Domain;

namespace MiniReports.Core.Orders;

public sealed record OrderRow(
    int Id, DateOnly OrderDate, string Customer, Region Region, Category Category, OrderStatus Status, decimal Amount);

public sealed record OrderQueryResult(int TotalMatching, bool Truncated, IReadOnlyList<OrderRow> Orders);

/// <summary>Raw order lookup with a hard row limit, so an AI can't pull the whole table in one call.</summary>
public class OrderQueryService(MiniReportsDbContext db)
{
    public const int DefaultLimit = 20;
    public const int MaxLimit = 50;

    public async Task<OrderQueryResult> QueryAsync(ReportFilters filters, int? limit)
    {
        var take = Math.Clamp(limit ?? DefaultLimit, 1, MaxLimit);
        var matching = db.Orders.AsNoTracking().Matching(filters);

        var total = await matching.CountAsync();
        var orders = await matching
            .OrderByDescending(o => o.OrderDate).ThenBy(o => o.Id)
            .Take(take)
            .Select(o => new OrderRow(o.Id, o.OrderDate, o.Customer.Name, o.Region, o.Category, o.Status, o.Amount))
            .ToListAsync();

        return new OrderQueryResult(total, total > orders.Count, orders);
    }
}
