using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface ISecurityPolicyRepository
{
    Task<SecurityPolicy?> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    void Add(SecurityPolicy policy);
    void Update(SecurityPolicy policy);
}
