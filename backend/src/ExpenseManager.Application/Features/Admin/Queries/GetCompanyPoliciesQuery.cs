using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Queries;

public class GetCompanyPoliciesQuery : IRequest<List<PolicyResponse>>
{
    public Guid CompanyId { get; set; }
}
