using MediatR;
using ExpenseManager.Application.DTOs.Orders;

namespace ExpenseManager.Application.Features.Orders.Commands;

public class UpdateOrderCommand : IRequest<OrderResponse>
{
    public Guid OrderId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid RequestingUserId { get; set; }
    public bool RestrictToOwnOrders { get; set; }
    public Guid CustomerId { get; set; }
    public Guid? VisitId { get; set; }
    public string? Notes { get; set; }
    public List<CreateOrderItemCommand> Items { get; set; } = new();
}
