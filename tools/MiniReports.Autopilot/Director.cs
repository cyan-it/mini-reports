using System.Diagnostics;
using Microsoft.Playwright;

namespace MiniReports.Autopilot;

/// <summary>The presenter pressed Esc or closed the window.</summary>
public sealed class ExitRequestedException : Exception;

/// <summary>
/// Drives the browser like a person would, with the effects from effects.js and the slides from slides.js on top.
/// Every beat ends at a stop: the presenter clicks (or presses →/PageDown/Enter) to go on, ← goes back on slides.
/// </summary>
public sealed class Director(IPage page, Pacing pacing, Teleprompter teleprompter, bool headless, string language, string? screenshotDir = null)
{
    private readonly PresenterControl _control = new(TimeProvider.System);
    private readonly Stopwatch _talkClock = new();
    private volatile bool _paused;
    private volatile bool _exit;
    private volatile int _decision; // 0 none, 1 advance, 2 back
    private Part _part = Parts.All[0];

    public string Language => language;
    public AppTexts App { get; } = AppTexts.For(language);
    private int _screenshots;

    public IPage Page => page;
    public Teleprompter Teleprompter => teleprompter;
    public bool ExitRequested => _exit;
    public bool Headless => headless;

    /// <summary>Called from the browser (window.autopilotKey: next, click, back, pause, exit) and on Ctrl+C.</summary>
    public void OnKey(string input)
    {
        switch (_control.Handle(input))
        {
            case PresenterAction.TogglePause:
                _paused = !_paused;
                _ = ShowProgressAsync();
                break;
            case PresenterAction.Advance:
                _decision = 1;
                break;
            case PresenterAction.Back:
                _decision = 2;
                break;
            case PresenterAction.Exit:
                _exit = true;
                break;
        }
    }

    public void StartTalkClock() => _talkClock.Start();

    private string Clock() => TalkClock.Format(_talkClock.Elapsed, _part, language);

    /// <summary>Waits for an animation (scaled by the speed factor); pause stops the clock.</summary>
    public async Task WaitAsync(double seconds)
    {
        var wait = pacing.Scale(TimeSpan.FromSeconds(seconds));
        var clock = Stopwatch.StartNew();
        while (clock.Elapsed < wait || _paused)
        {
            ThrowIfExit();
            if (_paused)
                clock.Stop();
            else if (!clock.IsRunning)
                clock.Start();
            await Task.Delay(100);
        }
        ThrowIfExit();
    }

    private void ThrowIfExit()
    {
        if (_exit || page.IsClosed)
            throw new ExitRequestedException();
    }

    /// <summary>Runs one demo part. Failures never end the run: a German caption says what was skipped.</summary>
    public async Task PlayAsync(Part part, Func<Task> body)
    {
        _part = part;
        try
        {
            await ShowProgressAsync();
            await body();
        }
        catch (Exception e) when (e is not ExitRequestedException && !page.IsClosed && !_exit)
        {
            var reason = e is TimeoutException ? (language == "en" ? "element not found (timeout)" : "Element nicht gefunden (Timeout)") : e.Message.Split('\n')[0];
            var skipped = $"{part.Title.In(language)} {(language == "en" ? "skipped" : "übersprungen")}: {reason}";
            var log = Teleprompter.LogDetails($"{part.Id}: {e}");
            teleprompter.Status($"{skipped} (Details: {log})");
            await TryAsync(() => SpotlightAsync(null));
            await TryAsync(() => CaptionAsync(skipped, "warn"));
            await StopAsync(NextPartLabel(part), canGoBack: false);
        }
        finally
        {
            await TryAsync(() => SpotlightAsync(null));
            await TryAsync(() => Js("ap.clearMarks(); ap.attention(null); ap.chat.close()"));
        }
    }

    public string? NextPartLabel(Part part) => Parts.After(part)?.Title.In(language);

