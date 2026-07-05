using MediatR;
using ExpenseManager.Application.DTOs.Products;
using ExpenseManager.Application.Features.Products.Commands;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Products.Handlers;

public class UpdateProductHandler : IRequestHandler<UpdateProductCommand, ProductResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdateProductHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductResponse> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new InvalidOperationException("Product not found");

        if (product.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Product not found");

        if (request.HasVariants)
        {
            if (request.Options.Count == 0)
                throw new InvalidOperationException("Product with variants must have at least one option");
            if (request.Variants.Count == 0)
                throw new InvalidOperationException("Product with variants must have at least one variant");
        }
        else
        {
            if (product.Sku != request.Sku)
            {
                var skuExists = await _unitOfWork.Products.SkuExistsAsync(request.CompanyId, request.Sku, request.ProductId, cancellationToken);
                if (skuExists)
                    throw new InvalidOperationException($"SKU '{request.Sku}' already exists for this company");
            }
        }

        product.Sku = request.Sku;
        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.CategoryId = request.CategoryId;
        product.Stock = request.Stock;
        product.IsActive = request.IsActive;
        product.HasVariants = request.HasVariants;
        product.Options = request.Options;
        product.UpdatedAt = DateTime.UtcNow;

        // Update variants
        if (request.HasVariants)
        {
            var variantsToKeep = new HashSet<Guid>(request.Variants.Where(v => v.Id.HasValue).Select(v => v.Id.Value));
            var variantsToDelete = product.Variants.Where(v => !variantsToKeep.Contains(v.Id)).ToList();
            foreach (var variant in variantsToDelete)
            {
                product.Variants.Remove(variant);
            }

            foreach (var variantReq in request.Variants)
            {
                if (variantReq.Id.HasValue)
                {
                    var variant = product.Variants.FirstOrDefault(v => v.Id == variantReq.Id.Value);
                    if (variant != null)
                    {
                        variant.Sku = variantReq.Sku;
                        variant.Price = variantReq.Price;
                        variant.Stock = variantReq.Stock;
                        variant.IsActive = variantReq.IsActive;
                        variant.Attributes = variantReq.Attributes;
                        variant.UpdatedAt = DateTime.UtcNow;
                    }
                }
                else
                {
                    product.Variants.Add(new ProductVariant
                    {
                        Sku = variantReq.Sku,
                        Price = variantReq.Price,
                        Stock = variantReq.Stock,
                        IsActive = variantReq.IsActive,
                        Attributes = variantReq.Attributes,
                        CompanyId = request.CompanyId,
                        CreatedAt = DateTime.UtcNow
                    });
                }
            }
        }
        else
        {
            product.Variants.Clear();
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return CreateProductHandler.MapToResponse(product);
    }
}
