using MediatR;
using ExpenseManager.Application.DTOs.Orders;
using ExpenseManager.Application.Features.Orders.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Orders.Handlers;

public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, OrderResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetOrderByIdHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderResponse> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new InvalidOperationException("Order not found");

        if (order.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Order not found");

        if (request.RestrictToOwnOrders && order.FieldAgentId != request.RequestingUserId)
            throw new InvalidOperationException("Order not found");

        return CreateOrderHandler.MapToResponse(
            order,
            order.Customer?.Name ?? string.Empty,
            order.FieldAgent?.Name ?? string.Empty);
    }
}
