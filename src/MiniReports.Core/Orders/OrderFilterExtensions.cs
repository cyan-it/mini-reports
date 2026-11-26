using MiniReports.Core.Domain;

namespace MiniReports.Core.Orders;

public static class OrderFilterExtensions
{
    /// <summary>Applies report filters in SQL. Null filter values mean "all"; dates are inclusive.</summary>
    public static IQueryable<Order> Matching(this IQueryable<Order> orders, ReportFilters filters)
    {
        if (filters.From is { } from)
            orders = orders.Where(o => o.OrderDate >= from);
        if (filters.To is { } to)
            orders = orders.Where(o => o.OrderDate <= to);
        if (filters.Region is { } region)
            orders = orders.Where(o => o.Region == region);
        if (filters.Category is { } category)
            orders = orders.Where(o => o.Category == category);
        if (filters.Status is { } status)
            orders = orders.Where(o => o.Status == status);

        return orders;
    }
}
