using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IProductCategoryRepository
{
    Task<ProductCategory?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<ProductCategory>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    void Add(ProductCategory category);
    void Update(ProductCategory category);
    void Remove(ProductCategory category);
}
