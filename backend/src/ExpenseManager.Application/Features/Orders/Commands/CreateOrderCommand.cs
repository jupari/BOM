using MediatR;
using ExpenseManager.Application.DTOs.Orders;

namespace ExpenseManager.Application.Features.Orders.Commands;

public class CreateOrderCommand : IRequest<OrderResponse>
{
    public Guid CompanyId { get; set; }
    public Guid FieldAgentId { get; set; }
    public Guid CustomerId { get; set; }
    public Guid? VisitId { get; set; }
    public string? Notes { get; set; }
    public List<CreateOrderItemCommand> Items { get; set; } = new();
}

public class CreateOrderItemCommand
{
    public Guid ProductId { get; set; }
    public Guid? ProductVariantId { get; set; }
    public int Quantity { get; set; }
}
