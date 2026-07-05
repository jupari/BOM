using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(List<Product> Items, int TotalCount)> GetByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize, bool? isActive = null, string? category = null, CancellationToken cancellationToken = default);
    Task<bool> SkuExistsAsync(Guid companyId, string sku, Guid? excludeId = null, CancellationToken cancellationToken = default);
    void Add(Product product);
    void Update(Product product);
    void Remove(Product product);
}
