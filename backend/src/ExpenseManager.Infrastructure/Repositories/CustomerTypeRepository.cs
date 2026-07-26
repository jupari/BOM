using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Infrastructure.Persistence;

namespace ExpenseManager.Infrastructure.Repositories;

public class CustomerTypeRepository : ICustomerTypeRepository
{
    private readonly ExpenseManagerDbContext _context;

    public CustomerTypeRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<List<CustomerType>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _context.CustomerTypes
            .Where(t => t.CompanyId == companyId)
            .OrderBy(t => t.Label)
            .ToListAsync(cancellationToken);
    }

    public async Task<CustomerType?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.CustomerTypes.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<CustomerType?> GetByNameAsync(Guid companyId, string name, CancellationToken cancellationToken = default)
    {
        return await _context.CustomerTypes
            .FirstOrDefaultAsync(t => t.CompanyId == companyId && t.Name == name, cancellationToken);
    }

    public void Add(CustomerType customerType) => _context.CustomerTypes.Add(customerType);
    public void Update(CustomerType customerType) => _context.CustomerTypes.Update(customerType);
}
