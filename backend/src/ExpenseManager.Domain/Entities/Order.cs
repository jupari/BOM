namespace ExpenseManager.Domain.Entities;

public enum OrderStatus
{
    Draft = 0,
    Confirmed = 1,
    Delivered = 2,
    Cancelled = 3
}

public class Order
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid FieldAgentId { get; set; }
    public Guid? VisitId { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Draft;
    public string? Notes { get; set; }
    public decimal Total { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Customer? Customer { get; set; }
    public User? FieldAgent { get; set; }
    public Visit? Visit { get; set; }
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
}

public class OrderItem
{
    public Guid Id { get; set; }
    public Guid OrderId { get; set; }
    public Guid ProductId { get; set; }
    public Guid? ProductVariantId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string? VariantLabel { get; set; }
    public string ProductName { get; set; } = string.Empty;

    public Order? Order { get; set; }
    public Product? Product { get; set; }
    public ProductVariant? ProductVariant { get; set; }
}
