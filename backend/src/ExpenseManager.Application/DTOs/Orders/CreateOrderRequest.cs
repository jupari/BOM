namespace ExpenseManager.Application.DTOs.Orders;

public class CreateOrderItemRequest
{
    public Guid ProductId { get; set; }
    public Guid? ProductVariantId { get; set; }
    public int Quantity { get; set; }
}

public class CreateOrderRequest
{
    public Guid CustomerId { get; set; }
    public Guid? VisitId { get; set; }
    public string? Notes { get; set; }
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}

public class UpdateOrderStatusRequest
{
    public string Status { get; set; } = string.Empty;
}

public class UpdateOrderRequest
{
    public Guid CustomerId { get; set; }
    public Guid? VisitId { get; set; }
    public string? Notes { get; set; }
    public List<CreateOrderItemRequest> Items { get; set; } = new();
}
