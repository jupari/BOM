using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IRolePermissionRepository
{
    Task<List<RolePermission>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default);
    Task<RolePermission?> GetAsync(Guid companyId, UserRole role, string section, CancellationToken cancellationToken = default);
    void Add(RolePermission permission);
    void Update(RolePermission permission);
    void AddRange(IEnumerable<RolePermission> permissions);
}
