using MiniReports.Core.Domain;
using MiniReports.Core.Orders;

namespace MiniReports.Tests;

public sealed class OrderQueryServiceTests : IDisposable
{
    private readonly TestDb _testDb = new();

    public void Dispose() => _testDb.Dispose();

    private OrderQueryService CreateService() => new(_testDb.CreateContext());

    [Fact]
    public async Task Returns_default_number_of_rows_with_total_count()
    {
        var result = await CreateService().QueryAsync(new ReportFilters(), limit: null);

        Assert.Equal(OrderQueryService.DefaultLimit, result.Orders.Count);
        Assert.Equal(200, result.TotalMatching);
        Assert.True(result.Truncated);
    }

    [Theory]
    [InlineData(1000)]
    [InlineData(51)]
    public async Task Never_returns_more_than_the_hard_limit(int requested)
    {
        var result = await CreateService().QueryAsync(new ReportFilters(), requested);

        Assert.Equal(OrderQueryService.MaxLimit, result.Orders.Count);
        Assert.Equal(50, OrderQueryService.MaxLimit);
    }

    [Fact]
    public async Task Small_result_is_not_truncated_and_is_newest_first()
    {
        var filters = new ReportFilters { Region = Region.South, Category = Category.Training, Status = OrderStatus.Completed };

        var result = await CreateService().QueryAsync(filters, limit: 50);

        Assert.False(result.Truncated);
        Assert.Equal(result.TotalMatching, result.Orders.Count);
        Assert.All(result.Orders, o => Assert.Equal(Region.South, o.Region));
        Assert.Equal(result.Orders.OrderByDescending(o => o.OrderDate).Select(o => o.Id), result.Orders.Select(o => o.Id));
        Assert.All(result.Orders, o => Assert.False(string.IsNullOrEmpty(o.Customer)));
    }

    [Fact]
    public async Task Limit_below_one_falls_back_to_one()
    {
        var result = await CreateService().QueryAsync(new ReportFilters(), limit: 0);

        Assert.Single(result.Orders);
    }
}
