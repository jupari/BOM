using MediatR;
using ExpenseManager.Application.DTOs.Products;
using ExpenseManager.Application.Features.Products.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Products.Handlers;

public class CreateProductHandler : IRequestHandler<CreateProductCommand, ProductResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreateProductHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductResponse> Handle(CreateProductCommand request, CancellationToken cancellationToken)
    {
        if (request.HasVariants)
        {
            if (request.Options.Count == 0)
                throw new InvalidOperationException("Product with variants must have at least one option");
            if (request.Variants.Count == 0)
                throw new InvalidOperationException("Product with variants must have at least one variant");

            foreach (var variant in request.Variants)
            {
                var skuExists = await _unitOfWork.Products.SkuExistsAsync(request.CompanyId, variant.Sku, null, cancellationToken);
                if (skuExists)
                    throw new InvalidOperationException($"SKU '{variant.Sku}' already exists for this company");
            }
        }
        else
        {
            var skuExists = await _unitOfWork.Products.SkuExistsAsync(request.CompanyId, request.Sku, null, cancellationToken);
            if (skuExists)
                throw new InvalidOperationException($"SKU '{request.Sku}' already exists for this company");
        }

        var product = new Product
        {
            Id = Guid.NewGuid(),
            Sku = request.Sku,
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            CategoryId = request.CategoryId,
            Stock = request.Stock,
            IsActive = true,
            HasVariants = request.HasVariants,
            Options = request.Options,
            CompanyId = request.CompanyId,
            CreatedAt = DateTime.UtcNow
        };

        if (request.HasVariants)
        {
            foreach (var variantReq in request.Variants)
            {
                product.Variants.Add(new ProductVariant
                {
                    Id = Guid.NewGuid(),
                    Sku = variantReq.Sku,
                    Price = variantReq.Price,
                    Stock = variantReq.Stock,
                    IsActive = true,
                    Attributes = variantReq.Attributes,
                    CompanyId = request.CompanyId,
                    CreatedAt = DateTime.UtcNow
                });
            }
        }

        _unitOfWork.Products.Add(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponse(product);
    }

    internal static ProductResponse MapToResponse(Product product) => new()
    {
        Id = product.Id,
        Sku = product.Sku,
        Name = product.Name,
        Description = product.Description,
        Price = product.Price,
        CategoryId = product.CategoryId,
        CategoryName = product.Category?.Name,
        Stock = product.Stock,
        IsActive = product.IsActive,
        HasVariants = product.HasVariants,
        Options = product.Options,
        Variants = product.Variants.Select(v => new ProductVariantResponse
        {
            Id = v.Id,
            Sku = v.Sku,
            Price = v.Price,
            Stock = v.Stock,
            IsActive = v.IsActive,
            Attributes = v.Attributes,
            CreatedAt = v.CreatedAt,
            UpdatedAt = v.UpdatedAt
        }).ToList(),
        CompanyId = product.CompanyId,
        CreatedAt = product.CreatedAt,
        UpdatedAt = product.UpdatedAt
    };
}
