using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<User>> GetByCompanyIdAsync(Guid companyId, int pageNumber, int pageSize, CancellationToken cancellationToken = default);
    void Add(User user);
    void Update(User user);
}
