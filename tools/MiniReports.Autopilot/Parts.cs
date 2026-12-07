namespace MiniReports.Autopilot;

public enum PartKind { Start, Slide, Demo }

/// <summary>One part of the talk: a slide or a demo scene, and when it should be over (speaker guide schedule).</summary>
public sealed record Part(string Id, string Title, PartKind Kind, TimeSpan PlannedEnd, int? Slide = null);

/// <summary>The talk "Controlling the (AI) Chaos" as one run (spec 004, US 6): slides 1–4, the demo, slides 5–7.</summary>
public static class Parts
{
    private static TimeSpan At(int minutes, int seconds) => new(0, minutes, seconds);

    public static readonly IReadOnlyList<Part> All =
    [
        new("start", "Start", PartKind.Start, At(0, 0)),
        new("slide1", "Folie 1 · Titelbild", PartKind.Slide, At(0, 45), 1),
        new("slide2", "Folie 2 · Das Chaos in Zahlen", PartKind.Slide, At(1, 45), 2),
        new("slide3", "Folie 3 · Wie die Branche Kontrolle sucht", PartKind.Slide, At(3, 15), 3),
        new("slide4", "Folie 4 · Vier Talks, eine App", PartKind.Slide, At(6, 30), 4),
        new("spec", "Demo 1 · Spec", PartKind.Demo, At(6, 30)),
        new("review", "Demo 2 · Review", PartKind.Demo, At(6, 30)),
        new("loop", "Demo 3 · Agent Loop", PartKind.Demo, At(6, 30)),
        new("draft", "Demo 4 · KI-Entwurf", PartKind.Demo, At(6, 30)),
        new("human", "Demo 5 · Mensch entscheidet", PartKind.Demo, At(6, 30)),
        new("slide5", "Folie 5 · Wo sitzt der Mensch?", PartKind.Slide, At(7, 45), 5),
        new("slide6", "Folie 6 · Was KI mit unserem Kopf macht", PartKind.Slide, At(9, 0), 6),
        new("slide7", "Folie 7 · Abschluss", PartKind.Slide, At(10, 0), 7),
    ];

    public static Part Get(string id) =>
        All.FirstOrDefault(p => p.Id == id) ?? throw new KeyNotFoundException($"No part '{id}' in the talk.");

    public static Part? After(Part part) => All.SkipWhile(p => p != part).Skip(1).FirstOrDefault();
}

/// <summary>Elapsed talk time against the plan, for the teleprompter header (US 8.4).</summary>
public static class TalkClock
{
    public static string Format(TimeSpan elapsed, Part part)
    {
        var text = $"{elapsed:mm\\:ss} · Plan: bis {part.PlannedEnd:mm\\:ss}";
        var late = elapsed - part.PlannedEnd;
        return late > TimeSpan.Zero ? $"{text} (+{late:m\\:ss})" : text;
    }
}

/// <summary>Scales animation waits: speed 1.5 plays 1.5× faster, 0.5 twice as slow. Clicks set the pace.</summary>
public sealed record Pacing(double Speed)
{
    public TimeSpan Scale(TimeSpan wait) => wait / Speed;
}
