using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class UserGroupRepository : IUserGroupRepository
{
    private readonly ExpenseManagerDbContext _context;
    public UserGroupRepository(ExpenseManagerDbContext context) => _context = context;

    public async Task<UserGroup?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.UserGroups
            .Include(g => g.Members).ThenInclude(m => m.User)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }

    public async Task<List<UserGroup>> GetByCompanyIdAsync(Guid companyId, CancellationToken cancellationToken = default)
    {
        return await _context.UserGroups
            .Include(g => g.Members).ThenInclude(m => m.User)
            .Where(g => g.CompanyId == companyId)
            .OrderBy(g => g.Name)
            .ToListAsync(cancellationToken);
    }

    public void Add(UserGroup group) => _context.UserGroups.Add(group);
    public void Update(UserGroup group) => _context.UserGroups.Update(group);
    public void Remove(UserGroup group) => _context.UserGroups.Remove(group);
}
