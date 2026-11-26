namespace MiniReports.Core.Reports;

public sealed record ReportRow(string Key, int OrderCount, decimal TotalAmount);

public sealed record ReportResult(IReadOnlyList<ReportRow> Rows, int TotalOrderCount, decimal TotalAmount)
{
    public bool IsEmpty => TotalOrderCount == 0;
}
