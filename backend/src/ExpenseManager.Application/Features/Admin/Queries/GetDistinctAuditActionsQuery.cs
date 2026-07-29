using MediatR;

namespace ExpenseManager.Application.Features.Admin.Queries;

public class GetDistinctAuditActionsQuery : IRequest<List<string>>
{
    public Guid CompanyId { get; set; }
}
