using Microsoft.EntityFrameworkCore;
using MiniReports.Core.Domain;
using MiniReports.Core.Reports;

namespace MiniReports.Tests;

public sealed class ReportServiceTests : IDisposable
{
    private readonly TestDb _testDb = new();

    public void Dispose() => _testDb.Dispose();

    private ReportService CreateService() => new(_testDb.CreateContext());

    private List<Order> AllOrders()
    {
        using var db = _testDb.CreateContext();
        return db.Orders.Include(o => o.Customer).ToList();
    }

    [Fact]
    public async Task List_returns_all_reports_newest_first()
    {
        using (var db = _testDb.CreateContext())
        {
            db.Reports.Add(ReportDefinition.Create("Newest", "", new ReportFilters(), Grouping.Region, Creator.Ai,
                new DateTime(2026, 11, 26, 12, 0, 0, DateTimeKind.Utc)));
            await db.SaveChangesAsync();
        }

        var reports = await CreateService().ListAsync();

        Assert.Equal("Newest", reports[0].Name);
        Assert.Equal(reports.OrderByDescending(r => r.CreatedAtUtc).Select(r => r.Id), reports.Select(r => r.Id));
    }

    [Fact]
    public async Task Get_returns_null_for_unknown_report()
    {
        var service = CreateService();

        Assert.Null(await service.GetAsync(999));
        Assert.Null(await service.GetResultAsync(999));
    }

    [Fact]
    public async Task Result_of_seeded_report_matches_manual_aggregation()
    {
        var service = CreateService();
        var report = (await service.ListAsync()).Single(r => r.Name == "Revenue by region");

        var result = await service.GetResultAsync(report.Id);

        var completed = AllOrders().Where(o => o.Status == OrderStatus.Completed).ToList();
        Assert.NotNull(result);
        Assert.Equal(completed.Count, result.TotalOrderCount);
        Assert.Equal(completed.Sum(o => o.Amount), result.TotalAmount);
        Assert.Equal(4, result.Rows.Count);
        Assert.Equal(completed.Where(o => o.Region == Region.North).Sum(o => o.Amount),
            result.Rows.Single(r => r.Key == "North").TotalAmount);
    }

    [Fact]
    public async Task Filters_by_region_category_and_status()
    {
        var filters = new ReportFilters { Region = Region.East, Category = Category.Hardware, Status = OrderStatus.Open };

        var result = await CreateService().RunAsync(filters, Grouping.Region);

        var expected = AllOrders().Where(o => o is { Region: Region.East, Category: Category.Hardware, Status: OrderStatus.Open }).ToList();
        Assert.Equal(expected.Count, result.TotalOrderCount);
        Assert.Equal(expected.Sum(o => o.Amount), result.TotalAmount);
        Assert.All(result.Rows, r => Assert.Equal("East", r.Key));
    }

    [Fact]
    public async Task Date_range_is_inclusive_and_may_be_open_ended()
    {
        var from = TestDb.Today.AddDays(-90);
        var to = TestDb.Today.AddDays(-30);
        var service = CreateService();

        var closed = await service.RunAsync(new ReportFilters { From = from, To = to }, Grouping.Category);
        var onlyFrom = await service.RunAsync(new ReportFilters { From = from }, Grouping.Category);
        var onlyTo = await service.RunAsync(new ReportFilters { To = to }, Grouping.Category);

        var orders = AllOrders();
        Assert.Equal(orders.Count(o => o.OrderDate >= from && o.OrderDate <= to), closed.TotalOrderCount);
        Assert.Equal(orders.Count(o => o.OrderDate >= from), onlyFrom.TotalOrderCount);
        Assert.Equal(orders.Count(o => o.OrderDate <= to), onlyTo.TotalOrderCount);
    }

    [Fact]
    public async Task Month_grouping_is_chronological_with_yyyy_MM_keys()
    {
        var result = await CreateService().RunAsync(new ReportFilters(), Grouping.Month);

        var keys = result.Rows.Select(r => r.Key).ToList();
        Assert.Equal(keys.Order(StringComparer.Ordinal), keys);
        Assert.All(keys, k => Assert.Matches(@"^\d{4}-\d{2}$", k));
        Assert.True(keys.Count >= 12);
    }

    [Theory]
    [InlineData(Grouping.Region)]
    [InlineData(Grouping.Category)]
    [InlineData(Grouping.Status)]
    [InlineData(Grouping.Customer)]
    public async Task Other_groupings_are_sorted_by_amount_descending_and_add_up(Grouping grouping)
    {
        var result = await CreateService().RunAsync(new ReportFilters(), grouping);

        Assert.Equal(result.Rows.OrderByDescending(r => r.TotalAmount).Select(r => r.Key), result.Rows.Select(r => r.Key));
        Assert.Equal(result.TotalAmount, result.Rows.Sum(r => r.TotalAmount));
        Assert.Equal(result.TotalOrderCount, result.Rows.Sum(r => r.OrderCount));
    }

    [Fact]
    public async Task Customer_grouping_uses_customer_names()
    {
        var result = await CreateService().RunAsync(new ReportFilters(), Grouping.Customer);

        Assert.Contains(result.Rows, r => r.Key == "Nordwind Traders");
    }

    [Fact]
    public async Task No_matching_orders_gives_an_empty_result()
    {
        var result = await CreateService().RunAsync(new ReportFilters { From = TestDb.Today.AddDays(1) }, Grouping.Region);

        Assert.True(result.IsEmpty);
        Assert.Empty(result.Rows);
        Assert.Equal(0, result.TotalOrderCount);
        Assert.Equal(0m, result.TotalAmount);
    }
}
