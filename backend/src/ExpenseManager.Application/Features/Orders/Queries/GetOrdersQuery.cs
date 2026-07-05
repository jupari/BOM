using MediatR;
using ExpenseManager.Application.DTOs.Orders;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Orders.Queries;

public class GetOrdersQuery : IRequest<OrderListResponse>
{
    public Guid CompanyId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public Guid? AgentId { get; set; }
    public Guid? CustomerId { get; set; }
    public Guid? VisitId { get; set; }
    public OrderStatus? Status { get; set; }
    public DateTime? FromDate { get; set; }
    public DateTime? ToDate { get; set; }
}
