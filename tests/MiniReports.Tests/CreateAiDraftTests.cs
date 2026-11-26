using MiniReports.Core.Domain;
using MiniReports.Core.Reports;

namespace MiniReports.Tests;

public sealed class CreateAiDraftTests : IDisposable
{
    private static readonly DateTime Now = new(2026, 11, 26, 16, 0, 0, DateTimeKind.Utc);
    private readonly TestDb _testDb = new();

    public void Dispose() => _testDb.Dispose();

    private ReportService CreateService() => new(_testDb.CreateContext(), new FixedTime(Now));

    private static readonly ReportFilters Q3 = new() { From = new DateOnly(2026, 7, 1), To = new DateOnly(2026, 9, 30) };

    [Fact]
    public async Task Creates_a_draft_by_ai_and_stores_it()
    {
        var created = await CreateService().CreateAiDraftAsync("  Q3 revenue by region ", "Revenue Jul–Sep", Q3, Grouping.Region);

        using var db = _testDb.CreateContext();
        var stored = db.Reports.Single(r => r.Id == created.Id);
        Assert.Equal("Q3 revenue by region", stored.Name);
        Assert.Equal(ReportStatus.Draft, stored.Status);
        Assert.Equal(Creator.Ai, stored.CreatedBy);
        Assert.Equal(Now, stored.CreatedAtUtc);
        Assert.Equal(Q3, stored.Filters);
        Assert.Null(stored.PublishedAtUtc);
    }

    [Fact]
    public async Task Missing_description_becomes_empty()
    {
        var created = await CreateService().CreateAiDraftAsync("Name", null, Q3, Grouping.Region);

        Assert.Equal("", created.Description);
    }

    public static TheoryData<string, string?, ReportFilters, Grouping, string> InvalidDrafts => new()
    {
        { "", null, Q3, Grouping.Region, "name" },
        { "   ", null, Q3, Grouping.Region, "name" },
        { new string('x', 101), null, Q3, Grouping.Region, "100" },
        { "Name", new string('x', 501), Q3, Grouping.Region, "500" },
        { "Name", null, new ReportFilters { From = new(2026, 9, 30), To = new(2026, 7, 1) }, Grouping.Region, "from" },
        { "Name", null, Q3, (Grouping)42, "grouping" },
        { "Name", null, Q3 with { Region = (Region)42 }, Grouping.Region, "region" },
    };

    [Theory]
    [MemberData(nameof(InvalidDrafts))]
    public async Task Invalid_input_is_rejected_and_nothing_is_stored(
        string name, string? description, ReportFilters filters, Grouping grouping, string messagePart)
    {
        var error = await Assert.ThrowsAsync<ReportValidationException>(
            () => CreateService().CreateAiDraftAsync(name, description, filters, grouping));

        Assert.Contains(messagePart, error.Message, StringComparison.OrdinalIgnoreCase);
        using var db = _testDb.CreateContext();
        Assert.DoesNotContain(db.Reports, r => r.CreatedBy == Creator.Ai);
    }
}
