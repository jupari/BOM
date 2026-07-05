using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IUserGroupRepository
{
    Task<UserGroup?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<UserGroup>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    void Add(UserGroup group);
    void Update(UserGroup group);
    void Remove(UserGroup group);
}
