using MediatR;
using ExpenseManager.Application.DTOs.Products;
using ExpenseManager.Application.Features.Products.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Products.Handlers;

public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, ProductResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductByIdHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductResponse> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(request.ProductId, cancellationToken)
            ?? throw new InvalidOperationException("Product not found");

        if (product.CompanyId != request.CompanyId)
            throw new InvalidOperationException("Product not found");

        return CreateProductHandler.MapToResponse(product);
    }
}
