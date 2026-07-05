using MediatR;
using ExpenseManager.Application.DTOs.Products;

namespace ExpenseManager.Application.Features.Products.Queries;

public class GetProductByIdQuery : IRequest<ProductResponse>
{
    public Guid ProductId { get; set; }
    public Guid CompanyId { get; set; }
}
