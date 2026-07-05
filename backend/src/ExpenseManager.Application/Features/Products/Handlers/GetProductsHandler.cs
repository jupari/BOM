using MediatR;
using ExpenseManager.Application.DTOs.Products;
using ExpenseManager.Application.Features.Products.Queries;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Products.Handlers;

public class GetProductsHandler : IRequestHandler<GetProductsQuery, ProductListResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetProductsHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ProductListResponse> Handle(GetProductsQuery request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _unitOfWork.Products.GetByCompanyIdAsync(
            request.CompanyId,
            request.PageNumber,
            request.PageSize,
            request.IsActive,
            request.Category,
            cancellationToken);

        return new ProductListResponse
        {
            Items = items.Select(CreateProductHandler.MapToResponse).ToList(),
            TotalCount = totalCount,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };
    }
}
