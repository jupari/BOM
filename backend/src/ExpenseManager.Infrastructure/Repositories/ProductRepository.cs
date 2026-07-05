using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ExpenseManagerDbContext _context;

    public ProductRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Variants)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }

    public async Task<(List<Product> Items, int TotalCount)> GetByCompanyIdAsync(
        Guid companyId, int pageNumber, int pageSize,
        bool? isActive = null, string? category = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Products.Where(p => p.CompanyId == companyId);

        if (isActive.HasValue)
            query = query.Where(p => p.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(p => p.Category != null && p.Category.Name == category);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Include(p => p.Category)
            .Include(p => p.Variants)
            .OrderBy(p => p.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<bool> SkuExistsAsync(Guid companyId, string sku, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var productQuery = _context.Products.Where(p => p.CompanyId == companyId && p.Sku == sku);
        if (excludeId.HasValue)
            productQuery = productQuery.Where(p => p.Id != excludeId.Value);

        var variantQuery = _context.ProductVariants.Where(v => v.CompanyId == companyId && v.Sku == sku);

        var productExists = await productQuery.AnyAsync(cancellationToken);
        var variantExists = await variantQuery.AnyAsync(cancellationToken);

        return productExists || variantExists;
    }

    public void Add(Product product) => _context.Products.Add(product);
    public void Update(Product product) => _context.Products.Update(product);
    public void Remove(Product product) => _context.Products.Remove(product);
}
