using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<(List<User> Items, int TotalCount)> GetByCompanyIdAsync(
        Guid companyId, int pageNumber, int pageSize,
        UserRole? role = null, string? search = null, bool? isActive = null, string? zone = null,
        string? name = null, string? email = null,
        CancellationToken cancellationToken = default);
    void Add(User user);
    void Update(User user);
}
