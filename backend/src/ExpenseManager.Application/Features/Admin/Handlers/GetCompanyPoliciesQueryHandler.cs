using MediatR;
using ExpenseManager.Application.Features.Admin.Queries;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class GetCompanyPoliciesQueryHandler : IRequestHandler<GetCompanyPoliciesQuery, List<PolicyResponse>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetCompanyPoliciesQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<PolicyResponse>> Handle(GetCompanyPoliciesQuery request, CancellationToken cancellationToken)
    {
        var policies = await _unitOfWork.ExpensePolicies.GetByCompanyIdAsync(request.CompanyId, cancellationToken);

        return policies.Select(p => new PolicyResponse
        {
            Id = p.Id,
            CompanyId = p.CompanyId,
            Category = p.Category,
            MaxDailyAmount = p.MaxDailyAmount,
            MaxPerExpense = p.MaxPerExpense,
            RequiresReceiptAbove = p.RequiresReceiptAbove
        }).ToList();
    }
}
