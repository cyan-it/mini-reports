using MiniReports.Core.Domain;
using MiniReports.Web;

namespace MiniReports.Tests;

public sealed class LabelsTests
{
    private static readonly DateTime Now = new(2026, 11, 26, 10, 0, 0, DateTimeKind.Utc);

    private static ReportDefinition Report(Creator createdBy, bool published = false)
    {
        var report = ReportDefinition.Create("r", "", new ReportFilters(), Grouping.Region, createdBy, Now);
        if (published)
            report.Publish(Now.AddHours(1));
        return report;
    }

    [Fact]
    public void Status_and_creator_are_german()
    {
        Assert.Equal("Entwurf", Labels.Status(ReportStatus.Draft));
        Assert.Equal("Veröffentlicht", Labels.Status(ReportStatus.Published));
        Assert.Equal("Mensch", Labels.Creator(Creator.Human));
        Assert.Equal("KI", Labels.Creator(Creator.Ai));
    }

    [Theory]
    [InlineData(Grouping.Region, "Region")]
    [InlineData(Grouping.Category, "Kategorie")]
    [InlineData(Grouping.Status, "Status")]
    [InlineData(Grouping.Month, "Monat")]
    [InlineData(Grouping.Customer, "Kunde")]
    public void Groupings_are_german(Grouping grouping, string expected)
    {
        Assert.Equal(expected, Labels.Grouping(grouping));
    }

    [Theory]
    [InlineData(OrderStatus.Open, "Offen")]
    [InlineData(OrderStatus.Completed, "Abgeschlossen")]
    [InlineData(OrderStatus.Cancelled, "Storniert")]
    public void Order_statuses_are_german(OrderStatus status, string expected)
    {
        Assert.Equal(expected, Labels.OrderStatus(status));
    }

    [Fact]
    public void Only_ai_drafts_are_ai_drafts()
    {
        Assert.True(Labels.IsAiDraft(Report(Creator.Ai)));
        Assert.False(Labels.IsAiDraft(Report(Creator.Human)));
        Assert.False(Labels.IsAiDraft(Report(Creator.Ai, published: true)));
    }

    [Fact]
    public void Published_reports_were_published_by_a_human()
    {
        Assert.Equal("Mensch", Labels.PublishedBy(Report(Creator.Ai, published: true)));
        Assert.Null(Labels.PublishedBy(Report(Creator.Ai)));
    }

    // ---- English UI (spec 004, US 11.4) ----

    [Fact]
    public void Labels_have_english_counterparts()
    {
        Assert.Equal("Draft", Labels.Status(ReportStatus.Draft, "en"));
        Assert.Equal("Published", Labels.Status(ReportStatus.Published, "en"));
        Assert.Equal("Human", Labels.Creator(Creator.Human, "en"));
        Assert.Equal("AI", Labels.Creator(Creator.Ai, "en"));
        Assert.Equal("Category", Labels.Grouping(Grouping.Category, "en"));
        Assert.Equal("Month", Labels.Grouping(Grouping.Month, "en"));
        Assert.Equal("Customer", Labels.Grouping(Grouping.Customer, "en"));
        Assert.Equal("Completed", Labels.OrderStatus(OrderStatus.Completed, "en"));
        Assert.Equal("human", Labels.PublishedBy(Report(Creator.Ai, published: true), "en"));
    }

    [Theory]
    [InlineData(null, "de")]
    [InlineData("", "de")]
    [InlineData("de", "de")]
    [InlineData("en", "en")]
    [InlineData("EN", "en")]
    [InlineData("fr", "de")]
    public void Ui_language_comes_from_the_setting_and_defaults_to_german(string? setting, string expected)
    {
        Assert.Equal(expected, UiText.Normalize(setting));
    }

    [Fact]
    public void Ui_texts_exist_in_both_languages()
    {
        Assert.Equal("Veröffentlichen", UiText.For("de").Publish);
        Assert.Equal("Publish", UiText.For("en").Publish);
        Assert.Equal("Yes, publish", UiText.For("en").ConfirmPublish);
        Assert.Equal("published by", UiText.For("en").PublishedBy);
        Assert.Equal("← All reports", UiText.For("en").BackToReports);
        Assert.Equal("Reports", UiText.For("en").T("Berichte", "Reports"));
        Assert.Equal("Berichte", UiText.For("de").T("Berichte", "Reports"));
    }
}
