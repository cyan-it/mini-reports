namespace MiniReports.Autopilot;

public enum PartKind { Slide, Demo }

/// <summary>One part of the talk: a slide or a demo scene, and when it should be over (speaker guide schedule).</summary>
public sealed record Part(string Id, Text Title, PartKind Kind, TimeSpan PlannedEnd, int? Slide = null)
{
    /// <summary>"Folie 3 · …" → ("Folie 3", "…") for title cards.</summary>
    public (string Kicker, string Name) Split(string language)
    {
        var parts = Title.In(language).Split(" · ", 2);
        return (parts[0], parts[^1]);
    }
}

/// <summary>
/// The talk "Controlling the (AI) Chaos" as one run (spec 004, US 6 and US 9): the comic title, slides 2–4, the demo,
/// slides 5–7.
/// </summary>
public static class Parts
{
    private static TimeSpan At(int minutes, int seconds) => new(0, minutes, seconds);

    public static readonly IReadOnlyList<Part> All =
    [
        new("slide1", new("Folie 1 · Titelbild", "Slide 1 · Title"), PartKind.Slide, At(0, 45), 1),
        new("slide2", new("Folie 2 · Das Chaos in Zahlen", "Slide 2 · The chaos in numbers"), PartKind.Slide, At(1, 45), 2),
        new("slide3", new("Folie 3 · Wie die Branche Kontrolle sucht", "Slide 3 · How the industry seeks control"), PartKind.Slide, At(3, 15), 3),
        new("slide4", new("Folie 4 · Vier Talks, eine App", "Slide 4 · Four talks, one app"), PartKind.Slide, At(6, 30), 4),
        new("spec", new("Demo 1 · Spec", "Demo 1 · Spec"), PartKind.Demo, At(6, 30)),
        new("review", new("Demo 2 · Review", "Demo 2 · Review"), PartKind.Demo, At(6, 30)),
        new("loop", new("Demo 3 · Agent Loop", "Demo 3 · Agent loop"), PartKind.Demo, At(6, 30)),
        new("draft", new("Demo 4 · KI-Entwurf", "Demo 4 · AI draft"), PartKind.Demo, At(6, 30)),
        new("human", new("Demo 5 · Mensch entscheidet", "Demo 5 · A human decides"), PartKind.Demo, At(6, 30)),
        new("slide5", new("Folie 5 · Wo sitzt der Mensch?", "Slide 5 · Where does the human sit?"), PartKind.Slide, At(7, 45), 5),
        new("slide6", new("Folie 6 · Was KI mit unserem Kopf macht", "Slide 6 · What AI does to our heads"), PartKind.Slide, At(9, 0), 6),
        new("slide7", new("Folie 7 · Abschluss", "Slide 7 · Closing"), PartKind.Slide, At(10, 0), 7),
    ];

    public static Part Get(string id) =>
        All.FirstOrDefault(p => p.Id == id) ?? throw new KeyNotFoundException($"No part '{id}' in the talk.");

    public static Part? After(Part part) => All.SkipWhile(p => p != part).Skip(1).FirstOrDefault();
}

/// <summary>Elapsed talk time against the plan, for the teleprompter header (US 8.4).</summary>
public static class TalkClock
{
    public static string Format(TimeSpan elapsed, Part part, string language)
    {
        var plan = language == "en" ? "plan: until" : "Plan: bis";
        var text = $"{elapsed:mm\\:ss} · {plan} {part.PlannedEnd:mm\\:ss}";
        var late = elapsed - part.PlannedEnd;
        return late > TimeSpan.Zero ? $"{text} (+{late:m\\:ss})" : text;
    }
}

/// <summary>Scales animation waits: speed 1.5 plays 1.5× faster, 0.5 twice as slow. Clicks set the pace.</summary>
public sealed record Pacing(double Speed)
{
    public TimeSpan Scale(TimeSpan wait) => wait / Speed;
}
