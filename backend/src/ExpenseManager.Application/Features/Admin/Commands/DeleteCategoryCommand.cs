using MediatR;

namespace ExpenseManager.Application.Features.Admin.Commands;

public class DeleteCategoryCommand : IRequest
{
    public Guid CategoryId { get; set; }
    public Guid CompanyId { get; set; }
}
