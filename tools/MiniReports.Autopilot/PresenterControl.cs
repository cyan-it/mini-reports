namespace MiniReports.Autopilot;

public enum PresenterAction { None, Advance, EndScene, TogglePause, Exit }

/// <summary>
/// What the presenter's input means right now (spec 004, US 4). Inputs come from effects.js:
/// "next" (→, PageDown, Enter), "click" (mouse, only caught while the autopilot waits), "pause" (Space), "exit" (Esc).
/// </summary>
public sealed class PresenterControl(TimeProvider time)
{
    /// <summary>After every advance, further presses are ignored for this long, so a double press never skips a scene.</summary>
    public static readonly TimeSpan Debounce = TimeSpan.FromSeconds(1);

    private DateTimeOffset _lastTransition = DateTimeOffset.MinValue;

    /// <summary>True while the autopilot waits for the presenter ("Weiter ▶ …").</summary>
    public bool AtStop { get; private set; }

    public void EnterStop() => Transition(atStop: true);

    public void LeaveStop() => Transition(atStop: false);

    private void Transition(bool atStop)
    {
        AtStop = atStop;
        _lastTransition = time.GetUtcNow();
    }

    public PresenterAction Handle(string input)
    {
        switch (input)
        {
            case "pause":
                return PresenterAction.TogglePause;
            case "exit":
                return PresenterAction.Exit;
            case "next" or "click":
                if (time.GetUtcNow() - _lastTransition < Debounce)
                    return PresenterAction.None;
                if (AtStop)
                    return PresenterAction.Advance;
                if (input == "click")
                    return PresenterAction.None;
                _lastTransition = time.GetUtcNow();
                return PresenterAction.EndScene;
            default:
                return PresenterAction.None;
        }
    }
}
