using Microsoft.EntityFrameworkCore;
using ExpenseManager.Domain.Entities;
using ExpenseManager.Infrastructure.Persistence;
using ExpenseManager.Application.Interfaces;

namespace ExpenseManager.Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly ExpenseManagerDbContext _context;

    public CustomerRepository(ExpenseManagerDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .Include(c => c.AssignedAgent)
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
    }

    public async Task<(List<Customer> Items, int TotalCount)> GetByCompanyIdAsync(
        Guid companyId, int pageNumber, int pageSize,
        bool? isActive = null, string? zone = null,
        string? name = null, string? documentNumber = null,
        string? phone = null, string? agentName = null, string? type = null,
        CancellationToken cancellationToken = default)
    {
        var query = _context.Customers
            .Include(c => c.AssignedAgent)
            .Where(c => c.CompanyId == companyId);

        if (isActive.HasValue)
            query = query.Where(c => c.IsActive == isActive.Value);

        if (!string.IsNullOrWhiteSpace(type))
            query = query.Where(c => c.Type == type);

        if (!string.IsNullOrWhiteSpace(zone))
            query = query.Where(c => c.Zone != null && c.Zone.ToLower().Contains(zone.ToLower()));

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(c => c.Name.ToLower().Contains(name.ToLower()));

        if (!string.IsNullOrWhiteSpace(documentNumber))
            query = query.Where(c => c.DocumentNumber != null && c.DocumentNumber.ToLower().Contains(documentNumber.ToLower()));

        if (!string.IsNullOrWhiteSpace(phone))
            query = query.Where(c => c.Phone != null && c.Phone.ToLower().Contains(phone.ToLower()));

        if (!string.IsNullOrWhiteSpace(agentName))
            query = query.Where(c => c.AssignedAgent != null && c.AssignedAgent.Name.ToLower().Contains(agentName.ToLower()));

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderBy(c => c.Name)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task<List<Customer>> GetByAgentIdAsync(Guid agentId, CancellationToken cancellationToken = default)
    {
        return await _context.Customers
            .Where(c => c.AssignedAgentId == agentId && c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public void Add(Customer customer) => _context.Customers.Add(customer);
    public void Update(Customer customer) => _context.Customers.Update(customer);
    public void Remove(Customer customer) => _context.Customers.Remove(customer);
}
