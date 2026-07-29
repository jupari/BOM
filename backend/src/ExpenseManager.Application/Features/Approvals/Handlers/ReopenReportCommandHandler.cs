using MediatR;
using ExpenseManager.Application.Features.Approvals.Commands;
using ExpenseManager.Application.DTOs.Expenses;
using ExpenseManager.Application.Interfaces;
using ExpenseManager.Domain.Entities;

namespace ExpenseManager.Application.Features.Approvals.Handlers;

public class ReopenReportCommandHandler : IRequestHandler<ReopenReportCommand, ExpenseReportResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IReceiptUrlResolver _urlResolver;
    private readonly IAuditService _auditService;

    public ReopenReportCommandHandler(IUnitOfWork unitOfWork, IReceiptUrlResolver urlResolver, IAuditService auditService)
    {
        _unitOfWork = unitOfWork;
        _urlResolver = urlResolver;
        _auditService = auditService;
    }

    public async Task<ExpenseReportResponse> Handle(ReopenReportCommand request, CancellationToken cancellationToken)
    {
        var report = await _unitOfWork.ExpenseReports.GetByIdAsync(request.ReportId, cancellationToken);
        if (report == null)
        {
            throw new InvalidOperationException($"Report {request.ReportId} not found");
        }

        if (report.UserId != request.UserId)
        {
            throw new InvalidOperationException("You don't have permission to reopen this report");
        }

        if (report.Status != ExpenseReportStatus.Rejected)
        {
            throw new InvalidOperationException($"Only rejected reports can be reopened. Current status: {report.Status}");
        }

        var priorRejectionComment = report.RejectionComment;

        report.Status = ExpenseReportStatus.Draft;
        // Otherwise a report that's back in Draft still shows the rejection reason
        // from before, as if it were still current.
        report.RejectionComment = null;
        report.UpdatedAt = DateTime.UtcNow;

        _unitOfWork.ExpenseReports.Update(report);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (report.User != null)
        {
            await _auditService.LogAsync(report.User.CompanyId, report.User.Id, report.User.Email, "ReportReopened",
                entityType: "ExpenseReport", entityId: report.Id,
                details: string.IsNullOrWhiteSpace(priorRejectionComment) ? null : $"priorRejectionComment={priorRejectionComment}",
                cancellationToken: cancellationToken);
        }

        return new ExpenseReportResponse
        {
            Id = report.Id,
            UserId = report.UserId,
            EmployeeName = report.User?.Name ?? string.Empty,
            Title = report.Title,
            Status = report.Status.ToString(),
            PeriodMonth = report.PeriodMonth,
            ExpenseCount = report.Expenses.Count,
            TotalAmount = report.Expenses.Sum(e => e.Amount),
            IsActive = report.IsActive,
            CreatedAt = report.CreatedAt,
            SubmittedAt = report.SubmittedAt,
            RejectionComment = report.RejectionComment,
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
