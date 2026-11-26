using System.Reflection;
using MiniReports.Core.Domain;

namespace MiniReports.Tests;

public class ReportDefinitionTests
{
    private static readonly DateTime Now = new(2026, 11, 26, 10, 0, 0, DateTimeKind.Utc);

    private static ReportDefinition NewDraft(Creator createdBy = Creator.Ai) =>
        ReportDefinition.Create("Q3 revenue", "Revenue by region", new ReportFilters(), Grouping.Region, createdBy, Now);

    [Fact]
    public void New_report_is_a_draft_with_creator_and_timestamp()
    {
        var report = NewDraft();

        Assert.Equal(ReportStatus.Draft, report.Status);
        Assert.Equal(Creator.Ai, report.CreatedBy);
        Assert.Equal(Now, report.CreatedAtUtc);
        Assert.Null(report.PublishedAtUtc);
        Assert.True(report.CanPublish);
    }

    [Fact]
    public void Publish_marks_report_as_published_with_timestamp()
    {
        var report = NewDraft();
        var later = Now.AddHours(1);

        report.Publish(later);

        Assert.Equal(ReportStatus.Published, report.Status);
        Assert.Equal(later, report.PublishedAtUtc);
        Assert.False(report.CanPublish);
    }

    [Fact]
    public void Publishing_twice_is_rejected_and_keeps_first_timestamp()
    {
        var report = NewDraft();
        report.Publish(Now);

        Assert.Throws<InvalidOperationException>(() => report.Publish(Now.AddDays(1)));
        Assert.Equal(Now, report.PublishedAtUtc);
    }

    [Theory]
    [InlineData(nameof(ReportDefinition.Publish))]
    [InlineData(nameof(ReportDefinition.Create))]
    public void Publish_and_Create_are_not_public(string methodName)
    {
        // Only code inside MiniReports.Core (and the assemblies named in InternalsVisibleTo) may call these.
        // Public creation goes through ReportService.CreateAiDraft, which always uses Creator.Ai.
        var method = typeof(ReportDefinition).GetMethod(methodName,
            BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

        Assert.NotNull(method);
        Assert.True(method.IsAssembly, $"{methodName} must be internal");
    }

    [Fact]
    public void Status_and_creator_cannot_be_set_from_outside()
    {
        Assert.False(typeof(ReportDefinition).GetProperty(nameof(ReportDefinition.Status))!.SetMethod?.IsPublic ?? false);
        Assert.False(typeof(ReportDefinition).GetProperty(nameof(ReportDefinition.CreatedBy))!.SetMethod?.IsPublic ?? false);
    }
}
