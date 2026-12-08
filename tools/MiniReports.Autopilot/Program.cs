using Microsoft.Playwright;
using MiniReports.Autopilot;
using ModelContextProtocol.Client;

// Autopilot demo (spec 004): plays the three demo moments in a full-screen Edge window.
// Start it with scripts/demo-autopilot.ps1. The presenter moves on with a click or →/PageDown/Enter;
// Space = pause, Esc = end. The terminal is the presenter's teleprompter.

Console.OutputEncoding = System.Text.Encoding.UTF8;

AutopilotOptions options;
try
{
    options = AutopilotOptions.Parse(args);
}
catch (ArgumentException e)
{
    Console.Error.WriteLine(e.Message);
    return 2;
}

var effects = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "effects.js")) + Environment.NewLine +
              File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "slides.js"));

IPlaywright playwright;
IBrowser browser;
try
{
    playwright = await Playwright.CreateAsync();
    // Edge ships with Windows, so no browser download is needed.
    browser = await playwright.Chromium.LaunchAsync(new()
    {
        Channel = "msedge",
        Headless = options.Check || options.Headless,
        Args = ["--start-fullscreen", "--no-first-run", "--no-default-browser-check", "--hide-crash-restore-bubble", "--disable-features=Translate"],
        IgnoreDefaultArgs = ["--enable-automation"],
    });
}
catch (Exception e)
{
    Console.Error.WriteLine($"Browser konnte nicht starten (Microsoft Edge über Playwright): {e.Message}");
    return 1;
}

await using (browser)
using (playwright)
{
    if (options.Check)
    {
        var probe = await browser.NewPageAsync();
        await probe.AddScriptTagAsync(new() { Content = effects });
        var ok = await probe.EvaluateAsync<bool>("typeof window.ap === 'object' && typeof window.apSlides === 'object'");
        Console.WriteLine(ok ? $"Autopilot bereit: Microsoft Edge {browser.Version}" : "effects.js oder slides.js lädt nicht.");
        return ok ? 0 : 1;
    }

    var context = await browser.NewContextAsync(new()
    {
        BaseURL = options.BaseUrl.ToString(),
        ViewportSize = options.Headless ? new ViewportSize { Width = 1920, Height = 1080 } : ViewportSize.NoViewport,
        IgnoreHTTPSErrors = true, // ASP.NET Core dev certificate
    });
    context.SetDefaultTimeout(10_000);
    await context.AddInitScriptAsync(
        $"window.__apSpeed = {options.Speed.ToString(System.Globalization.CultureInfo.InvariantCulture)}; window.__apLang = '{options.Language}'; window.__apRepo = '{Material.Repo}';\n{effects}");

    // Slide images: served to the page by the autopilot itself, so the app needs no change (spec 004, plan Amendment 2).
    await context.RouteAsync("**/__autopilot/**", async route =>
    {
        var name = Path.GetFileName(new Uri(route.Request.Url).AbsolutePath);
        var file = name == "titelbild.png"
            ? Path.Combine(FindRepoRoot(), "docs", "talk", "titelbild.png")
            : Path.Combine(AppContext.BaseDirectory, "slides", name);
        if (File.Exists(file))
            await route.FulfillAsync(new() { Path = file });
        else
            await route.FulfillAsync(new() { Status = 404 });
    });

    var page = await context.NewPageAsync();
    var teleprompter = new Teleprompter(options.Language);
    var director = new Director(page, new Pacing(options.Speed), teleprompter, options.Headless, options.Language, options.ScreenshotDir);
    await context.ExposeFunctionAsync("autopilotKey", (string key) => director.OnKey(key));
    Console.CancelKeyPress += (_, e) => { e.Cancel = true; director.OnKey("exit"); };
    if (!options.Headless)
        await GoFullScreenAsync(context, page);

    // Connect to the MCP server right away, so scene 4 doesn't wait for its start-up.
    var mcp = ConnectMcpAsync(options.BaseUrl);
    try
    {
        await new DemoRun(director, mcp).PlayAsync();
        teleprompter.Status(options.Language == "en"
            ? "End. Esc in the browser window ends the autopilot."
            : "Ende. Esc im Browserfenster beendet den Autopiloten.");
        // Headless (tests): nobody can press Esc, so the end screen stays for a few seconds only.
        var endsAt = options.Headless ? DateTime.UtcNow.AddSeconds(4) : DateTime.MaxValue;
        while (!director.ExitRequested && !page.IsClosed && DateTime.UtcNow < endsAt)
            await Task.Delay(200);
        if (options.ScreenshotDir is not null && !page.IsClosed)
            await page.ScreenshotAsync(new() { Path = Path.Combine(options.ScreenshotDir, "99-end.png") });
    }
    catch (ExitRequestedException)
    {
        Console.WriteLine("Autopilot beendet.");
    }
    finally
    {
        if (mcp.IsCompletedSuccessfully)
            await mcp.Result.DisposeAsync();
    }
    return 0;
}

static async Task GoFullScreenAsync(IBrowserContext context, IPage page)
{
    try
    {
        var cdp = await context.NewCDPSessionAsync(page);
        var window = await cdp.SendAsync("Browser.getWindowForTarget");
        await cdp.SendAsync("Browser.setWindowBounds", new()
        {
            ["windowId"] = window!.Value.GetProperty("windowId").GetInt32(),
            ["bounds"] = new Dictionary<string, object> { ["windowState"] = "fullscreen" },
        });
    }
    catch (PlaywrightException e)
    {
        Console.Error.WriteLine($"Vollbild nicht möglich ({e.Message.Split('\n')[0]}); F11 drücken.");
    }
}

// Same launcher as Claude Desktop (scripts/mcp-server.ps1), so the draft goes through the real tool and its rules.
static Task<McpClient> ConnectMcpAsync(Uri webUrl)
{
    var repo = FindRepoRoot();
    var transport = new StdioClientTransport(new()
    {
        Name = "mini-reports",
        Command = "pwsh",
        Arguments = ["-NoProfile", "-NonInteractive", "-File", Path.Combine(repo, "scripts", "mcp-server.ps1")],
        EnvironmentVariables = new Dictionary<string, string?> { ["MINIREPORTS_WEB_URL"] = webUrl.ToString().TrimEnd('/') },
    });
    return McpClient.CreateAsync(transport);
}

static string FindRepoRoot()
{
    for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        if (File.Exists(Path.Combine(dir.FullName, "MiniReports.slnx")))
            return dir.FullName;
    throw new InvalidOperationException("Repo-Ordner (MiniReports.slnx) nicht gefunden.");
}
