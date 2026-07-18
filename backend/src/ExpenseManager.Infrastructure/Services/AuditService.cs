using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Infrastructure.Services;

public class AuditService : IAuditService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger<AuditService> _logger;

    public AuditService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor, ILogger<AuditService> logger)
    {
        _unitOfWork = unitOfWork;
        _httpContextAccessor = httpContextAccessor;
        _logger = logger;
    }

    public async Task LogAsync(
        Guid companyId,
        Guid? userId,
        string userEmail,
        string action,
        string? entityType = null,
        Guid? entityId = null,
        string? details = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var ipAddress = _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

            var log = new AuditLog
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId,
                UserId = userId,
                UserEmail = userEmail,
                Action = action,
                EntityType = entityType,
                EntityId = entityId,
                Details = details,
                IpAddress = ipAddress
            };

            _unitOfWork.AuditLogs.Add(log);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error writing audit log for action {Action}", action);
        }
    }
}
