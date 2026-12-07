namespace MiniReports.Web;

/// <summary>
/// UI language of the app (spec 004, US 11.4): German by default, English when <c>MINIREPORTS_LANG=en</c>.
/// Set once at start-up; pages write <c>@Ui.T("Berichte", "Reports")</c>. The words the talk autopilot clicks or
/// waits for are named properties, so a test can check that both sides use the same text.
/// </summary>
public sealed class UiText(string language)
{
    public const string SettingName = "MINIREPORTS_LANG";

    /// <summary>The language of this app instance.</summary>
    public static UiText Current { get; private set; } = new("de");

    public static void Configure(string? setting) => Current = new UiText(Normalize(setting));

    public static string Normalize(string? setting) =>
        string.Equals(setting?.Trim(), "en", StringComparison.OrdinalIgnoreCase) ? "en" : "de";

    public static UiText For(string language) => new(Normalize(language));

    public string Language { get; } = language;

    public string T(string de, string en) => Language == "en" ? en : de;

    public string Publish => T("Veröffentlichen", "Publish");
    public string ConfirmPublish => T("Ja, veröffentlichen", "Yes, publish");
    public string PublishedBy => T("veröffentlicht von", "published by");
    public string BackToReports => T("← Alle Berichte", "← All reports");
}

/// <summary>Short form for razor pages: <c>@Ui.T("Berichte", "Reports")</c>.</summary>
public static class Ui
{
    public static string T(string de, string en) => UiText.Current.T(de, en);
    public static UiText Text => UiText.Current;
}
