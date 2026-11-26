namespace MiniReports.Core.Domain;

/// <summary>
/// A saved report. The only state change is Draft → Published, and only humans (via the web UI)
/// can trigger it: <see cref="Publish"/> is internal and MiniReports.Mcp has no access to internals.
/// </summary>
public class ReportDefinition
{
    public int Id { get; private set; }
    public string Name { get; private set; } = "";
    public string Description { get; private set; } = "";
    public ReportFilters Filters { get; private set; } = new();
    public Grouping Grouping { get; private set; }
    public ReportStatus Status { get; private set; }
    public Creator CreatedBy { get; private set; }
    public DateTime CreatedAtUtc { get; private set; }
    public DateTime? PublishedAtUtc { get; private set; }

    public bool CanPublish => Status == ReportStatus.Draft;

    private ReportDefinition() { } // EF Core

    /// <summary>Every new report starts as a draft.</summary>
    internal static ReportDefinition Create(
        string name, string description, ReportFilters filters, Grouping grouping, Creator createdBy, DateTime createdAtUtc) =>
        new()
        {
            Name = name,
            Description = description,
            Filters = filters,
            Grouping = grouping,
            Status = ReportStatus.Draft,
            CreatedBy = createdBy,
            CreatedAtUtc = createdAtUtc,
        };

    internal void Publish(DateTime publishedAtUtc)
    {
        if (Status != ReportStatus.Draft)
            throw new InvalidOperationException($"Report {Id} is already published.");

        Status = ReportStatus.Published;
        PublishedAtUtc = publishedAtUtc;
    }
}
