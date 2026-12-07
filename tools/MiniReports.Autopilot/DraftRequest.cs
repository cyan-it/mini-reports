namespace MiniReports.Autopilot;

public sealed record DraftFilters(string From, string To, string Status);

/// <summary>
/// Scene 4: the autopilot plays Claude and sends the <c>create_report_draft</c> call that the live prompt
/// "Erstelle einen Bericht: Umsatz Q3 nach Region" leads to (same rules as the tool description, spec 003 US 5).
/// </summary>
public static class DraftRequest
{
    public static string Prompt(string language) => language == "en"
        ? "Create a report: revenue Q3 by region"
        : "Erstelle einen Bericht: Umsatz Q3 nach Region";

    /// <summary>"Q3" without a year: the most recent Q3 that has already ended.</summary>
    public static (DateOnly From, DateOnly To) MostRecentEndedQ3(DateOnly today)
    {
        var year = today > new DateOnly(today.Year, 9, 30) ? today.Year : today.Year - 1;
        return (new DateOnly(year, 7, 1), new DateOnly(year, 9, 30));
    }

    /// <summary>Revenue ("Umsatz") means status Completed; "nach Region" means grouping Region.</summary>
    public static Dictionary<string, object?> Arguments(DateOnly today, string language = "de")
    {
        var (from, to) = MostRecentEndedQ3(today);
        var en = language == "en";
        return new()
        {
            ["name"] = en ? $"Revenue Q3 {from.Year} by region" : $"Umsatz Q3 {from.Year} nach Region",
            ["description"] = en
                ? $"Revenue of completed orders from July to September {from.Year}, per region."
                : $"Umsatz der abgeschlossenen Bestellungen von Juli bis September {from.Year}, je Region.",
            ["filters"] = new DraftFilters(from.ToString("yyyy-MM-dd"), to.ToString("yyyy-MM-dd"), "Completed"),
            ["grouping"] = "Region",
        };
    }
}

public static class Selectors
{
    /// <summary>The list row of exactly this report (exact href match, so 5 never matches 15).</summary>
    public static string ReportRow(int id) => $"tr:has(a[href=\"reports/{id}\"])";
}
