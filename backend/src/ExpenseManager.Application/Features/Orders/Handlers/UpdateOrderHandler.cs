using MediatR;
using ExpenseManager.Application.DTOs.Orders;
using ExpenseManager.Application.Features.Orders.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Orders.Handlers;

public class UpdateOrderHandler : IRequestHandler<UpdateOrderCommand, OrderResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateOrderHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderResponse> Handle(UpdateOrderCommand request, CancellationToken cancellationToken)
    {
        var order = await _unitOfWork.Orders.GetByIdAsync(request.OrderId, cancellationToken)
            ?? throw new InvalidOperationException("Order not found");

        if (order.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Order not found");

        if (request.RestrictToOwnOrders && order.FieldAgentId != request.RequestingUserId)
            throw new InvalidOperationException("Order not found");

        if (order.Status != OrderStatus.Draft)
            throw new InvalidOperationException("Only orders in Draft status can be edited");

        var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new InvalidOperationException("Customer not found");

        if (customer.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Customer not found");

        if (request.Items.Count == 0)
            throw new InvalidOperationException("Order must have at least one item");

        order.CustomerId = request.CustomerId;
        order.VisitId = request.VisitId;
        order.Notes = request.Notes;
        order.UpdatedAt = DateTime.UtcNow;

        order.Items.Clear();
        var (items, total) = await CreateOrderHandler.BuildOrderItemsAsync(_unitOfWork, request.Items, cancellationToken);
        foreach (var item in items)
        {
            order.Items.Add(item);
        }
        order.Total = total;

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CreateOrderHandler.MapToResponse(
            order,
            customer.Name,
            order.FieldAgent?.Name ?? string.Empty);
    }
}
