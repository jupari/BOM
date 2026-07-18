using MediatR;
using ExpenseManager.Application.DTOs.Admin;

namespace ExpenseManager.Application.Features.Admin.Queries;

public class GetSecurityPolicyQuery : IRequest<SecurityPolicyResponse>
{
    public Guid CompanyId { get; set; }
}
