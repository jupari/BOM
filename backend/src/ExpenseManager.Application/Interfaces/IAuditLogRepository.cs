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
        string? entityType = null,
        Guid? entityId = null,
        string? userEmail = null,
        string? detailsSearch = null,
        CancellationToken cancellationToken = default);

    Task<int> CountByCompanyAsync(
        Guid companyId,
        string? action = null,
        DateTime? from = null,
        DateTime? to = null,
        string? entityType = null,
        Guid? entityId = null,
        string? userEmail = null,
        string? detailsSearch = null,
        CancellationToken cancellationToken = default);

    Task<List<string>> GetDistinctActionsAsync(Guid companyId, CancellationToken cancellationToken = default);
}
