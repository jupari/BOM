using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Infrastructure.Persistence;

namespace ExpenseManager.Infrastructure.Repositories;

public class RolePermissionRepository : IRolePermissionRepository
{
    private readonly ExpenseManagerDbContext _context;

    public RolePermissionRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<List<RolePermission>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _context.RolePermissions
            .Where(p => p.CompanyId == companyId)
            .OrderBy(p => p.Role)
            .ThenBy(p => p.Section)
            .ToListAsync(cancellationToken);
    }

    public async Task<RolePermission?> GetAsync(Guid companyId, UserRole role, string section, CancellationToken cancellationToken = default)
    {
        return await _context.RolePermissions
            .FirstOrDefaultAsync(p => p.CompanyId == companyId && p.Role == role && p.Section == section, cancellationToken);
    }

    public void Add(RolePermission permission) => _context.RolePermissions.Add(permission);
    public void Update(RolePermission permission) => _context.RolePermissions.Update(permission);
    public void AddRange(IEnumerable<RolePermission> permissions) => _context.RolePermissions.AddRange(permissions);
}
