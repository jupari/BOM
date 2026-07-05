using MediatR;
using ExpenseManager.Application.DTOs.Orders;
using ExpenseManager.Application.Features.Orders.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Orders.Handlers;

public class GetOrdersHandler : IRequestHandler<GetOrdersQuery, OrderListResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetOrdersHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderListResponse> Handle(GetOrdersQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.Orders.GetByCompanyIdAsync(
            request.CompanyId, request.PageNumber, request.PageSize,
            request.AgentId, request.CustomerId, request.VisitId, request.Status,
            request.FromDate, request.ToDate, cancellationToken);

        return new OrderListResponse
        {
            Items = items.Select(o => CreateOrderHandler.MapToResponse(
                o, o.Customer?.Name ?? string.Empty, o.FieldAgent?.Name ?? string.Empty)).ToList(),
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
