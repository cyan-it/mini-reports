using System.Reflection;
using System.Runtime.CompilerServices;
using MiniReports.Core.Domain;
using MiniReports.Core.Reports;

namespace MiniReports.Tests;

public sealed class ReportPublisherTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 11, 26, 15, 30, 0, DateTimeKind.Utc);
    private readonly TestDb _testDb = new();

    public void Dispose() => _testDb.Dispose();

    private ReportPublisher CreatePublisher() => new(_testDb.CreateContext(), new FixedTime(Now));

    private ReportDefinition Seeded(ReportStatus status)
    {
        using var db = _testDb.CreateContext();
        return db.Reports.First(r => r.Status == status);
    }

    [Fact]
    public async Task Publishing_a_draft_stores_status_and_time()
    {
        var draft = Seeded(ReportStatus.Draft);

        var outcome = await CreatePublisher().PublishAsync(draft.Id);

        Assert.Equal(PublishOutcome.Published, outcome);
        using var db = _testDb.CreateContext();
        var stored = db.Reports.Single(r => r.Id == draft.Id);
        Assert.Equal(ReportStatus.Published, stored.Status);
        Assert.Equal(Now, stored.PublishedAtUtc);
    }

    [Fact]
    public async Task Publishing_an_already_published_report_is_rejected()
    {
        var published = Seeded(ReportStatus.Published);

        var outcome = await CreatePublisher().PublishAsync(published.Id);

        Assert.Equal(PublishOutcome.AlreadyPublished, outcome);
        using var db = _testDb.CreateContext();
        Assert.Equal(published.PublishedAtUtc, db.Reports.Single(r => r.Id == published.Id).PublishedAtUtc);
    }

    [Fact]
    public async Task Publishing_an_unknown_report_returns_not_found()
    {
        Assert.Equal(PublishOutcome.NotFound, await CreatePublisher().PublishAsync(999));
    }

    [Fact]
    public void ReportPublisher_is_not_public()
    {
        Assert.False(typeof(ReportPublisher).IsPublic);
    }

    [Fact]
    public void Only_the_web_app_and_tests_can_see_Core_internals()
    {
        var friends = typeof(ReportPublisher).Assembly
            .GetCustomAttributes<InternalsVisibleToAttribute>()
            .Select(a => a.AssemblyName)
            .Order()
            .ToList();

        Assert.Equal(["MiniReports.Tests", "MiniReports.Web"], friends);
    }

    private sealed class FixedTime(DateTime utcNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => new(utcNow);
    }
}
