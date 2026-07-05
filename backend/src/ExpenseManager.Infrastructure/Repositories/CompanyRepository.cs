using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class CompanyRepository : ICompanyRepository
{
    private readonly ExpenseManagerDbContext _context;

    public CompanyRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<Company?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Companies.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
    }
}
