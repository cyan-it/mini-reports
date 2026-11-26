namespace MiniReports.Core.Domain;

public class Order
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public Customer Customer { get; set; } = null!;
    public DateOnly OrderDate { get; set; }

    /// <summary>Order amount in EUR.</summary>
    public decimal Amount { get; set; }

    public OrderStatus Status { get; set; }
    public Region Region { get; set; }
    public Category Category { get; set; }
}
