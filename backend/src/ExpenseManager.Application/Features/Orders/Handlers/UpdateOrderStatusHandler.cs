using MediatR;
using ExpenseManager.Application.DTOs.Orders;
using ExpenseManager.Application.Features.Orders.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Orders.Handlers;

public class UpdateOrderStatusHandler : IRequestHandler<UpdateOrderStatusCommand, OrderResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderStatusHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderResponse> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new InvalidOperationException("Order not found");

        if (order.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Order not found");

        if (request.RestrictToOwnOrders)
        {
            if (order.FieldAgentId != request.RequestingUserId)
                throw new InvalidOperationException("Order not found");

            if (order.Status != OrderStatus.Draft || request.NewStatus != OrderStatus.Cancelled)
                throw new InvalidOperationException("Only draft orders can be cancelled");
        }
        else if (!IsAllowedTransition(order.Status, request.NewStatus))
        {
            throw new InvalidOperationException($"Cannot change status from {order.Status} to {request.NewStatus}");
        }

        order.Status = request.NewStatus;
        order.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.Orders.Update(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CreateOrderHandler.MapToResponse(
            order,
            order.Customer?.Name ?? string.Empty,
            order.FieldAgent?.Name ?? string.Empty);
    }

    private static bool IsAllowedTransition(OrderStatus current, OrderStatus next) => current switch
    {
        OrderStatus.Draft => next is OrderStatus.Confirmed or OrderStatus.Cancelled,
        OrderStatus.Confirmed => next is OrderStatus.Delivered or OrderStatus.Cancelled,
        _ => false
    };
}
