using MediatR;
using ExpenseManager.Application.Features.Expenses.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Expenses.Handlers;

public class ValidatePoliciesCommandHandler : IRequestHandler<ValidatePoliciesCommand, PolicyValidationResult>
{
    private readonly IPolicyService _policyService;

    public ValidatePoliciesCommandHandler(IPolicyService policyService)
    {
        _policyService = policyService;
    }

    public async Task<PolicyValidationResult> Handle(ValidatePoliciesCommand request, CancellationToken cancellationToken)
    {
        var result = await _policyService.ValidateExpenseAsync(request.CompanyId, request.Expense, cancellationToken);
        return result;
    }
}
