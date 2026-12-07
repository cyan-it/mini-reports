namespace MiniReports.Autopilot;

public sealed record Scene(int Number, string Title, TimeSpan Length);

/// <summary>
/// The five scenes of the demo with their approximate length at speed 1 until the "Weiter" stop (spec 004, US 2):
/// the beats in <see cref="Script"/> plus title card, cursor moves, typing and repeated beats (red/green items).
/// </summary>
public static class Scenes
{
    public static readonly IReadOnlyList<Scene> All =
    [
        new(1, "Spec", TimeSpan.FromSeconds(40)),
        new(2, "Review", TimeSpan.FromSeconds(50)),
        new(3, "Agent Loop", TimeSpan.FromSeconds(75)),
        new(4, "KI-Entwurf", TimeSpan.FromSeconds(45)),
        new(5, "Mensch entscheidet", TimeSpan.FromSeconds(50)),
    ];
}

/// <summary>Scales every wait: speed 1.5 plays 1.5× faster, 0.5 twice as slow.</summary>
public sealed record Pacing(double Speed)
{
    public TimeSpan Scale(TimeSpan wait) => wait / Speed;
}
