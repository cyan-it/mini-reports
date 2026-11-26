using MiniReports.Core.Domain;

namespace MiniReports.Web;

/// <summary>German UI labels. Plain switches; the app has one language.</summary>
public static class Labels
{
    public static string Status(ReportStatus status) => status switch
    {
        ReportStatus.Draft => "Entwurf",
        _ => "Veröffentlicht",
    };

    public static string Creator(Creator creator) => creator switch
    {
        Core.Domain.Creator.Ai => "KI",
        _ => "Mensch",
    };

    public static string Grouping(Grouping grouping) => grouping switch
    {
        Core.Domain.Grouping.Region => "Region",
        Core.Domain.Grouping.Category => "Kategorie",
        Core.Domain.Grouping.Status => "Status",
        Core.Domain.Grouping.Month => "Monat",
        _ => "Kunde",
    };

    public static string OrderStatus(OrderStatus status) => status switch
    {
        Core.Domain.OrderStatus.Open => "Offen",
        Core.Domain.OrderStatus.Completed => "Abgeschlossen",
        _ => "Storniert",
    };

    public static bool IsAiDraft(ReportDefinition report) =>
        report.CreatedBy == Core.Domain.Creator.Ai && report.Status == ReportStatus.Draft;

    /// <summary>There is no PublishedBy field: only humans can publish (web UI only), so a published report was published by a human.</summary>
    public static string? PublishedBy(ReportDefinition report) =>
        report.Status == ReportStatus.Published ? "Mensch" : null;
}
