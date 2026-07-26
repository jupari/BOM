using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ExpenseManagerDbContext _context;

    public UserRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email, cancellationToken);
    }

    public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Users.FindAsync(new object[] { id }, cancellationToken: cancellationToken);
    }

    public async Task<(List<User> Items, int TotalCount)> GetByCompanyIdAsync(
        Guid companyId, int pageNumber, int pageSize,
        UserRole? role = null, string? search = null, bool? isActive = null, string? zone = null,
        string? name = null, string? email = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Users.Where(u => u.CompanyId == companyId);

        if (role.HasValue)
            query = query.Where(u => u.Role == role.Value);

        if (isActive.HasValue)
            query = query.Where(u => u.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(zone))
            query = query.Where(u => u.Zone != null && u.Zone.ToLower().Contains(zone.ToLower()));

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(u =>
                u.Name.ToLower().Contains(search.ToLower()) ||
                u.Email.ToLower().Contains(search.ToLower()));

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(u => u.Name.ToLower().Contains(name.ToLower()));

        if (!string.IsNullOrWhiteSpace(email))
            query = query.Where(u => u.Email.ToLower().Contains(email.ToLower()));

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(u => u.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public void Add(User user)
    {
        _context.Users.Add(user);
    }

    public void Update(User user)
    {
        _context.Users.Update(user);
    }
}
