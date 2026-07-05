using MediatR;
using ExpenseManager.Application.DTOs.Orders;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Orders.Commands;

public class UpdateOrderStatusCommand : IRequest<OrderResponse>
{
    public Guid OrderId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid RequestingUserId { get; set; }
    public bool RestrictToOwnOrders { get; set; }
    public OrderStatus NewStatus { get; set; }
}
