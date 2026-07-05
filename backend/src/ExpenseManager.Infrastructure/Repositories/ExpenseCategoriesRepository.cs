using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Infrastructure.Persistence;

namespace ExpenseManager.Infrastructure.Repositories;

public class ExpenseCategoriesRepository : IExpenseCategoriesRepository
{
    private readonly ExpenseManagerDbContext _context;

    public ExpenseCategoriesRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<List<ExpenseCategory>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _context.ExpenseCategories
            .Where(c => c.CompanyId == companyId)
            .OrderBy(c => c.Label)
            .ToListAsync(cancellationToken);
    }

    public async Task<ExpenseCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ExpenseCategories.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<ExpenseCategory?> GetByNameAsync(Guid companyId, string name, CancellationToken cancellationToken = default)
    {
        return await _context.ExpenseCategories
            .FirstOrDefaultAsync(c => c.CompanyId == companyId && c.Name == name, cancellationToken);
    }

    public void Add(ExpenseCategory category) => _context.ExpenseCategories.Add(category);
    public void Update(ExpenseCategory category) => _context.ExpenseCategories.Update(category);
    public void Delete(ExpenseCategory category) => _context.ExpenseCategories.Remove(category);
}
