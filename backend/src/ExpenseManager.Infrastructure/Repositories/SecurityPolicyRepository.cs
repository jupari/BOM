using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Infrastructure.Persistence;

namespace ExpenseManager.Infrastructure.Repositories;

public class SecurityPolicyRepository : ISecurityPolicyRepository
{
    private readonly ExpenseManagerDbContext _context;

    public SecurityPolicyRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<SecurityPolicy?> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _context.SecurityPolicies
            .FirstOrDefaultAsync(p => p.CompanyId == companyId, cancellationToken);
    }

    public void Add(SecurityPolicy policy)
    {
        _context.SecurityPolicies.Add(policy);
    }

    public void Update(SecurityPolicy policy)
    {
        _context.SecurityPolicies.Update(policy);
    }
}
