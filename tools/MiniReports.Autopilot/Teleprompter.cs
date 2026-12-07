namespace MiniReports.Autopilot;

/// <summary>
/// The presenter's view in the terminal (spec 004, US 5.2), on the monitor that is not shared:
/// what to say now, the caption the audience sees, the next text as a preview, and "WEITER" at a stop.
/// When the output is redirected (tests, logs) it writes plain lines instead of redrawing.
/// </summary>
public sealed class Teleprompter
{
    private static readonly string LogFile = Path.Combine(Path.GetTempPath(), "minireports-autopilot.log");

    private readonly bool _redraw = !Console.IsOutputRedirected;
    private Beat? _beat;
    private string _caption = "";
    private string? _stop;
    private string? _status;

    public void Show(Beat beat, string caption)
    {
        _beat = beat;
        _caption = caption;
        _stop = null;
        if (_redraw)
            Render();
        else
            Console.WriteLine($"[{beat.Id}] {caption}");
    }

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
        var scene = Scenes.All.FirstOrDefault(s => s.Number == _beat.Scene);
        var header = scene is null ? (_beat.Scene == 0 ? "Start" : "Abschluss") : $"Szene {scene.Number}/5 · {scene.Title}";

        Write($"══ {header} ".PadRight(width, '═'), ConsoleColor.Magenta);
        Console.WriteLine();
        Write("SAGEN:", ConsoleColor.Green);
        foreach (var line in Wrap(_beat.Say, width - 2))
            Write($"  {line}", ConsoleColor.White);
        Console.WriteLine();
        Write($"Publikum sieht: {_caption}", ConsoleColor.DarkGray);

        if (_stop is not null)
        {
            Console.WriteLine();
            Write($"▶ WEITER: Klick / → / PageDown / Enter   →  {_stop}", ConsoleColor.Yellow);
        }
        if (Script.Next(_beat) is { } next)
        {
            Console.WriteLine();
            Write("Danach:", ConsoleColor.DarkGray);
            foreach (var line in Wrap(next.Say, width - 2))
                Write($"  {line}", ConsoleColor.DarkGray);
        }
        if (_status is not null)
        {
            Console.WriteLine();
            Write(_status, ConsoleColor.Cyan);
        }
        Console.WriteLine();
        Write("Leertaste = Pause · → = Szene beenden · Esc = Ende (im Browserfenster)", ConsoleColor.DarkGray);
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
