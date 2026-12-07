namespace MiniReports.Autopilot;

public enum PresenterAction { None, Advance, Back, TogglePause, Exit }

/// <summary>
/// What the presenter's input means right now (spec 004, US 4, US 7, US 8). Inputs come from effects.js:
/// "next" (→, PageDown, Enter), "click" (mouse, only caught at a stop), "back" (←, PageUp), "pause" (Space), "exit" (Esc).
/// Every beat ends at a stop; input while an animation runs is ignored.
/// </summary>
public sealed class PresenterControl(TimeProvider time)
{
    /// <summary>After every step, further presses are ignored for this long, so a double press never skips a step.</summary>
    public static readonly TimeSpan Debounce = TimeSpan.FromSeconds(1);

    private DateTimeOffset _lastTransition = DateTimeOffset.MinValue;
    private bool _canGoBack;

    /// <summary>True while the autopilot waits for the presenter.</summary>
    public bool AtStop { get; private set; }

    /// <summary>Back is only allowed on slides: the demo's live state (draft, publish) can't be undone.</summary>
    public void EnterStop(bool canGoBack)
    {
        _canGoBack = canGoBack;
        AtStop = true;
    }

    public void LeaveStop()
    {
        AtStop = false;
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
            case "next" or "click" or "back":
                if (!AtStop || time.GetUtcNow() - _lastTransition < Debounce)
                    return PresenterAction.None;
                if (input == "back")
                    return _canGoBack ? PresenterAction.Back : PresenterAction.None;
                return PresenterAction.Advance;
            default:
                return PresenterAction.None;
        }
    }
}
