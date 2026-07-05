using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Queries;

public class GetCategoriesQuery : IRequest<List<CategoryResponse>>
{
    public Guid CompanyId { get; set; }
}
