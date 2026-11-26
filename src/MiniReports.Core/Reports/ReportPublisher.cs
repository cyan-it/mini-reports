using Microsoft.EntityFrameworkCore;
using MiniReports.Core.Data;

namespace MiniReports.Core.Reports;

internal enum PublishOutcome { Published, AlreadyPublished, NotFound }

/// <summary>
/// The human decision. Internal on purpose: only MiniReports.Web (and the tests) can see it,
/// so the MCP server cannot publish, not even by accident.
/// </summary>
internal class ReportPublisher(MiniReportsDbContext db, TimeProvider time)
{
    public async Task<PublishOutcome> PublishAsync(int reportId)
    {
        var report = await db.Reports.FirstOrDefaultAsync(r => r.Id == reportId);
        if (report is null)
            return PublishOutcome.NotFound;
        if (!report.CanPublish)
            return PublishOutcome.AlreadyPublished;

        report.Publish(time.GetUtcNow().UtcDateTime);
        await db.SaveChangesAsync();
        return PublishOutcome.Published;
    }
}
