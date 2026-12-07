namespace MiniReports.Autopilot;

/// <summary>
/// The presenter's view in the terminal (spec 004, US 5.2), on the monitor that is not shared:
/// what to say now, the caption the audience sees, the next text as a preview, and "WEITER" at a stop.
/// When the output is redirected (tests, logs) it writes plain lines instead of redrawing.
/// </summary>
public sealed class Teleprompter(string language)
{
    private static readonly string LogFile = Path.Combine(Path.GetTempPath(), "minireports-autopilot.log");

    private readonly bool _redraw = !Console.IsOutputRedirected;
    private Beat? _beat;
    private string _caption = "";
    private string _clock = "";
    private string? _stop;
    private string? _status;

    public void Show(Beat beat, string caption, string clock)
    {
        _beat = beat;
        _caption = caption;
        _clock = clock;
        _stop = null;
        if (_redraw)
            Render();
        else
            Console.WriteLine($"[{beat.Id}] {caption}");
    }

    /// <summary>Only the presenter sees where the next click leads (spec 004, US 10: the audience sees just the dot).</summary>
    public void ShowStop(string label)
    {
        _stop = label;
        if (_redraw)
            Render();
        else
            Console.WriteLine($"[Stopp] Weiter ▶ {label}");
    }

    public void ClearStop() => _stop = null;

    /// <summary>A short line under the text (draft created, waiting for the click, scene skipped).</summary>
    public void Status(string text)
    {
        _status = text;
        if (_redraw)
            Render();
        else
            Console.WriteLine(text);
    }

    /// <summary>Details that would clutter the teleprompter go to a log file in %TEMP%.</summary>
    public static string LogDetails(string text)
    {
        File.AppendAllText(LogFile, $"{DateTime.Now:HH:mm:ss} {text}{Environment.NewLine}");
        return LogFile;
    }

    private void Render()
    {
        if (_beat is null)
            return;
        Console.Clear();
        var width = Math.Clamp(Console.WindowWidth - 4, 40, 100);
        var en = language == "en";
        var part = Parts.Get(_beat.Part);
        var step = _beat.Step is { } n ? $" · {(en ? "step" : "Schritt")} {n}/{Script.OfPart(part.Id).Count}" : "";

        Write($"══ {part.Title.In(language)}{step} ".PadRight(width - 28, '═') + $" ⏱ {_clock}", ConsoleColor.Magenta);
        Console.WriteLine();
        Write(en ? "SAY:" : "SAGEN:", ConsoleColor.Green);
        foreach (var line in Wrap(_beat.Say.In(language), width - 2))
            Write($"  {line}", ConsoleColor.White);
        Console.WriteLine();
        var shows = part.Kind == PartKind.Slide ? (en ? "Slide shows" : "Folie zeigt") : (en ? "Audience sees" : "Publikum sieht");
        Write($"{shows}: {_caption}", ConsoleColor.DarkGray);

        if (_stop is not null)
        {
            Console.WriteLine();
            Write($"▶ {(en ? "NEXT" : "WEITER")}: {(en ? "click" : "Klick")} / → / PageDown / Enter   →  {_stop}", ConsoleColor.Yellow);
        }
        if (Script.Next(_beat) is { } next)
        {
            Console.WriteLine();
            Write(en ? "Next:" : "Danach:", ConsoleColor.DarkGray);
            foreach (var line in Wrap(next.Say.In(language), width - 2))
                Write($"  {line}", ConsoleColor.DarkGray);
        }
        if (_status is not null)
        {
            Console.WriteLine();
            Write(_status, ConsoleColor.Cyan);
        }
        Console.WriteLine();
        Write(en
            ? "Click / → = next · ← = back (slides only) · Space = pause · Esc = end (in the browser window)"
            : "Klick / → = weiter · ← = zurück (nur Folien) · Leertaste = Pause · Esc = Ende (im Browserfenster)", ConsoleColor.DarkGray);
    }

    private static void Write(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    private static IEnumerable<string> Wrap(string text, int width)
    {
        var line = "";
        foreach (var word in text.Split(' '))
        {
            if (line.Length > 0 && line.Length + word.Length + 1 > width)
            {
                yield return line;
                line = "";
            }
            line = line.Length == 0 ? word : $"{line} {word}";
        }
        if (line.Length > 0)
            yield return line;
    }
}
