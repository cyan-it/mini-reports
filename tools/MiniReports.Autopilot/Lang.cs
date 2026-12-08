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

/// <summary>Where the audience finds slides, spec and code (spec 004, US 13). docs/talk/links.md uses the same address.</summary>
public static class Material
{
    public const string Repo = "github.com/cyan-it/mini-reports";

    public static string LinksReminder(string language) => language == "en"
        ? "Now paste the links from docs/talk/links.md into the chat."
        : "Jetzt die Links aus docs/talk/links.md in den Chat kopieren.";
}
