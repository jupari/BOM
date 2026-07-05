using MediatR;
using ExpenseManager.Application.DTOs.Orders;

namespace ExpenseManager.Application.Features.Orders.Queries;

public class GetOrderByIdQuery : IRequest<OrderResponse>
{
    public Guid OrderId { get; set; }
    public Guid CompanyId { get; set; }
    public Guid RequestingUserId { get; set; }
    public bool RestrictToOwnOrders { get; set; }
}
