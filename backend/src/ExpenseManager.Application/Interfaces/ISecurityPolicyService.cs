using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface ISecurityPolicyService
{
    Task<SecurityPolicy> GetOrCreateAsync(Guid companyId, CancellationToken cancellationToken = default);
}
