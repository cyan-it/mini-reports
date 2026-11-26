using Microsoft.EntityFrameworkCore;
using MiniReports.Core.Data;
using MiniReports.Core.Domain;

namespace MiniReports.Tests;

public class SeederTests
{
    [Fact]
    public void Seeds_ten_customers_and_two_hundred_orders()
    {
        using var testDb = new TestDb();
        using var db = testDb.CreateContext();

        Assert.Equal(10, db.Customers.Count());
        Assert.Equal(200, db.Orders.Count());
    }

    [Fact]
    public void Orders_are_spread_over_the_last_twelve_months()
    {
        using var testDb = new TestDb();
        using var db = testDb.CreateContext();
        var dates = db.Orders.Select(o => o.OrderDate).ToList();

        Assert.All(dates, d => Assert.InRange(d, TestDb.Today.AddDays(-364), TestDb.Today));
        Assert.True(dates.Select(d => (d.Year, d.Month)).Distinct().Count() >= 12);
    }

    [Fact]
    public void Every_region_category_and_status_is_present()
    {
        using var testDb = new TestDb();
        using var db = testDb.CreateContext();
        var orders = db.Orders.ToList();

        Assert.Equal(Enum.GetValues<Region>().Length, orders.Select(o => o.Region).Distinct().Count());
        Assert.Equal(Enum.GetValues<Category>().Length, orders.Select(o => o.Category).Distinct().Count());
        Assert.Equal(Enum.GetValues<OrderStatus>().Length, orders.Select(o => o.Status).Distinct().Count());
        Assert.All(orders, o => Assert.True(o.Amount > 0));
    }

    [Fact]
    public void Seeding_is_deterministic_for_the_same_anchor_date()
    {
        using var first = new TestDb();
        using var second = new TestDb();
        using var db1 = first.CreateContext();
        using var db2 = second.CreateContext();

        var a = db1.Orders.OrderBy(o => o.Id).Select(o => new { o.OrderDate, o.Amount, o.CustomerId }).ToList();
        var b = db2.Orders.OrderBy(o => o.Id).Select(o => new { o.OrderDate, o.Amount, o.CustomerId }).ToList();

        Assert.Equal(a, b);
    }

    [Fact]
    public void Seeds_human_reports_some_published_and_one_draft()
    {
        using var testDb = new TestDb();
        using var db = testDb.CreateContext();
        var reports = db.Reports.ToList();

        Assert.InRange(reports.Count, 3, 6);
        Assert.All(reports, r => Assert.Equal(Creator.Human, r.CreatedBy));
        Assert.Contains(reports, r => r.Status == ReportStatus.Published && r.PublishedAtUtc != null);
        Assert.Contains(reports, r => r.Status == ReportStatus.Draft);
    }

    [Fact]
    public void EnsureReady_does_not_seed_twice()
    {
        using var testDb = new TestDb();
        using (var db = testDb.CreateContext())
            MiniReportsDatabase.EnsureReady(db, TestDb.Today);

        using var check = testDb.CreateContext();
        Assert.Equal(200, check.Orders.Count());
    }

    [Fact]
    public void Creator_is_stored_as_lowercase_text()
    {
        using var testDb = new TestDb();
        using var db = testDb.CreateContext();

        var stored = db.Database.SqlQueryRaw<string>("SELECT DISTINCT CreatedBy AS Value FROM Reports").ToList();

        Assert.Equal(["human"], stored);
    }
}
