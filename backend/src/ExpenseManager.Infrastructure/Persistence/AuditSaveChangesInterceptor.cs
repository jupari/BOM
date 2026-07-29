using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Infrastructure.Persistence;

/// <summary>
/// Captures field-level before/after diffs for transactional entities as a safety
/// net alongside the explicit semantic events (ReportApproved, ExpenseUpdated, etc.)
/// that command handlers log via IAuditService — this catches edits made through
/// handlers nobody's instrumented yet (UpdateExpenseReportCommandHandler,
/// ToggleReportStatusCommandHandler) and records every changed field, not just the
/// one or two a handler bothered to summarize.
///
/// Writes the AuditLog row directly into the same DbContext being saved, inside
/// SavingChanges/SavingChangesAsync — NOT via IAuditService, which does its own
/// SaveChangesAsync and would recurse/duplicate the transaction if called from here.
/// Entities added to the change tracker at this point are included in the same
/// underlying SaveChanges call that's already in flight.
/// </summary>
public class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    // ExpenseReport.Status is deliberately excluded — every status transition already
    // goes through an explicit ReportApproved/Rejected/Submitted/Closed/Reopened event
    // with the actor and a reason; duplicating it here would just be noise.
    private static readonly HashSet<string> TrackedProperties = new()
    {
        nameof(Expense.Amount), nameof(Expense.Category), nameof(Expense.Currency),
        nameof(Expense.ExpenseDate), nameof(Expense.Description), nameof(Expense.PolicyViolation),
        nameof(ExpenseReport.Title), nameof(ExpenseReport.PeriodMonth),
        nameof(ExpenseReport.RejectionComment), nameof(ExpenseReport.IsActive),
        nameof(ExpensePolicy.MaxDailyAmount), nameof(ExpensePolicy.MaxPerExpense), nameof(ExpensePolicy.RequiresReceiptAbove)
    };

    private readonly IHttpContextAccessor _httpContextAccessor;

    public AuditSaveChangesInterceptor(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        CaptureDiffs(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        CaptureDiffs(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void CaptureDiffs(DbContext? context)
    {
        if (context == null) return;

        var httpContext = _httpContextAccessor.HttpContext;
        var userIdClaim = httpContext?.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        var userId = Guid.TryParse(userIdClaim, out var parsedUserId) ? parsedUserId : (Guid?)null;
        var userEmail = httpContext?.User?.FindFirst(ClaimTypes.Email)?.Value ?? "system";
        var ipAddress = httpContext?.Connection.RemoteIpAddress?.ToString();

        var modifiedEntries = context.ChangeTracker.Entries()
            .Where(e => e.State == EntityState.Modified)
            .ToList();

        foreach (var entry in modifiedEntries)
        {
            var (entityType, entityId, companyId) = entry.Entity switch
            {
                Expense e => ("Expense", (Guid?)e.Id, e.Report?.User?.CompanyId),
                ExpenseReport r => ("ExpenseReport", (Guid?)r.Id, r.User?.CompanyId),
                ExpensePolicy p => ("ExpensePolicy", (Guid?)p.Id, (Guid?)p.CompanyId),
                _ => (null, null, null)
            };

            if (entityType == null || entityId == null || companyId == null) continue;

            var diff = BuildDiff(entry);
            if (diff.Count == 0) continue;

            context.Set<AuditLog>().Add(new AuditLog
            {
                Id = Guid.NewGuid(),
                CompanyId = companyId.Value,
                UserId = userId,
                UserEmail = userEmail,
                Action = $"{entityType}FieldsChanged",
                EntityType = entityType,
                EntityId = entityId,
                Details = JsonSerializer.Serialize(diff),
                IpAddress = ipAddress,
                CreatedAt = DateTime.UtcNow
            });
        }
    }

    private static Dictionary<string, object?> BuildDiff(EntityEntry entry)
    {
        var diff = new Dictionary<string, object?>();

        foreach (var property in entry.Properties)
        {
            var name = property.Metadata.Name;
            if (!TrackedProperties.Contains(name) || !property.IsModified) continue;

            var original = property.OriginalValue;
            var current = property.CurrentValue;
            if (Equals(original, current)) continue;

            diff[name] = new { from = original, to = current };
        }

        return diff;
    }
}
