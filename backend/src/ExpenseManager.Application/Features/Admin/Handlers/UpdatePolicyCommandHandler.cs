using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class UpdatePolicyCommandHandler : IRequestHandler<UpdatePolicyCommand, PolicyResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public UpdatePolicyCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PolicyResponse> Handle(UpdatePolicyCommand request, CancellationToken cancellationToken)
    {
        if (request.MaxDailyAmount <= 0 || request.MaxPerExpense <= 0)
        {
            throw new InvalidOperationException("Amounts must be greater than 0");
        }

        var policy = await _unitOfWork.ExpensePolicies.GetByIdAsync(request.PolicyId, cancellationToken);
        if (policy == null)
        {
            throw new InvalidOperationException($"Policy {request.PolicyId} not found");
        }

        if (policy.CompanyId != request.CompanyId)
        {
            throw new InvalidOperationException("You don't have permission to update this policy");
        }

        policy.Category = request.Category;
        policy.MaxDailyAmount = request.MaxDailyAmount;
        policy.MaxPerExpense = request.MaxPerExpense;
        policy.RequiresReceiptAbove = request.RequiresReceiptAbove;

        _unitOfWork.ExpensePolicies.Update(policy);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return new PolicyResponse
        {
            Id = policy.Id,
            CompanyId = policy.CompanyId,
            Category = policy.Category,
            MaxDailyAmount = policy.MaxDailyAmount,
            MaxPerExpense = policy.MaxPerExpense,
            RequiresReceiptAbove = policy.RequiresReceiptAbove
        };
    }
}
