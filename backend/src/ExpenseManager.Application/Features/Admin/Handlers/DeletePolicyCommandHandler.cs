using MediatR;
using ExpenseManager.Application.Features.Admin.Commands;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Application.Features.Admin.Handlers;

public class DeletePolicyCommandHandler : IRequestHandler<DeletePolicyCommand, bool>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IAuditService _auditService;

    public DeletePolicyCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _auditService = auditService;
    }

    public async Task<bool> Handle(DeletePolicyCommand request, CancellationToken cancellationToken)
    {
        var policy = await _unitOfWork.ExpensePolicies.GetByIdAsync(request.PolicyId, cancellationToken);
        if (policy == null)
        {
            throw new InvalidOperationException($"Policy {request.PolicyId} not found");
        }

        if (policy.CompanyId != request.CompanyId)
        {
            throw new InvalidOperationException("You don't have permission to delete this policy");
        }

        _unitOfWork.ExpensePolicies.Delete(policy);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        await _auditService.LogAsync(request.CompanyId, request.AdminUserId, request.AdminEmail, "ExpensePolicyDeleted",
            entityType: "ExpensePolicy", entityId: policy.Id,
            details: $"category={policy.Category}", cancellationToken: cancellationToken);

        return true;
    }
}
