using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class CreatePolicyCommandHandler : IRequestHandler<CreatePolicyCommand, PolicyResponse>
{
    private readonly IUnitOfWork _unitOfWork;

    public CreatePolicyCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PolicyResponse> Handle(CreatePolicyCommand request, CancellationToken cancellationToken)
    {
        if (request.MaxDailyAmount <= 0 || request.MaxPerExpense <= 0)
        {
            throw new InvalidOperationException("Amounts must be greater than 0");
        }

        var policy = new ExpensePolicy
        {
            Id = Guid.NewGuid(),
            CompanyId = request.CompanyId,
            Category = request.Category,
            MaxDailyAmount = request.MaxDailyAmount,
            MaxPerExpense = request.MaxPerExpense,
            RequiresReceiptAbove = request.RequiresReceiptAbove
        };

        _unitOfWork.ExpensePolicies.Add(policy);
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
