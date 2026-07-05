using MediatR;
using ExpenseManager.Application.DTOs.Orders;
using ExpenseManager.Application.Features.Orders.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Orders.Handlers;

public class CreateOrderHandler : IRequestHandler<CreateOrderCommand, OrderResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateOrderHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<OrderResponse> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        var customer = await _unitOfWork.Customers.GetByIdAsync(request.CustomerId, cancellationToken)
            ?? throw new InvalidOperationException("Customer not found");

        if (customer.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Customer not found");

        var order = new Order
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            CustomerId = request.CustomerId,
            FieldAgentId = request.FieldAgentId,
            VisitId = request.VisitId,
            Status = OrderStatus.Draft,
            Notes = request.Notes,
            CreatedAt = DateTime.UtcNow
        };

        var (items, total) = await BuildOrderItemsAsync(_unitOfWork, request.Items, cancellationToken);
        foreach (var item in items)
        {
            item.OrderId = order.Id;
            order.Items.Add(item);
        }
        order.Total = total;

        _unitOfWork.Orders.Add(order);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(order, customer.Name, string.Empty);
    }

    /// <summary>
    /// Resolves product/variant price, SKU and display label for each requested line.
    /// Does not set OrderItem.Id: entities discovered via a tracked parent's collection
    /// navigation (Update flow) must keep the CLR-default key so EF marks them Added
    /// instead of Modified; entities added via an explicit DbSet.Add (Create flow) are
    /// unaffected either way.
    /// </summary>
    internal static async Task<(List<OrderItem> Items, decimal Total)> BuildOrderItemsAsync(
        IUnitOfWork unitOfWork, List<CreateOrderItemCommand> requestItems, CancellationToken cancellationToken)
    {
        var items = new List<OrderItem>();
        decimal total = 0;

        foreach (var item in requestItems)
        {
            var product = await unitOfWork.Products.GetByIdAsync(item.ProductId, cancellationToken)
                ?? throw new InvalidOperationException($"Product {item.ProductId} not found");

            decimal unitPrice;
            string sku;
            string? variantLabel = null;

            if (item.ProductVariantId.HasValue)
            {
                var variant = product.Variants.FirstOrDefault(v => v.Id == item.ProductVariantId.Value)
                    ?? throw new InvalidOperationException($"Variant {item.ProductVariantId} not found for product {item.ProductId}");

                unitPrice = variant.Price;
                sku = variant.Sku;

                if (variant.Attributes.Any())
                {
                    variantLabel = string.Join(" / ", variant.Attributes.Select(a => $"{a.Key}: {a.Value}"));
                }
            }
            else
            {
                unitPrice = product.Price;
                sku = product.Sku;
            }

            var subtotal = unitPrice * item.Quantity;
            total += subtotal;

            items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                ProductVariantId = item.ProductVariantId,
                Quantity = item.Quantity,
                UnitPrice = unitPrice,
                Subtotal = subtotal,
                Sku = sku,
                ProductName = product.Name,
                VariantLabel = variantLabel
            });
        }

        return (items, total);
    }

    internal static OrderResponse MapToResponse(Order order, string customerName, string agentName) => new()
    {
        Id = order.Id,
        CustomerId = order.CustomerId,
        CustomerName = customerName,
        FieldAgentId = order.FieldAgentId,
        FieldAgentName = agentName,
        VisitId = order.VisitId,
        Status = order.Status.ToString(),
        Notes = order.Notes,
        Total = order.Total,
        Items = order.Items.Select(i => new OrderItemResponse
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductVariantId = i.ProductVariantId,
            ProductName = i.ProductName,
            Sku = i.Sku,
            VariantLabel = i.VariantLabel,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            Subtotal = i.Subtotal
        }).ToList(),
        CreatedAt = order.CreatedAt,
        UpdatedAt = order.UpdatedAt
    };
}
