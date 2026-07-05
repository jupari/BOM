using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface ICompanyRepository
{
    Task<Company?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
}
