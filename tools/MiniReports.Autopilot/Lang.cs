namespace MiniReports.Autopilot;

/// <summary>A text in both talk languages (spec 004, US 11). German is the default.</summary>
public sealed record Text(string De, string En)
{
    public string In(string language) => language == "en" ? En : De;
}

/// <summary>
/// The app's words the autopilot clicks or waits for. They must match MiniReports.Web's UiText; a test checks that.
/// </summary>
public sealed record AppTexts(string Publish, string ConfirmPublish, string PublishedByHuman, string BackToReports, string ReportsHeading)
{
    public static AppTexts For(string language) => language == "en"
        ? new("Publish", "Yes, publish", "published by: human", "← All reports", "Reports")
        : new("Veröffentlichen", "Ja, veröffentlichen", "veröffentlicht von: Mensch", "← Alle Berichte", "Berichte");
}
