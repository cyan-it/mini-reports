using MiniReports.Core.Domain;

namespace MiniReports.Web;

/// <summary>UI labels in the app's language (German by default, English with MINIREPORTS_LANG=en). Plain switches.</summary>
public static class Labels
{
    private static UiText Ui(string? language) => language is null ? UiText.Current : UiText.For(language);

    public static string Status(ReportStatus status, string? language = null) => status switch
    {
        ReportStatus.Draft => Ui(language).T("Entwurf", "Draft"),
        _ => Ui(language).T("Veröffentlicht", "Published"),
    };

    public static string Creator(Creator creator, string? language = null) => creator switch
    {
        Core.Domain.Creator.Ai => Ui(language).T("KI", "AI"),
        _ => Ui(language).T("Mensch", "Human"),
    };

    public static string Grouping(Grouping grouping, string? language = null) => grouping switch
    {
        Core.Domain.Grouping.Region => "Region",
        Core.Domain.Grouping.Category => Ui(language).T("Kategorie", "Category"),
        Core.Domain.Grouping.Status => "Status",
        Core.Domain.Grouping.Month => Ui(language).T("Monat", "Month"),
        _ => Ui(language).T("Kunde", "Customer"),
    };

    public static string OrderStatus(OrderStatus status, string? language = null) => status switch
    {
        Core.Domain.OrderStatus.Open => Ui(language).T("Offen", "Open"),
        Core.Domain.OrderStatus.Completed => Ui(language).T("Abgeschlossen", "Completed"),
        _ => Ui(language).T("Storniert", "Cancelled"),
    };

    public static bool IsAiDraft(ReportDefinition report) =>
        report.CreatedBy == Core.Domain.Creator.Ai && report.Status == ReportStatus.Draft;

    /// <summary>There is no PublishedBy field: only humans can publish (web UI only), so a published report was published by a human.</summary>
    public static string? PublishedBy(ReportDefinition report, string? language = null) =>
        report.Status == ReportStatus.Published ? Ui(language).T("Mensch", "human") : null;
}
