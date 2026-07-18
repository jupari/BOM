using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Interfaces;

public interface IAuditLogRepository
{
    void Add(AuditLog log);
    Task<List<AuditLog>> GetByCompanyAsync(
        Guid companyId,
        int pageNumber,
        int pageSize,
        string? action = null,
        DateTime? from = null,
        DateTime? to = null,
        CancellationToken cancellationToken = default);
}
