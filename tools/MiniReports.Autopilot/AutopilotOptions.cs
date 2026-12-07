using System.Globalization;

namespace MiniReports.Autopilot;

/// <summary>
/// Command line: <c>--url</c> of the running app, <c>--speed</c> factor (1.5 = 1.5× faster),
/// <c>--check</c> to only start the browser once (used by scripts/demo-check.ps1).
/// <c>--language de|en</c> for the talk language (spec 004, US 11).
/// For testing: <c>--headless</c> and <c>--screenshots &lt;dir&gt;</c> (one PNG per stop).
/// </summary>
public sealed record AutopilotOptions(Uri BaseUrl, double Speed, bool Check, bool Headless = false, string? ScreenshotDir = null, string Language = "de")
{
    public const double MinSpeed = 0.25;
    public const double MaxSpeed = 4;

    public static AutopilotOptions Parse(string[] args)
    {
        var options = new AutopilotOptions(new Uri("https://localhost:7171"), 1.0, Check: false);
        for (var i = 0; i < args.Length; i++)
        {
            options = args[i] switch
            {
                "--url" => options with { BaseUrl = new Uri(ValueAfter(args, ref i)) },
                "--speed" => options with { Speed = ParseSpeed(ValueAfter(args, ref i)) },
                "--check" => options with { Check = true },
                "--headless" => options with { Headless = true },
                "--screenshots" => options with { ScreenshotDir = ValueAfter(args, ref i) },
                "--language" => options with { Language = ParseLanguage(ValueAfter(args, ref i)) },
                var unknown => throw new ArgumentException($"Unknown argument {unknown}. Use --url <url>, --speed <factor>, --language de|en, --check, --headless, --screenshots <dir>."),
            };
        }
        return options;
    }

    private static string ValueAfter(string[] args, ref int i) =>
        ++i < args.Length ? args[i] : throw new ArgumentException($"{args[i - 1]} needs a value.");

    private static string ParseLanguage(string text) =>
        text is "de" or "en" ? text : throw new ArgumentException($"--language must be de or en (got \"{text}\").");

    private static double ParseSpeed(string text) =>
        double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var speed) && speed is >= MinSpeed and <= MaxSpeed
            ? speed
            : throw new ArgumentException($"--speed must be a number from {MinSpeed} to {MaxSpeed}, e.g. 1.5 (got \"{text}\").");
}
