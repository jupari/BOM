using MediatR;

namespace ExpenseManager.Application.Features.Products.Commands;

public class DeleteProductCommand : IRequest
{
    public Guid ProductId { get; set; }
    public Guid CompanyId { get; set; }
}
