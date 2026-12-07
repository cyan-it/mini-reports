using Microsoft.EntityFrameworkCore;
using MiniReports.Core.Data;
using MiniReports.Web;
using MiniReports.Web.Components;

// "--reset-db" deletes the database and seeds it again before the app starts.
var resetDb = args.Contains("--reset-db");
args = args.Where(a => a != "--reset-db").ToArray();

var builder = WebApplication.CreateBuilder(args);

// UI language: German by default, English with MINIREPORTS_LANG=en (spec 004, US 11.4).
UiText.Configure(Environment.GetEnvironmentVariable(UiText.SettingName));

var databaseFile = RepoPaths.DatabaseFile();
builder.Services.AddDbContextFactory<MiniReportsDbContext>(options => options.UseSqlite($"Data Source={databaseFile}"));
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = builder.Build();

using (var db = MiniReportsDbContext.Open(databaseFile))
{
    var today = DateOnly.FromDateTime(DateTime.Today);
    if (resetDb)
        MiniReportsDatabase.Reset(db, today);
    else
        MiniReportsDatabase.EnsureReady(db, today);
}
app.Logger.LogInformation("Database: {DatabaseFile}{Reset}", databaseFile, resetDb ? " (reset and re-seeded)" : "");

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
