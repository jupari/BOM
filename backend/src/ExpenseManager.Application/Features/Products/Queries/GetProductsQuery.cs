using MediatR;
using ExpenseManager.Application.DTOs.Products;

namespace ExpenseManager.Application.Features.Products.Queries;

public class GetProductsQuery : IRequest<ProductListResponse>
{
    public Guid CompanyId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public bool? IsActive { get; set; }
    public string? Category { get; set; }
}
