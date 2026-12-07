using System.Diagnostics;
using Microsoft.Playwright;

namespace MiniReports.Autopilot;

/// <summary>The presenter pressed → during a scene: jump to the end of the scene (the "Weiter" stop).</summary>
public sealed class SkipSceneException : Exception;

/// <summary>The presenter pressed Esc or closed the window.</summary>
public sealed class ExitRequestedException : Exception;

/// <summary>
/// Drives the browser like a person would, with the effects from effects.js on top:
/// beats (caption + teleprompter + wait), stops where the presenter decides, a visible cursor before every click.
/// </summary>
public sealed class Director(IPage page, Pacing pacing, Teleprompter teleprompter, bool headless, string? screenshotDir = null)
{
    private readonly PresenterControl _control = new(TimeProvider.System);
    private volatile bool _paused;
    private volatile bool _skip;
    private volatile bool _advance;
    private volatile bool _exit;
    private int _scene = 1;
    private int _screenshots;

    public IPage Page => page;
    public Teleprompter Teleprompter => teleprompter;
    public bool ExitRequested => _exit;

    /// <summary>Called from the browser (window.autopilotKey: next, click, pause, exit) and on Ctrl+C.</summary>
    public void OnKey(string input)
    {
        switch (_control.Handle(input))
        {
            case PresenterAction.TogglePause:
                _paused = !_paused;
                _ = ShowProgressAsync();
                break;
            case PresenterAction.EndScene:
                _skip = true;
                _paused = false;
                break;
            case PresenterAction.Advance:
                _advance = true;
                break;
            case PresenterAction.Exit:
                _exit = true;
                break;
        }
    }

    /// <summary>Waits <paramref name="seconds"/> at speed 1, scaled by the speed factor; pause stops the clock.</summary>
    public Task WaitAsync(double seconds) => WaitRawAsync(pacing.Scale(TimeSpan.FromSeconds(seconds)));

