using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class ProductCategoryRepository : IProductCategoryRepository
{
    private readonly ExpenseManagerDbContext _context;

    public ProductCategoryRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<ProductCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.ProductCategories.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<List<ProductCategory>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _context.ProductCategories
            .Where(c => c.CompanyId == companyId && c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public void Add(ProductCategory category) => _context.ProductCategories.Add(category);
    public void Update(ProductCategory category) => _context.ProductCategories.Update(category);
    public void Remove(ProductCategory category) => _context.ProductCategories.Remove(category);
}
