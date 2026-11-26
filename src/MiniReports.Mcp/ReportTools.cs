using System.ComponentModel;
using MiniReports.Core.Domain;
using MiniReports.Core.Orders;
using MiniReports.Core.Reports;
using ModelContextProtocol;
using ModelContextProtocol.Server;

namespace MiniReports.Mcp;

/// <summary>
/// The four things an AI may do with Mini-Reports. Three only read; one creates drafts.
/// There is deliberately no tool to publish, update or delete: publishing is a human decision in the web UI,
/// and this project cannot even see the publish operation (it is internal to MiniReports.Core).
/// </summary>
[McpServerToolType]
public static class ReportTools
{
    [McpServerTool(Name = "list_report_definitions", Title = "List report definitions",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Lists every saved report definition, newest first: id, name, description, status (Draft or Published), " +
                 "who created it (human or ai), its filters and grouping, and a link to it in the web UI. " +
                 "Read-only. Use it to find a report id, or to check whether a similar report already exists before creating a draft.")]
    public static async Task<ReportList> ListReportDefinitions(ReportService reports, WebUi web)
    {
        var all = await reports.ListAsync();
        return new ReportList(all.Select(r => ReportSummary.From(r, web)).ToList());
    }

    [McpServerTool(Name = "get_report_result", Title = "Run a report",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Runs one saved report and returns its aggregated result: one row per group with the number of orders " +
                 "and the total amount in EUR, plus grand totals. Works for drafts and published reports. Read-only. " +
                 "Use list_report_definitions first if you don't know the id.")]
    public static async Task<ReportResultResponse> GetReportResult(
        ReportService reports,
        WebUi web,
        [Description("Id of the report, as returned by list_report_definitions.")] int reportId)
    {
        var report = await reports.GetAsync(reportId)
            ?? throw new McpException($"Report {reportId} not found. Call list_report_definitions to see the valid ids.");
        var result = await reports.RunAsync(report.Filters, report.Grouping);

        return new ReportResultResponse(
            ReportSummary.From(report, web),
            result.Rows.Select(r => new ResultRow(r.Key, r.OrderCount, r.TotalAmount)).ToList(),
            result.TotalOrderCount,
            result.TotalAmount);
    }

    [McpServerTool(Name = "query_orders", Title = "Look up orders",
        ReadOnly = true, Destructive = false, Idempotent = true, OpenWorld = false, UseStructuredContent = true)]
    [Description("Returns individual orders matching the filters, newest first: date, customer name, region, category, " +
                 "status and amount in EUR. Hard limit: at most 50 orders per call (default 20); the response says how many " +
                 "matched in total and whether it was truncated. Read-only. For totals, prefer a report (get_report_result) " +
                 "over adding up orders yourself.")]
    public static async Task<OrdersResponse> QueryOrders(
        OrderQueryService orders,
        [Description("Which orders to return. Omit to match all orders.")] OrderFilters? filters = null,
        [Description("Maximum number of orders to return, 1 to 50. Defaults to 20. Larger values are capped at 50.")] int? limit = null)
    {
        var result = await orders.QueryAsync((filters ?? new OrderFilters()).ToCore(), limit);
        var note = result.Truncated
            ? $"Showing {result.Orders.Count} of {result.TotalMatching} matching orders (limit {OrderQueryService.MaxLimit} per call)."
            : $"All {result.TotalMatching} matching orders.";

        return new OrdersResponse(result.TotalMatching, result.Orders.Count, result.Truncated, note, result.Orders);
    }

    [McpServerTool(Name = "create_report_draft", Title = "Create a report draft",
        ReadOnly = false, Destructive = false, Idempotent = false, OpenWorld = false, UseStructuredContent = true)]
    [Description("Creates a NEW report definition as a Draft, marked as created by ai. It does not change or overwrite " +
                 "anything existing. A draft is not visible as an official report until a human reviews and publishes it " +
                 "in the web UI; you cannot publish it yourself. Each call creates another draft, so call it once per " +
                 "requested report. One call is enough: you do not need to run or list reports first. " +
                 "Mapping a request like \"Umsatz Q3 nach Region\" / \"revenue Q3 by region\": " +
                 "Q1-Q4 without a year means the most recent such quarter that has already ended (e.g. Q3 2026 = " +
                 "from 2026-07-01 to 2026-09-30). Revenue (\"Umsatz\") means status Completed. \"nach Region\" / " +
                 "\"by region\" means grouping Region. Returns the new id and the URL the human should open.")]
    public static async Task<DraftCreated> CreateReportDraft(
        ReportService reports,
        WebUi web,
        [Description("Short report title, max 100 characters, e.g. \"Q3 2026 revenue by region\".")] string name,
        [Description("How the report should be grouped: one result row per Region, Category, Status, Month (YYYY-MM) or Customer.")]
        Grouping grouping,
        [Description("One or two sentences for the human reviewer: what the report shows and why. Max 500 characters.")]
        string? description = null,
        [Description("Which orders the report includes. Omit to include all orders.")] OrderFilters? filters = null)
    {
        try
        {
            var draft = await reports.CreateAiDraftAsync(name, description, (filters ?? new OrderFilters()).ToCore(), grouping);
            return new DraftCreated(draft.Id, draft.Name, draft.Status, "ai", web.ReportUrl(draft.Id),
                "Ask the user to open the URL, check the numbers and publish the report in the web UI if it is correct.");
        }
        catch (ReportValidationException e)
        {
            throw new McpException(e.Message);
        }
    }
}
