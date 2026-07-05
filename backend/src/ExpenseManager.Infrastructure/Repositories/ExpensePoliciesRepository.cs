using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Infrastructure.Persistence;

namespace ExpenseManager.Infrastructure.Repositories;

public class ExpensePoliciesRepository : IExpensePoliciesRepository
{
    private readonly ExpenseManagerDbContext _context;

    public ExpensePoliciesRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<List<ExpensePolicy>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _context.ExpensePolicies
            .Where(p => p.CompanyId == companyId)
            .ToListAsync(cancellationToken);
    }

    public async Task<ExpensePolicy?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ExpensePolicies.FindAsync(new object[] { id }, cancellationToken);
    }

    public void Add(ExpensePolicy policy)
    {
        _context.ExpensePolicies.Add(policy);
    }

    public void Update(ExpensePolicy policy)
    {
        _context.ExpensePolicies.Update(policy);
    }

    public void Delete(ExpensePolicy policy)
    {
        _context.ExpensePolicies.Remove(policy);
    }
}
