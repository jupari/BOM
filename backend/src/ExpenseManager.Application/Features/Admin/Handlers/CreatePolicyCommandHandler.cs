using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.DTOs.Admin;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class CreatePolicyCommandHandler : IRequestHandler<CreatePolicyCommand, PolicyResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public CreatePolicyCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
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

        // Expense-policy CRUD used to be entirely unaudited — only the security policy was.
        await _auditService.LogAsync(request.CompanyId, request.AdminUserId, request.AdminEmail, "ExpensePolicyCreated",
            entityType: "ExpensePolicy", entityId: policy.Id,
            details: $"category={policy.Category}; maxPerExpense={policy.MaxPerExpense}; maxDaily={policy.MaxDailyAmount}",
            cancellationToken: cancellationToken);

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
