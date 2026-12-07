using System.Diagnostics;
using Microsoft.Playwright;

namespace MiniReports.Autopilot;

/// <summary>The presenter pressed → : leave the current scene.</summary>
public sealed class SkipSceneException : Exception;

/// <summary>The presenter pressed Esc or closed the window.</summary>
public sealed class ExitRequestedException : Exception;

/// <summary>
/// Drives the browser like a person would, with the effects from effects.js on top:
/// waits that respect pause/skip, a visible cursor before every click, captions and spotlights.
/// </summary>
public sealed class Director(IPage page, Pacing pacing, string? screenshotDir = null)
{
    private int _screenshots;
    private volatile bool _paused;
    private volatile bool _skip;
    private volatile bool _exit;
    private int _scene = 1;

    public IPage Page => page;
    public bool ExitRequested => _exit;

    /// <summary>Called from the browser (window.autopilotKey) and on Ctrl+C.</summary>
    public void OnKey(string key)
    {
        switch (key)
        {
            case "pause":
                _paused = !_paused;
                _ = ShowProgressAsync();
                break;
            case "skip":
                _skip = true;
                _paused = false;
                break;
            case "exit":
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

    /// <summary>
    /// Runs one scene. Failures never end the run: a German caption says what was skipped and the next scene follows.
    /// The scene is padded to its default length, unless <paramref name="pad"/> is false (scene 5 waits for a human).
    /// </summary>
    public async Task PlayAsync(Scene scene, Func<Task> body, bool pad = true)
    {
        _scene = scene.Number;
        var clock = Stopwatch.StartNew();
        try
        {
            await ShowProgressAsync();
            await body();
            var rest = pacing.Scale(scene.Length) - clock.Elapsed;
            if (pad && rest > TimeSpan.Zero)
                await WaitRawAsync(rest);
        }
        catch (SkipSceneException)
        {
            Console.WriteLine($"Szene {scene.Number} vom Presenter übersprungen.");
        }
        catch (Exception e) when (e is not ExitRequestedException && !page.IsClosed && !_exit)
        {
            var reason = e is TimeoutException ? "Element nicht gefunden (Timeout)" : e.Message.Split('\n')[0];
            Console.Error.WriteLine($"Szene {scene.Number} übersprungen: {e}");
            await TryAsync(() => SpotlightAsync(null));
            await TryAsync(() => CaptionAsync($"Szene {scene.Number} übersprungen: {reason}", "warn"));
            await TryAsync(() => WaitAsync(3));
        }
        finally
        {
            await TryAsync(() => SpotlightAsync(null));
            await TryAsync(() => Js("ap.clearMarks()"));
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

    // ---- Effects ----

    public Task Js(string script, object? arg = null) => page.EvaluateAsync(script, arg);

    public async Task CaptionAsync(string text, string kind = "info")
    {
        await Js("([text, kind]) => ap.caption(text, kind)", new object[] { text, kind });
        if (screenshotDir is not null)
            _ = ScreenshotLaterAsync();
    }

    /// <summary>Testing aid (--screenshots): one picture per caption, once it has slid in.</summary>
    private async Task ScreenshotLaterAsync()
    {
        var file = Path.Combine(screenshotDir!, $"{Interlocked.Increment(ref _screenshots):D2}-scene{_scene}.png");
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