    private async Task WaitRawAsync(TimeSpan wait)
    {
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < wait || _paused)
        {
            ThrowIfInterrupted();
            if (_paused)
                clock.Stop();
            else if (!clock.IsRunning)
                clock.Start();
            await Task.Delay(100);
        }
        ThrowIfInterrupted();
    }

    private void ThrowIfInterrupted()
    {
        if (_exit || page.IsClosed)
            throw new ExitRequestedException();
        if (_skip)
        {
            _skip = false;
            throw new SkipSceneException();
        }
    }

    /// <summary>Runs one scene. Failures never end the run: a German caption says what was skipped.</summary>
    public async Task PlayAsync(Scene scene, Func<Task> body)
    {
        _scene = scene.Number;
        try
        {
            await ShowProgressAsync();
            await body();
        }
        catch (SkipSceneException)
        {
            teleprompter.Status($"Szene {scene.Number} beendet (→).");
        }
        catch (Exception e) when (e is not ExitRequestedException && !page.IsClosed && !_exit)
        {
            var reason = e is TimeoutException ? "Element nicht gefunden (Timeout)" : e.Message.Split('\n')[0];
            var log = Teleprompter.LogDetails($"Szene {scene.Number}: {e}");
            teleprompter.Status($"Szene {scene.Number} übersprungen: {reason} (Details: {log})");
            await TryAsync(() => SpotlightAsync(null));
            await TryAsync(() => CaptionAsync($"Szene {scene.Number} übersprungen: {reason}", "warn"));
        }
        finally
        {
            _skip = false;
            await TryAsync(() => SpotlightAsync(null));
            await TryAsync(() => Js("ap.clearMarks(); ap.attention(null); ap.chat.close()"));
        }
    }

    /// <summary>
    /// Stops until the presenter clicks or presses →/PageDown/Enter (spec 004, US 4). Headless test runs go on after 1 s.
    /// </summary>
    public async Task StopAsync(string label)
    {
        _advance = false;
        _control.EnterStop();
        try
        {
            await Js("label => ap.gate(label)", label);
            teleprompter.ShowStop(label);
            if (screenshotDir is not null)
                await page.ScreenshotAsync(new() { Path = Path.Combine(screenshotDir, $"{Interlocked.Increment(ref _screenshots):D2}-stop.png") });
            var autoAdvanceAt = headless ? DateTime.UtcNow.AddSeconds(1) : DateTime.MaxValue;
            while (!_advance && DateTime.UtcNow < autoAdvanceAt)
            {
                if (_exit || page.IsClosed)
                    throw new ExitRequestedException();
                await Task.Delay(100);
            }
        }
        finally
        {
            _control.LeaveStop();
            _skip = false;
            teleprompter.ClearStop();
            await TryAsync(() => Js("ap.gate(null)"));
        }
    }

    private static async Task TryAsync(Func<Task> action)
    {
        try { await action(); }
        catch (Exception e) when (e is not ExitRequestedException) { /* best effort while recovering */ }
    }

    // ---- Navigation ----

    /// <summary>Full page load (the overlay is injected again by the init script).</summary>
    public async Task GoToAsync(string path)
    {
        await page.GotoAsync(path);
        await page.WaitForSelectorAsync(".projector");
        await ShowProgressAsync();
    }

    public Task ShowProgressAsync() =>
        Js("([current, titles, paused]) => ap.progress(current, titles, paused)",
            new object[] { _scene, Scenes.All.Select(s => s.Title).ToArray(), _paused });

    // ---- Beats ----

    /// <summary>Shows the beat's caption (placeholders filled with <paramref name="args"/>) and its teleprompter text.</summary>
    public async Task SayAsync(string id, params object[] args)
    {
        var beat = Script.Get(id);
        var caption = args.Length == 0 ? beat.Caption : string.Format(beat.Caption, args);
        teleprompter.Show(beat, caption);
        await CaptionAsync(caption, beat.Kind);
    }

    /// <summary>Say, then hold for the beat's length.</summary>
    public async Task BeatAsync(string id, params object[] args)
    {
        await SayAsync(id, args);
        await WaitAsync(Script.Get(id).Seconds);
    }

    // ---- Effects ----

    public Task Js(string script, object? arg = null) => page.EvaluateAsync(script, arg);

    public async Task CaptionAsync(string text, string kind = "info")
    {
        await Js("([text, kind]) => ap.caption(text, kind)", new object[] { text, kind });
        if (screenshotDir is not null)
            _ = ScreenshotLaterAsync();
    }

    /// <summary>Testing aid (--screenshots): one picture per caption, once it has slid in.</summary>
    public async Task ScreenshotLaterAsync(string? name = null)
    {
        if (screenshotDir is null)
            return;
        var file = Path.Combine(screenshotDir, $"{Interlocked.Increment(ref _screenshots):D2}-{name ?? $"scene{_scene}"}.png");
        await Task.Delay(1200);
        try { await page.ScreenshotAsync(new() { Path = file }); }
        catch (PlaywrightException) { /* page closed or navigating */ }
    }

    public Task TitleCardAsync(Scene scene, string subtitle) =>
        Js("([n, title, sub]) => ap.titleCard(n, title, sub)", new object[] { scene.Number, scene.Title, subtitle });

    public Task SpotlightAsync(ILocator? target) =>
        target is null ? Js("ap.spotlight(null)") : target.EvaluateAsync("el => ap.spotlight(el)");

    public Task PulseAsync(ILocator target) => target.EvaluateAsync("el => ap.pulse(el)");

    public async Task<bool> MarkAsync(ILocator within, string phrase) =>
        await within.EvaluateAsync<bool>("(el, phrase) => ap.mark(el, phrase)", phrase);

    /// <summary>Moves the visible cursor to the element, shows a ripple, then really clicks it.</summary>
    public async Task ClickAsync(ILocator target)
    {
        await PointAtAsync(target);
        await Js("ap.ripple()");
        await target.ClickAsync();
    }

    public async Task PointAtAsync(ILocator target)
    {
        await target.ScrollIntoViewIfNeededAsync();
        var box = await target.BoundingBoxAsync() ?? throw new TimeoutException();
        await Js("([x, y]) => ap.cursorTo(x, y)", new object[] { box.X + box.Width / 2, box.Y + box.Height / 2 });
    }

    /// <summary>Waits without the speed factor, for things outside the autopilot's control (the presenter's click).</summary>
    public Task PollAsync() => WaitRawAsync(TimeSpan.FromMilliseconds(300));
}
