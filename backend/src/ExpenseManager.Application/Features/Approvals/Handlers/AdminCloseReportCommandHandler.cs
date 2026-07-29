using MediatR;
using ExpenseManager.Application.Features.Approvals.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Approvals.Handlers;

public class AdminCloseReportCommandHandler : IRequestHandler<AdminCloseReportCommand, ExpenseReportResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;
    private readonly IAuditService _auditService;

    public AdminCloseReportCommandHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
        _auditService = auditService;
    }

    public async Task<ExpenseReportResponse> Handle(AdminCloseReportCommand request, CancellationToken cancellationToken)
    {
        var report = await _unitOfWork.ExpenseReports.GetByIdAsync(request.ReportId, cancellationToken);
        if (report == null)
        {
            throw new InvalidOperationException($"Report {request.ReportId} not found");
        }

        if (report.Status != ExpenseReportStatus.Draft)
        {
            throw new InvalidOperationException($"Only Draft reports can be closed. Current status: {report.Status}");
        }

        var admin = await _unitOfWork.Users.GetByIdAsync(request.AdminUserId, cancellationToken);

        report.Status = ExpenseReportStatus.Submitted;
        report.SubmittedAt = DateTime.UtcNow;
        report.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.ExpenseReports.Update(report);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // This is a submit-on-behalf-of that bypasses the owner check and the
        // "must have >=1 expense" rule that a normal Submit enforces — arguably the
        // single most audit-worthy action in the lifecycle, so it's logged unconditionally.
        if (admin != null)
        {
            await _auditService.LogAsync(admin.CompanyId, admin.Id, admin.Email, "ReportClosed",
                entityType: "ExpenseReport", entityId: report.Id,
                details: $"reportOwnerId={report.UserId}; expenseCount={report.Expenses.Count}",
                cancellationToken: cancellationToken);
        }

        return new ExpenseReportResponse
        {
            Id = report.Id,
            UserId = report.UserId,
            Title = report.Title,
            Status = report.Status.ToString(),
            PeriodMonth = report.PeriodMonth,
            ExpenseCount = report.Expenses.Count,
            TotalAmount = report.Expenses.Sum(e => e.Amount),
            IsActive = report.IsActive,
            CreatedAt = report.CreatedAt,
            SubmittedAt = report.SubmittedAt,
            Expenses = report.Expenses.Select(e => new ExpenseResponse
            {
                Id = e.Id,
                ReportId = e.ReportId,
                Category = e.Category,
                Amount = e.Amount,
                Currency = e.Currency,
                ExpenseDate = e.ExpenseDate,
                Description = e.Description,
                ReceiptUrl = _urlResolver.Resolve(e.ReceiptUrl),
                KmTraveled = e.KmTraveled,
                CreatedAt = e.CreatedAt,
                UpdatedAt = e.UpdatedAt
            }).ToList()
        };
    }
}
