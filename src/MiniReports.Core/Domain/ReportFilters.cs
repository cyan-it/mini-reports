namespace MiniReports.Core.Domain;

/// <summary>Which orders a report includes. A null value means "all".</summary>
public sealed record ReportFilters
{
    public DateOnly? From { get; init; }
    public DateOnly? To { get; init; }
    public Region? Region { get; init; }
    public Category? Category { get; init; }
    public OrderStatus? Status { get; init; }
}
