namespace ExpenseManager.Application.Interfaces;

public interface IAuditService
{
    Task LogAsync(
        Guid companyId,
        Guid? userId,
        string userEmail,
        string action,
        string? entityType = null,
        Guid? entityId = null,
        string? details = null,
        CancellationToken cancellationToken = default);
}
