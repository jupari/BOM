using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Infrastructure.Services;

public class SecurityPolicyService : ISecurityPolicyService
{
    private readonly IUnitOfWork _unitOfWork;

    public SecurityPolicyService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<SecurityPolicy> GetOrCreateAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        var policy = await _unitOfWork.SecurityPolicies.GetByCompanyIdAsync(companyId, cancellationToken);
        if (policy != null)
        {
            return policy;
        }

        policy = new SecurityPolicy
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId
        };

        _unitOfWork.SecurityPolicies.Add(policy);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return policy;
    }
}