    /// <summary>
    /// Stops until the presenter decides (spec 004, US 7). The audience only sees a quiet pulsing dot (US 10); the label
    /// (the next part) goes to the teleprompter only. Returns Advance or Back. Headless test runs go on after 0.4 s.
    /// </summary>
    public async Task<PresenterAction> StopAsync(string? label, bool canGoBack)
    {
        _decision = 0;
        _control.EnterStop(canGoBack);
        try
        {
            await Js("ap.gate(true)");
            if (label is not null)
                teleprompter.ShowStop(label);
            if (screenshotDir is not null)
            {
                await Task.Delay(900);
                await page.ScreenshotAsync(new() { Path = Path.Combine(screenshotDir, $"{Interlocked.Increment(ref _screenshots):D3}-{_part.Id}.png") });
            }
            var autoAdvanceAt = headless ? DateTime.UtcNow.AddSeconds(0.4) : DateTime.MaxValue;
            while (_decision == 0 && DateTime.UtcNow < autoAdvanceAt)
            {
                ThrowIfExit();
                await Task.Delay(50);
            }
            return _decision == 2 ? PresenterAction.Back : PresenterAction.Advance;
        }
        finally
        {
            _control.LeaveStop();
            teleprompter.ClearStop();
            await TryAsync(() => Js("ap.gate(false)"));
        }
    }

    private static async Task TryAsync(Func<Task> action)
    {
        try { await action(); }
        catch (Exception e) when (e is not ExitRequestedException) { /* best effort while recovering */ }
    }

    // ---- Navigation ----

    /// <summary>Full page load (overlay and slides are injected again by the init script).</summary>
    public async Task GoToAsync(string path)
    {
        await page.GotoAsync(path);
        await page.WaitForSelectorAsync(".projector");
        await ShowProgressAsync();
    }

    /// <summary>The pill bottom left only shows during the demo.</summary>
    public Task ShowProgressAsync()
    {
        var demo = Parts.All.Where(p => p.Kind == PartKind.Demo).ToList();
        var index = demo.IndexOf(_part);
        return index < 0
            ? Js("ap.progress(null)")
            : Js("([current, titles, paused]) => ap.progress(current, titles, paused)",
                new object[] { index + 1, demo.Select(p => p.Split(language).Name).ToArray(), _paused });
    }

    // ---- Beats ----

    /// <summary>
    /// Shows the beat: caption bar (demo only; slides speak for themselves) and teleprompter text.
    /// Placeholders in the caption are filled with <paramref name="args"/>.
    /// </summary>
    public async Task SayAsync(string id, params object[] args)
    {
        var beat = Script.Get(id);
        _part = Parts.Get(beat.Part);
        var caption = args.Length == 0 ? beat.Caption.In(language) : string.Format(beat.Caption.In(language), args);
        teleprompter.Show(beat, caption, Clock());
        if (_part.Kind == PartKind.Demo)
            await CaptionAsync(caption, beat.Kind);
        else
            await Js("ap.caption('')");
    }

    /// <summary>Say, then stop. The last beat of a part names the next part in the prompt.</summary>
    public async Task BeatAsync(string id, params object[] args)
    {
        await SayAsync(id, args);
        var beat = Script.Get(id);
        await StopAsync(Script.IsLastOfPart(beat) ? NextPartLabel(Parts.Get(beat.Part)) : null, canGoBack: false);
    }

    // ---- Effects ----

    public Task Js(string script, object? arg = null) => page.EvaluateAsync(script, arg);

    public Task CaptionAsync(string text, string kind = "info") =>
        Js("([text, kind]) => ap.caption(text, kind)", new object[] { text, kind });

    public Task TitleCardAsync(Part part, Text subtitle)
    {
        var (kicker, name) = part.Split(language);
        return Js("([kicker, title, sub]) => ap.titleCard(kicker, title, sub)", new object[] { kicker, name, subtitle.In(language) });
    }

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

    /// <summary>Polls without the speed factor, for things outside the autopilot's control (the presenter's click).</summary>
    public Task PollAsync() => Task.Delay(300).ContinueWith(_ => ThrowIfExit());

    /// <summary>Slides: shows step <paramref name="step"/> of slide <paramref name="slide"/>; going back renders without animation.</summary>
    public Task ShowSlideAsync(int slide, int step, bool animate) =>
        Js("([n, step, animate]) => apSlides.show(n, step, animate)", new object[] { slide, step, animate });
}
