using System.ComponentModel;
using MiniReports.Core.Domain;
using MiniReports.Core.Orders;

namespace MiniReports.Mcp;

/// <summary>Order filters as the AI sees them. Every property is optional; leaving one out means "all".</summary>
public sealed class OrderFilters
{
    [Description("First order date to include, inclusive, as YYYY-MM-DD. Omit for no lower bound. " +
                 "Example for calendar Q3 2026: 2026-07-01.")]
    public DateOnly? From { get; init; }

    [Description("Last order date to include, inclusive, as YYYY-MM-DD. Omit for no upper bound. " +
                 "Example for calendar Q3 2026: 2026-09-30.")]
    public DateOnly? To { get; init; }

    [Description("Only orders from this sales region. Omit for all regions.")]
    public Region? Region { get; init; }

    [Description("Only orders in this product category. Omit for all categories.")]
    public Category? Category { get; init; }

    [Description("Only orders with this status. For revenue, use Completed: Open orders are not invoiced yet " +
                 "and Cancelled orders never will be. Omit for all statuses.")]
    public OrderStatus? Status { get; init; }

    public ReportFilters ToCore() => new() { From = From, To = To, Region = Region, Category = Category, Status = Status };

    public static OrderFilters FromCore(ReportFilters f) =>
        new() { From = f.From, To = f.To, Region = f.Region, Category = f.Category, Status = f.Status };
}

public sealed record ReportSummary(
    int Id,
    string Name,
    string Description,
    ReportStatus Status,
    string CreatedBy,
    Grouping Grouping,
    OrderFilters Filters,
    DateTime CreatedAtUtc,
    DateTime? PublishedAtUtc,
    string Url)
{
    public static ReportSummary From(ReportDefinition r, WebUi web) => new(
        r.Id, r.Name, r.Description, r.Status, r.CreatedBy == Creator.Ai ? "ai" : "human", r.Grouping,
        OrderFilters.FromCore(r.Filters), r.CreatedAtUtc, r.PublishedAtUtc, web.ReportUrl(r.Id));
}

public sealed record ReportList(IReadOnlyList<ReportSummary> Reports);

public sealed record ResultRow(string Group, int OrderCount, decimal TotalAmountEur);

public sealed record ReportResultResponse(ReportSummary Report, IReadOnlyList<ResultRow> Rows, int TotalOrderCount, decimal TotalAmountEur);

public sealed record OrdersResponse(int TotalMatching, int Returned, bool Truncated, string Note, IReadOnlyList<OrderRow> Orders);

public sealed record DraftCreated(int Id, string Name, ReportStatus Status, string CreatedBy, string Url, string NextStep);
